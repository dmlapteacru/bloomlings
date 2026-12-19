using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>Treasure Trail's page (the owner's pack "V5 Light" of 2026-12-19): the brief's projection, the board's transform, the page on phones and a tablet, the map's marker and dashes, its pictures.</summary>
    public class TreasureTrailLookTests
    {
        private static IEnumerable<(TreasureRegions R, Box Safe)> Pages()
        {
            foreach ((float w, float h, float top, float bottom) in new[] { (1080f, 2340f, 110f, 63f), (1080f, 1920f, 63f, 0f), (1080f, 2520f, 120f, 66f), (1536f, 2048f, 48f, 32f) })
            {
                var screen = new Box(0f, 0f, w, h);
                var safe = new Box(0f, top, w, h - bottom);
                yield return (TreasureTrailLook.Page(screen, safe, w / 1080f), safe);
            }
        }

        [Test]
        public void ThePoint_IsTheBriefsFormula()
        {
            var route = new TreasureExpedition();
            for (int n = 0; n <= 20; n++)
            {
                foreach (float p in new[] { 0f, 0.4f, 3f, 7.5f })
                {
                    float d = n - p, k = Math.Min(1f, Math.Max(0f, d / 10f));
                    double y = d < 0f ? 650.0 - (105.0 * d) : 650.0 - (490.0 * (1.0 - Math.Pow(1.0 - k, 2.1)));
                    double w = Math.Min(189.0, 150.0 - (10.9 * d));
                    double x = 256.0 + ((TreasureTrailLook.PathX(route, n) - 256.0) * (1.0 - (0.59 * k)));
                    TreasureCellPose c = TreasureTrailLook.Point(route, n, p);
                    Assert.That(c.Y, Is.EqualTo((float)y).Within(1e-3f), n + " at " + p);
                    Assert.That(c.W, Is.EqualTo((float)w).Within(1e-3f));
                    Assert.That(c.X, Is.EqualTo((float)x).Within(1e-3f));
                }
            }

            Assert.That(TreasureTrailLook.Point(route, 5, 5f).Y, Is.EqualTo(650f), "Twig's cell on the line");
            Assert.That(TreasureTrailLook.PathX(route, 3), Is.EqualTo(256f - 18f), "the offsets of the first region");
            Assert.That(TreasureTrailLook.PathX(route, 23), Is.EqualTo(256f + 18f), "their sign turned in the next");
            Assert.That(TreasureTrailLook.PathX(route, 20), Is.EqualTo(256f), "a chest's cell in the middle");
            TreasureCellPose left = TreasureTrailLook.Point(route, 9, TreasureBranch.Left, 8f), right = TreasureTrailLook.Point(route, 9, TreasureBranch.Right, 8f);
            Assert.That(left.Y == right.Y && right.X - left.X > left.W, Is.True, "a fork's two cells side by side, apart");
        }

        [Test]
        public void TheHop_TakesItsTime_RisesInAnArc_AndSquashes()
        {
            Assert.That(TreasureTrailLayout.HopSeconds, Is.EqualTo(0.59f));
            Assert.That(TreasureTrailLook.HopShare(0f), Is.EqualTo(0f));
            Assert.That(TreasureTrailLook.HopShare(TreasureTrailLayout.HopSeconds), Is.EqualTo(1f));
            Assert.That(TreasureTrailLook.HopLift(TreasureTrailLayout.HopSeconds / 2f), Is.EqualTo(1f).Within(1e-4f));
            Assert.That(TreasureTrailLook.HopSquash(-1f, TreasureTrailLook.LandSquashSeconds / 2f), Is.GreaterThan(0f), "the landing squash");
            (float bob, float roll) = TreasureTrailLook.Ship(TreasureTrailLayout.ShipPeriod / 4f);
            Assert.That(Math.Abs(bob) <= 2f + 1e-4f && Math.Abs(roll) <= 1.5f + 1e-4f, Is.True);
            Assert.That(TreasureTrailLook.HasShip("Bay") && TreasureTrailLook.HasShip("Cove") && !TreasureTrailLook.HasShip("Moon"), Is.True, "the ship in the day's regions only");
            Assert.That(TreasureTrailLook.Revealed(6, 0) && !TreasureTrailLook.Revealed(7, 0), Is.True, "six cells ahead shown");
        }

        [Test]
        public void TheBoard_CoversTheScreen_AndThePageKeepsItsControlsInTheSafeArea()
        {
            foreach ((TreasureRegions r, Box safe) in Pages())
            {
                string at = safe.ToString();
                TreasureWorld w = r.World;
                Assert.That(w.X(0f) <= r.Screen.Left + 0.5f && w.X(512f) >= r.Screen.Right - 0.5f, Is.True, at + ": covers across");
                Assert.That(w.Y(0f) <= r.Screen.Top + 0.5f && w.Y(1024f) >= r.Screen.Bottom - 0.5f, Is.True, at + ": covers down");
                foreach (Box b in new[] { r.Info, r.Close, r.Logo, r.Timer, r.Scroll, r.Roll, r.Count })
                {
                    Assert.That(b.Within(safe), Is.True, at + " " + b);
                }

                Assert.That(r.Info.Right < r.Logo.Left && r.Logo.Right < r.Close.Left && r.Logo.Bottom < r.Timer.Top + 1f, Is.True, at + ": info, the logo, close; the timer under");
                Assert.That(r.Scroll.Right < r.Roll.Left && r.Roll.Right < r.Count.Left, Is.True, at + ": the scroll, Roll, the dice");
                float line = w.Y(TreasureTrailLook.LineY);
                Assert.That(line > r.Timer.Bottom && line < r.Roll.Top, Is.True, at + ": Twig between the header and the bottom row");
                TreasureMapRegions m = TreasureTrailLook.Map(safe);
                Assert.That(m.Parchment.Within(safe) && m.Close.Within(m.Parchment) && m.Count.Within(m.Parchment), Is.True, at + ": the map on the safe area");
            }
        }

        [Test]
        public void TheMarker_SitsOnTheCurrentSegment_ByItsArcLength()
        {
            var route = new TreasureExpedition();
            (int segment, float fraction) = TreasureTrailLook.MarkerPlace(route, 32, false);
            Assert.That(segment == 1 && Math.Abs(fraction - 0.6f) < 1e-5f, Is.True, "32 / 60: 60% from the first island to the second");
            Assert.That(TreasureTrailLook.MarkerPlace(route, 0, false), Is.EqualTo((0, 0f)), "the start");
            Assert.That(TreasureTrailLook.MarkerPlace(route, 20, false), Is.EqualTo((0, 1f)), "at the first island before its Claim");
            Assert.That(TreasureTrailLook.MarkerPlace(route, 20, true), Is.EqualTo((1, 0f)), "after it, the next segment's start");
            Assert.That(TreasureTrailLook.MarkerPlace(route, 60, true), Is.EqualTo((2, 1f)), "the end");
            for (int s = 0; s < 3; s++)
            {
                (float x0, float y0) = TreasureTrailLook.Marker(s, 0f);
                (float x1, float y1) = TreasureTrailLook.Marker(s, 1f);
                float[] c = TreasureTrailLayout.Curves;
                Assert.That(Math.Abs(x0 - c[s * 8]) < 0.01f && Math.Abs(y0 - c[(s * 8) + 1]) < 0.01f, Is.True, "the curve's start");
                Assert.That(Math.Abs(x1 - c[(s * 8) + 6]) < 0.01f && Math.Abs(y1 - c[(s * 8) + 7]) < 0.01f, Is.True, "its end");

                // Equal arc: the half-way point splits the curve's length in two.
                (float hx, float hy) = TreasureTrailLook.Marker(s, 0.5f);
                float first = Length(s, 0f, Param(s, hx, hy)), whole = TreasureTrailLook.ArcLength(s);
                Assert.That(first, Is.EqualTo(whole / 2f).Within(whole * 0.01f));
            }
        }

        [Test]
        public void TheDashes_AreTenUnitsWithEightBetween_AlongEachCurve()
        {
            float[] d = TreasureTrailLook.Dashes;
            Assert.That(d.Length % 6, Is.EqualTo(0));
            int expected = 0;
            for (int s = 0; s < 3; s++)
            {
                expected += (int)Math.Ceiling(TreasureTrailLook.ArcLength(s) / (TreasureTrailLook.Dash + TreasureTrailLook.Gap));
            }

            Assert.That(d.Length / 6, Is.EqualTo(expected), "one dash every 18 units of arc");
            int full = 0;
            for (int i = 0; i < d.Length; i += 6)
            {
                float a = Dist(d[i], d[i + 1], d[i + 2], d[i + 3]) + Dist(d[i + 2], d[i + 3], d[i + 4], d[i + 5]);
                Assert.That(a, Is.LessThanOrEqualTo(TreasureTrailLook.Dash + 0.05f));
                if (a > TreasureTrailLook.Dash - 0.3f)
                {
                    full++;
                }
            }

            Assert.That(full, Is.GreaterThanOrEqualTo((d.Length / 6) - 3), "every dash 10 long but the curves' last");
            Assert.That(Dist(d[4], d[5], d[6], d[7]), Is.EqualTo(TreasureTrailLook.Gap).Within(0.3f), "8 units between");
            Assert.That(TreasureTrailLook.DashWidth, Is.EqualTo(5f));
        }

        [Test]
        public void TheOwnersPictures_AreInTheDecorFolder_WithTheirSlotsAndRecords()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder);
            string notices = File.ReadAllText(Path.Combine(Application.dataPath, "..", "THIRD_PARTY_NOTICES.md"));
            string source = File.ReadAllText(Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "SOURCE.md"));
            var pictures = new List<(string, string)>();
            foreach (TreasureRegion region in TreasureTrailConfig.Regions)
            {
                pictures.Add((OwnerPictures.TreasureSea(region.Id), OwnerPictures.TreasureSeaFile(region.Id)));
                pictures.Add((OwnerPictures.TreasureIsland(region.Id), OwnerPictures.TreasureIsland(region.Id) + ".png"));
                pictures.Add((OwnerPictures.TreasureMini(region.Id), OwnerPictures.TreasureMini(region.Id) + ".png"));
            }

            var names = new List<string>
            {
                OwnerPictures.TreasureBubble, OwnerPictures.TreasureLogo, OwnerPictures.TreasureShore, OwnerPictures.TreasureShip, OwnerPictures.TreasurePlatform,
                OwnerPictures.TreasureBridge, OwnerPictures.TreasureDie, OwnerPictures.TreasureFog, OwnerPictures.TreasureScroll, OwnerPictures.TreasureUnknown,
                OwnerPictures.TreasureParchment, OwnerPictures.TreasureMarker, OwnerPictures.TreasureCross,
            };
            names.AddRange(Enumerable.Range(1, 4).Select(OwnerPictures.TreasureFace));
            names.AddRange(new[] { "idle", "wave", "jump", "joy" }.Select(OwnerPictures.TreasureTwig));
            foreach (TreasureChestTier tier in Enum.GetValues(typeof(TreasureChestTier)))
            {
                names.Add(OwnerPictures.TreasureChest(tier, false));
                names.Add(OwnerPictures.TreasureChest(tier, true));
            }

            pictures.AddRange(names.Select(n => (n, n + ".png")));
            Assert.That(pictures.Count, Is.EqualTo(36), "the pack's 36 pictures");
            Assert.That(pictures.Select(p => p.Item2).Distinct().Count(), Is.EqualTo(36));
            foreach ((string picture, string file) in pictures)
            {
                Assert.That(File.Exists(Path.Combine(folder, file)), Is.True, file);
                Assert.That(notices, Does.Contain("| `client/Assets/Bloomlings/Art/Decor/Resources/Decor/" + file + "` |"), file);
                Assert.That(source, Does.Contain("| `" + file + "` |"), file);
                Assert.That(AssetSlots.Has(OwnerPictures.SlotOf(picture)), Is.True, picture);
            }

            Assert.That(OwnerPictures.SlotOf(OwnerPictures.TreasureBubble), Is.EqualTo("ui.home.bubble.treasure"));
        }

        private static float Dist(float x0, float y0, float x1, float y1) => (float)Math.Sqrt(((x1 - x0) * (x1 - x0)) + ((y1 - y0) * (y1 - y0)));

        /// <summary>The curve's parameter nearest a point (a fine search).</summary>
        private static float Param(int s, float x, float y)
        {
            float best = 0f, d = float.MaxValue;
            for (int i = 0; i <= 4000; i++)
            {
                float t = i / 4000f;
                (float px, float py) = TreasureTrailLook.Bezier(s, t);
                float e = Dist(px, py, x, y);
                if (e < d)
                {
                    d = e;
                    best = t;
                }
            }

            return best;
        }

        /// <summary>The curve's length between two parameters, finely summed.</summary>
        private static float Length(int s, float t0, float t1)
        {
            float sum = 0f;
            (float px, float py) = TreasureTrailLook.Bezier(s, t0);
            for (int i = 1; i <= 2000; i++)
            {
                (float x, float y) = TreasureTrailLook.Bezier(s, t0 + ((t1 - t0) * i / 2000f));
                sum += Dist(px, py, x, y);
                px = x;
                py = y;
            }

            return sum;
        }
    }
}
