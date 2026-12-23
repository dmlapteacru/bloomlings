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
        public const int Width = 1024, Height = 1220, SignWidth = 1100, SignHeight = 958, BodyWidth = 600, BodyHeight = 880;

        public const float BodyScale = 2f;

        /// <summary>The clear pixels at each side of the stream's cell, outside its edges.</summary>
        public const float StreamClear = 2f;

        /// <summary>The sign's outer radius (page units), and the front drop's neck's end over its middle (its cell's pixels).</summary>
        public const float SignRadius = 365.7f, DropNeck = 112f;

        public static readonly NectarCell Band = new NectarCell(new Box(4f, 1068f, 544f, 1164f), 270f, 0f, 2f);
        public static readonly NectarCell Bead = new NectarCell(new Box(804f, 4f, 936f, 218f), 66f, 150f, 1f);
        public static readonly NectarCell Brim = new NectarCell(new Box(4f, 960f, 244f, 1064f), 120f, 66f, 0.625f);
        public static readonly NectarCell Bubble = new NectarCell(new Box(732f, 488f, 864f, 620f), 66f, 66f, 1f);
        public static readonly NectarCell Caustic = new NectarCell(new Box(188f, 488f, 728f, 638f), 270f, 0f, 2f);
        public static readonly NectarCell Drape = new NectarCell(new Box(560f, 4f, 800f, 254f), 120f, 66f, 0.625f);
        public static readonly NectarCell Drop0 = new NectarCell(new Box(752f, 1068f, 828f, 1144f), 38f, 38f, 1f);
        public static readonly NectarCell Drop1 = new NectarCell(new Box(832f, 1068f, 908f, 1144f), 38f, 38f, 1f);
        public static readonly NectarCell Drop2 = new NectarCell(new Box(912f, 1068f, 988f, 1144f), 38f, 38f, 1f);
        public static readonly NectarCell Edge = new NectarCell(new Box(4f, 1168f, 724f, 1216f), 360f, 14f, 1.5f);
        public static readonly NectarCell Foam = new NectarCell(new Box(248f, 960f, 968f, 1064f), 360f, 54f, 1.5f);
        public static readonly NectarCell Medal = new NectarCell(new Box(4f, 4f, 724f, 790f), 360f, 340f, 1.15f, sign: true);
        public static readonly NectarCell Mound = new NectarCell(new Box(548f, 1068f, 748f, 1152f), 100f, 54f, 1.6f);
        public static readonly NectarCell Plume = new NectarCell(new Box(4f, 488f, 184f, 698f), 90f, 0f, 2f);
        public static readonly NectarCell Ray = new NectarCell(new Box(500f, 4f, 556f, 294f), 28f, 0f, 4f);
        public static readonly NectarCell Ribbon = new NectarCell(new Box(244f, 794f, 844f, 944f), 300f, 75f, 1.15f, sign: true);
        public static readonly NectarCell Ring = new NectarCell(new Box(308f, 702f, 436f, 830f), 64f, 64f, 2f);
        public static readonly NectarCell Splash = new NectarCell(new Box(4f, 702f, 304f, 832f), 150f, 112f, 1.25f);
        public static readonly NectarCell Stream = new NectarCell(new Box(4f, 4f, 108f, 484f), 52f, 0f, 1.6f);
        public static readonly NectarCell TailLeft = new NectarCell(new Box(728f, 4f, 964f, 164f), 216f, 82f, 1.15f, sign: true);
        public static readonly NectarCell TailRight = new NectarCell(new Box(4f, 794f, 240f, 954f), 20f, 82f, 1.15f, sign: true);
        public static readonly NectarCell Whirl = new NectarCell(new Box(112f, 4f, 496f, 388f), 192f, 192f, 2.5f);

        /// <summary>The twelve ingredients far down in the nectar, in <see cref="Meta.MiniGames.NectarIngredient"/>'s order.</summary>
        public static readonly NectarCell[] Far =
        {
            new NectarCell(new Box(4f, 836f, 124f, 956f), 60f, 60f, 2f),
            new NectarCell(new Box(440f, 702f, 560f, 822f), 60f, 60f, 2f),
            new NectarCell(new Box(376f, 836f, 496f, 956f), 60f, 60f, 2f),
            new NectarCell(new Box(128f, 836f, 248f, 956f), 60f, 60f, 2f),
            new NectarCell(new Box(500f, 836f, 620f, 956f), 60f, 60f, 2f),
            new NectarCell(new Box(748f, 836f, 868f, 956f), 60f, 60f, 2f),
            new NectarCell(new Box(252f, 836f, 372f, 956f), 60f, 60f, 2f),
            new NectarCell(new Box(688f, 702f, 808f, 822f), 60f, 60f, 2f),
            new NectarCell(new Box(564f, 702f, 684f, 822f), 60f, 60f, 2f),
            new NectarCell(new Box(812f, 702f, 932f, 822f), 60f, 60f, 2f),
            new NectarCell(new Box(624f, 836f, 744f, 956f), 60f, 60f, 2f),
            new NectarCell(new Box(872f, 836f, 992f, 956f), 60f, 60f, 2f),
        };
    }
}
