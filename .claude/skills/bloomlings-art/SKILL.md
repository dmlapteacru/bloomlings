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
| A thing that opens, breaks, turns or flaps | A toy in parts through one camera (`parts=`), a turn as 8–12 rendered moments | `props_eggs.py` (shells, the top's flight), `props_houses.py` (the mill's sails) |
| The owner's picture must move a little (a nod, a flap) | Take it apart, fill the hole behind the part | `tools/home-bubbles/bubble_sheet.py` |
| Wide ground: meadow, trail, brook, sky | Painted from noise and splines, toys standing on it | `tools/egg-trail/map.py`, `layout.py` |
| Earth, honey, cut wood seen flat and close | A height field lit from the upper left | `tools/sprig-garden/passage_sheets.py`, `tools/bloom-nectar/passage_sheets.py` |
| Flowing water over a picture | A baked overlay loop | `tools/water-flow/README.md` |
| Glow, rays, dust, a wash | A few lines of numpy | `tools/egg-trail/sheets.py` (`soft`, `rays`) |

Do **not** paste things cut out of other scenes: what another thing covered there is missing here (a barrow without its wheel, 2026-12-25).
A thing is modelled whole.

## 2. A toy

Blender as a Python module, offline; the game carries flat pictures only (constitution VII). Once a container:

    python3.13 -m venv <scratch>/v && <scratch>/v/bin/pip install bpy==5.2.6 scipy pillow

Write `tools/<feature>/props_<group>.py`: functions that build things standing on z = 0 about the origin (x right, y away from us, z up) and a
table `PROPS = {'barrow': dict(build=barrow, ppu=85)}`. Then

    TOY_THREADS=2 <scratch>/v/bin/python tools/artkit/shelf.py tools/<feature>/props_x.py <out> barrow --draft     # seconds; look, correct, again
    ... the same without --draft                                                                                   # clean edges, once it is right
    python3 tools/artkit/shelf.py --look <out>                                                                      # all on grass, on magenta, at a third

`toy.py`'s head says how it works: Blender gives light only; the colours are laid over it by the game's own ladder of tones, so shades turn to a
deeper neighbour hue and never grey. Its forms: `mesh lathe tube box ball leaf bloom blades plate lettering`, raised patterns `star disc heart
rosette`; `turn` turns points, `ladder` gives a colour's lighter and darker tones. The runner frames a thing by its own geometry, checks that
nothing is cut or floating, and writes `shelf.json` (size, foot).

**The style** (approved by the owner with Egg Trail's eggs): plump, chunky, exaggerated; edges thick and round; patterns *raised*, not printed;
gold hoops, buttons, bows; clean saturated colours; crisp glints; a thin outline in each part's own dark tone. Light from the upper left, seen
16° from above, always: a mirrored thing is rendered mirrored (`name@m`), never flipped. Big masses first, then three or four telling details.
Tone changes inside big plain surfaces (planks, tiles). Living things: friendly, closed smiling eyes or big shining ones.

**Look at it as he will**: on its real ground, at its real size on a 1080 px phone, next to its neighbours. Then ask: is anything missing, cut,
floating, pointing the wrong way? Could any shape be taken for something crude (long round-ended fingers and sausages: three gold feathers were,
and became pointed ones)? Does it look like a toy or like bare plastic?

## 3. Into the game

1. `sheet.py`: `Sheet.add` / `write` packs cells into a Decor sheet, `kit()` writes the kit's `<Feature>Sheet.cs` of `SheetCell` (never edited by
   hand), `jpeg()` a full-screen picture. Things shown together lie on one sheet, so they come together; what is drawn far below its size gets 12 px
   gaps. A big thing also shown tiny (on a bar) gets a small copy of its own.
2. A line in `tools/assetpack/PhoneTextureProfile.cs`: a sheet's cells are read in its own pixels, so it must not be shrunk (`int.MaxValue`), nor a
   map's tile. A sheet drawn below its size also in `AndroidPainter`'s mipmap list (the preview smooths everything, the phone only those).
3. Records: slot in `AssetSlots`, row with sha256 in `Art/Decor/SOURCE.md`, row in `client/THIRD_PARTY_NOTICES.md` ("The project's own work"),
   `-- --inventory`. Tests check them.
4. No text, number or reward inside a picture: those are drawn live. A logo is the exception.
5. The page asks ahead for every picture; the phone holds its last frame until a picture is there (skill `bloomlings-motion` §4).

## 4. Rules that were paid for

- Work in float, straight alpha outside, premultiplied for every resize, blur and turn (`fit`, `halve`, `save` do it); colour carried 2 px past the
  edge (`bleed`). Else dark fringes.
- Fixed seeds, no clock: the same script gives the same picture. Blender's bytes may differ between machines: the PNGs are committed, the renders are not.
- A cut-out figure of the owner's gets no added outline; a toy has its own.
- `heart` is Heart Week's sign: not in other events.
- Do not re-render an old sheet through the new tools "to unify": its records and look were approved as they are.
- Several agents drawing at once share the processor: `TOY_THREADS=1`, drafts, few vertices (a 300 px thing needs tens of thousands).
