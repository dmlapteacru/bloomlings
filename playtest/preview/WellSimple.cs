using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The well's simple looks (the owner, 2026-12-27, of look B: «Чем проще тем лучше. Мне нравится вариант B, но давай попробуем
    /// еще раз. Сделать его визуально проще»): a rim of a few big stones, the water in the pods' colour and the number lying on it,
    /// nothing else. <see cref="WellLookKind.Round"/> stands on one plain slab of the same stone the size of its patch;
    /// <see cref="WellLookKind.Square"/> is the patch itself, a square rim with round corners. A delivery is a Bloomling jumping in
    /// (the owner the same day: «нужно, чтобы персонажи … просто прыгали в него. Как будто исчезает там, то есть наполняется фонтан»);
    /// at zero Drop bobs up out of the water, dips back, the stones go one after another round the rim and the water fades.
    /// </summary>
    public static partial class WellArt
    {
        /// <summary>The simple finish, from the last delivery to the free way.</summary>
        public const float SimpleSeconds = 1.6f;

        private static readonly Rgba StoneTop = new Rgba(200, 206, 229);
        private static readonly Rgba StoneLight = new Rgba(243, 245, 253);
        private static readonly Rgba StoneSide = new Rgba(142, 148, 190);
        private static readonly Rgba StoneLine = new Rgba(84, 86, 134);
        private static readonly Rgba Inside = new Rgba(96, 98, 150);

        // The simple well's measures: its middle, the rim's outer and inner radii, its front face, and how square it is.
        private readonly struct Plain
        {
            public Plain(WellFrame f)
            {
                Box a = f.Area;
                U = Math.Min(a.Width, a.Height) / 10f;
                Square = f.Look == WellLookKind.Square;
                Face = a.Height * (Square ? 0.075f : 0.085f);
                Cx = a.CenterX;
                if (Square)
                {
                    N = 5.5f;
                    Rx = a.Width * 0.5f;
                    Ry = (a.Height - Face) * 0.5f;
                    Cy = a.Top + Ry;
                }
                else
                {
                    N = 2f;
                    Rx = Math.Min(a.Width, a.Height * 1.1f) * 0.455f;
                    Ry = Rx * 0.84f;
                    Cy = a.CenterY - (Face * 0.5f);
                }

                Ix = Rx - (U * 1.25f);
                Iy = Ry - (U * 1.05f);
            }

            public float U { get; }

            public bool Square { get; }

            public float Face { get; }

            public float Cx { get; }

            public float Cy { get; }

            public float Rx { get; }

            public float Ry { get; }

            public float Ix { get; }

            public float Iy { get; }

            public float N { get; }

            public VPoint At(float angle, float v) => PoolPoint(Cx, Cy, Ix + ((Rx - Ix) * v), Iy + ((Ry - Iy) * v), N, angle);
        }

        private static void DrawSimple(IVectorCanvas cv, WellFrame f, IWellOverlay overlay)
        {
            var g = new Plain(f);
            Pal m = Tones(f.Color);
            float q = f.Q, u = g.U;
            float slab = q < 0f ? 1f : 1f - Smooth((q - 0.80f) / 0.18f), wet = q < 0f ? 1f : 1f - Smooth((q - 0.64f) / 0.24f);
            if (!g.Square && slab > 0f)
            {
                cv.SaveLayer(slab);
                Slab(cv, f.Area, u);
                cv.Restore();
            }

            // The rim's shadow on the ground, all round it as one soft edge.
            float rim = q < 0f ? 1f : 1f - Smooth((q - 0.58f) / 0.12f);
            cv.Save();
            cv.Translate(u * 0.08f, g.Face + (u * 0.14f));
            cv.DrawPath(Pool(g.Cx, g.Cy, g.Rx, g.Ry, g.N, 0f, 0f), Fill(K(Night, 0.28f * rim)).Blurred(VBlur.Normal, u * 0.16f));
            cv.Restore();

            // The hole and the water in it, low at the start, up to the rim at the end.
            cv.SaveLayer(wet);
            float low = g.Iy * 0.62f * (1f - Smooth(f.Fill));
            VPath hole = Pool(g.Cx, g.Cy, g.Ix, g.Iy, g.N, 0f, 0f);
            cv.DrawPath(hole, Fill(Inside));
            cv.Save();
            cv.ClipPath(hole);
            float bob = (float)Math.Sin(f.Time * 1.8f) * u * 0.05f;
            foreach (WellJumper j in f.Jumpers)
            {
                // The water gives under each one and comes back a little higher.
                bob += u * ((0.16f * Bell(j.Age, 0f, 0.05f, 0.14f)) - (0.14f * Bell(j.Age, 0.10f, 0.20f, 0.42f)));
            }

            float wy = g.Cy + low + bob;
            VPath water = Pool(g.Cx, wy, g.Ix, g.Iy, g.N, 0f, 0f);
            cv.DrawPath(water, VPaint.Gradient(VGradient.Linear(new VPoint(g.Cx, wy - g.Iy), new VPoint(g.Cx, wy + g.Iy), new[] { Mix(m.Mid, m.Deep, 0.3f), Mix(m.Mid, m.Light, 0.22f) })));
            float mid = g.Cy + (low * 0.5f);
            foreach (float age in f.Splashes)
            {
                Ripple(cv, g, m, mid, age / 0.7f);
            }

            foreach (WellJumper j in f.Jumpers)
            {
                if (j.Age >= 0f)
                {
                    VPoint at = Landing(g, j, mid);
                    float k = j.Age / 0.6f;
                    if (k < 1f)
                    {
                        float r = u * (0.7f + (1.9f * EaseOut(k)));
                        cv.DrawOvalAt(at.X, at.Y, r, r * 0.62f, Stroke(K(Mix(m.Light, Rgba.White, 0.5f), 0.95f * (1f - k)), u * 0.17f));
                    }
                }
            }

            if (q >= 0f)
            {
                Ripple(cv, g, m, mid, (q - 0.06f) / 0.34f);
                Ripple(cv, g, m, mid, (q - 0.52f) / 0.34f);
            }

            cv.DrawPath(water, Stroke(Mix(m.Light, Rgba.White, 0.35f), u * 0.2f));
            float pi = (float)Math.PI;
            cv.DrawPath(Curve(x => PoolPoint(g.Cx, wy, g.Ix * 0.80f, g.Iy * 0.76f, g.N, x), pi * 1.12f, pi * 1.36f, 10), Stroke(K(Rgba.White, 0.9f), u * 0.24f));
            cv.Restore();
            cv.Restore();
            Rim(cv, g, q);

            foreach (WellDrop d in f.Drops)
            {
                float k = Clamp01(d.K);
                float x = d.X + ((g.Cx - d.X) * k), y = d.Y + ((mid - d.Y) * k) - ((float)Math.Sin(k * Math.PI) * u * 2f);
                Bead(cv, x, y, u * 0.42f, m, 1f);
            }

            float shown = q < 0f ? 1f : 1f - Smooth(q / 0.1f);
            if (shown > 0f)
            {
                float bump = 1f + (0.16f * Bell(f.SinceCount, 0f, 0.07f, 0.24f)) + (0.4f * (1f - shown));
                // In the far part of the water, so the near part is free for those who jump in.
                float size = Math.Min(Math.Max(g.Iy * 0.86f, f.TagLeast), g.Ix * 1.15f) * bump;
                overlay.Count(Box.FromCenter(g.Cx, mid - (g.Iy * 0.27f), size * 1.7f, size), f.Left, shown);
            }

            foreach (WellJumper j in f.Jumpers)
            {
                Jump(cv, g, m, j, mid, overlay);
            }

            if (q >= 0f)
            {
                Bob(cv, g, m, q, mid, overlay);
            }
        }

        /// <summary>
        /// Where a jumper meets the water: in the near part, before the number, under where it comes from (from behind, at the
        /// number's side).
        /// </summary>
        private static VPoint Landing(Plain g, WellJumper j, float y)
        {
            float dx = Math.Max(-1f, Math.Min(1f, (j.X - g.Cx) / g.Rx));
            float x = (dx * 0.5f) + ((Hash(j.Id, 71) - 0.5f) * 0.34f);
            if (j.Y < g.Cy)
            {
                x = (x < 0f ? -1f : 1f) * 0.62f;
                return new VPoint(g.Cx + (g.Ix * x), y + (g.Iy * 0.28f));
            }

            return new VPoint(g.Cx + (g.Ix * x), y + (g.Iy * (0.60f - (0.45f * x * x) + ((Hash(j.Id, 73) - 0.5f) * 0.08f))));
        }

        /// <summary>One jump: a crouch at the edge, an arc over the stones, feet first into the water and under it, with a small splash.</summary>
        private static void Jump(IVectorCanvas cv, Plain g, Pal m, WellJumper j, float y, IWellOverlay overlay)
        {
            const float Crouch = 0.20f, Under = 0.24f;
            float u = g.U, size = j.Size;
            VPoint to = Landing(g, j, y);
            if (j.Age < Under)
            {
                float crouch = Bell(j.K, 0f, Crouch * 0.7f, Crouch * 1.25f);
                float t = Clamp01((j.K - Crouch) / (1f - Crouch));
                float high = (size * 0.9f) + (u * 0.9f);
                float x = j.X + ((to.X - j.X) * t), foot = j.Y + ((to.Y - j.Y) * t) - (high * 4f * t * (1f - t));
                float side = to.X >= j.X ? 1f : -1f, lean = side * 13f * (float)Math.Sin(t * Math.PI);
                float stretch = (float)Math.Sin(Math.Min(1f, t * 1.15f) * Math.PI);
                cv.Save();
                if (j.Age >= 0f)
                {
                    // Going under: cut at the water round it, a curve lower in the middle.
                    float k = j.Age / Under, half = size * 0.85f, up = to.Y - (size * 3f);
                    foot = to.Y + (size * 1.25f * k);
                    lean = 0f;
                    stretch = 0.5f * (1f - k);
                    cv.ClipPath(new VPath().MoveTo(to.X - half, up).LineTo(to.X + half, up).LineTo(to.X + half, to.Y - (size * 0.06f)).QuadTo(to.X, to.Y + (size * 0.22f), to.X - half, to.Y - (size * 0.06f)).Close());
                }

                overlay.Walker(new Box(x - (size * 0.5f), foot - size, x + (size * 0.5f), foot), lean, 1f + (0.15f * crouch) - (0.08f * stretch), 1f - (0.18f * crouch) + (0.11f * stretch));
                cv.Restore();
            }

            if (j.Age >= 0f)
            {
// The splash goes off to both sides, clear of its face as it goes under.
                var drops = new Pal(Rgba.White, Mix(m.Light, Rgba.White, 0.35f), Mix(m.Light, m.Mid, 0.4f), m.Line);
                for (int i = 0; i < 6; i++)
                {
                    float side = i % 2 == 0 ? -1f : 1f, far = 0.55f + (0.3f * (i / 2)) + (0.2f * Hash(j.Id + i, 75));
                    float k = (j.Age - (0.02f * (i / 2))) / (0.30f + (0.05f * (i / 2)));
                    if (k > 0f && k < 1f)
                    {
                        float bx = to.X + (side * size * (0.42f + (far * k))), by = to.Y - (size * (1.1f - (0.22f * (i / 2))) * 4f * k * (1f - k));
                        Bead(cv, bx, by, size * (0.13f - (0.02f * (i / 2))) * (1f - (0.35f * k)), drops, 1f - (k * k * k));
                    }
                }
            }
        }

        /// <summary>One plain slab of the rim's stone the size of the patch: its corners are the well's too.</summary>
        private static void Slab(IVectorCanvas cv, Box a, float u)
        {
            float face = u * 0.32f, rx = a.Width * 0.5f, ry = (a.Height - face) * 0.5f, cy = a.Top + ry;
            cv.DrawPath(Pool(a.CenterX, cy + face, rx, ry, 6f, 0f, 0f), Fill(new Rgba(150, 155, 192)));
            VPath top = Pool(a.CenterX, cy, rx, ry, 6f, 0f, 0f);
            cv.DrawPath(top, Fill(new Rgba(214, 217, 234)));
            cv.DrawPath(top, Stroke(new Rgba(150, 155, 192), u * 0.1f));
        }

        private static void Ripple(IVectorCanvas cv, Plain g, Pal m, float y, float k)
        {
            if (k <= 0f || k >= 1f)
            {
                return;
            }

            float e = 0.25f + (0.75f * EaseOut(k));
            cv.DrawPath(Pool(g.Cx, y, g.Ix * e, g.Iy * e, g.N, 0f, 0f), Stroke(K(Mix(m.Light, Rgba.White, 0.5f), 0.9f * (1f - k)), g.U * 0.16f));
        }

        /// <summary>The rim: a few big stones of one kind, equal as seen round it, each a top and a front face. At the finish they hop off in turn.</summary>
        private static void Rim(IVectorCanvas cv, Plain g, float q)
        {
            float u = g.U;
            int n = g.Square ? 12 : 10;
            float[] cuts = Cuts(g, n);
            cv.DrawPath(q < 0.60f ? Band(g) : new VPath(), Fill(StoneLine));
            var order = new List<int>();
            for (int i = 0; i < n; i++)
            {
                order.Add(i);
            }

            // The far stones first.
            order.Sort((x, y) => g.At((cuts[x] + cuts[x + 1]) * 0.5f, 0.5f).Y.CompareTo(g.At((cuts[y] + cuts[y + 1]) * 0.5f, 0.5f).Y));
            foreach (int i in order)
            {
                float a0 = cuts[i], a1 = cuts[i + 1], mid = (a0 + a1) * 0.5f;
                float off = q < 0f ? 0f : Clamp01((q - 0.60f - (0.14f * i / n)) / 0.12f);
                VPoint c = g.At(mid, 0.5f);
                float glint = q < 0f ? 0f : (q - 0.60f - (0.14f * i / n) - 0.07f) / 0.17f;
                if (glint > 0f && glint < 1f)
                {
                    float shine = (float)Math.Sin(glint * Math.PI);
                    Twinkle(cv, c.X, c.Y - (u * 0.9f * glint), u * 0.75f * shine, shine, Rgba.White);
                }

                if (off >= 1f)
                {
                    continue;
                }

                cv.Save();
                if (off > 0f)
                {
                    float size = off < 0.35f ? 1f + (0.14f * Smooth(off / 0.35f)) : 1.14f * (1f - Smooth((off - 0.35f) / 0.65f));
                    cv.Translate(0f, -u * 0.5f * (float)Math.Sin(off * Math.PI));
                    cv.Scale(size, size, c.X, c.Y);
                }

                float gap = 0.012f;
                VPath top = Tile(g.At, a0 + gap, a1 - gap, 0f, 1f, 0.07f, 0.24f, 16);
                if (Math.Sin(mid) > -0.05f)
                {
                    VPoint Front(float a, float v)
                    {
                        VPoint p = g.At(a, 1f);
                        return new VPoint(p.X, p.Y + (v * g.Face));
                    }

                    VPath face = Tile(Front, a0 + gap, a1 - gap, -0.6f, 1f, 0.07f, 0.4f, 16);
                    cv.DrawPath(face, Fill(StoneSide));
                    cv.DrawPath(face, Stroke(StoneLine, u * 0.09f));
                }

                cv.DrawPath(top, VPaint.Gradient(VGradient.Linear(new VPoint(c.X - u, c.Y - u), new VPoint(c.X + u, c.Y + u), new[] { StoneLight, StoneTop })));
                cv.DrawPath(top, Stroke(StoneLine, u * 0.09f));
                cv.Restore();
            }
        }

        // The mortar: the rim's whole band and its front face.
        private static VPath Band(Plain g)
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

        /// <summary>The stones' edges as angles, at equal steps along the rim's middle line; the first stone is the top one's right half's.</summary>
        private static float[] Cuts(Plain g, int n)
        {
            const int N = 720;
            double from = -Math.PI * 0.5;
            var length = new float[N + 1];
            for (int i = 1; i <= N; i++)
            {
                VPoint p = g.At((float)(from + ((i - 1) * 2.0 * Math.PI / N)), 0.6f), r = g.At((float)(from + (i * 2.0 * Math.PI / N)), 0.6f);
                length[i] = length[i - 1] + (float)Math.Sqrt(((r.X - p.X) * (r.X - p.X)) + ((r.Y - p.Y) * (r.Y - p.Y)));
            }

            var cuts = new float[n + 1];
            int at = 0;
            for (int i = 0; i <= n; i++)
            {
                // Round: a stone in the middle of the top. Square: a joint there, so a stone goes round every corner.
                float want = length[N] * ((i + (g.Square ? 0f : 0.5f)) / n);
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

        /// <summary>Drop bobs up out of the water to his waist, cheers once and dips back: he never leaves the well.</summary>
        private static void Bob(IVectorCanvas cv, Plain g, Pal m, float q, float y, IWellOverlay overlay)
        {
            float u = g.U, size = Math.Min(u * 6.2f, g.Ix * 1.7f);
            float up = q < 0.08f ? 0f : q < 0.24f ? EaseOut((q - 0.08f) / 0.16f) * 1.1f : q < 0.32f ? 1.1f - (0.1f * Smooth((q - 0.24f) / 0.08f)) : q < 0.52f ? 1f : 1f - Smooth((q - 0.52f) / 0.12f);
            float hop = Bell(q, 0.34f, 0.42f, 0.50f);
            Burst(cv, g.Cx, y, g.Iy * 0.8f, u, m, (q - 0.10f) / 0.26f, 9, 1);
            if (up <= 0.01f)
            {
                return;
            }

            // Cut at the water round him: a curve, lower in the middle.
            float line = y + (g.Iy * 0.40f), half = size * 0.5f;
            float foot = line + (size * (1f - (0.68f * up))) - (hop * size * 0.12f);
            cv.Save();
            cv.ClipPath(new VPath().MoveTo(g.Cx - (size * 2f), line - (size * 3f)).LineTo(g.Cx + (size * 2f), line - (size * 3f)).LineTo(g.Cx + (size * 2f), line - (u * 0.1f)).LineTo(g.Cx + half, line - (u * 0.1f)).QuadTo(g.Cx, line + (u * 0.75f), g.Cx - half, line - (u * 0.1f)).LineTo(g.Cx - (size * 2f), line - (u * 0.1f)).Close());
            float w = size * (1f - (0.05f * hop)), h = size * (1f + (0.06f * hop));

            // Gone from sight before only the tip of his head is left over the water (it reads as a fin).
            float seen = q < 0.5f ? 1f : Smooth((up - 0.42f) / 0.3f);
            overlay.Hero(Box.FromCenter(0f, 0f, 0f, 0f), new Box(g.Cx - (w * 0.5f), foot - h, g.Cx + (w * 0.5f), foot), seen);
            cv.Restore();
            float a = Clamp01(up * 2f);
            cv.DrawPath(new VPath().MoveTo(g.Cx - (half * 0.72f), line + (u * 0.12f)).QuadTo(g.Cx, line + (u * 0.72f), g.Cx + (half * 0.72f), line + (u * 0.12f)), Stroke(K(Mix(m.Light, Rgba.White, 0.55f), a), u * 0.2f));
        }
    }
}
