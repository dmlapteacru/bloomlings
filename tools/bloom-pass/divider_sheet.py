"""The Bloom Pass' divider in parts (the owner's word of 2026-12-28 on their recording of a pass: "I also meant how the progress bar fills, the
padlock opens, the rewards scroll and the dividing line appears"): a gold coin with an empty face, and the owner's gold padlock of the Scene
Album (`Art/Album/Resources/Album/padlock.png`, the one on every premium card) taken apart, so that its shackle can spring open: the
body, and the shackle with the ends of its legs that the body hid drawn on.

Writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/bloompass-divider.png, the kit's BloomPassDividerSheet.cs and the records.
Scale: the coin is 1 across; the padlock is 1 high, both parts standing at its middle, the shackle turning about the foot of its right leg.

Usage: python3 tools/bloom-pass/divider_sheet.py
"""
import os, sys
import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
sys.path.insert(0, os.path.join(REPO, 'tools', 'artkit'))
from sheet import Sheet, kit          # noqa: E402
from records import records           # noqa: E402

COIN = 176                            # px across, about twice its size on a 1080 px phone
LOCK = 200                            # px high
TONES = ((0x8A, 0x47, 0x06), (0xCE, 0x7A, 0x06), (0xF6, 0xAE, 0x0E), (0xFF, 0xD0, 0x1E), (0xFF, 0xE4, 0x55), (0xFF, 0xFA, 0xD8))


def tone(v):
    """The game's gold by its light, 0 the outline to 1 the glint."""
    at = np.clip(v, 0, 1) * (len(TONES) - 1); i = np.minimum(at.astype(int), len(TONES) - 2); k = (at - i)[..., None]
    t = np.array(TONES, float)
    return t[i] * (1 - k) + t[i + 1] * k


def step(x, a, b):
    k = np.clip((x - a) / (b - a), 0, 1); return k * k * (3 - 2 * k)


def coin():
    """A thick round coin: a rounded rim, a groove, a face a little hollow, lit from the upper left."""
    s = 4; n = COIN * s; y, x = (np.mgrid[0:n, 0:n] + .5) / n * 2 - 1
    r = np.hypot(x, y); out = .965
    # the height: the rim a round bead between .70 and .93, the face rising a little to its middle
    rim = np.sqrt(np.clip(1 - ((r - .815) / .125) ** 2, 0, 1)) * .12
    face = np.where(r < .70, .035 * (1 - (r / .70) ** 2), 0)
    h = rim + face
    gy, gx = np.gradient(h, 2 / n)
    light = .62 + .50 * (-(gx * -.62 + gy * -.78)) / np.sqrt(1 + gx ** 2 + gy ** 2) * 1.05
    light = np.where(r < .70, light + .05 - .10 * (y * .5 + .5), light)          # the face a little lighter at its top
    light -= .16 * np.exp(-((r - .70) / .035) ** 2)                                # the groove at the rim's foot
    along, off = (x + .59) * .72 - (y + .57) * .69, (x + .59) * .69 + (y + .57) * .72
    light += .55 * np.exp(-((along / .17) ** 2 + (off / .055) ** 2))               # the glint on the rim, along it
    light = np.where(r > .93, .0, light)                                          # the outline
    soft = step(r, .93 - .012, .93 + .012); light = light * (1 - soft)
    rgb = tone(light); a = 1 - step(r, out - .012, out + .012)
    im = np.dstack([rgb, a * 255])
    im = im.reshape(COIN, s, COIN, s, 4)
    w = im[..., 3:] / 255; c = (im[..., :3] * w).sum((1, 3)) / np.maximum(w.sum((1, 3)), 1e-6); al = w.mean((1, 3)) * 255
    return Image.fromarray(np.dstack([c, al]).round().clip(0, 255).astype(np.uint8), 'RGBA')


def padlock():
    """(body, its middle's place in it), (shackle, its hinge's place in it) in the picture's pixels, and the picture's height."""
    im = Image.open(os.path.join(REPO, 'client/Assets/Bloomlings/Art/Album/Resources/Album/padlock.png')).convert('RGBA')
    x0, y0, x1, y1 = im.getbbox(); a = np.array(im)
    top = 201                                                                     # the body's upper edge
    body = a.copy(); body[:top] = 0
    # above the body's round corners nothing but the legs is in these rows: the body's own edge runs on under them
    leg = a[176].copy(); bow = a.copy(); bow[177:] = 0
    for y in range(177, 262): bow[y] = leg
    # the feet: rounded, with the picture's own dark edge round them
    solid = leg[:, 3] > 128; edges = np.flatnonzero(np.diff(solid.astype(int))); dark = leg[edges[0] + 2, :3].astype(float)
    for a0, a1 in ((edges[0] + 1, edges[1]), (edges[2] + 1, edges[3])):
        c, half, foot, rad = (a0 + a1) / 2, (a1 - a0 + 1) / 2, 262., 20.
        for y in range(236, 262):
            for x in range(a0, a1 + 1):
                qx, qy = abs(x - c) - (half - rad), (y + .5) - (foot - rad)
                d = (np.hypot(max(qx, 0), max(qy, 0)) if qx > 0 and qy > 0 else max(qx, qy)) - rad
                m = np.clip((d + 5.5) / 2.5, 0, 1); bow[y, x, :3] = bow[y, x, :3] * (1 - m) + dark * m
                bow[y, x, 3] = min(bow[y, x, 3], int(np.clip(.5 - d, 0, 1) * 255))
    hinge = (366, 230)
    mid = ((x0 + x1) / 2, (y0 + y1) / 2)
    b, w = Image.fromarray(body), Image.fromarray(bow); bb, wb = b.getbbox(), w.getbbox()
    return (b.crop(bb), (mid[0] - bb[0], mid[1] - bb[1])), (w.crop(wb), (hinge[0] - wb[0], hinge[1] - wb[1])), y1 - y0, (hinge[0] - mid[0], hinge[1] - mid[1])


(body, bm), (bow, wm), high, hinge = padlock()
s = Sheet('bloompass-divider', 640, 8)
s.add('coin', coin(), (COIN / 2, COIN / 2), 1 / (COIN * .965))
k = LOCK / high
s.add('body', body, bm, 1 / high, k).add('bow', bow, wm, 1 / high, k)
s.write()
kit('BloomPassDividerSheet', os.path.abspath(__file__), "The Bloom Pass' divider in parts: the coin 1 across, the padlock 1 high.", [s], [
    ('Coin', 'coin', 'The gold coin, its face empty.'), ('Body', 'body', "The padlock's body, about the whole padlock's middle."), ('Shackle', 'bow', 'Its shackle with the whole of its legs, about the foot of the right one.')],
    f'        /// <summary>The foot of the right leg from the padlock\'s middle (the padlock 1 high): where the shackle turns.</summary>\n        public const float HingeX = {hinge[0] / high:.4f}f, HingeY = {hinge[1] / high:.4f}f;')
records('bloom-pass-divider', "The Bloom Pass' divider in parts (2026-12-28)", "The owner's word of 2026-12-28 on their recording of a pass (\"how the progress bar fills, the padlock opens, the rewards scroll and the dividing line\nappears\"): the coin the line grows out of, and the padlock that springs open over it.", 'tools/bloom-pass', [
    ('bloompass-divider.png', "Bloom Pass: the divider's gold coin and the gold padlock in two parts, its body and its shackle", "the owner's padlock of the Scene Album (`Album/padlock.png`); the coin is made by the script", "The owner's picture, taken apart here")])
