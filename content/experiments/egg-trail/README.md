# Egg Trail: an experiment (2026-12-09)

The owner's Egg Trail sheet (20 Easter mosaic pictures) turned into round pictures, to see them in the game as an
experiment. The owner asked for no solving or difficulty work ("как эксперимент. даже без прохождения. просто картинки в
игре хочу видеть") and for the cells to follow the drawn grid, not the numbers on the sheet's labels.

- `src/egg-empty.mjs`: the 20 pictures with an empty background (`.`), only the object is cubes.
- `src/egg-bg.mjs`: the same pictures with the background as cubes too (one background colour, a 2-cell margin).
- Sheets: `product/previews/egg-trail-experiment-2026-12-09/` (`empty-background.png`, `cells-background.png`).

How they were made: each panel's grid pitch was measured on the sheet, each cell took the median colour of its middle,
the background was flood-filled from the border (the sheet's labels masked as background), colours were mapped to the
24-colour palette by CIEDE2000, rare colours (< 8 cells) were absorbed by their neighbours and the colours capped at 9
(6 for pictures under 400 cells). Every picture passes `pictures.mjs verify`.

These pictures are **not** in `content/rounds/`: nothing here is approved for the calendar. The experiment levels are
built in a separate rounds folder (`ROUNDS_DIR`) and published to `published/` for a tester APK only.
