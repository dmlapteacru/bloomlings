"""Egg Trail's map: 1080 x 9600, painted ground with the props standing on it, cut into four tiles; and the prints' places along its trail.

    python3 tools/egg-trail/map.py <props dir> <out dir> [--write]      map.png and trail.json; --write also the game's four JPEGs
    ... --draft                                                         while things are moved: keeps the painted ground of the last run, passes over props not made yet
    ... --names                                                         every prop it asks for, the mirrored ones (name@m) too, and which are still to be rendered

The ground (sky, hills, grass, brooks, trail) is painted here from noise with tools/artkit/ground.py; everything that stands on it is a prop of props_*.py
rendered by tools/artkit/shelf.py, placed by layout.py, far ones first, each with the shadow of its own outline. The same numbers give the same map, with
--draft too, once every prop is there. `trail.json`: for each stretch between two stops the prints a walker leaves, left and right in turn, none on a landing
or under what stands over the trail."""
import json, math, os, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(HERE, '..', 'artkit')]
from layout import *
from ground import Paper, away, colour, noise, over, ripples, spline, stand, tufts
from sheet import Props, jpeg
R = 82                                      # half the trail's width
LEGS = ('hen',)                             # what stands on thin legs: a shade under each foot
STONES, SMALL = [f'stone-{i}' for i in range(1, 5)], [f'posy-{i}' for i in range(1, 4)] + [f'tuft-{i}' for i in range(1, 4)] + [f'daisy-{i}' for i in range(1, 6)]
rng = np.random.default_rng(7); yy, xx = np.mgrid[0:H, 0:W].astype(np.float32); Y = lambda up: H - up; soft = lambda cell, seed: noise((H, W), cell, seed)


def names(): return sorted({n + ('@m' if m else '') for n, _, _, _, m in THINGS} | {'landing-a', 'landing-b', 'bridge', 'arch', 'stage'} | set(STONES) | set(SMALL))


def ground():
    """The sky and the hills, each lit on its crest, falling into its own shade before the next one."""
    t = np.clip(yy / SKY, 0, 1); img = over(np.broadcast_to(colour('#4FB9F7'), (H, W, 3)), '#E9F8FF', t ** 1.2)
    crests = [(545, 44, 860, .4, '#A5DE8A', '#7CC868'), (612, 26, 520, 2.1, '#B7E573', '#83CB4C')]; y = 705
    while y < H + 300: crests.append((y, 26 + 16 * rng.random(), 620 + 500 * rng.random(), rng.random() * 6.28, None, None)); y += 430 + 120 * rng.random()
    land = np.zeros((H, W), np.float32)
    for i, (y0, a, wl, ph, top, bot) in enumerate(crests):
        d = yy - (y0 + a * np.sin(xx / wl * 6.283 + ph) + a * .4 * np.sin(xx / wl * 13.1 + ph * 2.1)); k = i % 3; tc, bc = top or ('#C4EC54', '#B9E84E', '#CBEE60')[k], bot or ('#79C62C', '#70BE2B', '#80CA33')[k]
        img = over(img, over(tc, bc, np.clip(d / 520, 0, 1) ** .60), np.clip(d / 2.2, 0, 1)); land = np.maximum(land, np.clip(d / 2.2, 0, 1)); img = over(img, '#E4F98A', np.clip(1 - np.abs(d - 5) / 6, 0, 1) * .45)
    f = (1 + .12 * soft(90, 1) + .06 * soft(26, 2))[..., None]; return img * (1 + (f - 1) * land[..., None])


def clouds(im):
    for x, y, s in ((190, 150, 1.1), (880, 110, .8), (560, 260, .6), (980, 330, .7), (70, 380, .6)):
        m = Image.new('L', im.size[:1] + (700,), 0); d = ImageDraw.Draw(m)
        for dx, dy, r in ((-95, 14, 40), (-50, -12, 56), (10, -26, 66), (66, -4, 50), (108, 18, 34)): d.ellipse([x + (dx - r) * s, y + (dy - r) * s, x + (dx + r) * s, y + (dy + r) * s], fill=255)
        d.rectangle([x - 135 * s, y + 26 * s, x + 142 * s, y + 80 * s], fill=0); a = np.asarray(m.filter(ImageFilter.GaussianBlur(1.6))).astype(np.float32) / 255; g = np.clip((np.arange(700)[:, None] - (y - 80 * s)) / (110 * s), 0, 1); c = np.dstack([np.full_like(a, 255) - g * 22, np.full_like(a, 255) - g * 8, np.full_like(a, 255), a * 235]).astype(np.uint8); im.alpha_composite(Image.fromarray(c, 'RGBA'))


def painted(trail):
    """The ground with its brooks and its trail, nothing standing on it yet; and how far each place is from the trail's middle."""
    paper = Paper(ground()); clouds(paper.im); dist = away(trail, (H, W)); base = paper.rgb()
    tufts(paper, base, np.random.default_rng(5), [(rng.uniform(0, W), rng.uniform(SKY + 100, H)) for _ in range(4200)], 9, 19)
    for q, b in enumerate(BROOKS):
        line = spline([(x, Y(u)) for x, u in b]); d = away(line, (H, W)) + 9 * soft(40, 20 + q)
        paper.wash('#4F8A24', np.clip((84 - d) / 6, 0, 1) * .5); paper.wash('#F7E2A6', np.clip((74 - d) / 3, 0, 1)); paper.wash('#D9B36A', np.clip((63 - d) / 3, 0, 1)); deep = np.clip(1 - d / 58, 0, 1)
        paper.wash(over('#7FE3FF', '#1FA3EE', np.clip(deep * 1.5, 0, 1)), np.clip((58 - d) / 3, 0, 1)); paper.wash('#FFFFFF', np.clip(1 - np.abs(d - 53) / 3.2, 0, 1) * .85); ripples(paper, line, 30 + q)
    d = dist + 10 * soft(22, 41) + 5 * soft(9, 42)
    paper.wash('#3F7E17', np.clip((R + 14 - dist - 6 * soft(14, 44)) / 7, 0, 1) * .5); paper.wash('#BE8340', np.clip((R + 3 - d) / 2.5, 0, 1)); paper.wash('#E3AE66', np.clip((R - 3 - d) / 3, 0, 1))
    paper.wash(over('#F3CB87', '#FFE7B4', np.clip(1 - dist / R, 0, 1) ** .8) * (1 + .09 * soft(34, 45) + .05 * soft(8, 46))[..., None], np.clip((R - 9 - d) / 3, 0, 1))
    return paper, dist, base


def main(argv):
    draft, write = '--draft' in argv, '--write' in argv; folder, out = [a for a in argv if not a.startswith('--')][:2] if '--names' not in argv else (argv[0], None); props = Props(folder, draft); lacks = props.lacks(names())
    if '--names' in argv: print('asks for: ' + ' '.join(names())); print('to render (no --draft): ' + (' '.join(lacks) or 'none')); return
    if draft and write: raise SystemExit('--write with --draft: a map with things missing or half rendered would go into the game; run it without --draft')
    if lacks and not draft: raise SystemExit(f'not rendered in {folder}, or only as a draft: {" ".join(lacks)}\n(name@m faces the other way and is rendered as such: shelf.py <its props_*.py> {folder} name@m). --draft passes over them')
    if lacks: print('missing or drafts:', *lacks)
    def put(name, x, up, k=1.0, mirror=False, dark=.34, stands=True):
        if name in props or mirror and name + '@m' in props: stand(paper, props, name, x, Y(up), k, mirror, dark, legs=name in LEGS, stands=stands)
    os.makedirs(out, exist_ok=True); trail = spline([(x, Y(u)) for x, u in WAY], 24); kept = os.path.join(out, 'ground.png')
    if draft and os.path.exists(kept): paper = Paper(Image.open(kept)); dist = np.load(os.path.join(out, 'dist.npy')); base = np.load(os.path.join(out, 'grass.npy')).astype(np.float32)
    else: paper, dist, base = painted(trail); paper.im.save(kept, compress_level=1); np.save(os.path.join(out, 'dist.npy'), dist); np.save(os.path.join(out, 'grass.npy'), base.astype(np.uint8))
    r = np.random.default_rng(6)
    used = []
    for i in range(210):
        j = r.integers(3, len(trail) - 3); t = trail[j + 1] - trail[j - 1]; t /= np.hypot(*t) + 1e-6; o = r.choice([-1, 1]) * r.uniform(34, 60); x, y = trail[j] + np.array([-t[1], t[0]]) * o
        if y < 640 or any(abs(x - p) < 84 and abs(y - q) < 78 for p, q in used) or any(abs(H - y - u) < 150 and abs(x - bx) < 150 for bx, u in BRIDGES): continue
        used.append((x, y)); put(STONES[r.integers(4)], x, H - y, float(r.uniform(.62, .92)), dark=0, stands=False)
    pts = []
    for j in range(1, len(trail) - 1):
        t = trail[j + 1] - trail[j - 1]; t /= np.hypot(*t) + 1e-6
        pts += [(trail[j][0] - t[1] * s * (R + o) + r.uniform(-5, 5), trail[j][1] + t[0] * s * (R + o) + r.uniform(-5, 8)) for s in (-1, 1) for o in r.uniform(-8, 13, 2)]
    tufts(paper, base, r, [p for p in pts if p[1] > 640], 12, 21, .55)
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
        x, y = own.uniform(20, W - 20), own.uniform(810, H - 20); k = own.random(); n = f'posy-{1 + own.integers(3)}' if k < .30 else f'tuft-{1 + own.integers(3)}' if k < .52 else f'daisy-{1 + own.integers(5)}'
        if n in props and free(x, y, props.sized(n)[0].width): small.append((y, n, x))
    for y, n, x in sorted(small): put(n, x, H - y, float(own.uniform(.80, 1.02)), dark=.22, stands=False)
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
