"""The Level plaque in the colours of a Hard and a Super Hard level (the owner's word of 2026-12-13: "remove the
hard / super hard labels and recolour the level plaque at the top in the same colours" as Play, red and purple):
level-sign-v2.png with only its wood (found by a flood from its middle over the wood's hues, widened over the dark
edge; the flowers' orange hearts are not reached) turned to the class's hue; the leaves and flowers stay. Same canvas,
crop and nine-slice.
Usage: python3 -I tools/navigation/hard_level_sign.py <level-sign-v2.png> <out-hard.png> <out-superhard.png>"""
import sys, numpy as np
from PIL import Image, ImageDraw, ImageFilter
src = Image.open(sys.argv[1]).convert('RGBA')
a = np.asarray(src)
hsv = np.asarray(src.convert('RGB').convert('HSV')).astype(np.float32)
h, s, v = hsv[..., 0] * 360 / 255, hsv[..., 1] / 255, hsv[..., 2] / 255
woody = (h > 8) & (h < 50) & (s > 0.25) & (a[..., 3] > 200)
b = Image.fromarray((woody * 255).astype(np.uint8)).copy()
W, H = b.size
ImageDraw.floodfill(b, (W // 2, H // 2), 128)
body = np.asarray(b) == 128
grown = np.asarray(Image.fromarray((body * 255).astype(np.uint8)).filter(ImageFilter.MaxFilter(9))) > 0
# the wood's ends behind the leaves too (the big pieces of wood), never the flowers' small orange hearts
lab = Image.fromarray((woody * 255).astype(np.uint8)).copy()
for _ in range(400):
    left = np.argwhere(np.asarray(lab) == 255)
    if len(left) == 0:
        break
    y, x = left[0]
    ImageDraw.floodfill(lab, (int(x), int(y)), 1)
    piece = np.asarray(lab) == 1
    ImageDraw.floodfill(lab, (int(x), int(y)), 2 if piece.sum() > W * H // 400 else 3)
grown = grown | (np.asarray(lab) == 2)
wood = (grown & (((h > 0) & (h < 55)) | (h > 340)) & (s > 0.15)).astype(np.float32)
wood = np.asarray(Image.fromarray((wood * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(1))).astype(np.float32) / 255
def turn(target, sscale, vscale):
    nh = (target + (np.where(h > 300, h - 360, h) - 28) * 0.4) % 360
    out = np.stack([np.where(wood > 0, nh, h) / 360, np.clip(s * (1 + (sscale - 1) * wood), 0, 1), np.clip(v * (1 + (vscale - 1) * wood), 0, 1)], -1)
    rgb = np.asarray(Image.fromarray((out * 255).astype(np.uint8), 'HSV').convert('RGB')).astype(np.float32)
    mix = rgb * wood[..., None] + a[..., :3].astype(np.float32) * (1 - wood[..., None])
    return Image.fromarray(np.dstack([mix, a[..., 3]]).astype(np.uint8), 'RGBA')
turn(356, 1.05, 0.92).save(sys.argv[2], optimize=True)     # Hard: red
turn(282, 0.95, 0.88).save(sys.argv[3], optimize=True)     # Super Hard: purple
