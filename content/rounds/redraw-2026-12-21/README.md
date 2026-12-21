# Redrawn level pictures, a study (2026-12-21)

The owner's word of 2026-12-21: some large scenes look worse on the bigger board, small pictures such as the cupcake spend their
cubes on the background; go over every picture, main and event, and offer variants on one page to choose from. **Nothing here is
in the game**: the levels keep their pictures until the owner's choice comes back and the levels are built again.

- `all.json`: the 417 levels' pictures as they were (main 250, Valentine 51, Easter 52, summer 64).
- `svg/<set>-<n>.svg`: 206 redraws (106 main, all 100 small event pictures), one unit a cell; `BRIEF.md` is how they are drawn.
  `python3 draw.py svg/<file>… --sheet out.png` converts, checks (colours, ΔE2000, size) and writes `out/<set>-<n>.json`.
- `scenes.py`: the 67 large scenes: A cleaned of single stray cubes (`clean.py`, near shades fold, contrasting details stay), B a
  close-up of the main thing (`BOX`), cleaned too.
- `build.py` + `page.html`: the page with every picture before and after (`kartinki.html`, not committed). Its result line reads
  `valentine: 7=A 9=0 12=R`: 0 the old picture, A / B a variant, R redraw it.

Python 3 with numpy, Pillow and scipy; `raster.mjs` needs Playwright.
