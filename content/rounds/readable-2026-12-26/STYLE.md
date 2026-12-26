# How a readable scene is drawn (approved by the owner on 2026-12-26)

A level's board in the mobile puzzle Bloomlings is a picture of flat cubes, one colour a cube, seen on a phone about 6-7 cm wide. The player clears it colour by
colour: he has to find the shade he needs at once. The owner's word over the old large scenes: twelve shades and colours scattered all over make the eyes
swim. He looked at four new ones (`scenes/P9136.py`, `P9140.py`, `P9144.py`, `P9142.py`) and said: redraw all 68 large scenes so. `P9236.py` (the bear) is
the bar for anything with a face.

**What it is:** the same scene as the owner's old picture (title, main things, where they stand, their colours, the mood), told by few, big, plump, charming
things. Someone who knows the old one says "that is it, only clear".

## The way
1. Look at the old picture (`work/<code>.png` left half after the first check, or draw it from `was.json`). Choose the 2-5 things that make it (a large one of
   2000+ cells: 5-8) and give them the room; drop the rest. The hero is the biggest thing and is whole, or cut by the edge on purpose.
2. Background in 2-4 calm areas (sky, sea, grass, wall), each broken by something (a cloud, a hill, a window, a fence), none larger than a fifth of the picture.
3. Every thing: one dark outline K of one cell, a body colour, and light or shade as ONE clean band or shape from the picture's other shades (orange under
   yellow, brown under orange, red under pink, navy under blue, dark green under green). Inner parts told apart by colour, or by one K line. Neighbours share one
   outline: never two K lines side by side, no black clumps in the gaps (fill a gap under 2 cells with a neighbour's colour).
4. Volume and life: a glint of 2-3 white cells, a cast shade, round corners, a lean, a smile. Not flat signs, not a wall of empty colour.
5. Faces: big shiny eyes (2x3 or 3x4 K with a white glint: `eyes`), pink cheeks, a small mouth. Friendly, never blank.
6. Shapes are cut by hand: true circles (use `E`), even stripes, symmetry where the thing has it, stairs of equal steps on a slope, nothing thinner than 2 cells
   except the outline, stems and straws. No single stray cells.

## Limits (`python3 check.py P9231` prints them; `OK` writes `work/P9231.json`)
- At most 9 shades with K and W, any two at least 27 apart (the checker pushes them apart; choose hues that are far from each other to begin with: never two
  greens of one lightness, never cream beside white, never tan beside orange). Letters: any of G P B A C D V Y O L M R K N S E T U F H X W Z J; K is always the
  outline, W always the white. The defaults are `PAL` in `lib.py`; a scene may set its own `PAL=dict(...)` for the letters it changes (night: a violet sky).
- 35-75 patches (up to 95 from 2000 cells), at most 8 crumbs of 1-3 cells (glints, seeds, pupils only), K at most 25 % and better 15-20 %.
- At least 3 colours reach the picture's edge, none takes more than 55 % of it.
- The size given for the scene, each side at most one or two cells off; it need not be square.

## It must be a level too (`python3 try.py P9231`, up to a minute or two)
It builds a trial level outside the repository and says BUILDS or why not. "слишком трудная" (too hard): one colour closes everything in; let more colours
reach the edge, break the frame. "слишком лёгкая" (too easy) or "вне зоны": too much lies open at once and too few things lie behind others; put things in
front of one another, give them inner parts (a window with something in it, a basket with its eggs), add a thing or two. Under 35 patches is mostly too easy.
Do not run more than one try.py at a time (the machine is shared).

## The kit
`lib.py`: `A(w,h,background)` with `fill(mask,c)`, `rect(x,y,w,h,cut)`, `poly([(x,y),...])`, `ell`, `map(x,y,rows)` (pixel rows, "." empty), `keep` (cells the tidying
must leave); `E(x,y,w,h,p)` a round mask in its box (p 2 an ellipse, 2.6 plumper), `line(g,mask,only=)` the outline, `awn` an awning. A mask is a set of (x, y), y down;
join with | and -, cut with &. `motifs.py`: `body` (outline, body, shade, light), `ball`, `heart`, `cloud`, `egg`, `flower`, `star`, `bunting`, `tree`, `fence`, `eyes`. Every
scene is one file `scenes/<code>.py` with `draw()` returning the A (see the examples); the order of drawing is far to near.

## Seen going wrong
- A lemon on a white disc read as a fried egg: a thing must have its own marks (segments, a leaf).
- Stripes, scales and checks finer than 3 cells: noise again.
- A ring of one colour round the whole picture: cannot be built.
- Posts, frames and tables outlined on both sides next to each other: a third of the picture is black.
- Big empty sky, sea or wall: the picture looks unfinished ("flat"): the owner has complained of it twice.
