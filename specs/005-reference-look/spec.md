# Feature Specification: Reference Look — the owner's design reference in every element

**Feature Branch**: `005-reference-look`

**Created**: 2026-10-02

**Status**: Draft

**Input**: User description (owner, 2026-10-02, with the design reference `reference.jpg`): "Это идеал дизайна, к
которому мы хотим прийти. Проанализируй каждый пиксель, каждую кнопку, попап, лэйаут и заимплементи все. 3д модели
героев добавятся позже, я их сделаю. Если есть бэкграунд картинки тоже сделаются потом. Сделаешь список картинок что
надо сделать. Остальное сделай сам." And: "Отсюда надо взять то как выглядят кнопки, лэйаут, геймплей, именно
визуально, не то как располагаются элементы, то как элементы расположены у нас и так хорошо, но визуально как выглядят
элементы надо сделать из дизайна; особенно то как выглядит борд; так же скрины прохождения уровня (празднование);
кнопки все; фичи, айтемы; весь визуал!"

## Context

The owner's reference (`reference.jpg`, 1536 × 1024) shows five phone screens and four strips:

1. **Home**: a 3D diorama of the four families around a lotus fountain in a garden with stone arches, the wooden
   "Bloomlings" logo with leaves, a wooden "Level 88" plaque and a big green PLAY button in a wooden rim. A round cream
   settings button and a Petals pill (pink lotus, amount, green "+") sit on top.
2. **Gameplay**: a wooden "Level 88" sign with ivy between a cream Pause button and a cream "2x ▶▶" button. The board
   is a picture made of saturated candy tiles, each with a small embossed symbol. A stone border frames it on a lawn
   with flowers, and little Bloomlings walk around it and out of a stone arch. Below: a parchment tray with five cream
   Waiting Slots (a variant tile and its count below it, the empty slot dashed), four cream booster tiles with dark
   green count badges, and the Source Tray of wooden framed pods (variant tile, count) with stacked frames behind.
3. **Win**: a wooden "Level Complete!" sign with white flowers and leaves, the finished picture, a celebrating 3D
   Bloom on a stone pedestal with light rays and petals, a "+50" reward pill and a green "Next Level" button in a
   wooden rim.
4. **Jam**: a parchment card "No More Space!" with a subtitle, an inset row of the slot contents, a 2 × 2 grid of
   booster buttons (green Extra Slot and Shuffle, blue Return and Bloom Burst, each with an icon on top and a cream
   cost pill below: lotus and price, or ▶ Free), a cream "Restart Level" button and a cream round close button.
5. **Wardrobe**: a back arrow, a wooden "Wardrobe" banner, the Petals pill, a 3D Sprig on a stone pedestal with ‹ ›
   arrows, a parchment name card (name tab, title, description), four family tabs with small hero heads, outfit cards
   (picture, name; the worn one green with a check) and a footer line.

The strips show the four 3D heroes, the eight variant tiles (saturated rounded squares with a symbol), the UI elements
(PLAY, pressed, orange Next, round Pause and 2x, a booster tile, a source pod with a wooden frame and a handle, the
dashed Waiting Slot) and the environment mood (soft light, natural materials, friendly shapes, gentle animation,
premium casual).

The owner's instruction separates two things:
- **What to take from the reference:** how every element looks (buttons, board, tiles, pods, slots, boosters, popups,
  the celebration, signs, cards, pills, badges, icons, materials).
- **What to keep:** our layouts, the position and order of elements on every screen (spec 002 frames), and every rule.

The owner makes the 3D hero models and the background pictures later. This feature delivers everything else in code
and lists the pictures the owner should make (`pictures.md`).

## Clarifications

### Session 2026-10-02

The owner asked for no further questions. These decisions were taken from the reference and recorded in
`research.md`; each one can be revised by the owner.

- Q: Do pods and Waiting Slots keep the spec 004 characters? → A: No. As in the reference, they show the variant's
  tile (a saturated rounded square with its symbol) with the plain count below it. The 2D characters stay as the
  walking Bloomlings and on the Bloomlings sheet; the 3D heroes stay on the meta screens. This replaces spec 004 FR-008,
  FR-009 and FR-012 (research D3).
- Q: Which colors? → A: The reference's saturated "candy" colors. The variant catalog's colors change accordingly,
  keeping every pair readable under the three simulated color vision deficiencies (spec 001 FR-005, research D1).
- Q: The reference draws Water and Dew with the same drop and Wood and Acorn with the same acorn. → A: We keep a
  distinct symbol per variant (spec 001 FR-005: hue alone never carries meaning).
- Q: The reference's booster row shows a trowel and a pinwheel, but its jam card shows Extra Slot, Shuffle, Return and
  Bloom Burst. → A: We use the jam card's four icons everywhere (they are our four boosters).
- Q: The reference writes "PLAY" and "LEVEL 88" in capitals. → A: Labels stay in sentence case (spec 003 FR-025).

### Session 2026-10-02 (owner review of the first result)

The owner compared the first result with the reference ("но оно очень сильно отличается") and decided:
- Q: Do the layouts stay ours? → A: No. Win, Home and gameplay MUST also take the reference's **layout**, not only the
  look of the elements: "лэйаут в win, home, в геймплее". This replaces the "layouts stay" part of FR-002 for these
  screens (FR-020 to FR-025).
- Q: Where does the jam card go? → A: In the middle of the screen, as in the reference ("jam по середине экрана").
- Q: Is the gameplay colorful enough? → A: No ("не такое красочное все"): the board, the tray and the background must
  be as rich as the reference.
- Q: Item and booster icons, board icons? → A: They differ from the reference. The owner will supply pictures of the
  leaves and of the booster icons ("картинки я тебе дам, листочков, иконки бафов"); everything else — every button,
  the layouts, the board and its icons, the boxes the boosters sit in — is ours to build in code (FR-026, FR-027).

### Session 2026-10-02 (the owner's delivery: layered Home and animated heroes)

The owner sent the Home picture in layers and the four heroes as animated models (translated from Russian): "I'm
sending the assets for the Home screen, split into several layers. I'm also sending you the heroes (the files are named
a little differently, but you'll understand). They must be placed the same way as in the reference. The heroes have
animations embedded. Use them. […] Also for the win screen, use the animations too, when the hero appears there."
With it came an updated reference (`4.webp`: Home with Sprig at the left, Bloom behind and above the lotus, Drop at the
right back, Twig at the right front; the win with one hero on the pedestal) and an idle animation guide (`3.webp`).
- Q: What was delivered? → A: `bloomlings_home_assets.zip`, the Home picture in five layers (the garden, the
  fountain's back, the fountain's front, a sheet of soft shadows, drifting petals) with a README giving their order,
  and four rigged FBX models made with Meshy AI, one per family, each with its animation clips
  (`tools/heroanim/SOURCE.md` maps the files to the families).
- Q: Which animations? → A: the owner's table:

  | Hero | Constant | Reaction A | Duration |
  |---|---|---|---|
  | Sprig | breathing + sway | curious head tilt | Idle 4 s / Tilt 2–2.5 s |
  | Bloom | breathing + soft sway | happy bounce | Idle 4 s / Bounce 2 s |
  | Drop | breathing + soft body sway | soft buoyant bounce | Idle 4 s / Bounce 2 s |
  | Twig | breathing + sway | head tilt + tiny bounce | Idle 4 s / Reaction 2 s |

- Q: Where do the heroes stand? → A: "the same way as in the reference": on the painted fountain, Sprig at the left,
  Bloom behind the lotus, Drop at the right back, Twig at the right front. This lifts FR-024's deferral (FR-028).
- Q: And the win? → A: "the win too": the level's hero plays its reaction as it appears, then idles. The milestone
  screen shows the same hero, so it does the same. (Since 2026-10-03 the celebrating hero is Twig, the
  clarification "Twig celebrates" below, and Twig and Sprig by turns since Sprig's model, "Sprig's Blender model".)
- Q: A 3D model in the game? → A: No (constitution VII; decision in research D18). The models never enter the game:
  `tools/heroanim` renders them offline into flat frame pictures, shown on meta screens only.
- Q: When does a hero react on Home? → A: Decided here (research D18): they take turns, one every 6 s (Bloom first,
  1.5 s after Home opens), each at its idle's seam, and a tap on a hero makes it react at once.
- The updated reference differs from `reference.jpg` in four more places that this delivery does not cover; they are
  open with the owner (`pictures.md` H).

### Session 2026-10-03 (the owner's gameplay rule: pods one after another)

The owner reviewed the tray's decks and wrote: "Карточки выбора должны идти друг за другом, а не друг на друге, вне
зависимости от дизайна игры, это правило геймплея. Так чтоб было видно 3-4 ряда. Подстрой размеры боксов." (The choice
cards must go one after another, not on top of each other, whatever the game's design: it is a gameplay rule. So that
3-4 rows are visible. Adjust the boxes' sizes.)
- Q: Which cards? → A: The Spirit Pods of the Source Tray. The deck of FR-021 (the exposed pod in front, the next ones
  as frames peeking above it) drew a stack's pods on each other. Each stack MUST now be a column: the exposed pod in the
  top row and the next pods under it, each fully visible, never overlapping, as spec 003 FR-022a had it. The rule holds
  whatever the look, so a later restyle MUST keep it (FR-021 amended).
- Q: How many rows? → A: "3-4": four when the safe area is at least 1.95 times as tall as it is wide (19.5:9 phones
  and taller), three on shorter screens (16:9, and 18:9 with a status bar). Then the board keeps at least a third of
  the safe height on every phone (research D20).
- Q: Which boxes change? → A: The pods become wider than tall, with the tile at the left and the count at the right.
  The Waiting Slots, the booster boxes and the lines between the rows shrink so four rows fit (FR-021, contracts/look.md
  §6.1).
- Q: Does a rule change? → A: No. Only the exposed pod takes taps (spec 001 FR-011). The waiting pods show what spec
  001 FR-013 allows: the variant and the count, or "?" and the count for a mystery pod. This is presentation only
  (FR-002).

### Session 2026-10-03 (the owner's choice of the pod's look: "E")

The owner reviewed the columns and wrote: "Цифры можно не такие большие; фокус на иконку, цифры можно в углу где-то или
предложи варианты. Сгенерируй варианты, я выберу." (The digits need not be so big; the focus on the icon, the digits
can go in a corner somewhere, or suggest options. Generate options, I will choose.) Six mock-ups of the real tray were
rendered (research D21); the owner answered "E".
- Q: Which look? → A: "E": the owner's icon of the variant alone, larger, over the middle of the tinted panel (no candy
  tile under it); the count in small dark digits with a white outline at the panel's bottom right corner; the frame
  narrowed to 1.3 times its height and centered in its column. The "+N" disc moves to the top left corner, away from
  the count, and a connected pod's link ring to the top right (FR-013, FR-021, contracts/look.md §3.7).
- Q: What about pods without the icon? → A: A hidden mystery pod keeps its "?" tile and a locked pod its padlock, both
  centered; a variant whose owner picture is missing shows its sticker tile there.
- Q: Does a rule change? → A: No. The columns, rows, taps and touch boxes of the previous session stay; presentation
  only (FR-002).

### Session 2026-10-03 (Twig celebrates; Twig's new model)

The owner sent a new Twig and wrote: "Replace the twig fbx with this one, and let it be Twig in the celebration after
the round."
- Q: Who celebrates a won level? → A: Twig, on every win and on the milestone that follows it (`CharacterArt.Celebrant`),
  instead of the family of the level's main variant (FR-028, pictures.md A7). The group still stands in while Twig's
  frames and picture are missing.
- Q: Is the new Twig in? → A: Yes, from its third file. The first (`twig.fbx` from Blender 4.2, its own rig, the clips
  `Twig_Breathing` 3 s, `Twig_SmallBounce` 1.5 s and `Twig_WinCheer` 3 s with an eyelid shape key) carried no colors,
  the second (`Twig_v2.fbx`) named its textures without embedding them; the owner's `Twig.glb` embeds them and replaces
  the Meshy Twig (research D23).
- Q: Which clips, how long? → A: The file's own: `Twig_Breathing` is Twig's idle (3 s) and `Twig_SmallBounce` its
  reaction (1.5 s) on Home; `Twig_WinCheer` (3 s, a jump with the arms spread) is its celebration on the win and the
  milestone, then it breathes (`MotionClip.Win`, `HeroMotionPlayer.Celebrate`). A hero without its own cheer reacts
  there instead.
- Q: Twig looks dark, "as if in shadow"? → A: Its brown texture under the shared light came out darker than the
  others (mean brightness 0.46 against about 0.62). Of six variants the owner chose "H": an even light and a lighter,
  warmer grade of its texture, Twig only (research D23).

### Session 2026-10-04 (the owner's bottom menu, wooden)

The owner, with `bloomlings_bottom_nav_icons_clean.zip` (five icons) and a picture of five bar styles: "We also need to
add a bottom menu. You will find the icons in the zip. On the picture you will find variants. Try the wooden variant."
- Q: Which variant? → A: The wooden one, the picture's second row: a wide warm brown wooden plank across the bottom of
  the screen with wood grain and rounded ends, green vine curls with small white flowers around both ends, thin
  vertical grooves between the five places, the icons on the plank, and the active place in a raised round wooden
  medallion (a lighter wood disc in a darker rim, with vines and two small white flowers) rising over the plank's top.
  Drawn from the kit's wood and leaves (`UiRaster.NavBar`, `NavMedallion`), the owner's five icons on it (pictures.md
  D9–D13), in both builds (FR-030, contracts/look.md §6.7).
- Q: Which places, in which order? → A: Shop, Wardrobe, Home, Leaderboard, Collection. A place shows only once its
  feature is unlocked (a player never sees the button of a locked feature): the Shop from L12, the Wardrobe from L44 (L40 before 2026-11-01),
  the Leaderboard from L10, the Collection once a picture is won; Home always. The shown places keep their order and
  share the bar's width evenly, so early on Home stands alone. (Changed the same day by the owner's last question
  below: all five places always show, a locked one with a padlock.)
- Q: Which place is raised, and where does a tap go? → A: The screen's own place: Home on Home, the Shop on the Store
  page, the Wardrobe on the Wardrobe; a tap on it does nothing. The Shop opens the Store page, the Wardrobe the
  Wardrobe, Home returns to Home, and the Leaderboard and the Collection open their cards over Home (from the Store page
  or the Wardrobe, Home first). The click sounds as on every button. (Changed the same day by the owner's last question
  below: the Leaderboard and the Collection open their own pages, and every place raises its medallion on its page.)
- Q: Where does it show? → A: On Home, the Store page and the Wardrobe, always (with all five places since the
  question "always visible" below; Home alone early on before it; and on the Leaderboard and Collection pages since the
  last question); not in
  gameplay, on the win, milestone, jam or pause cards, nor on the splash.
- Q: What leaves Home? → A: The buttons that now do the same thing, so nothing is doubled (the owner had disliked two
  Wardrobe buttons): the Store side button, the Wardrobe button (the profile avatar with its shirt badge; the avatar
  stays in the Wardrobe's profile tab), the Collection side button and the rank pill in the top row (the Leaderboard
  place opens what it opened). Settings, the Petals pill (its "+" still opens the Store), the Daily Challenge's side
  button and the rest stay. Unity's Home demos of the Leaderboard, the Store and the Wardrobe point at the menu's places.
- Q: How does Home make room? → A: The plaque, Play and the teaser row move up so Play and the teaser row end above
  the medallion's top with a small gap; Play keeps the reference's height unless the plaque would rise above 60% of the
  height (on 16:9 phones), then it is a little shorter, so the heroes on the fountain stay in view. The Store page's
  list and the Wardrobe's cards and footer end above the menu too (on 21:9 the Store's cosmetics show three rows of
  cards instead of four). The playtest's dev row (−1, +1, +10, Reset), which lay in that band, moves into the Settings
  card opened from Home.
- Q (the owner's review on the phone, the same day): "Remove the branches to the right and left of the menu itself. And
  make the menu icons bigger: they must take more of the menu's plank, and the free room on the plank must be
  minimal." → A: The plank loses the vines at its ends (the medallion keeps its own leaves and flowers, which lie on
  it, not beside the menu). The plank grows from `0.12W` to `0.14W`, the places share its whole length (`0.04W` to
  `0.96W` instead of `0.12W` to `0.88W`), and each icon is the plank's full height, so the owner's pictures nearly
  touch its top and bottom (their own margin is about 4% a side): 151 px instead of 111 px on a 1080 px wide phone.
  The medallion grows to `0.2W` with its icon 163 px, a little larger than the plank's, and rises `0.03W` instead of
  `0.05W`, so the menu's top stays `0.17W` above the safe bottom and Home, the Store page and the Wardrobe keep their
  layout.
- Q (the owner, the same day): "The menu's places must always be visible. But if some things are available only from a
  level, then on entering the menu's place the page must say that it is only available after reaching level N." → A:
  The five places always show, in their order and sharing the plank as five, from Level 1 (`BottomNav.Order`; which
  are open is `BottomNav.IsOpen`, as the places showed before: Home always, the Shop from L12, the Wardrobe from L44 (L40 before 2026-11-01),
  the Leaderboard from L10, the Collection with its first picture). A locked place keeps the owner's icon, unchanged
  and still tappable, with a small padlock badge at its lower right (the outfit cards' cream badge with the brown
  padlock, 0.34 of the icon, inside the plank's band; the raised place never has one). A tap on it opens its page or
  card as usual, which then shows the locked notice instead of its content: the place's icon large with the padlock
  badge, "Available from level N" in brown title letters and "Keep playing to unlock it!" under it (contracts/look.md
  §6.7). The Store page keeps its garden, header and parchment panel, the notice in place of the tabs and rows; the
  Wardrobe keeps its garden and header, the page's lighter panel holding the notice in place of the hero, the name
  card, the tabs, the cards and the footer; the Leaderboard and Collection cards keep their title and close button,
  the notice in place of the ranks or the pictures (pages since the next question: their panel holds the notice as
  the Store page's does). N comes from each build's own roadmap (`UnlockRoadmap.LevelOf`:
  12, 40 and 10), and the Collection's is 2 (its first picture comes with Level 1's win). A locked Store page is not a
  Store visit: no `store_open`. Rules, the economy and unlocks stay as they are (FR-002).
- Q (the owner, the same day, translated from Russian): "All the menu's places must be a separate page. Not popups."
  → A: The Leaderboard and the Collection become full-screen pages like the Store page and the Wardrobe, in both
  builds (FR-030, contracts/look.md §6.8 and §6.9), on the Store page's frame so the four pages line up: the
  Wardrobe's garden, the page header (the back button, the wooden "Leaderboard" or "Collection" banner with ivy, the
  Petals pill, its "+" opening the Store page once it is open), the parchment panel and the bottom menu with their
  place raised in the medallion. No card opens over Home anymore. The Leaderboard page holds what its card showed:
  the rank rows (as many lines as the data has and the page fits: eight on every phone from 16:9, ten on 19.5:9), the
  player's own row highlighted, the offline or empty line and Refresh. The Collection page holds the count and the
  framed finished pictures, newest first, three to a row and as large as fit, a page at a time between the page arrows
  (twelve a page on 16:9, fifteen on 19.5:9 and 21:9 since the owner's choice below); a tap on a picture shows
  its detail on the page (the picture large, its name and its level), the back button and the system back return to
  the grid and a second back leaves the page; it is never a level selector. From any page a tap on another place goes
  straight to that place's page (or Home); back and the Android system back return to Home (the Store page opened from
  a page returns to that page). Locked, each page shows the locked notice in its panel, as the locked Store page does.
  The data, the rules and the analytics events the cards sent on open (`leaderboard_view`, `collection_open`) stay
  (FR-002).
- Q: Home lost its rank pill to the menu, but spec 001 FR-058 and `product/08` §2 want the leaderboard rank on Home
  after L10. Bring it back, or a rank badge on the menu's Leaderboard place? → A: Neither (the owner, the same day):
  "The rank on Home, no. Only on the Leaderboard page." The rank shows only on the Leaderboard page; spec 001 FR-058 is
  amended with the owner's decision.
- Q: On tall phones the pages leave room: under the Leaderboard's "You" row and over the Collection's page arrows.
  Leaderboard: A, the status line and Refresh right under the rows, or B, the rows filling the panel; Collection: A, as
  many rows as fit with the arrows right under them, or B, the same rows of larger frames? → A: The Leaderboard B, the
  Collection A (the owner, after the preview of 16:9, 19.5:9 and 21:9). The Leaderboard's rows fill the panel: the
  playtest's offline page shows as many placeholder ranks as fit, Unity reads five players above and below the player
  and the top eleven. The Collection shows as many rows as fit, its frames a little smaller (down to 0.84 of their
  full size) when one more row then fits, the page arrows right under the last row: twelve a page on 16:9, fifteen on
  19.5:9 and 21:9 (contracts/look.md §6.8, §6.9).

### Session 2026-10-04 (the owner's notes: the Wardrobe's header on one line; the Store as a page)

The owner: "In the Wardrobe, the screen's header: the elements there are not on one line. They need aligning." and
"The Store must be a separate page, not a popup." and "On Home there are two Wardrobe buttons; keep one, the one with
the hero's icon, but in its bottom right corner put the clothes icon on that round chip."
- Q: Home's Wardrobe button? → A: The profile avatar (the hero's portrait) is Home's one Wardrobe button, the left
  column's first; the shirt button is gone. A green shirt badge sits at the avatar's bottom right (`Kit.IconBadge` /
  `UiKit.IconBadge`: the count badge's disc with a white `ui.shirt`, 0.34 of the avatar), and the profile badge moves to
  its bottom left. Both builds open the Wardrobe from it (Unity: its default page; the Profile tab is inside;
  contracts/look.md §6.4).
- Q: Which line? → A: The back button's middle: the back button, the wooden banner and the Petals pill now share it
  (the banner sat about 0.04 W lower before, 46 px on a 1080 × 2340 phone). The banner's plank is `0.1W` tall, so with
  its ivy it stands about as tall as the back button, and it spans the room between the back button and the Petals
  pill's box less its ivy clusters' reach, so the leaves touch neither on any phone from 16:9 to 21:9; "Wardrobe" keeps
  about 95% of its title size. One kit header (`ScreenLayout.PageHeader`) serves the Wardrobe and the Store page in both
  builds (FR-025, FR-029; contracts/look.md §6.5). Unity's ivy clusters now sit where the playtest's do (both from the
  kit's `GardenLook.IvyBox`).
- Q: What does the Store page hold? → A: Everything the popup offered, on a full-screen page like the Wardrobe
  (FR-029, contracts/look.md §6.6): the Wardrobe's garden, the page header with the "Store" banner, then a parchment
  panel to the bottom of the screen with the Shop / Cosmetics tabs, the Shop's rows (boosters for Petals; the starter
  pack, the booster bundle and Remove Ads, "Unavailable" while purchases are off), larger and filling the page, and the
  cosmetics' outfit cards, as many rows of three as the page holds, with the page arrows when more remain. Prices, the
  economy and every tap's outcome stay (FR-002).
- Q: Where does its back go? → A: Where the Store was opened: Home (its Store button, its Petals "+"), or the Wardrobe
  (its Petals "+"). In the playtest the Android back closes the page, and the Wardrobe, as their back buttons do (it
  left the app before); elsewhere it does what the system does.

### Session 2026-10-04 (the owner's Settings switch for Home's falling petals)

The owner: "Add a button to Settings to remove the petals from Home."
- Q: Which petals, and how? → A: Home's falling petals (the owner's petals layer drifting over the layered Home,
  `bg.home.petals`, and the drawn stand-in's falling petals, `Kit.FallingPetals`), not the Petals currency. Settings gets
  a fifth switch, "Falling petals: On/Off" (`settings.petals`), in both builds, on by default; off, Home shows no
  petals, at once, also when Settings is open over it. The splash keeps them (it fades into Home), and so do the win and
  the milestone. It is saved with the other settings: the save's settings gain an optional `homePetals` (default true,
  so older saves show the petals; spec 001's `player-save.schema.json` and data model, the owner's request). Presentation
  only (FR-002).

### Session 2026-10-04 (the owner's Home header)

The owner (translated from Russian): "Home's header must be like this: `[Settings]     [ Petals 5090 + ]     [Avatar]`.
The Avatar will lead to a separate profile page, we will do that later." The owner's picture shows one row at the top
of Home: at the left the cream round Settings button with the gear; in the middle a large Petals pill (the pink lotus,
the grouped amount "5 090" and the round green "+") with a pink flower and leaves on its top-left corner and another on
its bottom-right corner; at the right a round avatar as large as Settings, a character portrait in a light round frame
with a small flower on it.
- Q: Where does each stand? → A: On one row, on Settings' middle line, from 2.5% of H (FR-024, contracts/look.md
  §6.4, `ReferenceHomeRegions`): Settings `0.13W` at `0.04W` from the left, as before; the Avatar its mirror, `0.13W`
  at `0.04W` from the safe right edge (`Avatar`); between them the Petals pill's box, larger, `0.44W × 0.105W` (it was
  `0.38W × 0.095W` at `0.02W` from the right), centered on the safe area's middle, `0.11W` clear of each. The pill fits
  its amount as before (§3.4, `PetalsPillParts`) and stands centered in its box with its "+" (`align` 0.5). The logo,
  the Daily Challenge (now under the Avatar) and everything below stay where they were; the logo picture's letters still
  start under the row.
- Q: The flowers on the pill? → A: The Play button's leaves and flower (the owner's sprig, pictures.md D7,
  `ui.deco.garden`; `Kit.Decoration` / `UiKit.PetalsPill(decorate: true)`): one on the pill's rounded left end at its
  top, one turned half way on the "+"'s edge at its bottom right (on the pill's right end while the Store is locked and
  the "+" is hidden). They are larger for the pill's height than on a main button (1.2 of it, the bottom-right one 0.9
  of that; `GardenLook.PillDecorationBoxes`) so the flower reads at the pill's size, and never a touch target. The "+"
  still opens the Store page once the Store is open. The pages' Petals pills (the page header) stay as they are.
- Q: What does the Avatar show, and what does a tap do? → A: The profile avatar as Home showed it before the bottom menu
  (FR-061): the player's hero (Bloom, `CharacterArt.ProfileHero`, Unity's `ProfileAvatar.HeroFamily`; in its outfit once
  the Wardrobe is open) on a domed cream disc with a soft green middle, in the chosen profile frame with the profile
  badge at its bottom left; without the shirt badge, since the Wardrobe is the bottom menu's place. It shows from Level
  1 in both builds. A tap presses it like a round button and clicks; until the profile page came (2026-10-05, FR-037:
  now it opens the page and shows the chosen avatar picture), the playtest then said "Profile coming soon" in Home's
  toast, and Unity's Home, which has no toast, only pressed and clicked. The animated heroes' taps stay clear
  of it: the playtest cuts them clear of its touch box, and in Unity its button lies above the stage and keeps its taps.
  Presentation only (FR-002).

### Session 2026-10-04 (the owner's calm backgrounds)

The owner sent `bloomlings_calm_backgrounds.zip` (eight calmer backgrounds: "fewer flowers, less visual noise and
calmer saturation so Bloomlings characters and UI remain the focal point"): "Use them instead of the existing ones."
- Q: Which goes where? → A: By their names, in both builds (the files keep their names, pictures.md B): Home's garden
  `home.jpg` ← `01_home_calm_garden` (through `tools/heroanim/layers.mjs`, under the same fountain layers: its open
  middle takes the fountain and the heroes), the win `win.jpg` ← `02_win_calm_garden_glow` (its round stone stage at
  0.60 of the picture's height, `OwnerPictures.WinStageShare`, was 0.58), the Wardrobe and the Store page
  `wardrobe.jpg` ← `08_wardrobe_calm_garden`, and the gameplay themes: daylight ← `04_lotus_courtyard`, pond ←
  `06_lily_pond`, orchard ← `03_orchard`, moonlit ← `07_evening_fireflies`. `05_home_lotus_fountain_calm` (a garden
  with the fountain painted in) is not used: the heroes stand between the fountain's layers.

### Session 2026-10-04 (the owner's saturation note: the backgrounds at 70%)

The owner: "Background 55–65% saturation → UI 65–75% → heroes 100%."
- Q: Against what? → A: Against the animated heroes, the 100% step (the mean HSL saturation of their frames, 0.656).
  Measured that way the owner's backgrounds sat at 86–105% of the heroes' (the evening garden at 58%) and the UI
  pictures at 119–147%. The ladder as asked (backgrounds 60%, the UI pictures and colors 70%) was built and shown;
  the owner: "Bring it back as it was, and then try lowering only the background to 80%, and show." After 80% and
  70% were shown side by side: "We keep 70." So only the backgrounds change: each owner background is scaled to 70%
  of the heroes' mean saturation (the win ×0.66, the Wardrobe and the pages' garden ×0.68, the gameplay themes ×0.71
  to ×0.82, the layered Home as one scene ×0.73; the evening garden stays, it is under 70% already), lightness and hue
  kept (FR-031, contracts/look.md §1.4). The UI, the heroes, the characters and the board stay as they are.

### Session 2026-10-04 (the owner's note: the pages' titles in the middle)

The owner: "Can we make the screens' names (for example Wardrobe) sit in the middle of the header? Now they are off."
- Q: Where were they? → A: The banner filled the room between the back button and the Petals pill, which is wider
  than the back button, so its middle sat at 43% of W, about 0.07 W left of the screen's middle.
- Q: How does it move to the middle without losing its letters? → A: The banner (and so the title) is centered on the
  safe area's middle on every page (the Wardrobe, the Store, the Leaderboard, the Collection and the locked pages),
  as wide as the Petals pill's side allows with its leaves `0.005W` clear of it. To keep the letters large, the page
  header's Petals pill is a little smaller (its box `0.24W × 0.068W`, "1 240" with its "+" still fits) and the
  banner's ivy clusters are 0.8 of their usual size; "Wardrobe" keeps about 95% of its title size, "Collection" a
  little less, "Leaderboard" about 80% (FR-025; contracts/look.md §6.5). The other signs keep their full-size ivy.

### Session 2026-10-04 (the owner's Home promo scenes: Daily and No Ads)

The owner sent `bloomlings_daily_noads_anim_assets_fixed.zip` (separate layers for "two Home-screen animated promo
buttons", Daily and No Ads, with an animation guide) and asked whether it all made sense; previews were made as GIFs
before any code, and three rounds of the owner's notes shaped them.
- Q: Which Daily? → A: The Daily Reward (spec 001 FR-055, from L7), not the Daily Challenge (L48; L50 before 2026-11-01), whose round button
  moves under the Daily scene.
- Q: The album looks like the Collection's menu icon (a purple album with a flower)? → A: "Ignore it for now, leave it
  as it is."
- Q: When does No Ads show? → A: On Home right away, from level 1, until Remove Ads is owned (the pack's guide:
  "After No Ads is purchased, remove the button from Home entirely"). A tap opens a separate Remove Ads popup card,
  before and after level 12 alike; the Store keeps its own Remove Ads row.
- Q: The No Ads sequence? → A: The owner: "Sprig should push the ads out; it and he disappear and a lotus forms in
  their place." Sprig crouches, lunges and pushes the crossed AD sign off the stand (it tips over its bottom-right
  corner and fades); Sprig hops and is gone; the lotus blooms where they stood and breathes; then it folds away and
  the two come back. The sign stands in front of Sprig, leaning away from it, the palms' tips hidden behind its left
  edge so the push reads as a touch (the owner: "the sign is behind the hero, and it's unclear that he really touches
  it to push; maybe play with the angle or put it in front of the hero"). No lotus while idling.
- Q: The Daily sequence? → A: The owner: "No notification mark at all. The sparkles show beforehand; they belong only
  at the end. The stamp is set too fast." The album squashes and opens; the flower stamp appears over the right page,
  hovers, lifts and presses down (about 0.8 s, the album dipping under it); only then the petals and sparkles burst
  out of the album and fade; the album closes again. No sparkles while idling, no "!" badge (the pack's badge is not
  used).
- Q: Sizes? → A: The owner: "The album came out bigger than No Ads; the sizes should match." The closed album is about
  as tall as Sprig (0.35 against 0.40 of the scene's width with his leaves).
- Q: How often? → A: As the pack's guide asks (No Ads every 8–12 s, the Daily every 10–15 s, never together): both every
  12 s, No Ads 1 s after Home opens, the Daily 6.5 s; the Daily only while today's reward waits, else it idles.
- Q: Does Home still open the Daily Reward by itself? → A: Yes, as before, once a day while the reward waits; the Daily
  scene opens the same card any time (the owner did not choose otherwise; one line to change). *(Changed on 2026-10-09,
  FR-050: no longer; the Daily scene's "!" calls for the card until it is opened that day.)*
- Q: Labels? → A: The stands' wooden plaques carry "No Ads" and "Daily" in the game's letters (`home.promo_no_ads`,
  `home.promo_daily`), so they translate.

### Session 2026-10-04 (the owner's Heroes.glb: all four heroes in one file)

The owner sent Blender exports one by one (`twig2.glb`, `sprig3.glb`, `drop2.glb`, `bloom3.glb`, `bloom4.glb`), then
`Heroes.glb`, and asked whether the heroes could be used from one file. Then: "Bake them all and update", and "Bake
Twig too. We'll sort out the animations later."
- Q: One file or one per hero? → A: One file serves: each hero has its own rig, material and texture, and every clip
  moves only its own rig, so the bake draws each hero alone (research D26; tools/heroanim/SOURCE.md). Separate files
  stay possible.
- Q: What is baked? → A: All four from `Heroes.glb`: Sprig as before (its idle, wave, celebrate and clap); the new
  pink Bloom (a crown of petals) with its breathing and a small jump; Drop with its jump and a breath the bake adds
  (its own breathing moves 0.1%); Twig, delivered without clips, with stand-ins the bake makes (the arms lowered from the
  model's T-pose, a breath, a hop, two jumps with the arms out) until the owner's own come. Their reactions last their
  clips' 1.5 s (Bloom and Drop played 2 s before).
- Q: Their colors? → A: Graded to sit together, with the heroes' mean saturation kept (0.659 against 0.656), so the
  backgrounds keep their 70% (FR-031) unchanged.
- Q: Home? → A: The new Bloom's petals are wide, so it stands a little smaller and Drop further right and taller, its
  face showing beside the petals (FR-028).

### Session 2026-10-04 (Twig and Sprig toned down)

The owner, on the APK with the new Sprig: "Now you can really see that the chestnut is somehow too bright. It needs
to be reduced. And Sprig too."
- Q: How much? → A: To the other two heroes' level: of three toned-down variants each (A, B, C), "B": Twig's light and
  grade softened (brightness 0.73 → 0.62, saturation 0.73 → 0.59), Sprig's texture graded (0.69 → 0.65, saturation
  0.79 → 0.64), against Bloom's 0.63 and Drop's 0.61 (research D25). Their colors stay; only the glare goes.

### Session 2026-10-05 (the owner's note: the celebrating hero looks aside)

The owner: "Why do the heroes on the celebration screen look to the side, their bodies turned?"
- Q: Why? → A: Each hero was baked once, its camera turned by its `yaw` (Sprig -12°, Twig 14°, Drop 10°) so that on
  Home the four turn toward the fountain's middle; the win and the milestone showed the same frames, so the hero
  standing alone in the middle looked aside.
- Q: The fix? → A: The heroes that celebrate (Twig, Sprig) are baked a second time facing the player for the win and
  the milestone: their celebrations and their idle there (`MotionClip.WinIdle`, `HeroMotionPlayer`'s `front`; research
  D28). Home keeps its turned heroes. 168 more frames (900 in all, about 7 MB more).

### Session 2026-10-05 (the owner's visible Garden Entry and guided spotlights)

The owner, on Level 5: "I pick the drops but they do not play, why? Because the way to the board lies through the
logs? That is why there was a gate or an arch? If so, an indicator is needed, a tunnel, but visible; highlight it,
especially in the first round, dim the screen and pick it out." Renders of three entry looks and four ways to draw
attention were made before any code; the owner chose "B + 1a + 1b". Then: "Since we make a screen dimming feature,
when boosters appear in the game, dim and highlight them too, and make the player tap the item so they see right away
how it works. Leave them the item in any case and count the first tap as a demonstration only, since we force it; I
don't know (look at how other games do it), I don't mind leaving or taking the item."
- Q: Why did the drops wait? → A: The rules were right: Level 5's only entry is under the pot of logs, so the water
  and the leaves are out of reach until the logs at the entry are cleared (spec 001 FR-010), and the wood pods are the
  deepest in their stacks. Nothing showed the entry since the arch went on 2026-10-03.
- Q: Does the entry move between levels? → A: Yes: Levels 1–10 have one entry at the bottom middle (on 8-wide boards
  one cell right of the middle); from Level 11 it may be at the bottom left or right, from 51 two entries, from 251 on
  a side (the profiles' `entryLayouts`). So every entry shows its arch, on its side.
- Q: Which look? → A: "B", a small stone arch set in the border beside the entry cell, ivy and a pink flower on it,
  two eyes peeping from its dark opening (FR-034). It replaces the flagged question of 2026-10-03 ("a subtle marker is
  the owner's call"); unlike the retired arch it stands in the border and takes no room from the board.
- Q: When does the spotlight show? → A: "1a": Level 1 lights the arch once ("Bloomlings come in through this arch"),
  then the forced first tap. "1b": the first level whose start leaves an exposed pod's tiles out of reach lights the
  tiles in front of the entry and says to clear them first. In the launch content that is Level 2 (only the leaves are
  reachable there; the owner met it on Level 5, where it lasts longer), so 1b shows on Level 2.
- Q: The boosters? → A: Each booster's unlock (spec 001 FR-042) dims the screen and lights its button; only that tap
  works (forced); Return's and Bloom Burst's then light the slot or the tiles to tap; then a step says the free one is
  still there. Extra Slot, Shuffle and Bloom Burst start as their level opens; Return starts on Level 6 as soon as a pod
  waits in a slot (after the first tap), since before that it has nothing to send back.
- Q: Keep or take the item? → A: Kept (research D27). The guided use is free: it takes no charge, so the unlock's one
  free charge stays for later, and it does not cost the clean-clear bonus. Other games give a small stock with the
  tutorial and spend one of it in the guided use (Royal Match gives three of each pre-level booster at Level 7 "as the
  game shows you how they work"; Diamond Digger Saga gives two or three samples); with one free charge, a free guided
  use ends the same way: the player tried it and still has one. The demo counts as seen at the use, so leaving the
  level never gives the free use again.

### Session 2026-10-05 (the owner's Home tuning in the Home constructor)

The owner: "Home is too busy. Play with the background (blur maybe), the heroes (their size; can you fix their
texture and colors, they look blurry), the logo (remove it maybe, or make it smaller), Play (smaller maybe); the main
idea is that the heroes, the buttons, No Ads and Daily should be sharper, more in focus." Renders of 24 variants were
made first; then, on the owner's question "can you let me drive every setting myself?", a constructor page built Home
from the game's own layers with sliders (research D29). The owner sent these settings (2026-10-05): the background's
blur 4 px; no falling petals; the stage (the fountain with the heroes) ×0.90; the heroes ×1.05, sharpness 0.30,
contrast 110%, saturation 110%; no logo; Play and the "Level" plaque at 80%, both 19 px lower; No Ads and Daily ×1.05,
140 px higher, on a light plate as the buttons have, with a 16 px shadow; the Daily Challenge's sun 61 px lower. "Move
the acorn [Twig] a little to the right, so Drop shows better."
- Q: Where do the settings live? → A: In the kit, so both builds follow them (FR-036): the stage's box
  (`HomeLayers.Stage`, `HeroScale`), Twig's place, Home's regions (`ReferenceHomeRegions`: Play, the plaque, the promo
  scenes, the sun), the plate and the soft shadows (`HomePromo`, `UiRaster.SilhouetteShadow`, `RoundShadow`). The
  garden's blur is in its picture (`home.jpg`, `layers.mjs`); the heroes' sharpness, contrast and saturation are in
  their Home frames (`heroes.json` `home`, `post.mjs`). The pixel values are the owner's on a 1080 px wide screen; the
  kit keeps them as shares of the width (or of the height for the lifts).
- Q: The splash? → A: It keeps the wordmark (it is the brand's moment, and it fades into Home); its fountain and heroes
  stand as on Home, in the same blurred garden.
- Q: The falling petals? → A: Settings keeps its "Falling petals" switch, now off by default; the save's
  `settings.homePetalsOn` replaces `homePetals`, which every earlier save wrote as on, so they start off on every
  device (spec 001 `player-save.schema.json`).
- Q: "19 px lower"? → A: Play, the plaque and the teaser go down by the bottom menu's gap (0.015 W, 16 px on a 1080 px
  screen): the teaser row's touch boxes now end at the medallion's top, which they may not cross.

### Session 2026-10-05 (the owner's profile page and avatars)

The owner (with two screenshots of the reference game's profile and its "Edit profile"): "Make a profile page like
Colony Flow's, in our style. I'm sending a zip with the avatars players can pick. Four of them are default. The rest
are bought with lotuses (Petals)." Then: "There are 10 paid ones in the zip. Split them into different prices; 300 /
600 / 1200 suits me. Achievements will come, but I don't know which yet: put a couple of placeholders. If needed, make
the avatars webp to cut memory, or use the way you cut them before."
- Q: Which avatar costs what? → A: The four `*_default` pictures are free (one per family; Bloom's is a new profile's,
  the hero Home's avatar showed before). Of the ten others, the simpler styles cost 300 (Sprig's ladybug watercolor,
  Bloom's ribbon plush, Drop's sailor sticker, Twig's clay glasses and scarf), the 3D and paper-cut ones 600 (Sprig's
  dewdrops and flower crown, Drop's bubbles and shell, Twig's autumn wreath), the two crowned Blooms 1200 (pearl tiara,
  jeweled crown). The tiers are the owner's; which picture is in which tier is the implementation's proposal, the
  owner's to change (`AvatarCatalog`, Remote Config `economy.price.avatar*`).
- Q: WebP? → A: Unity cannot import WebP without a plugin, so the avatars are opaque 384 × 384 JPEG at quality 88, as
  the backgrounds were cut before: 24 MB of PNG became 540 KB (pictures.md I).
- Q: Where is a bought avatar kept? → A: As a profile cosmetic in the save: `cosmetics.owned` (`avatar.<name>`) and the
  shown one in `cosmetics.equipped.profile.avatar`; the name and the joining day in the new optional `profile`
  section (both schema copies). The name stays on the device (no server sees it yet, so no name check runs).
- Q: Frames and badges? → A: The edit card's Frame and Badge tabs list the owned ones (milestones, the Store) and stay
  locked until the Wardrobe opens (L40), as before; the avatars are open from Level 1.
- Q: The achievements? → A: Three locked placeholder tiles ("Coming soon") and a note, until the owner names them.
  Three stat cells (levels won, pictures, milestones) fill the page with what the save already counts.

### Session 2026-10-06 (the owner's clearing styles)

The owner: "Come up with 5 animations for clearing the board. Take Colony Flow as the inspiration: it is mesmerizing
there, it must be here too." On the first GIFs: "Too fast. Remake them clearly, much slower, so that I see slowly how
everything is done. Again: it must be mesmerizing; in Colony Flow the ants carry, slowly, beautifully, you just sit and
stare." Then: "Come up with 5 more." Of the ten, the owner chose: "Free: Blossom, Munchers; these two alternate in the
game. Paid: Fireflies, Bubbles, Pushers, Fireworks, Confetti Parade (in the Store, with a preview of the animation;
from a certain level, 40 I think; the preview may show before, but they cannot be bought before L40; the price clearly
above the boosters, 5–10 thousand an animation)."
- Q: How do the free two alternate? → A: By level: Blossom on Levels 1–10 (the onboarding: the shorter, plainer look)
  and on odd levels, Munchers on even levels from 12.
- Q (2026-10-11): Which style plays for free? → A: Munchers alone, on every level: "The Blossom animation must be in
  the Store. Munchers stays the main one. Any price, we will review the whole economy later." Blossom is sold with the
  other five at the same price (FR-038 as amended).
- Q: The price? → A: 5000 Petals each for now (Remote Config `economy.price.clearing`), Petals only.
- Q: Where? → A: In the Store, an Animations tab of its own (open with the Store, L12), a card for each style with a
  live preview (the same drawing as the board on a small board of its own), the free pair's card first. Buying opens at
  L40; before that the card shows its price and a padlock, and a tap says from which level.
- Q: The pace? → A: "It must be evened out, but not too fast, or a whole level lasts ten seconds; something in between;
  in Colony Flow they are really slow." Every style takes the same time per tile, 1.1 s a cell from the entry plus
  1.4 s (spec 001 research R4, amendment of 2026-10-06), so no style changes how fast a level plays. Later that day:
  "the base clearing speed must be 1.5 times faster … the speed of each element, of clearing each cell", so every leg
  and the line's gap are divided by 1.5 (`ClearStyles.SpeedUp`): 0.73 s a cell plus 0.93 s, 0.28 s apart. The backlog
  speed-up waits for 60 s of backlog. *(Amended 2026-10-08 after the owner's Colony Flow video: the walk is its ants',
  0.11 s a cell, the line 0.30 s apart, the acts as here; Session 2026-10-08 below.)*
- Q: The other proposals? → A: Carriers, Wave and Gardener are dropped. The names in the game: Blossom, Munchers,
  Fireflies, Bubbles, Pushers, Fireworks, Confetti Parade.
- Q: Packs of Petals for the styles? → A: Later, when purchases come in overall.
- Q: The profile's open points (the avatars' tiers, how the avatars were made, the achievements)? → A: "Choose
  yourself, it does not matter to me. ChatGPT made them." The tiers stay (300 / 600 / 1200), the avatars' source record
  names ChatGPT image generation, and the achievements are named here (FR-037 as amended): Green Thumb (levels won:
  50, 500, 2500), Picture Keeper (pictures collected: 10, 100, 1000) and Daily Gardener (Daily Challenges won: 7, 30,
  100), each a bronze, a silver and a gold tier, shown only (no reward).

### Session 2026-10-06 (the owner's loading screen: the lotus)

The owner: "Come up with a loading screen at the game's start and between levels. Render a few GIF variants for me to
choose from. Do not overcomplicate it, but make it in our game's style." Four variants were rendered from the game's own
pictures (`tools/loading-gifs`): 1 · Sign (the splash with a wooden progress bar; a "Level N" sign dropping on ropes),
2 · Lotus (the logo and the lotus on parchment with a ring of petals filling; an iris closing on the lotus and opening on
the next level), 3 · Tiles (candy tiles popping in as progress; a cascade of cream tiles), 4 · Heroes and petals (the
four heroes hopping in turn; a gust of petals). The owner: "My choice is the lotus."
- Q: For the start and between levels both? → A: Yes: the lotus loader is the splash, and the lotus iris plays between
  levels (the choice covered both GIFs of variant 2).
- Q: Which moves between screens play it? → A: The win's Next to the next level, and the splash opening on the first
  screen. Home's Play, Restart, leaving a level and the Daily Challenge go on as before.
- Q: The interstitial (spec 001 FR-053)? → A: It still shows only at that moment, over the iris' closed cover; the cover
  stays closed until the ad is closed and the next level is up.

### Session 2026-10-06 (the owner removes Home's falling petals)

The owner: "The petals must be removed from the game altogether. We will not need them any more: the setting must go,
and the petals themselves must be removed from the game completely. I mean the petals that fell on the Home screen."
- Q: What goes? → A: Home's falling petals in both builds (the owner's petals layer `home-petals.png` over the layered
  Home, `bg.home.petals`, `HomeLayers.PetalsAt`; the drawn stand-in's falling petals on Home), Settings' "Falling petals"
  switch (`settings.petals`) and the save's `homePetalsOn`. The picture, its slot, its notice and its place in
  `tools/heroanim/layers.mjs` go too.
- Q: The other petals? → A: They stay: the win's, the milestone's and the Wardrobe's falling petals (`fx.petals`), the
  lotus loader's ring (FR-039) and the Petals currency.
- Q: Older saves? → A: Their `homePetals` and `homePetalsOn` are read and ignored; no save writes them any more.

### Session 2026-10-06 (the owner's purchases, the Animations tab and scrolling, playing the playtest APK)

The owner: "Во время любых покупок, нужен попап подтверждения." ("Every purchase needs a confirmation popup.") "Не
понятно как выбрать анимацию, потому что они запускаются и потом останавливаются в магазине. Как будто надо нажать и
держать, но это не понятно юзеру." ("It is not clear how to choose an animation, because in the Store they start and
then stop. As if you had to press and hold, but the player cannot tell.") "В косметик шопе, я пытаюсь скролить, а вместо
этого нажимаются на ячейки и покупаются все косметики подряд. Нужно настроить нажатия там нормально и скрол." ("In the
cosmetics shop I try to scroll, and the cells are pressed instead and every cosmetic is bought in a row. The taps and
the scrolling there must work properly.")
- Q: Which purchases ask? → A: Every one, in both builds (FR-040): the Store's boosters, cosmetics and clearing styles,
  the Wardrobe's items for sale (the playtest), a booster used in a level without charges (it buys its charge), the
  profile's avatars, and every real-money purchase (Remove Ads from its card or the Store, the Petal packs, the starter
  pack, the booster bundle). A card in the game's card style names the item and its price ("Buy Fireflies for 5 000
  Petals?") with its picture, a green Buy and a cream Cancel; nothing is spent until Buy, and a cancel buys nothing.
  Short Petals say so at once without asking.
- Q: And for real money, where the store shows its own sheet? → A: The confirmation comes first, then the platform's
  purchase sheet: the player confirms twice, the second time in the store's own sheet (Unity; the playtest sells nothing
  for money). The card says so ("Your app store confirms the payment next").
- Q: Why did the previews stop? → A: The playtest drew a new frame only while something else moved or a finger was
  down, so the previews ran only under a finger. They now loop all the time (FR-038 as amended); Unity's already did.
- Q: How does a player choose a style? → A: Each card has its button: "Buy" with the price (it opens the
  confirmation), "Choose" for an owned style that is not chosen, "Chosen" with a check for the chosen one; the free
  pair's card reads "Chosen" or "Choose" too. Before L40 the card keeps its price and padlock, and a tap says from which
  level.
- Q: Scrolling? → A: The pages page with arrows; a drag on them now never taps, and a swipe turns the page as the arrows
  do (FR-041): a tap fires only when the finger lifts within 10 dp of where it went down; past that the touch is a drag.
  The board, the tray and the level's buttons keep their quick taps. The confirmation is the second safety net.

### Session 2026-10-07 (the owner's clearing sounds and haptics)

The owner: "Надо придумать звуки и микро-вибрацию для каждой анимации очистки борда. Но они должны быть приятны рукам.
Как в Colony Flow." ("Sounds and micro-vibration are needed for each board-clearing animation. But they must feel
pleasant in the hand. As in Colony Flow.") Decided without a question (the owner was away, building the catalog), to be
reviewed on the listening page and the playtest APK:
- Q: What sounds when? → A: Each style has a collect, played as a tile's clear lands in its slot (the slot's count
  going down, every style's reward moment), and the soft textures of its act on the way, at the moments the look draws:
  Blossom's flower opening, Munchers' three bites, the fireflies breaking off, the bubble being blown, a pushed tile's
  knock on each cell, the firework's fizz and burst, the Parade's two hops (FR-042). Each style's collect fits what the
  tile does: a kalimba note, a woody "bloop", a glass bell, a water-drop "plip", a low marimba, two bell pings, a
  springy "boing".
- Q: Why does it feel like progress? → A: A pod's collects climb a ladder of ten notes, from its first tile to its
  last, whatever its count, and the pod's done chord resolves it. Every note is on the C major pentatonic scale of the
  music, so pods working side by side make a melody and never clash.
- Q: What makes it pleasant and not noisy? → A: Soft attacks and short decays, no harsh highs, the textures well under
  the collects and the collects under the pod done; at most five clearing sounds start within 0.2 s (textures three),
  so fast forward thins the sounds out rather than crowding them.
- Q: And the hand? → A: One micro haptic a tile, with its collect: a single short transient of low strength, its feel
  matching the style (a soft low tick for the flower, a crisp tick for the pop, the heaviest for the pushed tile, two
  quick ticks for the Parade), at most about eleven a second, never over a stronger pattern (a pod done, a booster, the
  win). A phone that renders transients (Android's composition primitives, iOS impact feedback) plays them as such; one
  with amplitude control gets a short soft pulse; one that can only buzz plays no tile haptic at all, since a buzz on
  every tile tires the hand. A pod done gains its own light "ta-dum". The Haptics toggle keeps them all off.
- Q: The Store's previews? → A: Silent: several play at once on the Animations tab. The level tester keeps its plain
  clear note; its one toggle mutes the sound and the vibration together.
- Q: Colony Flow's sounds? → A: None are used (spec 001 FR-091): every sound is synthesized by the game itself; only
  the idea of a soft sound and a light tick for each piece collected is shared.

### Session 2026-10-08 (the owner's Level 54: which pods are linked)

The owner, on Level 54 with the flower pod on top of the third column: "Почему ... когда нажимаю на цветочек в 3 ряду, мне
выдает эту ошибку. Я как юзер не понимаю что не так. Так же связанные поды, было бы не плохо как-то помечать, потому что
вначале там есть линия их связывающая, но потом когда одна колонка идет вперед, линия исчезает и не понятно с кем связаны
поды." ("Why does tapping the flower in the third column give me this error? As a user I don't understand what is wrong.
And the connected pods should be marked somehow: at first a line links them, but once one column moves on the line
disappears and it is unclear which pods are linked.") The pod was connected to a flower pod still under the fifth
column's "+2", so the rules refused the tap (spec 001 FR-035) with "Take the top pod first", and nothing showed the
link: the bar joins members only side by side in one row, and the playtest marked a lone member with nothing. Decided
without a question (the owner left the mark's look open: "a digit, or something else, a stroke"):
- Q: How is a connected pod marked? → A: Every connected pod the tray shows carries the link badge, a white chain of two
  links on a disc of its group's color, over its frame's top right corner (the "+N" takes the top left, the count the
  bottom right), wherever its partners stand; the bar still joins members side by side in one row (FR-043). A chain
  rather than a digit: a digit beside the pod's count reads as a count, and no level has more than one group (about one
  level in eight has one, a pair or a triple), so the group's color and the chain say all.
- Q: And a partner the tray does not show? → A: A smaller link badge sits at the "+N" disc of the column that hides it.
- Q: What does the tap say? → A: A tap on a connected pod on top whose partner is not says "Its linked pod isn't on top
  yet", and the partner, or the "+N" that hides it, pulses twice in the group's color while the pod shakes. "Take the top
  pod first" stays for any other pod not on top (no screen takes such a tap today). The rule is unchanged.

### Session 2026-10-08 (the owner's Colony Flow video: the pace, and haptics that are felt)

The owner sent a 13 s screen recording of Colony Flow (Level 11, a cupcake, 1080 × 2424 at 60 fps, its 2× button grey,
so at 1×): "Can you find the speed at which the board clears or the ants move, so that we use the same speed? And the
vibrations while the board clears must be stronger: now they are barely felt." Measured frame by frame: each slot lets
one ant out every 0.30 s (its count 30 → 29 → 28 → 27 → 26 at 2.4, 2.7, 3.0 and 3.3 s), so a pod clears about 3.3
tiles a second (29 tiles in about 9 s); the ants walk about 330 px a second, on cells of about 36 px, 9 cells a second,
from the slot up to the board, take the nearest tile there and carry it to the nest.
- Q: What changes? → A: The Bloomlings walk at the ants' pace, 0.11 s a cell (`ClearStyles.WalkSpeedUp` 10; it was
  0.73 s, 1.4 cells a second), and a pod's Bloomlings leave the arch 0.30 s apart (`LineGap`; it was 0.28 s). The acts
  at the tile keep their time (`ActSpeedUp` 1.5, 0.93 s a trip), so every style still shows its act; a walker hops every
  two cells (`ClearLook.HopsPerCell`; it was two hops a cell, which at the new pace would shiver).
- Q: And the owner's earlier "in Colony Flow they are really slow"? → A: The video shows why it feels slow: the ants
  walk fast, but each slot lets out only one ant every 0.30 s, the same as ours. So a level does not end in ten seconds:
  only the walk to each tile is shorter (on Level 1, the first water pod's last tile clears at 16.2 s instead of 21.7 s).
- Q: The slot's count? → A: It still goes down at each tile's clear (Colony Flow's goes down as each ant leaves).
- Q: The haptics? → A: Each tile's micro haptic is a crisp transient of 0.7–1.0 (it was 0.28–0.5), clicks rather than
  the faint low ticks, and where transients cannot be composed the predefined click (no longer the tick) or a 14–24 ms
  pulse at 140–200 (it was 8–14 ms at 55–85); the pod done's "ta-dum" is two clicks, 0.8 then 1.0, above them all. The
  90 ms gap between tile haptics stays (FR-042 as amended).

### Session 2026-10-08 (the owner's volume: cells like cubes, buttons laid on a plate)

The owner, with two screenshots of the reference: "Ты можешь клетки поля сделать более объемными, как кубики...но не
кубики. То есть по форме не прям кубы, но верхушка должна ощущаться как верхушка куба. Так же посмотри на кнопки на
скриншоте, обводка объемная и кнопка как будто слегка вылазить из обводки, или как будто кнопку положили на объемную
плоскость. Нам нужен такой же эффект. Попробуй, срендери мне и потом сделаем" ("Can you make the board's cells more
volumetric, like cubes but not cubes: not really cube shaped, but the top must feel like a cube's top. And look at the
buttons: the rim is volumetric and the button seems to come a little out of it, as if laid on a volumetric plane. We
need the same effect. Try it, render it for me, and then we do it.") Rendered for review in five rounds (the preview's
switch, off in both builds until approved):
- Q: The cells? → A: A soft cube (FR-044): a rounded square top whose edges round down, lit from the upper left, over a
  deeper front face, the ground showing round each cube, the symbol on the top's middle. Still flat 2D pictures, no 3D
  scene or perspective (constitution VII): the front face is drawn straight below the top. Not objected to.
- Q: The buttons, round 1 → 2? → A: "The volume of the button's top, without the rim, should be smaller: it is smaller
  on the reference. The rim's color and texture are more wooden, like laminate flooring. The colors also creamier. Even
  the icons on the buttons (>>> for one) look a little volumetric." Version 2: a gentler face, a plate of laminate, the
  glyphs raised. "Version 2 is better in volume. But not yet close in color."
- Q: Round 3 → 5? → A: A caramel cream wood with a board's grain: "The texture is better. The color is still pale"
  (twice), then "Pale" for a warmer, more saturated version 4. A sheet of seven (4a, 4b and 5a–5c more saturated, 6a and
  6b deeper honey wood) on the same Home background beside the reference: "5a", then "between 5a and 6a".
- Q: What is in? → A: Every icon button, the speed pill and the profile avatar's border (FR-044): the wooden plate whose
  border rounds over (caramel laminate, its front side under it, a deeper outline, a groove and the face's soft shadow
  in its opening), the cream face raised on it (a press sinks it), and every brown glyph on a cream face raised (the ‹
  the › mirrored, its light still from the upper left). The colors are the owner's pick, half way between 5a and 6a.
  The main buttons (Play, Next) keep their face in the light wood rim. *(Superseded the same day: every button raised on
  the plate, even Play, FR-045 and the session below.)*

### Session 2026-10-08 (the owner's popup mockup: a wooden frame, raised rows, a laminate sign)

The owner sent a mockup of the Settings popup over Home: "Нужно изменить попапы. Вот как должен выглядеть. Прямоугольной
формы с округлыми краями. Все строчки в попапе объемные. Точно такие как кнопки (но без обводки). Посередине сверху плашка
деревянная (как сейчас во всех страницах; заголовок страниц). Единственное что, поменяй цвет, на тот что мы сделали и
текстуру, как на обводке кнопок. Так же я надеюсь ты поменял все кнопки на те новые. Даже play." ("The popups must change;
this is how they should look: rectangular with rounded corners; every row in the popup volumetric, exactly like the
buttons but without the rim; at the top in the middle a wooden plank, as on every page's title, only in the color we made
and the texture of the buttons' rim. And I hope you changed every button to the new ones, even Play.") Decided from the
mockup without a question:
- Q: The card? → A: A wooden frame of the buttons' plate laminate round a cream panel, its corners as the cards' (FR-045):
  no more parchment on a popup; the leaves and flower over its top-left and bottom-right corners, as on the main buttons;
  the close button over the top-right corner as before.
- Q: The title? → A: On a wooden sign over the frame's top edge with the ivy at its ends, as the pages' banners, and the
  owner's pink lotus rising behind it, as in the mockup. Every wooden sign (the pages' banners, the level label, Home's
  plaque, the win's sign, the popups' titles) takes the plate's laminate and color: one sign everywhere.
- Q: The rows? → A: Each row is a cream slab raised like a button's face without its plate (the Settings rows, the Store
  and Leaderboard rows, the dev row's pills); the Settings rows carry the mockup's icons: the owner's flower (Sound), leaf
  (Haptics), the violet bud for Unity's Music, and the raised ▶▶▶ in gold (Fast forward), the labels larger.
- Q: The buttons? → A: Every button is raised on the plate: Play, Next and the other green buttons with the glossy green
  face, the cream secondaries (Restart, Settings, Home, Cancel), the jam's choices with their glossy faces (corners 22%),
  and the clearing cards' Buy and Choose. The booster tiles keep their bezel, the tabs and the cost pills their own look.
- Q: The jam card? → A: The same frame and corner sprigs; its title stays above the subtitle, as the reference's "No More
  Space!".

### Session 2026-10-08 (the owner's review of the popups and the win's board)

The owner, on the first renders: "Цвет ряда в попапе настроек должен быть кремовый. Как кнопка без обводки. Кстати на
странице победы, борд должен выглядеть так же как в геймплее, объемным." ("The Settings rows must be cream, as a button
without its rim. And on the win page the board must look as in the gameplay, volumetric.") Then: "Должен быть отступ слева
справа от границ попапа" ("There must be a gap left and right of the popup's edges").
- Q: The rows' cream? → A: They read tan on the light panel (their lower part deepened toward the lip, about (248, 218,
  177) against the mockup's (254, 236, 207)): a row is now the lighter row cream (`GardenLook.RowCream`, half way to
  `cream.top`) and deepens a quarter as much toward its lower edge (`UiRaster.RaisedRow`), about (252, 235, 210) (FR-045).
- Q: The gap? → A: A card's content keeps the padding clear of the frame: `ScreenLayout.Card`'s body is inset by the
  padding plus the frame's width at the sides (and 1.3 of it at the bottom), and the card grows by that at the bottom.
- Q: The win's board? → A: The finished picture (the win, the Collection) draws each cell as the board's soft cube
  (FR-046): the playtest's `BoardPainter.Picture`, Unity's `WinPictureView` and `BoardPictures.Finished` (`PictureTile`).

### Session 2026-10-08 (the owner's audit request and page references)

The owner: "Я надеюсь ты все строки и везде так поменял, во всех скринах где есть строки (например лидерборд). Везде где
есть кнопки с обводкой, ты применил тоже самое что и у новых кнопок. Все страницы, ты добавил этот деревянный бордер,
обводку как у кнопок. К профилю, на главной, в странице профиля, фрейм должен замениться базовый на такой же деревянный. Все
что подлежит таким заменам, должно быть заменено." ("I hope you changed every row everywhere, on every screen with rows,
the Leaderboard for one; every button with a rim the same as the new buttons; every page with this wooden border, as the
buttons' rim; the profile's base frame, on Home and on the profile page, the same wood. Everything subject to such
replacements must be replaced.") Then, with six references of the Leaderboard, the Store's Shop and Cosmetics, the
Wardrobe, the profile and its edit card: "Не вижу чтоб на рендерах в страницах бордер у контента был деревянный и тд."
("I don't see the content's border on the pages wooden, and so on.") Decided from the references without a question
(FR-047):
- Q: The pages? → A: The Store, Leaderboard, Collection and profile pages sit in the popups' wooden frame (FR-045's
  `UiRaster.CardFrame`) with the owner's flowers over its four corners, the bottom ones above the bottom menu. The
  Wardrobe keeps its lighter panel under the family tabs, as its reference.
- Q: The rows? → A: Every row, pill and card body is the raised slab: the Leaderboard's own row the same slab green-tinted
  (`GardenLook.RowYou`) in a green rim with flowers over its top corners; the cost pills, toasts, Home's teaser and the
  profile card too.
- Q: The rimmed buttons? → A: All on the plate: the tabs (the selected green, the others light wood, `GardenLook.Tan`, as
  the references' "Shop", "Animations", "Frame"), the booster tiles and their "+", the Store's tiles and prices (with the
  main buttons' leaves), the Petals pill and its "+", the HARD badge, Home's promo plates, the win's rewards, the guides'
  icons and the Daily Challenge's sun.
- Q: The tiles? → A: The profile's stats and achievements, the outfit cards and the Collection's frames are cream tiles in a
  thin wooden rim (`GardenLook.TileRimShare`, 4.5% of the shorter side), the stats and achievements with flowers over two
  corners; "Achievements" and the profile's Level plaque on wooden signs with flowers.
- Q: The base frame? → A: The avatar's border without a frame is the plate since FR-044; the Wooden Frame becomes the
  same laminate, and on the profile page both carry flowers over two corners, as the reference's avatar.
- Q: What stays? → A: The family tabs keep their folder look joined to the panel and the Wardrobe's name card its tab (with
  flowers at its ends), as their references; the toggles, the wells of the jam's slots, the tray and the name field, and
  the guides' parchment bubbles stay. The references' leaves at every row's ends wait for a leaves-only picture.

### Session 2026-10-08 (the owner's volumetric switches, "and so on")

The owner, repeating the audit request: "Так же в попапе настроек, тоглы тоже должны быть обьемные, вспомни референс. И так
далее" ("In the Settings popup the toggles must be volumetric too, remember the reference. And so on"), the reference
being the Settings mockup of FR-045. Decided from the mockup without a question (FR-048):
- Q: The switches? → A: As the mockup's: the track pressed into the row, deeper under its upper edge and catching the
  light along its lower one; on, green with a faint lighter check in a lighter disc in its left end; off, a deeper wood
  than the tabs with a faint leaf pressed into its right end; the knob a round cream button, flat on top with its edge
  rounded off, filling the track's round end over a soft shadow; about two thirds of the row's height, as the mockup's.
- Q: "And so on"? → A: The Leaderboard's portraits become a white face raised on the plate with the person glyph, and its
  offline names and scores light wood grooves pressed into the row (the reference's); the outfit cards' and Edit profile's
  check badge a glossy green ball, the padlock badges (outfit cards, achievements, the bottom menu's locked places) the
  switches' cream knob with the brown padlock.
- Q: What stays? → A: The wells (the jam's slots, the tray's empty plates, the name field) and the guides' parchment
  bubbles, as FR-047 kept them; the references' leaves at every row's ends still wait for a leaves-only picture.

### Session 2026-10-08 (the owner's restyled pictures: their colors as delivered)

The owner restyled the backgrounds, the variant icons, the leaves, the booster icons and the Petals lotus, sent a new
Home garden that comes blurred, and was shown every background at 70% of the heroes' saturation and as delivered, side
by side in the game's screens.
- Q: Which? → A: "Оставь как прислал": as delivered. FR-031 is changed: no background is muted any more
  (`saturation.mjs` `ladder.background` null), the restyled backgrounds and Home's layers keep their colors, and the two
  Home layers not restyled yet (the fountain's back and the shadow) had the ×0.738 of 2026-10-04 undone.
- Q: Home's garden? → A: The owner's new picture, already blurred: no blur pass (`layers.mjs` `gardenBlur` 0, FR-036).
- Q: Home's fountain? → A: First the original one (the owner, after seeing a restyled back, new front stones and a
  shadow in place: "the basin already has its lotus; no point laying another on top"), with the restyled front stones of
  the first archive. Seen on the phone, the two styles did not match ("the fountain on Home is wrong in the end"), so the
  owner sent a new fountain in three pictures on one 1448 × 1086 canvas: the basin with a pedestal in its pool and no
  lotus, the lotus alone, and two front bushes. Of three trial renders the owner chose "C": the lotus at 0.72 standing
  on the pedestal (`home-lotus.png`, drawn over Bloom, who stands behind it), the two bushes at 0.82 toward the outer
  corners so the basin's sides and both waterfalls show (`home-fountain-front.png`), the basin as delivered
  (`home-fountain-back.png`); Bloom stands a little lower (its feet at 0.505) so they stay behind the lotus; the shadow
  stays. `layers.json` records the pictures' hashes and the fitting.

### Session 2026-10-08 (the owner's batch: green buy buttons, plain profile, no sprigs, calmer backgrounds)

The owner, after playing the restyled build, in one message (FR-049): every buy button green with the rim, as on the
Store's Animations tab; the win's top plaque the same as every other wooden plaque; the locked page's notice in the
wooden frame of the other pages; the Wardrobe's pedestal ("is it an asset? If not, make it in the new style"); no flowers
or decorations in the profile's content; no sprigs on Edit profile ("top left and bottom right") and on every popup;
bigger avatar cells ("nothing can be seen"); the Wardrobe's family names lying over the box of small boxes below; every
background picture "a little, just a touch" blurred and darkened ("they take too much focus"). Decided without a further
question:
- Q: Which buttons are "buy buttons"? → A: Every price that buys something: the Store's Shop and outfits, the Wardrobe's
  outfit cards and the avatars in Edit profile, as the Animations tab's Buy (the glossy green face raised on the plate,
  the lotus and a white price). The purchase confirmation's price stays a cream pill (it states the price; its Buy is
  already green), as do the jam's choices and the booster tiles' costs (they spend, they do not buy).
- Q: The win's plaque? → A: The laminate sign of every other plaque (`UiRaster.LaminateSign`), its flowers kept.
- Q: The locked page? → A: The Wardrobe's locked notice in the pages' wooden card frame with the corner flowers, in both
  builds, instead of the Wardrobe's lighter panel.
- Q: The pedestal? → A: It is drawn by the kit (`UiRaster.Pedestal`, no owner picture), so it is redrawn in the soft
  volume of the owner's fountain: cream stones lit from the upper left, a round slab and a ring of rounded blocks on top,
  one course of rounded blocks round the side, soft grooves, no cracks and no moss; the same size and top, so the heroes'
  feet stay put.
- Q: The profile's flowers? → A: Gone from the content: the avatar's corners, the Level plaque, the "Achievements" sign,
  the stats and the achievements stand plain. The page's frame keeps its corner flowers, as every page's.
- Q: Which sprigs? → A: The leaves and flower over a popup card's top-left and bottom-right corners (FR-045) and over a
  popup's main button (Edit profile's Save or Buy, Pause's Resume, the Daily Reward's Claim, the Daily Challenge's Play,
  Remove Ads' Buy, the purchase confirmation's Buy): all removed. Home's Play, the win's Next and the milestone's
  Continue are not popups and keep theirs; the title signs keep their flowers.
- Q: How much bigger are the avatar cells? → A: Three a row where three come out bigger than four (a 19.5:9 phone: about
  40% bigger), else four; the cells fill the card's width. The Name tab and the notes keep their sizes.
- Q: The family names? → A: Kept clear of the outfit panel: the name's whole line stays above the panel's edge and the
  hero shrinks to keep its feet above the name.
- Q: How much blur and darkening? → A: A Gaussian of 3 px on a 1080 px wide screen and every color 14% darker, on every
  owner background (Home's garden, the four gameplay gardens, the Wardrobe's and the win's); Home's fountain layers are
  darkened by the same 14% but not blurred, so the heroes' feet stay sharp on their stones and the scene keeps one light.
  Done once offline (`tools/heroanim/backdrops.mjs`), so it costs nothing while playing; the owner's pictures stay as
  delivered in `tools/heroanim/backgrounds/`. FR-031 (colors as delivered) holds for the pictures' colors; FR-049 adds
  the finish.
- Q: The slowdown? → A: Investigated separately (the owner: "after the design change it started to lag badly; it did not
  before").

### Session 2026-12-13 (the owner: the Daily Reward as rows)

The owner: "The Daily Reward has to be redone as in Squeeze Pop: rows from top to bottom with the free, watch and so on
variants; on the whole exactly as there, only in our design" (FR-050 as changed). The card now lists the steps as rows
from top to bottom, step 1 on its own row and steps 2–5 in a well along a progress track, each row with its coin, its
amount and its own button; a free step wears the green "Free" tag, an ad step's button the clapperboard (FR-051); the
separate Claim under the rows is gone. Decided without a further question:
- Q: The five steps and amounts? → A: Unchanged (20 free, 30 ad, 40 ad, 50 free, 80 ad, FR-050 of 2026-10-09); step 4
  is free, so it wears the tag in the well too.
- Q: The reference's mascot over the card? → A: Not taken: the popups' title sign with the lotus behind it stays (§6.19).
- The owner, later the same day: no tag at a row's left; a claimed step shows no "Free"; a later free step's greyed button
  says "Free" instead of "Claim", and the next step's says "Claim" (`DailyRewardCard.ButtonLabelKey`). Boosters in the
  Daily Reward were asked for as a proposal (`product/plans/feature-decisions-2026-12-12.md` §4.3.1).
- The owner's answer to it, the same day ("combined"): step 3 gives a booster charge instead of 40 Coins, step 5 its 80
  Coins and a booster charge; step 5's is the booster the player used most, step 3's another one to try; never Bloom Burst
  (the reference's Color Burst); the server later. Decided without a further question, after the proposal: the uses of
  the 14 days before today count (`BoosterUsage`, the save's `stats.boostersUsed` and `stats.boostersByDay`); below 5 uses
  the two cheapest (Extra Slot, Shuffle) take turns by the day; step 3's is the less used of the other two; the day's pair
  is worked out once a day (at the app's load) and today's uses never move it. The rows show the booster's icon with
  "×1" (`ui.daily.booster`; step 5 after its coins).

### Session 2026-12-13 (the owner: the offers' frame round every popup)

The owner: "For the popups use the frame we made recently for the offer packs, the new one made separately; use it for
this popup and for all the others, everywhere." Every popup card (`Kit.Card` / `UiKit.Card`: the Daily Reward, Pause,
Settings, the purchase confirmation, the Daily Challenge, No Ads, Edit profile, the mechanics' cards), the jam card and
Unity's modal now stand in the owner's orange frame of the offers (`Decor/offer-frame.png`, the flowers at its bottom
corners) round a cream panel: `Kit.PopupFrame` / `UiKit.PopupFrame`, sized by the kit's `PopupDesign.OrangeFrame` (its
corners scale with the card's width, as on the offer); slot `ui.popup.frame`. Decided without a further question:
- Q: The pages (Store, Leaderboard, Album, Wardrobe, profile), toasts, the guides' bubbles and the win's reward panel? →
  A: Not popups: they keep the wooden frame (`Kit.CardFrame`, `ui.card.frame`), which also stands in while the owner's
  frame is missing.
- Q: The title sign? → A: Unchanged: the popups keep their wooden sign with the lotus (§6.19); the offers keep the
  owner's sign with the pink ribbons.

### Session 2026-12-22 (the owner: the cream card for every popup)

The owner saw every popup on Bloom Rewards' cream card beside the orange frame and said: "Change it to the cream one
everywhere." Every popup card (`Kit.PopupFrame` / `UiKit.PopupFrame`, slot `ui.popup.frame`) is now the owner's cream card
(`Decor/bloomrewards-card.png`), in place of the orange frame of 2026-12-13: `Kit.Card` / `UiKit.Card`, the jam card, the
purchase confirmation, Edit profile, the offers (framed, whole picture, and each purchase's own card), the Scene Album's
object sheet, the mini-games' popups and Unity's modal. Decided without a further question:
- Q: The offers' thin cream rim look? → A: Unchanged, it has no orange frame.
- Q: The mini-games' small cards under the shovel, the leaves and the drops (`garden-card.png`)? → A: Not popups: unchanged.
- Q: Pages, toasts and the guides' bubbles? → A: Unchanged (`Kit.CardFrame`).
- Q: The title signs? → A: Unchanged until the owner says so.

### Session 2026-10-09 (the owner's Daily Reward: five claims a day and Home's "!")

The owner, in one message (FR-050; spec 001 FR-055 as amended): the Daily Reward always holds five claims, every day: 1
a plain claim of 20 Petals, 2 an ad for 30, 3 an ad for 40, 4 a claim of 50, 5 an ad for 80 ("I know the ads' reward is
not there yet: put stubs. And follow the popups' design"); while claims are available and the player has not opened the
Daily Reward today, Home shows an exclamation mark in the top-right corner as a notification, gone for that day once
the card is opened; the next day it comes back, the progress resets and the same five are offered again. Decided without
a further question:
- Q: In order, or each on its own? → A: In order, as a ladder: a step can be claimed once the steps before it are (the
  amounts rise to the end). The next day starts again from step 1, whatever was left.
- Q: The ads' stubs? → A: An ad step plays a rewarded ad when one is ready (Unity; FR-052: started by the player); with
  none, its stand-in pays it at once, as if the ad was watched (`DailyRewardService.AdStub`, on until the ads pay; the
  playtest has no ads, so it always takes the stand-in). Analytics count the step with `ad` true, and `ad_rewarded` only
  for a real ad.
- Q: Does Home still open the card by itself? → A: No: with the card opening itself the "!" would never be seen. The
  Daily scene's "!" calls for it instead; the scene still plays its attention sequence while a step waits.
- Q: What hides the "!"? → A: Opening the card (a tap on the Daily scene), whether or not anything is claimed; the
  save keeps the day (`daily.rewardSeenUtcDate`), so a relaunch does not bring it back. With all five claimed it shows
  no more, opened or not.
- Q: The card? → A: The popups' card (FR-045): the basket heaped with lotuses in its light, smaller; the five steps as
  raised rows, each with its number, the lotus and "+N", at its right the next step's green Claim raised on the plate
  (an ad step's with the ad mark), a claimed step's green check or a later step's padlock (the Wardrobe's badges; the
  row faded); under them "New rewards in 5 h 12 min" (midnight UTC). A claim keeps the card open: the check pops in and
  "+N" rises from the row while the Petals pill counts up. The streak's "Day N" and the "Get +N" bonus are gone.
- Q: The "!"? → A: The check badge's recipe in red: a glossy red ball in a white ring with a white "!", over the Daily
  scene's plate's top-right corner, pulsing softly. The owner's pack of 2026-10-04 had a red "!" badge picture
  (`05_daily_notification_badge.png`, not kept then: "no notification mark"); it is not in the repository, so the badge
  is drawn (`ui.badge.alert`) until the owner sends it again.
- Q: The owner's review of the first render (same day): "the Claim buttons always visible, but not active; the text and
  the video camera much bigger, to be seen well" → A: Every step not yet claimed shows its Claim, a later one greyed
  and not active (no padlock, no fading); "Claim" 0.8 and the camera 0.92 of the face's height (they were 0.62), the
  claim box 0.84 of the row (0.76) in rows of 132 units (120).
- Q: The streak? → A: Kept only as a count for analytics (`daily.rewardStreak`, days in a row with a claim); it no longer
  changes the amounts (`daily.reward.streakBonusPetals` and `streakMaxDays` are gone; the steps' amounts are Remote
  Config `daily.reward.step1` to `step5`).

### Session 2026-10-10 (the owner's rewarded-ad mark: the clapperboard)

The owner, after seeing the Daily Reward's camera beside the jam card's "▶ Free" and a sheet of five marks on the Claim
(the camera, a ▶ in a square, a ▶ in a circle, a clapperboard, a screen with a ▶): "The clapperboard. Use the clapperboard
everywhere. Write it into the rule" (FR-051). Decided without a further question:
- Q: Where? → A: Every rewarded ad's mark, in both builds: the Daily Reward's ad steps and the win's ×2 (white on the
  green button), the jam's free rescue and Home's free booster (green over its line on the cream pill before "Free").
  The shape keeps its id `ui.ad`; the Play button's ▶ is not an ad and stays.
- Q: Which rule? → A: The project's (CLAUDE.md) and this spec's FR-051: a rewarded ad shows the clapperboard and no other
  mark, and a new placement takes `GardenLook.AdMark`.
- Q: Its color? → A: The owner, the same day, after a sheet of four (white or green as drawn; blue; a blue sticker with
  white stripes and a dark outline; a light blue sticker): "Shouldn't we paint the clapperboard blue, so it stands out?",
  then "C": the blue sticker, the same on the green buttons and the cream pills, like the boosters' icons (Extra Slot's
  blue disc with its white plus and dark outline); faded on a greyed button.

### Session 2026-10-03 (Sprig's Blender model; Twig and Sprig take turns celebrating)

The owner sent a Blender Sprig and wrote: "Replace the hero. Add it to the round's celebration, let it take turns with
Twig. Use celebrate/clap there, alternate."
- Q: Is the new Sprig in? → A: Yes, from its third file (`Sprig_Complete.glb`): the first two (the same
  `Sprig_character_Model.glb` twice) held a blank color texture on the rigged mesh, the colors only on an unrigged copy.
  It replaces the Meshy Sprig (research D24).
- Q: Which clips on Home? → A: `Sprig_Breathing` (4 s) its idle and `Sprig_Wave` (3 s) its reaction, at their own
  lengths (proposed on 2026-10-03, not objected to); `Sprig_LookAround`, `Sprig_SmallJump` and `Sprig_ThumbsUp` are not
  used.
- Q: Who celebrates? → A: Twig and Sprig take turns level by level: Twig on odd levels (L1, L3, …), Sprig on even ones,
  on the win and the milestone after it (`CharacterArt.Celebrants`, `CelebrantOf`). Sprig alternates its two
  celebrations on its own turns: `Sprig_Celebrate` (2 s) on L2, L6, …, `Sprig_Clap` (3 s) on L4, L8, …
  (`CharacterArt.CelebrationTurn`, `HeroMotion.WinClip`, `MotionClip.Win2`). Twig keeps its cheer. By the level
  number, so a replayed or restored level shows the same celebrant in both builds.

### Session 2026-10-03 (the owner's 60 fps models)

The owner sent the four heroes again, exported by Meshy at 60 fps ("Animation_all_frame_rate_60"): "I'm giving you new
fbx, the same heroes but 60 fps. Just replace them and build the APK."
- Q: What do the new files hold? → A: The same models and clips, but the clips' frames are stamped 1/60 s apart
  instead of 1/24 s: the idle holds its 96 frames over 1.6 s instead of 4 s, the reactions their 48 over 0.8 s
  (research D22). Taken as stamped, every hero would move 2.5 times faster than the owner's table; there are no
  in-between frames.
- Q: So what changes? → A: The files replace the earlier ones (`tools/heroanim/models/`), each clip keeps the length of
  the owner's table (`heroes.json` `idleSeconds` 4, `reactSeconds` 2), and the bake takes every frame of the motion:
  24 frames a second instead of 12 (96 idle and 48 reaction frames a hero), twice as smooth on screen. 60 frames a
  second of flat pictures would be five times the frames (about 57 MB and 175 MB of palette pictures to cycle), too
  heavy for a phone (research D22).

### Session 2026-10-03 (the owner's batch: no arch, the Petals pill, slower and side by side clearing)

The owner: "The initial board clearing speed must be halved. What is the arch under the board in gameplay? Remove it.
It seems there is a bug with the queue of picked pods: I pick two in a row and they land in the same slot. Sometimes,
even in two slots, they do not seem to work in parallel, as if there were a hidden queue anyway. The currency chip
must be fixed: at 0 it shows crooked, somewhere in the middle, the lotus itself too far left."
- Q: The arch? → A: Removed in both builds (FR-011, contracts/look.md §3 "Garden Entry", §6.1): no picture marks an
  entry; the Bloomlings set off from the stone border beside the entry cell. The arch's room goes to the board, which
  grew by about 15%. **Flagged conflict:** spec 001 puts "the Garden Entry … below the board" (FR-068, the gameplay
  screen) and FR-021 wants a tile choice "players can anticipate" by the distance to an entry; with no marker the
  entry shows only by where the Bloomlings come from. A subtle marker (a lighter border stone, a small path) is the
  owner's call.
- Q: The Petals pill? → A: It fits its amount, the lotus fully inside its left end and the amount right after it, the
  same in both builds (contracts/look.md §3 "Petals pill"); Unity also lays it out again on every change, since a label
  it could not measure yet stayed centered.
- Q: The clearing speed and the queue? → A: Presentation only, the rules were right (spec 001 research R4, amendment
  of 2026-10-03): the clearing pace is halved, and the waves of different taps play side by side, each pod showing in a
  slot free on screen.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - The board and the tray look like the reference (Priority: P1)

A player opens a level. The board is a picture of saturated candy tiles, each with a small embossed symbol, framed by a
stone border on a lawn. A wooden sign shows the level between cream icon buttons. The tray below is parchment: cream
Waiting Slots, cream booster tiles with green count badges, and wooden framed pods holding a variant tile and its count.

**Why this priority**: the owner named the board first ("особенно то как выглядит борд"), and gameplay is what the
player sees most.

**Independent Test**: render preview frames 7–9 and 12–14 and compare them side by side with the reference's gameplay
screen and UI strip; play a level in the playtest and see every state.

**Acceptance Scenarios**:

1. **Given** a level, **When** it opens, **Then** every target tile is a saturated rounded square in its variant's
   color with a bevel (lighter top, darker lip, thin darker outline, gloss) and its symbol embossed in a darker shade,
   and the tiles nearly touch, like the reference.
2. **Given** the board, **When** it is drawn, **Then** a border of cream stone blocks surrounds the grid on a lawn, and
   no arch marks the Garden Entry (amended on 2026-10-03: the Bloomlings set off from the border beside the entry cell).
3. **Given** the tray, **When** it is drawn, **Then** each exposed pod is a wooden frame with a cream inner panel, the
   variant tile and the count beside it. The next pods of its stack stand under it in its column (three or four rows,
   never overlapping), muted but readable. Locked, mystery and connected pods keep their meaning (FR-021).
4. **Given** the Waiting Slots, **When** they are drawn, **Then** an empty slot is a cream plate with a dashed inner
   outline, a filled slot shows the variant tile and the count below, and the working, stuck, locked, danger and extra
   states stay distinct.
5. **Given** the booster bar, **When** it is drawn, **Then** each booster is a cream rounded tile with its colored icon
   and a dark green count badge with a white ring, or a cream price pill with the lotus when it has no charges.
6. **Given** the top bar, **When** it is drawn, **Then** Pause and the speed button are cream rounded buttons with brown
   glyphs and the level is a wooden sign with ivy at both ends.

---

### User Story 2 - Buttons, cards and popups look like the reference (Priority: P2)

Every button is a glossy raised face: green for the main action, blue and orange where the reference uses them, cream
for secondary actions and icon buttons. Main buttons sit in a wooden rim. Cards are parchment with a brown outline; the
jam card shows the slot contents and the booster choices as big colored buttons with cost pills.

**Why this priority**: the owner asked for "кнопки все" and the popups.

**Independent Test**: render frames 10, 11, 17–20 and the kit sheet frame and compare with the reference's jam card and
UI strip.

**Acceptance Scenarios**:

1. **Given** any main button (Play, Next, Resume, Continue, Claim), **When** it is drawn, **Then** it is a glossy green
   pill with a lighter top, a darker lip, a highlight band and white letters outlined in dark green, in a wooden rim.
2. **Given** a pressed button, **When** the finger is down, **Then** the face sinks into its lip and darkens, like the
   reference's "Pressed".
3. **Given** the jam, **When** it opens, **Then** a parchment sheet shows "No more space!", the subtitle, an inset row
   of the slot contents (tile and count), one big colored button per recovery choice with its icon on top and a cost
   pill below (lotus and price, ×N charges, or ▶ Free for a rescue), and a cream Restart button.
4. **Given** any card (Pause, Settings, Daily reward), **When** it opens, **Then** it is parchment with a brown
   outline, a wooden sign or brown title, and a cream round close button with a brown ✕. The Store, the Leaderboard
   and the Collection are pages since 2026-10-04 (FR-029, FR-030), not cards.
5. **Given** the Petals currency, **When** it is shown, **Then** its symbol is a pink lotus.

---

### User Story 3 - The celebration and the meta screens look like the reference (Priority: P3)

Winning a level shows a wooden "Level complete!" sign with flowers, the finished picture in full color, the
celebrating heroes on a stone pedestal with light rays and falling petals, a reward pill and a green Next button in a
wooden rim. Home shows the wooden logo, a wooden level plaque and the big Play button. The Wardrobe and Store use the
wooden banner, parchment cards, family tabs and outfit cards; the Leaderboard and Collection pages the same banner on
the Store page's parchment panel.

**Why this priority**: the owner named the celebration ("скрины прохождения уровня (празднование)").

**Independent Test**: render frames 1–3, 15, 16 and 24 (and 5, 6, 17, 20, 26 to 28) and compare with the reference's
Home, Win and Wardrobe, and the bottom menu with the owner's wooden variant.

**Acceptance Scenarios**:

1. **Given** a won level, **When** the win card appears, **Then** it shows the wooden sign with flower clusters, the
   finished picture as full-color tiles in a stone frame, the heroes on a stone pedestal with rays and petals, the
   reward pill with the lotus, and Next in a wooden rim.
2. **Given** Home, **When** it is drawn, **Then** Settings, the centered Petals pill with its flowered corners and the
   profile avatar stand on one header row, the logo has wooden letters with leaves, the level is on a wooden plaque,
   and Play is the big green button in a wooden rim.
3. **Given** the Wardrobe or the Store page's cosmetics, **When** they are drawn, **Then** they use the wooden banner
   (with the back button and the Petals pill on one line), the parchment name card (the Wardrobe), family tabs with
   hero pictures and outfit cards whose worn item is green with a check.
4. **Given** Home over the owner's layered picture, **When** it shows, **Then** the four heroes stand on the painted
   fountain where the reference shows them, each breathing and swaying in its idle loop, one reacting every few
   seconds in turn, and a tap on a hero makes it react at once while a tap on any button still does what it did.
6. **Given** Home, the Store page, the Wardrobe, the Leaderboard page or the Collection page (FR-030), **When** it
   shows, **Then** the wooden bottom menu lies across the screen's bottom with its five places from Level 1 (Shop,
   Wardrobe, Home, Leaderboard, Collection; a locked one with a padlock badge on its icon), the screen's own place
   raised in the medallion; a tap on another place opens the Store page, the Wardrobe, Home, the Leaderboard page or
   the Collection page straight away (no card over Home), a locked one its page saying "Available from level N" (12,
   40, 10, and 2 for the Collection) instead of its content; back and the system back return from the Leaderboard and
   Collection pages to Home (from a Collection picture's detail, to the grid first); and Home shows no Store, Wardrobe
   or Collection side button and no rank pill.
5. **Given** a won level, **When** the win (or the milestone) shows its celebrating hero (Twig), **Then** the hero plays its
   reaction as it appears and then idles for as long as the screen shows.

---

### User Story 4 - The owner knows which pictures to make (Priority: P4)

The owner gets a list of the pictures that replace drawn stand-ins (3D heroes, backgrounds, logo), with sizes, where
each appears and which asset slot receives it.

**Independent Test**: read `pictures.md`; every listed slot exists in the asset slot registry and the generated
inventory.

**Acceptance Scenarios**:

1. **Given** the list, **When** the owner reads it, **Then** each picture has a name, a size, a format, the screens that
   use it and its slot id.

---

### Edge Cases

- A board of 4 × 4 and a board of 12 × 16 both keep the stone border, the tiles and the walkers readable; very small
  cells drop the gloss and keep the symbol.
- Mystery tiles and pods show "?" on a lilac tile until revealed; layered tiles keep the next-layer peek; keys, locks,
  stones and specials keep their garden objects.
- Bloom Burst targeting keeps its ring on every candidate tile.
- Disabled buttons are greyed with the same shapes.
- Very long translated labels shrink to the style's minimum inside the new shapes.
- The level tester keeps its minimal look.
- A missing generated or owner picture falls back to the drawn stand-in.
- A family whose animated frames are missing shows its still hero on Home and its still celebrating picture (else the
  group) on the win; over the owner's garden without its fountain layers, Home shows the garden alone, with no heroes.
- A screen shape from 16:9 to 21:9 keeps the four heroes on the fountain, inside the screen, under the logo and above
  the level plaque.
- A stack with fewer pods than the tray's rows leaves its lower rows empty. A stack with more pods shows "+N" on its
  last shown pod. An emptied stack shows a sunk well where its exposed pod stood. Six stacks (`SourceTray.MaxStacks`)
  still make one row of columns: their pods get narrower and shorter; each place stays at least 1.45 times as wide as
  tall, so the 1.3:1 frame keeps its shape.

## Requirements *(mandatory)*

### Functional Requirements

#### A. Scope

- **FR-001**: The feature restyles every element of both builds that draw the designed screens: the Unity client and
  the full playtest. The level tester keeps its minimal look. It amends the looks (never the states) of spec 003
  FR-006, FR-009 (titles), FR-013, FR-014, FR-015, FR-022, FR-023 and FR-031, and replaces spec 004 FR-008, FR-009
  and FR-012; those specs carry the marks.
- **FR-002**: The feature is presentation only. It MUST NOT change any rule, level, mapping, economy value, unlock,
  reward or tap outcome. Screens keep the spec 002 layouts, except where this spec changes what an element shows
  (FR-010, FR-013) and except the gameplay, jam, win, Home and Wardrobe layouts, which follow the reference
  (FR-020 to FR-025, owner's decision of 2026-10-02).
- **FR-003**: Every color and size MUST come from design tokens (no literal colors in screens), and every drawn
  stand-in MUST be a registered asset slot (CLAUDE.md, spec 002 FR-005).
- **FR-004**: Gameplay stays flat 2D (constitution VII). 3D pictures appear only on Home (and the splash, which shows
  Home's stage), the win and milestone screens, the Wardrobe and the profile; the animated heroes are pre-rendered flat
  frames too (FR-028).

#### B. Palette and materials

- **FR-005**: The launch variants MUST use the saturated reference palette (research D1). Every pair of variants MUST
  stay a readability candidate (CIEDE2000 ≥ 10 under normal vision and simulated protanopia, deuteranopia and
  tritanopia), checked by the pipeline's `readability` command.
- **FR-006**: The kit MUST provide the reference's materials as engine-free pictures drawn by both builds: light wood
  (signs, rims), dark wood (pod frames), stone (board border, pedestal, arch) and parchment (cards, tray), plus the
  candy tile (FR-010). They MUST be deterministic: the same size and inputs give the same pixels.

#### C. Buttons and controls

- **FR-007** *(amended on 2026-10-06, the owner: "our layout and main buttons are rectangular, shall we turn every
  round button and the profile into squares? then the border can be bigger, like Play's")*: Buttons MUST be glossy
  raised faces as in the reference: a face with a lighter top, a darker lip, a highlight band, an outline in a darker
  shade and a soft shadow. Main actions are green with white letters outlined in dark green, and sit in a light wood
  rim. Secondary actions and icon buttons are cream with brown glyphs and letters. Icon buttons (Settings, Pause,
  close, back, the pencil, the ‹ › arrows, the Daily Challenge) and the speed pill MUST be rounded squares in the same
  light wood rim (contracts/look.md §3.3); they were circles, and only Pause a squircle.
  Jam choices are big green or blue rounded buttons with the icon above the label. The pressed state sinks the face
  into its lip.
- **FR-008**: The level label in gameplay and the titles of the win card, the Wardrobe and the Store are wooden signs
  (light wood with grain, rounded ends, dark brown letters with a light emboss); the gameplay sign and the Wardrobe
  banner carry ivy leaves at both ends, the win sign carries white flower clusters.
- **FR-009**: Count badges are dark green discs with a white ring and white digits; cost pills are cream with a brown
  outline and the pink lotus (or ▶ Free, or ×N charges); the Petals pill is cream with the lotus and a green "+".

#### D. Board and tray

- **FR-010**: Board target tiles MUST be saturated candy tiles: the variant color with a bevel (lighter top band,
  darker lip, thin darker outline, gloss at the top) and the variant symbol embossed in a darker shade with a light
  edge, nearly touching their neighbors. Characters no longer stand on board tiles (replaces spec 004 FR-012). Restored
  ground shows the finished picture as pale flat cells.
- **FR-011** *(amended on 2026-10-03: no arch; and on 2026-10-05: the small arch of FR-034)*: The board MUST sit inside
  a border of cream stone blocks on a lawn; a Garden Entry is the small arch of FR-034 set in the border, its
  Bloomlings set off from the stone border beside the entry cell; walkers stay the spec 004 2D characters.
- **FR-012**: The tray, slot row and booster bar MUST sit on parchment as in the reference.
- **FR-013** *(pod layout amended on 2026-10-03 by FR-021 and the owner's choice "E": the icon first, the count in a
  corner)*: Pods MUST be wooden frames holding the variant's icon over the middle of the panel with the small count at
  its bottom right corner, and Waiting Slots cream plates holding the tile with the count below it; empty slots show a dashed inner outline. This replaces the characters of spec 004
  FR-008 and FR-009. All states of spec 002 FR-012 and FR-013 and spec 003 FR-022a stay distinct: waiting pods muted,
  pressed sunk, locked with a lock, mystery "?", connected with a link, stuck greyed with the hourglass, danger dashed
  red, extra slot with the green "+".
- **FR-014**: Booster tiles MUST be cream rounded tiles with the booster's colored icon (Extra Slot: a white "+" on a
  blue disc; Shuffle: two turning arrows; Return: a yellow back arrow; Bloom Burst: a pink flower) and the badge or
  cost pill of FR-009. Selected and disabled states stay (spec 003 FR-031).

#### E. Popups, celebration and meta

- **FR-015**: Cards and the jam sheet MUST be parchment with a brown outline and a cream close button with a brown ✕
  (a rounded square in its wood rim since FR-007 as amended on 2026-10-06). The jam sheet MUST show the reference's content in our layout: title, subtitle, the inset row of slot
  contents, the recovery choices as big colored buttons with cost pills, the free rescue and Restart.
- **FR-016**: The win card MUST show the wooden sign with flowers, the finished picture as full-color tiles in a stone
  frame, the heroes on a stone pedestal with light rays and falling petals, the reward pill and Next in a wooden rim.
  Pause MUST stay usable over it, so Home, Restart and Settings stay reachable as before (FR-002).
- **FR-017** *(amended on 2026-10-04: the Store is a page, FR-029; one Wardrobe button, the avatar; then the bottom
  menu, FR-030)*: Home MUST show the wooden logo letters with leaves, the level on a wooden plaque and the big Play
  button; its Wardrobe entry is the bottom menu's Wardrobe place once the Wardrobe opens (the profile avatar with a
  shirt badge was Home's one Wardrobe button until the bottom menu, and it stays in the Wardrobe's profile tab; since
  the owner's header request of 2026-10-04 the avatar, without the shirt badge, stands at the right of Home's header
  row for the profile page to come, FR-024); the Wardrobe and Store pages and the other meta cards use the same signs, parchment, tabs and cards.
- **FR-018**: The Petals symbol MUST be the pink lotus everywhere it appears.

#### F. Pictures from the owner

- **FR-019**: `pictures.md` MUST list every picture the owner makes (3D heroes and poses, backgrounds, logo), each
  with its slot id, size, format and screens. Each listed slot MUST exist in the asset slot registry with the drawn
  stand-in used until the picture arrives.

#### G. Reference layouts (owner's review, 2026-10-02)

- **FR-020**: The gameplay screen MUST follow the reference layout (contracts/look.md §6.1): the top bar; the board in
  its stone border on the lawn, wide and full of color; a thin lawn strip below it (no arch under the board since
  2026-10-03; the entries' small arches of FR-034 stand in the border); then one
  parchment tray to the bottom of the screen holding, in this order, the row of five Waiting Slots, the row of four
  booster boxes, and the Source stacks, one column each (FR-021). This keeps spec 001 FR-068 (board in the center,
  entry and slots below it, the stacked tray with its booster bar at the bottom).
- **FR-021** *(amended on 2026-10-03 by the owner's gameplay rule: columns replace the deck)*: Each Source stack MUST
  be drawn as a column of pods, one after another and never on each other, whatever the look: the exposed pod in the
  top row and the next pods of the stack in the rows below it. Each pod is fully visible, so the player reads what each
  choice uncovers (as spec 003 FR-022a had it).
  - **Rows**: the tray MUST show four rows when the safe area is at least 1.95 times as tall as it is wide
    (`ReferenceGameplayRegions.FourRowsAspect`; 19.5:9 phones and taller), and three rows on shorter screens.
  - **Pods**: each pod is a wooden frame 1.3 times as wide as it is tall, centered in a place at least 1.45 times as
    wide as tall, with the owner's icon of the variant over the middle of its tinted panel and the count's small
    outlined digits at the panel's bottom right corner (`PodChip`; the owner's choice "E" of 2026-10-03). The exposed
    pod is taller than the waiting ones (`0.13W` against `0.1W`, contracts/look.md §6.1).
  - **Selection**: the exposed pod is bright and the only one selectable (spec 001 FR-011). Its touch box is at least
    the touch minimum.
  - **Waiting pods**: they are muted, but their variant symbol and count stay readable (spec 001 FR-013; identity is
    never carried by hue alone, spec 001 FR-072). A mystery pod shows only "?" and its count. Locked and connected
    pods keep their marks.
  - **Deeper and empty stacks**: a stack deeper than the rows shows a "+N" disc on its last shown pod, where N is the
    number of pods not drawn. An emptied stack shows a sunk well where its exposed pod stood.
  - **Motion**: when the exposed pod leaves for its slot, the pods under it slide up one row. When Return puts a pod
    back on top, its column slides down.
  - **Sizes**: to fit four rows, the slot row (`0.16W`, plates `0.14W`), the booster row (`0.18W`, boxes `0.16W`) and
    the gaps holding the lines between the rows (`0.03W`) are smaller than the reference's (`0.19W`, `0.23W`,
    `0.04W`).

  This is presentation only (FR-002): no rule, event or tap outcome changes.
- **FR-022**: The jam card MUST be a centered modal card over the dimmed gameplay (contracts/look.md §6.2): the cream
  round close button over its top-right corner when the rules allow closing, the title, the subtitle, the well with the
  slot contents, the choices as a two-column grid of big colored buttons with cost pills below them, and the Restart
  button.
- **FR-023**: The win screen MUST be the reference's full-screen celebration (contracts/look.md §6.3), not a card: the
  wooden sign with flowers at the top, the finished picture large in its stone frame, the celebrating hero (or the
  group) on a stone pedestal overlapping the picture's foot with rays and petals, the reward pill on the pedestal,
  and the big Next button in its wood rim at the bottom. The gameplay top bar is not shown on it.
- **FR-024** *(amended on 2026-10-04: the bottom menu, FR-030; the owner's header row; on 2026-10-05: no logo, smaller Play, FR-036)*: Home MUST follow the reference
  layout (contracts/look.md §6.4): the header row on one line (settings at the top left, the large Petals pill centered
  between it and the avatar with the Play button's leaves and flower on its top-left and bottom-right corners, and the
  profile avatar, as large as settings, at the top right; a tap on the avatar opens the profile page once it exists,
  until then it says "Profile coming soon" where Home has a toast), the logo across the top, the diorama (the owner's Home picture, or the heroes on a pedestal with the lotus fountain) in the middle, the wooden
  level plaque, and the big Play button below it, all above the bottom menu. Our other Home entries stay reachable: the
  Daily Challenge as a small cream round side button, the milestone teaser and the free booster as pills under Play,
  and the Store, the Wardrobe, the Leaderboard (the rank) and the Collection as the bottom menu's places (FR-030; they
  were side buttons and the rank pill before). Over the owner's Home picture the heroes were first deferred by the
  owner (2026-10-02: placing them around the painted fountain is hard); the owner's layered Home and animated heroes of
  the same day bring them back (FR-028): over the layered picture, Home and the splash stand the four animated heroes
  on the painted fountain; the drawn stand-in (without the picture) keeps its still heroes; over an owner picture
  without the fountain layers (a splash picture of its own, B6), no heroes show (`HomeStage.ShowsHeroes`).
- **FR-025** *(amended on 2026-10-04: the header on one line, its title in the middle; the bottom menu)*: The Wardrobe MUST follow the reference
  layout (contracts/look.md §6.5) in both builds; the playtest gets a Wardrobe screen (equipping through the shared
  `WardrobeService`) instead of only the Store's cosmetics tab. Its header (the back button, the wooden banner with ivy
  and the Petals pill) MUST stand on one line, the back button's middle, with the banner's leaves clear of the back
  button and the Petals pill on every phone from 16:9 to 21:9 (`ScreenLayout.PageHeader`, shared with the Store page
  and the other pages), and the banner, with the page's title, MUST stand in the middle of the screen (the owner's
  note of 2026-10-04).
  Its cards, footer and page arrows MUST end above the bottom menu, which shows over the panel's foot with the
  Wardrobe in its medallion (FR-030).
- **FR-026**: Board tile icons MUST be the reference's "gem" icons: the variant symbol about 56% of the tile with a
  thick dark outline, a glossy fill in a shade of the tile color and a highlight (contracts/look.md §3.1.2).
- **FR-027**: The booster icons and the leaf decorations (sign ivy, win-sign flowers, button corner leaves, logo
  leaves) MUST be replaceable by the owner's pictures (pictures.md D): when a picture file exists, both builds draw it
  instead of the drawn icon or leaves.

#### H. The owner's layered Home and animated heroes (owner's delivery, 2026-10-02)

- **FR-028**: Home and the splash MUST draw the owner's layered Home over the garden (contracts/look.md §6.4): the
  fountain's back, Drop and Bloom on their soft shadows, the lotus again (Bloom stands behind it), Sprig and Twig on
  theirs, the fountain's front over the heroes' feet and the petals drifting, then the UI on top, every layer in the
  box the backdrop cover-fits the garden into. The four heroes MUST stand where the reference shows them (Sprig at the
  left, Bloom behind the lotus, Drop at the right back, Twig at the right front) and move as the owner's table says:
  each loops its idle from its own phase (the clips' own lengths since the owner's Blender models: 4 s, Twig's 3 s),
  they take turns to play their reaction (one every 6 s, each starting
  on its idle's first pose), and a tap on a hero makes it react at once, cross-fading from the idle frame it
  interrupts; a hero MUST never take a tap from Play, the side buttons, Settings, the Petals pill, the avatar (since
  2026-10-04), the plaque or the bottom menu (FR-030). Once
  the Wardrobe is open each hero wears its outfit (trail, skin, the expression on a badge, the hat turned with the
  head). The splash shows the same stage and motion, so it turns into Home without a jump. The win and the milestone
  MUST show the level's celebrant as its animated hero on the pedestal: Twig and Sprig by turns, level by level
  (`CharacterArt.CelebrantOf`; the owner's choices of 2026-10-03, which replaced the level's main family), Sprig
  alternating its celebrate and clap on its turns, its own celebration playing first when it has one: its reaction from the moment it appears, then
  its idle for as long as the screen shows (the still celebrating picture, then the group, while the frames are
  missing). The heroes MUST be pre-rendered flat frames (`tools/heroanim`, research D18): no 3D model, scene or camera
  in the game (constitution VII). The Wardrobe, the profile, gameplay and the milestone's group keep the still
  pictures. A build MUST NOT keep all frames decoded: it loads a frame when first drawn and keeps a bounded cache.

#### I. Pages (the owner's notes, 2026-10-04)

- **FR-029**: The Store MUST be a full-screen page, not a popup card, in both builds (contracts/look.md §6.6,
  `ScreenLayout.ReferenceStore`): over the Wardrobe's garden, the Wardrobe's header with the "Store" banner, then a
  parchment panel to the bottom of the screen with the Shop / Cosmetics tabs and the item rows or outfit cards filling
  the page's width and height, a page of them at a time between page arrows. Everything the card offered MUST stay
  (FR-002): buying boosters for Petals, the real-money rows (unavailable while purchases are off), the cosmetics with
  their states, the Petals pill. The bottom menu's Shop (FR-030; Home's Store button before it) and the Petals "+" of
  Home and the other pages (the Wardrobe; the Leaderboard and the Collection since they are pages) open it; its back
  returns to where it was opened, and in the playtest the Android back closes it (and the other pages). Its list MUST
  end above the bottom menu, which shows over the panel's foot with the Shop in its medallion.

#### J. The bottom menu (the owner's request, 2026-10-04)

- **FR-030** *(amended on 2026-10-04: every place always shows; a locked one says its level; every place a page)*:
  Home and the four pages (the Store, the Wardrobe, the Leaderboard and the Collection) MUST show the owner's wooden
  bottom menu in both builds
  (contracts/look.md §6.7, `ScreenLayout.BottomNav`): a warm brown wooden plank across the screen's bottom (its plank
  about `0.14W` tall on the safe bottom, the wood running on behind the bottom inset) with grain, rounded ends and thin
  grooves between the places, and no vines at its ends (the owner's review of 2026-10-04); the places' icons (the
  owner's pictures, pictures.md D9–D13; a drawn glyph while one is missing) on it, each the plank's full height and the
  places sharing its whole length, so little of the plank is left free; and the screen's own place in a raised round
  wooden medallion (a lighter wood disc in a darker rim with vines and two small white flowers, about `0.2W`, rising
  about `0.03W` over the plank's top, its icon a little larger than the plank's). The menu's top stays `0.17W` above
  the safe bottom. The places, left to right, are Shop, Wardrobe, Home, Leaderboard
  and Collection; all five MUST always show, sharing the bar's width evenly (the owner's request of 2026-10-04). A place
  is open once its feature is unlocked (the Shop from L12, the Wardrobe from L44 (L40 before 2026-11-01), the Leaderboard from L10, the
  Collection once a picture is won; Home always); a locked place MUST keep the owner's icon, unchanged and tappable,
  with a small padlock badge at its lower right inside the plank's band (about 0.34 of the icon; never on the
  medallion's place). A tap on the Shop opens the Store page, on the Wardrobe the Wardrobe, on Home returns to Home, on
  the Leaderboard or the Collection opens its page (the owner's request of 2026-10-04: "All the menu's places must be a
  separate page. Not popups."), straight from any page and with the click; a tap on the medallion's place does nothing.
  The Leaderboard and the Collection MUST be full-screen pages on the Store page's frame (contracts/look.md §6.8, §6.9;
  `ScreenLayout.ReferenceLeaderboard`, `ReferenceCollection`): the Wardrobe's garden, the page header with their
  banner and the Petals pill, the parchment panel and the bottom menu with their place raised. The Leaderboard page
  MUST hold the rank rows (as many lines as the data has and the page fits, at least eight on every phone from 16:9,
  keeping the player's own row in view, filling the panel's height), the player's own row highlighted, the offline or
  empty line and Refresh; the Collection page the count line and the framed finished pictures, newest first, three to
  a row, as many rows as fit (the frames a little smaller when one more row then fits), with the page arrows right
  under them when they take more than one page, and a picture's detail (the picture large, its name and level) on the
  page. Back and the Android system back MUST return from either page to Home, from a Collection
  picture's detail to its grid first; the Store page opened from a page returns to it. The Collection is never a level
  selector. Their data, rules and analytics events (`leaderboard_view`, `collection_open`) stay as the cards had them.
  A locked place's page MUST show the locked notice instead of its content:
  the place's icon with the padlock badge, "Available from level N" and "Keep playing to unlock it!" (contracts/look.md
  §6.7), N from the build's own roadmap (12, 40, 10) or 2 for the Collection: the locked Store page keeps its garden,
  header and parchment panel, the notice in place of its tabs, rows, page arrows and offline line; the locked Wardrobe
  keeps its garden and header, the page's lighter panel holding the notice in place of the hero, name card, tabs,
  cards and footer; the locked Leaderboard and Collection pages keep their garden, header and parchment panel, the
  notice in place of the ranks or the pictures. A locked Store page
  MUST NOT send `store_open` (it is not a Store visit). Every place's touch box MUST be at least the touch minimum,
  inside the safe area and clear of the screen's other buttons. The menu MUST NOT show in gameplay, on the win, milestone, jam or pause cards, or
  on the splash. Home MUST NOT keep a button the menu doubles: its Store, Wardrobe and Collection side buttons and its
  rank pill are removed. The menu changes no rule, economy value, unlock or tap outcome inside a screen (FR-002); it
  only adds these ways between Home and its pages.

#### K. The backgrounds' saturation (the owner's note, 2026-10-04)

- **FR-031** *(changed by the owner on 2026-10-08: the backgrounds keep their colors as delivered)*: The owner's
  backgrounds (the gameplay themes, the win, the Wardrobe and the pages' garden, the layered Home with its layers as one
  scene) MUST keep the colors they are delivered with: no offline muting (`tools/heroanim/saturation.mjs`
  `ladder.background` null; it only measures). From 2026-10-04 to 2026-10-08 they kept at most 70% of the animated
  heroes' mean HSL saturation (the owner's choice then, after 60%, 80% and 70% were shown; contracts/look.md §1.4). The
  UI, the heroes, the 2D characters and the board's pieces keep their saturation. Presentation only (FR-002).

#### L. Home's promo scenes (the owner's pack and notes, 2026-10-04)

- **FR-032** *(amended on 2026-10-05: under the header, on plates, FR-036)*: Home MUST show the owner's two animated promo scenes under the logo (contracts/look.md §6.4.1;
  pictures.md D14–D22; `HomePromo`, `ReferenceHomeRegions.NoAds` and `.DailyReward`), in both builds: **No Ads** at the
  left from level 1 while Remove Ads is not owned (gone for good once it is, after a purchase or a restore), and
  **Daily** at the right from the Daily Reward's unlock (spec 001 FR-055). Each is the owner's layers on a flowered stone
  stand whose wooden plaque carries its label, 0.27 W wide, 0.04 W from the screen's edge; the Daily Challenge's round
  button stands under the Daily scene. Each idles all the time (Sprig breathing and swaying, the AD sign leaning on his
  palms; the album floating) and plays its attention sequence every 12 s, No Ads at 1 s and the Daily at 6.5 s after
  Home opens, never together; the Daily only while today's reward can be claimed (the sequences of the clarification
  "the owner's Home promo scenes"). A tap on No Ads opens the Remove Ads card (FR-033); a tap on the Daily opens the
  Daily Reward card (Home no longer opens it by itself since FR-050: the Daily scene wears the "!" instead). Their
  touch boxes MUST be at
  least the touch minimum, inside the safe area and clear of Home's other buttons; while a picture is missing, the
  scene's label shows on a wooden sign. The scenes change no rule, economy value, reward or unlock (FR-002): they add
  ways to the existing Remove Ads purchase and the existing Daily Reward card.
- **FR-033**: The Remove Ads card MUST be a popup card (not the Store page), the same at every level: the title "No
  Ads", the No Ads scene idling, the line "Play without ad breaks between levels. Optional rewarded ads stay, only when
  you choose them.", the main button buying the existing Remove Ads product at its store price (spec 001 FR-054;
  "Unavailable" while purchases are off, as in the playtest) and "Restore Purchases" (the Settings' restore). Once
  Remove Ads is owned the card thanks the player and closes, and Home hides the No Ads scene. The Store keeps its own
  Remove Ads row (spec 001 FR-051).

#### M. The visible Garden Entry and the guided spotlights (the owner, 2026-10-05)

- **FR-034**: Every Garden Entry MUST show a small stone arch set in the border beside its entry cell, turned to the
  entry's side (contracts/look.md §3.6 "Garden Entry"; `BoardLayout.Arch`, `UiRaster.EntryArch`, slot
  `board.entry.arch`), in both builds and on every level: two stone pillars and an arch of keystones round a dark
  opening where two eyes peep out, ivy and a pink flower on it and a soft warm light round it. It reaches at most 0.36
  cell over the entry cell (whose symbol stays readable), takes no room from the board's fit and lies under the
  walkers, which set off from it. It changes no rule (FR-002).
- **FR-035**: The onboarding MUST guide with a spotlight (contracts/look.md §6.10; `GuideTour`, `Spotlight`, slot
  `ui.spotlight`), in both builds, never in the Daily Challenge, each demo once: the screen dimmed but for the lit
  place, a glow ring breathing round it and a parchment bubble with the message pointing at it. A forced step takes no
  tap but the one on its lit place, with a pointing hand; another step goes on with a tap anywhere ("Tap to
  continue"). The steps are: (1) Level 1: the arch, then the forced first tap on a pod that clears tiles at once
  (spec 001 US1); (2) the first level from Level 2 whose start leaves an exposed pod's variant without a reachable
  tile: the reachable tiles and their variant's tiles joined to them, with the arch, "These tiles are in the way /
  Clear them first to reach the others"; (3) each booster at its unlock (spec 001 FR-042): its button, forced, "Tap it
  to try. This one is on us"; for Return then the slots it can take back and for Bloom Burst the board's tiles, forced;
  then "Your free one is still here for later". Extra Slot, Shuffle and Bloom Burst start as their level opens when they
  can act; Return when a pod first waits in a slot. The guided use is free: no charge is taken and it does not count
  against the clean-clear bonus; analytics report it as `booster_use` with `source` `demo`. These steps replace the
  booster cards and Level 1's first-tap hint; the mechanic and variant demos keep their cards.
- **FR-036** *(the owner's Home tuning of 2026-10-05)*: Home MUST follow the owner's settings, in both builds: no logo
  (the splash keeps it); the owner's garden blurred by 4/1080 of its width; the stage (the fountain's layers, the
  heroes and their shadows, the petals) at 0.9 of the garden's cover box toward the screen's middle at 60% of its
  height, each hero ×1.05 about its feet, Twig at 0.85 of the picture's width; the heroes' Home frames sharpened (a
  3 × 3 kernel of 0.3), at 110% contrast and 110% saturation; no falling petals *(amended 2026-10-06: they were off
  unless Settings switched them on; the owner removed them and the switch from the game)*;
  Play 0.68 W × 0.12 H and the plaque 0.4 W × 0.068 H, the teaser row's touch boxes ending at the bottom menu's top; the
  promo scenes 0.2835 W wide from 17.5% of the safe height, each on the round buttons' cream cushion grown by 2% of its
  width (corners 22% of it) with a soft shadow (`garden.shadow` at 0.4, blur 12.8/1080 W, 6.4/1080 W down), every
  picture of a scene casting a soft shadow under all of them (0.55, blur 16/1080 W, 8/1080 W down); the Daily
  Challenge 0.086 W under the Daily Reward's scene. The Remove Ads card's scene keeps no plate or shadows.

- **FR-037** *(the owner's profile page of 2026-10-05)*: Home's avatar MUST open a profile page in both builds
  (contracts/look.md §6.11; `ScreenLayout.ReferenceProfile`): the Store page's header ("Profile", back, the Petals
  pill) and panel, no bottom menu; the player's card (the chosen avatar's round picture on the cream disc in the
  shown frame and badge *(amended 2026-10-06, the owner: "the icon in the profile must be stretched over the whole
  circle": the picture MUST fill the avatar's whole disc inside a thin `cream.line` ring, with no cream gap, wherever
  the avatar shows, the frame drawn over the disc's edge; `AvatarLook`; amended again on 2026-10-06, the owner: "our
  layout and main buttons are rectangular, shall we turn every round button and the profile into squares? then the
  border can be bigger, like Play's": the avatar MUST be a rounded square in the icon buttons' light wood rim, its
  picture filling the rounded square inside the rim, and the leaderboard's portraits rounded squares too; it was
  round; and once more that day, the owner: "the decoration must be the main frame and border: there is a default
  border, a thick one, and a chosen frame takes its place": the avatar MUST have one border, the wood rim by default
  or the shown frame in its place, never both, and no second stripe under the picture)*, a tap opening the edit card
  on Avatar; the
  name, "Gardener NNNN" until one is chosen, with the pencil opening it on Name; "ID: XXXXXXXX", the first 8
  characters of the local player ID; "Playing since MM/YYYY";
  the wooden "Level N" plaque); and "Achievements": a 3 × 3 page of illustrated achievement tiles, without a separate
  statistics block *(amended 2026-10-11, the owner)*. Each tile's generated badge fills its well, fades under the
  padlock before bronze, shows the count toward the next tier ("14/50") and the check at gold; shown only, no reward.
  The "Edit profile" card
  (`ScreenLayout.ProfileEdit`, `ProfileEditor`) MUST show the tabs Avatar, Frame, Badge and Name, the picked avatar in
  the picked frame and badge with the name, the tab's grid of four a row (the 14 avatars, free first, the others with
  their Petal price until bought, the picked one checked; the owned frames or badges on the avatar, locked until the
  Wardrobe opens *(amended 2026-10-06, the owner: "make a couple of different frames for the user, they can be free,
  5 of them": five visibly different frames, Wooden Frame, Leaf Frame, Flower Wreath, Stone Frame and Golden Ribbon
  (drawn as rings until the avatar became a rounded square later that day; now rounded-square frames, their catalog ids
  unchanged),
  drawn by the kit in the reference look (`ProfileFrames`, `UiRaster.ProfileFrame`, contracts/look.md §6.11) MUST be
  every player's from Level 1 (the catalog's `free` items: owned without a save entry, never given, sold or shown by
  default), listed first in the Frame tab, before the Wardrobe opens too, the picked one on a green disc with the check;
  the Badge tab starts with an always-available "No badge" choice and the earlier frames keep their tinted band)*; the
  name's field, the playtest asking with the system's text dialog), and one button: "Save" keeps every choice and
  closes the card; "Buy for N" buys the picked avatar once (`ProfileService.TryBuy`), short Petals say so. A name is 1–16 letters, digits, spaces, `_ - .` (Latin and Cyrillic). The avatar shows on Home, the page, the
  card, the Wardrobe's profile tab and the player's own leaderboard row; while its picture is missing, its family's
  hero stands in. Presentation and profile cosmetics only (spec 001 FR-063 as amended): no gameplay effect.
- **FR-038** *(the owner's clearing styles of 2026-10-06; amended the same day: the previews loop all the time and
  each card has its button; Head Bonk added by the owner on 2026-11-04, Ninja and Paper Plane on 2026-12-24)*: The board MUST clear in one of ten styles, in both builds
  and in the Store's previews alike. The kit's engine-free `ClearStyles` and `ClearLook` hold the styles' timing and
  look, and each host only draws the list they give (contracts/look.md §6.12). Every style takes the same time for a
  tile (`ClearStyles.TripSeconds`). The Bloomlings leave the arch in a line, each style splitting the trip into its own
  legs:
  - **Blossom** (bought since 2026-10-11, below): the tile sinks, turning, and a five-petal flower opens where it was, then fades into the
    picture.
  - **Munchers** (free, every level's since 2026-10-11): the Bloomling climbs onto the tile and eats it in three bites, crumbs flying, then waddles home
    round and full.
  - **Fireflies**: the tile glows and breaks into fireflies that hover and drift in a swarm to the slot.
  - **Bubbles**: the Bloomling blows a soap bubble round the tile, which floats on a lazy wave to the slot and pops.
  - **Pushers**: the Bloomling steps behind the tile and pushes it home, the tile tumbling a cell at a time, then
    hopping from the arch into the slot.
  - **Fireworks**: the tile swells white and pops, its sparkles flying in arcs to the slot.
  - **Confetti Parade**: the tile squashes and stretches and pops into confetti and a ring.
  - **Head Bonk** *(the owner's paid style of 2026-11-04, `clear.bonk`)*: the Bloomling takes the tile into its hands, where it
    grows (over its head: the flat family walkers have no hands), tosses it up spinning; it bonks on the walker's
    head and shatters, the walker squashed by the knock, stars circling. Bought once for Petals from L40 like the other bought
    styles (`economy.price.clearing`, 3500; its card alone in the middle of its row, the wide Parade under it), with its
    live preview, its sounds (`BonkCrack` collect, `BonkToss`, `BonkHit`, synthesized by `ToneSynth`) and its haptic. Its
    act after the rules' clear lasts `ClearStyles.HandsLinger` (1.0 s, `ClearStyles.Linger`; presentation only, the rules'
    clear and every outcome stay).
  - **Ninja** and **Paper Plane** *(the owner's picks of 2026-12-24, `clear.ninja`, `clear.plane`)*: the Bloomling in a headband
    kicks its tile up and cuts it in two in one leap; the Bloomling jumps its tile flat, folds a paper plane of it and throws it,
    and the plane loops the loop. Bought like Head Bonk (3500), between it and the Parade. A third one shown that day, UFO, is a
    draft (`ClearStyles.Drafts`) and MUST NOT be in the Store or on a level.

  Blossom and Munchers MUST play by level (Blossom on Levels 1–10 and odd levels, Munchers on even levels from 12)
  while the player has chosen no bought style. A chosen bought style MUST play on every level. The Store MUST show an
  Animations tab from its unlock (L12): the free pair's card first, then each bought style's card with its live
  preview, which MUST loop all the time (never only under a finger), its 5000 Petals price, and a padlock before L40.
  Each card MUST carry its action button (contracts/look.md §6.12): the lotus and the price while it can be bought (no "Buy" word, and 1.5 times as tall as the outfit cards' cost pills: the owner, 2026-10-06; it read "Buy" with the price) (from
  L40), "Choose" for an owned style that is not chosen (the free card while a bought style is chosen) and "Chosen" with
  a check for the chosen one. A tap on a card asks to buy the style from L40 (the purchase confirmation, FR-040, buys and
  chooses it), before that it says from which level, and when owned it chooses the style; the free card brings back
  the pair. Presentation and
  board cosmetics only (spec 001 FR-063 as amended): no outcome changes, and the tiles, pods and walkers keep their
  variant icons and colors.

  *Amended 2026-10-11 (the owner: "the Blossom animation must be in the Store; Munchers stays the main one; any price,
  we will review the whole economy later"):* Munchers is the only free style and MUST play on every level, the
  onboarding's too, while no bought style is chosen. Blossom MUST be a bought style like the other five, sold in the
  Store's Animations tab first among them (six bought styles), at the same price (Remote Config
  `economy.price.clearing`) and from the same level (L40). The Animations tab MUST show Munchers' card first, then the
  six bought styles; the free card brings back Munchers. The rules above that name the free pair read Munchers.
- **FR-039** *(the owner's loading screen of 2026-10-06, "the lotus")*: Both builds MUST show the lotus loader as the
  splash and the lotus iris between levels (contracts/look.md §6.13; the kit's `LotusIris`, slots `brand.splash_art`,
  `bg.splash`, `ui.lotus_iris`). The splash (spec 002 FR-016 as amended) MUST show the logo and the lotus on the
  parchment from its first frame, a ring of twelve petals round the lotus lighting up one by one as the game loads
  (never faster than over 1.15 s) and "Loading..." under it; once everything is loaded and the first screen is up, the
  iris MUST open from the lotus on it (0.55 s). The win's Next MUST close the iris over the win (0.5 s) to the
  parchment, pop the lotus in with "Level N" under it and the ring spinning, start the next level under the closed
  cover (an interstitial that is due shows here, spec 001 FR-053), hold 0.9 s and open on the level (0.5 s), about
  1.9 s in all. The iris is a round hole in the parchment with a pink rim, centered on the lotus. Nothing takes a tap
  while the cover shows. Presentation only: no rule or progression changes.
- **FR-040** *(the owner's request of 2026-10-06: "Every purchase needs a confirmation popup")*: Every purchase MUST ask
  for confirmation before anything is spent, in both builds (contracts/look.md §6.14; the kit's `PurchaseConfirmation`,
  `ScreenLayout.PurchaseConfirm`, slot `ui.card.purchase`): for Petals, the Store's boosters, cosmetics and clearing
  styles, the Wardrobe's items for sale, a booster used in a level without charges and the profile's avatars; for real
  money, every product the purchases layer sells (Remove Ads from its card and from the Store, the Petal packs, the
  starter pack, the booster bundle). The card MUST show the item's picture, name it and its price ("Buy Fireflies for
  5 000 Petals?"), the cost pill, a green Buy and a cream Cancel. Nothing MUST be spent before Buy; Cancel (and the
  system back) MUST buy nothing. Short Petals MUST say so without asking. For real money the confirmation comes before
  the platform's purchase flow, whose own sheet then confirms the payment once more. Analytics and the economy stay as
  they were: a confirmed purchase does exactly what the tap did before (a booster bought in a level is still a
  `petals` use). *Amended by the owner on 2026-12-18*: first, a clearing style's live preview takes the card's width and
  Cancel is plain text ("Cancel without outlines, without anything: a text button"). Then, after the owner's mockup
  of that day ("like this, only without the coins' pill n → y; our purchase button and the cross instead of Cancel"), the
  card MUST be the popups' card (cream since 2026-12-22) with the owner's sign over its top edge (the title arched on it), a glow of rays
  behind the picture, the item's name with "×N" when the purchase gives more than one, a note only for a state (checking,
  offline, pending, a changed price, a failure, short Petals, the store's own sheet next; without one the button comes up
  under the name and the card is lower), and our green purchase button with the price, narrower and taller than the
  Shop's with bigger letters (the owner's next word that day); no balance and no Cancel button: the red round close over the card's corner (and the system
  back) MUST buy nothing. "Cancel request" stays as a text action only while a server request is pending.
- **FR-041** *(the owner's request of 2026-10-06: scrolling the cosmetics bought every cosmetic in a row)*: On a page
  that scrolls (the Store, the Wardrobe, the Collection, the Leaderboard, the profile's edit card) a tap MUST fire only
  when the finger lifts within `touch.slop` (10 dp) of where it went down; a drag farther MUST never tap (nothing looks
  pressed) and, at least `touch.swipe` (40 dp) long, MUST turn the page as the arrows do, in both builds
  (contracts/look.md §6.15; the kit's `TouchGesture`, the playtest's `IPainter.Scroll`, Unity's `SwipePager` and the
  EventSystem's `pixelDragThreshold` from the screen's dpi). Taps elsewhere (the board, the tray, a level's buttons)
  keep firing where the finger lifts.
- **FR-042** *(the owner's request of 2026-10-07: "sounds and micro-vibration for each board-clearing animation, pleasant
  in the hand, as in Colony Flow")*: Each clearing style (FR-038) MUST sound and feel its own way, in both builds
  (contracts/look.md §6.16; the kit's `ClearSounds`, `ClearLadder`, `HapticPattern`, `ToneSynth.Clear` and
  `FeedbackPolicy`): its collect MUST play with each tile's clear (the slot's count going down), on the next step of its
  pod's ladder of ten pentatonic notes (the first tile on the lowest, the last on the highest, then the pod done's
  chord), and its act's textures MUST play at the moments its look draws them. Every sound MUST be synthesized by the
  game (no audio asset, nothing of Colony Flow's, spec 001 FR-091), click-free and short (under 0.65 s), the textures
  quieter than the collects and the collects quieter than the pod done; at most `ClearVoices` (5) clearing sounds MUST
  start within `ClearWindowSeconds` (0.2 s, real time; textures `TextureVoices`, 3), each sound spaced by its own
  spacing. Each tile's clear MUST carry one micro haptic of the style (one or two crisp transients of 0.7–1.0 strength,
  under 60 ms, as amended on 2026-10-08: "they are barely felt"), at most one every `MicroGapSeconds` (90 ms) after the last pattern ends and never over a stronger one;
  phones play the transients where they render them (Android's composition primitives from API 30, iOS impact
  feedback), else a short soft pulse where they have amplitude control, and no tile haptic where they can only buzz. A
  pod done MUST play its light "ta-dum". The Settings toggles (spec 001 FR-073) MUST keep each off; the Store's previews
  stay silent. Presentation only: no rule, timing or outcome changes.

- **FR-043** *(the owner's request of 2026-10-08: "the connected pods should be marked somehow")*: Every connected pod
  (spec 001 FR-035) the tray shows MUST carry the link badge (`UiRaster.LinkBadge`: a white chain of two woven links on
  the count badge's disc in its group's color, `state.link`, `state.link_2`, `state.link_3` by the groups' order) over
  its frame's top right corner (`PodChip.Link`, 0.52 of the pod's height), in every row, wherever its partners stand; the
  link bar MUST still join members side by side in one row. A column whose "+N" hides a member MUST show a smaller link
  badge (0.74 of it) at its "+N" disc (`PodLinks.HiddenMark`). A refused tap on a connected pod on top whose partner is
  not on top (`PodLinks.WaitsForPartner`) MUST say "Its linked pod isn't on top yet" (`refusal.partner_buried`) and pulse
  a ring of the group's color twice in 1.2 s round each buried member the tray shows, or round the "+N" disc that hides
  it (`PodLinks.Hint`). Both builds (contracts/look.md §6.17; the kit's `PodLinks`, the playtest's `PodPainter`, Unity's
  `TrayView`; the level tester says the same). Presentation only: the rule and every tap's outcome stay.

- **FR-044** *(the owner's request of 2026-10-08: "cells like cubes, but not cubes", buttons "as if laid on a volumetric
  plane"; the colors "between 5a and 6a")*: Every board tile MUST be a soft cube (`UiRaster.Cube` through `UiRaster.Tile`
  in the board style): a rounded square top (corners 17% of the side) whose edges round down over 12% of the side, lit
  from the upper left, over a deeper front face of 10% of the side (`UiRaster.CubeSide`), in a clear margin of 3.5%
  (`CubeMargin`), its symbol or the owner's icon on the top's middle (`UiRaster.TileLipShare`). Every icon button, the
  speed pill and the profile avatar's default border MUST be the wooden plate (`UiRaster.ButtonPlate`): a caramel
  laminate whose border, 10% of the shorter side, rounds over, lit at the top, over its front side, in a deeper outline;
  every icon button and the speed pill MUST carry the cream face raised on it (`UiRaster.ButtonFace` in
  `UiRaster.RaisedFaceBox`), which a press sinks by up to 3% of the button (`UiRaster.RaisedFaceSink`); every brown glyph
  on a cream face MUST be raised (`UiRaster.RaisedGlyph`, `RaisedChevron`). The plate's and the face's color are the
  owner's pick (`PlateVivid` 1.425, `PlateDepth` 0.475, `FaceVivid` 1.25, `FaceWarmth` 0.35). Both builds
  (contracts/look.md §6.18; the playtest's `Kit.RimmedIconFace`, `Kit.RaisedPlate`, `Kit.RaisedGlyph`, Unity's
  `UiKit.IconFace(..., rim: true)`, `UiKit.RaisedPlate`, `UiKit.RaisedGlyph`). Flat 2D pictures only (constitution VII);
  presentation only: no layout, rule or tap outcome changes.

- **FR-045** *(the owner's popup mockup of 2026-10-08: "rectangular with rounded corners", rows "exactly like the buttons
  but without the rim", the sign "in the color we made and the texture of the buttons' rim", "every button the new ones,
  even Play")*: Every popup card (`Kit.Card` / `UiKit.Card`, the jam card, Unity's modal) MUST be the wooden frame
  (`UiRaster.CardFrame`: the plate laminate, `CardFrameUnits` 26 on a 920-unit card, round a cream panel) with the leaves
  and flower over its top-left and bottom-right corners (`CardLook.Decoration`), its title on a wooden sign over the
  frame's top edge (`CardLook.Sign`, the ivy by default) with the owner's lotus behind it (`CardLook.Lotus`), and the close
  button over the top-right corner. Every wooden sign MUST be the laminate plank (`UiRaster.LaminateSign`). Every list
  row (Settings, Store, Leaderboard; the player's own row keeps its green tint) and the dev row's pills MUST be a raised
  cream slab (`UiRaster.RaisedFace` in the cream set); the Settings rows MUST carry their icons
  (`CardLook.SettingsIconOf`). Every primary and secondary button, the jam choices and the clearing cards' buttons MUST be
  raised on the plate (`UiRaster.ButtonPlate(w, h, share)`, `ButtonFace(w, h, set, share, gloss)`; 0.5 for the pills,
  `ChoiceRadiusShare` 0.22), the colored faces with the smooth gloss. Both builds (contracts/look.md §6.19; the playtest's
  `Kit.Card`, `Kit.CardFrame`, `Kit.RaisedButton`, `Kit.RaisedRow`, `Kit.WoodSign`; Unity's `UiKit.Card`,
  `UiKit.CardFrame`, `UiKit.CardDecoration`, `UiKit.RaisedButton`, `UiKit.RaisedRow`, `UiKit.WoodSign`). Presentation only:
  layouts, rules and tap outcomes stay.

- **FR-046** *(the owner, 2026-10-08: "on the win page the board must look as in the gameplay, volumetric")*: The
  finished picture on the win and in the Collection MUST draw each target cell as the board's soft cube (FR-044,
  `TileStyle.Board`, the owner's field icon on the top's middle) in both builds (the playtest's `BoardPainter.Picture`,
  Unity's `WinPictureView` and `BoardPictures.Finished`); stones and grass stay. Presentation only.

- **FR-047** *(the owner's audit request and page references of 2026-10-08: every row, every rimmed button, every page's
  wooden border, the base frame, "everything subject to such replacements")*: The Store, Leaderboard, Collection and
  profile pages MUST sit in the wooden card frame (`Kit.CardFrame` / `UiKit.CardFrame`) with the owner's flowers over its
  corners (`CardLook.PageFlowers`, `Kit.PageFlowers` / `UiKit.PageFlowers`). Every row, cost pill, toast and pill MUST be the
  raised slab (`UiRaster.RaisedRow(w, h, r, set)`; the own row `GardenLook.RowYou` with its green rim). Every tab, booster
  tile, Store tile and price, the Petals pill and every "+", the HARD badge, Home's promo plates, the win's rewards, the
  guides' icons and the Daily Challenge's sun MUST be raised on the plate (`Kit.RaisedButton` / `UiKit.RaisedButton`), the
  unselected tabs in `GardenLook.Tan`. The profile's stats and achievements, the outfit cards and the Collection's frames
  MUST be tiles in a thin wooden rim (`Kit.FramedTile` / `UiKit.FramedTile`, `GardenLook.TileRimShare`). The Wooden Frame
  MUST be the plate's laminate (`UiRaster.ProfileFrame`), and the profile page's wooden frames carry flowers over two
  corners (`AvatarLook.Wooden`). Both builds (contracts/look.md §6.20). Presentation only: layouts, rules and tap outcomes
  stay.

- **FR-048** *(the owner's request of 2026-10-08: "the toggles volumetric too, remember the reference. And so on")*: Every
  switch MUST be the mockup's (`Kit.Toggle` / `UiKit.Toggle`): its track pressed into the row (`UiRaster.ToggleTrack`; on,
  `GardenLook.Green` with a faint check in its left end; off, `GardenLook.TanDeep` with a faint leaf in its right end, so
  the state never rests on the hue alone) and a round cream button for its knob (`UiRaster.ToggleKnob`, `KnobShare` of the
  track's height), in Settings `CardLook.SettingsToggleBox` (160 × 82 units). The Leaderboard's portraits MUST be raised on
  the plate and its offline names and scores pressed-in grooves (`UiRaster.Groove`); the check badges MUST be a glossy
  green ball and the padlock badges the switches' knob (`UiRaster.Ball`, `ToggleKnob`). Both builds (contracts/look.md
  §6.21). Presentation only: the switches' states, their taps and the rest stay.

- **FR-049** *(the owner's batch of 2026-10-08: green buy buttons, plain profile, no sprigs on popups, bigger avatar cells,
  calmer backgrounds)*: Every price that buys MUST be the Animations tab's green button (`Kit.CostPill(..., button: true)` /
  `UiKit.CostPill(..., button: true)`: `GardenLook.Green` glossy on the plate, a white price): the Store's Shop and
  outfits, the Wardrobe's outfit cards, the avatars. The win's top plaque MUST be the laminate sign. The locked Wardrobe's
  notice MUST sit in the pages' wooden card frame with the corner flowers. The pedestal (`UiRaster.Pedestal`) MUST be the
  soft-volume stone of the owner's fountain, its size and top unchanged. The profile page's content MUST carry no flowers
  (the frame's corner flowers stay). No popup card and no popup's main button MAY carry the sprig (Home's Play, the win's
  Next and the milestone's Continue keep it). The Edit profile grid MUST take three columns where its cells come out
  bigger than with four (`ScreenLayout.ProfileEdit`, `ProfileEditRegions.Columns`), its cells as wide as the card allows.
  The Wardrobe's family names MUST stay above the outfit panel. Every owner background MUST be shown blurred by a
  Gaussian of 3 / 1080 of its width and its colors multiplied by 0.86, the Home fountain's layers by 0.86 only, done
  offline (`tools/heroanim/backdrops.mjs`, `backdrops.json`) from the pictures as delivered (`tools/heroanim/backgrounds/`).
  Both builds (contracts/look.md §6.22). Presentation only: layouts' order, rules and tap outcomes stay.
- **FR-050** *(the owner's Daily Reward of 2026-10-09: five claims a day, Home's "!")*: The Daily Reward card MUST show
  the day's five steps of spec 001 FR-055 (as amended) in the popups' look (`DailyRewardCard`; `MetaCards.DailyReward` /
  `DailyRewardPopup`): the reward basket in its light, then one raised row a step with its number, the lotus and "+N",
  and at its right its Claim raised on the plate (an ad step's after the ad mark, both large: the label 0.8 and the mark
  0.92 of the face), green on the next step and greyed, not active, on a later one, or a claimed step's green check;
  under the rows the time to the next steps (midnight UTC).
  The steps MUST be claimed in order on the card, which stays open; a claim pops its check in and raises its "+N". Home
  MUST NOT open the card by itself; while a step waits and the card was not opened that UTC day, the Daily scene (FR-032)
  MUST wear the "!" badge over its plate's top-right corner (`ui.badge.alert`, `DailyRewardCard.BadgeDisc`), which opening
  the card hides until the next day (the save's `daily.rewardSeenUtcDate`). Until the rewarded ads pay, an ad step whose
  ad cannot show MUST take the ad's stand-in (`DailyRewardService.AdStub`). Both builds (contracts/look.md §6.23).
- **FR-051** *(the owner, 2026-10-10: "the clapperboard, use the clapperboard everywhere; write it into the rule", then
  "C": blue, so it stands out)*: Every rewarded ad MUST be marked with the clapperboard and with no other mark (no video
  camera, no ▶): a blue sticker, the same on every face (`GardenLook.AdMarkLayers`: a dark blue outline, white under the
  stripes, the striped clapperboard `ui.ad` in `set.blue`), drawn by `Kit.AdMark` / `UiKit.AdMark`: before "Claim" on the
  Daily Reward's ad steps, on the win's ×2, before "Free" on a cream cost pill (the jam's free rescue, Home's free
  booster; `GardenLook.AdMarkPillShare` of the pill's height), at `GardenLook.AdMarkDisabledAlpha` on a greyed button. A
  new rewarded placement MUST take the same mark. Both builds (contracts/look.md §6.24).

### Key Entities

- **Material picture**: an engine-free RGBA picture of a material (wood, stone, parchment, candy tile) rendered at a
  pixel size by the kit and cached by each build.
- **Tile look**: a variant's candy tile in one of two styles: board (small, embossed symbol) and sticker (pods, slots,
  jam row: a detailed symbol with a light edge).
- **Hero frame**: one pre-rendered picture of a hero's idle or reaction, cropped from a 448 × 504 cell whose feet line
  is at 90% of its height, with its crop and two head points in the kit (`HeroMotion`).
- **Home layer**: one picture of the owner's layered Home with its box in the 852 × 1846 picture (`HomeLayers`).
- **Page header**: the header row of the four pages, the Wardrobe, the Store, the Leaderboard and the Collection
  (`PageHeader`): the back button, the banner and the Petals pill's box on one line.
- **Bottom menu**: the wooden bar of Home and the four pages (`BottomNavRegions`): its plank, the shown places
  (`NavPlace`) in order with their icons and touch boxes, and the medallion over the active place.
- **Pod chip**: one pod of the tray's grid at a depth of its stack's column (`ReferenceGameplayRegions.Pod`, `Chip`).
  It has a frame 1.3 times as wide as tall centered in its place, an inner panel, the icon and the tile's square over
  the panel's middle, the count at the panel's bottom right corner and the "+N" disc over the frame's top left corner
  (`PodChip`).

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Side by side with the reference, a reviewer recognizes every listed element (board, tiles, stone border,
  slots, boosters, pods, top bar, buttons, jam card, win card, Home, Wardrobe/Store) in the preview frames.
- **SC-002**: All 66 variant pairs stay readability candidates (minimum CIEDE2000 ≥ 10 under the three simulated
  deficiencies).
- **SC-003**: Every existing test suite passes (core, client check, backend, playtest check, preview checks, art
  check), and the preview's touch-target and safe-area checks pass for every frame.
- **SC-004**: No screen file uses a literal color or size, and every new stand-in is a registered asset slot that
  appears in the regenerated asset inventory.
- **SC-005**: `pictures.md` lists every owner picture with its slot.
- **SC-006**: Every Meshy family has a 4 s idle loop (96 frames at 24 fps) and a 2 s reaction (48 frames), Twig its
  Blender clips (a 3 s idle, a 1.5 s reaction and the win's 3 s cheer) and Sprig its (a 4 s idle, a 3 s wave and the
  win's 2 s celebrate and 3 s clap), all starting and
  ending on the idle's first pose, as the owner's table says (`HeroMotionTests`).
- **SC-007**: The 756 hero frames take under 32 MB in the repository (612 under 27 MB before Sprig's model), and `node tools/heroanim/check.mjs` verifies every
  frame, every Home layer and the generated kit files against the last bake.
- **SC-008**: On every screen shape from 16:9 to 21:9 the four heroes' seam pictures lie inside the screen, under the
  logo and above the level plaque, each about its measured height, with its shadow under its feet (`HeroMotionTests`).
- **SC-009**: In the preview and on a device, a tap on a hero makes it react and a tap on Play, a side button,
  Settings, the Petals pill, the plaque or the bottom menu does what it did before FR-028 (and a tap on the header's
  avatar what FR-024 says).
- **SC-011**: On every screen shape from 16:9 to 21:9 and for one to five shown places (the screens show all five since
  2026-10-04), the bottom menu lies across the screen's bottom with its plank on the safe bottom, its places in order
  and evenly spread, the medallion over the active place rising above the plank and inside the screen, every other
  place's touch box at least the touch minimum inside the safe area and a locked place's padlock badge inside its icon
  and the plank's band; Home's Play and teaser row and the four pages' content end above its top; the Leaderboard and
  Collection pages keep their regions in order on the Store page's frame with every target reachable, eight rank lines
  fitting and three frames to a row; the locked notice keeps its parts in order inside its area
  (`ReferenceLayoutTests`); and in the preview its places open what FR-030 says, page to page, back returning to Home
  (frames 5, 6, 17, 20 and 27; locked, frames 29 to 31).
- **SC-010**: These hold on every screen shape from 16:9 to 21:9, with two to six Source stacks, with or without
  boosters, a badge or a bottom entry (`ReferenceLayoutTests` checks them on its phone shapes):
  - no two pods of the tray overlap;
  - four rows show from a safe aspect of 1.95 and three below it;
  - the board keeps at least a third of the safe height;
  - each exposed pod's touch box is at least the touch minimum and stays inside the safe area, clear of the other
    pressed controls.

  In the preview, every pod shown in the gameplay frames shows its variant and count, or "?" and its count.
- **SC-012**: In the preview, every purchase asks first and a cancel buys nothing: a booster bought in a level, a
  clearing style (frame 49), a cosmetic (frame 26) and an avatar (frame 40); a drag over the cosmetics buys nothing and
  a swipe turns their page (frame 26); the Animations cards show Buy, Choose and Chosen and their previews keep the host
  drawing (frames 42, 43 and 49; `PurchaseConfirmTests`, `ClearingServiceTests`).

## Assumptions

- The owner's later 3D heroes and backgrounds will be delivered as PNG files at the listed sizes, and the builds will
  show them through the existing picture slots. The animated heroes came as FBX models instead (2026-10-02); they are
  pre-rendered into PNG frames offline (FR-028), never loaded as models.
- The jam keeps our recovery choices (spec 001); the reference's Shuffle button in the jam card is shown only if the
  rules offer Shuffle there.
- The playtest gets a Wardrobe screen (FR-025, owner's review); its Store cosmetics tab keeps the Wardrobe look for the
  items sold there.
