using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The time Twig's Slingshot+ takes to draw its biggest table (<c>--slingshot-time [frames]</c>; the skins plan's P2
    /// measure): the table with the stage that has the most pieces, at rest, on a 1080 × 2340 page; per frame the kit's
    /// renderer (turn, cull, order and paint the solids into its draw list), the painter's recording of that list, and the
    /// raster of the recording into pixels. It prints the medians and means in milliseconds and the list's size.
    /// </summary>
    public static class SlingshotPhysicsTiming
    {
        public static int Run(int frames)
        {
            int biggest = 0;
            for (int s = 1; s < PhysicsItems.Stages.Count; s++)
            {
                if (PhysicsItems.Stages[s].Pieces.Count > PhysicsItems.Stages[biggest].Pieces.Count)
                {
                    biggest = s;
                }
            }

            using var game = new SlingshotPhysicsGame(PhysicsItems.Stages, biggest);
            game.Advance(0.5f);
            var items = new List<VolumeItem>();
            foreach (PhysicsItem item in game.Items)
            {
                items.Add(new VolumeItem(item.Kind, item.X, item.Y, item.Z, item.Rotation, item.Span));
            }

            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            SlingshotRegions r = SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));
            VolumeViewport view = SlingshotPhysicsLook.View(r);
            VolumeRenderer renderer = SlingshotPhysicsVolumeArt.NewRenderer();
            var build = new List<double>();
            var paint = new List<double>();
            var raster = new List<double>();
            VolumeDrawList list = renderer.List;
            for (int f = -20; f < frames; f++)
            {
                p.BeginFrame();
                long t0 = Stopwatch.GetTimestamp();
                renderer.Begin();
                SlingshotPhysicsVolumeArt.AddTable(renderer);
                foreach (VolumeItem item in items)
                {
                    renderer.Add(item);
                }

                list = renderer.Build();
                long t1 = Stopwatch.GetTimestamp();
                SlingshotPhysicsVolumeArt.Paint(p, list, view);
                long t2 = Stopwatch.GetTimestamp();
                p.Snapshot().Dispose();
                long t3 = Stopwatch.GetTimestamp();
                if (f >= 0)
                {
                    build.Add(Ms(t1 - t0));
                    paint.Add(Ms(t2 - t1));
                    raster.Add(Ms(t3 - t2));
                }
            }

            int meshes = 0;
            for (int c = 0; c < list.Count; c++)
            {
                meshes += list[c].Op.ToString() == "Mesh" ? 1 : 0;
            }

            Console.WriteLine($"slingshot+ stage {biggest + 1}: {items.Count} items, {list.Count} commands ({meshes} textured meshes), {list.PointCount} points, {frames} frames");
            Console.WriteLine($"  renderer  median {Median(build):0.000} ms  mean {build.Average():0.000} ms");
            Console.WriteLine($"  painting  median {Median(paint):0.000} ms  mean {paint.Average():0.000} ms (recording the draw calls)");
            Console.WriteLine($"  raster    median {Median(raster):0.000} ms  mean {raster.Average():0.000} ms (the recording into 1080 x 2340 pixels)");
            Console.WriteLine($"  together  median {Median(build.Zip(paint, (a, b) => a + b).ToList()):0.000} ms renderer + painting");
            return 0;
        }

        private static double Ms(long ticks) => ticks * 1000.0 / Stopwatch.Frequency;

        private static double Median(List<double> values)
        {
            var sorted = values.OrderBy(v => v).ToList();
            return sorted[sorted.Count / 2];
        }
    }
}
