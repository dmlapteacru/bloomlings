// Written by tools/sprig-garden/passage_sheets.py with Decor/garden-passage*.png and .jpg; do not edit by hand.
namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The pictures of Sprig's Garden's passage between gardens in their own pixels: the sheet's cells (<c>Decor/garden-passage.png</c>),
    /// the lip of earth round the hole (<c>Decor/garden-passage-ring.png</c>) and the face of the earth (<c>Decor/garden-passage-earth.jpg</c>).
    /// </summary>
    public static class SprigGardenPassageSheet
    {
        public const int Width = 1240, Height = 1634, EarthWidth = 1080, EarthHeight = 2340, RingWidth = 1005, RingHeight = 1323;

        /// <summary>The ring: page units one of its pixels is, the half axes of its hole (units) and the power of that rounded oval.</summary>
        public const float RingScale = 4f / 3f, HoleA = 430f, HoleB = 640f, HoleN = 2.6f;

        /// <summary>
        /// Inside the lip, as shares of those axes: the earth is drawn round a plus sign of two boxes (long by short and short by long),
        /// which the ring and its hole fill whole; and the clear box in the hole's middle, which is never drawn.
        /// </summary>
        public const float PlusLong = 1.04f, PlusShort = 0.82f, Clear = 0.57f;

        public static readonly PassageCell Chest = new PassageCell(new Box(236f, 648f, 604f, 925f), 184f, 138.5f, 1f);
        public static readonly PassageCell Clod1 = new PassageCell(new Box(873f, 1250f, 1077f, 1424f), 98f, 84f, 1f);
        public static readonly PassageCell Clod2 = new PassageCell(new Box(412f, 1460f, 613f, 1622f), 100f, 71f, 1f);
        public static readonly PassageCell Clod3 = new PassageCell(new Box(971f, 648f, 1179f, 833f), 93f, 86f, 1f);
        public static readonly PassageCell Clod4 = new PassageCell(new Box(4f, 1460f, 211f, 1630f), 102f, 75f, 1f);
        public static readonly PassageCell Clod5 = new PassageCell(new Box(662f, 1250f, 869f, 1426f), 104f, 74f, 1f);
        public static readonly PassageCell FlowerLeft = new PassageCell(new Box(795f, 648f, 967f, 884f), 119f, 145f, 1f);
        public static readonly PassageCell FlowerRight = new PassageCell(new Box(608f, 648f, 791f, 890f), 62f, 147f, 1f);
        public static readonly PassageCell Heap = new PassageCell(new Box(4f, 982f, 635f, 1246f), 316f, 76f, 1f);
        public static readonly PassageCell Puff = new PassageCell(new Box(1081f, 1250f, 1196f, 1337f), 58f, 43f, 2f);
        public static readonly PassageCell RimLight = new PassageCell(new Box(4f, 648f, 232f, 978f), 112.5f, 166.5f, 4f);
        public static readonly PassageCell SignBoard = new PassageCell(new Box(269f, 4f, 1007f, 542f), 367f, 256f, 1f);
        public static readonly PassageCell SignPlank = new PassageCell(new Box(4f, 1250f, 658f, 1456f), 325f, 93f, 1f);
        public static readonly PassageCell SignPost = new PassageCell(new Box(1011f, 4f, 1145f, 504f), 61f, 479f, 1f);
        public static readonly PassageCell Sprout1 = new PassageCell(new Box(617f, 1460f, 834f, 1615f), 104f, 131f, 1f);
        public static readonly PassageCell Sprout2 = new PassageCell(new Box(215f, 1460f, 408f, 1624f), 95f, 140f, 1f);
        public static readonly PassageCell Trowel = new PassageCell(new Box(4f, 4f, 265f, 644f), 117.26f, 640f, 1f);
        public static readonly PassageCell TrowelShade = new PassageCell(new Box(1067f, 982f, 1147f, 1156f), 36.56f, 167f, 4f);
        public static readonly PassageCell Welt = new PassageCell(new Box(639f, 982f, 1063f, 1185f), 211f, 60.2f, 1f);
        public static readonly PassageCell Worm = new PassageCell(new Box(1149f, 4f, 1223f, 209f), 30.92f, 185.16f, 1f);
        public static readonly PassageCell WormCrumbs = new PassageCell(new Box(838f, 1460f, 1065f, 1572f), 113f, 34.8f, 1f);
        public static readonly PassageCell WormHole = new PassageCell(new Box(1069f, 1460f, 1196f, 1517f), 63f, 26f, 1f);

        public static readonly PassageCell[] Clods = { Clod1, Clod2, Clod3, Clod4, Clod5 };
    }
}
