using System;
using System.Linq;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The game's progress bar (the owner's word of 2026-12-15, after the reference game's "Cannon Fest"): tints, the count on
    /// the bar or on a plaque over it, and checkpoints whose window keeps the last reached one first and scrolls left after a
    /// reach in the middle, the final prize never moving.
    /// </summary>
    public class ProgressBarLookTests
    {
        private const float Close = 1e-4f;

        private static float Settled(CheckpointTrack t, int reached) =>
            t.Offset(reached, CheckpointTrack.AfterPop + CheckpointTrack.ScrollSeconds + 1f);

        [Test]
        public void TheLastReached_KeepsTheFirstPlace_HeldAtTheLastWindow()
        {
            var t = new CheckpointTrack(8, window: 3);
            Assert.That(t.Steps, Is.EqualTo(7));
            Assert.That(t.Shown, Is.EqualTo(3));
            Assert.That(Enumerable.Range(0, 9).Select(t.First), Is.EqualTo(new[] { 0, 0, 1, 2, 3, 4, 4, 4, 4 }));
            for (int reached = 1; reached <= t.Steps - t.Shown + 1; reached++)
            {
                Assert.That(t.At(reached - 1, Settled(t, reached)), Is.EqualTo(0.25f).Within(Close), reached + " reached: the last one first");
                Assert.That(t.At(reached, Settled(t, reached)), Is.EqualTo(0.5f).Within(Close), "the next one second");
            }

            var older = new CheckpointTrack(8, window: 3, keepReached: false);
            Assert.That(Enumerable.Range(0, 9).Select(older.First), Is.EqualTo(new[] { 0, 1, 2, 3, 4, 4, 4, 4, 4 }), "without keeping: the next one first");
        }

        [Test]
        public void AReachInTheMiddle_Pops_ThenScrollsLeft_AReachInTheFirstPlaceDoesNot()
        {
            var t = new CheckpointTrack(8, window: 3);
            Assert.That(t.Offset(1, 0f), Is.EqualTo(0f));
            Assert.That(t.Offset(1, 5f), Is.EqualTo(0f), "the first one is reached in the first place: no scroll");
            for (int reached = 2; reached <= 5; reached++)
            {
                int from = t.First(reached - 1), to = t.First(reached);
                Assert.That(to, Is.EqualTo(from + 1), reached + " reached in the middle");
                Assert.That(t.Offset(reached, CheckpointTrack.PopSeconds), Is.EqualTo((float)from), "still while it pops");
                Assert.That(t.Offset(reached, CheckpointTrack.AfterPop - 0.01f), Is.EqualTo((float)from), "still until the pop is over");
                Assert.That(t.Offset(reached, CheckpointTrack.AfterPop + (CheckpointTrack.ScrollSeconds / 2f)), Is.EqualTo(from + 0.5f).Within(Close), "half way");
                Assert.That(Settled(t, reached), Is.EqualTo((float)to), "scrolled by one");
                float last = from;
                for (float s = 0f; s < CheckpointTrack.AfterPop + CheckpointTrack.ScrollSeconds + 0.1f; s += 0.02f)
                {
                    float o = t.Offset(reached, s);
                    Assert.That(o, Is.GreaterThanOrEqualTo(last - Close), "never back");
                    Assert.That(o - last, Is.LessThan(0.1f), "no jump");
                    last = o;
                }
            }

            for (int reached = 6; reached <= 8; reached++)
            {
                Assert.That(t.Offset(reached, 0.9f), Is.EqualTo((float)t.First(reached)), "near the end the window holds: " + reached);
            }
        }

        [Test]
        public void TwoGoals_StandBetweenTheStartAndTheFinalPrize_ByDefault()
        {
            // The owner's word of 2026-12-16: "on the progress bar everywhere only 2 intermediate goals instead of 3".
            var t = new CheckpointTrack(8);
            Assert.That(t.Shown, Is.EqualTo(2));
            Assert.That(Enumerable.Range(0, 9).Select(t.First), Is.EqualTo(new[] { 0, 0, 1, 2, 3, 4, 5, 5, 5 }));
            for (int reached = 1; reached <= t.Steps - t.Shown + 1; reached++)
            {
                Assert.That(t.At(reached - 1, Settled(t, reached)), Is.EqualTo(1f / 3f).Within(Close), reached + " reached: the last one first");
                Assert.That(t.At(reached, Settled(t, reached)), Is.EqualTo(2f / 3f).Within(Close), "the next one second");
            }

            Assert.That(new CheckpointTrack(2).Shown, Is.EqualTo(1), "one step alone when there is only one");
        }

        [Test]
        public void TheFinalPrize_NeverMoves_AndNoStepShowsOverIt()
        {
            foreach (int count in new[] { 1, 2, 3, 5, 8, 20 })
            {
                var t = new CheckpointTrack(count);
                for (float offset = -1f; offset <= count + 1f; offset += 0.25f)
                {
                    Assert.That(t.At(t.Final, offset), Is.EqualTo(1f));
                    Assert.That(t.Opacity(t.Final, offset), Is.EqualTo(1f));
                    for (int k = 0; k < t.Steps; k++)
                    {
                        Assert.That(t.At(k, offset) < 1f || t.Opacity(k, offset) == 0f, Is.True, count + " checkpoints: a step never over the final prize");
                    }
                }

                for (int reached = 0; reached <= count; reached++)
                {
                    float offset = Settled(t, reached);
                    Assert.That(Enumerable.Range(0, t.Steps).Count(k => t.Opacity(k, offset) > 1f - Close), Is.EqualTo(t.Shown), count + " checkpoints, " + reached + " reached");
                }
            }
        }

        [Test]
        public void TheFill_StandsOnTheLastReached_AndReachesTheFinalPrizeAtTheEnd()
        {
            foreach (int count in new[] { 2, 4, 8, 20 })
            {
                var t = new CheckpointTrack(count);
                Assert.That(t.Fill(0f, Settled(t, 0)), Is.EqualTo(0f));
                for (int reached = 1; reached < count; reached++)
                {
                    Assert.That(t.Fill(reached, Settled(t, reached)), Is.EqualTo(t.At(reached - 1, Settled(t, reached))).Within(Close), count + ": on the last reached");
                    Assert.That(t.Fill(reached, t.Offset(reached, 0f)), Is.EqualTo(t.At(reached - 1, t.Offset(reached, 0f))).Within(Close), "before the scroll too");
                }

                Assert.That(t.Fill(count, Settled(t, count)), Is.EqualTo(1f).Within(Close), count + ": on the final prize");
            }
        }

        [Test]
        public void AJustReachedOne_Pops_TheNextBreathes()
        {
            Assert.That(ProgressBarLook.Scale(2, 3, CheckpointTrack.PopSeconds / 2f, 0f), Is.EqualTo(1f + CheckpointTrack.PopGrowth).Within(Close));
            Assert.That(ProgressBarLook.Scale(2, 3, CheckpointTrack.PopSeconds + 0.1f, 0f), Is.EqualTo(1f));
            Assert.That(ProgressBarLook.Scale(3, 3, -1f, (float)(Math.PI / 2 / ProgressBarLook.BreathSpeed)), Is.EqualTo(1f + ProgressBarLook.Breath).Within(Close));
            Assert.That(ProgressBarLook.Scale(5, 3, 0.1f, 1f), Is.EqualTo(1f));
            Assert.That(CheckpointTrack.IsReached(2, 3) && !CheckpointTrack.IsReached(3, 3), Is.True);
            Assert.That(new ProgressBarState { Progress = 2.999999f }.Reached, Is.EqualTo(3));
            Assert.Throws<ArgumentException>(() => new CheckpointTrack(0));
            Assert.Throws<ArgumentException>(() => new CheckpointTrack(4, window: 0));
        }

        [Test]
        public void TheTints_AreTokens_AndColourTheFill()
        {
            Assert.That(ProgressTints.All.Select(t => t.Name).Distinct().Count(), Is.EqualTo(7));
            Assert.That(ProgressTints.Named("BLUE").Name, Is.EqualTo("blue"));
            Assert.That(ProgressTints.Named("no such").Name, Is.EqualTo("green"));
            Assert.That(ProgressTints.Named(null).Name, Is.EqualTo("green"));
            foreach (ProgressTint tint in ProgressTints.All.Skip(1))
            {
                foreach (string part in new[] { "top", "fill", "deep" })
                {
                    Assert.That(DesignTokens.Colors.All.ContainsKey("ui.progress." + tint.Name + "." + part), Is.True, tint.Name + " " + part);
                }
            }

            const int W = 120, H = 30;
            byte[] green = UiRaster.ProgressFill(W, H), blue = UiRaster.ProgressFill(W, H, ProgressTints.Blue);
            Assert.That(green, Is.EqualTo(UiRaster.ProgressFill(W, H, ProgressTints.Green)), "green is the default");
            int i = ((H * 2 / 3) * W * 4) + (W / 2 * 4);
            Assert.That(blue[i + 2], Is.GreaterThan(blue[i + 1]), "the blue fill is blue");
            Assert.That(green[i + 1], Is.GreaterThan(green[i + 2]), "the green fill is green");
        }

        [Test]
        public void ThePlaque_RisesOverTheBar_AndItsCountStaysClearOfTheMiddleStep()
        {
            Box bar = new Box(40f, 400f, 1040f, 484f);
            ProgressBarParts parts = ProgressBarLook.Parts(bar);
            Assert.That(parts.Final.Right, Is.EqualTo(bar.Right));
            Assert.That(parts.Channel.Left, Is.EqualTo(bar.Left));
            Assert.That(parts.Channel.Top, Is.GreaterThan(bar.Top).And.LessThan(bar.CenterY));
            Box plaque = ProgressBarLook.Plaque(parts, 200f);
            Assert.That(bar.Top - plaque.Top, Is.EqualTo(ProgressBarLook.PlaqueRise * bar.Height).Within(0.01f));
            Assert.That(plaque.Bottom, Is.GreaterThan(parts.Channel.Top), "tucked under the channel");
            Assert.That(plaque.Width, Is.GreaterThanOrEqualTo(200f));
            float textBottom = plaque.Top + (plaque.Height * (ProgressBarLook.PlaqueTextAt + (ProgressBarLook.PlaqueText / 2f)));
            Assert.That(textBottom, Is.LessThan(bar.CenterY - (parts.Checkpoint / 2f)), "the count over the middle step's top");
            Box plain = ProgressBarLook.Parts(bar, final: false).Channel;
            Assert.That(plain.Right, Is.EqualTo(bar.Right), "without a final prize the channel fills the bar");
            byte[] picture = UiRaster.ProgressPlaque(160, 50);
            Assert.That(picture.Length, Is.EqualTo(160 * 50 * 4));
            Assert.That(picture[((25 * 160) + 80) * 4 + 3], Is.EqualTo(255), "its middle is solid");
        }
    }
}
