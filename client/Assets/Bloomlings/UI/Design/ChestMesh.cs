using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Cells of one sheet (the opening's, <see cref="ChestOpeningSheet"/>, or another's by its size) gathered into one mesh of textured triangles, drawn in one call and
    /// over each other in the order they were added: the light, the dust, a reward's sparkles. Its arrays are made
    /// once and filled again in every frame.
    /// </summary>
    public sealed class ChestMesh
    {
        private const int MaxVertices = 480, MaxIndices = MaxVertices * 3 / 2;

        private readonly float _width, _height;

        public ChestMesh()
            : this(ChestOpeningSheet.Width, ChestOpeningSheet.Height)
        {
        }

        /// <summary>A mesh of a sheet <paramref name="width"/> × <paramref name="height"/> pixels big.</summary>
        public ChestMesh(int width, int height)
        {
            _width = width;
            _height = height;
        }

        /// <summary>The vertices' places (x, y pairs) and their places in the sheet (u, v pairs, 0–1).</summary>
        public float[] Positions { get; } = new float[MaxVertices * 2];

        public float[] Uvs { get; } = new float[MaxVertices * 2];

        /// <summary>Each vertex's colour, which the picture is multiplied with (alpha, red, green, blue from the high byte): white, as clear as its pose.</summary>
        public uint[] Tints { get; } = new uint[MaxVertices];

        public ushort[] Indices { get; } = new ushort[MaxIndices];

        public int VertexCount { get; private set; }

        public int IndexCount { get; private set; }

        public void Clear()
        {
            VertexCount = 0;
            IndexCount = 0;
        }

        /// <summary>
        /// A cell with its point (<paramref name="ax"/>, <paramref name="ay"/>) (shares of its size) where the pose stands, scaled by the
        /// pose (a unit a pixel of the sheet) and turned; <paramref name="colour"/> (0xRRGGBB) is what the picture is multiplied with.
        /// </summary>
        public void Add(Box cell, in ChestPose pose, float ax = 0.5f, float ay = 0.5f, uint colour = 0xFFFFFFu)
        {
            if (!pose.Shown || VertexCount + 4 > MaxVertices)
            {
                return;
            }

            double turn = pose.Turn * Math.PI / 180.0;
            float c = (float)Math.Cos(turn), s = (float)Math.Sin(turn);
            float left = -ax * cell.Width * pose.ScaleX, right = (1f - ax) * cell.Width * pose.ScaleX, top = -ay * cell.Height * pose.ScaleY, bottom = (1f - ay) * cell.Height * pose.ScaleY;
            int first = VertexCount;
            uint tint = Tint(pose.Alpha) | (colour & 0xFFFFFFu);
            Vertex(pose.X + (left * c) - (top * s), pose.Y + (left * s) + (top * c), cell.Left, cell.Top, tint);
            Vertex(pose.X + (right * c) - (top * s), pose.Y + (right * s) + (top * c), cell.Right, cell.Top, tint);
            Vertex(pose.X + (left * c) - (bottom * s), pose.Y + (left * s) + (bottom * c), cell.Left, cell.Bottom, tint);
            Vertex(pose.X + (right * c) - (bottom * s), pose.Y + (right * s) + (bottom * c), cell.Right, cell.Bottom, tint);
            Quad(first);
        }

        private static uint Tint(float alpha) => ((uint)Math.Round(Math.Max(0f, Math.Min(1f, alpha)) * 255f) << 24);

        private void Vertex(float x, float y, float px, float py, uint tint)
        {
            int at = VertexCount * 2;
            Positions[at] = x;
            Positions[at + 1] = y;
            Uvs[at] = px / _width;
            Uvs[at + 1] = py / _height;
            Tints[VertexCount++] = tint;
        }

        /// <summary>Two triangles of four vertices from <paramref name="first"/>: upper left, upper right, lower left, lower right.</summary>
        private void Quad(int first)
        {
            Indices[IndexCount++] = (ushort)first;
            Indices[IndexCount++] = (ushort)(first + 1);
            Indices[IndexCount++] = (ushort)(first + 2);
            Indices[IndexCount++] = (ushort)(first + 2);
            Indices[IndexCount++] = (ushort)(first + 1);
            Indices[IndexCount++] = (ushort)(first + 3);
        }
    }
}
