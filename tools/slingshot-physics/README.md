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
```

Columns: `settle` how far the items moved while the stage settled before the first shot (must stay under 0.05;
`BROKE` means something fell off); `simple` the acorns the simple bot (the lowest item it can reach) took, `greedy` the
greedy bot (every target tried on a replay, the shot that clears the most), `!` not cleared; `casual` a new player's
bot (any reachable item, its aim a little shaky): mean, 90th percentile and most over the seeds; `broken/shot`, `>=3`
the share of shots breaking three or more, `max` the most in one shot, `fallen` items knocked off the table a run,
and the slowest shot in fixed steps of 1/60 s. The same numbers are held by `SlingshotPhysicsGameTests`
(`EveryStage_IsClearedByTheBots_OnTheBudget`, `EveryStage_StandsStillWhenPlaced`).
