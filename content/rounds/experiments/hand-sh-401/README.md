# Hand level of levels 401–450

The mechanics plan (`content/rounds/runs/L0401-L0450/mechanics.json`) gave L440 to hand building as links + water channel (one exit better)
+ shutters. Five pictures and ten finished runs with the channel gave no level (P1165, P0836, P1217, P1216, P1220, some of them with `--refine`: the
exits differed by at most 7 points instead of 10, or only one won). Then the owner took the channel out of these fifty levels
(2026-12-27, «я перепутал, когда сказал "не надо колодец". я имел ввиду не надо канал.»), so nothing here is built by hand any more.

## The channel's seven places with Drop's well

| Level | Recipe | Picture | Share | Notes |
|---|---|---|---|---|
| L412 | links+well | P0886 | 58 % | `--face 3,0,28,20`: the well had stood on the hippo's face; seed 14 |
| L425 | links+well+hidden | P1127 | 25 % | links+well+cells gave no Hard level; P0853 has room for a well only on the quokka's cheek, so it went to L423 (links+hidden, 51 %) |
| L434 | latch+well+hidden | P1084 | 55 % | first try |
| L440 | links+well+shutters | P0836 | 10 % | `build P0836 --classes "Super Hard" --accents on --seed 6`, 56 s |
| L406, L431, L446 | well, well+hidden, well | P0984, P1223, P1170 | 92, 81, 90 % | the pictures that carried a channel (P0062, P0059, P1166) win at about 100 % with a well, and so do eleven more small ones; a picture with three or more colours hidden at the start is needed, so the owner let three more theme families come a third time («Лучше повторить темы») |
| L429, L443 | hidden, bud+repair | P1105, P1207 | 83, 63 % | moved for those three: L429's boletus P1223 went to L431, and the troll P1207 replaced the artichoke P1150 on L443 (a third vegetable otherwise too near) |

Never build one picture in two processes at once: each writes the whole bank file, and the later one drops the other's level.

## Positions finished after the generator's run

`rounds.mjs run 401 450 --jobs 4` placed 43 of 50. The rest, and the levels that came out too easy, were built by `levels.mjs build`, the
assignment in `plan.json` and `levels.mjs place --pick`. A picture with fewer than three colours hidden at the start wins at about 100 % with
links, a bud, shutters or the repair, whatever the seed (tried on 20 pictures); so the owner had eight new pictures drawn, all with five to
seven hidden colours (P1216–P1223, approved on 2026-12-27).

| Level | Recipe | Picture | Share | Why |
|---|---|---|---|---|
| L401, L411, L426 | links+hidden, links+cells, repair | P1217, P1220, P1218 | 75, 94, 91 % | new pictures; no fitting one before |
| L413, L414 | links+hidden, latch+links+cells | P1219, P1216 | 59, 56 % | the same |
| L409, L419 | links, cells | P1222, P1221 | 82, 79 % | breathers that won at 100 % on small pictures |
| L450 | links+shutters+latch | P0967 | 12.5 % | seed 2: pods without work 1.40 instead of 1.07 (seed 1, 9 %); the family «Одежда» comes a third time |
| L417, L433 | as planned | the same pictures | 57, 60 % | the median of 20 levels had been up to 61.5 %, now every window is within 50–60 % |

**L421, L439 and L441 win at 100 % and stay so on the owner's word of 2026-12-27 («оставь легкими»)** (links, a bud, links on the small pictures P1085, P0007 and P1113; 75–90 % is wanted, and no
level from 101 to 400 is that easy). Free pictures with more hidden colours are left only in theme families that are already there twice or three times. Links that hold
places reach 78–83 % on P1085 and P1113, but a picture of up to 550 cells takes one plain pair at the most (17 §5 «Передышка»).
