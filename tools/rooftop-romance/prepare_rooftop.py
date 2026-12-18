"""Rooftop Romance's pictures and scene (the owner's Rooftop_Romance_Full.zip of 2026-12-18: "Bloomlings · Rooftop Romance v1",
a terrace for 14 February assembled in 20 steps; the plan's Bloom Makeover, catalogue game 23, addendum 02 §3), prepared for the
event's page (RooftopRomanceLook and RooftopScene in the kit).

The originals stay in tools/rooftop-romance/source/ (source data, never APK assets), as the owner's zip had them: README.md (the
owner's assembly rules), scene.json (the 862 x 1825 scene: the 20 steps' names and 33 layers, each its picture, step, until,
box, flip, contact shadow and z), png/ (17 sprites with a 3 px transparent margin and the two full-scene backgrounds, day.png and
night.png), Rooftop_Assembly.png (the owner's assembled scene, a reference to check against; never a game layer), and
owner-hand.png, owner-heart.png, owner-chest.png and owner-grand-chest.png (his pointing glove, heart and two chests sent
the same day after the first look). The zip's
two HTML demos and its start and final renders are not kept: they embed the same pictures. Here:

1. each sprite is resized as a whole (Lanczos on premultiplied colour, its transparent margin kept in proportion, since the
   layers' boxes count it) to at most RESOLUTION times the biggest box it is drawn in, never larger than it came;
2. the day and the night are saved as opaque JPEGs at their own size;
3. each contact shadow is baked once for every sprite and radius (the README: "a copy of the alpha mask under the object, tinted
   #431321, 50 % opacity, moved down by r, Gaussian sigma r"): the sprite's alpha at its first layer's size times SHADOW_SCALE,
   padded by 3 sigma, blurred, at half opacity in the tint; the page moves it down by r and scales it to each layer's box;
4. Home's bubble is the owner's dinner for two, drawn from his layers at step 19 (the chairs, the table under its linen, the
   plates, the glasses, the bouquet, the candles and the gift), cut to its box;
5. RooftopScene.cs (the kit) is written from scene.json: the scene's size and every layer in z order with its picture, step,
   until, box, flip, shadow and its baked shadow's picture and padding.

Writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/rooftop-*.png, rooftop-day.jpg, rooftop-night.jpg,
rooftop-shadow-*.png, rooftop-hand.png, rooftop-heart.png, rooftop-chest.png, rooftop-grand-chest.png and bubble-rooftop.png, and client/Assets/Bloomlings/UI/Design/RooftopScene.cs, and prints their sizes
and hashes for the source record.

Usage: python3 -I tools/rooftop-romance/prepare_rooftop.py
"""
import hashlib, json, math, os
import numpy as np
from PIL import Image, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
SRC = os.path.join(HERE, 'source')
DECOR = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor')
SCENE_CS = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'UI', 'Design', 'RooftopScene.cs')
# A sprite's texture: at most this many times the biggest box (scene px) it is drawn in (a phone draws the scene about 1.25x).
RESOLUTION = 3.0
# A shadow's picture: this many pixels a scene pixel (it is blurred anyway).
SHADOW_SCALE = 1.5
SHADOW_TINT = (0x43, 0x13, 0x21)
SHADOW_OPACITY = 0.5
# The owner's pictures of 2026-12-18 sent after the first look (the hand pointing in the circle where a piece goes, the hearts'
# icon, a chapter's blue chest and the crowned grand chest): its source, its output and its width.
ICONS = [
    ('owner-hand.png', 'rooftop-hand.png', 256),
    ('owner-heart.png', 'rooftop-heart.png', 192),
    ('owner-chest.png', 'rooftop-chest.png', 256),
    ('owner-grand-chest.png', 'rooftop-grand-chest.png', 320),
]
# The bubble: the dinner for two's layers, drawn at this scale and fitted to this width.
BUBBLE_LAYERS = ['chair_12', 'chair_13', 'linen_15', 'roses_16', 'glass_17', 'glass_18', 'candle_19', 'candle_20', 'plate_21',
                 'plate_22', 'gift_23']
BUBBLE_SCALE = 2.0
BUBBLE_WIDTH = 512


def sha(path):
    with open(path, 'rb') as f:
        return hashlib.sha256(f.read()).hexdigest()


def premultiplied(rgba):
    pre = rgba.astype(np.float64)
    pre[..., :3] *= pre[..., 3:4] / 255.0
    return Image.fromarray(np.uint8(np.round(pre)), 'RGBA')


def straight(img):
    a = np.asarray(img, dtype=np.float64)
    al = a[..., 3:4] / 255.0
    a[..., :3] = np.where(al > 1e-4, a[..., :3] / np.maximum(al, 1e-4), 0.0)
    a = np.clip(np.round(a), 0, 255).astype(np.uint8)
    a[a[..., 3] < 2] = 0
    return a


def resize(rgba, width, height):
    """Lanczos on premultiplied colour, back to straight alpha."""
    return straight(premultiplied(rgba).resize((width, height), Image.LANCZOS))


def name_of(asset):
    return os.path.splitext(os.path.basename(asset))[0]


def cs_float(v):
    s = ('%.4f' % v).rstrip('0').rstrip('.')
    return s + 'f'


def main():
    with open(os.path.join(SRC, 'scene.json'), encoding='utf-8') as f:
        scene = json.load(f)
    layers = sorted(scene['layers'], key=lambda l: l['z'])
    os.makedirs(DECOR, exist_ok=True)

    # 1. The sprites, each at most RESOLUTION times its biggest box.
    sprites = sorted({name_of(l['asset']) for l in layers} - {'day', 'night'})
    for name in sprites:
        src = os.path.join(SRC, 'png', name + '.png')
        rgba = np.asarray(Image.open(src).convert('RGBA')).copy()
        h0, w0 = rgba.shape[:2]
        uses = [l for l in layers if name_of(l['asset']) == name]
        mw = max(l['w'] for l in uses)
        mh = max(l['h'] for l in uses)
        k = min(1.0, max(RESOLUTION * mw / w0, RESOLUTION * mh / h0))
        w, h = max(1, int(round(w0 * k))), max(1, int(round(h0 * k)))
        out = resize(rgba, w, h) if (w, h) != (w0, h0) else rgba
        path = os.path.join(DECOR, 'rooftop-' + name + '.png')
        Image.fromarray(out, 'RGBA').save(path, optimize=True)
        print('rooftop-%s.png' % name, w, 'x', h, 'from', w0, 'x', h0)
        print('  source', sha(src))
        print('  output', sha(path))

    # 1b. The owner's hand, heart and chests: the faint noise round them cleared, cut to their alpha box, resized.
    for src_name, out_name, width in ICONS:
        src = os.path.join(SRC, src_name)
        rgba = np.asarray(Image.open(src).convert('RGBA')).copy()
        rgba[rgba[..., 3] < 8] = 0
        ys, xs = np.nonzero(rgba[..., 3] > 0)
        part = rgba[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
        width = min(width, part.shape[1])
        height = int(round(part.shape[0] * width / part.shape[1]))
        out = resize(part, width, height)
        path = os.path.join(DECOR, out_name)
        Image.fromarray(out, 'RGBA').save(path, optimize=True)
        print(out_name, width, 'x', height, 'from', src_name, rgba.shape[1], 'x', rgba.shape[0])
        print('  source', sha(src))
        print('  output', sha(path))

    # 2. The day and the night.
    for name in ('day', 'night'):
        src = os.path.join(SRC, 'png', name + '.png')
        rgb = Image.open(src).convert('RGB')
        path = os.path.join(DECOR, 'rooftop-' + name + '.jpg')
        rgb.save(path, quality=90, optimize=True, progressive=False)
        print('rooftop-%s.jpg' % name, rgb.width, 'x', rgb.height)
        print('  source', sha(src))
        print('  output', sha(path))

    # 3. The contact shadows: one a sprite and radius, at its first layer's size.
    shadows = {}
    for l in layers:
        r = l['shadow']
        name = name_of(l['asset'])
        if r <= 0 or (name, r) in shadows:
            continue
        rgba = np.asarray(Image.open(os.path.join(SRC, 'png', name + '.png')).convert('RGBA'))
        w, h = int(round(l['w'] * SHADOW_SCALE)), int(round(l['h'] * SHADOW_SCALE))
        sigma = r * SHADOW_SCALE
        pad = int(math.ceil(3 * sigma)) + 1
        alpha = Image.fromarray(rgba[..., 3]).resize((w, h), Image.LANCZOS)
        canvas = Image.new('L', (w + 2 * pad, h + 2 * pad), 0)
        canvas.paste(alpha, (pad, pad))
        blurred = np.asarray(canvas.filter(ImageFilter.GaussianBlur(sigma)), dtype=np.float64)
        out = np.zeros((canvas.height, canvas.width, 4), dtype=np.uint8)
        out[..., 0], out[..., 1], out[..., 2] = SHADOW_TINT
        out[..., 3] = np.clip(np.round(blurred * SHADOW_OPACITY), 0, 255).astype(np.uint8)
        pic = 'rooftop-shadow-%s-%d' % (name, r)
        path = os.path.join(DECOR, pic + '.png')
        Image.fromarray(out, 'RGBA').save(path, optimize=True)
        shadows[(name, r)] = (pic, pad / w, pad / h)
        print(pic + '.png', out.shape[1], 'x', out.shape[0], 'for', l['id'], 'sigma', sigma)
        print('  output', sha(path))

    # 4. Home's bubble: the dinner for two at step 19.
    chosen = [l for l in layers if l['id'] in BUBBLE_LAYERS]
    left = min(l['x'] for l in chosen)
    top = min(l['y'] for l in chosen)
    right = max(l['x'] + l['w'] for l in chosen)
    bottom = max(l['y'] + l['h'] for l in chosen)
    s = BUBBLE_SCALE
    canvas = Image.new('RGBA', (int(math.ceil((right - left) * s)), int(math.ceil((bottom - top) * s))), (0, 0, 0, 0))
    acc = np.zeros((canvas.height, canvas.width, 4), dtype=np.float64)
    for l in chosen:
        rgba = np.asarray(Image.open(os.path.join(SRC, 'png', name_of(l['asset']) + '.png')).convert('RGBA'))
        w, h = int(round(l['w'] * s)), int(round(l['h'] * s))
        part = np.asarray(premultiplied(rgba).resize((w, h), Image.LANCZOS), dtype=np.float64)
        if l['flip']:
            part = part[:, ::-1]
        x, y = int(round((l['x'] - left) * s)), int(round((l['y'] - top) * s))
        x0, y0 = max(0, x), max(0, y)
        x1, y1 = min(canvas.width, x + w), min(canvas.height, y + h)
        src = part[y0 - y:y1 - y, x0 - x:x1 - x]
        a = src[..., 3:4] / 255.0
        acc[y0:y1, x0:x1] = src + acc[y0:y1, x0:x1] * (1.0 - a)
    pre = Image.fromarray(np.uint8(np.clip(np.round(acc), 0, 255)), 'RGBA')
    full = straight(pre)
    ys, xs = np.nonzero(full[..., 3] > 0)
    full = full[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    bh = int(round(full.shape[0] * BUBBLE_WIDTH / full.shape[1]))
    bubble = resize(full, BUBBLE_WIDTH, bh)
    path = os.path.join(DECOR, 'bubble-rooftop.png')
    Image.fromarray(bubble, 'RGBA').save(path, optimize=True)
    print('bubble-rooftop.png', BUBBLE_WIDTH, 'x', bh, 'from', ', '.join(BUBBLE_LAYERS))
    print('  output', sha(path))

    # 5. The kit's scene data.
    rows = []
    for l in layers:
        name = name_of(l['asset'])
        picture = 'rooftop-' + name
        until = 'null' if l['until'] is None else str(l['until'])
        shadow = shadows.get((name, l['shadow']))
        if shadow:
            sh = '"%s", %s, %s' % (shadow[0], cs_float(shadow[1]), cs_float(shadow[2]))
        else:
            sh = 'null, 0f, 0f'
        rows.append('            new RooftopLayer("%s", "%s", %d, %s, %s, %s, %s, %s, %s, %d, %s),' % (
            l['id'], picture, l['step'], until, cs_float(l['x']), cs_float(l['y']), cs_float(l['w']), cs_float(l['h']),
            'true' if l['flip'] else 'false', l['shadow'], sh))
    text = '''// <auto-generated>
// Written by tools/rooftop-romance/prepare_rooftop.py from the owner's scene.json (tools/rooftop-romance/source/); run it again
// after the scene changes instead of editing this file.
// </auto-generated>
namespace Bloomlings.Client.UI.Design
{
    /// <summary>The owner's Rooftop Romance scene (<see cref="RooftopLayer"/>): its size and its layers in z order.</summary>
    public static partial class RooftopScene
    {
        /// <summary>The scene's size in its own pixels, scaled as a whole on the page.</summary>
        public const float Width = %(width)sf, Height = %(height)sf;

        /// <summary>The steps, the empty terrace (0) to the surprise (%(last)d).</summary>
        public const int Steps = %(steps)d;

        /// <summary>Every layer in z order (the backgrounds first).</summary>
        public static readonly RooftopLayer[] Layers =
        {
%(rows)s
        };
    }
}
''' % {'width': scene['width'], 'height': scene['height'], 'steps': len(scene['steps']), 'last': len(scene['steps']) - 1,
       'rows': '\n'.join(rows)}
    with open(SCENE_CS, 'w', encoding='utf-8', newline='\n') as f:
        f.write(text)
    print('RooftopScene.cs', len(layers), 'layers,', len(scene['steps']), 'steps')


if __name__ == '__main__':
    main()
