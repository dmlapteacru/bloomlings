"""The Bloom League's shields (the owner's pictures of 2026-12-16: "shields of different colours for the top 1000, grouped
by colour and rank; the points in the shield under the sprout and the laurels"), prepared for the Leaderboard page
(LeaderboardLeagueLook in the kit).

The originals stay in tools/leaderboard/source/ (source data, never APK assets): the shield with a white face in a gold
rim (shield.png), the same rim with the golden sprout and the two laurel sprigs over a transparent face
(shield-sprout-laurels.png), and the sprout, the sprigs and the sprout with the sprigs alone. Here, for each rank tier:

1. the face is the white face of shield.png (low saturation, light) grown by GROW pixels so it reaches under the rim's
   inner edge, filled with the tier's colour from its top colour at the face's top to its bottom colour at its tip, each
   pixel shaded by the white face's own light (its value over FACE_WHITE, so the face keeps the picture's soft inner
   shading);
2. the rim with the sprout and the sprigs (shield-sprout-laurels.png, which lies exactly on shield.png's rim) is laid over
   it, so the rim's edges stay the owner's;
3. the result is cut to the shield's alpha box and resized with Lanczos (premultiplied) to WIDTH.

Writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/leaderboard-shield-<tier>.png and prints their hashes and the
number's box under the sprout (shares of the cut picture) for the source record and the kit.

Usage: python3 -I tools/leaderboard/prepare_shields.py
"""
import hashlib, os
import numpy as np
from PIL import Image, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
SRC = os.path.join(HERE, 'source')
DECOR = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor')
WIDTH = 360
GROW = 6
FACE_WHITE = 245.0
# Each tier: its name and the face's top and bottom colour (LeaderboardLeagueLook.Tiers names the ranks).
TIERS = [
    ('purple', '#C38CF2', '#6E2FBE'),
    ('red', '#F7907F', '#C12C3D'),
    ('blue', '#7DCCF7', '#2A6FCC'),
    ('green', '#93DE7C', '#2E9A47'),
    ('bronze', '#EDB47B', '#A35B2A'),
]


def sha(path):
    with open(path, 'rb') as f:
        return hashlib.sha256(f.read()).hexdigest()


def rgb(hex_colour):
    return np.array([int(hex_colour[i:i + 2], 16) for i in (1, 3, 5)], dtype=float)


def resize(rgba, width):
    """Lanczos on premultiplied colour, so the transparent edge brings no dark fringe."""
    h, w = rgba.shape[:2]
    height = round(h * width / w)
    a = rgba[..., 3:4] / 255.0
    pre = np.concatenate([rgba[..., :3] * a, rgba[..., 3:4]], axis=-1)
    chans = [np.asarray(Image.fromarray(np.float32(pre[..., i])).resize((width, height), Image.LANCZOS)) for i in range(4)]
    out = np.stack(chans, axis=-1)
    alpha = np.clip(out[..., 3], 0, 255)
    colour = np.where(alpha[..., None] > 0, out[..., :3] / np.maximum(alpha[..., None] / 255.0, 1e-6), 0)
    return np.uint8(np.clip(np.concatenate([colour, alpha[..., None]], axis=-1), 0, 255) + 0.5)


def main():
    shield = np.asarray(Image.open(os.path.join(SRC, 'shield.png')).convert('RGBA')).astype(float)
    decor = np.asarray(Image.open(os.path.join(SRC, 'shield-sprout-laurels.png')).convert('RGBA')).astype(float)
    col, alpha = shield[..., :3], shield[..., 3]
    hi, lo = col.max(-1), col.min(-1)
    white = (alpha > 250) & ((hi - lo) / np.maximum(hi, 1) < 0.08) & (hi > 180)
    face = np.asarray(Image.fromarray(np.uint8(white * 255)).filter(ImageFilter.MaxFilter(2 * GROW + 1))) > 0
    ys = np.nonzero(white)[0]
    top, tip = ys.min(), ys.max()
    light = np.where(white, hi / FACE_WHITE, 1.0)
    # Under the rim's inner edge (grown pixels) the light is the face's nearest: smooth it a little.
    light = np.clip(np.asarray(Image.fromarray(np.uint8(np.clip(light * 200, 0, 255))).filter(ImageFilter.GaussianBlur(1.5))) / 200.0, 0.72, 1.04)
    t = np.clip((np.arange(shield.shape[0]) - top) / max(1, tip - top), 0, 1)[:, None, None]
    box = Image.fromarray(np.uint8(shield[..., 3])).getbbox()
    for name, upper, lower in TIERS:
        base = (rgb(upper) * (1 - t) + rgb(lower) * t) * light[..., None]
        under = np.zeros_like(shield)
        under[..., :3] = np.clip(base, 0, 255)
        under[..., 3] = np.where(face, 255.0, 0.0)
        da = decor[..., 3:4] / 255.0
        out_a = da + (under[..., 3:4] / 255.0) * (1 - da)
        out_c = (decor[..., :3] * da + under[..., :3] * (under[..., 3:4] / 255.0) * (1 - da)) / np.maximum(out_a, 1e-6)
        result = np.concatenate([out_c, out_a * 255.0], axis=-1)
        cut = result[box[1]:box[3], box[0]:box[2]]
        small = resize(cut, WIDTH)
        path = os.path.join(DECOR, 'leaderboard-shield-' + name + '.png')
        Image.fromarray(small, 'RGBA').save(path, optimize=True)
        print(name, small.shape[1], 'x', small.shape[0], sha(path))
    # The number's room: under the sprout and the sprigs (their lowest opaque decor pixel inside the face) down to the face's tip.
    inside = (decor[..., 3] > 200) & white
    deco_bottom = np.nonzero(inside)[0].max()
    h, w = box[3] - box[1], box[2] - box[0]
    print('cut', w, 'x', h, 'face top', (top - box[1]) / h, 'decor bottom', (deco_bottom - box[1]) / h, 'tip', (tip - box[1]) / h)
    for name in ('shield.png', 'shield-sprout-laurels.png', 'sprout-laurels.png', 'sprout.png', 'laurel-left.png', 'laurel-right.png'):
        im = Image.open(os.path.join(SRC, name))
        print(name, im.size, sha(os.path.join(SRC, name)))


if __name__ == '__main__':
    main()
