"""Sprig's Garden's digging pictures (the owner's word of 2026-12-22: "a small animation of digging a bed with the trowel, so it is
nicer to look at"), cut and shaded from the owner's soil tile and the soil of his frame, never drawn by hand; the motion is
SprigGardenDig in the kit.

One sheet, client/Assets/Bloomlings/Art/Decor/Resources/Decor/garden-dig.png, its cells written to the kit's
SprigGardenDigSheet.cs. A bed's cells are the tile's own 256 x 253, so each lies on its bed exactly as the tile does:

  pit 1-3   the hole a dug bed leaves: the tile's own rim in its place, a little darker, a ragged edge lit from above, the far wall,
            the floor of the frame's soil in the walls' shade, three crumbs on it;
  cracks    what runs through the crust as the blade goes in;
  flat      the piece the blade lifts, as it lies in the bed (the crust past the slit), and corner a, b, the two bits left behind it;
  clod      the same piece in the air: rounder, darker round its edge (no light of its own, so it may turn), and under, its dark
            earth below, seen as its thickness;
  crumb 1-6 small angular bits of the crust and of the dark earth;
  trowel shade  the trowel's own shadow on the beds;
  shade, light, dust  three soft blobs: a shadow on the ground, the light on a clod, a puff; and a glint, a small star.

Usage: python3 -I tools/sprig-garden/dig_sheet.py
"""
import hashlib, math, os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
DECOR = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor')
KIT = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'UI', 'Design', 'SprigGardenDigSheet.cs')
N, TH = 256, 253                 # a bed's canvas (a square; the tile fills its top 253 rows)
MARGIN = 4                       # clear pixels round every cell
# The slit the blade cuts, from the canvas' middle (px), and the way up the handle there (written to the kit too).
SLIT, HANDLE = (27.0, -33.0), (0.513, -0.858)
YY, XX = np.mgrid[0:N, 0:N].astype(np.float64)
X, Y = XX + .5 - N / 2, YY + .5 - TH / 2


def blur(a, r):
    return np.asarray(Image.fromarray(np.uint8(np.clip(a, 0, 1) * 255)).filter(ImageFilter.GaussianBlur(r)), float) / 255


def noise(seed, cell):
    n = N // cell + 3
    r = np.random.RandomState(seed).rand(n, n).astype(np.float32)
    return np.asarray(Image.fromarray(r).resize((n * cell, n * cell), Image.BICUBIC), float)[:N, :N] * 2 - 1


def shift(a, dx, dy):
    o = np.zeros_like(a)
    h, w = a.shape[:2]
    o[max(0, dy):h + min(0, dy), max(0, dx):w + min(0, dx)] = a[max(0, -dy):h + min(0, -dy), max(0, -dx):w + min(0, -dx)]
    return o


def soft(d, w=1.1):
    """A signed distance (px, inside positive) as an antialiased mask."""
    return np.clip(d / w + .5, 0, 1)


def picture(rgb, a):
    return np.uint8(np.round(np.clip(np.dstack([rgb, a]), 0, 1) * 255))


def over(dst, src, x, y):
    """src (RGBA bytes) laid on dst (RGBA bytes) with its top left corner at (x, y)."""
    im = Image.fromarray(dst, 'RGBA')
    im.alpha_composite(Image.fromarray(src, 'RGBA'), (x, y))
    return np.asarray(im).copy()


tile = Image.new('RGBA', (N, N))
tile.paste(Image.open(os.path.join(DECOR, 'garden-tile.png')).convert('RGBA'))
TILE = np.asarray(tile, float) / 255
T, TA = TILE[..., :3], TILE[..., 3]
frame = Image.open(os.path.join(DECOR, 'garden-frame.png')).convert('RGB').crop((160, 166, 160 + 2 * N, 166 + 2 * N))
SOIL = np.asarray(frame.resize((N, N), Image.LANCZOS), float) / 255


def plain():
    """The crust without its big pebbles: its quiet middle mirrored over the whole square."""
    a = T[112:182, 108:186]
    a = np.concatenate([a, a[:, ::-1]], 1)
    a = np.concatenate([a, a[::-1]], 0)
    a = np.concatenate([a, a], 0)
    a = np.concatenate([a, a], 1)
    return a[:N, :N].copy()


PLAIN = plain()
EARTH = PLAIN * .62 + SOIL * .34         # the damp earth under the crust


def height(m, r):
    """How far inside a mask a pixel lies, 0 at its edge to 1 in its middle, as a soft dome."""
    h = .45 * blur(m, r * .55) + .55 * blur(m, r * 1.5)
    return np.clip((h - .42) / .58, 0, 1) ** .6


def polygon(points, size, q=4):
    im = Image.new('L', (size * q, size * q))
    ImageDraw.Draw(im).polygon([(x * q, y * q) for x, y in points], fill=255)
    return np.asarray(im.resize((size, size), Image.BOX), float) / 255


def crumb(seed, r, dark, size=64):
    """A small angular bit, lit from above and shaded under: it comes to rest upright or turns too fast to tell."""
    rs = np.random.RandomState(seed)
    k = 8
    an = np.sort((np.arange(k) + rs.uniform(-.36, .36, k)) * 2 * math.pi / k)
    ra = r * (1 + rs.uniform(-.17, .13, k))
    m = polygon([(size / 2 + math.cos(a) * q, size / 2 + math.sin(a) * q * .84) for a, q in zip(an, ra)], size)
    m = np.clip((blur(m, 1.6) - .5) * 2.6 + .5, 0, 1)
    ox, oy = rs.randint(20, 150), rs.randint(20, 150)
    # The owner's own pebble relief, brought out on a bit this small.
    src = (EARTH * .98 if dark else T * 1.02)[oy:oy + size, ox:ox + size]
    grain = PLAIN[oy % 120:oy % 120 + size, ox % 120:ox % 120 + size].mean(2)
    src = src * (1 + 1.5 * (grain - grain.mean()))[..., None]
    b = blur(m, r * .22)
    gy, gx = np.gradient(b)
    l = np.clip((gx * .45 + gy * .9) * r * .62, -1, 1)
    # Two flat facets, so it reads as a broken bit and never as a ball.
    a = rs.uniform(-.5, .5)
    yy, xx = np.mgrid[0:size, 0:size] - size / 2 + .5
    facet = np.where((xx * math.sin(a) + yy * math.cos(a)) + 2.5 * np.sin(xx * .33 + seed) < -r * .06, 1.13, .86)
    facet = np.asarray(Image.fromarray(np.uint8(facet * 100)).filter(ImageFilter.GaussianBlur(.9)), float) / 100
    rgb = src * facet[..., None] * (1 + .42 * l)[..., None] + np.array([1, .62, .30]) * (np.clip(l, 0, 1) * .16)[..., None]
    rgb = rgb * (.66 + .34 * np.clip(height(m, r * .3) * 1.5, 0, 1))[..., None]
    return picture(rgb, m)


CRUMBS = [crumb(61, 24, False), crumb(72, 22, True), crumb(63, 25, False), crumb(74, 23, True), crumb(95, 21, False), crumb(76, 25, True)]


def lay(dst, k, x, y, size, turn):
    """Crumb k on a bed's picture, its middle at (x, y) from the canvas' middle, size px wide."""
    im = Image.fromarray(CRUMBS[k], 'RGBA').rotate(-turn, Image.BICUBIC, expand=True)
    s = size / 48
    im = im.resize((max(1, round(im.width * s)), max(1, round(im.height * s))), Image.LANCZOS)
    a = np.asarray(im.getchannel('A'), float) / 255
    sh = Image.fromarray(picture(np.zeros(a.shape + (3,)) + np.array([.16, .05, .01]), blur(a, max(1., size * .07)) * .55), 'RGBA')
    px, py = int(round(N / 2 + x - im.width / 2)), int(round(TH / 2 + y - im.height / 2))
    return over(over(dst, np.asarray(sh), px, py + max(1, int(size * .10))), np.asarray(im), px, py)


def hole_distance(seed):
    n = noise(seed, 38) * 4 + noise(seed + 1, 17) * 3 + noise(seed + 2, 9) * .8
    u, v = X / (N / 2), Y / (TH / 2)
    r = (np.abs(u) ** 4.2 + np.abs(v) ** 4.2) ** (1 / 4.2)
    return (.862 - r) * N / 2 + n


def pit(seed, crumbs):
    hole = soft(hole_distance(seed))
    wall = np.clip(hole - shift(hole, 0, 20), 0, 1)                      # the far wall, seen under the far edge
    depth = blur(1 - shift(hole, 2, 26), 13)
    floor = SOIL * .70 * (1 - .52 * np.clip(depth * 1.5, 0, 1))[..., None]
    floor = floor * (1 - .30 * np.clip(blur(1 - hole, 9) * 1.6, 0, 1))[..., None]      # the near and side walls' shade
    floor = floor * (1 + .20 * np.clip(Y / (TH * .4), 0, 1))[..., None]
    lumps = blur(np.clip(noise(seed + 5, 22), 0, 1), 3)
    floor = floor * (1 + .16 * (lumps - .25))[..., None]
    side = PLAIN * .44 + np.array([.02, 0, 0])
    inside = floor * (1 - wall[..., None]) + side * wall[..., None]
    rim = T * .93
    gy, gx = np.gradient(blur(hole, 3.2))
    l = np.clip((gx * .3 + gy * .9) * 8, -1, 1)
    rim = rim * (1 - .30 * np.clip(l, 0, 1))[..., None] + np.array([1, .62, .28]) * np.clip(-l, 0, 1)[..., None] * .34
    out = picture(inside * hole[..., None] + rim * (1 - hole[..., None]), TA)
    for c in crumbs:
        out = lay(out, *c)
    return out


# (crumb, x, y, size, turn): in the floor's near corners, none on the rim: a gem at rest covers them whole.
PITS = [pit(11, [(1, -62, 74, 26, 10), (3, -38, 84, 17, 60), (5, 66, 78, 21, -20)]),
        pit(47, [(5, 60, 72, 27, 0), (1, 34, 84, 16, 30), (3, -70, 80, 19, 80)]),
        pit(83, [(3, -20, 80, 25, 0), (1, -72, 66, 18, 40), (5, 72, 82, 18, 20)])]

# The three holes' common part, a little inside them: the crust that breaks loose, and the slit across it.
LOOSE = np.minimum(np.minimum(hole_distance(11), hole_distance(47)), hole_distance(83)) - 2.5 + noise(5, 13) * 1.6
ALONG = (X - SLIT[0]) * -HANDLE[1] + (Y - SLIT[1]) * HANDLE[0]           # along the slit, to the right
PAST = (X - SLIT[0]) * HANDLE[0] + (Y - SLIT[1]) * HANDLE[1] + noise(6, 26) * 5 + noise(7, 11) * 2.6     # toward the handle


def clod():
    """The piece the blade lifts: flat in the bed, rounder in the air, and its dark earth under it."""
    lying = soft(np.minimum(LOOSE, -PAST))
    # In the air its corners break off: rounder, but a broken lump, not a ball.
    r = np.hypot((X + 14) / 1.04, (Y - 22) / .92)
    ball = 101 - r + noise(21, 34) * 9 + noise(22, 15) * 4
    air = soft(np.minimum(np.minimum(LOOSE - 1, -PAST - 1), ball))
    air = np.clip((blur(air, 2.2) - .5) * 2.4 + .5, 0, 1)
    h = height(air, 13)
    rgb = (T * .66 + EARTH * .40) * (.52 + .60 * h)[..., None]
    grain = PLAIN.mean(2)
    under = EARTH * .50 * (1 + 1.4 * (grain - grain.mean()))[..., None] * (.72 + .4 * height(air, 8))[..., None]
    return picture(T, lying * TA), picture(rgb, air), picture(under, air)


FLAT, CLOD, UNDER = clod()
CORNER_A = picture(T, soft(np.minimum(np.minimum(LOOSE, PAST), -ALONG + noise(8, 14) * 5)) * TA)
CORNER_B = picture(T, soft(np.minimum(np.minimum(LOOSE, PAST), ALONG - noise(8, 14) * 5)) * TA)


def cracks():
    """Jagged cracks from the slit into the crust, tapering, a hair of light under each."""
    q = 4
    im = Image.new('L', (N * q, N * q))
    d = ImageDraw.Draw(im)
    rs = np.random.RandomState(9)
    cx, cy = N / 2 + SLIT[0], TH / 2 + SLIT[1]

    def line(x, y, deg, length, wide, steps, bend=.62):
        a = math.radians(deg)
        for i in range(steps):
            b = a + rs.uniform(-bend, bend)
            nx, ny = x + math.cos(b) * length / steps, y + math.sin(b) * length / steps
            w = wide * (1 - i / steps) ** .8 + 1.1
            e = wide * (1 - (i + 1) / steps) ** .8 + 1.1
            px, py = -math.sin(b), math.cos(b)
            d.polygon([((x + px * w / 2) * q, (y + py * w / 2) * q), ((nx + px * e / 2) * q, (ny + py * e / 2) * q),
                       ((nx - px * e / 2) * q, (ny - py * e / 2) * q), ((x - px * w / 2) * q, (y - py * w / 2) * q)], fill=255)
            d.ellipse([(nx - e / 2) * q, (ny - e / 2) * q, (nx + e / 2) * q, (ny + e / 2) * q], fill=255)
            x, y = nx, ny

    vx, vy = -HANDLE[1], HANDLE[0]
    deg = math.degrees(math.atan2(vy, vx))
    # The slit itself, both ways, then the cracks off it.
    line(cx, cy, deg, 78, 7, 6, .22)
    line(cx, cy, deg + 180, 104, 7, 7, .22)
    for t, turn, length, wide in ((-56, 104, 92, 5.5), (-18, 122, 124, 6), (22, 86, 108, 5.5), (50, 58, 70, 4)):
        line(cx + vx * t, cy + vy * t, deg + turn, length, wide, 7)
    m = np.asarray(im.resize((N, N), Image.BOX), float) / 255 * TA
    lit = np.clip(shift(m, 1, 2) - m, 0, 1) * .55
    a = m + lit * (1 - m)
    rgb = (np.array([.27, .10, .035]) * m[..., None] + np.array([1, .66, .36]) * (lit * (1 - m))[..., None]) / np.maximum(a, 1e-4)[..., None]
    return picture(rgb, a * .92)


def blob(rgb, a, size=96):
    y, x = np.mgrid[0:size, 0:size] - (size - 1) / 2
    d = np.clip(1 - np.hypot(x, y) / (size / 2 - .5), 0, 1)
    d = d * d * (3 - 2 * d)
    return picture(np.ones((size, size, 3)) * np.array(rgb) / 255, d * a)


def trowel_shade():
    """The trowel's shadow on the beds: its silhouette, softened, as large as the trowel's own picture."""
    im = Image.open(os.path.join(DECOR, 'garden-shovel.png')).convert('RGBA')
    a = Image.new('L', (N, TH))
    a.paste(im.getchannel('A').resize((N, TH), Image.LANCZOS))
    m = np.zeros((N, N))
    m[:TH] = np.asarray(a.filter(ImageFilter.GaussianBlur(3.5)), float) / 255
    return picture(np.zeros((N, N, 3)) + np.array([60, 40, 20]) / 255, m)


def glint(size=64):
    """A small four-pointed star."""
    pts = []
    for i in range(8):
        a, r = i * math.pi / 4, (size / 2 - 2) * (1 if i % 2 == 0 else .27)
        pts.append((size / 2 + math.sin(a) * r, size / 2 - math.cos(a) * r))
    return picture(np.ones((size, size, 3)) * np.array([255, 251, 240]) / 255, polygon(pts, size))


CELLS = [('Pit1', PITS[0]), ('Pit2', PITS[1]), ('Pit3', PITS[2]), ('Cracks', cracks()),
         ('Flat', FLAT), ('Clod', CLOD), ('Under', UNDER), ('CornerA', CORNER_A), ('CornerB', CORNER_B), ('TrowelShade', trowel_shade()),
         ('Shade', blob((70, 20, 0), .66)), ('Light', blob((255, 176, 104), .42)), ('Dust', blob((240, 172, 112), .60))] \
    + [('Crumb%d' % (i + 1), c) for i, c in enumerate(CRUMBS)] + [('Glint', glint())]


def sheet():
    """The cells packed in rows, five beds to a row."""
    width = 5 * (N + 2 * MARGIN)
    x = y = row = 0
    boxes = {}
    placed = []
    for name, p in CELLS:
        h = TH if p.shape[0] == N else p.shape[0]
        p = p[:h]
        if x + p.shape[1] + 2 * MARGIN > width:
            x, y, row = 0, y + row, 0
        boxes[name] = (x + MARGIN, y + MARGIN, p.shape[1], h)
        placed.append((p, x + MARGIN, y + MARGIN))
        x += p.shape[1] + 2 * MARGIN
        row = max(row, h + 2 * MARGIN)
    out = np.zeros((y + row, width, 4), np.uint8)
    for p, px, py in placed:
        out[py:py + p.shape[0], px:px + p.shape[1]] = p
    return out, boxes


def code(boxes, size):
    lines = ['// Written by tools/sprig-garden/dig_sheet.py from the cells of Decor/garden-dig.png; do not edit by hand.',
             'namespace Bloomlings.Client.UI.Design', '{',
             '    /// <summary>The cells of Sprig\'s Garden\'s digging sheet (<c>Decor/garden-dig.png</c>), in its own pixels.</summary>',
             '    public static class SprigGardenDigSheet', '    {',
             '        public const int Width = %d, Height = %d;' % size, '']
    for name, (x, y, w, h) in boxes.items():
        lines.append('        public static readonly Box %s = new Box(%df, %df, %df, %df);' % (name, x, y, x + w, y + h))
    lines += ['', '        /// <summary>The slit the blade cuts, from a bed\'s middle (beds), and the way up the handle there: the piece\'s upper edge lies along it.</summary>',
              '        public const float SlitX = %df / %df, SlitY = %df / %df, HandleX = %.3ff, HandleY = %.3ff;' % (SLIT[0], N, SLIT[1], N, HANDLE[0], HANDLE[1])]
    lines += ['', '        public static readonly Box[] Pits = { Pit1, Pit2, Pit3 };', '',
              '        public static readonly Box[] Crumbs = { Crumb1, Crumb2, Crumb3, Crumb4, Crumb5, Crumb6 };', '    }', '}', '']
    return '\n'.join(lines)


def main():
    out, boxes = sheet()
    path = os.path.join(DECOR, 'garden-dig.png')
    Image.fromarray(out, 'RGBA').save(path, optimize=True)
    with open(KIT, 'w', encoding='utf-8', newline='\n') as f:
        f.write(code(boxes, (out.shape[1], out.shape[0])))
    print('garden-dig.png', out.shape[1], 'x', out.shape[0], os.path.getsize(path), 'bytes')
    for src in ('garden-tile.png', 'garden-frame.png', 'garden-shovel.png'):
        print('  from', src, hashlib.sha256(open(os.path.join(DECOR, src), 'rb').read()).hexdigest())
    print('  output', hashlib.sha256(open(path, 'rb').read()).hexdigest())


if __name__ == '__main__':
    main()
