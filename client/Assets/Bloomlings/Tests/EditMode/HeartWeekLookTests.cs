using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Heart Week's own (the owner's word and pictures of 2026-12-15): the season's timer, the chests' prizes and places, the tooltip and
    /// the slow motion of the clouds, the balloons and the heart balloons. The page, the view and the glide are every trail event's
    /// (<see cref="TrailLookTests"/>), the levels' cut and the state <see cref="TrailGameTests"/>.
    /// </summary>
    public class HeartWeekLookTests
    {
        private static TrailRegions Page() =>
            HeartWeekLook.Page(new Box(0f, 0f, 1080f, 2340f), ScreenLayout.SafeArea(1080f, 2340f, new Insets(110f, 63f)), DesignTokens.ScaleFor(1080f, 2340f));

        [Test]
        public void TheTimer_CountsToTheSeasonsEnd_InItsWindow_ElseToTheNextMonday()
        {
            Assert.That(HeartWeekLook.EndsAt(new DateTime(2027, 2, 10, 15, 0, 0)), Is.EqualTo(TrailPlans.HeartWeek.Window.Ends));
            Assert.That(HeartWeekLook.EndsAt(new DateTime(2026, 12, 15, 10, 0, 0)), Is.EqualTo(new DateTime(2026, 12, 21)), "a Tuesday: the next Monday");
            Assert.That(HeartWeekLook.EndsAt(new DateTime(2026, 12, 20, 22, 0, 0)), Is.EqualTo(new DateTime(2026, 12, 28)), "Sunday night: at least a day away");
            DateTime at = HeartWeekLook.EndsAt(new DateTime(2026, 12, 21, 0, 0, 0));
            Assert.That(at.DayOfWeek, Is.EqualTo(DayOfWeek.Monday));
            Assert.That((at - new DateTime(2026, 12, 21)).TotalDays, Is.GreaterThanOrEqualTo(1d));
        }

        [Test]
        public void EveryChest_HasPrizes_TheGrandOneTheMost()
        {
            for (int chest = 0; chest < 10; chest++)
            {
                IReadOnlyList<HeartWeekPrize> prizes = HeartWeekLook.Prizes(chest, 10);
                Assert.That(prizes.Count, Is.InRange(2, 6), "chest " + chest);
                Assert.That(prizes[0].Coins, Is.True, "coins first");
                Assert.That(prizes.All(p => p.Amount > 0), Is.True);
            }

            IReadOnlyList<HeartWeekPrize> grand = HeartWeekLook.Prizes(9, 10);
            Assert.That(grand[0].Amount, Is.GreaterThan(Enumerable.Range(0, 9).Max(c => HeartWeekLook.Prizes(c, 10)[0].Amount)));
            Assert.That(grand.Where(p => !p.Coins).Select(p => p.Booster), Is.EquivalentTo(new[] { "return", "shuffle", "extra_slot", "bloom_burst" }));
        }

        [Test]
        public void TheChests_ClimbTheMap_FromTheBottom_TheGrandOneAtTheTop()
        {
            IReadOnlyList<TrailSpot> chests = HeartWeekMap.Chests;
            Assert.That(chests.Count, Is.EqualTo(10));
            for (int i = 1; i < chests.Count; i++)
            {
                Assert.That(chests[i].YFromBottom, Is.GreaterThan(chests[i - 1].YFromBottom));
            }

            Assert.That(chests.All(c => c.X > 0f && c.X < HeartWeekMap.Width && c.YFromBottom > 0f && c.YFromBottom < HeartWeekMap.Height), Is.True);
            Assert.That(chests[chests.Count - 1].Width, Is.GreaterThan(chests[0].Width), "the grand chest bigger");
            Assert.That(HeartWeekMap.Tile(0), Is.EqualTo("heartweek-map-1.jpg"));
            Assert.That(HeartWeekMap.Cloud(4), Is.EqualTo("heartweek-cloud-5"));
            Assert.That(HeartWeekMap.Map.Tiles, Is.EqualTo(Enumerable.Range(0, HeartWeekMap.Tiles).Select(HeartWeekMap.Tile)), "the shared page's map is this one");
            Assert.That(HeartWeekMap.Map.TileHeight, Is.EqualTo(HeartWeekMap.TileHeight));
            Assert.That(HeartWeekMap.Map.Stops, Is.EqualTo(chests));
        }

        [Test]
        public void TheOldNames_AreTheSharedPages()
        {
            TrailRegions r = Page();
            Assert.That(r.Map, Is.SameAs(HeartWeekMap.Map));
            Assert.That(HeartWeekLook.MaxView(r), Is.EqualTo(TrailLook.MaxView(r)));
            Assert.That(HeartWeekLook.Focus(r, 4), Is.EqualTo(TrailLook.Focus(r, 4)));
            Assert.That(HeartWeekLook.ChestBox(r, 700f, 2), Is.EqualTo(TrailLook.StopBox(r, 700f, 2)));
            Assert.That(HeartWeekLook.TileBox(r, 700f, 1), Is.EqualTo(TrailLook.TileBox(r, 700f, 1)));
            Assert.That(HeartWeekLook.MapArea(r), Is.EqualTo(TrailLook.MapArea(r)));
            Assert.That(HeartWeekLook.ScreenX(r, 300f), Is.EqualTo(TrailLook.ScreenX(r, 300f)));
            Assert.That(HeartWeekLook.ScreenY(r, 100f, 300f), Is.EqualTo(TrailLook.ScreenY(r, 100f, 300f)));
        }

        [Test]
        public void TheTooltip_StandsOverItsChest_OrUnderIt_UnderTheHeader_InTheSafeArea()
        {
            TrailRegions r = Page();
            Box low = HeartWeekLook.ChestBox(r, 0f, 0);
            HeartWeekTipRegions over = HeartWeekLook.Tip(r, low, 2);
            Assert.That(over.Below, Is.False);
            Assert.That(over.Bubble.Bottom, Is.LessThanOrEqualTo(low.Top));
            Assert.That(over.Icons.Count, Is.EqualTo(2));
            Assert.That(over.Bubble.Within(r.Safe), Is.True);

            float max = HeartWeekLook.MaxView(r);
            Box grand = HeartWeekLook.ChestBox(r, max, 9);
            HeartWeekTipRegions under = HeartWeekLook.Tip(r, grand, 5);
            Assert.That(under.Below, Is.True, "no room over the grand chest under the bar");
            Assert.That(under.Bubble.Top, Is.GreaterThanOrEqualTo(grand.Bottom));
            Assert.That(under.Bubble.Within(r.Safe), Is.True);
            Assert.That(under.Icons.Count, Is.EqualTo(5));
            Assert.That(under.Icons.All(i => i.Within(under.Bubble)), Is.True);
            Assert.That(under.Icons.Skip(3).All(i => i.Top > under.Icons[0].Bottom), Is.True, "three a row");
            Assert.That(HeartWeekLook.TipPop(0f), Is.EqualTo(0.85f).Within(1e-5f));
            Assert.That(HeartWeekLook.TipPop(1f), Is.EqualTo(1f).Within(1e-5f));
        }

        [Test]
        public void TheNextChest_BreathesAndHops_AReachedOnePopsOnce()
        {
            for (float t = 0f; t < 10f; t += 0.05f)
            {
                (float scale, float hop, float glow) = HeartWeekLook.NextChest(t);
                Assert.That(scale, Is.InRange(0.9f, 1.15f));
                Assert.That(hop, Is.InRange(-0.08f, 0f), "a gentle hop up, a share of its height");
                Assert.That(glow, Is.InRange(0f, 1f));
            }

            Assert.That(HeartWeekLook.ReachedPop(-1f), Is.EqualTo(1f));
            Assert.That(HeartWeekLook.ReachedPop(0.3f), Is.GreaterThan(1.2f));
            Assert.That(HeartWeekLook.ReachedPop(0.6f), Is.EqualTo(1f));
        }

        [Test]
        public void TheClouds_DriftSlowlyAcross_AndComeBackRound()
        {
            Assert.That(HeartWeekLook.Clouds.Count, Is.GreaterThanOrEqualTo(8));
            foreach (HeartWeekLook.Cloud c in HeartWeekLook.Clouds)
            {
                Assert.That(Math.Abs(c.Speed), Is.InRange(1f, 40f), "slowly: map pixels a second");
                TrailPose a = HeartWeekLook.CloudAt(c, 0f), b = HeartWeekLook.CloudAt(c, 0.1f);
                Assert.That(Math.Abs(b.X - a.X), Is.LessThan(5f), "smoothly");
                Assert.That(Math.Abs(b.Y - a.Y), Is.LessThan(2f));
                float span = HeartWeekMap.Width + c.Width;
                TrailPose round = HeartWeekLook.CloudAt(c, span / Math.Abs(c.Speed));
                Assert.That(round.X, Is.EqualTo(a.X).Within(0.5f), "back where it started after one crossing");
                Assert.That(a.X, Is.InRange(-c.Width / 2f - 1f, HeartWeekMap.Width + (c.Width / 2f) + 1f), "from wholly out at one side to wholly out at the other, no idle time");
            }
        }

        [Test]
        public void TheBalloons_RiseThroughTheirBands_FadingInAndOut_AndTheHeartsBob()
        {
            for (int i = 0; i < HeartWeekLook.Balloons.Count; i++)
            {
                HeartWeekLook.Rise b = HeartWeekLook.Balloons[i];
                for (float t = 0f; t < 400f; t += 0.5f)
                {
                    TrailPose pose = HeartWeekLook.BalloonAt(b, i, t);
                    Assert.That(pose.Y, Is.InRange(b.Low, b.High));
                    Assert.That(pose.Alpha, Is.InRange(0f, 1f));
                    if (pose.Y - b.Low < 1f || b.High - pose.Y < 1f)
                    {
                        Assert.That(pose.Alpha, Is.LessThan(0.01f), "faded out where it wraps");
                    }
                }

                Assert.That(HeartWeekLook.BalloonAt(b, i, 0f).Alpha, Is.GreaterThan(0f));
            }

            for (int i = 0; i < HeartWeekLook.Hearts.Count; i++)
            {
                (float x, float y, _) = HeartWeekLook.Hearts[i];
                for (float t = 0f; t < 30f; t += 0.25f)
                {
                    TrailPose pose = HeartWeekLook.HeartsAt(i, t);
                    Assert.That(Math.Abs(pose.X - x), Is.LessThanOrEqualTo(8.01f));
                    Assert.That(Math.Abs(pose.Y - y), Is.LessThanOrEqualTo(16.01f));
                    Assert.That(Math.Abs(pose.Degrees), Is.LessThanOrEqualTo(4.01f));
                }
            }
        }
    }
}
