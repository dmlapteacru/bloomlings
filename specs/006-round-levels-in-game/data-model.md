# Data Model: Round Levels in the Game (spec 006)

Entities, fields, validation rules and states. Wire formats are in `contracts/`. "Reference" means the round engine at
the fingerprints recorded in the level's proof (research R12).

## RoundMaterial (24, fixed; 16 until the owner's amendment of 2026-11-01, which appended the last 8)

| Field | Meaning |
|---|---|
| `code` | one letter of `GPBACDVYOLMRKNSETUFHXWZJ`; the wire id in matrices and pods |
| `name` | Лист, Лепесток, Вода, Янтарь, Жемчуг, Земля, Слива, Солнце, Тыква, Лайм, Мох, Ягода, Румянец, Глубина, Небо, Кора, Мята, Олива, Фуксия, Лаванда, Туман, Снег, Песок, Уголь (localized keys in the client) |
| `family` | sprig, bloom, drop or twig (G sprig, P bloom, B drop, A twig, C drop, D twig, V bloom, Y sprig, O twig, L sprig, M sprig, R bloom, K bloom, N drop, S drop, E twig, T sprig, U sprig, F bloom, H bloom, X drop, W drop, Z twig, J twig) |
| `color` | normal palette hex (`palette.cjs normal`) |
| `accessibleColor` | accessible palette hex |
| `symbol` | the material's symbol name, catalog data only since the symbols mode went on 2026-12-19 (♧ ✿ ◆ ● ◇ ▰ ✦ ☀ ▲ ✚ ♣ ♥ ❀ ▼ ○ ■ ❦ ✕ ★ ☾ ☁ ❄ ⧗ ⬢) |

Rules:
- A pod clears only cells of its own code.
- Accounting is per code.
- Under normal vision every pair has a smallest CIEDE2000 ≥ 10 (FR-047). This is checked on the palette, once.

## RoundPicture

| Field | Meaning |
|---|---|
| `id` | `P####`, unique, never reused |
| `version` | integer ≥ 1; a changed matrix is a new version |
| `title`, `family`, `direction`, `subject`, `source` | theme catalog tags |
| `rows` | matrix, top row first: material codes, `.` empty, `#` stream, `b` bridge site |
| `w`, `h` | ≤ 44 each |
| `approval` | `{status: "approved", decidedAt, by: "owner"}`; only approved pictures transfer |
| `rights` | `own` for SVG drafts and hand matrices; `owner` for a franchise or meme picture the owner took in by his own decision (2026-11-01, `pictures.mjs rights --owner`, e.g. P0425, P0465); other franchise pictures are refused |

Validation:
- the matrix is rectangular;
- codes are known;
- every coloured cell is reachable through non-wall cells;
- a bridge picture (with its level's overlay) has exactly 2 `b` sites, each with exactly one orthogonal neighbour the entry reaches (its anchor: below, above or beside it);
- `source` is not a franchise or meme reference.

## RoundLevel (definition)

| Field | Meaning |
|---|---|
| `number` | the game position (1 …) |
| `definitionVersion` | integer ≥ 1; bumps on any change after first publish |
| `class` | Normal, Hard, Super Hard (calendar of 17 §5) |
| `introduction` | none, hidden, links, bridge, cells (L51/L53, no card), latch (L61/L63), canal (L101/L103), shutters (L121/L123), repair (L201/L203), bud (L251/L253), well (L351/L353), seed (L451/L453); plus `second: true` on the second meeting |
| `picture` | `{id, version}` of an approved RoundPicture |
| `board` | `{w, h, rowsBottomFirst, entries, hero?, overlay?}`: rows with the frame ring and wall, bottom first; `entries` cell indices (one gate, bottom middle); `hero.choices[] = {cell, anchor, label}` for the Sprig bridge; `overlay = {walls: [[x, y]…], sites: [[x, y]…]}` in picture coordinates (x from the left, y from the top): a strip laid over the picture (17 §8 "Где стоит мост", 2026-10-28), its walls `#`, its sites `b`; `channel? = {spring, exits: [{cell, route, rideUs} × 2]}` (the Drop water channel, FR-069: spring and exits empty non-entry cells, each route the drawn channel from the spring to its exit, `rideUs` the ride in whole ms); `shutters? = [{cells, code, count}]` (the wooden shutters, FR-070: sorted cells of a full rectangle of material cells, the material counted, the count ≥ 1); `buds? = [{cells, count}]` (Bloom's closed buds, FR-072, `RoundBud`: sorted cells of a full rectangle of material cells under no shutter or other bud, the count ≥ 1 units of work of any material); `wells? = [{cells, code, count}]` (Drop's wells, FR-073, `RoundWell`: sorted cells of a full rectangle of empty cells taken by nothing else, the one material it takes, the count ≥ 1 deliveries, which that material's pods carry on top of its cells) |
| `capacity` | 5 (the full row; a level with `repair` starts with four places) |
| `pods[]` | `{code, count ≥ 1, mystery?: "depth", group?: "A".."Z…"}` |
| `tray[]` | columns (2–6) of pod indices, top first |
| `seeds?` | Bloom's seeds (17 §8, 2026-12-28, FR-074, `RoundSeed`): `[{parent, child, columns: [a, b]}]`, `parent` a pod of a column, `child` the capsule, a pod that stands in no column of `tray`, `a < b` the columns it may be planted in; index `i` is seed `i` of `seedRipe` and `plant`; absent means none |
| `latches?` | latch + acorn key (17 §8, 2026-11-01): `[{column, depth, key}]`, `depth` the pods of that column before the latch (at least one behind it), `key` an empty non-entry cell `y*w+x` of the rows; index `i` is latch `i` of `latchOpen`; absent means none |
| `repair?` | Twig's repair of the fifth place (17 §8, 2026-12-13, FR-071): `{code, count}`, the material whose work counts and the units that repair the fifth place; absent means none |
| `mechanics` | subset of hidden, links, bridge, cells, latch, canal, shutters, repair, bud, well, seed |
| `exception?` | `{rule, reason, decidedBy, decidedAt}`, e.g. L18: rule "one deciding bridge from the second introduction", reason "owner kept both winning bridges" |
| `engine` | reference fingerprints (rules, timeline, palette, clock) |

Validation (all must hold; reference `rules.cjs validate` plus 17):
- board 7–48 wide, 8–48 high;
- tray is a partition of the pods, a seed's capsule apart;
- exact accounting: cells of each code equal the sum of counts;
- groups are pairs in different columns at equal start depth;
- hidden pods are at most 6, never in a group, never in the first row on an introduction;
- bridge sites are walls with an orthogonal neighbour as anchor (`|cell − anchor| == w`, or `== 1` in the same row; 17 §8 as amended on 2026-10-28);
- latches: each column exists and its depth is `0 ≤ depth < column length`, one latch per depth of a column; each key an empty `.` non-entry cell, all keys different; no key can never be reached (`LatchKeysBlocked`); at most `max(1, columns − 2)` columns blocked at the start;
- channel: the spring and two exits, each an empty `.` non-entry cell of its own, never a latch key; each route from the spring to its exit by orthogonal steps without a repeat; each ride whole ms, 1 ms–10 s; the spring can be reached (`ObjectsBlocked`);
- shutters: each a full rectangle of material cells (sorted, never an entry or a hidden cell, never under another shutter), a material code and a count ≥ 1; every count can be reached without the cells under the shutters still closed (`ObjectsBlocked`);
- buds: each a full rectangle of material cells (sorted, never an entry or a hidden cell, never under a shutter or another bud) and a count ≥ 1; every count can be reached without the cells under the buds and shutters still closed (`ObjectsBlocked`, the flooded colour cells of every material together);
- wells: each a full rectangle of empty cells (sorted, never an entry, a latch's key, a channel cell, a bridge anchor or another well's cell), a known material and a count ≥ 1; every well can be filled (`ObjectsBlocked`: reached with the closed wells as walls, and enough of its material to take); pods = cells + deliveries of each material;
- repair: a material code with cells on the board and a count from 1 to its cells; the count can be reached (`ObjectsBlocked`);
- seeds: each parent a pod of a column, each capsule a pod of none, both single and shown, no pod in two seeds, two different existing columns in order;
- `mechanics` match the pods, hero, hidden cells, latches, channel, shutters, buds, wells, repair and seeds;
- `class` matches the calendar;
- introductions follow 17 §9;
- the board is the picture's board (`boardOf`) with the overlay laid: every strip cell on the picture's edge closes the ring cell outward, each site's anchor is its one neighbour the entry reaches while every site is a wall, sites in reading order;
- the proof exists and passes (below).

## RoundState (runtime, rules only)

| Field | Meaning |
|---|---|
| `board[]` | per cell: open, wall or material index |
| `remaining[]` | per pod: unsent count |
| `columns[][]` | per column: pod list (copy of `tray`; mutable for Return and Shuffle) |
| `heads[]` | per column: index of the top pod |
| `slots[]` | per place: pod index or empty (5, or 6 after Extra Slot; a repair level 4 until the repair) |
| `ages[]` | per pod: commit order |
| `revealed[]` | per pod |
| `bridge` | chosen site or none |
| `status` | Playing, Won, Jammed, Stuck |
| `veiled[]` | per cell: a hidden cell not revealed yet (null without hidden cells) |
| `latched[]` | per latch: closed (null without latches); a pod at or behind its column's first closed latch is no top pod; recomputed from heads and board on restore |
| `channel` | the chosen channel exit or -1 (in the signature on a channel level); the chosen exit is an active entry; `springReached` follows from the board and the choice |
| `shut[]` | per shutter: closed (null without shutters); its cells are no targets; recomputed from the board on restore (open when the material's start cells minus its cells now reach the count) |
| `budClosed[]` | per bud: closed (null without buds; `budsClosed` the closed ones); its cells are no targets; recomputed from the board on restore (open when the colour cells on the start board minus those now, `workDone`, reach the count); `budLeft(i)` the count still shown, `budAt(cell)` |
| `well[]` | per well: deliveries still to come (null without wells), `wellLeft(i)`; while above zero its cells are wall, at zero they open together; part of the signature, clone and snapshot (`RoundSnapshot.Well`), since the board does not tell it |
| `seed[]` | per seed: growing, ripe or planted (null without seeds); `ripeSeed` the first ripe one, whose planting is open; part of the signature, clone and snapshot |
| `front[][]` | per column: the planted capsules (and pods Return put on them) before its head, the top one first (null without seeds); `topOf`, `waiting(c)`, `queueEmpty` count them; `heads`, `columns` and a latch's depth never change by a planting; part of the signature (with `latched` on a level with latches), clone and snapshot |
| `broken` | a repair level whose fifth place is not repaired yet; restored from the saved places (refused when they disagree with the board) |
| `serial` | commit counter |

## RoundTimeline (runtime, rules only)

| Field | Meaning |
|---|---|
| `now` | model time, integer µs |
| `steps` | scheduled events `{type: arrive / clear / return / release / check, at, id? / pod?}`, kept sorted (research R3) |
| `jobs` | couriers `{id, pod, cell, start, arrive, clear, done, route[]}` |
| `reserved[]` | per cell: courier id or none |
| `inFlight[]` | per pod: couriers on the way |
| `departReady[]` | per pod: µs of its next allowed departure |
| `processedCells` | count |

Transitions:
- **commit(tap / bridge / channel / plant / booster, at)**: check legality, apply, reveal tops, dispatch.
- **advance(Δµs)**: process due steps in order; a `clear` frees its cell, then at its time the shutters it opens
  (`shutterOpen`; before them, at a delivery, `wellFill` and at the last one `wellOpen`), the buds (`budOpen`), the repair (`repair`), the cell reveals, latches, the channel's readiness and last the seeds whose parent's work it ended (`seedRipe`); a
  `return` ends its job, a `release` empties the group's slots; dispatch after each moment.
- **Choosing**: once a moment's steps and dispatch are done and a seed is ripe, time stands still with the couriers where they are; `pending` is false until the planting (FR-074).
- **Status** while steps are pending or a planting is open: Playing (shown as working). With no steps: Won, Jammed or Stuck as in research R3.
- **Tail** (Auto) when every column is empty and no bridge is left to choose. It is a flag for presentation only.

Invariants, checked after every transition:
- cells of each material = unsent remaining + outbound reserved;
- flights match the jobs;
- no orphan reservations;
- every live pod is in exactly one place or column;
- no job remains when nothing is pending.

## Booster commands (live time, FR-012)

| Command | Allowed when | Effect |
|---|---|---|
| `extraSlot` | Playing, not used yet | capacity becomes 6 at once; the new slot is last |
| `return(pod)` | the pod is in a slot with remaining > 0 and no courier in flight; for a link, both members satisfy this | the pod goes to the top of its original column with its remaining count; its slot frees; its pending check step is dropped |
| `shuffle` | Playing, a column has 2+ pods | the column pods reorder (seeded); links stay paired at equal depth in different columns; hidden stay hidden; the patient solver must find a win, else no change |
| `bloomBurst(code)` | the code is revealed and still has cells outside closed shutters and buds | every unreserved cell of the code not under a closed shutter or bud clears (then the shutters, buds and repair it reached open, before its cell reveals); the code's pods lose that many remaining (slots by age, then columns from the top); pods at 0 release normally |

Each is recorded with its µs time and replays deterministically. None is used in a proof.

## RoundProof

| Field | Meaning |
|---|---|
| `solution` | `{commands: [{type, pod? / choice?, atUs}], outcome: "Won", endUs}`; the patient replay of the reference: each command when all prior work has settled |
| `randomTest` | `{policy: "17§5 extended: uniform over legal actions + wait before a state event", seedBase, runs (100 / 400), wins, share, wilson95, classOfShare, borderline?, bridge?, exit?}`; `bridge`, on a bridge level from wave L21–L50 on, is the only bridge choice the test's bot may build (17 §5 as amended on 2026-10-30); `exit`, on a Super Hard whose water channel decides (exactly one exit wins), the only channel exit it may choose (17 §5, the owner, 2026-11-05) |
| `checks` | `{opening, forced, hold, greedyLoses, hiddenMatters, bridgeKind, bridgeSingle, pressure}`, as computed by `tools/rounds/measure.mjs` |
| `audit` | `{result: "OK", report: "content/rounds/audit-L####-L####.md", notes[]}` (layer B notes included) |
| `engine` | fingerprints |

## ConformanceFixture

See `contracts/conformance-fixture.md`.
- **Solution windows**: per command, the hash of the canonical events and the state signature hash after it.
- **Random games**: per game, the outcome and the final signature hash.
- **Owner attempts**: commands with µs times, outcome, end time and final signature hash.

## TransferLogEntry (`content/game/rounds/transfers.jsonl`)

`{wave: [from, to], levels: [..], exceptions: [..], contentVersion, engine, exportedAt, validatedAt, apk, ownerConfirmedAt | null, note}`

States: exported → validated → published (APK built) → confirmed (owner checked the sample on the phone).

## Relationships

- RoundLevel 1 → 1 RoundPicture (`picture.id`, `version`).
- RoundLevel 1 → 1 RoundProof → 1 ConformanceFixture.
- A TransferLogEntry covers N RoundLevels and one content version.
