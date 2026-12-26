"""Worked example, a ground that is not grass: a snowy evening, 1080 x 1920, with toy firs on it. One full-screen picture.
What it shows of `artkit/ground.py`: `over` and `noise` for hills lit along their crests, each falling into its own blue before the next, drifts that lie flat (a wide and low
noise), `stand` with a blue shadow, far things first and small.

    python3 tools/artkit/examples/present/snowfield.py <props> <out>      winterpresent-ground.jpg into <out>"""
import os, sys
import numpy as np
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from ground import SNOW, Paper, noise, over, smooth, stand
from sheet import Props, jpeg
W, H = 1080, 1920
# far to near: the crest's height, its waves' height, length and place, its lit and its low tone, the firs on it (x, size)
HILLS = [(560, 46, 900, .3, '#C9DBFA', '#A9C4F3', ((80, .16), (150, .20), (232, .15), (700, .15), (768, .21), (846, .17), (1010, .18))), (650, 40, 760, 2.4, '#DDE9FE', '#AECAF5', ((40, .42), (150, .34), (905, .36), (1010, .46))),
         (800, 30, 1250, 4.6, '#DCE7FD', '#A9C2F0', ((-6, .80), (1066, .90))), (1130, 22, 1500, 1.2, '#E2EBFE', '#AFC7F2', ()), (1560, 34, 1300, 3.4, '#E6EEFF', '#B6CCF4', ())]


def main(props, out):
    p = Props(props); y, x = np.mgrid[0:H, 0:W].astype(np.float32); r = np.random.default_rng(5); firs = []
    img = over(np.zeros((H, W, 3), np.float32), '#4C7FDB', np.ones((H, W))); img = over(img, '#9FC0F6', smooth(y / 470)); img = over(img, '#FFE3DC', .80 * smooth((y - 250) / 420) * np.exp(-((x - 430) / 620) ** 2))
    for i in range(70): a, b, s = r.uniform(0, W), r.uniform(0, 460), r.uniform(1.2, 2.8); img = over(img, '#FFFFFF', .75 * np.exp(-((x - a) ** 2 + (y - b) ** 2) / s ** 2) * (1 - b / 560))
    for k, (y0, a, wl, ph, lit, low, trees) in enumerate(HILLS):
        crest = y0 + a * np.sin(x / wl * 6.283 + ph) + a * .35 * np.sin(x / wl * 14.3 + ph * 1.7); d = y - crest + 6 * noise((H, W), (60, 180), 20 + k); img = over(img, over(lit, low, np.clip(d / (170 + 90 * k), 0, 1) ** .75), np.clip(d / 1.8 + .5, 0, 1)); img = over(img, '#FFFFFF', .55 * np.exp(-np.abs(d - 10) / 20) * np.clip(d / 3, 0, 1))
        firs += [(tx, crest[int(y0), int(np.clip(tx, 0, W - 1))] + 14 + 30 * s, s) for tx, s in trees]
    # wind-blown drifts on the near snow
    near = smooth((y - 760) / 120); n = noise((H, W), (74, 330), 3) + .5 * noise((H, W), (40, 150), 4); img = over(img, '#8FB3EE', near * np.clip(-n * .62, 0, .34)); img = over(img, '#FFFFFF', near * np.clip(n * .8, 0, .55)); paper = Paper(img)
    for tx, ty, s in firs: stand(paper, p, 'tree', tx, ty, s, dark=.42, tint=SNOW)
    jpeg(paper.im, 'winterpresent-ground', folder=out)


if __name__ == '__main__': main(*sys.argv[1:3])
