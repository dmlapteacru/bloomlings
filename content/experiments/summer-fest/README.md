# Summer Fest (experiment, 2026-12-10)

The owner's picture pack "Summer Fest" (20 mosaics, a sheet sent on 2026-12-10), built into 20 levels that the full
playtest shows from an empty bubble on Home ("Summer Fest", under No Ads). The bubble opens a browse-only set:
‹ › between the 20 levels, the back button to Home, the levels playable but nothing counted (no progress, no rewards,
no guides or intros). This is not calendar content and is not part of the published round levels; it replaced the
Egg Trail experiment, which the owner dropped.

- `src/summer-fest.mjs`: the 20 pictures as a batch module (the whole square mosaic, background included, as cells;
  529–1156 cells, 6–8 colours in the 24-colour round palette). The owner's colours were mapped to the nearest free
  palette colour, with hand fixes on 1 (sun), 13 (cocktail) and 14 (basket). `pictures.mjs verify` passes on all 20.
- `publish-set.mjs`: from a sandbox rounds dir (`ROUNDS_DIR`) where the pictures were rendered, approved for the
  experiment and built with `levels.mjs build --classes Normal --recipes none --candidates 8 --no-intro --slot
  breather --accents off`, writes `levels/L0001–L0020.json` and `pictures/P9001–P9020.json` (Normal, no mechanics).
- `published/`: the pack the playtest carries (`playtest/Catalog.props` `EventContentDir`, Android assets under
  `events/summer-fest/`), made by
  `dotnet run --project playtest/check -- --publish-dev content/experiments/summer-fest/published --from content/experiments/summer-fest`.

Preview frames 310–331 (`playtest/preview/SummerFestFrames.cs`): the bubble on Home, each level, and a level being
played. Screens: `product/previews/summer-fest-2026-12-10/`.
