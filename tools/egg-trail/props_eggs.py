"""Egg Trail's eggs for the game (see eggs.py): each whole, its lower shell, that shell's near wall alone (what flies out rises between the two),
the top at rest beside the nest and ten moments of its flight; the golden one larger, with its crown and two wings."""
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'artkit'))
from toy import *
import eggs

MOMENTS = 10
# how the top is turned at the end of its flight: about the way we look (degrees, minus to the left), then its mouth toward us
REST, GOLD_REST = (-118, -40), (205, -30)
CAP = .60          # the height the top turns about


def _place(objs, k, rest):
    """The top turned by the share `k` of its whole turn, about its own middle, which stays at the origin."""
    import bpy, mathutils
    a = mathutils.Euler((0, math.radians(rest[0] * k), 0)).to_matrix(); b = mathutils.Euler((0, 0, math.radians(rest[1] * k))).to_matrix(); m = b @ a
    for o in objs: o.matrix_world = m.to_4x4() @ mathutils.Matrix.Translation((0, 0, -CAP)) @ o.matrix_world


def top(design, k, rest, crowned=False, hoop='#FFC22C', fine=1.0):
    def build():
        o = eggs.egg(design, 'cap', hoop=hoop, nu=int(420 * fine), nv=int(200 * fine)); o += eggs.crown() if crowned else []
        import bpy; bpy.context.view_layer.update(); _place(o, k, rest)
    return build


def quill(root, turn_, L, w, tone, y):
    """One feather from `root`: widest near its root, drawn out to a point that curves up, a rib along it, its two sides folded a little down."""
    n, m = 60, 25; t = np.linspace(0, 1, n); q = np.linspace(-1, 1, m); th = math.radians(turn_) + math.radians(34) * t; cx = -np.cumsum(np.cos(th)) * L / n; cz = np.cumsum(np.sin(th)) * L / n; W = w * np.minimum(1, t * 5 + .30) * (1 - np.clip((t - .30) / .70, 0, 1) ** 2.1) ** .85 + .002
    nx, nz = np.sin(th), np.cos(th); X = cx[:, None] + nx[:, None] * q * W[:, None]; Z = cz[:, None] + nz[:, None] * q * W[:, None]; bulge = .075 * np.sqrt(np.clip(1 - q ** 2, 0, 1)) * np.minimum(1, W / w * 1.5)[:, None] + .022 * np.exp(-(q / .10) ** 2) * (1 - t[:, None]) ; V = []
    for sg in (-1, 1): V.append(np.stack([X, y + sg * bulge * (1 if sg < 0 else .4), Z], -1).reshape(-1, 3))
    barb = .5 + .5 * np.cos((t[:, None] * 9 - np.abs(q) * 1.6) * 2 * np.pi); base = np.where((t[:, None] > .80), 1, 0) * np.ones((1, m)); k = np.clip(tone - .10 * barb ** 6 * (np.abs(q) > .12) - .22 * (1 - t[:, None]) ** 3, 0, 1); c = ladder(np.broadcast_to(rgb('#FFF6E4'), (n, m, 3)), k); g = np.clip((t[:, None] - .74) / .10, 0, 1) * np.ones((1, m)); c = c * (1 - g[..., None]) + ladder(np.broadcast_to(rgb('#FFC52C'), (n, m, 3)), k) * g[..., None]
    F = grid(m, n, wrap=False); return mesh('quill', np.vstack(V) + np.asarray(root, float), [np.vstack([F, F[:, ::-1] + n * m])], np.vstack([c.reshape(-1, 3)] * 2), .55)


def wing(side):
    """A folded-out wing of three rows of feathers, white with gilded tips."""
    def build():
        for i, (z, a, L, w) in enumerate(((.10, 58, 1.42, .20), (.02, 40, 1.34, .20), (-.07, 22, 1.18, .19), (-.16, 5, .98, .175), (-.25, -12, .74, .15))): quill((0, 0, z), a, L, w, .64, .16 - .07 * i)
        for i, (z, a, L, w) in enumerate(((.06, 54, .82, .17), (-.03, 34, .76, .165), (-.12, 13, .64, .15), (-.21, -8, .48, .13))): quill((0, 0, z), a, L, w, .66, -.24 - .05 * i)
        ball((.05, -.30, -.10), (.17, .20, .27), '#FFF6E4', 'shoulder', 40, .6)
        if side > 0:
            import bpy
            for o in bpy.context.scene.objects:
                if o.type == 'MESH':
                    n = len(o.data.vertices); c = np.empty(n * 3, np.float32); o.data.vertices.foreach_get('co', c); c[::3] *= -1; o.data.vertices.foreach_set('co', c); o.data.flip_normals()
    return build


LOOK = 'gouache'       # painted by tools/artkit/gouache.py (the owner's word of 2026-12-27)
PROPS = {}
for i, d in enumerate(eggs.EGGS):
    PROPS[f'egg-{i + 1}'] = dict(parts={'': (lambda d=d: eggs.egg(d)), 'low': (lambda d=d: eggs.egg(d, 'low')), 'front': (lambda d=d: eggs.egg(d, 'front'))}, ppu=124)
    PROPS[f'fly-{i + 1}'] = dict(parts={str(j): top(d, j / (MOMENTS - 1), REST, fine=.6) for j in range(MOMENTS)}, ppu=70, line=1.6)
    PROPS[f'rest-{i + 1}'] = dict(build=top(d, 1, REST), ppu=124)
G = eggs.GOLD; H = '#FF6FA4'
PROPS['gold'] = dict(parts={'': lambda: (eggs.egg(G, hoop=H, nu=800, nv=440), eggs.crown()), 'low': lambda: eggs.egg(G, 'low', hoop=H, nu=800, nv=440), 'front': lambda: eggs.egg(G, 'front', hoop=H, nu=800, nv=440)}, ppu=260, line=3.6)
PROPS['gold-fly'] = dict(parts={str(j): top(G, j / (MOMENTS - 1), GOLD_REST, True, H) for j in range(MOMENTS)}, ppu=130, line=2.4)
PROPS['wing-left'] = dict(build=wing(-1), ppu=260, line=3.4)
PROPS['wing-right'] = dict(build=wing(1), ppu=260, line=3.4)
import props_nest
PROPS['gold-nest'] = dict(parts={'back': lambda: props_nest.straws(False, R=1.06), 'front': lambda: props_nest.near(1.06)}, ppu=260, line=3.4)
