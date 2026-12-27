"""Egg Trail's nest: straw wound round a bowl, its far side and its near side apart, so an egg stands in it."""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'artkit'))
from toy import *

STRAW = ['#F5C85A', '#E9AE3E', '#FFDE86', '#D9942E', '#F0BC4C']


def straws(front, n=170, seed=5, R=1.02):
    """Straws laid round a bowl whose rim is `R` wide: those nearer than its middle, or those beyond it."""
    r = np.random.default_rng(seed); V, F, C, k = [], [], [], 0
    for i in range(n * 3):
        a = r.uniform(-np.pi / 2, np.pi / 2) if front else r.uniform(np.pi / 2, 3 * np.pi / 2); u = r.random() ** .8; L = r.uniform(.45, .95); t = np.linspace(-.5, .5, 9) * L; slope = r.normal(0, .20); hump = r.uniform(-.05, .09)
        th = a + t / R; q = np.clip(u + slope * t / L * 1.6, 0, 1.08); rad = R * (.62 + .46 * np.sin(q * np.pi / 2)) + r.uniform(-.03, .05) + hump * (1 - (2 * t / L) ** 2); z = -.98 + .66 * q ** 1.15 + r.uniform(-.02, .03); P = np.stack([rad * np.sin(th), -rad * np.cos(th), z], -1)
        if front and P[:, 1].max() > .10 or not front and P[:, 1].min() < -.10: continue
        v, f = tube(P, r.uniform(.026, .040) * (1 - .55 * np.abs(2 * t / L) ** 3), 7); V.append(v); F += [g + k for g in f]; k += len(v); C.append(ladder(np.broadcast_to(rgb(STRAW[r.integers(5)]), (len(v), 3)), .50 + .20 * u + r.uniform(-.10, .12)))
    # quads and triangles apart
    q = np.vstack([f for f in F if f.shape[1] == 4]); tr = np.vstack([f for f in F if f.shape[1] == 3]); mesh('straw', np.vstack(V), [q, tr], np.vstack(C), .25)
    g = np.linspace(-np.pi / 2, np.pi / 2, 60) + (0 if front else np.pi); s = np.linspace(0, 1, 20)[:, None]; rad = R * (.55 + .44 * np.sin(s * np.pi / 2)); mesh('bowl', np.stack([np.broadcast_to(rad * np.sin(g), (20, 60)), np.broadcast_to(-rad * np.cos(g), (20, 60)), np.broadcast_to(-1.0 + .60 * s ** 1.15, (20, 60))], -1).reshape(-1, 3), grid(60, 20, wrap=False), '#B9761F', .1)


def near(R=1.02):
    straws(True, R=R)
    for x, y, z, R, c, s in ((-.86, -.66, -.66, .20, '#FFFFFF', 10), (-.60, -.86, -.82, .14, '#FF7DB2', 40), (.84, -.70, -.68, .19, '#FF7DB2', 0), (.58, -.88, -.84, .13, '#FFFFFF', 25)): bloom((x, y, z), R, c, spin=s, face=(x * .5, -.8, .55))
    for x, y, tx, tz in ((-.80, -.62, -1.30, -.62), (-.78, -.66, -1.16, -.92), (.80, -.64, 1.28, -.66), (.76, -.70, 1.14, -.94)): leaf((x, y, -.80), (tx, y - .12, tz), .15, '#5FBF2E')


LOOK = 'gouache'       # painted by tools/artkit/gouache.py (the owner's word of 2026-12-27)
PROPS = {'nest': dict(parts={'back': lambda: straws(False), 'front': near}, ppu=130)}
