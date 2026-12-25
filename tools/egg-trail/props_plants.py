"""Egg Trail's plants, stones and small things: blossom trees, bushes, daffodils, tulips, daisies, grass, path stones, mossy boulders with
painted eggs, eggs hidden in the grass and a butterfly in parts. Toys of `tools/artkit/toy.py`.

Everything with many small parts (a crown's petals, a bush's leaves) is gathered in a `Heap` and becomes one mesh; nearly every leaf, blade and
petal is one form, `lens`: a plump closed strip about a bent spine."""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'artkit'))
from toy import *
from toy import _spline as _sp

PINK, SKY, SUN, LILAC, ORANGE, WHITE = '#FF77AE', '#2C9FF2', '#FFCF2B', '#9660E8', '#FF8B34', '#FFFFFF'
LEAF, GRASS, GRASS2, HEART, LEMON = '#5FBF2E', '#4DB52C', '#86D336', '#FFB81E', '#FFE24D'


# ---------------------------------------------------------------- the shared tools
class Heap:
    """Many small parts as one mesh."""
    def __init__(self): self.V, self.Q, self.T, self.C, self.G, self.k = [], [], [], [], [], 0

    def add(self, V, F, col, gloss=.5):
        V = np.asarray(V, float).reshape(-1, 3); n = len(V)
        for f in (F if isinstance(F, list) else [F]): (self.Q if f.shape[1] == 4 else self.T).append(np.asarray(f) + self.k)
        self.V.append(V); self.C.append(np.broadcast_to(rgb(col) if isinstance(col, str) else np.asarray(col, float).reshape(-1, 3), (n, 3))); self.G.append(np.broadcast_to(np.asarray(gloss, float), (n,))); self.k += n

    def put(self, name='heap'):
        F = ([np.vstack(self.Q)] if self.Q else []) + ([np.vstack(self.T)] if self.T else []); return mesh(name, np.vstack(self.V), F, np.vstack(self.C), np.concatenate(self.G))


def unit(v): v = np.asarray(v, float); return v / (np.linalg.norm(v, axis=-1, keepdims=True) + 1e-12)
def tint(col, t): return ladder(np.broadcast_to(rgb(col) if isinstance(col, str) else col, np.shape(t) + (3,)), t)
def lab(c): return oklab(rgb(c) if isinstance(c, str) else c)


def cloud(P, seed=0, f=2.0, n=7):
    """A soft noise about -1 to 1 at the points `P`."""
    r = np.random.default_rng(seed); K = unit(r.normal(size=(n, 3))) * f * r.uniform(.6, 1.7, (n, 1)); return np.sin(np.asarray(P) @ K.T * 2 * np.pi / 2 + r.uniform(0, 6.28, n)).sum(-1) / n ** .5 / 1.4


_TOP = np.array([1, .86, .60, .30, .10, 0, -.10, -.30, -.60, -.86, -1]); _LOW = np.array([-.80, -.40, 0, .40, .80])
_WW = np.concatenate([_TOP, _LOW]); _TH = np.concatenate([np.sqrt(np.clip(1 - _TOP ** 2, 0, 1)), -np.sqrt(1 - _LOW ** 2)])


def lens(H, P, N, W, T, col, fold=0.0, gloss=.5, rib=None, curl=0.0):
    """A plump closed strip along the points `P` (m x 3), its upper side toward `N` (one or one a point), `W` half wide and `T` half thick at each;
    `fold` lifts its edges (a leaf folded along its rib), `col` a colour, one a point, or `f(u, w)` of the way along and across; `rib` lightens the middle;
    `curl` bends its sides back, round what it covers (a tulip's petal)."""
    P = np.asarray(P, float); m = len(P); u = np.linspace(0, 1, m); D = unit(np.gradient(P, axis=0)); N = np.broadcast_to(np.asarray(N, float), (m, 3)); N = unit(N - D * (N * D).sum(-1, keepdims=True)); S = np.cross(D, N)
    W, T = [np.broadcast_to(np.asarray(x, float), (m,))[:, None] for x in (W, T)]
    V = P[:, None] + S[:, None] * (W * _WW)[..., None] + N[:, None] * (T * _TH + fold * W * np.abs(_WW) - curl * W * _WW ** 2)[..., None]; w = np.broadcast_to(_WW, V.shape[:2]); uu = np.broadcast_to(u[:, None], V.shape[:2])
    c = col(uu, w) if callable(col) else np.broadcast_to((rgb(col) if isinstance(col, str) else np.asarray(col, float)).reshape(-1, 1, 3), V.shape)
    if rib: c = ladder(c, .62 + rib * np.exp(-(w / .12) ** 2) * (np.broadcast_to(_TH, w.shape) > 0) - .05)
    k = len(_WW); g = grid(k, m); H.add(V, g, c, gloss)


def arc(a, b, lift, m=10, up=(0, 0, 1)):
    """A bow of `m` points from `a` to `b`, `lift` its height in the middle."""
    a, b = np.asarray(a, float), np.asarray(b, float); u = np.linspace(0, 1, m)[:, None]; return a + (b - a) * u + np.asarray(up, float) * lift * 4 * u * (1 - u)


def leafy(H, a, b, W, col, N=(0, -.6, .8), lift=.0, fold=.22, plump=.22, gloss=.55, rib=.24, m=12, tone=0.0):
    """A leaf from `a` to `b`, pointed, plump, its rib lighter, its root a little deeper."""
    P = arc(a, b, lift, m); u = np.linspace(0, 1, m); w = W * np.sin(np.pi * np.clip(u ** .80, 0, 1)) ** .75 * (1 - .10 * u) + 1e-3; c0 = rgb(col) if isinstance(col, str) else np.asarray(col)
    lens(H, P, N, w, np.minimum(w * plump, .5 * w + 1e-3), lambda uu, ww: ladder(np.broadcast_to(c0, uu.shape + (3,)), np.clip(.50 + tone + .16 * uu, 0, 1)), fold, gloss, rib)


def blade(H, a, d, L, W, col, droop=.4, plump=.42, tone=0.0, m=10, face=(0, -1, .25)):
    """A fat blade of grass from `a`: it goes up and bows toward `d` (x, y), `L` long, deeper at its root."""
    u = 1 - (1 - np.linspace(0, 1, m)) ** 1.5; d = np.array([d[0], d[1], 0.]); P = np.asarray(a, float) + np.array([0, 0, 1.]) * (L * (u - .38 * droop * u ** 2))[:, None] + d * (L * (.25 * u + droop * u ** 2))[:, None]; w = W * np.clip(1 - u ** 2.2, 0, 1) ** .62 * (.62 + .50 * np.sin(np.pi * np.minimum(u * 1.15, 1))) + 1e-3; c0 = rgb(col)
    lens(H, P, face, w, w * plump, lambda uu, ww: ladder(np.broadcast_to(c0, uu.shape + (3,)), np.clip(.44 + tone + .30 * uu, 0, 1)), .22, .35, .16)


def tuft(H, c, h, n=8, wide=.5, seed=1, cols=('#5CBF2C', '#A2DE45', '#7ED035'), W=.12, spread=.62, y0=.5):
    """A tuft of `n` fat blades fanning from `c`: the tall ones in the middle at the back, the low ones at the sides and in front."""
    r = np.random.default_rng(seed); q = np.linspace(-1, 1, n)
    for i in r.permutation(n):
        x = q[i] + r.uniform(-.08, .08); L = h * (1 - .34 * x * x) * r.uniform(.84, 1.1); back = r.uniform(-.12, .12) - (1 - x * x) * .9; blade(H, np.asarray(c, float) + [x * wide * .42, back * wide * y0 * .7, -.02], (x * spread * 1.2, -.12 * abs(x) - .1), L, W * h * r.uniform(.85, 1.15), cols[r.integers(len(cols))], .16 + .42 * abs(x) ** 1.4, tone=r.uniform(-.06, .08))


def skirt(H, a, b, h, step=.115, W=.085, seed=1, y=0.0, cols=('#5CBF2C', '#A2DE45', '#7ED035'), span=1.75, x0=0.0):
    """A close fringe of low blades round the near side of an oval `a` by `b`, two rows deep, no two alike: what a plant or a rock stands in."""
    r = np.random.default_rng(seed)
    for row, (k, hh) in enumerate(((.86, 1.25), (1.0, .85))):
        n = max(3, int(2 * span * k * (a + b) / 2 / step))
        for i, t in enumerate(np.linspace(-span, span, n) + r.uniform(-.03, .03, n)):
            x = math.sin(t); blade(H, (x0 + a * k * x, y - b * k * math.cos(t), -.03), (x * .75 + r.uniform(-.22, .22), -.18 * math.cos(t)), h * hh * r.uniform(.60, 1.30), W * r.uniform(.85, 1.2), cols[(i + row + (r.random() < .35)) % len(cols)], .28 + .30 * abs(x), tone=-.10 * (row == 0))


def flower(H, c, R, col, face=(0, -.72, .69), petals=5, spin=0.0, heart=HEART, cup=.10, plump=.30, root=None, point=0.0, wide=1.0, m=9, gloss=.55, button=.27):
    """An open flower: `petals` plump petals about a domed button; `root` the petals' colour at the middle, `point` 0 round to 1 pointed tips."""
    f = unit(face); x = unit(np.cross([0, 0, 1.] if abs(f[2]) < .97 else [0, 1., 0], f)); y = np.cross(f, x); u = np.linspace(0, 1, m); c = np.asarray(c, float); s = (1 - np.cos(np.pi * u)) / 2
    wmax = R * min(.62 * math.tan(math.pi / petals) * 1.04, .55) * wide; round_ = np.sqrt(np.clip(1 - (2 * s - 1) ** 2, 0, 1)) ** .85 * (.55 + .60 * s ** 1.2); sharp = np.sin(np.pi * s ** .8) ** .9; w = wmax * (round_ * (1 - point) + sharp * point) + 1e-3; a0, b0 = lab(col), lab(root or ('#FFC531' if col == LEMON else tint(col, np.array(.40))))
    for i in range(petals):
        t = 2 * math.pi * i / petals + math.radians(spin) + math.pi / 2; d = x * math.cos(t) + y * math.sin(t); P = c + d * (R * (.06 + .94 * s))[:, None] + f * (R * (cup * s ** 2 + .015 * (i % 2)))[:, None]
        def paint(uu, ww): k = np.clip(1 - uu / .62, 0, 1)[..., None] ** 1.3; cc = unlab(a0 * (1 - k) + b0 * k); return ladder(cc, .64 + .10 * np.clip(uu, 0, 1) - .34 * np.clip(np.abs(ww) - .62, 0, 1) / .38 * (uu < .93) - .5 * (_TH < 0))
        lens(H, P, f, w, np.minimum(R * plump * .5, w * .75), paint, 0, gloss)
    dome(H, c + f * R * .08, f, R * button, R * button * .85, heart)


def dome(H, c, f, r, h, col, gloss=1.0, n=14):
    """A button: half a ball looking toward `f`."""
    f = unit(f); x = unit(np.cross([0, 0, 1.] if abs(f[2]) < .97 else [0, 1., 0], f)); y = np.cross(f, x); v = np.linspace(-.35, np.pi / 2 - .02, 8)[:, None]; a = np.linspace(0, 2 * np.pi, n, endpoint=False); V = np.asarray(c, float) + (r * np.cos(v) * np.cos(a))[..., None] * x + (r * np.cos(v) * np.sin(a))[..., None] * y + (h * np.sin(v) * np.ones(n))[..., None] * f
    H.add(V, grid(n, 8), tint(col, .46 + .26 * np.clip(np.sin(v), 0, 1) * np.ones(n)), gloss)


def orb(H, c, r, col, n=24, warp=None, gloss=.4, tone=None, floor=None):
    """A ball in a heap; `warp(D)` its radius a direction, `tone(D)` its light a direction."""
    v = np.linspace(1e-3, np.pi - 1e-3, n); a = np.linspace(0, 2 * np.pi, 2 * n, endpoint=False); D = np.stack([np.sin(v)[:, None] * np.sin(a), -np.sin(v)[:, None] * np.cos(a), np.broadcast_to(-np.cos(v)[:, None], (n, 2 * n))], -1).reshape(-1, 3); V = D * np.asarray(r, float); V = V * warp(D)[:, None] if warp else V
    if floor is not None: V[:, 2] = np.maximum(V[:, 2], floor)
    H.add(V + np.asarray(c, float), grid(2 * n, n), tint(col, tone(D)) if tone else col, gloss)


def sphere(n):
    """`n` even directions."""
    i = np.arange(n) + .5; z = 1 - 2 * i / n; a = np.pi * (1 + 5 ** .5) * i; q = np.sqrt(1 - z * z); return np.stack([q * np.cos(a), q * np.sin(a), z], -1)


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
def scales(balls, step, front=.40, inside=.93, floor=.02, seed=1):
    """Places all over some balls (centre, half sizes): (place, its normal, which ball, a random number), about `step` apart, none behind or inside another ball."""
    r = np.random.default_rng(seed); out = []
    for b, (c, q) in enumerate(balls):
        c, q = np.asarray(c, float), np.broadcast_to(np.asarray(q, float), (3,)); n = int(4 * np.pi * (q.mean() / step) ** 2); D = sphere(n); D = D @ np.linalg.qr(r.normal(size=(3, 3)))[0]
        for d in D:
            p = c + d * q; f = unit(d / q)
            if f[1] > front or p[2] < floor or any(np.linalg.norm((p - np.asarray(c2)) / q2) < inside for k, (c2, q2) in enumerate(balls) if k != b): continue
            out.append((p, f, b, r.random()))
    return out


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
def stem(H, a, b, r=.05, bow=(0, 0, 0), col='#5CB531', m=14):
    a, b, bow = [np.asarray(x, float) for x in (a, b, bow)]; u = np.linspace(0, 1, m)[:, None]; P = a + (b - a) * u + bow * 4 * u * (1 - u); V, F = tube(P, r, 10); H.add(V, F, tint(col, np.concatenate([np.repeat(np.linspace(.45, .70, m), 10), [.5, .6]])), .4); return P


def strap(H, a, d, L, W, col, droop=.35, tone=0.0): blade(H, a, d, L, W, col, droop, .30, tone, 14)


def daffodil(H, c, R, face, spin=0.0):
    """Six broad pointed petals and a ruffled orange trumpet."""
    f = unit(face); flower(H, c, R, '#FFE14A', f, 6, spin, '#F28A12', .10, .26, '#FFC21F', .80, 1.12, 16, .6, .20); x = unit(np.cross([0, 0, 1.], f)); y = np.cross(f, x); nu = 72; a = np.linspace(0, 2 * np.pi, nu, endpoint=False)
    # the trumpet: its outside to the lip, over the lip and down inside
    prof = [(.25, .02, .40), (.29, .12, .52), (.31, .26, .60), (.335, .40, .66), (.40, .50, .72), (.465, .54, .70), (.455, .58, .74), (.39, .56, .60), (.31, .44, .50), (.25, .28, .34), (.20, .12, .22), (.001, .06, .14)]; q = np.linspace(0, len(prof) - 1, 45); pr = np.stack([_sp(np.array([p[k] for p in prof]), q) for k in range(3)], -1); ruff = np.exp(-((pr[:, 0] - .46) / .085) ** 2)[:, None]
    rad = R * pr[:, :1] * (1 + .11 * ruff * np.cos(9 * a)); hi = R * (pr[:, 1:2] + .035 * ruff * np.cos(9 * a + 1.2)); V = np.asarray(c, float) + (rad * np.cos(a))[..., None] * x + (rad * np.sin(a))[..., None] * y + (hi * np.ones(nu))[..., None] * f
    H.add(V, grid(nu, 45), tint('#FF8D16', np.clip(pr[:, 2:] - .06 * np.cos(9 * a) * ruff, 0, 1)), .8); dome(H, np.asarray(c, float) + f * R * .20, f, R * .10, R * .20, '#FFE66B', .6)


def tulip(H, c, R, col, lean=(0, 0), spin=0.0):
    """A plump cup of six petals, `R` half wide, its foot at `c`."""
    c = np.asarray(c, float); ax = unit([lean[0], lean[1], 1.]); x = unit(np.cross([0, 1., 0], ax)); y = np.cross(ax, x); m = 16; u = np.linspace(0, 1, m)
    def petal(t, big, out, tone, flare=0.0):
        d = x * math.sin(t) - y * math.cos(t); prof = np.sin(np.pi * np.clip(.06 + .62 * u, 0, 1)) ** .8; rad = R * out * prof * (1 - .10 * u) + R * flare * u ** 4; h = R * 2.15 * big * u; P = c + d * rad[:, None] + ax * h[:, None]; N = unit(np.gradient(P, axis=0)); N = np.cross(N, np.cross(d, N)); N = np.where((N @ d)[:, None] < 0, -N, N)
        w = R * .74 * np.sin(np.pi * np.clip(u * .90 + .055, 0, 1) ** .92) ** .62 + 1e-3; w[-1] = 1e-3; lens(H, P, N, w, np.minimum(R * .11, w * .5), lambda uu, ww: ladder(np.broadcast_to(rgb(col), uu.shape + (3,)), np.clip(tone + .16 * uu - .16 * np.clip(np.abs(ww) - .6, 0, 1) / .4 + .10 * np.exp(-(ww / .12) ** 2) - .12 * (_TH < 0), 0, 1)), 0, .8, curl=.42)
    s0 = math.radians(spin)
    for k in (math.pi, math.pi / 3, -math.pi / 3): petal(s0 + k, 1.0, .84, .46)
    for k in (2 * math.pi / 3, -2 * math.pi / 3): petal(s0 + k, .97, .96, .52, .04)
    petal(s0, .92, 1.0, .60, .02); orb(H, c + ax * R * .10, R * .40, '#6CC238', 16)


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
def boulder(c, q, col, seed, moss=.55, n=100, faces=13, hard=22, rot=0.0, marks=()):
    """A boulder: a ball cut by planes, its edges worn round, each face its own tone; moss lies on what looks up."""
    r = np.random.default_rng(seed); M = sphere(faces) @ np.linalg.qr(r.normal(size=(3, 3)))[0]; h = r.uniform(.84, 1.0, faces); tone = r.permutation(np.linspace(-.085, .085, faces)); v = np.linspace(1e-3, np.pi - 1e-3, n); a = np.linspace(0, 2 * np.pi, 2 * n, endpoint=False); D = np.stack([np.sin(v)[:, None] * np.sin(a), -np.sin(v)[:, None] * np.cos(a), np.broadcast_to(-np.cos(v)[:, None], (n, 2 * n))], -1).reshape(-1, 3)
    k = np.clip(D @ M.T / h, 0, None) ** hard; R = k.sum(-1) ** (-1 / hard); R = .75 * R + .25 * np.median(R); k = k ** 2; face = (k * tone).sum(-1) / k.sum(-1); V = D * R[:, None]; V = turn(V, 0, 0, rot); q = np.asarray(q, float); n1, n2 = cloud(V, seed + 1, 1.2), cloud(V, seed + 2, 5.0); V = V * (1 + .012 * n1 + .004 * n2)[:, None]
    g = grid(2 * n, n); nb = np.zeros_like(V); e1, e2 = V[g[:, 1]] - V[g[:, 0]], V[g[:, 3]] - V[g[:, 0]]; fn = np.cross(e1, e2)
    for i in range(4): np.add.at(nb, g[:, i], fn)
    nb = unit(nb); nb = np.where((nb * D).sum(-1, keepdims=True) < 0, -nb, nb); light = .60 + face * 1.6 + .04 * n1 + .025 * n2
    for z in unit(r.normal(size=(26, 3))): h = np.exp(-(np.linalg.norm(D - z, axis=1) / r.uniform(.045, .10)) ** 4); light = light - .07 * h * (1 if r.random() < .6 else -1); V = V - nb * (h * .012)[:, None]
    # a crack and a few chips on its near side: a dark hollow, a bright lower lip
    for x0, z0, x1, z1, w in marks: x, z = V[:, 0], V[:, 2]; t = np.clip(((x - x0) * (x1 - x0) + (z - z0) * (z1 - z0)) / ((x1 - x0) ** 2 + (z1 - z0) ** 2), 0, 1); jag = .045 * (np.abs((t * 2.2) % 2 - 1) - .5); d = np.hypot(x - x0 - t * (x1 - x0) - jag, z - z0 - t * (z1 - z0)) / (w * (1.15 - .8 * t)); e = np.where(V[:, 1] < 0, np.exp(-d ** 4), 0); d2 = np.hypot(x - x0 - t * (x1 - x0) - jag - .6 * w, z - z0 - t * (z1 - z0) + .9 * w) / w; light = light - .34 * e + .15 * np.where(V[:, 1] < 0, np.exp(-d2 ** 4), 0) * (1 - e); V = V - nb * (e * .035)[:, None]
    cc = tint(col, np.clip(light, 0, 1)); gl = np.full(len(V), .05)
    if moss: d = nb[:, 2] * .6 + V[:, 2] * .5 + .16 * cloud(V, seed + 5, 2.4) + .02 * cloud(V, seed + 6, 6) - moss; e = np.clip(d / .13, 0, 1); lift = .055 * np.sqrt(1 - (1 - e) ** 2) + .022 * e * cloud(V, seed + 8, 8.0); m = np.clip(d / .02 + .5, 0, 1)[:, None]; V = V + nb * lift[:, None]; mc = tint('#8FD038', np.clip(.58 + .10 * cloud(V, seed + 9, 7) + .10 * e - .22 * (1 - np.clip(d / .09, 0, 1)), 0, 1)); cc = cc * (1 - m) + mc * m; gl = gl * (1 - .6 * m[:, 0])
    return mesh('boulder', V * q + np.asarray(c, float), g, cc, gl)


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
def limb(H, P, R, lobes=5, twist=1.4, flare=0.0, amp=.12, col='#A9683A', nu=96, m=70, knot=None, seed=1, phase=None):
    """A bough or a trunk along `P`: its section lobed and twisting as it climbs (a sinew a lobe), its foot spreading into roots by `flare`."""
    P = np.asarray(P, float); q = np.linspace(0, len(P) - 1, m); C = np.stack([_sp(P[:, k], q) for k in range(3)], -1); R = _sp(np.asarray(R, float), q); u = np.linspace(0, 1, m); D = unit(np.gradient(C, axis=0)); X = unit(np.cross([0, 1., 0], D)); Y = np.cross(D, X); a = np.linspace(0, 2 * np.pi, nu, endpoint=False); A, U = np.meshgrid(a, u)
    foot = np.exp(-(U / .16) ** 1.5) * flare; ph = lobes * (A - twist * U * 2 * np.pi / lobes * 1.6) + (seed if phase is None else phase); ridge = np.cos(ph); r = R[:, None] * (1 + amp * ridge + foot * (.55 + .85 * np.clip(ridge, -.2, 1))); fine = np.sin(ph * 2 + 9 * U + 1.5 * np.sin(7 * U)); r = r * (1 + .015 * fine); t = .56 + .15 * ridge - .11 * (fine > .86) + .05 * cloud(np.stack([np.cos(A), np.sin(A), U * 4], -1), seed, 1.2) - .16 * np.clip(1 - U / .10, 0, 1) * (flare > 0)
    if knot: a0, u0, w = knot; L = np.linalg.norm(np.diff(C, axis=0), axis=1).sum(); dx = ((A - a0 + np.pi) % (2 * np.pi) - np.pi) * R[:, None]; dy = (U - u0) * L; d = np.hypot(dx, dy * .80) / w; k = np.exp(-(d / 1.0) ** 6); r = r + k * w * .22 * np.cos(np.clip(d, 0, 1) * 2 * np.pi * 1.0 + np.pi); t = t * (1 - k) + k * (.50 + .20 * np.cos(np.clip(d, 0, 1.0) * 2 * np.pi * 1.5 + np.pi))
    V = C[:, None] + (r * np.cos(A))[..., None] * X[:, None] + (r * np.sin(A))[..., None] * Y[:, None]; H.add(V, grid(nu, m), tint(col, np.clip(t, 0, 1)), .10)


def crown(H, clumps, cols, deep, blossoms, hearts, step=.150, size=.30, seed=2, leaves=False, low=.30):
    """A blossom crown: soft clumps, each a rosette of round petals about its own front, small whole flowers standing on them."""
    r = np.random.default_rng(seed)
    for c, q in clumps: orb(H, c, np.asarray(q) * .95, deep, 20, gloss=.1)
    # whole flowers, evenly over what is seen, some with a leaf or two tucked under them
    spots = [(p, f, t) for p, f, b, t in scales(clumps, .40, .05, 1.13, seed=seed + 5) if f[2] > -.30]
    pole = unit([-.18, -.60, .78])
    for p, f, b, t in scales(clumps, step, .45, seed=seed):
        away = f - pole * (f @ pole); away = away - f * (away @ f); d = unit(away + unit(np.cross(f, pole)) * r.uniform(-.5, .5)); L = size * r.uniform(.85, 1.15); light = np.clip(.5 + .5 * (f @ pole), 0, 1); own = np.clip((p[2] - (clumps[b][0][2] - clumps[b][1][2])) / (2 * clumps[b][1][2]), 0, 1); m = 9; u = np.linspace(0, 1, m); s = (1 - np.cos(np.pi * u)) / 2; w = L * .44 * np.sqrt(np.clip(1 - (2 * s - 1) ** 2, 0, 1)) * (.60 + .55 * s) + 1e-3
        P = p - d * L * .5 + (d * L * s[:, None]) + f * (.02 + .10 * s ** 2 * L / .3)[:, None]; k = int(np.clip((own * .8 + light * .2) * len(cols) + r.uniform(-.55, .55), 0, len(cols) - 1)); tone = low + (.66 - low) * own ** .8 + r.uniform(-.03, .03); lens(H, P, f, w, np.minimum(L * .13, w * .7), lambda uu, ww, k=k, tone=tone: ladder(np.broadcast_to(rgb(cols[k]), uu.shape + (3,)), np.clip(tone + .16 * uu - .10 * np.clip(np.abs(ww) - .6, 0, 1) / .4, 0, 1)), 0, .30)
    for i, (p, f, t) in enumerate(spots):
        R = .155 * (.85 + .35 * t); side = unit(np.cross(f, [0, 0, 1.])); down = np.cross(side, f)
        for g in ((), (.5 + t,), (2.4 + t, .1 - t))[i % 3] if leaves else (): d = side * math.cos(g) - down * math.sin(g) * .8; leafy(H, p + f * .11 + d * R * .3, p + f * .13 + d * R * 2.1, .105, '#7ACB3A', f, .03, .2, .26, .2, .26, 10)
        flower(H, p + f * .145, R, blossoms[i % len(blossoms)], unit(f + [0, -.35, .1]), 5, 360 * t, hearts, .14, .40, m=9, button=.30)


def cushion(H, a, b, seed=1, high=.26):
    """The grass a tree stands in: a low mound, light on its top, fat blades hanging over its near edge."""
    r = np.random.default_rng(seed); orb(H, (0, 0, 0), (a, b, high), '#78CC34', 30, lambda D: 1 + .035 * cloud(D, seed, 3), .10, lambda D: np.clip(.56 + .08 * cloud(D, seed + 1, 4) + .16 * D[:, 2], 0, 1), 0.0)
    skirt(H, a * 1.0, b, .27, seed=seed, W=.085, span=1.45)
    for x, y, L in ((-.72, -.20, .30), (-.55, -.34, .24), (.80, -.16, .30), (.60, -.30, .24), (-.86, .0, .22), (.34, -.44, .24), (-.05, -.52, .22), (-.30, -.46, .2)):
        for k in (-1, 0, 1): blade(H, (a * x + .05 * k, b * y - .02 * (k == 0), .16 - .10 * x * x), (k * .8, -.1), L * (1 - .25 * abs(k)), .07, ('#5CBF2C', '#A2DE45', '#7ED035')[k + 1], .3)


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
