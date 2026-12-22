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
# any of them with --trials: the four packed trial tables (TrialPacks.cs) in place of the game's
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
included). The second line gives each stage's height and the simple and greedy bots' items gone per shot. The same
numbers are held by `SlingshotPhysicsGameTests` (`EveryStage_IsClearedByTheBots_OnTheBudget`,
`EveryStage_StandsStillWhenPlaced_OnTheTable_UnderThePagesHeight`).

The six tables (2026-12-22, `SlingshotPhysicsTables.cs`): the jam shop, the can wall, the keg cellar, the brick house, the
pantry and the castle. They took the place of the six slabs on two jars of 2026-12-14 (14 to 22 things, one row deep). On the
same day they were made bigger and fuller: the table is 5.4 cells long instead of 6.6, at the same width on the page, so every
thing is drawn 1.2 times larger, and the packs cover 59 to 85 in a hundred of it (`tools/slingshot-skins/prepare_scene.py` fits
the owner's table pictures to it).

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
- Constants matter little next to layouts: twice the acorn's mass, a slippery cloth, softer glass or a faster acorn each moved the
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
to the tilt too).

What keeps it still (2026-12-21): the rolling resistance (`PhysicsRolling`) is given again before each substep, as the engine
does with its contacts; braking the spin only afterwards let gravity turn every round thing a hair each substep, and piles
crept for ever. A shot ends when nothing has left its place by 0.005 cells in half a second, not when everything is slow: at
packed tables 35 of 1440 seeded shots used to leave something leaning that fell at the next one, now 4, and the median shot
lasts about a second after the strike. What a break leaves without a foot has to come to rest anew, so a shot whose last knock pops a
thing goes on until what stood on it is down. What goes over the back flies on to 9 cells behind the table (`FarZ`; the acorn to
5), so it lands and sinks out of sight behind it: at 5, one fall in six vanished in the air over the meadow. What teeters or creeps at a shot's end is played up to three times as fast (`Hurry`: the
page's clock, never the steps; from 0.8 s after the strike, once the acorn is gone and everything is slower than half a cell a
second): one shot in ten used to last over 3.8 to 4.9 s at the last four tables, now over 3.3 to 4.2. On the tables of 5.4 cells one
shot in two is over 1.1 to 1.7 s after the tap's release, one in ten lasts 1.6 to 3.8 s, and of a casual player's shots at the house
and the pantry one or two in a hundred last over 5 s by the page's clock (the longest of 26 000 shots 8.4 s): the big collapses, with tins and
bricks still rolling.

Tried and dropped (2026-12-22): a lower kinetic grip, a thing that slides at over 0.08 or 0.3 cells a second gripping by 0.7 or 0.5 of
its friction until it stops, so nothing would creep down a tilted board. Over 1300 shots of the six tables it moved the
long ones about without shortening them (over 5 s: 8 to 4 in a hundred at the pantry, but 2 to 4 at the castle, 4 to 5 at the
house), and the ninetieth percentile stayed where it was. Lighter bricks (2.1 to 1.3) and bricks with less grip (0.8 to 0.55)
changed nothing either.

The acorn as a body (2026-12-21; `SlingshotPhysicsAcorn.cs`): it flies its scripted arc, and where it ends it is a ball of
radius 0.15 and mass 0.6 at 18 cells a second. The tapped thing is struck first, always (on a side that faces away from the acorn's
way, the outer one of a turned crate near an end, it is shoved along that way). Every meeting of a fast acorn
with a thing is worked out by `Meet`, swept before the world's step (no tunnelling): what breaks takes its share of the
speed (a small jar leaves about 16 of 18, a medium one 13, a large one less) and the acorn goes on, at most three breaks a
shot; what does not is shoved along the level way out of the acorn, between 0.75 of its middle's height and its sweet
spot, at most at 8 cells a second in a pack and 5 alone, and stone, tin and a crate throw the acorn back. Under
1.2 cells a second the engine's own contacts take over. A blow jolts a pack: what is struck, and what that knocks on,
keeps 0.05 of its grip for half a second, else a crate under forty things would not budge. Nothing rises faster than 1.6
or goes faster than 9 cells a second. The acorn vanishes once it lies still, lands on the ground, flies off, or after 4 s,
and the shot ends only after that.

Its flight ends on the viewer's line through the point tapped, where the acorn first touches anything (at most 0.75 cells
before the thing tapped), so it never starts inside a neighbour. Only its own way into a thing makes a blow: what falls on
it or carries it along is an ordinary contact, and over a thing's top it goes on with the speed it has left. A contact side on
between two things of storeys one over the other (their heights overlapping by less than 0.03 cells) is dropped
(`Snags`): the next crate's top edge used to stop a shoved upper crate dead.

What it did to packed trial tables (2026-12-21, casual bot, six seeds, tables of 25 to 80 things): 1.5 to 3.2 things a shot, 8 to 34 in the
best, no table cleared by a chain; a shot's length after the strike 1.2 to 1.6 s in the middle, 3 s at the ninetieth
percentile. What to know when building tables: the page looks along the depth, so a row shoved back shows little until
the back row goes over the edge: a pack that stands near the back edge answers a blow best. Two rows of glass let the
acorn through to whatever is third. A thing deep under a heavy load (posts under slabs, the lowest bricks of a tall wall)
hardly moves; the ones at a pack's ends and in its upper half bring things down.

`--slingshot-film stall|cans|bricks|jars <u> <v> <out.png>` (playtest/preview) shows a shot at a trial table (or
a table of the game, `1` to `6`) as twelve moments; `--slingshot-tables <dir>` draws all six as placed.
