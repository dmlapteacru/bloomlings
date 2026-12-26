"""Egg Trail's map: 1080 x 9600, painted ground with the props standing on it, cut into four tiles; and the prints' places along its trail.

    python3 tools/egg-trail/map.py <props dir> <out dir> [--write]      map.png and trail.json; --write also the game's four JPEGs; --draft keeps the painted ground
of the last run and passes over props not made yet

The ground (sky, hills, grass, brooks, trail) is painted here from noise; everything that stands on it is a prop of props_*.py rendered by
tools/artkit/shelf.py, placed by layout.py, far ones first, each with the shadow of its own outline. `trail.json`: for each stretch between two
stops the prints a walker leaves, left and right in turn, none on a landing or under what stands over the trail."""
import json, math, os, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
from scipy import ndimage as nd
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(HERE, '..', 'artkit')]
from layout import *
from shelf import shade
PROPS, OUT = sys.argv[1], sys.argv[2]; TABLE = json.load(open(os.path.join(PROPS, 'shelf.json'))); os.makedirs(OUT, exist_ok=True)
rng = np.random.default_rng(7); yy, xx = np.mgrid[0:H, 0:W].astype(np.float32); Y = lambda up: H - up
hexa = lambda s: np.array([int(s[i:i + 2], 16) for i in (1, 3, 5)], np.float32)
def noise(cell, seed): r = np.random.default_rng(seed); g = r.random((H // cell + 3, W // cell + 3)).astype(np.float32); return nd.zoom(g, cell, order=3)[:H, :W] - .5
def mix(a, b, t): return a + (b - a) * t[..., None]


def ground():
    """The sky and the hills, each lit on its crest, falling into its own shade before the next one."""
    img = np.zeros((H, W, 3), np.float32); t = np.clip(yy / SKY, 0, 1); img[:] = mix(np.broadcast_to(hexa('#4FB9F7'), img.shape), np.broadcast_to(hexa('#E9F8FF'), img.shape), t ** 1.2)
    crests = [(545, 44, 860, .4, '#A5DE8A', '#7CC868'), (612, 26, 520, 2.1, '#B7E573', '#83CB4C')]; y = 705
    while y < H + 300: crests.append((y, 26 + 16 * rng.random(), 620 + 500 * rng.random(), rng.random() * 6.28, None, None)); y += 430 + 120 * rng.random()
    land = np.zeros((H, W), np.float32)
    for i, (y0, a, wl, ph, top, bot) in enumerate(crests):
        d = yy - (y0 + a * np.sin(xx / wl * 6.283 + ph) + a * .4 * np.sin(xx / wl * 13.1 + ph * 2.1)); k = i % 3; tc, bc = hexa(top or ('#C4EC54', '#B9E84E', '#CBEE60')[k]), hexa(bot or ('#79C62C', '#70BE2B', '#80CA33')[k])
        img = mix(img, mix(np.broadcast_to(tc, img.shape), np.broadcast_to(bc, img.shape), np.clip(d / 520, 0, 1) ** .60), np.clip(d / 2.2, 0, 1)); land = np.maximum(land, np.clip(d / 2.2, 0, 1)); img = mix(img, np.broadcast_to(hexa('#E4F98A'), img.shape), np.clip(1 - np.abs(d - 5) / 6, 0, 1) * .45)
    f = (1 + .12 * noise(90, 1) + .06 * noise(26, 2))[..., None]; return img * (1 + (f - 1) * land[..., None])


def clouds(im):
    for x, y, s in ((190, 150, 1.1), (880, 110, .8), (560, 260, .6), (980, 330, .7), (70, 380, .6)):
        m = Image.new('L', im.size[:1] + (700,), 0); d = ImageDraw.Draw(m)
        for dx, dy, r in ((-95, 14, 40), (-50, -12, 56), (10, -26, 66), (66, -4, 50), (108, 18, 34)): d.ellipse([x + (dx - r) * s, y + (dy - r) * s, x + (dx + r) * s, y + (dy + r) * s], fill=255)
        d.rectangle([x - 135 * s, y + 26 * s, x + 142 * s, y + 80 * s], fill=0); a = np.asarray(m.filter(ImageFilter.GaussianBlur(1.6))).astype(np.float32) / 255; g = np.clip((np.arange(700)[:, None] - (y - 80 * s)) / (110 * s), 0, 1); c = np.dstack([np.full_like(a, 255) - g * 22, np.full_like(a, 255) - g * 8, np.full_like(a, 255), a * 235]).astype(np.uint8); im.alpha_composite(Image.fromarray(c, 'RGBA'))


def spline(P, n=60):
    P = np.array(P, float); P = np.vstack([2 * P[0] - P[1], P, 2 * P[-1] - P[-2]]); out = []
    for i in range(1, len(P) - 2):
        a, b, c, d = P[i - 1:i + 3]; u = np.linspace(0, 1, n, endpoint=False)[:, None]; out.append(.5 * ((2 * b) + (-a + c) * u + (2 * a - 5 * b + 4 * c - d) * u ** 2 + (-a + 3 * b - 3 * c + d) * u ** 3))
    return np.vstack(out + [P[-2:-1]])


def away(P):
    m = Image.new('L', (W, H), 255); ImageDraw.Draw(m).line([tuple(p) for p in P], fill=0, width=1); return nd.distance_transform_edt(np.asarray(m) > 0).astype(np.float32)


class Paper:
    def __init__(self, a): self.im = Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)).convert('RGBA'); self.over = np.zeros((H, W), bool)
    def wash(self, col, al): col = np.broadcast_to(hexa(col) if isinstance(col, str) else col, (H, W, 3)); self.im.alpha_composite(Image.fromarray(np.dstack([np.clip(col, 0, 255), np.clip(al, 0, 1) * 255]).astype(np.uint8), 'RGBA'))
    def lay(self, im, x, y, stands=False):
        x, y = int(round(x)), int(round(y)); sx, sy = max(0, -x), max(0, -y)
        if x + im.width <= 0 or y + im.height <= 0 or x >= W or y >= H: return
        im = im.crop((sx, sy, min(im.width, W - x), min(im.height, H - y)))
        if im.width > 0 and im.height > 0:
            self.im.alpha_composite(im, (x + sx, y + sy))
            if stands: self.over[y + sy:y + sy + im.height, x + sx:x + sx + im.width] |= np.asarray(im.getchannel('A')) > 110


R = 82          # half the trail's width
_made = {}
def prop(name, k=1.0, mirror=False, part=''):
    """A prop's picture at `k` of its size and its foot; mirrored ones are rendered as such (name@m), so their light still comes from the left."""
    n = name + ('@m' if mirror and name + '@m' in TABLE else ''); key = (n, k, part)
    if key not in _made:
        from sheet import fit
        im = Image.open(os.path.join(PROPS, n + (part and '-' + part) + '.png')).convert('RGBA'); g = fit(im, k); _made[key] = (g, TABLE[n]['foot'][0] * g.width / im.width, TABLE[n]['foot'][1] * g.height / im.height)
    return _made[key]


def stand(paper, name, x, up, k=1.0, mirror=False, dark=.34, over=True):
    if name not in TABLE and '--draft' in sys.argv: print('missing:', name); return
    im, fx, fy = prop(name, k, mirror); a = np.asarray(im.getchannel('A')).astype(np.float32) / 255; pad = 40 + int(.42 * im.height); a = np.pad(a, pad)
    if dark: s = shade(a, foot=fy + pad, dark=dark); paper.lay(Image.fromarray(np.dstack([np.full(a.shape, 30), np.full(a.shape, 74), np.full(a.shape, 22), s * 255]).astype(np.uint8), 'RGBA'), x - fx - pad, Y(up) - fy - pad)
    paper.lay(im, x - fx, Y(up) - fy, over)


def fine(paper, strokes, k=3, band=600, high=48):
    """Small painted strokes laid smooth: polygons (points, colour with alpha) in their order, drawn `k` times larger band by band, then brought down."""
    from sheet import fit
    for y0 in range(0, H, band):
        mine = [(p, c) for p, c in strokes if y0 <= max(y for _, y in p) < y0 + band]
        if not mine: continue
        top = y0 - high; im = Image.new('RGBA', (W * k, (band + high) * k)); d = ImageDraw.Draw(im)
        for p, c in mine: d.polygon([(x * k, (y - top) * k) for x, y in p], fill=c)
        paper.lay(fit(im, 1 / k), 0, top)


def tufts(paper, base, r, pts, lo, hi, light=.5):
    """Blades of painted grass in the ground's own tones."""
    out = []
    for x, y in sorted(pts, key=lambda p: p[1]):
        n, s, up = r.integers(3, 6), r.uniform(lo, hi), r.random() < light; q = np.clip(base[int(min(H - 1, max(0, y))), int(min(W - 1, max(0, x)))] * (1.15 if up else .83) + (10 if up else -4), 0, 255)
        for j in range(n): o = (j - (n - 1) / 2) * s * .34; lean = o * .9 + r.uniform(-.15, .15) * s; h = s * r.uniform(.75, 1.15); out.append(([(x + o - s * .13, y), (x + o + s * .13, y), (x + o + lean * .5 + s * .05, y - h * .55), (x + o + lean, y - h), (x + o + lean * .5 - s * .07, y - h * .55)], (int(q[0]), int(q[1]), int(q[2]), 255)))
    fine(paper, out)


def ripples(paper, brook, seed, count=30):
    """Light and deep strokes along the stream, tapering at both ends: the water runs."""
    r = np.random.default_rng(seed); P = spline([(x, Y(u)) for x, u in brook]); L = np.concatenate([[0], np.cumsum(np.hypot(*np.diff(P, axis=0).T))]); out = []
    at = lambda q: np.array([np.interp(q, L, P[:, 0]), np.interp(q, L, P[:, 1])])
    for i in range(count):
        q = (i + r.uniform(.1, .9)) / count * L[-1]; o = r.uniform(-36, 36); n = r.uniform(34, 92); w = r.uniform(2.2, 4.6); bend = r.uniform(-5, 5); lit = r.random() < .62; mid = []
        for t in np.linspace(-.5, .5, 13): a, b = at(q + t * n), at(q + t * n + 3); d = (b - a) / (np.hypot(*(b - a)) + 1e-6); mid.append((a + np.array([-d[1], d[0]]) * (o + bend * (1 - 4 * t * t)), np.array([-d[1], d[0]]), w * math.sqrt(max(0, 1 - 4 * t * t)) / 2))
        out.append(([tuple(m + v * h) for m, v, h in mid] + [tuple(m - v * h) for m, v, h in mid[::-1]], (214, 247, 255, 235) if lit else (17, 128, 208, 150)))
    fine(paper, sorted(out, key=lambda s: s[1][3]))


def painted(trail):
    """The ground with its brooks and its trail, nothing standing on it yet; and how far each place is from the trail's middle."""
    a = ground(); paper = Paper(a); clouds(paper.im); dist = away(trail); base = np.asarray(paper.im.convert('RGB')).astype(np.float32)
    tufts(paper, base, np.random.default_rng(5), [(rng.uniform(0, W), rng.uniform(SKY + 100, H)) for _ in range(4200)], 9, 19)
    for q, b in enumerate(BROOKS):
        d = away(spline([(x, Y(u)) for x, u in b])) + 9 * noise(40, 20 + q)
        paper.wash('#4F8A24', np.clip((84 - d) / 6, 0, 1) * .5); paper.wash('#F7E2A6', np.clip((74 - d) / 3, 0, 1)); paper.wash('#D9B36A', np.clip((63 - d) / 3, 0, 1)); deep = np.clip(1 - d / 58, 0, 1)
        paper.wash(mix(np.broadcast_to(hexa('#7FE3FF'), a.shape), np.broadcast_to(hexa('#1FA3EE'), a.shape), np.clip(deep * 1.5, 0, 1)), np.clip((58 - d) / 3, 0, 1)); paper.wash('#FFFFFF', np.clip(1 - np.abs(d - 53) / 3.2, 0, 1) * .85); ripples(paper, b, 30 + q)
    d = dist + 10 * noise(22, 41) + 5 * noise(9, 42)
    paper.wash('#3F7E17', np.clip((R + 14 - dist - 6 * noise(14, 44)) / 7, 0, 1) * .5); paper.wash('#BE8340', np.clip((R + 3 - d) / 2.5, 0, 1)); paper.wash('#E3AE66', np.clip((R - 3 - d) / 3, 0, 1))
    paper.wash(mix(np.broadcast_to(hexa('#F3CB87'), a.shape), np.broadcast_to(hexa('#FFE7B4'), a.shape), np.clip(1 - dist / R, 0, 1) ** .8) * (1 + .09 * noise(34, 45) + .05 * noise(8, 46))[..., None], np.clip((R - 9 - d) / 3, 0, 1))
    return paper, dist, base


def main():
    trail = spline([(x, Y(u)) for x, u in WAY], 24); kept = os.path.join(OUT, 'ground.png')
    if '--draft' in sys.argv and os.path.exists(kept): paper = Paper(np.zeros((H, W, 3))); paper.im = Image.open(kept).convert('RGBA'); dist = np.load(os.path.join(OUT, 'dist.npy')); base = np.load(os.path.join(OUT, 'grass.npy')).astype(np.float32)
    else: paper, dist, base = painted(trail); paper.im.save(kept, compress_level=1); np.save(os.path.join(OUT, 'dist.npy'), dist); np.save(os.path.join(OUT, 'grass.npy'), base.astype(np.uint8))
    r = np.random.default_rng(6)
    used = []
    for i in range(210):
        j = r.integers(3, len(trail) - 3); t = trail[j + 1] - trail[j - 1]; t /= np.hypot(*t) + 1e-6; o = r.choice([-1, 1]) * r.uniform(34, 60); x, y = trail[j] + np.array([-t[1], t[0]]) * o
        if y < 640 or any(abs(x - p) < 84 and abs(y - q) < 78 for p, q in used) or any(abs(H - y - u) < 150 and abs(x - bx) < 150 for bx, u in BRIDGES): continue
        used.append((x, y)); stand(paper, f'stone-{1 + r.integers(4)}', x, H - y, float(r.uniform(.62, .92)), dark=0, over=False)
    pts = []
    for j in range(1, len(trail) - 1):
        t = trail[j + 1] - trail[j - 1]; t /= np.hypot(*t) + 1e-6
        pts += [(trail[j][0] - t[1] * s * (R + o) + r.uniform(-5, 5), trail[j][1] + t[0] * s * (R + o) + r.uniform(-5, 8)) for s in (-1, 1) for o in r.uniform(-8, 13, 2)]
    tufts(paper, base, r, [p for p in pts if p[1] > 640], 12, 21, .55)
    # what stands, far things first; the landings and the stage among them by their own fronts
    items = [(u, 'thing', (n, x, u, k, m)) for n, x, u, k, m in THINGS] + [(u - 40, 'land', (i, x, u)) for i, (x, u) in enumerate(STOPS[:-1])] + [(u, 'bridge', (x, u)) for x, u in BRIDGES] + [(GATE[1], 'gate', GATE), (STOPS[-1][1] - 170, 'stage', STOPS[-1])]
    for up, kind, q in sorted(items, key=lambda i: -i[0]):
        if kind == 'thing': stand(paper, *q)
        elif kind == 'land': i, x, u = q; stand(paper, 'landing-' + 'ab'[i % 2], x, u, dark=.0)
        elif kind == 'bridge': stand(paper, 'bridge', q[0], q[1], dark=.0, over=False)
        elif kind == 'gate': stand(paper, 'arch', *q)
        else: stand(paper, 'stage', q[0], q[1], dark=.0)
    # flowers in the free grass
    P = []
    def free(x, y, s):
        if not (30 < x < W - 30 and 800 < y < H - 20) or dist[int(y), int(x)] < CLEAR + s * .45 or paper.over[int(max(0, y - 20)):int(y + 14), int(max(0, x - s * .5)):int(x + s * .5)].any(): return False
        if any(abs(x - a) < b + s * .6 and abs(y - c) < (b + s * .6) * .7 for a, c, b in P) or any(abs(y - Y(np.interp(x, [p[0] for p in b], [p[1] for p in b]))) < 105 for b in BROOKS): return False
        P.append((x, y, s * .6)); return True
    small = []
    for _ in range(1500):
        x, y = rng.uniform(20, W - 20), rng.uniform(810, H - 20); k = rng.random(); n = f'posy-{1 + rng.integers(3)}' if k < .30 else f'tuft-{1 + rng.integers(3)}' if k < .52 else f'daisy-{1 + rng.integers(5)}'
        if free(x, y, prop(n)[0].width): small.append((y, n, x))
    for y, n, x in sorted(small): stand(paper, n, x, H - y, float(rng.uniform(.80, 1.02)), dark=.22, over=False)
    paper.im.convert('RGB').save(os.path.join(OUT, 'map.png')); json.dump(dict(prints=prints(trail, paper.over)), open(os.path.join(OUT, 'trail.json'), 'w'))
    if '--write' in sys.argv:
        from sheet import jpeg
        for i in range(4): jpeg(paper.im.crop((0, 2400 * i, W, 2400 * (i + 1))), f'eggtrail-map-{i + 1}', 90)


def prints(trail, over, step=46, wide=15):
    """The paws of each stretch: x, height, turn (degrees clockwise from straight up), left ones -1 and right ones 1 in turn, toes up the trail."""
    T = np.array([(x, H - y) for x, y in trail]); L = np.concatenate([[0], np.cumsum(np.hypot(*np.diff(T, axis=0).T))]); at = [L[int(np.argmin(np.hypot(T[:, 0] - x, T[:, 1] - u)))] for x, u in STOPS]; at[-1] = L[-1]; out = []; side = 1
    for k in range(10):
        lo = at[k - 1] if k else L[int(np.argmin(np.abs(T[:, 1] - FIRST)))]; n = int((at[k] - lo) / (step if k else 40)); seg = []
        for j in range(1, n):
            q = lo + (at[k] - lo) * j / n; x, y = np.interp(q, L, T[:, 0]), np.interp(q, L, T[:, 1]); dx, dy = np.interp(q + 16, L, T[:, 0]) - np.interp(q - 16, L, T[:, 0]), np.interp(q + 16, L, T[:, 1]) - np.interp(q - 16, L, T[:, 1]); m = math.hypot(dx, dy) + 1e-6; side = -side; px, py = x + dy / m * wide * side, y - dx / m * wide * side; yy_, xx_ = int(H - py), int(px)
            if yy_ < 20 or yy_ >= H - 5 or over[max(0, yy_ - 20):yy_ + 20, max(0, xx_ - 18):xx_ + 18].mean() > .10: continue
            seg.append([round(float(px), 1), round(float(py), 1), round(math.degrees(math.atan2(dx, dy)) + 7 * side, 1), side])
        out.append(seg)
    print('prints a stretch:', [len(s) for s in out]); return out


if __name__ == '__main__': main()
