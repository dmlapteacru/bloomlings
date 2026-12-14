"""Home's Play from the owner's separate parts of 2026-12-13 ("the button on its own, so it is easier to recolour, and
the flowers with the leaves"): tools/navigation/play-parts/button.png, leaves.png and flowers.png (the big and the small
daisy). The button is darkened a little, 9% (the owner's "a bit darker", then "a tiny bit lighter" than 14%); Play stays green on every
level (the owner, 2026-12-13: Home's Level plaque takes the class's colour instead). The leaves stand behind its ends
and the daisies in front, on play-reference-v2's canvas
(1961×802), so the runtime crop (18,79)-(1942,715) and nine-slice (25%, 30%) stay.
Usage: python3 -I tools/navigation/compose_play.py <parts dir> <out.png>"""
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

def tone(im, darker=0.09):
    a = np.asarray(im)
    hsv = np.asarray(im.convert('RGB').convert('HSV')).astype(np.float32)
    h, s, v = hsv[..., 0] * 360 / 255, hsv[..., 1] / 255, hsv[..., 2] / 255
    green = np.clip(np.minimum(h - 50, 175 - h) / 8, 0, 1) * np.clip((s - 0.2) / 0.15, 0, 1)
    S2, V2 = np.clip(s * (1 + green * 0.04), 0, 1), v * (1 - green * darker)
    rgb = Image.fromarray((np.stack([h / 360, S2, V2], -1) * 255).astype(np.uint8), 'HSV').convert('RGB')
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
    place(c, leaves, 1665, 525, 290, flip_y=True, turn=22)
    bw = 1400; bh = round(button.height * bw / button.width)
    c.alpha_composite(face.resize((bw, bh), Image.LANCZOS), ((W - bw) // 2, 395 - bh // 2))
    # the daisies over the ends: the big one at the left, the small one low at the right
    place(c, big, 290, 440, 250)
    place(c, small, 1700, 490, 180)
    return c

compose(tone(button)).save(sys.argv[2], optimize=True)
