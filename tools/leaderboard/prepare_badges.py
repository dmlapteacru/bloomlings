"""The Bloom League's round badges and the Leaderboard's background (the owner's pictures of 2026-12-16).

Usage: python3 -I tools/leaderboard/prepare_badges.py <source dir> <Decor dir>

The source dir holds the owner's originals as delivered: badge-red.png (the crowned one), badge-blue.png,
badge-purple.png, badge-green.png, badge-bronze.png, badge-silver.png (512 x 512 RGBA each) and background.png
(841 x 1870, the blue page with its rows of sprouts). Every badge is cut by one box (the union of their opaque
parts, so their rings stand on the same circle and the crown rises over it), resized with premultiplied Lanczos to
BADGE_HEIGHT and written as leaderboard-badge-<tier>.png; the background is written as leaderboard-background.jpg
unchanged in size.
"""
import sys
from pathlib import Path

from PIL import Image

TIERS = ("red", "blue", "purple", "green", "bronze", "silver")
BADGE_HEIGHT = 288
GUTTER = 2


def premultiplied_resize(im, size):
    im = im.convert("RGBA")
    r, g, b, a = im.split()
    rgb = Image.merge("RGB", (r, g, b))
    black = Image.new("RGB", im.size, (0, 0, 0))
    pre = Image.composite(rgb, black, a)
    pre = pre.resize(size, Image.LANCZOS)
    a2 = a.resize(size, Image.LANCZOS)
    out = Image.new("RGBA", size)
    px_pre, px_a, px = pre.load(), a2.load(), out.load()
    for y in range(size[1]):
        for x in range(size[0]):
            al = px_a[x, y]
            if al == 0:
                px[x, y] = (0, 0, 0, 0)
            else:
                cr, cg, cb = px_pre[x, y]
                px[x, y] = (min(255, cr * 255 // al), min(255, cg * 255 // al), min(255, cb * 255 // al), al)
    return out


def main(source, decor):
    source, decor = Path(source), Path(decor)
    pictures = {t: Image.open(source / f"badge-{t}.png").convert("RGBA") for t in TIERS}
    box = None
    for im in pictures.values():
        b = im.getchannel("A").point(lambda v: 255 if v > 8 else 0).getbbox()
        box = b if box is None else (min(box[0], b[0]), min(box[1], b[1]), max(box[2], b[2]), max(box[3], b[3]))
    box = (max(0, box[0] - GUTTER), max(0, box[1] - GUTTER), box[2] + GUTTER, box[3] + GUTTER)
    width = round(BADGE_HEIGHT * (box[2] - box[0]) / (box[3] - box[1]))
    print("crop", box, "->", (width, BADGE_HEIGHT))
    for tier, im in pictures.items():
        out = premultiplied_resize(im.crop(box), (width, BADGE_HEIGHT))
        out.save(decor / f"leaderboard-badge-{tier}.png", optimize=True)
    background = Image.open(source / "background.png").convert("RGB")
    background.save(decor / "leaderboard-background.jpg", quality=90, optimize=True)
    print("background", background.size)


if __name__ == "__main__":
    main(sys.argv[1], sys.argv[2])
