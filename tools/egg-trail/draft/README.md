# The Easter map's draft (2026-12-25, not in the game)

The owner's question of 2026-12-25: "look at Heart Week ... could you design the same for Easter?" These scripts painted the draft shown to
him: a 1080 x 9600 meadow with a sand trail through Heart Week's ten landings, two brooks with footbridges, an egg in a nest on each landing
(nine patterns and the golden one), the "Egg Trail" logo and the egg balloon. Only the repo's own pictures and noise go in: Heart Week's map
(cottages, mill, trees, arches, landings cut off their sky by `cut.py`), the two Easter scenes of `content/events/easter/scenes/`.

    mkdir -p out/cut && export EGG_OUT=$PWD/out
    python3 tools/egg-trail/draft/cut.py && python3 tools/egg-trail/draft/map.py && python3 tools/egg-trail/draft/place.py && python3 tools/egg-trail/draft/sprites.py

`map.png` is the map, `pack/Assets/decor/` the page's pictures under Heart Week's names, so the preview shows them on its page with
`--packed-assets <out>/pack --frames 470,473,474` (the map cut into four 2400 px tiles `heartweek-map-1..4.jpg` first). Waits for the owner's word.
