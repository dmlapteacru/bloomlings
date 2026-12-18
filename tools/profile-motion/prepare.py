#!/usr/bin/env python3
"""The owner's animated avatars and animated profile frames of 2026-12-18 ("animated avatars: add them to the game and to
the profile to choose; animate the frames separately, ourselves"), prepared for the game.

Avatars: each of the owner's Kling loops (640 × 640, 24 fps, 73 frames, a whole scene) is closed into a seamless loop (its
last frames pulled to its first along the optical flow, tools/home-team/preprocess.py's in-between in its whole-scene mode,
with smoothstep easing; the closing frame, now the first again, dropped), scaled to 384 px and written as lossy WebP frames
playtest/herovideo/avatar-<id>-NNN.webp (the hero frames' folder, so both painters hold them in their bounded cache of
full-colour frames), with its first frame as the still avatar client/Assets/Bloomlings/Art/Avatars/Resources/Avatars/<id>.jpg
(the one Unity and a still look show).

Stills: the owner's standard avatars of 2026-12-18 (opaque squares) are written at 384 px as the four free avatars'
JPEGs (sprig_default, bloom_default, drop_default, twig_default: the save ids kept).

Frames: the owner's frame pictures (the animated ones 1254 × 1254 RGBA, the canvas the owner's animation notes measure in;
the standard ones 512 × 512) are written
as client/Assets/Bloomlings/Art/Decor/Resources/Decor/frame-<name>.png, the stray haze of alpha 3 or less cleared. Their
motion is drawn by the game (the kit's ProfileFrameMotion), not baked.

Run: python3 tools/profile-motion/prepare.py [--only id,name,...]   (needs ffmpeg, numpy, opencv-python-headless and Pillow)
"""
import hashlib
import json
import subprocess
import sys
from pathlib import Path

import cv2
import numpy as np
from PIL import Image

HERE = Path(__file__).resolve().parent
REPO = HERE.parents[1]
sys.path.insert(0, str(REPO / 'tools/home-team'))
import preprocess  # noqa: E402

CONFIG = HERE / 'motion.json'
FRAMES_OUT = REPO / 'playtest/herovideo'
STILLS_OUT = REPO / 'client/Assets/Bloomlings/Art/Avatars/Resources/Avatars'
DECOR_OUT = REPO / 'client/Assets/Bloomlings/Art/Decor/Resources/Decor'


def sha256(path):
    return hashlib.sha256(Path(path).read_bytes()).hexdigest()


def avatar(item, report):
    source = REPO / item['source']
    if sha256(source) != item['sha256']:
        sys.exit('source changed: ' + item['source'])
    info = preprocess.probe(source)
    frames = preprocess.decode(source, info['width'], info['height'])
    before = preprocess.mae(frames[-1], frames[0])
    seam = item.get('seam', 8)
    out = frames.copy()
    n = len(out)
    # The last <seam> frames are pulled to the first along the flow, the last of them being the first itself.
    for j in range(seam):
        t = (j + 1) / seam
        e = t * t * (3 - 2 * t)
        at = n - seam + j
        out[at], _, _ = preprocess.between(frames[at], frames[0], e, None)
    loop = out[:-1]
    after = preprocess.mae(loop[-1], loop[0])
    steps = [preprocess.mae(loop[i], loop[i - 1]) for i in range(1, len(loop))]
    size = item.get('size', 384)
    for f in FRAMES_OUT.glob(f"avatar-{item['id']}-*.webp"):
        f.unlink()
    total = 0
    for i, frame in enumerate(loop):
        small = cv2.resize(frame, (size, size), interpolation=cv2.INTER_AREA)
        path = FRAMES_OUT / f"avatar-{item['id']}-{i + 1:03d}.webp"
        Image.fromarray(small).save(path, 'WEBP', quality=item.get('quality', 85), method=6)
        total += path.stat().st_size
    still = cv2.resize(loop[0], (size, size), interpolation=cv2.INTER_AREA)
    Image.fromarray(still).save(STILLS_OUT / f"{item['id']}.jpg", 'JPEG', quality=90, optimize=True)
    report[item['id']] = {
        'source': item['source'], 'fps': info['fps'], 'sourceFrames': info['frames'], 'loopFrames': len(loop),
        'seamBefore': round(before, 2), 'seamAfter': round(after, 2), 'medianStep': round(float(np.median(steps)), 2),
        'bytes': total,
    }
    print(f"{item['id']}: {len(loop)} frames, seam {before:.2f} -> {after:.2f} (median step {np.median(steps):.2f}), "
          f"{total / 1e6:.2f} MB", flush=True)


def frame(item, report):
    source = REPO / item['source']
    if sha256(source) != item['sha256']:
        sys.exit('source changed: ' + item['source'])
    im = Image.open(source).convert('RGBA')
    a = np.array(im)
    haze = a[..., 3] <= 3
    cleared = int((haze & (a[..., 3] > 0)).sum())
    a[haze] = 0
    path = DECOR_OUT / f"frame-{item['name']}.png"
    Image.fromarray(a).save(path, optimize=True)
    report[item['name']] = {'source': item['source'], 'size': list(im.size), 'hazeCleared': cleared,
                            'png': path.name, 'sha256': sha256(path)}
    print(f"frame-{item['name']}.png: {im.size[0]} x {im.size[1]}, {path.stat().st_size / 1e6:.2f} MB", flush=True)


def still(item, report):
    """A standard avatar (the owner's opaque square picture): scaled to the avatars' size as JPEG, its save id kept."""
    source = REPO / item['source']
    if sha256(source) != item['sha256']:
        sys.exit('source changed: ' + item['source'])
    im = Image.open(source).convert('RGB')
    size = item.get('size', 384)
    small = im.resize((size, size), Image.Resampling.LANCZOS)
    path = STILLS_OUT / f"{item['id']}.jpg"
    small.save(path, 'JPEG', quality=item.get('quality', 90), optimize=True)
    report[item['id']] = {'source': item['source'], 'size': list(im.size), 'jpg': path.name, 'sha256': sha256(path)}
    print(f"{item['id']}.jpg: {im.size[0]} -> {size} px, {path.stat().st_size / 1e3:.0f} KB", flush=True)


def main():
    # --only a,b: just these avatars (by id) and frames (by name), the report keeping the others' entries.
    only = None
    if '--only' in sys.argv:
        only = set(sys.argv[sys.argv.index('--only') + 1].split(','))
    config = json.loads(CONFIG.read_text())
    path = HERE / 'report.json'
    report = json.loads(path.read_text()) if only and path.exists() else {'avatars': {}, 'frames': {}}
    preprocess.KEY[0] = np.zeros(3, np.float32)
    for item in config['frames']:
        if only is None or item['name'] in only:
            frame(item, report['frames'])
    for item in config['avatars']:
        if only is None or item['id'] in only:
            avatar(item, report['avatars'])
    report.setdefault('stills', {})
    for item in config.get('stills', []):
        if only is None or item['id'] in only:
            still(item, report['stills'])
    path.write_text(json.dumps(report, indent=1) + '\n')


if __name__ == '__main__':
    main()
