# Readable boards (a trial, 2026-12-26)

The owner's word of that day, over four levels of Summer Bingo: twelve shades help to recognise the picture but are hard to play; boards of 2000 cells and
more should be rare, half as many; the shades more distinct; and the colours lie scattered over the picture, so the eye cannot find the one it needs.

**The study** (`python3 lib.py`): a patch is one connected area of one colour, a crumb a patch of one to three cells.

| Levels | Cells | Shades | Patches | Crumbs | Closest two shades (CIEDE2000) |
|---|---|---|---|---|---|
| Main game (350) | 982 | 9 | 63 | 26 | 20 |
| Large event scenes (68, from 1340 cells) | 1936 | 12 | 237-295 | 158-203 | 20 |

The scatter is the main cause: a large scene has four to five times the patches of a main level, two thirds of them crumbs. Cleaning by rule (merging the
crumbs, folding shades) takes the scatter away and the picture with it (a melon, a pineapple become blobs), so a scene is drawn again.

**The trial** (`four.py`, `four.json`: P9136, P9140, P9144, P9142): few big things of the same subject, one dark outline, light and shade from the picture's own
shades, nine shades with the outline and every two at least 28 apart, 26-55 patches and 0-8 crumbs, 1444-1600 cells. What it taught:

- several colours must reach the picture's edge, or only one can be worked on at the start: a frame of one colour round everything made the market too
  hard to build and long to play;
- no accents on such a picture (`recolor`): the builder's dots are crumbs again;
- all four build into Normal levels in the usual zone within a minute.

Nothing here is in the game: it waits for the owner's word.
