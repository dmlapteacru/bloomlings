"""The bottom menu's plate after the owner's word of 2026-12-13: the selected tile's rim and face
(wood-selected-v1.png) reused for the whole menu, only red. Same canvas, so the same crop and nine-slice.
Usage: python3 -I tools/navigation/red_console.py <wood-selected-v1.png> <out.png> [preview.png]"""
import sys, numpy as np
from PIL import Image
src, out = sys.argv[1], sys.argv[2]
im = Image.open(src).convert('RGBA')
a = np.asarray(im)
hsv = np.asarray(im.convert('RGB').convert('HSV')).astype(np.float32) / 255
h, s, v = hsv[..., 0] * 360, hsv[..., 1], hsv[..., 2]
green = np.clip(np.minimum(h - 62, 185 - h) / 8, 0, 1)          # the face
gold = 1 - green                                                   # the rim and its dark edge
H = np.full_like(h, 350 / 360)
# face: deep crimson, a touch darker than the green; rim: a lighter red stripe, highlights kept pale
S = green * np.clip(s * 0.95, 0, 1) + gold * np.clip(s * 0.88, 0, 1)
V = green * np.clip(v * 0.80, 0, 1) + gold * np.clip(v * 0.97, 0, 1)
rgb = Image.fromarray((np.stack([H, S, V], -1) * 255).astype(np.uint8), 'HSV').convert('RGB')
res = Image.fromarray(np.dstack([np.asarray(rgb), a[..., 3]]), 'RGBA')
res.save(out, optimize=True)
if len(sys.argv) > 3:
    t = res.copy(); t.thumbnail((400, 460)); bg = Image.new('RGB', t.size, (240, 230, 220)); bg.paste(t, (0, 0), t); bg.save(sys.argv[3])
