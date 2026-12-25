"""Egg Trail's garden things and figures: the barrow of eggs, the chick in its basket, the chocolate bunny, the arrow sign with its bird, the
watering can, the footbridge and the picket fence. Toys of `tools/artkit/toy.py`, each modelled whole.

The first half is what the shared file has no word for yet: `moved` (a group turned and set down), `skin` / `blend` (one smooth body out of balls
and rods), `slab` / `cutout` (boards), `grain` (their wood), `bow`, `smile` (a closed happy eye), `tulip`, `little_egg`."""
import contextlib, os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'artkit')); sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from toy import *
from toy import _spline
import eggs as E

PINK, SKY, SUN, MINT, LILAC, ORANGE, CREAM, WOOD, PALE, LEAF = '#FF77AE', '#2C9FF2', '#FFCF2B', '#5DC63B', '#9660E8', '#FF8B34', '#FFF3E2', '#C98A45', '#E2AC66', '#5FBF2E'
PETAL = '#F5F1FC'      # white flowers: a breath under white, or their petals melt into one another in the lamp
WHITE, GOLD, BROWN, INK = '#FFFFFF', '#FFC22C', '#8A5730', '#5B3418'


def one_glint():
    """Only the lamps glint: forms no longer mirror their neighbours, which speckled a rim over a white flower and leaves by an egg."""
    import bpy; bpy.context.scene.cycles.glossy_bounces = 0


# ---------------------------------------------------------------- groups
@contextlib.contextmanager
def moved(at=(0, 0, 0), rot=(0, 0, 0), scale=1.0):
    """Everything made inside is scaled, turned by `rot` degrees about x, then y, then z, and set down at `at` (one may stand in another)."""
    import bpy, mathutils
    had = set(bpy.context.scene.objects); yield
    e = mathutils.Euler([math.radians(a) for a in rot], 'XYZ'); sc = (scale,) * 3 if np.ndim(scale) == 0 else scale; M = mathutils.Matrix.LocRotScale(mathutils.Vector(at), e, mathutils.Vector(sc))
    for o in bpy.context.scene.objects:
        if o not in had: o.matrix_basis = M @ o.matrix_basis


# ---------------------------------------------------------------- one smooth body out of many forms
def smin(a, b, k):
    h = np.clip(.5 + .5 * (b - a) / k, 0, 1); return b * (1 - h) + a * h - k * h * (1 - h)


def egg_d(c, r, rot=(0, 0, 0)):
    """The distance to an ellipsoid (about right, exact on its skin)."""
    c, r = np.asarray(c, float), np.asarray(np.broadcast_to(r, (3,)), float); R = turn(np.eye(3), *rot)
    def d(P): q = (P - c) @ R.T; a = np.linalg.norm(q / r, axis=-1); b = np.linalg.norm(q / (r * r), axis=-1); return a * (a - 1) / np.maximum(b, 1e-9)
    return d


def rod_d(a, b, ra, rb=None):
    """The distance to a round rod from `a` to `b`, `ra` thick at one end and `rb` at the other."""
    a, b = np.asarray(a, float), np.asarray(b, float); rb = ra if rb is None else rb; ab = b - a
    def d(P): t = np.clip(((P - a) @ ab) / (ab @ ab), 0, 1); t = t * t * (3 - 2 * t) * .4 + t * .6; return np.linalg.norm(P - a - t[..., None] * ab, axis=-1) - (ra + (rb - ra) * t)
    return d


def skin(f, lo, hi, step):
    """The surface f = 0 inside the box lo..hi as quads about `step` long (surface nets): vertices, faces."""
    ax = [np.arange(l, h + step, step) for l, h in zip(lo, hi)]; P = np.stack(np.meshgrid(*ax, indexing='ij'), -1); S = f(P.reshape(-1, 3)).reshape(P.shape[:3]); S = np.where(np.abs(S) < 1e-9, 1e-9, S); n = np.array(S.shape); m = n - 1; tot = np.zeros((*m, 3)); cnt = np.zeros(m)
    edges = []
    for k in range(3):
        a = [slice(None)] * 3; b = [slice(None)] * 3; a[k] = slice(0, -1); b[k] = slice(1, None); s0, s1 = S[tuple(a)], S[tuple(b)]; X = (s0 < 0) != (s1 < 0); t = np.where(X, s0 / np.where(X, s0 - s1, 1), 0); Q = P[tuple(a)] + (t * step)[..., None] * np.eye(3)[k]; edges.append((X, s0 < 0)); o = [i for i in range(3) if i != k]
        for u in (0, 1):
            for w in (0, 1):
                sl = [slice(None)] * 3; sl[o[0]] = slice(u, n[o[0]] - 1 + u); sl[o[1]] = slice(w, n[o[1]] - 1 + w); sl = tuple(sl); tot += Q[sl] * X[sl][..., None]; cnt += X[sl]
    on = cnt > 0; ids = np.full(m, -1); ids[on] = np.arange(on.sum()); V = tot[on] / cnt[on][:, None]; F = []
    for k, (X, neg) in enumerate(edges):
        o = [i for i in range(3) if i != k]; I = np.argwhere(X); ok = (I[:, o[0]] > 0) & (I[:, o[1]] > 0) & (I[:, o[0]] < n[o[0]] - 1) & (I[:, o[1]] < n[o[1]] - 1); I = I[ok]; q = []
        for du, dw in ((1, 1), (0, 1), (0, 0), (1, 0)): J = I.copy(); J[:, o[0]] -= du; J[:, o[1]] -= dw; q.append(ids[tuple(J.T)])
        q = np.stack(q, -1); fl = neg[tuple(I.T)] ^ (k == 1); q[~fl] = q[~fl][:, ::-1]; F.append(q)
    # set every corner right on the skin
    h = step * .2
    for _ in range(2): d = f(V); G = np.stack([f(V + h * np.eye(3)[k]) - f(V - h * np.eye(3)[k]) for k in range(3)], -1) / (2 * h); V = V - np.clip(d, -step, step)[:, None] * G / np.maximum((G * G).sum(-1), .2)[:, None]
    return V, np.vstack(F)


def true_normals(o, f, V, h=.004):
    """The form's own normals straight from the distance `f`: without them a glossy skin glitters with specks."""
    G = np.stack([f(V + h * np.eye(3)[k]) - f(V - h * np.eye(3)[k]) for k in range(3)], -1); o.data.normals_split_custom_set_from_vertices((G / (np.linalg.norm(G, axis=-1, keepdims=True) + 1e-12)).astype(np.float32)); return o


def blend(parts, k=.10, step=.02, name='body', gloss=.8, pad=.12, tint=None):
    """One smooth body: `parts` are (distance, colour) or (distance, colour, its own k); where they meet they flow together, colours too. `gloss` may be a function of the points.
    Gives back the distance to it, so a thing can be laid on it (`land`). `tint(V, col)` may change the colours at the end."""
    fs = [p[0] for p in parts]; ks = [p[2] if len(p) > 2 else k for p in parts]
    def f(P):
        d = fs[0](P)
        for g, q in zip(fs[1:], ks[1:]): d = smin(d, g(P), q)
        return d
    probe = np.stack(np.meshgrid(*[np.linspace(-3, 3, 61)] * 3, indexing='ij'), -1).reshape(-1, 3); near = probe[f(probe) < .12]; V, F = skin(f, near.min(0) - pad, near.max(0) + pad, step)
    D = np.stack([g(V) for g in fs], -1); w = np.exp(-(D - D.min(-1, keepdims=True)) / .018); w /= w.sum(-1, keepdims=True); C = w @ np.array([rgb(p[1]) for p in parts]); C = tint(V, C) if tint else C; true_normals(mesh(name, V, F, C, gloss(V) if callable(gloss) else gloss), f, V); return f


def land(f, p, d=(0, 1, 0), out=0.0):
    """Where the points `p`, sent along `d`, come down on the body `f`, `out` above it."""
    p = np.atleast_2d(np.asarray(p, float)).copy(); d = np.asarray(d, float) / np.linalg.norm(d)
    for _ in range(90): p += np.maximum(f(p), -.05)[:, None] * .7 * d
    return p - d * out


def smile(f, at, w, h, r, col=INK, d=(0, 1, 0), side=(1, 0, 0), up=(0, 0, 1), name='smile'):
    """An arc on the body `f` seen along `d`: a closed happy eye (h > 0, its middle up) or a mouth (h < 0)."""
    t = np.linspace(-1, 1, 17)[:, None]; P = np.asarray(at, float) + np.asarray(side, float) * w * t + np.asarray(up, float) * h * (1 - t * t); P = land(f, P - 1.5 * np.asarray(d, float), d, r * .35); V, F = tube(P, r * (1 - .35 * np.abs(t[:, 0]) ** 3), 10); mesh(name, V, F, col, .5); [ball(P[i], r * .66, col, name, 10, .3) for i in (0, -1)]


# ---------------------------------------------------------------- boards
def grain(col, u, v, seed=0, lines=4, wid=.012, deep=.22, tone=0.0, knot=None):
    """Wood: `u` along it and `v` across it; a few wandering darker lines, one side a breath lighter, perhaps a knot at (u, v, radius)."""
    r = np.random.default_rng(seed); lo, hi = v.min(), v.max(); t = np.full(u.shape, .62 + tone); w = u * 0
    if knot: q = np.hypot((u - knot[0]) * .55, v - knot[1]); w = np.where(v > knot[1], 1, -1) * knot[2] * 1.5 * np.exp(-(q / (knot[2] * 2.2)) ** 2)
    for i in range(lines):
        y = lo + (hi - lo) * (i + .5 + r.uniform(-.28, .28)) / lines; a, b, c = r.uniform(0, 6.3, 3); L = np.ptp(u); y = y + .10 * (hi - lo) / lines * (np.sin(u / L * 5 + a) + .6 * np.sin(u / L * 11 + b)); cut = np.clip(1.5 * np.sin(u / L * r.uniform(3, 7) + c) + .9, 0, 1); t = t - deep * r.uniform(.6, 1) * cut * np.exp(-((v - w - y) / wid) ** 2)
    if knot: t = t - deep * 1.3 * np.exp(-((q - knot[2]) / (wid * 1.3)) ** 2) - deep * 1.4 * np.exp(-(q / (knot[2] * .45)) ** 2)
    return ladder(np.broadcast_to(rgb(col), (*u.shape, 3)), np.clip(t, .05, .9))


def slab(c, size, r, col, rot=(0, 0, 0), step=(.03, .03, .03), gloss=.35, bend=None, name='slab', seed=0, along=0, lines=4, wood=True, **kw):
    """A board of `size` round its middle, its edges rounded by `r`, its wood running along the axis `along`; `step` the mesh's own; `bend(V)` shapes it."""
    h = np.asarray(size, float) / 2; r = min(r, *h * .999); step = np.broadcast_to(step, (3,)); VV, FF, base = [], [], 0
    def line(L, s): e = np.sin(np.linspace(0, np.pi / 2, 6)); core = np.linspace(-(L - r), L - r, max(2, int(2 * (L - r) / s) + 1)); return np.concatenate([-(L - r) - r * e[:0:-1], core, (L - r) + r * e[1:]])
    for ax in range(3):
        i, j = [q for q in range(3) if q != ax]; u, w = line(h[i], step[i]), line(h[j], step[j])
        for sg in (-1, 1): P = np.zeros((len(u), len(w), 3)); P[..., ax] = sg * h[ax]; P[..., i] = u[:, None]; P[..., j] = w[None]; inner = np.clip(P, -(h - r), h - r); D = P - inner; D /= np.linalg.norm(D, axis=-1, keepdims=True) + 1e-12; F = grid(len(w), len(u), wrap=False); VV.append((inner + D * r).reshape(-1, 3)); FF.append((F if (sg > 0) == (ax != 1) else F[:, ::-1]) + base); base += len(VV[-1])
    V = np.vstack(VV); o = [q for q in range(3) if q != along]; wide = max(o, key=lambda q: h[q]); other = min(o, key=lambda q: h[q]); cc = grain(col, V[:, along], V[:, wide] + .35 * V[:, other], seed, lines, **kw) if wood else col(V) if callable(col) else col
    V = bend(V) if bend else V; return mesh(name, turn(V, *rot) + np.asarray(c, float), [np.vstack(FF)], cc, gloss)


def poly_d(Q):
    """The distance to a flat shape with the corners `Q` (k x 2)."""
    Q = np.asarray(Q, float); A, B = Q, np.roll(Q, -1, 0)
    def d(x, y):
        best = np.full(x.shape, 1e9); ins = np.zeros(x.shape, bool)
        for (ax, ay), (bx, by) in zip(A, B): ex, ey = bx - ax, by - ay; t = np.clip(((x - ax) * ex + (y - ay) * ey) / (ex * ex + ey * ey), 0, 1); best = np.minimum(best, np.hypot(x - ax - t * ex, y - ay - t * ey)); ins ^= ((ay > y) != (by > y)) & (x < ex * (y - ay) / (ey if ey else 1e-12) + ax)
        return np.where(ins, -best, best)
    return d


def cutout(Q, thick, r, col, step=.014, name='cutout', gloss=.35):
    """A board sawn to the flat shape `Q` (x, z), `thick` along y about y = 0, its edges rounded by `r` (round its corners with `rounded`); `col` a colour or a function of the points."""
    Q = np.asarray(Q, float); g = poly_d(Q); c = Q.mean(0)
    def f(P): d2 = g(P[:, 0], P[:, 2]) + r; dy = np.abs(P[:, 1]) - thick / 2 + r; return np.minimum(np.maximum(d2, dy), 0) + np.hypot(np.maximum(d2, 0), np.maximum(dy, 0)) - r
    V, F = skin(f, (Q[:, 0].min() - .05, -thick / 2 - .05, Q[:, 1].min() - .05), (Q[:, 0].max() + .05, thick / 2 + .05, Q[:, 1].max() + .05), step); return true_normals(mesh(name, V, F, col(V) if callable(col) else col, gloss), f, V)


def rounded(Q, r, n=5):
    """The corners `Q` of a flat shape cut round by about `r`."""
    Q = np.asarray(Q, float); out = []
    for a, b, c in zip(np.roll(Q, 1, 0), Q, np.roll(Q, -1, 0)):
        u, w = a - b, c - b; lu, lw = np.linalg.norm(u), np.linalg.norm(w); p, q = b + u / lu * min(r, lu * .45), b + w / lw * min(r, lw * .45); t = np.linspace(0, 1, n)[:, None]; out.append(p * (1 - t) ** 2 + 2 * b * t * (1 - t) + q * t * t)
    return np.vstack(out)


# ---------------------------------------------------------------- small finery
def bow(col='#FF82B6', name='bow'):
    """A plump bow about 1.5 wide with its knot at the origin, looking toward -y: two puffed loops with folds, a knot, two notched tails."""
    for s in (-1, 1):
        # the tails first, behind
        n, m = 26, 13; u, w = np.meshgrid(np.linspace(0, 1, n), np.linspace(-1, 1, m), indexing='ij'); L = .74 * (1 - .20 * (1 - np.abs(w)) * u ** 6); W = .075 + .125 * u ** .8; x = s * (.04 + .30 * u ** 1.1) + W * w * .97; z = -.03 - L * u + s * w * W * .22; y = .03 - .05 * np.sin(u * 4.6) - .035 * np.cos(w * 1.5); th = .032 * np.sqrt(np.clip(1 - w ** 6, 0, 1)) * np.sqrt(np.clip(1 - u ** 14, 0, 1)); T = [np.stack([x, y - q * th, z], -1).reshape(-1, 3) for q in (1, -1)]; F = grid(m, n, wrap=False); c = ladder(np.broadcast_to(rgb(col), (n, m, 3)), .60 - .26 * np.exp(-(u / .16) ** 2) - .13 * np.exp(-((w - .15 * s) / .16) ** 2) * (1 - u)); mesh(name + '.tail', np.vstack(T), np.vstack([F, F[:, ::-1] + n * m]), np.vstack([c.reshape(-1, 3)] * 2), .5)
        # a loop: a cushion pinched at the knot, folds running out of it
        nn = 56; v = np.linspace(1e-3, np.pi - 1e-3, nn); a = np.linspace(0, 2 * np.pi, 2 * nn, endpoint=False); X = np.broadcast_to(-np.cos(v)[:, None], (nn, 2 * nn)); R = np.sin(v)[:, None]; q = (X + 1) / 2; fold = np.cos(a * 6 + .5) * np.exp(-(q / .42) ** 2); rr = R * (.16 + .84 * q ** .85) * (1 + .10 * fold); x = s * (.05 + .64 * q); z = .315 * rr * np.cos(a) + .13 * q ** 1.4; y = .17 * rr * np.sin(a) - .05 * q; dent = np.exp(-((q - .60) / .17) ** 2 - ((np.cos(a) - .0) * R / .42) ** 2) * (np.sin(a) < 0); y = y + .055 * dent; c = ladder(np.broadcast_to(rgb(col), (nn, 2 * nn, 3)), .62 - .30 * np.exp(-(q / .20) ** 2) - .16 * np.clip(-fold, 0, 1) - .17 * dent); mesh(name + '.loop', np.stack([x, y, z], -1).reshape(-1, 3), grid(2 * nn, nn), c.reshape(-1, 3), .8)
    ball((0, -.09, 0), (.125, .10, .145), col, name + '.knot', 28, .9, warp=lambda D: 1 + .05 * np.cos(np.arctan2(D[:, 0], D[:, 2]) * 4))


def frond(base, tip, width, col, face=(0, -.80, .60), bend=.18, thick=.035, fold=.16, name='leaf', gloss=.7, vein=True):
    """A plump pointed leaf from `base` to `tip` that shows its broad side toward `face` (toy.leaf shows its edge when it points up or sideways),
    bowed toward `face` by `bend` of its length, with a light rib and a few side veins."""
    n, m = 30, 17; a, b = np.asarray(base, float), np.asarray(tip, float); d = b - a; L = np.linalg.norm(d); d /= L; f = np.asarray(face, float); f = f - d * (f @ d); f /= np.linalg.norm(f); s = np.cross(d, f); u, w = np.meshgrid(np.linspace(0, 1, n), np.linspace(-1, 1, m), indexing='ij'); W = width * np.sin(np.pi * u ** .80) ** .75 * (1 - .12 * u) + 1e-4; mid = a + d * (u * L)[..., None] + f * (bend * L * np.sin(np.pi * u) * .5)[..., None]; q = thick * np.sqrt(np.clip(1 - w * w, 0, 1)) * np.minimum(1, 6 * np.minimum(u, 1 - u)); up = fold * W * np.abs(w) ** 1.3 + 0 * w
    V = np.vstack([(mid + s * (W * w)[..., None] + f * (up + g * q)[..., None]).reshape(-1, 3) for g in (1, -1)]); F = grid(m, n, wrap=False); C = ladder(np.broadcast_to(rgb(col), (n, m, 3)), .58 + .10 * u + vein * .20 * np.exp(-(w / .11) ** 2) - vein * .12 * np.exp(-((((u * 5 - np.abs(w) * 1.2) % 1) - .5) / .13) ** 2) * (np.abs(w) > .1)); return mesh(name, V, np.vstack([F, F[:, ::-1] + n * m]), np.vstack([C.reshape(-1, 3)] * 2), gloss)


def stem(P, r, col='#4FAE2A', name='stem'): V, F = tube(np.asarray(P, float), r, 12); return mesh(name, V, F, col, .4)
def curve(P, n=24):
    """A smooth line through a few points."""
    P = np.asarray(P, float); q = np.linspace(0, len(P) - 1, n); return np.stack([_spline(P[:, k], q) for k in range(P.shape[1])], -1)


def tulip(c, h, col, spin=0.0, name='tulip'):
    """A tulip's cup standing on `c`, `h` high: three petals inside, three outside, their tips apart."""
    n, m = 30, 17
    for i in range(6):
        inner = i % 2; a0 = math.radians(spin + 60 * i); u, w = np.meshgrid(np.linspace(0, 1, n), np.linspace(-1, 1, m), indexing='ij'); R = h * .46 * np.sin(np.pi * np.clip(u * .80 + .06, 0, 1)) ** .62 * (.90 if inner else 1); half = 1.06 * np.clip(1 - u ** 2.6, 0, 1) ** .72; a = a0 + w * half; r = R * (1 + .11 * (1 - w * w)); z = h * (u ** .92) * (1.04 if inner else 1); V = [np.stack([(r - t) * np.sin(a), -(r - t) * np.cos(a), z], -1).reshape(-1, 3) + np.asarray(c, float) for t in (0, .05 * h)]; F = grid(m, n, wrap=False); C = ladder(np.broadcast_to(rgb(col), (n, m, 3)), .60 - .22 * (1 - u) ** 2 - (.12 if inner else 0) - .10 * np.exp(-(w / .10) ** 2) * (1 - u) + .10 * np.abs(w) ** 3 + .06 * u)
        mesh(name, np.vstack(V), np.vstack([F, F[:, ::-1] + n * m]), np.vstack([C.reshape(-1, 3)] * 2), .8)
    ball(np.asarray(c, float) + (0, 0, h * .10), (h * .30, h * .30, h * .16), col, name, 20, .6)


def little_egg(design, at, h, rot=(0, 0, 0), nu=300, nv=170):
    """An egg of `eggs.py`'s patterns without the hoop and the clasp, `h` high, its middle at `at`."""
    shell, marks = design; th = np.linspace(0, 2 * np.pi, nu, endpoint=False); VV = np.broadcast_to(-np.cos(np.linspace(.01, np.pi - .01, nv))[:, None], (nv, nu)); Th = np.broadcast_to(th, (nv, nu)); r = E.girth(VV); e = 1e-3; dr = (E.girth(np.clip(VV + e, -1, 1)) - E.girth(np.clip(VV - e, -1, 1))) / (2 * e); N = np.stack([np.sin(Th), -np.cos(Th), -dr], -1); N /= np.linalg.norm(N, axis=-1, keepdims=True); P = np.stack([r * np.sin(Th), -r * np.cos(Th), VV], -1); col = np.broadcast_to(rgb(shell), (nv, nu, 3)).copy(); H = np.zeros((nv, nu))
    def lay(d, c, up, w): k = np.clip(-d / w, 0, 1); np.maximum(H, up * np.sqrt(1 - (1 - k) ** 2), out=H); m = np.clip(.5 - d / .025, 0, 1)[..., None]; col[:] = col * (1 - m) + rgb(c) * m
    for kind, c, w, z0, count, first in marks:
        if kind in ('zig', 'wave'): q = (Th * count / (2 * np.pi)) % 1; y = (4 * np.abs(q - .5) - 1) * .10 if kind == 'zig' else np.sin(q * 2 * np.pi) * .075; lay((np.abs(VV - z0 - y) - w) * .8, c, .045, w * .9); continue
        for i in range(count):
            dt = (Th - 2 * np.pi * i / count - math.radians(first) + np.pi) % (2 * np.pi) - np.pi; x = dt * (E.girth(z0) * .72 + r * .28); y = VV - z0; near = np.abs(dt) < 1.1; d = dict(disc=disc, star=star, rose=rosette)[kind](x, y, w); d = np.where(near, d, 9.); lay(d, c, .042, w * .45)
            if kind == 'rose': lay(np.where(near, disc(x, y, w * .32), 9.), SUN, .07, w * .28)
    with moved(at, rot, h / 2): mesh('egg', (P + N * H[..., None]).reshape(-1, 3), grid(nu, nv), col.reshape(-1, 3), 1.0)


# bigger marks than eggs.py's, for eggs a third of their size
SMALL = {
    'blue': (SKY, [('star', '#FFD93B', .27, .40, 4, 10), ('disc', WHITE, .08, .74, 4, 55), ('star', '#FFD93B', .29, -.34, 5, 40), ('disc', WHITE, .08, .02, 5, -8), ('disc', WHITE, .08, -.70, 5, 5)]),
    'yellow': (SUN, [('zig', ORANGE, .085, .42, 7, 0), ('zig', WHITE, .070, .08, 7, 0), ('zig', ORANGE, .085, -.30, 7, 0), ('disc', '#FF5E93', .10, .76, 4, 20)]),
    'mint': (MINT, [('rose', WHITE, .27, .30, 4, -8), ('disc', '#FFE04A', .085, .70, 4, 35), ('rose', WHITE, .28, -.42, 5, 30), ('disc', '#FFE04A', .08, -.05, 5, 0)]),
    'lilac': (LILAC, [('wave', WHITE, .075, .44, 6, 0), ('disc', '#FFD93B', .10, .14, 7, 10), ('wave', WHITE, .075, -.16, 6, 0), ('disc', '#FFD93B', .10, -.50, 6, 0), ('disc', '#FFD93B', .09, .78, 4, 0)]),
    'orange': (ORANGE, [('disc', WHITE, .18, .36, 5, 0), ('disc', '#FFE04A', .08, .74, 4, 30), ('disc', WHITE, .20, -.36, 5, 36), ('disc', '#FFE04A', .08, .0, 5, 36)]),
    'pink': (PINK, [('disc', WHITE, .18, .36, 5, 0), ('disc', '#FFE04A', .08, .74, 4, 30), ('disc', WHITE, .20, -.36, 5, 36), ('disc', '#FFE04A', .08, .0, 5, 36)]),
}


# ---------------------------------------------------------------- the barrow
def tray(bottom, top, z0, z1, wall, col, inside, rim, nu=220):
    """A flaring tub: rounded rectangles (x0, x1, half y, corner) at its bottom and top, walls `wall` thick, a rolled rim."""
    a = np.linspace(0, 2 * np.pi, nu, endpoint=False)
    def ring(R, grow=0.0):
        x0, x1, hy, _ = R; cx, hx = (x0 + x1) / 2, (x1 - x0) / 2; p = 4.6; c, s = np.cos(a), np.sin(a); q = (np.abs(c) ** p + np.abs(s) ** p) ** (-1 / p); return np.stack([cx + (hx + grow) * q * c, (hy + grow) * q * s], -1)
    def at(t, grow=0.0): R = tuple(np.array(bottom) * (1 - t) + np.array(top) * t); return ring(R, grow), z0 + (z1 - z0) * t
    rows = [(0, -.45), (0, -.12), (.0, -.03), (.04, 0)] + [(t, .035 * math.sin(math.pi * t)) for t in np.linspace(.08, 1, 16)]; V = []
    for t, g in rows: p, z = at(t, g); z = z - (.05 if g < -.02 and t == 0 else .03 if t == 0 else 0); V.append(np.column_stack([p, np.full(nu, z)]))
    mesh('tub', np.vstack(V), grid(nu, len(V)), col, .9); V = []
    for t, g in [(1, -wall)] + [(t, -wall) for t in np.linspace(.9, .15, 6)]: p, z = at(t, g); V.append(np.column_stack([p, np.full(nu, z)]))
    mesh('tub.in', np.vstack(V), grid(nu, len(V)), inside, .3); p, z = at(1, -wall * .35); P = np.column_stack([p, np.full(nu, z)]); P = np.vstack([P, P[:2]]); v, f = tube(P, wall * .85, 14, caps=False); return mesh('tub.rim', v, f, rim, 1.0)


def wheel(R, r, tyre='#7A4A2A', rim=SUN, hub=PINK, spokes=6):
    """A wheel of half width `R` in the plane y = 0 about the origin, its tyre `r` thick: tyre, rim, plump spokes, hub on both sides."""
    with moved(rot=(90, 0, 0)):
        def ring(R, a, b, col, name, g, dz=0.0): t = np.linspace(0, 2 * np.pi, 21); lathe([(R + a * math.cos(q), dz + b * math.sin(q)) for q in t], col, name, 110, g, fine=2)
        ring(R - r, r, r * 1.05, tyre, 'tyre', .55); ring(R - 2.05 * r, r * .52, r * .80, rim, 'rim', 1.0)
        for i in range(spokes):
            a = 2 * math.pi * i / spokes + .26; d = np.array([math.cos(a), math.sin(a), 0]); q = np.linspace(.10, R - 2.2 * r, 8); V, F = tube(d * q[:, None], np.interp(q, [.1, R - 2.2 * r], [r * .52, r * .40]), 12); mesh('spoke', V, F, rim, .9)
        for s in (1, -1): lathe([(.001, .0), (r * 1.55, .0), (r * 1.65, s * r * .7), (r * 1.25, s * r * 1.25), (r * .7, s * r * 1.45), (.001, s * r * 1.5)], hub, 'hub', 48, 1.0, fine=4)


def barrow():
    one_glint()
    with moved(rot=(0, 0, -34)):
        tray((-.52, .42, .42, 0), (-.90, 1.0, .74, 0), .80, 1.45, .075, '#FF84B6', '#C9437C', '#FFA6CC')
        for s in (-1, 1):
            P = curve([(-1.88, s * .69, 1.31), (-1.45, s * .66, 1.14), (-.85, s * .58, .84), (-.40, s * .48, .715), (.30, s * .35, .68), (.80, s * .25, .63), (1.16, s * .235, .54)], 60); wood = lambda V, sd: grain(WOOD, V[:, 0], np.arctan2(V[:, 2] - np.interp(V[:, 0], P[:, 0], P[:, 2]), V[:, 1] - np.interp(V[:, 0], P[:, 0], P[:, 1])), sd, 5, .17, .30)
            V, F = tube(P, .078, 28); mesh('beam', V, F, wood(V, 3 + s), .22); ball(P[-1], .105, GOLD, 'cap', 28, 1.0)
            V, F = tube(P[:15], .100 - .022 * np.abs(np.linspace(-1, 1, 15)) ** 4, 20); mesh('grip', V, F, BROWN, .7); ball(P[0], (.088, .080, .080), BROWN, 'grip.end', 20, .7)
            L = curve([(-.72, s * .56, .80), (-.80, s * .64, .44), (-.88, s * .69, .08)], 14); V, F = tube(L, np.linspace(.105, .075, 14), 18); mesh('leg', V, F, grain(WOOD, V[:, 2], np.arctan2(V[:, 0] - np.interp(V[:, 2], L[::-1, 2], L[::-1, 0]), V[:, 1] - s * .62), 7 + s, 5, .17, .30), .22); ball((-.885, s * .70, .062), (.135, .12, .062), BROWN, 'foot', 24, .6)
        slab((-.76, 0, .62), (.11, 1.16, .11), .05, PALE, along=1, lines=1)
        with moved(at=(1.16, 0, .54)): wheel(.54, .098)
        V, F = tube([(1.16, -.24, .54), (1.16, 0, .54), (1.16, .24, .54)], .06, 12); mesh('axle', V, F, GOLD, .8)
        ball((.05, 0, 1.33), (.88, .66, .17), '#3F8F22', 'moss', 40, .1)
        for d, x, y, z, h, rot in (('orange', .58, .20, 1.68, .80, (8, 18, 20)), ('blue', -.04, .30, 1.84, .90, (6, -3, 12)), ('mint', -.58, .14, 1.68, .80, (4, -18, 20)), ('yellow', .38, -.34, 1.60, .80, (-10, 12, 40)), ('lilac', -.28, -.34, 1.60, .80, (-10, -8, 50))): little_egg(SMALL[d], (x, y, z), h, rot)
        # a daisy on the tub's side
        with moved(at=(.02, -.585, 1.10), rot=(24, 0, 0)):
            for x, z, tx, tz in ((-.12, -.03, -.40, -.13), (.12, -.03, .40, -.10)): frond((x, -.03, z), (tx, -.05, tz), .090, '#6CCB3A', face=(0, -1, .2), bend=.1)
            bloom((0, -.09, 0), .215, PETAL, face=(0, -1, .05), plump=.5, petals=7)
    # leaves between the eggs, over the rim
    for i, (x, y, z, tx, ty, tz, w) in enumerate(((-.52, .42, 1.60, -.92, .40, 2.22, .15), (-.74, .20, 1.50, -1.06, .10, 1.98, .12), (-.62, -.02, 1.46, -.84, -.42, 1.52, .13), (-.16, -.56, 1.42, -.34, -.80, 1.58, .12), (-.10, -.56, 1.42, .16, -.84, 1.56, .12), (.52, -.80, 1.42, .40, -1.06, 1.62, .12), (.72, -.62, 1.42, .98, -.86, 1.66, .14), (.92, -.42, 1.46, 1.32, -.52, 1.80, .15), (.74, .02, 1.60, 1.06, .04, 2.16, .15))): frond((x, y, z), (tx, ty, tz), w, ('#5FBF2E', '#79D23C', '#4DAA2C')[i % 3], bend=.16)


# ---------------------------------------------------------------- the sign and its bird
def bird(col=SKY, belly='#FFFFFF'):
    """A small round bird about 1 high standing on the origin, looking to the right and a little to us."""
    f = blend([(egg_d((-.02, 0, .43), (.41, .36, .35), (0, -18, 0)), col), (egg_d((.15, -.03, .80), (.335, .315, .31)), col), (egg_d((.17, -.16, .38), (.28, .25, .28), (0, -20, 0)), belly), (rod_d((-.25, .02, .46), (-.58, .03, .62), .16, .09), col, .12)], k=.06, step=.022, gloss=.75)
    # the tail's feathers, the wing's, the crest
    for i, (tx, tz) in enumerate(((-.76, .94), (-.90, .78), (-.86, .58))): frond((-.38, -.02 + .02 * i, .54), (tx, .02, tz), .10, ('#1F7FD8', '#2C9FF2', '#1F7FD8')[i], face=(0, -1, .15), bend=.04, thick=.06, fold=.0, vein=False)
    for i, (tx, tz, w) in enumerate(((-.50, .24, .10), (-.46, .37, .11), (-.36, .49, .12))): frond((.10, -.34, .52 - .02 * i), (tx + .06, -.36 - .03 * i, tz), w, ('#1A74CC', '#2387E0', '#45B0F8')[i], face=(0, -1, .1), bend=.18, thick=.07, fold=.0, vein=False)
    for x, tx, tz in ((.09, -.06, 1.22), (.15, .05, 1.27)): frond((x, 0, 1.03), (tx, 0, tz), .055, col, face=(0, -1, 0), bend=0, thick=.05, fold=0, vein=False)
    with moved(at=(.445, -.13, .775), rot=(0, 0, -18)):
        for s, z, c in ((1, .022, '#FFA62B'), (-1, -.022, '#F08418')): lathe([(.001, .20), (.03, .17), (.080, .06), (.095, -.02), (.001, -.03)], c, 'beak', 28, .9).matrix_basis = _flat_cone(s, z)
    smile(f, (.265, 0, .815), .062, .062, .026, '#22355F', d=(-.10, 1, 0)); smile(f, (.0, 0, .815), .055, .060, .026, '#22355F', d=(.10, 1, 0))
    for x, r in ((.335, .055), (-.075, .055)): P = land(f, (x, -1.5, .705), (0, 1, 0), -.012); ball(P[0], (r, .025, r * .8), '#FF9CB8', 'cheek', 16, .2)
    for x in (.03, .20): stem([(x, -.05, .14), (x, -.07, -.02)], .032, '#F08418', 'leg'); [stem([(x, -.07, .0), (x + q, -.19, -.01)], .030, '#F08418', 'toe') for q in (-.07, .0, .07)]


def _flat_cone(s, z):
    """A beak's half: a cone laid along x, flattened."""
    import mathutils; return mathutils.Matrix.LocRotScale(mathutils.Vector((0, 0, z)), mathutils.Euler((0, math.radians(90 - s * 9), 0)), mathutils.Vector((.62, 1, 1)))


def post(h, r, col=WOOD, seed=1, name='post'):
    """A squared post `h` high standing on the origin, a little out of true, its top cut with a soft bevel."""
    def bend(V): V = V.copy(); k = 1 + .05 * np.sin(V[:, 2] * 5 + seed) - .06 * V[:, 2] / h; V[:, 0] *= k; V[:, 1] *= k; return V
    return slab((0, 0, h / 2), (2 * r, 2 * r, h), r * .42, col, step=(.014, .014, .03), along=2, lines=4, bend=bend, seed=seed, name=name, wid=.014, deep=.26)


def sign():
    one_glint()
    with moved(rot=(0, 0, 9)):
        post(1.72, .135, WOOD, 3)
        ball((0, 0, 1.70), (.13, .13, .05), '#EFC285', 'end', 24, .2)
        Q = rounded([(-.92, .80), (.52, .80), (.52, .64), (1.14, 1.12), (.52, 1.60), (.52, 1.44), (-.92, 1.44), (-.80, 1.12)], .10); Q = turn(np.stack([Q[:, 0], 0 * Q[:, 0], Q[:, 1] - 1.12], -1), y=5)[:, [0, 2]] + (0, 1.12)
        def wood(V): return grain('#F0B25C', V[:, 0], V[:, 2] + .06 * V[:, 0], 11, 6, .014, .40, .05, knot=(.40, 1.17, .055))
        with moved(at=(0, -.20, 0)): cutout(Q, .24, .085, wood, step=.0145, name='arrow', gloss=.4)
        for z in (1.28, .95): ball((-.0, -.315, z), (.062, .035, .062), GOLD, 'nail', 24, 1.0)
        # the daisies at the board's corner
        for i, (tx, tz, w) in enumerate(((-1.26, 1.46, .14), (-1.10, 1.76, .14), (-.52, 1.62, .13), (-1.22, 1.14, .13), (-.66, 1.10, .12))): frond((-.84, -.33, 1.40), (tx, -.42, tz), w, ('#5FBF2E', '#79D23C', '#4DAA2C')[i % 3], face=(0, -1, .3), bend=.2)
        bloom((-.88, -.42, 1.42), .245, PETAL, face=(-.1, -1, .25), plump=.5, spin=10, petals=7); bloom((-.50, -.38, 1.36), .16, '#FF8DBC', face=(.1, -1, .2), plump=.5, spin=30)
        with moved(at=(0, 0, 1.76), scale=.92): bird()
    blades([(-.17, -.10, 0), (.02, -.20, 0), (.19, -.08, 0)], .26, '#5DB82C', seed=4, n=5)


# ---------------------------------------------------------------- the fence
def fence():
    one_glint()
    with moved(rot=(0, 0, 8)):
        for z in (.36, .84): slab((0, .06, z), (2.62, .10, .17), .045, '#F2CB92', step=(.05, .02, .012), along=0, lines=3, seed=int(z * 10), deep=.10, wid=.012)
        for i in range(5):
            x = (i - 2) * .53; h = 1.20 + .05 * ((i * 7) % 3 - 1); w = .185; Q = rounded([(x - w, 0), (x + w, 0), (x + w, h - .22), (x, h + .06), (x - w, h - .22)], .10); tone = (0, .04, -.03, .03, -.02)[i]
            with moved(at=(0, -.075, 0), rot=(0, (0, 1.6, -1.2, 1.8, -1.5)[i], 0)): cutout(Q, .15, .055, lambda V: grain('#FFF0D2', V[:, 2], V[:, 0], 20 + i, 3, .014, .17, tone + .06), step=.0165, name='picket', gloss=.55)
            for z in (.36, .84): ball((x, -.155, z), (.030, .016, .030), '#D9B07A', 'nail', 14, .5)
        x = -1.06
        for i, (bx, bz, tx, tz, w) in enumerate(((-.16, .05, -.42, .34, .13), (.10, .05, .44, .30, .13), (-.05, .1, -.34, .66, .12), (.02, .3, .36, .62, .12), (.0, .55, .28, .92, .11), (-.04, .6, -.30, .98, .11))): frond((x + bx, -.20, bz), (x + tx, -.32, tz), w, ('#5FBF2E', '#79D23C', '#4DAA2C')[i % 3], face=(0, -1, .3), bend=.2)
        stem(curve([(x + .02, -.24, 0), (x - .07, -.25, .30), (x + .06, -.25, .58), (x - .02, -.25, .80)]), .030)
        bloom((x - .02, -.30, .80), .235, PINK, face=(-.05, -1, .25), plump=.5, spin=12); bloom((x + .20, -.32, .38), .18, PETAL, face=(.1, -1, .3), plump=.5, spin=40, petals=7)
    blades([(-.62, -.10, 0), (-.40, -.22, 0), (.10, -.16, 0), (.60, -.10, 0), (1.12, .0, 0)], .24, '#5DB82C', seed=8, n=4)


# ---------------------------------------------------------------- the footbridge
def rope(P, r, col='#F3D9A0', name='rope', twist=9.0, n=20):
    """A thick twisted rope along the points `P`: three strands, their hollows darker; `twist` turns a unit of length."""
    P = np.asarray(P, float); L = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(P, axis=0), axis=1))]); q = np.linspace(0, L[-1], max(8, int(L[-1] / r * 4))); P = np.stack([np.interp(q, L, P[:, k]) for k in range(3)], -1); V, F = tube(P, r, n, caps=True); m = len(P); a = np.linspace(0, 2 * np.pi, n, endpoint=False); s = np.abs(np.cos(1.5 * (a[None] + q[:, None] * twist))); W = V[:n * m].reshape(m, n, 3); W[:] = P[:, None] + (W - P[:, None]) * (.80 + .28 * s)[..., None]; C = ladder(np.broadcast_to(rgb(col), (m, n, 3)), .20 + .48 * s ** .7).reshape(-1, 3); return mesh(name, V, F, np.vstack([C, C[:2]]), .15)


def bridge():
    one_glint()
    L, N = 5.2, 14; y = lambda s: L * s; z = lambda s: .22 + .95 * s + .52 * np.sin(np.pi * s); r = np.random.default_rng(12); dz = lambda s: .95 + .52 * np.pi * np.cos(np.pi * s); half = 1.0; taper = lambda s: 1.04 - .12 * s
    # two beams under the planks, a sill at each end
    t = np.linspace(0, 1, 40)
    for sx in (-.74, .74): V, F = tube(np.stack([np.full(40, sx), y(t), z(t) - .17], -1), .10, 14); mesh('beam', V, F, BROWN, .3); 
    slab((0, -.02, .10), (1.96, .20, .20), .07, WOOD, step=(.06, .02, .014), seed=5, along=0, lines=3)
    under = np.stack([np.stack([np.full(40, sx * .84), y(t * .96 + .02), z(t * .96 + .02) - .07], -1) for sx in (-1, 1)], 1).reshape(-1, 3); mesh('under', under, grid(2, 40, wrap=False), '#7A4420', .0)
    for i in range(N):
        s = (i + .5) / N; ang = math.degrees(math.atan2(dz(s), L)); wide = math.hypot(L, dz(s)) / N; q = r.uniform(-1, 1, 4); tone = ('#EDB566', '#E0A452', '#F3C27A', '#D99A4B')[(i * 3 + i // 4) % 4]
        slab((q[0] * .025, y(s), z(s)), ((2 * half - .10 + .05 * q[1]) * taper(s), wide * .90, .15), .052, tone, rot=(ang + q[2] * 1.5, q[3] * .5, q[2] * .7), step=(.05, .014, .02), seed=40 + i, along=0, lines=3 if i < 8 else 2, wid=.013, deep=.30, gloss=.4)
        for sx in (-.76 * taper(s), .76 * taper(s)): n = np.array([0, -math.sin(math.radians(ang)), math.cos(math.radians(ang))]); ball(np.array([sx, y(s), z(s)]) + n * .078, (.040, .040, .022), '#9A6230', 'nail', 12, .5, rot=(ang, 0, 0))
    S = (.015, .335, .665, .985); tops = {}
    for sx in (-1, 1):
        tops[sx] = []
        for i, s in enumerate(S):
            foot = np.array([sx * (half + .055) * taper(s), y(s) - .02, z(s) - (.24 if i else .22)]); up = np.array([sx * .10, 0, .98 if i in (0, 3) else .88]); top = foot + up; P = foot + up * np.linspace(0, 1, 30)[:, None]; V, F = tube(P, .105 - .012 * np.linspace(0, 1, 30), 24); a = np.arctan2(V[:, 1] - np.interp(V[:, 2], P[:, 2], P[:, 1]), V[:, 0] - np.interp(V[:, 2], P[:, 2], P[:, 0])); mesh('post', V, F, grain('#B9753A', V[:, 2], a, 60 + i + 5 * (sx > 0), 5, .15, .28), .3); ball(top, (.135, .135, .075), '#F0BD74', 'post.top', 28, .6)
            k = top - up * .20; tops[sx].append(k)
            for j in (-1, 1): V, F = tube([k + (.115 * math.cos(q), .115 * math.sin(q), j * .042) for q in np.linspace(0, 2 * np.pi, 25)], .040, 10, caps=False); mesh('rope.turn', V, F, '#F3D9A0', .15)
        for a, b in zip(tops[sx][:-1], tops[sx][1:]): t = np.linspace(0, 1, 24)[:, None]; P = a * (1 - t) + b * t; P[:, 2] -= .30 * (4 * t * (1 - t))[:, 0] ** .9; P[:, 0] += sx * .05 * np.sin(np.pi * t[:, 0]) + sx * .06; rope(P, .055)
    # a flower at the near post's foot, tufts at both
    for x, sg in ((-1.12, -1), (1.12, 1)): blades([(x - .06, -.14, 0), (x + .12, -.18, 0)], .30, '#5DB82C', seed=int(5 + sg), n=5)
    for tx, tz, w in ((-1.42, .24, .10), (-.80, .26, .10), (-1.30, .46, .09)): frond((-1.10, -.24, .03), (tx, -.36, tz), w, '#6CCB3A', face=(0, -1, .3), bend=.2)
    stem([(-1.08, -.26, 0), (-1.10, -.30, .30)], .028); bloom((-1.10, -.36, .34), .19, PINK, face=(0, -1, .35), plump=.5, spin=8); bloom((1.06, -.36, .16), .15, PETAL, face=(0, -1, .4), plump=.5, petals=7)


# ---------------------------------------------------------------- the watering can
def can():
    one_glint()
    B, D, H = SKY, '#1C7FDB', '#7CC8FF'
    with moved(rot=(0, 0, -10)):
        lathe([(.001, .02), (.50, .0), (.60, .02), (.635, .09), (.60, .16), (.585, .20), (.56, .45), (.525, .70), (.495, .90), (.49, .96)], [D, D, D, D, D, B, B, B, B, B], 'can', 150, 1.0)
        t = np.linspace(0, 2 * np.pi, 17); lathe([(.50 + .062 * math.cos(q), .97 + .055 * math.sin(q)) for q in t], H, 'can.rim', 130, 1.0, fine=3); lathe([(.46, .97), (.46, .80), (.001, .80)], '#5B3A22', 'soil', 60, .1, fine=3)
        lathe([(.575 + .030 * math.cos(q), .30 + .034 * math.sin(q)) for q in t], H, 'can.band', 130, 1.0, fine=2)
        # the spout and its rose
        P = curve([(.44, 0, .28), (.68, -.02, .38), (.86, -.05, .68), (1.00, -.08, 1.00)], 30); V, F = tube(P, np.linspace(.165, .095, 30), 26); mesh('spout', V, F, B, 1.0)
        with moved(at=P[-1], rot=(24, 40, 0)):
            lathe([(.095, -.10), (.10, .0), (.17, .11), (.235, .19), (.245, .225), (.225, .25), (.20, .255), (.10, .285), (.001, .295)], [B, B, B, H, H, H, '#C9E9FF', '#C9E9FF', '#C9E9FF'], 'rose', 70, .9)
            for i in range(9): q = 0 if i == 0 else .125; b = 2 * math.pi * i / 8; ball((q * math.cos(b), q * math.sin(b), .292 if i == 0 else .278), (.026, .026, .014), '#1560B4', 'hole', 12, .1)
        lathe([(.105 + .035 * math.cos(q), .035 * math.sin(q)) for q in t], H, 'spout.ring', 50, 1.0, fine=2).matrix_basis = _along(P[24], P[25] - P[24])
        # the handle, its two feet on the wall
        P = curve([(-.46, 0, .84), (-.70, 0, .93), (-.98, 0, .86), (-1.08, 0, .62), (-.94, 0, .38), (-.56, 0, .26)], 50); V, F = tube(P, .082 + .012 * np.sin(np.linspace(0, np.pi, 50)), 22); mesh('handle', V, F, B, 1.0)
        for q in (P[0], P[-1]): ball(q + (-.05, 0, 0), (.09, .13, .13), H, 'handle.foot', 28, 1.0)
    bloom((-.06, -.62, .60), .285, PETAL, face=(-.06, -1, .10), plump=.42, petals=8, cup=.08)
    # tulips and their leaves
    G = ('#5FBF2E', '#79D23C', '#4DAA2C')
    for i, (x, y, tx, ty, tz, w) in enumerate(((-.20, .10, -.62, .10, 1.62, .13), (.22, .10, .66, .10, 1.60, .13), (.10, .15, .24, .2, 1.95, .12), (-.10, .15, -.24, .2, 1.90, .12), (-.10, -.18, -.40, -.42, 1.40, .13), (.14, -.20, .36, -.44, 1.36, .12), (.02, -.2, .06, -.40, 1.50, .11))): frond((x, y, .80), (tx, ty, tz), w, G[i % 3], face=(0, -1, .15), bend=.22)
    for (x, y, z), h, c, lean, sp in (((-.02, .10, 1.60), .66, '#FF6FA8', 0, 0), ((-.48, -.04, 1.34), .54, '#FFE040', -14, 12), ((.46, -.06, 1.36), .54, '#A873F0', 14, -12)):
        stem(curve([(x * .3, 0, .80), (x * .72, y, 1.15), (x, y, z + .03)], 16), .045)
        with moved(at=(x, y, z), rot=(4, lean, 0)): tulip((0, 0, 0), h, c, sp)


def _along(p, d):
    """The place of a turned form set at `p`, its axis along `d`."""
    import mathutils; v = mathutils.Vector([float(q) for q in d]); return mathutils.Matrix.Translation(mathutils.Vector([float(q) for q in p])) @ v.to_track_quat('Z', 'Y').to_matrix().to_4x4()


# ---------------------------------------------------------------- the basket and its chick
WICKER = '#D9954A'


def basket_body(r0=.62, r1=.90, h=.92, rows=6, cols=24, nu=480, nv=150):
    """A woven tub standing on the ground: flat bands going over and under upright stakes."""
    th, t = np.meshgrid(np.linspace(0, 2 * np.pi, nu, endpoint=False), np.linspace(0, 1, nv), indexing='ij'); th, t = th.T, t.T; j = np.floor(np.clip(t, 0, .9999) * rows); f = np.clip(t, 0, .9999) * rows - j; c = th * cols / (2 * np.pi); over = np.cos(np.pi * (c + j)); puff = np.sqrt(np.clip(1 - (2 * f - 1) ** 2, 0, 1)); band = puff ** .7 * (.035 + .040 * over); g = c - np.round(c); stake = .040 * np.sqrt(np.clip(1 - (g / .30) ** 2, 0, 1)) - .012; up = np.maximum(band, stake); R = r0 + (r1 - r0) * np.sin(t * np.pi / 2) ** 1.0 + .05 * np.sin(np.pi * t) + up; tone = .34 + 4.2 * (up - .01) + np.where(band >= stake, .05 * np.sin(j * 2.4 + 1), -.04); C = ladder(np.broadcast_to(rgb(WICKER), (nv, nu, 3)), np.clip(tone, .1, .82)); mesh('basket', np.stack([R * np.sin(th), -R * np.cos(th), .04 + h * t], -1).reshape(-1, 3), grid(nu, nv), C.reshape(-1, 3), .25)
    lathe([(r1 - .06, .04 + h), (r1 - .10, .5), (.001, .45)], '#8A5426', 'basket.in', 80, .1)


def ring(R, z, n=90): a = np.linspace(-np.pi, np.pi, n); return np.stack([R * np.sin(a), -R * np.cos(a), np.full(n, z)], -1)


def basket():
    one_glint()
    with moved(rot=(0, 0, 14)):
        basket_body(); rope(ring(.93, .97), .085, '#E9B468', twist=5.0); rope(ring(.66, .075), .075, '#C98744', twist=5.0)
        a = np.linspace(0, np.pi, 80); rope(np.stack([-.90 * np.cos(a), np.full(80, .06), .95 + 1.42 * np.sin(a) ** .92], -1), .085, '#E0A355', twist=4.2)
        for s in (-1, 1):
            for z in (.90, 1.10): rope(np.stack([s * .92 + .115 * np.cos(np.linspace(0, 2 * np.pi, 26)), .06 + .115 * np.sin(np.linspace(0, 2 * np.pi, 26)), np.full(26, z + .03)], -1), .035, '#F0C383', twist=8)
    with moved(at=(0, -.03, 0), rot=(0, 0, 8)): chick()
    with moved(at=(-.16, -1.03, .86), rot=(-6, 0, -9), scale=.62): bow()


def chick():
    Y, W = '#FFE24A', '#FFD230'
    parts = [(egg_d((0, .04, 1.02), (.54, .48, .46)), Y), (egg_d((0, -.05, 1.42), (.50, .47, .46)), Y), (egg_d((-.25, -.34, 1.27), (.17, .14, .15)), Y), (egg_d((.25, -.34, 1.27), (.17, .14, .15)), Y)]
    for s in (-1, 1): parts += [(egg_d((s * x, -.34, z), (l, .085, w), (0, -s * a, s * -8)), W, k) for x, z, l, w, a, k in ((.55, 1.13, .25, .13, 40, .07), (.60, 1.21, .24, .085, 50, .03), (.64, 1.12, .22, .08, 28, .03), (.62, 1.04, .17, .07, 8, .03))]
    f = blend(parts, k=.09, step=.02, gloss=.5)
    for s in (-1, 1):
        smile(f, (s * .205, 0, 1.405), .080, .088, .031, '#4A2A14'); P = land(f, (s * .345, -1.6, 1.265), (0, 1, 0), -.018); ball(P[0], (.085, .035, .062), '#FF8FA6', 'cheek', 20, .25)
    # an open laughing beak
    P = land(f, (0, -1.6, 1.285), (0, 1, 0))[0]
    ball(P + (0, -.02, .035), (.110, .130, .062), '#FF9A2B', 'beak', 28, 1.0, rot=(-14, 0, 0)); ball(P + (0, .0, -.045), (.082, .088, .048), '#EE7A18', 'beak.low', 24, .8, rot=(18, 0, 0))
    with moved(at=(.02, .06, 1.74), rot=(-10, 7, 0)): hat()


def hat():
    """A sun hat: a wavy brim, a round crown, a cream band and a daisy."""
    n, m = 160, 40; a = np.linspace(0, 2 * np.pi, n, endpoint=False); u = np.linspace(0, 1, m)[:, None]; R = .30 + .40 * u; w = (.035 * np.sin(3 * a + .6) - .10) * u ** 1.6; V = []
    for g in (1, -1): V.append(np.stack([R * np.sin(a) * 1.06, -R * np.cos(a), w + g * .035 * np.sqrt(np.clip(1 - (2 * np.clip(u, .5, 1) - 1) ** 4, 0, 1))], -1).reshape(-1, 3))
    F = grid(n, m); mesh('brim', np.vstack(V), np.vstack([F, F[:, ::-1] + n * m]), np.repeat(ladder(np.broadcast_to(rgb(SKY), (m, 3)), .62 - .10 * (u[:, 0] < .12) + .12 * np.exp(-((u[:, 0] - .95) / .06) ** 2)), n, 0).tolist() * 2, .8)
    lathe([(.375, -.02), (.385, .06), (.37, .17), (.30, .28), (.17, .345), (.001, .36)], SKY, 'crown', 110, 1.0); t = np.linspace(0, 2 * np.pi, 13); lathe([(.385 + .022 * math.cos(q), .065 + .055 * math.sin(q)) for q in t], CREAM, 'hatband', 110, .6, fine=3)
    bloom((-.27, -.36, .09), .155, PETAL, face=(-.55, -1, .25), plump=.5, petals=7)


# ---------------------------------------------------------------- the chocolate bunny
def bunny():
    one_glint()
    C, M = '#93491E', '#C98247'
    with moved(rot=(0, 0, -40)):
        parts = [(egg_d((0, .14, .70), (.66, .66, .70)), C), (egg_d((0, -.22, .98), (.46, .42, .48)), C, .16)]
        for s in (-1, 1): parts += [(egg_d((s * .52, .00, .46), (.27, .49, .46)), C, .022), (rod_d((s * .54, -.36, .15), (s * .52, -.72, .14), .165, .160), C, .05), (rod_d((s * .22, -.46, .82), (s * .22, -.66, .16), .180, .150), C, .05), (egg_d((s * .22, -.76, .135), (.170, .21, .135)), C, .04)]
        parts += [(egg_d((.30, .92, .44), (.25, .25, .25)), M, .02), (egg_d((0, -.36, .24), (.30, .34, .24)), C, .03)]
        def ridge(V, col):
            # the haunch as in a mould: a dark crease where it leaves the body, a lighter edge along it
            body = parts[0][0](V); own = np.minimum(parts[2][0](V), parts[6][0](V)) < body; return ladder(col, .62 + own * (.16 * np.exp(-((body - .055) / .030) ** 2) - .20 * np.exp(-(body / .016) ** 2)))
        g = blend(parts, k=.10, step=.026, gloss=.40, name='bunny', tint=ridge)
        a = np.linspace(-np.pi, np.pi, 80); V, F = tube(np.stack([.40 * np.sin(a), -.20 - .40 * np.cos(a), 1.285 + .05 * np.cos(a) * -1], -1), .080, 16, caps=False); mesh('ribbon', V, F, '#FF82B6', .8)
        for s in (-1, 1):
            for q in (-.065, .065):
                for x in (s * .22 + q, s * .52 + q): V, F = tube(land(g, [(x, -1.6, z) for z in np.linspace(.20, .075, 7)], out=.004), .015 * np.array([.6, .9, 1, 1, 1, .9, .6]), 8); mesh('toe', V, F, '#5A2A10', 0)
        with moved(at=(0, -.22, 1.30), rot=(0, 0, 14)):
            parts = [(egg_d((0, -.04, .44), (.53, .50, .48)), C), (egg_d((-.18, -.42, .29), (.23, .20, .18)), C, .08), (egg_d((.18, -.42, .29), (.23, .20, .18)), C, .08)]
            for s in (-1, 1): parts += [(egg_d((s * .27, .20, 1.13), (.205, .115, .47), (-8, s * 13, 0)), C, .06)]
            f = blend(parts, k=.10, step=.026, gloss=lambda V: .42 - .42 * np.clip((-.16 - V[:, 1]) / .12, 0, 1), name='bunny.head')
            for s in (-1, 1):
                ball((s * .275, .10, 1.14), (.118, .040, .345), M, 'ear.in', 40, .35, rot=(-8, s * 13, 0)); smile(f, (s * .235, 0, .50), .088, .095, .033, '#2E1307')
                P = land(f, (s * .355, -1.8, .335), (0, 1, 0), -.018); ball(P[0], (.080, .03, .056), '#F58A9C', 'cheek', 20, .2); smile(f, (s * .066, 0, .255), .066, -.045, .023, '#2E1307')
            P = land(f, (0, -1.8, .375), (0, 1, 0)); ball(P[0] + (0, -.01, 0), (.076, .058, .054), '#F2738C', 'nose', 24, 1.0)
        with moved(at=(.03, -.70, 1.17), rot=(-8, 0, 18), scale=.86): bow()


PROPS = {
    'barrow': dict(build=barrow, size=(380, 300), ppu=97, at=(0, 1.0)),
    'sign': dict(build=sign, size=(330, 420), ppu=92, at=(0, 1.35)),
    'fence': dict(build=fence, size=(330, 240), ppu=86, at=(0, .65)),
    'bridge': dict(build=bridge, size=(320, 420), ppu=90, at=(0, 1.65)),
    'can': dict(build=can, size=(300, 300), ppu=78, at=(0, 1.1)),
    'basket': dict(build=basket, size=(320, 380), ppu=101, at=(0, 1.2)),
    'bunny': dict(build=bunny, size=(320, 420), ppu=104, at=(0, 1.35)),
}
