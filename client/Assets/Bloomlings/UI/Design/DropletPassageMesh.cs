using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The triangles of one picture gathered for one draw (<c>IPainter.Triangles</c>): cells, bands and fans of it with each point's own colour
    /// and alpha. One is kept and filled again for every layer, so a frame makes nothing new.
    /// </summary>
    public sealed class DropletPassageMesh
    {
        private float _width = 1f, _height = 1f;

        /// <summary>The points on the surface (x, y pairs), their places in the picture (shares of it), and their colours (ARGB); three indices a triangle.</summary>
        public float[] Positions { get; private set; } = new float[2 * 4096];

        public float[] Places { get; private set; } = new float[2 * 4096];

        public uint[] Tints { get; private set; } = new uint[4096];

        public ushort[] Indices { get; private set; } = new ushort[3 * 6144];

        public int Points { get; private set; }

        public int Count { get; private set; }

        /// <summary>Empties it for a picture of the given size (its places are given in its pixels).</summary>
        public DropletPassageMesh Begin(float width, float height)
        {
            (_width, _height, Points, Count) = (width, height, 0, 0);
            return this;
        }

        /// <summary>A colour with an alpha of 0 to 1.</summary>
        public static uint Tint(Rgba color, float alpha) => ((uint)Math.Round(255f * DropletPassage.Clamp(alpha)) << 24) | ((uint)color.R << 16) | ((uint)color.G << 8) | color.B;

        public static uint Tint(float red, float green, float blue, float alpha) =>
            ((uint)Math.Round(255f * DropletPassage.Clamp(alpha)) << 24) | ((uint)Math.Round(255f * DropletPassage.Clamp(red)) << 16) | ((uint)Math.Round(255f * DropletPassage.Clamp(green)) << 8) | (uint)Math.Round(255f * DropletPassage.Clamp(blue));

        /// <summary>The picture as it is, with an alpha of 0 to 1.</summary>
        public static uint Clear(float alpha) => ((uint)Math.Round(255f * DropletPassage.Clamp(alpha)) << 24) | 0xFFFFFFu;

        public int Point(float x, float y, float u, float v, uint tint)
        {
            if (Points == Tints.Length)
            {
                (float[] positions, float[] places, uint[] tints) = (Positions, Places, Tints);
                Array.Resize(ref positions, positions.Length * 2);
                Array.Resize(ref places, places.Length * 2);
                Array.Resize(ref tints, tints.Length * 2);
                (Positions, Places, Tints) = (positions, places, tints);
            }

            int i = Points * 2;
            Positions[i] = x;
            Positions[i + 1] = y;
            Places[i] = u / _width;
            Places[i + 1] = v / _height;
            Tints[Points] = tint;
            return Points++;
        }

        public void Triangle(int a, int b, int c)
        {
            if (Count + 3 > Indices.Length)
            {
                ushort[] indices = Indices;
                Array.Resize(ref indices, indices.Length * 2);
                Indices = indices;
            }

            Indices[Count++] = (ushort)a;
            Indices[Count++] = (ushort)b;
            Indices[Count++] = (ushort)c;
        }

        /// <summary>The two triangles between points <paramref name="a"/>, <paramref name="b"/> and <paramref name="c"/>, <paramref name="d"/> over against them.</summary>
        public void Quad(int a, int b, int c, int d)
        {
            Triangle(a, b, c);
            Triangle(b, d, c);
        }

        /// <summary>A cell <paramref name="w"/> × <paramref name="h"/> with its middle at (x, y), turned by <paramref name="degrees"/> clockwise.</summary>
        public void Cell(Box cell, float x, float y, float w, float h, float degrees, uint tint)
        {
            if (tint >> 24 == 0 || w <= 0.01f || h <= 0.01f)
            {
                return;
            }

            float a = degrees * (DropletPassage.Pi / 180f), c = degrees == 0f ? 1f : DropletPassage.Cos(a), s = degrees == 0f ? 0f : DropletPassage.Sin(a), hw = w / 2f, hh = h / 2f;
            int p = Point(x - (hw * c) + (hh * s), y - (hw * s) - (hh * c), cell.Left, cell.Top, tint);
            Point(x + (hw * c) + (hh * s), y + (hw * s) - (hh * c), cell.Right, cell.Top, tint);
            Point(x - (hw * c) - (hh * s), y - (hw * s) + (hh * c), cell.Left, cell.Bottom, tint);
            Point(x + (hw * c) - (hh * s), y + (hw * s) + (hh * c), cell.Right, cell.Bottom, tint);
            Quad(p, p + 1, p + 2, p + 3);
        }
    }

    /// <summary>A small seeded generator (xorshift32): the passage's beads and splashes, the same every time.</summary>
    internal struct DropletPassageDice
    {
        private uint _state;

        public DropletPassageDice(uint seed)
        {
            _state = unchecked((seed * 2654435761u) + 1u);
            if (_state == 0u)
            {
                _state = 1u;
            }
        }

        public float Next()
        {
            _state ^= _state << 13;
            _state ^= _state >> 17;
            _state ^= _state << 5;
            return (float)(_state / 4294967296.0);
        }

        public float Next(float a, float b) => a + ((b - a) * Next());
    }
}
