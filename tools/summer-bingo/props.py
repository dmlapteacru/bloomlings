"""Summer Bingo's own toys: what lies among the coins of its chests, and the summer's profile frame (`sheet.py` packs them)."""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'artkit'))
from beach import *

TALL = 1 / math.cos(math.radians(16))      # a frame hangs upright: what the camera's look from above takes off its height, given back


def rounded_square(half, corner, n=60):
    """A square with round corners in the x-z plane, `half` its half side: a line that closes, from the middle of its foot."""
    a = np.linspace(0, np.pi / 2, n); k = half - corner; Q = []
    for cx, cz, a0 in ((k, -k, -np.pi / 2), (k, k, 0), (-k, k, np.pi / 2), (-k, -k, np.pi)): Q += [(cx + corner * math.cos(a0 + q), cz + corner * math.sin(a0 + q)) for q in a]
    Q = np.array([(0, -half)] + Q); L = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(np.vstack([Q, Q[:1]]), axis=0), axis=1))]); q = np.linspace(0, L[-1], 2600, endpoint=False); Q = np.vstack([Q, Q[:1]]); X, Z = (np.interp(q, L, Q[:, i]) for i in (0, 1)); return np.stack([X, np.zeros_like(X), Z * TALL], -1), L[-1]


def lay(half, corner, r, turns=68, cols=('#F6F9FF', '#48B4F4')):
    """A ship's rope of four strands, white and blue in turn, laid round a square without an end."""
    P, L = rounded_square(half, corner); n, m = 150, len(P); V, F = tube(P, r, n, closed=True); W = V.reshape(m, n, 3); a = np.linspace(0, 2 * np.pi, n, endpoint=False)[None] + (np.arange(m) / m * 2 * np.pi * turns / 4)[:, None]; s = np.abs(np.cos(2 * a)); W[:] = P[:, None] + (W - P[:, None]) * (.80 + .26 * s ** .8)[..., None]
    k = np.clip(.5 + 6 * np.cos(2 * a), 0, 1)[..., None]; c = rgb(cols[0]) * (1 - k) + rgb(cols[1]) * k; C = ladder(c, .26 + .44 * s ** .7).reshape(-1, 3); return mesh('rope', V, F, C, .25)


def gilt(half, corner, r): P, _ = rounded_square(half, corner); v, f = tube(P, r, 16, closed=True); return mesh('gilt', v, f, '#FFD23E', .9, metal=.35)


def summer_frame():
    """The profile frame: a white and blue rope between two gold hoops, hibiscus and palm at the upper left, ball, star and shell at the lower right."""
    lay(1.57, .46, .135); gilt(1.57 - .150, .34, .034); gilt(1.57 + .150, .58, .034); q, z = 1.50, 1.50 * TALL; green = ('#6BC734', '#4DB63A', '#8AD63F')
    for i, (dx, dz) in enumerate(((-.50, .10), (-.36, .44), (.02, .52), (.50, .30), (-.44, -.34))): frond((-q, -.10, z), (-q + dx, -.22, z + dz), .15, green[i % 3], face=(0, -1, .25), bend=.10)
    bloom((-q + .02, -.30, z + .02), .33, '#FF6FA6', '#FFE24D', 5, (0, -1, .10), spin=12); bloom((-q + .40, -.26, z - .04), .20, '#FFFFFF', '#FFC02E', 5, (.1, -1, .10), spin=30); bloom((-q - .03, -.26, z - .42), .18, '#FFE24D', '#FF9A3B', 5, (0, -1, .10))
    for i, (dx, dz) in enumerate(((.42, .30), (.46, -.12), (-.62, -.24), (-.80, .06))): frond((q, -.08, -z), (q + dx, -.20, -z + dz), .14, green[i % 3], face=(0, -1, .25), bend=.10)
    beach_ball((q + .02, -.34, -z + .16), .33, (20, 160, 150)); starfish((q - .43, -.36, -z - .02), .27, O, upright=True, spin=14); scallop((q - .14, -.74, -z - .10), .23, PK, spin=-10)
    for sx, sz, col, lean in ((1, 1, '#FF9A3B', 1), (-1, -1, '#FF6FA6', -1)):
        x, y = sx * (q - .02), sz * (z - .02)
        for i, (dx, dz) in enumerate(((.34 * lean, .10 * lean), (.14 * lean, .36 * lean))): frond((x, -.10, y), (x + dx, -.20, y + dz), .11, green[i], face=(0, -1, .25), bend=.10)
        bloom((x, -.26, y), .20, col, '#FFE24D', 5, (0, -1, .10), spin=8)


PROPS = {
    'shell': dict(build=lambda: scallop((0, 0, .5), .5, PK), ppu=170),
    'starfish': dict(build=lambda: starfish((0, 0, .5), .5, O, upright=True, spin=8), ppu=170),
    'ball': dict(build=lambda: beach_ball((0, 0, .5), .5), ppu=170),
    'frame': dict(build=summer_frame, ppu=300, line=2.4),
}
