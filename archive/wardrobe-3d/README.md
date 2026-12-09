# Archive: the 3D-hero Wardrobe

This folder keeps the 3D-hero Wardrobe that was taken out of the game. Nothing here is built, linked, packed or shipped.
The Unity client, the playtest APKs, the preview, `client/DotnetCheck` and `tools/heroanim/check.mjs` read only the live
tree. The one exception is that `check.mjs` verifies the archived hero frames below are complete.

## What it was

The Wardrobe let the player dress the four accepted V2 heroes (Sprig, Bloom, Drop, Twig) in fitted outfit items:

- Four slots, each with its own Default: Head, Face, Body and Accessories (scarves and necks).
- Each family's outfit was saved on its own.
- Items were bought for Petals or earned as rewards.
- The outfits showed wherever a hero is drawn: Home's animated heroes, the win and milestone cards, the latch's hero,
  the walkers in the "heroes" mode, the profile avatar's hero, the Store's clearing previews and the Wardrobe's own
  stand and shelves.
- Every outfit was a stack of pre-rendered 2D layers (front and three-quarter Home views) baked from the owner's
  Blender models by `tools/heroanim`.

## When and why it was removed

On 2026-12-09 the owner decided to take it out of the game, in their words: «можем просто убрать все. оставь где-то в
репо это на всякий, но из игры убери» ("we can just remove all of it; keep it somewhere in the repo just in case, but
take it out of the game"). The game is not in production, so no save migration was needed: saves drop the per-family
outfit slots when they are read.

What stayed in the game:

- The heroes, always in their stock look. That is 8 frames: a front and a Home view per family, `tools/heroanim/stock-heroes.json`
  and `StockHeroArt` in the kit.
- The hero video pilot.
- Avatars, profile frames and badges, achievements, the clearing styles, the Store's Shop and Animations tabs, and the
  Scene Album.
- The bottom menu's Wardrobe place. It now opens a "New looks are coming soon!" page in the locked page's look.

No reward granted an outfit item (milestones grant profile items only), so no reward had to be replaced. The one-time
starter grant that ran when the Wardrobe unlocked was removed with it.

## Layout

Paths below this folder repeat the repository paths they came from:

| Archived | What |
|---|---|
| `client/Assets/Bloomlings/Art/Heroes/Resources/HeroMotion/` | 1240 outfit frames (front, Home, icons; about 35 MB), and the frames folder's full `manifest.json` as it last shipped (it also lists the 8 stock frames, which stay in the game) |
| `client/Assets/Bloomlings/Art/Shop/Resources/Shop/` | the Wardrobe stage and hats atlas pictures, with their Shop manifest entries |
| `client/Assets/Bloomlings/UI/Design/` | the outfit data and art kit (`*V2Art/Data`, `HomeHeroArt/Data`, `EyewearArt/Data`, `BloomExtrasArt/Data`, `WardrobeAdditionsArt/Data`, `WardrobeFinishArt/Data`, `HeroGearArt`, `WardrobeLayout`, `WardrobeShelfDesign`) |
| `client/Assets/Bloomlings/UI/Screens/WardrobeScreen.cs`, `playtest/design/WardrobeScreen.cs` | the Unity and playtest Wardrobe screens |
| `client/Assets/Bloomlings/Meta/Wardrobe/` | the full cosmetic catalog (outfit items, prices, unlock levels) and the outfit-aware `CosmeticCatalog` / `WardrobeService` |
| `client/Assets/Bloomlings/Tests/EditMode/` | the outfit, wardrobe layout and release tests |
| `client/Assets/Bloomlings/UI/Localization/Resources/Strings_en.wardrobe.csv` | the 136 English strings removed with it (outfit item names, the Wardrobe's roles, abouts and labels), to merge back into `Strings_en.csv` |
| `tools/heroanim/` | the add-on bakes and their records: eyewear, Bloom extras, Sprig / Twig additions, garment finish (`prepare-*`, `bake-*`, `review-*`, `package-*`, `validate-*`, `garment_cleanup.py`, their `*.json`) |

The family bake records (`tools/heroanim/{sprig,bloom,drop,twig}-v2.json`, `home-heroes.json`), their bake scripts, the
models, the references and the fitted sources under `tools/heroanim/models/` stay in place. They are the provenance of
the stock frames and of the profile identities. Files that were edited rather than moved (the hero views and figures,
`Visuals`, Home, the Store, the profile, the save, the economy, the backend catalog, the fixtures) are in their
pre-removal state in git history at commit `c0a92ab6`, the last commit before the removal.

## Bringing it back

This needs the owner's decision first. Then:

1. Move the archived files back to their paths. Restore the edited files' outfit code from git history: the outfit
   parameters of the hero views, `Visuals`, `KitRound.LatchHero`, `HomeScreen`, `WinScreen`, `MilestoneCard`,
   `ProfileAvatar`, `BloomlingFigure`, `ClearFxView`, `WorkerPool`, `TrayView`, the Wardrobe navigation in
   `DesignApp` / `HomeController`, the outfit slots in `PlayerSave` / `SaveSerializer`, the `system.wardrobe` demo, and
   the `feature.wardrobe` Remote Config key.
2. Merge the archived `CosmeticCatalog.json` items back into the live catalog. Then run `node
   tools/backend/build-economy.cjs` so the backend catalog, its fixture and `ServerEconomyCatalog.json` sell them
   again, and re-check `backend/tests`.
3. Put the frames back in `HeroMotion/` with the archived `manifest.json`. Restore the outfit sections of
   `tools/heroanim/check.mjs` from git history (they check every bake record's outputs and `*Data.cs`). Restore
   `bake.mjs`'s family and add-on runs.
4. Restore the preview fixtures (Wardrobe frames 26, 27, 30, 55, 56, 74, 75, 88, 108–232, among others). Add the
   asset slots back (`ui.wardrobe.illustrations`; the family tab and outfit card uses) and the archived strings. Regenerate the inventory
   (`dotnet run --project playtest/preview -- --inventory`) and re-run every check in `CLAUDE.md`.
5. The frames add about 35 MB to both APKs. They load on demand into the bounded hero cache, as before.
