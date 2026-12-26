using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The kit's engine-free vector raster (<see cref="VectorRaster"/>) that draws the bud's look on the phone and in Unity:
    /// the same drawing gives the same bytes, on one thread or many; fills, strokes, blurs, unions, blends, layers, clips and
    /// images cover what they should; and the bud's look (<see cref="BudArt"/>) draws through it with its number left to the host.
    /// </summary>
    public class VectorRasterTests
    {
        private static byte[] Render(int w, int h, Action<IVectorCanvas> draw)
        {
            var raster = new VectorRaster(w, h);
            draw(raster);
            return raster.ToRgba();
        }

        private static double AlphaSum(byte[] rgba)
        {
            double sum = 0;
            for (int i = 3; i < rgba.Length; i += 4)
            {
                sum += rgba[i] / 255.0;
            }

            return sum;
        }

        private static int Alpha(byte[] rgba, int w, int x, int y) => rgba[(((y * w) + x) * 4) + 3];

        /// <summary>A scene with every kind of draw, big enough for the rows to go to several threads.</summary>
        private static void Scene(IVectorCanvas cv)
        {
            cv.DrawRect(4, 4, 396, 296, VPaint.Gradient(VGradient.Linear(new VPoint(0, 0), new VPoint(400, 300), new[] { new Rgba(120, 200, 90), new Rgba(40, 110, 60) }, null)));
            VPath union = new VPath().AddRoundRect(60, 50, 340, 250, 20, 20);
            for (int i = 0; i < 8; i++)
            {
                union = VPath.Union(union, new VPath().AddCircle(60 + (i * 40), 50, 34));
            }

            cv.DrawPath(union, VPaint.Fill(new Rgba(20, 40, 20, 110)).Blurred(VBlur.Normal, 9f));
            cv.DrawPath(union, VPaint.Gradient(VGradient.RadialOf(new VPoint(150, 90), 260, new[] { new Rgba(150, 216, 98), new Rgba(36, 106, 48) }, null)));
            cv.DrawPath(union, VPaint.Line(new Rgba(36, 106, 48, 200), 2.5f));
            cv.Save();
            cv.ClipPath(union);
            cv.DrawRect(0, 0, 400, 300, VPaint.Gradient(VGradient.RadialOf(new VPoint(80, 60), 300, new[] { new Rgba(236, 255, 150, 110), new Rgba(236, 255, 150, 0) }, new[] { 0f, 1f })).In(VBlend.Screen));
            cv.Restore();
            cv.SaveLayer(0.7f);
            cv.Translate(200, 160);
            cv.Rotate(17f);
            cv.Scale(1f, 0.8f);
            var petal = new VPath().MoveTo(0, 60).CubicTo(70, 20, 50, -70, 0, -90).CubicTo(-50, -70, -70, 20, 0, 60).Close();
            cv.DrawPath(petal, VPaint.Gradient(VGradient.Linear(new VPoint(0, 60), new VPoint(0, -90), new[] { new Rgba(255, 230, 238), new Rgba(230, 76, 152) }, new[] { 0.1f, 1f })));
            cv.DrawPath(petal, VPaint.Fill(new Rgba(255, 240, 248, 200)).In(VBlend.SrcATop));
            cv.DrawPath(petal, VPaint.Line(new Rgba(160, 38, 106), 3f));
            cv.Restore();
            cv.DrawCircle(320, 220, 30, VPaint.Fill(new Rgba(255, 120, 190, 100)).Blurred(VBlur.Outer, 8f));
            cv.DrawArc(280, 180, 360, 260, 195f, 60f, VPaint.Line(Rgba.White.WithAlpha(0.75f), 5f).Blurred(VBlur.Normal, 1.2f));
            cv.DrawLine(30, 270, 370, 230, VPaint.Line(new Rgba(232, 150, 40), 4f));
            var pixels = new byte[8 * 8 * 4];
            for (int i = 0; i < 64; i++)
            {
                pixels[i * 4] = (byte)(i * 4);
                pixels[(i * 4) + 1] = 200;
                pixels[(i * 4) + 2] = (byte)(255 - (i * 4));
                pixels[(i * 4) + 3] = (byte)(i % 3 == 0 ? 0 : 255);
            }

            cv.DrawImage(new RgbaImage(8, 8, pixels, false), 20, 20, 180, 180, 0.8f, true);
        }

        [Test]
        public void TheSameDrawing_GivesTheSameBytes()
        {
            Assert.That(Render(400, 300, Scene), Is.EqualTo(Render(400, 300, Scene)));
        }

        [Test]
        public void TheBytes_AreTheSame_OnOneThreadOrMany()
        {
            bool parallel = UiRaster.ParallelRows;
            try
            {
                UiRaster.ParallelRows = true;
                byte[] many = Render(400, 300, Scene);
                UiRaster.ParallelRows = false;
                byte[] one = Render(400, 300, Scene);
                Assert.That(many, Is.EqualTo(one));
            }
            finally
            {
                UiRaster.ParallelRows = parallel;
            }
        }

        [Test]
        public void ARectangle_CoversItsArea_AndItsEdgesByTheirShare()
        {
            byte[] px = Render(100, 100, cv => cv.DrawRect(10.25f, 20.5f, 80.75f, 70f, VPaint.Fill(Rgba.Black)));
            Assert.That(AlphaSum(px), Is.EqualTo(70.5 * 49.5).Within(1.0));
            Assert.That(Alpha(px, 100, 10, 40), Is.EqualTo(191).Within(1), "a quarter of the left column is outside");
            Assert.That(Alpha(px, 100, 80, 40), Is.EqualTo(191).Within(1), "a quarter of the right column is outside");
            Assert.That(Alpha(px, 100, 40, 20), Is.EqualTo(128).Within(1), "half the top row is outside");
            Assert.That(Alpha(px, 100, 40, 45), Is.EqualTo(255));
            Assert.That(Alpha(px, 100, 9, 45), Is.EqualTo(0));
        }

        [Test]
        public void ACircle_AndARoundCappedLine_CoverTheirAreas()
        {
            byte[] circle = Render(100, 100, cv => cv.DrawCircle(50.3f, 49.6f, 30.2f, VPaint.Fill(Rgba.Black)));
            Assert.That(AlphaSum(circle), Is.EqualTo(Math.PI * 30.2 * 30.2).Within(Math.PI * 30.2 * 30.2 * 0.005));
            byte[] line = Render(100, 100, cv => cv.DrawLine(10.2f, 20.5f, 90.7f, 70.1f, VPaint.Line(Rgba.Black, 3f)));
            double length = Math.Sqrt((80.5 * 80.5) + (49.6 * 49.6));
            Assert.That(AlphaSum(line), Is.EqualTo((length * 3.0) + (Math.PI * 1.5 * 1.5)).Within(2.0));
            byte[] ring = Render(100, 100, cv => cv.DrawCircle(50f, 50f, 30f, VPaint.Line(Rgba.Black, 4f)));
            Assert.That(AlphaSum(ring), Is.EqualTo(Math.PI * ((32.0 * 32.0) - (28.0 * 28.0))).Within(4.0));
            Assert.That(Alpha(ring, 100, 50, 50), Is.EqualTo(0), "a stroked circle is empty inside");
        }

        [Test]
        public void ABlur_KeepsTheCoverage_AndSoftensTheEdge()
        {
            foreach (float sigma in new[] { 1.2f, 6f })
            {
                byte[] px = Render(120, 120, cv => cv.DrawRect(30, 30, 90, 90, VPaint.Fill(Rgba.Black).Blurred(VBlur.Normal, sigma)));
                Assert.That(AlphaSum(px), Is.EqualTo(3600.0).Within(3600.0 * 0.01), "sigma " + sigma);
                Assert.That(Alpha(px, 120, 60, 60), Is.EqualTo(255).Within(1), "sigma " + sigma);
                Assert.That((Alpha(px, 120, 29, 60) + Alpha(px, 120, 30, 60)) / 2.0, Is.EqualTo(127.5).Within(3.0), "the edge is half covered, sigma " + sigma);
            }

            byte[] outer = Render(120, 120, cv => cv.DrawRect(30, 30, 90, 90, VPaint.Fill(Rgba.Black).Blurred(VBlur.Outer, 6f)));
            Assert.That(Alpha(outer, 120, 60, 60), Is.EqualTo(0), "an outer blur leaves the inside empty");
            Assert.That(Alpha(outer, 120, 26, 60), Is.GreaterThan(30));
        }

        [Test]
        public void AUnion_FillsOnce_AndItsStrokeRunsOnlyAlongItsOutline()
        {
            VPath union = VPath.Union(new VPath().AddCircle(40, 50, 25), new VPath().AddCircle(60, 50, 25));
            byte[] fill = Render(100, 100, cv => cv.DrawPath(union, VPaint.Fill(Rgba.Black.WithAlpha(0.5f))));
            Assert.That(Alpha(fill, 100, 50, 50), Is.EqualTo(Alpha(fill, 100, 30, 50)), "the overlap is not drawn twice");
            double lens = 2 * ((25.0 * 25.0 * Math.Acos(10.0 / 25.0)) - (10.0 * Math.Sqrt((25.0 * 25.0) - 100.0)));
            Assert.That(AlphaSum(fill) / (Alpha(fill, 100, 50, 50) / 255.0), Is.EqualTo((2 * Math.PI * 625.0) - lens).Within(15.0));
            byte[] stroke = Render(100, 100, cv => cv.DrawPath(union, VPaint.Line(Rgba.Black, 2f)));
            Assert.That(Alpha(stroke, 100, 50, 50), Is.EqualTo(0), "no line inside the overlap");
            Assert.That(Alpha(stroke, 100, 35, 50), Is.EqualTo(0), "no line where a circle runs inside the other");
            Assert.That(Alpha(stroke, 100, 15, 50), Is.GreaterThan(200), "a line along the outline");
        }

        [Test]
        public void TheBlendModes_AndALayersAlpha_ComposeAsSkias()
        {
            byte[] screen = Render(10, 10, cv =>
            {
                cv.DrawRect(0, 0, 10, 10, VPaint.Fill(new Rgba(100, 50, 0)));
                cv.DrawRect(0, 0, 10, 10, VPaint.Fill(new Rgba(100, 100, 255)).In(VBlend.Screen));
            });
            Assert.That(screen[0], Is.EqualTo(161).Within(1));
            Assert.That(screen[1], Is.EqualTo(130).Within(1));
            Assert.That(screen[2], Is.EqualTo(255));

            byte[] atop = Render(10, 10, cv => cv.DrawRect(0, 0, 10, 10, VPaint.Fill(Rgba.White).In(VBlend.SrcATop)));
            Assert.That(atop[3], Is.EqualTo(0), "src-atop draws nothing where nothing is");

            byte[] cut = Render(10, 10, cv =>
            {
                cv.DrawRect(0, 0, 10, 10, VPaint.Fill(Rgba.Black));
                cv.DrawRect(0, 0, 5, 10, VPaint.Fill(Rgba.Black).In(VBlend.DstOut));
            });
            Assert.That(Alpha(cut, 10, 2, 5), Is.EqualTo(0));
            Assert.That(Alpha(cut, 10, 7, 5), Is.EqualTo(255));

            byte[] layer = Render(10, 10, cv =>
            {
                cv.SaveLayer(0.5f);
                cv.DrawRect(0, 0, 10, 10, VPaint.Fill(new Rgba(255, 0, 0)));
                cv.DrawRect(0, 0, 10, 10, VPaint.Fill(new Rgba(255, 0, 0)));
                cv.Restore();
            });
            Assert.That(layer[3], Is.EqualTo(127), "the layer's alpha is Skia's paint byte (255 × 0.5 truncated)");
            Assert.That(layer[0], Is.EqualTo(255));
        }

        [Test]
        public void AClip_KeepsDrawsInside_UntilRestored()
        {
            byte[] px = Render(100, 100, cv =>
            {
                cv.Save();
                cv.ClipPath(new VPath().MoveTo(20, 20).LineTo(60, 20).LineTo(60, 60).LineTo(20, 60).Close());
                cv.DrawRect(0, 0, 100, 100, VPaint.Fill(Rgba.Black));
                cv.Restore();
                cv.DrawRect(80, 80, 90, 90, VPaint.Fill(Rgba.Black));
            });
            Assert.That(AlphaSum(px), Is.EqualTo(1600.0 + 100.0).Within(0.5));
            Assert.That(Alpha(px, 100, 10, 10), Is.EqualTo(0));
            Assert.That(Alpha(px, 100, 85, 85), Is.EqualTo(255));
        }

        [Test]
        public void AnImage_DrawnAtItsOwnSize_KeepsItsPixels()
        {
            var pixels = new byte[4 * 3 * 4];
            for (int i = 0; i < 12; i++)
            {
                pixels[i * 4] = (byte)(i * 20);
                pixels[(i * 4) + 1] = (byte)(255 - (i * 20));
                pixels[(i * 4) + 2] = 77;
                pixels[(i * 4) + 3] = 255;
            }

            byte[] px = Render(10, 10, cv => cv.DrawImage(new RgbaImage(4, 3, pixels, false), 3, 2, 7, 5, 1f, true));
            for (int y = 0; y < 3; y++)
            {
                for (int x = 0; x < 4; x++)
                {
                    int o = (((y + 2) * 10) + x + 3) * 4, s = ((y * 4) + x) * 4;
                    Assert.That(new[] { px[o], px[o + 1], px[o + 2], px[o + 3] }, Is.EqualTo(new[] { pixels[s], pixels[s + 1], pixels[s + 2], pixels[s + 3] }), $"({x}, {y})");
                }
            }
        }

        private sealed class NumberLog : IBudOverlay
        {
            private readonly BudRasterOverlay _inner;

            public NumberLog(BudRasterOverlay inner)
            {
                _inner = inner;
            }

            public List<int> Numbers { get; } = new List<int>();

            public int Heroes { get; private set; }

            public void Number(Box box, int left, float alpha)
            {
                Numbers.Add(left);
                _inner.Number(box, left, alpha);
            }

            public void Hero(Box shadow, Box hero, float alpha)
            {
                Heroes++;
                _inner.Hero(shadow, hero, alpha);
            }
        }

        private static (byte[] Over, byte[]? Under, NumberLog Log) Bud(float q, int left)
        {
            const float cell = 24f;
            var area = new Box(150f, 120f, 150f + (cell * 7.12f), 120f + (cell * 0.92f * 4.32f));
            var frame = new BudFrame
            {
                Area = area,
                Cell = cell,
                RowPitch = cell * 0.92f,
                Q = q,
                Left = left,
                Start = 40,
                Done = 40 - left,
                Time = 0.4f,
                Colors = new[] { new Rgba(230, 60, 60), new Rgba(60, 160, 230), new Rgba(250, 220, 90) },
            };
            frame.Sparks.Add(new BudSpark(new Box(40f, 280f, 64f, 304f), 0.4f, new Rgba(60, 160, 230)));
            var raster = new VectorRaster(480, 330);
            var inner = new BudRasterOverlay(raster, null);
            var log = new NumberLog(inner);
            BudArt.Draw(raster, frame, log);
            return (raster.ToRgba(), inner.Under, log);
        }

        [Test]
        public void TheBudsLook_DrawsTheSameBytes_OnOneThreadOrMany_WithItsNumberLeftToTheHost()
        {
            bool parallel = UiRaster.ParallelRows;
            try
            {
                foreach ((float q, int left) in new[] { (-1f, 23), (0.15f, 0), (0.5f, 0) })
                {
                    UiRaster.ParallelRows = true;
                    (byte[] over, byte[]? under, NumberLog log) = Bud(q, left);
                    UiRaster.ParallelRows = false;
                    (byte[] over1, byte[]? under1, _) = Bud(q, left);
                    Assert.That(over, Is.EqualTo(over1), "q " + q);
                    Assert.That(under, Is.EqualTo(under1), "q " + q);
                    Assert.That(AlphaSum(over) + (under != null ? AlphaSum(under) : 0.0), Is.GreaterThan(5000.0), "the look is drawn, q " + q);
                    if (q < 0.3f)
                    {
                        Assert.That(log.Numbers, Is.EqualTo(new[] { left }), "the counter's number is the host's, q " + q);
                        Assert.That(under, Is.Not.Null, "what lies under the number is kept apart, q " + q);
                    }
                    else
                    {
                        Assert.That(log.Numbers, Is.Empty, "the burst counter has no number, q " + q);
                    }

                    Assert.That(log.Heroes, Is.EqualTo(q < 0f ? 0 : 1), "Bloom comes at the opening, q " + q);
                }
            }
            finally
            {
                UiRaster.ParallelRows = parallel;
            }
        }
    }
}
