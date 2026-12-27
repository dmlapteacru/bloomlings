# Hand level of wave L351–L400

The wave's mechanics plan (`content/rounds/runs/L0351-L0400/mechanics.json`, approved by the owner on 2026-12-27) gives one position to
hand building (17 §13 «Кто строит уровни»): L390.

## L390 Super Hard: links + water channel (one exit better) + shutters

- Picture P1019 «Заводная пробка на пружинах».
- Built with `levels.mjs build P1019 --classes "Super Hard" --recipes links+canal+shutters --pairs "Super Hard:links+canal+shutters"
  --slot "Super Hard" --channel-kind better --accents on --want 1 --minutes 14 --no-intro --candidates 64 --fresh --seed 1` (3 attempts,
  78 s), adopted with `levels.mjs adopt 390 level-L0390.json`.
- Random test 14 % (400 runs) with the better exit; exits: 1 wins at 2 %, 2 at 12 % (both have a saved winning solution). Calm play 12 %,
  pods without work 1.40 (the soft bound of a Super Hard is 2), forced decisions 30 %.
- Tried without a level: P1200 (33 attempts, 15 min), P0981 (29, 15 min), P1019 with seed 2 (4, 10 min): most candidates failed on «the exits
  differ by 10 points» or «both exits must win».

## Positions finished after the generator's run

`rounds.mjs run 351 400 --jobs 4` placed 45 of 50 in 28 minutes. Then, by `levels.mjs build`, the assignment in `plan.json` and
`levels.mjs place --pick`:

| Level | Recipe | Picture | Share | Why |
|---|---|---|---|---|
| L352 | links+hidden | P0912 | 64 % | the assigned small picture (2 colours hidden at the start) gave no level |
| L362 | links+bud | P0898 | 53 % | the same, three pictures |
| L375 | links+latch+hidden | P0987 | 31 % | the same |
| L378 | links+well | P0986 | 56 % | the same |
| L359, L369, L379, L398 | cells, hidden, cells, hidden | P0965, P1149, P0849, P1164 | 86, 85, 90, 81 % | the first ones won at 100 %; breathers are wanted at 75–90 % |
| L365, L366, L367 | as planned | P0863, P1087, P0871 | 34, 88, 51 % | other theme families: the breathers' pictures would have been the third of their family |
| L376 | canal+hidden | P1200 | 89 % | the same, for L390 |
| L373, L384, L394 | as planned | the same pictures | 57, 64, 57 % | another candidate, one «most work now» loses (the quota of §5: 15 of 25) |
| L360 | links+shutters+hidden | P1198 | 9 % | the shutters no longer cover the face |
| L380 | links+bud+cells | P1202 | 6 % | the bud no longer covers an eye; pods without work 2.16 instead of 1.58 |
| L381 | links | P0900 | 79 % | 97 % before |
| L395 | links+well+hidden | P0896 | 30 % | pods without work 1.30 instead of 1.15 |
| L400 | links+well+latch | P0946 | 10 % | pods without work 1.77 instead of 1.30 (the plan's spare recipe was not needed) |

The browser pilot (`sample/`) draws no water channel, shutters, repair, bud or well: such levels are looked at in the game.
