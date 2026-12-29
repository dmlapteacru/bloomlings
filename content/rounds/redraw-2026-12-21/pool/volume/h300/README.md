# The third hundred, P1424–P1523: pictures that hint at something (the owner, 2026-12-28)

«Хотелось бы каких-то таких вот 100 картинок с отсылками на что-то, на кого-то.» The owner first thought of famous cartoon characters, then:
«рисковать я не хочу»; his own example was the Mona Lisa with a lamb in her place. So every picture hints at something everybody knows and nobody
owns: old paintings, statues and sights, myths, tales and books of authors long dead, great people of history, sayings, and a few scenes that went round the
internet, all played by our own heroes. No character of anybody else is drawn, and none that looks like one. The list, with what each one hints at, is
`../hundred3.json` (`{"P1424": [title, family, subject, reference]}`), the finished cells `../pics/P####.json`.

The first drawings were refused whole the same day («та же монализа, слишком вытянута, плоская овечка. и тд..все пеерсмотреть надо»): laid out in
cells, they were flat and narrow. These are drawn anew as solids:

- `hero.py`: over the first hundred's kit (`h100/kit.py`: solids, light from the upper left, clean tones, a closed outline) the short names, `head` (a big
  round head), `wool`, `both` and `join`, `scaled`, `bg` for a painted background, and the hand (`c.pair` on both sides, `c.mid` on the middle column,
  `c.st` anywhere, `c.cut` at the end). `@pic('P####', W, H)` builds the solids, `@hand('P####')` lays the eyes, noses and small signs in cells.
- `b1.py` … `b4.py`: the pictures, 25 each. `python3 h300/b3.py [P1480 …]` from the folder above builds them, about a second each.
- The sheet with rulers and the draft module are the first hundred's: `h100/look.py`, `h100/module.py`; the whole batch goes into the records with
  `pictures.mjs replace 1424 <batch.mjs> --all`.

Sizes: 9 under 700 cells, 22 of 700–899, 44 of 900–1099, 25 of 1100 and more. Heroes the pool has enough of (cats, bears) were changed for others.
Two are kept away from a likeness: the mermaid (red hair and a green tail are a film's) is a manatee with yellow hair and a blue tail, the locomotive (a
face on a round front is a series') is seen from the side, a detective with a bowler, a monocle and a moustache and no face.
