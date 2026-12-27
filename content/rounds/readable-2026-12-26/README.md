# Readable boards (2026-12-26)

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

**All of them** ("Да, перерисуй все 68 больших сцен", the owner, the same day)

- `STYLE.md`: how a scene is drawn, for whoever draws the next ones. `lib.py` (the painter and the numbers), `motifs.py` and the events' own
  `valentine_kit.py`, `easter_kit.py`, `summer_kit.py`: hearts, eggs, flowers, bunnies, tents.
- `scenes/<code>.py`: one script a scene. `python3 check.py P9231` draws it beside the old one (`was.json`) into `work/` (not kept) and says what is wrong;
  `python3 try.py P9231` builds a trial level outside the repository; `python3 sheet.py out.png P9231 ...` a sheet.
- `small.py`: the 99 small event pictures folded to nine shades and pushed apart (`small-<event>.json`); browns stay brown, no colour fades or glares.
- Into the events: `python3 check.py <all codes>`, `python3 apply.py --repo [event]`, `node build.mjs [event]`, `node finish.mjs [event]` (pictures still without a level) and
  `node finish.mjs --hards [event]` (a Hard for every fifth position), then `tools/rounds/events.mjs series` and `export`,
  the event's `published/` (`content/events/README.md`) and for the summer `tools/summer-bingo/cards.py`.
- A picture with little in it comes out too easy: things in front of one another, inner parts, and fewer colours at the edge make it a level.
