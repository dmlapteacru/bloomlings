"""Lucky Mushrooms' pictures (the owner's pictures and preview of 2026-12-18, Lucky_Mushrooms_Assets.zip and
Lucky_Mushrooms_Preview.html; the plan's addendum 02, product/plans/minigames-playtest-02-2026-12-18.md §3, game 09), prepared
for the mini-game's page (LuckyMushroomsLook in the kit).

The originals stay in tools/lucky-mushrooms/source/ (source data, never APK assets), as the owner's zip had them: Lucky_Cave.png
(the page's cave: a teal glow between purple rock walls with crystals), Lucky_Left.png and Lucky_Right.png (the two rock walls
closing over the page between glades), Lucky_Logo.png ("Lucky Mushrooms" on a wooden sign with three toadstools),
Lucky_Base.png (a mossy stone under each mushroom), Lucky_Mushroom.png (a closed mushroom, red with cream spots),
Lucky_Stack.png (coins found), Lucky_Coin.png (a coin: the saved coins), Lucky_Snail.png (the snail), Lucky_Crystals.png (a
crystal cluster: the multipliers), Lucky_Basket.png (the long wicker basket holding the loot), Lucky_Ticket.png (a basket with
a handle: the entry, one a glade), Lucky_Plate.png (a cream plate: what the basket holds), Lucky_Twig_Idle.png,
Lucky_Twig_Joy.png and Lucky_Twig_Sad.png (Twig's head peeking from behind the basket) and Lucky_Event.png (Home's bubble: a
mushroom with a snail and coins). Here:

1. each picture's alpha is cleaned: the faint noise round it (alpha under ALPHA_FLOOR) is cleared, only what is connected to
   its solid body (grown by a few pixels) is kept, and near-opaque alpha (248+) is made opaque;
2. each is cut to its alpha box and resized with Lanczos (premultiplied) to its width below (never wider than it came);
3. the cave and the two walls are saved as opaque JPEGs at their own size.

Writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/lucky-*.png, lucky-background.jpg, lucky-wall-left.jpg,
lucky-wall-right.jpg and bubble-lucky.png, and prints their sizes and hashes for the source record.

Usage: python3 -I tools/lucky-mushrooms/prepare_lucky.py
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
    ('Lucky_Logo.png', 'lucky-logo.png', 768),
    ('Lucky_Base.png', 'lucky-base.png', 384),
    ('Lucky_Mushroom.png', 'lucky-mushroom.png', 384),
    ('Lucky_Stack.png', 'lucky-coins.png', 384),
    ('Lucky_Coin.png', 'lucky-coin.png', 192),
    ('Lucky_Snail.png', 'lucky-snail.png', 384),
    ('Lucky_Crystals.png', 'lucky-crystals.png', 320),
    ('Lucky_Basket.png', 'lucky-basket.png', 1024),
    ('Lucky_Ticket.png', 'lucky-ticket.png', 256),
    ('Lucky_Plate.png', 'lucky-plate.png', 640),
    ('Lucky_Twig_Idle.png', 'lucky-twig-idle.png', 320),
    ('Lucky_Twig_Joy.png', 'lucky-twig-joy.png', 320),
    ('Lucky_Twig_Sad.png', 'lucky-twig-sad.png', 320),
    ('Lucky_Event.png', 'bubble-lucky.png', 512),
]
OPAQUE = [
    ('Lucky_Cave.png', 'lucky-background.jpg'),
    ('Lucky_Left.png', 'lucky-wall-left.jpg'),
    ('Lucky_Right.png', 'lucky-wall-right.jpg'),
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
    width = min(width, part.shape[1])
    h = int(round(part.shape[0] * width / part.shape[1]))
    return resize(part, width, h), box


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
    for src, out in OPAQUE:
        rgb = Image.open(os.path.join(SRC, src)).convert('RGB')
        path = os.path.join(DECOR, out)
        rgb.save(path, quality=88, optimize=True, progressive=False)
        print(out, rgb.width, 'x', rgb.height, 'from', src)
        print('  source', sha(os.path.join(SRC, src)))
        print('  output', sha(path))


if __name__ == '__main__':
    main()
