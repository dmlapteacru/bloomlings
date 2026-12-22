using System;
using System.Collections.Generic;
using System.IO;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;
using SkiaSharp;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The review pictures of Slingshot+'s scene (<c>--slingshot-stage</c>): the tables as objects (wide, narrow, turned, two of
    /// them), the ground with things lying on it before and behind the leg, the sun's shadows, a collapse, on the page as it is
    /// drawn, with the parallel projection and with the camera (<see cref="PhysicsView.CameraDegrees"/>).
    /// </summary>
    public static class SlingshotStageReview
    {
        /// <summary>A table of its own size, turned a little, and one turned by half a right angle; two on a stage.</summary>
        internal static readonly PhysicsBoard[] Pair =
        {
            new PhysicsBoard(PhysicsView.Mid - 1.55f, 0f, 0f, 2.3f, 2f), new PhysicsBoard(PhysicsView.Mid + 1.5f, 0.35f, 0.1f, 2.1f, 2.1f, (float)Math.PI / 4f),
        };

        internal static readonly PhysicsBoard[] Narrow = { new PhysicsBoard(PhysicsView.Mid, 0f, 0f, 4f, 2f) };

        private static VolumeItem On(PhysicsItemKind kind, float x, float z, float floor, PhysicsPose pose = PhysicsPose.Upright, float span = 0f, int design = 0, int id = 0, float turn = 0f)
        {
            VolumeItem item = VolumeItem.Resting(kind, pose, x, z, floor, span, design, id);
            return turn == 0f ? item : new VolumeItem(kind, item.X, item.Y, item.Z, PhysicsRotation.About(0f, 1f, 0f, turn).After(item.Rotation), span, design: design, id: id);
        }

        /// <summary>Two small tables: crates and kegs on the one, tins, bricks and a birdhouse on the turned one, and a few things already on the ground.</summary>
        internal static List<VolumeItem> OnThePair()
        {
            var items = new List<VolumeItem>();
            int id = 100;
            float l = Pair[0].X, r = Pair[1].X, up = Pair[1].Y, z = Pair[1].Z;
            for (int i = 0; i < 2; i++)
            {
                for (int row = 0; row < 2; row++)
                {
                    items.Add(On(PhysicsItemKind.Crate, l - 0.46f + (0.92f * i), -0.4f + (0.88f * row), 0f, design: 1 + (2 * ((i + row) % 4)), id: id++));
                    items.Add(On(PhysicsItemKind.Keg, l - 0.42f + (0.84f * i), -0.4f + (0.88f * row), 0.76f, id: id++));
                }
            }

            items.Add(On(PhysicsItemKind.Plank, l, -0.3f, 1.72f, span: 1.8f, id: id++));
            items.Add(On(PhysicsItemKind.Jar, l - 0.4f, -0.3f, 1.9f, span: 0.64f, design: 1, id: id++));
            items.Add(On(PhysicsItemKind.Jar, l + 0.4f, -0.3f, 1.9f, span: 0.64f, design: 2, id: id++));
            for (int k = 0; k < 3; k++)
            {
                for (int i = 0; i < 3 - k; i++)
                {
                    float x = (i - ((2 - k) / 2f)) * 0.5f, c = (float)Math.Cos(Math.PI / 4), s = (float)Math.Sin(Math.PI / 4), dz = -0.45f;
                    items.Add(On(PhysicsItemKind.Can, r + (x * c) + (dz * s), z - (x * s) + (dz * c), up + (0.58f * k), id: id++, turn: (float)Math.PI / 4f));
                    dz = 0.35f;
                    items.Add(On(PhysicsItemKind.Can, r + (x * c) + (dz * s), z - (x * s) + (dz * c), up + (0.58f * k), id: id++, turn: (float)Math.PI / 4f));
                }
            }

            items.AddRange(Fallen());
            return items;
        }

        /// <summary>Things on the ground: before the leg, beside it and behind it.</summary>
        internal static List<VolumeItem> Fallen() => new List<VolumeItem>
        {
            On(PhysicsItemKind.Can, 1.6f, -2.2f, PhysicsView.FloorY, PhysicsPose.LyingX, id: 300, turn: 0.5f),
            On(PhysicsItemKind.Ball, 3.3f, -1.7f, PhysicsView.FloorY, id: 301),
            On(PhysicsItemKind.Boot, 2.5f, 1.5f, PhysicsView.FloorY, PhysicsPose.LyingX, id: 302),
            On(PhysicsItemKind.Boulder, 3.15f, 1.2f, PhysicsView.FloorY, id: 303),
            On(PhysicsItemKind.Keg, 1.0f, 0.9f, PhysicsView.FloorY, PhysicsPose.LyingX, id: 304, turn: -0.4f),
        };

        /// <summary>A stage that stands still, on the page's own scene.</summary>
        internal static void Still(IPainter p, SlingshotRegions r, VolumeRenderer renderer, IReadOnlyList<PhysicsBoard> boards, IReadOnlyList<VolumeItem> items, int look, params (float X, float Y, float Z)[] acorns)
        {
            SlingshotPhysicsArt.Garden(p, r, p.Width, p.Height);
            renderer.Begin();
            SlingshotPhysicsScreen.AddTables(renderer, boards, look);
            for (int i = 0; i < items.Count; i++)
            {
                renderer.Add(items[i]);
            }

            foreach ((float X, float Y, float Z) at in acorns)
            {
                SlingshotPhysicsVolumeArt.AddAcorn(renderer, at.X, at.Y, at.Z, 0.54f, PhysicsRotation.Identity);
            }

            SlingshotPhysicsVolumeArt.Paint(p, renderer.Build(), SlingshotPhysicsLook.View(r));
        }

        private static readonly (int W, int H, Insets Safe)[] Shapes = { (1080, 1920, new Insets(63, 0)), (1080, 2340, new Insets(110, 63)), (1080, 2520, new Insets(120, 66)) };

        /// <summary>The scenes in turn: a full table, a collapse, the wide table emptied over things on the ground, a narrow table, acorns before what they strike, two tables.</summary>
        internal static readonly string[] Scenes = { "full", "collapse", "ground", "narrow", "ball", "pair" };

        private static void Scene(SkiaPainter p, string scene, float degrees, out SlingshotRegions regions)
        {
            // The game plays with the parallel view either way: the very same moment, seen through the one and the other.
            PhysicsView.CameraDegrees = PhysicsView.GentleCamera;
            SlingshotRegions r = regions = SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));
            var session = new SlingshotPhysicsSession();
            float now = 0f;
            void Run(float seconds)
            {
                for (float end = now + seconds; now < end;)
                {
                    session.Update(now += 1f / 60f);
                }
            }

            VolumeRenderer renderer = SlingshotPhysicsVolumeArt.NewRenderer();
            session.Show(scene == "collapse" ? 4 : 5);
            Run(0.5f);
            if (scene == "collapse")
            {
                session.FireAt(1.3f, 1.2f);
                Run(1.35f);
            }

            PhysicsView.CameraDegrees = degrees;
            p.BeginFrame();
            switch (scene)
            {
                case "full":
                case "collapse":
                    SlingshotPhysicsScreen.Moment(p, r, session);
                    break;
                case "ground":
                    var few = Fallen();
                    few.Add(On(PhysicsItemKind.Slab, 1.4f, -0.2f, 0f, span: 1.4f, id: 310));
                    few.Add(On(PhysicsItemKind.Crate, 3.4f, 0.3f, 0f, design: 1, id: 311));
                    few.Add(On(PhysicsItemKind.Jar, 4.4f, -0.5f, 0f, span: 0.64f, design: 1, id: 312));
                    Still(p, r, renderer, PhysicsBoard.One, few, 0, (3.25f, 0.5f, -0.75f));
                    break;
                case "narrow":
                    var wall = new List<VolumeItem>();
                    for (int k = 0; k < 7; k++)
                    {
                        for (int i = 0; i < 4; i++)
                        {
                            wall.Add(On(PhysicsItemKind.Jar, PhysicsView.Mid - 0.96f + (0.64f * i), -0.3f, 0.78f * 0.64f / 0.64f * k * 0.82f, span: 0.64f, design: 1 + ((i + k) % 4), id: 400 + (k * 4) + i));
                        }
                    }

                    Still(p, r, renderer, Narrow, wall, 1);
                    break;
                case "ball":
                    // An acorn as big as the pack's unit before a pillar, a slab on end, crates, tins and bricks: its shadow on what it is about to strike.
                    var walls = new List<VolumeItem>();
                    for (int k = 0; k < 3; k++)
                    {
                        walls.Add(On(PhysicsItemKind.Slab, 0.85f, 0f, 0.42f * k, span: 1.4f, id: 420 + k));
                        walls.Add(On(PhysicsItemKind.Can, 3.5f, 0f, 0.58f * k, id: 430 + k));
                        walls.Add(On(PhysicsItemKind.Can, 3.95f, 0f, 0.58f * k, id: 440 + k));
                        walls.Add(On(PhysicsItemKind.Brick, 4.75f, 0f, 0.26f * k, id: 450 + k));
                        walls.Add(On(PhysicsItemKind.Brick, 4.75f, 0f, 0.26f * (k + 3), id: 460 + k));
                    }

                    walls.Add(On(PhysicsItemKind.Crate, 2.4f, 0f, 0f, design: 1, id: 470));
                    walls.Add(On(PhysicsItemKind.Crate, 2.4f, 0f, 0.76f, design: 7, id: 471));
                    Still(p, r, renderer, PhysicsBoard.One, walls, 0, (0.75f, 1f, -0.75f), (2.35f, 1f, -0.9f), (3.7f, 1.2f, -0.75f), (4.7f, 1.1f, -1f));
                    break;
                default:
                    Still(p, r, renderer, Pair, OnThePair(), 2);
                    break;
            }

            SlingshotPhysicsScreen.AtTheBottom(p, r, session, now);
            PhysicsView.CameraDegrees = PhysicsView.GentleCamera;
        }

        /// <summary>Every scene (or the named ones) on a 19.5:9 page, as pictures in <paramref name="folder"/>; the first and the pair on all three shapes.</summary>
        public static int Run(string folder, string? only, float degrees)
        {
            Directory.CreateDirectory(folder);
            if (only == null || only == "tables")
            {
                Tables(Path.Combine(folder, "tables.png"));
                if (only != null)
                {
                    return 0;
                }
            }

            foreach (string scene in only?.Split(',') ?? Scenes)
            {
                if (scene == "shadows")
                {
                    Shadows(Path.Combine(folder, "shadows.png"));
                    continue;
                }

                for (int k = 0; k < Shapes.Length; k++)
                {
                    if (k != 1 && scene != "full" && scene != "pair")
                    {
                        continue;
                    }

                    (int w, int h, Insets safe) = Shapes[k];
                    using var p = new SkiaPainter(w, h, safe);
                    Scene(p, scene, degrees, out _);
                    string output = Path.Combine(folder, $"{scene}{(k == 1 ? string.Empty : k == 0 ? "-16x9" : "-21x9")}.png");
                    File.WriteAllBytes(output, p.Png());
                    Console.WriteLine(output);
                }
            }

            return 0;
        }

        /// <summary>
        /// Sixteen moments 1/30 of a second apart of shadows on their way (the scene <c>shadows</c>): an acorn flying at a slab, a tin falling off
        /// the front edge and rolling on, a crate off the right end, a ball rolling under the top behind the leg.
        /// </summary>
        private static void Shadows(string output)
        {
            const int Across = 4, Down = 4, W = 620;
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            SlingshotRegions r = SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));
            VolumeViewport view = SlingshotPhysicsLook.View(r);
            int top = (int)view.Y(1.9f), h = (int)view.Y(-2.5f) - top, high = h * W / 1080;
            using SKSurface sheet = SKSurface.Create(new SKImageInfo(W * Across, high * Down));
            VolumeRenderer renderer = SlingshotPhysicsVolumeArt.NewRenderer();
            for (int k = 0; k < Across * Down; k++)
            {
                float t = k / 30f, fall = Math.Min(t, 0.33f), drop = 0.5f * 33f * fall * fall, on = Math.Max(0f, t - 0.33f);
                var items = new List<VolumeItem>
                {
                    On(PhysicsItemKind.Slab, 1.5f, 0f, 0f, span: 1.4f, id: 600), On(PhysicsItemKind.Slab, 1.5f, 0f, 0.42f, span: 1.4f, id: 601), On(PhysicsItemKind.Can, 2.9f, 0.2f, 0f, id: 602),
                    new VolumeItem(PhysicsItemKind.Can, 3.4f, Math.Max(PhysicsView.FloorY + 0.25f, 0.05f - drop), -1.35f - (0.9f * t), PhysicsRotation.About(1f, 0f, 0f, -5f * t).After(PhysicsRotation.About(0f, 0f, 1f, 1.57f)), id: 603, moving: true),
                    new VolumeItem(PhysicsItemKind.Crate, 5.9f, Math.Max(PhysicsView.FloorY + 0.4f, 0.3f - drop), 0.1f, PhysicsRotation.About(0f, 0f, 1f, -2.4f * fall), id: 604, moving: true),
                    new VolumeItem(PhysicsItemKind.Ball, 1.4f + (3.2f * t), PhysicsView.FloorY + 0.24f, 0.9f, PhysicsRotation.About(0f, 0f, 1f, -13f * t), id: 605, moving: true),
                };
                p.BeginFrame();
                Still(p, r, renderer, PhysicsBoard.One, items, 0, (1.35f, 0.35f + (0.9f * t) - (0.6f * on), Math.Min(-0.75f, -5f + (12f * t)) - (1.2f * on)));
                using SKImage page = p.Snapshot();
                sheet.Canvas.DrawImage(page, new SKRect(0, top, 1080, top + h), SKRect.Create((k % Across) * W, (k / Across) * high, W - 3, high - 3), new SKSamplingOptions(SKCubicResampler.Mitchell));
            }

            using SKImage film = sheet.Snapshot();
            using SKData data = film.Encode(SKEncodedImageFormat.Png, 90);
            File.WriteAllBytes(output, data.ToArray());
            Console.WriteLine(output);
        }

        /// <summary>The tables alone, twice the game's size: every paint, the wide one and the small ones, straight and turned.</summary>
        public static int Tables(string output)
        {
            using var p = new SkiaPainter(2200, 2700, new Insets(0, 0));
            p.BeginFrame();
            p.FillRoundGradient(new Box(0f, 0f, p.Width, p.Height), 0f, DesignTokens.Colors.LawnLight.Mix(Rgba.White, 0.3f), DesignTokens.Colors.LawnLight);
            VolumeRenderer r = SlingshotPhysicsVolumeArt.NewRenderer();
            IReadOnlyList<PhysicsBoard>[] rows = { PhysicsBoard.One, Pair, Narrow };
            for (int k = 0; k < rows.Length; k++)
            {
                r.Begin();
                SlingshotPhysicsScreen.AddTables(r, rows[k], k);
                SlingshotPhysicsVolumeArt.Paint(p, r.Build(), new VolumeViewport(1100f - (344f * PhysicsView.Mid), 160f + (900f * k), 344f));
            }

            File.WriteAllBytes(output, p.Png());
            Console.WriteLine(output);
            return 0;
        }

        /// <summary>The same three moments (a full table, a collapse, two tables) without the camera and with it, side by side for the owner.</summary>
        public static int Compare(string output)
        {
            string[] scenes = { "full", "collapse", "pair" };
            const int W = 620, Label = 56;
            int h = 0, top = 0, bottom = 0;
            SKSurface? sheet = null;
            using var ink = new SKPaint { Color = SKColors.Black, IsAntialias = true };
            using var font = new SKFont(SKTypeface.Default, 30f);
            for (int row = 0; row < 2; row++)
            {
                for (int i = 0; i < scenes.Length; i++)
                {
                    using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
                    Scene(p, scenes[i], row == 0 ? 0f : PhysicsView.GentleCamera, out SlingshotRegions r);
                    if (sheet == null)
                    {
                        VolumeViewport view = SlingshotPhysicsLook.View(r);
                        top = (int)view.Y(5.1f);
                        bottom = (int)view.Y(-3.6f);
                        h = (bottom - top) * W / 1080;
                        sheet = SKSurface.Create(new SKImageInfo((W * scenes.Length) + 16, ((h + Label) * 2) + 8));
                        sheet.Canvas.Clear(SKColors.White);
                    }

                    using SKImage page = p.Snapshot();
                    sheet.Canvas.DrawImage(page, new SKRect(0, top, 1080, bottom), SKRect.Create(4 + (i * (W + 4)), Label + (row * (h + Label)), W, h), new SKSamplingOptions(SKCubicResampler.Mitchell));
                }

                sheet!.Canvas.DrawText(row == 0 ? "now: no perspective (the game's rule today)" : $"a gentle camera, {PhysicsView.GentleCamera:0} degrees of view", 12, (row * (h + Label)) + 40, font, ink);
            }

            using SKImage all = sheet!.Snapshot();
            using SKData data = all.Encode(SKEncodedImageFormat.Png, 90);
            File.WriteAllBytes(output, data.ToArray());
            sheet.Dispose();
            Console.WriteLine(output);
            return 0;
        }
    }
}
