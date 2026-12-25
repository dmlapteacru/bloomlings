# The Easter map's draft (2026-12-25, not in the game)

The owner's question of 2026-12-25: "look at Heart Week ... could you design the same for Easter?" These scripts painted the draft shown to
him: a 1080 x 9600 meadow with a sand trail through Heart Week's ten landings, two brooks with footbridges, an egg in a nest on each landing
(nine patterns and the golden one), the "Egg Trail" logo and the egg balloon. Only the repo's own pictures and noise go in: Heart Week's map
(cottages, mill, trees, arches, landings cut off their sky by `cut.py`), the two Easter scenes of `content/events/easter/scenes/`.

    mkdir -p out/cut && export EGG_OUT=$PWD/out
    python3 tools/egg-trail/draft/cut.py && python3 tools/egg-trail/draft/map.py && python3 tools/egg-trail/draft/place.py && python3 tools/egg-trail/draft/sprites.py

`map.png` is the map, `pack/Assets/decor/` the page's pictures under Heart Week's names, so the preview shows them on its page with
`--packed-assets <out>/pack --frames 470,473,474` (the map cut into four 2400 px tiles `heartweek-map-1..4.jpg` first). Waits for the owner's word.

The film (the owner's "I'd like a video", 2026-12-25): `film_art.py` (after the four above) makes the eggs in parts (whole, the two halves cut
along a crack, the nest in two layers), the golden one with its wings and crown, the hare's prints with their places along the trail
(`geo.json`), the calmer logo and the map's tiles; `playtest/preview/EggTrailDraft.cs` draws the page in motion over them:

    python3 tools/egg-trail/draft/film_art.py
    dotnet run -c Release --project playtest/preview -- --egg-trail-film $EGG_OUT <film dir> [part/parts | =seconds]

(31 s at 30 frames a second, 720 x 1560, about 45 s in four parts side by side.) Preview only: nothing of it is in the game.
