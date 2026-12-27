"""Egg Trail's logo: plump letters in the game's Lilita One on a dark board of their own shape, a painted egg at each end; and the egg balloon."""
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'artkit'))
from toy import *
import eggs

FONT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'client/Assets/Bloomlings/UI/Fonts/Resources/LilitaOne-Regular.ttf')


def logo():
    ppu = 150; rows = []; x = 0
    for t, top, foot in (('Egg', '#FFFFFF', '#FFDDA6'), ('Trail', '#FFF27C', '#FF9A12')):
        m, l, b = lettering(t, FONT, 1.42, ppu); rows.append((m, x + l, b, top, foot)); x += m.shape[1] / ppu + 2 * l + .30
    mid = (x - .30) / 2
    for m, l, b, top, foot in rows:
        h = m.shape[0]; k = np.clip(((h - np.arange(h)) / ppu + b) / 1.42, 0, 1)[:, None, None]; c = np.broadcast_to(rgb(foot) * (1 - k) + rgb(top) * k, m.shape + (3,))
        plate(m, ppu, .15, .15, c, (l, -.16, b), 'letters', 1.0)
        plate(swell(m, .135 * ppu), ppu, .17, .11, '#8A4418', (l, 0, b), 'board', .35)
        plate(np.roll(swell(m, .150 * ppu), int(.085 * ppu), 0), ppu, .10, .07, '#5A2A0C', (l, .10, b), 'under', .1)
    import bpy
    for o in bpy.context.scene.objects:
        if o.type == 'MESH': o.location.x -= mid
    for d, at, turn_, spin in ((eggs.EGGS[0], -mid - .84, 13, .35), (eggs.EGGS[1], mid + .84, -13, -.35)):
        for o in eggs.egg(d, clasp=False, nu=400, nv=220, hoop='#FFC22C'): o.scale = (.80,) * 3; o.rotation_euler = (0, math.radians(-turn_), spin); o.location = (at, -.1, .62)
    for s in (-1, 1):
        bloom((s * (mid + .98), -.85, -.10), .30, '#FFFFFF', face=(0, -1, .25), spin=8); bloom((s * (mid + .52), -.90, -.22), .22, '#FF7DB2', face=(0, -1, .25), spin=30); leaf((s * (mid + 1.0), -.7, -.12), (s * (mid + 1.55), -.8, .10), .15, '#5FBF2E')


def balloon():
    """A hot-air balloon whose envelope is a painted egg, a wicker basket under it on ropes, a rosette at its rim."""
    d = ('#FF77AE', [('zig', '#FFFFFF', .06, .50, 9, 0), ('disc', '#FFD93B', .075, .30, 9, 20), ('zig', '#FFFFFF', .06, -.12, 9, 0), ('disc', '#FFD93B', .07, .80, 5, 0), ('disc', '#8E63EA', .085, .10, 9, 0), ('disc', '#FFD93B', .07, -.38, 9, 20)])
    for o in eggs.egg((d[0], d[1]), clasp=False, hoop='#FFC22C', nu=420, nv=240):
        o.scale = (1, 1, 1); o.location = (0, 0, 1.75)
    lathe([(.34, .80), (.37, .86), (.33, .93)], '#FFC22C', 'ring', 64, metal=.8)
    for i in range(6):
        a = 2 * math.pi * (i + .5) / 6; p = np.array([[.33 * math.sin(a), -.33 * math.cos(a), .84], [.27 * math.sin(a), -.27 * math.cos(a), .33]]); V, F = tube(np.linspace(p[0], p[1], 5), .022, 8); mesh('rope', V, F, '#C98A45', .2)
    r = np.linspace(0, 1, 60)[:, None]; th = np.linspace(0, 2 * np.pi, 160, endpoint=False); rad = .25 + .07 * r; weave = .018 * np.sin(th * 14 + np.pi * np.floor(r * 6)) * np.sin(np.pi * ((r * 6) % 1)); V = np.stack([(rad + weave) * np.sin(th), -(rad + weave) * np.cos(th), np.broadcast_to(-.02 + .36 * r, (60, 160))], -1); mesh('basket', V.reshape(-1, 3), grid(160, 60), '#D9983F', .3)
    lathe([(.29, .33), (.355, .335), (.355, .39), (.29, .395)], '#B9702A', 'brim', 90, .5); lathe([(.001, -.03), (.25, -.03), (.26, 0)], '#B9702A', 'floor', 60, .3)
    for i in range(5): a = -1.1 + i * .55; ball((.34 * math.sin(a), -.34 * math.cos(a), .27), .062, ['#FF77AE', '#FFFFFF', '#8E63EA'][i % 3], 'flag', 20)


LOOK = 'gouache'       # painted by tools/artkit/gouache.py (the owner's word of 2026-12-27)
PROPS = {'logo': dict(build=logo, ppu=128, line=2.6, loose=True), 'balloon': dict(build=balloon, size=(330, 460), ppu=150, at=(0, 1.32), line=1.8)}
