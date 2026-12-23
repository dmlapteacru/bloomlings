"""Sprig's Garden's pictures (the owner's AI-made pictures of 2026-12-15: "here are all the assets"), prepared for the
mini-game's page (SprigGardenLook in the kit; product/plans/minigames-and-hero-rewards-2026-12-13.md).

The originals stay in tools/sprig-garden/source/ (source data, never APK assets): the board's wooden frame round a soil
bed, one soil tile, the Home bubble's icon (a garden bed with a sprout and a trowel), the "Sprig's Garden" logo, the
page's background (a garden with a shed, a sack, a watering can and a market stall) and the owner's mockup (reference
only). Here:

1. the cut-out pictures' alpha is cleaned: the faint noise round them (alpha under ALPHA_FLOOR, coloured specks and the
   reddish fringe) is cleared, only what is connected to the picture's solid body is kept, and near-opaque alpha (248+)
   is made opaque;
2. each is cut to its alpha box and resized with Lanczos (premultiplied) to its width below;
3. the frame's 9-slice is measured: its corner block (kept whole) and the soil bed's inset on each side, as shares of the
   cut picture, printed for the kit (SprigGardenLook.Frame*);
4. the background is saved as an opaque JPEG at its own size;
5. the cards' frame (the shovel's and the shapes' in the "Find:" panel; the owner's word of 2026-12-15, "remove the little
   flower from the plate") is the offers' orange frame (Decor/offer-frame.png, the owner's picture of 2026-12-12) without
   the leaves and the flower at its bottom corners: the bottom CARD_SPAN rows and columns on each side are rebuilt from the
   frame's own straight bars, their colour across the bar sampled at the middle of the side bar and of the bottom bar, the
   corner swept round an arc of the top corners' outer radius (measured on the diagonal) and blended from the side bar's
   profile into the bottom bar's by the angle; the last CARD_FEATHER pixels fade into the original pixels.

Writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/garden-frame.png, garden-tile.png, garden-logo.png,
bubble-garden.png, garden-shovel.png, garden-card.png and garden-background.jpg, and prints their hashes for the source
record.

The digging's sheet (garden-dig.png) is cut from garden-tile.png, garden-frame.png and garden-shovel.png by dig_sheet.py:
run that again after this script.

Usage: python3 -I tools/sprig-garden/prepare_garden.py
"""
import hashlib, os
import numpy as np
from PIL import Image, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
SRC = os.path.join(HERE, 'source')
DECOR = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor')
ALPHA_FLOOR = 40
CARD_SPAN, CARD_FEATHER = 240, 30
# Each cut picture: its source, its output and its width.
CUTS = [
    ('frame.png', 'garden-frame.png', 1024),
    ('tile.png', 'garden-tile.png', 256),
    ('logo.png', 'garden-logo.png', 768),
    ('icon.png', 'bubble-garden.png', 512),
    ('shovel.png', 'garden-shovel.png', 384),
]


def sha(path):
    with open(path, 'rb') as f:
        return hashlib.sha256(f.read()).hexdigest()


def clean(rgba):
    """The alpha cleaned: noise cleared, only what touches the solid body (grown by a few pixels) kept."""
    a = rgba[..., 3].copy()
    a[a < ALPHA_FLOOR] = 0
    solid = Image.fromarray(np.uint8((a > 200) * 255))
    # The body grown by 6 px keeps the antialiased rim and drops specks standing apart.
    body = np.asarray(solid.filter(ImageFilter.MaxFilter(13)), dtype=np.uint8) > 0
    a[~body] = 0
    a[a >= 248] = 255
    out = rgba.copy()
    out[..., 3] = a
    return out


def cut(rgba, width):
    ys, xs = np.nonzero(rgba[..., 3] > 0)
    box = (xs.min(), ys.min(), xs.max() + 1, ys.max() + 1)
    part = rgba[box[1]:box[3], box[0]:box[2]].astype(np.float64)
    pre = part.copy()
    pre[..., :3] *= pre[..., 3:4] / 255.0
    img = Image.fromarray(np.uint8(np.round(pre)), 'RGBA')
    h = int(round(img.height * width / img.width))
    small = np.asarray(img.resize((width, h), Image.LANCZOS), dtype=np.float64)
    al = small[..., 3:4] / 255.0
    small[..., :3] = np.where(al > 1e-4, small[..., :3] / np.maximum(al, 1e-4), 0.0)
    small = np.clip(np.round(small), 0, 255).astype(np.uint8)
    small[small[..., 3] < 2] = 0
    return small, box


def soil_inset(rgba):
    """The frame's soil bed: where the soil starts on each side along the middle row and column, as shares of the
    picture (left, top, right, bottom)."""
    r, g, b, a = [rgba[..., i].astype(int) for i in range(4)]
    soil = (a > 250) & (r < 150) & (r > 40) & (g < 75) & (r > g + 30)
    h, w = soil.shape

    def run(line, mid):
        # From the middle outward while soil, over gaps of a few pixels (its darker specks).
        lo = hi = mid
        while lo > 0 and line[max(0, lo - 4):lo].any():
            lo -= 1
        while hi < len(line) - 1 and line[hi + 1:hi + 5].any():
            hi += 1
        return lo, hi

    x0, x1 = run(soil[h // 2], w // 2)
    y0, y1 = run(soil[:, w // 2], h // 2)
    return x0 / w, y0 / h, 1 - (x1 + 1) / w, 1 - (y1 + 1) / h


def corner(rgba):
    """The corner block's size (px): it sticks out over the bars, so along a row just under the picture's top only the
    blocks are solid; the left block ends where that row's first solid run ends."""
    a = rgba[..., 3] > 128
    row = a[8]
    xs = np.nonzero(row)[0]
    run_end = xs[0]
    while run_end + 1 < len(row) and row[run_end + 1]:
        run_end += 1
    return int(run_end + 1)


def plain_frame(path):
    """The offers' orange frame without the leaves and the flower at its bottom corners (see 5. above)."""
    im = np.asarray(Image.open(path).convert('RGBA')).astype(np.float64)
    h, w = im.shape[:2]
    a = im[..., 3]

    def edge(seq):
        return int(np.argmax(np.asarray(seq) >= 128))

    e_left, e_right, e_top, e_bottom = edge(a[h // 2, :]), edge(a[h // 2, ::-1]), edge(a[:, w // 2]), edge(a[::-1, w // 2])
    k = edge([a[i, i] for i in range(min(h, w) // 2)])
    # The top-left corner's outer arc through (k, k): (e_left + r - k)^2 + (e_top + r - k)^2 = r^2.
    p_, q_ = e_left - k, e_top - k
    radius = -(p_ + q_) + np.sqrt((p_ + q_) ** 2 - (p_ * p_ + q_ * q_))
    pre = im.copy()
    pre[..., :3] *= pre[..., 3:4] / 255.0
    left, right, bottom = pre[h // 2, :, :], pre[h // 2, ::-1, :], pre[::-1, w // 2, :]

    def sample(profile, depth):
        depth = np.clip(depth, 0, len(profile) - 1.001)
        i = np.floor(depth).astype(int)
        f = (depth - i)[..., None]
        return (profile[i] * (1 - f)) + (profile[i + 1] * f)

    span, out = CARD_SPAN, pre.copy()
    ys, xs = np.mgrid[h - span:h, 0:span].astype(np.float64)
    depth_bottom = (h - 1) - ys
    for profile, e_side, cols in ((left, e_left, slice(0, span)), (right, e_right, slice(w - span, w))):
        depth_side = xs if cols.start == 0 else xs[:, ::-1]
        cx, cy = e_side + radius, e_bottom + radius
        dx, dy = cx - depth_side, cy - depth_bottom
        dist = np.hypot(dx, dy)
        t = np.clip(np.arctan2(dy, dx) / (np.pi / 2), 0, 1)[..., None]
        into = radius - dist
        arc = (sample(profile, e_side + into) * (1 - t)) + (sample(bottom, e_bottom + into) * t)
        arc[e_side + into < 0] = 0
        in_arc = (depth_side < cx) & (depth_bottom < cy)
        rebuilt = np.where(in_arc[..., None], arc, np.where((depth_bottom < cy)[..., None], sample(bottom, depth_bottom), sample(profile, depth_side)))
        weight = np.minimum(np.clip((span - 1 - depth_side) / CARD_FEATHER, 0, 1), np.clip((span - 1 - depth_bottom) / CARD_FEATHER, 0, 1))[..., None]
        out[h - span:, cols] = (rebuilt * weight) + (pre[h - span:, cols] * (1 - weight))
    al = out[..., 3:4] / 255.0
    out[..., :3] = np.where(al > 1e-4, out[..., :3] / np.maximum(al, 1e-4), 0.0)
    print('  frame edges (l, r, t, b)', e_left, e_right, e_top, e_bottom, 'corner radius', round(float(radius), 2))
    return np.clip(np.round(out), 0, 255).astype(np.uint8)


def main():
    os.makedirs(DECOR, exist_ok=True)
    for src, out, width in CUTS:
        rgba = np.asarray(Image.open(os.path.join(SRC, src)).convert('RGBA')).copy()
        cleaned = clean(rgba)
        small, box = cut(cleaned, width)
        path = os.path.join(DECOR, out)
        Image.fromarray(small, 'RGBA').save(path, optimize=True)
        print(out, small.shape[1], 'x', small.shape[0], 'from', src, rgba.shape[1], 'x', rgba.shape[0], 'box', tuple(int(v) for v in box))
        print('  source', sha(os.path.join(SRC, src)))
        print('  output', sha(path))
        if out == 'garden-frame.png':
            l, t, r, b = soil_inset(small)
            print('  soil inset (l, t, r, b)', round(l, 4), round(t, 4), round(r, 4), round(b, 4))
            print('  corner block (px)', corner(small))
    offer = os.path.join(DECOR, 'offer-frame.png')
    card = plain_frame(offer)
    path = os.path.join(DECOR, 'garden-card.png')
    Image.fromarray(card, 'RGBA').save(path, optimize=True)
    print('garden-card.png', card.shape[1], 'x', card.shape[0], 'from offer-frame.png')
    print('  source', sha(offer))
    print('  output', sha(path))
    bg = Image.open(os.path.join(SRC, 'background.png')).convert('RGB')
    path = os.path.join(DECOR, 'garden-background.jpg')
    bg.save(path, quality=90, optimize=True, progressive=False)
    print('garden-background.jpg', bg.width, 'x', bg.height, 'from background.png')
    print('  source', sha(os.path.join(SRC, 'background.png')))
    print('  output', sha(path))
    print('mockup.png (reference only)', sha(os.path.join(SRC, 'mockup.png')))


if __name__ == '__main__':
    main()
