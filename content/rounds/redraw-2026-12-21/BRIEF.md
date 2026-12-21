# Redrawing board pictures (research for the owner; nothing goes into the game yet)

Bloomlings' level board is a picture made of cubes, one flat colour a cube (about 23–44 cells a side), seen on a phone.
The owner: "try to improve the detail of the pictures so one can make out what is in them"; "some, like the cupcake, don't look
cool although there are plenty of cubes: they are all spent on the white background. Redirect the background into the detail
of the cupcake". Your job: redraw each picture of your batch so its subject reads at once and looks delightful.

Work ONLY in this folder (never touch the repository, no git). Write one file per picture:
`svg/<set>-<n>.svg` (sets: main, valentine, easter, summer-fest). 1 unit of the viewBox = 1 cell; draw on whole units, with
`<path d="M..h..v..">` steps, rects, and circles/ellipses/polygons where their stepped result is good. Convert, check and see:
`python3 draw.py svg/valentine-7.svg svg/... --sheet sheet-<yourbatch>.png` → a line of checks per picture and a before | after
sheet in the game's cube look (Read the PNG; at most ~9 pictures a sheet so you can see them). Exemplars with the wished quality:
svg/valentine-7.svg, svg/valentine-9.svg, svg/main-153.svg and p1.png (their before | after). Read them first.

What makes it good
- The same subject and idea as the title and the old picture (translate the title; it is the truth when the old picture is
  unreadable; simplify a too clever idea to its 1–2 readable objects seen from the clearest side). No text, no brand logos.
- The subject fills the grid: 1 cell of margin at most on its longer side. Event sets keep a full rectangle with a plain (or two
  zone: sky/ground, wall/table) background, at most ~35 % of the cells; main sets usually have no background (leave cells
  transparent) unless the old picture has a scene — keep the old choice.
- One closed dark outline 1 cell thick round the subject and its main parts (a deep shade of its own hue, not plain black),
  then 3 tones where there is room: base, one shadow on the lower right, one highlight on the upper left; then the 3–6 details
  that make the thing itself (seeds, buttons, stripes, stitching, petals, a face with 2-cell eyes and a glint).
- Big clear shapes first. No dithering, no single scattered cells, no half-tone fringe on edges. Details at least 2 cells
  (eyes, glints may be 1). Symmetric things exactly symmetric. Cute round proportions, faces friendly.
- The player picks pods by colour, so colours must differ clearly: 6–11 colours (12 at most), each used in at least 4 cells.
  Event sets: any hex `#RRGGBB`, every pair of the picture's colours at least CIEDE2000 16 apart (the tool checks; so shadow
  tones must be clearly darker, not slightly). Main set: ONLY the 24 round materials, written as `{G}` placeholders in fills
  (pal.json: G green, P pink, B blue, A brown, C cream, D dark slate, V violet, Y yellow, O orange, L lime, M dark green, R red,
  K light pink, N navy, S sky, E dark brown, T teal, U olive, F magenta, H lilac, X grey, W white, Z tan, J near-black).
- About the same number of cubes as before: the tool wants the occupied cells within 80–125 % of the old count, grid at most
  44 × 44 (event pictures 26–36 a side). Prefer +0–20 % over fewer.

Process: look at the old pictures of your batch (the sheet named in your task, and `python3 draw.py` output), write 6–9 SVGs, run,
look at the sheet, fix what does not read or is ugly or fails a check, go on. Every picture must end with "OK" in the check line
(a cell count slightly out is the only acceptable leftover). One good correction round is normally enough, two at most; do not
polish endlessly. Judge honestly: if after that the new one is still not clearly better than the old, delete its SVG and out/ file and say so.
Your final answer: only the list of finished keys, the list of dropped ones with a few words why, nothing else.
