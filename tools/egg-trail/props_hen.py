"""Egg Trail's hen: plump and white, stepping out with a big painted egg under her wing, smiling."""
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'artkit'))
from toy import *
import eggs

CREAM, WING, RED, BEAK, LEG = '#FFEFD8', '#FFFFFF', '#F0394B', '#FFAA22', '#FFA626'


def plume(root, tip, w, col=CREAM, point=0.0):
    """A plump feather from `root` to `tip`, round-ended, or drawn out to a point."""
    a, b = np.asarray(root, float), np.asarray(tip, float); t = np.linspace(0, 1, 30)[:, None]; up = np.array([0, 0, 1.]); P = a + (b - a) * t + up * .14 * np.linalg.norm(b - a) * np.sin(np.pi * t); r = w * np.sqrt(np.clip(1 - (np.clip((t[:, 0] - .62) / .385, 0, 1)) ** 2, 0, 1)) * (.55 + .45 * np.minimum(1, t[:, 0] * 2.4)) * (1 - point * np.clip((t[:, 0] - .35) / .65, 0, 1) ** 1.3) + .004; V, F = tube(P, r, 26); return mesh('plume', V, F, col, .5)


def feathered(c, r, rows, col=CREAM, name='down', seed=1):
    """A body with a scalloped down: short rows of soft bumps over an ellipsoid."""
    def warp(D):
        v = np.arcsin(np.clip(D[:, 2], -1, 1)) / (np.pi / 2); a = np.arctan2(D[:, 0], -D[:, 1]); k = np.zeros(len(D))
        for i in range(rows): z = -.62 + 1.1 * i / rows; n = 11; b = np.abs(np.sin((a + (i % 2) * np.pi / n / 1) * n / 2)); edge = z + .10 * b; k = np.maximum(k, .030 * np.clip((v - edge) / .03, 0, 1) * np.clip(1 - (v - edge) / .24, 0, 1))
        return 1 + k
    return ball(c, r, col, name, 150, .5, warp=warp)


def hen():
    # legs first: a long step to the right
    for x, y, fx, up in ((-.18, .12, -.42, .0), (.24, -.10, .56, .10)):
        V, F = tube(np.array([[x, y, .92], [(x + fx) / 2 + .02, y, .58], [fx, y, .16 + up]]), .075, 14); mesh('leg', V, F, LEG, .7)
        for dx, dy in ((.27, -.02), (.21, -.17), (.21, .13), (-.14, 0)): V, F = tube(np.array([[fx, y, .13 + up], [fx + dx * .6, y + dy * .6, .10 + up * (1 - .2)], [fx + dx, y + dy, .06 + up * .55]]), [.072, .070, .050], 12); mesh('toe', V, F, LEG, .7)
    feathered((0, 0, 1.36), (.88, .72, .72), 5)
    # tail
    for i, (dx, dz, w) in enumerate(((-.62, .82, .20), (-.80, .60, .21), (-.90, .34, .20), (-.84, .10, .17))): plume((-.52, .02 + .05 * i, 1.42), (-.62 + dx * .82, .05 * i, 1.42 + dz), w)
    # neck and head, a collar of down where they meet the body
    V, F = tube(np.array([[.34, -.02, 1.45], [.52, -.06, 1.86], [.55, -.08, 2.25]]), [.52, .41, .36], 60); mesh('neck', V, F, CREAM, .5); ball((.55, -.10, 2.36), (.415, .395, .40), CREAM, 'head', 60, .5)
    for i in range(11): a = -1.75 + i * .35; plume((.47 + .32 * math.sin(a), -.06 - .32 * math.cos(a), 1.90), (.44 + .56 * math.sin(a), -.06 - .54 * math.cos(a), 1.58), .105)
    # comb, wattles, beak
    for x, z, r in ((.33, 2.76, .135), (.52, 2.88, .165), (.72, 2.80, .135)): ball((x, -.08, z), (r, .10, r * 1.22), RED, 'comb', 36, 1)
    box((.53, -.08, 2.72), (.52, .17, .14), .07, RED, 'comb', gloss=1)
    for z, h, dx in ((2.36, .115, .34), (2.24, .07, .27)): V, F = tube(np.array([[.80, -.30, z], [.80 + dx * .6, -.42, z - .01], [.80 + dx, -.50, z - .05]]), [h * 1.35, h, .012], 24); mesh('beak', V, F, BEAK, .9)
    for x, y in ((.80, -.42), (.92, -.36)): ball((x, y, 2.06), (.075, .06, .125), RED, 'wattle', 28, 1)
    # smiling closed eyes, a blush
    for x, y, t in ((.42, -.455, -14), (.79, -.40, 34)):
        a = np.linspace(.12 * np.pi, .88 * np.pi, 16); r = .105; c = math.cos(math.radians(t)); s = math.sin(math.radians(t)); P = np.stack([x + r * np.cos(a) * c, y + r * np.cos(a) * s * .8 - .015, 2.44 + r * .85 * np.sin(a)], -1); V, F = tube(P, .026, 10); mesh('eye', V, F, '#3A2417', .3)
    ball((.40, -.455, 2.27), (.085, .03, .055), '#FFB0B8', 'blush', 24, .1, rot=(0, 0, -14))
    # the egg in front, her wing round it
    for o in eggs.egg(('#FF77AE', [('rose', '#FFFFFF', .27, .28, 4, -20), ('disc', '#FFFFFF', .085, .72, 4, 20), ('disc', '#FFFFFF', .085, .02, 7, 6), ('rose', '#FFFFFF', .27, -.42, 5, 14)]), clasp=False, hoop='#FF77AE', nu=300, nv=170): o.scale = (.60,) * 3; o.rotation_euler = (0, math.radians(14), 0); o.location = (.92, -.62, 1.44)
    for i, (z, L, w) in enumerate(((1.60, 1.26, .23), (1.42, 1.12, .22), (1.24, .92, .20), (1.10, .68, .16))): plume((-.40, -.62 - .03 * i, z), (-.40 + L, -.98 + .03 * i, z - .10 - .03 * i), w, WING, .72)
    ball((-.30, -.60, 1.50), (.34, .22, .36), WING, 'shoulder', 40, .5)


PROPS = {'hen': dict(build=hen, ppu=86, contrast=1.3)}
