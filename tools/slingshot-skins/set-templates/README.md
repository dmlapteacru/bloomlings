# Pictures for the building set (Twig's Slingshot+)

The owner's question of 2026-12-22: "maybe we can stretch a texture; you advise; we can try". We tried three ways on the same
block, beam and jar (`dotnet run -c Release --project playtest/preview -- --slingshot-textures <out.png>`):

| | what it is | vertices (block / beam / jar) | memory | what it looks like |
|---|---|---|---|---|
| A | the game paints the materials (one sheet) on a form with a sunk panel and a raised emblem | 910 / 910 / 1010 | 5.1 MB for all eight kinds in every colour | the emblem and the frame catch the light as it turns; the clearest at the game's size |
| B | one flat picture wrapped on a plain rounded box or jar | 294 / 434 / 761 | 1.0 MB a kind AND a colour at 512 px (4 MB at 1024) | the richest material close up; flat, as a sticker, once it tips |
| C | the picture's materials on the form of A, the emblem cut from the same picture and raised | 910 / 910 / 1010 | as B | both: a painted material and a real relief |

**Our advice.** Keep the form of A. If the owner draws, use his pictures as C: his materials and his emblems on our relief. The
jar already works so (his fruit pictures on the game's glass). B alone is worth it only for things too small to have a relief.
Until there are pictures A is what the game shows; it carries every colour in one sheet, so a table is drawn in few calls.

## The templates

`template-<kind>.png`, 1024 x 1024, one a kind (block, beam, jar, barrel, churn, planter, toadstool, gable; the block's
with a flower, `template-block-leaf.png`, `-drop.png` and `-acorn.png` with its other emblems):

- **red frame**: a side of the thing. Fill it whole. What lies along a red line is round the thing's edge.
- **pink margin**: bleed, 12 px round every side. Go on painting over it (the same colour as the side beside it), nothing important in it.
- **blue frame**: keep what matters inside it; between blue and red is the thing's rounded edge.
- **orange band** (block, beam): the step from the side's frame down to its sunk panel. The game's form has the step there: put the
  painted edge between frame and panel in the band, or the picture shows two.
- **green outline**: the one big emblem, exactly as way C cuts it out and raises it. Paint the emblem a little past the line (its own
  colour, no rim outside it): what lies outside is not cut with it. The jar's circle is its label.
- **grey**: not used. Leave it plain.

"Half way round" is one half of a round thing; the other half shows the same picture again, so its left and right ends must meet
(end them in the plain material).

**No light in the picture**: no highlight, no shade to one side, no cast shadow. The game lights the form, and a painted light turns
with the thing as it tumbles. A thin even dark line where two boards meet is fine. Paint the colours as they should look on the page:
the tool brightens a picture by what the light takes from a side that looks at the viewer (as it does the game's own sheets).

**No text**, no small pattern: a side is about 120 px wide on a phone.

Save as PNG in the template's size, the sides where they are. Put `block.png`, `beam.png`, `jar.png` in a folder and look at them with
`--slingshot-textures <out.png> <folder> [512 or 1024]` (one of them is enough; the test pictures stand in for the rest). (The other five kinds have templates; their forms read a picture once
one of these three is approved: `playtest/design/SlingshotFormsSetPictured.cs`.)

`make_templates.py` writes the templates (its `LAYOUT` is the one place with the sides' numbers) and, with `--test`, our three
test pictures in `test/`, painted by the script with brush strokes only to try the way; they are not for the game.

## Prompts for an image generator

Give the generator the template as the reference picture and this text, then the kind's own line.

> Game texture atlas, flat unwrapped surfaces, exactly the layout of the reference template: fill every white rectangle and the pink
> margin round it, keep each surface where it is, leave the grey areas plain grey. Hand-painted casual mobile game style, clean
> large shapes, soft visible brush strokes, saturated warm colours, high detail in the material itself. Completely flat even
> lighting: no highlights, no gradients from light, no cast shadows, no perspective, no 3D rendering, no outlines round the
> rectangles, no text, no letters, no logos. Remove all template lines and labels.

- **block**: *A child's wooden building block painted coral red. Each side: a broad frame of four mitred boards round a slightly
  deeper panel with long wood grain. FRONT and SIDE: one big white daisy with a golden middle filling the green outline. TOP:
  the same frame and panel with no flower. INSIDE: raw pale split pine, grain running up and down.*
  (Other colours: violet with a daisy; blue with a water drop; coral with a green leaf; any with an acorn.)
- **beam**: *Pale cream sandstone, dabbed in warm and cool tones, a few big soft dents, a carved line round each side near its
  edge. FRONT and SIDE: one big fresh green leaf with a clear middle rib and four pairs of veins filling the green outline, its tip up. END: the same
  stone, no leaf. PLAIN SIDE: the same stone, no leaf and no line.*
- **jar**: *BODY: glossy strawberry jam seen through glass, whole fruit and tiny golden seeds hanging in it, plain at the left and
  right ends; in the green circle a cream scalloped paper label with two big ripe strawberries. LID TOP: a red tin lid with the
  same cream label and one strawberry. LID SIDE: ribbed red tin. JAM: plain deep red jam.*
  (Also peach in orange, blackberry in violet, raspberry in pink.)
- **barrel**: *STAVES: upright honey-coloured oak staves of one width with dark joints; filling the green outline one big acorn, golden nut
  and brown crossed cap, in a thin cream rim. LID: three oak boards, the same acorn. HOOP: plain teal enamel.*
- **churn**: *BODY: the smooth teal enamel of a milk churn, nothing else on it; filling the green outline one big blue water drop in a cream
  rim. RIM and LID: plain cream enamel.*
- **planter**: *BODY: smooth teal glaze; filling the green outline one big white daisy with a golden middle. RIM: plain cream glaze. EARTH:
  dark brown garden soil seen from above.*
- **toadstool**: *CAP: bright red toadstool skin with seven or eight big round cream spots of three sizes, smaller toward the top
  edge. STEM: plain cream. GILLS: fine cream gills running from the middle outward.*
- **gable**: *FRONT: a triangle of plain cream plaster with one big coral flower in the green outline. TILES: one row of three rounded
  teal roof tiles seen from straight above. FRONT EDGE: their thick teal ends side by side.*
