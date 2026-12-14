"""The owner's round and square buttons of 2026-12-14 ("Поменяй кнопки").

Usage: python3 -I buttons_2026_12_14.py <inputs> <out>
<inputs> holds one folder per picture as sent, each with in.png: 1 the red round close, 2 the green round plus, 3 the green
round check, 4 the blue square settings, 5 the blue square back arrow. Alpha of 20 or less is cleared (colour under alpha 0
too), each is cut to its alpha box, padded to a square with a 2% margin and resized with Lanczos to 512 px, PNG32. Copy
close-round.png and check-round.png to Decor, the rest to UI/Resources/Navigation.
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
    return im.crop(a.getbbox())
def square(im, side=512, margin=0.02):
    s = max(im.width, im.height); s2 = round(s * (1 + 2 * margin))
    c = Image.new('RGBA', (s2, s2), (0, 0, 0, 0)); c.paste(im, ((s2 - im.width) // 2, (s2 - im.height) // 2), im)
    return c.resize((side, side), Image.LANCZOS)
for i, name in ((1, 'close-round.png'), (2, 'plus-v3.png'), (3, 'check-round.png'), (4, 'control-settings-v4.png'), (5, 'control-back-v4.png')):
    im = square(load(i)); im.save(os.path.join(out_root, name), optimize=True); print(name, im.size)
