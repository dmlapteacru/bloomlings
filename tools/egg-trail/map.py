"""Egg Trail's map: 1080 x 9600, painted ground with the props standing on it, cut into four tiles; and the prints' places along its trail.

    python3 tools/egg-trail/map.py <props dir> <out dir> [--write]      map.png and trail.json; --write also the game's four JPEGs
    ... --draft                                                         while things are moved: keeps the painted ground of the last run, passes over props not made yet
    ... --names                                                         every prop it asks for, the mirrored ones (name@m) too, and which are still to be rendered

The ground (sky, hills, grass, brooks, trail) is painted here from noise with tools/artkit/ground.py and gouache.py, in the Home garden's colours; everything that stands on it is a prop of props_*.py
rendered by tools/artkit/shelf.py, placed by layout.py, far ones first, each with the shadow of its own outline. The same numbers give the same map, with
--draft too, once every prop is there. `trail.json`: for each stretch between two stops the prints a walker leaves, left and right in turn, none on a landing
or under what stands over the trail."""
import json, math, os, sys
import numpy as np
from PIL import Image
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(HERE, '..', 'artkit')]
from layout import *
from scipy import ndimage as nd
from ground import Paper, away, colour, noise, over, ripples, smooth, spline, stand
from gouache import clump, field, flag
from sheet import Props, jpeg
R = 82                                      # half the trail's width
ROOTED = {'landing-a', 'landing-b', 'stage', 'arch', 'cottage-pink', 'cottage-blue', 'mill', 'hen-house', 'tree-pink', 'tree-white', 'bush-a', 'bush-b', 'tulips', 'daffodils', 'rock-eggs', 'rock', 'fence', 'sign'}      # what grass grows up in front of
GREEN, DEEP, SHADE = '#B2D24A', '#8ABA3E', (62, 112, 40)     # the grass by the trail and under things, a clump on its own; a shadow on it
SMALL = [f'posy-{i}' for i in range(1, 4)] + [f'daisy-{i}' for i in range(1, 6)]
rng = np.random.default_rng(7); yy, xx = np.mgrid[0:H, 0:W].astype(np.float32); Y = lambda up: H - up; soft = lambda cell, seed: noise((H, W), cell, seed)


def names(): return sorted({n + ('@m' if m else '') for n, _, _, _, m in THINGS} | {'landing-a', 'landing-b', 'bridge', 'arch', 'stage'} | set(SMALL))


def ground():
    """The sky and the hills in the colours of the Home garden: each hill's crest in the sun, its foot in its own green shade before the next one, wide soft patches of light over all."""
    t = np.clip(yy / SKY, 0, 1); img = over(over(np.broadcast_to(colour('#4DB2FB'), (H, W, 3)), '#A9E2FD', t ** 1.1), '#E6F7F4', np.clip((t - .55) / .45, 0, 1) ** 1.5)
    crests = [(545, 44, 860, .4, '#A9DDA0', '#7FC586'), (612, 26, 520, 2.1, '#BEE070', '#8FC75A')]; y = 705
    while y < H + 300: crests.append((y, 26 + 16 * rng.random(), 620 + 500 * rng.random(), rng.random() * 6.28, None, None)); y += 430 + 120 * rng.random()
    land = np.zeros((H, W), np.float32)
    for i, (y0, a, wl, ph, top, bot) in enumerate(crests):
        d = yy - (y0 + a * np.sin(xx / wl * 6.283 + ph) + a * .4 * np.sin(xx / wl * 13.1 + ph * 2.1)); k = i % 3; tc, bc = top or ('#D3E352', '#CBDF4C', '#D9E75A')[k], bot or ('#A2CB45', '#9AC641', '#AACF48')[k]
        img = over(img, over(tc, bc, np.clip(d / 500, 0, 1) ** .55), np.clip(d / 5 + .5, 0, 1)); land = np.maximum(land, np.clip(d / 5 + .5, 0, 1)); img = over(img, '#E6EE8A', np.clip(1 - np.abs(d - 9) / 14, 0, 1) * .30)
    wide = noise((H, W), (70, 330), 1) + .55 * noise((H, W), (34, 150), 2); lit, dim = np.clip(wide * 2.0 - .10, 0, 1) * land, np.clip(-wide * 1.9 - .12, 0, 1) * land; img = over(img, '#E2EA62', lit * .62); img = over(img, '#80B33D', dim * .55)
    small = noise((H, W), (13, 46), 3) + .6 * noise((H, W), (7, 20), 4); img = over(img, '#E6EE74', np.clip(small * 1.6 - .25, 0, 1) * land * .42); return over(img, '#84B441', np.clip(-small * 1.6 - .25, 0, 1) * land * .36)


def clouds(im):
    """Heaps of soft balls: white in the sun, a little blue below, their feet melting away."""
    r = np.random.default_rng(11); a = np.asarray(im.convert('RGB')).astype(np.float32); top = a[:640].copy(); y, x = np.mgrid[0:640, 0:W].astype(np.float32)
    for cx, cy, s in ((190, 150, 1.25), (880, 105, .95), (560, 265, .62), (985, 340, .72), (60, 390, .62)):
        body = np.zeros((640, W), np.float32); lit = np.zeros((640, W), np.float32)
        for dx, dy, q in ((-98, 16, 40), (-52, -10, 56), (8, -28, 68), (66, -6, 52), (110, 18, 36), (-20, 12, 50), (36, 14, 48), (-62, 22, 40), (76, 22, 38), (4, 26, 46)):
            d = np.hypot(x - cx - dx * s, (y - cy - dy * s) * 1.08) / (q * s); k = np.clip((1 - d) * q * s / 4, 0, 1); shine = np.clip(1.05 - .75 * np.hypot(x - cx - (dx - q * .35) * s, y - cy - (dy - q * .45) * s) / (q * s), 0, 1); lit = lit * (1 - k) + shine * k; body = np.maximum(body, k)
        body = nd.gaussian_filter(body, 1.6) * smooth((cy + 58 * s - y) / (62 * s)); lit = nd.gaussian_filter(lit, 9 * s) + .10 * noise((640, W), 24, 12); top = over(top, over('#C9E4FA', '#FFFFFF', np.clip(lit * 1.5, 0, 1)), body * .96)
    a[:640] = field(top, 5); return a


def tuft(paper, base, r, x, y, wide, high, light=1.0, green=None):
    """A clump of grass in the ground's own colour there (or mostly `green`, where the ground is no grass)."""
    q = base[int(np.clip(y, 0, paper.h - 1)), int(np.clip(x, 0, paper.w - 1))]; q = q if green is None else colour(green) if q[1] < q[0] * 1.02 else .4 * q + .6 * colour(green); a, (fx, fy) = clump(r, q, wide, high, light); paper.lay(Image.fromarray((a * 255 + .5).astype(np.uint8), 'RGBA'), x - fx, y - fy)


def painted(trail):
    """The ground with its brooks and its trail, nothing standing on it yet; and how far each place is from the trail's middle."""
    dist = away(trail, (H, W)); paper = Paper(clouds(Paper(ground()).im)); r = np.random.default_rng(5)
    for q, b in enumerate(BROOKS):
        line = spline([(x, Y(u)) for x, u in b]); d = away(line, (H, W)) + 10 * soft(44, 20 + q) + 3 * soft(13, 60 + q); deep = np.clip(1 - d / 56, 0, 1)
        paper.wash('#6F9F3E', np.clip((90 - d) / 14, 0, 1) * .55); paper.wash(over('#C99F6C', '#EBCF9C', np.clip((d - 58) / 14, 0, 1)), np.clip((74 - d) / 7, 0, 1)); paper.wash(over(over('#B4F0F0', '#66CBEE', np.clip(deep * 2.0, 0, 1)), '#41AEE8', np.clip(deep * 1.7 - .55, 0, 1)), np.clip((57 - d) / 4, 0, 1))
        paper.wash('#F2FDFF', np.clip(1 - np.abs(d - 51) / 5, 0, 1) * np.clip(.55 + 1.3 * soft(26, 70 + q), 0, 1)); ripples(paper, line, 30 + q, 22, 34, (222, 248, 255, 190), (30, 140, 214, 105))
    d = dist + 17 * soft(34, 41) + 7 * soft(12, 42); lit = np.clip(.62 + .42 * soft((40, 110), 45) + .34 * soft((15, 34), 46) + .20 * soft((6, 14), 47) - .20 * np.clip(dist / R, 0, 1) ** 2, 0, 1)
    paper.wash('#6C9C3A', np.clip((R + 16 - d) / 16, 0, 1) * .50); paper.wash('#C08E5E', np.clip((R + 2 - d) / 7, 0, 1)); paper.wash(over(over('#DDB585', '#EFCDA0', np.clip(lit * 1.8, 0, 1)), '#FCE4BE', np.clip(lit * 2 - 1, 0, 1)), np.clip((R - 7 - d) / 9, 0, 1))
    paper = Paper(field(paper.rgb(), 8)); base = paper.rgb()
    # tufts in the open grass: many faint ones, in drifts, a few in the sun
    drift = noise((H, W), (90, 180), 77); n = 0
    for y, x in sorted((r.uniform(SKY + 110, H), r.uniform(0, W)) for _ in range(3000)):
        if drift[int(min(H - 1, y)), int(min(W - 1, x))] < .02 or dist[int(min(H - 1, y)), int(min(W - 1, x))] < R + 8 or any(abs(y - Y(np.interp(x, [p[0] for p in b], [p[1] for p in b]))) < 92 for b in BROOKS): continue
        tuft(paper, base, r, x, y, r.uniform(24, 42), r.uniform(12, 21), r.uniform(.3, .9)); n += 1
    print('tufts in the grass:', n); return paper, dist, base


def main(argv):
    draft, write = '--draft' in argv, '--write' in argv; folder, out = [a for a in argv if not a.startswith('--')][:2] if '--names' not in argv else (argv[0], None); props = Props(folder, draft); lacks = props.lacks(names())
    if '--names' in argv: print('asks for: ' + ' '.join(names())); print('to render (no --draft): ' + (' '.join(lacks) or 'none')); return
    if draft and write: raise SystemExit('--write with --draft: a map with things missing or half rendered would go into the game; run it without --draft')
    if lacks and not draft: raise SystemExit(f'not rendered in {folder}, or only as a draft: {" ".join(lacks)}\n(name@m faces the other way and is rendered as such: shelf.py <its props_*.py> {folder} name@m). --draft passes over them')
    if lacks: print('missing or drafts:', *lacks)
    def put(name, x, up, k=1.0, mirror=False, dark=.34, stands=True):
        if name in props or mirror and name + '@m' in props: 
            stand(paper, props, name, x, Y(up), k, mirror, dark, tint=SHADE, stands=stands)
            if name in ROOTED: rooted(name, x, up, k, mirror)
    def rooted(name, x, up, k, mirror):
        """Grass growing up over the lower edge of what stands in it, so that it is not laid on the meadow but in it."""
        im, fx, fy = props.sized(name, k, mirror); a = np.asarray(im.getchannel('A')) > 128; cols = np.where(a.any(0))[0]; low = a.shape[0] - np.argmax(a[::-1], 0); at = cols[0]
        while at < cols[-1]:
            if low[at] > fy - .30 * a.shape[0] or low[at] > .66 * a.shape[0]: tuft(paper, base, g, x - fx + at, Y(up) - fy + low[at] + g.uniform(-3, 5), g.uniform(24, 40), g.uniform(14, 24), g.uniform(.5, 1.1), GREEN)
            at += int(g.uniform(9, 17))
    os.makedirs(out, exist_ok=True); trail = spline([(x, Y(u)) for x, u in WAY], 24); kept = os.path.join(out, 'ground.png')
    if draft and os.path.exists(kept): paper = Paper(Image.open(kept)); dist = np.load(os.path.join(out, 'dist.npy')); base = np.load(os.path.join(out, 'grass.npy')).astype(np.float32)
    else: paper, dist, base = painted(trail); paper.im.save(kept, compress_level=1); np.save(os.path.join(out, 'dist.npy'), dist); np.save(os.path.join(out, 'grass.npy'), base.astype(np.uint8))
    r = np.random.default_rng(6); g = np.random.default_rng(9)
    used, lying = [], []
    for i in range(170):
        j = r.integers(3, len(trail) - 3); t = trail[j + 1] - trail[j - 1]; t /= np.hypot(*t) + 1e-6; o = r.choice([-1, 1]) * r.uniform(40, 74); x, y = trail[j] + np.array([-t[1], t[0]]) * o
        if y < 640 or any(abs(x - p) < 118 and abs(y - q) < 84 for p, q in used) or any(abs(H - y - u) < 150 and abs(x - bx) < 150 for bx, u in BRIDGES) or any(abs(H - y - u + 60) < 120 and abs(x - sx) < 220 for sx, u in STOPS): continue
        w = r.uniform(58, 104); tall = w * r.uniform(.36, .44); used.append((x, y)); lying.append((x, y, w / 2 + 4, tall / 2 + 2)); a, (fx, fy) = flag(r, w, tall); shade_ = Image.fromarray(np.dstack([np.full(a.shape[:2], c) for c in (150, 104, 66)] + [np.clip(nd.gaussian_filter(a[..., 3], 4), 0, 1) * 105]).astype(np.uint8), 'RGBA'); paper.lay(shade_, x - fx + 3, y - fy + 6); paper.lay(Image.fromarray((a * 255 + .5).astype(np.uint8), 'RGBA'), x - fx, y - fy)
        for q in r.permutation(5)[:int(r.integers(2, 5))]: u = (q - 2) * .22 + r.uniform(-.06, .06); tuft(paper, base, r, x + u * w, y + tall * (.60 * math.sqrt(1 - min(1, abs(u) * 2) ** 2) + .30), r.uniform(18, 30), r.uniform(9, 15), .8, GREEN)
    pts = []
    for j in range(1, len(trail) - 1, 2):
        t = trail[j + 1] - trail[j - 1]; t /= np.hypot(*t) + 1e-6
        pts += [(trail[j][0] - t[1] * s * (R + o) + r.uniform(-7, 7), trail[j][1] + t[0] * s * (R + o) + r.uniform(-7, 9)) for s in (-1, 1) for o in r.uniform(-9, 15, 2)]
    free_ = lambda x, y: y > 640 and not any(abs(x - a) < b + 8 and -d - 4 < y - c < d + 10 for a, c, b, d in lying)      # none on a stone
    for x, y in sorted((p for p in pts if free_(*p)), key=lambda p: p[1]): tuft(paper, base, r, x, y, r.uniform(26, 48), r.uniform(15, 28), r.uniform(.5, 1.1), GREEN)
    # what stands, far things first; the landings and the stage among them by their own fronts
    items = [(u, 'thing', (n, x, u, k, m)) for n, x, u, k, m in THINGS] + [(u - 40, 'land', (i, x, u)) for i, (x, u) in enumerate(STOPS[:-1])] + [(u, 'bridge', (x, u)) for x, u in BRIDGES] + [(GATE[1], 'gate', GATE), (STOPS[-1][1] - 170, 'stage', STOPS[-1])]
    for up, kind, q in sorted(items, key=lambda i: -i[0]):
        if kind == 'thing': put(*q)
        elif kind == 'land': i, x, u = q; put('landing-' + 'ab'[i % 2], x, u, dark=0)
        elif kind == 'bridge': put('bridge', q[0], q[1], dark=0, stands=False)
        elif kind == 'gate': put('arch', *q)
        else: put('stage', q[0], q[1], dark=0)
    # flowers in the free grass, by numbers of their own: the ground's are not drawn again when it is kept
    P = []; own = np.random.default_rng(8)
    def free(x, y, s):
        if not (30 < x < W - 30 and 800 < y < H - 20) or dist[int(y), int(x)] < CLEAR + s * .45 or paper.taken[int(max(0, y - 20)):int(y + 14), int(max(0, x - s * .5)):int(x + s * .5)].any(): return False
        if any(abs(x - a) < b + s * .6 and abs(y - c) < (b + s * .6) * .7 for a, c, b in P) or any(abs(y - Y(np.interp(x, [p[0] for p in b], [p[1] for p in b]))) < 105 for b in BROOKS): return False
        P.append((x, y, s * .6)); return True
    small = []
    for _ in range(1500):
        x, y = own.uniform(20, W - 20), own.uniform(810, H - 20); k = own.random(); n = f'posy-{1 + own.integers(3)}' if k < .30 else 'grass' if k < .52 else f'daisy-{1 + own.integers(5)}'
        if (n == 'grass' or n in props) and free(x, y, 70 if n == 'grass' else props.sized(n)[0].width): small.append((y, n, x))
    for y, n, x in sorted(small):
        if n == 'grass': [tuft(paper, base, g, x + dx, y + dy, g.uniform(34, 48), g.uniform(22, 32), g.uniform(.6, 1.1), DEEP) for dx, dy in ((-11, -3), (12, -2), (0, 3))]
        else: put(n, x, H - y, float(own.uniform(.80, 1.02)), dark=.22, stands=False)
    paper.im.convert('RGB').save(os.path.join(out, 'map.png')); json.dump(dict(prints=prints(trail, paper.taken)), open(os.path.join(out, 'trail.json'), 'w'))
    if write:
        for i in range(4): jpeg(paper.im.crop((0, 2400 * i, W, 2400 * (i + 1))), f'eggtrail-map-{i + 1}', 90)


def prints(trail, taken, step=46, wide=15):
    """The paws of each stretch: x, height, turn (degrees clockwise from straight up), left ones -1 and right ones 1 in turn, toes up the trail."""
    T = np.array([(x, H - y) for x, y in trail]); L = np.concatenate([[0], np.cumsum(np.hypot(*np.diff(T, axis=0).T))]); at = [L[int(np.argmin(np.hypot(T[:, 0] - x, T[:, 1] - u)))] for x, u in STOPS]; at[-1] = L[-1]; out = []; side = 1
    for k in range(10):
        lo = at[k - 1] if k else L[int(np.argmin(np.abs(T[:, 1] - FIRST)))]; n = int((at[k] - lo) / (step if k else 40)); seg = []
        for j in range(1, n):
            q = lo + (at[k] - lo) * j / n; x, y = np.interp(q, L, T[:, 0]), np.interp(q, L, T[:, 1]); dx, dy = np.interp(q + 16, L, T[:, 0]) - np.interp(q - 16, L, T[:, 0]), np.interp(q + 16, L, T[:, 1]) - np.interp(q - 16, L, T[:, 1]); m = math.hypot(dx, dy) + 1e-6; side = -side; px, py = x + dy / m * wide * side, y - dx / m * wide * side; yy_, xx_ = int(H - py), int(px)
            if yy_ < 20 or yy_ >= H - 5 or taken[max(0, yy_ - 20):yy_ + 20, max(0, xx_ - 18):xx_ + 18].mean() > .10: continue
            seg.append([round(float(px), 1), round(float(py), 1), round(math.degrees(math.atan2(dx, dy)) + 7 * side, 1), side])
        out.append(seg)
    print('prints a stretch:', [len(s) for s in out]); return out


if __name__ == '__main__': main(sys.argv[1:])
