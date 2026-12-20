"""Flow loops: a per-pixel light effect over a still picture, baked offline into a seamless loop of overlay frames that the game
draws over the unchanged picture (no shader on the phone). The first one is the owner's water over the Earth Day pond (his
PondFlow.shader of 2026-12-20, pond_v5.py, bake_earthday_pond.py); the principle is kept for other animations (README.md).

The effect: for each pixel of colour c (the picture's sRGB bytes / 255) a value v, and the pixel becomes
    lerp(c, W, v)    for v > 0 (brightened toward the colour W),
    c * (1 + v)      for v < 0 (darkened),
which is exactly c * (1 - a) + k * a, an overlay of colour k and opacity a drawn over the picture: k = W, a = v for v > 0, k = black,
a = -v for v < 0 (a clamped to 1; over a half-transparent pixel the overlay's opacity is a times the pixel's alpha, which is exact
on opaque pixels and close on the picture's soft edge). So each phase of the loop is one RGBA overlay (straight alpha), and the game
draws the picture, then the overlay of the current phase, cross-fading between neighbouring frames for smooth motion.

A value module (a .py file, loaded by its path) defines:
    value(px, py, rgb, t) -> v      the effect, vectorised over arrays of the gated pixels: px, py the pixel centres (x + 0.5,
                                    y + 0.5) in the picture's own pixels (y down), rgb their colours (sRGB / 255, shape (n, 3)), t
                                    the loop's time in radians, 0 .. 2 pi (seamless when every time term is an integer multiple of t);
    gate(px, py, rgb, alpha) -> mask (optional) the pixels the effect touches at all (default: alpha > 0);
    WHITE (optional, default (1, 1, 1)) the colour W it brightens toward;
    shaded(rgb, v, white) (optional) the exact result, for the review (default: the formula above, clamped to 0 .. 1).

bake() evaluates it at FRAMES phases t = 2 pi k / FRAMES, crops every frame to the union box of the pixels any frame touches (whole
picture pixels, rounded outwards), scales it by SCALE (Lanczos on premultiplied float colour), and writes the frames as lossy WebP
with alpha (PREFIX-001.webp on, straight alpha). With a review folder it also writes PREFIX's overlay video (the decoded frames
stretched back over the picture, as the game draws them), a side-by-side video (those | the exact effect computed at native size)
and side-by-side stills of chosen phases (ffmpeg on the PATH for the videos).

Usage: python3 -I tools/water-flow/flow.py PICTURE MODULE OUT_PREFIX [--frames 96] [--scale 0.5625] [--quality 60]
       [--alpha-quality 70] [--seconds 6] [--review DIR] [--stills 0,17,50]
"""
import argparse, glob, hashlib, importlib.util, os, shutil, subprocess, tempfile
import numpy as np
from PIL import Image

# The review's backdrop under a picture's transparent parts (a lawn green).
REVIEW_BACKDROP = (0.40, 0.58, 0.32)


def load_module(path):
    spec = importlib.util.spec_from_file_location('flow_value_' + os.path.splitext(os.path.basename(path))[0], path)
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


def load_picture(path):
    """The picture as float64 RGBA, 0 .. 1 (its sRGB bytes / 255, straight alpha)."""
    return np.asarray(Image.open(path).convert('RGBA'), dtype=np.float64) / 255.0


class Field:
    """The picture's gated pixels, evaluated phase by phase."""

    def __init__(self, rgba, module):
        self.rgba = rgba
        self.module = module
        h, w = rgba.shape[:2]
        yy, xx = np.mgrid[0:h, 0:w]
        px, py = xx + 0.5, yy + 0.5
        rgb, alpha = rgba[..., :3], rgba[..., 3]
        gate = getattr(module, 'gate', None)
        self.mask = gate(px, py, rgb, alpha) if gate else alpha > 0
        self.px, self.py, self.rgb, self.alpha = px[self.mask], py[self.mask], rgb[self.mask], alpha[self.mask]
        self.white = np.asarray(getattr(module, 'WHITE', (1.0, 1.0, 1.0)), dtype=np.float64)

    def value(self, t):
        """v for every gated pixel."""
        return self.module.value(self.px, self.py, self.rgb, t)

    def overlay(self, t):
        """The overlay at native size: (alpha HxW, colour HxWx3), straight, float64."""
        h, w = self.rgba.shape[:2]
        v = self.value(t)
        alpha = np.zeros((h, w))
        colour = np.zeros((h, w, 3))
        alpha[self.mask] = np.minimum(np.abs(v), 1.0) * self.alpha
        colour[self.mask] = np.where((v > 0)[:, None], self.white, 0.0)
        return alpha, colour

    def exact(self, t):
        """The effect's own result at native size (RGB, float), the untouched pixels as they are."""
        v = self.value(t)
        out = self.rgba[..., :3].copy()
        shaded = getattr(self.module, 'shaded', None)
        if shaded:
            out[self.mask] = shaded(self.rgb, v, self.white)
        else:
            vp = np.maximum(0.0, v)[:, None]
            out[self.mask] = np.clip((self.rgb + (self.white - self.rgb) * vp) * (1.0 + np.minimum(0.0, v))[:, None], 0.0, 1.0)
        return out


def composite(rgb, overlay_alpha, overlay_colour):
    """The overlay drawn over a colour (straight alpha, float)."""
    a = overlay_alpha[..., None]
    return rgb * (1.0 - a) + overlay_colour * a


def quantise(alpha, colour):
    """8-bit straight RGBA, the colour cleared where the alpha rounds to 0."""
    a8 = np.clip(np.round(alpha * 255.0), 0, 255).astype(np.uint8)
    c8 = np.clip(np.round(colour * 255.0), 0, 255).astype(np.uint8)
    c8[a8 == 0] = 0
    return np.dstack([c8, a8])


def scaled(alpha, colour, size):
    """Lanczos on premultiplied float colour to size (w, h), back to straight."""
    def resize(channel):
        return np.asarray(Image.fromarray(channel.astype(np.float32), 'F').resize(size, Image.LANCZOS), dtype=np.float64)
    a = np.clip(resize(alpha), 0.0, 1.0)
    pre = np.dstack([resize(colour[..., i] * alpha) for i in range(3)])
    col = np.where(a[..., None] > 1e-6, np.clip(pre / np.maximum(a, 1e-6)[..., None], 0.0, 1.0), 0.0)
    return a, col


def sha(path):
    with open(path, 'rb') as f:
        return hashlib.sha256(f.read()).hexdigest()


def bake(picture, module_path, prefix, frames=96, scale=0.5625, quality=60, alpha_quality=70, seconds=6.0, review=None,
         stills=(), log=print):
    """Bakes the loop; returns its record (crop in picture pixels, frames, size, bytes, quality)."""
    module = load_module(module_path)
    rgba = load_picture(picture)
    field = Field(rgba, module)
    h, w = rgba.shape[:2]
    phases = [2.0 * np.pi * k / frames for k in range(frames)]

    # Seamless: the loop's end is its start.
    seam = float(np.abs(field.value(0.0) - field.value(2.0 * np.pi)).max()) if field.mask.any() else 0.0
    if seam > 1e-9:
        raise SystemExit('the effect is not periodic in 2 pi (max difference %g)' % seam)

    # The union box of every pixel any frame shows (its 8-bit alpha over 0).
    shown = np.zeros((h, w), dtype=bool)
    for t in phases:
        alpha, _ = field.overlay(t)
        shown |= np.round(alpha * 255.0) > 0
    ys, xs = np.nonzero(shown)
    if not len(xs):
        raise SystemExit('the effect shows nothing')
    cx, cy, cw, ch = int(xs.min()), int(ys.min()), int(xs.max()) + 1 - int(xs.min()), int(ys.max()) + 1 - int(ys.min())
    fw, fh = max(1, int(round(cw * scale))), max(1, int(round(ch * scale)))

    out_dir = os.path.dirname(os.path.abspath(prefix))
    stem = os.path.basename(prefix)
    os.makedirs(out_dir, exist_ok=True)
    with tempfile.TemporaryDirectory() as tmp:
        made = []
        for k, t in enumerate(phases):
            alpha, colour = field.overlay(t)
            a, c = scaled(alpha[cy:cy + ch, cx:cx + cw], colour[cy:cy + ch, cx:cx + cw], (fw, fh))
            path = os.path.join(tmp, '%s-%03d.webp' % (stem, k + 1))
            Image.fromarray(quantise(a, c), 'RGBA').save(path, 'WEBP', quality=quality, alpha_quality=alpha_quality, method=6)
            made.append(path)
        for old in glob.glob(os.path.join(out_dir, stem + '-[0-9][0-9][0-9].webp')):
            os.remove(old)
        for path in made:
            shutil.move(path, os.path.join(out_dir, os.path.basename(path)))
    files = [os.path.join(out_dir, '%s-%03d.webp' % (stem, k + 1)) for k in range(frames)]
    total = sum(os.path.getsize(p) for p in files)
    record = {'picture': (w, h), 'crop': (cx, cy, cw, ch), 'frames': frames, 'seconds': seconds, 'frame_size': (fw, fh),
              'scale': scale, 'quality': quality, 'alpha_quality': alpha_quality, 'bytes': total, 'files': files}
    log('%s-NNN.webp %d frames %d x %d from the crop %d, %d, %d x %d of %d x %d (scale %g), WebP %d / alpha %d, %.2f MB'
        % (stem, frames, fw, fh, cx, cy, cw, ch, w, h, scale, quality, alpha_quality, total / 1e6))
    log('  source', sha(picture))
    log('  first frame', sha(files[0]), 'last', sha(files[-1]))
    if review:
        write_review(field, record, review, stem, stills, log)
    return record


def decoded_overlay(path, crop, size):
    """A baked frame decoded and stretched back over its crop (bilinear on premultiplied colour, as a GPU samples it)."""
    cx, cy, cw, ch = crop
    a8 = np.asarray(Image.open(path).convert('RGBA'), dtype=np.float64) / 255.0
    alpha, colour = a8[..., 3], a8[..., :3]

    def resize(channel):
        return np.asarray(Image.fromarray(channel.astype(np.float32), 'F').resize((cw, ch), Image.BILINEAR), dtype=np.float64)
    a = np.clip(resize(alpha), 0.0, 1.0)
    pre = np.dstack([resize(colour[..., i] * alpha) for i in range(3)])
    full_a = np.zeros(size[::-1])
    full_c = np.zeros(size[::-1] + (3,))
    full_a[cy:cy + ch, cx:cx + cw] = a
    full_c[cy:cy + ch, cx:cx + cw] = np.where(a[..., None] > 1e-6, np.clip(pre / np.maximum(a, 1e-6)[..., None], 0, 1), 0)
    return full_a, full_c


def over_backdrop(rgb, alpha):
    return rgb * alpha[..., None] + np.asarray(REVIEW_BACKDROP) * (1.0 - alpha[..., None])


def to_image(rgb, width=None):
    img = Image.fromarray(np.clip(np.round(rgb * 255.0), 0, 255).astype(np.uint8), 'RGB')
    if width and img.width != width:
        img = img.resize((width, max(1, round(img.height * width / img.width))), Image.LANCZOS)
    return img


def write_review(field, record, folder, stem, stills, log):
    """The review: the game's look (the baked frames over the picture), the same beside the exact effect, and stills."""
    os.makedirs(folder, exist_ok=True)
    rgba = field.rgba
    h, w = rgba.shape[:2]
    frames = record['frames']
    crop = record['crop']
    width = record['frame_size'][0] * w // crop[2]
    with tempfile.TemporaryDirectory() as tmp:
        for k in range(frames):
            t = 2.0 * np.pi * k / frames
            oa, oc = decoded_overlay(record['files'][k], crop, (w, h))
            game = to_image(over_backdrop(composite(rgba[..., :3], oa, oc), rgba[..., 3]), width)
            exact = to_image(over_backdrop(field.exact(t), rgba[..., 3]), width)
            side = Image.new('RGB', (game.width * 2 + 8, game.height), (255, 255, 255))
            side.paste(game, (0, 0))
            side.paste(exact, (game.width + 8, 0))
            for loop in range(2):
                game.save(os.path.join(tmp, 'g%04d.png' % (loop * frames + k)))
                side.save(os.path.join(tmp, 's%04d.png' % (loop * frames + k)))
            if k in stills:
                # The still: native size, the crop with a margin, the baked look | the exact effect.
                x0, y0 = max(0, crop[0] - 16), max(0, crop[1] - 16)
                x1, y1 = min(w, crop[0] + crop[2] + 16), min(h, crop[1] + crop[3] + 16)
                g = to_image(over_backdrop(composite(rgba[..., :3], oa, oc), rgba[..., 3])[y0:y1, x0:x1])
                e = to_image(over_backdrop(field.exact(t), rgba[..., 3])[y0:y1, x0:x1])
                still = Image.new('RGB', (g.width * 2 + 8, g.height), (255, 255, 255))
                still.paste(g, (0, 0))
                still.paste(e, (g.width + 8, 0))
                path = os.path.join(folder, '%s-compare-%02d.png' % (stem, k))
                still.save(path)
                log('  still', path)
        rate = '%g' % (frames / record['seconds'])
        for pattern, name in (('g%04d.png', stem + '-overlay.mp4'), ('s%04d.png', stem + '-compare.mp4')):
            path = os.path.join(folder, name)
            subprocess.run(['ffmpeg', '-v', 'error', '-y', '-framerate', rate, '-i', os.path.join(tmp, pattern),
                            '-vf', 'pad=ceil(iw/2)*2:ceil(ih/2)*2', '-c:v', 'libx264', '-crf', '18', '-pix_fmt', 'yuv420p', path],
                           check=True)
            log('  review', path)


def main():
    ap = argparse.ArgumentParser(description=__doc__.split('\n\n')[0])
    ap.add_argument('picture')
    ap.add_argument('module')
    ap.add_argument('prefix')
    ap.add_argument('--frames', type=int, default=96)
    ap.add_argument('--scale', type=float, default=0.5625)
    ap.add_argument('--quality', type=int, default=60)
    ap.add_argument('--alpha-quality', type=int, default=70)
    ap.add_argument('--seconds', type=float, default=6.0)
    ap.add_argument('--review')
    ap.add_argument('--stills', default='')
    args = ap.parse_args()
    stills = tuple(int(s) for s in args.stills.split(',') if s.strip())
    bake(args.picture, args.module, args.prefix, args.frames, args.scale, args.quality, args.alpha_quality, args.seconds,
         args.review, stills)


if __name__ == '__main__':
    main()
