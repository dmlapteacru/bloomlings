#!/usr/bin/env python3
"""The two challenge pages' scenes from the owner's videos of 2026-12-29 (tools/challenges/source/lucky-catch.mp4 and movie-night.mp4, 836 x 1116,
24 frames a second): cut into clips (a rest that goes on for ever, and what happens between two rests), written as the pictures the painters stream.

    playtest/herovideo/luckycatch-NNN.webp, movienight-NNN.webp      the frames, a clip's only the rows that move (`rows`)
    playtest/herovideo/<scene>-plate-<clip>.webp                     what stands still behind such a clip
    client/Assets/Bloomlings/UI/Design/ChallengeReelData.cs          the clips for the kit (never edited by hand)
    client/Assets/Bloomlings/Art/Decor/Resources/Decor/luckycatch-catch.png    the caught fish cut out of its frame: the game flies it to the bar

Lucky Catch: Twig's rest is closed into a loop along the optical flow (tools/home-team/preprocess.py); from the frame after the fish leaps off the
hook the sky is painted clean, for from there the fish is the game's. Movie Night: a rest is played there and back, so it needs no seam; the first one
is short, so it gets in-betweens; the wait before the projector starts is shortened.

    python3 tools/challenges/frames.py            (ffmpeg, numpy, opencv, scipy, Pillow; about two minutes on four cores)
"""
import glob, hashlib, json, os, subprocess, sys
from concurrent.futures import ProcessPoolExecutor
import cv2
import numpy as np
from PIL import Image
from scipy import ndimage as nd
HERE = os.path.dirname(os.path.abspath(__file__)); REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
sys.path[:0] = [os.path.join(REPO, 'tools/home-team'), os.path.join(REPO, 'tools/artkit')]
import preprocess  # noqa: E402
import sheet  # noqa: E402
OUT = os.path.join(REPO, 'playtest/herovideo'); W, H, QUALITY = 836, 1116, 70

# name, the source's frames (a, b both in), how they are taken, the rows that move (None: all)
TIP, FLOAT = 442, 838                                # the rows the line hangs over, between the rod's tip and the float
LUCKY = [('Rest', 9, 57, 'loop', None), ('Catch', 58, 176, 'all', None), ('After', 177, 240, 'clean', None)]
MOVIE = [('Rest0', 0, 18, 'between', (430, 890)), ('Popcorn', 19, 57, 'all', None), ('Rest1', 58, 106, 'all', (430, 1096)), ('Drinks', 107, 139, 'all', (430, 1096)),
         ('Rest2', 140, 214, 'all', (430, 1090)), ('Reel', 215, 425, 'short', None), ('Rest3', 426, 455, 'all', (220, 800)), ('Tickets', 456, 511, 'all', None), ('Rest4', 512, 576, 'all', (220, 930))]
CLEAN = 190                                          # Lucky Catch's sky without the fish
SHORT = (344, 401, 3)                                # the reel has landed, nothing happens until the projector starts: every third frame


def decode(name):
    path = os.path.join(HERE, 'source', name); info = preprocess.probe(path); return preprocess.decode(path, info['width'], info['height'])


def fish(frame, sky):
    """How much of each pixel is the fish: what differs from the clean sky, right of the float, its holes filled."""
    d = np.abs(frame.astype(np.int16) - sky.astype(np.int16)).max(axis=2).astype(np.float32); d[:, :470] = 0; d[430:] = 0; hsv = cv2.cvtColor(frame, cv2.COLOR_RGB2HSV)
    soft = np.clip((cv2.GaussianBlur(d, (0, 0), .8) - 16) / 26, 0, 1); label, n = nd.label(soft > .5)
    if not n: return np.zeros_like(soft)
    orange = (hsv[..., 0] < 24) & (hsv[..., 1] > 110); best = max(range(1, n + 1), key=lambda k: orange[label == k].sum()); body = nd.binary_fill_holes(label == best)
    body = nd.binary_opening(body, iterations=3); return np.where(nd.binary_dilation(body, iterations=2), np.maximum(soft, nd.binary_erosion(body, iterations=2)), 0)


def caught(frame, sky):
    """Writes the fish of the last frame it is in as a picture of its own: without the float at its chin, the sky taken back out of its edge. Its box in the frame."""
    m = fish(frame, sky); y, x = np.mgrid[:H, :W]; m[(y > 343) & (x < 495 + (y - 343) * .64)] = 0; m = np.clip((m - .3) / .62, 0, 1); ys, xs = np.nonzero(m > .02); box = tuple(int(v) for v in (xs.min() - 2, ys.min() - 2, xs.max() + 3, ys.max() + 3))
    a = m[..., None]; own = np.where(a > .05, np.clip((frame - (1 - a) * sky) / np.maximum(a, .05), 0, 255), frame); far = nd.distance_transform_edt(m < .97, return_indices=True)[1]; own = np.where(a < .97, own * .35 + own[far[0], far[1]] * .65, own)
    im = Image.fromarray((np.dstack([own, m * 255])[box[1]:box[3], box[0]:box[2]] + .5).astype(np.uint8), 'RGBA'); sheet.bleed(im).save(os.path.join(sheet.DECOR, 'luckycatch-catch.png'), optimize=True); print('the fish', box); return box


def cleaned(frame, sky):
    """The frame with its fish painted over by the sky."""
    m = fish(frame, sky) > .02; m = cv2.GaussianBlur(nd.binary_dilation(m, iterations=9).astype(np.float32), (0, 0), 3)[..., None]; m[:, :470] = 0; return (frame * (1 - m) + sky * m + .5).astype(np.uint8)


def line_at(frame):
    """Where the fishing line hangs, for every row between the rod's tip and the float: a gentle curve through its white."""
    y = np.arange(TIP, FLOAT); x = 600 + np.argmax(cv2.GaussianBlur(frame[TIP:FLOAT, 600:672].min(axis=2), (3, 1), 0), axis=1); on = np.abs(x - np.median(x)) < 12
    for _ in range(3): c = np.polyfit(y[on], x[on], 2); on = np.abs(x - np.polyval(c, y)) < 2.5
    return np.polyval(c, y)


def with_line(seam, a, b, t):
    """An in-between frame with its thin line, which the flow tears, laid from the two frames it lies between, each moved to where the line hangs by then."""
    xa, xb = line_at(a), line_at(b); x = xa * (1 - t) + xb * t; wide = 46; u = np.arange(W, dtype=np.float32); o = seam.astype(np.float32).copy()
    for k, y in enumerate(range(TIP, FLOAT)):
        d = np.abs(u - x[k]); on = d < wide; m = np.clip((wide - d[on]) / 14, 0, 1) * min(1, (k + 1) / 10, (FLOAT - y) / 8)
        for c in range(3): o[y, on, c] = o[y, on, c] * (1 - m) + m * (np.interp(u[on] + xa[k] - x[k], u, a[y, :, c]) * (1 - t) + np.interp(u[on] + xb[k] - x[k], u, b[y, :, c]) * t)
    return (o + .5).clip(0, 255).astype(np.uint8)


def frames(f, clip):
    name, a, b, how, _ = clip
    if how == 'all': return [f[i] for i in range(a, b + 1)]
    if how == 'between': return [x for i in range(a, b) for x in (f[i], preprocess.between(f[i], f[i + 1], .5, None)[0])] + [f[b]]
    if how == 'short': return [f[i] for i in range(a, SHORT[0])] + [f[i] for i in range(*SHORT)] + [f[i] for i in range(SHORT[1], b + 1)]
    if how == 'loop':                                # the frames after the end turn into those before the start, both going on, along the flow
        seam = []
        for k in range(a): t = (k + 1) / (a + 1); t = t * t * (3 - 2 * t); seam.append(with_line(preprocess.between(f[b + 1 + k], f[k], t, None)[0], f[b + 1 + k], f[k], t))
        return [f[i] for i in range(a, b + 1)] + seam
    return [cleaned(f[i], f[CLEAN]) if i < 186 else f[i] for i in range(a, b + 1)]


def save(job):
    path, frame = job; Image.fromarray(frame).save(path, 'WEBP', quality=QUALITY, method=6); return os.path.getsize(path)


def scene(name, source, clips, pool):
    f = decode(source); jobs, rows, at = [], [], 1
    for old in glob.glob(f'{OUT}/{name}-*.webp'): os.remove(old)
    for clip in clips:
        pics = frames(f, clip); top, bottom = clip[4] or (0, H)
        if clip[4]:
            plate = np.median(np.stack(pics[::3]), axis=0).astype(np.uint8); jobs.append((f'{OUT}/{name}-plate-{clip[0].lower()}.webp', plate)); still = np.stack(pics)[:, [y for y in range(0, H, 4) if y < top or y >= bottom]].astype(np.int16)
            print(f'  {name} {clip[0]}: what is left still differs from its plate by {np.abs(still - plate[[y for y in range(0, H, 4) if y < top or y >= bottom]].astype(np.int16)).mean():.2f} of 255')
        for k, p in enumerate(pics): jobs.append((f'{OUT}/{name}-{at + k:03d}.webp', p[top:bottom]))
        rows.append((clip[0], at - 1, len(pics), top, bottom, bool(clip[4]))); at += len(pics)
    size = sum(pool.map(save, jobs, chunksize=8)); print(f'{name}: {at - 1} frames, {size / 1e6:.1f} MB'); return f, rows, at - 1


def main():
    with ProcessPoolExecutor(4) as pool:
        lucky, a, na = scene('luckycatch', 'lucky-catch.mp4', LUCKY, pool); _, b, nb = scene('movienight', 'movie-night.mp4', MOVIE, pool)
    box = caught(lucky[LUCKY[1][2]], lucky[CLEAN])
    src = lambda n: hashlib.sha256(open(os.path.join(HERE, 'source', n), 'rb').read()).hexdigest()
    clip = lambda r: f'            new ReelClip("{r[0]}", {r[1]}, {r[2]}, {r[3]}, {r[4]}, {str(r[5]).lower()}),'
    lines = ['// Written by tools/challenges/frames.py from the owner\'s videos; never edited by hand.', 'namespace Bloomlings.Client.UI.Design', '{', '    /// <summary>The challenge pages\' scenes: their clips (<see cref="ReelClip"/>) and where the caught fish is in its frame.</summary>',
             '    public static class ChallengeReelData', '    {', f'        public const int Width = {W}, Height = {H};', '', '        /// <summary>The caught fish\'s box in the last frame of Lucky Catch\'s Catch (`Decor/luckycatch-catch.png`).</summary>',
             f'        public static readonly Box Fish = new Box({box[0]}f, {box[1]}f, {box[2]}f, {box[3]}f);', '']
    for title, prefix, n, r in (('LuckyCatch', 'luckycatch', na, a), ('MovieNight', 'movienight', nb, b)):
        lines += [f'        public static readonly ChallengeReel {title} = new ChallengeReel("{prefix}", {n}, new[]', '        {'] + [clip(x) for x in r] + ['        });', '']
    lines[-1:] = ['    }', '}', '']; open(os.path.join(REPO, 'client/Assets/Bloomlings/UI/Design/ChallengeReelData.cs'), 'w', encoding='utf-8', newline='\n').write('\n'.join(lines))
    json.dump({'lucky-catch.mp4': src('lucky-catch.mp4'), 'movie-night.mp4': src('movie-night.mp4')}, open(os.path.join(HERE, 'sources.json'), 'w'), indent=1)


if __name__ == '__main__': main()
