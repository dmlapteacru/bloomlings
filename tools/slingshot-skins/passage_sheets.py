"""The prepared pictures of Twig's Slingshot+'s passage between two tables, "the bull's eye" (the owner's word of 2026-12-23: "a custom
passage for each mini-game", his choice "slingshot 3"): the round wooden target, its middle board with the next reward's cream bed and with
the red, cream and yellow eye, the boards and halves they break into, and two sheets of small things (rope, grass, leaves, splinters; flash,
cracks, glow, shades, dust). All painted here, no source picture. Nothing about a reward, a number or a table is in them: those are drawn live
(the flowered sign, the acorn, the chest and the glint are pictures the game has already). The motion is SlingshotPassage in the kit.

Writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/slingshot-passage-*.png and the kit's SlingshotPassageSheet.cs (every cell's box, its
scale and, for a piece, where its middle was in the target), the same bytes every time.

Usage: python3 -I tools/slingshot-skins/passage_sheets.py
"""
import hashlib, math, os
import numpy as np, cv2
from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
OUT = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor', '')
KIT = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'UI', 'Design', 'SlingshotPassageSheet.cs')
cv2.setNumThreads(1)
Q = 2                                                       # everything is painted this much finer than the page and brought down
R, RIM = 462, 326                                           # the target's and its middle board's radii (page px of a 1080 px page)
BED = 288                                                   # the middle board's face inside its turned ring
T = 26                                                      # the target's thickness, seen under it
PIECE, HALF = .85, .75                                      # the broken pieces' sizes in their pictures
CREAM, RED, YEL, HONEY, RAW = [np.float32(c) for c in ((.985, .925, .800), (.865, .255, .185), (.995, .765, .190), (.900, .635, .340), (.985, .845, .600))]
LIGHT = np.float32([-.44, -.70, .60]); LIGHT /= np.linalg.norm(LIGHT)
EDGES = [-R, -334, -200, -68, 64, 197, 332, R]              # the seven boards' joints
RINGS = [(R + 20, RED), (401, CREAM), (352, RED)]
SIGN_FOOT = 830 - 1290 + 92                                 # the sign's lower edge over the target's middle: its shade is on the boards


# ---------------------------------------------------------------- helpers: float pictures 0..1, straight alpha
def blur(a, s): return cv2.GaussianBlur(a.astype(np.float32), (0, 0), s) if s > .2 else a.astype(np.float32)


def noise(h, w, cx, cy, seed, octaves=1, gain=.5):
    out = np.zeros((h, w), np.float32); amp = 1; tot = 0
    for o in range(octaves):
        a, b = max(1.5, cx / 2 ** o), max(1.5, cy / 2 ** o)
        r = np.random.RandomState(seed + o * 17).rand(int(h / b) + 5, int(w / a) + 5).astype(np.float32) * 2 - 1
        big = cv2.resize(r, (int(r.shape[1] * a), int(r.shape[0] * b)), interpolation=cv2.INTER_CUBIC)
        out += big[int(b):int(b) + h, int(a):int(a) + w] * amp; tot += amp; amp *= gain
    return out / tot


def premul(a): return np.dstack([a[..., :3] * a[..., 3:], a[..., 3:]])
def straight(p): a = np.clip(p[..., 3:], 0, 1); return np.dstack([np.clip(p[..., :3] / np.maximum(a, 1e-5), 0, 1), a])
def resize(a, w, h): return straight(cv2.resize(premul(a), (int(w), int(h)), interpolation=cv2.INTER_AREA))
def scaled(a, k): return resize(a, round(a.shape[1] * k), round(a.shape[0] * k))
def shift(a, dx, dy): return cv2.warpAffine(a, np.float32([[1, 0, dx], [0, 1, dy]]), (a.shape[1], a.shape[0]))


def over(bot, top):
    a = top[..., 3:] + bot[..., 3:] * (1 - top[..., 3:])
    return np.dstack([(top[..., :3] * top[..., 3:] + bot[..., :3] * bot[..., 3:] * (1 - top[..., 3:])) / np.maximum(a, 1e-5), a])


def shade(col, h, bump=1.0, gloss=.22):
    """Paint lit from the upper left over a height field (px); its shadows stay warm."""
    gx, gy = cv2.Sobel(h, cv2.CV_32F, 1, 0, ksize=3) / 8 * bump, cv2.Sobel(h, cv2.CV_32F, 0, 1, ksize=3) / 8 * bump
    n = 1 / np.sqrt(gx * gx + gy * gy + 1); l = (-gx * LIGHT[0] - gy * LIGHT[1] + LIGHT[2]) * n / LIGHT[2]
    c = col * np.clip(.40 + .60 * l, .34, 1.22)[..., None] ** np.float32([.80, 1.05, 1.12])
    return c + (np.float32([1, .97, .88]) - c) * np.clip(np.clip(l - 1.10, 0, 1) * gloss * 2.2, 0, .8)[..., None]


def wood(h, w, seed, base=HONEY, along='y', strong=1.0):
    """The owner's kind of wood: warm, a few flowing dark strokes round a knot or two, fine fibres."""
    if along == 'x': return tuple(cv2.rotate(k, cv2.ROTATE_90_CLOCKWISE) for k in wood(w, h, seed, base, 'y', strong))
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32); rs = np.random.RandomState(seed)
    f = xx * .030 / Q * 2 + noise(h, w, 170 * Q, 520 * Q, seed, 2) * 3.4
    for i in range(max(1, int(h * w / (260 * 520 * Q * Q)))):
        kx, ky, r = rs.uniform(0, w), rs.uniform(0, h), rs.uniform(16, 30) * Q
        f += 2.6 * np.exp(-(((xx - kx) / r) ** 2 + ((yy - ky) / (r * 3.2)) ** 2)) * rs.choice([-1, 1])
    t = f - np.floor(f); line = np.exp(-((t - .5) / .055) ** 2) * (.45 + .55 * np.clip(noise(h, w, 60 * Q, 190 * Q, seed + 3) * 2 + .5, 0, 1))
    lit = np.exp(-((t - .60) / .06) ** 2) * .5
    fib = noise(h, w, 5 * Q, 150 * Q, seed + 5, 2); broad = noise(h, w, 90 * Q, 420 * Q, seed + 9)
    c = base * (1 + strong * (.06 * fib + .09 * broad))[..., None]
    c = c * (1 - strong * line * .34)[..., None] * (1 - np.float32([0, .10, .22]) * (strong * line)[..., None])
    return np.clip(c + lit[..., None] * strong * .07, 0, 1), line, fib


# ---------------------------------------------------------------- the target
N = 2 * R + 36                                              # its canvas; its middle at (N / 2, N / 2)


def nail(c, x, y, cx, cy, r=8.5):
    d = np.hypot(x - cx, y - cy); s = np.clip(1 - np.hypot(x - cx - 2.5, y - cy - 4.5) / (r * 1.7), 0, 1) ** .8 * .55
    c *= (1 - s[..., None] * np.float32([.75, .85, .9]))
    m = np.clip((r - d) * Q + .5, 0, 1)[..., None]; z = np.sqrt(np.clip(1 - (d / r) ** 2, 0, 1))
    l = np.clip((-(x - cx) * .44 - (y - cy) * .7) / r + z * .6, 0, 1.4)
    t = np.float32([.97, .80, .47]) * (.55 + .55 * l)[..., None]; t = t + (1 - t) * np.clip(l - .92, 0, 1)[..., None] * 1.6
    c[:] = c * (1 - m) + np.clip(t, 0, 1) * m


def disc():
    """The painted boards; returns the paint, the alpha, the board of each pixel, the places."""
    n = N * Q; yy, xx = np.mgrid[0:n, 0:n].astype(np.float32); x, y = (xx + .5) / Q - N / 2, (yy + .5) / Q - N / 2
    r = np.hypot(x, y); rs = np.random.RandomState(8)
    bare, line, fib = wood(n, n, 41)
    h = np.zeros((n, n), np.float32); alpha = h.copy(); idx = np.full((n, n), -1, np.int32); tone = np.ones((n, n), np.float32); worn = h.copy()
    rough = noise(n, n, 26 * Q, 26 * Q, 5, 2); fine = noise(n, n, 5 * Q, 26 * Q, 6, 2)
    for i in range(7):
        wob, wob2 = [noise(n, 1, 1 * Q, 150 * Q, 70 + i + j)[:, :1] * 1.4 for j in (0, 1)]
        a, b = EDGES[i] + (2.0 if i else 0) + wob, EDGES[i + 1] - (2.0 if i < 6 else 0) + wob2
        ry = R + rs.uniform(-7, 5)
        d = np.minimum(x - a if i else 1e3, b - x if i < 6 else 1e3); e = ry - r + rough * 1.5
        m = np.clip(np.minimum(d, e) * Q + .5, 0, 1); alpha = np.maximum(alpha, m); inside = (np.minimum(d, e) > -.25)
        prof = 8.0 * (1 - np.clip(1 - d / 11, 0, 1) ** 2) + 11 * (1 - np.clip(1 - e / 15, 0, 1) ** 2)
        h = np.where(inside, prof, h); idx = np.where(inside, i, idx); tone = np.where(inside, 1 + rs.uniform(-.035, .035), tone)
        worn = np.where(inside, np.maximum(np.exp(-np.clip(d - 1.5, 0, 99) / 3.0), np.exp(-np.clip(e - 1.5, 0, 99) / 3.2)), worn)
    paint = np.zeros((n, n, 3), np.float32); rr = r + rough * 1.6 + fine * .8; lines = np.zeros((n, n), np.float32)
    for R_, c in RINGS:
        k = np.clip((R_ - rr) * Q / 1.6 + .5, 0, 1)[..., None]; paint = paint * (1 - k) + c * k
        if R_ < R: lines = np.maximum(lines, np.exp(-((rr - R_ - 1.0) / 2.2) ** 2))
    paint = paint * (1 - .16 * lines)[..., None]
    brush = noise(n, n, 7 * Q, 210 * Q, 12, 2); paint = paint * (1 + .070 * brush + .025 * fib - .11 * line)[..., None]
    # a little of the paint is gone: along the joints, at the rim, in a few long scratches
    s = noise(n, n, 5 * Q, 90 * Q, 33); scr = np.clip((s - .66) * 9, 0, 1) * np.clip(noise(n, n, 120 * Q, 160 * Q, 34) * 3 - .5, 0, 1)
    gone = np.maximum(np.clip((worn * (1.0 + rough + fine * .5) - .66) * 4, 0, 1), scr * .8)
    col = paint * (1 - gone[..., None]) + bare * 1.05 * gone[..., None]
    hh = blur(h, .7 * Q) * Q + blur(1 - gone, 1.0 * Q) * 1.6 * Q + brush * .5 * Q      # the paint has a thickness of its own
    wash = (1.075 - .17 * np.clip((x * .55 + y * .85 + R) / (2.6 * R), 0, 1))[..., None]
    front = np.clip(shade(col * tone[..., None] * wash, hh, .95, .30), 0, 1)
    for i in range(7):                                      # nails in two rows, over the battens behind
        cx = (EDGES[i] + EDGES[i + 1]) / 2 + (14 if i == 0 else -14 if i == 6 else 0)
        for cy in (-376, 376) if 1 < i < 5 else (-150, 150) if i in (0, 6) else (-262, 262): nail(front, x, y, cx + rs.uniform(-3, 3), cy + rs.uniform(-4, 4))
    # the sign's shade over its upper boards, on the whole target only
    k = np.clip((SIGN_FOOT + 26 - y) / 34, 0, 1) * np.clip((340 - np.abs(x)) / 60, 0, 1)
    return front, front * (1 - np.float32([.38, .46, .46]) * (k * k * (3 - 2 * k))[..., None]), alpha, idx, x, y


def side(top, t):
    """A broken piece's thickness: its own shape once more under it, in the shade."""
    m = top[..., 3]; a = m.copy()
    for k in range(1, int(t * Q) + 1, 2): a = np.maximum(a, shift(m, 0, k))
    g = noise(m.shape[0], m.shape[1], 5 * Q, 60 * Q, 88, 2); c = np.float32([.60, .345, .155]) * (1 + .18 * g)[..., None]
    return over(np.dstack([np.clip(c, 0, 1), a]), top)


def whole(front, alpha, x, y):
    """The boards on their thickness, the grooves between them dark."""
    body = np.clip(np.hypot(x, y - 5) * -Q + (R - 7) * Q + .5, 0, 1); low = body.copy()
    pad = np.zeros((T * Q, body.shape[1]), np.float32); body, low, al = [np.vstack([k, pad]) for k in (body, low, alpha)]
    for t in range(1, T * Q + 1, 2): low = np.maximum(low, shift(body, 0, t))
    H = low.shape[0]; yy, xx = np.mgrid[0:H, 0:low.shape[1]].astype(np.float32); X, Y = (xx + .5) / Q - N / 2, (yy + .5) / Q - N / 2
    grain = noise(H, low.shape[1], 16 * Q, 200 * Q, 60, 2)
    sc = np.float32([.60, .325, .135]) * (1 + .20 * grain - .42 * np.clip((np.hypot(X, Y - T) - R + 16) / 18, 0, 1))[..., None]
    sc = np.where((body > .5)[..., None], np.float32([.24, .085, .035]), sc)
    return over(np.dstack([np.clip(sc, 0, 1), low]), np.dstack([np.vstack([front, np.zeros((T * Q, low.shape[1], 3), np.float32)]), al]))


def zig(xs, seed, lo, hi, step):
    """A splintered end across a board: long and short points along the grain."""
    rs = np.random.RandomState(seed); k = [xs[0] - 20]; v = [0.0]; up = 1
    while k[-1] < xs[-1] + 20: k.append(k[-1] + rs.uniform(*step)); v.append((rs.uniform(.45, 1) * hi if up else rs.uniform(0, .35) * lo)); up = 1 - up
    return np.interp(xs, k, v).astype(np.float32)


PARTS = [((0, 1), None, (236, -.5)), ((2,), None, (-34, .35)), ((2,), (-34, .35), None), ((3,), None, (52, -.3)), ((3,), (52, -.3), None),
         ((4,), None, (-18, .4)), ((4,), (-18, .4), None), ((5, 6), (-222, .45), None)]     # the boards held together, their upper and lower breaks (y, slope)


def pieces(front, alpha, idx, x, y):
    n = N * Q; row = (np.arange(n) + .5) / Q - N / 2; out = []
    fibre = noise(n, n, 4 * Q, 70 * Q, 77, 2)
    raw = np.clip(RAW * (1 + .16 * fibre - .10 * np.clip(noise(n, n, 9 * Q, 60 * Q, 78) * 2, 0, 1))[..., None], 0, 1)
    for which, up, down in PARTS:
        m = np.zeros_like(alpha); bare = m.copy(); rim = m.copy(); mid = (EDGES[which[0]] + EDGES[which[-1] + 1]) / 2
        for i in which: m = np.maximum(m, np.where(idx == i, alpha, 0))
        groove = m < .5
        if len(which) > 1:                                  # two boards still on their batten: the groove between them is dark, not open
            g = (np.abs(x - EDGES[which[1]]) < 6) & (np.hypot(x, y) < R - 9); c0 = np.where((groove & g)[..., None], np.float32([.24, .085, .035]), front); m = np.where(g, 1, m)
        else: c0 = front
        for cut, s in ((up, -1), (down, 1)):
            if not cut: continue
            seed = which[0] * 10 + (s > 0); f0 = cut[0] + cut[1] * (row - mid); e = f0 + s * zig(row, seed, 26, 84, (9, 26)) * .8; p = e - s * (12 + zig(row, seed + 50, 16, 34, (7, 17)))
            m = m * np.clip((e[None] - y) * s * Q * .7 + .5, 0, 1); bare = np.maximum(bare, np.clip((y - p[None]) * s * Q * .5 + .5, 0, 1)); rim = np.maximum(rim, np.exp(-np.abs(y - p[None]) / 3))
        c = c0 * (1 - bare[..., None]) + raw * bare[..., None] * (1 - .28 * rim[..., None])
        ed = np.clip(m - shift(m, int(3 * Q), int(4 * Q)), 0, 1)                     # a lit and a dark side to the broken edge
        c = c * (1 - .38 * np.clip(m - shift(m, -int(2.5 * Q), -int(3.5 * Q)), 0, 1)[..., None] * bare[..., None]) + .10 * (ed * bare)[..., None]
        a = side(np.dstack([np.clip(c, 0, 1), m]), 14); ys, xs = np.nonzero(a[..., 3] > .01); y0, y1, x0, x1 = max(0, ys.min() - 4), min(n, ys.max() + 5), max(0, xs.min() - 4), min(n, xs.max() + 5)
        out.append((scaled(a[y0:y1, x0:x1], PIECE / Q), (x0 + x1) / 2 / Q - N / 2, (y0 + y1) / 2 / Q - N / 2))
    return out


# ---------------------------------------------------------------- the board in its middle
M = 2 * RIM + 60                                            # its canvas


def medal(face):
    """A turned honey ring, and in it the next reward's cream bed or the red, cream and yellow eye."""
    n = M * Q; yy, xx = np.mgrid[0:n, 0:n].astype(np.float32); x, y = (xx + .5) / Q - M / 2, (yy + .5) / Q - M / 2; r = np.hypot(x, y)
    bare, line, fib = wood(n, n, 91, np.float32([.93, .62, .25]))
    m = np.clip((RIM - r) * Q + .5, 0, 1); u = np.clip((r - BED) / (RIM - BED), 0, 1)
    ring = 17 * np.sqrt(np.clip(1 - (2 * u - 1) ** 2, 0, 1)) * Q
    lathe = np.sin(r * 1.05 + 2.2 * np.sin(np.arctan2(y, x) * 2 + 1) + noise(n, n, 60 * Q, 60 * Q, 92) * 2.2); worn = noise(n, n, 40 * Q, 40 * Q, 93, 2)
    c = shade(np.float32([.925, .625, .27]) * (1 + .055 * worn - .10 * np.clip(lathe - .45, 0, 1))[..., None], blur(ring, .6 * Q), .92, .60)
    k = np.clip((BED - r) * Q + .5, 0, 1)[..., None]
    if face == 'reward':
        g = np.clip(np.hypot(x / BED, (y - 14) / BED), 0, 1)[..., None]
        f = np.float32([1, .988, .925]) * (1 - g ** 1.9) + np.float32([1.0, .872, .560]) * g ** 1.9
        f = f * (1 + .010 * fib - .016 * line)[..., None]
    else:
        rr = r + noise(n, n, 26 * Q, 26 * Q, 9, 2) * 1.4; f = np.ones((n, n, 3), np.float32) * RED
        for R_, col in ((204, CREAM), (116, YEL)):
            e = np.clip((R_ - rr) * Q / 1.6 + .5, 0, 1)[..., None]; f = f * (1 - e) + col * e; f = f * (1 - .16 * np.exp(-((rr - R_ - 1) / 2.2) ** 2))[..., None]
        f = f * (1 + .05 * noise(n, n, 7 * Q, 210 * Q, 14, 2) + .02 * fib - .075 * line)[..., None] * (1.06 - .13 * np.clip((x * .5 + y * .85 + BED) / 700, 0, 1))[..., None]
    inn = np.clip(1 - (BED - r) / 30, 0, 1) * np.clip(.62 + (-x * .44 - y * .7) / 400, .16, 1); f = f * (1 - .52 * inn[..., None] ** 1.6 * np.float32([.7, .9, 1]))
    c = c * (1 - k) + np.clip(f, 0, 1) * k
    c = c * (1 - .55 * np.exp(-((r - BED) / 1.6) ** 2) - .35 * np.exp(-((r - RIM + 1) / 2.0) ** 2))[..., None]
    flat = np.dstack([np.clip(c, 0, 1), m]); sh = np.clip(blur(shift(m, 6 * Q, 11 * Q), 8 * Q) * .55, 0, 1)
    return over(np.dstack([np.ones_like(c) * np.float32([.20, .03, .02]), sh]), flat), flat, x, y


def halves(flat, x, y):
    """The eye in two, with pale broken edges."""
    n = flat.shape[0]; t = math.radians(58); along = math.cos(t) * x + math.sin(t) * y; off = -math.sin(t) * x + math.cos(t) * y
    line = np.arange(-420, 421, 1.0); jag = zig(line, 5, 30, 30, (12, 34)) - 15 + zig(line, 6, 9, 9, (5, 11)); wob = np.interp(along, line, jag).astype(np.float32); out = []
    for s in (1, -1):
        d = (off - wob) * s; m = flat[..., 3] * np.clip(d * Q + .5, 0, 1); band = 13 + 7 * noise(n, n, 20 * Q, 20 * Q, 56 + s); k = np.clip((band - d) * Q * .5 + .5, 0, 1)[..., None]
        c = flat[..., :3] * (1 - k) + RAW * (.92 + .16 * noise(n, n, 4 * Q, 40 * Q, 57)[..., None]) * k; c = c * (1 - .35 * np.exp(-np.abs(d - band) / 2.2))[..., None]
        a = side(np.dstack([np.clip(c, 0, 1), m]), 16); ys, xs = np.nonzero(a[..., 3] > .01); y0, y1, x0, x1 = max(0, ys.min() - 4), min(n, ys.max() + 5), max(0, xs.min() - 4), min(n, xs.max() + 5)
        out.append((scaled(a[y0:y1, x0:x1], HALF / Q), (x0 + x1) / 2 / Q - M / 2, (y0 + y1) / 2 / Q - M / 2))
    return out


# ---------------------------------------------------------------- the small things
def rope(W=42, H=960):
    """A twisted hemp rope, straight, hanging down (laid on its side in the sheet, its top at the left)."""
    q = 3; yy, xx = np.mgrid[0:H * q, 0:W * q].astype(np.float32) / q; x = xx - W / 2 + .5; r = 14.5
    ph = (yy + 13 * np.arcsin(np.clip(x / r, -1, 1)) / 1.57 * 1.35) / 40; b = np.abs(ph % 1 - .5) * 2
    m = np.clip((r + 2.2 * (1 - b ** 2) - 1.2 - np.abs(x)) * q + .5, 0, 1)
    z = (1 - b ** 2.2) * 7 + 12 * np.sqrt(np.clip(1 - (x / (r + 3)) ** 2, 0, 1)); fib = np.sin((yy - x * 2.2) * 1.25) * .5 + noise(H * q, W * q, 5 * q, 14 * q, 3, 2)
    c = shade(np.float32([.930, .725, .430]) * (1 + .055 * fib)[..., None], z * q, .75, .25)
    c = c * (1 - .50 * np.clip((b - .80) / .2, 0, 1) ** 1.5)[..., None] * (1 - .30 * np.clip(np.abs(x) / r - .72, 0, 1) / .28)[..., None]
    return resize(np.dstack([np.clip(c, 0, 1), m]), W, H)


GRASS = (640, 176, 320, 112, 262, 44)                       # a strip of grass: its canvas, where the middle of the table's foot is on it, and the half axes of the foot's near edge it follows


def grass(seed, tall, tones, daisies=()):
    """A strip of tall fresh grass along the near edge of a table's foot, for a table to go down behind and come up from: blade by blade, dark at its foot, its tips in the light."""
    W, H, cx, cy, a, b = GRASS; q = 4; im = np.zeros((H * q, W * q, 4), np.float32); rs = np.random.RandomState(seed); reach = a + 40
    def edge(x): return cy + b * math.sqrt(max(0, 1 - (x / (reach + 6)) ** 2))
    def paint(pts, col):
        m = Image.new('L', (W * q, H * q)); ImageDraw.Draw(m).polygon([(px * q, py * q) for px, py in pts], fill=255); x0, y0, x1, y1 = m.getbbox() or (0, 0, 0, 0)
        if x1 > x0: k = np.asarray(m.crop((x0, y0, x1, y1)), np.float32)[..., None] / 255; im[y0:y1, x0:x1] = im[y0:y1, x0:x1] * (1 - k) + np.float32([*col, 1]) * k
    xs = np.linspace(-reach, reach, 86) + rs.uniform(-4, 4, 86); rs.shuffle(xs); dark, mid, light = [np.float32(t) for t in tones]
    for i, x in enumerate(xs):
        far = abs(x) / reach; h = tall * rs.uniform(.62, 1.05) * (1 - .62 * far ** 2.6); w = rs.uniform(9, 14) * (1 - .3 * far); lean = rs.uniform(-.34, .34) * h + .18 * x / reach * h
        x0, y0 = cx + x, edge(x) + rs.uniform(4, 13) * (1 - .5 * far); tone = rs.uniform(-.07, .07); spine = []
        for j in range(19): t = j / 18; spine.append((x0 + lean * t ** 1.7, y0 - h * t, w / 2 * (1 - t) ** .75 * (1 + .5 * t) * min(1, .35 + t * 9)))
        for j in range(18):
            (ax, ay, aw), (bx, by, bw) = spine[j], spine[j + 1]; t = (j + .5) / 18; col = (dark * (1 - t / .45) + mid * (t / .45) if t < .45 else mid * (1 - (t - .45) / .55) + light * ((t - .45) / .55)) * (1 + tone)
            paint([(ax - aw, ay + .3), (ax + aw * .15, ay + .3), (bx + bw * .15, by), (bx - bw, by)], np.clip(col * 1.09, 0, 1)); paint([(ax + aw * .05, ay + .3), (ax + aw, ay + .3), (bx + bw, by), (bx + bw * .05, by)], np.clip(col * .93, 0, 1))
    for x, up, r in daisies:
        x0, y0 = cx + x, edge(x) - up
        for j in range(9):
            t = j * 2 * math.pi / 9 + .3; px, py = x0 + math.cos(t) * r * .62, y0 + math.sin(t) * r * .56; ring = [(px + math.cos(v) * r * .40, py + math.sin(v) * r * .36) for v in np.linspace(0, 6.2, 14)]
            paint(ring, (.985, .975, .93) if math.sin(t) < .45 else (.90, .90, .86))
        paint([(x0 + math.cos(v) * r * .36, y0 + math.sin(v) * r * .33) for v in np.linspace(0, 6.2, 16)], (.995, .76, .18))
    m = im[..., 3:]; own = np.dstack([im[..., :3] / np.maximum(m, 1e-4), m]); low = np.zeros((H * q, W * q), np.float32); xx = (np.arange(W * q) + .5) / q - cx
    for i, x in enumerate(xx): y = int((edge(x) + 9) * q); low[y - 7 * q:y + 4 * q, i] = max(0, 1 - (abs(x) / reach) ** 3)
    return resize(over(np.dstack([np.full((H * q, W * q, 3), (.33, .26, .07), np.float32), blur(low, 3.5 * q) * .42]), own), W, H)


def puff(seed, n=150):
    """A puff of dry dust: soft round billows lit from the upper left, thin at their foot."""
    q = n / 260; rs = np.random.RandomState(seed); yy, xx = np.mgrid[0:260, 0:260].astype(np.float32); H = np.zeros((260, 260), np.float32); D = H.copy()
    for i in range(19):
        u = rs.uniform(-1, 1); r = rs.uniform(22, 44) * (1 - .35 * abs(u)); cx, cy = 130 + u * 68, 154 - rs.uniform(0, 1) * 66 * (1 - u * u) + rs.uniform(-6, 10)
        z = r * r - (xx - cx) ** 2 - (yy - cy) ** 2; H = np.maximum(H, np.sqrt(np.clip(z, 0, None)) + 4 * rs.uniform(0, 1) * (z > 0)); D += np.exp(-((xx - cx) ** 2 + (yy - cy) ** 2) / (r * .72) ** 2)
    gy, gx = np.gradient(blur(H, 6)); nn = np.dstack([-gx * .8, -gy * .8, np.ones_like(H)]); nn /= np.linalg.norm(nn, axis=2, keepdims=True); l = np.clip((nn * LIGHT).sum(2), 0, 1)
    c = np.dstack([np.interp(l, [0, .45, .75, 1], v) for v in ((.80, .90, .985, 1.0), (.63, .76, .905, .975), (.42, .56, .74, .88))]).astype(np.float32)
    a = np.clip((blur(D, 5) - .10) * .85, 0, 1); a = a * a * (3 - 2 * a) * np.clip((124 - np.hypot(xx - 130, yy - 130)) / 26, 0, 1) * np.clip((208 - yy) / 40, 0, 1)
    return scaled(np.dstack([c, a * .92])[38:218], q)


def leaf(i, n=46):
    """What a table tears off the grass: two bent blades and a daisy's head."""
    q = 8; im = np.zeros((n * q, n * q, 4), np.float32)
    def paint(pts, col):
        m = Image.new('L', (n * q, n * q)); ImageDraw.Draw(m).polygon([(px * q, py * q) for px, py in pts], fill=255); k = np.asarray(m, np.float32)[..., None] / 255; im[:] = im * (1 - k) + np.float32([*col, 1]) * k
    if i < 2:
        sp = [(4 + 38 * t, 23 + (9 if i else -11) * math.sin(math.pi * t) * (1 if i else .9), 5.2 * math.sin(math.pi * min(1, .12 + t * .88)) ** .8) for t in np.linspace(0, 1, 15)]
        for (ax, ay, aw), (bx, by, bw), t in zip(sp, sp[1:], np.linspace(0, 1, 14)): c = np.float32([.42, .60, .14]) * (1 - t) + np.float32([.74, .89, .33]) * t; paint([(ax, ay - aw), (bx, by - bw), (bx, by), (ax, ay)], np.clip(c * 1.08, 0, 1)); paint([(ax, ay), (bx, by), (bx, by + bw), (ax, ay + aw)], c * .92)
    else:
        for j in range(9): t = j * 2 * math.pi / 9 + .2; px, py = n / 2 + math.cos(t) * 11.5, n / 2 + math.sin(t) * 10.5; paint([(px + math.cos(v) * 7.4, py + math.sin(v) * 6.6) for v in np.linspace(0, 6.2, 16)], (.985, .975, .93) if math.sin(t) < .45 else (.90, .90, .86))
        paint([(n / 2 + math.cos(v) * 6.8, n / 2 + math.sin(v) * 6.2) for v in np.linspace(0, 6.2, 18)], (.995, .76, .18))
    m = im[..., 3:]; return resize(np.dstack([im[..., :3] / np.maximum(m, 1e-4), m]), n, n)


def chip(i):
    """A splinter of the boards, some with their paint."""
    L, B = ((122, 30), (96, 24), (78, 34), (138, 24), (66, 28))[i]; rs = np.random.RandomState(21 + i); pad = 5; w, h = L + 2 * pad, B + 2 * pad
    im = Image.new('L', (w * 4, h * 4)); top = [(0, rs.uniform(.3, .7) * B)] + [(L * (j / 4 + rs.uniform(-.06, .06)), rs.uniform(0, .22) * B) for j in (1, 2, 3)]
    pts = top + [(L, rs.uniform(.2, .8) * B), (L * rs.uniform(.78, .9), rs.uniform(.45, .7) * B)] + [(L * (j / 4 + rs.uniform(-.08, .08)), B - rs.uniform(0, .25) * B) for j in (3, 2, 1)]
    ImageDraw.Draw(im).polygon([((px + pad) * 4, (py + pad) * 4) for px, py in pts], fill=255); m = np.asarray(im.resize((w, h), Image.BOX), np.float32) / 255
    c, _, _ = wood(h * Q, w * Q, 200 + i, RAW * np.float32([.97, .92, .82]), 'x', .9); c = cv2.resize(c, (w, h), interpolation=cv2.INTER_AREA)
    if i in (0, 2, 3):
        yy, xx = np.mgrid[0:h, 0:w].astype(np.float32); e = np.clip((h * .62 + noise(h, w, 16, 16, i) * 6 - yy) / 1.2 + .5, 0, 1)[..., None]; c = c * (1 - e) + (CREAM if i == 2 else RED) * (.96 + .1 * noise(h, w, 60, 5, i)[..., None]) * e
    z = np.clip(cv2.distanceTransform(np.uint8(m > .5), cv2.DIST_L2, 5) / 5, 0, 1); return np.dstack([np.clip(shade(c, blur(z, 1) * 6, 1.0, .4), 0, 1), m])


def flash(m=320):
    """The blow: a star of light, its rays uneven and soft, white at its heart."""
    s = 640; yy, xx = np.mgrid[0:s, 0:s].astype(np.float32) - (s - 1) / 2; r = np.hypot(xx, yy); th = np.arctan2(yy, xx); rs = np.random.RandomState(4); ray = np.zeros((s, s), np.float32)
    for i in range(15):
        a = (i + rs.uniform(-.28, .28)) * 2 * math.pi / 15; L = rs.uniform(175, 312) * (1 if i % 2 else .8); w = rs.uniform(.085, .15); d = np.abs((th - a + math.pi) % (2 * math.pi) - math.pi)
        ray = np.maximum(ray, np.clip(1 - d * (r + 30) / (w * 230 * np.clip(1 - r / L, 0, 1) ** .8 + 1e-3), 0, 1) * np.clip((1 - r / L) * 2.5, 0, 1))
    al = blur(np.clip(np.maximum(ray * 1.5, np.clip(1 - r / 175, 0, 1) ** .7 * 1.5), 0, 1), 1.6)
    k = np.clip(1.15 - r / 215, 0, 1)[..., None]; c = np.float32([1, .70, .20]) * (1 - k) + np.float32([1, .93, .55]) * k; k2 = np.clip(1.5 - r / 90, 0, 1)[..., None]
    return resize(np.dstack([c * (1 - k2) + np.float32([1, 1, .97]) * k2, al]), m, m)


def crack(m=330):
    """The boards giving way at the blow: one long split across the eye, along which it breaks in two (halves), and two short ones off it; dark, with a pale lower lip."""
    s = 660; q = 2; im = Image.new('L', (s * q, s * q)); d = ImageDraw.Draw(im); rs = np.random.RandomState(12)
    def branch(x, y, a, L, w, deep):
        n = 6; p = [(x, y)]
        for i in range(n): a2 = a + rs.uniform(-.55, .55); x += math.cos(a2) * L / n; y += math.sin(a2) * L / n; p.append((x, y))
        for i in range(n): w0, w1 = w * (1 - i / n), w * (1 - (i + 1) / n); a2 = math.atan2(p[i + 1][1] - p[i][1], p[i + 1][0] - p[i][0]) + math.pi / 2; c_, s_ = math.cos(a2), math.sin(a2); d.polygon([((p[i][0] + c_ * w0) * q, (p[i][1] + s_ * w0) * q), ((p[i + 1][0] + c_ * w1) * q, (p[i + 1][1] + s_ * w1) * q), ((p[i + 1][0] - c_ * w1) * q, (p[i + 1][1] - s_ * w1) * q), ((p[i][0] - c_ * w0) * q, (p[i][1] - s_ * w0) * q)], fill=255)
        if deep:
            for i in (2, 3): branch(p[i][0], p[i][1], a + rs.choice([-1, 1]) * rs.uniform(.5, .9), L * .45, w * .55, 0)
    for a, L, w, deep in ((-1.86, 318, 9.5, 1), (1.12, 318, 9.5, 1), (-.28, 176, 6.5, 0), (2.72, 132, 5.5, 0)): branch(s / 2 - math.cos(a) * 4, s / 2 - math.sin(a) * 4, a, L, w, deep)
    dark = np.asarray(im.resize((s, s), Image.BOX), np.float32) / 255; lip = np.clip(shift(dark, 3, 4) - dark, 0, 1)
    a = np.maximum(dark, lip); c = np.float32([.20, .06, .03]) * dark[..., None] + np.float32([1, .90, .66]) * (a - dark)[..., None]
    return resize(np.dstack([c / np.maximum(a, 1e-4)[..., None], a]), m, m)


def soft(n, col, f):
    yy, xx = np.mgrid[0:n, 0:n].astype(np.float32) - (n - 1) / 2; return np.dstack([np.ones((n, n, 3), np.float32) * np.float32(col), f(np.hypot(xx, yy) / (n / 2 - 1))])


def streak(w=210, h=46):
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32); u = (xx + .5) / w; v = np.clip(1 - np.abs(yy + .5 - h / 2) / np.maximum((h * .46) * u ** .75, .5), 0, 1)
    return np.dstack([np.ones((h, w, 3), np.float32) * np.float32((1, .95, .78)), np.clip(v * 1.6, 0, 1) * u ** 1.6 * .85])


# ---------------------------------------------------------------- the sheets
CELLS, SIZES = {}, {}


def pack(name, cells, width, pad=3):
    """Cells on shelves, the tallest first; their places (x, y, w, h), their scale to the page and, for a piece, where its middle was."""
    x = y = pad; row = 0; at = []
    for key, a, scale, mid in sorted(cells, key=lambda k: -k[1].shape[0]):
        h, w = a.shape[:2]
        if x + w + pad > width: x, y, row = pad, y + row + pad, 0
        at.append((key, a, x, y, scale, mid)); x += w + pad; row = max(row, h)
    H = y + row + pad; out = np.zeros((H, width, 4), np.float32)
    for key, a, x, y, scale, mid in at:
        out[y:y + a.shape[0], x:x + a.shape[1]] = a; CELLS[key] = dict(sheet=name, box=[x, y, a.shape[1], a.shape[0]], scale=round(scale, 5), **({'mid': [round(mid[0], 2), round(mid[1], 2)]} if mid else {}))
    return out


def nearest(px, cen):
    """The nearest colour of a palette to each pixel."""
    u, inv = np.unique(px, axis=0, return_inverse=True); best = np.empty(len(u), np.int64); w = np.float32([.9, 1.2, .8, 1.3])[:cen.shape[1]]; c = cen * w; cc = (c * c).sum(1)
    for i in range(0, len(u), 65536): v = u[i:i + 65536] * w; best[i:i + 65536] = np.argmin(cc - 2 * v @ c.T, axis=1)
    return best[inv.reshape(-1)]


def save(name, a, colours=True, clear=26):
    """A PNG: 256 colours of its own (its half-clear edges have a few to themselves), or all of them for soft things."""
    b = np.uint8(np.round(np.clip(a, 0, 1) * 255)); b[b[..., 3] == 0] = 0; path = OUT + name + '.png'
    if not colours: Image.fromarray(b, 'RGBA').save(path, optimize=True); return report(path, b)
    full, part = b[..., 3] == 255, (b[..., 3] > 0) & (b[..., 3] < 255); idx = np.zeros(b.shape[:2], np.uint8); pal = [np.zeros((1, 4), np.float32)]; start = 1
    for mask, k in ((full, 255 - clear), (part, clear)):
        px = b[mask].astype(np.float32); s = px[::max(1, len(px) // 70000)]; w = np.float32([.9, 1.2, .8, 1.3]); cv2.setRNGSeed(3)
        _, _, cen = cv2.kmeans(s * w, k, None, (cv2.TERM_CRITERIA_EPS + cv2.TERM_CRITERIA_MAX_ITER, 24, .3), 1, cv2.KMEANS_PP_CENTERS); cen = np.round(cen / w)
        if mask is full: cen[:, 3] = 255
        idx[mask] = start + nearest(px, cen); pal.append(cen); start += k
    pal = np.uint8(np.clip(np.vstack(pal), 0, 255)); im = Image.fromarray(idx, 'P'); im.putpalette(pal[:, :3].tobytes()); im.save(path, transparency=bytes(pal[:, 3].tolist()), optimize=True); report(path, b)


def report(path, b): SIZES[os.path.basename(path)[:-4]] = (b.shape[1], b.shape[0]); print('%-22s %4d x %4d  %7d bytes' % (os.path.basename(path), b.shape[1], b.shape[0], os.path.getsize(path)))


def fl(v): return ('%.4f' % v).rstrip('0').rstrip('.') or '0'


def code():
    """The kit's file: every cell's sheet, box and scale, and where a piece's middle was."""
    names = ['target', 'reward', 'eye', 'pieces', 'bits', 'light']
    lines = ['// Written by tools/slingshot-skins/passage_sheets.py with Decor/slingshot-passage-*.png; do not edit by hand.',
             'namespace Bloomlings.Client.UI.Design', '{',
             '    /// <summary>',
             "    /// The pictures of Twig's Slingshot+'s passage between tables (<c>Decor/slingshot-passage-*.png</c>, <see cref=\"Pictures\"/>) in their own",
             "    /// pixels: each cell's picture, its box, how many pixels of a 1080 px page one of its own is, and where its middle stands from the target's.",
             '    /// </summary>',
             '    public static class SlingshotPassageSheet', '    {',
             '        /// <summary>The pictures, in the order the cells count them, and their sizes.</summary>',
             '        public static readonly string[] Pictures = { %s };' % ', '.join('"slingshot-passage-%s"' % n for n in names), '',
             '        public static readonly (int Width, int Height)[] Sizes = { %s };' % ', '.join('(%d, %d)' % SIZES['slingshot-passage-' + n] for n in names), '',
             "        /// <summary>The target's radius and its middle board's bed's (px of a 1080 px page).</summary>",
             '        public const float Radius = %sf, Bed = %sf;' % (fl(R), fl(BED)), '',
             "        /// <summary>The grass a table goes down and comes up behind: where the middle of the table's foot is from its cells' corner, and the half axes of the foot's near edge it follows.</summary>",
             '        public const float GrassX = %sf, GrassY = %sf, GrassA = %sf, GrassB = %sf;' % tuple(fl(v) for v in GRASS[2:]), '']
    for n, c in sorted(CELLS.items()):
        x, y, w, h = c['box']; mid = c.get('mid', [0, 0])
        lines.append('        public static readonly SlingshotPassageCell %s = new SlingshotPassageCell(%d, new Box(%df, %df, %df, %df), %sf, %sf, %sf);' % (n.capitalize(), names.index(c['sheet'][18:]), x, y, x + w, y + h, fl(c['scale']), fl(mid[0]), fl(mid[1])))
    def row(name, count, many): return '        public static readonly SlingshotPassageCell[] %s = { %s };' % (many, ', '.join(name + str(i) for i in range(count)))
    lines += ['', row('Piece', 8, 'Pieces'), '', row('Half', 2, 'Halves'), '', row('Puff', 2, 'Puffs'), '', row('Leaf', 3, 'Leaves'), '', row('Grass', 2, 'Grass'), '', row('Chip', 5, 'Chips'), '    }', '}', '']
    return '\n'.join(lines)


def main():
    front, under, alpha, idx, x, y = disc(); target = scaled(whole(under, alpha, x, y), 1 / Q); save('slingshot-passage-target', target); CELLS['target'] = dict(sheet='slingshot-passage-target', box=[0, 0, target.shape[1], target.shape[0]], scale=1, mid=[0, round((target.shape[0] - N) / 2, 2)])
    rew, _, _, _ = medal('reward'); a = scaled(rew, 1 / Q); save('slingshot-passage-reward', a); CELLS['reward'] = dict(sheet='slingshot-passage-reward', box=[0, 0, a.shape[1], a.shape[0]], scale=1)
    eye, flat, mx, my = medal('eye'); a = scaled(eye, 1 / Q); save('slingshot-passage-eye', a); CELLS['eye'] = dict(sheet='slingshot-passage-eye', box=[0, 0, a.shape[1], a.shape[0]], scale=round(M / a.shape[1], 5))
    p = [('piece%d' % i, a, 1 / PIECE, (mx_, my_)) for i, (a, mx_, my_) in enumerate(pieces(front, alpha, idx, x, y))] + [('half%d' % i, a, 1 / HALF, (mx_, my_)) for i, (a, mx_, my_) in enumerate(halves(flat, mx, my))]
    save('slingshot-passage-pieces', pack('slingshot-passage-pieces', p, 900))
    s = [('rope', np.rot90(rope(), 1).copy(), 1, None), ('grass0', grass(31, 92, ((.34, .49, .12), (.52, .70, .18), (.70, .86, .30))), 1, None),
         ('grass1', grass(47, 70, ((.40, .56, .13), (.60, .78, .21), (.80, .93, .40)), ((-176, 47, 13), (58, 60, 14), (214, 36, 11))), 1, None)] + [('leaf%d' % i, leaf(i), 1, None) for i in range(3)] + [('chip%d' % i, chip(i), 1, None) for i in range(5)]
    save('slingshot-passage-bits', pack('slingshot-passage-bits', s, 966), clear=90)
    f = [('puff%d' % i, puff(60 + i), round(260 / 150, 5), None) for i in range(2)] + [('flash', flash(), 2, None), ('crack', crack(), 2, None), ('streak', streak(), 2, None), ('glow', soft(128, (1, .95, .72), lambda r: np.clip(1 - r, 0, 1) ** 2 * (1 + 2 * np.clip(r, 0, 1))), 2, None),
         ('shade', soft(128, (.07, .10, .10), lambda r: np.clip((1 - r) / .20, 0, 1) ** 2 * (3 - 2 * np.clip((1 - r) / .20, 0, 1))), 8, None), ('ground', soft(96, (.19, .14, .05), lambda r: np.clip(1 - r, 0, 1) ** 1.2), 4, None)]
    save('slingshot-passage-light', pack('slingshot-passage-light', f, 700), colours=False)
    with open(KIT, 'w', encoding='utf-8', newline='\n') as f: f.write(code())
    for n in SIZES: print('  output', n + '.png', hashlib.sha256(open(OUT + n + '.png', 'rb').read()).hexdigest())


if __name__ == '__main__': main()
