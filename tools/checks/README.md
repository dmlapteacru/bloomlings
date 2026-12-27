# All local checks in one run

```bash
node tools/checks/run.mjs
```

Builds once in Release, spreads every test suite, the playtest check and the preview's screens over the computer's cores
and compares what fails with `known-failures.json`. Exit code 0 means nothing new fails. Logs: `core/artifacts/checks/`.

| Option | What it does |
|---|---|
| `--changed <ref>` | only the groups the changes since `<ref>` (committed or not) can reach, by the table in `rules.mjs` |
| `--only a,b` | the named groups; `--list` names them |
| `--jobs N` | at most N cores (all by default) |
| `--fresh` | replays also the levels that these very rules replayed before on this computer |
| `--write-preview` | writes the preview's known failures again, after a person looked at them |

Groups: `replays` (every round level's solution, random games and owner attempts against the reference), `pipeline`, `core`
(with the solver), `content`, `generator`, `client`, `js` (the round tools, Cloud Code, this folder), `check`
(`playtest/check`), `preview` (every screen on three phone shapes, drawn and checked, no PNG written).

- **Before a push**: `--changed origin/<the branch you started from>`. A file the table does not name reaches every group,
  so a new folder is never left unchecked by mistake.
- **Before a transfer, a merge of rules or levels, and an APK**: everything, without options.
- On four cores: everything 14:59 with 400 levels to replay and 10:17 with them replayed before (2026-12-27), a change of a screen (`content`, `client`, `check`, `preview`) 7:17.
- The three slow kinds of work are split, not thinned: no test, level, game or screen is left out.
- A level is replayed once (2026-12-27, `RoundReplayMemory`): `rounds validate`, `rounds publish` and `replays` remember in
  `core/artifacts/replayed-rounds.txt` what they replayed without a difference, under a hash of the level's files, the built
  rules and the runtime, and replay only what is new to that list. A change of the rules or of the replay replays every level,
  a new wave its fifty; a fresh clone starts with none. The `replays` line says how many were unchanged.
- `known-failures.json` holds the failures that were there before (`specs/006-round-levels-in-game/checklists/baseline.md`
  tells their story). A test that passes again is reported so its line can go; a screen's line carries how often it comes, so
  a known screen does not hide another small button. Never add a line to get a change through.

## Writing a new test

The owner's word of 2026-12-27: «Запомни, что когда ты пишешь тесты, надо сразу исследовать нет ли таких тестов или нельзя ли их
сразу оптимизировать, чтоб не возвращаться к тестам которые ранятся по 30 минут». So, before the commit that brings the test:

1. **Look first.** Search the test folders for the class, event or rule it is about. One that checks it already: extend it (a line,
   a case) or write none. One that a stricter test now covers whole: say so and take it out in the same change.
2. **One level, not all.** A rule is tested on a small level made for it (`well.test.mjs`, the `RoundRules` tests), once in the
   reference and once in C#; that all levels obey it is seen by the passes below.
3. **A check of every level joins a pass that is there**; every wave makes a pass longer by 50 levels. Today's:

   | Pass | Sees | Time on 400 levels (2026-12-27) |
   |---|---|---|
   | `RoundConformanceTests.TheLevel_ReplaysAsTheReference` (`replays`) | solution, random games, owner attempts | 1350 s of processor time, once |
   | `RoundGameplayTests.EveryPublishedRoundLevel_…` (`client-heavy`) | the Unity core's events, sounds, win | 75 s |
   | `RoundContentClientTests.EveryRoundLevel_…` (`client`) | the client's flow, progress, what follows the last level | 15 s |
   | `playtest/check`, `RoundAnimatorChecks.Run` (`check`) | the animator ends on the rules' state | part of 4:01 |

4. **Cheap by construction.** Read content once for the class, not in each test; no picture larger than the check needs; no waiting on
   a real clock; a random sample with a fixed seed only where the full set is seen elsewhere.
5. **Measure it** alone (`dotnet test … -c Release --filter <name>`; each test's time is in `core/artifacts/checks/*.trx`). Over about
   a second: make it faster or tell why it must be so in its comment. Speed never comes from checking less than was meant.

The parts still run by themselves as before (`dotnet test`, `dotnet run --project playtest/check`); add `-c Release`, it is
two to three times faster. One screen while drawing it: `dotnet run -c Release --project playtest/preview -- --frames 751
--quick --shape 19.5x9` (without the loading checks after the frames; the run above makes them).
