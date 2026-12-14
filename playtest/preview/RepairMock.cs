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
    /// <c>--repair &lt;out dir&gt;</c>: the look mock of 2026-12-13 for the owner (wave L201–L250, nothing in the rules yet): Twig's
    /// repair of the fifth place (17 §9, catalog §13 «Ремонт пятого места»). The level starts with four places; the fifth, at
    /// the right, is broken until the work of one named material (here 30 Янтарь, Twig's own) is done anywhere on the board,
    /// counted from the start; then Twig repairs it and the level has five places to the end. Three looks (A a cracked place
    /// with Twig holding the counter, B a place boarded up with a tag on a nail, C a ghost place with a progress ring) drawn
    /// over a preview copy of L7 shown as «Уровень 201», played by the game's screen. The rules keep five places: the script
    /// never fills the fifth before the repair. Review material only: the hooks it sets (<see cref="RoundPainter.MockPlace"/>,
    /// <see cref="RoundPainter.MockOverPlaces"/>) stay null in the game.
    /// </summary>
    public static partial class ChannelShutterMock
    {
        private const int Broken = 4;

        private sealed class RepairMock
        {
            public string Variant = "A";
            public char Material = 'A';
            public int Start = 30;
            public bool Live = true;
            public float RepairAt = -1f;
            public float Seconds = 1.9f;
            public float Fixed = -1f;
        }

        public static int WriteRepair(string root, string outDir)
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
            string data = Path.Combine(Path.GetTempPath(), "bloomlings-repair-mock-" + Guid.NewGuid().ToString("N"));
            try
            {
                using var painter = new SkiaPainter(1080, 2340, new Insets(110, 63));
                using var big = new SkiaPainter(2160, 4680, new Insets(220, 126));
                var app = new DesignApp(data, empty, new Silence(), false, rounds: rounds);
                app.Meta.Save.Progression.HighestCompletedLevel = 200;
                var rig = new Rig(app, painter, big);
                string only = Environment.GetEnvironmentVariable("BLOOMLINGS_MOCK_ONLY") ?? string.Empty;
                foreach (string variant in new[] { "A", "B", "C" })
                {
                    if (only.Length == 0 || only.Contains(variant, StringComparison.Ordinal))
                    {
                        Repair(rig, rounds.GetLevel(7), variant);
                    }
                }

                app.Dispose();
                return 0;
            }
            finally
            {
                RoundPainter.MockPlace = null;
                RoundPainter.MockOverPlaces = null;
                if (Directory.Exists(data))
                {
                    Directory.Delete(data, true);
                }
            }
        }

        // The example's tray: Янтарь 53 leads (it works by the entrance and counts), then three pods whose colours are inside the
        // tree (Тыква, Земля, Жемчуг) wait in the other three places; after the repair a Глубина pod takes the fifth place.
        private static readonly (char, int)[][] RepairTray =
        {
            new[] { ('A', 53), ('N', 44) },
            new[] { ('O', 25) },
            new[] { ('D', 20), ('C', 27) },
        };

        private static void Repair(Rig rig, RoundLevel src, string variant)
        {
            var mock = new RepairMock { Variant = variant };
            RoundPainter.MockPlace = (p, s, k, plate) => RepairPlace(p, s, k, plate, mock);
            RoundPainter.MockOverPlaces = (p, s, slots) => RepairOver(p, s, slots, mock);
            string tag = "repair-" + variant;
            rig.Open(Copy(src, 201, RowsTop(src), src.Entries, RepairTray));
            rig.Run(0.6f);
            Box crop = RepairCrop(rig);
            rig.Still(tag + "-1-start", crop);
            rig.StartClip(tag);
            rig.Run(0.4f);
            rig.TapTop(0);
            rig.Run(0.7f);
            rig.TapTop(1);
            rig.Run(0.7f);
            rig.TapTop(2);
            rig.Run(0.7f);
            rig.TapTop(2);
            bool counting = false;
            bool repairing = false;
            for (int f = 0; f < Fps * 30f && (mock.RepairAt < 0f || rig.Painter.Now < mock.RepairAt + mock.Seconds + 0.25f); f++)
            {
                rig.Frame(1f / Fps);
                (int done, float since) = RepairDone(rig.S, mock);
                int left = Math.Max(0, mock.Start - done);
                if (!counting && left <= 11 && left >= 8 && since < 0.1f)
                {
                    rig.Still(tag + "-2-counting", crop);
                    counting = true;
                }

                if (!repairing && mock.RepairAt >= 0f && rig.Painter.Now >= mock.RepairAt + (mock.Seconds * 0.42f))
                {
                    rig.Still(tag + "-3-repair", crop);
                    repairing = true;
                }
            }

            rig.TapTop(0);
            rig.Run(1.6f);
            rig.Still(tag + "-4-after", crop);
            rig.Run(1.2f);
            rig.EndClip();
        }

        private static Box RepairCrop(Rig rig)
        {
            RoundBoardLayout b = rig.Board;
            IReadOnlyList<Box> slots = RoundPainter.Layout(rig.Painter, rig.S, RoundPainter.HasBoosters(rig.S), RoundPainter.Badge(rig.S).HasValue).Regions.Slots;
            float bottom = slots[slots.Count - 1].Bottom + (slots[0].Height * 0.6f);
            return new Box(b.Outer.Left - 8f, b.Outer.Top + (b.Outer.Height * 0.45f), b.Outer.Right + 8f, bottom);
        }

        /// <summary>The cubes of the named material cleared so far anywhere, and the seconds since the last one.</summary>
        private static (int Done, float Since) RepairDone(RoundLevelScreen s, RepairMock m)
        {
            if (!m.Live)
            {
                return (0, 99f);
            }

            RoundAnimator a = s.Animator;
            int material = RoundMaterial.IndexOf(m.Material);
            int done = 0;
            long last = long.MinValue;
            int cells = s.Round.Width * s.Round.Height;
            for (int cell = 0; cell < cells; cell++)
            {
                if (a.OriginalMaterial(cell) == material && a.MaterialAt(cell) < 0)
                {
                    long at = a.ClearedAt(cell);
                    if (at <= a.Now)
                    {
                        done++;
                        last = Math.Max(last, at);
                    }
                }
            }

            return (done, last == long.MinValue ? 99f : (a.Now - last) / 1_000_000f);
        }

        private static float RepairProgress(IPainter p, RepairMock m) =>
            m.Fixed >= 0f ? m.Fixed : m.RepairAt < 0f ? -1f : Clamp01((p.Now - m.RepairAt) / m.Seconds);

        /// <summary>
        /// Places 1–4 as the game draws them, except that while the fifth is broken the last free one of the four shows the
        /// danger state; the fifth in the variant's broken look until the repair ends.
        /// </summary>
        private static bool RepairPlace(IPainter p, RoundLevelScreen s, int k, Box plate, RepairMock m)
        {
            RoundAnimator a = s.Animator;
            float q = RepairProgress(p, m);
            if (q >= 1f)
            {
                return false;
            }

            if (k < Broken)
            {
                int free = 0;
                for (int i = 0; i < Broken; i++)
                {
                    free += a.PodIn(i) < 0 ? 1 : 0;
                }

                if (a.PodIn(k) < 0 && free == 1 && s.Play.Status == RoundStatus.Playing && !s.Auto)
                {
                    Kit.SlotPlate(p, plate, SlotPlateState.Danger);
                    return true;
                }

                return false;
            }

            if (k != Broken)
            {
                return false;
            }

            SKCanvas cv = ((SkiaPainter)p).Canvas;
            float sz = Math.Min(plate.Width, plate.Height);
            switch (m.Variant)
            {
                case "A":
                {
                    // A cracked, dimmed place: the crack heals while Twig taps it (0.2–0.7), then a glow.
                    Kit.SlotPlate(p, plate, SlotPlateState.Empty);
                    float heal = q < 0f ? 0f : Smooth((q - 0.2f) / 0.5f);
                    p.FillRound(plate, sz * 0.2f, C.WoodDarkLine.WithAlpha(0.4f * (1f - heal)));
                    Crack(cv, plate, 1f - heal);
                    Glow(p, plate, q, 0.55f);
                    break;
                }

                case "B":
                {
                    // A place boarded up: the plate dimmed under two crossed planks with nails, popping off at the repair.
                    Kit.SlotPlate(p, plate, SlotPlateState.Empty);
                    float off = q < 0f ? 0f : Clamp01((q - 0.22f) / 0.45f);
                    p.FillRound(plate, sz * 0.2f, C.WoodDarkLine.WithAlpha(0.3f * (1f - Smooth(off))));
                    Planks(p, cv, plate, off);
                    if (off > 0f)
                    {
                        Dust(p, cv, plate, 0f, sz * 0.22f, off);
                    }

                    Glow(p, plate, q, 0.6f);
                    break;
                }

                default:
                {
                    // A ghost of the place (faint, dashed); at the repair it fills in and pops.
                    float solid = q < 0f ? 0f : Smooth((q - 0.3f) / 0.4f);
                    float pop = q < 0f ? 1f : 1f + (0.1f * (float)Math.Sin(Clamp01((q - 0.45f) / 0.35f) * Math.PI));
                    p.PushTransform(0f, 0f, pop, plate.CenterX, plate.CenterY);
                    p.PushAlpha(0.32f + (0.68f * solid));
                    Kit.SlotPlate(p, plate, SlotPlateState.Empty);
                    p.PopAlpha();
                    p.PopTransform();
                    if (solid < 1f)
                    {
                        p.StrokeRound(plate.Inset(sz * 0.02f), sz * 0.2f, Math.Max(2f, sz * 0.03f), C.CreamLine.WithAlpha(0.9f * (1f - solid)), sz * 0.08f, sz * 0.06f);
                    }

                    Glow(p, plate, q, 0.65f);
                    break;
                }
            }

            return true;
        }

        /// <summary>Over the places: the counted cubes' sparks flying to the counter, the counter, and Twig with his hammer.</summary>
        private static void RepairOver(IPainter p, RoundLevelScreen s, IReadOnlyList<Box> slots, RepairMock m)
        {
            if (slots.Count <= Broken)
            {
                return;
            }

            SKCanvas cv = ((SkiaPainter)p).Canvas;
            Box plate = slots[Broken];
            float sz = Math.Min(plate.Width, plate.Height);
            (int done, float since) = RepairDone(s, m);
            int left = Math.Max(0, m.Start - done);
            if (left == 0 && m.RepairAt < 0f && m.Live && m.Fixed < 0f)
            {
                m.RepairAt = p.Now + 0.3f;
            }

            float q = RepairProgress(p, m);
            if (q >= 1f)
            {
                return;
            }

            RoundMaterial material = RoundMaterial.Of(m.Material);
            Rgba color = RoundLook.ColorOf(material);
            Box cell = RoundLook.HeroCell(plate);
            Box counter = m.Variant switch
            {
                "A" => RoundLook.HeroLock(cell, Family.Twig).Inset(sz * 0.02f),
                "B" => Box.FromCenter(plate.CenterX, plate.CenterY + (sz * 0.06f), sz * 0.46f, sz * 0.46f),
                _ => Box.FromCenter(plate.CenterX, plate.CenterY, sz * 0.4f, sz * 0.4f),
            };

            // The counted cubes fly to the counter as sparks of their colour (the work of that material anywhere on the board).
            if (m.Live && q < 0f)
            {
                RoundBoardLayout b = RoundPainter.Layout(p, s, RoundPainter.HasBoosters(s), RoundPainter.Badge(s).HasValue).Board;
                RoundAnimator a = s.Animator;
                int mi = RoundMaterial.IndexOf(m.Material);
                for (int c = 0; c < b.Width * b.Height; c++)
                {
                    if (a.OriginalMaterial(c) != mi || a.MaterialAt(c) >= 0)
                    {
                        continue;
                    }

                    float k = (a.Now - a.ClearedAt(c)) / 600_000f;
                    if (k < 0f || k > 1f)
                    {
                        continue;
                    }

                    Box from = b.CellBox(c);
                    float e = Smooth(k);
                    float x = from.CenterX + ((counter.CenterX - from.CenterX) * e);
                    float y = from.CenterY + ((counter.CenterY - from.CenterY) * e) - ((float)Math.Sin(k * Math.PI) * b.Cell * 3f);
                    float rr = Math.Max(5f, b.Cell * 0.34f) * (1f - (0.35f * k));
                    cv.DrawCircle(x, y, rr * 1.4f, Fill(K(Rgba.White, 0.85f)));
                    cv.DrawCircle(x, y, rr, Fill(K(color)));
                }
            }

            float bump = 1f + (0.2f * (float)Math.Sin(Clamp01(1f - (since / 0.25f)) * Math.PI));
            float counterFade = q < 0f ? 1f : 1f - Clamp01(q / 0.18f);
            float counterLift = q < 0f ? 0f : Smooth(q / 0.18f) * sz * 0.4f;

            // Twig: A from the start, holding the counter; B hops in from the right, C drops in from above, at the repair.
            float twigIn = m.Variant == "A" ? 1f : q < 0f ? 0f : Smooth(q / 0.2f);
            (float sx, float sy, float sa) = Aside(q);
            float hx = m.Variant == "B" ? (1f - twigIn) * plate.Width * 0.9f : 0f;
            float hy = m.Variant == "C" ? -(1f - twigIn) * plate.Height * 0.9f : 0f;
            float hop = m.Variant == "A" || q < 0f ? 0f : (float)Math.Sin(twigIn * Math.PI) * plate.Height * 0.12f;
            Box hero = cell.Offset(hx + (sx * plate.Width), hy - hop - (sy * plate.Height));
            float heroAlpha = twigIn * sa;
            if (m.Variant == "C" && q < 0f)
            {
                RingCounter(p, cv, counter, material, color, done, m.Start, left, bump, s.Symbols);
            }

            if (heroAlpha > 0f)
            {
                p.PushAlpha(heroAlpha);
                p.Picture(UiRaster.SoftOvalKey, RoundLook.HeroShadow(hero), (w, h) => UiRaster.SoftOval(w, h));
                Visuals.Hero(p, hero, Family.Twig);
                p.PopAlpha();
            }

            if (m.Variant == "A" && counterFade > 0f)
            {
                // He holds the counter, the material's cube with the number, like the latch's hero holds his padlock.
                p.PushAlpha(counterFade);
                Box held = Box.FromCenter(counter.CenterX, counter.CenterY - counterLift, counter.Width * bump, counter.Height * bump);
                Kit.PlacedCube(p, held, material, left, false, s.Symbols);
                p.PopAlpha();
                if (q < 0.05f)
                {
                    (Box lh, Box rh) = RoundLook.HeroHands(hero, Family.Twig);
                    foreach (Box hand in new[] { lh, rh })
                    {
                        p.PushClipRound(hand, hand.Width / 2f);
                        Visuals.Hero(p, hero, Family.Twig);
                        p.PopClip();
                    }
                }
            }

            if (m.Variant == "B" && counterFade > 0f)
            {
                // The tag on a nail in the planks' crossing: the material's cube with the number, swinging a little.
                p.PushAlpha(counterFade);
                float sway = (float)Math.Sin(p.Now * 1.7) * 4f;
                float nailX = counter.CenterX;
                float nailY = counter.Top - (counter.Height * 0.3f);
                Box cube = Box.FromCenter(counter.CenterX, counter.CenterY - counterLift, counter.Width * bump, counter.Height * bump);
                p.PushRotate(sway, nailX, nailY);
                using (SKPaint str = Stroke(K(C.WoodDarkLine), Math.Max(1.5f, sz * 0.02f)))
                {
                    cv.DrawLine(nailX, nailY, cube.Left + (cube.Width * 0.3f), cube.Top + (cube.Height * 0.12f), str);
                    cv.DrawLine(nailX, nailY, cube.Right - (cube.Width * 0.3f), cube.Top + (cube.Height * 0.12f), str);
                }

                Kit.PlacedCube(p, cube, material, left, false, s.Symbols);
                p.PopTransform();
                float nail = Math.Max(3f, sz * 0.035f);
                cv.DrawCircle(nailX, nailY, nail * 1.2f, Fill(K(C.WoodDarkLine)));
                cv.DrawCircle(nailX, nailY, nail * 0.8f, Fill(K(C.StoneTop.Mix(C.StoneLine, 0.4f))));
                p.PopAlpha();
            }

            // His hammer during the repair: three taps on the crack (A), a pry at the planks (B), two taps (C).
            if (q >= 0f && heroAlpha > 0f)
            {
                (float from, float to, int taps) = m.Variant switch
                {
                    "A" => (0.12f, 0.68f, 3),
                    "B" => (0.18f, 0.62f, 2),
                    _ => (0.22f, 0.66f, 2),
                };
                float t = Clamp01((q - from) / (to - from));
                if (q >= from - 0.06f && q <= to + 0.08f)
                {
                    (Box _, Box rhand) = RoundLook.HeroHands(hero, Family.Twig);
                    float swing = (float)Math.Abs(Math.Sin(t * taps * Math.PI));
                    float angle = 25f + (95f * (1f - swing));
                    float appear = Clamp01(1f - (Math.Abs(q - ((from + to) / 2f)) - ((to - from) / 2f)) / 0.06f);
                    p.PushAlpha(heroAlpha * appear);
                    Hammer(cv, rhand.CenterX, rhand.CenterY, sz * 0.4f, angle);
                    p.PopAlpha();
                    if (swing < 0.15f && t > 0.02f && t < 0.98f)
                    {
                        double ra = (angle - 90f) * Math.PI / 180.0;
                        float ix = rhand.CenterX + ((float)Math.Cos(ra) * sz * 0.4f * 0.86f);
                        float iy = rhand.CenterY + ((float)Math.Sin(ra) * sz * 0.4f * 0.86f);
                        for (int i = 0; i < 5; i++)
                        {
                            double ang = (i * Math.PI * 2.0 / 5.0) + 0.3;
                            float d = sz * (0.1f + (0.12f * (1f - swing / 0.15f)));
                            cv.DrawCircle(ix + (float)(Math.Cos(ang) * d), iy + (float)(Math.Sin(ang) * d * 0.6f), Math.Max(2f, sz * 0.025f), Fill(K(C.StoneTop.Mix(C.StoneFace, 0.5f), 0.8f)));
                        }
                    }
                }
            }
        }

        /// <summary>Twig steps aside to the right and fades over the repair's last 30 %.</summary>
        private static (float X, float Y, float Alpha) Aside(float q)
        {
            float f = Clamp01((q - 0.7f) / 0.3f);
            if (q < 0f || f <= 0f)
            {
                return (0f, 0f, 1f);
            }

            float e = Smooth(f);
            return (0.6f * e, 0.08f * (float)Math.Sin(Math.PI * f), 1f - e);
        }

        private static void Glow(IPainter p, Box plate, float q, float at)
        {
            float g = q < 0f ? 0f : 1f - Math.Abs((q - at) / 0.18f);
            if (g <= 0f)
            {
                return;
            }

            float sz = Math.Min(plate.Width, plate.Height);
            p.StrokeRound(plate.Inset(-sz * 0.04f * g), sz * 0.24f, sz * 0.06f * g, C.CreamTop.WithAlpha(0.9f * g));
            p.FillRound(plate, sz * 0.2f, Rgba.White.WithAlpha(0.35f * g));
        }

        /// <summary>A jagged crack across the plate (dark with a light lip), with a chipped corner; <paramref name="alpha"/> fades it.</summary>
        private static void Crack(SKCanvas cv, Box plate, float alpha)
        {
            if (alpha <= 0f)
            {
                return;
            }

            float sz = Math.Min(plate.Width, plate.Height);
            (float X, float Y)[] pts =
            {
                (0.3f, 0.04f), (0.2f, 0.22f), (0.28f, 0.36f), (0.12f, 0.52f), (0.22f, 0.68f), (0.1f, 0.84f), (0.16f, 0.96f),
            };
            using var path = new SKPath();
            for (int i = 0; i < pts.Length; i++)
            {
                float x = plate.Left + (pts[i].X * plate.Width);
                float y = plate.Top + (pts[i].Y * plate.Height);
                if (i == 0)
                {
                    path.MoveTo(x, y);
                }
                else
                {
                    path.LineTo(x, y);
                }
            }

            path.MoveTo(plate.Left + (0.28f * plate.Width), plate.Top + (0.36f * plate.Height));
            path.LineTo(plate.Left + (0.4f * plate.Width), plate.Top + (0.44f * plate.Height));
            path.MoveTo(plate.Left + (0.22f * plate.Width), plate.Top + (0.68f * plate.Height));
            path.LineTo(plate.Left + (0.38f * plate.Width), plate.Top + (0.76f * plate.Height));
            using (SKPaint lip = Stroke(K(C.CreamTop, 0.9f * alpha), Math.Max(2f, sz * 0.045f)))
            {
                cv.Save();
                cv.Translate(sz * 0.012f, sz * 0.016f);
                cv.DrawPath(path, lip);
                cv.Restore();
            }

            using (SKPaint dark = Stroke(K(C.WoodDarkLine, 0.95f * alpha), Math.Max(2f, sz * 0.035f)))
            {
                cv.DrawPath(path, dark);
            }

            // the chipped top-right corner and two loose chips below the plate
            using var chip = new SKPath();
            chip.MoveTo(plate.Right - (sz * 0.26f), plate.Top);
            chip.LineTo(plate.Right, plate.Top);
            chip.LineTo(plate.Right, plate.Top + (sz * 0.22f));
            chip.LineTo(plate.Right - (sz * 0.1f), plate.Top + (sz * 0.12f));
            chip.Close();
            cv.DrawPath(chip, Fill(K(C.WoodDarkLine, 0.55f * alpha)));
            cv.DrawCircle(plate.Right - (sz * 0.05f), plate.Bottom + (sz * 0.06f), sz * 0.035f, Fill(K(C.CreamLine, alpha)));
            cv.DrawCircle(plate.Right + (sz * 0.04f), plate.Bottom + (sz * 0.03f), sz * 0.025f, Fill(K(C.CreamLine, alpha)));
        }

        /// <summary>Two crossed honey planks nailed over the place; <paramref name="off"/> pops them off, lifting and turning.</summary>
        private static void Planks(IPainter p, SKCanvas cv, Box plate, float off)
        {
            float sz = Math.Min(plate.Width, plate.Height);
            float len = (float)Math.Sqrt((plate.Width * plate.Width) + (plate.Height * plate.Height)) * 0.92f;
            float th = sz * 0.24f;
            for (int k = 0; k < 2; k++)
            {
                float t = Clamp01((off - (k * 0.18f)) / 0.7f);
                float alpha = 1f - t;
                if (alpha <= 0f)
                {
                    continue;
                }

                float baseAngle = k == 0 ? 38f : -38f;
                float lift = Smooth(t) * sz * 0.9f;
                float dx = (k == 0 ? -1f : 1f) * Smooth(t) * sz * 0.7f;
                float turn = (k == 0 ? -1f : 1f) * t * 40f;
                float cx = plate.CenterX + dx;
                float cy = plate.CenterY - lift;
                p.PushAlpha(alpha);
                p.PushRotate(baseAngle + turn, cx, cy);
                Box plank = Box.FromCenter(cx, cy, len, th);
                int seed = k + 1;
                p.Picture("mock.repair.plank/" + seed, plank, (w, h) => UiRaster.Plank(w, h, Math.Min(w, h) * 0.22f, Math.Max(1f, Math.Min(w, h) * 0.06f), WoodTone.Light, seed));
                foreach (float u in new[] { -0.4f, 0.4f })
                {
                    cv.DrawCircle(cx + (u * len), cy, Math.Max(2f, sz * 0.03f), Fill(K(new Rgba(205, 200, 190))));
                    cv.DrawCircle(cx + (u * len), cy, Math.Max(1f, sz * 0.015f), Fill(K(C.WoodDarkLine, 0.7f)));
                }

                p.PopTransform();
                p.PopAlpha();
            }
        }

        /// <summary>Variant C's counter: the material's cube with the number inside a ring that fills with the work done.</summary>
        private static void RingCounter(IPainter p, SKCanvas cv, Box box, RoundMaterial material, Rgba color, int done, int start, int left, float bump, bool symbols)
        {
            float r = box.Width * 0.82f;
            float w = Math.Max(4f, box.Width * 0.16f);
            using (SKPaint track = Stroke(K(C.CreamLine, 0.55f), w))
            {
                cv.DrawCircle(box.CenterX, box.CenterY, r, track);
            }

            float share = Clamp01(done / (float)Math.Max(1, start));
            using (SKPaint arc = Stroke(K(color), w))
            {
                cv.DrawArc(new SKRect(box.CenterX - r, box.CenterY - r, box.CenterX + r, box.CenterY + r), -90f, 360f * share, false, arc);
            }

            Box cube = Box.FromCenter(box.CenterX, box.CenterY, box.Width * bump, box.Height * bump);
            Kit.PlacedCube(p, cube, material, left, false, symbols);
        }

        /// <summary>A small hammer held at (<paramref name="x"/>, <paramref name="y"/>): a wooden handle and a grey stone head.</summary>
        private static void Hammer(SKCanvas cv, float x, float y, float size, float angle)
        {
            cv.Save();
            cv.RotateDegrees(angle, x, y);
            float hw = size * 0.12f;
            var handle = new SKRect(x - (hw / 2f), y - (size * 0.85f), x + (hw / 2f), y + (size * 0.15f));
            cv.DrawRoundRect(handle, hw / 2f, hw / 2f, Fill(K(C.WoodDarkLine)));
            handle.Inflate(-hw * 0.18f, -hw * 0.18f);
            cv.DrawRoundRect(handle, hw / 2f, hw / 2f, Fill(K(C.WoodDark)));
            var head = new SKRect(x - (size * 0.3f), y - (size * 1.0f), x + (size * 0.3f), y - (size * 0.72f));
            cv.DrawRoundRect(head, size * 0.06f, size * 0.06f, Fill(K(C.WoodDarkLine)));
            head.Inflate(-size * 0.03f, -size * 0.03f);
            cv.DrawRoundRect(head, size * 0.05f, size * 0.05f, Fill(K(C.StoneFace.Mix(C.StoneLine, 0.35f))));
            var shine = new SKRect(head.Left + (size * 0.03f), head.Top + (size * 0.02f), head.Right - (size * 0.03f), head.Top + (head.Height * 0.4f));
            cv.DrawRoundRect(shine, size * 0.04f, size * 0.04f, Fill(K(C.StoneTop, 0.7f)));
            cv.Restore();
        }
    }
}
