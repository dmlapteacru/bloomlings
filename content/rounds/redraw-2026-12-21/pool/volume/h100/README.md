# The hundred pictures P1224–P1323 (the owner, 2026-12-28)

«Нужны картинки. Ты сможешь сгенерить 100 штук на разные тематики?» One hundred drafts on 45 theme families in the volume style
(`../STYLE.md`). The list is `../hundred.json` (title, family, subject), the finished cells `../pics/P####.json`.

- `kit.py`: the scene (plump solids lit from the upper left, quiet inner outlines), eye and bow stamps, `Cells` for the hand work
  (`st` at a point of the model, `put` at a row and column after `cut`), colours on fewer than 8 cells folded away.
- `t01.py` … `t10.py`: ten pictures each. `sh go.sh t07 [P1290 …]` builds them and lays review sheets into the scratchpad.
- `look.py <out.png> [columns] [box] P#### …`: a sheet with rulers and a phone-size thumbnail.
- `module.py <first> <last> <out.mjs>`: the draft module for `tools/rounds/pictures.mjs` (`render`, or `replace` for a redrawn one).
