# The free approved pictures (study of 2026-12-24, 155 of them redrawn, in the pool since 2026-12-25)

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
`volume/pics/P####.py` (its script) and `.json` (its rows). All 155 of our own that need it are drawn so.

**In the pool.** The owner accepted the sheets 1-6 on 2026-12-25 («Принимаю. И героев тоже»). `apply.py` put the 155 into `content/rounds/pictures/` (the same
codes and titles, version + 1, `redrawn` 2026-12-25, the old rows in the history; the banks of levels built on the old rows emptied), at most nine colours each
(`volume/nine.json`). What a new picture shows is the first line of its script; `subject` keeps the idea it was ordered with. No level uses any of them yet; for a
Hard or Super Hard level P0372 and P0243 are weak (too many colours open at the start).

**The heroes (`heroes.json`).** Instead of the 130 pictures of others' characters (129 of them removed on 2026-12-25 on the owner's word, `pictures.mjs remove`; P0465 has his word on the rights and stays): heroes of old tales, ordinary animals and characters of our own, each
with a look that is not a film's or a cartoon's. All 30 (`volume/pics/H01`-`H30`) were
accepted on the sheets of 2026-12-25 and are P1186-P1215.

Free since then: 237 approved pictures: 35 under 700 cells, 45 of 700-900, 125 of 900-1200, 32 larger.
