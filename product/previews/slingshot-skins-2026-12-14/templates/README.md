# Slingshot+ skins: the pictures to make

What the owner (or an artist) draws so that every item of Twig's Slingshot+ gets its own design. The game keeps the
physics shapes, the light, the dark outline, the gloss and all breaking; your pictures only add colour and pattern.

The demo of the whole idea is `../demo-sheet.png`. The plan (in Russian) is `product/plans/slingshot-skins-2026-12-14.md`.

## Templates in this folder

| File | What it is |
|---|---|
| `table-template.png` | Guide sheet for the table: the canvas box with a px grid, the top (fixed front and back edges), the front face, the apron, the legs, the floor line, the overhang limit, and the item zone above the table. |
| `table.canvas-guide.png` | The same guides at the exact canvas size (2108 x 976), as a layer to paint over. |
| `label-template.png` | One jar explained: the label strip (FRONT, sides, seam, the half one view shows, the middle third for words), the lid disc (BACK at the top), and the jar wearing the guides. |
| `jar.wrap.template.png` | The jar's full strip guide (644 x 212), for a wrap all the way round. The owner's jars use a label banner instead (see "The jar: what the owner delivers" below). |
| `jar.lid-top.template.png` | The jar's lid guide at its exact size (193 x 193: a 185 px disc + 4 px bleed). The owner's lids are 512 x 512 discs (below). |
| `twig-slingshot-template.png` | Twig with the slingshot: the 1120 x 1200 canvas, the feet line, the anchors (forkLeft, forkRight, pouchRest, grip, feet), the pull direction and positions, the draw order. |

The tool `tools/slingshot-skins templates` (phase P3) will write the same kind of exact-size guide for every picture
below, generated from the physics shapes, so a guide can never disagree with the game.

## Rules for every picture

- Flat colour (albedo) with even light. Do not paint shading, highlights, cast shadows, an outline round the object, or
  perspective. The game adds its toon light, gloss, dark outline and shadows; anything baked in doubles up.
- Keep the material readable at a glance: the player reads from it whether an item pops at one hit (glass, porcelain,
  fruit), cracks first (clay, wood) or never breaks (tin, rubber, wool, mossy stone). Glass stays tinted see-through
  glass, tin stays metal, wood shows grain; a label never hides the whole material.
- Bold, simple shapes. A jar is about 150 px tall on a 1080-px wide phone: a label reads only if it is big and simple.
  Fine gingham turns into noise.
- sRGB PNG. Transparent wherever the template is checkered. On a wrap or a face, transparent means "the item's base
  colour" (lit by the game), so you may paint only a label. A surface with no picture at all (a jar's foot, a plate's
  underside) shows the base colour too.
- Master density for item pictures: 256 px a cell. The sizes below are the minimum; bigger is fine if you KEEP THE
  ASPECT. The scene pictures have their own scales (The scene).
- AI prompt pattern: "flat front view, orthographic, flat even lighting, no shadows, no highlights, no outline, plain
  colours, transparent background, fill this shape". Paint over our template, or give a picture with the same aspect and
  the tool fits it (cover-crop, 4 px bleed).
- Every file needs a source note (tool and prompt, or author). The tool records its SHA-256.

## Naming and where files go

- Your pictures: `tools/slingshot-skins/source/<kind>/<kind>.<surface>[.<state>].png`
  (for example `jar/jar.wrap.png`, `crate/crate.side.cracked.png`, `boot/boot.side.muddy.png`). `<kind>` is the kind's
  name in lower case: `jar`, `bottle`, `cup`, `plate`, `vase`, `apple`, `pot`, `honeypot`, `crate`, `plank`,
  `birdhouse`, `keg`, `can`, `wateringcan`, `ball`, `yarn`, `boot`, `slab`, `post`, `boulder`. (The asset slots keep
  their own names: the jar is `ui.minigame.glass`, the pot `ui.minigame.clay`.)
- `tools/slingshot-skins/skins.json`: per kind its base colours as hex (body, lid, rim...) and, per picture, its
  projection type and placement. Example:

```json
{
  "jar": {
    "colours": { "body": "#4A3C8C", "lid": "#7FA3E0" },
    "pictures": {
      "jar.wrap":     { "type": "wrap", "part": "body" },
      "jar.lid-top":  { "type": "cap",  "part": "lid", "end": "top" },
      "jar.lid-band": { "type": "wrap", "part": "lid" }
    },
    "shards": "glass"
  }
}
```

- The tool compiles them (phase P3) into `client/Assets/Bloomlings/Art/MiniGames/Resources/Slingshot/<kind>.<state>.png`
  plus `skins-runtime.json`. Those generated sheets go into the APK; your source pictures never do.

## The jar: what the owner delivers (in the game since the pilot of 2026-12-14)

The owner made the jars' pictures with AI: a front **label banner** and a **lid disc** per design, not a full-circumference
wrap. The game builds the jar's wrap from the label.

| File | Size | What it is |
|---|---|---|
| `jar-label-<theme>-<fruit>.png` | 704 x 280 RGBA (about 2.5 : 1) | The label seen from the front: a rounded banner, transparent round it, the fruit sticking up over its top edge, the name in letters, a lace or gingham band. Themes `spring`, `valentine`; fruits `peach`, `blackberry`, `raspberry`, `strawberry`: 8 files. |
| `jar-lid-<name>.png` | 512 x 512 RGBA | The lid seen from straight above, a disc filling the square to 4 px of its edge, the top of the picture at the back. `<name>` is a fruit (its labels' lid) or a theme's own lid, `spring` (spring flowers) or `hearts` (Valentine): 6 files. |

**Where they go:** `client/Assets/Bloomlings/Art/MiniGames/Resources/Slingshot/`, under exactly these names (the record of
where each came from is `client/Assets/Bloomlings/Art/MiniGames/SOURCE.md`). The preview embeds that folder and the APK
carries it as its `slingshot/` assets; the code names them in `OwnerPictures.JarLabel` / `JarLid`. A new design is a new
label (and, if it has its own, a lid) with a new name there and a line in `SlingshotPhysicsSkins`.

**How the label goes round the jar:** its middle is the jar's FRONT. It takes 20 % to 80 % of the body's side from the top
(the clear glass band over it, a strip of jam under it) and keeps its aspect, so on today's jar it reaches about 180° round:
the name reads on a jar that faces the viewer and the banner's ends turn away round its sides. Everything round it is
transparent and shows the jar's base colour: the fruit's jam behind the glass (peach orange, blackberry deep purple,
raspberry pink-red, strawberry red), lit by the game. The width comes from the jar's real radius and height, so one picture
fits every jar size. Keep the name in the middle half of the banner's width: its outer quarters lean away.

**How the lid goes on:** the disc on the lid's top, the picture's top at the back, its rim at 97 % of the picture's side (the
soft 4 px edge is cut off). The lid's side band takes the lid's rim colour. The jar's glass top band, its gloss, the light,
the outline and the pop are the game's.

**Designs:** two themes; a table (or a week) wears one, set in one place (`SlingshotPhysicsSkins.Theme`, Spring in the
playtest). A jar's design is chosen from its piece: its fruit, and about one jar in three wears the theme's own lid (spring
or hearts) instead of its fruit's, so all six lids show. When a file is missing the game draws a stand-in of the same shape
(a cream banner with a pink flower, a gingham lid).

**When it pops** its pieces are cut from the drawn jar: each piece carries its part of the label or the lid. No shard art.

## Projection types (how a picture is put on)

| Type | What you draw | How it goes on |
|---|---|---|
| WRAP | A horizontal strip: width = once round the item, height = its side. FRONT is the strip's middle, the two ends meet at the back (seam). | Wrapped round a round side. On a cone (cup, vase, pot) the bottom row is squeezed (to 64 / 56 / 62 %); the template shows it. |
| CAP | A disc seen from straight above, in a square. Top of the picture = back. | On a lid, a top or a bottom. Corners never show. |
| PLANAR | A front or side view (like a photo from the front). | Projected through the item onto every face it covers: the boot's side over both boxes of its L, the birdhouse front over the box and the gable. The far side shows it mirrored unless you give a `back` picture. |
| SKIN | For balls: an equirect strip 2:1 (FRONT in the middle, poles at top and bottom), or a seamless square the tool repeats twice round. | Wrapped round the ball. Not a single front picture: it shows a wrong back once the ball turns. |
| STICKER | A small picture (at most 60 degrees across). | Put on a ball or a round side at a direction, with little stretch (the honey-pot label, a ball's star). |
| TILE | A seamless square, stated in cells a tile. | Repeated at the same density on every face (wood, stone, moss, rubber, shingles). |
| BILLBOARD | A transparent picture; its foot is the bottom middle. | Stands on the item (stem and leaf, sprout, flowers, bird); turns with the item, always faces you. |
| CRACK | One shared overlay a material (clay, wood): dark crack lines in the middle, fading out. | The tool bakes a "cracked" copy of the item's pictures with it at the front; the crack then turns with the item. |

## Every picture, kind by kind

Sizes in px at 256 px a cell, worked out from the physics shapes (rounded up). "disc N" = the visible circle; the canvas
is N + 8 (4 px bleed). Optional pictures are marked (opt.); without them the base colour or a tile is used.

### Glass (pops at the 1st hit; the pieces are cut from the drawn item, no shard art)

| Kind | Size (cells) | Pictures | Colours | States |
|---|---|---|---|---|
| Jar | 0.8 x 0.96 | in the game since the pilot: a label banner `jar-label-<theme>-<fruit>` 704 x 280 and a lid disc `jar-lid-<fruit or theme lid>` 512 x 512 (see "The jar: what the owner delivers"); a full wrap 644 x 212 still works | the fruit's jam, the lid's rim | whole |
| Bottle | 0.48 x 1.4 | `bottle.wrap` 387 x 223; `bottle.neck` 163 x 137 (opt.); `bottle.cork-top` 60 x 60 (disc 52) | glass, cork | whole |

### Porcelain (pops at the 1st hit)

| Kind | Size | Pictures | Colours |
|---|---|---|---|
| Cup | top 0.7 wide, foot 64 %, 0.56 high | `cup.wrap` 563 x 147 (bottom row shows at 64 %); `cup.top` 188 x 188 (disc 180: the tea from above) | cup, handle (the handle is drawn by the game) |
| Plate | 1.1 wide, 0.16 thick | `plate.face` 290 x 290 (disc 282, top view); `plate.rim` 885 x 41 (opt., seamless) | plate |
| Vase | top 0.58, foot 56 %, 1.08 high | `vase.wrap` 467 x 279 (bottom at 56 %); `vase.top` 157 x 157 (disc 149); `vase.flowers` 128 x 160 (billboard) | vase |

### Fruit (splats at the 1st hit: chunks and juice)

| Kind | Size | Pictures | Colours |
|---|---|---|---|
| Apple | 0.58 ball | `apple.skin` 467 x 234 (equirect, FRONT in the middle) or `apple.skin-tile` 256 x 256 (seamless); `apple.stem` 128 x 160 (billboard: stem and leaf) | skin, flesh (for the cut) |

### Clay (cracks at the 1st hit, breaks at the 2nd)

| Kind | Size | Pictures | Colours |
|---|---|---|---|
| Pot | top 0.92, foot 62 %, 0.9 high | `pot.wrap` 740 x 235 (bottom at 62 %); `pot.soil` 244 x 244 (disc 236); `pot.sprout` 128 x 160 (billboard, removed when broken); `pot.wrap.cracked` (opt., else the clay crack is baked in) | clay |
| Honey pot | 0.88 ball | `honeypot.skin` 708 x 354 (equirect glaze, drips near the top); `honeypot.label` 160 x 128 (sticker); `honeypot.dipper` 128 x 160 (billboard) | glaze |

### Wood (cracks at the 1st hit, splinters at the 2nd)

| Kind | Size | Pictures | Colours |
|---|---|---|---|
| Crate | 1.04 x 0.94 x 1.0 | `crate.side` 267 x 241 (front and back, the 1.04-wide faces); `crate.end` 256 x 241 (both ends); `crate.top` 267 x 256 (apples inside); `crate.side.cracked`, `crate.end.cracked` (opt.: a broken slat) | wood |
| Plank | span 4.7-4.8 x 0.22 x 0.7 | uses `tile.wood`; `plank.end` 180 x 57 (opt., end grain) | wood |
| Birdhouse | 1.0 x 1.12 x 0.9 | `birdhouse.front` 256 x 287 inside the house guide (box 0.78 wide, 0.69 high, under a gable 1.0 x 0.43; the hole and perch inside); `birdhouse.side` 199 x 178 (opt., else `tile.wood`); `tile.shingle`; `birdhouse.bird` 128 x 128 (opt. billboard, removed when cracked) | walls, roof |
| Keg | 0.96 x 1.1 | `keg.wrap` 773 x 282 (staves and hoops, seamless across the seam); `keg.lid` 254 x 254 (disc 246, used on both ends) | staves, hoops |

### Tin (dents are drawn by the game, no art)

| Kind | Size | Pictures | Colours |
|---|---|---|---|
| Can | 0.56 x 0.72 | `can.wrap` 451 x 185; `can.top` 152 x 152 (disc 144) | tin |
| Watering can | 1.2 x 0.88 (body 0.72 x 0.65) | `wateringcan.wrap` 580 x 167; `wateringcan.top` 193 x 193 (disc 185); `wateringcan.rose` 96 x 96 (billboard) | body, spout |

### Rubber and wool (never break)

| Kind | Size | Pictures | Colours |
|---|---|---|---|
| Ball | 0.62 ball | `ball.skin` 499 x 250 (equirect: panels as vertical lunes); `ball.star` 128 x 128 (opt., sticker at the front) | ball |
| Yarn | 0.66 ball | `yarn.skin` 531 x 266 (equirect strands); `yarn.end` 96 x 128 (billboard) | wool |
| Boot | 0.84 x 1.04 x 0.42 | `boot.side` 216 x 267 inside the L guide (the shaft 0.49 cell wide at the left, full height; the foot 0.32 high at the bottom right, toe to the right; shown mirrored on the far side); `boot.rubber` 128 x 128 (seamless tile for the narrow faces); `boot.top` 125 x 108 (opt., the opening); `boot.side.muddy` (opt., the struck state) | rubber, sole |

### Stone and moss (never break)

| Kind | Size | Pictures |
|---|---|---|
| Slab | span 4.6-5.9 x 0.52 x 0.86 | `tile.stone` 256 x 256 (1 tile = 1 cell); `tile.moss` 256 x 256 for the top (the moss fringe is drawn by the game) |
| Post | 0.52 x 1.48 x 0.6 | the same two tiles |
| Boulder | 1.06 x 0.76 x 0.96 | colours only (rock, moss); no picture |

### Shared

| File | Size | Use |
|---|---|---|
| `tile.wood` | 256 x 256 | 1 tile = 1 cell, grain along x |
| `tile.endgrain` | 128 x 128 | plank and post ends |
| `tile.shingle` | 256 x 256 | roof slopes |
| `crack.clay`, `crack.wood` | 512 x 512 | transparent; dark crack lines in the middle, fading to nothing at the edges |

## The scene

| File | Size | Notes |
|---|---|---|
| `background.jpg` | 1440 x 3360 or taller, portrait, opaque | No table, no characters. The game scales it to the page's width and puts its ground row on the floor under the table's middle. Ground row at y = 2316 or lower, with at least 1044 px under it: that covers 16:9 to 21:9 phones and 4:3 tablets. A flat, clear ground band round the ground row (about 120 px over it to 150 px under it) where things land; sky up to the top. Put the horizon about 820 px over the ground row (4 cells, where today's garden has it). It stays still (not shaken). Give the two rows in `background.json` (`groundRow`, `horizonRow`, px). No guide PNG yet (P3). |
| `table.png` | 2108 x 976 RGBA (2x the 1080-px page at 19.5:9: 1 cell = 307.6 px) | Painted over `table.canvas-guide.png`: flat light, wood or cloth as you like. Fixed: the top's front and back edges, the front face 0.3 cell, the legs inside their guides. Overhang at most 0.12 cell (37 px) past the ends (the canvas edge) and 0.2 cell (62 px) under the front face. We cut it along the physics table: the top with its front face, the apron and the legs. The back legs are hidden behind the front ones in this view, so 4 slices show (top, apron, 2 front legs) and the back legs need no paint. |
| `twig-sling.idle / .pull1 / .pull2 / .pull3 / .release` | 1120 x 1200 RGBA each, one canvas, feet on one line; 1 cell = 359 px | Twig in his stock look with the slingshot. Do NOT draw the band, the pouch or the acorn. `twig-sling.json` gives per frame `forkLeft`, `forkRight`, `pouchRest`, `grip`, `feet` in px. The game places a frame so `pouchRest` is on the game's pouch point and `feet` on the page's bottom line, so `pouchRest` must be 1.52 cells (546 px) over the feet line. The pouch follows the finger up to 1.7 cells (610 px here) left, right and down from `pouchRest`: whatever you draw there ends up under the band and the pouch, so keep Twig's face out of it. Draw order: frame, back strand, the optional `.front` layer (only the near prong where the back strand passes behind it), pouch and acorn, front strand. The pouch is pulled toward the viewer, so nothing goes over it. Best rendered from the Blender project with the game's light, or made with an AI tool from the stock Twig frame. |
| `pouch.png` | 128 x 96 RGBA | Leather. The band colour as hex in `twig-sling.json`. |

## How many

- To light up every kind: 33 item pictures, 6 tiles (wood, end grain, shingle, stone, moss, boot rubber), 2 cracks and
  8 scene pictures (background, table, 5 Twig frames, pouch): 49 files. With every optional one (12 item pictures, 5
  Twig front layers): 66.
- First pilot (stage 1): the jar's labels and lids (delivered, in the game), `bottle.wrap`, `bottle.cork-top`, `tile.stone`, `tile.moss`,
  `table.png`, `background.jpg`, the Twig frames. Judge them on the phone, then the other kinds in stage order.

## Placeholder pictures of the demo

The demo sheet's stand-in pictures (a blueberry jar, an apple with a sticker, a red welly, a teal birdhouse, tiles, the
wood crack, the table, the background, Twig with a drawn fork) came from a scratch probe and are not kept. They show the
format only; they are not game art.
