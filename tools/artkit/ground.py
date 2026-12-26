"""Ground: what is painted rather than modelled, and what stands on it: a meadow, a snowfield, a trail, a brook, light. Lifted from the Easter map (2026-12-25); every
size is an argument, nothing is read when it is imported.

    colour      colour (a hex as numbers 0-255), over (one colour or picture laid over another by a share), noise (soft clouds), smooth (0-1 eased)
    lines       spline (a smooth line through points), away (how far each place is from a line)
    paper       Paper: the picture as it is painted; `wash` (a colour by a share), `lay` (a picture on it), `taken` (where something stands)
                fine (small strokes, laid smooth), tufts (painted grass), ripples (running water)
    things      stand (a prop of the shelf by its foot, with its shadow), shade (that shadow from an outline), cast (the shadow as a picture of its own, for a sheet)
    light       glow (a round light), rays

Examples: `tools/egg-trail/map.py` (a meadow with a trail and brooks), `examples/present/snowfield.py` (an evening on snow)."""
import math, os, sys
import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage as nd
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from sheet import fit

GRASS, SNOW = (30, 74, 22), (94, 132, 207)      # a shadow's colour: the ground's own, deep; on snow it is blue


# ---------------------------------------------------------------- colour and noise
def colour(s): return np.array([int(s[i:i + 2], 16) for i in (1, 3, 5)], np.float32) if isinstance(s, str) else np.asarray(s, np.float32)
def over(a, b, t): a, b = colour(a), colour(b); return a + (b - a) * np.asarray(t)[..., None]
def smooth(k): k = np.clip(k, 0, 1); return k * k * (3 - 2 * k)


def noise(size, cell, seed):
    """Soft clouds over a picture of `size` (height, width), about -.5 to .5, each `cell` pixels wide (or (high, wide): drifts lie flat)."""
    h, w = size; ch, cw = (cell, cell) if np.isscalar(cell) else cell; g = np.random.default_rng(seed).random((h // ch + 3, w // cw + 3)).astype(np.float32); return nd.zoom(g, (ch, cw), order=3)[:h, :w] - .5


# ---------------------------------------------------------------- lines
def spline(P, n=60):
    """A smooth line through the points `P`, `n` points between two of them."""
    P = np.array(P, float); P = np.vstack([2 * P[0] - P[1], P, 2 * P[-1] - P[-2]]); out = []
    for i in range(1, len(P) - 2):
        a, b, c, d = P[i - 1:i + 3]; u = np.linspace(0, 1, n, endpoint=False)[:, None]; out.append(.5 * ((2 * b) + (-a + c) * u + (2 * a - 5 * b + 4 * c - d) * u ** 2 + (-a + 3 * b - 3 * c + d) * u ** 3))
    return np.vstack(out + [P[-2:-1]])


def away(P, size):
    """How many pixels each place of a picture of `size` (height, width) is from the line `P`."""
    m = Image.new('L', (size[1], size[0]), 255); ImageDraw.Draw(m).line([tuple(p) for p in P], fill=0, width=1); return nd.distance_transform_edt(np.asarray(m) > 0).astype(np.float32)


# ---------------------------------------------------------------- the paper
class Paper:
    """A picture being painted, from numbers 0-255 (h x w x 3) or a picture."""
    def __init__(self, a): self.im = (a if isinstance(a, Image.Image) else Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))).convert('RGBA'); self.w, self.h = self.im.size; self.taken = np.zeros((self.h, self.w), bool)

    def wash(self, col, al): col = np.broadcast_to(colour(col), (self.h, self.w, 3)); self.im.alpha_composite(Image.fromarray(np.dstack([np.clip(col, 0, 255), np.clip(al, 0, 1) * 255]).astype(np.uint8), 'RGBA'))

    def lay(self, im, x, y, stands=False):
        """`im` with its upper left corner at (x, y), cut at the paper's edges; `stands`: its place is taken."""
        x, y = int(round(x)), int(round(y)); sx, sy = max(0, -x), max(0, -y)
        if x + im.width <= 0 or y + im.height <= 0 or x >= self.w or y >= self.h: return
        im = im.crop((sx, sy, min(im.width, self.w - x), min(im.height, self.h - y)))
        if im.width > 0 and im.height > 0:
            self.im.alpha_composite(im, (x + sx, y + sy))
            if stands: self.taken[y + sy:y + sy + im.height, x + sx:x + sx + im.width] |= np.asarray(im.getchannel('A')) > 110

    def rgb(self): return np.asarray(self.im.convert('RGB')).astype(np.float32)


def fine(paper, strokes, k=3, band=600, high=48):
    """Small painted strokes laid smooth: polygons (points, colour with alpha) in their order, at most `high` tall, drawn `k` times larger band by band, then brought down."""
    for y0 in range(0, paper.h, band):
        mine = [(p, c) for p, c in strokes if y0 <= max(y for _, y in p) < y0 + band]
        if not mine: continue
        top = y0 - high; im = Image.new('RGBA', (paper.w * k, (band + high) * k)); d = ImageDraw.Draw(im)
        for p, c in mine: d.polygon([(x * k, (y - top) * k) for x, y in p], fill=c)
        paper.lay(fit(im, 1 / k), 0, top)


def tufts(paper, base, r, pts, lo, hi, light=.5):
    """Blades of painted grass at `pts`, `lo` to `hi` pixels high, in the ground's own tones (`base`, the paper's numbers before): a share `light` of them lighter than it, the others darker."""
    out = []
    for x, y in sorted(pts, key=lambda p: p[1]):
        n, s, up = r.integers(3, 6), r.uniform(lo, hi), r.random() < light; q = np.clip(base[int(min(paper.h - 1, max(0, y))), int(min(paper.w - 1, max(0, x)))] * (1.15 if up else .83) + (10 if up else -4), 0, 255)
        for j in range(n): o = (j - (n - 1) / 2) * s * .34; lean = o * .9 + r.uniform(-.15, .15) * s; h = s * r.uniform(.75, 1.15); out.append(([(x + o - s * .13, y), (x + o + s * .13, y), (x + o + lean * .5 + s * .05, y - h * .55), (x + o + lean, y - h), (x + o + lean * .5 - s * .07, y - h * .55)], (int(q[0]), int(q[1]), int(q[2]), 255)))
    fine(paper, out)


def ripples(paper, P, seed, count=30, wide=36, light=(214, 247, 255, 235), deep=(17, 128, 208, 150)):
    """Light and deep strokes along the stream `P` (points of a `spline`), up to `wide` from its middle, tapering at both ends: the water runs."""
    r = np.random.default_rng(seed); L = np.concatenate([[0], np.cumsum(np.hypot(*np.diff(P, axis=0).T))]); out = []
    at = lambda q: np.array([np.interp(q, L, P[:, 0]), np.interp(q, L, P[:, 1])])
    for i in range(count):
        q = (i + r.uniform(.1, .9)) / count * L[-1]; o = r.uniform(-wide, wide); n = r.uniform(34, 92); w = r.uniform(2.2, 4.6); bend = r.uniform(-5, 5); lit = r.random() < .62; mid = []
        for t in np.linspace(-.5, .5, 13): a, b = at(q + t * n), at(q + t * n + 3); d = (b - a) / (np.hypot(*(b - a)) + 1e-6); mid.append((a + np.array([-d[1], d[0]]) * (o + bend * (1 - 4 * t * t)), np.array([-d[1], d[0]]), w * math.sqrt(max(0, 1 - 4 * t * t)) / 2))
        out.append(([tuple(m + v * h) for m, v, h in mid] + [tuple(m - v * h) for m, v, h in mid[::-1]], light if lit else deep))
    fine(paper, sorted(out, key=lambda s: s[1][3]))


# ---------------------------------------------------------------- things and their shadows
def shade(alpha, lean=.34, squash=.26, soft=.022, dark=.34, foot=None, legs=False):
    """The shadow a standing thing casts on the ground toward the lower right, from its own outline (h x w alpha 0-1): the same size, 0-1. The outline needs about 40 + .45 x its
    height of empty margin all round, or the shadow has a straight cut edge (`stand` and `cast` give it that). `legs`: a thing on thin legs seems to float, for they vanish in the
    soft shadow: a dark touch under each foot, their own shadow crisp, the body's drawn nearer to them."""
    h, w = alpha.shape; fy = h - 1 if foot is None else foot; squash = squash * .72 if legs else squash; y, x = np.mgrid[0:h, 0:w].astype(float); up = (fy - y) / squash
    src_y = fy - np.abs(up) * np.where(y > fy, 1, .55); src_x = x - np.abs(up) * lean * np.where(y > fy, 1, 0) - np.where(y > fy, 0, up * lean * .2)
    a = nd.map_coordinates(alpha, [src_y, src_x], order=1, cval=0); a = np.maximum(a * (y > fy - .02 * h), 0); base = np.clip(nd.gaussian_filter(np.maximum(a, 0), max(h, w) * soft) * dark * 1.5, 0, dark)
    if not legs: return base
    tall = fy - np.where(alpha.max(1) > .5)[0][0]; near = np.clip(1.6 - (y - fy) / (squash * tall * .22), 0, 1); crisp = np.clip(nd.gaussian_filter(a, tall * .014) * 1.5, 0, 1) * near
    under = nd.shift(np.where(y > fy - .10 * tall, alpha, 0), (.030 * tall, .020 * tall), order=1); under = np.clip(nd.gaussian_filter(under, (tall * .014, tall * .030)) * 1.9, 0, 1); return np.maximum(base, dark * np.maximum(crisp, 1.3 * under))


def cast(im, foot, dark=.34, tint=GRASS, legs=False, margin=.42):
    """The shadow of the picture `im` as a picture of its own (for a sheet: a thing that moves leaves its shadow on the ground), and its foot."""
    pad = 40 + int(margin * im.height); a = np.pad(np.asarray(im.getchannel('A')).astype(np.float32) / 255, pad); s = shade(a, foot=foot[1] + pad, dark=dark, legs=legs); return Image.fromarray(np.dstack([np.full(a.shape, c) for c in tint] + [s * 255]).astype(np.uint8), 'RGBA'), (foot[0] + pad, foot[1] + pad)


def stand(paper, props, name, x, y, k=1.0, mirror=False, dark=.34, tint=GRASS, legs=False, stands=True):
    """The prop `name` of `props` (`sheet.Props`) on the paper, its foot at (x, y), at `k` of its size, its shadow `dark` (0: none, for what lies in the ground)."""
    im, fx, fy = props.sized(name, k, mirror)
    if dark: s, (sx, sy) = cast(im, (fx, fy), dark, tint, legs); paper.lay(s, x - sx, y - sy)
    paper.lay(im, x - fx, y - fy, stands)


# ---------------------------------------------------------------- light
def _lit(n, m, k, col): return Image.fromarray(np.dstack([np.full((m, n), c, np.uint8) for c in col] + [(np.clip(k, 0, 1) * 255).astype(np.uint8)]), 'RGBA')


def glow(n, col=(255, 244, 190), power=1.7, m=None):
    """A round light `n` pixels wide (`m` high: a flat one), full in its middle, nothing at its edge; the greater `power`, the smaller its heart. In a dark colour it is a soft shade."""
    m = m or n; y, x = np.mgrid[0:m, 0:n] + .5; return _lit(n, m, np.clip(1 - np.hypot((x - n / 2) / (n / 2), (y - m / 2) / (m / 2)), 0, 1) ** power, col)


def rays(n, count=12, col=(255, 236, 150), dark=200 / 255, up=False):
    """`count` rays round the middle of a picture `n` wide; `up`: only upward, as out of a box. On a cool bright ground yellow turns grey-green: take a paler gold, (255, 240, 176)."""
    y, x = np.mgrid[0:n, 0:n] + .5; r = np.hypot(x - n / 2, y - n / 2) / (n / 2); a = np.arctan2(y - n / 2, x - n / 2); k = np.clip(.5 + 2.2 * np.cos(a * count), 0, 1) * np.clip(1 - r, 0, 1) ** 1.05 * np.clip(r * 6, 0, 1)
    return _lit(n, n, (k * np.clip((.30 - np.sin(a)) / .5, 0, 1) if up else k) * dark, col)
