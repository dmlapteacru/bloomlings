"""Summer Fest, a draft for the owner's choice: a bucket that is lifted off a sand castle, and what stands on the beach."""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'artkit'))
from buildings import *
W, Y, O, PK, R, B, T, G, V = '#F6F9FF', '#FFE24D', '#FF9A3B', '#FF7DB2', '#FF4F5E', '#2FA2F3', '#35CFC6', '#6CCB3A', '#9A62EA'
SAND, WET, PALE = '#FFC866', '#F2AC4C', '#FFE9BC'
ease = lambda k: np.clip(k, 0, 1) ** 2 * (3 - 2 * np.clip(k, 0, 1))

PAILS = {1: (R, [('star', Y, .22, .60, 5, 0), ('band', W, .055, 1.02), ('band', W, .055, .22)]), 2: (B, [('disc', W, .15, .60, 6, 0), ('band', Y, .06, 1.02), ('band', Y, .06, .22)]),
         3: (PK, [('wave', W, .07, .62, 6, 0), ('band', Y, .055, 1.04), ('band', Y, .055, .22)]), 4: (T, [('rose', W, .20, .60, 5, 0), ('band', O, .06, 1.04), ('band', O, .06, .22)])}
prad = lambda z: .86 - .235 * z / 1.25


def pail(k, nu=520, nv=200):
    """A bucket standing upside down: its rim on the sand, its bottom up, the handle hanging in front."""
    shell, marks = PAILS[k]; th = np.linspace(0, 2 * np.pi, nu, endpoint=False); z = np.linspace(0, 1.25, nv)[:, None]; Th = np.broadcast_to(th, (nv, nu)); Z = np.broadcast_to(z, (nv, nu)); r = prad(Z); N = np.stack([np.sin(Th), -np.cos(Th), np.full_like(Th, .19)], -1); N /= np.linalg.norm(N, axis=-1, keepdims=True); P = np.stack([r * np.sin(Th), -r * np.cos(Th), Z], -1)
    col = np.broadcast_to(rgb(shell), (nv, nu, 3)).copy(); H = np.zeros((nv, nu))
    def lay(d, c, h, w):
        q = np.clip(-d / w, 0, 1); np.maximum(H, h * np.sqrt(1 - (1 - q) ** 2), out=H); m = np.clip(.5 - (d + .004) / .010, 0, 1)[..., None]; col[:] = col * (1 - m) + rgb(c) * m
    for m in marks:
        kind, c, w, z0 = m[:4]
        if kind == 'band': lay(np.abs(Z - z0) - w, c, .04, w * .9); continue
        n, first = m[4:]
        if kind == 'wave': lay((np.abs(Z - z0 - .11 * np.sin(Th * n)) - w) * .85, c, .045, w * .9); continue
        for i in range(n):
            dt = (Th - 2 * np.pi * i / n - math.radians(first) + np.pi) % (2 * np.pi) - np.pi; x = dt * r; y = -(Z - z0) if kind == 'none' else Z - z0; d = {'star': star, 'disc': disc, 'rose': rosette}[kind](x, y, w); d = np.where(np.abs(dt) < 1, d, 9); lay(d, c, .042, w * .42)
            if kind == 'rose': lay(np.where(np.abs(dt) < 1, disc(x, y, w * .3), 9), Y, .065, w * .26)
    P = P + N * H[..., None]; mesh('pail', P.reshape(-1, 3), grid(nu, nv), col.reshape(-1, 3), .95)
    lathe([(.60, 1.22), (.625, 1.25), (.635, 1.29), (.60, 1.335), (.50, 1.345), (.30, 1.335), (.001, 1.335)], shell, 'bottom', 200, .9); lathe([(.36, 1.33), (.40, 1.345), (.40, 1.37), (.36, 1.385), (.32, 1.37), (.32, 1.345), (.36, 1.33)], W if k != 1 else Y, 'ringlet', 120, .9)
    lathe([(.80, -.02), (.93, -.02), (.965, .035), (.95, .10), (.88, .125), (.80, .11)], W if k in (1, 3, 4) else Y, 'rim', 220, .95)
    for sg in (-1, 1): ball((sg * .93, -.10, .20), (.075, .10, .10), Y if k != 2 else W, 'ear', 32, 1)
    a = np.linspace(-1, 1, 60); H_ = np.stack([.95 * np.sin(a * np.pi / 2), -.12 - .98 * np.cos(a * np.pi / 2) ** .8, .20 - .155 * np.cos(a * np.pi / 2)], -1); v, f = tube(H_, .042, 14); mesh('handle', v, f, W, 1); q = 14; mid = slice(23, 37); v, f = tube(H_[mid], .078, 18); mesh('grip', v, f, Y if k != 2 else O, .8)


def sandy(V, base=SAND, seed=1): return tone(base, .02 + .05 * cloud(V * 1.0, seed, 6.) + .05 * cloud(V, seed + 4, 1.6))
def tower(x, y, r0, r1, h, seed=1, teeth=7, tall=.17, z0=0.0, base=SAND):
    """A sand tower with its battlements: made in a bucket, a band round its top."""
    g = [turned([(.001, z0), (r0 * 1.04, z0), (r0, z0 + .06), ((r0 * 2 + r1) / 3, z0 + h * .35), ((r0 + 2 * r1) / 3, z0 + h * .68), (r1, z0 + h - .10), (r1 * 1.02, z0 + h - .05), (r1 * 1.14, z0 + h), (r1 * 1.16, z0 + h + .08), (r1 * 1.12, z0 + h + .12), (r1 * .80, z0 + h + .12), (.001, z0 + h + .10)], lambda V: sandy(V, base, seed), 'tower', 150, 8, .05)]
    H = Heap(.05); w = 2 * np.pi / teeth
    for i in range(teeth):
        VV, F = brick((w * r1 * 1.12 * .62, r1 * .30, tall), .045, 4, 6); a = i * w + .15 + VV[:, 0] / (r1 * 1.0); q = r1 * .98 - VV[:, 1]; P = np.column_stack([q * np.sin(a), -q * np.cos(a), z0 + h + .10 + tall / 2 + VV[:, 2]]); H.add(P, F, sandy(P, base, seed + i), .05)
    g.append(H.mesh('teeth') if hasattr(H, 'mesh') else H.done('teeth')); return place(g, (x, y, 0))


def flag(x, y, z, col, h=.62, s=1.0, wood='#E8A95A'):
    v, f = tube(np.array([[x, y, z - .1], [x, y, z + h]]), .028 * s ** .5, 12); mesh('pole', v, f, wood, .3); ball((x, y, z + h + .02), .05 * s ** .5, Y, 'knob', 24, 1)
    u = np.linspace(0, 1, 40); L = .46 * s; w = .17 * s; t = np.linspace(-1, 1, 15); X = np.broadcast_to(u[:, None] * L, (40, 15)); Zz = t[None] * (w * (1 - u) ** .8)[:, None]; Yy = .05 * np.sin(u * 7)[:, None] * np.ones((1, 15)); C = ladder(np.broadcast_to(rgb(col), (40, 15, 3)), .5 + .14 * np.sin(u * 7 + 1)[:, None] * np.ones((1, 15)))
    for sg in (1, -1): P = np.stack([x + .02 + X, y - .03 + Yy - sg * .018 * np.sqrt(np.clip(1 - t[None] ** 2, 0, 1)), z + h - w - .03 + Zz], -1); F = grid(15, 40, wrap=False); mesh('flag', P.reshape(-1, 3), F if sg > 0 else F[:, ::-1], C.reshape(-1, 3), .5)


def scallop(c, r, col, face=(0, -1, .2), spin=0.0):
    """A scallop shell lying against something: ribs from its hinge."""
    n, m = 90, 40; a = np.linspace(-1.12, 1.12, n); u = np.linspace(.02, 1, m); A, U = np.meshgrid(a, u); q = U * (1 + .045 * np.cos(A * 15.5) * U); X, Z_ = q * np.sin(A), q * np.cos(A) - .45; D = .36 * np.sqrt(np.clip(1 - U ** 2 * .92, 0, 1)) * np.sqrt(np.clip(1 - (A / 1.3) ** 4, 0, 1)) + .05 * np.cos(A * 15.5) * U; P = np.stack([X, -D, Z_], -1).reshape(-1, 3) * r; C = ladder(np.broadcast_to(rgb(col), (m, n, 3)), .46 + .15 * np.cos(A * 15.5)).reshape(-1, 3); f = np.asarray(face, float) / np.linalg.norm(face)
    P = turn(P, y=spin); P = turn(P, x=-math.degrees(math.asin(f[2]))); P = turn(P, z=math.degrees(math.atan2(f[0], -f[1]))); F = grid(n, m, wrap=False); mesh('shell', P + c, F[:, ::-1], C, .7)
    b = turn(turn(turn(np.array([[0, -.05, -.47]]) * r, y=spin), x=-math.degrees(math.asin(f[2]))), z=math.degrees(math.atan2(f[0], -f[1])))[0] + c; ball(b, (.22 * r, .12 * r, .11 * r), col, 'hinge', 24, .7, rot=(0, spin, 0))


def starfish(c, r, col=O, upright=False, spin=0.0, face=-8):
    pp = 220; n = int(2.3 * r * pp); y, x = np.mgrid[0:n, 0:n]; x = (x - n / 2) / pp; y = (n / 2 - y) / pp; s = math.radians(spin); d = star(x * math.cos(s) - y * math.sin(s), x * math.sin(s) + y * math.cos(s), r, 5, .46, .22); o = plate((d < 0).astype(float), pp, .13 * r / .3, .20 * r / .3, col, at=(-n / 2 / pp, -.0, -n / 2 / pp) if upright else (-n / 2 / pp, -n / 2 / pp, 0), gloss=.35, upright=upright); return place([o], c, x=0 if upright else 12)


def arch_dark(x, y, w, h, z=0.0, col='#B8691F', back='#7E4312'):
    """A doorway pressed into the sand: a deep arch with a rim of sand round it."""
    a = np.linspace(0, np.pi, 30); Q = np.vstack([[(-w / 2, 0)], np.stack([-w / 2 * np.cos(a), h - w / 2 + w / 2 * np.sin(a)], -1), [(w / 2, 0)]]); o = cutout(Q, .08, .03, back, .02, 'door', .05); place([o], (x, y, z)); L = np.column_stack([Q[:, 0] * 1.10, np.full(len(Q), 0), Q[:, 1] * 1.04]); v, f = tube(L, .055, 12); place([mesh('rimdoor', v, f, sandy(v, WET, 5), .05)], (x, y - .02, z))


def castle(k=1):
    """What stands under the bucket: its tower with a gate, two turrets, a flag in the bucket's colour."""
    drift(bank(1.25, .95, .20, False, 2) + bank(1.25, .95, .20, True, 3) + [(0, 0, 0, 1.2, .9, .16)], SAND, seed=2, step=.03)
    tower(0, .05, .74, .56, 1.12, 1); tower(-.86, -.12, .40, .30, .66, 4, 6, .12); tower(.88, -.12, .40, .30, .62, 6, 6, .12)
    arch_dark(0, -.70, .42, .60, .04); arch_dark(-.88, -.505, .15, .24, .30); arch_dark(.90, -.505, .15, .24, .28)
    scallop((0, -.66, .92), .17, PK, (0, -1, .15)); starfish((-.44, -.98, .16), .17, O); scallop((.52, -.98, .15), .16, '#FFF0D2', (.2, -1, .7), 15); ball((-.72, -.95, .13), .075, PK, 'pearl', 24, 1); ball((.80, -.86, .15), .07, T, 'pearl', 24, 1)
    flag(0, .05, 1.42, PAILS[k][0], .66, 1.25); flag(-.86, -.12, .86, Y, .36, .7); flag(.88, -.12, .82, Y if k != 2 else PK, .36, .7)


def pad():
    """A stop's place: a round heap of pale sand ringed with shells and stones."""
    drift(bank(1.75, 1.45, .20, False, 5) + bank(1.75, 1.45, .22, True, 6) + [(0, 0, -.02, 1.7, 1.4, .16)], PALE, seed=5, step=.035)
    r = np.random.default_rng(3)
    for i, a in enumerate(np.linspace(-2.75, 2.75, 15)):
        x, y = 1.72 * math.sin(a), -1.42 * math.cos(a)
        if i % 5 == 2: starfish((x, y, .20), .23, (O, R, PK)[i % 3], spin=i * 23)
        elif i % 5 == 4: scallop((x, y, .22), .24, (PK, '#FFE0B8', V)[i % 3], (x * .25, -1, .75), i * 17 % 40 - 20)
        elif i % 2: pebble((x, y, .17), (.17 + .06 * r.random(), .15, .12), seed=i)
        else: ball((x, y, .20), .085, (W, Y, PK, T)[i % 4], 'bead', 24, 1)


def palm():
    H = Heap(.3); P = np.array([[0, 0, 0], [.10, 0, .8], [.32, 0, 1.6], [.66, 0, 2.35], [1.02, 0, 2.95]]); P = curve(P, 14); L = np.linspace(0, 1, len(P)); rad = .25 - .11 * L; seg = 11; rad = rad * (1 + .16 * ((L * seg) % 1)); v, f = tube(P, rad, 40); t = np.repeat(.44 + .16 * ((L * seg) % 1), 40); t = np.concatenate([t, np.full(len(v) - len(t), .5)]); mesh('trunk', v, f, tint('#D08A45', t), .15); top = P[-1] + [0, 0, .05]
    for i, (a, d, l) in enumerate(((-170, .1, 1.45), (-140, -.35, 1.35), (165, .5, 1.3), (-10, .1, 1.5), (-42, -.3, 1.4), (25, .5, 1.35), (75, .9, 1.15), (120, .8, 1.15), (-95, -.7, 1.15))):
        c, s = math.cos(math.radians(a)), math.sin(math.radians(a)); u = np.linspace(0, 1, 30); X = np.stack([top[0] + c * l * u, np.full(30, top[1] - .25 + .35 * (d > 0) * 1.0 - .15 * d) + s * .25 * u, top[2] + .30 * max(d, -.1) * u + .55 * u * (1 - u) * 1.6 - .85 * u ** 2.2 * (1.0 if d < .7 else .55)], -1)
        for sg in (-1, 1):
            for j in range(2, 28, 2):
                q = u[j]; dd = unit(X[min(29, j + 1)] - X[j - 1]); w = np.cross(dd, [0, -1., .1]); w = unit(w) * sg; ln = .46 * math.sin(math.pi * (.18 + .78 * q)) ** .8; tip = X[j] + (w * .80 + dd * .75 + np.array([0, -.08, -.20])) * ln; leafy(H, X[j] - dd * .02, tip, .085, ('#3FB93A', '#63D043', '#2FA244')[(j // 2 + i) % 3], (0, -.8, .5), .06)
        v, f = tube(X, .040 * (1 - .6 * u), 10); mesh('rib', v, f, '#9BE04C', .4)
    H.mesh('fronds') if hasattr(H, 'mesh') else H.done('fronds')
    for x, y, z in ((-.16, -.30, -.10), (.15, -.32, -.14), (0, -.36, -.26)): ball((top[0] + x, top[1] + y, top[2] + z), .165, '#A5643A', 'nut', 40, .4)
    drift(bank(.55, .45, .16, True, 2), PALE, seed=3, step=.03)


def parasol(a=R, b=W):
    """A striped umbrella stuck in the sand, leaning a little, a towel and a ball under it."""
    with moved(at=(0, 0, 0), rot=(6, 9, 0)):
        v, f = tube(np.array([[0, 0, -.1], [0, 0, 2.6]]), .05, 16); mesh('stick', v, f, W, .8); n = 8; th = np.linspace(0, 2 * np.pi, 480, endpoint=False); u = np.linspace(.001, 1, 70)[:, None]; seam = np.abs(np.cos(th * n / 2)) ; rr = 1.45 * np.sin(u * 1.42) / math.sin(1.42); zz = 2.62 - .95 * (1 - np.cos(u * 1.42)) / (1 - math.cos(1.42)) - (.10 * (1 - np.abs(np.sin(th * n / 2)) ** .7) * -1 + .10) * u ** 3; rr = rr * (1 - .045 * (np.abs(np.sin(th * n / 2)) ** 1.0) * u); P = np.stack([rr * np.sin(th), -rr * np.cos(th), zz * np.ones_like(th)], -1); s = (np.floor((th + np.pi / n) / (2 * np.pi / n)).astype(int) % n) % 2; C = np.where(s[:, None], rgb(b), rgb(a)); C = np.broadcast_to(C, (70, 480, 3)); mesh('canopy', P.reshape(-1, 3), grid(480, 70)[:, ::-1], C.reshape(-1, 3), .5); mesh('under', (P - [0, 0, .03]).reshape(-1, 3), grid(480, 70), ladder(C, .3 * np.ones((70, 480))).reshape(-1, 3), .1); ball((0, 0, 2.68), .09, Y, 'tip', 32, 1)
    H = np.linspace(0, 1, 90); box((.55, -.85, .05), (1.75, .95, .09), .04, lambda V_: np.where((np.floor((V_[:, 0] + 5) / .25).astype(int) % 2)[:, None], rgb(W), rgb(T)), 'towel', (0, 0, -8), gloss=.1)
    beach_ball((-.72, -.80, .36), .36); drift([(0, 0, 0, .34, .26, .15)], PALE, seed=3, step=.03)


def beach_ball(c, r):
    cols = [rgb(q) for q in (R, W, Y, W, B, W)]
    def col(D): D = turn(D, 25, 35, 0); a = np.floor(((np.arctan2(D[:, 1], D[:, 0]) / (2 * np.pi)) % 1) * 6).astype(int) % 6; q = np.array(cols)[a]; q[np.abs(D[:, 2]) > .93] = rgb(W); return q
    ball(c, r, col, 'ballon', 160, .95)


def stall(a=PK, b=W):
    """A little festival stand: two posts, a counter of boards, a striped awning with a scalloped edge, a string of lamps."""
    for x in (-1.12, 1.12):
        for y in (-.45, .45): v, f = tube(np.array([[x, y, 0], [x, y, 2.0]]), .075, 16); mesh('post', v, f, tint('#F0B25C', np.full(len(v), .5)), .3)
    for i in range(3): board((0, -.52, .22 + .27 * i), (2.32, .10, .25), .045, ('#F6BE6C', '#EDAE58', '#F6BE6C')[i], seed=i)
    box((0, -.45, .98), (2.62, .55, .13), .06, '#FFE3B0', 'counter', gloss=.4)
    n, m = 320, 60; x = np.linspace(-1.42, 1.42, n); u = np.linspace(0, 1, m)[:, None]; s = np.floor((x + 1.42) / (2.84 / 8)).clip(0, 7).astype(int); C = np.where((s % 2)[:, None], rgb(b), rgb(a)); ph = ((x + 1.42) / (2.84 / 8)) % 1; puff = np.sqrt(np.clip(1 - (2 * ph - 1) ** 2, 0, 1)); Yy = .55 - 1.55 * u; Zz = 2.62 - .62 * u ** 1.25 + .07 * puff * np.ones_like(u); P = np.stack([np.broadcast_to(x, (m, n)), np.broadcast_to(Yy, (m, n)), Zz], -1); mesh('awning', P.reshape(-1, 3), grid(n, m, wrap=False), np.broadcast_to(C, (m, n, 3)).reshape(-1, 3), .35); mesh('awning.in', (P - [0, 0, .04]).reshape(-1, 3), grid(n, m, wrap=False)[:, ::-1], ladder(np.broadcast_to(C, (m, n, 3)), np.full((m, n), .3)).reshape(-1, 3), .1)
    w = np.linspace(0, 1, 24)[:, None]; drop = .10 + .20 * puff; P = np.stack([np.broadcast_to(x, (24, n)), np.broadcast_to(-1.0 - .03 * np.sin(w * 3), (24, n)) - .05 * puff, 2.0 + .07 * puff - w * drop], -1); mesh('edge', P.reshape(-1, 3), grid(n, 24, wrap=False), np.broadcast_to(C, (24, n, 3)).reshape(-1, 3), .35); mesh('edge.in', (P + [0, .03, 0]).reshape(-1, 3), grid(n, 24, wrap=False)[:, ::-1], np.broadcast_to(C, (24, n, 3)).reshape(-1, 3), .2)
    for i, (xx, c) in enumerate(((-.75, O), (-.30, Y), (.18, PK), (.66, G))): lathe([(.001, 0), (.13, 0), (.15, .08), (.17, .30), (.15, .30), (.001, .28)], W, 'cup', 60, .9)[0:0] if False else place([lathe([(.001, 0), (.12, 0), (.14, .06), (.165, .30), (.13, .31), (.001, .29)], c, 'cup', 60, .9), ball((0, 0, .40), .15, (W, PK, '#FFF0D2', W)[i], 'scoop', 40, .5)], (xx, -.50, 1.05))
    drift(bank(1.45, .60, .14, True, 4), PALE, seed=9, step=.035)


def lamp(h=1.75):
    """A post of the string of lamps beside the boards."""
    v, f = tube(np.array([[0, 0, 0], [0, 0, h]]), .055, 14); mesh('post', v, f, grain('#EBA95A', v[:, 2], np.arctan2(v[:, 1], v[:, 0]), 3, 5), .25); ball((0, 0, h + .05), .10, Y, 'knob', 32, 1); drift([(0, 0, 0, .22, .18, .11)], PALE, seed=3, step=.02)


def surf(a=T, b=Y):
    a_ = np.linspace(0, 2 * np.pi, 120, endpoint=False); Q = np.stack([.42 * np.sin(a_) * (1 - .16 * np.cos(a_)), 1.15 * np.cos(a_) + 1.12], -1)
    def col(V_): C = np.broadcast_to(rgb(a), (len(V_), 3)).copy(); C[np.abs(V_[:, 0]) < .075] = rgb(W); C[(V_[:, 2] > 1.55) & (V_[:, 2] < 1.75)] = rgb(b); C[(V_[:, 2] > .55) & (V_[:, 2] < .75)] = rgb(b); return C
    with moved(at=(0, 0, 0), rot=(-8, 10, 12)): cutout(Q, .13, .06, col, .02, 'board', .9)
    starfish((.02, -.36, .16), .26, R, spin=12); scallop((-.48, -.26, .17), .22, PK, (-.2, -1, .6)); drift(bank(.55, .34, .20, True, 4), PALE, seed=4, step=.03)


def great():
    """The finale: the great sand castle, its gate, towers, flags, shells, a ring of pale sand."""
    drift(bank(3.9, 2.3, .34, True, 7) + bank(3.9, 2.3, .34, False, 8) + [(0, 0, 0, 3.8, 2.2, .34)], PALE, seed=5, step=.06, k=.3)
    tower(0, .9, 1.45, 1.15, 3.7, 1, 11, .30); tower(0, .9, .80, .62, 1.35, 9, 8, .24, 3.85)
    for sg in (-1, 1): tower(sg * 1.95, .35, .92, .72, 2.35, 3 + sg, 8, .25); tower(sg * 3.0, -.45, .70, .54, 1.35, 6 + sg, 7, .20)
    V_, F = brick((3.3, .8, 1.55), .12, 5, 60); mesh('wall', V_ + [0, -.55, .85], F, sandy(V_, SAND, 2), .05); H = Heap(.05)
    for i in range(6): V_, F = brick((.36, .8, .26), .06, 4, 6); P = V_ + [-1.38 + .55 * i, -.55, 1.72]; H.add(P, F, sandy(P, SAND, i), .05)
    H.mesh('t') if hasattr(H, 'mesh') else H.done('t')
    arch_dark(0, -.98, 1.12, 1.35, .10, back='#FFD35A'); 
    for sg in (-1, 1): arch_dark(sg * 1.95, -.50, .30, .50, 1.45); arch_dark(sg * 3.0, -1.10, .24, .38, .72); arch_dark(sg * .45, -.42, .28, .52, 2.55)
    scallop((0, -1.12, 1.72), .42, PK, (0, -1, .15)); arch_dark(0, .16, .26, .44, 4.3)
    for i, a in enumerate(np.linspace(-1.35, 1.35, 13)):
        x, y = 3.9 * math.sin(a), -2.2 * math.cos(a) - .05
        if abs(x) < .8: continue
        (starfish((x, y, .30), .32, (O, R, PK)[i % 3], spin=i * 19) if i % 3 == 0 else scallop((x, y, .34), .34, (PK, '#FFE0B8', T)[i % 3], (x * .1, -1, .7), i * 13 % 40 - 20) if i % 3 == 1 else pebble((x, y, .24), (.30, .25, .20), seed=i))
    flag(0, .9, 5.6, R, 1.35, 2.6); flag(-1.95, .35, 2.75, Y, .95, 1.8); flag(1.95, .35, 2.75, B, .95, 1.8); flag(-3.0, -.45, 1.70, T, .75, 1.4); flag(3.0, -.45, 1.70, PK, .75, 1.4)


PROPS = {**{f'pail-{k}': prop(lambda k=k: pail(k), 200, 1.4) for k in PAILS}, **{f'castle-{k}': prop(lambda k=k: castle(k), 270, 1.4) for k in PAILS},
         'pad': prop(pad, 400, line=0, contrast=1.2), 'palm': prop(palm, 380), 'parasol': prop(parasol, 330), 'parasol-b': prop(lambda: parasol(B, Y), 330), 'stall': prop(stall, 330), 'stall-b': prop(lambda: stall(B, W), 330), 'lamp': prop(lamp, 190, line=1.6), 'surf': prop(surf, 250), 'great': prop(great, 860)}
