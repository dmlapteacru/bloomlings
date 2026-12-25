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
| `--write-preview` | writes the preview's known failures again, after a person looked at them |

Groups: `replays` (every round level's solution, random games and owner attempts against the reference), `pipeline`, `core`
(with the solver), `content`, `generator`, `client`, `js` (the round tools, Cloud Code, this folder), `check`
(`playtest/check`), `preview` (every screen on three phone shapes, drawn and checked, no PNG written).

- **Before a push**: `--changed origin/<the branch you started from>`. A file the table does not name reaches every group,
  so a new folder is never left unchecked by mistake.
- **Before a transfer, a merge of rules or levels, and an APK**: everything, without options.
- On four cores (2026-12-25): everything 13:39, a change of a screen (`content`, `client`, `check`, `preview`) 7:17.
- The three slow kinds of work are split, not thinned: no test, level, game or screen is left out.
- `known-failures.json` holds the failures that were there before (`specs/006-round-levels-in-game/checklists/baseline.md`
  tells their story). A test that passes again is reported so its line can go; a screen's line carries how often it comes, so
  a known screen does not hide another small button. Never add a line to get a change through.

The parts still run by themselves as before (`dotnet test`, `dotnet run --project playtest/check`); add `-c Release`, it is
two to three times faster. One screen while drawing it: `dotnet run -c Release --project playtest/preview -- --frames 751
--quick --shape 19.5x9` (without the loading checks after the frames; the run above makes them).
