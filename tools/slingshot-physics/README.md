# Slingshot+ balance tool

The physics slingshot's numbers for each stage (the owner's prototype of 2026-12-13, in 3D since 2026-12-14;
`product/plans/minigames-and-hero-rewards-2026-12-13.md` §4.4–4.6). Not in the solution: it compiles the game's own files
(`client/Assets/Bloomlings/Meta/MiniGames/SlingshotPhysics*.cs`) with `BLOOMLINGS_PHYSICS3D` and Jitter2.

```
dotnet run -c Release --project tools/slingshot-physics              # every stage (about 15 s)
dotnet run -c Release --project tools/slingshot-physics -- --stage 4 # one stage
dotnet run -c Release --project tools/slingshot-physics -- --casual 40 --no-greedy
dotnet run -c Release --project tools/slingshot-physics -- --trace 5 greedy   # the table after each shot (simple, greedy, casual)
dotnet run -c Release --project tools/slingshot-physics -- --dump 1 simple 3 stage.json  # frames as JSON (each item's solids as points)
dotnet run -c Release --project tools/slingshot-physics -- --perf    # milliseconds a world step on each stage
```

Columns: `items` everything but mossy stone + mossy stone (the goal is an empty table: every item counts); `settle` how far
the items moved (cells, plus their turn in radians) while the stage settled before the first shot (must stay under 0.07;
`BROKE` means something fell off); `simple` the acorns the simple bot (strikes what holds the most up, high on its face)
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
the slab and what stands on it almost nothing (they leave with the slab or break as they land). So a stage puts most of
its things up on the slab, at most one in the front row, and what never breaks up high, where it falls off the back. A
pyramid of things lying end on stands still only with its rows touching and a stop touching each end of its bottom row
(kegs also stand on stone without stops).
