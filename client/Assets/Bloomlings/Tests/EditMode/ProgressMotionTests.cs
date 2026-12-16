using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>The bars' fill in motion (the owner's word of 2026-12-16: the filling animated everywhere).</summary>
    public class ProgressMotionTests
    {
        [Test]
        public void TheFirstValue_ShowsAtOnce_AGrowingOne_RunsThere_QuickThenSettling()
        {
            var fill = new ProgressMotion();
            Assert.That(fill.Shown(1.5f, 10f), Is.EqualTo(1.5f), "the page opening shows where it stands");
            Assert.That(fill.Shown(1.5f, 11f), Is.EqualTo(1.5f));
            Assert.That(fill.Shown(2f, 12f), Is.EqualTo(1.5f), "a run starts where the fill stands");
            float half = fill.Shown(2f, 12f + (ProgressMotion.Seconds / 2f));
            Assert.That(half, Is.GreaterThan(1.75f).And.LessThan(2f), "past half way at half its time");
            float last = half;
            for (float t = 12.32f; t <= 12f + ProgressMotion.Seconds; t += 0.02f)
            {
                float shown = fill.Shown(2f, t);
                Assert.That(shown, Is.GreaterThanOrEqualTo(last - 1e-5f), "never back");
                last = shown;
            }

            Assert.That(fill.Shown(2f, 12f + ProgressMotion.Seconds), Is.EqualTo(2f), "there at the end");
        }

        [Test]
        public void ANewTarget_MidRun_RunsOnFromWhereTheFillIs_ASmallerOne_ShowsAtOnce()
        {
            var fill = new ProgressMotion();
            fill.Shown(0f, 0f);
            fill.Shown(0.5f, 1f);
            float mid = fill.Shown(0.5f, 1.2f);
            Assert.That(fill.Shown(1f, 1.2f), Is.EqualTo(mid).Within(1e-5f), "no jump");
            Assert.That(fill.Shown(1f, 1.2f + ProgressMotion.Seconds), Is.EqualTo(1f));
            Assert.That(fill.Shown(0f, 3f), Is.EqualTo(0f), "a new game shows at once");
        }

        [Test]
        public void ADelayedRun_WaitsWhereTheFillStands_ThenRuns()
        {
            var fill = new ProgressMotion { Delay = 0.35f };
            fill.Shown(3f, 0f);
            Assert.That(fill.Shown(5f, 1f), Is.EqualTo(3f), "the page just showing: the fill waits");
            Assert.That(fill.Shown(5f, 1.3f), Is.EqualTo(3f));
            Assert.That(fill.Shown(5f, 1.35f + (ProgressMotion.Seconds / 2f)), Is.GreaterThan(4f).And.LessThan(5f), "then runs");
            Assert.That(fill.Shown(5f, 1.35f + ProgressMotion.Seconds), Is.EqualTo(5f));
            Assert.That(fill.ReachedAt(5f), Is.EqualTo(1.35f + ProgressMotion.Seconds).Within(1e-4f));
        }

        [Test]
        public void ACheckpoint_CountsAsReached_WhenTheFillGetsThere()
        {
            var fill = new ProgressMotion();
            fill.Shown(2.4f, 0f);
            Assert.That(fill.SinceReached(3f, 0f), Is.EqualTo(-1f), "not yet on its way");
            fill.Shown(3f, 5f);
            Assert.That(fill.ReachedAt(3f), Is.EqualTo(5f + ProgressMotion.Seconds).Within(1e-4f), "a run to a checkpoint reaches it at its end");
            Assert.That(fill.SinceReached(3f, 5.2f), Is.LessThan(0f), "no pop while the fill runs");
            Assert.That(fill.SinceReached(3f, 5f + ProgressMotion.Seconds + 0.1f), Is.EqualTo(0.1f).Within(1e-4f), "the pop as it gets there");
            Assert.That(fill.SinceReached(2f, 5.2f), Is.GreaterThan(100f), "one reached before the run: long past, no pop");
            fill.Shown(4.5f, 10f);
            float at = fill.ReachedAt(4f);
            Assert.That(at, Is.GreaterThan(10f).And.LessThan(10f + ProgressMotion.Seconds), "a checkpoint passed on the way, reached on the way");
            Assert.That(fill.Shown(4.5f, at), Is.EqualTo(4f).Within(1e-3f), "where the fill stands then");
        }
    }
}
