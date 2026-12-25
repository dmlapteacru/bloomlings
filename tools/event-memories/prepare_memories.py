#!/usr/bin/env python3
"""The event memories' pictures (the profile's Memory Lane, the owner's word of 2026-12-24), cut from the owner's finale videos.

For each makeover event, from the last frame of its finale video (the finished scene with its heroes) at the video's own size:
1. memory-<event>.jpg: the photo card's picture, the frame cut to the card's window (PHOTO_ASPECT high for 1 wide), JPEG 90;
2. memory-<event>-small.jpg: the small photo of the profile's plaque and the list, the part of that picture with the heroes in the
   small photo's window (SMALL_ASPECT), SMALL_WIDTH wide, JPEG 88;
3. memory-<event>-blur.jpg: the photo's own background, the picture small and blurred (it is drawn over the whole screen).

The parts are shares of the frame; the kit's MemoryCatalog holds the small photo's window as printed at the end (SmallPart), so a
photo growing from the small one to the big one shows the same cut. The pictures are kept as made in the APK
(tools/assetpack/PhoneTextureProfile.cs, decor/memory-).

A new event: add its line to EVENTS (its video, the vertical cut of the photo, the middle and the width of the small photo) and its
entry to MemoryCatalog.

Usage: python3 -I tools/event-memories/prepare_memories.py
"""
import glob
import hashlib
import os
import subprocess
import tempfile

from PIL import Image, ImageFilter

REPO = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
DECOR = os.path.join(REPO, 'client/Assets/Bloomlings/Art/Decor/Resources/Decor')
# The windows of the big photo and of the small one (height over width): the kit's MemoryLaneLook.PhotoAspect and SmallAspect.
PHOTO_ASPECT = 1.774
SMALL_ASPECT = 1.0955
SMALL_WIDTH = 440
BLUR_WIDTH, BLUR_SIGMA = 360, 7
# event: (video, the photo's top as a share of the frame's height, the small photo's middle (x, y) and width in shares of the photo)
EVENTS = {
    # The town's sky from just over the moon, down to the presents; the dinner for two.
    'rooftop': ('tools/rooftop-romance/source/finale.mp4', 0.047, (0.5, 0.6235), 0.754),
    # The whole park; Sprig with the Earth and the pond.
    'earthday': ('tools/earth-day/source/finale.mp4', 0.0, (0.5, 0.6875), 0.8665),
}


def sha(path):
    with open(path, 'rb') as f:
        return hashlib.sha256(f.read()).hexdigest()


def last_frame(video):
    """The video's last frame as decoded (its frame number with it)."""
    with tempfile.TemporaryDirectory() as tmp:
        subprocess.run(['ffmpeg', '-v', 'error', '-y', '-sseof', '-1', '-i', video, '-fps_mode', 'passthrough', os.path.join(tmp, 'f%04d.png')], check=True)
        frames = sorted(glob.glob(os.path.join(tmp, 'f*.png')))
        if not frames:
            raise SystemExit('no frames in ' + video)
        return Image.open(frames[-1]).convert('RGB').copy()


def main():
    for event, (video, top, (cx, cy), wide) in EVENTS.items():
        source = os.path.join(REPO, video)
        frame = last_frame(source)
        w, h = frame.size
        high = min(h, round(w * PHOTO_ASPECT))
        y = min(h - high, round(h * top))
        photo = frame.crop((0, y, w, y + high))
        out = os.path.join(DECOR, 'memory-%s.jpg' % event)
        photo.save(out, quality=90, optimize=True, progressive=False)
        print(os.path.basename(out), photo.size, 'from', w, 'x', h, 'cut at', y, sha(out))

        sw, sh = w * wide, w * wide * SMALL_ASPECT
        left, up = (cx * w) - (sw / 2), (cy * high) - (sh / 2)
        box = (round(left), round(up), round(left + sw), round(up + sh))
        assert box[0] >= 0 and box[1] >= 0 and box[2] <= w and box[3] <= high, (event, box, photo.size)
        small = photo.crop(box).resize((SMALL_WIDTH, round(SMALL_WIDTH * SMALL_ASPECT)), Image.LANCZOS)
        out = os.path.join(DECOR, 'memory-%s-small.jpg' % event)
        small.save(out, quality=88, optimize=True, progressive=False)
        print(os.path.basename(out), small.size, sha(out))
        print('  SmallPart: new Box(%.4ff, %.4ff, %.4ff, %.4ff)' % (box[0] / w, box[1] / high, box[2] / w, box[3] / high))

        blur = photo.resize((BLUR_WIDTH, round(BLUR_WIDTH * high / w)), Image.LANCZOS).filter(ImageFilter.GaussianBlur(BLUR_SIGMA))
        out = os.path.join(DECOR, 'memory-%s-blur.jpg' % event)
        blur.save(out, quality=88, optimize=True, progressive=False)
        print(os.path.basename(out), blur.size, sha(out))
        print('  source', video, sha(source))


if __name__ == '__main__':
    main()
