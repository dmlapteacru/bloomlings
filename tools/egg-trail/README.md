# Egg Trail's pictures (Easter's map page, 2026-12-25)

Every picture of `Decor/eggtrail-*` is made here; nothing is taken from outside. How the tools work: the skill `bloomlings-art`; how such an event is
made: `bloomlings-trail-event`.

| File | What |
|---|---|
| `eggs.py`, `props_eggs.py` | the nine eggs and the golden one: patterns as data, whole and in parts, the top's flight in ten moments, wings, crown |
| `props_nest.py`, `props_things.py`, `props_plants.py`, `props_houses.py`, `props_logo.py` | the nests, the garden things, the plants, the buildings and landings, the title and the balloon |
| `layout.py` | the trail, the ten stops, what stands where: the only place to move a thing |
| `map.py` | paints the ground and lays the things on it: `map.png`, `trail.json`, the four tiles |
| `sheets.py` | packs what moves; writes the kit's `EggTrailSheet.cs` and `EggTrailData.cs` and the pictures' records |

    B=<venv>/bin/python R=tools/artkit/shelf.py                                # Blender as a Python module, see the skill
    TOY_THREADS=2 $B $R tools/egg-trail/props_things.py <props> barrow           # a thing again (all of them: about an hour on two cores)
    python3 $R --repaint tools/egg-trail/props_things.py <props> [barrow]        # painted again without Blender (tools/artkit/gouache.py; the passes lie in <props>/passes)
    python3 tools/egg-trail/map.py <props> --names                               # every prop the map asks for, and which are still to be rendered
    python3 tools/egg-trail/map.py <props> <map> --write                         # a minute; --draft (without --write) while only moving things
    python3 tools/egg-trail/sheets.py <props> <map>                              # ten seconds; always after map.py --write (it records the tiles too)

A mirrored thing on the map (`barrow@m`) is rendered as such, and only when it is named: `$R tools/egg-trail/props_things.py <props> barrow@m`. `map.py` stops at
a picture that is missing or only a draft. The renders are not committed, the sheets and tiles are.
