# Hand level of wave L251–L300

The wave's mechanics plan (`content/rounds/runs/L0251-L0300/mechanics.json`, approved by the owner on 2026-12-25) gives one position to
hand building (17 §13 «Кто строит уровни»): L290.

## L290 Super Hard: links + water channel (one exit better) + shutters

- Picture P1141 «Королевская печать с рубином» (redrawn on 2026-12-25, 9 colours, 8 hidden at the start).
- Built with `levels.mjs build P1141 --classes "Super Hard" --recipes links+canal+shutters --pairs "Super Hard:links+canal+shutters"
  --channel-kind better --accents on --want 1 --minutes 45 --fresh --seed 2` (5 attempts, 159 s), adopted with
  `levels.mjs adopt 290 level-L0290.json`.
- Random test 9 % (400 runs) with the better exit; exits: 1 wins at 12 %, 2 wins at 2 % (10 points apart, the least §8 «better» takes).

## Positions finished after the generator's run

| Level | Recipe | Picture | Share | Why |
|---|---|---|---|---|
| L267 | links+cells | P0070 «Сапог с цветком» | see `summary.md` | three smaller pictures gave no level |
| L272 | latch+links+cells | P0908 «Тостер для осенних листьев» (1217 cells, band relaxed) | 62 % | the 700–900 band gave none |
| L291 | bud+hidden | P0375, `--pick` P0375-Nbud+hidden-g1224-a-1 | 83 % | 73 % before; the first Normal after a Super Hard is wanted at 75–95 % |
| L293 | links+hidden | P0872, `--pick` P0872-Nlinks+hidden-g1224-a-13 | 54 % | the Normal median of L279–L298 and the «по цветам» quota (12 of 25) |

The browser pilot (`sample/`) draws no water channel, shutters, repair or bud: such levels are looked at in the game.
