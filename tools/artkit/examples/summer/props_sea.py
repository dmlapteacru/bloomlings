"""Example: who lives in a lagoon (fish in four dresses, turtle, octopus, whale, corals, weed), the parts of a sand castle built by hand, an awning, a ticket. Drafts of
2026-12-26, nothing of it is in the game."""
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from props_beach import *

def eye(x, y, z, r=.17, look=(.25, -1, .1)):
    f = unit(np.array(look, float)); c = np.array([x, y, z]); ball(c, r, '#FFFFFF', 'eye', 40, 1); ball(c + f * r * .42, r * .72, '#2A1A3A', 'pupil', 32, 1); ball(c + f * r * .98 + [-.18 * r, 0, .30 * r], r * .22, '#FFFFFF', 'shine', 16, .2)
def fin(H, a, b, W, col, N=(0, -1, .1), lift=.0): leafy(H, a, b, W, col, N, lift, .10, .30, .7, .20, 16)

def fish(body, stripe, fins, style='bands', tall=.62):
    """Swims to the right. Middle at z = 1."""
    def col(D):
        C = np.broadcast_to(rgb(body), (len(D), 3)).copy(); x = D[:, 0]; m = np.zeros(len(D))
        if style == 'bands':
            for q, w in ((.36, .085), (-.30, .10)): m = np.maximum(m, np.clip((w - np.abs(x - q - .10 * D[:, 2] ** 2)) / .012 + .5, 0, 1))
        elif style == 'dots':
            r = np.random.default_rng(4)
            for _ in range(13): p = unit(np.array([r.uniform(-.8, .25), -1, r.uniform(-.7, .75)])); m = np.maximum(m, np.clip((.115 - np.linalg.norm(D - p, axis=1)) / .012 + .5, 0, 1))
        else: m = np.clip((D[:, 2] * -1 - .12 - .10 * np.sin(x * 5)) / .02 + .5, 0, 1)
        return C * (1 - m[:, None]) + rgb(stripe) * m[:, None]
    ball((0, 0, 1), (.92, .46, tall), col, 'body', 170, .95, warp=lambda D: 1 - .10 * np.clip(-D[:, 0], 0, 1) ** 2)
    H = Heap(.7)
    for dz, l in ((.52, .74), (.22, .60), (-.08, .54), (-.40, .72)): fin(H, (-.74, 0, 1 + dz * .28), (-.80 - l, .04, 1 + dz * 1.25), .19, fins)
    for i, (x, l) in enumerate(((-.42, .42), (-.12, .52), (.18, .44))): fin(H, (x, .02, 1 + tall * .84), (x - .30, .05, 1 + tall * .84 + l), .17, fins)
    fin(H, (-.14, 0, 1 - tall * .86), (-.50, -.05, 1 - tall * .86 - .34), .14, fins); fin(H, (.05, -.42, .88), (-.46, -.66, .70), .17, fins, (0, -1, .5)); H.done('fins')
    eye(.50, -.36, 1.14, .185); v, f = tube(np.array([[.72, -.33, .84], [.77, -.27, .80], [.83, -.18, .82]]), .025, 8); mesh('mouth', v, f, '#7A2C3A', .3); ball((.52, -.415, .92), (.10, .03, .06), '#FF9AA8', 'blush', 20, .1)

def turtle():
    G1, G2 = '#7FD94A', '#5DBB35'
    f = blend([(egg_d((0, 0, .86), (.78, .62, .34)), G1), (rod_d((.62, -.05, .95), (1.02, -.10, 1.22), .20, .20), G1), (egg_d((1.16, -.12, 1.34), (.36, .32, .32)), G1)], .12, .026)
    H = Heap(.7); fin(H, (.40, -.46, .84), (1.02, -1.02, .22), .24, G1, (-.3, -1, .5)); fin(H, (-.44, -.42, .80), (-1.12, -.80, .40), .20, G1, (-.3, -1, .5)); fin(H, (-.74, 0, .84), (-1.12, -.02, .72), .10, G1); H.done('fins')
    def shell(D):
        C = np.broadcast_to(rgb('#FFB347'), (len(D), 3)).copy(); a = np.arctan2(D[:, 0], -D[:, 1]); v = np.arccos(np.clip(D[:, 2], -1, 1)); m = np.clip(.5 - (np.abs(v - .62) - .035) / .012, 0, 1); m = np.maximum(m, np.where(v > .62, np.clip(.5 - (np.abs(((a / (2 * np.pi) * 7) % 1) - .5) * v - .040) / .012, 0, 1), 0)); return C * (1 - m[:, None]) + rgb('#D9772B') * m[:, None]
    ball((-.04, 0, .98), (.90, .70, .60), shell, 'shell', 150, .95); v, q = tube(np.stack([.93 * np.sin(np.linspace(0, 2 * np.pi, 80, endpoint=False)) - .04, -.73 * np.cos(np.linspace(0, 2 * np.pi, 80, endpoint=False)), np.full(80, .90)], -1), .085, 14, closed=True); mesh('edge', v, q, '#FFE0A0', .8)
    eye(1.20, -.40, 1.42, .125, (.2, -1, .1)); ball((1.05, -.42, 1.25), (.07, .03, .045), '#FF9AA8', 'blush', 20, .1); v, q = tube(np.array([[1.24, -.44, 1.22], [1.33, -.39, 1.19], [1.42, -.29, 1.23]]), .022, 8); mesh('mouth', v, q, '#3E6B1E', .3)

def octo(c='#B07BF0', d='#D9B6FF'):
    parts = [(egg_d((0, 0, 1.22), (.62, .56, .60)), c), (egg_d((0, 0, .66), (.52, .48, .30)), c)]
    for i, a in enumerate(np.linspace(-150, 150, 8)):
        s, k = math.sin(math.radians(a)), -math.cos(math.radians(a)); parts += [(rod_d((s * .36, k * .30, .55), (s * .78, k * .62, .16), .17, .13), c), (rod_d((s * .78, k * .62, .16), (s * 1.08, k * .80, .26 + .08 * (i % 2)), .125, .08), c)]
    blend(parts, .09, .026)
    for x, y, z, r in ((-.26, .0, 1.72, .10), (.05, -.12, 1.78, .075), (.30, .02, 1.68, .085)): ball((x, y - .10, z - .02), (r, r, r * .5), d, 'spot', 24, .6)
    eye(-.21, -.47, 1.22, .15, (.05, -1, .05)); eye(.23, -.47, 1.22, .15, (.05, -1, .05)); v, q = tube(np.array([[-.08, -.575, 1.02], [.01, -.59, .98], [.10, -.575, 1.02]]), .024, 8); mesh('mouth', v, q, '#5A2A8A', .3)
    for x in (-.40, .42): ball((x, -.44, 1.03), (.08, .03, .05), '#FF9AC8', 'blush', 20, .1)

def whale():
    A, L = '#3F9BF0', '#EAF6FF'
    f = blend([(egg_d((0, 0, 1.15), (1.50, .95, .98)), A), (rod_d((-1.1, 0, 1.05), (-2.05, 0, 1.75), .48, .17), A)], .16, .045, tint=lambda V, C: C * (1 - np.clip((.86 - .12 * V[:, 0] ** 2 * .3 - V[:, 2]) / .03 + .5, 0, 1)[:, None] * (V[:, 0] > -1.3)[:, None] * (V[:, 1] > -1.02)[:, None]) + rgb(L) * (np.clip((.86 - .12 * V[:, 0] ** 2 * .3 - V[:, 2]) / .03 + .5, 0, 1) * (V[:, 0] > -1.3) * (V[:, 1] > -1.02))[:, None])
    H = Heap(.8); fin(H, (-1.98, -.02, 1.70), (-2.42, -.25, 2.62), .30, A, (-.2, -1, .3), .05); fin(H, (-1.98, .02, 1.70), (-2.98, .05, 1.92), .30, A, (0, -1, .6), .05); fin(H, (.22, -.86, .86), (-.62, -1.30, .30), .30, A, (0, -1, .5)); H.done('fins')
    eye(.92, -.70, 1.20, .15, (.3, -1, .1)); ball((.70, -.80, .98), (.12, .05, .07), '#FF9AC8', 'blush', 20, .1); v, q = tube(np.array([[1.02, -.72, .92], [1.18, -.58, .88], [1.36, -.36, .95]]), .03, 8); mesh('mouth', v, q, '#1F5FA8', .3)
    for x, z, s in ((0, .30, 0), (-.20, .52, -1), (.20, .52, 1)): ball((.30 + x, 0, 2.12 + z), (.10, .10, .14), '#A9E8FF', 'drop', 24, 1)

def coral(c='#FF6F86'):
    H = [];
    for a, b, r in (((0, 0, 0), (.02, 0, .85), .17), ((.0, 0, .45), (-.48, -.05, .95), .13), ((-.48, -.05, .95), (-.50, -.05, 1.35), .11), ((.02, 0, .85), (.10, 0, 1.50), .13), ((.02, 0, .60), (.50, -.05, 1.02), .13), ((.50, -.05, 1.02), (.62, -.05, 1.42), .11), ((-.30, -.02, .75), (-.80, 0, .92), .10), ((.32, -.02, .85), (.88, 0, .92), .10), ((.07, 0, 1.1), (-.18, 0, 1.45), .10)): H.append((rod_d(a, b, r, r * .92), c))
    blend(H, .08, .024); drift([(0, 0, 0, .60, .40, .14)], PALE, seed=3, step=.03)

def weed():
    H = Heap(.4)
    for i, (x, h, c) in enumerate(((-.30, 1.3, '#37B56B'), (0, 1.8, '#4FD07C'), (.28, 1.45, '#2C9E5E'), (.50, 1.0, '#4FD07C'))):
        u = np.linspace(0, 1, 40); P = np.stack([x + .11 * np.sin(u * 9 + i), np.full(40, -.02 * i), u * h], -1); lens(H, P, (0, -1, .1), .12 * np.clip(1 - u ** 4, .02, 1), .05 * np.clip(1 - u ** 4, .02, 1), c, .12, .4, .2)
    H.done('weed'); drift([(.08, 0, 0, .62, .36, .13)], PALE, seed=3, step=.03)

def cone(c):
    """A pointed roof for a tower, with a ball on it."""
    lathe([(.66, .02), (.74, .0), (.76, .06), (.66, .20), (.44, .58), (.20, .98), (.05, 1.18), (.001, 1.2)], c, 'roof', 180, .8); ball((0, 0, 1.24), .11, Y, 'knob', 32, 1)
def base_(): drift(bank(3.0, 1.5, .26, True, 7) + bank(3.0, 1.5, .26, False, 8) + [(0, 0, 0, 2.9, 1.4, .26)], PALE, seed=5, step=.05, k=.3)
def gatehouse():
    V_, F = brick((2.0, .9, 1.35), .12, 5, 46); mesh('wall', V_ + [0, 0, .66], F, sandy(V_, SAND, 2), .05); H = Heap(.05)
    for i in range(4): V_, F = brick((.34, .9, .26), .06, 4, 6); P = V_ + [-.80 + .533 * i, 0, 1.44]; H.add(P, F, sandy(P, SAND, i), .05)
    H.done('t'); arch_dark(0, -.48, .78, .95, .02); scallop((0, -.50, 1.18), .20, PK, (0, -1, .15))
def tall_(): tower(0, 0, .58, .52, 1.75, 1, 7, .20); arch_dark(0, -.56, .26, .46, .85)
def low_(): tower(0, 0, .56, .50, .95, 5, 7, .18); arch_dark(0, -.545, .22, .36, .35)
def big_(): tower(0, 0, .95, .82, 1.75, 8, 9, .24); arch_dark(-.30, -.86, .24, .42, .80); arch_dark(.30, -.86, .24, .42, .80); scallop((0, -.93, 1.40), .19, '#FFF0D2', (0, -1, .15))
def flag_(c):
    def go(): flag(0, 0, .1, c, .95, 1.8); ball((0, 0, .02), (.12, .12, .06), SAND, 'foot', 20, .1)
    return go

def awning():
    n, m, k = 900, 60, 11; x = np.linspace(-5.4, 5.4, n); u = np.linspace(0, 1, m)[:, None]; w = 10.8 / k; s = np.floor((x + 5.4) / w).clip(0, k - 1).astype(int); C = np.where((s % 2)[:, None], rgb(W), rgb(R)); ph = ((x + 5.4) / w) % 1; puff = np.sqrt(np.clip(1 - (2 * ph - 1) ** 2, 0, 1)); one = np.ones_like(u)
    P = np.stack([np.broadcast_to(x, (m, n)), np.broadcast_to(.6 - 1.7 * u, (m, n)), 2.1 - .75 * u ** 1.25 + .12 * puff * one], -1); mesh('awning', P.reshape(-1, 3), grid(n, m, wrap=False), np.broadcast_to(C, (m, n, 3)).reshape(-1, 3), .3)
    q = np.linspace(0, 1, 24)[:, None]; P = np.stack([np.broadcast_to(x, (24, n)), -1.1 - .06 * np.sin(q * 3) - .08 * puff, 1.35 + .12 * puff - q * (.16 + .42 * puff)], -1); mesh('edge', P.reshape(-1, 3), grid(n, 24, wrap=False), np.broadcast_to(C, (24, n, 3)).reshape(-1, 3), .3); mesh('in', (P + [0, .05, 0]).reshape(-1, 3), grid(n, 24, wrap=False)[:, ::-1], np.broadcast_to(C, (24, n, 3)).reshape(-1, 3), .2)

def ticket():
    pp = 240; h, w = int(1.0 * pp), int(1.7 * pp); y, x = np.mgrid[0:h, 0:w]; X, Z_ = (x - w / 2) / pp, (h / 2 - y) / pp; q = np.maximum(np.abs(X) - .78, np.abs(Z_) - .42); d = np.maximum(q, -np.minimum(np.hypot(X - .82, Z_), np.hypot(X + .82, Z_)) + .15)
    with moved(rot=(0, 14, 0)):
        plate((d < 0).astype(float), pp, .085, .07, '#FF6FA8', at=(-w / 2 / pp, 0, .5 - h / 2 / pp), gloss=.5); d2 = np.abs(d + .10) - .018; plate((d2 < 0).astype(float), pp, .03, .018, '#FFF0D2', at=(-w / 2 / pp, -.075, .5 - h / 2 / pp), gloss=.4); sd = star(X, Z_, .25); plate((sd < 0).astype(float), pp, .10, .09, Y, at=(-w / 2 / pp, -.07, .5 - h / 2 / pp), gloss=.9)

PROPS = {'awning': prop(awning, 1080, line=2.4), 'ticket': prop(ticket, 170, 1.4),
         'fish-a': prop(lambda: fish('#FF8A3C', '#FFFFFF', '#FFB04A'), 260, 1.4), 'fish-b': prop(lambda: fish('#FFD93B', '#3FA2F3', '#3FA2F3', 'bands', .74), 260, 1.4), 'fish-c': prop(lambda: fish('#FF7DB2', '#FFE24D', '#FFE24D', 'dots', .56), 260, 1.4), 'fish-d': prop(lambda: fish('#35CFC6', '#EAFBFF', '#2FA2F3', 'belly', .60), 260, 1.4),
         'turtle': prop(turtle, 280, 1.4), 'octo': prop(octo, 260, 1.4), 'whale': prop(whale, 470, 1.4, loose=True), 'coral-a': prop(coral, 190, 1.4), 'coral-b': prop(lambda: coral('#FFB13C'), 190, 1.2), 'weed': prop(weed, 190, 1.5, line=1.6),
         'roof-r': prop(lambda: cone(R), 200, 1.3), 'roof-b': prop(lambda: cone(B), 200, 1.3), 'roof-t': prop(lambda: cone(T), 200, 1.3), 'base': prop(base_, 640, line=0, contrast=1.2), 'gate': prop(gatehouse, 220, 1.4), 'tall': prop(tall_, 220, 1.4), 'low': prop(low_, 170, 1.4), 'big': prop(big_, 220, 1.4), 'flag-r': prop(flag_(R), 160, 1.4), 'flag-y': prop(flag_(Y), 160, 1.4), 'shell-p': prop(lambda: scallop((0, 0, .5), .5, PK), 110, 1.3)}
