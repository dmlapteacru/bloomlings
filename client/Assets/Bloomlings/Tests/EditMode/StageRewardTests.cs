using System;
using System.Linq;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// What a mini-game's stage gave, shown at its bar before the passage (<see cref="StageReward"/>), and the passages' pace
    /// (<see cref="PassagePace"/>): the owner's words of 2026-12-23 from the phone.
    /// </summary>
    public class StageRewardTests
    {
        private static readonly (float Width, float X, float Spot)[] Bars = { (1080f, 330f, 118f), (1080f, 700f, 118f), (1080f, 90f, 118f), (1536f, 1200f, 126f), (720f, 220f, 79f) };

        [Test]
        public void ACopy_ComesOffItsCheckpoint_GrowsALittle_Hangs_AndLeavesTheScreen()
        {
            foreach ((float width, float x, float spot) in Bars)
            {
                const float y = 460f;
                for (int count = 1; count <= RewardRow.Most; count++)
                {
                    float full = StageReward.Full(count, spot, width);
                    for (int i = 0; i < count; i++)
                    {
                        string what = "copy " + (i + 1) + " of " + count + " on a page " + width + " px wide";
                        float from = StageReward.OutAt + (StageReward.OutApart * i), up = StageReward.UpAt(count) + (StageReward.UpApart * i);
                        Assert.That(StageReward.Copy(from - 0.001f, i, count, x, y, spot, width).Shows, Is.False, what + ": nothing before the fill is there");
                        StageRewardPose first = StageReward.Copy(from + 0.001f, i, count, x, y, spot, width);
                        Assert.That(Math.Abs(first.X - x) + Math.Abs(first.Y - y), Is.LessThan(6f), what + ": it comes off the checkpoint");
                        Assert.That(first.Size, Is.EqualTo(1f).Within(0.05f), what + ": as big as that shows it");
                        StageRewardPose last = StageReward.Copy(up + StageReward.UpFor - 0.001f, i, count, x, y, spot, width);
                        Assert.That(last.Y + (0.7f * last.Size * spot), Is.LessThan(4f), what + ": it leaves over the screen's top");
                        Assert.That(StageReward.Copy(up + StageReward.UpFor + 0.001f, i, count, x, y, spot, width).Shows, Is.False, what);
                        for (float t = from + StageReward.OutFor; t < up; t += 1f / 60f)
                        {
                            StageRewardPose at = StageReward.Copy(t, i, count, x, y, spot, width);
                            float half = at.Size * spot / 2f;
                            Assert.That(at.Size, Is.EqualTo(full).Within(0.04f * full), what + ": it hangs at its size at " + t);
                            Assert.That(at.X - half > 0f && at.X + half < width, Is.True, what + ": on the page at " + t);
                            Assert.That(Math.Abs(at.Y - y), Is.LessThan(0.5f * spot), what + ": right there at the bar at " + t);
                            StageRewardPose beside = i == 0 ? default : StageReward.Copy(t, i - 1, count, x, y, spot, width);
                            Assert.That(!beside.Shows || at.X - half - (beside.X + (beside.Size * spot / 2f)) > 0.1f * half, Is.True, what + ": clear of the one before it at " + t);
                        }

                        for (float t = from; t < up + StageReward.UpFor - (1f / 60f); t += 1f / 60f)
                        {
                            StageRewardPose a = StageReward.Copy(t + 1e-4f, i, count, x, y, spot, width), b = StageReward.Copy(t + (1f / 60f), i, count, x, y, spot, width);
                            Assert.That(Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y), Is.LessThan(0.75f * spot), what + ": it flies, never jumps, at " + t);
                            Assert.That(t < up || b.Y <= a.Y, Is.True, what + ": and only up at " + t);
                        }
                    }

                    Assert.That(count == 1 ? full : 1f, Is.InRange(1f, StageReward.Grown), "a little bigger, no more");
                }
            }
        }

        [Test]
        public void TheyAreSeen_ThenTheCheck_ThenThePassage()
        {
            for (int count = 1; count <= RewardRow.Most; count++)
            {
                float whole = StageReward.OutAt + (StageReward.OutApart * (count - 1)) + StageReward.OutFor, up = StageReward.UpAt(count);
                Assert.That(up - whole, Is.GreaterThanOrEqualTo(0.7f + (0.1f * (count - 1))), count + ": all of them hang long enough to be read");
                Assert.That(StageReward.Check(up, count), Is.EqualTo(0f), "no check under them");
                Assert.That(StageReward.Check(StageReward.Seconds(count), count), Is.EqualTo(1f).Within(0.06f), count + ": the check stands as the passage begins");
                Assert.That(StageReward.Seconds(count), Is.InRange(up + 0.3f, StageReward.Gone(count)), count + ": it begins as the last one goes: nothing stands still in between");
                Assert.That(StageReward.Seconds(count), Is.LessThan(2.1f + (0.3f * (count - 1))), count + ": and nobody waits for it");
            }

            Assert.That((StageReward.Count(StageReward.OutAt), StageReward.Count(StageReward.OutAt + 0.13f)), Is.EqualTo((1f, 0f)), "the bar's own count goes with the first copy");
        }

        [Test]
        public void APace_RunsBothWays_AndChangesWithoutAJerk()
        {
            var pace = new PassagePace((0f, 1.9f), (0.4f, 1.9f), (0.8f, 1f), (1.2f, 1f), (1.4f, 2f), (2f, 1.5f));
            float real = 0f;
            for (float t = 0f; t < 3f; t += 0.001f)
            {
                Assert.That(pace.Own(pace.Real(t)), Is.EqualTo(t).Within(1e-3f), "there and back at " + t);
                Assert.That(pace.Real(t) - real, Is.InRange(0f, 0.0021f), "never faster than its clock, never still, at " + t);
                real = pace.Real(t);
                Assert.That(Math.Abs(pace.Slow(t + 0.01f) - pace.Slow(t)), Is.LessThan(0.06f), "it changes evenly at " + t);
            }

            Assert.That((pace.Real(-0.1f), pace.Own(-0.1f)), Is.EqualTo((-0.1f, -0.1f)), "before it begins the two run alike");
            Assert.That(pace.Real(0.4f), Is.EqualTo(0.76f).Within(1e-4f));
            Assert.That(pace.Real(3f) - pace.Real(2f), Is.EqualTo(1.5f).Within(1e-3f), "the last pace holds on");
            Assert.That(() => new PassagePace(), Throws.ArgumentException);
            Assert.That(() => new PassagePace((0.1f, 1f)), Throws.ArgumentException);
            Assert.That(() => new PassagePace((0f, 1f), (0f, 2f)), Throws.ArgumentException);
        }
    }
}
