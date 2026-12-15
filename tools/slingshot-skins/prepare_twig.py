"""Twig with his slingshot (the owner's still picture of 2026-12-15, AI-made: "here is the slingshot and Twig to use for
our mini-game; for now only a picture, later I will make the animation from it"), prepared as the still frame of the
page's Twig drop-in (TwigSlingAnimation in the kit, product/previews/slingshot-skins-2026-12-14/templates/README.md).

The original stands on a flat blue backdrop, Twig seen from behind holding the slingshot up, its bands drawn back to the
leather pouch in his hand. Here:

1. the blue is keyed out: each pixel is split into a part along the backdrop's colour (the backdrop and the soft shadow
   under the feet, the backdrop darkened) and what is left over (Twig and the slingshot); the left-over length gives the
   alpha (a soft ramp, so the antialiased rim stays soft), and the colour is un-mixed from the backdrop
   (c = (c - (1 - a) * backdrop) / a);
2. the shadow under the feet is kept as a soft dark shadow (how much darker than the backdrop it is), never blue;
3. the picture is scaled so Twig stands TWIG_CELLS cells tall (from his feet to his hat's top) at the template's
   359 px a cell, and placed on the template's 1120 x 1200 canvas with his feet on FEET_Y; premultiplied Lanczos.

Writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/twig-sling.00.png (frame 0, the only frame: a still) and
twig-sling.json (one frame; the pouch point and the feet line on the canvas), and prints the hashes for the source record.

Usage: python3 -I tools/slingshot-skins/prepare_twig.py [source picture]
"""
import hashlib, json, os, sys
import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
DECOR = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor')
SOURCE = os.path.join(HERE, 'source', 'scene', 'twig-slingshot.png')

# The template's canvas (TwigSlingAnimation.CanvasWidth, CanvasHeight, CanvasCell).
CANVAS_W, CANVAS_H, CELL = 1120, 1200, 359.0
# Twig's height on the page (cells), his feet line on the canvas, and the canvas's left margin.
TWIG_CELLS = 2.2
FEET_Y = 1150
LEFT = 60
# Measured on the original (px): the feet's bottom, the hat's top (its stem), the picture's left edge, and the leather
# pouch's middle in his hand, where the acorn leaves.
SRC_FEET, SRC_HAT, SRC_LEFT = 1405, 738, 55
SRC_POUCH = (543, 990)
# The key: the left-over length (0-1 colour units) under which a pixel is all backdrop, and over which it is all Twig.
KEY_FROM, KEY_TO = 0.07, 0.24
# How dark the shadow may get (its alpha at the darkest), the backdrop's brightness under which it starts, and the
# brightness of its darkest part (measured: about 0.45 of the backdrop's under the feet).
SHADOW_MAX, SHADOW_FROM, SHADOW_DARKEST = 0.55, 0.96, 0.45


def sha(path):
    with open(path, 'rb') as f:
        return hashlib.sha256(f.read()).hexdigest()


def key(rgb):
    """RGBA (straight, 0-1) from the original on its blue backdrop."""
    h, w, _ = rgb.shape
    # The backdrop: the median of the border.
    border = np.concatenate([rgb[:8].reshape(-1, 3), rgb[-8:].reshape(-1, 3), rgb[:, :8].reshape(-1, 3), rgb[:, -8:].reshape(-1, 3)])
    bg = np.median(border, axis=0)
    k = (rgb @ bg) / float(bg @ bg)                       # how much of the backdrop's colour each pixel holds
    rest = rgb - k[..., None] * bg[None, None, :]
    left = np.sqrt((rest ** 2).sum(-1))                  # what is not the backdrop's colour
    a = np.clip((left - KEY_FROM) / (KEY_TO - KEY_FROM), 0.0, 1.0)
    a = a * a * (3 - 2 * a)
    # Un-mix the colour from the backdrop where it is partly see-through.
    safe = np.maximum(a, 1e-3)[..., None]
    col = np.clip((rgb - (1 - a)[..., None] * bg[None, None, :]) / safe, 0.0, 1.0)
    col = np.where(a[..., None] > 0.995, rgb, col)
    # The shadow: the backdrop darkened (k under SHADOW_FROM) where there is no Twig, as black.
    shadow = np.clip((SHADOW_FROM - k) / (SHADOW_FROM - SHADOW_DARKEST), 0.0, 1.0) * SHADOW_MAX * (1 - a)
    out_a = a + shadow
    out_c = np.where(out_a[..., None] > 1e-4, (col * a[..., None]) / np.maximum(out_a, 1e-4)[..., None], 0.0)
    return np.dstack([out_c, out_a]), bg


def main():
    src = sys.argv[1] if len(sys.argv) > 1 else SOURCE
    im = Image.open(src).convert('RGB')
    rgb = np.asarray(im, dtype=np.float64) / 255.0
    rgba, bg = key(rgb)

    scale = TWIG_CELLS * CELL / (SRC_FEET - SRC_HAT)
    # Premultiplied resampling.
    pre = rgba.copy()
    pre[..., :3] *= pre[..., 3:4]
    big = Image.fromarray(np.uint8(np.round(pre * 255)), 'RGBA')
    w = int(round(im.width * scale)); h = int(round(im.height * scale))
    small = np.asarray(big.resize((w, h), Image.LANCZOS), dtype=np.float64) / 255.0
    a = small[..., 3:4]
    small[..., :3] = np.where(a > 1e-4, small[..., :3] / np.maximum(a, 1e-4), 0.0)
    small = np.clip(small, 0.0, 1.0)

    ox = LEFT - SRC_LEFT * scale
    oy = FEET_Y - SRC_FEET * scale
    canvas = np.zeros((CANVAS_H, CANVAS_W, 4))
    x0, y0 = int(round(ox)), int(round(oy))
    sx0, sy0 = max(0, -x0), max(0, -y0)
    dx0, dy0 = max(0, x0), max(0, y0)
    cw = min(w - sx0, CANVAS_W - dx0); ch = min(h - sy0, CANVAS_H - dy0)
    canvas[dy0:dy0 + ch, dx0:dx0 + cw] = small[sy0:sy0 + ch, sx0:sx0 + cw]
    # Nothing left on the cut edges: every pixel past the picture is clear.
    canvas[canvas[..., 3] < 2 / 255.0] = 0.0
    out = Image.fromarray(np.uint8(np.round(canvas * 255)), 'RGBA')
    frame = os.path.join(DECOR, 'twig-sling.00.png')
    out.save(frame, optimize=True)

    pouch_x = round(x0 + SRC_POUCH[0] * scale, 1)
    pouch_y = round(y0 + SRC_POUCH[1] * scale, 1)
    data = {
        "frames": 1,
        "fps": 1,
        "releaseFrame": 0,
        "pouchX": pouch_x,
        "pouchY": pouch_y,
        "feetY": FEET_Y,
        "note": "The owner's still picture of 2026-12-15 (one frame): the game pulls it back a little for the wind-up and lets it spring at the release; the owner's frames replace it.",
    }
    path = os.path.join(DECOR, 'twig-sling.json')
    with open(path, 'w', encoding='utf-8', newline='\n') as f:
        json.dump(data, f, indent=2)
        f.write('\n')

    print('backdrop', [round(c * 255) for c in bg])
    print('scale', round(scale, 4), 'placed at', x0, y0, 'size', w, h)
    print('original', os.path.basename(src), im.width, 'x', im.height, sha(src))
    print('frame', CANVAS_W, 'x', CANVAS_H, sha(frame))
    print('json', data)


if __name__ == '__main__':
    main()
