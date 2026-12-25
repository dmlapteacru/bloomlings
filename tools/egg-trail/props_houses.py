"""Egg Trail's buildings and landings: two landings, the golden egg's stage, two cottages, a windmill, a flower arch, a hen-house.
Toys of `tools/artkit/toy.py`. Everything here is modelled at 1 = 100 px of the map and shrunk for the camera
at the end (`prop`), so the shared lamps light a cottage and the wide stage alike."""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'artkit'))
from toy import *

PINK, SKY, SUN, MINT, LILAC, ORANGE = '#FF77AE', '#2C9FF2', '#FFCF2B', '#5DC63B', '#9660E8', '#FF8B34'
CREAM, STONE, WOOD, OAK, LEAF, WHITE = '#FFF1DC', '#F1DCC6', '#C98A45', '#E2AC66', '#5FBF2E', '#FFFFFF'
GREENS = ['#5FBF2E', '#7ACB34', '#48AE35', '#93D53C']


# ---------------------------------------------------------------- many small forms in one mesh
class Heap:
    """Many small forms in one mesh: `add` each, `done` makes the object."""
    def __init__(s): s.V, s.F, s.C, s.G, s.k = [], [], [], [], 0
    def add(s, V, F, col, gloss=.6):
        n = len(V); c = rgb(col) if isinstance(col, str) else np.asarray(col, float); s.V.append(V); s.F.append(F + s.k); s.C.append(np.broadcast_to(c, (n, 3))); s.G.append(np.broadcast_to(gloss, (n,))); s.k += n
    def done(s, name='heap'): return mesh(name, np.vstack(s.V), np.vstack(s.F), np.vstack(s.C), np.concatenate(s.G))


def tone(col, t):
    """`col` a step lighter (t > 0) or deeper (t < 0), by the shared ladder; `t` one or one a point."""
    t = np.asarray(t, float); return ladder(np.broadcast_to(rgb(col) if isinstance(col, str) else col, t.shape + (3,)), .62 + t)


def hexa(c): return '#%02X%02X%02X' % tuple(int(q * 255 + .5) for q in c)      # `bloom` takes only hex colours
def mix(a, b, k): k = np.asarray(k, float)[..., None]; return (rgb(a) if isinstance(a, str) else a) * (1 - k) + (rgb(b) if isinstance(b, str) else b) * k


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


def pick(r, cols, n): return np.array([rgb(c) for c in cols])[r.integers(len(cols), size=n)]


# ---------------------------------------------------------------- the ground they stand on
def cushion(rx, ry, top=0.0, deep=.42, seed=1, at=(0, 0), bare=None, dens=120, lobes=13, blade=1.15):
    """A cushion of lush grass, its top at `top`, its uneven edge hanging over `deep`: a mound, short blades on it and longer locks round its rim.
    `bare(x, y)` tells where nothing need grow (under a stone)."""
    r = np.random.default_rng(seed); ph = r.uniform(0, 6.28, 4); nu, nv = 150, 26; th = np.linspace(0, 2 * np.pi, nu, endpoint=False)
    def wob(a): return 1 + .035 * np.sin(2 * a + ph[0]) + .03 * np.sin(3 * a + ph[1]) + .022 * np.sin(5 * a + ph[2])
    def phase(a): return (a * lobes / (2 * np.pi) + .35 * np.sin(2 * a + ph[3]) + .25 * np.sin(5 * a + ph[1])) % 1
    def lobe(a): q = phase(a); return np.sqrt(np.clip(1 - (2 * q - 1) ** 2, 0, 1))
    pr = np.array([(0, 0), (.45, -.01), (.74, -.06), (.88, -.17), (.965, -.38), (.985, -.62), (.94, -.86), (.80, -1.0)]); q = np.linspace(0, len(pr) - 1, nv); R, Z = _sp(pr[:, 0], q), _sp(pr[:, 1], q)
    def surf(R, Z, a): lb = lobe(a); w = wob(a) * (1 + .035 * (lb - .5) * np.clip(-Z * 3, 0, 1)); return np.stack([at[0] + rx * R * w * np.sin(a), at[1] - ry * R * w * np.cos(a), top + deep * Z * (.74 + .36 * lb)], -1)
    V = surf(R[:, None], Z[:, None], th[None]); c = tone('#7FCB2E', np.broadcast_to((-.05 + .33 * Z)[:, None], (nv, nu))); mesh('mound', V.reshape(-1, 3), grid(nu, nv), c.reshape(-1, 3), .1)
    # the top's blades
    n = int(dens * rx * ry * np.pi / blade ** 2); a = r.uniform(0, 2 * np.pi, n); s = np.sqrt(r.random(n)) * .985; i = np.interp(s, R[:nv // 2], np.arange(nv // 2)); z = np.interp(s, R[:nv // 2], Z[:nv // 2]); P = surf(s, z, a); keep = np.ones(n, bool) if bare is None else ~bare(P[:, 0], P[:, 1]); P, a, s = P[keep], a[keep], s[keep]; n = len(P)
    o = np.argsort(-P[:, 1]); P, a, s = P[o], a[o], s[o]; patch = np.sin(P[:, 0] * 2.3 + ph[0]) * np.cos(P[:, 1] * 2.9 + ph[1]); D = np.stack([np.sin(a) * s * .45 + r.normal(0, .30, n), -np.cos(a) * s * .35 + r.normal(0, .15, n), np.ones(n)], -1); D /= np.linalg.norm(D, axis=1, keepdims=True)
    G = np.array([rgb('#86D437'), rgb('#A2DF45'), rgb('#6BC734')]); col = G[np.clip(np.round(1 + .8 * patch + r.normal(0, .45, n)).astype(int), 0, 2)]
    h = Heap(); h.add(*ribbon(P - D * .03, D, r.uniform(.13, .21, n) * blade, r.uniform(.026, .040, n) * blade, col, bend=np.stack([D[:, 0] * .4, D[:, 1] * .2, np.full(n, -.12)], -1), root=-.17, tip=.09), .04)
    # the rim's locks, from the lower ones out to the upper ones: each leans to the middle of its lobe, the longest there, so they gather in tufts
    rows = np.array([(-.66, .22, .062, 1.0, -.15, 52), (-.50, .23, .066, .85, -.09, 54), (-.34, .23, .066, .62, -.04, 54), (-.21, .22, .062, .30, .0, 54), (-.12, .21, .058, .0, .02, 54), (-.06, .20, .052, -.22, .04, 52), (-.03, .18, .048, -.45, .05, 46)])
    fall = np.clip(-np.gradient(Z) * deep / np.maximum(np.gradient(R) * ry, 1e-3), 0, 2)      # the slope at each ring: a lock steeper than it would dive into the mound
    k = max(7, int(round(7 * (ry / 1.6) ** .8 / blade * 1.1)))      # a wider cushion needs more rows to cover the same slope
    for lv, L, W, down, dk, m in np.stack([np.interp(np.linspace(0, 6, k), np.arange(7), rows[:, i]) for i in range(6)], -1):
        m = int(m * (rx + ry) / 2); a = np.linspace(0, 2 * np.pi, m, endpoint=False) + r.uniform(-.4, .4, m) * 2 * np.pi / m; lb, q = lobe(a), phase(a); P = surf(np.full(m, np.interp(-lv, -Z, R)) * .975, np.full(m, lv), a) + [0, 0, .02]; back = np.clip(-np.cos(a) * 1.4, 0, 1); sl = np.interp(-lv, -Z, fall); dn = min(down, sl * .9 - .08) * (1 - back); side = -(2 * q - 1) * .42 * (1 - back); D = np.stack([np.sin(a) * (1 - .35 * dn) + np.cos(a) * side, -np.cos(a) * (1 - .35 * dn) + np.sin(a) * side, -dn + back * .9], -1) + r.normal(0, .09, (m, 3)); D /= np.linalg.norm(D, axis=1, keepdims=True); grow = 1 - .42 * (1 - lb) * (1 - back)
        col = G[r.integers(3, size=m)]; h.add(*ribbon(P, D, L * grow * r.uniform(.85, 1.2, m) * blade, W * r.uniform(.85, 1.2, m) * blade, ladder(col, np.full(m, .62 + dk)), bend=np.stack([np.zeros(m), np.zeros(m), (-.42 + .10 * (down > .5)) * min(1, sl / .5) * (1 - back)], -1), root=-.24, tip=.12, ridge=.6, sharp=.55), .04)
    h.done('turf')


def _sp(y, q):
    from toy import _spline
    return _spline(np.asarray(y, float), np.asarray(q, float))


def tuft(points, h=.3, seed=2, n=6, col='#6CC530', w=.13):
    """Standing tufts of broad blades at `points`."""
    r = np.random.default_rng(seed); P, D, L = [], [], []
    for p in points:
        for j in range(n): a = (j + .5) / n * 2 - 1 + r.uniform(-.12, .12); P.append((p[0] + a * h * .20, p[1] + r.uniform(-.03, .03), p[2] - .03)); D.append((a * .75, r.uniform(-.25, .1), 1.0)); L.append(h * (1.1 - .42 * abs(a)) * r.uniform(.85, 1.12))
    D = np.array(D); D /= np.linalg.norm(D, axis=1, keepdims=True); m = len(P); L = np.array(L); H = Heap(); H.add(*ribbon(P, D, L, L * w, pick(r, [col, '#8AD338', '#55B531'], m), bend=np.stack([D[:, 0] * .5, D[:, 1] * .3, np.full(m, -.18)], -1), rows=8, sharp=.6), .3); return H.done('tuft')


def rosettes(points, seed=3, L=.34, cols=GREENS, n=8, lift=.34, heap=None):
    """Leaves in a ring about each of `points` (x, y, z[, scale]): the green a flower sits in."""
    r = np.random.default_rng(seed); h = heap or Heap(); P, D, N, S = [], [], [], []
    for p in points:
        s = p[3] if len(p) > 3 else 1; a0 = r.uniform(0, 6.28)
        for j in range(n): a = a0 + 2 * math.pi * j / n + r.uniform(-.2, .2); u = r.uniform(.6, 1.2) * lift; P.append((p[0] + .05 * s * math.sin(a), p[1] - .05 * s * math.cos(a), p[2])); D.append((math.sin(a), -.8 * math.cos(a), u)); N.append((-math.sin(a) * u * .7, math.cos(a) * u * .7 - .55, 1.0)); S.append(L * s * r.uniform(.8, 1.15))
    S = np.array(S); m = len(P); leaves(P, D, N, S, S * .30, pick(r, cols, m), lt=r.uniform(-.10, .08, m), heap=h); return h if heap else h.done('leaves')


def foliage(balls, leaf=.24, dens=26, seed=4, cols=GREENS, flat=1.0):
    """Bushes: leaves laid like shingles over the balls (x, y, z, rx, ry, rz), light above and deep below, dark green within."""
    r = np.random.default_rng(seed); h = Heap(); cores = []; balls = [np.asarray(b, float) for b in balls]; zs = [b[2] - b[5] for b in balls], [b[2] + b[5] for b in balls]; lo, hi = min(zs[0]), max(zs[1])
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


# ---------------------------------------------------------------- stone
def pebble(c, size, col='#C9BDC6', seed=0, moss=False):
    """A small round-cornered stone, a little uneven; `moss` greens its top."""
    r = np.random.default_rng(seed); k = r.normal(0, 1, (4, 3)); ph = r.uniform(0, 6.28, 4)
    def w(D): return 1 + .05 * sum(np.sin(D @ k[i] * 2.2 + ph[i]) for i in range(4)) - .10 * np.abs(D[:, 0] * D[:, 2])
    def cc(D):
        b = tone(col, .05 * np.sin(D @ k[0] * 3 + ph[1]) + .04 * np.sin(D @ k[1] * 5)); m = np.clip((D[:, 2] - .50 + .16 * np.sin(D[:, 0] * 6 + ph[2]) + .08 * np.sin(D[:, 1] * 9)) / .06, 0, 1) if moss else np.zeros(len(D)); return mix(b, tone('#78C634', .07 * np.sin(D[:, 0] * 17 + 3 * np.sin(D[:, 1] * 9) + ph[3]) * np.sin(D[:, 1] * 19 + 2 * np.sin(D[:, 0] * 11)) - .16 * m * (m < .98)), m)
    return ball(c, size, cc, 'stone', 40, .06, warp=w)


def drum(R, z1, z0, col=STONE, ring=.80, blocks=12, seed=1, bevel=.07, nu=480, squash=1.0, top_joints=5, off=(0, 0)):
    """A round of stone from `z0` up to its top at `z1`: a rim of wedge blocks with soft joints about a paved middle, its edge bevelled."""
    r = np.random.default_rng(seed); b = bevel; S = [(1e-3, z1, 0, 1)] + [(x * R, z1, 0, 1) for x in np.linspace(.04, (R - b) / R, 60)] + [(R - b + b * math.sin(t), z1 - b + b * math.cos(t), math.sin(t), math.cos(t)) for t in np.linspace(.12, math.pi / 2, 9)] + [(R, z, 1, 0) for z in np.linspace(z1 - b - .02, z0, 12)]
    S = np.array(S); th = np.linspace(0, 2 * np.pi, nu, endpoint=False); J = np.sort((np.arange(blocks) + r.uniform(-.20, .20, blocks)) * 2 * np.pi / blocks + .13); q = np.abs((th[None] - J[:, None] + np.pi) % (2 * np.pi) - np.pi).min(0); which = np.searchsorted(J, th) % blocks; tn = r.uniform(-.055, .055, blocks)[which]
    rr = S[:, 0:1]; out = (rr >= ring * R) | (S[:, 2:3] > .5); gw = .030; g = np.exp(-(q[None] * np.maximum(rr, .3) / gw) ** 2) * out; g = np.maximum(g, np.exp(-((rr - ring * R) / gw) ** 2) * (S[:, 3:4] > .9))
    a = np.broadcast_to(th[None], g.shape); x, y = rr * np.sin(a), rr * np.cos(a); inner = (rr < ring * R) & (S[:, 3:4] > .9); cell = np.zeros(g.shape)
    if top_joints:
        # the middle's paving: a few straight joints between uneven slabs
        ta = 2 * np.pi * (np.arange(top_joints) + r.uniform(-.22, .22, top_joints)) / top_joints + r.uniform(0, 6); pts = np.vstack([r.uniform(-.12, .12, (1, 2)), np.stack([np.sin(ta), np.cos(ta)], -1) * r.uniform(.62, .78, (top_joints, 1))]) * ring * R; d = np.sqrt((x[..., None] - pts[:, 0]) ** 2 + (y[..., None] - pts[:, 1]) ** 2); o = np.sort(d, -1); e = (o[..., 1] - o[..., 0]) * .5; g = np.maximum(g, np.exp(-(e / (gw * .8)) ** 2) * inner * .85); cell = r.uniform(-.05, .05, len(pts))[d.argmin(-1)] * inner
    lt = tn[None] * out + cell + .018 * np.sin(x * 7 + 2 * np.sin(y * 9)) + .015 * np.sin(y * 13 + 3 * x) - .30 * g ** 1.3 - .05 * (S[:, 2:3] > .9); depth = .030 * g; N = np.stack([S[:, 2:3] * np.sin(a), -S[:, 2:3] * np.cos(a), np.broadcast_to(S[:, 3:4], g.shape)], -1); V = np.stack([x, -y, np.broadcast_to(S[:, 1:2], g.shape)], -1) - N * depth[..., None]; V[..., 1] *= squash; V[..., 0] += off[0]; V[..., 1] += off[1]
    return mesh('drum', V.reshape(-1, 3), grid(nu, len(S))[:, ::-1], tone(col, lt).reshape(-1, 3), .35 * (1 - g.ravel()))


# ---------------------------------------------------------------- building parts
def place(objs, at=(0, 0, 0), z=0.0, x=0.0, y=0.0):
    """Turns `objs` by degrees (x, then y, then z) about the origin and moves them to `at`; returns them as a list."""
    import mathutils
    objs = [objs] if hasattr(objs, 'matrix_basis') else [o for o in objs if o]; M = mathutils.Matrix.Translation(at) @ mathutils.Matrix.Rotation(math.radians(z), 4, 'Z') @ mathutils.Matrix.Rotation(math.radians(y), 4, 'Y') @ mathutils.Matrix.Rotation(math.radians(x), 4, 'X')
    for o in objs: o.matrix_basis = M @ o.matrix_basis
    return objs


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


def arch_top(x, w, h): return h - w / 2 + np.sqrt(np.clip((w / 2) ** 2 - x ** 2, 0, None))      # the height of a round-headed opening at x


def door(w, h, col, knob=1, d=.07, trim=None):
    """A round-headed plank door, its foot at z = 0, its face at y = 0, toward -y."""
    H = Heap(); r = np.random.default_rng(5); n = 4; pw = w / n
    for i in range(n):
        V, F = brick((pw * .985, d, 1.0), .022, 3, 12); x = V[:, 0] + (i - (n - 1) / 2) * pw; top = arch_top(np.clip(x, -w / 2 * .995, w / 2 * .995), w, h); u = V[:, 2] + .5; z = u * top; g = np.sin(V[:, 0] * 90 + 2 * np.sin(z * 5 + i)) * .025; H.add(np.column_stack([x, V[:, 1], z]), F, tone(col, r.uniform(-.05, .05) + g - .10 * (1 - u) ** 3), .4)
    out = [H.done('door'), ball((knob * w * .30, -d / 2 - .035, h * .46), .052, SUN, 'knob', 20, 1, .6)]
    for z in ((.24, .74) if trim else ()): V, F = brick((w * .62, .03, .055), .014, 3, 5); V = V + [-knob * w * .18, -d / 2 - .005, h * z]; out.append(mesh('hinge', V, F, trim, .6))
    return out


def surround(w, h, t=.17, d=.16, n=7, jamb=3, col=STONE, seed=2, y=0.0):
    """Cut stones about a round-headed opening `w` x `h`: jambs and wedges, each its own tone."""
    r = np.random.default_rng(seed); H = Heap(); sp = h - w / 2; R = w / 2 + t / 2
    for sg in (-1, 1):
        for j in range(jamb): V, F = brick((t * (1.12 if (j + (sg > 0)) % 2 else .98), d, sp / jamb * .96), .035, 3, 3); H.add(V + [sg * R, y, sp * (j + .5) / jamb], F, tone(col, r.uniform(-.07, .06)), .35)
    for j in range(n):
        q = 1.10 if j == n // 2 else 1; V, F = brick((np.pi / n * .945 * R, d * q, t * q), .035, 3, 5); a = V[:, 0] / R + np.pi * ((j + .5) / n - .5); rr = R + V[:, 2] + (q - 1) * t * .5; H.add(np.column_stack([rr * np.sin(a), V[:, 1] + y, sp + rr * np.cos(a)]), F, tone(col, r.uniform(-.07, .06)), .35)
    return H.done('stones')


def ring(R, r, col, name='ring', gloss=.8, metal=0.0, nu=72, sq=1.0):
    """A hoop facing the viewer (in the x-z plane), its middle at 0."""
    a = np.linspace(0, 2 * np.pi, nu, endpoint=False); b = np.linspace(0, 2 * np.pi, 16, endpoint=False)[:, None]; q = R + r * np.cos(b); return mesh(name, np.stack([q * np.sin(a), np.broadcast_to(r * sq * np.sin(b), (16, nu)), q * np.cos(a)], -1).reshape(-1, 3), np.vstack([grid(nu, 16), np.stack([15 * nu + np.arange(nu), 15 * nu + (np.arange(nu) + 1) % nu, (np.arange(nu) + 1) % nu, np.arange(nu)], -1)]), col, gloss, metal=metal)


def glass(P, y=0.0):
    """A window's pane in the outline `P` (x, z): deep blue below, bright above, a slanting gleam."""
    P = np.asarray(P, float); c = P.mean(0); k = np.linspace(.02, 1, 16)[:, None, None]; Q = c + (P - c) * k; n = len(P); lo, hi = P[:, 1].min(), P[:, 1].max(); u = (Q[..., 1] - lo) / (hi - lo); d = (Q[..., 0] - c[0]) - (Q[..., 1] - c[1]) * .7; w = hi - lo; gleam = ((np.abs(d + w * .10) < w * .07) | (np.abs(d - w * .10) < w * .028)) * .30
    return mesh('pane', np.column_stack([Q[..., 0].ravel(), np.full(Q[..., 0].size, y), Q[..., 1].ravel()]), grid(n, 16), ladder(mix('#3C86D8', '#8ED8FF', u).reshape(-1, 3), .60 + gleam.ravel()), .3)


def round_window(R, frame='#FFC93C', fat=.055):
    a = np.linspace(0, 2 * np.pi, 48, endpoint=False); out = [glass(np.stack([R * np.sin(a), R * np.cos(a)], -1), -.01), ring(R, fat, frame, sq=1.1)]
    for q in (0, 90): V, F = brick((R * 2, .05, fat * .72), .018, 3, 5); out.append(mesh('bar', turn(V, y=q) + [0, -.03, 0], F, frame, .6))
    return out


def arch_window(w, h, frame='#FFC93C', fat=.05, sill=None):
    x = np.linspace(-w / 2, w / 2, 21); P = np.vstack([[(-w / 2, 0), (w / 2, 0)], np.column_stack([x[::-1], arch_top(x[::-1], w, h)])[1:-1]]); P = np.vstack([[(-w / 2, 0), (w / 2, 0), (w / 2, h - w / 2)], np.column_stack([x[::-1], arch_top(x[::-1], w, h)])[1:-1], [(-w / 2, h - w / 2)]]); Q = soft(P, 0, .03); out = [glass(Q, -.01)]
    loop = np.vstack([Q, Q[:1], Q[1:2]]); V, F = tube(np.column_stack([loop[:, 0], np.zeros(len(loop)), loop[:, 1]]), fat, 12); out.append(mesh('frame', V, F, frame, .7))
    for c, sz in (((0, -.03, h / 2), (fat * 1.3, .05, h)), ((0, -.03, h * .48), (w, .05, fat * 1.3))): V, F = brick(sz, .018, 3, 5); out.append(mesh('bar', V + c, F, frame, .6))
    if sill: V, F = brick((w + .24, .18, .09), .035, 4, 5); out.append(mesh('sill', V + [0, -.07, -.06], F, sill, .4))
    return out


def pot(c, R=.17, h=.26, col='#E9834A', bloomc=PINK, seed=1, leaf=.15):
    """A clay pot with a round of leaves and three flowers, its foot at `c`."""
    x, y, z = c; o = lathe([(.001, 0), (R * .66, 0), (R * .74, .02), (R * .92, h * .66), (R * .95, h * .72), (R * 1.14, h * .74), (R * 1.18, h * .86), (R * 1.14, h), (R * .98, h), (R * .9, h * .88), (.001, h * .86)], col, 'pot', 48, .4); o.location = c; b = foliage([(x, y, z + h + R * .55, R * 1.15, R * 1.0, R * .95)], leaf, 30, seed); r = np.random.default_rng(seed)
    return [o] + b + flowers([(x - R * .62, y - R * .85, z + h + R * .62, R * .56, bloomc), (x + R * .58, y - R * .95, z + h + R * .45, R * .50, bloomc), (x + R * .05, y - R * .72, z + h + R * 1.25, R * .54, bloomc)], seed)


class Roof:
    """A tiled saddle roof, its ridge along y: `a0`..`a1` the slope's steepness (degrees) at the ridge and at the eaves, `L` its length down the slope,
    `D` its depth, `top` the ridge's height. `sag` lifts its ends, so the ridge swings."""
    def __init__(s, top, L, D, a0=50, a1=36, sag=.10):
        s.L, s.D, s.top, s.sag = L, D, top, sag; s.q = np.linspace(-.3, L * 1.2, 80); a = np.radians(a0 + (a1 - a0) * np.clip(s.q / L, 0, 1.2)); dq = s.q[1] - s.q[0]; s.x = np.concatenate([[0], np.cumsum(np.cos(a[:-1]) * dq)]); s.z = -np.concatenate([[0], np.cumsum(np.sin(a[:-1]) * dq)]); i = np.interp(0, s.q, np.arange(80)); s.x -= np.interp(i, np.arange(80), s.x); s.z -= np.interp(i, np.arange(80), s.z); s.a = a
    def at(s, y, q, n, side):
        """A point `q` down the slope, `n` off it, at depth `y`."""
        a = np.interp(q, s.q, s.a); return np.stack([side * (np.interp(q, s.q, s.x) + n * np.sin(a)), y, s.top + np.interp(q, s.q, s.z) + n * np.cos(a) + s.sag * (2 * y / s.D) ** 2], -1)
    def under(s, x): return s.top + np.interp(np.abs(x), s.x, s.z)
    def build(s, col, rows=5, cols=6, t=.085, seed=1, ridge=None, board=WOOD, sides=(1, -1), round_=.34):
        r = np.random.default_rng(seed); H = Heap(); B = Heap(); pl = s.L / (rows - .25); pw = s.D / cols
        for sd in sides:
            V, F = brick((s.D * .985, s.L, .09), .03, 3, 10); B.add(s.at(V[:, 0], V[:, 1] + s.L / 2, V[:, 2] - .05, sd), F if sd > 0 else F[:, ::-1], tone(col, -.22), .1)
            for i in range(rows):
                odd = i % 2; xs = (np.arange(cols + odd) + .5 - odd * .5) * pw - s.D / 2; q0 = (i + .5) * pl * .985
                for x0 in xs:
                    wd = pw * (1.0 if abs(x0) < s.D / 2 - .01 else .5) * .985; xc = x0 if wd > pw * .6 else x0 - np.sign(x0) * pw * .25; V, F = brick((wd, pl * 1.34, t), .034, 3, 6); u = V[:, 0] / (wd / 2); v = V[:, 1] / (pl * .67); half = wd < pw * .6; uu = (u * .5 + .5 * np.sign(-x0)) if half else u
                    down = V[:, 1] - round_ * pl * .62 * np.abs(uu) ** 2.4 * np.clip((v + .3) / 1.3, 0, 1); n = V[:, 2] + .035 * (1 - uu ** 2) + .052 * (v + 1) + .012; jit = r.uniform(-.012, .012); c = tone(col, r.uniform(-.075, .075) + .05 * v - .10 * np.clip(-v - .1, 0, 1)); H.add(s.at(V[:, 0] + xc, down + q0 + jit * 2, n, sd), F if sd > 0 else F[:, ::-1], c, .07 + .40 * np.clip((v - .62) / .2, 0, 1))
            # the boards under the gable's edges
            for e in (-1, 1): V, F = brick((.09, s.L * 1.0, .17), .035, 3, 12); B.add(s.at(V[:, 0] + e * (s.D / 2 - .02), V[:, 1] + s.L / 2 - .01, V[:, 2] - .10, sd), F if sd > 0 else F[:, ::-1], tone(board, .05 * np.sin(V[:, 1] * 18 + 2 * np.sin(V[:, 1] * 5)) * .7), .35)
        n = cols + 1; w = (s.D + .06) / n
        for i in range(n):
            y0 = (i + .5) * w - (s.D + .06) / 2; V, F = brick((w * .97, .34, .13), .05, 4, 6); q = V[:, 1]; b = np.array([q * .86, V[:, 0] + y0, -np.abs(q) * 1.05 * np.clip(np.abs(q) / .1, 0, 1) + V[:, 2]]); z = s.top + .13 + s.sag * (2 * b[1] / s.D) ** 2 + b[2] * 1.0 + .02 * np.cos(V[:, 0] / w * np.pi); H.add(np.column_stack([b[0], b[1], z]), F, tone(ridge or col, r.uniform(-.05, .07) + .06), .09)
        return [H.done('tiles'), B.done('boards')]


def chimney(c, w=.36, h=.8, col=STONE, seed=3, pot_col='#E9834A', layers=4):
    """A stack of cut stones with a cap and a clay pot."""
    r = np.random.default_rng(seed); H = Heap(); lh = h / layers
    for j in range(layers):
        k = r.uniform(.36, .64)
        for u0, u1 in ((0, k), (k, 1)):
            for v0, v1 in ((0, .5), (.5, 1)):
                kk = (u0, u1, v0, v1) if j % 2 else (v0, v1, u0, u1); V, F = brick(((kk[1] - kk[0]) * w * .97, (kk[3] - kk[2]) * w * .97, lh * .96), .03, 3, 3); H.add(V + [(kk[0] + kk[1] - 1) * w / 2, (kk[2] + kk[3] - 1) * w / 2, (j + .5) * lh], F, tone(col, r.uniform(-.10, .05)), .3)
    V, F = brick((w * 1.34, w * 1.34, .12), .045, 4, 5); H.add(V + [0, 0, h + .05], F, tone(col, .04), .35); o = H.done('stack'); p = lathe([(.10, 0), (.125, .02), (.11, .08), (.10, .15), (.135, .17), (.135, .22), (.10, .225), (.085, .17), (.001, .12)], [pot_col] * 7 + ['#7A3A22', '#5A2A1C'], 'pot', 40, .3); p.location = (0, 0, h + .10); return place([o, p], c)


def wall_stones(spots, col='#EBD3B8', seed=4, face='front', y=0.0):
    """Stones showing through the plaster: (along the wall, z, w, h) on the front (at depth `y`) or a side wall (at x = `y`)."""
    r = np.random.default_rng(seed); H = Heap()
    for u, z, w, h in spots:
        V, F = brick((w, .09, h), .042, 4, 3); V = V * (1 + .05 * np.sin(V[:, 2:3] * 20 + u * 7)); c = tone(col, r.uniform(-.08, .05)); V = V + [u, 0, z]; H.add(V + [0, y, 0] if face == 'front' else np.column_stack([-V[:, 1] * np.sign(y) * -1 + y, V[:, 0], V[:, 2]]), F, c, .25)
    return H.done('wallstones')


def plaster(lo=0.0, col='#FFF0DA'):
    """The colour of a cream wall: warm at its foot, a cloud of tones over it."""
    def f(V): return tone(col, .035 * np.sin(V[:, 0] * 3.1 + V[:, 1] * 2 + 1) * np.sin(V[:, 2] * 4.2 + V[:, 0]) - .16 * np.exp(-np.clip(V[:, 2] - lo, 0, 9) / .16) - .01)
    return f


# ---------------------------------------------------------------- the things
def landing(kind):
    drum(1.2, 0, -.40, '#F4DFCB', seed=4 if kind == 'a' else 9)
    cushion(1.91 if kind == 'a' else 2.02, 1.86, -.27, .40, seed=5 if kind == 'a' else 8, bare=lambda x, y: np.hypot(x, y) < 1.12)
    tuft([(1.12 * math.sin(a) * 1.05, -1.12 * math.cos(a) * 1.05, -.27) for a in (-2.6, -2.2, -1.9, 1.95, 2.3, 2.7, .55, -.5, .15, -.9, .95)], .20, 5, 5)
    if kind == 'a':
        rosettes([(-1.58, -.34, -.16, 1.2), (-1.36, -.82, -.24, .9), (1.56, -.34, -.16, 1.2), (1.32, -.86, -.24, .9), (-1.66, .32, -.12, 1), (1.66, .32, -.12, 1)], 4)
        flowers([(-1.56, -.42, .10, .22, WHITE), (-1.36, -.90, -.03, .17, WHITE), (-1.76, -.02, -.02, .14, PINK), (1.54, -.42, .12, .23, PINK, '#FFD84A'), (1.32, -.94, -.04, .165, PINK, '#FFD84A'), (1.78, -.10, -.02, .14, WHITE), (.35, -1.62, -.19, .10, WHITE), (-.55, -1.60, -.19, .085, PINK)])
    else:
        pebble((-1.50, .34, -.06), (.36, .30, .30), seed=3, moss=True); pebble((-1.80, .04, -.18), (.17, .16, .14), seed=5)
        rosettes([(-1.56, -.44, -.18, 1.1), (-1.26, -.92, -.24, .85), (1.56, -.34, -.16, 1.2), (1.30, -.86, -.24, .85), (1.66, .32, -.12, 1)], 6)
        flowers([(-1.58, -.56, .03, .21, '#FFD630', '#FF9A2B'), (-1.26, -.98, -.06, .16, '#FFD630', '#FF9A2B'), (1.54, -.42, .12, .24, WHITE), (1.28, -.94, -.05, .16, WHITE), (1.78, -.08, -.02, .14, '#FFD630', '#FF9A2B'), (-.40, -1.62, -.19, .095, WHITE), (.55, -1.58, -.19, .10, '#FFD630', '#FF9A2B')], 3)


def gable(roof, w, d, r=.09, col='#FFF0DA'):
    """The house's walls: a front `w` wide with the gable under `roof`, `d` deep."""
    x = np.linspace(-w / 2, w / 2, 41); P = soft(np.vstack([[(-w / 2, 0), (w / 2, 0)], np.column_stack([x[::-1], roof.under(x[::-1]) - .09])]), 2, .07); return slab(P, d, r, plaster(0, col), 'walls', .15)


def inside(z, x0, x1, y0, y1):
    """Whether a ground point is in the rectangle of a house turned by `z` degrees: for a cushion's `bare`."""
    c, q = math.cos(math.radians(z)), math.sin(math.radians(z)); return lambda x, y: (x * c + y * q > x0) & (x * c + y * q < x1) & (y * c - x * q > y0) & (y * c - x * q < y1)


def wreath(R, seed=6):
    """An Easter wreath facing the viewer: leaves round a ring with small flowers, its middle at 0."""
    r = np.random.default_rng(seed); n = 26; a = np.arange(n) * 2 * np.pi / n; H = Heap(); P = np.stack([R * np.sin(a), np.full(n, -.03), R * np.cos(a)], -1); D = np.stack([np.cos(a) + np.sin(a) * r.uniform(-.7, .9, n), np.full(n, -.35), -np.sin(a) + np.cos(a) * r.uniform(-.7, .9, n)], -1); leaves(P, D, np.tile([0, -1, .3], (n, 1)), R * .75, R * .26, pick(r, GREENS, n), lt=r.uniform(-.08, .08, n), heap=H); out = [H.done('wreath')]
    for i, c in enumerate((WHITE, SUN, PINK, WHITE, SUN, PINK)): t = i * math.pi / 3 + .3; out += bloom((R * math.sin(t), -.075, R * math.cos(t)), R * .36, c, '#FF9A2B' if c == SUN else '#FFC02E', face=(0, -1, .25), gloss=.1)
    return out


def cottage_pink():
    w, d, tz = 1.62, 1.62, -27; R = Roof(2.32, 1.62, 2.02, 52, 36); f = -d / 2; g = [gable(R, w, d)] + R.build(PINK, 5, 5, seed=2, board='#FFE3C2')
    g += place(door(.56, .92, SKY), (-.02, f - .03, .06)); g.append(surround(.60, .97, .16, .16, y=f - .03)); V, F = brick((.92, .34, .13), .045, 4, 6); g.append(mesh('step', V + [0, f - .20, .06], F, tone(STONE, .02), .12)); g += place(wreath(.13), (-.02, f - .09, .66))
    g += place(round_window(.20), (0, f - .02, 1.52)); g += place(arch_window(.40, .52, sill='#FFE3C2'), (w / 2 + .02, -.02, .56), z=90)
    g.append(wall_stones([(-.66, .16, .26, .17), (-.70, .37, .18, .16), (.66, .15, .26, .16), (.70, .35, .18, .17), (-.55, 1.22, .24, .13), (.60, 1.06, .20, .14)], y=f)); g.append(wall_stones([(-.62, .15, .28, .17), (-.70, .35, .18, .15), (.55, .16, .30, .17), (.62, .98, .24, .14)], face='side', y=w / 2)); g += chimney((.50, .36, 1.55), .36, .86); g += bloom((0, -1.05, 2.40), .13, SUN, '#FF9A2B', face=(-.2, -1, .3), gloss=.2)
    place(g, (.06, .10, 0), z=tz); cushion(1.93, 1.42, .02, .34, seed=3, bare=inside(tz, -.62, .82, -1.34, .8))
    foliage([(-1.28, -.30, .24, .36, .30, .34), (-1.02, .02, .42, .34, .30, .40), (-1.52, .10, .20, .26, .26, .28)], .25, 24, 7)
    flowers([(-1.36, -.62, .34, .13, PINK), (-1.08, -.42, .60, .115, PINK), (-1.60, -.20, .30, .10, PINK), (-1.10, -.68, .12, .10, WHITE)], 4)
    pot((1.18, -.60, .0), .21, .30, seed=2); foliage([(1.62, -.12, .16, .24, .22, .24)], .22, 26, 9)
    for i, (x, y, q) in enumerate(((-.62, -1.10, .24), (-.98, -1.28, .15))): pebble((x, y, .02), (q, q * .8, .07), '#EBD3BC', i + 3)
    rosettes([(.72, -1.10, .0, .8), (-1.62, -.62, .0, .7), (1.70, -.60, .0, .75)], 5); flowers([(.74, -1.18, .16, .15, '#FFD630', '#FF9A2B'), (-1.66, -.70, .13, .12, WHITE), (1.72, -.68, .14, .13, WHITE), (.20, -1.32, .05, .085, WHITE)], 6)


def beams(rows, col=WOOD, y=0.0, t=.10):
    """A timber frame on a front wall: beams from (x, z) to (x, z), their faces grained."""
    H = Heap()
    for x0, z0, x1, z1 in rows: L = math.hypot(x1 - x0, z1 - z0); V, F = brick((L, .10, t), .028, 3, 9); c = tone(col, .045 * np.sin(V[:, 2] * 90 + 2 * np.sin(V[:, 0] * 6 + x0 * 5))); V = turn(V, y=-math.degrees(math.atan2(z1 - z0, x1 - x0))); H.add(V + [(x0 + x1) / 2, y, (z0 + z1) / 2], F, c, .2)
    return H.done('beams')


def cottage_blue():
    w, d, tz = 1.50, 1.56, 27; R = Roof(2.62, 1.98, 1.98, 62, 30, sag=.13); f = -d / 2; g = [gable(R, w, d, col='#FFEBC4')] + R.build(SKY, 6, 5, seed=5, board=OAK, round_=.52)
    g.append(beams([(-.80, 1.20, .80, 1.20), (-.52, 1.24, -.30, 1.72), (.52, 1.24, .30, 1.72)], y=f, t=.11)); g += place(door(.54, .88, ORANGE, -1), (.08, f - .03, .06)); g.append(surround(.58, .93, .16, .16, seed=7, y=f - .03)); place([g[-1]], (.08, 0, 0)); V, F = brick((.90, .34, .13), .045, 4, 6); g.append(mesh('step', V + [.08, f - .20, .06], F, tone(STONE, .02), .12))
    g += place(round_window(.19, '#FFF3E2'), (0, f - .03, 1.56)); g += place(arch_window(.40, .54, '#FFF3E2', sill=OAK), (-w / 2 - .02, -.04, .58), z=-90)
    g.append(wall_stones([(-.60, .16, .26, .17), (-.64, .37, .16, .15), (.62, .15, .22, .16), (-.52, .92, .22, .13), (.60, .86, .20, .14)], y=f)); g.append(wall_stones([(-.58, .15, .28, .17), (.55, .16, .30, .17), (.60, .36, .20, .15), (.58, .96, .22, .14)], face='side', y=-w / 2)); g += chimney((-.46, .34, 1.70), .36, .86, seed=8, pot_col='#F2B53A'); g += bloom((0, -1.03, 2.74), .13, PINK, face=(.2, -1, .3), gloss=.2)
    place(g, (-.06, .10, 0), z=tz); cushion(1.93, 1.42, .02, .34, seed=13, bare=inside(tz, -.72, .66, -1.34, .8))
    foliage([(1.22, -.26, .26, .36, .30, .36), (1.02, .06, .46, .32, .30, .38), (1.52, .10, .20, .26, .26, .26)], .25, 24, 12)
    flowers([(1.32, -.60, .38, .13, WHITE), (1.04, -.38, .66, .115, WHITE), (1.60, -.22, .28, .10, WHITE), (1.02, -.64, .14, .10, LILAC)], 14)
    pot((-1.12, -.66, .0), .20, .28, '#F2B53A', LILAC, 5); pot((-1.52, -.36, .0), .15, .22, '#E9834A', SUN, 8, .13)
    for i, (x, y, q) in enumerate(((.62, -1.08, .24), (.98, -1.26, .15))): pebble((x, y, .02), (q, q * .8, .07), '#EBD3BC', i + 7)
    rosettes([(-.62, -1.12, .0, .8), (1.68, -.60, .0, .7), (-1.74, -.62, .0, .6)], 8); flowers([(-.64, -1.20, .16, .15, PINK), (1.70, -.68, .13, .13, PINK), (-1.76, -.70, .10, .10, WHITE), (-.12, -1.32, .05, .085, WHITE)], 9)


def turned(profile, col, name='turned', nu=140, fine=8, gloss=.15):
    """A lathe whose `col` may be a function of its points (n x 3)."""
    P = np.asarray(profile, float); q = np.linspace(0, len(P) - 1, (len(P) - 1) * fine + 1); R, Z = np.maximum(_sp(P[:, 0], q), 0), _sp(P[:, 1], q); a = np.linspace(0, 2 * np.pi, nu, endpoint=False); V = np.stack([R[:, None] * np.sin(a), -R[:, None] * np.cos(a), np.broadcast_to(Z[:, None], (len(q), nu))], -1).reshape(-1, 3); return mesh(name, V, grid(nu, len(q)), col(V) if callable(col) else col, gloss)


def wrap(objs, R, at=0.0):
    """Bends flat front parts (y = 0 the wall, -y out of it) round a tower whose radius at height z is `R(z)`, about `at` degrees from its front."""
    objs = [objs] if hasattr(objs, 'data') else objs
    for o in objs:
        me = o.data; v = np.empty(len(me.vertices) * 3, np.float32); me.vertices.foreach_get('co', v); m = np.array(o.matrix_basis); v = v.reshape(-1, 3) @ m[:3, :3].T + m[:3, 3]; r0 = R(v[:, 2]); a = v[:, 0] / np.maximum(r0.mean(), .1) + math.radians(at); q = r0 - v[:, 1]; me.vertices.foreach_set('co', np.column_stack([q * np.sin(a), -q * np.cos(a), v[:, 2]]).astype(np.float32).ravel()); me.update()
        import mathutils
        o.matrix_basis = mathutils.Matrix.Identity(4)
    return objs


def round_tiles(profile, col, rows=5, n0=14, t=.08, seed=1, round_=.4, gl=.40):
    """Tiles in rings down a round roof; `profile` (r, z) from its top to its eaves."""
    r = np.random.default_rng(seed); P = np.asarray(profile, float); q = np.linspace(0, len(P) - 1, 120); X, Z = _sp(P[:, 0], q), _sp(P[:, 1], q); s = np.concatenate([[0], np.cumsum(np.hypot(np.diff(X), np.diff(Z)))]); L = s[-1]; tx, tz = np.gradient(X, s), np.gradient(Z, s); pl = L / (rows - .1); H = Heap()
    turned(np.column_stack([X[::-6], Z[::-6]]) - [.03, .03], tone(col, -.2), 'underroof', 90, 4, .05)
    for i in range(rows):
        c = (i + .5) * pl; rr = np.interp(min(c + pl * .5, L), s, X); n = max(5, int(round(n0 * (rr / X.max()) ** .75)))
        for j in range(n):
            w = 2 * np.pi / n; V, F = brick((w * .985, pl * 1.32, t), .03, 3, 7); u, v = V[:, 0] / (w / 2), V[:, 1] / (pl * .66); d = c + V[:, 1] - round_ * pl * .6 * np.abs(u) ** 2.4 * np.clip((v + .3) / 1.3, 0, 1); d = np.clip(d, 0.0, None); a = (j + .5 * (i % 2)) * w + V[:, 0] + .2; m = V[:, 2] + .03 * (1 - u ** 2) + .045 * (v + 1); x = np.interp(d, s, X) + np.maximum(d - L, 0) * tx[-1]; z = np.interp(d, s, Z) + np.maximum(d - L, 0) * tz[-1]; nx, nz = -np.interp(d, s, tz), np.interp(d, s, tx); rad = np.maximum(x + m * nx, .01); H.add(np.column_stack([rad * np.sin(a), -rad * np.cos(a), z + m * nz]), F, tone(col, r.uniform(-.07, .07) + .05 * v - .10 * np.clip(-v - .1, 0, 1)), .07 + gl * np.clip((v - .62) / .2, 0, 1))
    return H.done('roundtiles')


# the mill: its body and, apart, its sails; HUB is the middle they turn about, in the mill's own units
HUB = (0.0, -1.02, 2.62)
def mill_body():
    prof = [(.001, -.05), (.98, -.05), (1.0, .02), (.95, .3), (.86, .8), (.78, 1.3), (.72, 1.8), (.70, 2.12), (.001, 2.14)]; P = np.array(prof[2:8]); R = lambda z: np.interp(z, P[:, 1], P[:, 0])
    turned(prof, plaster(), 'tower', 160)
    H = Heap(); r = np.random.default_rng(6)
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
    cushion(1.80, 1.36, .02, .34, seed=21, bare=lambda x, y: (np.hypot(x, y) < .93) | ((np.abs(x) < .42) & (y < 0) & (y > -1.26)))
    foliage([(-1.18, -.16, .26, .34, .30, .34), (-1.44, .04, .18, .24, .24, .26)], .24, 26, 17); foliage([(1.20, -.10, .30, .36, .30, .38), (1.46, -.02, .18, .22, .24, .26)], .24, 26, 18)
    flowers([(-1.24, -.48, .36, .13, PINK), (-1.46, -.26, .24, .11, PINK), (1.18, -.44, .42, .13, SUN, '#FF9A2B'), (1.46, -.30, .24, .11, SUN, '#FF9A2B')], 5); rosettes([(-.86, -1.00, .0, .8), (.92, -.98, .0, .8)], 8); flowers([(-.88, -1.08, .16, .15, WHITE), (.94, -1.06, .16, .15, PINK), (-.66, -1.22, .05, .08, SUN), (.58, -1.24, .05, .08, WHITE)], 7); pebble((1.30, -.78, .05), (.17, .13, .12), '#D9CBD0', 4)


def mill_sails(R=2.0):
    g = []; H = Heap(); C = Heap(); r = np.random.default_rng(2); rows = [.50, .86, 1.22, 1.58, R - .05]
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


def garland(P, out, n, r0=.13, leaf=.24, seed=1, cols=GREENS, front=.5, lean=.0):
    """Leaves along the path `P` (m x 3), growing off it to `out` (m x 3) and to the viewer; `r0` how thick it is."""
    r = np.random.default_rng(seed); P, out = np.asarray(P, float), np.asarray(out, float); T = np.gradient(P, axis=0); T /= np.linalg.norm(T, axis=1, keepdims=True); u = np.sort(r.random(n)) * (len(P) - 1); L = lambda A: np.stack([np.interp(u, np.arange(len(P)), A[:, i]) for i in range(3)], -1); p, o, t = L(P), L(out), L(T); w = r.uniform(-.45, 1, n); f = r.uniform(.1, 1, n); fr = np.array([0, -1., .15])
    B = p + o * (w * r0)[:, None] + fr * (.03 + f * r0 * .9)[:, None]; D = o * (w * 1.0 + lean)[:, None] + t * r.normal(0, .75, n)[:, None] + fr * (front * (1 - np.abs(w)) + .15)[:, None] + np.array([0, 0, -.18]); N = fr * .9 + o * (w * .4)[:, None] + np.array([0, 0, .55]); S = leaf * r.uniform(.75, 1.2, n); H = Heap(); leaves(B, D, N, S, S * .36, pick(r, cols, n), lt=-.09 + .10 * f + r.uniform(-.06, .07, n), heap=H); return H.done('garland')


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
        x = sg * (W_ / 2 + t / 2); tuft([(x - .22, -.36, 0), (x + .02, -.40, 0), (x + .25, -.34, 0), (x + sg * .32, -.1, 0)], .24, 5 + sg, 6); rosettes([(x + sg * .26, -.42, .0, .8), (x - sg * .12, -.44, 0, .7)], 5 + sg, .30); flowers([(x + sg * .26, -.58, .13, .13, '#FFD630', '#FF9A2B'), (x - sg * .14, -.52, .10, .11, WHITE)], 8 + sg)


def egg_small(c, h, col, dots=None, tilt=(0, 0, 0), seed=1):
    """A small plain egg `h` high with a few raised dots."""
    def w(D): return 1 - .10 * D[:, 2]
    o = [ball((0, 0, 0), (h * .385, h * .385, h * .5), col, 'egg', 36, .8, warp=w)]
    if dots:
        r = np.random.default_rng(seed)
        for th, v in ((-.62, .12), (.02, .22), (.68, .10), (-.32, -.24), (.36, -.28), (-1.05, -.22), (1.05, -.22), (-.36, .56), (.40, .54), (0, -.66), (-1.3, .3), (1.3, .32), (.02, .90), (-.7, -.62), (.7, -.62)): D = np.array([math.cos(v) * math.sin(th), -math.cos(v) * math.cos(th), math.sin(v)]); p = D * [h * .385, h * .385, h * .5] * (1 - .10 * D[2]) * .965; o.append(ball(p, h * .070, dots, 'dot', 14, .3))
    return place(o, c, *[tilt[2], tilt[0], tilt[1]])


def straw(c, rx, ry, n=90, h=.10, seed=3, r_=.018):
    """A heap of straw, an oval ring of bent stems round `c`."""
    r = np.random.default_rng(seed); H = Heap(); cs = ['#F5C85A', '#E9AE3E', '#FFDE86', '#D9942E', '#F0BC4C']
    for i in range(n): a = r.uniform(0, 6.28); L = r.uniform(.5, 1.0); t = np.linspace(-.5, .5, 7) * L; q = r.uniform(.80, 1.08); V, F = tube(np.column_stack([rx * q * np.sin(a + t * 1.3), -ry * q * np.cos(a + t * 1.3), r.uniform(0, h) + r.normal(0, .05) * t / L + .02 * np.cos(t * 3)]), r_ * r.uniform(.8, 1.2), 6, caps=False); H.add(V + c, F[0], tone(cs[r.integers(5)], r.uniform(-.12, .10)), .1)
    return [ball(np.asarray(c, float) - [0, 0, .02], (rx * .95, ry * .95, h * .7), '#C98A2B', 'bed', 24, .0), H.done('straw')]


def hen_house():
    w, d, z0, h, tz = 1.12, 1.06, .46, .70, -14; g = []; f = -d / 2; roof = Roof(z0 + h + .52, 1.06, 1.42, 46, 34, sag=.07); x = np.linspace(-w / 2, w / 2, 41); r = np.random.default_rng(4)
    g.append(slab(soft(np.vstack([[(-w / 2, z0), (w / 2, z0)], np.column_stack([x[::-1], np.minimum(roof.under(x[::-1]) - .05, roof.top - .2)])]), 3, .06), d * .94, .05, '#C98A45', 'core', .05)); H = Heap()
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
    A, B = np.array([0, f - .06, z0 + .06]), np.array([0, f - .98, .03]); L = np.linalg.norm(B - A); ang = math.degrees(math.atan2(A[2] - B[2], A[1] - B[1])); H = Heap(); V, F = brick((.40, L, .07), .025, 3, 10); H.add(V, F, tone(OAK, .05 * np.sin(V[:, 0] * 60 + 2 * np.sin(V[:, 1] * 5))), .12)
    for i in range(5): V, F = brick((.42, .065, .06), .022, 3, 5); H.add(V + [0, (i - 2) * L * .19, .055], F, tone(WOOD, .02), .15)
    g += place(H.done('ramp'), (A + B) / 2, x=ang)
    # the nest box at its side, open to us
    bx, by, bw, bd, bh = w / 2 + .43, -.26, .80, .76, .62; H = Heap(); P = lambda c, sz, t=0.0: (lambda VF: H.add(VF[0] + c, VF[1], tone('#FFD27A', t + .035 * np.sin(VF[0][:, 2] * 70 + 2 * np.sin(VF[0][:, 0] * 6))), .12))(brick(sz, .03, 3, 7))
    P((bx, by, z0), (bw + .06, bd + .06, .09), -.12); P((bx, by + bd / 2 - .03, z0 + bh * .6), (bw, .06, bh * 1.2), -.05); P((bx + bw / 2 - .03, by, z0 + bh * .5), (.07, bd, bh)); P((bx, by - bd / 2 + .02, z0 + .11), (bw + .04, .07, .17), .03)
    for sy in (-1, 1): V, F = brick((.12, .12, z0), .035, 3, 5); H.add(V + [bx + bw / 2 - .08, by + sy * (bd / 2 - .07), z0 / 2], F, tone(WOOD, -.03), .1)
    g.append(H.done('nestbox')); g += straw((bx, by - .16, z0 + .19), .32, .26, 90, .09, 5); g += egg_small((bx - .17, by - .20, z0 + .35), .36, '#FF8FBE', WHITE, (0, -10, 0)); g += egg_small((bx + .16, by - .22, z0 + .35), .36, '#55B8FF', '#FFE27A', (0, 12, 0)); g += egg_small((bx, by - .02, z0 + .43), .37, '#FFDC55', WHITE)
    lid = Heap(); rr = np.random.default_rng(9)
    for i in range(3):
        for j in range(3): V, F = brick((.285, .36, .07), .03, 3, 6); u, v = V[:, 0] / .1425, V[:, 1] / .18; q = V[:, 1] - .07 * np.abs(u) ** 2.4 * np.clip((v + .3) / 1.3, 0, 1) + (i - 1) * .27; n = V[:, 2] + .03 * (1 - u ** 2) + .045 * (v + 1); lid.add(np.column_stack([q, V[:, 0] + (j - 1) * .29, n])[:, [0, 1, 2]], F[:, ::-1], tone(LILAC, rr.uniform(-.07, .07) + .05 * v), .07 + .4 * np.clip((v - .62) / .2, 0, 1))
    V, F = brick((.86, .86, .06), .025, 3, 6); lid.add(V + [0, 0, -.03], F, tone('#FFE9CC', .0), .1); g += place(lid.done('lid'), (bx + .04, by + .12, z0 + bh + .13), x=-7, y=13)
    place(g, (-.30, .20, .0), z=tz); cushion(1.24, .92, .02, .24, seed=44, blade=.9, lobes=9, at=(.03, -.02), bare=inside(tz, -.52, -.08, -1.35, -.4))
    tuft([(-1.02, -.20, 0), (-.76, -.42, 0), (-.36, -.52, 0), (.26, -.52, 0), (.62, -.46, 0), (1.02, -.34, 0), (.98, .2, 0), (-1.0, .3, 0)], .24, 4, 6); rosettes([(-.98, -.46, 0, .85), (.50, -.62, 0, .8), (1.10, -.50, 0, .7)], 6, .30); flowers([(-.98, -.54, .16, .14, PINK), (.50, -.70, .14, .13, WHITE), (1.12, -.58, .10, .11, '#FFD630', '#FF9A2B'), (-.66, -.66, .05, .08, WHITE)], 4)


def stage_():
    drum(2.75, 0, -.80, '#F6E2CE', ring=.86, blocks=22, seed=6, nu=900, top_joints=8, bevel=.09)
    for i, (reach, wd) in enumerate(((3.16, 1.95), (3.60, 2.35), (4.04, 2.75))):
        H = Heap(); zt = -.20 * (i + 1); V, F = brick((wd, .95, .23), .06, 5, 26); u = V[:, 0] / (wd / 2); y = V[:, 1]; H.add(np.column_stack([V[:, 0], y - reach + .475 + .20 * u ** 2, V[:, 2] + zt - .115]), F, tone('#F8E6D2', .05 * (V[:, 2] > .04) - .09 * np.clip(-V[:, 2] / .06 + .6, 0, 1) - .20 * np.clip((y + .10) / .28, 0, 1) * (V[:, 2] > .05) + .015 * np.sin(V[:, 0] * 5 + 2 * np.sin(y * 5 + i))), .10)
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
    cushion(4.02, 3.15, -.74, .44, seed=31, at=(0, .10), bare=lambda x, y: (np.hypot(x, y) < 2.6) | ((np.abs(x) < 1.36) & (y < -2) & (y > -4.1)), lobes=24, blade=1.3, dens=130)
    foliage([(-2.30, -1.95, -.52, .36, .32, .30), (-2.72, -1.55, -.50, .34, .3, .32)], .27, 26, 40); foliage([(2.30, -1.95, -.52, .36, .32, .30), (2.72, -1.55, -.50, .34, .3, .32)], .27, 26, 41)
    rosettes([(sg * x, y, -.70, q) for sg in (-1, 1) for x, y, q in ((1.74, -2.66, 1.2), (3.50, -.85, 1.3), (3.62, .1, 1.2), (3.0, -1.5, 1.1))], 12); flowers([(sg * x, y, z, q, c) for sg in (-1, 1) for x, y, z, q, c in ((1.74, -2.80, -.42, .24, PINK), (2.08, -2.52, -.46, .17, WHITE), (2.36, -2.30, -.24, .17, WHITE), (2.76, -1.88, -.20, .16, SUN), (3.06, -1.66, -.44, .22, PINK), (3.56, -1.0, -.42, .21, WHITE), (3.70, -.05, -.42, .19, LILAC))], 15)


# ---------------------------------------------------------------- the table
SPAN = 3.6                                     # every scene is this wide before the camera, whatever its size on the map
def prop(build, px, size=1.0, marks=None, **more):
    """A row of the table for `build`, modelled at 1 = 100 px; `px` is about its larger side on the map,
    `size` enlarges the finished thing; `marks` are points of the model (its own units) whose places in the picture the shelf writes down."""
    k = SPAN / px * 100
    def small(b):
        def go():
            import bpy, mathutils
            b(); M = mathutils.Matrix.Scale(k, 4)
            for o in bpy.context.scene.objects:
                if o.type == 'MESH': o.matrix_basis = M @ o.matrix_basis
        return go
    parts = {n: small(b) for n, b in build.items()} if isinstance(build, dict) else None
    return dict(ppu=100 / k * size, **({'parts': parts} if parts else {'build': small(build)}), **({'marks': {n: tuple(q * k for q in m) for n, m in marks.items()}} if marks else {}), **more)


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
