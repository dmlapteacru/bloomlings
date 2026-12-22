using System;
using System.Collections.Generic;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>Smooth noise in space, the same everywhere and every time (the sheets' and the forms' only chance).</summary>
    public static class Noise
    {
        private static float Corner(int x, int y, int z, int seed)
        {
            unchecked
            {
                uint h = ((uint)x * 0x8DA6B343u) ^ ((uint)y * 0xD8163841u) ^ ((uint)z * 0xCB1AB31Fu) ^ ((uint)seed * 0x9E3779B1u);
                h ^= h >> 15;
                h *= 0x2C1B3C6Du;
                h ^= h >> 12;
                h *= 0x297A2D39u;
                h ^= h >> 15;
                return ((h & 0xFFFFFFu) * (2f / 16777215f)) - 1f;
            }
        }

        /// <summary>Value noise, −1 to 1, about one bump a unit.</summary>
        public static float Value(float x, float y, float z, int seed)
        {
            int x0 = (int)MathF.Floor(x), y0 = (int)MathF.Floor(y), z0 = (int)MathF.Floor(z);
            float tx = x - x0, ty = y - y0, tz = z - z0;
            tx = tx * tx * (3f - (2f * tx));
            ty = ty * ty * (3f - (2f * ty));
            tz = tz * tz * (3f - (2f * tz));
            float a = Lerp(Lerp(Corner(x0, y0, z0, seed), Corner(x0 + 1, y0, z0, seed), tx), Lerp(Corner(x0, y0 + 1, z0, seed), Corner(x0 + 1, y0 + 1, z0, seed), tx), ty);
            float b = Lerp(Lerp(Corner(x0, y0, z0 + 1, seed), Corner(x0 + 1, y0, z0 + 1, seed), tx), Lerp(Corner(x0, y0 + 1, z0 + 1, seed), Corner(x0 + 1, y0 + 1, z0 + 1, seed), tx), ty);
            return Lerp(a, b, tz);
        }

        /// <summary>Octaves of it, each twice as fine and half as strong, about −1 to 1.</summary>
        public static float Fbm(float x, float y, float z, int seed, int octaves = 4)
        {
            float sum = 0f, gain = 0.55f, total = 0f;
            for (int i = 0; i < octaves; i++)
            {
                sum += gain * Value(x, y, z, seed + (i * 101));
                total += gain;
                gain *= 0.5f;
                x = (x * 2.03f) + 7.1f;
                y = (y * 2.03f) - 3.7f;
                z = (z * 2.03f) + 1.9f;
            }

            return sum / total;
        }

        /// <summary>
        /// The nearest and the second nearest of points strewn one a unit cell (cells, tufts, pebbles): their distances and the
        /// nearest one's own number (0–1).
        /// </summary>
        public static void Cells(float x, float y, float z, int seed, out float nearest, out float second, out float id)
        {
            int x0 = (int)MathF.Floor(x), y0 = (int)MathF.Floor(y), z0 = (int)MathF.Floor(z);
            nearest = second = 9f;
            id = 0f;

            // Its own cell first, then its neighbours, those left out whose point cannot be nearer than the second found (a point keeps 0.08 off its cell's walls).
            for (int n = -1; n < 27; n++)
            {
                if (n == 13)
                {
                    continue;
                }

                int m = n < 0 ? 13 : n, cx = x0 + (m % 3) - 1, cy = y0 + ((m / 3) % 3) - 1, cz = z0 + (m / 9) - 1;
                float gx = Gap(cx - x), gy = Gap(cy - y), gz = Gap(cz - z);
                if ((gx * gx) + (gy * gy) + (gz * gz) > second * second)
                {
                    continue;
                }

                float px = cx + 0.5f + (0.42f * Corner(cx, cy, cz, seed)) - x, py = cy + 0.5f + (0.42f * Corner(cx, cy, cz, seed + 1)) - y, pz = cz + 0.5f + (0.42f * Corner(cx, cy, cz, seed + 2)) - z;
                float d = MathF.Sqrt((px * px) + (py * py) + (pz * pz));
                if (d < nearest)
                {
                    second = nearest;
                    nearest = d;
                    id = 0.5f + (0.5f * Corner(cx, cy, cz, seed + 3));
                }
                else if (d < second)
                {
                    second = d;
                }
            }

            // How far off a cell's points are at the least along one way, its wall at a distance.
            static float Gap(float wall) => Math.Max(0f, Math.Max(wall + 0.0799f, -(wall + 0.9201f)));
        }

        private static float Lerp(float a, float b, float t) => a + ((b - a) * t);
    }

    /// <summary>
    /// Lays a sheet's regions out in rows, each a few texels clear of the next, so a recipe names what it needs and never counts
    /// texels: <c>Take</c> each region into a static field (the tallest first packs best), then <see cref="Sheet"/>.
    /// </summary>
    public sealed class SheetLayout
    {
        private const int Gap = 5;

        /// <summary>How far past a region nothing else is painted (half the way to the next).</summary>
        internal const int Margin = 2;
        private readonly int _width;
        private int _x, _y, _row;

        public SheetLayout(int width)
        {
            _width = width;
            _x = VolumeSheet.PlainSize + Gap;
            _y = Gap - 3;
            _row = VolumeSheet.PlainSize;
        }

        /// <summary>A region of so many texels (<see cref="VolumeSheet.TexelsPerCell"/> a cell of the surface it is for).</summary>
        public VolumeRegion Take(int width, int height)
        {
            if (_x + width + Gap > _width)
            {
                _x = Gap;
                _y += _row + Gap;
                _row = 0;
            }

            if (_x + width + Gap > _width)
            {
                throw new ArgumentException("A region of " + width + " texels is wider than its sheet of " + _width + ".");
            }

            var region = new VolumeRegion(_x, _y, width, height);
            _x += width + Gap;
            _row = Math.Max(_row, height);
            return region;
        }

        /// <summary>A region for a surface of so many cells.</summary>
        public VolumeRegion Cells(float width, float height) => Take((int)Math.Round(width * VolumeSheet.TexelsPerCell), (int)Math.Round(height * VolumeSheet.TexelsPerCell));

        /// <summary>A region for a ball of so many cells across (the six sides of the cube round it, three by two).</summary>
        public VolumeRegion Ball(float size)
        {
            int side = (int)Math.Round(size * 0.8f * VolumeSheet.TexelsPerCell);
            return Take(side * 3, side * 2);
        }

        /// <summary>The sheet that holds every region taken so far, and the glints of the materials named (<see cref="VolumeSheet.Glints"/>).</summary>
        public VolumeSheet Sheet(string name, Action<SheetPainter> paint, params VolumeFamily[] glints)
        {
            var tiles = new (VolumeFamily, VolumeRegion, VolumeRegion)[glints.Length];
            for (int i = 0; i < glints.Length; i++)
            {
                const int Tile = SlingshotPhysicsFormLight.SheetTile;
                tiles[i] = (glints[i], Take(Tile, Tile), Take(Tile, Tile));
            }

            return new VolumeSheet(name, _width, (_y + _row + Gap + 3) / 4 * 4, paint, tiles);
        }
    }

    /// <summary>One texel being painted: its colour so far (sRGB, 0–1) and alpha, where it is in its region and, on a ball, which way it faces.</summary>
    public struct Texel
    {
        public float R, G, B, A;

        /// <summary>The place in the region: shares of it across and down.</summary>
        public float S, T;

        /// <summary>The place in cells of surface from the region's middle, right and down.</summary>
        public float X, Y;

        /// <summary>A ball's direction there (<see cref="SheetPainter.Ball"/>); on a region that wraps round a body a point on a circle as long round as the region, and the height, so noise by it meets itself at the seam.</summary>
        public float Dx, Dy, Dz;

        /// <summary>The colour toward another by a share.</summary>
        public void Mix(Rgba c, float share)
        {
            share = share < 0f ? 0f : share > 1f ? 1f : share;
            R += ((c.R / 255f) - R) * share;
            G += ((c.G / 255f) - G) * share;
            B += ((c.B / 255f) - B) * share;
        }

        /// <summary>Lighter (above 0, toward a warm white) or darker (below 0, deeper and more saturated) by a share.</summary>
        public void Light(float by)
        {
            if (by >= 0f)
            {
                R += (1f - R) * by;
                G += (0.985f - G) * by;
                B += (0.94f - B) * by;
                return;
            }

            float k = Math.Max(0f, 1f + by);
            R *= 1f - ((1f - k) * 0.78f);
            G *= k;
            B *= 1f - ((1f - k) * 1.02f);
        }

        public void Set(Rgba c)
        {
            R = c.R / 255f;
            G = c.G / 255f;
            B = c.B / 255f;
        }
    }

    public delegate void TexelPaint(ref Texel px);

    /// <summary>
    /// Paints a form's sheet (<see cref="VolumeSheet"/>) region by region: whole materials (<see cref="Wood"/>,
    /// <see cref="EndGrain"/>, <see cref="Clay"/>, <see cref="Porcelain"/>, <see cref="Tin"/>, <see cref="Enamel"/>,
    /// <see cref="Rubber"/>, <see cref="Wool"/>, <see cref="Stone"/>, <see cref="Brick"/>, <see cref="Moss"/>,
    /// <see cref="Apple"/>, <see cref="Honey"/>, <see cref="Jam"/>, <see cref="Cloth"/>…), marks on them (<see cref="Bands"/>,
    /// <see cref="Stamp"/>, <see cref="Crack"/>, <see cref="Drips"/>, <see cref="Nail"/>, <see cref="Wear"/>…), or any
    /// <see cref="Each"/> texel by hand. A colour painted is the colour the surface shows turned to the viewer (the light is added
    /// when it is drawn). Engine-free; the same sheet always paints the same bytes: a big region's rows are painted on several cores
    /// (<see cref="UiRaster.ParallelRows"/>), so a texel's paint depends on that texel alone and keeps nothing between them.
    /// </summary>
    public sealed class SheetPainter
    {
        /// <summary>How much brighter than painted a picture is kept: a surface facing the light shows it whole, one facing the viewer as painted.</summary>
        public const float Exposure = 1.14f;

        private const int Bleed = 2;
        private const float PerCell = VolumeSheet.TexelsPerCell;
        private readonly int _w, _h;
        private readonly float[] _r, _g, _b, _a;

        public SheetPainter(int width, int height)
        {
            _w = width;
            _h = height;
            int n = width * height;
            _r = new float[n];
            _g = new float[n];
            _b = new float[n];
            _a = new float[n];
            Array.Fill(_r, 1f);
            Array.Fill(_g, 1f);
            Array.Fill(_b, 1f);
            Array.Fill(_a, 1f);
        }

        /// <summary>A colour as a picture keeps it: brighter by the exposure, its lights rolled off softly toward white.</summary>
        public static Rgba Expose(Rgba c)
        {
            float gain = Gain(Math.Max(c.R, Math.Max(c.G, c.B)) / 255f);
            return new Rgba(SlingshotPhysicsMatcaps.B8(c.R / 255f * gain), SlingshotPhysicsMatcaps.B8(c.G / 255f * gain), SlingshotPhysicsMatcaps.B8(c.B / 255f * gain), c.A);
        }

        /// <summary>The gain of a colour whose strongest channel is <paramref name="most"/>: all three take it, so a light orange never turns yellow.</summary>
        private static float Gain(float most) => most < 1e-4f ? Exposure : Exposed(most) / most;

        private static float Exposed(float c)
        {
            float x = c * Exposure;
            return x < 0.86f ? Math.Max(0f, x) : 0.86f + (0.14f * (1f - MathF.Exp(-(x - 0.86f) / 0.14f)));
        }

        internal byte[] Bytes()
        {
            var bytes = new byte[_w * _h * 4];
            for (int i = 0; i < _r.Length; i++)
            {
                bool plain = i % _w < VolumeSheet.PlainSize && i / _w < VolumeSheet.PlainSize;
                float gain = Gain(Math.Max(_r[i], Math.Max(_g[i], _b[i])));
                bytes[i * 4] = plain ? (byte)255 : SlingshotPhysicsMatcaps.B8(_r[i] * gain);
                bytes[(i * 4) + 1] = plain ? (byte)255 : SlingshotPhysicsMatcaps.B8(_g[i] * gain);
                bytes[(i * 4) + 2] = plain ? (byte)255 : SlingshotPhysicsMatcaps.B8(_b[i] * gain);
                bytes[(i * 4) + 3] = plain ? (byte)255 : SlingshotPhysicsMatcaps.B8(_a[i]);
            }

            return bytes;
        }

        // ---- Any texel ----

        /// <summary>Paints every texel of a region by hand (and a hair past its edges, so they stay clean); <see cref="Texel"/> says where it is.</summary>
        public void Each(VolumeRegion region, TexelPaint paint) =>
            Each(region, -Bleed, -Bleed, region.Width + Bleed, region.Height + Bleed, paint);

        /// <summary>Only the texels about a small mark: within <paramref name="reach"/> cells of a place in the region (cells from its middle).</summary>
        private void Around(VolumeRegion region, float cx, float cy, float reach, TexelPaint paint)
        {
            float x = (cx * PerCell) + (region.Width / 2f), y = (cy * PerCell) + (region.Height / 2f), far = (reach * PerCell) + 1f;
            Each(region, Math.Max(-Bleed, (int)MathF.Floor(x - far)), Math.Max(-Bleed, (int)MathF.Floor(y - far)), Math.Min(region.Width + Bleed, (int)MathF.Ceiling(x + far) + 1), Math.Min(region.Height + Bleed, (int)MathF.Ceiling(y + far) + 1), paint);
        }

        private void Each(VolumeRegion region, int x0, int y0, int x1, int y1, TexelPaint paint)
        {
            float round = region.Width / PerCell / (2f * MathF.PI);
            UiRaster.Rows(Math.Max(0, x1 - x0), Math.Max(0, y1 - y0), row =>
            {
                int y = y0 + row, py = region.Y + y;
                if (py < 0 || py >= _h)
                {
                    return;
                }

                Texel px = default;
                for (int x = x0; x < x1; x++)
                {
                    int qx = region.X + x;
                    if (qx < 0 || qx >= _w)
                    {
                        continue;
                    }

                    int at = (py * _w) + qx;
                    px.S = (x + 0.5f) / region.Width;
                    px.T = (y + 0.5f) / region.Height;
                    px.X = (x + 0.5f - (region.Width / 2f)) / PerCell;
                    px.Y = (y + 0.5f - (region.Height / 2f)) / PerCell;
                    float a = px.S * 2f * MathF.PI;
                    px.Dx = MathF.Cos(a) * round;
                    px.Dz = MathF.Sin(a) * round;
                    px.Dy = px.Y;
                    Load(at, ref px);
                    paint(ref px);
                    Store(at, px);
                }
            });
        }

        /// <summary>Paints a ball's six sides (<see cref="VolumeModelBuilder.Ball"/>), each texel by the direction it faces (<see cref="Texel.Dx"/>…; y up, the front −z).</summary>
        public void Ball(VolumeRegion region, TexelPaint paint)
        {
            // Every side is the same size: their rows are one picture's.
            VolumeRegion one = region.Part(0f, 0f, 1f / 3f, 0.5f);
            UiRaster.Rows(one.Width, 6 * one.Height, row =>
            {
                int f = row / one.Height, y = row % one.Height;
                VolumeRegion side = region.Part((f % 3) / 3f, (f / 3) / 2f, ((f % 3) + 1) / 3f, ((f / 3) + 1) / 2f);
                int qy = side.Y + y;
                if (qy >= _h)
                {
                    return;
                }

                Texel px = default;
                for (int x = 0; x < one.Width; x++)
                {
                    int qx = side.X + x;
                    if (qx >= _w)
                    {
                        continue;
                    }

                    px.S = x / (float)Math.Max(1, one.Width - 1);
                    px.T = y / (float)Math.Max(1, one.Height - 1);
                    VolumeModelBuilder.CubeDirection(f, px.S, px.T, out px.Dx, out px.Dy, out px.Dz);
                    px.X = px.S;
                    px.Y = px.T;
                    int at = (qy * _w) + qx;
                    Load(at, ref px);
                    paint(ref px);
                    Store(at, px);
                }
            });
        }

        private void Load(int at, ref Texel px)
        {
            px.R = _r[at];
            px.G = _g[at];
            px.B = _b[at];
            px.A = _a[at];
        }

        private void Store(int at, in Texel px)
        {
            _r[at] = px.R < 0f ? 0f : px.R > 1f ? 1f : px.R;
            _g[at] = px.G < 0f ? 0f : px.G > 1f ? 1f : px.G;
            _b[at] = px.B < 0f ? 0f : px.B > 1f ? 1f : px.B;
            _a[at] = px.A < 0f ? 0f : px.A > 1f ? 1f : px.A;
        }

        public void Fill(VolumeRegion region, Rgba color) => Each(region, (ref Texel px) =>
        {
            px.Set(color);
            px.A = color.A / 255f;
        });

        /// <summary>A colour down the region from its top to its bottom.</summary>
        public void Gradient(VolumeRegion region, Rgba top, Rgba bottom) => Each(region, (ref Texel px) =>
        {
            px.Set(top);
            px.Mix(bottom, px.T);
        });

        // ---- Wood ----

        /// <summary>
        /// A sawn board along the region's length (its longer side): growth rings cut along as long wavy lines that arch round a
        /// knot or two, fine fibres, dark pores, a warmer and a cooler plank tone, its long edges worn lighter.
        /// </summary>
        public void Wood(VolumeRegion region, Rgba color, int seed, float knots = 1f, float contrast = 1f, float worn = 1f)
        {
            bool upright = region.Height > region.Width;
            Rgba late = SlingshotPhysicsMatcaps.Tone(color, 0.7f, 0.12f, -6f), early = SlingshotPhysicsMatcaps.Tone(color, 1.12f, -0.06f, 3f), deep = SlingshotPhysicsMatcaps.Tone(color, 0.46f, 0.12f, -8f);
            float length = Math.Max(region.Width, region.Height) / PerCell, breadth = Math.Min(region.Width, region.Height) / PerCell;
            int count = (int)MathF.Round(knots * length * breadth * 2.4f);
            count = knots > 0f ? Math.Max(1, Math.Min(5, count)) : 0;
            var knot = new (float X, float Y, float R)[count];
            for (int i = 0; i < count; i++)
            {
                knot[i] = ((VolumeModelBuilder.Rand(seed, (i * 3) + 1) - 0.5f) * length * 0.92f, (VolumeModelBuilder.Rand(seed, (i * 3) + 2) - 0.5f) * breadth * 0.8f, 0.018f + (0.026f * VolumeModelBuilder.Rand(seed, (i * 3) + 3)));
            }

            Each(region, (ref Texel px) =>
            {
                float x = upright ? px.Y : px.X, y = upright ? px.X : px.Y, edge = upright ? Math.Min(px.S, 1f - px.S) * breadth : Math.Min(px.T, 1f - px.T) * breadth;
                float wobble = 0.05f * Noise.Fbm(x * 0.9f, y * 2f, seed * 0.37f, seed, 3);
                float ring = (y + wobble) * 13f, core = 0f, halo = 0f;
                foreach ((float kx, float ky, float kr) in knot)
                {
                    // The rings part round a knot and close again along the grain.
                    float dx = (x - kx) / 2.6f, dy = y - ky, d = MathF.Sqrt((dx * dx) + (dy * dy));
                    ring += Math.Sign(dy) * 2.6f * MathF.Exp(-d * d / (kr * kr * 9f));
                    float oval = MathF.Sqrt((((x - kx) / 1.5f) * ((x - kx) / 1.5f)) + (dy * dy)) + (0.006f * Noise.Value(x * 40f, y * 40f, 3f, seed));
                    core = Math.Max(core, Smooth(kr, kr * 0.72f, oval));
                    halo = Math.Max(halo, Smooth(kr * 2.1f, kr * 0.9f, oval));
                }

                float r = ring + (0.5f * Noise.Fbm(x * 1.6f, y * 7f, 5f, seed + 3, 2));
                float saw = r - MathF.Floor(r), late1 = Smooth(0.35f, 0.92f, saw) * Smooth(1f, 0.95f, saw);
                float fibre = Noise.Fbm(x * 7f, y * 95f, 1f, seed + 9, 3), broad = Noise.Fbm(x * 0.7f, y * 5f, 9f, seed + 17, 2);
                float pore = Smooth(0.5f, 0.8f, Noise.Value(x * 16f, y * 150f, 2f, seed + 23)) * Smooth(-0.1f, 0.4f, Noise.Value(x * 3f, y * 9f, 4f, seed + 29));
                px.Set(color);
                px.A = 1f;
                px.Mix(early, Smooth(-0.1f, 0.8f, broad) * 0.55f * contrast);
                px.Mix(late, late1 * (0.42f + (0.2f * broad)) * contrast);
                px.Light(fibre * 0.13f * contrast);
                px.Mix(deep, pore * 0.34f * contrast);
                px.Mix(late, halo * 0.5f);
                px.Mix(deep, core * 0.85f);
                if (worn > 0f)
                {
                    float rough = 0.014f + (0.012f * Noise.Value(x * 14f, y * 3f, 8f, seed + 31));
                    px.Light(worn * 0.26f * Smooth(rough * 1.5f, rough * 0.4f, edge));
                    px.Light(-worn * 0.12f * Smooth(rough * 3.4f, rough * 1.6f, edge) * Smooth(rough * 1.2f, rough * 2f, edge));
                }
            });
        }

        /// <summary>A sawn end: rings round a heart off to one side, fine rays, a check or two, darker than the board.</summary>
        public void EndGrain(VolumeRegion region, Rgba color, int seed)
        {
            Rgba face = SlingshotPhysicsMatcaps.Tone(color, 0.9f, 0.08f, -4f), late = SlingshotPhysicsMatcaps.Tone(color, 0.6f, 0.14f, -8f), deep = SlingshotPhysicsMatcaps.Tone(color, 0.4f, 0.12f, -8f);
            float hx = (VolumeModelBuilder.Rand(seed, 1) - 0.5f) * 0.25f, hy = 0.03f + (0.16f * VolumeModelBuilder.Rand(seed, 2)), crack = VolumeModelBuilder.Rand(seed, 3) * 6.28f;
            Each(region, (ref Texel px) =>
            {
                float dx = px.X - hx, dy = px.Y - hy, d = MathF.Sqrt((dx * dx) + (dy * dy)), a = MathF.Atan2(dy, dx);
                float r = (d + (0.012f * Noise.Fbm(px.X * 9f, px.Y * 9f, 2f, seed, 3))) * 26f, saw = r - MathF.Floor(r);
                px.Set(face);
                px.A = 1f;
                px.Mix(late, Smooth(0.3f, 0.95f, saw) * Smooth(1f, 0.96f, saw) * 0.62f);
                px.Light(0.09f * Noise.Fbm(a * 24f, d * 3f, 4f, seed + 5, 2));
                float off = MathF.Abs(MathF.Sin((a - crack) / 2f)) * d;
                px.Mix(deep, 0.75f * Smooth(0.006f, 0.002f, off + (0.003f * Noise.Value(d * 50f, 1f, 1f, seed))) * Smooth(0.3f, 0.05f, d));
                Edge(ref px, region, 0.012f, 0.14f);
            });
        }

        // ---- Clay, porcelain ----

        /// <summary>Fired clay on a body it goes round: a mottled red, the potter's lines round it, a chalky bloom toward its foot and in patches, pores and specks.</summary>
        public void Clay(VolumeRegion region, Rgba color, int seed, float bloom = 1f)
        {
            Rgba chalk = SlingshotPhysicsMatcaps.Tone(color, 1.3f, -0.34f, 6f), burnt = SlingshotPhysicsMatcaps.Tone(color, 0.72f, 0.1f, -6f);
            Each(region, (ref Texel px) =>
            {
                float m = Noise.Fbm(px.Dx * 5f, px.Dy * 5f, px.Dz * 5f, seed, 4), fine = Noise.Fbm(px.Dx * 34f, px.Dy * 34f, px.Dz * 34f, seed + 5, 2);
                float line = MathF.Sin((px.Y * 120f) + (2f * Noise.Value(px.Dx * 3f, px.Y * 5f, px.Dz * 3f, seed + 7)));
                px.Set(color);
                px.A = 1f;
                px.Mix(burnt, Smooth(0.05f, 0.7f, -m) * 0.45f);
                px.Light((fine * 0.07f) + (line * 0.022f));
                float dust = Smooth(0.1f, 0.62f, Noise.Fbm(px.Dx * 3.2f, px.Dy * 6f, px.Dz * 3.2f, seed + 11, 4) + (0.55f * Smooth(0.45f, 1f, px.T)) - 0.12f);
                px.Mix(chalk, dust * 0.5f * bloom);
                Pores(ref px, seed + 13, 30f, 0.07f, 0.26f);
            });
        }

        /// <summary>Glazed porcelain: a milky white, a breath of blue where the glaze lies thick at its foot, a few pinholes.</summary>
        public void Porcelain(VolumeRegion region, Rgba color, int seed)
        {
            Each(region, (ref Texel px) =>
            {
                px.Set(color);
                px.A = 1f;
                px.Mix(C.MinigamePorcelainCool, 0.05f + (0.05f * Noise.Fbm(px.Dx * 4f, px.Dy * 4f, px.Dz * 4f, seed, 3)) + (0.13f * Smooth(0.82f, 1f, px.T)));
                Pores(ref px, seed + 5, 11f, 0.13f, 0.12f);
            });
        }

        /// <summary>Painted bands round the region: each from and to a share of its height, its edge a brush's (a hair uneven, its paint pooled darker along both edges).</summary>
        public void Bands(VolumeRegion region, int seed, params (float From, float To, Rgba Color)[] bands)
        {
            float height = region.Height / PerCell;
            Each(region, (ref Texel px) =>
            {
                for (int i = 0; i < bands.Length; i++)
                {
                    (float from, float to, Rgba color) = bands[i];
                    float wave = 0.0045f * Noise.Fbm(px.Dx * 9f, i * 3f, px.Dz * 9f, seed + i, 2);
                    float d = Math.Min((px.T * height) - (from * height) + wave, (to * height) - (px.T * height) + wave);
                    float cover = Smooth(-0.003f, 0.003f, d) * (color.A / 255f);
                    if (cover <= 0f)
                    {
                        continue;
                    }

                    px.Mix(SlingshotPhysicsMatcaps.Tone(color, 1f - (0.18f * Smooth(0.013f, 0.002f, d)), 0f).WithAlpha(1f), cover);
                    px.Light(0.05f * Noise.Fbm(px.Dx * 12f, px.Y * 26f, px.Dz * 12f, seed + 31 + i, 2));
                }
            });
        }

        /// <summary>
        /// A shape (x, y pairs round 0, y up) painted at a share of the region, <paramref name="scale"/> cells a unit, turned: a
        /// brushed mark, a little darker at its edge; with <paramref name="line"/> only its outline, so many cells wide.
        /// </summary>
        public void Stamp(VolumeRegion region, float[] shape, float s, float t, float scale, float turn, Rgba color, float line = 0f, float soft = 0.004f)
        {
            float cx = (s - 0.5f) * region.Width / PerCell, cy = (t - 0.5f) * region.Height / PerCell, cos = MathF.Cos(turn), sin = MathF.Sin(turn), reach = 0f;
            for (int i = 0; i < shape.Length; i += 2)
            {
                reach = Math.Max(reach, (shape[i] * shape[i]) + (shape[i + 1] * shape[i + 1]));
            }

            reach = (MathF.Sqrt(reach) * scale) + 0.02f;
            Around(region, cx, cy, reach, (ref Texel px) =>
            {
                float dx = px.X - cx, dy = -(px.Y - cy);
                if (Math.Abs(dx) > reach || Math.Abs(dy) > reach)
                {
                    return;
                }

                float x = ((dx * cos) + (dy * sin)) / scale, y = ((-dx * sin) + (dy * cos)) / scale;
                float d = Distance(shape, x, y) * scale;
                float cover = line > 0f ? Smooth(soft, -soft, Math.Abs(d) - (line / 2f)) : Smooth(soft, -soft, d);
                if (cover > 0f)
                {
                    px.Mix(line > 0f ? color : SlingshotPhysicsMatcaps.Tone(color, 1f - (0.14f * Smooth(-0.018f, -0.002f, d))), cover * color.A / 255f);
                }
            });
        }

        /// <summary>The distance from (x, y) to a closed polygon, below 0 inside.</summary>
        internal static float Distance(float[] p, float x, float y)
        {
            int n = p.Length / 2;
            float best = float.MaxValue;
            bool inside = false;
            for (int i = 0, j = n - 1; i < n; j = i++)
            {
                float ax = p[j * 2], ay = p[(j * 2) + 1], bx = p[i * 2], by = p[(i * 2) + 1];
                float ex = bx - ax, ey = by - ay, l = (ex * ex) + (ey * ey), t = l < 1e-12f ? 0f : Math.Max(0f, Math.Min(1f, (((x - ax) * ex) + ((y - ay) * ey)) / l));
                float dx = x - (ax + (ex * t)), dy = y - (ay + (ey * t));
                best = Math.Min(best, (dx * dx) + (dy * dy));
                if ((ay > y) != (by > y) && x < ax + ((y - ay) / (by - ay) * ex))
                {
                    inside = !inside;
                }
            }

            float d = MathF.Sqrt(best);
            return inside ? -d : d;
        }

        // ---- Metal, enamel, rubber ----

        /// <summary>Tin: a cool grey with a brushed grain round it, the spangle of its zinc (<paramref name="spangle"/>), fine scratches, its rims rubbed bright.</summary>
        public void Tin(VolumeRegion region, Rgba color, int seed, float spangle = 0f, float worn = 1f)
        {
            Each(region, (ref Texel px) =>
            {
                px.Set(color);
                px.A = 1f;
                px.Light(0.07f * Noise.Fbm(px.Dx * 2.5f, px.Y * 110f, px.Dz * 2.5f, seed, 3));
                px.Light(0.06f * Noise.Fbm(px.Dx * 5f, px.Dy * 5f, px.Dz * 5f, seed + 3, 3));
                if (spangle > 0f)
                {
                    Noise.Cells(px.Dx * 13f, px.Dy * 13f, px.Dz * 13f, seed + 9, out float near, out float next, out float id);
                    px.Light(spangle * ((0.2f * (id - 0.5f)) + (0.1f * Smooth(0.08f, 0f, next - near))));
                }

                Scratches(ref px, seed + 21, 0.35f);
                Edge(ref px, region, 0.02f, 0.3f * worn, false);
            });
        }

        /// <summary>Enamel or paint over tin: an even colour with a hair of orange peel, scuffs, and chips along its top and bottom edges that show the dark iron with a light rim.</summary>
        public void Enamel(VolumeRegion region, Rgba color, int seed, float chips = 1f)
        {
            Rgba iron = SlingshotPhysicsMatcaps.Tone(C.MinigameStoneCool, 0.7f, -0.25f);
            float height = region.Height / PerCell;
            Each(region, (ref Texel px) =>
            {
                px.Set(color);
                px.A = 1f;
                px.Light((0.035f * Noise.Fbm(px.Dx * 40f, px.Dy * 40f, px.Dz * 40f, seed, 2)) + (0.05f * Noise.Fbm(px.Dx * 3f, px.Dy * 3f, px.Dz * 3f, seed + 2, 2)));
                Scratches(ref px, seed + 5, 0.22f);
                if (chips > 0f)
                {
                    float edge = Math.Min(px.T, 1f - px.T) * height, n = Noise.Fbm(px.Dx * 13f, px.Dy * 16f, px.Dz * 13f, seed + 7, 3);
                    float c = n - 0.24f - (edge * 5.5f) + (0.12f * chips);
                    px.Light(0.4f * Smooth(-0.05f, 0f, c) * Smooth(0.07f, 0.02f, c));
                    px.Mix(iron, Smooth(0.02f, 0.06f, c));
                }
            });
        }

        /// <summary>Rubber: an even matte colour, faintly cloudy, scuffed lighter in patches, a mould's seam down its middle if asked for.</summary>
        public void Rubber(VolumeRegion region, Rgba color, int seed, float scuffs = 1f, bool seam = false)
        {
            Each(region, (ref Texel px) =>
            {
                px.Set(color);
                px.A = 1f;
                px.Light((0.09f * Noise.Fbm(px.X * 4f, px.Y * 4f, 1f, seed, 3)) + (0.03f * Noise.Fbm(px.X * 60f, px.Y * 60f, 2f, seed + 1, 2)));
                float scuff = Smooth(0.3f, 0.75f, Noise.Fbm(px.X * 6f, px.Y * 6f, 4f, seed + 3, 3)) * Smooth(-0.1f, 0.6f, Noise.Value(px.X * 50f, px.Y * 14f, 2f, seed + 5));
                px.Light(0.16f * scuff * scuffs);
                if (seam)
                {
                    px.Light(0.18f * Smooth(0.007f, 0.002f, Math.Abs(px.X)));
                    px.Light(-0.14f * Smooth(0.007f, 0.002f, Math.Abs(px.X - 0.009f)));
                }
            });
        }

        // ---- Stone, brick, moss ----

        /// <summary>
        /// A river stone, by direction (a ball's region): grey with warm and blue clouds, a pale vein or two, dark and light
        /// speckles; with <paramref name="moss"/> a cushion over its top, from that height up (above 1: none).
        /// </summary>
        public void Stone(VolumeRegion region, Rgba color, int seed, float veins = 1f, float moss = 2f, Rgba? mossColor = null)
        {
            Ball(region, (ref Texel px) =>
            {
                StoneTexel(ref px, px.Dx, px.Dy, px.Dz, color, seed, veins);
                float line = px.Dy - moss + (0.22f * Noise.Fbm(px.Dx * 5f, px.Dy * 5f, px.Dz * 5f, seed + 41, 3));
                if (line > -0.12f)
                {
                    px.Light(-0.28f * Smooth(-0.12f, 0f, line));
                    if (line > 0f)
                    {
                        MossTexel(ref px, px.Dx * 1.1f, px.Dy * 1.1f, px.Dz * 1.1f, mossColor ?? C.StoneMoss, seed + 43, Smooth(0f, 0.05f, line), line);
                    }
                }
            });
        }

        /// <summary>A hewn block's face: the stone's clouds and speckles, its pits, chiselled a little, its edges worn light and grimy beside them.</summary>
        public void Masonry(VolumeRegion region, Rgba color, int seed, float veins = 0.3f)
        {
            Each(region, (ref Texel px) =>
            {
                StoneTexel(ref px, px.X * 1.7f, px.Y * 1.7f, seed * 0.71f, color, seed, veins);
                Pores(ref px, seed + 13, 9f, 0.42f, 0.34f);
                Pores(ref px, seed + 19, 24f, 0.28f, 0.26f);
                Edge(ref px, region, 0.02f, 0.2f);
            });
        }

        private static void StoneTexel(ref Texel px, float x, float y, float z, Rgba color, int seed, float veins)
        {
            float cloud = Noise.Fbm(x * 1.9f, y * 1.9f, z * 1.9f, seed, 4), fine = Noise.Fbm(x * 13f, y * 13f, z * 13f, seed + 5, 3);
            px.Set(color);
            px.A = 1f;
            px.Mix(C.MinigameStoneWarm, Smooth(0.05f, 0.75f, cloud) * 0.34f);
            px.Mix(C.MinigameStoneCool, Smooth(0.05f, 0.75f, -cloud) * 0.2f);
            px.Light(fine * 0.1f);
            if (veins > 0f)
            {
                float v = Math.Abs(Noise.Fbm((x * 0.8f) + 4f, (y * 1.5f) + (0.5f * x), z * 0.8f, seed + 11, 3));
                px.Light(veins * 0.42f * Smooth(0.035f, 0.004f, v) * Smooth(-0.2f, 0.35f, cloud + (0.4f * fine)));
            }

            Noise.Cells(x * 17f, y * 17f, z * 17f, seed + 17, out float near, out _, out float id);
            float dot = Smooth(0.2f, 0.1f, near - (0.13f * id));
            px.Light(id > 0.62f ? 0.26f * dot : id < 0.36f ? -0.3f * dot : 0f);
        }

        /// <summary>
        /// Brick, on any of its faces: fired red with darker and paler patches, coarse grit and pores, its edges chipped pale and
        /// old mortar dusted over it, thicker toward its edges.
        /// </summary>
        public void Brick(VolumeRegion region, Rgba color, int seed, float mortar = 1f)
        {
            Rgba dark = SlingshotPhysicsMatcaps.Tone(color, 0.62f, 0.02f, -4f), pale = SlingshotPhysicsMatcaps.Tone(color, 1.24f, -0.16f, 7f), dust = C.StoneFace.Mix(C.CreamTop, 0.3f);
            float w = region.Width / PerCell, h = region.Height / PerCell;
            Each(region, (ref Texel px) =>
            {
                float big = Noise.Fbm(px.X * 3.4f, px.Y * 4f, seed * 0.7f, seed, 3), fine = Noise.Fbm(px.X * 28f, px.Y * 28f, 2f, seed + 5, 3);
                px.Set(color);
                px.A = 1f;
                px.Mix(dark, Smooth(0.08f, 0.7f, -big) * 0.6f);
                px.Mix(pale, Smooth(0.1f, 0.75f, big) * 0.3f);
                px.Light(fine * 0.12f);
                Noise.Cells(px.X * 26f, px.Y * 26f, 3f, seed + 9, out float near, out _, out float id);
                float grain = Smooth(0.3f, 0.16f, near);
                px.Light(id > 0.72f ? 0.22f * grain : id < 0.3f ? -0.36f * grain : 0f);
                float edge = Math.Min(Math.Min(px.S, 1f - px.S) * w, Math.Min(px.T, 1f - px.T) * h);
                float chip = (0.03f * Smooth(-0.1f, 0.7f, Noise.Fbm(px.X * 11f, px.Y * 11f, 7f, seed + 15, 3))) + 0.004f;
                px.Mix(pale, 0.55f * Smooth(chip + 0.004f, chip - 0.004f, edge));
                px.Light(-0.22f * Smooth(chip + 0.018f, chip + 0.003f, edge) * Smooth(chip - 0.002f, chip + 0.004f, edge));
                if (mortar > 0f)
                {
                    float d = Noise.Fbm(px.X * 7f, px.Y * 8f, 11f, seed + 21, 4) + (0.55f * Smooth(0.09f, 0f, edge)) - 0.2f;
                    px.Mix(dust, mortar * 0.34f * Smooth(0.12f, 0.6f, d) * Smooth(-0.5f, 0.3f, fine));
                }
            });
        }

        /// <summary>Moss over a flat region: cushions of short tufts, each lit from its upper left, dark between them, a few pale tips.</summary>
        public void Moss(VolumeRegion region, Rgba color, int seed) => Each(region, (ref Texel px) =>
        {
            px.A = 1f;
            MossTexel(ref px, px.X * 1.6f, px.Y * 1.6f, seed * 0.31f, color, seed, 1f, 1f);
        });

        /// <summary>
        /// Moss hanging over the top edge of a region (a slab's side): from its top edge down to about <paramref name="reach"/>
        /// cells, in uneven tongues with a shadow under them.
        /// </summary>
        public void MossFringe(VolumeRegion region, Rgba color, int seed, float reach)
        {
            float height = region.Height / PerCell;
            Each(region, (ref Texel px) =>
            {
                float down = px.T * height;
                float hang = reach * (0.55f + (0.75f * Noise.Fbm(px.X * 6f, 1f, seed, seed, 3)) + (0.28f * MathF.Abs(MathF.Sin(px.X * 34f))));
                float line = hang - down;
                px.Light(-0.38f * Smooth(-0.045f, 0f, line) * Smooth(0.004f, 0f, line));
                if (line > 0f)
                {
                    MossTexel(ref px, px.X * 1.6f, px.Y * 1.6f, seed * 0.31f, color, seed, Smooth(0f, 0.012f, line), line * 8f);
                }
            });
        }

        private static void MossTexel(ref Texel px, float x, float y, float z, Rgba color, int seed, float cover, float thick)
        {
            // A height of cushions, clumps and short blades leaning this way and that, lit from the upper left: what rises toward
            // the light is bright, what falls from it dark, the hollows deep.
            float cushion = Noise.Fbm(x * 4.5f, y * 4.5f, z * 4.5f, seed, 3), here = Height(x, y, z), toward = Height(x - 0.012f, y - 0.018f, z);
            float relief = here - toward;
            Rgba deep = SlingshotPhysicsMatcaps.Tone(color, 0.5f, 0.1f, 14f), bright = SlingshotPhysicsMatcaps.Tone(color, 1.3f, -0.06f, -16f);
            var moss = new Texel();
            moss.Set(color);
            moss.Mix(bright, Smooth(-0.1f, 0.6f, cushion) * 0.4f);
            moss.Mix(deep, Smooth(0f, 0.6f, -cushion) * 0.4f);
            moss.Mix(deep, Smooth(0.05f, 0.5f, -here) * 0.6f);
            moss.Mix(bright, Smooth(0.06f, 0.42f, relief) * 0.8f);
            moss.Mix(deep, Smooth(0.06f, 0.5f, -relief) * 0.55f);
            moss.Light(-0.22f * Smooth(0.16f, 0f, thick));

            float Height(float hx, float hy, float hz)
            {
                // Blades standing, leaning left and leaning right, in patches of each.
                float patch = Noise.Value(hx * 7f, hy * 7f, hz * 7f, seed + 61);
                float up = Noise.Value(hx * 60f, hy * 24f, hz * 44f, seed + 5), left = Noise.Value((hx + (0.8f * hy)) * 48f, (hy - (0.8f * hx)) * 19f, hz * 44f, seed + 6), right = Noise.Value((hx - (0.8f * hy)) * 48f, (hy + (0.8f * hx)) * 19f, hz * 44f, seed + 8);
                float blade = patch > 0f ? up + ((left - up) * Smooth(0.05f, 0.3f, patch)) : up + ((right - up) * Smooth(0.05f, 0.3f, -patch));
                return (0.42f * Noise.Fbm(hx * 13f, hy * 13f, hz * 13f, seed + 7, 2)) + (0.5f * blade) + (0.2f * Noise.Value(hx * 90f, hy * 60f, hz * 90f, seed + 9));
            }

            px.R += (moss.R - px.R) * cover;
            px.G += (moss.G - px.G) * cover;
            px.B += (moss.B - px.B) * cover;
        }

        // ---- Wool, cloth, rope ----

        /// <summary>
        /// Yarn wound into a ball (its region a ball's): windings in several directions laid over one another, each a band of
        /// strands with a twist in them, dark where one band dives under the next.
        /// </summary>
        public void Wool(VolumeRegion region, Rgba color, int seed, int windings = 10, float strands = 15f)
        {
            var axis = new (float X, float Y, float Z, float Offset, float Half, float Tone)[windings];
            for (int i = 0; i < windings; i++)
            {
                float y = (VolumeModelBuilder.Rand(seed, (i * 5) + 1) * 2f) - 1f, a = VolumeModelBuilder.Rand(seed, (i * 5) + 2) * 6.2832f, r = MathF.Sqrt(Math.Max(0f, 1f - (y * y)));
                axis[i] = (r * MathF.Cos(a), y, r * MathF.Sin(a), (VolumeModelBuilder.Rand(seed, (i * 5) + 3) - 0.5f) * 0.7f, 0.17f + (0.13f * VolumeModelBuilder.Rand(seed, (i * 5) + 4)), (VolumeModelBuilder.Rand(seed, (i * 5) + 5) - 0.5f) * 0.12f);
            }

            Rgba deep = SlingshotPhysicsMatcaps.Tone(color, 0.5f, 0.12f, -6f);
            Ball(region, (ref Texel px) =>
            {
                px.Set(color);
                px.A = 1f;
                int top = -1;
                float across = 0f, edge = 1f, shadow = 1f;
                for (int i = windings - 1; i >= 0; i--)
                {
                    (float ax, float ay, float az, float offset, float half, _) = axis[i];
                    float lat = (px.Dx * ax) + (px.Dy * ay) + (px.Dz * az) - offset, d = half - Math.Abs(lat);
                    if (d > 0f || i == 0)
                    {
                        top = i;
                        across = lat;
                        edge = i == 0 ? 1f : d;
                        break;
                    }

                    // Beside a winding over it, in its shade.
                    shadow = Math.Min(shadow, Smooth(0f, 0.07f, -d));
                }

                (float bx, float by, float bz, _, _, float tone) = axis[top];
                float around = MathF.Atan2((px.Dx * by) - (px.Dy * bx) + (0.3f * px.Dz), (px.Dz * by) - (px.Dy * bz) + (0.3f * px.Dx) + 1e-4f);
                float strand = (across * strands) + (0.25f * Noise.Value(px.Dx * 5f, px.Dy * 5f, px.Dz * 5f, seed + top)), f = strand - MathF.Floor(strand);
                float round = MathF.Sin(f * MathF.PI), twist = MathF.Sin(((around * 30f) + (f * 5f)) * 2f);
                px.Light(tone + (0.05f * Noise.Fbm(px.Dx * 4f, px.Dy * 4f, px.Dz * 4f, seed + 77, 2)));
                px.Mix(deep, 0.7f * Smooth(0.5f, 0.02f, round));
                px.Light(0.2f * Smooth(0.6f, 1f, round) * (0.75f + (0.45f * twist)));
                px.Light(-0.09f * Smooth(0.2f, -0.9f, twist) * round);
                px.Mix(deep, 0.66f * (1f - shadow));
                px.Light(0.1f * Smooth(0.05f, 0.012f, edge));
            });
        }

        /// <summary>Woven cloth in two colours (gingham over so many checks a cell; the same colour twice: plain linen), its threads showing.</summary>
        public void Cloth(VolumeRegion region, Rgba color, Rgba check, int seed, float checks = 8f)
        {
            Each(region, (ref Texel px) =>
            {
                float u = px.X * checks, v = px.Y * checks;
                bool a = u - (2f * MathF.Floor(u / 2f)) < 1f, b = v - (2f * MathF.Floor(v / 2f)) < 1f;
                px.Set(color);
                px.A = 1f;
                px.Mix(check, a && b ? 1f : a || b ? 0.5f : 0f);
                float thread = (MathF.Sin(px.X * 520f) * 0.05f) + (MathF.Sin(px.Y * 520f) * 0.05f);
                px.Light(thread + (0.05f * Noise.Fbm(px.X * 12f, px.Y * 12f, 1f, seed, 2)));
            });
        }

        /// <summary>A twisted rope or cord along the region: its strands lying aslant.</summary>
        public void Rope(VolumeRegion region, Rgba color, int seed, float turns = 14f)
        {
            Rgba deep = SlingshotPhysicsMatcaps.Tone(color, 0.5f, 0.12f, -8f);
            bool upright = region.Height > region.Width;
            Each(region, (ref Texel px) =>
            {
                float along = upright ? px.Y : px.X, across = upright ? px.S : px.T;
                float k = (along * turns) + (across * 3f), f = k - MathF.Floor(k), round = MathF.Sin(f * MathF.PI);
                px.Set(color);
                px.A = 1f;
                px.Mix(deep, 0.7f * Smooth(0.55f, 0.05f, round));
                px.Light((0.16f * Smooth(0.6f, 1f, round)) + (0.1f * Noise.Fbm(along * 30f, (across * 9f) + (k * 0.5f), 1f, seed, 2)));
            });
        }

        // ---- Food ----

        /// <summary>
        /// An apple's skin (a ball's region): red streaked down its sides over a warm yellow, greener in its dimple and paler where
        /// it lay in the shade, strewn with pale lenticels.
        /// </summary>
        public void Apple(VolumeRegion region, Rgba red, Rgba yellow, Rgba green, int seed)
        {
            Ball(region, (ref Texel px) =>
            {
                float lon = MathF.Atan2(px.Dz, px.Dx), flat = MathF.Sqrt((px.Dx * px.Dx) + (px.Dz * px.Dz));
                float cx = MathF.Cos(lon), cz = MathF.Sin(lon);
                float streak = Noise.Fbm(cx * 11f, px.Dy * 0.9f, cz * 11f, seed, 3), fine = Noise.Fbm(cx * 34f, px.Dy * 1.6f, cz * 34f, seed + 3, 2);
                float blush = Noise.Fbm(px.Dx * 1.3f, px.Dy * 1.1f, px.Dz * 1.3f, seed + 5, 2);
                float pole = Smooth(0.42f, 0.1f, flat);
                float ripe = 0.86f + (0.38f * blush) + (0.34f * streak) + (0.1f * fine) - (0.95f * pole);
                px.Set(yellow);
                px.A = 1f;
                px.Mix(red, Smooth(0.05f, 0.95f, ripe));
                px.Mix(SlingshotPhysicsMatcaps.Tone(red, 0.74f, 0.06f, -4f), 0.5f * Smooth(0.95f, 1.35f, ripe));
                px.Mix(green, px.Dy > 0f ? Smooth(0.34f, 0.08f, flat) * 0.8f : Smooth(0.2f, 0.05f, flat) * 0.7f);
                Noise.Cells(px.Dx * 9f, px.Dy * 9f, px.Dz * 9f, seed + 9, out float near, out _, out float id);
                px.Mix(yellow.Lighten(0.45f), 0.62f * Smooth(0.13f, 0.06f, near - (0.03f * id)));
            });
        }

        /// <summary>Jam or fruit in syrup through glass: deep at its rims, glowing in its middle, soft pieces and seeds hanging in it.</summary>
        public void Jam(VolumeRegion region, Rgba color, int seed, Rgba? seeds = null)
        {
            Rgba deep = SlingshotPhysicsMatcaps.Tone(color, 0.62f, 0.1f, -6f), glow = SlingshotPhysicsMatcaps.Tone(color, 1.3f, -0.1f, 8f);
            Each(region, (ref Texel px) =>
            {
                float n = Noise.Fbm(px.Dx * 6f, px.Dy * 6f, px.Dz * 6f, seed, 3);
                px.Set(color);
                px.A = 1f;
                px.Mix(glow, 0.5f * Smooth(-0.1f, 0.6f, n) * Smooth(0f, 0.25f, px.T));
                px.Mix(deep, (0.45f * Smooth(0.05f, 0.7f, -n)) + (0.3f * Smooth(0.7f, 1f, px.T)));
                Noise.Cells(px.Dx * 7f, px.Dy * 7f, px.Dz * 7f, seed + 5, out float near, out _, out float id);
                px.Mix(id > 0.5f ? deep : glow, 0.4f * Smooth(0.42f, 0.22f, near));
                if (seeds is { } s)
                {
                    Noise.Cells(px.Dx * 17f, px.Dy * 13f, px.Dz * 17f, seed + 11, out float seed0, out _, out float pick);
                    px.Mix(s, pick > 0.55f ? 0.7f * Smooth(0.16f, 0.09f, seed0) : 0f);
                }

                px.Light(0.3f * Smooth(0.03f, 0.006f, px.T));
            });
        }

        /// <summary>Honey or glaze run down from the region's top edge: uneven tongues with a round bead at each end, glowing thin and dark thick, a light on each and a shade under it.</summary>
        public void Drips(VolumeRegion region, Rgba color, int seed, float reach, int count)
        {
            float height = region.Height / PerCell, width = region.Width / PerCell;
            Rgba deep = SlingshotPhysicsMatcaps.Tone(color, 0.72f, 0.08f, -8f), glow = SlingshotPhysicsMatcaps.Tone(color, 1.22f, -0.12f, 8f);
            var drip = new (float X, float Length, float Half)[count];
            for (int i = 0; i < count; i++)
            {
                float room = width / count;
                drip[i] = (((i + 0.5f + (0.5f * (VolumeModelBuilder.Rand(seed, (i * 3) + 1) - 0.5f))) * room) - (width / 2f), reach * (0.45f + (0.55f * VolumeModelBuilder.Rand(seed, (i * 3) + 2))), room * (0.26f + (0.1f * VolumeModelBuilder.Rand(seed, (i * 3) + 3))));
            }

            Each(region, (ref Texel px) =>
            {
                float down = px.T * height, d = (reach * 0.3f) - down, highlight = 0f;
                foreach ((float x, float length, float half) in drip)
                {
                    float dx = Math.Abs(px.X - x);
                    dx = Math.Min(dx, width - dx);

                    // A tongue widening where it leaves the run above, a bead at its end.
                    float at = Math.Max(0f, down - (reach * 0.3f)), neck = half * (0.72f + (0.6f * MathF.Exp(-at / 0.035f)));
                    float tongue = down < length ? neck - dx : -1f;
                    float ox = dx, oy = down - length, bead = half - MathF.Sqrt((ox * ox) + (oy * oy));
                    float own = Math.Max(Math.Min(tongue, length - down), bead);
                    d = Blend(d, own, 0.02f);
                    float lx = px.X - x + (half * 0.42f);
                    highlight = Math.Max(highlight, Smooth(half * 0.2f, half * 0.06f, Math.Abs(lx)) * Smooth(length + (half * 0.2f), length - (half * 0.6f), down) * Smooth(0.02f, 0.05f, down));
                }

                px.Light(-0.32f * Smooth(-0.03f, 0f, d) * Smooth(0.004f, 0f, d));
                float cover = Smooth(-0.003f, 0.003f, d);
                if (cover > 0f)
                {
                    var honey = new Texel();
                    honey.Set(color);
                    honey.Mix(glow, 0.7f * Smooth(0.03f, 0.004f, d));
                    honey.Mix(deep, 0.45f * Smooth(0.02f, 0.07f, d));
                    honey.Light(0.55f * highlight);
                    px.R += (honey.R - px.R) * cover;
                    px.G += (honey.G - px.G) * cover;
                    px.B += (honey.B - px.B) * cover;
                }
            });
        }

        private static float Blend(float a, float b, float k)
        {
            float h = Math.Max(0f, Math.Min(1f, 0.5f + (0.5f * (a - b) / k)));
            return (b * (1f - h)) + (a * h) + (k * h * (1f - h));
        }

        /// <summary>Soil: dark crumbs, a few pale grits.</summary>
        public void Soil(VolumeRegion region, Rgba color, int seed) => Each(region, (ref Texel px) =>
        {
            px.Set(color);
            px.A = 1f;
            // Round crumbs of three sizes, each lit on its upper left, over dark earth.
            for (int k = 0; k < 3; k++)
            {
                float size = k == 0 ? 11f : k == 1 ? 19f : 31f;
                Noise.Cells(px.X * size, px.Y * size, k * 3f, seed + k, out float near, out _, out float id);
                Noise.Cells((px.X * size) + 0.17f, (px.Y * size) + 0.22f, k * 3f, seed + k, out float toward, out _, out _);
                float r = 0.24f + (0.2f * id), crumb = Smooth(r, r - 0.12f, near);
                px.Light(-0.3f * Smooth(r + 0.16f, r, near) * (1f - crumb));
                px.Light(crumb * (((toward - near) * 0.9f) + (0.16f * id)));
                px.Mix(C.StoneFace, k == 2 && id > 0.86f ? crumb * 0.75f : 0f);
            }
        });

        /// <summary>A leaf's blade, its stem at the region's bottom: a pale midrib and side veins, its edge deeper.</summary>
        public void LeafBlade(VolumeRegion region, Rgba color, int seed)
        {
            Rgba light = SlingshotPhysicsMatcaps.Tone(color, 1.32f, -0.12f, -8f), deep = SlingshotPhysicsMatcaps.Tone(color, 0.68f, 0.1f, 8f);
            Each(region, (ref Texel px) =>
            {
                float off = Math.Abs(px.S - 0.5f) * 2f, vein = (px.T * 7f) + (off * 2.2f), f = vein - MathF.Floor(vein);
                px.Set(color);
                px.A = 1f;
                px.Light(0.09f * Noise.Fbm(px.X * 14f, px.Y * 14f, 3f, seed, 2));
                px.Mix(deep, 0.5f * Smooth(0.35f, 1f, off));
                px.Mix(light, 0.55f * Smooth(0.13f, 0.03f, Math.Min(f, 1f - f)) * Smooth(0.95f, 0.4f, off));
                px.Mix(light, 0.85f * Smooth(0.13f, 0.05f, off));
            });
        }

        // ---- Marks ----

        /// <summary>
        /// A crack from (s0, t0) to (s1, t1) (shares of the region): a walk with a branch or two, tapering, dark inside with one lit
        /// lip; <paramref name="width"/> cells at its start.
        /// </summary>
        public void Crack(VolumeRegion region, float s0, float t0, float s1, float t1, int seed, float width = 0.022f, int branches = 2)
        {
            float w = region.Width / PerCell, h = region.Height / PerCell;
            var lines = new List<(float X, float Y, float X1, float Y1, float W0, float W1)>();
            Walk((s0 - 0.5f) * w, (t0 - 0.5f) * h, (s1 - 0.5f) * w, (t1 - 0.5f) * h, width, seed, 9, branches);
            void Walk(float x, float y, float x1, float y1, float wide, int salt, int steps, int forks)
            {
                float dx = (x1 - x) / steps, dy = (y1 - y) / steps, px = x, py = y;
                for (int i = 1; i <= steps; i++)
                {
                    float side = (VolumeModelBuilder.Rand(salt, i) - 0.5f) * 1.5f * (i == steps ? 0f : 1f);
                    float nx = x + (dx * i) - (dy * side), ny = y + (dy * i) + (dx * side), a = wide * (1f - (0.8f * (i - 1) / steps)), b = wide * (1f - (0.8f * i / steps));
                    lines.Add((px, py, nx, ny, a, b));
                    (px, py) = (nx, ny);
                    if (forks > 0 && i == (steps * (forks + 1) / 4) + 1)
                    {
                        float turn = VolumeModelBuilder.Rand(salt, 50 + i) < 0.5f ? -0.9f : 0.9f;
                        Walk(px, py, px + (((dx * 1f) - (dy * turn)) * steps * 0.3f), py + (((dy * 1f) + (dx * turn)) * steps * 0.3f), b * 0.7f, salt + (31 * i), 4, 0);
                        forks--;
                    }
                }
            }

            Each(region, (ref Texel px) =>
            {
                float d = 1f, lip = 1f;
                foreach ((float ax, float ay, float bx, float by, float w0, float w1) in lines)
                {
                    d = Math.Min(d, Segment(px.X, px.Y, ax, ay, bx, by, w0, w1));
                    lip = Math.Min(lip, Segment(px.X - 0.007f, px.Y - 0.008f, ax, ay, bx, by, w0, w1));
                }

                px.Light(0.36f * Smooth(0.002f, -0.003f, lip) * Smooth(-0.001f, 0.002f, d));
                px.Light(-0.74f * Smooth(0.003f, -0.003f, d));
            });

            static float Segment(float x, float y, float ax, float ay, float bx, float by, float w0, float w1)
            {
                float ex = bx - ax, ey = by - ay, l = Math.Max(1e-9f, (ex * ex) + (ey * ey)), t = Math.Max(0f, Math.Min(1f, (((x - ax) * ex) + ((y - ay) * ey)) / l));
                float dx = x - ax - (ex * t), dy = y - ay - (ey * t);
                return MathF.Sqrt((dx * dx) + (dy * dy)) - ((w0 + ((w1 - w0) * t)) / 2f);
            }
        }

        /// <summary>A nail's head at a share of the region: a small domed iron disc with a light on it, a stain under it.</summary>
        public void Nail(VolumeRegion region, float s, float t, float radius = 0.022f)
        {
            float cx = (s - 0.5f) * region.Width / PerCell, cy = (t - 0.5f) * region.Height / PerCell;
            Rgba iron = SlingshotPhysicsMatcaps.Tone(C.MedalSilver, 0.72f, 0f);
            Around(region, cx, cy, radius * 4f, (ref Texel px) =>
            {
                float dx = px.X - cx, dy = px.Y - cy, d = MathF.Sqrt((dx * dx) + (dy * dy));
                if (d > radius * 4f)
                {
                    return;
                }

                px.Light(-0.34f * Smooth(radius * 2.3f, radius * 0.9f, MathF.Sqrt((dx * dx) + ((dy - (radius * 0.5f)) * (dy - (radius * 0.5f))))));
                float cover = Smooth(radius + 0.003f, radius - 0.003f, d);
                px.Mix(iron, cover);
                px.Light(cover * ((0.65f * Smooth(radius * 0.6f, 0f, MathF.Sqrt(((dx + (radius * 0.35f)) * (dx + (radius * 0.35f))) + ((dy + (radius * 0.35f)) * (dy + (radius * 0.35f)))))) - (0.4f * Smooth(0.2f, 1f, (dx + dy) / (radius * 1.4f)))));
            });
        }

        /// <summary>A groove along a line (shares of the region): dark, its far lip lit (a plank's joint, a keg's staves).</summary>
        public void Groove(VolumeRegion region, float s0, float t0, float s1, float t1, float width = 0.014f, float strength = 1f)
        {
            float w = region.Width / PerCell, h = region.Height / PerCell, ax = (s0 - 0.5f) * w, ay = (t0 - 0.5f) * h, ex = (s1 - s0) * w, ey = (t1 - t0) * h, l = Math.Max(1e-9f, (ex * ex) + (ey * ey));
            Each(region, (ref Texel px) =>
            {
                float d = At(px.X, px.Y);
                if (d > 0.06f)
                {
                    return;
                }

                px.Light(0.26f * strength * Smooth((width / 2f) + 0.004f, (width / 2f) - 0.002f, At(px.X - (width * 0.6f), px.Y - (width * 0.6f))));
                px.Light(-0.22f * strength * Smooth(width * 1.8f, width * 0.5f, d));
                px.Light(-0.5f * strength * Smooth((width / 2f) + 0.003f, (width / 2f) - 0.003f, d));
            });

            float At(float x, float y)
            {
                float t = Math.Max(0f, Math.Min(1f, (((x - ax) * ex) + ((y - ay) * ey)) / l)), dx = x - ax - (ex * t), dy = y - ay - (ey * t);
                return MathF.Sqrt((dx * dx) + (dy * dy));
            }
        }

        /// <summary>Darkens the region toward an edge of it (0 top, 1 right, 2 bottom, 3 left) over so many cells: grime, a lid's shade.</summary>
        public void Shade(VolumeRegion region, int side, float reach, float strength)
        {
            float w = region.Width / PerCell, h = region.Height / PerCell;
            Each(region, (ref Texel px) =>
            {
                float d = side switch { 0 => px.T * h, 1 => (1f - px.S) * w, 2 => (1f - px.T) * h, _ => px.S * w };
                px.Light(-strength * Smooth(reach, 0f, d));
            });
        }

        /// <summary>Rubs a region's edges lighter, unevenly, over about <paramref name="reach"/> cells.</summary>
        public void Wear(VolumeRegion region, float reach, float strength) => Each(region, (ref Texel px) => Edge(ref px, region, reach, strength));

        private static void Edge(ref Texel px, in VolumeRegion region, float reach, float strength, bool sides = true)
        {
            float w = region.Width / PerCell, h = region.Height / PerCell, d = Math.Min(px.T, 1f - px.T) * h;
            if (sides)
            {
                d = Math.Min(d, Math.Min(px.S, 1f - px.S) * w);
            }

            float rough = reach * (1f + (0.6f * Noise.Fbm(px.X * 13f, px.Y * 13f, 21f, 7, 2)));
            px.Light(strength * Smooth(rough, rough * 0.35f, d));
        }

        /// <summary>
        /// Little pits: about <paramref name="density"/> places a cell for one, <paramref name="share"/> of them taken: an uneven
        /// hollow, its wall toward the light in the shade, its far wall and lip lit.
        /// </summary>
        private static void Pores(ref Texel px, int seed, float density, float share, float strength)
        {
            float x = px.X * density, y = px.Y * density, best = 9f, dx = 0f, dy = 0f, id = 1f;
            int x0 = (int)MathF.Floor(x), y0 = (int)MathF.Floor(y);
            for (int j = -1; j <= 1; j++)
            {
                for (int i = -1; i <= 1; i++)
                {
                    int cell = ((x0 + i) * 7919) + ((y0 + j) * 104729);
                    float cx = x0 + i + 0.2f + (0.6f * VolumeModelBuilder.Rand(seed, cell)), cy = y0 + j + 0.2f + (0.6f * VolumeModelBuilder.Rand(seed + 1, cell)), d = ((x - cx) * (x - cx)) + ((y - cy) * (y - cy));
                    if (d < best)
                    {
                        (best, dx, dy, id) = (d, x - cx, y - cy, VolumeModelBuilder.Rand(seed + 2, cell));
                    }
                }
            }

            if (id > share)
            {
                return;
            }

            float r = 0.15f + (0.26f * id / share), around = MathF.Atan2(dy, dx);
            r *= 1f + (0.22f * MathF.Sin((around * 2f) + (id * 40f))) + (0.12f * MathF.Sin((around * 3f) - (id * 70f)));
            float t = MathF.Sqrt(best) / r, lit = ((dx * 0.56f) + (dy * 0.83f)) / Math.Max(1e-4f, MathF.Sqrt(best));
            px.Light(-strength * (0.62f - (0.5f * lit * Smooth(0.2f, 0.9f, t))) * Smooth(1.08f, 0.8f, t));
            px.Light(strength * 0.7f * Math.Max(0f, lit) * Smooth(0.92f, 1.06f, t) * Smooth(1.5f, 1.12f, t));
        }

        private static void Scratches(ref Texel px, int seed, float strength)
        {
            for (int i = 0; i < 3; i++)
            {
                float a = 0.5f + (i * 1.1f) + VolumeModelBuilder.Rand(seed, i), c = MathF.Cos(a), s = MathF.Sin(a);
                float u = (px.X * c) + (px.Y * s), v = (-px.X * s) + (px.Y * c);
                float line = Math.Abs(Noise.Value(u * 1.4f, v * 42f, i * 5f, seed + i)), broken = Smooth(0.3f, 0.7f, Noise.Value(u * 4f, v * 9f, i * 3f, seed + 9 + i));
                px.Light(strength * Smooth(0.07f, 0.01f, line) * broken);
            }
        }

        /// <summary>0 at e0 to 1 at e1 (either way round), eased.</summary>
        public static float Smooth(float e0, float e1, float x)
        {
            float t = (x - e0) / (e1 - e0);
            t = t < 0f ? 0f : t > 1f ? 1f : t;
            return t * t * (3f - (2f * t));
        }
    }
}
