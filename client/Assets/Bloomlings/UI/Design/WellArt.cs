using System;
using System.Collections.Generic;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The drawing of Drop's well (rules 17 §8 «Drop Колодец», spec 006 FR-073; the owner's look B1 of 2026-12-27: «Чем проще тем
    /// лучше … Сделать его визуально проще», then «Вариант B1»; stills in <c>product/previews/well-jump-2026-12-27/</c>): a rim of ten
    /// big equal stones on one plain slab of the same stone, and water in the pods' colour. Each part is drawn alone and at rest,
    /// as the still picture <see cref="WellLook"/> moves, scales and fades. Flat 2D on the kit's vector canvas, lit from the upper left.
    /// </summary>
    public static class WellArt
    {
        /// <summary>The rim's stones.</summary>
        public const int Stones = 10;

        private static readonly Rgba StoneTop = new Rgba(200, 206, 229);
        private static readonly Rgba StoneLight = new Rgba(243, 245, 253);
        private static readonly Rgba StoneSide = new Rgba(142, 148, 190);
        private static readonly Rgba StoneLine = new Rgba(84, 86, 134);
        private static readonly Rgba SlabTop = new Rgba(214, 217, 234);
        private static readonly Rgba SlabSide = new Rgba(150, 155, 192);
        private static readonly Rgba Inside = new Rgba(96, 98, 150);
        private static readonly Rgba Night = new Rgba(40, 32, 84);

        /// <summary>A colour as light, body, depth and line: any of the 24 materials, the white and the black too.</summary>
        public readonly struct Tone
        {
            public Tone(Rgba light, Rgba mid, Rgba deep, Rgba line)
            {
                Light = light;
                Mid = mid;
                Deep = deep;
                Line = line;
            }

            public Rgba Light { get; }

            public Rgba Mid { get; }

            public Rgba Deep { get; }

            public Rgba Line { get; }

            public static Tone Of(Rgba c)
            {
                float lum = ((0.299f * c.R) + (0.587f * c.G) + (0.114f * c.B)) / 255f;
                var violet = new Rgba(38, 22, 96);
                Rgba deep = Darken(c, 0.66f + (0.1f * lum)).Mix(violet, 0.16f), line = Darken(c, 0.36f + (0.08f * lum)).Mix(violet, 0.25f);
                Rgba light = c.Mix(Rgba.White, 0.5f + (0.12f * lum)), mid = lum < 0.25f ? c.Mix(Rgba.White, 0.1f) : c;
                return new Tone(light, mid, deep, line);
            }

            /// <summary>The spray of a jump: the water's colour, much whiter.</summary>
            public Tone Spray => new Tone(Rgba.White, Light.Mix(Rgba.White, 0.35f), Light.Mix(Mid, 0.4f), Line);
        }

        /// <summary>The well's measures in its patch: its middle, the rim's outer and inner radii and its front face, all in the patch's units.</summary>
        public readonly struct Shape
        {
            public Shape(Box area)
            {
                Area = area;
                U = Math.Min(area.Width, area.Height) / 10f;
                Face = area.Height * 0.085f;
                Cx = area.CenterX;
                Cy = area.CenterY - (Face * 0.5f);
                Rx = Math.Min(area.Width, area.Height * 1.1f) * 0.455f;
                Ry = Rx * 0.84f;
                Ix = Rx - (U * 1.25f);
                Iy = Ry - (U * 1.05f);
            }

            public Box Area { get; }

            /// <summary>A tenth of the patch's shorter side: every width and small size is in it.</summary>
            public float U { get; }

            public float Face { get; }

            public float Cx { get; }

            public float Cy { get; }

            public float Rx { get; }

            public float Ry { get; }

            public float Ix { get; }

            public float Iy { get; }

            /// <summary>A point of the rim's top: <paramref name="v"/> 0 at the water, 1 at its outer edge.</summary>
            public VPoint At(float angle, float v) => Oval(Cx, Cy, Ix + ((Rx - Ix) * v), Iy + ((Ry - Iy) * v), 2f, angle);
        }

        /// <summary>One plain slab of the rim's stone the size of the patch: its corners are the well's too.</summary>
        public static void DrawSlab(IVectorCanvas cv, Shape g)
        {
            Box a = g.Area;
            float face = g.U * 0.32f, rx = a.Width * 0.5f, ry = (a.Height - face) * 0.5f, cy = a.Top + ry;
            cv.DrawPath(Pool(a.CenterX, cy + face, rx, ry, 6f), VPaint.Fill(SlabSide));
            VPath top = Pool(a.CenterX, cy, rx, ry, 6f);
            cv.DrawPath(top, VPaint.Fill(SlabTop));
            cv.DrawPath(top, VPaint.Line(SlabSide, g.U * 0.1f));
        }

        /// <summary>The rim's shadow on the slab, all round it as one soft edge.</summary>
        public static void DrawShade(IVectorCanvas cv, Shape g)
        {
            cv.Save();
            cv.Translate(g.U * 0.08f, g.Face + (g.U * 0.14f));
            cv.DrawPath(Pool(g.Cx, g.Cy, g.Rx, g.Ry, 2f), VPaint.Fill(Fade(Night, 0.28f)).Blurred(VBlur.Normal, g.U * 0.16f));
            cv.Restore();
        }

        /// <summary>The well's inside, seen over the water while it is low.</summary>
        public static void DrawHole(IVectorCanvas cv, Shape g) => cv.DrawPath(Pool(g.Cx, g.Cy, g.Ix, g.Iy, 2f), VPaint.Fill(Inside));

        /// <summary>The water at the rim: the whole mouth, deeper far away, a light edge and one gloss. Lower, it is moved down and the rim covers its near edge.</summary>
        public static void DrawWater(IVectorCanvas cv, Shape g, Tone m)
        {
            float u = g.U, pi = (float)Math.PI;
            VPath water = Pool(g.Cx, g.Cy, g.Ix, g.Iy, 2f);
            cv.DrawPath(water, VPaint.Gradient(VGradient.Linear(new VPoint(g.Cx, g.Cy - g.Iy), new VPoint(g.Cx, g.Cy + g.Iy), new[] { m.Mid.Mix(m.Deep, 0.3f), m.Mid.Mix(m.Light, 0.22f) })));
            cv.DrawPath(water, VPaint.Line(m.Light.Mix(Rgba.White, 0.35f), u * 0.2f));
            var gloss = new VPath();
            for (int i = 0; i <= 10; i++)
            {
                VPoint p = Oval(g.Cx, g.Cy, g.Ix * 0.80f, g.Iy * 0.76f, 2f, pi * (1.12f + (0.024f * i)));
                gloss = i == 0 ? gloss.MoveTo(p) : gloss.LineTo(p);
            }

            cv.DrawPath(gloss, VPaint.Line(Fade(Rgba.White, 0.9f), u * 0.24f));
        }

        /// <summary>A ring on the water round (0, 0), <paramref name="rx"/> × <paramref name="ry"/>.</summary>
        public static void DrawRing(IVectorCanvas cv, float rx, float ry, float width, Tone m) => cv.DrawOvalAt(0f, 0f, rx, ry, VPaint.Line(m.Light.Mix(Rgba.White, 0.5f), width));

        /// <summary>The whole rim: the mortar, then its stones, the far ones first.</summary>
        public static void DrawRim(IVectorCanvas cv, Shape g)
        {
            cv.DrawPath(Mortar(g), VPaint.Fill(StoneLine));
            float[] cuts = Cuts(g);
            foreach (int i in Order(g, cuts))
            {
                Stone(cv, g, cuts, i);
            }
        }

        /// <summary>Stone <paramref name="index"/> of the rim alone: its top and, on the near side, its front face.</summary>
        public static void DrawStone(IVectorCanvas cv, Shape g, int index) => Stone(cv, g, Cuts(g), index);

        /// <summary>The middle of each stone's top, and the order they are drawn in (the far ones first).</summary>
        public static (VPoint[] Middles, int[] Order) StonesOf(Shape g)
        {
            float[] cuts = Cuts(g);
            var middles = new VPoint[Stones];
            for (int i = 0; i < Stones; i++)
            {
                middles[i] = g.At((cuts[i] + cuts[i + 1]) * 0.5f, 0.5f);
            }

            return (middles, Order(g, cuts));
        }

        /// <summary>A bead of water round (0, 0).</summary>
        public static void DrawBead(IVectorCanvas cv, float r, Tone m)
        {
            cv.DrawCircle(0f, 0f, r, VPaint.Gradient(VGradient.RadialOf(new VPoint(-r * 0.3f, -r * 0.35f), r * 1.5f, new[] { m.Light, m.Mid, m.Deep }, new[] { 0f, 0.5f, 1f })));
            cv.DrawCircle(0f, 0f, r, VPaint.Line(Fade(m.Line, 0.85f), Math.Max(0.8f, r * 0.16f)));
            cv.DrawCircle(-r * 0.35f, -r * 0.35f, r * 0.24f, VPaint.Fill(Fade(Rgba.White, 0.95f)));
        }

        /// <summary>The water's edge round Drop's waist: a curve about (0, 0), lower in its middle.</summary>
        public static void DrawLip(IVectorCanvas cv, float half, float u, Tone m) =>
            cv.DrawPath(new VPath().MoveTo(-half, 0f).QuadTo(0f, u * 0.6f, half, 0f), VPaint.Line(m.Light.Mix(Rgba.White, 0.55f), u * 0.2f));

        // ------------------------------------------------------------------------------------------------ the rim

        private static void Stone(IVectorCanvas cv, Shape g, float[] cuts, int i)
        {
            const float Gap = 0.012f;
            float u = g.U, a0 = cuts[i] + Gap, a1 = cuts[i + 1] - Gap, mid = (cuts[i] + cuts[i + 1]) * 0.5f;
            VPoint c = g.At(mid, 0.5f);
            if (Math.Sin(mid) > -0.05f)
            {
                VPoint Front(float a, float v)
                {
                    VPoint p = g.At(a, 1f);
                    return new VPoint(p.X, p.Y + (v * g.Face));
                }

                VPath face = Tile(Front, a0, a1, -0.6f, 1f, 0.07f, 0.4f);
                cv.DrawPath(face, VPaint.Fill(StoneSide));
                cv.DrawPath(face, VPaint.Line(StoneLine, u * 0.09f));
            }

            VPath top = Tile(g.At, a0, a1, 0f, 1f, 0.07f, 0.24f);
            cv.DrawPath(top, VPaint.Gradient(VGradient.Linear(new VPoint(c.X - u, c.Y - u), new VPoint(c.X + u, c.Y + u), new[] { StoneLight, StoneTop })));
            cv.DrawPath(top, VPaint.Line(StoneLine, u * 0.09f));
        }

        private static int[] Order(Shape g, float[] cuts)
        {
            var order = new List<int>();
            for (int i = 0; i < Stones; i++)
            {
                order.Add(i);
            }

            float Y(int i) => g.At((cuts[i] + cuts[i + 1]) * 0.5f, 0.5f).Y;
            order.Sort((x, y) => Y(x) != Y(y) ? Y(x).CompareTo(Y(y)) : x.CompareTo(y));
            return order.ToArray();
        }

        // The rim's whole band and its front face.
        private static VPath Mortar(Shape g)
        {
            const int N = 96;
            var path = new VPath();
            for (int i = 0; i <= N; i++)
            {
                VPoint p = g.At((float)(i * 2.0 * Math.PI / N), 1f);
                p = new VPoint(p.X, p.Y + (p.Y > g.Cy ? g.Face : 0f));
                path = i == 0 ? path.MoveTo(p) : path.LineTo(p);
            }

            for (int i = N; i >= 0; i--)
            {
                path.LineTo(g.At((float)(i * 2.0 * Math.PI / N), 0f));
            }

            return path.Close();
        }

        /// <summary>The stones' edges as angles, at equal steps along the rim's middle line, one stone's middle at the top.</summary>
        private static float[] Cuts(Shape g)
        {
            const int N = 720;
            double from = -Math.PI * 0.5;
            var length = new float[N + 1];
            for (int i = 1; i <= N; i++)
            {
                VPoint p = g.At((float)(from + ((i - 1) * 2.0 * Math.PI / N)), 0.6f), r = g.At((float)(from + (i * 2.0 * Math.PI / N)), 0.6f);
                length[i] = length[i - 1] + (float)Math.Sqrt(((r.X - p.X) * (r.X - p.X)) + ((r.Y - p.Y) * (r.Y - p.Y)));
            }

            var cuts = new float[Stones + 1];
            int at = 0;
            for (int i = 0; i <= Stones; i++)
            {
                float want = length[N] * ((i + 0.5f) / Stones);
                float turns = 0f;
                if (want > length[N])
                {
                    want -= length[N];
                    turns = (float)(2.0 * Math.PI);
                    at = 0;
                }

                while (at < N && length[at + 1] < want)
                {
                    at++;
                }

                float part = (want - length[at]) / Math.Max(1e-4f, length[at + 1] - length[at]);
                cuts[i] = (float)(from + ((at + part) * 2.0 * Math.PI / N)) + turns;
            }

            return cuts;
        }

        // ------------------------------------------------------------------------------------------------ paths and colours

        /// <summary>A rounded patch of a surface given by <paramref name="map"/>, between two values of each of its parameters.</summary>
        private static VPath Tile(Func<float, float, VPoint> map, float a0, float a1, float b0, float b1, float ra, float rb)
        {
            const int N = 16;
            ra = Math.Min(ra, (a1 - a0) * 0.48f);
            rb = Math.Min(rb, (b1 - b0) * 0.48f);
            var path = new VPath().MoveTo(map(a0 + ra, b0));
            void Side(float a, float b, float a2, float b2)
            {
                for (int i = 1; i <= N; i++)
                {
                    float k = i / (float)N;
                    path.LineTo(map(a + ((a2 - a) * k), b + ((b2 - b) * k)));
                }
            }

            Side(a0 + ra, b0, a1 - ra, b0);
            path.QuadTo(map(a1, b0), map(a1, b0 + rb));
            Side(a1, b0 + rb, a1, b1 - rb);
            path.QuadTo(map(a1, b1), map(a1 - ra, b1));
            Side(a1 - ra, b1, a0 + ra, b1);
            path.QuadTo(map(a0, b1), map(a0, b1 - rb));
            Side(a0, b1 - rb, a0, b0 + rb);
            path.QuadTo(map(a0, b0), map(a0 + ra, b0));
            return path.Close();
        }

        // A point of an oval (n 2) or a rounded square (n 6).
        private static VPoint Oval(float cx, float cy, float rx, float ry, float n, float angle)
        {
            double c = Math.Cos(angle), s = Math.Sin(angle);
            double r = Math.Pow(Math.Pow(Math.Abs(c), n) + Math.Pow(Math.Abs(s), n), -1.0 / n);
            return new VPoint(cx + (float)(rx * r * c), cy + (float)(ry * r * s));
        }

        private static VPath Pool(float cx, float cy, float rx, float ry, float n)
        {
            const int N = 96;
            var path = new VPath();
            for (int i = 0; i < N; i++)
            {
                VPoint p = Oval(cx, cy, rx, ry, n, (float)(i * 2.0 * Math.PI / N));
                path = i == 0 ? path.MoveTo(p) : path.LineTo(p);
            }

            return path.Close();
        }

        private static Rgba Darken(Rgba c, float k) => new Rgba((byte)(c.R * k), (byte)(c.G * k), (byte)(c.B * k), c.A);

        private static Rgba Fade(Rgba c, float alpha) => new Rgba(c.R, c.G, c.B, (byte)Math.Max(0, Math.Min(255, Math.Round(c.A * alpha))));
    }
}
