"""Sheets: many small pictures on one, with their places written for the kit, so a show asks for one picture and all its parts come together.

    p = Props('<props dir>')                                                             the renders of `shelf.py`: p.pic(name, part), p.foot(name)
    s = Sheet('eggtrail-small'); s.add('nest-back', p.pic('nest', 'back'), p.foot('nest'), 1 / 130); ...; s.write()          -> Decor/eggtrail-small.png
    kit('EggTrailSheet', __file__, 'what it is', [s, ...], fields=[('Paws', ['paw-left', 'paw-right']), ('Nest', 'nest-back')])

A cell's anchor (`foot`) is the point of it the game places: a prop's foot from shelf.json, a turning thing's hub. `scale` is how many of the game's
units (for a map: its pixels) one pixel of the cell is. Parts of a thing share one frame, so a small one is mostly air: a cell with a foot is cut to what
is in it and its anchor moves along. One without a foot is taken by its middle and stays whole, for its width is its size (a light, an icon).
Cells lie `gap` pixels apart, 12 for those drawn far below their size (the phone makes smaller copies of the whole sheet, which must not mix
neighbours). The kit's file is written, never edited by hand. Straight alpha, whole pixels.

    before packing      near_wall (the near wall of an open thing, cut out of its picture), melt (snow's foot fades into the ground), together (several props as one picture), fit
    a draft             `s.write(<folder>)` and `kit(..., folder='playtest/preview')`: the preview embeds only Decor, so a draft's sheet lies there while it is looked at
    a full screen       jpeg"""
import hashlib, json, math, os
import numpy as np
from PIL import Image
REPO = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
DECOR = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor')
KIT = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'UI', 'Design')


def sha(path): return hashlib.sha256(open(path, 'rb').read()).hexdigest()


# ---------------------------------------------------------------- pictures
def fit(im, k):
    """`im` at `k` of its size, premultiplied, so no edge takes the colour of what is not there."""
    if k == 1: return im
    a = np.asarray(im.convert('RGBA')).astype(np.float32); a[..., :3] *= a[..., 3:] / 255; size = (max(1, round(im.width * k)), max(1, round(im.height * k))); q = np.dstack([np.asarray(Image.fromarray(a[..., i]).resize(size, Image.LANCZOS)) for i in range(4)]); al = np.clip(q[..., 3:], 0, 255); return Image.fromarray((np.dstack([np.clip(q[..., :3] * 255 / np.maximum(al, 1), 0, 255), al]) + .5).astype(np.uint8), 'RGBA')


def bleed(im, n=2):
    """The edge's colour carried `n` pixels out under full transparency, so no filter pulls a dark fringe in."""
    from scipy import ndimage as nd
    a = np.asarray(im).copy(); solid = a[..., 3] > 0
    if solid.all() or not solid.any(): return im
    d, (y, x) = nd.distance_transform_edt(~solid, return_indices=True); near = (~solid) & (d <= n + 1); a[near, :3] = a[y[near], x[near], :3]; a[~solid & ~near] = 0; return Image.fromarray(a, 'RGBA')


def near_wall(low, front, within=2.6):
    """The near wall of an open thing, to be drawn over what rises out of it: cut out of the open thing's own picture `low` along the rim of `front` (the same wall rendered alone,
    in the same frame), `within` pixels under that rim (the prop's outline width, or a little more). The wall's own render has an outline along the rim, and that lies on the open
    thing as a second dark line with a knob at each end. The outer edge keeps the open thing's own."""
    from scipy import ndimage as nd
    a = np.asarray(low.convert('RGBA')).copy(); m = np.asarray(front.convert('RGBA'))[..., 3] > 127; behind = nd.binary_opening((a[..., 3] > 127) & ~m, np.ones((3, 3))); assert behind.any(), 'near_wall: nothing of the open thing shows behind its near wall'
    a[..., 3] = (a[..., 3] * np.clip(nd.distance_transform_edt(~behind) - within, 0, 1) + .5).astype(np.uint8); return Image.fromarray(a, 'RGBA')


def melt(im, soft):
    """Snow (sand, earth) that runs out into the ground: its foot, where nothing of it lies below, fades over `soft` pixels (about a seventh of its height); its crests stay crisp."""
    from scipy import ndimage as nd
    a = np.asarray(im.convert('RGBA')).astype(np.float32); on = np.pad(a[..., 3] > 127, 1); d, (iy, _) = nd.distance_transform_edt(on, return_indices=True); y = np.arange(on.shape[0])[:, None]; down = np.clip((iy - y) / np.maximum(d, 1e-3), 0, 1); k = np.clip((d - 3.5) / soft, 0, 1); k = k * k * (3 - 2 * k)
    w = nd.gaussian_filter(np.clip((down - .15) / .5, 0, 1) * on, 5) / np.maximum(nd.gaussian_filter(on.astype(float), 5), 1e-3); a[..., 3] *= (1 - w * (1 - k))[1:-1, 1:-1]; return Image.fromarray((a + .5).astype(np.uint8), 'RGBA')


def together(parts, k=1.0):
    """Several props on one picture by their feet, back to front, at `k` of the size of the first: `parts` (picture, foot[, its own share[, moved right, moved down]]). The picture and its foot."""
    P = [(q[0], *q[1], *(list(q[2:]) + [1, 0, 0][len(q) - 2:])) for q in parts]; x0 = min(dx - fx * s for _, fx, fy, s, dx, dy in P); y0 = min(dy - fy * s for _, fx, fy, s, dx, dy in P); x1 = max(dx + (im.width - fx) * s for im, fx, fy, s, dx, dy in P); y1 = max(dy + (im.height - fy) * s for im, fx, fy, s, dx, dy in P); o = Image.new('RGBA', (math.ceil(x1 - x0) + 2, math.ceil(y1 - y0) + 2))
    for im, fx, fy, s, dx, dy in P: o.alpha_composite(fit(im, s), (round(dx - fx * s - x0), round(dy - fy * s - y0)))
    return fit(o, k), (-x0 * k, -y0 * k)


class Props:
    """The renders of `shelf.py` in `folder`. A picture that was never rendered, or only as a draft, is refused by its name unless `draft`."""
    def __init__(self, folder, draft=False): self.folder, self.draft, self.table, self._cut = folder, draft, json.load(open(os.path.join(folder, 'shelf.json'))), {}

    def __contains__(self, name): return name in self.table

    def lacks(self, names): return sorted({n for n in names if n not in self.table or self.table[n].get('draft')})

    def pic(self, name, part=''): return Image.open(os.path.join(self.folder, name + (part and '-' + part) + '.png')).convert('RGBA')

    def foot(self, name): return self.table[name]['foot']

    def sized(self, name, k=1.0, mirror=False, part=''):
        """The picture at `k` of its size and its foot there; a mirrored one is rendered as such (name@m), never flipped, so that its light still comes from the left."""
        n = name + ('@m' if mirror else '')
        if n not in self.table and mirror and self.draft: print(f'missing: {n}, {name} stands in'); n = name
        if n not in self.table: raise SystemExit(f'{n} is not in {self.folder}: render it with shelf.py')
        key = (n, k, part)
        if key not in self._cut: im = self.pic(n, part); g = fit(im, k); fx, fy = self.foot(n); self._cut[key] = (g, fx * g.width / im.width, fy * g.height / im.height)
        return self._cut[key]


# ---------------------------------------------------------------- sheets
class Sheet:
    def __init__(self, name, width=1024, gap=4): self.name, self.width, self.gap, self.cells = name, width, gap, {}

    def add(self, key, im, foot=None, scale=1.0, k=1.0):
        """The picture `im` (a PIL image or a path), taken at `k` of its size; `scale` counts for the size it is given in. With a `foot` the air round it is cut off."""
        im = Image.open(im) if isinstance(im, str) else im; im = im.convert('RGBA'); fx, fy = foot or (im.width / 2, im.height / 2); g = fit(im, k); fx, fy, scale = fx * g.width / im.width, fy * g.height / im.height, scale * im.width / g.width; b = foot and g.getchannel('A').getbbox()
        if b: g, fx, fy = g.crop(b), fx - b[0], fy - b[1]
        self.cells[key] = [g, fx, fy, scale, None]; return self

    def write(self, folder=DECOR):
        g = self.gap; x = y = g; row = 0
        for key in sorted(self.cells, key=lambda c: (-self.cells[c][0].height, c)):
            c = self.cells[key]; w, h = c[0].size
            if w + 2 * g > self.width: raise SystemExit(f'{self.name}: "{key}" is {w} wide and needs {w + 2 * g} with its gaps, the sheet is {self.width}: Sheet(name, width) or a smaller k')
            if x + w + g > self.width: x, y, row = g, y + row + g, 0
            c[4] = (x, y); x += w + g; row = max(row, h)
        self.size = (self.width, (y + row + g + 3) // 4 * 4); o = Image.new('RGBA', self.size)
        for im, _, _, _, (x, y) in self.cells.values(): o.paste(im, (x, y))
        self.path = os.path.join(folder, self.name + '.png'); bleed(o).save(self.path, optimize=True); print(f'{self.name}.png {self.size[0]} x {self.size[1]}, {os.path.getsize(self.path) // 1024} KB, {self.size[0] * self.size[1] * 4 / 2 ** 20:.0f} MB on the phone, {sha(self.path)}'); return self


def jpeg(im, name, q=90, folder=DECOR):
    """A full-screen picture: baseline and 4:2:0, which a phone decodes four times quicker than a progressive one."""
    p = os.path.join(folder, name + '.jpg'); im.convert('RGB').save(p, quality=q, subsampling='4:2:0', progressive=False, optimize=True); print(f'{name}.jpg {im.size[0]} x {im.size[1]}, {os.path.getsize(p) // 1024} KB, {sha(p)}'); return p


def fl(v): v = round(float(v), 2); return (str(int(v)) if v == int(v) else repr(v)) + 'f'


def kit(cls, tool, summary, sheets, fields, extra='', folder=KIT):
    """The kit's file `cls`.cs: each sheet's name, and `fields` (name, key or keys[, what it is]) as SheetCell, one or an array; `extra` C# lines of the feature's own (a hub's place)."""
    where = {k: (s, c) for s in sheets for k, c in s.cells.items()}
    def cell(k): s, (im, ax, ay, sc, (x, y)) = where[k]; return f'new SheetCell({s.name.replace("-", "_").title().replace("_", "")}, new Box({x}f, {y}f, {x + im.width}f, {y + im.height}f), {fl(ax)}, {fl(ay)}, {sc:.6g}f)'
    o = ['namespace Bloomlings.Client.UI.Design', '{', f'    /// <summary>{summary} Written by <c>{os.path.relpath(tool, REPO)}</c>; do not edit by hand.</summary>', f'    public static class {cls}', '    {']
    for s in sheets: o += [f'        /// <summary>The Decor picture of {s.size[0]} x {s.size[1]} pixels.</summary>', f'        public const string {s.name.replace("-", "_").title().replace("_", "")} = "{s.name}";', '']
    for f in fields:
        if len(f) > 2: o.append(f'        /// <summary>{f[2]}</summary>')
        if isinstance(f[1], str): o += [f'        public static readonly SheetCell {f[0]} = {cell(f[1])};', '']
        else: o += [f'        public static readonly SheetCell[] {f[0]} =', '        {'] + [f'            {cell(k)},' for k in f[1]] + ['        };', '']
    o += [extra.rstrip()] if extra else []; text = '\n'.join(o).rstrip() + '\n    }\n}\n'; open(os.path.join(folder, cls + '.cs'), 'w', encoding='utf-8', newline='\n').write(text)
