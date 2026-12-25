"""Egg Trail's eggs: nine painted ones and the golden one, plump raised patterns under a gold hoop with a flower clasp, whole and cracked open.
Toys of `tools/artkit/toy.py`. An egg is 2 units high, its middle at 0; `v` runs from -1 at its foot to 1 at its top, `th` round it from its front."""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'artkit'))
from toy import *

WIDE, SLIM = .765, .20
def girth(v): return WIDE * np.sqrt(np.clip(1 - v * v, 0, 1)) * (1 - SLIM * v)

W, Y, O, P, R, B, T, G, V, C = '#FFFFFF', '#FFD93B', '#FF8A2B', '#FF7DB2', '#F2456B', '#2FA2F3', '#35CFC6', '#6CCB3A', '#9A62EA', '#FFF1DC'
# (shell, [what is raised on it: kind, colour, half width, height above the hoop's middle, how many round it, first one's turn (degrees)])
EGGS = [
    ('#FF77AE', [('disc', W, .145, .45, 5, 20), ('disc', Y, .065, .80, 4, 45), ('disc', Y, .06, .20, 9, 12), ('disc', W, .17, -.50, 6, 0), ('disc', Y, .06, -.24, 9, 30)]),
    ('#2C9FF2', [('star', Y, .205, .43, 5, 14), ('disc', W, .055, .78, 4, 50), ('disc', W, .055, .22, 9, -16), ('star', Y, .23, -.52, 6, 30), ('disc', W, .055, -.25, 9, 8)]),
    ('#FFCF2B', [('zig', O, .062, .52, 9, 0), ('zig', W, .045, .30, 9, 0), ('disc', R, .07, .82, 4, 30), ('zig', O, .062, -.46, 9, 0), ('zig', W, .045, -.68, 9, 0)]),
    ('#9660E8', [('wave', W, .055, .56, 7, 0), ('disc', '#FF9CCB', .095, .30, 8, 22), ('disc', Y, .065, .83, 4, 0), ('wave', W, .055, -.32, 7, 0), ('disc', '#FF9CCB', .115, -.60, 7, 0)]),
    ('#5DC63B', [('rose', W, .20, .42, 5, -18), ('disc', Y, .06, .79, 4, 30), ('disc', Y, .055, .21, 9, 4), ('rose', W, .23, -.52, 6, 12), ('disc', Y, .055, -.25, 9, 20)]),
    ('#FF8B34', [('ring', W, .155, .44, 5, 10), ('disc', Y, .06, .79, 4, 45), ('disc', C, .055, .21, 9, 26), ('ring', W, .18, -.50, 6, 25), ('disc', Y, .055, -.25, 9, 0)]),
    ('#27C6C0', [('zig', P, .06, .54, 8, 0), ('disc', W, .07, .33, 8, 22), ('disc', Y, .07, .82, 4, 0), ('zig', P, .06, -.40, 8, 0), ('disc', W, .08, -.66, 8, 22)]),
    ('#FFF3E2', [('rose', '#FF6B8E', .20, .42, 5, 12), ('disc', '#FFB43A', .055, .77, 4, 45), ('disc', '#FFB43A', .055, .21, 9, 30), ('rose', '#FF6B8E', .23, -.52, 6, 30), ('disc', '#FFB43A', .055, -.25, 9, 8)]),
    ('#4C6CF0', [('wave', Y, .05, .30, 8, 0), ('star', W, .15, .56, 5, -16), ('disc', P, .06, .83, 4, 20), ('wave', Y, .05, -.32, 8, 0), ('star', W, .18, -.60, 6, 5)]),
]
GOLD = ('#FFC42B', [('rose', W, .19, .40, 5, -20), ('disc', '#FF5E93', .062, .20, 9, 4), ('disc', W, .05, .70, 6, 10), ('rose', W, .22, -.52, 6, 12), ('disc', '#FF5E93', .062, -.26, 9, 20)])


def crack(th, seed, at=.235, deep=.085, teeth=13):
    """The broken edge's height round the egg: teeth of uneven size."""
    r = np.random.default_rng(seed); x = np.linspace(-np.pi, np.pi, 2 * teeth + 1); x[1:-1] += r.uniform(-.055, .055, 2 * teeth - 1); y = at + np.where(np.arange(2 * teeth + 1) % 2, deep, -deep) * r.uniform(.6, 1.15, 2 * teeth + 1); y[-1] = y[0]; return np.interp((th + np.pi) % (2 * np.pi) - np.pi, x, y)


def egg(design, part='whole', seed=3, hoop='#FFC22C', nu=560, nv=300, clasp=True):
    """The egg's objects: `whole`, `low` (the shell under the crack with its inside), `front` (that shell's near wall alone) or `cap`."""
    shell, marks = design; th = np.linspace(0, 2 * np.pi, nu, endpoint=False); s = (1 - np.cos(np.linspace(0, np.pi, nv))) / 2 if part == 'whole' else np.linspace(0, 1, nv) ** (1.0)
    z = crack(th, seed)[None]; lo, hi = -.9999, .9999; s = s[:, None]
    VV = np.broadcast_to(lo + (hi - lo) * s, (nv, nu)) if part == 'whole' else lo + (z - lo) * np.sin(s * np.pi / 2) ** 1.0 if part in ('low', 'front') else hi - (hi - z) * np.sin(s[::-1] * np.pi / 2)
    Th = np.broadcast_to(th, (nv, nu)); r = girth(VV); dv = 1e-3; dr = (girth(np.clip(VV + dv, -1, 1)) - girth(np.clip(VV - dv, -1, 1))) / (2 * dv); N = np.stack([np.sin(Th), -np.cos(Th), -dr], -1); N /= np.linalg.norm(N, axis=-1, keepdims=True); P0 = np.stack([r * np.sin(Th), -r * np.cos(Th), VV], -1)
    col = np.broadcast_to(rgb(shell), (nv, nu, 3)).copy(); H = np.zeros((nv, nu)); aa = .010
    def lay(d, c, h, w):
        k = np.clip(-d / w, 0, 1); np.maximum(H, h * np.sqrt(1 - (1 - k) ** 2), out=H); m = np.clip(.5 - (d + .004) / aa, 0, 1)[..., None]; col[:] = col * (1 - m) + rgb(c) * m
    for kind, c, w, z0, count, first in marks:
        z0 = z0 * (1.0 if z0 > 0 else 1.0)
        if kind in ('zig', 'wave'):
            q = (Th * count / (2 * np.pi)) % 1; y = (4 * np.abs(q - .5) - 1) * .085 if kind == 'zig' else np.sin(q * 2 * np.pi) * .06; lay((np.abs(VV - z0 - y) - w) * .8, c, .038, w * .9); continue
        for i in range(count):
            t0 = 2 * np.pi * i / count + math.radians(first); dt = (Th - t0 + np.pi) % (2 * np.pi) - np.pi; near = np.abs(dt) < 1.0; x = dt * (girth(z0) * .72 + r * .28); y = (VV - z0) * 1.0
            if kind == 'disc': d = disc(x, y, w)
            elif kind == 'star': d = star(x, y, w)
            elif kind == 'heart': d = heart(x, y, w)
            elif kind == 'rose': d = rosette(x, y, w)
            else: d = np.abs(disc(x, y, w * .72)) - w * .28
            d = np.where(near, d, 9.); lay(d, c, .034 if w > .08 else .026, w * .42 if w > .08 else w * .8)
            if kind == 'rose': lay(np.where(near, disc(x, y, w * .30), 9.), Y, .058, w * .26)
            if kind == 'ring': lay(np.where(near, disc(x, y, w * .22), 9.), Y, .04, w * .2)
    d = np.abs(VV + .02) - .100; k = np.clip(-d / .075, 0, 1); H = np.maximum(H, np.where(d < 0, .085 * np.sqrt(1 - (1 - k) ** 2), 0)); m = np.clip(.5 - d / .008, 0, 1); col = col * (1 - m[..., None]) + rgb(hoop) * m[..., None]
    if part != 'whole':
        # the shell's own edge: paper white, seen on the break
        e = np.clip(1 - np.abs(VV - z) / .030, 0, 1); e = np.clip(e * 3, 0, 1)[..., None]; col = col * (1 - e) + rgb('#FFF8EA') * e
    out = [(P0 + N * H[..., None], col, m * .85, 1.0)]; F = grid(nu, nv); parts = []
    keep = np.ones(nu, bool) if part != 'front' else np.cos(th) > -.06; f = F[keep[F[:, 0] % nu] & keep[F[:, 1] % nu]]
    parts.append(mesh('egg.' + part, out[0][0].reshape(-1, 3), f, col.reshape(-1, 3), 1.0, metal=(m * .85).ravel()))
    if part != 'whole':
        In = P0 - N * .055; lip = np.vstack([out[0][0][-1] if part != 'cap' else out[0][0][0], In[-1] if part != 'cap' else In[0]]); fl = grid(nu, 2); fl = fl[keep[fl[:, 0] % nu] & keep[fl[:, 1] % nu]]
        parts.append(mesh('egg.lip', lip.reshape(-1, 3), fl, '#FFF8EA', .2))
        if part != 'front': glow = np.clip((VV - VV.min()) / (np.ptp(VV) + 1e-6), 0, 1)[..., None]; parts.append(mesh('egg.inside', In.reshape(-1, 3), F[:, ::-1], (rgb('#FFE3A6') * glow + rgb('#F5A83C') * (1 - glow)).reshape(-1, 3), .15))
    if clasp and part != 'cap':
        y = -(girth(-.02) + .085); parts.append(lathe([(.001, -.05), (.17, -.05), (.215, -.02), (.215, .02), (.17, .055), (.12, .045), (.001, .045)], hoop, 'clasp', 64, metal=.85)); parts[-1].rotation_euler = (math.pi / 2, 0, 0); parts[-1].location = (0, y, -.02); parts += bloom((0, y - .06, -.02), .165, '#FF5E97' if shell != '#FF77AE' else '#7E5BE0', face=(0, -1, .12), plump=.5)
    return parts


def crown(z=.86, r=.40):
    """The golden egg's crown: a band, five points with balls, a ruby at its front."""
    out = []; th = np.linspace(0, 2 * np.pi, 400, endpoint=False); s = np.linspace(0, 1, 40)[:, None]; top = .20 + .22 * np.abs(np.cos(th * 2.5)) ** 1.3; rr = r * (1 + .30 * s * top / .4); Z = z + s * top; V = np.stack([rr * np.sin(th), -rr * np.cos(th), Z], -1); I = np.stack([(rr - .045) * np.sin(th), -(rr - .045) * np.cos(th), Z], -1); g = '#FFC22C'
    out.append(mesh('crown', V.reshape(-1, 3), grid(400, 40), g, 1, metal=.85)); out.append(mesh('crown.in', I.reshape(-1, 3), grid(400, 40)[:, ::-1], '#E08A12', .6, metal=.5)); out.append(mesh('crown.lip', np.vstack([V[-1], I[-1]]), grid(400, 2), '#FFE07A', 1, metal=.7))
    out.append(lathe([(r - .06, z - .06), (r + .05, z - .05), (r + .075, z), (r + .05, z + .06), (r - .02, z + .07)], g, 'crown.band', 120, metal=.85))
    for i in range(5):
        a = 2 * math.pi * i / 5; q = r * 1.33; out.append(ball((q * math.sin(a), -q * math.cos(a), z + .47), .082, '#FFD24A', 'crown.ball', 32, 1, .8))
    out.append(ball((0, -(r + .075), z + .15), (.10, .06, .12), '#F0234F', 'ruby', 32, 1.2)); return out


if __name__ == '__main__':
    import time; t0 = time.time(); out = sys.argv[1]; which = sys.argv[2]
    if which == 'row':
        k = int(sys.argv[3]); stage(870, 330, 140)
        for i in range(3):
            for o in egg(EGGS[k * 3 + i]): o.location.x += (i - 1) * 2.05
        save(render(), f'{out}/row{k}.png')
    if which == 'gold':
        stage(430, 470, 160, cz=.28); egg(GOLD, hoop='#FF6FA4'); crown(); save(render(), f'{out}/gold.png')
        stage(430, 470, 160, cz=.28); egg(GOLD, 'low', hoop='#FF6FA4'); save(render(), f'{out}/goldlow.png')
    if which == 'open':
        stage(870, 330, 140)
        for x, part in ((-1, 'low'), (0, 'front'), (1, 'cap')):
            for o in egg(EGGS[1], part): o.location.x += x * 2.05
        save(render(), f'{out}/open.png')
    print(which, sys.argv[3:] , round(time.time() - t0, 1))
