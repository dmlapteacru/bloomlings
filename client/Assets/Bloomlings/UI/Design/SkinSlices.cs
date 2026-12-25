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

        /// <summary>The smooth rounded plank (1680 × 477, the owner's of 2026-12-13): Home's bubble labels.</summary>
        public static readonly SkinSlice Plank = new SkinSlice("ui9-plank", 0.14f, 0.45f, 0f, 0.3f, 0.12f, 0.3f, 0.2f);

        /// <summary>The cloud-shaped sign with the white flower on top (684 × 340): every popup's title.</summary>
        public static readonly SkinSlice SignFlower = new SkinSlice("ui9-sign-flower", 0.3f, 0.45f, 0.36f, 0.24f, 0.42f, 0.24f, 0.14f);

        /// <summary>The sign with white flowers at both ends (1061 × 255): page titles.</summary>
        public static readonly SkinSlice SignFlowers = new SkinSlice("ui9-sign-flowers", 0.17f, 0.4f, 0f, 0.7f, 0.15f, 0.7f, 0.18f);

        // ---- The owner's Home mockup of 2026-12-14 ("use all these elements"): pills in a cream rim, round ends kept whole ----

        /// <summary>The glossy green pill in its cream rim (1024 × 369): every green button but Play.</summary>
        public static readonly SkinSlice PillGreen = new SkinSlice("ui9-pill-green", 0.18f, 0.45f, 0f, 0.3f, 0.12f, 0.3f, 0.18f);

        /// <summary>
        /// The same pill turned blue and red (2026-12-17, the owner's word "the same buttons as save, only other colours";
        /// <c>tools/home-team/pill_colours.py</c>): "My Glade"'s Cancel, Swap and a hero's actions, and its Remove.
        /// </summary>
        public static readonly SkinSlice PillBlue = new SkinSlice("ui9-pill-blue", 0.18f, 0.45f, 0f, 0.3f, 0.12f, 0.3f, 0.18f);

        public static readonly SkinSlice PillRed = new SkinSlice("ui9-pill-red", 0.18f, 0.45f, 0f, 0.3f, 0.12f, 0.3f, 0.18f);

        /// <summary>The green pill with leaves and daisies at its ends (1362 × 434, the owner's sharper picture at full size): Home's Play, "Level N".</summary>
        public static readonly SkinSlice PlayFlowers = new SkinSlice("ui9-play-flowers", 0.2f, 0.45f, 0f, 0.42f, 0.12f, 0.42f, 0.18f);

        /// <summary>The purple pill in its cream rim (1024 × 280): the labels of Home's right-hand bubbles.</summary>
        public static readonly SkinSlice PillPurple = new SkinSlice("ui9-pill-purple", 0.14f, 0.45f, 0f, 0.26f, 0.14f, 0.26f, 0.14f);

        /// <summary>The cream pill in its tan rim (1024 × 280, the purple one turned cream): the left-hand labels and the timers.</summary>
        public static readonly SkinSlice PillCream = new SkinSlice("ui9-pill-cream", 0.14f, 0.45f, 0f, 0.26f, 0.14f, 0.26f, 0.14f);

        /// <summary>The cream pill in the crimson of the Bloom Pass' free cards (1024 × 280; the owner's word of 2026-12-25): "Free" over them.</summary>
        public static readonly SkinSlice PillCrimson = new SkinSlice("bloompass-pill-free", 0.14f, 0.45f, 0f, 0.26f, 0.14f, 0.26f, 0.14f);

        /// <summary>The wooden pill in its cream rim (2002 × 339, the owner's sharper picture at full size): Home's progress bar.</summary>
        public static readonly SkinSlice PillWood = new SkinSlice("ui9-pill-wood", 0.085f, 0.45f, 0f, 0.2f, 0.16f, 0.2f, 0.16f);

        /// <summary>
        /// The green picture for a box: the mockup's pill (2026-12-14) for every box; before it, the short one for squat boxes,
        /// the pill, the long one for wide boxes (kept for the owner's comparison).
        /// </summary>
        public static SkinSlice GreenFor(Box box) => PillGreen;

        /// <summary>The green picture of 2026-12-13 for a box (no longer drawn).</summary>
        public static SkinSlice GreenOf2026_12_13(Box box)
        {
            float aspect = box.Width / Math.Max(1f, box.Height);
            return aspect < 2.4f ? GreenShort : aspect < 4.5f ? Green : GreenLong;
        }

        /// <summary>Whether a raised green face takes the owner's picture: not the square icon faces.</summary>
        public static bool TakesGreen(Box box) => box.Width >= box.Height * 1.4f;
    }
}
