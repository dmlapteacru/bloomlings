"""Home's Play from the owner's separate parts of 2026-12-13 ("the button on its own, so it is easier to recolour, and
the flowers with the leaves"): tools/navigation/play-parts/button.png, leaves.png and flowers.png (the big and the small
daisy). The button is darkened a little (as play-reference-v3, the owner's "a bit darker") or turned red / purple for a
Hard / Super Hard next level; the leaves stand behind its ends and the daisies in front, on play-reference-v2's canvas
(1961×802), so the runtime crop (18,79)-(1942,715) and nine-slice (25%, 30%) stay.
Usage: python3 -I tools/navigation/compose_play.py <parts dir> <out normal.png> <out hard.png> <out superhard.png> [sheet.png]"""
import sys, numpy as np
from PIL import Image
parts = sys.argv[1].rstrip('/') + '/'
button = Image.open(parts + 'button.png').convert('RGBA')
leaves = Image.open(parts + 'leaves.png').convert('RGBA')
flowers = Image.open(parts + 'flowers.png').convert('RGBA')
fa = np.asarray(flowers)[..., 3]
cols = np.nonzero((fa > 8).any(0))[0]
gap = cols[np.argmax(np.diff(cols))]                    # the empty band between the two daisies
def trim(im):
    a = np.asarray(im)[..., 3]; ys, xs = np.nonzero(a > 2)
    return im.crop((xs.min(), ys.min(), xs.max() + 1, ys.max() + 1))
big, small = trim(flowers.crop((0, 0, gap + 1, flowers.height))), trim(flowers.crop((gap + 1, 0, flowers.width, flowers.height)))
W, H = 1961, 802

def tone(im, target=None, darker=0.14):
    a = np.asarray(im)
    hsv = np.asarray(im.convert('RGB').convert('HSV')).astype(np.float32)
    h, s, v = hsv[..., 0] * 360 / 255, hsv[..., 1] / 255, hsv[..., 2] / 255
    green = np.clip(np.minimum(h - 50, 175 - h) / 8, 0, 1) * np.clip((s - 0.2) / 0.15, 0, 1)
    if target is None:
        H2, S2, V2 = h, np.clip(s * (1 + green * 0.04), 0, 1), v * (1 - green * darker)
    else:
        nh = (target[0] + (h - 95) * 0.35) % 360
        H2 = np.where(green > 0, nh, h)
        S2 = np.clip(s * (1 + (target[1] - 1) * green), 0, 1)
        V2 = np.clip(v * (1 + (target[2] - 1) * green), 0, 1)
    rgb = Image.fromarray((np.stack([H2 / 360, S2, V2], -1) * 255).astype(np.uint8), 'HSV').convert('RGB')
    mix = np.asarray(rgb).astype(np.float32) * green[..., None] + a[..., :3].astype(np.float32) * (1 - green[..., None])
    return Image.fromarray(np.dstack([mix, a[..., 3]]).astype(np.uint8), 'RGBA')

def place(canvas, im, cx, cy, height, flip_x=False, flip_y=False, turn=0):
    im = im.copy()
    if flip_x: im = im.transpose(Image.FLIP_LEFT_RIGHT)
    if flip_y: im = im.transpose(Image.FLIP_TOP_BOTTOM)
    k = height / im.height
    im = im.resize((max(1, round(im.width * k)), max(1, round(im.height * k))), Image.LANCZOS)
    if turn: im = im.rotate(turn, Image.BICUBIC, expand=True)
    canvas.alpha_composite(im, (round(cx - im.width / 2), round(cy - im.height / 2)))

def compose(face):
    c = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    # the leaves behind the ends: up and out at the upper corners, down and out at the lower ones
    place(c, leaves, 255, 255, 340, flip_x=True, turn=14)
    place(c, leaves, 250, 555, 270, flip_x=True, flip_y=True, turn=-12)
    place(c, leaves, 1712, 255, 340, turn=-14)
    place(c, leaves, 1718, 560, 260, flip_y=True, turn=12)
    bw = 1400; bh = round(button.height * bw / button.width)
    c.alpha_composite(face.resize((bw, bh), Image.LANCZOS), ((W - bw) // 2, 395 - bh // 2))
    # the daisies over the ends: the big one at the left, the small one low at the right
    place(c, big, 290, 440, 250)
    place(c, small, 1690, 560, 180)
    return c

compose(tone(button)).save(sys.argv[2], optimize=True)
compose(tone(button, (356, 1.0, 0.95))).save(sys.argv[3], optimize=True)
compose(tone(button, (282, 0.95, 0.92))).save(sys.argv[4], optimize=True)
if len(sys.argv) > 5:
    sheet = Image.new('RGB', (980, 1203), (235, 222, 200))
    for i, f in enumerate(sys.argv[2:5]):
        im = Image.open(f).crop((18, 79, 1942, 715)); im.thumbnail((960, 400)); sheet.paste(im, (10, 10 + i * 398), im)
    sheet.save(sys.argv[5])
