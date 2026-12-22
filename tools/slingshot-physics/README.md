# Slingshot+ balance tool

The physics slingshot's numbers for each stage (the owner's prototype of 2026-12-13, in 3D since 2026-12-14;
`product/plans/minigames-and-hero-rewards-2026-12-13.md` §4.4–4.7). Not in the solution: it compiles the game's own files
(`client/Assets/Bloomlings/Meta/MiniGames/SlingshotPhysics*.cs`) with `BLOOMLINGS_PHYSICS3D` and Jitter2.

```
dotnet run -c Release --project tools/slingshot-physics              # every stage (about 15 s)
dotnet run -c Release --project tools/slingshot-physics -- --stage 4 # one stage
dotnet run -c Release --project tools/slingshot-physics -- --casual 40 --no-greedy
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
`casual` a new player's bot (any item it sees, struck with a shaky aim): mean, 90th percentile and most over the seeds
(the test's four seeds are `--casual 4`); `broken/shot` items gone a shot, `>=3` the share of shots taking three or more,
`max` the most in one shot, `fallen` items knocked off the table a run, `moved/shot` items set moving a shot (gone, moved a
third of a cell or turned 20 degrees), and the median and slowest shot in fixed steps of 1/60 s (the acorn's flight
included). The second line gives each stage's height and the simple and greedy bots' items gone per shot. The same
numbers are held by `SlingshotPhysicsGameTests` (`EveryStage_IsClearedByTheBots_OnTheBudget`,
`EveryStage_StandsStillWhenPlaced_OnTheTable_UnderThePagesHeight`).

Designing a stage (2026-12-14, the big central structures): a new player's acorns are about two shots before something
big comes down plus one for every thing that is left alone on the table afterwards. A thing in the front row costs almost
a whole acorn, a thing lying under a slab or a mossy stone left on the table about half of one, the things of a pyramid on
the slab and what stands on it almost nothing (they leave with the slab or break as they land). So the morning's stages
put most of their things up on the slab, at most one in the front row (the dense tables below add a lower storey), and what
never breaks up high, where it falls off the back. A
pyramid of things lying end on stands still only with its rows touching and a stop touching each end of its bottom row
(kegs also stand on stone without stops).

The stones and bricks (the owner's word of 2026-12-14: "round; jars of different sizes, stones, bricks"): a struck big stone
is a good wedge for a pyramid (it is pushed back and the pyramid rolls apart, as a popped bottle lets it); a stone on a flat
top (a cup, a brick) crowns a stack. A brick takes two hits and never rolls, so a brick left alone on the table costs two
acorns: bricks stand where a collapse takes them along (shelves between cups, a brick on end at a slab's end).

The dense tables (the owner's word of 2026-12-14, evening: every kind on some table, the things packed tighter table by
table so that three acorns never clear one, about ten at most): the big structure on the slab stays (one good shot still
brings it down), and a lower storey under and in front of the slab holds the rest, each thing of it about an acorn for every
bot: small jars lying end on under the slab, a front row of one thing on the first table to five packed side by side on the
fifth. Only what breaks stands under a slab: a slab that comes down on tin or rubber pins it for good (cans under the slab
once cost the casual bot 33 acorns). A thing on top of the structure costs the casual bot about a third of an acorn and the
simple bot nothing, a thing in the lower storey an acorn each, so the casual bot stays about two to three acorns over the
simple one; a front row packed tight costs more than the same things spread (a shoved thing drags its neighbours). The
numbers of 2026-12-14: simple 4, 5, 6, 7, 8, 9; greedy at least 4 on every table; casual 8.7 to 11.7 a table, 61.8 in all,
which the physics game's 75 starting acorns cover with a fifth to spare. `--first` shows which strikes take the most at once.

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
lasts about a second after the strike.

The acorn as a body (2026-12-21; `SlingshotPhysicsAcorn.cs`): it flies its scripted arc, and where it ends it is a ball of
radius 0.15 and mass 0.6 at 18 cells a second. The tapped thing is struck first, always. Every meeting of a fast acorn
with a thing is worked out by `Meet`, swept before the world's step (no tunnelling): what breaks takes its share of the
speed (a small jar leaves about 16 of 18, a medium one 13, a large one less) and the acorn goes on, at most three breaks a
shot; what does not is shoved along the level way out of the acorn, between 0.75 of its middle's height and its sweet
spot, at most at 8 cells a second in a pack and 3.5 alone, and stone, tin and heavy wood throw the acorn back. Under
1.2 cells a second the engine's own contacts take over. A blow jolts a pack: what is struck, and what that knocks on,
keeps 0.15 of its grip for half a second, else a crate under forty things would not budge. Nothing rises faster than 1.6
or goes faster than 9 cells a second. The acorn vanishes once it lies still, lands on the ground, flies off, or after 4 s,
and the shot ends only after that.

Its flight ends on the viewer's line through the point tapped, where the acorn first touches anything (at most 0.75 cells
before the thing tapped), so it never starts inside a neighbour. Only its own way into a thing makes a blow: what falls on
it or carries it along is an ordinary contact, and over a thing's top it goes on with the speed it has left. A contact side on
between two things of storeys one over the other (their heights overlapping by less than 0.03 cells) is dropped
(`Snags`): the next crate's top edge used to stop a shoved upper crate dead.

What it does to a packed table (casual bot, six seeds, tables of 25 to 80 things): 1.5 to 3.2 things a shot, 8 to 34 in the
best, no table cleared by a chain; a shot's length after the strike 1.2 to 1.6 s in the middle, 3 s at the ninetieth
percentile. What to know when building tables: the page looks along the depth, so a row shoved back shows little until
the back row goes over the edge: a pack that stands near the back edge answers a blow best. Two rows of glass let the
acorn through to whatever is third. A thing deep under a heavy load (posts under slabs, the lowest bricks of a tall wall)
hardly moves; the ones at a pack's ends and in its upper half bring things down.

`--slingshot-film stall|cans|bricks|jars <u> <v> <out.png>` (playtest/preview) shows a shot at a trial table as twelve
moments.
