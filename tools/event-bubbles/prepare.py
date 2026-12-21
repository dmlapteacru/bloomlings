#!/usr/bin/env python3
"""Home's bubble pictures of the Easter and summer event levels, from the owner's event scene packs (2026-12-10).

Usage: python3 -I tools/event-bubbles/prepare.py

- bubble-easter.png: the hen with the egg (content/events/easter/scenes, Egg Trail Parade), cropped to its pixels.
- bubble-summer-fest.png: the festival tent (content/events/summer-fest/scenes, Festival Meadow) without its side
  cloths, ropes and last rows, where the scene's other layers had bitten into it, cropped to its pixels.

Both are stand-ins from the owner's own art until the events have bubble pictures of their own.
"""
import os

from PIL import Image, ImageChops, ImageDraw

REPO = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..")
OUT = os.path.join(REPO, "client/Assets/Bloomlings/Art/Decor/Resources/Decor")


# The tent (in its picture's pixels): the eaves' height, their ends, the foot.
EAVES, LEFT, RIGHT, FOOT = 206, 117, 511, 414


def save(im, name):
    im = im.crop(im.getchannel("A").point(lambda a: 255 if a > 8 else 0).getbbox())
    im.save(os.path.join(OUT, name), optimize=True)
    print(name, im.size)


hen = Image.open(os.path.join(REPO, "content/events/easter/scenes/easter-egg_trail_parade-hen.png")).convert("RGBA")
save(hen, "bubble-easter.png")

tent = Image.open(os.path.join(REPO, "content/events/summer-fest/scenes/summer-fest-festival_meadow-tent.png")).convert("RGBA")
alpha = tent.getchannel("A")
# Under the roof only what stands between its eaves: the side cloths with their ropes and the bitten corner go.
shape = Image.new("L", tent.size, 0)
draw = ImageDraw.Draw(shape)
draw.rectangle((0, 0, tent.width, EAVES), fill=255)
draw.polygon([(LEFT, EAVES), (RIGHT, EAVES), (RIGHT + 4, FOOT), (LEFT + 22, FOOT)], fill=255)
kept = ImageChops.multiply(alpha, shape)
tent.putalpha(kept)
save(tent, "bubble-summer-fest.png")
