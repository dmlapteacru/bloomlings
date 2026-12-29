#!/usr/bin/env python3
"""The challenge pages' pictures (the owner's of 2026-12-29, tools/challenges/source/) into Decor, and what is made of them or beside them:

    luckycatch-logo, movienight-logo       his logos
    challenge-fish, -chest-wood, -chest-purple, -chest-red, movienight-popcorn, -drinks, -reel, -tickets       his pictures at the size they are shown
    bubble-luckycatch, bubble-movienight   his fish and his reel for Home's bubbles (their moving parts: tools/home-bubbles)
    luckycatch-top                         the sky and leaves over the scene on a tall phone, made of the video's own
    movienight-strip                       the film strip the four things and the chest stand on, drawn here after his mockup
    chest-wood                             the wooden chest's parts for its opening: the purple one's (tools/mini-chests), turned to wood
    luckycatch-foot, movienight-foot       the pond and the lawn going on under the scene, seen once the panel drops away before the last chest
    movienight-count-2, -1                 the screen's countdown after the video's 3: the 3 painted out of a frame, 2 and 1 set in Liberation Sans Bold

    python3 tools/challenges/pictures.py           (after frames.py; numpy, opencv, scipy, Pillow)
"""
import os, sys
import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont
from scipy import ndimage as nd
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(HERE, '../artkit')]
import frames as F  # noqa: E402
from sheet import DECOR, bleed, fit, jpeg  # noqa: E402
import records  # noqa: E402
SRC = os.path.join(HERE, 'source'); ROWS = []


def out(name, im, what, source=None):
    if name.endswith('.jpg'): im.convert('RGB').save(os.path.join(DECOR, name), quality=90, optimize=True)
    else: bleed(im).save(os.path.join(DECOR, name), optimize=True)
    ROWS.append((name, what) if source is None else (name, what, source, 'The owner'))


def own(source, name, size, what):
    im = Image.open(os.path.join(SRC, source)).convert('RGBA'); a = np.asarray(im).copy(); a[a[..., 3] <= 3] = 0; im = Image.fromarray(a, 'RGBA'); im = im.crop(im.getbbox()); im = fit(im, size / max(im.size)); out(name, im, what, f'the owner\'s `tools/challenges/source/{source}` (2026-12-29), cut to its own and scaled')


def strip():
    """1000 x 204: a dark plum film with two rows of holes, four sunk frames and the way on to the chest."""
    k = 3; w, h = 1000, 204; im = Image.new('RGBA', (w * k, h * k)); d = ImageDraw.Draw(im); R = lambda b, r, c: d.rounded_rectangle([v * k for v in b], r * k, fill=c)
    R((0, 6, w, h), 26, (22, 12, 20, 255)); R((0, 0, w, h - 7), 26, (74, 50, 66, 255)); R((3, 3, w - 3, h - 10), 23, (52, 33, 44, 255))
    for i in range(29):
        x = 26 + i * 33.2
        for y in (12, h - 7 - 25): R((x, y, x + 18, y + 13), 4, (28, 15, 23, 255)); R((x + .8, y + 1.8, x + 18, y + 13.4), 3.6, (219, 186, 166, 255))
    for i in range(4): x = 44 + i * 164; R((x - 2, 32, x + 154, h - 38), 17, (30, 17, 26, 255)); R((x, 35, x + 152, h - 38), 15, (98, 76, 90, 255)); R((x + 2, 37, x + 150, h - 42), 13, (84, 63, 77, 255))
    c = [(712, 68), (736, 98), (712, 128)]; d.line([(x * k, (y + 4) * k) for x, y in c], fill=(22, 12, 20, 255), width=13 * k, joint='curve'); d.line([(x * k, y * k) for x, y in c], fill=(255, 238, 214, 255), width=12 * k, joint='curve')
    for x, y in (c[0], c[2]): d.ellipse([(x - 6) * k, (y - 6) * k, (x + 6) * k, (y + 6) * k], fill=(255, 238, 214, 255))
    out('movienight-strip.png', im.resize((w, h), Image.LANCZOS), 'Movie Night\'s film strip: two rows of holes, four sunk frames for the four things, the arrow on to the chest')


COUNT = (438, 245, 588, 415)                         # the middle of the video's screen in its frame: the 3 and the ring round it


def count():
    """The screen's middle without its 3: the light there is a smooth hill, fitted beside the figure; the cross and the grain are laid on again."""
    f = F.decode('movie-night.mp4')[540:577]; x0, y0, x1, y1 = COUNT; a = np.median(f[:, y0:y1, x0:x1], axis=0).astype(np.uint8); h, w = a.shape[:2]; g = cv2.cvtColor(a, cv2.COLOR_RGB2GRAY).astype(np.float32); cx, cy = 513 - x0, 330 - y0
    y, x = np.mgrid[:h, :w].astype(np.float32); u, v = (x - cx) / 70, (y - cy) / 70; inside = (abs(x - cx) < 46) & (abs(y - cy) < 62); label, n = nd.label(nd.binary_closing(nd.binary_opening((g < 130) & inside, iterations=2), iterations=4)); digit = label == max(range(1, n + 1), key=lambda k: (label == k).sum())
    core = nd.binary_erosion(digit, iterations=4); ink = np.percentile(a[core], 22, axis=0); ys, xs = np.nonzero(digit); hole = nd.binary_dilation(digit, iterations=7); lines = (abs(x - cx) < 6) | (abs(y - cy) < 6); r = np.hypot(x - cx, y - cy)
    fit_on = ~hole & ~lines & (r < 72); T = np.stack([np.ones_like(u), u, v, u * u, u * v, v * v, (u * u + v * v) ** 2], -1); clean = a.astype(np.float32).copy(); soft = np.clip(nd.gaussian_filter(nd.binary_dilation(hole, iterations=3).astype(np.float32), 2.5), 0, 1)[..., None]
    hill = np.stack([T @ np.linalg.lstsq(T[fit_on], a[fit_on][:, c].astype(np.float32), rcond=None)[0] for c in range(3)], -1); grain = (a[fit_on] - hill[fit_on]).std(); rng = np.random.default_rng(7); hill += (nd.gaussian_filter(rng.normal(size=(h, w)), .7) * grain * 1.6)[..., None]
    for axis, near in ((0, (abs(y - cy) > 60) & (abs(y - cy) < 74)), (1, (abs(x - cx) > 48) & (abs(x - cx) < 62))):              # the cross: how much darker it is than the hill beside the figure
        d = np.where(near[..., None], a - hill, np.nan); hill += np.nan_to_num(np.nanmedian(d, axis=axis, keepdims=True)) * ((abs(x - cx) if axis == 0 else abs(y - cy)) < 6)[..., None]
    clean = clean * (1 - soft) + hill * soft; print('the 3 stands at', xs.min() + x0, ys.min() + y0, xs.max() + x0, ys.max() + y0, 'ink', ink)
    tall = ys.max() - ys.min() + 1; font = ImageFont.truetype('/usr/share/fonts/truetype/liberation/LiberationSans-Bold.ttf', int(tall * 4 / .72)); edge = np.clip(np.minimum.reduce([x, y, w - 1 - x, h - 1 - y]) / 10., 0, 1); edge = edge * edge * (3 - 2 * edge)
    for n in '21':
        big = Image.new('L', (w * 4, h * 4)); ImageDraw.Draw(big).text(((xs.min() + xs.max()) * 2 + 2, (ys.min() + ys.max()) * 2 + 2), n, 255, font=font, anchor='mm'); t = np.asarray(big.filter(ImageFilter.GaussianBlur(3)).resize((w, h), Image.LANCZOS)).astype(np.float32)[..., None] / 255 * .96
        out(f'movienight-count-{n}.png', Image.fromarray(np.dstack([np.clip(clean * (1 - t) + ink * t, 0, 255), edge * 255]).astype(np.uint8), 'RGBA'), f'the {n} on Movie Night\'s screen, laid over the video\'s 3 while it counts down', 'the owner\'s `tools/challenges/source/movie-night.mp4` (2026-12-29), the 3 painted out, the figure set in Liberation Sans Bold')


BOUGHS = ((-10, 196, 5, 1.06, False), (0, 128, -4, 1.12, False), (-30, 60, 6, 1.12, False), (0, -10, -4, 1.16, False), (-40, -80, 5, 1.2, False), (0, -150, -3, 1.2, False), (-60, -215, 4, 1.3, False))
TOP, OVER = 320, 120                                 # luckycatch-top.png: rows over the scene, and rows that hang down over its top


def top():
    """The sky carried on up, and the tree's own leaves hung over the edge in several turns, so no mirror shows."""
    a = np.median(F.decode('lucky-catch.mp4')[:58:4], axis=0).astype(np.uint8); w = a.shape[1]; hsv = cv2.cvtColor(a, cv2.COLOR_RGB2HSV); sky = np.median(a[2:12, 640:760], axis=(0, 1)).astype(np.float32); low = np.median(a[60:80, 640:760], axis=(0, 1)).astype(np.float32)
    rows = np.arange(TOP)[::-1, None, None]; paper = np.zeros((TOP + OVER, w, 4), np.float32); paper[:TOP, :, :3] = np.clip(sky + (sky - low) / 63 * 60 * (1 - np.exp(-rows / 60)), 0, 255); paper[:TOP, :, 3] = 255; paper[TOP:TOP + 14, :, 3] = 0
    leaf = a[:200, :640].astype(np.float32); green = ((hsv[:200, :640, 0] > 18) & (hsv[:200, :640, 0] < 62) & (hsv[:200, :640, 1] > 120)).astype(np.uint8); green = nd.binary_fill_holes(nd.binary_opening(green, iterations=1)); label, n = nd.label(green); green = label == max(range(1, n + 1), key=lambda k: (label == k).sum())
    alpha = np.clip(cv2.GaussianBlur(nd.binary_erosion(green, iterations=1).astype(np.float32), (0, 0), .9) * 1.15 - .1, 0, 1) * 255; bough = Image.fromarray(np.dstack([leaf, alpha]).astype(np.uint8), 'RGBA'); bough = bough.crop(bough.getbbox()); im = Image.fromarray(paper.astype(np.uint8), 'RGBA')
    for x, y, turn, k, flip in BOUGHS:                # the lower ones first: each one's straight top (the video's edge) lies under the next one's leaves
        q = fit(bough.transpose(Image.FLIP_LEFT_RIGHT) if flip else bough, k).rotate(turn, Image.BICUBIC, expand=True); layer = Image.new('RGBA', im.size); layer.paste(q, (x, y)); shade = Image.new('RGBA', im.size); sh = layer.getchannel('A').filter(ImageFilter.GaussianBlur(9)).point(lambda v: int(v * .28)); shade.paste((20, 60, 40, 255), (4, 12), sh.crop((0, 0, im.width - 4, im.height - 12)))
        on = im.getchannel('A'); shade.putalpha(Image.fromarray(np.minimum(np.asarray(shade.getchannel('A')), np.asarray(on)))); im = Image.alpha_composite(Image.alpha_composite(im, shade), layer)
    out('luckycatch-top.png', im, f'the sky and the tree over Lucky Catch\'s scene on a tall phone ({TOP} rows over it, its leaves hanging {OVER} down over the edge)', 'the owner\'s `tools/challenges/source/lucky-catch.mp4` (2026-12-29): its sky carried on, its own leaves')


def wood():
    """The wooden chest's parts for its opening: the purple chest's sheet (tools/mini-chests), its purple turned to the owner's wood, its gem to amber."""
    a = np.asarray(Image.open(os.path.join(DECOR, 'chest-purple.png')).convert('RGBA')).copy(); h = cv2.cvtColor(a[..., :3], cv2.COLOR_RGB2HSV).astype(np.float32); m = np.clip((cv2.GaussianBlur(((h[..., 0] > 118) & (h[..., 0] < 172) & (h[..., 1] > 50)).astype(np.float32), (0, 0), .7) - .15) / .6, 0, 1)[..., None]
    v = h[..., 2] / 255; to = np.dstack([np.full_like(v, 10.5) + v * 3, np.clip(222 - v * 40, 0, 255), np.clip(h[..., 2] * 1.16 + 8, 0, 255)]).clip(0, 255).astype(np.uint8); a[..., :3] = (a[..., :3] * (1 - m) + cv2.cvtColor(to, cv2.COLOR_HSV2RGB) * m + .5).astype(np.uint8)
    Image.fromarray(a, 'RGBA').save(os.path.join(DECOR, 'chest-wood.png'), optimize=True); ROWS.append(('chest-wood.png', 'the wooden chest in its parts for its opening, its cells those of `ChestPurpleSheet`', '`chest-purple.png` of this folder, its purple turned to wood', 'The owner'))


def quilt(src, w, h, size, lap, seed):
    """Patches of a texture laid over one another with soft seams, each the one of fifty that fits its neighbours best."""
    rng = np.random.default_rng(seed); src = src.astype(np.float32); step = size - lap; o = np.zeros((h + size, w + size, 3), np.float32); ramp = np.clip((np.arange(size) + .5) / lap, 0, 1); ramp = ramp * ramp * (3 - 2 * ramp)
    for y in range(0, h, step):
        for x in range(0, w, step):
            best = None
            for _ in range(50):
                sy, sx = rng.integers(0, src.shape[0] - size + 1), rng.integers(0, src.shape[1] - size + 1); q = src[sy:sy + size, sx:sx + size]
                for p in (q, q[:, ::-1]):
                    e = (((p[:lap] - o[y:y + lap, x:x + size]) ** 2).mean() if y else 0) + (((p[:, :lap] - o[y:y + size, x:x + lap]) ** 2).mean() if x else 0)
                    if best is None or e < best[0]: best = (e, p)
            m = np.ones((size, size), np.float32) * (ramp[:, None] if y else 1) * (ramp[None, :] if x else 1); t = o[y:y + size, x:x + size]; o[y:y + size, x:x + size] = t * (1 - m[..., None]) + best[1] * m[..., None]
    return o[:h, :w]


def foot(h=880, w=F.W):
    """What lies under the two scenes: the first rows are the scene's last ones mirrored (so its stones are whole), then the pond's ripples, nearer and deeper, and the lawn."""
    frame = lambda name: np.asarray(Image.open(os.path.join(F.OUT, name)).convert('RGB')).astype(np.float32); y = np.arange(h)[:, None, None] / h
    def on(scene, under, keep, fade):
        k = np.clip((keep + fade - np.arange(h)[:, None]) / fade, 0, 1); k = (k * k * (3 - 2 * k))[..., None]; m = np.zeros_like(under); m[:200] = scene[::-1][:200]; return Image.fromarray((under * (1 - k) + m * k).clip(0, 255).astype(np.uint8))
    lake = frame('luckycatch-150.webp')[540:780, 520:785]; calm = np.asarray(Image.fromarray(lake.astype(np.uint8)).resize((3, 4), Image.BOX).resize((265, 240), Image.BICUBIC)).astype(np.float32); near = 1.7
    waves = quilt(lake - calm + 128, int(w / near) + 2, int(h / near) + 2, 120, 52, 4) - 128; waves = np.stack([np.asarray(Image.fromarray(waves[..., c]).resize((w, h), Image.BICUBIC)) for c in range(3)], -1)
    x = np.arange(w); stones = np.clip(np.maximum((225 - x) / 20, (x - 690) / 20), 0, 1)
    out('luckycatch-foot.jpg', on(frame('luckycatch-001.webp'), np.array([6, 120, 128.]) * (1 - y) + np.array([4, 72, 100.]) * y + waves * 1.25, 4 + 28 * stones, 44 + 32 * stones), 'the pond under Lucky Catch\'s scene, seen before the last chest: its stones whole, its ripples nearer and deeper', 'the owner\'s `tools/challenges/source/lucky-catch.mp4` (2026-12-29): its last rows mirrored, its own ripples')
    lawn = frame('movienight-plate-rest4.webp'); out('movienight-foot.jpg', on(lawn, quilt(lawn[1008:1116, 20:760], w, h, 100, 40, 5) * (1 - .18 * y), np.full(w, 10.), np.full(w, 50.)), 'the lawn under Movie Night\'s scene as the film runs', 'the owner\'s `tools/challenges/source/movie-night.mp4` (2026-12-29): its own grass')


def main():
    own('logo-lucky-catch.png', 'luckycatch-logo.png', 1100, 'Lucky Catch\'s logo'); own('logo-movie-night.png', 'movienight-logo.png', 1100, 'Movie Night\'s logo')
    own('fish.png', 'challenge-fish.png', 320, 'the fish Lucky Catch counts')
    for n in ('wood', 'purple', 'red'): own(f'chest-{n}.png', f'challenge-chest-{n}.png', 360, f'a challenge page\'s {n} chest on its bar')
    for n, what in (('popcorn', 'the popcorn'), ('drinks', 'the drinks'), ('reel', 'the film reel'), ('tickets', 'the tickets')): own(n + '.png', f'movienight-{n}.png', 320, what + ' of Movie Night\'s film strip')
    own('fish.png', 'bubble-luckycatch.png', 480, 'Lucky Catch\'s bubble on Home: the fish'); own('reel.png', 'bubble-movienight.png', 480, 'Movie Night\'s bubble on Home: the film reel')
    F.sheet.DECOR and ROWS.append(('luckycatch-catch.png', 'the fish Twig caught, flown by the game from the scene to the bar', 'the owner\'s `tools/challenges/source/lucky-catch.mp4` (2026-12-29), cut out of its last frame by `frames.py`', 'The owner'))
    top(); strip(); count(); foot(); wood()
    records.records('challenges', 'The challenge pages, Lucky Catch and Movie Night (2026-12-29)', 'By `tools/challenges/frames.py` and `pictures.py` from the owner\'s pictures, logos and two videos in `tools/challenges/source/` (his mockups are kept beside them).', '`tools/challenges`', ROWS)


if __name__ == '__main__': main()
