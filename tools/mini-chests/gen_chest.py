"""The pictures of a mini-game's chest opening at its end (the owner's words of 2026-12-23: "a proper opening animation of the chest at the
end"; of the drafts shown he took "the chest from the bar"; then "the same chest everywhere", "a little simpler in the mini-games"), cut
and drawn from the pictures the game has already; the motion is ChestOpening in the kit. The sheets in
client/Assets/Bloomlings/Art/Decor/Resources/Decor/:

  chest-<name>.png    the rig of one chest, cut from its closed and its open picture (RIGS below; add a mini-game's chest there):
                      the front, the shut lid, the open lid with its inside cleared, the box behind the coins, the coins in it (the
                      game's coin, currency-coin.png) and the light round the clasp. Sprig's Garden has the sprout chest of the
                      owner's Earth Day pack, its clasp on the front; the other games his purple and red chests of Treasure Trail,
                      their clasps hanging from the lid;
  chest-opening.png   what every chest shares: light (glow, flash, ray, ring), the dusk's veil, puffs of dust, the coin's half
                      turn in eight phases, the coin lying, its edge, and Sprig's Garden's patch of turned earth in the grass.

Their cells and the rigs' lines go to the kit's ChestOpeningSheet.cs. The same bytes every time.

  python3 tools/mini-chests/gen_chest.py                  the sheets and the kit's file
  python3 tools/mini-chests/gen_chest.py --look <chest>   a chest's parts on one picture (chest-parts-<chest>.png, here), to look at

Needs numpy, scipy and opencv (cv2)."""
import hashlib, math, os, sys
import cv2, numpy as np
from scipy import ndimage as ndi
cv2.setNumThreads(1); cv2.ocl.setUseOpenCL(False)
HERE = os.path.dirname(os.path.abspath(__file__))+'/'; REPO = os.path.normpath(os.path.join(HERE, '..', '..'))+'/'
ART = REPO+'client/Assets/Bloomlings/Art/'; DECOR = ART+'Decor/Resources/Decor/'; ICONS = ART+'Icons/Resources/Icons/'
EXTRAS = REPO+'tools/earth-day/source/Extras/'
KIT = REPO+'client/Assets/Bloomlings/UI/Design/ChestOpeningSheet.cs'
S = 2.0                                      # the rig's cells: px a px of the open picture (shown at 1.39 on a 1080 px page)

# ---------------------------------------------------------------------------------------------------------------- the chests
RIGS = {
    'sprout': dict(
        closed='sprout_closed.png', opened='sprout_open.png',
        fit=(.9935, .9995, -.9, 82.0),       # the closed picture's px -> the open one's: sx, sy, tx, ty (left out, fit() finds it)
        foot=(184.0, 360.0),                 # the foot's middle
        seam=219.0,                          # the shut lid's lower edge
        hinge=166.0,                         # THE HINGE LINE: the box's back rim, where the lid turns
        lip=63.0,                            # the open lid's front edge (its outside ends, its thickness and inside begin)
        top=(85.0, 2.0),                     # the top of the shut and of the open lid
        half=182.5,                          # half the band's width
        # the emblem over the lid (closed picture's px), a smooth closed outline
        emblem=[(184.7, 121.8), (178, 115), (169.3, 111), (160, 108.3), (150, 107.3), (140, 107.3), (132.7, 109), (127.3, 112.7), (124.3, 118), (123, 125.3), (123, 134), (123.3, 143.3), (125, 153.3), (128.7, 163.3), (134, 172), (140.7, 179.3), (148.7, 185), (156.7, 188.7), (162.3, 191.7), (163.7, 196), (163.7, 202.7), (165, 209), (168.7, 214.3), (174.3, 217.7), (181.3, 219.3)],
        emblem_axis=188.1,
        # the open box's mouth (open picture's px): where the inside shows
        mouth=[(56, 169), (313, 169), (323, 173), (340, 206), (335, 217), (33, 217), (29, 207), (50, 173)],
        # the inside of the lid, to be cleared of the coins
        inside=[(52, 166), (40, 137), (33, 118), (34, 98), (44, 91), (88, 85), (186, 80), (285, 85), (328, 91), (339, 99), (338, 118), (329, 138), (317, 166)],
        # the coins of the chest: x, y, size, turn, squash, dark (the game's coin; back to front)
        pile=[(158, 158, 66, -8, .60, .80), (222, 150, 74, 10, .56, .88), (107, 170, 70, 14, .62, .86), (280, 172, 70, 20, .58, .86), (188, 143, 74, -12, .62, 1.0), (246, 172, 76, -6, .66, .97),
              (62, 196, 70, -10, .60, .95), (141, 180, 80, 18, .72, 1.0), (300, 196, 68, 14, .60, .96), (214, 190, 80, 12, .74, 1.02), (98, 210, 72, -6, .62, .95), (262, 210, 74, 8, .62, .95), (180, 214, 74, 0, .62, .9)]),
    # the owner's purple and red chests of Treasure Trail (its middle and its grand one): the gem's plate hangs from the lid over the front
    'purple': dict(
        closed='treasure-chest-medium-closed.png', opened='treasure-chest-medium-open.png',
        fit=(.9848, .9996, 15.45, .15),
        foot=(238.0, 404.0), rim=243.0,      # the front wall's upper edge, which the shut lid's band covers
        seam=261.0, hinge=200.0, lip=113.0, top=(66.0, 13.0), half=197.5,
        clasped=True,                        # its clasp hangs from the lid
        emblem=[(228.5, 162), (170, 206), (170, 268), (222, 309.5), (228.5, 312.8), (235, 309.5), (287, 268), (287, 206)],     # its plate (closed picture's px), straight-edged
        studs=(73.0, 401.0), stud=13.0, band=(250.0, 279.0)),
    'red': dict(
        closed='treasure-chest-grand-closed.png', opened='treasure-chest-grand-open.png',
        fit=(.9877, 1., 14.85, 0.),
        foot=(237.5, 414.0), rim=242.2, seam=242.6, hinge=200.0, lip=117.0, top=(70.0, 15.0), half=197.5, clasped=True,
        emblem=[(228, 152.5), (164.5, 199), (164.5, 264), (221.5, 308), (228, 311.5), (234.5, 308), (291, 264), (291, 199)], studs=()),
}
# the two are one build: the lid's inside where the coins hid it (its left edge by rows, the right one mirrors it about axis), painted down
# from the rows clear of them; the box's mouth inside its rims; the coins
BUILD = dict(axis=238.2, edge=[(122, 72), (130, 74), (140, 77), (147, 79), (160, 84), (170, 87), (180, 91), (192, 93.5), (204, 95)], clear=(143, 146),
    well=[(94, 203), (383, 203), (413, 239), (405, 244.5), (71, 244.5), (62, 239)],
    pile=[(212, 184, 72, -8, .60, .80), (283, 176, 80, 10, .56, .88), (152, 197, 76, 14, .62, .86), (340, 199, 76, 20, .58, .86), (243, 169, 80, -12, .62, 1.0), (307, 199, 82, -6, .66, .97),
          (106, 222, 74, -10, .60, .95), (192, 207, 86, 18, .72, 1.0), (368, 222, 72, 14, .60, .96), (272, 217, 86, 12, .74, 1.02), (146, 236, 78, -6, .62, .95), (325, 237, 80, 8, .62, .95), (235, 241, 80, 0, .62, .9)])
for _c in ('purple', 'red'): RIGS[_c] |= BUILD

# ---------------------------------------------------------------------------------------------------------------- small tools
def rd(path):
    im = cv2.imread(path, cv2.IMREAD_UNCHANGED).astype(np.float32)/255
    if im.shape[2] == 3: im = np.dstack([im, np.ones(im.shape[:2], np.float32)])
    im[..., :3] *= im[..., 3:]; return im                                   # premultiplied, blue green red
def straight(im): return np.dstack([im[..., :3]/np.maximum(im[..., 3:], 1e-4), im[..., 3]])
def over(dst, src): return src+dst*(1-src[..., 3:])
def sm(a, b, x): t = np.clip((x-a)/(b-a), 0, 1); return t*t*(3-2*t)
def grid(w, h): y, x = np.mgrid[0:h, 0:w].astype(np.float32); return x+.5, y+.5
def spline(pts, n=14):
    """A closed smooth outline through the points."""
    p = np.array(pts, np.float32); o = []
    for i in range(len(p)):
        a, b, c, d = p[i-1], p[i], p[(i+1) % len(p)], p[(i+2) % len(p)]
        for t in np.arange(n)/n: o.append(.5*((2*b)+(c-a)*t+(2*a-5*b+4*c-d)*t*t+(3*b-a-3*c+d)*t**3))
    return np.array(o)
def poly(pts, w, h, soft=0.):
    """A filled outline's cover, 0..1."""
    m = np.zeros((h*4, w*4), np.uint8); cv2.fillPoly(m, [np.round(np.array(pts, np.float32)*4).astype(np.int32)], 255)
    m = cv2.resize(m, (w, h), interpolation=cv2.INTER_AREA).astype(np.float32)/255
    return cv2.GaussianBlur(m, (0, 0), soft) if soft else m
def paste(dst, im, cx, cy, sx, sy=None, rot=0., alpha=1., shear=0.):
    """A premultiplied picture laid on another, by its middle."""
    sy = sx if sy is None else sy; h, w = im.shape[:2]; k = max(abs(sx), abs(sy))
    if k < .7:
        f = k*1.25; im = cv2.resize(im, (max(2, round(w*f)), max(2, round(h*f))), interpolation=cv2.INTER_AREA); sx *= w/im.shape[1]; sy *= h/im.shape[0]; h, w = im.shape[:2]
    c, s = math.cos(math.radians(rot)), math.sin(math.radians(rot))
    M = np.float32([[c*sx, -s*sy, 0], [s*sx, c*sy, 0]]); M[:, 2] = (cx-.5-M[0, 0]*(w-1)/2-M[0, 1]*(h-1)/2, cy-.5-M[1, 0]*(w-1)/2-M[1, 1]*(h-1)/2)
    q = cv2.warpAffine(im, M, (dst.shape[1], dst.shape[0]), flags=cv2.INTER_LINEAR)*alpha
    dst[:] = q+dst*(1-q[..., 3:])
def warm(d):
    """Darkened by d the way painted gold darkens: towards red-brown, not olive (factors for blue, green, red)."""
    d = np.asarray(d, np.float32); return np.stack([d**1.7, d**1.45, d**.85], -1)
def rng_of(seed): return np.random.RandomState(seed)

# ---------------------------------------------------------------------------------------------------------------- a sharper, clean enlargement
def enlarge(im, k):
    """A small painted picture enlarged k times: its colours carried over its soft cut-out edge (no pale fringe), enlarged
    four times, its edges drawn sharp along themselves (a coherence-enhancing shock filter), pulled back to the original."""
    a = im[..., 3]; rgb = straight(im)[..., :3]; h, w = a.shape
    idx = ndi.distance_transform_edt(ndi.binary_erosion(a > .97, iterations=1) == 0, return_distances=False, return_indices=True)
    rgb = rgb[idx[0], idx[1]]
    pad = 8; rgb = np.pad(rgb, ((pad, pad), (pad, pad), (0, 0)), mode='edge'); a = np.pad(a, pad)
    big = cv2.resize(rgb, None, fx=4, fy=4, interpolation=cv2.INTER_CUBIC); goal = rgb
    def shock(u, n, blend, s1, s2):
        for _ in range(n):
            g = u if u.ndim == 2 else cv2.cvtColor(u, cv2.COLOR_BGR2GRAY)
            e = cv2.cornerEigenValsAndVecs(g, s1, 3); x, y = e[..., 2], e[..., 3]
            gs = cv2.GaussianBlur(g, (0, 0), s2)
            v = x*x*cv2.Sobel(gs, cv2.CV_32F, 2, 0, ksize=3)+2*x*y*cv2.Sobel(gs, cv2.CV_32F, 1, 1, ksize=3)+y*y*cv2.Sobel(gs, cv2.CV_32F, 0, 2, ksize=3)
            K = cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (3, 3)); m = v < 0; d, r = cv2.dilate(u, K), cv2.erode(u, K)
            m = m if u.ndim == 2 else m[..., None]; u = u*(1-blend)+np.where(m, d, r)*blend
        return u
    for _ in range(3):
        big = shock(big, 2, .55, 9, 1.6)
        back = goal-cv2.resize(big, (goal.shape[1], goal.shape[0]), interpolation=cv2.INTER_AREA)
        big = big+.85*cv2.resize(back, (big.shape[1], big.shape[0]), interpolation=cv2.INTER_CUBIC)
    big = cv2.GaussianBlur(big, (0, 0), .7)
    A = cv2.GaussianBlur(cv2.resize(a, None, fx=4, fy=4, interpolation=cv2.INTER_CUBIC), (0, 0), 2.2); A = np.clip((A-.42)/.40, 0, 1)
    A = cv2.GaussianBlur(A, (0, 0), .8); c = pad*4; big = np.clip(big[c:-c, c:-c], 0, 1); A = A[c:-c, c:-c]
    out = cv2.resize(np.dstack([big*A[..., None], A]), (round(w*k), round(h*k)), interpolation=cv2.INTER_AREA)
    soft = cv2.GaussianBlur(out[..., :3], (0, 0), 1.1*k/2); out[..., :3] = np.clip(out[..., :3]+.30*(out[..., :3]-soft), 0, out[..., 3:]); return out
def across(img, x0, x1, y0, y1, w):
    """Rows y0..y1 between x0 and x1 painted over with the wood on both sides, stretched along its grain, crossing in the middle."""
    out = img.copy(); H, W = img.shape[:2]; xs = np.arange(x0, x1); t = (xs-x0)/(x1-x0); k = sm(.25, .75, t)
    ys = np.repeat(np.arange(y0, y1, dtype=np.float32)[:, None], len(xs), 1)
    L = np.repeat(np.clip(x0-(xs-x0)*w-1, 0, W-1).astype(np.float32)[None], len(ys), 0); R = np.repeat(np.clip(x1+(x1-xs)*w, 0, W-1).astype(np.float32)[None], len(ys), 0)
    l = cv2.remap(img, L, ys, cv2.INTER_LINEAR); r = cv2.remap(img, R, ys, cv2.INTER_LINEAR)
    out[y0:y1, x0:x1] = l*(1-k)[None, :, None]+r*k[None, :, None]; return out

# ---------------------------------------------------------------------------------------------------------------- the game's coin, lying
COIN = None
def coin_lying(size, turn, squash, dark=1., thick=.13):
    """The game's coin (currency-coin.png) seen aslant: its face squashed, its rim under it; premultiplied, drawn at 3 x."""
    global COIN
    if COIN is None: COIN = rd(ICONS+'currency-coin.png')
    im = COIN; q = 3; C = int(size*q*1.35); out = np.zeros((C, C, 4), np.float32); k = size*q/im.shape[0]; t = size*q*thick*math.sqrt(1-squash*squash)*1.25
    a = im[..., 3:]; H = im.shape[0]
    n = max(2, int(t))
    face = im.copy(); face[..., :3] *= warm(min(dark, 1.))*max(dark, 1.)
    def lay(p, dy):
        c, s = math.cos(math.radians(turn)), math.sin(math.radians(turn)); h, w = p.shape[:2]
        M = np.float32([[c*k, -s*k*squash, 0], [s*k, c*k*squash, 0]]); M[:, 2] = (C/2-M[0, 0]*w/2-M[0, 1]*h/2, C/2+dy-t/2-M[1, 0]*w/2-M[1, 1]*h/2)
        o = cv2.warpAffine(p, M, (C, C), flags=cv2.INTER_AREA); out[:] = o+out*(1-o[..., 3:])
    x = np.linspace(-1, 1, im.shape[1], dtype=np.float32)[None, :, None]
    for i in range(n, -1, -1):
        lum = warm(np.clip(dark*(.98-.30*np.abs(x[..., 0]+.25)-.22*(i == n)-.10*i/n), 0, 1))
        lay(np.dstack([np.broadcast_to(np.float32([.05, .50, .90]), im.shape[:2]+(3,))*lum*a, a]), t*i/n)
    lay(face, 0)
    return cv2.resize(out, (C//q, C//q), interpolation=cv2.INTER_AREA)

# ---------------------------------------------------------------------------------------------------------------- one chest's rig
def fit(closed, opened, seam):
    """The closed picture laid on the open one by their bodies (what is under the band's top): sx, sy, tx, ty."""
    go, gc = cv2.cvtColor(opened[..., :3], cv2.COLOR_BGR2GRAY), cv2.cvtColor(closed[..., :3], cv2.COLOR_BGR2GRAY); h, w = go.shape; m = np.zeros_like(go); m[int(seam)+3:h-3, 2:w-2] = 1
    cost = lambda p: float((np.abs(cv2.warpAffine(gc, np.float32([[p[0], 0, p[2]], [0, p[1], p[3]]]), (w, h), flags=cv2.INTER_LINEAR)-go)*m).sum()/m.sum())
    p = [w/gc.shape[1], 1., 0., float(h-gc.shape[0])]; st = [.01, .01, 1.5, 1.5]; cur = cost(p)
    while st[2] > .004:
        moved = False
        for i in range(4):
            for d in (1, -1):
                q = list(p); q[i] += d*st[i]; v = cost(q)
                if v < cur-1e-8: p, cur, moved = q, v, True
        if not moved: st = [v/2 for v in st]
    return p
def rig(name, look=None):
    r = RIGS[name]; closed, opened = rd(EXTRAS+r['closed']), rd(EXTRAS+r['opened'])
    O = enlarge(opened, S); H, W = O.shape[:2]
    c4 = enlarge(closed, 4); sx, sy, tx, ty = r.get('fit') or fit(closed, opened, r['seam']); fx, half, hinge, seam = r['foot'][0], r['half'], r['hinge'], r['seam']
    C = cv2.warpAffine(cv2.GaussianBlur(c4, (0, 0), .5), np.float32([[sx*S/4, 0, tx*S+.5*(sx*S/4-1)], [0, sy*S/4, ty*S+.5*(sy*S/4-1)]]), (W, H), flags=cv2.INTER_AREA)
    x, y = grid(W, H); X, Y = x/S, y/S
    P = lambda pts, soft=.7: poly(np.array(pts, np.float32)*S, W, H, soft)
    ax = r['emblem_axis']; left = r['emblem']; em = np.array(left+[(2*ax-u, v) for u, v in left[::-1]][:-1], np.float32)
    em = np.stack([em[:, 0]*sx+tx, em[:, 1]*sy+ty], 1); E = P(spline(em), .6)
    # ---- the front: the emblem from the closed picture, the band and the boards from the open one
    below = np.clip((Y-(r['seam']-.4))*S+.5, 0, 1)
    rad = 8.; cx = np.maximum(np.abs(X-fx)-(half-rad), 0); cy = np.maximum(r['seam']+rad-.4-Y, 0); round_ = np.clip((rad-np.hypot(cx, cy))*S+.5, 0, 1); round_[(cx <= 0) | (cy <= 0)] = 1   # the band's round corners
    front = O*(below*round_)[..., None]; e = C*E[..., None]; front = over(front, e)
    # ---- the shut lid: the wood behind the emblem carried across, cut off at the seam
    d = cv2.dilate((E > .02).astype(np.uint8), cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (15, 15))); xs = np.where(d.any(0))[0]; ys = np.where(d.any(1))[0]
    lid = across(C, int(xs[0]), int(xs[-1])+1, int(ys[0]), int(r['seam']*S)+4, .30)
    bow = 2.2*np.clip((np.abs(X-fx)/(half-2)-.62)/.38, 0, 1)**2                 # the edge rises a little round the corners
    lid = lid*np.clip((r['seam']+.6-bow-Y)*S+.5, 0, 1)[..., None]
    rl = 9.; cx = np.maximum(np.abs(X-fx+.4)-(half-3.9-rl), 0); cy = np.maximum(Y-(r['seam']+.6-rl), 0); k = np.clip((rl-np.hypot(cx, cy))*S+.5, 0, 1); k[(cx <= 0) | (cy <= 0)] = 1; lid *= k[..., None]   # its round corners, nothing of the band's on them
    shade = sm(r['seam']-7, r['seam'], Y)*.24; lid[..., :3] *= (1-shade)[..., None]     # its under edge turns away from the light
    # ---- the coins of the open picture taken out: the dark inside of the box and of the lid
    grow = P(r['inside'], 0) > .5; mouth = P(r['mouth'], 1.0)
    rgb = straight(O)[..., :3]; cand = (rgb[..., 2] > .60) & (rgb[..., 1] > .36) & ((P(r['mouth'], 0) > .5) | (grow & (Y > hinge-48)))
    cand = ndi.binary_opening(ndi.binary_fill_holes(ndi.binary_closing(cand, iterations=5)), iterations=3); lab, n = ndi.label(cand); cand = lab == 1+int(np.argmax(ndi.sum(cand, lab, range(1, n+1))))
    coins = cv2.dilate(cand.astype(np.uint8), np.ones((13, 13), np.uint8)) > 0
    lo = O.copy(); tone = np.median(rgb[grow & ~coins & (np.abs(X-fx) < half*.5)], 0)                       # the lid's inside: its own dark
    hole = ((coins & (Y < hinge+4)) | ((Y > hinge-9) & (np.abs(X-fx) < half*.718))) & (Y > hinge-66); q = 4                # the coins, and the box's rim under them
    small = cv2.resize(lo[..., :3], (W//q, H//q), interpolation=cv2.INTER_AREA); hs = cv2.resize(cv2.dilate(hole.astype(np.uint8), np.ones((9, 9), np.uint8)), (W//q, H//q), interpolation=cv2.INTER_NEAREST)
    row = np.arange(H//q)*q/S; hs[row > hinge+10] = 0; small[row > hinge-2] = tone*.62
    fill = cv2.GaussianBlur(cv2.inpaint(np.clip(small*255, 0, 255).astype(np.uint8), hs, 5, cv2.INPAINT_TELEA).astype(np.float32)/255, (0, 0), 3.5); fill = cv2.resize(fill, (W, H), interpolation=cv2.INTER_CUBIC)
    g = np.clip(cv2.GaussianBlur(cv2.dilate(hole.astype(np.uint8), np.ones((7, 7), np.uint8)).astype(np.float32), (0, 0), 4)*1.15, 0, 1)[..., None]; lo[..., :3] = lo[..., :3]*(1-g)+fill*g
    lid_open = lo*np.clip((r['hinge']+3-Y)*S, 0, 1)[..., None]
    # ---- the box behind the coins: its rims and a dark inside
    box = O.copy(); t = np.clip((Y-r['hinge'])/(r['seam']-r['hinge']), 0, 1)
    dark = np.dstack([np.interp(t, [0, 1], v).astype(np.float32) for v in [(k*1.02, k*.50) for k in tone]]); side = np.clip(np.abs(X-fx)/(half-12), 0, 1)[..., None]
    dark = dark*(1.12-.30*side); y0, y1 = int((hinge-6)*S), int((hinge+4)*S); rim = across(O, int((fx-half*.526)*S), int((fx+half*.614)*S), y0, y1, .05); rr = slice(y0, y1); gr = cv2.GaussianBlur((coins[rr]).astype(np.float32), (0, 0), 1.5)[..., None]; gr = np.maximum(gr, coins[rr][..., None]); box[rr] = box[rr]*(1-gr)+rim[rr]*gr
    mm = np.maximum(cv2.GaussianBlur((coins & (mouth > .5)).astype(np.float32), (0, 0), 2)*mouth, mouth*coins)[..., None]
    box = box*(1-mm)+np.dstack([dark, np.ones((H, W), np.float32)])*mm
    mbox = P([(fx-half+a, b) for a, b in ((26.5, hinge+7), (34.5, hinge+.5), (48.5, hinge-2), (2*half-50.5, hinge-2), (2*half-36.5, hinge+.5), (2*half-28.5, hinge+7), (2*half-.5, seam-5), (2*half-.5, seam+5), (.5, seam+5), (.5, seam-5))], .6); box = box*mbox[..., None]
    return finish(name, r, {'front': front, 'lid': lid, 'lid_open': lid_open, 'back': box}, E, O, C, look)
def finish(name, r, cells, E, O, C, look):
    """The coins and the clasp's light, the same way for every chest; the parts and the picture's lines."""
    H, W = O.shape[:2]; x, y = grid(W, H); Y = y/S; rim = r.get('rim', r['seam'])
    # ---- the game's coins in it
    pile = np.zeros((H, W, 4), np.float32)
    for (px, py, size, turn, sq, lum) in r['pile']:
        c = coin_lying(size*S, turn, sq, lum); sh = np.zeros_like(c); sh[..., 3] = c[..., 3]; sh = cv2.GaussianBlur(sh, (0, 0), 3.5)
        if pile[..., 3].any(): q = np.zeros_like(pile); paste(q, sh, px*S, py*S+7, 1, alpha=.62); q *= pile[..., 3:]; pile = over(pile, q)
        paste(pile, c, px*S, py*S, 1)
    deep = 1-.42*sm(rim-23, rim+3, Y); pile[..., :3] *= warm(deep)
    # ---- the clasp's own light: a glow round it, faint over it
    big = cv2.GaussianBlur(cv2.dilate(E, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (int(17*S), int(17*S)))), (0, 0), 7*S); ha = np.clip(big*1.08, 0, 1)*(1-.82*cv2.GaussianBlur(E, (0, 0), 1.2*S)); halo = np.dstack([ha*.62, ha*.94, ha, ha])
    cells = cells | {'pile': pile, 'halo': halo}
    if look:
        bg = np.zeros((H, W, 4), np.float32); bg[...] = (.55, .75, .43, 1); L = [over(bg, v) for v in cells.values()]
        a = bg
        for q in ('lid_open', 'back', 'pile', 'front'): a = over(a, cells[q])
        b = bg
        for q in ('back', 'front', 'lid') if 'clasped' in r else ('back', 'lid', 'front'): b = over(b, cells[q])
        rows = [np.hstack([a, b, over(bg, O)]), np.hstack([L[0], L[1], over(bg, C)]), np.hstack(L[2:5])]; cv2.imwrite(look+'chest-parts-%s.png' % name, np.clip(np.vstack(rows)[..., :3]*255+.5, 0, 255).astype(np.uint8))
    return cells, {k: r[k] for k in ('foot', 'seam', 'hinge', 'lip', 'top', 'half')} | dict(rim=rim, over='clasped' in r)
def larger(im, k):
    """A picture near its shown size already (420 px), a plain clean enlargement k times, a little crisper."""
    o = cv2.resize(im, None, fx=k, fy=k, interpolation=cv2.INTER_CUBIC); o[..., 3] = np.clip(o[..., 3], 0, 1); o[..., :3] += .35*(o[..., :3]-cv2.GaussianBlur(o[..., :3], (0, 0), .8*k)); o[..., :3] = np.clip(o[..., :3], 0, o[..., 3:]); o[o[..., 3] < .02] = 0; return o
def rig_clasped(name, look=None):
    """A chest whose clasp hangs from its lid: the front and the box from the open picture, the shut lid with the clasp from the closed one."""
    r = RIGS[name]; closed, opened = rd(DECOR+r['closed']), rd(DECOR+r['opened']); O = larger(opened, S); H, W = O.shape[:2]; c4 = larger(closed, 4); sx, sy, tx, ty = r['fit']; rim, hinge, seam, ax = r['rim'], r['hinge'], r['seam'], r['axis']
    C = cv2.warpAffine(cv2.GaussianBlur(c4, (0, 0), .5), np.float32([[sx*S/4, 0, tx*S+.5*(sx*S/4-1)], [0, sy*S/4, ty*S+.5*(sy*S/4-1)]]), (W, H), flags=cv2.INTER_AREA)
    x, y = grid(W, H); X, Y = x/S, y/S
    P = lambda pts, soft=.7: poly(np.array(pts, np.float32)*S, W, H, soft)
    E = P([(u*sx+tx, v*sy+ty) for u, v in r['emblem']], .7)
    front = O.copy()
    for u in r['studs']: front = across(front, int((u-r['stud'])*S), int((u+r['stud'])*S), int((r['band'][0])*S), int((r['band'][1])*S), .12)       # the band's side studs taken off: the shut lid covers half of them
    front = front*np.clip((Y-(rim+.6))*S+.5, 0, 1)[..., None]
    # ---- the shut lid: down to its band's lower edge, and the clasp hanging over it; a soft shade under both on the front
    above = np.clip((seam+.4-Y)*S+.5, 0, 1); keep = np.maximum(above, E); lid = C*keep[..., None]
    a = lid[..., 3]*(Y > seam-24); sh = cv2.GaussianBlur(np.roll(a, int(4*S), 0), (0, 0), 3.2*S)*(Y > seam-6)*C[..., 3]*.62; sh = np.dstack([sh*.10, sh*.03, sh*.16, sh]).astype(np.float32); lid = over(sh, lid)
    # ---- the open lid with its inside cleared of the coins: the row over them carried down between the inside's edges
    lo = O.copy(); y0, y1 = (int(v*S) for v in r['clear']); row = straight(O)[y0:y1, :, :3].mean(0); g0, g1 = int((ax-30)*S), int((ax+34)*S); t = np.linspace(0, 1, g1-g0)[:, None]; row[g0:g1] = row[g0-1]*(1-t)+row[g1]*t
    ys = (np.arange(H)+.5)/S; l = np.interp(ys, *zip(*r['edge']))[:, None]; d = np.minimum(X-l, 2*ax-l-X)                 # px in from the inside's nearer edge
    l0 = float(np.interp(r['clear'][0]+2, *zip(*r['edge']))); mid = np.clip(np.arange(W), int((l0+12)*S), int((2*ax-l0-12)*S)); fill = np.broadcast_to(row[mid], (H, W, 3))*(.62+.38*sm(0, 11, d))[..., None]*(1-.30*sm(r['clear'][1], hinge, Y))[..., None]
    m = (np.clip(d*S*.8+.5, 0, 1)*sm(r['clear'][0]-3, r['clear'][0]+1, Y))[..., None]; lo[..., :3] = lo[..., :3]*(1-m)+fill*m; lo[..., 3:] = np.maximum(lo[..., 3:], m)
    lid_open = lo*np.clip((hinge+3-Y)*S, 0, 1)[..., None]
    # ---- the box: its rims from the picture, a dark inside, its back rim drawn across
    box = O*np.clip((Y-(hinge-1.5))*S+.5, 0, 1)[..., None]*np.clip((rim+6-Y)*S, 0, 1)[..., None]; w = P(r['well'], .8)[..., None]; t = np.clip((Y-hinge)/(rim-hinge), 0, 1)
    dark = np.dstack([np.interp(t, [0, 1], v) for v in ([.16, .05], [.05, .015], [.20, .09])]+[np.ones((H, W))]).astype(np.float32); box = box*(1-w)+dark*w
    z = np.clip((Y-(hinge-1.5))/6., 0, 1); gold = np.dstack([np.interp(z, [0, .25, .7, 1], v) for v in ([.34, .20, .04, .0], [.80, .68, .46, .26], [1., .97, .80, .52])]+[np.ones((H, W))]).astype(np.float32)
    b = (np.clip((Y-(hinge-1.5))*S+.5, 0, 1)*np.clip((hinge+4.5-Y)*S+.5, 0, 1)*np.clip((X-90)*S, 0, 1)*np.clip((2*ax-90-X)*S, 0, 1))[..., None]; box = box*(1-b)+gold*b
    return finish(name, r, {'front': front, 'lid': lid, 'lid_open': lid_open, 'back': box}, E, O, C, look)

# ---------------------------------------------------------------------------------------------------------------- the soil in the grass
SW, SH, SFOOT = 760, 236, 128                # the soil's cells (design px) and the chest's foot line in them
def blade(can, x, y, length, lean, width, lo, hi):
    """One plump pointed blade of grass from (x, y): lean = how far its tip goes aside (px of the canvas)."""
    n = 14; t = np.linspace(0, 1, n); px = x+lean*t**1.6; py = y-length*(t-.16*abs(lean)/max(length, 1)*t*t)
    w = width*np.sin(np.pi*(.20+.80*t))**.62*(1-t**7); dx, dy = np.gradient(px), np.gradient(py); q = np.hypot(dx, dy); nx, ny = -dy/q, dx/q
    out = np.concatenate([np.stack([px+nx*w, py+ny*w], 1), np.stack([px-nx*w, py-ny*w], 1)[::-1]])
    x0, y0 = np.floor(out.min(0)).astype(int)-3; x1, y1 = np.ceil(out.max(0)).astype(int)+3; x0, y0 = max(x0, 0), max(y0, 0); x1, y1 = min(x1, can.shape[1]), min(y1, can.shape[0])
    if x1 <= x0 or y1 <= y0: return
    a = poly(out-(x0, y0), x1-x0, y1-y0, .6); X, Y = grid(x1-x0, y1-y0); k = np.clip((y-(Y+y0))/length, 0, 1)
    side = ((X+x0)-np.interp(k, t, px))/(width+.1); lit = np.clip(.18+.95*k-.42*side, 0, 1)[..., None]
    c = np.float32(lo)*(1-lit)+np.float32(hi)*lit; edge = np.clip(1-a*1.02, 0, 1)[..., None]; c = c*(1-.25*edge)
    d = can[y0:y1, x0:x1]; a = a[..., None]; d[:] = np.dstack([c*a, a])+d*(1-a)
GRASS = [((.02, .52, .36), (.10, .84, .76)), ((.02, .62, .52), (.16, .92, .90)), ((.02, .42, .24), (.06, .72, .56))]    # shade, light (blue green red): the lawn's own greens
def tuft(can, x, y, size, seed, tone=0):
    r = rng_of(seed); n = 6+seed % 2; lo, hi = GRASS[tone]; o = []
    for i in range(n):
        q = 2*(i+.5)/n-1+r.uniform(-.1, .1); o.append((abs(q), q, size*(1-.42*abs(q))*r.uniform(.86, 1.12)))
    for _, q, L in sorted(o, key=lambda v: -v[0]): blade(can, x+q*size*.30, y+abs(q)*size*.05, L, q*size*.95, size*.125, lo, hi)
def soil():
    """The garden's own earth turned up round the chest's foot: a height field over the lawn, the bed's tile as its skin."""
    q = 2; W, H = SW*q, SH*q; pitch = .40; D = int(150*q/pitch); r = rng_of(41)
    X = (np.arange(W)+.5-W/2)/q; Z = (np.arange(D)+.5-D/2)/q; XX, ZZ = np.meshgrid(X, Z); XX, ZZ = XX.astype(np.float32), ZZ.astype(np.float32)      # design px of the ground
    ax, az = 318., 148.; th = np.arctan2(ZZ/az, XX/ax); wob = 1+.035*np.cos(3*th+1.1)+.028*np.cos(5*th+.4)+.022*np.cos(9*th+2.)+.012*np.cos(17*th)
    rr = np.hypot(XX/ax, ZZ/az)/wob
    base = 9*(1-sm(.90, 1.03, rr))+13*np.exp(-((rr-.84)/.13)**2)
    lumps = np.zeros_like(base)
    for i in range(210):
        a = r.uniform(0, 6.283); k = (r.uniform(.70, .97) if i < 130 else math.sqrt(r.uniform(0, .75))); R = r.uniform(15, 34) if i < 60 else r.uniform(8, 18)
        cx, cz = math.cos(a)*k*ax, math.sin(a)*k*az; e = r.uniform(.75, 1.25); t = r.uniform(-.6, .6); dx, dz = XX-cx, ZZ-cz
        u, v = (dx*math.cos(t)+dz*math.sin(t))/e, (-dx*math.sin(t)+dz*math.cos(t))*e; d = np.hypot(u, v)/R; an = np.arctan2(v, u); m = 5+i % 3; f = np.max([(u*math.cos(b)+v*math.sin(b)) for b in (np.arange(m)+r.uniform(-.28, .28, m))*2*math.pi/m], 0)/R/.93
        d = .42*d+.58*f; lumps = np.maximum(lumps, R*.60*np.minimum(np.sqrt(np.clip(1-d*d, 0, 1)), .80+.05*np.cos(an*2+i)))
    h = base+lumps*np.clip((1.05-rr)*8, 0, 1); h = cv2.GaussianBlur(h, (0, 0), 1.3)
    tile = rd(DECOR+'garden-tile.png')[34:220, 30:226, :3]; tile = np.concatenate([np.concatenate([tile, tile[:, ::-1]], 1), np.concatenate([tile, tile[:, ::-1]], 1)[::-1]], 0)
    tx = cv2.remap(tile, (np.abs(XX+900)*1.05 % tile.shape[1]).astype(np.float32), ((ZZ+900)*.80 % tile.shape[0]).astype(np.float32), cv2.INTER_LINEAR, borderMode=cv2.BORDER_REFLECT)
    lum = tx@np.float32([.114, .587, .299]); lum = lum/lum.mean(); h = h+5*(cv2.GaussianBlur(lum, (0, 0), 1)-1)
    gx, gz = cv2.Sobel(h, cv2.CV_32F, 1, 0, ksize=3)/8*q, cv2.Sobel(h, cv2.CV_32F, 0, 1, ksize=3)/8*q
    nl = 1/np.sqrt(gx*gx+gz*gz+1); L = (gx*.50+.62-gz*-.30*-1)*nl; cave = np.clip((cv2.GaussianBlur(h, (0, 0), 9)-h)/9, 0, 1)
    L = np.clip(L*1.12-.55*cave, 0, 1)
    ramp = lambda v: np.stack([np.interp(v, [0, .22, .5, .78, 1], c) for c in ([.02, .035, .095, .20, .40], [.07, .14, .30, .50, .72], [.20, .40, .76, .94, 1.])], -1).astype(np.float32)
    col = ramp(np.clip(L*(.40+.60*lum**1.5)*1.04, 0, 1)); under = np.exp(-((XX/262)**4+((ZZ-6)/104)**4)); col *= warm(1-.50*under)
    # seen from above the lawn: every row laid over those behind it
    out = np.zeros((H, W, 4), np.float32); foot = (SFOOT-26)*q; cols = np.arange(W)
    for i in range(D):
        y = np.round(foot+Z[i]*q*pitch-h[i]*q*.82).astype(int); a = np.clip((1.01-rr[i])*40, 0, 1)[:, None]
        for k in range(4 if i < D-1 else 1):
            yy = np.clip(y+k, 0, H-1); out[yy, cols] = np.concatenate([col[i], np.ones((W, 1), np.float32)], 1)*a+out[yy, cols]*(1-a)
    out = cv2.GaussianBlur(out, (0, 0), .7)
    return out, q
def soil_cell():
    """The patch of turned earth the chest stands on: the earth with its shade on the lawn, the grass behind it and over its front rim."""
    e, q = soil(); H, W = e.shape[:2]; x, y = grid(W, H); X, Y = x/q-SW/2, y/q
    cut = SFOOT-9+7*np.clip(np.abs(X)/262, 0, 1)**2                                                # the front rim stands before the chest's foot
    f = np.maximum(np.clip((Y-cut)/9, 0, 1), sm(238, 262, np.abs(X))*(Y > 66))[..., None]
    back, front = e.copy(), e*f
    # the shade round the heap, on the lawn
    sh = np.zeros((H, W), np.float32); a = cv2.GaussianBlur(np.roll(e[..., 3], (int(5*q), int(2*q)), (0, 1)), (0, 0), 6.5*q); sh = np.dstack([np.zeros((H, W, 1)), a[..., None]*.10, np.zeros((H, W, 1)), a[..., None]*.55]).astype(np.float32); sh[..., 1] = sh[..., 3]*.17; sh[..., 2] = sh[..., 3]*.10; sh[..., 0] = sh[..., 3]*.02
    back = over(sh, back)
    # crumbs that rolled off, from the digging sheet
    dig = rd(DECOR+'garden-dig.png'); r = rng_of(9)
    for i in range(20):
        a = r.uniform(.12, .88)*math.pi if i < 13 else r.choice([r.uniform(-.12, .1), r.uniform(.92, 1.1)])*math.pi; k = r.uniform(1.0, 1.10); X0 = SW/2+math.cos(a)*k*322; Y0 = SFOOT-26+math.sin(a)*k*63+2; c = dig[526:590, 316+72*(i % 6):380+72*(i % 6)]
        s = np.zeros_like(c); s[..., 3] = c[..., 3]*.45; z = r.uniform(.28, .62)*q; paste(front, cv2.GaussianBlur(s, (0, 0), 4), X0*q, (Y0+4)*q, z, z*.7); paste(front, c, X0*q, Y0*q, z, z*.85, r.uniform(-30, 30))
    # the grass: behind the heap, then over its rim
    g = np.zeros_like(back); r = rng_of(17)
    for i, (px, py, size, tone) in enumerate([(66, 100, 40, 2), (694, 98, 42, 2), (112, 76, 34, 0), (650, 74, 32, 0), (30, 120, 34, 0), (730, 118, 34, 0)]): tuft(g, px*q, py*q, size*q, 300+i, tone)
    back = over(g, back); g = np.zeros_like(front)
    rim = [(40, 132, 44, 2), (72, 150, 56, 0), (108, 158, 38, 1), (150, 172, 48, 0), (196, 182, 34, 1), (262, 190, 42, 0), (300, 193, 28, 1), (404, 196, 32, 1), (442, 193, 44, 0), (520, 186, 36, 1), (560, 182, 50, 0), (616, 168, 38, 1), (660, 158, 54, 0), (704, 142, 50, 2), (732, 130, 34, 1)]
    for i, (px, py, size, tone) in enumerate(rim):
        s = np.zeros_like(front); X0, Y0 = grid(W, H); d = np.hypot((X0-px*q)/(size*q*.62), (Y0-(py+1)*q)/(size*q*.20)); s[..., 3] = .42*np.clip(1-d, 0, 1); s[..., 1] = s[..., 3]*.18; s[..., 2] = s[..., 3]*.10; g = over(g, s)
        tuft(g, px*q, (py+3)*q, size*q, 100+i, tone)
    front = over(front, g)
    half = lambda im: cv2.resize(im, (SW, SH), interpolation=cv2.INTER_AREA)
    return half(over(back, front))

# ---------------------------------------------------------------------------------------------------------------- light
def radial(n, stops):
    x, y = grid(n, n); r = np.hypot(x-n/2, y-n/2)/(n/2); p = [q[0] for q in stops]
    a = np.interp(r, p, [q[4] for q in stops])/255; c = np.stack([np.interp(r, p, [q[i] for q in stops])/255 for i in (3, 2, 1)], -1)
    return np.dstack([c*a[..., None], a]).astype(np.float32)
def ray():
    """One soft wedge of light standing on its narrow end."""
    w, h = 128, 384; x, y = grid(w, h); q = 1-y/h; half = (.16+.84*q)*w/2; u = np.abs(x-w/2)/half
    a = (1-sm(.22, 1., u))*np.interp(q, [0, .05, .25, .5, .75, 1], [0, .6, 1., .74, .34, 0])
    c = np.stack([np.interp(q, [0, .4, 1], v) for v in ([.68, .38, .24], [.93, .79, .66], [1., 1., 1.])], -1); return np.dstack([c*a[..., None], a]).astype(np.float32)
def ring(n=160):
    x, y = grid(n, n); r = np.hypot(x-n/2, y-n/2)/(n/2); a = np.exp(-((r-.84)/.07)**2)*np.clip((1-r)*12, 0, 1); return np.dstack([a*.86, a*.97, a, a]).astype(np.float32)
def veil():
    """The dusk over the page with a soft clearing round the chest; drawn over the whole screen."""
    w, h = 54, 117; x, y = grid(w, h); d = np.hypot((x-w/2)/(w*.72), (y-h*.64)/(h*.46)); a = .26+.40*sm(.15, 1.15, d)
    return np.dstack([np.full((h, w), .20)*a, np.full((h, w), .115)*a, np.full((h, w), .055)*a, a]).astype(np.float32)

def puff(seed, n=132):
    """A soft cloud of dry earth: a few round lobes run together, light above, warm below, no hard edge."""
    r = rng_of(seed); q = 2; m = n*q; x, y = grid(m, m); x, y = x/q-n/2, y/q-n/2; f = np.zeros((m, m), np.float32); z = f.copy()
    lobes = [(0, 6, 34)]+[(math.cos(a)*r.uniform(19, 27), math.sin(a)*r.uniform(12, 19)+2, r.uniform(18, 27)) for a in np.arange(6)*math.pi/3+r.uniform(-.3, .3, 6)]
    for cx, cy, R in lobes: d = np.hypot(x-cx, y-cy)/R; f = np.maximum(f, 1-d); z = np.maximum(z, R*np.sqrt(np.clip(1-d*d, 0, 1)))
    f = cv2.GaussianBlur(f, (0, 0), 3.5*q); z = cv2.GaussianBlur(z, (0, 0), 2.6*q); gx, gy = np.gradient(z, axis=1)*q, np.gradient(z, axis=0)*q; L = np.clip(.60+(gx*.30+gy*.62)*.62/np.sqrt(1+gx*gx+gy*gy), 0, 1)
    a = sm(.02, .42, f)*.94; c = np.stack([np.interp(L, [0, .45, .8, 1], v) for v in ([.31, .44, .62, .76], [.51, .68, .85, .93], [.70, .85, .95, .99])], -1).astype(np.float32)
    return cv2.resize(np.dstack([c*a[..., None], a]).astype(np.float32), (n, n), interpolation=cv2.INTER_AREA)

# ---------------------------------------------------------------------------------------------------------------- the coins that fly
SPIN, SPINS = 124, 8
def spins():
    """Half a turn of the game's coin about its upright axis in eight phases, with a thick edge."""
    global COIN
    if COIN is None: COIN = rd(ICONS+'currency-coin.png')
    im = COIN; ch, cw = im.shape[:2]; q = 2; C = SPIN*q; o = []
    for i in range(SPINS):
        an = math.pi*(i+.5)/SPINS; cs, sn = abs(math.cos(an)), math.sin(an); fx = max(cs, .03); k = (C-14)/ch; off = .135*C*sn; side = 1 if math.cos(an) >= 0 else -1; cell = np.zeros((C, C, 4), np.float32)
        def put(p, ox):
            w = cv2.warpAffine(p, np.float32([[k*fx, 0, C/2+ox-k*fx*cw/2], [0, k, C/2-k*ch/2]]), (C, C), flags=cv2.INTER_AREA); cell[:] = w+cell*(1-w[..., 3:])
        yy = np.linspace(0, 1, ch, dtype=np.float32)[:, None, None]; e = np.dstack([np.broadcast_to(np.float32([.05, .52, .93]), (ch, cw, 3))*(1.10-.45*yy)*im[..., 3:], im[..., 3]]).astype(np.float32); e = np.clip(e, 0, 1)
        m = max(2, int(off)+1)
        for j in range(m): put(e, -side*off/2+side*off*j/m)
        lit = im.copy(); lit[..., :3] *= 1-.10*sn
        if side < 0: lit = lit[:, ::-1]
        if cs > .12: put(lit, side*off/2)
        o.append(cv2.resize(cell, (SPIN, SPIN), interpolation=cv2.INTER_AREA))
    return o
def edge_disc(n=128):
    """The big coin's edge: a plain disc of the coin's dark gold."""
    x, y = grid(n, n); r = np.hypot(x-n/2, y-n/2); a = np.clip(n/2-1-r, 0, 1); k = (1.10-.45*y/n)[..., None]; c = np.clip(np.float32([.05, .52, .93])*k, 0, 1); return np.dstack([c*a[..., None], a]).astype(np.float32)

# ---------------------------------------------------------------------------------------------------------------- the sheets
def pack(cells, width, pad=3):
    """Rows of cells, tall ones first, pad px clear of each other (a cell is drawn down to a fifth of its size, so its mipmaps must not reach the next): {name: (x, y)} and the sheet."""
    at = {}; x = y = pad; row = 0
    for n, im in sorted(cells.items(), key=lambda kv: (-kv[1].shape[0], kv[0])):
        h, w = im.shape[:2]
        if x+w+pad > width: x = pad; y += row+pad; row = 0
        at[n] = (x, y); x += w+pad; row = max(row, h)
    sheet = np.zeros((y+row+pad, width, 4), np.float32)
    for n, im in cells.items(): sheet[at[n][1]:at[n][1]+im.shape[0], at[n][0]:at[n][0]+im.shape[1]] = im
    return sheet, at
def write(path, sheet):
    q = straight(sheet); q[sheet[..., 3] < .002] = 0; cv2.imwrite(path, np.clip(q*255+.5, 0, 255).astype(np.uint8), [cv2.IMWRITE_PNG_COMPRESSION, 9, cv2.IMWRITE_PNG_STRATEGY, cv2.IMWRITE_PNG_STRATEGY_FILTERED])
def code(rigs, shared, size):
    """The kit's file: every cell's box in its sheet, and the rigs' numbers."""
    n = lambda v: ('%.3f' % v).rstrip('0').rstrip('.')+'f'
    title = lambda k: ''.join(p.capitalize() for p in k.split('_'))
    box = lambda c: 'new Box(%df, %df, %df, %df)' % (c[0], c[1], c[0]+c[2], c[1]+c[3])
    o = ['// Written by tools/mini-chests/gen_chest.py from the cells of Decor/chest-opening.png and Decor/chest-<name>.png; do not edit by hand.',
         'namespace Bloomlings.Client.UI.Design', '{',
         '    /// <summary>The cells of the mini-games\' chest opening (<c>Decor/chest-opening.png</c>, <see cref="ChestOpening"/>), in the sheet\'s own pixels.</summary>',
         '    public static class ChestOpeningSheet', '    {', '        public const int Width = %d, Height = %d;' % size, '']
    spin = [k for k in shared if k.startswith('spin')]; puff_ = [k for k in shared if k.startswith('puff')]
    o += ['        public static readonly Box %s = %s;' % (title(k), box(c)) for k, c in shared.items() if k not in spin+puff_]
    o += ['', "        /// <summary>The coin's half turn about its upright axis, from its face on.</summary>", '        public static readonly Box[] Spin =', '        {'] + ['            %s,' % box(shared[k]) for k in spin] + ['        };']
    o += ['', '        /// <summary>Soft puffs of dust.</summary>', '        public static readonly Box[] Puffs =', '        {'] + ['            %s,' % box(shared[k]) for k in puff_] + ['        };']
    o += ['', "        /// <summary>Where the chest's foot stands in the soil's cell, from its top.</summary>", '        public const float SoilFoot = %s;' % n(SFOOT), '    }']
    for name, (cells, r, (w, h)) in rigs.items():
        o += ['', '    /// <summary>', "    /// The %s chest's rig (<c>Decor/chest-%s.png</c>, <see cref=\"ChestRig\"/>): its parts' cells in the sheet's pixels and where each lies in the" % (name, name),
              "    /// open picture it was cut from (rig units).", '    /// </summary>',
              '    public static class Chest%sSheet' % title(name), '    {', '        public const int Width = %d, Height = %d;' % (w, h), '']
        o += ['        public static readonly ChestPart %s = new ChestPart(%s, new Box(%s, %s, %s, %s));' % (title(k), box(c), *(n(v) for v in at)) for k, (c, at) in cells.items()]
        o += ['', "        /// <summary>The picture's lines: the foot's middle; the front wall's upper edge, the shut lid's lower edge; the hinge; the open lid's lip; the tops of the shut and of the open lid.</summary>",
              '        public const float FootX = %s, FootY = %s, Rim = %s, Seam = %s, Hinge = %s, Lip = %s, TopShut = %s, TopOpen = %s, HalfWidth = %s;' % tuple(n(v) for v in (r['foot'][0], r['foot'][1], r['rim'], r['seam'], r['hinge'], r['lip'], r['top'][0], r['top'][1], r['half'])),
              '', '        /// <summary>Whether the clasp hangs from the lid over the front (else it is the front\'s, over the lid).</summary>', '        public const bool Clasped = %s;' % ('true' if r['over'] else 'false'), '    }']
    return '\n'.join(o+['}', ''])
def record(f, im): print(f, im.shape[1], 'x', im.shape[0], os.path.getsize(DECOR+f), 'bytes', hashlib.sha256(open(DECOR+f, 'rb').read()).hexdigest())
def main():
    rigs = {}
    for name in RIGS:
        cells, meta = (rig_clasped if 'clasped' in RIGS[name] else rig)(name); trim, where = {}, {}
        for n, im in cells.items():
            ys, xs = np.where(im[..., 3] > .004); x0, y0, x1, y1 = max(xs.min()-1, 0), max(ys.min()-1, 0), min(xs.max()+2, im.shape[1]), min(ys.max()+2, im.shape[0]); where[n] = (x0/S, y0/S, x1/S, y1/S); im = im[y0:y1, x0:x1]; k = FINE if 'clasped' in RIGS[name] else 1; trim[n] = im if k == 1 else cv2.resize(im, (round(im.shape[1]*k), round(im.shape[0]*k)), interpolation=cv2.INTER_AREA)
        sheet, at = pack(trim, SHEET, 12); f = 'chest-%s.png' % name; write(DECOR+f, sheet); record(f, sheet); rigs[name] = ({n: ((*at[n], im.shape[1], im.shape[0]), where[n]) for n, im in trim.items()}, meta, (sheet.shape[1], sheet.shape[0]))
        folder = DECOR if 'clasped' in RIGS[name] else EXTRAS
        for src in (folder+RIGS[name]['closed'], folder+RIGS[name]['opened'], ICONS+'currency-coin.png'): origin(src)
    fx = {'soil': soil_cell()}
    fx['glow'] = radial(192, [(0, 255, 240, 182, 240), (.2, 255, 230, 148, 190), (.45, 255, 208, 104, 96), (.75, 255, 192, 80, 26), (1, 255, 186, 70, 0)])
    fx['flash'] = radial(192, [(0, 255, 255, 250, 255), (.35, 255, 253, 232, 245), (.6, 255, 242, 180, 150), (.82, 255, 226, 130, 38), (1, 255, 215, 110, 0)])
    fx |= {'ray': ray(), 'ring': ring(), 'veil': veil(), 'disc': edge_disc()} | {'puff%d' % i: puff(70+i) for i in range(2)} | {'spin%d' % i: im for i, im in enumerate(spins())}
    fx['coin_flat'] = coin_lying(108, -4, .46, 1.0, .15)[34:114, 12:134]
    sheet, at = pack(fx, 1160, 6); write(DECOR+'chest-opening.png', sheet); record('chest-opening.png', sheet)
    for src in (ICONS+'currency-coin.png', DECOR+'garden-tile.png', DECOR+'garden-dig.png'): origin(src)
    with open(KIT, 'w', encoding='utf-8', newline='\n') as f: f.write(code(rigs, {n: (*at[n], im.shape[1], im.shape[0]) for n, im in fx.items()}, (sheet.shape[1], sheet.shape[0])))
def origin(src): print('  from', os.path.relpath(src, REPO), hashlib.sha256(open(src, 'rb').read()).hexdigest())
SHEET = 1510                                 # a chest's sheet: wide enough for two of its parts
FINE = .75                                   # the clasped chests' cells beside S: their pictures were drawn near their shown size
if __name__ == '__main__':
    if '--look' in sys.argv: name = sys.argv[sys.argv.index('--look')+1]; (rig_clasped if 'clasped' in RIGS[name] else rig)(name, HERE)
    else: main()
