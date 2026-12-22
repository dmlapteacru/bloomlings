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
    /// raster of the recording into pixels, at rest (solids drawn as the frame before are copied) and with every item tumbling,
    /// each about an axis of its own at 0.04 to 0.12 radians a frame while it drifts (a whole table coming down at once: more
    /// than any shot does). It prints the medians, the means and the 95th of a hundred frames in milliseconds, the list's meshes, vertices, indices and paths, and an estimate of the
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

            Time("stage " + (biggest + 1), items, SlingshotPhysicsVolumeArt.Look, frames);
            List<VolumeItem> packed = Packed();
            Time("packed, as the page draws the kinds", packed, SlingshotPhysicsVolumeArt.Look, frames);
            Time("packed, the sample forms", packed, new SlingshotFormsDemo(), frames);
            return 0;
        }

        /// <summary>A packed table of 44 things two rows deep and four layers high, of the kinds the sample forms draw too.</summary>
        public static List<VolumeItem> Packed()
        {
            var items = new List<VolumeItem>();
            void Row(PhysicsItemKind kind, int count, float step, float z, float floor, float turn = 0f)
            {
                float h = PhysicsVolumes.Size(kind).Height;
                for (int i = 0; i < count; i++)
                {
                    float x = PhysicsView.Mid + ((i - ((count - 1) / 2f)) * step);
                    items.Add(new VolumeItem(kind, x, floor + (h / 2f), z, PhysicsRotation.About(0f, 1f, 0f, turn * (i - 1)), id: items.Count));
                }
            }

            float crate = PhysicsVolumes.Size(PhysicsItemKind.Crate).Height, jar = PhysicsVolumes.Size(PhysicsItemKind.Jar).Height, brick = PhysicsVolumes.Size(PhysicsItemKind.Brick).Height;
            foreach (float z in new[] { 0.51f, -0.51f })
            {
                Row(PhysicsItemKind.Crate, 5, 1.05f, z, 0f);
                Row(PhysicsItemKind.Jar, 6, 0.84f, z, crate);
                Row(PhysicsItemKind.Brick, 5, 0.92f, z, crate + jar);
            }

            float top = crate + jar + brick;
            Row(PhysicsItemKind.HoneyPot, 2, 2.6f, 0.45f, top);
            Row(PhysicsItemKind.Birdhouse, 1, 1f, 0.4f, top);
            Row(PhysicsItemKind.WateringCan, 1, 1f, -0.52f, top);
            Row(PhysicsItemKind.Boot, 2, 3.9f, -0.5f, top, 0.4f);
            Row(PhysicsItemKind.Cup, 4, 1.02f, -0.62f, top + 0.001f, 0.5f);
            Row(PhysicsItemKind.Plate, 2, 3.2f, 0.5f, top);
            return items;
        }

        private static void Time(string name, List<VolumeItem> items, IVolumeLook look, int frames)
        {
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            SlingshotRegions r = SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));
            VolumeViewport view = SlingshotPhysicsLook.View(r);
            foreach (bool moving in new[] { false, true })
            {
                var renderer = new VolumeRenderer(look);
                var build = new List<double>();
                var paint = new List<double>();
                var raster = new List<double>();
                double first = 0.0;
                var random = new Random(3);
                (float X, float Y, float Z, float Speed)[] spins = items.Select(_ => ((float)random.NextDouble() - 0.5f, (float)random.NextDouble() - 0.5f, (float)random.NextDouble() - 0.5f, 0.04f + (0.08f * (float)random.NextDouble()))).ToArray();
                VolumeDrawList list = renderer.List;
                for (int f = -30; f < frames; f++)
                {
                    p.BeginFrame();
                    long t0 = Stopwatch.GetTimestamp();
                    renderer.Begin();
                    SlingshotPhysicsVolumeArt.AddTable(renderer);
                    for (int i = 0; i < items.Count; i++)
                    {
                        VolumeItem item = items[i];
                        (float x, float y, float z, float speed) = spins[i];
                        renderer.Add(moving ? new VolumeItem(item.Kind, item.X + (((i % 5) - 2) * 0.001f * Math.Max(0, f)), item.Y, item.Z, PhysicsRotation.About(x, y, z, (f + 30) * speed).After(item.Rotation), item.Span, design: item.Design, id: item.Id, moving: true) : item);
                    }

                    list = renderer.Build();
                    long t1 = Stopwatch.GetTimestamp();
                    SlingshotPhysicsVolumeArt.PaintKept(p, renderer, view);
                    long t2 = Stopwatch.GetTimestamp();
                    if (f == -30)
                    {
                        first = Ms(t1 - t0);
                    }

                    if (f >= 0)
                    {
                        p.Snapshot().Dispose();
                        build.Add(Ms(t1 - t0));
                        paint.Add(Ms(t2 - t1));
                        raster.Add(Ms(Stopwatch.GetTimestamp() - t2));
                    }
                }

                int calls = 0, vertices = 0, indices = 0, paths = 0, pathPoints = 0;
                (int Texture, bool Tinted) last = (-1, false);
                for (int c = 0; c < list.Count; c++)
                {
                    VolumeCommand command = list[c];
                    if (command.Op == VolumeOp.Mesh)
                    {
                        // Forms after one another over one sheet go in one call (SlingshotPhysicsVolumeArt).
                        calls += command.Tinted && last == (command.Texture, true) ? 0 : 1;
                        last = (command.Texture, command.Tinted);
                        vertices += command.Count;
                        indices += command.IndexCount;
                    }
                    else if (command.Op != VolumeOp.Anchor && command.Op != VolumeOp.Path)
                    {
                        last = (-1, false);
                        paths++;
                        pathPoints += command.Op == VolumeOp.Disc || command.Op == VolumeOp.Ring ? 1 : command.Count;
                    }
                }

                int jni = (calls * 15) + pathPoints + (paths * 6);
                Console.WriteLine($"slingshot+ {name} ({(moving ? "every item tumbling" : "at rest")}): {items.Count} items, {list.Count} commands, {calls} mesh calls ({vertices} vertices, {indices} indices), {paths} paths ({pathPoints} points), {renderer.Reused} solids reused, {renderer.Turned} forms turned");
                Console.WriteLine($"  renderer  median {Median(build):0.000} ms  mean {build.Average():0.000} ms  p95 {High(build):0.000} ms  (first frame {first:0.0} ms)");
                Console.WriteLine($"  painting  median {Median(paint):0.000} ms  mean {paint.Average():0.000} ms (recording the draw calls; at rest the kept drawing)");
                Console.WriteLine($"  raster    median {Median(raster):0.000} ms (the recording into 1080 x 2340 pixels)");
                Console.WriteLine($"  together  median {Median(build.Zip(paint, (a, b) => a + b).ToList()):0.000} ms  p95 {High(build.Zip(paint, (a, b) => a + b).ToList()):0.000} ms renderer + painting");
                Console.WriteLine($"  on Android about {jni} JNI calls a frame (15 a mesh, one a path point, six a path){(moving ? "" : "; kept at rest: a few dozen")}");
            }
        }

        private static double Ms(long ticks) => ticks * 1000.0 / Stopwatch.Frequency;

        /// <summary>What 95 of a hundred frames stay under.</summary>
        private static double High(List<double> values) => values.OrderBy(v => v).ElementAt((int)(values.Count * 0.95));

        private static double Median(List<double> values)
        {
            var sorted = values.OrderBy(v => v).ToList();
            return sorted[sorted.Count / 2];
        }
    }
}
