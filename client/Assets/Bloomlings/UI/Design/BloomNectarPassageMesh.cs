using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// A strip of textured quads (two triangles each, no vertex shared) for what flows in the nectar's passage: a picture laid across the
    /// page between two edges (<see cref="Across"/>: the surface, its foam, the body under it) or run down it (<see cref="Down"/>: the
    /// stream). A repeating cell is cut where it comes round, so that it can lie in a sheet with others. Its arrays are made once and
    /// filled anew each time; positions are screen pixels, the picture's coordinates 0 to 1 across the whole picture.
    /// </summary>
    public sealed class NectarMesh
    {
        private const int MostQuads = 96;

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

        /// <summary>
        /// The stream: <paramref name="cell"/>'s width across it at each of its points, its height repeating down it and running with
        /// <see cref="NectarStream.Run"/>, each point's alpha its own. The cell keeps <paramref name="clear"/> pixels clear at each side,
        /// outside the stream's edges, so that the triangles' own edges never show.
        /// </summary>
        public void Down(NectarCell cell, float width, float height, NectarStream stream, float clear, float unit)
        {
            Quads = 0;
            float high = cell.Source.Height, grow = cell.Source.Width / (cell.Source.Width - (2f * clear)), u0 = cell.Source.Left / width, u1 = cell.Source.Right / width;
            for (int i = 0; i + 1 < stream.Count; i++)
            {
                float a = (stream.Y[i] - stream.Run) / cell.Scale, b = (stream.Y[i + 1] - stream.Run) / cell.Scale;
                for (float from = a; from < b - 0.001f && Quads < MostQuads;)
                {
                    float round = (float)Math.Floor((from + 0.0005f) / high) * high, to = Math.Min(b, round + high);
                    int q = Quads++ * 8;
                    Row(q, stream, i, (from - a) / (b - a), grow, u0, u1, (cell.Source.Top + from - round) / height, unit);
                    Row(q + 4, stream, i, (to - a) / (b - a), grow, u0, u1, (cell.Source.Top + to - round) / height, unit);
                    from = to;
                }
            }
        }

        private void Row(int at, NectarStream s, int i, float k, float grow, float u0, float u1, float v, float unit)
        {
            float x = s.X[i] + ((s.X[i + 1] - s.X[i]) * k), half = (s.Half[i] + ((s.Half[i + 1] - s.Half[i]) * k)) * grow, y = (s.Y[i] + ((s.Y[i + 1] - s.Y[i]) * k)) * unit;
            Point(at, (x - half) * unit, y, u0, v);
            Point(at + 2, (x + half) * unit, y, u1, v);
            Alphas[at / 2] = Alphas[(at / 2) + 1] = (byte)Math.Round(255f * BloomNectarPassage.Clamp(s.Alpha[i] + ((s.Alpha[i + 1] - s.Alpha[i]) * k)));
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
