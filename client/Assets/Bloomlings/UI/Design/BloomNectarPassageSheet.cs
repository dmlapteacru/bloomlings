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
        public const int Width = 1024, Height = 1158, SignWidth = 1100, SignHeight = 958, BodyWidth = 600, BodyHeight = 880;

        public const float BodyScale = 2f;

        /// <summary>The clear pixels at each side of the stream's cell, outside its edges.</summary>
        public const float StreamClear = 2f;

        /// <summary>The sign's outer radius (page units).</summary>
        public const float SignRadius = 365.7f;

        public static readonly NectarCell Band = new NectarCell(new Box(4f, 1006f, 544f, 1102f), 270f, 0f, 2f);
        public static readonly NectarCell Brim = new NectarCell(new Box(624f, 774f, 864f, 878f), 120f, 66f, 0.625f);
        public static readonly NectarCell Bubble = new NectarCell(new Box(548f, 488f, 680f, 620f), 66f, 66f, 1f);
        public static readonly NectarCell Caustic = new NectarCell(new Box(4f, 488f, 544f, 638f), 270f, 0f, 2f);
        public static readonly NectarCell Drape = new NectarCell(new Box(560f, 4f, 800f, 254f), 120f, 66f, 0.625f);
        public static readonly NectarCell Drop0 = new NectarCell(new Box(548f, 1006f, 624f, 1082f), 38f, 38f, 1f);
        public static readonly NectarCell Drop1 = new NectarCell(new Box(628f, 1006f, 704f, 1082f), 38f, 38f, 1f);
        public static readonly NectarCell Drop2 = new NectarCell(new Box(708f, 1006f, 784f, 1082f), 38f, 38f, 1f);
        public static readonly NectarCell Edge = new NectarCell(new Box(4f, 1106f, 724f, 1154f), 360f, 14f, 1.5f);
        public static readonly NectarCell Foam = new NectarCell(new Box(4f, 898f, 724f, 1002f), 360f, 54f, 1.5f);
        public static readonly NectarCell Medal = new NectarCell(new Box(4f, 4f, 724f, 790f), 360f, 340f, 1.15f, sign: true);
        public static readonly NectarCell Plume = new NectarCell(new Box(804f, 4f, 984f, 214f), 90f, 0f, 2f);
        public static readonly NectarCell Ray = new NectarCell(new Box(500f, 4f, 556f, 294f), 28f, 0f, 4f);
        public static readonly NectarCell Ribbon = new NectarCell(new Box(244f, 794f, 844f, 944f), 300f, 75f, 1.15f, sign: true);
        public static readonly NectarCell Ring = new NectarCell(new Box(4f, 642f, 132f, 770f), 64f, 64f, 2f);
        public static readonly NectarCell Splash = new NectarCell(new Box(684f, 488f, 984f, 618f), 150f, 112f, 1.25f);
        public static readonly NectarCell Stream = new NectarCell(new Box(4f, 4f, 108f, 484f), 52f, 0f, 1.6f);
        public static readonly NectarCell TailLeft = new NectarCell(new Box(728f, 4f, 964f, 164f), 216f, 82f, 1.15f, sign: true);
        public static readonly NectarCell TailRight = new NectarCell(new Box(4f, 794f, 240f, 954f), 20f, 82f, 1.15f, sign: true);
        public static readonly NectarCell Whirl = new NectarCell(new Box(112f, 4f, 496f, 388f), 192f, 192f, 2.5f);

        /// <summary>The twelve ingredients far down in the nectar, in <see cref="Meta.MiniGames.NectarIngredient"/>'s order.</summary>
        public static readonly NectarCell[] Far =
        {
            new NectarCell(new Box(632f, 642f, 752f, 762f), 60f, 60f, 2f),
            new NectarCell(new Box(136f, 642f, 256f, 762f), 60f, 60f, 2f),
            new NectarCell(new Box(4f, 774f, 124f, 894f), 60f, 60f, 2f),
            new NectarCell(new Box(756f, 642f, 876f, 762f), 60f, 60f, 2f),
            new NectarCell(new Box(128f, 774f, 248f, 894f), 60f, 60f, 2f),
            new NectarCell(new Box(376f, 774f, 496f, 894f), 60f, 60f, 2f),
            new NectarCell(new Box(880f, 642f, 1000f, 762f), 60f, 60f, 2f),
            new NectarCell(new Box(384f, 642f, 504f, 762f), 60f, 60f, 2f),
            new NectarCell(new Box(260f, 642f, 380f, 762f), 60f, 60f, 2f),
            new NectarCell(new Box(508f, 642f, 628f, 762f), 60f, 60f, 2f),
            new NectarCell(new Box(252f, 774f, 372f, 894f), 60f, 60f, 2f),
            new NectarCell(new Box(500f, 774f, 620f, 894f), 60f, 60f, 2f),
        };
    }
}
