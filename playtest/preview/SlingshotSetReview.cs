using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;
using SkiaSharp;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The building set's ways of dressing side by side (the owner's question of 2026-12-22: "maybe we can stretch a
    /// texture"): <c>--slingshot-textures &lt;out.png&gt; [folder] [pixels]</c> draws a block, a beam and a jar three ways, large and at the game's
    /// size, and prints what each costs: A, the game's painted sheet and raised emblem; B, one flat picture wrapped on a plain
    /// form (<c>block.png</c>, <c>beam.png</c>, <c>jar.png</c> of the folder, by default the test pictures of
    /// tools/slingshot-skins/set-templates); C, the picture's materials on the form of A (the jar of A already is that: the
    /// owner's fruit on the game's glass). An owner's picture on a template is tried by naming its folder.
    /// </summary>
    internal static class SlingshotSetReview
    {
        private static readonly (PhysicsItemKind Kind, string File)[] Kinds = { (PhysicsItemKind.Block, "block"), (PhysicsItemKind.Beam, "beam"), (PhysicsItemKind.Preserve, "jar") };

        public static int Textures(string output, string? folder, int pixels)
        {
            string tests = Path.Combine(Root(), "tools", "slingshot-skins", "set-templates", "test");
            foreach ((PhysicsItemKind kind, string file) in Kinds)
            {
                // One picture is enough to try: the others stay the test ones.
                string path = Path.Combine(folder ?? tests, file + ".png");
                if (!File.Exists(path))
                {
                    Console.WriteLine($"no {path}: the test picture stands in");
                    path = Path.Combine(tests, file + ".png");
                }

                SlingshotFormsSet.Pictures[kind] = new VolumeSheet("set/picture/" + file, pixels, pixels, (w, h) => Load(path, w, h));
            }

            const float Large = 300f, Game = 186f;
            const int Width = 2360, Height = 3090;
            using var p = new SkiaPainter(Width, Height, new Insets(0, 0));
            p.BeginFrame();
            p.FillRoundGradient(new Box(0f, 0f, Width, Height), 0f, C.LawnLight.Lighten(0.5f), C.LawnLight.Lighten(0.12f));
            for (int way = 0; way < 3; way++)
            {
                float top = way * Height / 3f;
                p.Text(way == 0 ? "A: painted by the game, emblem raised" : way == 1 ? "B: a flat picture wrapped on a plain form" : "C: B's picture on A's form, emblem raised", 800f, top + 40f, DesignTokens.Type.Title, C.InkBrown, 1460f);
                p.Text("the game's size", 2010f, top + 40f, DesignTokens.Type.Title, C.InkBrown, 600f);
                VolumeRenderer r = SlingshotPhysicsVolumeArt.NewRenderer();
                r.Begin();
                PhysicsRotation turned = PhysicsRotation.About(0f, 1f, 0f, -0.6f), tipped = PhysicsRotation.About(0f, 0f, 1f, -0.55f).After(PhysicsRotation.About(1f, 0f, 0f, 0.6f)).After(PhysicsRotation.About(0f, 1f, 0f, 0.5f));
                r.Add(Item(PhysicsItemKind.Block, way, 0.62f, 1.3f, PhysicsRotation.Identity));
                r.Add(Item(PhysicsItemKind.Block, way, 1.5f, 1.3f, turned));
                r.Add(Item(PhysicsItemKind.Block, way, 0.62f, 0.4f, tipped));
                r.Add(Item(PhysicsItemKind.Beam, way, 2.45f, 0.95f, PhysicsRotation.Identity));
                r.Add(Item(PhysicsItemKind.Beam, way, 3.35f, 0.95f, turned));
                r.Add(Item(PhysicsItemKind.Preserve, way, 4.35f, 1.3f, PhysicsRotation.Identity));
                r.Add(Item(PhysicsItemKind.Preserve, way, 5.2f, 1.3f, turned));
                r.Add(Item(PhysicsItemKind.Preserve, way, 4.35f, 0.4f, tipped));
                r.Add(Item(PhysicsItemKind.Preserve, way, 5.2f, 0.4f, PhysicsRotation.Of(PhysicsPose.LyingZ)));
                SlingshotPhysicsVolumeArt.Paint(p, r.Build(), new VolumeViewport(30f, top + 720f, Large));

                // Packed, as on a table: a wall of the three.
                VolumeRenderer wall = SlingshotPhysicsVolumeArt.NewRenderer();
                wall.Begin();
                const float U = PhysicsVolumes.Unit;
                int id = 0;
                for (int row = 1; row >= 0; row--)
                {
                    float z = row * U;
                    for (int i = 0; i < 2; i++)
                    {
                        wall.Add(Item(PhysicsItemKind.Beam, way, (0.5f + (i * 2f)) * U, 1.5f * U, PhysicsRotation.Identity, z, id++));
                    }

                    for (int i = 0; i < 3; i++)
                    {
                        wall.Add(Item(i == 1 ? PhysicsItemKind.Preserve : PhysicsItemKind.Block, way, 1.5f * U, (i + 0.5f) * U, PhysicsRotation.Identity, z, id++));
                        wall.Add(Item(i == 1 ? PhysicsItemKind.Block : PhysicsItemKind.Preserve, way, (i + 0.5f) * U, 4.5f * U, PhysicsRotation.Identity, z, id++));
                    }

                    wall.Add(Item(PhysicsItemKind.Beam, way, 1.5f * U, 3.5f * U, PhysicsRotation.Of(PhysicsPose.LyingX), z, id++));
                }

                SlingshotPhysicsVolumeArt.Paint(p, wall.Build(), new VolumeViewport(1840f, top + 820f, Game));
            }

            File.WriteAllBytes(output, p.Png());
            Console.WriteLine(output);
            foreach ((PhysicsItemKind kind, _) in Kinds)
            {
                foreach (int way in new[] { 0, 1, 2 })
                {
                    VolumeModel m = VolumeForms.Of(SlingshotPhysicsVolumeArt.Look, Item(kind, way, 0f, 0f, PhysicsRotation.Identity))!;
                    var clock = Stopwatch.StartNew();
                    m.Sheet.Pixels(m.Sheet.Width, m.Sheet.Height);
                    Console.WriteLine($"{"ABC"[way]} {kind}: {m.VertexCount} vertices; its sheet {m.Sheet.Width} x {m.Sheet.Height} = {m.Sheet.Width * m.Sheet.Height * 4 / 1048576f:0.0} MB{(way == 0 ? " for all eight kinds in every palette" : " for this kind in this palette")}, made in {clock.Elapsed.TotalMilliseconds:0} ms");
                }
            }

            foreach (int way in new[] { 0, 1, 2 })
            {
                VolumeRenderer r = SlingshotPhysicsVolumeArt.NewRenderer();
                r.Caches = false;
                var times = new List<double>();
                for (int frame = 0; frame < 60; frame++)
                {
                    var clock = Stopwatch.StartNew();
                    r.Begin();
                    for (int i = 0; i < 45; i++)
                    {
                        r.Add(Item(Kinds[i % 3].Kind, way, 0.4f + (i % 9 * 0.7f), 0.4f + (i / 9 * 0.7f), PhysicsRotation.About(0.3f, 1f, 0.2f, (frame * 0.05f) + i), 0f, i));
                    }

                    r.Build();
                    times.Add(clock.Elapsed.TotalMilliseconds);
                }

                times.Sort();
                Console.WriteLine($"{"ABC"[way]}: 45 of them all turning, built in {times[30]:0.0} ms (median)");
            }

            return 0;
        }

        private static VolumeItem Item(PhysicsItemKind kind, int way, float x, float y, PhysicsRotation turn, float z = 0f, int id = -1)
        {
            int design = SlingshotFormsYard.DesignOf(kind == PhysicsItemKind.Preserve ? 3 : 0, false);
            return new VolumeItem(kind, x, y, z, turn, design: way == 0 || (way == 2 && kind == PhysicsItemKind.Preserve) ? design : design + (way * SlingshotFormsSet.PictureDesign), id: id);
        }

        private static byte[] Load(string path, int w, int h)
        {
            using SKBitmap from = SKBitmap.Decode(path);
            using SKBitmap to = from.Resize(new SKImageInfo(w, h, SKColorType.Rgba8888, SKAlphaType.Unpremul), new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
            byte[] rgba = to.Bytes;

            // Brightened as the game's own sheets are (SheetPainter.Expose), for a side that looks at the viewer is lit a little under
            // its picture: a painter's colours come out as he chose them, and the ways are compared fairly.
            for (int at = 0; at < rgba.Length; at += 4)
            {
                Rgba lit = SheetPainter.Expose(new Rgba(rgba[at], rgba[at + 1], rgba[at + 2]));
                (rgba[at], rgba[at + 1], rgba[at + 2]) = (lit.R, lit.G, lit.B);
            }

            // The corner every plain surface shows stays white (VolumeSheet.PlainSize).
            for (int y = 0; y < VolumeSheet.PlainSize; y++)
            {
                for (int x = 0; x < VolumeSheet.PlainSize; x++)
                {
                    int at = ((y * w) + x) * 4;
                    rgba[at] = rgba[at + 1] = rgba[at + 2] = rgba[at + 3] = 255;
                }
            }

            return rgba;
        }

        private static string Root()
        {
            string at = AppContext.BaseDirectory;
            while (!Directory.Exists(Path.Combine(at, "tools", "slingshot-skins")))
            {
                at = Path.GetDirectoryName(at) ?? throw new DirectoryNotFoundException("tools/slingshot-skins");
            }

            return at;
        }
    }
}
