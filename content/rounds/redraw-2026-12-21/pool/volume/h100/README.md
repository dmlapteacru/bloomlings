# The hundred pictures P1224–P1323 (the owner, 2026-12-28)

«Нужны картинки. Ты сможешь сгенерить 100 штук на разные тематики?» One hundred drafts on 40 theme families in the volume style
(`../STYLE.md`). The list is `../hundred.json` (title, family, subject), the finished cells `../pics/P####.json`.

The first version was refused the same day: «Элементы на картинках съехали. Так же есть сильное ощущение что некоторые картинки у нас были и
мы либо их использовали, либо отклонили раньше». The models had been turned 14–28° to the side, so faces and buttons slid off the middle; and
the subjects had been compared with the approved pictures only. Now a front view stands straight on (`Scene(yaw=0)`), and the repeated
subjects gave way to new ones, compared with every approved, rejected, removed and event picture.

- `kit.py`: the scene (plump solids lit from the upper left, quiet inner outlines; at yaw 0 the subject's middle is the middle of a column),
  eye and bow stamps, `Cells` for the hand work after the model: `mid` (centred on the middle column), `pair` (left and right, mirrored to the
  cell), `disc`, `rect`, `st` (at a point of the model), `put` (row and column, after `cut`); colours on fewer than 8 cells are folded away.
- `f1.py` … `f5.py`: the pictures. `python3 h100/f3.py [P1235 …]` from the folder above builds them; `f5.py` also holds the true side views.
- `look.py <out.png> [columns] [box] P#### …`: a sheet with rulers and a phone-size thumbnail.
- `module.py <first> <last> <out.mjs>`: the draft module for `tools/rounds/pictures.mjs` (`render`, or `replace` for a redrawn one).
