using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Slingshot+'s progress bar (the owner's word of 2026-12-14: "3 boosters as checkpoints and the final prize, a chest; if
    /// there are more they scroll when you reach them; the chest is always at the end in its place"), engine-free: one
    /// checkpoint a table, each its own reward (coins, a Coin Rush or a booster), the chest last; three show at a time, the last
    /// cleared table's first and the table's own next to it (the game's checkpoint track, the owner's word of 2026-12-15); the
    /// window scrolls left by one as the next table comes on, smoothly, while more wait beyond it; the chest never moves; the
    /// fill reaches a cleared table's checkpoint; any number of tables.
    /// </summary>
    public class SlingshotPhysicsCheckpointsTests
    {
        private const float Close = 1e-4f;

        /// <summary>A bar of <paramref name="count"/> tables whose rewards are the precomputed version's, round again.</summary>
        private static SlingshotPhysicsCheckpoints Bar(int count) =>
            new SlingshotPhysicsCheckpoints(Enumerable.Range(0, count).Select(i => SlingshotGame.Stages[i % SlingshotGame.Stages.Count]).ToArray());

        /// <summary>The window settled while table <paramref name="stage"/> is on.</summary>
        private static float Settled(SlingshotPhysicsCheckpoints bar, int stage) =>
            bar.Offset(stage, SlingshotPhysicsCheckpoints.ScrollDelay + SlingshotPhysicsCheckpoints.ScrollSeconds + 1f);

        [Test]
        public void EveryTableButTheLast_KeepsItsOwnReward_AndTheLastIsTheChest()
        {
            SlingshotPhysicsCheckpoints bar = Bar(SlingshotGame.Stages.Count);
            Assert.That(bar.Count, Is.EqualTo(SlingshotGame.Stages.Count));
            for (int i = 0; i < bar.Steps; i++)
            {
                SlingshotStage own = SlingshotGame.Stages[i];
                Assert.That(bar.All[i].Chest, Is.False, "table " + (i + 1));
                Assert.That((bar.All[i].Reward.Reward, bar.All[i].Reward.Amount), Is.EqualTo((own.Reward, own.Amount)), "table " + (i + 1) + " keeps its own reward");
                Assert.That(bar.All[i].Booster, Is.EqualTo(own.Reward == SlingshotRewardKind.Booster ? own.Booster : null), "table " + (i + 1));
            }

            // The owner's word of 2026-12-14, "bring the coins back": coins and boosters both stand on the bar.
            Assert.That(bar.All.Any(c => c.Reward.Reward == SlingshotRewardKind.Coins), Is.True, "coins");
            Assert.That(bar.All.Any(c => c.Booster != null), Is.True, "boosters");
            Assert.That(bar.All.Where(c => c.Booster != null).Select(c => c.Booster), Is.SubsetOf(OwnerPictures.Boosters), "the owner's booster icons");
            Assert.That(bar.Chest.Chest && bar.Chest.Booster == null, Is.True);
            Assert.That(bar.Chest.Stage, Is.EqualTo(bar.Count - 1));
            Assert.That(bar.Chest.Reward.Amount, Is.EqualTo(SlingshotGame.Stages[SlingshotGame.Stages.Count - 1].Amount), "the chest's coins as the last table says");
        }

        [Test]
        public void TheGamesTables_HaveTheirCheckpoints()
        {
            SlingshotPhysicsCheckpoints bar = SlingshotPhysicsCheckpoints.Of(PhysicsItems.Stages);
            Assert.That(bar.Count, Is.EqualTo(PhysicsItems.Stages.Count));
            Assert.That(bar.Chest.Chest, Is.True);
        }

        [Test]
        public void TwoShow_TheLastClearedFirst_ThenTheTablesOwn_HeldAtTheLastWindow()
        {
            SlingshotPhysicsCheckpoints bar = Bar(6);
            Assert.That(SlingshotPhysicsCheckpoints.Window, Is.EqualTo(2), "the owner's word of 2026-12-16: two goals between the start and the chest");
            Assert.That(bar.Shown, Is.EqualTo(SlingshotPhysicsCheckpoints.Window));
            Assert.That(bar.Track.KeepReached, Is.True, "the reference's look: the last reached keeps the first place");
            Assert.That(Enumerable.Range(0, 6).Select(bar.First), Is.EqualTo(new[] { 0, 0, 1, 2, 3, 3 }));
            for (int stage = 0; stage < bar.Count; stage++)
            {
                float offset = Settled(bar, stage);
                int[] shown = Enumerable.Range(0, bar.Steps).Where(k => bar.Opacity(k, offset) > 1f - Close).ToArray();
                Assert.That(shown, Is.EqualTo(Enumerable.Range(bar.First(stage), 2)), "stage " + (stage + 1));
                Assert.That(Enumerable.Range(0, bar.Steps).Count(k => bar.Opacity(k, offset) > Close), Is.EqualTo(2), "no other booster shows at rest");
                float[] at = shown.Select(k => bar.At(k, offset)).ToArray();
                Assert.That(at, Is.EqualTo(new[] { 1f / 3f, 2f / 3f }).Within(Close), "even steps between the bar's start and the chest");
                if (stage < bar.Steps)
                {
                    Assert.That(shown, Does.Contain(stage), "the table's own checkpoint shows");
                }

                if (stage > 0)
                {
                    Assert.That(shown, Does.Contain(stage - 1), "the last cleared table's checkpoint still shows, with its check");
                }
            }
        }

        [Test]
        public void TheWindow_ScrollsSmoothly_AsTheNextTableComesOn_OnlyWhileMoreWait()
        {
            SlingshotPhysicsCheckpoints bar = Bar(6);
            const float Delay = SlingshotPhysicsCheckpoints.ScrollDelay, Seconds = SlingshotPhysicsCheckpoints.ScrollSeconds;
            Assert.That(bar.Offset(0, 0f), Is.EqualTo(0f));
            for (int stage = 1; stage < bar.Count; stage++)
            {
                int from = bar.First(stage - 1), to = bar.First(stage);
                Assert.That(bar.Offset(stage, 0f), Is.EqualTo((float)from), "the previous window when the table comes on");
                Assert.That(bar.Offset(stage, Delay * 0.9f), Is.EqualTo((float)from), "still during the wait");
                Assert.That(Settled(bar, stage), Is.EqualTo((float)to), "this table's window after the scroll");
                float last = from;
                for (float t = 0f; t <= Delay + Seconds + 0.1f; t += 0.02f)
                {
                    float o = bar.Offset(stage, t);
                    Assert.That(o, Is.GreaterThanOrEqualTo(last - Close), "never back");
                    Assert.That(o - last, Is.LessThan(0.1f), "no jump at " + t);
                    last = o;
                }

                float mid = bar.Offset(stage, Delay + (Seconds / 2f));
                if (to != from)
                {
                    Assert.That(mid, Is.EqualTo((from + to) / 2f).Within(Close), "half way at half its time");
                }
                else
                {
                    Assert.That(mid, Is.EqualTo((float)to), "no scroll at the last window, stage " + (stage + 1));
                }
            }
        }

        [Test]
        public void WhileItScrolls_TheOneBeforeTheReachedFadesOutPastTheStart_AndTheNewOneComesInFromUnderTheChest()
        {
            SlingshotPhysicsCheckpoints bar = Bar(6);
            Assert.That(bar.Offset(1, 5f), Is.EqualTo(0f), "the first table's checkpoint is reached in the first place: no scroll");
            float mid = bar.Offset(2, SlingshotPhysicsCheckpoints.ScrollDelay + (SlingshotPhysicsCheckpoints.ScrollSeconds / 2f));
            Assert.That(mid, Is.EqualTo(0.5f).Within(Close));
            Assert.That(bar.Opacity(0, mid), Is.InRange(0.1f, 0.9f), "the one before the reached one fading out");
            Assert.That(bar.At(0, mid), Is.InRange(0f, 1f / 3f), "past the start");
            Assert.That(bar.At(1, mid), Is.InRange(1f / 3f, 2f / 3f), "the reached one sliding to the first place");
            Assert.That(bar.Opacity(2, mid), Is.InRange(0.1f, 0.9f), "the new one fading in");
            Assert.That(bar.At(2, mid), Is.InRange(2f / 3f, 1f), "from under the chest");
            Assert.That(bar.Opacity(3, mid), Is.EqualTo(0f), "the one after it not yet");
            Assert.That(bar.Opacity(1, mid), Is.EqualTo(1f).Within(Close));
        }

        [Test]
        public void TheChest_StaysAtTheBarsEnd_Whatever_TheWindow()
        {
            foreach (int count in new[] { 1, 2, 4, 6, 9 })
            {
                SlingshotPhysicsCheckpoints bar = Bar(count);
                for (float offset = -1f; offset <= count + 1f; offset += 0.25f)
                {
                    Assert.That(bar.At(count - 1, offset), Is.EqualTo(1f), count + " tables, offset " + offset);
                    Assert.That(bar.Opacity(count - 1, offset), Is.EqualTo(1f));
                }

                for (int k = 0; k < bar.Steps; k++)
                {
                    for (float offset = 0f; offset <= count; offset += 0.25f)
                    {
                        Assert.That(bar.At(k, offset) < 1f || bar.Opacity(k, offset) == 0f, Is.True, "a booster never shows over the chest");
                    }
                }
            }
        }

        [Test]
        public void TheFill_ReachesAClearedTablesCheckpoint_AndTheChestAtTheEnd()
        {
            foreach (int count in new[] { 1, 2, 3, 4, 6, 10 })
            {
                SlingshotPhysicsCheckpoints bar = Bar(count);
                Assert.That(bar.Fill(0f, Settled(bar, 0)), Is.EqualTo(0f), count + " tables: empty at the start");
                for (int stage = 0; stage < count; stage++)
                {
                    float offset = Settled(bar, stage);
                    float before = bar.Fill(stage, offset), half = bar.Fill(stage + 0.5f, offset), cleared = bar.Fill(stage + 1f, offset);
                    Assert.That(cleared, Is.EqualTo(bar.At(stage, offset)).Within(Close), count + " tables, stage " + (stage + 1) + ": the fill on the checkpoint when cleared");
                    Assert.That(before, Is.LessThan(half).And.LessThan(cleared), "growing with the table");
                    Assert.That(cleared, Is.InRange(0f, 1f));
                    if (stage > 0)
                    {
                        Assert.That(bar.Fill(stage, bar.Offset(stage, 0f)), Is.EqualTo(bar.At(stage - 1, bar.Offset(stage, 0f))).Within(Close), "on the reached one when the next table comes on");
                    }
                }

                Assert.That(bar.Fill(count, Settled(bar, count - 1)), Is.EqualTo(1f).Within(Close), count + " tables: on the chest at the end");
            }
        }

        [Test]
        public void AnyNumberOfTables_KeepsTheWindowInside()
        {
            for (int count = 1; count <= 12; count++)
            {
                SlingshotPhysicsCheckpoints bar = Bar(count);
                Assert.That(bar.Steps, Is.EqualTo(count - 1));
                Assert.That(bar.Shown, Is.EqualTo(Math.Min(SlingshotPhysicsCheckpoints.Window, count - 1)));
                for (int stage = 0; stage < count; stage++)
                {
                    int first = bar.First(stage);
                    Assert.That(first, Is.InRange(0, Math.Max(0, bar.Steps - bar.Shown)), count + " tables, stage " + (stage + 1));
                    Assert.That(first, Is.LessThanOrEqualTo(Math.Min(stage, bar.Steps)), "never past the table's own");
                    int shown = Enumerable.Range(0, bar.Steps).Count(k => bar.Opacity(k, first) > 1f - Close);
                    Assert.That(shown, Is.EqualTo(bar.Shown));
                }
            }

            Assert.Throws<ArgumentException>(() => new SlingshotPhysicsCheckpoints(Array.Empty<SlingshotStage>()));
        }

        [Test]
        public void AReachedCheckpoint_PopsOnce()
        {
            Assert.That(SlingshotPhysicsCheckpoints.Pop(-1f), Is.EqualTo(1f));
            Assert.That(SlingshotPhysicsCheckpoints.Pop(SlingshotPhysicsCheckpoints.PopSeconds / 2f), Is.EqualTo(1f + SlingshotPhysicsCheckpoints.PopGrowth).Within(Close));
            Assert.That(SlingshotPhysicsCheckpoints.Pop(SlingshotPhysicsCheckpoints.PopSeconds), Is.EqualTo(1f));
            Assert.That(SlingshotPhysicsCheckpoints.Reached(0, 0, false), Is.False);
            Assert.That(SlingshotPhysicsCheckpoints.Reached(0, 0, true), Is.True);
            Assert.That(SlingshotPhysicsCheckpoints.Reached(2, 3, false), Is.True);
            Assert.That(SlingshotPhysicsCheckpoints.Reached(3, 3, false), Is.False);
        }
    }
}
