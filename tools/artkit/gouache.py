"""Gouache: a toy's passes (`toy.passes`) painted as by hand, in the manner of the owner's Home garden (the owner, 2026-12-27: "as if painted with paints, a little soft, not
licked smooth"): matt colours laid in a few soft tones with strokes that follow the form, a light edge where the sun catches it, no black outline and no white glints, the
contour a little unsteady, everything a touch soft.

    paint       a thing from its passes (h x w x 4, straight sRGB 0-1)
    daub        a finished picture melted into dabs (a Kuwahara filter: what is small runs together, an edge stays)
    strokes     bristle marks along a field of directions, about -1 to 1
    sway        a picture with its lines a little unsteady, as a hand draws them
    field       a wide ground melted into dabs band by band (h x w x 3, 0-255)
    clump       a tuft of soft broad grass, its foot melting into the ground
    flag        a flat stone lying in the ground, lit on its upper edge

Everything is measured in the picture's own pixels; the same passes give the same picture."""
import math, os, sys
import numpy as np
import cv2
from scipy import ndimage as nd
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from toy import SS, halve, ladder, oklab, unlab


def smooth(k): k = np.clip(k, 0, 1); return k * k * (3 - 2 * k)


def _clouds(shape, cell, seed):
    """Soft clouds about `cell` pixels wide, -1 to 1, the same at a place whatever the picture's size."""
    h, w = shape; g = np.random.default_rng(seed).random((96, 96)).astype(np.float32) * 2 - 1; y, x = np.mgrid[0:h, 0:w].astype(np.float32) / cell
    return np.clip(cv2.remap(np.tile(g, (2, 2)), x % 90 + 2, y % 90 + 2, cv2.INTER_CUBIC) * 1.5, -1, 1)


def _pull(f, dx, dy): h, w = f.shape[:2]; y, x = np.mgrid[0:h, 0:w].astype(np.float32); return cv2.remap(f, x + dx.astype(np.float32), y + dy.astype(np.float32), cv2.INTER_LINEAR, borderMode=cv2.BORDER_REFLECT)


def strokes(ux, uy, seed, length=26, width=3.2):
    """Bristle marks `length` long and about `width` wide along the directions (ux, uy) of each place."""
    h, w = ux.shape; r = np.random.default_rng(seed); n = cv2.GaussianBlur(r.random((h, w)).astype(np.float32), (0, 0), width / 2.2); acc, steps = n.copy(), max(3, int(length / 2 / 2))
    for s in (-1, 1):
        x, y = np.zeros((h, w), np.float32), np.zeros((h, w), np.float32)
        for _ in range(steps): x += s * 2 * _pull(ux, x, y); y += s * 2 * _pull(uy, x, y); acc += _pull(n, x, y)
    acc -= cv2.GaussianBlur(acc, (0, 0), width * 4); return np.clip(acc / (acc.std() * 1.7 + 1e-6), -1, 1)


def daub(a, radius=4, sharp=6.0):
    """`a` (h x w x 4, straight) in dabs `radius` wide: each place takes the mean of the calmest of eight sectors round it. Premultiplied, so no edge takes a colour of the air."""
    p = a.astype(np.float32).copy(); p[..., :3] *= p[..., 3:]; k = 2 * radius + 1; y, x = np.mgrid[-radius:radius + 1, -radius:radius + 1].astype(np.float32); r2 = x * x + y * y; g = np.exp(-r2 / (2 * (radius * .55) ** 2)); th = np.arctan2(y, x); num, den = 0, 0
    for i in range(8):
        c = np.cos(th - i * math.pi / 4); w = g * np.clip((c - .55) / .30, 0, 1) * (r2 <= (radius + .3) ** 2); w[radius, radius] = g[radius, radius] * .6; w /= w.sum()
        m = cv2.filter2D(p, -1, w, borderType=cv2.BORDER_CONSTANT); v = np.clip(cv2.filter2D(p * p, -1, w, borderType=cv2.BORDER_CONSTANT) - m * m, 0, None).sum(-1, keepdims=True); q = 1 / (1e-3 + np.sqrt(v)) ** sharp; num = num + m * q; den = den + q
    o = num / den; o[..., :3] /= np.maximum(o[..., 3:], 1e-4); return np.clip(o, 0, 1)


def sway(a, seed, by=1.4, cell=26):
    """Lines a little unsteady: every place moved up to about `by` pixels by two soft clouds."""
    p = a.astype(np.float32).copy(); p[..., :3] *= p[..., 3:]; h, w = p.shape[:2]; y, x = np.mgrid[0:h, 0:w].astype(np.float32)
    o = cv2.remap(p, x + by * _clouds((h, w), cell, seed), y + by * _clouds((h, w), cell, seed + 1), cv2.INTER_CUBIC, borderMode=cv2.BORDER_CONSTANT); o = np.clip(o, 0, 1); o[..., :3] /= np.maximum(o[..., 3:], 1e-4); return np.clip(o, 0, 1)


def _soft_steps(t, at=(.24, .46, .70), wide=.075):
    """A light in a few flat tones that run softly into one another."""
    tones = (.12, .36, .60, .84); o = np.full_like(t, tones[0])
    for a, lo, hi in zip(at, tones, tones[1:]): k = np.clip((t - a) / wide * .5 + .5, 0, 1); o += (hi - lo) * k * k * (3 - 2 * k)
    return o


def paint(q, ppu=100, brush=1.0, flat=.55, edge=1.0, sheen=1.0, dab=2.0, soft=.55, seed=5, **_):
    """The passes as a painted thing. `brush` the bristle marks, `flat` how far the light goes in flat tones, `edge` the lit edge, `sheen` the soft light on glossy things,
    `dab` the dabs' radius and `soft` the last softness, in the picture's pixels at 110 a unit: a thing drawn larger is painted with a larger brush."""
    v, A, c, m, N = (q[k] for k in ('light', 'cover', 'colour', 'mask', 'facing')); S = SS * float(np.clip((ppu / 110) ** .4, .78, 1.6)); shape = A.shape; metal = m[..., 1]
    # the strokes run round the form: across the way it faces
    nx, ny = cv2.GaussianBlur(N[..., 0].astype(np.float32), (0, 0), 3 * S), cv2.GaussianBlur((-.96 * N[..., 2] - .28 * N[..., 1]).astype(np.float32), (0, 0), 3 * S); L = np.hypot(nx, ny); ux, uy = np.where(L > .12, -ny / (L + 1e-6), .94), np.where(L > .12, nx / (L + 1e-6), -.34)
    b1 = strokes(ux, uy, seed, 34 * S, 6.5 * S); b2 = strokes(ux, uy, seed + 1, 20 * S, 2.6 * S); big = _clouds(shape, 58 * S, seed + 2); mid = _clouds(shape, 20 * S, seed + 3)
    t = np.clip((v - .16) / .86, 0, 1) ** .80; t = .5 + (t - .5) * 1.22; t = t * (1 - metal) + metal * np.clip(.5 + 1.1 * (t - .5) + .10 * np.sin(t * 13), 0, 1)
    wet = t + brush * (.052 * b1 + .014 * b2) + .050 * big + .02 * mid; t = (1 - flat) * wet + flat * _soft_steps(np.clip(wet, 0, 1)); t = np.clip(.06 + .90 * t, 0, 1)
    # the pigment itself is never quite even: warmer here, cooler there
    o = oklab(np.clip(c, 0, 1)); C = np.hypot(o[..., 1], o[..., 2]); h = np.arctan2(o[..., 2], o[..., 1]) + .07 * big + .035 * b1 * brush; C = C * (1 + .05 * mid); o = np.stack([o[..., 0] + .012 * mid + .004 * b2 * brush, C * np.cos(h), C * np.sin(h)], -1); out = ladder(np.clip(unlab(o), 0, 1), t)
    # sun and sky: the lit side warm, the shade a breath of violet
    o = oklab(out); lit = np.clip((t - .55) / .4, 0, 1); dim = np.clip((.45 - t) / .4, 0, 1); p = oklab(np.clip(c, 0, 1)); white = np.clip(1 - np.hypot(p[..., 1], p[..., 2]) / .06, 0, 1) * np.clip((p[..., 0] - .72) / .15, 0, 1) * np.clip((.66 - t) / .4, 0, 1)      # white in the shade is lilac, never grey
    o[..., 0] += .035 * white; o[..., 1] += .010 * dim - .003 * lit + .010 * white; o[..., 2] += .020 * lit - .014 * dim - .030 * white; out = unlab(o)
    # a glossy thing's light: broad, soft, in its own colour, drawn out by the brush
    g = cv2.GaussianBlur((np.clip(q['gleam'] * .55, 0, 1.2) * m[..., 0] * A).astype(np.float32), (0, 0), 3.2 * S); k = np.clip((g + .10 * b1 * brush - .16) / .42, 0, 1); k = k * k * (3 - 2 * k) * .52 * sheen; k = k + (1 - k) * smooth((g + .06 * b1 * brush - .50) / .30) * .34 * sheen; pale = ladder(np.clip(c, 0, 1), np.full(shape, 1.0)) * .55 + np.array([1, .985, .93]) * .45; out = out * (1 - k[..., None]) + pale * k[..., None]
    # its edge: caught by the sun above and on the left, sunk in its own deeper tone below; broken by the brush
    solid = A > .5; d = nd.distance_transform_edt(np.pad(solid, 1))[1:-1, 1:-1].astype(np.float32) / S; s = cv2.GaussianBlur(A.astype(np.float32), (0, 0), 2.2 * S); gy, gx = np.gradient(s); G = np.hypot(gx, gy) + 1e-6; sun = np.clip((gx * .55 + gy * .83) / G * .5 + .5, 0, 1); band = np.clip(1 - np.abs(d - 1.3) / 1.5, 0, 1) * np.clip(.75 + .5 * b1, 0, 1)
    hi = (band * (.25 + .75 * sun ** 1.5) * .50 * edge)[..., None]; out = out * (1 - hi) + (ladder(np.clip(c, 0, 1), np.full(shape, .97)) * .75 + np.array([1, .98, .88]) * .25) * hi
    lo = (np.clip(1 - d / 5.0, 0, 1) * (1 - sun) ** 2 * .42 * edge)[..., None]; out = out * (1 - lo) + ladder(np.clip(c, 0, 1), np.full(shape, .16)) * lo
    a = np.dstack([np.clip(out, 0, 1), A]); a = sway(a, seed + 7, .9 * S, 22 * S)
    if dab: a = daub(a, max(2, int(round(dab * S))))
    if soft: p = a.astype(np.float32); p[..., :3] *= p[..., 3:]; p = cv2.GaussianBlur(p, (0, 0), soft * SS * min(1.5, S / SS)); p[..., :3] /= np.maximum(p[..., 3:], 1e-4); a = np.clip(p, 0, 1)
    return halve(a) if SS == 2 else a


# ---------------------------------------------------------------- the ground's own things
def field(rgb, radius=9, sharp=5.0, band=1200):
    """The ground `rgb` (0-255) in dabs `radius` wide, band by band."""
    h = rgb.shape[0]; m = 3 * radius; out = np.empty_like(rgb, np.float32)
    for y in range(0, h, band):
        a, b = max(0, y - m), min(h, y + band + m); p = np.dstack([rgb[a:b].astype(np.float32) / 255, np.ones((b - a, rgb.shape[1]), np.float32)]); p = np.pad(p, ((m, m), (m, m), (0, 0)), mode='reflect')
        out[y:min(h, y + band)] = (daub(p, radius, sharp)[m:-m, m:-m, :3] * 255)[y - a:y - a + band]
    return out


def _soft_shape(P, w, h, k=4, blur=.6):
    from PIL import Image, ImageDraw
    m = Image.new('L', (w * k, h * k)); ImageDraw.Draw(m).polygon([(x * k, y * k) for x, y in P], fill=255); a = np.asarray(m).astype(np.float32) / 255; a = cv2.GaussianBlur(a, (0, 0), blur * k); return cv2.resize(a, (w, h), interpolation=cv2.INTER_AREA)


def clump(r, base, wide, high, light=1.0):
    """A tuft `wide` x `high` pixels, its blades fanning out of the ground of colour `base` (0-255) and lit at their tips: a picture (h x w x 4, 0-1) and its foot."""
    w, h = int(wide * 1.5) + 8, int(high * 1.5) + 8; fx, fy = w / 2, h - 6; o = np.zeros((h, w, 4), np.float32); n = int(r.integers(6, 10)); b = np.asarray(base, float) / 255; lab = oklab(b[None])[0]
    for i in r.permutation(n):
        u = (i + .5) / n * 2 - 1 + r.uniform(-.08, .08); tall = high * (1 - .45 * abs(u) ** 1.6) * r.uniform(.82, 1.12); x0 = fx + u * wide * .34; x1 = fx + u * wide * .62 + r.uniform(-2, 2); y1 = fy - tall; t = wide * r.uniform(.070, .105); mx, my = (x0 + x1) / 2 - u * wide * .04, fy - tall * .55
        a = _soft_shape([(x0 - t, fy + 3), (mx - t * .9, my), (x1, y1), (mx + t * .9, my + 1), (x0 + t, fy + 3)], w, h); y = np.arange(h)[:, None]; g = np.clip((fy - y) / tall, 0, 1); a = a * np.clip(g * 3.2 + .02, 0, 1)
        up = r.uniform(.5, 1.0) * light; tip = unlab(np.clip(lab + [.075 * up, -.012 * up, .045 * up], [0, -.4, -.4], [1, .4, .4])[None])[0]; low = unlab((lab + [-.055, -.018, -.004])[None])[0]; col = low + (tip - low) * (g ** .9)[..., None]
        a = a[..., None]; o[..., :3] = o[..., :3] * (1 - a) + col * a; o[..., 3:] = o[..., 3:] * (1 - a) + a
    o[..., :3] /= np.maximum(o[..., 3:], 1e-4); return np.clip(o, 0, 1), (fx, fy)


def flag(r, wide, high, top=('#F5E2D0', '#CDB4AB'), side='#AC908E', thick=.22):
    """A flat stone `wide` x `high` pixels lying in the ground: a picture (h x w x 4, 0-1) and its middle."""
    m = 14; w, h = int(wide) + 2 * m, int(high * (1 + thick)) + 2 * m; cx, cy = w / 2, m + high / 2; th = np.linspace(0, 2 * np.pi, 72, endpoint=False); e = 2.35; k = 1 + .045 * np.sin(2 * th + r.uniform(0, 6)) + .035 * np.sin(3 * th + r.uniform(0, 6)); ct, st = np.cos(th), np.sin(th)
    P = np.stack([cx + wide / 2 * k * np.sign(ct) * np.abs(ct) ** (2 / e), cy + high / 2 * k * np.sign(st) * np.abs(st) ** (2 / e)], -1); deep = high * thick; seed = int(r.integers(1 << 30))
    lid = _soft_shape(P, w, h); body = np.maximum(lid, _soft_shape(P + (0, deep), w, h)); body = np.maximum(body, _soft_shape(np.vstack([P[:37], (P + (0, deep))[36::-1]]), w, h)); y, x = np.mgrid[0:h, 0:w].astype(np.float32); hexa = lambda s: np.array([int(s[i:i + 2], 16) for i in (1, 3, 5)]) / 255
    lit = np.clip(.60 - .50 * (x - cx) / wide - .60 * (y - cy) / high + .42 * _clouds((h, w), 26, seed) + .12 * _clouds((h, w), 10, seed + 1), 0, 1); lit = .4 * lit + .6 * _soft_steps(lit, (.22, .45, .68), .16); col = hexa(top[1]) + (hexa(top[0]) - hexa(top[1])) * lit[..., None]
    near = np.clip(cv2.GaussianBlur(np.roll(1 - lid, -int(round(deep * .5)), 0), (0, 0), 2.6) * 1.1, 0, 1) * lid; col = col + (hexa(side) - col) * (near * .55)[..., None]       # its shoulder turns down toward us
    rim = np.clip(lid - np.roll(lid, (2, 1), (0, 1)), 0, 1) * .55; col = col + (np.array([1, .955, .89]) - col) * rim[..., None]; s = hexa(side) * (1.04 - .22 * np.clip((y - cy - high * .30) / (deep + high * .2), 0, 1) + .06 * _clouds((h, w), 18, seed + 2))[..., None]
    a = np.dstack([np.clip(s * (1 - lid[..., None]) + col * lid[..., None], 0, 1), body]); return daub(sway(a, seed % 97, 1.0, 20), 2), (cx, cy)
