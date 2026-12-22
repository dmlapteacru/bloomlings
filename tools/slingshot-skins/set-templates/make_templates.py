#!/usr/bin/env python3
"""Templates for the building set's pictures (Twig's Slingshot+, the owner's question of 2026-12-22: "maybe we can stretch a texture").

    python3 tools/slingshot-skins/set-templates/make_templates.py            writes template-<kind>.png (1024 x 1024, what to paint over)
    python3 tools/slingshot-skins/set-templates/make_templates.py --test     writes test/<kind>.png too: three pictures painted by this
                                                                             script on the templates, for trying the way out

LAYOUT is the one place that says where each side lies; playtest/design/SlingshotFormsSetPictured.cs reads the same numbers.
"""
import math
import os
import random
import sys

from PIL import Image, ImageDraw, ImageFilter, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
SIZE, BLEED = 1024, 12

# kind -> side -> (x, y, width, height) in the picture; paint BLEED pixels past every side.
LAYOUT = {
    "block": {"FRONT (emblem)": (16, 16, 488, 488), "SIDE (emblem)": (520, 16, 488, 488), "TOP": (16, 520, 488, 488), "INSIDE (raw wood)": (520, 520, 488, 488)},
    "beam": {"FRONT (leaf)": (16, 16, 312, 936), "SIDE (leaf)": (352, 16, 312, 936), "END": (688, 16, 312, 312), "PLAIN SIDE (no leaf; for the raised leaf)": (688, 352, 312, 588)},
    "jar": {"BODY, half way round (fruit in the middle)": (16, 16, 992, 508), "LID TOP": (16, 560, 440, 440), "LID SIDE, half way round": (480, 560, 528, 72), "JAM, seen from under": (480, 680, 320, 320)},
    "barrel": {"STAVES, half way round (acorn in the middle)": (16, 16, 992, 668), "LID (acorn)": (16, 712, 296, 296), "HOOP, half way round": (340, 712, 668, 56)},
    "churn": {"BODY, half way round (drop low on it)": (16, 16, 496, 776), "RIM, half way round": (536, 16, 472, 60), "LID": (536, 100, 400, 400)},
    "planter": {"BODY, half way round (flower in the middle)": (16, 16, 992, 520), "RIM, half way round": (16, 564, 992, 192), "EARTH": (16, 784, 224, 224)},
    "toadstool": {"CAP, from its rim (bottom) to its top (top edge), half way round": (16, 16, 992, 556), "STEM, half way round": (16, 600, 620, 220), "GILLS (a disc)": (664, 600, 340, 340)},
    "gable": {"FRONT (flower; the triangle only)": (16, 16, 992, 331), "TILES, one course seen from above": (16, 380, 480, 200), "TILES, their front edge": (520, 380, 488, 90)},
}

# The emblems' outlines, x and y up from their middle: the same as playtest/design/SlingshotFormsSet.cs cuts them (Flower, LeafShape, Droplet, Nut).


def flower_outline(n=70):
    return [(r * math.cos(a), r * math.sin(a)) for a in (math.pi / 2 + i * 2 * math.pi / n for i in range(n)) for r in [0.55 + 0.45 * abs(math.cos(2.5 * (a - math.pi / 2))) ** 0.55]]


def leaf_outline(n=10):
    p = [(0.1, -1.0)]
    for i in range(2 * n + 1):
        t = (i if i <= n else 2 * n - i) / n
        half = max(0.12 if t < 0.5 else 0.0, 0.66 * max(0.0, math.sin(math.pi * t ** 0.72)) ** 0.92)
        p.append((0.0 if i == n else half if i < n else -half, -0.76 + 1.8 * t))
    return p + [(-0.1, -1.0)]


def drop_outline(n=22):
    p = []
    for i in range(n - 2):
        a = (0 if i == 0 else i + 1) * 2 * math.pi / n
        p.append((-0.82 * math.sin(a) * abs(math.sin(a / 2)) ** 1.35, 0.98 * math.cos(a) + 0.06))
    return p


def acorn_outline():
    right = [(0.0, -0.98), (0.2, -0.84), (0.44, -0.55), (0.58, -0.2), (0.62, 0.1), (0.78, 0.12), (0.8, 0.26), (0.68, 0.5), (0.42, 0.68), (0.19, 0.75), (0.17, 1.0)]
    return right + [(-x, y) for x, y in reversed(right[1:])]


OUTLINES = {"flower": flower_outline(), "leaf": leaf_outline(), "drop": drop_outline(), "acorn": acorn_outline()}

# kind -> start of a side's name -> (emblem, pixels a unit of its outline, pixels its middle is below the side's).
EMBLEMS = {
    "block": {"FRONT": ("flower", 145, 0), "SIDE": ("flower", 145, 0)},
    "beam": {"FRONT": ("leaf", 107, 0), "SIDE": ("leaf", 107, 0)},
    "barrel": {"STAVES": ("acorn", 170, 0), "LID": ("acorn", 108, 0)},
    "churn": {"BODY": ("drop", 149, 55)},
    "planter": {"BODY": ("flower", 187, 0)},
    "gable": {"FRONT": ("flower", 102, 20)},
}

# The step from a side's frame down to its panel: from so many pixels in to so many.
STEP = {"block": (82, 100), "beam": (61, 69)}


def font(size):
    for name in ("/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf", "DejaVuSans-Bold.ttf"):
        try:
            return ImageFont.truetype(name, size)
        except OSError:
            continue
    return ImageFont.load_default()


def template(kind, emblem=None):
    im = Image.new("RGB", (SIZE, SIZE), (214, 214, 220))
    d = ImageDraw.Draw(im)
    for name, (x, y, w, h) in LAYOUT[kind].items():
        # The bleed, the side, a quiet edge, the emblem's room.
        d.rectangle((x - BLEED, y - BLEED, x + w + BLEED - 1, y + h + BLEED - 1), fill=(255, 196, 196))
        d.rectangle((x, y, x + w - 1, y + h - 1), fill=(255, 255, 255), outline=(200, 40, 60), width=2)
        quiet = int(0.1 * min(w, h))
        d.rectangle((x + quiet, y + quiet, x + w - quiet, y + h - quiet), outline=(120, 160, 230), width=2)
        if kind in STEP and "INSIDE" not in name:
            a, b = STEP[kind]
            d.rectangle((x + a, y + a, x + w - a, y + h - a), outline=(255, 214, 150), width=b - a)
        if kind == "jar" and name.startswith("BODY"):
            d.ellipse((x + w / 2 - 203, y + h / 2 - 203, x + w / 2 + 203, y + h / 2 + 203), outline=(40, 150, 70), width=4)
        for start, (mark, unit, below) in EMBLEMS.get(kind, {}).items():
            if name.startswith(start):
                points = [(x + w / 2 + px * unit, y + h / 2 + below - py * unit) for px, py in OUTLINES[emblem or mark]]
                d.line(points + points[:2], fill=(40, 150, 70), width=4, joint="curve")
        if kind == "gable" and name.startswith("FRONT"):
            d.line((x, y + h, x + w / 2, y, x + w, y + h), fill=(200, 40, 60), width=3)
        size, words = 22, name.split(" ")
        lines, line = [], ""
        for word in words:
            if d.textlength((line + " " + word).strip(), font=font(size)) > w - 24:
                lines.append(line)
                line = word
            else:
                line = (line + " " + word).strip()
        lines.append(line)
        for i, text in enumerate(lines):
            d.text((x + 12, y + 10 + i * 27), text, fill=(60, 60, 80), font=font(size))
    im.save(os.path.join(HERE, "template-%s.png" % (kind if emblem is None else kind + "-" + emblem)), optimize=True)


# ---- Test pictures: painted with a few thousand brush strokes, no light in them ----

class Canvas:
    """Twice the size, brushed on, brought down at the end."""

    def __init__(self, seed):
        self.im = Image.new("RGB", (SIZE * 2, SIZE * 2), (200, 200, 200))
        self.r = random.Random(seed)

    def fill(self, box, color):
        x, y, w, h = box
        ImageDraw.Draw(self.im).rectangle(((x - BLEED) * 2, (y - BLEED) * 2, (x + w + BLEED) * 2, (y + h + BLEED) * 2), fill=color)

    def strokes(self, box, colors, count, length, width, angle, wobble, alpha, inside=None):
        """Bristly strokes of the colours over a box, one way with a wobble."""
        x, y, w, h = [v * 2 for v in box]
        layer = Image.new("RGBA", (int(w + 48), int(h + 48)), (0, 0, 0, 0))
        d = ImageDraw.Draw(layer)
        for _ in range(count):
            cx, cy = self.r.uniform(0, w + 48), self.r.uniform(0, h + 48)
            if inside and not inside(cx / 2 - 12, cy / 2 - 12):
                continue
            a = angle + self.r.gauss(0, wobble)
            l, t = length * self.r.uniform(0.5, 1.4) * 2, max(1.0, width * self.r.uniform(0.4, 1.3) * 2)
            c = self.r.choice(colors)
            bend = self.r.gauss(0, 0.12)
            pts = []
            for k in range(7):
                s = (k / 6 - 0.5) * l
                pts.append((cx + math.cos(a) * s - math.sin(a) * bend * s * s / l * 2, cy + math.sin(a) * s + math.cos(a) * bend * s * s / l * 2))
            for b in range(3):
                o = (b - 1) * t / 3
                d.line([(px - math.sin(a) * o, py + math.cos(a) * o) for px, py in pts], fill=c + (int(alpha * self.r.uniform(0.55, 1.0)),), width=max(1, int(t / 2.4)), joint="curve")
        layer = layer.filter(ImageFilter.GaussianBlur(0.8))
        self.im.paste(layer, (int(x - 24), int(y - 24)), layer)

    def shape(self, points, color, blur=0.8, alpha=255):
        mask = Image.new("L", self.im.size, 0)
        ImageDraw.Draw(mask).polygon([(px * 2, py * 2) for px, py in points], fill=alpha)
        if blur:
            mask = mask.filter(ImageFilter.GaussianBlur(blur * 2))
        self.im.paste(Image.new("RGB", self.im.size, color), (0, 0), mask)

    def edge(self, box, inset, width, color, alpha):
        """An even line of dark or light round a box: the shade a step always has, whichever way it faces."""
        x, y, w, h = box
        mask = Image.new("L", self.im.size, 0)
        ImageDraw.Draw(mask).rounded_rectangle(((x + inset) * 2, (y + inset) * 2, (x + w - inset) * 2, (y + h - inset) * 2), radius=26, outline=alpha, width=int(width * 2))
        self.im.paste(Image.new("RGB", self.im.size, color), (0, 0), mask.filter(ImageFilter.GaussianBlur(width * 0.7)))

    def save(self, kind):
        im = self.im.resize((SIZE, SIZE), Image.LANCZOS)
        im.save(os.path.join(HERE, "test", kind + ".png"), optimize=True)


def mix(a, b, t):
    return tuple(int(p + (q - p) * t) for p, q in zip(a, b))


def polar(cx, cy, r, f, n=90, turn=0.0):
    return [(cx + r * f(a) * math.cos(a + turn), cy + r * f(a) * math.sin(a + turn)) for a in (i * 2 * math.pi / n for i in range(n))]


def daisy(c, cx, cy, r):
    c.shape(polar(cx, cy + 0, r * 1.09, lambda a: 0.6 + 0.4 * abs(math.cos(2.5 * a)) ** 0.5, turn=-math.pi / 2), (120, 30, 22), 5, 130)
    for i in range(5):
        a = -math.pi / 2 + i * 2 * math.pi / 5
        px, py = cx + math.cos(a) * r * 0.58, cy + math.sin(a) * r * 0.58
        petal = polar(px, py, r * 0.43, lambda t: 1.0)
        c.shape(petal, (240, 226, 216), 0.8)
        c.shape(polar(px, py, r * 0.385, lambda t: 1.0), (253, 248, 238), 1.4)
        inside = lambda x, y, px=px, py=py: math.hypot(x + bx - px, y + by - py) < r * 0.36
        bx, by = px - r * 0.45, py - r * 0.45
        c.strokes((bx, by, r * 0.9, r * 0.9), [(255, 253, 246), (248, 240, 232), (252, 245, 236)], 220, r * 0.35, 3, a, 0.25, 150, inside)
    c.shape(polar(cx, cy, r * 0.32, lambda t: 1.0), (196, 120, 20), 1)
    c.shape(polar(cx, cy, r * 0.28, lambda t: 1.0), (246, 184, 40), 1.4)
    for i in range(46):
        a, q = i * 2.399, r * 0.25 * math.sqrt(i / 46)
        c.shape(polar(cx + math.cos(a) * q, cy + math.sin(a) * q, r * 0.028, lambda t: 1.0, 10), mix((255, 222, 110), (214, 136, 24), (i % 5) / 5), 0.6)


def block():
    c = Canvas(3)
    base, deep, light = (232, 84, 56), (176, 44, 30), (250, 128, 92)
    for name, box in LAYOUT["block"].items():
        x, y, w, h = box
        if name.startswith("INSIDE"):
            c.fill(box, (232, 190, 132))
            c.strokes(box, [(214, 164, 104), (244, 210, 156), (226, 180, 120), (200, 146, 90)], 900, 130, 5, math.pi / 2, 0.04, 140)
            continue
        c.fill(box, base)
        c.strokes(box, [base, mix(base, deep, 0.3), mix(base, light, 0.4), mix(base, (240, 100, 40), 0.5)], 900, 120, 9, math.pi / 2, 0.06, 150)
        panel = (x + 82, y + 82, w - 164, h - 164)
        c.fill((panel[0] + BLEED, panel[1] + BLEED, panel[2] - 2 * BLEED, panel[3] - 2 * BLEED), mix(base, deep, 0.32))
        inner = (panel[0] + 24, panel[1] + 24, panel[2] - 48, panel[3] - 48)
        c.strokes(inner, [mix(base, deep, 0.25), mix(base, deep, 0.5), mix(base, light, 0.12)], 500, 110, 6, math.pi / 2, 0.05, 150)
        c.strokes(inner, [deep, mix(deep, (90, 20, 16), 0.4)], 34, 150, 2.2, math.pi / 2, 0.05, 150)
        # The frame's four boards: their own way of the grain, their mitres.
        for side in (0, 1):
            for at in (y + 14, y + h - 74):
                c.strokes((x + 60, at, w - 120, 60), [mix(base, light, 0.35), base, mix(base, deep, 0.2), light], 260, 110, 5, 0, 0.05, 130)
        for a, b in (((x, y), (x + 84, y + 84)), ((x + w, y), (x + w - 84, y + 84)), ((x, y + h), (x + 84, y + h - 84)), ((x + w, y + h), (x + w - 84, y + h - 84))):
            c.shape([(a[0] - 2, a[1]), (a[0] + 2, a[1]), (b[0] + 2, b[1]), (b[0] - 2, b[1])], deep, 1, 190)
        c.edge(box, 80, 9, (104, 22, 16), 230)
        c.edge(box, 70, 5, light, 170)
        c.edge(box, 16, 8, light, 150)
        for _ in range(9):
            # Paint rubbed off the frame's edges, the wood under it.
            t = c.r.uniform(0.05, 0.95)
            px, py = c.r.choice(((x + t * w, y + 20), (x + t * w, y + h - 20), (x + 20, y + t * h), (x + w - 20, y + t * h)))
            c.shape(polar(px, py, c.r.uniform(4, 11), lambda a, s=c.r.random(): 0.7 + 0.3 * math.sin(3 * a + 9 * s)), (238, 186, 128), 0.8, 220)
        if "emblem" in name:
            daisy(c, x + w / 2, y + h / 2, 150)
    c.save("block")


def beam():
    c = Canvas(5)
    base, deep, light, warm = (240, 228, 204), (188, 166, 140), (255, 250, 236), (232, 206, 164)
    for name, box in LAYOUT["beam"].items():
        x, y, w, h = box
        c.fill(box, base)
        c.strokes(box, [base, mix(base, deep, 0.35), light, warm, mix(base, (206, 196, 206), 0.6)], int(w * h / 260), 46, 14, 0.5, 1.2, 105)
        c.strokes(box, [mix(base, deep, 0.6), light], int(w * h / 1700), 12, 3, 0.4, 1.5, 120)
        for _ in range(int(w * h / 26000)):
            px, py, r = c.r.uniform(x + 30, x + w - 30), c.r.uniform(y + 30, y + h - 30), c.r.uniform(5, 15)
            s = c.r.random()
            c.shape(polar(px, py, r * 1.35, lambda a: 0.75 + 0.25 * math.sin(3 * a + 9 * s)), light, 1.4, 190)
            c.shape(polar(px, py, r, lambda a: 0.75 + 0.25 * math.sin(3 * a + 9 * s)), mix(base, deep, 0.75), 1.2, 230)
        if name.startswith("PLAIN"):
            # Squeezed to the room left: its panel's line is squeezed with it, so it is left to the form.
            continue
        c.edge(box, 40, 6, mix(deep, (130, 100, 80), 0.4), 170)
        c.edge(box, 30, 5, light, 200)
        if "leaf" in name:
            # Painted a little past the outline, which is where way C cuts it.
            cx, cy, r = x + w / 2, y + h / 2, 107
            shape = lambda k: [(cx + px * k, cy - py * k) for px, py in OUTLINES["leaf"]]
            c.shape(shape(r * 1.13), mix(deep, (110, 84, 60), 0.5), 5, 170)
            c.shape(shape(r * 1.05), (44, 104, 34), 1)
            c.shape(shape(r * 0.95), (92, 168, 52), 1.6)
            half = lambda t: 0.66 * max(0.0, math.sin(math.pi * min(1.0, max(0.0, t)) ** 0.72)) ** 0.92
            for side in (-1, 1):
                bx, by = cx - (r if side < 0 else 0), cy - r
                ok = lambda px, py, bx=bx, by=by: abs(px + bx - cx) < 0.86 * r * half(((cy - py - by) / r + 0.76) / 1.8)
                c.strokes((bx, by, r, 2 * r), [(122, 194, 70), (70, 144, 44), (100, 178, 58), (146, 210, 92)], 300, 40, 5, -side * 0.75, 0.12, 150, ok)
            c.shape([(cx - 4, cy + r * 0.95), (cx + 4, cy + r * 0.95), (cx + 1, cy - r * 0.9), (cx - 1, cy - r * 0.9)], (38, 92, 30), 0.8)
            for k in range(4):
                for side in (-1, 1):
                    ty = cy + r * (0.52 - 0.3 * k)
                    reach = 0.48 if k < 3 else 0.3
                    c.shape([(cx, ty - 3), (cx, ty + 3), (cx + side * r * reach, ty - r * 0.75 * reach)], (38, 92, 30), 0.8)
    c.save("beam")


def strawberry(c, cx, cy, r, turn):
    f = lambda a: 0.8 + 0.24 * max(0.0, math.sin(a)) ** 3 - 0.1 * max(0.0, -math.sin(a)) ** 4
    c.shape(polar(cx, cy, r * 1.1, f, turn=turn), (116, 10, 24), 3)
    c.shape(polar(cx, cy, r, f, turn=turn), (226, 36, 44), 1.6)
    bx, by = cx - r, cy - r
    ok = lambda px, py: math.hypot(px + bx - cx, py + by - cy) < 0.86 * r * f(math.atan2(py + by - cy, px + bx - cx) - turn)
    c.strokes((bx, by, 2 * r, 2 * r), [(240, 62, 58), (206, 22, 38), (248, 92, 74)], 260, 34, 6, 1.3 + turn, 0.4, 130, ok)
    for row in range(5):
        for k in range(-3, 4):
            u, v = (k + 0.5 * (row & 1)) * 0.3, -0.5 + row * 0.3
            px, py = cx + r * (u * math.cos(turn) - v * math.sin(turn)), cy + r * (u * math.sin(turn) + v * math.cos(turn))
            if math.hypot(u, v) < 0.76 * f(math.atan2(v, u)):
                c.shape(polar(px, py, r * 0.055, lambda a: 1.0, 12), (150, 14, 26), 0.8)
                c.shape(polar(px, py + 1, r * 0.035, lambda a: 1.0, 12), (255, 214, 120), 0.5)
    for k in range(5):
        a = -math.pi / 2 + turn + (k - 2) * 0.62
        sx, sy = cx + r * 0.72 * math.sin(turn), cy - r * 0.72 * math.cos(turn)
        tip = (sx + r * 0.62 * math.cos(a), sy + r * 0.36 * math.sin(a) + (r * 0.12 if k in (0, 4) else 0))
        n = (-math.sin(a) * r * 0.13, math.cos(a) * r * 0.13)
        c.shape([(sx - n[0], sy - n[1]), ((sx + tip[0]) / 2 - n[0] * 1.3, (sy + tip[1]) / 2 - n[1] * 1.3), tip, ((sx + tip[0]) / 2 + n[0] * 1.3, (sy + tip[1]) / 2 + n[1] * 1.3), (sx + n[0], sy + n[1])], (84, 170, 52) if k % 2 else (58, 142, 40), 1)


def jar():
    c = Canvas(9)
    jam, deep, light = (214, 34, 58), (138, 12, 38), (246, 84, 92)
    box = LAYOUT["jar"]["BODY, half way round (fruit in the middle)"]
    x, y, w, h = box
    c.fill(box, jam)
    c.strokes(box, [jam, mix(jam, deep, 0.4), mix(jam, light, 0.35), mix(jam, light, 0.7)], 1300, 60, 16, 0.2, 1.0, 95)
    for _ in range(26):
        px, py, r = c.r.uniform(x, x + w), c.r.uniform(y + 30, y + h - 20), c.r.uniform(18, 40)
        s = c.r.random()
        c.shape(polar(px, py, r, lambda a: 0.8 + 0.2 * math.sin(3 * a + 9 * s)), mix(jam, deep, 0.6), 6, 150)
        c.shape(polar(px, py, r * 0.6, lambda a: 1.0), mix(jam, light, 0.7), 8, 120)
    for _ in range(90):
        c.shape(polar(c.r.uniform(x, x + w), c.r.uniform(y + 20, y + h), 3.2, lambda a: 1.0, 10), (255, 206, 120), 0.8, 220)
    cx, cy = x + w / 2, y + h / 2 + 8
    c.shape(polar(cx, cy, 186, lambda a: 1 + 0.045 * math.cos(16 * a)), (150, 20, 40), 5, 190)
    c.shape(polar(cx, cy, 178, lambda a: 1 + 0.045 * math.cos(16 * a)), (255, 246, 226), 1)
    c.shape(polar(cx, cy, 150, lambda a: 1.0), (250, 226, 196), 2)
    strawberry(c, cx + 34, cy + 28, 96, 0.35)
    strawberry(c, cx - 48, cy - 8, 92, -0.28)
    top = LAYOUT["jar"]["LID TOP"]
    side = LAYOUT["jar"]["LID SIDE, half way round"]
    for b in (top, side):
        c.fill(b, (206, 34, 48))
        c.strokes(b, [(224, 58, 62), (178, 20, 38), (238, 88, 84)], 500, 60, 8, 0.0 if b is side else 0.7, 0.2, 120)
    x, y, w, h = top
    cx, cy = x + w / 2, y + h / 2
    c.shape(polar(cx, cy, 186, lambda a: 1 + 0.03 * math.cos(20 * a)), (255, 246, 226), 1)
    strawberry(c, cx, cy + 6, 128, 0.2)
    x, y, w, h = side
    for k in range(23):
        c.shape([(x + k * 24 - 3, y), (x + k * 24 + 3, y), (x + k * 24 + 3, y + h), (x + k * 24 - 3, y + h)], (140, 12, 30), 2, 150)
    foot = LAYOUT["jar"]["JAM, seen from under"]
    c.fill(foot, mix(jam, deep, 0.3))
    c.strokes(foot, [jam, deep, light], 300, 40, 10, 0.4, 1.5, 90)
    c.save("jar")


if __name__ == "__main__":
    for each in LAYOUT:
        template(each)
    for each in ("leaf", "drop", "acorn"):
        template("block", each)
    if "--test" in sys.argv:
        os.makedirs(os.path.join(HERE, "test"), exist_ok=True)
        block()
        beam()
        jar()
