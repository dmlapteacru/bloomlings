"""The shop's purchase button made of the bottom menu's selected tile (the owner's word of 2026-12-13: "the same
rim with the same background as the active menu"): wood-selected-v1.png's tile (crop 97,107 959×1100, the gold rim
and the green face) nine-sliced onto price-button.png's canvas where its button stands, over its soft drop shadow,
so the runtime crop (109,108 1985×505) and nine-slice stay the same.
Usage: python3 -I tools/navigation/tile_price_button.py <wood-selected-v1.png> <price-button.png> <out.png> [preview.png]"""
import sys, numpy as np
from PIL import Image
sel, src, out = sys.argv[1], sys.argv[2], sys.argv[3]
tile = Image.open(sel).convert('RGBA').crop((97, 107, 97 + 959, 107 + 1100))
base = Image.open(src).convert('RGBA')
a = np.asarray(base)
body = a[..., 3] >= 240
ys, xs = np.nonzero(body)
L, T, R, B = int(xs.min()), int(ys.min()), int(xs.max()) + 1, int(ys.max()) + 1      # where the old button's body stands
H, W = B - T, R - L
k = H / tile.height
side = int(round(tile.width * k / 2))                               # each half of the tile keeps its proportions
half = tile.width // 2
scaled = lambda im, w, h: im.resize((max(1, w), h), Image.LANCZOS)
left = scaled(tile.crop((0, 0, half, tile.height)), side, H)
right = scaled(tile.crop((tile.width - half, 0, tile.width, tile.height)), side, H)
mid = scaled(tile.crop((half - 4, 0, half + 4, tile.height)), W - 2 * side, H)
face = Image.new('RGBA', (W, H), (0, 0, 0, 0))
face.paste(left, (0, 0)); face.paste(mid, (side, 0)); face.paste(right, (W - side, 0))
# a soft drop shadow like the old button's, then the tile over it
from PIL import ImageFilter
mask = Image.new('L', base.size, 0)
mask.paste(face.getchannel('A').point(lambda v: v * 0.42), (int(L), int(T) + H // 22))
mask = mask.filter(ImageFilter.GaussianBlur(H / 40))
res = Image.new('RGBA', base.size, (40, 30, 10, 0)); res.putalpha(mask)
res.alpha_composite(face, (int(L), int(T)))
res.save(out, optimize=True)
if len(sys.argv) > 4:
    p = res.copy(); p.thumbnail((900, 300)); bg = Image.new('RGB', p.size, (235, 222, 200)); bg.paste(p, (0, 0), p); bg.save(sys.argv[4])
