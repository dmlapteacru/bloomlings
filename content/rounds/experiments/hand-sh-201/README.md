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

## L250 Super Hard: links + water channel (exactly one exit wins) + latch

Open while this README was written: on P0224, P0091, P0877 and P0086, 29–34 of the evaluated candidates of each were
refused by «канал: решает не ровно один выход (single)»; P0882 has no island with two exits and a spring. Further
pictures are being tried (P0391, P0864, P0901, P0910).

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
