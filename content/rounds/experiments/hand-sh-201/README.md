# Hand levels of wave L201–L250

The wave's mechanics plan (`content/rounds/runs/L0201-L0250/mechanics.json`, approved by the owner on 2026-12-13)
gives two positions to hand building (17 §13 «Кто строит уровни»): L240 and L250.

## L240 Super Hard: links + water channel (one exit better) + shutters

- Picture P0887 «Перец-калейдоскоп» (1258 cells, 9 colours + accents, 33 pods, 4 colours hidden at the start).
- Built with `levels.mjs build P0887 --classes "Super Hard" --recipes links+canal+shutters --pairs
  "Super Hard:links+canal+shutters" --channel-kind better --accents on --want 1 --minutes 50 --fresh --seed 2`
  (38 attempts, 29 min), adopted with `levels.mjs adopt 240 level-L0240.json`.
- Random test 11 % with the better exit; exits: 1 wins at 13 %, 2 wins at 2 % (11 points apart, §8 «better»).
- Tried first: P0208 «Колобок на пеньке» (64 attempts, 39 min): one exit lost on 35 of 62 evaluated candidates.

## L250 Super Hard: links + water channel (one exit better) + latch

Planned with a deciding exit (`channelKind: single`). Eight pictures gave none: on P0224, P0091, P0877, P0086, P0391,
P0901 and P0910 almost every evaluated candidate was refused by «канал: решает не ровно один выход (single)»; P0864
stopped early; P0882 has no island with two exits and a spring. The owner, 2026-12-14: «Вопрос 1 - 1» — the same recipe
with one exit better, as L240 (`mechanics.json` L250 `channelKind: better`).

- Picture P0224 «Гадкий утёнок» (1216 cells, 30 pods, 5 colours hidden at the start), the plan's first choice.
- Built with `levels.mjs build P0224 --classes "Super Hard" --recipes links+canal+latch --pairs
  "Super Hard:links+canal+latch" --channel-kind better --accents on --want 1 --minutes 45 --fresh --seed 4` (10 attempts,
  5 min), adopted with `levels.mjs adopt 250 level-L0250.json`.
- Random test 18 % with the better exit; exits: 1 solvable at 0 %, 2 wins at 18 % (18 points apart); 14 linked pods,
  3 latches; «больше работы сейчас» loses.
- Before it, with one exit better: P0224 (seed 3), P0086, P0091, P0877 (a level, but «Мебель и уютные уголки» would be
  a third time in the wave), P0391, P0901, P0910, P0864, P0840, P0836, P0351, P0884: none. Most refusals: the exits
  10 points apart or less (102) and only one exit winning (72), out of 262 evaluated candidates.

## Positions the generator left open, filled on hand-picked pictures

The generator's picture-first assignment and its swaps of the same size band (700–900) found no picture that reached
the regular Normal zone: they stayed above it even with the reverse order (t = 1). The repair rarely changes the share
(the fifth place is repaired by 60 % W: L232 64 % with the repair, 66 % with five places, 13 % with four), so a repair
recipe leans on the queue alone. Pictures of 1000–1300 cells with more colours hidden at the start reached the zone; the
size-band rule of the plan is relaxed for them (`plan.json` `relaxed: ["band"]`, `handPicked`):

| Level | Recipe | Picture | Share |
|---|---|---|---|
| L208 | repair+cells | P0857 «Шестерёнка с клевером» | 64 % |
| L212 | latch+links+hidden | P0913 «Киви с застёжкой чемодана» | 61 % |
| L218 | shutters+links | P0846 «Грузчик желудей» | 57 % |
| L220 Super Hard | links+latch+hidden | P0218 «Золушка и тыква-карета» | 12 % |
| L238 | repair+links | P0926 «Плотина из кубиков сахара» | 59 % |
| L248 | repair+latch | P0859 «Груша-тележка с урожаем» | 56 % (P0949 made «Овощи и урожай» three times) |

L225 Hard (repair+latch+cells) took P0938 «Сердце с тайным лабиринтом» (24 %) from the generator's run.
