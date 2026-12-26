"""A strip of a film's consecutive frames, each with its time: jumps, halts, a wrong order of layers and one thing through another are seen there, not in the video.

    python3 tools/artkit/strip.py <film dir> <strip.png> --at 1.65 [--step 2] [--count 8] [--crop .1,.3,.9,.8] [--cols 4] [--scale .5] [--fps 60]

The film dir is what `Film` (playtest/preview) writes: one picture a frame, in order. `--at` the first one's second in the film, `--step` every how many frames, `--crop` what
is looked at, as shares of the frame (left, top, right, bottom). One strip a turning point: where a thing starts, lands, changes its picture or its layer."""
import argparse, glob, os
from PIL import Image, ImageDraw


def strip(folder, out, at=0.0, step=2, count=8, crop=(0, 0, 1, 1), cols=4, scale=.5, fps=60):
    files = sorted(glob.glob(os.path.join(folder, '[0-9]*.jpg')) + glob.glob(os.path.join(folder, '[0-9]*.png'))); first = round(at * fps); mine = files[first::step][:count]
    if not mine: raise SystemExit(f'{folder} has {len(files)} frames ({len(files) / fps:.2f} s): none at {at} s')
    ims = []
    for i, f in enumerate(mine):
        im = Image.open(f).convert('RGB'); im = im.crop([round(c * s) for c, s in zip(crop, im.size * 2)]); im = im.resize((round(im.width * scale), round(im.height * scale)), Image.LANCZOS); ImageDraw.Draw(im).text((5, 4), f'{(first + i * step) / fps:.2f}', fill=(220, 0, 60), stroke_width=2, stroke_fill='white', font_size=16); ims.append(im)
    w, h = ims[0].size; o = Image.new('RGB', (min(cols, len(ims)) * (w + 3), -(-len(ims) // cols) * (h + 3)), 'white')
    for i, im in enumerate(ims): o.paste(im, (i % cols * (w + 3), i // cols * (h + 3)))
    o.save(out); print(out, o.size, f'{len(ims)} frames of {len(files)}')


if __name__ == '__main__':
    a = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter); a.add_argument('folder'); a.add_argument('out'); a.add_argument('--at', type=float, default=0); a.add_argument('--step', type=int, default=2); a.add_argument('--count', type=int, default=8); a.add_argument('--crop', type=lambda s: tuple(float(v) for v in s.split(',')), default=(0, 0, 1, 1)); a.add_argument('--cols', type=int, default=4); a.add_argument('--scale', type=float, default=.5); a.add_argument('--fps', type=int, default=60); strip(**vars(a.parse_args()))
