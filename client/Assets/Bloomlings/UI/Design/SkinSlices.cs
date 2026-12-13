using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// One of the owner's 9-slice pictures (the experiment of 2026-12-13: "make them all 9-slice and put them on the
    /// game's buttons and plaques"): its corners kept whole (<see cref="SourceX"/>, <see cref="SourceY"/> of the picture),
    /// an optional middle kept whole too (<see cref="CenterShare"/> of its width, the flower of the popup sign), the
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
        /// <summary>The short green button (513 × 247): boxes up to 2.4 times as wide as tall.</summary>
        public static readonly SkinSlice GreenShort = new SkinSlice("ui9-green-short", 0.25f, 0.45f, 0f, 0.3f, 0.1f, 0.3f, 0.2f);

        /// <summary>The green pill (1044 × 389): boxes up to 4.5 times as wide as tall.</summary>
        public static readonly SkinSlice Green = new SkinSlice("ui9-green", 0.2f, 0.45f, 0f, 0.34f, 0.1f, 0.34f, 0.2f);

        /// <summary>The long green button (1087 × 156): wider boxes.</summary>
        public static readonly SkinSlice GreenLong = new SkinSlice("ui9-green-long", 0.08f, 0.45f, 0f, 0.42f, 0.12f, 0.42f, 0.2f);

        /// <summary>The pointed plank with a flower at its top left (682 × 285): Home's bubble labels.</summary>
        public static readonly SkinSlice Plank = new SkinSlice("ui9-plank", 0.3f, 0.45f, 0f, 0.24f, 0.28f, 0.24f, 0.12f);

        /// <summary>The cloud-shaped sign with the white flower on top (684 × 340): every popup's title.</summary>
        public static readonly SkinSlice SignFlower = new SkinSlice("ui9-sign-flower", 0.3f, 0.45f, 0.36f, 0.24f, 0.42f, 0.24f, 0.14f);

        /// <summary>The sign with white flowers at both ends (1061 × 255): page titles.</summary>
        public static readonly SkinSlice SignFlowers = new SkinSlice("ui9-sign-flowers", 0.17f, 0.4f, 0f, 0.7f, 0.15f, 0.7f, 0.18f);

        /// <summary>The plank between two logs wound with vines (690 × 279): the level's plaque.</summary>
        public static readonly SkinSlice SignLogs = new SkinSlice("ui9-sign-logs", 0.22f, 0.4f, 0f, 0.56f, 0.14f, 0.56f, 0.14f);

        /// <summary>The rough plank with leaves at two corners (701 × 319): the win's sign.</summary>
        public static readonly SkinSlice SignLeaves = new SkinSlice("ui9-sign-leaves", 0.2f, 0.4f, 0f, 0.2f, 0.2f, 0.2f, 0.2f);

        /// <summary>The green picture for a box: the short one for squat boxes, the pill, the long one for wide boxes.</summary>
        public static SkinSlice GreenFor(Box box)
        {
            float aspect = box.Width / Math.Max(1f, box.Height);
            return aspect < 2.4f ? GreenShort : aspect < 4.5f ? Green : GreenLong;
        }

        /// <summary>Whether a raised green face takes the owner's picture: not the square icon faces.</summary>
        public static bool TakesGreen(Box box) => box.Width >= box.Height * 1.4f;
    }
}
