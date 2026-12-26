"""Summer Bingo's pictures for the game, with their records.

    python3 tools/summer-bingo/sheet.py <props dir>      (rendered by props.py, README.md)

`summerbingo-things.png`: a shell, a starfish and a ball, three cells of 200 px, among the coins of its chests. `frame-summer-fest.png`: the summer's profile frame, 1254 px as the
owner's. `summerbingo-beach.jpg`, `summerbingo-meadow.jpg`: the owner's two summer scenes
without their objects, softened and a breath darker, so that the cards stand out before them (as every background of his in the game)."""
import os, sys
import numpy as np
from PIL import Image, ImageFilter
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [os.path.join(HERE, '..', 'artkit')]
from sheet import DECOR, REPO, Props, fit, jpeg
from records import records
SCENES = os.path.join(REPO, 'content/events/summer-fest/scenes'); CELL = 200


def main(folder):
    P = Props(folder); o = Image.new('RGBA', (3 * CELL, CELL))
    for i, n in enumerate(('shell', 'starfish', 'ball')):
        im = P.pic(n); im = im.crop(im.getchannel('A').getbbox()); im = fit(im, 186 / max(im.size)); o.alpha_composite(im, (i * CELL + (CELL - im.width) // 2, (CELL - im.height) // 2))
    o.save(os.path.join(DECOR, 'summerbingo-things.png'), optimize=True)
    # the profile frame on the owner's frames' canvas of 1254, its own middle in the canvas' middle (`ProfileFrameMotion.SummerShore`)
    im, (x, y) = P.pic('frame'), P.table['frame']['foot']; o = Image.new('RGBA', (1254, 1254)); o.alpha_composite(im, (round(627 - x), round(627 - y))); o.save(os.path.join(DECOR, 'frame-summer-fest.png'), optimize=True)
    for name, scene in (('beach', 'sunny_beach_day'), ('meadow', 'festival_meadow')):
        im = Image.open(f'{SCENES}/summer-fest-{scene}-background.jpg').convert('RGB').filter(ImageFilter.GaussianBlur(2.2)); jpeg(Image.fromarray((np.asarray(im) * .95).astype(np.uint8)), f'summerbingo-{name}', 88)
    whose = "The owner's (owner's statement, 2026-12-10)"
    records('summer-bingo', "Summer Bingo's page (Summer Fest, 2026-12-26)", "The owner's word of 2026-12-26 (\"we make the bingo\"), made by `tools/summer-bingo/`. The level pictures on its cards are drawn by the game from the levels' own data (`UiRaster.CubePicture`).", '`tools/summer-bingo/sheet.py`', [
        ('summerbingo-things.png', 'Summer Bingo: a shell, a starfish and a beach ball among the coins of its chests (modelled in `props.py`, `tools/artkit/beach.py`)'),
        ('frame-summer-fest.png', "Profile frame Summer Shore, in Summer Bingo's grand prize: a white and blue rope between gold hoops, hibiscus, a ball, a starfish, a shell (modelled in `props.py`; a stand-in until the owner gives his own)"),
        ('summerbingo-beach.jpg', "Summer Bingo: the shore behind the first two cards, softened", '`content/events/summer-fest/scenes/summer-fest-sunny_beach_day-background.jpg`', whose),
        ('summerbingo-meadow.jpg', "Summer Bingo: the festival meadow behind the other two cards, softened", '`content/events/summer-fest/scenes/summer-fest-festival_meadow-background.jpg`', whose)])


if __name__ == '__main__': main(sys.argv[1])
