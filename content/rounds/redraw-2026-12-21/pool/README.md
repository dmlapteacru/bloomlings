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

**The sample.** `svg/P####.svg`: nine of the worst redrawn by `../BRIEF.md` in today's palette (two new blind readers: 1.8 before, 4.6 after).
To convert: `../draw.py` with `../pal4.json` as `pal.json` and the free pictures as `all.json` (`set` main, `n` the code's number).
Not approved by the owner yet, not in `content/rounds/pictures/`.
