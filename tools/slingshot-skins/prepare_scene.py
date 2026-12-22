"""Slingshot+'s scene pictures (the owner's AI-made pictures of 2026-12-14): the background, four tables with
tablecloths and the "Twig's Slingshot" logo, prepared for the page (product/plans/slingshot-skins-2026-12-14.md §3,
product/previews/slingshot-skins-2026-12-14/templates/README.md "The scene").

The tables are drawn with mild perspective (the top's back edge narrower than its front, the cloth hanging well below
the top, the back legs inside the front ones); the game's view is a parallel projection from 16 degrees above
(PhysicsView): the physics top is a rectangle 5.4 cells wide (6.6 until the packs of 2026-12-22, drawn a fifth larger) and 2.2 * sin 16 = 0.61 cells deep on the page, its front
face 0.3 cell, the floor 2.15 cells under it. Each table is fitted to that:

1. its alpha is cleaned: the table's own connected shape is kept (with its antialiased rim), the noise specks and the
   fringe round it go, and near-opaque alpha (248+) is made opaque;
2. the top face is un-tapered: each of its rows is stretched across so the back edge is as wide as the front edge
   (the side lines fitted on the silhouette), its rows spaced as a parallel view spaces them (perspective-correct, from
   the same lines), and its rows squeezed into the projected 0.61-cell top;
3. below the top's front edge the picture is not stretched across; the front face, the cloth, the apron and the legs
   are squeezed down by one scale (--cloth uniform, 0.77-0.85 of their scale across) so the front legs' feet stand on
   the physics floor (y -2.15) at z -1.0. (Tried: the cloth at its own proportions, --cloth 1, left the legs at 0.50-0.71
   and the tables looked like squat benches; --cloth 0.9 in between. One scale reads as the same table seen from a
   little higher.);
4. every table lands on one canvas of the same size and origin (CELL px a cell, the physics top's left end and the
   view plane's V = 0 at the same pixels), so the game draws any of them with the same numbers.

The game cuts each table into three slices along the rows and columns it is told (SlingshotScenePictures in the kit):
the top with its cloth (rows above the legs), and the left and right legs, each drawn at its piece's place in the
volumes' far-to-near order.

Usage: python3 -I tools/slingshot-skins/prepare_scene.py [source folder] [--cloth uniform] [--taper 1.0] [--sheet out.png]
  source folder: the owner's originals (default tools/slingshot-skins/source/scene/)
  --cloth: the cloth's vertical scale as a share of its scale across (1 = its own proportions, the legs taking the
           rest), or uniform (the default: the cloth and the legs at one scale)
  --taper: how much of the top's taper is taken out (1 = the back as wide as the front, 0.5 = half)
  --sheet: also write a review sheet of the originals and the fitted tables
Writes the pictures into client/Assets/Bloomlings/Art/Decor/Resources/Decor/ and the record
tools/slingshot-skins/scene.json (sources' and outputs' SHA-256, the measured geometry, the slice lines), and prints
the slice lines for the kit."""
import hashlib, io, json, math, os, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
DECOR = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor')

# The physics (client/Assets/Bloomlings/Meta/MiniGames/SlingshotPhysicsVolumes.cs, PhysicsView): never changed here.
PITCH = 0.28
TABLE_WIDTH, TABLE_DEPTH, FLOOR_Y = 5.4, 2.2, -2.15
COS, SIN = math.cos(PITCH), math.sin(PITCH)
TOP_BACK_V = (TABLE_DEPTH / 2) * SIN       # +0.304: the top's back edge on the view plane
TOP_FRONT_V = -(TABLE_DEPTH / 2) * SIN     # -0.304: its front edge
LEG_FRONT_Z = -1.0                         # the front legs' front faces, a little inside the top's front edge (-1.1)
FLOOR_V = FLOOR_Y * COS + LEG_FRONT_Z * SIN  # -2.343: the front legs' feet

# The fitted canvas: CELL px a cell (the owner's tables come at about 195 px a cell across), the view plane from
# U = CANVAS_U0 (left) and V = CANVAS_V0 (top), CANVAS_W x CANVAS_H px. The top's front edge spans the physics top
# plus OVERHANG cells at each end; the back outline sits BACK_RIM cells past the physics back edge.
CELL = 192
OVERHANG = 0.08
BACK_RIM = 0.02
CANVAS_U0, CANVAS_V0 = -0.4, TOP_BACK_V + 0.1
CANVAS_W = int(round((TABLE_WIDTH + 0.8) * CELL))   # 1190
CANVAS_H = int(round((CANVAS_V0 - (FLOOR_V - 0.06)) * CELL))

# Measured on the owner's originals (1122 x 1402 each; px from the top). y_front is the top's front edge: on the wooden
# tops (yellow, pink) the board's lit front edge; on the cloth-covered ones (red, blue) the fold, where the pattern's
# lines stop converging (tracked column by column: red's check columns and blue's stripes are vertical from these rows
# on). Everything else is measured from the alpha by measure().
TABLES = [
    # name (the game's picture), source, y_front
    ('slingshot-table-yellow', 'table-yellow-gingham.png', 600),
    ('slingshot-table-red', 'table-red-gingham.png', 645),
    ('slingshot-table-pink', 'table-pink-dots.png', 590),
    ('slingshot-table-blue', 'table-blue-stripes.png', 650),
]
BACKGROUND = ('slingshot-background.jpg', 'background-spring-meadow.png')
LOGO = ('slingshot-logo.png', 'slingshot-logo.png')
LOGO_WIDTH = 768        # a little over twice its width in the header on a 1080 px page (about 340 px)
JPEG_QUALITY = 90       # as the backgrounds (specs/005-reference-look/pictures.md B)

# The background's horizon (px of the owner's meadow of 2026-12-22, 802 x 1961, measured on its rows), where the open lawn begins;
# the game puts it on its camera's horizon. The fairs before it, background-spring-fair-2.png (in the game until then: its big
# tents and target stood right behind the things) and background-spring-fair.png, are kept as sources.
# On tall phones the picture must reach higher over its horizon than it is painted, so its sky, plain at the top, goes on for
# BACKGROUND_SKY rows more (each column of the blurred top row, going on with the sky's own slope down the first rows).
BACKGROUND_SKY = 200
BACKGROUND_HORIZON_ROW = 780 + BACKGROUND_SKY


def more_sky(picture, rows):
    """The picture with `rows` rows of its own plain sky added on its top, dithered so the gradient shows no bands."""
    a = np.asarray(picture, np.float64)
    top = a[:12].mean(axis=0)
    kernel = np.hanning(161)
    kernel /= kernel.sum()
    top = np.stack([np.convolve(np.pad(top[:, c], 80, 'edge'), kernel, 'valid') for c in range(3)], -1)
    slope = (a[60:120].mean(axis=(0, 1)) - a[:60].mean(axis=(0, 1))) / 60.0
    up = np.arange(rows, 0, -1, dtype=np.float64)[:, None, None]
    # The slope dies away over the added rows, so the sky's top settles on one blue.
    fall = rows * 0.5 * (1.0 - np.exp(-up / (rows * 0.5)))
    sky = top[None] - (slope[None, None] * fall)
    # The seam: the picture's own first rows glide into it.
    ease = np.clip(np.arange(40) / 40.0, 0, 1)[:, None, None]
    a[:40] = (a[:40] * ease) + ((top[None] + (slope[None, None] * np.arange(40)[:, None, None])) * (1 - ease))
    noise = np.random.default_rng(7).uniform(-0.5, 0.5, sky.shape)
    return Image.fromarray(np.uint8(np.clip(np.round(np.concatenate([sky + noise, a])), 0, 255)), 'RGB')


def sha(path):
    with open(path, 'rb') as f:
        return hashlib.sha256(f.read()).hexdigest()


def clean_alpha(rgba, seed=None, threshold=96, rim=3):
    """The picture's own connected shape: the component of alpha >= threshold round the seed (the densest point when
    none is given), widened by `rim` px for its antialiased edge; everything else transparent. Near-opaque alpha (248+)
    becomes opaque, and colour under alpha 0 is cleared."""
    a = rgba[..., 3]
    mask = Image.fromarray(np.where(a >= threshold, 255, 0).astype(np.uint8), 'L').copy()
    if seed is None:
        dense = np.asarray(mask.filter(ImageFilter.BoxBlur(25)))
        sy, sx = np.unravel_index(np.argmax(dense), dense.shape)
        seed = (int(sx), int(sy))
    if mask.getpixel(seed) != 255:
        raise ValueError('the seed %s is not inside the picture' % (seed,))
    ImageDraw.floodfill(mask, seed, 128)
    main = np.asarray(mask) == 128
    keep = main.copy()
    for dy in range(-rim, rim + 1):
        for dx in range(-rim, rim + 1):
            if dx * dx + dy * dy <= rim * rim:
                keep |= np.roll(np.roll(main, dy, 0), dx, 1)
    out = rgba.copy()
    alpha = np.where(keep, a, 0)
    alpha = np.where(alpha >= 248, 255, alpha)
    out[..., 3] = alpha
    out[alpha == 0, :3] = 0
    return out, int((a > 0).sum() - (alpha > 0).sum())


def premultiplied(rgba):
    f = rgba.astype(np.float64)
    f[..., :3] *= f[..., 3:4] / 255.0
    return f


def unpremultiplied(f):
    out = np.zeros(f.shape, np.float64)
    a = f[..., 3]
    nz = a > 0.5
    out[..., 3] = a
    out[nz, :3] = f[nz, :3] * 255.0 / a[nz, None]
    return np.clip(np.round(out), 0, 255).astype(np.uint8)


def runs(row):
    xs = np.nonzero(row)[0]
    if len(xs) == 0:
        return []
    out, start, prev = [], xs[0], xs[0]
    for x in xs[1:]:
        if x != prev + 1:
            out.append((int(start), int(prev)))
            start = x
        prev = x
    out.append((int(start), int(prev)))
    return out


def measure(rgba, y_front):
    """The table's geometry on the owner's picture: the top's back row, the side lines of its top face (fitted on the
    silhouette's straight part), its widths at the back and the front edge, the row under the cloth and the apron where
    only legs go on (legs_top), the front legs' feet (floor row) and their columns."""
    a = rgba[..., 3] >= 128
    h, w = a.shape
    middle = a[:, int(w * 0.3):int(w * 0.7)]
    y_back = int(np.nonzero(middle.any(axis=1))[0][0])
    ys = np.arange(y_back + 12, y_front - 14)
    left = np.array([runs(a[y])[0][0] for y in ys], float)
    right = np.array([runs(a[y])[-1][1] + 1 for y in ys], float)
    kl, bl = np.polyfit(ys, left, 1)
    kr, br = np.polyfit(ys, right, 1)
    fit_err = float(max(np.abs(kl * ys + bl - left).max(), np.abs(kr * ys + br - right).max()))
    # Under the cloth: the lowest row the shape runs down to without a break at the middle columns.
    lows = []
    for x in range(int(w * 0.25), int(w * 0.75), 4):
        col = a[:, x]
        y = int(np.nonzero(col)[0][0])
        while y + 1 < h and col[y + 1]:
            y += 1
        lows.append(y)
    legs_top = max(lows) + 1
    floor = int(np.nonzero(a.any(axis=1))[0][-1]) + 1
    feet = runs(a[floor - 24])
    return {
        'yBack': y_back, 'yFront': y_front, 'legsTop': legs_top, 'floor': floor,
        'left': (kl, bl), 'right': (kr, br), 'fitError': round(fit_err, 2),
        'widthBack': (kr * y_back + br) - (kl * y_back + bl),
        'widthFront': (kr * y_front + br) - (kl * y_front + bl),
        'feet': [feet[0], feet[-1]],
    }


def fit_table(rgba, m, cloth=1.0, taper=1.0, supersample=2):
    """The table warped onto the game's canvas (see the module's notes): returns the canvas (RGBA) and its slice lines."""
    kl, bl = m['left']
    kr, br = m['right']
    yb, yf, lt, fl = m['yBack'], m['yFront'], m['legsTop'], m['floor']
    xl_f = kl * yf + bl
    w_f = m['widthFront']
    w_b = m['widthBack']
    span = TABLE_WIDTH + 2 * OVERHANG
    sx = span * CELL / w_f                  # canvas px per source px across
    if cloth == 'uniform':
        # One scale from the top's front edge down to the feet: the cloth, the apron and the legs alike.
        cloth = (TOP_FRONT_V - FLOOR_V) * CELL / ((fl - yf) * sx)
    else:
        cloth = float(cloth)
    v_back = TOP_BACK_V + BACK_RIM
    v_lt = TOP_FRONT_V - (lt - yf) * sx * cloth / CELL
    if v_lt <= FLOOR_V + 0.3:
        raise ValueError('the cloth reaches the floor at this scale')

    def source_row(v):
        """The source row (float) of a view-plane height v, piece by piece."""
        y = np.empty_like(v)
        top = v >= TOP_FRONT_V
        t = (v_back - v[top]) / (v_back - TOP_FRONT_V)
        # Perspective-correct rows: depth goes with 1 / width, and width is linear in the row.
        inv = 1.0 / w_b + t * (1.0 / w_f - 1.0 / w_b)
        width = 1.0 / inv
        y[top] = yb + (width - w_b) / (w_f - w_b) * (yf - yb)
        cl = (v < TOP_FRONT_V) & (v >= v_lt)
        y[cl] = yf + (TOP_FRONT_V - v[cl]) * CELL / (sx * cloth)
        lg = v < v_lt
        y[lg] = lt + (v_lt - v[lg]) / (v_lt - FLOOR_V) * (fl - lt)
        return y

    n_w, n_h = CANVAS_W * supersample, CANVAS_H * supersample
    us = CANVAS_U0 + (np.arange(n_w) + 0.5) / (CELL * supersample)
    vs = CANVAS_V0 - (np.arange(n_h) + 0.5) / (CELL * supersample)
    ys = source_row(vs)
    share = (us + OVERHANG) / span
    # Across: in the top face each row's own width (the taper taken out by `taper`), under it the front edge's.
    in_top = ys < yf
    row_left = np.where(in_top, kl * ys + bl, xl_f)
    row_width = np.where(in_top, (kr * ys + br) - (kl * ys + bl), w_f)
    # A partial correction keeps some taper: the row's stretch is pulled toward 1 (the middle stays put).
    mid = row_left + row_width / 2
    stretch = 1 + taper * (w_f / row_width - 1)
    xs = mid[:, None] + (share[None, :] - 0.5) * (w_f / stretch)[:, None]
    src = premultiplied(rgba)
    out = bilinear(src, xs, np.broadcast_to(ys[:, None], xs.shape))
    img = Image.fromarray(unpremultiplied(out), 'RGBA')
    # Down to the canvas in premultiplied colour (no dark rims).
    pm = premultiplied(np.asarray(img))
    chans = [Image.fromarray(pm[..., c].astype(np.float32), 'F').resize((CANVAS_W, CANVAS_H), Image.Resampling.LANCZOS) for c in range(4)]
    small = np.stack([np.asarray(c, np.float64) for c in chans], -1)
    small[..., 3] = np.clip(small[..., 3], 0, 255)
    small[..., :3] = np.clip(small[..., :3], 0, small[..., 3:4])
    canvas = unpremultiplied(small)
    canvas[canvas[..., 3] < 3] = 0

    def to_u(x):
        return (x - xl_f) / w_f * span - OVERHANG

    rows = {
        'legsTop': int(math.floor((CANVAS_V0 - v_lt) * CELL)),
        'clothScale': round(cloth, 3),
        'legScale': round((v_lt - FLOOR_V) * CELL / ((fl - lt) * sx), 3),
        'topScale': round((v_back - TOP_FRONT_V) * CELL / ((yf - yb) * sx), 3),
        'legLeft': [round(to_u(m['feet'][0][0]), 3), round(to_u(m['feet'][0][1] + 1), 3)],
        'legRight': [round(to_u(m['feet'][1][0]), 3), round(to_u(m['feet'][1][1] + 1), 3)],
    }
    return canvas, rows


def bilinear(src, xs, ys):
    """Samples src (H x W x 4, premultiplied) at the float points (xs, ys); outside the picture is transparent."""
    h, w, _ = src.shape
    src = src.astype(np.float32)
    x0 = np.floor(xs).astype(np.int32)
    y0 = np.floor(ys).astype(np.int32)
    fx = (xs - x0).astype(np.float32)[..., None]
    fy = (ys - y0).astype(np.float32)[..., None]
    out = np.zeros(xs.shape + (4,), np.float32)
    for dy, dx, wgt in ((0, 0, (1 - fx) * (1 - fy)), (0, 1, fx * (1 - fy)), (1, 0, (1 - fx) * fy), (1, 1, fx * fy)):
        x, y = x0 + dx, y0 + dy
        inside = ((x >= 0) & (x < w) & (y >= 0) & (y < h))[..., None]
        out += src[np.clip(y, 0, h - 1), np.clip(x, 0, w - 1)] * wgt * inside
    return out.astype(np.float64)


def save_png(rgba, path):
    Image.fromarray(rgba, 'RGBA').save(path, optimize=True)


def main(argv):
    args, opts = [], {}
    i = 0
    while i < len(argv):
        if argv[i].startswith('--'):
            opts[argv[i][2:]] = argv[i + 1]
            i += 2
        else:
            args.append(argv[i])
            i += 1
    source = args[0] if args else os.path.join(HERE, 'source', 'scene')
    cloth = opts.get('cloth', 'uniform')
    cloth = cloth if cloth == 'uniform' else float(cloth)
    taper = float(opts.get('taper', 1.0))
    record = {
        'note': 'Written by tools/slingshot-skins/prepare_scene.py; the kit reads the same numbers (SlingshotScenePictures).',
        'physics': {'pitch': PITCH, 'tableWidth': TABLE_WIDTH, 'tableDepth': TABLE_DEPTH, 'floorY': FLOOR_Y, 'legFrontZ': LEG_FRONT_Z},
        'canvas': {'width': CANVAS_W, 'height': CANVAS_H, 'cell': CELL, 'u0': CANVAS_U0, 'v0': round(CANVAS_V0, 4),
                   'overhang': OVERHANG, 'cloth': cloth, 'taper': taper},
        'tables': [], 'background': {}, 'logo': {},
    }
    sheet = []
    for name, file, y_front in TABLES:
        path = os.path.join(source, file)
        rgba = np.asarray(Image.open(path).convert('RGBA')).copy()
        h, w = rgba.shape[:2]
        cleaned, dropped = clean_alpha(rgba, seed=(w // 2, y_front + 100))
        m = measure(cleaned, y_front)
        canvas, rows = fit_table(cleaned, m, cloth, taper)
        out = os.path.join(DECOR, name + '.png')
        save_png(canvas, out)
        entry = {
            'picture': name, 'source': 'tools/slingshot-skins/source/scene/' + file, 'sourceSha256': sha(path),
            'measured': {k: (round(v, 2) if isinstance(v, float) else v) for k, v in m.items() if k not in ('left', 'right')},
            'sideLines': {'left': [round(m['left'][0], 5), round(m['left'][1], 2)], 'right': [round(m['right'][0], 5), round(m['right'][1], 2)]},
            'droppedNoisePixels': dropped,
            'fitted': rows, 'sha256': sha(out), 'bytes': os.path.getsize(out),
        }
        record['tables'].append(entry)
        print('%s: back %d, front edge %d, under the cloth %d, feet %d; widths %.0f -> %.0f px (taper %.3f), side fit %.1f px; '
              'top x%.3f, cloth x%.3f, legs x%.3f; legs top row %d; feet U %s %s; %d noise px dropped; %d bytes'
              % (name, m['yBack'], m['yFront'], m['legsTop'], m['floor'], m['widthBack'], m['widthFront'],
                 m['widthBack'] / m['widthFront'], m['fitError'], rows['topScale'], rows['clothScale'], rows['legScale'],
                 rows['legsTop'], rows['legLeft'], rows['legRight'], dropped, entry['bytes']))
        sheet.append((rgba, canvas, m))

    # The background: as delivered, stored as JPEG (opaque), its rows recorded.
    bg_out, bg_file = BACKGROUND
    path = os.path.join(source, bg_file)
    bg = more_sky(Image.open(path).convert('RGB'), BACKGROUND_SKY)
    out = os.path.join(DECOR, bg_out)
    bg.save(out, 'JPEG', quality=JPEG_QUALITY, optimize=True, subsampling=2)
    record['background'] = {
        'picture': bg_out, 'source': 'tools/slingshot-skins/source/scene/' + bg_file, 'sourceSha256': sha(path),
        'width': bg.width, 'height': bg.height, 'horizonRow': BACKGROUND_HORIZON_ROW,
        'sha256': sha(out), 'bytes': os.path.getsize(out),
    }
    print('%s: %d x %d, JPEG q%d, %d bytes' % (bg_out, bg.width, bg.height, JPEG_QUALITY, os.path.getsize(out)))

    # The logo: cleaned, cut to its alpha box and made LOGO_WIDTH wide (premultiplied, Lanczos).
    logo_out, logo_file = LOGO
    path = os.path.join(source, logo_file)
    rgba = np.asarray(Image.open(path).convert('RGBA')).copy()
    cleaned, dropped = clean_alpha(rgba)
    ys, xs = np.nonzero(cleaned[..., 3] > 0)
    box = (int(xs.min()), int(ys.min()), int(xs.max()) + 1, int(ys.max()) + 1)
    crop = cleaned[box[1]:box[3], box[0]:box[2]]
    height = int(round(crop.shape[0] * LOGO_WIDTH / crop.shape[1]))
    pm = premultiplied(crop)
    chans = [Image.fromarray(pm[..., c].astype(np.float32), 'F').resize((LOGO_WIDTH, height), Image.Resampling.LANCZOS) for c in range(4)]
    small = np.stack([np.asarray(c, np.float64) for c in chans], -1)
    small[..., 3] = np.clip(small[..., 3], 0, 255)
    small[..., :3] = np.clip(small[..., :3], 0, small[..., 3:4])
    logo = unpremultiplied(small)
    logo[logo[..., 3] < 3] = 0
    out = os.path.join(DECOR, logo_out)
    save_png(logo, out)
    record['logo'] = {
        'picture': logo_out, 'source': 'tools/slingshot-skins/source/scene/' + logo_file, 'sourceSha256': sha(path),
        'crop': list(box), 'width': LOGO_WIDTH, 'height': height, 'droppedNoisePixels': dropped,
        'sha256': sha(out), 'bytes': os.path.getsize(out),
    }
    print('%s: crop %s, %d x %d, %d noise px dropped, %d bytes' % (logo_out, box, LOGO_WIDTH, height, dropped, os.path.getsize(out)))

    with open(os.path.join(HERE, 'scene.json'), 'w') as f:
        json.dump(record, f, indent=1)
        f.write('\n')

    print('\nFor the kit (SlingshotScenePictures): canvas %d x %d, %d px a cell, U0 %.2f, V0 %.4f'
          % (CANVAS_W, CANVAS_H, CELL, CANVAS_U0, CANVAS_V0))
    for t in record['tables']:
        f = t['fitted']
        print('  new TablePicture("%s", legsTop: %d, legLeft: (%.3ff, %.3ff), legRight: (%.3ff, %.3ff)),'
              % (t['picture'], f['legsTop'], f['legLeft'][0], f['legLeft'][1], f['legRight'][0], f['legRight'][1]))

    if 'sheet' in opts:
        review_sheet(sheet, opts['sheet'])


def review_sheet(tables, path):
    """The originals (at the canvas's scale across) beside the fitted tables, on the lawn's green, with the physics top's
    outline, its front face and the floor line drawn over the fitted ones."""
    rows = []
    for rgba, canvas, m in tables:
        span = TABLE_WIDTH + 2 * OVERHANG
        s = span * CELL / m['widthFront']
        orig = Image.fromarray(rgba, 'RGBA').crop((0, m['yBack'] - 40, rgba.shape[1], m['floor'] + 20))
        orig = orig.resize((int(orig.width * s), int(orig.height * s)), Image.Resampling.LANCZOS)
        fitted = Image.fromarray(canvas, 'RGBA')
        hgt = max(orig.height, fitted.height) + 20
        row = Image.new('RGBA', (orig.width + fitted.width + 60, hgt), (150, 196, 90, 255))
        row.alpha_composite(orig, (10, 10))
        row.alpha_composite(fitted, (orig.width + 50, 10))
        d = ImageDraw.Draw(row)
        ox = orig.width + 50

        def px(u, v):
            return (ox + (u - CANVAS_U0) * CELL, 10 + (CANVAS_V0 - v) * CELL)

        d.polygon([px(0, TOP_BACK_V), px(TABLE_WIDTH, TOP_BACK_V), px(TABLE_WIDTH, TOP_FRONT_V), px(0, TOP_FRONT_V)], outline=(0, 0, 255, 255))
        d.line([px(0, TOP_FRONT_V - 0.3 * COS), px(TABLE_WIDTH, TOP_FRONT_V - 0.3 * COS)], fill=(0, 0, 255, 255))
        d.line([px(-0.3, FLOOR_V), px(TABLE_WIDTH + 0.3, FLOOR_V)], fill=(255, 0, 0, 255))
        rows.append(row)
    sheet = Image.new('RGBA', (max(r.width for r in rows), sum(r.height for r in rows)), (150, 196, 90, 255))
    y = 0
    for r in rows:
        sheet.alpha_composite(r, (0, y))
        y += r.height
    sheet.convert('RGB').save(path)
    print('review sheet: ' + path)


if __name__ == '__main__':
    main(sys.argv[1:])
