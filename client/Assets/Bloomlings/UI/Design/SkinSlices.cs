using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// One of the owner's 9-slice pictures (the experiment of 2026-12-13: "make them all 9-slice and put them on the
    /// game's buttons and plaques"): its corners kept whole (<see cref="SourceX"/>, <see cref="SourceY"/> of the picture),
    /// an optional middle kept whole too (<see cref="CenterShare"/> of its width, the pink flower of the popup sign), the
    /// rest stretched. The content box (the label's place) is inset by shares of the drawn box's height, as its corners
    /// scale with the height.
    /// </summary>
    public sealed class SkinSlice
    {
        public SkinSlice(string picture, float sourceX, float sourceY, float centerShare, float left, float top, float right, float bottom)
        {
            Picture = picture;
            SourceX = sourceX;
            SourceY = sourceY;
            CenterShare = centerShare;
            Left = left;
            Top = top;
            Right = right;
            Bottom = bottom;
        }

        /// <summary>The picture's name in Decor (<c>Decor/ui9-*.png</c>).</summary>
        public string Picture { get; }

        public float SourceX { get; }

        public float SourceY { get; }

        public float CenterShare { get; }

        public float Left { get; }

        public float Top { get; }

        public float Right { get; }

        public float Bottom { get; }

        /// <summary>The label's box in <paramref name="box"/>, the picture drawn over all of it.</summary>
        public Box Content(Box box)
        {
            float h = box.Height;
            return new Box(box.Left + (h * Left), box.Top + (h * Top), box.Right - (h * Right), box.Bottom - (h * Bottom));
        }
    }

    /// <summary>The owner's button and plaque pictures of 2026-12-13 and which one a box takes.</summary>
    public static class SkinSlices
    {
        /// <summary>The short green button (286 × 162): boxes up to 1.9 times as wide as tall.</summary>
        public static readonly SkinSlice GreenShort = new SkinSlice("ui9-green-short", 0.36f, 0.45f, 0f, 0.3f, 0.1f, 0.34f, 0.2f);

        /// <summary>The green pill (510 × 253): boxes up to 3.2 times as wide as tall.</summary>
        public static readonly SkinSlice Green = new SkinSlice("ui9-green", 0.31f, 0.45f, 0f, 0.36f, 0.1f, 0.36f, 0.18f);

        /// <summary>The long green button (593 × 128): wider boxes.</summary>
        public static readonly SkinSlice GreenLong = new SkinSlice("ui9-green-long", 0.17f, 0.45f, 0f, 0.42f, 0.12f, 0.42f, 0.2f);

        /// <summary>The long smooth plank (1772 × 410): Home's bubble labels.</summary>
        public static readonly SkinSlice Plank = new SkinSlice("ui9-plank-long", 0.2f, 0.3f, 0f, 0.14f, 0.1f, 0.14f, 0.16f);

        /// <summary>The cloud-shaped sign with the pink flower on top (480 × 232): every popup's title.</summary>
        public static readonly SkinSlice SignFlower = new SkinSlice("ui9-sign-flower", 0.2f, 0.4f, 0.38f, 0.2f, 0.3f, 0.2f, 0.1f);

        /// <summary>The sign with white flowers at both ends (490 × 178): page titles.</summary>
        public static readonly SkinSlice SignFlowers = new SkinSlice("ui9-sign-flowers", 0.24f, 0.4f, 0f, 0.66f, 0.12f, 0.66f, 0.12f);

        /// <summary>The rough plank sign (461 × 217): the level's plaque.</summary>
        public static readonly SkinSlice SignRough = new SkinSlice("ui9-sign-rough", 0.14f, 0.4f, 0f, 0.2f, 0.14f, 0.2f, 0.16f);

        /// <summary>The green picture for a box: the short one for squat boxes, the pill, the long one for wide boxes.</summary>
        public static SkinSlice GreenFor(Box box)
        {
            float aspect = box.Width / Math.Max(1f, box.Height);
            return aspect < 1.9f ? GreenShort : aspect < 3.2f ? Green : GreenLong;
        }

        /// <summary>Whether a raised green face takes the owner's picture: not the square icon faces.</summary>
        public static bool TakesGreen(Box box) => box.Width >= box.Height * 1.4f;
    }
}
