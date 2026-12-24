using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Variants;
using Bloomlings.Playtest.Design;
using SkiaSharp;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>One counted cube flying to the bud's counter: the cell it left and how far along its 0.6 s flight it is (0–1).</summary>
    public readonly struct BudSpark
    {
        public BudSpark(Box from, float k, Rgba color)
        {
            From = from;
            K = k;
            Color = color;
        }

        public Box From { get; }

        public float K { get; }

        public Rgba Color { get; }
    }

    /// <summary>Everything the bud's look needs for one frame (screen pixels, the board's cell size, seconds).</summary>
    public sealed class BudFrame
    {
        /// <summary>The covered patch: its cells' tops and the front band of its bottom row.</summary>
        public Box Area;

        /// <summary>The board's cell width and row pitch (a row is shorter than a column: the oblique view).</summary>
        public float Cell, RowPitch;

        /// <summary>The opening's share played, 0–1, or -1 while the bud is closed.</summary>
        public float Q = -1f;

        /// <summary>The work still to do (the counter's number), the whole count and the work done.</summary>
        public int Left, Start, Done;

        /// <summary>Seconds since the last counted cube (for the counter's bump); large when none is recent.</summary>
        public float SinceCount = 99f;

        /// <summary>The page's clock in seconds (for the closed bud's idle motion).</summary>
        public float Time;

        /// <summary>The level's colours (any of them counts).</summary>
        public IReadOnlyList<Rgba> Colors = Array.Empty<Rgba>();

        /// <summary>The counted cubes in flight to the counter.</summary>
        public List<BudSpark> Sparks = new List<BudSpark>();
    }

    /// <summary>
    /// The look of Bloom's closed bud, variant A (the owner's choice of 2026-12-24: «Большой бутон на листьях, Bloom
    /// появляется, искры оставляем. Но надо красивее нарисовать»): a big closed bud on a bed of leaves over the patch, its
    /// counter on the bud, the counted cubes flying to it as sparks of their own colour, and at zero Bloom hopping in to
    /// open it. Drawn over the board by the preview's mock (<see cref="ChannelShutterMock"/>); flat 2D drawing only.
    /// </summary>
    public static class BudArt
    {
        private static readonly Rgba PetalLight = new Rgba(255, 200, 224);
        private static readonly Rgba PetalMid = new Rgba(244, 134, 186);
        private static readonly Rgba PetalDeep = new Rgba(204, 78, 146);
        private static readonly Rgba PetalLine = new Rgba(146, 44, 102);
        private static readonly Rgba PetalViolet = new Rgba(186, 128, 226);
        private static readonly Rgba Sepal = new Rgba(112, 178, 84);
        private static readonly Rgba SepalDeep = new Rgba(54, 116, 50);
        private static readonly Rgba Bed = new Rgba(132, 190, 100);
        private static readonly Rgba BedDeep = new Rgba(82, 146, 70);
        private static readonly Rgba Cream = new Rgba(255, 248, 232);
        private static readonly Rgba CreamLine = new Rgba(206, 176, 140);
        private static readonly Rgba Pollen = new Rgba(255, 214, 92);

        /// <summary>The counter's box (where the sparks fly to).</summary>
        public static Box CounterBox(BudFrame f)
        {
            (float cx, float baseY, float w, float h) = BudBox(f);
            return Box.FromCenter(cx, baseY - (h * 0.36f), w * 0.44f, w * 0.44f);
        }

        /// <summary>The whole look for one frame: the bed, the bud, the sparks, the counter, Bloom and the opening's pollen.</summary>
        public static void Draw(IPainter p, SKCanvas cv, BudFrame f)
        {
            float q = f.Q;
            if (q >= 1f)
            {
                return;
            }

            Box area = f.Area;
            Leaves(cv, area, f.Cell, q);
            (float cx, float baseY, float w, float h) = BudBox(f);
            BigBud(cv, cx, baseY, w, h, q, f.Time);
            Box counter = CounterBox(f);

            if (q < 0f)
            {
                foreach (BudSpark s in f.Sparks)
                {
                    Spark(cv, s, counter, f.Cell);
                }
            }

            float bump = 1f + (0.18f * (float)Math.Sin(Clamp01(1f - (f.SinceCount / 0.25f)) * Math.PI));
            float fade = q < 0f ? 1f : 1f - Clamp01(q / 0.18f);
            float lift = q < 0f ? 0f : Smooth(q / 0.18f) * counter.Height * 0.6f;
            if (fade > 0f)
            {
                Box box = Box.FromCenter(counter.CenterX, counter.CenterY - lift, counter.Width * bump, counter.Height * bump);
                Counter(p, cv, box, f.Left, f.Colors, fade);
            }

            if (q >= 0f)
            {
                Hero(p, area, f.Cell, q);
                PollenBurst(cv, area, f.Cell, q);
            }
        }

        private static (float Cx, float BaseY, float W, float H) BudBox(BudFrame f)
        {
            Box area = f.Area;
            float baseY = area.Bottom - (area.Height * 0.07f);
            float h = area.Height * 0.9f;
            float w = Math.Min(area.Width * 0.9f, h * 0.78f);
            return (area.CenterX, baseY, w, h);
        }

        private static void Spark(SKCanvas cv, BudSpark s, Box counter, float cell)
        {
            float k = s.K;
            float e = Smooth(k);
            float x = s.From.CenterX + ((counter.CenterX - s.From.CenterX) * e);
            float y = s.From.CenterY + ((counter.CenterY - s.From.CenterY) * e) - ((float)Math.Sin(k * Math.PI) * cell * 3f);
            float rr = Math.Max(5f, cell * 0.32f) * (1f - (0.35f * k));
            cv.DrawCircle(x, y, rr * 1.4f, Fill(K(Rgba.White, 0.85f)));
            cv.DrawCircle(x, y, rr, Fill(K(s.Color)));
        }

        /// <summary>Bloom: hops in from the right at the opening, touches the bud, steps aside.</summary>
        private static void Hero(IPainter p, Box area, float cell, float q)
        {
            float into = Smooth(q / 0.2f);
            float fa = Clamp01((q - 0.7f) / 0.3f);
            float ea = Smooth(fa);
            (float sx, float sy, float sa) = q < 0f || fa <= 0f ? (0f, 0f, 1f) : (0.6f * ea, 0.08f * (float)Math.Sin(Math.PI * fa), 1f - ea);
            float size = cell * 4.4f;
            float hop = (float)Math.Sin(into * Math.PI) * size * 0.22f;
            float tap = q > 0.2f && q < 0.34f ? (float)Math.Sin((q - 0.2f) / 0.14f * Math.PI) * size * 0.06f : 0f;
            float hx = area.Right - (size * 0.2f) + ((1f - into) * size * 1.2f) + (sx * size);
            float hy = area.Bottom - (size * 0.5f) - hop - tap - (sy * size);
            Box hero = Box.FromCenter(hx, hy, size, size);
            p.PushAlpha(into * sa);
            p.Picture(UiRaster.SoftOvalKey, RoundLook.HeroShadow(hero), (w, h) => UiRaster.SoftOval(w, h));
            Visuals.Hero(p, hero, Family.Bloom);
            p.PopAlpha();
        }

        /// <summary>The leaf bed over the patch: green leaves, curling out and fading as the bud opens.</summary>
        private static void Leaves(SKCanvas cv, Box area, float cell, float q)
        {
            float open = q < 0f ? 0f : Smooth((q - 0.45f) / 0.4f);
            if (open >= 1f)
            {
                return;
            }

            byte alpha = (byte)(255 * (1f - open));
            float grow = 1f + (0.06f * open);
            cv.Save();
            cv.Scale(grow, grow, area.CenterX, area.CenterY);
            var rect = new SKRoundRect(new SKRect(area.Left, area.Top, area.Right, area.Bottom), cell * 1.2f, cell * 1.2f);
            using (var shader = SKShader.CreateLinearGradient(new SKPoint(area.Left, area.Top), new SKPoint(area.Left, area.Bottom), new[] { K(Bed), K(BedDeep) }, SKShaderTileMode.Clamp))
            using (var fill = new SKPaint { IsAntialias = true, Shader = shader, Color = new SKColor(255, 255, 255, alpha) })
            {
                cv.DrawRoundRect(rect, fill);
            }

            var rng = new Random(11);
            int n = 18;
            for (int i = 0; i < n; i++)
            {
                double ang = i * Math.PI * 2.0 / n;
                float ex = area.CenterX + ((float)Math.Cos(ang) * area.Width * 0.5f);
                float ey = area.CenterY + ((float)Math.Sin(ang) * area.Height * 0.5f);
                ex = Math.Max(area.Left + cell, Math.Min(area.Right - cell, ex));
                ey = Math.Max(area.Top + cell, Math.Min(area.Bottom - cell, ey));
                float len = cell * (2.2f + (float)rng.NextDouble());
                float bx = ex - ((float)Math.Cos(ang) * len * 0.55f);
                float by = ey - ((float)Math.Sin(ang) * len * 0.55f);
                float tx = ex + ((float)Math.Cos(ang) * len * (0.45f + (0.4f * open)));
                float ty = ey + ((float)Math.Sin(ang) * len * (0.45f + (0.4f * open)));
                Petal(cv, bx, by, tx, ty, len * 0.36f, i % 2 == 0 ? Sepal : Bed, BedDeep, SepalDeep, 1f - open);
            }

            using (SKPaint rim = Stroke(K(SepalDeep, 1f - open), Math.Max(2f, cell * 0.14f)))
            {
                cv.DrawRoundRect(rect, rim);
            }

            cv.Restore();
        }

        /// <summary>One big closed bud standing on the bed, breathing; at the opening its petals fold out and fall away.</summary>
        private static void BigBud(SKCanvas cv, float cx, float baseY, float w, float h, float q, float t)
        {
            float open = q < 0f ? 0f : Smooth((q - 0.28f) / 0.42f);
            float gone = q < 0f ? 0f : Smooth((q - 0.55f) / 0.35f);
            float shake = q > 0.2f && q < 0.36f ? (float)Math.Sin((q - 0.2f) * 70f) * 2.5f : 0f;
            float breath = q < 0f ? 1f + (0.014f * (float)Math.Sin(t * 2.4f)) : 1f;
            cv.Save();
            cv.RotateDegrees(shake, cx, baseY);
            cv.Scale(breath, breath, cx, baseY);
            float alpha = 1f - gone;

            PetalTurned(cv, cx - (w * 0.1f), baseY, cx - (w * 0.3f), baseY - (h * 0.94f), w * 0.34f, PetalMid, PetalDeep, -105f * open, alpha);
            PetalTurned(cv, cx + (w * 0.1f), baseY, cx + (w * 0.3f), baseY - (h * 0.94f), w * 0.34f, PetalMid, PetalDeep, 105f * open, alpha);
            PetalTurned(cv, cx - (w * 0.06f), baseY, cx - (w * 0.44f), baseY - (h * 0.76f), w * 0.36f, PetalViolet.Mix(PetalMid, 0.55f), PetalDeep, -70f * open, alpha);
            PetalTurned(cv, cx + (w * 0.06f), baseY, cx + (w * 0.44f), baseY - (h * 0.76f), w * 0.36f, PetalViolet.Mix(PetalMid, 0.55f), PetalDeep, 70f * open, alpha);
            cv.Save();
            cv.Scale(1f, 1f - (0.55f * open), cx, baseY);
            Petal(cv, cx, baseY, cx, baseY - (h * 0.98f), w * 0.44f, PetalLight, PetalMid, PetalLine, alpha);
            cv.Restore();

            Petal(cv, cx, baseY - (h * 0.1f), cx - (w * 0.5f), baseY + (h * 0.02f), w * 0.15f, Sepal, SepalDeep, SepalDeep, alpha);
            Petal(cv, cx, baseY - (h * 0.1f), cx + (w * 0.5f), baseY + (h * 0.02f), w * 0.15f, Sepal, SepalDeep, SepalDeep, alpha);
            Petal(cv, cx, baseY + (h * 0.02f), cx, baseY - (h * 0.3f), w * 0.17f, Sepal, SepalDeep, SepalDeep, alpha * (1f - open));
            cv.Restore();
        }

        /// <summary>The count: a cream disc with a rim of the level's colours (any material counts) and the number.</summary>
        private static void Counter(IPainter p, SKCanvas cv, Box box, int left, IReadOnlyList<Rgba> colors, float alpha)
        {
            float r = box.Width * 0.5f;
            cv.DrawCircle(box.CenterX, box.CenterY + (r * 0.08f), r * 1.02f, Fill(K(new Rgba(80, 40, 50), 0.28f * alpha)));
            cv.DrawCircle(box.CenterX, box.CenterY, r, Fill(K(Cream, alpha)));
            int n = Math.Max(1, colors.Count);
            float sweep = 360f / n;
            var oval = new SKRect(box.CenterX - (r * 0.9f), box.CenterY - (r * 0.9f), box.CenterX + (r * 0.9f), box.CenterY + (r * 0.9f));
            for (int i = 0; i < colors.Count; i++)
            {
                using SKPaint arc = Stroke(K(colors[i], alpha), r * 0.16f);
                arc.StrokeCap = SKStrokeCap.Butt;
                cv.DrawArc(oval, -90f + (i * sweep) + 2f, sweep - 4f, false, arc);
            }

            using (SKPaint line = Stroke(K(CreamLine, alpha), Math.Max(1.5f, r * 0.06f)))
            {
                cv.DrawCircle(box.CenterX, box.CenterY, r, line);
            }

            p.PushAlpha(alpha);
            Kit.CubeCount(p, box.Inset(box.Width * 0.24f), left, false);
            p.PopAlpha();
        }

        /// <summary>Pollen and loose petals bursting out of the patch as it opens.</summary>
        private static void PollenBurst(SKCanvas cv, Box area, float cell, float q)
        {
            var rng = new Random(5);
            for (int i = 0; i < 22; i++)
            {
                double ang = rng.NextDouble() * Math.PI * 2.0;
                float delay = 0.28f + ((float)rng.NextDouble() * 0.2f);
                float k = Clamp01((q - delay) / 0.55f);
                if (k <= 0f || k >= 1f)
                {
                    continue;
                }

                float dist = (area.Width * 0.15f) + (cell * (4f + (6f * (float)rng.NextDouble())) * Smooth(k));
                float x = area.CenterX + ((float)Math.Cos(ang) * dist);
                float y = area.CenterY + ((float)Math.Sin(ang) * dist * 0.8f) - (cell * 2f * k) + (cell * 3f * k * k);
                float a = 1f - (k * k);
                if (i % 3 == 0)
                {
                    float s = cell * 0.9f;
                    cv.Save();
                    cv.RotateDegrees((float)(ang * 57.3) + (k * 300f), x, y);
                    Petal(cv, x, y, x, y - s, s * 0.45f, PetalLight, PetalMid, PetalLine, a);
                    cv.Restore();
                }
                else
                {
                    float rr = cell * (0.18f + (0.14f * (float)rng.NextDouble()));
                    cv.DrawCircle(x, y, rr * 1.6f, Fill(K(Rgba.White, 0.5f * a)));
                    cv.DrawCircle(x, y, rr, Fill(K(Pollen, a)));
                }
            }
        }

        private static void PetalTurned(SKCanvas cv, float bx, float by, float tx, float ty, float w, Rgba top, Rgba bottom, float angle, float alpha)
        {
            cv.Save();
            cv.RotateDegrees(angle, bx, by);
            Petal(cv, bx, by, tx, ty, w, top, bottom, PetalLine, alpha);
            cv.Restore();
        }

        /// <summary>A petal (or leaf) from its base to its tip: a teardrop, light at the tip, deeper at the base, with a vein.</summary>
        private static void Petal(SKCanvas cv, float bx, float by, float tx, float ty, float w, Rgba top, Rgba bottom, Rgba line, float alpha)
        {
            if (alpha <= 0f)
            {
                return;
            }

            float dx = tx - bx, dy = ty - by;
            float len = Math.Max(1f, (float)Math.Sqrt((dx * dx) + (dy * dy)));
            float ux = dx / len, uy = dy / len, px = -uy, py = ux;
            using var path = new SKPath();
            path.MoveTo(bx, by);
            path.CubicTo(bx + (px * w * 0.95f) + (ux * len * 0.25f), by + (py * w * 0.95f) + (uy * len * 0.25f), tx + (px * w * 0.55f) - (ux * len * 0.22f), ty + (py * w * 0.55f) - (uy * len * 0.22f), tx, ty);
            path.CubicTo(tx - (px * w * 0.55f) - (ux * len * 0.22f), ty - (py * w * 0.55f) - (uy * len * 0.22f), bx - (px * w * 0.95f) + (ux * len * 0.25f), by - (py * w * 0.95f) + (uy * len * 0.25f), bx, by);
            path.Close();
            using (var shader = SKShader.CreateLinearGradient(new SKPoint(tx, ty), new SKPoint(bx, by), new[] { K(top, alpha), K(bottom, alpha) }, SKShaderTileMode.Clamp))
            using (var fill = new SKPaint { IsAntialias = true, Shader = shader })
            {
                cv.DrawPath(path, fill);
            }

            using (SKPaint edge = Stroke(K(line, 0.85f * alpha), Math.Max(1.2f, w * 0.07f)))
            {
                cv.DrawPath(path, edge);
            }

            using (SKPaint vein = Stroke(K(Rgba.White, 0.35f * alpha), Math.Max(1f, w * 0.06f)))
            {
                cv.DrawLine(bx + (ux * len * 0.18f), by + (uy * len * 0.18f), tx - (ux * len * 0.22f), ty - (uy * len * 0.22f), vein);
            }
        }

        private static SKColor K(Rgba c, float alpha = 1f) => new SKColor(c.R, c.G, c.B, (byte)Math.Max(0, Math.Min(255, Math.Round(c.A * alpha))));

        private static SKPaint Stroke(SKColor c, float width) => new SKPaint
        {
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = width,
            StrokeCap = SKStrokeCap.Round,
            StrokeJoin = SKStrokeJoin.Round,
            Color = c,
        };

        private static SKPaint Fill(SKColor c) => new SKPaint { IsAntialias = true, Style = SKPaintStyle.Fill, Color = c };

        private static float Smooth(float t)
        {
            t = Math.Max(0f, Math.Min(1f, t));
            return t * t * (3f - (2f * t));
        }

        private static float Clamp01(float t) => Math.Max(0f, Math.Min(1f, t));
    }
}
