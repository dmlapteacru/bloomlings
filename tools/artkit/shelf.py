"""The shelf: renders a module's toys one by one, checks each, and lays them out for a look.

A module of props (tools/<feature>/props_*.py) has a table

    PROPS = {'barrow': dict(build=barrow, ppu=110), ...}

`build()` makes the toy standing on the ground z = 0 about the origin (x right, y away, z up); `ppu` is the pixels a unit. The picture is framed
by what was built, so nothing can be cut off (older tables' `size` and `at` are ignored). `line` is the outline's width, `loose=True` lets pieces
lie apart. A prop with moving parts gives `parts={'': build, 'sails': build_sails}` instead:
each part is rendered through the same camera, so they lie on one another exactly (<name>.png, <name>-sails.png; never trimmed apart).
`marks={'hub': (x, y, z)}` writes where those points of the model are in the picture (what a moving part turns about) into `shelf.json`.

    <blender python> tools/artkit/shelf.py <module.py> <out dir> [name ...] [--draft]      render (all by default; name@m: facing the other way)
    python3 tools/artkit/shelf.py --look <out dir> [sheet.png]                              lay them out: on grass, on magenta, at a third

Checks (it stops with what is wrong): nothing touches the picture's edge (a cut thing), nothing floats apart from the thing unless the prop says
`loose=True`, the picture is not empty. `last.png` is the picture it last looked at, whole, to see what was wrong. `shelf.json` keeps each picture's size and its foot: where (0, 0, 0) is in it, in pixels."""
import hashlib, importlib.util, json, math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)


def shade(alpha, lean=.34, squash=.26, soft=.022, dark=.34, foot=None):
    """The shadow a standing thing casts on the ground toward the lower right, from its own outline (h x w alpha 0-1): the same size, 0-1."""
    import numpy as np
    from scipy import ndimage as nd
    h, w = alpha.shape; fy = h - 1 if foot is None else foot; y, x = np.mgrid[0:h, 0:w].astype(float); up = (fy - y) / squash
    src_y = fy - np.abs(up) * np.where(y > fy, 1, .55); src_x = x - np.abs(up) * lean * np.where(y > fy, 1, 0) - np.where(y > fy, 0, up * lean * .2)
    a = nd.map_coordinates(alpha, [src_y, src_x], order=1, cval=0); a = np.maximum(a * (y > fy - .02 * h), 0); base = nd.gaussian_filter(np.maximum(a, 0), max(h, w) * soft); return np.clip(base * dark * 1.5, 0, dark)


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


def main(argv):
    if argv[0] == '--look': return look(argv[1], argv[2] if len(argv) > 2 else os.path.join(argv[1], 'look.png'))
    draft = '--draft' in argv; argv = [a for a in argv if a != '--draft']
    if draft: os.environ['TOY_DRAFT'] = '1'
    import numpy as np, toy, time
    sys.path.insert(0, os.path.dirname(os.path.abspath(argv[0]))); spec = importlib.util.spec_from_file_location('props', argv[0]); mod = importlib.util.module_from_spec(spec); spec.loader.exec_module(mod)
    out = argv[1]; os.makedirs(out, exist_ok=True); names = argv[2:] or list(mod.PROPS); f = os.path.join(out, 'shelf.json')
    for n in names:
        t = time.time(); p = mod.PROPS[n.split('@')[0]]; ppu = p['ppu']; parts = p.get('parts') or {'': p['build']}; parts = {k: turned(b) for k, b in parts.items()} if n.endswith('@m') else parts; pics = {}; box = [9e9, -9e9, 9e9, -9e9]; a = math.radians(toy.PITCH)
        for build in parts.values(): toy.stage(64, 64, 1); build(); q = toy.bounds(); box = [min(box[0], q[0]), max(box[1], q[1]), min(box[2], q[2]), max(box[3], q[3])]
        pad = 14 / ppu; w, h = (2 * math.ceil((box[k + 1] - box[k] + 2 * pad) * ppu / 2) for k in (0, 2)); cx, cz = (box[0] + box[1]) / 2, (box[2] + box[3]) / 2 / math.cos(a)
        for part, build in parts.items(): toy.stage(w, h, ppu, cx, cz, samples=p.get('samples', 20)); build(); pics[part] = toy.render(line=p.get('line', 2.2), contrast=p.get('contrast', 1.0), glint=p.get('glint', 1.0)); toy.save(pics[part], os.path.join(out, 'last.png')); check(pics[part], n + (part and '-' + part), p.get('loose', len(parts) > 1))
        al = np.maximum.reduce([q[..., 3] for q in pics.values()]) > .004; ys, xs = np.where(al.any(1))[0], np.where(al.any(0))[0]; y0, y1, x0, x1 = max(ys[0] - 2, 0), min(ys[-1] + 3, h), max(xs[0] - 2, 0), min(xs[-1] + 3, w)
        foot = [round(float(w / 2 - cx * ppu - x0), 1), round(float(h / 2 + cz * math.cos(a) * ppu - y0), 1)]; rec = {}
        for part, q in pics.items(): path = os.path.join(out, n + (part and '-' + part) + '.png'); toy.save(q[y0:y1, x0:x1], path); rec[part] = hashlib.sha256(open(path, 'rb').read()).hexdigest()
        import fcntl
        with open(f + '.lock', 'w') as lk:
            fcntl.flock(lk, fcntl.LOCK_EX); table = json.load(open(f)) if os.path.exists(f) else {}; table[n] = dict(size=[int(x1 - x0), int(y1 - y0)], foot=foot, parts=list(parts), sha256=rec, **{k: [round(foot[0] + ppu * m[0] * (-1 if n.endswith('@m') else 1), 1), round(foot[1] - ppu * (m[2] * math.cos(a) + m[1] * math.sin(a)), 1)] for k, m in p.get('marks', {}).items()}, **({'draft': True} if draft else {})); json.dump(table, open(f, 'w'), indent=1, sort_keys=True)
        print(f'{n}: {x1 - x0} x {y1 - y0}, foot {foot}, {time.time() - t:.0f} s', flush=True)


def look(folder, sheet):
    from PIL import Image
    table = json.load(open(os.path.join(folder, 'shelf.json'))); W, x, y, row, cells = 1800, 8, 8, 0, []
    for n in sorted(table):
        w, h = table[n]['size']
        if x + w > W: x, y, row = 8, y + row + 10, 0
        cells.append((n, x, y)); x += w + 12; row = max(row, h)
    H = y + row + 8; o = Image.new('RGBA', (W, 2 * H + H // 3 + 30), (140, 200, 62, 255)); o.paste((255, 0, 255, 255), (0, H, W, 2 * H))
    for n, x, y in cells:
        for part in table[n]['parts']:
            i = Image.open(os.path.join(folder, n + (part and '-' + part) + '.png')).convert('RGBA'); o.alpha_composite(i, (x, y)); o.alpha_composite(i, (x, H + y)); s = i.resize((max(1, i.width // 3), max(1, i.height // 3)), Image.LANCZOS); o.alpha_composite(s, (x // 3, 2 * H + 10 + y // 3))
    o.convert('RGB').save(sheet); print(sheet, o.size)


if __name__ == '__main__': main(sys.argv[1:])
