# Temporary playtest client (Android, no Unity)

A small .NET for Android app that plays the real levels on the shared deterministic core (`core/src/Bloomlings.Core`,
`core/src/Bloomlings.Content`). It exists so a playable APK can be built on a stock GitHub runner with **no secrets**:
the .NET Android workload and the runner's Android SDK are free, while the Unity client (`client/`) needs a Unity
licence. The Unity client stays the product client (doc 15). This one is for playtesting the rules and levels until
the Unity build runs.

The same sources build two APKs, which install side by side:

| APK | Project | For |
|---|---|---|
| **Bloomlings Playtest** (`com.bloomlings.playtest`) | `playtest/android` + `playtest/design` | the game as a player meets it, in the look of the UX design board (spec 002): splash, Home, progression and unlocks, Petals and booster charges, milestones, Daily Reward, Collection, Store, demos, animations |
| **Bloomlings Tester** (`com.bloomlings.playtest.tester`) | `playtest/tester` (`PLAYTEST_TESTER`) | quick level testing in the first playtest's minimal look (`TesterView`): levels open straight away, ◀ ▶ move between them, every booster is free, a tap shows its result at once, no Home, progression, economy or demos |

Both APKs need **Android 10 (API 29)** or later since 2026-12-14 (`SupportedOSPlatformVersion` in `Playtest.Shared.props`,
the owner's word): hardware canvases draw `Canvas.drawVertices` from it, which Slingshot+'s skins (the owner's pictures on
the jars, `IPainter.Triangles`) draw with.

Signing: `android-apk.yml` signs both APKs with one fixed playtest key (alias `bloomlings-playtest`) from the repository
secrets `PLAYTEST_KEYSTORE_BASE64` (the PKCS12 keystore in base64) and `PLAYTEST_KEYSTORE_PASSWORD`, so every new build
installs over the previous one as an update and the save stays. The key is never committed (the repository is public);
the owner keeps a copy. Each run prints the signing certificate's SHA-256 in the build step. Without the secrets the
build signs with a fresh debug key and warns: that APK installs only after the old one is removed. The key is for the
playtest APKs only, never for the store client.

The tester also carries three complete development-only large-board fixtures: L5001 (24×24 flower), L5002
(30×32 balloons, with stone), L5003 (36×36 butterfly). Each has its picture, a generated and solver-checked definition,
and a validation record. Use the `24`, `30×32` and `36` shortcuts in its top bar. The desktop preview includes them too;
Unity can open them through `Tools/Bloomlings/Play Dev Level/Mosaic prototype ...`. These test assets do not enter the
production catalog. The runtime, importer, schemas and generator now support boards up to **36×36**. Dense boards keep
the gameplay tile style in the win and Collection. Sources and local reproduction: `content/pictures/dev/README.md`.

Three more dev fixtures reuse those pictures: L5004 (counted stacks on 24×24), L5005 (3×3 gate on 36×36) and L5006
(3×3 Fountain on 36×36). The tester has `×9` and `Gate` shortcuts; use Next from L5005 for L5006. Preview frames
96–99 and Unity’s Play Dev Level menu include them. The ordinary client still packages only the 2500 production levels.

`PlaytestFlavor` holds the difference, and `MainActivity` picks `Droid.DesignView` or `TesterView`.
`playtest/Playtest.Shared.props` holds everything the two share. The tester compiles only `playtest/android/*.cs`; the
full playtest also compiles the designed screens of `playtest/design/` and the host of `playtest/android/Design/`.

## What the full playtest has

- The round levels only (spec 006 FR-060): the published round content of `content/game/rounds/published/`
  (`rounds publish`: `manifest.json`, `levels/*.jsonl.gz`, `pictures/*.jsonl.gz`), packed by `Catalog.props` under the
  APKs' `rounds/` assets and read through `PlaytestContent.LoadRounds` (`RoundContentSet`: the manifest at start, each
  pack on first use, checked against its SHA-256). The build stops with a clear error while that folder has no
  manifest. Before the first publish, make a local set from the export with
  `dotnet run --project playtest/check -- --publish-dev content/work/rounds-published` and build with
  `-p:RoundContentDir=<its full path>/` (never commit it). After the last round level Play shows "new levels soon";
  no old level follows, and the Daily Challenge stays off. The legacy catalog, curated levels and Daily pool are no
  longer packed (`LegacyCatalog.props` keeps the preview's copy for its design board frames). Until the level screen
  plays the round rules (T026) a round level shows still (`RoundLevelPlaceholder`), and the tester shows its board,
  columns and summary. Settings' dev row and the tester's level button jump the progress to any level (past the last
  round level too, for the meta of L40 and L50). `dotnet run --project playtest/preview -- --rounds` renders these
  screens from a published set.

  The round packs and every picture are the APKs' assets (`AndroidAsset`, read through `PlaytestFiles`
  and `AndroidAssetFiles`), not embedded resources: an APK carries its assemblies once for each processor it runs on
  (arm64, arm, x64), so the 57 MB of pictures were in it three times (the full playtest was 182 MB). The preview and the
  check still read them from their own embedded resources (`EmbeddedFiles`).

  In the preview's legacy frames, past the bundled launch range the playtest repeats its levels, and a level whose data
  stores the icons look (a big board, over 288 cells) draws no next-layer chip (FR-036 as amended).
  A pod tap goes in only when a slot shows no pod on screen (spec 001 FR-014 as amended on 2026-10-05).
- The design board's screens (spec 002, `specs/002-ux-design-board/`), drawn without art assets by the engine-free
  screens of `playtest/design/` through `IPainter` (`AndroidPainter` on the phone):
  - a splash (frame 1), one of the four loading screens (the owner's word of 2026-12-23): Sprig, Bloom, Drop or Twig in a
    pose on calm hills, "Loading" with three hopping dots, the logo and a bar, fading out on Level 1 on the very first
    launch and on Home later; the next hero shows on Play and on the way Home after a win (`--loading-motion` writes
    their video frames);
  - Home's bubbles each make a small gesture of their own in turn (the owner's word of 2026-12-23, `contracts/look.md` §6.29; the
    kit's `BubbleIdle`, `design/BubbleIdles.cs`; `--bubbles-motion` writes the video frames of all of them side by side and of
    Home, about four minutes; `board` or `home` after it only one of them, so they can run side by side);
  - the profile's two plaques, the achievements' own page and Memory Lane with the finished events' photos (the owner's word of
    2026-12-24, `contracts/look.md` §6.30; the kit's `MemoryLaneLook`, `design/MemoryLane.cs`, `design/MemoryLaneHost.cs`): after an
    event's Collect its picture flies into the avatar and the guide leads to it once; `--memory-motion` writes the whole way's video
    frames (`BLOOMLINGS_FRAME_FROM` / `_UNTIL` / `_EVERY` share the work between processes);
  - every card of the mini-games' stages popup, of Bloom Rewards and of the Bloom Pass gives under the finger and opens a tooltip, a chest stands on its
    card as a chest with what it holds on its tooltip, and a tap on a chest on a mini-game's bar opens the same (the owner's word of
    2026-12-25, `contracts/look.md` §6.31; the kit's `RewardTipLook`, `design/RewardTips.cs`; `--stages-motion [garden|butterfly|pass]`
    writes the video frames);
  - a reward claimed on the Bloom Pass comes in large over the darkened page, waits for "Tap to claim" and flies into the coins' pill, the avatar or "Level N"; a gift opens as a chest
    (the owner's word of 2026-12-28, `contracts/look.md` §6.34; the kit's `RewardShowLook`, `design/RewardShowView.cs`, for any page with a Claim; frames 804-809): `--claim-motion <dir>
    [coins|booster|gift|avatar]` films it at the true speed; `--claim-loading` plays it alone on a slow phone, with the pass' opening (`RewardShowLoadingCheck` on every preview run); `--pass-motion [two]` films that opening over one
    tier or two (into `out/pass-motion`);
  - every page's (i) is the same "How to play?" of three or four pictures and arrows, tied to nothing on the page (the owner's word of 2026-12-28, §6.35; the kit's `ExplainerLook`,
    `design/Explainers.cs`, all of them in `design/HowToPlay.cs`): `--explainer-motion` writes Slingshot+'s video frames, `--how-to` holds every page's to every screen (`HowToCheck`, also on every run);
  - Drop's well on a round level (spec 006 FR-073; the owner's look B1 of 2026-12-27; the kit's `WellLook`, `design/KitWell.cs`; frames 299-307 on dev levels;
    the wave L351-L400 has the first): `--well-motion <dir>` films it from its first Bloomlings to the way through its place, at the true
    speed; `--well-loading` plays it alone on a slow phone (`WellLoadingCheck` on every preview run);
  - Bloom's seed on a round level (spec 006 FR-074; the owner's look A of 2026-12-28; the kit's `SeedLook`, `design/KitSeed.cs`; frames 920-929 on dev levels until
    the wave L451-L500 is built): `--seed-motion <dir>` films it from its pod's tap to the new pod's first tap, at the true speed; `--seed-loading` plays it
    alone on a slow phone (`SeedLoadingCheck` on every preview run);
  - Summer Bingo, Summer Fest's page (the owner's word of 2026-12-26, `contracts/look.md` §6.33; frames 900-918; `BingoScreen`, `BingoSession`, pictures and cards by `tools/summer-bingo`):
    `--summer-bingo-motion <dir> 1` films a picture chosen, its level, the win coming back with two lines, the other cards and a full card's chest, `2` the last picture and the grand prize, `3` "Pick for me!", at the
    true speed; `--bingo-loading` plays it alone on a slow phone (`BingoLoadingCheck` on every preview run).
  - The two challenge pages, Lucky Catch and Movie Night (the owner's word of 2026-12-29, `contracts/look.md` §6.37; frames 930-948): `design/ChallengeSession.cs` (the saves
    `lucky-catch.txt`, `movie-night.txt` and what counts for them), `design/ChallengePages.cs`, `LuckyCatchScreen.cs`, `MovieNightScreen.cs`. `--challenge-motion <dir> lucky` (or `movie`) films
    one at its true speed; `--challenge-loading` plays both alone on a slow phone (`ChallengeLoadingCheck` on every preview run).
  - Egg Trail, Easter's map page (the owner's word of 2026-12-25, `contracts/look.md` §6.32; the shared trail page of Heart Week, frames 880-895 and 897, a tap on the eggs of its bar;
    `--egg-trail-motion <dir> 1` films the way down the map and five wins, `2` the golden egg, at the true speed through `Film.cs`; pictures by
    `tools/egg-trail`; a new event of the kind: the skill `bloomlings-trail-event`);
  - the trail events' shared page (Heart Week, frames 470-479 and 896, a tap on the chests of its bar, and Egg Trail; `design/TrailEvent.cs`, `TrailSession.cs`, `TrailScreen.cs`): the wins, what
    the page has shown and a waiting grand stop are kept in the data folder (`heart-week.txt`, `egg-trail.txt`, through the kit's `EventFile`), each
    stop paid once through the save's ledger the moment it is reached; a new profile starts fresh, "Start over (test)" pays no stop again.
    Every level won in an event (the bingo's too) pays a main level's coins for its class on the win's button, once a level
    (`EventRewards.CreditLevel`, `IEventPage.Pay`; the owner's word of 2026-12-27; again after a start over, so that it can be tested; frame 316);
    `--trail-loading` plays every trail event on a slow phone (`TrailLoadingCheck`, also on every run): the page waits once, when it opens;
    also a new launch's page on a grand stop still to open; `TrailEventsCheck` holds each event's texts, launch and file its own;
  - Home in the reference layout (spec 005 FR-024, `contracts/look.md` §6.4) in its early look (frame 2) and, once the
    features unlock, the progressed look (frame 3): the header row on top (the owner's request of 2026-10-04: Settings
    at the left, the large Petals pill centered with the Play button's leaves and flower on its corners, the profile
    avatar at the right with the chosen avatar picture, whose tap opens the profile page), the wooden logo, the owner's
    layered Home with the four animated heroes on its fountain (spec 005 FR-028: each idles, they take turns to react,
    a tap on one makes it react, petals drift over them; without the owner's pictures the drawn stand-in's four still
    heroes around the lotus fountain), each in its outfit once the Wardrobe is open, the owner's two animated promo
    scenes under the logo (spec 005 FR-032: No Ads at the left from level 1, whose tap opens the Remove Ads card at every
    level; the Daily Reward at the right from its unlock, whose tap opens its card, with a "!" over its corner while a
    step waits and the card was not opened today, spec 005 FR-050; each idles and in turn plays its attention sequence
    while it calls; a wooden sign with the label while their pictures are missing), the level plaque,
    the big Play, "N levels to reward" and the Daily Challenge's cream round side button under the Daily Reward's scene;
  - the owner's wooden bottom menu (spec 005 FR-030, §6.7) on Home and the four pages: the Shop, the Wardrobe, Home, the
    Leaderboard and the Collection, always all five (the owner's request of 2026-10-04), a locked one with a padlock
    badge on its icon, the screen's own place raised in the round medallion; a tap goes straight to the Store page, the
    Wardrobe, Home, the Leaderboard page or the Collection page (every place a page, the owner's request of the same
    day: "All the menu's places must be a separate page. Not popups."), and a locked place's page says "Available from
    level N" (the roadmap's level) instead of its content (it replaced Home's Store, Wardrobe and Collection side buttons
    and the rank pill);
  - the Wardrobe (frame 27, spec 005 FR-025, §6.5), opened from the bottom menu: the header on one line (back, the "Wardrobe"
    banner, the Petals pill), the hero on its pedestal between ‹ › family
    arrows, the name card, the family tabs and outfit cards three to a page (owned items to wear, items for sale to buy
    with Petals, and the ones earned later with a padlock), through the client's `WardrobeService`;
  - the Store page (frames 17 and 26, spec 005 FR-029, §6.6), opened from the bottom menu's Shop and the Petals "+" of
    Home or the Wardrobe: the Wardrobe's header ("Store"), then on a parchment panel the Shop / Cosmetics tabs, the
    Shop's rows (boosters for Petals; the real-money rows unavailable) and the cosmetics' outfit cards; its back (and the
    system back, which also closes the other pages) returns to where it was opened;
  - the Leaderboard page (frames 5 and 31, §6.8) and the Collection page (frames 6 and 20, §6.9), opened from the bottom
    menu on the Store page's frame (the Wardrobe's garden, the header with their banner and the Petals pill, the
    parchment panel): the Leaderboard in its offline form (placeholder top ranks with medals, the gap, "You" with the
    highest completed level, the offline line and Refresh); the Collection's count and framed pictures newest first,
    three to a row, a page at a time between the page arrows, and a picture's detail on the page; back and the system
    back return to Home (from a picture's detail, to the grid first);
  - the level (frames 7–9) in the reference's layout (spec 005 FR-020, FR-021): the cream Pause, the wooden level sign
    with ivy and the HARD or SUPER HARD badge, the cream ▶▶▶ fast-forward pill (lit while on, 3×), the board of candy tiles wide in its stone border on
    the lawn (the Garden Entries have no arch: the Bloomlings set off from the border), and one parchment tray to the
    bottom of the screen with the Waiting Slots,
    the four booster boxes and a column of pods per Source stack, one after another and never on each other (the
    owner's gameplay rule of 2026-10-03): the exposed pod on top, bright and the only one taking taps, and the next
    ones muted under it, three rows or four from 19.5:9, "+N" on the last shown pod; the pods slide up a row when the
    exposed one leaves and down when Return puts one back. Frames 12–14 show the pod, slot and booster states;
  - cards: pause and Settings (frame 11), the jam card centered on the screen (frame 10), the win card (frame 15) and the milestone
    card (frame 16) with the level's animated hero (its reaction as it appears, then its idle), the Daily Reward
    (frame 4: the day's five steps, claimed in order, the ad steps through the ads' stand-in as the playtest has no ads;
    spec 001 FR-055 as amended, spec 005 FR-050) and the Remove Ads card (spec 005 FR-033, preview frame 32: the No Ads scene idling, what it does, the
    purchase unavailable offline and Restore Purchases, which says so); the system back closes the top card as its ✕.

  The design kit (tokens, shapes, garden backdrop, layouts, asset slots) is the Unity client's engine-free
  `client/Assets/Bloomlings/UI/Design/`, linked. Everything is drawn in the reference look of spec 005
  (`specs/005-reference-look/`, recipes in `contracts/look.md`) on the spec 003 Garden kit: sentence-case labels in
  Nunito (embedded from `client/Assets/Bloomlings/UI/Fonts/Resources/`, SIL OFL); every button raised on a wooden plate
  (glossy green main buttons, cream secondaries, icon buttons with raised glyphs; FR-044, FR-045); laminate wooden
  signs; popups in a wooden frame round a cream panel with raised rows and the title on a sign (FR-045); the board as
  compact color-only mosaic tiles in a stone border on a lawn; wooden pods keep the owner's detailed icon over the middle, a small
  outlined count at the bottom right corner) and cream Waiting Slots (the tile, the count below it); cream booster tiles with green count
  badges; Petals as a pink lotus.
  Material pictures (planks, frames, stones, pedestal, candy tiles) come from the kit's `UiRaster` through
  `IPainter.Picture`, cached by key and size (64 MiB of bitmaps; a big picture's rows render on several cores), and the
  full playtest keeps them on disk between launches of the same APK (`PictureStore`, the cache folder's `pictures/`), so a
  screen seen before opens without making them again. The painter also makes pictures ahead (`IPictureWarmer`): the
  splash draws the first screen (Home, or Level 1 on a first launch) for its pictures only and its ring fills as a worker
  makes them, and an idle Home warms the level Play starts, Settings, the profile and the Store page one after another
  (a level its Pause card), so they open without making anything (the harness's `--perf-warm`: Settings 132 → 1 ms,
  the Store page 373 → 0.4 ms, a level 270 → 13 ms on a first launch). A frame slower than 34 ms is logged with what its
  pictures cost (`adb logcat -s Bloomlings`). `BoardLayout` places the board. The Bloomlings are the generated character
  art of spec 004 (`specs/004-character-art/`), carried from
  `client/Assets/Bloomlings/Art/Characters/Resources/Characters/`: 2D characters whose shape is the variant symbol, as
  walkers and on the Bloomlings sheet; 3D heroes on the splash, Home, the win and milestone cards and the leaderboard
  row. The owner's pictures (`specs/005-reference-look/pictures.md`) are carried from `Art/Backgrounds/`, `Art/Brand/`,
  `Art/Icons/` and `Art/Decor/` when they exist, and replace the drawn backdrop, wordmark, booster icons or leaves
  (mirrored with `IPainter.PushSquash(-1, 1, …)`). The owner's animated heroes (spec 005 FR-028, made by
  `tools/heroanim`) are carried from `Art/Heroes/Resources/HeroMotion/` under `heromotion/`: both painters decode a
  frame when it is first drawn and keep the frames in a cache bounded by bytes (the least recently drawn dropped first),
  never all 576; the layered Home's pictures (`home.jpg`, `home-*.png`) come with the backgrounds. The level tester
  keeps the system font and its minimal look. There are no ads or real-money purchases here, so those buttons show as
  unavailable, and the jam rescue is granted without an ad. A small dev row in the Settings card (from Home or a level's
  pause; "dev L<n>", then −1, +1, +10, Reset; it lay at Home's bottom before the bottom menu) moves the progression for
  testing; used from a level it returns Home.
- Progression and economy are the Unity client's own engine-free services, linked from `client/` (never copied):
  the save file, the unlock roadmap (boosters open at L3, L4, L6 and L9 with a free charge; mechanics, Hard and Super
  Hard as in the spec), Petals for wins, booster charges bought with Petals, level drops, milestone rewards, the Daily
  Reward, the Collection and the Wardrobe's cosmetics for sale.
- Animation: the rules resolve a tap at once in the core; `LevelAnimator` then plays the events round by round, like
  the Unity client's timeline: a pod flies from the tray to its slot, Bloomlings walk from the Garden Entry to their
  tiles, each tile shrinks away when its Bloomling arrives, slot counts drop, a finished pod leaves, locks stay until
  their key's wave, and the win or jam card waits for the last wave. Fast forward (3×) and backlog compression change only the
  pace. A harness replays every golden case and every showcase solution, with pauses and with rapid taps, and checks
  that the settled screen equals the rules state.
- Demos once each, with the Unity client's texts (`Strings_en.csv`, embedded): the Level 1 tap hint, each booster at
  its unlock, each mechanic the first time a level uses it, a new variant, and "Match the exact symbol".

The profile page (spec 005 FR-037, preview frames 39–41) opens from Home's avatar: the player's card (avatar, name,
ID, joining month, level), three stats and placeholder achievements; its "Edit profile" card picks one of the owner's
14 avatars (four free, ten bought once with Petals at 300 / 600 / 1200), the frame and badge (once the Wardrobe is open)
and the name, asked with Android's text dialog.

The Daily Challenge is not in the playtest (its Home button says so), nor is the Wardrobe's profile tab (the Store
still sells frames and badges in its cosmetics tab, frame 26, and the profile's edit card shows them); sign-in, cloud
save, ads and analytics live in the Unity client.

## Preview without a phone

`dotnet run --project playtest/preview` renders the full playtest's screens with SkiaSharp. It writes one PNG per
design board frame (1–17) plus extras 18–32 (themes, Settings, a Collection picture, a demo, boosters in use, the
Bloomlings sheet, 25 the reference-look kit sheet, 26 the Store page's cosmetics in the Wardrobe look, opened from the
Wardrobe's Petals "+", 27 the Wardrobe, reached by taps that the frames check (5 opens the Leaderboard page from the
menu and checks its back, the system back, the menu from page to page and its Shop; 6 opens the Collection page with
87 pictures and checks its page arrows, a picture's detail and back to the grid, then to Home; 17 opens the Store page
from Home's Petals "+" and the bottom menu's Shop and checks its back and the menu's Home; 20 taps a picture for its
detail; 27 walks the menu's Wardrobe, Shop, Leaderboard and Collection), 28 Home's animated heroes in outfits, which
also checks a tap on a hero and on Play, and the bottom menu's locked places: 29 the locked Store page at Level 5, 30
the locked Wardrobe at Level 15 (its Shop and Petals "+" open the Store page, whose back returns there) and 31 the
locked Leaderboard page on a new profile (after the locked Collection page's check), each checking what the notice
says, and 32 the Remove Ads card opened from Home's No Ads scene at Level 15, which checks its Restore and the system
back; frames 2 and 3 also check which promo scenes show and the Daily scene's "!", and frame 4 its tap, the "!" gone
once the card opened, and the steps' order and Petals)
at 16:9,
19.5:9 and 21:9 into `playtest/preview/out/`, and a contact sheet `board-sheet.png` to compare with the board. A
fixture plays many frames to reach its moment (a level solved to its win runs thousands); each frame is only recorded
(`SKPictureRecorder`) and the last one drawn onto the surface when its PNG is written, so a level's win takes seconds. It fails
when a drawn shape or slot is not registered, a touch target is too small or overlaps another, or text leaves the
safe area. It also checks that every animated hero frame is embedded and decodes to its size in the kit, and prints
how many frames it decoded. `-- --inventory` only writes `specs/002-ux-design-board/asset-inventory.md` (at once, no screen drawn) from the asset
slot registry.
`-- --check` draws and checks every frame without writing a picture, `--shard i/n` every n-th frame from the i-th (the
checks after the frames are shard 0's), `--slots <file>` and then `--coverage <files>` the slot check over all shards:
`node tools/checks/run.mjs` runs them side by side. `--quick` leaves out the loading and picture checks after the frames,
for looking at one screen (`-c Release -- --frames 751 --quick --shape 19.5x9`), and `--times <file>` writes what each took.
`-- --before <sheet.png>` also writes `before-after.jpg`, that older sheet above the new one (the spec 003 review).
`-- --sounds` only writes every synthesized clip (the cues and the clearing sounds, spec 005 FR-042) as a WAV file and
`schedule.json`, what a pod of eight tiles plays in each clearing style at 1× and 3×, to `playtest/preview/out/sounds/`.
`-c Release -- --perf` only runs the frame-time harness (`Perf.cs`): a journey through the screens at 60 frames a second
(Home, its cards, the Store's tabs, the pages, a level played to its win, the iris, a big board, a jam) with the APK's
picture cache and sizes, which prints per screen its slowest frame, the pictures made and their milliseconds, cache drops,
draws and allocations, and the heaviest pictures (`--csv <file>` every frame, `--perf-store <dir>` keeps the pictures as
the APK does between launches: run it twice to see a later launch, `--perf-warm` warms pictures ahead as the APK does,
`--perf-serial` one thread). Run it with
`DOTNET_TieredCompilation=0`, as the APK's Mono compiles each method optimized at once. The normal run also checks that
the kit's animations draw the pictures of their first frame and that the picture store gives back what it kept.

For a quick desktop comparison of the three oversized boards, run
`dotnet run --project playtest/preview -- --frames 50,51,52 --shape 19.5x9`.

`-- --garden-dig <out dir> gem|plain|crowd` films Sprig's Garden's digging (`playtest/preview/GardenDigFilm.cs`): a bed with a gem, an empty
one or five quick taps, the beds at the phone's own pixels at 60 frames a second (`<part>/NNNN.png`), and the first dig every 1/30 s close
up (`<part>.png`); a part a run, so the three may run at once.

`-- --chest-film <out dir> [all|wait|open|<times>] [<rewards>] [garden|slingshot|nectar|droplet|ladybug|butterfly|flowerpop]` films a mini-game's last chest
(`playtest/preview/ChestFilm.cs`) from the last stage's end to "Play again" at 60 frames a second and half size (`NNNN.png`): `wait` only up to
the tap, `open` only after it (each a minute or two); with times (`0.64,1.16,tap+0.9`) only those moments at the phone's own pixels; with a
number of rewards (1–5) a list of every kind instead of the game's own. `-- --chest-quick <out.png>` draws the quick opening without a
tap, the three chests at a dozen moments; `-- --chest-passage <out> butterfly|flowerpop` a stage's chest opening by itself inside the
passage of Butterfly Catch or Flower Pop, ten moments on one picture (`<out>.png`) or the whole passage as frames (a folder);
`-- --chest-ahead <game>` whether a game's last chest asks for a picture not made before its show, which would hold a phone's frame
(exit code 1).

`-- --shop-animations <out dir> [end]` films five seconds of the Shop's Animations tab from its top, or its list's end: every clearing style's
live preview with the level's smooth cubes and classic walkers, 30 frames a second at half size (`ShopAnimationsFilm.cs`).

`-- --garden-passage <out dir> [garden [rewards]]` films the passage out of one of Sprig's gardens (1 to 5, the first when none is named) into the next
(`playtest/preview/GardenPassageFilm.cs`): from the last gem's landing on "Find:" until everything rests, 60 frames a second at half size
(`NNNN.png`, frame n at n / 60 s), and how long the page took to draw, frame by frame, how many screens of pictures it laid over each other, and
how much of the page the slide covers and the trench opens (neither may ever stand still); about a minute and a half. With a number of
rewards (1 to 5) every garden gives that many made-up ones; `--shape 16x9`, `21x9` or `4x3` films another screen.

`-- --nectar-passage <out dir> [recipe [rewards]]` films the passage out of one of Bloom's Nectar's recipes (1 to 5, the first when none is named) into
the next (`playtest/preview/NectarPassageFilm.cs`): from the last place showing green until everything rests, 60 frames a second at half size
(`NNNN.png`, frame n at n / 60 s), and how long the page took to draw, frame by frame; about a minute. With a number of rewards (1 to 5)
every recipe gives that many made-up ones.

`-- --droplet-passage <out dir> [milestone [rewards]]` films the passage out of one of Droplet Drop's milestones (1 to 5, the first when none is
named) into the next (`playtest/preview/DropletPassageFrames.cs`): from the count reaching the milestone until everything rests, 60 frames a second
at half size (`NNNN.png`, frame n at n / 60 s), and how long the page took to draw; about a minute and a quarter. With a number of rewards (1 to 5) every
milestone gives that many made-up ones.

Slingshot+'s things have review tools of their own (`playtest/preview/SlingshotReview.cs`, `SlingshotPhysicsTiming.cs`):
`--slingshot-lineup <out.png> [Kind,Kind]` every kind large and at the game's size in seven turns, with each form's numbers;
`--slingshot-check <samples|game> <out dir> [Kind,Kind]` each form in hundreds of turns against a true depth picture: what
is drawn in a wrong order, whether the page shows through it or a turn looks into an open surface, how much its picture jumps
between two frames nearly alike, with the turns to look at (`<Kind>-turns.png`, `-order.png`, `-jumps.png`;
a kind may name its look, its damage and its span, `Crate:2:1`, or be the `Acorn`);
`--slingshot-looks <out.png> [Kind,Kind]` every look of the yard's kinds (`playtest/design/SlingshotFormsYard.cs`), whole and
struck; `--slingshot-pack <out.png>` two packed tables of them, large, at the game's size and on the page (`-page1.png`,
`-page2.png`);
`--slingshot-breaks <out.png> [Kind:look[:shut],..]` how things break, eight moments each, at twice the game's size and at it
(`-game.png`; with no kinds named the crates, the keg, the birdhouse, the plank and the brick);
`--slingshot-tables <dir> draft` the building set's eight draft tables (`PhysicsSetTables`), two of them on two tables;
`--slingshot-film draft-3 …`, `--slingshot-time [frames] draft` and `--slingshot-ahead draft` take them too, and `fair` (`fair-3`) the six packs of
2026-12-21 (`PhysicsTables`); `--slingshot-camera 28` before any of them looks through the gentle camera;
`--slingshot-textures <out.png> [folder] [512]` the set's block, beam and jar painted by the game, in one flat picture, and in the
picture's materials with a raised emblem, and what each costs (`tools/slingshot-skins/set-templates/README.md`);
`--slingshot-table <out.png>` every look of the laid table's things (`SlingshotFormsTable`), three trial tables packed with
them (`-1.png` to `-3.png`), what each breaks into at seven moments (`-breaks.png`), and each look against its colliders
(exit code 1 when one stands out of them or falls short) and how many touching pieces of a kind look the same; `--slingshot-check` takes a design too (`Pot:2`, hit `Pot:2:1`);
`--slingshot-forms <out.png>` the sample forms, a table of them (`-table.png`) and every painted material (`-materials.png`);
`--slingshot-stage <out dir> [scene,…|all] [degrees]` the scene of the tables as objects (full, collapse, ground, narrow, ball,
pair, tables, shadows: sixteen moments of shadows on their way; the ground, the sun's shadows, two tables), with `degrees` through a camera of that angle (the game has none:
`PhysicsView.CameraDegrees` is 0); `--slingshot-view <out.png>` three moments without perspective and through a gentle camera side by side;
`--slingshot-scene [degrees]` things strewn round every kind of table and the six stages in mid-collapse, drawn in the renderer's order
against a true depth picture (how many places show the farther of two things, and which two), and whether taps strike what they show;
`--slingshot-film <table 1-6> <u> <v> <out.png>` twelve moments of one shot as the page draws them;
`--slingshot-play <table> <seed> <out dir> [shots] [shape]` a new player's run on a table (the casual bot's; `1` to `6`, `draft-1` …), a sheet of
sixteen moments for each shot, so shots at a half fallen table are seen too (`--slingshot-camera 28` before it for the other view); with `quick` at the end a tap about every
second whatever still falls, one in three before Twig is ready, ten moments of each second with the rings, Twig and the sack;
`--slingshot-motion [quick]` two shots at each table as video frames (`<out>/slingshot-motion/`), or a player in a hurry at the second, the
fourth and the last (`<out>/slingshot-quick/`, 25 s at 30 frames a second: `ffmpeg -framerate 30 -i %04d.png -c:v libx264 -pix_fmt yuv420p out.mp4`);
`--slingshot-time [frames] [packs]` the time the biggest table takes to draw, at rest and tumbling, a dozen of its things on the ground, six breaking (with `packs` also a packed one of 44 old things), each table's first frame and
picture calls by what they draw, six breaks in one frame while the rest tumbles, what each kind's cut costs, and what the
pictures and the forms hold in memory, table by table, with each sheet's time to paint on every core and on one (`0`: only these last);
`--slingshot-ahead` plays every table, every other shot over the one before it, then the passage to the next one on the whole page, and lists the pictures and forms a shot or a passage asks
for that were not made before it (each would hold a phone's frame in the middle of it; the exit code is 1 when there is one);
`--slingshot-passage <out dir> [table [rewards]]` films the passage out of a table (1 to 5, the first when none is named) into the next
(`playtest/preview/SlingshotPassageFilm.cs`), from its beginning until everything rests, 60 frames a second at half size (`NNNN.png`, frame n at n / 60 s), and
prints how long the page took to draw, part by part; about a minute and a quarter. With a number of rewards (1 to 5) every table gives that many made-up ones.

Both APKs play the Unity client's synthesized sounds (`ToneSynth`, linked) through a SoundPool and its haptic patterns
on the vibrator (`PlaytestSound`), as the client's `FeedbackPolicy` decides: each clearing style's act sounds and its
collect climbing the pod's pentatonic ladder, and one micro haptic a tile (composed transients from Android 11, the
predefined tick from Android 10, a soft pulse where the phone has amplitude control, none where it can only buzz).


## Build

- **GitHub**: Actions → **android-apk** → Run workflow, and pick `both`, `playtest` or `tester`. The APKs are the
  `bloomlings-playtest-apk` and `bloomlings-tester-apk` artifacts of the run. The workflow is manual only and keeps
  only the newest APK of each kind.
- **Locally** (needs the Android SDK and JDK 17): `dotnet workload install android`, then
  `dotnet publish playtest/android -c Release -f net10.0-android` or the same for `playtest/tester`.
- `dotnet run --project playtest/check` checks the animator and the meta layer without Android.

The APKs pack the round levels of `Catalog.props`; the preview embeds the legacy catalog of `LegacyCatalog.props`
(tutorials from `content/curated/` plus generated levels from `content/catalog/levels/`) for its design board frames.

`dotnet run -c Release --project playtest/preview -- --audit-launch --out content/work/launch-audit` audits the actual
bundled catalog against canonical tutorials, the frozen picture/size plan and mechanic/variant availability. It does
not generate levels or run the solver. Preview frame 107 checks the fresh L1 path and missing-level rejection.
See `product/audits/onboarding-2026-10-16.md` for the diagnosed onboarding packaging regression.
