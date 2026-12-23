// Written by tools/sprig-garden/dig_sheet.py from the cells of Decor/garden-dig.png; do not edit by hand.
namespace Bloomlings.Client.UI.Design
{
    /// <summary>The cells of Sprig's Garden's digging sheet (<c>Decor/garden-dig.png</c>), in its own pixels.</summary>
    public static class SprigGardenDigSheet
    {
        public const int Width = 1320, Height = 626;

        public static readonly Box Pit1 = new Box(4f, 4f, 260f, 257f);
        public static readonly Box Pit2 = new Box(268f, 4f, 524f, 257f);
        public static readonly Box Pit3 = new Box(532f, 4f, 788f, 257f);
        public static readonly Box Cracks = new Box(796f, 4f, 1052f, 257f);
        public static readonly Box Flat = new Box(1060f, 4f, 1316f, 257f);
        public static readonly Box Clod = new Box(4f, 265f, 260f, 518f);
        public static readonly Box Under = new Box(268f, 265f, 524f, 518f);
        public static readonly Box CornerA = new Box(532f, 265f, 788f, 518f);
        public static readonly Box CornerB = new Box(796f, 265f, 1052f, 518f);
        public static readonly Box Shade = new Box(1060f, 265f, 1156f, 361f);
        public static readonly Box Light = new Box(1164f, 265f, 1260f, 361f);
        public static readonly Box Dust = new Box(4f, 526f, 100f, 622f);
        public static readonly Box Crumb1 = new Box(108f, 526f, 172f, 590f);
        public static readonly Box Crumb2 = new Box(180f, 526f, 244f, 590f);
        public static readonly Box Crumb3 = new Box(252f, 526f, 316f, 590f);
        public static readonly Box Crumb4 = new Box(324f, 526f, 388f, 590f);
        public static readonly Box Crumb5 = new Box(396f, 526f, 460f, 590f);
        public static readonly Box Crumb6 = new Box(468f, 526f, 532f, 590f);

        public static readonly Box[] Pits = { Pit1, Pit2, Pit3 };

        public static readonly Box[] Crumbs = { Crumb1, Crumb2, Crumb3, Crumb4, Crumb5, Crumb6 };
    }
}
