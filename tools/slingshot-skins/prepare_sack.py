"""The acorns' sack (the owner's picture of 2026-12-15, AI-made: "use this instead of the stack of acorns"), cut out for
Slingshot+'s page, where it stands by the slingshot with the acorns' count on it (AcornSack in the kit).

The original is a burlap sack of acorns tied with an orange rope, an acorn on its front and two leaves beside it, on a
black backdrop with a strong orange and green glow round them. The glow has the object's own colours, so no colour key
separates them; here:

1. a segmentation model cuts the object out (rembg's isnet-general-use, run with --cut when rembg is installed; MIT and
   Apache-2.0, a tool only, nothing of it ships), its mask cleaned up after;
2. holes inside the mask are filled (the model left one in the front acorn's cap), so only what the backdrop reaches
   from the outside is clear;
3. the two leaves are left out: their glow is as green as they are and they came out in tatters, apart from the sack;
4. the picture is cut to its alpha box and resized (premultiplied Lanczos) to WIDTH px.

Writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/slingshot-acorn-sack.png and prints its hashes and the
places the kit's AcornSack reads (the sack's body and where the count goes), as shares of the picture.

Usage: python3 -I tools/slingshot-skins/prepare_sack.py [--cut] [source picture]
  --cut: run the segmentation model (needs rembg with onnxruntime; it downloads its model once) and keep its mask in
         tools/slingshot-skins/source/scene/acorn-sack.mask.png; without it the kept mask is used.
"""
import hashlib, os, sys
import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
DECOR = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor')
SOURCE = os.path.join(HERE, 'source', 'scene', 'acorn-sack.png')
MASK = os.path.join(HERE, 'source', 'scene', 'acorn-sack.mask.png')
OUT = os.path.join(DECOR, 'slingshot-acorn-sack.png')
WIDTH = 512


def sha(path):
    with open(path, 'rb') as f:
        return hashlib.sha256(f.read()).hexdigest()


def cut(src):
    from rembg import remove, new_session  # only with --cut
    out = remove(Image.open(src).convert('RGB'), session=new_session('isnet-general-use'), post_process_mask=True)
    out.getchannel('A').save(MASK, optimize=True)


def fill_holes(mask):
    """The mask with every hole filled: what the outside cannot reach through clear pixels."""
    h, w = mask.shape
    seen = np.zeros_like(mask, dtype=bool)
    stack = [(y, x) for y in range(h) for x in (0, w - 1)] + [(y, x) for x in range(w) for y in (0, h - 1)]
    while stack:
        y, x = stack.pop()
        if y < 0 or y >= h or x < 0 or x >= w or seen[y, x] or mask[y, x]:
            continue
        seen[y, x] = True
        stack.extend(((y + 1, x), (y - 1, x), (y, x + 1), (y, x - 1)))
    return ~seen


def main():
    args = [a for a in sys.argv[1:] if a != '--cut']
    src = args[0] if args else SOURCE
    if '--cut' in sys.argv:
        cut(src)
    rgb = np.asarray(Image.open(src).convert('RGB'), dtype=np.float64)
    a = np.asarray(Image.open(MASK).convert('L'), dtype=np.float64) / 255.0
    solid = fill_holes(a > 0.5)
    a = np.where(solid & (a < 0.5), 1.0, a)
    a[a < 2 / 255.0] = 0.0
    ys, xs = np.nonzero(a > 0.02)
    top, bottom, left, right = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1
    rgba = np.dstack([rgb, a])[top:bottom, left:right]
    pre = rgba.copy()
    pre[..., :3] *= pre[..., 3:4]
    big = Image.fromarray(np.uint8(np.round(np.dstack([pre[..., :3], rgba[..., 3:4] * 255.0]))), 'RGBA')
    h = int(round(big.height * WIDTH / big.width))
    small = np.asarray(big.resize((WIDTH, h), Image.LANCZOS), dtype=np.float64)
    al = small[..., 3:4] / 255.0
    small[..., :3] = np.where(al > 1e-4, small[..., :3] / np.maximum(al, 1e-4), 0.0)
    small = np.clip(small, 0, 255)
    small[small[..., 3] < 2] = 0
    Image.fromarray(np.uint8(np.round(small)), 'RGBA').save(OUT, optimize=True)

    # The sack's body (without the rope's loose ends at the left): its columns where the picture's lower half is solid.
    body = small[h // 2:, :, 3] > 128
    cols = np.nonzero(body.sum(axis=0) > body.shape[0] * 0.6)[0]
    print('original', os.path.basename(src), rgb.shape[1], 'x', rgb.shape[0], sha(src))
    print('mask', os.path.basename(MASK), sha(MASK))
    print('cut box', (left, top, right, bottom))
    print('picture', WIDTH, 'x', h, sha(OUT))
    print('aspect (h / w)', round(h / WIDTH, 4))
    print('body columns share', round(cols.min() / WIDTH, 3), round(cols.max() / WIDTH, 3))


if __name__ == '__main__':
    main()
