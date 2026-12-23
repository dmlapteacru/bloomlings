"""Home's bubbles' idle acts (the owner's word of 2026-12-23: "work on the idle animations of all the bubbles; super small, just
catching the eye a little; Heart Week's chest, say: a glint over the heart and the wings flap once, and that is all; and so from
time to time"). The parts that move, cut out of the owner's own bubble pictures, and what is left behind them filled in from round
about; nothing is drawn by hand. What moves, when and how much is the kit's BubbleIdle.

One sheet, client/Assets/Bloomlings/Art/Decor/Resources/Decor/bubble-idle.png, its cells written to the kit's BubbleIdleSheet.cs.
For each picture: the rest of it (its moving parts taken out, their place filled in as far as a small move can show), each part,
and white masks of the places a glint runs over. The parts laid over the rest give the owner's picture back (checked here).

Places are given in tenths of a picture's width and height (the grid of --look).

Usage: python3 -I tools/home-bubbles/bubble_sheet.py [--look <dir>]   (--look writes each picture's grid, its rest and its parts)
"""
import os, sys
import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
DECOR = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor')
KIT = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'UI', 'Design', 'BubbleIdleSheet.cs')
SIDE = 256            # a picture's longer side in the sheet (a bubble is drawn 110 to 200 px wide on a 1080 px screen)
MARGIN = 6            # clear pixels round every cell
WIDE = 1532           # the sheet's width at most


def ell(cx, cy, rx, ry, turn=0, n=40):
    """An ellipse as a polygon (turn in degrees, clockwise)."""
    t = np.linspace(0, 2 * np.pi, n, endpoint=False)
    c, s = np.cos(np.radians(turn)), np.sin(np.radians(turn))
    return [(cx + rx * np.cos(a) * c - ry * np.sin(a) * s, cy + rx * np.cos(a) * s + ry * np.sin(a) * c) for a in t]


# What moves. cut: the part's outline (smooth through its points unless sharp); fill: how the place behind it is filled ("clear"
# leaves it open, "near" takes the nearest pixel, "smooth" paints it over from its edge, None leaves the picture as it is: the part
# only ever grows over its own place); under: the part goes on behind the rest there (for a part drawn behind); behind: drawn before
# the rest; pivot: what it turns and grows about; tight: its outline as it is, no pixel round it (something else begins right there). glint: only a mask for a glint.
PICTURES = {
    'bubble-heartweek': [
        dict(name='wing left', behind=True, fine=True, pivot=(1.9, 5.3), fill='clear', all=[(-.5, 1), (1.4, 1), (1.75, 2.6), (1.5, 4), (1.3, 5.5), (1.2, 6.7), (-.5, 6.7)], cut=[(1.05, 1.3), (1.6, 1.7), (2.05, 2.8), (2.25, 3.35), (1.95, 3.9), (1.75, 4.6), (1.65, 5.55), (1.45, 5.75), (1.4, 6.5), (.9, 6.6), (.2, 6), (-.1, 4.6), (-.1, 3.4), (.1, 2.2), (.5, 1.4)], under=[(1.6, 2.9), (2.7, 3.2), (2.6, 6.2), (1.3, 6.2)]),
        dict(name='wing right', behind=True, fine=True, pivot=(8.1, 5.3), fill='clear', all=[(10.5, 1), (8.6, 1), (8.25, 2.6), (8.5, 4), (8.7, 5.5), (8.8, 6.7), (10.5, 6.7)], cut=[(8.95, 1.3), (8.4, 1.7), (7.95, 2.8), (7.75, 3.3), (8.05, 3.9), (8.25, 4.6), (8.35, 5.55), (8.55, 5.75), (8.6, 6.5), (9.1, 6.6), (9.8, 6), (10.1, 4.6), (10.1, 3.4), (9.9, 2.2), (9.5, 1.4)], under=[(8.4, 2.9), (7.3, 3.2), (7.4, 6.2), (8.7, 6.2)]),
        dict(name='heart', glint=True, cut=[(5, 5.3), (5.35, 5.02), (5.8, 4.98), (6.25, 5.3), (6.42, 5.8), (6.25, 6.55), (5.7, 7.3), (5, 7.82), (4.3, 7.3), (3.75, 6.55), (3.55, 5.8), (3.75, 5.3), (4.2, 4.98), (4.65, 5.02)]),
    ],
    'bubble-bloompass': [
        dict(name='wing left', fine=True, pivot=(2.9, 5.6), fill='smooth', cut=[(1.1, 3.4), (1.45, 3.12), (2.1, 3.4), (2.6, 3.9), (2.9, 5), (3.6, 7), (3, 7.65), (2.55, 7.5), (2, 7.05), (1.75, 6.3), (1.3, 5.6), (1.35, 5), (1.02, 4.2)], top='heart'),
        dict(name='wing right', fine=True, pivot=(7.1, 5.3), fill='smooth', cut=[(8.3, 2.2), (8.7, 2.7), (8.62, 3.8), (8.6, 4.5), (8.2, 5.3), (8.15, 6.2), (7.55, 6.75), (7.2, 7.1), (6.5, 6.9), (6.2, 6.7), (7, 5.2), (7.2, 3.6), (7.7, 2.7)], top='heart'),
        dict(name='heart', fine=True, pivot=(4.95, 5.2), fill=None, cut=[(4.85, 2.75), (5.3, 1.95), (6, 1.6), (6.75, 1.85), (7.25, 2.8), (7.35, 4), (7, 5.6), (6.2, 7.2), (5.1, 8.38), (3.9, 7.4), (3, 6.1), (2.4, 4.6), (2.45, 3.1), (2.9, 2.35), (3.7, 2.08), (4.4, 2.3)]),
    ],
    'bubble-slingshot': [
        dict(name='acorn', pivot=(5.1, 2.9), fill='near', fine=True, clear=[(3.2, -.2), (7.3, -.2), (7.3, 1.75), (6.6, 2.25), (5.9, 2.55), (5, 2.65), (4.2, 2.5), (3.5, 2.05), (3.2, 1.8)], cut=[(5.45, .45), (5.55, .1), (5.95, -.05), (6.45, .2), (6.45, .55), (6.2, .75), (6.65, 1.3), (6.75, 1.9), (6.5, 2.35), (6.1, 2.62), (5.6, 2.87), (4.8, 2.97), (4.1, 2.8), (3.6, 2.35), (3.45, 1.8), (3.6, 1.3), (3.55, 1), (4, .55), (4.7, .33)]),
    ],
    'bubble-garden': [
        dict(name='sprout', pivot=(4.65, 4.3), fill='near', clear=[(-1, -1), (11, -1), (11, 2.95), (-1, 2.95)], all=[(1.3, -.4), (7.4, -.4), (7.15, .6), (7.0, 1.3), (6.5, 2.3), (5.2, 2.75), (4.2, 2.8), (3, 2.7), (1.3, 2.4)], cut=[(4.35, 4.35), (4.4, 3.4), (4.1, 3.1), (3.4, 3.2), (2.6, 2.7), (2, 2.15), (1.55, 2.1), (2, 1.3), (2.6, .7), (3.3, .55), (4, .9), (4.55, 1.7), (4.9, .7), (5.5, .1), (6.3, -.1), (7.1, .3), (7, 1.2), (6.5, 2.2), (5.6, 2.55), (4.95, 3), (4.85, 3.4), (4.95, 4.35)]),
    ],
    'bubble-droplet': [
        dict(name='drop', fine=True, tight=True, pivot=(5.1, .1), fill='near', all=[(1, -.4), (9, -.4), (9, 3.9), (1, 3.9)], cut=[(5.1, -.1), (5.7, .75), (6.6, 1.7), (7.25, 2.7), (7.1, 3.5), (6.4, 4.0), (5.1, 4.19), (3.8, 4.0), (3, 3.4), (2.85, 2.7), (3.5, 1.7), (4.5, .75)], clear=[(-1, -.3), (11, -.3), (11, 4.12), (-1, 4.12)]),
    ],
    'bubble-ladybug': [
        dict(name='wing left', fine=True, pivot=(4.9, 7.1), fill='near', top='body', cut=[(1.6, 7.45), (1.75, 6.95), (2.3, 6.5), (3.1, 6.23), (3.9, 6.3), (4.65, 6.65), (5.05, 7.3), (4.6, 7.55), (4.35, 8.05), (3.8, 8.45), (3, 8.6), (2.2, 8.3), (1.65, 7.85)]),
        dict(name='wing right', fine=True, pivot=(7.35, 7.2), fill='near', top='body', cut=[(9.66, 5.98), (9.4, 5.85), (8.6, 6.12), (7.9, 6.65), (7.3, 7.35), (7.7, 7.6), (7.95, 8.0), (8.5, 8.1), (9.2, 7.6), (9.6, 6.8)]),
        dict(name='body', fill=None, pivot=(6, 9), cut=[(5, 7.45), (4.6, 7), (4.55, 6.3), (4.7, 5.5), (5.2, 4.9), (6, 4.55), (6.9, 4.7), (7.6, 5.3), (7.95, 6), (7.95, 6.6), (7.6, 7.2), (7.3, 7.45), (7.7, 7.55), (7.95, 7.9), (7.85, 8.25), (7.4, 8.2), (7, 7.9), (6, 8.4), (5, 8.3), (4.5, 8.35), (4.4, 8), (4.65, 7.6)]),
    ],
    'bubble-butterfly': [
        dict(name='orange left', drawn=[(2.0, 2.6), (4.0, 2.6), (3.75, 3.6), (3.5, 4.1), (2.0, 4.1)], pivot=(5.8, 4.95), axis=-14, fine=True, fill='net', top='orange body+blue right', cut=[(5.75, 5.0), (5.4, 4.5), (4.9, 3.9), (4, 3.45), (3.1, 3.4), (2.6, 3.7), (2.5, 4.6), (2.9, 5.5), (3.7, 5.85), (4.2, 5.85), (3.9, 6.3), (3.85, 6.9), (4.4, 7.18), (5, 7.1), (5.5, 6.6), (5.8, 5.6)]),
        dict(name='orange right', pivot=(5.8, 4.95), axis=-14, fine=True, fill='net', top='orange body', cut=[(5.95, 5.2), (5.85, 4.4), (5.85, 3.4), (6.2, 2.6), (6.8, 2.15), (7.5, 2.1), (8.05, 2.6), (8.3, 3.4), (8, 4.3), (7.5, 4.72), (8, 4.7), (8.4, 5.1), (8.35, 5.8), (7.9, 6.2), (7.2, 6.25), (6.5, 5.9)]),
        dict(name='orange body', fine=True, fill=None, pivot=(5.8, 4.95), cut=[(4.3, 3.25), (4.6, 3.02), (4.85, 3.3), (5.2, 3.7), (5.35, 3.65), (5.45, 3.15), (5.6, 2.75), (5.85, 2.65), (6.05, 2.9), (5.85, 3.2), (5.6, 3.25), (5.55, 3.65), (5.95, 4.05), (5.9, 4.5), (6.2, 5), (6.25, 5.55), (6.45, 6.2), (6.3, 6.6), (5.95, 6.4), (5.7, 5.85), (5.7, 5.55), (5.4, 4.9), (5.35, 4.6), (5.05, 4.3), (5.05, 3.9), (4.8, 3.5), (4.5, 3.6)]),
        dict(name='blue left', pivot=(2.2, 2.75), axis=17, fine=True, fill='net', top='blue body', cut=[(1.0, 1.1), (1.5, 1), (2, 1.4), (2.2, 2), (2.2, 2.4), (2.1, 3), (1.85, 3.3), (1.2, 3.4), (.7, 3.2), (.68, 2.7), (.95, 2.45), (.8, 1.8)]),
        dict(name='blue right', pivot=(2.2, 2.75), axis=17, fine=True, fill='net', top='blue body', cut=[(2.4, 2.4), (2.9, 2), (3.6, 1.83), (4.1, 2.1), (4.05, 2.7), (3.6, 3.15), (3.25, 3.2), (3.3, 3.7), (2.95, 4.05), (2.5, 3.85), (2.15, 3.2), (2.15, 2.9)]),
        dict(name='blue body', fine=True, fill=None, pivot=(2.2, 2.75), cut=[(2.15, 1.45), (2.35, 1.35), (2.5, 1.55), (2.45, 1.85), (2.75, 1.75), (2.95, 1.6), (3.1, 1.8), (2.95, 1.98), (2.65, 2), (2.65, 2.35), (2.5, 2.6), (2.35, 3.05), (2.1, 3.6), (1.85, 3.65), (1.8, 3.3), (1.95, 2.75), (2.1, 2.4), (2.05, 2.15), (2.25, 1.9), (2.3, 1.75)]),
    ],
    'bubble-flowerpop': [
        dict(name='can', pivot=(8.8, 9.6), fill='smooth', fine=True, cut=[(3.45, 7.35), (3.6, 6.8), (4.2, 6.25), (4.8, 6.2), (5.1, 6.7), (5.2, 7.2), (5.5, 7.35), (5.6, 6.8), (5.6, 6.4), (6.2, 6.05), (7.2, 5.97), (8, 6.1), (8.4, 6.45), (8.9, 6.2), (9.5, 6.35), (9.9, 7), (9.8, 7.9), (9.2, 8.5), (8.85, 9), (8.9, 9.4), (8.3, 9.8), (7, 9.9), (5.7, 9.8), (4.95, 9.4), (4.9, 9), (5.15, 8.7), (4.8, 8.3), (4.4, 7.95), (3.9, 7.8)]),
        dict(name='core', pivot=(4.38, 4.05), fill=None, cut=ell(4.375, 4.06, 1.82, 1.86)),
    ],
    'bubble-noads': [
        dict(name='sprout', behind=True, pivot=(5.1, 2.35), fill='clear', all=[(2, -.4), (8.2, -.4), (8.2, 2.08), (5.7, 2.12), (5.7, 2.3), (4.5, 2.3), (4.5, 2.12), (2, 2.08)], cut=[(4.55, 2.28), (4.7, 2.05), (4.2, 1.95), (3.2, 1.75), (2.6, 1.1), (2.4, .4), (3, 0), (4.1, .1), (4.8, .7), (5.15, 1.4), (5.6, .6), (6.4, .15), (7.6, .2), (7.8, .7), (7.5, 1.5), (6.8, 2), (5.7, 2.02), (5.65, 2.28)], under=[(4.6, 2.1), (5.65, 2.1), (5.65, 2.7), (4.6, 2.7)]),
        dict(name='screen', glint=True, cut=[(1.75, 3.5), (3, 3.3), (5, 3.25), (7, 3.35), (7.75, 3.7), (7.95, 5), (7.9, 7.6), (7.4, 8.2), (5, 8.35), (2.1, 8.2), (1.3, 7.6), (1.12, 6), (1.3, 4.4)]),
    ],
    'bubble-daily': [
        dict(name='bow', fine=True, pivot=(2.6, 7.6), fill=None, cut=[(.1, 6.9), (.5, 6), (1.2, 5.65), (2.2, 5.9), (2.6, 6.8), (3.1, 6.3), (4.2, 6.35), (3.6, 6.95), (4.6, 6.65), (5.5, 7.2), (5.4, 8.2), (4.7, 8.9), (3.6, 8.5), (3.8, 9.6), (3.2, 9.5), (2.5, 9.9), (2.2, 8.7), (1.5, 9.4), (.2, 8.9), (1, 8.1), (1.6, 7.9), (.5, 7.6)]),
        dict(name='lotus', fine=True, pivot=(6.4, 6.4), fill=None, cut=[(6.4, 6.42), (5.5, 6.3), (4.6, 6.15), (3.7, 5.85), (3, 5.35), (2.55, 4.65), (2.85, 4.4), (3.5, 4.4), (3.45, 3.4), (4, 3.22), (4.75, 3.4), (4.8, 2.7), (5.3, 2.1), (6, 1.7), (6.8, 2.1), (7.3, 2.75), (7.8, 2.35), (8.5, 2.22), (9, 3), (9.15, 4.3), (9.95, 4.4), (9.8, 5), (9.3, 5.45), (8.6, 5.9), (7.4, 6.3)]),
    ],
    'bubble-offer-bloom-chest': [
        dict(name='hand', pivot=(6.35, 4.25), fill='near', fine=True, clear=[(6.3, .5), (6.52, 1.9), (6.56, 2.55), (6.68, 3.0), (8.1, 3.3), (8.3, 3.7), (12, 3.7), (12, .5)], cut=[(6.05, 4.05), (6.5, 3.55), (6.95, 3), (6.65, 2.4), (6.7, 1.7), (7.2, 1.15), (7.9, .98), (8.7, 1.2), (9.1, 1.85), (9.1, 2.6), (8.7, 3.25), (8, 3.52), (7.55, 3.45), (7.1, 3.95), (6.6, 4.4), (6.25, 4.5)]),
        dict(name='coin', glint=True, cut=ell(7.9, 2.24, 1.17, 1.2)),
    ],
    'bubble-lucky': [
        dict(name='stalk left', behind=False, pivot=(3.85, 5.5), fill='near', fine=True, top='head', cut=[(3.55, 5.75), (3.45, 5.0), (3, 4.95), (2.85, 4.6), (3, 4.25), (3.35, 4.17), (3.7, 4.35), (3.75, 4.75), (4.05, 5.65)]),
        dict(name='stalk right', behind=False, pivot=(4.55, 5.4), fill='near', fine=True, top='head', cut=[(4.3, 5.65), (4.4, 4.8), (4.18, 4.4), (4.35, 4.1), (4.65, 4.03), (4.98, 4.25), (5, 4.6), (4.75, 4.85), (4.8, 5.65)]),
        dict(name='head', fine=True, fill=None, pivot=(4.4, 6.5), cut=[(3.3, 5.9), (3.6, 5.45), (4.1, 5.28), (4.7, 5.28), (5.2, 5.55), (5.5, 6), (5.4, 6.7), (4.4, 7), (3.5, 6.6)]),
        dict(name='coin', glint=True, cut=ell(6.55, 7.76, 1.68, 1.5)),
    ],
    'bubble-rooftop': [
        dict(name='roses', pivot=(4.95, 2.35), fill='clear', all=[(3.7, -.4), (6.3, -.4), (6.3, 2.0), (5.8, 2.3), (4.1, 2.45), (3.7, 2.0)], top='vase', cut=[(4.7, 2.45), (4.2, 2.35), (4, 1.6), (4.1, .9), (4.6, .6), (4.75, .1), (5.2, -.1), (5.7, .2), (5.75, .8), (6, 1), (5.8, 1.5), (5.75, 2.1), (5.3, 2.3), (5.2, 2.45)]),
        dict(name='vase', fill=None, pivot=(4.95, 3), cut=[(4.6, 2.2), (5.3, 2.2), (5.35, 2.4), (5.25, 2.6), (5.4, 3), (5.3, 3.5), (4.95, 3.7), (4.6, 3.5), (4.5, 3), (4.7, 2.6), (4.6, 2.4)]),
    ],
    'bubble-treasure': [
        dict(name='scarf', behind=True, fine=True, tight=True, pivot=(2.95, 5.2), fill='clear', cut=[(2.75, 4.75), (2.2, 4.5), (1.2, 4.45), (.5, 4.55), (.5, 5), (.9, 5.35), (1.3, 5.6), (.7, 5.8), (.6, 6.05), (1.2, 6.25), (2.1, 6.1), (2.65, 5.9), (2.85, 5.4)], under=[(2.6, 4.8), (3.5, 4.9), (3.5, 5.8), (2.6, 5.8)]),
    ],
    'bubble-gardenrace': [
        dict(name='flag', behind=True, pivot=(3.05, 5.6), fill='clear', all=[(-.4, 2.7), (2.1, 2.7), (2.15, 3.3), (2.4, 3.9), (2.75, 4.75), (2.6, 5.3), (1.2, 6.4), (-.4, 6.4)], cut=[(2.65, 5.35), (1.6, 5.75), (.6, 6.25), (.3, 6), (-.1, 4.7), (.1, 4.4), (1, 3.95), (1.4, 3.75), (1.15, 3.35), (1.3, 3), (1.7, 2.85), (2.1, 3), (2.15, 3.5), (2.5, 4.1), (3.05, 5.15)], under=[(2.5, 5), (3.3, 5), (3.7, 6), (2.9, 6)]),
        dict(name='stalk left', behind=True, pivot=(8.35, 5.3), fill='clear', cut=[(8.0, 5.12), (8.08, 4.5), (7.88, 4.2), (7.93, 3.75), (8.3, 3.45), (8.75, 3.65), (8.86, 4.05), (8.62, 4.5), (8.6, 5.06)], all=[(8.0, 3.4), (8.7, 3.4), (8.9, 3.8), (8.88, 4.3), (8.7, 4.6), (8.66, 4.95), (8.04, 4.95)], under=[(8.05, 4.95), (8.6, 4.95), (8.6, 5.6), (8.05, 5.6)]),
        dict(name='stalk right', behind=True, pivot=(8.95, 5.4), fill='clear', all=[(8.95, 3.4), (10.4, 3.4), (10.4, 4.9), (9.4, 5.02), (8.76, 5.0), (8.95, 4.4)], cut=[(8.72, 5.06), (9.05, 4.4), (8.95, 4.1), (9.05, 3.75), (9.5, 3.55), (10, 3.8), (10.1, 4.2), (9.8, 4.6), (9.4, 4.7), (9.2, 5.25)], under=[(8.75, 4.9), (9.3, 5), (9.1, 5.7), (8.55, 5.6)]),
    ],
    'bubble-balloonbattle': [
        dict(name='basket', pivot=(5, 5.6), fill='near', fine=True, clear=[(-2, 5), (.9, 5), (1.5, 5.55), (2, 5.92), (2.9, 6.28), (4, 6.54), (5, 6.62), (6, 6.54), (7.1, 6.28), (8, 5.92), (8.5, 5.55), (9.1, 5), (12, 5), (12, 12), (-2, 12)], cut=[(1.65, 5.45), (1.95, 5.3), (2.5, 5.3), (2.75, 5.6), (2.65, 6.1), (3, 7.3), (4, 7.2), (6, 7.2), (6.95, 7.35), (7.35, 6), (7.25, 5.6), (7.6, 5.3), (8.1, 5.32), (8.32, 5.6), (7.95, 6.2), (7.6, 7.4), (7.95, 7.8), (7.6, 8.5), (7.3, 9.6), (6, 10), (4, 10), (2.7, 9.6), (2.4, 8.5), (2, 7.9), (2.2, 7.4), (2.5, 7.3), (2, 6.1)]),
    ],
    'bubble-easter': [
        dict(name='comb', behind=True, recolour=True, fine=True, pivot=(4.6, 1.7), fill='clear', cut=[(5.75, 1.25), (5.5, 1.12), (4.9, 1.05), (4.2, 1.25), (3.7, 1.75), (3.45, 2.3), (3.35, 2.8), (2.9, 2.8), (2.55, 2.4), (2.6, 1.9), (2.95, 1.7), (2.8, 1.1), (3.2, .6), (3.95, .6), (4.1, .1), (4.8, -.1), (5.5, .2), (5.8, .8)], under=[(3.5, 1.7), (4.4, 1.1), (5.6, 1.1), (5.6, 1.9), (4.2, 2.6), (3.15, 2.9)]),
        dict(name='egg', glint=True, cut=[(8.05, 3.05), (8.8, 3.4), (9.3, 4.3), (9.55, 5.3), (9.3, 6.3), (8.6, 7), (7.8, 7.2), (7, 6.95), (6.6, 6.6), (6.95, 6.3), (7.05, 5.6), (7.1, 5.05), (6.3, 4.9), (6.1, 4.7), (6.6, 3.9), (7.2, 3.3)]),
    ],
    'bubble-summer-fest': [
        dict(name='flag', behind=True, tight=True, pivot=(4.98, .8), fill='clear', cut=[(5.12, .3), (5.6, .1), (6.1, .4), (6.7, .5), (7.5, .5), (7.4, 1), (7.4, 1.5), (6.5, 1.55), (5.9, 1.4), (5.4, 1.3), (5.12, 1.28)], under=[(4.95, .35), (5.14, .35), (5.14, 1.2), (4.95, 1.2)]),
    ],
    'promo-challenge-board': [
        dict(name='sun', pivot=(5, 1.72), fill=None, cut=[(3.45, 1.35), (3.9, 1.15), (3.8, .5), (4.3, .5), (4.65, .55), (5, .05), (5.35, .55), (5.7, .45), (6.2, .5), (6.1, 1.15), (6.55, 1.35), (6.1, 1.7), (5, 1.74), (3.9, 1.7)]),
        dict(name='board', glint=True, cut=[(1.95, 2.1), (8.05, 2.1), (8.05, 7.8), (1.95, 7.8)], sharp=True),
    ],
}


def smooth(points, w, h, scale, sharp=False):
    """The outline through the points (a closed Catmull-Rom curve), in pixels of a scaled canvas."""
    p = np.array(points, float) * [w * scale / 10, h * scale / 10]
    if sharp or len(p) < 5:
        return p
    out = []
    n = len(p)
    for i in range(n):
        a, b, c, d = p[i - 1], p[i], p[(i + 1) % n], p[(i + 2) % n]
        for t in np.linspace(0, 1, 8, endpoint=False):
            out.append(.5 * ((2 * b) + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
    return np.array(out)


def mask_of(points, w, h, sharp=False):
    """An outline's mask, 0 to 1, its edge antialiased."""
    s = 4
    im = Image.new('L', (w * s, h * s))
    ImageDraw.Draw(im).polygon([tuple(q) for q in smooth(points, w, h, s, sharp)], fill=255)
    return np.asarray(im.resize((w, h), Image.BOX), np.float32) / 255


def refine(rgb, alpha, mask):
    """The hand's outline pulled onto the picture's own edges (GrabCut within a band round it)."""
    m8 = np.uint8(mask > .5)
    k = cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (3, 3))
    inner = cv2.erode(m8, k, iterations=5)
    outer = cv2.dilate(m8, k, iterations=4)
    gc = np.full(mask.shape, cv2.GC_BGD, np.uint8)
    gc[outer > 0] = cv2.GC_PR_BGD
    gc[m8 > 0] = cv2.GC_PR_FGD
    gc[inner > 0] = cv2.GC_FGD
    shown = np.uint8(rgb * alpha[..., None] + np.array([70, 120, 190.]) * (1 - alpha[..., None]))
    cv2.setRNGSeed(1)
    cv2.grabCut(shown[..., ::-1].copy(), gc, None, np.zeros((1, 65)), np.zeros((1, 65)), 6, cv2.GC_INIT_WITH_MASK)
    got = np.uint8((gc == cv2.GC_FGD) | (gc == cv2.GC_PR_FGD))
    got = cv2.morphologyEx(cv2.morphologyEx(got, cv2.MORPH_OPEN, k), cv2.MORPH_CLOSE, k)
    return cv2.GaussianBlur(got.astype(np.float32), (0, 0), 1.0)


def nearest(values, known):
    """Each unknown pixel takes the nearest known one's values."""
    _, labels = cv2.distanceTransformWithLabels(np.uint8(~known), cv2.DIST_L2, 5, labelType=cv2.DIST_LABEL_PIXEL)
    ys, xs = np.nonzero(known)
    at = np.zeros(labels.max() + 1, np.int64)
    at[labels[ys, xs]] = np.arange(len(ys))
    pick = at[labels]
    return values[ys[pick], xs[pick]]


def net_fill(rgba, hole):
    """The butterflies' net behind them: its hoop from the picture's own ring at the same distance from its middle, its strings by the
    two steps they repeat in ((-27, 8) and (8, 27) px, measured on the open part)."""
    h, w = hole.shape
    yy, xx = np.mgrid[0:h, 0:w].astype(float)
    cx, cy, rx, ry = 5.09 * w / 10, 3.78 * h / 10, 3.18 * w / 10, 3.18 * h / 10
    r = np.hypot((xx - cx) / rx, (yy - cy) / ry)
    a = np.arctan2((yy - cy) / ry, (xx - cx) / rx)
    out = rgba.copy()
    n_r, n_a = 240, 720
    polar = np.zeros((n_r, n_a, 4), np.float32)
    seen = np.zeros((n_r, n_a), bool)
    rr = .8 + np.arange(n_r) / n_r * .25
    aa = -np.pi + np.arange(n_a) / n_a * 2 * np.pi
    X = np.clip(np.round(cx + rx * rr[:, None] * np.cos(aa)[None]).astype(int), 0, w - 1)
    Y = np.clip(np.round(cy + ry * rr[:, None] * np.sin(aa)[None]).astype(int), 0, h - 1)
    polar[:] = rgba[Y, X]
    seen[:] = ~hole[Y, X]
    for i in range(n_r):
        k = seen[i]
        if k.sum() < 8:
            continue
        for c in range(4):
            polar[i, ~k, c] = np.interp(aa[~k], aa[k], polar[i, k, c], period=2 * np.pi)
    ri = np.clip(((r - .8) / .25 * n_r).astype(int), 0, n_r - 1)
    ai = ((a + np.pi) / (2 * np.pi) * n_a).astype(int) % n_a
    ring = hole & (r > .86) & (r < 1.05)
    out[ring] = polar[ri[ring], ai[ring]]
    out[hole & (r >= 1.05)] = 0
    inside = hole & (r <= .86)
    out[inside] = 0
    left = inside.copy()
    for k, m in sorted(((k, m) for k in range(-12, 13) for m in range(-12, 13)), key=lambda q: q[0] ** 2 + q[1] ** 2):
        dx, dy = -27 * k + 8 * m, 8 * k + 27 * m
        ys, xs = np.nonzero(left)
        sx, sy = xs + dx, ys + dy
        ok = (sx >= 0) & (sx < w) & (sy >= 0) & (sy < h)
        ys, xs, sx, sy = ys[ok], xs[ok], sx[ok], sy[ok]
        ok = ~hole[sy, sx] & (r[sy, sx] < .78)
        out[ys[ok], xs[ok]] = rgba[sy[ok], sx[ok]]
        left[ys[ok], xs[ok]] = False
    return out


def cut_all(name, parts):
    im = Image.open(os.path.join(DECOR, name + '.png')).convert('RGBA')
    a = np.asarray(im, np.float32)
    rgb, alpha = a[..., :3], a[..., 3] / 255
    h, w = alpha.shape
    masks = {}
    for part in parts:
        m = mask_of(part['cut'], w, h, part.get('sharp', False))
        if part.get('fine'):
            hand = m
            m = refine(rgb, alpha, m)
            if part.get('drawn'):
                # Where another part covers it the picture has no edge of its own: the hand's outline stays.
                hid = mask_of(part['drawn'], w, h, True)
                m = m * (1 - hid) + hand * hid
        # A pixel or so round it goes with the part, so no outline of it stays behind.
        if not part.get('glint') and not part.get('tight'):
            m = cv2.GaussianBlur(cv2.dilate(m, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (3, 3)), iterations=1), (0, 0), .7)
        if part.get('all'):
            m = np.maximum(m, mask_of(part['all'], w, h, True))
        masks[part['name']] = m

    def tops(part):
        m = np.zeros((h, w), np.float32)
        for t in (part.get('top') or '').split('+'):
            if t:
                m = np.maximum(m, masks[t])
        return m

    rest = np.dstack([rgb, alpha * 255])
    for part in parts:
        if part.get('glint') or part['fill'] is None:
            continue
        # What covers the part is drawn after it, so its place is filled too.
        m = masks[part['name']]
        grown = cv2.dilate(np.uint8(np.maximum(m, tops(part)) > .02), np.ones((3, 3), np.uint8), iterations=3) > 0
        if part['fill'] == 'clear':
            rest[..., 3] *= 1 - m
            continue
        if part['fill'] == 'net':
            net = np.maximum.reduce([masks[q['name']] for q in parts])
            hole = cv2.dilate(np.uint8(net > .02), np.ones((3, 3), np.uint8), iterations=5) > 0
            put = np.clip(cv2.dilate(net, np.ones((3, 3), np.uint8), iterations=4) * 12, 0, 1)[..., None]
            whole = np.dstack([rgb, alpha * 255])
            rest = whole * (1 - put) + net_fill(whole, hole) * put
            continue
        filled = nearest(rest, ~grown)
        if part['fill'] == 'smooth':
            c = cv2.inpaint(np.uint8(rest[..., :3]), np.uint8(grown | (rest[..., 3] < 250)) * 255, 5, cv2.INPAINT_TELEA)
            filled = np.dstack([c.astype(np.float32), filled[..., 3]])
        if part.get('clear'):
            open_ = mask_of(part['clear'], w, h, True)
            body = filled.copy()
            solid = nearest(rest, ~grown & (rest[..., 3] > 250))
            body[..., :3], body[..., 3] = solid[..., :3], 255
            filled = body
            filled[..., 3] = 255 * (1 - open_)
        put = np.clip(np.maximum(m, tops(part)) * 12, 0, 1)[..., None]
        rest = rest * (1 - put) + cv2.GaussianBlur(filled, (0, 0), 1.2) * put
    # Crumbs of a part left on their own in the rest go.
    n, labels, stats, _ = cv2.connectedComponentsWithStats(np.uint8(rest[..., 3] > 8))
    for i in range(1, n):
        if stats[i, cv2.CC_STAT_AREA] < .01 * w * h:
            rest[labels == i, 3] = 0
    cells = []
    for part in parts:
        m = masks[part['name']]
        if part.get('glint'):
            cell = np.dstack([np.full_like(rgb, 255), 255 * m * alpha])
        else:
            cell = np.dstack([rgb, 255 * m * alpha])
            if part.get('under') or part.get('top'):
                # The part goes on behind what covers it, in its own colours a little in from its edge.
                disc = cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (3, 3))
                inside = cv2.erode(np.uint8((m * alpha > .97) & (tops(part) < .03)), disc, iterations=4 if part.get('top') else 6) > 0
                cover = mask_of(part['under'], w, h) if part.get('under') else None
                far = nearest(np.dstack([rgb, np.full_like(alpha, 255)]), inside)
                if part.get('under'):
                    add = np.clip(cover - m * alpha, 0, 1)
                    total = np.clip(m * alpha + add, 0, 1)
                    k = np.clip(cover, 0, 1)[..., None] if part.get('recolour') else np.where(total > 0, add / np.maximum(total, 1e-3), 0)[..., None]
                    cell = np.dstack([rgb * (1 - k) + far[..., :3] * k, 255 * total])
                else:
                    k = (cv2.dilate(np.uint8(tops(part) > .03), disc, iterations=2) > 0)[..., None]
                    cell = np.dstack([np.where(k, far[..., :3], rgb), np.where(k[..., 0], 255 * m, cell[..., 3])])
        cells.append(cell)
    return a, rest, cells


def small(cell, size):
    """Scaled down in premultiplied colour, straight alpha again."""
    p = cell.copy() / 255
    p[..., :3] *= p[..., 3:]
    chans = [np.asarray(Image.fromarray(p[..., i].astype(np.float32)).resize(size, Image.BOX if size[0] * 2 < cell.shape[1] else Image.LANCZOS), np.float32) for i in range(4)]
    p = np.clip(np.dstack(chans), 0, 1)
    al = p[..., 3:]
    p[..., :3] = np.where(al > 1e-3, p[..., :3] / np.maximum(al, 1e-3), 0)
    return np.uint8(np.round(np.clip(p, 0, 1) * 255))


def over(under, top):
    ta, ua = top[..., 3:] / 255., under[..., 3:] / 255.
    o = ta + ua * (1 - ta)
    return np.dstack([np.where(o > 0, (top[..., :3] * ta + under[..., :3] * ua * (1 - ta)) / np.maximum(o, 1e-6), 0), o * 255])


def main():
    look = sys.argv[sys.argv.index('--look') + 1] if '--look' in sys.argv else None
    todo, rigs, worst = [], [], []
    for name, parts in PICTURES.items():
        whole, rest, cells = cut_all(name, parts)
        h, w = whole.shape[:2]
        k = SIDE / max(w, h)
        size = (round(w * k), round(h * k))
        shrunk = [small(c, size) for c in [rest] + cells]
        # The parts over the rest must give the picture back.
        back = np.zeros((size[1], size[0], 4))
        for p, c in zip(parts, shrunk[1:]):
            if p.get('behind') and not p.get('glint'):
                back = over(back, c)
        back = over(back, shrunk[0])
        for p, c in zip(parts, shrunk[1:]):
            if not p.get('behind') and not p.get('glint'):
                back = over(back, c)
        true = small(whole, size).astype(float)
        diff = np.abs(back[..., :3] * back[..., 3:] - true[..., :3] * true[..., 3:]).max(-1) / 255
        worst.append((name, float(np.percentile(diff, 99.5)), float(diff.max())))
        entry = dict(name=name, w=size[0], h=size[1], cells=[])
        for i, c in enumerate(shrunk):
            ys, xs = np.nonzero(c[..., 3] > 2)
            x0, x1, y0, y1 = xs.min(), xs.max() + 1, ys.min(), ys.max() + 1
            todo.append(dict(img=c[y0:y1, x0:x1], entry=entry, i=i))
            entry['cells'].append(dict(at=(x0, y0, x1, y1), part=None if i == 0 else parts[i - 1]))
        rigs.append(entry)
        if look:
            os.makedirs(look, exist_ok=True)
            tiles = [true, back] + [c.astype(float) for c in shrunk]
            o = Image.new('RGB', ((size[0] + 8) * len(tiles), size[1] + 8), (70, 120, 190))
            for i, t in enumerate(tiles):
                t = Image.fromarray(np.uint8(t))
                bg = Image.new('RGB', t.size, (70, 120, 190) if i < 2 else (255, 0, 255))
                bg.paste(t, (0, 0), t)
                o.paste(bg, (i * (size[0] + 8), 4))
            o.save(os.path.join(look, name + '.png'))
    extra = {}
    for n, img in lights():
        extra[n] = dict(name='light ' + n, cells=[{}])
        todo.append(dict(img=img, entry=extra[n], i=0))
    # Laid out in rows, the tallest first.
    todo.sort(key=lambda t: (-t['img'].shape[0], t['entry']['name'], t['i']))
    x = y = MARGIN
    row = width = 0
    for t in todo:
        hh, ww = t['img'].shape[:2]
        if x + ww + MARGIN > WIDE:
            x, y, row = MARGIN, y + row + 2 * MARGIN, 0
        t['at'] = (x, y)
        x += ww + 2 * MARGIN
        row = max(row, hh)
        width = max(width, x - MARGIN)
    height = y + row + MARGIN
    sheet = np.zeros((height, width, 4), np.uint8)
    for t in todo:
        hh, ww = t['img'].shape[:2]
        px, py = t['at']
        sheet[py:py + hh, px:px + ww] = t['img']
        t['entry']['cells'][t['i']]['cell'] = (px, py, px + ww, py + hh)
    Image.fromarray(sheet).save(os.path.join(DECOR, 'bubble-idle.png'), optimize=True)
    write(rigs, {n: e['cells'][0]['cell'] for n, e in extra.items()}, width, height)
    for n, p, m in worst:
        print(f'{n:28} differs from the picture by {p:6.1f} (99.5 %), {m:6.1f} at most')
    print('sheet', width, 'x', height)


def lights():
    """The little lights the acts use, made here: a four-pointed sparkle in a warm halo, a soft candle light and a pale bubble."""
    def grid(n):
        yy, xx = np.mgrid[0:n, 0:n] + .5
        return (xx - n / 2) / (n / 2), (yy - n / 2) / (n / 2)
    x, y = grid(72)
    r = np.hypot(x, y)
    arm = np.clip((.86 - np.sqrt(np.abs(x) / .92) - np.sqrt(np.abs(y))) * 9 + .5, 0, 1)
    halo = np.clip(1 - r, 0, 1) ** 2.2 * .55
    a = arm + halo * (1 - arm)
    k = np.where(a > 0, arm / np.maximum(a, 1e-3), 0)[..., None]
    star = np.dstack([np.array([255, 255, 246]) * k + np.array([255, 226, 120]) * (1 - k), a * 255])
    x, y = grid(64)
    glow = np.dstack([np.full((64, 64, 3), [255, 214, 112.]), np.clip(1 - np.hypot(x, y), 0, 1) ** 1.7 * 205])
    x, y = grid(28)
    r = np.hypot(x, y)
    disc = np.clip((.86 - r) * 14, 0, 1)
    shine = np.clip(1 - np.hypot(x + .3, y + .32) / .3, 0, 1)
    bead = np.dstack([np.full((28, 28, 3), 255.), disc * np.clip(.34 + .5 * np.clip((r - .5) / .36, 0, 1) + shine * .6, 0, 1) * 255])
    return [('Star', np.uint8(star)), ('Glow', np.uint8(glow)), ('Bead', np.uint8(bead))]


def f(v):
    return f'{v:.4f}'.rstrip('0').rstrip('.') + 'f'


def write(rigs, extra, width, height):
    o = ['// Written by tools/home-bubbles/bubble_sheet.py from the cells of Decor/bubble-idle.png; do not edit by hand.',
         'namespace Bloomlings.Client.UI.Design', '{',
         '    /// <summary>The cells of Home\'s bubbles\' sheet (<c>Decor/bubble-idle.png</c>): each picture\'s rest and its moving parts (<see cref="BubbleRig"/>).</summary>',
         '    public static class BubbleIdleSheet', '    {',
         f'        public const int Width = {width}, Height = {height};', '',
         '        /// <summary>The little lights of the acts: a sparkle, a candle\'s light and a pale bubble.</summary>',
         '        public static readonly Box ' + ', '.join(f'{n} = {box(b)}' for n, b in extra.items()) + ';', '',
         '        /// <summary>Every picture that has moving parts.</summary>',
         '        public static readonly BubbleRig[] Rigs =', '        {']
    for r in rigs:
        c0 = r['cells'][0]
        o.append(f"            new BubbleRig(\"{r['name']}\", {r['w']}f, {r['h']}f, {box(c0['cell'])}, {box(c0['at'])},")
        for i, c in enumerate(r['cells'][1:]):
            p = c['part']
            px, py = p.get('pivot', (5, 5))
            layer = 'Glint' if p.get('glint') else 'Behind' if p.get('behind') else 'Over'
            end = '),' if i == len(r['cells']) - 2 else ','
            o.append(f"                new BubblePart(\"{p['name']}\", BubbleLayer.{layer}, {box(c['cell'])}, {box(c['at'])}, {f(px / 10 * r['w'])}, {f(py / 10 * r['h'])}, {f(p.get('axis', 0))}){end}")
    o += ['        };', '    }', '}', '']
    with open(KIT, 'w') as fh:
        fh.write('\n'.join(o))


def box(b):
    return f'new Box({b[0]}f, {b[1]}f, {b[2]}f, {b[3]}f)'


if __name__ == '__main__':
    main()
