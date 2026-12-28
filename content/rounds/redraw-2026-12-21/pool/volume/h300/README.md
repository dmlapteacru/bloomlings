# The third hundred, P1424–P1523: pictures that hint at something (the owner, 2026-12-28)

«Хотелось бы каких-то таких вот 100 картинок с отсылками на что-то, на кого-то.» The owner first thought of famous cartoon characters, then:
«рисковать я не хочу»; his own example was the Mona Lisa with a lamb in her place. So every picture hints at something everybody knows and nobody
owns: old paintings, statues and sights, myths, tales and books of authors long dead, great people of history, sayings, and a few scenes that went round the
internet, all played by our own heroes. No character of anybody else is drawn, and none that looks like one. The list, with what each one hints at, is
`../hundred3.json` (`{"P1424": [title, family, subject, reference]}`), the finished cells `../pics/P####.json`.

- `puff.py`: the kit. A picture is laid out flat in cells: each part is a shape (ellipse `o`, polygon `p`, stroke `l`, rounded box `r`, or any mask with
  `add`) that is puffed up like a cushion, lit from the upper left and cut into clean tones; a later part lies in front and draws its one-cell line. Faces
  are stamped by hand (`s`, `m` on the middle column, `d` on both sides) and are never smoothed away. `back` fills a background, `frame` lays a picture
  frame, `base` closes what the canvas cuts off (else a colour stands open at the edge and the picture is weak for hard levels), `k=.84` on `@pic` draws
  the same composition smaller. Everything is placed to the cell, so nothing slides off the middle; a picture takes under a second.
- `a1.py` … `a5.py`: the pictures. `python3 h300/a3.py [1467 …]` from the folder above builds them.
- The sheet with rulers and the draft module are the first hundred's: `h100/look.py`, `h100/module.py`.

Two were turned away from a likeness while drawing: the mermaid (red hair and a green tail are a film's) became a blonde with a blue tail, the locomotive (a
face on a round front is a series') became a bowler hat and a moustache with no face.
