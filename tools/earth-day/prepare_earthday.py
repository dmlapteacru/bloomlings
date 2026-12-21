"""Earth Day's pictures, scene, water and finale (the owner's Bloomlings_EarthDay_Pond_v5.zip of 2026-12-20: "Bloomlings · День
Земли · Пруд с лотосом", a park restored in 19 steps; the second makeover event after Rooftop Romance), prepared for the event's
page (the kit's EarthDayScene and MakeoverLayer).

The originals stay in tools/earth-day/source/ (source data, never APK assets), as the owner's zip had them: README_RU.md (his
assembly and animation rules), Film_RU.md (the finale's script and Kling prompt), scene.json (the 887 x 1774 scene, version 5: the
19 steps, 85 layers each its id, picture, group, step, until, box, flip, pivot, z and delay, the 12 cleanup items, the four
chests and the event's extra pictures), EarthDayPark.cs.txt (his Unity reference, kept as text so nothing compiles it), Art/ (37
PNG: the three full-scene parks, morning, day and sunset, 25 sprites with a 3 px transparent margin and 9 soft shadow textures),
Extras/ (the sketch of the goal, Home's bubble, the magnifier, the four chests closed and open, his sprout pot and watering can
icons, not used: the owner chose shovels), his renders to check against (Start.png, Final.png, Steps.png, Sprites.png,
Before_After.png; never game layers), EarthDay_Kling_9x16.png (the finished park he gave Kling), finale.mp4 (his Kling finale of the
same day: Sprig waters the sprout on the finished park, 12 s at 24 frames a second with its sound) and owner-shovel.png (the
shovel he sent the same day for the event's currency, saved from its WebP as PNG, the pixels unchanged). The zip's Preview.html
is not kept: it embeds the same pictures. Here:

1. each sprite (and soft shadow texture) is resized as a whole (Lanczos on premultiplied colour, its transparent margin kept in
   proportion, since the layers' boxes count it) to at most RESOLUTION times the biggest box it is drawn in, never larger than it
   came; the wet pond stays at its native 1678 x 839 whatever its box (the water's loop is computed in its native pixels);
2. the three parks are saved as opaque JPEGs at their own size, and the sketch of the goal too (shown under the magnifier);
3. the four chests closed and open, Home's bubble (the planet in leaves), the magnifier and the owner's shovel: the faint noise
   round them (alpha under 8) cleared, cut to their alpha box, resized to their width, never wider than they came;
4. the pond's water (tools/water-flow/bake_earthday_pond.py: his PondFlow.shader ported to numpy, baked into a seamless loop of
   overlay frames drawn over the still pond, playtest/herovideo/earthday-water-NNN.webp);
5. the finale's video (ffmpeg decodes finale.mp4) becomes its frames, resized with Lanczos to FINALE_WIDTH px wide and saved as
   lossy WebP FINALE_QUALITY (playtest/herovideo/earthday-finale-NNN.webp), its last frame the still (earthday-finale-still.jpg)
   and a blurred copy (earthday-finale-blur.jpg, Gaussian sigma FINALE_BLUR), both at the frames' size, and its sound the audio
   track as it came (playtest/audio/earthday-finale.m4a), as Rooftop Romance's finale;
6. EarthDayScene.cs (the kit) is written from scene.json: the scene's size, its last step, the cleanup items, every layer in z order
   (MakeoverLayer) and the finale's and the water's frames.

Writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/earthday-*.png, earthday-morning.jpg, earthday-day.jpg,
earthday-sunset.jpg, earthday-sketch.jpg, earthday-chest-*.png, bubble-earthday.png, earthday-zoom.png, earthday-shovel.png,
earthday-finale-still.jpg and earthday-finale-blur.jpg, playtest/herovideo/earthday-water-NNN.webp and earthday-finale-NNN.webp,
playtest/audio/earthday-finale.m4a and client/Assets/Bloomlings/UI/Design/EarthDayScene.cs, and prints their sizes and hashes
for the source record (ffmpeg on the PATH).

Usage: python3 -I tools/earth-day/prepare_earthday.py [--review DIR]   (DIR: the water's review videos and stills)
"""
import argparse, glob, hashlib, importlib.util, json, os, shutil, subprocess, tempfile
import numpy as np
from PIL import Image, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
SRC = os.path.join(HERE, 'source')
DECOR = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor')
SCENE_CS = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'UI', 'Design', 'EarthDayScene.cs')
PLAYTEST = os.path.join(REPO, 'playtest')
WATER_BAKE = os.path.join(REPO, 'tools', 'water-flow', 'bake_earthday_pond.py')
# A sprite's texture: at most this many times the biggest box (scene px) it is drawn in (a phone draws the scene about 1.22x).
RESOLUTION = 3.0
# The full-scene parks: their picture and the name the game knows them by.
PARKS = {'park_start': 'earthday-morning', 'park_day': 'earthday-day', 'park_sunset': 'earthday-sunset'}
# Kept at its own size whatever its box: the water's loop is computed in its native pixels.
NATIVE = {'pond'}
# The water's layer (the wet pond).
WATER_LAYER = 'pool_wet'
# The chests (scene.json's rewards): each name's width; the grand chest at the end larger.
CHEST_WIDTH = 256
GRAND_CHEST_WIDTH = 320
# The event's pictures: its source, its output and its width.
ICONS = [
    # Home's bubble: the owner's globe of 2026-12-21 ("make it a bubble, with a small bounce and spin"), in place of the
    # pack's planet in leaves (Extras/bubble.png, scene.json's ui.event, kept in the source).
    ('owner-globe.png', 'bubble-earthday.png', 512),
    ('Extras/zoom.png', 'earthday-zoom.png', 192),
    ('owner-shovel.png', 'earthday-shovel.png', 192),
    # The owner's broom and bin of 2026-12-21 (the cleanup swept into the bin in three taps).
    ('owner-broom.png', 'earthday-broom.png', 384),
    ('owner-bin.png', 'earthday-bin.png', 384),
    # The owner's red round back with a curved arrow of 2026-12-21 (the page's back at the footer's left).
    ('owner-back.png', 'back-red.png', 192),
]
# Alpha under this is the faint noise round an icon.
FAINT = 8
# The video at its own width (the owner's word of 2026-12-21: "keep the original size", it looked soft cut to 720 px).
FINALE_WIDTH = 1080
FINALE_QUALITY = 78
FINALE_BLUR = 12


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


def stem_of(path):
    return os.path.splitext(os.path.basename(path))[0]


def picture_of(path):
    stem = stem_of(path)
    return PARKS.get(stem, 'earthday-' + stem.replace('_', '-'))


def cs_float(v):
    s = ('%.4f' % v).rstrip('0').rstrip('.')
    return s + 'f'


def cs_string(s):
    if any(ch in s for ch in '"\\\n\r'):
        raise SystemExit('unexpected character in %r' % s)
    return '"%s"' % s


def icon(src, out_name, width):
    """The faint noise cleared, cut to the alpha box, resized to width (never wider than it came)."""
    rgba = np.asarray(Image.open(src).convert('RGBA')).copy()
    rgba[rgba[..., 3] < FAINT] = 0
    ys, xs = np.nonzero(rgba[..., 3] > 0)
    part = rgba[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    width = min(width, part.shape[1])
    height = int(round(part.shape[0] * width / part.shape[1]))
    out = resize(part, width, height) if (width, height) != (part.shape[1], part.shape[0]) else part
    path = os.path.join(DECOR, out_name)
    Image.fromarray(out, 'RGBA').save(path, optimize=True)
    print(out_name, width, 'x', height, 'from', os.path.relpath(src, SRC), rgba.shape[1], 'x', rgba.shape[0])
    print('  source', sha(src))
    print('  output', sha(path))


def opaque(src, out_name):
    rgb = Image.open(src).convert('RGB')
    path = os.path.join(DECOR, out_name)
    rgb.save(path, quality=90, optimize=True, progressive=False)
    print(out_name, rgb.width, 'x', rgb.height)
    print('  source', sha(src))
    print('  output', sha(path))


def main():
    ap = argparse.ArgumentParser(description=__doc__.split('\n\n')[0])
    ap.add_argument('--review', help="a folder for the water's review videos and stills")
    args = ap.parse_args()
    with open(os.path.join(SRC, 'scene.json'), encoding='utf-8') as f:
        scene = json.load(f)
    layers = sorted(scene['layers'], key=lambda l: l['z'])
    os.makedirs(DECOR, exist_ok=True)

    art = sorted(stem_of(p) for p in glob.glob(os.path.join(SRC, 'Art', '*.png')))
    used = {stem_of(l['file']) for l in layers}
    if [s['step'] for s in scene['steps']] != list(range(1, len(scene['steps']) + 1)):
        raise SystemExit("scene.json's steps are not 1 .. N")
    ids = {l['id'] for l in layers}
    if not set(scene['cleanup']) <= ids or WATER_LAYER not in ids:
        raise SystemExit("scene.json's cleanup or water layer is missing")
    if set(art) != used:
        raise SystemExit('Art and scene.json differ: %s' % sorted(set(art) ^ used))

    # The owner's taller parks of 2026-12-21 (EarthDay_v6_Art.zip: the same park with sky added over it, "so their height is
    # enough"): scene.json still describes the 887 x 1774 park, so the scene grows by the added sky and every layer moves down by it.
    sizes = {Image.open(os.path.join(SRC, 'Art', name + '.png')).size for name in PARKS}
    if len(sizes) != 1:
        raise SystemExit('the parks differ in size: %s' % sorted(sizes))
    park_w, park_h = sizes.pop()
    if park_w != scene['width'] or park_h < scene['height']:
        raise SystemExit('the parks are %d x %d, the scene %d x %d' % (park_w, park_h, scene['width'], scene['height']))
    sky = park_h - scene['height']
    for l in layers:
        if stem_of(l['file']) in PARKS:
            if (l['x'], l['y'], l['w'], l['h']) != (0, 0, scene['width'], scene['height']):
                raise SystemExit('a park layer does not cover the scene: %s' % l['id'])
            l['h'] = park_h
        else:
            l['y'] += sky
    scene['height'] = park_h
    print('the parks', park_w, 'x', park_h, ': the scene grows by', sky, 'of sky over it')

    # 1. The sprites and the soft shadows, each at most RESOLUTION times its biggest box.
    for name in art:
        if name in PARKS:
            continue
        src = os.path.join(SRC, 'Art', name + '.png')
        rgba = np.asarray(Image.open(src).convert('RGBA')).copy()
        h0, w0 = rgba.shape[:2]
        uses = [l for l in layers if stem_of(l['file']) == name]
        mw = max(l['w'] for l in uses)
        mh = max(l['h'] for l in uses)
        k = min(1.0, max(RESOLUTION * mw / w0, RESOLUTION * mh / h0))
        note = ''
        if name in NATIVE:
            note = ' (native kept for the water%s)' % ('' if k >= 1.0 else '; %g times its box would be smaller' % RESOLUTION)
            k = 1.0
        w, h = max(1, int(round(w0 * k))), max(1, int(round(h0 * k)))
        out = resize(rgba, w, h) if (w, h) != (w0, h0) else rgba
        pic = picture_of(src)
        path = os.path.join(DECOR, pic + '.png')
        Image.fromarray(out, 'RGBA').save(path, optimize=True)
        print('%s.png' % pic, w, 'x', h, 'from', w0, 'x', h0, '(box up to %d x %d)%s' % (mw, mh, note))
        print('  source', sha(src))
        print('  output', sha(path))

    # 2. The parks and the sketch.
    for name, pic in PARKS.items():
        opaque(os.path.join(SRC, 'Art', name + '.png'), pic + '.jpg')
    opaque(os.path.join(SRC, scene['ui']['preview']), 'earthday-sketch.jpg')

    # 3. The chests, Home's bubble, the magnifier and the shovel.
    for i, reward in enumerate(scene['rewards']):
        width = GRAND_CHEST_WIDTH if i == len(scene['rewards']) - 1 else CHEST_WIDTH
        icon(os.path.join(SRC, reward['closed']), 'earthday-chest-%s.png' % reward['name'], width)
        icon(os.path.join(SRC, reward['open']), 'earthday-chest-%s-open.png' % reward['name'], width)
    if scene['ui']['event'] != 'Extras/bubble.png' or scene['ui']['view'] != ICONS[1][0]:
        raise SystemExit("scene.json's bubble or magnifier moved")
    for src_name, out_name, width in ICONS:
        icon(os.path.join(SRC, src_name), out_name, width)

    # 4. The pond's water.
    spec = importlib.util.spec_from_file_location('bake_earthday_pond', WATER_BAKE)
    water_bake = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(water_bake)
    water = water_bake.bake(review=args.review)
    pond_layer = next(l for l in layers if l['id'] == WATER_LAYER)
    if stem_of(pond_layer['file']) != stem_of(water_bake.POND) or tuple(water['picture']) != (1678, 839):
        raise SystemExit('the water is not baked over the wet pond at its native size')

    # 5. The finale's video: frames, the still and its blurred copy, the sound.
    video = os.path.join(SRC, 'finale.mp4')
    frames_dir = os.path.join(PLAYTEST, 'herovideo')
    fps = json.loads(subprocess.run(['ffprobe', '-v', 'error', '-select_streams', 'v', '-show_entries', 'stream=avg_frame_rate',
                                     '-of', 'json', video], check=True, capture_output=True).stdout)['streams'][0]['avg_frame_rate']
    num, den = (int(x) for x in fps.split('/'))
    finale_fps = num / den
    with tempfile.TemporaryDirectory() as tmp:
        subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', video, '-fps_mode', 'cfr', '-r', fps, os.path.join(tmp, 'f%03d.png')],
                       check=True)
        raw = sorted(glob.glob(os.path.join(tmp, 'f*.png')))
        if not raw:
            raise SystemExit('the finale video gave no frames')
        made = []

        def sized(path):
            frame = Image.open(path).convert('RGB')
            if frame.width > FINALE_WIDTH:
                frame = frame.resize((FINALE_WIDTH, round(frame.height * FINALE_WIDTH / frame.width)), Image.LANCZOS)
            return frame

        for i, f in enumerate(raw):
            out = os.path.join(tmp, 'earthday-finale-%03d.webp' % (i + 1))
            sized(f).save(out, 'WEBP', quality=FINALE_QUALITY, method=6)
            made.append(out)
        last = sized(raw[-1])
        for old in glob.glob(os.path.join(frames_dir, 'earthday-finale-*.webp')):
            os.remove(old)
        for out in made:
            shutil.move(out, os.path.join(frames_dir, os.path.basename(out)))
    total = sum(os.path.getsize(p) for p in glob.glob(os.path.join(frames_dir, 'earthday-finale-*.webp')))
    print('earthday-finale-NNN.webp', len(raw), 'frames', last.width, 'x', last.height, 'at', finale_fps, 'fps,',
          round(total / 1e6, 1), 'MB')
    print('  source', sha(video))
    still = os.path.join(DECOR, 'earthday-finale-still.jpg')
    last.save(still, quality=90, optimize=True, progressive=False)
    blur = os.path.join(DECOR, 'earthday-finale-blur.jpg')
    last.filter(ImageFilter.GaussianBlur(FINALE_BLUR)).save(blur, quality=88, optimize=True, progressive=False)
    print('earthday-finale-still.jpg and earthday-finale-blur.jpg', last.width, 'x', last.height)
    print('  output', sha(still), sha(blur))
    audio_dir = os.path.join(PLAYTEST, 'audio')
    os.makedirs(audio_dir, exist_ok=True)
    audio = os.path.join(audio_dir, 'earthday-finale.m4a')
    subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', video, '-vn', '-c:a', 'copy', '-map_metadata', '-1', '-fflags', '+bitexact',
                    '-flags:a', '+bitexact', audio], check=True)
    print('earthday-finale.m4a', os.path.getsize(audio), 'bytes')
    print('  output', sha(audio))

    # 6. The kit's scene data.
    rows = []
    for l in layers:
        rows.append('            new MakeoverLayer(%s, %s, %s, %d, %d, %s, %s, %s, %s, %s, %s, %s, %d),' % (
            cs_string(l['id']), cs_string(picture_of(l['file'])), cs_string(l['group']), l['step'], l['until'],
            cs_float(l['x']), cs_float(l['y']), cs_float(l['w']), cs_float(l['h']), 'true' if l['flip'] else 'false',
            cs_float(l['px']), cs_float(l['py']), l['delay']))
    cx, cy, cw, ch = water['crop']
    text = '''// <auto-generated>
// Written by tools/earth-day/prepare_earthday.py from the owner's scene.json (tools/earth-day/source/) and the water's bake
// (tools/water-flow/); run it again after the scene changes instead of editing this file.
// </auto-generated>
namespace Bloomlings.Client.UI.Design
{
    /// <summary>The owner's Earth Day park (<see cref="MakeoverLayer"/>): its size, its steps and its layers in z order.</summary>
    public static partial class EarthDayScene
    {
        /// <summary>The scene's size in its own pixels, scaled as a whole on the page.</summary>
        public const float Width = %(width)sf, Height = %(height)sf;

        /// <summary>The sky the owner's taller parks add over the park of his scene.json (every layer moved down by it); his sketch covers the scene under it.</summary>
        public const float Sky = %(sky)sf;

        /// <summary>The last step, the lotus in flower (the start, the littered park, is step 0).</summary>
        public const int LastStep = %(last)d;

        /// <summary>The finale video's frames (<c>earthday-finale-001</c> on) and their rate (frames a second).</summary>
        public const int FinaleFrames = %(frames)d;

        public const float FinaleFps = %(fps)s;

        /// <summary>The items to clear at step 1, in the owner's order (each with its shadow, the layer <c>id_shadow</c>).</summary>
        public static readonly string[] Cleanup = { %(cleanup)s };

        /// <summary>Each step's own length in milliseconds (the owner's <c>durationMs</c>), step 0 first (0).</summary>
        public static readonly int[] StepMs = { 0, %(step_ms)s };

        /// <summary>Every layer in z order (the parks first).</summary>
        public static readonly MakeoverLayer[] Layers =
        {
%(rows)s
        };

        /// <summary>The layer the water's loop is drawn over (the wet pond, its picture at its native size).</summary>
        public const string WaterLayer = "%(water_layer)s";

        /// <summary>The wet pond's native size: the water's coordinates are its pixels.</summary>
        public const float WaterNativeWidth = %(nw)s, WaterNativeHeight = %(nh)s;

        /// <summary>The area of the pond (native pixels from its top left) each water frame covers, drawn stretched to it.</summary>
        public const float WaterCropX = %(cx)s, WaterCropY = %(cy)s, WaterCropW = %(cw)s, WaterCropH = %(ch)s;

        /// <summary>The water's frames (<c>earthday-water-001</c> on, overlays over the still pond) and the loop they make.</summary>
        public const int WaterFrames = %(water_frames)d;

        public const float WaterSeconds = %(water_seconds)s;
    }
}
''' % {'width': scene['width'], 'height': scene['height'], 'sky': sky, 'last': len(scene['steps']),
       'frames': len(raw), 'fps': cs_float(finale_fps), 'cleanup': ', '.join(cs_string(c) for c in scene['cleanup']),
       'step_ms': ', '.join(str(int(st['durationMs'])) for st in sorted(scene['steps'], key=lambda st: st['step'])),
       'rows': '\n'.join(rows), 'water_layer': WATER_LAYER, 'nw': cs_float(water['picture'][0]), 'nh': cs_float(water['picture'][1]),
       'cx': cs_float(cx), 'cy': cs_float(cy), 'cw': cs_float(cw), 'ch': cs_float(ch), 'water_frames': water['frames'],
       'water_seconds': cs_float(water['seconds'])}
    with open(SCENE_CS, 'w', encoding='utf-8', newline='\n') as f:
        f.write(text)
    print('EarthDayScene.cs', len(layers), 'layers,', len(scene['steps']), 'steps, water crop', cx, cy, cw, ch)


if __name__ == '__main__':
    main()
