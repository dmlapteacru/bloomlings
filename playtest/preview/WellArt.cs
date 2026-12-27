using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>The two looks of Drop's well shown to the owner (<see cref="WellArt"/>).</summary>
    public enum WellLookKind
    {
        /// <summary>A: a round stone well under a little shingled roof in the well's colour, with a windlass and a bucket.</summary>
        Roofed,

        /// <summary>B: a low, wide stone well open to the sky, its water filling most of the patch, a lily on it.</summary>
        Open,

        /// <summary>The owner's «проще» of 2026-12-27: a round rim on one plain slab of the same stone.</summary>
        Round,

        /// <summary>The same, a square rim with round corners as big as the patch.</summary>
        Square,
    }

    /// <summary>One delivery on its way: a drop of the well's colour thrown by a courier at the edge (<see cref="K"/> 0) into the water (1).</summary>
    public readonly struct WellDrop
    {
        public WellDrop(float x, float y, float k)
        {
            X = x;
            Y = y;
            K = k;
        }

        public float X { get; }

        public float Y { get; }

        public float K { get; }
    }

    /// <summary>Everything the well's look needs for one frame (screen pixels, seconds).</summary>
    public sealed class WellFrame
    {
        /// <summary>The patch the well stands on: its cells' tops and the front band of its bottom row.</summary>
        public Box Area;

        public WellLookKind Look;

        /// <summary>The one material the well takes.</summary>
        public Rgba Color;

        /// <summary>The deliveries still to come (the tag's number) and how full the well is, 0–1 (moving smoothly between two counts).</summary>
        public int Left;

        public float Fill;

        /// <summary>The finish's share played, 0–1, or -1 while the well still takes deliveries.</summary>
        public float Q = -1f;

        /// <summary>Seconds since the last delivery (large when none is recent), and the page's clock.</summary>
        public float SinceCount = 99f;

        public float Time;

        /// <summary>The deliveries in the air, and the ages in seconds of the splashes still ringing.</summary>
        public List<WellDrop> Drops = new List<WellDrop>();

        public List<float> Splashes = new List<float>();

        /// <summary>The Bloomlings jumping in (the simple looks; the owner, 2026-12-27: they jump into the well and are gone in it, so it fills).</summary>
        public List<WellJumper> Jumpers = new List<WellJumper>();

        /// <summary>The tag's least size (a readable number on a small patch), and the board's box Drop must stay in.</summary>
        public float TagLeast;

        public Box? Room;
    }

    /// <summary>
    /// A Bloomling jumping in: from (<see cref="X"/>, <see cref="Y"/>), where its foot stands at the well's edge, <see cref="K"/> 0–1
    /// from its crouch to its touching the water, then <see cref="Age"/> seconds in it (-1 before).
    /// </summary>
    public readonly struct WellJumper
    {
        public WellJumper(float x, float y, float size, float k, float age, int id)
        {
            X = x;
            Y = y;
            Size = size;
            K = k;
            Age = age;
            Id = id;
        }

        public float X { get; }

        public float Y { get; }

        public float Size { get; }

        public float K { get; }

        public float Age { get; }

        public int Id { get; }
    }

    /// <summary>What the well's look leaves to its host: the pods' cube with the number, and Drop's stock frame.</summary>
    public interface IWellOverlay
    {
        void Tag(Box box, int left, float alpha);

        /// <summary>The number alone, in the pods' lettering (the simple looks: it lies on the water).</summary>
        void Count(Box box, int left, float alpha);

        void Hero(Box shadow, Box hero, float alpha);

        /// <summary>A Bloomling of the well's colour, turned by degrees about its middle and squashed about its foot.</summary>
        void Walker(Box box, float turn, float sx, float sy);
    }

    /// <summary>
    /// The look mock of Drop's well (17 §8 «Drop Колодец», the owner, 2026-12-26: «Сделай драфт колодца. Хочу посмотреть как он
    /// будет выглядеть»): a storybook stone well on a mossy flagstone patch that hides nothing (its cells are the well's own). The
    /// water, and in look A the roof, are of the one material it takes; the pods' own cube in that colour hangs on its front and
    /// counts the deliveries down; every courier throws a drop in, the water rises, at zero it brims, Drop leaps out and the well
    /// sinks into its puddle, which drains and leaves a free way. Drawn on the kit's vector canvas like the bud
    /// (<see cref="BudArt"/>), so an approved look moves into the kit as it is; flat 2D drawing only, lit from the upper left.
    /// </summary>
    public static partial class WellArt
    {
        private readonly struct Pal
        {
            public Pal(Rgba light, Rgba mid, Rgba deep, Rgba line)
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
        }

        private sealed class Geo
        {
            public Box A;
            public float U;
            public float Cx, Cy;

            // The well's mouth: the cap's outer and inner radii, the cap's thickness, the wall's height.
            public float Rx, Ry, Ix, Iy, Lip, Wall;

            public float FootY;
            public bool Roof;
        }

        private static readonly Pal[] Stones =
        {
            new Pal(new Rgba(248, 250, 255), new Rgba(212, 220, 240), new Rgba(158, 168, 206), new Rgba(76, 80, 128)),
            new Pal(new Rgba(255, 247, 238), new Rgba(230, 217, 214), new Rgba(178, 160, 176), new Rgba(84, 72, 116)),
            new Pal(new Rgba(236, 244, 255), new Rgba(190, 205, 234), new Rgba(134, 149, 196), new Rgba(68, 76, 128)),
            new Pal(new Rgba(246, 243, 255), new Rgba(210, 206, 236), new Rgba(158, 152, 202), new Rgba(76, 72, 126)),
        };

        private static readonly Pal[] Flags =
        {
            new Pal(new Rgba(255, 249, 232), new Rgba(240, 225, 196), new Rgba(204, 180, 148), new Rgba(132, 106, 84)),
            new Pal(new Rgba(255, 246, 236), new Rgba(236, 216, 200), new Rgba(198, 170, 154), new Rgba(130, 100, 90)),
            new Pal(new Rgba(250, 248, 240), new Rgba(228, 222, 208), new Rgba(188, 178, 164), new Rgba(118, 106, 98)),
        };

        private static readonly Pal Wood = new Pal(new Rgba(255, 206, 134), new Rgba(222, 146, 76), new Rgba(160, 90, 44), new Rgba(96, 46, 26));
        private static readonly Pal WoodDeep = new Pal(new Rgba(226, 158, 92), new Rgba(178, 106, 56), new Rgba(120, 64, 36), new Rgba(80, 38, 24));
        private static readonly Pal Rope = new Pal(new Rgba(255, 240, 200), new Rgba(236, 204, 142), new Rgba(188, 144, 86), new Rgba(120, 80, 46));
        private static readonly Pal Moss = new Pal(new Rgba(206, 240, 118), new Rgba(134, 202, 78), new Rgba(76, 156, 62), new Rgba(40, 110, 50));
        private static readonly Pal Blush = new Pal(new Rgba(255, 252, 254), new Rgba(255, 206, 230), new Rgba(244, 136, 190), new Rgba(186, 60, 122));
        private static readonly Pal Blue = new Pal(new Rgba(244, 250, 255), new Rgba(170, 206, 255), new Rgba(100, 146, 240), new Rgba(48, 76, 170));
        private static readonly Rgba Gold = new Rgba(255, 210, 80);
        private static readonly Rgba Night = new Rgba(40, 32, 84);
        private static readonly Rgba Ground = new Rgba(70, 48, 40);

        /// <summary>The tag's box at rest: the pods' cube on the well's front.</summary>
        public static Box TagBox(WellFrame f)
        {
            Geo g = Layout(f);
            float size = Math.Max(g.U * 2.9f, Math.Min(f.TagLeast, Math.Min(g.A.Width, g.A.Height) * 0.44f));
            return Box.FromCenter(g.Cx, g.A.Bottom - (g.U * 0.15f) - (size * 0.5f), size, size);
        }

        /// <summary>Where a delivery lands: the middle of the water now.</summary>
        public static VPoint WaterPoint(WellFrame f)
        {
            Geo g = Layout(f);
            return new VPoint(g.Cx, g.Cy + Depth(g, f.Fill));
        }

        public static void Draw(IVectorCanvas cv, WellFrame f, IWellOverlay overlay)
        {
            float q = f.Q;
            if (q >= 1f)
            {
                return;
            }

            if (f.Look == WellLookKind.Round || f.Look == WellLookKind.Square)
            {
                DrawSimple(cv, f, overlay);
                return;
            }

            Geo g = Layout(f);
            Pal m = Tones(f.Color);
            float puddle = q < 0f ? 0f : EaseInOut((q - 0.17f) / 0.27f);
            float drain = q < 0f ? 0f : EaseInOut((q - 0.74f) / 0.22f);
            float sink = q < 0f ? 0f : EaseInOut((q - 0.43f) / 0.27f);
            Pad(cv, g, f, q < 0f ? 0f : Smooth((q - 0.40f) / 0.07f));
            if (puddle > 0f)
            {
                Puddle(cv, g, m, q, puddle, drain);
            }

            if (sink < 1f)
            {
                cv.Save();
                if (sink > 0f)
                {
                    // Sinking into its own puddle: cut at the waterline round its foot (wider as the roof comes down to it).
                    cv.ClipPath(Waterline(g, 1.02f + (WaterWide(g) * sink), true));
                    float rock = (float)Math.Sin(sink * 15f) * 2.4f * (1f - sink);
                    cv.Translate(0f, sink * ((g.FootY + g.Ry) - g.A.Top + (g.U * 1.3f)));
                    cv.Rotate(rock, g.Cx, g.FootY);
                }

                if (q >= 0f)
                {
                    // The swell before Drop comes: a squash and a stretch about the foot.
                    float pre = Bell(q, 0.0f, 0.07f, 0.14f);
                    float up = Bell(q, 0.10f, 0.17f, 0.30f);
                    cv.Scale(1f + (0.05f * pre) - (0.03f * up), 1f - (0.07f * pre) + (0.06f * up), g.Cx, g.FootY + g.Ry);
                }
                else
                {
                    float bump = Bell(f.SinceCount, 0f, 0.07f, 0.24f);
                    cv.Scale(1f + (0.012f * bump), 1f - (0.016f * bump), g.Cx, g.FootY + g.Ry);
                }

                Well(cv, g, f, m);
                cv.Restore();
                if (sink > 0f)
                {
                    float a = Smooth(sink / 0.12f) * (1f - Smooth((sink - 0.86f) / 0.14f));
                    VPath line = Waterline(g, 1.02f + (WaterWide(g) * sink), false);
                    cv.DrawPath(line, Stroke(K(m.Line, 0.45f * a), g.U * 0.34f));
                    cv.DrawPath(line, Stroke(K(Mix(m.Light, Rgba.White, 0.7f), a), g.U * 0.2f));
                }
            }

            TagPart(cv, g, f, overlay);
            if (q >= 0f)
            {
                Show(cv, g, m, q);
                Hero(cv, g, f, m, q, overlay);
            }
            else
            {
                Glints(cv, g, f);
            }
        }

        /// <summary>How much wider than the foot the waterline gets: look A's roof is wider than its wall.</summary>
        private static float WaterWide(Geo g) => g.Roof ? 0.28f : 0.02f;

        /// <summary>The line where the well's front meets the ground (its foot's ellipse, <paramref name="wide"/> times as big): alone, or with everything over it.</summary>
        private static VPath Waterline(Geo g, float wide, bool above)
        {
            float rx = g.Rx * wide, ry = g.Ry * wide, reach = g.A.Height * 3f;
            var path = new VPath();
            if (above)
            {
                path.MoveTo(g.Cx + reach, g.A.Top - reach).LineTo(g.Cx - reach, g.A.Top - reach).LineTo(g.Cx - reach, g.FootY);
            }

            const int N = 36;
            for (int i = 0; i <= N; i++)
            {
                VPoint p = Ring(g, rx, ry, (float)Math.PI * (1f - (i / (float)N)), g.FootY - g.Cy);
                path = i == 0 && !above ? path.MoveTo(p) : path.LineTo(p);
            }

            return above ? path.LineTo(g.Cx + reach, g.FootY).Close() : path;
        }

        // ------------------------------------------------------------------------------------------------ geometry

        private static Geo Layout(WellFrame f)
        {
            Box a = f.Area;
            float u = Math.Min(a.Width, a.Height) / 10f;
            var g = new Geo { A = a, U = u, Cx = a.CenterX, Roof = f.Look == WellLookKind.Roofed };
            if (g.Roof)
            {
                g.Rx = Math.Min(a.Width, a.Height * 1.05f) * 0.375f;
                g.Ry = g.Rx * 0.56f;
                g.Cy = a.Top + (a.Height * 0.605f);
                g.Wall = a.Height * 0.105f;
            }
            else
            {
                g.Rx = Math.Min(a.Width, a.Height * 1.12f) * 0.455f;
                g.Ry = g.Rx * 0.72f;
                g.Cy = a.Top + (a.Height * 0.435f);
                g.Wall = a.Height * 0.13f;
            }

            g.Lip = a.Height * 0.042f;
            float rim = g.Roof ? 0.225f : 0.20f;
            g.Ix = g.Rx * (1f - rim);
            g.Iy = g.Ry * (1f - (rim * 1.12f));
            g.FootY = g.Cy + g.Lip + g.Wall;
            return g;
        }

        /// <summary>How far under the mouth the water stands, from a dark crescent deep down to the very brim.</summary>
        private static float Depth(Geo g, float fill) => g.Iy * (1.02f - (0.95f * Clamp01(fill)));

        private static VPoint Ring(Geo g, float rx, float ry, float angle, float down) =>
            new VPoint(g.Cx + (rx * (float)Math.Cos(angle)), g.Cy + (ry * (float)Math.Sin(angle)) + down);

        /// <summary>A rounded patch of a surface given by <paramref name="map"/>, between two values of each of its parameters.</summary>
        private static VPath Tile(Func<float, float, VPoint> map, float a0, float a1, float b0, float b1, float ra, float rb, int n = 7)
        {
            ra = Math.Min(ra, Math.Abs(a1 - a0) * 0.48f) * Math.Sign(a1 - a0);
            rb = Math.Min(rb, Math.Abs(b1 - b0) * 0.48f) * Math.Sign(b1 - b0);
            var path = new VPath().MoveTo(map(a0 + ra, b0));
            void Side(float a, float b, float a2, float b2)
            {
                for (int i = 1; i <= n; i++)
                {
                    float k = i / (float)n;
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

        private static VPath Curve(Func<float, VPoint> map, float from, float to, int n = 12)
        {
            var path = new VPath().MoveTo(map(from));
            for (int i = 1; i <= n; i++)
            {
                path.LineTo(map(from + ((to - from) * i / n)));
            }

            return path;
        }

        // ------------------------------------------------------------------------------------------------ the patch

        /// <summary>The flagstones round the well in a mossy bed: they fill the whole patch, so its cells read as taken.</summary>
        private static void Pad(IVectorCanvas cv, Geo g, WellFrame f, float open)
        {
            if (open >= 1f)
            {
                return;
            }

            Box a = g.A;
            float u = g.U;
            VPath bed = BedPath(g);
            cv.SaveLayer(1f - open);
            cv.Save();
            cv.Translate(u * 0.06f, u * 0.2f);
            cv.DrawPath(bed, Fill(K(Ground, 0.34f)).Blurred(VBlur.Normal, u * 0.2f));
            cv.Restore();
            cv.DrawPath(bed, VPaint.Gradient(VGradient.RadialOf(new VPoint(a.Left + (a.Width * 0.3f), a.Top + (a.Height * 0.2f)), a.Width * 0.95f, new[] { Moss.Mid, Mix(Moss.Mid, Moss.Deep, 0.6f), Moss.Deep }, new[] { 0f, 0.5f, 1f })));
            cv.DrawPath(bed, Stroke(K(Moss.Line, 0.75f), u * 0.09f));
            foreach ((VPath path, VPoint mid, float r, int id) in PadStones(g))
            {
                Pal s = Flags[(int)(Hash(id, 5) * Flags.Length) % Flags.Length];
                cv.Save();
                cv.Translate(u * 0.03f, u * 0.14f);
                cv.DrawPath(path, Fill(K(Mix(s.Line, Moss.Line, 0.35f), 0.85f)));
                cv.Restore();
                cv.DrawPath(path, VPaint.Gradient(VGradient.Linear(new VPoint(mid.X - (r * 0.7f), mid.Y - r), new VPoint(mid.X + (r * 0.5f), mid.Y + r), new[] { s.Light, s.Mid, Mix(s.Mid, s.Deep, 0.55f) }, new[] { 0f, 0.5f, 1f })));
                cv.DrawPath(path, Stroke(K(s.Line, 0.85f), u * 0.055f));
                cv.Save();
                cv.ClipPath(path);
                cv.Translate(u * 0.09f, u * 0.1f);
                cv.DrawPath(path, Stroke(K(Rgba.White, 0.75f), u * 0.07f));
                cv.Restore();
                if (Hash(id, 9) > 0.55f)
                {
                    cv.DrawOvalAt(mid.X + (r * 0.25f), mid.Y + (r * 0.2f), u * 0.09f, u * 0.055f, Fill(K(s.Deep, 0.6f)));
                    cv.DrawOvalAt(mid.X + (r * 0.02f), mid.Y + (r * 0.36f), u * 0.05f, u * 0.035f, Fill(K(s.Deep, 0.5f)));
                }
            }

            // The well's shade on the ground.
            float footRx = g.Rx * 1.12f, footRy = g.Ry * 1.1f;
            cv.Save();
            cv.ClipPath(bed);
            cv.DrawOvalAt(g.Cx + (u * 0.35f), g.FootY + (u * 0.22f), footRx * 1.03f, footRy * 1.06f, Fill(K(new Rgba(58, 48, 78), 0.42f)).Blurred(VBlur.Normal, u * 0.28f));
            cv.Restore();

            // Tufts and blossoms along the edge.
            float sway = (float)Math.Sin(f.Time * 1.5f) * 3f;
            Tuft(cv, a.Left + (u * 0.55f), a.Bottom - (u * 0.35f), u * 0.95f, -10f + sway, 1);
            Tuft(cv, a.Right - (u * 0.5f), a.Bottom - (u * 0.55f), u * 0.85f, 12f + sway, 2);
            Tuft(cv, a.Right - (u * 0.55f), a.Top + (u * (g.Roof ? 5.3f : 1.1f)), u * 0.7f, 8f - sway, 3);
            Tuft(cv, a.Left + (u * 0.45f), a.Top + (u * (g.Roof ? 5.0f : 1.0f)), u * 0.7f, -8f - sway, 4);
            Blossom(cv, a.Left + (u * 0.95f), a.Bottom - (u * 1.5f), u * 0.5f, 10f + (sway * 2f), Blush, u);
            Blossom(cv, a.Left + (u * 1.6f), a.Bottom - (u * 0.62f), u * 0.4f, 40f - (sway * 2f), Blue, u);
            Blossom(cv, a.Right - (u * 0.9f), a.Bottom - (u * 1.75f), u * 0.44f, 25f + (sway * 2f), Blue, u);
            Blossom(cv, a.Right - (u * 1.45f), a.Bottom - (u * 0.6f), u * 0.36f, 5f - (sway * 2f), Blush, u);

            cv.Restore();
        }

        private static VPath BedPath(Geo g)
        {
            Box a = g.A;
            float u = g.U;
            VPath path = new VPath().AddRoundRect(new Box(a.Left, a.Top, a.Right, a.Bottom), u * 0.9f, u * 0.9f);
            float per = 2f * (a.Width + a.Height);
            int n = (int)Math.Round(per / (u * 1.5f));
            for (int i = 0; i < n; i++)
            {
                float d = (i + (0.45f * Hash(i, 21))) * per / n;
                float r = u * (0.72f + (0.42f * Hash(i, 23)));
                float x, y;
                if (d < a.Width)
                {
                    (x, y) = (a.Left + d, a.Top);
                }
                else if (d < a.Width + a.Height)
                {
                    (x, y) = (a.Right, a.Top + d - a.Width);
                }
                else if (d < (2f * a.Width) + a.Height)
                {
                    (x, y) = (a.Right - (d - a.Width - a.Height), a.Bottom);
                }
                else
                {
                    (x, y) = (a.Left, a.Bottom - (d - (2f * a.Width) - a.Height));
                }

                float inset = r - (u * (0.12f + (0.2f * Hash(i, 25))));
                x = Math.Max(a.Left + inset, Math.Min(a.Right - inset, x));
                y = Math.Max(a.Top + inset, Math.Min(a.Bottom - inset, y));
                path = VPath.Union(path, new VPath().AddCircle(x, y, r));
            }

            return path;
        }

        /// <summary>The flagstones: a jittered grid's nearest-point cells, drawn in and rounded.</summary>
        private static List<(VPath Path, VPoint Mid, float R, int Id)> PadStones(Geo g)
        {
            Box a = g.A;
            float u = g.U;
            int nx = Math.Max(3, (int)Math.Round(a.Width / (u * 2.35f))), ny = Math.Max(3, (int)Math.Round(a.Height / (u * 2.2f)));
            var seeds = new List<VPoint>();
            for (int y = 0; y < ny; y++)
            {
                for (int x = 0; x < nx; x++)
                {
                    int id = (y * nx) + x;
                    float sx = (x + 0.5f + ((Hash(id, 31) - 0.5f) * 0.5f) + ((y % 2) * 0.22f) - 0.11f) / nx;
                    float sy = (y + 0.5f + ((Hash(id, 33) - 0.5f) * 0.46f)) / ny;
                    seeds.Add(new VPoint(a.Left + (sx * a.Width), a.Top + (sy * a.Height)));
                }
            }

            var list = new List<(VPath, VPoint, float, int)>();
            float inset = u * 0.12f;
            for (int i = 0; i < seeds.Count; i++)
            {
                var poly = new List<VPoint> { new VPoint(a.Left + (u * 0.22f), a.Top + (u * 0.22f)), new VPoint(a.Right - (u * 0.22f), a.Top + (u * 0.22f)), new VPoint(a.Right - (u * 0.22f), a.Bottom - (u * 0.3f)), new VPoint(a.Left + (u * 0.22f), a.Bottom - (u * 0.3f)) };
                for (int j = 0; j < seeds.Count && poly.Count > 2; j++)
                {
                    if (j == i)
                    {
                        continue;
                    }

                    VPoint n = Norm(seeds[j].X - seeds[i].X, seeds[j].Y - seeds[i].Y);
                    float d = (((seeds[j].X + seeds[i].X) * 0.5f) * n.X) + (((seeds[j].Y + seeds[i].Y) * 0.5f) * n.Y) - inset;
                    poly = Cut(poly, n, d);
                }

                if (poly.Count < 3)
                {
                    continue;
                }

                float mx = 0f, my = 0f;
                foreach (VPoint p in poly)
                {
                    mx += p.X / poly.Count;
                    my += p.Y / poly.Count;
                }

                list.Add((Rounded(poly, 0.30f), new VPoint(mx, my), u * 1.1f, i));
            }

            return list;
        }

        private static List<VPoint> Cut(List<VPoint> poly, VPoint n, float d)
        {
            var o = new List<VPoint>();
            for (int i = 0; i < poly.Count; i++)
            {
                VPoint p = poly[i], q = poly[(i + 1) % poly.Count];
                float a = (p.X * n.X) + (p.Y * n.Y) - d, b = (q.X * n.X) + (q.Y * n.Y) - d;
                if (a <= 0f)
                {
                    o.Add(p);
                }

                if ((a < 0f && b > 0f) || (a > 0f && b < 0f))
                {
                    float k = a / (a - b);
                    o.Add(new VPoint(p.X + ((q.X - p.X) * k), p.Y + ((q.Y - p.Y) * k)));
                }
            }

            return o;
        }

        private static VPath Rounded(List<VPoint> poly, float share)
        {
            var path = new VPath();
            for (int i = 0; i < poly.Count; i++)
            {
                VPoint p = poly[(i + poly.Count - 1) % poly.Count], c = poly[i], n = poly[(i + 1) % poly.Count];
                VPoint a = Mix(c, p, share), b = Mix(c, n, share);
                if (i == 0)
                {
                    path.MoveTo(a);
                }
                else
                {
                    path.LineTo(a);
                }

                path.QuadTo(c, b);
            }

            return path.Close();
        }

        // ------------------------------------------------------------------------------------------------ the well

        private static void Well(IVectorCanvas cv, Geo g, WellFrame f, Pal m)
        {
            if (!g.Roof)
            {
                float bx = g.A.Left + (g.U * 1.5f), by = g.A.Top + (g.U * 1.75f);
                cv.DrawOvalAt(bx + (g.U * 0.25f), by + (g.U * 0.85f), g.U * 0.95f, g.U * 0.4f, Fill(K(Night, 0.4f)).Blurred(VBlur.Normal, g.U * 0.14f));
                Tub(cv, bx, by, g.U * 1.9f, 0f, m, g.U);
            }

            Wall(cv, g, m);
            Mouth(cv, g, f, m);
            Cap(cv, g);

            Drops(cv, g, f, m);
            if (g.Roof)
            {
                Frame(cv, g, f, m);
                Roof(cv, g, m, f);
            }

            Brim(cv, g, f, m);
        }

        /// <summary>The round wall's front: two courses of plump stones; in look B the upper one is glazed in the well's colour.</summary>
        private static void Wall(IVectorCanvas cv, Geo g, Pal m)
        {
            float u = g.U;
            float rx = g.Rx * 0.955f, ry = g.Ry * 0.955f;
            VPoint At(float angle, float v) => Ring(g, rx * (1f + (0.055f * v)), ry * (1f + (0.055f * v)), angle, g.Lip * 0.5f + (v * (g.Wall + (g.Lip * 0.5f))));
            float pi = (float)Math.PI;
            VPath body = Tile(At, -0.02f, pi + 0.02f, -0.6f, 1.02f, 0.01f, 0.12f);
            cv.DrawPath(body, VPaint.Gradient(VGradient.Linear(new VPoint(g.Cx - rx, g.Cy), new VPoint(g.Cx + rx, g.Cy), new[] { new Rgba(104, 104, 156), new Rgba(84, 82, 134), new Rgba(58, 54, 104) })));
            cv.DrawPath(body, Stroke(new Rgba(62, 58, 108), u * 0.12f));
            int courses = 2;
            for (int row = 0; row < courses; row++)
            {
                int n = (g.Roof ? 6 : 7) + (row % 2);
                float Edge(int i)
                {
                    // Half by the angle, half by what is seen of it: the side stones stay wide enough.
                    float k = i / (float)n;
                    return 0.05f + ((pi - 0.10f) * ((0.45f * k) + (0.55f * (float)(Math.Acos(1.0 - (2.0 * k)) / Math.PI))));
                }

                for (int i = 0; i < n; i++)
                {
                    float a0 = Edge(i), a1 = Edge(i + 1);

                    float gap = 0.055f;
                    float ga = gap * u * 1.1f / Math.Max(u, rx * Math.Max(0.35f, (float)Math.Sin((a0 + a1) * 0.5f)));
                    float v0 = (row / (float)courses) + 0.05f, v1 = ((row + 1) / (float)courses) - 0.035f;
                    int id = (row * 31) + i + 7;
                    float mid = (a0 + a1) * 0.5f;

                    // Lit from the upper left: the angle runs from the right side (0) over the front to the left (π).
                    float lit = Clamp01(0.5f + (0.55f * -(float)Math.Cos(mid)));
                    bool glazed = !g.Roof && row == 0;
                    Pal s = glazed ? m : Stones[(int)(Hash(id, 3) * Stones.Length) % Stones.Length];
                    s = Shade(s, lit);
                    VPath path = Tile(At, a1 - ga, a0 + ga, v0, v1, 0.09f, 0.2f);
                    VPoint t = At(mid, v0), b = At(mid, v1);
                    cv.DrawPath(path, VPaint.Gradient(VGradient.Linear(t, b, new[] { s.Light, s.Mid, s.Deep }, new[] { 0f, 0.42f, 1f })));
                    cv.DrawPath(path, Stroke(K(s.Line, 0.95f), u * 0.075f));

                    // The gloss along its upper edge.
                    VPath gloss = Curve(x => At(x, v0 + 0.11f), a1 - ga - 0.08f, a0 + ga + ((a1 - a0) * 0.35f), 6);
                    cv.DrawPath(gloss, Stroke(K(Rgba.White, (glazed ? 0.8f : 0.7f) * (0.35f + (0.65f * lit))), u * 0.09f));
                    if (!glazed && Hash(id, 13) > 0.6f)
                    {
                        VPoint pit = At(mid - 0.05f, (v0 * 0.35f) + (v1 * 0.65f));
                        cv.DrawOvalAt(pit.X, pit.Y, u * 0.08f, u * 0.05f, Fill(K(s.Line, 0.35f)));
                    }
                }
            }

            // Moss climbing at the foot.
            MossPatch(cv, At(pi * 0.86f, 0.98f), u * 0.42f, u, 1);
            MossPatch(cv, At(pi * 0.77f, 1.0f), u * 0.3f, u, 2);
            MossPatch(cv, At(pi * 0.13f, 0.98f), u * 0.36f, u, 3);
        }

        /// <summary>The inside: the far wall going down into the dark, and the water in the well's colour.</summary>
        private static void Mouth(IVectorCanvas cv, Geo g, WellFrame f, Pal m)
        {
            float u = g.U;
            float ix = g.Ix * 1.03f, iy = g.Iy * 1.03f;
            VPath hole = new VPath().AddOval(g.Cx - ix, g.Cy - iy, g.Cx + ix, g.Cy + iy);
            cv.Save();
            cv.ClipPath(hole);
            cv.DrawPath(hole, VPaint.Gradient(VGradient.Linear(new VPoint(g.Cx, g.Cy - iy), new VPoint(g.Cx, g.Cy + iy), new[] { new Rgba(104, 100, 160), new Rgba(58, 50, 112), new Rgba(34, 26, 74) }, new[] { 0f, 0.55f, 1f })));
            float pi = (float)Math.PI;
            float courseH = g.Iy * 0.44f;
            VPoint In(float angle, float v) => Ring(g, ix, iy, angle, v * courseH);
            for (int row = 0; row < 4; row++)
            {
                int n = 8;
                float step = pi / n;
                for (int i = -1; i <= n; i++)
                {
                    float a0 = pi + ((i + (row % 2 == 0 ? 0f : 0.5f)) * step), a1 = a0 + step;
                    float mid = (a0 + a1) * 0.5f;
                    float dark = Clamp01((row + 0.4f) / 4.2f);
                    float lit = Clamp01(0.45f + (0.5f * (float)Math.Cos(mid)));
                    Rgba baseTone = Mix(new Rgba(166, 170, 220), new Rgba(108, 104, 170), 1f - lit);
                    Rgba c = Mix(baseTone, new Rgba(40, 32, 88), dark);
                    VPath path = Tile(In, a0 + 0.02f, a1 - 0.02f, row + 0.06f, row + 0.95f, 0.05f, 0.2f);
                    cv.DrawPath(path, Fill(c));
                    cv.DrawPath(path, Stroke(K(Night, 0.55f), u * 0.05f));
                    cv.DrawPath(Curve(x => In(x, row + 0.2f), a0 + 0.07f, a1 - 0.07f, 4), Stroke(K(Rgba.White, 0.28f * (1f - dark)), u * 0.05f));
                }
            }

            Water(cv, g, f, m, ix, iy);

            // The cap's shade falling into the mouth from the upper left.
            VPath cover = new VPath().AddOval(g.Cx - ix, g.Cy - iy, g.Cx + ix, g.Cy + iy);
            cv.DrawPath(cover, Stroke(K(Night, 0.55f), u * 0.55f).Blurred(VBlur.Normal, u * 0.2f));
            cv.Restore();
        }

        private static void Water(IVectorCanvas cv, Geo g, WellFrame f, Pal m, float ix, float iy)
        {
            float u = g.U, t = f.Time;
            float bob = (float)Math.Sin(t * 1.9f) * u * 0.035f;
            float cy = g.Cy + Depth(g, f.Fill) + bob;
            float rx = ix * 0.985f, ry = iy * 0.985f;
            VPath face = new VPath().AddOval(g.Cx - rx, cy - ry, g.Cx + rx, cy + ry);
            cv.DrawPath(face, Fill(K(Night, 0.5f)).Blurred(VBlur.Normal, u * 0.2f));
            cv.DrawPath(face, VPaint.Gradient(VGradient.Linear(new VPoint(g.Cx - (rx * 0.15f), cy - ry), new VPoint(g.Cx + (rx * 0.15f), cy + ry), new[] { Mix(m.Mid, m.Deep, 0.75f), m.Mid, Mix(m.Mid, m.Light, 0.55f) }, new[] { 0f, 0.5f, 1f })));
            cv.Save();
            cv.ClipPath(face);

            // A glow from the depth, and slow bands of light.
            cv.DrawOvalAt(g.Cx + (rx * 0.18f), cy + (ry * 0.35f), rx * 0.62f, ry * 0.5f, Fill(K(m.Light, 0.55f)).Blurred(VBlur.Normal, u * 0.4f));
            for (int i = 0; i < 4; i++)
            {
                float yy = cy + (ry * (-0.55f + (i * 0.36f)));
                float half = rx * (float)Math.Sqrt(Math.Max(0.05f, 1f - Math.Pow((yy - cy) / ry, 2))) * (0.42f + (0.16f * Hash(i, 41)));
                float x0 = g.Cx + (((Hash(i, 43) - 0.5f) * 0.6f) * rx) + ((float)Math.Sin((t * 0.8f) + (i * 1.9f)) * u * 0.18f);
                float ph = (t * 1.6f) + (i * 2.1f);
                VPath wave = Curve(k => new VPoint(x0 + (k * half), yy + ((float)Math.Sin((k * 5f) + ph) * u * 0.07f)), -1f, 1f, 14);
                cv.DrawPath(wave, Stroke(K(Mix(m.Light, Rgba.White, 0.35f), 0.5f), u * (0.12f - (0.012f * i))));
            }

            // The rings of the last deliveries.
            foreach (float age in f.Splashes)
            {
                float k = Clamp01(age / 0.75f);
                for (int r = 0; r < 2; r++)
                {
                    float kk = Clamp01(k - (r * 0.16f));
                    if (kk <= 0f)
                    {
                        continue;
                    }

                    float e = EaseOut(kk);
                    cv.DrawOval(g.Cx - (rx * 0.92f * e), cy - (ry * 0.92f * e), g.Cx + (rx * 0.92f * e), cy + (ry * 0.92f * e), Stroke(K(Mix(m.Light, Rgba.White, 0.6f), 0.95f * (1f - kk)), u * 0.13f * (1f - (0.5f * kk))));
                }
            }

            cv.Restore();

            // Its edge against the wall: a light meniscus, and the gloss of the sky at the upper left.
            cv.DrawPath(face, Stroke(K(Mix(m.Light, Rgba.White, 0.4f), 0.9f), u * 0.1f));
            float pi = (float)Math.PI;
            cv.DrawPath(Curve(x => new VPoint(g.Cx + (rx * 0.8f * (float)Math.Cos(x)), cy + (ry * 0.76f * (float)Math.Sin(x))), pi * 1.08f, pi * 1.38f, 8), Stroke(K(Rgba.White, 0.9f), u * 0.2f));
            cv.DrawPath(Curve(x => new VPoint(g.Cx + (rx * 0.8f * (float)Math.Cos(x)), cy + (ry * 0.76f * (float)Math.Sin(x))), pi * 1.44f, pi * 1.48f, 3), Stroke(K(Rgba.White, 0.9f), u * 0.2f));

            if (!g.Roof)
            {
                Lily(cv, g.Cx + (rx * 0.50f), cy - (ry * 0.34f) + (bob * 0.6f), u * 1.25f, (float)Math.Sin(t * 0.7f) * 5f, u);
            }

            // The crown thrown up by a delivery that has just landed.
            foreach (float age in f.Splashes)
            {
                Crown(cv, g.Cx, cy, u, m, age / 0.42f, 1f);
            }
        }

        private static void Crown(IVectorCanvas cv, float x, float y, float u, Pal m, float k, float size)
        {
            if (k <= 0f || k >= 1f)
            {
                return;
            }

            for (int i = 0; i < 7; i++)
            {
                float side = (i - 3) / 3f;
                float h = u * size * (1.5f - (0.75f * Math.Abs(side))) * (0.8f + (0.4f * Hash(i, 51)));
                float px = x + (side * u * size * (0.75f + (0.75f * k)));
                float py = y - (h * 4f * k * (1f - k));
                Bead(cv, px, py, u * size * 0.2f * (1f - (0.55f * k)), m, 1f - (k * k * k));
            }
        }

        /// <summary>The cap: a ring of big rounded stones with their front edge.</summary>
        private static void Cap(IVectorCanvas cv, Geo g)
        {
            float u = g.U;
            float pi = (float)Math.PI;
            int n = g.Roof ? 13 : 16;
            float step = 2f * pi / n;
            VPoint Edge(float angle, float v) => Ring(g, g.Rx, g.Ry, angle, v * g.Lip);
            VPoint Top(float angle, float v) => Ring(g, g.Ix + ((g.Rx - g.Ix) * v), g.Iy + ((g.Ry - g.Iy) * v), angle, 0f);

            // The mortar under them.
            cv.DrawPath(RingPath(g, g.Rx, g.Ry, g.Ix * 0.98f, g.Iy * 0.98f), Fill(new Rgba(78, 76, 128)));
            for (int i = 0; i < n; i++)
            {
                float a0 = (i * step) + 0.12f, a1 = a0 + step, mid = (a0 + a1) * 0.5f;
                float gap = 0.028f;
                float lit = Clamp01(0.62f + (0.42f * ((-(float)Math.Cos(mid) * 0.75f) - ((float)Math.Sin(mid) * 0.35f))));
                Pal s = Shade(Stones[(int)(Hash(i, 61) * Stones.Length) % Stones.Length], lit);
                if (Math.Sin(mid) > -0.12f)
                {
                    VPath edge = Tile(Edge, a0 + gap, a1 - gap, -0.7f, 1.0f, 0.06f, 0.4f);
                    cv.DrawPath(edge, VPaint.Gradient(VGradient.Linear(Edge(mid, -0.2f), Edge(mid, 1f), new[] { Mix(s.Mid, s.Deep, 0.35f), Mix(s.Deep, s.Line, 0.25f) })));
                    cv.DrawPath(edge, Stroke(K(s.Line, 0.95f), u * 0.075f));
                }
            }

            for (int k = 0; k < n; k++)
            {
                // The far stones first.
                int i = k;
                float a0 = (i * step) + 0.12f, a1 = a0 + step, mid = (a0 + a1) * 0.5f;
                float gap = 0.028f;
                float lit = Clamp01(0.72f + (0.34f * ((-(float)Math.Cos(mid) * 0.75f) - ((float)Math.Sin(mid) * 0.35f))));
                Pal s = Shade(Stones[(int)(Hash(i, 61) * Stones.Length) % Stones.Length], lit);
                VPath path = Tile(Top, a0 + gap, a1 - gap, 0.03f, 1.0f, 0.07f, 0.22f);
                VPoint c = Top(mid, 0.5f);
                float r = (g.Rx - g.Ix) * 0.8f;
                cv.DrawPath(path, VPaint.Gradient(VGradient.Linear(new VPoint(c.X - (r * 0.6f), c.Y - (r * 0.75f)), new VPoint(c.X + (r * 0.6f), c.Y + (r * 0.8f)), new[] { Mix(s.Light, Rgba.White, 0.5f), s.Light, s.Mid }, new[] { 0f, 0.4f, 1f })));
                cv.DrawPath(path, Stroke(K(s.Line, 0.95f), u * 0.075f));
                cv.Save();
                cv.ClipPath(path);
                cv.Translate(u * 0.1f, u * 0.1f);
                cv.DrawPath(path, Stroke(K(Rgba.White, 0.85f), u * 0.09f));
                cv.Restore();
            }

            MossPatch(cv, Top(pi * 0.93f, 0.85f), u * 0.42f, u, 11);
            MossPatch(cv, Top(pi * 1.02f, 0.95f), u * 0.3f, u, 12);
            MossPatch(cv, Top(pi * 0.20f, 0.9f), u * 0.34f, u, 13);
        }

        private static VPath RingPath(Geo g, float ox, float oy, float ix, float iy)
        {
            // Two contours, the inner one the other way round, so the non-zero rule leaves the hole.
            const int N = 48;
            var path = new VPath();
            for (int i = 0; i < N; i++)
            {
                VPoint p = Ring(g, ox, oy, i * 2f * (float)Math.PI / N, 0f);
                path = i == 0 ? path.MoveTo(p) : path.LineTo(p);
            }

            path.Close();
            for (int i = 0; i < N; i++)
            {
                VPoint p = Ring(g, ix, iy, -i * 2f * (float)Math.PI / N, 0f);
                path = i == 0 ? path.MoveTo(p) : path.LineTo(p);
            }

            return path.Close();
        }

        /// <summary>The drops in the air: thrown from a courier's hands at the edge, over the cap, into the water.</summary>
        private static void Drops(IVectorCanvas cv, Geo g, WellFrame f, Pal m)
        {
            float u = g.U;
            float ty = g.Cy + Math.Min(Depth(g, f.Fill), g.Iy * 0.55f);
            foreach (WellDrop d in f.Drops)
            {
                float k = Clamp01(d.K);
                VPoint Way(float x)
                {
                    float e = x;
                    float lift = (float)Math.Sin(x * Math.PI) * u * 2.3f;
                    return new VPoint(d.X + ((g.Cx - d.X) * e), d.Y + ((ty - d.Y) * e) - lift);
                }

                for (int i = 3; i >= 1; i--)
                {
                    float kk = k - (i * 0.075f);
                    if (kk > 0f)
                    {
                        VPoint t = Way(kk);
                        cv.DrawCircle(t.X, t.Y, u * 0.24f * (1f - (i * 0.2f)), Fill(K(m.Light, 0.75f - (i * 0.16f))));
                    }
                }

                VPoint p = Way(k), ahead = Way(Math.Min(1f, k + 0.03f));
                float ang = (float)(Math.Atan2(ahead.Y - p.Y, ahead.X - p.X) * 180.0 / Math.PI);
                Teardrop(cv, p.X, p.Y, u * 0.44f * (0.7f + (0.3f * (float)Math.Sin(Math.Min(1f, k * 1.4f) * Math.PI * 0.5f))), ang + 90f + 180f, m, u, 1f);
            }
        }

        /// <summary>The finish's overflow: one sheet of water over the front of the cap, running down the wall in round fingers.</summary>
        private static void Brim(IVectorCanvas cv, Geo g, WellFrame f, Pal m)
        {
            float run = f.Q < 0f ? 0f : EaseInOut((f.Q - 0.05f) / 0.24f);
            if (run <= 0f)
            {
                return;
            }

            const int N = 180;
            float pi = (float)Math.PI, cap = 0.34f;
            float from = pi * 0.985f, to = pi * 0.015f;
            VPoint At(float angle, float e)
            {
                if (e <= cap)
                {
                    float k = Math.Max(0f, e / cap);
                    return Ring(g, g.Ix + ((g.Rx - g.Ix) * k), g.Iy + ((g.Ry - g.Iy) * k), angle, 0f);
                }

                float d = (e - cap) / (1f - cap);
                return Ring(g, g.Rx * (1f + (0.012f * d)), g.Ry * (1f + (0.012f * d)), angle, d * (g.Lip + (g.Wall * 1.08f)));
            }

            // Round fingers of uneven length, like icing over a cake's edge.
            const int Fingers = 9;
            float End(float angle)
            {
                float at = Clamp01((from - angle) / (from - to)) * Fingers;
                int i = Math.Min(Fingers - 1, (int)at);
                float t = ((at - i) * 2f) - 1f;
                float length = (0.74f + (0.34f * Hash(i, 131))) * (0.86f + (0.14f * (float)Math.Sin(angle)));
                float round = 1f - (float)Math.Sqrt(Math.Max(0f, 1f - (t * t)));
                return Math.Max(0.02f, Math.Min(1.04f, (run * 1.42f * length) - (round * 0.17f * Smooth(run / 0.3f))));
            }

            var sheet = new VPath();
            for (int i = 0; i <= N; i++)
            {
                VPoint p = At(from + ((to - from) * i / N), -0.2f);
                VPoint q = Mix(p, new VPoint(g.Cx, g.Cy), 0.06f);
                sheet = i == 0 ? sheet.MoveTo(q) : sheet.LineTo(q);
            }

            for (int i = N; i >= 0; i--)
            {
                float a = from + ((to - from) * i / N);
                sheet.LineTo(At(a, End(a)));
            }

            sheet.Close();
            float top = g.Cy, bottom = g.FootY + g.Ry;
            cv.DrawPath(sheet, VPaint.Gradient(VGradient.Linear(new VPoint(g.Cx - (g.Rx * 0.3f), top), new VPoint(g.Cx + (g.Rx * 0.3f), bottom), new[] { Mix(m.Mid, m.Light, 0.45f), m.Mid, Mix(m.Mid, m.Deep, 0.4f) }, new[] { 0f, 0.45f, 1f })));
            var edge = new VPath();
            for (int i = 0; i <= N; i++)
            {
                float a = from + ((to - from) * i / N);
                VPoint p = At(a, End(a));
                edge = i == 0 ? edge.MoveTo(p) : edge.LineTo(p);
            }

            float merged = Smooth((f.Q - 0.28f) / 0.10f);
            cv.DrawPath(edge, Stroke(K(m.Line, 0.9f * (1f - merged)), g.U * 0.12f));

            // The light where it bends over the cap, and down each finger.
            float bend = Math.Min(run * 1.2f, cap * 0.96f);
            cv.DrawPath(Curve(x => At(x, bend), pi * 0.93f, pi * 0.52f, 16), Stroke(K(Rgba.White, 0.85f), g.U * 0.15f));
            cv.DrawPath(Curve(x => At(x, bend), pi * 0.46f, pi * 0.40f, 4), Stroke(K(Rgba.White, 0.85f), g.U * 0.15f));
            for (int i = 1; i < Fingers - 1; i++)
            {
                float a = from + ((to - from) * (i + 0.38f) / Fingers);
                float e = End(a) - 0.10f;
                if (e > cap + 0.16f)
                {
                    cv.DrawPath(Curve(x => At(a, x), cap + 0.12f, e, 6), Stroke(K(Mix(m.Light, Rgba.White, 0.4f), 0.75f * (1f - (0.7f * merged))), g.U * 0.13f));
                }
            }
        }

        // ------------------------------------------------------------------------------------------------ look A: the frame and the roof

        private static float EaveY(Geo g) => g.A.Top + (g.A.Height * 0.325f);

        private static void Frame(IVectorCanvas cv, Geo g, WellFrame f, Pal m)
        {
            float u = g.U;
            float half = (g.Rx + g.Ix) * 0.5f;
            float topY = EaveY(g) - (u * 0.6f);
            float baseY = g.Cy + (u * 0.2f);
            float drumY = EaveY(g) + (u * 0.75f);

            // The windlass between the posts, its rope and the bucket.
            float turn = (f.Time * 6f) + (f.Fill * 1400f);
            Beam(cv, g.Cx - half, drumY, g.Cx + half, drumY, u * 0.42f, Wood, u);
            float rw = u * 1.5f;
            for (int i = 0; i < 6; i++)
            {
                float x = g.Cx - (rw * 0.5f) + ((i + 0.5f) * rw / 6f);
                cv.DrawLine(x + (u * 0.05f), drumY - (u * 0.27f), x - (u * 0.05f), drumY + (u * 0.27f), Stroke(Rope.Line, u * 0.32f));
            }

            for (int i = 0; i < 6; i++)
            {
                float x = g.Cx - (rw * 0.5f) + ((i + 0.5f) * rw / 6f);
                cv.DrawLine(x + (u * 0.05f), drumY - (u * 0.26f), x - (u * 0.05f), drumY + (u * 0.26f), Stroke(Mix(Rope.Mid, Rope.Light, 0.6f - (0.1f * i)), u * 0.2f));
            }

            float swing = ((float)Math.Sin(f.Time * 1.7f) * 3.5f) + (Bell(f.SinceCount, 0f, 0.1f, 0.5f) * 5f);
            float lift = f.Q < 0f ? 0f : Smooth(f.Q / 0.12f) * u * 0.7f;
            float len = Math.Max(u * 0.5f, (u * 1.05f) - lift);
            cv.Save();
            cv.Rotate(swing, g.Cx, drumY);
            RopeLine(cv, g.Cx, drumY + (u * 0.2f), g.Cx, drumY + len, u * 0.15f);
            Tub(cv, g.Cx, drumY + len + (u * 0.95f), u * 1.55f, 0f, m, u);
            cv.Restore();

            // The posts on the cap, left and right.
            foreach (float side in new[] { -1f, 1f })
            {
                float x = g.Cx + (side * half);
                cv.DrawOvalAt(x + (u * 0.2f), baseY + (u * 0.05f), u * 0.62f, u * 0.28f, Fill(K(Night, 0.35f)).Blurred(VBlur.Normal, u * 0.1f));
                Post(cv, x, topY, baseY, u * 0.66f, side, u);
            }

            // The crank on the right post turns with every delivery.
            float cx = g.Cx + half + (u * 0.42f);
            double rad = turn * Math.PI / 180.0;
            float ex = cx + (u * 0.18f), ey = drumY + ((float)Math.Sin(rad) * u * 0.62f);
            cv.DrawLine(cx - (u * 0.2f), drumY, ex, drumY, Stroke(Wood.Line, u * 0.36f));
            cv.DrawLine(ex, drumY, ex, ey, Stroke(new Rgba(74, 70, 112), u * 0.32f));
            cv.DrawLine(ex, drumY, ex, ey, Stroke(new Rgba(170, 176, 214), u * 0.18f));
            cv.DrawLine(ex, ey, ex + (u * 0.55f), ey, Stroke(Wood.Line, u * 0.42f));
            cv.DrawLine(ex + (u * 0.04f), ey, ex + (u * 0.52f), ey, Stroke(Wood.Mid, u * 0.28f));
            cv.DrawLine(ex + (u * 0.06f), ey - (u * 0.06f), ex + (u * 0.46f), ey - (u * 0.06f), Stroke(Wood.Light, u * 0.09f));
        }

        private static void Post(IVectorCanvas cv, float x, float top, float bottom, float w, float side, float u)
        {
            var box = new Box(x - (w * 0.5f), top, x + (w * 0.5f), bottom);
            VPath path = new VPath().MoveTo(box.Left, box.Top).LineTo(box.Right, box.Top).LineTo(box.Right + (w * 0.05f), box.Bottom - (u * 0.05f)).QuadTo(x, box.Bottom + (u * 0.2f), box.Left - (w * 0.05f), box.Bottom - (u * 0.05f)).Close();
            cv.DrawPath(path, VPaint.Gradient(VGradient.Linear(new VPoint(box.Left, 0f), new VPoint(box.Right, 0f), new[] { Wood.Light, Wood.Mid, Wood.Deep }, new[] { 0f, 0.45f, 1f })));
            cv.DrawPath(path, Stroke(Wood.Line, u * 0.09f));
            for (int i = 0; i < 2; i++)
            {
                float gx = x + (w * (-0.12f + (0.28f * i)));
                cv.DrawPath(new VPath().MoveTo(gx, top + (u * (0.9f + (0.3f * i)))).QuadTo(gx + (u * 0.06f * side), (top + bottom) * 0.5f, gx, bottom - (u * (0.5f + (0.3f * i)))), Stroke(K(Wood.Line, 0.4f), u * 0.05f));
            }

            cv.DrawLine(box.Left + (w * 0.2f), top + (u * 0.7f), box.Left + (w * 0.2f), bottom - (u * 0.35f), Stroke(K(Rgba.White, 0.5f), u * 0.07f));

            // A brass band at its foot.
            VPath band = new VPath().AddRoundRect(box.Left - (u * 0.08f), bottom - (u * 0.42f), box.Right + (u * 0.08f), bottom - (u * 0.12f), u * 0.1f, u * 0.1f);
            cv.DrawPath(band, VPaint.Gradient(VGradient.Linear(new VPoint(box.Left, 0f), new VPoint(box.Right, 0f), new[] { new Rgba(255, 244, 178), Gold, new Rgba(206, 132, 34) })));
            cv.DrawPath(band, Stroke(new Rgba(138, 80, 26), u * 0.065f));
        }

        private static void Beam(IVectorCanvas cv, float x0, float y0, float x1, float y1, float w, Pal pal, float u)
        {
            cv.DrawLine(x0, y0, x1, y1, Stroke(pal.Line, w + (u * 0.14f)));
            cv.DrawLine(x0, y0, x1, y1, Stroke(pal.Mid, w));
            cv.DrawLine(x0, y0 + (w * 0.26f), x1, y1 + (w * 0.26f), Stroke(K(pal.Deep, 0.9f), w * 0.36f));
            cv.DrawLine(x0, y0 - (w * 0.24f), x1, y1 - (w * 0.24f), Stroke(K(pal.Light, 0.95f), w * 0.2f));
        }

        private static void RopeLine(IVectorCanvas cv, float x0, float y0, float x1, float y1, float w)
        {
            cv.DrawLine(x0, y0, x1, y1, Stroke(Rope.Line, w * 1.7f));
            cv.DrawLine(x0, y0, x1, y1, Stroke(Rope.Mid, w));
            float len = (float)Math.Sqrt(((x1 - x0) * (x1 - x0)) + ((y1 - y0) * (y1 - y0)));
            int n = Math.Max(1, (int)(len / (w * 1.5f)));
            for (int i = 0; i < n; i++)
            {
                float k = (i + 0.5f) / n;
                float x = x0 + ((x1 - x0) * k), y = y0 + ((y1 - y0) * k);
                cv.DrawLine(x - (w * 0.35f), y + (w * 0.3f), x + (w * 0.35f), y - (w * 0.3f), Stroke(K(Rope.Light, 0.9f), w * 0.36f));
            }
        }

        /// <summary>A little wooden bucket with two hoops and a handle, full of the well's colour; (x, y) its middle.</summary>
        private static void Tub(IVectorCanvas cv, float x, float y, float w, float tilt, Pal m, float u)
        {
            float h = w * 0.8f, ry = w * 0.17f, top = y - (h * 0.5f), bottom = y + (h * 0.5f), hb = w * 0.38f, ht = w * 0.5f;
            cv.Save();
            cv.Rotate(tilt, x, y);

            // The handle behind.
            cv.DrawPath(new VPath().MoveTo(x - (ht * 0.95f), top).CubicTo(x - (ht * 0.9f), top - (h * 0.62f), x + (ht * 0.9f), top - (h * 0.62f), x + (ht * 0.95f), top), Stroke(new Rgba(74, 70, 112), u * 0.17f));
            cv.DrawPath(new VPath().MoveTo(x - (ht * 0.95f), top).CubicTo(x - (ht * 0.9f), top - (h * 0.62f), x + (ht * 0.9f), top - (h * 0.62f), x + (ht * 0.95f), top), Stroke(new Rgba(186, 192, 226), u * 0.08f));
            VPath body = new VPath().MoveTo(x - ht, top).LineTo(x - hb, bottom).QuadTo(x, bottom + (ry * 1.5f), x + hb, bottom).LineTo(x + ht, top).Close();
            cv.DrawPath(body, VPaint.Gradient(VGradient.Linear(new VPoint(x - ht, 0f), new VPoint(x + ht, 0f), new[] { Wood.Light, Wood.Mid, Wood.Deep }, new[] { 0f, 0.4f, 1f })));
            cv.Save();
            cv.ClipPath(body);
            for (int i = 1; i < 5; i++)
            {
                float k = (i / 5f * 2f) - 1f;
                cv.DrawLine(x + (k * ht), top, x + (k * hb), bottom + ry, Stroke(K(Wood.Line, 0.5f), u * 0.05f));
            }

            for (int i = 0; i < 2; i++)
            {
                float yy = top + (h * (0.34f + (0.42f * i)));
                float half = ht + ((hb - ht) * (0.34f + (0.42f * i)));
                VPath hoop = new VPath().MoveTo(x - (half * 1.05f), yy).QuadTo(x, yy + (ry * 1.7f), x + (half * 1.05f), yy);
                cv.DrawPath(hoop, Stroke(new Rgba(82, 78, 124), u * 0.2f));
                cv.DrawPath(hoop, Stroke(new Rgba(176, 184, 222), u * 0.11f));
            }

            cv.Restore();
            cv.DrawPath(body, Stroke(Wood.Line, u * 0.085f));
            cv.DrawOvalAt(x, top, ht, ry, Fill(Wood.Deep));
            cv.DrawOvalAt(x, top + (ry * 0.12f), ht * 0.84f, ry * 0.74f, VPaint.Gradient(VGradient.Linear(new VPoint(x, top - ry), new VPoint(x, top + ry), new[] { m.Mid, m.Light })));
            cv.DrawOvalAt(x, top, ht, ry, Stroke(Wood.Line, u * 0.085f));
            cv.DrawOvalAt(x - (ht * 0.35f), top, ht * 0.2f, ry * 0.2f, Fill(K(Rgba.White, 0.9f)));
            cv.Restore();
        }

        /// <summary>The little roof: rows of round shingles in the well's colour, turned up at the ends, a drop on its ridge.</summary>
        private static void Roof(IVectorCanvas cv, Geo g, Pal m, WellFrame f)
        {
            float u = g.U;
            Box a = g.A;
            float y0 = a.Top + (a.Height * 0.095f), y1 = EaveY(g);
            float wr = a.Width * 0.285f, we = Math.Min(a.Width * 0.485f, g.Rx * 1.27f);
            wr = Math.Min(wr, we * 0.62f);
            float flare = u * 0.55f, sag = u * 0.32f;
            VPoint At(float s, float t)
            {
                float half = wr + ((we - wr) * (float)Math.Pow(Math.Max(0f, t), 0.85));
                return new VPoint(g.Cx + (s * half), y0 + ((y1 - y0) * t) + (sag * (1f - (s * s)) * (1f - (t * 0.7f))) - (flare * s * s * t * t));
            }

            // Its shade on the posts and the mouth.
            VPath shade = Tile(At, -0.95f, 0.95f, 0.8f, 1.32f, 0.05f, 0.1f);
            cv.DrawPath(shade, Fill(K(Night, 0.42f)).Blurred(VBlur.Normal, u * 0.2f));

            // The boards under the shingles.
            VPath board = Tile(At, -1.02f, 1.02f, 0.5f, 1.1f, 0.03f, 0.05f);
            cv.DrawPath(board, Fill(WoodDeep.Deep));
            cv.DrawPath(board, Stroke(WoodDeep.Line, u * 0.09f));

            const int Rows = 4;
            for (int r = Rows - 1; r >= 0; r--)
            {
                int n = 7;
                float t0 = (r - 0.25f) / Rows, t1 = (r + 1.12f) / Rows;
                float off = r % 2 == 0 ? 0f : 0.5f;
                for (int i = 0; i < n + (off > 0f ? 1 : 0); i++)
                {
                    float s0 = Math.Max(-1.03f, (((i - off) / n) * 2.06f) - 1.03f), s1 = Math.Min(1.03f, (((i + 1 - off) / n) * 2.06f) - 1.03f);
                    float sm = (s0 + s1) * 0.5f, hs = (s1 - s0) * 0.5f;
                    int id = (r * 17) + i;
                    float lit = Clamp01(0.78f - (0.3f * sm) + ((Hash(id, 81) - 0.5f) * 0.3f));
                    Pal s = Shade(m, lit);
                    var path = new VPath().MoveTo(At(s0, t0)).LineTo(At(sm, t0)).LineTo(At(s1, t0)).LineTo(At(s1, t0 + ((t1 - t0) * 0.55f)));
                    path.CubicTo(At(s1, t0 + ((t1 - t0) * 0.9f)), At(sm + (hs * 0.62f), t1), At(sm, t1));
                    path.CubicTo(At(sm - (hs * 0.62f), t1), At(s0, t0 + ((t1 - t0) * 0.9f)), At(s0, t0 + ((t1 - t0) * 0.55f)));
                    path.Close();
                    VPoint pt = At(sm, t0 + ((t1 - t0) * 0.2f)), pb = At(sm, t1);
                    cv.DrawPath(path, VPaint.Gradient(VGradient.Linear(pt, pb, new[] { s.Deep, s.Mid, Mix(s.Mid, s.Light, 0.75f) }, new[] { 0f, 0.5f, 1f })));
                    cv.DrawPath(path, Stroke(s.Line, u * 0.085f));

                    // The gloss along its lower left.
                    var gloss = new VPath().MoveTo(At(s0 + (hs * 0.32f), t0 + ((t1 - t0) * 0.66f)));
                    gloss.QuadTo(At(s0 + (hs * 0.42f), t1 - ((t1 - t0) * 0.13f)), At(sm - (hs * 0.08f), t1 - ((t1 - t0) * 0.105f)));
                    cv.DrawPath(gloss, Stroke(K(Rgba.White, 0.35f + (0.4f * lit)), u * 0.1f));
                }
            }

            // The ridge: a turned log with golden ends.
            VPoint l = At(-1.06f, 0.02f), rr = At(1.06f, 0.02f), mid = At(0f, 0.02f);
            VPath ridge = new VPath().MoveTo(l).QuadTo(new VPoint(mid.X, (mid.Y * 2f) - ((l.Y + rr.Y) * 0.5f)), rr);
            cv.DrawPath(ridge, Stroke(Wood.Line, u * 0.62f));
            cv.DrawPath(ridge, Stroke(Wood.Mid, u * 0.45f));
            cv.Save();
            cv.Translate(0f, u * 0.1f);
            cv.DrawPath(ridge, Stroke(K(Wood.Deep, 0.85f), u * 0.18f));
            cv.Translate(0f, -u * 0.22f);
            cv.DrawPath(ridge, Stroke(Wood.Light, u * 0.12f));
            cv.Restore();
            foreach (VPoint e in new[] { l, rr })
            {
                Ball(cv, e.X, e.Y, u * 0.36f, u);
            }

            // Drop's sign on the ridge.
            float nod = (float)Math.Sin(f.Time * 1.4f) * 2.5f;
            Ball(cv, mid.X, mid.Y - (u * 0.12f), u * 0.34f, u);
            Teardrop(cv, mid.X, mid.Y - (u * 0.74f), u * 0.5f, nod, new Pal(new Rgba(214, 246, 255), new Rgba(84, 190, 250), new Rgba(26, 120, 216), new Rgba(22, 62, 140)), u, 1f);

            // A sprig of blossoms at the eave's left.
            VPoint c = At(-0.80f, 0.90f);
            LeafAt(cv, c.X - (u * 0.1f), c.Y + (u * 0.05f), u * 1.15f, 205f, u);
            LeafAt(cv, c.X + (u * 0.15f), c.Y + (u * 0.05f), u * 1.05f, -18f, u);
            LeafAt(cv, c.X, c.Y - (u * 0.1f), u * 0.95f, -75f, u);
            Blossom(cv, c.X - (u * 0.12f), c.Y, u * 0.56f, 12f + nod, Blush, u);
            Blossom(cv, c.X + (u * 0.72f), c.Y + (u * 0.2f), u * 0.4f, 40f - nod, new Pal(Rgba.White, new Rgba(255, 252, 240), new Rgba(236, 222, 208), new Rgba(150, 120, 116)), u);
        }

        // ------------------------------------------------------------------------------------------------ the tag

        private static void TagPart(IVectorCanvas cv, Geo g, WellFrame f, IWellOverlay overlay)
        {
            float gone = f.Q < 0f ? 0f : Clamp01((f.Q - 0.03f) / 0.12f);
            float scale = 1f + (0.16f * Bell(f.SinceCount, 0f, 0.07f, 0.26f));
            if (f.Q >= 0f)
            {
                scale = gone < 0.4f ? 1f + (0.35f * EaseOut(gone / 0.4f)) : 1.35f * (1f - Smooth((gone - 0.4f) / 0.6f));
            }

            if (scale <= 0.03f)
            {
                return;
            }

            Box tag = TagBox(f);
            float u = g.U;
            cv.Save();

            // The cube's soft shade on the wall.
            Box b = Box.FromCenter(tag.CenterX, tag.CenterY, tag.Width * scale, tag.Height * scale);
            cv.DrawPath(new VPath().AddRoundRect(b.Left + (u * 0.12f), b.Top + (u * 0.2f), b.Right + (u * 0.12f), b.Bottom + (u * 0.16f), b.Width * 0.2f, b.Width * 0.2f), Fill(K(Night, 0.4f)).Blurred(VBlur.Normal, u * 0.18f));
            overlay.Tag(b, f.Left, 1f);
            cv.Restore();
            if (f.Q < 0f && f.SinceCount < 0.35f)
            {
                float k = f.SinceCount / 0.35f;
                float r = tag.Width * (0.5f + (0.22f * EaseOut(k)));
                cv.DrawPath(new VPath().AddRoundRect(tag.CenterX - r, tag.CenterY - r, tag.CenterX + r, tag.CenterY + r, r * 0.45f, r * 0.45f), Stroke(K(Rgba.White, 0.8f * (1f - k)), u * 0.16f * (1f - k)));
            }
        }

        // ------------------------------------------------------------------------------------------------ the finish

        private static void Puddle(IVectorCanvas cv, Geo g, Pal m, float q, float grow, float drain)
        {
            float u = g.U;
            Box a = g.A;
            float k = grow * (1f - drain);
            if (k <= 0.03f)
            {
                return;
            }

            float footY = g.FootY, full = Smooth(grow);
            float cy = footY + ((a.CenterY - footY) * full);
            float rx = ((a.Width * 0.5f) + (u * 0.3f)) * k, ry = ((a.Height * 0.5f) + (u * 0.3f)) * k;

            // Square enough to cover the whole patch at its fullest, round as it grows and drains.
            float n = 2.1f + (3.4f * Smooth((k - 0.7f) / 0.3f));
            float phase = q * 11f, wobble = 0.026f - (0.016f * Smooth((k - 0.6f) / 0.4f));
            VPath shape = Pool(g.Cx, cy, rx, ry, n, phase, wobble);
            cv.Save();
            cv.Translate(u * 0.04f, u * 0.13f);
            cv.DrawPath(shape, Fill(K(Ground, 0.3f)).Blurred(VBlur.Normal, u * 0.12f));
            cv.Restore();
            cv.DrawPath(shape, VPaint.Gradient(VGradient.Linear(new VPoint(g.Cx - (rx * 0.35f), cy - ry), new VPoint(g.Cx + (rx * 0.35f), cy + ry), new[] { Mix(m.Mid, m.Deep, 0.42f), m.Mid, Mix(m.Mid, m.Light, 0.6f) }, new[] { 0f, 0.5f, 1f })));
            cv.Save();
            cv.ClipPath(shape);
            cv.DrawOvalAt(g.Cx + (rx * 0.2f), cy + (ry * 0.42f), rx * 0.6f, ry * 0.4f, Fill(K(m.Light, 0.5f)).Blurred(VBlur.Normal, Math.Max(1f, rx * 0.16f)));

            // Rings running out from the well while it stands and sinks, and in to the middle as the puddle drains.
            for (int i = 0; i < 4; i++)
            {
                float p = ((q * 3.4f) + (i / 4f)) % 1f;
                float r = drain > 0f ? 1f - p : p;
                float ringY = drain > 0f ? cy : footY + ((cy - footY) * p);
                cv.DrawPath(Pool(g.Cx, ringY, rx * r, ry * r, 2f + ((n - 2f) * r), phase, 0.02f), Stroke(K(Mix(m.Light, Rgba.White, 0.55f), 0.8f * (float)Math.Sin(p * Math.PI)), u * 0.15f));
            }

            cv.Restore();
            cv.DrawPath(shape, Stroke(K(m.Line, 0.85f), u * 0.12f));
            if (Math.Min(rx, ry) < u * 0.9f)
            {
                return;
            }

            cv.DrawPath(Pool(g.Cx, cy, rx - (u * 0.2f), ry - (u * 0.2f), n, phase, wobble), Stroke(K(Mix(m.Light, Rgba.White, 0.55f), 0.9f), u * 0.1f));
            float pi = (float)Math.PI;
            VPoint Gloss(float x) => PoolPoint(g.Cx, cy, rx * 0.84f, ry * 0.84f, n, x);
            cv.DrawPath(Curve(Gloss, pi * 1.10f, pi * 1.33f, 10), Stroke(K(Rgba.White, 0.9f), u * 0.24f * Math.Min(1f, k * 1.6f)));
            cv.DrawPath(Curve(Gloss, pi * 1.39f, pi * 1.42f, 3), Stroke(K(Rgba.White, 0.9f), u * 0.24f * Math.Min(1f, k * 1.6f)));
        }

        private static VPoint PoolPoint(float cx, float cy, float rx, float ry, float n, float angle)
        {
            double c = Math.Cos(angle), s = Math.Sin(angle);
            double r = Math.Pow(Math.Pow(Math.Abs(c), n) + Math.Pow(Math.Abs(s), n), -1.0 / n);
            return new VPoint(cx + (float)(rx * r * c), cy + (float)(ry * r * s));
        }

        private static VPath Pool(float cx, float cy, float rx, float ry, float n, float phase, float wobble)
        {
            const int N = 96;
            rx = Math.Max(0.5f, rx);
            ry = Math.Max(0.5f, ry);
            var path = new VPath();
            for (int i = 0; i < N; i++)
            {
                double a = i * 2.0 * Math.PI / N;
                float w = 1f + (wobble * (float)(Math.Sin((a * 5.0) + phase) + (0.6 * Math.Sin((a * 3.0) - (phase * 1.3)))));
                VPoint p = PoolPoint(cx, cy, rx * w, ry * w, n, (float)a);
                path = i == 0 ? path.MoveTo(p) : path.LineTo(p);
            }

            return path.Close();
        }

        /// <summary>The burst out of the mouth as Drop leaps, the splashes as the roof goes under and as he dives, and the last sparkles.</summary>
        private static void Show(IVectorCanvas cv, Geo g, Pal m, float q)
        {
            float u = g.U;
            Burst(cv, g.Cx, g.Cy, g.A.Height * 0.62f, u, m, (q - 0.10f) / 0.34f, 20, 1);
            Burst(cv, g.Cx, g.FootY, g.A.Height * 0.26f, u, m, (q - 0.62f) / 0.16f, 11, 2);
            Burst(cv, g.A.CenterX, g.A.CenterY, g.A.Height * 0.34f, u, m, (q - 0.765f) / 0.18f, 13, 3);
            float end = Clamp01((q - 0.80f) / 0.20f);
            if (end > 0f)
            {
                for (int i = 0; i < 9; i++)
                {
                    double a = (i * 2.0 * Math.PI / 9) + 0.4;
                    float d = 0.24f + (0.2f * EaseOut(end)) + (0.06f * Hash(i, 101));
                    float s = (float)Math.Sin(Clamp01((end * 1.25f) - (0.25f * Hash(i, 103))) * Math.PI);
                    Twinkle(cv, g.A.CenterX + ((float)Math.Cos(a) * d * g.A.Width), g.A.CenterY + ((float)Math.Sin(a) * d * g.A.Height), u * 0.62f * s, s, i % 2 == 0 ? Rgba.White : m.Light);
                }
            }
        }

        /// <summary>Beads thrown up from (<paramref name="x"/>, <paramref name="y"/>) about <paramref name="height"/> high, falling back and gone by <paramref name="k"/> 1.</summary>
        private static void Burst(IVectorCanvas cv, float x, float y, float height, float u, Pal m, float k, int count, int salt)
        {
            if (k <= 0f || k >= 1f)
            {
                return;
            }

            for (int i = 0; i < count; i++)
            {
                float side = (((i + 0.5f) / count) * 2f) - 1f + ((Hash(i, 91 + salt) - 0.5f) * 0.3f);
                float kk = Clamp01((k * 1.15f) - (0.15f * Hash(i, 97 + salt)));
                if (kk <= 0f || kk >= 1f)
                {
                    continue;
                }

                float h = height * (1.05f - (0.55f * Math.Abs(side))) * (0.65f + (0.5f * Hash(i, 93 + salt)));
                float px = x + (side * height * 1.05f * EaseOut(kk)), py = y - (h * 4f * kk * (1f - kk)) + (height * 0.25f * kk);
                Bead(cv, px, py, u * (0.13f + (0.2f * Hash(i, 99 + salt))) * (1f - (0.3f * kk)), m, 1f - (kk * kk * kk));
            }
        }

        /// <summary>Drop shoots out of the mouth on a spout, lands beside the well, cheers while it sinks, and dives into the puddle that closes over him.</summary>
        private static void Hero(IVectorCanvas cv, Geo g, WellFrame f, Pal m, float q, IWellOverlay overlay)
        {
            float u = g.U;
            float size = u * 4.3f;
            Box a = g.A;
            float landX = a.Right - (size * 0.16f);
            if (f.Room is Box room && landX + (size * 0.5f) > room.Right)
            {
                landX = a.Left + (size * 0.16f);
            }

            float outK = Clamp01((q - 0.11f) / 0.29f), dive = Clamp01((q - 0.62f) / 0.15f);
            if (outK <= 0f || q > 0.795f)
            {
                return;
            }

            float fromY = g.Cy + (g.Iy * 0.25f), toY = a.Bottom + (size * 0.02f);
            float high = Math.Min(a.Top + (size * 0.55f), fromY - (size * 0.9f));
            float drift = Smooth((outK - 0.3f) / 0.7f);
            float x = g.Cx + ((landX - g.Cx) * drift);
            float foot = outK < 0.5f ? fromY + ((high - fromY) * EaseOut(outK / 0.5f)) : high + ((toY - high) * EaseIn((outK - 0.5f) / 0.5f));
            float land = Bell(q, 0.385f, 0.42f, 0.48f);
            float cheer = Bell(q, 0.47f, 0.52f, 0.57f), crouch = Bell(q, 0.57f, 0.61f, 0.65f);
            foot -= cheer * 0.28f * size;
            if (dive > 0f)
            {
                x = landX + ((a.CenterX - landX) * dive);
                foot = toY + ((a.CenterY + (size * 0.25f) - toY) * dive) - ((float)Math.Sin(dive * Math.PI) * size * 0.75f);
            }

            float under = Smooth((q - 0.76f) / 0.035f);
            float sc = (0.4f + (0.6f * Smooth(outK / 0.25f))) * (1f - under);
            if (sc <= 0.03f)
            {
                return;
            }

            float squash = land + (0.8f * crouch), stretch = (outK < 1f ? (float)Math.Sin(outK * Math.PI) : 0f) + (0.8f * (float)Math.Sin(dive * Math.PI)) + (0.5f * cheer);
            float w = size * sc * (1f + (0.16f * squash) - (0.07f * stretch)), h = size * sc * (1f - (0.16f * squash) + (0.1f * stretch));
            Splash(cv, g, m, outK, false);
            var hero = new Box(x - (w * 0.5f), foot - h, x + (w * 0.5f), foot);
            float ground = dive > 0f ? 1f - Smooth(dive * 2f) : outK < 1f ? Clamp01((outK - 0.7f) / 0.3f) : 1f;
            overlay.Hero(RoundLook.HeroShadow(Box.FromCenter(x, a.Bottom - (size * 0.48f), size * ground, size * ground)), hero, 1f);
            Splash(cv, g, m, outK, true);
            for (int i = 0; i < 6 && cheer > 0f; i++)
            {
                double an = -Math.PI * (0.12 + (0.152 * i));
                float d = size * (0.52f + (0.18f * cheer));
                Bead(cv, x + ((float)Math.Cos(an) * d), hero.CenterY + ((float)Math.Sin(an) * d), u * 0.2f * cheer, m, cheer);
            }
        }

        /// <summary>
        /// The splash he bursts out of: jets fanning up behind him, a round drop at the end of each, and a ring of foam before his
        /// feet. It opens fast and falls back once he is off it.
        /// </summary>
        private static void Splash(IVectorCanvas cv, Geo g, Pal m, float outK, bool near)
        {
            float u = g.U;
            float k = Clamp01(outK / 0.62f);
            if (k <= 0.01f || k >= 1f)
            {
                return;
            }

            float rise = k < 0.38f ? EaseOut(k / 0.38f) : 1f - EaseIn((k - 0.38f) / 0.62f);
            float baseY = g.Cy + (g.Iy * 0.12f), high = Math.Min(g.Iy * 1.25f, u * 2.5f) * rise;
            float inX = g.Ix * (0.30f + (0.34f * EaseOut(k))), inY = inX * (g.Iy / g.Ix);
            if (near)
            {
                // The near side is only the ring it rises from: a rim of foam (jets there would hide him).
                VPath rim = Curve(t => new VPoint(g.Cx + (inX * 1.12f * (float)Math.Cos(t)), baseY + (inY * 1.12f * (float)Math.Sin(t))), 0.04f, (float)Math.PI - 0.04f, 18);
                cv.DrawPath(rim, Stroke(K(m.Line, 0.5f * (1f - k)), u * 0.42f));
                cv.DrawPath(rim, Stroke(K(Mix(m.Light, Rgba.White, 0.5f), 1f - (k * k)), u * 0.26f));
                return;
            }

            const int Jets = 7;
            VPath whole = new VPath().AddOval(g.Cx - (inX * 1.02f), baseY - (inY * 0.75f), g.Cx + (inX * 1.02f), baseY + (inY * 0.75f));
            var jets = new List<(VPoint From, VPoint Bend, VPoint To, float W)>();
            for (int i = 0; i < Jets; i++)
            {
                // Jets fanning out of the ring, thin at the neck, each with a round drop at its end; the outer ones bend over.
                float side = ((i / (Jets - 1f)) * 2f) - 1f;
                float tall = high * (1f - (0.42f * side * side)) * (0.82f + (0.3f * Hash(i, 153)));
                float far = inX * (0.95f + (0.75f * EaseOut(k)));
                var from = new VPoint(g.Cx + (side * inX * 0.72f), baseY - (inY * 0.35f));
                var to = new VPoint(g.Cx + (side * far), baseY - (inY * 0.3f) - tall + (Math.Abs(side) * k * u * 0.5f));
                var bend = new VPoint(g.Cx + (side * inX * 0.86f), to.Y - (Math.Abs(side) * tall * 0.12f) + (tall * 0.22f * (1f - Math.Abs(side))));
                float w = u * (0.36f + (0.14f * Hash(i, 157))) * (0.5f + (0.5f * rise));
                whole = VPath.Union(whole, Jet(from, bend, to, w));
                jets.Add((from, bend, to, w));
            }

            cv.DrawPath(whole, Stroke(K(m.Line, 0.95f), u * 0.2f));
            cv.DrawPath(whole, VPaint.Gradient(VGradient.Linear(new VPoint(g.Cx, baseY - high), new VPoint(g.Cx, baseY + inY), new[] { Mix(m.Mid, m.Light, 0.75f), m.Mid, Mix(m.Mid, m.Deep, 0.35f) }, new[] { 0f, 0.6f, 1f })));
            for (int i = 0; i < Jets; i++)
            {
                (VPoint from, VPoint bend, VPoint to, float w) = jets[i];
                cv.DrawPath(Curve(t => Quad(from, bend, to, t), 0.35f, 0.8f, 8), Stroke(K(Rgba.White, 0.55f), w * 0.3f));
                cv.DrawOvalAt(to.X - (w * 0.28f), to.Y - (w * 0.3f), w * 0.24f, w * 0.18f, Fill(K(Rgba.White, 0.95f)));
                float fly = u * (0.5f + (1.5f * k)) * (0.7f + (0.6f * Hash(i, 143)));
                Bead(cv, to.X + ((to.X - g.Cx) * 0.22f * k), to.Y - fly + (u * 2.2f * k * k), u * (0.16f + (0.12f * Hash(i, 145))), m, Smooth(k / 0.2f) * (1f - (k * k * k)));
            }
        }

        private static VPoint Quad(VPoint a, VPoint b, VPoint c, float t)
        {
            float s = 1f - t;
            return new VPoint((s * s * a.X) + (2f * s * t * b.X) + (t * t * c.X), (s * s * a.Y) + (2f * s * t * b.Y) + (t * t * c.Y));
        }

        /// <summary>One jet of water along a bend: broad at its foot, a thin neck, a round drop at the end.</summary>
        private static VPath Jet(VPoint from, VPoint bend, VPoint to, float w)
        {
            const int N = 14;
            var left = new List<VPoint>();
            var right = new List<VPoint>();
            for (int i = 0; i <= N; i++)
            {
                float t = i / (float)N;
                VPoint p = Quad(from, bend, to, t), q = Quad(from, bend, to, Math.Min(1f, t + 0.02f)), o = Quad(from, bend, to, Math.Max(0f, t - 0.02f));
                float dx = q.X - o.X, dy = q.Y - o.Y, len = Math.Max(0.001f, (float)Math.Sqrt((dx * dx) + (dy * dy)));
                float half = w * (0.5f + (1.3f * (1f - Smooth(t / 0.55f))));
                left.Add(new VPoint(p.X + (dy / len * half), p.Y - (dx / len * half)));
                right.Add(new VPoint(p.X - (dy / len * half), p.Y + (dx / len * half)));
            }

            VPath path = new VPath().MoveTo(left[0]);
            for (int i = 1; i <= N; i++)
            {
                path.LineTo(left[i]);
            }

            for (int i = N; i >= 0; i--)
            {
                path.LineTo(right[i]);
            }

            return VPath.Union(path.Close(), new VPath().AddCircle(to.X, to.Y, w));
        }

        private static void Glints(IVectorCanvas cv, Geo g, WellFrame f)
        {
            // A twinkle now and then: on the water, the cap, the roof.
            (float X, float Y)[] at = g.Roof
                ? new[] { (g.Cx - (g.Rx * 0.8f), g.Cy - (g.Ry * 0.2f)), (g.Cx + (g.Ix * 0.45f), g.Cy + (g.Iy * 0.45f)), (g.A.Left + (g.U * 2.3f), g.A.Top + (g.U * 1.5f)) }
                : new[] { (g.Cx - (g.Rx * 0.78f), g.Cy + (g.Ry * 0.35f)), (g.Cx - (g.Ix * 0.3f), g.Cy + (g.Iy * 0.35f)), (g.Cx + (g.Rx * 0.7f), g.Cy - (g.Ry * 0.6f)) };
            for (int i = 0; i < at.Length; i++)
            {
                float k = ((f.Time * 0.42f) + (i / 3f)) % 1f;
                float s = k < 0.28f ? (float)Math.Sin(k / 0.28f * Math.PI) : 0f;
                if (s > 0.02f)
                {
                    Twinkle(cv, at[i].X, at[i].Y, g.U * 0.7f * s, s, Rgba.White);
                }
            }
        }

        // ------------------------------------------------------------------------------------------------ small things

        private static void Lily(IVectorCanvas cv, float x, float y, float r, float turn, float u)
        {
            cv.Save();
            cv.Scale(1f, 0.62f, x, y);
            cv.Rotate(turn, x, y);
            VPath pad = new VPath().MoveTo(x, y);
            for (int i = 0; i <= 30; i++)
            {
                double a = (-0.32 * Math.PI) + (i / 30.0 * 1.84 * Math.PI);
                pad.LineTo(x + ((float)Math.Cos(a) * r), y + ((float)Math.Sin(a) * r));
            }

            pad.Close();
            cv.Save();
            cv.Translate(0f, u * 0.14f);
            cv.DrawPath(pad, Fill(K(Night, 0.35f)));
            cv.Restore();
            cv.DrawPath(pad, VPaint.Gradient(VGradient.RadialOf(new VPoint(x - (r * 0.35f), y - (r * 0.4f)), r * 1.5f, new[] { Moss.Light, Moss.Mid, Moss.Deep }, new[] { 0f, 0.45f, 1f })));
            for (int i = 0; i < 6; i++)
            {
                double a = (-0.12 * Math.PI) + (i / 5.0 * 1.44 * Math.PI);
                cv.DrawLine(x, y, x + ((float)Math.Cos(a) * r * 0.78f), y + ((float)Math.Sin(a) * r * 0.78f), Stroke(K(Moss.Light, 0.6f), u * 0.05f));
            }

            cv.DrawPath(pad, Stroke(Moss.Line, u * 0.08f));
            cv.Restore();
            for (int ring = 0; ring < 2; ring++)
            {
                int n = ring == 0 ? 7 : 5;
                for (int i = 0; i < n; i++)
                {
                    float side = ((i + 0.5f) / n * 2f) - 1f;
                    float len = r * (ring == 0 ? 0.92f : 0.72f) * (1f - (0.22f * Math.Abs(side)));
                    Petal(cv, x, y - (r * 0.02f), side * (ring == 0 ? 82f : 52f), len, r * 0.24f, Blush, u);
                }
            }

            cv.DrawOvalAt(x, y - (r * 0.12f), r * 0.17f, r * 0.12f, Fill(Gold));
        }

        private static void Petal(IVectorCanvas cv, float x, float y, float turn, float len, float half, Pal p, float u)
        {
            cv.Save();
            cv.Rotate(turn, x, y);
            VPath path = new VPath().MoveTo(x, y).CubicTo(x - (half * 1.3f), y - (len * 0.35f), x - (half * 0.7f), y - (len * 0.85f), x, y - len).CubicTo(x + (half * 0.7f), y - (len * 0.85f), x + (half * 1.3f), y - (len * 0.35f), x, y).Close();
            cv.DrawPath(path, VPaint.Gradient(VGradient.Linear(new VPoint(x, y - len), new VPoint(x, y), new[] { p.Light, p.Mid, p.Deep }, new[] { 0f, 0.5f, 1f })));
            cv.DrawPath(path, Stroke(p.Line, u * 0.06f));
            cv.Restore();
        }

        private static void LeafAt(IVectorCanvas cv, float x, float y, float len, float turn, float u)
        {
            cv.Save();
            cv.Rotate(turn, x, y);
            VPath path = new VPath().MoveTo(x, y).CubicTo(x + (len * 0.25f), y - (len * 0.42f), x + (len * 0.75f), y - (len * 0.3f), x + len, y).CubicTo(x + (len * 0.75f), y + (len * 0.3f), x + (len * 0.25f), y + (len * 0.42f), x, y).Close();
            cv.DrawPath(path, VPaint.Gradient(VGradient.Linear(new VPoint(x + (len * 0.5f), y - (len * 0.35f)), new VPoint(x + (len * 0.5f), y + (len * 0.35f)), new[] { Moss.Light, Moss.Mid, Moss.Deep })));
            cv.DrawPath(path, Stroke(Moss.Line, u * 0.07f));
            cv.DrawLine(x + (len * 0.15f), y, x + (len * 0.8f), y, Stroke(K(Moss.Line, 0.55f), u * 0.05f));
            cv.Restore();
        }

        private static void Tuft(IVectorCanvas cv, float x, float y, float h, float lean, int id)
        {
            for (int i = 0; i < 5; i++)
            {
                float side = (i - 2) / 2f;
                float turn = (side * 38f) + (lean * 0.5f) + ((Hash((id * 7) + i, 111) - 0.5f) * 12f);
                float len = h * (1.05f - (0.3f * Math.Abs(side)));
                cv.Save();
                cv.Rotate(turn, x, y);
                VPath blade = new VPath().MoveTo(x - (h * 0.13f), y).QuadTo(x - (h * 0.1f), y - (len * 0.55f), x, y - len).QuadTo(x + (h * 0.14f), y - (len * 0.5f), x + (h * 0.13f), y).Close();
                cv.DrawPath(blade, VPaint.Gradient(VGradient.Linear(new VPoint(x, y - len), new VPoint(x, y), new[] { Moss.Light, Moss.Mid, Moss.Deep })));
                cv.DrawPath(blade, Stroke(K(Moss.Line, 0.9f), h * 0.055f));
                cv.Restore();
            }
        }

        private static void MossPatch(IVectorCanvas cv, VPoint at, float r, float u, int id)
        {
            VPath path = new VPath().AddOval(at.X - r, at.Y - (r * 0.55f), at.X + r, at.Y + (r * 0.55f));
            for (int i = 0; i < 4; i++)
            {
                float side = ((i + 0.5f) / 4f * 2f) - 1f;
                float rr = r * (0.36f + (0.2f * Hash((id * 5) + i, 121)));
                path = VPath.Union(path, new VPath().AddCircle(at.X + (side * r * 0.85f), at.Y + ((Hash((id * 5) + i, 123) - 0.4f) * r * 0.5f), rr));
            }

            cv.DrawPath(path, VPaint.Gradient(VGradient.Linear(new VPoint(at.X, at.Y - (r * 0.7f)), new VPoint(at.X, at.Y + (r * 0.8f)), new[] { Moss.Light, Moss.Mid, Moss.Deep })));
            cv.DrawPath(path, Stroke(K(Moss.Line, 0.9f), u * 0.065f));
            cv.DrawOvalAt(at.X - (r * 0.35f), at.Y - (r * 0.22f), r * 0.24f, r * 0.11f, Fill(K(Rgba.White, 0.6f)));
        }

        private static void Blossom(IVectorCanvas cv, float x, float y, float r, float turn, Pal tone, float u)
        {
            cv.DrawCircle(x + (r * 0.1f), y + (r * 0.25f), r * 0.95f, Fill(K(new Rgba(30, 50, 40), 0.35f)).Blurred(VBlur.Normal, r * 0.2f));
            for (int i = 0; i < 5; i++)
            {
                double a = ((turn + (i * 72f)) * Math.PI / 180.0);
                float px = x + ((float)Math.Cos(a) * r * 0.52f), py = y + ((float)Math.Sin(a) * r * 0.5f), pr = r * 0.5f;
                cv.DrawCircle(px, py, pr, VPaint.Gradient(VGradient.RadialOf(new VPoint(px - (pr * 0.3f), py - (pr * 0.4f)), pr * 1.5f, new[] { tone.Light, tone.Mid, tone.Deep }, new[] { 0f, 0.5f, 1f })));
                cv.DrawCircle(px, py, pr, Stroke(tone.Line, u * 0.055f));
            }

            float cr = r * 0.3f;
            cv.DrawCircle(x, y, cr, VPaint.Gradient(VGradient.RadialOf(new VPoint(x - (cr * 0.3f), y - (cr * 0.35f)), cr * 1.3f, new[] { new Rgba(255, 250, 200), Gold, new Rgba(232, 150, 40) }, new[] { 0f, 0.5f, 1f })));
            cv.DrawCircle(x, y, cr, Stroke(new Rgba(186, 104, 28), u * 0.05f));
        }

        private static void Ball(IVectorCanvas cv, float x, float y, float r, float u)
        {
            cv.DrawCircle(x, y, r, VPaint.Gradient(VGradient.RadialOf(new VPoint(x - (r * 0.35f), y - (r * 0.4f)), r * 1.6f, new[] { new Rgba(255, 250, 206), Gold, new Rgba(204, 124, 30) }, new[] { 0f, 0.45f, 1f })));
            cv.DrawCircle(x, y, r, Stroke(new Rgba(138, 80, 26), u * 0.075f));
            cv.DrawCircle(x - (r * 0.35f), y - (r * 0.38f), r * 0.22f, Fill(K(Rgba.White, 0.95f)));
        }

        /// <summary>A glossy drop with its tip up (turned by <paramref name="turn"/> degrees), <paramref name="r"/> its belly's radius.</summary>
        private static void Teardrop(IVectorCanvas cv, float x, float y, float r, float turn, Pal m, float u, float alpha)
        {
            cv.Save();
            cv.Rotate(turn, x, y);
            VPath path = new VPath().MoveTo(x, y - (r * 1.75f)).CubicTo(x + (r * 0.35f), y - (r * 0.95f), x + r, y - (r * 0.5f), x + r, y + (r * 0.12f)).CubicTo(x + r, y + (r * 0.72f), x + (r * 0.55f), y + r, x, y + r);
            path.CubicTo(x - (r * 0.55f), y + r, x - r, y + (r * 0.72f), x - r, y + (r * 0.12f)).CubicTo(x - r, y - (r * 0.5f), x - (r * 0.35f), y - (r * 0.95f), x, y - (r * 1.75f)).Close();
            cv.DrawPath(path, VPaint.Gradient(VGradient.RadialOf(new VPoint(x - (r * 0.35f), y - (r * 0.25f)), r * 1.7f, new[] { K(m.Light, alpha), K(m.Mid, alpha), K(m.Deep, alpha) }, new[] { 0f, 0.5f, 1f })));
            cv.DrawPath(path, Stroke(K(m.Line, alpha), u * 0.085f));
            cv.DrawOvalAt(x - (r * 0.38f), y - (r * 0.05f), r * 0.17f, r * 0.33f, Fill(K(Rgba.White, 0.95f * alpha)));
            cv.DrawCircle(x + (r * 0.42f), y + (r * 0.5f), r * 0.13f, Fill(K(Rgba.White, 0.6f * alpha)));
            cv.Restore();
        }

        private static void Bead(IVectorCanvas cv, float x, float y, float r, Pal m, float alpha)
        {
            if (r < 0.4f || alpha <= 0.01f)
            {
                return;
            }

            cv.DrawCircle(x, y, r, VPaint.Gradient(VGradient.RadialOf(new VPoint(x - (r * 0.3f), y - (r * 0.35f)), r * 1.5f, new[] { K(m.Light, alpha), K(m.Mid, alpha), K(m.Deep, alpha) }, new[] { 0f, 0.5f, 1f })));
            cv.DrawCircle(x, y, r, Stroke(K(m.Line, 0.85f * alpha), Math.Max(0.8f, r * 0.16f)));
            cv.DrawCircle(x - (r * 0.35f), y - (r * 0.35f), r * 0.24f, Fill(K(Rgba.White, 0.95f * alpha)));
        }

        private static void Twinkle(IVectorCanvas cv, float x, float y, float r, float alpha, Rgba c)
        {
            if (r < 0.6f || alpha <= 0.01f)
            {
                return;
            }

            cv.DrawCircle(x, y, r * 0.55f, Fill(K(c, 0.45f * alpha)).Blurred(VBlur.Normal, r * 0.25f));
            float n = r * 0.16f;
            VPath star = new VPath().MoveTo(x, y - r).QuadTo(x + n, y - n, x + r, y).QuadTo(x + n, y + n, x, y + r).QuadTo(x - n, y + n, x - r, y).QuadTo(x - n, y - n, x, y - r).Close();
            cv.DrawPath(star, Fill(K(c, alpha)));
        }

        // ------------------------------------------------------------------------------------------------ tones and curves

        /// <summary>The well's colour as light, body, depth and line: any of the 24 materials, the white and the black too.</summary>
        private static Pal Tones(Rgba c)
        {
            float lum = ((0.299f * c.R) + (0.587f * c.G) + (0.114f * c.B)) / 255f;
            var violet = new Rgba(38, 22, 96);
            Rgba deep = Mix(Darken(c, 0.66f + (0.1f * lum)), violet, 0.16f), line = Mix(Darken(c, 0.36f + (0.08f * lum)), violet, 0.25f);
            Rgba light = Mix(c, Rgba.White, 0.5f + (0.12f * lum)), mid = lum < 0.25f ? Mix(c, Rgba.White, 0.1f) : c;
            return new Pal(light, mid, deep, line);
        }

        private static Pal Shade(Pal p, float lit)
        {
            float d = 1f - lit;
            return new Pal(Mix(p.Light, p.Mid, d * 0.85f), Mix(p.Mid, p.Deep, d * 0.6f), Mix(p.Deep, p.Line, d * 0.35f), p.Line);
        }

        private static VPoint Norm(float x, float y)
        {
            float l = Math.Max(0.0001f, (float)Math.Sqrt((x * x) + (y * y)));
            return new VPoint(x / l, y / l);
        }

        private static VPoint Mix(VPoint a, VPoint b, float k) => new VPoint(a.X + ((b.X - a.X) * k), a.Y + ((b.Y - a.Y) * k));

        private static Rgba Mix(Rgba a, Rgba b, float k) => a.Mix(b, Clamp01(k));

        private static Rgba Darken(Rgba c, float k) => new Rgba((byte)(c.R * k), (byte)(c.G * k), (byte)(c.B * k), c.A);

        private static Rgba K(Rgba c, float alpha) => new Rgba(c.R, c.G, c.B, (byte)Math.Max(0, Math.Min(255, Math.Round(c.A * alpha))));

        private static VPaint Fill(Rgba c) => VPaint.Fill(c);

        private static VPaint Stroke(Rgba c, float width) => VPaint.Line(c, width);

        private static float Hash(int i, int salt)
        {
            uint h = unchecked((uint)((i + 1000) * 374761393) + ((uint)salt * 668265263u));
            h = unchecked((h ^ (h >> 13)) * 1274126177u);
            return ((h ^ (h >> 16)) & 0xFFFF) / 65536f;
        }

        private static float Clamp01(float t) => Math.Max(0f, Math.Min(1f, t));

        private static float Smooth(float t)
        {
            t = Clamp01(t);
            return t * t * (3f - (2f * t));
        }

        private static float EaseOut(float t)
        {
            t = 1f - Clamp01(t);
            return 1f - (t * t * t);
        }

        private static float EaseInOut(float t)
        {
            t = Clamp01(t);
            return t < 0.5f ? 4f * t * t * t : 1f - ((float)Math.Pow((-2f * t) + 2f, 3) * 0.5f);
        }

        private static float EaseIn(float t)
        {
            t = Clamp01(t);
            return t * t;
        }

        /// <summary>A bump: 0 at <paramref name="a"/>, 1 at <paramref name="m"/>, 0 again at <paramref name="b"/>.</summary>
        private static float Bell(float q, float a, float m, float b)
        {
            if (q <= a || q >= b)
            {
                return 0f;
            }

            return q < m ? Smooth((q - a) / (m - a)) : 1f - Smooth((q - m) / (b - m));
        }
    }
}
