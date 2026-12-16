"""The Scene Album's notebook pictures (the owner's pictures and mockup of 2026-12-16: "change the album's design; here are
all the assets and the mockup"), prepared for the album's page and its All Scenes contents (AlbumNotebook in the
kit; the playtest's AlbumScreen).

The originals stay in tools/album/source/notebook-2026-12-16/ (source data, never APK assets): the notebook (a teal cover
with three gold rings at the left and a red bookmark at the top right round cream pages), the turn arrows (cream and green,
to the left and to the right), the gold padlock of a locked scene and the owner's mockup (reference only). Here:

1. the notebook's rings are taken off the frame so its middle can stretch up and down (the game draws it as three bands:
   the top with the bookmark and the bottom with the pages' edges kept whole, the middle stretched; nothing stretches
   sideways): each ring's rows, from 10 above it to 45 below it where its shadow on the cover ends, over the cover and the
   page's edge up to RING_RIGHT, take the same rows RING_SHIFT lower, where the cover is plain; the last FEATHER pixels of
   each patch fade into the original;
2. the first ring is cut out as its own picture: the original pixels with its shadow, their alpha where they differ from
   the cleaned frame (dilated a little and softened), so the game lays it on any stretch of the frame without a seam;
3. every picture's fully transparent pixels are cleared to black (the originals carry coloured noise under alpha 0).

Writes client/Assets/Bloomlings/Art/Album/Resources/Album/notebook-frame.png, notebook-ring.png, arrow-left-cream.png,
arrow-right-cream.png, arrow-left-green.png, arrow-right-green.png and padlock.png, and prints the boxes the kit keeps
(AlbumNotebook) and the hashes for the source record.

Usage: python3 -I tools/album/prepare_notebook.py
"""
import hashlib, os
import numpy as np
from PIL import Image, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
SRC = os.path.join(HERE, 'source', 'notebook-2026-12-16')
OUT = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Album', 'Resources', 'Album')

RINGS = [(165, 238), (498, 568), (849, 921)]   # the gold rings' rows on the notebook (measured: gold over the cover)
RING_RIGHT = 136                                # the patch's right edge: past the ring's hole in the page
RING_SHIFT = 160                                # where the plain cover is taken from, below each ring
RING_ABOVE, RING_BELOW = 10, 45                 # the patch round each ring: its shadow on the cover ends 40 rows below it
FEATHER = 10
COPIES = ['arrow-left-cream', 'arrow-right-cream', 'arrow-left-green', 'arrow-right-green', 'padlock']


def load(name):
    return np.asarray(Image.open(os.path.join(SRC, name + '.png')).convert('RGBA')).astype(np.float64)


def clear(arr):
    out = arr.copy()
    out[out[..., 3] == 0, :3] = 0
    return out


def save(arr, name):
    path = os.path.join(OUT, name + '.png')
    Image.fromarray(np.clip(arr, 0, 255).round().astype(np.uint8), 'RGBA').save(path, optimize=True)
    with open(path, 'rb') as f:
        digest = hashlib.sha256(f.read()).hexdigest()
    print(f'{name}.png {arr.shape[1]} x {arr.shape[0]} sha256 {digest}')


def ramp(n, feather):
    """1 inside a patch of n, falling to 0 over its last `feather` pixels at both ends."""
    t = np.ones(n)
    for i in range(min(feather, n)):
        w = (i + 1) / (feather + 1)
        t[i] = min(t[i], w)
        t[n - 1 - i] = min(t[n - 1 - i], w)
    return t


def cut(original, clean, box):
    """The original pixels in box, their alpha where they differ from the clean frame (dilated 3, softened 2)."""
    x0, y0, x1, y1 = box
    o, c = original[y0:y1, x0:x1], clean[y0:y1, x0:x1]
    diff = np.abs(o - c).max(axis=2) > 6
    m = Image.fromarray(np.where(diff, 255, 0).astype(np.uint8)).filter(ImageFilter.MaxFilter(7)).filter(ImageFilter.GaussianBlur(2))
    mask = np.asarray(m).astype(np.float64) / 255.0
    out = o.copy()
    out[..., 3] = o[..., 3] * mask
    return clear(out)


book = load('notebook')
H, W = book.shape[:2]
frame = book.copy()

# 1. The rings: the same rows lower down, the patch fading at its top, bottom and right.
for top, bottom in RINGS:
    y0, y1 = top - RING_ABOVE, bottom + RING_BELOW
    patch = book[y0 + RING_SHIFT:y1 + RING_SHIFT, :RING_RIGHT]
    wy = ramp(y1 - y0, FEATHER)[:, None]
    wx = np.ones(RING_RIGHT)
    for i in range(FEATHER):
        wx[RING_RIGHT - 1 - i] = (i + 1) / (FEATHER + 1)
    w = (wy * wx[None, :])[..., None]
    frame[y0:y1, :RING_RIGHT] = book[y0:y1, :RING_RIGHT] * (1 - w) + patch * w

frame = clear(frame)

# 2. The first ring on its own.
ring_box = (0, RINGS[0][0] - RING_ABOVE, RING_RIGHT, RINGS[0][1] + RING_BELOW)
os.makedirs(OUT, exist_ok=True)
save(frame, 'notebook-frame')
save(cut(book, frame, ring_box), 'notebook-ring')
for name in COPIES:
    save(clear(load(name)), name)

print('notebook', W, 'x', H)
print('ring box', ring_box, 'ring tops (the box at each ring)', [t - RING_ABOVE for t, _ in RINGS])
