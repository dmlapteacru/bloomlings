#!/usr/bin/env python3
"""Bloom's Nectar's passage from one recipe to the next, the nectar flood (the owner's word of 2026-12-23, "a custom passage for each
mini-game", his choice for the nectar "1"): everything it draws that the game does not have yet, painted here with numpy and OpenCV and
packed into client/Assets/Bloomlings/Art/Decor/Resources/Decor/:
  nectar-passage-body.jpg   the nectar under its surface, opaque, half size: its first row is the surface
  nectar-passage-sign.png   the sign that floats in it: a round of cream in a ring of honey, and the berry ribbon in three pieces
  nectar-passage.png        the sheet: the nectar the tipped jar throws out, that jar with less and less in it, the crown where it lands,
                            the surface's top, edge, foam and net of light, a ray, bubbles, drops, the whirl, and the twelve ingredients
                            as they look far down in the nectar
and writes the cells' boxes, anchors and scales into the kit's BloomNectarPassageSheet.cs. The far ingredients and the
tipped jar are the owner's own pictures (Decor/nectar-ingredient-*.png, nectar-jar.png, its nectar painted lying level), everything
else is drawn here in the hues of his jar's nectar. The same bytes every run.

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


# ================================================================ the nectar thrown out of the jar
THROW_W, THROW_L = 300, 640
def strands(paths, join):
    """A smooth union of tapering strands (each a list of (x, y, r)), as a distance, above 0 inside."""
    x, y = grid(THROW_W, THROW_L); f = np.full((THROW_L, THROW_W), 1e9, np.float32)
    for P in paths:
        P = np.float32(P); d = np.full((THROW_L, THROW_W), 1e9, np.float32)
        for (x0, y0, r0), (x1, y1, r1) in zip(P[:-1], P[1:]): vx, vy = x1 - x0, y1 - y0; t = np.clip(((x - x0) * vx + (y - y0) * vy) / max(1e-6, vx * vx + vy * vy), 0, 1); d = np.minimum(d, np.hypot(x - x0 - vx * t, y - y0 - vy * t) - (r0 + (r1 - r0) * t))
        k = np.clip(.5 + .5 * (f - d) / join, 0, 1); f = f * (1 - k) + d * k - join * k * (1 - k)
    return -f


def bow(p0, p1, p2, r0, r1, n=14):
    """A strand along a bow from p0 by p1 to p2, r0 thick at its root and r1 at its end."""
    o = []
    for i in range(n + 1): t = i / n; o.append(((1 - t) ** 2 * p0[0] + 2 * t * (1 - t) * p1[0] + t * t * p2[0], (1 - t) ** 2 * p0[1] + 2 * t * (1 - t) * p1[1] + t * t * p2[1], r0 + (r1 - r0) * t ** .9))
    return o


@cell(1.0, ax=0, ay=0)
def throw():
    """The nectar the tipped jar throws out, laid flat: a wide thin film of clear raspberry with folds along its way, its front (the first
    out of the jar) at the bottom, torn into seven lobes of different lengths, its tail drawn out to one side at the top. It is wide,
    uneven and never the same on both sides; it has no hole and no single head: nothing in it may be open to a crude joke."""
    W, L = THROW_W, THROW_L; x, y = grid(W, L); rs = np.random.RandomState(5)
    left = 22 + 15 * np.sin(y / 66 + .6) + 6 * np.sin(y / 27 + 2) + 130 * np.clip((250 - y) / 250, 0, 1) ** 1.7; right = W - 24 + 12 * np.sin(y / 57 + 2.4) + 6 * np.sin(y / 24) - 70 * np.clip((210 - y) / 210, 0, 1) ** 1.5; low = 500 + 14 * np.sin(x / 33 + 1)
    film = np.minimum(np.minimum(x - left, right - x), np.minimum((y - 30 - 74 * smooth((x - 150) / 90, 0, 1) - 9 * np.sin(x / 13)) * .8, low - y))
    lobes = strands([bow((36, 470), (34, 500), (30, 528), 27, 13), bow((78, 480), (80, 530), (76, 592), 29, 14), bow((122, 480), (124, 505), (128, 546), 26, 12), bow((164, 470), (170, 530), (168, 610), 30, 14.5), bow((206, 470), (210, 500), (212, 534), 25, 12), bow((240, 460), (246, 520), (248, 574), 25, 12.5), bow((272, 450), (276, 480), (280, 510), 19, 10)], 14)
    k = np.clip(.5 + .5 * (film - lobes) / 34, 0, 1); d = lobes * (1 - k) + film * k + 34 * k * (1 - k); m = np.clip(d + .5, 0, 1)
    way = x + 12 * np.sin(y / 78 + 1) + 5 * np.sin(y / 33); folds = np.zeros((L, W), np.float32)
    for c0, w0, a0, ph in ((50, 10, .55, 0), (88, 9, .75, 1.2), (136, 13, .60, 2.4), (184, 9, .80, .7), (228, 10, .55, 3.1), (264, 8, .60, 1.9)): folds = np.maximum(folds, a0 * np.exp(-((way - c0 - 8 * np.sin(y / 61 + ph)) / w0) ** 2) * (.45 + .55 * np.sin(y / 47 + ph * 2) ** 2))
    n = noise(W, L, 50, 17, 2, cy=140) * .5 + .5; thick = np.clip((.20 + .26 * n) * np.sqrt(np.clip(d / 14, 0, 1)) + .55 * folds * np.clip(d / 26, 0, 1) + np.exp(-((d - 6) / 4.6) ** 2) * .42, 0, 1.1) * np.clip(d / 3.5, 0, 1); nx, ny, nz = normals(blur(thick * 15, 2.4)); lam = nx * -.55 + ny * -.45 + nz * .70; t = np.clip(thick, 0, 1)
    c = ramp(t, (0, C('ff70c4')), (.30, C('ff4cb2')), (.62, C('f52398')), (1, C('d80f7c'))) * np.clip(.90 + .16 * lam, .80, 1.04)[..., None]; c = put(c, C('ffd0ea'), smooth(lam, .78, .98) * .40 * smooth(t, .15, .4))
    s = smooth(np.clip(nx * -.36 + ny * -.30 + nz * .883, 0, 1), .950, .988) * smooth(np.hypot(nx, ny), .16, .34); c = put(c, C('ffffff'), np.clip(blur(s, .9) * 1.2, 0, 1) * .95); c = put(c, C('ffdc92'), np.clip(nx * .75 + ny * .45, 0, 1) ** 2 * smooth(t, .3, .8) * .5); rim = np.exp(-((d - 1.4) / 1.1) ** 2) * (m > .5); c = put(c, C('ffe2f3'), rim * .8)
    for i in range(26): bx, by, r = rs.uniform(46, W - 46), rs.uniform(110, 480), 2.0 + 4.2 * rs.rand() ** 1.8; q = np.hypot(x - bx, (y - by) * 1.5) / r; c = put(c, C('ffeaf6'), np.clip(np.exp(-((q - .84) / .22) ** 2) * .75 + .12 * (q < .9), 0, 1) * (d > 8)); c = put(c, C('ffffff'), np.clip((.32 - np.hypot(x - bx + r * .34, (y - by) * 1.5 + r * .40) / r) * r * 1.4, 0, 1) * (d > 8))
    for i in range(46): bx, by, r = rs.uniform(40, W - 40), rs.uniform(60, 520), rs.uniform(.7, 1.6); c = put(c, C('fff0b0'), np.exp(-((x - bx) ** 2 + (y - by) ** 2) / (2 * r * r)) * rs.uniform(.4, .95))      # gold dust, as in the jar
    a = np.maximum(np.maximum(mix(np.float32(.60), np.float32(.94), smooth(t, .16, .72)), rim * .9), np.clip(s * 1.2, 0, 1)); return np.dstack([np.clip(c, 0, 1), m * a])


# ================================================================ the owner's jar tipped over, and with less and less in it
JAR_K, JAR_AT = 200 / 257.5, (128, 159)          # beside a jar 200 units high; the middle of its belly, about which it turns
_JAR = []
def jar_parts():
    """The owner's jar (nectar-jar.png), its inside, and that inside empty, the glass's own colour, and full of nectar all through."""
    if _JAR: return _JAR
    a = read(DEC + 'nectar-jar.png'); H, W = a.shape[:2]; x, y = grid(W, H); rgb = a[..., :3]
    pink = ((rgb[..., 0] - rgb[..., 1] > .22) & (rgb[..., 0] > .72) & (y > 196) & (y < 486)).astype(np.uint8); pink = cv2.morphologyEx(pink, cv2.MORPH_OPEN, np.ones((5, 5), np.uint8)); cs, _ = cv2.findContours(pink, cv2.RETR_EXTERNAL, cv2.CHAIN_APPROX_NONE); fill = np.zeros((H, W), np.uint8); cv2.drawContours(fill, [cv2.convexHull(max(cs, key=cv2.contourArea))], -1, 1, -1)
    e = ((x - 256) / 230) ** 2 + ((y - 318) / 168) ** 2; up = np.clip((1 - np.sqrt(e)) * 160 + .5, 0, 1) * (y < 300); inside = blur(np.maximum(fill.astype(np.float32), up), .8)
    light = cv2.morphologyEx(rgb[..., 1].astype(np.float32), cv2.MORPH_OPEN, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (23, 23))); light = smooth(blur(light, 2), .40, .92); d = np.clip(np.sqrt(e), 0, 1); v = np.clip((y - 140) / 340, 0, 1)
    glass = ramp(v, (0, C('a9a6f4')), (.45, C('b9b0f6')), (.8, C('cdb6f5')), (1, C('dcc4f7'))); glass = put(glass, C('8b83e6'), smooth(d, .72, 1.0) * .55); glass = put(glass, C('f4ecff'), np.exp(-(((x - 300) / 120) ** 2 + ((y - 300) / 110) ** 2)) * .35); glass = put(glass, C('ffffff'), light * (y > 196)); keep = smooth(y, 172, 190)[..., None]; glass = rgb * (1 - keep) + glass * keep
    wine = ramp(v, (0, C('ff4cb2')), (.30, C('fb1b9b')), (.55, C('f40f90')), (1, C('ff6cba'))); wine = put(wine, C('ffffff'), light * .85); own = (blur(fill.astype(np.float32), 3) * smooth(y, 262, 312))[..., None]; wine = wine * (1 - own) + rgb * own
    _JAR.extend((a, inside, glass, wine)); return _JAR


def jar_with(at, turn):
    """The jar with its nectar's surface lying level when it is turned by turn degrees, that surface at px (of his picture) under its belly's middle. It is kept as it stands: the game turns it."""
    a, inside, glass, wine = jar_parts(); H, W = a.shape[:2]; x, y = grid(W, H); r = math.radians(turn); q = math.sin(r) * (x - 256) + math.cos(r) * (y - 318); p = math.cos(r) * (x - 256) - math.sin(r) * (y - 318); bend = 11 * np.sqrt(np.clip(1 - (p / 235) ** 2, 0, 1)); under, top = np.clip(q - at - bend + .5, 0, 1), np.clip(q - at + bend + .5, 0, 1)
    c = put(glass, C('ff74c6'), top * .95); c = c * (1 - under[..., None]) + wine * under[..., None]; line = np.exp(-((q - at - bend) / 2.2) ** 2) + .7 * np.exp(-((q - at + bend) / 2.0) ** 2); c = put(c, C('ffd6ef'), np.clip(line, 0, 1) * .85); out = a.copy(); m = inside[..., None]; out[..., :3] = a[..., :3] * (1 - m) + c * m; return half(np.pad(out, ((0, 1), (0, 0), (0, 0))))


for _n, _at, _turn in (('jar-tipped', -34, 112), ('jar-pouring', 66, 112), ('jar-righting', 84, 58), ('jar-low', 84, 0)): CELLS[_n] = ((lambda at, turn: lambda: jar_with(at, turn))(_at, _turn), JAR_K, *JAR_AT)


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
    """The nectar turning as it runs out, from above (drawn squashed): open arcs of light and honey sweeping round, thin at both ends. No eye: its middle is empty, and no arc closes."""
    N = 384; x, y = grid(N, N); x, y = x - N / 2, y - N / 2; r = np.hypot(x, y) / (N / 2); th = np.degrees(np.arctan2(y, x)); o = np.zeros((N, N, 4), np.float32)
    for start, span, r0, r1, w, col, a in ((0, 118, .50, .80, .040, 'fff3f8', .90), (128, 104, .44, .86, .034, 'ffe3a0', .85), (246, 96, .52, .74, .036, 'fff3f8', .85), (40, 80, .70, .93, .022, 'ffd98a', .75), (176, 84, .64, .92, .024, 'fff3f8', .70), (292, 70, .72, .94, .020, 'ffe9b8', .70)):
        u = ((th - start) % 360) / span; on = np.clip(np.sin(np.clip(u, 0, 1) * math.pi), 0, 1); o = over(o, layer(C(col), np.exp(-((r - (r0 + (r1 - r0) * u)) / (w * (.35 + .65 * on))) ** 2) * smooth(on, 0, .45) * (u < 1) * a))
    return o


def clear(m, thick, gold=.70):
    """The same clear nectar in the shape of the mask m, for what is thrown up: deep raspberry with a thin bright rim, a touch of gold in its shade, a small white light."""
    d = cv2.distanceTransform((m > .5).astype(np.uint8), cv2.DIST_L2, 5); a = np.clip(1 - d / thick, 0, 1); h = blur(np.sqrt(np.clip(1 - a ** 2, 0, 1)) * thick, .8 + thick * .08); nx, ny, nz = normals(h); lam = nx * -.45 + ny * -.62 + nz * .64
    c = ramp(a, (0, C('ff57ac')), (.45, C('f02a8c')), (.85, C('d8147a')), (1, C('ff86c4'))); c = put(c, C('ffcf74'), np.clip(nx * .5 + ny * .7, 0, 1) ** 2 * gold); c = c * np.clip(.93 + .10 * lam, 0, 1.03)[..., None]; c = put(c, C('ff9fd2'), smooth(lam, .72, 1.0) * .45)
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
    """A low crown of nectar thrown up round the stream's foot: short pointed tongues leaning out, a drop leaving each tip; its anchor its foot."""
    W, H = 300, 130; x, y = grid(W, H); L = []; tips = ((22, 74, 7), (62, 40, 9), (108, 20, 9), (152, 34, 8), (194, 16, 9), (240, 44, 9), (280, 78, 7)); f = np.full((H, W), 1e9, np.float32)
    for i, (tx, ty, r) in enumerate(tips):
        bx = 150 + (tx - 150) * .62; by = 104 - 6 * (1 - abs(tx - 150) / 130)
        for t in np.linspace(0, 1, 16): L.append((bx + (tx - bx) * t ** 1.25, by + (ty - by) * (1 - (1 - t) ** 1.5), max(1.2, r * (1.75 - 1.62 * t))))
    for a in np.linspace(0, math.pi, 17): L.append((150 + 86 * math.cos(a), 103 + 5 * math.sin(a), 9))
    m = discs(W, H, L, 13)
    for tx, ty, r in ((14, 48, 4), (54, 14, 5), (150, 9, 4.5), (246, 18, 5), (290, 52, 4)): m = np.maximum(m, np.clip(r - np.hypot(x - tx, y - ty) + .5, 0, 1))
    m = np.clip((blur(m, .9) - .5) * 2.2 + .5, 0, 1); g = clear(m, 13, 0); v = smooth(y, 34, 104); g[..., :3] = put(g[..., :3], C('ff7dbb'), v * .80); g[..., 3] *= 1 - smooth(y, 74, 110); return g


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


@cell(1.15, ax=300, ay=75)
def ribbon():
    """The ribbon's front, for the live words: gently swelling, its ends turning back."""
    W, H = 600, 150; x, y = grid(W + 10, H + 18); u = (x - W / 2) / (W / 2);          # the cell a little larger than the ribbon: its shade runs out in it
    lift = 9 * (1 - u * u); Y = y - 18 + lift - 4; h = 112; m = np.clip(np.minimum(Y, h - Y) + .5, 0, 1) * np.clip(np.minimum(x - 14, W - 14 - x) + .5, 0, 1); bend = .16 * np.cos(u * 1.9) - .30 * smooth(np.abs(u), .80, .97) + .10 * np.exp(-((u + .46) / .12) ** 2)
    a = satin(x, Y, W, h, m, bend); sh = blur(shift(m, 2, 9), 7) * .42; return over(layer(C('4a0a34'), sh), a)


def tail_(side):
    """A tail of the ribbon, coming out from behind the front's end and away, its end cut in a swallow's tail; its anchor where it is held."""
    W, H = 236, 160; x, y = grid(W, H + 18); X = x if side > 0 else W - x; wave = 8 * np.sin(X / 46 + .3) + X * .045; Y = y - 26 - wave; h = 108; cut = 196 - 40 * (1 - np.abs(Y - h / 2) / (h / 2)); m = np.clip(np.minimum(Y, h - Y) + .5, 0, 1) * np.clip(cut - X + .5, 0, 1) * np.clip(X - 8, 0, 1)
    a = satin(X, Y, W, h, m, .13 * np.cos(X / 46 + .3 + math.pi) - .02, 3, .90); a[..., :3] = put(a[..., :3], BERRY[0] * .55, (1 - smooth(X, 14, 74)) * .78); sh = blur(shift(m, 2, 8), 6) * .36; return over(layer(C('4a0a34'), sh), a)


@cell(1.15, ax=20, ay=82)
def tail_right(): return tail_(1)
@cell(1.15, ax=216, ay=82)
def tail_left(): return tail_(-1)


# ================================================================ the ingredients far down in the nectar: soft, its colour over them
KINDS = ('hibiscus', 'blueberries', 'lemon', 'honeycomb', 'mint', 'raspberry', 'lavender', 'daisy', 'coconut', 'ginger', 'pomegranate', 'vanilla')
def far(k):
    a = read(DEC + 'nectar-ingredient-%s.png' % k); pm = np.dstack([a[..., :3] * a[..., 3:], a[..., 3:]]); pm = cv2.resize(pm, (104, 104), interpolation=cv2.INTER_AREA); q = np.zeros((120, 120, 4), np.float32); q[8:112, 8:112] = pm; q = blur(q, 2.0); al = np.clip(q[..., 3:], 1e-5, 1); c = np.clip(q[..., :3] / al, 0, 1)
    l = c @ np.float32([.35, .5, .15]); w = ramp(np.clip(l * 1.05, 0, 1), (0, C("b01c66")), (.45, C("e24a8a")), (1, C("ffc0b6"))); own = {'lemon': .86, 'ginger': .80, 'coconut': .72, 'pomegranate': .60}.get(k, .42); c = c * mix(C('ffd0c8'), np.float32(1), own); return np.dstack([np.clip(w * (1 - own) + c * own, 0, 1), q[..., 3] * .88])          # what is pale or round keeps its own colour: tinted by the nectar it would be the colour of skin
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


WRAP = {'foam': 'x', 'edge': 'x', 'band': 'x', 'caustic': 'x'}          # these repeat: two px of their other side stand beside them in the sheet
SHEETS = (('nectar-passage-sign.png', 1100, ('medal', 'ribbon', 'tail-left', 'tail-right')), ('nectar-passage.png', 1024, None))


def fl(v): return ('%.3f' % v).rstrip('0').rstrip('.')


def code(sizes, table):
    """The kit's file: every cell's box, its anchor in it and how many page units one of its px is."""
    (sw, sh), (w, h) = sizes; lines = ['// Written by tools/bloom-nectar/passage_sheets.py with Decor/nectar-passage*.png and .jpg; do not edit by hand.', 'namespace Bloomlings.Client.UI.Design', '{',
        '    /// <summary>', "    /// The pictures of Bloom's Nectar's passage between recipes in their own pixels (<see cref=\"BloomNectarPassage\"/>): the sheet's cells",
        '    /// (<c>Decor/nectar-passage.png</c>), the floating sign (<c>Decor/nectar-passage-sign.png</c>) and the nectar under its surface',
        '    /// (<c>Decor/nectar-passage-body.jpg</c>, opaque, <see cref="BodyScale"/> page units a pixel, its first row the surface).', '    /// </summary>', '    public static class BloomNectarPassageSheet', '    {',
        '        public const int Width = %d, Height = %d, SignWidth = %d, SignHeight = %d, BodyWidth = %d, BodyHeight = %d;' % (w, h, sw, sh, BODY_W, BODY_H), '', '        public const float BodyScale = %sf;' % fl(BODY_K), '',
        "        /// <summary>The sign's outer radius (page units).</summary>", '        public const float SignRadius = %sf;' % fl(RING_OUT * MEDAL_K), '']
    for n, (sign, x, y, cw, ch, ax, ay, k) in sorted(table.items()):
        if n.startswith('far-'): continue
        lines.append('        public static readonly NectarCell %s = new NectarCell(new Box(%df, %df, %df, %df), %sf, %sf, %sf%s);' % (''.join(q.capitalize() for q in n.split('-')), x, y, x + cw, y + ch, fl(ax), fl(ay), fl(k), ', sign: true' if sign else ''))
    lines += ['', '        /// <summary>The twelve ingredients far down in the nectar, in <see cref="Meta.MiniGames.NectarIngredient"/>\'s order.</summary>', '        public static readonly NectarCell[] Far =', '        {']
    for k in KINDS: _, x, y, cw, ch, ax, ay, s = table['far-' + k]; lines.append('            new NectarCell(new Box(%df, %df, %df, %df), %sf, %sf, %sf),' % (x, y, x + cw, y + ch, fl(ax), fl(ay), fl(s)))
    return '\n'.join(lines + ['        };', '    }', '}', ''])


def clean(name):
    """What turns or runs out on the surface is open and light: nothing dark in it, nothing in its middle, no arc that closes to a rim (the owner's word of 2026-12-23 on the garden's hole)."""
    c = CELLS[name][0](); n = c.shape[0]; x, y = grid(n, n); r = np.hypot(x - n / 2, y - n / 2) / (n / 2); th = np.degrees(np.arctan2(y - n / 2, x - n / 2)); seen = c[..., 3] > .1
    assert c[..., :3].max(2)[seen].min() > .9 and c[..., :3].mean(2)[seen].min() > .7, name + ' has something dark in it'
    assert not seen[r < .30].any(), name + ' has an eye'
    for band in np.arange(.4, .95, .05): on = seen & (np.abs(r - band) < .03); assert len(np.unique((th[on] // 10).astype(int))) < 27, name + ' closes to a rim at %.2f' % band


def main():
    clean('whirl')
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
