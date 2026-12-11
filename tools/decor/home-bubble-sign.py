# Home's bubble sign (the owner's mockup of 2026-12-11): a chunky rounded wooden plank with a sprig of three leaves
# over each top corner, the label written over it by the game. Our own drawing, deterministic, no inputs.
#   python3 -I tools/decor/home-bubble-sign.py <out.png>
# The picture is W x H; the plank fills PLANK (fractions of the picture), which the kit's HomeBubbles.SignPicture mirrors.
import math, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

W, H, S = 1000, 380, 4                      # picture size, supersampling
PLANK = (0.04, 0.30, 0.96, 0.94)            # left, top, right, bottom
w, h = W * S, H * S
img = Image.new('RGBA', (w, h), (0, 0, 0, 0))

def rr(box, r, fill):
    layer = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    ImageDraw.Draw(layer).rounded_rectangle(box, r, fill=fill)
    return layer

L, T, R, B = PLANK[0] * w, PLANK[1] * h, PLANK[2] * w, PLANK[3] * h
ph = B - T
rim = ph * 0.055
# Soft shadow under the plank.
shadow = rr((L + rim, T + ph * 0.10, R - rim, B + ph * 0.04), ph * 0.45, (60, 30, 10, 90)).filter(ImageFilter.GaussianBlur(ph * 0.05))
img.alpha_composite(shadow)
# The rim, the front side, then the top face with its gradient.
img.alpha_composite(rr((L, T, R, B), ph * 0.42, (110, 58, 24, 255)))
img.alpha_composite(rr((L + rim, T + rim, R - rim, B - rim), ph * 0.38, (186, 110, 48, 255)))
top = rr((L + rim, T + rim, R - rim, B - rim - ph * 0.13), ph * 0.36, (255, 255, 255, 255))
grad = np.zeros((h, w, 4), np.uint8)
ys = np.linspace(0, 1, h)[:, None]
c0, c1 = np.array([246, 204, 140]), np.array([222, 152, 82])
t = np.clip((ys * h - (T + rim)) / (ph * 0.8), 0, 1)
grad[..., :3] = (c0 + (c1 - c0) * t[..., None]).astype(np.uint8)
grad[..., 3] = np.array(top)[..., 3]
img.alpha_composite(Image.fromarray(grad, 'RGBA'))
# Wood grain: a few long soft waves, and a light along the top edge.
grain = Image.new('RGBA', (w, h), (0, 0, 0, 0))
d = ImageDraw.Draw(grain)
for k, (y0, amp, a) in enumerate([(0.30, 0.02, 60), (0.48, 0.025, 45), (0.64, 0.018, 50)]):
    pts = []
    for i in range(0, 101):
        x = L + ph * 0.35 + (R - L - ph * 0.7) * i / 100
        y = T + ph * y0 + math.sin(i / 100 * math.pi * (2 + k) + k) * ph * amp
        pts.append((x, y))
    d.line(pts, fill=(176, 104, 46, a), width=int(ph * 0.022))
img.alpha_composite(grain.filter(ImageFilter.GaussianBlur(ph * 0.006)))
hl = rr((L + ph * 0.35, T + rim + ph * 0.05, R - ph * 0.35, T + rim + ph * 0.10), ph * 0.03, (255, 246, 222, 110))
img.alpha_composite(hl.filter(ImageFilter.GaussianBlur(ph * 0.01)))

def leaf(cx, cy, angle, length, width):
    """An almond leaf from its base (cx, cy) along angle (degrees), outlined, lit, with a midrib."""
    a = math.radians(angle)
    ux, uy, vx, vy = math.cos(a), math.sin(a), -math.sin(a), math.cos(a)
    def at(s, o):
        return (cx + ux * s * length + vx * o * width, cy + uy * s * length + vy * o * width)
    n = 40
    side1 = [at(i / n, 0.5 * math.sin(math.pi * (i / n) ** 0.85) * (1 + 0.35 * math.sin(math.pi * (i / n) ** 0.85)) / 1.35) for i in range(n + 1)]
    side2 = [at(i / n, -0.5 * math.sin(math.pi * (i / n) ** 0.85) * (1 + 0.35 * math.sin(math.pi * (i / n) ** 0.85)) / 1.35) for i in range(n, -1, -1)]
    poly = side1 + side2
    layer = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    dd = ImageDraw.Draw(layer)
    dd.polygon(poly, fill=(40, 104, 30, 255))
    inset = [at(i / n, 0.5 * math.sin(math.pi * (i / n) ** 0.85) * (1 + 0.35 * math.sin(math.pi * (i / n) ** 0.85)) / 1.35 * 0.80) for i in range(n + 1)]
    inset2 = [at(i / n, -0.5 * math.sin(math.pi * (i / n) ** 0.85) * (1 + 0.35 * math.sin(math.pi * (i / n) ** 0.85)) / 1.35 * 0.80) for i in range(n, -1, -1)]
    # The near half lit, the far half a shade deeper.
    mid = [at(i / n, 0) for i in range(n + 1)]
    dd.polygon(inset[2:-2] + mid[::-1][2:-2], fill=(132, 206, 70, 255))
    dd.polygon(mid[2:-2] + inset2[2:-2], fill=(84, 166, 46, 255))
    dd.line([at(0.08, 0), at(0.85, 0)], fill=(52, 120, 34, 255), width=int(width * 0.07))
    gl = [at(0.25 + 0.4 * i / 10, 0.18) for i in range(11)]
    dd.line(gl, fill=(170, 226, 110, 255), width=int(width * 0.06))
    img.alpha_composite(layer)

def sprig(x, y, mirror):
    m = -1 if mirror else 1
    size = ph * 0.62
    for ang, ln, wd, dx, dy in [(-160, 0.80, 0.56, 0.0, 0.14), (-105, 0.92, 0.60, 0.06, 0.02), (-50, 0.72, 0.52, 0.22, 0.08)]:
        angle = ang if not mirror else 180 - ang
        leaf(x + m * dx * size, y + dy * size, angle, size * ln, size * wd)

sprig(L + ph * 0.42, T + ph * 0.16, False)
sprig(R - ph * 0.42, T + ph * 0.16, True)
img = img.resize((W, H), Image.LANCZOS)
img.save(sys.argv[1], optimize=True)
