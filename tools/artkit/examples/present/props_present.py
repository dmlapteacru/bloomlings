"""Worked example, a thing that opens: a Christmas present as a stop of a winter trail (a fresh agent's test of the skills, 2026-12-26; nothing of it is in the game).
What it shows, by its table PROPS at the end: `box` whole, open and its near wall through one camera; `lid` at its first and last pose in full size and `fly`, the 19 moments of
its tumble (`Throw`); `drift` and `heap`, the snow it stands in, behind and before it; a bow on top of a thing; patterns raised out of a wall's mesh (`Relief`); a glossy plate
piped with a closed line (`star_`); fir, berries, a snowy tree. `parts.png` beside this file has them all.

    TOY_THREADS=2 <blender python> tools/artkit/shelf.py tools/artkit/examples/present/props_present.py <props> box star --draft      # half a minute; final: box 2 min, fly 8 min

The box is turned by YAW, so that its wide wall looks to the light and a second one shows: straight on at 16 degrees from above it would be a flat rectangle. All of it stands on
z = 0 about the origin; the lid's pictures have the lid's middle there (`CAP` over the ground)."""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from garden import *

RED, LID, RIBBON, CREAM, ICE = '#FF4436', '#FF4E3E', '#FFC62E', '#FFF3DC', '#F6F9FF'
YAW, HX, HL, TALL, Z0, HIGH = -28.0, .80, .885, 1.10, .93, .36      # the turn; half widths of box and lid; the box's height; the lid's rim and height
CAP = Z0 + HIGH * .62                                            # what the lid turns about
MOMENTS = 19                                                     # ten are enough for an egg's cap; a flat thing changes its width by a fifth from one of ten to the next, and that is seen
FLY = Throw(up=(.52, .47, -.71), spin=-5, yaw=YAW, about=(0, 0, CAP))      # it comes to lie with its top down and away: we see it from below
BAND = .165


def square(a, h, p=6.0):
    """A plump square's outline: points (.., 2) at the angles `a`, and the way out of it there."""
    c, s = np.cos(a), np.sin(a); q = (np.abs(c) ** p + np.abs(s) ** p) ** (-1 / p); x, y = h * q * c, h * q * s; n = np.stack([np.sign(c) * np.abs(c * q) ** (p - 1), np.sign(s) * np.abs(s * q) ** (p - 1)], -1); return np.stack([x, y], -1), n / np.linalg.norm(n, axis=-1, keepdims=True)


def ease(k): k = np.clip(k, 0, 1); return k * k * (3 - 2 * k)
def rod2(x, y, ax, ay, bx, by, r):
    dx, dy = bx - ax, by - ay; t = np.clip(((x - ax) * dx + (y - ay) * dy) / (dx * dx + dy * dy), 0, 1); return np.hypot(x - ax - t * dx, y - ay - t * dy) - r


def flake(x, y, r):
    """The distance to a chunky snowflake of half width `r`: six arms, a pair of twigs on each."""
    a = np.abs((np.arctan2(x, y) + np.pi / 6) % (np.pi / 3) - np.pi / 6); q = np.hypot(x, y); px, py = q * np.sin(a), q * np.cos(a)
    return np.minimum(rod2(px, py, 0, 0, 0, r * .87, r * .13), rod2(px, py, 0, r * .46, r * .27, r * .72, r * .105))


class Relief:
    """A surface with raised patterns: heights and colours laid by distance."""
    def __init__(self, shape, col): self.H = np.zeros(shape); self.C = np.broadcast_to(rgb(col), shape + (3,)).copy(); self.M = np.zeros(shape)

    def lay(self, d, col, high, roll, base=0.0, metal=0.0, aa=.009):
        k = np.clip(-d / roll, 0, 1); up = np.where(d < 0, base + high * np.sqrt(1 - (1 - k) ** 2), 0); self.H = np.maximum(self.H, up); m = np.clip(.5 - (d + .003) / aa, 0, 1); self.C = self.C * (1 - m[..., None]) + rgb(col) * m[..., None]; self.M = self.M * (1 - m) + metal * m

    def band(self, u):
        """The ribbon along u = 0: a soft band with a piped line at each side."""
        self.lay(np.abs(u) - BAND, RIBBON, .040, .035, metal=.12); self.lay(np.abs(np.abs(u) - BAND * .74) - .017, '#FFE58A', .016, .016, .040, .12)


def skinned(name, P, R, flip=False, gloss=.8, keep=None, wrap=True):
    """The mesh of a lattice of points `P` (rows, columns, 3) raised by the relief `R` along its own normals."""
    da = (np.roll(P, -1, 1) - np.roll(P, 1, 1)) if wrap else np.gradient(P, axis=1); N = np.cross(da, np.gradient(P, axis=0)); L = np.linalg.norm(N, axis=-1, keepdims=True); N = np.where(L > 1e-9, (-1 if flip else 1) * N / np.maximum(L, 1e-9), [0, 0, 1.]); V = P + N * R.H[..., None]; nv, nu = P.shape[:2]; F = grid(nu, nv)
    if keep is not None: F = F[keep[F[:, 0] % nu] & keep[F[:, 1] % nu]]
    return mesh(name, V.reshape(-1, 3), F[:, ::-1] if flip else F, R.C.reshape(-1, 3), gloss, metal=R.M.ravel()), V


def lining(z, lo, hi): k = np.clip((z - lo) / (hi - lo), 0, 1)[..., None]; return rgb('#FFE9B0') * k + rgb('#F09A34') * (1 - k)


def box_(part='low', nu=560, nv=150):
    """The box without its lid: `low` whole, its inside showing; `front` the two near walls alone (what comes out is drawn between the two)."""
    a = np.linspace(-np.pi, np.pi, nu, endpoint=False); t = np.linspace(0, 1, nv); foot = np.clip(1 - t / .10, 0, 1); grow = 1 + .035 * np.sin(np.pi * t) - .075 * (1 - np.sqrt(1 - foot ** 2 * .999)); xy, n = square(a, HX); P = np.concatenate([xy[None] * grow[:, None, None], np.broadcast_to((TALL * t)[:, None, None], (nv, nu, 1))], -1)
    R = Relief((nv, nu), RED); wall = np.abs(xy[:, 0]) > np.abs(xy[:, 1]); u = np.where(wall, xy[:, 1], -xy[:, 0]) * np.where(np.where(wall, xy[:, 0], xy[:, 1]) > 0, 1, -1); u = np.broadcast_to(u, (nv, nu)); z = P[..., 2]
    for x0, z0, r in ((-.485, .52, .185), (.485, .52, .185)): R.lay(flake(u - x0, z - z0, r), ICE, .030, .024)
    for x0, z0, r in ((-.30, .20, .046), (.30, .20, .046), (-.66, .21, .04), (.66, .21, .04), (-.31, .80, .046), (.31, .80, .046), (-.655, .815, .04), (.655, .815, .04)): R.lay(disc(u - x0, z - z0, r), CREAM, .030, .035)
    R.band(u); R.H *= ease((TALL - z) / .07)      # flat at the rim, under the lid
    near = None if part == 'low' else (n @ np.array([math.sin(math.radians(YAW)), math.cos(math.radians(YAW))])) < .02
    o, V = skinned('box', P, R, keep=near); inn, _ = square(a, HX - .075); top = P[-1]; rim = np.concatenate([inn, np.full((nu, 1), TALL)], -1); c = lambda s, up=0.0: np.concatenate([(xy * s + inn * (1 - s)), np.full((nu, 1), TALL + up)], -1)
    lip = np.stack([V[-1], c(.72, .022), c(.35, .022), rim]); f = grid(nu, 4); f = f if near is None else f[near[f[:, 0] % nu] & near[f[:, 1] % nu]]; mesh('lip', lip.reshape(-1, 3), f, CREAM, .4)
    if part == 'low':
        k = np.linspace(0, 1, 60); wall_ = [np.concatenate([inn * (1 - .03 * q), np.full((nu, 1), TALL - (TALL - .10) * q)], -1) for q in k]; floor = [np.concatenate([inn * .97 * (1 - q), np.full((nu, 1), .10)], -1) for q in np.linspace(.05, 1, 12)]; I = np.stack(wall_ + floor); mesh('inside', I.reshape(-1, 3), grid(nu, len(I)), lining(I[..., 2], .25, TALL).reshape(-1, 3), .12)


def cover(x, y): q = np.clip((np.abs(x) ** 6 + np.abs(y) ** 6) ** (1 / 6) / HL / (1 - .13 / HL), 0, 1); return Z0 + HIGH + .075 * (1 - q ** 2)      # the lid's top


def laid(x0, y0, r, col=ICE, top=cover, thick=.032, gloss=.7):
    """A snowflake lying on the lid, bent to it. (Raised out of the lid's own mesh its edges come out in teeth: that mesh runs round the middle, not along the pattern. On its top, seen 16 degrees from above, a flake is only a grey crumb: dots there.)"""
    ppu = 260; n = int(2 * (r + .04) * ppu); y, x = np.mgrid[0:n, 0:n]; d = flake((x - n / 2) / ppu, (n / 2 - y) / ppu, r); o = plate((d < 0).astype(float), ppu, thick, .026, col, at=(x0 - n / 2 / ppu, y0 - n / 2 / ppu, 0), name='flake', gloss=gloss, upright=False); v = np.empty(len(o.data.vertices) * 3, np.float32); o.data.vertices.foreach_get('co', v); v = v.reshape(-1, 3); v[:, 2] += top(v[:, 0], v[:, 1]) - .004; o.data.vertices.foreach_set('co', v.ravel()); o.data.update(); return o


def over(k, z):
    """The two bands of ribbon round the lid, from rim to rim over its top, along its own profile."""
    p = np.stack([HL * k, z], -1)[:-1]; p = np.vstack([[HL - .05, Z0 - .012], [HL + .004, Z0 - .010], p]); p = np.vstack([p, [0, z[-1]], (p * [-1, 1])[::-1]]); T = unit(np.gradient(p, axis=0)); N = np.stack([-T[:, 1], T[:, 0]], -1) * -1; N = np.where((N @ [0, 1.])[:, None] < -.3, -N, N); e = 1 - np.linspace(0, 1, 9)[::-1] ** 2; w = np.concatenate([-1 + .22 * e[::-1][::-1] * 1.0, np.linspace(-.76, .76, 31), (1 - .22 * e)[::-1]]); w = np.unique(np.round(w, 4)); q = np.clip((1 - np.abs(w)) * BAND / .035, 0, 1); pipe = np.sqrt(np.clip(1 - ((np.abs(w) - .74) * BAND / .018) ** 2, 0, 1)); h = .008 + .036 * np.sqrt(1 - (1 - q) ** 2) + .016 * pipe; c = mix(np.broadcast_to(rgb(RIBBON), (len(w), 3)), '#FFE58A', np.clip(pipe * 3, 0, 1)); m, n = len(p), len(w)
    for ax in (0, 1):
        X = p[:, None, 0] + N[:, None, 0] * (h + .004 * ax); Z = p[:, None, 1] + N[:, None, 1] * (h + .004 * ax); L = np.broadcast_to(w * BAND, (m, n)); V = np.stack([X, L, Z] if ax == 0 else [-L, X, Z], -1); mesh('band', V.reshape(-1, 3), grid(n, m, wrap=False), np.broadcast_to(c, (m, n, 3)).reshape(-1, 3), .8, metal=.12)


def lid(nu=560, fine=1.0):
    """The lid with its bow, where it lies on the box."""
    nu = int(nu * fine); a = np.linspace(-np.pi, np.pi, nu, endpoint=False); xy, n = square(a, HL); r = .13; k0 = 1 - r / HL; s = np.linspace(0, 1, int(50 * fine)); q = np.linspace(0, np.pi / 2, int(26 * fine))[1:]; g = np.linspace(1, 0, int(130 * fine))[1:]
    k = np.concatenate([1 + .018 * np.sin(np.pi * s) ** 2, 1 - (r / HL) * (1 - np.cos(q)), k0 * g]); z = np.concatenate([Z0 + (HIGH - r) * s, Z0 + HIGH - r + r * np.sin(q), Z0 + HIGH + .075 * (1 - g ** 2)]); P = np.concatenate([xy[None] * k[:, None, None], np.broadcast_to(z[:, None, None], (len(z), nu, 1))], -1)
    R = Relief(P.shape[:2], LID); X, Y = P[..., 0], P[..., 1]; side = np.abs(xy[:, 0]) > np.abs(xy[:, 1]); top = np.arange(len(k)) >= len(s) + len(q)
    R.lay(np.where(top[:, None], 9, P[..., 2] - Z0 - .085), CREAM, .034, .040)
    _, V = skinned('lid', P, R); inn, _ = square(a, HL - .075); zz = np.concatenate([np.linspace(Z0, Z0 + HIGH - .09, 30), np.full(20, Z0 + HIGH - .06)]); kk = np.concatenate([np.ones(30), np.linspace(.96, 0, 20)]); I = np.concatenate([inn[None] * kk[:, None, None], np.broadcast_to(zz[:, None, None], (50, nu, 1))], -1); mesh('lid.in', I.reshape(-1, 3), grid(nu, 50)[:, ::-1], lining(Z0 + HIGH - I[..., 2], .0, HIGH).reshape(-1, 3), .12)
    c = lambda q, dn=0.0: np.concatenate([xy * q + inn * (1 - q), np.full((nu, 1), Z0 - dn)], -1); mesh('lid.lip', np.stack([V[0], c(.72, .02), c(.35, .02), I[0]]).reshape(-1, 3), grid(nu, 4)[:, ::-1], CREAM, .4)
    t = Z0 + HIGH + .075; over(k, z)
    for x0, y0 in ((-.46, -.46), (.46, -.46), (-.46, .46), (.46, .46), (-.27, -.66), (.27, -.66), (-.66, -.27), (.66, -.27), (-.66, .27), (.66, .27), (-.27, .66), (.27, .66)): ball((x0, y0, cover(x0, y0)), (.042, .042, .030), CREAM, 'dot', 20)
    with moved(at=(0, 0, 2 * (Z0 + HIGH - .06)), rot=(180, 0, 0)): laid(0, 0, .40, '#FFEBB8', lambda x, y: Z0 + HIGH - .062, .022, .3)      # a flake on its lining, seen when it lies open
    for sg, x1, x2, e in ((-1, .43, .53, .33), (1, .40, .47, .39)): tail([(sg * .05, -.05, t + .10), (sg * .24, -.34, t + .080), (sg * x1, -.66, t + .055), (sg * x2, -.915, t - .035), (sg * (x2 + .03), -.985, t - .20), (sg * (x2 + .05), -.990, t - e)], .118, RIBBON)
    with moved(at=(0, 0, t + .17), rot=(-14, 0, 16), scale=.93): bow(RIBBON, tails=False)


def thrown(): lid(fine=.75)


def yawed(*builds):
    def build():
        with moved(rot=(0, 0, YAW)): [b() for b in builds]
    return build


# ---------------------------------------------------------------- the snow and what lies in it
def fir(H, a, b, bend, L=.27, W=.034, n=13, seed=1, cols=('#1FA04F', '#35B955', '#148A4B', '#4CC95C')):
    """A twig of fir from `a` to `b`: a woody rib, stiff blunt needles standing off it to both sides and up, shorter toward the tip."""
    r = np.random.default_rng(seed); a, b = np.asarray(a, float), np.asarray(b, float); u = np.linspace(0, 1, 30)[:, None]; P = a + (b - a) * u + np.asarray(bend, float) * 4 * u * (1 - u); v, f = tube(P, .040 * (1 - .5 * u[:, 0]), 10); H.add(v, f, tint('#A8683A', np.full(len(v), .55)), .1); D = unit(np.gradient(P, axis=0))
    def needle(base, w, l, up, c):
        t = np.linspace(0, 1, 9); Q = base + w * (l * t)[:, None] + up * (.035 * t * (1 - t) * 4)[:, None]; k = W * np.sqrt(np.clip(1 - t ** 5, 0, 1)) * (.62 + .38 * np.minimum(1, t * 3)) + 1e-3; lens(H, Q, unit(up * .6 + [0, -.7, .35]), k, k * .85, lambda uu, ww: ladder(np.broadcast_to(rgb(c), uu.shape + (3,)), np.clip(.42 + .24 * uu + .10 * (np.abs(ww) < .25), 0, 1)), 0, .16)
    for i in range(n):
        q = .05 + .90 * i / (n - 1); j = int(q * 29); d = D[j]; side = unit(np.cross(d, [0, -.45, .9])); up = np.cross(side, d); l = L * (1 - .52 * q ** 1.4)
        for s, lift, cut in ((-1, .0, 1), (1, .0, 1), (-.55, .75, .82), (.55, .75, .82)):
            needle(P[j] + d * (.012 if lift else 0), unit(d * (.55 + .55 * q) + side * s + up * lift + r.normal(0, .035, 3)), l * cut * r.uniform(.94, 1.06), up, cols[r.integers(len(cols))])
    needle(P[-1] - D[-1] * .02, D[-1], L * .52, np.array([0, -.6, .8]), cols[1])


def berry(H, c, r, face):
    f = unit(face); orb(H, c, r, '#FF372C', 30, gloss=1.0); x = unit(np.cross([0, 0, 1.], f)); y = np.cross(f, x); c = np.asarray(c, float)
    for i in range(5): t = 2 * math.pi * i / 5 + .3; d = x * math.cos(t) + y * math.sin(t); leafy(H, c + f * r * .97, c + f * r * .93 + d * r * .40, r * .13, '#7A2A1E', f, .01, .1, .3, 0, 0, 6)


def heaps_back(): drift([(0, .10, -.10, 1.62, 1.30, .22), (-1.12, .10, .02, .42, .50, .22), (-.55, .92, .04, .62, .36, .30), (.45, .98, .04, .66, .36, .26), (1.18, .36, .02, .42, .44, .26)], name='back', seed=3)


def heaps_front():
    drift([(-1.06, -.50, .0, .36, .28, .20), (-.62, -.86, .0, .50, .28, .235), (-.10, -1.10, .0, .42, .27, .19), (.36, -1.30, .0, .44, .28, .25), (.78, -.84, .0, .36, .34, .20), (1.10, -.30, .0, .32, .38, .22), (0, -1.24, -.06, 1.05, .36, .15)], name='front', seed=6)


def lap(): drift([(-.45, -1.62, .0, .40, .16, .13), (-.10, -1.50, .0, .30, .20, .13)], name='lap', seed=11, k=.10)


def heap(): drift([(-.70, .04, .0, .40, .24, .17), (-.20, -.06, .0, .50, .32, .29), (.38, .0, .0, .44, .28, .22), (.86, .06, .0, .32, .20, .13)], name='heap', seed=14, k=.14)      # where the lid comes down


def sprig():
    H = Heap(.5); fir(H, (-.52, -1.36, .20), (-1.56, -1.42, .46), (0, 0, .10), .31, seed=2, n=15); fir(H, (-.60, -1.40, .20), (-1.22, -1.52, .98), (-.07, 0, .05), .28, seed=5, n=13); fir(H, (-.62, -1.50, .18), (-1.26, -1.72, .13), (0, 0, .07), .25, seed=8, n=11)
    berry(H, (-.36, -1.54, .30), .165, (.10, -.8, .55)); berry(H, (-.74, -1.74, .20), .130, (-.25, -.85, .45)); H.put('sprig')


# ---------------------------------------------------------------- what comes out
def star_(r=.62, thick=.15):
    """A gingerbread star, golden, its edge baked darker, piped with icing, with candy buttons and a sleepy smile. Its middle at the origin."""
    ppu = 380; n = int(2 * (r + .1) * ppu); y, x = np.mgrid[0:n, 0:n]; X, Y = (x - n / 2) / ppu, (n / 2 - y) / ppu; sd = lambda px, py: star(px, py, r, fat=.64, soft=.20); d = sd(X, Y); P = np.stack([X, 0 * X, Y], -1)
    base = tone('#FFC05A', -.02 + .035 * cloud(P, 3, 2.2) - .20 * np.exp(-np.clip(-d, 0, 9) / .045)); m = (d < 0).astype(float); at = (-n / 2 / ppu, 0, -n / 2 / ppu + 1 / ppu); o = plate(m, ppu, thick, .15, base, at=at, name='star', gloss=.22); smooth_edge(o, d, ppu, thick, .15, at)
    a = np.linspace(0, 2 * np.pi, 361) + np.pi / 10; lo, hi = np.zeros(361), np.full(361, r * 1.2)
    for _ in range(30): mid = (lo + hi) / 2; out = sd(mid * np.sin(a), mid * np.cos(a)) > -.105; hi = np.where(out, mid, hi); lo = np.where(out, lo, mid)
    Q = soft(np.stack([lo * np.sin(a), lo * np.cos(a)], -1)[:-1], 14, .02); v, f = tube(np.stack([Q[:, 0], np.full(len(Q), -thick * .985), Q[:, 1]], -1), .030, 12, closed=True); mesh('icing', v, f, '#FFFAF2', .6)
    for i, c in enumerate(('#FF5C93', '#35B8F5', '#6CCB3A', '#FF5C93', '#35B8F5')): t = 2 * math.pi * i / 5; ball((.375 * math.sin(t), -thick - .01, .375 * math.cos(t)), (.056, .045, .056), c, 'candy', 24, 1.0)
    for s in (-1, 1):
        q = np.linspace(-1, 1, 15); v, f = tube(np.stack([s * .115 + .062 * q, np.full(15, -thick - .006), .045 + .050 * (1 - q ** 2)], -1), .0185, 10); mesh('eye', v, f, '#5B2A12', .5); [ball((s * .115 + .062 * e, -thick - .006, .045), .0185, '#5B2A12', 'eye', 12, .5) for e in (-1, 1)]; ball((s * .190, -thick + .004, -.030), (.052, .020, .036), '#FF8FA0', 'cheek', 20, .3)
    q = np.linspace(-1, 1, 15); v, f = tube(np.stack([.070 * q, np.full(15, -thick - .006), -.035 - .050 * (1 - q ** 2)], -1), .0175, 10); mesh('mouth', v, f, '#5B2A12', .5); [ball((.070 * e, -thick - .006, -.035), .0175, '#5B2A12', 'mouth', 12, .5) for e in (-1, 1)]


def snowflake(r=.30, col='#A9DCFF', thick=.07, spin=0.0):
    ppu = 300; n = int(2 * (r + .06) * ppu); y, x = np.mgrid[0:n, 0:n]; X, Y = (x - n / 2) / ppu, (n / 2 - y) / ppu; d = flake(X, Y, r); plate((d < 0).astype(float), ppu, thick, .038, tone(col, .10 * np.clip(-d / .05, 0, 1)), at=(-n / 2 / ppu, 0, -n / 2 / ppu), name='flake', gloss=.7)


def tree(seed=1, tiers=4):
    """A plump fir under snow: skirts of green lobes one over another, a thick white cap with a wavy hem on each."""
    r = np.random.default_rng(seed); lathe([(.001, 0), (.17, .0), (.145, .12), (.12, .40), (.001, .42)], '#9A6236', 'trunk', 60, .1); nu, nv = 420, 170; a = np.linspace(0, 2 * np.pi, nu, endpoint=False); t = np.linspace(0, 1, nv)[:, None]
    for i in range(tiers):
        q = i / (tiers - 1); R, top, deep, n, ph = 1.02 - .60 * q, .98 + 1.72 * q, .86 - .24 * q, 11 - 2 * i, r.uniform(0, 6.28); lobe = np.abs(np.cos(n * a / 2 + ph)) ** .8; rad = R * (np.sin(np.clip(t / .93, 0, 1) * np.pi / 2) ** .92) * (1 - .32 * np.clip((t - .90) / .10, 0, 1)) * (1 + .10 * (lobe - .5) * t ** 2); z = top - deep * t ** 1.45 - .055 * lobe * t ** 4 + .05 * np.clip((t - .93) / .07, 0, 1)
        P = np.stack([rad * np.sin(a), -rad * np.cos(a), z * np.ones(nu)], -1); G = Relief((nv, nu), '#2FAE55'); G.C = tone('#2FAE55', .10 * (lobe - .6) - .16 * np.clip((t - .72) / .28, 0, 1) + .03 * cloud(P, seed + i, 1.6)); hem = .54 + .10 * np.cos(n * a / 2 * 1.0 + ph + .9 * i) * np.sign(np.cos(ph + i)) + .05 * np.cos((n - 3) * a + 2 * ph); hem = hem if n % 2 == 0 else .54 + .085 * np.cos((n // 2) * a + ph) + .05 * np.cos((n - 3) * a + 2 * ph)
        G.lay((t - hem) * deep * 1.25, SNOW, .075, .10); G.C = np.where((t < hem)[..., None], tone(SNOW, .10 - .14 * np.clip(t / hem, 0, 1) ** 3), G.C); skinned('tier', P, G, gloss=.05, flip=True)


PPU, FLY_PPU = 220, 170
PROPS = {
    'box': dict(parts={'': yawed(lambda: box_('low'), lid), 'low': yawed(lambda: box_('low')), 'front': yawed(lambda: box_('front'))}, ppu=PPU, line=2.6),
    'lid': dict(parts={'shut': FLY.at(0, thrown), 'rest': FLY.at(1, thrown)}, ppu=PPU, line=2.6),      # as it lies on the box and in the snow, at full size
    'fly': dict(parts=FLY.parts(thrown, MOMENTS), ppu=FLY_PPU, line=2.1),
    'drift': dict(parts={'back': heaps_back, 'front': heaps_front, 'lap': lap}, ppu=PPU, line=0, contrast=1.35, glint=0),      # no outline: snow runs into snow (sheets.py fades its foot)
    'heap': dict(build=heap, ppu=PPU, line=0, contrast=1.35, glint=0),
    'sprig': dict(build=sprig, ppu=PPU, line=2.0),
    'tree': dict(build=tree, ppu=150, line=1.8, contrast=1.15, glint=.3),
    'star': dict(build=star_, ppu=330, line=2.8),
    'flake': dict(build=snowflake, ppu=130, line=1.6),
    'flake-blue': dict(build=lambda: snowflake(col='#6FB9FF'), ppu=130, line=1.6),
}
