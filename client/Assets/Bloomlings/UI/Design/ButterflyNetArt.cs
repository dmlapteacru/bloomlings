using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Butterfly Catch's nets as the game draws them (the owner's word of 2026-12-19: "make our own interpretation of the nets";
    /// his first set's oval was seen at a slant, so his pictures left the game): each net flat, seen from straight above, in the
    /// look of his: a round glossy tube for its hoop along its outline (<see cref="ButterflyNets.Outline"/>, its corners rounded
    /// a little), lit from the upper left (a light line along its upper-left side, deepening to a darker edge on both sides, a
    /// thin darker outline), and under it a fine white cross-hatch mesh at ±45° over a very faint white fill. Each net its own
    /// hoop colour (<c>minigame.butterfly.net.&lt;shape&gt;</c>). Engine-free, deterministic, straight alpha, antialiased; the
    /// tube's distance is worked out per segment inside its padded band only and the inside filled by scanlines, so a
    /// 640 × 640 picture takes a few milliseconds.
    /// </summary>
    public static class ButterflyNetArt
    {
        /// <summary>How far the picture reaches beyond the outline, in field units (the hoop's outer half and its edge).</summary>
        public const float Margin = 18f;

        /// <summary>The hoop's tube thickness in field units.</summary>
        public const float TubeThickness = 22f;

        /// <summary>The mesh's lines: their thickness and spacing in field units, and their opacity; the fill's opacity under them.</summary>
        public const float MeshLine = 2.4f;

        public const float MeshSpacing = 27f;

        public const float MeshAlpha = 0.8f;

        public const float FillAlpha = 0.08f;

        /// <summary>The radius the hoop rounds a polygon net's corners with, in field units.</summary>
        public const float CornerRadius = 10f;

        private const float OutlineWidth = 1.4f;

        /// <summary>A net's hoop colour (its token).</summary>
        public static Rgba Hoop(NetShape shape) => shape switch
        {
            NetShape.Circle => C.ButterflyNetCircle,
            NetShape.Oval => C.ButterflyNetOval,
            NetShape.Triangle => C.ButterflyNetTriangle,
            NetShape.Square => C.ButterflyNetSquare,
            NetShape.Diamond => C.ButterflyNetDiamond,
            NetShape.Hexagon => C.ButterflyNetHexagon,
            NetShape.Capsule => C.ButterflyNetCapsule,
            NetShape.Corner => C.ButterflyNetCorner,
            NetShape.Cross => C.ButterflyNetCross,
            NetShape.Heart => C.ButterflyNetHeart,
            NetShape.Star => C.ButterflyNetStar,
            _ => C.ButterflyNetFlower,
        };

        /// <summary>A net's picture box in field units round its centre: its outline's half extents plus <see cref="Margin"/>.</summary>
        public static (float HalfWidth, float HalfHeight) Half(NetShape shape)
        {
            (float hw, float hh) = ButterflyNets.Extent(shape);
            return (hw + Margin, hh + Margin);
        }

        /// <summary>How much hoop the handle needs on each side of it along a flat bottom edge, in field units.</summary>
        public const float HandleClearance = 40f;

        /// <summary>
        /// Where the handle stands across the net, in field units right of its centre: 0 (under the centre) unless the outline's
        /// lowest edge under the centre is a flat edge too short there to hold the handle's foot, as the corner's upright arm,
        /// whose bottom runs only 10.7 units right of the centre; then the middle of that edge, so the handle stands under the
        /// arm with hoop to both sides (the corner's −54.3). The tray stands the owner's handle at (<see cref="HandleX"/>,
        /// <see cref="HandleTop"/>).
        /// </summary>
        public static float HandleX(NetShape shape) => Handle(shape).X;

        /// <summary>
        /// Where the handle meets the hoop on the tray's net, in field units below the net's centre: the lowest point of the
        /// outline on the vertical through <see cref="HandleX"/> (on the hoop's middle line, so the handle always meets the tube;
        /// the corner's is the bottom of its upright arm, the star's the notch between its lower points). The owner's handle
        /// stands from there.
        /// </summary>
        public static float HandleTop(NetShape shape) => Handle(shape).Y;

        private static (float X, float Y) Handle(NetShape shape)
        {
            IReadOnlyList<(float X, float Y)> o = ButterflyNets.Outline(shape);
            (float Y, int Edge) low = Lowest(o, 0f);
            if (low.Edge < 0)
            {
                // No crossing (never for the game's nets, whose centre is inside): the lowest point nearest the middle.
                (float X, float Y) best = o[0];
                foreach ((float x, float y) in o)
                {
                    if (Math.Abs(x) < Math.Abs(best.X) - 1f || (Math.Abs(Math.Abs(x) - Math.Abs(best.X)) <= 1f && y > best.Y))
                    {
                        best = (x, y);
                    }
                }

                return best;
            }

            (float ax, float ay) = o[(low.Edge + o.Count - 1) % o.Count];
            (float bx, float by) = o[low.Edge];
            float left = Math.Min(ax, bx), right = Math.Max(ax, bx);
            bool flat = Math.Abs(by - ay) < 0.5f && right - left >= 2f * HandleClearance;
            if (flat && (0f - left < HandleClearance || right - 0f < HandleClearance))
            {
                return ((left + right) / 2f, Math.Max(ay, by));
            }

            return (0f, low.Y);
        }

        /// <summary>The lowest point where the outline crosses the vertical at <paramref name="x"/>, and the edge (its end's index).</summary>
        private static (float Y, int Edge) Lowest(IReadOnlyList<(float X, float Y)> o, float x)
        {
            float low = float.MinValue;
            int edge = -1;
            for (int i = 0, j = o.Count - 1; i < o.Count; j = i++)
            {
                (float ax, float ay) = o[j];
                (float bx, float by) = o[i];
                if ((ax <= x && bx >= x) || (bx <= x && ax >= x))
                {
                    float y = Math.Abs(bx - ax) < 1e-6f ? Math.Max(ay, by) : ay + ((by - ay) * (x - ax) / (bx - ax));
                    if (y > low)
                    {
                        low = y;
                        edge = i;
                    }
                }
            }

            return (low, edge);
        }

        /// <summary>
        /// A net's picture, <paramref name="w"/> × <paramref name="h"/> pixels mapping <see cref="Half"/>'s box (straight-alpha
        /// RGBA, row by row from the top): the hoop and the mesh. Deterministic.
        /// </summary>
        public static byte[] Picture(int w, int h, NetShape shape)
        {
            if (w <= 0 || h <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(w), "a net's picture needs pixels");
            }

            var bytes = new byte[w * h * 4];
            (float hw, float hh) = Half(shape);
            float sx = w / (2f * hw), sy = h / (2f * hh);
            float pu = 0.5f * ((1f / sx) + (1f / sy));
            (float X, float Y)[] path = Rounded(ButterflyNets.Outline(shape));
            Rgba hoop = Hoop(shape);

            var fxs = new float[w];
            var fys = new float[h];
            for (int x = 0; x < w; x++)
            {
                fxs[x] = ((x + 0.5f) / sx) - hw;
            }

            for (int y = 0; y < h; y++)
            {
                fys[y] = ((y + 0.5f) / sy) - hh;
            }

            Mesh(bytes, w, h, fxs, fys, path, hoop.Lighten(0.94f), pu);
            Tube(bytes, w, h, fxs, fys, sx, sy, hw, hh, path, hoop, pu);
            return bytes;
        }

        /// <summary>The faint fill and the mesh inside the hoop's middle line, by scanlines (even-odd).</summary>
        private static void Mesh(byte[] bytes, int w, int h, float[] fxs, float[] fys, (float X, float Y)[] path, Rgba white, float pu)
        {
            var cross = new float[path.Length + 2];
            const float inv = 0.70710678f;
            float half = MeshLine / 2f;
            float fill = 1f - FillAlpha;
            for (int y = 0; y < h; y++)
            {
                float fy = fys[y];
                int n = 0;
                for (int i = 0, j = path.Length - 1; i < path.Length; j = i++)
                {
                    float ay = path[j].Y, by = path[i].Y;
                    if ((ay > fy) != (by > fy))
                    {
                        float ax = path[j].X, bx = path[i].X;
                        cross[n++] = ax + ((fy - ay) * (bx - ax) / (by - ay));
                    }
                }

                if (n < 2)
                {
                    continue;
                }

                Array.Sort(cross, 0, n);
                int row = y * w;
                for (int k = 0; k + 1 < n; k += 2)
                {
                    int x0 = Math.Max(0, (int)Math.Ceiling(((cross[k] - fxs[0]) / (fxs.Length > 1 ? fxs[1] - fxs[0] : 1f)) - 1e-4f));
                    for (int x = x0; x < w && fxs[x] <= cross[k + 1]; x++)
                    {
                        if (fxs[x] < cross[k])
                        {
                            continue;
                        }

                        float fx = fxs[x];
                        float a = (fx + fy) * inv, b = (fx - fy) * inv;
                        float da = Math.Abs(a - (MeshSpacing * (float)Math.Round(a / MeshSpacing)));
                        float db = Math.Abs(b - (MeshSpacing * (float)Math.Round(b / MeshSpacing)));
                        float ca = Clamp01(((half - da) / pu) + 0.5f), cb = Clamp01(((half - db) / pu) + 0.5f);
                        float line = 1f - ((1f - ca) * (1f - cb));
                        float alpha = 1f - (fill * (1f - (MeshAlpha * line)));
                        int o = (row + x) * 4;
                        bytes[o] = white.R;
                        bytes[o + 1] = white.G;
                        bytes[o + 2] = white.B;
                        bytes[o + 3] = ToByte(alpha * 255f);
                    }
                }
            }
        }

        /// <summary>The hoop: a round tube along the path, its distance worked out per segment inside its band, shaded, over the mesh.</summary>
        private static void Tube(byte[] bytes, int w, int h, float[] fxs, float[] fys, float sx, float sy, float hw, float hh, (float X, float Y)[] path, Rgba hoop, float pu)
        {
            float tube = TubeThickness / 2f;
            float band = tube + (2f * pu);
            float band2 = band * band;
            var best = new float[w * h];
            var vxs = new float[w * h];
            var vys = new float[w * h];
            for (int i = 0; i < best.Length; i++)
            {
                best[i] = band2;
            }

            const float piece = 24f;
            for (int i = 0; i < path.Length; i++)
            {
                (float ax0, float ay0) = path[i];
                (float bx0, float by0) = path[(i + 1) % path.Length];
                float len = (float)Math.Sqrt(((bx0 - ax0) * (bx0 - ax0)) + ((by0 - ay0) * (by0 - ay0)));
                int pieces = Math.Max(1, (int)Math.Ceiling(len / piece));
                for (int p = 0; p < pieces; p++)
                {
                    float t0 = (float)p / pieces, t1 = (float)(p + 1) / pieces;
                    float ax = ax0 + ((bx0 - ax0) * t0), ay = ay0 + ((by0 - ay0) * t0);
                    float bx = ax0 + ((bx0 - ax0) * t1), by = ay0 + ((by0 - ay0) * t1);
                    float vx = bx - ax, vy = by - ay;
                    float vv = Math.Max(1e-9f, (vx * vx) + (vy * vy));
                    int x0 = Math.Max(0, (int)Math.Floor(((Math.Min(ax, bx) - band + hw) * sx) - 0.5f));
                    int x1 = Math.Min(w - 1, (int)Math.Ceiling(((Math.Max(ax, bx) + band + hw) * sx) - 0.5f));
                    int y0 = Math.Max(0, (int)Math.Floor(((Math.Min(ay, by) - band + hh) * sy) - 0.5f));
                    int y1 = Math.Min(h - 1, (int)Math.Ceiling(((Math.Max(ay, by) + band + hh) * sy) - 0.5f));
                    for (int y = y0; y <= y1; y++)
                    {
                        float fy = fys[y];
                        int row = y * w;
                        for (int x = x0; x <= x1; x++)
                        {
                            float fx = fxs[x];
                            float t = (((fx - ax) * vx) + ((fy - ay) * vy)) / vv;
                            t = t < 0f ? 0f : t > 1f ? 1f : t;
                            float dx = fx - (ax + (vx * t)), dy = fy - (ay + (vy * t));
                            float d2 = (dx * dx) + (dy * dy);
                            int k = row + x;
                            if (d2 < best[k])
                            {
                                best[k] = d2;
                                vxs[k] = dx;
                                vys[k] = dy;
                            }
                        }
                    }
                }
            }

            // The light from the upper left (y down), its half vector with the eye straight above.
            float lx = -0.5f, ly = -0.62f, lz = 0.6f;
            float ll = (float)Math.Sqrt((lx * lx) + (ly * ly) + (lz * lz));
            lx /= ll;
            ly /= ll;
            lz /= ll;
            float hx = lx, hy = ly, hz = lz + 1f;
            float hl = (float)Math.Sqrt((hx * hx) + (hy * hy) + (hz * hz));
            hx /= hl;
            hy /= hl;
            hz /= hl;

            Rgba dark = hoop.Darken(0.38f), light = hoop.Lighten(0.4f), shine = hoop.Lighten(0.9f), line = hoop.Darken(0.62f);
            for (int k = 0; k < best.Length; k++)
            {
                float d2 = best[k];
                if (d2 >= band2)
                {
                    continue;
                }

                float d = (float)Math.Sqrt(d2);
                float cov = Clamp01(((tube - d) / pu) + 0.5f);
                if (cov <= 0f)
                {
                    continue;
                }

                float u = Math.Min(1f, d / tube);
                float nx = 0f, ny = 0f;
                if (d > 1e-4f)
                {
                    nx = vxs[k] / d * u;
                    ny = vys[k] / d * u;
                }

                float nz = (float)Math.Sqrt(Math.Max(0f, 1f - (u * u)));
                float lit = (nx * lx) + (ny * ly) + (nz * lz);
                float r, g, b;
                if (lit < 0.35f)
                {
                    float m = Smooth(Clamp01((lit + 0.45f) / 0.8f));
                    r = Lerp(dark.R, hoop.R, m);
                    g = Lerp(dark.G, hoop.G, m);
                    b = Lerp(dark.B, hoop.B, m);
                }
                else
                {
                    float m = Clamp01((lit - 0.35f) / 0.65f);
                    r = Lerp(hoop.R, light.R, m);
                    g = Lerp(hoop.G, light.G, m);
                    b = Lerp(hoop.B, light.B, m);
                }

                float spec = Math.Max(0f, (nx * hx) + (ny * hy) + (nz * hz));
                spec = spec * spec;
                spec = spec * spec;
                spec = spec * spec;
                spec = Math.Min(1f, spec * spec * 1.1f);
                r = Lerp(r, shine.R, spec);
                g = Lerp(g, shine.G, spec);
                b = Lerp(b, shine.B, spec);

                float rim = Smooth(Clamp01((u - 0.72f) / 0.28f)) * 0.55f;
                r = Lerp(r, dark.R, rim);
                g = Lerp(g, dark.G, rim);
                b = Lerp(b, dark.B, rim);

                float edge = Clamp01(((d - (tube - OutlineWidth)) / pu) + 0.5f);
                r = Lerp(r, line.R, edge);
                g = Lerp(g, line.G, edge);
                b = Lerp(b, line.B, edge);

                // Over the mesh (straight alpha).
                int o = k * 4;
                float under = bytes[o + 3] / 255f;
                float a = cov + (under * (1f - cov));
                if (a <= 0f)
                {
                    continue;
                }

                float wu = under * (1f - cov) / a, wt = cov / a;
                bytes[o] = ToByte((r * wt) + (bytes[o] * wu));
                bytes[o + 1] = ToByte((g * wt) + (bytes[o + 1] * wu));
                bytes[o + 2] = ToByte((b * wt) + (bytes[o + 2] * wu));
                bytes[o + 3] = ToByte(a * 255f);
            }
        }

        /// <summary>
        /// The hoop's middle line: the outline with each sharp corner (a turn of more than 25°) rounded by an arc of
        /// <see cref="CornerRadius"/>, shorter where its edges are short; the finely sampled curves keep their points.
        /// </summary>
        private static (float X, float Y)[] Rounded(IReadOnlyList<(float X, float Y)> o)
        {
            var list = new List<(float X, float Y)>(o.Count * 2);
            int n = o.Count;
            for (int i = 0; i < n; i++)
            {
                (float px, float py) = o[i];
                (float ax, float ay) = o[(i + n - 1) % n];
                (float bx, float by) = o[(i + 1) % n];
                double ux = ax - px, uy = ay - py, ul = Math.Sqrt((ux * ux) + (uy * uy));
                double vx = bx - px, vy = by - py, vl = Math.Sqrt((vx * vx) + (vy * vy));
                if (ul < 1e-6 || vl < 1e-6)
                {
                    list.Add((px, py));
                    continue;
                }

                ux /= ul;
                uy /= ul;
                vx /= vl;
                vy /= vl;
                double angle = Math.Acos(Math.Max(-1.0, Math.Min(1.0, (ux * vx) + (uy * vy))));
                if (angle > Math.PI * 155.0 / 180.0 || angle < Math.PI * 10.0 / 180.0)
                {
                    list.Add((px, py));
                    continue;
                }

                double half = angle / 2.0;
                double d = Math.Min(CornerRadius / Math.Tan(half), 0.45 * Math.Min(ul, vl));
                double r = d * Math.Tan(half);
                double mx = ux + vx, my = uy + vy, ml = Math.Sqrt((mx * mx) + (my * my));
                double ox = px + (mx / ml * r / Math.Sin(half)), oy = py + (my / ml * r / Math.Sin(half));
                double s = Math.Atan2(py + (uy * d) - oy, px + (ux * d) - ox);
                double e = Math.Atan2(py + (vy * d) - oy, px + (vx * d) - ox);
                double sweep = e - s;
                while (sweep > Math.PI)
                {
                    sweep -= 2.0 * Math.PI;
                }

                while (sweep < -Math.PI)
                {
                    sweep += 2.0 * Math.PI;
                }

                const int steps = 6;
                for (int k = 0; k <= steps; k++)
                {
                    double a = s + (sweep * k / steps);
                    list.Add(((float)(ox + (r * Math.Cos(a))), (float)(oy + (r * Math.Sin(a)))));
                }
            }

            return list.ToArray();
        }

        private static float Lerp(float a, float b, float t) => a + ((b - a) * t);

        private static float Smooth(float t) => t * t * (3f - (2f * t));

        private static float Clamp01(float x) => x < 0f ? 0f : x > 1f ? 1f : x;

        private static byte ToByte(float v) => v <= 0f ? (byte)0 : v >= 255f ? (byte)255 : (byte)(v + 0.5f);
    }
}
