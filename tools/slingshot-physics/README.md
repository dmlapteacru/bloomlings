# Slingshot+ balance tool

The physics slingshot's numbers for each stage (the owner's prototype of 2026-12-13, in 3D since 2026-12-14;
`product/plans/minigames-and-hero-rewards-2026-12-13.md` §4.4–4.7). Not in the solution: it compiles the game's own files
(`client/Assets/Bloomlings/Meta/MiniGames/SlingshotPhysics*.cs`) with `BLOOMLINGS_PHYSICS3D` and Jitter2.

```
dotnet run -c Release --project tools/slingshot-physics              # every stage (about a minute)
dotnet run -c Release --project tools/slingshot-physics -- --stage 4 # one stage
dotnet run -c Release --project tools/slingshot-physics -- --casual 40 --good 12 --no-greedy
dotnet run -c Release --project tools/slingshot-physics -- --trace 5 greedy   # the table after each shot (simple, greedy, casual)
dotnet run -c Release --project tools/slingshot-physics -- --dump 1 simple 3 stage.json  # frames as JSON (each item's solids as points)
dotnet run -c Release --project tools/slingshot-physics -- --first 2       # each item's strike as the first shot: items taken (high, middle, low)
dotnet run -c Release --project tools/slingshot-physics -- --first 2 7     # one item's strike: its hits and what is left where
dotnet run -c Release --project tools/slingshot-physics -- --freeze        # the freeze test's check on every stage (must stay under 1)
dotnet run -c Release --project tools/slingshot-physics -- --perf    # milliseconds a world step on each stage
dotnet run -c Release --project tools/slingshot-physics -- --play 200 --good 24   # how the tables play for a new player (PlayReport.cs; [--stage S])
dotnet run -c Release --project tools/slingshot-physics -- --spots 4      # what a shaky first shot at each thing seen moves and takes: where a hit hardly shows
dotnet run -c Release --project tools/slingshot-physics -- --knock        # how far each table's things stray awake, knocked and on a tilt, and which strays most
dotnet run -c Release --project tools/slingshot-physics -- --quick 200     # a player in a hurry (a tap a second, whatever still falls) beside one who waits ([--every 1.0] [--stage S])
dotnet run -c Release --project tools/slingshot-physics -- --quick-perf   # what a step costs with several acorns about, on the biggest table
dotnet run -c Release --project tools/slingshot-physics -- --stage 3 --trace-seed 45   # one casual run of --play shot by shot (it names the long ones)
# any of them with --fair: the six packs of 2026-12-21 (PhysicsTables), --drafts: the set's eight drafts (PhysicsSetTables), --trials: the four trial packs (TrialPacks.cs)
```

Columns: `items` everything but the mossy stone + the mossy stone (slabs, posts, the boulder; the goal is an empty table:
every item counts); `settle` how far the items moved (cells, plus their turn in radians) while the stage settled before the
first shot (the test holds it under 0.07, the stages keep under 0.03;
`BROKE` means something fell off, a `LIFTED` line under the stage a piece caught on the edge of its neighbour); `simple` the acorns the simple bot (strikes what holds the most up, high on its face)
took, `greedy` the greedy bot (points on every item tried on a replay, the strike that clears the most), `!` not cleared;
`casual` a new player's bot (any item it sees, struck with a shaky aim): mean, 90th percentile and most over the seeds;
`good` a good player's mean (the best of four of the casual bot's shots, tried on a replay); `broken/shot` items gone a shot, `>=3` the share of shots taking three or more,
`max` the most in one shot, `fallen` items knocked off the table a run, `moved/shot` items set moving a shot (gone, moved a
third of a cell or turned 20 degrees), and the median and slowest shot in fixed steps of 1/60 s (the acorn's flight
included; what then rolls on the ground is not). The second line gives each stage's height and the simple and greedy bots' items gone per shot. The same
numbers are held by `SlingshotPhysicsGameTests` (`EveryStage_IsClearedByTheBots_OnTheBudget`,
`AFirstShot_Shows_AndABigCollapseIsPossibleOnEveryTable`, `EveryStage_StandsStill_Knocked_AndOnATilt_OnItsTables_UnderThePagesHeight`).

## The game's six tables (2026-12-22, `SlingshotPhysicsSetStages.cs`)

Built of the set in whole units, a palette each, the third and the fourth on two tables. `--play 200 --good 24` (a new player: the casual bot over
two hundred seeds; a good one: the best of four of its shots):

| table | things | new player: mean (median, 9 in 10, worst) | in three | good player | gone a shot | most at once: usual, best | over within 2.5 s of the strike (median) |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 jam shop | 21 | 6.6 (7, 8, 10) | 1 % | 4.7 | 3.2 | 6, 15 | 93 % (0.9 s) |
| 2 pyramid | 28 | 8.5 (8, 10, 12) | 0 | 6.2 | 3.3 | 8, 18 | 80 % (1.2) |
| 3 two stands | 31 | 9.0 (9, 11, 14) | 0 | 6.4 | 3.4 | 9, 16 | 75 % (1.3) |
| 4 bridge | 37 | 10.3 (10, 13, 16) | 0 | 6.8 | 3.6 | 9, 17 | 73 % (1.6) |
| 5 arcade | 43 | 11.0 (11, 14, 18) | 0 | 7.8 | 3.9 | 10, 22 | 77 % (1.3) |
| 6 castle | 48 | 14.0 (14, 16, 19) | 0 | 10.1 | 3.4 | 9, 18 | 77 % (1.4) |

59.4 acorns a run for a new player, 42.0 for a good one (71 %). Through the game's camera (on since the same day; the table above is the parallel view's)
the same two hundred seeds take 6.6, 9.0, 9.0, 10.3, 11.2 and 14.2, 60.3 in all, a good player 40.3: what a shaky aim meets differs a little, nothing else. Perfect play (each point tried on a replay) needs 4 for the first table, 3 for the second.

A new player's first three shots at a table (600 each; "moved": gone, a third of a cell or 20 degrees), and how much of what is knocked off comes down
before the table, in view:

| table | three or more moved | one or none | falls before the table |
| --- | --- | --- | --- |
| 1 | 79 % | 6 % | 6 % |
| 2 | 88 % | 3 % | 13 % |
| 3 | 83 % | 10 % | 9 % |
| 4 | 83 % | 6 % | 12 % |
| 5 | 79 % | 10 % | 17 % |
| 6 | 83 % | 9 % | 10 % |

How they came to be so, from the eight drafts (61 to 78 % moved three or more, up to 25 % one or none, 4 to 6 % fell before the table; 95 acorns in all for eight):

- **Air between the front and the back**, a third to a half of a unit. Two rows that touch only pass the blow on: the back flies off and the front looks
  whole. With half a unit between them the bridge took 8.1 acorns instead of 10.2, 4.3 things went a shot instead of 3.4, and a shot at a pillar
  moved 15 instead of 6.
- **What the front carries juts out** by a tenth to a third of a unit, its weight still well inside what bears it (tilted by five degrees nothing moves).
  Its carrier slides back, it tips forward, slides off and comes down before the table: the bridge's share went from 5 to 13 in a hundred, a shot at
  a pillar brings four things down in view. Moving the whole building to the table's front edge did nothing. Nor did heavier beams (twice and three
  times as dense): duds up to 25 %, and no more forward.
- **Tables hardly bigger than what stands on them**: a hand at the ends and behind; it is worth half an acorn to an acorn a table.
- **Columns fall together, lintels tie.** A column of three on each other costs one acorn wherever it is struck but at its top. Whoever takes one
  carrier of a lintel gets all that stands on it.
- **The dull shot is the lone thing on top** (a pot, a toadstool, a gable: 1 to 2 moved). Something as high right behind it makes two or three of it;
  each lone one in sight costs two or three in a hundred.
- **A lying barrel carries nothing alone**: what stands on it rolls off when the table is knocked (the first pyramid, blocks and barrels turn about, each on
  its like). In bond, over the joint of two, with blocks at the courses' ends, it stands (0.02 cells in a knock, it was 0.25).
- **Name what juts out last.** A piece comes down onto what was named before it: the castle's low front wall, named after the lintel over it, stood on
  its roof and fell down before the first shot (the test holds every piece to a course of its own table).
- **Two tables of different heights catch long things**: a churn leaned between them for thirty-five acorns. What hangs beside both under the higher
  one's top is off now (`Off`).

## The packs of 2026-12-21, the library

The six tables before them (`SlingshotPhysicsTables.cs`, `--fair`): the jam shop, the can wall, the keg cellar, the brick house, the
pantry and the castle. They took the place of the six slabs on two jars of 2026-12-14 (14 to 22 things, one row deep). On the
same day they were made bigger and fuller: the table is 5.4 cells long instead of 6.6, at the same width on the page, so every
thing is drawn 1.2 times larger, and the packs cover 59 to 85 in a hundred of it (`tools/slingshot-skins/prepare_scene.py` fits
the owner's table pictures to it).

They are kept to compare with. With the acorn of 2026-12-22 (below: "The engine decides a shot") (forty seeds) a new player takes 6.7, 6.6, 9.6, 9.6, 13.5 and 11.5 acorns, 57.4 in all, a good
one about 42; 3.0 to 4.2 things go a shot. The two tables of numbers here and what was learnt from them are the acorn's before it:

| table | things | length, of the table | storeys | height | casual (400 seeds) | good (24) | perfect play | gone a casual shot |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 jam shop | 20 | 59 % | 2 | 1.9 | 6.9 | 5.7 | 4 | 2.9 |
| 2 can wall | 28 | 60 % | 3 + plates | 2.2 | 8.9 | 6.4 | 4 | 3.2 |
| 3 keg cellar | 29 | 81 % | 3 | 3.2 | 10.7 | 7.4 | 5 | 2.7 |
| 4 brick house | 37 | 76 % | 7 (3 courses, beams, 2 of the gable, the roof) | 2.9 | 11.9 | 8.6 | 5 | 3.1 |
| 5 pantry | 46 | 76 % | 5 with the shelves | 3.6 | 12.5 | 8.6 | 5 | 3.7 |
| 6 castle | 48 | 85 % | 7 (3 of cups, the walk, the keep's 3) | 3.8 | 14.1 | 9.9 | 4 | 3.4 |

About 65 acorns a run for a new player, 47 for a good one; the longest of the 2400 casual tables took 21, the shortest 4: none was
cleared in three. The simple bot (6, 15, 13, 19, 9, 14) strikes what holds the most up, which is no plan for tins and bricks.

What a casual player's first three shots at a table do (400 seeds, 1200 shots a table; "moved": gone, a third of a cell or 20 degrees):

| table | three or more moved | one or none | ten or more | the best shot takes |
| --- | --- | --- | --- | --- |
| 1 | 85 % | 5 % | 0 % | 9 of 20 |
| 2 | 75 % | 15 % | 30 % | 17 of 28 |
| 3 | 84 % | 5 % | 10 % | 14 of 29 |
| 4 | 68 % | 12 % | 21 % | 27 of 37 |
| 5 | 78 % | 10 % | 28 % | 33 of 46 |
| 6 | 74 % | 10 % | 17 % | 28 of 48 |

A cast of the numbers with other seeds moves the casual means by a few tenths and the shares by two or three in a hundred.

Designing a table, what the trials showed (some hundred layouts):

- A shot takes a **file**: what stands front to back in the acorn's way (three things that pop at the most) and all that stood on
  them. A file of glass or porcelain costs a new player about 1.5 acorns however high and deep it is, a thing of wood, tin or
  stone about one of its own (kegs two deep 0.7, crates 0.8, a post, a boulder or a slab one or more). So the acorns go by
  the files and the heavy things, not by the count: to put more on a table without making it longer, build deeper and higher.
- Things straight on each other fall together; a shelf holds until enough of what is under it is gone, and its boards are an
  acorn or so of their own at the end. A shelf over three files or two piers comes down well, over five it hardly ever does.
  Carried at its two ends only (the pantry's; lower things fill the room between) it tips with the first end shot away; on
  three files it stood as if nothing had happened.
- Three rows of small things (cups, small jars, bottles) are the best show: nine shots in ten move three or more.
- A single low thing in front costs a whole acorn. What stands near the back edge goes over it.
- (Of `AloneShove` and `JoltGrip` nothing is left since.) Constants matter little next to layouts: twice the acorn's mass, a slippery cloth, softer glass or a faster acorn each moved the
  totals by a few hundredths. What helped (each about 5 to 10 in a hundred): `AloneShove` 3.5 to 5, so what is left alone goes
  in one shot; the keg, the crate and the honey pot lighter (1.26, 1.10 and 0.94 to 0.49, 0.75 and 0.67), so two rows of them go
  over together; `JoltGrip` 0.15 to 0.05, so a loaded thing is shoved farther.
- Perfect play sees through every table in 4 or 5 (it tries each point on a replay); a table where three taps on three files
  empty it needs one thing more that does not pop (the jam shop's flower pots; the pantry with apples for tins fell in three).
- The most lively first shots come from things that carry and can go: the two vases at the back of the brick house's doorway carry
  its beams with the walls, the pantry's end jars both shelves. A table that balances on its walls alone (their load behind
  the bricks' middle) takes a third fewer acorns but falls over on a table tilted by five degrees; one that stands on walls two
  bricks deep takes three to five acorns more. A mossy slab for a lintel kills the house (55 shots in a hundred move three).
- What a player always strikes counts more than the bots' means say: whoever goes for the topmost thing every time needs 15, 16,
  19, 24, 23 and 33 acorns, whoever strikes low in the middle 6, 7, 10, 11, 10 and 10.
- Nothing narrow before a post: a bottle there hid it, and the two read as one thing of glass under moss. A small jar in its
  place shows the post; it costs half an acorn and four or five lively first shots in a hundred.
- What stands alone on top is the dull shot (a birdhouse, a pot, an apple, a ball): each of them in sight costs two or three in
  a hundred. Three of a kind behind one another on top make the same place a good one.
- Kegs a little apart (0.14 cells): with the middle ones shoved out what stood in their grooves slips into the gap; kegs that
  touch stand as an arch, as if nothing had happened.

Packs (the owner's word of 2026-12-21: "stacked in packs, in several levels, layers, rows"): `PhysicsItems.Block`, `Steps`,
`Courses`, `Shelf`, `Lying` with `Stops`, and `Pile` give their pieces from the bottom up; `PhysicsVolumes` lists the storeys
(whole courses of 0.32, so different things of one storey carry one level shelf) and how many rows of each kind the 2.2 deep
table takes. `Place` sets every piece down touching exactly what its solids meet, so a cup's handle that overlaps its
neighbour by a hair lifts the cup onto it: use the helpers' pitches. `PhysicsItems.Lifted` finds such pieces (held up by
something they overlap by less than 0.1 cells); the tool prints them and the tests refuse a stage or a pack with one. Bottles,
boots and round-topped things go on top only (`PhysicsVolumes.Carries`; `Block` and `Steps` throw on a second layer). A pack
settles by at most about 0.01 cells and then does not move at all, however long the world runs, and stands on a table knocked
at 0.3 cells a second or tilted by 5 degrees (`EveryKindsPack_StandsRockStill_AndSurvivesAKnockOnTheTable`; every stage is held
to both too).

## The engine decides a shot (2026-12-22)

The owner's recordings of another game's knock-down event showed what felt unreal in ours: the hand-made limits and pushes round the
engine, a small slow acorn, no ground. So the shot was built anew (`SlingshotPhysicsAcorn.cs`): the acorn is a plain ball, 0.48 cells
across (three quarters of a building thing's unit 0.64; it was 0.30), of mass 0.65, that strikes at 17 cells a second, a little upward, with some
topspin, and from then on only collides. What it takes from the engine: the blow, where and how hard, the shove, the spin, what the
others do, its own way back.

First each of the old rules was switched off alone (ten tables: the six and the four trial packs, 480 shots of the casual bot):

| switched off | things gone / moved a shot | shots that move nothing | rises over 0.4 cells | shot's length after the strike, half / 95 % |
| --- | --- | --- | --- | --- |
| nothing (the old shot) | 4.15 / 5.38 | 0 % | 0 % | 1.2 / 3.5 s |
| `MostSpeed` | 4.14 / 5.37 | 0 % | 0 % | 1.1 / 3.5 |
| `MostRise` | 4.12 / 5.31 | 0 % | 2 % (most 0.9) | 1.2 / 3.6 |
| `MostShove` | 4.29 / 5.50 | 0 % | 1 % | 1.1 / 3.5 |
| `AloneShove` | 4.25 / 5.50 | 0 % | 0 % | 1.1 / 3.5 |
| those four together | 4.31 / 5.45 | 0 % | 10 % (most 3.4) | 1.1 / 3.6 |
| `SweetSpot` | 4.20 / 5.37 | 0 % | 0 % | 1.2 / 3.7 |
| `LowSpot` | 4.27 / 5.48 | 0 % | 0 % | 1.2 / 3.8 |
| `SideArm` | 4.00 / 5.33 | 0 % | 1 % | 1.2 / 3.6 |
| `PopShare` at the whole share | 4.05 / 5.29 | 0 % | 0 % | 1.2 / 3.6 |
| `JoltGrip` | 3.65 / 4.58 | 3 % | 0 % | 1.1 / 3.8 |
| `Snags` | 4.16 / 5.39 | 0 % | 1 % | 1.1 / 3.6 |
| `HeadOn` | 4.08 / 5.35 | 1 % | 0 % | 1.2 / 3.7 |
| `Hurry` | the same steps | | | 1.3 / 3.9 |
| all of them | 3.97 / 4.91 | 3 % | 14 % (most 1.6) | 1.3 / 3.9 |

So hardly any of them did what it was made for, and together they hid one another. The first blow worked by hand (`Meet`) went with them.
With the engine's own collision (an acorn of 1 at 12.5 cells a second) the same tables gave 4.41 gone, 5.41 moved, 1 % duds, 1.4 / 4.1 s. What is
left, and why (the acorn and the numbers below are those of the review that followed, next section):

- `MostRise` 2 cells a second (it was 1.6, then 2.4): 0.22 cells, a third of a building thing in the air, as light things rise in the
  recordings. Without it a few shots in a hundred throw a light thing up by a cell and more (wedged up by the acorn, or something fell on
  its rim); with it nine shots in ten lift nothing over 0.32 cells, and the highest is 0.6, a long thing tipping.
- The acorn's step to what it meets (`MoveAcorn`): a fast ball goes 0.2 cells a step, nearly its radius; it is set down exactly where it
  first touches, and the engine works the blow out there. No force, only no tunnelling. (The engine's own continuous collision
  was read and not used: it leaves the contact a gap, and asks the filter about things the ball never reaches.) When it already
  touches something it still goes into, it stays: moved on past that, it struck a sixth of the things from inside a neighbour.
- What breaks takes from the acorn what a dead stop between the two would (`PassThrough`): momentum, no chosen share, no limit on
  how many: three or four small jars, two large ones.
- The first strike costs a hit whatever it took (glass always pops, wood always cracks), later ones by the thing's own threshold.
- `PhysicsItems.Rebound`: the bounce of the pair acorn and material, 0.55 off stone, 0.5 off tin, wood and clay (an acorn is wood).

**Weights** go by the acorn's 0.65: a block or a hollow thing about half of it, a stone beam two to four times. The mossy stones and river stones were
doubled for it (a post 2.6, the boulder 2.7, a slab 2.5 a cell of its length).

**The tapped thing first** (`Approach`): the ball is brought through the point tapped the way it flies; when a neighbour is in its way, up
to its own radius beside it; when nothing does (the top of what stands behind something as tall), down the viewer's line. Of 384 shots at the
drafts none struck another thing first, of 180 taps all over the trial packs five, all at slits no ball gets through.

**The answer**: 0.32 s of Twig's own frames (from frame 6, the held draw 22 to 36 left out, 60 a second; `twig-sling.json`) and
0.2 s of flight: 0.52 s from the tap to the strike (it was 1.53).

**The ground** (`SlingshotPhysicsGround.cs`): what sinks under the lowest table's top (its centre of mass) leaves the tables' world for one of its own, with
the ground, the tables' tops, legs and feet, and what fell before. It no longer counts. What can break breaks there at its first knock over 2.4 cells a second (a fall lands
at about six), the rest lies a second from its first touch and fades in 0.3 s; 3.5 s after leaving the table everything goes, and
over 24 things those that have lain there longest go first (what is still in the air lands first). Behind the tables the ground's world eases what goes away faster than 2.5
cells a second down to that (`AwaySpeed`): nobody sees it without perspective, and what flew at 15 used to fade in mid air or lie so far off that it seemed to
float level with the table (of 1700 things the farthest tenth lay beyond 6.1 cells, three in a hundred beyond 13; now 4.4 and 5.8). Two worlds, so that nothing under the table can touch what stands on it: a player who shoots while things
still roll and one who waits get the same table, bit for bit. Between shots only the ground's world steps.

**Still.** The rolling resistance (`PhysicsRolling`) is given again before each substep, as the engine
does with its contacts; braking the spin only afterwards let gravity turn every round thing a hair each substep, and piles
crept for ever. A shot ends when nothing on the tables has left its place by 0.005 cells in 0.4 s, not when everything is slow, and the acorn is
gone or has lain for 0.35 s: over 36 replays woken for three seconds nothing fell that the shot's end had left. What a break leaves without a foot has to come to rest anew. The page's
clock no longer hurries the slow end: a tower that leans for two seconds before it goes is the best of it.

**Length and cost.** From the strike: half the shots are over in 1.5 s on the six tables and 1.8 s on the set's drafts, nineteen in twenty in
4.4 s, the longest of 600 7.0 s (`CapSeconds` ends what only creeps). A step of both worlds takes 0.13 to 0.5 ms in the median by the table, under 1
at the 95th percentile, 1.4 ms at the most (best of five runs of each step, so the machine's own hiccups are out).

**Tables by the stage** (`PhysicsStage.Boards`): one or two tops wherever, turned as they say, each on its leg; pieces come down onto the top they are over
(`PhysicsItems.Place`, the higher of two). A thing going over the edge of the higher table may still land on the lower one, and then it counts; one whose weight hangs
beside both under the higher one's top is off.

Tried and dropped: more or no topspin, a flatter or a dipping way (all within a few hundredths), light things half as heavy again (15 % fewer go, no
fewer rises).

### The review of the same day: what was still wrong, and the acorn that came of it

Measured on the six tables, the four trial packs and the set's eight drafts (the casual bot; energy, depth, creep and what falls when woken, every step):

- **Things went into each other.** Contacts were looked for once a step; a struck thing goes a fifth of a cell in one, so it was 0.2 to 0.4 cells inside
  the one behind it before they met, and squeezed out over ten frames. A step is now cut into two or four slices when anything goes over
  0.05 cells in it (`Reach`, `StepWorld`), each with its share of the four substeps, so the piles hold as before: the deepest is 0.1, for a step
  or two. What breaks leaves the world after the slice it broke in, while the world still knows what leaned on it.
- **Jars stayed in the air**: four times in 1650 shots one hung between two pillars that leaned on it by a hair, the jar under it gone. Things laid
  with nothing between them wedge. A collider is 0.01 cells narrower than its thing across what is level as it was set down
  (`PhysicsBodies.Clearance`): no such thing in 1670 shots (one jar on a slope), and nothing to see.
- **The acorn went through everything**: at mass 1, three and a half blocks, it ended behind the table in three shots of four; in the recordings
  the ball comes back or stops. Its weight, speed and rebound were tried together on the drafts (384 to 576 shots each; "beam": how far a standing beam under
  its lintel slides back, struck at its middle; the recording: 0.2 cells):

  | mass, speed, rebound (stone / wood) | gone / moved a shot | duds | ends before the table | beam |
  | --- | --- | --- | --- | --- |
  | 1, 12.5, 0.5 / 0.25 | 4.0 / 4.8 | 1 % | 6 % | |
  | 0.45, 12.5, the same | 2.4 / 3.0 | 14 % | 20 % | |
  | 0.7, 12.5, 0.6 / 0.5 | 3.3 / 4.0 | 5 % | 15 % | |
  | 0.65, 14, 0.55 / 0.5 | 3.6 / 4.3 | 3 % | 15 % | 0.16, and hardly anything comes down |
  | **0.65, 17, 0.55 / 0.5** | **4.1 / 5.0** | **1 %** | **13 %** | **0.29, and 6 to 9 things come down after it** |
  | 0.8, 16, 0.55 / 0.5 | 4.1 / 5.0 | 0 % | 7 % | 0.5, some fly out (its grip at 0.6) |

  With it the set's beam is right at the weight its team gave it (density 1.8, mass 1.4); heavier (2.4, 2.8, tried at 14 cells a second) only made
  duds (6 %, 10 %).
- **What flew far was gone in the air** (one in forty with the quick acorn): a thing left the tables' world only once it sank under the top. It
  leaves 1.5 cells past every edge too, flies on to 13 cells and fades over the last four (`Off`, `GroundReach`, `GroundHaze`).
- **What never breaks flashed and rang** each time the acorn bumped to rest on it: only from 3 cells a second now (`RingFrom`).

Left as it is: about nine things in ten go over the back, since the blow comes from the front. What comes forward does so as in the recordings, when what
carries its front edge slides back under it: a lintel on barrels with jars on it, a wall of bricks with a shelf. Tables that want that show need such a
carrier in the front row. And a gap between two tables as wide as a thing is long (one unit) catches things: make it a unit and a quarter.

`--slingshot-film stall|cans|bricks|jars <u> <v> <out.png>` (playtest/preview) shows a shot at a trial table (or
a table of the game, `1` to `6`) as twelve moments; `--slingshot-tables <dir>` draws all six as placed.

## The toadstool's cap (2026-12-23)

Drawn 0.07 of a cell wider than its unit on every side, red with white spots in every palette (`SlingshotFormsSet.Toadstool`), so it is plainly a toadstool on the barrels it
stands on. Its collider, its mass and its place are the same, so nothing above was measured again; a test holds that no thing of a
table stands under its brim.

## Between two tables (2026-12-23)

The page goes from an emptied table to the next one through its passage (`playtest/design/SlingshotPassage.cs`, the kit's `SlingshotPassage*.cs`), not a
card: the rules know nothing of it. It begins once the last thing is gone, nothing is on the tables (`Busy` is false) and nothing knocked off is still in the air
(`Falling`: it has not touched the ground, or hops there still, 1.6 s at the most), calls `NextStage` once, 1.3 s after its first motion, while the target only sways (setting up and settling a table takes 6 to 10 ms here, several times that on a phone), and fires no acorn of the
game's: the one that strikes the target is the show's own. The numbers here stand as they are.

## Shots over each other (2026-12-22, `SlingshotPhysicsShots.cs`)

The owner, on the engine's shot ("the physics is insanely good"): one has to wait until everything has broken and fallen; "about a second, and the
second one can be shot". So nothing waits for the tables any more. A shot joins the run of the tables' world that is on (`Begin`, `Fire`), several
acorns are about at once (`Shots`, `Acting`), and the run ends when everything stands still with no acorn in the air or on a table; only
then is anything stopped or what hangs over an edge dropped, so a lintel at rest is never taken from under the next shot. The
caps count from the last strike. Twig is ready 0.9 s after a tap (`SlingshotPhysicsLook.ReloadSeconds`: his frames are back at rest at 0.88, so none
is cut), a tap before that waits, one at the most, the latest (`SlingshotWindUp.Next`).

**A shot that has the tables to itself is the old one, bit for bit**: every hit, thud, touch and place of 240 whole tables (2453 shots, 267,504 steps)
hashed before and after. All the numbers above stand.

**At a moving thing.** Half a second passes from a tap to the strike, and what falls goes a cell and more in it. A tap picks the thing and the place on it
(`Aim`), the ring goes with it (`Where`), the acorn is led to where it will be and bends by a few hundredths of a cell on its way (`Follow`), and
where it strikes is found as it arrives (`Arrive`). What broke, fell off, or will be off by then is not followed: what shows at the point
is meant, or within the tap's reach of it, and with nothing there no acorn goes (`Renew`); Twig lets the band down. An acorn in the air when the last thing goes comes back.

`--quick 200`: the same two hundred seeds, a player who waits and one who taps every 1.0 s (0.85 to 1.15; never under 0.9), at any
thing seen, falling ones too ("any"), or at one that stands while there is one ("standing"):

| table | waits: mean (worst) | any | standing | seconds a table: waits, any | nothing struck, no acorn sent, came back (any, a run) |
| --- | --- | --- | --- | --- | --- |
| 1 | 6.6 (10) | 7.1 (11) | 6.8 (11) | 13, 7 | 0.04, 0.32, 0.02 |
| 2 | 9.0 (14) | 9.5 (14) | 9.1 (13) | 21, 10 | 0.04, 0.32, 0.03 |
| 3 | 9.0 (15) | 9.9 (15) | 9.4 (15) | 23, 10 | 0.06, 0.43, 0.02 |
| 4 | 10.3 (16) | 11.3 (17) | 10.4 (16) | 28, 12 | 0.05, 0.58, 0.03 |
| 5 | 11.2 (17) | 11.9 (18) | 11.0 (17) | 28, 12 | 0.05, 0.54, 0.03 |
| 6 | 14.2 (19) | 15.1 (19) | 14.3 (20) | 36, 16 | 0.05, 0.54, 0.03 |
| in all | 60.3 | 64.8 (+7 %) | 61.0 (+1 %) | 149, 67 | |

No table was left uncleared, by any of them. So a hurry costs an acorn in thirteen at the worst (a second one at what was coming down anyway) and nothing for whoever shoots at what stands, and
takes less than half the time; it saves no acorns either. After a burst of two to five quick shots (24 seeds a table) the tables are still 0.9 to 3.1 s after
the last strike in the median, 7.0 at the longest, as after one shot. At most four acorns were about at once. A step of the castle's worlds with
three or more acorns takes 0.29 ms in the median, 0.54 at the 95th percentile; with a shot every 0.45 s, twice as fast as the page allows, 0.33 and
0.63, 2.0 at the most (best of five runs, on the build machine).

The combo counts on over quick shots while the next one lands within 1.4 s of the last thing gone (`ComboKeep`, as long as its caption shows). A
steady hurry keeps it up for the whole table: its best is then the table's count.
