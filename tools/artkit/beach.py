"""Things of the beach, for any summer screen: what a bucket makes of sand, what lies on it. Drawn for the four summer drafts of 2026-12-26 (`examples/summer/`) and used by
Summer Bingo (`tools/summer-bingo/`).

    sand        tower (made in a bucket, its battlements round the top), arch_dark (a doorway pressed into sand), sandy (sand's uneven tone), SAND WET PALE
    on it       scallop, starfish, beach_ball, flag (a pennant on its pole)

Sand to stand things on is `garden.drift(garden.bank(...), PALE)`: no outline (`line=0, contrast=1.2`)."""
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from buildings import *
W, Y, O, PK, R, B, T, G, V = '#F6F9FF', '#FFE24D', '#FF9A3B', '#FF7DB2', '#FF4F5E', '#2FA2F3', '#35CFC6', '#6CCB3A', '#9A62EA'
SAND, WET, PALE = '#FFC866', '#F2AC4C', '#FFE9BC'


def sandy(V, base=SAND, seed=1): return tone(base, .02 + .05 * cloud(V * 1.0, seed, 6.) + .05 * cloud(V, seed + 4, 1.6))
def tower(x, y, r0, r1, h, seed=1, teeth=7, tall=.17, z0=0.0, base=SAND):
    """A sand tower with its battlements: made in a bucket, a band round its top."""
    g = [turned([(.001, z0), (r0 * 1.04, z0), (r0, z0 + .06), ((r0 * 2 + r1) / 3, z0 + h * .35), ((r0 + 2 * r1) / 3, z0 + h * .68), (r1, z0 + h - .10), (r1 * 1.02, z0 + h - .05), (r1 * 1.14, z0 + h), (r1 * 1.16, z0 + h + .08), (r1 * 1.12, z0 + h + .12), (r1 * .80, z0 + h + .12), (.001, z0 + h + .10)], lambda V: sandy(V, base, seed), 'tower', 150, 8, .05)]
    H = Heap(.05); w = 2 * np.pi / teeth
    for i in range(teeth):
        VV, F = brick((w * r1 * 1.12 * .62, r1 * .30, tall), .045, 4, 6); a = i * w + .15 + VV[:, 0] / (r1 * 1.0); q = r1 * .98 - VV[:, 1]; P = np.column_stack([q * np.sin(a), -q * np.cos(a), z0 + h + .10 + tall / 2 + VV[:, 2]]); H.add(P, F, sandy(P, base, seed + i), .05)
    g.append(H.done('teeth')); return place(g, (x, y, 0))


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


def beach_ball(c, r, spin=(25, 35, 0)):
    cols = [rgb(q) for q in (R, W, Y, W, B, W)]
    def col(D): D = turn(D, *spin); a = np.floor(((np.arctan2(D[:, 1], D[:, 0]) / (2 * np.pi)) % 1) * 6).astype(int) % 6; q = np.array(cols)[a]; q[np.abs(D[:, 2]) > .93] = rgb(W); return q
    ball(c, r, col, 'ballon', 160, .95)
