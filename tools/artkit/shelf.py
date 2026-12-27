"""The shelf: renders a module's toys one by one, checks each, and lays them out for a look.

A module of props (tools/<feature>/props_*.py) has a table

    PROPS = {'barrow': dict(build=barrow, ppu=110), ...}

`build()` makes the toy standing on the ground z = 0 about the origin (x right, y away, z up); `ppu` is the pixels a unit. The picture is framed
by what was built, so nothing can be cut off (older tables' `size` and `at` are ignored). `line` is the outline's width (0: none), `contrast` and `glint`
the light's, `loose=True` lets pieces lie apart. A prop with moving parts gives `parts={'': build, 'sails': build_sails}` instead:
each part is rendered through the same camera, so they lie on one another exactly (<name>.png, <name>-sails.png; the air is cut off on the sheet).
`marks={'hub': (x, y, z)}` writes where those points of the model are in the picture (what a moving part turns about) into `shelf.json`.

    <blender python> tools/artkit/shelf.py <module.py> <out dir> [name ...] [--draft]      render: all of the table without names (never the mirrored ones), or
        name            a prop with all its parts, each told as it is done
        name:9,18       only these parts of it, in the frame it was last rendered in ('name:' is the part without a name)
        name@m          facing the other way, lit from the left all the same; a map says which it asks for (`map.py --names`)
    python3 tools/artkit/shelf.py --repaint <module.py> <out dir> [name ...]      paint again what a module with `LOOK = 'gouache'` rendered (its passes lie in <out>/passes): no Blender
    python3 tools/artkit/shelf.py --look <out dir> [sheet.png] [name ...] [--ground '#B9CDF2']      lay them out, every part in its own place: on the ground (grass by default), on magenta, at a third

Checks (it stops with what is wrong): nothing touches the picture's edge (a cut thing), nothing floats apart from the thing unless the prop says
`loose=True`, the picture is not empty. `last.png` is the picture it last looked at, whole, to see what was wrong. `shelf.json` keeps each picture's size, its
foot (where (0, 0, 0) is in it, in pixels), its frame and whether it, or a part of it, is only a draft."""
import hashlib, importlib.util, json, math, os, re, sys
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)


def check(a, name, loose=False):
    import numpy as np
    from scipy import ndimage as nd
    al = a[..., 3]; bad = []
    if al.max() < .5: bad.append('empty')
    edge = max(al[0].max(), al[-1].max(), al[:, 0].max(), al[:, -1].max())
    if edge > .02: bad.append(f'cut off by the picture\'s edge (alpha {edge:.2f}): enlarge size or move at')
    if not loose:
        lab, n = nd.label(al > .4); sz = nd.sum(al > .4, lab, range(1, n + 1)) if n else []
        if n > 1 and sorted(sz)[-2] > 40: bad.append(f'{n} separate pieces (sizes {sorted(map(int, sz))[-4:]}): something floats; join it or say loose=True')
    if bad: raise SystemExit(f'{name}: ' + '; '.join(bad))


def turned(build):
    """The same thing facing the other way: its forms mirrored before they are lit, so the light still comes from the upper left (`name@m`)."""
    def made():
        import bpy, mathutils
        build(); bpy.context.view_layer.update(); m = mathutils.Matrix.Scale(-1, 4, (1, 0, 0))
        for o in bpy.context.scene.objects:
            if o.type == 'MESH': o.matrix_world = m @ o.matrix_world
    return made


def keep(out, full, q):
    """The passes of a picture put away in `<out>/passes`, so that it can be painted again without Blender (`--repaint`)."""
    import numpy as np
    d = os.path.join(out, 'passes'); os.makedirs(d, exist_ok=True); np.savez_compressed(os.path.join(d, full + '.npz'), **{k: v.astype(np.float16) for k, v in q.items()}); return q


def coat(mod, p, toy, q, full):
    """The passes painted in the look its module asks for (`LOOK = 'gouache'`), else as a toy."""
    if getattr(mod, 'LOOK', 'toy') == 'toy': return toy.paint(q, p.get('line', 2.2), p.get('contrast', 1.0), p.get('glint', 1.0))
    import gouache
    return gouache.paint(q, ppu=p['ppu'], **p.get('gouache', {}))


def repaint(argv):
    """Pictures painted again from the passes the last run put away: a change of the painter needs no Blender."""
    import numpy as np, toy
    mod = load(argv[0]); out = argv[1]; f = os.path.join(out, 'shelf.json'); table = json.load(open(f)); names = argv[2:] or [n for n in table if n.split('@')[0] in mod.PROPS]
    for n in names:
        p, e = mod.PROPS[n.split('@')[0]], table[n]; _, _, _, _, x0, y0, x1, y1 = e['frame']
        for part in e['parts']:
            full = n + (part and '-' + part); q = dict(np.load(os.path.join(out, 'passes', full + '.npz'))); a = coat(mod, p, toy, {k: v.astype(np.float64) for k, v in q.items()}, full); path = os.path.join(out, full + '.png'); toy.save(a[y0:y1, x0:x1], path); e['sha256'][part] = hashlib.sha256(open(path, 'rb').read()).hexdigest()
        with open(f + '.lock', 'w') as lk:
            import fcntl
            fcntl.flock(lk, fcntl.LOCK_EX); now = json.load(open(f)); now[n] = e; json.dump(now, open(f, 'w'), indent=1, sort_keys=True)
        print(n, flush=True)


def load(path):
    sys.path.insert(0, os.path.dirname(os.path.abspath(path))); spec = importlib.util.spec_from_file_location('props', path); mod = importlib.util.module_from_spec(spec); spec.loader.exec_module(mod); return mod


def frame(toy, parts, ppu):
    """The picture that holds every part: its size in pixels and its middle in units (x, z). Builds them all."""
    b = [9e9, -9e9, 9e9, -9e9]
    for build in parts.values(): toy.stage(64, 64, 1); build(); q = toy.bounds(); b = [min(b[0], q[0]), max(b[1], q[1]), min(b[2], q[2]), max(b[3], q[3])]
    pad = 14 / ppu; w, h = (2 * math.ceil((b[k + 1] - b[k] + 2 * pad) * ppu / 2) for k in (0, 2)); return w, h, float((b[0] + b[1]) / 2), float((b[2] + b[3]) / 2 / math.cos(math.radians(toy.PITCH)))


def main(argv):
    if argv[0] == '--look': return look(argv[1:])
    if argv[0] == '--repaint': return repaint(argv[1:])
    draft = '--draft' in argv; argv = [a for a in argv if a != '--draft']
    if draft: os.environ['TOY_DRAFT'] = '1'
    import fcntl, numpy as np, toy, time
    mod = load(argv[0])
    out = argv[1]; os.makedirs(out, exist_ok=True); names = argv[2:] or list(mod.PROPS); f = os.path.join(out, 'shelf.json')
    lost = [n for n in names if re.split('[@:]', n)[0] not in mod.PROPS]
    if lost: raise SystemExit(f'{argv[0]} has no {", ".join(lost)}; it has {", ".join(mod.PROPS)}')
    for ask in names:
        t0 = time.time(); n, _, some = ask.partition(':'); p = mod.PROPS[n.split('@')[0]]; ppu = p['ppu']; parts = p.get('parts') or {'': p['build']}; a = math.radians(toy.PITCH); old = (json.load(open(f)) if os.path.exists(f) else {}).get(n, {}) if ':' in ask else {}
        if old and ('frame' not in old or old['ppu'] != ppu): print(f'{n}: framed anew, so its other parts must be rendered again too', flush=True); old = {}
        if n.endswith('@m'): parts = {k: turned(b) for k, b in parts.items()}
        want = some.split(',') if ':' in ask else list(parts); pics = {}; sha, rough = {k: v for k, v in old.get('sha256', {}).items() if k in parts}, set(old.get('draft', [])) & set(parts)
        if set(want) - set(parts): raise SystemExit(f'{n} has no part {", ".join(set(want) - set(parts))}; it has {", ".join(k or "(none)" for k in parts)}')
        if old: w, h, cx, cz, x0, y0, x1, y1 = old['frame']
        else: (w, h, cx, cz), x0 = frame(toy, parts, ppu), None
        for part in want:
            t = time.time(); full = n + (part and '-' + part); toy.stage(w, h, ppu, cx, cz, samples=p.get('samples', 20)); parts[part](); pics[part] = coat(mod, p, toy, keep(out, full, toy.passes(facing=True)), full) if hasattr(mod, 'LOOK') else toy.render(line=p.get('line', 2.2), contrast=p.get('contrast', 1.0), glint=p.get('glint', 1.0)); toy.save(pics[part], os.path.join(out, 'last.png')); check(pics[part], full, p.get('loose', len(parts) > 1))
            if len(parts) > 1: print(f'  {full}: {time.time() - t:.0f} s', flush=True)
        al = np.maximum.reduce([q[..., 3] for q in pics.values()]) > .004; ys, xs = np.where(al.any(1))[0], np.where(al.any(0))[0]; b = [max(int(xs[0]) - 2, 0), max(int(ys[0]) - 2, 0), min(int(xs[-1]) + 3, w), min(int(ys[-1]) + 3, h)]
        if x0 is None: x0, y0, x1, y1 = b if len(want) == len(parts) else (0, 0, w, h); sha, rough = {}, set()
        elif b[0] + 2 < x0 or b[1] + 2 < y0 or b[2] - 2 > x1 or b[3] - 2 > y1: raise SystemExit(f'{ask}: it has outgrown the frame of the last run; render {n} whole again')
        foot = [round(float(w / 2 - cx * ppu - x0), 1), round(float(h / 2 + cz * math.cos(a) * ppu - y0), 1)]
        for part, q in pics.items(): path = os.path.join(out, n + (part and '-' + part) + '.png'); toy.save(q[y0:y1, x0:x1], path); sha[part] = hashlib.sha256(open(path, 'rb').read()).hexdigest()
        rough = sorted((rough | set(want)) if draft else (rough - set(want))); marks = {k: [round(foot[0] + ppu * m[0] * (-1 if n.endswith('@m') else 1), 1), round(foot[1] - ppu * (m[2] * math.cos(a) + m[1] * math.sin(a)), 1)] for k, m in p.get('marks', {}).items()}
        with open(f + '.lock', 'w') as lk:
            fcntl.flock(lk, fcntl.LOCK_EX); table = json.load(open(f)) if os.path.exists(f) else {}; table[n] = dict(size=[x1 - x0, y1 - y0], foot=foot, parts=[k for k in parts if k in sha], sha256=sha, ppu=ppu, frame=[w, h, cx, cz, x0, y0, x1, y1], **marks, **({'draft': rough} if rough else {})); json.dump(table, open(f, 'w'), indent=1, sort_keys=True)
        print(f'{ask}: {x1 - x0} x {y1 - y0}, foot {foot}, {time.time() - t0:.0f} s', flush=True)


def look(argv):
    from PIL import Image, ImageColor, ImageDraw
    ground = '#8CC83E'
    if '--ground' in argv: i = argv.index('--ground'); ground = argv[i + 1]; argv = argv[:i] + argv[i + 2:]
    folder = argv[0]; sheet = next((a for a in argv[1:] if a.endswith(('.png', '.jpg'))), os.path.join(folder, 'look.png')); names = [a for a in argv[1:] if a != sheet]; table = json.load(open(os.path.join(folder, 'shelf.json'))); W, x, y, row, cells = 1800, 8, 8, 0, []
    order = lambda s: [int(q) if q.isdigit() else q for q in re.split(r'(\d+)', s)]
    for full in (n + (part and '-' + part) for n in sorted(names or table, key=order) for part in sorted(table[n]['parts'], key=order)):
        i = Image.open(os.path.join(folder, full + '.png')).convert('RGBA'); i = i.crop(i.getchannel('A').getbbox())
        if x + i.width > W - 8: x, y, row = 8, y + row + 22, 0
        cells.append((full, i, x, y)); x += i.width + 12; row = max(row, i.height)
    W = max([W] + [x + i.width + 8 for _, i, x, _ in cells]); H = y + row + 22; o = Image.new('RGBA', (W, 2 * H + H // 3 + 30), ImageColor.getrgb(ground) + (255,)); o.paste((255, 0, 255, 255), (0, H, W, 2 * H)); d = ImageDraw.Draw(o)
    for full, i, x, y in cells: o.alpha_composite(i, (x, y)); o.alpha_composite(i, (x, H + y)); s = i.resize((max(1, i.width // 3), max(1, i.height // 3)), Image.LANCZOS); o.alpha_composite(s, (x // 3, 2 * H + 10 + y // 3)); d.text((x, y + i.height + 4), full, fill=(20, 20, 20, 255))
    o.convert('RGB').save(sheet); print(sheet, o.size)


if __name__ == '__main__': main(sys.argv[1:])
