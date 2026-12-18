using System;
using System.Linq;
using Bloomlings.Client.Meta.Stats;
using Bloomlings.Core.Rounds;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>The round statistics (the owner's word of 2026-12-18): every attempt kept as a CSV line, read back by name.</summary>
    public class RoundStatsTests
    {
        private static RoundAttempt Sample(int level = 31, RoundOutcome outcome = RoundOutcome.Won) => new RoundAttempt
        {
            StartedUtc = new DateTime(2026, 12, 18, 9, 30, 5, DateTimeKind.Utc),
            StartedLocal = new DateTime(2026, 12, 18, 11, 30, 5),
            Set = "main", Level = level, Class = "super_hard", Picture = "P0123", Width = 18, Height = 22, Pods = 24,
            Mechanics = "hidden+links", Try = 2, Outcome = outcome, Seconds = 125.456, PausedSeconds = 10, IntroSeconds = 5,
            FirstTapSeconds = 7.5, LastInputSeconds = 110.25, WonSeconds = 118, Taps = 40, Jams = 1, ExtraSlot = 1, Return = 0,
            Shuffle = 2, BloomBurst = 1, DemoBoosters = 1, Rescue = true, Bridges = 1, Channel = 2, X2Seconds = 60.5, X2Toggles = 3,
            AutoSeconds = 4, ThinkSeconds = 50, BusySeconds = 30.5, WaitSeconds = 20, BackgroundSeconds = 12,
            Session = "20261218T093000Z", Build = "42-1766050000000",
        };

        [Test]
        public void AnAttempt_RoundTripsThroughItsCsvLine()
        {
            RoundAttempt a = Sample();
            RoundAttempt b = RoundAttempt.Parse(a.ToCsv(), RoundAttempt.Columns)!;
            Assert.That(b, Is.Not.Null);
            Assert.That(b.ToCsv(), Is.EqualTo(a.ToCsv()));
            Assert.That(b.StartedUtc, Is.EqualTo(a.StartedUtc));
            Assert.That(b.StartedUtc.Kind, Is.EqualTo(DateTimeKind.Utc));
            Assert.That(b.Class, Is.EqualTo("super_hard"));
            Assert.That(b.Boosters, Is.EqualTo(4), "Extra Slot, two Shuffles, Bloom Burst");
            Assert.That(b.X2Used, Is.True);
            Assert.That(b.ActiveSeconds, Is.EqualTo(110.46).Within(0.01), "the time without the pause and the introduction");
            Assert.That(a.ToCsv().Split(',').Length, Is.EqualTo(RoundAttempt.Columns.Count), "one field a column, no comma inside");
        }

        [Test]
        public void ALine_IsReadByItsHeader_AnotherVersionsColumnsToo()
        {
            string[] header = { "outcome", "level", "started_utc", "future_column", "x2_seconds" };
            RoundAttempt a = RoundAttempt.Parse("left,12,2026-12-18T09:00:00Z,whatever,3.5", header)!;
            Assert.That(a.Level, Is.EqualTo(12));
            Assert.That(a.Outcome, Is.EqualTo(RoundOutcome.Left));
            Assert.That(a.X2Seconds, Is.EqualTo(3.5));
            Assert.That(a.Set, Is.EqualTo("main"));
            Assert.That(a.FirstTapSeconds, Is.Null);
            Assert.That(RoundAttempt.Parse("not,an,attempt", header), Is.Null);
            Assert.That(RoundAttempt.Parse("   ", header), Is.Null);
        }

        [Test]
        public void TheLog_ReadsItsFile_SkipsBrokenLines_CountsTries_AndSums()
        {
            var log = new RoundStatsLog();
            log.Add(Sample(31, RoundOutcome.Restart));
            log.Add(Sample(31, RoundOutcome.Won));
            log.Add(Sample(32, RoundOutcome.Closed));
            string text = log.Csv() + "garbage line\n";
            Assert.That(RoundStatsLog.IsCurrent(text), Is.True);
            RoundStatsLog read = RoundStatsLog.Parse(text);
            Assert.That(read.Attempts.Count, Is.EqualTo(3));
            Assert.That(read.NextTry("main", 31), Is.EqualTo(3));
            Assert.That(read.NextTry("heartweek", 31), Is.EqualTo(1), "a set's levels count apart");
            RoundStatsSummary sum = read.Summary();
            Assert.That(sum.Attempts, Is.EqualTo(3));
            Assert.That(sum.Wins, Is.EqualTo(1));
            Assert.That(sum.LevelsWon, Is.EqualTo(1));
            Assert.That(sum.FirstTryWins, Is.EqualTo(0), "the sample's try is 2");
            Assert.That(sum.Seconds, Is.EqualTo(3 * 125.46).Within(1e-6), "kept to the hundredth");
            Assert.That(sum.X2Attempts, Is.EqualTo(3));
            Assert.That(RoundStatsLog.Parse(null).Attempts, Is.Empty);
            Assert.That(RoundStatsLog.IsCurrent("level,outcome\n"), Is.False, "an older header is rewritten");
        }

        [Test]
        public void TheRecorder_SplitsTheTime_CountsJams_AndTheCommandsByKind()
        {
            var r = new RoundAttemptRecorder(new RoundAttempt { Level = 5 }, 10f);
            r.Frame(11f, new RoundFrame(paused: false, intro: true, x2: false, auto: false, blocked: false, won: false));
            r.Frame(13f, new RoundFrame(paused: false, intro: false, x2: false, auto: false, blocked: false, won: false));
            r.Inputs(new[] { RoundInput.Tap(0, 0) }, 13f);
            r.Frame(15f, new RoundFrame(paused: false, intro: false, x2: true, auto: false, blocked: false, won: false));
            r.Frame(16f, new RoundFrame(paused: true, intro: false, x2: true, auto: false, blocked: false, won: false));
            r.Frame(17f, new RoundFrame(paused: false, intro: false, x2: true, auto: false, blocked: true, won: false));
            r.Frame(18f, new RoundFrame(paused: false, intro: false, x2: true, auto: false, blocked: true, won: false));
            r.Inputs(new[] { RoundInput.Tap(0, 0), RoundInput.ExtraSlot(0), RoundInput.Tap(1, 0), RoundInput.Shuffle(0), RoundInput.Shuffle(0) }, 18f);
            r.Frame(19f, new RoundFrame(paused: false, intro: false, x2: true, auto: false, blocked: false, won: false));
            r.Frame(20f, new RoundFrame(paused: false, intro: false, x2: true, auto: true, blocked: false, won: false));
            r.Frame(21f, new RoundFrame(paused: false, intro: false, x2: true, auto: true, blocked: false, won: true));
            r.X2Toggled();
            RoundAttempt a = r.End(RoundOutcome.Won, demoBoosters: 1, rescue: true);
            // Each interval goes to what the frame before it showed (a screen at rest draws no frames).
            Assert.That(a.Seconds, Is.EqualTo(11).Within(1e-4));
            Assert.That(a.IntroSeconds, Is.EqualTo(2).Within(1e-4), "11 to 13 under the introduction");
            Assert.That(a.PausedSeconds, Is.EqualTo(1).Within(1e-4), "16 to 17 under the pause card");
            Assert.That(a.X2Seconds, Is.EqualTo(4).Within(1e-4), "15 to 16 and 17 to 20");
            Assert.That(a.AutoSeconds, Is.EqualTo(1).Within(1e-4), "20 to 21");
            Assert.That(a.ThinkSeconds, Is.EqualTo(7).Within(1e-4), "the rest, nothing running");
            Assert.That(a.ThinkSeconds + a.BusySeconds + a.WaitSeconds + a.AutoSeconds, Is.EqualTo(a.ActiveSeconds).Within(1e-4), "the playing time split whole");
            Assert.That(a.Jams, Is.EqualTo(1), "one jam, however many frames it lasts");
            Assert.That(a.WonSeconds, Is.EqualTo(11).Within(1e-4));
            Assert.That(a.FirstTapSeconds, Is.EqualTo(3).Within(1e-4));
            Assert.That(a.LastInputSeconds, Is.EqualTo(8).Within(1e-4));
            Assert.That((a.Taps, a.ExtraSlot, a.Shuffle, a.Return, a.BloomBurst), Is.EqualTo((2, 1, 2, 0, 0)));
            Assert.That((a.DemoBoosters, a.Rescue, a.X2Toggles, a.Outcome), Is.EqualTo((1, true, 1, RoundOutcome.Won)));
        }

        [Test]
        public void ALongRestWithoutFrames_CountsAsWhatTheScreenShowed()
        {
            var r = new RoundAttemptRecorder(new RoundAttempt { Level = 7 }, 100.0);
            r.Frame(100.0, new RoundFrame(paused: false, intro: false, x2: false, auto: false, blocked: false, won: false));
            r.Frame(160.0, new RoundFrame(paused: true, intro: false, x2: false, auto: false, blocked: false, won: false));
            r.Frame(220.0, new RoundFrame(paused: false, intro: false, x2: false, auto: false, blocked: false, won: false));
            RoundAttempt a = r.End(RoundOutcome.Left, 0, false);
            Assert.That(a.Seconds, Is.EqualTo(120).Within(1e-6));
            Assert.That(a.PausedSeconds, Is.EqualTo(60).Within(1e-6), "the minute under the pause card, though its closing frame was not paused");
            Assert.That(a.ActiveSeconds, Is.EqualTo(60).Within(1e-6), "the minute of thinking before it is play");
        }

        [Test]
        public void ThePlayingTime_SplitsIntoThinking_BusyWithAMoveOpen_AndForcedWaiting()
        {
            var r = new RoundAttemptRecorder(new RoundAttempt { Level = 9 }, 0.0);
            r.Frame(0.0, new RoundFrame(paused: false, intro: false, x2: false, auto: false, blocked: false, won: false, busy: true, canAct: true));
            r.Frame(2.0, new RoundFrame(paused: false, intro: false, x2: false, auto: false, blocked: false, won: false, busy: true, canAct: false));
            r.Frame(5.0, new RoundFrame(paused: false, intro: false, x2: false, auto: false, blocked: false, won: false));
            r.Frame(9.0, new RoundFrame(paused: false, intro: false, x2: false, auto: false, blocked: false, won: false));
            RoundAttempt a = r.End(RoundOutcome.Left, 0, false);
            Assert.That((a.BusySeconds, a.WaitSeconds, a.ThinkSeconds), Is.EqualTo((2.0, 3.0, 4.0)));
            Assert.That(a.ActiveSeconds, Is.EqualTo(9.0).Within(1e-9));
            RoundAttempt back = RoundAttempt.Parse(a.ToCsv(), RoundAttempt.Columns)!;
            Assert.That((back.BusySeconds, back.WaitSeconds, back.ThinkSeconds), Is.EqualTo((2.0, 3.0, 4.0)), "kept in the file");
        }

        [Test]
        public void Times_ShowAsMinutesAndSeconds()
        {
            Assert.That(RoundAttempt.Clock(0), Is.EqualTo("0:00"));
            Assert.That(RoundAttempt.Clock(62.4), Is.EqualTo("1:02"));
            Assert.That(RoundAttempt.Clock(3725), Is.EqualTo("1:02:05"));
            Assert.That(Enumerable.Range(0, 3).Select(i => RoundAttempt.Clock(-i)).Distinct().Single(), Is.EqualTo("0:00"));
        }
    }
}
