"""Home's Play a little darker (the owner's word of 2026-12-13: "the Play button a bit darker"). The green of the
face and its leaves is darkened, the white flowers, their yellow hearts and the canvas stay; same canvas, so the
same crop and nine-slice as play-reference-v2.png.
Usage: python3 -I tools/navigation/darker_play.py <play-reference-v2.png> <out.png> [preview.png]"""
import sys, numpy as np
from PIL import Image
src, out = sys.argv[1], sys.argv[2]
im = Image.open(src).convert('RGBA')
a = np.asarray(im)
hsv = np.asarray(im.convert('RGB').convert('HSV')).astype(np.float32) / 255
h, s, v = hsv[..., 0] * 360, hsv[..., 1], hsv[..., 2]
green = np.clip(np.minimum(h - 55, 175 - h) / 10, 0, 1) * np.clip((s - 0.25) / 0.15, 0, 1)
V = v * (1 - green * 0.14)                       # 14 % darker on the green
S = np.clip(s * (1 + green * 0.04), 0, 1)        # a touch richer, so it reads darker, not greyer
rgb = Image.fromarray((np.stack([hsv[..., 0], S, V], -1) * 255).astype(np.uint8), 'HSV').convert('RGB')
res = Image.fromarray(np.dstack([np.asarray(rgb), a[..., 3]]), 'RGBA')
res.save(out, optimize=True)
if len(sys.argv) > 3:
    t = res.copy(); t.thumbnail((700, 300)); bg = Image.new('RGB', t.size, (235, 222, 200)); bg.paste(t, (0, 0), t); bg.save(sys.argv[3])
