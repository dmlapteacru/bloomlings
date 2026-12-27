# Event level series (2026-12-10)

The owner's request of 2026-12-10: turn the event pictures (the Home bubbles of `content/experiments/`) into real,
solved levels for the future seasonal events, Normal and Hard, with only the common mechanics (hidden pods, links,
hidden cells, the latch and its key), never a bridge, the water channel, the shutters or another special mechanic.
They are saved here so the event bubble can take them as they are once the events are built (live-ops plan
`product/plans/liveops-plan-2027-02-07.md` §4.5).

| Event | Folder | Pictures | Shown as | Levels (built 2026-12-10) |
|---|---|---|---|---|
| Valentine's Day | `valentine/` | P9201–P9230 (Sweet Hearts — Silhouettes v2), P9231–P9255 (large scenes) | `event.sweet_hearts` | see `report.md` |
| Easter | `easter/` | P9301–P9330 (Egg Trail — Part 2), P9331–P9355 (large scenes) | `event.egg_trail_2` | see `report.md` |
| Summer festival | `summer-fest/` | P9001–P9020, P9101–P9120 (Summer Fest, parts 1 and 2), P9121–P9145 (large scenes) | `event.summer_fest` | see `report.md` |

Every picture is in its event's series once. Egg Trail part 1 (the round-palette experiment removed from
`content/experiments/` on 2026-12-10, in git history) is not used.

## Cleaner pictures, clearer tones, sizes in order (the owner, 2026-12-22)

The owner's word: the cleaner variant for every round, tones of a picture never too close, and no tiny level followed by a huge one
("500, then 700, 1100, back to 900, then 1500, back to 1200, then 2000"). What changed (`content/rounds/redraw-2026-12-21/`):

- The small pictures are redrawn, the large scenes cleaned of stray cubes and drawn on 1369–2700 cells instead of 2500–3500 (the numbers
  below are the first build's); the codes stayed, the versions went up.
- Each picture's own colours are at least ΔE2000 20 apart (`palette-clean.json`, over the older palettes), as near the old ones as that allows
  (`soft.py`); an accent the builder paints is told apart too (`accents.py`). `events.mjs` refuses a board under 20 (was 16).
- The series climbs in waves of eight levels (`events.mjs` `sizeWaves`): two steps up and a smaller one back, the low and the high line both
  rising; it is dealt by annealing over the pictures and their candidates, a step past ×1.45 costing more and more. The class calendar, the
  gentle positions and the album objects' due levels stay. `events.mjs series` prints the sizes and the biggest step.
- Large boards from 1450 cells are built with a mechanic (without one they come out too easy): `build_events.mjs`.

## Readable scenes (the owner, 2026-12-26)

The owner's word over the large scenes: twelve shades are good for recognising the picture but hard to play; levels of 2000 cells and more should be
half as many; the shades further apart; and the colours lie scattered all over, so the eye cannot find the one it needs. Then, over four trial
pictures: "Yes, redraw all 68 large scenes." The study, the style (`STYLE.md`), the drawing kit and every scene's script are
`content/rounds/readable-2026-12-26/`. What changed (the numbers and sizes of the sections below are the earlier builds'):

- All 68 large scenes are drawn again, few big things with one dark outline: 26-93 patches of colour instead of 99-460 (the middle one 47 instead of 278), at most 8 crumbs (2 instead of 182). Five an event have 2000
  cells or more (they were ten or eleven), the rest 1368-1980.
- Every event picture has at most nine shades with its outline (`small.py` folded the small ones), any two at least ΔE2000 24 apart (27 where possible).
- `events.mjs` refuses a candidate with accents, with more than nine shades or with two shades under 24; `build.mjs` there builds the candidates
  (`apply.py --repo` first, which empties the banks of the pictures that changed).

## Large scenes (the owner, 2026-12-10)

The owner's second sheet per event, "Large Scenes": 25 scenes each, 50×50 to 59×59 cells (2500–3500), 12 colours, read
from the sheets cell by cell (`src/large-scenes.mjs`, `palette-large.json`; every pair of a scene's colours ΔE2000 16 apart,
each colour moved at most 10 from the sheet's). The owner chose them in full size and every picture in the series:
17 §2 as amended on 2026-12-10, the engine and the game take boards up to 64×64 (`RoundLevel.MaxSide`,
`RoundPicture.MaxSide` 60, `rules.cjs` validate), the pod budget over 1400 cells is W/62–W/40 (`lib.mjs budget`). Such
a level plays about 30–43 minutes at ×1 (15–22 at ×2; the saved solution's end time). The large scenes are built as
Normal (a Hard that long would be punishing; the small pictures fill the Hard positions; Summer Fest's P9123 measures
only Hard and stands at a Hard position in the second half), and the series mixes them with the small pictures: the large
ones are spread evenly over the Normal positions from the third, each kind keeping its sheet order. A candidate whose
random test straddles a class border (Wilson interval) is used only when its picture has no other, marked "~" in the
report.

Eight scenes measure only Super Hard (6–16 % random wins whatever the mechanics) and stay out of the series: Sweet Hearts
P9232, P9243, P9251, P9253; Egg Trail P9336, P9342, P9346; Summer Fest P9135. So the series are 51 (Valentine),
52 (Easter) and 64 (Summer Fest) levels.

## Scenes (the owner, 2026-12-10)

Each event has two Scene Album scenes from the owner's packs (Sweet Hearts: Cupid Post, Romantic Celebration; Egg Trail:
Easter Bunny Garden, Egg Trail Parade; Summer Fest: Sunny Beach Day, Festival Meadow), 927×1648, four objects each over a
`contact` layer of shadows and joins. `tools/album/import_event_scenes.py <pack> <event>` writes `scenes/`: the background
(JPEG), the contact layer and the objects cropped to their pixels, and `album-<event>.json` (`bloomlings-album-catalog.v1`
with the scene's `contact`). Each object is bound to the event level of the same subject (the rose to «Роза», the hen to
«Курочка с яйцом» …, the table in the script) and opens when that level is won. The series places those pictures (the
owner, 2026-12-10: "rearrange the levels"): the 8 objects' pictures are due evenly, object j of 8 at about (j+1)·N/8, the
first scene's by the middle of the series and the second's towards its end (`events.mjs`, `dueAt`; `series.json` `scenes`):

| Event | Scene 1 (levels of its objects) | Scene 2 |
|---|---|---|
| Valentine (51) | Cupid Post: 26, 18, 9, 11 | Romantic Celebration: 50, 33, 34, 49 |
| Easter (52) | Easter Bunny Garden: 15, 4, 18, 26 | Egg Trail Parade: 41, 50, 35, 33 |
| Summer Fest (64) | Sunny Beach Day: 7, 17, 27, 33 | Festival Meadow: 59, 50, 51, 41 |

The contact layer is always in colour (the pack's README); a locked object is grey as the game's album draws it (82 %
brightness; the pack's README says 85 %). The game does not ship them yet (the event page is not built): the preview
embeds them, frames 320–355 show each scene on the album's page at 0 / 4 … 4 / 4 and with the chest claimed.

## An event's folder

- `event.json`: title, the pictures in the owner's order, the palettes they are shown in (each picture's own sheet
  shades, `content/experiments/<pack>/palette.json`, every pair at least ΔE2000 16 apart).
- `rounds/`: a rounds folder (`ROUNDS_DIR`) of the round tools: `pictures/` (the owner's pictures, approved for the event;
  eight Valentine pictures have 2–3 colours, below the main calendar's stage minimum of 4, kept as the owner drew them)
  and `bank/` (every candidate `levels.mjs build` accepted, with its solution, random test and checks), `levels/` (the
  series picked from the bank, the round tools' level files).
- `series.json`, `report.md`: the series, level by level (class, picture, mechanics, random test, the closest shades).
- `scenes/`: the event's two Scene Album scenes (above).
- `game/`: the series in the game's round formats, written by `events.mjs export`: `levels/L####.json`
  (round-level.v1, numbered 1..N within the event), `pictures/`, `proofs/` (saved solution, random test, checks),
  `conformance/` (the reference engine's replays for the C# check), `palette.json` (the pictures' own colours,
  `RoundLook.UsePalette`), `export.json`.
- `published/` (all three since 2026-12-21): `game/` packed for the playtest, a dev pack (not `rounds publish`, see below), read
  as its own round set, apart from the main levels and their engine. `events.json` (`playtest/Catalog.props` `EventsDir`, the APKs'
  `events/` assets) names the series; one with a `page` is played on its event's map page
  (`playtest/design/TrailEvent.cs` `TrailEvents`): Valentine's on Heart Week's (2026-12-15), Easter's on Egg Trail's (2026-12-25), its levels in
  order, the wins counted, kept and paid. The summer's is played on Summer Bingo (2026-12-26, `playtest/design/BingoSession.cs`): its 64 pictures lie on
  four cards of 4 × 4 (`tools/summer-bingo/cards.py`), the player picks which to play, lines, cards and all four are paid. A series without a
  page is browsed (as Easter's and the summer's were from 2026-12-21; none today): a
  Home bubble opens the level the set was left on (`EventPlaces`, the data folder's `event-places.txt`), ‹ › browse it, a win's
  Next goes on, nothing is counted or paid. The bubbles' pictures are cut from the scenes (`tools/event-bubbles`).
  After a change of `game/`: `dotnet run --project playtest/check -- --publish-dev $PWD/content/events/<event>/published
  --from $PWD/content/events/<event>/game`. Preview frames 310–315.

A level won on an event's page pays a main level's coins for its class (12, 8 more without boosters, 10 more for a Hard and 20 for a Super
Hard one, Remote Config `economy.petals.*`), once a level (the owner's word of 2026-12-27: "coins for every level won there too, by its
difficulty"), besides what the page's stops, lines and chests give. It counts no progress of the main run and gives the mini-games no tokens.

## The series

- A Hard on every 5th position, Normal otherwise; the first level and each one after a Hard a gentler Normal (75 %+
  in the random test); no Super Hard. Since 2026-12-26 a Hard near a border may stand there too (nine shades give a clear Hard more seldom), the heaviest
  ones not early. `event.json`'s `noHard` names pictures that stay Normal (Summer Bingo's cards hold four Hards at the most).
- The first level has no mechanic; no lead mechanic three times in a row; a mechanic on about two Normals of three.
- Each picture once, as close to the owner's order as the classes allow. A candidate whose board shows two colours
  closer than ΔE2000 24 (23.5 counts, the hex rounding), more than nine shades or an accent the builder painted is not taken.
- A picture too easy for a regular Normal (the 2–4 colour Valentine pictures: over the zone even in the reverse order)
  is built as a breather (`--slot breather`, 17 §5 «Передышка»: none or one easy mechanic, 75 %+) and placed in the
  gentle positions.
- Every level is solved (a saved winning solution without boosters), its class measured by the §5 random test (100
  games, 400 near a border) and its hidden pods and cells checked for fairness, as in the main waves.

## Rebuild

```sh
# candidates for every picture whose bank is empty, then the ones still missing, then more Hards (content/rounds/readable-2026-12-26, no accents)
node content/rounds/readable-2026-12-26/build.mjs --jobs 3 <event>
node content/rounds/readable-2026-12-26/finish.mjs --jobs 4 <event>
node content/rounds/readable-2026-12-26/finish.mjs --jobs 4 --hards <event>
# or by hand, always with --accents off (per picture: Normal 'none' + two recipes, Hard two recipes on pictures of 4+ colours)
ROUNDS_DIR=content/events/<event>/rounds node tools/rounds/levels.mjs build <P####> --classes Normal \
  --recipes none,hidden,links --candidates 8 --no-intro
ROUNDS_DIR=content/events/<event>/rounds node tools/rounds/levels.mjs build <P####> --classes Hard \
  --recipes links+hidden,latch+links --candidates 16 --no-intro
ROUNDS_DIR=content/events/<event>/rounds node tools/rounds/levels.mjs build <P####> --classes Normal \
  --recipes none,hidden,cells --candidates 3 --no-intro --slot breather   # a picture too easy for the above
ROUNDS_DIR=content/events/<event>/rounds node tools/rounds/levels.mjs build <P####> --classes Normal \
  --recipes <one recipe> --candidates 3 --no-intro     # a large scene (several minutes a candidate)
node tools/rounds/events.mjs series <event>     # pick the series from the bank
node tools/rounds/events.mjs export <event> --jobs 4   # the game's formats in game/
dotnet run --project core/src/Bloomlings.Pipeline -- rounds validate --rounds content/events/<event>/game
```

## Before an event goes into the game

`rounds validate` passes every check on these levels (schemas, accounting, picture ↔ board, proofs, the C# replay of
every saved solution and random game against the fixtures) except the two placement rules of the main calendar, which
an event series does not follow: the calendar class by number (every 15th level Super Hard) and the mechanic
introductions of 17 §9 (a mechanic only after its introduction level). The event feature needs an event mode in
`RoundLevelValidator` (Normal / Hard only, the event's mechanics, no calendar) before `rounds publish` can pack them;
then the experiment bubbles' browse-only sets can be replaced by these levels. A player below L51 / L61 meets hidden
cells or the latch first in an event, so the event screen should show those mechanics' introduction cards there.
These series carry the reference engine of 2026-12-10 (rules `ec8112e5…`, only validate's board limit raised to 64),
the main game's published levels the earlier `3b0db65d…`: one published set takes one engine (`RoundJson.SameEngine`),
so packing both needs the main levels re-exported or an engine-equivalence record, the owner's decision. The run of
2026-12-10: Valentine 51, Easter 52, Summer Fest 64 levels, every saved solution and random game replayed identically
in C# (32 300 random games); re-exported on 2026-12-11 with the scene objects spread, 33 500 random games, the same result.
