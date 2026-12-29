#!/usr/bin/env python3
"""The two challenge pages' scenes from the owner's videos of 2026-12-29 (tools/challenges/source/lucky-catch.mp4 and movie-night.mp4, 836 x 1116,
24 frames a second): cut into clips (a rest that goes on for ever, and what happens between two rests), written as the pictures the painters stream.

    playtest/herovideo/luckycatch-NNN.webp, movienight-NNN.webp      the frames, a clip's only the rows that move (`rows`)
    playtest/herovideo/<scene>-plate-<clip>.webp                     what stands still behind such a clip
    client/Assets/Bloomlings/UI/Design/ChallengeReelData.cs          the clips for the kit (never edited by hand)

Lucky Catch: Twig's rest is closed into a loop along the optical flow (tools/home-team/preprocess.py); the fish leaps off the hook and is gone as in his video,
and the game's light sets out from there (`GONE`). Movie Night: a rest is played there and back, so it needs no seam; the first one is short, so it gets
in-betweens; none of its frames may hold a thing that is not there yet (a cup's edge comes in at 104). What happens between two rests goes faster than in the
videos (the owner's word of 2026-12-29: about twice in Lucky Catch, the reel three times): `take` leaves frames out, evenly, more of them where nothing happens.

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
OUT = os.path.join(REPO, 'playtest/herovideo'); W, H, QUALITY = 836, 1116, 80

# name, the source's frames (a, b both in), how they are taken, the rows that move (None: all)
TIP, FLOAT = 442, 838                                # the rows the line hangs over, between the rod's tip and the float
# (first, last, every how many) one after another; the frames taken are played 24 a second
LUCKY = [('Rest', 'loop', (9, 57), None), ('Catch', 'take', [(58, 92, 2), (94, 116, 2), (118, 170, 4), (172, 182, 1)], None), ('After', 'clean', [(183, 213, 2), (214, 240, 1)], None)]
MOVIE = [('Rest0', 'between', (0, 18), (430, 890)), ('Popcorn', 'take', [(19, 47, 1), (49, 57, 2)], None), ('Rest1', 'take', [(58, 93, 1)], (430, 1096)),
         ('Drinks', 'take', [(94, 102, 4), (104, 120, 1), (122, 142, 2)], (430, 1096)), ('Rest2', 'take', [(143, 214, 1)], (430, 1090)),
         ('Reel', 'take', [(215, 230, 3), (236, 311, 3), (315, 359, 4), (369, 393, 12), (401, 425, 2)], None), ('Rest3', 'take', [(426, 455, 1)], (220, 800)),
         ('Tickets', 'take', [(456, 458, 2), (460, 496, 1), (499, 511, 3)], None), ('Rest4', 'take', [(512, 552, 2), (553, 576, 1)], (220, 930))]
CLEAN, GONE = 190, 182                               # Lucky Catch's sky without the fish, and the last frame with some of it


def decode(name):
    path = os.path.join(HERE, 'source', name); info = preprocess.probe(path); return preprocess.decode(path, info['width'], info['height'])


def fish(frame, sky):
    """How much of each pixel is the fish: what differs from the clean sky, right of the float, its holes filled."""
    d = np.abs(frame.astype(np.int16) - sky.astype(np.int16)).max(axis=2).astype(np.float32); d[:, :470] = 0; d[430:] = 0; hsv = cv2.cvtColor(frame, cv2.COLOR_RGB2HSV)
    soft = np.clip((cv2.GaussianBlur(d, (0, 0), .8) - 16) / 26, 0, 1); label, n = nd.label(soft > .5)
    if not n: return np.zeros_like(soft)
    orange = (hsv[..., 0] < 24) & (hsv[..., 1] > 110); best = max(range(1, n + 1), key=lambda k: orange[label == k].sum()); body = nd.binary_fill_holes(label == best)
    body = nd.binary_opening(body, iterations=3); return np.where(nd.binary_dilation(body, iterations=2), np.maximum(soft, nd.binary_erosion(body, iterations=2)), 0)


def gone(frame, sky):
    """Where the fish was last seen: the middle of what is left of it."""
    ys, xs = np.nonzero(fish(frame, sky) > .5); at = (int(xs.mean() + .5), int(ys.mean() + .5)); print('the fish is gone at', at); return at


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


def taken(parts): return [i for a, b, step in parts for i in range(a, b + 1, step)]


def frames(f, clip):
    name, how, at, _ = clip
    if how == 'take': return [f[i] for i in taken(at)]
    if how == 'clean': return [cleaned(f[i], f[CLEAN]) if i < 186 else f[i] for i in taken(at)]
    a, b = at
    if how == 'between': return [x for i in range(a, b) for x in (f[i], preprocess.between(f[i], f[i + 1], .5, None)[0])] + [f[b]]
    seam = []                                        # 'loop': the frames after the end turn into those before the start, both going on, along the flow
    for k in range(a): t = (k + 1) / (a + 1); t = t * t * (3 - 2 * t); seam.append(with_line(preprocess.between(f[b + 1 + k], f[k], t, None)[0], f[b + 1 + k], f[k], t))
    return [f[i] for i in range(a, b + 1)] + seam


def save(job):
    path, frame = job; Image.fromarray(frame).save(path, 'WEBP', quality=QUALITY, method=6); return os.path.getsize(path)


def scene(name, source, clips, pool):
    f = decode(source); jobs, rows, at = [], [], 1
    for old in glob.glob(f'{OUT}/{name}-*.webp'): os.remove(old)
    for clip in clips:
        pics = frames(f, clip); top, bottom = clip[3] or (0, H)
        if clip[3]:
            plate = np.median(np.stack(pics[::3]), axis=0).astype(np.uint8); jobs.append((f'{OUT}/{name}-plate-{clip[0].lower()}.webp', plate)); still = np.stack(pics)[:, [y for y in range(0, H, 4) if y < top or y >= bottom]].astype(np.int16)
            print(f'  {name} {clip[0]}: what is left still differs from its plate by {np.abs(still - plate[[y for y in range(0, H, 4) if y < top or y >= bottom]].astype(np.int16)).mean():.2f} of 255')
        for k, p in enumerate(pics): jobs.append((f'{OUT}/{name}-{at + k:03d}.webp', p[top:bottom]))
        rows.append((clip[0], at - 1, len(pics), top, bottom, bool(clip[3]))); at += len(pics)
    size = sum(pool.map(save, jobs, chunksize=8)); print(f'{name}: {at - 1} frames, {size / 1e6:.1f} MB'); return f, rows, at - 1


def main():
    with ProcessPoolExecutor(4) as pool:
        lucky, a, na = scene('luckycatch', 'lucky-catch.mp4', LUCKY, pool); _, b, nb = scene('movienight', 'movie-night.mp4', MOVIE, pool)
    at = gone(lucky[GONE], lucky[CLEAN])
    src = lambda n: hashlib.sha256(open(os.path.join(HERE, 'source', n), 'rb').read()).hexdigest()
    clip = lambda r: f'            new ReelClip("{r[0]}", {r[1]}, {r[2]}, {r[3]}, {r[4]}, {str(r[5]).lower()}),'
    lines = ['// Written by tools/challenges/frames.py from the owner\'s videos; never edited by hand.', 'namespace Bloomlings.Client.UI.Design', '{', '    /// <summary>The challenge pages\' scenes: their clips (<see cref="ReelClip"/>) and where the caught fish is gone.</summary>',
             '    public static class ChallengeReelData', '    {', f'        public const int Width = {W}, Height = {H};', '', '        /// <summary>Where the caught fish is seen last, as Lucky Catch\'s Catch ends: the light sets out from there.</summary>',
             f'        public const float GoneX = {at[0]}f, GoneY = {at[1]}f;', '']
    for title, prefix, n, r in (('LuckyCatch', 'luckycatch', na, a), ('MovieNight', 'movienight', nb, b)):
        lines += [f'        public static readonly ChallengeReel {title} = new ChallengeReel("{prefix}", {n}, new[]', '        {'] + [clip(x) for x in r] + ['        });', '']
    lines[-1:] = ['    }', '}', '']; open(os.path.join(REPO, 'client/Assets/Bloomlings/UI/Design/ChallengeReelData.cs'), 'w', encoding='utf-8', newline='\n').write('\n'.join(lines))
    json.dump({'lucky-catch.mp4': src('lucky-catch.mp4'), 'movie-night.mp4': src('movie-night.mp4')}, open(os.path.join(HERE, 'sources.json'), 'w'), indent=1)


if __name__ == '__main__': main()
