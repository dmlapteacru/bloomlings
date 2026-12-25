"""Buildings: a small house kit out of `forms.py` and `garden.py`. Lifted from the Easter map's props (2026-12-25): two cottages, a mill, an arch, a stage.

    walls       plaster (forms), wall_stones (a few stones showing through), beams (a timber frame), gable, surround (cut stones about an opening; an arch), drum (a round paved stone)
    openings    door, round_window, arch_window, glass, arch_top (the height of a round-headed opening)
    roofs       Roof (tiles on a swinging saddle), round_tiles (shingles on a round cap), chimney
    the table   prop(build, px): model at 1 = 100 pixels of the map; it is shrunk to 3.6 units for the lamps, which stand near: a wider scene darkens at its right

A house stands on `turf(..., bare=...)`, its front parts are made flat and turned with `place`, or bent round a tower with `wrap`."""
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from garden import *
from forms import _sp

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


def arch_top(x, w, h): return h - w / 2 + np.sqrt(np.clip((w / 2) ** 2 - x ** 2, 0, None))      # the height of a round-headed opening at x


def surround(w, h, t=.17, d=.16, n=7, jamb=3, col=STONE, seed=2, y=0.0):
    """Cut stones about a round-headed opening `w` x `h`: jambs and wedges, each its own tone."""
    r = np.random.default_rng(seed); H = Heap(.6); sp = h - w / 2; R = w / 2 + t / 2
    for sg in (-1, 1):
        for j in range(jamb): V, F = brick((t * (1.12 if (j + (sg > 0)) % 2 else .98), d, sp / jamb * .96), .035, 3, 3); H.add(V + [sg * R, y, sp * (j + .5) / jamb], F, tone(col, r.uniform(-.07, .06)), .35)
    for j in range(n):
        q = 1.10 if j == n // 2 else 1; V, F = brick((np.pi / n * .945 * R, d * q, t * q), .035, 3, 5); a = V[:, 0] / R + np.pi * ((j + .5) / n - .5); rr = R + V[:, 2] + (q - 1) * t * .5; H.add(np.column_stack([rr * np.sin(a), V[:, 1] + y, sp + rr * np.cos(a)]), F, tone(col, r.uniform(-.07, .06)), .35)
    return H.done('stones')


def door(w, h, col, knob=1, d=.07, trim=None):
    """A round-headed plank door, its foot at z = 0, its face at y = 0, toward -y."""
    H = Heap(.6); r = np.random.default_rng(5); n = 4; pw = w / n
    for i in range(n):
        V, F = brick((pw * .985, d, 1.0), .022, 3, 12); x = V[:, 0] + (i - (n - 1) / 2) * pw; top = arch_top(np.clip(x, -w / 2 * .995, w / 2 * .995), w, h); u = V[:, 2] + .5; z = u * top; g = np.sin(V[:, 0] * 90 + 2 * np.sin(z * 5 + i)) * .025; H.add(np.column_stack([x, V[:, 1], z]), F, tone(col, r.uniform(-.05, .05) + g - .10 * (1 - u) ** 3), .4)
    out = [H.done('door'), ball((knob * w * .30, -d / 2 - .035, h * .46), .052, SUN, 'knob', 20, 1, .6)]
    for z in ((.24, .74) if trim else ()): V, F = brick((w * .62, .03, .055), .014, 3, 5); V = V + [-knob * w * .18, -d / 2 - .005, h * z]; out.append(mesh('hinge', V, F, trim, .6))
    return out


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


def gable(roof, w, d, r=.09, col='#FFF0DA'):
    """The house's walls: a front `w` wide with the gable under `roof`, `d` deep."""
    x = np.linspace(-w / 2, w / 2, 41); P = soft(np.vstack([[(-w / 2, 0), (w / 2, 0)], np.column_stack([x[::-1], roof.under(x[::-1]) - .09])]), 2, .07); return slab(P, d, r, plaster(0, col), 'walls', .15)


def wall_stones(spots, col='#EBD3B8', seed=4, face='front', y=0.0):
    """Stones showing through the plaster: (along the wall, z, w, h) on the front (at depth `y`) or a side wall (at x = `y`)."""
    r = np.random.default_rng(seed); H = Heap(.6)
    for u, z, w, h in spots:
        V, F = brick((w, .09, h), .042, 4, 3); V = V * (1 + .05 * np.sin(V[:, 2:3] * 20 + u * 7)); c = tone(col, r.uniform(-.08, .05)); V = V + [u, 0, z]; H.add(V + [0, y, 0] if face == 'front' else np.column_stack([-V[:, 1] * np.sign(y) * -1 + y, V[:, 0], V[:, 2]]), F, c, .25)
    return H.done('wallstones')


def beams(rows, col=WOOD, y=0.0, t=.10):
    """A timber frame on a front wall: beams from (x, z) to (x, z), their faces grained."""
    H = Heap(.6)
    for x0, z0, x1, z1 in rows: L = math.hypot(x1 - x0, z1 - z0); V, F = brick((L, .10, t), .028, 3, 9); c = tone(col, .045 * np.sin(V[:, 2] * 90 + 2 * np.sin(V[:, 0] * 6 + x0 * 5))); V = turn(V, y=-math.degrees(math.atan2(z1 - z0, x1 - x0))); H.add(V + [(x0 + x1) / 2, y, (z0 + z1) / 2], F, c, .2)
    return H.done('beams')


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
        r = np.random.default_rng(seed); H = Heap(.6); B = Heap(.6); pl = s.L / (rows - .25); pw = s.D / cols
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


def round_tiles(profile, col, rows=5, n0=14, t=.08, seed=1, round_=.4, gl=.40):
    """Tiles in rings down a round roof; `profile` (r, z) from its top to its eaves."""
    r = np.random.default_rng(seed); P = np.asarray(profile, float); q = np.linspace(0, len(P) - 1, 120); X, Z = _sp(P[:, 0], q), _sp(P[:, 1], q); s = np.concatenate([[0], np.cumsum(np.hypot(np.diff(X), np.diff(Z)))]); L = s[-1]; tx, tz = np.gradient(X, s), np.gradient(Z, s); pl = L / (rows - .1); H = Heap(.6)
    turned(np.column_stack([X[::-6], Z[::-6]]) - [.03, .03], tone(col, -.2), 'underroof', 90, 4, .05)
    for i in range(rows):
        c = (i + .5) * pl; rr = np.interp(min(c + pl * .5, L), s, X); n = max(5, int(round(n0 * (rr / X.max()) ** .75)))
        for j in range(n):
            w = 2 * np.pi / n; V, F = brick((w * .985, pl * 1.32, t), .03, 3, 7); u, v = V[:, 0] / (w / 2), V[:, 1] / (pl * .66); d = c + V[:, 1] - round_ * pl * .6 * np.abs(u) ** 2.4 * np.clip((v + .3) / 1.3, 0, 1); d = np.clip(d, 0.0, None); a = (j + .5 * (i % 2)) * w + V[:, 0] + .2; m = V[:, 2] + .03 * (1 - u ** 2) + .045 * (v + 1); x = np.interp(d, s, X) + np.maximum(d - L, 0) * tx[-1]; z = np.interp(d, s, Z) + np.maximum(d - L, 0) * tz[-1]; nx, nz = -np.interp(d, s, tz), np.interp(d, s, tx); rad = np.maximum(x + m * nx, .01); H.add(np.column_stack([rad * np.sin(a), -rad * np.cos(a), z + m * nz]), F, tone(col, r.uniform(-.07, .07) + .05 * v - .10 * np.clip(-v - .1, 0, 1)), .07 + gl * np.clip((v - .62) / .2, 0, 1))
    return H.done('roundtiles')


def chimney(c, w=.36, h=.8, col=STONE, seed=3, pot_col='#E9834A', layers=4):
    """A stack of cut stones with a cap and a clay pot."""
    r = np.random.default_rng(seed); H = Heap(.6); lh = h / layers
    for j in range(layers):
        k = r.uniform(.36, .64)
        for u0, u1 in ((0, k), (k, 1)):
            for v0, v1 in ((0, .5), (.5, 1)):
                kk = (u0, u1, v0, v1) if j % 2 else (v0, v1, u0, u1); V, F = brick(((kk[1] - kk[0]) * w * .97, (kk[3] - kk[2]) * w * .97, lh * .96), .03, 3, 3); H.add(V + [(kk[0] + kk[1] - 1) * w / 2, (kk[2] + kk[3] - 1) * w / 2, (j + .5) * lh], F, tone(col, r.uniform(-.10, .05)), .3)
    V, F = brick((w * 1.34, w * 1.34, .12), .045, 4, 5); H.add(V + [0, 0, h + .05], F, tone(col, .04), .35); o = H.done('stack'); p = lathe([(.10, 0), (.125, .02), (.11, .08), (.10, .15), (.135, .17), (.135, .22), (.10, .225), (.085, .17), (.001, .12)], [pot_col] * 7 + ['#7A3A22', '#5A2A1C'], 'pot', 40, .3); p.location = (0, 0, h + .10); return place([o, p], c)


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
