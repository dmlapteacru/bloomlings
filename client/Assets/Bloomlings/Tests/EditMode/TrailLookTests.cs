using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The page every trail event shares (<see cref="TrailLook"/>), over each event's own map on several phones: its regions, the view's
    /// limits (the grand stop coming clear of the header at the top), the stops in the map's taps, the eased motions and what a stop
    /// holds as its tooltip shows it. A new event adds its map to <see cref="Maps"/>.
    /// </summary>
    public class TrailLookTests
    {
        private static readonly (string Name, TrailMap Map, TrailPlan Plan)[] Maps =
        {
            ("heartweek", HeartWeekMap.Map, TrailPlans.HeartWeek), ("eggtrail", EggTrailLook.Map, TrailPlans.EggTrail),
        };

        private static readonly (float Width, float Height, Insets Insets)[] Phones =
        {
            (1080f, 2340f, new Insets(110f, 63f)),
            (1080f, 1920f, new Insets(0f, 0f)),
            (1080f, 2520f, new Insets(120f, 60f)),
            (1440f, 3200f, new Insets(140f, 80f)),
        };

        private static IEnumerable<(string On, TrailRegions Page)> Pages()
        {
            foreach ((string name, TrailMap map, _) in Maps)
            {
                foreach ((float width, float height, Insets insets) in Phones)
                {
                    yield return (name + " on " + width + "x" + height, TrailLook.Page(map, new Box(0f, 0f, width, height),
                        ScreenLayout.SafeArea(width, height, insets), DesignTokens.ScaleFor(width, height)));
                }
            }
        }

        [Test]
        public void EveryMap_HasAPlaceForEachStop_ClimbingFromTheBottom_TheGrandOneTheHighest()
        {
            foreach ((string name, TrailMap map, TrailPlan plan) in Maps)
            {
                Assert.That(map.Stops.Count, Is.EqualTo(plan.Stops), name);
                for (int i = 1; i < map.Stops.Count; i++)
                {
                    Assert.That(map.Stops[i].YFromBottom, Is.GreaterThan(map.Stops[i - 1].YFromBottom), name + " stop " + i);
                }

                Assert.That(map.Stops.All(s => s.X > 0f && s.X < map.Width && s.YFromBottom > 0f && s.YFromBottom < map.Height), Is.True, name);
                Assert.That(map.TileHeight * map.Tiles.Count, Is.EqualTo(map.Height), name);
            }

            Assert.Throws<ArgumentException>(() => new TrailMap(10f, 10f, Array.Empty<string>(), (1, 1), new[] { default(TrailSpot) }));
            Assert.Throws<ArgumentException>(() => new TrailMap(10f, 10f, new[] { "tile" }, (1, 1), Array.Empty<TrailSpot>()));
        }

        [Test]
        public void ThePage_StacksTheHeaderTheBarAndTheButtons_InTheSafeArea_OnEveryPhone()
        {
            foreach ((string on, TrailRegions r) in Pages())
            {
                foreach (Box b in new[] { r.Info, r.Close, r.Logo, r.Timer, r.Bar, r.Test, r.Level })
                {
                    Assert.That(b.Within(r.Safe), Is.True, on);
                }

                Assert.That(r.Info.Right, Is.LessThanOrEqualTo(r.Logo.Left), on);
                Assert.That(r.Logo.Right, Is.LessThanOrEqualTo(r.Close.Left), on);
                Assert.That(r.Timer.Bottom, Is.LessThan(r.Bar.Top), on);
                Assert.That(r.Bar.Bottom, Is.LessThan(r.Test.Top), on);
                Assert.That(r.Test.Bottom, Is.LessThan(r.Level.Top), on);
                Assert.That(r.Scale, Is.EqualTo(r.Screen.Width / r.Map.Width).Within(1e-5f), on);
                Box map = TrailLook.MapArea(r);
                Assert.That(map.Top, Is.EqualTo(r.Test.Bottom).Within(1e-3f), on);
                Assert.That(map.Bottom, Is.EqualTo(r.Level.Top).Within(1e-3f), on);
            }
        }

        [Test]
        public void TheView_RunsFromTheMapsBottom_ToJustPastItsTop_SoTheGrandStopComesClearOfTheHeader()
        {
            foreach ((string on, TrailRegions r) in Pages())
            {
                float max = TrailLook.MaxView(r);
                Assert.That(TrailLook.Clamp(r, -100f), Is.EqualTo(0f), on);
                Assert.That(TrailLook.Clamp(r, 1e6f), Is.EqualTo(max), on);
                Assert.That(TrailLook.TileBox(r, 0f, r.Map.Tiles.Count - 1).Bottom, Is.EqualTo(r.Screen.Bottom).Within(1e-2f), "the map's bottom on the screen's bottom at the start, " + on);
                Assert.That(TrailLook.TileBox(r, max, 0).Top, Is.GreaterThanOrEqualTo(r.Screen.Top - 1e-2f), "at most past the top, " + on);

                Box map = TrailLook.MapArea(r);
                Box grand = TrailLook.StopBox(r, max, r.Map.Last);
                Assert.That(grand.Top, Is.GreaterThanOrEqualTo(map.Top - 1e-2f), "the grand stop under the header at the top, " + on);
                Assert.That(grand.Bottom, Is.LessThan(map.Bottom), on);
                Assert.That(TrailLook.Focus(r, r.Map.Last), Is.EqualTo(max).Within(1e-2f), on);

                for (int stop = 0; stop < r.Map.Stops.Count; stop++)
                {
                    float view = TrailLook.Focus(r, stop);
                    Assert.That(view, Is.InRange(0f, max), on);
                    Box box = TrailLook.StopBox(r, view, stop);
                    Assert.That(box.Top >= map.Top - 1e-2f && box.Bottom <= map.Bottom + 1e-2f, Is.True, "stop " + stop + " in the map's taps when focused, " + on);
                }
            }
        }

        [Test]
        public void TheTiles_LieOneUnderTheOther_AndTheScreenIsCovered()
        {
            foreach ((string on, TrailRegions r) in Pages())
            {
                for (int i = 1; i < r.Map.Tiles.Count; i++)
                {
                    Assert.That(TrailLook.TileBox(r, 500f, i).Top, Is.EqualTo(TrailLook.TileBox(r, 500f, i - 1).Bottom).Within(1e-2f), on);
                }

                Assert.That(TrailLook.TileBox(r, 0f, 0).Left, Is.EqualTo(r.Screen.Left), on);
                Assert.That(TrailLook.TileBox(r, 0f, 0).Right, Is.EqualTo(r.Screen.Right).Within(1e-2f), on);
            }
        }

        [Test]
        public void AMotion_StartsAndEndsStill_AndNeverGoesBack()
        {
            Assert.That(TrailLook.Ease(0f, 0.35f, 0.8f), Is.EqualTo(0f));
            Assert.That(TrailLook.Ease(2f, 0.35f, 0.8f), Is.EqualTo(1f));
            float last = 0f;
            for (float t = 0f; t < 1.4f; t += 0.02f)
            {
                float now = TrailLook.Ease(t, 0.35f, 0.8f);
                Assert.That(now, Is.GreaterThanOrEqualTo(last));
                last = now;
            }
        }

        [Test]
        public void WhatAStopHolds_IsShownCoinsFirst_ThenTheChargesInOneOrder()
        {
            var chest = new MakeoverChest(75, new Bloomlings.Client.Services.Save.BoosterGrant(3, 0, 1, 2), Array.Empty<string>());
            IReadOnlyList<HeartWeekPrize> prizes = TrailLook.Prizes(chest);
            Assert.That(prizes.Select(p => (p.Booster, p.Amount)), Is.EqualTo(new (string?, int)[] { (null, 75), ("return", 1), ("extra_slot", 3), ("bloom_burst", 2) }));
            Assert.That(TrailLook.Prizes(chest with { Coins = 0 })[0].Coins, Is.False, "no coins, no coins shown");
        }
    }
}
