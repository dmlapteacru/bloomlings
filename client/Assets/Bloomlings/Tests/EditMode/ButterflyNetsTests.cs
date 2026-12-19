using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>Butterfly Catch's own twelve nets (the owner's word of 2026-12-19): their shapes, what they catch and their pictures.</summary>
    public class ButterflyNetsTests
    {
        private static IEnumerable<NetShape> Shapes => Enum.GetValues(typeof(NetShape)).Cast<NetShape>();

        [Test]
        public void EveryOutline_IsClosed_Clockwise_AndInItsBounds()
        {
            Assert.That(Shapes.Count(), Is.EqualTo(12));
            foreach (NetShape shape in Shapes)
            {
                IReadOnlyList<(float X, float Y)> o = ButterflyNets.Outline(shape);
                Assert.That(o.Count, Is.GreaterThanOrEqualTo(3), shape.ToString());
                Assert.That(o[0], Is.Not.EqualTo(o[o.Count - 1]), shape + ": closed without repeating its first point");
                Assert.That(Signed(o), Is.GreaterThan(0.0), shape + ": clockwise on the screen (y down)");
                Assert.That(ButterflyNets.Area(shape), Is.InRange(55000f, 95000f), shape + ": its catching area");
                Assert.That(ButterflyNets.Area(shape), Is.EqualTo((float)Signed(o)).Within(1f));
                Assert.That(o.All(p => Math.Abs(p.X) <= 290f && Math.Abs(p.Y) <= 260f), Is.True, shape + ": within 290 × 260 of its centre");
                (float hw, float hh) = ButterflyNets.Extent(shape);
                Assert.That(hw, Is.EqualTo(o.Max(p => Math.Abs(p.X))).Within(1e-3f), shape.ToString());
                Assert.That(hh, Is.EqualTo(o.Max(p => Math.Abs(p.Y))).Within(1e-3f), shape.ToString());
                Assert.That(ButterflyNets.Contains(shape, 0f, 0f), Is.True, shape + ": its centre catches");
                Assert.That(ButterflyNets.Outline(shape), Is.SameAs(o), "the same list every call");
            }
        }

        [Test]
        public void TheShapes_HaveTheirSizes()
        {
            Assert.That(Near(ButterflyNets.Extent(NetShape.Circle), (168f, 168f)), Is.True);
            Assert.That(Near(ButterflyNets.Extent(NetShape.Oval), (219f, 109f)), Is.True);
            Assert.That(Near(ButterflyNets.Extent(NetShape.Capsule), (260f, 75f)), Is.True);
            Assert.That(Near(ButterflyNets.Extent(NetShape.Cross), (190f, 190f)), Is.True);
            Assert.That(ButterflyNets.Extent(NetShape.Hexagon).HalfWidth, Is.EqualTo(180f).Within(0.01f));
            Assert.That(ButterflyNets.Area(NetShape.Circle), Is.EqualTo((float)(Math.PI * 168 * 168)).Within(150f));
            Assert.That(ButterflyNets.Area(NetShape.Cross), Is.EqualTo((2f * 380f * 130f) - (130f * 130f)).Within(1f));
            Assert.That(ButterflyNets.Area(NetShape.Corner), Is.EqualTo((300f * 130f) + (170f * 130f)).Within(1f));

            // The hexagon's top is flat; the star's top point is up; the heart's point is down.
            IReadOnlyList<(float X, float Y)> hex = ButterflyNets.Outline(NetShape.Hexagon);
            Assert.That(hex.Count(p => Math.Abs(p.Y - hex.Min(q => q.Y)) < 0.01f), Is.EqualTo(2), "a flat top");
            (float X, float Y) top = ButterflyNets.Outline(NetShape.Star).OrderBy(p => p.Y).First();
            Assert.That(Math.Abs(top.X), Is.LessThan(1f));
            Assert.That(top.Y, Is.LessThan(-200f).And.GreaterThan(-220f), "a point up, slightly rounded");
            (float X, float Y) bottom = ButterflyNets.Outline(NetShape.Heart).OrderByDescending(p => p.Y).First();
            Assert.That(Math.Abs(bottom.X), Is.LessThan(1f), "the heart's point down the middle");

            // His three polygon nets catch exactly as before: his corners at 0.76 about his picture's centre.
            Assert.That(ButterflyNets.Contains(NetShape.Square, 152.7f, -152.7f), Is.True);
            Assert.That(ButterflyNets.Contains(NetShape.Square, 152.9f, 0f), Is.False);
            Assert.That(ButterflyNets.Contains(NetShape.Diamond, 0f, -193f), Is.True);
            Assert.That(ButterflyNets.Contains(NetShape.Diamond, 0f, -193.2f), Is.False);
            Assert.That(ButterflyNets.Contains(NetShape.Triangle, 0f, -160.3f), Is.True);
            Assert.That(ButterflyNets.Contains(NetShape.Triangle, 0f, -160.4f), Is.False);
            Assert.That(ButterflyNets.Contains(NetShape.Triangle, 191.4f, 160.3f), Is.True);
            Assert.That(ButterflyNets.Contains(NetShape.Triangle, 0f, 160.4f), Is.False);
        }

        [Test]
        public void Contains_AgreesWithTheOutline_JustInsideAndJustOutsideEveryEdge()
        {
            foreach (NetShape shape in Shapes)
            {
                IReadOnlyList<(float X, float Y)> o = ButterflyNets.Outline(shape);
                int tested = 0;
                for (int i = 0; i < o.Count; i++)
                {
                    (float ax, float ay) = o[i];
                    (float bx, float by) = o[(i + 1) % o.Count];
                    float len = (float)Math.Sqrt(((bx - ax) * (bx - ax)) + ((by - ay) * (by - ay)));
                    if (len < 1e-3f)
                    {
                        continue;
                    }

                    // Clockwise with y down: the inside is on the right of the way, (-vy, vx).
                    float nx = -(by - ay) / len, ny = (bx - ax) / len;
                    float mx = (ax + bx) / 2f, my = (ay + by) / 2f;
                    foreach ((float off, bool inside) in new[] { (1f, true), (-1f, false) })
                    {
                        float px = mx + (nx * off), py = my + (ny * off);
                        if (Distance(o, px, py) < 0.9f || Crosses(o, i, mx, my, px, py))
                        {
                            continue; // a probe that came near or across another stretch of the outline (the heart's notch)
                        }

                        Assert.That(ButterflyNets.Contains(shape, px, py), Is.EqualTo(inside), $"{shape} edge {i} {(inside ? "inside" : "outside")}");
                        tested++;
                    }

                    Assert.That(ButterflyNets.Contains(shape, mx, my) || shape == NetShape.Circle || shape == NetShape.Oval, Is.True, $"{shape}: the edge counts as inside");
                }

                Assert.That(tested, Is.GreaterThan(o.Count), shape.ToString());
                (float hw, float hh) = ButterflyNets.Extent(shape);
                Assert.That(ButterflyNets.Contains(shape, hw + 1f, 0f) || ButterflyNets.Contains(shape, 0f, hh + 1f), Is.False, shape + ": nothing past its extent");
            }

            // The polygon's sampled curves stay within half a unit of the exact ellipse.
            foreach (NetShape round in new[] { NetShape.Circle, NetShape.Oval })
            {
                IReadOnlyList<(float X, float Y)> o = ButterflyNets.Outline(round);
                for (int i = 0; i < o.Count; i++)
                {
                    (float X, float Y) a = o[i], b = o[(i + 1) % o.Count];
                    Assert.That(ButterflyNets.Contains(round, (a.X + b.X) / 2f, (a.Y + b.Y) / 2f), Is.True);
                    float mx = (a.X + b.X) / 2f, my = (a.Y + b.Y) / 2f, k = 1f + (0.5f / (float)Math.Sqrt((mx * mx) + (my * my)));
                    Assert.That(ButterflyNets.Contains(round, mx * k, my * k), Is.False, "the polygon within half a unit of the curve");
                }
            }
        }

        [Test]
        public void TheQueue_HasAllTwelve_TheCircleFirst()
        {
            Assert.That(ButterflyNets.Queue.Count, Is.EqualTo(12));
            Assert.That(ButterflyNets.Queue.Distinct().Count(), Is.EqualTo(12));
            Assert.That(ButterflyNets.Queue, Is.EquivalentTo(Shapes));
            Assert.That(ButterflyNets.At(0), Is.EqualTo(NetShape.Circle));
            Assert.That(ButterflyNets.At(12), Is.EqualTo(NetShape.Circle));
            Assert.That(ButterflyNets.At(-1), Is.EqualTo(NetShape.Flower));
        }

        [Test]
        public void TheHoops_HaveTheirOwnColours()
        {
            Assert.That(Shapes.Select(ButterflyNetArt.Hoop).Distinct().Count(), Is.EqualTo(12));
            Assert.That(ButterflyNetArt.Hoop(NetShape.Circle), Is.EqualTo(DesignTokens.Colors.All["minigame.butterfly.net.circle"]));
            Assert.That(ButterflyNetArt.Hoop(NetShape.Flower), Is.EqualTo(DesignTokens.Colors.All["minigame.butterfly.net.flower"]));
            Assert.That(ButterflyNetArt.Hoop(NetShape.Oval).Hex, Is.EqualTo("#04E7A0"), "his oval's colour");
        }

        [Test]
        public void TheHandle_MeetsTheHoop_WithHoopToBothSides()
        {
            foreach (NetShape shape in Shapes)
            {
                float x = ButterflyNetArt.HandleX(shape), top = ButterflyNetArt.HandleTop(shape);
                Assert.That(top, Is.GreaterThan(60f), shape.ToString());
                Assert.That(ButterflyNets.Contains(shape, x, top - 1f), Is.True, shape + ": just above it is the net");
                Assert.That(ButterflyNets.Contains(shape, x, top + 1f), Is.False, shape + ": just below it is the handle");
                Assert.That(Distance(ButterflyNets.Outline(shape), x, top), Is.LessThan(0.01f), shape + ": on the hoop's middle line");

                // The handle's foot (the owner's ferrule, about 78 units wide) has the hoop over it on both sides.
                foreach (float side in new[] { -ButterflyNetArt.HandleClearance, ButterflyNetArt.HandleClearance })
                {
                    Assert.That(ButterflyNets.Contains(shape, x + side, top - 100f), Is.True, $"{shape}: the hoop {side} units beside the handle");
                }
            }

            Assert.That(ButterflyNetArt.HandleX(NetShape.Circle), Is.EqualTo(0f));
            Assert.That(ButterflyNetArt.HandleTop(NetShape.Circle), Is.EqualTo(168f).Within(0.01f));
            Assert.That(ButterflyNetArt.HandleX(NetShape.Star), Is.EqualTo(0f));
            Assert.That(ButterflyNetArt.HandleTop(NetShape.Star), Is.EqualTo(105f).Within(0.5f), "the notch between its lower points");
            Assert.That(ButterflyNetArt.HandleX(NetShape.Cross), Is.EqualTo(0f));
            Assert.That(ButterflyNetArt.HandleX(NetShape.Triangle), Is.EqualTo(0f).Within(0.01f));

            // The corner's upright arm runs from 119.3 left of the centre to 10.7 right of it: the handle stands under its middle.
            Assert.That(ButterflyNetArt.HandleX(NetShape.Corner), Is.EqualTo(-54.26f).Within(0.05f));
            Assert.That(ButterflyNetArt.HandleTop(NetShape.Corner), Is.EqualTo(180.74f).Within(0.05f));
        }

        [Test]
        public void TheGamesShapes_FollowTheirFormulas()
        {
            // The flower: r(θ) = 160 + 28 cos 6θ, a petal's tip at 188 on the right, a notch at 132 straight down.
            Assert.That(ButterflyNets.Contains(NetShape.Flower, 187.5f, 0f), Is.True);
            Assert.That(ButterflyNets.Contains(NetShape.Flower, 188.5f, 0f), Is.False);
            Assert.That(ButterflyNets.Contains(NetShape.Flower, 0f, 131.5f), Is.True, "the notch");
            Assert.That(ButterflyNets.Contains(NetShape.Flower, 0f, 132.5f), Is.False, "the notch");

            // The heart: about 360 × 330.
            (float hw, float hh) = ButterflyNets.Extent(NetShape.Heart);
            Assert.That(hw, Is.EqualTo(180f).Within(2f));
            Assert.That(hh, Is.EqualTo(165f).Within(2f));

            // The star: its inner notches at radius 105 (at 18° below the right and straight down, between its lower points).
            Assert.That(ButterflyNets.Contains(NetShape.Star, 0f, 104.5f), Is.True);
            Assert.That(ButterflyNets.Contains(NetShape.Star, 0f, 105.5f), Is.False);
            double notch = Math.PI * 18.0 / 180.0;
            Assert.That(ButterflyNets.Contains(NetShape.Star, (float)(104.5 * Math.Cos(notch)), (float)(104.5 * Math.Sin(notch))), Is.True);
            Assert.That(ButterflyNets.Contains(NetShape.Star, (float)(105.5 * Math.Cos(notch)), (float)(105.5 * Math.Sin(notch))), Is.False);

            // The corner: its bend at the top left, nothing at the bottom right.
            Assert.That(ButterflyNets.Contains(NetShape.Corner, -119f, -119f), Is.True);
            Assert.That(ButterflyNets.Contains(NetShape.Corner, 100f, 100f), Is.False);
            Assert.That(ButterflyNets.Contains(NetShape.Corner, 170f, -50f), Is.True, "the arm along the top");
            Assert.That(ButterflyNets.Contains(NetShape.Corner, -50f, 170f), Is.True, "the arm down the left");
        }

        [Test]
        public void ThePictures_AreDeterministic_WithTheHoopOnTheOutline_TheMeshInside_AndNothingOutside()
        {
            foreach (NetShape shape in Shapes)
            {
                (float hw, float hh) = ButterflyNetArt.Half(shape);
                (float ew, float eh) = ButterflyNets.Extent(shape);
                Assert.That((hw, hh), Is.EqualTo((ew + ButterflyNetArt.Margin, eh + ButterflyNetArt.Margin)));
                int w = (int)Math.Round(hw * 1.6f), h = (int)Math.Round(hh * 1.6f);
                byte[] a = ButterflyNetArt.Picture(w, h, shape);
                Assert.That(a.Length, Is.EqualTo(w * h * 4), shape.ToString());
                Assert.That(ButterflyNetArt.Picture(w, h, shape), Is.EqualTo(a), shape + ": deterministic");
                float sx = w / (2f * hw), sy = h / (2f * hh);
                int Alpha(float fx, float fy)
                {
                    int x = Math.Min(w - 1, Math.Max(0, (int)((fx + hw) * sx))), y = Math.Min(h - 1, Math.Max(0, (int)((fy + hh) * sy)));
                    return a[(((y * w) + x) * 4) + 3];
                }

                IReadOnlyList<(float X, float Y)> o = ButterflyNets.Outline(shape);
                for (int i = 0; i < o.Count; i++)
                {
                    (float X, float Y) p = o[i], q = o[(i + 1) % o.Count];
                    Assert.That(Alpha((p.X + q.X) / 2f, (p.Y + q.Y) / 2f), Is.EqualTo(255), $"{shape}: the hoop over edge {i}");
                }

                Assert.That(Alpha(ButterflyNetArt.HandleX(shape), ButterflyNetArt.HandleTop(shape)), Is.EqualTo(255), shape + ": the hoop where the handle meets it");
                Assert.That(Alpha(-hw + 0.5f, -hh + 0.5f) == 0 || ButterflyNets.Contains(shape, -hw + 18f, -hh + 18f), Is.True, shape + ": a clear corner");

                int outside = 0, lines = 0, fill = 0;
                for (float fy = -hh + 1f; fy < hh; fy += 4f)
                {
                    for (float fx = -hw + 1f; fx < hw; fx += 4f)
                    {
                        float d = Distance(o, fx, fy);
                        bool inside = ButterflyNets.Contains(shape, fx, fy);
                        if (!inside && d > 18f)
                        {
                            Assert.That(Alpha(fx, fy), Is.EqualTo(0), $"{shape}: clear well outside at {fx}, {fy}");
                            outside++;
                        }
                        else if (inside && d > 20f)
                        {
                            int al = Alpha(fx, fy);
                            Assert.That(al, Is.GreaterThan(0).And.LessThan(230), $"{shape}: the mesh and its faint fill inside at {fx}, {fy}");
                            lines += al >= 150 ? 1 : 0;
                            fill += al <= 32 ? 1 : 0;
                        }
                    }
                }

                Assert.That(outside, Is.GreaterThan(20), shape.ToString());
                Assert.That(lines, Is.GreaterThan(20), shape + ": the mesh's lines");
                Assert.That(fill, Is.GreaterThan(lines), shape + ": the faint fill between them");
            }
        }

        [Test]
        public void APicture_HasTheHoopsColour_AndAWhiteMesh()
        {
            const int w = 400, h = 400;
            byte[] a = ButterflyNetArt.Picture(w, h, NetShape.Circle);
            Rgba hoop = ButterflyNetArt.Hoop(NetShape.Circle);
            (float hw, float hh) = ButterflyNetArt.Half(NetShape.Circle);
            float s = w / (2f * hw);

            // The hoop's bottom middle: in the hoop's hue (blue the most).
            int y = (int)((168f + hh) * s), x = w / 2;
            int o = ((y * w) + x) * 4;
            Assert.That(a[o + 3], Is.EqualTo(255));
            Assert.That(a[o + 2], Is.GreaterThan(a[o]), "blue over red, as its colour " + hoop.Hex);

            // The mesh: near white.
            bool white = false;
            for (int i = 0; i < w * h * 4; i += 4)
            {
                if (a[i + 3] >= 150 && a[i + 3] < 230 && a[i] > 230 && a[i + 1] > 230 && a[i + 2] > 230)
                {
                    white = true;
                    break;
                }
            }

            Assert.That(white, Is.True);
            Assert.Throws<ArgumentOutOfRangeException>(() => ButterflyNetArt.Picture(0, 10, NetShape.Circle));
        }

        private static bool Near((float, float) a, (float, float) b) => Math.Abs(a.Item1 - b.Item1) < 0.01f && Math.Abs(a.Item2 - b.Item2) < 0.01f;

        /// <summary>Whether the way from (<paramref name="ax"/>, <paramref name="ay"/>) to (<paramref name="bx"/>, <paramref name="by"/>) crosses an edge of the outline other than edge <paramref name="i"/>.</summary>
        private static bool Crosses(IReadOnlyList<(float X, float Y)> o, int i, float ax, float ay, float bx, float by)
        {
            int n = o.Count;
            for (int j = 0; j < n; j++)
            {
                if (j == i)
                {
                    continue;
                }

                (float cx, float cy) = o[j];
                (float dx, float dy) = o[(j + 1) % n];
                double d1 = Cross(cx, cy, dx, dy, ax, ay), d2 = Cross(cx, cy, dx, dy, bx, by);
                double d3 = Cross(ax, ay, bx, by, cx, cy), d4 = Cross(ax, ay, bx, by, dx, dy);
                if (((d1 <= 0 && d2 >= 0) || (d1 >= 0 && d2 <= 0)) && ((d3 <= 0 && d4 >= 0) || (d3 >= 0 && d4 <= 0)))
                {
                    return true;
                }
            }

            return false;
        }

        private static double Cross(float ax, float ay, float bx, float by, float px, float py) => ((double)(bx - ax) * (py - ay)) - ((double)(by - ay) * (px - ax));

        private static double Signed(IReadOnlyList<(float X, float Y)> o)
        {
            double sum = 0;
            for (int i = 0, j = o.Count - 1; i < o.Count; j = i++)
            {
                sum += ((double)o[j].X * o[i].Y) - ((double)o[i].X * o[j].Y);
            }

            return sum / 2.0;
        }

        private static float Distance(IReadOnlyList<(float X, float Y)> o, float px, float py)
        {
            float best = float.MaxValue;
            for (int i = 0; i < o.Count; i++)
            {
                (float ax, float ay) = o[i];
                (float bx, float by) = o[(i + 1) % o.Count];
                float vx = bx - ax, vy = by - ay;
                float vv = Math.Max(1e-9f, (vx * vx) + (vy * vy));
                float t = Math.Max(0f, Math.Min(1f, (((px - ax) * vx) + ((py - ay) * vy)) / vv));
                float dx = px - (ax + (vx * t)), dy = py - (ay + (vy * t));
                best = Math.Min(best, (dx * dx) + (dy * dy));
            }

            return (float)Math.Sqrt(best);
        }
    }
}
