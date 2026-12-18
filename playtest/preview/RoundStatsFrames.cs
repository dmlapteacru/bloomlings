using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.Stats;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Definitions;
using Bloomlings.Core.Rounds;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The round statistics (the owner's word of 2026-12-18, frames 590–591): a real attempt restarted, one won at x2 and one
    /// left open when the app "closed", all kept in the data folder and read back by a new launch, on the statistics card;
    /// and the card over a longer log with every class, outcome and booster.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> RoundStats(string root)
        {
            string published = Path.Combine(root, "content", "game", "rounds", "published");
            if (!File.Exists(Path.Combine(published, "manifest.json")))
            {
                yield break;
            }

            RoundContentSet Rounds() => RoundContentSet.Read(path =>
            {
                string file = Path.Combine(published, path);
                return File.Exists(file) ? File.ReadAllBytes(file) : null;
            });

            DesignApp Launch(string data)
            {
                var empty = new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>());
                var app = new DesignApp(data, empty, new Silence(), false, rounds: Rounds());
                // The preview's frames are simulated: the statistics follow the app's clock instead of the real one.
                app.Stats.Clock = () => app.Now;
                app.Meta.Save.Progression.HighestCompletedLevel = Math.Max(app.Meta.Save.Progression.HighestCompletedLevel, 30);
                CloseAll(app);
                app.GoHome();
                return app;
            }

            yield return new Fixture(590, "stats-record", "Round stats from real play: L31 restarted after a few taps, then won at x2, then L32 left open (five seconds in the background not counted) when the app closed; a new launch reads all three back (the third as App closed) and the card lists them newest first", (p, data) =>
            {
                DesignApp app = Launch(data);
                Run(app, p, 0.3f);
                app.LoadLevel(31);
                RoundLevelScreen s = app.Round!;
                s.SkipGuide();
                s.CloseIntro();
                void Step(float seconds, Func<bool>? until)
                {
                    for (float t = 0f; t < seconds; t += Frame)
                    {
                        Run(app, p, Frame);
                        if (until != null && until())
                        {
                            return;
                        }
                    }
                }

                RoundProof proof = RoundJson.ReadProof(File.ReadAllText(Path.Combine(root, "content", "game", "rounds", "proofs", "L0031.json")));
                Run(app, p, 1f);
                Expect(app.Stats.Current is { Level: 31, Try: 1, Set: "main" }, "the attempt starts with the level's screen");
                RoundPlayPreview.PlayUntil(s, proof, Step, () => s.Play.Inputs.Count >= 3);
                s.Restart();
                Expect(app.Stats.Log.Attempts.Count == 1 && app.Stats.Log.Attempts[0].Outcome == RoundOutcome.Restart && app.Stats.Log.Attempts[0].Taps >= 3, "the restart ends the first attempt with its taps");
                Expect(app.Stats.Current is { Try: 2 }, "and starts the second");
                if (!app.Meta.Save.Settings.Speed2x)
                {
                    s.ToggleSpeed();
                }

                bool won = RoundPlayPreview.PlayUntil(s, proof, Step, () => s.Won);
                Step(90f, () => s.Play.Settled && s.EndShownAt >= 0f);
                Run(app, p, 0.3f);
                RoundAttempt win = app.Stats.Log.Attempts[^1];
                Expect(won && win.Outcome == RoundOutcome.Won && win.Try == 2 && win.Class == "normal" && win.Level == 31, "the win ends the second attempt");
                Expect(Math.Abs(win.ThinkSeconds + win.BusySeconds + win.WaitSeconds + win.AutoSeconds - win.ActiveSeconds) < 0.05 && win.BusySeconds + win.WaitSeconds > 0.0, "the playing time split into thinking, busy and waiting");
                Expect(win.Session == app.Stats.Session && win.Session.Length > 0, "the launch it was played in");
                Expect(win.X2Used && win.X2Toggles >= 1 && win.Seconds > 1.0 && win.ActiveSeconds <= win.Seconds && win.WonSeconds.HasValue && win.Taps == s.Play.Inputs.Count(i => i.Type == RoundInputType.Tap), "its time, x2 and taps");

                // L32 open when the app closes: the checkpoint beside the log.
                app.HomeAfterWin(31, DifficultyClass.Normal);
                Run(app, p, LotusIris.TransitionSeconds + 0.2f);
                app.LoadLevel(32);
                app.Round!.SkipGuide();
                app.Round.CloseIntro();
                Run(app, p, 1.5f);
                Expect(File.Exists(Path.Combine(data, RoundStatsLog.OpenFileName)), "the attempt in play is written beside the log");

                // Five seconds in the background are not counted.
                double before = app.Stats.Current!.Seconds;
                app.Suspend();
                Run(app, p, 5f);
                app.Resume();
                Run(app, p, 0.5f);
                Expect(app.Stats.Current!.Seconds < before + 1.0 && app.Stats.Current.Seconds > before && app.Stats.Current.BackgroundSeconds > 4.5, "the background not counted, but kept apart");

                // A new launch on the same folder (the app was closed).
                DesignApp again = Launch(data);
                List<RoundAttempt> read = again.Stats.Log.Attempts.ToList();
                Expect(read.Count == 3 && read[2].Level == 32 && read[2].Outcome == RoundOutcome.Closed && !File.Exists(Path.Combine(data, RoundStatsLog.OpenFileName)), "the next launch reads the three back, the open one as closed");
                Expect(read[1].X2Used && read[1].Outcome == RoundOutcome.Won, "the win read back with its x2");
                again.OpenOverlay(Overlay.RoundStats);
                Run(again, p, 0.6f);
                Expect(Shows(p, PlaytestText.F("stats.level_main", 32) + " · ") && p.Slots.Contains("ui.stats"), "the card lists them");
            });

            yield return new Fixture(591, "stats-card", "The round stats card over a longer log: every class (Normal, Hard in red, Super Hard in purple), every ending, boosters by kind and x2, a page of rows with ‹ 1 / 2 ›, Share and Clear", (p, data) =>
            {
                var log = new RoundStatsLog();
                var start = new DateTime(2026, 12, 18, 9, 0, 0, DateTimeKind.Utc);
                (int Level, string Class, RoundOutcome Outcome, double Seconds, int Extra, int Shuffle, int Return, int Burst, double X2)[] rows =
                {
                    (40, "normal", RoundOutcome.Won, 64, 0, 0, 0, 0, 0), (41, "normal", RoundOutcome.Won, 81, 0, 0, 0, 0, 30),
                    (42, "normal", RoundOutcome.Restart, 47, 0, 0, 0, 0, 0), (42, "normal", RoundOutcome.Won, 95, 1, 0, 0, 0, 0),
                    (43, "normal", RoundOutcome.Won, 72, 0, 0, 0, 0, 72), (44, "normal", RoundOutcome.Left, 20, 0, 0, 0, 0, 0),
                    (44, "normal", RoundOutcome.Won, 88, 0, 1, 0, 0, 0), (45, "super_hard", RoundOutcome.Restart, 133, 0, 0, 1, 0, 0),
                    (45, "super_hard", RoundOutcome.Restart, 160, 1, 1, 0, 0, 40), (45, "super_hard", RoundOutcome.Won, 214, 1, 1, 1, 1, 120),
                    (46, "normal", RoundOutcome.Won, 58, 0, 0, 0, 0, 0), (50, "hard", RoundOutcome.Closed, 31, 0, 0, 0, 0, 0),
                    (50, "hard", RoundOutcome.Won, 142, 0, 2, 0, 0, 60),
                };
                foreach (var r in rows)
                {
                    log.Add(new RoundAttempt
                    {
                        StartedUtc = start, StartedLocal = start.AddHours(2), Level = r.Level, Class = r.Class, Picture = "P0" + r.Level, Width = 18, Height = 22,
                        Pods = 24, Try = log.NextTry("main", r.Level), Outcome = r.Outcome, Seconds = r.Seconds, PausedSeconds = r.Seconds * 0.05,
                        IntroSeconds = r.Level == 45 ? 6 : 0, Taps = (int)(r.Seconds / 3), Jams = r.Outcome == RoundOutcome.Restart ? 1 : 0,
                        ExtraSlot = r.Extra, Shuffle = r.Shuffle, Return = r.Return, BloomBurst = r.Burst, X2Seconds = r.X2, X2Toggles = r.X2 > 0 ? 1 : 0,
                    });
                    start = start.AddSeconds(r.Seconds + 15);
                }

                File.WriteAllText(Path.Combine(data, RoundStatsLog.FileName), log.Csv());
                DesignApp app = Launch(data);
                Expect(app.Stats.Log.Attempts.Count == rows.Length, "the file read back");
                app.OpenOverlay(Overlay.RoundStats);
                Run(app, p, 0.6f);
                Expect(Shows(p, PlaytestText.T("stats.share")) && Shows(p, PlaytestText.T("stats.clear")), "Share and Clear");
                Expect(Shows(p, PlaytestText.F("stats.level_main", 50) + " · "), "the newest first");
            });
        }
    }
}
