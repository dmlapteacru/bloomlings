using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;
using Bloomlings.Tools.SlingshotPhysics;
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
                            p.Text(cell == Large && name == Turns[0].Name ? kinds[k].ToString() : name, x + (wide / 2f), y + heights[k] - (label * 0.6f), DesignTokens.Type.Caption, C.InkBrownSoft, wide * 0.9f);
                        }

                        x += wide;
                    }
                }

                y += heights[k];
                Tell(r, look ?? SlingshotPhysicsVolumeArt.Look, kinds[k]);
            }

            File.WriteAllBytes(output, p.Png());
            Console.WriteLine(output);
            return 0;
        }

        /// <summary>A form's numbers, for its artist: how much there is of it, what is wrong with it, and how far it reaches past its colliders' box.</summary>
        private static void Tell(VolumeRenderer renderer, IVolumeLook look, PhysicsItemKind kind)
        {
            var item = new VolumeItem(kind, 0f, 0f, 0f, PhysicsRotation.Identity, Span(kind));
            if (VolumeForms.Of(look, item) is not { } m)
            {
                return;
            }

            (float w, float h, float d) = PhysicsVolumes.Size(kind, Span(kind));
            float px = 0f, py = 0f, pz = 0f;
            for (int i = 0; i < m.VertexCount; i++)
            {
                (float x, float y, float z) = m.Vertex(i);
                px = Math.Max(px, Math.Abs(x) - (w / 2f));
                py = Math.Max(py, Math.Abs(y) - (h / 2f));
                pz = Math.Max(pz, Math.Abs(z) - (d / 2f));
            }

            Console.WriteLine($"{kind}: {m.VertexCount} vertices, {m.TriangleCount} triangles, {m.Parts} pieces, sheet {m.Sheet.Width} x {m.Sheet.Height}, past its box by {px:0.000}, {py:0.000}, {pz:0.000} cells{SlingshotFormCheck.Warnings(m)}");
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
            Materials(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(output))!, Path.GetFileNameWithoutExtension(output) + "-materials.png"));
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
        /// Every table as placed (<see cref="PhysicsItems.Stages"/>), as the page draws it: a picture each in
        /// <paramref name="folder"/> (<paramref name="name"/>-1.png to -6.png) and all of them side by side (-all.png).
        /// </summary>
        public static int Tables(string folder, string name, IReadOnlyList<PhysicsStage>? drafts = null)
        {
            // Drafts (the building set's, <see cref="PhysicsSetTables"/>) stand on the tables they name.
            int Columns = drafts == null ? 3 : 4;
            IReadOnlyList<PhysicsStage> stages = drafts ?? PhysicsItems.Stages;
            Directory.CreateDirectory(folder);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            SlingshotRegions r = SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));
            VolumeViewport view = SlingshotPhysicsLook.View(r);
            int top = Math.Max(0, (int)view.Y(5.1f)), height = (int)view.Y(-1.2f) - top, count = stages.Count, w = 720, h = height * w / 1080;
            using SKSurface sheet = SKSurface.Create(new SKImageInfo(w * Columns, h * ((count + Columns - 1) / Columns)));
            for (int s = 0; s < count; s++)
            {
                var session = new SlingshotPhysicsSession();
                if (drafts == null)
                {
                    session.Show(s);
                }
                else
                {
                    session.Show(s, drafts);
                }

                for (int i = 0; i < 30; i++)
                {
                    session.Update(i / 30f);
                }

                p.BeginFrame();
                if (stages[s].Boards.Count == 1)
                {
                    SlingshotPhysicsScreen.Moment(p, r, session);
                }
                else
                {
                    OnBoards(p, r, view, stages[s]);
                }

                using SKImage page = p.Snapshot();
                using SKImage table = page.Subset(new SKRectI(0, top, 1080, top + height));
                using SKData data = table.Encode(SKEncodedImageFormat.Png, 90);
                File.WriteAllBytes(Path.Combine(folder, name + "-" + (s + 1) + ".png"), data.ToArray());
                sheet.Canvas.DrawImage(table, SKRect.Create(s % Columns * w, s / Columns * h, w, h), new SKSamplingOptions(SKCubicResampler.Mitchell));
            }

            using SKImage all = sheet.Snapshot();
            using SKData sheetData = all.Encode(SKEncodedImageFormat.Png, 90);
            string output = Path.Combine(folder, name + "-all.png");
            File.WriteAllBytes(output, sheetData.ToArray());
            Console.WriteLine(output);
            return 0;
        }

        /// <summary>A stage on more tables than one as placed, over the page's scene: a drawn table for each of its boards (until the page draws them itself).</summary>
        private static void OnBoards(SkiaPainter p, SlingshotRegions r, VolumeViewport view, PhysicsStage stage)
        {
            SlingshotPhysicsArt.Garden(p, r, p.Width, p.Height);
            VolumeRenderer renderer = SlingshotPhysicsVolumeArt.NewRenderer();
            renderer.Begin();
            foreach (PhysicsBoard board in stage.Boards)
            {
                SlingshotPhysicsVolumeArt.AddTable(renderer, board.X - (board.Width / 2f), board.Width, board.Depth);
            }

            for (int i = 0; i < stage.Placements.Count; i++)
            {
                PhysicsPlacement at = stage.Placements[i];
                renderer.Add(new VolumeItem(at.Kind, at.X, at.Y, at.Z, at.Rotation, at.Span, design: SlingshotPhysicsBreaks.Design(at, i, stage.Placements), id: i));
            }

            SlingshotPhysicsVolumeArt.Paint(p, renderer.Build(), view);
        }

        /// <summary>
        /// Twelve moments of one shot on table <paramref name="table"/> (1–6, or a trial pack's name, <see cref="TrialPacks"/>) at
        /// the view-plane point (u, v) (cells: u from the table's left end, v up from its middle line), as the page draws them:
        /// before it, in flight, at the strike and after.
        /// </summary>
        public static int Film(string table, float u, float v, string output)
        {
            float[] at = { 0f, 0.1f, 0.2f, 0.25f, 0.32f, 0.42f, 0.55f, 0.75f, 1f, 1.4f, 2f, 3f };
            const int Columns = 4;
            const float Shrink = 0.62f;
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            SlingshotRegions r = SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));
            VolumeViewport view = SlingshotPhysicsLook.View(r);
            var session = new SlingshotPhysicsSession();
            int trial = TrialPacks.Names.ToList().IndexOf(table);
            if (table.StartsWith("draft-", StringComparison.Ordinal))
            {
                session.Show(int.Parse(table.AsSpan(6), provider: System.Globalization.CultureInfo.InvariantCulture) - 1, PhysicsSetTables.Drafts);
            }
            else if (trial >= 0)
            {
                session.Show(trial, TrialPacks.Stages);
            }
            else
            {
                session.Show(Math.Max(1, Math.Min(PhysicsItems.Stages.Count, int.Parse(table, System.Globalization.CultureInfo.InvariantCulture))) - 1);
            }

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

        /// <summary>Every whole material of the sheets' painter as a swatch (1 × 0.6 cells, twice the size it is kept at), for choosing one.</summary>
        private static void Materials(string output)
        {
            var layout = new SheetLayout(860);
            var paints = new (string Name, Action<SheetPainter, VolumeRegion> Paint, bool Ball)[]
            {
                ("Wood", (s, r) => s.Wood(r, C.WoodMid.Mix(C.ButtonOrange, 0.34f).Lighten(0.12f), 3), false),
                ("Wood, dark", (s, r) => s.Wood(r, C.WoodDarkTop, 8, 0.6f), false),
                ("EndGrain", (s, r) => s.EndGrain(r, C.WoodMid.Mix(C.ButtonOrange, 0.34f).Lighten(0.12f), 5), false),
                ("Clay", (s, r) => s.Clay(r, C.ButtonOrange.Mix(C.BadgeHard, 0.4f), 3), false),
                ("Porcelain + Bands", (s, r) => { s.Porcelain(r, Rgba.White.Mix(C.CreamTop, 0.2f), 3); s.Bands(r, 5, (0.1f, 0.2f, C.LotusFill), (0.25f, 0.28f, C.MedalGold), (0.85f, 1f, C.ButtonBlue)); }, false),
                ("Tin", (s, r) => s.Tin(r, C.MedalSilver, 3), false),
                ("Tin, spangled", (s, r) => s.Tin(r, C.MedalSilver, 3, 1f), false),
                ("Enamel", (s, r) => s.Enamel(r, C.ButtonBlue, 3), false),
                ("Rubber, seam", (s, r) => s.Rubber(r, C.MedalGold, 3, 1f, true), false),
                ("Masonry", (s, r) => s.Masonry(r, C.StoneFace, 3), false),
                ("Masonry + MossFringe", (s, r) => { s.Masonry(r, C.StoneFace, 5); s.MossFringe(r, C.StoneMoss, 3, 0.18f); }, false),
                ("Moss", (s, r) => s.Moss(r, C.StoneMoss, 3), false),
                ("Brick", (s, r) => s.Brick(r, C.BadgeHard.Mix(C.WoodDark, 0.35f), 3), false),
                ("Cloth", (s, r) => s.Cloth(r, Rgba.White, C.BadgeHard, 3), false),
                ("Rope", (s, r) => s.Rope(r.Part(0f, 0.4f, 1f, 0.55f), C.WoodLight, 3), false),
                ("Jam", (s, r) => s.Jam(r, C.BadgeHard, 3, C.MedalGold), false),
                ("Drips", (s, r) => { s.Clay(r, C.ButtonOrange.Mix(C.WoodDarkTop, 0.4f), 3, 0f); s.Drips(r, C.MedalGold.Mix(C.ButtonOrange, 0.5f), 3, 0.4f, 5); }, false),
                ("Soil", (s, r) => s.Soil(r, C.WoodDark.Darken(0.35f), 3), false),
                ("LeafBlade", (s, r) => s.LeafBlade(r.Part(0.3f, 0f, 0.7f, 1f), C.StoneMoss, 3), false),
                ("Wood + Crack, Nail, Groove", (s, r) => { s.Wood(r, C.WoodMid.Mix(C.ButtonOrange, 0.34f).Lighten(0.12f), 9); s.Groove(r, 0f, 0.7f, 1f, 0.7f); s.Nail(r, 0.1f, 0.85f); s.Nail(r, 0.9f, 0.85f); s.Crack(r, 0.05f, 0.1f, 0.85f, 0.6f, 4); }, false),
                ("Stone (ball)", (s, r) => s.Stone(r, C.TileStone, 3), true),
                ("Stone + moss (ball)", (s, r) => s.Stone(r, C.TileStone, 3, 1f, 0.45f), true),
                ("Apple (ball)", (s, r) => s.Apple(r, C.BadgeHard, C.MedalGold, C.StoneMoss.Lighten(0.2f), 3), true),
                ("Wool (ball)", (s, r) => s.Wool(r, C.LotusFill, 3), true),
            };
            VolumeRegion[] regions = Array.ConvertAll(paints, _ => layout.Take(192, 116));
            VolumeSheet sheet = layout.Sheet("review/materials", s =>
            {
                for (int i = 0; i < paints.Length; i++)
                {
                    paints[i].Paint(s, regions[i]);
                }
            });
            using var p = new SkiaPainter(1720, 2 * (((paints.Length + 3) / 4 * 150) + 10), new Insets(0, 0));
            p.BeginFrame();
            p.FillRect(new Box(0f, 0f, p.Width, p.Height), C.CreamTop);
            MeshTexture picture = MeshTexture.Made("sheet/review/materials", sheet.Width, sheet.Height, sheet.Pixels);
            for (int i = 0; i < paints.Length; i++)
            {
                VolumeRegion r = regions[i];
                float x = 24f + ((i % 4) * 424f), y = 16f + ((i / 4) * 300f), w = r.Width * 2f, h = r.Height * 2f, u0 = r.X / (float)sheet.Width, v0 = r.Y / (float)sheet.Height, u1 = (r.X + r.Width) / (float)sheet.Width, v1 = (r.Y + r.Height) / (float)sheet.Height;
                p.Triangles(picture, new[] { x, y, x + w, y, x + w, y + h, x, y, x + w, y + h, x, y + h }, new[] { u0, v0, u1, v0, u1, v1, u0, v0, u1, v1, u0, v1 }, 0, 6, 1f);
                p.Text(paints[i].Name, x + (w / 2f), y + h + 24f, DesignTokens.Type.Caption, C.InkBrown, w * 0.9f);
            }

            File.WriteAllBytes(output, p.Png());
            Console.WriteLine(output);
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
            yield return On(PhysicsItemKind.HoneyPot, 4.7f, 0.2f);
            yield return Turned(PhysicsItemKind.Cup, 5.35f, -0.75f, 0f, -0.5f);
            yield return On(PhysicsItemKind.Cup, 4.95f, -0.7f, 0f, PhysicsPose.LyingZ);
        }
    }
}
