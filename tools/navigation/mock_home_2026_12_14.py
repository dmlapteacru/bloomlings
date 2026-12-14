"""The owner's Home mockup elements of 2026-12-14, cut and sized for the game.

Usage: python3 -I mock_home_2026_12_14.py <inputs> <out>
<inputs> holds one folder per picture as sent, each with in.png: 2 the blue disc, 3 the green pill with daisies, 4 the green
pill, 5 the purple pill, 6 the wooden pill, 9 the green menu tile, 10 the four heroes, 11-15 the menu icons (trophy, stall,
cottage, shirt, book), 19 and 20 the owner's sharper Play pill and wooden pill of the same day ("to improve the quality";
they replace 3 and 6). Alpha under 20 is cleared, each is cut to its alpha box and resized (the Play pill and the wooden pill kept at full size); the cream pill is the purple one
with its face turned cream and its rim warmed. Copy the outputs to Decor, Navigation (wood-bar-v2, green-tile-v1) and Icons.
"""
import sys, os
from PIL import Image
src_root, out_root = sys.argv[1], sys.argv[2]
os.makedirs(out_root, exist_ok=True)
def load(i):
    im = Image.open(os.path.join(src_root, str(i), 'in.png')).convert('RGBA')
    r,g,b,a = im.split()
    a = a.point(lambda v: 0 if v < 20 else v)
    im = Image.merge('RGBA',(r,g,b,a))
    return im.crop(a.getbbox())
def fitw(im, w):
    h = round(im.height * w / im.width); return im.resize((w, h), Image.LANCZOS)
def square(im, side, margin):
    s = max(im.width, im.height); s2 = round(s * (1 + 2*margin))
    c = Image.new('RGBA', (s2, s2), (0,0,0,0)); c.paste(im, ((s2-im.width)//2, (s2-im.height)//2), im)
    return c.resize((side, side), Image.LANCZOS)
def save(im, name):
    im.save(os.path.join(out_root, name), optimize=True); print(name, im.size)
save(square(load(2), 512, 0.0), 'bubble-disc.png')
save(load(19), 'ui9-play-flowers.png')  # full size since 2026-12-14: Play is drawn up to about 1000 px wide
save(fitw(load(4), 1024), 'ui9-pill-green.png')
purple = fitw(load(5), 1024)
save(purple, 'ui9-pill-purple.png')
# the cream label: the purple's face turned cream (its shading kept), its cream rim warmed to tan
px = purple.load(); cream = purple.copy(); cp = cream.load()
import colorsys
for y in range(purple.height):
    for x in range(purple.width):
        r,g,b,a = px[x,y]
        if a == 0: continue
        h,l,s = colorsys.rgb_to_hls(r/255,g/255,b/255)
        if s > 0.35 and 0.70 < h < 0.90 and l < 0.75:
            k = 1.0 + 0.45*(l - 0.45)
            cp[x,y] = (min(255,round(255*k)), min(255,round(243*k)), min(255,round(222*k)), a)
        else:
            cp[x,y] = (round(r*0.86), round(g*0.76), round(b*0.62), a)
save(cream, 'ui9-pill-cream.png')
save(load(20), 'ui9-pill-wood.png')  # full size since 2026-12-14: the menu's plate is drawn about 370 px high
save(fitw(load(9), 512), 'nav-tile-green.png')
save(fitw(load(10), 1024), 'home-heroes.png')
for i, name in [(12,'nav-shop.png'),(11,'nav-leaderboard.png'),(13,'nav-home.png'),(14,'nav-wardrobe.png'),(15,'nav-album.png')]:
    save(square(load(i), 512, 0.05), name)
