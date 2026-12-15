# Design lab of 2026-12-14 (awaiting the owner's choice)

The owner's "experiment": five progress bars, five Store card styles and five popup styles for an offer, a skin, an
avatar and a pack of two. Preview only; nothing here is in the game until the owner picks.

## Round 1 (the owner: "too dry, even our current one came out better")

Preview frames 380–405, `playtest/preview/DesignLab.cs`, `LabRaster.cs`.

- Bars: glass, beads, gold candy, garden, bubble.
- Cards: cream pillow, candy tiers, ribbon header, wooden crate, gold showcase.
- Popups: garden wood, candy blue, sunburst stage, royal velvet, clean medallion.

## Round 2 (shown 2026-12-14, no choice yet)

Preview frames 410–435, `playtest/preview/Lab2Bars.cs`, `Lab2Cards.cs`, `Lab2Popups.cs` with their `*Raster.cs` /
`*Art.cs`. Each track went design → independent critique against the current offer card and Store → refine.

- Bars (410): 1 candy jelly, 2 garden vine, 3 royal treasure, 4 bubbly water, 5 ribbon rosette.
- Cards (411–415): 1 garden offer, 2 wooden crate, 3 jewel box, 4 candy shop, 5 sunny sky.
- Popups (416–435, style × offer / skin / avatar / duo): 1 garden festival, 2 golden lotus vault, 3 flower market,
  4 sky breakout, 5 fairy night.

## Remaking the sheets

```
cd playtest/preview && dotnet build && dotnet run --no-build -- --frames $(seq -s, 410 435) --shape 19.5x9
python3 -I tools/design-lab/round2_sheets.py playtest/preview/out <dst> client/Assets/Bloomlings/UI/Fonts/Resources/LilitaOne-Regular.ttf
```

(`round1_sheets.py` the same for frames 380–405.) The sheets here are JPEG copies of those PNGs.
