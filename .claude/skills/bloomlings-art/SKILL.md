---
name: "bloomlings-art"
description: "Make a picture for the Bloomlings game's screens in its own cartoon toy style: props, scenery, eggs, chests, signs, logos, icons, a thing in parts for an animation, a whole map or background, sprite sheets with their kit file. Use whenever a new picture is needed off the board and no delivered picture of the owner's fits, when a prop must be completed, restyled or cut into parts, or when the owner says a picture looks flat, unfinished or not game-like. Not for level pictures made of cubes (bloomlings-board-picture)."
argument-hint: "What to draw, where it shows and how big, moving parts, reference"
user-invocable: true
disable-model-invocation: false
---

# A picture for the game

One workshop for every picture, `tools/artkit/`, so that no script starts from nothing (the owner, 2026-12-25: "so we do not invent the wheel
each time"). Before it, eight generators had each written their own noise, resize, light, spline and sheet packer.

## 1. Choose the way

| The picture | The way | Where |
|---|---|---|
| The owner delivered it | Use his picture. Clean and cut it, never redraw it. | the feature's `prepare_*.py` |
| A thing with volume: prop, egg, nest, house, tree, flower, sign, crown, food | **A toy**: model it, `toy.py` renders and paints it | §2; examples `tools/egg-trail/props_*.py`, `eggs.py` |
| A title | A toy too: `lettering` + `plate`, three plates behind one another | `tools/egg-trail/props_logo.py` |
| A thing that opens, breaks, turns or flaps | A toy in parts through one camera (`parts=`) | §3; `tools/artkit/examples/present/` (a box, whole way to the film), `props_eggs.py`, `props_houses.py` (the mill's sails) |
| The owner's picture must move a little (a nod, a flap) | Take it apart, fill the hole behind the part | `tools/home-bubbles/bubble_sheet.py` |
| Wide ground: meadow, trail, brook, sky, snow | Painted with `artkit/ground.py`, toys standing on it | `tools/egg-trail/map.py`, `layout.py`; snow: `examples/present/snowfield.py` |
| Earth, honey, cut wood seen flat and close | A height field lit from the upper left | `tools/sprig-garden/passage_sheets.py`, `tools/bloom-nectar/passage_sheets.py` |
| Flowing water over a picture | A baked overlay loop | `tools/water-flow/README.md` |
| Glow, rays, a soft shade, a shadow as a picture | `glow`, `rays`, `cast` | `artkit/ground.py` |

Do **not** paste things cut out of other scenes: what another thing covered there is missing here (a barrow without its wheel, 2026-12-25).
A thing is modelled whole.

## 2. A toy

Blender as a Python module, offline; the game carries flat pictures only (constitution VII). Once a container:

    python3.13 -m venv <scratch>/v && <scratch>/v/bin/pip install bpy==5.2.6 scipy pillow opencv-python-headless

Write `tools/<feature>/props_<group>.py`: functions that build things standing on z = 0 about the origin (x right, y away from us, z up) and a
table `PROPS = {'barrow': dict(build=barrow, ppu=85)}`. Then

    R="<scratch>/v/bin/python tools/artkit/shelf.py tools/<feature>/props_x.py <out>"; export TOY_THREADS=2
    $R barrow --draft                                                 # seconds; look, correct, again
    $R barrow                                                         # clean edges, once it is right
    $R lid:0,9,18                                                     # only these parts of a prop, in the frame of the last run
    python3 tools/artkit/shelf.py --look <out> [name ...] [--ground '#B9CDF2']      # every part in its own place: on the ground (grass by default), on magenta, at a third
    python3 tools/artkit/shelf.py --repaint tools/<feature>/props_x.py <out> [name ...]      # painted again from the kept passes, no Blender: a second or two a picture

Blender gives light only; the colours are laid over it by the game's own ladder of tones, so shades turn to a deeper neighbour hue and never grey.
**Look for a ready form before making one**; each file's head lists its own and what they return:

| File | Has |
|---|---|
| `toy.py` | the renderer; `mesh lathe tube box ball bloom plate lettering`, raised patterns `star disc heart rosette`, `ladder` |
| `gouache.py` | the painted look (`LOOK = 'gouache'` in the props' file, §2 The style): `paint`, and the ground's own things: `field` (a ground in dabs), `clump` (soft grass), `flag` (a flat stone) |
| `forms.py` | groups (`moved`, `place`), `Throw`, `Heap` (hundreds of small forms as one mesh), smooth bodies (`blend` of `egg_d`, `rod_d`: animals, figures; `land`, `smile`), boards and grain, `turned`, `rope`, `bow` and `tail`, `wheel`, `tray`, `hoop` |
| `garden.py` | `lens` (every leaf, blade, petal and needle), `flower`, `rose`, `tuft`, `foliage`, `garland`, tree parts, `boulder`; what a thing stands in: `skirt` and `turf` (grass), `drift` and `bank` (snow, sand) |
| `beach.py` | the summer: sand towers with battlements, scallops, starfish, a beach ball, pennants, a doorway pressed into sand (scenes made of them: `examples/summer/`) |
| `buildings.py` | walls, doors, windows, tiled roofs, chimneys, cut stone; `prop` (model at 1 = 100 px of the map) |
| `examples/present/props_present.py` | `Relief` (patterns raised out of a wall), a snowflake, fir twigs, berries, a snowy tree: to copy from |

A form needed twice moves into the first five. After moving one, build the old and the new and compare the meshes: nothing already drawn may change.
The runner frames a thing by its own geometry, checks that nothing is cut or floating, and writes `shelf.json` (size, foot, `marks`).

**Numbers that save an evening**

- A face toward us comes out one step darker and warmer than its base: take bases a step lighter (yellow `#FFE24D`, not `#FFCF2B`, which turns orange;
  cream `#FFF0D2`; white petals `#F5F1FC`, or they melt together; grass greener than you think, `#6BC734`: yellow-greens turn olive). A true red is
  `#FF4436` (`#FF4A55` comes out raspberry); white patterns that stay white in the shade `#F6F9FF`; fir `#1FA04F #35B955 #148A4B #4CC95C`; gingerbread
  `#FFC05A`; snow `#D4DFFF` with `line=0, contrast=1.35, glint=0`.
- Gloss: plaster, stone, bark, leaves .05–.12; wood, gingerbread .2–.3; chocolate .4; petals .3–.55; painted metal, eggs, knobs .8–1. More on a flat face
  gives white blots.
- Teeth in a glint: raise a pattern out of a mesh only where its rows run along it (walls, eggs); on a round or square top lay `plate`s or balls. A plate
  with gloss over .25 gets `smooth_edge`.
- Outline `line`: 2.2 at 300 px and over, 2.0 at 200, 1.8 at 100, 1.5 at 45, 1.4 for grass.
- A scene is 3–4 units wide whatever the picture's size (the lamps stand near); the size is `ppu`. Seams of tubes and hoops at the back; a line that
  closes in our sight (icing round a star): `tube(..., closed=True)`.
- 16° from above the ground is only .28 as deep as wide: what goes away from us must also climb; a flat round stone is tipped 10–13° toward the eye;
  a box is turned about 28°, its wide wall to the lamp, else it is a flat rectangle.
- `bow`'s own tails hang down a wall; on top of a thing `bow(tails=False)` and `tail`s laid over its edge.
- `loose=True` only for what is meant to lie apart. A stray part *over* the thing is not caught: look. Stop at the first failed build, or you look at an old picture.
- Draft 5–25 s, final 10–150 s a picture with one thread: finals in the background. A flight is 25–40 s a moment: its first, middle and last one right alone, then all.

**The look: painted, not licked smooth.** The owner of the first Egg Trail, 2026-12-27: "it is licked too smooth, a bit AI; it should be more
drawn, as if painted with paints, slightly blurred, in the style of our main screen's background". So a new thing says `LOOK = 'gouache'` in its
props' file: matt colours in a few soft tones, broad strokes that follow the form, the sun caught on its upper edge, **no dark outline, no white
glints, no plastic gloss**, its contour a little unsteady. Hold it beside `Backgrounds/home-garden.jpg` at the same size before showing it. The
colours of that garden: grass `#B5D248`, in the sun `#CFE052`, in the shade `#6A9A41`; stone `#F5E2D0` to `#CDB4AB`; sand `#EFCDA0`; sky `#2E99FD` to
`#A9E2FD`. What the older pictures have (`LOOK` missing: outline and glints, `toy.paint`) stays as it was approved. Living things only where he asks: a
hen and a bird he found ugly were taken out.

**The forms** (approved by the owner with Egg Trail's eggs): plump, chunky, exaggerated; edges thick and round; patterns *raised*, not printed;
gold hoops, buttons, bows; clean saturated colours. Light from the upper left, seen
16° from above, always: a mirrored thing is rendered mirrored (`name@m`), never flipped. Big masses first, then three or four telling details.
Tone changes inside big plain surfaces (planks, tiles). Living things: friendly, closed smiling eyes or big shining ones.

**Look at it as he will**: on its real ground, at its real size on a 1080 px phone, next to its neighbours. Then ask: is anything missing, cut,
floating, pointing the wrong way? Could any shape be taken for something crude (long round-ended fingers and sausages: three gold feathers were,
and became pointed ones)? Does it look like a toy or like bare plastic?

## 3. A thing that opens

The pictures it needs, all through one camera, so that they lie on one another by one foot:

| Picture | Note |
|---|---|
| whole; open with its inside showing | the inside lighter toward the rim, deep below |
| its near wall | rendered alone (`front`), then cut out of the open picture on the sheet: `near_wall(open, front)`. Its own render has an outline along the rim that lies on the open thing as a second dark line |
| the flying part, about its own middle | `Throw(up, spin, yaw, about)`: one tumble about one axis; `.parts(build, n)`, and `.in_view`, the turn the kit adds between two moments |
| its first and last pose at full size | it stands still there; its moments may be three quarters of the size |
| what it stands in, behind and before it | grass: `skirt`; snow, sand: `drift(bank(...))` twice, no outline, `melt` fades the foot on the sheet |
| its shadow in each state | `cast` |

Moments: a round thing (an egg's cap) 8–12; a flat one (lid, book, card) one every 2–3 frames, about 20 for 0.9 s, or its width ticks.
Size: a stop takes about 220 × 190 px of a 1080 px page; render at 1.4 times that (the camera comes nearer by a third), and what is shown forward over the page at its size there.

## 4. The ground and what stands on it

- `stand(paper, props, name, x, y)` lays a prop by its foot with the shadow of its own outline; thin legs need `legs=True`, or it floats (the hen did).
  Grass grows up over the foot of what stands in it (`map.py` `rooted`), or it looks laid on the meadow like a sticker.
  `shade` alone wants 40 + .45 × height of empty margin, else the shadow has a straight cut edge; `stand` and `cast` give it.
- A shadow has the ground's deep colour: `GRASS`, on snow blue `SNOW`. Yellow light on a cool bright ground turns grey-green: a paler gold (255, 240, 176),
  stronger, `rays(..., up=True)`.
- Each kind of thing has a random generator of its own, so that moving one does not move the others. `map.py` is the pattern: `--names` lists what it asks for
  (`shelf.py` renders `name@m` only when named), a missing picture stops it, `--draft` passes over it and writes nothing into the game.

## 5. Into the game

1. `sheet.py`: `Props` reads the renders; `Sheet.add` / `write` packs cells into a Decor sheet (a cell with a foot is cut to what is in it), `kit()` writes the kit's
   `<Feature>Sheet.cs` of `SheetCell` (never edited by hand), `jpeg()` a full-screen picture. Things shown together lie on one sheet, so they come together; what
   is drawn far below its size gets 12 px gaps. A big thing also shown tiny (on a bar) gets a small copy of its own (`together`). For a draft both take `folder=`.
   On the phone a sheet takes width × height × 4 bytes, whatever its file (`write` prints it): the heaviest in the game are 12 MB (1900 × 1692), none is wider than 2048.
2. A line in `tools/assetpack/PhoneTextureProfile.cs`: a sheet's cells are read in its own pixels, so it must not be shrunk (`int.MaxValue`), nor a
   map's tile. A sheet drawn below its size also in `AndroidPainter`'s mipmap list (the preview smooths everything, the phone only those).
3. Records: `artkit/records.py`, called at the end of the feature's `sheets.py`, writes `Art/Decor/SOURCE.md` and `client/THIRD_PARTY_NOTICES.md`
   with the hashes; a slot in `AssetSlots`; `-- --inventory`. Tests check them.
4. No text, number or reward inside a picture: those are drawn live. A logo is the exception.
5. The page asks ahead for every picture; the phone holds its last frame until a picture is there (skill `bloomlings-motion` §4).

## 6. Rules that were paid for

- Work in float, straight alpha outside, premultiplied for every resize, blur and turn (`fit`, `halve`, `save` do it); colour carried 2 px past the
  edge (`bleed`). Else dark fringes.
- Fixed seeds, no clock: the same script gives the same picture. Blender's bytes may differ between machines: the PNGs are committed, the renders are not.
- A cut-out figure of the owner's gets no added outline; a toy has its own.
- `heart` is Heart Week's sign: not in other events.
- Do not re-render an old sheet through the new tools "to unify": its records and look were approved as they are.
- Several agents drawing at once share the processor: `TOY_THREADS=1`, drafts, few vertices (a 300 px thing needs tens of thousands).
