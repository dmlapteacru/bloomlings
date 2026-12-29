#!/usr/bin/env python3
"""The header and the panel of the two challenge pages (the owner's word and screenshot of 2026-12-29: "a beautiful hat across the whole screen, against the phone's edge ... of the same
material as the panels ... outlines"): one material a page, its edge a dark outline, a bevelled band, a gold line, inside it the page's colour with its own things faintly in it.

    Decor/luckycatch-header.png, movienight-header.png     1080 x 860, hung by its lower edge (row EDGE), the time's tab under its middle; what is over the screen's top is cut by it
    Decor/luckycatch-panel.png, movienight-panel.png       1080 x 1290, stood by its upper edge (row TOP)

    python3 tools/challenges/plates.py [<folder for a try> [cream]]           (numpy, scipy, Pillow; seconds)
"""
import os, sys
import numpy as np
from PIL import Image
from scipy import ndimage as nd
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [os.path.join(HERE, '../artkit')]
from sheet import DECOR, bleed  # noqa: E402
SRC = os.path.join(HERE, 'source'); W = 1080
EDGE, TAB_WIDE, TAB_DEEP, HEADER = 760, 290, 64, 860    # the header: its lower edge, the tab under it, the picture's height
TOP, PANEL = 34, 1290                                   # the panel: its upper edge, the picture's height
OUT, ROUND = 44, 130                                    # how far the plates go on beside the screen, and their corners' radius
RGB = lambda h: np.array([int(h[i:i + 2], 16) for i in (1, 3, 5)], np.float32)
LOOKS = {  # the outline; the band, lit and in the shade; the gold line, lit and in the shade; the body at its top and at its bottom; the shadow; how much its things show
    'luckycatch': dict(ink='#0B2B4C', band=('#5CC2F2', '#1C6DB4'), gold=('#FFE487', '#F2A322'), body=('#1F6FB4', '#124A80'), shade='#06203A', things=.12, what=('fish.png',)),
    'movienight': dict(ink='#200B38', band=('#B672EE', '#5C2796'), gold=('#FFE487', '#F2A322'), body=('#5E2B98', '#3A1764'), shade='#12051F', things=.11, what=('popcorn.png', 'tickets.png', 'reel.png')),
}
CREAM = dict(ink='#8A4B1C', band=('#FFFDF2', '#F3D9A6'), gold=('#FFD978', '#E99A25'), body=('#FFF3DA', '#FBE3BC'), shade='#3A2210', things=.0, what=('fish.png',))


def box(x, y, x0, y0, x1, y1, r):
    """The distance to a rounded box, less than none inside."""
    qx = np.abs(x - (x0 + x1) / 2) - (x1 - x0) / 2 + r; qy = np.abs(y - (y0 + y1) / 2) - (y1 - y0) / 2 + r
    return np.hypot(np.maximum(qx, 0), np.maximum(qy, 0)) + np.minimum(np.maximum(qx, qy), 0) - r


def join(a, b, k):
    """Both together, their inner corner filled round."""
    h = np.clip(.5 + .5 * (b - a) / k, 0, 1); return b * (1 - h) + a * h - k * h * (1 - h)


def things(look, h, seed):
    """The page's own pictures as faint shapes, staggered and each turned a little."""
    o = np.zeros((h, W), np.float32); shapes = []
    for n in look['what']:                               # its light and dark stay in it, so that a ticket is a ticket
        im = Image.open(os.path.join(SRC, n)).convert('RGBA'); im = im.crop(im.getchannel('A').getbbox()); im.thumbnail((100, 100), Image.LANCZOS); v = np.asarray(im).astype(np.float32); g = v[..., :3].mean(2); in_ = v[..., 3] > 128; lo, hi = np.percentile(g[in_], (6, 94)); shapes.append(Image.fromarray((v[..., 3] * np.clip(.35 + .65 * (g - lo) / max(1, hi - lo), .2, 1)).astype(np.uint8)))
    rng = np.random.default_rng(seed); k = 0
    for row, y in enumerate(range(-20, h, 118)):
        for x in range(-40 - (row % 2) * 84, W + 60, 168):
            im = shapes[k % len(shapes)].rotate(float(rng.uniform(-20, 20)), Image.BICUBIC, expand=True); a = np.asarray(im).astype(np.float32) / 255; k += 1; y0, x0 = y, x; ys, xs = slice(max(0, y0), min(h, y0 + a.shape[0])), slice(max(0, x0), min(W, x0 + a.shape[1]))
            if ys.stop > ys.start and xs.stop > xs.start: o[ys, xs] = np.maximum(o[ys, xs], a[ys.start - y0:ys.stop - y0, xs.start - x0:xs.stop - x0])
        if len(shapes) > 1: k += 1
    return nd.gaussian_filter(o, .6)


def plate(look, d, y, up, seed):
    """The material over a shape: `d` its distance, `up` 1 where the edge seen is the upper one, -1 where it is the lower one (the light comes from above)."""
    h = d.shape[0]; t = -d; on = lambda a, b: np.clip(t - a + .5, 0, 1) * np.clip(b - t + .5, 0, 1); mix = lambda a, b, k: a * (1 - k[..., None]) + b * k[..., None]; c = {k: RGB(v) if isinstance(v, str) else [RGB(q) for q in v] for k, v in look.items() if k in ('ink', 'band', 'gold', 'body', 'shade')}
    gy = np.gradient(d, axis=0); lit = np.clip(.5 - .5 * gy, 0, 1)                          # 1 on an edge that looks up, 0 on one that looks down
    k = np.clip(y / h, 0, 1); body = mix(c['body'][0], c['body'][1], np.broadcast_to(k, d.shape)); shape = things(look, h, seed); body = body + (255 - body) * (shape * look['things'])[..., None]
    body = body * (1 - .34 * np.exp(-np.maximum(t - 40, 0) / 12) * np.where(up > 0, 1, .7))[..., None] + c['ink'] * (.34 * np.exp(-np.maximum(t - 40, 0) / 12) * np.where(up > 0, 1, .7))[..., None]
    o = body; s = np.clip((t - 6) / 21, 0, 1); band = mix(c['band'][1], c['band'][0], np.clip(lit * .75 + (.5 - np.abs(s - .5)) * .5, 0, 1)); band = band + (255 - band) * (np.exp(-((s - np.where(lit > .5, .2, .8)) / .10) ** 2) * (.30 + .35 * lit))[..., None]
    o = mix(o, c['ink'], on(36, 40)); o = mix(o, mix(c['gold'][1], c['gold'][0], np.clip(.25 + .6 * lit + .4 * np.exp(-((t - 32.5) / 1.6) ** 2), 0, 1)), on(29.5, 36.5)); o = mix(o, c['ink'], on(26, 30)); o = mix(o, band, on(6, 26.5)); o = mix(o, c['ink'], on(-2, 6.5))
    alpha = np.clip(t + .5, 0, 1); drop = np.clip(-(nd.shift(d, (9, 0), order=1, mode='nearest')) / 1. + .5, 0, 1); drop = nd.gaussian_filter(drop, 9) * .42; a = alpha + drop * (1 - alpha); rgb = (o * alpha[..., None] + c['shade'] * (drop * (1 - alpha))[..., None]) / np.maximum(a, 1e-4)[..., None]
    return Image.fromarray(np.dstack([rgb.clip(0, 255), a * 255]).round().astype(np.uint8), 'RGBA')


def header(look):
    y, x = np.mgrid[:HEADER, :W].astype(np.float32); d = join(box(x, y, -OUT, -3000, W + OUT, EDGE, ROUND), box(x, y, W / 2 - TAB_WIDE / 2, EDGE - 120, W / 2 + TAB_WIDE / 2, EDGE + TAB_DEEP, 40), 26); return plate(look, d, y, -np.ones_like(d), 3)


def panel(look):
    y, x = np.mgrid[:PANEL, :W].astype(np.float32); d = box(x, y, -OUT, TOP, W + OUT, 6000, ROUND); return plate(look, d, y, np.ones_like(d), 5)


def main():
    to = sys.argv[1] if len(sys.argv) > 1 else DECOR
    for name, look in LOOKS.items():
        if 'cream' in sys.argv[2:]: look = CREAM
        for part, im in (('header', header(look)), ('panel', panel(look))): path = os.path.join(to, f'{name}-{part}.png'); bleed(im).save(path, optimize=True); print(path, im.size, os.path.getsize(path) // 1024, 'KB')


if __name__ == '__main__': main()
