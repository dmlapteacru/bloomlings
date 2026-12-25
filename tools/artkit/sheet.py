"""Sheets: many small pictures on one, with their places written for the kit, so a show asks for one picture and all its parts come together.

    s = Sheet('eggtrail-small'); s.add('paw-left', im, foot=(48, 60), scale=.5); ...; s.write()          -> Decor/eggtrail-small.png
    kit('EggTrailSheet', __file__, 'what it is', [s, ...], fields=[('Paws', ['paw-left', 'paw-right']), ('Nest', 'nest-back')])

A cell's anchor (`foot`) is the point of it the game places: a prop's foot from shelf.json, a turning thing's hub. `scale` is how many of the game's
units (for a map: its pixels) one pixel of the cell is. Cells lie `GAP` pixels apart, 12 for those drawn far below their size (the phone makes
smaller copies of the whole sheet, which must not mix neighbours). The kit's file is written, never edited by hand. Straight alpha, whole pixels."""
import hashlib, os
import numpy as np
from PIL import Image
REPO = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
DECOR = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor')
KIT = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'UI', 'Design')


def sha(path): return hashlib.sha256(open(path, 'rb').read()).hexdigest()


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


class Sheet:
    def __init__(self, name, width=1024, gap=4): self.name, self.width, self.gap, self.cells = name, width, gap, {}

    def add(self, key, im, foot=None, scale=1.0, k=1.0):
        """The picture `im` (a PIL image or a path), taken at `k` of its size; `scale` counts for the size it is given in."""
        im = Image.open(im) if isinstance(im, str) else im; im = im.convert('RGBA'); fx, fy = foot or (im.width / 2, im.height / 2); g = fit(im, k); self.cells[key] = [g, fx * g.width / im.width, fy * g.height / im.height, scale * im.width / g.width, None]; return self

    def write(self, folder=DECOR):
        g = self.gap; x = y = g; row = 0
        for key in sorted(self.cells, key=lambda c: (-self.cells[c][0].height, c)):
            c = self.cells[key]; w, h = c[0].size
            if x + w + g > self.width: x, y, row = g, y + row + g, 0
            c[4] = (x, y); x += w + g; row = max(row, h)
        self.size = (self.width, (y + row + g + 3) // 4 * 4); o = Image.new('RGBA', self.size)
        for im, _, _, _, (x, y) in self.cells.values(): o.paste(im, (x, y))
        self.path = os.path.join(folder, self.name + '.png'); bleed(o).save(self.path, optimize=True); print(f'{self.name}.png {self.size[0]} x {self.size[1]}, {os.path.getsize(self.path) // 1024} KB, {sha(self.path)}'); return self


def jpeg(im, name, q=90, folder=DECOR):
    """A full-screen picture: baseline and 4:2:0, which a phone decodes four times quicker than a progressive one."""
    p = os.path.join(folder, name + '.jpg'); im.convert('RGB').save(p, quality=q, subsampling='4:2:0', progressive=False, optimize=True); print(f'{name}.jpg {im.size[0]} x {im.size[1]}, {os.path.getsize(p) // 1024} KB, {sha(p)}'); return p


def fl(v): v = round(float(v), 2); return (str(int(v)) if v == int(v) else repr(v)) + 'f'


def kit(cls, tool, summary, sheets, fields, extra='', folder=KIT):
    """The kit's file `cls`.cs: each sheet's name, and `fields` (name, key or keys[, what it is]) as SheetCell, one or an array."""
    where = {k: (s, c) for s in sheets for k, c in s.cells.items()}
    def cell(k): s, (im, ax, ay, sc, (x, y)) = where[k]; return f'new SheetCell({s.name.replace("-", "_").title().replace("_", "")}, new Box({x}f, {y}f, {x + im.width}f, {y + im.height}f), {fl(ax)}, {fl(ay)}, {round(sc, 5)}f)'
    o = ['namespace Bloomlings.Client.UI.Design', '{', f'    /// <summary>{summary} Written by <c>{os.path.relpath(tool, REPO)}</c>; do not edit by hand.</summary>', f'    public static class {cls}', '    {']
    for s in sheets: o += [f'        /// <summary>The Decor picture of {s.size[0]} x {s.size[1]} pixels.</summary>', f'        public const string {s.name.replace("-", "_").title().replace("_", "")} = "{s.name}";', '']
    for f in fields:
        if len(f) > 2: o.append(f'        /// <summary>{f[2]}</summary>')
        if isinstance(f[1], str): o += [f'        public static readonly SheetCell {f[0]} = {cell(f[1])};', '']
        else: o += [f'        public static readonly SheetCell[] {f[0]} =', '        {'] + [f'            {cell(k)},' for k in f[1]] + ['        };', '']
    o += [extra.rstrip()] if extra else []; text = '\n'.join(o).rstrip() + '\n    }\n}\n'; open(os.path.join(folder, cls + '.cs'), 'w', encoding='utf-8', newline='\n').write(text)
