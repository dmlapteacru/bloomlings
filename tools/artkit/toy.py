"""Toys: the game's props modelled and rendered offline in Blender (bpy), then painted by the game's own ladder of tones.

A form is built as a mesh with a colour a vertex; Blender gives only its light (white clay under the game's lamp: shade, gloss, depth), and
`paint` lays the colours over that light by hand-made ramps, so a shade is the colour's deeper neighbour and never grey, a light its brighter
one, and the glints are crisp. The camera is one for everything: orthographic, from the front, `PITCH` degrees from above; a unit is `ppu` pixels.

    stage, bounds, render, save     an empty scene; what its forms cover; the picture; into a file (`shelf.py` calls them)
    objects     mesh (points, faces, a colour), lathe (turned), ball, box, leaf, bloom (an open flower; a list), blades, plate (any outline as a plump slab)
    points      tube (a bent rod; `closed` for a line without ends): points and faces, for `mesh`; turn; grid (a lattice's quads)
    outlines    star, disc, heart, rosette (distances, for raised patterns and plates), lettering (a text's mask), swell (a mask grown)
    colour      rgb, oklab / unlab, ladder (a colour at a light), warmed

Offline only: the game carries the flat pictures. Same bytes on one machine and version; the pictures are committed."""
import math, os, sys
import numpy as np

PITCH = 16.0
DRAFT = bool(os.environ.get('TOY_DRAFT'))      # quick looks while modelling: half the samples, no supersampling
SS = 1 if DRAFT else 2
KEY = (-0.50, -0.62, 0.72)          # toward the lamp: upper left, in front


# ---------------------------------------------------------------- colours (OKLab)
def rgb(h): return np.array([int(h[i:i + 2], 16) for i in (1, 3, 5)], np.float64) / 255
def lin(c): return np.where(c <= .04045, c / 12.92, ((np.maximum(c, 0) + .055) / 1.055) ** 2.4)
def srgb(c): c = np.clip(c, 0, 1); return np.where(c <= .0031308, c * 12.92, 1.055 * c ** (1 / 2.4) - .055)
_A = np.array([[.4122214708, .5363325363, .0514459929], [.2119034982, .6806995451, .1073969566], [.0883024619, .2817188376, .6299787005]])
_B = np.array([[.2104542553, .7936177850, -.0040720468], [1.9779984951, -2.4285922050, .4505937099], [.0259040371, .7827717662, -.8086757660]])
_AI, _BI = np.linalg.inv(_A), np.linalg.inv(_B)
def oklab(c): return np.cbrt(lin(np.asarray(c)) @ _A.T) @ _B.T
def unlab(o): return srgb(((o @ _BI.T) ** 3) @ _AI.T)


def warmed(col):
    """Near-white and grey colours tinted toward warm brown, so that their outline is not a dirty grey."""
    o = oklab(np.clip(col, 0, 1)); C = np.hypot(o[..., 1], o[..., 2]); k = np.clip(1 - C / .05, 0, 1) * np.clip((o[..., 0] - .55) / .2, 0, 1); o = o.copy(); o[..., 1] += .030 * k; o[..., 2] += .055 * k; o[..., 0] -= .10 * k; return unlab(o)


def ladder(col, t):
    """`col` (n x 3, sRGB) at the light `t`: 0 the deepest shade, 0.62 the colour itself, 1 its brightest light. Shades turn to the deeper
    neighbour hue (yellow to orange, pink to magenta, green to blue-green, blue to violet) and keep their chroma."""
    o = oklab(col); L, a, b = o[..., 0], o[..., 1], o[..., 2]; C = np.hypot(a, b); h = np.arctan2(b, a)
    cool = np.deg2rad(-75.0)                                     # shades lean toward violet-blue the short way, lights toward yellow
    warm = np.deg2rad(95.0)
    def lean(h, to, k): return h + ((to - h + np.pi) % (2 * np.pi) - np.pi) * k
    d = np.clip((.62 - t) / .62, 0, 1); u = np.clip((t - .62) / .38, 0, 1)
    # yellow and orange shade through orange, never through green
    yellow = np.exp(-((((h - np.deg2rad(100)) + np.pi) % (2 * np.pi) - np.pi) / .5) ** 2)
    hs = lean(h, cool, .20 * d * (1 - yellow)) - yellow * .62 * d
    hs = lean(hs, warm, .07 * u)
    L2 = L * (1 - .46 * d) + (np.minimum(1, L + .17) - L) * u
    C2 = C * (1 + .16 * d - .10 * d ** 3) * (1 - .22 * u) + .012 * d * (C > .02)
    return unlab(np.stack([L2, C2 * np.cos(hs), C2 * np.sin(hs)], -1))


# ---------------------------------------------------------------- the stage
def stage(w, h, ppu, cx=0.0, cz=0.0, samples=20, pitch=PITCH):
    """An empty scene `w` x `h` pixels, `ppu` pixels a unit, the picture's middle on (cx, 0, cz)."""
    import bpy
    bpy.ops.wm.read_factory_settings(use_empty=True)
    s = bpy.context.scene; r = s.render
    r.engine = 'CYCLES'; s.cycles.device = 'CPU'; s.cycles.samples = samples // (2 if DRAFT else 1); s.cycles.use_denoising = True; s.cycles.seed = 7; s.cycles.use_adaptive_sampling = False
    s.cycles.max_bounces = 3; s.cycles.diffuse_bounces = 2; s.cycles.glossy_bounces = 0;      # no thing mirrors its neighbours: those were white specks
    s.cycles.pixel_filter_type = 'BLACKMAN_HARRIS'; s.cycles.filter_width = 1.3
    r.resolution_x, r.resolution_y, r.film_transparent = w * SS, h * SS, True
    r.threads_mode = 'FIXED'; r.threads = int(os.environ.get('TOY_THREADS', '2'))
    s.view_settings.view_transform = 'Raw'
    cam = bpy.data.objects.new('cam', bpy.data.cameras.new('cam')); s.collection.objects.link(cam); s.camera = cam
    a = math.radians(pitch); cam.data.type = 'ORTHO'; cam.data.ortho_scale = max(w, h) / ppu; cam.data.clip_end = 200
    cam.location = (cx, -40 * math.cos(a), cz + 40 * math.sin(a)); cam.rotation_euler = (math.pi / 2 - a, 0, 0)
    world = bpy.data.worlds.new('w'); s.world = world; world.use_nodes = True; bg = world.node_tree.nodes['Background']; bg.inputs[0].default_value = (1, 1, 1, 1); bg.inputs[1].default_value = .42
    def lamp(name, d, size, power):
        l = bpy.data.lights.new(name, 'AREA'); l.shape = 'DISK'; l.size = size; l.energy = power; o = bpy.data.objects.new(name, l); s.collection.objects.link(o)
        v = np.array(d, float); v /= np.linalg.norm(v); o.location = (cx + v[0] * 14, v[1] * 14, cz + v[2] * 14)
        import mathutils
        o.rotation_euler = mathutils.Vector((-v[0], -v[1], -v[2])).to_track_quat('-Z', 'Y').to_euler(); return o
    lamp('key', KEY, 5.0, 1080); lamp('rim', (.80, .45, .30), 6.0, 380); lamp('low', (.5, -.7, -.35), 9.0, 150)
    return s


def bounds():
    """What the scene's forms cover in the picture's plane, in units from the origin's place: left, right, foot, top."""
    import bpy
    bpy.context.view_layer.update(); a = math.radians(PITCH); b = [9e9, -9e9, 9e9, -9e9]
    for o in bpy.context.scene.objects:
        if o.type != 'MESH' or not len(o.data.vertices): continue
        c = np.empty(len(o.data.vertices) * 3, np.float32); o.data.vertices.foreach_get('co', c); m = np.array(o.matrix_world); c = c.reshape(-1, 3) @ m[:3, :3].T + m[:3, 3]; v = c[:, 2] * math.cos(a) + c[:, 1] * math.sin(a); b = [min(b[0], c[:, 0].min()), max(b[1], c[:, 0].max()), min(b[2], v.min()), max(b[3], v.max())]
    return b


def _clay():
    import bpy
    m = bpy.data.materials.get('clay')
    if m: return m
    m = bpy.data.materials.new('clay'); m.use_nodes = True; n = m.node_tree.nodes; l = m.node_tree.links; p = n['Principled BSDF']
    p.inputs['Base Color'].default_value = (.8, .8, .8, 1); p.inputs['Roughness'].default_value = 1; p.inputs['Specular IOR Level'].default_value = 0
    return m


def _flat(attr):
    """A material that shows a vertex attribute as it is (for the colour and mask passes)."""
    import bpy
    m = bpy.data.materials.new('flat.' + attr); m.use_nodes = True; n = m.node_tree.nodes; l = m.node_tree.links; n.clear()
    a = n.new('ShaderNodeAttribute'); a.attribute_name = attr; e = n.new('ShaderNodeEmission'); o = n.new('ShaderNodeOutputMaterial'); l.new(a.outputs['Color'], e.inputs[0]); l.new(e.outputs[0], o.inputs[0]); return m


def _facing():
    """A material that shows which way each place faces: the world's normal, 0.5 for nothing."""
    import bpy
    m = bpy.data.materials.new('facing'); m.use_nodes = True; n = m.node_tree.nodes; l = m.node_tree.links; n.clear()
    g = n.new('ShaderNodeNewGeometry'); k = n.new('ShaderNodeVectorMath'); k.operation = 'MULTIPLY_ADD'; k.inputs[1].default_value = k.inputs[2].default_value = (.5, .5, .5); e = n.new('ShaderNodeEmission'); o = n.new('ShaderNodeOutputMaterial'); l.new(g.outputs['Normal'], k.inputs[0]); l.new(k.outputs[0], e.inputs[0]); l.new(e.outputs[0], o.inputs[0]); return m


def _gloss():
    import bpy
    m = bpy.data.materials.new('gloss'); m.use_nodes = True; n = m.node_tree.nodes; l = m.node_tree.links; n.clear()
    g = n.new('ShaderNodeBsdfGlossy'); g.inputs['Roughness'].default_value = .16; o = n.new('ShaderNodeOutputMaterial'); l.new(g.outputs[0], o.inputs[0]); return m


def mesh(name, V, F, col, gloss=1.0, smooth=True, metal=0.0):
    """A form: vertices n x 3, faces (lists of quads and triangles, as arrays), a colour a vertex (n x 3 sRGB or one hex), how glossy (0–1, or a value a vertex)."""
    import bpy
    V = np.asarray(V, np.float32); me = bpy.data.meshes.new(name); Fs = [np.asarray(f, np.int32) for f in (F if isinstance(F, (list, tuple)) and np.ndim(F[0]) == 2 else [F])]
    me.vertices.add(len(V)); me.vertices.foreach_set('co', V.ravel()); idx = np.concatenate([f.ravel() for f in Fs]); sizes = np.concatenate([np.full(len(f), f.shape[1], np.int32) for f in Fs])
    me.loops.add(len(idx)); me.loops.foreach_set('vertex_index', idx); me.polygons.add(len(sizes)); me.polygons.foreach_set('loop_start', np.concatenate([[0], np.cumsum(sizes)[:-1]]).astype(np.int32)); me.polygons.foreach_set('use_smooth', np.full(len(sizes), smooth))
    me.update(calc_edges=True); me.validate()
    c = np.broadcast_to(rgb(col) if isinstance(col, str) else np.asarray(col, float), (len(V), 3)); n = len(V)
    a = me.attributes.new('col', 'FLOAT_COLOR', 'POINT'); a.data.foreach_set('color', np.column_stack([c, np.ones(n)]).astype(np.float32).ravel())
    g = np.broadcast_to(np.asarray(gloss, float), (n,)); mt = np.broadcast_to(np.asarray(metal, float), (n,)); b = me.attributes.new('mask', 'FLOAT_COLOR', 'POINT'); b.data.foreach_set('color', np.column_stack([g, mt, np.ones(n), np.ones(n)]).astype(np.float32).ravel())
    o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o); me.materials.append(_clay()); return o


# ---------------------------------------------------------------- render and paint
def _shot(samples=None):
    import bpy
    s = bpy.context.scene; f = os.path.join(bpy.app.tempdir or '/tmp', f'toy{os.getpid()}.exr'); s.render.filepath = f; s.render.image_settings.file_format = 'OPEN_EXR'; s.render.image_settings.color_depth = '32'; s.render.image_settings.color_mode = 'RGBA'
    old = s.cycles.samples
    if samples: s.cycles.samples = samples
    out = os.dup(1); dn = os.open(os.devnull, os.O_WRONLY); os.dup2(dn, 1)
    try: bpy.ops.render.render(write_still=True)
    finally: os.dup2(out, 1); os.close(dn); os.close(out)
    s.cycles.samples = old; im = bpy.data.images.load(f, check_existing=False); im.colorspace_settings.name = 'Non-Color'; w, h = im.size; a = np.empty(w * h * 4, np.float32); im.pixels.foreach_get(a); bpy.data.images.remove(im); os.remove(f); return a.reshape(h, w, 4)[::-1].astype(np.float64)


def passes(objs=None, hold=(), facing=False):
    """What the painter needs of `objs` (all by default), the others hidden; `hold` objects cut what is behind them: `light` (its value, 0 the dark), `cover` (0-1), `colour`,
    `mask` (gloss, metal), `gleam` (the lamps mirrored) and, asked for, `facing` (the way each place looks: right, away, up). At SS times the picture's size."""
    import bpy
    from scipy import ndimage as nd
    s = bpy.context.scene; forms = [o for o in s.objects if o.type == 'MESH']; objs = forms if objs is None else list(objs)
    for o in forms: o.hide_render = o not in objs and o not in hold; o.is_holdout = o in hold
    def swap(m):
        for o in forms: o.data.materials[0] = m
    bg = s.world.node_tree.nodes['Background'].inputs[1]
    swap(_clay()); light = _shot(); A = np.clip(light[..., 3], 0, 1); safe = np.maximum(A, 1e-4)
    swap(_gloss()); amb = bg.default_value; bg.default_value = 0; gl = _shot(8 * (3 - SS)); bg.default_value = amb
    den = s.cycles.use_denoising; s.cycles.use_denoising = False
    swap(_flat('col')); col = _shot(6 * (3 - SS)); swap(_flat('mask')); msk = _shot(6 * (3 - SS)); way = None
    if facing: swap(_facing()); way = _shot(6 * (3 - SS))
    s.cycles.use_denoising = den; swap(_clay())
    # each pass by its own coverage: the passes' edges differ a little, and another's would tint the thin tips
    own = lambda q: q[..., :3] / np.maximum(np.clip(q[..., 3:], 0, 1), 1e-3)
    c = own(col); m = own(msk); near_c = nd.distance_transform_edt(col[..., 3] < .02, return_distances=False, return_indices=True); c = np.where((col[..., 3:] < .02), c[near_c[0], near_c[1]], c); m = np.where((col[..., 3:] < .02), m[near_c[0], near_c[1]], m)
    q = dict(light=light[..., :3].mean(-1) / safe, cover=A, colour=c, mask=m, gleam=gl[..., :3].mean(-1) / np.maximum(np.clip(gl[..., 3], 0, 1), 1e-3))
    if facing: q['facing'] = own(way)[near_c[0], near_c[1]] * 2 - 1
    return q


def paint(q, line=2.2, contrast=1.0, glint=1.0):
    """The passes painted as a toy: the ladder of tones, crisp glints, an outline."""
    from scipy import ndimage as nd
    v, A, c, m = q['light'], q['cover'], q['colour'], q['mask']
    # the light's own scale: the sunlit side at about 0.8, the core of the shade at 0.12
    t = np.clip((v - .16) / (1.02 - .16), 0, 1) ** .80; t = .5 + (t - .5) * 1.12 * contrast; metal = m[..., 1]
    t = t * (1 - metal) + metal * np.clip(.5 + 1.15 * (t - .5) + .16 * np.sin(t * 15), 0, 1)
    out = ladder(np.clip(c, 0, 1), np.clip(t, 0, 1))
    g = np.clip(q['gleam'] * .55, 0, 3) * m[..., 0]; hard = np.clip((g - .35) / .25, 0, 1); soft = np.clip(g, 0, .35) / .35
    k = np.clip((.80 * hard + .16 * soft) * glint, 0, .96)[..., None]; out = out * (1 - k) + np.array([1, .995, .97]) * k
    line = line * SS
    if line:
        # the outline: the parts' own colour at its deepest, inside the silhouette's edge and a little out of it
        solid = A > .5; d_in = nd.distance_transform_edt(np.pad(solid, 1))[1:-1, 1:-1]; e = np.clip((line * .62 - d_in) + .5, 0, 1) * A; near = nd.distance_transform_edt(~solid, return_distances=True, return_indices=True); dark = ladder(np.clip(warmed(c), 0, 1), np.full(A.shape, .02)) * .80
        out = out * (1 - .85 * e[..., None]) + dark * .85 * e[..., None]
        ii = near[1]; o_c = dark[ii[0], ii[1]]; o_a = np.clip(line * .62 - near[0] + .9, 0, 1); a2 = np.maximum(A, o_a); w = (A / np.maximum(a2, 1e-4))[..., None]; out = out * w + o_c * (1 - w); A = a2
    return halve(np.dstack([np.clip(out, 0, 1), A])) if SS == 2 else np.dstack([np.clip(out, 0, 1), A])


def render(objs=None, line=2.2, contrast=1.0, glint=1.0, hold=()):
    """The picture (h x w x 4, straight sRGB 0–1) of `objs` (all by default), the others hidden; `hold` objects cut what is behind them.
    `line` is the width in pixels of the outline, each part's own darkest tone."""
    return paint(passes(objs, hold), line, contrast, glint)


def halve(a):
    """Half the size, premultiplied, so no edge takes a colour from what is not there."""
    h, w = a.shape[0] // 2, a.shape[1] // 2; p = a.copy(); p[..., :3] *= p[..., 3:]; p = p.reshape(h, 2, w, 2, 4).mean((1, 3)); p[..., :3] /= np.maximum(p[..., 3:], 1e-4); return p


def save(a, path, size=None):
    from PIL import Image
    im = Image.fromarray((np.clip(a, 0, 1) * 255 + .5).astype(np.uint8), 'RGBA')
    if size:
        p = np.asarray(im).astype(np.float32); p[..., :3] *= p[..., 3:] / 255; ch = [Image.fromarray(p[..., i]).resize(size, Image.LANCZOS) for i in range(4)]; q = np.dstack([np.asarray(c) for c in ch]); al = np.clip(q[..., 3:], 0, 255); q = np.dstack([np.clip(q[..., :3] * 255 / np.maximum(al, 1), 0, 255), al]); im = Image.fromarray((q + .5).astype(np.uint8), 'RGBA')
    im.save(path, optimize=True); return im


# ---------------------------------------------------------------- forms
def grid(nu, nv, wrap=True, base=0):
    """The quads of a lattice `nv` rows by `nu` columns (columns wrapping round)."""
    j, i = np.mgrid[0:nv - 1, 0:nu if wrap else nu - 1]; i2 = (i + 1) % nu; return base + np.stack([j * nu + i, j * nu + i2, (j + 1) * nu + i2, (j + 1) * nu + i], -1).reshape(-1, 4)


def tube(P, r, n=10, caps=True, closed=False):
    """A bent rod through the points `P`, `r` its half width (one or a value a point): its points and faces, for `mesh` or a `Heap`. `closed`: the line runs on from its last point
    into its first (icing round a cookie; do not give that point twice), without ends and without a seam."""
    P = np.asarray(P, float); m = len(P); r = np.broadcast_to(np.asarray(r, float), (m,)); T = np.roll(P, -1, 0) - np.roll(P, 1, 0) if closed else np.gradient(P, axis=0); T /= np.linalg.norm(T, axis=1)[:, None] + 1e-9; up = np.array([0, 0, 1.]) if abs(T[0, 2]) < .9 else np.array([1., 0, 0]); N = np.empty_like(P); N[0] = np.cross(T[0], up); N[0] /= np.linalg.norm(N[0])
    for i in range(1, m): N[i] = N[i - 1] - T[i] * (N[i - 1] @ T[i]); N[i] /= np.linalg.norm(N[i]) + 1e-9
    B = np.cross(T, N); a = np.linspace(0, 2 * np.pi, n, endpoint=False)
    if closed: e = N[-1] - T[0] * (N[-1] @ T[0]); w = (math.atan2(e @ B[0], e @ N[0]) * np.arange(m) / m)[:, None]; N, B = N * np.cos(w) - B * np.sin(w), B * np.cos(w) + N * np.sin(w)      # what it is twisted by after one round, taken back bit by bit
    V = (P[:, None] + r[:, None, None] * (np.cos(a)[None, :, None] * N[:, None] + np.sin(a)[None, :, None] * B[:, None])).reshape(-1, 3); F = [grid(n, m)]
    if closed: i = np.arange(n); k = (m - 1) * n; F.append(np.stack([k + i, k + (i + 1) % n, (i + 1) % n, i], -1))
    elif caps: V = np.vstack([V, P[0], P[-1]]); k = n * m; i = np.arange(n); F.append(np.vstack([np.stack([np.full(n, k), (i + 1) % n, i], -1), np.stack([np.full(n, k + 1), k - n + i, k - n + (i + 1) % n], -1)]))
    return V, F


def turn(V, x=0.0, y=0.0, z=0.0):
    """`V` turned by degrees about x, then y, then z."""
    for k, a in ((0, x), (1, y), (2, z)):
        if a:
            c, s = math.cos(math.radians(a)), math.sin(math.radians(a)); R = [[[1, 0, 0], [0, c, -s], [0, s, c]], [[c, 0, s], [0, 1, 0], [-s, 0, c]], [[c, -s, 0], [s, c, 0], [0, 0, 1]]][k]; V = np.asarray(V) @ np.array(R).T
    return V


def lathe(profile, col, name='lathe', nu=160, gloss=1.0, metal=0.0, fine=8):
    """A turned form: `profile` (r, z) from its foot to its top, smoothed through the points; `col` one colour or one a profile point."""
    P = np.asarray(profile, float); m = len(P); q = np.linspace(0, m - 1, (m - 1) * fine + 1); R = np.maximum(_spline(P[:, 0], q), 0); Z = _spline(P[:, 1], q); a = np.linspace(0, 2 * np.pi, nu, endpoint=False)
    V = np.stack([R[:, None] * np.sin(a), -R[:, None] * np.cos(a), np.broadcast_to(Z[:, None], (len(q), nu))], -1).reshape(-1, 3)
    if not isinstance(col, str): c = np.array([rgb(x) for x in col]); col = np.repeat(c[np.clip(np.round(q).astype(int), 0, m - 1)], nu, 0)
    return mesh(name, V, grid(nu, len(q)), col, gloss, metal=metal)


def _spline(y, q):
    """A curve through the values `y` at the places `q`, without overshooting."""
    i = np.clip(np.floor(q).astype(int), 0, len(y) - 2); f = q - i; d = np.diff(y); s = np.zeros(len(y)); s[0], s[-1] = d[0], d[-1]
    mid = np.where(d[:-1] * d[1:] > 0, 2 * d[:-1] * d[1:] / np.where(d[:-1] + d[1:] == 0, 1, d[:-1] + d[1:]), 0); s[1:-1] = mid
    a, b = y[i], y[i + 1]; return a * (1 + 2 * f) * (1 - f) ** 2 + s[i] * f * (1 - f) ** 2 + b * f * f * (3 - 2 * f) + s[i + 1] * f * f * (f - 1)


def ball(c, r, col, name='ball', n=64, gloss=1.0, metal=0.0, rot=(0, 0, 0), warp=None):
    """An ellipsoid at `c` of half sizes `r`; `warp(unit directions n x 3)` gives its radius a factor a point (dents, bumps, a pear's waist)."""
    v = np.linspace(1e-3, np.pi - 1e-3, n); a = np.linspace(0, 2 * np.pi, 2 * n, endpoint=False); D = np.stack([np.sin(v)[:, None] * np.sin(a), -np.sin(v)[:, None] * np.cos(a), np.broadcast_to(-np.cos(v)[:, None], (n, 2 * n))], -1).reshape(-1, 3)
    V = D * np.broadcast_to(np.asarray(r, float), (3,)); V = V * warp(D)[:, None] if warp else V; return mesh(name, turn(V, *rot) + np.asarray(c, float), grid(2 * n, n), col(D) if callable(col) else col, gloss, metal=metal)


def box(c, size, r, col, name='box', rot=(0, 0, 0), n=10, gloss=.7, warp=None, metal=0.0):
    """A box of `size` round its middle `c`, its edges rounded by `r`; `col` a colour or a function of its own points (grain); `warp(V)` bends it."""
    h = np.asarray(size, float) / 2; r = min(r, *h); VV, FF, base = [], [], 0; s = np.concatenate([-1 + (1 - np.cos(np.linspace(0, np.pi / 2, n))) * .0, []])
    def side(ax, sg):
        i, j = [k for k in range(3) if k != ax]
        def line(L):
            e = np.sin(np.linspace(0, np.pi / 2, n)); core = np.linspace(-(L - r), L - r, 24); return np.concatenate([-(L - r) - r * e[::-1], core[1:-1], (L - r) + r * e])
        u, w = line(h[i]), line(h[j]); P = np.zeros((len(u), len(w), 3)); P[..., ax] = sg * h[ax]; P[..., i] = u[:, None]; P[..., j] = w[None]; inner = np.clip(P, -(h - r), h - r); D = P - inner; D /= np.linalg.norm(D, axis=-1, keepdims=True) + 1e-12; Q = inner + D * r; F = grid(len(w), len(u), wrap=False); return Q.reshape(-1, 3), F if (sg > 0) == (ax != 1) else F[:, ::-1]
    for ax in range(3):
        for sg in (-1, 1): V, F = side(ax, sg); VV.append(V); FF.append(F + base); base += len(V)
    V = np.vstack(VV); cc = col(V) if callable(col) else col; V = warp(V) if warp else V; return mesh(name, turn(V, *rot) + np.asarray(c, float), [np.vstack(FF)], cc, gloss, metal=metal)


def leaf(base, tip, width, col, bend=.25, fold=.18, thick=.03, name='leaf', n=26, gloss=.6, vein=True):
    """A plump leaf from `base` to `tip`, bent up in its middle and folded a little along its rib."""
    a, b = np.asarray(base, float), np.asarray(tip, float); d = b - a; L = np.linalg.norm(d); d /= L; up = np.array([0, 0, 1.]) - d * d[2]; up = up / (np.linalg.norm(up) + 1e-9) if np.linalg.norm(up) > .05 else np.array([0, -1., 0]); s = np.cross(d, up); u = np.linspace(0, 1, n); w = np.linspace(-1, 1, 15)
    W = width * np.sin(np.pi * u ** .78) ** .8 * (1 - .15 * u) + 1e-4; mid = a + d * (u * L)[:, None] + up * (bend * L * np.sin(np.pi * u) * .5)[:, None]; T = []
    for sg in (1, -1): T.append(mid[:, None] + s * (W[:, None] * w)[..., None] + up * ((fold * W[:, None] * np.abs(w)) + sg * thick * np.sqrt(np.clip(1 - w * w, 0, 1)) * np.minimum(1, 6 * np.minimum(u, 1 - u))[:, None])[..., None])
    V = np.vstack([t.reshape(-1, 3) for t in T]); k = n * 15; F = grid(15, n, wrap=False); c = np.broadcast_to(rgb(col), (n, 15, 3)).copy()
    if vein: c = ladder(c, .62 + .22 * np.exp(-(w / .10) ** 2)[None] * np.ones((n, 1)) - .10 * (np.abs(((u[:, None] * 6 - np.abs(w) * 1.3) % 1) - .5) < .09))
    return mesh(name, V, [np.vstack([F, F[:, ::-1] + k])], np.vstack([c.reshape(-1, 3)] * 2), gloss)


def bloom(c, R, col, heart='#FFC02E', petals=5, face=(0, -.55, .83), name='bloom', plump=.42, spin=0.0, gloss=.7, cup=.12):
    """An open flower at `c`, `R` its half width, looking toward `face`: round plump petals about a button."""
    f = np.asarray(face, float); f /= np.linalg.norm(f); x = np.cross([0, 0, 1.] if abs(f[2]) < .95 else [0, 1., 0], f); x /= np.linalg.norm(x); y = np.cross(f, x); M = np.stack([x, y, f]); out = []; nn = 26; v = np.linspace(1e-3, np.pi - 1e-3, nn); a = np.linspace(0, 2 * np.pi, 2 * nn, endpoint=False); D = np.stack([np.sin(v)[:, None] * np.cos(a), np.sin(v)[:, None] * np.sin(a), np.broadcast_to(-np.cos(v)[:, None], (nn, 2 * nn))], -1).reshape(-1, 3)
    for i in range(petals):
        t = 2 * math.pi * i / petals + math.radians(spin) + math.pi / 2; w = R * math.sin(math.pi / petals) * 1.12; w = min(w, R * .62); E = D * np.array([R * .56, min(w, R * .56), R * .56 * plump]); rad = E[:, 0] / (R * .56); E[:, 2] += cup * R * rad ** 2 + (i % 2) * .02 * R; E[:, 1] *= 1 - .16 * np.clip(-rad, 0, 1); E[:, 0] += R * .52
        ct, st = math.cos(t), math.sin(t); E = np.stack([E[:, 0] * ct - E[:, 1] * st, E[:, 0] * st + E[:, 1] * ct, E[:, 2]], -1); cc = ladder(np.broadcast_to(rgb(col), (len(E), 3)), .62 - .30 * np.clip(-rad, 0, 1) ** 1.5); out.append(mesh(name, E @ M + np.asarray(c, float), grid(2 * nn, nn), cc, gloss))
    out.append(ball(np.asarray(c, float) + f * R * .16, R * .27, heart, name + '.heart', 24, 1.0)); return out


def blades(points, h, col, name='grass', seed=1, lean=.45, w=.085, n=5):
    """Blades of grass, a tuft of `n` at each of `points` (k x 3), about `h` high, each its own tone and lean."""
    r = np.random.default_rng(seed); VV, FF, CC, k = [], [], [], 0; base = rgb(col)
    for p in np.asarray(points, float):
        for j in range(n):
            a = r.uniform(0, 2 * np.pi); L = h * r.uniform(.65, 1.15); d = np.array([math.cos(a), math.sin(a) * .6, 0]); t = np.linspace(0, 1, 6)[:, None]; mid = p + d * (.12 * h) + np.array([0, 0, 1.]) * L * t + d * L * lean * r.uniform(.3, 1.2) * t ** 2; s = np.array([1., 0, 0]) if abs(d[0]) < .8 else np.array([.75, -.66, 0]); W = w * h * (1 - t ** 1.7) + 1e-4; ridge = np.array([0, -1., .25]) * W * .55
            V = np.stack([mid - s * W, mid + ridge, mid + s * W], 1).reshape(-1, 3); VV.append(V); FF.append(grid(3, 6, wrap=False) + k); k += len(V); tone = .62 + r.uniform(-.20, .22); CC.append(ladder(np.broadcast_to(base, (18, 3)), np.repeat(np.linspace(tone - .26, tone + .10, 6), 3)))
    return mesh(name, np.vstack(VV), np.vstack(FF), np.vstack(CC), .25)


# ---------------------------------------------------------------- reliefs: raised patterns on a turned form
def star(x, y, r, points=5, fat=.60, soft=.16):
    """The distance (negative inside) to a plump star of half width `r`, its points and hollows rounded."""
    k = np.pi / points; a = np.abs((np.arctan2(x, y) + k) % (2 * k) - k); q = np.hypot(x, y); R = r * (1 - soft); px, py = q * np.sin(a), q * np.cos(a); ax, ay = R * fat * np.sin(k), R * fat * np.cos(k); dx, dy = ax, ay - R; t = np.clip((px * dx + (py - R) * dy) / (dx * dx + dy * dy), 0, 1); d = np.hypot(px - t * dx, py - R - t * dy); return np.where(ax * (py - R) - (ay - R) * px > 0, d, -d) - r * soft
def disc(x, y, r): return np.hypot(x, y) - r
def heart(x, y, r):
    """The distance to a plump heart about `r` its half width, its tip down."""
    k = r / .92; x = np.abs(x) / k; y = y / k + .62; a = np.hypot(x - .5, y - .85) - .5; q = np.clip((x + y) / 2, 0, None); b = np.where(x + y > 1.35, a, np.minimum(np.hypot(x, y), np.hypot(x - q, y - q) * np.sign(x - y))); return np.where(x + y > 1.35, a, np.maximum(b, -1)) * k
def rosette(x, y, r, petals=5):
    a = np.arctan2(x, y); s = 2 * np.pi / petals; a = (a + s / 2) % s - s / 2; q = np.hypot(x, y); return np.hypot(q * np.sin(a), q * np.cos(a) - r * .56) - r * .46


def plate(mask, ppu, thick, round_, col, at=(0, 0, 0), name='plate', gloss=1.0, step=1, upright=True, metal=0.0, sink=.0):
    """A slab with the outline of `mask` (h x w, 0-1, y down): any silhouette, sign or letter as a plump solid, its edge rounded over
    `round_` units, `thick` deep; `ppu` the mask's pixels a unit, its lower left corner at `at`. Never self-crossing, whatever the outline.
    `col` a colour or an h x w x 3 picture. Standing up facing us (`upright`) or lying on the ground."""
    from scipy import ndimage as nd
    m = np.pad(np.asarray(mask, float)[::step, ::step], 3); h, w = m.shape; ppu = ppu / step; d = nd.distance_transform_edt(m > .5) - nd.distance_transform_edt(m <= .5); d = nd.gaussian_filter(d, .8) / ppu
    k = np.clip(d / round_, 0, 1); z = thick * np.sqrt(np.clip(1 - (1 - k) ** 2, 0, 1)); y, x = np.mgrid[0:h, 0:w]
    # the outermost ring slides onto the outline itself, so the edge is as smooth as the distance
    gy, gx = np.gradient(d * ppu); g = np.hypot(gx, gy) + 1e-6; out = (d < 0) & (d > -1.6 / ppu); X = x + np.where(out, -d * ppu * gx / g, 0); Y = y + np.where(out, -d * ppu * gy / g, 0); keep = d > -1.6 / ppu
    P = np.stack([(X - 3) / ppu, -z - sink, (h - 4 - Y) / ppu], -1) if upright else np.stack([(X - 3) / ppu, (h - 4 - Y) / ppu, z + sink], -1); F = grid(w, h, wrap=False); ok = keep.ravel()[F].all(1); F = F[ok]; used = np.unique(F); new = np.full(h * w, -1); new[used] = np.arange(len(used))
    c = col
    if not isinstance(col, str): c = np.pad(np.asarray(col, float)[::step, ::step], ((3, 3), (3, 3), (0, 0)), 'edge').reshape(-1, 3)[used]
    F = new[F]; F = F if upright else F[:, ::-1]; return mesh(name, P.reshape(-1, 3)[used] + np.asarray(at, float), F[:, ::-1], c, gloss, metal=metal)


def lettering(text, font, height, ppu=150):
    """`text` as a mask (h x w) with its letters `height` units tall, and where its writing starts: (mask, left, base) in units."""
    from PIL import Image, ImageDraw, ImageFont
    f = ImageFont.truetype(font, int(height * ppu * 1.36)); l, t, r, b = f.getbbox(text); pad = int(ppu * .5); im = Image.new('L', (r - l + 2 * pad, b - t + 2 * pad)); ImageDraw.Draw(im).text((pad - l, pad - t), text, font=f, fill=255); asc = f.getbbox('E')[3] - t; return np.asarray(im) / 255., -pad / ppu, -(im.height - pad - asc) / ppu


def swell(mask, by):
    """The mask grown by `by` pixels all round, corners rounded."""
    from scipy import ndimage as nd
    return (nd.distance_transform_edt(np.asarray(mask) <= .5) < by).astype(float)
