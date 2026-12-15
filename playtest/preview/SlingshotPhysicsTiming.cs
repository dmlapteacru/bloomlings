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
    /// raster of the recording into pixels, at rest (solids drawn as the frame before are copied) and with every item moving.
    /// It prints the medians and means in milliseconds, the list's meshes, vertices, indices and paths, and an estimate of the
    /// APK painter's JNI calls.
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
                items.Add(new VolumeItem(item.Kind, item.X, item.Y, item.Z, item.Rotation, item.Span, design: SlingshotPhysicsSkins.Design(item.Kind, item.Id), id: item.Id));
            }

            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            SlingshotRegions r = SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));
            VolumeViewport view = SlingshotPhysicsLook.View(r);
            foreach (bool moving in new[] { false, true })
            {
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
                        // Moving: every item turned a hair further on each frame, so nothing is drawn as the frame before.
                        renderer.Add(moving ? new VolumeItem(item.Kind, item.X, item.Y, item.Z, item.Rotation.After(PhysicsRotation.About(0f, 1f, 0f, ((f + 20) % 7) * 1e-3f)), item.Span, design: item.Design, id: item.Id, moving: true) : item);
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

                int meshes = 0, vertices = 0, indices = 0, paths = 0, pathPoints = 0;
                for (int c = 0; c < list.Count; c++)
                {
                    VolumeCommand command = list[c];
                    if (command.Op == VolumeOp.Mesh)
                    {
                        meshes++;
                        vertices += command.Count;
                        indices += command.IndexCount;
                    }
                    else if (command.Op != VolumeOp.Anchor)
                    {
                        paths++;
                        pathPoints += command.Op == VolumeOp.Disc || command.Op == VolumeOp.Ring ? 1 : command.Count;
                    }
                }

                Console.WriteLine($"slingshot+ stage {biggest + 1} ({(moving ? "every item turning" : "at rest")}): {items.Count} items, {list.Count} commands, {meshes} meshes ({vertices} vertices, {indices} indices), {paths} paths ({pathPoints} points), {list.PointCount} points, {frames} frames, {renderer.Reused} solids reused");
                Console.WriteLine($"  renderer  median {Median(build):0.000} ms  mean {build.Average():0.000} ms");
                Console.WriteLine($"  painting  median {Median(paint):0.000} ms  mean {paint.Average():0.000} ms (recording the draw calls)");
                Console.WriteLine($"  raster    median {Median(raster):0.000} ms  mean {raster.Average():0.000} ms (the recording into 1080 x 2340 pixels)");
                Console.WriteLine($"  together  median {Median(build.Zip(paint, (a, b) => a + b).ToList()):0.000} ms renderer + painting");
                Console.WriteLine($"  on Android about {(meshes * 15) + pathPoints + (paths * 6)} JNI calls a frame (15 a mesh, one a path point, six a path)");
            }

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
