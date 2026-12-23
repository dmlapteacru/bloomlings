"""Droplet Drop's passage between milestones (the owner's words of 2026-12-23: "a custom passage for each mini-game", his choice for the
drops the second of three, "the misted glass"): its prepared pictures. The greenhouse's glass mists over, a drop writes "Stage 2" on
it, a clear window shows the next reward, and a big wet leaf wipes the glass clean in two bows. Everything is made here from the
owner's own pictures (the page's background, branch, leaf, pot and plank, and his big leaf in source/leaf.png); nothing that is a
reward, a number or a text is in them: the game draws those live.

Writes into client/Assets/Bloomlings/Art/Decor/Resources/Decor/:
  droplet-passage-mist.jpg   the misted glass: the garden's own colours, soft, through a fine breath with the finest dew; it covers the
                             page exactly as the page's background does (all of its width)
  droplet-passage.png        the sheet: the letters S t a g e and the digits wiped by a wet finger, beads with the garden upside down
                             in them, a running drop, a drip, a runner's lane, the pushed water's rim, the leaf's wet lines, its
                             shade, a soft light, a ring and a glint
  droplet-passage-leaf.png   the leaf that wipes, stood on its stem, its veins sharpened, wet, 0.74 of its size on the page
and the cells, the letters' strokes (each point with its time and how wide its band may be) and the leaf's edge to the kit's
DropletPassageSheet.cs. Units: 1 = one px of a 1080 px wide page. The same bytes every run (fixed seeds, no clock).

Usage: python3 -I tools/droplet-drop/passage_sheets.py
"""
import hashlib, math, os
import numpy as np, cv2
from PIL import Image

cv2.setNumThreads(1)
HERE = os.path.dirname(os.path.abspath(__file__)) + '/'
REPO = os.path.normpath(HERE + '../..') + '/'
SRC = HERE + 'source/'
DEC = REPO + 'client/Assets/Bloomlings/Art/Decor/Resources/Decor/'
KIT = REPO + 'client/Assets/Bloomlings/UI/Design/DropletPassageSheet.cs'


# ---------------------------------------------------------------- helpers
def load(path):
    a = cv2.imread(path, cv2.IMREAD_UNCHANGED)
    if a.shape[2] == 3: a = np.dstack([a, np.full(a.shape[:2], 255, a.dtype)])
    return cv2.cvtColor(a, cv2.COLOR_BGRA2RGBA).astype(np.float32) / 255
def blur(a, s): return cv2.GaussianBlur(a.astype(np.float32), (0, 0), s) if s > .2 else a.astype(np.float32)
def over(bot, top):
    a = top[..., 3:] + bot[..., 3:] * (1 - top[..., 3:])
    return np.dstack([(top[..., :3] * top[..., 3:] + bot[..., :3] * bot[..., 3:] * (1 - top[..., 3:])) / np.maximum(a, 1e-5), a])
def flat(rgb, a): return np.dstack([np.ones(a.shape + (3,), np.float32) * np.float32(rgb), a.astype(np.float32)])
def shift(a, dx, dy): return cv2.warpAffine(a, np.float32([[1, 0, dx], [0, 1, dy]]), (a.shape[1], a.shape[0]), borderMode=cv2.BORDER_CONSTANT)
def ss(x): x = np.clip(x, 0, 1); return x * x * (3 - 2 * x)
def resize(im, w, h):
    pm = np.dstack([im[..., :3] * im[..., 3:], im[..., 3:]])
    pm = cv2.resize(pm, (w, h), interpolation=cv2.INTER_AREA if w < im.shape[1] else cv2.INTER_CUBIC)
    a = np.clip(pm[..., 3:], 0, 1); return np.dstack([np.clip(pm[..., :3] / np.maximum(a, 1e-5), 0, 1), a])
def noise(h, w, cell, seed, octaves=1, gain=.5):
    out = np.zeros((h, w), np.float32); amp = 1; tot = 0
    for o in range(octaves):
        c = max(2, cell / 2 ** o); r = np.random.RandomState(seed + o * 17).rand(int(h / c) + 4, int(w / c) + 4).astype(np.float32) * 2 - 1
        big = cv2.resize(r, None, fx=c, fy=c, interpolation=cv2.INTER_CUBIC); out += big[int(c):int(c) + h, int(c):int(c) + w] * amp; tot += amp; amp *= gain
    return out / tot
def paste(dst, im, x, y):
    x, y = int(round(x)), int(round(y)); h, w = im.shape[:2]; a, b, c, d = max(0, x), max(0, y), min(dst.shape[1], x + w), min(dst.shape[0], y + h)
    if c <= a or d <= b: return
    s = im[b - y:d - y, a - x:c - x]; dst[b:d, a:c] = dst[b:d, a:c] * (1 - s[..., 3:]) + s[..., :3] * s[..., 3:]


# ---------------------------------------------------------------- the garden behind the glass
GW, GH = 1316, 2340                                             # the game's background as it covers a 1080 x 2340 page (all of its width)
GX = (GW - 1080) // 2


def garden():
    """The greenhouse with what always stands in it: the branch, the rows of leaves, the pots on their plank. No bar, no number, no card."""
    g = resize(load(DEC + 'droplet-background.jpg'), GW, GH)[..., :3].copy()
    paste(g, resize(load(DEC + 'droplet-branch.png'), 1056, 199), GX + 12, 615)
    leaf = resize(load(DEC + 'droplet-leaf.png'), 100, 70)
    for r in range(7):
        for k in range(5 if r % 2 else 6): paste(g, np.dstack([leaf[..., :3], leaf[..., 3:] * .55]), GX + 24 + (k + (1 if r % 2 else .5)) * 172 - 50, 917 + 134.4 * r - 35)
    paste(g, resize(load(DEC + 'droplet-plank.png'), 1032, 91), GX + 24, 1948)
    pot = resize(load(DEC + 'droplet-pot.png'), 151, 153)
    for k in range(6): paste(g, pot, GX + 34 + 172 * k, 1822)
    return g


def sat_(a, k): g = a.mean(2, keepdims=True); return np.clip(g + (a - g) * k, 0, 1)


def lens(garden_, x, y, r, k, turn, n, q=4):
    """One bead of water, n px square, its middle there: the garden upside down in it, a dark upper rim, light gathered at its foot, a hard little highlight, its shadow."""
    yy, xx = np.mgrid[0:n * q, 0:n * q].astype(np.float32); xx = (xx + .5) / q - n / 2; yy = (yy + .5) / q - n / 2
    a = np.arctan2(yy, xx); ky = np.where(yy < 0, k, 1.0); rr = r * (1 + .05 * np.cos(2 * a + turn) + .035 * np.cos(3 * a + turn * 2.3))
    d = np.hypot(xx, yy / ky) / rr; m = np.clip((1 - d) * r + .5, 0, 1); v = yy / (r * ky); z = np.clip(1 - d * d, 0, 1)
    sx = np.clip(x - xx * 7.5, 0, garden_.shape[1] - 1).astype(np.float32); sy = np.clip(y - yy * 7.5, 0, garden_.shape[0] - 1).astype(np.float32)
    c = sat_(cv2.remap(garden_, sx, sy, cv2.INTER_LINEAR), 1.25); c = c * (.80 + .30 * ss(v * .5 + .5))[..., None]
    dark = ss((d - .52) / .48) * np.clip(.66 - .72 * v - .26 * xx / r, 0, 1); c = c * (1 - .72 * dark[..., None]) + np.float32([.02, .22, .32]) * .72 * dark[..., None]
    low = ss((d - .30) / .5) * np.clip(v * 1.3 - .22 + .32 * xx / r, 0, 1) * ss((1.03 - d) / .16); c = c + low[..., None] * np.float32([.62, .62, .56])
    for gx, gy, sx_, sy_, s_ in ((-.36, -.42, .17, .12, 1.0), (.34, .50, .10, .06, .8)):
        g = np.exp(-((((xx - gx * r) + .35 * (yy - gy * r * k)) / (r * sx_)) ** 2 + ((yy - gy * r * k) / (r * sy_)) ** 2) ** 1.6) * s_; c = c * (1 - g[..., None]) + g[..., None]
    sh = np.clip(1 - (np.hypot(xx - r * .16, (yy - r * .32) / ky) / rr - .76) / .46, 0, 1) * .36
    A = m + sh * (1 - m); im = np.dstack([(np.clip(c, 0, 1) * m[..., None] + np.float32([.03, .20, .27]) * (sh * (1 - m))[..., None]) / np.maximum(A, 1e-4)[..., None], A])
    return resize(im, n, n)


MS = .8205                                                      # the mist's picture: 1080 x 1920, its fine dew a little soft on the biggest phones


def mist(g):
    """The glass misted over: the garden's own colours, soft and warm, through a fine breath; the finest dew on it. Its middle a little thicker, so that the words stand out."""
    w, h = 1080, int(round(GH * MS)); g = cv2.resize(g, (w, h), interpolation=cv2.INTER_AREA)
    p = 110; gp = cv2.copyMakeBorder(g, p, p, p, p, cv2.BORDER_REFLECT); b = (blur(gp, 21) * .60 + blur(gp, 8.5) * .40)[p:-p, p:-p]
    b = sat_(b, 1.36); b = np.clip(b * np.float32([1.05, 1.0, .965]), 0, 1); b = b ** 1.06
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32); X = (xx / MS - GX - 540) / 540; Y = yy / MS / 2340
    n = noise(h, w, 260, 3, 3); mid = np.exp(-((X / .95) ** 4 + ((Y - .475) / .27) ** 4))
    k = np.clip(.23 + .23 * mid + .085 * n, 0, 1)[..., None]; m = b * (1 - k) + np.float32([1.0, .985, .945]) * k
    sun = np.exp(-(((X - .55) / .9) ** 2 + ((Y - .13) / .20) ** 2))[..., None]; m = m + sun * np.float32([.10, .075, .015])
    # the breath: clouds of it, a grain too small to see as beads, then the finest beads, each with its dark edge and its light
    rs = np.random.RandomState(9); f = blur(rs.rand(h, w).astype(np.float32), .75); f = (f - f.mean()) / f.std(); cl = noise(h, w, 74, 41, 4, .6)
    m = np.clip(m + (.0075 * f + .034 * cl)[..., None], 0, 1)
    q = 2; up = cv2.resize(m, None, fx=q, fy=q, interpolation=cv2.INTER_LINEAR); cnt = 5200
    xs, ys, rr = rs.rand(cnt) * w, rs.rand(cnt) * h, 1.3 + 2.9 * rs.rand(cnt) ** 2.6
    e = np.abs(xs / MS - GX - 540) / 540; busy = np.clip(np.maximum(e ** 2, np.abs(ys / h - .5) * 1.5) + .10, 0, 1); keep = rs.rand(cnt) < .22 + .78 * busy
    for x, y, r in zip(xs[keep], ys[keep], rr[keep]):
        c = (int(x * q * 16), int(y * q * 16)); R_ = r * q
        x0, y0, x1, y1 = [int(v) for v in (max(0, x * q - 3 * R_), max(0, y * q - 3 * R_), min(w * q, x * q + 3 * R_ + 2), min(h * q, y * q + 3 * R_ + 2))]
        if x1 - x0 < 3 or y1 - y0 < 3: continue
        gy, gx = np.mgrid[y0:y1, x0:x1].astype(np.float32); d = np.hypot(gx - x * q, gy - y * q) / R_; v = ((gy - y * q) + .5 * (gx - x * q)) / R_
        a = np.clip((1 - d) * R_ + .5, 0, 1); t = np.clip(v * .55 + .5, 0, 1); s = up[y0:y1, x0:x1]
        col = s * (.70 + .50 * t)[..., None] + (ss((t - .6) / .4) * .20)[..., None]; hi = np.exp(-(((gx - x * q) + .35 * R_) ** 2 + ((gy - y * q) + .38 * R_) ** 2) / (.26 * R_) ** 2)[..., None]
        col = col * (1 - hi) + hi; halo = np.clip(1 - np.abs(d - 1.35) / .5, 0, 1) * .05
        up[y0:y1, x0:x1] = (s * (1 - halo[..., None])) * (1 - a[..., None]) + np.clip(col, 0, 1) * a[..., None]
    return np.clip(cv2.resize(up, (w, h), interpolation=cv2.INTER_AREA), 0, 1)


# ---------------------------------------------------------------- the writing: strokes of a finger, each a list of splines joined at a corner; em = the height of the S and of every digit
def spline(pts, step=.02):
    p = np.float64(pts); p = np.vstack([2 * p[0] - p[1], p, 2 * p[-1] - p[-2]]); out = []
    for i in range(1, len(p) - 2):
        a, b, c, d = p[i - 1:i + 3]; t0 = 0; t1 = t0 + np.linalg.norm(b - a) ** .5; t2 = t1 + np.linalg.norm(c - b) ** .5; t3 = t2 + np.linalg.norm(d - c) ** .5
        for t in np.linspace(t1, t2, max(2, int(np.linalg.norm(c - b) / step)), endpoint=False):
            A1 = (t1 - t) / (t1 - t0) * a + (t - t0) / (t1 - t0) * b; A2 = (t2 - t) / (t2 - t1) * b + (t - t1) / (t2 - t1) * c; A3 = (t3 - t) / (t3 - t2) * c + (t - t2) / (t3 - t2) * d
            B1 = (t2 - t) / (t2 - t0) * A1 + (t - t0) / (t2 - t0) * A2; B2 = (t3 - t) / (t3 - t1) * A2 + (t - t1) / (t3 - t1) * A3; out.append((t2 - t) / (t2 - t1) * B1 + (t - t1) / (t2 - t1) * B2)
    out.append(p[-2]); return np.array(out)


LOOP = [(.50, -.55), (.36, -.665), (.15, -.60), (.03, -.34), (.12, -.07), (.29, -.015), (.44, -.14), (.52, -.36), (.545, -.60)]
GLYPHS = {
    'S': (.58, [[[(.56, -.80), (.45, -.955), (.26, -.985), (.08, -.86), (.08, -.67), (.28, -.525), (.50, -.39), (.565, -.20), (.44, -.03), (.22, .005), (.01, -.12)]]]),
    't': (.44, [[[(.21, -.90), (.20, -.55), (.19, -.24), (.25, -.04), (.42, -.045)]], [[(.01, -.625), (.20, -.645), (.42, -.665)]]]),
    'a': (.60, [[LOOP, [(.545, -.60), (.53, -.34), (.545, -.10), (.66, -.02)]]]),
    'g': (.56, [[LOOP, [(.545, -.60), (.54, -.25), (.52, .10), (.36, .285), (.15, .27), (.03, .15)]]]),
    'e': (.54, [[[(.05, -.315), (.27, -.33), (.50, -.385), (.475, -.565), (.29, -.665), (.10, -.565), (.02, -.33), (.11, -.09), (.31, -.005), (.54, -.10)]]]),
    '0': (.62, [[[(.34, -.985), (.13, -.86), (.03, -.52), (.11, -.14), (.30, .0), (.50, -.13), (.59, -.48), (.52, -.84), (.34, -.985), (.235, -.948)]]]),
    '1': (.34, [[[(.02, -.76), (.16, -.86), (.27, -.985)], [(.27, -.985), (.265, -.50), (.27, .0)]]]),
    '2': (.62, [[[(.05, -.73), (.13, -.92), (.33, -.985), (.53, -.85), (.52, -.62), (.34, -.36), (.03, -.02)], [(.03, -.02), (.30, -.04), (.62, -.01)]]]),
    '3': (.60, [[[(.05, -.85), (.26, -.985), (.50, -.86), (.46, -.63), (.22, -.53)], [(.22, -.53), (.48, -.47), (.575, -.25), (.42, -.03), (.18, .0), (.0, -.13)]]]),
    '4': (.70, [[[(.37, -.985), (.18, -.63), (.01, -.29)], [(.01, -.29), (.35, -.30), (.70, -.31)]], [[(.51, -.60), (.505, -.30), (.50, .0)]]]),
    '5': (.60, [[[(.54, -.965), (.34, -.965), (.13, -.96)], [(.13, -.96), (.10, -.76), (.08, -.54)], [(.08, -.54), (.31, -.625), (.54, -.49), (.57, -.23), (.38, -.02), (.16, .0), (.0, -.10)]]]),
    '6': (.60, [[[(.45, -.975), (.21, -.77), (.05, -.42), (.09, -.12), (.29, .005), (.50, -.10), (.565, -.31), (.42, -.51), (.21, -.47), (.07, -.27)]]]),
    '7': (.58, [[[(.02, -.95), (.30, -.965), (.57, -.95)], [(.57, -.95), (.40, -.55), (.23, .0)]]]),
    '8': (.60, [[[(.525, -.78), (.46, -.93), (.31, -.985), (.12, -.89), (.13, -.67), (.31, -.52), (.54, -.34), (.545, -.11), (.31, .005), (.07, -.09), (.06, -.31), (.27, -.50), (.46, -.63), (.525, -.78), (.46, -.93)]]]),
    '9': (.60, [[[(.50, -.67), (.35, -.51), (.14, -.55), (.05, -.75), (.17, -.945), (.38, -.975), (.53, -.82), (.55, -.52), (.47, -.20), (.33, .0)]]])}
EM, PEN, RIM = 176, 41, 7.5                                      # the em in the sheet, the finger's width, the pushed water beside it
BOX = 26                                                        # clear room round a letter in its cell


def dense(ch):
    out = []
    for st in GLYPHS[ch][1]:
        p = np.vstack([spline(s) for s in st]); out.append(p[np.r_[True, np.linalg.norm(np.diff(p, axis=0), axis=1) > 1e-4]])
    return out


def strokes_of(ch):
    out = []
    for st in GLYPHS[ch][1]:
        p = np.vstack([spline(s) for s in st]); p = p[np.r_[True, np.linalg.norm(np.diff(p, axis=0), axis=1) > 1e-4]]
        d = np.r_[0, np.cumsum(np.linalg.norm(np.diff(p, axis=0), axis=1))]; n = max(4, int(round(d[-1] / .05))); s = np.linspace(0, d[-1], n + 1)
        q = np.stack([np.interp(s, d, p[:, 0]), np.interp(s, d, p[:, 1])], 1)
        # the pen's time along it: slower where it turns, at its beginning and end (so much of the whole, 0..1)
        v = np.diff(q, axis=0); a = np.arctan2(v[:, 1], v[:, 0]); turn = np.abs((np.diff(a) + math.pi) % (2 * math.pi) - math.pi); turn = np.r_[turn[:1], turn, turn[-1:]]; turn = np.convolve(np.r_[turn[:1], turn, turn[-1:]], [.25, .5, .25], 'valid')
        cost = np.linalg.norm(v, axis=1) * (1 + 1.15 * np.minimum((turn[:-1] + turn[1:]) / 2, 1.0)); cost[0] *= 1.4; cost[-1] *= 1.4; out.append((q, np.r_[0, np.cumsum(cost)]))
    return out


def corners(ch):
    """Where a stroke turns a corner: its bands end and begin again there, each with its own round end."""
    out = []
    for st, (q, _) in zip(GLYPHS[ch][1], strokes_of(ch)): out.append([int(np.argmin(np.linalg.norm(q - np.float64(s[0]), axis=1))) for s in st[1:]])
    return out


def widths(ch):
    """For every point of every stroke, how wide its band may be to its left and right (em): full, but not into what the finger writes later."""
    st = strokes_of(ch); full = (PEN / 2 + RIM + 15) / EM; out = []; own = [np.r_[0, np.cumsum(np.linalg.norm(np.diff(q, axis=0), axis=1))] for q, _ in st]
    for i, (q, _) in enumerate(st):
        d = np.gradient(q, axis=0); d /= np.maximum(np.linalg.norm(d, axis=1, keepdims=True), 1e-6); nn = np.stack([-d[:, 1], d[:, 0]], 1); rows = []; a = np.unwrap(np.arctan2(d[:, 1], d[:, 0])); bend = np.gradient(a) / np.maximum(np.gradient(own[i]), 1e-6); bend = np.convolve(np.pad(bend, 1, 'edge'), np.ones(3) / 3, 'valid')
        for j in range(len(q)):
            later = np.vstack([q[own[i] > own[i][j] + 1.5 * PEN / EM]] + [p for p, _ in st[i + 1:]] + [np.float64([[99, 99]])]); r = []
            for sg in (1, -1):
                w = (PEN / 2 + .5) / EM
                while w < full and np.linalg.norm(later - (q[j] + sg * nn[j] * (w + .02)), axis=1).min() > w + .02: w += .01
                inner = 1 / (bend[j] * sg) * .92 if bend[j] * sg > 1e-3 else 9; r.append(max(min(w, full, inner), (PEN / 2 + .5) / EM))
            rows.append(r)
        out.append(np.float64(rows))
    return out


def stroke_mask(polys, width, w, h, q=4):
    im = np.zeros((h * q, w * q), np.uint8)
    for p in polys:
        pts = np.round(p * q * 16).astype(np.int32).reshape(-1, 1, 2); cv2.polylines(im, [pts], False, 255, max(1, int(round(width * q))), cv2.LINE_AA, 4)
        for e in (p[0], p[-1]): cv2.circle(im, tuple(np.round(e * q * 16).astype(int)), int(width * q * 8), 255, -1, cv2.LINE_AA, 4)
    return cv2.resize(im, (w, h), interpolation=cv2.INTER_AREA).astype(np.float32) / 255


def letter(ch, seed):
    """A letter wiped by a wet finger: clear deep glass, shaded under its upper edge, lit along its lower one; the pushed water standing round it, uneven, bright where the light falls."""
    ps = dense(ch); a = np.vstack(ps) * EM; x0, y0 = a.min(0) - PEN / 2 - BOX; x1, y1 = a.max(0) + PEN / 2 + BOX; w, h = int(math.ceil(x1 - x0)), int(math.ceil(y1 - y0)); pp = [s * EM - (x0, y0) for s in ps]
    mi, mo = stroke_mask(pp, PEN, w, h), stroke_mask(pp, PEN + 2 * RIM, w, h)
    n = noise(h, w, 30, seed, 2); mo = np.clip((blur(mo, 2.2) + n * .17 - .5) * 3.4 + .5, 0, 1); mo = np.maximum(mo, mi)
    yy = np.mgrid[0:h, 0:w][0].astype(np.float32); t = np.clip((yy + y0) / EM + 1.02, 0, 1.3)[..., None] / 1.3
    c = np.float32([.035, .30, .62]) * (1 - t) + np.float32([.02, .22, .47]) * t; c = c * (1 + .10 * noise(h, w, 46, seed + 5, 2))[..., None]
    core = blur(mi, 7); c = c + (ss((core - .62) / .38) * .055)[..., None] * np.float32([.5, 1, 1.2])                                        # a little lighter along its middle
    ins = blur(mi, 5.5); up = np.clip(1 - shift(ins, 5, 8), 0, 1); c = c * (1 - .62 * up[..., None])
    low = np.clip(1 - shift(ins, -5, -9), 0, 1) * (1 - .6 * up); c = c + (low * .74)[..., None] * np.float32([.22, .74, .88])
    thin = np.clip(1 - shift(blur(mi, 1.6), -2.0, -3.4), 0, 1) * (1 - up); c = c + (thin ** 1.5 * .40)[..., None]                                 # a thin wet glint along the lower edge
    out = flat((.03, .20, .30), blur(shift(mo, 3, 7), 5) * .42)
    ridge = np.clip(mo - mi, 0, 1); hi = np.clip(blur(mo, 1.6) - shift(blur(mo, 2.6), 4, 6), 0, 1)[..., None]; lo = np.clip(blur(mo, 1.6) - shift(blur(mo, 2.6), -4, -6), 0, 1)[..., None]
    rc = np.clip(np.float32([.86, .965, .99]) + (hi - .28) * np.float32([.45, .20, .12]) - lo * np.float32([.42, .20, .10]), 0, 1)
    out = over(out, np.dstack([rc, ridge * .96])); out = over(out, np.dstack([np.clip(c, 0, 1), mi]))
    return out, (x0 / EM, y0 / EM)


# ---------------------------------------------------------------- the glass's other water
def drip():
    """A letter's drip and a runner's lane: clear deep glass between two edges of pushed water; 44 x 200, its head at the top fading."""
    w, h = 44, 200; yy, xx = np.mgrid[0:h, 0:w].astype(np.float32); half = 8.2 + 1.3 * np.sin(yy / 33) + .8 * np.sin(yy / 13 + 1); d = xx + .5 - w / 2 - 1.5 * np.sin(yy / 41)
    mi, mo = np.clip(half - np.abs(d) + .5, 0, 1), np.clip(half + 4.6 - np.abs(d) + .5, 0, 1); t = np.clip(d / 17 + .5, 0, 1)[..., None]
    c = np.float32([.03, .27, .50]) * (1 - t) + np.float32([.22, .68, .88]) * t; o = flat((.03, .20, .30), blur(shift(mo, 2, 3), 3) * .30); o = over(o, flat((.88, .97, 1.0), np.clip(mo - mi, 0, 1) * .92)); return over(o, np.dstack([c, mi]))


def lane():
    """Where a drop has run: the garden clearer and darker in it, small beads left standing; 70 x 300."""
    w, h = 70, 300; yy, xx = np.mgrid[0:h, 0:w].astype(np.float32); cx = w / 2 + 5 * np.sin(yy / 60); half = 9.5 + 2.6 * noise(h, w, 50, 3, 2)[:, :1]
    d = xx - cx; inn = np.clip(half - np.abs(d) + .5, 0, 1); outr = np.clip(half + 3.6 - np.abs(d) + .5, 0, 1); t = np.clip(d / half * .5 + .5, 0, 1)[..., None]
    c = np.float32([.04, .30, .42]) * (1 - t) + np.float32([.40, .80, .88]) * t; o = flat((1, 1, 1), np.clip(outr - inn, 0, 1) * .55); return over(o, np.dstack([c, inn * .52]))


def rim():
    """The pushed water round a clear place, laid along its edge again and again (its ends meet): 512 along, 64 across, its outside at the top: clear water between two bright lines, slow in its thickness; the light comes with the points' colours."""
    w, h = 512, 64; yy, xx = np.mgrid[0:h, 0:w].astype(np.float32); f = 2 * math.pi / w
    top = 21 + 2.4 * np.sin(xx * f * 3 + 1) + 1.5 * np.sin(xx * f * 7 + 2.2); bot = 42 + 1.5 * np.sin(xx * f * 4 + .5) + .7 * np.sin(xx * f * 9 + 2)
    m = np.clip(yy - top + .5, 0, 1) * np.clip(bot - yy + .5, 0, 1); u = np.clip((yy - top) / (bot - top), 0, 1)
    l1, l2 = np.exp(-((u - .20) / .13) ** 2), np.exp(-((u - .88) / .10) ** 2); dk = np.exp(-((u - .62) / .20) ** 2); sp = .5 + .5 * np.sin(xx * f * 5 + .8) * np.sin(xx * f * 2)
    c = np.float32([.70, .90, .955]) + l1[..., None] * np.float32([.36, .14, .08]) * (.65 + .5 * sp)[..., None] + l2[..., None] * np.float32([.24, .09, .04]) - dk[..., None] * np.float32([.20, .10, .05])
    sh = np.clip(1 - np.abs(yy - (bot + 4)) / 13, 0, 1) * np.clip(yy - bot + 1, 0, 1) * .34 + np.clip(1 - np.abs(yy - top + 3) / 12, 0, 1) * np.clip(top - yy, 0, 1) * .15
    o = flat((.03, .22, .34), sh); return over(o, np.dstack([np.clip(c, 0, 1), m * np.clip(.74 + .26 * l1 + .2 * l2, 0, 1)]))


def trail():
    """The wet lines a leaf leaves: across them the leaf's length (512, the stem at the bottom), along them 96 px of its way."""
    w, h = 96, 512; rs = np.random.RandomState(3); y = np.arange(h, dtype=np.float32); a = np.zeros((h, w), np.float32) + .07; f = 2 * math.pi / w; xx = np.arange(w, dtype=np.float32)
    for i in range(30):
        c, s = rs.uniform(6, h - 6), rs.uniform(.8, 1.9) if i % 3 else rs.uniform(4, 11); k = rs.uniform(.35, .95) * (1 if i % 3 else .55); wave = c + 1.2 * np.sin(xx * f + rs.uniform(0, 6))
        a = np.maximum(a, k * np.exp(-((y[:, None] - wave[None]) / s) ** 2))
    return flat((1, 1, .97), a * ss(np.minimum(y, h - 1 - y) / 16)[:, None])


def soft(): n = 128; yy, xx = np.mgrid[0:n, 0:n].astype(np.float32) - (n - 1) / 2; return flat((1, 1, 1), ss(1 - np.hypot(xx, yy) / (n / 2 - 1)))
def ring():
    n = 160; yy, xx = np.mgrid[0:n, 0:n].astype(np.float32) - (n - 1) / 2; r = np.hypot(xx, yy) / (n / 2); w = np.clip(1 - np.abs(r - .84) / .12, 0, 1) ** 1.3; return flat((1, 1, 1), w * (.72 + .28 * np.clip(-(xx + yy) / n + .5, 0, 1)))
def glint():
    n = 96; yy, xx = np.mgrid[0:n, 0:n].astype(np.float32) - (n - 1) / 2; ax, ay, r = np.abs(xx) / (n / 2), np.abs(yy) / (n / 2), np.hypot(xx, yy) / (n / 2)
    return flat((1, 1, 1), np.clip(np.clip(np.clip(1 - (np.sqrt(ax) + np.sqrt(ay)), 0, 1) * 5.2, 0, 1) + .55 * np.clip(1 - r / .42, 0, 1) ** 2, 0, 1))


# ---------------------------------------------------------------- the leaf that wipes
LEAF_L, LEAF_S = 1240, .74                                       # its length on the page (units), its picture's scale


def leaf():
    """The owner's own leaf stood on its stem, its veins sharpened at the new size, wet; with its half widths along its length and a small blurred shade."""
    s = load(SRC + 'leaf.png'); a = s[..., 3]; ys, xs = np.nonzero(a > .5); pts = np.stack([xs, ys], 1).astype(np.float64); m = pts.mean(0); _, _, vt = np.linalg.svd(pts[::50] - m, full_matrices=False); ax = vt[0]
    if ax[0] > 0: ax = -ax
    p = (pts - m) @ ax; k = LEAF_L * LEAF_S / (p.max() - p.min()); ang = math.atan2(ax[0], -ax[1]); c, n = math.cos(-ang), math.sin(-ang)
    pad = 16; hw = int(380 * LEAF_S); Wd, Hd = 2 * hw + 2 * pad, int(LEAF_L * LEAF_S) + 2 * pad; A = k * np.array([[c, -n], [n, c]]); tip = m + ax * p.max(); off = np.array([Wd / 2, pad]) - A @ tip
    pm = np.dstack([s[..., :3] * s[..., 3:], s[..., 3:]]); big = cv2.warpAffine(pm, np.float32(np.hstack([A, off[:, None]])), (Wd, Hd), flags=cv2.INTER_LANCZOS4)
    al = blur(np.clip(big[..., 3], 0, 1), 3.2)[..., None]; al = np.clip((al - .56) * 4.2 + .5, 0, 1); rgb = np.clip(big[..., :3] / np.maximum(big[..., 3:], 1e-3), 0, 1)
    core = cv2.erode((big[..., 3] > .97).astype(np.uint8), np.ones((5, 5), np.uint8)).astype(np.float32); fill = blur(core, 4)[..., None]; wide = blur(core, 30)[..., None]
    far = blur(rgb * core[..., None], 30) / np.maximum(wide, 1e-4); sf = blur(rgb * core[..., None], 4) / np.maximum(fill, 1e-3); sf = np.where(fill > .02, sf, far); rgb = np.where(core[..., None] > .5, rgb, sf)
    rgb = rgb + (rgb - blur(rgb, 4)) * .9 + (rgb - blur(rgb, 1.3)) * .8
    yy, xx = np.mgrid[0:Hd, 0:Wd].astype(np.float32); u = (yy - pad) / (LEAF_L * LEAF_S); v = (xx - Wd / 2) / hw
    rgb = rgb * (1 - .10 * ss(v * 1.6))[..., None] + (.12 * np.exp(-(((v + .28) / .16) ** 2 + ((u - .36) / .30) ** 2)))[..., None] * np.float32([.9, 1, .6])
    edge = np.clip(al[..., 0] - shift(blur(al[..., 0], 4), -4, -5), 0, 1); rgb = np.clip(rgb * (1 - .30 * edge[..., None]), 0, 1).astype(np.float32)
    rs = np.random.RandomState(8); spots = []; ln = np.clip(blur(rgb, 3) * 1.10 + .05, 0, 1)
    while len(spots) < 58:                                       # wet: beads standing on it
        x, y = rs.uniform(0, Wd - 1), rs.uniform(70, Hd - 120); r = 3.4 + 15 * rs.rand() ** 2.4
        if any(al[int(np.clip(y + b, 0, Hd - 1)), int(np.clip(x + a_, 0, Wd - 1)), 0] < .95 for a_, b in ((0, 0), (-22, -22), (22, 22), (22, -22), (-22, 22))) or any(math.hypot(x - t[0], y - t[1]) < (r + t[2]) * 1.6 for t in spots): continue
        spots.append((x, y, r)); n_ = int(r * 3.4) + 6; b = lens(ln, x, y, r, rs.uniform(1, 1.16), rs.uniform(0, 6.3), n_, 3); b[..., :3] = np.where(b[..., 3:] < 1, b[..., :3] * np.float32([.6, .9, .5]), b[..., :3]); paste(rgb, b, x - n_ / 2, y - n_ / 2)
    # flat colour outside the leaf, so that its picture packs small
    rgb = np.where(al > 0, rgb, np.float32([.30, .62, .06])); im = np.dstack([rgb, al]); prof = []
    for i in range(25):
        y = pad + (1 - i / 24) * LEAF_L * LEAF_S; row = np.nonzero(al[int(np.clip(y, 0, Hd - 1)), :, 0] > .5)[0]; prof.append([round((row.min() - Wd / 2) / LEAF_S, 1), round((row.max() - Wd / 2) / LEAF_S, 1)] if len(row) else [0, 0])
    sw, sh = Wd // 5, Hd // 5; shade = flat((1, 1, 1), cv2.resize(blur(np.pad(al[..., 0], 40), 15), (sw + 16, sh + 16), interpolation=cv2.INTER_AREA))
    return im, dict(length=LEAF_L, scale=LEAF_S, tip=[Wd / 2, pad], size=[Wd, Hd], edge=prof, shadeSpan=[Wd + 80, Hd + 80, 40]), shade


# ---------------------------------------------------------------- packing and writing
def pack(cells, width):
    """Shelves, the tallest first; 6 px between."""
    order = sorted(cells, key=lambda k: (-cells[k].shape[0], k)); x = y = 6; row = 0; at = {}
    for k in order:
        h, w = cells[k].shape[:2]
        if x + w + 6 > width: x, y, row = 6, y + row + 6, 0
        at[k] = (x, y); x += w + 6; row = max(row, h)
    H = int(math.ceil((y + row + 6) / 4) * 4); sheet = np.zeros((H, width, 4), np.float32)
    for k in order: h, w = cells[k].shape[:2]; sheet[at[k][1]:at[k][1] + h, at[k][0]:at[k][0] + w] = cells[k]
    return sheet, {k: [at[k][0], at[k][1], cells[k].shape[1], cells[k].shape[0]] for k in order}


def bytes8(a): return np.uint8(np.round(np.clip(a, 0, 1) * 255))


def bleed(im, n=2):
    """The colours carried a few px past the edge (clear there), so that no filter pulls a dark fringe in; plain black farther out packs well."""
    a = im[..., 3] > .004; rgb = np.where(a[..., None], im[..., :3], 0); w = a.astype(np.float32); k = 2 * n + 1
    s = cv2.blur(rgb, (k, k), borderType=cv2.BORDER_CONSTANT); c = cv2.blur(w, (k, k), borderType=cv2.BORDER_CONSTANT)[..., None]
    return np.dstack([np.where(a[..., None], rgb, np.where(c > 1e-6, s / np.maximum(c, 1e-6), 0)), im[..., 3]])


def png(name, a): a = bytes8(bleed(a)); a[a[..., 3] < 2, 3] = 0; Image.fromarray(a, 'RGBA').save(DEC + name, optimize=True); print(name, a.shape[1], a.shape[0], os.path.getsize(DEC + name))
def jpg(name, a, quality): a = bytes8(a); Image.fromarray(a, 'RGB').save(DEC + name, quality=quality, subsampling=0, optimize=True, progressive=False); print(name, a.shape[1], a.shape[0], os.path.getsize(DEC + name))


def fl(v, n=4): v = ('%.*f' % (n, v)).rstrip('0').rstrip('.'); return ('0' if v in ('-0', '') else v) + 'f'


def wrapped(values, indent, width=170):
    lines, line = [], indent
    for v in values:
        if len(line) + len(v) + 2 > width: lines.append(line.rstrip()); line = indent
        line += v + ', '
    return lines + [line.rstrip()]


def code(size, at, leaf):
    """The kit's file: every cell's box, the letters with their strokes, the leaf."""
    q = ['// Written by tools/droplet-drop/passage_sheets.py with Decor/droplet-passage*.png and .jpg; do not edit by hand.',
         'namespace Bloomlings.Client.UI.Design', '{',
         '    /// <summary>',
         "    /// The pictures of Droplet Drop's passage between milestones in their own pixels: the sheet's cells (<c>Decor/droplet-passage.png</c>), the",
         '    /// letters and digits a drop writes with their strokes, the leaf that wipes (<c>Decor/droplet-passage-leaf.png</c>) and the misted glass',
         '    /// (<c>Decor/droplet-passage-mist.jpg</c>, which covers the page as its background does).',
         '    /// </summary>',
         '    public static class DropletPassageSheet', '    {',
         '        public const int Width = %d, Height = %d, MistWidth = 1080, MistHeight = %d, LeafWidth = %d, LeafHeight = %d;' % (size[0], size[1], int(round(GH * MS)), *leaf['size']), '',
         "        /// <summary>The writing: the letters' height in the sheet (an em: the S's and every digit's), the finger's width and the pushed water's beside it, in its pixels.</summary>",
         '        public const float Em = %s, PenWidth = %s, RimWidth = %s;' % (fl(EM), fl(PEN), fl(RIM)), '',
         "        /// <summary>The leaf: its length on the page (units), its picture's scale, its tip's place in it, and the shade's reach round the picture (its pixels: the whole width and height, the margin).</summary>",
         '        public const float LeafLength = %s, LeafScale = %s, LeafTipX = %s, LeafTipY = %s, ShadeWidth = %s, ShadeHeight = %s, ShadeMargin = %s;' % (fl(leaf['length']), fl(leaf['scale']), fl(leaf['tip'][0]), fl(leaf['tip'][1]), *[fl(v) for v in leaf['shadeSpan']]), '']
    single = [n for n in sorted(at) if '-' not in n and not n[-1].isdigit()]
    for n in single: x, y, w, h = at[n]; q.append('        public static readonly Box %s = new Box(%df, %df, %df, %df);' % ({'leafshade': 'LeafShade'}.get(n, n.capitalize()), x, y, x + w, y + h))
    for name, key, doc in (('Beads', 'bead', "Beads of water, each with another corner of the garden in it: the lilies, the leaves, the lantern, the sky, the bushes, the pink flower, the floor's edge, the floor."), ('SmallBeads', 'small', 'The same beads small, for the little ones.')):
        q += ['', '        /// <summary>%s</summary>' % doc, '        public static readonly Box[] %s =' % name, '        {']
        for i in range(8): x, y, w, h = at[key + str(i)]; q.append('            new Box(%df, %df, %df, %df),' % (x, y, x + w, y + h))
        q.append('        };')
    q += ['', "        /// <summary>The leaf's edge along it from the stem's end to the tip, %d places: how far it reaches to the left and to the right of its picture's middle (units).</summary>" % len(leaf['edge']), '        public static readonly float[] LeafEdge =', '        {'] + wrapped([fl(v, 1) for e in leaf['edge'] for v in e], '            ') + ['        };']
    q += ['', '        /// <summary>The letters and digits a drop can write.</summary>', '        public static readonly DropletGlyph[] Glyphs =', '        {']
    for ch in GLYPHS:
        x, y, w, h = at['glyph-' + ch]; st = strokes_of(ch); q += ["            new DropletGlyph('%s', %s, new Box(%df, %df, %df, %df), %s, %s," % (ch, fl(GLYPHS[ch][0]), x, y, x + w, y + h, *[fl(v) for v in ORIGIN[ch]])]
        for i, ((p, ts), ws, cs) in enumerate(zip(st, widths(ch), corners(ch))):
            q.append('                new DropletStroke(new[] { %s }, new[]' % ', '.join(str(c) for c in [0] + cs + [len(p) - 1])); q.append('                {')
            q += wrapped([fl(v, n) for (px, py), t, (l, r) in zip(p, ts, ws) for v, n in ((px, 4), (py, 4), (t, 4), (l, 3), (r, 3))], '                    '); q.append('                })' + (')' if i == len(st) - 1 else '') + ',')
    return '\n'.join(q + ['        };', '    }', '}', ''])


ORIGIN = {}


def main():
    g = garden(); sharp = blur(g, 1.2); jpg('droplet-passage-mist.jpg', mist(g), 83); cells = {}
    for i, ch in enumerate(GLYPHS): cells['glyph-' + ch], ORIGIN[ch] = letter(ch, 11 + i)
    #  beads: each carries another corner of the garden: lilies, leaves, lamp, sky, bushes, pink flower, the floor's edge, the floor
    for i, (x, y, r, k, t) in enumerate(((GX + 170, 240, 25, 1.10, .4), (GX + 40, 80, 25, 1.0, 2.0), (GX + 1010, 260, 25, 1.18, 1.0), (GX + 620, 830, 25, 1.05, 3.1), (GX + 860, 1250, 25, 1.12, 5.0), (GX + 60, 1440, 25, 1.0, 4.2), (GX + 215, 2120, 25, 1.14, .9), (GX + 700, 2150, 25, 1.04, 2.6))):
        cells['bead%d' % i] = lens(sharp, x, y, r, k, t, 84)
        cells['small%d' % i] = resize(cells['bead%d' % i], 34, 34)                                     # for the little ones: a phone's sampler takes no smaller copy of its own
    cells['runner'] = lens(sharp, GX + 540, 900, 18, 1.75, .3, 84)
    for f in (drip, lane, rim, trail, soft, ring, glint): cells[f.__name__] = f()
    im, info, shade = leaf(); png('droplet-passage-leaf.png', im); cells['leafshade'] = shade; sheet, at = pack(cells, 1024); png('droplet-passage.png', sheet)
    with open(KIT, 'w', encoding='utf-8', newline='\n') as f: f.write(code((sheet.shape[1], sheet.shape[0]), at, info))
    for p in (DEC + 'droplet-background.jpg', DEC + 'droplet-branch.png', DEC + 'droplet-leaf.png', DEC + 'droplet-pot.png', DEC + 'droplet-plank.png', SRC + 'leaf.png'): print('  from', os.path.relpath(p, REPO), hashlib.sha256(open(p, 'rb').read()).hexdigest())
    for n in ('droplet-passage-mist.jpg', 'droplet-passage.png', 'droplet-passage-leaf.png'): print('  output', n, hashlib.sha256(open(DEC + n, 'rb').read()).hexdigest())


if __name__ == '__main__': main()
