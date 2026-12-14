# Slingshot+ balance tool

The physics slingshot's numbers for each stage (the owner's prototype of 2026-12-13,
`product/plans/minigames-and-hero-rewards-2026-12-13.md` §4.4). Not in the solution: it compiles the game's own files
(`client/Assets/Bloomlings/Meta/MiniGames/SlingshotPhysics*.cs`) with `BLOOMLINGS_PHYSICS2D` and Aether.Physics2D.

```
dotnet run -c Release --project tools/slingshot-physics              # every stage (about 10 s)
dotnet run -c Release --project tools/slingshot-physics -- --stage 4 # one stage
dotnet run -c Release --project tools/slingshot-physics -- --casual 40
dotnet run -c Release --project tools/slingshot-physics -- --trace 5 greedy   # the table after each shot
dotnet run -c Release --project tools/slingshot-physics -- --slow    # what still moves 3.5 s into a shot
dotnet run -c Release --project tools/slingshot-physics -- --set stages.txt  # other stages: rows, a blank line between stages
```

Columns: `items` everything but mossy stone + mossy stone (the goal is an empty table: every item counts); `settle` how far the items moved while the stage settled before the first shot
(must stay under 0.05; `BROKE` means something fell off); `simple` the acorns the simple bot (the lowest target's middle)
took, `greedy` the greedy bot (every target's middle, sides and foot tried on a replay, the strike that clears the most),
`!` not cleared; `casual` a new player's bot (any target, struck a little off its middle): mean, 90th percentile and most
over the seeds; `broken/shot` targets gone a shot, `>=3` the share of shots taking three or more, `max` the most in one
shot, `fallen` items knocked off the table a run, `moved/shot` items set moving a shot (gone, moved a third of a cell or
turned 20 degrees), and the median and slowest shot in fixed steps of 1/60 s (the acorn's flight included). The same numbers are held by `SlingshotPhysicsGameTests`
(`EveryStage_IsClearedByTheBots_OnTheBudget`, `EveryStage_StandsStillWhenPlaced`).
