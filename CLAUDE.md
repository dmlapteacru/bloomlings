# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

**Bloomlings** is a light, minimal, strictly 2D mobile puzzle game modeled on the structure of
*Colony Flow!* (ABI Games). The player taps numbered Spirit Pods from a stacked Source Tray into
5 Waiting Slots. Bloomlings then automatically clear reachable board tiles of the pod's exact
target variant. The level is lost when the slots jam. There are 4 character families (Sprig,
Bloom, Drop, Twig) and 8 exact target variants at launch (Leaf/Moss, Flower/Violet Bud,
Water/Dew, Wood/Acorn). The launch has 2500 sequential levels, with later expansion and no map.

## Current stage: implementation of spec 001 (development gate open)

- **Gameplay reference: Colony Flow! (ABI Games).** Keep its core gameplay idea, its simplicity,
  how it paces new levels and mechanics, and how simple and convenient its screen and level
  layouts are.
- **Design docs: `product/` v0.5** (LOCKED on 2026-09-29, see `specs/001-core-game-mvp/gate.md`). `LOCKED_CONCEPT_v0.5.md` is the summary,
  and `01`–`17` are the detailed documents: rules, tray/buffer, tiles and variants, mechanics,
  level structure, generator/solver, difficulty, meta, boosters, economy, UX, art, unlock
  roadmap, MVP scope, technical architecture, mechanics readability (16) and the level generation rules (17). `CONCEPT.md` is the original v0.1 vision. Treat
  the docs as the current design direction, not as immutable rules, and flag any conflicts to
  the user.
- **Consolidated requirements: `specs/001-core-game-mvp/spec.md`.** Do not implement gameplay
  that is not specified there.
- **Implementation plan: `specs/001-core-game-mvp/plan.md`** (+ `research.md`, `data-model.md`,
  `contracts/`, `quickstart.md`): monorepo `core/` (pure C# rules, solver, generator, pipeline CLI),
  `client/` (Unity 6.3 LTS), `content/`, `backend/`.
- **Level generation rules (owner, 2026-10-26): `product/17_LEVEL_GENERATION_RULES.md`.** The single regulation for
  generating new rounds (base version v8). Where older docs, spec 001 or the notes below on boards, difficulty schedule,
  stacks and picture approval differ, 17 wins for new rounds. Its process §13 is split into two skills:
  `bloomlings-round-pictures` draws pictures numbered in sequence (a new batch continues after the last number; a
  rejected picture keeps its number). The owner approves them on a numbered contact sheet.
  What to draw comes from the theme catalog `product/design/Bloomlings-picture-theme-catalog.md` (v0.2: 50 families, 24
  directions, memes and trends, rights checks for franchises; pictures carry its tags `family`, `direction`, `device`,
  `subject`, `source`, listed in `tools/rounds/themes.json`).
  How a picture looks and is counted is the skill `bloomlings-board-picture` (the owner's brief: one object, flat
  colour areas, empty space round the silhouette or, where it belongs, the subject's natural environment, a verified matrix
  checked by `pictures.mjs verify`). Approved pictures
  live in one place, `content/rounds/approved/` (generated): `locked/` for levels 1–3, `pool/` for all others, which are
  interchangeable between rounds (a picture's number is no level). Each picture's code `P####` is free or in a round
  (`usedBy`, read from `content/rounds/levels/`; `pictures.mjs status`).
  Since 2026-10-27 levels come in waves of 50 led by the skill `bloomlings-round-wave` (`tools/rounds/rounds.mjs plan/run/review`;
  17 §13: pictures ordered by the wave plan, mostly SVG drafts through `svg2cells.mjs` and `screen.mjs`, every picture
  approved on a sheet, new ones drawn in the volume style the owner approved on 2026-12-24
  (`content/rounds/redraw-2026-12-21/pool/volume/STYLE.md`: a model of plump solids lit from the upper left, then the cells by
  hand): on 2026-12-25 the owner accepted 155 free pool pictures redrawn so and thirty new heroes, P1186–P1215; heroes are of old
  tales or our own, the 129 free pictures of others' characters and memes were
  removed on the owner's word of that day (`pictures.mjs remove`), so 237 free ones were left (137 after the wave L301–L350, 87 after L351–L400, 45 after L401–L450 with the eight drawn for it, P1216–P1223; 245 since
  2026-12-28 with the two hundreds P1224–P1323 and P1324–P1423, 195 after L451–L500, 295 since 2026-12-29 with
  the hundred homages P1424–P1523, `h300/README.md`, 245 after L501–L550; a new subject is compared with every picture there ever was, `screen.mjs`, `removed.json`); quality layers A mandatory, B `content/rounds/quality.json`, C the owner's sample of ~10; the owner's
  notes log `content/rounds/owner-notes.md`).
  `bloomlings-round-levels` builds approved pictures into solved levels, measures the class with the §5 random test
  (100 runs, 400 when the Wilson interval crosses a border) and places them by the calendar: every 15th level Super
  Hard, other multiples of 5 Hard, the rest Normal. Leftovers stay in `content/rounds/bank/`; empty positions go to
  `content/rounds/needs.json` for new pictures. Tools: `tools/rounds/` (`pictures.mjs`, `levels.mjs`, `measure.mjs`,
  `engine.mjs`: pilot v9 rules with the §8 link rule). The behaviour of the 12 types is in the full catalog `product/design/Bloomlings-gameplay-mechanics.md`. Only mechanics the round engine plays may be used. Today these
  are hidden pods, links, the Sprig bridge, hidden cells (`cells`, introduced on L51/L53 without a popup; never with hidden
  pods) and the latch with its key (`latch`, `latches` of `round-level.v1`, introduced on L61/L63 with an
  explanation popup and a reminder; spec 006 FR-068; the owner's look of 2026-11-02: while closed the held pod is not
  drawn and the hero of its colour (Sprig, Bloom, Drop or Twig, in its stock look; Twig for a hidden pod) stands in
  its place holding a padlock in that colour (`RoundLook.LatchFamily`, `HeroFit`, `LatchHeroView`); the key in the same
  colour stands upright on its tip, hovering over its cell and turning; on `latchOpen` it flies to the keyhole, the
  padlock opens and the hero steps aside, `LatchOpenUs` 0.9 s), the Drop water channel (`canal`, `board.channel`, introduced on
  L101/L103 with a popup and a reminder; spec 006 FR-069) and the Twig wooden shutters (`shutters`, `board.shutters`, on
  L121/L123; FR-070). The owner's look of 2026-11-05 (the mock's channel A and shutters B, stills in
  `product/previews/channel-shutters-game-2026-11-05/`, preview frames 277–283 on dev levels) lives in the kit's
  `ChannelLook` / `ShutterLook` (pictures `ChannelRaster`, `ShutterRaster`; Unity's `ChannelView`, `ShutterView`): the channel
  over the cubes, both routes dotted and the cream stone wells still until `channelReady`, then both exits breathing in the
  glow ring and taking the tap that commits `channel exit=i` (no pause), the chosen route a stream in cream stone banks and
  its riders bubbles of their colour (`RoundWalk.RideUs`, the walk between the rides); a shutter a crate lid of slats drawn
  after the cubes of its bottom row with the pods' cube as a tag on a nail counting down (`RoundAnimator.ShutterLeft`), the
  slats popping off with dust and leaves at `shutterOpen`; and Twig's repair of the fifth place (`repair`, `repair:{code,count}` of `round-level.v1`, introduced on L201/L203 with a popup and a reminder; spec 006 FR-071; the owner's word of 2026-12-13 «утверждаю, начинай встраивать ремонт в движок»): the level starts with four places, the fifth at the row's right broken until `count` cubes of the material are cleared anywhere, then `repair slot=4` adds it with no tap and nothing moving (`RoundState.Broken`, `RoundRules.RepairPlace`; Extra Slot while broken adds its own place and the repair the sixth); the owner's look B of 2026-12-13 (the kit's `RepairLook`, the playtest's `Kit.RepairPlace` / `RepairOver`, Unity's `RepairView`): the place boarded up with crossed planks and a tag on a nail counting down (`RoundAnimator.RepairLeft`), at the repair Twig hops in, two hammer taps, the planks pop off (`RepairUs` 1.9 s and the sparks, the owner's «1,9 с ок, искры оставляем»); Bloom's closed bud (`bud`, `board.buds` = `[{cells, count}]`, introduced on L251/L253 with a popup and a reminder; spec 006 FR-072; the owner's word of 2026-12-24 «Утверждаю, встраивай бутон в движок»; the 13 of the wave L251–L300, in the game since content v17 of 2026-12-25, are the first; L301–L350, content v18, bring no new mechanic and no bridge, the owner's word of 2026-12-26): a full rectangle of colour cells closed until `count` cubes of any material are cleared anywhere, then `budOpen` makes them ordinary work, clearing nothing; the builder's sides 3–12 (`BUD.side`). The owner's look A, «Большой бутон на листьях, Bloom появляется, искры оставляем»: the kit's `BudLook` / `BudArt` drawn by the engine-free `VectorRaster` (Skia in the preview, held to it by `--bud-parity`), the playtest's `KitBud.cs`, Unity's `BudView` / `BudFrames` / `PicturesAhead`: a glossy bud on a cushion of leaves, a golden rosette counting down with a spark from every counted cube, at zero Bloom hops in and taps and it opens as a lotus (`RoundAnimator.BudOpenUs` 1.8 s, its frames made ahead and never held for, `BudLoadingCheck`); a level with a closed bud keeps drawing at rest at the calm rate; and Drop's well (`well`, `board.wells` = `[{cells, code, count}]`, introduced on L351/L353 with a popup and a reminder; spec 006 FR-073; the owner's word of 2026-12-27 «Вариант B1, и нужно, чтобы персонажи тогда не просто подходили к фонтану, а просто прыгали в него»; the 13 of the wave L351–L400, in the game since content v20 of 2026-12-27, are the first; L401–L450, content v21 of the same day, have seven, no channel and no bridge, the owner's words of that day): an empty rectangle that is no passage until `count` Bloomlings of its material have jumped in, each one unit of its pod's quota (so W = N + D) and one more cube for every counter, `wellFill` a delivery and `wellOpen` at zero; no priority over cubes, nobody walks back, no booster fills it; the builder's sides 5–10 (`WELL.side`, `tools/rounds/README.md`). Its look, the kit's `WellLook` / `WellArt`, is one list of small still pictures only moved, scaled and faded (`WellItem`), drawn by the playtest's `KitWell.cs` and Unity's `WellView`: a rim of ten stones on a slab, water of its colour rising with each jump, the number on it, at zero Drop up to his waist and the stones hopping off (`RoundAnimator.WellOpenUs` 1.6 s; `WellLoadingCheck`, alone with `--well-loading`); and Bloom's seed (`seed`, `seeds` = `[{parent, child, columns}]`, introduced on L451/L453 with a popup and a reminder; spec 006 FR-074; the owner's word of 2026-12-28 «Берём росток и грядки, начинай правила в движке»; the wave L451–L500, built on 2026-12-28 by the list and the sizes of its own the owner approved that day (`mechanics.json` `sizeMix`; 13 seeds, L500 the first level of four mechanics), in the game since content v22 of that day, «Да, перенеси уровни»; L501–L550, content v23 of 2026-12-29, «Собирай и переноси в игру сразу», bring no new mechanic: nine new combinations, L550 the second of four mechanics, `seed+links+hidden+bud`): a pod carries one more pod, its colour and number known from the start, and once all of its work is done time stands still until the player plants that new pod at the head of one of its two columns (`plant seed column`; while the choice is open nothing else is possible, boosters included, refusal `plant-first`; no auto and no win before it; at most two a level). Its look A, the kit's `SeedLook` / `SeedArt` (one list of `SeedItem`s in three layers), the playtest's `KitSeed.cs`, Unity's `SeedView`: a sprout with a small cube on the pod, green beds under both columns, Bloom coming up behind the places with the new pod in her hands, the columns making room and showing it pale in a dashed outline, a tap on a bed sending it over in an arc (`RoundAnimator.SeedHopUs`, `SeedFlyUs`, `SeedSettleUs`; `Hold` keeps the walkers standing meanwhile; `SeedLoadingCheck`, alone with `--seed-loading`); later types need engine and pilot work first.
- **Round levels in the game (spec 006, `specs/006-round-levels-in-game/`).** The game's rules are the round engine's,
  ported to `core/src/Bloomlings.Core/Rounds/` (`RoundTimeline` with integer µs model time, `RoundRules`,
  `RoundBoosters` in live time, `RoundEvents`, `RoundRandomPolicy`, `RoundSolver`, `RoundLevelValidator`); the JS
  engine in `tools/rounds/engine/` stays the reference and is fingerprinted in every level. A confirmed wave moves in
  with the skill `bloomlings-round-transfer`: `rounds.mjs confirm`, `tools/rounds/export.mjs` (levels, pictures,
  proofs and reference conformance fixtures), then `rounds import / validate / diff / publish` in the pipeline.
  `rounds validate` replays every saved solution, random game and owner attempt in C# against the fixtures and refuses
  any difference; never edit a fixture by hand. The game's round content is `content/game/rounds/` (`levels`,
  `pictures`, `proofs`, `conformance`, `published` for the clients, `transfers.jsonl`). The playtest and Unity play
  round levels only (`RoundPlay`, `RoundAnimator`, `RoundBoardLayout`, `LinkTube` in the kit; Daily off, "new levels
  soon" after the last level). After a change of `palette.cjs` or another engine file all twelve waves are exported again (`--repack` for an
  unchanged one, `--jobs 4` on four workers) and imported as one set (one folder with every wave's `levels`, `pictures`, `proofs`, `conformance` and an `export.json` of
  `[1, 550]`); `rounds validate` then takes about 5 minutes in Release on four cores (it took 20–40); it remembers what it replayed (`RoundReplayMemory`), so `rounds publish`
  and `tools/checks/run.mjs` replay only what changed since. Since the owner's word of 2026-12-22 ("the cleaner ones for every
  round", "the tones not too close to each other, or it is hard to play"; content v16) 113 of L1–L250 stand on redrawn, cleaner pictures, each number
  with its class, recipe and slot, and the 24 colours are at least ΔE2000 20 apart (were 14; `tools/rounds/engine/palette.cjs`, `RoundMaterial.cs`);
  the redraws, the colour tools and the rebuild scripts are `content/rounds/redraw-2026-12-21/` (its README). Event pictures keep their own colours
  (`content/events/<event>/palette-clean.json`); since the owner's word of 2026-12-26 («Да, перерисуй все 68 больших сцен»: twelve shades are
  hard to play, scattered colours hurt the eyes) every event picture has at most nine shades with its outline, any two at least about ΔE2000 24
  apart, and the 68 large scenes are drawn anew with few big things: 26–93 areas of one colour (were 99–460; cells touching
  by a corner are one area), at most eight crumbs of 1–3 cells,
  fifteen levels of 2000 cells and more, five an event (were 31), no builder's accents. How such a scene is drawn, its checks and builds:
  `content/rounds/readable-2026-12-26/` (`STYLE.md`, `check.py`, `build.mjs`, `finish.mjs`); `tools/rounds/events.mjs` refuses a candidate
  outside these limits, `export --jobs 4` uses four processes. Tones are told apart by lightness, never by more saturation (`soft.py`). The four noisiest main levels
  (L256, L295, L317, L344) went the same way on 2026-12-27 (content v19, the owner's «Делай. Покажи разницу»; `content/rounds/readable-2026-12-26/main/`:
  `four.py`, `apply.py`, `build.mjs`): 26–48 areas of one colour (the outline joined over corners) instead of 147–207, no single cells, class, recipe and slot unchanged. L1–L20 boards
  carry no accents. The event series climb in waves by size, never a tiny level beside a huge one: steps up to about ×1.5, now and then back to a smaller
  one, the large scenes 1368–2600 cells (`tools/rounds/events.mjs` `sizeWaves`, `content/events/README.md`). Cubes have no variant icon and no symbol: hue alone tells the materials apart (the
  owner removed Settings' symbols mode for colour-blind players on 2026-12-19, «Символы из настроек тоже убираем и их
  функционал»; constitution 2.0.0; an older save's `settings.symbols` is read and ignored). A hidden cell (spec 006 FR-066, `board.hiddenCells`) is the
  neutral «?» cube (`UiRaster.HiddenBoardCube`) until its `cellReveal` event, which the rules emit the moment it becomes
  a target. The board is the owner's of 2026-10-28 (spec 006 FR-049,
  `contracts/presentation.md`): one fixed box on every level (`ReferenceGameplayRegions.RoundBoard`) with a frame of
  one thickness (since the owner's "variant 2" of 2026-12-21, "the cubes look small when there are many": 0.985 W on every phone, no
  longer shrinking with the tray, `RoundFit` the tray's alone, all the height from under the top bar, the frame 0.018 instead of 0.042, half
  the walkway ring over the frame, `RingShare`, and the rows opening from 0.88 to 1.0 of a column where there is height, `BoardRowMax`,
  `BoardCubeLook.WithRow`; water on the ring cut at the frame, `GroundBox`; Unity keeps the Hard badge's room, `badgeRoom`), a solid neutral surface (`board.surface`, no grass, no grid, no imprint of eaten cubes), and the cube
  size fitted to the picture (`RoundBoardLayout.Cell`). The level screen is the owner's of 2026-10-28 (spec 006 FR-064): every size is a
  constant of `RoundScreenLook` (the board constructor's values), laid out by `ScreenLayout.RoundGameplay`; the board's
  cubes, pods and places are oblique cubes from one fixed viewpoint (`UiRaster.BoardCube`, `PodCube`, `SideFace`; rows
  `BoardRowShare` of a column; since the owner's look E3 of 2026-11-03 every board cube shows a thin darker front band
  under it, neighbours touch with only the cube's own darker edge between them (no grey gaps) and a small gloss dot, `BoardCubeLook.Default` from the `RoundScreenLook` constants; pods keep
  their own look); three pods a column, no "+N", the number
  in the middle of the cube. The owner's bridge batch of 2026-10-31 (spec 006 FR-065, 17 §8): the link tube is twice as
  thick (since the owner's word of 2026-12-27, "1-4 are linked and 2-3, and only one tube is seen", a tube with another column between
  its pods runs in the free lane between two rows, each a lane of its own, 0.18 of a cube thick, neighbours two or more rows apart
  down the strip between their columns, in the places from cube to cube; straight tubes only between neighbours: the kit's
  `LinkRoutes`, `Kit.LinkWay`, preview frames 317–319; Unity keeps the straight tubes until it is ported), the stream is deep water with cream stone banks (`RoundBoardLayout.Banks`), a bridge is a big wooden footbridge
  (`UiRaster.FootBridge`) over the cubes, and each site's `shown` (level data; `rounds.mjs bridges` writes the round
  level's `bridgeShown`: Normal both shown, Hard alternating in a wave, Super Hard hidden but a losing lure) decides
  whether it is drawn faintly from the start or only once its approach opens. The legacy `Bloomlings.Core.Simulation` path still builds
  for the generator, solver and their tests (`specs/006-round-levels-in-game/legacy-references.md`).
- **Development gate** (from `LOCKED_CONCEPT_v0.5.md`): passed on 2026-09-29, all docs are locked. Changes to
  locked docs now go through the product owner.
- **Technical direction** (doc 15, locked): Unity + C#, a deterministic data-driven
  gameplay core, an offline generator and solver, versioned level definitions, and a lightweight
  backend.

## Build and test commands

Requires the .NET 10 SDK (pinned by `core/global.json`; outputs go to `core/artifacts/`).

- **`node tools/checks/run.mjs` runs every local check at once** (the owner's word of 2026-12-25: the runs took too long;
  `tools/checks/README.md`): one Release build, all suites, `playtest/check` and every preview screen spread over the
  cores, compared with `tools/checks/known-failures.json`; exit code 0 means nothing new fails. Before a push use
  `--changed origin/<the branch you started from>`, which leaves out only what the changes cannot reach (300 level replays for
  a change of a screen); before a transfer, a merge of rules or levels, or an APK run it whole. The parts below still run by
  themselves; give them `-c Release` (two to three times faster). Never add a known failure to get a change through.
- **Before writing a test, look whether it is already there and make it fast at once** (the owner's word of 2026-12-27: «когда ты
  пишешь тесты, надо сразу исследовать нет ли таких тестов или нельзя ли их сразу оптимизировать, чтоб не возвращаться к тестам
  которые ранятся по 30 минут»): search for a test of the same thing and extend it; a check of every level joins a pass that
  already goes over all of them, never a new one; measure the new test before the commit. How: `tools/checks/README.md`,
  "Writing a new test".
- `dotnet build core/Bloomlings.sln` builds the shared libraries, tools and tests.
- `dotnet test core/Bloomlings.sln` runs the core, content, solver and generator tests.
- `dotnet test client/DotnetCheck/Bloomlings.Client.DotnetCheck.csproj` compiles the Unity client scripts against
  API stubs and runs the engine-free EditMode tests under .NET (extend `client/DotnetCheck/UnityStubs.cs` when the
  client uses a new Unity API).
- `node --test backend/tests/*.test.js` runs the Cloud Code script tests (in-memory stand-ins for the UGS modules).
- `dotnet run --project playtest/check` checks the playtest client without Android: its animator replays every golden
  case and showcase solution, and a 22×28 big level (the generator tests' fixture), and must end on the rules state, and
  its meta layer runs progression and economy.
- `dotnet run --project playtest/preview` renders the full playtest's designed screens (spec 002) for every design
  board frame (1–17, plus extras 18–32: themes, Settings, Collection picture, 21 a booster's guided demo, boosters in
  use, the Bloomlings sheet, 25 the reference-look kit, 27 the Wardrobe's coming-soon page, 28 Home's animated heroes
  in their stock look, the bottom menu's locked places: 29 the locked Store page, 30 the Wardrobe page at L15, 31 the locked
  Leaderboard page, and 32 the Remove Ads card of Home's No Ads scene; and the guided spotlights 33–38: the entry, the
  first tap, the blocked entry, the kept charge, Return's slot, Bloom Burst's tiles; the profile 39–41: the page, the
  edit card's avatars, its name and frames; and the Store's Animations 42–43: the clearing styles' live previews, then
  their padlocks before L40; the loadings 44–47: the splash fading out on Level 1, then the win's Next fading in, on
  and out on Level 13; the Scene Album 271–276: 1 / 4 with the chest in colour, a locked object's sheet, 4 / 4 with the glowing chest, claimed, locked before L27, the chest's tooltip; the water channel and the wooden shutters 277–283 on dev levels: waiting, ready, a
  ride, counting, opening, and their two introduction cards; Twig's repair 284–288 on a dev level: boarded up, counting, hammering, five places, its introduction card; Bloom's closed bud 289–298 on dev levels: closed, counting, Bloom's tap, the lotus, open, its introduction card, its reminder, then four small ones closed, tapped and open (`--bud-sheet` its states, `--bud-parity` Skia against the kit's raster); Drop's well 299–307 on dev levels: at rest, a jump, a splash, Drop, the stones going, the way through it, its introduction card, its reminder, four small ones, `--well-motion` writing its video's frames; 310–315 Home's event bubbles (`content/events/events.json`; since the owner's word of 2026-12-21 the full series, each played on its event's page since 2026-12-26: Heart Week, Egg Trail, Summer Bingo; one without a page is browsed without progress, the bubble opening the level left on, `EventPlaces`), each picture in its own colours, their biggest large scenes, 316 an event level's coins on the win's button; 320–355 the event scenes of `content/events/<event>/scenes/` on the album's page, 0 / 4 to 4 / 4 and claimed; 380–405 the design lab of 2026-12-14, the owner's "experiment": 380 five progress bars, 381–385 five shop card styles, 386–405 five popup styles × an offer, a skin, an avatar and a pack of two, in `playtest/preview/DesignLab.cs` with its pictures `UiRaster.Lab*` in `LabRaster.cs`, preview only until the owner picks; 410–435 its round 2 after the owner's "too dry": 410 five richer bars, 411–415 five card styles, 416–435 five popup styles × the same four, in `playtest/preview/Lab2*.cs`; 440–442 the game's progress bar: its seven tints, where its count shows, its checkpoints' scroll step by step, `--progress-motion` writing its video's frames; 450–452 "How to play?" over Slingshot+: opening, everything shown, its taps, `--explainer-motion` writing its video's frames; 460–466 the offer looks: the whole picture in the orange frame, in the cream rim, without an outer card, each with one purchase and two, and the playtest's switch; 480–486 Sprig's Garden: Home's garden bubble, the first garden,
  the mockup's garden mid-dig, no shovel left, a garden done, its explainer, the big last garden, 487 a found shape flying into Find:, 488 the beds dug with the trowel, each at its own moment, `--garden-motion` writing the finds' video frames; 490–496 Bloom's Nectar: Home's nectar bubble, the first recipe, a recipe mid-guess, no drop left, a recipe brewed, its explainer, the last recipe; 500–506 Droplet Drop: Home's drip bubble, the page, drops falling, no drop left, a milestone reached, its explainer, further on, 507 the points' flight into the bar, 508 a drop's landing in the 50; `--droplet-motion` writes that flight's video frames and a close-up of a landing, its middle at a quarter speed; 520–524 the Scene Album's notebook and All Scenes, 525–526 its page turning over and back, `--album-motion` writing the turn's video frames; 530–538 the mini-games' stages popup: the garden two stages in, the gold climbing on opening, the nectar fresh, the drip, Slingshot+'s, every stage done, scrolled to the chest and back, Butterfly Catch's and Flower Pop's; 540–545 the Leaderboard: its top, the blue and purple badges, the green and bronze, its end over the pinned own row, the player in the list, the owner's mockup; 560–569 Home's team and "My Glade": the heroes, a hero's card, playing, the editor, a hero selected, removed, saved, alone, the win's Joy, a swap, Bloom's six skins; 571–579 the profile's animated avatars and frames: the avatars in Edit profile, a Royal Hearts sparkle, its shine on Home's avatar, Bunny Trail's paws, the Frame tab, an avatar resting between two plays, Morning Dew's drop, Spring Breeze's petal, the Frame tab's end; `--profile-motion` writing their video's frames, `--frame-sheet` the four frames at the owner's check times; 580–584 a win's rewards on Home: the win's Continue, Play's level turning with the bar's "+1", the tokens fanned out over Play (rows of at most seven, `HomeRewardFlight.FanPlace`), flying into their bubbles, every bubble landed with "+2" after a Hard level; `--reward-motion` writing the way from the win's Continue to the hand-out's end; 590–591 the round statistics: a real restart, a win at x2 and an attempt left open when the app closed, read back by a new launch, then the card over a longer log; 600–610 Ladybug Match: Home's Ladybug bubble, the first layout, a pair found, a miss held, the golden pair's show, the curtains closed with the next scene and its reward, opening on the next layout, no leaves left, its explainer, every layout done, the last curtains with the grand prize; `--ladybug-motion` writing a play's video frames; 620–630 Lucky Mushrooms: Home's Mushrooms bubble, a glade before its basket, open with finds, the basket taken with its coins flying, the snail, the rock walls with the next glade's sign (icons only), opening, no baskets left, the glade of sixteen, its explainer, 630 the walls before the glade of sixteen; `--lucky-motion` writing a play's video frames; 640–660 Rooftop Romance: Home's dinner bubble, the empty terrace with the hand on the lanterns, the piano appearing, the first chapter's chest, the linen over the table, the night fading in, too few hearts, the whole finale to the done terrace, its explainer, a chapter chest's tooltip, the grand chest's, the open chest's rewards and avatars, then the finale's bar and glint, zoom, black, video with Skip, waiting chest, opening, a missing video with restarts, and the reward credited once (a double Collect, a failed write, Watch Again), 660 the player's choice of what to build; `--rooftop-motion` writing the whole assembly's and the finale's video frames; 780–799 Earth Day: Home's planet bubble, the first entry's sketch, the littered park with the hand and the hint ring, the litter tapped away, no shovel, the fence's boards dropping, the pond filling, its water flowing, the tulips growing, a chapter's chest, its tooltip, the lotus opening, the finale's glint, video with Skip, waiting chest, rewards, Collect once and the done park, the explainer, the sketch through the magnifier, the hands to choose; `--earthday-motion` writing the whole park's and the finale's video frames; 750–759 and 800–803 the Bloom Pass: Home's bubble, the page fresh, the mockup's state, a claim, the purchase, premium open, the end, the explainer, and since the owner's word of 2026-12-21 its opening's burst, the divider growing out of its padlock disc, a claim's leap and a skipped opening, 847–849 its padlock open, the rows on their way and the empty coin, 804–809 a claimed reward's show: flying in, waiting, the coins going, a gift shut and open, an avatar (`--claim-motion`); `--pass-motion` writing the opening's and a claim's video frames; 860–876 Memory Lane: the guide's three steps, the profile's plaques, both pages, the photo cards, the flight, before any event, an earlier finisher's, a quick player's; `--memory-motion` writing its video's frames, `--memory-loading` its slow-phone check alone; 880–895 Egg Trail: open, the prints, an egg cracking, its rewards, on, its tooltip, the top, the golden egg forward, breaking, open, the retry, done, the explainers, `--egg-trail-motion` writing its video's frames; 920–929 Bloom's seed on dev levels: at rest, the sprout's hop, the choice, a refused tap, the flight, the landing, played on, two seeds at once, its introduction card, its reminder, `--seed-motion` writing its video's frames; 900–918 Summer Bingo: open, half a card, a picture in front, a Hard one in front, its level, the colours rising, the lines, their prizes, the card's chest, the next card, the meadow card, the grand chest waiting, open, the retry, done, its tooltip, its explainer, the draw, its last picture's flash, `--summer-bingo-motion` writing its video's frames; 930–939 Lucky Catch: open, one picked, a chest's tooltip, "Switch challenge?", the catch, the fish's leap, the purple chest, new cards, the last chest, its explainer; 940–948 Movie Night: open, a list, a claim, the popcorn, the next list, the tickets, 3, 2, 1, the chest, its explainer, `--challenge-motion` writing their video's frames) to PNG in `playtest/preview/out/` (gitignored; a fixture's frames are only recorded and its
  last one rasterized, `SkiaPainter.Flush`, so the whole board takes a few minutes) and checks
  slots, touch targets and the safe area; `-- --inventory` regenerates, without drawing, `specs/002-ux-design-board/asset-inventory.md`
  from the asset slot registry. `DOTNET_TieredCompilation=0 dotnet run -c Release --project playtest/preview -- --perf`
  runs only the frame-time harness (`Perf.cs`, `playtest/README.md`): a journey through the screens with the APK's
  picture cache, printing per screen its slowest frame and what its pictures cost (`--perf-store <dir>` twice for a later
  launch, `--perf-warm` with the APK's warming). The kit's pictures render big ones row band by row band on several cores
  (`UiRaster.Rows`, byte-identical to one thread); the full playtest keeps them in a 64 MiB cache and on disk between
  launches (`PictureStore`) and makes them ahead (`IPictureWarmer`: the splash warms the first screen while its ring
  fills, an idle Home the level, Settings, the profile and the Store page, a level its Pause card). Since the owner's lag
  report of 2026-12-19 (`playtest/LOADING.md`, last section) the APK makes pictures on two to four workers, sizes its caches by
  the phone's memory, stands a picture's nearest cached size in while a box grows frame by frame, shows the waiting sign (the
  lotus petals) only after 0.35 s, runs at most about 60 frames a second and Home's idle motion at the calm rate, writes only
  the paint's changed state, draws no screen under a page that covers it whole (every mini-game's page and Heart Week's map,
  `DesignApp.PageHidden`), and Settings' "FPS" button (beside Privacy policy and Stats) draws its performance meter (`PerfMeter`);
  `ShopBodyRaster.FastPaths` are the Shop surfaces' byte-identical shortcuts. Both APKs carry the
  pictures and the round levels as Android assets, once (`PlaytestFiles`, `AndroidAssetFiles`; embedded resources would
  be packed once for each of the three processors). The APK's pictures are shrunk by `tools/assetpack` (`PhoneTextureProfile`); the owner's
  decor pictures ship as made up to 1536 px since 2026-12-15 (they were squeezed to 384 px and looked blurry on the phone). Since spec 006 the APKs carry round levels only: the published set
  of `content/game/rounds/published/` (`playtest/Catalog.props`, read through `PlaytestContent.LoadRounds` /
  `RoundContentSet`, each pack on first use); the build fails while it has no `manifest.json` (for a local build make
  one with `dotnet run --project playtest/check -- --publish-dev content/work/rounds-published` and pass
  `-p:RoundContentDir=<full path>/`). The legacy catalog stays only in the preview (`playtest/LegacyCatalog.props`).
- `BLOOMLINGS_GOLDEN_REGEN=1 dotnet test core/Bloomlings.sln --filter GoldenReplayTests` regenerates golden replays
  after an intended, reviewed rules change (`core/tests/golden/README.md`).
- `dotnet run --project core/src/Bloomlings.Pipeline -- <command>` runs the content pipeline CLI
  (`contracts/pipeline-cli.md`). Generated batches go to `content/work/` (gitignored). The picture library in
  `content/pictures/lib` is mostly `draft` until a person approves it (FR-084): `generate --allow-draft` builds
  previews from drafts, `--history <batch>` chains preview batches, and `validate` still fails such levels on
  `picture-approved`. `content/readability/approved-pairs.json` is `provisional` until the readability sign-off.
  Mechanic showcase levels live in `content/showcase/` (generated with `generate --mechanics <m> --class normal`);
  `generate` keeps them fixed (`--keep`). `generate --segments N` fixes how the range is cut for `--jobs` threads, so
  the levels never depend on the machine's cores. The Daily Challenge pool is `content/daily/` (T185; FR-064 as
  amended on 2026-10-07: 365 entries, each on a picture of its own, 22×28, 4 Normal / 2 Hard / 1 Super Hard a week,
  `daily generate --seed 1 --count 365 --segments 7`; `publish --daily content/daily` packs it). Its pictures are the
  `daily` theme's (`sketch_pictures.py --daily`, 128 subjects the levels never draw, three each): only the daily profile
  takes them, and `validate` refuses one in a level.
- `tools/catalog/build-catalog.ps1` (Windows PowerShell 5.1 and PowerShell 7) and its twin `build-catalog.sh` build and
  validate `content/catalog/` band by band (`tools/catalog/README.md`): each band's profile, seed and fixed segments, the
  earlier bands as history, two more seeds for a level without an accepted candidate (else a recorded gap), every band
  validated in context before it is copied in, `content/catalog/build-manifest.jsonl` per band; resumable, and
  `-Check <band>` / `--check <band>` regenerates a band to compare it file by file. It never commits.
- Unique-art launch (owner revision, 2026-10-15): `content/launch-art/plan.json` freezes all 2500 slots, up to 36×36;
  tutorials keep their existing sizes, and L301+ has no compact 14×16–16×18 boards. Each level has a different
  composition; no recolors/resizes count as new art. `build-launch.ps1` / `.sh` generate locally on the owner's
  computer, with resume/checkpoints and checked installation. See `content/launch-art/README.md`. Do not use the legacy
  builder for this replacement. Remaining art uses sparse coarse icons, not detailed scenes. Full generation is local;
  small engineering samples may run here. Source atlases are authoring data and are never APK assets.
- The following board/difficulty notes describe the legacy catalog; the frozen launch plan and gen-1.6.0 launch
  thresholds take precedence for new art.
- Boards (spec 001 FR-008 and FR-036 as amended on 2026-10-07, the owner): the curated Levels 1–10 keep 11–12×12; from
  L11 every board size from 14×16 to 22×28 (`CellPos.MaxWidth`/`MaxHeight`) comes about as often as any other
  (`BandGuidelines.AnyBoard`; `PicturePicker.Pick` draws a size first, then a picture of it), so about half the levels are
  big. A board of 224–288 cells shows the layer peek; a big board of 289–616 cells is drawn in the icons look with the
  next layer hidden. The look is level data, never chosen per device (`boardLook`, `BoardLooks.For`; absent means
  peek): the generator writes it from the cell count, `validate` fails a mismatch, `LevelView` hides `CellInfo.Next` on
  an icons board and both builds skip the chip. An icons board's hidden layers pass the sampled fairness check of
  research R8b (`HiddenLayerFairness`, at most 72 layers, no mystery), and its buffer pressure is lower
  (`BigBoardPeakSlots`). A band row's pods, work and durations are a regular board's; on a big board they grow with its
  cells (`BandGuidelines.For(level, cells)`), and its class thresholds go from the band's own at 288 cells to the band's
  `big` ones at 616 (`BandGuidelines.ThresholdsFor`, `difficulty-thresholds.json`), so any class may fall on any board.
  Practice levels are never Super Hard (FR-059 as amended): with the roadmap, `DifficultySchedule` moves such a Super
  Hard to the next level that is not a showcase, a practice or a milestone level, and `validate` refuses a Super Hard
  practice level. A Hard or Super Hard level has at most 3 Source stacks (FR-011 as amended on 2026-10-08,
  `BandGuidelines.Stacks`, `HardMaxStacks`); a Normal level keeps its band's 2–6.
- `tools/heroanim` pre-renders the four permanently accepted modular V2 heroes (Sprig, Bloom, Drop, Twig) into 2D layers. See `tools/heroanim/README.md` for preparation and baking. `node tools/heroanim/bake.mjs` runs the current family bakes plus the gentle three-quarter Home views; `--only <family>` rebuilds one frontal family and Home. Old models, archived motion frames and the old Hero lab have been removed from the current tree. Keep the owner's Blender project as the only editable master. Current modeling references and source FBX/ZIPs remain outside Resources. `node tools/heroanim/check.mjs` must pass before committing hero art or backgrounds. Profile identity publication uses `pack-current-heroes.py`; stable avatar and cosmetic IDs retain saves / purchases. No APK or level generation is needed for art changes here.
- `dotnet run --project tools/appicon` (not in the solution; `tools/appicon/README.md`) cuts the owner's app icon picture
  (`tools/appicon/source/app-icon.png`; since the owner's two icons of 2026-12-21 Sprig and Bloom cheek to cheek, the default, full-bleed, taken whole; the Valentine's, a postman with a heart letter, kept as `source/app-icon-valentine.png`, cut by `-- valentine` for 14 February) into the Unity client's icon textures (`Art/Brand/AppIcon/`, set by
  `CiBuild.ApplyIcons`) and both playtest APKs' launcher mipmaps (`playtest/icon/`, adaptive, round and legacy).
- Open `client/` with Unity 6.3 LTS for the game client; see `client/README.md` for the first-open steps.
- CI: **every workflow is manual only for now** (Actions → Run workflow), so pushes and pull requests spend no
  Actions minutes (the owner's budget rule). Run `node tools/checks/run.mjs` locally before every push instead.
  `core-tests.yml` builds and tests `core/` and the client check; `content-validate.yml` validates content and diffs
  it against `main`; `catalog-nightly.yml` certifies the whole catalog. `android-apk.yml` builds the temporary
  playtest APKs (.NET for Android on the shared core, no secrets): the full playtest (`playtest/android`) and the level
  tester (`playtest/tester`), both or one of them; `unity-apk.yml` builds the Unity
  client's APK and needs the `UNITY_EMAIL`, `UNITY_PASSWORD` and `UNITY_LICENSE` secrets. Both APK workflows keep only
  the newest APK artifact (older ones are deleted, and each expires after 7 days). Do not add push, pull_request or
  schedule triggers until the owner allows it, and give every uploaded artifact a short `retention-days`.
- `playtest/` is a temporary playtest client, not the product client (see `playtest/README.md`), kept so an APK builds
  without Unity secrets. It builds two APKs from the same sources: the full playtest and the level tester
  (`PLAYTEST_TESTER`: ◀ ▶ between levels, free boosters, instant results). Never let gameplay or meta rules live there: it draws `LevelView`, plays the core's events
  (`LevelAnimator`) and calls the Unity client's engine-free services, linked from `client/` (save, progression,
  economy, milestones, sound). Keep those client files engine-free so the link keeps compiling.
- The look comes from the design board (`specs/002-ux-design-board/`): its tokens, shapes, garden backdrop, layouts and
  asset slot registry are one engine-free kit in `client/Assets/Bloomlings/UI/Design/`, linked into the playtest. Use
  token names, never literal colors or sizes; every placeholder shape or procedural visual is a registered asset slot
  (`AssetSlots`), which the asset inventory is generated from.
- The cartoon "Garden" look (`specs/003-cartoon-ui-style/`) lives in the same kit: `DesignTokens.Garden` and the
  `garden.*` colors, `GardenLook` (color sets, label looks, press/breath/count-up/glow curves, booster tile states,
  decoration). Buttons are a raised face on a plate (`Kit.GardenButton` / `UiKit.Garden`; since spec 005 FR-045 every
  button's face is raised on the wooden plate, `Kit.RaisedButton` / `UiKit.RaisedButton`, below), labels are sentence case in the bundled Nunito font
  (`client/Assets/Bloomlings/UI/Fonts/Resources/`, SIL OFL; only `type.badge` stays uppercase), and the board, pods and
  slots are volumetric 2D, never 3D. The level tester keeps its minimal look.
- The characters are generated art (`specs/004-character-art/`, replacing spec 003's kawaii figures): each variant is a
  2D character whose whole shape is its symbol, with a face (happy, asleep in the stack, worried when stuck, blank under
  a worn expression), as the walking Bloomlings and on the Bloomlings sheet (since spec 005, pods, slots and board
  tiles show candy tiles instead); the four families are 3D heroes on the meta screens only (splash, Home, win and
  milestone cards, profile). `tools/artgen` (SkiaSharp
  vector drawing and a CPU raymarcher, not in the solution) writes them as PNG files with a `manifest.json` into
  `client/Assets/Bloomlings/Art/Characters/Resources/Characters/`: `dotnet run --project tools/artgen -- build`
  (about 10 minutes for the 3D set; `--only 2d` takes a second), `-- check` (must pass before committing art changes),
  `-- sheet` (review sheet in `tools/artgen/out/`), `-- adopt 3d/<file>.png` (records an owner picture as
  `"source": "owner"` with its source record: `build` keeps it, `check` verifies its hash, size and margin instead of
  re-rendering it). A level's walkers (`2d/walker-*`, `Characters2D.Walker`) are drawn for the 40 to 60 px they have there, 128 px
  pictures never drawn through mipmaps (`CharacterArt.WalkerSize2D`); after every change of the palette (`RoundMaterial.cs`) run
  `dotnet run --project tools/artgen -- build --only 2d` (`CharacterArtTests.EveryWalker_IsDrawnInTodaysPalette` fails until then).
  Names and placements come from the kit's `CharacterArt`; Unity loads them with `CharacterSprites`,
  the playtest and preview embed them (`IPainter.Sprite`). A missing picture falls back
  to the spec 002 family silhouette. The art is the project's own work (`tools/artgen/OWNERSHIP.md`). Over the owner's
  layered Home picture, Home and the splash show the owner's animated heroes instead (below; `HomeStage.ShowsHeroes`);
  the drawn stand-in keeps the still ones.
- The reference look (`specs/005-reference-look/`, after the owner's `reference.jpg`; recipes in `contracts/look.md`)
  restyles every element of the Unity client and the full playtest, presentation only: layouts, order, rules and tap
  outcomes stay (FR-002). It adds the saturated variant palette (`VariantCatalog`, readability-checked) and the
  material tokens (`wood.*`, `stone.*`, `parchment.*`, `cream.*`, `ink.*`, `lotus.*`, `lawn.*`, `ivy.*`). `UiRaster`
  (kit) renders engine-free material pictures (planks, pod frames, stones, pedestal, candy tiles; deterministic,
  straight alpha), drawn through `IPainter.Picture` (playtest) and `ProceduralSprites.Picture` (Unity), each cached by
  key and size. `BoardLayout` places the grid and the stone border; each Garden Entry is a small stone arch set in the border beside its entry cell, turned to its side (`BoardLayout.Arch`, `UiRaster.EntryArch`; the owner's "B" of 2026-10-05, FR-034; the big arch under the board stays retired since 2026-10-03), and the Bloomlings set off from there. The board is candy tiles (soft cubes since FR-044, below) in a
  stone border on a lawn (a big board, over 288 cells, in the icons look without the layer chip). Pods are wooden frames wider than tall (the owner's icon in the middle, a small count in the corner) that stand one
  after another in a column per Source stack, never on each other: a gameplay rule (owner, 2026-10-03), whatever the
  look; 3 rows, 4 from a safe aspect of 1.95 (`ReferenceGameplayRegions.Pod`, `PodChip`). A connected pod carries a chain badge
  of its group's color wherever it stands, a column whose "+N" hides one shows a small one, and a tap that waits for a
  partner says "Its linked pod isn't on top yet" and pulses it (FR-043, `PodLinks`, `UiRaster.LinkBadge`). Waiting Slots are cream
  plates holding the tile with its count below; cards are parchment; the currency is the Coins since the owner's switch of
  2026-12-13 (player texts say Coins; the symbol is the owner's coin `Icons/currency-coin.png`, `OwnerPictures.CurrencyCoin`,
  `GardenLook.Coin`, drawn by `Kit.Petal` / `UiKit.PetalIcon`; the six coin packs show `Decor/shop-coins-1…6.png`, the coin and the packs the owner's second set of 2026-12-14, `tools/navigation/coins_2026_12_14.py`; code
  names, save keys, Remote Config, analytics and the server still say Petals), and the pink lotus stays the game's mark
  (the loader, `Kit.Lotus`, and the lotus behind a card's title). Components are `Kit.*`
  with same-named `UiKit*` twins. The owner's backgrounds keep the colors they come with (FR-031 as changed by the owner on
  2026-10-08; the 70% muting of 2026-10-04 is off: `saturation.mjs` `ladder.background` is null and only measures).
  Home's two promo scenes (FR-032, `HomePromo`, the owner's layers `Decor/promo-*.png`): No Ads at the left (from L1
  until Remove Ads is owned; a tap opens the Remove Ads card, FR-033) and Daily at the right (the Daily Reward), each
  idling and playing its attention sequence every 12 s, never together; hosts draw `HomePromo.Layers` per frame.
- The owner's Home tuning (spec 005 FR-036, research D29, 2026-10-05), chosen on a constructor page of the game's own
  layers: Home has no logo (the splash keeps it); since 2026-10-31 `home.jpg` is the owner's sunlit stone terrace with no fountain
  (`tools/heroanim/layers.json`), the heroes standing on its floor at their own depth and size (`HomeLayers.Placement`, far
  to near `DrawOrder`; `Stage` = the cover box); the heroes' Home frames
  are sharpened and at 110% contrast and saturation (`heroes.json` `home`, `tools/heroanim/post.mjs`, applied by the
  bake); Play, the plaque, the promo scenes and the sun follow `ReferenceHomeRegions`' shares; since 2026-10-31 the floating
  buttons (No Ads, the Daily Reward, the Daily Challenge) are the reference game's round badges: one colour
  (`ui.promo.badge`) in a gentle white outline (`UiRaster.PromoBadge`, `HomePromo.BadgeDisc`), the scene's props on it a
  little out over the outline (`HomePromo.BadgeLayers`), the label in white on a pill over its bottom (`BadgePill`); the
  Remove Ads card keeps the stand. Since the owner's mockup of 2026-12-11 the full playtest's Home shows them as bubbles
  (the kit's `HomeBubbles`): each its picture standing free (the owner's bubble pictures of 2026-12-12, `Decor/bubble-noads.png`
  (since his word of 2026-12-19 his purple TV with a sprout and the crossed-out "AD", `tools/navigation/bubble_noads_2026_12_19.py`)
  and `bubble-daily.png`, `bubble-starter.png` kept for the Starter offer; the challenge board, an event's
  `Decor/bubble-<event>.png`) over the pages' title sign (the owner's
  plank, `navigation/page-sign-v1`, the owner's word of 2026-12-12) in the title's letters, in two columns under the header (the events first, No Ads at the left's bottom, the Daily
  Challenge and the Daily Reward at the right's; the plank tucks under the picture's feet, the owner's word of 2026-12-13;
  the playtest's bubble constructor, Settings' dev row «Bubbles», tunes `HomeBubbles.Tune` live over Home, `BubbleTuner`; the owner's values of 2026-12-13 are the constants, `SizeShare`
  1.35 over the fitted size, capped so a plank stays in the safe area and the longer column ends above Play; since the owner's screenshots of
  2026-12-14 the bubbles are the reference game's round ones: a disc of the bubble's colour, `HomeBubbles.ColorOf` and the
  `ui.bubble.*` tokens, the picture standing in it and out over the ring, a drawn label over its bottom, `UiRaster.BubbleDisc`,
  `BubbleLabel`; the ring drawn (`BubbleRing.Drawn`, the default) or the menu tile's gold (`MenuGold`), the plank look kept as
  `BubbleStyle.Plank`, all of them and the colours' turn in the constructor; since the owner's "more neutral" screenshot of
  2026-12-14 the default is `BubbleStyle.RoundCream`: one cream rim for all round a deep, muted face of the bubble's colour
  and a dark capsule label, `BubbleRing.Cream`, `UiRaster.BubbleDeep`);
  Since the owner's Home mockup of 2026-12-14 ("bring Home to the mockup, use all these elements"; pictures in
  `Decor/SOURCE.md`, cut by `tools/navigation/mock_home_2026_12_14.py`) the playtest's Home (`HomeScreen.Mock`,
  `BubbleStyle.Mock` the default) has the avatar at the left, the Coins on a dark pill (`UiRaster.HeaderPill`,
  `ui.header.pill`) and Settings at the right (since the owner's word of 2026-12-20 the avatar 1.18 and Settings 0.84 of the
  header's side button, `HomeScreen.MockAvatar`, `MockSettings`); under them a progress bar (the wins toward the
  next milestone, `HomeBubbles.Bar`; since the owner's word of 2026-12-14 no wooden plank: a channel in a thick outline with
  a cream rim and a volumetric green tube filling it, `UiRaster.ProgressChannel`, `ProgressFill`, the `ui.progress.*` tokens,
  and a picture at each end, a booster icon as a placeholder at the left, the coin at the right since 2026-12-27, `HomeBubbles.ProgressLeftIcon` / `ProgressRightIcon`, to be
  swapped per bar); the bubbles on the owner's blue disc
  (`Decor/bubble-disc.png`) with cream labels at the left and purple ones at the right, a timer on a cream pill under its
  label (`HomeBubbles.Mock*`, `SkinSlices.PillPurple`, `PillCream`): at the left the slingshots and the Daily Challenge,
  at the right No Ads, the Daily Reward and the offer; an event's bubble only once its own picture is in (the owner: "remove
  the bubbles without pictures"); the four heroes together in the owner's picture (`Decor/home-heroes.png`, breathing) instead
  of the terrace's, over the owner's garden of the mockup (`Backgrounds/home-garden.jpg`, `OwnerPictures.HomeGarden`, as delivered); one button "Level N" on the owner's flowered green pill (`SkinSlices.PlayFlowers`,
  `PrimaryActionDesign.MockPlayLetters`), no plaque (so no Hard / Super Hard colour on Home there); every other green button on
  the owner's green pill (`SkinSlices.PillGreen`). The bottom menu (both builds) is the owner's wooden pill with the selected
  place on the green tile with leaves (`Navigation/wood-bar-v2.png`, `green-tile-v1.png`) and the owner's new icons, in the
  order Store, Leaderboard, Home, Album, Wardrobe (`BottomNav.Order`). The mockup's lives came in on 2026-12-20 (the lives' pill at the coins' left, below).
  Unity keeps the round badges until it is ported. The offer bubble (liveops plan §4.6, the owner's mockups of
  2026-12-12; kit `OfferCatalog`, `OfferLook`; playtest `OfferCards`; on Home the owner's `Decor/bubble-offer-bloom-chest.png` of 2026-12-14) opens the offer's card, built from the owner's pictures
  of 2026-12-12 ("use this", `Decor/offer-*.png`; the card itself every popup's cream card since 2026-12-22): the orange frame with flowers at its bottom corners round a cream panel
  (stretched by its middle), the title on the owner's wooden sign with pink ribbons, the round close over its corner, the
  owner's picture (`offer-bloom-chest.png`) on the owner's scene of rays, bushes and a cream floor (drawn under the frame, so
  its thin gold inner line runs round the whole card, its floor melting into the panel behind the purchases, `OfferLook.SceneFade`;
  the owner, 2026-12-15: "the picture must flow smoothly into the background behind the offer"), the purchases as tiles
  or blue and lilac boxes (`UiRaster.OfferBox`, as Squeeze Pop's) without names, the owner's red seal with honest
  discounts, each item only its big icon and count (no captions, the owner), the title arched along the sign's plank, "Maybe
  later" as plain text under the card, all its lettering in the game's Lilita One (`OfferLook.*Type`, `type.shop.offer_*`;
  the owner: "as on the mockup"); drawn stand-ins while a picture is missing; preview frames 360–362; the playtest has
  no store. Since the owner's word of 2026-12-15 ("a few more kinds of popups, so we choose among them by the goal", after
  Squeeze Pop's sale popups) an offer carries its look (`OfferPack.Style`, the kit's `OfferStyle`, `OfferStyleLook`; the
  playtest's `OfferStyles.cs`), one purchase or two in each: `Framed` (the card above), `FullArt` (the offer's picture over
  the whole card, `OfferPack.Scene`, inside the cream card with the wooden sign, the purchases on half-transparent navy
  panels, `ui.offer.glass*`), `FullArtLight` (the same in a thin cream rim, `ui.offer.rim_*`, the title as a logo: its first
  word gold over the rest sky blue in a navy outline, `ui.offer.logo_*`) and `Frameless` (no outer card: the time left, the
  logo, the figure and each purchase its own small cream card with a light well, "Maybe later" under them); the coins show
  as a plain heap (`OfferStyleLook.CoinPicture`, `shop-coins-1…3`) with the count over its foot, the boosters in a grid with
  "×N". Until the owner draws an offer's own pictures the Scene Album's forest and hills and Home's four heroes stand in
  (`OfferCatalog.Styled`). The owner approved all four looks on 2026-12-15 ("all the popups are great", kept in the repo to
  reuse by our goals): they are a library, an offer takes its look when it is made (its `OfferPack`'s `Style`, `Scene`,
  `Figure` in `OfferCatalog`); the two live offers stay `Framed` until the owner gives one another. The APK's offer popup has the playtest's
  switch at its foot ("Look N/8", `DesignApp.OfferLookSwitch`, `NextOfferLook`) through both offers in every look; preview
  frames 460–466. The owner's buttons of 2026-12-14 ("change the buttons", `tools/navigation/buttons_2026_12_14.py`): back and Settings
  are blue rounded squares (`Navigation/control-back-v4.png`, `control-settings-v4.png`), the Coins' plus a green round
  one (`plus-v3.png`), the check badge a green round check (`Decor/check-round.png`, `OwnerPictures.CheckRound`, slot
  `ui.check.round`; the glossy ball stays the stand-in; since the owner's word of 2026-12-21, "put this check on the claimed rewards,
  change it everywhere", his glossy green check on its own, no disc, `tools/navigation/check_2026_12_21.py`, drawn by `Kit.CheckBadge`
  on every claimed reward); since the owner's word of 2026-12-16 ("pause, restart, the popup's
  settings and fast forward are still the old ones; apply the new buttons") the level's Pause, fast forward (blue off, green
  on, "2x" drawn by the game) and the pause card's Restart, Settings and Home (no cream tray, each its button over its name,
  `PopupDesign.ControlIcon`, Unity's `UiKit.ControlCell`) are in that look too, Restart also the Leaderboard's Refresh
  (`Navigation/control-pause-v4.png`, `control-restart-v4.png`, `control-home-v4.png`, `speed-off-v4.png`, `speed-on-v4.png`,
  made from the owner's Settings button by `tools/navigation/controls_2026_12_16.py`; `GameNavigationDesign.OwnControl`). The owner's booster icons of 2026-12-14 (the second set of that day, "use these",
  `tools/navigation/boosters_2026_12_14.py`): `Icons/booster-*.png` and the same four as the sheet `Shop/booster-atlas-v3.png`
  that every booster icon draws (the bar, the bundles, the cards); the Store sells no boosters since the owner's word of that
  day (`ShopBodyDesign.Build` has no booster cards, Unity's Store items none), so boosters come from bundles, the
  Daily Reward and the level's own offers; the bottom menu's selected tile is 1.28 of its place wide
  (`GameNavigationDesign.NavButton`, the owner's word of that day). Every popup's close is the owner's red round close (`Decor/close-round.png`, the picture of 2026-12-14, `OwnerPictures.CloseRound`, slot
  `ui.close.round`; the drawn stand-in `UiRaster.RoundClose` after Squeeze Pop's, tokens `close.*`), drawn by
  `Kit.RoundButton` / `UiKit.RoundIconButton` for `ui.close`; the other icon buttons keep the game's controls; the owner's
  blue "i" (`info-round.png`) is kept for a later info place. Home has no milestone teaser
  under Play ("N levels to reward"; `HomeLook.ShowsTeaser`, the owner removed it on 2026-12-13; milestones stay; Play and the plaque
  came down into its row, Unity's free booster right of the plaque). Home has no falling
  petals and Settings no switch for them (the owner removed both on 2026-10-06; older saves' `homePetalsOn` is ignored).
- The guided spotlights (spec 005 FR-035, the owner, 2026-10-05): `GuideTour` (kit) decides the onboarding's steps
  (Level 1's arch and forced first tap; the first level that starts with a pod's tiles out of reach, Level 2; each
  booster's forced demo at its unlock, Return's once a pod waits) and `Spotlight` lays them out (a scrim with soft holes,
  a ring, a parchment bubble, a hand); the playtest draws them with `GuidePainter`, Unity with `GuideOverlay` (a raycast
  filter lets taps through only inside the holes). A booster's guided use is free (no charge, clean-clear kept, analytics
  `source` `demo`; spec 001 FR-042 as amended). Mechanic and variant demos keep their cards.
- The clearing styles (spec 005 FR-038, the owner, 2026-10-06; recipes in `contracts/look.md` §6.12): the board clears in
  one of ten styles, presentation only. The kit's `ClearStyles` (the styles, the free pair by level, one trip time
  `TripSeconds` split into each style's legs (Colony Flow's ants' walk, 0.11 s a cell, a pod's walkers 0.30 s apart, since the owner's video of 2026-10-08), the walkers' line from each arch) and `ClearLook` (each frame's walkers,
  restores and flights as an `FxList` of items in cell units) are drawn by the playtest's `ClearPainter` and Unity's
  `ClearFxView`, so both builds and the Store's previews (`ClearPreview`; `Kit.ClearingPreview`, `ClearPreviewView`)
  show the same thing. Munchers is the free style and plays on every level (`ClearStyles.Default`, `ForLevel`; the owner,
  2026-10-11); Blossom, Fireflies, Bubbles, Pushers, Fireworks, Head Bonk (2026-11-04), Ninja and Paper Plane
  (the owner's picks of 2026-12-24, `ClearTricks`; the third shown, UFO, is a draft in `ClearStyles.Drafts`, `--clear-drafts`) and Confetti Parade are board cosmetics bought once for Petals from L40 on the Store's
  Animations tab (`ClearingService`; Remote Config `economy.price.clearing`, the save's `clear.<name>` and
  `cosmetics.equipped.board.clearing`), and a chosen one plays on every level. The rules' clear stays at each trip's
  end; `LevelAnimator` and `TimelinePlayer` keep the same schedule. The walkers are the classic ones only (the owner,
  2026-12-19: «оставляем классик», Settings' «Walkers» with its Creatures and Heroes of 2026-11-04 removed, their code and
  preview mocks too; an older save's `settings.walkers` is read and ignored): Head Bonk alone takes the cube into the
  walker's hands (`ClearHands`), and the act after the clear is `ClearStyles.Linger` (`ClearStyles.Use`, 1.0 s for Bonk,
  else 0.6 s).
- The clearing sounds and haptics (spec 005 FR-042, 2026-10-07; recipe in `contracts/look.md` §6.16): each style plays
  its act's soft textures at the moments its look draws them and its collect with each tile's clear, a pod's collects
  climbing a ladder of ten C-major-pentatonic notes (`ClearSounds`, `ClearLadder`; all synthesized by `ToneSynth.Clear`,
  no audio assets), and one micro haptic a tile (`HapticPattern`: transients where the phone renders them, a short pulse
  with amplitude control, nothing on a phone that can only buzz). `FeedbackPolicy` (engine-free, shared by both builds)
  spaces the sounds, keeps at most five starting within 0.2 s and a tile's tick 90 ms clear of the last pattern, in real
  time. Unity plays them through `GameFeedback` / `Haptics` (iOS: `Assets/Plugins/iOS/BloomlingsHaptics.mm`), the
  playtest through `PlaytestSound` (a SoundPool); the Store's previews stay silent. `dotnet run --project
  playtest/preview -- --sounds` writes every clip as WAV with a listening schedule to `playtest/preview/out/sounds/`.
- The four loading screens (the owner's word of 2026-12-23: "Loading... and three animated dots ... a hero appears on some
  neutral background in some pose, then another loading, another hero; simply make 4 loadings and switch them"; look.md §6.28)
  replaced the lotus loader and iris in the full playtest: Sprig with his bag, Bloom jumping, Drop sitting, Twig with a fist up
  (the kit's `HeroLoading`, frames of the large takes `win-*`), each on calm hills of its own colour with "Loading" and three
  hopping dots, in turn (`LoadingTurn`, `loading.txt`), at the launch (with the logo and a bar) and between screens (Play, the
  way Home after a win), fading in and out. The screen under one is drawn ahead for its pictures and the loading waits for them,
  6 s at most, 2.5 s while the painter makes other things (`DesignApp.PrepareUnderLoading`; `DrawingAhead`: nothing on it may start); everything but the hero and the logo is
  plain shapes, so it never holds the phone's page (`LoadingScreenCheck` on every preview run). Preview frames 1, 44–47,
  832–838, `--loading-motion`. Unity keeps the lotus (next note) until it is ported.
- The idle acts of Home's bubbles (the owner's word of 2026-12-23: "work on the idle animations of all the bubbles; super small,
  just catching the eye a little; Heart Week's chest, say: a glint over the heart and the wings flap once, and that is all; and so
  from time to time"; then, the same day: "a touch more animation, slightly; and not all of them should glint; a little individuality";
  look.md §6.29): in the full playtest every bubble has one small gesture of its own in the character of what it shows, 1–1.7 s long
  (the kit's `BubbleIdle.Acts`: the TV shakes its head, the acorn somersaults, the snail pulls its eyes in, the hen pecks), its whole
  picture and its parts together, no two alike, and only Heart Week's heart, the pirate's gold and the dinner's candles shine; then it
  rests; the bubbles take turns, one act about every 0.85 s, a bubble's own again after 8 s or more (`BubbleIdle.Since`), never
  neighbours in a row. A bubble with a reward
  waiting plays every 6 s with a small hop (No Ads and the offer as the rest). The constant bob and the calling wiggle are gone, and
  Earth Day's globe hops a little lower than it did. The moving parts are cut from the owner's pictures into one sheet (`Decor/bubble-idle.png`,
  `BubbleIdleSheet`, `tools/home-bubbles/bubble_sheet.py`, its README), drawn at rest too by the playtest's `BubbleIdles`; a new
  bubble needs its parts there and its act, until then it nods. Preview frames 840–845, `--bubbles-motion [board|home]`; `BubbleIdleTests`.
  Unity is not ported.
- The lotus loader and the lotus iris (spec 005 FR-039, the owner's choice of 2026-10-06; recipe in
  `contracts/look.md` §6.13): the splash is the logo and the lotus on the parchment with a ring of petals filling as the
  game loads, then a round iris opens from the lotus on the first screen; the win's Next closes the iris, shows the lotus
  with "Level N", starts the next level under the cover (an interstitial that is due shows there) and opens on it (since
  the owner's word of 2026-12-18 the full playtest's win on the main run goes Home instead, below). The
  kit's `LotusIris` holds the layout and the timing; the playtest's `LotusPainter` and Unity's `LotusIrisView` draw its
  `LotusPose` (the cover is `UiRaster.IrisHole` scaled to the hole plus plain boxes round it, never rendered per
  frame); Unity's `SplashScreen` takes its progress from `Boot`, and `LevelTransition` sits on the Boot object.
  `tools/loading-gifs` (Python) renders the review GIFs of the concepts from the game's pictures.
- Purchases and touches (spec 005 FR-040, FR-041, the owner, 2026-10-06; `contracts/look.md` §6.14, §6.15): every
  purchase, for Petals or real money, asks the purchase confirmation first (the kit's `PurchaseConfirmation` and
  `ScreenLayout.PurchaseConfirm`; the playtest's `DesignApp.ConfirmPurchase` / `Kit.PurchaseCard`, Unity's
  `UiKit.PurchaseCard`); never spend Petals or start a store purchase without it. Pages that scroll register their lists
  (the playtest's `IPainter.Scroll`, Unity's `UiKit.Scrolls`): there a drag past `touch.slop` (10 dp, `TouchGesture`)
  never taps and a swipe turns the page. Preview frame 49 shows the confirmation over the Store's Animations tab. Since the
  owner's word of 2026-12-18 (the confirmation kept, "the box with the animation is small next to the popup"; on every
  confirmation "Cancel without outlines, without anything: a text button, so the player does not want to tap it") a
  clearing style's live preview takes the card's width (`ScreenLayout.PurchaseConfirm(..., pictureAspect)`,
  `PurchaseConfirmRegions.WideShare`, `Units`; `ShopCatalogDesign.ClearingAreaAspect`; the playtest's
  `DesignApp.ConfirmPurchase(..., pictureAspect)`) and Cancel (Close, Cancel request) is plain soft brown text
  (`Kit.TextAction` / `UiKit.TextAction`, `PopupDesign.TextAction`, slot `ui.button.text`) in both builds. Since the
  owner's mockup of the same day ("like this, only without the coins' pill n → y; our purchase button and the cross
  instead of Cancel"; the mockup is not in the repo) the confirmation is the popups' card (cream since 2026-12-22) 0.92 of the screen wide
  (`PurchaseConfirmRegions.WidthShare`; Unity's `UiKit.Card(..., widthShare)`) with the owner's sign over its top edge
  (`Decor/confirm-sign.png`, slot `ui.card.purchase.sign`, the title arched on it), the red round close over its corner
  instead of Cancel (it and the system back buy nothing), a glow of rays behind the picture (`UiRaster.PurchaseGlow`, slot
  `ui.card.purchase.glow`, clipped to the cream panel), the item's plain name with "×N" for a pack (`PurchaseOffer.Count`,
  `WithCount`, `purchase.count`; a booster's `EconomyService.PurchaseQuantity`), a note only for a state (no balance; without
  one no row, the button right under the name and the card lower, `PurchaseConfirm(..., note)`), and our green purchase
  button with the price, narrower, taller and in bigger letters than the Shop's (the owner's next word, "the button shorter,
  but taller and the text bigger": `ButtonShare` 0.58 of the card, `ButtonUnits` 172 u, `ButtonType` 74 u; Unity builds the
  card again when the note comes or goes); "Cancel request" stays as the text action only while a server request is pending
  (`ScreenLayout.PurchaseConfirm(..., link)`, `Link`). Preview frame 55 shows a Return pack "×3" bought in a level.
- Current hero sources (owner approval, 2026-10-17): TwigHeroV2 is the permanent Twig identity; source ZIP, rig,
  aligned accessories and rebuild: `tools/heroanim/models/twig-v2/README.md`. Modeling / texture references including
  the bald base: `tools/heroanim/references/twig-v2/README.md`. SprigHeroV2 is the new modular Sprig preview:
  `tools/heroanim/models/sprig-v2/README.md` (13 fitted items; stock HairLeafy, never bald in game; scarf garment fits).
  BloomHeroV2 is the accepted modular Bloom: `tools/heroanim/models/bloom-v2/README.md` (15 fitted items;
  stock HairPetals, never bald; two interchangeable scarves, knitted scarf garment fits). DropHeroV2 is the accepted modular Drop; its final FBX handoff, fitted parts and source records are in `models/drop-v2/`.
  **The 3D-hero Wardrobe is out of the game (the owner, 2026-12-09): "remove it all, keep it in the repo".** Its outfit
  items, prices, shelves, equipping, saved outfit slots, outfit frames (1240 PNGs), kit data, screens, tests and add-on
  bakes are in `archive/wardrobe-3d/` (its README says what bringing it back needs). Heroes always show their stock look:
  the eight frames of `tools/heroanim/stock-heroes.json` (a front and a Home view per family; the kit's `StockHeroArt`),
  stock Twig in the Acorn Hat; the bald base is for modeling only. The bottom menu keeps its Wardrobe place, a "New
  looks are coming soon!" page in the locked page's look (`wardrobe.soon_message`; in the full playtest since 2026-12-20 the
  place opens Home's "My Glade", below, the page only while the team is not in); the profile's frames and badges stay
  (`WardrobeService` / `CosmeticCatalog` now hold profile items only). `node tools/heroanim/bake.mjs` refuses; the
  models, references and family bake records stay as provenance. Sprig modular-base generation reference:
  `tools/heroanim/references/sprig-v2/README.md`. Warm brown eyewear / Panama materials: `tools/heroanim/twig-v2-look.json`.
  Meta screens use static 2D renders plus breathing; skeletal actions / action selection remain separate future work.
  Old model meshes, motion libraries, prototype helpers and the old Hero lab are removed from the current tree. The three Twig
  avatar IDs, medal and solo / group fallback art use V2. L2000 mosaic is deliberately unchanged by owner request.
  The owner's Blender project remains the sole editable master; no second maintained `.blend`.
  Home layers and backgrounds remain recorded in `tools/heroanim/layers.json` / `backdrops.json`. Runtime remains
  strictly 2D: PNGs / JPEGs only, no source ZIP, FBX, GLB, model, scene or camera in the game. Frames load on demand
  into a bounded cache. Mandatory art verification: `node tools/heroanim/check.mjs`.
- The heroes on Home, their skins, poses and animations from now on: the owner's regulation of 2026-12-17
  (`product/design/Bloomlings-home-heroes-and-animations-v3.md`, Russian, v1.2 of that day; "the rule for future animations, poses,
  heroes and skins, the heroes' places on Home and their characters"). Each skin has two pictures, Wardrobe V3 (front, eyes
  on the player) and Home Pose V3 (one standalone pose with its character, support point and props); V3 proportions (the
  head with hair about 70–73 % of a standing hero's height); an alpha PNG 1024 × 1024 and a chroma PNG 864 × 1536 (blue
  #0144BD, Drop on green #01B040), nothing of the scene baked in. One Kling AI take a skin holds its three actions in a fixed
  order, 01 Idle (rest on Home, repeatable), 02 Special (the skin's own act) and 03 Joy (also played once, straight from the
  Home Pose, on the win screen by the hero shown there in the skin the player set on Home), each starting from the Home
  Pose and returning to it before a still pause; the clips are cut inside the take's real still frames and a tap on a hero
  opens a small menu of its actions, the chosen one playing once (a busy hero takes no new one). Home
  places one to four heroes by the game's schemes (solo, diagonal, triangle, diamond) at their support points, far ones
  first, re-laid out when the team changes; the acceptance checklist is its §7. The win screen (its §9, the owner's word of
  that day) shows only heroes set on Home, one a win in its Home skin playing its Joy, drawn at random and weighted by
  freshness: each hero has a release number (the four base heroes 0, the four coin heroes 1, each event's hero the event's
  turn, 2, 3, ...), within the team each newer release weighs twice the one before (3 base + 1 event hero: 40 % and 20 %
  each), none more than two wins running; ×2 and the run are starting values, and the release number is to be added to every
  hero when the heroes' assets go into Unity (until then all weigh the same). It is the plan for the coming work and
  brings back a Wardrobe of hero skins (out since 2026-12-09, above). Twig's slingshot frames (2026-12-17) are the first take
  made this way: the chroma key, a take not ending on its first pose and frames asked for without holding the phone's frame
  are in `tools/slingshot-skins/prepare_twig_frames.py` and `SlingshotPhysicsScreen.Sling`. The first piece is built in the
  full playtest (the owner's mockup "My Glade" and his twelve skin takes of 2026-12-17: each hero's everyday skin, its
  Valentine's and its Easter's; then his seven of 2026-12-18, Sprig's planet and surfer, Bloom's mimosa, tulips and sun hat,
  Twig's beach, Drop's flamingo, so 5, 6, 4 and 4 skins, the cards narrowing as the mockup's; a skin without a front picture
  showing its Home Pose on its badge and card;
  `tools/home-team/README.md`): Home shows the team the player set (`HomeTeamScreen`, the kit's `HomeTeam`,
  `HomeTeamLineup`, `HomeTeamLook`, `TeamHeroPlayer`, `HomeTeamWin`; saved in the data folder's `home-team.txt`) by the
  mockup's schemes on Play's top, each on its take's Home Pose, its Idle by itself every 6–11 s, a tap opening its card
  (its Special and its Joy on the dark glass with two blue pills, the owner's choice E1 of five card looks and four button
  looks kept as a library, `HomeTeamScreen.CardLook` / `ButtonLook`, the sheet of all of them `--team-cards`); the bottom
  menu's Wardrobe opens "My Glade" over Home from any page (the owner's word of 2026-12-20: "what the Looks bubble does,
  do on the menu's Wardrobe button, and hide the bubble, but keep in Settings a way to bring it back"; `DesignApp.Navigate`,
  `TeamReady`; the coming-soon page only while the team's takes are missing), wearing the "!" until opened once
  (`HomeLook.WardrobeNews`); the Looks bubble (`Decor/bubble-looks.png`, the right column's bottom, calling the same way;
  the owner's word of 2026-12-17: "remove Change look, changes only through the bubble") is hidden until switched on in
  Settings (`HomeBubbleSwitches.HiddenByDefault`): everything
  leaves Home but the garden, the badges, the heroes larger with the selected one in its glow and ring, the panel with Swap
  (then a tap on the hero to swap places with; the team keeps each hero's place in the diamond, `HomeTeam.PlaceOf`, fewer
  heroes standing nearest their own places), Remove (never the last), the skins, Cancel and Done, every button Done's pill
  in another colour (`Decor/ui9-pill-blue.png`, `ui9-pill-red.png`, `tools/home-team/pill_colours.py`; the owner's word of
  2026-12-17), changes gliding 0.33 s; the win shows a hero of the team playing its Joy once
  (`HomeTeamScreen.WinHero`, `EndCards.Stand`). The takes are cut by `tools/heroanim/import-hero-video.mjs --config
  tools/home-team/takes.json` into `playtest/herovideo/team-*.webp` (lossy WebP 85, the owner's choice of 2026-12-17; the
  painters hold such frames in their own bounded cache), a take with `"preprocess"` first through the owner's offline pipeline
  of 2026-12-18, `tools/home-team/preprocess.py` (cadence analysis, DIS optical-flow in-betweens for takes of about 12 motion
  samples a second, the actions found and brought to the Home Pose, a lossless processed take, reports in
  `tools/home-team/reports/` and side-by-side previews; `tools/home-team/README.md`) and `HomeTeamTakeData.cs` (keyed by the key colour's
  share of a pixel, the half-clear edge in the figure's own colours: no dark outline, the owner's word of 2026-12-17); preview frames 560–570,
  `--team-motion`; `HomeTeamTests`. Since the owner's word of 2026-12-22 ("I want to compare the 3D model beside the one we have
  now, and their animations; put it on Home as the fifth") a fifth hero "Sprig 3D" stands beside the video Sprig: the owner's FBX
  (`tools/home-team/model3d/`, its README) rendered offline to `playtest/herovideo/team-sprig-3d-*.webp` in the takes' format
  (`HomeTeamModelData.cs`; no model at runtime), added and removed in "My Glade" as the others, its card with a third button, Wave
  (`TeamSkin.WaveKey`, `HeroVideoAction.Wave`); five stand in two rows (`HomeTeamLineup`), an older saved team gets it switched on;
  a comparison until the owner decides, preview frames 555–557. Live 3D heroes wait for the full move to Unity (the owner, 2026-12-22: "not now"). Unity keeps the stock heroes until it is ported.
- The profile page (spec 005 FR-037, the owner, 2026-10-05; after the reference game's): Home's avatar opens it (no
  bottom menu), and its "Edit profile" card picks the avatar, frame, badge and name. The owner's 14 avatar pictures are
  opaque 384 px JPEG in `client/Assets/Bloomlings/Art/Avatars/Resources/Avatars/` (`AvatarCatalog`: four free, ten for
  Petals at 300 / 600 / 1200, Remote Config `economy.price.avatar*`; the four free ones the owner's standard avatars of
  2026-12-18 under the same ids, written by `tools/profile-motion/prepare.py`, no longer by `tools/heroanim/pack-current-heroes.py`), shown in a rounded-square clip
  (`IPainter.PushClipRound` with a radius, Unity a `Mask` on a `UiKit.RoundRect`) that fills the avatar's whole disc
  inside a thin ring; the avatar has one border, the icon buttons' wooden plate or the shown frame in its place, never
  both (the kit's `AvatarLook`; the owner, 2026-10-06). Every icon button
  (Settings, Pause, close, back, the pencil, ‹ ›, the Daily Challenge) and the speed pill is a rounded square, a cream
  face raised on that wooden plate (`Kit.RimmedIconFace`, `Kit.RaisedPlate` / `UiKit.IconFace(..., rim: true)`,
  `UiKit.RaisedPlate`; `GardenLook.IconRadiusShare`, `IconRimShare`; FR-044, below); they were circles. The owner's four
  standard frames of 2026-12-18 ("the standard free frames and avatars: replace all the free ones with these, remove the
  old ones from the game"; `frame.orange`, `frame.pink`, `frame.blue`, `frame.green`, `Decor/frame-<colour>.png`, still
  pictures, the kit's `ProfileFrameMotion.Standard`) are the cosmetic catalog's first `free` items: everyone's from Level 1
  with no save entry (`WardrobeService.Owns`), listed first in the Frame tab; with none chosen or earned the orange one is
  worn (`WardrobeService.Shown`, the playtest's `ProfileFrameMotion.Default` on a page's avatar). They replaced the five
  frames the game drew (Wooden, Leaf, Flower Wreath, Stone, Golden Ribbon: `ProfileFrames`, `UiRaster.ProfileFrame`,
  removed from the catalog and the code; a save that chose one wears the orange) and the illustrated wooden frame a page
  showed with none chosen. The owner's animated avatars and
  frames of 2026-12-18 ("animated avatars, add them to the game and to the profile to choose; animate the frames
  separately, with our own means"; `tools/profile-motion/README.md`): four free animated avatars after the four defaults
  (`AvatarCatalog`'s `*_motion`, `MotionFrames` 72: a Kling loop closed seamlessly by `tools/profile-motion/prepare.py`,
  3 s at 24 frames a second, `playtest/herovideo/avatar-<id>-NNN.webp`, the first frame the still JPEG; `Kit.AvatarArt`
  plays them: since the owner's word of 2026-12-17, "they stall, play them every couple of seconds", each plays its loop,
  rests 2 s on its still and plays again, each in its own turn, `AvatarItem.MotionPhase`, and a page showing one or a
  moving frame keeps drawing at the calm rate without a tap, `Kit.MotionDrawn`; the second pair of that day, Drop with his
  sprout and Sprig with his bouquet, makes six), and four free frames after the drawn five, the owner's pictures Royal Hearts,
  Bunny Trail, Morning Dew (Earth Day) and Spring Breeze (March 8) (`frame.royal_hearts`, `frame.egg_trail`,
  `frame.earth_day`, `frame.march_8`; `Decor/frame-royal-hearts.png`, `frame-egg-trail.png`, `frame-earth-day.png`,
  `frame-march-8.png`) moved by the game after the owner's notes (the kit's `ProfileFrameMotion`, the playtest's
  `Kit.OwnerFrameMotion`: Royal Hearts' shine, glow and three sparkles in 6 s, Bunny Trail's ears and ten hopping paw prints
  in 8 s, and one keyed particle in 8 s, `FrameParticle`, `ParticleAt`, `ParticlePicture`: Morning Dew's dew drop swelling on
  a leaf and falling to the vine, Spring Breeze's petal spinning from the bow along the edges to the tulips); after them the still Summer Shore
  (`frame.summer_fest`, a stand-in made by `tools/summer-bingo`: Summer Bingo, below); Unity shows the
  stills and the tinted frame until it is ported. The
  data is engine-free in `client/Assets/Bloomlings/Meta/Profile/` (`ProfileService`,
  `ProfileEditor`, linked into the playtest); the save keeps bought avatars in `cosmetics.owned`, the shown one in
  `cosmetics.equipped.profile.avatar`, the name and joining day in the optional `profile` section. The name stays on
  the device (the playtest asks with the system's text dialog through `ITextPrompt`, Unity uses a `TMP_InputField`);
  the three achievements (`Achievements`: Green Thumb, Picture Keeper, Daily Gardener, bronze, silver and gold from the save's counters) were the first; the lines of today stand on the achievements' own page since 2026-12-24 (Memory Lane, below). Layouts: `ScreenLayout.ReferenceProfile`, `ProfileEdit`.
- The volume look (spec 005 FR-044, the owner, 2026-10-08: "cells like cubes, but not cubes", buttons "as if laid on a
  volumetric plane"; recipe in `contracts/look.md` §6.18): the kit's `VolumeRaster.cs` (part of `UiRaster`, engine-free
  pictures lit from the upper left) draws every board tile as a soft cube (`UiRaster.Cube` through `Tile`'s board style:
  a rounded top over a front face, `CubeSide`; the icon on the top's middle, `TileLipShare`), the icon buttons', speed
  pill's and avatar's wooden plate (`ButtonPlate`), the cream face raised on it (`ButtonFace` in `RaisedFaceBox`, sunk by
  a press, `RaisedFaceSink`) and every brown glyph on a cream face raised (`RaisedGlyph`, `RaisedChevron`; its picture
  `GlyphPictureScale` larger than the glyph box, which Unity's `UiKit.RaisedGlyph` sets as the image's scale). The
  colors are the owner's pick (`PlateVivid`, `PlateDepth`, `FaceVivid`, `FaceWarmth`, half way between the review's 5a and
  6a). The playtest draws them with `Kit.RimmedIconFace`, `Kit.RaisedPlate`, `Kit.RaisedGlyph`; Unity with
  `UiKit.IconFace(..., rim: true)` (a picture face, `GardenButton.BuildPictureFace`), `UiKit.RaisedPlate`,
  `UiKit.RaisedGlyph` and `ProceduralSprites.ButtonPlate`, `ButtonFace`, `RaisedGlyph`, `RaisedChevron`. Flat 2D
  pictures only (constitution VII). Since FR-045 (below) every button stands on that plate, Play too.
- The popups after the owner's mockup (spec 005 FR-045, 2026-10-08: "rectangular with rounded corners", rows "like the
  buttons but without the rim", the sign "in the color we made", "every button the new ones, even Play"; recipe in
  `contracts/look.md` §6.19): a popup card (`Kit.Card` / `UiKit.Card`, the jam card, Unity's modal) is, since the owner's
  word of 2026-12-22 ("change it to the cream one everywhere"), the owner's cream card of Bloom Rewards
  (`Decor/bloomrewards-card.png`, `Kit.PopupFrame` / `UiKit.PopupFrame`, a scene or a glow inside `PopupDesign.Panel`; the
  offers in every look but the light rim, the purchase confirmation, Edit profile, the Scene Album's object sheet and every
  popup of the mini-games too; from 2026-12-13 it was the offers' orange frame, `Decor/offer-frame.png`,
  `PopupDesign.OrangeFrame`, kept for the mini-games' small cards, `garden-card.png`, and the design lab; pages, toasts and bubbles keep the wooden frame of
  the plate's laminate round a cream panel (`UiRaster.CardFrame`, `Kit.CardFrame` / `UiKit.CardFrame`; no sprig over
  its corners or its main button since FR-049)), its title on a wooden sign over the frame's top edge with the owner's
  lotus rising behind it and the close over the top-right corner (the kit's `CardLook`); every wooden sign is the
  laminate plank (`UiRaster.LaminateSign`, `Kit.WoodSign` / `UiKit.WoodSign`); every list row (Settings, Store,
  Leaderboard, the player's own row kept green) and the dev row's pills are a raised cream slab (`Kit.RaisedRow` /
  `UiKit.RaisedRow`), the Settings rows with their icons (`CardLook.SettingsIconOf`); every primary and secondary button,
  the jam's choices and the clearing cards' buttons are raised on the plate (`Kit.RaisedButton` / `UiKit.RaisedButton`,
  `UiRaster.ButtonPlate(w, h, share)`, `ButtonFace(w, h, set, share, gloss)`: 0.5 for the pills, 0.22 for the choices,
  the colored faces glossy). The rows take the lighter `GardenLook.RowCream` (`UiRaster.RaisedRow`), the card's body keeps
  clear of the frame (`ScreenLayout.Card`), and the finished picture on the win and in the Collection is drawn in the soft
  cubes too (FR-046). Since FR-047 (below) the booster tiles, tabs, cost pills and the pages follow too.
- Every row, rimmed button, page and frame in that look (spec 005 FR-047, the owner's audit request and page references
  of 2026-10-08; recipe in `contracts/look.md` §6.20): the Store, Leaderboard, Collection and profile pages sit in the card
  frame with the owner's flowers over its corners (`CardLook.PageFlowers`, `Kit.PageFlowers` / `UiKit.PageFlowers`, the
  bottom ones above the bottom menu); every row, cost pill, toast and pill is the raised slab (`UiRaster.RaisedRow(w, h, r,
  set)`, the own row `GardenLook.RowYou` in a green rim with flowers); the tabs (others in `GardenLook.Tan`), booster tiles
  and every "+", the Store's tiles and prices, the Petals pill, the HARD badge, Home's promo plates, the win's rewards, the
  guides' icons and the Daily Challenge's sun stand on the plate (`Kit.RaisedButton` / `UiKit.RaisedButton`, `square:` in
  Unity); the profile's stats and achievements, the outfit cards and the Collection's frames are tiles in a thin wooden rim
  (`Kit.FramedTile` / `UiKit.FramedTile`, `GardenLook.TileRimShare`, `CardLook.TileTop`) with `Kit.CornerFlowers` /
  `UiKit.CornerFlowers` (none in the profile's content since FR-049); the Wooden Frame is the plate's laminate. The family tabs keep their folder look and the Wardrobe its lighter panel and tabbed name card, as
  their references; wells and the guides' bubbles stay. The preview takes `--shape 19.5x9` for a quick look.
- The switches are the Settings mockup's (spec 005 FR-048, 2026-10-08, "the toggles volumetric too ... and so on"; recipe
  in `contracts/look.md` §6.21): the kit's `ToggleRaster.cs` (part of `UiRaster`) draws the track pressed into the row
  (`ToggleTrack`: on, green with a faint check in its left end; off, `GardenLook.TanDeep` with a faint leaf in its right
  end) and the knob as a round cream button (`ToggleKnob`, `KnobShare`), drawn by `Kit.Toggle` / `UiKit.Toggle` at
  `CardLook.SettingsToggleBox`; the Leaderboard's portraits stand on the plate and its offline names and scores are
  pressed-in grooves (`UiRaster.Groove`); the check badges are a glossy green ball (`UiRaster.Ball`) and the padlock badges
  the switches' knob.
- The owner's batch of 2026-10-08 (spec 005 FR-049; recipe in `contracts/look.md` §6.22): every price that buys (the
  Store's Shop and outfits, the Wardrobe's outfit cards, the avatars) is the Animations tab's green button
  (`Kit.CostPill(..., button: true)` / `UiKit.CostPill(..., button: true)`); the win's plaque is the laminate sign; the
  locked Wardrobe sits in the pages' card frame with the corner flowers; the pedestal (`UiRaster.Pedestal`) is the soft
  stone of the owner's fountain (slab, ring and side blocks, no moss); the profile's content has no flowers; no popup and
  no popup's main button has the sprig (Home's Play, the win's Next and the milestone's Continue keep it); Edit profile's
  grid takes three columns where they come out bigger (`ScreenLayout.ProfileEdit`, `ProfileEditRegions.Columns`,
  `ContentUnits` for the host's card); the family names stay above the outfit panel (`Kit.FamilyTabParts`); and every
  owner background is shown a little blurred and darker (`tools/heroanim/backdrops.mjs`, above).
- The owner's Daily Reward of 2026-10-09 (spec 001 FR-055 as amended, spec 005 FR-050; recipe in `contracts/look.md`
  §6.23): five steps every UTC day, claimed in order (20 claimed as it is, 30 and 40 after a rewarded ad, 50 claimed, 80
  after an ad; Remote Config `daily.reward.step1`–`step5`), starting again from step 1 the next day
  (`DailyRewardService`; the save's `daily.rewardClaimed`). Until the rewarded ads pay, an ad step whose ad cannot show
  takes the ad's stand-in (`DailyRewardService.AdStub`; always in the playtest, which has no ads). The card
  (`DailyRewardCard`; `MetaCards.DailyReward` / `DailyRewardPopup`) lists the steps as rows from top to bottom since the
  owner's change of 2026-12-13 ("as in Squeeze Pop, in our design"): step 1 on its own row, steps 2–5 in a well along a
  progress track (check, the next one's star, knobs), each row its coin, amount and own button (the next one's green Claim,
  later ones the cream button greyed with a padlock, saying "Free" on a free step and Claim with the clapperboard on an ad
  step, the check alone once claimed; no tags). Since the owner's word of 2026-12-13 step 3 gives a booster charge to try
  (instead of 40) and step 5 its 80 and a charge of the booster used most, never Bloom Burst (`BoosterUsage`: the uses of
  the 14 days before today from the save's `stats.boostersByDay`, the two cheapest in turn below 5 uses, worked out once a
  day; `product/plans/feature-decisions-2026-12-12.md` §4.3.1; the server economy pays no boosters yet). It stays open as
  steps are claimed. Home never opens it by itself: its Daily scene wears the "!" (`ui.badge.alert`, `Kit.AlertBadge` /
  `UiKit.AlertBadge`) while a step waits and the card was not opened that day (`ShowsBadge`, the save's
  `daily.rewardSeenUtcDate`).
- Every rewarded ad is marked with the clapperboard and nothing else (spec 005 FR-051, the owner, 2026-10-10: "the
  clapperboard, everywhere", then "C": blue, so it stands out; recipe in `contracts/look.md` §6.24): a blue sticker, the
  same on every face (`GardenLook.AdMarkLayers`: the dark blue outline `ui.ad.outline`, the white under the stripes
  `ui.ad.base`, the striped clapperboard `ui.ad` in `set.blue`), drawn only by `Kit.AdMark` / `UiKit.AdMark`: before
  "Claim" on the Daily Reward's ad steps, on the win's ×2, before "Free" on the jam's free rescue and Home's free booster
  (`GardenLook.AdMarkPillShare` of the pill), faded on a greyed button (`AdMarkDisabledAlpha`), in both builds. Never a
  video camera, a ▶, or another color for an ad; a new rewarded placement uses `Kit.AdMark` / `UiKit.AdMark` too.
- The Scene Album (spec 007-scene-album, the owner's UX of 2026-11-02): a bottom-menu page in the Collection's place
  (`NavPlace.Album`, the owner's open-album icon `Icons/nav-album.png`), open from L27 (`system.album` in the roadmap, a
  locked place before). Each scene is the owner's layered pack (`Art/Album/Resources/Album/<scene>-background.jpg` and
  cropped object PNGs, catalog `Meta/Album/Resources/AlbumCatalog.json` from `tools/album/import_scene_pack.py`); an
  object opens when the published round level holding its picture is won (`AlbumService`, engine-free: binding by picture
  code, retroactive, scenes shown 30 levels ahead, opening by the owner's order of 2026-12-16 (`OpeningIndex`: the first
  scene with new pictures, a collected one whose reward waits, the one being collected, the last viewed), the
  one-time chest without a purchase confirmation, the save's optional `album` section with its own version). Since the
  owner's change of 2026-11-02 the medallions sit over a progress bar ("1 / 4" on it, the fill growing with the reveals)
  that runs into the scene chest (the owner's picture `Album/chest.png`, slot `ui.album.chest`): always in colour (the owner, 2026-11-02) while the scene
  fills, glowing and hopping when complete, the check ball once claimed; a tap opens its tooltip (the guides' parchment
  bubble) with the contents and, when ready, the green Claim; the chest is one grant of `AlbumService.Chest` (Remote Config
  `economy.album.chest.petals` / `.return` / `.slot`, 200 + 1 + 1; the old `economy.album.sceneReward` is gone). Layout
  and motion are the kit's `AlbumLook` (card contain-fitted, never cropped; locked layers greyscale at 82 %; alpha hit
  test; the bottom sheet and its lift; colour return; snap; the bar, the chest's states and its tooltip); the playtest's
  `AlbumScreen` and Unity's `AlbumScreen` / `AlbumArt` reuse the header, the raised ‹ ›, the card frame, the primary
  button, the check ball, the groove, the green face and the alert badge (the menu's "!" while a reveal or reward is new).
  Preview frames 271–276 (276 the chest's tooltip). Since the owner's notebook of 2026-12-16 («нужно поменять дизайн
  альбома», pictures and mockup in `tools/album/source/notebook-2026-12-16/`, prepared by `tools/album/prepare_notebook.py`)
  the full playtest's page is the kit's `AlbumNotebook`: the owner's notebook (its middle stretched, the rings laid on its
  cover) with the scene's name and "i / N" over the scene with round corners, the medallions (a new picture's pulsing), the
  bar and the chest; the owner's turn arrows over its sides (green where it turns, cream at its ends) with a red dot while
  new pictures lie that way (`AlbumService.NewsBefore` / `NewsAfter`); at the header's right All Scenes' blue button with
  the red count of new pictures (`NewCount`), opening All Scenes: every scene on cards two to a row (the scene in colour,
  "n / 4" on a lime pill, "N NEW" on a red ribbon, a green line and the check or the waiting chest once collected and seen,
  the owner's padlock on a scene past the window, `IsAvailable`), a tap opening the album on it; the book back to the page
  (`control-scenes-v4.png`, `control-book-v4.png`; tokens `ui.album.pill`, `pill_line`, `done`); a turn turns the page over
  (the owner's word of 2026-12-16, «надо сделать анимацию перелистывания»; spec 007 FR-023): in `AlbumNotebook.TurnSeconds`
  (0.62 s) the top sheet's bottom right corner lifts and the fold (`AlbumNotebook.Fold`, `PageFold`) sweeps over to the
  rings, the folded part its mirror image as the page's back (`ui.album.page_back`, `page_fold`, `page_edge`), the next
  scene under it, a turn back the same in reverse, all flat 2D clips and mirrors (the playtest's `AlbumScreen.Turn`); preview
  frames 520–526 on an album of eight scenes made for them, `--album-motion` the turn's video frames. Unity keeps the earlier card until it is ported. The Collection is switched off,
  not deleted (ballast, `product/OPEN_QUESTIONS.md`): its screens and data stay, wins still record its pictures.
- After a win, Home (the owner's word and video of 2026-12-18: "after the rounds we go to Home, not on; the player then
  starts the next level from there, and gets what he earned for the bubbles, the challenges and so on, with animations of
  getting them and of their spreading over the bubbles"): in the full playtest the win's button on a level of the main run
  says Continue (`home.continue`; `ILevelEnd.NextLabel`; Heart Week back to its map and an event's pictures keep theirs)
  and, after the milestone card where there is one, `DesignApp.HomeAfterWin` gives every mini-game its tokens for the win at
  once (plan §1.1: Normal 1, Hard 2, Super Hard 3, the kit's `MiniGameTokens`; the prototype has all seven open, so acorns,
  shovels, nectar drops, drops, Ladybug Match's leaves, Lucky Mushrooms' baskets and Rooftop Romance's hearts) and shows a loading screen on the way to Home, where the hand-out plays
  (`HomeReward`, the kit's `HomeRewardFlight` timing it from the loading gone, the playtest's `HomeRewards` drawing it, slot
  `ui.home.reward`): Play's "Level N" turns to N + 1 with a burst of the profile frames' sparkles and a pop, the bar's
  token pops out over Play with "+1" and flies into the bar's left picture (the bar's fill waiting for it), each mini-game's
  token pops out in a fan over Play with "+k", hovers, and flies in an arc into its bubble, which pops in a burst with a
  "+k" purple pill beside it for a while (about 5 s in all; Home stays usable meanwhile). Unity still goes on to the next
  level until it is ported.
- The level's finale is dark (the owner's word of 2026-12-23: "propose variants of the level's finale; make it minimal; the level's
  picture must go; keep the hero with the animation; remove the pause button", then his own idea, "darken the screen strongly, show just
  the hero, confetti and a button with the reward", and of the six shown: "Finale dark is excellent. We use it"): the playtest's
  `WinLooks` (`WinLook.Dark`, the default of `WinLooks.Shown`) on every round level: the level darkens to 86 % (its board fading out),
  confetti shoots from both lower corners, a hero of the team plays its Joy in a soft light, and the green button carries the coins
  counting up ("Continue" where a win gives none, an event's picture); nothing else, no Pause. A milestone's "Level N"
  stands on the same screen, its coins in the button's sum (no second card; no frame, badge or boosters since the owner's word of
  2026-12-27, Bloom Rewards, below), and the system back does what the button does
  (an event's picture is left for Home). The hero is about twice as tall as on Home (hero and button a seventh smaller since
  the owner's word of 2026-12-27), so each take has a large cut of its Home Pose and
  Joy with a smoothed edge (`playtest/herovideo/win-*.webp`, `HomeTeamWinTakes`, the importer's `--win`, `tools/home-team/README.md`; the
  3D Sprig keeps his frames), asked for ahead while the board clears, as the light and the button are (`HomeTeamScreen.WarmWin`,
  `WinLooks.WarmDark`; the preview's `WinLoadingCheck` plays the finale with its pictures late, as on a phone: it must never hold the
  page). The other five stay a library: Stage, Home, Button, Board, Circle; `Picture` is the win of spec 005, which the preview's legacy levels keep. Preview frames 820–831,
  `--win-looks Stage|Home|Button|Board|Circle|Dark` writing a look's video frames. Unity keeps the win of spec 005 until it is ported.
- The round statistics (the owner's word of 2026-12-18: "statistics of the rounds played, kept on the phone always, restored
  after a restart: the time of each level from start to end, a breakdown by level; every level, also the ones not finished
  and played again; whether I used boosters and which, whether I used x2; the level's number and whether it is Hard, Super
  Hard or normal"): the full playtest records every attempt at a round level (`RoundStatsHost`, from `DesignApp.Draw` and
  `RoundLevelScreen.Restart` / `ToggleSpeed`) into `round-stats.csv` in the app's data folder (the engine-free
  `client/Assets/Bloomlings/Meta/Stats/`: `RoundAttempt`, a CSV line read back by its header's names, `RoundStatsLog`,
  `RoundAttemptRecorder`): its start (UTC and local), set (main, Heart Week, an event), level, class, picture, board, pods,
  mechanics, which try at that level, how it ended (won when the win shows, restart, left, or closed: the attempt in play is
  written beside the log every second and when the app goes to the background, `round-stats-open.csv`, and recovered at the
  next launch), its time on a real monotonic clock (a level at rest draws no frames, so the app's own clock would miss the
  thinking) stopped in the background (the activity's `OnPause` / `OnResume` → `DesignApp.Suspend` / `Resume`), split by
  what the screen showed (the interval between two frames going to the earlier one) into paused (a card, the jam's card),
  introduction, and the playing time's thinking (nothing running), busy (running with a move open) and forced waiting
  (running with none) and the automatic tail (the owner's plan of 2026-12-18, §6 and §8), with the x2 time and the
  background apart, the launch (`session`) and the APK's build, the first tap, the last command,
  the rules' win, taps, jams, each booster's uses (guided demos and the jam's rescue marked), bridges and channel exits, and
  the x2 button's presses. Settings' "Stats" beside Privacy policy opens its card (`RoundStatsCard`, `Overlay.RoundStats`, slot
  `ui.stats`): the totals, every attempt newest first a page at a time, Share (the whole CSV through the phone's share sheet,
  `IShareText`, the APK's `ShareText`) and Clear (a second tap within 3 s). Unity does not record them yet.
- Home's bubbles in Settings (the owner's word of 2026-12-19: "many bubbles, I'd like to control what to switch on, which
  bubble; in Settings a list with a switch, not in small letters; Settings may scroll"): in the full playtest the Settings card
  grows to the screen and its body scrolls (`DesignApp.SettingsScroll`, 0 on opening; the scroll bar `ui.scrollbar` at its
  right; what scrolls out of the body takes no tap), and under its buttons "Bubbles on Home" lists every bubble Home would
  show now (`MenuCards.BubbleChoices`, `HomeScreen.AllBubbles`: the left column from the top, then the right), each a row as
  big as Sound's with its picture on the bubbles' disc (slot `ui.settings.bubble`), its name and a switch, the whole row
  taking the tap. A bubble switched off leaves Home (`HomeScreen.Bubbles`), its column closing up (the Looks bubble kept at
  the right's bottom); a win's tokens for it fly nowhere. The switches live in the data folder's `home-bubbles.txt` (the
  keys switched off, a line each; `HomeBubbleSwitches`), every bubble on until switched off but the Looks bubble, off until
  switched on (its line "+looks"; the owner's word of 2026-12-20, the menu's Wardrobe opening "My Glade"). Preview frames
  740–742. Unity keeps its Settings until it is ported.
- The plan for the mini-games, events and the main game's pace (the owner's v0.1 of 2026-12-18, Russian, "our plans for the
  future, how the mini-games should work in concept; we will come back to it and carry it out bit by bit"):
  `product/plans/minigames-events-and-pace-2026-12-18.md` (the four mini-games, ideas 05–24, the big seasonal events, the
  pace and attention budget, the economy hypotheses deferred until the round statistics are in, the data to collect and the
  technical split). An idea in its catalogue is not a task until the owner asks for it; its numbers are examples, not
  balance. Its addendum 02 after the second playtest (the owner's of 2026-12-18, "the second version of the mini-games' rules
  and roadmap"): `product/plans/minigames-playtest-02-2026-12-18.md` (the HTML prototype `Bloomlings_Playtest_02.html` it
  names is not in the repo). The eight modes tried stay for design (05 Ladybug Match, 09 Lucky Mushrooms, 10 Flower Pop,
  11 Bloom Merge, 12 Water Ways, 16 Butterfly Catch A loop and B shaped net, 20 Bloom Journey, 23 Bloom Makeover), and for
  them its rules win over the catalogue's; 22 Tree of Life is deferred and 06 Honey Rush dropped. Its binding design rule:
  every mini-game has its own animated passage between stages in its scene (the result, the next goal and the nearest
  reward, then play at once; no popup with a lone Next but in technical prototypes; the passage spends no resource; the
  outcome fixed and credited before the show, so re-entering or skipping never pays twice), with its §2 rhythm (0.8–1.4 s
  between small stages, 1.5–2.5 s a new map or chapter), §4's six storyboard frames, and first ideas for Garden, Slingshot,
  Drops and Nectar (their rules unchanged).
- The weekly mini-games (the owner, 2026-12-13; `product/plans/minigames-and-hero-rewards-2026-12-13.md`): four in turn,
  Tuesday to Friday. Twig's Slingshot is a playable prototype in the full playtest: Home has one slingshot bubble
  (`ui.home.bubble.minigame`, the owner's `Decor/bubble-slingshot.png`; the owner's word of 2026-12-14) opening Slingshot+
  (below); the precomputed `SlingshotScreen` stays for its frames: its rules are the engine-free
  `Meta/MiniGames/SlingshotGame.cs` (precomputed falls, no physics: glass 1 hit, clay 2, crates 3; what stood over a
  broken item falls, glass breaks, clay cracks, crates hold; deterministic, `SlingshotGameTests`), the look the kit's `SlingshotLook`; rewards are shown, not credited; preview frames 363–366.
  Its physics twin «Slingshot+» (`SlingshotPhysicsScreen`) runs real 3D rigid bodies
  since the owner's word of 2026-12-14 (plan §4.7: struck things must tip back off the table and fall "in all 4
  directions", big dense stacks in the middle, bigger elements; the owner chose "volumetric shapes", constitution 1.4.0):
  `Meta/MiniGames/SlingshotPhysicsGame.cs` on Jitter2 2.15.1 (MIT, `SolveMode.Deterministic`, single-threaded fixed
  steps), only under `BLOOMLINGS_PHYSICS3D` (preview, client check, Android playtest, the balance tool; Unity would use
  its own 3D physics). The contract `SlingshotPhysicsVolumes.cs` holds the axes (cells; x along the 5.4-cell table, y up,
  z away from the viewer), the one fixed view (`PhysicsView`: since 2026-12-22 10° from above through a gentle camera of 28°, the owner's «Точно делаем с перспективой», constitution 3.1.0; `CameraDegrees` 0 is the parallel view before it; the view plane U, V, `Project`, `Unproject`, a tap's `Ray`), each
  kind's size and solids (`PhysicsVolumes.Parts`: box, cylinder, frustum, sphere, ellipsoid, roof and, since 2026-12-21, turned
  profiles and ellipsoids cut flat; the physics' colliders) and the stage poses (upright, lying along, lying end on with the top to the
  viewer, turned). 22 kinds in four classes (`SlingshotPhysicsItems`: glass, porcelain and fruit pop at one hit, clay (pots
  and bricks) and wood crack at two, tin, rubber and wool never break, stone (mossy slab, post, boulder and grey stones)
  neither; the owner's word of 2026-12-14 "round; jars of different sizes, stones, bricks": jars in three sizes and stones
  from a pebble to a big one, a piece's span being a plank's or slab's length or a jar's or stone's size, the boot with a
  round toe), no number on an item, the table done once it is empty; stages are piece lists round the table's middle
  (`PhysicsItems.Place`: each set down touching what it stands on), since the owner's words of 2026-12-21 and 2026-12-22 ("the things must be stacked in packs, in several
  levels, layers, rows"; then, with recordings of a reference: "nearer to reality; the table an object, not a picture; two tables in
  a level; review our things or stack them more logically, so it looks organic") a stage stands on one table or two
  (`PhysicsBoard`, `PhysicsStage.Boards`: each its place, size, height and turn) and is built of the building set in whole units of
  0.64 (`PhysicsSet`: block, beam, barrel, churn, jar, planter, toadstool, gable, each in the stage's palette with a raised emblem of
  the four families, the toadstools' caps red with white spots on every table, `SlingshotFormsSet.cs`): the jam shop (21 things), the pyramid (28), two stands (31, one higher and turned),
  the bridge over two tables (37), the arcade (43) and the castle (48) (`SlingshotPhysicsSetStages.cs`), each held to stand awake
  without moving, on a tilt and after a knock; the 22 kinds' six packs of 2026-12-21 are a library (`SlingshotPhysicsTables.cs`,
  `fair` in the tools), the set's eight drafts another (`draft`); a set kind is painted by the game (the owner may give pictures on
  the templates in `tools/slingshot-skins/set-templates/`, his choice open); about 7 acorns on the first table to 14 on the last for a
  casual player, never three (the measured balance and what makes a good table: `tools/slingshot-physics/README.md`; any change to a
  table, a collider or a shot constant is measured again there); the physics game starts with two acorns (`SlingshotPhysicsGame.StartAcorns`; the owner's word of 2026-12-15:
  levels are to pay more later, the test button adds ten). A tap on a thing aims at a view-plane point (nobody pulls the band, the owner, 2026-12-14): Twig
  winds up (`SlingshotWindUp`; the owner's frames `Decor/twig-sling.NN.png` with `twig-sling.json`, `TwigSlingAnimation`;
  since 2026-12-16 the owner's video of Twig from behind shooting it, 74 frames (the video's 73 but its still frames 1–6,
  and 7 interpolated back to rest), since 2026-12-22 played at 60 a second from frame 6 with the held draw left out, the canvas at half
  size, the release at frame 40 (0.32 s after the tap), `tools/slingshot-skins/prepare_twig_frames.py`; the frames due and ahead are asked for without holding the phone's frame (`ITransientPictures`:
  the phone's painter keeps its last complete frame, shows its loading ring and stops the page's clock while a picture is
  missing), a frame not decoded yet leaving the last one on the page (`SlingshotPhysicsSession.TwigShown`); the
  still of 2026-12-15 (`TwigSlingAnimation.Still`, `prepare_twig.py`) is pulled back a little over `WindUpSeconds`; without
  either his stock frame and a drawn band). Since the owner's word of 2026-12-22 ("about a second, and the second one can be shot", not waiting
  until everything has fallen) the shots go over each other (`SlingshotPhysicsShots.cs`, the kit's `SlingshotPhysicsTaps`): Twig is ready 0.9 s
  after a tap (`SlingshotPhysicsLook.ReloadSeconds`) whatever still falls, a tap before that waits, one at the most, the latest
  (`SlingshotWindUp.Next`); a tap on a moving thing follows it and strikes it where it has got to, else what is left at the point, and with nothing
  there no acorn is spent (`Renew`); the combo counts on over quick shots (`ComboKeep` 1.4 s); a hurry costs a casual player about 7 % more
  acorns, a shot with the tables to itself is unchanged. At the release the
  acorn leaves the pouch, strikes half a second after the tap and is a heavy body of the world (`SlingshotPhysicsAcorn.cs`): the engine
  decides the shot, no added pushes; it strikes the tapped thing first, goes on with what it has left into the next row and springs
  back; a pop bursts in place, no blast; hard knocks between things break glass and crack clay; hollow things weigh as shells, round ones have a
  rolling resistance (`PhysicsRolling`), friction and bounce go by pair; a run of shots ends once everything stands still with
  no acorn in the air or on a table (nothing waits for it). What leaves the tables, off any edge, is off
  at once for the rules (`Off`) and falls on into a world of the ground's own (`SlingshotPhysicsGround.cs`, `Fallen`, `SpentAcorns`):
  it lands on the earth behind, under or before the table in view, breaks or lies there and fades; pieces fall and lie too. The page (the kit's `SlingshotPhysicsLook`) has its own header
  (the owner's blue info button at the top left opening its explainer, below, since 2026-12-15; the How to play card,
  `Overlay.MiniGameInfo`, is kept for comparison, frame 377; the owner's red round
  close at the top right doing what back did; the owner's logo about 1.5 times bigger between them; the time to Friday's
  end on a pill under the bar since 2026-12-16) over the checkpoints' progress bar (Home's channel and fill; the kit's
  `SlingshotPhysicsCheckpoints` on the game's checkpoint track, below: each table's own reward, the owner's booster icons and the
  coin, two at a time, the last cleared one first, scrolling left by one as the next table comes on, the game's purple chest
  fixed at the bar's end for the last table; since the owner's word of 2026-12-15 the bar 40 % taller with each reward's count
  over its icon, "×1", "50", a Coin Rush's "60m", and no reward card), and puts the table across the page's width, Twig with
  the slingshot and the acorns under it (instead of the acorns' plaque: the owner's sack of acorns by the slingshot,
  `Decor/slingshot-acorn-sack.png` cut out by `tools/slingshot-skins/prepare_sack.py`, with the count written over the acorn
  on its front, the kit's `AcornSack`; the drawn pyramid `AcornStack` stands in),
  over the owner's meadow of 2026-12-22 («Попробуй ее как фон в рогатке», after the fair's big tents stood in the way of the
  things; `Decor/slingshot-background.jpg` from `tools/slingshot-skins/source/scene/background-spring-meadow.png`, `prepare_scene.py`), its
  painted horizon on the camera's (`SlingshotScenePictures.Backdrop`, `SlingshotPhysicsLook.HorizonY`, `PhysicsView.HorizonV`; 200 rows of its own sky added for
  tall phones; a new background needs its horizon's row there), on it the game's patch of trodden earth and one sun with cast shadows
  (`SlingshotPhysicsSun.cs`, `SlingshotFormsBoards.Ground`), the tables as forms (`SlingshotFormsBoards.cs`: a plank top with a painted
  band, one turned leg, a foot; the owner's tablecloth pictures of 2026-12-14 kept unused, the drawn garden the stand-in); since the owner's request of 2026-12-15 ("more volumetric, cartoon realistic,
  natural textures", no black outline; the owner's reference measured) everything is drawn as textured
  triangles from the one fixed view, turned, culled and ordered far to near (`SlingshotPhysicsVolume`, `IPainter.Triangles`; Android's
  `drawVertices`, so the playtest needs Android 10). Since 2026-12-21 every kind is a whole form (`IVolumeForms`): turned profiles,
  lofts, bent tubes, slats, boxes and balls (`VolumeModelBuilder`, `SlingshotPhysicsFormBuilder.cs`) in painted sheets of true
  materials (`SheetPainter`, `SlingshotPhysicsSheets.cs`: grain and end grain, clay, porcelain, tin, rubber, stone, brick, moss, wool,
  jam), their light in the vertices with the neighbours' shade (`SlingshotPhysicsFormLight.cs`), soft edges in the surface's own
  colour and no outline (`SlingshotPhysicsFormDraw.cs`), one mesh a form; the recipes are the playtest's `SlingshotFormsTable.cs`
  (jar, bottle, cup, plate, vase, apple, pot, honey pot, watering can, can) and `SlingshotFormsYard.cs` (crate, plank, birdhouse, keg,
  ball, yarn, boot, slab, post, boulder, stone, brick, the acorn), each kind in several looks: a table's things take the look
  their neighbours wear least, a thing that carries is closed (a lid on a crate, no flowers in a pot), a struck one shows its damage;
  the owner's jar labels and lids (`Art/MiniGames/Resources/Slingshot/`, themes Spring and Valentine, `SlingshotPhysicsSkins`, the
  skins plan product/plans/slingshot-skins-2026-12-14.md) stay on the jars under the same light. What breaks is cut from the form as
  drawn (`SlingshotPhysicsShards.cs`, wood along its boards with splintered ends in `SlingshotPhysicsShardBoards.cs`,
  `SlingshotPhysicsBreaks`), what was in it tumbling out. While nothing moves the picture is kept (`IRetainedDrawings`). A picture or a
  form first asked for in a shot would hold the phone's frame, so a table's are made while the one before is played (`Session.Warm`,
  `Prepare`; the first one's on an idle Home) and an effect's colour goes in the vertices of the one white picture
  (`SlingshotPhysicsArt.SoftBlob`): after changing forms, tables or effects `--slingshot-ahead` must exit 0. Review tools
  (playtest/README.md): `--slingshot-tables`, `--slingshot-film` (u from 0 to 5.4), `--slingshot-lineup`, `--slingshot-check`,
  `--slingshot-looks`, `--slingshot-breaks`, `--slingshot-time`, `--slingshot-play` (a casual run on film), `--slingshot-scene 28` (order and
  taps), `--slingshot-drafts`, `--slingshot-camera <degrees>` before any of them; debris `SlingshotPhysicsDebris` (kit) and `SlingshotPhysicsArt`
  (playtest); bots
  `SlingshotPhysicsBot` and the balance tool `tools/slingshot-physics`; `SlingshotPhysicsGameTests`,
  `SlingshotPhysicsVolumeTests`, `SlingshotPhysicsFormTests`, `SlingshotFormsYardTests`, `SlingshotPhysicsLookTests`, `SlingshotPhysicsSkinTests`, `SlingshotScenePicturesTests`,
  `SlingshotPhysicsCheckpointsTests`; preview frames 367–377 (373 the volumes sheet, 376 the jars' pictures, 377 the How
  to play card), `--twig-motion` writing two shots' video frames and `--slingshot-motion` two shots at each of the six tables (`--slingshot-motion quick` a
  player in a hurry at three of them).
- Sprig's Garden, the second weekly mini-game (the owner's mockup and pictures of 2026-12-15: "the logic as in Battleship: the
  player opens the beds, and under them are shapes, gems; for now as in Tetris; collect shovels and dig by tapping a bed";
  plan §4.9): Home's garden bubble under the slingshot's (`ui.home.bubble.garden`, the owner's `Decor/bubble-garden.png`) opens
  `SprigGardenScreen` (`Overlay.MiniGameGarden`). Its rules are the engine-free `Meta/MiniGames/SprigGardenGame.cs`
  (`SprigGardenGameTests`): six gardens (`GardenStages`, each its own size and shape since the owner's word of
  2026-12-15, "different sizes, so it is more interesting": 5 × 4 with two shapes, a narrow 4 × 7, a wide 7 × 5, the mockup's
  7 × 6 with L, T, O, S, a tall 6 × 8 and 8 × 8 with six; a bed one size in every garden, fitted to the biggest,
  `SprigGardenGame.FitColumns` / `FitRows`, so a small garden is small on the page), each hiding its tetrominoes placed from its seed (`SprigGardenGame.Place`, xorshift, never on each other nor
  side by side), a tap digging a bed for one shovel (no bomb and no radar: the owner's word of 2026-12-15, "without the scanner
  and the bomb"); a shape found once all its beds are dug, a garden done once all are; two shovels to start, the shovel with
  none left giving ten more on a tap (its green "+", the prototype's test); each garden a checkpoint of the game's bar
  with its own reward and the chest (the slingshot's `SlingshotPhysicsCheckpoints`), rewards shown, not credited. The page (the
  kit's `SprigGardenLook`) is the mockup's: info, the owner's logo (`Decor/garden-logo.png`) and close; the bar with each
  reward's count and the time left; the Find: panel on the shovel's card with the garden's shapes as silhouettes turned as
  they lie on the beds (the owner's word of 2026-12-16; `SprigGardenLook.FindWell`, `ShapeBlocks(beds, box)`), a found shape's
  gems lifting off the beds after its glow, flying one after another into its silhouette and plopping in, the slot then popping
  with the check (`FlightStart`, `FlyBox`, `Plop`, `SlotPop`; the bar and the passage wait for the landing,
  `SprigGardenSession.LandedAt`); the beds
  in the owner's wooden frame (`Decor/garden-frame.png` as a 9-slice) with the owner's soil tiles (`Decor/garden-tile.png`)
  dug with the owner's trowel since his word of 2026-12-22 ("a small animation of digging the bed with the trowel"; the kit's
  `SprigGardenDig`, everything a function of the seconds since the tap, 0.92 s in all; the playtest's `SprigGardenBeds.cs`; slots
  `ui.minigame.garden.dig`, `ui.minigame.garden.pit`): it swings back and stabs in (0.125 s), the crust cracks, the blade levers up a
  clod and throws it over a seam onto a bed with no open gem, never onto the frame (`Landing`), where it falls to crumbs (0.61 s); a
  pit with the tile's own rim stays and a gem, a clear crystal in the shape's colour since 2026-12-23 (the owner's choice "look 3", no longer a candy block;
  `Decor/garden-gems.png`, `SprigGardenGemSheet`, `tools/sprig-garden/gem_sheet.py`), hops out of the earth
  (0.42 s; a shape counts as found at `GemOutAt`, 0.52 s); taps never wait, any number of beds dug at once; `SoundCue.Dig` comes with
  the blade, the gem's `Clear` as it hops out; the pictures are the sheet `Decor/garden-dig.png`, cut from his tile, frame and trowel
  by `tools/sprig-garden/dig_sheet.py`, which also writes `SprigGardenDigSheet.cs`; a found shape glowing; the owner's shovel (`Decor/garden-shovel.png`) at the bottom with its count on a card
  (the offers' purchase card: the orange frame round a cream panel with a light well, the frame without its corner flowers,
  `Decor/garden-card.png`, the owner's word of 2026-12-15; `SprigGardenScreen.Card`); over the owner's garden (`Decor/garden-background.jpg`); its (i) the explainer. `tools/sprig-garden/prepare_garden.py`
  cleans and cuts the owner's pictures (originals and the mockup in `tools/sprig-garden/source/`); `SprigGardenLookTests`, `SprigGardenDigTests`;
  preview frames 480–488, `--garden-motion`, `--garden-dig <dir> gem|plain|crowd` (60 frames a second).
- Bloom's Nectar, the third weekly mini-game (the owner's mockup and pictures of 2026-12-16, "the next mini-game, Nectar"; plan
  §1.5, §4.10: Wordle with ingredients): Home's nectar bubble under the garden's (`ui.home.bubble.nectar`, the owner's
  `Decor/bubble-nectar.png`) opens `BloomNectarScreen` (`Overlay.MiniGameNectar`). Its rules are the engine-free
  `Meta/MiniGames/BloomNectarGame.cs` (`BloomNectarGameTests`): six recipes (`NectarRecipes`: three places of four
  ingredients, then four of five, five of five and five of six; each secret from its seed, `BloomNectarGame.Secret`, an
  ingredient at most once or twice), each a checkpoint of the game's bar with its reward and the chest; a tap on a tray
  ingredient puts it in the row's first empty place (`Put`), the take-back tile undoes the last (`Undo`), Mix marks a full
  row for one drop (`Mix`, `Compare`: Wordle's marks, green in its place, yellow in the recipe elsewhere, grey not in it, a
  doubled ingredient lighting only as often as the recipe holds it); two drops to start, a tap on the empty drops giving
  ten more (the prototype's test); rewards shown, not credited. The page (the kit's `BloomNectarLook`) is the mockup's:
  info, the owner's logo and close, the bar and the time left, the owner's jar standing on the owner's wooden frame
  (`Decor/nectar-frame.png`, a 9-slice) with "Guess the nectar recipe!" on the cream pill, the places (one size in every
  recipe, the latest mixes shown with the row being filled under them, `BloomNectarLook.Shown`; a put pops in, a mix's
  places turn over one after another, `Flip`; tokens `minigame.nectar.*`), the tray of the recipe's ingredients on the
  owner's plank (`Decor/nectar-tray.png`; the owner's twelve `Decor/nectar-ingredient-*.png`; one known not in the recipe
  fades), Mix and the drops (the owner's bottle with the count); the recipe guessed, the jar hops and sparkles and the passage
  follows (below); its (i) the explainer. `tools/bloom-nectar/prepare_nectar.py` cleans and cuts the owner's pictures
  (originals and the mockup in `tools/bloom-nectar/source/`); `BloomNectarLookTests`; preview frames 490–496.
- Droplet Drop, the fourth weekly mini-game (the owner's mockup and pictures of 2026-12-16, "the last mini-game"; plan §1.6,
  §4.11: Drop's drip, a pachinko of leaves): Home's drip bubble under the nectar's (`ui.home.bubble.droplet`, the owner's
  `Decor/bubble-droplet.png`) opens `DropletDropScreen` (`Overlay.MiniGameDroplet`). Its rules are the engine-free
  `Meta/MiniGames/DropletDropGame.cs` (`DropletDropGameTests`): six lanes, seven rows of leaves (six on the lanes' middles and
  five between them in turn, `DropletBoard.HasLeaf`), six pots of 5, 10, 20, 50, 20 and 10; a tap on a lane lets a drop fall
  for one drop (`Drip`), each leaf and the pots' rims sending it half a lane left or right by the game's seeded random
  numbers (`DropletBoard.Fall`, worked out at the tap, the outer leaves only inward), its pot's points added at once;
  milestones of 100 to 1000 points (`DropletBoard.Milestones`, about forty drops from the middle lane) each a checkpoint of
  the game's bar with its reward and the chest; two drops to start, a tap on the empty drops' card giving ten more (the
  prototype's test); rewards shown, not credited. The page (the kit's `DropletDropLook`) is the mockup's: info, the owner's
  logo and close, one bar (the owner's word of 2026-12-16, "two progress bars on top, do it differently"; the points left to the
  next milestone on the bar by a drop, one number going down as they land, `PointsLeft`, the owner's later word of that day)
  and the time left, the owner's branch with a
  drop hanging over each lane (swaying, regrowing after it fell), the owner's leaves (leaning in turn, a struck one
  wiggling), the owner's pots on the owner's plank with their points (the 50's gilded), a falling drop hopping from leaf to
  leaf and diving into its pot's opening behind the front lip, thinning as it slips in (`DropAt`, `Dive`, `Mouth`), the pot
  squashing and springing up in a fading wobble, a light behind it (gold behind the 50), a crown of water standing up round
  the back of its mouth and a spray thrown up in a fan (`Squash`, `Burst`, `Crown`, `CrownDrop`, `Spray`; the owner's word of
  2026-12-16, "now the animation of the landing in the pot"); its "+N" pops out of the splash and flies as a drop up into the bar's
  fill end (`Pop`, `Fly`, the owner's word of 2026-12-16: "the +50 must fly beautifully as a drop into the progress bar and
  fill it, so the player sees where they go and why"), splashes there, and the bar and its plaque count up with it
  (`Counted`, `DropletDropSession.ShownPoints`); the passage once the count crossed a milestone (below); the drops' card at the bottom (the garden's card); its (i) the explainer.
  `tools/droplet-drop/prepare_droplet.py` cleans and cuts the owner's pictures (originals, the plainer background kept to
  swap in and the mockup in `tools/droplet-drop/source/`); `DropletDropLookTests`; preview frames 500–508, `--droplet-motion`.
- Ladybug Match, a fifth mini-game (the owner's pictures and preview of 2026-12-18, "we make the mini-game"; catalogue game 05,
  addendum 02 §3): Home's Ladybug bubble under the drip's (`ui.home.bubble.ladybug`, the owner's `Decor/bubble-ladybug.png`)
  opens `LadybugMatchScreen` (`Overlay.MiniGameLadybug`). Its rules are the engine-free `Meta/MiniGames/LadybugMatchGame.cs`
  (`LadybugMatchGameTests`): five layouts (`LadybugStages`: 2 × 3, 3 × 4, 4 × 4, 4 × 5, 4 × 6, the catalogue's sizes, so 3 to 12
  pairs; each laid out from its seed, `LadybugMatchGame.Layout`), each a checkpoint of the game's bar with its reward and the
  chest; a tap turns a leaf card (`Flip`): the first of an attempt needs a leaf but spends none, a pair stays open and costs
  nothing, a miss costs a leaf and is held up 0.8 s, then turns back (`Missed`, `Conceal`); from the second layout a golden pair
  (the star) shows every card still down for 2 s with taps waiting, the found pairs staying open; five leaves to start, a tap on
  the empty leaves' card giving ten more (the prototype's test), and a win's tokens (`MiniGameTokens.Leaf`) give leaves too;
  the layout on stays as it is when the page closes (kept in memory while the app runs); rewards shown, not credited. The page (the kit's
  `LadybugMatchLook`) after the owner's preview: info, the owner's logo and close, the bar with "Stage n/y" and the time left,
  "Find the pairs · n / m", the cards as big as the layout lets them over the owner's theatre (the owner's leaf back, cream face,
  gold face for the star, sixteen pictures, a found pair's check popping in at its corner; a turn squeezes the card to its edge
  and back in 0.24 s), the leaves' card at the bottom (the garden's card); between layouts the owner's curtains of that day
  ("the passage between the levels will be through the curtains; the curtains must show the next reward too, and a caption
  so the player understands"; his LM_Curtain_Demo.html, no popup): the last pair seen, the theatre's two curtains
  (`Decor/ladybug-curtain-left.jpg`, `-right.jpg`) closing over the whole page from its sides in 0.7 s with the demo's easing (his 0.52 s
  slowed on 2026-12-23), after what the layout gave was seen at the bar,
  on them the running ladybug bobbing, "Scene N", "Next reward" over the reward on a round medallion with its count and "Find
  M pairs to win it!", the next layout laid under them, then opening in 0.7 s on it, playable at once
  (`HoldSeconds`, `Curtain`, `Doors`, `Prize`, `PrizeCard`, `PassageSeconds`); the bar fills to the checkpoint reached and
  scrolls on once they open; after the last layout the chest opens on the theatre's stage
  (`LadybugMatchStage`; the chests' openings, below), then Play again; its (i) the explainer. `tools/ladybug-match/prepare_ladybug.py` cleans and cuts the
  owner's pictures (originals in `tools/ladybug-match/source/`); `LadybugMatchLookTests`; preview frames 600–610,
  `--ladybug-motion`. Unity is not ported.
- Lucky Mushrooms, a sixth mini-game (the owner's pictures and preview of 2026-12-18; catalogue game 09, addendum 02 §3: "decide
  how much loot to take from one glade"): Home's Mushrooms bubble at the right under the Daily Reward (`ui.home.bubble.lucky`, the
  owner's `Decor/bubble-lucky.png`) opens `LuckyMushroomsScreen` (`Overlay.MiniGameLucky`). Its rules are the engine-free
  `Meta/MiniGames/LuckyMushroomsGame.cs` (`LuckyMushroomsGameTests`): the glades go round the HTML's 6, 9, 12 and 16 mushrooms
  with 1, 1, 2 and 3 snails (`LuckyGlades`), crystals of ×2, ×3 and ×5 and a booster or two, coins of 5 to 25 for the rest,
  laid out from the glade's number (`Layout`); one basket opens a glade (`Open`), its mushrooms then open for free (`Pick`):
  coins, a booster or a crystal go into the basket, a crystal multiplying its coins (an empty basket's from a base of 5, the
  prototype's rule the addendum leaves open), a snail closing the glade and losing only the basket; Take saves it (`Take`), the
  last safe mushroom by itself; Next lays out the next glade (`Next`); three baskets to start, a tap on the empty baskets' pill
  giving ten (the prototype's test), and a win's tokens (`MiniGameTokens.Basket`) give baskets too; the glade on stays as it is
  when the page closes (kept in memory while the app runs); no points and no quota, what is saved is the reward (shown, not
  credited). The page (the kit's `LuckyMushroomsLook`) after the owner's preview: info, the owner's logo and close, the saved coins
  and the baskets on dark pills, "Glade N", the snails among the closed mushrooms ("1 in 9") on the purple pill, before the basket
  the glade's possible finds, the mushrooms on their mossy stones (a tap lifts one off its find, which pops in), the owner's long
  basket with Twig's head over it (calm, laughing, sad) and the plate of what it holds, and the button (Open the glade with the
  basket, Pick a mushroom, Take N, Next glade); Take sends the coins flying into the saved coins, which count up (`Flight`,
  `Shown`); a snail shakes the basket. Next glade closes the owner's rock walls over the page (0.7 s, ease-in-out;
  the kit's `MiniGameDoors`, shared with Ladybug Match's curtains) with the next glade's sign on the owner's plate, icons only
  since the owner's word of that day ("remove the text, only the icons, a bit bigger, ×1, ×2 or the coins' amount; the snail alone
  at the very top, it is the antagonist, then the rewards in a few rows and columns"): the snail with "×N", under it the glade's
  loot (`LuckyMushroomsGame.Loot`: the coins' total, each booster ×N, each crystal ×factor) in rows of three
  (`LuckyMushroomsLook.SignCard`), and opens them on it, 2.75 s in all, no popup; its (i) the explainer. `tools/lucky-mushrooms/prepare_lucky.py` cleans and cuts the owner's pictures (originals in
  `tools/lucky-mushrooms/source/`); `LuckyMushroomsLookTests`; preview frames 620–630, `--lucky-motion`. Unity is not ported.
- Rooftop Romance, the Valentine's Bloom Makeover event (the owner's Rooftop_Romance_Full.zip of 2026-12-18, "Bloomlings · Rooftop
  Romance v1": a terrace for 14 February in 20 steps, his README and scene.json; catalogue game 23): Home's dinner bubble at the
  right under Lucky Mushrooms (`ui.home.bubble.rooftop`, `Decor/bubble-rooftop.png`, drawn from his layers, the time left on it)
  opens `RooftopRomanceScreen` (`Overlay.MiniGameRooftop`). The scene is the kit's `RooftopScene` (written from scene.json by
  `tools/rooftop-romance/prepare_rooftop.py`, never by hand: 862 × 1825, 33 layers in z order, each its picture, step, until, box,
  flip and contact shadow) shown by his rule (step <= progress and progress < until), scaled as a whole (`RooftopRomanceLook.Page`:
  the full width on a phone standing on the screen's bottom, the sky's top row over the free height; whole on a wider screen, its
  edges mirrored beside it), each layer stretched to its box (his "no preserve aspect") with its baked shadow (`Decor/rooftop-shadow-*`:
  the alpha in #431321 at 50 %, blurred and moved down by r). Its rules are the engine-free `Meta/MiniGames/RooftopRomanceGame.cs`
  (`RooftopRomanceGameTests`): the pieces built and the hearts; since the owner's word of 2026-12-19 ("the player chooses what to
  build: several hands at once; everything on the table depends on the table, the table on the rug, but a rug here and a rug
  there at once, the arch together with the cake cart"; his README's integer progress gave way) each of his steps 1–19 is a
  piece built when what it stands on is (`RooftopPlan.Requires`: the lanterns, both rugs, the arch and the cart from the start;
  the piano on its rug and its stool by it; the trees and the petals by the arch; the chairs, the table and the balloons on the
  big rug; the linen on the table and the desserts, the glasses, the bouquet and the candles on the linen; the evening lights
  with the lanterns; the surprise once everything else is), one purchase building the piece the player taps for its price
  (`Buy(step)`, a set of bits `Built`, saved as "built=", an older "progress=N" read as the first N); the README sets
  no prices or rewards, so the prototype's test data (`RooftopPlan`): 1–5 hearts a piece (60 in all), four chapters closing at
  the 5th, 10th, 15th and 19th piece built, a chest each, the last the grand chest (its prizes Heart Week's stand-ins, `RooftopRomanceLook.Prizes`,
  shown, not credited); five hearts to start, ten on a tap on the short hearts (the prototype's test), a win's tokens giving hearts
  (`MiniGameToken.Heart`, the seventh; the reward fan on Home closes up for more tokens, `HomeRewardFlight.FanSpread`); the
  progress and hearts kept in the data folder (`rooftop-romance.txt`), shown at once on opening (his "do not replay the
  sequence"). The page after the owner's notes and pictures of that day (his example screenshots; "I don't want the green
  button"): info, the title as a logo ("Rooftop" gold over "Romance" pink) and close; the pink bar with only chests on it (the
  base plan's "a bar with intermediate chests"; his blue chest with a heart for a chapter and his crowned red and gold chest at
  the end, `Decor/rooftop-chest.png`, `rooftop-grand-chest.png`), no plaque over it ("without the stage plaque"), one chapter's
  chest in view in the bar's middle, an opened one sliding out left and the next coming in (`RooftopRomanceLook.Track`,
  `ChestsInView`; "the bar is shorter, so one in view, it moves left when it opens"); a tap on a chest opens its tooltip (his
  screenshot: a cream bubble in a blue line under it, "N more pieces to earn:", the grand chest's "to finish the terrace and to
  earn:", "You earned:" once open, over its prizes joined by "+"; `RooftopRomanceLook.Tip`, a tap anywhere closing it); the
  hearts on a narrow cream plaque beside the bar (his heart, `Decor/rooftop-heart.png`); on every piece that can be built a white
  circle in a blue ring with his pointing glove (`Decor/rooftop-hand.png`; drawn stand-ins for the glove and the heart) and a
  dark pill with the heart and its price beside it, breathing and tapping each in its own turn, a tap building that piece (its
  price dimmed while the hearts are short of it; `RooftopRomanceLook.Markers`, `Anchor`: its objects' middle, the nearest one of
  a spread group, the night's over the town; a hand that would touch another moved to the nearest free place); the pieces that
  can be built faint in their places, breathing (the plan's sketch). A step's objects appear his way (0.48 s, 0.80 → 1.04 → 1.00 about (0.5, 0.96) of the box, from
  16 px up, ease-out; the linen fading in over the table as his demo does, the table going after; the night fading in over the
  day under every object in 0.95 s), the hand gone until they have (his "block re-spending"), the bar's window held meanwhile
  (`RooftopRomanceSession.StageFor`); a chapter's last step pops its chest ("Chapter N complete!"). The last step plays the
  finale (the owner's Makeover_Finale.md and his video of that night, `tools/rooftop-romance/source/`; the kit's
  `RooftopFinaleLook`, the session's `RooftopStage`): its purchase saves the spend, the step and the grand chest's right with its
  contents (`RooftopChest`, `RooftopFinale.Closed`) in one write, and only then the finale runs: the piece placed (0–1 s), the
  bar filled with a gold glint and the grand chest growing to 120 % and back, closed (1–2.5 s), the interface fading as the scene
  zooms in by 4 % (2.5–4 s), black in 0.4 s, held 0.2 s, the video's first frame in 0.4 s (4–5 s), then his video (241 WebP
  frames, `playtest/herovideo/rooftop-finale-NNN.webp`, since 2026-12-21 at the screen's width between black bars as Earth Day's; since his word of 2026-12-19 his 988 × 2092 take
  cut at 720 px wide, about 20 MB) with its sound (`playtest/audio/rooftop-finale.m4a`,
  the APK's asset, `audio/` in `AndroidAssetFiles`; `ISoundOut.Track`, a media player in `PlaytestSound` prepared off the UI
  thread; the frames follow its position, `ISoundOut.TrackSeconds`; the playtest has no music to fade) and Skip at the top
  right after 2 s (the system back does nothing in the first five seconds and skips once Skip shows; leaving the page or the
  app counts as Skip); its last frame held 0.5 s (on Skip, a missing video, one showing no new frame for 1.5 s, or leaving,
  the still with the heroes, `Decor/rooftop-finale-still.jpg`), then blurred (`rooftop-finale-blur.jpg`) and darkened by 60 %; the closed chest comes on in
  1 s in gold rays with "Event Complete!", "Tap to Open" waits for a tap anywhere; it shakes and bursts open in 1.6 s, its rewards coming out
  0.2 s apart, the most valuable last (500 coins, the boosters ×2 by price, then the two avatars: the owner's word of that day, "the final
  chest gives avatars too, to choose", the profile's Heart Princess and Heart King, `RooftopPlan.Avatars`), Collect waiting for
  an avatar; Collect credits them once under the key of the event's launch, the reward and the player (`RooftopRomanceGame.RewardKey`)
  through the engine-free `EventRewards`: the save's grant ledger entry (`PurchasesData`, idempotent by id) with the coins, the
  charges and the avatar owned and shown, in one save write, so that entry is the COMPLETED mark (a double tap, a retry after a
  failed write or a restart pays nothing again; a failed write leaves Collect with "Not saved yet" for a retry with the same
  key; a terrace file left at "opened" is completed from the ledger as loaded, once a launch); a server economy pays no event
  rewards yet, so there the chest completes with its rewards shown, not credited; then, since 2026-12-24, Home with the terrace's picture flying into the avatar
  (Memory Lane, below); the done terrace, opened again, has back and
  Watch Again (black, the video, back without the chest) and the prototype's Start over (the terrace built again; the launch's
  key kept, so its chest pays once; both take taps only once the chest screen has faded). Since the owner's word of 2026-12-21
  («даю скетч для руфтоп; там тоже добавь и поменяй кнопки навигации как у earth day») the page has Earth Day's footer (the red
  round back at the left, the time left in the middle, (i) and the magnifier at the right, `MakeoverEvent.HasFooter`, a dark rose
  band, `minigame.rooftop.band`) and his pencil sketch of the done terrace (`Decor/rooftop-sketch.jpg`,
  `tools/rooftop-romance/prepare_sketch.py`) in the same sketch card from the magnifier and on the first entry (frames 661, 662). The terrace's file is written whole, flushed and swapped in with a `.bak` read back when it
  is lost; a pick or an opening counts only once written. A restart before the opening finds the closed chest, after it the
  same rewards with Collect. The grand chest's
  tooltip shows its rewards and the two avatars, "1 of 2"; its (i) "How to play?" (frame 648). Tokens `minigame.rooftop.*`; `RooftopRomanceGameTests`,
  `RooftopRomanceLookTests`; preview frames 640–660 (660 the choice), `--rooftop-motion`. Unity is not ported.
  Since 2026-12-20 (the owner's second makeover, Earth Day, "reuse Rooftop Romance's functionality and logic") it is the first
  instance of a makeover framework: the engine-free `MakeoverPlan` (steps, prices, requirements on earlier steps, chapters with
  their own chests, the grand chest, the currency's start, test amount and save key, an optional cleanup step of item ids) and
  `MakeoverGame` (`Meta/MiniGames/MakeoverGame.cs`; `RooftopPlan` / `RooftopRomanceGame` its facades; a cleanup's first cleared
  item pays the step once, each tap clears one by id, the last builds the step, saved as `cleared=` and `cleanup=paid` only when
  non-empty, so Rooftop's file is unchanged), the kit's `MakeoverLook`, `MakeoverFinaleLook` (`MakeoverVideo`: a frame prefix,
  count and rate) and `MakeoverText` (the texts every event needs under its prefix, checked by `MakeoverGameTests`), and the
  playtest's `MakeoverEvent` (an event's data and hooks: its scene and its taps, anchors, logo, currency, chests, header extras,
  an overlay, back, first entry), `MakeoverSession` and `MakeoverScreen`; `RooftopEvent` and `RooftopRomanceSession` in
  `RooftopRomanceScreen.cs`.
- Earth Day, the second makeover event (the owner's packs of 2026-12-20, «это механика мейковера, мы делали со свиданием на
  крыше; переиспользуй функционал и логику, с новой идеей и ассетами»: the park for 22 April in 19 steps, his scene.json,
  Preview.html, Start / Steps / Final pictures and a sketch; `tools/earth-day/source/`): Home's globe bubble at the
  left under Flower Pop (`ui.home.bubble.earthday`, `Decor/bubble-earthday.png`, the owner's globe of 2026-12-21 «сделай это пузырьком
  и добавь мелкую анимацию баунса и раскрутки», 0.6 of the disc, `EarthDayLook.GlobeBox`, in its turn among the bubbles, crouching,
  hopping while it turns once round and squashing on landing, `EarthDayLook.Globe`, `--bubbles-motion`; the time left on it, calling
  while a piece can be built) opens `EarthDayScreen` (`Overlay.MiniGameEarthDay`, `DesignApp.OpenEarthDay`), the makeover framework's second
  instance: `EarthDayEvent`, `EarthDaySession` (`earth-day.txt` with its `.bak`, the finale's sound `earthday-finale`) and the
  engine-free `EarthDayPlan` (`Meta/MiniGames/EarthDayGame.cs`, test data: 1–5 shovels a step, what each stands on (the fence, the
  lawn and the water on the clean park, everything else on the lawn, the can and the lilies by the water, up to twelve hands
  at once, each moved clear of the others), chapters closing at the 5th, 10th, 15th and 19th piece with the owner's sprout, tulip, butterfly and Earth
  chests, the grand chest 500 coins and two of each booster, no avatars). The player collects and spends shovels (the owner's
  `Decor/earthday-shovel.png`): five to start, a win's tokens (`MiniGameToken.EarthShovel`, flying into the bubble), ten on a
  tap on none (the prototype's test). The scene is the kit's `EarthDayScene` (written by `tools/earth-day/prepare_earthday.py`
  from his scene.json, never by hand: 887 × 2260 since his taller parks of 2026-12-21 (EarthDayArt v6: the same park with 486 of
  sky added over it, every layer of scene.json moved down by it, `EarthDayScene.Sky`; his sketch keeps the park's 887 × 1774 under it), the morning, day and sunset parks, the objects and their shadows in z order,
  each step's `durationMs`) drawn by his Preview.html (`EarthDayLook`): step 1 is the cleanup, since the owner's word and his broom
  and bin of 2026-12-21 («слишком много тапать, лучше тапнуть 2-3 раза чтоб убрать все ... метла ... в мусорку») twelve pieces of
  litter in three piles by height (`EarthDayLook.Piles`), a tap on a piece (his ellipse of radii max(74, w × 0.72), max(66, h ×
  0.71)) sweeping its whole pile in one write (`MakeoverEvent.CleanupGroup`, `MakeoverSession.ClearGroup`; the first pile pays the
  step's price, the hand's price pill gone once it is paid): his broom (`Decor/earthday-broom.png`) popping in on the piece
  farthest from his bin (`Decor/earthday-bin.png`, on the lawn at the path's right, `BinBox`), moving onto each in turn with a
  swing and dust puffs, each piece flying in an arc into the bin, which bumps as it lands (`Broom`, `Flight`, `Bump`, `Puff`;
  under 2 s a pile, `SweepSeconds`, no tap and no hand meanwhile, `CleanupBusy`), the bin hopping away after the last pile
  (`Leave`, the step's appearance `CleanupSeconds`); the hand over the piece nearest the path's middle (`EarthDayLook.CleanupHand`) and, after a quiet 1.2 s and every
  3.2 s, his hint ring round it, cream in an orange glow); every other step's objects after their delays fading in over their
  first third while they grow from their pivots with a 9 % overshoot, the fence's boards dropping in and its rails stretching,
  the park's light and the wet pond fading over what they replace, the bud fading as the lotus opens. The pond's water from
  step 4 is his PondFlow shader baked offline into 96 overlay frames of a 6 s loop (`tools/water-flow/`, its README the
  principle kept for other animations: a shader's `lerp(c, W, v)` / `c (1 + v)` is exactly an alpha overlay; `playtest/herovideo/
  earthday-water-NNN.webp`), drawn over the wet pond's crop two neighbours cross-faded, asked for without holding the page.
  Since the owner's word of 2026-12-21 («шапка растянута ... поставить сплошной фон, убрать лого, наверху только прогресс и
  лопатки, инфо, лупу и крестик в футер ... ограничить до 3–4») the page is the kit's `EarthDayLook.Page` (`MakeoverEvent.Layout`):
  only the bar and the shovels' plaque at the top, standing on the park's sky up to the screen's top (no band since his next word,
  «разве не надо было убрать шапку зелёную, если картинки стали выше»), a footer with the red round back at the left instead of the
  red close (the owner's red round back with a curved arrow, `Decor/back-red.png`, `OwnerPictures.BackRed`, slot `ui.back.red`,
  `MakeoverScreen.BackButton`, `MakeoverEvent.DrawClose`; the owner's next words of that day), the time left in the middle and (i) and the magnifier at the right (`band`, `band_edge` and a soft shade
  on the scene, slot `ui.minigame.earthday.band`), no logo (`ShowsLogo`), the park as
  wide as the screen standing on the footer with at most 18 % of it (its sky) under the header (`MaxHidden`, else smaller with its
  sides mirrored), and at most three hands, the first pieces in the steps' order (`MaxHands`). The magnifier beside (i) (the owner's `Decor/earthday-zoom.png`) shows his sketch of the park done
  (`Decor/earthday-sketch.jpg`) in the owner's format of 2026-12-21: the page darkened, the sketch in a card of a wooden frame with a
  cream mat and a red pin on its top, a big outlined note under it (`MakeoverLook.SketchCard`, `MakeoverScreen.SketchCard`, tokens
  `ui.sketch.*`; fading in 0.3 s; a tap or back closes it), shown by itself on
  the first entry once (the game's mark `flags=sketch_seen`, `MakeoverGame.Flags`, written only when set, so Rooftop's file is
  unchanged). The title's logo (Earth leaf green over Day sky blue) stays for the bubble's sheet but not the page; the bar green; its (i) "How to play?". The last piece plays the framework's finale with his video (289 frames at 24 a second,
  `playtest/herovideo/earthday-finale-NNN.webp`, since the owner's word of 2026-12-21 at its own 1080 × 1916, about 36 MB: it had
  looked soft cut to 720 px and scaled 1.83 times; since his next words «в ширину без увеличения» and «лучше фулл затемнять, как в играх в кат сценах с черными барами сверху
  снизу» both events' videos play as a cutscene: whole at the screen's width, never enlarged past it nor cut, on black, a black
  bar above and under a 9:16 video on a taller phone (`MakeoverFinaleLook.Fit`, the playtest's `MakeoverScreen.Fitted`); `playtest/audio/earthday-finale.m4a`) and the grand chest credited once
  through `EventRewards`. Tokens `minigame.earthday.*`, slots `ui.minigame.earthday.*`; `EarthDayGameTests`, `EarthDayLookTests`;
  preview frames 780–799, `--earthday-motion`. Unity is not ported.
- Butterfly Catch, a mini-game (the owner's Butterfly_Catch.zip of 2026-12-19, his demo V2 with its README, shapes.json and
  pictures, and his brief «Полёт A+» of that day; catalogue game 16, variant B, the shaped nets): Home's butterfly bubble at
  the left under Ladybug Match (`ui.home.bubble.butterfly`, `Decor/bubble-butterfly.png`) opens `ButterflyCatchScreen`
  (`Overlay.MiniGameButterfly`). The field is his demo's 898 × 1751 units (`Meta/MiniGames/ButterflyNets.cs`: the throw area,
  the flight box with room for open wings, the insects' scales, the nets' outlines with `Contains`). The nets are the game's
  own since the owner's word of 2026-12-19 ("many nets of different shapes; maybe our own interpretation of the nets?"; his
  oval was drawn at a slant, his ten net pictures kept in `tools/butterfly-catch/source/nets/`): twelve shapes (his circle,
  oval, triangle, square and diamond, the addendum's long net, corner and cross, a hexagon, a heart, a star and a flower) in
  a fixed queue starting with the circle, each flat from straight above, a glossy tube for its hoop along its outline and a
  white mesh, in its own colour (`minigame.butterfly.net.<shape>`; the kit's `ButterflyNetArt`), on the tray standing on his
  handle (`Decor/butterfly-net-handle.png`). The rules are the engine-free `ButterflyCatchGame.cs` (`ButterflyCatchGameTests`): three
  meadows of 4, 6 and 8 butterflies with 1, 2 and 3 bees (the addendum's), laid out from their seeds; a tap throws the current
  net at once (the owner's word of 2026-12-19, "the throw by a tap, not a hold": no aim), spent at the tap
  (`ButterflyCatchGame.Release`), and catches the butterflies it holds where it lands (`Land`; since the owner's word of
  2026-12-20, "everything slows down on a throw and you can't miss; a bit of dynamics": the insects fly on while it flies,
  0.2 s, so a throw can miss) (two or more: 10 coins for each beyond the first, shown, not credited); a bee in the net frees the whole catch
  (his V2 README, the owner's "yes" of 2026-12-19); twelve nets to start,
  a tap on the empty stock giving ten (the prototype's test), a win's tokens giving nets (`MiniGameToken.Net`, the eighth).
  The flight is the A+ brief's `ButterflyMotion.cs` (`ButterflyMotionTests`), computed apart from the drawing in game seconds
  in fixed steps of 1/120 s (the time left over carried to the next frame, the drawn pose between the last two steps, so
  uneven, 30 and 60 frames a second fly the same meadow), on the page's own clock (`ButterflyCatchSession.Clock`: it stops
  under the explainer, while the page is closed and the app away): each insect its own timer along cubic Bézier legs, the
  next leg's first arm the mirror of the last one's when it fits (short arcs, long passes, hovering by an edge, a pair's
  brief approach, a turning arc first for a target far off the heading), inside the flight box;
  livelier than the brief since the owner's word of 2026-12-20 (faster legs and flaps, more fast arcs, shorter and rarer
  hovers and glides, bees faster with fewer hovers; `ButterflyFlightSettings`), and a meadow's chaos growing meadow by meadow
  (`ButterflyMotion.Chaos`, `ChaosFor`: a third, two thirds, full; the owner's word of 2026-12-20, "no chance to lose; the bee must
  fly into the net, a player never taps a bee; with the levels sudden moves, a butterfly stands then suddenly flies off fast, the
  bee too; a bit of chaos"): darts (a leg or the end of a hover turned into a short fast arc, reached almost at once), and at a
  throw (`React`) a bee near where the net lands darting straight at it, a butterfly near it dodging away (its own random numbers,
  so no chaos leaves the brief's flight as it was);
  the heading with the antennae forward, eased (`1 − e^(−14 dt)`), slowing before a sharp turn, kept when nearly still, never
  turning the long way round ±π; the wings' flaps (1.5–2 Hz calm, up to 3 Hz, each its own phase; width `0.76 + 0.24 cos`,
  the inner wing ×0.85 to ×0.65 on a turn, the right one when the heading grows), glides of 0.3–0.7 s with the wings open,
  altitude 0.92–1.05 over 4–7 s; `Contains` and `Throw` test the logical centre (the body's middle). A thrown net's show is
  the engine-free `ButterflyNetThrow` (the owner's word of 2026-12-19: "the net flies and on a catch shrinks as if it snapped
  shut, and the butterflies caught fly off into the progress bar"; `ButterflyNetThrowTests`), shared by the flight and the
  page: the net flies out of the tray in an arc (larger near its top, its shadow on the meadow) and lands on its point with a
  small squash (0.28 s since 2026-12-20), the insects under it then held where they are; a catch swells it a little and squeezes it with a
  twist almost to nothing (0.34 s to 4 % of its size, fading; the owner's word of 2026-12-19, "squeeze the net harder,
  almost to 0, and then they fly to the progress"), the butterflies squeezed in with it, a mint flash and a ring of
  sparkles popping where it shut (`ButterflyNetThrow.Pop`, slot `ui.minigame.butterfly.pop`), then they burst out of that
  point one after another along arcs into the bar (0.75 s each, 0.1 s apart), each to the place its arrival fills to, the bar's head glowing and the plaque counting as each lands; an empty net
  squeezes to nothing; a bee's net closes part way shaking and bursts open, the butterflies fleeing and the bee
  flying off angry (`ButterflyMotion.Capture`, `Free`, `ButterflyPose.InNet`, `ButterflyState.Held`). The next tap may throw
  once a net has landed. The page (the kit's
  `ButterflyCatchLook`, `ButterflyRegions`) is his demo's: his night valley, the plank with the title, back and (i), the bar
  with the meadows' purple chests and the red last one, the goals' plaque (the meadow, its butterfly, n/N), the insects with soft
  shadows (each wing narrowed round the hinge under the body, `SpritePart`; the bees' wings swinging, the bee mirrored flying
  left; clipped to the demo's field on a wide screen), a tap on the meadow throwing the current net there, the tray with the
  stock, the current net glowing and the next one coming into the hand; the nets thrown, the insects under them, the catches
  flying out and the caption drawn over the top and the tray (his demo's order); the plaque's count and colour and the bar's
  fill (`ProgressMotion`) following the catches as they reach the bar; the last butterfly landed, the meadow's chest opens first and what it gave is seen for about a second,
  then the passage pans by the picture's width to the next meadow (4.3 s in all, no popup; every second meadow his night mirrored, so the pan ends on the next one's picture) with the
  chest popping and its reward; the end the red chest's opening (below) and Play again; its (i) the explainer. A frame builds no string and the flight and the
  insects' drawing allocate nothing. `tools/butterfly-catch/prepare_butterfly.py` copies his pictures as they came (record
  `assets.json`; his README, shapes.json, the brief and the demo's code in `tools/butterfly-catch/source/`);
  `ButterflyCatchLookTests`; preview frames 670–682 (672 a net in the air, 673 squeezing shut, 674 a pair bursting out to the bar,
  681 landed, 675 a bee's net bursting, 680 the six colours' wings at their narrowest and on turns, 682 the twelve nets),
  `--butterfly-motion` (a play's video), `--butterfly-bench` (the A+ flight against his demo's periodic loop with fifteen
  insects at 60 and 30 fps: time and bytes a frame, no picture made a frame, 30 against 60 fps with a pause). Unity is not
  ported.
- Flower Pop, a mini-game (the owner's Flower_Pop.zip of 2026-12-19, "Bloomlings · Flower Pop · Японский пруд": his Flower_Pop.md,
  art, configs, logic.js, compose.js, test.js and his HTML demo; catalogue game 10; his word "use our navigation buttons from the
  game"): Home's Flowers bubble at the left under Butterfly Catch (`ui.home.bubble.flowerpop`, his `Decor/bubble-flowerpop.png`)
  opens `FlowerPopScreen` (`Overlay.MiniGameFlowerPop`). The rules are the engine-free `Meta/MiniGames/FlowerPopGame.cs`
  (`FlowerPopGameTests`, his test.js's cases): five by five pads, a flower his code (a type's letter and its reach 1–3, "." an
  empty pad), each type a byte mask of its rays (bit d for direction d, 0 up and clockwise by 45°; duplicates, an empty mask and
  directions outside 0–7 refused), his `plan` ported as `FlowerPopRules.Plan` (the water lands at 320 ms, a hit flower pops in
  170 ms and its rays leave 95 ms later, 120 ms a cell, through empty pads and flowers to their reach or the edge, a flower met
  popping with its own mask and number, hits taken by (time, cell), a popped one passed over); the first tap on a flower chooses
  it (free), the second waters it for one can, the whole chain for that can; six stages (`FlowerPopData`, written with his
  types and timing by `tools/flower-pop/prepare_flowerpop.py`: his play board, his mix and four more drawn by his rules in
  `tools/flower-pop/boards.py`, each cleared in no fewer than 3–5 waterings, no first tap clearing one), a chest at stages 2
  and 4 (purple) and the red one at 6 (test data: coins and boosters, credited once under its key through `EventRewards` before the
  wave shows it), five cans to start, a win's tokens giving cans (`MiniGameToken.Can`, the ninth), the empty can's tap giving ten
  (the prototype's test); the state written to `flower-pop.txt` in the data folder before a watering's show (with a `.bak`, as
  Rooftop Romance's), a restart showing the saved pond. The flowers are his parts composed by his compose.js's steps (blades
  turned d × 45°, slim ones for more than four rays, the colour multiplied in, the shine, the core with its shadow) into
  `Decor/flowerpop-flower-<letter>.png`, the number drawn by the game; his back and info are kept in `tools/flower-pop/source/`,
  the game's (i) and red round close in their places. The page (the kit's `FlowerPopLook`, `FlowerPopRegions`: his 900 × 1800
  units scaled evenly, the top hanging from the safe area, the can on its bottom, the pond between): his pond covering the
  screen, his title plank, his bar with the chests (his places at 303 and 488, the red one at 704) filling as stages clear
  (`ProgressMotion`), his plaque "Stage n/6 | flower | left", his pads with soft shadows and his two koi gliding under them, the
  chosen flower swelling in his breathing ring with his arrows along its rays, his can tipping as it waters; his drop arcs from
  the spout (320 ms, 270 units up), a hit flower swells and is gone with a ripple and a burst of his petals, his petals fly along
  the rays cell by cell, the count follows the pops; since the owner's word of 2026-12-20 ("slower, else it isn't clear what
  happened; spectacular, beautiful, addictive") a watering plays twice as slow as his times (`FlowerPopLook.ShowSlow`, the rules'
  times unchanged) with the drop's trail and splash, each pop's flash, the pads glowing as a ray reaches them, trailing petals and
  the chain's "×N" rising over each popped flower from the second on (slot `ui.minigame.flowerpop.chain`); a cleared pond brings the sakura wave 0.42 s after the last ray (3.2 s from the top down, his 2.1 s slowed on 2026-12-23, slowing in the pond's middle: turquoise foam on a rippling line, his petals along it, his plaque with the chest
  just won and its reward or the next stage and its chest; the next pond's buds opening row by row behind it, the top's plaque
  turning at the wave's middle; no Next button); out of water his plaque in the middle; the last stage's wave
  passes on under the red chest, which opens on a lily pad (below), then Play again; its (i) the explainer. `FlowerPopLookTests`; preview frames
  690–699, `--flowerpop-motion`. Unity is not ported.
- The mini-games' own passages between stages (the owner, 2026-12-23: "a custom passage made for this mini-game", then "for every
  mini-game that has none"; one draft of three chosen for each; no card and no Next button any more; plan §4.9–§4.11, §4.20):
  Sprig's Garden's earth slide (`SprigGardenPassage*`: the earth slides down over the page in one motion, a sign stands in it with
  "Garden N", the next reward and the shapes to find, a green beetle walks by, the trowel digs a trench and the next garden is
  there), Bloom's Nectar's flood (`BloomNectarPassage*`: the jar tips and throws a wide clear sheet of syrup aside, the page
  floods, the sign "Recipe N" comes up, the nectar drains), Droplet Drop's misted glass (`DropletPassage*`: the page mists over, a
  drop writes "Stage N", a clear window shows the next reward, a leaf wipes it all away) and Slingshot+'s bull's eye
  (`SlingshotPassage*`: a wooden target on ropes with "Table N", the old table gone into tall grass, the disc turns over with its rewards, Twig shoots it). Each is pure functions of the seconds since its first motion in the kit, drawn by the playtest's
  file of the same name; what the stage gave is shown at the bar first (the kit's `StageReward`, the playtest's
  `StageRewardView`, slot `ui.minigame.stage_reward`, the same in Slingshot+, Sprig's Garden, Bloom's Nectar, Droplet Drop and
  Ladybug Match: the fill reaches the checkpoint, a copy of its reward with its count comes off it, grows to 1.7, hangs 0.7 s, one
  to five beside each other, and flies up off the screen as the check pops in; 2 s for one, 0.3 s more for each other; the owner's
  word of 2026-12-23), and each passage runs on its own clock at a pace (`PassagePace`, one `Pace` line a passage): the motions that
  move the whole screen about twice as slow as first drawn, the reading as it was; the next stage is put in under the cover once; it never begins
  under a popup or the explainer, takes no taps for the 2 s of the reward and 3.3–3.8 s after it, and a page closed meanwhile opens on the next stage. **The rule
  for any such show**, from the owner's word on the rejected first garden covering ("it contracts, halts for a split second"):
  nothing round contracts or puckers, nothing stands still for even a split second, nothing is open to a crude joke (tests hold
  that the covered and the opened share only grow). Pictures by `passage_sheets.py` in `tools/sprig-garden/`,
  `tools/bloom-nectar/`, `tools/droplet-drop/`, `tools/slingshot-skins/`; films `--garden-passage`, `--nectar-passage`,
  `--droplet-passage`, `--slingshot-passage <dir> [stage [rewards]]`; preview frames 509–514 (garden), 498–499 and 527–529
  (nectar), 406–409 and 436–439 (droplet), 453–459 (slingshot). Unity is not ported.
- The mini-games' chests and rewards as lists (the owner's words of 2026-12-23: "a proper opening animation of the chest at the
  end", of the drafts "the chest from the bar", "the same chest everywhere, a little simpler in the mini-games", "can we freely
  change the rewards and how many there are"; the kit's `ChestOpening*`, `ChestRig`, `ChestPlan`, `ChestEnd`, the playtest's
  `ChestOpeningView`): after a mini-game's last stage the page's things drop away, the chest leaps off the bar, waits for "Tap to
  open", opens, its rewards come up and count, and it is back on the bar open with a check, then Play again (which keeps the tokens
  won on levels in every mini-game). Sprout chest: Sprig's Garden; purple: Slingshot+, Bloom's Nectar, Droplet Drop, Ladybug Match
  (on the theatre's stage); red: Butterfly Catch, Flower Pop (on a lily pad), with purple chests opening by themselves inside their
  passages (`ChestOpeningView.Fetched`). A show not begun waits while a popup lies over the page (`ChestEnd.Hold`). Every stage of
  every mini-game gives one to five rewards of any kind from its data alone (`SlingshotStage.Of`, `And`, `All`; `Contents` for what
  a chest holds); the bar (the first, with "+N" for the others), the stages popup, a passage's sign and the chest follow it with
  any number of stages. A Coin Rush is the coin with the stopwatch everywhere (`SlingshotScreen.RewardIcon`). Pictures by
  `tools/mini-chests/gen_chest.py`; the owner's crowned chests are kept in `tools/butterfly-catch/source/` and
  `tools/flower-pop/source/` until there is an open one; `ChestOpeningTests`, `MiniGameRewardsTests`; preview frames 379, 489, 497,
  515–519, 609, 677, 678, 696, 698, with other data 539 and 546; `--chest-film`, `--chest-passage`, `--chest-quick`,
  `--chest-ahead`. Unity is not ported.
- An outlined label that fades (or is greyed) is drawn into a layer of its own and fades as one picture in both painters
  (`PainterBase.FadesWhole`), so it keeps its colours instead of turning brown; a 9-slice that fades (`IPainter.Fading`) is drawn without its
  pieces' overlap, which showed as a grid on a button with no action (`Kit.SlicedSprite`).
- Treasure Trail · Pirate Adventure, a mini-game (the owner's pack "V5 Light" of 2026-12-19: his README, his brief
  TreasureTrail_Agent.md written for a Unity agent, Config/expedition.json and layout.json, Scenes.png, his motion demo
  Preview.html with Rotation.html, and 36 pictures; kept in `tools/treasure-trail/source/`; his word with it: "use our navigation
  buttons", and his README's "the demo's buttons and icons are for the demonstration only, take the shared Bloomlings resources"):
  Home's treasure bubble at the right under Rooftop Romance (`ui.home.bubble.treasure`, his HomeArt as `Decor/bubble-treasure.png`,
  the run's time left on it) opens `TreasureTrailScreen` (`Overlay.MiniGameTreasure`). Its rules are the engine-free
  `Meta/MiniGames/TreasureTrailGame.cs` (`TreasureTrailGameTests`) over the config written by
  `tools/treasure-trail/prepare_treasure.py` into `TreasureTrailConfig.cs` (and layout.json into the kit's `TreasureTrailLayout.cs`;
  never edit them by hand): one expedition of three regions (`TreasureExpedition`: the chests at the sums of the steps, no fixed
  20 / 40 / 60; a rotation moves only a region's look, Small → Medium → Grand stay by position, `Orders`); a Roll spends a die and
  throws 1–4, equally likely, from the run's seed and the roll's number (`Value`, SplitMix64), written before the first hop; Twig
  hops cell by cell (`Hop`), a cell paying only where he stops (once, `Earned`, its dice into the stock at once); he stops at
  every region's chest, whose Claim pays it, the roll's rest going on with no new die but at the last chest, where it is lost and
  the expedition ends; at a fork (8, 24, 36, 49) the choice opens before the next hop (on the fork itself at once): left coins,
  right boosters, two cells each, then the merge, the other branch closed for the run; three dice to start, ten on a tap on none
  (the prototype's test), a win's tokens giving dice (`MiniGameToken.Die`, the ninth), none once over. The run lives in the data
  folder (`treasure-trail.txt`, written whole with a `.bak`, as Rooftop Romance's; `TreasureTrailSession`): the position, the
  dice, the branches, the chests, a roll in hand and its phase, restored on reopening (the hops go on, a choice or a Claim waits);
  every prize is credited once through the engine-free `EventRewards` under `treasure/<player>/<run>/<cell|fork|chest>/<step>/<branch>`
  (one not written yet tried again on the next open; a server economy pays none, shown only). Its window is 72 h from the first
  open (a new launch, `NewRun`, a new run id and a clean state, once it is over with no roll in hand, and on the dev row's new
  profile); after the final's Claim the page goes Home and the bubble is gone until the next launch. The page (the kit's
  `TreasureTrailLook`) is his Light board: his sea and shore in one transform covering the screen (the camera fixed), the next
  region's sea cross-fading in over 1.4 s after a chest with its title on the cream pill, his ship bobbing ±2 and rolling ±1.5°
  over 5.6 s in Bay and Cove; the path by the brief's projection (`Point`: y = 650 − 490 (1 − (1 − k)^2.1) ahead, 650 − 105 d behind,
  the width min(189, 150 − 10.9 d), his offsets alternating between regions), his platforms and bridges far to near, a fork's two
  branches side by side, the next six prizes (the game's coin with its amount, his die, the game's booster icons) and his unknown
  sign beyond (his bridge stretched along each gap with its rope posts kept, so a long gap is bridged whole, the owner's word of
  2026-12-20), his fog by the distance to the chest, his reward island growing into view; Twig's four poses, a hop of 0.59 s in an
  arc with a crouch and a landing squash, beside the chest at a region's end; the game's header (the blue info button opening the
  explainer, his logo, the red round close) and the time left under it; at the bottom his scroll in the game's glossy round
  button, Roll on the game's green pill with his die (his face of the throw spinning in its place while a roll runs) and the dice
  left on the cream pill; a stop's prize rising over Twig; a fork lit with the album's green arrows and "Choose your path!"; a chest
  hops, opens, its prizes fly out, then the game's cream popup with Claim; the steps still in hand on the cream pill over Twig
  while a roll runs, and under "Choose your path!" at a fork (the owner's word of 2026-12-20; slot `ui.minigame.treasure.steps`); the final hides the controls and the timer, bursts the
  game's sparkles, plays Twig's joy, then "Treasure found!" with Claim. The map (the brief's §4): his parchment unfolding from the
  scroll in 0.25 s over the shaded board, the route dashed along his cubic curves split by arc length (10 drawn, 8 left, 5 wide,
  round ends, `TreasureTrailLook.Dashes`), each region's mini with its label and chest, the game's check on an opened one, his
  cross on the last, his marker's tip on the current segment at (step − start) / length, "Treasure Map", the red close and
  "current / total"; a tap on a chest shows its contents in the game's soft tooltip (no Claim, nothing credited); back closes the
  preview, then the map, then the page. Tokens `minigame.treasure.*`; `TreasureTrailLookTests`; preview frames 710–729,
  `--treasure-motion` (a play's video). Unity is not ported.
- Bloom Rewards, the popup of Home's progress bar (the owner's mockup and BloomRewards_Sprites.zip of 2026-12-19: "Home has a
  progress bar; implement its opening, like the mockup; the buttons and some things from our game; the title"): in the full
  playtest a tap on Home's bar (`HomeBubbles.Bar`) opens `BloomRewardsCard` (`Overlay.BloomRewards`, `DesignApp.OpenBloomRewards`)
  over Home, laid out by the kit's `BloomRewardsLook` in units of his card (850 wide, 0.903 of the screen; it fills the room between
  Home's header and the bottom menu, so a taller phone shows more rows): his cream card (`Decor/bloomrewards-card.png`, 9-slice)
  under the game's wooden title sign "Bloom Rewards" with the blue (i) and the red round close over its top corners, Home's bar
  (the same channel, green fill, end pictures and "n/25", the fill running from empty as it opens), the wins to go on the cream
  pill, and his green well (`bloomrewards-well.jpg`, covering) with the track and the milestones (`MilestoneTable`, every 25
  levels) from the oldest at the bottom, the last two granted, the next one and eight ahead in all. Since the owner's word of
  2026-12-21 ("we made excellent reward cards in the pass, this is the ideal; go through the game and bring the popups that a progress
  bar with rewards opens to this format, the cream popup and the same cards as in the pass, in texture and structure") the well is
  laid out as the pass' by the playtest's `RewardCards.Road`, shared with the mini-games' stages popup and its parts with the pass
  itself: each reward's icon big with its count over its foot a little (coins "+N", the rest "×N"; four rewards or more in two rows;
  the owner's next word that day, "the text must lie slightly over the rewards' icons": `BloomRewardsLook.Settle`, whatever clear room a
  picture has in its box, `RewardCards.Item`'s `Head` and `Foot`; the pass' cards too), a granted milestone's card only the check in its
  middle ("for the claimed rewards just the check in the middle, without the reward", not on the pass; `CheckShare`), the padlock over
  the corner of every one not taken yet. Since his word of 2026-12-22 ("nowhere but in the pass may the cards sparkle; I doubt we want gold cards
  everywhere; in the mini-games simply cream, the background more neutral, not tied to an event or the pass; the check everywhere, and I
  like the green card, a little lighter; in the ordinary progresses no divider with the padlock, only the padlock on the cards") the gold
  and crimson cards, the shimmer, beam and motes, the divider and the dim are the pass' alone: here every card is his cream one
  (`Decor/bloomrewards-card-cream.png`), a granted one's his light green one (`bloomrewards-card-claimed.png`), all still, Bloom Rewards
  keeping his mockup's green well and every mini-game's stages on the same well in neutral sand (`RewardTheme.Sand`,
  `bloomrewards-well-sand.jpg`, `tools/bloom-pass/recolour_cards.py`); a lime fill climbs the track over the granted milestones and
  the current one's part (the wins of its 25; `BloomRewardsLook.Fill`), never up to a node not reached, as the popup opens, the granted nodes popping, the current one and its card still but for one soft
  swell as the fill gets there (`BloomRewardsLook.Arrive`, the owner's word of 2026-12-25; the pass' too since his next word that day); the
  rewards are those the win grants (`MilestoneService.Upcoming`; grants nothing): coins only since the owner's word of 2026-12-27 («убери эти награды. они
  скрытые. найди все награды за уровни кроме монет и убери»; `content/roadmap/milestones.json`: every 25th level 50, every 50th 100,
  every 100th 300, every 250th 500, the largest one alone), so no level gives a frame, a badge, a leaderboard marker or a booster any
  more, nor every tenth one a booster (what was removed: `archive/level-rewards-2026-12-27/`; a save naming a removed item skips it;
  a booster's one free charge at its unlock stays), and the bar's right end shows the coin (`HomeBubbles.ProgressCoin`, `Kit.BarEnd`); the rows scroll (`DesignApp.BloomRewardsScroll`); its (i)
  "How to play?". The mockup's fire "×2", gift and timer are not taken: the game has no such multiplier or deadline (the pill
  says the wins to go). Pictures by `tools/bloom-rewards/prepare_bloomrewards.py` (originals and the mockup in
  `tools/bloom-rewards/source/`); tokens `ui.bloomrewards.*`; `BloomRewardsLookTests`; preview frames 730–735. Unity is not ported.
- Bloom Pass, the season's golden pass (the owner's mockup "Bloom Pass · Sweet Hearts" and his four pictures of 2026-12-20: "we need a
  golden pass"; "through a bubble, the bubble opens the pass's full page"): in the full playtest Home's pass bubble at the right under
  Treasure Trail (`ui.home.bubble.bloompass`, his golden ticket `Decor/bubble-bloompass.png`, the season's time left on it, calling
  while a reward waits) opens `BloomPassScreen` (`Overlay.BloomPass`, `DesignApp.OpenPass`), a full page. Its rules are the
  engine-free `Meta/MiniGames/BloomPassGame.cs` (`BloomPassTests`): twenty tiers of ten hearts (`BloomPassPlan`, test data: the
  mockup's tiers 7–10 as it shows them, coins, booster charges, a booster without limit for some minutes (shown, the save has no timed
  boosters, so it credits nothing), the gift chest of coins and boosters, the profile's Heart Princess and Heart King avatars at tiers
  10 and 20), each a free and a premium reward; a won level's token gives the pass three hearts (`MiniGameToken.PassHeart`, the
  eleventh, `MiniGameTokens.Amount`: Normal 3, Hard 6, Super Hard 9), flying into its bubble with "+3"; a reached tier's free reward is
  claimed by its green Claim, its premium one once the premium pass is unlocked (the green "$9.99", no purchase confirmation of
  the game's: the owner's word of 2026-12-20, "it is paid through Google, which shows its own popup"; the playtest unlocks at once),
  each once: credited first through `EventRewards` under `bloompass/<player>/<season>/
  <tier>/<free|premium>` (coins, charges, the avatar owned and shown), then marked claimed; the season fourteen days from the first
  open, a new launch once it is over (and on the dev row's new profile); the state in the data folder (`bloom-pass.txt`, written whole
  with a `.bak`, `BloomPassSession`; `seen=`, the hearts the page last showed, written only while some are unseen, so an older file
  reads as everything seen). The page (the kit's `BloomPassLook`, in units of his 935-wide mockup): his header scene (Bloom
  as a cupid with a letter, `Decor/bloompass-header.jpg`) covering the top with the game's blue (i) and red round close, his logo
  (`bloompass-logo.png`) and the time left on the cream pill; a cream panel with the hearts bar (Rooftop Romance's heart, a tap adding
  ten, the prototype's test, and playing them in; the game's channel in pink with "n/10"; the next tier's gold node);
  his red well with hearts (`bloompass-well.jpg`) with "Free" on a crimson pill (slot `ui.bloompass.free`, `SkinSlices.PillCrimson`, `Decor/bloompass-pill-free.png`), so it does not draw the eye, "Premium" with the crown over the green "$9.99" pill
  ("Unlocked" with the check after), the track down the middle (gold over the reached tiers), each tier Bloom Rewards' node (green reached, gold with leaves being earned, cream ahead) between a cream free card
  and a gold premium card (Bloom Rewards' cards, 9-sliced), the reward with "×N" (minutes for one without limit), a soft glow and Claim
  while it can be claimed, the album's padlock while premium is locked (springing open after the purchase); the rows scroll, opening on
  the tier being earned with two above (`PassScroll`); its (i) "How to play?". Since the owner's word
  of 2026-12-21 ("update the golden pass slightly: the animations and a bit of the layout with the padlocks and the divider; this is how
  it must work", with a recording of the reference game's pass): the padlock and the check big over a card's bottom right corner
  (`BloomPassLook.Card`, `CornerShare`), the Claim on its bottom edge; the divider under the last reached tier, a thick gold line across
  the well with a gold disc carrying the padlock on the track (`BloomPassLook.Divider`, slot `ui.bloompass.divider`, tokens
  `ui.bloompass.disc_rim`, `dim`), the rows past it dimmed (`DimFrom`; all before the first tier); since the owner's word of 2026-12-28 ("when I
  sent the pass' video I also meant how the progress bar fills, the padlock opens, the rewards scroll and the dividing line appears"; look.md
  §6.36) the page opens with new hearts as in that recording (the kit's `BloomPassOpening`, in its own file with all its times;
  `BloomPassSession.Open` from `DesignApp.OpenPass`; the playtest's `PassDivider`; slot `ui.bloompass.fx`): the bar runs from the hearts last seen
  to the tier's end, stands full at "10/10" for a moment, bursts in gold and pink stars and goes on from 0, at most `MaxBursts` 3 (more tiers
  crossed: it starts three before the end); the gold line runs back into its coin, the coin turns over as the owner's padlock springs off it,
  clicks open at the top of its leap and tumbles out of the well; the rows go up through the boundary, which keeps its place on the screen in a
  soft light, so the new reward comes out of the dark; an empty coin pops up there with the new Claims, turns over, the padlock is stamped on it
  and the line grows out of it both ways: about 4.3 s for one tier, 5 s for two (the coin and the padlock's two parts are
  `Decor/bloompass-divider.png`, `tools/bloom-pass/divider_sheet.py`, from the Scene Album's padlock, also the divider at rest); a tap on the
  page (or a Claim) meanwhile skips it to its end (Claims take taps only once it is done), its end, a skip or closing the page writes the hearts
  as seen, and a tap on the bar's heart plays its ten in; a claim's copy of the reward leaps up out of its card with little stars and fades above
  it (`ClaimFly`, 0.75 s), the
  check popping in, the credit unchanged; since the owner's word of 2026-12-28 ("in the video you can see the animation of getting a reward
  out of the pass; we need the same"; look.md §6.34) the page then darkens, the reward comes in large with rays, a flash and its count, and
  "Tap to claim" waits for the player; the tap sends it to its place: coins one by one into the coins' pill, boosters to "Level N", an
  avatar onto the profile's avatar; a gift is the game's purple chest (also on its card, instead of the rooftop event's blue one), opened by
  a tap, all it held flying at once. Everything is credited before the show, so leaving the page loses nothing. The kit's `RewardShowLook`,
  the playtest's `RewardShow` / `RewardShowView` (slot `ui.reward.show`), ready for other claims too; preview frames 804–809,
  `--claim-motion <dir> [coins|booster|gift|avatar]`, `--claim-loading` (a slow phone, on every preview run); the next words of
  2026-12-21: each reward's icon 15 % larger with its count right under it (over its foot a little since his later word that day, `BloomRewardsLook.Settle`),
  touching it (`BloomPassLook.Card`), and a drag over the rows moves them with the finger (it ran the other way); then the coins'
  count "+N", the boosters' "×N" (`bloompass.plus`) and the cards 10 % taller (`CardHeight` 216), the gap between the rows doubled (`RowPitch` 260); then, with a second recording
  ("the Free cards red, the gold ones more golden", "less orange"; "after the purchase no Unlocked, just Premium"; "a light golden
  animation on the cards"), Bloom Rewards' gold card recoloured by `tools/bloom-pass/recolour_cards.py` into a crimson free card and a
  yellower gold premium card (`Decor/bloompass-card-free.png`, `bloompass-card-premium.png`), "Premium" with the crown alone, larger, in
  the price's place once bought, and a light band sweeping across each gold card every 3.4 s, rippling down the column (`BloomPassLook.Shimmer`); then ("golden
  particles flying smoothly out of the cards, as in the video") ten soft gold motes behind each gold card rising slowly out from behind its top edge
  through the gap above, swaying and twinkling, each on its own loop, and a soft gold beam breathing behind it (`BloomPassLook.Mote`,
  `Beam`, `UiRaster.PassMote`, `PassBeam`); since the owner's word of 2026-12-25 ("in the pass too, everywhere there are popups of this kind")
  its cards give under the finger, open the reward tooltips ("Reach tier 9…", "Unlock Premium and reach tier 9…", "Ready to claim!", a gift
  chest what it holds) and sway their padlock through the reward popups' own code (`RewardCards.Touched`, `Lock`, `Tip`), and nothing on it
  pulses but the gold cards' shimmer, beam and motes (`BloomPassLook.Breath` is gone; one swell on opening, `BloomRewardsLook.Arrive`);
  since his next words that day the price button is shorter and taller (284 × 98 of the page's units) and the hearts bar half as long, in the page's middle.
  Pictures by `tools/bloom-pass/prepare_bloompass.py` (originals and the mockup in
  `tools/bloom-pass/source/`); tokens `ui.bloompass.*`; preview frames 750–759 and 800–803 (758 a burst, 759 the divider growing, 800 a
  claim's leap, 801 a skip, 802 a card's tooltip, 803 the gift chest's), 847 the padlock open, 848 the rows on their way, 849 the empty coin, `--pass-motion [two]`
  writing the opening's and a claim's video frames (60 a second), `--claim-loading` playing the opening on a slow phone too, `--stages-motion pass` the taps'. Unity is not ported.
- Garden Race, a race of five for snails (the owner's GardenRace_Unity_Assets.zip of 2026-12-20: his README_RU.md with the layers,
  anchors and rules, Docs/Sprites.json, the demo GardenRace.html and 31 PNG; kept in `tools/garden-race/source/`): in the full playtest
  Home's race bubble at the right under the Bloom Pass (`ui.home.bubble.gardenrace`, his Home icon `Decor/bubble-gardenrace.png`, the
  race's time left on it, calling once its result waits) opens `GardenRaceScreen` (`Overlay.GardenRace`, `DesignApp.OpenRace`). Its rules
  are the engine-free `Meta/MiniGames/GardenRaceGame.cs` (`GardenRaceTests`; his README's): five racers, two hours from the group's start,
  the most snails winning (no finish line, no limit); a won level gives 1, 2 or 3 snails by its class times the streak's multiplier
  taken before the streak grows (×1, ×2, ×5, ×10 after 0, 1, 2, 3 or more wins in a row, `GardenRacePlan.Multipliers`), a lost level
  keeps the snails and ends only the streak (a level of the main run restarted or left after a tap, `RoundStatsHost.Ended`); the order
  by snails, then who reached them earlier, then the id; the prizes of places 1 to 3 his demo's (300 coins and Bloom Burst ×2, 150 and
  Shuffle ×1, 50 and Return ×1). The prototype has no server: a race starts at the first open, the four others (Mia, Lily, Leo, Max on
  his Bloom, Drop, Twig and Berry racers) play simulated from the race's seed (`GardenRacePlan.Bot`: a level every 1.5–5.5 minutes, each
  its own win chance), the state in the data folder (`garden-race.txt`, with a `.bak`, `GardenRaceSession`); a win's snails come with
  the hand-out on Home (`MiniGameToken.Snail`, the twelfth; `HomeReward.Amounts`, `HomeRewards.Credit` returning what each got, none once
  the race is over); once the two hours are over the result's card (the place, its chest and prize, Claim credited once through
  `EventRewards` under `gardenrace/<player>/<race>/prize`, or Next race), then the next race starts; a tap on the timer moves the race 15
  minutes on (the prototype's test). The page (the kit's `GardenRaceLook`, his 941 × 1672 layout): his backdrop, lanes and grass one
  under the other, a tall phone's extra height to the meadow (0.55) and the footer (hanging from the safe area's bottom); the game's
  blue (i) and red round close, his logo, his Sprig on the snail, his timer pill (HH:MM:SS), his goal plaque "Collect the most snails!";
  the five lanes (the owner's word of 2026-12-20: "only the 4 heroes we have, the player's matching the hero on their avatar; the name
  plaque bigger, higher; the player who sees the race always in the middle, the others at random, so the race looks livelier"; "make a
  finish line, before the chests"): the player always on the middle lane, the others on the rest in an order drawn from the race's seed
  (`GardenRacePlan.Lanes`), each riding the game's heroes only (`GardenRacePlan.Riders`: the player the hero of their avatar, the others
  the other three and one of them again; his racer pictures of Sprig, Bloom, Drop and Twig), his name plaques a fifth bigger ("You"
  green) with the place's medal over their corner (his medals 1–3, a cream circle for 4 and 5) and the snails' count, the racer at
  300 + 330 × score / the leader's with his dust and a soft shadow up to the game's chequered finish line before the chests
  (`GardenRaceLook.Finish`, `ui.gardenrace.finish`), his pointer over the player, his chests of places 1–3 at the ends of those racers'
  lanes (moving with an overtake), the player's glowing, a tap showing its prize in his tooltip; a racer's move glides 0.6 s, the
  player drawn over the others; his footer with the fire, "Win Streak", his four slots (done, the current one ×1.12, next) and the game's green Play (the next
  level of the main run); its (i) "How to play?". Pictures by `tools/garden-race/prepare_gardenrace.py`;
  tokens `ui.gardenrace.*`; preview frames 760–767. Unity is not ported.
- Balloon Battle, Garden Race flown on balloons (the owner's BalloonBattle_Assets.zip and mockup of 2026-12-21: "by the principle
  of the snail race, only the players fly up on balloons; when the player comes in, the data updates and the balloons change places
  by the player's place; slow everything down, then whoosh, they all fly up fast, swap places, and the chests are dealt again";
  kept in `tools/balloon-battle/source/`, cut by `tools/balloon-battle/prepare_balloonbattle.py`): in the full playtest Home's
  balloon bubble at the right under Garden Race (`ui.home.bubble.balloonbattle`, his lime balloon, the race's time left on it,
  calling once its result waits) opens `BalloonBattleScreen` (`Overlay.BalloonBattle`, `DesignApp.OpenBalloon`). Its rules are
  Garden Race's (`GardenRaceGame`: five racers for two hours, a win's 1, 2 or 3 times the streak's ×1, ×2, ×5, ×10, a lost level
  of the main run ending the streak, the prizes of places 1 to 3 credited once) in its own file (`balloon-battle.txt`, ids
  `balloon-battle.N`, `GardenRaceSession(folder, file, prefix)`, the token `MiniGameToken.Balloon` coming with the win's hand-out
  on Home), and what the player saw last (`balloon-battle-seen.txt`: each racer's score and place; `BalloonBattleSession`). The page
  (the kit's `BalloonBattleLook`, in units of his 1038-wide mockup): his sky (`balloonbattle-sky.jpg`) and clouds, the owner's red
  round back, his logo with the time left ("1h 24m") on a cream pill, the blue (i); the five balloons in the mockup's places (the
  player's lime in a yellow glow with "YOU", the others gold, coral, violet, blue), each its score on the envelope, the racer's
  face in a cream ring (the player's avatar, the others the heroes' default avatars), the place's medal (Garden Race's) at its left
  and his chest of places 1 to 3 at its right (a tap shows the prize); the win streak on Garden Race's plates (the owner's word of
  that day, "take the ×N plates from the snails") with the fire over the current one, and "Level N". The entry plays the change
  since the last look: on his meadow (`balloonbattle-meadow.png`, his ground picture's lower part with its top faded, so it slides
  off the sky without a seam) everything slows almost to a stop and dips (0.35–0.85 s), then whoosh: the race climbs (the meadow
  falling away, the clouds and speed lines rushing down, the balloons stretched), the balloons swap into their new places (a gainer
  rising past the others), the scores count up and the chests fly in arcs to their new holders, popping as they land (to 2.15 s),
  settling with a small overshoot in the sky (2.8 s). The whoosh plays only when a place changed (the owner's word of that day): with the places as seen and only points earned the race rises gently instead (`BalloonShow.Rise`: the balloons lift a little and settle, the clouds drift down a little, the scores counting up, 1.6 s, no meadow), and with nothing changed it rests in the sky; a change of places while the page is open glides 0.9 s, a change of points rises. Once the two
  hours are over the result's card (Claim credited once, or Next race). Tokens `ui.balloonbattle.*`; `BalloonBattleLookTests`;
  preview frames 810–819, `--balloon-motion`. Unity is not ported.
- Lives (the owner's word and two hearts of 2026-12-20: "we bring in lives; beside the coins' plaque on Home another such plaque
  with hearts; 5 by default, each comes back in 25 minutes, with a timer; a life is spent when the player leaves a round himself,
  in its middle, not finished; a lost round costs none"): in the full playtest the engine-free `Meta/Lives/Lives.cs` (`LivesTests`:
  `Max` 5, `RegenMinutes` 25, each life back 25 minutes after the one before, the clock starting when the first is spent from
  full, a clock going back restarting the wait; `Format` / `Parse`), kept in the data folder (`lives.txt`, the playtest's
  `LivesSession`); Home's header shows a pill like the coins' at their left (`HomeScreen.LivesPillBox`, `CoinPillBox`, the dark
  pill, his heart `Decor/life-heart.png` over its left end with the count, the time to the next life as m:ss or "Full", slot
  `ui.home.lives`); leaving a round level after its first tap while it is still playing (the pause card's Home, the system back;
  `DesignApp.InMidRound`, `LeaveRound`) spends a life, his broken heart (`life-heart-broken.png`) popping under the pill's and
  falling away with "−1" on Home; a restart, a loss or a win costs none; with no life left Level N (and Heart Week's Level button)
  opens "Out of lives" (`Overlay.NoLives`: his broken heart rocking, "Next life in m:ss", the note, OK) instead of the level;
  a tap on the empty pill gives every life back (the prototype's test). Pictures by `tools/lives/prepare_lives.py`; preview frames
  770–774. The constitution has them since v3.0.0 (VI, the owner's approval of 2026-12-20). Unity is not ported.
- The game's progress bar (the owner's word of 2026-12-15, after the reference game's "Cannon Fest": "the bar we have is good;
  make sure it can be of different colours, show a progress plaque instead of the numbers on the bar, and carry checkpoints;
  a checkpoint reached in the middle, if it is not the last, shifts left like a scroll after its animation; the last one always
  stays in its place"): Home's channel and fill in one of seven tints (`ProgressTints`, tokens `ui.progress.<tint>.top / fill /
  deep`, `UiRaster.ProgressFill(w, h, tint)`), the count on the bar, on a plaque over its top (`UiRaster.ProgressPlaque`) or
  none (`ProgressLabel`), and checkpoints (`CheckpointTrack`: at most two steps between the bar's start and the final prize
  (`DefaultWindow`; three until the owner's word of 2026-12-16, "everywhere only 2 intermediate goals instead of 3"),
  the last reached one keeping the first place with its check, a reach in the middle popping and then the window scrolling
  left by one, held near the end, the final prize never moving; a step's caption on a red tag), laid out by the kit's
  `ProgressBarLook` from a `ProgressBarState` and drawn by the playtest's `ProgressBars.Draw` (every bar's fill is one picture as long as the
  channel, its right end moved, `ProgressBars.ChannelAndFill`: a picture for every length held a slow phone's page while a bar filled); Home's bar and Slingshot+'s
  draw through it; preview frames 440–442 and `--progress-motion`. Since the owner's word of 2026-12-16 ("the plaque stage n/y
  is missing on every bar, to know how many levels are left to the final prize"; "the filling animated everywhere") the four
  mini-games' bars (taller and wider since the owner's word of 2026-12-20, `BarHeight` 176 (Nectar's 164, its logo 192 so its places keep their size; Slingshot+'s 184), `BarSide` 14;
  Butterfly Catch's and Flower Pop's tracks 710 × 56 and 680 × 60 of their units) show "Stage n/y" on the plaque (`minigame.stage`, `SlingshotPhysicsScreen.StageText`) and their fill runs to
  each new place over 0.6 s, quick then settling (the kit's `ProgressMotion`, one a session), a checkpoint popping and taking its
  check once the fill gets there (`ProgressMotion.SinceReached`); Home's bar too (the owner's "yes" of that day): once Home
  shows, after `HomeScreen.HomeFillDelay` (0.35 s), its fill runs to the wins brought back and its count follows it, a passed
  milestone starting the new span from its start; `--bars-motion` writes the video's frames, Home's first. A tap on a mini-game's
  bar (and its plaque) opens its stages popup (the owner's word of 2026-12-16, "a popup on tapping the progress bar, say in the
  mini-games, showing all the stages of that mini-game", after the reference game's event card, "adapted to our design"; the kit's
  `MiniGameStagesLook`, the playtest's `MiniGameStagesCard`, `Overlay.MiniGameStages`, `DesignApp.OpenStages`): every stage from the first at the
  bottom to the chest at the top, no points ("do not show the points in this popup"). Since the owner's word of 2026-12-21 it is in the
  pass' format (Bloom Rewards, above): its cream card laid out by `BloomRewardsLook.Layout` without the bar, the game's title on the
  wooden sign, the red round close, the time left on the cream pill, and `RewardCards.Road`, since his word of 2026-12-22 with cream
  cards on the neutral sand well in every game, no gold, no sparkles and no divider (the pass' alone): a claimed stage's card is light
  green with only the check in its middle (the pass alone keeping its rewards); since the owner's word and recording of 2026-12-25
  (look.md §6.31; the kit's `RewardTipLook`, the playtest's `RewardTips`, slot `ui.reward.tip`) a chest stands on its card as the game's
  own chest, shut (`RewardCards.ChestItem`, `ChestOpening.RestIn`; the last stage's always, a chest on the way the small one), what it
  holds on the tooltip a tap opens under it, and every card here and in Bloom Rewards is 0.94 of itself under the finger and opens a
  tooltip with what wins it (`rewardtip.*`); a tap elsewhere or dragging the cards lets it go; a chest on a mini-game's own bar opens the
  same tooltip over the page (`MiniGameStagesCard.BarTip`), the rest of the bar the popup; since his next word that day the padlock
  stands on every card not taken yet, the current one's too, and sways softly for 1.2 s when its card is
  tapped (`RewardTipLook.Sway`), the current card and its node stand still but for one swell on opening, and the track
  fills over the stages done and the current one's part as the game's own bar has it (`MiniGameStagesView.Part`, `BloomRewardsLook.Fill`),
  never up to a node not reached; the pass' cards have the press, the tooltips and the sway too since his next word that day (Bloom Pass, above); preview frames 547–552,
  736, `--stages-motion [garden|butterfly]`; since the word of 2026-12-21 Butterfly Catch and Flower Pop have it too ("make such a popup for Butterfly Catch and Flower Pop too"; `MiniGameStagesView`,
  `ButterflyCatchScreen.Stages`, a row a meadow, `FlowerPopScreen.Stages`, a row for each of its three chests with their
  coins and boosters, "Stage n/y" on the pill as they have no deadline; the popup only as tall as its three rows); before that the owner's words of that day: "big cards and the reward big in the middle", "with an outline, gaps
  from the edge and the progress dots", "a check instead of the reward", "the padlock asset from the new album on the card's
  bottom right corner", "the boxes of the Store's cards"); the popup three quarters of the screen's height (`ScreenShare`), the
  cards scrolling, about four a screen ("they must scroll, about 4 on one full screen"), and on opening the lime fill climbs the track to
  where the game's bar stands, each done node popping as it passes, the view following it there (`MiniGameStagesLook.Following`, `Focus`) until the player drags (`DesignApp.StagesScroll`); preview frames
  530–538, `MiniGameStagesLookTests`. Unity is not ported.
- "How to play?", every page's (i) (the owner's word of 2026-12-28: the explainers of 2026-12-15 lit the page's own parts, so "if the
  screen scrolls even a little, all of the info slides off ... make every info so that it does not look at the screen at all", with a
  screenshot of another game's; look.md §6.35): in the full playtest a page's (i) opens one dark page (`DesignApp.OpenExplainer(Explainer)`,
  `Overlay.Explainer`) with "How to play?" on top, three or four pictures in a zigzag (win levels, collect what the game is played with,
  what one does there, the prize wide at the end among coins and boosters), each with a short caption, thick yellow arrows from one to the
  next, a note where the game has something to add, and "Tap to continue". Nothing is measured on the page under it: the kit's
  `ExplainerLook.Layout` needs only the screen and the number of steps, so nothing can slide off its place. The steps of every page
  are in one file, the playtest's `HowToPlay.cs`, put together from the game's own art; `Explainers` draws them, `ExplainerClock` times them
  (the first after 0.3 s, one every 0.7 s, a tap brings the next, a tap after the last closes). A new page's (i): a function in
  `HowToPlay`, its `*.howto.*` texts, a line in `HowToCheck.All`. `HowToCheck` (on every preview run, alone with `--how-to`) holds every
  page's words on the screen and clear of the pictures and arrows; preview frames 450–452, 475, 485, 495, 505, 608, 629, 648, 679, 699,
  729, 735, 757, 767, 797, 818, 893, 895, 916, 939, 948, `--explainer-motion`; `ExplainerLookTests`. Unity is not ported.
- Heart Week (the owner's word and pictures of 2026-12-15, after Squeeze Pop's Rail Rush map; liveops plan §4.4): a map page
  of the season's levels in the full playtest, opened by Home's first left bubble (the owner's winged chest,
  `Decor/bubble-heartweek.png`). The owner's map is four 1080 × 2400 tiles (`Decor/heartweek-map-1..4.jpg`, one 1080 × 9600
  picture, kept at full size in the APK) scrolled up from its bottom, with the owner's chests at the archive's checkpoints
  (`HeartWeekMap.Chests`), the grand chest at the top, and clouds, a hot-air balloon and heart balloons moving slowly
  (`HeartWeekLook.CloudAt`, `BalloonAt`, `HeartsAt`); pictures from `tools/heartweek/prepare.py` (originals in
  `tools/heartweek/source/`, record `assets.json`). At the top: the info button (its explainer), the logo, the time left
  (`HeartWeekLook.EndsAt`: the window 2027-02-05 to 02-15, before it the next Monday), the round close, and the pink
  checkpoint bar (`ProgressBars`, the wins toward the next chest on its plaque, the grand chest the final prize); at the
  bottom the red "Level N" button with N in a heart. The season's levels are the Valentine series
  (`content/events/valentine/published`, a dev pack of its `game/`, the APK's `events/` assets, `EventPack.ReadSet`), cut
  into the map's 10 chests (`TrailCut`: chest k at round((k+1)·levels/10) wins); a season level (`RoundBrowse.Page`)
  has the sign "Heart Week N / M", back and Next return to the page and a win counts once; an event level's bar has the
  speed pill as a main level's (the owner, 2026-12-18: it ran at ×2 from the saved speed-up with no button); after a chest is reached the map
  glides on to the next (`GlideDelay`, `GlideSeconds`). A tap on a chest opens its tooltip with its prizes
  (`HeartWeekLook.Prizes`, `TrailPlans.HeartWeek`, stand-ins until the owner decides, credited once when reached; since the owner's word of 2026-12-15, "softer", a cream bubble in a
  thin rose line with a faint shadow, no wooden frame, `ui.heartweek.tip_*`). The progress is kept and each chest paid once (the trail events' shared code, next note); the
  test button adds a win or starts over. The kit's `HeartWeekLook` (`HeartWeekLookTests`), the playtest's `HeartWeekScreen`;
  preview frames 470–479 (478 its wins kept over a restart and each chest paid once, 479 a level left in its middle costing a life, then
  "Out of lives" over the page). Unity is not ported yet.
- Egg Trail, Easter's map page, and the trail events' one code (the owner's words of 2026-12-25: "can you design the same for Easter",
  then "assemble it on your map; the eggs better, more game-like; the prints the right way, from below upward; everything drawn whole",
  and "reuse the technique, make skills or instructions in the repo"; look.md §6.32): in the full playtest a seasonal event with a map
  is data and a few drawing functions over a shared page. Shared: the engine-free `Meta/MiniGames/TrailGame.cs` (wins, stops at even
  shares of the series, a grand stop that waits for a tap), `TrailPlans.cs` (what the stops hold, stand-ins until the owner decides, and
  the windows: Heart Week 5–15 February, Egg Trail 19 March–5 April 2027), `TrailRewards.cs` (each stop paid once through
  `EventRewards`, before its show), `EventFile.cs` (a state written whole with a `.bak`, the makeovers' too); the kit's `TrailLook`,
  `TrailText`; the playtest's `TrailEvent` (the hooks; `TrailEvents.Pages`, one line an event, named by `"page"` in
  `content/events/events.json`), `TrailSession`, `TrailScreen`. A tap on a stop opens its tooltip, on the map and
  on the bar alike (the owner's word of 2026-12-27; frames 896, 897). Heart Week runs on it with its look unchanged, its wins in
  `heart-week.txt`. An event level's bar back leaves the round as the system back does, so in its middle it costs a life. Egg Trail
  (`EggTrailEvent`, `EggTrailLook`, `EggTrailSheet`, `EggTrailData`; `egg-trail.txt`; Home's `event:easter` bubble, the owner's hen):
  Easter's 52 levels on ten eggs in nests along a sand trail over a spring meadow; after a win a hare's prints run on up the trail, toes
  ahead; the egg they reach rocks, cracks round and opens, its rewards rise, hang and leave while the camera draws nearer and back; at
  the top the golden egg comes forward over the darkened page and a tap opens it: 500 coins, two of each booster, Bunny Trail's frame
  and one of two avatars, Collect once, with a retry note when the phone could not save. Every picture is made by `tools/egg-trail`
  (its README), since the owner's word of 2026-12-27 («курицу убрать, она страшненькая … текстуры сильно вылизаны; как будто красками рисовали, слегка
  размыто, похоже на главный фон главного экрана») painted in gouache in the colours of Home's garden (`tools/artkit/gouache.py`: matt tones, strokes along
  the form, the sun on the upper edge, no dark outline, no glints; the ground in dabs with soft tufts and flat stones), without the hens and the sign's
  bird. Preview frames 880–895, `--egg-trail-motion <dir> 1|2`; on every preview run `TrailLoadingCheck` (alone with
  `--trail-loading`) plays every trail page on a slow phone and `TrailEventsCheck` holds each event's texts, launch, file and slots its
  own. `TrailGameTests`, `TrailRewardsTests`, `TrailLookTests`, `TrailTextTests`, `EventFileTests`, `EggTrailLookTests`. Unity is not
  ported.
- The coins of an event's levels (the owner's word of 2026-12-27; `content/events/README.md`): in the full playtest every level won on an event's page
  (Heart Week, Egg Trail, Summer Bingo) pays a main level's coins for its class (12, 8 more without boosters, 10 more for a Hard and 20 for a Super Hard one,
  `EconomyService.WinPetals`), once a level through the save's ledger, on the win's button (`EventRewards.CreditLevel`, `IEventPage.Pay`; again after
  the prototype's start over, so it can be tested), besides the page's own prizes; no progress of the main run, no mini-game tokens. `EventLevelCoinsTests`,
  preview frame 316.
- Summer Bingo, Summer Fest's page (the owner's words of 2026-12-26: "it need not be the same format, a trail from below upward ... a
  radically different mechanic", then, of four drafts shown as a film, "we make the bingo"; look.md §6.33): in the full playtest Home's
  `event:summer-fest` bubble opens `BingoScreen` (`Overlay.Bingo`, `DesignApp.OpenBingo`): the summer's 64 levels as the pictures of
  four cards of 4 × 4 (Beach, Treats, Meadow, Festival; dealt by `tools/summer-bingo/cards.py` into `SummerBingoData.cs`, no row or
  column with two Hard levels, so four Hards a card at the most: `noHard` in the event's `event.json`), pencil drawings made from the levels' own data (`UiRaster.CubePicture`); the player taps any one, sees
  how long and hard it is and plays it; a win colours it and it flies into its cell, a full row or column gives a prize, a full card its
  purple chest and the next card, all four the red grand chest: 500 coins, two of each booster, one of two avatars in the summer's
  frame, Collect once. "Pick for me!" is a short draw (the
  owner's words of the same day: "a short randomizer ... then the choice falls on one, it lights up a couple of times and the game
  begins"; `BingoGame.Draw`, `BingoLook.DrawAt`, `Lit`, `Flash`, slot `ui.bingo.draw`): ten lights on the card's pictures left, one after
  another in a gold ring, slower and slower, any as likely as another and never the one of the draw before, the last flashing twice, and
  its level starts, 2.1 s after the tap. The way from an event's page into its level goes through a hero's loading screen as Home's Play,
  in Heart Week and Egg Trail too (`DesignApp.PlayEvent`; "is the way to the game not too quick? and what about the loading screen?"). The window is 18 June–5 July 2027. Rules engine-free:
  `BingoPlan`, `BingoGame`, `BingoRewards` (every prize paid once before its show, `summer-bingo.txt`), over what the trail events now
  share with it: `EventGrand` (a grand prize that waits), `EventPayer` (keys not written yet tried again), the playtest's `EventPage.cs`
  (`IEventPage`: how a level goes back to its event's page). The look and times are the kit's `BingoLook`, the session `BingoSession`.
  Stand-ins until the owner gives his own: the prizes' sizes, the two avatars (Drop's from the profile), the frame Summer Shore
  (`frame.summer_fest`, made by `tools/summer-bingo`, free for his test; what to close before the release:
  `product/OPEN_QUESTIONS.md` № 22). The test button wins the suggested picture; when all is done it starts over. Preview frames
  900–918, `--summer-bingo-motion <dir> 1|2|3` (3 the draw and the loading); `--bingo-loading` (on every preview run too) plays it on a slow phone (`SlowPhone`, shared
  with `TrailLoadingCheck`). Every series of `content/events/events.json` has a page now; one without is still browsed from its bubble
  (frames 310–315). Unity is not ported.
- The two challenge pages, Lucky Catch and Movie Night (the owner's words, mockups, pictures and two videos of 2026-12-29: "two types of
  challenges that take turns"; look.md §6.37): in the full playtest two Home bubbles at the right column's bottom (a fish jumping, a film
  reel turning, `BubbleIdle`) open `LuckyCatchScreen` (`Overlay.LuckyCatch`) and `MovieNightScreen` (`Overlay.MovieNight`); both show at
  once until a calendar alternates them (its draft for February–May 2027: `product/plans/calendar-2027-02/`). Rules, engine-free:
  `Meta/MiniGames/ChallengeTasks.cs` (the kinds of tasks and their sizes), `LuckyCatchGame.cs`, `MovieNightGame.cs`; the list of challenges
  (`ChallengePlan`) and the prizes are a first draft (the owner: later). Lucky Catch, Twig fishing: three challenges, Pick starts one, only
  it counts; the others then say Switch, which asks first (`Overlay.ChallengeSwitch`), as the active one's count is lost; once done, by
  itself, the owner's catch plays about twice as fast as his video, the fish vanishes in a flare and a light with a long tail flies from there
  into the end of the bar's fill, which runs up (`ChallengeLook.Light`, slot `ui.luckycatch.light`; 3.1 s in all; the owner's second word of that
  day, "just let it vanish, and some ray flies into the progress bar and fills it"; before it the fish turned into the bar's blue one), and all
  three are new; chests at 10, 20 and 30 fish. Movie Night, Sprig and Drop: four lists of four parallel challenges, each done one's Claim as large as
  its whole row, turning over to the light green row with a check; the list done, its thing comes into the scene and stays (popcorn, drinks, the reel, 2.5 s, the tickets); after the tickets the film
  begins, 3, 2, 1, and the chest opens. On both pages the last chest has no sign, only its rewards (`ChestPlan.TitleKey` null,
  `ChestOpening.NoSignPlace`). Since the owner's third word of that day («красивую шапочку, которая будет на всю ширину экрана», with a
  screenshot: no new videos, the scene in the middle, the challenges of the same material, outlines) each page is three parts of one plate: a
  header from edge to edge (the (i), the title, the close; under them Lucky Catch's bar on a cream field, Movie Night's film strip; the time
  left in a tab in the middle of its lower edge), the scene in a window of about 1080 × 1000, and the panel with the cards or rows; the plate
  blue with faint fish or violet with faint popcorn, tickets and reels, in a band, a gold line and a dark outline
  (`tools/challenges/plates.py`, slots `ui.challenge.header`, `ui.challenge.panel`; `ChallengeLook`'s `Hat`, `HatEdge`, `Plate`). `ChallengeCounter` counts won levels and what the mini-games grew by. The kit's `ChallengeLook`,
  `ChallengeReel` (whole video frames only, never blended: blending doubled the eyes; a frame not there yet leaves the latest one standing),
  `ChallengeReelData` (generated); chests by `ChestRig` / `ChestOpening`; the playtest's `ChallengeSession.cs` (`lucky-catch.txt`,
  `movie-night.txt`, a three-day window, chests paid once through `EventPayer` before their show), `ChallengePages.cs`. A tap on a
  challenge's bar or row adds a third of it (the prototype's test). Pictures, video frames and sounds by `tools/challenges/` (its README;
  `sounds.py` lays the videos' sounds on the faster frames; about 35 MB of frames in `playtest/herovideo/`; the videos are 836 × 1116, 3:4,
  which fills the window whole; a new scene between a header and a panel is 3:4 too, at least 1080 wide, a full-screen video 9:16, an avatar 1:1). `ChallengeGamesTests`, `ChallengeLookTests`; preview frames 930–948,
  `--challenge-motion <dir> lucky|movie`, `--challenge-loading` (a slow phone, on every preview run). Unity is not ported.
- The workshop for pictures and motions (the owner, 2026-12-25: "so we do not reinvent the wheel each time"): three skills, to be used
  before drawing or animating anything off the board: `bloomlings-art` (`tools/artkit`: `toy.py`, models lit by Blender offline and
  painted with the game's own tones; `forms.py`, `garden.py`, `buildings.py`, ready forms; `ground.py`, painted ground, shadows, light;
  `shelf.py`, the runner that refuses cut or floating things; `sheet.py`, sheets with their kit file; `records.py`, SOURCE.md and the
  notices; `strip.py`, a film's frames in a row; a worked example, `examples/present/`;
  since 2026-12-27 new pictures take Egg Trail's painted look, `gouache.py`, asked for by `LOOK = 'gouache'` in a props file, and `shelf.py --repaint` paints
  again from the kept passes without Blender), `bloomlings-motion` (the kit's `Motion.cs`
  with the shared curves, `Kit.Cell` drawing a sheet's cell, the preview's one film harness `Film.cs`, the accepted times and the
  owner's rules) and `bloomlings-trail-event` (a new event with a map, step by step).
- The Leaderboard page (the owner's word and pictures of 2026-12-16: "the page's title, some solid colour, big rows of the
  users' places: the place's number, the avatar, the name, in our case shields of different colours for the top 1000 grouped by
  colour and rank, and the player's level"; then the owner's mockup, round badges and background of that day: "updates for the
  leaderboard; without the switch to global or local"; pictures and mockups in `tools/leaderboard/source/`): the kit's
  `LeaderboardLeagueLook`, the playtest's `LeaderboardScreen`. The owner's blue page with rows of sprouts
  (`Decor/leaderboard-background.jpg`, covering the screen; `ui.leaderboard.bg` under it); the pages' header row (no back since
  2026-12-16, below), the title on the pages' wooden sign (the owner: "the title must be the wooden plank we have on every page";
  "for the pages' titles use 1", the flowered `ui9-sign-flowers`, which every page of the playtest draws, as long as the room
  to the info button allows, `PageHeader.Title`) and the owner's blue info button at the right; the season's
  time left under the sign ("Ends in 15d 00h", the end of the UTC month, `SeasonEnd`, on the offers' timer pill in
  `ui.leaderboard.timer`); no global / local switch; each place a big raised row (0.13 W, about nine to ten a screen,
  scrolling), as the mockup: its rank on a tab (gold, silver and bronze for the first three, a deeper cream, the player's green;
  `ui.leaderboard.tab*`), the avatar, the name (an ellipsis before the badge), the round badge of the rank's tier (the owner's
  six, cut by `tools/leaderboard/prepare_badges.py` into `Decor/leaderboard-badge-<tier>.png`: 1–10 the crowned red, 11–50
  blue, 51–100 purple, 101–500 green, 501–1000 bronze, past the top 1000 (or no place yet) silver, `LeaderboardLeagueLook.Tiers`,
  the owner's "yes" of 2026-12-16) with the season's Golden Sprouts beside it, a thin line, and the level, "LEVEL" over its
  number; past the top 1000 the tab says "1000+"; the player's own row (light green) pinned on the list's bottom while their
  place is out of view, "You" with nothing under it (the owner's word of 2026-12-16 removed the Golden Sprouts to the tier
  above). The shields of the first try are gone from the game (their originals and `prepare_shields.py` stay). The info
  button opens the Bloom League card (`Overlay.CompetitionRules`: the owner's Info text and the six badges with their places).
  The accrual (the owner's `product/plans/golden-sprouts-2026-12-16.md`: Normal 10, Hard 20, Super Hard 30, half again on the
  first try, from L10, a UTC calendar month a season) is not built: the playtest shows a made-up board of 1000 places
  (`LeaderboardSample`) and the player at "1000+". Preview frames 540–545 (545 the owner's mockup: the player pinned at 184)
  and 260, `LeaderboardLeagueLookTests`. Unity keeps the podium page until it is ported.
- The pages' headers (the owner's word of 2026-12-16: "remove back from the pages, stretch the wooden title planks a little and
  remove the coins everywhere but the Shop and Home"; "in the Shop the coins' plaque without the plus"): the playtest's pages
  (the Store, the Leaderboard, the Scene Album and All Scenes, the Wardrobe, the Collection, the locked pages) have no back
  button (the bottom menu and the system back lead off them); the profile keeps its, having no bottom menu (Edit profile is a
  popup with the close since 2026-12-18, below).
  The coins' pill shows only on Home and on the Store page, there without its "+". The title's sign (`ui9-sign-flowers`) is as
  long as the room allows up to the picture's own proportions (`PageHeader.Title`, `SignAspect`), so about 0.67 W instead of
  0.47 W. `Kit.PageHeader(p, header, title, back, onBack, coins)`; Unity's `UiKit.PageHeader` keeps back and the coins
  until it is ported.
- The Shop and the profile after the owner's mockups of 2026-12-18 ("the Shop's and the profile's pages need redoing"; the
  mockups are not in the repo): both on the Leaderboard's blue page with rows of sprouts (`Kit.SproutBackdrop`; since the
  owner's word of 2026-12-19 the Scene Album's pages, locked or open, and the Wardrobe's coming-soon page too), the tabs a
  navy track in a light blue rim with the chosen tab a glossy yellow pill (the kit's `PageTabs`, `UiRaster.TabsTrack`,
  `Kit.PillTabs`, tokens `ui.tabs.*`; the Shop's Packs and Animations, Edit profile's Avatar, Frame, Badge and Name). The Shop's
  Packs (`ShopBodyDesign.Build`, one column, shared with Unity's `ShopBodyView`): each bundle a full-width card with its picture
  and amount at the left, its boosters two by two in a light well at the right (big icons, "×N" over their feet) and a band
  along its foot with the name and the green price (`ShopOffer.Look`: Garden Bundle yellow on an orange band with a red
  "POPULAR" ribbon over its top-left corner, Royal Bundle lavender on a purple band with a gold "BEST VALUE" one,
  `ShopOffer.Tag`, `ShopBodyRaster.Corner`; the others cream on a blue band, named No Ads Pack, Sprout Bundle and Basket
  Bundle), Remove Ads a slim mint card ("No ad breaks / between levels": the game has no banners), then "Coins" between two
  lines and the six coin packs three to a row on cream cards (`ShopGroup.Coins`); the catalog's amounts, prices and boosters
  are unchanged (the mockup's differ), the header keeps no back and the coins without "+" (2026-12-16). Since the owner's
  "come as close as you can to the mockups' layout and plaques" of that day the cards are the mockup's raised plaques
  (`ShopBodyRaster.Plaque`, `Band`, `RaisedWell`, `Ribbon`, `Rod`, the colours `ShopBodyDesign.PlaqueColors`,
  `StripColors`), the page's margins and tabs measured on it (`ReferenceStoreRegions`). Since the owner's word of that day ("the purchase buttons must be bigger, about 25 %"; a gap from the big box's edge to the small one; "the small boxes have a shadow all round") the price buttons are a quarter taller than the mockup's (`ShopBodyDesign.FeaturedBuy`, `PlainBuy`, `SlimBuy`, `CoinBuy`, their letters with them; the bundles and coin packs a little taller for them) and the booster wells stand clear of the card's edges and band (`WellTopGap`, `WellRightGap`, `WellBandGap`) in a soft warm shadow all round (`WellShadow`, `WellPicture`). The Animations tab in the same look since the owner's word of that day ("redo the Animations tab as the Shop; remove that wall, let it simply be in a box, like the packs in the Shop"): the clearing styles two to a row on the coin packs' cream plaque (`ShopCatalogDesign.ClearingCard`, `ClearingParts`; the playtest's `ShopCatalogPainter.ClearingCard`), each live preview a colourful 5 × 3 board in a raised cream box with its shadow all round and no stone wall or arch (`ClearPreview.Boxed`, `Kit.ClearingPreview(..., boxed: true)`, `ShopCatalogPainter.ClearingBox`, also the purchase confirmation's; since the owner's word of 2026-12-24, «Сделать гладкими», its cubes are the level's own smooth oblique ones in three materials, with no leaf, flower or drop on them, `ClearPreview.BoxCubes`, `Kit.LevelCubes`, on each style's own pale colour, and a cube taken into a walker's hands stays the board's own picture, `ClearPainter.DrawItems(..., ownCubes)`; Unity's previews draw their tiles without icons too), cleared by the level's classic walkers, the flat leaf, flower and drop with a face in their cubes' colours, `ClearPreview.WalkerCubes` 1.15 cubes big, never the 3D heroes (the owner's word of 2026-12-24; `--shop-animations` films the tab), the name in the coin packs' letters, the coin packs' button (the price on the green pill, faded with the padlock over the box before L40; Choose on the blue pill; Chosen on the cream one with the green check, the card in the green ring), Munchers with the red "FREE" ribbon; Unity keeps `AnimationCard` / `Parts` until it is ported. The profile page (the kit's
  `ProfilePageLook`, measured on the mockup in shares of the width, the gaps then the tiles giving way on a short screen; the
  playtest's `ProfileScreen`): back and the "Profile" sign; the player's card a raised cream slab (`ShopBodyRaster.Slab`,
  `ShopBodyDesign.ProfileCard`) with the avatar in its frame inside it, the name in maroon with a round green pencil in a gold
  ring right after it (the whole row its tap), the yellow "Level N" pill, the ID and the joining month; since 2026-12-24 two plaques under it (Memory
  Lane, next note) and the following on the achievements' own page (`Screen.Achievements`), no longer on the profile page: "Achievements" in white
  between two round blue arrows in a cream ring (`ShopBodyRaster.RoundButton`, slot `ui.round.glossy`); the achievements three
  by three on raised cream slabs, the medallion in full colour, the name and a progress pill (sunk cream with "0/1" and the
  padlock's knob; once complete the green fill in a white rim with the value and the check; `ui.profile.pill`), the worn badge's
  card in a green ring (`ShopBodyRaster.Ring`, `ui.profile.worn`); the page's note a raised navy slab (`ui.profile.note`). Edit
  profile is a popup card over the page, as tall as the mockup's 0.936 × 1.402 of the width (`ProfilePageLook.Edit`,
  `EditWidthShare`, the whole popup scaling down on a short screen; the
  popups' card and the red close kept): the sign on the frame's top edge, the avatar as it will show with the worn badge at its
  lower right (`AvatarLook.BadgeCorner`), the name and the Level pill on one axis, the tabs on the raised blue track
  (`ui.tabs.raised*`), a sunk cream well (`ShopBodyRaster.SunkWell`, `ui.profile.well`) with a scroll lane at its right and the
  grid (four avatars to a row in a thin line, the chosen one's green with a check at its corner and the price on a navy tag over
  a paid one's foot, three framed avatars to a row with wider gaps, `GridOf`, four badges after "none"; the name's field) and a
  larger Save, which reads "Buy for N" on a picked avatar not owned (the purchase confirmation first). Unity keeps
  `ProfileGameDesign`'s page and card until it is ported; preview frames 17, 53, 54 (Shop), 39–41, 57–65 (profile).
- Memory Lane and the profile's two plaques (the owner's word of 2026-12-24: the events' final pictures kept in the profile, a
  mini-guide to them, achievements as a plaque with a page of their own, View opening the picture as a photo card with a cross, new
  achievements on the plaque until looked at; then «Да» to the white photo card, the cream plaques and the name Memory Lane; plan
  `product/plans/event-memories-2026-12-24.md`, look.md §6.30): in the full playtest the profile page is the player's card and two
  plaques (the kit's `MemoryLaneLook.Plaques`, the playtest's `MemoryLane.Plaques`, slot `ui.profile.plaque`): Achievements with
  "n/27", up to three new ones under "NEW" ribbons ("+N" for the rest) and the "!", or, with none new, the three "Next goals" (the
  last three earned once every level is won); and Memory Lane with the count and the last three photos. Achievements' page
  (`Screen.Achievements`): new ones first, then earned, then the rest, a tap wearing a badge as before; looked at, they leave the
  plaque. Memory Lane's page (`Screen.Memories`): a card a finished event, the last first (photo, name, day, View), then the next
  event's empty place; View grows the photo into the white photo card (`Overlay.MemoryPhoto`: the picture whole, name, day, stamp, the
  red round close at its top right). The memories are the engine-free `Meta/Profile/EventMemories.cs` (the save's groups `memory.got` /
  `.seen` / `.opened`, merged by the larger value; an event finished earlier found by its grand chest's grant), the catalog
  `MemoryCatalog` (one line an event), the pictures `Decor/memory-<event>.jpg`, `-small`, `-blur` by
  `tools/event-memories/prepare_memories.py`. After a makeover's Collect the finished scene stands sharp, becomes a white photo over
  Home and flies into the avatar, which wears the "!" while either plaque has news; after the first such event the guide follows
  (`MemoryLaneHost`; `AvatarStep`, `PlaqueStep`, `ViewStep`): the dark with the avatar lit, then the plaque, then View, each waiting for
  the player's own tap; it is owed until a photo was opened, begun at most twice (`GuideTries`), and an event's "Start over" (the
  prototype's test) replays it. Everything is asked for ahead, so a slow phone's page is never held (`MemoryLoadingCheck`, on every
  preview run or alone with `--memory-loading`). Preview frames 860–876, `--memory-motion` writing the way's video frames;
  `EventMemoriesTests`, `MemoryLaneLookTests`. Unity is not ported.
- The achievements on round levels (2026-12-24; until then a round win recorded nothing, so only First Sprout and the milestones of 25,
  100 and 250 could be earned): a win of the main run records seven more lines (the engine-free `Meta/Profile/RoundAchievements.cs`:
  `RoundWinFacts`, `Record`, written with the win's own save): Tough Bloom (Hard), Lotus Mind (Super Hard), Natural Talent (no boosters,
  from L11), Breathing Room (three places at most and no booster, from L11), Better Together (linked pods), Key Keeper (latches opened),
  Picture Explorer (different pictures). Past wins are filled in once from the levels' data on a background task (`RoundPastWins`, the
  counter `achievement.filled`), all but Natural Talent and Breathing Room. `AchievementNews` tells what is new (`Fresh`, the save's
  group `achievement.seen`), the closest goals today's levels can move (`NextGoals`; none once the last level is won) and the page's
  order. A new kind of level fact goes into `RoundWinFacts` and `RoundLevelFacts`. Nobody can earn on today's levels: Daily Bloom, Deep
  Roots, Spring Keeper, Chain Reaction (no rule for the live clock), the four hero pictures, the four themes and the level lines from
  1000 up (they stay shown, pale with the padlock, until the owner reviews them, his decision of 2026-12-24; the list with each one's
  reason is `product/OPEN_QUESTIONS.md`, № 21). Unity records its wins through the same class but has no fill-in and no news yet.
  `RoundAchievementsTests`, `AchievementNewsTests`, `playtest/check`.
- The 9-slice skins (the owner's experiment of 2026-12-13, "make all of these 9-slice and replace the buttons and plaques"):
  the owner's pictures `Decor/ui9-*.png` (`Decor/SOURCE.md`) with borders and content boxes in the kit's `SkinSlices`, drawn
  by the playtest's `Kit.Skin` (a fixed middle for the flowered sign): the green buttons but Play (short, middle, long by
  aspect; `PrimaryButton` and wide green `RaisedButton`), the popups' title sign (a cloud with a white flower), the pages'
  (white flowers at both ends), Home's bubble planks (a smooth rounded plank); the owner's lighter second set (the first,
  darker one was "too much"). The Level plaque and the win's sign keep their own sign, warmed toward these
  (`Navigation/level-sign-v2.png`, `tools/navigation/warm_level_sign.py`). Slots `ui.skin.*`; Unity keeps the old look.
  The bottom menu's plate is red since the owner's word of 2026-12-13: the selected tile's rim and face, only red
  (`Navigation/red-console-v2.png`, `tools/navigation/red_console.py`; nine-slice 25%, no dividers; the green selected tile
  stays), in both builds; it hugs the places (`NavSurface`: no longer down to the screen's bottom) with nothing filled behind it.
  Home's Play is composed from the owner's separate button, leaves and daisies (a tenth smaller since the owner's word of 2026-12-13, `ReferenceHomeRegions.PlayShare`; `tools/navigation/play-parts/`,
  `compose_play.py`, `Navigation/play-reference-v4.png`; the button 9% darker) with an upright, raised (`PlayTextLift`),
  more volumetric label: four looks tried (`PrimaryActionDesign.PlayVolumes`: deep, candy, chunky, green inner line), the
  shown one `PlayVolume`, the owner chose 0, deep (an under pass with the thick outline and extrusion, then the letters; Unity one pass,
  `PlaySingle`); the Store's purchase buttons are rounded rectangles (radius 0.30 of the height) in the bottom menu's selected
  tile's gold rim, twice as thick, and green face (`ShopBodyDesign.GoldPrice`, `Shop/price-button-tile.png`,
  `tools/navigation/tile_price_button.py`; the rim-only try `price-button-gold.png` kept for the owner's comparison; since the
  owner's word of 2026-12-14 the playtest's Store draws them on the owner's green pill, `SkinSlices.PillGreen`, Unity keeps the
  gold tile until it is ported); the coin
  packs' pictures grow with the pack (`ShopBodyDesign.CoinArt`, 55% to 100%); a Home bubble with a timer shows only the
  timer on its plank, the others their title; there is no HARD / SUPER HARD label in a level: the Level plaque is red on
  a Hard level and purple on a Super Hard one (`NavigationSkin.LevelSign`, `LevelTone`, `level-sign-v2-hard/-superhard.png`,
  `tools/navigation/hard_level_sign.py`) and Home's Level plaque before such a level too (`DesignApp.ToneOf`; Play stays
  green), once the roadmap's
  `profile.hard` / `profile.super_hard` is open, as the badge was (playtest; Unity keeps the badge); the owner's words of
  2026-12-13.
- The owner's pictures (3D heroes and poses, backgrounds, logo) are listed with sizes and slots in
  `specs/005-reference-look/pictures.md` (names in `OwnerPictures` and `CharacterArt`): `Art/Backgrounds/Resources/`,
  `Art/Brand/Resources/` (Unity `OwnerArt`; the playtest APKs carry them as assets, the preview embeds them) and the artgen folder's `3d/` (record them with
  `artgen -- adopt`). The drawn stand-in shows while a file is missing; every picture needs a source record for the
  originality test.
- Player-facing text lives in `client/Assets/Bloomlings/UI/Localization/Resources/Strings_en.csv` and is read with
  `Loc.T("key")` (the playtest: `PlaytestText.T`); `LocalizationTests` fails on UI literals and on unknown keys in
  either build.
- Analytics go through `GameAnalytics` (events of `contracts/analytics-events.md`, held until consent); a test keeps
  the event catalog equal to the contract.
- Checklists for the human, Editor and device steps (accessibility, performance, originality, playtests, quickstart
  run, and the release steps of `release.md`, such as turning the Daily Challenge on) are in
  `specs/001-core-game-mvp/checklists/`.

## Spec-Driven Development (GitHub Spec Kit)

The repo is initialized with [Spec Kit](https://github.com/github/spec-kit) for the Claude
integration (`.specify/` + `.claude/skills/speckit-*`). Feature work goes through these skills,
in order:

1. `/speckit-constitution` — project principles → `.specify/memory/constitution.md`
   (ratified 2026-09-29, current **v3.1.0**; amend only via PR with a version bump — see its Governance).
2. `/speckit-specify <description>` — feature spec → `specs/NNN-<name>/spec.md`
3. `/speckit-clarify` (optional) — resolve ambiguities before planning
4. `/speckit-plan` — implementation plan, research, data model, contracts
5. `/speckit-checklist` (optional) — requirement quality checklists
6. `/speckit-tasks` — `tasks.md` broken down by user story
7. `/speckit-analyze` (optional) — cross-artifact consistency check
8. `/speckit-implement` — execute tasks
9. `/speckit-converge` — compare code against spec and append remaining tasks

Layout:

- `.specify/templates/` — spec/plan/tasks/checklist/constitution templates
- `.specify/scripts/bash/` — helper scripts the skills call (feature numbering, paths, prerequisites)
- `.specify/memory/constitution.md` — project constitution
- `specs/NNN-<short-name>/` — per-feature artifacts (created by `/speckit-specify`)

Features are numbered sequentially (`001-`, `002-`, …). `.specify/feature.json` points the
skills at the current feature. It is machine-local state and is gitignored, so a fresh clone
(every cloud session) does not have it, and `/speckit-plan`, `/speckit-tasks` and the other skills
then fail with "Feature directory not found". Recreate the file before running them:
`echo '{"feature_directory":"specs/001-core-game-mvp"}' > .specify/feature.json`.
Alternatively, set `SPECIFY_FEATURE_DIRECTORY`.

To upgrade Spec Kit templates/skills: install the CLI with
`uv tool install specify-cli --from git+https://github.com/github/spec-kit.git`, then run
`specify init --here --force --non-interactive --integration claude --script sh`.

## Design invariants to respect in any spec or code

Summary of the constitution (`.specify/memory/constitution.md` v3.1.0, principles I–VII). The
constitution is authoritative; it adds the Colony Flow structure, fair monetization (lives only lost by
leaving a round mid-way, back in 25 minutes; no pay-to-win), simplicity/offline-first and the workflow gates.

- Exact matching: a pod clears only its exact target variant. A family (Sprig, Bloom, Drop,
  Twig) is never a wildcard.
- Deterministic rules: the same level definition plus the same tap sequence always gives the
  same outcome, independent of animation, fast forward or device. Under the live timeline a command carries its model
  time as an integer (microseconds); device time never enters the rules.
- Readability: on board cubes a variant is told apart by hue (every palette pair passes CIEDE2000 ≥ 10 under normal
  vision); neither icons nor symbols are required on cubes, pods or places (the symbols mode went on 2026-12-19,
  constitution 2.0.0).
- Every gameplay cell is unambiguous: fully one thing, never partially occupied.
- Difficulty comes from source ordering, dependencies, variants and mechanics, not from tile HP
  or repetitive tapping.
- Every shipped level is solver-validated, winnable without boosters, and has an exact
  per-variant work accounting.
- There are no gameplay power upgrades; progression rewards are cosmetic or convenience only.
- Flat 2D: what the player plays and navigates is drawn from flat 2D pictures at runtime, with no 3D scene, camera,
  model or runtime perspective projection. The board's cubes, pods and slot pieces may be drawn as seen from one fixed
  tilted viewpoint, as in Colony Flow (foreshortened tops, front faces where the cell in front is empty, side faces by
  the column's position; constitution 1.2.0, the owner, 2026-10-28); the rules keep a flat grid. Pre-rendered 3D
  illustrations may appear as flat pictures on meta screens (Home, win and milestone, Wardrobe, profile); inside a level
  only a hero's flat frames as a mechanic's figure, such as the hero of the held pod's colour holding the latch's padlock
  (constitution 1.3.0, the owner, 2026-11-02), never over the board. The weekly mini-games off the level (Twig's Slingshot+) may simulate
  rigid bodies in 3D and draw them as shaded volumes, flat polygons from one fixed tilted viewpoint (constitution 1.4.0, the
  owner, 2026-12-14) with a gentle perspective (constitution 3.1.0, the owner, 2026-12-22); the volumes' faces may carry the owner's flat pictures, mapped from that
  viewpoint and lit in the same light as the volumes, which may come from light and detail pictures the game makes, with no dark outline
  (constitution 1.5.1, the owner, 2026-12-15), a broken piece may be cut from its item's
  picture, and the page may show the owner's flat background, table and frames of Twig with his slingshot, which animate
  the tapped shot (constitution 1.5.0).
