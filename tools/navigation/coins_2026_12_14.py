"""The owner's coin pictures of 2026-12-14: the Coins coin, the six shop packs and the Bloom Deals bubble.

Usage: python3 -I coins_2026_12_14.py <inputs> <out>
<inputs> holds one folder per picture as sent, each with in.png: 1 the coin, 2 Twig in a purple sack, 3 Drop in an open
chest with a lotus, 4 Drop on a heap (not used), 5 a big heap, 6 Sprig and Drop with a purple ribbon, 7 Drop in a top hat in
a chest, 8 stacks round a big coin, 9 three small stacks. All came with transparent backgrounds whose glow sits in the
colour channels at alpha 0, and a faint fringe at low alpha (a rainbow one round picture 6): alpha of 20 or less is cleared,
each is cut to its alpha box with a 6 px margin and resized with Lanczos (the coin to 256 px on its long side, the rest to
512), PNG32. Copy the coin to Icons/currency-coin.png and the rest to Decor.
"""
import sys, os
from PIL import Image
src_root, out_root = sys.argv[1], sys.argv[2]
os.makedirs(out_root, exist_ok=True)
def load(i):
    im = Image.open(os.path.join(src_root, str(i), 'in.png')).convert('RGBA')
    r, g, b, a = im.split()
    a = a.point(lambda v: 0 if v <= 20 else v)
    z = a.point(lambda v: 0 if v == 0 else 255)
    black = Image.new('L', im.size, 0)
    r, g, b = (Image.composite(c, black, z) for c in (r, g, b))
    im = Image.merge('RGBA', (r, g, b, a))
    x0, y0, x1, y1 = a.getbbox()
    m = 6
    return im.crop((max(0, x0 - m), max(0, y0 - m), min(im.width, x1 + m), min(im.height, y1 + m)))
def fit(im, side):
    k = side / max(im.width, im.height)
    return im.resize((round(im.width * k), round(im.height * k)), Image.LANCZOS)
def save(im, name):
    im.save(os.path.join(out_root, name), optimize=True); print(name, im.size)
save(fit(load(1), 256), 'currency-coin.png')
for pack, i in enumerate((9, 8, 5, 6, 2, 7), start=1):
    save(fit(load(i), 512), 'shop-coins-%d.png' % pack)
save(fit(load(3), 512), 'bubble-offer-bloom-chest.png')
