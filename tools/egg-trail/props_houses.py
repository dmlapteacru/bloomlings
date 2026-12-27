"""Egg Trail's buildings and landings: two landings, the golden egg's stage, two cottages, a windmill, a flower arch, a hen-house.
Toys of `tools/artkit/toy.py`. Everything here is modelled at 1 = 100 px of the map and shrunk for the camera
at the end (`prop`), so the shared lamps light a cottage and the wide stage alike. Walls, roofs, doors and grass are the shared ones of
`tools/artkit/buildings.py` and `garden.py`."""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'artkit'))
from buildings import *


# ---------------------------------------------------------------- the things
def landing(kind):
    drum(1.2, 0, -.40, '#F4DFCB', seed=4 if kind == 'a' else 9)
    turf(1.91 if kind == 'a' else 2.02, 1.86, -.27, .40, seed=5 if kind == 'a' else 8, bare=lambda x, y: np.hypot(x, y) < 1.12)
    tufts([(1.12 * math.sin(a) * 1.05, -1.12 * math.cos(a) * 1.05, -.27) for a in (-2.6, -2.2, -1.9, 1.95, 2.3, 2.7, .55, -.5, .15, -.9, .95)], .20, 5, 5)
    if kind == 'a':
        rosettes([(-1.58, -.34, -.16, 1.2), (-1.36, -.82, -.24, .9), (1.56, -.34, -.16, 1.2), (1.32, -.86, -.24, .9), (-1.66, .32, -.12, 1), (1.66, .32, -.12, 1)], 4)
        flowers([(-1.56, -.42, .10, .22, WHITE), (-1.36, -.90, -.03, .17, WHITE), (-1.76, -.02, -.02, .14, PINK), (1.54, -.42, .12, .23, PINK, '#FFD84A'), (1.32, -.94, -.04, .165, PINK, '#FFD84A'), (1.78, -.10, -.02, .14, WHITE), (.35, -1.62, -.19, .10, WHITE), (-.55, -1.60, -.19, .085, PINK)])
    else:
        pebble((-1.50, .34, -.06), (.36, .30, .30), seed=3, moss=True); pebble((-1.80, .04, -.18), (.17, .16, .14), seed=5)
        rosettes([(-1.56, -.44, -.18, 1.1), (-1.26, -.92, -.24, .85), (1.56, -.34, -.16, 1.2), (1.30, -.86, -.24, .85), (1.66, .32, -.12, 1)], 6)
        flowers([(-1.58, -.56, .03, .21, '#FFD630', '#FF9A2B'), (-1.26, -.98, -.06, .16, '#FFD630', '#FF9A2B'), (1.54, -.42, .12, .24, WHITE), (1.28, -.94, -.05, .16, WHITE), (1.78, -.08, -.02, .14, '#FFD630', '#FF9A2B'), (-.40, -1.62, -.19, .095, WHITE), (.55, -1.58, -.19, .10, '#FFD630', '#FF9A2B')], 3)


def cottage_pink():
    w, d, tz = 1.62, 1.62, -27; R = Roof(2.32, 1.62, 2.02, 52, 36); f = -d / 2; g = [gable(R, w, d)] + R.build(PINK, 5, 5, seed=2, board='#FFE3C2')
    g += place(door(.56, .92, SKY), (-.02, f - .03, .06)); g.append(surround(.60, .97, .16, .16, y=f - .03)); V, F = brick((.92, .34, .13), .045, 4, 6); g.append(mesh('step', V + [0, f - .20, .06], F, tone(STONE, .02), .12)); g += place(wreath(.13), (-.02, f - .09, .66))
    g += place(round_window(.20), (0, f - .02, 1.52)); g += place(arch_window(.40, .52, sill='#FFE3C2'), (w / 2 + .02, -.02, .56), z=90)
    g.append(wall_stones([(-.66, .16, .26, .17), (-.70, .37, .18, .16), (.66, .15, .26, .16), (.70, .35, .18, .17), (-.55, 1.22, .24, .13), (.60, 1.06, .20, .14)], y=f)); g.append(wall_stones([(-.62, .15, .28, .17), (-.70, .35, .18, .15), (.55, .16, .30, .17), (.62, .98, .24, .14)], face='side', y=w / 2)); g += chimney((.50, .36, 1.55), .36, .86); g += bloom((0, -1.05, 2.40), .13, SUN, '#FF9A2B', face=(-.2, -1, .3), gloss=.2)
    place(g, (.06, .10, 0), z=tz); turf(1.93, 1.42, .02, .34, seed=3, bare=inside(tz, -.62, .82, -1.34, .8))
    foliage([(-1.28, -.30, .24, .36, .30, .34), (-1.02, .02, .42, .34, .30, .40), (-1.52, .10, .20, .26, .26, .28)], .25, 24, 7)
    flowers([(-1.36, -.62, .34, .13, PINK), (-1.08, -.42, .60, .115, PINK), (-1.60, -.20, .30, .10, PINK), (-1.10, -.68, .12, .10, WHITE)], 4)
    pot((1.18, -.60, .0), .21, .30, seed=2); foliage([(1.62, -.12, .16, .24, .22, .24)], .22, 26, 9)
    for i, (x, y, q) in enumerate(((-.62, -1.10, .24), (-.98, -1.28, .15))): pebble((x, y, .02), (q, q * .8, .07), '#EBD3BC', i + 3)
    rosettes([(.72, -1.10, .0, .8), (-1.62, -.62, .0, .7), (1.70, -.60, .0, .75)], 5); flowers([(.74, -1.18, .16, .15, '#FFD630', '#FF9A2B'), (-1.66, -.70, .13, .12, WHITE), (1.72, -.68, .14, .13, WHITE), (.20, -1.32, .05, .085, WHITE)], 6)


def cottage_blue():
    w, d, tz = 1.50, 1.56, 27; R = Roof(2.62, 1.98, 1.98, 62, 30, sag=.13); f = -d / 2; g = [gable(R, w, d, col='#FFEBC4')] + R.build(SKY, 6, 5, seed=5, board=OAK, round_=.52)
    g.append(beams([(-.80, 1.20, .80, 1.20), (-.52, 1.24, -.30, 1.72), (.52, 1.24, .30, 1.72)], y=f, t=.11)); g += place(door(.54, .88, ORANGE, -1), (.08, f - .03, .06)); g.append(surround(.58, .93, .16, .16, seed=7, y=f - .03)); place([g[-1]], (.08, 0, 0)); V, F = brick((.90, .34, .13), .045, 4, 6); g.append(mesh('step', V + [.08, f - .20, .06], F, tone(STONE, .02), .12))
    g += place(round_window(.19, '#FFF3E2'), (0, f - .03, 1.56)); g += place(arch_window(.40, .54, '#FFF3E2', sill=OAK), (-w / 2 - .02, -.04, .58), z=-90)
    g.append(wall_stones([(-.60, .16, .26, .17), (-.64, .37, .16, .15), (.62, .15, .22, .16), (-.52, .92, .22, .13), (.60, .86, .20, .14)], y=f)); g.append(wall_stones([(-.58, .15, .28, .17), (.55, .16, .30, .17), (.60, .36, .20, .15), (.58, .96, .22, .14)], face='side', y=-w / 2)); g += chimney((-.46, .34, 1.70), .36, .86, seed=8, pot_col='#F2B53A'); g += bloom((0, -1.03, 2.74), .13, PINK, face=(.2, -1, .3), gloss=.2)
    place(g, (-.06, .10, 0), z=tz); turf(1.93, 1.42, .02, .34, seed=13, bare=inside(tz, -.72, .66, -1.34, .8))
    foliage([(1.22, -.26, .26, .36, .30, .36), (1.02, .06, .46, .32, .30, .38), (1.52, .10, .20, .26, .26, .26)], .25, 24, 12)
    flowers([(1.32, -.60, .38, .13, WHITE), (1.04, -.38, .66, .115, WHITE), (1.60, -.22, .28, .10, WHITE), (1.02, -.64, .14, .10, LILAC)], 14)
    pot((-1.12, -.66, .0), .20, .28, '#F2B53A', LILAC, 5); pot((-1.52, -.36, .0), .15, .22, '#E9834A', SUN, 8, .13)
    for i, (x, y, q) in enumerate(((.62, -1.08, .24), (.98, -1.26, .15))): pebble((x, y, .02), (q, q * .8, .07), '#EBD3BC', i + 7)
    rosettes([(-.62, -1.12, .0, .8), (1.68, -.60, .0, .7), (-1.74, -.62, .0, .6)], 8); flowers([(-.64, -1.20, .16, .15, PINK), (1.70, -.68, .13, .13, PINK), (-1.76, -.70, .10, .10, WHITE), (-.12, -1.32, .05, .085, WHITE)], 9)


# the mill: its body and, apart, its sails; HUB is the middle they turn about, in the mill's own units
HUB = (0.0, -1.02, 2.62)
def mill_body():
    prof = [(.001, -.05), (.98, -.05), (1.0, .02), (.95, .3), (.86, .8), (.78, 1.3), (.72, 1.8), (.70, 2.12), (.001, 2.14)]; P = np.array(prof[2:8]); R = lambda z: np.interp(z, P[:, 1], P[:, 0])
    turned(prof, plaster(), 'tower', 160)
    H = Heap(.6); r = np.random.default_rng(6)
    for lv, (z, n, off) in enumerate(((.10, 15, .0), (.29, 15, .5))):
        for j in range(n):
            w = 2 * np.pi / n; mid = ((j + off) * w + np.pi) % (2 * np.pi) - np.pi
            if (lv and r.random() < .55) or abs(mid) < .62: continue
            V, F = brick((w * .93, .16, .185), .05, 4, 4); a = (j + off) * w + V[:, 0]; q = R(V[:, 2] + z) - V[:, 1] - .01; H.add(np.column_stack([q * np.sin(a), -q * np.cos(a), V[:, 2] + z]), F, tone('#EBD3B8', r.uniform(-.09, .05)), .12)
    H.done('footing'); wrap(wall_stones([(-.50, 1.30, .26, .15), (-.34, 1.46, .18, .12), (.52, .98, .24, .15), (.40, 1.72, .2, .13), (-.60, .72, .22, .15)], y=.0), R)
    wrap(place(door(.54, .92, '#8A5CE6'), (0, -.02, .05)), R); wrap(surround(.58, .98, .16, .17, y=-.02), R); wrap(place(arch_window(.34, .44, sill='#FFE3C2'), (0, -.03, 1.34)), R); V, F = brick((.88, .36, .13), .045, 4, 6); mesh('step', V + [0, -1.12, .06], F, tone(STONE, .02), .12)
    turned([(.60, 2.02), (.80, 2.02), (.86, 2.07), (.86, 2.15), (.80, 2.20), (.60, 2.20)], '#FFE3C2', 'collar', 120, 6, .15); round_tiles([(.03, 3.30), (.20, 3.20), (.44, 2.98), (.64, 2.66), (.80, 2.36), (.98, 2.12)], PINK, 5, 15, seed=3)
    turned([(.001, 3.24), (.10, 3.25), (.13, 3.30), (.07, 3.36), (.10, 3.42), (.115, 3.48), (.08, 3.56), (.001, 3.59)], SUN, 'finial', 40, 6, .8)
    # the sails' axle comes out of the cap through a wooden collar
    V, F = tube([(0, -.35, 2.44), (0, HUB[1] + .02, HUB[2] - .005)], .13, 20); mesh('axle', V, F, WOOD, .2); o = ring(.17, .07, OAK, 'eye', .3); place(o, (0, -.74, 2.55), x=-PITCH)
    turf(1.80, 1.36, .02, .34, seed=21, bare=lambda x, y: (np.hypot(x, y) < .93) | ((np.abs(x) < .42) & (y < 0) & (y > -1.26)))
    foliage([(-1.18, -.16, .26, .34, .30, .34), (-1.44, .04, .18, .24, .24, .26)], .24, 26, 17); foliage([(1.20, -.10, .30, .36, .30, .38), (1.46, -.02, .18, .22, .24, .26)], .24, 26, 18)
    flowers([(-1.24, -.48, .36, .13, PINK), (-1.46, -.26, .24, .11, PINK), (1.18, -.44, .42, .13, SUN, '#FF9A2B'), (1.46, -.30, .24, .11, SUN, '#FF9A2B')], 5); rosettes([(-.86, -1.00, .0, .8), (.92, -.98, .0, .8)], 8); flowers([(-.88, -1.08, .16, .15, WHITE), (.94, -1.06, .16, .15, PINK), (-.66, -1.22, .05, .08, SUN), (.58, -1.24, .05, .08, WHITE)], 7); pebble((1.30, -.78, .05), (.17, .13, .12), '#D9CBD0', 4)


def mill_sails(R=2.0):
    g = []; H = Heap(.6); C = Heap(.6); r = np.random.default_rng(2); rows = [.50, .86, 1.22, 1.58, R - .05]
    def wide(u): return .19 + .11 * (u - .5) / (R - .5)
    for k in range(4):
        a = -math.radians(90 * k + 52); ca, sa = math.cos(a), math.sin(a)
        def put(V): return np.column_stack([V[:, 0] * ca - V[:, 2] * sa, V[:, 1], V[:, 0] * sa + V[:, 2] * ca])
        V, F = brick((.13, .11, R - .05), .035, 3, 12); H.add(put(V + [0, -.06, R / 2 + .05]), F, tone(WOOD, .04 * np.sin(V[:, 0] * 70 + 2 * np.sin(V[:, 2] * 4))), .15)
        for u in rows: V, F = brick((wide(u) * 2 + .10, .08, .075), .026, 3, 8); H.add(put(V + [0, -.05, u]), F, tone(OAK, r.uniform(-.05, .04) + .04 * np.sin(V[:, 2] * 90)), .15)
        for sg in (-1, 1):
            V, F = brick((.075, .09, rows[-1] - rows[0]), .026, 3, 12); u = V[:, 2] + (rows[0] + rows[-1]) / 2; H.add(put(np.column_stack([V[:, 0] + sg * (wide(u) + .03), V[:, 1] - .045, u])), F, tone(OAK, .04 * np.sin(V[:, 0] * 90 + 3 * np.sin(u * 5))), .15)
            for i in range(4):
                h = rows[i + 1] - rows[i]; V, F = brick((1, .10, h * .95), .03, 3, 6); u = V[:, 2] + (rows[i] + rows[i + 1]) / 2; x = (V[:, 0] + .5); C.add(put(np.column_stack([sg * x * wide(u), V[:, 1] * (.25 + .85 * np.sin(np.clip(x, .02, .98) * np.pi) * np.cos(V[:, 2] / h * 2.6)) - .012, u])), F if sg > 0 else F[:, ::-1], tone('#FFF3E0' if i < 3 else '#FF93C0', r.uniform(-.05, .03) - .14 * (1 - np.sin(np.clip(x, .02, .98) * np.pi)) ** 2 - .12 * np.abs(V[:, 2] / h * 2) ** 4), .05)
    g = [H.done('sails'), C.done('cloth')]; o = turned([(.001, -.02), (.27, -.02), (.31, .03), (.29, .10), (.20, .13), (.18, .17), (.15, .23), (.08, .27), (.001, .28)], lambda V: np.where((V[:, 2:] > .14), rgb(SUN), rgb('#FFB02E')), 'hub', 60, 6, .7); place(o, (0, -.08, 0), x=90); g.append(o)
    for i in range(6): t = i * math.pi / 3; g.append(ball((.225 * math.sin(t), -.22, .225 * math.cos(t)), .038, '#FFF0C0', 'stud', 12, .5))
    place(g, HUB, x=-PITCH)


def arch():
    W_, h, t, d = 1.44, 1.98, .46, .50; H = []; H.append(surround(W_, h, t, d, 9, 4, '#F8E6D0', 5)); r = np.random.default_rng(3)
    for sg in (-1, 1):
        x = sg * (W_ / 2 + t / 2)
        for z, w_, hh in ((.05, t + .20, .18), (h - W_ / 2 - .02, t + .14, .11)): V, F = brick((w_, d + .14, hh), .05, 4, 5); H.append(mesh('plinth', V + [x, 0, z], F, tone('#F3DCC4', r.uniform(-.03, .04)), .15))
    a = np.radians(np.linspace(-90, 90, 60)); R = W_ / 2 + t * .98; sp = h - W_ / 2; top = np.column_stack([R * np.sin(a), np.full(60, -.16), sp + R * np.cos(a)]); z = np.linspace(.15, sp, 30)[:-1]; out = np.column_stack([np.sin(a), 0 * a, np.cos(a)])
    P = np.vstack([np.column_stack([np.full(29, -R), np.full(29, -.16), z]), top, np.column_stack([np.full(29, R), np.full(29, -.16), z[::-1]])]); O = np.vstack([np.tile([-1., 0, 0], (29, 1)), out, np.tile([1., 0, 0], (29, 1))]); P = P + O * (.03 * np.sin(np.arange(len(P)) * .35))[:, None]
    V, F = tube(P, .035, 8); mesh('vine', V, F, '#8C6A34', .05); garland(P, O, 250, .13, .215, 4, lean=.15)
    def on(u, o=.0): i = u * (len(P) - 1); j = int(i); return P[j] + O[j] * o
    for u, R_, c, o in ((.055, .13, PINK, .02), (.115, .16, '#FF5E93', .04), (.19, .12, WHITE, -.05), (.27, .17, PINK, .03), (.36, .15, '#FF5E93', .05), (.44, .13, WHITE, -.03), (.505, .19, PINK, .03), (.575, .13, WHITE, .06), (.65, .16, '#FF5E93', .02), (.74, .17, PINK, .03), (.82, .12, WHITE, -.05), (.885, .16, '#FF5E93', .03), (.945, .13, PINK, .02)):
        p = on(u, o) + [0, -.31, 0]
        if c == WHITE: bloom(p, R_, c, face=(0, -.9, .4), plump=.46, gloss=.1, spin=u * 300)
        else: rose(p, R_, c, face=((u - .5) * .5, -.9, .45), spin=u * 400)
    for sg in (-1, 1):
        x = sg * (W_ / 2 + t / 2); tufts([(x - .22, -.36, 0), (x + .02, -.40, 0), (x + .25, -.34, 0), (x + sg * .32, -.1, 0)], .24, 5 + sg, 6); rosettes([(x + sg * .26, -.42, .0, .8), (x - sg * .12, -.44, 0, .7)], 5 + sg, .30); flowers([(x + sg * .26, -.58, .13, .13, '#FFD630', '#FF9A2B'), (x - sg * .14, -.52, .10, .11, WHITE)], 8 + sg)


def egg_small(c, h, col, dots=None, tilt=(0, 0, 0), seed=1):
    """A small plain egg `h` high with a few raised dots."""
    def w(D): return 1 - .10 * D[:, 2]
    o = [ball((0, 0, 0), (h * .385, h * .385, h * .5), col, 'egg', 36, .8, warp=w)]
    if dots:
        r = np.random.default_rng(seed)
        for th, v in ((-.62, .12), (.02, .22), (.68, .10), (-.32, -.24), (.36, -.28), (-1.05, -.22), (1.05, -.22), (-.36, .56), (.40, .54), (0, -.66), (-1.3, .3), (1.3, .32), (.02, .90), (-.7, -.62), (.7, -.62)): D = np.array([math.cos(v) * math.sin(th), -math.cos(v) * math.cos(th), math.sin(v)]); p = D * [h * .385, h * .385, h * .5] * (1 - .10 * D[2]) * .965; o.append(ball(p, h * .070, dots, 'dot', 14, .3))
    return place(o, c, *[tilt[2], tilt[0], tilt[1]])


def hen_house():
    w, d, z0, h, tz = 1.12, 1.06, .46, .70, -14; g = []; f = -d / 2; roof = Roof(z0 + h + .52, 1.06, 1.42, 46, 34, sag=.07); x = np.linspace(-w / 2, w / 2, 41); r = np.random.default_rng(4)
    g.append(slab(soft(np.vstack([[(-w / 2, z0), (w / 2, z0)], np.column_stack([x[::-1], np.minimum(roof.under(x[::-1]) - .05, roof.top - .2)])]), 3, .06), d * .94, .05, '#C98A45', 'core', .05)); H = Heap(.6)
    for i in range(7):
        z = z0 + (i + .5) * .165
        if z > roof.top - .22: break
        hw = w / 2 if z < roof.under(w / 2) - .05 else float(np.interp(-(z + .06), -roof.under(np.linspace(0, w / 2, 60)), np.linspace(0, w / 2, 60)))
        V, F = brick((hw * 2 + (.03 if hw == w / 2 else -.04), .10, .160), .035, 3, 9); H.add(V + [0, f, z], F, tone('#FFD27A', r.uniform(-.07, .05) + .035 * np.sin(V[:, 2] * 75 + 2 * np.sin(V[:, 0] * 6 + i * 2))), .12)
        if hw == w / 2:
            for sg in (-1, 1): V, F = brick((.10, d + .03, .160), .035, 3, 9); H.add(V + [sg * w / 2, 0, z], F, tone('#FFD27A', r.uniform(-.07, .05) + .035 * np.sin(V[:, 2] * 75 + 2 * np.sin(V[:, 1] * 6 + i))), .12)
    for sx in (-1, 1):
        for sy in (-1, 1): V, F = brick((.14, .14, z0 + .12), .04, 3, 5); H.add(V + [sx * (w / 2 - .06), sy * (d / 2 - .06), (z0 + .02) / 2], F, tone(WOOD, -.03 + .04 * np.sin(V[:, 0] * 60)), .1)
    V, F = brick((w + .16, d + .16, .10), .04, 3, 9); H.add(V + [0, 0, z0], F, tone(WOOD, .04 * np.sin(V[:, 1] * 50)), .12); g.append(H.done('planks')); g += roof.build(LILAC, 4, 4, .08, 3, board='#FFE9CC')
    a = np.linspace(0, 2 * np.pi, 48, endpoint=False); R = .235; c = (0, f - .055, z0 + .36); k = np.linspace(.02, 1, 10)[:, None]; g.append(place(mesh('hole', np.column_stack([(R * k * np.sin(a)).ravel(), np.zeros(480), (R * k * np.cos(a)).ravel()]), grid(48, 10), mix('#5A3218', '#8A5226', np.clip(-(k * np.cos(a)).ravel() * .8, 0, 1)), .0), c)[0]); g += place(ring(R + .02, .055, '#FFF3E2', sq=1.1, gloss=.3), c); g += bloom((0, f - .30, roof.top + .06), .11, SUN, '#FF9A2B', face=(0, -1, .3), gloss=.1)
    # a chick looks out of the door
    y = f - .05; g.append(ball((0, y + .02, z0 + .30), (.165, .15, .165), '#FFD640', 'chick', 32, .5)); g += [ball((q * .062, y - .125, z0 + .335), (.021, .012, .028), '#3A2418', 'eye', 14, 1.2) for q in (-1, 1)] + [ball((q * .105, y - .098, z0 + .285), (.030, .012, .020), '#FF9A8A', 'cheek', 12, .1) for q in (-1, 1)]; g.append(ball((0, y - .145, z0 + .295), (.034, .045, .024), '#FF8A2B', 'beak', 14, .4)); g += [ball((q * .03, y - .0, z0 + .47), (.016, .02, .038), '#FFC21E', 'tuft', 10, .2, rot=(0, q * 25, 0)) for q in (-1, 0, 1)]
    # the ramp with its rungs
    A, B = np.array([0, f - .06, z0 + .06]), np.array([0, f - .98, .03]); L = np.linalg.norm(B - A); ang = math.degrees(math.atan2(A[2] - B[2], A[1] - B[1])); H = Heap(.6); V, F = brick((.40, L, .07), .025, 3, 10); H.add(V, F, tone(OAK, .05 * np.sin(V[:, 0] * 60 + 2 * np.sin(V[:, 1] * 5))), .12)
    for i in range(5): V, F = brick((.42, .065, .06), .022, 3, 5); H.add(V + [0, (i - 2) * L * .19, .055], F, tone(WOOD, .02), .15)
    g += place(H.done('ramp'), (A + B) / 2, x=ang)
    # the nest box at its side, open to us
    bx, by, bw, bd, bh = w / 2 + .43, -.26, .80, .76, .62; H = Heap(.6); P = lambda c, sz, t=0.0: (lambda VF: H.add(VF[0] + c, VF[1], tone('#FFD27A', t + .035 * np.sin(VF[0][:, 2] * 70 + 2 * np.sin(VF[0][:, 0] * 6))), .12))(brick(sz, .03, 3, 7))
    P((bx, by, z0), (bw + .06, bd + .06, .09), -.12); P((bx, by + bd / 2 - .03, z0 + bh * .6), (bw, .06, bh * 1.2), -.05); P((bx + bw / 2 - .03, by, z0 + bh * .5), (.07, bd, bh)); P((bx, by - bd / 2 + .02, z0 + .11), (bw + .04, .07, .17), .03)
    for sy in (-1, 1): V, F = brick((.12, .12, z0), .035, 3, 5); H.add(V + [bx + bw / 2 - .08, by + sy * (bd / 2 - .07), z0 / 2], F, tone(WOOD, -.03), .1)
    g.append(H.done('nestbox')); g += straw((bx, by - .16, z0 + .19), .32, .26, 90, .09, 5); g += egg_small((bx - .17, by - .20, z0 + .35), .36, '#FF8FBE', WHITE, (0, -10, 0)); g += egg_small((bx + .16, by - .22, z0 + .35), .36, '#55B8FF', '#FFE27A', (0, 12, 0)); g += egg_small((bx, by - .02, z0 + .43), .37, '#FFDC55', WHITE)
    lid = Heap(.6); rr = np.random.default_rng(9)
    for i in range(3):
        for j in range(3): V, F = brick((.285, .36, .07), .03, 3, 6); u, v = V[:, 0] / .1425, V[:, 1] / .18; q = V[:, 1] - .07 * np.abs(u) ** 2.4 * np.clip((v + .3) / 1.3, 0, 1) + (i - 1) * .27; n = V[:, 2] + .03 * (1 - u ** 2) + .045 * (v + 1); lid.add(np.column_stack([q, V[:, 0] + (j - 1) * .29, n])[:, [0, 1, 2]], F[:, ::-1], tone(LILAC, rr.uniform(-.07, .07) + .05 * v), .07 + .4 * np.clip((v - .62) / .2, 0, 1))
    V, F = brick((.86, .86, .06), .025, 3, 6); lid.add(V + [0, 0, -.03], F, tone('#FFE9CC', .0), .1); g += place(lid.done('lid'), (bx + .04, by + .12, z0 + bh + .13), x=-7, y=13)
    place(g, (-.30, .20, .0), z=tz); turf(1.24, .92, .02, .24, seed=44, blade=.9, lobes=9, at=(.03, -.02), bare=inside(tz, -.52, -.08, -1.35, -.4))
    tufts([(-1.02, -.20, 0), (-.76, -.42, 0), (-.36, -.52, 0), (.26, -.52, 0), (.62, -.46, 0), (1.02, -.34, 0), (.98, .2, 0), (-1.0, .3, 0)], .24, 4, 6); rosettes([(-.98, -.46, 0, .85), (.50, -.62, 0, .8), (1.10, -.50, 0, .7)], 6, .30); flowers([(-.98, -.54, .16, .14, PINK), (.50, -.70, .14, .13, WHITE), (1.12, -.58, .10, .11, '#FFD630', '#FF9A2B'), (-.66, -.66, .05, .08, WHITE)], 4)


def stage_():
    drum(2.75, 0, -.80, '#F6E2CE', ring=.86, blocks=22, seed=6, nu=900, top_joints=8, bevel=.09)
    for i, (reach, wd) in enumerate(((3.16, 1.95), (3.60, 2.35), (4.04, 2.75))):
        H = Heap(.6); zt = -.20 * (i + 1); V, F = brick((wd, .95, .23), .06, 5, 26); u = V[:, 0] / (wd / 2); y = V[:, 1]; H.add(np.column_stack([V[:, 0], y - reach + .475 + .20 * u ** 2, V[:, 2] + zt - .115]), F, tone('#F8E6D2', .05 * (V[:, 2] > .04) - .09 * np.clip(-V[:, 2] / .06 + .6, 0, 1) - .20 * np.clip((y + .10) / .28, 0, 1) * (V[:, 2] > .05) + .015 * np.sin(V[:, 0] * 5 + 2 * np.sin(y * 5 + i))), .10)
        H.done('step')
    # the arch
    W_, h, t, d, ya = 4.30, 3.62, .52, .62, .85; g = [surround(W_, h, t, d, 15, 5, '#FAEAD6', 8)]
    for sg in (-1, 1):
        for z, w_, hh in ((.08, t + .26, .22), (h - W_ / 2 - .02, t + .20, .15)): V, F = brick((w_, d + .18, hh), .06, 4, 6); g.append(mesh('plinth', V + [sg * (W_ / 2 + t / 2), 0, z], F, tone('#F5DFC8', .0), .15))
    place(g, (0, ya, 0)); a = np.radians(np.linspace(-90, 90, 90)); R = W_ / 2 + t * .86; sp = h - W_ / 2; y = ya - .20; m = 40; z = np.linspace(.2, sp, m + 1)[:-1]; P = np.vstack([np.column_stack([np.full(m, -R), np.full(m, y), z]), np.column_stack([R * np.sin(a), np.full(90, y), sp + R * np.cos(a)]), np.column_stack([np.full(m, R), np.full(m, y), z[::-1]])]); O = np.vstack([np.tile([-1., 0, 0], (m, 1)), np.column_stack([np.sin(a), 0 * a, np.cos(a)]), np.tile([1., 0, 0], (m, 1))]); P += O * (.04 * np.sin(np.arange(len(P)) * .30))[:, None]
    V, F = tube(P, .045, 8); mesh('vine', V, F, '#8C6A34', .05); garland(P, O, 560, .21, .30, 9)
    pal = [PINK, WHITE, SUN, LILAC, '#FF5E93', WHITE, SKY]
    for k, u in enumerate(np.linspace(.17, .83, 15)):
        if k == 7: continue
        j = int(u * (len(P) - 1)); c = pal[k % 7]; q = .19 + .07 * ((k * 5) % 3) / 2; bloom(P[j] + O[j] * (.05 * (-1) ** k) + [0, -.45, 0], q, c, '#FF9A2B' if c == SUN else '#FFC02E', face=((u - .5) * .7, -.9, .4), plump=.46, gloss=.1, spin=k * 31)
    egg_small((0, ya - .50, h + t * .62), .92, '#FF77AE', WHITE); rosettes([(-.34, ya - .42, h + .12, 1.1), (.34, ya - .42, h + .12, 1.1)], 3, .30)
    # the vases on their columns
    for sg in (-1, 1):
        x, y = sg * 3.05, -.55; g = [turned([(.001, -.75), (.40, -.75), (.42, -.70), (.42, -.58), (.36, -.52), (.29, -.46), (.27, -.1), (.27, .20), (.30, .26), (.38, .30), (.40, .36), (.40, .44), (.36, .47), (.001, .47)], tone('#F8E6D2', 0), 'column', 80, 6, .15), lathe([(.26, .10), (.31, .11), (.335, .155), (.31, .20), (.26, .21)], SUN, 'band', 80, metal=.7, fine=4), turned([(.001, .46), (.17, .46), (.18, .50), (.10, .56), (.12, .62), (.26, .74), (.33, .90), (.31, 1.02), (.36, 1.06), (.38, 1.12), (.34, 1.15), (.28, 1.10), (.001, 1.08)], '#9FD8FF' if sg < 0 else '#9FD8FF', 'vase', 80, 6, .5)] + foliage([(0, 0, 1.30, .42, .36, .28)], .26, 30, 5 + sg)
        g += flowers([(-.24, -.34, 1.34, .19, PINK), (.22, -.36, 1.30, .19, WHITE), (.0, -.30, 1.56, .19, '#FFD630', '#FF9A2B'), (-.38, -.16, 1.18, .13, WHITE), (.40, -.18, 1.16, .13, PINK)], 20 + sg); place(g, (x, y, 0))
    turf(4.02, 3.15, -.74, .44, seed=31, at=(0, .10), bare=lambda x, y: (np.hypot(x, y) < 2.6) | ((np.abs(x) < 1.36) & (y < -2) & (y > -4.1)), lobes=24, blade=1.3, dens=130)
    foliage([(-2.30, -1.95, -.52, .36, .32, .30), (-2.72, -1.55, -.50, .34, .3, .32)], .27, 26, 40); foliage([(2.30, -1.95, -.52, .36, .32, .30), (2.72, -1.55, -.50, .34, .3, .32)], .27, 26, 41)
    rosettes([(sg * x, y, -.70, q) for sg in (-1, 1) for x, y, q in ((1.74, -2.66, 1.2), (3.50, -.85, 1.3), (3.62, .1, 1.2), (3.0, -1.5, 1.1))], 12); flowers([(sg * x, y, z, q, c) for sg in (-1, 1) for x, y, z, q, c in ((1.74, -2.80, -.42, .24, PINK), (2.08, -2.52, -.46, .17, WHITE), (2.36, -2.30, -.24, .17, WHITE), (2.76, -1.88, -.20, .16, SUN), (3.06, -1.66, -.44, .22, PINK), (3.56, -1.0, -.42, .21, WHITE), (3.70, -.05, -.42, .19, LILAC))], 15)


# ---------------------------------------------------------------- the table


LOOK = 'gouache'       # painted by tools/artkit/gouache.py (the owner's word of 2026-12-27)
PROPS = {
    'landing-a': prop(lambda: landing('a'), 470),
    'landing-b': prop(lambda: landing('b'), 470),
    'stage': prop(stage_, 900),
    'cottage-pink': prop(cottage_pink, 470),
    'cottage-blue': prop(cottage_blue, 470),
    'mill': prop({'': mill_body, 'sails': mill_sails}, 560, 1.05, marks={'hub': HUB}),
    'arch': prop(arch, 330, .965),
    'hen-house': prop(hen_house, 310, .925),
}
