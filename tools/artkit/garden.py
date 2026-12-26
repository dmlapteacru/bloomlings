"""Garden: plants, grass, stones and greenery out of `forms.py`. Lifted from the Easter map's props (2026-12-25). `from garden import *` brings `forms` and `toy`.

    into a Heap `H` (one mesh for a whole plant)
        lens (THE form: a plump closed strip along a bent spine; every leaf, blade and petal), leafy, blade, tuft, flower, tulip, daffodil, stem, strap, dome, orb
        skirt       the two-row fringe where a thing stands in the grass: every house, sign and stone needs one (in snow or sand: `drift`, below)
        scales      evenly spaced places with normals over balls: leaves, petals, feathers, shingles; crown (a tree's), cushion (its mound), limb (its trunk)
    as objects of their own (each returns what it made)
        drift       soft heaps of snow (or sand, earth) run together, what a thing stands in there: `bank` gives the heaps behind it and before it, two parts of the prop
        turf        the lush mound with a lobed edge under a building; `bare(x, y)` keeps grass out of what stands on it (`inside` writes it for a turned house)
        tufts, rosettes, foliage, garland, wreath, flowers, rose, pot, frond (a leaf showing its broad side; `vein=False` a feather), straw
        boulder     a mossy stone cut by planes (try seeds, about one in three is good), pebble

Leaves and petals placed further apart than their own width look like teeth; flowers stand .3-.45 in front of a garland or its leaves poke through them."""
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from forms import *
from forms import _sp


# ---------------------------------------------------------------- into a Heap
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


def dome(H, c, f, r, h, col, gloss=1.0, n=14):
    """A button: half a ball looking toward `f`."""
    f = unit(f); x = unit(np.cross([0, 0, 1.] if abs(f[2]) < .97 else [0, 1., 0], f)); y = np.cross(f, x); v = np.linspace(-.35, np.pi / 2 - .02, 8)[:, None]; a = np.linspace(0, 2 * np.pi, n, endpoint=False); V = np.asarray(c, float) + (r * np.cos(v) * np.cos(a))[..., None] * x + (r * np.cos(v) * np.sin(a))[..., None] * y + (h * np.sin(v) * np.ones(n))[..., None] * f
    H.add(V, grid(n, 8), tint(col, .46 + .26 * np.clip(np.sin(v), 0, 1) * np.ones(n)), gloss)


def orb(H, c, r, col, n=24, warp=None, gloss=.4, tone=None, floor=None):
    """A ball in a heap; `warp(D)` its radius a direction, `tone(D)` its light a direction."""
    v = np.linspace(1e-3, np.pi - 1e-3, n); a = np.linspace(0, 2 * np.pi, 2 * n, endpoint=False); D = np.stack([np.sin(v)[:, None] * np.sin(a), -np.sin(v)[:, None] * np.cos(a), np.broadcast_to(-np.cos(v)[:, None], (n, 2 * n))], -1).reshape(-1, 3); V = D * np.asarray(r, float); V = V * warp(D)[:, None] if warp else V
    if floor is not None: V[:, 2] = np.maximum(V[:, 2], floor)
    H.add(V + np.asarray(c, float), grid(2 * n, n), tint(col, tone(D)) if tone else col, gloss)


def flower(H, c, R, col, face=(0, -.72, .69), petals=5, spin=0.0, heart=HEART, cup=.10, plump=.30, root=None, point=0.0, wide=1.0, m=9, gloss=.55, button=.27):
    """An open flower: `petals` plump petals about a domed button; `root` the petals' colour at the middle, `point` 0 round to 1 pointed tips."""
    f = unit(face); x = unit(np.cross([0, 0, 1.] if abs(f[2]) < .97 else [0, 1., 0], f)); y = np.cross(f, x); u = np.linspace(0, 1, m); c = np.asarray(c, float); s = (1 - np.cos(np.pi * u)) / 2
    wmax = R * min(.62 * math.tan(math.pi / petals) * 1.04, .55) * wide; round_ = np.sqrt(np.clip(1 - (2 * s - 1) ** 2, 0, 1)) ** .85 * (.55 + .60 * s ** 1.2); sharp = np.sin(np.pi * s ** .8) ** .9; w = wmax * (round_ * (1 - point) + sharp * point) + 1e-3; a0, b0 = lab(col), lab(root or ('#FFC531' if col == LEMON else tint(col, np.array(.40))))
    for i in range(petals):
        t = 2 * math.pi * i / petals + math.radians(spin) + math.pi / 2; d = x * math.cos(t) + y * math.sin(t); P = c + d * (R * (.06 + .94 * s))[:, None] + f * (R * (cup * s ** 2 + .015 * (i % 2)))[:, None]
        def paint(uu, ww): k = np.clip(1 - uu / .62, 0, 1)[..., None] ** 1.3; cc = unlab(a0 * (1 - k) + b0 * k); return ladder(cc, .64 + .10 * np.clip(uu, 0, 1) - .34 * np.clip(np.abs(ww) - .62, 0, 1) / .38 * (uu < .93) - .5 * (_TH < 0))
        lens(H, P, f, w, np.minimum(R * plump * .5, w * .75), paint, 0, gloss)
    dome(H, c + f * R * .08, f, R * button, R * button * .85, heart)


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


def sphere(n):
    """`n` even directions."""
    i = np.arange(n) + .5; z = 1 - 2 * i / n; a = np.pi * (1 + 5 ** .5) * i; q = np.sqrt(1 - z * z); return np.stack([q * np.cos(a), q * np.sin(a), z], -1)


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


# ---------------------------------------------------------------- greenery as objects
def ribbon(P, D, L, W, col, bend=(0, 0, -.2), root=-.28, tip=.14, rows=6, ridge=.45, sharp=.75, jag=None):
    """Blades of grass or thin leaves, one at each of `P`, growing along `D` (unit), `L` long, `W` half wide; `bend` (one or one a blade, a share of
    L) pulls the tip. `col` n x 3. Each is a folded ribbon turned to the viewer. Returns points, quads, colours."""
    P, D = np.asarray(P, float), np.asarray(D, float); n = len(P); L, W = [np.broadcast_to(np.asarray(q, float), (n,)) for q in (L, W)]; t = np.linspace(0, 1, rows); B = np.broadcast_to(np.asarray(bend, float), (n, 3))
    mid = P[:, None] + D[:, None] * (L[:, None] * t)[..., None] + B[:, None] * (L[:, None] * t ** 2)[..., None]; T = np.gradient(mid, axis=1); T /= np.linalg.norm(T, axis=-1, keepdims=True) + 1e-9
    view = np.array([0, -math.cos(math.radians(PITCH)), math.sin(math.radians(PITCH))]); S = np.cross(T, view); S /= np.linalg.norm(S, axis=-1, keepdims=True) + 1e-9; N = np.cross(S, T); w = (W[:, None] * (.62 + .9 * t) * (1 - t) ** sharp + 1e-4)[..., None]
    V = np.stack([mid - S * w, mid + N * w * ridge, mid + S * w], 2).reshape(-1, 3); one = grid(3, rows, wrap=False); F = (one[None] + (np.arange(n) * rows * 3)[:, None, None]).reshape(-1, 4)
    c = np.broadcast_to(np.asarray(col, float)[:, None], (n, rows * 3, 3)); lt = np.repeat(root + (tip - root) * t, 3) + np.tile([-.05, .06, 0], rows); return V, F, ladder(c, .62 + np.broadcast_to(lt, (n, rows * 3))).reshape(-1, 3)


def leaves(P, D, N, L, W, col, dome=.22, fold=.16, lt=0.0, rows=8, heap=None, gloss=.09, vein=.16):
    """Plump single leaves, one at each of `P`, pointing along `D`, their upper face toward `N`; `col` n x 3, `lt` a leaf's own lightness."""
    P, D, N = [np.asarray(q, float) for q in (P, D, N)]; n = len(P); L, W, lt = [np.broadcast_to(np.asarray(q, float), (n,)) for q in (L, W, lt)]; D = D / np.linalg.norm(D, axis=1, keepdims=True); S = np.cross(D, N); S /= np.linalg.norm(S, axis=1, keepdims=True) + 1e-9; U = np.cross(S, D)
    t = np.linspace(0, 1, rows); w = np.linspace(-1, 1, 7); prof = np.sin(np.pi * t ** .80) ** .75 * (1 - .12 * t) + .02
    a = (L[:, None] * t)[..., None, None] * D[:, None, None]; b = (W[:, None, None] * prof[None, :, None] * w[None, None])[..., None] * S[:, None, None]; up = L[:, None, None] * dome * (np.sin(np.pi * (t * .55 + .22)) - .64)[None, :, None] - W[:, None, None] * prof[None, :, None] * (fold * -np.abs(w) + .42 * w * w)[None, None]
    V = (P[:, None, None] + a + b + up[..., None] * U[:, None, None]).reshape(-1, 3); one = grid(7, rows, wrap=False); F = (one[None] + (np.arange(n) * rows * 7)[:, None, None]).reshape(-1, 4)
    k = -.13 + .20 * t[:, None] + vein * np.exp(-(w / .16) ** 2)[None] * (1 - t[:, None]) ** .4 - .10 * np.abs(w)[None] ** 3; c = ladder(np.broadcast_to(np.asarray(col, float)[:, None], (n, rows * 7, 3)), .62 + lt[:, None] + k.reshape(1, -1)); heap.add(V, F, c.reshape(-1, 3), gloss)


def turf(rx, ry, top=0.0, deep=.42, seed=1, at=(0, 0), bare=None, dens=120, lobes=13, blade=1.15):
    """A cushion of lush grass, its top at `top`, its uneven edge hanging over `deep`: a mound, short blades on it and longer locks round its rim.
    `bare(x, y)` tells where nothing need grow (under a stone)."""
    r = np.random.default_rng(seed); ph = r.uniform(0, 6.28, 4); nu, nv = 150, 26; th = np.linspace(0, 2 * np.pi, nu, endpoint=False)
    def wob(a): return 1 + .035 * np.sin(2 * a + ph[0]) + .03 * np.sin(3 * a + ph[1]) + .022 * np.sin(5 * a + ph[2])
    def phase(a): return (a * lobes / (2 * np.pi) + .35 * np.sin(2 * a + ph[3]) + .25 * np.sin(5 * a + ph[1])) % 1
    def lobe(a): q = phase(a); return np.sqrt(np.clip(1 - (2 * q - 1) ** 2, 0, 1))
    pr = np.array([(0, 0), (.45, -.01), (.74, -.06), (.88, -.17), (.965, -.38), (.985, -.62), (.94, -.86), (.80, -1.0)]); q = np.linspace(0, len(pr) - 1, nv); R, Z = _sp(pr[:, 0], q), _sp(pr[:, 1], q)
    def surf(R, Z, a): lb = lobe(a); w = wob(a) * (1 + .035 * (lb - .5) * np.clip(-Z * 3, 0, 1)); return np.stack([at[0] + rx * R * w * np.sin(a), at[1] - ry * R * w * np.cos(a), top + deep * Z * (.74 + .36 * lb)], -1)
    V = surf(R[:, None], Z[:, None], th[None]); c = tone('#7FCB2E', np.broadcast_to((-.05 + .33 * Z)[:, None], (nv, nu))); mound = mesh('mound', V.reshape(-1, 3), grid(nu, nv), c.reshape(-1, 3), .1)
    # the top's blades
    n = int(dens * rx * ry * np.pi / blade ** 2); a = r.uniform(0, 2 * np.pi, n); s = np.sqrt(r.random(n)) * .985; i = np.interp(s, R[:nv // 2], np.arange(nv // 2)); z = np.interp(s, R[:nv // 2], Z[:nv // 2]); P = surf(s, z, a); keep = np.ones(n, bool) if bare is None else ~bare(P[:, 0], P[:, 1]); P, a, s = P[keep], a[keep], s[keep]; n = len(P)
    o = np.argsort(-P[:, 1]); P, a, s = P[o], a[o], s[o]; patch = np.sin(P[:, 0] * 2.3 + ph[0]) * np.cos(P[:, 1] * 2.9 + ph[1]); D = np.stack([np.sin(a) * s * .45 + r.normal(0, .30, n), -np.cos(a) * s * .35 + r.normal(0, .15, n), np.ones(n)], -1); D /= np.linalg.norm(D, axis=1, keepdims=True)
    G = np.array([rgb('#86D437'), rgb('#A2DF45'), rgb('#6BC734')]); col = G[np.clip(np.round(1 + .8 * patch + r.normal(0, .45, n)).astype(int), 0, 2)]
    h = Heap(.6); h.add(*ribbon(P - D * .03, D, r.uniform(.13, .21, n) * blade, r.uniform(.026, .040, n) * blade, col, bend=np.stack([D[:, 0] * .4, D[:, 1] * .2, np.full(n, -.12)], -1), root=-.17, tip=.09), .04)
    # the rim's locks, from the lower ones out to the upper ones: each leans to the middle of its lobe, the longest there, so they gather in tufts
    rows = np.array([(-.66, .22, .062, 1.0, -.15, 52), (-.50, .23, .066, .85, -.09, 54), (-.34, .23, .066, .62, -.04, 54), (-.21, .22, .062, .30, .0, 54), (-.12, .21, .058, .0, .02, 54), (-.06, .20, .052, -.22, .04, 52), (-.03, .18, .048, -.45, .05, 46)])
    fall = np.clip(-np.gradient(Z) * deep / np.maximum(np.gradient(R) * ry, 1e-3), 0, 2)      # the slope at each ring: a lock steeper than it would dive into the mound
    k = max(7, int(round(7 * (ry / 1.6) ** .8 / blade * 1.1)))      # a wider cushion needs more rows to cover the same slope
    for lv, L, W, down, dk, m in np.stack([np.interp(np.linspace(0, 6, k), np.arange(7), rows[:, i]) for i in range(6)], -1):
        m = int(m * (rx + ry) / 2); a = np.linspace(0, 2 * np.pi, m, endpoint=False) + r.uniform(-.4, .4, m) * 2 * np.pi / m; lb, q = lobe(a), phase(a); P = surf(np.full(m, np.interp(-lv, -Z, R)) * .975, np.full(m, lv), a) + [0, 0, .02]; back = np.clip(-np.cos(a) * 1.4, 0, 1); sl = np.interp(-lv, -Z, fall); dn = min(down, sl * .9 - .08) * (1 - back); side = -(2 * q - 1) * .42 * (1 - back); D = np.stack([np.sin(a) * (1 - .35 * dn) + np.cos(a) * side, -np.cos(a) * (1 - .35 * dn) + np.sin(a) * side, -dn + back * .9], -1) + r.normal(0, .09, (m, 3)); D /= np.linalg.norm(D, axis=1, keepdims=True); grow = 1 - .42 * (1 - lb) * (1 - back)
        col = G[r.integers(3, size=m)]; h.add(*ribbon(P, D, L * grow * r.uniform(.85, 1.2, m) * blade, W * r.uniform(.85, 1.2, m) * blade, ladder(col, np.full(m, .62 + dk)), bend=np.stack([np.zeros(m), np.zeros(m), (-.42 + .10 * (down > .5)) * min(1, sl / .5) * (1 - back)], -1), root=-.24, tip=.12, ridge=.6, sharp=.55), .04)
    return [mound, h.done('turf')]


def inside(z, x0, x1, y0, y1):
    """Whether a ground point is in the rectangle of a house turned by `z` degrees: for a cushion's `bare`."""
    c, q = math.cos(math.radians(z)), math.sin(math.radians(z)); return lambda x, y: (x * c + y * q > x0) & (x * c + y * q < x1) & (y * c - x * q > y0) & (y * c - x * q < y1)


def tufts(points, h=.3, seed=2, n=6, col='#6CC530', w=.13):
    """Standing tufts of broad blades at `points`."""
    r = np.random.default_rng(seed); P, D, L = [], [], []
    for p in points:
        for j in range(n): a = (j + .5) / n * 2 - 1 + r.uniform(-.12, .12); P.append((p[0] + a * h * .20, p[1] + r.uniform(-.03, .03), p[2] - .03)); D.append((a * .75, r.uniform(-.25, .1), 1.0)); L.append(h * (1.1 - .42 * abs(a)) * r.uniform(.85, 1.12))
    D = np.array(D); D /= np.linalg.norm(D, axis=1, keepdims=True); m = len(P); L = np.array(L); H = Heap(.6); H.add(*ribbon(P, D, L, L * w, pick(r, [col, '#8AD338', '#55B531'], m), bend=np.stack([D[:, 0] * .5, D[:, 1] * .3, np.full(m, -.18)], -1), rows=8, sharp=.6), .3); return H.done('tuft')


def rosettes(points, seed=3, L=.34, cols=GREENS, n=8, lift=.34, heap=None):
    """Leaves in a ring about each of `points` (x, y, z[, scale]): the green a flower sits in."""
    r = np.random.default_rng(seed); h = heap or Heap(.6); P, D, N, S = [], [], [], []
    for p in points:
        s = p[3] if len(p) > 3 else 1; a0 = r.uniform(0, 6.28)
        for j in range(n): a = a0 + 2 * math.pi * j / n + r.uniform(-.2, .2); u = r.uniform(.6, 1.2) * lift; P.append((p[0] + .05 * s * math.sin(a), p[1] - .05 * s * math.cos(a), p[2])); D.append((math.sin(a), -.8 * math.cos(a), u)); N.append((-math.sin(a) * u * .7, math.cos(a) * u * .7 - .55, 1.0)); S.append(L * s * r.uniform(.8, 1.15))
    S = np.array(S); m = len(P); leaves(P, D, N, S, S * .30, pick(r, cols, m), lt=r.uniform(-.10, .08, m), heap=h); return h if heap else h.done('leaves')


def foliage(balls, leaf=.24, dens=26, seed=4, cols=GREENS, flat=1.0):
    """Bushes: leaves laid like shingles over the balls (x, y, z, rx, ry, rz), light above and deep below, dark green within."""
    r = np.random.default_rng(seed); h = Heap(.6); cores = []; balls = [np.asarray(b, float) for b in balls]; zs = [b[2] - b[5] for b in balls], [b[2] + b[5] for b in balls]; lo, hi = min(zs[0]), max(zs[1])
    for b in balls:
        area = (b[3] * b[5] + b[3] * b[4] + b[4] * b[5]) * 4.2; n = int(2.6 * dens * area / (leaf / .24) ** 2); i = np.arange(n) + .5; f = np.arccos(1 - 2 * i / n); g = np.pi * (1 + 5 ** .5) * i; U = np.stack([np.sin(f) * np.cos(g), np.sin(f) * np.sin(g), np.cos(f)], -1); U += r.normal(0, .06, U.shape); U /= np.linalg.norm(U, axis=1, keepdims=True); U = U[(U[:, 1] < .45) & (U[:, 2] > -.75)]
        P = b[:3] + U * b[3:] * r.uniform(.86, 1.0, (len(U), 1)); ok = np.ones(len(P), bool)
        for o in balls:
            if o is not b: ok &= (((P - o[:3]) / (o[3:] * .88)) ** 2).sum(1) > 1
        P, U = P[ok], U[ok]; m = len(P); N = U / b[3:]; N /= np.linalg.norm(N, axis=1, keepdims=True); dn = np.array([0, 0, -1.]) + r.normal(0, .45, (m, 3)); top = np.clip(N[:, 2:], 0, 1) ** 2; D = dn - N * (dn * N).sum(1)[:, None]; D /= np.linalg.norm(D, axis=1, keepdims=True) + 1e-6; D = D + N * (.42 * flat); S = leaf * r.uniform(.8, 1.2, m)
        lt = -.12 + .28 * (P[:, 2] - lo) / (hi - lo + 1e-6) + r.uniform(-.07, .07, m); leaves(P - D * S[:, None] * .35, D, N, S, S * .34, pick(r, cols, m), lt=lt, heap=h); cores.append(ball(b[:3], b[3:] * .90, '#3FA232', 'core', 20, .0))
    return [h.done('bush')] + cores


def flowers(spec, spin=0):
    """Open flowers: (x, y, z, R, colour[, heart])."""
    r = np.random.default_rng(int(spin) + 11); out = []
    for q in spec: x, y, z, R, c = q[:5]; out += bloom((x, y, z), R, c, q[5] if len(q) > 5 else '#FFC02E', spin=r.uniform(0, 72), face=(r.uniform(-.25, .25), -.86, .52), plump=.46, gloss=.09)
    return out


def rose(c, R, col, face=(0, -.8, .6), spin=0.0):
    """A plump garden rose: five round petals about a bud wound in a swirl."""
    f = np.asarray(face, float); f /= np.linalg.norm(f); c = np.asarray(c, float); out = bloom(c, R, col, hexa(tone(col, -.1)), 5, face, spin=spin, cup=.16, plump=.5, gloss=.08); x = np.cross([0, 0, 1.], f); x /= np.linalg.norm(x); M = np.stack([x, np.cross(f, x), f]); k, n = 36, 72; q = np.linspace(.001, 1, k)[:, None]; a = np.linspace(0, 2 * np.pi, n, endpoint=False)[None]
    s = (a / (2 * np.pi) + math.radians(spin) + 2.3 * q ** .8) % 1; e = np.minimum(1, 6 * (1 - s)) * np.clip(s * 1.2 + .15, 0, 1); r = R * .66; h = R * (.10 + .46 * np.sqrt(np.clip(1 - q ** 2.4, 0, 1)) + .13 * e * np.minimum(1, 8 * q) * (1 - q ** 6)); w = r * q * (1 + .05 * np.cos(5 * a))
    V = np.stack([w * np.cos(a), w * np.sin(a), h], -1).reshape(-1, 3) @ M + c; return out + [mesh('bud', V, grid(n, k), tone(col, (-.24 + .34 * e).ravel()), .10)]


def garland(P, out, n, r0=.13, leaf=.24, seed=1, cols=GREENS, front=.5, lean=.0):
    """Leaves along the path `P` (m x 3), growing off it to `out` (m x 3) and to the viewer; `r0` how thick it is."""
    r = np.random.default_rng(seed); P, out = np.asarray(P, float), np.asarray(out, float); T = np.gradient(P, axis=0); T /= np.linalg.norm(T, axis=1, keepdims=True); u = np.sort(r.random(n)) * (len(P) - 1); L = lambda A: np.stack([np.interp(u, np.arange(len(P)), A[:, i]) for i in range(3)], -1); p, o, t = L(P), L(out), L(T); w = r.uniform(-.45, 1, n); f = r.uniform(.1, 1, n); fr = np.array([0, -1., .15])
    B = p + o * (w * r0)[:, None] + fr * (.03 + f * r0 * .9)[:, None]; D = o * (w * 1.0 + lean)[:, None] + t * r.normal(0, .75, n)[:, None] + fr * (front * (1 - np.abs(w)) + .15)[:, None] + np.array([0, 0, -.18]); N = fr * .9 + o * (w * .4)[:, None] + np.array([0, 0, .55]); S = leaf * r.uniform(.75, 1.2, n); H = Heap(.6); leaves(B, D, N, S, S * .36, pick(r, cols, n), lt=-.09 + .10 * f + r.uniform(-.06, .07, n), heap=H); return H.done('garland')


def wreath(R, seed=6):
    """An Easter wreath facing the viewer: leaves round a ring with small flowers, its middle at 0."""
    r = np.random.default_rng(seed); n = 26; a = np.arange(n) * 2 * np.pi / n; H = Heap(.6); P = np.stack([R * np.sin(a), np.full(n, -.03), R * np.cos(a)], -1); D = np.stack([np.cos(a) + np.sin(a) * r.uniform(-.7, .9, n), np.full(n, -.35), -np.sin(a) + np.cos(a) * r.uniform(-.7, .9, n)], -1); leaves(P, D, np.tile([0, -1, .3], (n, 1)), R * .75, R * .26, pick(r, GREENS, n), lt=r.uniform(-.08, .08, n), heap=H); out = [H.done('wreath')]
    for i, c in enumerate((WHITE, SUN, PINK, WHITE, SUN, PINK)): t = i * math.pi / 3 + .3; out += bloom((R * math.sin(t), -.075, R * math.cos(t)), R * .36, c, '#FF9A2B' if c == SUN else '#FFC02E', face=(0, -1, .25), gloss=.1)
    return out


def pot(c, R=.17, h=.26, col='#E9834A', bloomc=PINK, seed=1, leaf=.15):
    """A clay pot with a round of leaves and three flowers, its foot at `c`."""
    x, y, z = c; o = lathe([(.001, 0), (R * .66, 0), (R * .74, .02), (R * .92, h * .66), (R * .95, h * .72), (R * 1.14, h * .74), (R * 1.18, h * .86), (R * 1.14, h), (R * .98, h), (R * .9, h * .88), (.001, h * .86)], col, 'pot', 48, .4); o.location = c; b = foliage([(x, y, z + h + R * .55, R * 1.15, R * 1.0, R * .95)], leaf, 30, seed); r = np.random.default_rng(seed)
    return [o] + b + flowers([(x - R * .62, y - R * .85, z + h + R * .62, R * .56, bloomc), (x + R * .58, y - R * .95, z + h + R * .45, R * .50, bloomc), (x + R * .05, y - R * .72, z + h + R * 1.25, R * .54, bloomc)], seed)


def frond(base, tip, width, col, face=(0, -.80, .60), bend=.18, thick=.035, fold=.16, name='leaf', gloss=.7, vein=True):
    """A plump pointed leaf from `base` to `tip` that shows its broad side toward `face` (toy.leaf shows its edge when it points up or sideways),
    bowed toward `face` by `bend` of its length, with a light rib and a few side veins."""
    n, m = 30, 17; a, b = np.asarray(base, float), np.asarray(tip, float); d = b - a; L = np.linalg.norm(d); d /= L; f = np.asarray(face, float); f = f - d * (f @ d); f /= np.linalg.norm(f); s = np.cross(d, f); u, w = np.meshgrid(np.linspace(0, 1, n), np.linspace(-1, 1, m), indexing='ij'); W = width * np.sin(np.pi * u ** .80) ** .75 * (1 - .12 * u) + 1e-4; mid = a + d * (u * L)[..., None] + f * (bend * L * np.sin(np.pi * u) * .5)[..., None]; q = thick * np.sqrt(np.clip(1 - w * w, 0, 1)) * np.minimum(1, 6 * np.minimum(u, 1 - u)); up = fold * W * np.abs(w) ** 1.3 + 0 * w
    V = np.vstack([(mid + s * (W * w)[..., None] + f * (up + g * q)[..., None]).reshape(-1, 3) for g in (1, -1)]); F = grid(m, n, wrap=False); C = ladder(np.broadcast_to(rgb(col), (n, m, 3)), .58 + .10 * u + vein * .20 * np.exp(-(w / .11) ** 2) - vein * .12 * np.exp(-((((u * 5 - np.abs(w) * 1.2) % 1) - .5) / .13) ** 2) * (np.abs(w) > .1)); return mesh(name, V, np.vstack([F, F[:, ::-1] + n * m]), np.vstack([C.reshape(-1, 3)] * 2), gloss)


def straw(c, rx, ry, n=90, h=.10, seed=3, r_=.018):
    """A heap of straw, an oval ring of bent stems round `c`."""
    r = np.random.default_rng(seed); H = Heap(.6); cs = ['#F5C85A', '#E9AE3E', '#FFDE86', '#D9942E', '#F0BC4C']
    for i in range(n): a = r.uniform(0, 6.28); L = r.uniform(.5, 1.0); t = np.linspace(-.5, .5, 7) * L; q = r.uniform(.80, 1.08); V, F = tube(np.column_stack([rx * q * np.sin(a + t * 1.3), -ry * q * np.cos(a + t * 1.3), r.uniform(0, h) + r.normal(0, .05) * t / L + .02 * np.cos(t * 3)]), r_ * r.uniform(.8, 1.2), 6, caps=False); H.add(V + c, F[0], tone(cs[r.integers(5)], r.uniform(-.12, .10)), .1)
    return [ball(np.asarray(c, float) - [0, 0, .02], (rx * .95, ry * .95, h * .7), '#C98A2B', 'bed', 24, .0), H.done('straw')]


# ---------------------------------------------------------------- snow, and stones
SNOW = '#D4DFFF'      # a clear blue under white: its lit side comes out white, its hollows blue (from white they come out grey)


def bank(a, b, high=.22, front=True, seed=1):
    """The heaps before (or behind) a thing whose foot is an oval `a` by `b` half wide, as `drift` takes them: uneven ones round that side, a flat one under them."""
    r = np.random.default_rng(seed); n = max(5, round(3 * (a + b))); s = -1 if front else 1; t = np.radians(np.linspace(-82, 82, n) + r.uniform(-7, 7, n)); w = 1.5 * (a + b) / n
    return [(a * .96 * math.sin(q), s * b * .98 * math.cos(q), 0, w * r.uniform(.80, 1.15), w * r.uniform(.58, .75), high * r.uniform(.72, 1.18)) for q in t] + [(0, s * b * .50, -.06, a * 1.05, b * .66, high * .70)]


def drift(heaps, col=SNOW, name='drift', seed=1, step=.022, k=.16, floor=-.02):
    """Soft heaps run together: `heaps` (x, y, z, half sizes), cut flat at the ground, lighter on their tops. A prop of it alone wants `line=0, contrast=1.35, glint=0`: it has no
    outline, for snow runs into snow; `sheet.melt` fades its foot into the ground. The thing stands between the heaps behind it and those before it."""
    fs = [egg_d(p[:3], p[3:]) for p in heaps]
    def f(P):
        d = fs[0](P)
        for g in fs[1:]: d = smin(d, g(P), k)
        d = d + .012 * cloud(P, seed, 1.1); return np.maximum(d, floor - P[:, 2])
    lo = np.min([np.array(p[:3]) - p[3:] for p in heaps], 0) - .12; hi = np.max([np.array(p[:3]) + p[3:] for p in heaps], 0) + .12; lo[2] = floor - .06; V, F = skin(f, lo, hi, step); V[:, 2] = np.maximum(V[:, 2], floor)
    return true_normals(mesh(name, V, F, tone(col, -.02 + .05 * cloud(V, seed + 3, .9) + .12 * np.clip(V[:, 2] / .3, 0, 1)), .0), f, V)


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


def pebble(c, size, col='#C9BDC6', seed=0, moss=False):
    """A small round-cornered stone, a little uneven; `moss` greens its top."""
    r = np.random.default_rng(seed); k = r.normal(0, 1, (4, 3)); ph = r.uniform(0, 6.28, 4)
    def w(D): return 1 + .05 * sum(np.sin(D @ k[i] * 2.2 + ph[i]) for i in range(4)) - .10 * np.abs(D[:, 0] * D[:, 2])
    def cc(D):
        b = tone(col, .05 * np.sin(D @ k[0] * 3 + ph[1]) + .04 * np.sin(D @ k[1] * 5)); m = np.clip((D[:, 2] - .50 + .16 * np.sin(D[:, 0] * 6 + ph[2]) + .08 * np.sin(D[:, 1] * 9)) / .06, 0, 1) if moss else np.zeros(len(D)); return mix(b, tone('#78C634', .07 * np.sin(D[:, 0] * 17 + 3 * np.sin(D[:, 1] * 9) + ph[3]) * np.sin(D[:, 1] * 19 + 2 * np.sin(D[:, 0] * 11)) - .16 * m * (m < .98)), m)
    return ball(c, size, cc, 'stone', 40, .06, warp=w)
