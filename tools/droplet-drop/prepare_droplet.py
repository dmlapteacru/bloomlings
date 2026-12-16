"""Droplet Drop's pictures (the owner's AI-made pictures and mockup of 2026-12-16: "the last mini-game"; plan §1.6, Drop's
Plinko), prepared for the mini-game's page (DropletDropLook in the kit; product/plans/minigames-and-hero-rewards-2026-12-13.md
§1.6, §4.11).

The originals stay in tools/droplet-drop/source/ (source data, never APK assets): from the owner's droplet_drop_assets_v2.zip
the page's background (a greenhouse with an arched window, a lantern, a fountain and plants over a stone floor), the
"Droplet Drop" logo, the leaf (a peg), the branch the drops hang from, the pot, the drop and the bottom plank (the pots'
shelf); beside them the Home bubble's icon (a drop over a pot with a sprout), the owner's other background (a plainer arch
over a terrace, kept to swap in) and the owner's mockup (reference only). Here:

1. each picture's alpha is cleaned: the faint noise round it (alpha under ALPHA_FLOOR, the logo's coloured fringe among it)
   is cleared, only what is connected to its solid body (grown by a few pixels) is kept, and near-opaque alpha (248+) is
   made opaque;
2. each is cut to its alpha box and resized with Lanczos (premultiplied) to its width below (never wider than it came);
3. the background is saved as an opaque JPEG at its own size.

Writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/droplet-logo.png, bubble-droplet.png, droplet-leaf.png,
droplet-branch.png, droplet-pot.png, droplet-drop.png, droplet-plank.png and droplet-background.jpg, and prints their sizes
and hashes for the source record.

Usage: python3 -I tools/droplet-drop/prepare_droplet.py
"""
import hashlib, os
import numpy as np
from PIL import Image, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
SRC = os.path.join(HERE, 'source')
DECOR = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor')
ALPHA_FLOOR = 40
# Each cut picture: its source, its output and its width.
CUTS = [
    ('logo.png', 'droplet-logo.png', 768),
    ('icon.png', 'bubble-droplet.png', 512),
    ('leaf.png', 'droplet-leaf.png', 256),
    ('branch.png', 'droplet-branch.png', 1024),
    ('pot.png', 'droplet-pot.png', 384),
    ('droplet.png', 'droplet-drop.png', 256),
    ('plank.png', 'droplet-plank.png', 1024),
]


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


def main():
    os.makedirs(DECOR, exist_ok=True)
    for src, out, width in CUTS:
        rgba = np.asarray(Image.open(os.path.join(SRC, src)).convert('RGBA')).copy()
        cleaned = clean(rgba)
        ys, xs = np.nonzero(cleaned[..., 3] > 0)
        small, box = cut(cleaned, min(width, int(xs.max() - xs.min() + 1)))
        path = os.path.join(DECOR, out)
        Image.fromarray(small, 'RGBA').save(path, optimize=True)
        print(out, small.shape[1], 'x', small.shape[0], 'from', src, rgba.shape[1], 'x', rgba.shape[0], 'box', tuple(int(v) for v in box))
        print('  source', sha(os.path.join(SRC, src)))
        print('  output', sha(path))
    bg = Image.open(os.path.join(SRC, 'background.png')).convert('RGB')
    path = os.path.join(DECOR, 'droplet-background.jpg')
    bg.save(path, quality=88, optimize=True, progressive=False)
    print('droplet-background.jpg', bg.width, 'x', bg.height, 'from background.png')
    print('  source', sha(os.path.join(SRC, 'background.png')))
    print('  output', sha(path))
    for kept in ('background-arch.png', 'mockup.png'):
        print(kept, '(kept, not prepared)', sha(os.path.join(SRC, kept)))


if __name__ == '__main__':
    main()
