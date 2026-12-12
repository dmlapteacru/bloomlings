# The four base stills (2026-12-11): each raw render (render-hero-still.mjs, scale 5) cropped to its figure and
# placed at the Sprig pilot's scale: Sprig 1000 px tall in 1080x1920 (feet on y 1535), 859 px in 1440x1440 (feet on
# y 1209), the others at the same scale, so their sizes compare as in the game. Solid key colour: blue, green for
# Drop (blue water hero).  python3 -I compose.py <raw dir> <out dir>
import sys
from PIL import Image
raw, out = sys.argv[1], sys.argv[2]
BG = {'sprig': ('blue', (0, 71, 187)), 'bloom': ('blue', (0, 71, 187)),
      'twig': ('blue', (0, 71, 187)), 'drop': ('green', (0, 177, 64))}
SPRIG_H = None
def crop(h):
    im = Image.open(f'{raw}/{h}-raw.png').convert('RGBA')
    return im.crop(im.split()[3].getbbox())
cuts = {h: crop(h) for h in BG}
SPRIG_H = cuts['sprig'].height
def place(cut, size, height, feet, bg):
    k = height / SPRIG_H
    w, hh = round(cut.width * k), round(cut.height * k)
    fig = cut.convert('RGBa').resize((w, hh), Image.LANCZOS).convert('RGBA')
    canvas = Image.new('RGBA', size, bg + (255,))
    canvas.alpha_composite(fig, ((size[0] - w) // 2, feet - hh))
    return canvas.convert('RGB')
for h, (name, bg) in BG.items():
    cuts[h].save(f'{out}/{h}-cutout-transparent.png', optimize=True)
    place(cuts[h], (1080, 1920), 1000, 1535, bg).save(f'{out}/{h}-9x16-{name}.png', optimize=True)
    place(cuts[h], (1440, 1440), 859, 1209, bg).save(f'{out}/{h}-1x1-{name}.png', optimize=True)
    print(h, cuts[h].size, name)
