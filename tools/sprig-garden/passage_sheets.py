"""Sprig's Garden's passage between gardens (the owner's word of 2026-12-23: "in Ladybug Match there is a custom passage now, and
we need a passage made for this mini-game"; of three shown he took the first, "dig through", and of three coverings the slide): its
prepared pictures. Earth slides down over the page, a wooden sign stands in it with the next garden, and the trowel digs that
garden out. Everything is cut from the owner's own pictures (the bed's tile and the trowel in source/, the wooden frame, the
plank, the flowered sign, Droplet Drop's leaf, the gems and the wooden sprout chest) or painted here as earth in the hues of his
tile: a height field lit from the upper left over a soil of his four tones. The earth has no small round pits, and nothing in these
pictures is a round hole with a rim (his word on the first covering).

Writes into client/Assets/Bloomlings/Art/Decor/Resources/Decor/:
  garden-passage-earth.jpg   the face of the earth, covering the screen: stones, two roots, buried crystals
  garden-passage-edges.png   the earth's broken edges, 3/4 of their size on the page: the slide's two tongues, the trench's four sides
  garden-passage.png         the sheet: clods, the heap, the welt round the blade, the trowel stood upright and its shade, the
                             sign's board, plank and post, its flowers, sprouts, the beetle and its leg, the chest, a puff
and the cells with their anchors to the kit's SprigGardenPassageSheet.cs. The same bytes every run (fixed seeds, no clock).

Usage: python3 -I tools/sprig-garden/passage_sheets.py
"""
import hashlib, math, os
import cv2
import numpy as np
from PIL import Image, ImageDraw

cv2.setNumThreads(1)
HERE = os.path.dirname(os.path.abspath(__file__)) + '/'
REPO = os.path.normpath(HERE + '../..') + '/'
SRC = HERE + 'source/'
DEC = REPO + 'client/Assets/Bloomlings/Art/Decor/Resources/Decor/'
CHEST = REPO + 'tools/earth-day/source/Extras/sprout_closed.png'
OUT = DEC
KIT = REPO + 'client/Assets/Bloomlings/UI/Design/SprigGardenPassageSheet.cs'


# ================================================================ small tools: straight alpha, RGB, 0..1

def load(path):
    a = cv2.imread(path, cv2.IMREAD_UNCHANGED)
    if a.shape[2] == 3: a = np.dstack([a, np.full(a.shape[:2], 255, a.dtype)])
    return cv2.cvtColor(a, cv2.COLOR_BGRA2RGBA).astype(np.float32) / 255


def blur(a, s): return cv2.GaussianBlur(a.astype(np.float32), (0, 0), s) if s > .2 else a.astype(np.float32)


def shift(a, dx, dy): return cv2.warpAffine(a, np.float32([[1, 0, dx], [0, 1, dy]]), (a.shape[1], a.shape[0]), borderMode=cv2.BORDER_REPLICATE)


def premul(a): return np.dstack([a[..., :3] * a[..., 3:], a[..., 3:]])


def straight(p): return np.dstack([np.clip(p[..., :3] / np.maximum(p[..., 3:], 1e-5), 0, 1), np.clip(p[..., 3:], 0, 1)])


def over(bot, top):
    a = top[..., 3:] + bot[..., 3:] * (1 - top[..., 3:])
    return np.dstack([(top[..., :3] * top[..., 3:] + bot[..., :3] * bot[..., 3:] * (1 - top[..., 3:])) / np.maximum(a, 1e-5), a])


def scaled(im, w, h): return straight(cv2.resize(premul(im), (int(w), int(h)), interpolation=cv2.INTER_AREA if w < im.shape[1] else cv2.INTER_CUBIC))


def trim(im, eps=.012):
    ys, xs = np.nonzero(im[..., 3] > eps)
    return im[ys.min():ys.max() + 1, xs.min():xs.max() + 1], xs.min(), ys.min()


def noise(h, w, cell, seed, octaves=1, gain=.5):
    out = np.zeros((h, w), np.float32); amp = 1; tot = 0
    for o in range(octaves):
        c = max(2, cell / 2 ** o)
        r = np.random.RandomState(seed + o * 17).rand(int(h / c) + 4, int(w / c) + 4).astype(np.float32) * 2 - 1
        big = cv2.resize(r, None, fx=c, fy=c, interpolation=cv2.INTER_CUBIC)
        out += big[int(c):int(c) + h, int(c):int(c) + w] * amp; tot += amp; amp *= gain
    return out / tot


def grid(h, w): return np.mgrid[0:h, 0:w].astype(np.float32)


def rounded(w, h, r, soft=1.0):
    yy, xx = grid(h, w) + .5
    return np.clip((r - np.hypot(np.maximum(np.abs(xx - w / 2) - (w / 2 - r), 0), np.maximum(np.abs(yy - h / 2) - (h / 2 - r), 0))) / soft + .5, 0, 1)


def place(dst, src, x, y, scale=1.0, turn=0.0, shadow=.5, sh=(2, 7, 7), shade=(.24, .075, .015)):
    """src laid on dst with its middle at (x, y), turned counter-clockwise, with a soft shade under it."""
    h, w = src.shape[:2]; M = cv2.getRotationMatrix2D((w / 2, h / 2), turn, scale)
    c = int(math.ceil(math.hypot(w, h) * scale / 2 + sh[2] * 3 + 8)); M[0, 2] += c - w / 2; M[1, 2] += c - h / 2
    pm = premul(src)
    if scale < .6: pm = blur(pm, .35 / scale)
    s = np.clip(cv2.warpAffine(pm, M, (2 * c, 2 * c), flags=cv2.INTER_CUBIC, borderValue=0), 0, 1); lay = np.zeros_like(s)
    if shadow:
        a = cv2.warpAffine(blur(s[..., 3], sh[2]) * shadow, np.float32([[1, 0, sh[0]], [0, 1, sh[1]]]), (2 * c, 2 * c)); lay = np.dstack([np.float32(shade) * a[..., None], a])
    lay = lay * (1 - s[..., 3:]) + s
    X, Y = int(round(x)) - c, int(round(y)) - c
    x0, y0, x1, y1 = max(0, X), max(0, Y), min(dst.shape[1], X + 2 * c), min(dst.shape[0], Y + 2 * c)
    if x1 <= x0 or y1 <= y0: return
    L, D = lay[y0 - Y:y1 - Y, x0 - X:x1 - X], dst[y0:y1, x0:x1]
    a = L[..., 3:] + D[..., 3:] * (1 - L[..., 3:])
    dst[y0:y1, x0:x1] = np.dstack([(L[..., :3] + D[..., :3] * D[..., 3:] * (1 - L[..., 3:])) / np.maximum(a, 1e-5), a])


def nine(im, w, h, border, scale=1.0):
    """A 9-slice of im at w x h, its border (px of im) drawn at scale."""
    H, W = im.shape[:2]; b, d = border, int(border * scale); pm = premul(im); out = np.zeros((h, w, 4), np.float32)
    sx, sy, dx, dy = [0, b, W - b, W], [0, b, H - b, H], [0, d, w - d, w], [0, d, h - d, h]
    for j in range(3):
        for i in range(3):
            c = pm[sy[j]:sy[j + 1], sx[i]:sx[i + 1]]; ww, hh = dx[i + 1] - dx[i], dy[j + 1] - dy[j]
            if ww > 0 and hh > 0: out[dy[j]:dy[j + 1], dx[i]:dx[i + 1]] = cv2.resize(c, (ww, hh), interpolation=cv2.INTER_AREA if ww < c.shape[1] or hh < c.shape[0] else cv2.INTER_LINEAR)
    return straight(out)


# ================================================================ the earth: the owner's tile's soil, one painter for all of it

TILE = load(SRC + 'tile.png')
ROCKS = [(96, 84), (84, 74), (80, 70), (88, 80), (34, 28), (54, 44), (32, 24), (27, 23), (28, 23)]        # half axes, the sizes of his tile's stones
CUT = {}


def rock(i):
    """A stone lying in the earth: grey and beige, angular, matt. His tile's own are round, glossy and the colour of skin."""
    if i in CUT: return CUT[i]
    a, b = ROCKS[i]; n = int(a * 3); hgt, M = np.zeros((n, n), np.float32), np.zeros((n, n), np.float32); rs = np.random.RandomState(500 + i)
    block(hgt, M, n / 2, n / 2, a * 1.16, 4000 + i * 13, .50, b / a, 0, 0); block(hgt, M, n / 2 + a * rs.uniform(-.3, .3), n / 2 + b * .2, a * .72, 4100 + i * 13, .50, b / a, a * .10, 0)
    c = np.float32((.735, .665, .575)) * (1 + .09 * noise(n, n, max(5, a * .5), 60 + i, 2) + .05 * noise(n, n, 6, 70 + i))[..., None]
    CUT[i] = np.dstack([paint(hgt, M, np.clip(c, 0, 1), bump=.75, ao=.35, gloss=0, edge=.30, smooth=1.3), M]); return CUT[i]


LIGHT = np.array([-.42, -.74, .62]); LIGHT = LIGHT / np.linalg.norm(LIGHT)
WARM = np.float32([1.0, .74, .42])
SHADE = (.25, .08, .02)
# the tile's own four tones, a step lighter and warmer than in the beds: a second of earth from edge to edge must not weigh
DARK, MID, LIT, TOP = [np.float32(c) / 255 for c in ((168, 68, 28), (204, 94, 38), (226, 116, 50), (244, 146, 76))]


def paint(height, mask, rgb, bump=1.0, ao=.55, gloss=.22, edge=.35, smooth=2.0, light=None):
    """rgb lit by a height field (px): a soft light from the upper left, warm highlights, dark creases, a darker edge."""
    gy, gx = np.gradient(blur(height, smooth)); n = np.dstack([-gx * bump, -gy * bump, np.ones_like(gx)]); n /= np.linalg.norm(n, axis=2, keepdims=True)
    l = (n * (LIGHT if light is None else light)).sum(2); base = LIGHT[2]
    d = np.where(l > base, 1 + .42 * (l - base) / (1 - base), .34 + .66 * np.clip(l / base, 0, 1))
    crease = np.clip((blur(height, 14) - height) / 16, 0, 1) * mask; inner = np.clip((blur(mask, 7) - .5) * 2, 0, 1)
    out = rgb * (d * (1 - ao * crease) * (1 - edge * (1 - inner)))[..., None]
    return np.clip(out + WARM * (np.clip((l - .86) / .14, 0, 1) ** 1.6 * gloss)[..., None], 0, 1).astype(np.float32)


def block(H, M, cx, cy, r, seed, tall=.62, squash=.86, depth=0.0, knobs=0):
    """A broken clod: five to seven straight sides, a slanted top, chipped: earth that was dug, not kneaded."""
    rs = np.random.RandomState(seed); q = int(r * 1.5); x0, x1, y0, y1 = max(0, int(cx) - q), min(H.shape[1], int(cx) + q), max(0, int(cy) - q), min(H.shape[0], int(cy) + q)
    if x1 <= x0 or y1 <= y0: return
    yy, xx = np.mgrid[y0:y1, x0:x1].astype(np.float32); u, v = (xx - cx) / r, (yy - cy) / (r * squash); n = rs.randint(5, 8); d = np.full(u.shape, 9, np.float32); turn = rs.uniform(0, 6.3)
    chip = noise(y1 - y0, x1 - x0, max(6, r * .34), seed + 3, 2) * .10
    for i in range(n): a = turn + (i + rs.uniform(-.28, .28)) * 2 * math.pi / n; d = np.minimum(d, rs.uniform(.70, 1.0) - (u * math.cos(a) + v * math.sin(a)))
    d = d + chip; tx, ty = rs.uniform(-.22, .22), rs.uniform(-.22, .22); top = .56 + u * tx + v * ty
    z = np.minimum(d * 1.45, top)
    for _ in range(2): a = rs.uniform(0, 6.3); z = np.minimum(z, rs.uniform(.62, .9) - (u * math.cos(a) + v * math.sin(a)) * .55)
    z = depth + (z + chip * .5) * r * tall / .56 * .8; up = (z > H[y0:y1, x0:x1]) & (d > 0)
    H[y0:y1, x0:x1] = np.where(up, z, H[y0:y1, x0:x1]); M[y0:y1, x0:x1] = np.maximum(M[y0:y1, x0:x1], np.clip(d * r / 1.5 + .5, 0, 1))
    for k in range(knobs): a, c = rs.uniform(0, 6.3), rs.uniform(.2, .75) * r; block(H, M, cx + math.cos(a) * c, cy + math.sin(a) * c * squash, r * rs.uniform(.26, .42), seed * 7 + k + 1, tall, squash, depth + r * tall * rs.uniform(.35, .6))


def ridges(W, H, step, seed, bend=1.25, bumps=.34):
    """Soft scalloped ridges one under another, as in his tile."""
    y = grid(H, W)[0]; f = y / step + bend * noise(H, W, step * 3.4, seed, 2) + .8 * noise(H, W, step * 1.3, seed + 7); f = f + bumps * np.abs(noise(H, W, step * .62, seed + 3))
    s = f - np.floor(f); lip = np.clip(s / .09, 0, 1); a = np.clip(noise(H, W, step * 2.2, seed + 11, 2) * 2.1 + .52, 0, 1)
    return lip * np.clip(1 - s, 0, 1) ** 1.5 * a, (1 - lip) * a


def soil(W, H, seed=3, scale=1.0):
    s1, l1 = ridges(W, H, 128 * scale, seed); s2, l2 = ridges(W, H, 62 * scale, seed + 40, .9, .5)
    v = .52 + .26 * noise(H, W, 330 * scale, seed + 80, 2) + .26 * noise(H, W, 90 * scale, seed + 90, 3) - .50 * s1 - .26 * s2 + .22 * l1 + .10 * l2
    v = np.clip(blur(v, 1.6 * scale), 0, 1)[..., None]
    c = np.where(v < .4, DARK + (MID - DARK) * (v / .4), np.where(v < .72, MID + (LIT - MID) * ((v - .4) / .32), LIT + (TOP - LIT) * ((v - .72) / .28)))
    return np.clip(c * (1 + noise(H, W, 5, seed + 9, 2) * .020 + noise(H, W, 22, seed + 10, 2) * .03)[..., None], 0, 1).astype(np.float32)


def bank(W, H, seed, tall=1.0, sizes=(13, 34), n=16, crown=.30, sink=.42, light=None):
    """Earth heaped up against something: a crumbling upper edge, its foot melting into the soil round it."""
    rs = np.random.RandomState(seed); yy, xx = grid(H, W); u = (xx - W / 2) / (W / 2)
    top = H * (crown + (1 - crown) * .62 * np.abs(u) ** 2.2) + noise(H, W, 46, seed) * 12 + noise(H, W, 19, seed + 1) * 4
    d = np.minimum(yy - top, (1 - np.abs(u)) * W * .30); M = np.clip(d / 1.6 + .5, 0, 1)
    hgt = 30 * tall * np.clip(d / 46, 0, 1) ** .6 * (d > 0) + noise(H, W, 40, seed + 2, 2) * 7
    for i in range(n):
        v = (i + rs.uniform(.2, .8)) / n * 2 - 1; r = rs.uniform(*sizes) * (1.1 - .45 * abs(v))
        block(hgt, M, W / 2 + v * W * .43, H * (crown + (1 - crown) * .62 * abs(v) ** 2.2) + r * rs.uniform(.15, .8), r, seed * 50 + i, .6, .86, 22 * tall + rs.uniform(-6, 12))
    for i in range(n):
        v = rs.uniform(-1, 1) * .8; r = rs.uniform(sizes[0] * .6, sizes[1] * .55)
        block(hgt, M, W / 2 + v * W * .45, H * (crown + .12 + (1 - crown) * .62 * abs(v) ** 2.2 + rs.uniform(0, .26)), r, seed * 50 + 100 + i, .7, .86, 28 * tall)
    c = paint(hgt, M, soil(W, H, seed + 1) * 1.02, bump=.80, ao=.5, gloss=.14, edge=.30, smooth=1.8, light=light)
    f = np.clip((1.0 - yy / H) / sink + noise(H, W, 40, seed + 4) * .25, 0, 1) * np.clip((1 - np.abs(u)) / .16, 0, 1) * np.clip((H - 1 - yy) / (H * .20), 0, 1); f = f * f * (3 - 2 * f)
    sh = np.zeros((H, W, 4), np.float32); sh[..., :3] = SHADE; sh[..., 3] = np.clip(blur(shift(M, 0, 6), 12) * .5 * f, 0, 1)
    return over(sh, np.dstack([c, M * f]))


# ================================================================ the pictures

CELLS = {}                                                          # name -> (picture, anchor x, anchor y, page px a picture px)


def cell(name, im, ax, ay, scale=1.0):
    """A cell for the sheet, trimmed; its anchor (px in im) stays where it was on the picture."""
    t, x, y = trim(im); CELLS[name] = (t, ax - x, ay - y, scale)


def tube(W, H, pts, r0, r1, seed=0, knots=0.0):
    """A bent tube through pts, r0 thick at its start to r1 at its end: height, mask and how far along each pixel is."""
    hgt, M, U = np.zeros((H, W), np.float32), np.zeros((H, W), np.float32), np.zeros((H, W), np.float32); P = np.float32(pts); n = len(P); t = np.linspace(0, n - 1, 260)
    E = np.vstack([2 * P[0] - P[1], P, 2 * P[-1] - P[-2]])           # a Catmull-Rom curve
    i = np.minimum(t.astype(int), n - 2); f = (t - i)[:, None]; a, b, c, d = E[i], E[i + 1], E[i + 2], E[i + 3]
    cs = .5 * (2 * b + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f ** 2 + (3 * b - a - 3 * c + d) * f ** 3)
    kn = np.interp(t, np.arange(n), np.random.RandomState(seed).uniform(-1, 1, n)) * knots; yy, xx = grid(H, W)
    for j, (x, y) in enumerate(cs):
        u = j / (len(cs) - 1); r = (r0 + (r1 - r0) * u) * (1 + kn[j]); q = int(r + 3); a, b, c, e = max(0, int(x) - q), min(W, int(x) + q + 1), max(0, int(y) - q), min(H, int(y) + q + 1)
        if b <= a or e <= c: continue
        d = np.hypot(xx[c:e, a:b] - x, yy[c:e, a:b] - y); z = np.sqrt(np.clip(r * r - d * d, 0, None)); up = z > hgt[c:e, a:b]
        U[c:e, a:b] = np.where(up, u, U[c:e, a:b]); hgt[c:e, a:b] = np.where(up, z, hgt[c:e, a:b]); M[c:e, a:b] = np.maximum(M[c:e, a:b], np.clip(r - d + .5, 0, 1))
    return hgt, M, U


def root(W, H, strands, seed):
    """A root with its side roots, in the hue of the owner's wooden frame, grained along itself."""
    out = np.zeros((H, W, 4), np.float32)
    for k, (pts, r0, r1) in enumerate(strands):
        h, m, u = tube(W, H, pts, r0, r1, seed + k, .16); g = noise(H, W, 9, seed + k, 2) * .5 + noise(H, W, 34, seed + k + 5) * .5
        c = np.float32([.95, .66, .38]) * (1 + np.sin(u * 95 + g * 5) * .05 + g * .10)[..., None]
        lay = np.dstack([paint(h * 1.1, m, c, bump=.8, ao=.3, gloss=.25, edge=.50, smooth=1.6), m]); sh = np.zeros_like(lay); sh[..., :3] = SHADE; sh[..., 3] = np.clip(blur(shift(m, 2, 9), 8) * .6, 0, 1)
        out = over(out, over(sh, lay))
    return out


EARTH_W, EARTH_H = 1080, 2340


# where the face's stones lie: middle, which, size, turn. The kit knows them too (SprigGardenPassageSheet.Stones), so that no crumb flies across one
STONES = ((330, 190, 1, 1.0, 12), (100, 830, 3, .95, 0), (1000, 1420, 2, .9, 14), (70, 1610, 2, .85, -12), (945, 1690, 3, .8, 20), (610, 2190, 1, 1.0, -8), (1015, 2230, 3, .9, 0), (90, 2260, 1, .8, 20),
          (560, 120, 3, .75, -10), (80, 240, 2, .8, 6), (345, 1935, 5, 1.0, 0), (720, 330, 5, 1.0, 14), (60, 1060, 5, .9, 0), (1035, 1230, 6, 1.1, 0), (470, 2010, 5, .9, 20), (760, 2250, 4, 1.2, 0),
          (470, 330, 6, 1.2, 0), (235, 350, 8, 1.2, 0), (185, 1420, 4, 1.0, 0), (820, 1840, 6, 1.1, 0), (70, 1290, 4, 1.2, 10), (215, 700, 8, 1.2, 0), (980, 660, 4, 1.1, 0), (610, 470, 7, 1.0, 0), (1000, 1890, 8, 1.2, 0), (250, 1850, 4, 1.0, 0))


def earth():
    """The face of the earth: his soil, its light in the middle where the sign stands, stones, two roots, buried crystals."""
    W, H = EARTH_W, EARTH_H; out = np.dstack([soil(W, H, 77), np.ones((H, W), np.float32)])
    place(out, root(620, 620, [([(600, -30), (520, 90), (400, 150), (330, 250), (210, 300), (120, 400)], 34, 5), ([(400, 150), (300, 130), (220, 170), (150, 150)], 17, 3), ([(335, 245), (350, 340), (300, 420), (320, 500)], 16, 3)], 5), 850, 215, 1, 0, 0)
    place(out, root(520, 420, [([(-30, 60), (90, 110), (200, 90), (300, 170), (420, 190), (490, 260)], 28, 4), ([(200, 92), (240, 190), (200, 270), (250, 350)], 15, 3)], 15), 170, 2055, 1, 0, 0)
    gems = load(DEC + 'garden-gems.png'); order = {'cyan': 0, 'yellow': 1, 'blue': 2, 'pink': 3, 'orange': 4, 'violet': 5, 'green': 6}

    def bury(cells, x, y, turn, size, name):
        """Crystals in a dark socket, the earth heaped over their feet."""
        q = int(size * 3.4); s = np.zeros((q, q, 4), np.float32); i = order[name]; g = gems[4:180, 4 + 184 * i:180 + 184 * i]
        for c, r in cells: place(s, g, q / 2 + c * size, q / 2 + r * size, size / 172, 0, 0)
        sock = np.zeros_like(s); sock[..., :3] = (.24, .07, .025); sock[..., 3] = np.clip(blur(cv2.dilate(s[..., 3], np.ones((21, 21))), 8) * .9, 0, 1)
        place(out, sock, x, y, 1, turn, 0); place(out, s, x, y, 1, turn, 0)
    bury([(-.5, .15), (.5, .15)], 165, 470, 24, 128, 'blue'); place(out, bank(400, 210, 3), 150, 562, 1, 16, 0)
    bury([(0, 0)], 985, 1010, -20, 134, 'pink'); place(out, bank(320, 190, 5), 1003, 1102, 1, -14, 0)
    bury([(-.5, 0), (.5, 0)], 850, 2010, -14, 130, 'yellow'); place(out, bank(440, 210, 8), 862, 2106, 1, -10, 0)
    bury([(0, 0)], 400, 2205, 16, 124, 'green'); place(out, bank(300, 180, 12), 394, 2287, 1, 10, 0)
    for x, y, k, s, t in STONES: place(out, rock(k), x, y, s, t, .5)
    yy, xx = grid(H, W); d = np.hypot((xx - 540) / 800, (yy - 1210) / 1500)                     # one warm light in the middle; only the edges fall away
    glow = np.exp(-(d / .52) ** 2)[..., None]; fall = np.clip((d - .52) / .60, 0, 1) ** 1.5
    c = out[..., :3]; c = c + (np.float32([1, .76, .44]) - c) * glow * .20; c = c * (1.02 - .44 * fall)[..., None] * (1 + np.float32([-.01, -.07, -.03]) * fall[..., None])
    write_jpg('garden-passage-earth.jpg', c)


# ================================================================ earth that was dug, not kneaded: the slide, the trench's edges, the clods

def tuft(seed, n=11, W=130, H=110, tall=1.0):
    """A tuft of the garden's lawn, torn off with its earth."""
    q = 4; rs = np.random.RandomState(seed); im = Image.new('RGBA', (W * q, H * q)); d = ImageDraw.Draw(im); lay = []
    for i in range(n):
        x = W / 2 + rs.uniform(-.20, .20) * W; a = (x - W / 2) / (W * .2) * 34 + rs.uniform(-16, 16); lay.append((rs.uniform(.55, 1) * H * .78 * tall * (1 - abs(a) / 120), x, a, rs.uniform(5, 8.5), rs.uniform(0, 1)))
    for L, x, a, w, tone in sorted(lay, key=lambda v: -v[0]):
        t, y = math.radians(a), H * .93; bx, by = x + math.sin(t) * L * .5, y - math.cos(t) * L * .55; ex, ey = x + math.sin(t * 1.5) * L, y - math.cos(t * 1.4) * L; c = np.array((104, 168, 20)) * (1 - tone) + np.array((166, 214, 40)) * tone
        def leaf(k0, k1): return [(x * q - w * q * k0, y * q), (bx * q - w * q * k0 * .8, by * q), (ex * q, ey * q), (bx * q + w * q * k1 * .8, by * q), (x * q + w * q * k1, y * q)]
        d.polygon([(px + (1.6 * q if j > 2 else -1.6 * q if j < 2 else 0), py) for j, (px, py) in enumerate(leaf(.5, .5))], fill=(52, 104, 12, 255)); d.polygon(leaf(.5, .5), fill=tuple(int(v) for v in c) + (255,)); d.polygon(leaf(-.08, .5), fill=tuple(int(v * .82) for v in c) + (255,))
    return np.asarray(im.resize((W, H), Image.LANCZOS), np.float32) / 255


def dress(out, spots, seed):
    """Tufts and root ends on the earth: what tells it from anything else that is brown. No stones here: clods and crumbs fly over it."""
    rs = np.random.RandomState(seed)
    for kind, x, y, s, t in spots:
        if kind == 'g': place(out, tuft(int(seed * 31 + x), 12), x, y, s, t, .45, (3, 6, 5))
        elif kind == 'r': r = root(260, 200, [([(20, 170), (80, 120), (140, 110), (220, 40)], 10, 3), ([(110, 115), (150, 150), (205, 150)], 6, 2)], int(x)); place(out, r, x, y, s, t, 0)


def body(M, hgt, W, H, seed, low=.42, bright=1.03, edge=.30, gloss=.30, tint=None):
    """Painted earth of a height field, its lower sides turned from the light."""
    c = paint(hgt, M, soil(W, H, seed) * (np.float32(tint) if tint else bright), bump=.70, ao=.48, gloss=gloss, edge=edge, smooth=1.7)
    under = np.clip(blur(M, 4) - blur(shift(M, 0, -46), 20), 0, 1) * M; return np.clip(c * (1 - low * under[..., None] ** 1.1 * np.float32([.84, 1.0, 1.05])), 0, 1)


def with_shade(c, M, dx, dy, soft, k):
    H, W = M.shape; sh = np.zeros((H, W, 4), np.float32); sh[..., :3] = SHADE; sh[..., 3] = np.clip(blur(shift(M, dx, dy), soft), 0, 1) * k
    return over(sh, np.dstack([c, M]))


EDGE_K = .75                                                         # the slide's front and the trench's lips are kept at three quarters of their size on the page
EDGES, FEET, REACH = {}, {}, {}                                                 # name -> (picture, anchor x, anchor y); a front's foot along its width, page px under its anchor; how far a lip's solid earth reaches into the trench and out of it, along its length


def profile(im, ay, n=48):
    """How far down a front's earth reaches, in the middle of n equal parts of its width (page px under its anchor): what of the page it covers."""
    a = im[..., 3] > .6; h, w = a.shape; low = np.where(a.any(0), h - 1 - np.argmax(a[::-1], 0), -1).astype(np.float32)
    return [round((float(np.median(low[int(i * w / n):max(int(i * w / n) + 1, int((i + 1) * w / n))])) - ay) / EDGE_K) for i in range(n)]


def front(name, W, H, prof, side, seed, spots):
    """A tongue of the slide: its uneven front below, crumbling sides, its top edge crumbling over the earth behind."""
    yy, xx = grid(H, W); rs = np.random.RandomState(seed); px, py = zip(*prof); yf = np.interp(np.arange(W), px, py).astype(np.float32); yf = cv2.blur(yf[None], (61, 1))[0][None] + noise(H, W, 74, seed, 2) * 30 + noise(H, W, 24, seed + 1, 2) * 9
    d = yf - yy
    if side[0]: d = np.minimum(d, xx - side[0] + noise(H, W, 90, seed + 2, 2) * 44)
    if side[1]: d = np.minimum(d, W - side[1] - xx + noise(H, W, 90, seed + 3, 2) * 44)
    M = np.clip(d / 1.6 + .5, 0, 1); hgt = 70 * np.clip(d / 120, 0, 1) ** .6 * (d > 0) + noise(H, W, 60, seed + 4, 2) * 10
    y_at = lambda x: float(yf[0, int(min(W - 1, max(0, x)))]); i = 0; x = side[0] or -10
    while x < W - (side[1] or -10):                                  # the biggest at the front, unlike each other, some hanging over it
        r = rs.choice([30, 44, 60, 78, 96], p=[.20, .25, .25, .18, .12]); block(hgt, M, x, y_at(x) - r * rs.uniform(-.25, .8), r, seed * 100 + i, .62, .86, rs.uniform(0, 26), 2); i += 1; x += r * rs.uniform(.9, 2.0)
    for q, at in ((0, side[0]), (1, W - side[1])):                    # down the tongue's free side too
        if side[q]:
            y = H * .20
            while y < y_at(at) - 20: r = rs.uniform(22, 66); block(hgt, M, at + rs.uniform(-.3, .3) * r + (r * .3 if q == 0 else -r * .3), y, r, seed * 100 + 700 + int(y), .62, .86, rs.uniform(0, 20), 1); y += r * rs.uniform(1.0, 2.6)
    for j in range(60):                                              # and behind it, fewer and fewer
        x = rs.uniform(side[0] or 0, W - (side[1] or 0)); u = rs.uniform(0, 1) ** 1.7; block(hgt, M, x, y_at(x) - 60 - u * (H * .62), rs.uniform(16, 54) * (1.1 - .5 * u), seed * 100 + 300 + j, .7, .86, 40 + rs.uniform(0, 30), 1)
    out = np.dstack([body(M, hgt, W, H, seed + 6, .26, 1.03, .20), M]); dress(out, spots, seed); f = np.clip((yy - 110 + noise(H, W, 90, seed + 9, 2) * 70 + noise(H, W, 24, seed + 10, 2) * 12) / 2, 0, 1)
    M2 = out[..., 3]; res = with_shade(out[..., :3], M2, 6, 34, 26, .36); res[..., 3] *= f
    t, x, y = trim(scaled(res, W * EDGE_K, H * EDGE_K), .006); EDGES[name] = (t, W / 2 * EDGE_K - x, H / 2 * EDGE_K - y); FEET[name] = profile(t, H / 2 * EDGE_K - y)


def fronts():
    """The slide's two tongues, the left one the longer; together they are wider than the page."""
    front('slide-left', 960, 1120, ((0, 905), (150, 985), (320, 1000), (450, 940), (590, 800), (760, 700), (960, 560)), (0, 40), 7, [('g', 180, 800, 1.2, 12), ('g', 430, 830, 1.1, -10), ('g', 640, 560, 1.0, 20), ('g', 820, 470, 1.0, -8), ('r', 330, 330, 1.0, 10)])
    front('slide-right', 900, 960, ((0, 850), (130, 800), (270, 770), (400, 680), (560, 640), (700, 560), (900, 470)), (40, 0), 19, [('g', 610, 520, 1.2, -8), ('g', 250, 620, 1.0, 14), ('g', 800, 430, 1.0, 10)])


# the trench's four lips, page px at scale 1: each its soil SOIL_DEPTH px deep outside the hole's box, its broken edge a little in and out of the box's side; one end of each is finished, the other is cut where the next lies over it
SOIL_DEPTH = 230
def broken(n, seed, lo, hi, steps):
    """A side that was dug and gave way: straight pieces of very different lengths, set back and forward."""
    rs = np.random.RandomState(seed); x, xs, ys = -80, [], []; y = 0
    while x < n + 160: L = rs.choice(steps); y2 = rs.uniform(lo, hi); xs += [x, x + L * rs.uniform(.70, .92)]; ys += [y, y2]; x += L; y = y2 + rs.uniform(-.5, .5) * (hi - lo) * .7
    return np.interp(np.arange(n), xs, ys).astype(np.float32) + noise(8, n, 26, seed + 1, 2)[4] * 9


def crag(W, H, seed, sizes=(16, 58), n=170):
    """The cut's own face: packed broken earth, no two pieces alike."""
    rs = np.random.RandomState(seed); hgt, M = noise(H, W, 40, seed, 2) * 10, np.ones((H, W), np.float32)
    for i in range(int(n * W * H / 400000)): block(hgt, M, rs.uniform(0, W), rs.uniform(0, H), rs.uniform(*sizes), seed * 100 + i, .62, .80, rs.uniform(-4, 26), 1)
    return paint(hgt, M, soil(W, H, seed + 3) * np.float32((.80, .74, .74)), bump=.8, ao=.62, gloss=.10, edge=0, smooth=1.6)


def lip(side):
    """One side of the trench: soil that breaks off in pieces of every size over the cut's own dark face, tufts in it. It ends outward in crumbs with a hard edge, lying
    over whatever is there: a gem or a stone goes under it whole, it never fades."""
    seed = {'top': 131, 'left': 141, 'bottom': 151, 'right': 161}[side]; rs = np.random.RandomState(seed); flat = side in ('top', 'bottom'); L = 1660 if flat else 2060; D = SOIL_DEPTH + {'top': 260, 'left': 190, 'bottom': 110, 'right': 170}[side]
    W, H = (L, D) if flat else (D, L); yy, xx = grid(H, W); o = broken(L, seed, *{'top': (-12, 48, (70, 120, 190)), 'left': (-12, 78, (60, 110, 170)), 'bottom': (-12, 52, (80, 140, 210)), 'right': (-12, 58, (70, 130, 200))}[side])
    s = xx if flat else yy; q = {'top': yy, 'left': xx, 'bottom': H - yy, 'right': W - xx}[side]; end = s if side in ('left', 'bottom') else L - s          # q: px from the strip's outer side; end: px from its finished end
    e = (o[None] if flat else o[:, None]); d = SOIL_DEPTH + e - q                          # px of soil from the broken edge outward
    rim = np.minimum(q - 92 + noise(H, W, 90, seed + 7, 2) * 36, end - 60 + noise(H, W, 70, seed + 8, 2) * 40) + noise(H, W, 22, seed + 12, 2) * 11          # px inside its outer, crumbling edge
    d = d + noise(H, W, 34, seed + 2, 2) * 9; M = np.clip(np.minimum(d, rim) / 1.5 + .5, 0, 1); hgt = 20 * np.clip(d / 34, 0, 1) ** .7 * np.clip(rim / 46, 0, 1) ** .8 * (d > 0) + noise(H, W, 60, seed + 3, 2) * 7 * np.clip(rim / 60, 0, 1)
    last = 150                                                       # no loose clod so near the finished end
    far = lambda at: (at if side in ('left', 'bottom') else L - at) > last
    def spot(at, off): v = SOIL_DEPTH + float(o[int(min(L - 1, max(0, at)))]) - off; return {'top': (at, v), 'left': (v, at), 'bottom': (at, H - v), 'right': (W - v, at)}[side]
    x = 0; k = 0; big = {'top': .8, 'left': 1.0, 'bottom': .8, 'right': .85}[side]
    while x < L:                                                     # what sits loose at the edge: big and small, near and far apart
        r = rs.choice([16, 26, 40, 58, 80], p=[.26, .28, .22, .15, .09]) * big; a, b = spot(x, r * rs.uniform(-.35, 1.0)); z = rs.uniform(2, 18); far(x) and block(hgt, M, a, b, r, seed * 100 + k, .6, .86, z, 2 if r > 30 else 0); k += 1; x += r * rs.uniform(1.0, 3.4)
    for j in range(int(L / 26)): x = rs.uniform(0, L); a, b = spot(x, 30 + abs(rs.normal(0, 70))); r = rs.uniform(8, 30); far(x) and block(hgt, M, a, b, r, seed * 100 + 300 + j, .7, .86, 16, 0)
    for j in range(int(L / 34)): x = rs.uniform(0, L); a, b = spot(x, rs.uniform(110, 158)); r = rs.uniform(9, 26); far(x) and block(hgt, M, a, b, r, seed * 100 + 800 + j, .6, .86, 6, 0)          # and crumbs of it along its outer edge
    if side == 'right':                                              # what the blade threw out, in two untidy heaps
        for at, n, w in ((520, 20, 120), (1380, 30, 170)):
            for j in range(n): a, b = spot(at + rs.normal(0, w), 60 + abs(rs.normal(0, 50))); block(hgt, M, a, b, rs.uniform(14, 52), seed * 100 + 600 + at + j, .66, .86, 18 + rs.uniform(0, 22), 1)
    c = body(M, hgt, W, H, seed + 5, .20, 1.0, .20); out = np.dstack([c + (np.float32([1, .76, .44]) - c) * .07, M])                     # in the light the face has round the sign
    T = 138 if side == 'top' else 44; wall = np.zeros((H, W), np.float32); deep = np.zeros((H, W), np.float32); saw = noise(8, W, 46, seed + 9, 2)[4][None] * 26 if side == 'top' else 0
    for v in np.linspace(0, 1, 26): a = shift(M, 0, v * T); wall = np.maximum(wall, a); deep += a
    deep = 1 - np.clip(deep / 26, 0, 1); inn = np.clip((14 - d) / 8, 0, 1)
    if side == 'top':                                                # its foot breaks off too
        foot = yy - (SOIL_DEPTH + o[None] + T - 26 + saw + broken(W, seed + 40, -22, 26, (50, 90, 140))[None]); wall = wall * np.clip(.5 - foot / 1.5, 0, 1); deep = np.clip((yy - SOIL_DEPTH - o[None]) / T, 0, 1)
    face_ = crag(W, H, seed + 60) * (np.clip(deep / .20, .42, 1) * (1.04 - .42 * deep))[..., None]; lay = np.dstack([np.clip(face_, 0, 1), np.clip((blur(wall, 1.0) - .5) * 2 + .5, 0, 1) * inn])
    sh = np.clip(blur(shift(np.maximum(lay[..., 3], M * inn), 8, 20), 18), 0, 1) ** 1.2 * .46 * inn; out = over(over(np.dstack([np.full((H, W, 3), SHADE, np.float32), sh]), lay), out)
    out[..., 3] *= np.where(d > 0, 1, np.clip((end - 170 + noise(H, W, 40, seed + 13, 2) * 26) / 2, 0, 1))          # the cut's face ends at the corner
    tu = {'top': [('g', 300, 150, 1.0, 10), ('g', 1180, 160, .9, -12)], 'left': [('g', 150, 420, 1.0, 14), ('g', 170, 1240, .9, -8)], 'bottom': [('g', 700, H - 120, .9, 6)], 'right': [('g', W - 150, 560, 1.0, -14), ('g', W - 120, 1400, 1.0, 12)]}[side]
    dress(out, tu, seed); out = over(np.dstack([np.full((H, W, 3), SHADE, np.float32), np.clip(blur(shift(M, 2, 8), 7), 0, 1) * .34 * (rim > -40)]), out); EDGES['lip-' + side] = (scaled(out, int(W * EDGE_K), int(H * EDGE_K)), 0, 0)
    a = out[..., 3] > .9; a = {'top': a, 'left': a.T, 'bottom': a[::-1], 'right': a[:, ::-1].T}[side]                    # one row a px outward to inward, one column a px of its length
    rows = [np.nonzero(a[:, int((i + .5) * L / 48)])[0] for i in range(48)]; REACH[side] = [int(r.max()) - SOIL_DEPTH if len(r) else -SOIL_DEPTH for r in rows], [SOIL_DEPTH - int(r.min()) if len(r) else -SOIL_DEPTH for r in rows]


def beetle():
    """A small green beetle on its way over the earth: its body, one leg (drawn six times)."""
    q = 3; W, H = 190 * q, 150 * q; yy, xx = grid(H, W)
    def egg(cx, cy, a, b, t, c, tall=1.0, gloss=.5, edge=.55):
        t = math.radians(t); u, v = ((xx - cx * q) * math.cos(t) + (yy - cy * q) * math.sin(t)) / (a * q), (-(xx - cx * q) * math.sin(t) + (yy - cy * q) * math.cos(t)) / (b * q); r = np.hypot(u, v); m = np.clip((1 - r) * min(a, b) * q / 1.6 + .5, 0, 1); z = np.sqrt(np.clip(1 - r * r, 0, 1)) * min(a, b) * q * tall
        gy, gx = np.gradient(blur(z, 2)); n = np.dstack([-gx, -gy, np.ones_like(gx)]); n /= np.linalg.norm(n, axis=2, keepdims=True); l = (n * LIGHT).sum(2); k = .50 + .62 * np.clip(l, 0, 1); rim = np.clip((1 - r) / .20, 0, 1)
        col = np.float32(c) * k[..., None] * (1 - edge * (1 - rim) ** 1.5)[..., None]; col = col + gloss * np.clip((l - .90) / .10, 0, 1)[..., None] ** 1.5; return np.dstack([np.clip(col, 0, 1), m]), u, v, r
    dark = (.20, .13, .17); im = np.zeros((H, W, 4), np.float32); sh = np.clip(1 - np.hypot((xx - 88 * q) / (74 * q), (yy - 122 * q) / (15 * q)), 0, 1); im[..., :3] = SHADE; im[..., 3] = blur(np.clip(sh * 2, 0, 1), 9) * .5
    belly, *_ = egg(80, 98, 54, 22, 0, dark, .8, .1); im = over(im, belly)
    shell, u, v, r = egg(76, 76, 62, 44, -8, (.30, .72, .13), 1.05, .55); c = shell[..., :3]
    seam = np.exp(-((v + .30 - .62 * (u + .15) ** 2) / .030) ** 2) * (r < .97) * (u > -1); c = c * (1 - .50 * seam[..., None]) + np.float32((.62, .95, .30)) * (.24 * np.exp(-((v + .37 - .62 * (u + .15) ** 2) / .035) ** 2) * (r < .93))[..., None]
    for a, b, s in ((-.42, .28, .17), (.10, .46, .15), (.34, -.02, .14), (-.18, -.06, .12), (-.70, -.02, .11)): m = np.clip((1 - np.hypot((u - a) / s, (v - b) / (s * 1.25))) * 9, 0, 1) * (r < .96); c = c * (1 - .52 * m[..., None] * np.float32((1, .72, 1)))
    im = over(im, np.dstack([np.clip(c, 0, 1), shell[..., 3]]))
    big = Image.new('RGBA', (W * 2, H * 2)); dr = ImageDraw.Draw(big); k = 2 * q
    for x0, y0, x1, y1, x2, y2 in ((138, 58, 142, 38, 128, 24), (150, 58, 160, 42, 164, 26)):
        pts = [((1 - t) ** 2 * x0 + 2 * t * (1 - t) * x1 + t * t * x2, (1 - t) ** 2 * y0 + 2 * t * (1 - t) * y1 + t * t * y2) for t in np.linspace(0, 1, 26)]
        for x, y in pts: dr.ellipse([(x - 2.3) * k, (y - 2.3) * k, (x + 2.3) * k, (y + 2.3) * k], fill=(56, 38, 44, 255))
    ant = np.asarray(big.resize((W, H), Image.LANCZOS), np.float32) / 255; im = over(im, ant)
    for x, y in ((127, 23), (165, 25)): im = over(im, egg(x, y, 6.5, 6.5, 0, (.30, .20, .24), 1, .35)[0])
    im = over(im, egg(142, 80, 29, 27, 0, (.27, .18, .22), 1, .22)[0])
    big = Image.new('RGBA', (W * 2, H * 2)); dr = ImageDraw.Draw(big)
    def el(x, y, a, b, col): dr.ellipse([(x - a) * k, (y - b) * k, (x + a) * k, (y + b) * k], fill=col)
    for x, a in ((138, 9.5), (158, 7.5)): el(x, 75, a, 11, (252, 248, 236, 255)); el(x + 2.2, 76, a * .62, 7.4, (70, 38, 22, 255)); el(x + .4, 73, a * .24, 2.6, (255, 255, 255, 255))
    dr.arc([141 * k, 84 * k, 158 * k, 97 * k], 20, 150, fill=(250, 170, 130, 255), width=int(2.4 * k)); im = over(im, np.asarray(big.resize((W, H), Image.LANCZOS), np.float32) / 255)
    cell('beetle', scaled(im, 190, 150), 90, 118)
    leg = np.zeros((H, W, 4), np.float32); leg = over(leg, egg(60, 40, 6.5, 15, 0, (.27, .18, .22), 1, .2)[0]); leg = over(leg, egg(63, 58, 9.5, 6.5, 0, (.27, .18, .22), 1, .2)[0]); cell('leg', scaled(leg, 190, 150), 60, 28)


def turves():
    """The clods: broken blocks of earth, two with the lawn still on them, one with a root."""
    for k in range(5):
        N = 260; hgt, M = np.zeros((N, N), np.float32), np.zeros((N, N), np.float32); block(hgt, M, N / 2, N / 2, 92, 900 + k * 13, .74, [.80, .92, .74, .86, .80][k], 0, 4); c = body(M, hgt, N, N, 40 + k, .22, 1, .12, .12, (.90, .90, .92)); out = np.dstack([c, M])
        if k in (1, 3): dress(out, [('g', N / 2 - 26, N / 2 - 70, 1.0, 10), ('g', N / 2 + 24, N / 2 - 66, .9, -14)], 3 + k)
        if k == 4: dress(out, [('r', N / 2 + 70, N / 2 - 40, .7, 20)], 9)
        cell('turf%d' % (k + 1), with_shade(out[..., :3], out[..., 3], 2, 12, 9, .34), N / 2, N / 2)


HEAP_W, HEAP_H = 640, 300


def heaps():
    """The heap the sign's post stands in; the welt the blade pushes up."""
    m = bank(HEAP_W, HEAP_H, 17, 1.7, (22, 54), 13, .20, .40)
    cell('heap', m, HEAP_W / 2, HEAP_H * .34)
    t = math.radians(35); c, n = math.cos(t), math.sin(t); light = np.array([LIGHT[0] * c + LIGHT[1] * n, -LIGHT[0] * n + LIGHT[1] * c, LIGHT[2]])      # it is drawn turned with the blade
    cell('welt', bank(430, 230, 31, 1.5, (18, 42), 11, .20, .46, light), 215, 230 * .34)


def trowel():
    """The owner's trowel stood upright, its tip down, 640 px long; the same for its shade, a quarter of the size."""
    t = load(SRC + 'shovel.png'); h, w = t.shape[:2]; yy, xx = np.nonzero(t[..., 3] > .5); c = np.cov(np.vstack([xx, yy])); v = np.linalg.eigh(c)[1][:, 1]
    lean = math.degrees(math.atan2(-v[1], v[0])); lean = lean if lean > 0 else lean + 180           # its axis, counter-clockwise from the right: about 45
    k = 1500; M = cv2.getRotationMatrix2D((w / 2, h / 2), 90 - lean, 1); M[0, 2] += k / 2 - w / 2; M[1, 2] += k / 2 - h / 2
    up = straight(np.clip(cv2.warpAffine(premul(t), M, (k, k), flags=cv2.INTER_CUBIC, borderValue=0), 0, 1)); up, _, _ = trim(up, .05); s = 640 / up.shape[0]
    im = np.zeros((680, 360, 4), np.float32); p = scaled(up, round(up.shape[1] * s), 640); x0 = (360 - p.shape[1]) // 2; im[20:660, x0:x0 + p.shape[1]] = p
    row = im[600:640, :, 3].sum(0); tip = float((row * np.arange(360)).sum() / row.sum()); cell('trowel', im, tip, 660)
    a = np.zeros((760, 440), np.float32); a[40:720, 40:400] = im[..., 3]; sh = np.dstack([np.full((760, 440, 3), SHADE, np.float32), blur(a, 15) * .62])
    s4 = scaled(sh, 110, 190); q, x, y = trim(s4); CELLS['trowel-shade'] = (q, (40 + tip) / 4 - x, 700 / 4 - y, 4.0)


BOARD_W, BOARD_H, PLANK_W, PLANK_H, POST_H = 700, 500, 800, 214, 470


def sign():
    """The sign's board (the owner's frame round the page's cream), its small plank and its post; the flowers of his sign on their own."""
    f = load(DEC + 'garden-frame.png'); b = nine(f, BOARD_W, BOARD_H, 118, .62); m = 42; iw, ih = BOARD_W - 2 * m, BOARD_H - 2 * m
    t = np.linspace(0, 1, ih)[:, None, None].astype(np.float32); yy, xx = grid(ih, iw); glow = np.clip(1 - np.hypot((xx - iw / 2) / (iw * .55), (yy - ih * .60) / (ih * .66)), 0, 1)[..., None]
    c = np.float32([253, 236, 204]) / 255 * (1 - t) + np.float32([248, 219, 172]) / 255 * t; c = c + (np.float32([1, .985, .91]) - c) * glow ** .8
    mm = rounded(iw, ih, 16); c = c * (.82 + .18 * np.clip((blur(mm, 7) - .5) * 2, 0, 1))[..., None]; c[:46] *= np.linspace(.80, 1, 46)[:, None, None]
    cr = np.zeros_like(b); cr[m:m + ih, m:m + iw] = np.dstack([c, mm]); pad = 40
    a = np.zeros((BOARD_H + 2 * pad, BOARD_W + 2 * pad, 4), np.float32); place(a, over(b, cr), a.shape[1] / 2, a.shape[0] / 2, 1, 0, .50, (2, 13, 10)); cell('sign-board', a, a.shape[1] / 2, a.shape[0] / 2)
    p = nine(load(DEC + 'ui9-plank.png'), PLANK_W, PLANK_H, 236, PLANK_H / 477); p[..., 3] = np.clip((p[..., 3] - .5) * 2, 0, 1)
    a = np.zeros((PLANK_H + 80, PLANK_W + 80, 4), np.float32); place(a, p, a.shape[1] / 2, a.shape[0] / 2, 1, 0, .50, (2, 10, 9)); cell('sign-plank', a, a.shape[1] / 2, a.shape[0] / 2)
    rail = f[130:840, 20:92]; q = straight(cv2.resize(premul(rail), (104, 740), interpolation=cv2.INTER_CUBIC))[:POST_H]
    q[..., :3] = np.clip(q[..., :3] * np.float32(np.interp(np.arange(104), [0, 8, 24, 70, 96, 103], [.74, .98, 1.06, .98, .86, .68]))[None, :, None] * np.float32([.92, .85, .78]), 0, 1); q[..., 3] = rounded(104, POST_H, 16)
    dark = np.float32(np.interp(np.arange(POST_H), [0, 160, 215], [.62, .62, 1])); q[..., :3] *= dark[:, None, None]                    # in the plank's shade at its top
    a = np.zeros((POST_H + 80, 200, 4), np.float32); place(a, q, 100, a.shape[0] / 2, 1, 0, .45, (6, 6, 8)); cell('sign-post', a, 100, a.shape[0] / 2 + POST_H / 2)
    s = load(DEC + 'ui9-sign-flowers.png'); hsv = cv2.cvtColor(np.uint8(s[..., :3] * 255), cv2.COLOR_RGB2HSV).astype(np.float32)
    green = (hsv[..., 0] > 27) & (hsv[..., 0] < 75) & (hsv[..., 1] > 90); white = (hsv[..., 1] < 70) & (hsv[..., 2] > 150)
    for side, x0, x1 in (('left', 0, 190), ('right', 870, 1061)):    # leaves and flower cut out by their colours, with the flower's yellow middle
        k = np.zeros(s.shape[:2], np.uint8); k[:, x0:x1] = np.uint8((green | white) & (s[..., 3] > .5))[:, x0:x1]
        k = cv2.morphologyEx(k, cv2.MORPH_CLOSE, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (9, 9))); num, lab, st, _ = cv2.connectedComponentsWithStats(k); k = np.uint8(lab == 1 + int(np.argmax(st[1:, 4])))
        fill = k.copy(); cn, _ = cv2.findContours(k, cv2.RETR_EXTERNAL, cv2.CHAIN_APPROX_NONE); cv2.drawContours(fill, cn, -1, 1, -1); w = np.uint8(white) * fill
        w = cv2.morphologyEx(w, cv2.MORPH_OPEN, np.ones((5, 5), np.uint8)); ys, xs = np.nonzero(w); fx, fy = float(np.median(xs)), float(np.median(ys))
        al = np.clip((blur(cv2.erode(fill, np.ones((3, 3), np.uint8)).astype(np.float32), 1.1) - .3) * 1.7, 0, 1) * s[..., 3]; cell('flower-' + side, np.dstack([s[..., :3], al]), fx, fy)


def sprouts():
    """Two sprouts pushing out of the fresh soil: the owner's leaf (Droplet Drop's) on a small stem."""
    leaf, _, _ = trim(load(DEC + 'droplet-leaf.png')); lh, lw = leaf.shape[:2]
    def one(W, H, stem, leaves):
        h, m, _ = tube(W, H, stem, 9, 6, 1); c = paint(h, m, np.full((H, W, 3), (.52, .78, .16), np.float32), bump=.7, ao=0, gloss=.2, edge=.45, smooth=1.2); out = np.dstack([c, m])
        for x, y, size, turn, flip in leaves:                        # his leaf hangs from its lower right end: brought to (x, y), turned
            g = leaf[:, ::-1] if flip else leaf; k = size / lw; ex, ey = (lw * (.06 if flip else .94) - lw / 2) * k, (lh * .93 - lh / 2) * k
            t = math.radians(-turn); cx, cy = x - (ex * math.cos(t) - ey * math.sin(t)), y - (ex * math.sin(t) + ey * math.cos(t)); place(out, g, cx, cy, k, turn, .35, (1, 3, 3))
        place(out, bank(96, 52, 41, .8, (6, 13), 8, .16, .7), stem[0][0], stem[0][1] - 1, 1, 0, 0); return out          # a little earth round its foot
    cell('sprout1', one(230, 226, [(115, 196), (112, 150), (118, 108)], ((119, 112, 98, 18, False), (117, 112, 98, -18, True))), 115, 192)
    cell('sprout2', one(230, 256, [(115, 226), (120, 170), (112, 118)], ((113, 122, 82, 34, False), (111, 122, 88, -26, True), (118, 172, 58, -4, True))), 115, 222)


def puff():
    """A soft puff of earth's dust, half size."""
    m = 150; rs = np.random.RandomState(5); yy, xx = grid(m, m); den, lit = np.zeros((m, m), np.float32), np.zeros((m, m), np.float32)
    for i in range(26):
        a = rs.uniform(0, 6.3); w = 46 * rs.uniform(0, 1) ** .6; r = rs.uniform(10, 22); cx, cy = m / 2 + math.cos(a) * w, m / 2 + math.sin(a) * w * .74
        g = np.exp(-((xx - cx) ** 2 + (yy - cy) ** 2) / (r * .62) ** 2); lit += g * (1 - .5 * (yy - cy) / r - .25 * (xx - cx) / r); den += g
    a = np.clip((den - .10) * .9, 0, 1) ** 1.1 * np.clip((1 - np.hypot((xx - m / 2) / (m / 2), (yy - m / 2) / (m / 2))) * 4, 0, 1)
    cell('puff', np.dstack([np.clip(np.float32([.95, .62, .36]) * np.clip(lit / np.maximum(den, .05), .78, 1.2)[..., None], 0, 1), blur(a, 1.5) * .9]), m / 2, m / 2, 2.0)


# ================================================================ the files

SHEET_W, GAP = 1240, 4


def bleed(im, n=3):
    """The colours carried a few px past the edge (clear there), so that no filter pulls a dark fringe in; plain black farther out packs well."""
    a = im[..., 3] > .004; rgb = np.where(a[..., None], im[..., :3], 0); w = a.astype(np.float32); k = 2 * n + 1
    s = cv2.blur(rgb, (k, k), borderType=cv2.BORDER_CONSTANT); c = cv2.blur(w, (k, k), borderType=cv2.BORDER_CONSTANT)[..., None]
    return np.dstack([np.where(a[..., None], rgb, np.where(c > 1e-6, s / np.maximum(c, 1e-6), 0)), im[..., 3]])


def write_png(name, im):
    a = np.uint8(np.round(np.clip(im, 0, 1) * 255)); a[a[..., 3] < 2, 3] = 0; Image.fromarray(a, 'RGBA').save(OUT + name, optimize=True); print(name, a.shape[1], a.shape[0], os.path.getsize(OUT + name))


def write_jpg(name, im, quality=90):
    """Baseline and 4:2:0: the phone decodes it as it is, four times quicker than a progressive one."""
    a = np.uint8(np.round(np.clip(im[..., :3], 0, 1) * 255)); Image.fromarray(a, 'RGB').save(OUT + name, quality=quality, subsampling=2, optimize=True, progressive=False); print(name, a.shape[1], a.shape[0], os.path.getsize(OUT + name))


def pack():
    """Shelves, the tallest first; each cell on whole px, four apart."""
    names = sorted(CELLS, key=lambda n: (-CELLS[n][0].shape[0], n)); shelves = []; where = {}; top = GAP
    for n in names:
        h, w = CELLS[n][0].shape[:2]
        for s in shelves:
            if s[1] + w + GAP <= SHEET_W and h <= s[2]: where[n] = (s[1], s[0]); s[1] += w + GAP; break
        else: shelves.append([top, GAP + w + GAP, h]); where[n] = (GAP, top); top += h + GAP
    sheet = np.zeros((top, SHEET_W, 4), np.float32); table = {}
    for n in names:
        im, ax, ay, k = CELLS[n]; x, y = where[n]; h, w = im.shape[:2]; sheet[y:y + h, x:x + w] = im
        table[n] = {'x': x, 'y': y, 'w': w, 'h': h, 'ax': round(float(ax), 2), 'ay': round(float(ay), 2), 'scale': k}
    write_png('garden-passage.png', bleed(sheet, 2)); return top, table


def edges():
    """The edges' sheet: the trench's two sides at the left, its upper and lower lips beside them, the slide's tongues under those."""
    size = lambda n: EDGES[n][0].shape[1::-1]; (lw, lh), (rw, rh), (tw, th), (bw, bh), (fw, fh), (gw, gh) = [size(n) for n in ('lip-left', 'lip-right', 'lip-top', 'lip-bottom', 'slide-left', 'slide-right')]; x = lw + rw + 3 * GAP
    where = {'lip-left': (GAP, GAP), 'lip-right': (lw + 2 * GAP, GAP), 'lip-top': (x, GAP), 'lip-bottom': (x, th + 2 * GAP), 'slide-left': (x, th + bh + 3 * GAP), 'slide-right': (x + fw + GAP, th + bh + 3 * GAP)}
    W, H = max(where[n][0] + size(n)[0] for n in where) + GAP, max(where[n][1] + size(n)[1] for n in where) + GAP; sheet = np.zeros((H, W, 4), np.float32); table = {}
    for n, (x, y) in where.items():
        im, ax, ay = EDGES[n]; h, w = im.shape[:2]; sheet[y:y + h, x:x + w] = im; table[n] = {'x': x, 'y': y, 'w': w, 'h': h, 'ax': round(float(ax), 2), 'ay': round(float(ay), 2), 'scale': None}
    write_png('garden-passage-edges.png', bleed(sheet, 1)); return W, H, table


def code(height, table, ew, eh, etable):
    """The kit's file: every cell's box, its anchor in it and how many page px one of its px is."""
    row = lambda n, c: '        public static readonly PassageCell %s = new PassageCell(new Box(%df, %df, %df, %df), %sf, %sf, %s);' % (''.join(w.capitalize() for w in n.split('-')), c['x'], c['y'], c['x'] + c['w'], c['y'] + c['h'], fl(c['ax']), fl(c['ay']), 'EdgeScale' if c['scale'] is None else fl(c['scale']) + 'f')
    lines = ['// Written by tools/sprig-garden/passage_sheets.py with Decor/garden-passage*.png and .jpg; do not edit by hand.',
             'namespace Bloomlings.Client.UI.Design', '{',
             '    /// <summary>',
             "    /// The pictures of Sprig's Garden's passage between gardens in their own pixels: the sheet's cells (<c>Decor/garden-passage.png</c>),",
             "    /// the earth's broken edges (<c>Decor/garden-passage-edges.png</c>) and its face (<c>Decor/garden-passage-earth.jpg</c>).",
             '    /// </summary>',
             '    public static class SprigGardenPassageSheet', '    {',
             '        public const int Width = %d, Height = %d, EarthWidth = %d, EarthHeight = %d, EdgesWidth = %d, EdgesHeight = %d;' % (SHEET_W, height, EARTH_W, EARTH_H, ew, eh), '',
             "        /// <summary>How many page units one pixel of the edges' sheet is, and how deep the soil of the trench's four sides is outside their edge (units).</summary>",
             '        public const float EdgeScale = %d / %df, LipSoil = %df;' % (4, 3, SOIL_DEPTH), '',
             "        /// <summary>The slide's two tongues and the trench's four sides, in the edges' sheet.</summary>"]
    lines += [row(n, c) for n, c in sorted(etable.items())]
    lines += ['', "        /// <summary>How far down each tongue's earth reaches, in the middle of equal parts of its width (page units under its anchor).</summary>"]
    lines += ['        public static readonly float[] %sFoot = { %s };' % (''.join(w.capitalize() for w in n.split('-')), ', '.join('%df' % v for v in FEET[n])) for n in ('slide-left', 'slide-right')]
    lines += ['', "        /// <summary>How far the solid earth of each side of the trench reaches in over its edge, and out from it, in the middle of equal parts of its length (page units; a strip's length runs right or down).</summary>"]
    lines += ['        public static readonly float[] Lip%s%s = { %s };' % (n.capitalize(), w, ', '.join('%df' % v for v in REACH[n][k])) for n in ('top', 'left', 'bottom', 'right') for k, w in ((0, 'In'), (1, 'Out'))]
    lines += ['', "        /// <summary>The stones in the face of the earth: middle and reach, in its own pixels. No crumb flies across one.</summary>",
              '        public static readonly (float X, float Y, float Reach)[] Stones =', '        {'] + ['            ' + ', '.join('(%df, %df, %df)' % (x, y, round(max(ROCKS[k]) * s * 1.2)) for x, y, k, s, _ in STONES[i:i + 7]) + ',' for i in range(0, len(STONES), 7)] + ['        };']
    lines += ['', "        /// <summary>The sheet's cells.</summary>"] + [row(n, c) for n, c in sorted(table.items())]
    lines += ['', '        public static readonly PassageCell[] Turves = { Turf1, Turf2, Turf3, Turf4, Turf5 };', '    }', '}', '']
    return '\n'.join(lines)


def fl(v): return ('%.2f' % v).rstrip('0').rstrip('.')


def main():
    earth(); turves(); heaps(); trowel(); sign(); sprouts(); beetle(); puff(); fronts()
    for side in ('top', 'left', 'bottom', 'right'): lip(side)
    c, _, _ = trim(load(CHEST)); CELLS['chest'] = (c, c.shape[1] / 2, c.shape[0] / 2, 1.0)
    height, table = pack(); ew, eh, etable = edges()
    with open(KIT, 'w', encoding='utf-8', newline='\n') as f: f.write(code(height, table, ew, eh, etable))
    for p in (SRC + 'tile.png', SRC + 'shovel.png', DEC + 'garden-frame.png', DEC + 'ui9-plank.png', DEC + 'ui9-sign-flowers.png', DEC + 'droplet-leaf.png', DEC + 'garden-gems.png', CHEST):
        print('  from', os.path.relpath(p, REPO), hashlib.sha256(open(p, 'rb').read()).hexdigest())
    for n in ('garden-passage-earth.jpg', 'garden-passage-edges.png', 'garden-passage.png'): print('  output', n, hashlib.sha256(open(OUT + n, 'rb').read()).hexdigest())


if __name__ == '__main__': main()
