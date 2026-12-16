"""The in-level buttons in the owner's blue look of 2026-12-14 (the owner, 2026-12-16: "pause, restart, settings in the
popup, fast forward are still the old ones; apply the new buttons"), and the Scene Album's two header buttons of the
owner's mockup of the same day (All Scenes and back to the page).

Usage: python3 -I controls_2026_12_16.py <control-settings-v4.png> <out>

The owner drew back and Settings only (control-back-v4.png, control-settings-v4.png). This takes the Settings button,
fills its gear and the gear's shadow back with the blue face (a smooth Laplace fill from the face round it), and draws the
other glyphs on that face in the gear's own manner: a cream fill lighter at the top, a tan bevel along the lower edges, a
faint light along the upper ones and a soft dark shadow under it. It writes, PNG32:

  control-pause-v4.png    512 x 512  two rounded bars (the level's Pause)
  control-restart-v4.png  512 x 512  a round arrow (the pause card's Restart)
  control-home-v4.png     512 x 512  a house (the pause card's Home)
  speed-off-v4.png        901 x 512  the blue pill with two chevrons (fast forward off; "2x" is drawn by the game)
  speed-on-v4.png         901 x 512  the same in the green of the owner's plus button (fast forward on)
  control-scenes-v4.png   512 x 512  four rounded squares (the Scene Album's All Scenes; the owner's mockup of 2026-12-16)
  control-book-v4.png     512 x 512  an open book (All Scenes back to the album's page)

The pills keep the old speed crop's aspect (533 : 303) so they fill the same box; their middle is the square's middle
column stretched. Copy them to client/Assets/Bloomlings/UI/Resources/Navigation/.
"""
import sys, os, math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

src, out_root = sys.argv[1], sys.argv[2]
os.makedirs(out_root, exist_ok=True)
S = 512
SS = 4  # supersampling of the glyph masks

base = np.asarray(Image.open(src).convert('RGBA')).astype(np.float64)
assert base.shape[:2] == (S, S), base.shape
rgb, alpha = base[..., :3].copy(), base[..., 3].copy()

# --- the blank face -------------------------------------------------------------------------------------------------------
r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
blue = (b - r > 60) & (alpha > 200)
outside = Image.fromarray(np.where(blue, 255, 0).astype(np.uint8))
ImageDraw.floodfill(outside, (0, 0), 128)
o = np.asarray(outside)
holes = (o == 0)
holes[:100, :] = False; holes[412:, :] = False; holes[:, :100] = False; holes[:, 412:] = False
face = blue | holes


def dilate(mask, px):
    im = Image.fromarray(np.where(mask, 255, 0).astype(np.uint8)).filter(ImageFilter.MaxFilter(2 * px + 1))
    return np.asarray(im) > 0


# The gear with its hole (a disc round the gear's box), a ring round it and its shadow below are filled again.
gy_, gx_ = np.nonzero(holes)
gcx, gcy = (gx_.min() + gx_.max()) / 2, (gy_.min() + gy_.max()) / 2
grad = max(gx_.max() - gx_.min(), gy_.max() - gy_.min()) / 2 + 14
yy, xx = np.mgrid[0:S, 0:S]
disc = (xx - gcx) ** 2 + (yy - gcy) ** 2 <= grad ** 2
region = disc | dilate(holes, 12)
for dy in range(1, 24):
    region[dy:, :] |= (disc | dilate(holes, 12))[:-dy, :]
region &= face
known = face & ~region
fill = rgb.copy()
ys, xs = np.nonzero(region)
# A first guess along each row and column between the known face at both ends, then a Laplace relaxation.
for c in range(3):
    ch = fill[..., c]
    row_guess = ch.copy(); col_guess = ch.copy()
    for y in np.unique(ys):
        row = region[y]; idx = np.nonzero(row)[0]
        left, right = idx.min() - 1, idx.max() + 1
        t = (idx - left) / (right - left)
        row_guess[y, idx] = ch[y, left] * (1 - t) + ch[y, right] * t
    for x in np.unique(xs):
        col = region[:, x]; idx = np.nonzero(col)[0]
        top, bottom = idx.min() - 1, idx.max() + 1
        t = (idx - top) / (bottom - top)
        col_guess[idx, x] = ch[top, x] * (1 - t) + ch[bottom, x] * t
    ch[region] = (row_guess[region] + col_guess[region]) / 2
    for _ in range(2500):
        avg = (np.roll(ch, 1, 0) + np.roll(ch, -1, 0) + np.roll(ch, 1, 1) + np.roll(ch, -1, 1)) / 4
        ch[region] = avg[region]
    fill[..., c] = ch
blank = fill


# --- glyphs ---------------------------------------------------------------------------------------------------------------
def canvas(w, h):
    im = Image.new('L', (w * SS, h * SS), 0)
    return im, ImageDraw.Draw(im)


def finish(im, w, h, round_px=0.0):
    """The supersampled mask, its corners rounded a little (blur and threshold), down to the picture's size as a float."""
    if round_px > 0:
        im = im.filter(ImageFilter.GaussianBlur(round_px * SS)).point(lambda v: 255 if v >= 128 else 0)
    im = im.resize((w, h), Image.LANCZOS)
    return np.asarray(im).astype(np.float64) / 255.0


def blur(arr, radius):
    im = Image.fromarray(np.clip(arr * 255, 0, 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(radius))
    return np.asarray(im).astype(np.float64) / 255.0


CREAM_TOP = np.array([255, 249, 236.0])
CREAM_BOTTOM = np.array([252, 238, 213.0])
TAN = np.array([226, 199, 156.0])
LIGHT = np.array([255, 255, 253.0])


def emboss(face_rgb, mask, unit):
    """The gear's manner: a soft dark shadow under the glyph, then the cream glyph with its bevel."""
    h, w = mask.shape
    drop = int(round(.024 * unit))
    shadow = np.zeros_like(mask); shadow[drop:, :] = mask[:-drop, :]
    shadow = blur(shadow, .016 * unit)
    out = face_rgb * (1 - .34 * shadow[..., None])
    soft = blur(mask, .011 * unit)
    gy, gx = np.gradient(soft)
    lit = .45 * gx + .9 * gy
    peak = max(1e-6, np.percentile(np.abs(lit[mask > .5]), 99.5))
    lit = np.clip(lit / peak, -1, 1)
    rows = np.nonzero(mask.max(axis=1) > .5)[0]
    t = np.clip((np.arange(h) - rows.min()) / max(1, rows.max() - rows.min()), 0, 1)[:, None, None]
    col = CREAM_TOP * (1 - t) + CREAM_BOTTOM * t
    col = np.broadcast_to(col, (h, w, 3)).copy()
    dark = np.clip(-lit, 0, 1)[..., None] ** .8
    bright = np.clip(lit, 0, 1)[..., None] * .55
    col = col * (1 - dark) + TAN * dark
    col = col * (1 - bright) + LIGHT * bright
    m = mask[..., None]
    return out * (1 - m) + col * m


def save(rgb_arr, a_arr, name):
    im = np.dstack([np.clip(rgb_arr, 0, 255), a_arr]).round().astype(np.uint8)
    Image.fromarray(im, 'RGBA').save(os.path.join(out_root, name), optimize=True)
    print(name, im.shape[1], 'x', im.shape[0])


def pause_mask():
    im, d = canvas(S, S)
    bw, bh, gap = .135 * S, .40 * S, .085 * S
    cy = .5 * S
    for cx in (S / 2 - gap / 2 - bw / 2, S / 2 + gap / 2 + bw / 2):
        d.rounded_rectangle([(cx - bw / 2) * SS, (cy - bh / 2) * SS, (cx + bw / 2) * SS, (cy + bh / 2) * SS], radius=bw * .42 * SS, fill=255)
    return finish(im, S, S)


def restart_mask():
    im, d = canvas(S, S)
    cx, cy, R, th = .5 * S, .515 * S, .165 * S, .088 * S
    a0, a1 = math.radians(318), math.radians(618)  # clockwise on the screen, the gap at the upper right
    pts_out, pts_in = [], []
    for k in range(181):
        a = a0 + (a1 - a0) * k / 180
        pts_out.append((cx + (R + th / 2) * math.cos(a), cy + (R + th / 2) * math.sin(a)))
        pts_in.append((cx + (R - th / 2) * math.cos(a), cy + (R - th / 2) * math.sin(a)))
    d.polygon([(x * SS, y * SS) for x, y in pts_out + pts_in[::-1]], fill=255)
    sx, sy = cx + R * math.cos(a0), cy + R * math.sin(a0)
    d.ellipse([(sx - th / 2) * SS, (sy - th / 2) * SS, (sx + th / 2) * SS, (sy + th / 2) * SS], fill=255)
    ex, ey = cx + R * math.cos(a1), cy + R * math.sin(a1)
    tx, ty = -math.sin(a1), math.cos(a1)  # the clockwise tangent at the end
    nx, ny = math.cos(a1), math.sin(a1)
    # The head reaches well out of the ring but only a little into it, so it does not poke into the middle.
    outer, inner, length = .135 * S, th / 2 + .03 * S, .14 * S
    tri = [(ex + nx * outer, ey + ny * outer), (ex - nx * inner, ey - ny * inner), (ex + tx * length + nx * .02 * S, ey + ty * length + ny * .02 * S)]
    d.polygon([(x * SS, y * SS) for x, y in tri], fill=255)
    return finish(im, S, S, round_px=.012 * S)


def home_mask():
    im, d = canvas(S, S)
    cx = .5 * S
    roof = [(cx, .265 * S), (cx + .225 * S, .475 * S), (cx - .225 * S, .475 * S)]
    d.polygon([(x * SS, y * SS) for x, y in roof], fill=255)
    d.rectangle([(cx + .09 * S) * SS, .30 * S * SS, (cx + .15 * S) * SS, .42 * S * SS], fill=255)  # the chimney
    d.rounded_rectangle([(cx - .16 * S) * SS, .44 * S * SS, (cx + .16 * S) * SS, .72 * S * SS], radius=.03 * S * SS, fill=255)
    # The door, cut out with a round top.
    dw, top, bottom = .085 * S, .565 * S, .72 * S
    d.rectangle([(cx - dw / 2) * SS, (top + dw / 2) * SS, (cx + dw / 2) * SS, (bottom + .02 * S) * SS], fill=0)
    d.ellipse([(cx - dw / 2) * SS, top * SS, (cx + dw / 2) * SS, (top + dw) * SS], fill=0)
    return finish(im, S, S, round_px=.014 * S)


def scenes_mask():
    im, d = canvas(S, S)
    side, gap = .178 * S, .05 * S
    for cx in (S / 2 - gap / 2 - side / 2, S / 2 + gap / 2 + side / 2):
        for cy in (S / 2 - gap / 2 - side / 2, S / 2 + gap / 2 + side / 2):
            d.rounded_rectangle([(cx - side / 2) * SS, (cy - side / 2) * SS, (cx + side / 2) * SS, (cy + side / 2) * SS], radius=side * .26 * SS, fill=255)
    return finish(im, S, S)


def book_mask():
    """Two pages open from the spine, their tops and bottoms dipping towards it, a thin gap down the middle."""
    im, d = canvas(S, S)
    cx, top, bottom, half, dip, gap = .5 * S, .3 * S, .675 * S, .265 * S, .045 * S, .018 * S
    for m in (-1, 1):
        pts = []
        for k in range(41):  # the top: from the spine (lower) out to the edge (higher), a gentle curve
            t = k / 40
            pts.append((cx + m * (gap + (half - gap) * t), top + dip * (1 - t) ** 2))
        for k in range(41):  # the bottom: from the edge back to the spine, dipping
            t = 1 - k / 40
            pts.append((cx + m * (gap + (half - gap) * t), bottom + dip * (1 - t) ** 1.5))
        d.polygon([(x * SS, y * SS) for x, y in pts], fill=255)
    return finish(im, S, S, round_px=.012 * S)


def chevrons_mask(w, h):
    im, d = canvas(w, h)
    th, half, depth = .11 * h, .19 * h, .15 * h
    cy = .5 * h
    for x0 in (.25 * w, .25 * w + .19 * h):  # near the "2x" (the owner, 2026-12-16: "a little to the right, closer")
        pts = [(x0, cy - half), (x0 + depth, cy), (x0, cy + half)]
        d.line([(x * SS, y * SS) for x, y in pts], fill=255, width=int(th * SS), joint='curve')
        for x, y in (pts[0], pts[2]):
            d.ellipse([(x - th / 2) * SS, (y - th / 2) * SS, (x + th / 2) * SS, (y + th / 2) * SS], fill=255)
    return finish(im, w, h)


# Squares.
for name, mask in (('control-pause-v4.png', pause_mask()), ('control-restart-v4.png', restart_mask()), ('control-home-v4.png', home_mask()),
                   ('control-scenes-v4.png', scenes_mask()), ('control-book-v4.png', book_mask())):
    save(emboss(blank, mask, S), alpha, name)

# Pills: the square's halves at the ends, its middle column stretched between them.
W = int(round(S * 533 / 303))
half = S // 2
pill = np.zeros((S, W, 3)); pill_a = np.zeros((S, W))
pill[:, :half] = blank[:, :half]; pill_a[:, :half] = alpha[:, :half]
pill[:, W - half:] = blank[:, half:]; pill_a[:, W - half:] = alpha[:, half:]
mid = (blank[:, half - 1:half + 1].mean(axis=1))[:, None, :]
pill[:, half:W - half] = mid; pill_a[:, half:W - half] = alpha[:, half - 1:half + 1].mean(axis=1)[:, None]


def to_green(arr, a_arr):
    """The blue face in the green of the owner's plus button: the hue turned, a little more saturated, the cream kept."""
    im = Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8), 'RGB').convert('HSV')
    hsv = np.asarray(im).astype(np.float64)
    hh, ss, vv = hsv[..., 0], hsv[..., 1], hsv[..., 2]
    bluish = (hh > 115) & (hh < 175)
    weight = np.clip((ss - 25) / 50, 0, 1) * bluish
    hh2 = np.where(bluish, hh - 76, hh)
    ss2 = np.clip(ss * 1.12, 0, 255)
    vv2 = vv * .94
    out = np.dstack([hh2, ss * (1 - weight) + ss2 * weight, vv * (1 - weight) + vv2 * weight]).round().astype(np.uint8)
    return np.asarray(Image.fromarray(out, 'HSV').convert('RGB')).astype(np.float64)


chev = chevrons_mask(W, S)
save(emboss(pill, chev, S), pill_a, 'speed-off-v4.png')
save(emboss(to_green(pill, pill_a), chev, S), pill_a, 'speed-on-v4.png')
