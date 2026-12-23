using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;
using SkiaSharp;

namespace Bloomlings.Playtest.Preview
{
    public static partial class Fixtures
    {
        /// <summary>
        /// Sprig's Garden's finds on video (<c>--garden-motion</c>, 19.5×9 at 30 frames a second, written at half size; the
        /// owner's word of 2026-12-16): the first garden dug bed by bed, each shape found flying out of the beds block by block
        /// into its silhouette on Find: and taking the check, the bar filling, and the passage to the second garden.
        /// </summary>
        public static void GardenMotion(ContentSet content, string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "garden-motion");
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            int n = 0;
            void Film(float seconds)
            {
                for (int i = 0; i < (int)Math.Round(seconds / Frame); i++)
                {
                    Run(app, p, Frame);
                    using SKImage frame = p.Snapshot();
                    using SKBitmap full = SKBitmap.FromImage(frame);
                    using SKBitmap half = full.Resize(new SKImageInfo((int)(p.Width / 2f), (int)(p.Height / 2f)), new SKSamplingOptions(SKCubicResampler.Mitchell));
                    using SKData png = half.Encode(SKEncodedImageFormat.Png, 90);
                    File.WriteAllBytes(Path.Combine(folder, (n++).ToString("0000") + ".png"), png.ToArray());
                }
            }

            CloseAll(app);
            RunTo(app, p, 1.5f);
            app.OpenGarden();
            Run(app, p, 0.3f);
            SprigGardenSession garden = app.Garden;
            garden.Game.AddShovels(30);
            Film(0.6f);
            foreach (GardenShape shape in garden.Game.Shapes.ToArray())
            {
                SprigGardenRegions gr = SprigGardenLook.Page(safe, p.U(1f), garden.Game.Width, garden.Game.Height, garden.Game.FitColumns, garden.Game.FitRows);
                foreach ((int x, int y) in shape.Cells)
                {
                    Tap(p, SprigGardenLook.Cell(gr, x, y));
                    Film(0.22f);
                }

                Film(SprigGardenLook.LandedAfter() + 0.5f);
            }

            Film(SprigGardenPassage.Seconds + 0.4f);
        }

        /// <summary>
        /// Twig shooting his slingshot on video (<c>--twig-motion</c>, 19.5×9 at 30 frames a second, written at half size; the
        /// owner's video of 2026-12-16 as the page's frames): Twig at rest, then two shots at what the simple bot picks, each
        /// filmed until Twig is back at rest and the table still.
        /// </summary>
        public static void TwigMotion(ContentSet content, string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "twig-motion");
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            int n = 0;
            void Film(float seconds)
            {
                for (int i = 0; i < (int)Math.Round(seconds / Frame); i++)
                {
                    Run(app, p, Frame);
                    using SKImage frame = p.Snapshot();
                    using SKBitmap full = SKBitmap.FromImage(frame);
                    using SKBitmap half = full.Resize(new SKImageInfo((int)(p.Width / 2f), (int)(p.Height / 2f)), new SKSamplingOptions(SKCubicResampler.Mitchell));
                    using SKData png = half.Encode(SKEncodedImageFormat.Png, 90);
                    File.WriteAllBytes(Path.Combine(folder, (n++).ToString("0000") + ".png"), png.ToArray());
                }
            }

            CloseAll(app);
            RunTo(app, p, 1.5f);
            app.OpenSlingshotPhysics();
            Run(app, p, 0.4f);
            SlingshotPhysicsSession s = app.SlingshotPhysics;
            SlingshotRegions r = SlingshotPhysicsLook.Page(safe, p.U(1f));
            Film(0.8f);
            for (int shot = 0; shot < 2 && s.Game.Items.Count > 0; shot++)
            {
                (float u, float v) = SlingshotPhysicsBot.Simple(s.Game);
                (float x, float y) = SlingshotPhysicsLook.ToScreen(r, u, v);
                Tap(p, Box.FromCenter(x, y, 2f, 2f));
                for (int f = 0; f < 300 && (s.Game.Busy || s.WindUp.Playing(app.Now)); f++)
                {
                    Film(Frame);
                }

                Film(0.6f);
            }
        }

        /// <summary>
        /// Slingshot+'s six packed tables on video (<c>--slingshot-motion</c>, 19.5×9, written at half size; the owner's word of
        /// 2026-12-21): two shots of a good player at each. With <paramref name="quick"/> (<c>--slingshot-motion quick</c>; his word of 2026-12-22: "about
        /// a second, and the second one can be shot") a player in a hurry at the second, the fourth and the last: a tap about once a second, now
        /// and then too early, whatever still falls.
        /// </summary>
        public static void SlingshotMotion(ContentSet content, string folder, bool quick = false)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", Path.GetFileName(folder));
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            int n = 0;
            void Film(float seconds)
            {
                for (int i = 0; i < (int)Math.Round(seconds / Frame); i++)
                {
                    Run(app, p, Frame);
                    using SKImage frame = p.Snapshot();
                    using SKBitmap full = SKBitmap.FromImage(frame);
                    using SKBitmap half = full.Resize(new SKImageInfo((int)(p.Width / 2f), (int)(p.Height / 2f)), new SKSamplingOptions(SKCubicResampler.Mitchell));
                    using SKData png = half.Encode(SKEncodedImageFormat.Png, 90);
                    File.WriteAllBytes(Path.Combine(folder, (n++).ToString("0000") + ".png"), png.ToArray());
                }
            }

            CloseAll(app);
            RunTo(app, p, 1.5f);
            app.OpenSlingshotPhysics();
            Run(app, p, 0.4f);
            SlingshotPhysicsSession s = app.SlingshotPhysics;
            SlingshotRegions r = SlingshotPhysicsLook.Page(safe, p.U(1f));
            foreach (int stage in quick ? new[] { 1, 3, 5 } : Array.Empty<int>())
            {
                s.Show(stage);
                s.Game.AddAcorns(16);
                Run(app, p, 0.2f);
                Film(0.4f);
                var random = new Random(40 + stage);
                float next = app.Now, end = app.Now + (stage == 5 ? 9.5f : 7.2f);
                while (app.Now < end)
                {
                    if (app.Now >= next && s.Game.Items.Count > 0)
                    {
                        (float u, float v) = SlingshotPhysicsBot.Casual(s.Game, random, standing: random.Next(4) > 0);
                        (float x, float y) = SlingshotPhysicsLook.ToScreen(r, u, v);
                        Tap(p, Box.FromCenter(x, y, 2f, 2f));
                        next += random.Next(3) == 0 ? 0.65f : 1.05f;
                    }

                    Film(Frame);
                }
            }

            for (int stage = 0; stage < s.Game.StageCount && !quick; stage++)
            {
                if (stage > 0)
                {
                    s.Show(stage);
                    s.Game.AddAcorns(10);
                }

                var history = new List<(float U, float V)>();
                Run(app, p, 0.2f);
                Film(0.5f);
                for (int shot = 0; shot < 2 && s.Game.Items.Count > 0; shot++)
                {
                    (float u, float v) = SlingshotPhysicsBot.Good(s.Game, history, new Random(stage + (7 * shot)));
                    history.Add((u, v));
                    (float x, float y) = SlingshotPhysicsLook.ToScreen(r, u, v);
                    Tap(p, Box.FromCenter(x, y, 2f, 2f));
                    for (int f = 0; f < 240 && (s.Game.Busy || s.WindUp.Playing(app.Now)); f++)
                    {
                        Film(Frame);
                    }

                    Film(0.3f);
                }
            }
        }

        /// <summary>
        /// The building set's drafts on video (<c>--slingshot-drafts</c>, after <c>--slingshot-camera</c> too, 19.5×9, written at half size):
        /// the same shots at the same things whatever the view, for the owner to choose it by.
        /// </summary>
        public static void SlingshotDraftMotion(ContentSet content, string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "slingshot-drafts-" + (int)PhysicsView.CameraDegrees);
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            int n = 0;
            void Film(float seconds)
            {
                for (int i = 0; i < (int)Math.Round(seconds / Frame); i++)
                {
                    Run(app, p, Frame);
                    using SKImage frame = p.Snapshot();
                    using SKBitmap full = SKBitmap.FromImage(frame);
                    using SKBitmap half = full.Resize(new SKImageInfo((int)(p.Width / 2f), (int)(p.Height / 2f)), new SKSamplingOptions(SKCubicResampler.Mitchell));
                    using SKData png = half.Encode(SKEncodedImageFormat.Png, 90);
                    File.WriteAllBytes(Path.Combine(folder, (n++).ToString("0000") + ".png"), png.ToArray());
                }
            }

            CloseAll(app);
            RunTo(app, p, 1.5f);
            app.OpenSlingshotPhysics();
            Run(app, p, 0.4f);
            SlingshotPhysicsSession s = app.SlingshotPhysics;
            SlingshotRegions r = SlingshotPhysicsLook.Page(safe, p.U(1f));
            // A draft and where on it (x from the tables' middle, y up, cells): the front-most thing there is struck in its middle.
            (int Draft, (float X, float Y)[] Aims)[] shots =
            {
                (2, new[] { (0.64f, 0.9f), (-1.92f, 0.9f) }), (4, new[] { (-0.64f, 0.9f), (1.3f, 0.9f) }), (5, new[] { (-1.3f, 0.3f), (1.95f, 0.9f) }), (7, new[] { (0f, 0.9f), (-1.95f, 0.3f), (0.64f, 1.2f) }),
            };
            foreach ((int draft, (float X, float Y)[] aims) in shots)
            {
                s.Show(draft, PhysicsSetTables.Drafts);
                s.Game.AddAcorns(10);
                Run(app, p, 0.2f);
                Film(0.7f);
                foreach ((float ax, float ay) in aims)
                {
                    PhysicsItem? at = s.Game.Items.Where(i => Math.Abs(i.X - PhysicsView.Mid - ax) < 0.5f && Math.Abs(i.Y - ay) < 1f).OrderBy(i => i.Z).ThenBy(i => Math.Abs(i.X - PhysicsView.Mid - ax) + Math.Abs(i.Y - ay)).FirstOrDefault();
                    if (at == null)
                    {
                        continue;
                    }

                    (float u, float v, _) = PhysicsView.Project(at.X, at.Y, at.Z - 0.3f);
                    (float x, float y) = SlingshotPhysicsLook.ToScreen(r, u, v);
                    Tap(p, Box.FromCenter(x, y, 2f, 2f));
                    for (int f = 0; f < 150 && (f < 100 || s.Game.Busy || s.WindUp.Playing(app.Now)); f++)
                    {
                        Film(Frame);
                    }
                }
            }
        }

        /// <summary>
        /// The bars on video (<c>--bars-motion</c>, 19.5×9 at 30 frames a second, written at half size; the owner's word of
        /// 2026-12-16: "Stage n/y on every bar, two goals instead of three, the filling animated everywhere"): Home's bar filling
        /// to two wins brought back; Sprig's
        /// Garden dug shape by shape, its fill running at each find and onto the checkpoint, its pop and check, Next and the
        /// window's scroll; Bloom's Nectar mixed twice, the fill running with the right ingredients and onto the checkpoint;
        /// Droplet Drop's points left counting down on the bar; Slingshot+'s fill running as things fall off the table.
        /// </summary>
        public static void BarsMotion(ContentSet content, string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "bars-motion");
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            int n = 0;
            void Film(float seconds)
            {
                for (int i = 0; i < (int)Math.Round(seconds / Frame); i++)
                {
                    Run(app, p, Frame);
                    using SKImage frame = p.Snapshot();
                    using SKBitmap full = SKBitmap.FromImage(frame);
                    using SKBitmap half = full.Resize(new SKImageInfo((int)(p.Width / 2f), (int)(p.Height / 2f)), new SKSamplingOptions(SKCubicResampler.Mitchell));
                    using SKData png = half.Encode(SKEncodedImageFormat.Png, 90);
                    File.WriteAllBytes(Path.Combine(folder, (n++).ToString("0000") + ".png"), png.ToArray());
                }
            }

            void Open(Action open)
            {
                CloseAll(app);
                RunTo(app, p, 1.5f);
                open();
                Run(app, p, 0.3f);
            }

            // Home: two wins brought back, its bar filling to them once the page shows (the owner's "yes" of 2026-12-16).
            CloseAll(app);
            RunTo(app, p, 1.5f);
            Film(0.6f);
            app.Meta.SkipTo(31);
            Film(1.6f);

            // Sprig's Garden: each shape dug out, then its passage.
            Open(app.OpenGarden);
            SprigGardenSession garden = app.Garden;
            garden.Game.AddShovels(30);
            Film(0.5f);
            foreach (GardenShape shape in garden.Game.Shapes.ToArray())
            {
                SprigGardenRegions gr = SprigGardenLook.Page(safe, p.U(1f), garden.Game.Width, garden.Game.Height, garden.Game.FitColumns, garden.Game.FitRows);
                foreach ((int x, int y) in shape.Cells)
                {
                    Tap(p, SprigGardenLook.Cell(gr, x, y));
                    Film(0.18f);
                }

                Film(0.9f);
            }

            // The passage to the second garden, its bar scrolling on.
            Film(SprigGardenLook.LandedAfter() + SprigGardenPassage.Seconds + 0.6f);

            // Bloom's Nectar: a mix with the ingredients turned round, then the recipe, then its passage.
            Open(app.OpenNectar);
            BloomNectarSession nectar = app.Nectar;
            nectar.Game.AddDrops(4);
            Film(0.4f);
            void Mix(NectarIngredient[] row)
            {
                BloomNectarRegions nr = BloomNectarScreen.Regions(p, nectar.Game);
                foreach (NectarIngredient kind in row)
                {
                    Tap(p, nr.TrayHits[nectar.Game.Kinds.ToList().IndexOf(kind) + 1]);
                    Film(0.12f);
                }

                Tap(p, nr.Mix);
                Film(BloomNectarLook.RevealSeconds(nectar.Game.Slots) + 0.9f);
            }

            NectarIngredient[] secret = nectar.Game.SecretRecipe.ToArray();
            NectarIngredient[] turned = secret.Skip(1).Concat(secret.Take(1)).ToArray();
            turned[0] = secret[0];
            Mix(turned);
            Mix(secret);
            // The passage to the second recipe, its bar scrolling on (Mix has filmed its first second).
            Film(nectar.AfterDone(nectar.Moments.Ends) - 0.3f);

            // Droplet Drop: two drops, their points counted on the bar and the number going down.
            Open(app.OpenDroplet);
            app.Droplet.Game.AddDrops(4);
            DropletDropRegions dr = DropletDropScreen.Regions(p);
            Film(0.4f);
            Tap(p, dr.StartHits[3]);
            Film(0.6f);
            Tap(p, dr.StartHits[2]);
            Film(0.6f);
            Tap(p, dr.StartHits[3]);
            Film(DropletDropLook.CreditedAfter + 0.6f);

            // Slingshot+: three shots, the fill running as things leave the table.
            Open(app.OpenSlingshotPhysics);
            SlingshotPhysicsGame sling = app.SlingshotPhysics.Game;
            SlingshotRegions sr = SlingshotPhysicsLook.Page(safe, p.U(1f));
            sling.AddAcorns(3);
            Film(0.4f);
            for (int shot = 0; shot < 3 && sling.Items.Count > 0; shot++)
            {
                (float u, float v) = SlingshotPhysicsBot.Simple(sling);
                (float sx, float sy) = SlingshotPhysicsLook.ToScreen(sr, u, v);
                Tap(p, Box.FromCenter(sx, sy, 2f, 2f));
                for (int f = 0; f < 240 && (sling.Busy || app.SlingshotPhysics.WindUp.Winding); f++)
                {
                    Film(Frame);
                }

                Film(0.8f);
            }
        }
    }
}
