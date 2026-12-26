# Baseline before spec 006 code (T001)

Date: 2026-10-27. SDK: .NET 10.0.113 (Ubuntu archive package `dotnet-sdk-10.0`; `builds.dotnet.microsoft.com` is
blocked from the cloud container, NuGet works). Commit: b072e9af (constitution 1.1.0), before any `Rounds` code.

`dotnet build core/Bloomlings.sln`: succeeded, 0 warnings.

`dotnet test core/Bloomlings.sln`:

| Test project | Passed | Failed | Total |
|---|---:|---:|---:|
| Bloomlings.Core.Tests | 148 | 0 | 148 |
| Bloomlings.Solver.Tests | 22 | 0 | 22 |
| Bloomlings.Pipeline.Tests | 20 | 1 | 21 |
| Bloomlings.Content.Tests | 2978 | 4 | 2982 |
| Bloomlings.Generator.Tests | 141 | 4 | 145 |

The 9 failures exist before spec 006 and are not caused by it (they concern legacy content and contracts):

- Pipeline: `CompleteRealHundredStillChecksTheDifficultyMix` (expected 0, was 2).
- Content: `Level_IsCanonicalAndLoads` for `curated/dev/level-dev-001.json`, `-002`, `-003`;
  `TheEmbeddedSchemas_AreTheContractsUnchanged("player-save.schema.json")` (the embedded schema and spec 001's
  contract differ in `dependentRequired`).
- Generator: `ExpansionPictures_AreApproved_AndKeptOutUntilTheirVariantJoins`,
  `ThePicturePicker_DrawsEverySizeAboutEvenly`, `MissingClassesDoNotMoveTriplePracticeToALaterSuperHard(True)`,
  `DailyPictures_AreTheChallengesOwn_AndTheLevelsNeverShowThem`.

Spec 006 must not add failures: every later run is compared with this table.

## Client check (`client/DotnetCheck`), recorded after stream D (2026-10-27)

Before spec 006: 690 passed, 16 failed. A duplicate `purchase.failed` row in `Strings_en.csv` made `Loc.ParseCsv`
throw (7 of the 16); stream D removed the older row. After stream D: 713 passed, 9 failed. The 9 failed before spec 006
too: `ATapOnTheMemberOnTop_WaitsForItsPartner_AndSaysSo`, `Level54_HasAPairApart_EachUnderItsColumnsPlusN`,
`PodGrid_InTheTrayArea_IsTheReferenceGrid`, `Replays_ShowEveryChangeInTheRulesOrder_AndEndOnTheRulesState`,
`TheGroups_TakeThePaletteInTheirOrder`, `TheHeroes_StandOnTheFountain_BetweenTheLogoAndThePlaque_OnEveryShape`,
`TheStoneBorder_RingsTheGrid_WithCornersAndRuns`, `TheWinScreen_StacksSignPictureHeroRewardAndNext`,
`TwoQuickTaps_ShowOnTwoPlates_AndTheirWavesPlaySideBySide`.

Content: `TheEmbeddedSchemas_AreTheContractsUnchanged(player-save)` passes since stream D (the embedded save schema is
the contract's copy again), so Content has 3 legacy failures, not 4.

## 2026-12-26: the outdated tests are gone

On the owner's word («Да» to deleting the fifteen outdated tests with the three old test levels, 2026-12-26) 14 of the 17
standing failures were deleted: the 4 generator tests, the pipeline's `CompleteRealHundredStillChecksTheDifficultyMix` and
Content's three (with `curated/dev/level-dev-001.json`, `-002`, `-003`, whose pictures left the repository; Unity's
"Play Dev Level" lost their three entries and starts the curated Level 1 by default), and of the client's `PodLinksTests` three,
`TimelineReplayTests` and `TrayGridTests` whole. They tested the legacy catalog and its level screen. The fifteenth,
`TheStoneBorder_RingsTheGrid_WithCornersAndRuns`, described the old stone wall, but the same code draws the round levels'
frame, so `TheStoneFrame_HasItsFourCorners_AndRunsWithoutGapsBetweenThem` holds today's frame in its place.

Two known failures are left (`tools/checks/known-failures.json`), both on Unity's screens as they were before their last
redesign: `TheHeroes_StandOnTheFountain_BetweenTheLogoAndThePlaque_OnEveryShape` and
`TheWinScreen_StacksSignPictureHeroRewardAndNext`. They are to be brought to today's layout, not deleted.
