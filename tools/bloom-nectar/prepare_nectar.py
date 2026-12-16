"""Bloom's Nectar's pictures (the owner's AI-made pictures and mockup of 2026-12-16: "the next mini-game, Nectar"), prepared
for the mini-game's page (BloomNectarLook in the kit; product/plans/minigames-and-hero-rewards-2026-12-13.md §1.5, §4.10).

The originals stay in tools/bloom-nectar/source/ (source data, never APK assets): the "Bloom's Nectar" logo, the Home
bubble's icon (a corked bottle of pink nectar with a hibiscus and leaves), the jar of nectar standing over the board, the
board's wooden frame with leaves round a cream panel, the wooden plank of the ingredients' tray, the page's background (a
tree, a market awning, a windmill, honey and berries over a stone floor), the twelve ingredients (ingredients/*.png, from
the owner's blooms_nectar_ingredients.zip) and the owner's mockup (reference only). Here:

1. each picture's alpha is cleaned: the faint noise round it (alpha under ALPHA_FLOOR) is cleared, only what is connected to
   its solid body (grown by a few pixels) is kept, and near-opaque alpha (248+) is made opaque;
2. the logo, the icon, the jar, the frame and the plank are cut to their alpha boxes and resized with Lanczos (premultiplied)
   to their widths below; the ingredients keep the owner's square canvas (each one drawn with the same margin), resized to
   INGREDIENT px;
3. the frame's and the plank's 9-slices are measured and printed for the kit (BloomNectarLook.Frame*, Tray*): the frame's
   cream panel on each side and its top bar (with the leaves over it), the plank's rounded ends and its inner recess;
4. the background is saved as an opaque JPEG at its own size.

Writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/nectar-logo.png, bubble-nectar.png, nectar-jar.png,
nectar-frame.png, nectar-tray.png, nectar-ingredient-<ingredient>.png and nectar-background.jpg, and prints their hashes for the
source record.

Usage: python3 -I tools/bloom-nectar/prepare_nectar.py
"""
import hashlib, os
import numpy as np
from PIL import Image, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
SRC = os.path.join(HERE, 'source')
DECOR = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor')
ALPHA_FLOOR = 40
INGREDIENT = 256
# Each cut picture: its source, its output and its width.
CUTS = [
    ('logo.png', 'nectar-logo.png', 768),
    ('icon.png', 'bubble-nectar.png', 512),
    ('jar.png', 'nectar-jar.png', 512),
    ('frame.png', 'nectar-frame.png', 1024),
    ('tray.png', 'nectar-tray.png', 1024),
]
INGREDIENTS = ['hibiscus', 'blueberries', 'lemon', 'honeycomb', 'mint', 'raspberry', 'lavender', 'daisy', 'coconut',
               'ginger', 'pomegranate', 'vanilla']


def sha(path):
    with open(path, 'rb') as f:
        return hashlib.sha256(f.read()).hexdigest()


def clean(rgba):
    """The alpha cleaned: noise cleared, only what touches the solid body (grown by 6 px) kept."""
    a = rgba[..., 3].copy()
    a[a < ALPHA_FLOOR] = 0
    solid = Image.fromarray(np.uint8((a > 200) * 255))
    body = np.asarray(solid.filter(ImageFilter.MaxFilter(13)), dtype=np.uint8) > 0
    a[~body] = 0
    a[a >= 248] = 255
    out = rgba.copy()
    out[..., 3] = a
    return out


def resize(rgba, width, height):
    """Lanczos on premultiplied colour, back to straight alpha."""
    pre = rgba.astype(np.float64)
    pre[..., :3] *= pre[..., 3:4] / 255.0
    img = Image.fromarray(np.uint8(np.round(pre)), 'RGBA')
    small = np.asarray(img.resize((width, height), Image.LANCZOS), dtype=np.float64)
    al = small[..., 3:4] / 255.0
    small[..., :3] = np.where(al > 1e-4, small[..., :3] / np.maximum(al, 1e-4), 0.0)
    small = np.clip(np.round(small), 0, 255).astype(np.uint8)
    small[small[..., 3] < 2] = 0
    return small


def cut(rgba, width):
    ys, xs = np.nonzero(rgba[..., 3] > 0)
    box = (xs.min(), ys.min(), xs.max() + 1, ys.max() + 1)
    part = rgba[box[1]:box[3], box[0]:box[2]]
    h = int(round(part.shape[0] * width / part.shape[1]))
    return resize(part, width, h), box


def frame_slices(rgba):
    """The frame's cream panel (where the cream starts on each side along the middle row and column) and its top bar's
    bottom, as pixels of the cut picture."""
    r, g, b, a = [rgba[..., i].astype(int) for i in range(4)]
    cream = (a > 250) & (r > 225) & (g > 200) & (b > 160) & (r - b < 70)
    h, w = cream.shape

    def run(line, mid):
        lo = hi = mid
        while lo > 0 and line[lo - 1]:
            lo -= 1
        while hi < len(line) - 1 and line[hi + 1]:
            hi += 1
        return lo, hi

    x0, x1 = run(cream[h // 2], w // 2)
    y0, y1 = run(cream[:, w // 2], h // 2)
    return x0, y0, w - 1 - x1, h - 1 - y1


def tray_slices(rgba):
    """The plank's recess: where its lighter rim ends on each side along the middle row and column (the recess is the
    darker wood inside), as pixels of the cut picture."""
    r = rgba[..., 0].astype(int)
    a = rgba[..., 3]
    h, w = r.shape
    row, col = r[h // 2], r[:, w // 2]
    mid_row, mid_col = a[h // 2] > 250, a[:, w // 2] > 250
    # The rim is the light band at the edge; the recess starts at the strongest darkening step after it.
    def inner(line, solid):
        xs = np.nonzero(solid)[0]
        start = xs[0]
        steps = np.diff(line[start:start + (len(line) // 4)].astype(int))
        return int(start + 1 + np.argmin(steps))

    left = inner(row, mid_row)
    right = w - 1 - inner(row[::-1], mid_row[::-1])
    top = inner(col, mid_col)
    bottom = h - 1 - inner(col[::-1], mid_col[::-1])
    return left, top, w - 1 - right, h - 1 - bottom


def main():
    os.makedirs(DECOR, exist_ok=True)
    for src, out, width in CUTS:
        rgba = np.asarray(Image.open(os.path.join(SRC, src)).convert('RGBA')).copy()
        small, box = cut(clean(rgba), width)
        path = os.path.join(DECOR, out)
        Image.fromarray(small, 'RGBA').save(path, optimize=True)
        print(out, small.shape[1], 'x', small.shape[0], 'from', src, rgba.shape[1], 'x', rgba.shape[0], 'box', tuple(int(v) for v in box))
        print('  source', sha(os.path.join(SRC, src)))
        print('  output', sha(path))
        if out == 'nectar-frame.png':
            print('  cream panel from (l, t, r, b) px', frame_slices(small))
        if out == 'nectar-tray.png':
            print('  recess from (l, t, r, b) px', tray_slices(small))
    for name in INGREDIENTS:
        src = os.path.join(SRC, 'ingredients', name + '.png')
        rgba = np.asarray(Image.open(src).convert('RGBA')).copy()
        small = resize(clean(rgba), INGREDIENT, INGREDIENT)
        path = os.path.join(DECOR, 'nectar-ingredient-' + name + '.png')
        Image.fromarray(small, 'RGBA').save(path, optimize=True)
        print('nectar-ingredient-' + name + '.png', INGREDIENT, 'x', INGREDIENT, 'from ingredients/' + name + '.png', rgba.shape[1], 'x', rgba.shape[0])
        print('  source', sha(src))
        print('  output', sha(path))
    bg = Image.open(os.path.join(SRC, 'background.png')).convert('RGB')
    path = os.path.join(DECOR, 'nectar-background.jpg')
    bg.save(path, quality=90, optimize=True, progressive=False)
    print('nectar-background.jpg', bg.width, 'x', bg.height, 'from background.png')
    print('  source', sha(os.path.join(SRC, 'background.png')))
    print('  output', sha(path))
    print('mockup.png (reference only)', sha(os.path.join(SRC, 'mockup.png')))


if __name__ == '__main__':
    main()
