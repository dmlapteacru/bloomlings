# Pictures the owner makes (spec 005 FR-019)

Everything else of the reference look is drawn in code. These pictures replace drawn or generated stand-ins; until a
file exists, the stand-in shows. Drop a file at its path with its exact name; both builds pick it up (the playtest
embeds the folders at build time, Unity loads them from `Resources`). The 3D heroes of section A also need one
`tools/artgen -- adopt` command (section A); the animated heroes (A10) and the Home layers (B1) go through
`tools/heroanim` instead.

Common rules:
- PNG, sRGB, 8-bit. Characters and the logo with a transparent background; backgrounds opaque.
- Characters: front or three-quarter view, the whole body inside the picture with a 4% margin (at least 2% stays fully
  transparent on every side), no ground or pedestal (the game draws them), at most a soft contact shadow under the feet,
  soft light from the upper left as in the reference. The hosts stand a picture on its feet line: 90% down a solo hero
  picture (A1–A5, A7; `HomeStage.FeetShare`) and 62% down the group (A6; `CharacterArt.GroupFeetShare`), so put the
  feet on that line and keep the space below it clear but for that shadow.
- Backgrounds: 1080 × 2340 (19.5:9). Keep the important part inside the middle 1080 × 1920; the top 12% sits under the
  top bar and the bottom 30% under the buttons or the tray.
- Note the tool, the author and the licence of each picture in a source record in the repository (by default
  `tools/artgen/models/owner-pictures.md`). The originality test
  needs it: section A pictures name it through `adopt`, and every background or logo (B, C) needs a row in
  `client/THIRD_PARTY_NOTICES.md` with its path and the record as its licence file, or
  `OriginalityTests.Client_HasNoImportedArtAudioOrFonts` fails.

## A. 3D heroes (Home, win and milestone, Wardrobe, profile)

Folder: `client/Assets/Bloomlings/Art/Characters/Resources/Characters/3d/`, with the generated pictures' exact names
and sizes (`CharacterArt.Hero`, `CharacterArt.Group`, `CharacterArt.Cheer`). A file replaces the generated picture of
that name; the cheer pictures (A7) are new.

`tools/artgen` manages this folder: its `manifest.json` lists every file with its hash, `-- check` fails on a file it
does not list or that differs from a fresh render, and `-- build` rewrites the generated pictures. So record each owner
picture before committing it: write its source record (tool, author, licence; by default
`tools/artgen/models/owner-pictures.md`), drop the file in, then run
`dotnet run --project tools/artgen -- adopt 3d/<file>.png`. The manifest then marks it `"source": "owner"`: `build`
keeps it, `check` verifies only its size, margin, hash and record, and the originality test accepts it with its record
(`tools/artgen/README.md`, "The owner's pictures"). When a hero (A1–A4) is the owner's, its face sits where the owner
drew it: set `CharacterArt.FaceCenterHero` to it, so a worn expression lands on the face, and deliver its blank twin
(A5) too.

| # | File | Size | Pose | Where | Slot |
|---|---|---|---|---|---|
| A1 | `sprig.png` | 512 × 576 | idle, happy, looking at the viewer | Home on the drawn stand-in (and for a family whose animated frames, A10, are missing), Wardrobe, profile | `char.hero3d.sprig` |
| A2 | `bloom.png` | 512 × 576 | idle, happy | same | `char.hero3d.bloom` |
| A3 | `drop.png` | 512 × 576 | idle, happy | same | `char.hero3d.drop` |
| A4 | `twig.png` | 512 × 576 | idle, happy | same | `char.hero3d.twig` |
| A5 | `sprig-blank.png` … `twig-blank.png` | 512 × 576 | the same four pictures without eyes and mouth (a worn cosmetic expression draws the face); until they are adopted, the hosts keep the owner's hero and show a worn expression as a small badge beside its face (`CharacterArt.HasMatchingBlank`, `OwnerBlanks`) | Wardrobe with an expression | the family's `char.hero3d.{family}` |
| A6 | `group.png` | 1200 × 720 | the four together, Sprig left, Bloom, Drop, Twig right, as in the reference's strip; no base (the game stands them on its stone pedestal); their feet on the line 62% down the picture (`CharacterArt.GroupFeetShare`), their heads from about 15% down (`CharacterArt.GroupHeadShare`) and the space below the feet clear, as in the generated group | Home (early), win, milestone, splash | `char.hero3d.group` |
| A7 | `sprig-cheer.png` … `twig-cheer.png` | 512 × 576 | celebrating: arms up, eyes closed with joy (the reference's win Bloom); feet on the line 90% down (`HomeStage.FeetShare`), as the solo heroes | win and milestone cards (the level's celebrant's, Twig or Sprig by turns, `CharacterArt.CelebrantOf`, the owner's choices of 2026-10-03; before them the family of the level's main variant) while its animated frames (A10) are missing; the group stands in while this is missing too | `char.hero3d.cheer.{family}` (`CharacterArt.CheerSlot`) |

Optional, if the outfits should be modelled instead of drawn over the hero (no build loads these yet: they need their
slots and loading code first):
- A8: one picture per family and outfit, `{family}-{outfit-id}.png`, 512 × 576 (the reference's "Flower Hat",
  "Explorer"). Without them the drawn hats, expressions and trails stay.
- A9: tab heads, `{family}-head.png`, 256 × 256, the head and shoulders (Wardrobe family tabs). Without them the solo
  picture is used, scaled.

**Delivered (2026-10-02): the animated heroes (A10, spec FR-028).** Four rigged FBX models made by the owner with Meshy
AI, one per family, carrying the clips of the owner's table (a 4 s idle, a 2 s reaction). `tools/heroanim` renders them
offline into flat frames (constitution VII: the game never loads a model; research D18):
`client/Assets/Bloomlings/Art/Heroes/Resources/HeroMotion/{family}-{idle|react|win|win2}-{NN}.png`, 144 a Meshy family (96 idle and 48
reaction frames at 24 fps, from the owner's 60 fps export of 2026-10-03, research D22) and 180 of Twig (its Blender model
of 2026-10-03: 72 idle, 36 reaction and 72 frames of the win's cheer, research D23) and 288 of Sprig (its Blender model of
2026-10-03: 96 idle, 72 reaction, 48 celebrate and 72 clap frames, research D24), 8-bit palette PNG files cropped from a 448 × 504 cell with the feet 90% down, listed in the
folder's `manifest.json`; slots `char.hero3d.motion.sprig|bloom|drop|twig` (`HeroMotion.Slot`); models in
`tools/heroanim/models/`, source record `tools/heroanim/SOURCE.md`. They show on Home and the splash (on the layered
fountain, B1) and on the win and the milestone (Twig and Sprig by turns, `CharacterArt.CelebrantOf`); the still pictures A1–A7 stay for the Wardrobe, the
profile, the group, the drawn stand-in and as the fallbacks. To change a hero, send its model again (an FBX or a `.glb`
with its textures embedded, its clips named in `tools/heroanim/heroes.json`), then run `node bake.mjs --only <family>` and `node check.mjs` in
`tools/heroanim` (`tools/heroanim/README.md`).

## B. Backgrounds

Folder: `client/Assets/Bloomlings/Art/Backgrounds/Resources/Backgrounds/`. The names are `OwnerPictures.Home`,
`Splash`, `Wardrobe` and `OwnerPictures.Gameplay(themeId)`; `OwnerPictures.SlotOf` gives each one's slot. The opaque
pictures are stored as JPEG (quality 90) whatever their delivered format; a picture still awaited (B6) may come as PNG.

| # | File | Where | What | Slot |
|---|---|---|---|---|
| B1 | `home.jpg` and its layers (below) | Home, splash | **delivered (2026-10-02) as the owner's layered Home** (`bloomlings_home_assets.zip`): the garden diorama of the reference (ruins with stone arches, a round stone well with the lotus fountain in the middle, flowers and bushes, soft sunlight) in layers, **without the heroes**, so the animated heroes (A10) stand between them (spec FR-028, contracts/look.md §6.4); empty space at the top for the logo and at the bottom for the level plaque and Play (since 2026-10-04 its garden layer `home.jpg` is the owner's calm `01_home_calm_garden.png`, `bloomlings_calm_backgrounds.zip`, under the same fountain layers; `05_home_lotus_fountain_calm.png`, a garden with the fountain painted in, is not used: the heroes stand between the fountain's layers) | `bg.home` and the layer slots below |
| B2 | `gameplay-daylight.jpg` | levels 1–99 and every fourth band | a lush garden seen from above: grass, bushes and flowers at the edges, the middle calm (the board covers 86% of the width between 8% and 53% of the height, the tray the bottom 38%) (since 2026-10-04 the owner's calm `04_lotus_courtyard_calm_background.png`, `bloomlings_calm_backgrounds.zip`: fewer flowers, calmer colors) | `bg.theme.daylight_garden` |
| B3 | `gameplay-pond.jpg` | from level 100 | the same lawn with water lilies and a pond edge (since 2026-10-04 the owner's calm `06_lily_pond_calm_background.png`, `bloomlings_calm_backgrounds.zip`: fewer flowers, calmer colors) | `bg.theme.pond` |
| B4 | `gameplay-orchard.jpg` | from level 150 | the lawn with fruit trees' shade and fallen fruit (since 2026-10-04 the owner's calm `03_orchard_calm_background.png`, `bloomlings_calm_backgrounds.zip`: fewer flowers, calmer colors) | `bg.theme.orchard` |
| B5 | `gameplay-moonlit.jpg` | from level 200 | the lawn at dusk with fireflies (since 2026-10-04 the owner's calm `07_evening_fireflies_calm_background.png`, `bloomlings_calm_backgrounds.zip`: fewer flowers, calmer colors) | `bg.theme.moonlit_garden` |
| B6 | `splash.png` | splash | the Home garden, more blossoms (not shown since FR-039: the splash is the lotus loader on parchment; no longer needed) | `bg.splash` |
| B7 | `wardrobe.jpg` | Wardrobe and the Store page (both builds) | the garden arches of the reference's Wardrobe, empty middle for the hero on the pedestal (since 2026-10-04 the owner's calm `08_wardrobe_calm_garden.png`, `bloomlings_calm_backgrounds.zip`: fewer flowers, calmer colors) | `bg.wardrobe` |
| B8 | `win.jpg` | the full-screen win | a garden with soft light from the middle, calm in the middle (the picture, the hero and the pedestal cover it); without it the gameplay garden shows, blurred and lightened (since 2026-10-04 the owner's calm `02_win_calm_garden_glow.png`, `bloomlings_calm_backgrounds.zip`: fewer flowers, calmer colors, the hero on its round stone stage, `OwnerPictures.WinStageShare` 0.60; since 2026-10-08 the owner's restyled garden, its stage at 0.58) | `bg.win` |

From the owner's note of 2026-10-04 (spec FR-031, contracts/look.md §1.4) every background (B1 to B8) kept at most
70% of the animated heroes' mean saturation, scaled offline by `tools/heroanim/saturation.mjs` (the B1 layers by
`layers.mjs`, as one scene). Since 2026-10-08 every picture, the backgrounds too, keeps its colors as delivered (the
owner; FR-031 as changed). Later that day the owner asked for every background "a little, just a touch" blurred and
darkened (spec FR-049): the pictures as delivered are kept in `tools/heroanim/backgrounds/` (drop a new one there with its
name) and `node tools/heroanim/backdrops.mjs` writes the shown ones into the Backgrounds folder: B1's garden and B2 to B8
blurred by a Gaussian of 3 / 1080 of their width and 14% darker, B1's fountain layers 14% darker only
(`tools/heroanim/backdrops.json`, checked by `check.mjs`).

The B1 layers (the Backgrounds folder, through `backdrops.mjs`; prepared by `tools/heroanim/layers.mjs` from the owner's five 852 × 1846 layers,
their boxes in `HomeLayersData.cs`, source record `tools/heroanim/SOURCE.md`):

| File | Layer | Slot |
|---|---|---|
| `home.jpg` | the garden: sky, arches, flowers and paving, without the fountain (852 × 1846, JPEG) | `bg.home` |
| `home-fountain-back.png` | the fountain's basin, its pool, pedestal, waterfalls and the bushes behind it, behind the heroes (since 2026-10-08 the owner's basin without a lotus) | `bg.home.fountain_back` |
| `home-lotus.png` | the lotus on the basin's pedestal, drawn over Bloom, who stands behind it (since 2026-10-08 the owner's lotus picture, at 0.72; it was cut out of the fountain's back) | `bg.home.lotus` |
| `home-fountain-front.png` | the fountain's front bushes in the corners, before the heroes (since 2026-10-08 the owner's two bushes at 0.82 toward the corners) | `bg.home.fountain_front` |
| `home-shadow.png` | one soft shadow (the sheet's front left one), drawn under every hero | `bg.home.shadow` |
| `home-garden.jpg` | the owner's garden of the Home mockup (2026-12-14): a lawn with a stone path, a stone cottage with an arch and a red flag, a wooden fence and blossoming trees (941 × 1672, JPEG from the owner's PNG `4597ce3c…`, as delivered); only the playtest's mockup Home draws it (`OwnerPictures.HomeGarden`), the terrace stays for the other looks and Unity | `bg.home` |
| `home-petals.png` | removed on 2026-10-06 with Home's falling petals (the owner's `05_home_petals_overlay.png` is not used) | — |

To change them, send the five full-size layers again (the garden opaque, the others transparent, in the same order),
then run `node layers.mjs <folder>` and `node check.mjs` in `tools/heroanim`; the fountain of 2026-10-08 (three pictures on
their own canvas) was fitted by hand, its boxes and hashes recorded in `HomeLayersData.cs` and `layers.json`. Without the fountain layers Home shows the
garden alone, with no heroes.

## C. Logo

Folder: `client/Assets/Bloomlings/Art/Brand/Resources/Brand/` (names `OwnerPictures.Logo` and `OwnerPictures.Tagline`).

| # | File | Size | What | Slot |
|---|---|---|---|---|
| C1 | `logo.png` | 1200 × 440, transparent | the reference's wooden "Bloomlings" letters with leaves and small flowers | `brand.wordmark` |
| C2 | `tagline.png` | 1000 × 80, transparent | "SMALL FRIENDS. BIG GARDENS." (optional, for later: neither build shows a tagline yet, so the slot is registered as not drawn) | `brand.tagline` |
| C3 | `tools/appicon/source/app-icon.png` | 1254 × 1254, full-bleed on yellow | the app icon: Sprig and Bloom cheek to cheek (the owner, 2026-12-21: two launch icons, «одна дефолтная, одна на 14 февраля. поставь дефолтную сейчас. вторую сохрани в коде тоже»; the Valentine's one, a postman hero with a heart letter on pink, is `tools/appicon/source/app-icon-valentine.png`, cut by `dotnet run --project tools/appicon -- valentine`; until then Sprig as an angel, the owner's of 2026-12-16, and before it Bloom in a lotus with Sprig, Drop and Twig, the owner's of 2026-10-06, both in Git history); `tools/appicon` cuts it into `client/Assets/Bloomlings/Art/Brand/AppIcon/` (applied by `CiBuild.ApplyIcons`) and the playtest's `playtest/icon/` mipmaps (adaptive, round, legacy) | the launcher, not a slot |

## D. Owner pictures that replace drawn icons and leaves (owner's review, spec 005 FR-027)

The owner supplies these ("картинки я тебе дам, листочков, иконки бафов"). Until a file exists, the drawn version
shows; once it exists, both builds draw it in the drawn version's place (contracts/look.md §3.10: a booster icon
wherever the booster's icon shows, the leaves mirrored or turned as listed). Each is transparent, sRGB, drawn in the reference's style (soft light from the upper left, a darker outline,
gloss). Any size with the given proportions works: the session resizes delivered files to these sizes.

Folder `client/Assets/Bloomlings/Art/Icons/Resources/Icons/` (both builds embed or load it):

| # | File | Size | What | Slot |
|---|---|---|---|---|
| D1 | `booster-extra_slot.png` | 512 × 512 | Extra Slot: two cream slots behind a green tile with a plus (the owner's icons of 2026-12-14, `Art/Icons/README.md`); the icon only, no box (the game draws the cream box, the badge and the price); about 2% margin | `booster.extra_slot` |
| D2 | `booster-shuffle.png` | 512 × 512 | Shuffle: two yellow arrows round a flower tile and a leaf tile | `booster.shuffle` |
| D3 | `booster-return.png` | 512 × 512 | Return: a yellow arrow turning back over a leaf tile | `booster.return` |
| D4 | `booster-bloom_burst.png` | 512 × 512 | Bloom Burst: a pink flower in a yellow burst | `booster.bloom_burst` |

Folder `client/Assets/Bloomlings/Art/Decor/Resources/Decor/`:

| # | File | Size | What | Slot |
|---|---|---|---|---|
| D5 | `ivy.png` | 512 × 512 | the clover/ivy cluster on the LEFT end of a wooden sign (the level sign, the Wardrobe and Store banners); the game mirrors it for the right end; the cluster's middle sits on the plank's end | `ui.sign.ivy` |
| D6 | `flowers.png` | 512 × 512 | the leaves with white flowers on the top-left of the "Level complete!" sign; mirrored for the other end | `ui.sign.flowers` |
| D7 | `button-leaves.png` | 256 × 256 | the small sprig with a white flower on the top-left corner of the Play and Next buttons; mirrored and turned for the bottom-right corner | `ui.deco.garden` |
| D8 | `logo-leaves.png` | 512 × 512 | only if the logo picture (C1) does not come: the leaf cluster at the left end of the drawn wordmark; mirrored for the right | `ui.logo.wood` |

The bottom menu's icons (spec FR-030, contracts/look.md §6.7): **delivered on 2026-10-04** by the owner in
`bloomlings_bottom_nav_icons_clean.zip` (1254 × 1254, trimmed to their alpha and fitted into 512 × 512 with a 20 px
margin; record `tools/artgen/models/owner-pictures.md`, notices `client/THIRD_PARTY_NOTICES.md`), in the Icons folder
`client/Assets/Bloomlings/Art/Icons/Resources/Icons/` (names `OwnerPictures.NavIcon(place)`). Each sits on the wooden bar
in its place (a square 0.86 of the plank's height) or, for the screen's own place, in the raised medallion (0.7 of its
disc); while a file is missing, the place's drawn glyph shows (`BottomNav.Fallback`).

| # | File | Size | What | Slot |
|---|---|---|---|---|
| D9 | `nav-shop.png` | 512 × 512 | the Shop: a cottage shop with a pink and white striped awning and flowers | `icon.nav.shop` |
| D10 | `nav-wardrobe.png` | 512 × 512 | the Wardrobe: a pink shirt with a white flower on a gold hanger | `icon.nav.wardrobe` |
| D11 | `nav-home.png` | 512 × 512 | Home: a cream cottage with a red roof, a wooden door and flowers | `icon.nav.home` |
| ET1 | `eggtrail-map-1.jpg` … `-4.jpg` | 4 × 1080 × 2400, JPEG | Egg Trail's map (Easter, 2026-12-25), one 1080 × 9600 picture from its top: the golden egg's stage, the arch, brooks and bridges, cottages, the mill, the hen-house, the start; painted and laid by `tools/egg-trail/map.py`, every thing a toy of `tools/artkit` | `ui.eggtrail.map` |
| ET2 | `eggtrail-egg-1.png` … `-9.png` | 720 × about 706 each | the nine eggs, a sheet each: whole, the shell open in two layers, its top beside the nest and in ten moments of its flight, three bits | `ui.eggtrail.egg` |
| ET3 | `eggtrail-gold.png` | 1900 × 1692 | the golden egg's sheet: whole and open, crown, wings, nest, its top's flight | `ui.eggtrail.golden`, `.finale` |
| ET4 | `eggtrail-small.png` | 1024 × 1120 | the nests, the bar's ten eggs, two paw prints, blossoms, two butterflies in parts, the light, its rays, a shade | `ui.eggtrail.prints`, `.butterfly`, `.light` |
| ET5 | `eggtrail-sails.png` | 640 × 384 | the mill's sails | `ui.eggtrail.mill` |
| ET6 | `eggtrail-balloon.png` | 264 × 420 | a painted egg as a hot-air balloon | `ui.eggtrail.balloon` |
| ET7 | `eggtrail-logo.png` | 1298 × 282 | "Egg Trail" in toy letters between two eggs | `ui.eggtrail.logo` |
| SB1 | `summerbingo-beach.jpg`, `summerbingo-meadow.jpg` | 927 × 1648, JPEG | Summer Bingo's two backgrounds (2026-12-26): the owner's summer scenes without their objects, softened (`tools/summer-bingo/sheet.py`) | `ui.bingo.ground` |
| SB2 | `summerbingo-things.png` | 600 × 200 | a shell, a starfish and a beach ball among the coins of its chests | `ui.minigame.chest_opening` |
| SB3 | `frame-summer-fest.png` | 1254 × 1254 | the profile frame Summer Shore: a white and blue rope between gold hoops, hibiscus, a ball, a starfish, a shell; a stand-in until the owner gives his own | `cosmetic.frame.summer_fest` |
| D12 | `nav-leaderboard.png` | 512 × 512 | the Leaderboard: a gold trophy with a star, flowers at its foot | `icon.nav.leaderboard` |
| D13 | `nav-collection.png` | 512 × 512 | the Collection: a purple album with a white flower and gold corners | `icon.nav.collection` |

Home's promo scenes (spec FR-032, contracts/look.md §6.4.1): **delivered on 2026-10-04** by the owner in
`bloomlings_daily_noads_anim_assets_fixed.zip` (separate transparent layers with an animation guide), in the Decor
folder `client/Assets/Bloomlings/Art/Decor/Resources/Decor/` (names `HomePromo.Pictures`; record
`tools/artgen/models/owner-pictures.md`, notices `client/THIRD_PARTY_NOTICES.md`). Each layer keeps its whole canvas
(the stands 1448 × 1086 fitted into 724 × 543, the others 1254 × 1254 into 512 × 512), so the kit's pivots and offsets,
in the owner's pixels, hold. The pack's red "!" badge (`05_daily_notification_badge.png`) is not used (the owner's note:
no notification mark). Since the owner's Daily Reward of 2026-10-09 (spec FR-050) the Daily scene wears a "!" while a
step waits unopened, drawn by the kit (`ui.badge.alert`, contracts/look.md §6.23) as the pack's picture is not in the
repository; sent again, it could take the drawn badge's place. While a file is missing, the scene's label shows on a wooden sign.

| # | File | Size | What | Slot |
|---|---|---|---|---|
| D14 | `promo-noads-platform.png` | 724 × 543 | No Ads: the flowered stone stand with an empty wooden plaque (the game writes "No Ads") | `ui.promo.no_ads` |
| D15 | `promo-noads-sprig.png` | 512 × 512 | No Ads: Sprig pushing, palms to the right | `ui.promo.no_ads` |
| D16 | `promo-noads-sign.png` | 512 × 512 | No Ads: the wooden sign with the crossed-out "AD" | `ui.promo.no_ads` |
| D17 | `promo-noads-lotus.png` | 512 × 512 | No Ads: the glowing lotus with petals and sparkles that blooms in their place | `ui.promo.no_ads` |
| D18 | `promo-daily-platform.png` | 724 × 543 | Daily: the flowered stone stand with an empty wooden plaque (the game writes "Daily") | `ui.promo.daily` |
| D19 | `promo-daily-book.png` | 512 × 512 | Daily: the closed purple album with a flower | `ui.promo.daily` |
| D20 | `promo-daily-book-open.png` | 512 × 512 | Daily: the album open on its pages | `ui.promo.daily` |
| D21 | `promo-daily-stamp.png` | 512 × 512 | Daily: the pink flower stamp | `ui.promo.daily` |
| D22 | `promo-daily-sparkles.png` | 512 × 512 | Daily: the ring of petals and sparkles that bursts out after the stamp | `ui.promo.daily` |

## G. Gameplay characters and variant icons (owner's request, 2026-10-02)

The owner makes these next, in the style of their heroes (soft 3D volume, gloss, light from the upper left), as
transparent PNG files sent in the chat; the session cuts, sizes and wires them.

**G1–G8: the eight variant characters** — the small Bloomlings that walk from the arch to their tiles (spec 004
walkers) and fill the Bloomlings sheet. One per variant (not one per family): the two variants of a family differ in
**shape**, not only color (spec 001 FR-005, research D10). 512 × 512, full body, facing the viewer, happy, feet about
90% down, no ground or shadow. Optional: a second "step" pose for a walk cycle.

| # | Variant | Family | Look | Body color |
|---|---|---|---|---|
| G1 | Leaf | Sprig | Sprig with a fresh leaf, bright lime | `#99D323` |
| G2 | Moss | Sprig | a puffy moss-cushion Sprig, teal | `#0FB198` |
| G3 | Flower | Bloom | Bloom, hot pink, five petals | `#FF3B89` |
| G4 | Violet Bud | Bloom | a closed tulip bud with green sepals, purple | `#7F3CC4` |
| G5 | Water | Drop | a pointed drop, blue | `#3485E7` |
| G6 | Dew | Drop | a round dewdrop with a sparkle, light cyan | `#61DAE1` |
| G7 | Wood | Twig | a little stump with rings on its top, brown | `#9B4904` |
| G8 | Acorn | Twig | an acorn in its cap, amber | `#CF7F20` |

**G9–G16: the eight variant icons** — on pods, Waiting Slots and the jam card (the reference's "Target Variants"
strip). 512 × 512, the icon only (the game draws the colored tile), glossy with a dark outline like the booster icons,
in a shade of its tile color: Leaf a leaf with a vein, Moss a round moss cap, Flower a pink flower with a yellow
center, Violet Bud a purple bud, Water a pointed blue drop, Dew a light round droplet with a sparkle, Wood a stump or
log slice with rings, Acorn an acorn.

**G17–G24 (optional): simplified board gems** — the same eight shapes as flat gems with a thick dark outline and a
highlight, 256 × 256, for the small board tiles (40–60 px on a phone). Without them the drawn gems stay.

**Delivered (2026-10-02, `bloomlings_all_icons_assets.zip`):** G9–G24 and the currency lotus, in
`client/Assets/Bloomlings/Art/Icons/Resources/Icons/` (record `tools/artgen/models/owner-pictures.md`):
`variant-{leaf,moss,flower,bud,drop,dew,log,acorn}.png` (G9–G16, 512 × 512; `OwnerPictures.VariantIcon`, slots
`tile.icon.{id}`), `field-{…}.png` (G17–G24, 256 × 256; `OwnerPictures.FieldIcon`, slots `tile.gem.{id}`) and
`currency-lotus.png` (256 × 256; `OwnerPictures.CurrencyLotus`, slot `currency.petal`). Both builds draw the candy tile's
face and the icon over it (contracts/look.md §3.11): the field icon on the board and the finished picture, the detailed
one on pods, slots, the jam row, flights and every other sticker tile; the lotus wherever the Petals show.

**G25–G32: the four expansion variants' icons (delivered 2026-10-10, sent in the chat):** Vine (a lime curl with
leaves), Berry (red berries with leaves), Mist (blue-violet wisps) and Bark (a brown bark piece), one picture each, in
the same folder: `variant-{vine,berry,mist,bark}.png` (G25–G28, 512 × 512, slots `tile.icon.{id}`) and
`field-{…}.png` (G29–G32, 256 × 256, slots `tile.gem.{id}`), both made from the same picture (the owner: "use the same
pictures there and there"); Berry with a cream ring round its silhouette so it reads on its dark red tile. Since
2026-10-10 every icon in the folder is a 256-color PNG with alpha (the record says how).

**Later (optional):** the expansion variants' G1–G8 rows, and the mechanics' board objects
(stone obstacle, gate, fountain, chest, statue, bridge, key, lock, the "?" mystery tile), all drawn in code today.

## I. Profile avatars (the owner's delivery of 2026-10-05, spec 005 FR-037)

The profile page's avatar pictures, from `Bloomlings_Avatars.zip`: opaque square paintings of a family's character on a
soft background, shown in a round mask on Home's avatar button, the profile page, the edit card and the player's own
leaderboard row. Stored as 384 × 384 JPEG (quality 88) in `Art/Avatars/Resources/Avatars/` (Unity `OwnerArt.Avatar`,
the playtest `avatar/{name}`), one slot `ui.avatar` (`AvatarCatalog`). Recorded in `tools/artgen/models/owner-pictures.md`.

| # | File | Size | What | Price |
|---|---|---|---|---|
| I1 | `sprig_default.jpg` | 384 × 384 | Sprig, the owner's standard avatar of 2026-12-18 | free |
| I2 | `bloom_default.jpg` | 384 × 384 | Bloom (a new profile's avatar), the owner's standard avatar of 2026-12-18 | free |
| I3 | `drop_default.jpg` | 384 × 384 | Drop, the owner's standard avatar of 2026-12-18 | free |
| I4 | `twig_default.jpg` | 384 × 384 | Twig, the owner's standard avatar of 2026-12-18 | free |
| I5 | `sprig_ladybug_watercolor.jpg` | 384 × 384 | Sprig with a ladybug, watercolor | 300 |
| I6 | `bloom_ribbon_plush.jpg` | 384 × 384 | Bloom with a ribbon, plush | 300 |
| I7 | `drop_sailor_sticker.jpg` | 384 × 384 | Drop in a sailor cap, sticker | 300 |
| I8 | `twig_glasses_scarf_clay.jpg` | 384 × 384 | Twig with glasses and a scarf, clay | 300 |
| I9 | `sprig_dewdrop_papercut.jpg` | 384 × 384 | Sprig with dewdrops, paper cut | 600 |
| I10 | `sprig_flower_crown_3d.jpg` | 384 × 384 | Sprig with a flower crown | 600 |
| I11 | `drop_bubble_shell_3d.jpg` | 384 × 384 | Drop with bubbles and a shell | 600 |
| I12 | `twig_autumn_wreath_3d.jpg` | 384 × 384 | Twig with an autumn wreath | 600 |
| I13 | `bloom_pearl_tiara_3d.jpg` | 384 × 384 | Bloom with a pearl tiara | 1200 |
| I14 | `bloom_jeweled_crown_magic.jpg` | 384 × 384 | Bloom with a jeweled crown | 1200 |
| I15 | `bloom_golden_egg_motion.jpg` | 384 × 384 | Bloom with a golden egg, animated | free |
| I16 | `twig_egg_detective_motion.jpg` | 384 × 384 | Twig the egg detective, animated | free |
| I17 | `bloom_heart_princess_motion.jpg` | 384 × 384 | Bloom the heart princess, animated | free |
| I18 | `sprig_heart_king_motion.jpg` | 384 × 384 | Sprig the heart king, animated | free |
| I19 | `drop_earth_sprout_motion.jpg` | 384 × 384 | Drop with his sprout (Earth Day), animated | free |
| I20 | `sprig_bouquet_motion.jpg` | 384 × 384 | Sprig with his bouquet (March 8), animated | free |

The prices are the owner's tiers (300 / 600 / 1200 Petals, Remote Config `economy.price.avatarCommon`, `avatarRare`,
`avatarSpecial`); which picture is in which tier was proposed by the implementation (the simpler styles at 300, the
3D and paper-cut ones at 600, the two crowned Blooms at 1200) and is the owner's to change.

I1–I4 are the owner's standard avatars of 2026-12-18 ("replace all the free ones with these"; 512 px pictures written at
384 px by `tools/profile-motion/prepare.py`, the ids kept). I15–I20 are the owner's animated avatars of 2026-12-18 (Kling videos, I19–I20 the second pair of that day): the JPEG is the loop's first frame, shown while
the frames load and wherever a build plays no frames (Unity, for now); the playtest plays the 3 s loop of 72 frames
(`playtest/herovideo/avatar-<id>-NNN.webp`, 24 a second, `AvatarItem.MotionFrame`). Free in the prototype, listed after
the four defaults. With them came four profile frames, Royal Hearts, Bunny Trail, Morning Dew and Spring Breeze
(`Decor/frame-royal-hearts.png`, `frame-egg-trail.png`, `frame-earth-day.png`, `frame-march-8.png`, 1254 × 1254), free for
everyone after the owner's four standard frames (`Decor/frame-orange.png`, `-pink`, `-blue`, `-green`, 512 × 512, still;
they replaced the five drawn frames), moved by the game after the owner's notes (`ProfileFrameMotion`; `tools/profile-motion/README.md`).

## J. Slingshot+'s scene (the owner's AI-made pictures of 2026-12-14)

The page of Twig's Slingshot+ (plan `product/plans/slingshot-skins-2026-12-14.md` §3), in the Decor folder
`client/Assets/Bloomlings/Art/Decor/Resources/Decor/` (names `OwnerPictures.SlingshotBackground`, `SlingshotTable(cloth)`,
`SlingshotLogo`; the kit's `SlingshotScenePictures` places them). The originals stay in `tools/slingshot-skins/source/scene/`
(source data, never APK assets); `python3 -I tools/slingshot-skins/prepare_scene.py` writes the derivatives (record
`client/Assets/Bloomlings/Art/Decor/SOURCE.md`, notices `client/THIRD_PARTY_NOTICES.md`). While a file is missing, the
drawn garden, the drawn table or the wooden title sign shows.

| # | File | Size | What | Slot |
|---|---|---|---|---|
| J1 | `slingshot-background.jpg` | 802 × 2161, JPEG | a wide spring meadow, a house, a windmill and trees small on its horizon (the owner's, 2026-12-22; a spring fair before): covers the page behind the scene, still when the world shakes, its horizon on the camera's; 1080 × 2640 would be sharper on a phone | `ui.minigame.ground` |
| J2–J5 | `slingshot-table-yellow.png`, `-red`, `-pink`, `-blue` | 1184 × 518 | the owner's tables with tablecloths, fitted to the physics table's parallel view (160 px a cell); drawn in three slices at the physics pieces' turns; the stages take them in turn (yellow, red, pink, blue, yellow, red: `SlingshotScenePictures.StageTables`) | `ui.minigame.table` |
| J6 | `slingshot-logo.png` | 768 × 317 | "Twig's Slingshot" on a wooden sign with a slingshot and an acorn: the page's title | `ui.minigame.logo` |
| K1 | `garden-background.jpg` | 896 × 1755, JPEG | Sprig's Garden: a garden with a shed, a sack, a watering can and a market stall over a lawn, covering the page (`tools/sprig-garden/prepare_garden.py`) | `ui.minigame.garden.ground` |
| K2 | `garden-logo.png` | 768 × 336 | "Sprig's Garden" on a wooden sign: the page's title | `ui.minigame.garden.logo` |
| K3 | `garden-frame.png` | 1024 × 974 | the board's wooden frame round its soil, drawn as a 9-slice round the beds | `ui.minigame.garden.frame` |
| K4 | `garden-tile.png` | 256 × 253 | a bed's soil tile with pebbles, giving as the trowel goes in; the pits and the clod are cut from it (K8) | `ui.minigame.garden.bed` |
| K6 | `garden-shovel.png` | 384 × 385 | the shovel's icon: a trowel with a blue blade and an orange handle, on its card at the page's bottom, and digging the beds (`SprigGardenDig`) | `ui.minigame.garden.tool.shovel` |
| K7 | `garden-card.png` | 1093 × 1356 | the cards under the shovel and each shape of the Find: panel: the offers' orange frame without its corner flowers (a 9-slice as the popups') | `ui.minigame.garden.card` |
| K8 | `garden-dig.png` | 1320 × 626 | the digging's sheet: three pits, the cracks, the clod, the corners, the trowel's shadow, a shadow, a light, a puff, six crumbs and a glint, cut from K4, K6 and the frame's soil by `tools/sprig-garden/dig_sheet.py` | `ui.minigame.garden.dig` |
| K9 | `garden-gems.png` | 1288 × 184 | the shapes' gems, seven clear crystals in the tokens' colours, drawn by `tools/sprig-garden/gem_sheet.py` | `ui.minigame.garden.gem` |
| MC1 | `chest-sprout.png` | 1510 × 989 | Sprig's Garden's last chest's parts (the front, the lid shut and open, the box, the coins, the clasp's light), cut from the owner's Earth Day sprout chest by `tools/mini-chests/gen_chest.py` | `ui.minigame.chest_opening.chest` |
| MC2 | `chest-purple.png` | 1510 × 762 | the same of his purple Treasure Trail chest: Slingshot+'s, Bloom's Nectar's and Droplet Drop's last chest | `ui.minigame.chest_opening.chest` |
| MC3 | `chest-red.png` | 1510 × 919 | the same of his red Treasure Trail chest, for the games that end in a red chest | `ui.minigame.chest_opening.chest` |
| MC4 | `chest-opening.png` | 1160 × 724 | the chests' opening, shared by every mini-game: the coin's turn, the lights, the puffs, the dusk, the garden's turned earth, by the same script | `ui.minigame.chest_opening` |
| K10 | `garden-passage-earth.jpg` | 1080 × 2340, JPEG | the passage between two gardens: the face of the earth covering the page, with stones, roots and buried crystals, painted by `tools/sprig-garden/passage_sheets.py` in K4's hues | `ui.minigame.garden.passage` |
| K11 | `garden-passage-edges.png` | 2030 × 1553 | the earth's broken edges at 3/4 of their size on the page: the two tongues of the slide that covers it, and the trench's four sides, each always its own thickness | `ui.minigame.garden.passage` |
| K12 | `garden-passage.png` | 1240 × 1560 | the passage's sheet: clods, the heap, the welt, the trowel upright, the sign's board, plank, post and flowers, sprouts, the green beetle, the chest and a puff, cut from K3, K4, K6, the skins' plank and flowered sign, Droplet Drop's leaf and Earth Day's sprout chest | `ui.minigame.garden.passage` |
| K5 | `bubble-garden.png` | 512 × 406 | a garden bed with a sprout and a trowel: Home's garden bubble | `ui.home.bubble.garden` |
| N1 | `nectar-background.jpg` | 941 × 1672, JPEG | Bloom's Nectar: a market garden with a blossoming tree, an awning, a windmill, honey and berries over a stone floor, covering the page | `ui.minigame.nectar.ground` |
| N2 | `nectar-logo.png` | 768 × 298 | "Bloom's Nectar" on a wooden sign: the page's title | `ui.minigame.nectar.logo` |
| N3 | `nectar-jar.png` | 512 × 515 | the jar of pink nectar standing on the board's frame, hopping in the passage between two recipes, hopping and sparkling once the last one is guessed | `ui.minigame.nectar.jar` |
| N4 | `nectar-frame.png` | 1024 × 1393 | the board's wooden frame with leaves round a cream panel, drawn as a 9-slice round the places | `ui.minigame.nectar.frame` |
| N5 | `nectar-tray.png` | 1024 × 210 | the ingredients' tray: a wooden plank drawn as a 9-slice by its rounded ends | `ui.minigame.nectar.tray` |
| N6 | `bubble-nectar.png` | 512 × 455 | a corked bottle of pink nectar with a hibiscus: Home's nectar bubble and the drops beside Mix | `ui.home.bubble.nectar` |
| N7 | `nectar-ingredient-*.png` (12) | 256 × 256 each | the ingredients: hibiscus, blueberries, lemon, honeycomb, mint, raspberry, lavender, daisy, coconut, ginger, pomegranate, vanilla | `ui.minigame.nectar.ingredient` |
| N8 | `nectar-passage-body.jpg` | 600 × 880, JPEG | the passage between two recipes: the nectar under its surface, shown at twice its size over the page, painted by `tools/bloom-nectar/passage_sheets.py` | `ui.minigame.nectar.passage` |
| N9 | `nectar-passage-sign.png` | 1100 × 976 | the sign floating in it: a round of cream in a ring of honey, and the berry ribbon's middle and two tails | `ui.minigame.nectar.passage.sign` |
| N10 | `nectar-passage.png` | 1024 × 2342 | the passage's sheet: the sheet of nectar the tipped jar throws out, its front and its top moment after moment, that jar empty and the nectar in it, the surface, its foam and net of light, the crown, bubbles, drops, the arcs of light that turn as it runs out, and N7's twelve ingredients sunk in the nectar | `ui.minigame.nectar.passage` |
| D1 | `droplet-background.jpg` | 1440 × 2559, JPEG | Droplet Drop: a greenhouse with an arched window, a lantern, a fountain and plants over a stone floor, covering the page | `ui.minigame.droplet.ground` |
| D2 | `droplet-logo.png` | 768 × 325 | "Droplet Drop" on a wooden sign: the page's title | `ui.minigame.droplet.logo` |
| D3 | `droplet-branch.png` | 977 × 184 | the branch the six drops hang from | `ui.minigame.droplet.branch` |
| D4 | `droplet-drop.png` | 256 × 346 | a drop: hanging, falling, on the drops' card | `ui.minigame.droplet.drop` |
| D5 | `droplet-leaf.png` | 256 × 180 | a leaf: the pegs, seven rows of six and five | `ui.minigame.droplet.leaf` |
| D6 | `droplet-pot.png` | 384 × 389 | a clay pot with its points on its front, the 50's gilded | `ui.minigame.droplet.pot` |
| D7 | `droplet-plank.png` | 1024 × 90 | the pots' shelf | `ui.minigame.droplet.plank` |
| D8 | `bubble-droplet.png` | 512 × 726 | a drop over a pot with a sprout: Home's drip bubble | `ui.home.bubble.droplet` |
| D9 | `droplet-passage-mist.jpg` | 1080 × 1920, JPEG | the passage between two milestones: the misted glass covering the page, made from D1 with D3, D5, D6 and D7 by `tools/droplet-drop/passage_sheets.py` | `ui.minigame.droplet.passage` |
| D10 | `droplet-passage.png` | 1024 × 1444 | the passage's sheet: the wiped letters and digits, beads, the water's rim, wet lines, a light, a ring and a glint | `ui.minigame.droplet.passage`, `.writing`, `.window` |
| D11 | `droplet-passage-leaf.png` | 594 × 949 | the big wet leaf that wipes the glass: the owner's leaf stood upright, at 0.74 of its size on the page | `ui.minigame.droplet.passage.leaf` |
| J8 | `slingshot-acorn-sack.png` | 512 × 493 | a burlap sack full of acorns (the owner's picture of 2026-12-15, `tools/slingshot-skins/prepare_sack.py`): the acorns left, by the slingshot's right with their count written over the acorn on its front; the drawn pyramid of acorns stands in | `ui.minigame.acorns` |
| J7 | `twig-sling.00.png` … `twig-sling.73.png` and `twig-sling.json` | 74 × 560 × 600 (the 1120 × 1200 canvas at half size) | Twig seen from behind shooting his slingshot (the owner's video of 2026-12-16, made from the owner's still of 2026-12-15; `tools/slingshot-skins/prepare_twig_frames.py`): frame 0 at rest round the slingshot on the page's bottom, a tap playing the frames at 36 a second (the video's frames 1–6 left out), the acorn leaving at frame 40, 1.1 s after the tap, frames 67–73 back to rest | `ui.minigame.twig` |
| J9 | `slingshot-passage-target.png` | 960 × 986 | the round wooden target's boards: seven red and cream planks with studs, lit from the upper left, their thickness under them, drawn by `tools/slingshot-skins/passage_sheets.py`: the passage between two tables: the target that falls on its ropes | `ui.minigame.slingshot.passage.target` |
| J10 | `slingshot-passage-reward.png` | 712 × 712 | its middle board in a turned rim, a cream bed for the next reward, drawn by `tools/slingshot-skins/passage_sheets.py`: its middle board with the next reward (the words, icons and counts drawn by the game) | `ui.minigame.slingshot.passage.target` |
| J11 | `slingshot-passage-eye.png` | 712 × 712 | the same board's other side: the red, cream and yellow eye, drawn by `tools/slingshot-skins/passage_sheets.py`: the middle board turned over | `ui.minigame.slingshot.passage.target` |
| J12 | `slingshot-passage-pieces.png` | 900 × 1615 | the target broken: eight boards with splintered ends and the eye's two halves, broken along a jagged line off its middle, drawn by `tools/slingshot-skins/passage_sheets.py`: the boards and halves thrown aside and down | `ui.minigame.slingshot.passage.burst` |
| J13 | `slingshot-passage-bits.png` | 966 × 295 | small things: a length of rope, four tufts of tall grass, one with a daisy, two torn blades and a daisy's head, five splinters, drawn by `tools/slingshot-skins/passage_sheets.py`: the ropes, the grass the tables go down and come up behind and what they tear off it, the splinters | `ui.minigame.slingshot.passage` |
| J14 | `slingshot-passage-light.png` | 700 × 443 | soft things: a glow, the split the eye breaks along, the target's shade, a reward's ground shade, two puffs of dust, the acorn's streak, drawn by `tools/slingshot-skins/passage_sheets.py`: the lights, the shades and the dust | `ui.minigame.slingshot.passage` |

## K. Heart Week's map page (the owner's pictures of 2026-12-15)

The Heart Week page (the owner's word of 2026-12-15; plan `product/plans/liveops-plan-2027-02-07.md` §4.4), in the Decor
folder `client/Assets/Bloomlings/Art/Decor/Resources/Decor/` (names in the kit's `HeartWeekMap`; `HeartWeekLook` lays the
page out and moves the clouds and balloons). The originals stay in `tools/heartweek/source/` (source data, never APK
assets); `python3 -I tools/heartweek/prepare.py` writes the derivatives (record `tools/heartweek/assets.json` and
`client/Assets/Bloomlings/Art/Decor/SOURCE.md`, notices `client/THIRD_PARTY_NOTICES.md`). While a file is missing, a plain
sky, a drawn chest stand-in or the title in letters shows.

| # | File | Size | What | Slot |
|---|---|---|---|---|
| K1–K4 | `heartweek-map-1.jpg` … `-4.jpg` | 1080 × 2400 each, JPEG | the map's four tiles, top to bottom, one 1080 × 9600 map scrolled up from its bottom; the APK keeps them at their size (`PhoneTextureProfile`) | `ui.heartweek.map` |
| K5 | `heartweek-chest.png` | 563 × 456 | a chest on the map at each checkpoint (`Checkpoints.json` of the archive) and on the bar | `ui.heartweek.chest` |
| K6 | `heartweek-grand-chest.png` | 923 × 691 | the grand chest: the map's top and the bar's end | `ui.heartweek.grand_chest` |
| K7–K11 | `heartweek-cloud-1.png` … `-5.png` | 446–702 px wide | clouds drifting slowly across the map, both ways | `ui.heartweek.cloud` |
| K12 | `heartweek-balloon.png` | 452 × 640 | the hot-air balloon rising slowly beside the road, swaying | `ui.heartweek.balloon` |
| K13 | `heartweek-hearts.png` | 492 × 640 | the heart balloons bobbing in five places | `ui.heartweek.hearts` |
| K14 | `heartweek-logo.png` | 1200 × 348 | "Heart Week": the page's title | `ui.heartweek.logo` |
| K15 | `bubble-heartweek.png` | 583 × 512 | the winged chest: Home's Heart Week bubble | `ui.home.bubble.event` |
| K16 | `bubble-easter.png` | 424 × 466 | the hen with the painted egg: Home's Egg Trail (Easter) bubble | `ui.home.bubble.event` |
| K17 | `bubble-summer-fest.png` | 399 × 413 | the festival tent without its side cloths and ropes: Home's Summer Fest bubble | `ui.home.bubble.event` |

## L. Home's team, "My Glade" (the owner's mockup and takes of 2026-12-17)

Home's heroes and their skins (product/design/Bloomlings-home-heroes-and-animations-v3.md; the kit's `HomeTeamCatalog`,
`HomeTeamLook`; the playtest's `HomeTeamScreen`). The mockup and the takes stay in `tools/home-team/source/` (source data,
never APK assets); records in `client/Assets/Bloomlings/Art/Decor/SOURCE.md`, notices in `client/THIRD_PARTY_NOTICES.md`.
While the takes are missing Home shows the four heroes' picture (`home-heroes.png`); while a front picture is missing a badge
or card shows its colour alone.

| # | File | Size | What | Slot |
|---|---|---|---|---|
| L1–L4 | `team-sprig-bag.png`, `team-bloom-bow.png`, `team-twig-scarf.png`, `team-drop-sport.png` | 387–464 × 640 | each skin's Wardrobe V3 picture, from the front: the editor's badges and skin cards | `ui.team.wardrobe` |
| L9–L12 | `team-sprig-serenade.png`, `team-bloom-bouquet.png`, `team-twig-postman.png`, `team-drop-cupid.png` | 368–456 × 640 | the Valentine skins' Wardrobe V3 pictures (the Easter skins have none yet: their Home Pose stands in) | `ui.team.wardrobe` |
| L5 | `bubble-looks.png` | 256 × 237 | a T-shirt with a brush: Home's Looks bubble, opening "My Glade" | `ui.home.bubble.looks` |
| L7–L8 | `ui9-pill-blue.png`, `ui9-pill-red.png` | 1024 × 369 | Done's green pill turned blue (Cancel, Swap, a hero's actions) and red (Remove): `tools/home-team/pill_colours.py` | `ui.team.button` |
| L6 | `playtest/herovideo/team-<take>-NNN.webp` (19 takes) | about 290–420 × 430–520, lossy WebP 85 (alpha lossless) | the nineteen takes' frames (the seven of 2026-12-18 through `tools/home-team/preprocess.py`): each skin's Home Pose and its 01 Idle, 02 Special and 03 Joy, the heroes on Home, in the editor and on the win | `ui.home.team`, `ui.win.team` |

## M. Ladybug Match (the owner's pictures and preview of 2026-12-18)

Ladybug Match's page (catalogue game 05; plan `product/plans/minigames-playtest-02-2026-12-18.md` §3), in the Decor folder
`client/Assets/Bloomlings/Art/Decor/Resources/Decor/` (names `OwnerPictures.Ladybug*`; the kit's `LadybugMatchLook` lays the
page out, the playtest's `LadybugMatchScreen` draws it). The originals stay in `tools/ladybug-match/source/` (source data,
never APK assets); `python3 -I tools/ladybug-match/prepare_ladybug.py` writes the derivatives (record
`client/Assets/Bloomlings/Art/Decor/SOURCE.md`, notices `client/THIRD_PARTY_NOTICES.md`). While a file is missing, a drawn
purple stage, the title on the wooden sign, rounded cards, plain red curtains and coloured dots stand in.

| # | File | Size | What | Slot |
|---|---|---|---|---|
| M1 | `ladybug-background.jpg` | 1080 × 2340, JPEG | a theatre: red curtains with tassels over a purple backdrop and a lit stage edge, covering the page | `ui.minigame.ladybug.ground` |
| M2 | `ladybug-logo.png` | 768 × 310 | "Ladybug Match" with a ladybug and leaves: the page's title | `ui.minigame.ladybug.logo` |
| M3 | `ladybug-card-back.png` | 384 × 383 | a card face down: a green leaf tile | `ui.minigame.ladybug.card` |
| M4 | `ladybug-card-front.png` | 384 × 385 | a card face up: a cream tile under its picture | `ui.minigame.ladybug.card` |
| M5 | `ladybug-card-gold.png` | 384 × 385 | the golden pair's face: a gold tile under the star | `ui.minigame.ladybug.card` |
| M6 | `ladybug-leaf.png` | 384 × 405 | a leaf: the attempts' icon on the leaves' card and the bubbles' token | `ui.minigame.ladybug.leaf` |
| M7 | `ladybug-check.png` | 192 × 194 | a green check at a found pair's corner | `ui.minigame.ladybug.check` |
| M8 | `ladybug-runner.png` | 320 × 280 | the ladybug running, bobbing over the title on the closed curtains | `ui.minigame.ladybug.runner` |
| M11 | `ladybug-curtain-left.jpg`, `ladybug-curtain-right.jpg` | 542 × 2340 each, JPEG | the theatre's two curtains (the owner's curtain demo of 2026-12-18): between layouts they close over the whole page from its sides, show the next scene, its reward and a caption, and open on the next layout | `ui.minigame.ladybug.curtain` |
| M9 | `bubble-ladybug.png` | 491 × 426 | a ladybug flying before two leaf cards: Home's Ladybug bubble | `ui.home.bubble.ladybug` |
| M10 | `ladybug-item-*.png` (16) | 256 × 256 each | the cards' pictures: acorn, apple, bee, blueberries, butterfly, caterpillar, cherries, daisy, ladybug, lemon, mushroom, snail, star (the golden pair), strawberry, sunflower, tulip | `ui.minigame.ladybug.item` |

## O. Lucky Mushrooms (the owner's pictures and preview of 2026-12-18)

Lucky Mushrooms' page (catalogue game 09; plan `product/plans/minigames-playtest-02-2026-12-18.md` §3), in the Decor folder
`client/Assets/Bloomlings/Art/Decor/Resources/Decor/` (names `OwnerPictures.Lucky*`; the kit's `LuckyMushroomsLook` lays the
page out, the playtest's `LuckyMushroomsScreen` draws it). The originals stay in `tools/lucky-mushrooms/source/` (source data,
never APK assets); `python3 -I tools/lucky-mushrooms/prepare_lucky.py` writes the derivatives (record
`client/Assets/Bloomlings/Art/Decor/SOURCE.md`, notices `client/THIRD_PARTY_NOTICES.md`). While a file is missing, a drawn
teal glow, plain purple walls, the title on the wooden sign and coloured discs stand in.

| # | File | Size | What | Slot |
|---|---|---|---|---|
| O1 | `lucky-background.jpg` | 1080 × 2340, JPEG | a cave: a teal glow between purple rock walls with crystals, covering the page | `ui.minigame.lucky.ground` |
| O2 | `lucky-wall-left.jpg`, `lucky-wall-right.jpg` | 542 × 2340 each, JPEG | the two rock walls with crystals: between glades they close over the whole page from its sides, show the next glade's sign and open on it | `ui.minigame.lucky.wall` |
| O3 | `lucky-logo.png` | 768 × 256 | "Lucky Mushrooms" on a wooden sign with three toadstools: the page's title | `ui.minigame.lucky.logo` |
| O4 | `lucky-base.png`, `lucky-mushroom.png` | 384 × 170, 384 × 380 | a mushroom's mossy stone and the closed mushroom standing on it | `ui.minigame.lucky.mushroom` |
| O5 | `lucky-coins.png`, `lucky-crystals.png`, `lucky-snail.png` | 384 × 317, 320 × 378, 384 × 324 | the finds: coins with +N, crystals with their factor (×2, ×3, ×5), the snail | `ui.minigame.lucky.find` |
| O6 | `lucky-coin.png` | 192 × 192 | a coin: the saved coins' pill and the coins flying into it | `ui.minigame.lucky.saved` |
| O7 | `lucky-ticket.png` | 256 × 228 | a basket with a handle: the baskets' pill, the entry on the button and the sign, the bubbles' token | `ui.minigame.lucky.ticket` |
| O8 | `lucky-basket.png`, `lucky-plate.png` | 1024 × 248, 640 × 169 | the long basket holding the finds, and the cream plate of what it holds (also the walls' sign, as a 9-slice) | `ui.minigame.lucky.basket` |
| O9 | `lucky-twig-idle.png`, `lucky-twig-joy.png`, `lucky-twig-sad.png` | 320 × 413 | Twig's head over the basket: calm, laughing once saved, sad once lost | `ui.minigame.lucky.twig` |
| O10 | `bubble-lucky.png` | 445 × 488 | a red mushroom with a snail and two coins on a mossy stone: Home's Mushrooms bubble | `ui.home.bubble.lucky` |

## P. Rooftop Romance (the owner's scene of 2026-12-18)

Rooftop Romance's page (the Valentine's Bloom Makeover, catalogue game 23; the owner's Rooftop_Romance_Full.zip with his README
and scene.json), in the Decor folder `client/Assets/Bloomlings/Art/Decor/Resources/Decor/` (names `OwnerPictures.Rooftop*` and
the layers of the kit's `RooftopScene`; `RooftopRomanceLook` lays the page out, the playtest's `RooftopRomanceScreen` draws it).
The originals stay in `tools/rooftop-romance/source/` (source data, never APK assets; `Rooftop_Assembly.png` is his assembled
scene to check against, never a layer); `python3 -I tools/rooftop-romance/prepare_rooftop.py` writes the derivatives and
`RooftopScene.cs` (record `client/Assets/Bloomlings/Art/Decor/SOURCE.md`, notices `client/THIRD_PARTY_NOTICES.md`). A missing
picture is left out; the plum backdrop stands in for the scene.

| # | File | Size | What | Slot |
|---|---|---|---|---|
| P1 | `rooftop-day.jpg`, `rooftop-night.jpg` | 862 × 1825 each, JPEG | the terrace by day and by night (the garland, the moon and the lit windows come with the night at step 17) | `ui.minigame.rooftop.ground` |
| P2 | `rooftop-<object>.png` (17) | up to 605 × 545 | the steps' objects, each with its transparent margin, stretched to its layers' boxes: lantern, rug, piano, stool, arch, topiary, chair, table, linen, plate, glass, roses, cart, balloons, petal, candle, gift | `ui.minigame.rooftop.layer` |
| P3 | `rooftop-shadow-<object>-<r>.png` (18) | as baked | each object's contact shadow by the README's rule, drawn just under it | `ui.minigame.rooftop.shadow` |
| P4 | `bubble-rooftop.png` | 512 × 334 | the dinner for two drawn from his layers: Home's Rooftop bubble | `ui.home.bubble.rooftop` |
| P5 | `rooftop-hand.png` | 256 × 313 | the owner's pointing glove in the circle where the next piece goes | `ui.minigame.rooftop.marker` |
| P6 | `rooftop-heart.png` | 192 × 167 | the owner's glossy heart: the hearts' plaque, the price, the bubbles' token | `ui.minigame.rooftop.heart` |
| P7 | `rooftop-chest.png`, `rooftop-grand-chest.png` | 256 × 208, 320 × 307 | the owner's blue chest of a chapter and his crowned grand chest on the bar | `ui.minigame.rooftop.chest` |
| P8 | `rooftop-finale-still.jpg`, `rooftop-finale-blur.jpg` | 720 × 1525 each, JPEG | the owner's finale video's last frame (the heroes' date) and its blurred copy: the grand chest's background, the still standing in for a skipped or missing video; the video's 241 frames are `playtest/herovideo/rooftop-finale-NNN.webp` and its sound `playtest/audio/rooftop-finale.m4a` | `ui.minigame.rooftop.finale` |
| P9 | `memory-rooftop.jpg`, `memory-earthday.jpg` with `-small` and `-blur` | 988 × 1753 and 1080 × 1916; 440 × 482; 360 × 639, JPEG | the last frames of the owner's finale videos for the profile's Memory Lane (2026-12-24): the white photo card, the small photos and the open photo's background; a new makeover event brings its own three (`tools/event-memories/prepare_memories.py`) | `ui.memory.photo` |

The glove, the heart and the chests came the same day after the first look; while one is missing, a drawn glove, a drawn
heart and Heart Week's chests stand in. The title is drawn until the owner sends a logo.

## Q. Butterfly Catch (the owner's demo and pictures of 2026-12-19)

Butterfly Catch's page (catalogue game 16 B, the shaped nets; plan `product/plans/minigames-playtest-02-2026-12-18.md` §3; the
owner's Butterfly_Catch.zip with his README and shapes.json, and his brief of the flight A+), in the Decor folder
`client/Assets/Bloomlings/Art/Decor/Resources/Decor/` (names `OwnerPictures.Butterfly*`; the kit's `ButterflyCatchLook` lays the
page out, the playtest's `ButterflyCatchScreen` draws it). The originals stay in `tools/butterfly-catch/source/` and the zip
(source data, never APK assets); `python3 -I tools/butterfly-catch/prepare_butterfly.py <zip>` copies them (record
`client/Assets/Bloomlings/Art/Decor/SOURCE.md`, notices `client/THIRD_PARTY_NOTICES.md`). A missing picture is left out; the
night's two tokens stand in for the field.

| # | File | Size | What | Slot |
|---|---|---|---|---|
| Q1 | `butterfly-background.jpg` | 898 × 1751, JPEG | the night valley under the moon: the field, panned sideways between meadows | `ui.minigame.butterfly.ground` |
| Q2 | `butterfly-body.png`, `butterfly-<colour>-left.png`, `-right.png` (6 colours) | 220 × 469; 256 × 384 each | the body and each colour's two wing pairs, hinged at the body: the flight A+ narrows each wing round its hinge as it flaps | `ui.minigame.butterfly.insect` |
| Q3 | `butterfly-<colour>.png` (6) | 512 × 512 each | each colour whole, wings open: the explainer and the goal's icon | `ui.minigame.butterfly.insect` |
| Q4 | `butterfly-bee-calm.png`, `-angry.png`, `-calm-body.png`, `-angry-body.png`, `-wing.png` | 512 × 512, 451 × 410, 282 × 440 | the bee calm and cross, whole and without wings, and its wing swung round its hinge | `ui.minigame.butterfly.bee` |
| Q5 | `butterfly-net-handle.png` | 108 × 307 | the nets' handle on the tray; the nets themselves are the game's own twelve since 2026-12-19 (`ButterflyNetArt`), his ten net pictures (five nets and each on its handle) kept in `tools/butterfly-catch/source/nets/`, not shipped | `ui.minigame.butterfly.net` |
| Q6 | `butterfly-header.png`, `butterfly-back.png`, `butterfly-info.png` | 801 × 260, 184 × 186, 187 × 186 | the title's flowered plank, back and the explainer's i | `ui.minigame.butterfly.header`, `.button` |
| Q7 | `butterfly-track.png`, `butterfly-fill.png` | 720 × 70 each | the bar's groove and fill (his chests kept in `tools/butterfly-catch/source/` since 2026-12-23: the bar shows the chests the game opens) | `ui.minigame.butterfly.bar` |
| Q8 | `butterfly-pill.png`, `butterfly-stock.png`, `butterfly-tray.png` | 1193 × 197, 364 × 270, 1230 × 270 | the goal's plaque, the nets left, the tray under the nets | `ui.minigame.butterfly.pill`, `.stock`, `.tray` |
| Q9 | `bubble-butterfly.png` | 512 × 512 | two butterflies over a net: Home's Butterfly bubble | `ui.home.bubble.butterfly` |

## R. Flower Pop (the owner's pack of 2026-12-19)

Flower Pop's page (catalogue game 10; the owner's Flower_Pop.zip with his Flower_Pop.md, configs, logic.js and compose.js), in the
Decor folder `client/Assets/Bloomlings/Art/Decor/Resources/Decor/` (names `OwnerPictures.FlowerPop*`; the kit's `FlowerPopLook`
lays the page out, the playtest's `FlowerPopScreen` draws it). The originals stay in `tools/flower-pop/source/` and the zip
(source data, never APK assets); `python3 -I tools/flower-pop/prepare_flowerpop.py <his FlowerPop folder> <boards.json>` copies
them and composes the flowers (record `client/Assets/Bloomlings/Art/Decor/SOURCE.md`, notices `client/THIRD_PARTY_NOTICES.md`).
His back and info are not shipped: the game's own (i) and red round close stand in their places (his word of 2026-12-19). A
missing picture is left out; the water's two tokens stand in for the pond.

| # | File | Size | What | Slot |
|---|---|---|---|---|
| R1 | `flowerpop-pond.jpg` | 933 × 1686, JPEG | the pond under sakura with the bridge and lanterns: the page's ground | `ui.minigame.flowerpop.ground` |
| R2 | `flowerpop-flower-<letter>.png` (8) | 512 × 512 each | the eight flower types composed from his blade, slim blade, shine and core by his compose.js | `ui.minigame.flowerpop.flower` |
| R3 | `flowerpop-pad.png` | 438 × 437 | a lily pad, a cell of the pond | `ui.minigame.flowerpop.pad` |
| R4 | `flowerpop-ring.png`, `flowerpop-arrow.png` | 512 × 512, 128 × 100 | the chosen flower's ring and its rays' arrows | `ui.minigame.flowerpop.select` |
| R5 | `flowerpop-drop.png`, `flowerpop-petal.png` | 178 × 240, 238 × 208 | the water's drop; the rays', the bursts' and the wave's petals | `ui.minigame.flowerpop.drop`, `.petal` |
| R6 | `flowerpop-can.png`, `flowerpop-pill.png` | 436 × 264, 1147 × 208 | the watering can; the plaques | `ui.minigame.flowerpop.can`, `.pill` |
| R7 | `flowerpop-title.png`, `flowerpop-track.png`, `flowerpop-fill.png` | 731 × 242, 640 × 66 each | the title's plank, the bar's groove and fill | `ui.minigame.flowerpop.title`, `.bar` |
| R8 | none | | his chests are kept in `tools/flower-pop/source/` since 2026-12-23: the bar shows the chests the game opens | `ui.minigame.flowerpop.chest` |
| R9 | `flowerpop-koi-a.png`, `flowerpop-koi-b.png` | 162 × 298, 162 × 295 | the two koi under the pads | `ui.minigame.flowerpop.koi` |
| R10 | `bubble-flowerpop.png` | 512 × 512 | flowers on a pad by a can: Home's Flower Pop bubble | `ui.home.bubble.flowerpop` |

## S. Treasure Trail (the owner's pack "V5 Light" of 2026-12-19)

Treasure Trail · Pirate Adventure's page (the owner's pack with his README, brief TreasureTrail_Agent.md, configs and motion
demos), in the Decor folder `client/Assets/Bloomlings/Art/Decor/Resources/Decor/` (names `OwnerPictures.Treasure*`; the kit's
`TreasureTrailLook` lays the page out, the playtest's `TreasureTrailScreen` draws it). The originals stay in
`tools/treasure-trail/source/` and the pack (source data, never APK assets); `python3 -I tools/treasure-trail/prepare_treasure.py
<pack>` copies them (record `client/Assets/Bloomlings/Art/Decor/SOURCE.md`, notices `client/THIRD_PARTY_NOTICES.md`) and writes
the configs as the kit's `TreasureTrailConfig` and `TreasureTrailLayout`. His demo's buttons and icons are not taken: the game's
info, close, green pill, coin, boosters, check, popups, tooltip and sparkles are used. A missing picture is left out or drawn.

| # | File | Size | What | Slot |
|---|---|---|---|---|
| S1 | `treasure-sea-bay.jpg`, `-cove.jpg`, `-moon.jpg` | 887 × 1774, JPEG | each region's sea, still, cross-faded on a region's change | `ui.minigame.treasure.ground` |
| S2 | `treasure-shore.png` | 768 × 1536 | the shore over every sea, in the same transform | `ui.minigame.treasure.ground` |
| S3 | `treasure-ship.png` | 384 × 395 | the ship bobbing in Bay and Cove | `ui.minigame.treasure.ship` |
| S4 | `treasure-platform.png`, `treasure-bridge.png` | 574 × 428, 382 × 555 | the path's cells and the bridges between them | `ui.minigame.treasure.path` |
| S5 | `treasure-island-bay.png`, `-cove.png`, `-moon.png` | 1218 × 645, 1218 × 609, 1254 × 723 | each region's reward island at its chest | `ui.minigame.treasure.island` |
| S6 | `treasure-chest-<small/medium/grand>-closed.png`, `-open.png` | about 470 × 420 each | the chests by the route's position, closed and open | `ui.minigame.treasure.chest` |
| S7 | `treasure-twig-idle.png`, `-wave.png`, `-jump.png`, `-joy.png` | 569 × 577, 543 × 577, 734 × 849, 695 × 849 | Twig the pirate's four poses | `ui.minigame.treasure.twig` |
| S8 | `treasure-die.png`, `treasure-face-1.png` … `-4.png` | 471 × 484, 591 × 572 each | the dice's icon and the roll's faces | `ui.minigame.treasure.die` |
| S9 | `treasure-fog.png`, `treasure-unknown.png` | 1536 × 329, 433 × 612 | the horizon's fog, the sign of a prize not shown yet | `ui.minigame.treasure.fog`, `.prize` |
| S10 | `treasure-logo.png`, `treasure-scroll.png` | 1536 × 480, 559 × 489 | the logo (whole), the map's button | `ui.minigame.treasure.logo`, `.scroll` |
| S11 | `treasure-map-parchment.png`, `treasure-map-bay.png`, `-cove.png`, `-moon.png`, `treasure-map-marker.png`, `treasure-map-cross.png` | 907 × 1536, 966 × about 510, 381 × 372, 376 × 372 | the map: the parchment, the islands' minis, the marker, the final's cross | `ui.minigame.treasure.map` |
| S12 | `bubble-treasure.png` | 539 × 657 | Twig the pirate by an open chest: Home's Treasure bubble | `ui.home.bubble.treasure` |

## T. Bloom Rewards (the owner's sprites of 2026-12-19)

The popup of Home's progress bar (the owner's mockup "Bloom Rewards" with BloomRewards_Sprites.zip and his cream card, "Home has a
progress bar; implement its opening, like the mockup; the buttons and some things from our game; the title"), in the Decor folder
`client/Assets/Bloomlings/Art/Decor/Resources/Decor/` (names `OwnerPictures.BloomRewards*`; the kit's `BloomRewardsLook` lays it
out, the playtest's `BloomRewardsCard` draws it). The originals and the mockup stay in `tools/bloom-rewards/source/`;
`python3 -I tools/bloom-rewards/prepare_bloomrewards.py` copies them (record `client/Assets/Bloomlings/Art/Decor/SOURCE.md`,
notices `client/THIRD_PARTY_NOTICES.md`). The mockup's own title plank, (i), close, fire "×2", gift, clock and reward icons are
not taken: the game's wooden sign, blue (i), red round close, Home's bar with its end pictures, cream pill, coin heaps, boosters,
check and the album's padlock are used. A missing picture is drawn. Since the owner's word of 2026-12-22 ("in the mini-games simply
cream cards, a more neutral background; the claimed ones green, a little lighter; no sparkles, gold cards or divider but in the pass")
his cream and light green cards (`Reward_Locked.png`, `Reward_Claimed.png`) are the rows' cards here and in the mini-games' stages
popup, whose well is his green one (`Track_Green.png`) in neutral sand (`tools/bloom-pass/recolour_cards.py`); his gold card
(`Reward_Active.png`) stays in `tools/bloom-rewards/source/`, the pass' two cards made from it.

| # | File | Size | What | Slot |
|---|---|---|---|---|
| T1 | `bloomrewards-card.png` | 966 × 1452 | his cream card, stretched by its middle; every popup's card since 2026-12-22 | `ui.bloomrewards.card`, `ui.popup.frame` |
| T2 | `bloomrewards-well.jpg` | 1122 × 1402, JPEG | his green well with faint leaves, covering the well's box | `ui.bloomrewards.well` |
| T3 | `bloomrewards-chip-claimed.png`, `-active.png`, `-locked.png` | 624 × 480 each | the nodes: granted, the next (with leaves), ahead | `ui.bloomrewards.node` |
| T4 | `bloomrewards-card-cream.png`, `bloomrewards-card-claimed.png` | 1120 × 368 each | the cards: cream, light green once claimed (gold and crimson only in the pass: `bloompass-card-premium.png`, `-free.png`) | `ui.bloomrewards.row` |
| T5 | `bloomrewards-well-sand.jpg` | 1122 × 1402, JPEG | his well in neutral sand, every mini-game's stages | `ui.bloomrewards.well` |

## U. Bloom Pass (the owner's pictures of 2026-12-20)

The pass' full page opened from its Home bubble (the owner's mockup "Bloom Pass · Sweet Hearts" and his four pictures, "we need a
golden pass; through a bubble, the bubble opens the pass's full page"), in the Decor folder (names `OwnerPictures.BloomPass*`; the
kit's `BloomPassLook` lays it out, the playtest's `BloomPassScreen` draws it). The originals and the mockup stay in
`tools/bloom-pass/source/`; `python3 -I tools/bloom-pass/prepare_bloompass.py` prepares them (records in `SOURCE.md` and the
notices). The mockup's own (i), close, nodes, cards, buttons, check, padlock and reward icons are not taken: the game's blue (i),
red round close, Bloom Rewards' nodes and cards, green pill, check, the album's padlock, coin heaps, boosters, Rooftop Romance's
heart and chest and the profile's avatars are used. A missing picture is drawn.

| # | File | Size | What | Slot |
|---|---|---|---|---|
| U1 | `bloompass-header.jpg` | 1860 × 845, JPEG | Bloom as a cupid with a letter in the blossoming garden, covering the page's top | `ui.bloompass.header` |
| U2 | `bloompass-logo.png` | 1024 × 516 | "Bloom Pass" on the wooden sign with roses, "Sweet Hearts" on the ribbon | `ui.bloompass.logo` |
| U3 | `bloompass-well.jpg` | 1122 × 1402, JPEG | the deep red background with faint hearts, covering the rows' well | `ui.bloompass.well` |
| U4 | `bubble-bloompass.png` | 640 × 415 | the golden ticket with the winged heart: Home's bubble and the purchase's picture | `ui.home.bubble.bloompass` |

## V. Garden Race (the owner's pack of 2026-12-20)

The race's full page opened from its Home bubble (the owner's GardenRace_Unity_Assets.zip: his README_RU.md with the layers,
anchors and rules, Docs/Sprites.json, the demo and the preview), in the Decor folder (names `OwnerPictures.GardenRace*`; the kit's
`GardenRaceLook` lays it out in his 941 × 1672 layout, the playtest's `GardenRaceScreen` draws it). The originals, the demo and the
preview stay in `tools/garden-race/source/`; `python3 -I tools/garden-race/prepare_gardenrace.py` prepares them. As his README
says, the demo's Play, (i), × and lettering are not taken: the game's green Play, blue (i), red round close and letters are used.

| # | File | Size | What | Slot |
|---|---|---|---|---|
| V1 | `gardenrace-backdrop.jpg`, `-lanes.jpg`, `-grass.jpg` | 941 × 506, 806, 360, JPEG | the meadow, the five lanes, the grass, one under the other | `ui.gardenrace.scene` |
| V2 | `gardenrace-logo.png` | 1024 × 692 | "Garden Race" on the wooden sign | `ui.gardenrace.header` |
| V3 | `gardenrace-racer-sprig.png`, `-bloom`, `-drop`, `-twig`, `-berry`, `-blueberry` | 448 × 448 each | a hero riding a snail, standing 6 px over the bottom | `ui.gardenrace.racer` |
| V4 | `gardenrace-chest-gold.png`, `-silver`, `-bronze` | 656 × 506 each | the prizes of places 1 to 3 | `ui.gardenrace.chest` |
| V5 | `gardenrace-player.png`, `-you.png`, `-snail.png` | 532 × 300, 473 × 420 | the name plaques and the snail | `ui.gardenrace.row` |
| V6 | `gardenrace-place1.png` to `-place3.png` | 328 × 328 | the medals | `ui.gardenrace.medal` |
| V7 | `gardenrace-streak-done.png`, `-current`, `-next`; `-footer.png`, `-fire.png` | 844 × 392; 1230 × 512 | the win streak's slots, the footer | `ui.gardenrace.streak`, `.footer` |
| V8 | `gardenrace-goal.png`, `-timer.png`, `-tooltip.png`, `-pointer.png`, `-dust.png` | as sent | the goal plaque, the timer pill, the tooltip, the pointer, the dust | their slots |
| V9 | `bubble-gardenrace.png` | 638 × 640 | his Home icon: Home's bubble | `ui.home.bubble.gardenrace` |

## W. Lives (the owner's hearts of 2026-12-20)

The player's lives (the owner's word of 2026-12-20: five, each coming back in 25 minutes, one lost when the player leaves a round in
its middle himself), in the Decor folder (names `OwnerPictures.LifeHeart`, `LifeHeartBroken`; drawn by the playtest's `LivesUi`). The
originals stay in `tools/lives/source/`; `python3 -I tools/lives/prepare_lives.py` cleans them.

| # | File | Size | What | Slot |
|---|---|---|---|---|
| W1 | `life-heart.png` | 512 × 440 | the red heart over the lives pill's left end, the count on it | `ui.lives.heart` |
| W2 | `life-heart-broken.png` | 512 × 434 | the broken heart: a life lost (falling on Home with "−1") and the Out of lives card | `ui.lives.heart` |

## E. Optional painted UI (only if the code-drawn versions should be replaced)

All of these are drawn in code today (contracts/look.md) and need no picture: the wooden sign plank (9-slice,
512 × 128), the dark wooden pod frame (9-slice, 256 × 256), a stone block (128 × 64). (The eight variant icons and the
lotus came as G9–G24 and `currency-lotus.png`, above.)

## F. What the owner sends, in priority order

1. The four booster icons (D1–D4) and the leaves (D5–D7).
2. The Home garden without the heroes (B1) and the gameplay garden (B2; B3–B5 for the other themes).
3. The 3D heroes: idle (A1–A4), celebrating (A7) and the group (A6); any size with the 8:9 and 5:3 proportions.
4. The logo (C1).
5. Optionally: the win garden (B8), the Wardrobe garden (B7), the faceless heroes (A5). (The splash picture B6 is no
   longer shown since FR-039.)
Files may be sent in the chat; the session places, resizes and records them (source record, notices, `adopt`).

Delivered by 2026-10-02: D1–D7; B1 (as the layered Home), B2–B5, B7 and B8; A1–A4, A6 and A7 (cut from the owner's
character sheet) and the animated heroes (A10); C1; G9–G24 and the lotus. On 2026-10-04: the calm backgrounds (B1's
garden, B2–B5, B7, B8) and the bottom menu's icons D9–D13. What is still open is in H.

On 2026-10-08 the owner restyled what the session had sent them (record `tools/artgen/models/owner-pictures.md`):
B2–B5, B7 and B8, Home's front stones (B1's `home-fountain-front.png`), the eight detailed
variant icons, the eight field icons, the leaves D5–D7, the booster icons D1–D4 and the currency lotus, each in its
file's place. Home's fountain is the owner's new one of the same day, sent in the chat as three pictures on one
1448 × 1086 canvas (the basin with a pedestal and no lotus, the lotus, the front bushes; it replaced the original back
and lotus the owner had kept first, and the restyled front stones): the basin as `home-fountain-back.png`, the lotus at
0.72 on the pedestal as `home-lotus.png`, the bushes at 0.82 in the corners as `home-fountain-front.png` (the owner's
choice "C"); the shadow stays. Home's
garden (`home.jpg`) is the owner's new picture of the same day, already blurred (no blur pass since). The archive's two extra decorations (`extra-floral-vine.png`, `extra-flower-cluster.png`) have no
slot yet and are not in the game.

## H. Still awaited from the owner, and open questions (2026-10-03)

1. ~~The Meshy plan of the four models~~: answered on 2026-10-03, a personal Meshy licence, so the models are the
   owner's and need no attribution (`tools/heroanim/SOURCE.md`).
2. G1–G8: the eight variant characters (walkers, the Bloomlings sheet); `tools/artgen` draws them until then.
3. A5: the faceless still heroes; `tools/artgen` draws the blanks until then.
4. Later: the mechanics' board objects (the expansion variants' icons came on 2026-10-10, G25–G32).
5. Optional: the tagline (C2), modelled outfits (A8), tab heads (A9). (The splash picture B6 is no longer shown since
   FR-039.)
6. Optional, for the animated heroes:
   - faceless clips (the same idle and reaction without eyes and mouth), so a worn expression can draw the face
     instead of sitting on a badge beside it;
   - more reaction clips, for example a celebration for the win (Bloom's and Drop's files already carry a happy jump
     and a joyful dance, Drop's also a victory; unused for now);
   - a blink: the idle guide (`3.webp`) shows one, but the models' rig has no face bones, so the clips do not blink.
7. **The updated reference (`4.webp`) differs from what is built in four places**; the owner decided on 2026-10-03
   not to build them (they stay as built):
   - the win's reward: one chip per variant of the level (its candy tile and "+30" each) instead of the one "+N"
     Petals pill; it would change what the reward shows (spec 001 economy), not only its look;
   - the jam card: an acorn character (Twig) peeks over the card's top edge;
   - the Wardrobe: four outfit cards in a row, "Default", "Flower Hat", "Explorer" and "Sunny Scarf" (ours are three a
     page from the cosmetics catalog, which has no scarf);
   - the jam card's Bloom Burst button is purple (ours is blue, `button.blue`, as in `reference.jpg`).

   Its logo's tagline also reads "Small friends. Brighter gardens." (C2 and the idle guide say "Big gardens"); no
   build draws the tagline yet.
