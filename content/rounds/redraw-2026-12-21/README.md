# Redrawn level pictures (2026-12-21, in the game since 2026-12-22)

The owner's word of 2026-12-21: some large scenes look worse on the bigger board, small pictures such as the cupcake spend their
cubes on the background; go over every picture, main and event, and offer variants. Their word of 2026-12-22: the **cleaner** variant for
every round, the tones of one picture never too close, each round keeping its difficulty and its mechanic.

**The study**

- `all.json`: the 417 levels' pictures as they were (main 250, Valentine 51, Easter 52, summer 64).
- `svg/<set>-<n>.svg`: 206 redraws (106 main, all 100 small event pictures), one unit a cell; `BRIEF.md` is how they are drawn.
  `python3 draw.py svg/<file>… --sheet out.png` converts, checks (colours, ΔE2000, size) and writes `out/<set>-<n>.json`.
- `scenes.py`: the 67 large scenes, A cleaned of single stray cubes (`clean.py`, near shades fold, contrasting details stay), B a close-up.
- `build.py` + `page.html`: the page with every picture before and after (`kartinki.html`, not committed).

**What went into the game**

- `tune.py`: moves a set of colours apart by small steps, none farther than a given ΔE2000 from where it was. The round palette's 24
  colours moved by at most 4 and their closest pair went from 14.0 to 20.2 (`pal4.json`; `tools/rounds/engine/palette.cjs`,
  `RoundMaterial.cs`).
- `events_final.py` → `events.json` → `apply_events.py`: all 167 event pictures, their own colours at least ΔE2000 20 apart
  (`content/events/<event>/palette-clean.json`); the 67 large scenes drawn on fewer cells (`shrink.py`, 1400–2700), so their sizes
  make a ladder; the scenes with small faces kept the most cells.
- `soft.py`: the event colours again, each as near its original as 20 apart allows (tune.py had made the large scenes garish); `accents.py`: the
  colour each accent of a banked level is shown in.
- `seam.py`: takes single rows and columns out of a picture past its level's size (L8, L49, L238).
- `main_final.py` → `main_rows.json` → `apply_main.py`: the main redraws, at most nine colours each; `was.json` is what each level was
  (class, recipe, slot, share). L43, L50 and L60 kept their pictures then (`ten/` below).
- `swap.mjs`: two levels of a wave change pictures where the redrawn one cannot carry the level's mechanic (no island for the channel, no depth for a Super Hard, a family too near).
- `picks.mjs`, `median.mjs`, `hand.mjs`: the picks for `levels.mjs place`, the waves' median and greedy quota, the hand positions' Super Hards.
- `build_events.mjs`, `build_main.mjs`: the levels built again, a process a picture, resumable. `view.py`: the sheets.

Python 3 with numpy, Pillow and scipy; `raster.mjs` needs Playwright.

**Ten more pictures (`ten/`, the owner, 2026-12-22: «Сделай все десять», then «Да, ставь все семь»)**

- L43, L50, L60: the redraws the owner approved on the page, with a neutral line round the subject and two approaches for the bridges;
  L23, L126, L139, L154, L179, L237, L250: new pictures of the same subjects. Class, recipe and slot as they were (`ten/was.json`).
- `art.py` (the painter), `seven.py` → `six.json`, `four.py` → `four.json` (the four bridge pictures; `approved()` takes the approved redraw),
  `look.py`, `sheet.py` (the owner's sheet now / new), `apply.py` (into a trial `ROUNDS_DIR`, or `--repo`).
- `bridge.mjs`: bridge levels by local search: pods change places while the random games, the bridges' offers, the forced share and the opening
  come nearer to the class; then the exact checks, `../experiments/contour-bridges-51/full.mjs` and `levels.mjs adopt`. What the pictures taught:
  the subject may not touch the picture's edge (the walkway beside it is cut off), and for a deciding bridge (`single`) the two bridges land on
  colours of different parts, not on one outline that joins them.
