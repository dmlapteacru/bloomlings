"""The owner's No Ads bubble picture of 2026-12-19 ("Замени no ads пузырь"): a purple TV with a sprout on its top and the
crossed-out "AD" on its screen, replacing Sprig with the crossed "AD" sign of 2026-12-12.

Usage: python3 -I tools/navigation/bubble_noads_2026_12_19.py
Reads tools/navigation/source/bubble-noads-2026-12-19.png (the owner's 512 x 512 PNG as sent, transparent round the TV) and
writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/bubble-noads.png the way the bubble pictures of 2026-12-12 were
made: the faint alpha of 8 or less cleared (its colour too), cut to the drawn content (alpha above 24) with a 6 px margin,
and resized with Lanczos to 512 px on its long side only when it is longer (never enlarged), PNG32. Prints its size and hashes.
"""
import hashlib, os
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
SRC = os.path.join(HERE, 'source', 'bubble-noads-2026-12-19.png')
OUT = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor', 'bubble-noads.png')


def sha(path):
    with open(path, 'rb') as f:
        return hashlib.sha256(f.read()).hexdigest()


im = Image.open(SRC).convert('RGBA')
r, g, b, a = im.split()
a = a.point(lambda v: 0 if v <= 8 else v)
keep = a.point(lambda v: 0 if v == 0 else 255)
black = Image.new('L', im.size, 0)
r, g, b = (Image.composite(c, black, keep) for c in (r, g, b))
im = Image.merge('RGBA', (r, g, b, a))
x0, y0, x1, y1 = a.point(lambda v: 255 if v > 24 else 0).getbbox()
m = 6
box = (max(0, x0 - m), max(0, y0 - m), min(im.width, x1 + m), min(im.height, y1 + m))
im = im.crop(box)
if max(im.size) > 512:
    k = 512 / max(im.size)
    im = im.resize((round(im.width * k), round(im.height * k)), Image.LANCZOS)
im.save(OUT, optimize=True)
print('bubble-noads.png', im.size, 'crop', box)
print('  source', sha(SRC))
print('  output', sha(OUT))
