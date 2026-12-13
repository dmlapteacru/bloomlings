"""The Level plaque's original sign (level-sign-v1.png) brought a little toward the colour of the owner's lighter 9-slice
signs of 2026-12-13 (the owner: "bring it a little to the colour of the current ones"). Only the wood is moved (hues of
the wood, saturated enough); the leaves and the white flowers stay.
Usage: python3 -I tools/navigation/warm_level_sign.py <level-sign-v1.png> <reference sign.png> <out.png> [amount]"""
import sys, numpy as np
from PIL import Image
src, ref, out = sys.argv[1], sys.argv[2], sys.argv[3]
amount = float(sys.argv[4]) if len(sys.argv) > 4 else 0.7
def hsv(im):
    return np.asarray(im.convert('RGB').convert('HSV')).astype(np.float32) / 255
def wood(h, s, a):
    d = h * 360
    return (d > 12) & (d < 50) & (s > 0.25) & (a > 200)
im = Image.open(src).convert('RGBA'); a = np.asarray(im)
H, S, V = np.moveaxis(hsv(im), -1, 0)
R = Image.open(ref).convert('RGBA'); ra = np.asarray(R)
rh, rs, rv = np.moveaxis(hsv(R), -1, 0)
m, rm = wood(H, S, a[..., 3]), wood(rh, rs, ra[..., 3])
dh = np.median(rh[rm]) - np.median(H[m])
ks = np.median(rs[rm]) / np.median(S[m])
kv = np.median(rv[rm]) / np.median(V[m])
print('hue shift %.1f deg, saturation x%.2f, value x%.2f' % (dh * 360, ks, kv))
w = m.astype(np.float32) * amount
H2 = np.where(m, H + dh * amount, H)
S2 = np.clip(S * (1 + (ks - 1) * w), 0, 1)
V2 = np.clip(V * (1 + (kv - 1) * w), 0, 1)
rgb = Image.fromarray((np.stack([H2 % 1, S2, V2], -1) * 255).astype(np.uint8), 'HSV').convert('RGB')
Image.fromarray(np.dstack([np.asarray(rgb), a[..., 3]]), 'RGBA').save(out, optimize=True)
