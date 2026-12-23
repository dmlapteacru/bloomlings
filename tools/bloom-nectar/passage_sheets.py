#!/usr/bin/env python3
"""Bloom's Nectar's passage from one recipe to the next, the nectar flood (the owner's word of 2026-12-23, "a custom passage for each
mini-game", his choice for the nectar "1"): everything it draws that the game does not have yet, painted here with numpy and OpenCV and
packed into client/Assets/Bloomlings/Art/Decor/Resources/Decor/:
  nectar-passage-body.jpg   the nectar under its surface, opaque, half size: its first row is the surface
  nectar-passage-sign.png   the sign that floats in it: a round of cream in a ring of honey, and the berry ribbon in three pieces
  nectar-passage.png        the sheet: the stream, the sheet over the jar's lip, its pool and its drop, the crown, the rings and the swell where it lands,
                            the surface's top, edge, foam and net of light, a ray, bubbles, drops, the whirl, and the twelve ingredients
                            as they look far down in the nectar
and writes the cells' boxes, anchors and scales into the kit's BloomNectarPassageSheet.cs. The far ingredients are the owner's own
pictures (Decor/nectar-ingredient-*.png), everything else is drawn here in the hues of his jar's nectar. The same bytes every run.

    python3 tools/bloom-nectar/passage_sheets.py [cell ...]     (with names: only previews of those cells, into the current folder)
"""
import hashlib, math, os, sys
import numpy as np, cv2
from PIL import Image
REPO = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..')) + '/'
DEC = REPO + 'client/Assets/Bloomlings/Art/Decor/Resources/Decor/'
KIT = REPO + 'client/Assets/Bloomlings/UI/Design/BloomNectarPassageSheet.cs'
cv2.setNumThreads(2)
def C(h): return np.float32([int(h[i:i + 2], 16) for i in (0, 2, 4)]) / 255          # colours in RGB here


# ================================================================ helpers
def blur(a, s): return cv2.GaussianBlur(a.astype(np.float32), (0, 0), s) if s > .2 else a.astype(np.float32)
def smooth(x, a, b): u = np.clip((x - a) / (b - a), 0, 1); return u * u * (3 - 2 * u)
def mix(a, b, u): return a * (1 - u) + b * u
def put(c, col, a): return c * (1 - a[..., None]) + col * a[..., None]
def grid(w, h): yy, xx = np.mgrid[0:h, 0:w].astype(np.float32); return xx + .5, yy + .5
def shift(a, dx, dy): return cv2.warpAffine(a, np.float32([[1, 0, dx], [0, 1, dy]]), (a.shape[1], a.shape[0]))


def ramp(v, *stops):
    """A colour ramp over v: (at, colour) ..., eased between the stops."""
    out = np.zeros(v.shape + (3,), np.float32) + stops[0][1]
    for (a, c), (b, d) in zip(stops, stops[1:]): u = np.clip((v - a) / (b - a), 0, 1); u = u * u * (3 - 2 * u); m = v >= a; out[m] = (c + (d - c) * u[..., None])[m]
    return out


def noise(w, h, cell, seed, octaves=1, gain=.5, wrapx=False, wrapy=False, cy=None):
    """Smooth value noise, -1..1."""
    out = np.zeros((h, w), np.float32); amp, tot = 1.0, 0.0
    for o in range(octaves):
        c, d = max(2, cell / 2 ** o), max(2, (cy or cell) / 2 ** o); nx = max(2, int(round(w / c))) if wrapx else int(w / c) + 1; ny = max(2, int(round(h / d))) if wrapy else int(h / d) + 1
        r = np.random.RandomState(seed + o * 17).rand(ny + 4, nx + 4).astype(np.float32) * 2 - 1
        if wrapx: r[:, nx:] = r[:, :4]
        if wrapy: r[ny:] = r[:4]
        mx, my = np.meshgrid(np.arange(w, dtype=np.float32) * (nx / w if wrapx else 1 / c) + 1, np.arange(h, dtype=np.float32) * (ny / h if wrapy else 1 / d) + 1)
        out += cv2.remap(r, mx.astype(np.float32), my.astype(np.float32), cv2.INTER_CUBIC, borderMode=cv2.BORDER_REPLICATE) * amp; tot += amp; amp *= gain
    return out / tot


def over(bot, top):
    a = top[..., 3:] + bot[..., 3:] * (1 - top[..., 3:]); return np.dstack([(top[..., :3] * top[..., 3:] + bot[..., :3] * bot[..., 3:] * (1 - top[..., 3:])) / np.maximum(a, 1e-5), a])


def layer(c, a): return np.dstack([np.broadcast_to(c, a.shape + (3,)), np.clip(a, 0, 1)]).astype(np.float32)


def half(a, k=2):
    pm = np.dstack([a[..., :3] * a[..., 3:], a[..., 3:]]); pm = cv2.resize(pm, (a.shape[1] // k, a.shape[0] // k), interpolation=cv2.INTER_AREA); return np.dstack([np.clip(pm[..., :3] / np.maximum(pm[..., 3:], 1e-5), 0, 1), pm[..., 3:]])


def read(path): a = cv2.imread(path, -1); a = cv2.cvtColor(a, cv2.COLOR_BGRA2RGBA if a.shape[2] == 4 else cv2.COLOR_BGR2RGBA); return a.astype(np.float32) / 255


# ================================================================ the nectar's colours: raspberry in its corners, rose in the light, honey in its depth
PALE, ROSE, PINK, RASP, WINE = C('ffd3e4'), C('ff9cc6'), C('fb5fa4'), C('e23586'), C('9c1259')
CORAL, PEACH, HONEY, GOLD, CREAM = C('ff7f8c'), C('ffa984'), C('ffc070'), C('ffd98a'), C('fff3d2')


# ================================================================ the body under the surface
BODY_W, BODY_H, BODY_K = 600, 880, 2          # half size: 1200 x 1760 page units; its top row is the surface
def body():
    W, H = BODY_W, BODY_H; x, y = grid(W, H); u, v = (x - W / 2) / (W / 2), y / H
    nx, ny = noise(W, H, 210, 4, 2) * 46, noise(W, H, 190, 5, 2) * 46; X, Y = x + nx, y + ny
    c = ramp((Y - 0) / H, (-.02, C('ff9ec4')), (.035, C('ff6ca8')), (.16, C('fb4a94')), (.44, C('ee3486')), (.72, C('f4557f')), (1.02, C('ff8a7c')))
    # sunlight falling in from the upper left
    g = np.clip(1 - np.hypot((X - W * .38) / (W * .62), (Y + 20) / (H * .52)), 0, 1) ** 1.25; c = put(c, C('ff9d97'), g * .62); c = put(c, C('ffcf9a'), smooth(g, .45, 1.1) * .42)
    # honey glowing out of the depth
    g = np.clip(1 - np.hypot((X - W * .60) / (W * .62), (Y - H * .83) / (H * .36)), 0, 1); c = put(c, C('ff9a78'), smooth(g, 0, .9) * .75); c = put(c, C('ffbe72'), smooth(g, .28, 1) * .80); c = put(c, C('ffe3a0'), smooth(g, .62, 1.1) * .78)
    g = np.clip(1 - np.hypot((X - W * .12) / (W * .34), (Y - H * .60) / (H * .20)), 0, 1); c = put(c, C('ffa27f'), smooth(g, 0, 1) * .42)
    # syrup: long soft folds of light and of honey turning in it
    q = X * .0115 + 1.5 * np.sin(Y * .0082 + 1.2) + .9 * np.sin(Y * .019 + X * .006); f = np.abs(np.sin(q * 1.25)); f = np.exp(-(f / .22) ** 2); f2 = np.exp(-(np.abs(np.sin(q * 1.25 + .42 + .2 * np.sin(Y * .012))) / .11) ** 2)
    deep = smooth(v, .10, .34) * (1 - .55 * smooth(v, .72, 1)); c = put(c, C('ffc4b0'), blur(f, 5) * .20 * deep); c = put(c, C('ffe0b0'), blur(f2, 2.5) * .26 * deep * (.5 + .5 * noise(W, H, 130, 8))); c = put(c, C('c92574'), blur(np.exp(-(np.abs(np.sin(q * 1.25 - .55)) / .20) ** 2), 6) * .26 * deep)
    # the corners darker and softer
    e = np.clip(np.hypot(u * .98, (v - .42) * 1.15 / .60 * .72), 0, 2); c = put(c, RASP * .9, smooth(e, .66, 1.10) * .55); c = put(c, WINE, smooth(e, .86, 1.34) * .78); c = put(c, WINE, smooth(np.abs(u) + .06 * noise(W, H, 120, 9), .78, 1.10) * smooth(v, .06, .30) * .42)
    # blurred lights far down in it: bubbles out of focus
    rs = np.random.RandomState(11)
    for i in range(46):
        bx, by, r = rs.uniform(20, W - 20), rs.uniform(.16, .98) * H, 5 + 20 * rs.rand() ** 2.2; d = np.hypot(x - bx, y - by); disc = np.clip((r - d) / (1.2 + r * .16) + .5, 0, 1) * (.62 + .38 * smooth(d / r, .5, 1)); c = put(c, mix(C('ffd9c0'), C('fff0c4'), rs.rand()), disc * rs.uniform(.05, .17))
    for i in range(60): bx, by, r = rs.uniform(10, W - 10), rs.uniform(.10, .99) * H, rs.uniform(1.0, 2.2); c = put(c, C('fff2c8'), np.exp(-((x - bx) ** 2 + (y - by) ** 2) / (2 * r * r)) * rs.uniform(.25, .75))      # gold dust, as in the jar
    # what lies right under the surface: a line of shade, then its light
    c = put(c, C('d92a7e'), np.exp(-((y - 15) / 8) ** 2) * .28); c = put(c, C('ffe6ee'), np.exp(-((y - 2) / 3.2) ** 2) * .5)
    c = c * (1 + noise(W, H, 3, 77) * .006)[..., None]           # a breath of grain against bands
    return np.clip(c, 0, 1)


# ================================================================ the cells
CELLS = {}                                        # name -> function giving (picture RGBA, anchor x, anchor y (px, None: the middle), units a px)


def cell(k=1.0, ax=None, ay=None):
    def deco(f): CELLS[f.__name__.rstrip('_').replace('_', '-')] = (f, k, ax, ay); return f
    return deco


# ================================================================ things of nectar: a height over the shape, lit from the upper left, honey light from below
def discs(W, H, L, join=9):
    """A smooth mask of discs melted together (x, y, r)."""
    x, y = grid(W, H); f = np.full((H, W), 1e9, np.float32)
    for a, b, r in L: d = np.hypot(x - a, y - b) - r; k = np.clip(.5 + .5 * (f - d) / join, 0, 1); f = f * (1 - k) + d * k - join * k * (1 - k)
    return np.clip(.5 - f, 0, 1)


def rect(W, H, x0, y0, x1, y1): x, y = grid(W, H); return np.clip(np.minimum(np.minimum(x - x0, x1 - x), np.minimum(y - y0, y1 - y)) + .5, 0, 1)


def normals(h): gy, gx = np.gradient(h); n = 1 / np.sqrt(gx * gx + gy * gy + 1); return -gx * n, -gy * n, n


def goo(m, thick, soft=1.4, gloss=1.0, bump=None, core=.55, alpha=(.90, 1.0)):
    """Clear thick nectar in the shape of the mask m: raspberry in its shade, rose in the light, honey in its thick middle, a hard white light."""
    d = cv2.distanceTransform((m > .5).astype(np.uint8), cv2.DIST_L2, 5); u = np.clip(d / thick, 0, 1); h = blur(np.sqrt(np.clip(1 - (1 - u) ** 2, 0, 1)) * thick, soft + thick * .10)
    if bump is not None: h = h + bump
    nx, ny, nz = normals(h); lam = nx * -.48 + ny * -.62 + nz * .62
    c = ramp(lam, (-.35, WINE), (.12, C('cf2473')), (.52, C('f4508f')), (.84, C('ff83b0')), (1.0, C('ffb0cd')))
    k = smooth(u, .40, 1.0) * core; n = noise(m.shape[1], m.shape[0], 34, 41, 2, cy=52); c = put(c, C('ff8c8c') * np.clip(.72 + .34 * lam, 0, 1.06)[..., None], k * .75); c = put(c, C('ffc583'), k * smooth(n, -.25, .55) * .72); c = put(c, C('ffe7b4'), k * smooth(n, .20, .62) * .55); under = np.clip(nx * .3 + ny * .85, 0, 1) ** 2 * np.clip(1.15 - d / (thick * 1.1), 0, 1); c = put(c, C('ffb27c'), under * .85)
    s = smooth(np.clip(nx * -.30 + ny * -.40 + nz * .866, 0, 1), .968, .992) * smooth(np.hypot(nx, ny), .16, .30) * gloss; c = put(c, C('fffafc'), np.clip(blur(s, soft * .6), 0, 1) * .96)
    rim = np.exp(-((d - 1.6) / 1.5) ** 2) * (m > .5); c = put(c, C('ffd0e2'), rim * .55 * np.clip(.6 - lam * .4, 0, 1))
    return np.dstack([np.clip(c, 0, 1), np.clip(m, 0, 1) * mix(alpha[1], alpha[0], smooth(u, .3, 1))])


def syrup(u, R, glow=1.0):
    """The clear nectar across a round stream: u from -1 to 1 over it, R its half width in px. (colour, alpha)"""
    a = np.abs(u); c = ramp(a, (0, C('ff7373')), (.40, C('ff5684')), (.74, C('f83e85')), (.92, C('ff6aa2')), (1.0, C('ffbcd2'))); c = put(c, C('ffa24e'), np.exp(-((u - .04) / .36) ** 2) * .74 * glow); c = put(c, C('ffd879'), np.exp(-((u - .04) / .19) ** 2) * .74 * glow)
    c = put(c, C('ff8fb0'), np.exp(-((u - .66) / .13) ** 2) * .50); rim = np.exp(-((np.maximum(1 - a, 0) * R - 1.7) / 1.25) ** 2); c = put(c, C('fff1f5'), rim * np.where(u < 0, .95, .75)); return c, np.maximum(mix(np.float32(.95), np.float32(.70), smooth(a, .42, .94)), rim * .96)


STREAM_W, STREAM_H, STREAM_CLEAR = 100, 480, 2             # and two clear px at each side, so that the triangles' edges are soft
def tones(w, y, *q): return sum(a * np.sin(w * n * y + p) for n, a, p in q)
@cell(1.6, ay=0)
def stream():
    """The falling nectar, repeating down its length: one round clear stream, golden in its middle, a long white light down its left third, a few bubbles in it."""
    W, H = STREAM_W, STREAM_H; x, y = grid(W, H); w = 2 * math.pi / H; u = (x - W / 2) / (W / 2); wob = tones(w, y, (1, .035, .6), (2, .018, 2.1)); c, a = syrup(u + wob * (1 - u * u), W / 2, 1.0)
    c = c * (1 + .035 * tones(w, y, (1, 1, 2.0), (3, .5, .4)) * (1 - np.abs(u)))[..., None]                  # it is not quite even, as a liquid is not
    thick = .5 + .5 * tones(w, y, (1, .55, 5.0), (2, .45, 1.2)); gap = np.minimum(smooth(np.abs((y - 118 + H / 2) % H - H / 2), 13, 40), smooth(np.abs((y - 352 + H / 2) % H - H / 2), 8, 30)); q = u + .43 + .020 * tones(w, y, (1, 1, 1.0), (2, .6, 0)); half_ = (.045 + .050 * thick) * np.sqrt(np.clip(gap, 0, 1)); light = np.clip((half_ - np.abs(q)) * W / 2 * .85 + .35, 0, 1) * smooth(gap, .02, .2)
    c = put(c, C('ffd9df'), np.exp(-(q / .15) ** 2) * .34 * smooth(gap, 0, .6)); c = put(c, C('ffffff'), blur(np.vstack([light] * 3), .9)[H:2 * H] * .97); a = np.maximum(a, light * .98)
    for bx, by, r in ((.10, 60, 4.4), (-.12, 92, 2.6), (.30, 196, 3.4), (.05, 268, 5.0), (.22, 290, 2.4), (-.10, 420, 3.6), (.36, 446, 2.2)):
        d = np.hypot(x - W / 2 - bx * W / 2, (y - by) * .80) / r; c = put(c, C('fff4ea'), np.clip(np.exp(-((d - .84) / .24) ** 2) * .60 + .14 * (d < .9) + .9 * (np.hypot(x - W / 2 - bx * W / 2 + r * .34, y - by + r * .45) < r * .30), 0, .95))
    return np.pad(np.dstack([np.clip(c, 0, 1), np.clip(np.minimum(x, W - x) + .25, 0, 1) * a]), ((0, 0), (STREAM_CLEAR, STREAM_CLEAR), (0, 0)))


LIP_K = .625                                      # 1.6 px a unit beside a jar 200 units high
@cell(LIP_K, ay=66)
def brim():
    """The nectar standing over the jar's mouth, swelling, a little foam round its far edge; its anchor the mouth's middle."""
    W, H = 240, 104; x, y = grid(W, H); X = x - 120; r = np.sqrt(np.clip(1 - (X / 92) ** 2, 0, 1)); up = 25 * np.clip(1 - (np.abs(X) / 92) ** 2.4, 0, 1) ** .6; top, low = 66 - 17 * r - up, 66 + 24 * r; m = np.clip(np.minimum(y - top, low - y) + .5, 0, 1) * (np.abs(X) < 92); v = np.clip((y - top) / np.maximum(low - top, 1), 0, 1)
    c = ramp(v, (0, C('ffd2de')), (.18, C('ff9fbd')), (.55, C('ff7c9e')), (1, C('fb6592'))); c = put(c, C('ffbd78'), np.exp(-(((X - 6) / 44) ** 2 + ((v - .66) / .26) ** 2)) * .85); c = put(c, C('fffafc'), np.clip(1.25 - np.hypot((X + 40) / 22, (v - .26) / .10), 0, 1)); c = put(c, C('fff2f5'), np.exp(-((v - .04) / .05) ** 2) * .85); o = np.dstack([c, m]); rs = np.random.RandomState(14); L = []
    for i in range(24): a = rs.uniform(-3.10, -.04); L.append((3 + 6.5 * rs.rand() ** 1.6, 120 + math.cos(a) * 89, 64 + math.sin(a) * 17 - 23 * (1 - abs(math.cos(a)) ** 2.4) ** .7 * rs.uniform(.80, 1.02)))
    for sd in (-1, 1):
        for i in range(7): L.append((4 + 5 * rs.rand(), 120 + sd * (90 - 7 * rs.rand()), 66 + rs.uniform(-7, 12)))
    for r_, bx, by in L: o = over(o, stamp(W, H, bub(r_, .84), bx, by))
    return o


@cell(LIP_K, ay=66)
def drape():
    """The nectar rolling over the lip as one sheet about the neck's width and drawing together under it; the same anchor. Lower down it melts into the stream."""
    W, H = 240, 250; x, y = grid(W, H); X = x - 120; s = np.clip((y - 78) / 160, 0, 1); e = smooth(s, .10, 1); hw = mix(np.float32(93), np.float32(73), e) + 5 * np.exp(-((y - 98) / 16) ** 2); u = X / hw; c, a = syrup(np.clip(u, -1, 1), hw, .35 + .65 * e); top = 66 + 24 * np.sqrt(np.clip(1 - (X / 97) ** 2, 0, 1)) - 9
    m = np.clip(np.minimum(y - top, (1 - np.abs(u)) * hw) + .5, 0, 1); arc = 24 * np.sqrt(np.clip(1 - (X / 104) ** 2, 0, 1)); d = y - 66 - arc                       # how far down from the mouth's front edge, following its curve
    roll = np.exp(-((d - 13) / 6.5) ** 2); c = put(c, C('ff9db7'), np.exp(-((d - 10) / 13) ** 2) * .55); c = put(c, C('fffbfc'), blur(np.clip((5.2 * np.sqrt(np.clip(1 - ((X + 14) / 66) ** 2, 0, 1)) - np.abs(d - 13)) * .8 + .2, 0, 1) * smooth(np.abs(X - 30), 5, 13), 1.0) * .95); c = put(c, C('e04583'), np.exp(-((d - 40) / 12) ** 2) * .34 * (1 - u * u))
    q = u + .43; light = np.clip((.085 - np.abs(q)) * hw * .85 + .35, 0, 1) * smooth(d, 40, 62); c = put(c, C('ffd9df'), np.exp(-(q / .15) ** 2) * .34 * smooth(d, 34, 70)); c = put(c, C('ffffff'), blur(light, .9) * .97)
    a = np.maximum(a, mix(np.float32(.96), np.float32(0), smooth(d, 8, 60))); return np.dstack([np.clip(c, 0, 1), m * a * (1 - smooth(y, 176, 238))])


BEAD_NECK = 112
@cell(1.0, ay=150)
def bead():
    """The heavy drop at the stream's front, its small neck behind it; its anchor the drop's middle."""
    W, H = 132, 214; x, y = grid(W, H); X, Y = x - 66, y - 150; R = 54.0; neck = 17 + 37 * smooth(Y, -BEAD_NECK, -4) ** 1.45; hw = np.where(Y < 0, np.minimum(neck, R), np.sqrt(np.clip(R * R - Y * Y, 0, 1e9))); m = np.clip((np.maximum(hw, .01) - np.abs(X)) * np.clip(hw / R, .35, 1) + .5, 0, 1) * (Y < R)
    a_ = np.where(Y > 0, np.hypot(X, Y) / R, np.abs(X) / np.maximum(hw, 1)); u = np.clip(np.sign(X) * a_, -1, 1); c, a = syrup(u, np.maximum(hw, 8), .5); c = put(c, C('ffae62'), np.exp(-((X - 4) ** 2 + (Y - 16) ** 2) / 24.0 ** 2) * .85); c = put(c, C('ffdc92'), np.exp(-((X - 5) ** 2 + (Y - 24) ** 2) / 14.0 ** 2) * .85)
    low = np.exp(-((np.hypot(X, Y) - R * .84) / 6) ** 2) * (Y > 8) * smooth(Y, 8, 40); c = put(c, C('ffb9c4'), low * .50); a = np.maximum(a, .80); e = np.hypot((X + 23 + (Y + 8) * -.10) / 7.5, (Y + 10) / 26); c = put(c, C('ffffff'), np.clip((1 - e) * 6 + .4, 0, 1) * .97); a = np.maximum(a, np.clip((1 - e) * 6 + .4, 0, 1)); d = np.hypot((X + 11) / 4.5, (Y - 30) / 4.5); c = put(c, C('ffffff'), np.clip((1 - d) * 4 + .3, 0, 1) * .8)
    return np.dstack([np.clip(c, 0, 1), m * a * smooth(Y, -146, -112)])


@cell(1.6, ay=54)
def mound():
    """Where the stream melts into the surface: a low round swell of it with a ring round its foot; its anchor its foot's middle."""
    W, H = 200, 84; x, y = grid(W, H); X = x - 100; r = np.sqrt(np.clip(1 - (X / 92) ** 2, 0, 1)); hump = 34 * np.exp(-(X / 37) ** 2); top, low = 54 - 16 * r - hump, 54 + 22 * r; m = np.clip(np.minimum(y - top, low - y) * .5 + .5, 0, 1) * (np.abs(X) < 92); v = np.clip((y - top) / np.maximum(low - top, 1), 0, 1)
    c = ramp(v, (0, C('ffb7cb')), (.3, C('ff8fae')), (.7, C('fb6d97')), (1, C('ff9dbc'))); c = put(c, C('ffb876'), np.exp(-((X - 3) / 26) ** 2 - ((v - .5) / .34) ** 2) * .8); e = np.hypot(X / 60, (y - 55) / 14.5); c = put(c, C('fff0f2'), np.exp(-((e - 1) / .10) ** 2) * smooth(y, 47, 60) * .75); c = put(c, C('e2508a'), np.exp(-((e - .80) / .12) ** 2) * smooth(y, 47, 60) * .40); c = put(c, C('ffffff'), np.clip(1.2 - np.hypot((X + 21) / 6, (y - 33) / 11), 0, 1) * .9)
    return np.dstack([np.clip(c, 0, 1), m * (1 - smooth(np.abs(X) / 92, .55, 1)) * (1 - smooth(v, .72, 1.0) * .85)])


@cell(2.0)
def ring():
    """A ring running out over the surface, from above (drawn squashed)."""
    N = 128; x, y = grid(N, N); r = np.hypot(x - 64, y - 64) / 64; a = np.exp(-((r - .84) / .055) ** 2); return np.dstack([put(np.broadcast_to(C('fff4f4'), (N, N, 3)), C('d8417f'), np.exp(-((r - .72) / .06) ** 2) * .9), np.maximum(a * .9, np.exp(-((r - .72) / .06) ** 2) * .42)])


# ================================================================ bubbles, foam, drops
def bub(R, full=.70, clear=False):
    """A foam bubble R px in radius, rosy and thin, its light at the upper left."""
    N = int(R * 2 + 6); x, y = grid(N, N); x, y = x - N / 2, y - N / 2; r = np.hypot(x, y) / R; e = np.clip((1 - r) * R + .5, 0, 1); lit = np.clip(.5 - (x * .5 + y * .8) / R * .5, 0, 1); rim = smooth(r, .60, .97)
    c = mix(C('ffb6cf'), C('fff0f2'), lit[..., None]); c = put(c, C('fffafa'), rim * lit * .9); c = put(c, C('f27aa2'), rim * (1 - lit) * .75); c = put(c, C('ffd9a8'), np.exp(-(((x - .28 * R) ** 2 + (y - .38 * R) ** 2) / (.42 * R) ** 2)) * .55)
    a = e * (full + (1 - full) * rim); h = np.clip((.25 - np.hypot((x + .36 * R) * .9, y + .40 * R) / R) * R + .2, 0, 1); c = put(c, C('ffffff'), h); a = np.maximum(a, h * e); return np.dstack([c, a])


def stamp(W, H, im, x, y):
    h, w = im.shape[:2]; o = np.zeros((H, W, 4), np.float32); M = np.float32([[1, 0, x - w / 2], [0, 1, y - h / 2]]); pm = np.dstack([im[..., :3] * im[..., 3:], im[..., 3:]]); t = cv2.warpAffine(pm, M, (W, H)); return np.dstack([np.clip(t[..., :3] / np.maximum(t[..., 3:], 1e-5), 0, 1), np.clip(t[..., 3:], 0, 1)])


@cell(1.0)
def bubble():
    """A clear bubble rising in the nectar: a thin rim, a crescent of light, honey answering below."""
    N = 132; x, y = grid(N, N); x, y = x - N / 2, y - N / 2; R = N / 2 - 4; r = np.hypot(x, y) / R; e = np.clip((1 - r) * R + .5, 0, 1); th = np.arctan2(y, x); lit = .5 - .5 * np.cos(th - math.radians(52)); thin = smooth(r, .78, .98)
    a = .10 + .10 * smooth(r, .2, .9) + thin * (.42 + .48 * lit); c = mix(C('ffc3d8'), C('fffafc'), (thin * (.4 + .6 * lit))[..., None]); warm = smooth(r, .66, .86) * (1 - smooth(r, .90, .985)) * np.clip(np.cos(th - math.radians(50)), 0, 1) ** 2.4; c = put(c, C('ffe6b0'), warm); a = np.maximum(a, warm * .85)
    arc = smooth(r, .62, .69) * (1 - smooth(r, .82, .89)) * smooth(np.cos(th - math.radians(226)), .84, .94); c = put(c, C('ffffff'), arc); a = np.maximum(a, arc * .95); dot = np.clip((.085 - np.hypot(x / R + .20, y / R + .72)) * R, 0, 1); c = put(c, C('ffffff'), dot); a = np.maximum(a, dot); return np.dstack([c, np.clip(a, 0, 1) * e])


FOAM_W, FOAM_H = 720, 104
@cell(1.5, ay=54)
def foam():
    """The foam riding on the surface, repeating sideways: clusters with bare stretches between."""
    W, H = FOAM_W, FOAM_H; M = 140; lay = np.zeros((H, W + 2 * M, 4), np.float32); rs = np.random.RandomState(12); L = []
    for cx, wide, tall in ((96, 82, 1.0), (222, 30, .55), (350, 22, .45), (462, 104, 1.15), (606, 40, .6), (668, 16, .4)):
        for i in range(int(wide * .80)):
            u = max(-1.05, min(1.05, rs.normal(0, .42))); d = max(0, 1 - abs(u)) ** .7 * tall; L.append((3 + 3.4 * rs.rand() + (10.5 * rs.rand() ** 1.6 + 3.4 * (rs.rand() < .3)) * d, cx + u * wide, 55 + rs.normal(-1, 1) * (2 + 7.4 * d)))
    for i in range(24): L.append((rs.uniform(2.2, 4.4), rs.uniform(0, W), 55 + rs.normal(0, 3)))
    L.sort(key=lambda q: -q[0] * .7 - q[2] * .25 + rs.uniform(-4, 4))
    for r, x, y in L:
        b = bub(r, .80 if r > 9 else .90)
        for off in (0, W, -W):
            X = x + off + M
            if 30 < X < W + 2 * M - 30: h, w = b.shape[:2]; x0, y0 = int(round(X - w / 2)), int(round(y - r * .25 - h / 2)); xa, xb = max(0, x0), min(W + 2 * M, x0 + w); ya, yb = max(0, y0), min(H, y0 + h); lay[ya:yb, xa:xb] = over(lay[ya:yb, xa:xb], b[ya - y0:yb - y0, xa - x0:xb - x0])
    sh = blur(shift(lay[..., 3], 0, 5), 4) * .34; return over(layer(C('b3185f'), sh), lay)[:, M:M + W]


@cell(1.5, ay=14)
def edge():
    """The surface's front edge, repeating sideways: a bright line, thick where the light catches it, its glow under it."""
    W, H = 720, 48; x, y = grid(W, H); n = noise(W, 1, 100, 7, 2, wrapx=True)[0]; w = 3.6 + 2.2 * n; d = y - 14; line = np.clip(w - np.abs(d) + .5, 0, 1); g = np.exp(-(np.maximum(d, 0) / 11) ** 2) * (d > 0) * .55
    return np.dstack([put(np.broadcast_to(C('ffa3c6'), (H, W, 3)), C('fffbfb'), line * (.74 + .26 * smooth(n, -.3, .3))), np.maximum(line, g)])


@cell(2.0, ay=0)
def band():
    """The nectar's top seen a little from above, from its back edge to its front one, repeating sideways."""
    W, H = 540, 96; x, y = grid(W, H); v = y / H; c = ramp(v, (0, C('ffc4d8')), (.2, C('ff9cc0')), (.65, C('ff86b0')), (1, C('ffaac6'))); f, g = noise(W, H, 165, 5, 3, wrapx=True, cy=12), noise(W, H, 105, 15, 2, wrapx=True, cy=9)
    c = put(c, C('e0468a'), smooth(f, .10, .5) * .50); c = put(c, C('ffe9c8'), smooth(g, .20, .55) * .80 * (1 - .4 * v)); c = put(c, C('fff6f4'), np.exp(-((v - .02) / .05) ** 2) * .8); return np.dstack([np.clip(c, 0, 1), np.clip((y + .1) / 1.6, 0, 1)])


@cell(2.0, ay=0)
def caustic():
    """The net of light under the surface, repeating sideways."""
    W, H = 540, 150; x, y = grid(W, H); k = 2 * math.pi / W; X = x + 17 * np.sin(k * 3 * x + y / 30) + 11 * np.sin(k * 5 * x - y / 20 + 2); Y = y * (1 + .0016 * y) + 13 * np.sin(k * 4 * x + 1) + 7 * np.sin(k * 9 * x + y / 25); r = np.random.RandomState(3); P1 = np.full((H, W), 1e9, np.float32); P2 = P1.copy()
    for i in range(96): px, py = r.uniform(0, W), r.uniform(-30, H * 1.6); dx = np.abs(X - px) % W; dx = np.minimum(dx, W - dx); d = np.hypot(dx * .62, (Y - py) * 1.25); P2 = np.where(d < P1, P1, np.minimum(P2, d)); P1 = np.minimum(P1, d)
    e = P2 - P1; f = blur(np.exp(-(e / 2.9) ** 1.2) + .35 * np.exp(-(e / 8) ** 2), .9) * smooth(y, 6, 34) * (1 - smooth(y, 44, 146)); return layer(C('ffeedd'), f * .50)


@cell(4.0, ay=0)
def ray():
    """A shaft of light, wider and fainter downward."""
    W, H = 56, 290; x, y = grid(W, H); t = y / H; hw = 7 + 19 * t; u = np.abs(x - W / 2) / hw; return layer(C('ffe9d6'), (1 - smooth(u, .25, 1.12)) * smooth(y, 0, 16) * (1 - smooth(t, .25, 1)) * .50)


@cell(2.0, ay=0)
def plume():
    """A cloud of fine bubbles driven down under the falling stream."""
    W, H = 180, 210; x, y = grid(W, H); g = np.clip(1 - np.hypot((x - W / 2) / 84, (y - 62) / 128), 0, 1) ** 1.4; o = layer(C('ffc9c4'), g * .62); rs = np.random.RandomState(6)
    for i in range(80): q = rs.rand() ** .8; o = over(o, stamp(W, H, bub(rs.uniform(2.0, 5.4) * (1.25 - .6 * q), .45), W / 2 + rs.normal(0, 1) * (31 - 14 * q), 12 + q * 186))
    return o


@cell(2.5)
def whirl():
    """The whirl over the drain from above, arms of light and honey turning into its dark eye (drawn squashed)."""
    N = 384; x, y = grid(N, N); x, y = x - N / 2, y - N / 2; r = np.hypot(x, y) / (N / 2); th = np.arctan2(y, x); s = th * 3 + 9.2 * np.log(np.maximum(r, .02)); q, q2 = .5 + .5 * np.sin(s + noise(N, N, 68, 3) * .9), .5 + .5 * np.sin(s * 2 + 1.1 + noise(N, N, 38, 4))
    c = mix(C('ff86b0'), C('ffe2d2'), (smooth(q, .62, .98) * .92)[..., None]); c = put(c, C('c4216c'), smooth(1 - q, .58, 1) * .80); c = put(c, C('ffcf86'), smooth(q2, .80, 1) * .6 * (1 - smooth(r, .75, 1))); c = put(c, C('8a0f4c'), np.exp(-(r / .30) ** 2) * .75); c = put(c, C('4c0628'), np.exp(-(r / .15) ** 2) * .95)
    return np.dstack([np.clip(c, 0, 1), 1 - smooth(r, .55, .98)])


def clear(m, thick, gold=.70):
    """The same clear nectar in the shape of the mask m, for what is thrown up: lighter at its edges with a thin bright rim, golden where it is thick, a small white light."""
    d = cv2.distanceTransform((m > .5).astype(np.uint8), cv2.DIST_L2, 5); a = np.clip(1 - d / thick, 0, 1); h = blur(np.sqrt(np.clip(1 - a ** 2, 0, 1)) * thick, .8 + thick * .08); nx, ny, nz = normals(h); lam = nx * -.45 + ny * -.62 + nz * .64
    c = ramp(a, (0, C('ff6f7c')), (.45, C('ff5c90')), (.85, C('ff5493')), (1, C('ff8fb8'))); c = put(c, C('ffb863'), (1 - smooth(a, .0, .60)) * gold); c = c * np.clip(.93 + .10 * lam, 0, 1.03)[..., None]; c = put(c, C('ffa9c4'), smooth(lam, .72, 1.0) * .45)
    s = smooth(np.clip(nx * -.32 + ny * -.42 + nz * .85, 0, 1), .970, .992) * smooth(np.hypot(nx, ny), .16, .32); c = put(c, C('ffffff'), np.clip(blur(s, .7) * 1.2, 0, 1) * .97); rim = np.exp(-((d - 1.5) / 1.1) ** 2) * (m > .5); c = put(c, C('ffe3ec'), rim * .75); return np.dstack([np.clip(c, 0, 1), np.clip(m, 0, 1) * np.maximum(mix(np.float32(.94), np.float32(.80), a), rim * .95)])


def drop_(L, thick=16): return clear(np.clip((blur(discs(76, 76, L, 9), 1.0) - .5) * 2 + .5, 0, 1), thick, .22)
@cell(1.0)
def drop0(): return drop_(((38, 44, 20), (38, 26, 11), (38, 14, 5)))                       # its point upward: turned along its way
@cell(1.0)
def drop1(): return drop_(((37, 42, 18), (42, 27, 11), (45, 15, 5)))
@cell(1.0)
def drop2(): return drop_(((38, 38, 14),), 13)


@cell(1.25, ay=112)
def splash():
    """A low crown of nectar thrown up round the stream's foot: short rounded walls leaning out, a drop leaving each tip; its anchor its foot."""
    W, H = 300, 130; x, y = grid(W, H); L = []; tips = ((22, 74, 7), (62, 40, 9), (108, 20, 9), (152, 34, 8), (194, 16, 9), (240, 44, 9), (280, 78, 7)); f = np.full((H, W), 1e9, np.float32)
    for i, (tx, ty, r) in enumerate(tips):
        bx = 150 + (tx - 150) * .62; by = 104 - 6 * (1 - abs(tx - 150) / 130)
        for t in np.linspace(0, 1, 16): L.append((bx + (tx - bx) * t ** 1.25, by + (ty - by) * (1 - (1 - t) ** 1.5), r * (1.95 - 1.42 * t) + 4.2 * smooth(np.float32(t), .86, 1)))
    for a in np.linspace(0, math.pi, 17): L.append((150 + 86 * math.cos(a), 103 + 5 * math.sin(a), 9))
    m = discs(W, H, L, 13)
    for tx, ty, r in ((14, 48, 4), (54, 14, 5), (150, 9, 4.5), (246, 18, 5), (290, 52, 4)): m = np.maximum(m, np.clip(r - np.hypot(x - tx, y - ty) + .5, 0, 1))
    m = np.clip((blur(m, .9) - .5) * 2.2 + .5, 0, 1); g = clear(m, 13, 0); v = smooth(y, 34, 104); g[..., :3] = put(g[..., :3], C('ff93b6'), v * .85); g[..., :3] = put(g[..., :3], C('ffb48a'), np.exp(-(((x - 150) / 56) ** 2 + ((y - 66) / 24) ** 2)) * .35); g[..., 3] *= 1 - smooth(y, 74, 110); return g


# ================================================================ the sign: a round of cream in a ring of honey, floating like a buoy, a berry ribbon across it
MEDAL_N, MEDAL_AT, MEDAL_K = 720, 340, 1.15                      # its picture; the ring's outer radius below, in its px
RING_OUT, RING_IN, FACE = 318, 262, 258
@cell(MEDAL_K, ay=340)
def medal():
    N, H_ = MEDAL_N, MEDAL_N + 66; x, y = grid(N, H_); oy = MEDAL_AT; X, Y = x - N / 2, y - oy; r = np.hypot(X, Y); th = np.arctan2(Y, X); o = np.zeros((H_, N, 4), np.float32)
    # honey hanging off the ring's foot, one with it
    f = r - RING_OUT
    for a, long_, r0, r1 in ((97, 58, 17, 20), (81, 27, 13, 14), (113, 30, 13, 15), (66, 14, 10, 11)):
        px, py = N / 2 + math.cos(math.radians(a)) * (RING_OUT - 14), oy + math.sin(math.radians(a)) * (RING_OUT - 14)
        for t in np.linspace(0, 1, 16): d = np.hypot(x - px, y - py - (14 + long_) * t) - (r0 * (1 - .26 * math.sin(math.pi * t)) + (r1 - r0) * t ** 2); k = np.clip(.5 + .5 * (f - d) / 20, 0, 1); f = f * (1 - k) + d * k - 20 * k * (1 - k)
    shape = np.clip(.5 - f, 0, 1); sh = blur(shift(shape, 2, 15), 14) * .50 + blur(shift(shape, 1, 5), 5) * .22; o = over(o, layer(C('5e0a35'), sh))
    # the ring: clear honey over its whole round, a thin rim of light at each edge
    mid, half_ = (RING_OUT + RING_IN) / 2, (RING_OUT - RING_IN) / 2; q = np.clip((r - mid) / half_, -1, 1); h = np.sqrt(np.clip(1 - np.abs(q) ** 2.4, 0, 1)) * half_ * .92
    v = np.clip(1 + f / half_, 0, 1); h = np.where((r > mid) & (Y > 0), np.sqrt(np.clip(1 - v ** 2.4, 0, 1)) * half_ * .92, h); h = blur(h, 2.0); nx, ny, nz = normals(h)
    lam = nx * -.46 + ny * -.62 + nz * .63; c = ramp(lam, (-.30, C('8c3a06')), (.10, C('c4650c')), (.45, C('ee9a1c')), (.74, C('ffbd3c')), (.95, C('ffd977')), (1.02, C('ffe9a8')))
    under = np.clip(nx * .36 + ny * .80, 0, 1) ** 1.7; c = put(c, C('ffcf57'), under * .80); c = put(c, C('fff0ae'), np.clip(under - .55, 0, 1) * 1.1)
    swirl = noise(N, H_, 60, 21, 2); c = put(c, C('ffe08a'), smooth(np.sin(th * 7 + 3 * swirl), .55, 1) * .20 * nz); c = put(c, C('b5560a'), smooth(np.sin(th * 7 + 2.2 + 3 * swirl), .5, 1) * .16 * nz)
    # nectar's rose light on its lower half
    c = put(c, C('ff7fa0'), np.clip(q, 0, 1) ** 2 * smooth(Y, -40, 260) * .16 * (1 - under * .3))
    rs = np.random.RandomState(8)
    for i in range(54):                             # little bubbles caught in the honey
        a, rr, R = rs.uniform(-math.pi, math.pi), mid + rs.uniform(-.62, .62) * half_, 1.4 + 4.2 * rs.rand() ** 2.2; bx, by = N / 2 + math.cos(a) * rr, oy + math.sin(a) * rr; dd = np.hypot(x - bx, y - by) / R; c = put(c, C('fff4cc'), np.clip(np.exp(-((dd - .8) / .28) ** 2) * .55 + .9 * (np.hypot(x - bx + R * .3, y - by + R * .35) < R * .3), 0, 1)); c = put(c, C('c9720f'), np.exp(-((dd - .5) / .3) ** 2) * .18)
    sp = np.clip(nx * -.33 + ny * -.45 + nz * .83, 0, 1); arc = smooth(np.cos(th - math.radians(-128)), .56, .80); s = smooth(sp, .966, .988) * smooth(np.hypot(nx, ny), .2, .34) * np.maximum(arc, .0); s2 = smooth(np.cos(th - math.radians(-88)), .985, .995) * smooth(sp, .95, .98); s3 = smooth(np.clip(nx * .42 + ny * .50 + nz * .75, 0, 1), .985, .996) * smooth(np.cos(th - math.radians(46)), .90, .98)
    c = put(c, C('fffdf4'), np.clip(blur(s, .9) + blur(s3, 1.0) * .8, 0, 1) * .97)
    s4 = smooth(sp, .960, .985) * smooth(np.hypot(nx, ny), .2, .34) * (r > RING_OUT - 4) * (Y > RING_OUT * .6); c = put(c, C('fffdf0'), np.clip(blur(s4, .7), 0, 1) * .95)
    out_ = smooth(r, RING_OUT - 12, RING_OUT + 14) * (Y > RING_OUT * .6); c = put(c, C('ffc640'), out_ * .34)
    for a, long_, r1 in ((97, 58, 20), (81, 27, 14), (113, 30, 15), (66, 14, 11)):      # each drop's light, and honey's glow in its foot
        px, py = N / 2 + math.cos(math.radians(a)) * (RING_OUT - 14), oy + math.sin(math.radians(a)) * (RING_OUT - 14) + 14 + long_; e = np.hypot((x - px + r1 * .40 + (y - py) * .12) / (r1 * .20), (y - py + r1 * .16) / (r1 * .46)); c = put(c, C('fffef6'), np.clip((1 - e) * 4 + .4, 0, 1) * .92); c = put(c, C('ffe98f'), np.exp(-(((x - px - r1 * .22) / (r1 * .5)) ** 2 + ((y - py - r1 * .52) / (r1 * .30)) ** 2)) * .75)
    edge_ = np.exp(-((RING_OUT - r - 1.8) / 1.6) ** 2) * (1 - smooth(Y, 90, 210)); c = put(c, C('fff0b8'), edge_ * np.clip(.75 - (X * .5 + Y * .85) / RING_OUT * .6, 0, 1)); o = over(o, np.dstack([np.clip(c, 0, 1), shape]))
    # a thin lip of gold, then the face: warm cream, a comb of honey pressed into it, its middle clean for the words
    lip = np.clip(1.6 - np.abs(r - (FACE + 3)) / 3.4, 0, 1); lc = ramp(-(X * .5 + Y * .85) / FACE, (-1, C('fff2b4')), (0, C('e79a26')), (1, C('a85a0c'))); o = over(o, np.dstack([lc, lip]))
    f = np.clip(FACE - r + .5, 0, 1); g = np.clip(1 - np.hypot(X / (FACE * 1.05), (Y - 40) / (FACE * .95)), 0, 1); c = ramp((Y + FACE) / (2 * FACE), (0, C('fff3dc')), (.5, C('fff4dd')), (1, C('ffe4bd'))); c = put(c, C('fffcf0'), smooth(g, 0, .75) * .9)
    R = 33.0; hx, hy = X / (R * 1.5), Y / (R * math.sqrt(3)); best, second = np.full(X.shape, 1e9, np.float32), np.full(X.shape, 1e9, np.float32)          # hexagon cells: the two nearest middles
    for i in range(-7, 8):
        for j in range(-7, 8):
            cx, cy = i * R * 1.5, (j + .5 * (i % 2)) * R * math.sqrt(3)
            if math.hypot(cx, cy) > FACE + 40: continue
            dd = np.hypot(X - cx, Y - cy); second = np.where(dd < best, best, np.minimum(second, dd)); best = np.minimum(best, dd)
    wall = second - best; hh = blur(smooth(wall, 2, 9), 1.0) * 5.0; gy, gx = np.gradient(hh); em = -(gx * -.5 + gy * -.75); shown = smooth(r / FACE, .66, .98); c = c * (1 - np.clip(-em * .0 + em, 0, 1) * .20 * shown)[..., None]; c = put(c, C('ffffff'), np.clip(-em, 0, 1) * .75 * shown); c = put(c, C('ffd58a'), (1 - smooth(wall, 2, 8)) * .30 * shown)
    rays_ = smooth(np.sin(th * 12 + .3), -.10, .10) * smooth(g, .0, .55) * (1 - smooth(g, .80, .98)); c = put(c, C('ffeab8'), rays_ * .28)
    inner = np.exp(-(np.maximum(FACE - r, 0) / 15) ** 1.4) * np.clip(.55 - (X * .5 + Y * .85) / FACE * .6, .05, 1); c = put(c, C('b8651c'), inner * .52); low = np.exp(-(np.maximum(FACE - r, 0) / 9) ** 1.2) * np.clip((X * .5 + Y * .85) / FACE, 0, 1); c = put(c, C('fffbe6'), low * .7)
    return over(o, np.dstack([np.clip(c, 0, 1), f]))


BERRY = (C('4a1f86'), C('6a32b4'), C('8d4fdc'), C('b783f5'), C('d9b6ff'))
def satin(X, Y, W, H, m, bend, seed=0, dark=1.0, trim=True):
    """Berry satin with gold along its edges: X, Y the ribbon's own coordinates (0..W, 0..H), bend its light along it."""
    v = Y / H; lam = .52 + .30 * np.cos((v - .30) * 3.6) + bend; c = ramp(lam, (.0, BERRY[0]), (.35, BERRY[1]), (.66, BERRY[2]), (.92, BERRY[3]), (1.12, BERRY[4])); w = noise(m.shape[1], m.shape[0], 90, 30 + seed, 2, cy=9) * .05; c = put(c, BERRY[3], smooth(w, .0, .05) * .22); c = c * dark
    if trim:
        for a in (.105, .895):
            d = (v - a) * H; g = ramp(-d / 5 + .3 * np.sin(X / 23), (-1, C('a35a10')), (0, C('f0a52c')), (.7, C('ffd668')), (1.2, C('fff3b8'))) * min(1.0, dark + .12); c = put(c, BERRY[0] * .8, np.exp(-((d - 5) / 3.4) ** 2) * .55); c = put(c, g, np.clip(4.6 - np.abs(d) + .5, 0, 1))
        c = put(c, C('ffffff'), np.exp(-((v - .02) / .025) ** 2) * .35 * dark)
    return np.dstack([np.clip(c, 0, 1), m])


@cell(1.15)
def ribbon():
    """The ribbon's front, for the live words: gently swelling, its ends turning back."""
    W, H = 600, 150; x, y = grid(W, H); u = (x - W / 2) / (W / 2); lift = 9 * (1 - u * u); Y = y - 18 + lift - 4; h = 112; m = np.clip(np.minimum(Y, h - Y) + .5, 0, 1) * np.clip(np.minimum(x - 14, W - 14 - x) + .5, 0, 1); bend = .16 * np.cos(u * 1.9) - .30 * smooth(np.abs(u), .80, .97) + .10 * np.exp(-((u + .46) / .12) ** 2)
    a = satin(x, Y, W, h, m, bend); sh = blur(shift(m, 2, 9), 7) * .42; return over(layer(C('4a0a34'), sh), a)


def tail_(side):
    """A tail of the ribbon, coming out from behind the front's end and away, its end cut in a swallow's tail; its anchor where it is held."""
    W, H = 236, 160; x, y = grid(W, H); X = x if side > 0 else W - x; wave = 8 * np.sin(X / 46 + .3) + X * .045; Y = y - 26 - wave; h = 108; cut = 196 - 40 * (1 - np.abs(Y - h / 2) / (h / 2)); m = np.clip(np.minimum(Y, h - Y) + .5, 0, 1) * np.clip(cut - X + .5, 0, 1) * np.clip(X - 8, 0, 1)
    a = satin(X, Y, W, h, m, .13 * np.cos(X / 46 + .3 + math.pi) - .02, 3, .90); a[..., :3] = put(a[..., :3], BERRY[0] * .55, (1 - smooth(X, 14, 74)) * .78); sh = blur(shift(m, 2, 8), 6) * .36; return over(layer(C('4a0a34'), sh), a)


@cell(1.15, ax=20, ay=82)
def tail_right(): return tail_(1)
@cell(1.15, ax=216, ay=82)
def tail_left(): return tail_(-1)


# ================================================================ the ingredients far down in the nectar: soft, its colour over them
KINDS = ('hibiscus', 'blueberries', 'lemon', 'honeycomb', 'mint', 'raspberry', 'lavender', 'daisy', 'coconut', 'ginger', 'pomegranate', 'vanilla')
def far(k):
    a = read(DEC + 'nectar-ingredient-%s.png' % k); pm = np.dstack([a[..., :3] * a[..., 3:], a[..., 3:]]); pm = cv2.resize(pm, (104, 104), interpolation=cv2.INTER_AREA); q = np.zeros((120, 120, 4), np.float32); q[8:112, 8:112] = pm; q = blur(q, 2.0); al = np.clip(q[..., 3:], 1e-5, 1); c = np.clip(q[..., :3] / al, 0, 1)
    l = c @ np.float32([.35, .5, .15]); w = ramp(np.clip(l * 1.05, 0, 1), (0, C("b01c66")), (.45, C("e24a8a")), (1, C("ffc0b6"))); return np.dstack([np.clip(w * .80 + c * .20, 0, 1), q[..., 3] * .88])
for _k in KINDS: CELLS['far-' + _k] = ((lambda k: lambda: far(k))(_k), 2.0, None, None)


# ================================================================ main
def pack(items, width):
    """Rows of cells, the tallest first, 4 px apart."""
    items = sorted(items, key=lambda q: (-q[1].shape[0], q[0])); x = y = 4; row = 0; at = {}
    for n, a in items:
        h, w = a.shape[:2]
        if x + w + 4 > width: x = 4; y += row + 4; row = 0
        at[n] = (x, y); x += w + 4; row = max(row, h)
    return at, y + row + 4


def bleed(im, n=2):
    """The colours carried a few px past the edge (clear there), so that no filter pulls a dark fringe in."""
    a = im[..., 3] > .004; rgb = np.where(a[..., None], im[..., :3], 0); w = a.astype(np.float32); k = 2 * n + 1
    s = cv2.blur(rgb, (k, k), borderType=cv2.BORDER_CONSTANT); c = cv2.blur(w, (k, k), borderType=cv2.BORDER_CONSTANT)[..., None]
    return np.dstack([np.where(a[..., None], rgb, np.where(c > 1e-6, s / np.maximum(c, 1e-6), 0)), im[..., 3]])


def write_png(name, im):
    a = np.uint8(np.round(np.clip(im, 0, 1) * 255)); a[a[..., 3] < 2, 3] = 0; Image.fromarray(a, 'RGBA').save(DEC + name, optimize=True); print(name, a.shape[1], a.shape[0], os.path.getsize(DEC + name))


WRAP = {'stream': 'y', 'foam': 'x', 'edge': 'x', 'band': 'x', 'caustic': 'x'}          # these repeat: two px of their other side stand beside them in the sheet
SHEETS = (('nectar-passage-sign.png', 1100, ('medal', 'ribbon', 'tail-left', 'tail-right')), ('nectar-passage.png', 1024, None))


def fl(v): return ('%.3f' % v).rstrip('0').rstrip('.')


def code(sizes, table):
    """The kit's file: every cell's box, its anchor in it and how many page units one of its px is."""
    (sw, sh), (w, h) = sizes; lines = ['// Written by tools/bloom-nectar/passage_sheets.py with Decor/nectar-passage*.png and .jpg; do not edit by hand.', 'namespace Bloomlings.Client.UI.Design', '{',
        '    /// <summary>', "    /// The pictures of Bloom's Nectar's passage between recipes in their own pixels (<see cref=\"BloomNectarPassage\"/>): the sheet's cells",
        '    /// (<c>Decor/nectar-passage.png</c>), the floating sign (<c>Decor/nectar-passage-sign.png</c>) and the nectar under its surface',
        '    /// (<c>Decor/nectar-passage-body.jpg</c>, opaque, <see cref="BodyScale"/> page units a pixel, its first row the surface).', '    /// </summary>', '    public static class BloomNectarPassageSheet', '    {',
        '        public const int Width = %d, Height = %d, SignWidth = %d, SignHeight = %d, BodyWidth = %d, BodyHeight = %d;' % (w, h, sw, sh, BODY_W, BODY_H), '', '        public const float BodyScale = %sf;' % fl(BODY_K), '',
        "        /// <summary>The clear pixels at each side of the stream's cell, outside its edges.</summary>", '        public const float StreamClear = %df;' % STREAM_CLEAR, '',
        "        /// <summary>The sign's outer radius (page units), and the front drop's neck's end over its middle (its cell's pixels).</summary>", '        public const float SignRadius = %sf, DropNeck = %df;' % (fl(RING_OUT * MEDAL_K), BEAD_NECK), '']
    for n, (sign, x, y, cw, ch, ax, ay, k) in sorted(table.items()):
        if n.startswith('far-'): continue
        lines.append('        public static readonly NectarCell %s = new NectarCell(new Box(%df, %df, %df, %df), %sf, %sf, %sf%s);' % (''.join(q.capitalize() for q in n.split('-')), x, y, x + cw, y + ch, fl(ax), fl(ay), fl(k), ', sign: true' if sign else ''))
    lines += ['', '        /// <summary>The twelve ingredients far down in the nectar, in <see cref="Meta.MiniGames.NectarIngredient"/>\'s order.</summary>', '        public static readonly NectarCell[] Far =', '        {']
    for k in KINDS: _, x, y, cw, ch, ax, ay, s = table['far-' + k]; lines.append('            new NectarCell(new Box(%df, %df, %df, %df), %sf, %sf, %sf),' % (x, y, x + cw, y + ch, fl(ax), fl(ay), fl(s)))
    return '\n'.join(lines + ['        };', '    }', '}', ''])


def main():
    b = np.uint8(np.clip(body(), 0, 1) * 255 + .5); cv2.imwrite(DEC + 'nectar-passage-body.jpg', cv2.cvtColor(b, cv2.COLOR_RGB2BGR), [cv2.IMWRITE_JPEG_QUALITY, 90]); print('nectar-passage-body.jpg', BODY_W, BODY_H, os.path.getsize(DEC + 'nectar-passage-body.jpg')); used, table, sizes = set(), {}, []
    for file, width, names in SHEETS:
        names = [n for n in CELLS if n not in used] if names is None else names; used |= set(names); pics = {n: CELLS[n][0]() for n in names}; at, high = pack(pics.items(), width); sheet = np.zeros((high, width, 4), np.float32); sizes.append((width, high))
        for n in names:
            a, (x, y) = pics[n], at[n]; h, w = a.shape[:2]; sheet[y:y + h, x:x + w] = a; _, k, ax, ay = CELLS[n]; table[n] = (file.endswith('sign.png'), x, y, w, h, w / 2 if ax is None else ax, h / 2 if ay is None else ay, k)
        sheet = bleed(sheet)
        for n in names:
            (x, y), (h, w) = at[n], pics[n].shape[:2]
            if WRAP.get(n) == 'x': sheet[y:y + h, x - 2:x] = sheet[y:y + h, x + w - 2:x + w]; sheet[y:y + h, x + w:x + w + 2] = sheet[y:y + h, x:x + 2]
            if WRAP.get(n) == 'y': sheet[y - 2:y, x:x + w] = sheet[y + h - 2:y + h, x:x + w]; sheet[y + h:y + h + 2, x:x + w] = sheet[y:y + 2, x:x + w]
        write_png(file, sheet)
    with open(KIT, 'w', encoding='utf-8', newline='\n') as f: f.write(code(sizes, table))
    for k in KINDS: p = 'nectar-ingredient-%s.png' % k; print('  from', p, hashlib.sha256(open(DEC + p, 'rb').read()).hexdigest())
    for n in ('nectar-passage-body.jpg', 'nectar-passage-sign.png', 'nectar-passage.png'): print('  output', n, hashlib.sha256(open(DEC + n, 'rb').read()).hexdigest())


def preview(name):
    a = np.dstack([body(), np.ones((BODY_H, BODY_W), np.float32)]) if name == 'body' else CELLS[name][0](); b = C('f0609a') * (1 - a[..., 3:]) + a[..., :3] * a[..., 3:]; cv2.imwrite('cell-%s.png' % name, cv2.cvtColor(np.uint8(np.clip(b, 0, 1) * 255 + .5), cv2.COLOR_RGB2BGR))


if __name__ == '__main__':
    for name in sys.argv[1:]: preview(name)
    if not sys.argv[1:]: main()
