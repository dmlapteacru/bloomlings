#!/usr/bin/env python3
"""The boards of placed round levels as a sheet, with their wells, buds, shutters and keys outlined: the look after a wave is
built that the builder cannot take itself (it does not know where a hero's face is; owner-notes.md, 2026-12-27).

    python3 tools/rounds/boards.py <out.png> 351-400 [--all]      the levels with a well, a bud, shutters or a key (--all: every level)
    python3 tools/rounds/boards.py <out.png> 358 380              these levels
    python3 tools/rounds/boards.py <out.png> P0937                the banked candidates of a picture with such an object

Under each board the picture's cells of its objects as x0,y0,x1,y1 (y from the top), the form `levels.mjs build --face` takes.
Needs Pillow.
"""
import json, os, subprocess, sys
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
KINDS = (('wells', 'колодец', '#2050c0'), ('buds', 'бутон', '#c000ff'), ('shutters', 'створки', '#603000'))
MARKED = [k for k, _, _ in KINDS] + ['latches']


def palette():
    js = 'const p=require(process.argv[1]);process.stdout.write(JSON.stringify(typeof p.palette==="function"?p.palette():p.palette))'
    raw = json.loads(subprocess.check_output(['node', '-e', js, os.path.join(ROOT, 'tools/rounds/engine/palette.cjs')]))
    def first(v):
        if isinstance(v, str):
            return v if v.startswith('#') else None
        return next((x for x in (v.values() if isinstance(v, dict) else v or []) if isinstance(x, str) and x.startswith('#')), None)
    return {k: first(v) or '#dddddd' for k, v in raw.items()}


def load(name):
    with open(os.path.join(ROOT, 'content/rounds', name)) as f:
        return json.load(f)


def boards(args, everything):
    for a in args:
        if a.startswith('P'):
            for c in load(f'bank/{a}.json')['candidates']:
                if any(c['level'].get(k) for k in MARKED):
                    yield c['id'], c['level'], c
            continue
        lo, _, hi = a.lstrip('L').partition('-')
        for n in range(int(lo), int(hi or lo) + 1):
            try:
                d = load(f'levels/L{n:04d}.json')
            except FileNotFoundError:
                continue
            if everything or hi == '' or any(d['definition'].get(k) for k in MARKED):
                yield f'L{n}', d['definition'], d


def tile(name, level, card, colours, font):
    w, h = level['w'], level['h']
    s = max(6, 440 // max(w, h))
    im = Image.new('RGB', (w * s, h * s), '#efe9dc')
    dr = ImageDraw.Draw(im)
    for y, row in enumerate(level['rowsBottomFirst']):
        for x, ch in enumerate(row):
            if ch not in '. ':
                dr.rectangle([x * s, (h - 1 - y) * s, x * s + s - 1, (h - y) * s - 1], fill=colours.get(ch, '#777777'))
    notes = []
    for key, word, colour in KINDS:
        for o in level.get(key) or []:
            xs, ys = [c % w for c in o['cells']], [h - 1 - c // w for c in o['cells']]
            dr.rectangle([min(xs) * s, min(ys) * s, (max(xs) + 1) * s - 1, (max(ys) + 1) * s - 1], outline=colour, width=3)
            notes.append(f"{word} {o['count']}: {min(xs) - 2},{min(ys) - 2},{max(xs) - 2},{max(ys) - 2}")
    for o in level.get('latches') or []:
        x, y = o['key'] % w, h - 1 - o['key'] // w
        dr.ellipse([x * s - s, y * s - s, x * s + 2 * s, y * s + 2 * s], outline='#ff00ff', width=3)
        notes.append(f'ключ {x - 2},{y - 2}')
    im.thumbnail((450, 450))
    t = Image.new('RGB', (460, 500), 'white')
    t.paste(im, (5, 22))
    dt = ImageDraw.Draw(t)
    dt.text((6, 2), f"{name} {card['cls']} {card['recipe']} {round(100 * card['random']['share'])}%", fill='black', font=font)
    dt.text((6, 476), '; '.join(notes), fill='black', font=font)
    return t


def main():
    everything = '--all' in sys.argv
    args = [a for a in sys.argv[1:] if a != '--all']
    if len(args) < 2:
        sys.exit(__doc__)
    font = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 14)
    colours = palette()
    tiles = [tile(*b, colours, font) for b in boards(args[1:], everything)]
    if not tiles:
        sys.exit('no such level')
    cols = min(5, len(tiles))
    sheet = Image.new('RGB', (460 * cols, 500 * -(-len(tiles) // cols)), 'white')
    for i, t in enumerate(tiles):
        sheet.paste(t, (460 * (i % cols), 500 * (i // cols)))
    sheet.save(args[0])
    print(f'{args[0]}: {len(tiles)} boards')


main()
