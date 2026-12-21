"""The makeover finales' backdrop frames (the owner's word of 2026-12-21: the video "full width without zooming, but then darken
the top, so it is not much seen that it is cut to the screen; make the cutscene properly").

The finale's video is shown at the screen's width without being enlarged (MakeoverFinaleLook.Fit); round it, filling the screen,
the same frame blurred and darkened, the video's edges fading into it. The blurred copy is one small picture a frame, made here
from the video's own frames (playtest/herovideo/<prefix>NNN.webp): an eighth of the frame's width, blurred and saved as
<prefix>bg-NNN.webp beside them; the phone stretches it over the screen, which blurs it further. Deterministic: the same frames
give the same pictures.

Usage: python3 -I tools/makeover/finale_backdrops.py            (both events)
       python3 -I tools/makeover/finale_backdrops.py earthday-finale-
"""
import glob
import hashlib
import os
import re
import sys

from PIL import Image, ImageFilter

ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
FRAMES = os.path.join(ROOT, 'playtest', 'herovideo')
PREFIXES = ['earthday-finale-', 'rooftop-finale-']
# The backdrop's width: this share of the frame's; its blur (backdrop pixels); its quality.
SHARE = 1 / 8
BLUR = 3.0
QUALITY = 70


def main(prefixes):
    for prefix in prefixes:
        frames = sorted(p for p in glob.glob(os.path.join(FRAMES, prefix + '*.webp'))
                        if re.fullmatch(re.escape(prefix) + r'\d{3}\.webp', os.path.basename(p)))
        if not frames:
            raise SystemExit('no frames for ' + prefix)
        digest = hashlib.sha256()
        total = 0
        for path in frames:
            number = os.path.basename(path)[len(prefix):-5]
            im = Image.open(path).convert('RGB')
            w = max(8, round(im.width * SHARE))
            h = max(8, round(im.height * w / im.width))
            small = im.resize((w, h), Image.LANCZOS).filter(ImageFilter.GaussianBlur(BLUR))
            out = os.path.join(FRAMES, prefix + 'bg-' + number + '.webp')
            small.save(out, 'WEBP', quality=QUALITY, method=6)
            with open(out, 'rb') as f:
                data = f.read()
            digest.update(data)
            total += len(data)
        print(prefix + 'bg-', len(frames), 'frames', w, 'x', h, round(total / 1024), 'KB', 'sha', digest.hexdigest()[:16])


if __name__ == '__main__':
    main(sys.argv[1:] or PREFIXES)
