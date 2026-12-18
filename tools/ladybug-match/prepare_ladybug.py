"""Ladybug Match's pictures (the owner's pictures and preview of 2026-12-18: "making the mini-game"; the plan's
addendum 02, product/plans/minigames-playtest-02-2026-12-18.md §3, game 05), prepared for the mini-game's page
(LadybugMatchLook in the kit).

The originals stay in tools/ladybug-match/source/ (source data, never APK assets), as the owner's Ladybug_Match_Assets.zip
laid them out: Theatre.png (the page's stage: a purple curtain stage with stars and footlights), Cards/Back.png (a card's
back, a glossy green leaf), Cards/Front.png (its cream face), Cards/Gold.png (the golden pair's gold face), UI/Logo.png
("Ladybug Match" with a ladybug), UI/Leaf.png (the leaves, the game's resource), UI/Check.png (a found pair's check),
UI/Runner.png (the ladybug running, on the closed curtains between stages), UI/Event.png (Home's bubble: a ladybug
with two leaf cards), UI/LM_Curtain_Left.png and UI/LM_Curtain_Right.png (the theatre's two curtains closing over the page
between stages: the owner's curtain demo of 2026-12-18) and Items/*.png (the sixteen pictures under the cards: acorn, apple, bee, blueberries, butterfly,
caterpillar, cherries, daisy, ladybug, lemon, mushroom, snail, star, strawberry, sunflower, tulip). Here:

1. each picture's alpha is cleaned: the faint noise round it (alpha under ALPHA_FLOOR) is cleared, only what is connected to
   its solid body (grown by a few pixels) is kept, and near-opaque alpha (248+) is made opaque;
2. the cards, the logo, the leaf, the check, the runner and the bubble are cut to their alpha box and resized with Lanczos
   (premultiplied) to their width below (never wider than they came); the items keep the owner's 256 px square canvas, so
   every picture sits the same in its card;
3. the theatre and the two curtains are saved as opaque JPEGs at their own size.

Writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/ladybug-background.jpg, ladybug-logo.png, ladybug-card-back.png,
ladybug-card-front.png, ladybug-card-gold.png, ladybug-leaf.png, ladybug-check.png, ladybug-runner.png, bubble-ladybug.png,
ladybug-curtain-left.jpg, ladybug-curtain-right.jpg and ladybug-item-<name>.png (16), and prints their sizes and hashes for the source record.

Usage: python3 -I tools/ladybug-match/prepare_ladybug.py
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
    ('UI/Logo.png', 'ladybug-logo.png', 768),
    ('UI/Event.png', 'bubble-ladybug.png', 512),
    ('UI/Leaf.png', 'ladybug-leaf.png', 384),
    ('UI/Check.png', 'ladybug-check.png', 192),
    ('UI/Runner.png', 'ladybug-runner.png', 320),
    ('Cards/Back.png', 'ladybug-card-back.png', 384),
    ('Cards/Front.png', 'ladybug-card-front.png', 384),
    ('Cards/Gold.png', 'ladybug-card-gold.png', 384),
]
ITEMS = ['Acorn', 'Apple', 'Bee', 'Blueberries', 'Butterfly', 'Caterpillar', 'Cherries', 'Daisy', 'Ladybug', 'Lemon',
         'Mushroom', 'Snail', 'Star', 'Strawberry', 'Sunflower', 'Tulip']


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
    for name in ITEMS:
        src = os.path.join('Items', name + '.png')
        rgba = np.asarray(Image.open(os.path.join(SRC, src)).convert('RGBA')).copy()
        cleaned = clean(rgba)
        out = 'ladybug-item-' + name.lower() + '.png'
        path = os.path.join(DECOR, out)
        if cleaned.shape[0] != 256 or cleaned.shape[1] != 256:
            cleaned = resize(cleaned, 256, 256)
        Image.fromarray(cleaned, 'RGBA').save(path, optimize=True)
        print(out, cleaned.shape[1], 'x', cleaned.shape[0], 'from', src)
        print('  source', sha(os.path.join(SRC, src)))
        print('  output', sha(path))
    for src, out in [('Theatre.png', 'ladybug-background.jpg'), ('UI/LM_Curtain_Left.png', 'ladybug-curtain-left.jpg'),
                     ('UI/LM_Curtain_Right.png', 'ladybug-curtain-right.jpg')]:
        rgb = Image.open(os.path.join(SRC, src)).convert('RGB')
        path = os.path.join(DECOR, out)
        rgb.save(path, quality=88, optimize=True, progressive=False)
        print(out, rgb.width, 'x', rgb.height, 'from', src)
        print('  source', sha(os.path.join(SRC, src)))
        print('  output', sha(path))


if __name__ == '__main__':
    main()
