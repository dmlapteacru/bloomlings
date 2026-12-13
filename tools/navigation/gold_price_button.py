"""The shop's purchase button with the gold rim of the bottom menu's selected tile (the owner's word of
2026-12-13: "the same rim as on the active menu on the shop's purchase buttons"). The rim's cross-section is
read from wood-selected-v1.png (its middle row, from the outer brown edge through the gold to the dark green
line) and laid over the outer band of price-button.png, so the canvas, crop and nine-slice stay the same.
Usage: python3 -I tools/navigation/gold_price_button.py <wood-selected-v1.png> <price-button.png> <out.png> [preview.png]"""
import sys, numpy as np
from PIL import Image, ImageFilter
sel, src, out = sys.argv[1], sys.argv[2], sys.argv[3]
tile = np.asarray(Image.open(sel).convert('RGBA')).astype(np.float32)
profile = tile[678, 102:159, :3]                      # outer edge -> gold -> highlight -> gold -> dark green line
im = Image.open(src).convert('RGBA')
a = np.asarray(im).astype(np.float32)
alpha = a[..., 3]
body = alpha >= 240                                    # the button, not its soft drop shadow
# distance from the outside, octagonal (alternating 4- and 8-neighbour erosions)
dist = np.zeros(body.shape, np.float32)
cur = body.copy()
R = 46                                                 # rim width in the button's pixels (505 tall)
for i in range(R + 4):
    dist += cur
    n = cur.copy()
    n[1:] &= cur[:-1]; n[:-1] &= cur[1:]; n[:, 1:] &= cur[:, :-1]; n[:, :-1] &= cur[:, 1:]
    if i % 2:
        n[1:, 1:] &= cur[:-1, :-1]; n[:-1, :-1] &= cur[1:, 1:]; n[1:, :-1] &= cur[:-1, 1:]; n[:-1, 1:] &= cur[1:, :-1]
    cur = n
d = dist
for _ in range(4):                                     # a light 3x3 smoothing of the stepped distance
    q = np.pad(d, 1, mode='edge')
    d = sum(q[y:y + d.shape[0], x:x + d.shape[1]] for y in range(3) for x in range(3)) / 9
t = np.clip((d - 0.5) / R * (len(profile) - 1), 0, len(profile) - 1)
i0 = np.floor(t).astype(int); i1 = np.minimum(i0 + 1, len(profile) - 1); f = (t - i0)[..., None]
rim = profile[i0] * (1 - f) + profile[i1] * f
w = np.clip((R + 1.5 - d) / 2, 0, 1)[..., None] * body[..., None]   # inside the rim band, eased into the face
rgb = a[..., :3] * (1 - w) + rim * w
# the antialiased outer edge (not the shadow below) takes the rim's brown edge
edge = (alpha > 0) & (alpha < 240)
near = np.asarray(Image.fromarray((body * 255).astype(np.uint8)).filter(ImageFilter.MaxFilter(7))) > 0
fix = edge & near & (a[..., 1] > 30)
rgb[fix] = profile[0]
res = Image.fromarray(np.dstack([np.clip(rgb, 0, 255), alpha]).astype(np.uint8), 'RGBA')
res.save(out, optimize=True)
if len(sys.argv) > 4:
    p = res.copy(); p.thumbnail((900, 300)); bg = Image.new('RGB', p.size, (235, 222, 200)); bg.paste(p, (0, 0), p); bg.save(sys.argv[4])
