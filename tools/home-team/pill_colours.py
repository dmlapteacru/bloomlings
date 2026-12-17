"""The editor's other buttons in Done's shape (the owner's word of 2026-12-17: "use the same buttons as save, only other
colours"): the owner's green pill in its cream rim (Decor/ui9-pill-green.png) with only its green face turned to blue
(Cancel, a hero's actions) and to red (Remove); the cream rim and the gloss stay. Same canvas and nine-slice.
Usage: python3 -I tools/home-team/pill_colours.py <ui9-pill-green.png> <out-blue.png> <out-red.png>"""
import sys, numpy as np
from PIL import Image, ImageFilter
src = Image.open(sys.argv[1]).convert('RGBA')
a = np.asarray(src)
hsv = np.asarray(src.convert('RGB').convert('HSV')).astype(np.float32)
h, s, v = hsv[..., 0] * 360 / 255, hsv[..., 1] / 255, hsv[..., 2] / 255
# The green face: green hues, saturated enough (the cream rim is warm and pale, the gloss nearly white).
face = ((h > 55) & (h < 150) & (s > 0.18)).astype(np.float32)
face = np.asarray(Image.fromarray((face * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(1.2))).astype(np.float32) / 255
def turn(target, sscale, vscale):
    nh = (target + (h - 95) * 0.5) % 360
    out = np.stack([np.where(face > 0, nh, h) / 360, np.clip(s * (1 + (sscale - 1) * face), 0, 1), np.clip(v * (1 + (vscale - 1) * face), 0, 1)], -1)
    rgb = np.asarray(Image.fromarray((out * 255).astype(np.uint8), 'HSV').convert('RGB')).astype(np.float32)
    mix = rgb * face[..., None] + a[..., :3].astype(np.float32) * (1 - face[..., None])
    return Image.fromarray(np.dstack([mix, a[..., 3]]).astype(np.uint8), 'RGBA')
turn(203, 1.0, 1.0).save(sys.argv[2], optimize=True)    # blue
turn(6, 0.92, 1.06).save(sys.argv[3], optimize=True)    # red, toward the mockup's coral
