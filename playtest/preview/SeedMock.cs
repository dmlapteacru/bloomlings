using System;
using System.Collections.Generic;
using System.IO;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Rounds;
using Bloomlings.Core.Variants;
using Bloomlings.Playtest.Design;
using SkiaSharp;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// <c>--seed &lt;out dir&gt; [A|B]</c>: the look mock of 2026-12-28 for the owner (levels 451–500, nothing in the rules yet): Bloom's
    /// seed (17 §8 «Bloom Семечко»). One pod carries a seed: the pod that will grow from it (its colour and number) and the
    /// two columns it may be planted in show from the level's start. When all of the pod's work is done the level waits,
    /// Bloom holds the grown pod up and the player plants it on top of one of the two columns. Two looks: A a sprout (the new
    /// pod hangs on a stem with leaves, the two columns stand in beds and make room for it), B a seed (a seed-shaped token,
    /// an empty socket of the same shape on each of the two columns). Drawn over a preview copy of L417 shown as level 451, played by the
    /// game's screen. The rules know no seed: the new pod stands on its column's top from the start, hidden, and the script
    /// never taps that column before the planting. Review material only: the hooks it sets
    /// (<see cref="RoundPainter.MockTray"/>, <see cref="RoundPainter.MockPod"/>, <see cref="RoundPainter.MockOnPod"/>) stay null
    /// in the game.
    /// </summary>
    public static partial class ChannelShutterMock
    {
        private const int SeedLeft = 0;
        private const int SeedParentColumn = 1;
        private const int SeedRight = 2;

        /// <summary>The grown pod in Bloom's hands, as a share of a pod.</summary>
        private const float HeldShare = 0.8f;

        // The tray: Кора 20 with the seed, Лепесток 24 (first in the left column, hidden until it is planted).
        private static readonly (char, int)[][] SeedTray =
        {
            new[] { ('P', 24), ('Y', 32), ('K', 40), ('A', 48) },
            new[] { ('E', 20), ('M', 36), ('C', 40) },
            new[] { ('G', 42), ('R', 30), ('E', 50) },
            new[] { ('E', 44), ('P', 50), ('G', 46) },
        };

        private sealed class SeedState
        {
            public string Variant = "A";
            public int Parent;
            public int Child;

            // The times of the show (the painter's clock), −1 before each.
            public float FreedAt = -1f;
            public float RipeAt = -1f;
            public float PickedAt = -1f;
            public Box From;

            public const float Hop = 0.5f;
            public const float Grow = 0.45f;
            public const float Fly = 0.5f;
            public const float Settle = 0.45f;

            public bool Choosing => RipeAt >= 0f && PickedAt < 0f;

            /// <summary>Planted and settled: from here the game draws the column itself.</summary>
            public bool Done(float now) => PickedAt >= 0f && now >= PickedAt + Fly + Settle;
        }

        public static int WriteSeed(string root, string outDir, string? only)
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
            string data = Path.Combine(Path.GetTempPath(), "bloomlings-seed-mock-" + Guid.NewGuid().ToString("N"));
            bool film = Environment.GetEnvironmentVariable("BLOOMLINGS_MOCK_STILLS") == null;
            try
            {
                using var painter = new SkiaPainter(1080, 2340, new Insets(110, 63));
                using var big = new SkiaPainter(2160, 4680, new Insets(220, 126));
                var app = new DesignApp(data, empty, new Silence(), false, rounds: rounds);
                app.Meta.Save.Progression.HighestCompletedLevel = 450;
                var rig = new Rig(app, painter, big);
                foreach (string variant in new[] { "A", "B" })
                {
                    if (only == null || only == variant)
                    {
                        Seed(rig, rounds.GetLevel(417), variant, film);
                    }
                }

                app.Dispose();
                return 0;
            }
            finally
            {
                RoundPainter.MockTray = null;
                RoundPainter.MockPod = null;
                RoundPainter.MockOnPod = null;
                if (Directory.Exists(data))
                {
                    Directory.Delete(data, true);
                }
            }
        }

        private static void Seed(Rig rig, RoundLevel src, string variant, bool film)
        {
            RoundLevel level = Copy(src, 451, RowsTop(src), src.Entries, SeedTray);
            var m = new SeedState { Variant = variant, Parent = level.Tray[SeedParentColumn][0], Child = level.Tray[SeedLeft][0] };
            RoundPainter.MockTray = (p, s, r, layer) => SeedTrayLayer(p, s, r, layer, m);
            RoundPainter.MockPod = (s, r, column, pod, row) => SeedPod(rig.Painter.Now, r, column, pod, row, m);
            RoundPainter.MockOnPod = (p, s, pod, cube) =>
            {
                if (pod == m.Parent)
                {
                    m.From = SeedToken(cube);
                    SeedOnPod(p, cube, m);
                }
            };
            string tag = "seed-" + variant;
            rig.Open(level);
            rig.Run(0.6f);
            Box crop = SeedCrop(rig);
            rig.Still(tag + "-1-start", crop);
            if (film)
            {
                rig.StartClip(tag);
            }

            rig.Run(1.2f);
            rig.TapTop(SeedParentColumn);
            rig.Run(0.8f);
            rig.TapTop(3);
            rig.Run(0.9f);
            rig.Still(tag + "-2-working", crop);
            for (int f = 0; f < Fps * 40f && m.RipeAt < 0f; f++)
            {
                rig.Frame(1f / Fps);
                RoundAnimator a = rig.S.Animator;
                bool seated = a.PlaceOf(m.Parent) >= 0;
                if (m.FreedAt < 0f && !seated && a.Remaining(m.Parent) == 0)
                {
                    m.FreedAt = rig.Painter.Now;
                }

                if (m.FreedAt >= 0f && rig.Painter.Now >= m.FreedAt + SeedState.Hop + 0.25f && SeedWorkDone(rig.S.Play.Timeline, m.Parent))
                {
                    m.RipeAt = rig.Painter.Now;
                }
            }

            // The level waits (no model time passes) while the player looks where to plant it.
            Hold(rig, 1.5f);
            rig.Still(tag + "-3-choice", crop);
            Hold(rig, 1.3f);
            m.PickedAt = rig.Painter.Now;
            Hold(rig, SeedState.Fly * 0.55f);
            rig.Still(tag + "-4-planting", crop);
            Hold(rig, (SeedState.Fly * 0.45f) + SeedState.Settle + 0.08f);
            rig.Run(0.6f);
            rig.Still(tag + "-5-planted", crop);
            rig.Run(0.5f);
            rig.TapTop(SeedLeft);
            rig.Run(3.2f);
            if (film)
            {
                rig.EndClip();
            }
        }

        /// <summary>Every cube of the pod's work is cleared; those walking home are not waited for (17 §8).</summary>
        private static bool SeedWorkDone(RoundTimeline t, int pod)
        {
            foreach (RoundCourier walker in t.Couriers)
            {
                if (walker.Pod == pod && walker.Clear > t.Now)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Frames with the level's clock standing still (the painter's runs on: the choice waits for the player).</summary>
        private static void Hold(Rig rig, float seconds)
        {
            int n = (int)Math.Round(seconds * Fps);
            for (int i = 0; i < n; i++)
            {
                rig.Painter.Now += 1f / Fps;
                rig.Frame(0f);
            }
        }

        private static Box SeedCrop(Rig rig)
        {
            ReferenceGameplayRegions r = RoundPainter.Layout(rig.Painter, rig.S, RoundPainter.HasBoosters(rig.S), RoundPainter.Badge(rig.S).HasValue).Regions;
            Box slot = r.Slots[0];
            Box last = r.Pod(0, r.PodRows - 1);
            return new Box(6f, slot.Top - (slot.Height * 1.7f), 1074f, last.Bottom + 24f);
        }

        // ---- The columns ----

        /// <summary>How far the column has made room for the new pod, in rows: 0 before the choice, 1 with it on top.</summary>
        private static float SeedShift(float now, int column, SeedState m)
        {
            if (m.RipeAt < 0f)
            {
                return 0f;
            }

            float opened = m.Variant == "A" ? Smooth(Clamp01((now - m.RipeAt - 0.1f) / 0.4f)) : 0f;
            if (m.PickedAt < 0f)
            {
                return opened;
            }

            float since = now - m.PickedAt;
            return column == SeedLeft
                ? Math.Max(opened, Smooth(Clamp01((since - (SeedState.Fly * 0.92f)) / 0.3f)))
                : opened * (1f - Smooth(Clamp01((since - 0.15f) / 0.4f)));
        }

        private static RoundPainter.MockPodAt? SeedPod(float now, ReferenceGameplayRegions r, int column, int pod, int row, SeedState m)
        {
            if ((column != SeedLeft && column != SeedRight) || m.Done(now))
            {
                return null;
            }

            if (pod == m.Child)
            {
                return new RoundPainter.MockPodAt(true, default, default, 0, 0f);
            }

            float at = (column == SeedLeft ? row - 1 : row) + SeedShift(now, column, m);
            int last = r.PodRows - 1;
            if (at > last + 0.98f)
            {
                return new RoundPainter.MockPodAt(true, default, default, 0, 0f);
            }

            float pitch = r.Pod(column, 1).Top - r.Pod(column, 0).Top;
            bool covered = column == SeedLeft && m.PickedAt >= 0f && now - m.PickedAt > SeedState.Fly * 0.8f;
            int depth = (column == SeedLeft ? row - 1 : row) + (covered ? 1 : 0);
            Box layout = r.Pod(column, Math.Min(last, Math.Max(0, (int)Math.Round(at))));
            Box drawn = r.Pod(column, 0).Offset(0f, at * pitch);
            return new RoundPainter.MockPodAt(false, layout, drawn, depth, at > last ? 1f - (at - last) : 1f);
        }

        // ---- The layers ----

        private static void SeedTrayLayer(IPainter p, RoundLevelScreen s, ReferenceGameplayRegions r, RoundPainter.MockTrayLayer layer, SeedState m)
        {
            float now = p.Now;
            SKCanvas cv = ((SkiaPainter)p).Canvas;
            switch (layer)
            {
                case RoundPainter.MockTrayLayer.BehindPlaces:
                    SeedBloom(p, cv, r, m, now);
                    break;

                case RoundPainter.MockTrayLayer.UnderPods:
                    if (m.Variant == "A")
                    {
                        SeedBed(p, cv, r, SeedLeft, m, now);
                        SeedBed(p, cv, r, SeedRight, m, now);
                    }

                    break;

                default:
                    if (m.Variant == "B")
                    {
                        SeedSocket(p, cv, r, SeedLeft, m, now);
                        SeedSocket(p, cv, r, SeedRight, m, now);
                    }

                    SeedChoice(p, cv, s, r, m, now);
                    break;
            }
        }

        private static float SeedMarksAlpha(float now, SeedState m) => m.PickedAt < 0f ? 1f : 1f - Clamp01((now - m.PickedAt - SeedState.Fly) / SeedState.Settle);

        /// <summary>A's garden bed behind a column the new pod may be planted in: a soft green strip with two leaves at its top.</summary>
        private static void SeedBed(IPainter p, SKCanvas cv, ReferenceGameplayRegions r, int column, SeedState m, float now)
        {
            float alpha = SeedMarksAlpha(now, m);
            if (alpha <= 0f)
            {
                return;
            }

            Box top = r.Pod(column, 0);
            Box last = r.Pod(column, r.PodRows - 1);
            float w = top.Width;
            var bed = new Box(top.Left - (w * 0.15f), top.Top - (w * 0.13f), top.Right + (w * 0.15f), last.Bottom + (w * 0.13f));
            float glow = m.Choosing ? 0.5f + (0.5f * (float)Math.Sin((now - m.RipeAt) * 4.2f)) : 0f;
            p.PushAlpha(alpha);
            p.FillRound(bed, w * 0.24f, new Rgba(150, 214, 96).WithAlpha(0.42f + (0.12f * glow)));
            p.StrokeRound(bed, w * 0.24f, w * 0.035f, new Rgba(214, 246, 150).WithAlpha(0.85f + (0.15f * glow)));
            var vector = new SkiaVectorCanvas(cv);
            float x = bed.CenterX, y = bed.Top + (w * 0.02f);
            BudArt.OneLeaf(vector, new VPoint(x, y), new VPoint(x - (w * 0.25f), y - (w * 0.13f)), w * 0.075f, 0.12f, w * 0.12f);
            BudArt.OneLeaf(vector, new VPoint(x, y), new VPoint(x + (w * 0.25f), y - (w * 0.13f)), w * 0.075f, -0.12f, w * 0.12f);
            p.PopAlpha();
        }

        /// <summary>B's empty socket, the seed's own shape, on the corner of a column's top: that is where the seed may go.</summary>
        private static void SeedSocket(IPainter p, SKCanvas cv, ReferenceGameplayRegions r, int column, SeedState m, float now)
        {
            float alpha = m.PickedAt < 0f ? 1f : column == SeedLeft ? 1f - Clamp01((now - m.PickedAt - SeedState.Fly) / 0.12f) : 1f - Clamp01((now - m.PickedAt) / 0.35f);
            if (alpha <= 0f)
            {
                return;
            }

            Box cube = PodChip.Cube(r.Pod(column, 0)).Frame;
            Box token = SeedToken(cube);
            float open = m.Choosing || m.PickedAt >= 0f ? Smooth(Clamp01((now - m.RipeAt) / 0.35f)) : 0f;
            float beat = m.Choosing ? 0.5f + (0.5f * (float)Math.Sin((now - m.RipeAt) * 4.6f)) : 0f;
            float k = 0.9f + (open * (0.14f + (0.12f * beat)));

            // It grows away from the cube, so the number under it stays clear.
            token = new Box(token.Left + (token.Width * 0.08f), token.Bottom - (token.Height * (0.04f + k)), token.Left + (token.Width * (0.08f + k)), token.Bottom - (token.Height * 0.04f));
            using SKPath path = SeedPath(token);
            float w = token.Width;
            p.PushAlpha(alpha);
            if (open > 0f)
            {
                using SKPaint halo = Stroke(new SKColor(255, 226, 96, (byte)(open * (120 + (110 * beat)))), w * 0.36f);
                halo.MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, w * 0.07f);
                cv.DrawPath(path, halo);
            }

            cv.DrawPath(path, Stroke(open > 0.5f ? new SKColor(255, 222, 92) : SKColors.White, w * 0.15f));
            using (SKPaint hollow = Fill(SKColors.White))
            {
                using SKShader shade = SKShader.CreateLinearGradient(new SKPoint(token.CenterX, token.Top), new SKPoint(token.CenterX, token.Bottom), new[] { new SKColor(24, 66, 62), new SKColor(52, 112, 98) }, null, SKShaderTileMode.Clamp);
                hollow.Shader = shade;
                cv.DrawPath(path, hollow);
            }

            // A plus in the hollow: something goes in here.
            float a = w * 0.17f, y = token.CenterY + (token.Height * 0.09f);
            using (SKPaint plus = Stroke(new SKColor(255, 255, 255, 215), w * 0.1f))
            {
                cv.DrawLine(token.CenterX - a, y, token.CenterX + a, y, plus);
                cv.DrawLine(token.CenterX, y - a, token.CenterX, y + a, plus);
            }

            p.PopAlpha();
        }

        // ---- The seed on its pod ----

        /// <summary>The box of the new pod's token on the cube it grows from: over its top right corner.</summary>
        private static Box SeedToken(Box cube)
        {
            float t = cube.Width * 0.54f;
            return Box.FromCenter(cube.Right + (cube.Width * 0.02f), cube.Top + (cube.Height * 0.04f), t, t);
        }

        private static void SeedOnPod(IPainter p, Box cube, SeedState m)
        {
            Box token = SeedToken(cube);
            if (m.Variant == "A")
            {
                SeedStem(p, cube, token);
            }

            SeedTokenAt(p, token, m);
        }

        /// <summary>A's stem from the cube's top to the new pod, with two leaves.</summary>
        private static void SeedStem(IPainter p, Box cube, Box token)
        {
            SKCanvas cv = ((SkiaPainter)p).Canvas;
            float w = cube.Width;
            float x = cube.Left + (w * 0.4f), y = cube.Top + (w * 0.05f);
            using (var stem = new SKPath())
            {
                stem.MoveTo(x, y);
                stem.CubicTo(x + (w * 0.02f), y - (w * 0.2f), x + (w * 0.16f), y - (w * 0.24f), token.Left + (w * 0.08f), token.CenterY - (w * 0.06f));
                cv.DrawPath(stem, Stroke(new SKColor(44, 104, 40), w * 0.1f));
                cv.DrawPath(stem, Stroke(new SKColor(124, 196, 72), w * 0.055f));
            }

            var vector = new SkiaVectorCanvas(cv);
            BudArt.OneLeaf(vector, new VPoint(x + (w * 0.01f), y - (w * 0.03f)), new VPoint(x - (w * 0.34f), y - (w * 0.17f)), w * 0.1f, 0.14f, w * 0.14f);
        }

        /// <summary>
        /// The new pod in <paramref name="box"/>: A its small cube, B a seed in its colour, both with its number.
        /// </summary>
        private static void SeedTokenAt(IPainter p, Box box, SeedState m)
        {
            RoundMaterial material = RoundMaterial.Of('P');
            if (m.Variant == "A")
            {
                Kit.SoftShadow(p, box.Offset(0f, box.Height * 0.06f), box.Width * 0.2f, 0.3f);
                p.StrokeRound(box, box.Width * 0.2f, box.Width * 0.08f, Rgba.White);
                Kit.PlacedCube(p, box, material, 24, false);
                return;
            }

            SKCanvas cv = ((SkiaPainter)p).Canvas;
            Rgba color = RoundLook.ColorOf(material);
            float w = box.Width, h = box.Height * 1.16f, cx = box.CenterX, top = box.CenterY - (h * 0.56f);
            using SKPath path = SeedPath(box);
            cv.Save();
            cv.Translate(0f, h * 0.05f);
            using (SKPaint shadow = Fill(new SKColor(20, 30, 30, 90)))
            {
                shadow.MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, w * 0.05f);
                cv.DrawPath(path, shadow);
            }

            cv.Restore();
            cv.DrawPath(path, Stroke(SKColors.White, w * 0.16f));
            using (SKPaint fill = Fill(SKColors.White))
            {
                using SKShader shade = SKShader.CreateRadialGradient(new SKPoint(cx - (w * 0.16f), top + (h * 0.42f)), h * 0.62f, new[] { K(color.Mix(Rgba.White, 0.3f)), K(color), K(color.Mix(new Rgba(110, 10, 70), 0.35f)) }, new[] { 0f, 0.5f, 1f }, SKShaderTileMode.Clamp);
                fill.Shader = shade;
                cv.DrawPath(path, fill);
            }

            cv.DrawOval(cx - (w * 0.2f), top + (h * 0.4f), w * 0.07f, h * 0.09f, Fill(new SKColor(255, 255, 255, 190)));
            Kit.CubeCount(p, Box.FromCenter(cx, top + (h * 0.63f), w * 0.8f, h * 0.44f), 24, false);
        }

        /// <summary>The seed's outline in <paramref name="box"/>: a plump drop, its tip up.</summary>
        private static SKPath SeedPath(Box box)
        {
            float w = box.Width, h = box.Height * 1.16f, cx = box.CenterX, top = box.CenterY - (h * 0.56f), bottom = top + h;
            var path = new SKPath();
            path.MoveTo(cx + (w * 0.06f), top);
            path.CubicTo(cx + (w * 0.2f), top + (h * 0.2f), cx + (w * 0.5f), top + (h * 0.38f), cx + (w * 0.5f), top + (h * 0.64f));
            path.CubicTo(cx + (w * 0.5f), top + (h * 0.88f), cx + (w * 0.28f), bottom, cx, bottom);
            path.CubicTo(cx - (w * 0.28f), bottom, cx - (w * 0.5f), top + (h * 0.88f), cx - (w * 0.5f), top + (h * 0.64f));
            path.CubicTo(cx - (w * 0.5f), top + (h * 0.38f), cx - (w * 0.2f), top + (h * 0.2f), cx + (w * 0.06f), top);
            path.Close();
            return path;
        }

        // ---- Bloom and the choice ----

        private static Box SeedBloomCell(ReferenceGameplayRegions r, float rise)
        {
            Box slot = r.Slots[0];
            float size = slot.Height * 1.72f;
            Box last = r.Slots[r.Slots.Count - 1];
            Box place = Box.FromCenter(last.CenterX - (slot.Width * 0.1f), slot.Top - (size * 0.2f), size, size);
            return RoundLook.HeroCell(place).Offset(0f, (1f - rise) * size * 1.25f);
        }

        private static Box SeedHeld(Box cell, SeedState m) => RoundLook.HeroLock(cell, Family.Bloom).Offset(0f, cell.Height * (m.Variant == "A" ? 0.055f : 0.115f));

        /// <summary>Bloom up from behind the places as the pod's place empties; down again once the new pod is planted.</summary>
        private static float SeedRise(float now, SeedState m)
        {
            if (m.FreedAt < 0f)
            {
                return 0f;
            }

            float up = Clamp01((now - m.FreedAt) / 0.4f);
            float rise = 1f - ((1f - up) * (1f - up) * (1f - (2.2f * up)));
            return m.PickedAt < 0f ? rise : rise * (1f - Smooth(Clamp01((now - m.PickedAt - SeedState.Fly - 0.1f) / 0.35f)));
        }

        private static void SeedBloom(IPainter p, SKCanvas cv, ReferenceGameplayRegions r, SeedState m, float now)
        {
            float rise = SeedRise(now, m);
            if (rise <= 0.001f)
            {
                return;
            }

            float hop = m.PickedAt >= 0f ? (float)Math.Abs(Math.Sin(Clamp01((now - m.PickedAt) / SeedState.Fly) * Math.PI)) : 0f;
            Box cell = SeedBloomCell(r, rise).Offset(0f, -hop * 22f);

            // Nothing of her shows under the places' panel while she goes down behind it.
            p.PushClip(new Box(0f, 0f, p.Width, GameplaySkin.SlotPanel(r).CenterY));
            Visuals.Hero(p, cell, Family.Bloom);
            p.PopClip();
        }

        private static void SeedChoice(IPainter p, SKCanvas cv, RoundLevelScreen s, ReferenceGameplayRegions r, SeedState m, float now)
        {
            if (m.FreedAt < 0f || m.Done(now))
            {
                return;
            }

            Box held = SeedHeld(SeedBloomCell(r, SeedRise(now, m)), m);
            Box top = PodChip.Cube(r.Pod(SeedLeft, 0)).Frame;
            float grown = m.RipeAt < 0f ? 0f : Clamp01((now - m.RipeAt) / SeedState.Grow);
            float full = top.Width;

            // Where it may stand: A the new pod faint on both columns, breathing; B an arrow over each mound.
            if (m.RipeAt >= 0f)
            {
                float show = Smooth(Clamp01((now - m.RipeAt - 0.25f) / 0.3f));
                
                float beat = 0.5f + (0.5f * (float)Math.Sin((now - m.RipeAt) * 4.2f));
                foreach (int column in new[] { SeedLeft, SeedRight })
                {
                    Box cube = PodChip.Cube(r.Pod(column, 0)).Frame;
                    float end = column == SeedLeft ? SeedState.Fly * 0.75f : 0f;
                    float a = m.PickedAt < 0f ? show : 1f - Clamp01((now - m.PickedAt - end) / 0.2f);
                    if (a <= 0f)
                    {
                        continue;
                    }

                    if (m.Variant == "A")
                    {
                        p.PushAlpha(a * (0.72f + (0.2f * beat)));
                        Kit.PodCubePicture(p, cube, RoundMaterial.Of('P'), RoundPodLook.Waiting);
                        Kit.CubeCount(p, PodChip.Cube(r.Pod(column, 0)).Count, 24, false);
                        p.PopAlpha();
                        p.PushAlpha(a);
                        p.StrokeRound(cube.Inset(-cube.Width * 0.03f), cube.Width * 0.2f, cube.Width * 0.035f, Rgba.White, cube.Width * 0.12f, cube.Width * 0.09f);
                        p.PopAlpha();
                    }
                }
            }

            // The new pod itself: from the emptied place up to Bloom, in her hands, then over to its column.
            if (m.PickedAt < 0f)
            {
                float k = Clamp01((now - m.FreedAt) / SeedState.Hop);
                float e = Smooth(k);
                Box small = Box.FromCenter(held.CenterX, held.CenterY + (held.Height * 0.08f), full * 0.62f, full * 0.62f);
                Box at = Lerp(m.From, small, e).Offset(0f, -(float)Math.Sin(k * Math.PI) * 90f);
                float pop = grown <= 0f ? 1f : 1f + ((full * HeldShare / small.Width) - 1f) * EaseBack(grown);
                at = Box.FromCenter(at.CenterX, at.CenterY - (grown * full * 0.1f), at.Width * pop, at.Height * pop);
                if (grown > 0f && grown < 1f)
                {
                    SeedSparks(cv, at, grown);
                }

                SeedTokenAt(p, at, m);
                if (m.RipeAt >= 0f || k >= 1f)
                {
                    SeedHands(p, r, m, now);
                }
            }
            else
            {
                float since = now - m.PickedAt;
                float k = Clamp01(since / SeedState.Fly);
                float e = Smooth(k);
                Box hand = Box.FromCenter(held.CenterX, held.CenterY + (held.Height * 0.08f) - (full * 0.1f), full * HeldShare, full * HeldShare);
                float land = Clamp01((since - SeedState.Fly) / SeedState.Settle);
                Box goal = m.Variant == "A" ? top : SeedToken(top);
                Box at = Lerp(hand, goal, e).Offset(0f, -(float)Math.Sin(k * Math.PI) * 190f);
                float squash = land > 0f ? 1f + (0.14f * (float)Math.Sin(land * Math.PI * 2f) * (1f - land)) : 1f;
                at = new Box(at.CenterX - (at.Width * squash / 2f), at.Bottom - (at.Height / squash), at.CenterX + (at.Width * squash / 2f), at.Bottom);
                SeedTapRing(cv, top, since);
                if (k < 1f)
                {
                    SeedTokenAt(p, at, m);
                }
                else
                {
                    float size = m.Variant == "A" ? 1f : 0.35f + (0.65f * EaseBack(Clamp01(land / 0.8f)));
                    p.PushTransform(0f, 0f, size, top.CenterX, top.Top + (top.Height * 0.2f));
                    Kit.RoundPod(p, PodChip.Cube(r.Pod(SeedLeft, 0)), RoundMaterial.Of('P'), 24, PodLook.Exposed, false);
                    p.PopTransform();
                    SeedLeaves(cv, top, land);
                }
            }
        }

        private static Box Lerp(Box a, Box b, float t) => new Box(a.Left + ((b.Left - a.Left) * t), a.Top + ((b.Top - a.Top) * t), a.Right + ((b.Right - a.Right) * t), a.Bottom + ((b.Bottom - a.Bottom) * t));

        private static float EaseBack(float t)
        {
            float u = t - 1f;
            return 1f + (2.4f * u * u * u) + (1.4f * u * u);
        }

        /// <summary>Bloom's hands over the pod's sides, so that she holds it.</summary>
        private static void SeedHands(IPainter p, ReferenceGameplayRegions r, SeedState m, float now)
        {
            Box cell = SeedBloomCell(r, SeedRise(now, m));
            (Box lh, Box rh) = RoundLook.HeroHands(cell, Family.Bloom);
            foreach (Box hand in new[] { lh, rh })
            {
                p.PushClipRound(hand, hand.Width / 2f);
                Visuals.Hero(p, cell, Family.Bloom);
                p.PopClip();
            }
        }

        private static void SeedTapRing(SKCanvas cv, Box top, float since)
        {
            float k = Clamp01(since / 0.4f);
            if (k < 1f)
            {
                cv.DrawCircle(top.CenterX, top.CenterY, top.Width * (0.2f + (0.7f * Smooth(k))), Stroke(new SKColor(255, 255, 255, (byte)(230 * (1f - k))), top.Width * 0.07f));
            }
        }

        private static void SeedSparks(SKCanvas cv, Box at, float k)
        {
            for (int i = 0; i < 10; i++)
            {
                double ang = (i * Math.PI * 2.0 / 10.0) + 0.2;
                float d = at.Width * (0.5f + (0.55f * Smooth(k)));
                float rr = at.Width * 0.06f * (1f - k);
                cv.DrawCircle(at.CenterX + ((float)Math.Cos(ang) * d), at.CenterY + ((float)Math.Sin(ang) * d), rr, Fill(new SKColor(255, 238, 150, (byte)(255 * (1f - (k * 0.5f))))));
            }
        }

        private static void SeedLeaves(SKCanvas cv, Box top, float k)
        {
            if (k <= 0f || k >= 1f)
            {
                return;
            }

            var vector = new SkiaVectorCanvas(cv);
            for (int i = 0; i < 6; i++)
            {
                double ang = Math.PI + (Math.PI * (i + 0.5) / 6.0);
                float d = top.Width * (0.45f + (0.5f * Smooth(k)));
                float x = top.CenterX + ((float)Math.Cos(ang) * d), y = top.CenterY + ((float)Math.Sin(ang) * d) + (k * k * top.Width * 0.3f);
                float len = top.Width * 0.2f * (1f - (0.4f * k));
                cv.SaveLayer(new SKPaint { Color = new SKColor(255, 255, 255, (byte)(255 * (1f - (k * k)))) });
                double turn = ang + (k * (i % 2 == 0 ? 1.6 : -1.6));
                BudArt.OneLeaf(vector, new VPoint(x, y), new VPoint(x + ((float)Math.Cos(turn) * len), y + ((float)Math.Sin(turn) * len)), len * 0.3f, 0.1f, top.Width * 0.1f);
                cv.Restore();
            }
        }
    }
}
