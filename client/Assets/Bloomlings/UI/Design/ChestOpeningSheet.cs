// Written by tools/mini-chests/gen_chest.py from the cells of Decor/chest-opening.png and Decor/chest-<name>.png; do not edit by hand.
namespace Bloomlings.Client.UI.Design
{
    /// <summary>The cells of the mini-games' chest opening (<c>Decor/chest-opening.png</c>, <see cref="ChestOpening"/>), in the sheet's own pixels.</summary>
    public static class ChestOpeningSheet
    {
        public const int Width = 1160, Height = 724;

        public static readonly Box Soil = new Box(140f, 6f, 900f, 242f);
        public static readonly Box Glow = new Box(6f, 396f, 198f, 588f);
        public static readonly Box Flash = new Box(906f, 6f, 1098f, 198f);
        public static readonly Box Ray = new Box(6f, 6f, 134f, 390f);
        public static readonly Box Ring = new Box(204f, 396f, 364f, 556f);
        public static readonly Box Veil = new Box(786f, 594f, 840f, 711f);
        public static readonly Box Disc = new Box(646f, 396f, 774f, 524f);
        public static readonly Box CoinFlat = new Box(846f, 594f, 968f, 674f);

        /// <summary>The coin's half turn about its upright axis, from its face on.</summary>
        public static readonly Box[] Spin =
        {
            new Box(780f, 396f, 904f, 520f),
            new Box(910f, 396f, 1034f, 520f),
            new Box(6f, 594f, 130f, 718f),
            new Box(136f, 594f, 260f, 718f),
            new Box(266f, 594f, 390f, 718f),
            new Box(396f, 594f, 520f, 718f),
            new Box(526f, 594f, 650f, 718f),
            new Box(656f, 594f, 780f, 718f),
        };

        /// <summary>Soft puffs of dust.</summary>
        public static readonly Box[] Puffs =
        {
            new Box(370f, 396f, 502f, 528f),
            new Box(508f, 396f, 640f, 528f),
        };

        /// <summary>Where the chest's foot stands in the soil's cell, from its top.</summary>
        public const float SoilFoot = 128f;
    }

    /// <summary>
    /// The sprout chest's rig (<c>Decor/chest-sprout.png</c>, <see cref="ChestRig"/>): its parts' cells in the sheet's pixels and where each lies in the
    /// open picture it was cut from (rig units).
    /// </summary>
    public static class ChestSproutSheet
    {
        public const int Width = 1510, Height = 989;

        public static readonly ChestPart Front = new ChestPart(new Box(12f, 12f, 741f, 362f), new Box(2f, 188f, 366.5f, 363f));
        public static readonly ChestPart Lid = new ChestPart(new Box(747f, 374f, 1474f, 647f), new Box(3f, 84f, 366.5f, 220.5f));
        public static readonly ChestPart LidOpen = new ChestPart(new Box(12f, 374f, 735f, 708f), new Box(4.5f, 2.5f, 366f, 169.5f));
        public static readonly ChestPart Back = new ChestPart(new Box(637f, 720f, 1366f, 845f), new Box(2f, 163f, 366.5f, 225.5f));
        public static readonly ChestPart Pile = new ChestPart(new Box(12f, 720f, 625f, 977f), new Box(27f, 114f, 333.5f, 242.5f));
        public static readonly ChestPart Halo = new ChestPart(new Box(753f, 12f, 1122f, 346f), new Box(94f, 162f, 278.5f, 329f));

        /// <summary>The picture's lines: the foot's middle; the front wall's upper edge, the shut lid's lower edge; the hinge; the open lid's lip; the tops of the shut and of the open lid.</summary>
        public const float FootX = 184f, FootY = 360f, Rim = 219f, Seam = 219f, Hinge = 166f, Lip = 63f, TopShut = 85f, TopOpen = 2f, HalfWidth = 182.5f;

        /// <summary>Whether the clasp hangs from the lid over the front (else it is the front's, over the lid).</summary>
        public const bool Clasped = false;
    }

    /// <summary>
    /// The purple chest's rig (<c>Decor/chest-purple.png</c>, <see cref="ChestRig"/>): its parts' cells in the sheet's pixels and where each lies in the
    /// open picture it was cut from (rig units).
    /// </summary>
    public static class ChestPurpleSheet
    {
        public const int Width = 1510, Height = 762;

        public static readonly ChestPart Front = new ChestPart(new Box(12f, 413f, 609f, 661f), new Box(39f, 243f, 437f, 408.5f));
        public static readonly ChestPart Lid = new ChestPart(new Box(12f, 12f, 624f, 401f), new Box(33f, 65f, 441f, 324.5f));
        public static readonly ChestPart LidOpen = new ChestPart(new Box(904f, 12f, 1493f, 302f), new Box(43.5f, 10.5f, 436f, 203.5f));
        public static readonly ChestPart Back = new ChestPart(new Box(12f, 673f, 609f, 750f), new Box(39f, 198f, 437f, 249.5f));
        public static readonly ChestPart Pile = new ChestPart(new Box(621f, 413f, 1121f, 614f), new Box(69.5f, 137.5f, 403f, 271.5f));
        public static readonly ChestPart Halo = new ChestPart(new Box(636f, 12f, 892f, 316f), new Box(155.5f, 136f, 326f, 339f));

        /// <summary>The picture's lines: the foot's middle; the front wall's upper edge, the shut lid's lower edge; the hinge; the open lid's lip; the tops of the shut and of the open lid.</summary>
        public const float FootX = 238f, FootY = 404f, Rim = 243f, Seam = 261f, Hinge = 200f, Lip = 113f, TopShut = 66f, TopOpen = 13f, HalfWidth = 197.5f;

        /// <summary>Whether the clasp hangs from the lid over the front (else it is the front's, over the lid).</summary>
        public const bool Clasped = true;
    }

    /// <summary>
    /// The red chest's rig (<c>Decor/chest-red.png</c>, <see cref="ChestRig"/>): its parts' cells in the sheet's pixels and where each lies in the
    /// open picture it was cut from (rig units).
    /// </summary>
    public static class ChestRedSheet
    {
        public const int Width = 1510, Height = 919;

        public static readonly ChestPart Front = new ChestPart(new Box(616f, 406f, 1214f, 671f), new Box(38f, 242f, 437f, 418.5f));
        public static readonly ChestPart Lid = new ChestPart(new Box(12f, 12f, 630f, 394f), new Box(32.5f, 68.5f, 444.5f, 323f));
        public static readonly ChestPart LidOpen = new ChestPart(new Box(12f, 406f, 604f, 694f), new Box(41f, 11.5f, 436f, 203.5f));
        public static readonly ChestPart Back = new ChestPart(new Box(524f, 706f, 1122f, 782f), new Box(38f, 198f, 437f, 248.5f));
        public static readonly ChestPart Pile = new ChestPart(new Box(12f, 706f, 512f, 907f), new Box(69.5f, 137.5f, 403f, 271.5f));
        public static readonly ChestPart Halo = new ChestPart(new Box(642f, 12f, 912f, 329f), new Box(150f, 126.5f, 330f, 338f));

        /// <summary>The picture's lines: the foot's middle; the front wall's upper edge, the shut lid's lower edge; the hinge; the open lid's lip; the tops of the shut and of the open lid.</summary>
        public const float FootX = 237.5f, FootY = 414f, Rim = 242.2f, Seam = 242.6f, Hinge = 200f, Lip = 117f, TopShut = 70f, TopOpen = 15f, HalfWidth = 197.5f;

        /// <summary>Whether the clasp hangs from the lid over the front (else it is the front's, over the lid).</summary>
        public const bool Clasped = true;
    }
}
