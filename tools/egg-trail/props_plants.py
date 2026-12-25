"""Egg Trail's plants, stones and small things: blossom trees, bushes, daffodils, tulips, daisies, grass, path stones, mossy boulders with
painted eggs, eggs hidden in the grass and a butterfly in parts. Toys of `tools/artkit/toy.py`.

Their leaves, petals, trunks and boulders are the shared ones of `tools/artkit/garden.py`."""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'artkit'))
from garden import *
from forms import _sp

GRASS, GRASS2 = '#4DB52C', '#86D336'


# ---------------------------------------------------------------- painted eggs without a hoop
def painted(shell, marks, at=(0, 0, 0), s=1.0, rot=(0, 0, 0), nu=300, nv=170, name='egg', wide=.765, slim=.20):
    """An egg 2 `s` high, its middle at `at`: marks (kind, colour, half width, height -1 to 1, how many round it, first one's turn), plump and raised."""
    th = np.linspace(0, 2 * np.pi, nu, endpoint=False); v = -np.cos(np.linspace(.01, np.pi - .01, nv)); VV = np.broadcast_to(v[:, None], (nv, nu)); Th = np.broadcast_to(th, (nv, nu)); g = lambda v: wide * np.sqrt(np.clip(1 - v * v, 0, 1)) * (1 - slim * v); r = g(VV); dr = np.gradient(g(v), v)[:, None]
    N = unit(np.stack([np.sin(Th), -np.cos(Th), np.broadcast_to(-dr, Th.shape)], -1)); P0 = np.stack([r * np.sin(Th), -r * np.cos(Th), VV], -1); col = np.broadcast_to(rgb(shell), (nv, nu, 3)).copy(); H = np.zeros((nv, nu)); aa = .03 * 60 / max(60, nu / 4)
    def lay(d, c, h, w): k = np.clip(-d / w, 0, 1); np.maximum(H, h * np.sqrt(1 - (1 - k) ** 2), out=H); m = np.clip(.5 - d / aa, 0, 1)[..., None]; col[:] = col * (1 - m) + rgb(c) * m
    for kind, c, w, z0, count, first in marks:
        if kind == 'band': lay((np.abs(VV - z0) - w) * .8, c, .035, w * .9); continue
        if kind in ('zig', 'wave'):
            q = (Th * count / (2 * np.pi) + first / 360) % 1; y = (4 * np.abs(q - .5) - 1) * .10 if kind == 'zig' else np.sin(q * 2 * np.pi) * .075; lay((np.abs(VV - z0 - y) - w) * .8, c, .042, w * .9); continue
        for i in range(count):
            t0 = 2 * np.pi * i / count + math.radians(first); dt = (Th - t0 + np.pi) % (2 * np.pi) - np.pi; x = dt * (g(z0) * .72 + r * .28); y = VV - z0; d = {'disc': disc, 'star': star, 'rose': rosette}[kind](x, y, w); d = np.where(np.abs(dt) < 1.1, d, 9.); lay(d, c, .040 if w > .08 else .030, w * .42 if w > .08 else w * .8)
            if kind == 'rose': lay(np.where(np.abs(dt) < 1.1, disc(x, y, w * .30), 9.), SUN, .065, w * .26)
    return mesh(name, turn((P0 + N * H[..., None]).reshape(-1, 3) * s, *rot) + np.asarray(at, float), grid(nu, nv), col.reshape(-1, 3), 1.0)


DOTS = (PINK, [('disc', WHITE, .185, .08, 6, 6), ('disc', WHITE, .155, .52, 5, 34), ('disc', WHITE, .17, -.38, 6, 36), ('disc', SUN, .07, .14, 6, 36), ('disc', SUN, .07, -.34, 6, 6), ('disc', SUN, .06, .80, 4, 10)])
STARS = (SKY, [('star', '#FFD93B', .25, .06, 5, 8), ('star', '#FFD93B', .20, .56, 4, 48), ('star', '#FFD93B', .22, -.46, 5, 44), ('disc', WHITE, .06, .16, 5, 44), ('disc', WHITE, .055, .52, 4, 3), ('disc', WHITE, .06, -.40, 5, 8), ('disc', WHITE, .05, .80, 3, 0)])
ZIGS = (SUN, [('zig', ORANGE, .085, .42, 8, 0), ('zig', WHITE, .070, .16, 8, 0), ('zig', '#FF5E97', .085, -.12, 8, 0), ('disc', '#FF5E97', .085, .72, 5, 10), ('zig', WHITE, .07, -.40, 8, 0)])
WAVES = (LILAC, [('wave', WHITE, .065, .40, 7, 0), ('disc', SUN, .11, .14, 7, 26), ('wave', '#FFA6D0', .08, -.12, 7, 0), ('disc', SUN, .09, .68, 5, 0), ('wave', WHITE, .065, -.42, 7, 0)])


# ---------------------------------------------------------------- small things of the meadow
def daisy(col, heart=HEART, spin=0.0, side=1, petals=5, root=None):
    def build():
        H = Heap(); leafy(H, (.10 * side, .1, -.06), (1.02 * side, -.30, -.42), .26, LEAF, lift=.06, plump=.35); leafy(H, (-.05 * side, .1, -.1), (-.62 * side, -.35, -.86), .22, '#74CC34', lift=.04, plump=.35)
        flower(H, (0, 0, 0), .96, col, (.05, -.80, .60), petals, spin, heart, .10, .36, root, m=14, button=.29); H.put('daisy')
    return build


def posy(spots, leaves):
    """Flowers (x, z in the picture, half width, colour, petals, spin) and leaves (from, to in x and z) close together, the nearer ones lower."""
    def build():
        H = Heap()
        for x, z, x2, z2, w in leaves: leafy(H, (x, .5 * z + .32, z), (x2, .5 * z2 + .28, z2), w, LEAF if (x2 > 0) else '#74CC34', lift=.05, plump=.3)
        for i, (x, z, R, col, n, s) in enumerate(spots): flower(H, (x, z * .5, z), R, col, (x * .16, -.80, .58), n, s, HEART if col != LEMON else ORANGE, .10, .36, m=14, button=.29)
        H.put('posy')
    return build


def grass(seed, n, wide, h, bud=None):
    def build():
        H = Heap(); tuft(H, (0, 0, 0), h, n, wide, seed, W=.155); H.put('tuft')
    return build


def stone(seed, a, b, col, tilt=13, high=.17):
    """A flat path stone `a` by `b` half wide: a cut slab with a worn edge, its top in three or four broad planes of their own tone, a chip or two out of
    its rim; tipped toward the eye."""
    def build():
        r = np.random.default_rng(seed); nu, nv = 200, 64; th = np.linspace(0, 2 * np.pi, nu, endpoint=False); k = 9; an = np.linspace(0, 2 * np.pi, k, endpoint=False) + r.uniform(-.20, .20, k); D = np.stack([np.cos(th), np.sin(th)], -1); M = np.stack([np.cos(an), np.sin(an)], -1) / r.uniform(.88, 1.0, (k, 1)); rim = (np.clip(D @ M.T, 0, None) ** 22).sum(-1) ** (-1 / 22.)
        for j in range(3): c = r.uniform(3.4, 6.0) if j < 2 else r.uniform(0, 3.1); rim = rim - .055 * np.exp(-(((th - c + np.pi) % (2 * np.pi) - np.pi) / .10) ** 2)      # chips
        q = np.linspace(0, 1, nv)[:, None]; e = np.clip((q - .5) / .5, 0, 1); rad = np.where(q < .5, q / .5 * .87, .87 + .15 * np.sin(e * np.pi / 2)); z = high - (high + .05) * (1 - np.cos(e * np.pi / 2)) ** .9; X, Y = a * rad * rim * D[:, 0], b * rad * rim * D[:, 1]; P = np.stack([X, Y, 0 * X], -1); on = np.clip((.90 - rad) * 9, 0, 1)
        # the planes: each point belongs to the nearest of a few seeds, softly at the seams
        S = r.uniform(-.8, .8, (4, 2)) * [a, b]; d = np.hypot(X[..., None] - S[:, 0], (Y[..., None] - S[:, 1]) * 1.2) + .05 * cloud(P, seed, 2.0)[..., None]; w = np.exp(-d * 16); w /= w.sum(-1, keepdims=True); tone = (w * r.permutation([-.075, -.025, .03, .08])).sum(-1); tip = (w * (r.uniform(-.09, .09, 4) * X[..., None] + r.uniform(-.09, .09, 4) * Y[..., None])).sum(-1)
        V = np.stack([X, Y, z + (tip + .012 * cloud(P, seed + 9, 3)) * on], -1); t = .60 + tone * on + .025 * cloud(P, seed + 4, 4) + .13 * np.exp(-((rad - .90) / .035) ** 2) - .26 * np.clip((rad - .955) * 14, 0, 1)
        for x, y in r.uniform(-.55, .55, (4, 2)): h = np.exp(-(np.hypot(X / a - x, (Y / b - y)) / .055) ** 4); t = t - .16 * h; V[..., 2] -= .02 * h
        mesh('stone', turn(V.reshape(-1, 3), tilt), grid(nu, nv), tint(col, np.clip(t, 0, 1)).reshape(-1, 3), .06)
    return build


def hidden(design, seed, lean=8, side=1, col=WHITE, second=None):
    def build():
        painted(*design, at=(0, 0, .86), s=.98, rot=(4, lean, 0)); H = Heap(); r = np.random.default_rng(seed)
        for i, x in enumerate(np.linspace(-1.0, 1.0, 9)): blade(H, (x * .80, .34, -.02), (x * .55, .05), (1.05 - .25 * abs(x)) * r.uniform(.8, 1.15), .15, (GRASS, '#6BC92F', GRASS2)[i % 3], .25 + .3 * abs(x), tone=-.06)
        for i, x in enumerate(np.linspace(-1.05, 1.05, 11)): blade(H, (x * .78, -.72 - .10 * (i % 2) + .35 * x * x, -.03), (x * .50 + r.uniform(-.08, .08), -.18), (.58 + .22 * abs(x)) * r.uniform(.72, 1.2), .135, (GRASS2, GRASS, '#6BC92F')[i % 3], .30 + .3 * abs(x), tone=r.uniform(-.03, .08))
        flower(H, (.78 * side, -.98, .40), .36, col, (.25 * side, -.85, .45), 5, 12 * side, HEART if col != LEMON else ORANGE, .10, .36, m=12)
        if second: flower(H, (-.86 * side, -.86, .20), .25, second, (-.25 * side, -.85, .45), 5, 30, HEART, .10, .36, m=12)
        H.put('grass')
    return build


# ---------------------------------------------------------------- bushes


def bush(balls, tones, flowers, seed=3, size=.50):
    """A round bush: every ball of it a rosette of plump leaves about its own front, blossoms standing out of them."""
    def build():
        H = Heap(); r = np.random.default_rng(seed)
        for c, q in balls: orb(H, c, np.asarray(q) * .93, '#2F8F2A', 24, gloss=.1)
        for p, f, b, t in scales(balls, .27, seed=seed):
            pole = unit([.0, -.62, .78]); away = f - pole * (f @ pole); away = away - f * (away @ f)
            d = unit(away + unit(np.cross(f, pole)) * r.uniform(-.45, .45) + [0, 0, .02]); L = size * r.uniform(.85, 1.15); up = np.clip((p[2] - .1) / 1.7, 0, 1); own = np.clip(.5 + .5 * (f @ pole), 0, 1)
            leafy(H, p - d * L * .45 - f * .03, p + d * L * .62 + f * .10, L * .36, tones[int(t * len(tones))], f, .06, .20, .28, .10, .26, 9, tone=-.17 + .15 * up + .16 * own + r.uniform(-.04, .05))
        skirt(H, 1.24, .76, .40, seed=seed)
        for (x, z), R, col, n in flowers:
            # onto the front of whichever ball is nearest the eye there
            y = min([c[1] - q[1] * math.sqrt(max(0, 1 - ((x - c[0]) / q[0]) ** 2 - ((z - c[2]) / q[2]) ** 2)) for c, q in ((c, np.broadcast_to(q, (3,))) for c, q in balls) if ((x - c[0]) / q[0]) ** 2 + ((z - c[2]) / q[2]) ** 2 < 1] or [0]); flower(H, (x, y - .24, z + .05), R * 1.12, col, (x * .45, -.85, .25 + .35 * z), n, r.uniform(0, 72), ORANGE if col == LEMON else HEART, .12, .36, m=12)
        H.put('bush')
    return build


# ---------------------------------------------------------------- spring flowers


def daffodils():
    H = Heap(); r = np.random.default_rng(3)
    for x, dx, L, W, t in ((-.95, -.75, 1.35, .15, 0), (-.45, -.35, 1.95, .16, -.05), (.05, .12, 2.15, .16, -.08), (.55, .45, 1.95, .16, -.05), (.98, .80, 1.40, .15, 0), (-.20, -.10, 1.60, .15, -.02), (.32, .55, 1.30, .14, .02)): strap(H, (x * .75, .20 + .05 * L, -.03), (dx * .8, 0), L, W, ('#4FB53A', '#63C23A')[int(abs(x * 20)) % 2], .20 + .22 * abs(dx), t)
    heads = [((.02, -.12, 2.02), .76, (-.30, -.90, .16), 0, (.05, .1, 0)), ((-.92, -.42, 1.22), .68, (-.46, -.86, .24), 22, (-.25, .1, 0)), ((.96, -.46, 1.14), .66, (.46, -.86, .26), 8, (.25, .1, 0))]
    for c, R, f, s, bow in heads: stem(H, (c[0] * .45, .02, -.03), np.array(c) - unit(f) * R * .10, .065, bow); daffodil(H, c, R, f, s)
    for x, dx, L in ((-1.05, -.9, .95), (1.08, .9, .95), (-.42, -.5, .85), (.50, .45, .80)): strap(H, (x * .72, -.42, -.03), (dx * .75, -.25), L, .15, '#7ED035', .34 + .22 * abs(dx), .02)
    skirt(H, 1.02, .70, .40, seed=3)
    H.put('daffodils')


def tulips():
    H = Heap(); r = np.random.default_rng(5)
    for x, dx, L, W, t in ((-.98, -.70, 1.35, .22, 0), (-.40, -.30, 1.70, .23, -.06), (.42, .34, 1.65, .23, -.06), (1.0, .72, 1.30, .22, 0)): strap(H, (x * .75, .22, -.03), (dx * .75, 0), L, W, ('#3FA84E', '#55B83F')[int(abs(x * 20)) % 2], .20 + .22 * abs(dx), t)
    for c, R, col, lean, s in (((-.42, .10, 1.58), .42, '#FFE552', (-.10, -.12), 12), ((.44, .02, 1.74), .43, PINK, (.10, -.14), -10), ((-1.06, -.30, .96), .39, '#F2456B', (-.26, -.16), -14), ((1.12, -.28, 1.00), .39, '#A878F2', (.26, -.16), 14), ((.02, -.42, .84), .41, '#FF97C4', (0, -.2), 4)): stem(H, (c[0] * .42, .05 + c[1] * .4, -.03), np.array(c) + [0, 0, .04], .068, (c[0] * .12, .05, 0)); tulip(H, c, R, col, lean, s)
    for x, dx, L in ((-1.05, -.85, .90), (1.08, .85, .88), (-.45, -.55, .86), (.52, .55, .84)): strap(H, (x * .70, -.50, -.03), (dx * .75, -.22), L, .20, '#74CC3C', .34 + .20 * abs(dx), .0)
    skirt(H, 1.02, .70, .36, seed=9)
    H.put('tulips')


# ---------------------------------------------------------------- stones of the meadow


STONE, STONE2 = '#ACA5BB', '#BDB2B8'


def rock():
    boulder((0, .1, .62), (1.16, .95, .90), STONE, 17, .60, marks=((-.52, .20, -.36, -.22, .040), (.62, -.02, .74, -.10, .034))); H = Heap(); r = np.random.default_rng(2)
    skirt(H, 1.16, .92, .34, seed=2, y=.05); [blade(H, (x, y, -.03), (d * .7, -.1), L, .125, c, .3 + .2 * abs(d)) for x, y, d, L, c in ((-1.02, -.55, -.6, .74, '#5CBF2C'), (-1.16, -.40, -.9, .52, '#A2DE45'), (1.0, -.62, .7, .72, '#5CBF2C'), (1.16, -.44, .9, .52, '#A2DE45'))]
    leafy(H, (.72, -.86, .10), (1.36, -1.02, .20), .17, LEAF, lift=.10); leafy(H, (.60, -.90, .10), (.14, -1.10, .14), .15, '#74CC34', lift=.08); flower(H, (.66, -1.08, .42), .36, PINK, (.12, -.86, .42), 5, 10, HEART, .10, .36, '#FFD3E6', m=14); flower(H, (-.96, -.92, .22), .24, WHITE, (-.2, -.85, .45), 5, 30, HEART, .10, .36, m=12); H.put('green')


def rock_eggs():
    boulder((-.42, .55, .84), (1.20, .95, 1.14), STONE, 4, .62, 110, marks=((-.62, .28, -.44, -.12, .034), (.02, .22, .14, .14, .030))); boulder((1.10, .42, .48), (.84, .72, .72), STONE2, 12, .58, 80, marks=((.42, .06, .54, -.22, .045),)); boulder((-1.42, .02, .32), (.54, .50, .46), STONE2, 7, 0, 60)
    painted(*STARS, at=(.34, -.62, .84), s=.90, rot=(2, 9, -6), nu=420, nv=240); painted(*DOTS, at=(-.72, -.92, .50), s=.56, rot=(2, -13, 0), nu=280, nv=170); H = Heap(); r = np.random.default_rng(8)
    skirt(H, 1.72, 1.32, .46, seed=8, y=-.06, step=.12); [blade(H, (x, y, -.03), (d * .7, -.1), L, .13, c, .28 + .22 * abs(d)) for x, y, d, L, c in ((-1.62, -.55, -.8, .74, '#5CBF2C'), (-1.42, -.72, -.4, .84, '#7ED035'), (-.08, -.98, -.15, .62, '#5CBF2C'), (1.12, -.80, .3, .86, '#5CBF2C'), (1.40, -.66, .6, .78, '#7ED035'), (1.68, -.48, .9, .60, '#A2DE45'))]
    leafy(H, (1.20, -.98, .34), (1.86, -.92, .56), .18, LEAF, lift=.08); leafy(H, (1.02, -1.10, .10), (.72, -1.42, .10), .15, '#74CC34', lift=.06); leafy(H, (-1.32, -1.0, .12), (-1.86, -1.1, .20), .16, LEAF, lift=.10)
    flower(H, (1.12, -1.26, .44), .36, PINK, (.18, -.86, .42), 5, 10, HEART, .10, .36, '#FFD3E6', m=14); flower(H, (1.58, -1.16, .22), .26, WHITE, (.05, -.80, .58), 5, 30, HEART, .10, .36, m=12); flower(H, (-1.36, -1.14, .30), .30, LEMON, (-.2, -.86, .42), 5, 24, ORANGE, .10, .36, m=12); H.put('green')


# ---------------------------------------------------------------- blossom trees


def tree_pink():
    H = Heap(); cushion(H, 1.18, .70, 1)
    limb(H, [(-.02, .05, .12), (-.10, .05, .46), (.10, .05, .85), (.02, .08, 1.30), (.05, .10, 1.62)], [.30, .245, .225, .235, .20], 5, 1.5, .75, knot=(4.95, .44, .13), phase=4.71)
    limb(H, [(.03, .08, 1.12), (-.42, .05, 1.42), (-.80, .05, 1.62), (-1.0, .05, 1.85)], [.17, .15, .12, .08], 3, .9, seed=3, m=46, nu=60); limb(H, [(.05, .08, 1.10), (.46, .02, 1.35), (.92, .02, 1.50), (1.15, .05, 1.72)], [.17, .145, .115, .08], 3, -.9, seed=5, m=46, nu=60)
    C = [((-.05, .15, 2.52), (.78, .60, .52)), ((-.78, .10, 2.22), (.62, .52, .44)), ((.74, .12, 2.26), (.66, .54, .45)), ((-1.18, .0, 1.80), (.50, .46, .34)), ((1.22, .02, 1.78), (.50, .46, .34)), ((-.30, -.22, 2.02), (.58, .46, .36)), ((.42, -.20, 1.98), (.54, .46, .34)), ((.18, -.05, 2.86), (.48, .42, .30))]
    crown(H, C, ['#F0559F', '#FF6FAF', '#FF86BE', '#FFA3D0'], '#B92F78', ['#FFFFFF', '#FFE3F0', '#FFFFFF'], '#FFC02E', seed=2)
    for x, y, R, c in ((-.78, -.50, .15, PINK), (.62, -.56, .13, WHITE), (.86, -.40, .11, PINK)): flower(H, (x, y, .36), R, c, (0, -.8, .6), 5, x * 90, HEART, .1, .36)
    H.put('tree')


def tree_white():
    H = Heap(); cushion(H, 1.10, .66, 4)
    limb(H, [(.12, .05, .12), (.20, .05, .46), (-.02, .05, .90), (-.16, .08, 1.35), (-.05, .10, 1.80)], [.29, .235, .215, .20, .16], 4, -1.3, .8, seed=2, knot=(4.55, .34, .12), phase=3.14)
    limb(H, [(-.10, .08, 1.12), (.32, .02, 1.42), (.66, .02, 1.75), (.78, .05, 2.0)], [.155, .135, .11, .08], 3, 1.0, seed=6, m=46, nu=60); limb(H, [(-.10, .08, 1.15), (-.50, .02, 1.45), (-.76, .02, 1.78)], [.14, .115, .08], 3, -1.0, seed=8, m=40, nu=60)
    C = [((-.02, .15, 2.72), (.70, .60, .54)), ((-.74, .10, 2.32), (.58, .52, .48)), ((.72, .10, 2.36), (.60, .54, .48)), ((-1.0, .0, 1.80), (.50, .46, .38)), ((1.06, .0, 1.84), (.52, .46, .38)), ((-.24, -.26, 2.08), (.58, .46, .40)), ((.44, -.24, 1.92), (.50, .44, .34))]
    crown(H, C, ['#F7C6DC', '#FFDCE9', '#FFEFF4', '#FFFAF8'], '#D58DB4', [PINK, '#FFB3D2', '#FFFFFF'], '#FFC02E', seed=6, leaves=True, low=.36)
    for x, y, R, c in ((.74, -.46, .15, LEMON), (-.60, -.52, .13, WHITE), (-.84, -.36, .11, LEMON)): flower(H, (x, y, .36), R, c, (0, -.8, .6), 5, x * 90, ORANGE if c == LEMON else HEART, .1, .36)
    H.put('tree')


# ---------------------------------------------------------------- the butterfly
def vane(H, a, b, W, edge, panel, cells, side, seed=1, wide=.62, late=1.75, m=56, k=49):
    """A wing's blade from its hinge `a` to its tip `b`: a rounded plate, its border one colour, `cells` raised panels fanning from the hinge."""
    a, b = np.asarray(a, float), np.asarray(b, float); d = unit(b - a); L = np.linalg.norm(b - a); n = unit([side * .20, -1, .10]); n = unit(n - d * (n @ d)); s = np.cross(d, n); u = np.linspace(0, 1, m); e = (1 - np.cos(np.pi * u)) / 2; w = np.linspace(-1, 1, k); ww = np.sin(w * np.pi / 2); wd = W * (np.sin(np.pi * e ** late) ** .72 * .98 + .07 * (1 - e)) ; wd[0] = .05; wd[-1] = 1e-3
    E, B = np.broadcast_to(e[:, None], (m, k)), np.broadcast_to(ww, (m, k)); X, Y = E * L, B * wd[:, None]; rim = np.minimum(wd[:, None] - np.abs(Y), (1 - E) * L * .92); ang = np.arctan2(Y, X + .10); span = np.arctan2(W, L * wide); q = (ang / span * .5 + .5) * cells; gap = np.abs(q - np.round(q)) / cells * 2 * span * np.hypot(X + .1, Y); gap = np.where((np.round(q) <= 0) | (np.round(q) >= cells), 9., gap); inner = np.minimum(np.minimum(rim - .115, gap - .030), X - .16); hp = .035 * np.sqrt(1 - (1 - np.clip(inner / .05, 0, 1)) ** 2); th = .075 * np.sqrt(np.clip(1 - (1 - np.clip(rim / .10, 0, 1)) ** 2, 0, 1)); c = tint(edge, np.clip(.60 + .10 * E, 0, 1)); mk = np.clip(inner / .02 + .5, 0, 1)[..., None]; c = c * (1 - mk) + tint(panel, np.clip(.38 + .34 * E, 0, 1)) * mk
    # light spots on the border by the tip
    for t in (-.62, 0.0, .62):
        px, py = L * (.93 - .16 * abs(t)), t * W * .84; o = np.clip((.052 - np.hypot(X - px, Y - py)) / .015 + .5, 0, 1)[..., None]; c = c * (1 - o) + o
    base = a + d * X[..., None] + s * Y[..., None]; top = base + n * (th + hp)[..., None]; low = base - n * (th * .6)[..., None]; g = grid(k, m, wrap=False); H.add(top, g, c, .7); H.add(low, g[:, ::-1], c, .3)


def wings(side, edge, panel):
    def build(): H = Heap(); vane(H, (side * .05, .02, -.02), (side * .66, -.02, -.80), .37, edge, panel, 2, side, late=1.45); vane(H, (side * .05, -.03, .08), (side * 1.03, -.16, .86), .52, edge, panel, 3, side); H.put('wing')
    return build


def body():
    H = Heap(); c = '#6A4C8C'; orb(H, (0, -.08, -.26), (.115, .115, .36), c, 26, lambda D: 1 + .05 * np.cos(D[:, 2] * 13), .8, lambda D: .56 + .14 * np.cos(D[:, 2] * 13)); orb(H, (0, -.10, .16), (.15, .15, .19), '#8A66B4', 24, gloss=.8); orb(H, (0, -.10, .44), (.165, .16, .155), c, 24, gloss=1.0)
    for s in (-1, 1): P = np.array([(s * .05, -.10, .54), (s * .10, -.12, .70), (s * .20, -.14, .84), (s * .32, -.16, .91)]); q = np.linspace(0, 3, 14); V, F = tube(np.stack([_sp(P[:, k], q) for k in range(3)], -1), .034, 8); H.add(V, F, c, .4); orb(H, (s * .345, -.16, .925), .068, '#8A66B4', 16, gloss=1.0)
    H.put('body')


def P_(build, w, h, ppu, at=(0, 0), **k): return dict(build=build, size=(w, h), ppu=ppu, at=at, **k)
def flutter(edge, panel): return dict(parts={'left': wings(-1, edge, panel), 'right': wings(1, edge, panel), 'body': body}, size=(130, 120), ppu=37.5, at=(0, .05), line=1.5)


BUSH_A = [((0, .1, .92), (.88, .78, .80)), ((-.74, 0, .60), (.62, .60, .56)), ((.76, .02, .58), (.62, .60, .55)), ((.10, -.35, .48), (.66, .52, .48))]
BUSH_B = [((-.22, .1, .98), (.76, .72, .76)), ((.52, .06, .80), (.70, .66, .66)), ((-.84, 0, .50), (.52, .54, .48)), ((-.10, -.36, .46), (.62, .50, .46)), ((1.0, -.02, .42), (.44, .46, .40))]
PROPS = {
    'tree-pink': P_(tree_pink, 400, 380, 86, (0, 1.6)), 'tree-white': P_(tree_white, 400, 400, 96, (0, 1.65)),
    'bush-a': P_(bush(BUSH_A, ('#4FAE2B', '#5FBF2E', '#7CCB37'), [((-.62, .95), .27, PINK, 5), ((.10, 1.42), .28, '#FF94C2', 5), ((.72, .90), .27, PINK, 5), ((.05, .72), .29, PINK, 5), ((-.98, .42), .21, '#FFB3D2', 5), ((1.02, .36), .22, '#FF94C2', 5), ((-.30, .28), .20, '#FFB3D2', 5)], 3), 220, 180, 60, (0, .8), line=2.0),
    'bush-b': P_(bush(BUSH_B, ('#3FA338', '#55B432', '#74C63A'), [((-.55, 1.30), .27, WHITE, 5), ((.18, 1.10), .28, LEMON, 6), ((.86, 1.02), .26, WHITE, 5), ((-.98, .62), .23, LEMON, 6), ((-.32, .58), .28, WHITE, 5), ((.52, .48), .24, LEMON, 6), ((1.14, .42), .20, WHITE, 5)], 7), 220, 180, 58, (0, .8), line=2.0),
    'daffodils': P_(daffodils, 260, 260, 68, (0, 1.3), line=2.0), 'tulips': P_(tulips, 260, 260, 67.5, (0, 1.25), line=2.0),
    'rock-eggs': P_(rock_eggs, 370, 240, 75.5, (0, .85)), 'rock': P_(rock, 240, 170, 69, (0, .6), line=2.0),
    'butterfly': flutter(PINK, '#FFD84A'), 'butterfly-b': flutter('#FFC928', '#FF8FC0'),
    'daisy-1': P_(daisy(WHITE, spin=0, side=1), 64, 60, 20.5, (0, -.1), line=1.5),
    'daisy-2': P_(daisy(PINK, spin=20, side=-1, root='#FFE1EE'), 64, 60, 20.5, (0, -.1), line=1.5),
    'daisy-3': P_(daisy(LEMON, ORANGE, spin=10, side=1, petals=6), 64, 60, 20.5, (0, -.1), line=1.5),
    'daisy-4': P_(daisy('#A878F2', spin=36, side=-1, root='#EBDDFF'), 64, 60, 20.5, (0, -.1), line=1.5),
    'daisy-5': P_(daisy('#4DB2F8', spin=5, side=1, root='#E3F4FF'), 64, 60, 20.5, (0, -.1), line=1.5),
    'posy-1': P_(posy([(-.95, .42, .80, WHITE, 5, 0), (.72, .62, .72, PINK, 5, 20), (.10, -.55, .86, WHITE, 5, 30), (1.55, -.45, .60, LEMON, 6, 0)], [(-.9, .2, -2.0, -.35, .34), (1.2, .3, 2.15, .55, .32), (.3, .4, -.1, 1.45, .32), (-.2, -.7, -1.1, -1.25, .30), (1.0, -.5, 1.0, -1.3, .28)]), 140, 110, 25, line=1.6),
    'posy-2': P_(posy([(-.70, .55, .74, '#A878F2', 5, 10), (.80, .30, .84, LEMON, 6, 0), (-1.35, -.55, .60, WHITE, 5, 25), (.05, -.80, .66, '#A878F2', 5, 40)], [(-1.0, .3, -2.05, .35, .34), (.9, .2, 2.05, -.25, .34), (.1, .5, .35, 1.5, .30), (.4, -.8, 1.25, -1.25, .30), (-1.2, -.6, -1.75, -1.25, .26)]), 140, 110, 25, line=1.6),
    'posy-3': P_(posy([(0, .55, .86, PINK, 5, 0), (-1.15, -.18, .68, '#4DB2F8', 5, 20), (1.15, -.10, .70, WHITE, 5, 30), (.10, -.85, .60, LEMON, 6, 10), (1.75, .70, .46, PINK, 5, 10)], [(-.6, .4, -1.55, 1.05, .34), (.9, .6, .95, 1.55, .30), (-1.2, -.3, -2.1, -.75, .32), (.9, -.5, 1.75, -1.0, .32), (-.3, -.7, -.75, -1.35, .26)]), 140, 110, 25, line=1.6),
    'tuft-1': P_(grass(1, 7, 1.0, 1.45), 110, 80, 31, (0, .5), line=1.4),
    'tuft-2': P_(grass(4, 6, .8, 1.15), 110, 80, 38, (0, .4), line=1.4),
    'tuft-3': P_(grass(9, 9, 1.4, 1.05), 110, 80, 30, (0, .4), line=1.4),
    'stone-1': P_(stone(1, 1.0, .92, '#C9BBA6'), 110, 60, 38, (0, .05), line=1.2),
    'stone-2': P_(stone(2, 1.0, .85, '#B9AEA4'), 100, 60, 31, (0, .05), line=1.2),
    'stone-3': P_(stone(5, 1.0, .95, '#CFC0A6'), 90, 60, 26.5, (0, .05), line=1.2),
    'stone-4': P_(stone(7, 1.0, .80, '#BDB0A8'), 110, 60, 34.5, (0, .05), line=1.2),
    'hidden-1': P_(hidden(DOTS, 1, 9, 1, WHITE), 140, 130, 39, (0, .75), line=1.8),
    'hidden-2': P_(hidden(STARS, 2, -8, -1, PINK, WHITE), 140, 130, 39, (0, .75), line=1.8),
    'hidden-3': P_(hidden(ZIGS, 3, 10, -1, WHITE), 140, 130, 39, (0, .75), line=1.8),
    'hidden-4': P_(hidden(WAVES, 4, -10, 1, LEMON), 140, 130, 39, (0, .75), line=1.8),
}
