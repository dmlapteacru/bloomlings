# Earth Day: the owner's originals

Source data for `tools/earth-day/prepare_earthday.py` (never APK assets). Everything here is the project owner's, as he sent it on
2026-12-20: his `Bloomlings_EarthDay_Pond_v5.zip` ("Bloomlings · День Земли · Пруд с лотосом", the Earth Day makeover event: a
park restored in 19 steps), his Kling video of the finale and the shovel picture he pasted for the event's currency.

| File | What |
|---|---|
| `README_RU.md` | His notes: what the pack holds, the Unity assembly (scene rules: `step <= progress < until`, boxes from the top left including the transparent margin, z order, pivots, flip, groups) and the animations (the 12 cleanup taps, the fence's boards one after another, the pond filling, the flowers growing, the sketch on the first entry and under the magnifier, the chests, the finale). |
| `Film_RU.md` | His finale's script (12 s: Sprig enters, cups water from the pond, lets the last drop fall on the sprout, the butterfly lands on his hair, he waves) and the Kling prompt. |
| `scene.json` | The scene, version 5: 887 × 1774 from the top left, the 19 steps (title, cost key, duration), 85 layers (id, file, group, step, until, x, y, w, h, flip, z, pivot px / py, delay in ms), the 12 cleanup ids, the four chests (steps 5, 10, 15, 19) and the event's extra pictures (`ui`). |
| `EarthDayPark.cs.txt` | His Unity reference component (`EarthDayPark.cs` in the zip), kept as text so no build compiles it. |
| `Art/` | 37 PNG: the three full-scene parks (`park_start` the littered morning, `park_day`, `park_sunset`; opaque 887 × 1774), 25 sprites with a 3 px transparent margin (the pond dry and wet, the fence, boards and rails, the lamp, the lights, the birdhouse, the bench, the tree's crown, the bushes, flowers, lily pads, lotus bud and flower, the sign, the planter, the butterflies, and the litter: leaves, a bottle, a can, a cup, paper) and 9 soft shadow textures (`shadow_*.png`). `Art/can.png` is the crumpled can to clear. |
| `Extras/` | `sketch.png` (the pencil sketch of the goal, 887 × 1774, shown under the magnifier), `bubble.png` (the planet in leaves: Home's bubble), `zoom.png` (the magnifier), the four chests closed and open (`sprout`, `tulip`, `butterfly`, `earth`), `currency.png` (a sprout in a pot: his currency, not used, the owner chose shovels) and `can.png` (a watering can icon: a prop of the film, not used in the game). |
| `Start.png`, `Final.png`, `Steps.png`, `Sprites.png`, `Before_After.png` | His renders from the game's layers: the start, the finished park, the steps, the sprites one by one, before and after. References to check against, never game layers. |
| `EarthDay_Kling_9x16.png` | The finished park he gave Kling as the locked environment of the finale. |
| `finale.mp4` | His Kling finale (1080 × 1916, 24 frames a second, 289 frames, 12 s, with its sound): Sprig in the finished park. |
| `owner-shovel.png` | The shovel he pasted the same day (a steel trowel on a green handle with a flower): the event's currency. His WebP saved as PNG, the pixels unchanged. |

The zip's `Preview.html` is not kept: it embeds the same pictures. The owner's water add-on of the same day
(`PondFlow.shader`, `PondFlow.cs`, `README_RU.md`) is kept in `tools/water-flow/source/`.
