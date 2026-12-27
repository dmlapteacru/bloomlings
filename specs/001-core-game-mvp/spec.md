# Feature Specification: Bloomlings Launch Game (Colony Flow–style buffer puzzle)

**Feature Branch**: `001-core-game-mvp`

**Created**: 2026-09-29

**Status**: Draft

**Owner amendment · 2026-10-26**: new rounds (the level line built on the pilot engine, base version v8) are generated
and selected by [`product/17_LEVEL_GENERATION_RULES.md`](../../product/17_LEVEL_GENERATION_RULES.md) with the skills
`bloomlings-round-pictures` and `bloomlings-round-levels`. For them it supersedes: FR-008 (board size → 17 §2: N up to
1400 cells, L1 138 cells), FR-011 (stacks → 3–4 columns), FR-031 and the Unlock Roadmap mechanic levels (→ 17 §9),
FR-059 (cadence → every 15th Super Hard, other multiples of 5 Hard, milestones keep their class), FR-079 and FR-082
(process and class → 17 §13 and the random test of §5), FR-084 (round pictures are approved by the owner). The Unity
launch catalog and its requirements are unchanged until a spec revision adopts 17 there.

**Input**: User description: "мы будем делать концептуальную копию игры Colony Flow. в репозитории есть направление игры в папке "product". это скорее не правила которым надо следовать бесприкословно, а потенциальное направление , чтоб как-то отличить нас от Colony FLow. Но мы хотим сделать еще однку такую же игру, концепт геймлпея, идея, должна сохраниться, простота, развитие игры, уровней, лэйауты должны быть схожи своей простотой и удобством."

## Overview

Bloomlings is a conceptual re-creation of **Colony Flow!** (ABI Games, iOS/Android). Colony Flow is the
structural reference. From it Bloomlings takes:

- a dense board that looks like a picture;
- numbered source groups in a stacked tray;
- five waiting slots;
- workers that match automatically;
- partial completion;
- the risk of a jam;
- no timer;
- sequential "Level N" progression;
- a minimal Home screen and a Play → Level → Next flow.

**What makes Bloomlings different**:

- Four Bloomling character families (Sprig, Bloom, Drop, Twig) replace the ants.
- Each family contains several *exact target variants*, which are the real matching colors.
- Clearing the board reveals the finished picture underneath.
- Bloomlings-specific mechanics: layered tiles, the Fountain and garden gates.
- Every level can be won without boosters.

**Source documents**:

- `product/LOCKED_CONCEPT_v0.5.md` and `product/01`–`15` (v0.5, "draft for lock") are the detailed design.
- `product/CONCEPT.md` (v0.1) is the original vision.

This spec turns them into testable requirements. Where the documents leave a decision open, the spec either records
a default or asks a question.

| Aspect | Colony Flow (reference) | Bloomlings |
|---|---|---|
| Workers | Ants from a nest hole | Bloomlings of 4 families that emerge from the Garden Entry |
| Matching colors | Many picture colors | 8 exact target variants at launch (2 per family); 12+ supported |
| Board | Pixel-art picture that is cleared away | A small garden picture drawn with target tiles; clearing reveals its finished version beneath |
| Core loop | Tray → 5 slots → workers clear reachable matching cells → jam = fail | Same |
| Boosters | Extra Slot (L3), Shuffle (L4), Pick Up (L6), Vacuum (L9) | Extra Slot (L3), Shuffle (L4), Return (L6), Bloom Burst (L9) |
| Progression | Linear levels | Linear Level N (2500 at launch; later expansion); no map, no level groupings |
| Hard levels | Hard / Super Hard; players report that some need boosters | Hard (from L5) / Super Hard (from L10); none need boosters |
| Meta | Collection of finished pictures | Milestones, Leaderboard (L10), Wardrobe (L44), Daily Challenge (L48), Collection |

## Clarifications

### Session 2026-09-29

- **Q: Should the release keep only four cell types, or expand the palette?**
  A: Families ≠ gameplay types. There are 4 Bloomling families and 8 launch target variants (2 per family). The
  model supports 12+ variants, and a level typically uses 3–6. Matching is exact: a Leaf Sprig pod cannot clear
  Moss. See docs 01, 03, 05, 06, 12 and 14.
- **Q: What is the scope of the first release?**
  A: Option B. It is the full launch game including the free-to-play layer: store, ads, in-app purchases and daily
  rewards. There are no lives; see the lives question below.
- **Q: Are levels grouped?**
  A: No. There are no garden areas and no level map, only sequential levels as in Colony Flow.
- **Q: How many levels, and how are they produced?**
  A: 5000+ levels. We generate them, but each level must be identical for all players. A level may be stored as a
  compact config from which the game builds the cells, as in Colony Flow.
- **Q: What is a level visually?**
  A: As in Colony Flow, every level is a picture.
- **Q: What exactly makes a level a picture?**
  A: Option A, a picture-first mosaic.
  - Each level is a small picture of a garden-world subject, and the tile colors themselves draw it: every cell's
    visible tile is the exact variant that matches that pixel's color role.
  - The finished version of the same picture lies beneath the tiles. It is revealed as the board clears and is then
    saved to the Collection.
  - One base picture can produce several levels through a different role-to-variant mapping, mirroring, background
    and Source design.
  - The generator derives the dependencies from the picture and designs the pods and the tray solution-first.

  See FR-006, FR-007, FR-079 and FR-083.
- **Q: Are there lives?**
  A: Option A, no lives, as in doc 10. A failed or abandoned attempt is free, restarts are unlimited, and there is no
  energy timer. See FR-040.

### Session 2026-10-05 (the owner)

- **Q: The cells are too big and the board clears too fast. How big should the boards be?**
  A: More, smaller cells from the very first level, and slower clearing. The owner chose boards like today's Level 26
  for the start: 11×12–12×12 at L1–10 (about 110–130 tiles, was 7×8–8×8 with 52–60), growing to 13×14–14×16 at
  L51–100, and never smaller than 11×12 later. FR-008 and the Level Band Guidelines are amended; the picture library,
  Levels 1–10 and the showcases were redrawn for it. The clearing pace at 1× is halved again (research R4).
- **Q: The in-game prices are very cheap. What should boosters cost?**
  A: As in the reference game: its cheapest booster costs 1200 coins (players' reports), and its four boosters keep the
  ratio 40 : 40 : 50 : 60 (the fan wiki). Extra Slot and Shuffle cost 1200 Petals, Return 1500 and Bloom Burst 1800
  (Remote Config `economy.price.*`, `contracts/backend-services.md`); they cost 40 / 40 / 50 / 60 before. Bloom Burst
  stays the dearest (FR-048). The Petal packs (120 / 400 / 1000) now buy less than one booster; their sizes are the
  owner's to set with the server work.
- **Q: What does the profile hold?**
  A: A profile page like the reference game's, in the garden look (spec 005 FR-037): the owner's 14 avatar pictures,
  four free (one per family) and ten for Petals at 300 / 600 / 1200 (Remote Config `economy.price.avatar*`), the
  player's name (kept on the device until the server work), the short player ID, the joining month, the level, three
  stats and placeholder achievements until the owner names them. The avatars are profile cosmetics (FR-063 as amended),
  open from Level 1.

### Session 2026-10-06 (the owner)

- **Q: How should the board clear?**
  A: Calmly and slowly, as the reference game's ants carry, so that the player can sit and watch (spec 005 FR-038).
  The owner chose seven clearing styles out of ten proposals. Two are free and play by level: Blossom (a flower opens
  where the tile was) on Levels 1–10 and on every odd level, and Munchers (the Bloomling eats the tile and waddles home
  full) on every even level from 12. Five are bought once with Petals in the Store: Fireflies, Bubbles, Pushers,
  Fireworks and Confetti Parade. They cost 5000 Petals each for now (Remote Config `economy.price.clearing`), well above
  a booster, and only Petals buy them. A bought style, once chosen, plays on every level instead of the free pair. The
  proposals Carriers, Wave and Gardener are dropped.
- **Q: Where are they sold?**
  A: In the Store's new Animations tab, open with the Store (L12). Each style is a card with a live preview of it.
  Buying opens at L40 (with the Wardrobe until it moved to L44 on 2026-11-01; the styles keep L40): before that a card shows its price and a padlock, and a tap says from which
  level. A bought style is chosen on its card, and the free card brings back the free pair.
- **Q: Does a style change the pace?**
  A: No. Every style takes the same time for a tile: about 0.11 s for each cell from the entry plus 0.93 s, from the
  Bloomling leaving the arch to the slot's count going down *(amended 2026-10-08, the owner's Colony Flow video: its
  ants walk about 9 cells a second and leave their slot every 0.30 s, so the Bloomlings walk at that pace and leave the
  arch 0.30 s apart; the acts keep their time; amended 2026-10-06, the owner: "the base clearing speed must be 1.5
  times faster … the speed of each element, of clearing each cell", it was 0.73 s a cell plus 0.93 s, the line 0.28 s
  apart, and 1.1 s a cell plus 1.4 s, the line 0.42 s apart, before)*. The return trips of Munchers and Pushers walk faster to
  fit. The pace sits between the earlier one and a very slow one. The owner: "not too fast, or a whole level lasts ten
  seconds; something in between; in the reference game they are really slow". Each pod's Bloomlings leave the arch in
  a line, 0.30 s apart (Colony Flow's, about 3.3 tiles a second a pod), and pods still work side by side (FR-018). A tap's next round no longer waits for its previous round to end: each Bloomling waits only for
  its way. The backlog speed-up waits for 60 s of backlog (research R4). Fast forward still speeds up the clock (3× since the owner's amendment of FR-069).
  Presentation only: no outcome changes.
- **Q: How fast is the speed button, and what does it show?**
  A: 3×, shown as ▶▶▶ with no number (FR-069 as amended). The owner: "the 2x button should really be 3x, but I don't
  want to show 3x: maybe just >>>, and when the player turns it on it lights up as switched on, and then switches off".
  It is a toggle: a tap lights it (a `garden.glow` halo, the chevrons green) and plays the animation at 3×; another tap
  turns it off. It still lights up on its own while no pod can be tapped. The saved choice and Settings' row
  ("Fast forward: On/Off") stay. Presentation only.
- **Q: Must a person approve every base picture?**
  A: No (FR-084 as amended). The owner: "I don't think there is any point in me approving pictures, the rules can be
  rewritten. I checked Levels 1 to 10 and played many other levels, almost 400 of them; the pictures shown suit me
  conceptually: a flower, a frog, a sailboat and so on." The procedural pictures are approved as a style, so a picture
  is approved by the automated picture checks: every role used and at least 5 cells (the smallest pod), a launch variant
  for every role's color group (or, since 2026-10-07, an expansion variant the pool adds: Vine's lime, Berry's red), 75–95% occupancy (FR-008) and computed structure metrics. `pictures import` approves a
  draft that passes; `validate` keeps refusing a level on a picture that is not approved.
- **Q: How far must the catalog reach?**
  A: The whole run: "we must be ready to generate 5000+ levels; the range just needs to grow to 5000 with different
  pictures. A house, a castle, a ship, a boat, a ball: anything at all." The picture library grows with many new
  subjects beyond the garden (homes and buildings, vehicles, toys, food, animals, everyday objects), drawn in the same
  procedural style, and the catalog is generated and validated for Levels 1–5000 (FR-006, FR-083, FR-084).
- **Q: How small may a board be after the onboarding?**
  A: From Level 11 on, every board has at least 224 cells (14×16). Boards of 11×12–12×12 stay only for the curated
  onboarding Levels 1–10, which keep their boards (FR-008 as amended).
- **Q: How big may a board be?** *(Superseded on 2026-10-07: every size from L11 about evenly, see that session.)*
  A: Regular boards have 224–288 cells, from 14×16 up to 16×18. The largest board is 22×28 (616 cells), and only rare
  "big" levels in late bands use one. The default for "rare", set here and open to the owner's review: from L525 every
  milestone level (every 25th, which the difficulty schedule never makes Super Hard, FR-059) is a big level with a board
  of 289–616 cells, at most 22 wide and 28 high; every other level from L11 has a regular board. That is 180 big levels
  in Levels 525–5000. A big level is a Normal level: on a board that big each variant has tiles everywhere, so a pod
  committed early rarely waits and the tray tuner cannot make the level Hard; a Hard due on a big level moves to the
  next level (every 100 levels still hold 17–23 Hard and 6–10 Super Hard ones). FR-008 and the Level Band Guidelines
  are amended; the picture library needs big pictures for them.
- **Q: How is a board drawn, and who decides?**
  A: The level data decides, never the device: each level stores its board look (`boardLook`). Boards of up to 288 cells
  keep today's look, candy tiles with their icons and the small next-layer chip (the layer peek, `peek`). Boards over
  288 cells show icons only, with the next layer hidden (`icons`). The generator always writes the look from the cell
  count, older content without it peeks, and validation fails a level whose look disagrees with the rule (FR-036 as
  amended).
- **Q: What does a layered tile show on a big board?**
  A: Nothing of what lies under it: the hidden layers are a surprise, and clearing the top layer reveals the next one as
  layers already do. No big level may force a blind guess, so the hidden layers of an icons board need a
  player-information fairness check like the mystery tiles' (FR-039). Big boards can hide dozens of layers, so the
  check is sampled rather than a proof (research R8b), and mystery tiles and pods stay off icons boards (FR-036 as
  amended).
- **Q: Must a purchase be confirmed?**
  A: Yes, every one (FR-051 as amended, spec 005 FR-040). The owner: "Every purchase needs a confirmation popup."
  Before anything is spent a card names the item and its price ("Buy Fireflies for 5 000 Petals?") with its picture, a
  green Buy and a cream Cancel: in the Store (boosters, cosmetics, clearing styles, the real-money products), a booster
  that buys its charge in a level, the profile's avatars and the Remove Ads card. Cancel buys nothing. For real money
  the platform's own purchase sheet follows, so the player confirms twice. The economy and analytics are unchanged.
- **Q: Scrolling the cosmetics bought them. What must a drag do?**
  A: Never tap (FR-070 as amended, spec 005 FR-041). On the Store, the Wardrobe, the Collection, the Leaderboard and
  the profile's edit card a tap fires only when the finger lifts within 10 dp of where it went down; a longer drag turns
  the page as the arrows do. A level keeps its quick taps.
- **Q: How does a player choose a clearing style?**
  A: Each card of the Animations tab has its button: Buy with the price (it asks the confirmation), Choose, or Chosen with
  a check; the previews loop all the time (spec 005 FR-038 as amended).
- **Q: The first generation on the regular boards cannot make some practice levels Super Hard. Lower the threshold?**
  A: No: the thresholds stay, and practice levels are never Super Hard (FR-059 as amended). On a practice level (one
  mechanic alone, FR-031) the tuned candidates top out at about 2550 (L151, the chest's practice: 119 candidates, none
  over 2549, against its band's Super Hard minimum of 3100), while levels that mix mechanics either stay Normal or jump
  far past the minimum (L21 3327, L1001 3437), so a lower minimum would swallow the Hard range without helping. A Super
  Hard that the schedule puts on a practice level moves to the next level that is not a showcase, a practice or a
  milestone level, and the practice level takes that level's class, as a Hard due on a big level moves on (FR-008).

### Session 2026-10-07 (the owner)

- **Q: What is a Daily Challenge puzzle?**
  A: Every day a new picture (FR-064 as amended). The owner: "it must definitely be a new picture". The pool holds 365
  puzzles, one a day, each on a picture that no other day and no level shows. The pictures are 128 new subjects that the
  levels never draw (a dragon, a pagoda, a tram, a banana and so on), three pictures of each. They carry the `daily`
  theme, which only the Daily Challenge takes, and a subject comes back only after 60 days at least.
- **Q: Do the levels get new subjects too?**
  A: Yes. The owner first answered "not yet, after launch", then the same day: "we need more subjects for the 5000
  levels, spread over all of them; I can regenerate the 5000". 100 more subjects join the levels' 97 (animals, nature,
  things and food that neither the levels nor the Daily Challenge drew), each with four regular pictures and one big
  picture like the first ones. The catalog is regenerated on the larger library, so they appear throughout Levels
  11–5000 (FR-083's windows and the picker spread them).
- **Q: How big is its board?**
  A: Always the biggest. The owner: "the board must be big with small cells … always maximal". Every puzzle is 22×28
  (616 cells, FR-008's largest board) in the icons look of a big level, with the hidden layers' fairness check.
- **Q: How hard is it?**
  A: The owner: "but they can be medium, hard, super hard". Each week has four Normal days, two Hard days and one Super
  Hard day; this was the owner's choice of the proposals. The week follows the pool's first day, Thursday 2026-01-01:
  Hard on Wednesday and Saturday, Super Hard on Sunday, and Normal on the day after it. A year then holds 209 Normal, 104
  Hard and 52 Super Hard puzzles. The pool starts over after 365 days, so from 2027 the weekdays move by one a year.
- **Q: When do the levels show big boards?**
  A: The owner: "I hope they appear earlier than level 500+. I want them to come often, starting from 10+ … spread all
  of them somehow. All sizes." From L11, every one of the 17 board sizes from 14×16 to 22×28 comes about as often as
  any other: the picker draws a size first, then a picture of it (FR-008 as amended). About half the levels then have a
  big board in the icons look, which was the owner's pick among the proposals. A big board may be Hard or Super Hard,
  also the owner's pick. Its pods, work and durations grow with its cells. Its class thresholds go from the band's
  own at 288 cells to the band's big thresholds at 616. The milestone levels are no longer big or Normal by rule. The
  test APK carries all 5000 levels, again the owner's pick.
- **Q: Which mechanics does it use?**
  A: Those a player knows when the challenge opens at L50: Stone, Key, Locked Pod, Connected Pair, Layered Tile and
  Gate, with at most one layer below a top. Every puzzle plays with the unlocks of L50, whatever its day.

### Session 2026-10-08 (the owner)

- **Q: How many Source stacks does a Hard or Super Hard level have?**
  A: The owner: "make 3 [columns] at moments instead of 4. 4 are passed quite fast, even Super Hard", and the moments
  are the Hard and Super Hard levels, the owner's pick among the proposals. Such a level has at most 3 stacks, so it
  offers at most 3 exposed pods to choose from (FR-011 as amended). A Normal level keeps its band's 2–6. Before this,
  every class drew from the band's range, so Hard and Super Hard levels also had 4–6 stacks. The rule holds for the
  catalog, the showcase and practice levels and the Daily Challenge pool.
- **Q: What must happen before the release?**
  A: The owner: "before the release the Daily Challenge must be turned on". The steps are in
  `checklists/release.md` (task T190).

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Play a level: commit pods, restore the picture, avoid the jam (Priority: P1)

A player starts a level and sees, from top to bottom:

- a top bar;
- a dense board that is a small picture of a garden subject (for example, a flower in a pot), drawn with target tiles in 3–6 exact variants;
- the Garden Entry and five Waiting Slots below the board;
- the stacked Source Tray, whose exposed pods show a variant icon, a color and a count.

The player taps an exposed Spirit Pod. It moves into the first free slot, and Bloomlings of its family and variant
run out of the Garden Entry. They clear reachable tiles of that exact variant, one work unit per tile-layer, while
the pod's count goes down. Clearing tiles opens routes to deeper tiles and reveals the finished picture beneath.

When a pod's count reaches zero, it leaves and its slot frees up. The player wins when every required tile-layer is
cleared. The player loses when every usable slot holds a pod that cannot reach its variant and nothing else can
change.

**Why this priority**: This loop is the game. It alone is enough to test clarity, fun and fairness.

**Independent Test**: Play a curated level with 4 variants, including two from the same family, from start to win.
Replay it in a deliberately bad order until it jams.

**Acceptance Scenarios**:

1. **Given** a level has started, **When** the player taps an exposed pod while a usable slot is free, **Then** the pod moves into the first free slot. Its Bloomlings clear reachable tiles of its exact variant, and the count drops by one per cleared tile-layer.
2. **Given** a Leaf Sprig pod is active and a Moss tile is reachable, **Then** the Moss tile is not cleared, because the family is not a wildcard.
3. **Given** a `Moss Sprig ×20` pod with only 12 reachable Moss tiles, **When** those 12 are cleared, **Then** the pod shows `×8` and stays in its slot. It resumes on its own when more Moss becomes reachable.
4. **Given** two active pods of the same exact variant, **Then** the pod in the older slot receives tiles first.
5. **Given** a pod's count reaches zero, **Then** it leaves and its slot is free at once for the next tap.
6. **Given** every usable slot is occupied, **When** the player taps a pod, **Then** the tap is refused with visible feedback and nothing changes.
7. **Given** every usable slot is occupied but at least one pod is still clearing tiles, **Then** there is no jam.
8. **Given** every usable slot is occupied, every pod has zero reachable matching tiles, and no automatic event is pending, **Then** the Jam screen appears with the board still visible. It offers the eligible recovery options and Restart.
9. **Given** the last required tile-layer is cleared and all mandatory specials are resolved, **Then** the finished picture is fully revealed, the reward is shown, and "Next" leads to the next level.
10. **Given** the player restarts a level, **Then** it restarts from exactly the same definition: same board, same tray and same pods.

---

### User Story 2 - Endless linear progression: Home → Play → Level N → Next (Priority: P1)

A new player launches the game and goes straight into Level 1. After that, the Home screen shows:

- the current Level N;
- a big Play button;
- the player's Petals;
- a teaser for the next milestone.

Winning always leads to the next level. There is no map and no level chooser. Early levels unlock new systems
quickly: boosters at L3, L4, L6 and L9, the Hard label at L5, Daily Reward at L7, and Leaderboard plus Super Hard at
L10. Difficulty rises and falls in waves. Level N is the same level for every player on every device.

**Why this priority**: Sequential Level N progression is the product's backbone, just as in the reference game.

**Independent Test**: A new player completes Levels 1–10 without outside help. Along the way they meet every unlock
in the roadmap. They restart the app and continue from Level 11. A second device shows the same Level 11 board.

**Acceptance Scenarios**:

1. **Given** the game is launched for the first time, **When** it finishes loading, **Then** Level 1 starts directly, with no sign-in and no menus, and the first tap is guided.
2. **Given** the player wins Level N, **When** they tap "Next", **Then** Level N+1 starts. The Home screen always shows the current Level N with one Play button.
3. **Given** two players on different devices reach Level N, **Then** both play the identical level: same picture, board, tray, pods and mechanics.
4. **Given** the player reaches a level listed in the unlock roadmap, **Then** the new system is demonstrated at that level or within the next 1–2 levels. A booster unlock grants one free charge.
5. **Given** the next level is Hard or Super Hard, **When** it is about to start, **Then** its label is shown with a distinct visual treatment.
6. **Given** the player closes the app at any moment, **When** they reopen it, **Then** their progress, Petals, boosters, unlocks, cosmetics and settings are restored.

---

### User Story 3 - 2500 launch levels built from a validated catalog (Priority: P2)

The content team produces the launch catalog of 2500 sequential levels (owner revision 2026-10-15; later levels are post-launch updates):

- Levels 1–100 are heavily curated.
- Levels 101–500 are generated and strongly reviewed.
- Levels 501–2500 are generated locally from progression profiles; higher levels are future updates.

Every level is built from a base picture in the picture library. It is generated solution-first, checked by the
solver, scored and classified as Normal, Hard or Super Hard. It is then published as a stable, versioned level
definition. The game builds each level from its definition. The
same definition always produces the same level.

**Why this priority**: Without a validated catalog, the product cannot sustain long-run players. The level scale is
a launch requirement.

**Independent Test**:

1. Generate a batch of levels for one progression band.
2. Run the validation suite and check that invalid candidates are rejected.
3. Publish the batch.
4. On two devices, check that the published levels build identically.
5. Change the content version and check that already-shipped levels do not change silently.

**Acceptance Scenarios**:

1. **Given** a generation profile for a level band, **When** a batch is generated, **Then** every accepted level passes all invariants and every rejected candidate records the reason. The invariants are: solvable without boosters, exact per-variant accounting, no mechanic before its unlock level, no unavoidable hidden-information failure, and a readable palette.
2. **Given** a published catalog, **When** the app or the content is updated, **Then** no shipped level number silently gets a different level unless the change is a deliberate, versioned content fix.
3. **Given** a bug report with app version, level number and content version, **Then** the team can rebuild and replay exactly that level.
4. **Given** the launch catalog, **Then** all of its 2500 launch levels are playable offline right after install.
5. **Given** a new content pack is published, **Then** players receive the new or fixed levels without installing a new app version.
6. **Given** a base picture from the library, **When** a level is generated from it, **Then** the visible top layer of every cell follows the picture's color roles mapped to exact variants. The subject is recognizable at level start, and the finished picture is available for the reveal and the Collection.
7. **Given** a base picture that was already used, **When** it is used again, **Then** the new level differs in role-to-variant mapping or mirroring and in Source design, and it comes at least 50 levels after the previous use.

---

### User Story 4 - Mechanics expand on a planned roadmap (Priority: P3)

As Level N grows, new board and source mechanics appear one at a time. Each follows the same pattern: showcase,
then practice, then combination. The main ones are:

- stones;
- keys and locked pods;
- connected pods;
- layered tiles;
- garden gates (heavy blockers);
- the Fountain;
- a locked waiting slot;
- mystery pods and mystery tiles, only if their fairness validation passes.

After about Level 500, new core mechanics become rare. Variety then comes from pictures, variant sets, source layouts
and difficulty profiles.

**Why this priority**: The core loop is complete without these mechanics. They provide long-run depth and variety.

**Independent Test**: For each mechanic, play its showcase level and one combination level. Check every acceptance
scenario below.

**Acceptance Scenarios**:

1. **Given** a key lies on a target tile, **When** that tile's supporting layer is cleared, **Then** the key is collected without costing extra work, and its paired lock opens. The lock can be on a pod, a slot or a gate.
2. **Given** a locked pod is exposed, **When** the player taps it, **Then** it is not committed and the game highlights the key it needs. Pods behind it stay buried until it leaves.
3. **Given** connected pods are exposed and there are enough free usable slots, **When** either is tapped, **Then** all of them are committed together, each to its own slot. **Given** there are not enough free usable slots, **Then** the tap is refused with feedback.
4. **Given** a layered tile `Leaf → Violet Bud`, **When** its Leaf layer is cleared, **Then** Violet Bud appears in the same cell and an active Violet pod starts on it automatically.
5. **Given** a Fountain requires, for example, 6 Water tiles around it to be restored, **When** the condition is met, **Then** a visible board change happens, such as a route opening or a layer being revealed.
6. **Given** a level with a locked waiting slot, **Then** only four slots are usable until its key is collected.
7. **Given** a mystery pod (`? ×12`) is committed, **Then** its exact variant is revealed. The variant is fixed in the level data, and the level never forces a blind guess.
8. **Given** a mystery tile becomes reachable, **Then** its exact variant is revealed.

---

### User Story 5 - Boosters and Petals help recover from mistakes (Priority: P3)

Four boosters unlock during onboarding, each with one free charge:

- **Extra Slot** (L3) adds a sixth slot for the level.
- **Shuffle** (L4) rearranges the Source Tray.
- **Return** (L6) sends a waiting pod back to the Source Tray.
- **Bloom Burst** (L9) clears one exact variant.

Petals are earned from wins and milestones and are spent on boosters. When a level jams, the player can use an
eligible booster or a limited rewarded-ad rescue, or restart.

**Why this priority**: Boosters turn tactical mistakes into recoverable moments and drive the economy. No level
requires them.

**Independent Test**: Reach L9 and use each booster's free charge in a level. Earn Petals and buy a booster. Jam a
level and recover it with Extra Slot and then with the ad rescue.

**Acceptance Scenarios**:

1. **Given** the player uses Extra Slot, **Then** a sixth usable slot appears until the level ends. No second Extra Slot can be active in the same level.
2. **Given** the player uses Shuffle, **Then** only the remaining eligible Source Pods are rearranged; waiting pods are unaffected, locks stay attached to their pods, and connected pods stay connected. If any arrangement can still be won, the result can be won.
3. **Given** the player uses Return on an unfinished waiting pod, **Then** its remaining count goes back to the top of its original Source stack, and the slot frees up. Tiles already cleared stay cleared.
4. **Given** the player uses Bloom Burst on a visible exact variant, **Then** that variant is removed from the level consistently (see FR-050), and per-variant accounting still reconciles.
5. **Given** a jam, **When** the player watches a rewarded ad for a rescue, **Then** they receive the rescue effect. The rescue is available at most once per attempt.
6. **Given** a booster could have no effect in the current state, **Then** its button is disabled.
7. **Given** the player wins without boosters, **Then** they earn the clean-clear bonus on top of the base Petals.

---

### User Story 6 - Store, ads and daily rewards (Priority: P4)

- **Daily Reward** unlocks at L7: the player claims small rewards every day *(since 2026-10-09: five steps a day, two
  claimed as they are and three after an optional rewarded ad, FR-055 as amended)*.
- **The full Store** opens at L12. It sells Petal packs, boosters, Remove Ads and an optional starter pack. Cosmetics
  join after the Wardrobe unlock.
- **Rewarded ads** are always optional and started by the player. They offer a jam rescue, a free booster, a doubled
  win reward or a daily bonus.
- **Interstitial ads** appear only at natural post-win transitions, outside onboarding, with a frequency cap. Remove
  Ads turns them off.
- **Purchases** can be restored on a new device.

**Why this priority**: This is the business layer the user chose for launch (answer B). It must never block or break
the puzzle.

**Independent Test**:

1. Play through L12.
2. Claim the daily reward on two different days.
3. Buy Remove Ads and check that no interstitial appears afterwards.
4. Reinstall on another device and restore the purchase.
5. Play 30 levels without Remove Ads and check that interstitials follow the placement and frequency rules.

**Acceptance Scenarios**:

1. **Given** a level is in progress or the player has just failed, **Then** no interstitial ad is ever shown.
2. **Given** the player owns Remove Ads, **Then** interstitials never appear, while optional rewarded ads stay available.
3. **Given** the player reinstalls or changes device, **When** they restore purchases, **Then** permanent entitlements such as Remove Ads return.
4. **Given** the player is offline, **Then** gameplay, progression and owned boosters work, while store purchases and ads are unavailable and clearly marked as such.
5. **Given** any level, **Then** it can be completed without spending money or watching ads.

---

### User Story 7 - Long-run motivation: leaderboard, milestones, cosmetics, collection (Priority: P5)

- **Leaderboard** (L10): the player sees their rank by highest completed level.
- **Milestones**: every 25 levels bring extra coins, more every 50, 100 and 250 (coins only since 2026-12-27, FR-061).
- **Wardrobe** (L44; L40 before 2026-11-01): cosmetic skins for Bloomlings.
- **Daily Challenge** (L48, L50 before 2026-11-01; may be cut from launch): one optional puzzle a day with its own reward.
- **Collection**: every finished picture is stored and can be viewed.
- **Background themes** rotate automatically by level band, for example daylight garden, pond, orchard and moonlit
  garden.

**Why this priority**: These features keep players at Level 1000–5000 motivated without changing the core rules.

**Independent Test**: Reach L50 and check each unlock. Check the leaderboard rank after completing levels. Equip a
skin. Complete the daily challenge. Open the Collection.

**Acceptance Scenarios**:

1. **Given** the player completes a level after L10, **Then** the leaderboard reflects their new highest completed level once online.
2. **Given** the player reaches a milestone level such as 25, 50 or 100, **Then** its reward is granted once, with a short celebration.
3. **Given** the player equips a skin, **Then** Bloomlings look different but gameplay and tile readability are unchanged.
4. **Given** the player completes the daily challenge, **Then** they get its reward and their main Level N is unchanged.
5. **Given** the player wins a level, **Then** its finished picture appears in the Collection. The Collection is never a level selector.

---

### Edge Cases

- **Fast taps while Bloomlings are moving**: every accepted tap is applied in order against the current logical state. The same sequence of accepted taps always produces the same outcome.
- **A pod is committed while its variant has no reachable tiles**: this is allowed. The pod waits; this is the core risk the player manages.
- **The last free slot is filled while routes are still opening**: a jam is checked only once no automatic event is pending.
- **Two variants of the same family are in the buffer together**: they stay visually distinct, and each responds only to its own tiles.
- **A layered tile reveals a variant for which a pod is waiting**: that pod starts automatically.
- **A key is collected while its locked pod is still buried**: the pod is unlocked and becomes selectable once exposed.
- **No waiting pod can progress, and no Source Pod can be committed** (for example, only locked pods remain, or connected pods need more slots than are free), **while required work remains**: this is treated as a jam, with the same recovery options.
- **Win and jam conditions are met at the same moment**: the win takes precedence.
- **The app goes to the background or is interrupted during a level**: the level pauses and resumes exactly where it was. If the app is killed, the level restarts from its beginning.
- **A content update changes the level the player is currently on** (a deliberate fix): the player's level number is kept, and the new version applies from the next attempt.
- **Offline at a jam**: ad rescue and store purchases are unavailable. Owned boosters and Restart still work.
- **Bloom Burst is used on a variant that also exists in hidden layers**: see FR-050. Accounting must still reconcile, and the level must stay completable.
- **Leaderboard submission from a modified client** that jumps levels impossibly or uses an incompatible content version: the submission is rejected by sanity checks.
- **A generated candidate reaches the solver with an ambiguous palette** (two confusing variants in one board): it is rejected.
- **Layered tiles, keys or specials inside the picture**: only the visible top layer must follow the picture. Hidden layers, keys and specials may deviate, as long as the subject is still recognizable at level start.
- **A picture needs a color that no allowed variant can express in its band**: the role is mapped to the closest allowed variant in the color language, or the picture is not used in that band.

## Requirements *(mandatory)*

### Functional Requirements

#### A. Board, target variants and pictures (docs 01, 03, 05, 12)

- **FR-001**: The board MUST be a dense grid of full cells. Each cell MUST be exactly one thing:
  - open (restored) ground;
  - a target tile of one exact variant, possibly with layers beneath;
  - a mystery tile;
  - a blocker (stone, heavy blocker or gate);
  - part of an environmental object (for example, the Fountain).

  A key may lie on a target tile. No cell may look partially occupied.
- **FR-002**: The four Bloomling families (Sprig, Bloom, Drop, Twig) MUST be character families only. The gameplay type MUST be the exact target variant. The launch pool MUST contain these 8 variants:

  | Family | Variants |
  |---|---|
  | Sprig | Leaf (green), Moss (teal) |
  | Bloom | Flower (pink), Violet Bud (purple) |
  | Drop | Water (blue), Dew (cyan) |
  | Twig | Wood (brown), Acorn (orange) |

  The game MUST support at least 12 variants without new rules. Examples of future variants: Vine (lime), Berry (red), Mist (indigo), Bark (gold).
- **FR-003**: A pod MUST clear only tiles of its exact target variant. A family is never a wildcard.
- **FR-004**: Active variants per level MUST follow these ranges:

  | Level type | Active variants |
  |---|---|
  | Tutorial | 2–3 |
  | Early | 3–4 |
  | Standard | 4–5 |
  | Advanced | 5–6 |
  | Exceptional | 7, only if readability checks pass |
- **FR-005**: Each variant MUST be identified by at least hue and icon. Tiles MUST show simple target symbols, never character faces. Two variants of the same family MUST be as easy to tell apart as two unrelated colors. No pair of variants may appear together in a level until it has passed the readability tests: grayscale/icon, small size, color distance, pod, slot and moving character.
- **FR-006**: Every level MUST be a picture, built as a picture-first mosaic:
  - The level comes from a **base picture**: a small image of a garden-world subject, drawn at board resolution (at most 22×28 cells; amended 2026-10-06, the owner: it was at most 14×16; and from L11 any of the 17 sizes from 14×16 up, as amended on 2026-10-07). The image uses abstract color roles such as petal, leaf, stem, pot or background. Example subjects: flowers, fruit, insects, small animals, garden tools, cozy objects, seasonal motifs.
  - The level definition MUST map each color role to one exact target variant that fits the color language. For example, leaves map to Leaf or Moss; petals to Flower, Violet Bud or Acorn; a pot to Wood; the background to Water or Dew.
  - The visible top layer of every cell MUST follow this mapping, so that the board reads as the subject from the first second.
  - Stones, empty holes and background regions MAY be part of the picture, as long as all mandatory content stays reachable.
  - Hidden layers, keys and specials MAY deviate from the picture, as long as the subject is still recognizable at level start.
  - Owner amendment, 2026-10-15: the 2500-level launch MUST use 2500 unique compositions, each once. Resizing, mirroring, recoloring, background changes or a different Source design MUST NOT count as a new composition. Daily retains its separate pool rules. The existing catalog still uses the former reuse windows; the new art registry must be completed and audited before claiming this requirement is met.
- **FR-007**: Each cleared cell MUST reveal the matching part of the level's finished picture beneath it (restoration reveal). The finished picture is the same subject in its restored look: clean, bright art without tile symbols. It MAY be rendered automatically from the base picture; bespoke illustrations are optional, for example for milestones. Open cells MUST stay visually distinct from active target tiles. On a win, the finished picture MUST be shown in full.
- **FR-008**: Board size MUST range from 11×12 cells in tutorials to at most **36×36 cells** (owner amendment, 2026-10-15: full support for the larger boards, including 24×24, 30×32 and 36×36). Levels 1–10 remain 11×12–12×12. From L11 a board has 224–1296 cells, at most 36 per side; up to 288 cells is regular, above that is big. The whole board MUST fit without scrolling or zooming. Occupancy MUST be 75–95%. Import, generation, solver, validation, packs, both clients, win and Collection MUST support the same ceiling. Existing boards retain their definitions and balance; 22×28/616 cells remains the old difficulty/profile anchor, and larger areas scale beyond it. Enabling a size does not automatically replace existing catalog levels or supply 2500 new compositions. Simple recognizable subjects belong on smaller grids; unusual story compositions use 22×28 or large grids.
- **FR-009**: Each level MUST have at least one Garden Entry, by default at the bottom center. Some levels MAY use two entries or a side entry.
- **FR-010**: A target MUST count as reachable only when an orthogonally connected route of open cells leads from a Garden Entry to a side of that target. Diagonal contact does not count. Blockers are never walkable.

#### B. Source Tray and Waiting Buffer (doc 02)

- **FR-011**: The Source Tray MUST consist of stacks of Spirit Pods. Only the exposed pod of each stack is selectable, and removing it exposes the next one. The number of stacks varies by level, from 2 to 6. A Hard or Super Hard level MUST have at most 3 stacks. *(Amended 2026-10-08, the owner: "4 are passed quite fast, even Super Hard"; before, every class drew from its band's range.)*
- **FR-012**: Each pod MUST show, in this order of prominence: exact variant icon, exact variant color, count, and family silhouette. It MUST also show any state: connected, locked or mystery.
- **FR-013**: Visibility MUST follow these rules:

  | Pod type | What is visible |
  |---|---|
  | Ordinary | Variant and count |
  | Locked | Variant, count and lock |
  | Mystery | `?` and count |
  | Connected | A visible link across all members |
- **FR-014**: Tapping an exposed, selectable pod MUST move it to the first free usable slot. If no usable slot is free, the tap MUST be refused with feedback and no state change. Amended 2026-10-05 (the owner: "quick taps stack pods one after another and bypass the jam"): a slot counts as free for a tap only once it shows no pod on screen. The rules free a finished pod's slot at once, while its Bloomlings may still be at work; a tap made before that slot empties on screen is refused like a tap with no free slot (the same feedback), and the rules never see it. A connected group needs as many slots free on screen as it has pods.
- **FR-015**: The Waiting Buffer MUST have exactly 5 slots by default. Slots show the pod's variant, remaining count and waiting/active state. Pods in slots cannot be reordered manually.
- **FR-016**: The player MUST be able to commit more pods while Bloomlings are working. The player MUST never tap target cells.

#### C. Work rules (doc 01)

- **FR-017**: One work unit MUST clear exactly one visible tile-layer of the pod's exact variant and lower the pod's count by 1.
- **FR-018**: Active pods MUST work automatically and at the same time on reachable tiles of their exact variants.
- **FR-019**: When fewer matching tiles are reachable than the pod's count, the pod MUST clear what it can, stay in its slot, and resume automatically when more tiles become reachable.
- **FR-020**: When several active pods share an exact variant, the oldest slot MUST get priority. Pods of different variants of the same family are independent.
- **FR-021**: When more matching tiles are reachable than a pod needs, the tiles MUST be chosen by a fixed rule that players can anticipate: nearest to a Garden Entry by route distance first, then a fixed tie-break order.
- **FR-022**: A pod MUST leave only when its count reaches 0. Its slot MUST become free at once.
- **FR-023**: For each exact variant, the pod counts MUST add up to the visible plus hidden tile-layers of that variant. Accounting is never per family.
- **FR-024**: The same level definition and the same sequence of accepted taps and booster uses MUST always give the same logical outcome. The outcome MUST never depend on animation timing, the fast-forward setting or the device. Mystery values are fixed in the level data.

#### D. Win, jam and restart (docs 01, 09, 11)

- **FR-025**: A level MUST be won when all required target layers are cleared and all mandatory specials are resolved. The win sequence is: reveal of the finished picture → reward → Next.
- **FR-026**: A level MUST jam only when all of the following hold:
  - the level is incomplete;
  - every usable slot is occupied;
  - every active pod has zero reachable matching tiles;
  - no automatic event is pending.

  A full buffer in which any pod is still progressing is not a jam. The situation where no pod can progress and no Source Pod can be committed MUST be treated as a jam.
- **FR-027**: The Jam screen MUST keep the board visible. It MUST offer eligible boosters, a rewarded-ad rescue limited to one per attempt, and Restart. It MUST never force the Store screen.
- **FR-028**: Restart MUST rebuild the level from the same definition.
- **FR-029**: There MUST be no timer and no move limit.
- **FR-030**: The player MUST be able to pause, restart or leave a level at any time without penalty (FR-040).

#### E. Mechanics and unlock roadmap (docs 03, 04, 07, 13)

- **FR-031**: Systems, boosters, mechanics and new variants MUST unlock at the levels in the *Unlock Roadmap* below. A level MUST NOT contain a mechanic before its unlock level. Two major mechanics MUST NOT unlock at the same level. Each new system MUST be demonstrated at its unlock level or within 1–2 levels. Each new mechanic MUST follow showcase → practice → combination. A new variant needs only one clean level, then one mixed level.
- **FR-032**: **Stone**: MUST be permanent, not clearable and not walkable.
- **FR-033**: **Key**:
  - A key MUST lie over a target tile without hiding its icon or color.
  - It MUST be collected when that supporting layer is cleared, at no extra work.
  - It MUST resolve exactly one paired lock: a locked pod, a locked slot or a gate.
- **FR-034**: **Locked pod**: MUST stay unselectable until its key is collected, and MAY bury the pods behind it.
- **FR-035**: **Connected pods**:
  - Tapping any member MUST commit all members together, each into its own slot.
  - If there are not enough free usable slots, the tap MUST be refused.
  - Members MAY mix families and variants.
  - After placement, each member behaves independently.
  - Pairs unlock first; triples are an optional late candidate.
- **FR-036**: **Layered tile**:
  - It shows its current variant plus a clear indicator of the next layer's variant on a board of up to 288 cells. *(Amended on 2026-10-06 by the product owner: it was on every board.)* The level data MUST store the board look (`boardLook`), never chosen per device: `peek` for boards of up to 288 cells (candy tiles with their icons and the next-layer chip) and `icons` for boards over 288 cells (icons only, the next layer hidden). Data written before the field existed peeks. On an `icons` board a layered tile MUST NOT show its next layer; clearing the top layer reveals it as a surprise.
  - Clearing the top layer reveals the next variant, which may belong to another family, and MAY wake an active pod.
  - Allowed depth is 2 at first and 3 later; deeper stacks are exceptional only.
  - Every layer counts in per-variant demand.
  - The hidden layers of an `icons` board MUST pass a player-information fairness check, as mystery tiles do (FR-039): no level may force a blind guess about where they lie. The check is sampled, not a proof (research R8b): a solver that uses only what the player sees MUST win the real level and every sampled placement of the same hidden layers that can be won at all, and most sampled placements MUST be winnable. An `icons` board MUST NOT hold more than 72 hidden layers, nor any mystery tile or pod, which the check does not cover.
- **FR-037**: **Garden Gate / heavy blocker**: MUST block a route until a clearly visible condition or counter is met. It then opens, making cells walkable or revealing targets.
- **FR-038**: **Fountain**: MUST show a visible exact-variant condition, for example "restore 6 Water around it". Meeting the condition MUST produce a visible board change.
- **FR-039**: **Locked slot**: one of the five slots MUST stay unusable until its key is collected. **Mystery pod** and **mystery tile**:
  - A mystery pod MUST reveal its exact variant when committed.
  - A mystery tile MUST reveal its exact variant when it becomes reachable.
  - Both MAY ship only if the player-information solver shows that no level forces a blind guess.
  - Otherwise the roadmap substitutes another validated mechanic.

  Other late mechanics (chest, statue, bridge, connected triple) ship only if validated before launch. The game MUST NOT contain combat, timers, random spawning, manual path drawing or permanent hero power upgrades.

#### F. Boosters, Petals and recovery (docs 09, 10)

- **FR-040**: A failed or abandoned attempt MUST cost nothing. Restarts MUST be unlimited and free, and there MUST be no lives or energy system (doc 10, "No lives baseline").
- **FR-041**: Petals (soft currency) MUST be earned per level: a base amount, plus a clean-clear (no-booster) bonus, plus a Hard/Super Hard bonus. Petals MUST also come from milestones and optional rewarded ads. Prices MUST NOT inflate with the level number.
- **FR-042**: The four boosters MUST unlock at L3 (Extra Slot), L4 (Shuffle), L6 (Return) and L9 (Bloom Burst). Each unlock MUST come with a demonstration and one free charge. *(Amended on 2026-10-05 by the product owner: the demonstration is a guided spotlight that dims the screen and makes the player tap the booster, and for Return a slot, for Bloom Burst a tile; that guided use is free: it takes no charge, so the free charge stays for later, and it does not cost the clean-clear bonus (FR-041). Return's starts once a pod waits in a slot. Spec 005 FR-035, research D27.)*
- **FR-043**: **Extra Slot** MUST add one extra usable slot until the end of the current level. At most one extra slot can be active.
- **FR-044**: **Shuffle** MUST rearrange only the remaining eligible Source Pods. Waiting pods are unaffected, locks stay attached to their pods, and connected pods stay connected. If any arrangement can still be won without further boosters, the result MUST be winnable. Each use consumes a charge. The result MUST look shuffled to the player whenever a winnable arrangement that looks different exists within the budget *(amended 2026-10-06, the owner: "I press it and they don't shuffle"; research R10 step 6)*.
- **FR-045**: **Return** MUST move one unfinished waiting pod, with its remaining count, back to the top of its original Source stack. Cleared tiles stay cleared.
- **FR-046**: Every level MUST be winnable without boosters; FR-080 validates this. A booster that can have no effect MUST be disabled.
- **FR-047**: Boosters MUST be obtainable through unlock grants, the Daily Reward, the album's chests, events, Petal purchases, rewarded ads and in-app purchase bundles. *(Amended on 2026-12-27 by the product owner: levels give coins only, so the level-completion drops and the milestones' boosters are gone.)*
- **FR-048**: Recovery MUST stay limited: at most one extra slot at a time, each booster use consumes a charge (but the guided first use at its unlock, FR-042 as amended on 2026-10-05), Bloom Burst is the most expensive booster, and the ad rescue is available once per attempt.
- **FR-049**: No booster, cosmetic or reward may change the exact-matching rule or give Bloomlings extra power.
- **FR-050**: **Bloom Burst** MUST let the player choose one visible exact variant. It then removes every remaining layer of that variant, visible and hidden, and every pod of that variant from the tray and the slots. Accounting stays reconciled. This default follows the doc 09 main proposal; the "limited number of cells" alternative in doc 09 may replace it after solver and economy review.

#### G. Store, ads and daily reward (doc 10)

- **FR-051**: The Store MUST open fully at L12. It sells Petal packs, boosters, Remove Ads and an optional starter pack. Cosmetics join after the Wardrobe unlock. *(Amended on 2026-10-06 by the product owner: the Animations tab, which sells the board's clearing styles (FR-063 as amended, spec 005 FR-038), shows from L12 with live previews. Its styles can be bought from L40, as the other cosmetics (the Wardrobe moved to L44 on 2026-11-01; the styles keep L40). Amended again on 2026-10-06: every purchase, in the Store
or anywhere else (a booster that buys its charge in a level, a profile avatar, the Remove Ads card), MUST first ask for
confirmation on a card that names the item and its price; nothing is spent before its Buy and a cancel buys nothing.
For real money the confirmation comes before the platform's purchase flow. Spec 005 FR-040.)*
- **FR-052**: Rewarded ads MUST always be started by the player and optional. They MAY be used for: jam rescue, a free booster, an extra win reward, and an optional daily bonus.
- **FR-053**: Interstitial ads MUST appear only at post-win transitions. They MUST never appear during a level, immediately after a fail, or during onboarding (Levels 1–10). They MUST be capped by both time and level count.
- **FR-054**: Remove Ads MUST disable interstitials and keep the optional rewarded ads. Permanent purchases MUST be restorable on reinstall or on a new device, and MUST NOT depend only on local storage. *(Amended on 2026-10-04 by the product owner: besides the Store's row (FR-051, from L12), Home offers Remove Ads from L1 through its No Ads scene and a Remove Ads card of its own, until it is owned; spec 005 FR-032, FR-033. Docs 11 and 13 list Remove Ads in the Store only.)*
- **FR-055**: Daily Reward MUST unlock at L7, with one claim per calendar day. *(Amended on 2026-10-09 by the product owner: every UTC calendar day the Daily Reward offers the same five steps, claimed in order: 1 claimed as it is for 20 Petals, 2 after a rewarded ad for 30, 3 after an ad for 40, 4 claimed as it is for 50, 5 after an ad for 80 (Remote Config `daily.reward.step1` to `step5`; 220 a day with every ad). The next day the steps start again from step 1, whatever was left; the claim date still only moves forward, so a clock set back gives nothing. The ad steps are optional rewarded ads (FR-052); until the ads pay, a stand-in pays them. The streak no longer changes the amounts (it was 20 Petals plus 5 a consecutive day, capped at 7 days); Home no longer opens the card by itself and shows a "!" on its Daily scene until the card is opened that day, spec 005 FR-050. Docs 10 and 13 still describe one simple daily claim.)*
- **FR-056**: No level may require spending money or watching ads. This follows from FR-046 and FR-080.

#### H. Progression, Home and long-run motivation (docs 07, 08, 11, 13)

- **FR-057**: Progression MUST be one linear sequence of levels, Level 1 → 2 → … → 5000+. Each win unlocks the next level. There MUST be no level map, no level chooser and no level groupings. The flow is Launch → Home → Play → Level N → Win → Next.
- **FR-058**: Home MUST show: the logo, Level N, Play/Continue, Petals, Settings, the Store (once unlocked), a teaser for the next milestone (for example, "Level 100 reward in 12"), and the leaderboard rank (after L10). *(Amended on 2026-10-04 by the product owner: the leaderboard rank shows only on the Leaderboard page, not on Home; the Store and the other features are the bottom menu's places, spec 005 FR-030. Home also shows two promo scenes: No Ads from L1 until Remove Ads is owned, and the Daily Reward from its unlock, spec 005 FR-032.)*
- **FR-059**: Every level MUST have a class: Normal, Hard (label from L5) or Super Hard (label from L10). The class is shown before the level starts, with a distinct visual treatment and higher rewards. From L11 on, every 100 consecutive levels MUST contain 15–25 Hard and 6–10 Super Hard levels, spaced irregularly (tuning targets from doc 07: Hard every 4–6 levels, Super Hard every 10–15). The level after a Super Hard is a relief level. A practice level (FR-031) is never Super Hard *(amended 2026-10-06, the owner: practice levels are never Super Hard; a Super Hard that the schedule puts on one moves to the next level that is not a showcase, a practice or a milestone level, and the practice level takes that level's class)*. Difficulty moves in waves and does not rise monotonically.
- **FR-060**: The number of active variants MUST grow gradually:

  | Level | Active variants |
  |---|---|
  | L1 | 2 |
  | L2 | 3 |
  | L11–25 | 3–4, with all four families present by L20 |
  | from L32 | 5 is normal |
  | from L70 | 6 in Hard levels |
  | from ~L300 | 6 in advanced profiles |

  New variants join the global pool at milestones (for example L45 and L200) without any player choice.
- **FR-061**: Milestone rewards MUST be granted exactly once each:

  | Cadence | Reward |
  |---|---|
  | Every 25 levels | 50 coins |
  | Every 50 levels | 100 coins |
  | Every 100 levels | 300 coins |
  | Every 250 levels | 500 coins |

  *(Amended on 2026-12-27 by the product owner: "remove these rewards, they are hidden; find all the rewards for levels except coins and
  remove them, or we will forget later". The bundles' boosters, the frames, the badges and the leaderboard markers are gone; the coins are
  as they were. `content/roadmap/milestones.json`.)*

  When a level matches several cadences (for example, L100 is a multiple of 25, 50 and 100), only the reward of the largest cadence is granted.

  After about L500, new core mechanics MUST be rare.
- **FR-062**: The Leaderboard MUST unlock at L10 and rank players globally by highest completed level. Ties are ordered by who completed that level first. Submissions MUST pass sanity checks: progress only moves forward, no impossible jumps, and the content version is compatible.
- **FR-063**: Wardrobe MUST unlock at L44. It offers cosmetic skins, hats, trails and expressions with no gameplay effect. Cosmetics MUST NOT reduce tile or pod readability. *(Amended on 2026-11-01 by the product owner, the content-unlocks plan `product/plans/content-unlocks-plan-2026-11-01.md`: the Wardrobe unlocks at L44 instead of L40, with the cosmetic catalogue's first wave.)*
  *Amended 2026-10-05 (the owner):* the profile's avatar pictures (spec 005 FR-037) are profile cosmetics too: four
  free, ten bought once with Petals (300 / 600 / 1200), open from Level 1 on the profile page (not in the Wardrobe or
  the Store), shown only on the profile (Home's avatar, the page, the player's own leaderboard row), never on the
  board.
  *Amended 2026-10-06 (the owner):* the board's clearing styles (spec 005 FR-038) are board cosmetics too. Blossom
  and Munchers are free and play by level. Fireflies, Bubbles, Pushers, Fireworks and Confetti Parade are bought once
  for 5000 Petals each from L40 in the Store's Animations tab, whose previews show from L12. A chosen one plays on every
  level. Every style takes the same time per tile, so none changes the pace or an outcome.
  *Amended 2026-10-11 (the owner):* Blossom moves to the Store as a sixth bought style at the same price; Munchers is
  the only free style and plays on every level until a bought style is chosen (spec 005 FR-038 as amended).
- **FR-064**: Daily Challenge SHOULD unlock at L48 *(amended on 2026-11-01 by the product owner, the content-unlocks plan: L48 instead of L50; a Daily streak for consecutive daily wins is planned, not specified here)*. It is one optional puzzle per day, the same for all players, with a separate reward, and it does not change Level N. If it is cut from launch, the roadmap MUST put another unlock at L48. *(Amended 2026-10-07, the owner.)* Each puzzle MUST show a picture of the Daily Challenge's own, which no other puzzle and no level shows; a subject comes back only after 60 days at least. Every puzzle MUST be on the biggest board, 22×28. Each week MUST have four Normal, two Hard and one Super Hard puzzle. Every puzzle MUST use only the mechanics unlocked by the challenge's own unlock level (L50 when the legacy pool was generated, L48 since 2026-11-01; no mechanic unlocks between them).
- **FR-065**: Every finished picture MUST be added to a Collection that the player can view. The Collection is never a level selector.
- **FR-066**: Background themes MUST rotate automatically by level band. This is visual only; there are no navigable areas.

#### I. Screen layout and ease of use (doc 11)

- **FR-067**: The game MUST be playable one-handed in portrait orientation on phones.
- **FR-068**: The gameplay screen MUST be laid out as follows, with no goals panel (the board itself shows the remaining work):
  - Top: Pause, Level N, fast forward (▶▶▶).
  - Center: the board.
  - Below the board: the Garden Entry and the Waiting Slots.
  - Bottom: the stacked Source Tray, with a compact booster bar.
- **FR-069**: The fast-forward setting MUST change only animation speed, never the outcome. Fast forward plays the
  animation at 3×; its control shows ▶▶▶ with no number and lights up while it is on *(amended 2026-10-06, the owner:
  "the 2x button should really be 3x, but I don't want to show 3x: maybe just >>>, and when the player turns it on it
  lights up as switched on, and then switches off"; it was a 2× setting labelled "1×" or "2×")*. While no pod can be
  tapped (every pod picked, or the level decided), the animation MUST play fast on its own, the speed control lit,
  without changing the player's setting (the owner, 2026-10-04; research R4).
- **FR-070**: Every tap MUST get immediate feedback. Selectable, locked, waiting, active, stuck and jam-risk states MUST be communicated visually, with minimal text. Bloomlings MUST stay small enough not to hide tile state. *(Amended on 2026-10-06 by the product owner: on a page that scrolls (the Store, the Wardrobe, the Collection, the Leaderboard, the profile's edit card) a drag MUST never tap: a tap fires only when the finger lifts within 10 dp of where it went down, and a longer drag turns the page. Spec 005 FR-041.)*
- **FR-071**: When the second variant of a family first appears, the game MUST show both side by side with one short message, for example "Match the exact symbol". It MUST then show the first variant's pod ignoring the sibling's tile. The explanation is not repeated later.
- **FR-072**: Accessibility: every variant MUST have its own icon, with enough color distance and readable counts. Palettes MUST be tested for colorblind safety. Hue alone MUST never carry meaning.
- **FR-073**: Settings MUST offer music, sound effects and haptics toggles, plus restore purchases.
- **FR-074**: Gameplay, progression, owned boosters, locally earned rewards and settings MUST work offline. Leaderboard, cloud sync, ads, purchases and remote tuning MAY require a connection.

#### J. Level catalog and content pipeline (docs 06, 14, 15)

- **FR-075**: The launch catalog MUST contain 2500 sequential levels (owner revision 2026-10-15), configured in `content/launch.props`. Generation MUST remain local on the owner's computer; later levels are reserved for post-launch updates. Each level MUST be deterministic and verified by the solver.
- **FR-076**: Each level number MUST map to one stable, versioned level definition, identified by level number, definition version, seed and content version. The definition MUST be identical for all players and devices. An app or content update MUST NOT change a shipped level unless a fix is deliberately versioned.
- **FR-077**: The game MUST build each level from its definition. A definition MAY be a compact generation config that the game expands into cells, layers and pods deterministically. The same definition MUST always produce the same level.
- **FR-078**: The launch catalog MUST be included with the app for offline play. Later content packs and level fixes MUST be deliverable without a new app release.
- **FR-079**: Generated levels MUST be produced picture-first and solution-first, in this order:
  1. The base picture and its role-to-variant mapping fix the visible top layer of every cell.
  2. The generator derives the dependency structure from the picture's shape, that is, which regions shield others from the Garden Entry.
  3. It MAY add hidden layers, keys and specials.
  4. It splits each variant's demand into pods and arranges the Source Tray around at least one planned solution.
  5. The solver validates the level.

  Random color painting is forbidden. Hand-curated levels (the Levels 1–100 tier and mechanic showcases) MUST also start from an approved base picture and pass the same validation (FR-080). Each generation profile sets: level band, board size, picture pool (by tags), variant count and allowed variants, entry layout, layer depth, allowed mechanics, source stacks, pod sizes, buffer-pressure target, target difficulty, target duration and Hard/Super Hard mode.
- **FR-080**: Every shipped level MUST satisfy all of the following, and the check MUST fail the release if any level violates them:
  - it is winnable without boosters, with at least one stored solution trace;
  - its per-variant accounting reconciles exactly;
  - it has no inaccessible mandatory content;
  - it has no mechanic before its unlock level;
  - it has no unavoidable hidden-information failure;
  - it has no unreadable palette combination.
- **FR-081**: Every non-tutorial level MUST be losable: at least one sequence of legal taps jams it, so bad choices matter.
- **FR-082**: Every level MUST receive a difficulty score and a Normal/Hard/Super Hard class. The score is based on structure, buffer pressure, variants, specials and scale. The class MAY be overridden manually during curation.
- **FR-083**: The catalog MUST avoid repetition. It MUST reject repetitive sequences: no 3 consecutive levels may share the same active variant set, no 3 consecutive levels may share the same set of mechanics, and the same Source layout signature (stack count plus the ordered pod counts per stack) MUST NOT appear twice within any 50 consecutive levels. Owner amendment, 2026-10-15: L1–2500 MUST use 2500 unique compositions, exactly once each. Different sizes, mirrors, recolors and difficulty arrangements of one scene MUST retain its composition identity and MUST NOT count as new artwork. This replaces the first-100/50-level picture reuse windows for the new launch art; the current legacy picker/catalog has not yet been migrated. Structural duplicate checks complement visual review and do not prove semantic originality.
- **FR-084**: Quality assurance MUST follow the curation tiers:

  | Levels | Required checks |
  |---|---|
  | 1–100 | Manual playtest of every level |
  | 101–500 | Solver plus manual review of every level |
  | 501–5000+ | Solver plus automated invariants plus human sampling |

  Milestone, Hard and Super Hard levels MUST get stronger review in every tier. Every base picture MUST pass the automated picture checks before any level uses it *(amended 2026-10-06, the owner: it was a person's review for recognizability and gameplay usability; the owner approved the procedural style as a whole)*: every role is used and keeps at least the smallest pod's 5 cells, every role's color group has a launch variant or an expansion variant the pool adds at a roadmap row *(amended 2026-10-07, the owner: so Vine's lime roles from L45 and Berry's red ones from L200 can be drawn; the generator keeps such a picture out of the levels before its variant joins and out of the Daily pool)*, the occupancy is 75–95% (FR-008) and the structure metrics are computed. A picture that passes is approved; a person MAY still reject one. Pictures may be hand-drawn, generated, or generated and then edited.
- **FR-085**: Economy values, ad cadence, rewards, feature flags and store offers MUST be tunable remotely without an app release. Core puzzle rules and shipped level definitions MUST NOT be remotely mutable, except through versioned content updates.
- **FR-086**: The team MUST be able to see per-level start, win, jam and booster-use rates for difficulty tuning. Every crash or error report MUST include the app version, level number and content version.

#### K. Profile, save, security and compliance (doc 15)

- **FR-087**: A local player profile MUST be created automatically on first launch, with no sign-in. Signing in with a platform identity (Apple / Google) is optional and enables cloud sync. Sync conflicts MUST preserve the furthest valid progression and all purchased entitlements.
- **FR-088**: The saved state MUST include: highest completed level, Petals, booster inventory, unlock flags, cosmetics, milestone rewards claimed, settings and basic statistics.
- **FR-089**: Purchases MUST be validated. Leaderboard submissions and premium currency MUST be protected in proportion to their abuse risk. Core gameplay MUST NOT require an always-online connection.
- **FR-090**: The game MUST obtain the user consents that platform policies and regional privacy laws require for ads and analytics before using personal data for them.
- **FR-091**: The game MUST NOT reuse Colony Flow's name, characters, art, audio, level pictures or interface graphics. The similarity is limited to gameplay rules and structure.

#### L. Visible stacks and mechanic readability (owner amendment, 2026-10-15)

- **FR-092**: A visible stack MAY contain 2–9 target tiles of one exact variant in one board cell. Its visible count
  MUST decrease by one per cleared tile and the cell MUST open only after the last tile. Pods clear it automatically,
  one work unit per item. It MUST NOT hide a different variant, mystery or a key. Counts MUST participate in exact
  accounting and solver validation and remain public information in fairness checks. The initial roadmap target is
  L110 with practice L111, optional until catalog migration. Counts 2–4 introduce it; up to 9 from L150.
- **FR-093**: Newly generated `gen-1.5.0` levels MUST follow the mechanic compatibility rules in
  `product/16_MECHANICS_AND_BOARD_READABILITY.md`. Keys and key-dependent locks require boards at most 20×24;
  visible stack counters require at most 24×26. Environmental objects with non-key conditions MUST occupy full 2×2 or larger footprints,
  at least 3×3 above width 24 or height 26. Both clients MUST draw one object over its footprint and readable remaining
  counters. Existing definitions retain their play behavior until versioned regeneration. Device readability and
  play comfort require playtesting in addition to logical solvability.

### Unlock Roadmap (from doc 13; indicative level numbers)

| Level | Unlock |
|---|---|
| 1 | Core play: Source Pods, 5 Waiting Slots, 2 variants, Win → Next |
| 2 | Third active variant |
| 3 | Extra Slot (+1 free charge) |
| 4 | Shuffle (+1 free charge) |
| 5 | Hard label/profile |
| 6 | Return (+1 free charge) |
| 7 | Daily Reward |
| 8 | Key preview: the Key mechanic unlocks here by default. A Mystery Pod may take this slot only once the fairness solver passes; the Key then unlocks at L14 |
| 9 | Bloom Burst (+1 free charge) |
| 10 | Leaderboard + Super Hard |
| 11 | Stones |
| 12 | Full Store (Petal packs, boosters, Remove Ads) |
| 14 | Key practice (Key unlock if L8 went to the Mystery Pod) |
| 16 | Locked Source Pod |
| 18 | Connected Pair |
| 20 | All four families regular |
| 25 | Milestone reward |
| 28 | Layered Tile (depth 2) |
| 32 | 5-variant levels routine |
| 35 | Garden Gate / heavy blocker |
| 40 | Wardrobe / skins |
| 45 | Additional variant enters pool |
| 50 | Daily Challenge (or substitute) |
| 60 | Fountain |
| 70 | 6-variant Hard levels |
| 75 | Cosmetic/profile milestone |
| 80 | Locked Waiting Slot |
| 90 | Mystery Tile if fair, otherwise a substitute |
| 100 | Major milestone + theme rotation |
| 110 | Visible same-variant stacks (optional until production migration; practice L111) |
| 125 | Depth-3 layers |
| 150 | Chest (optional) |
| 175 | Advanced connected/locked combinations (profile only) |
| 200 | Major milestone + new variant |
| 225 | Advanced Hard profile |
| 250 | Environmental object #2 (e.g., Statue / Bridge / Seal) |
| 300 | 6 variants normal in advanced profiles |
| 400 | Connected Triple (optional) |
| 500 | Core-system completion milestone; new mechanics rare afterwards |
| 600+ | Prestige every 250/500/1000 levels; occasional new variant/theme |

### Level Band Guidelines (docs 02, 05, 06, 07)

| Band | Levels | Board (cells) | Active variants | Source Pods | Work (tile-layers) | Typical duration |
|---|---|---|---|---|---|---|
| Onboarding | 1–10 | 11×12–12×12 | 2–3 | 3–8 | 95–140 | 45–90 s |
| Early | 11–25 | 14×16–22×28 (224–616) | 3–4 | 10–22 | 150–275 | 1.5–4 min |
| Early-mid | 26–50 | 14×16–22×28 (224–616) | 4–5 | 14–30 | 150–330 | 1.5–4 min |
| Core completion | 51–100 | 14×16–22×28 (224–616) | 5 (6 in Hard) | 15–36 | 150–330 | 2–5 min |
| Combination | 101–500 | 14×16–22×28 (224–616) | 5–6 | 16–40 | 150–360 | 2–6 min |
| Long run | 501–5000+ | 14×16–22×28 (224–616) | 4–6 (7 rare) | 12–40 | 150–360 | 2–6 min |

Pods, work and duration are a regular board's (up to 288 cells). On a big board (289–616 cells) they grow with the cells
in proportion to 288: a 22×28 board takes about 2.1 times as many (amended 2026-10-07, below; the big level row is gone).

Amended 2026-10-05 (the owner: more, smaller cells from Level 1, and slower clearing). The rows were: Onboarding 7×8–8×8,
3–7 pods, work 30–60, 20–45 s; Early 9×10–10×10, 6–12 pods, 50–100, 45–120 s; Early-mid 10×10–12×12, 10–20 pods,
90–180, 45–120 s; Core completion 10×12–14×14, 10–24 pods, 90–180 (Hard 150–300), 45 s–4 min; Combination and Long run
up to 14×16, work 150–300+ and 90–300+, 1–4 min and 45 s–4 min. Work follows the boards (75–95% occupancy, FR-008, plus
layers from L28); the durations are estimates at the halved pace until playtests calibrate them (T155).

Amended 2026-10-06 (the owner: at least 224 cells from Level 11, regular boards of 224–288 cells, and the 22×28 maximum
only for rare big levels in late bands). The rows were: Early 12×12–12×13, 7–14 pods, work 105–150, 60–150 s; Early-mid
12×13–13×14, 11–22 pods, 115–220, 60–150 s; Core completion 13×14–14×16, 12–28 pods, 135–240 (Hard 180–360), 1–5 min;
Combination 11×12–14×16, 15–30 pods, 150–300+, 1–5 min; Long run 11×12–14×16, 10–30+ pods, 100–300+, 1–5 min; there was
no big level. Every regular band now takes the whole regular range, so work is one range for every class. A big level
(the "rare" default of FR-008: every milestone level from L525, always Normal) keeps its band's variants and
mechanics; its icons board gets fewer hidden layers (4–9% of its tiles, at most 72), no mystery and a lower buffer
pressure (peak 1–3 slots) so that the hidden-layer fairness check (FR-036) passes, and its own difficulty thresholds,
because its score grows with its board. The durations remain estimates until playtests calibrate them (T155).

Amended 2026-10-06 (the owner: practice levels are never Super Hard; the difficulty thresholds stay as they are). A
practice level keeps its scheduled class unless the schedule makes it Super Hard: that Super Hard moves to the next
level that is not a showcase, a practice or a milestone level, and the practice level takes that level's class (FR-059 as
amended). With the catalog's schedule only L151 is affected: it is Hard, and L153 is Super Hard.

Amended 2026-10-07 (the owner: "all sizes", often, from L11). From L11 every row takes every board size from 14×16 to
22×28. The pods, work and durations above are a regular board's, at most 288 cells. On a big board they grow with its
cells in proportion to 288, so a 22×28 board at L15 takes 21–47 pods and 321–588 work. A big board keeps its band's
variants and mechanics. It also keeps the icons board's slack of 2026-10-06: fewer hidden layers, no mystery and a
buffer pressure of its own (1–3 slots when Normal, 3–4 when Hard or Super Hard). Its class thresholds go in a straight
line from the band's own at 288 cells to the band's big thresholds at 616, calibrated on 22×28 trials (research R8b). The milestone levels from L525 are no longer the only big levels and are no longer Normal by
rule.

Pod sizes:

| Size | Tiles |
|---|---|
| Small | 5–15 |
| Medium | 16–40 |
| Large | 41–100 |
| Exceptional | 100+ |

Buffer-pressure targets (peak number of occupied slots):

| Pressure | Peak occupied slots |
|---|---|
| Relaxed | 1–2 |
| Normal | 2–3 |
| Tense | 3–4 |
| Critical | 4–5 |

Layout principles:

- The board looks full and reads as a picture of its subject.
- The picture's color regions form the tile clusters: the outline, the parts of the subject and the background. Subjects with organic shapes (petals, leaves, rounded objects) are preferred over rectangular blocks.
- Outer regions shield inner ones, so the order of pods matters. The generator picks pictures and mappings whose nesting fits the band's target difficulty.
- One variant's demand is usually split into several pods.
- Difficulty comes from source ordering and dependencies, never from tile hit points.

### Key Entities

- **Level definition**: level number, definition version, seed, content version, base picture, role-to-variant mapping, mirroring, board mask, Garden Entries, active variant set, cells and layers, specials, Source stacks and pods, keys and locks, connections, difficulty class and score, board look (peek or icons, FR-036 as amended on 2026-10-06), solution trace(s), reward profile.
- **Base picture**: a subject with a grid of color roles (at most 36×36 since 2026-10-15, regular ones 224–288 cells; it was at most 14×16), an optional background region, a finished (restored) look, tags (theme, season, suitable bands) and a review status. Technical variants retain one composition identity; the new 2500-level launch uses each composition once (FR-006, FR-083).
- **Bloomling family**: Sprig, Bloom, Drop or Twig. A character and animation family.
- **Target variant**: the exact matching type. It has a family, color, icon, tile art and pod skin.
- **Cell / tile-layer**: a board position with its content and an ordered stack of layers.
- **Special object**: stone, key, gate or heavy blocker, Fountain, and later chest, statue or bridge. Each has its own visible condition and effect.
- **Spirit Pod**: an exact variant, a remaining count, a stack position, and a state: ordinary, locked, mystery, connected, waiting, active or stuck.
- **Waiting Slot**: its state: free, occupied, locked or extra.
- **Booster**: Extra Slot, Shuffle, Return or Bloom Burst, with unlock level, charges and price.
- **Player profile / save**: progression, Petals, inventory, unlocks, cosmetics, milestones, settings, statistics and linked identity.
- **Milestone**: level number and reward, granted once.
- **Leaderboard entry**: player, highest completed level, and the time it was reached.
- **Generation profile**: the parameters of a level band (FR-079).
- **Content pack**: a version and a set of level definitions and assets.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: In playtests, at least 90% of first-time players finish Level 1 within 2 minutes of first launch without outside help.
- **SC-002**: After Level 10, at least 80% of playtesters can explain in their own words when a level jams.
- **SC-003**: In a glance test with 6 active variants on a 14×16 board, players identify the exact variant of any tile with at least 95% accuracy, and confuse same-family siblings in under 2% of answers. They also tell active tiles apart from restored (open) cells with at least 95% accuracy. The same test passes under a colorblind simulation.
- **SC-004**: 100% of the 2500 launch levels pass every invariant in FR-080 before release.
- **SC-005**: Replaying a stored tap sequence gives an identical outcome in 100% of automated replays, across devices and at both 1× and fast-forward (3×) speed.
- **SC-006**: Median completion times fall within the band targets: tutorial 20–45 s, Normal 45–120 s, Hard 2–4 min.
- **SC-007**: First-attempt win rates meet the targets (tunable): Normal at least 70%, Hard 35–60%, Super Hard 15–40%.
- **SC-008**: Every tap shows feedback within 0.1 s. Animation stays smooth on the lowest supported devices with the largest boards: at least 30 fps, with no frame hitch longer than 100 ms.
- **SC-009**: Progress survives app restarts in 100% of test cases. Permanent purchases are restorable in 100% of test cases.
- **SC-010**: At least 60% of new players reach Level 10 (the Leaderboard unlock) in their first session.
- **SC-011**: The same level number shows an identical level on every tested device and account (100% match).
- **SC-012** (owner amendment, 2026-10-15): L1–2500 use 2500 visually reviewed, unique compositions exactly once. Resize/mirror/recolor copies do not count. The existing legacy catalog is not evidence this target has been fulfilled.
- **SC-013**: In ad-placement tests, no interstitial is ever shown during a level, right after a failure, or before Level 11.
- **SC-014**: In playtest surveys, the game averages at least 4 out of 5 for "easy to understand" and for "relaxing".
- **SC-015**: In a recognition test, at least 80% of players correctly name a level's subject from the board at level start, before any tile is cleared.

## Assumptions

- **Precedence**: the product documents v0.5 (`product/01`–`15`, `LOCKED_CONCEPT_v0.5.md`) are the detailed design. Colony Flow is the structural reference. This spec consolidates both, and where the documents are silent, the spec's own rules apply. The spec adds:
  - FR-021: the deterministic tile-choice rule;
  - FR-026: jam-like "stuck" handling;
  - FR-036: the layer peek indicator (on boards of up to 288 cells; icons boards hide the next layer, as amended on
    2026-10-06);
  - FR-044: the Shuffle winnability rule;
  - FR-045: Return goes to the top of the original stack;
  - FR-062: leaderboard tie-break by time;
  - FR-064: the daily challenge is the same for all players.

  The picture-first mosaic (FR-006 and FR-079, answer A) replaces the silhouette-first approach in doc 05 §5, doc 06
  §1, §5 and §7–8, and doc 12 §10; docs 14 and 15 also referenced board masks. Those documents were updated on 2026-09-29 to match (see `product/CHANGELOG_v0.5.md`); each carries a "Revision 2026-09-29" note. Doc 10 already
  matches the no-lives answer.
- **Open decisions** in the documents, and the defaults used here:
  - Level 8: Mystery if fair, otherwise Key.
  - Bloom Burst: full variant removal (FR-050).
  - Daily Challenge: desired at launch, may be cut.
  - Hard/Super Hard cadence: tunable.
  - Leaderboard: global only.
  - Level 40 cosmetic: to be decided.
  - Variants entering at L45/L200: to be decided.
- **Platforms**: Android and iOS phones, portrait. The high-level technical direction in doc 15 (Unity/C#, deterministic simulation, offline generator and solver, lightweight backend) is input for planning, not part of this spec.
- **Picture library**: if each base picture is used in at most about 5 levels, a 5000-level catalog needs roughly 1000–1500 base pictures. The exact size and sourcing (drawn, generated, or generated and edited) are decided in planning.
- **Economy numbers** are tuning parameters: Petal rewards, booster prices, ad caps and milestone bundles. Starting points are taken from the reference game: a win pays roughly 12–30 Petals, a booster costs 1200–1800 Petals (the owner, 2026-10-05: aligned with the reference game, whose cheapest booster costs 1200 coins; it was 40–60).
- **Out of scope for launch** (doc 14):
  - world map, room builder, PvP, clans, narrative campaign;
  - permanent hero power upgrades;
  - battle pass;
  - 5000 hand-crafted scenes;
  - live events other than the Daily Challenge.
- **Language**: English first. The minimal-text UI keeps localization cheap.
- **Art**: strict flat 2D, calm and minimal, with 4 reusable family animation rigs. A new variant needs an icon, a palette, a tile skin, a pod skin and a small character accent, not a new character (doc 12).

### Owner revision — 2026-10-15: picture quality and launch scope

The launch scope is 2500 sequential levels. Earlier statements requiring 5000+ at launch are superseded; historical
Q&A remains for provenance. The system still supports future expansion, and existing L2501–5000 can stay in source
as reserve. APK packaging and default publication use the shared launch boundary. New picture production prioritizes
distinctive composed scenes over volume; `content/pictures/art-direction.md` describes the pilot and quality criteria.
Prepared picture grids are committed inputs; the owner's computer generates and solver-validates the level catalog
without requiring an online image service. Existing images have not been replaced by this scope change.
