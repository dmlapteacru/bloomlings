---
name: "bloomlings-round-wave"
description: "Run a whole wave of Bloomlings round levels (usually 50, e.g. L21–L70): plan the positions and the picture order, get pictures made and approved, build and place levels by script, audit them against rules 17, build the owner's sample pilot, and after the owner plays it review the results and log the notes. Use when the owner asks for a wave, the next levels, 'levels N–M', or sends pilot results of a wave sample."
argument-hint: "The wave range (e.g. 'L21–L70'), or a results JSON of a wave sample to review"
user-invocable: true
disable-model-invocation: false
---

# Round wave

The process of 17 §13 «Волна и контроль качества», after the owner's decisions of 2026-10-27
([`product/plans/round-generation-flow-proposal-2026-10-27.md`](../../../product/plans/round-generation-flow-proposal-2026-10-27.md)).

The wave is run by scripts. Your part:
- the picture themes and drawings;
- reading the summaries;
- fixing what fails;
- turning the owner's notes into rules.

Do not re-do by hand what a script does: no manual tables of levels, no ad-hoc analysis when `rounds.mjs` already
reports it.
The exception are the hand-built positions (17 §13 «Кто строит уровни», the owner, 2026-10-30): every Super Hard, every
bridge level and a Hard the generator does not manage are yours to build, step 5 below.

Before anything, read:
- the owner's notes log [`content/rounds/owner-notes.md`](../../../content/rounds/owner-notes.md);
- the quality bounds `content/rounds/quality.json`.

## Steps

1. **Mechanics breakdown first, then the plan** (17 §13 step 1, the owner's amendment of 2026-10-28).
   - Before any picture, draft the wave's mechanics breakdown for the owner: per level the lead mechanic, the additional
     ones and their doses by §7 (the lead its range, one additional its minimum, three types the lead in its lower half),
     the bridge's crossing side (`up`, `left`, `right`, `two` = two sites crossing different ways or on different
     strips), where the strip comes from (`new`: a bridge scene, below, or a picture with the strip drawn in; `overlay`:
     a straight wall the generator lays over an approved picture) and the bridge kind (`single`: exactly one bridge
     wins, three quarters of the wave's bridge levels; `better`: both win, one 10+ points better by the random test,
     the rest; the owner, 2026-10-28), and the share of each open mechanic in the wave. Every open mechanic is
     used and combined (§7, §9, §11); a Normal without mechanics at most about one in three. Example:
     `product/plans/wave-L21-L50-mechanics-plan-2026-10-28.md`.
   - When the owner approves it, save the machine copy `content/rounds/runs/L####-L####/mechanics.json`
     (`format: bloomlings-wave-mechanics-1`, `approved`, `approvedBy: owner`, `levels: [{level, cls, lead, add, recipe,
     bridgeSide?, strip?, bridgeKind?}]`, recipe lead first). Placement holds it: a planned position takes only its
     recipe and, for a bridge, its crossing side and bridge kind.
   - Run `node tools/rounds/rounds.mjs plan <from> <to>`. It writes `content/rounds/runs/L####-L####/plan.md`: the
     breakdown with shares, the positions, the supply (how many free pool pictures take the wall of each overlay
     position) and the picture order for what the plan needs: **the contour pictures** for the bridge positions (side, kind,
     class, recipe; drawn by hand since 2026-11-01, 17 §8 «Только контур, без разреза»), the bridge scenes
     for the new-strip positions, pool pictures for the rest.
   - Pictures the owner pins to the wave (`mechanics.json` `pin`): the plan reserves each for a fitting position (its
     «Закреплённые картинки» table, `plan.json` `pins`), `run` builds candidates for them and `place` uses them there; a
     third-party universe or meme picture needs the owner's rights first (`pictures.mjs rights <ids> --owner "<words>"`).
     The wave spreads over the picture packs (17 §11, 2026-11-01: `place` never puts two neighbouring levels on one pack
     while another candidate fits). Latch positions need pictures with an empty area closed in by work for the acorn key.
   - **Picture-first** (the owner's principle 17, 17 §2, 2026-11-01/02): with a mechanics plan, `plan` also gives each open
     position without a bridge ONE picture from the free pool (the table «Картинки волны», `plan.json` `assign`): the size
     mix per 50 (30 × 800–1200, 10 × 700–900, 5 × 400–700, 5 × 1200–1500), the bands spread evenly (never three of one in a
     row), pins on their positions, breathers (`breather: true` in `mechanics.json`, 17 §5 «Передышка») on the small
     pictures, Hard and Super Hard on pictures with more colours hidden at the start, a two-type recipe only on a picture
     with 16+ pods (a small picture only on a light recipe: it becomes a breather), neighbours from different packs, a
     theme family and a motif at most twice in the wave and never within 10 levels of another appearance (17 §11 as
     amended on 2026-11-02), at most two pictures of 10+ colours in any 20 levels counted without accent colours (§2);
     `relaxed` marks a soft rule given up (pack, band) because no picture was left (tell the owner). The assignment is
     kept between runs while its picture is free and keeps those rules (`--reassign` draws anew). After a rule change
     on a wave already built, `run … --rebuild auto` takes back only what the rules no longer accept (repeats on another
     picture, breathers out of 75–90 %, regular Normals that keep a 20-level median out of 50–60 % or «по цветам» short)
     and builds it again (`runs/<wave>/rebuild.json`; tools/rounds/README.md «The rebuild of a built wave»). Show the owner the table with the mechanics breakdown. Bridge positions stay by hand
     (step 5) and are listed.
   - Tell the owner which positions the engine cannot fill yet (an introduction of an unsupported mechanic, 17 §14).
     They stay open and the rest of the wave runs; never fake one mechanic with another.
2. **Split pictures** (17 §8 «Одна цельная картинка», the owner, 2026-10-29; the plan's `strip: gap`). **Retired on 2026-11-01** (the owner: «У нас плохо получается когда они идут вразрез… Вокруг объекта получалось лучше»; 17 §8 «Только контур, без разреза»): every bridge level is a contour picture drawn for it (the subject outlined from its own meaning, two sites on the contour, scripts like `content/rounds/experiments/contour-bridges-51/`), and its queue is searched by hand; the split below is kept only for the record.  For each split the
   plan lists, run its command in the background in chunks (`--minutes 35`, at most two processes; rerun the same command
   to resume: the evidence `<out>.json` keeps every split tried), e.g.
   `node tools/rounds/bridge-scene.mjs make --mode split --from P0074 --side up --kind better --cls Normal --recipe bridge+hidden --level 23 --out content/rounds/pictures/src/split-L0023.mjs`.
   When a source cannot work, the next free picture of the same family that fits the stage (`--from P1,P2`). Then
   `pictures.mjs render` each module, `check --status draft`, the sheet, the owner's decision; never approve. For the
   owner to play them before approval: `bridge-scene.mjs preview <modules…> --out content/work/<folder>` and the pilot's
   `--preview`.
   **Bridge scenes** (superseded by split pictures on 2026-10-29; 17 §8, the owner, 2026-10-28: "взять картинку поменьше и вокруг неё строить мосты и стены … чтобы
   был только один выигрышный мост"). For each scene the plan lists, run its command (one process per scene, in the
   background, `--minutes 30`; several scenes of one side and kind: `--count n`), e.g.
   `node tools/rounds/bridge-scene.mjs make --side left --kind single --cls Normal --recipe bridge+links --level 26 --free --out content/rounds/pictures/src/scenes-NNNN.mjs`.
   It composes scenes from smaller free pool pictures (the picture on the far side behind a wall, a strip behind each
   site, beds and a meadow on the near bank) and keeps the first that passes the builder's checks with the planned kind;
   the evidence is `<out>.json`. Look at them (`pictures.mjs verify <module> --out <png>`), then put them through the
   pictures skill's sheet like any draft: `pictures.mjs render`, `check`, sheet, the owner's decision. Never approve.
   A scene that is not found within the budget: try other pictures (`--pictures`), more minutes, or report the position.
3. **Pictures**, only if the plan orders any. Skill `bloomlings-round-pictures` with the plan's order: counts by stage
   and size, strong pictures, strip pictures by crossing side, motifs to avoid, families to prefer.
   - The mass is SVG drafts plus `svg2cells.mjs`.
   - Special pictures are hand matrices.
   - Everything passes `screen.mjs`, then goes on a numbered contact sheet.
   - The owner approves every picture. Wait for the decision, never approve on the owner's behalf.
4. **Build and place.** Run `node tools/rounds/rounds.mjs run <from> <to> --jobs 3` in the background.
   - It is resumable: run it again after an interruption.
   - It does, in order:
     - a dry placement;
     - picture-first: each open assigned position builds exactly its picture × class × recipe with the generator
       (`tools/rounds/tune.mjs`: the model's blend, ≤ 5 quick tests, links under the forced limit, hidden pods / cells
       after the class; README «The generator (2026-11-02)»); a picture with no level in the zone is swapped for one of
       the same size band (at most twice); the time per position goes to `runs/<wave>/timing.json` and the summary;
       `--limit N` builds only the first N positions, `--minutes M` sets the budget per position;
     - (`--sweep`, the old path:) candidates for open positions only (under the mechanics plan only each position's planned recipe: on the
       generator's wall of the planned side for an overlay position, on an approved scene or strip picture of that side
       for a new-strip one; a scene's record carries the winning site, and the builder keeps its gate deep);
     - missing checks;
     - placement;
     - which bridge sites each bridge level shows from its start (`rounds.mjs bridges <from> <to>`, 17 §8 as amended
       on 2026-10-31: Normal both, Hard alternating both / none in calendar order, Super Hard none but a proven losing
       bridge as a lure; run it again after placing a hand-built bridge level);
     - `audit.mjs`;
     - `summary.md`;
     - the sample pilot in `content/rounds/runs/L####-L####/sample/`.
   - Exit code 1 means a position stayed open or a mandatory rule failed. For an open position, re-plan and order
     pictures (back to step 1). For a failed rule, read `audit.md`, fix the cause in the tools or rules, rerun.
   - Look at `python3 tools/rounds/boards.py <out.png> <from>-<to>`: every level with a well, a bud or shutters. The builder does not
     know where a face is; where one covers the hero's eyes or mouth, build that picture again with `levels.mjs build … --fresh --seed 2
     --face x0,y0,x1,y1` (the face's cells of the picture, y from the top) and place the new candidate (`unplace`, `place --pick`).
   - Commit `content/rounds/` (levels, bank, needs, runs) periodically; the bank changes during builds.
5. **Hand-built positions** (17 §13 «Кто строит уровни»). Every Super Hard, every bridge level, and a Hard that step 4
   left open. Work them one at a time, in the scratchpad first:
   - Pick or order a picture that can carry the task (for a bridge: one whole picture, a full-width strip, near-bank beds
     before each site, pockets behind it closed at the picture's edges; `content/rounds/experiments/garden-bridge/`).
   - Write a small search for the queue: the skeleton that makes the task (for a single deciding bridge: the right bed's
     pods first, the far pocket's colour of the wrong bridge early, the other pocket's colour last), the rest searched;
     the doses of 17 §7 (a bridge recipe's links take the lead range).
   - Screen on what fails most (the class with the deciding bridge, forced decisions, "opening + colours"), read why a
     candidate fails and change the structure, not only the seed.
   - Check the chosen one with `levels.mjs evaluate` (the experiment's `full.mjs`), build a one-level pilot with
     `--preview` and look at it.
   - Commit the scripts, the level, its preview and a README to `content/rounds/experiments/<name>/`. The owner plays
     every Super Hard.
6. **Hand over.** Send the owner:
   - `summary.md`, the sample pilot (`index.html` and its ZIP) and `audit.md`;
   - which levels are in the sample and why: every Super Hard, 2 Hard, every introduction, 2 random regular Normals,
     2 outliers closest to a metric's bound.
7. **Review** when the owner sends results.
   - Run `node tools/rounds/rounds.mjs review <results.json>`. It writes
     `content/rounds/reports/<pilot>-review-<date>.md` and a compact copy under `product/playtests/`.
   - For each mismatch, find the metric that missed it and propose a new bound in `content/rounds/quality.json`.
     Mismatches are a Hard or Super Hard rated easy, a regular Normal rated boring, or a note about forcing, waiting or
     "did not think".
   - Changing a bound is the owner's call when it changes what passes. Then rerun `audit.mjs` and the placement
     preference by running `rounds.mjs run` again (no rebuild needed).
   - Copy the owner's notes into the log `content/rounds/owner-notes.md` with what each one leads to.
   - A layer B bound becomes `"mode": "hard"` after two samples in a row confirm it.
   - When the owner confirms the wave, move it into the game with the skill `bloomlings-round-transfer` (it starts
     with `rounds.mjs confirm`).
8. **Drift.** Every 100 levels, compare the summaries of the waves: class shares, Normal median, doses and recipes,
   sizes, families and motifs, durations, open positions. Report any sharp shift to the owner before the next wave.

## Quality, in short (17 §13)

- **A — mandatory**, by `audit.mjs`: every rule of 17. A НЕТ removes the level.
- **B — interest**, by `quality.json`: pods without work. Bounds: regular Normal ≥ 0.9, Hard ≥ 1.5, Super Hard ≥ 2.0,
  introductions free. Soft until two samples confirm.
- **C — the owner's sample**, about 10 per wave.

## Do not

- Do not widen boards, pile on mechanics or weaken a check to fill a number (17 §13). An open position goes back to the
  picture order.
- Do not install round levels into the production catalog or the Unity client. The wave ends at the pilot and the
  committed content.
- Do not spend tokens re-deriving what the scripts print.
