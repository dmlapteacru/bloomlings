"""Home's Play in the colours of the next level's class (the owner's word of 2026-12-13: "during Hard and Super Hard
levels the Play button turns red and purple"): play-reference-v3.png with only the button's green (its face, outline
and lip; found by a flood from its middle over the lime face, its holes filled, widened over the outline) turned to
the class's hue; the leaves, the flowers and the white gloss keep their colours. Same canvas, crop and nine-slice.
Usage: python3 -I tools/navigation/hard_play.py <play-reference-v3.png> <out-hard.png> <out-superhard.png>"""
import sys, numpy as np
from PIL import Image, ImageDraw, ImageFilter
src = Image.open(sys.argv[1]).convert('RGBA')
a = np.asarray(src)
hsv = np.asarray(src.convert('RGB').convert('HSV')).astype(np.float32)
h, s, v = hsv[..., 0] * 360 / 255, hsv[..., 1] / 255, hsv[..., 2] / 255
lime = (v > 140 / 255) & (a[..., 3] > 200) & (h > 56) & (h < 127) & (s > 0.35)
b = Image.fromarray((lime * 255).astype(np.uint8)).copy()
W, H = b.size
ImageDraw.floodfill(b, (W // 2, H // 2), 128)
face = np.asarray(b) == 128
outside = Image.fromarray(np.where(face, 0, 255).astype(np.uint8)).copy()
ImageDraw.floodfill(outside, (0, 0), 64)
body = np.asarray(outside) != 64                                     # the face with its gloss holes filled
grown = np.asarray(Image.fromarray((body * 255).astype(np.uint8)).filter(ImageFilter.MaxFilter(41))) > 0
lip = grown.copy()                                                   # the thick lip under the face, straight down
for dy in range(4, 76, 4):
    lip[dy:] |= grown[:-dy]
grown = lip
soft = np.asarray(Image.fromarray((grown * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(3))).astype(np.float32) / 255
green = np.clip(np.minimum(h - 58, 175 - h) / 8, 0, 1) * np.clip((s - 0.2) / 0.15, 0, 1) * soft
def turn(target, vscale, sscale):
    nh = (target + (h - 87) * 0.35) % 360
    hh = np.where(green > 0, nh, h)
    out = np.stack([hh / 360, np.clip(s * (1 + (sscale - 1) * green), 0, 1), np.clip(v * (1 + (vscale - 1) * green), 0, 1)], -1)
    rgb = np.asarray(Image.fromarray((out * 255).astype(np.uint8), 'HSV').convert('RGB')).astype(np.float32)
    orig = a[..., :3].astype(np.float32)
    mix = rgb * green[..., None] + orig * (1 - green[..., None])
    return Image.fromarray(np.dstack([mix, a[..., 3]]).astype(np.uint8), 'RGBA')
turn(356, 0.97, 1.0).save(sys.argv[2], optimize=True)      # Hard: red
turn(282, 0.92, 0.95).save(sys.argv[3], optimize=True)     # Super Hard: purple
