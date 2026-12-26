"""The 64 pictures of the summer levels as small cards, and the two closed chests cut to their pixels, for mock.html:  python3 cards.py <work>"""
import json, os, sys
from PIL import Image, ImageDraw
R = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..'); B = os.path.join(R, 'content/events/summer-fest'); S = sys.argv[1]
for q in ('cards', 'web'): os.makedirs(os.path.join(S, q), exist_ok=True)
pal, large = (json.load(open(f'{B}/palette-{n}.json')) for n in ('clean', 'large'))
for l in json.load(open(f'{B}/series.json'))['levels']:
    p = l['picture']; d = json.load(open(f'{B}/game/pictures/{p}.json')); c = {**large.get(p, {}), **pal.get(p, {})}; k = max(3, 360 // max(d['w'], d['h'])); im = Image.new('RGBA', (d['w'] * k, d['h'] * k)); dr = ImageDraw.Draw(im)
    for y, r in enumerate(d['rows']):
        for x, ch in enumerate(r):
            if ch not in c: continue
            t = tuple(int(c[ch][i:i + 2], 16) for i in (1, 3, 5)); dr.rectangle([x * k, y * k, x * k + k - 1, y * k + k - 1], fill=t)
            if k > 5: dr.rectangle([x * k, y * k + k - 2, x * k + k - 1, y * k + k - 1], fill=tuple(int(v * .82) for v in t)); dr.rectangle([x * k, y * k, x * k + k - 1, y * k], fill=tuple(min(255, int(v + (255 - v) * .28)) for v in t))
    im.save(f'{S}/cards/{p}.png')
for n, f in (('medium', 'chest'), ('grand', 'chestr')): i = Image.open(f'{R}/client/Assets/Bloomlings/Art/Decor/Resources/Decor/treasure-chest-{n}-closed.png').convert('RGBA'); i.crop(i.getchannel('A').getbbox()).save(f'{S}/web/{f}.png')
