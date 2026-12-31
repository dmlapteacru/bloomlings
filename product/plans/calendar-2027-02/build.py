"""The owner's calendar of 2027-02 (calendar.json): holds it to its rules, counts what stands on Home each day, and makes the page (one file, for a browser).

The page goes to content/work/calendar/page.html (gitignored).

    python3 product/plans/calendar-2027-02/build.py
"""
import base64, collections, datetime as dt, glob, io, json, os
from PIL import Image
HERE = os.path.dirname(os.path.abspath(__file__)); REPO = os.path.normpath(os.path.join(HERE, '..', '..', '..')); ART = os.path.join(REPO, 'client/Assets/Bloomlings/Art')
c = json.load(open(os.path.join(HERE, 'calendar.json'), encoding='utf-8')); D = dt.date.fromisoformat; ONE = dt.timedelta(1)
first, last = D(c['from']), D(c['to']); days = [first + ONE * i for i in range((last - first).days + 1)]
runs = [('event', k, D(a), D(b)) for k, a, b in c['events']] + [('mini', k, D(a), D(a) + ONE * (c['miniDays'] - 1)) for k, a in c['minis']] + [('challenge', k, D(a), D(a) + ONE * (c['miniDays'] - 1)) for k, a in c['challenges']] + [('race', k, D(a), D(a) + ONE * (n - 1)) for k, a, n in c['races']]
on = lambda kind, d: [r for r in runs if r[0] == kind and r[2] <= d <= r[3]]
bad = []
def rule(ok, text): bad.append(text) if not ok else None
assert first.weekday() == 0 and last.weekday() == 6
for d in days:
    rule(len(on('mini', d)) <= 1, f'{d}: two mini-games'); rule(len(on('race', d)) <= 1, f'{d}: two races'); rule(len(on('challenge', d)) <= 1, f'{d}: two challenges'); rule(len(on('event', d)) <= 2, f'{d}: three events')
    rule(len([1 for k in on('mini', d) if k[1] == 'garden']) + len([1 for k in on('event', d) if k[1] == 'earthday']) < 2, f'{d}: the garden and Earth Day, both with shovels')
    starts = [r for r in runs if r[2] == d and r[0] in ('event', 'mini')]; rule(len(starts) <= 1, f'{d}: {len(starts)} new things at once')
    if d.weekday() == 0: rule(not on('mini', d) and not on('race', d) and not on('challenge', d), f'{d}: a Monday is for rest')
for k in {r[1] for r in runs if r[0] == 'mini'}:
    at = sorted(r[2] for r in runs if r[1] == k and r[0] == 'mini'); rule(all((b - a).days >= 14 for a, b in zip(at, at[1:])), f'{k} comes back within two weeks: {[(b - a).days for a, b in zip(at, at[1:])]}')
ch = [r for r in runs if r[0] == 'challenge']; rule(all(a[1] != b[1] for a, b in zip(ch, ch[1:])), 'the two challenges do not take turns')
for _, k, a, b in ch: rule(any(r[0] in ('mini', 'event') and r[2] <= a and r[3] >= b for r in runs), f'{k} of {a}: no mini-game or event stays as long as it, so its challenges could not be finished')
passes = [(p, D(p['from']), D(p['to'])) for p in c['passes']]; sales = [(o, D(o['from']), D(o['to'])) for o in c['sales']]
for d in days: rule(sum(a <= d <= b for _, a, b in passes) <= 1, f'{d}: two passes'); rule(sum(a <= d <= b for _, a, b in sales) <= 2, f'{d}: three sales'); rule(sum(a == d for _, a, b in sales) <= 1, f'{d}: two sales open')
known = {k[0] for k in c['skins']} | {k[0] for k in c['animations']}; rule(all(i in known for o, _, _ in sales for i in o.get('items', [])), 'a sale of something unknown')
def home(d):
    out = [('event', r[1]) for r in on('event', d)] + [('mini', r[1]) for r in on('mini', d)] + [('challenge', r[1]) for r in on('challenge', d)] + [('race', r[1]) for r in on('race', d)] + [('pass', p['name']) for p, a, b in passes if a <= d <= b] + [('sale', o['name']) for o, a, b in sales if a <= d <= b]
    return out + [('always', a['key']) for a in c['always']]
count = [len(home(d)) for d in days]
for d, n in zip(days, count): rule(n <= c['cap'], f'{d}: {n} bubbles')
if bad: raise SystemExit('\n'.join(bad))
tally = collections.Counter(count); print('bubbles a day:', dict(sorted(tally.items())), 'mean %.1f' % (sum(count) / len(count)))
launches = collections.Counter(r[1] for r in runs); print('launches:', dict(launches)); print('days with a mini-game', sum(1 for d in days if on('mini', d)), 'a race', sum(1 for d in days if on('race', d)), 'an event', sum(1 for d in days if on('event', d)), 'none of them', sum(1 for d in days if not on('mini', d) and not on('race', d) and not on('event', d)), 'of', len(days))
sold = {k: sum((b - a).days + 1 for o, a, b in sales if o['kind'] == k) for k in ('skin', 'anim', 'set')}; print('sale windows:', dict(collections.Counter(o['kind'] for o, _, _ in sales)), 'days:', sold, 'days without a sale', sum(1 for d in days if not any(a <= d <= b for _, a, b in sales)))
def uri(path, size, fmt='WEBP', q=80):
    im = Image.open(path); im = im.convert('RGBA' if fmt == 'WEBP' and im.mode != 'RGB' else 'RGB'); im.thumbnail(size, Image.LANCZOS); b = io.BytesIO(); im.save(b, fmt, quality=q); return f'data:image/{fmt.lower()};base64,' + base64.b64encode(b.getvalue()).decode()
decor = os.path.join(ART, 'Decor/Resources/Decor/'); pics = {}
for k in {g['pic'] for g in list(c['games'].values()) + c['always'] + c['sales'] if g.get('pic')} | {'bubble-bloompass'}: pics[k] = uri(f'{decor}{k}.png', (150, 150))
for k in c['skins']: pics[k[0]] = uri(sorted(glob.glob(os.path.join(REPO, f'playtest/herovideo/team-{k[0]}-0*.webp')))[0], (170, 190))
for k in c['animations']: pics[k[0]] = uri(os.path.join(HERE, 'animations', k[0] + '.jpg'), (210, 130), 'JPEG', 82)
for k in ('luckycatch', 'movienight'): pics['screen-' + k] = uri(os.path.join(HERE, 'screens', k + '.jpg'), (330, 720), 'JPEG', 80)
for _, l in c['avatars']:
    for k in l: pics[k] = uri(os.path.join(ART, 'Avatars/Resources/Avatars', k + '.jpg'), (120, 120), 'JPEG', 80)
for _, l in c['frames']:
    for k in l: pics['frame-' + k] = uri(f'{decor}frame-{k}.png', (130, 130))
pics |= {'disc': uri(decor + 'bubble-disc.png', (150, 150)), 'heroes': uri(decor + 'home-heroes.png', (520, 520)), 'life': uri(decor + 'life-heart.png', (60, 60)), 'coin': uri(os.path.join(ART, 'Icons/Resources/Icons/currency-coin.png'), (60, 60)), 'garden': uri(os.path.join(ART, 'Backgrounds/Resources/Backgrounds/home-garden.jpg'), (620, 1100), 'JPEG', 74)}
page = open(os.path.join(HERE, 'template.html'), encoding='utf-8').read(); assert page.count('/*DATA*/') == 1 and page.count('/*PICS*/') == 1
page = page.replace('/*DATA*/', json.dumps(c, ensure_ascii=False)).replace('/*PICS*/', json.dumps(pics)); out = os.path.join(REPO, 'content/work/calendar'); os.makedirs(out, exist_ok=True); open(os.path.join(out, 'page.html'), 'w', encoding='utf-8').write(page); print(f'{out}/page.html {len(page) // 1024} KB')
