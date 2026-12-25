using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Meta.Wardrobe;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;
using SkiaSharp;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The draft of Easter's map page in motion (the owner's question of 2026-12-25 and "I'd like a video"; preview only, not in the game): Heart
    /// Week's layout over the draft map of <c>tools/egg-trail/draft/</c>, a hare's prints running on along the trail after each win, the egg at
    /// a stop cracking open and giving its rewards, the golden egg at the end. Everything is a function of the film's seconds.
    /// </summary>
    internal static class EggTrailDraft
    {
        private const int Fps = 30, Width = 1080, Height = 2340;

        private const string D = PainterBase.DecorPrefix + "egg-";

        /// <summary>The film's moments: the glide from the golden egg, the five wins, the egg's opening, the next egg's tap, the last win, the golden egg.</summary>
        private const float GlideFrom = 0.8f, GlideLength = 6.2f, FirstWin = 7.5f, WinEvery = 1.05f, Arrive = 0.75f, NextGlide = 3.0f,
            TapAt = FirstWin + (4f * WinEvery) + Arrive + NextGlide + 2.9f, TipFor = 2.1f, CutAt = TapAt + TipFor + 0.5f, CutFor = 0.5f,
            LastWin = CutAt + 1.1f, Gold = LastWin + Arrive + 0.5f, GoldTap = 2.1f, End = Gold + GoldTap + 0.8f + 5.2f;

        /// <summary>When (after the golden egg opened) an avatar is picked.</summary>
        private const float Chosen = 3.5f;

        private const float EggOpens = FirstWin + (4f * WinEvery) + Arrive;

        private static readonly HeartWeekTrail Trail = new HeartWeekTrail(52, HeartWeekMap.ChestCount);

        private static readonly CheckpointTrack Track = new CheckpointTrack(HeartWeekMap.ChestCount, CheckpointTrack.DefaultWindow, keepReached: true);

        private static readonly Dictionary<string, (float W, float H, float[] Crack)> Eggs = new();

        private static readonly List<(float X, float Y, float Turn)[]> Prints = new();

        public static float Seconds => End;

        /// <summary>Films frames <paramref name="part"/> of <paramref name="parts"/> into <paramref name="folder"/>; <paramref name="draft"/> holds the pictures' measures.</summary>
        public static void Film(string draft, string folder, int part, int parts, float only)
        {
            using (JsonDocument doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(draft, "geo.json"))))
            {
                foreach (JsonProperty egg in doc.RootElement.GetProperty("eggs").EnumerateObject())
                {
                    var crack = new List<float>();
                    foreach (JsonElement point in egg.Value.GetProperty("crack").EnumerateArray())
                    {
                        crack.Add(point[0].GetSingle());
                        crack.Add(point[1].GetSingle());
                    }

                    Eggs[egg.Name] = (egg.Value.GetProperty("w").GetSingle(), egg.Value.GetProperty("h").GetSingle(), crack.ToArray());
                }

                foreach (JsonElement seg in doc.RootElement.GetProperty("prints").EnumerateArray())
                {
                    var list = new List<(float, float, float)>();
                    foreach (JsonElement q in seg.EnumerateArray())
                    {
                        list.Add((q[0].GetSingle(), q[1].GetSingle(), q[2].GetSingle()));
                    }

                    Prints.Add(list.ToArray());
                }
            }

            Directory.CreateDirectory(folder);
            using var p = new SkiaPainter(Width, Height, new Insets(110, 63));
            int frames = (int)(End * Fps), from = frames * part / parts, to = frames * (part + 1) / parts;
            if (only >= 0f)
            {
                (from, to) = ((int)(only * Fps), (int)(only * Fps) + 1);
            }

            for (int i = from; i < to; i++)
            {
                p.Now = i / (float)Fps;
                p.BeginFrame();
                Draw(p, p.Now);
                using SKImage frame = p.Snapshot();
                using SKBitmap full = SKBitmap.FromImage(frame);
                using SKBitmap small = full.Resize(new SKImageInfo(720, 1560), new SKSamplingOptions(SKCubicResampler.Mitchell));
                using SKData jpg = small.Encode(SKEncodedImageFormat.Jpeg, 96);
                File.WriteAllBytes(Path.Combine(folder, i.ToString("0000", CultureInfo.InvariantCulture) + ".jpg"), jpg.ToArray());
            }
        }

        private static float Ease(float t, float from, float length) => HeartWeekLook.Ease(t, from, length);

        private static float Linear(float t, float from, float length) => Math.Max(0f, Math.Min(1f, (t - from) / length));

        /// <summary>Out of nothing past its size and back, never standing still on the way.</summary>
        private static float Back(float k)
        {
            float q = Math.Max(0f, Math.Min(1f, k)) - 1f;
            return 1f + (2.3f * q * q * q) + (1.3f * q * q);
        }

        // ------------------------------------------------------------------ the page

        private static void Draw(IPainter p, float t)
        {
            float cut = Ease(t, CutAt, CutFor);
            if (cut < 1f)
            {
                Page(p, t, second: false);
            }

            if (cut > 0f)
            {
                p.PushAlpha(cut);
                Page(p, t, second: true);
                p.PopAlpha();
            }
        }

        private static void Page(IPainter p, float t, bool second)
        {
            var screen = new Box(0f, 0f, p.Width, p.Height);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            HeartWeekRegions r = HeartWeekLook.Page(screen, safe, p.U(1f));
            int wins, before;
            float won, view;
            if (second)
            {
                (before, wins, won) = (51, t >= LastWin ? 52 : 51, LastWin);
                view = HeartWeekLook.Focus(r, 9);
            }
            else
            {
                int n = Math.Max(0, Math.Min(5, (int)Math.Floor((t - FirstWin) / WinEvery) + 1));
                (wins, before, won) = (5 + n, 5 + Math.Max(0, n - 1), n > 0 ? FirstWin + ((n - 1) * WinEvery) : -100f);
                float top = HeartWeekLook.Focus(r, 9), mine = HeartWeekLook.Focus(r, 1), next = HeartWeekLook.Focus(r, 2);
                view = top + ((mine - top) * Ease(t, GlideFrom, GlideLength));
                view += (next - mine) * Ease(t, EggOpens + NextGlide, 1.5f);
            }

            float gold = second ? t - Gold : -1f;
            float away = Ease(gold, 0f, 0.45f);
            // The camera comes closer to the egg as it opens, never quite still, and draws back on the way to the next.
            float near = second ? 0f : Ease(t, EggOpens - 0.35f, 1.1f) * (1f - Ease(t, EggOpens + NextGlide - 0.15f, 1.55f));
            float zoom = 1f + (near * (0.38f + (0.012f * Math.Max(0f, t - EggOpens))));
            Box close = HeartWeekLook.ChestBox(r, view, 1);
            p.PushTransform(0f, 0f, zoom, close.CenterX + 40f, close.CenterY - 60f);
            Map(p, r, view, t);
            Trodden(p, r, view, wins, before, won, t);
            float fill = Ease(t, won, 0.8f);
            int reached = Trail.Reached(fill < 1f ? before : wins);
            for (int k = 0; k < HeartWeekMap.ChestCount; k++)
            {
                Box box = HeartWeekLook.ChestBox(r, view, k);
                if (box.Bottom < -200f || box.Top > p.Height + 200f)
                {
                    continue;
                }

                if (k == 9)
                {
                    if (gold < 0f)
                    {
                        Golden(p, box, t, Rock(t - LastWin + 0.7f), -1f, null);
                    }
                }
                else if (!second && k == 1 && t >= EggOpens)
                {
                    Stop(p, r, box, k, t - EggOpens);
                }
                else
                {
                    bool open = k < reached;
                    float press = !second && k == 2 ? Touched(t - TapAt) : 1f;
                    p.PushTransform(0f, 0f, press, box.CenterX, box.Bottom);
                    Nest(p, box, (k % 9) + 1, open ? 0f : !second && k == 2 ? Rock(t - EggOpens - NextGlide - 1.6f) : 0f, 0f, open ? 9f : -1f, null);
                    p.PopTransform();
                    if (open)
                    {
                        Check(p, box, 1f);
                    }
                }
            }

            p.PopTransform();
            if (away < 1f)
            {
                Header(p, r, wins, before, won, reached, t, away);
                Level(p, r, Math.Min(52, wins + 1), wins >= 52, away, t);
            }

            if (!second)
            {
                Tip(p, r, view, t);
                Finger(p, HeartWeekLook.ChestBox(r, view, 2), t - TapAt);
            }

            if (gold >= 0f)
            {
                Finale(p, r, view, gold, t);
            }
        }

        private static void Map(IPainter p, HeartWeekRegions r, float view, float t)
        {
            p.FillRect(r.Screen, Rgba.FromHex("#58BDF5"));
            for (int i = 0; i < HeartWeekMap.Tiles; i++)
            {
                Box tile = HeartWeekLook.TileBox(r, view, i);
                if (tile.Bottom >= 0f && tile.Top <= p.Height)
                {
                    p.Sprite(D + "map-" + (i + 1) + ".jpg", new Box(tile.Left, tile.Top, tile.Right, tile.Bottom + 1f));
                }
            }

            for (int i = 0; i < HeartWeekLook.Balloons.Count; i++)
            {
                HeartWeekPose b = HeartWeekLook.BalloonAt(HeartWeekLook.Balloons[i], i, t);
                p.PushAlpha(b.Alpha);
                p.PushRotate(b.Degrees, HeartWeekLook.ScreenX(r, b.X), HeartWeekLook.ScreenY(r, view, b.Y));
                p.Sprite(D + "balloon", Box.FromCenter(HeartWeekLook.ScreenX(r, b.X), HeartWeekLook.ScreenY(r, view, b.Y), b.Width, b.Height));
                p.PopTransform();
                p.PopAlpha();
            }

            // Butterflies going their rounds, their wings beating.
            for (int i = 0; i < 12; i++)
            {
                float a = (t * (0.55f + (0.07f * (i % 4)))) + (i * 2.4f);
                float x = 540f + (430f * (float)Math.Sin(a * 0.61f)) + (40f * (float)Math.Sin(a * 2.3f));
                float y = 500f + (i * 780f) + (170f * (float)Math.Sin(a * 0.83f)) + (22f * (float)Math.Sin(a * 3.1f));
                float sx = HeartWeekLook.ScreenX(r, x), sy = HeartWeekLook.ScreenY(r, view, y);
                float beat = 0.72f + (0.28f * (float)Math.Cos((t * 17f) + i));
                p.PushRotate(-14f + (16f * (float)Math.Sin(a * 1.7f)), sx, sy);
                p.PushSquash(((float)Math.Cos(a * 0.61f) >= 0f ? 1f : -1f) * beat, 1f, sx, sy);
                p.Sprite(D + "fly", Box.FromCenter(sx, sy, 84f, 80f));
                p.PopTransform();
                p.PopTransform();
            }
        }

        /// <summary>The prints along the trail up to the last win, that win's coming one after another with a puff of sand.</summary>
        private static void Trodden(IPainter p, HeartWeekRegions r, float view, int wins, int before, float won, float t)
        {
            for (int k = 0; k < Prints.Count; k++)
            {
                int start = k == 0 ? 0 : Trail.Bound(k - 1), need = Trail.Bound(k) - start;
                (float X, float Y, float Turn)[] seg = Prints[k];
                int Upto(int w) => (int)Math.Round(seg.Length * Math.Max(0f, Math.Min(1f, (w - start) / (float)need)));
                int old = Upto(before), all = Upto(wins);
                for (int i = 0; i < all; i++)
                {
                    float sx = HeartWeekLook.ScreenX(r, seg[i].X), sy = HeartWeekLook.ScreenY(r, view, seg[i].Y);
                    if (sy < -60f || sy > p.Height + 60f)
                    {
                        continue;
                    }

                    float age = i < old ? 9f : t - won - (Arrive * (i - old) / Math.Max(1, all - old));
                    if (age <= 0f)
                    {
                        continue;
                    }

                    float land = Math.Min(1f, age / 0.14f);
                    p.PushAlpha(0.92f * land);
                    p.PushSquash(1f, 0.82f, sx, sy);
                    p.PushRotate(seg[i].Turn, sx, sy);
                    p.Sprite(D + "print", Box.FromCenter(sx, sy, 62f * (1.25f - (0.25f * land)), 62f * (1.25f - (0.25f * land))));
                    p.PopTransform();
                    p.PopTransform();
                    p.PopAlpha();
                    if (age < 0.5f)
                    {
                        float q = age / 0.5f;
                        for (int j = 0; j < 5; j++)
                        {
                            double a = Math.PI * (0.05 + (0.225 * j));
                            p.FillCircle(sx + ((float)Math.Cos(a) * (16f + (34f * q))), sy + 8f - ((float)Math.Sin(a) * (6f + (24f * q))), 5f + (7f * q), Rgba.FromHex("#FFF0C4").WithAlpha(0.75f * (1f - q)));
                        }
                    }
                }
            }
        }

        // ------------------------------------------------------------------ the eggs

        /// <summary>A few soft rocks on the nest and still again (degrees).</summary>
        private static float Rock(float s, float length = 1.3f, float most = 5f) =>
            s <= 0f || s >= length ? 0f : most * (float)(Math.Sin(Math.PI * s / length) * Math.Sin(Math.PI * 2d * 2.1d * s));

        private static float Touched(float s) => s < 0f ? 1f : s < 0.1f ? 1f - (0.06f * (s / 0.1f)) : 1f - (0.06f * (1f - Ease(s, 0.1f, 0.2f)));

        private static void Check(IPainter p, Box box, float scale)
        {
            float check = box.Height * 0.42f * scale;
            if (check > 1f)
            {
                Kit.CheckBadge(p, box.Right - (box.Height * 0.23f), box.Bottom - (box.Height * 0.21f), check);
            }
        }

        /// <summary>
        /// Egg <paramref name="egg"/> in its nest in <paramref name="box"/>: turned by <paramref name="rock"/> about its foot, the crack
        /// <paramref name="crack"/> of the way round, or open since <paramref name="open"/> seconds (negative: whole), <paramref name="inside"/>
        /// drawn between its two walls.
        /// </summary>
        private static void Nest(IPainter p, Box box, int egg, float rock, float crack, float open, Action? inside)
        {
            float f = box.Width / 563f;
            p.Sprite(D + "nest-back", box);
            (float w, float h, float[] line) = Eggs[egg.ToString(CultureInfo.InvariantCulture)];
            var e = new Box(box.Left + ((563f - w) / 2f * f), box.Top + (8f * f), box.Left + ((563f + w) / 2f * f), box.Top + ((8f + h) * f));
            Shell(p, D + egg.ToString(CultureInfo.InvariantCulture), e, f, line, rock, crack, open, inside);
            p.Sprite(D + "nest-front", box);
            Cap(p, D + egg.ToString(CultureInfo.InvariantCulture), e, f, open, -224f, 212f, -152f, 330f);
        }

        private static void Shell(IPainter p, string egg, Box e, float f, float[] line, float rock, float crack, float open, Action? inside)
        {
            p.PushRotate(rock, e.CenterX, e.Bottom - (e.Height * 0.06f));
            if (open < 0f)
            {
                p.Sprite(egg, e);
                int n = (line.Length / 2) - 1;
                for (int i = 0; i < n; i++)
                {
                    float k = Math.Min(1f, (crack * n) - i);
                    if (k <= 0f)
                    {
                        break;
                    }

                    float x0 = e.Left + (Math.Max(8f, line[2 * i]) * f), y0 = e.Top + (line[(2 * i) + 1] * f);
                    float x1 = e.Left + (Math.Min((e.Width / f) - 8f, line[(2 * i) + 2]) * f), y1 = e.Top + (line[(2 * i) + 3] * f);
                    (x1, y1) = (x0 + ((x1 - x0) * k), y0 + ((y1 - y0) * k));
                    p.Line(x0, y0 + (4f * f), x1, y1 + (4f * f), 6f * f, Rgba.White.WithAlpha(0.75f));
                    p.Line(x0, y0, x1, y1, 6f * f, Rgba.FromHex("#6B3A12"));
                }
            }
            else
            {
                p.Sprite(egg + "-back", e);
                inside?.Invoke();
                p.Sprite(egg + "-low", e);
            }

            p.PopTransform();
        }

        /// <summary>The top of the shell: up and over in one arc, down on the grass beside the nest, where it rocks out and stays.</summary>
        private static void Cap(IPainter p, string egg, Box e, float f, float open, float dx, float dy, float turn, float high)
        {
            if (open < 0f)
            {
                return;
            }

            const float Air = 0.85f;
            float u = Math.Min(1f, open / Air);
            float x = dx * u, y = (dy * u) - (4f * high * u * (1f - u));
            float d = turn * u;
            if (open > Air)
            {
                float s = open - Air;
                d += 13f * (float)(Math.Exp(-s * 3.6f) * Math.Sin(s * 13f));
            }

            float cx = e.CenterX, cy = e.Top + (e.Height * 0.22f);
            p.PushTransform(x * f, y * f, 1f, 0f, 0f);
            p.PushRotate(d, cx, cy);
            p.Sprite(egg + "-cap", e);
            p.PopTransform();
            p.PopTransform();
        }

        /// <summary>The stop the wins came to: the egg rocks harder, cracks round, its top flies off and its rewards come up, hang and fly away.</summary>
        private static void Stop(IPainter p, HeartWeekRegions r, Box box, int k, float s)
        {
            const float Crack = 0.75f;
            float open = s - Crack;
            float rock = open < 0f ? 7f * Math.Min(1f, s / 0.35f) * (float)Math.Sin(s * 19f) : Rock(open + 0.45f, 0.95f, 4f);
            float mouthX = box.CenterX, mouthY = box.Top + (box.Height * 0.34f);
            Light(p, mouthX, mouthY, open, 250f);
            Nest(p, box, k + 1, rock, Ease(s, 0.12f, Crack - 0.12f), open, null);
            Petals(p, mouthX, mouthY, open, 18, 1f, 40 + k);
            IReadOnlyList<RewardCards.Item> held = Held(p, k);
            for (int i = 0; i < held.Count; i++)
            {
                float a = open - 0.08f - (0.16f * i), side = 168f;
                float tx = mouthX + ((i - ((held.Count - 1) / 2f)) * 190f), ty = mouthY - 235f;
                Reward(p, held[i], a, mouthX, mouthY, tx, ty, side, 1.9f - (0.16f * i) + (0.12f * i), -p.Height * 0.62f);
            }

            Check(p, box, Back(Linear(open, 1.75f, 0.35f)) * (open > 1.75f ? 1f : 0f));
        }

        private static IReadOnlyList<RewardCards.Item> Held(IPainter p, int chest)
        {
            var list = new List<RewardCards.Item>();
            foreach (HeartWeekPrize prize in HeartWeekLook.Prizes(chest, HeartWeekMap.ChestCount))
            {
                list.Add(prize.Coins ? RewardCards.CoinsItem(p, prize.Amount) : RewardCards.BoosterItem(prize.Booster!, prize.Amount));
            }

            return list;
        }

        /// <summary>A reward out of the mouth to its place, floating there, then away by <paramref name="off"/> (0: it stays).</summary>
        private static void Reward(IPainter p, RewardCards.Item item, float a, float x0, float y0, float x1, float y1, float side, float leaves, float off)
        {
            if (a <= 0f)
            {
                return;
            }

            float k = Ease(a, 0f, 0.55f), size = 0.18f + (0.82f * Back(Math.Min(1f, a / 0.6f)));
            float x = x0 + ((x1 - x0) * k), y = y0 + ((y1 - y0) * k) - (70f * (float)Math.Sin(Math.PI * k)) + (7f * (float)Math.Sin(a * 3.1f) * k);
            float alpha = Math.Min(1f, a / 0.1f);
            if (off != 0f && a > leaves)
            {
                float q = Linear(a, leaves, 0.6f);
                y += off * q * q;
                alpha *= 1f - Linear(q, 0.6f, 0.4f);
            }

            if (alpha <= 0.01f)
            {
                return;
            }

            p.PushAlpha(alpha);
            p.PushTransform(0f, 0f, size, x, y);
            Box icon = Box.FromCenter(x, y, side, side);
            float glow = side * 1.75f;
            p.Sprite(D + "glow", Box.FromCenter(x, y, glow, glow));
            item.Draw(p, icon);
            RewardCards.Count(p, item.Count, new Box(icon.Left - (0.15f * side), icon.Top + (0.70f * side), icon.Right + (0.15f * side), icon.Top + (1.10f * side)));
            p.PopTransform();
            p.PopAlpha();
        }

        private static void Light(IPainter p, float x, float y, float open, float size)
        {
            if (open < 0f)
            {
                return;
            }

            float up = Ease(open, 0f, 0.35f), down = 1f - Ease(open, 1.6f, 0.9f);
            if (down <= 0f)
            {
                return;
            }

            float s = size * (0.7f + (0.9f * up));
            p.PushAlpha(up * down);
            p.PushRotate(open * 26f, x, y);
            p.Sprite(D + "rays", Box.FromCenter(x, y, s * 2.6f, s * 2.6f));
            p.PopTransform();
            p.Sprite(D + "glow", Box.FromCenter(x, y, s * 1.7f, s * 1.7f));
            p.PopAlpha();
        }

        /// <summary>Flowers thrown up out of the shell, turning as they fall.</summary>
        private static void Petals(IPainter p, float x, float y, float open, int count, float scale, int seed)
        {
            if (open < 0f || open > 2.2f)
            {
                return;
            }

            var rng = new Random(seed);
            for (int i = 0; i < count; i++)
            {
                double a = Math.PI * (0.12 + (0.76 * rng.NextDouble()));
                float v = (420f + (430f * (float)rng.NextDouble())) * scale, born = 0.12f * (float)rng.NextDouble(), size = (26f + (26f * (float)rng.NextDouble())) * scale;
                float spin = 260f * ((float)rng.NextDouble() - 0.5f), s = open - born;
                int petal = 1 + rng.Next(4);
                if (s <= 0f)
                {
                    continue;
                }

                float px = x + ((float)Math.Cos(a) * v * s * 0.62f), py = y - ((float)Math.Sin(a) * v * s) + (430f * scale * s * s);
                float alpha = 1f - Ease(s, 1.1f, 0.8f);
                if (alpha <= 0.01f)
                {
                    continue;
                }

                p.PushAlpha(alpha);
                p.PushRotate(spin * s, px, py);
                p.Sprite(D + "petal-" + petal, Box.FromCenter(px, py, size, size * 0.86f));
                p.PopTransform();
                p.PopAlpha();
            }
        }

        /// <summary>The golden egg with its wings in its nest; open as <see cref="Nest"/>.</summary>
        private static void Golden(IPainter p, Box box, float t, float rock, float open, Action? inside, float crack = 0f, float flap = 0f)
        {
            float f = box.Width / 923f;
            for (int side = 0; side < 2; side++)
            {
                float left = box.Left + (128f * f), w = 216f * f, h = 552f * f, top = box.Top + (52f * f);
                var wing = new Box(left, top, left + w, top + h);
                if (side == 1)
                {
                    p.PushSquash(-1f, 1f, box.CenterX, box.CenterY);
                }

                p.PushRotate(rock * (side == 0 ? 1f : -1f), box.CenterX, box.Top + (box.Height * 0.86f));
                p.PushRotate(flap, wing.Right, top + (h * 0.62f));
                p.Sprite(D + "gold-wing", wing);
                p.PopTransform();
                p.PopTransform();
                if (side == 1)
                {
                    p.PopTransform();
                }
            }

            p.Sprite(D + "gold-nest-back", box);
            (float gw, float gh, float[] line) = Eggs["gold"];
            var e = new Box(box.CenterX - (gw * f / 2f), box.Top, box.CenterX + (gw * f / 2f), box.Top + (gh * f));
            Shell(p, D + "gold", e, f, line, rock, crack, open, inside);
            p.Sprite(D + "gold-nest-front", box);
        }

        /// <summary>The end: the page darkens round the golden egg as it comes forward, a tap, and it opens with everything it holds.</summary>
        private static void Finale(IPainter p, HeartWeekRegions r, float view, float g, float t)
        {
            float k = Ease(g, 0f, 0.95f);
            p.FillRect(r.Screen, Rgba.FromHex("#1B2A12").WithAlpha(0.80f * k));
            Box from = HeartWeekLook.ChestBox(r, view, 9);
            float w = from.Width + ((900f - from.Width) * k);
            float cx = from.CenterX + ((540f - from.CenterX) * k), cy = from.CenterY + ((1590f - from.CenterY) * k);
            Box box = Box.FromCenter(cx, cy, w, w * 691f / 923f);
            float s = g - GoldTap, open = s - 0.8f;
            float mouthY = box.Top + (box.Height * 0.44f);
            p.PushAlpha(0.75f * k);
            p.PushRotate(t * 9f, cx, mouthY);
            p.Sprite(D + "rays", Box.FromCenter(cx, mouthY, 1750f * k, 1750f * k));
            p.PopTransform();
            p.PopAlpha();
            Light(p, cx, mouthY, open, 560f);
            float rock = s < 0f ? Rock((g - 0.9f) % 1.5f, 1.3f, 2.4f) : open < 0f ? 4.5f * Math.Min(1f, s / 0.35f) * (float)Math.Sin(s * 19f) : 0f;
            float flap = (4f * (float)Math.Sin(g * 5f)) + (open > 0f ? 13f * (float)(Math.Exp(-open * 1.5f) * Math.Sin(open * 15f)) : 0f);
            Golden(p, box, t, rock, open, null, Ease(s, 0.05f, 0.75f), flap);
            float f = box.Width / 923f;
            if (open >= 0f && open < 1.4f)
            {
                // The crowned top goes up and over the screen's side in one arc.
                (float gw, float gh, _) = Eggs["gold"];
                var e = new Box(cx - (gw * f / 2f), box.Top, cx + (gw * f / 2f), box.Top + (gh * f));
                p.PushTransform(open * 620f, (-1500f * open) + (1500f * open * open), 1f, 0f, 0f);
                p.PushRotate(open * 210f, e.CenterX, e.Top + (e.Height * 0.3f));
                p.Sprite(D + "gold-cap", e);
                p.PopTransform();
                p.PopTransform();
            }

            Petals(p, cx, mouthY, open, 46, 1.75f, 7);
            Rewards(p, cx, mouthY, open);
            Words(p, "Tap to open", 540f, 2090f, 84f, g < GoldTap ? Back(Linear(g, 0.95f, 0.4f)) * (g > 0.95f ? 1f : 0f) : 1f - Ease(s, 0f, 0.2f), ChestOpening.WordsLook);
            Finger(p, box, s);
            Words(p, "Egg Trail complete!", 540f, 290f, 104f, open > 0.5f ? Back(Linear(open, 0.5f, 0.5f)) : 0f, ChestOpening.TitleLook);
            float button = open > 2.6f ? Back(Linear(open, 2.6f, 0.45f)) : 0f;
            if (button > 0f)
            {
                p.PushTransform(0f, 0f, button, 540f, 2120f);
                Kit.PrimaryButton(p, Box.FromCenter(540f, 2120f, 560f, 168f), "Collect", () => { }, ChestOpening.AgainType, letters: ChestOpening.AgainLook, lift: PrimaryActionDesign.PlayTextLift);
                p.PopTransform();
            }
        }

        private static void Rewards(IPainter p, float cx, float mouthY, float open)
        {
            IReadOnlyList<RewardCards.Item> held = Held(p, 9);
            for (int i = 0; i < held.Count; i++)
            {
                Reward(p, held[i], open - 0.1f - (0.16f * i), cx, mouthY, 540f + ((i - 2) * 200f), 1060f + (Math.Abs(i - 2) * 26f), 176f, 0f, 0f);
            }

            string[] avatars = { "avatar.bloom_golden_egg_motion", "avatar.twig_egg_detective_motion" };
            CosmeticItem frame = new CosmeticItem("frame.egg_trail", CosmeticKind.Frame, "wardrobe.item", "egg_trail", "#FFFFFF");
            for (int i = 0; i < 2; i++)
            {
                float a = open - 1.1f - (0.22f * i);
                if (a <= 0f || AvatarCatalog.Get(avatars[i]) is not { } avatar)
                {
                    continue;
                }

                float k = Ease(a, 0f, 0.6f), size = 0.15f + (0.85f * Back(Math.Min(1f, a / 0.65f)));
                float x = cx + ((540f + ((i - 0.5f) * 400f) - cx) * k), y = mouthY + ((700f - mouthY) * k) - (90f * (float)Math.Sin(Math.PI * k)) + (6f * (float)Math.Sin((a * 2.7f) + i) * k);
                p.PushAlpha(Math.Min(1f, a / 0.1f));
                p.PushTransform(0f, 0f, size, x, y);
                p.Sprite(D + "glow", Box.FromCenter(x, y, 520f, 520f));
                Kit.Avatar(p, Box.FromCenter(x, y, 300f, 300f), avatar, frame, null, null);
                if (i == 0 && open > Chosen)
                {
                    Kit.CheckBadge(p, x + 120f, y + 120f, 104f * Back(Linear(open, Chosen, 0.35f)));
                }

                p.PopTransform();
                p.PopAlpha();
            }

            Finger(p, Box.FromCenter(340f, 700f, 10f, 10f), open - Chosen);
            Words(p, "Choose your avatar", 540f, 440f, 58f, open > 1.7f ? Back(Linear(open, 1.7f, 0.4f)) : 0f, ChestOpening.WordsLook);
        }

        private static void Words(IPainter p, string text, float x, float y, float size, float scale, TextLook look)
        {
            if (scale <= 0.01f)
            {
                return;
            }

            p.PushTransform(0f, 0f, scale, x, y);
            p.Text(text, x, y, NavigationSkin.Balance, look.FillTop, p.Width * 0.92f, size / p.U(NavigationSkin.Balance.Size), look);
            p.PopTransform();
        }

        /// <summary>Where a finger touches: a soft white spot for a moment (the film's, not the game's).</summary>
        private static void Finger(IPainter p, Box box, float s)
        {
            float a = s < -0.25f || s > 0.35f ? 0f : s < 0f ? (s + 0.25f) / 0.25f : 1f - (s / 0.35f);
            if (a > 0f)
            {
                float rr = 62f + (30f * Math.Max(0f, s / 0.35f));
                p.FillCircle(box.CenterX, box.CenterY, rr, Rgba.White.WithAlpha(0.42f * a));
                p.StrokeCircle(box.CenterX, box.CenterY, rr, 6f, Rgba.White.WithAlpha(0.95f * a));
            }
        }

        // ------------------------------------------------------------------ over the map

        private static void Header(IPainter p, HeartWeekRegions r, int wins, int before, float won, int reached, float t, float away)
        {
            p.PushAlpha(1f - away);
            p.PushTransform(0f, -260f * away, 1f, 0f, 0f);
            Kit.InfoButton(p, r.Info.CenterX, r.Info.CenterY, r.Info.Width, null);
            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", () => { });
            p.Sprite(D + "logo", r.Logo);
            OfferCards.Timer(p, r.Timer, "9d 04h", prefix: false);
            float fill = Ease(t, won, 0.8f), from = Trail.Progress(before), progress = from + ((Trail.Progress(wins) - from) * fill);
            float since = Trail.Reached(wins) > Trail.Reached(before) ? t - won - 0.8f : -1f;
            (int done, int need) = Trail.Toward(fill >= 1f ? wins : before);
            var state = new ProgressBarState { Tint = ProgressTints.Gold, Label = ProgressLabel.Plaque, Text = done + "/" + need, Track = Track, Progress = progress, SinceReached = since };
            state.Offset = Track.Offset(state.Reached, since >= 0f ? since : 1000f);
            ProgressBars.Draw(p, r.Bar, state, "eggtrail.bar", (pp, k, box) =>
            {
                float w = box.Width * (k == Track.Final ? 1.2f : 1.12f);
                if (k == Track.Final)
                {
                    Golden(pp, Box.FromCenter(box.CenterX, box.CenterY, w, w * 691f / 923f), t, 0f, -1f, null);
                }
                else
                {
                    Nest(pp, Box.FromCenter(box.CenterX, box.CenterY, w, w * 456f / 563f), k + 1, 0f, 0f, -1f, null);
                }
            });
            p.PopTransform();
            p.PopAlpha();
        }

        /// <summary>The orange Level button, its number in an egg.</summary>
        private static void Level(IPainter p, HeartWeekRegions r, int level, bool done, float away, float t)
        {
            p.PushAlpha(1f - away);
            p.PushTransform(0f, 300f * away, 1f, 0f, 0f);
            ColorSet set = GardenLook.Orange;
            Box f = Kit.RaisedButton(p, r.Level, set, 0.5f, 0f, gloss: true);
            string number = level.ToString(CultureInfo.InvariantCulture);
            TextLook look = TextLook.OnGloss(set);
            float egg = f.Height * 0.98f, text = p.MeasureText("Level", DesignTokens.Type.Button), gap = f.Height * 0.16f, start = f.CenterX - ((text + gap + (egg * 0.8f)) / 2f);
            p.Text("Level", start + (text / 2f), f.CenterY, DesignTokens.Type.Button, C.TextOnColor, look: look);
            Box e = Box.FromCenter(start + text + gap + (egg * 0.4f), f.CenterY, egg * 0.8f, egg);
            float[] outline = Oval(e, 1f), face = Oval(e, 0.84f);
            p.FillPolygon(outline, 0, outline.Length / 2, Rgba.FromHex("#A35A12"));
            p.FillPolygon(face, 0, face.Length / 2, C.CreamFace);
            p.Text(number, e.CenterX, e.CenterY + (e.Height * 0.05f), DesignTokens.Type.Button, Rgba.FromHex("#A35A12"), e.Width * 0.66f, e.Height * 0.42f / p.U(DesignTokens.Type.Button.Size), TextLook.Plain(Rgba.FromHex("#A35A12")));
            p.PopTransform();
            p.PopAlpha();
        }

        private static float[] Oval(Box box, float share)
        {
            const int N = 48;
            var points = new float[2 * N];
            for (int i = 0; i < N; i++)
            {
                double a = 2d * Math.PI * i / N;
                float y = -(float)Math.Cos(a), x = (float)Math.Sin(a) * (1f + (0.16f * y)) * 0.96f;
                points[2 * i] = box.CenterX + (x * box.Width / 2f * share);
                points[(2 * i) + 1] = box.CenterY + (y * box.Height / 2f * share);
            }

            return points;
        }

        /// <summary>The next egg's tooltip, the game's own.</summary>
        private static void Tip(IPainter p, HeartWeekRegions r, float view, float t)
        {
            float s = t - TapAt;
            if (s < 0f || s > TipFor + 0.2f)
            {
                return;
            }

            var tip = new RewardTip();
            tip.Tap(2, TapAt);
            if (s > TipFor)
            {
                tip.Close(TapAt + TipFor);
            }

            Box egg = HeartWeekLook.ChestBox(r, view, 2);
            IReadOnlyList<RewardCards.Item> held = Held(p, 2);
            RewardTips.Draw(p, tip, t, _ => RewardTipLook.Rewards(egg, HeartWeekLook.MapArea(r), p.U(1f), held.Count), (_, l) => RewardTips.RewardsOn(p, held, l));
        }
    }
}
