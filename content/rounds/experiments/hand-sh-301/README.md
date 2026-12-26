# Hand level of wave L301–L350

The wave's mechanics plan (`content/rounds/runs/L0301-L0350/mechanics.json`, approved by the owner on 2026-12-26) gives one position to
hand building (17 §13 «Кто строит уровни»): L340.

## L340 Super Hard: links + water channel (one exit better) + shutters

- Picture P0952 «Песчаный замок в ведре-арбузе» (1090 cells of work, 10 colours with the accent, 6 hidden at the start).
- Built with `levels.mjs build P0952 --classes "Super Hard" --recipes links+canal+shutters --pairs "Super Hard:links+canal+shutters"
  --channel-kind better --accents on --want 1 --minutes 12 --no-intro --fresh --seed 2` (18 attempts, 628 s), adopted with
  `levels.mjs adopt 340 level-L0340.json`.
- Random test 11 % (400 runs) with the better exit; exits: 1 wins at 17 %, 2 at 0 % (both have a saved winning solution, so the choice is
  winnable but a wrong one nearly always costs the game). Calm play 21 %, pods without work 2.01, forced decisions 21 %.
- Tried without a level: P0946 (52 attempts, 20 min), P0910 (29), P0917 (24): most candidates failed on «both exits must win». P0853
  «Квокка с рюкзаком-персиком» gave one too (11 %, exits 7 % and 20 %, pods without work 1.51), kept in the bank: its theme family was
  already twice in the wave.

## Positions finished after the generator's run

`rounds.mjs run 301 350 --jobs 4` placed 46 of 50 in 32 minutes. Then, by `levels.mjs build`, the assignment in `plan.json` and
`levels.mjs place --pick`:

| Level | Recipe | Picture | Share | Why |
|---|---|---|---|---|
| L304 | links+hidden | P1173 | 60 % | loses to «most work now» (the quota of §5) |
| L307 | latch+links+hidden | P0971 | 56 % | the first three pictures (no colours hidden at the start) gave no level |
| L308 | bud+repair | P1151 | 51 % | the same |
| L343 | links+cells | P0964 | 54 % | the same; P0852 «Тканый мост между катушками» was left out: the owner wants no bridges |
| L309, L319, L329, L339 | cells, hidden, bud, cells | P1106, P1131, P0940, P1148 | 78, 86, 87, 86 % | the first ones won at 100 %; breathers are wanted at 75–90 % |
| L302, L312, L313, L323, L328 | as planned | the same pictures | 57, 51, 51, 59, 60 % | another candidate: the Normal median of every 20 levels at 60 % or less, «most work now» loses 14 of 26 |
| L350 | links+repair+shutters | P0948 | 7 % | pods without work 2.06 instead of 1.01 |

The browser pilot (`sample/`) draws no water channel, shutters, repair or bud: such levels are looked at in the game.
