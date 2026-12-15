using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Heart Week's page (the owner's word and pictures of 2026-12-15): the trail of levels cut into the map's chests, the bar's
    /// count, the season's timer, the page's regions on several phones, the view's limits (the grand chest coming clear of the
    /// header at the top), the tooltip and the slow motion of the clouds, the balloons and the heart balloons.
    /// </summary>
    public class HeartWeekLookTests
    {
        private static readonly (float Width, float Height, Insets Insets)[] Phones =
        {
            (1080f, 2340f, new Insets(110f, 63f)),
            (1080f, 1920f, new Insets(0f, 0f)),
            (1080f, 2520f, new Insets(120f, 60f)),
            (1440f, 3200f, new Insets(140f, 80f)),
        };

        private static HeartWeekRegions Page((float Width, float Height, Insets Insets) phone) =>
            HeartWeekLook.Page(new Box(0f, 0f, phone.Width, phone.Height), ScreenLayout.SafeArea(phone.Width, phone.Height, phone.Insets), DesignTokens.ScaleFor(phone.Width, phone.Height));

        [Test]
        public void TheTrail_CutsTheLevelsIntoTheChests_AtEvenShares()
        {
            var trail = new HeartWeekTrail(51, 10);
            Assert.That(Enumerable.Range(0, 10).Select(trail.Bound), Is.EqualTo(new[] { 5, 10, 15, 20, 26, 31, 36, 41, 46, 51 }));
            Assert.That(trail.Reached(0), Is.EqualTo(0));
            Assert.That(trail.Reached(4), Is.EqualTo(0));
            Assert.That(trail.Reached(5), Is.EqualTo(1));
            Assert.That(trail.Reached(50), Is.EqualTo(9));
            Assert.That(trail.Reached(51), Is.EqualTo(10));

            var even = new HeartWeekTrail(10, 10);
            Assert.That(Enumerable.Range(0, 10).Select(even.Bound), Is.EqualTo(Enumerable.Range(1, 10)), "one level a chest");
            Assert.Throws<ArgumentException>(() => new HeartWeekTrail(9, 10), "fewer levels than chests");
            Assert.Throws<ArgumentException>(() => new HeartWeekTrail(9, 0), "no chest");
        }

        [Test]
        public void TheBar_CountsTheWinsTowardTheNextChest_AndTheTrackMovesWithThem()
        {
            var trail = new HeartWeekTrail(51, 10);
            Assert.That(trail.Toward(0), Is.EqualTo((0, 5)));
            Assert.That(trail.Toward(4), Is.EqualTo((4, 5)));
            Assert.That(trail.Toward(5), Is.EqualTo((0, 5)), "the second chest's five");
            Assert.That(trail.Toward(23), Is.EqualTo((3, 6)), "20 to 26");
            Assert.That(trail.Toward(51), Is.EqualTo((5, 5)), "the last chest's, full, once every chest is reached");
            Assert.That(trail.Progress(0), Is.EqualTo(0f));
            Assert.That(trail.Progress(23), Is.EqualTo(4.5f).Within(1e-5f));
            Assert.That(trail.Progress(51), Is.EqualTo(10f));
            Assert.That(trail.NextLevel(0), Is.EqualTo(1));
            Assert.That(trail.NextLevel(23), Is.EqualTo(24));
            Assert.That(trail.NextLevel(51), Is.EqualTo(51), "the last once all are won");
            Assert.That(trail.Done(50), Is.False);
            Assert.That(trail.Done(51), Is.True);
        }

        [Test]
        public void TheTimer_CountsToTheSeasonsEnd_InItsWindow_ElseToTheNextMonday()
        {
            Assert.That(HeartWeekLook.EndsAt(new DateTime(2027, 2, 10, 15, 0, 0)), Is.EqualTo(HeartWeekLook.Ends));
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
        public void ThePage_StacksTheHeaderTheBarAndTheButtons_InTheSafeArea_OnEveryPhone()
        {
            foreach (var phone in Phones)
            {
                HeartWeekRegions r = Page(phone);
                string on = phone.Width + "x" + phone.Height;
                foreach (Box b in new[] { r.Info, r.Close, r.Logo, r.Timer, r.Bar, r.Test, r.Level })
                {
                    Assert.That(b.Within(r.Safe), Is.True, on);
                }

                Assert.That(r.Info.Right, Is.LessThanOrEqualTo(r.Logo.Left), on);
                Assert.That(r.Logo.Right, Is.LessThanOrEqualTo(r.Close.Left), on);
                Assert.That(r.Timer.Bottom, Is.LessThan(r.Bar.Top), on);
                Assert.That(r.Bar.Bottom, Is.LessThan(r.Test.Top), on);
                Assert.That(r.Test.Bottom, Is.LessThan(r.Level.Top), on);
                Assert.That(r.Scale, Is.EqualTo(phone.Width / HeartWeekMap.Width).Within(1e-5f), on);
                Box map = HeartWeekLook.MapArea(r);
                Assert.That(map.Top, Is.EqualTo(r.Test.Bottom).Within(1e-3f), on);
                Assert.That(map.Bottom, Is.EqualTo(r.Level.Top).Within(1e-3f), on);
            }
        }

        [Test]
        public void TheView_RunsFromTheMapsBottom_ToJustPastItsTop_SoTheGrandChestComesClearOfTheHeader()
        {
            foreach (var phone in Phones)
            {
                HeartWeekRegions r = Page(phone);
                string on = phone.Width + "x" + phone.Height;
                float max = HeartWeekLook.MaxView(r);
                Assert.That(HeartWeekLook.Clamp(r, -100f), Is.EqualTo(0f), on);
                Assert.That(HeartWeekLook.Clamp(r, 1e6f), Is.EqualTo(max), on);
                Assert.That(HeartWeekLook.TileBox(r, 0f, HeartWeekMap.Tiles - 1).Bottom, Is.EqualTo(r.Screen.Bottom).Within(1e-2f), "the map's bottom on the screen's bottom at the start, " + on);
                Assert.That(HeartWeekLook.TileBox(r, max, 0).Top, Is.GreaterThanOrEqualTo(r.Screen.Top - 1e-2f), "at most past the top, " + on);

                Box map = HeartWeekLook.MapArea(r);
                Box grand = HeartWeekLook.ChestBox(r, max, HeartWeekMap.ChestCount - 1);
                Assert.That(grand.Top, Is.GreaterThanOrEqualTo(map.Top - 1e-2f), "the grand chest under the header at the top, " + on);
                Assert.That(grand.Bottom, Is.LessThan(map.Bottom), on);
                Assert.That(HeartWeekLook.Focus(r, HeartWeekMap.ChestCount - 1), Is.EqualTo(max).Within(1e-2f), on);

                for (int chest = 0; chest < HeartWeekMap.ChestCount; chest++)
                {
                    float view = HeartWeekLook.Focus(r, chest);
                    Assert.That(view, Is.InRange(0f, max), on);
                    Box box = HeartWeekLook.ChestBox(r, view, chest);
                    Assert.That(box.Top >= map.Top - 1e-2f && box.Bottom <= map.Bottom + 1e-2f, Is.True, "chest " + chest + " in the map's taps when focused, " + on);
                }
            }
        }

        [Test]
        public void TheChests_ClimbTheMap_FromTheBottom_TheGrandOneAtTheTop()
        {
            IReadOnlyList<HeartWeekSpot> chests = HeartWeekMap.Chests;
            Assert.That(chests.Count, Is.EqualTo(10));
            for (int i = 1; i < chests.Count; i++)
            {
                Assert.That(chests[i].YFromBottom, Is.GreaterThan(chests[i - 1].YFromBottom));
            }

            Assert.That(chests.All(c => c.X > 0f && c.X < HeartWeekMap.Width && c.YFromBottom > 0f && c.YFromBottom < HeartWeekMap.Height), Is.True);
            Assert.That(chests[chests.Count - 1].Width, Is.GreaterThan(chests[0].Width), "the grand chest bigger");
            Assert.That(HeartWeekMap.Tile(0), Is.EqualTo("heartweek-map-1.jpg"));
            Assert.That(HeartWeekMap.Cloud(4), Is.EqualTo("heartweek-cloud-5"));
        }

        [Test]
        public void TheTooltip_StandsOverItsChest_OrUnderIt_UnderTheHeader_InTheSafeArea()
        {
            HeartWeekRegions r = Page(Phones[0]);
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
            Assert.That(HeartWeekLook.Ease(0f, 0.35f, 0.8f), Is.EqualTo(0f));
            Assert.That(HeartWeekLook.Ease(2f, 0.35f, 0.8f), Is.EqualTo(1f));
        }

        [Test]
        public void TheClouds_DriftSlowlyAcross_AndComeBackRound()
        {
            Assert.That(HeartWeekLook.Clouds.Count, Is.GreaterThanOrEqualTo(8));
            foreach (HeartWeekLook.Cloud c in HeartWeekLook.Clouds)
            {
                Assert.That(Math.Abs(c.Speed), Is.InRange(1f, 40f), "slowly: map pixels a second");
                HeartWeekPose a = HeartWeekLook.CloudAt(c, 0f), b = HeartWeekLook.CloudAt(c, 0.1f);
                Assert.That(Math.Abs(b.X - a.X), Is.LessThan(5f), "smoothly");
                Assert.That(Math.Abs(b.Y - a.Y), Is.LessThan(2f));
                float span = HeartWeekMap.Width + c.Width;
                HeartWeekPose round = HeartWeekLook.CloudAt(c, span / Math.Abs(c.Speed));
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
                    HeartWeekPose pose = HeartWeekLook.BalloonAt(b, i, t);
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
                    HeartWeekPose pose = HeartWeekLook.HeartsAt(i, t);
                    Assert.That(Math.Abs(pose.X - x), Is.LessThanOrEqualTo(8.01f));
                    Assert.That(Math.Abs(pose.Y - y), Is.LessThanOrEqualTo(16.01f));
                    Assert.That(Math.Abs(pose.Degrees), Is.LessThanOrEqualTo(4.01f));
                }
            }
        }
    }
}
