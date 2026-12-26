using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Rounds;
using Bloomlings.Playtest.Design;
using SkiaSharp;

namespace Bloomlings.Playtest.Preview
{
    public static partial class ChannelShutterMock
    {
        /// <summary>The largest mean per-channel difference (of 255) between Skia's bud and the kit raster's in any state.</summary>
        public const double ParityMeanBound = 2.0;

        /// <summary>The largest 99th-percentile per-channel difference (of 255) in any state.</summary>
        public const double ParityP99Bound = 24.0;

        /// <summary>
        /// <c>--bud-parity &lt;out dir&gt;</c>: the approved bud look (<see cref="BudArt"/>, look A) drawn on the phone's frame
        /// (1080 × 2340, the dev level of <c>--bud-sheet</c>: L91 as «Уровень 251», its 10 × 12 bud) once by Skia (the approved
        /// pixels) and once by the kit's engine-free raster (<see cref="VectorRaster"/>: the picture under the number, the
        /// number in the painter's letters, the picture over it; Bloom from his stock frame's pixels), in the states closed,
        /// closed-breath, counting and the opening at q = 0, 0.1 … 1.0. For each it writes <c>NN-state.png</c> (Skia | kit |
        /// the difference ×4) and prints the mean and the 99th percentile of the per-channel difference over the picture's box
        /// and the raster's time; then the time a picture takes at the phone's cell for a 7 × 4 and the 10 × 12 bud, closed and
        /// opening, on one thread and with <see cref="UiRaster.Rows"/>, and the bytes of the opening's frames. Exits 1 when a
        /// state is over <see cref="ParityMeanBound"/> or <see cref="ParityP99Bound"/>.
        /// </summary>
        public static int WriteBudParity(string root, string outDir)
        {
            _out = outDir;
            Directory.CreateDirectory(outDir);
            string folder = Path.Combine(root, "content/game/rounds/published");
            RoundContentSet rounds = RoundContentSet.Read(path =>
            {
                string file = Path.Combine(folder, path);
                return File.Exists(file) ? File.ReadAllBytes(file) : null;
            });
            var empty = new ContentSet(0, 0, Array.Empty<Bloomlings.Core.Definitions.LevelDefinition>(), Array.Empty<Bloomlings.Core.Definitions.BasePicture>());
            string data = Path.Combine(Path.GetTempPath(), "bloomlings-bud-parity-" + Guid.NewGuid().ToString("N"));
            int failed = 0;
            try
            {
                using var painter = new SkiaPainter(1080, 2340, new Insets(110, 63));
                var app = new DesignApp(data, empty, new Silence(), false, rounds: rounds);
                app.Meta.Save.Progression.HighestCompletedLevel = 250;
                var rig = new Rig(app, painter, painter);
                RoundLevel level = BudLevel(rounds.GetLevel(91), out List<int> cells);
                RoundPainter.MockHideShutters = true;
                var m = new BudState { Variant = "A", Start = 52, Live = true, Cells = cells };
                RoundPainter.MockOverCubes = (p, s, b) => BudOver(p, s, b, m);
                rig.Open(level);
                m.Colors = LevelColors(rig.S);
                rig.Run(0.6f);
                RoundBoardLayout board = rig.Board;
                Box area = BudArea(board, m);
                m.Picture = BudPictureBox(area, board.Cell, board.RowPitch);
                m.Bloom = SkiaPainter.SpriteImage(PainterBase.HeroMotionPrefix + BudRasterOverlay.BloomFrame);
                Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "bud parity: cell {0:0.0} px, row {1:0.0} px, bud {2:0}x{3:0} px, picture {4}x{5} px, Bloom's frame {6}",
                    board.Cell, board.RowPitch, area.Width, area.Height, (int)m.Picture.Width, (int)m.Picture.Height, m.Bloom != null ? m.Bloom.Width + "x" + m.Bloom.Height : "missing"));
                if (m.Bloom == null)
                {
                    Console.WriteLine("bud parity: Bloom's stock frame is missing");
                    failed++;
                }

                var states = new List<(string Name, float? Q, int Left, float Since, float Time, bool Sparks)>
                {
                    ("closed", null, 52, 99f, 0f, false),
                    ("closed-breath", null, 52, 99f, 0.65f, false),
                    ("counting", null, 17, 0.06f, 1.3f, true),
                };
                for (int i = 0; i <= 10; i++)
                {
                    states.Add(("open-" + (i / 10f).ToString("0.0", CultureInfo.InvariantCulture), i / 10f, 0, 99f, 0f, false));
                }

                var r = new SKRectI((int)m.Picture.Left, (int)m.Picture.Top, (int)m.Picture.Right, (int)m.Picture.Bottom);

                // The board alone (the bud gone): the bound is taken over the pixels the bud changes, on either side.
                m.ForceQ = 1f;
                painter.BeginFrame();
                app.Draw(painter, 0f);
                byte[] ground = Crop(painter, r);
                double worstMean = 0.0, worstP99 = 0.0;
                for (int i = 0; i < states.Count; i++)
                {
                    var st = states[i];
                    m.ForceQ = st.Q ?? -1f;
                    m.ForceLeft = st.Left;
                    m.ForceSince = st.Since;
                    m.ForceTime = st.Time;
                    m.FakeSparks = st.Sparks;

                    m.Kit = false;
                    painter.BeginFrame();
                    app.Draw(painter, 0f);
                    byte[] skia = Crop(painter, r);

                    m.Kit = true;
                    painter.BeginFrame();
                    app.Draw(painter, 0f);
                    byte[] kit = Crop(painter, r);
                    m.Kit = false;

                    (double mean, double p99, int max, int count, byte[] diff) = Compare(skia, kit, ground);
                    worstMean = Math.Max(worstMean, mean);
                    worstP99 = Math.Max(worstP99, p99);
                    bool over = mean > ParityMeanBound || p99 > ParityP99Bound;
                    failed += over ? 1 : 0;
                    string name = $"{i + 1:00}-{st.Name}";
                    WriteSideBySide(Path.Combine(outDir, name + ".png"), r.Width, r.Height, skia, kit, diff);
                    Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "  {0,-16} mean {1,5:0.00}  p99 {2,3:0}  max {3,3}  over {4,6} bud px  raster {5,6:0.0} ms{6}", name, mean, p99, max, count, m.KitMs, over ? "  OVER" : string.Empty));
                }

                Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "bud parity: worst mean {0:0.00} (bound {1}), worst p99 {2:0} (bound {3})", worstMean, ParityMeanBound, worstP99, ParityP99Bound));

                // The time a picture takes at the phone's cell.
                BudTimes("10x12", area, board, m);
                var small = new Box(area.Left, area.Top, area.Left + (board.Cell * 7.12f), area.Top + (board.RowPitch * 4.32f) + (board.Cell * 0.06f));
                BudTimes("7x4", small, board, m);

                app.Dispose();
                Console.WriteLine(failed == 0 ? "bud parity: OK" : $"bud parity: {failed} state(s) over the bound");
                return failed == 0 ? 0 : 1;
            }
            finally
            {
                RoundPainter.MockOverCubes = null;
                RoundPainter.MockHideShutters = false;
                if (Directory.Exists(data))
                {
                    Directory.Delete(data, true);
                }
            }
        }

        /// <summary>The bud's picture box: the patch grown by the room its leaves, glow, Bloom and petals take (whole pixels).</summary>
        private static Box BudPictureBox(Box area, float cell, float row) =>
            new Box((float)Math.Floor(area.Left - (cell * 5f)), (float)Math.Floor(area.Top - (cell * 4f)), (float)Math.Ceiling(area.Right + (cell * 5f)), (float)Math.Ceiling(area.Bottom + (cell * 3f)));

        /// <summary>The look drawn by the kit's raster into the picture box: under the number, the number, over it.</summary>
        private static void KitBud(IPainter p, SKCanvas cv, BudFrame frame, BudState m)
        {
            Box pic = m.Picture;
            int w = (int)pic.Width, h = (int)pic.Height;
            long start = Stopwatch.GetTimestamp();
            var raster = new VectorRaster(w, h, pic.Left, pic.Top);
            var overlay = new BudRasterOverlay(raster, m.Bloom);
            BudArt.Draw(raster, frame, overlay);
            byte[] over = raster.ToRgba();
            m.KitMs = (Stopwatch.GetTimestamp() - start) * 1000.0 / Stopwatch.Frequency;
            if (overlay.Under != null)
            {
                DrawRgba(cv, overlay.Under, w, h, pic);
            }

            if (overlay.NumberAt is { } n)
            {
                p.PushAlpha(n.Alpha);
                Kit.CubeCount(p, n.Box, n.Left, false);
                p.PopAlpha();
            }

            DrawRgba(cv, over, w, h, pic);
        }

        private static void DrawRgba(SKCanvas cv, byte[] rgba, int w, int h, Box at)
        {
            using SKImage image = SKImage.FromPixelCopy(new SKImageInfo(w, h, SKColorType.Rgba8888, SKAlphaType.Unpremul), rgba);
            cv.DrawImage(image, new SKRect(at.Left, at.Top, at.Left + w, at.Top + h), new SKSamplingOptions(SKFilterMode.Nearest));
        }

        private static byte[] Crop(SkiaPainter painter, SKRectI r)
        {
            using SKImage image = painter.Snapshot();
            using SKImage part = image.Subset(r);
            var info = new SKImageInfo(r.Width, r.Height, SKColorType.Rgba8888, SKAlphaType.Unpremul);
            var pixels = new byte[r.Width * r.Height * 4];
            var handle = System.Runtime.InteropServices.GCHandle.Alloc(pixels, System.Runtime.InteropServices.GCHandleType.Pinned);
            try
            {
                part.ReadPixels(info, handle.AddrOfPinnedObject(), r.Width * 4, 0, 0);
            }
            finally
            {
                handle.Free();
            }

            return pixels;
        }

        /// <summary>
        /// The mean, the 99th percentile and the largest per-channel (RGB) difference over the pixels the bud changes (where
        /// either side differs from the board alone, <paramref name="ground"/>), how many those are, and the difference ×4 as a
        /// picture.
        /// </summary>
        private static (double Mean, double P99, int Max, int Count, byte[] Diff) Compare(byte[] a, byte[] b, byte[] ground)
        {
            var hist = new long[256];
            long sum = 0, count = 0;
            int max = 0, pixels = 0;
            var diff = new byte[a.Length];
            for (int i = 0; i < a.Length; i += 4)
            {
                bool bud = false;
                for (int c = 0; c < 3; c++)
                {
                    bud |= a[i + c] != ground[i + c] || b[i + c] != ground[i + c];
                }

                diff[i + 3] = 255;
                if (!bud)
                {
                    continue;
                }

                pixels++;
                for (int c = 0; c < 3; c++)
                {
                    int d = Math.Abs(a[i + c] - b[i + c]);
                    hist[d]++;
                    sum += d;
                    count++;
                    max = Math.Max(max, d);
                    diff[i + c] = (byte)Math.Min(255, d * 4);
                }
            }

            if (count == 0)
            {
                return (0.0, 0.0, 0, 0, diff);
            }

            long target = (long)Math.Ceiling(count * 0.99), seen = 0;
            int p99 = 0;
            for (int d = 0; d < 256; d++)
            {
                seen += hist[d];
                if (seen >= target)
                {
                    p99 = d;
                    break;
                }
            }

            return (sum / (double)count, p99, max, pixels, diff);
        }

        private static void WriteSideBySide(string file, int w, int h, byte[] skia, byte[] kit, byte[] diff)
        {
            int gap = 8;
            using var bitmap = new SKBitmap(new SKImageInfo((w * 3) + (gap * 2), h, SKColorType.Rgba8888, SKAlphaType.Unpremul));
            using (var c = new SKCanvas(bitmap))
            {
                c.Clear(new SKColor(40, 34, 30));
                int x = 0;
                foreach (byte[] part in new[] { skia, kit, diff })
                {
                    using SKImage image = SKImage.FromPixelCopy(new SKImageInfo(w, h, SKColorType.Rgba8888, SKAlphaType.Unpremul), part);
                    c.DrawImage(image, x, 0);
                    x += w + gap;
                }
            }

            using SKData png = SKImage.FromBitmap(bitmap).Encode(SKEncodedImageFormat.Png, 100);
            File.WriteAllBytes(file, png.ToArray());
        }

        /// <summary>The raster's time a picture (the median of five, after a warm-up) for a bud over <paramref name="area"/>.</summary>
        private static void BudTimes(string name, Box area, RoundBoardLayout board, BudState m)
        {
            Box pic = BudPictureBox(area, board.Cell, board.RowPitch);
            int w = (int)pic.Width, h = (int)pic.Height;
            var frame = new BudFrame { Area = area, Cell = board.Cell, RowPitch = board.RowPitch, Left = 31, Start = 52, Done = 21, Time = 0.3f, Colors = m.Colors };
            bool parallel = UiRaster.ParallelRows;
            try
            {
                foreach (float q in new[] { -1f, 0.25f, 0.55f })
                {
                    frame.Q = q;
                    frame.Left = q < 0f ? 31 : 0;
                    var times = new List<string>();
                    foreach (bool rows in new[] { false, true })
                    {
                        UiRaster.ParallelRows = rows;
                        var ms = new List<double>();
                        for (int k = 0; k < 6; k++)
                        {
                            long start = Stopwatch.GetTimestamp();
                            var raster = new VectorRaster(w, h, pic.Left, pic.Top);
                            BudArt.Draw(raster, frame, new BudRasterOverlay(raster, m.Bloom));
                            raster.ToRgba();
                            if (k > 0)
                            {
                                ms.Add((Stopwatch.GetTimestamp() - start) * 1000.0 / Stopwatch.Frequency);
                            }
                        }

                        ms.Sort();
                        times.Add(string.Format(CultureInfo.InvariantCulture, "{0} {1:0.0} ms", rows ? "rows (" + Environment.ProcessorCount + " cores)" : "one thread", ms[ms.Count / 2]));
                    }

                    Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "bud {0}: picture {1}x{2} ({3:0.0} MiB), {4}: {5}", name, w, h, w * h * 4 / 1048576.0, q < 0f ? "closed" : "q " + q.ToString("0.00", CultureInfo.InvariantCulture), string.Join(", ", times)));
                }

                Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "bud {0}: the opening at 30 frames a second over 1.8 s: 54 frames, {1:0.0} MiB", name, 54.0 * w * h * 4 / 1048576.0));
            }
            finally
            {
                UiRaster.ParallelRows = parallel;
            }
        }
    }
}
