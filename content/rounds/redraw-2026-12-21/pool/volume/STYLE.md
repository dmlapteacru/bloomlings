# Bloomlings board pictures with volume (the style the owner approved on 2026-12-24)

A level's board in the mobile puzzle game Bloomlings is a picture made of cubes, one flat colour a cube, at most 44 x 44, seen on a phone about
6-7 cm wide; the player clears it colour by colour. The owner's words: a first try of frontal icons (outline and even fills) was "so-so, flat"; the
second, built of solids with light on them, was approved: "the style fits". Every new picture must look like that second set: `ex/` holds six
of their scripts (`m1158.py` the newt, `m1145.py` the die, `m934.py` the strawberry excavator are the best), `ex/approved.png` shows the nine.

**What it is**: a round, solid, toy-like thing turned a little to the viewer, lit from the upper left, readable at once, charming.

## The way
1. **Idea.** The title is the truth. When it is a tangled idea, keep the 1-2 things that make it and show them big from the clearest side; drop the rest.
   Living things get a friendly face: big shiny eyes (2-6 dark cells with a white glint). No text, no logos, no likeness of a known film, game or
   cartoon character. The subject fills the grid.
2. **Model** (`vox.py`, read it first): few, big, plump solids, cute exaggerated proportions, three-quarter view (yaw 20 to 35 either way, pitch 12 to
   25; a cake, a cup, a basket a little more from above), nothing thinner than 3 cells. `python3 pics/P0906.py hi` writes the smooth model (about 8 s): the form
   must already be right and charming there. `... base` prints its cells as rows (about 5 s).
3. **Light.** Every big mass shows its own hue in clean bands: light on the upper left, body (about 60 %), shadow on the lower right, a small glint on
   shiny things; a dark contact shadow where one part stands on or in front of another. Ramps, dark to light: red E R P; orange A O Y; yellow A O Y or O Y C;
   green M G L; blue N B S W; violet V H; brown E A Z; grey D X W; white things H W, X W or Z C W; pink R P K; teal M T G; magenta F P K. A shadow is a shape
   with a clean edge, never scattered cells.
4. **Outline.** One closed cell round the silhouette in the dark tone of the part's own hue or in E. Inside, parts are told apart by tone and contact shadow,
   not by dark lines everywhere.
5. **The hand.** The base is only a base: paste its rows into the script as `ART` and retouch them as a pixel artist: straight edges, true circles, eyes,
   seeds, pips, stripes that FOLLOW the form (bent with the surface, closer together at the edges), no lone cells, no fringe. `paint.py` has masks for painting
   smooth shapes directly in cells, when that is easier.
6. **Look** (`python3 sheet.py <sheet.png> P0906 …`, then Read it): old | new | phone size | model. Named at once at phone size? Round and solid? Correct again.

A script ends with `run('P0906', s, W, H, art=ART)`; rows of ART may carry the ruler's row numbers (only the last word of a line counts). Run everything as
`cd <the folder> && OMP_NUM_THREADS=1 python3 pics/P0906.py [hi|base]`, one at a time.

## Limits (save() prints them)
- At most 44 x 44 with the one empty cell save() puts round the subject, so W, H at most 40 for the model.
- **6 to 9 colours, never 10** (the game's levels allow no more than nine), each on at least 8 cells: plan the ramps so that parts share tones (one dark for
  every outline, one white for every glint, the shadow of one hue as the body of another). Only palette letters: G leaf green, P pink, B blue, A amber brown, C cream, D dark slate,
  V violet, Y yellow, O orange, L lime, M dark green, R red, K light pink, N navy, S sky, E dark brown, T teal, U olive, F magenta, H lilac, X grey, W white, Z tan, J near-black.
- Size by the list: S 620-850 cells (a grid of about 30-33), M 850-1200 (about 35-40), L 1200-1450 (up to 44 a side, may be a small scene on its own ground).
- No background; a small ground or a little water under the subject only when it helps.
- Several pictures of one kind must not look alike: vary the turn, the pose, the palette.

## Seen going wrong
- Thin arms, cables and stems break up or cut other parts: make them 3 cells thick or drop them.
- White and blue under an animal reads as ice; a big one-tone dark mass (tracks, tyres) is heavy: give it its lit top.
- The palette has no dark red and no dark orange: E or A as their shadow, in a narrow band, or F for a pink red.
- White next to cream barely differs: use Z or X between them.
- A loop or ring seen face on is flat: tilt it, show its thickness inside the hole too.
- What a thing is made of (straw, wool, wicker, stone) needs its own marks that bend with the form, and must stay visible under icing or snow.
- The subject a third smaller than the grid, or a scene of small things: one big thing is better.
- A fruit or vehicle cut by a strange edge (a melon slice like a sail, a squash like a pile): keep the known silhouette first, the idea second.
- Drawn straight in cells, a hero comes out flat and stretched, like cut paper (a whole hundred was refused for it on 2026-12-28: «слишком вытянута,
  плоская овечка»): model it first, the head big and wider than it is tall, a plump body under it, never a narrow face on a trapezoid.
`ex/good.png` shows forty finished ones: the bar for every new picture.
