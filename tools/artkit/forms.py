"""Forms: what most things are built of, over the renderer's own (`toy.py`: mesh, lathe, tube, box, ball, plate, lettering). Lifted from the Easter
map's props (2026-12-25), where each was needed twice or more; plants are in `garden.py`, houses in `buildings.py`. `from forms import *` brings `toy` too.

    groups      moved (with moved(at, rot, scale): ... turns what is made inside), place (turn and set down finished objects), Heap (many small forms, one mesh)
    thrown      Throw (a lid, a cap: its tumble from how it sits to how it lies, the moments of it as `parts`, what the kit still turns it by)
    colour      tone (a step lighter or deeper), tint (a tone by its place on the ladder), mix, hexa, cloud (soft noise), pick
    bodies      blend(parts): one smooth body out of egg_d and rod_d (animals, figures); land puts a point on it, smile a closed happy eye;
                true_normals (a glossy skin without specks), smooth_edge (a glossy plate without teeth)
    boards      brick (a light rounded box, for hundreds), board (rounded, its grain along any axis), cutout (sawn to an outline), slab (an outline made thick),
                rounded / soft (an outline's corners), grain (their wood), post, plaster
    round       turned (a lathe coloured by its points), wrap (flat parts bent round a tower), hoop (a circle's points), ring (a hoop facing us), rope,
                bow (on a wall; on top of a thing `tails=False` and `tail`s laid over it), tail (a flat ribbon's end along points),
                curve (a smooth line through a few points), along (a turned form with its axis along d), wheel, tray (a flared tub)
    returns     one object: mesh, lathe, ball, box, board, cutout, slab, turned, ring, rope, tail; a list of them: bow, wheel, tray, smile, bloom, place, wrap;
                points and faces: tube, brick, skin; points: hoop, curve, rounded, soft, land; blend the distance to its body.
                `place` and `wrap` take one object, a list, or lists in a list, and stop at a None: a thing left behind at the origin is not seen until the render."""
import contextlib, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from toy import *
from toy import _spline

# The toys' colours: bases as `ladder` wants them (a face toward us comes out about a step darker and warmer than its base).
PINK, SKY, SUN, MINT, LILAC, ORANGE = '#FF77AE', '#2C9FF2', '#FFCF2B', '#5DC63B', '#9660E8', '#FF8B34'
WHITE, PETAL, LEMON, HEART, GOLD = '#FFFFFF', '#F5F1FC', '#FFE24D', '#FFB81E', '#FFC22C'      # PETAL: white flowers, a breath under white, or they melt together; LEMON: yellow that stays yellow in the shade
WOOD, OAK, BROWN, STONE, INK = '#C98A45', '#E2AC66', '#8A5730', '#F1DCC6', '#5B3418'
LEAF, GREENS = '#5FBF2E', ['#5FBF2E', '#7ACB34', '#48AE35', '#93D53C']


# ---------------------------------------------------------------- groups and many small forms
@contextlib.contextmanager
def moved(at=(0, 0, 0), rot=(0, 0, 0), scale=1.0):
    """Everything made inside is scaled, turned by `rot` degrees about x, then y, then z, and set down at `at` (one may stand in another)."""
    import bpy, mathutils
    had = set(bpy.context.scene.objects); yield
    e = mathutils.Euler([math.radians(a) for a in rot], 'XYZ'); sc = (scale,) * 3 if np.ndim(scale) == 0 else scale; M = mathutils.Matrix.LocRotScale(mathutils.Vector(at), e, mathutils.Vector(sc))
    for o in bpy.context.scene.objects:
        if o not in had: o.matrix_basis = M @ o.matrix_basis


def each(objs):
    """One object, a list, or lists in a list as one flat list; None is refused."""
    if objs is None or isinstance(objs, (np.ndarray, float, int)): raise TypeError(f'{type(objs).__name__} is no object: points and faces go to `mesh` first, and a form that gives nothing back would stay where it is')
    return [objs] if hasattr(objs, 'matrix_basis') else [o for q in objs for o in each(q)]


def place(objs, at=(0, 0, 0), z=0.0, x=0.0, y=0.0):
    """Turns `objs` by degrees (x, then y, then z) about the origin and moves them to `at`; returns them as a list."""
    import mathutils
    objs = each(objs); M = mathutils.Matrix.Translation(at) @ mathutils.Matrix.Rotation(math.radians(z), 4, 'Z') @ mathutils.Matrix.Rotation(math.radians(y), 4, 'Y') @ mathutils.Matrix.Rotation(math.radians(x), 4, 'X')
    for o in objs: o.matrix_basis = M @ o.matrix_basis
    return objs


class Throw:
    """A part thrown off a thing: one tumble about one axis from how it sits to how it lies, as a thrown thing turns (never first about one axis, then about another).

        fly = Throw(up=(.52, .47, -.71), spin=-5, yaw=-28, about=(0, 0, 1.15))
        PROPS['fly'] = dict(parts=fly.parts(lid, 19), ppu=170); PROPS['lid'] = dict(parts={'shut': fly.at(0, lid), 'rest': fly.at(1, lid)}, ppu=220)

    It sits turned by `yaw` degrees about z. It comes to lie with its top looking along `up` (y is away from us: a top that looks away and down shows us its inside), its edges
    turned by `spin`. `about` is its own middle where it was built; that point stays at the origin of every picture, so the kit moves only a point.
    `degrees` is the whole tumble, `in_view` how much of it is a turn of the flat picture (clockwise): between two moments the kit turns the picture by that."""
    def __init__(self, up, spin=0.0, yaw=0.0, about=(0, 0, 0)):
        self.yaw, self.about = yaw, about; n = unit(up); R = lambda **k: turn(np.eye(3), **k).T; M = R(z=math.degrees(math.atan2(n[1], n[0]))) @ R(y=math.degrees(math.acos(n[2]))) @ R(z=spin) @ R(z=yaw).T
        self.degrees = math.degrees(math.acos(np.clip((np.trace(M) - 1) / 2, -1, 1))); half = (M + np.eye(3)) / 2; self.axis = unit([M[2, 1] - M[1, 2], M[0, 2] - M[2, 0], M[1, 0] - M[0, 1]] if self.degrees < 179.9 else half[np.argmax(np.diag(half))]); a = math.radians(PITCH);      # just upside down, the difference is nothing
        self.in_view = self.degrees * (self.axis[1] * math.cos(a) - self.axis[2] * math.sin(a))

    def at(self, k, build):
        """A build: what `build` makes, at the share `k` of its tumble."""
        def made():
            import bpy, mathutils
            had = set(bpy.context.scene.objects); build(); bpy.context.view_layer.update(); m = mathutils.Matrix.Rotation(math.radians(self.degrees * k), 4, mathutils.Vector(self.axis)) @ mathutils.Matrix.Rotation(math.radians(self.yaw), 4, 'Z') @ mathutils.Matrix.Translation(-mathutils.Vector(self.about))
            for o in bpy.context.scene.objects:
                if o.type == 'MESH' and o not in had: o.matrix_world = m @ o.matrix_world
        return made

    def parts(self, build, n):
        """Its `n` moments as a prop's `parts`: '0' as it sits, the last as it lies."""
        return {str(j): self.at(j / (n - 1), build) for j in range(n)}


class Heap:
    """Many small forms as one mesh: `add(points, faces, colour, gloss)` each, `put(name)` makes the object. A crown of petals is one object, not a thousand."""
    def __init__(self, gloss=.5): self.gloss = gloss; self.V, self.Q, self.T, self.C, self.G, self.k = [], [], [], [], [], 0

    def add(self, V, F, col, gloss=None):
        gloss = self.gloss if gloss is None else gloss
        V = np.asarray(V, float).reshape(-1, 3); n = len(V)
        for f in (F if isinstance(F, list) else [F]): (self.Q if f.shape[1] == 4 else self.T).append(np.asarray(f) + self.k)
        self.V.append(V); self.C.append(np.broadcast_to(rgb(col) if isinstance(col, str) else np.asarray(col, float).reshape(-1, 3), (n, 3))); self.G.append(np.broadcast_to(np.asarray(gloss, float), (n,))); self.k += n

    def put(self, name='heap'):
        F = ([np.vstack(self.Q)] if self.Q else []) + ([np.vstack(self.T)] if self.T else []); return mesh(name, np.vstack(self.V), F, np.vstack(self.C), np.concatenate(self.G))

    done = put


# ---------------------------------------------------------------- colour
def tone(col, t):
    """`col` a step lighter (t > 0) or deeper (t < 0), by the shared ladder; `t` one or one a point."""
    t = np.asarray(t, float); return ladder(np.broadcast_to(rgb(col) if isinstance(col, str) else col, t.shape + (3,)), .62 + t)


def unit(v): v = np.asarray(v, float); return v / (np.linalg.norm(v, axis=-1, keepdims=True) + 1e-12)
def tint(col, t): return ladder(np.broadcast_to(rgb(col) if isinstance(col, str) else col, np.shape(t) + (3,)), t)
def lab(c): return oklab(rgb(c) if isinstance(c, str) else c)
def hexa(c): return '#%02X%02X%02X' % tuple(int(q * 255 + .5) for q in c)      # `bloom` takes only hex colours
def mix(a, b, k): k = np.asarray(k, float)[..., None]; return (rgb(a) if isinstance(a, str) else a) * (1 - k) + (rgb(b) if isinstance(b, str) else b) * k
def pick(r, cols, n): return np.array([rgb(c) for c in cols])[r.integers(len(cols), size=n)]


def cloud(P, seed=0, f=2.0, n=7):
    """A soft noise about -1 to 1 at the points `P`."""
    r = np.random.default_rng(seed); K = unit(r.normal(size=(n, 3))) * f * r.uniform(.6, 1.7, (n, 1)); return np.sin(np.asarray(P) @ K.T * 2 * np.pi / 2 + r.uniform(0, 6.28, n)).sum(-1) / n ** .5 / 1.4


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


def smooth_edge(o, d, ppu, thick, round_, at=(0, 0, 0), upright=True, soft=.014):
    """A `plate`'s own normals from the exact distance `d` its mask was cut by (negative inside, the same `ppu`, `thick`, `round_`, `at`): its mask is a lattice, so without them a light
    runs along its rounded edge in fine teeth. For a plate with gloss over .25."""
    from scipy import ndimage as nd
    n = len(o.data.vertices); v = np.empty(n * 3, np.float32); o.data.vertices.foreach_get('co', v); v = v.reshape(-1, 3) - np.asarray(at, float); q = nd.gaussian_filter(-np.asarray(d, float), soft * ppu); gy, gx = np.gradient(q * ppu); g = np.hypot(gx, gy) + 1e-9; read = lambda a: nd.map_coordinates(a, [d.shape[0] - 1 - v[:, 2 if upright else 1] * ppu, v[:, 0] * ppu], order=1, mode='nearest')
    k = np.clip(read(q) / round_, .02, 1); slope = thick / round_ * (1 - k) / np.sqrt(1 - (1 - k) ** 2) * np.clip(read(g), 0, 1); x, y = -slope * read(gx / g), slope * read(gy / g); N = np.stack([x, -np.ones(n), y] if upright else [x, y, np.ones(n)], -1); own = np.empty(n * 3, np.float32); o.data.vertices.foreach_get('normal', own); N = unit(N) * (1 if (N * own.reshape(-1, 3)).sum() > 0 else -1)      # the way its faces look (a lying plate's look down)
    o.data.normals_split_custom_set_from_vertices(N.astype(np.float32)); return o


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
    t = np.linspace(-1, 1, 17)[:, None]; P = np.asarray(at, float) + np.asarray(side, float) * w * t + np.asarray(up, float) * h * (1 - t * t); P = land(f, P - 1.5 * np.asarray(d, float), d, r * .35); V, F = tube(P, r * (1 - .35 * np.abs(t[:, 0]) ** 3), 10); return [mesh(name, V, F, col, .5)] + [ball(P[i], r * .66, col, name, 10, .3) for i in (0, -1)]


# ---------------------------------------------------------------- boards
def grain(col, u, v, seed=0, lines=4, wid=.012, deep=.22, tone=0.0, knot=None):
    """Wood: `u` along it and `v` across it; a few wandering darker lines, one side a breath lighter, perhaps a knot at (u, v, radius)."""
    r = np.random.default_rng(seed); lo, hi = v.min(), v.max(); t = np.full(u.shape, .62 + tone); w = u * 0
    if knot: q = np.hypot((u - knot[0]) * .55, v - knot[1]); w = np.where(v > knot[1], 1, -1) * knot[2] * 1.5 * np.exp(-(q / (knot[2] * 2.2)) ** 2)
    for i in range(lines):
        y = lo + (hi - lo) * (i + .5 + r.uniform(-.28, .28)) / lines; a, b, c = r.uniform(0, 6.3, 3); L = np.ptp(u); y = y + .10 * (hi - lo) / lines * (np.sin(u / L * 5 + a) + .6 * np.sin(u / L * 11 + b)); cut = np.clip(1.5 * np.sin(u / L * r.uniform(3, 7) + c) + .9, 0, 1); t = t - deep * r.uniform(.6, 1) * cut * np.exp(-((v - w - y) / wid) ** 2)
    if knot: t = t - deep * 1.3 * np.exp(-((q - knot[2]) / (wid * 1.3)) ** 2) - deep * 1.4 * np.exp(-(q / (knot[2] * .45)) ** 2)
    return ladder(np.broadcast_to(rgb(col), (*u.shape, 3)), np.clip(t, .05, .9))


def brick(size, r, k=4, core=5):
    """A rounded box's points and quads (welded, so its edges are smooth), light enough for hundreds: 6 (2k + core)^2 points at most."""
    h = np.asarray(size, float) / 2; r = min(r, *(h * .999)); VV, FF, b = [], [], 0
    def line(L): e = np.tan(np.linspace(0, np.pi / 4, k + 1)); q = L - r; return np.concatenate([-q - r * e[::-1], np.linspace(-q, q, core + 2)[1:-1], q + r * e])
    for ax in range(3):
        i, j = [q for q in range(3) if q != ax]; u, w = line(h[i]), line(h[j])
        for sg in (-1, 1):
            P = np.zeros((len(u), len(w), 3)); P[..., ax] = sg * h[ax]; P[..., i] = u[:, None]; P[..., j] = w[None]; I = np.clip(P, -(h - r), h - r); D = P - I; D /= np.linalg.norm(D, axis=-1, keepdims=True) + 1e-12
            F = grid(len(w), len(u), wrap=False); VV.append((I + D * r).reshape(-1, 3)); FF.append((F if (sg > 0) == (ax != 1) else F[:, ::-1]) + b); b += len(VV[-1])
    V = np.vstack(VV); _, first, inv = np.unique(np.round(V, 5), axis=0, return_index=True, return_inverse=True); return V[first], inv.ravel()[np.vstack(FF)]


def board(c, size, r, col, rot=(0, 0, 0), step=(.03, .03, .03), gloss=.35, bend=None, name='board', seed=0, along=0, lines=4, wood=True, **kw):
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


def soft(P, it=2, step=.06):
    """A closed outline with its corners rounded: points every `step`, then smoothed `it` times."""
    P = np.asarray(P, float); Q = []
    for a, b in zip(P, np.roll(P, -1, 0)): m = max(1, int(np.linalg.norm(b - a) / step)); Q.append(a + (b - a) * (np.arange(m) / m)[:, None])
    Q = np.vstack(Q)
    for _ in range(it): Q = .25 * np.roll(Q, 1, 0) + .5 * Q + .25 * np.roll(Q, -1, 0)
    return Q


def slab(P, d, r, col, name='slab', gloss=.3, y=0.0):
    """The outline `P` (x, z; counter-clockwise from the front, star-shaped about its middle) cut `d` deep, its edges rounded by `r`, its middle at `y`."""
    P = np.asarray(P, float); c = (P.min(0) + P.max(0)) / 2; N = (P - c) / np.linalg.norm(P - c, axis=1, keepdims=True); rings = []; inn = P - N * r      # drawn in toward the middle, never along the edge's own normal: that folds at a point
    for k in (1e-3, .25, .45, .62, .78, .90): rings.append((c + (inn - c) * k, -d / 2))
    for t in np.linspace(0, np.pi / 2, 6): rings.append((P - N * r * (1 - np.sin(t)), -d / 2 + r * (1 - np.cos(t))))
    m = 6; rings += [(P, q) for q in np.linspace(-d / 2 + r, d / 2 - r, m)[1:-1]]; rings += [(p, -q) for p, q in rings[11::-1]]
    V = np.vstack([np.column_stack([p[:, 0], np.full(len(p), q + y), p[:, 1]]) for p, q in rings]); return mesh(name, V, grid(len(P), len(rings))[:, ::-1], col(V) if callable(col) else col, gloss)


def post(h, r, col=WOOD, seed=1, name='post'):
    """A squared post `h` high standing on the origin, a little out of true, its top cut with a soft bevel."""
    def bend(V): V = V.copy(); k = 1 + .05 * np.sin(V[:, 2] * 5 + seed) - .06 * V[:, 2] / h; V[:, 0] *= k; V[:, 1] *= k; return V
    return board((0, 0, h / 2), (2 * r, 2 * r, h), r * .42, col, step=(.014, .014, .03), along=2, lines=4, bend=bend, seed=seed, name=name, wid=.014, deep=.26)


def plaster(lo=0.0, col='#FFF0DA'):
    """The colour of a cream wall: warm at its foot, a cloud of tones over it."""
    def f(V): return tone(col, .035 * np.sin(V[:, 0] * 3.1 + V[:, 1] * 2 + 1) * np.sin(V[:, 2] * 4.2 + V[:, 0]) - .16 * np.exp(-np.clip(V[:, 2] - lo, 0, 9) / .16) - .01)
    return f


# ---------------------------------------------------------------- round things
def _sp(y, q):
    from toy import _spline
    return _spline(np.asarray(y, float), np.asarray(q, float))


def turned(profile, col, name='turned', nu=140, fine=8, gloss=.15):
    """A lathe whose `col` may be a function of its points (n x 3)."""
    P = np.asarray(profile, float); q = np.linspace(0, len(P) - 1, (len(P) - 1) * fine + 1); R, Z = np.maximum(_sp(P[:, 0], q), 0), _sp(P[:, 1], q); a = np.linspace(0, 2 * np.pi, nu, endpoint=False); V = np.stack([R[:, None] * np.sin(a), -R[:, None] * np.cos(a), np.broadcast_to(Z[:, None], (len(q), nu))], -1).reshape(-1, 3); return mesh(name, V, grid(nu, len(q)), col(V) if callable(col) else col, gloss)


def wrap(objs, R, at=0.0):
    """Bends flat front parts (y = 0 the wall, -y out of it) round a tower whose radius at height z is `R(z)`, about `at` degrees from its front."""
    objs = each(objs)
    for o in objs:
        me = o.data; v = np.empty(len(me.vertices) * 3, np.float32); me.vertices.foreach_get('co', v); m = np.array(o.matrix_basis); v = v.reshape(-1, 3) @ m[:3, :3].T + m[:3, 3]; r0 = R(v[:, 2]); a = v[:, 0] / np.maximum(r0.mean(), .1) + math.radians(at); q = r0 - v[:, 1]; me.vertices.foreach_set('co', np.column_stack([q * np.sin(a), -q * np.cos(a), v[:, 2]]).astype(np.float32).ravel()); me.update()
        import mathutils
        o.matrix_basis = mathutils.Matrix.Identity(4)
    return objs


def hoop(R, z, n=90): a = np.linspace(-np.pi, np.pi, n); return np.stack([R * np.sin(a), -R * np.cos(a), np.full(n, z)], -1)


def ring(R, r, col, name='ring', gloss=.8, metal=0.0, nu=72, sq=1.0):
    """A hoop facing the viewer (in the x-z plane), its middle at 0."""
    a = np.linspace(0, 2 * np.pi, nu, endpoint=False); b = np.linspace(0, 2 * np.pi, 16, endpoint=False)[:, None]; q = R + r * np.cos(b); return mesh(name, np.stack([q * np.sin(a), np.broadcast_to(r * sq * np.sin(b), (16, nu)), q * np.cos(a)], -1).reshape(-1, 3), np.vstack([grid(nu, 16), np.stack([15 * nu + np.arange(nu), 15 * nu + (np.arange(nu) + 1) % nu, (np.arange(nu) + 1) % nu, np.arange(nu)], -1)]), col, gloss, metal=metal)


def rope(P, r, col='#F3D9A0', name='rope', twist=9.0, n=20):
    """A thick twisted rope along the points `P`: three strands, their hollows darker; `twist` turns a unit of length."""
    P = np.asarray(P, float); L = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(P, axis=0), axis=1))]); q = np.linspace(0, L[-1], max(8, int(L[-1] / r * 4))); P = np.stack([np.interp(q, L, P[:, k]) for k in range(3)], -1); V, F = tube(P, r, n, caps=True); m = len(P); a = np.linspace(0, 2 * np.pi, n, endpoint=False); s = np.abs(np.cos(1.5 * (a[None] + q[:, None] * twist))); W = V[:n * m].reshape(m, n, 3); W[:] = P[:, None] + (W - P[:, None]) * (.80 + .28 * s)[..., None]; C = ladder(np.broadcast_to(rgb(col), (m, n, 3)), .20 + .48 * s ** .7).reshape(-1, 3); return mesh(name, V, F, np.vstack([C, C[:2]]), .15)


def bow(col='#FF82B6', name='bow', tails=True):
    """A plump bow about 1.5 wide with its knot at the origin, looking toward -y: two puffed loops with folds, a knot, two notched tails that hang straight down (for a wall; on
    top of a thing they would go through it: `tails=False`, and `tail`s laid over its edge)."""
    out = []
    for s in (-1, 1):
        # the tails first, behind
        n, m = 26, 13; u, w = np.meshgrid(np.linspace(0, 1, n), np.linspace(-1, 1, m), indexing='ij'); L = .74 * (1 - .20 * (1 - np.abs(w)) * u ** 6); W = .075 + .125 * u ** .8; x = s * (.04 + .30 * u ** 1.1) + W * w * .97; z = -.03 - L * u + s * w * W * .22; y = .03 - .05 * np.sin(u * 4.6) - .035 * np.cos(w * 1.5); th = .032 * np.sqrt(np.clip(1 - w ** 6, 0, 1)) * np.sqrt(np.clip(1 - u ** 14, 0, 1)); T = [np.stack([x, y - q * th, z], -1).reshape(-1, 3) for q in (1, -1)]; F = grid(m, n, wrap=False); c = ladder(np.broadcast_to(rgb(col), (n, m, 3)), .60 - .26 * np.exp(-(u / .16) ** 2) - .13 * np.exp(-((w - .15 * s) / .16) ** 2) * (1 - u))
        if tails: out.append(mesh(name + '.tail', np.vstack(T), np.vstack([F, F[:, ::-1] + n * m]), np.vstack([c.reshape(-1, 3)] * 2), .5))
        # a loop: a cushion pinched at the knot, folds running out of it
        nn = 56; v = np.linspace(1e-3, np.pi - 1e-3, nn); a = np.linspace(0, 2 * np.pi, 2 * nn, endpoint=False); X = np.broadcast_to(-np.cos(v)[:, None], (nn, 2 * nn)); R = np.sin(v)[:, None]; q = (X + 1) / 2; fold = np.cos(a * 6 + .5) * np.exp(-(q / .42) ** 2); rr = R * (.16 + .84 * q ** .85) * (1 + .10 * fold); x = s * (.05 + .64 * q); z = .315 * rr * np.cos(a) + .13 * q ** 1.4; y = .17 * rr * np.sin(a) - .05 * q; dent = np.exp(-((q - .60) / .17) ** 2 - ((np.cos(a) - .0) * R / .42) ** 2) * (np.sin(a) < 0); y = y + .055 * dent; c = ladder(np.broadcast_to(rgb(col), (nn, 2 * nn, 3)), .62 - .30 * np.exp(-(q / .20) ** 2) - .16 * np.clip(-fold, 0, 1) - .17 * dent); out.append(mesh(name + '.loop', np.stack([x, y, z], -1).reshape(-1, 3), grid(2 * nn, nn), c.reshape(-1, 3), .8))
    return out + [ball((0, -.09, 0), (.125, .10, .145), col, name + '.knot', 28, .9, warp=lambda D: 1 + .05 * np.cos(np.arctan2(D[:, 0], D[:, 2]) * 4))]


def tail(P, W, col='#FF82B6', notch=.16, thick=.022, up=(0, -.35, .94), name='tail', gloss=.7):
    """A flat end of ribbon through the points `P`, `W` half wide, its upper side toward `up`, a lighter line along each edge, its end cut in a notch."""
    P = curve(P, 60); n, m = 60, 17; w = np.linspace(-1, 1, m); D = unit(np.gradient(P, axis=0)); S = unit(np.cross(D, np.asarray(up, float))); N = np.cross(S, D); u = np.linspace(0, 1, n)[:, None]; X = P[:, None] + S[:, None] * (W * w)[None, :, None] - D[:, None] * (notch * (1 - np.abs(w)) * u ** 10)[..., None]; edge = np.sqrt(np.clip(1 - np.abs(w) ** 8, 0, 1)) * np.sqrt(np.clip(1 - u ** 40, 0, 1))
    T = [(X + N[:, None] * (sg * thick * edge)[..., None]).reshape(-1, 3) for sg in (1, -1)]; F = grid(m, n, wrap=False); c = tone(col, np.broadcast_to(-.13 * np.exp(-u / .12) + .16 * (np.abs(np.abs(w) - .72) < .09), (n, m))); return mesh(name, np.vstack(T), np.vstack([F, F[:, ::-1] + n * m]), np.vstack([c.reshape(-1, 3)] * 2), gloss)


def curve(P, n=24):
    """A smooth line through a few points."""
    P = np.asarray(P, float); q = np.linspace(0, len(P) - 1, n); return np.stack([_spline(P[:, k], q) for k in range(P.shape[1])], -1)


def along(p, d):
    """The place of a turned form set at `p`, its axis along `d`."""
    import mathutils; v = mathutils.Vector([float(q) for q in d]); return mathutils.Matrix.Translation(mathutils.Vector([float(q) for q in p])) @ v.to_track_quat('Z', 'Y').to_matrix().to_4x4()


def tray(bottom, top, z0, z1, wall, col, inside, rim, nu=220):
    """A flaring tub: rounded rectangles (x0, x1, half y, corner) at its bottom and top, walls `wall` thick, a rolled rim; the tub, its inside and its rim."""
    a = np.linspace(0, 2 * np.pi, nu, endpoint=False)
    def hoop(R, grow=0.0):
        x0, x1, hy, _ = R; cx, hx = (x0 + x1) / 2, (x1 - x0) / 2; p = 4.6; c, s = np.cos(a), np.sin(a); q = (np.abs(c) ** p + np.abs(s) ** p) ** (-1 / p); return np.stack([cx + (hx + grow) * q * c, (hy + grow) * q * s], -1)
    def at(t, grow=0.0): R = tuple(np.array(bottom) * (1 - t) + np.array(top) * t); return hoop(R, grow), z0 + (z1 - z0) * t
    rows = [(0, -.45), (0, -.12), (.0, -.03), (.04, 0)] + [(t, .035 * math.sin(math.pi * t)) for t in np.linspace(.08, 1, 16)]; V = []
    for t, g in rows: p, z = at(t, g); z = z - (.05 if g < -.02 and t == 0 else .03 if t == 0 else 0); V.append(np.column_stack([p, np.full(nu, z)]))
    out = [mesh('tub', np.vstack(V), grid(nu, len(V)), col, .9)]; V = []
    for t, g in [(1, -wall)] + [(t, -wall) for t in np.linspace(.9, .15, 6)]: p, z = at(t, g); V.append(np.column_stack([p, np.full(nu, z)]))
    out.append(mesh('tub.in', np.vstack(V), grid(nu, len(V)), inside, .3)); p, z = at(1, -wall * .35); P = np.column_stack([p, np.full(nu, z)]); P = np.vstack([P, P[:2]]); v, f = tube(P, wall * .85, 14, caps=False); return out + [mesh('tub.rim', v, f, rim, 1.0)]


def wheel(R, r, tyre='#7A4A2A', rim=SUN, hub=PINK, spokes=6):
    """A wheel of half width `R` in the plane y = 0 about the origin, its tyre `r` thick: tyre, rim, plump spokes, hub on both sides."""
    with moved(rot=(90, 0, 0)):
        def hoop(R, a, b, col, name, g, dz=0.0): t = np.linspace(0, 2 * np.pi, 21); return lathe([(R + a * math.cos(q), dz + b * math.sin(q)) for q in t], col, name, 110, g, fine=2)
        out = [hoop(R - r, r, r * 1.05, tyre, 'tyre', .55), hoop(R - 2.05 * r, r * .52, r * .80, rim, 'rim', 1.0)]
        for i in range(spokes):
            a = 2 * math.pi * i / spokes + .26; d = np.array([math.cos(a), math.sin(a), 0]); q = np.linspace(.10, R - 2.2 * r, 8); V, F = tube(d * q[:, None], np.interp(q, [.1, R - 2.2 * r], [r * .52, r * .40]), 12); out.append(mesh('spoke', V, F, rim, .9))
        for s in (1, -1): out.append(lathe([(.001, .0), (r * 1.55, .0), (r * 1.65, s * r * .7), (r * 1.25, s * r * 1.25), (r * .7, s * r * 1.45), (.001, s * r * 1.5)], hub, 'hub', 48, 1.0, fine=4))
    return out
