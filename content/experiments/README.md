# Event packs (experiment, 2026-12-09 / 2026-12-10)

**No longer in the APK since 2026-12-21:** Home's event bubbles carry the full event series of `content/events/` (its
README), which hold every picture of these packs. The packs stay as the sheets' sources and colours.

The owner's picture sheets as round levels behind Home's event bubbles in the full playtest: a row of empty round badges
under the header, one a pack (`events.json`, in its order). A bubble opens its pack's first level; ‹ › browse the pack,
the back button returns Home, and nothing is counted (no progress, rewards, guides or intros). Not calendar content and
not part of the game's published round levels.

| Pack | Sheet | Levels | Pictures |
|---|---|---:|---|
| `summer-fest` | Summer Fest (2026-12-09) | 20 | P9001–P9020 |
| `summer-fest-2` | Summer Fest — Part 2 | 20 | P9101–P9120 |
| `sweet-hearts` | Sweet Hearts — Silhouettes v2 | 30 | P9201–P9230 |
| `egg-trail-2` | Egg Trail — Part 2 | 30 | P9301–P9330 |

**Colours (the owner, 2026-12-10: "new colours as many as needed, as long as the shades are told apart").** Each picture
keeps the sheet's own colours: the cells' colours are clustered, shades closer than CIEDE2000 10 are merged (two big
areas that close, such as a white dove on cream, are pushed apart to 10 instead), and lone cells of rare colours (edge
specks) take their neighbours'. Each colour left is a round material code (the nearest palette colour, unique, so the
rules and the walkers' heroes stay the round engine's), and `<id>/palette.json` maps the picture's codes to its own hex.
The playtest shows a pack's level in those colours (`RoundLook.UsePalette`, presentation only; every other level keeps
the round palette).

**More distinct shades (the owner, 2026-12-10: close shades are hard to play, "but don't overdo it").** After the
first look every picture's colours were moved apart until every pair is at least ΔE2000 16 (the round palette's own
closest pair is 14.0): each colour moves at most ΔE2000 10 from the sheet's (4.7 on average), small areas more than big
ones, inside sRGB. Only the hexes changed (`colors` in `src/<id>.mjs` and `palette.json`); the rows, codes, levels and
published sets stay as they were.

Per pack:

- `src/<id>.mjs`: the pictures (`rows` in material codes, `colors` code → hex).
- `levels/`, `pictures/`: round-level.v1 / round-picture.v1, numbered 1..N in the sheet's order; Normal, no mechanics.
- `palette.json`: each picture's own colours.
- `published/`: the set the playtest carries (`playtest/Catalog.props`, Android assets under `events/`).

Rebuild a pack:

```
ROUNDS_DIR=<scratch> node tools/rounds/pictures.mjs render content/experiments/<id>/src/<id>.mjs
# mark the scratch pictures approved (the owner's experiment), then
ROUNDS_DIR=<scratch> node tools/rounds/levels.mjs build --approved --classes Normal --recipes none --candidates 8 --no-intro --slot breather --accents off
node content/experiments/publish-set.mjs <id> <scratch>
dotnet run --project playtest/check -- --publish-dev $PWD/content/experiments/<id>/published --from $PWD/content/experiments/<id>
```

A new pack: add it to `events.json` (id, a `Strings_en.csv` title key, a picture number base) and its title to
`Strings_en.csv`. Preview frames 310–315 (`playtest/preview/EventFrames.cs`) show
`content/events/` now.
