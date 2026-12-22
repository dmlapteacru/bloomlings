"""Twig shooting his slingshot (the owner's video of 2026-12-16, AI-made from the owner's still of 2026-12-15: "the animation
of Twig with the slingshot, you can replace it in the game"), prepared as the page's Twig frames (TwigSlingAnimation in
the kit, product/previews/slingshot-skins-2026-12-14/templates/README.md).

The video (724 x 1284, 24 frames a second, 73 frames) stands on the still's flat blue backdrop: Twig from behind at rest
(frame 0 is the still), drawing the band back to his chest and holding it, the release at frame RELEASE (the bands snap
to the fork, sparks at its tips), the follow-through and back to rest. Here:

1. the frames are read with ffmpeg; the video's last pose is not its first (Twig a little to the right, his free arm
   hanging), so RETURN frames are added after it, made by ffmpeg's motion-compensated interpolation from the last frame
   to frame 0: frame 0 is shown at rest between shots, and the shot ends on it without a jump; the SKIP_START frames after
   frame 0, where Twig hardly moves, are left out and the game plays the rest at PLAY_FPS (2026-12-17: faster shots);
2. each frame is keyed as the still is (prepare_twig.key: the blue's projection, the left-over length for the alpha, the
   colour un-mixed, the shadow under the feet kept dark, never blue);
3. the video is cut at its left edge while Twig leans back (the hat and its leaf go out of the picture), so the alpha
   fades in over its first FEATHER pixels instead of ending in a straight line;
4. each frame takes the still's exact place and size on the template's 1120 x 1200 canvas (the video's frame 0 is the
   still at 1284 / 1672 of its size), so Twig stands where the approved still stood; the canvas is written at half size
   (560 x 600, its aspect kept: the page fits a frame to the canvas's box, never bigger than about 470 px wide on a
   phone, and 80 full frames would not fit the playtest's picture cache), premultiplied Lanczos;
5. twig-sling.json: the frames, PLAY_FPS a second, the release frame, the pouch point (where the pouch stands on the
   frame before the release, the acorn's start) and the feet line, in the canvas's px.

Writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/twig-sling.00.png ... and twig-sling.json (the still's are
replaced), and prints the hashes for the source record.

Usage: python3 -I tools/slingshot-skins/prepare_twig_frames.py [video]   (needs ffmpeg on the path)
"""
import glob, hashlib, json, os, shutil, subprocess, sys, tempfile
import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import prepare_twig as still  # noqa: E402  (the key and the still's measurements)

DECOR = still.DECOR
SOURCE = os.path.join(HERE, 'source', 'scene', 'twig-slingshot.mp4')

# The still's height over the video's (the video's frame 0 is the still, 941 x 1672, at 724 x 1284).
STILL_H, VIDEO_H = 1672, 1284
# The release: the first video frame whose bands have snapped forward; the pouch's middle on the frame before it (video px).
RELEASE = 46
POUCH = (395, 785)
# The video's frames a second, and the game's (the owner's word of 2026-12-17 after the phone: "the shots clearly must be
# faster"): played half as fast again, the release 1.1 s after the tap instead of 1.9 s.
FPS = 24
PLAY_FPS = 60
# Since the owner's word of 2026-12-22 (a shot answers at once): a tap enters at frame ENTRY and leaves out the held draw, the frames
# from HOLD_FROM to before HOLD_TO, so the release comes 0.32 s after the tap. The frames are all kept; only their playing changes.
ENTRY, HOLD_FROM, HOLD_TO = 6, 22, 37
# The video's frames after frame 0 left out: Twig hardly moves in them (each less than one level from the last), so a tap
# answers at once.
SKIP_START = 6
# Frames added from the video's last pose back to frame 0 (24 a second: about 0.3 s).
RETURN = 7
# The left edge's fade (video px).
FEATHER = 14
# The blue over the mean of red and green (0-1) from which a pixel fades, and at which it is gone (despill).
SPILL_FROM, SPILL_TO = 0.08, 0.35
# The canvas written at half size.
OUT_W, OUT_H = still.CANVAS_W // 2, still.CANVAS_H // 2


def sha(path):
    with open(path, 'rb') as f:
        return hashlib.sha256(f.read()).hexdigest()


def read_frames(video, work):
    """The video's frames, then the RETURN frames from its last back to its first, as RGB arrays (0-1)."""
    raw = os.path.join(work, 'raw')
    os.makedirs(raw)
    subprocess.run(['ffmpeg', '-loglevel', 'error', '-y', '-i', video, '-vsync', '0', os.path.join(raw, '%03d.png')], check=True)
    files = sorted(glob.glob(os.path.join(raw, '*.png')))
    back_in = os.path.join(work, 'back-in')
    back_out = os.path.join(work, 'back-out')
    os.makedirs(back_in)
    os.makedirs(back_out)
    # The last frame, then frame 0 twice (so the interpolation has a whole step to frame 0), 1 / (RETURN + 1) s apart.
    for i, f in enumerate([files[-1], files[0], files[0]]):
        shutil.copy(f, os.path.join(back_in, '%d.png' % i))
    rate = FPS / (RETURN + 1)
    subprocess.run(['ffmpeg', '-loglevel', 'error', '-y', '-framerate', '%g' % rate, '-i', os.path.join(back_in, '%d.png'),
                    '-vf', 'minterpolate=fps=%d:mi_mode=mci:mc_mode=aobmc:me_mode=bilat:mb_size=16:search_param=64:vsbmc=1' % FPS,
                    os.path.join(back_out, '%02d.png')], check=True)
    between = sorted(glob.glob(os.path.join(back_out, '*.png')))[1:1 + RETURN]
    if len(between) != RETURN:
        raise SystemExit('the interpolation gave %d frames, not %d' % (len(between), RETURN))
    kept = files[:1] + files[1 + SKIP_START:]
    return [np.asarray(Image.open(f).convert('RGB'), dtype=np.float64) / 255.0 for f in kept + between], len(files)


def despill(rgba):
    """The video's colour is blurred over two pixels (4:2:0), so the key leaves a blue rim round Twig, and the interpolated
    frames blue blocks where his arm swings: Twig has no blue (orange, cream, browns, the leaf's green, the bands' yellow),
    so blue over the mean of red and green is the backdrop's. It is taken out of the colour, and where it is strong (a
    backdrop block) out of the alpha too. In place, straight RGBA (0-1)."""
    cap = (rgba[..., 0] + rgba[..., 1]) / 2.0
    over = rgba[..., 2] - cap
    rgba[..., 3] *= 1.0 - np.clip((over - SPILL_FROM) / (SPILL_TO - SPILL_FROM), 0.0, 1.0)
    rgba[..., 2] = np.minimum(rgba[..., 2], cap)


def place(rgba, scale, x0, y0):
    """The keyed frame (straight RGBA, 0-1) scaled and placed on the full canvas, then halved; straight RGBA bytes."""
    pre = rgba.copy()
    pre[..., :3] *= pre[..., 3:4]
    h, w, _ = rgba.shape
    big = Image.fromarray(np.uint8(np.round(pre * 255)), 'RGBA')
    sw, sh = int(round(w * scale)), int(round(h * scale))
    small = np.asarray(big.resize((sw, sh), Image.LANCZOS), dtype=np.float64) / 255.0
    canvas = np.zeros((still.CANVAS_H, still.CANVAS_W, 4))
    sx0, sy0 = max(0, -x0), max(0, -y0)
    dx0, dy0 = max(0, x0), max(0, y0)
    cw = min(sw - sx0, still.CANVAS_W - dx0)
    ch = min(sh - sy0, still.CANVAS_H - dy0)
    canvas[dy0:dy0 + ch, dx0:dx0 + cw] = small[sy0:sy0 + ch, sx0:sx0 + cw]
    half = Image.fromarray(np.uint8(np.round(canvas * 255)), 'RGBA').resize((OUT_W, OUT_H), Image.LANCZOS)
    out = np.asarray(half, dtype=np.float64) / 255.0
    a = out[..., 3:4]
    out[..., :3] = np.where(a > 1e-4, out[..., :3] / np.maximum(a, 1e-4), 0.0)
    out = np.clip(out, 0.0, 1.0)
    out[out[..., 3] < 2 / 255.0] = 0.0
    return Image.fromarray(np.uint8(np.round(out * 255)), 'RGBA')


def clean_edge(img, reach=3):
    """The thin half-clear rim of the figure in the figure's own colours: the key leaves dark and white dashes in it, which show on
    a bright lawn. Each half-clear pixel within `reach` of the solid figure takes the colour of the nearest solid pixel a little
    inside; what is broad and half clear (the shadow at the feet, an arm's blur) keeps its own."""
    from scipy import ndimage
    a = np.asarray(img).copy()
    alpha = a[..., 3]
    solid = ndimage.binary_opening(alpha >= 250, iterations=1)
    inner = ndimage.binary_erosion(solid, iterations=2)
    core = inner | (solid & ~ndimage.binary_dilation(inner, iterations=3))   # what is too thin to have an inside keeps itself
    half = (alpha > 0) & ~solid
    broad = ndimage.binary_dilation(ndimage.binary_opening(half, structure=np.ones((5, 5))), iterations=1)
    near = ndimage.distance_transform_edt(~solid) <= reach
    rim = ((half & near & ~broad) | (solid & ~core & (ndimage.distance_transform_edt(solid) <= 1.0)))
    _, (iy, ix) = ndimage.distance_transform_edt(~core, return_indices=True)
    a[..., :3][rim] = a[iy, ix][..., :3][rim]
    return Image.fromarray(a, 'RGBA')


def main():
    video = sys.argv[1] if len(sys.argv) > 1 else SOURCE
    with tempfile.TemporaryDirectory() as work:
        frames, shot = read_frames(video, work)
    h, w, _ = frames[0].shape
    if h != VIDEO_H:
        raise SystemExit('the video is %d px high, not %d' % (h, VIDEO_H))

    # The still's place and size (prepare_twig): its scale over the still's px, the video's px being STILL_H / VIDEO_H of them.
    still_scale = still.TWIG_CELLS * still.CELL / (still.SRC_FEET - still.SRC_HAT)
    scale = still_scale * STILL_H / VIDEO_H
    x0 = int(round(still.LEFT - still.SRC_LEFT * still_scale))
    y0 = int(round(still.FEET_Y - still.SRC_FEET * still_scale))
    ramp = np.clip(np.arange(w, dtype=np.float64) / FEATHER, 0.0, 1.0)
    ramp = ramp * ramp * (3 - 2 * ramp)

    for old in glob.glob(os.path.join(DECOR, 'twig-sling.*.png')):
        os.remove(old)
    edges = []
    for i, rgb in enumerate(frames):
        rgba, _ = still.key(rgb)
        despill(rgba)
        edges.append(int((rgba[:, 0, 3] > 0.5).sum()))
        rgba[..., 3] *= ramp[None, :]
        img = clean_edge(place(rgba, scale, x0, y0))
        img.save(os.path.join(DECOR, 'twig-sling.%02d.png' % i), optimize=True)

    sw = int(round(w * scale))
    k = sw / float(w)
    data = {
        "frames": len(frames),
        "fps": PLAY_FPS,
        "entryFrame": ENTRY,
        "holdFrom": HOLD_FROM,
        "holdTo": HOLD_TO,
        "releaseFrame": RELEASE - SKIP_START,
        "pouchX": round(x0 + POUCH[0] * k, 1),
        "pouchY": round(y0 + POUCH[1] * k, 1),
        "feetY": still.FEET_Y,
        "note": "The owner's video of 2026-12-16 (%d frames, its frames 1-%d left out) and %d frames back to rest, played at %d a second from frame %d, the held draw (%d to %d) left out, so the release comes %.2f s after the tap (2026-12-22); the canvas written at half size." % (shot, SKIP_START, RETURN, PLAY_FPS, ENTRY, HOLD_FROM, HOLD_TO - 1, (HOLD_FROM - ENTRY + RELEASE - SKIP_START - HOLD_TO) / PLAY_FPS),
    }
    path = os.path.join(DECOR, 'twig-sling.json')
    with open(path, 'w', encoding='utf-8', newline='\n') as f:
        json.dump(data, f, indent=2)
        f.write('\n')

    total = sum(os.path.getsize(p) for p in glob.glob(os.path.join(DECOR, 'twig-sling.*.png')))
    print('video', os.path.basename(video), w, 'x', h, sha(video))
    print('scale', round(scale, 5), 'placed at', x0, y0, 'frames', len(frames), 'bytes', total)
    print('frames cut at the left edge', [i for i, e in enumerate(edges) if e > 0])
    print('frame 00', sha(os.path.join(DECOR, 'twig-sling.00.png')))
    print('json', data)


if __name__ == '__main__':
    main()
