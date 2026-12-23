using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// A strip of textured quads (two triangles each, no vertex shared) for what flows in the nectar's passage: a picture laid across the
    /// page between two edges (<see cref="Across"/>: the surface, its foam, the body under it), over the thrown sheet's points
    /// (<see cref="Sheet"/>), or in the tipped jar, cut at its surface (<see cref="Filled"/>). A repeating cell is cut where it comes round, so that it can lie in a sheet with others. Its arrays are made once and
    /// filled anew each time; positions are screen pixels, the picture's coordinates 0 to 1 across the whole picture.
    /// </summary>
    public sealed class NectarMesh
    {
        private const int MostQuads = 128;

        public NectarMesh()
        {
            Indices = new ushort[MostQuads * 6];
            for (int i = 0; i < MostQuads; i++)
            {
                int v = i * 4, n = i * 6;
                (Indices[n], Indices[n + 1], Indices[n + 2]) = ((ushort)v, (ushort)(v + 1), (ushort)(v + 2));
                (Indices[n + 3], Indices[n + 4], Indices[n + 5]) = ((ushort)(v + 2), (ushort)(v + 1), (ushort)(v + 3));
            }
        }

        public float[] Positions { get; } = new float[MostQuads * 8];

        public float[] Uvs { get; } = new float[MostQuads * 8];

        public byte[] Alphas { get; } = new byte[MostQuads * 4];

        public ushort[] Indices { get; }

        public int Quads { get; private set; }

        /// <summary>
        /// A picture laid across the page: <paramref name="cell"/>'s height between the edges <paramref name="top"/> +
        /// <paramref name="over"/> and <paramref name="bottom"/> + <paramref name="under"/> at the points <paramref name="x"/> (reference
        /// units), across it its own width times <paramref name="stretch"/> about the page's middle, moved by <paramref name="slide"/>;
        /// <paramref name="repeats"/>: it comes round and round. <paramref name="width"/> and <paramref name="height"/> are the whole
        /// picture's pixels, <paramref name="unit"/> the screen's pixels in a reference unit.
        /// </summary>
        public void Across(NectarCell cell, float width, float height, float[] x, float[] top, float over, float[] bottom, float under, float slide, float stretch, bool repeats, float unit)
        {
            Quads = 0;
            float middle = (x[0] + x[x.Length - 1]) / 2f, wide = cell.Source.Width, v0 = cell.Source.Top / height, v1 = cell.Source.Bottom / height;
            for (int i = 0; i + 1 < x.Length; i++)
            {
                float a = ((x[i] - middle) / (cell.Scale * stretch)) + (wide / 2f) + (slide / cell.Scale), b = ((x[i + 1] - middle) / (cell.Scale * stretch)) + (wide / 2f) + (slide / cell.Scale);
                for (float from = a; from < b - 0.001f && Quads < MostQuads;)
                {
                    float round = repeats ? (float)Math.Floor((from + 0.0005f) / wide) * wide : 0f, to = repeats ? Math.Min(b, round + wide) : b;
                    float k0 = (from - a) / (b - a), k1 = (to - a) / (b - a), left = (x[i] + ((x[i + 1] - x[i]) * k0)) * unit, right = (x[i] + ((x[i + 1] - x[i]) * k1)) * unit;
                    int q = Quads++ * 8;
                    Point(q, left, (top[i] + ((top[i + 1] - top[i]) * k0) + over) * unit, (cell.Source.Left + from - round) / width, v0);
                    Point(q + 2, right, (top[i] + ((top[i + 1] - top[i]) * k1) + over) * unit, (cell.Source.Left + to - round) / width, v0);
                    Point(q + 4, left, (bottom[i] + ((bottom[i + 1] - bottom[i]) * k0) + under) * unit, (cell.Source.Left + from - round) / width, v1);
                    Point(q + 6, right, (bottom[i] + ((bottom[i + 1] - bottom[i]) * k1) + under) * unit, (cell.Source.Left + to - round) / width, v1);
                    from = to;
                }
            }
        }

        /// <summary>The thrown nectar: its front's picture of the moment and the rest of it (<see cref="BloomNectarPassageSheet.ThrowTop"/>) over the points of <paramref name="sheet"/>, each with its own alpha.</summary>
        public void Sheet(float width, float height, NectarThrow sheet, float unit)
        {
            Quads = 0;
            for (int row = 0; row + 1 < sheet.Count; row++)
            {
                if (row == NectarThrow.FrontRows - 1)
                {
                    // Its two pictures' rows at the seam are the same one.
                    continue;
                }

                bool front = row < NectarThrow.FrontRows;
                NectarCell cell = front ? BloomNectarPassageSheet.ThrowFront[sheet.Moment] : BloomNectarPassageSheet.ThrowTop[sheet.Top];
                float top = front ? BloomNectarPassageSheet.ThrowCut - BloomNectarPassageSheet.ThrowLap : 0f;
                for (int lane = 0; lane + 1 < NectarThrow.Lanes; lane++)
                {
                    int q = Quads++ * 8;
                    Corner(q, cell, top, width, height, sheet, row, lane, unit);
                    Corner(q + 2, cell, top, width, height, sheet, row, lane + 1, unit);
                    Corner(q + 4, cell, top, width, height, sheet, row + 1, lane, unit);
                    Corner(q + 6, cell, top, width, height, sheet, row + 1, lane + 1, unit);
                }
            }
        }

        private void Corner(int at, NectarCell cell, float top, float width, float height, NectarThrow sheet, int row, int lane, float unit)
        {
            int i = (row * NectarThrow.Lanes) + lane;
            Point(at, sheet.X[i] * unit, sheet.Y[i] * unit, (cell.Source.Left + (cell.Source.Width * lane / (NectarThrow.Lanes - 1f))) / width, (cell.Source.Top + (sheet.Along[row] * BloomNectarPassageSheet.ThrowLength) - top) / height);
            Alphas[at / 2] = (byte)Math.Round(255f * BloomNectarPassage.Clamp(sheet.Alpha[i]));
        }

        private readonly float[] _cut = new float[12];

        /// <summary>
        /// The nectar in the jar: <paramref name="cell"/>, all of the jar's inside, in the jar's pose, cut at the nectar's surface, which lies
        /// level (but for its sway) however the jar is turned. <paramref name="tall"/> is the jar's height (reference units).
        /// </summary>
        public void Filled(NectarCell cell, float width, float height, in NectarJar jar, float tall, float unit)
        {
            Quads = 0;
            float k = cell.Scale * tall / 200f, left = -cell.AnchorX * k, top = -cell.AnchorY * k, right = left + (cell.Source.Width * k), bottom = top + (cell.Source.Height * k);
            float a = BloomNectarPassage.Radians(jar.Turn + jar.Sway), s = BloomNectarPassage.Sin(a), c = BloomNectarPassage.Cos(a), surface = jar.Surface * tall;
            int n = 0;
            for (int i = 0; i < 4; i++)
            {
                (float x0, float y0) = Side(i, left, top, right, bottom);
                (float x1, float y1) = Side(i + 1, left, top, right, bottom);
                float d0 = (s * x0) + (c * y0) - surface, d1 = (s * x1) + (c * y1) - surface;
                if (d0 >= 0f)
                {
                    (_cut[n], _cut[n + 1]) = (x0, y0);
                    n += 2;
                }

                if ((d0 >= 0f) != (d1 >= 0f))
                {
                    float at = d0 / (d0 - d1);
                    (_cut[n], _cut[n + 1]) = (x0 + ((x1 - x0) * at), y0 + ((y1 - y0) * at));
                    n += 2;
                }
            }

            for (int i = 2; i + 3 < n; i += 2)
            {
                int q = Quads++ * 8;
                Inside(q, 0, cell, k, width, height, jar, unit);
                Inside(q + 2, i, cell, k, width, height, jar, unit);
                Inside(q + 4, i + 2, cell, k, width, height, jar, unit);
                Inside(q + 6, i + 2, cell, k, width, height, jar, unit);
            }
        }

        private static (float X, float Y) Side(int corner, float left, float top, float right, float bottom) =>
            (corner % 4) switch { 0 => (left, top), 1 => (right, top), 2 => (right, bottom), _ => (left, bottom) };

        private void Inside(int at, int corner, NectarCell cell, float k, float width, float height, in NectarJar jar, float unit)
        {
            (float x, float y) = BloomNectarPassage.Turned(_cut[corner] * jar.ScaleX, _cut[corner + 1] * jar.ScaleY, jar.Turn);
            Point(at, (jar.X + x) * unit, (jar.Y + y) * unit, (cell.Source.Left + cell.AnchorX + (_cut[corner] / k)) / width, (cell.Source.Top + cell.AnchorY + (_cut[corner + 1] / k)) / height);
        }

        private void Point(int at, float x, float y, float u, float v)
        {
            Positions[at] = x;
            Positions[at + 1] = y;
            Uvs[at] = u;
            Uvs[at + 1] = v;
        }
    }
}
