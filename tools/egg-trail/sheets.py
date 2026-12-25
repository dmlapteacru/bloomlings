"""Egg Trail's sheets for the game, from the rendered props and the map's trail: one sheet an egg (whole, its two shells, its top at rest and in
flight, chips), the golden egg's, the small things (nests, the bar's eggs, paws, light, blossoms, butterflies), the mill's sails, the logo and the
balloon; and the kit's EggTrailSheet.cs (their cells) and EggTrailData.cs (the prints, the crack's line, the mill's hub).

    python3 tools/egg-trail/sheets.py <props dir> <map out dir>

Units: the map's pixels. An egg is UNIT of them a model unit on the map, the golden one GOLD."""
import json, math, os, sys
import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage as nd
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(HERE, '..', 'artkit')]
from sheet import Sheet, kit, fit, fl, DECOR, KIT, sha
import eggs
from toy import PITCH
PROPS, MAP = sys.argv[1], sys.argv[2]; T = json.load(open(os.path.join(PROPS, 'shelf.json'))); UNIT, GOLD, EGG_PPU, NEST_PPU, GOLD_PPU, FLY_PPU, GOLDFLY_PPU = 88, 110, 124, 130, 260, 70, 130
pic = lambda n, part='': Image.open(os.path.join(PROPS, n + (part and '-' + part) + '.png')).convert('RGBA')


def paw(side, n=56, k=8):
    """A hare's hind foot pressed into sand, toes up: a long pad and four toe beans ahead of it, its shade under the upper left edge, light on the lower right."""
    q = n * k; m = Image.new('L', (q, q)); d = ImageDraw.Draw(m); e = lambda x, y, a, b: d.ellipse([(x - a) * k, (y - b) * k, (x + a) * k, (y + b) * k], fill=255)
    e(28, 36, 9.5, 13.5); e(28, 45, 7, 7); [e(28 + side * x, y, a, b) for x, y, a, b in ((-11, 20, 3.6, 5.2), (-4, 13.5, 4.0, 6.0), (4.5, 12.5, 4.1, 6.2), (12, 18, 3.6, 5.4))]
    a = nd.gaussian_filter(np.asarray(m).astype(np.float32) / 255, 1.5); up = np.clip(a - nd.shift(a, (1.9 * k, 1.5 * k), order=1), 0, 1); lit = np.clip(nd.shift(a, (1.5 * k, 1.2 * k), order=1) - a, 0, 1)
    dark = np.array([128, 78, 30]) / 255; deep = np.array([86, 48, 14]) / 255; light = np.array([255, 243, 205]) / 255; col = dark + (deep - dark) * np.clip(nd.gaussian_filter(up, 4) * 1.6, 0, 1)[..., None]; al = a * .80; A = al + lit * .85 * (1 - al); rgb = (col * al[..., None] + light * (lit * .85 * (1 - al))[..., None]) / np.maximum(A, 1e-4)[..., None]
    return fit(Image.fromarray((np.dstack([np.clip(rgb, 0, 1), A]) * 255).astype(np.uint8), 'RGBA'), 1 / k * 1.5)


def soft(n, col, power): y, x = np.mgrid[0:n, 0:n] + .5; r = np.hypot(x - n / 2, y - n / 2) / (n / 2); return Image.fromarray(np.dstack([np.full((n, n), c, np.uint8) for c in col] + [(np.clip(1 - r, 0, 1) ** power * 255).astype(np.uint8)]), 'RGBA')
def rays(n, count=12):
    y, x = np.mgrid[0:n, 0:n] + .5; r = np.hypot(x - n / 2, y - n / 2) / (n / 2); a = np.arctan2(y - n / 2, x - n / 2); k = np.clip(.5 + 2.2 * np.cos(a * count), 0, 1) * np.clip(1 - r, 0, 1) ** 1.05 * np.clip(r * 6, 0, 1); return Image.fromarray(np.dstack([np.full((n, n), c, np.uint8) for c in (255, 236, 150)] + [(k * 200).astype(np.uint8)]), 'RGBA')


def chip(im, cx, cy, turn, s=17):
    """A broken bit of a shell, cut out of its picture, its broken edges paper white."""
    k = 4; q = 2 * s + 6; p = [(q / 2 + s * r * math.cos(math.radians(turn + a)), q / 2 + s * r * math.sin(math.radians(turn + a))) for a, r in ((0, 1), (95, .8), (170, .95), (250, .7))]
    def mask(g): m = Image.new('L', (q * k, q * k)); ImageDraw.Draw(m).polygon([((q / 2 + (x - q / 2) * g) * k, (q / 2 + (y - q / 2) * g) * k) for x, y in p], fill=255); return m.resize((q, q), Image.LANCZOS)
    x, y = int(im.width * cx - q / 2), int(im.height * cy - q / 2); body = im.crop((x, y, x + q, y + q)); o = Image.new('RGBA', (q, q), (255, 248, 234, 255)); o.paste(body, (0, 0), mask(.78)); o.putalpha(mask(1.0)); return o


def together(parts, k):
    """Several props on one picture by their feet, at `k` of the size of their first; its own foot."""
    P = [(im, fx, fy, s, dx, dy) for im, (fx, fy), s, dx, dy in parts]; x0 = min(dx - fx * s for _, fx, fy, s, dx, dy in P); y0 = min(dy - fy * s for _, fx, fy, s, dx, dy in P); x1 = max(dx + (im.width - fx) * s for im, fx, fy, s, dx, dy in P); y1 = max(dy + (im.height - fy) * s for im, fx, fy, s, dx, dy in P); o = Image.new('RGBA', (math.ceil(x1 - x0) + 2, math.ceil(y1 - y0) + 2))
    for im, fx, fy, s, dx, dy in P: o.alpha_composite(fit(im, s), (round(dx - fx * s - x0), round(dy - fy * s - y0)))
    return fit(o, k), (-x0 * k, -y0 * k)


foot = lambda n: T[n]['foot']; sheets = []
for i in range(1, 10):
    e, s = f'egg-{i}', Sheet(f'eggtrail-egg-{i}', 720); im = pic(e); sheets.append(s); u = UNIT / EGG_PPU
    s.add('whole%d' % i, im, foot(e), u).add('low%d' % i, pic(e, 'low'), foot(e), u).add('front%d' % i, pic(e, 'front'), foot(e), u).add('rest%d' % i, pic(f'rest-{i}'), foot(f'rest-{i}'), u)
    for j in range(10): s.add(f'fly{i}-{j}', pic(f'fly-{i}', str(j)), foot(f'fly-{i}'), UNIT / FLY_PPU)
    for j, (x, y, t) in enumerate(((.36, .36, 20), (.62, .30, 80), (.50, .20, 150))): s.add(f'chip{i}-{j}', chip(im, x, y, t), None, u)
    s.write()
G = GOLD / GOLD_PPU; g = Sheet('eggtrail-gold', 1900); sheets.append(g)
for key, n, part in (('gold', 'gold', ''), ('gold-low', 'gold', 'low'), ('gold-front', 'gold', 'front'), ('gold-nest-back', 'gold-nest', 'back'), ('gold-nest-front', 'gold-nest', 'front'), ('wing-left', 'wing-left', ''), ('wing-right', 'wing-right', '')): g.add(key, pic(n, part), foot(n), G)
for j in range(10): g.add(f'gold-fly-{j}', pic('gold-fly', str(j)), foot('gold-fly'), GOLD / GOLDFLY_PPU)
g.write()
m = Sheet('eggtrail-small', 1024, gap=12); sheets.append(m); n1 = NEST_PPU / EGG_PPU
m.add('nest-back', pic('nest', 'back'), foot('nest'), UNIT / NEST_PPU).add('nest-front', pic('nest', 'front'), foot('nest'), UNIT / NEST_PPU).add('paw-left', paw(-1), None, 1 / 1.5).add('paw-right', paw(1), None, 1 / 1.5).add('glow', soft(128, (255, 244, 190), 1.7), None, 1).add('shade', soft(96, (58, 40, 24), 1.1).resize((96, 34)), None, 1).add('rays', rays(440), None, 1)
for i in range(1, 6): m.add(f'daisy-{i}', pic(f'daisy-{i}'), None, 1)
for b in ('butterfly', 'butterfly-b'):
    for part in ('left', 'right', 'body'): m.add(f'{b}-{part}', pic(b, part), foot(b), 1)
for i in range(1, 10): im, f = together([(pic('nest', 'back'), foot('nest'), 1, 0, 0), (pic(f'egg-{i}'), foot(f'egg-{i}'), n1, 0, 0), (pic('nest', 'front'), foot('nest'), 1, 0, 0)], .50); m.add(f'icon-{i}', im, (im.width / 2, im.height / 2), 1)
gold = [(pic('gold-nest', 'back'), foot('gold-nest'), 1, 0, 0), (pic('wing-left'), foot('wing-left'), 1, -.67 * GOLD_PPU, .05 * GOLD_PPU), (pic('wing-right'), foot('wing-right'), 1, .67 * GOLD_PPU, .05 * GOLD_PPU), (pic('gold'), foot('gold'), 1, 0, 0), (pic('gold-nest', 'front'), foot('gold-nest'), 1, 0, 0)]
im, f = together(gold, .26); m.add('icon-gold', im, (im.width / 2, im.height / 2), 1); im, f = together(gold, .52); m.add('gold-standing', im, f, G / .52); m.write()
for n, out in (('logo', 'eggtrail-logo'), ('balloon', 'eggtrail-balloon')): im = pic(n); p = os.path.join(DECOR, out + '.png'); im.save(p, optimize=True); print(out + '.png', im.size, os.path.getsize(p) // 1024, 'KB', sha(p))
mill = Sheet('eggtrail-sails', 640); sheets.append(mill); sails = pic('mill', 'sails'); hub = T['mill'].get('hub') or json.load(open(os.path.join(PROPS, 'hub.json'))); mill.add('sails', sails.crop(sails.getbbox()), (hub[0] - sails.getbbox()[0], hub[1] - sails.getbbox()[1]), 1); mill.write()

ten = range(10); nine = range(1, 10)
kit('EggTrailSheet', __file__, 'Where Egg Trail\'s pictures lie on their sheets (scale: the map\'s pixels).', sheets, [
    ('Whole', [f'whole{i}' for i in nine], 'Each stop\'s egg; its anchor the egg\'s middle, as of all its parts.'), ('Low', [f'low{i}' for i in nine], 'The shell under the crack, its inside showing.'), ('Front', [f'front{i}' for i in nine], 'That shell\'s near wall alone: what rises out of the egg is drawn between the two.'),
    ('Rest', [f'rest{i}' for i in nine], 'The top lying beside the nest, its mouth toward us; its anchor the point it turns about.'), ('Fly', [f'fly{i}-{j}' for i in nine for j in ten], 'The top in flight, ten moments of its turn an egg.'), ('Chips', [f'chip{i}-{j}' for i in nine for j in range(3)], 'Three bits of each shell.'), ('Icons', [f'icon-{i}' for i in nine] + ['icon-gold'], 'The eggs in their nests as the bar shows them.'),
    ('NestBack', 'nest-back'), ('NestFront', 'nest-front'), ('Paws', ['paw-left', 'paw-right'], 'A hare\'s foot in the sand, toes up.'), ('Glow', 'glow'), ('Shade', 'shade', 'The soft shade a nest casts on its stone.'), ('Rays', 'rays'), ('Blossoms', [f'daisy-{i}' for i in range(1, 6)]), ('Butterflies', [f'{b}-{q}' for b in ('butterfly', 'butterfly-b') for q in ('left', 'right', 'body')], 'Two butterflies: left wing, right wing, body.'),
    ('GoldStanding', 'gold-standing', 'The golden egg whole in its nest, as it stands on the map.'), ('Gold', 'gold'), ('GoldLow', 'gold-low'), ('GoldFront', 'gold-front'), ('GoldNestBack', 'gold-nest-back'), ('GoldNestFront', 'gold-nest-front'), ('Wings', ['wing-left', 'wing-right']), ('GoldFly', [f'gold-fly-{j}' for j in ten]), ('Sails', 'sails', 'The mill\'s sails, its anchor their hub.')])

th = np.linspace(-math.pi / 2, math.pi / 2, 61); z = eggs.crack(th, 3); a = math.radians(PITCH); line = np.stack([eggs.girth(z) * np.sin(th), z * math.cos(a) - eggs.girth(z) * np.cos(th) * math.sin(a)], -1)
P = json.load(open(os.path.join(MAP, 'trail.json')))['prints']; layout = __import__('layout'); mx, mu = next((x, u) for n, x, u, k, f in layout.THINGS if n == 'mill')
rows = lambda v, n: '\n'.join('                ' + ', '.join(fl(x) for x in v[i:i + n]) + ',' for i in range(0, len(v), n))
o = ['namespace Bloomlings.Client.UI.Design', '{', '    /// <summary>Egg Trail\'s map as data: its stops, the prints along its trail, an egg\'s crack, the mill. Written by <c>tools/egg-trail/sheets.py</c>; do not edit by hand.</summary>', '    public static class EggTrailData', '    {',
     '        /// <summary>An egg\'s size on the map and the golden one\'s: the map\'s pixels a unit (an egg is two units high, its middle at 0).</summary>', f'        public const float Unit = {UNIT}f, GoldUnit = {GOLD}f;', '', '        /// <summary>Where each egg\'s nest stands: the middle of its landing\'s top, x and height from the map\'s foot.</summary>', '        public static readonly float[] Stops =', '        {', rows([float(v) for s in layout.STOPS for v in s], 8), '        };', '',
     '        /// <summary>The mill\'s hub on the map: x and height.</summary>', f'        public const float MillX = {fl(mx - foot("mill")[0] + hub[0])}, MillUp = {fl(mu + foot("mill")[1] - hub[1])};', '', '        /// <summary>The crack over an egg\'s near side from left to right: x and height in the egg\'s units.</summary>', '        public static readonly float[] Crack =', '        {', '\n'.join('            ' + ', '.join(f'{v:.3f}f' for v in line[i:i + 5].ravel()) + ',' for i in range(0, len(line), 5)), '        };', '',
     '        /// <summary>The prints of each stretch, the way a walker goes up the trail: x, height, turn (degrees clockwise, toes ahead) and foot (-1 left, 1 right).</summary>', '        public static readonly float[][] Prints =', '        {'] + [line_ for s in P for line_ in ('            new float[]', '            {', rows([v for q in s for v in q], 12), '            },')] + ['        };', '    }', '}', '']
open(os.path.join(KIT, 'EggTrailData.cs'), 'w', encoding='utf-8', newline='\n').write('\n'.join(o))

from records import records
records('egg-trail', "Egg Trail's map page (Easter, 2026-12-25)", "The owner's word of 2026-12-25 (\"assemble it on your map, but the eggs must look better, more game-like, with cartoon textures\"): a page like Heart Week's for Easter, every\npicture made for it in this repo. Each thing is a small model (`tools/egg-trail/props_*.py`) painted by `tools/artkit/toy.py`; `map.py` lays them on a painted meadow, `sheets.py`\npacks the moving ones. No outside picture, model or texture is used; the scripts are the masters.", 'tools/egg-trail', [
    *[(f'eggtrail-map-{i + 1}.jpg', f'Egg Trail: the map, tile {i + 1} of 4 from its top ({t})') for i, t in enumerate(('the stage of the golden egg, the hills and the sky', 'cottages, a brook with its bridge, blossoming trees', 'the mill, the hen-house, the flowered arch', "the trail's start, the basket and the sign"))],
    *[(f'eggtrail-egg-{i}.png', f'Egg Trail: egg {i} of 9: whole, its shell open, its top beside the nest and in ten moments of its flight, three chips') for i in nine],
    ('eggtrail-gold.png', "Egg Trail: the golden egg with its crown, wings and nest, whole and open, its top's flight"),
    ('eggtrail-small.png', "Egg Trail: the nests, the bar's eggs, a hare's paw prints, blossoms, two butterflies, a light, its rays and a soft shade"),
    ('eggtrail-sails.png', "Egg Trail: the mill's sails, which turn on the map"), ('eggtrail-balloon.png', 'Egg Trail: a painted egg as a hot-air balloon'), ('eggtrail-logo.png', 'Egg Trail: the title in toy letters with an egg')])
