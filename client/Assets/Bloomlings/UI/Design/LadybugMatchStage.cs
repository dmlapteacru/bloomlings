using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The theatre's stage as the last chest of Ladybug Match stands on it (<see cref="ChestPlan.Ladybug"/>): the owner's own stage from his
    /// background's bottom edge (<see cref="OwnerPictures.LadybugBackground"/>, 1080 × 2340), its boards deepened towards the back, so there is room
    /// on them for the chest and its treasure, with its lip and footlights before them as he drew them. One mesh of his picture in columns, each
    /// stretched between its boards' back edge and its lip; it is set behind the closed curtains. Engine-free.
    /// </summary>
    public sealed class LadybugMatchStage
    {
        private const int Columns = 19, Rows = 6;

        /// <summary>The background's size, and in it the middle of the boards' back edge and of the lip (its pixels).</summary>
        private const float PictureWidth = 1080f, PictureHeight = 2340f, Back = 2189f, Lip = 2262f;

        /// <summary>From where the skirt under the footlights is only cloth, drawn out down to the screen's bottom.</summary>
        private const float Skirt = 2322f;

        public LadybugMatchStage()
        {
            for (int c = 0; c < Columns - 1; c++)
            {
                for (int r = 0; r < Rows - 1; r++)
                {
                    int at = ((c * (Rows - 1)) + r) * 6, first = (c * Rows) + r;
                    Indices[at] = (ushort)first;
                    Indices[at + 1] = (ushort)(first + Rows);
                    Indices[at + 2] = (ushort)(first + 1);
                    Indices[at + 3] = (ushort)(first + 1);
                    Indices[at + 4] = (ushort)(first + Rows);
                    Indices[at + 5] = (ushort)(first + Rows + 1);
                }
            }
        }

        public float[] Positions { get; } = new float[Columns * Rows * 2];

        public float[] Uvs { get; } = new float[Columns * Rows * 2];

        /// <summary>Each vertex's alpha: the backdrop just behind the boards fades in, so the picture's own backdrop leaves no edge.</summary>
        public byte[] Alphas { get; } = new byte[Columns * Rows];

        public ushort[] Indices { get; } = new ushort[(Columns - 1) * (Rows - 1) * 6];

        public int VertexCount => Columns * Rows;

        /// <summary>
        /// Lays the stage on <paramref name="screen"/>, which the background covers, the middle of the boards' back edge at <paramref name="back"/> and
        /// of their lip at <paramref name="front"/>, its skirt down to the screen's bottom.
        /// </summary>
        public void Lay(Box screen, float back, float front)
        {
            float k = Math.Max(screen.Width / PictureWidth, screen.Height / PictureHeight);
            for (int c = 0; c < Columns; c++)
            {
                float x = PictureWidth * c / (Columns - 1), across = Math.Abs((2f * c / (Columns - 1)) - 1f);
                double u = across, u6 = Math.Pow(u, 6.0);
                // The back edge's and the lip's bends in his picture; the deeper boards bend more at the back.
                float curve = (float)((18.0 * u * u) + (12.0 * u6)), edge = Back + curve, lip = Lip - (float)(15.0 * u6);
                float far = back + (1.7f * curve * k), near = front + ((lip - Lip) * k), sx = screen.CenterX + ((x - (PictureWidth / 2f)) * k);
                Put(c, 0, sx, far - (9f * k), x, edge - 10f, 0);
                Put(c, 1, sx, far, x, edge - 1f, 255);
                Put(c, 2, sx, far + (9f * k), x, edge + 8f, 255);
                Put(c, 3, sx, near - (4f * k), x, lip - 4f, 255);
                float skirt = near + ((Skirt - lip) * k);
                Put(c, 4, sx, skirt, x, Skirt, 255);
                Put(c, 5, sx, Math.Max(skirt + ((PictureHeight - Skirt) * k), screen.Bottom + 1f), x, PictureHeight - 1f, 255);
            }
        }

        private void Put(int column, int row, float x, float y, float px, float py, byte alpha)
        {
            int at = (column * Rows) + row;
            Positions[at * 2] = x;
            Positions[(at * 2) + 1] = y;
            Uvs[at * 2] = Math.Max(0.5f, Math.Min(PictureWidth - 0.5f, px)) / PictureWidth;
            Uvs[(at * 2) + 1] = py / PictureHeight;
            Alphas[at] = alpha;
        }
    }
}
