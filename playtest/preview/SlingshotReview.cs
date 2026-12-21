using System;
using System.Collections.Generic;
using System.IO;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;
using SkiaSharp;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The review sheets of Slingshot+'s things, drawn by the page's own renderer and painter: <c>--slingshot-lineup</c> every kind
    /// large (300 pixels a cell) upright, lying along, lying toward the viewer, turned and in three free turns, and the same at
    /// the game's size; <c>--slingshot-forms</c> the sample forms (<see cref="SlingshotFormsDemo"/>); <c>--slingshot-film</c>
    /// twelve moments of one shot on the page.
    /// </summary>
    public static class SlingshotReview
    {
        /// <summary>The pixels of a cell on the sheets: large, and the game's on a 1080-pixel page.</summary>
        private const float Large = 300f, Game = 147f;

        private static readonly (string Name, Func<PhysicsItemKind, float, VolumeItem> Make)[] Turns =
        {
            ("upright", (k, s) => new VolumeItem(k, 0f, 0f, 0f, PhysicsRotation.Identity, s)),
            ("along", (k, s) => new VolumeItem(k, 0f, 0f, 0f, PhysicsRotation.Of(PhysicsPose.LyingX), s)),
            ("toward", (k, s) => new VolumeItem(k, 0f, 0f, 0f, PhysicsRotation.Of(PhysicsPose.LyingZ), s)),
            ("turned", (k, s) => new VolumeItem(k, 0f, 0f, 0f, PhysicsRotation.Of(PhysicsPose.Turned), s)),
            ("hit, turned 35°", (k, s) => new VolumeItem(k, 0f, 0f, 0f, PhysicsRotation.About(0f, 1f, 0f, -0.61f), s, 1, 2)),
            ("tipping", (k, s) => new VolumeItem(k, 0f, 0f, 0f, PhysicsRotation.About(0f, 0f, 1f, -0.7f).After(PhysicsRotation.About(1f, 0f, 0f, 0.55f)).After(PhysicsRotation.About(0f, 1f, 0f, 0.6f)), s)),
            ("over", (k, s) => new VolumeItem(k, 0f, 0f, 0f, PhysicsRotation.About(0f, 0f, 1f, 2.3f).After(PhysicsRotation.About(1f, 0f, 0f, 0.5f)).After(PhysicsRotation.About(0f, 1f, 0f, -0.7f)), s)),
        };

        /// <summary>Every kind of a look (or some), a row each.</summary>
        public static int Lineup(string output, IReadOnlyList<PhysicsItemKind>? only = null, IVolumeLook? look = null, float large = Large)
        {
            var kinds = new List<PhysicsItemKind>(only ?? (PhysicsItemKind[])Enum.GetValues(typeof(PhysicsItemKind)));
            float column = 1.62f * large, small = 1.62f * Game, label = 40f;
            int width = (int)(Turns.Length * (column + small)) + 40;
            var heights = new List<float>();
            float height = 30f;
            foreach (PhysicsItemKind kind in kinds)
            {
                (float w, float h, float d) = PhysicsVolumes.Size(kind, Span(kind));
                float tall = Math.Min(1.72f, Math.Max(h, Math.Max(w, d)) + 0.34f);
                heights.Add((tall * large) + label);
                height += heights[^1];
            }

            using var p = new SkiaPainter(width, (int)height, new Insets(0, 0));
            p.BeginFrame();
            p.FillRoundGradient(new Box(0f, 0f, width, height), 0f, C.CreamTop, C.WoodLight.Mix(C.CreamFace, 0.5f));
            VolumeRenderer r = look == null ? SlingshotPhysicsVolumeArt.NewRenderer() : new VolumeRenderer(look);
            r.Caches = false;
            float y = 20f;
            for (int k = 0; k < kinds.Count; k++)
            {
                float x = 20f;
                foreach (float cell in new[] { large, Game })
                {
                    foreach ((string name, Func<PhysicsItemKind, float, VolumeItem> make) in Turns)
                    {
                        float wide = 1.62f * cell;
                        r.Begin();
                        r.Add(make(kinds[k], Span(kinds[k])));
                        SlingshotPhysicsVolumeArt.Paint(p, r.Build(), new VolumeViewport(x + (wide / 2f), y + ((heights[k] - label) / 2f), cell));
                        if (cell == large)
                        {
                            p.Text(kinds[k] + ", " + name, x + (wide / 2f), y + heights[k] - (label * 0.6f), DesignTokens.Type.Caption, C.InkBrownSoft, wide * 0.5f);
                        }

                        x += wide;
                    }
                }

                y += heights[k];
            }

            File.WriteAllBytes(output, p.Png());
            Console.WriteLine(output);
            return 0;
        }

        private static float Span(PhysicsItemKind kind) => PhysicsVolumes.Spans(kind) ? 1.4f : 0f;

        /// <summary>The sample forms: each in the sheet's turns, then together on a table at the game's size and twice it.</summary>
        public static int Forms(string output)
        {
            var look = new SlingshotFormsDemo();
            PhysicsItemKind[] kinds =
            {
                PhysicsItemKind.Jar, PhysicsItemKind.Cup, PhysicsItemKind.Boot, PhysicsItemKind.WateringCan, PhysicsItemKind.Crate, PhysicsItemKind.HoneyPot, PhysicsItemKind.Birdhouse, PhysicsItemKind.Plate, PhysicsItemKind.Brick,
            };
            Lineup(output, kinds, look);
            string scene = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(output))!, Path.GetFileNameWithoutExtension(output) + "-table.png");
            using var p = new SkiaPainter(2100, 1560, new Insets(0, 0));
            p.BeginFrame();
            p.FillRoundGradient(new Box(0f, 0f, 2100f, 1560f), 0f, C.CreamTop, C.WoodLight.Mix(C.CreamFace, 0.5f));
            foreach ((float cell, float x, float y) in new[] { (Large, 60f, 1280f), (Game, 1080f, 420f) })
            {
                var r = new VolumeRenderer(look);
                r.Begin();
                SlingshotPhysicsVolumeArt.AddTable(r, floor: -0.8f);
                foreach (VolumeItem item in Scene())
                {
                    r.Add(item);
                }

                SlingshotPhysicsVolumeArt.Paint(p, r.Build(), new VolumeViewport(x, y, cell));
            }

            File.WriteAllBytes(scene, p.Png());
            Console.WriteLine(scene);
            return 0;
        }

        /// <summary>
        /// Twelve moments of one shot on table <paramref name="table"/> (1–6) at the view-plane point (u, v) (cells: u from the
        /// table's left end, v up from its middle line), as the page draws them: before it, in flight, at the strike and after.
        /// </summary>
        public static int Film(int table, float u, float v, string output)
        {
            float[] at = { 0f, 0.3f, 0.43f, 0.5f, 0.6f, 0.75f, 0.95f, 1.2f, 1.5f, 2f, 2.8f, 4f };
            const int Columns = 4;
            const float Shrink = 0.62f;
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            SlingshotRegions r = SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));
            VolumeViewport view = SlingshotPhysicsLook.View(r);
            var session = new SlingshotPhysicsSession();
            session.Show(Math.Max(1, Math.Min(PhysicsItems.Stages.Count, table)) - 1);

            float now = 0f, fired = -1f;
            session.Update(now);
            for (int i = 0; i < 30; i++)
            {
                session.Update(now += 1f / 30f);
            }

            int top = Math.Max(0, (int)view.Y(5.2f)), height = (int)view.Y(-3f) - top, w = (int)(1080 * Shrink), h = (int)(height * Shrink), rows = (at.Length + Columns - 1) / Columns;
            using SKSurface sheet = SKSurface.Create(new SKImageInfo((w * Columns) + 8, ((h + 34) * rows) + 8));
            sheet.Canvas.Clear(SKColors.White);
            using var ink = new SKPaint { Color = SKColors.Black, IsAntialias = true };
            using var font = new SKFont(SKTypeface.Default, 22f);
            int before = session.Game.Items.Count;
            for (int k = 0; k < at.Length; k++)
            {
                if (k == 1)
                {
                    fired = now;
                    if (!session.FireAt(u, v))
                    {
                        Console.Error.WriteLine("the shot was not taken");
                    }
                }

                while (fired >= 0f && now + 1e-4f < fired + at[k])
                {
                    session.Update(now += Math.Min(1f / 60f, fired + at[k] - now));
                }

                p.BeginFrame();
                SlingshotPhysicsScreen.Moment(p, r, session);
                using SKImage image = p.Snapshot();
                int x = 4 + ((k % Columns) * w), y = 4 + ((k / Columns) * (h + 34));
                sheet.Canvas.DrawImage(image, new SKRect(0, top, 1080, top + height), new SKRect(x, y, x + w - 4, y + h), new SKSamplingOptions(SKCubicResampler.Mitchell));
                sheet.Canvas.DrawText($"{at[k]:0.00} s, {session.Game.Items.Count} left of {before}", x + 8, y + h + 24, font, ink);
            }

            using SKImage film = sheet.Snapshot();
            using SKData data = film.Encode(SKEncodedImageFormat.Png, 90);
            File.WriteAllBytes(output, data.ToArray());
            Console.WriteLine(output);
            return 0;
        }

        private static IEnumerable<VolumeItem> Scene()
        {
            VolumeItem On(PhysicsItemKind kind, float x, float z, float floor = 0f, PhysicsPose pose = PhysicsPose.Upright) => VolumeItem.Resting(kind, pose, x, z, floor);
            VolumeItem Turned(PhysicsItemKind kind, float x, float z, float floor, float turn)
            {
                float h = PhysicsVolumes.Size(kind).Height;
                return new VolumeItem(kind, x, floor + (h / 2f), z, PhysicsRotation.About(0f, 1f, 0f, turn));
            }

            // Two rows of jars and a crate behind, a wall of bricks, a pile of plates with a cup on it.
            yield return On(PhysicsItemKind.Crate, 0.7f, 0.4f);
            yield return On(PhysicsItemKind.Crate, 1.76f, 0.4f);
            yield return Turned(PhysicsItemKind.Birdhouse, 1.2f, 0.4f, 0.94f, -0.35f);
            for (int i = 0; i < 6; i++)
            {
                yield return On(PhysicsItemKind.Jar, 0.62f + (0.82f * (i % 3)), i < 3 ? -0.62f : 0.44f, i < 3 ? 0f : 2.2f);
            }

            for (int row = 0; row < 4; row++)
            {
                for (int i = 0; i < 2; i++)
                {
                    yield return On(PhysicsItemKind.Brick, 3.12f + (0.91f * i) + ((row & 1) * 0.2f), 0.35f, 0.32f * row);
                }
            }

            yield return On(PhysicsItemKind.HoneyPot, 3.2f, 0.35f, 1.28f);
            yield return On(PhysicsItemKind.WateringCan, 4.15f, 0.35f, 1.28f);
            for (int i = 0; i < 4; i++)
            {
                yield return On(PhysicsItemKind.Plate, 3.3f, -0.5f, 0.1f * i);
            }

            yield return On(PhysicsItemKind.Cup, 3.3f, -0.5f, 0.41f);
            yield return Turned(PhysicsItemKind.Boot, 4.5f, -0.55f, 0f, 0.3f);
            yield return On(PhysicsItemKind.HoneyPot, 5.6f, 0.2f);
            yield return Turned(PhysicsItemKind.Cup, 5.35f, -0.75f, 0f, -0.5f);
            yield return On(PhysicsItemKind.Cup, 6.1f, -0.7f, 0f, PhysicsPose.LyingZ);
        }
    }
}
