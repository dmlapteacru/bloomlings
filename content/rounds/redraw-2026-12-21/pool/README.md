# The free approved pictures (study of 2026-12-24, nothing in the pool is changed)

The owner's question of 2026-12-24: what about the approved pictures no level uses, were they cleaned when the levels' pictures were? They were
not: 336 of the 586 approved pictures are free, none was redrawn on 2026-12-22 or 23 (`redrawn` in no free picture). Their tones are today's:
a picture stores the material's letter, so the 24-colour palette at least 20 apart (`../pal4.json`) applies to them by itself.

**How they were judged.** Eight blind readers, each picture read twice by different ones, without titles or codes, saying what it shows, a
score 1-5 and keep / touch / redraw. Mixed in as controls, 28 each: level pictures before their redraw (mean 2.6), after it (4.1), and the ones the
levels kept (3.9). The free ones: 3.2. `reads.json` holds every read; a picture's `group` is `redraw` if either reader said so, `keep` if both did, else `touch`.

| | keep | touch | redraw | all |
|---|---:|---:|---:|---:|
| our own | 51 | 79 | 76 | 206 |
| third-party characters and memes (no level without the owner's word on the rights, `pictures.mjs rights`; so far P0465 alone has it) | 47 | 46 | 37 | 130 |

**The redraws (`volume/`, drafts until the owner approves the sheets).** The first sample, nine frontal icons, the owner called "so-so, flat"; the
second was approved as the style («Стиль подходит», 2026-12-24): `volume/vox.py` builds a subject of solids, lights it from the upper left, turns it to
the viewer and lays it out in cells with the palette's tones, then the cells are retouched by hand (`volume/STYLE.md`, `ex/approved.png`). Each picture is
`volume/pics/P####.py` (its script) and `.json` (its rows). All 155 of our own that need it are drawn so (2026-12-25) and wait for the owner's word on the sheets. Nothing is in `content/rounds/pictures/` yet.
