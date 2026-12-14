"""The shop's purchase button made of the bottom menu's selected tile (the owner's words of 2026-12-13: "the same
rim with the same background as the active menu", then "make them oval / rounded", then "the rim twice as thick, less
oval but not square"): a rounded rectangle (corner radius 0.30 of its height) drawn on
price-button.png's canvas where its button stands, its edge band read from wood-selected-v1.png's tile (the top,
bottom and side cross-sections of the gold rim, the dark green line and the face's edge light, blended by the
edge's direction) and its face from the tile's middle column, over a soft drop shadow. The runtime crop
(109,108 1985×505) and nine-slice stay price-button.png's.
Usage: python3 -I tools/navigation/tile_price_button.py <wood-selected-v1.png> <price-button.png> <out.png> [preview.png]"""
import sys, numpy as np
from PIL import Image, ImageFilter
sel, src, out = sys.argv[1], sys.argv[2], sys.argv[3]
t = np.asarray(Image.open(sel).convert('RGBA')).astype(np.float32)[..., :3]
P = 96                                                     # the edge band read from the tile, in its pixels
top = t[112:112 + P, 578]                                  # from the top edge down (the middle column)
bottom = t[1200:1200 - P:-1, 578]                          # from the bottom lip up
side = t[678, 103:103 + P]                                 # from the left edge right (the middle row)
column = t[107:1207, 578]                                  # the face, top to bottom
base = Image.open(src).convert('RGBA')
a = np.asarray(base)
body = a[..., 3] >= 240
ys, xs = np.nonzero(body)
L, T, R, B = int(xs.min()), int(ys.min()), int(xs.max()) + 1, int(ys.max()) + 1   # where the old button's body stands
H = B - T
k = H / 1100                                               # tile pixels -> button pixels (the tile is 1100 tall)
RIM = 2.0                                                  # the edge band twice the tile's ("the rim twice as thick")
ROUND = 0.30                                               # corner radius / height: between the tile (≈0.14) and a capsule (0.5)
r = H * ROUND
yy, xx = np.mgrid[0:a.shape[0], 0:a.shape[1]].astype(np.float32) + 0.5
cx, cy = (L + R) / 2, T + H / 2
qx = np.abs(xx - cx) - ((R - L) / 2 - r)
qy = np.abs(yy - cy) - (H / 2 - r)
ox, oy = np.maximum(qx, 0), np.maximum(qy, 0)
corner = np.sqrt(ox * ox + oy * oy)
d = r - corner - np.minimum(np.maximum(qx, qy), 0)          # depth inside the rounded rectangle's edge
sx, sy = np.where(xx >= cx, 1.0, -1.0), np.where(yy >= cy, 1.0, -1.0)
incorner = (qx > 0) & (qy > 0)
nx = np.where(incorner, ox / np.maximum(corner, 1e-3), np.where(qx > qy, 1.0, 0.0)) * sx
ny = np.where(incorner, oy / np.maximum(corner, 1e-3), np.where(qx > qy, 0.0, 1.0)) * sy
wt, wb, ws = np.maximum(0, -ny) ** 2, np.maximum(0, ny) ** 2, nx ** 2
def sample(prof, depth):
    i = np.clip(depth / (k * RIM), 0, len(prof) - 1.001); i0 = np.floor(i).astype(int); f = (i - i0)[..., None]
    return prof[i0] * (1 - f) + prof[i0 + 1] * f
edge = (sample(top, d) * wt[..., None] + sample(bottom, d) * wb[..., None] + sample(side, d) * ws[..., None]) / (wt + wb + ws)[..., None]
fy = np.clip((yy - T) / H * len(column), 0, len(column) - 1.001)
face = column[np.floor(fy).astype(int)]
blend = np.clip((d / (k * RIM) - (P - 24)) / 20, 0, 1)[..., None]  # the band's last pixels ease into the face
rgb = edge * (1 - blend) + face * blend
# the tile's gloss: a soft white streak just inside the rim, round the upper left
W = R - L
gloss = np.exp(-(((d / (k * RIM)) - 74) / 11) ** 2) * np.clip(-ny * 1.4 - nx * 0.6, 0, 1) * np.clip(1.25 - (xx - L) / (0.3 * W), 0, 1)
rgb = rgb + (255 - rgb) * (gloss * 0.6)[..., None]
alpha = np.clip(d + 0.5, 0, 1)
shape = Image.fromarray((alpha * 255).astype(np.uint8), 'L')
shadow = Image.new('L', base.size, 0)
shadow.paste(shape.point(lambda v: v * 0.42), (0, H // 22))
shadow = shadow.filter(ImageFilter.GaussianBlur(H / 40))
res = Image.new('RGBA', base.size, (40, 30, 10, 0)); res.putalpha(shadow)
res.alpha_composite(Image.fromarray(np.dstack([np.clip(rgb, 0, 255), alpha * 255]).astype(np.uint8), 'RGBA'))
res.save(out, optimize=True)
if len(sys.argv) > 4:
    p = res.copy(); p.thumbnail((900, 300)); bg = Image.new('RGB', p.size, (235, 222, 200)); bg.paste(p, (0, 0), p); bg.save(sys.argv[4])
