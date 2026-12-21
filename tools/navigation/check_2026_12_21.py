"""The owner's green check of 2026-12-21 ("put this check on the claimed rewards in the game; change it everywhere").

Usage: python3 -I tools/navigation/check_2026_12_21.py tools/navigation/source/check-2026-12-21.png <Decor>/check-round.png
The picture as sent (a glossy green check on a clear ground with faint specks): alpha of 20 or less is cleared (colour under
alpha 0 too), it is cut to its alpha box, padded to a square with a 4% margin and resized with Lanczos to 512 px, PNG32.
Its output replaces Decor/check-round.png (OwnerPictures.CheckRound, slot ui.check.round), which Kit.CheckBadge draws.
"""
import sys
from PIL import Image

src, out = sys.argv[1], sys.argv[2]
im = Image.open(src).convert('RGBA')
r, g, b, a = im.split()
a = a.point(lambda v: 0 if v <= 20 else v)
z = a.point(lambda v: 0 if v == 0 else 255)
black = Image.new('L', im.size, 0)
r, g, b = (Image.composite(c, black, z) for c in (r, g, b))
im = Image.merge('RGBA', (r, g, b, a)).crop(a.getbbox())
side = max(im.width, im.height)
padded = round(side * 1.08)
canvas = Image.new('RGBA', (padded, padded), (0, 0, 0, 0))
canvas.paste(im, ((padded - im.width) // 2, (padded - im.height) // 2), im)
canvas = canvas.resize((512, 512), Image.LANCZOS)
canvas.save(out, optimize=True)
print(out, canvas.size)
