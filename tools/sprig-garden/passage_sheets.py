"""Sprig's Garden's passage between gardens (the owner's word of 2026-12-23: "in Ladybug Match there is a custom passage now, and
we need a passage made for this mini-game"; of three shown he took the first, "dig through"): its prepared pictures. The earth
pours over the page, a wooden sign stands in it with the next garden, and the trowel digs that garden out. Everything is cut from
the owner's own pictures (the bed's tile and the trowel in source/, the wooden frame, the plank, the flowered sign, Droplet
Drop's leaf, the gems and the wooden sprout chest) or painted here as earth in the hues of his tile: a height field lit from the
upper left over a soil of his four tones.

Writes into client/Assets/Bloomlings/Art/Decor/Resources/Decor/:
  garden-passage-earth.jpg   the face of the earth, covering the screen: stones, two roots, buried crystals
  garden-passage-ring.png    the lip of earth round the hole, 3/4 of its size on the page: crisp edges both ways, its wall, its shade
  garden-passage.png         the sheet: clods, the heap, the welt round the blade, the trowel stood upright and its shade, the
                             sign's board, plank and post, its flowers, sprouts, the worm, the chest, a puff, the light on the hole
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
STONES = [(354, 361, 96, 84, -28), (894, 355, 84, 74, 20), (356, 887, 80, 70, 10), (881, 887, 88, 80, -20),        # his tile's stones: middle, half axes, turn
          (777, 481, 34, 28, -20), (504, 624, 54, 44, -18), (863, 646, 32, 24, -15), (251, 745, 27, 23, 0), (707, 929, 28, 23, -10)]
CUT = {}


def stone(i):
    """A stone of the owner's tile on its own, its shade left behind."""
    if i in CUT: return CUT[i]
    x, y, a, b, t = STONES[i]; r = max(a, b) + 34; crop = TILE[y - r:y + r, x - r:x + r, :3]
    img = np.uint8(crop * 255)[..., ::-1].copy(); g = np.full(img.shape[:2], cv2.GC_BGD, np.uint8)
    cv2.ellipse(g, (r, r), (int(a * 1.10), int(b * 1.10)), t, 0, 360, cv2.GC_PR_FGD, -1); cv2.ellipse(g, (r, r), (int(a * .72), int(b * .72)), t, 0, 360, cv2.GC_FGD, -1)
    cv2.setRNGSeed(7); cv2.grabCut(img, g, None, np.zeros((1, 65)), np.zeros((1, 65)), 6, cv2.GC_INIT_WITH_MASK)
    m = ((g == 1) | (g == 3)).astype(np.float32); m = np.clip((blur(m, 4.5) - .5) * 3 + .42, 0, 1)
    CUT[i] = np.dstack([np.clip(crop * 1.10 + .02, 0, 1), m]); return CUT[i]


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


def lump(H, M, cx, cy, r, seed, tall=.62, squash=.88, depth=0.0):
    """A broken lump of earth on a height field: rounded, irregular, with two or three flat facets."""
    rs = np.random.RandomState(seed); q = int(r * 1.6)
    x0, x1, y0, y1 = max(0, int(cx) - q), min(H.shape[1], int(cx) + q), max(0, int(cy) - q), min(H.shape[0], int(cy) + q)
    if x1 <= x0 or y1 <= y0: return
    yy, xx = np.mgrid[y0:y1, x0:x1].astype(np.float32); u, v = (xx - cx) / r, (yy - cy) / (r * squash)
    a, d, w = np.arctan2(v, u), np.hypot(u, v), .55 + .45 * min(1, r / 60)
    q2 = d / (1 + sum(rs.uniform(.02, .10) * w / (k ** .5) * np.sin(k * a + rs.uniform(0, 6.3)) for k in (2, 3, 4, 5)))
    dome = np.sqrt(np.clip(1 - q2 ** 2.4, 0, 1))
    for _ in range(3):
        t = rs.uniform(0, 6.3); c = rs.uniform(.45, .8); dome = np.minimum(dome, np.clip((c + .9 - (u * math.cos(t) + v * math.sin(t))) * .72, 0, 1))
    z = depth + dome * r * tall; top = z > H[y0:y1, x0:x1]
    H[y0:y1, x0:x1] = np.where((q2 < 1) & top, z, H[y0:y1, x0:x1]); M[y0:y1, x0:x1] = np.maximum(M[y0:y1, x0:x1], np.clip((1 - q2) * r / 1.6 + .5, 0, 1))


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
    rs = np.random.RandomState(seed + 5); pit, lip = np.zeros((H, W), np.float32), np.zeros((H, W), np.float32)              # small pits with a lit lower lip
    for _ in range(int(W * H / (175 * scale) ** 2)):
        x, y, r = rs.randint(W), rs.randint(H), rs.uniform(5, 11) * scale
        cv2.ellipse(pit, (x, y), (int(r * 1.25), int(r * .85)), rs.uniform(-25, 25), 0, 360, float(rs.uniform(.5, 1)), -1, cv2.LINE_AA); cv2.ellipse(lip, (x + 1, int(y + r * .45)), (int(r * 1.35), int(r * .95)), 0, 0, 360, .8, -1, cv2.LINE_AA)
    pit = blur(pit, 1.8 * scale); lip = np.clip(blur(lip, 2.2 * scale) - pit * 1.4, 0, 1)
    c = c * (1 - .34 * pit)[..., None] + (TOP - c) * (lip * .45)[..., None]
    return np.clip(c * (1 + noise(H, W, 5, seed + 9, 2) * .020 + noise(H, W, 22, seed + 10, 2) * .03)[..., None], 0, 1).astype(np.float32)


def bank(W, H, seed, tall=1.0, sizes=(13, 34), n=16, crown=.30, sink=.42, light=None):
    """Earth heaped up against something: a crumbling upper edge, its foot melting into the soil round it."""
    rs = np.random.RandomState(seed); yy, xx = grid(H, W); u = (xx - W / 2) / (W / 2)
    top = H * (crown + (1 - crown) * .62 * np.abs(u) ** 2.2) + noise(H, W, 46, seed) * 12 + noise(H, W, 19, seed + 1) * 4
    d = np.minimum(yy - top, (1 - np.abs(u)) * W * .30); M = np.clip(d / 1.6 + .5, 0, 1)
    hgt = 30 * tall * np.clip(d / 46, 0, 1) ** .6 * (d > 0) + noise(H, W, 40, seed + 2, 2) * 7
    for i in range(n):
        v = (i + rs.uniform(.2, .8)) / n * 2 - 1; r = rs.uniform(*sizes) * (1.1 - .45 * abs(v))
        lump(hgt, M, W / 2 + v * W * .43, H * (crown + (1 - crown) * .62 * abs(v) ** 2.2) + r * rs.uniform(.15, .8), r, seed * 50 + i, .6, .86, 22 * tall + rs.uniform(-6, 12))
    for i in range(n):
        v = rs.uniform(-1, 1) * .8; r = rs.uniform(sizes[0] * .6, sizes[1] * .55)
        lump(hgt, M, W / 2 + v * W * .45, H * (crown + .12 + (1 - crown) * .62 * abs(v) ** 2.2 + rs.uniform(0, .26)), r, seed * 50 + 100 + i, .7, .86, 28 * tall)
    c = paint(hgt, M, soil(W, H, seed + 1) * 1.02, bump=.85, ao=.5, gloss=.32, edge=.30, smooth=2.2, light=light)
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
    for x, y, k, s, t in ((330, 190, 1, 1.0, 12), (100, 830, 3, .95, 0), (1000, 1420, 2, .9, 14), (70, 1610, 2, .85, -12), (945, 1690, 3, .8, 20), (610, 2190, 1, 1.0, -8), (1015, 2230, 3, .9, 0), (90, 2260, 1, .8, 20),
                          (560, 120, 3, .75, -10), (80, 240, 2, .8, 6), (345, 1935, 5, 1.0, 0), (720, 330, 5, 1.0, 14), (60, 1060, 5, .9, 0), (1035, 1230, 6, 1.1, 0), (470, 2010, 5, .9, 20), (760, 2250, 4, 1.2, 0),
                          (470, 330, 6, 1.2, 0), (235, 350, 8, 1.2, 0), (185, 1420, 4, 1.0, 0), (820, 1840, 6, 1.1, 0), (70, 1290, 4, 1.2, 10), (215, 700, 8, 1.2, 0), (980, 660, 4, 1.1, 0), (610, 470, 7, 1.0, 0), (1000, 1890, 8, 1.2, 0), (250, 1850, 4, 1.0, 0)):
        place(out, stone(k), x, y, s, t, .5)
    yy, xx = grid(H, W); d = np.hypot((xx - 540) / 800, (yy - 1210) / 1500)                     # one warm light in the middle; only the edges fall away
    glow = np.exp(-(d / .52) ** 2)[..., None]; fall = np.clip((d - .52) / .60, 0, 1) ** 1.5
    c = out[..., :3]; c = c + (np.float32([1, .76, .44]) - c) * glow * .20; c = c * (1.02 - .44 * fall)[..., None] * (1 + np.float32([-.01, -.07, -.03]) * fall[..., None])
    write_jpg('garden-passage-earth.jpg', c)


# the ring's picture (page px at scale 1): its hole's half axes; the plain soil is drawn round a plus sign inside the lip: the two
# boxes (PLUS_LONG, PLUS_SHORT) and (PLUS_SHORT, PLUS_LONG) of the half axes, which the ring and its hole fill whole
RING_W, RING_H, HOLE_A, HOLE_B, HOLE_N = 1340, 1764, 430, 640, 2.6
PLUS_LONG, PLUS_SHORT, LIP = 1.04, .82, 158


def ring():
    W, H = RING_W, RING_H; yy, xx = grid(H, W); x, y = xx - W / 2, yy - H / 2; n = HOLE_N; seed = 21
    q = ((np.abs(x) / HOLE_A) ** n + (np.abs(y) / HOLE_B) ** n) ** (1 / n); wob = noise(H, W, 170, seed) * 22 + noise(H, W, 60, seed + 1, 2) * 16
    e0 = np.hypot(x, y) * (1 - 1 / np.maximum(q, 1e-3)); d = e0 + wob                              # px outside the hole's edge
    o = LIP - e0 + noise(H, W, 150, seed + 30, 2) * 22                                            # px inside the lip's outer edge: it crumbles, never melts: what lies in the soil is covered or not
    M = np.clip(d / 1.6 + .5, 0, 1) * np.clip(o / 1.6 + .5, 0, 1); e = np.minimum(d, o)
    hgt = 30 * np.clip(e / 60, 0, 1) ** .6 * (e > 0) + noise(H, W, 46, seed + 2, 2) * 7; rs = np.random.RandomState(seed)

    def at(a, off):
        c, s = math.cos(a), math.sin(a); r = 1 / ((abs(c) / HOLE_A) ** n + (abs(s) / HOLE_B) ** n) ** (1 / n); return W / 2 + c * (r + off), H / 2 + s * (r + off)
    a = k = 0
    while a < 2 * math.pi - .02:                                    # smaller lumps along the lip's outer edge
        r = rs.uniform(17, 46); px, py = at(a, LIP - r * rs.uniform(.35, 1.0)); lump(hgt, M, px, py, r, seed * 100 + 300 + k, .55, .86, rs.uniform(0, 8)); k += 1
        a += r * rs.uniform(1.2, 2.0) / math.hypot(px - W / 2, py - H / 2)
    a = k = 0
    while a < 2 * math.pi - .02:                                    # big lumps set into the hole's edge, side by side
        r = rs.choice([36, 46, 56, 66, 76], p=[.22, .26, .24, .18, .10]); px, py = at(a, r * rs.uniform(.05, .42)); z = rs.uniform(0, 12); lump(hgt, M, px, py, r, seed * 100 + k, .60, .86, z); k += 1
        for j in range(3 if r > 50 else 1):                          # knobs on them, so that none reads as a cut stone
            b, c = rs.uniform(0, 6.3), rs.uniform(.15, .7) * r; lump(hgt, M, px + math.cos(b) * c, py + math.sin(b) * c * .86, r * rs.uniform(.28, .46), seed * 100 + 900 + k * 5 + j, .6, .88, z + r * .6 * math.sqrt(1 - (c / r) ** 2) * .72)
        a += r * rs.uniform(1.15, 1.75) / math.hypot(px - W / 2, py - H / 2)
    for i in range(46): px, py = at(rs.uniform(0, 6.3), rs.uniform(10, 105)); lump(hgt, M, px, py, rs.uniform(14, 34), seed * 100 + 600 + i, .75, .88, rs.uniform(18, 44))
    top = np.dstack([paint(hgt, M, soil(W, H, seed + 3) * 1.02, bump=.80, ao=.46, gloss=.34, edge=.32, smooth=2.6), M])
    hole = np.clip(-d / 1.6 + .5, 0, 1)                              # the hole's side: its wall under the crust and the shade it throws into the hole
    T = 38; wall = np.maximum(shift(M, 0, T), shift(M, 0, T * .5)); wall = np.clip((blur(wall, 3) - .5) * 2.2 + .5, 0, 1); inn = np.clip((60 - d) / 30, 0, 1); wall = wall * inn
    wr = np.float32([.38, .145, .05]) * (.66 + .75 * np.clip(shift(blur(M, 10), 0, 16), 0, 1))[..., None] * (1 + noise(H, W, 26, seed + 6, 2) * .30)[..., None]
    sh = np.clip(blur(shift(np.maximum(wall, M * inn), 3, 30), 26), 0, 1) ** 1.3 * .60 * inn
    out = over(over(np.dstack([np.full((H, W, 3), SHADE, np.float32), sh]), np.dstack([np.clip(wr, 0, 1), wall])), top)
    sh2 = np.clip(blur(shift(M, 3, 13), 12), 0, 1) * .55 * (1 - inn * hole)                       # and the soft shade it lies in on the soil outside
    out = over(np.dstack([np.full((H, W, 3), SHADE, np.float32), sh2]), out)
    plus = ((np.abs(x) < HOLE_A * PLUS_LONG) & (np.abs(y) < HOLE_B * PLUS_SHORT)) | ((np.abs(x) < HOLE_A * PLUS_SHORT) & (np.abs(y) < HOLE_B * PLUS_LONG))
    assert out[..., 3][plus & (d > 4)].min() > .99, 'the lip leaves a gap where no plain soil is drawn'
    assert d[~plus].min() > 2, 'plain soil would be drawn over the hole'
    clear = blur(out[..., 3], 1) > .02; f = .30                      # the biggest clear box in the hole, never drawn: it only costs fill
    while not clear[(np.abs(x) < HOLE_A * (f + .01)) & (np.abs(y) < HOLE_B * (f + .01))].any(): f += .01
    write_png('garden-passage-ring.png', scaled(out, W * 3 // 4, H * 3 // 4)); CELLS['_clear'] = round(f, 2)
    L = np.exp(-((d + 5) / 9) ** 2) * np.clip(o / 20, 0, 1) + .42 * np.exp(-((d + 12) / 24) ** 2) * (d < 12)      # a thin warm light on the hole's edge
    lw = scaled(np.dstack([np.full((H, W, 3), (1, .86, .46), np.float32), np.clip(blur(L, 3), 0, 1)]), W // 4, H // 4); t, lx, ly = trim(lw)
    CELLS['rim-light'] = (t, W / 8 - lx, H / 8 - ly, 4.0)


def clods():
    """Broken lumps of the crust, each with its soft dark underside and a faint shade in the picture itself."""
    for k in range(5):
        N = 250; hgt, M = np.zeros((N, N), np.float32), np.zeros((N, N), np.float32); q = [.84, .74, .90, .78, .86][k]; rs = np.random.RandomState(40 + k); R = 84
        lump(hgt, M, N / 2, N / 2 - 8, R, 300 + k * 7, .80, q)
        for i in range(9):
            a = rs.uniform(0, 6.3); r = rs.uniform(14, 68); lump(hgt, M, N / 2 + math.cos(a) * r, N / 2 - 8 + math.sin(a) * r * q, rs.uniform(17, 40), 330 + k * 19 + i, .55, .9, R * .8 * math.sqrt(max(0, 1 - (r / R) ** 2)) * rs.uniform(.66, .86))
        c = paint(hgt + noise(N, N, 24, k + 60, 2) * 4, M, soil(N, N, 50 + k * 3, .6) * 1.10, bump=.50, ao=.42, gloss=.30, edge=.16, smooth=2.0)
        low = np.clip(blur(M, 3) - blur(shift(M, 0, -34), 13), 0, 1) * M                           # the underside: a soft fall into the dark, no hard copy
        c = c * (1 - .44 * low[..., None] ** 1.1 * np.float32([.84, 1.0, 1.05])); sh = np.clip(blur(shift(M, 1, 11), 8), 0, 1) * .40
        cell('clod%d' % (k + 1), over(np.dstack([np.full((N, N, 3), SHADE, np.float32), sh]), np.dstack([np.clip(c, 0, 1), M])), N / 2, N / 2 - 6)


HEAP_W, HEAP_H = 640, 300


def heaps():
    """The heap the sign's post stands in; the welt the blade pushes up; the worm's crumbs."""
    m = bank(HEAP_W, HEAP_H, 17, 1.7, (22, 54), 13, .20, .40)
    for k, x, y, s in ((2, 206, 172, .40), (5, 428, 162, .52), (6, 330, 194, .66), (4, 276, 98, .66)): place(m, stone(k), x, y, s, 8, .5, (1, 4, 4))
    cell('heap', m, HEAP_W / 2, HEAP_H * .34)
    t = math.radians(35); c, n = math.cos(t), math.sin(t); light = np.array([LIGHT[0] * c + LIGHT[1] * n, -LIGHT[0] * n + LIGHT[1] * c, LIGHT[2]])      # it is drawn turned with the blade
    cell('welt', bank(430, 230, 31, 1.5, (18, 42), 11, .20, .46, light), 215, 230 * .34)
    cell('worm-crumbs', bank(230, 116, 22, .8, (8, 18), 11, .16, .6), 115, 116 * .30)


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


BOARD_W, BOARD_H, PLANK_W, PLANK_H, POST_H = 700, 500, 620, 172, 470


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


def worm():
    """A small worm looking out of its hole."""
    W, H = 260, 280; h, m, u = tube(W, H, [(128, 262), (122, 205), (142, 150), (128, 96), (118, 72)], 27, 31, 2); seg = np.abs(((u * 9.5) % 1) - .5) * 2
    c = np.float32([1.0, .60, .56]) * np.ones((H, W, 1), np.float32) * (1 - .18 * np.clip((seg - .80) / .2, 0, 1))[..., None]; out = np.dstack([paint(h, m, c, bump=.75, ao=0, gloss=.35, edge=.40, smooth=2.4), m])
    q = 4; im = Image.new('RGBA', (W * q, H * q)); d = ImageDraw.Draw(im)
    def el(x, y, a, b, col): d.ellipse([(x - a) * q, (y - b) * q, (x + a) * q, (y + b) * q], fill=col)
    for x in (105, 133): el(x, 68, 10.5, 12.5, (92, 30, 26, 255)); el(x, 68, 9, 11, (255, 252, 244, 255)); el(x + 2, 70, 5.4, 6.8, (48, 24, 20, 255)); el(x + .2, 66.8, 2.0, 2.4, (255, 255, 255, 255))
    d.arc([109 * q, 76 * q, 131 * q, 94 * q], 25, 155, fill=(120, 36, 34, 255), width=3 * q + 2); el(94, 84, 6, 4, (255, 120, 120, 130)); el(143, 84, 6, 4, (255, 120, 120, 130))
    out = over(out, np.asarray(im.resize((W, H), Image.LANCZOS), np.float32) / 255); f = .86; cell('worm', scaled(out, W * f, H * f), 122 * f, 256 * f)
    yy, xx = grid(110, 180); hole = np.zeros((110, 180, 4), np.float32); hole[..., :3] = (.20, .06, .025); hole[..., 3] = np.clip((1 - np.hypot((xx - 90) / 64, (yy - 52) / 29)) * 9, 0, 1); cell('worm-hole', hole, 90, 50)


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


def code(height, table, clear):
    """The kit's file: every cell's box, its anchor in it and how many page px one of its px is."""
    lines = ['// Written by tools/sprig-garden/passage_sheets.py with Decor/garden-passage*.png and .jpg; do not edit by hand.',
             'namespace Bloomlings.Client.UI.Design', '{',
             '    /// <summary>',
             "    /// The pictures of Sprig's Garden's passage between gardens in their own pixels: the sheet's cells (<c>Decor/garden-passage.png</c>),",
             '    /// the lip of earth round the hole (<c>Decor/garden-passage-ring.png</c>) and the face of the earth (<c>Decor/garden-passage-earth.jpg</c>).',
             '    /// </summary>',
             '    public static class SprigGardenPassageSheet', '    {',
             '        public const int Width = %d, Height = %d, EarthWidth = %d, EarthHeight = %d, RingWidth = %d, RingHeight = %d;' % (SHEET_W, height, EARTH_W, EARTH_H, RING_W * 3 // 4, RING_H * 3 // 4), '',
             '        /// <summary>The ring: page units one of its pixels is, the half axes of its hole (units) and the power of that rounded oval.</summary>',
             '        public const float RingScale = 4f / 3f, HoleA = %df, HoleB = %df, HoleN = %sf;' % (HOLE_A, HOLE_B, HOLE_N), '',
             '        /// <summary>',
             '        /// Inside the lip, as shares of those axes: the earth is drawn round a plus sign of two boxes (long by short and short by long),',
             "        /// which the ring and its hole fill whole; and the clear box in the hole's middle, which is never drawn.",
             '        /// </summary>',
             '        public const float PlusLong = %sf, PlusShort = %sf, Clear = %sf;' % (PLUS_LONG, PLUS_SHORT, clear), '']
    for n, c in sorted(table.items()):
        name = ''.join(w.capitalize() for w in n.split('-'))
        lines.append('        public static readonly PassageCell %s = new PassageCell(new Box(%df, %df, %df, %df), %sf, %sf, %sf);' % (name, c['x'], c['y'], c['x'] + c['w'], c['y'] + c['h'], fl(c['ax']), fl(c['ay']), fl(c['scale'])))
    lines += ['', '        public static readonly PassageCell[] Clods = { Clod1, Clod2, Clod3, Clod4, Clod5 };', '    }', '}', '']
    return '\n'.join(lines)


def fl(v): return ('%.2f' % v).rstrip('0').rstrip('.')


def main():
    earth(); ring(); clods(); heaps(); trowel(); sign(); sprouts(); worm(); puff()
    c, _, _ = trim(load(CHEST)); CELLS['chest'] = (c, c.shape[1] / 2, c.shape[0] / 2, 1.0)
    clear = CELLS.pop('_clear'); height, table = pack()
    with open(KIT, 'w', encoding='utf-8', newline='\n') as f: f.write(code(height, table, clear))
    for p in (SRC + 'tile.png', SRC + 'shovel.png', DEC + 'garden-frame.png', DEC + 'ui9-plank.png', DEC + 'ui9-sign-flowers.png', DEC + 'droplet-leaf.png', DEC + 'garden-gems.png', CHEST):
        print('  from', os.path.relpath(p, REPO), hashlib.sha256(open(p, 'rb').read()).hexdigest())
    for n in ('garden-passage-earth.jpg', 'garden-passage-ring.png', 'garden-passage.png'): print('  output', n, hashlib.sha256(open(OUT + n, 'rb').read()).hexdigest())


if __name__ == '__main__': main()
