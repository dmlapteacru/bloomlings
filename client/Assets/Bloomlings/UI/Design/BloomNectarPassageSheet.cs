// Written by tools/bloom-nectar/passage_sheets.py with Decor/nectar-passage*.png and .jpg; do not edit by hand.
namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The pictures of Bloom's Nectar's passage between recipes in their own pixels (<see cref="BloomNectarPassage"/>): the sheet's cells
    /// (<c>Decor/nectar-passage.png</c>), the floating sign (<c>Decor/nectar-passage-sign.png</c>) and the nectar under its surface
    /// (<c>Decor/nectar-passage-body.jpg</c>, opaque, <see cref="BodyScale"/> page units a pixel, its first row the surface).
    /// </summary>
    public static class BloomNectarPassageSheet
    {
        public const int Width = 1024, Height = 1572, SignWidth = 1100, SignHeight = 976, BodyWidth = 600, BodyHeight = 880;

        public const float BodyScale = 2f;

        /// <summary>The sign's outer radius (page units).</summary>
        public const float SignRadius = 365.7f;

        public static readonly NectarCell Band = new NectarCell(new Box(4f, 1420f, 544f, 1516f), 270f, 0f, 2f);
        public static readonly NectarCell Bubble = new NectarCell(new Box(548f, 910f, 680f, 1042f), 66f, 66f, 1f);
        public static readonly NectarCell Caustic = new NectarCell(new Box(4f, 910f, 544f, 1060f), 270f, 0f, 2f);
        public static readonly NectarCell Drop0 = new NectarCell(new Box(548f, 1420f, 624f, 1496f), 38f, 38f, 1f);
        public static readonly NectarCell Drop1 = new NectarCell(new Box(628f, 1420f, 704f, 1496f), 38f, 38f, 1f);
        public static readonly NectarCell Drop2 = new NectarCell(new Box(708f, 1420f, 784f, 1496f), 38f, 38f, 1f);
        public static readonly NectarCell Edge = new NectarCell(new Box(4f, 1520f, 724f, 1568f), 360f, 14f, 1.5f);
        public static readonly NectarCell Foam = new NectarCell(new Box(4f, 1312f, 724f, 1416f), 360f, 54f, 1.5f);
        public static readonly NectarCell JarLow = new NectarCell(new Box(756f, 4f, 1012f, 262f), 128f, 159f, 0.777f);
        public static readonly NectarCell JarPouring = new NectarCell(new Box(4f, 648f, 260f, 906f), 128f, 159f, 0.777f);
        public static readonly NectarCell JarRighting = new NectarCell(new Box(264f, 648f, 520f, 906f), 128f, 159f, 0.777f);
        public static readonly NectarCell JarTipped = new NectarCell(new Box(524f, 648f, 780f, 906f), 128f, 159f, 0.777f);
        public static readonly NectarCell Medal = new NectarCell(new Box(4f, 4f, 724f, 790f), 360f, 340f, 1.15f, sign: true);
        public static readonly NectarCell Plume = new NectarCell(new Box(784f, 648f, 964f, 858f), 90f, 0f, 2f);
        public static readonly NectarCell Ray = new NectarCell(new Box(696f, 4f, 752f, 294f), 28f, 0f, 4f);
        public static readonly NectarCell Ribbon = new NectarCell(new Box(244f, 794f, 854f, 962f), 300f, 75f, 1.15f, sign: true);
        public static readonly NectarCell Splash = new NectarCell(new Box(684f, 910f, 984f, 1040f), 150f, 112f, 1.25f);
        public static readonly NectarCell TailLeft = new NectarCell(new Box(728f, 4f, 964f, 182f), 216f, 82f, 1.15f, sign: true);
        public static readonly NectarCell TailRight = new NectarCell(new Box(4f, 794f, 240f, 972f), 20f, 82f, 1.15f, sign: true);
        public static readonly NectarCell Throw = new NectarCell(new Box(4f, 4f, 304f, 644f), 0f, 0f, 1f);
        public static readonly NectarCell Whirl = new NectarCell(new Box(308f, 4f, 692f, 388f), 192f, 192f, 2.5f);

        /// <summary>The twelve ingredients far down in the nectar, in <see cref="Meta.MiniGames.NectarIngredient"/>'s order.</summary>
        public static readonly NectarCell[] Far =
        {
            new NectarCell(new Box(500f, 1064f, 620f, 1184f), 60f, 60f, 2f),
            new NectarCell(new Box(4f, 1064f, 124f, 1184f), 60f, 60f, 2f),
            new NectarCell(new Box(872f, 1064f, 992f, 1184f), 60f, 60f, 2f),
            new NectarCell(new Box(624f, 1064f, 744f, 1184f), 60f, 60f, 2f),
            new NectarCell(new Box(4f, 1188f, 124f, 1308f), 60f, 60f, 2f),
            new NectarCell(new Box(252f, 1188f, 372f, 1308f), 60f, 60f, 2f),
            new NectarCell(new Box(748f, 1064f, 868f, 1184f), 60f, 60f, 2f),
            new NectarCell(new Box(252f, 1064f, 372f, 1184f), 60f, 60f, 2f),
            new NectarCell(new Box(128f, 1064f, 248f, 1184f), 60f, 60f, 2f),
            new NectarCell(new Box(376f, 1064f, 496f, 1184f), 60f, 60f, 2f),
            new NectarCell(new Box(128f, 1188f, 248f, 1308f), 60f, 60f, 2f),
            new NectarCell(new Box(376f, 1188f, 496f, 1308f), 60f, 60f, 2f),
        };
    }
}
