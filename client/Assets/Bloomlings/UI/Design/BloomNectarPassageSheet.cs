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
        public const int Width = 1024, Height = 2342, SignWidth = 1100, SignHeight = 976, BodyWidth = 600, BodyHeight = 880;

        public const float BodyScale = 2f;

        /// <summary>The thrown nectar laid flat, in its own px: how long it is, the row from which its front moves, and how far its cells overlap there.</summary>
        public const int ThrowLength = 600, ThrowCut = 236, ThrowLap = 2;

        /// <summary>The sign's outer radius (page units).</summary>
        public const float SignRadius = 365.7f;

        public static readonly NectarCell Band = new NectarCell(new Box(4f, 2190f, 544f, 2286f), 270f, 0f, 2f);
        public static readonly NectarCell Bubble = new NectarCell(new Box(4f, 1822f, 136f, 1954f), 66f, 66f, 1f);
        public static readonly NectarCell Caustic = new NectarCell(new Box(4f, 1668f, 544f, 1818f), 270f, 0f, 2f);
        public static readonly NectarCell Drop0 = new NectarCell(new Box(548f, 2190f, 624f, 2266f), 38f, 38f, 1f);
        public static readonly NectarCell Drop1 = new NectarCell(new Box(628f, 2190f, 704f, 2266f), 38f, 38f, 1f);
        public static readonly NectarCell Drop2 = new NectarCell(new Box(708f, 2190f, 784f, 2266f), 38f, 38f, 1f);
        public static readonly NectarCell Edge = new NectarCell(new Box(4f, 2290f, 724f, 2338f), 360f, 14f, 1.5f);
        public static readonly NectarCell Foam = new NectarCell(new Box(4f, 2082f, 724f, 2186f), 360f, 54f, 1.5f);
        public static readonly NectarCell JarGlass = new NectarCell(new Box(64f, 1132f, 320f, 1390f), 128f, 159f, 0.777f);
        public static readonly NectarCell JarTop = new NectarCell(new Box(728f, 2290f, 928f, 2308f), 100f, 9f, 0.777f);
        public static readonly NectarCell JarWine = new NectarCell(new Box(324f, 1132f, 580f, 1390f), 128f, 159f, 0.777f);
        public static readonly NectarCell Medal = new NectarCell(new Box(4f, 4f, 724f, 790f), 360f, 340f, 1.15f, sign: true);
        public static readonly NectarCell Plume = new NectarCell(new Box(760f, 1426f, 940f, 1636f), 90f, 0f, 2f);
        public static readonly NectarCell Ray = new NectarCell(new Box(4f, 1132f, 60f, 1422f), 28f, 0f, 4f);
        public static readonly NectarCell Ribbon = new NectarCell(new Box(244f, 794f, 854f, 962f), 300f, 75f, 1.15f, sign: true);
        public static readonly NectarCell Splash = new NectarCell(new Box(548f, 1668f, 908f, 1810f), 180f, 124f, 1.5f);
        public static readonly NectarCell TailLeft = new NectarCell(new Box(728f, 4f, 964f, 182f), 216f, 82f, 1.15f, sign: true);
        public static readonly NectarCell TailRight = new NectarCell(new Box(4f, 794f, 240f, 972f), 20f, 82f, 1.15f, sign: true);
        public static readonly NectarCell Whirl = new NectarCell(new Box(4f, 4f, 388f, 388f), 192f, 192f, 2.5f);

        /// <summary>The twelve ingredients far down in the nectar, in <see cref="Meta.MiniGames.NectarIngredient"/>'s order.</summary>
        public static readonly NectarCell[] Far =
        {
            new NectarCell(new Box(636f, 1822f, 756f, 1942f), 60f, 60f, 2f),
            new NectarCell(new Box(140f, 1822f, 260f, 1942f), 60f, 60f, 2f),
            new NectarCell(new Box(4f, 1958f, 124f, 2078f), 60f, 60f, 2f),
            new NectarCell(new Box(760f, 1822f, 880f, 1942f), 60f, 60f, 2f),
            new NectarCell(new Box(128f, 1958f, 248f, 2078f), 60f, 60f, 2f),
            new NectarCell(new Box(376f, 1958f, 496f, 2078f), 60f, 60f, 2f),
            new NectarCell(new Box(884f, 1822f, 1004f, 1942f), 60f, 60f, 2f),
            new NectarCell(new Box(388f, 1822f, 508f, 1942f), 60f, 60f, 2f),
            new NectarCell(new Box(264f, 1822f, 384f, 1942f), 60f, 60f, 2f),
            new NectarCell(new Box(512f, 1822f, 632f, 1942f), 60f, 60f, 2f),
            new NectarCell(new Box(252f, 1958f, 372f, 2078f), 60f, 60f, 2f),
            new NectarCell(new Box(500f, 1958f, 620f, 2078f), 60f, 60f, 2f),
        };

        /// <summary>The thrown nectar's front, moment after moment of its fall.</summary>
        public static readonly NectarCell[] ThrowFront =
        {
            new NectarCell(new Box(392f, 4f, 640f, 370f), 0f, 0f, 1f),
            new NectarCell(new Box(644f, 4f, 892f, 370f), 0f, 0f, 1f),
            new NectarCell(new Box(4f, 392f, 252f, 758f), 0f, 0f, 1f),
            new NectarCell(new Box(256f, 392f, 504f, 758f), 0f, 0f, 1f),
            new NectarCell(new Box(508f, 392f, 756f, 758f), 0f, 0f, 1f),
            new NectarCell(new Box(760f, 392f, 1008f, 758f), 0f, 0f, 1f),
            new NectarCell(new Box(4f, 762f, 252f, 1128f), 0f, 0f, 1f),
            new NectarCell(new Box(256f, 762f, 504f, 1128f), 0f, 0f, 1f),
            new NectarCell(new Box(508f, 762f, 756f, 1128f), 0f, 0f, 1f),
            new NectarCell(new Box(760f, 762f, 1008f, 1128f), 0f, 0f, 1f),
        };

        /// <summary>The thrown nectar's top, whole and as it snaps.</summary>
        public static readonly NectarCell[] ThrowTop =
        {
            new NectarCell(new Box(584f, 1132f, 832f, 1370f), 0f, 0f, 1f),
            new NectarCell(new Box(4f, 1426f, 252f, 1664f), 0f, 0f, 1f),
            new NectarCell(new Box(256f, 1426f, 504f, 1664f), 0f, 0f, 1f),
            new NectarCell(new Box(508f, 1426f, 756f, 1664f), 0f, 0f, 1f),
        };
    }
}
