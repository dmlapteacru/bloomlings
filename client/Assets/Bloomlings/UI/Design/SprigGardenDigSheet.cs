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
        public static readonly Box TrowelShade = new Box(1060f, 265f, 1316f, 518f);
        public static readonly Box Shade = new Box(4f, 526f, 100f, 622f);
        public static readonly Box Light = new Box(108f, 526f, 204f, 622f);
        public static readonly Box Dust = new Box(212f, 526f, 308f, 622f);
        public static readonly Box Crumb1 = new Box(316f, 526f, 380f, 590f);
        public static readonly Box Crumb2 = new Box(388f, 526f, 452f, 590f);
        public static readonly Box Crumb3 = new Box(460f, 526f, 524f, 590f);
        public static readonly Box Crumb4 = new Box(532f, 526f, 596f, 590f);
        public static readonly Box Crumb5 = new Box(604f, 526f, 668f, 590f);
        public static readonly Box Crumb6 = new Box(676f, 526f, 740f, 590f);
        public static readonly Box Glint = new Box(748f, 526f, 812f, 590f);

        /// <summary>The slit the blade cuts, from a bed's middle (beds), and the way up the handle there: the piece's upper edge lies along it.</summary>
        public const float SlitX = 27f / 256f, SlitY = -33f / 256f, HandleX = 0.513f, HandleY = -0.858f;

        public static readonly Box[] Pits = { Pit1, Pit2, Pit3 };

        public static readonly Box[] Crumbs = { Crumb1, Crumb2, Crumb3, Crumb4, Crumb5, Crumb6 };
    }
}
