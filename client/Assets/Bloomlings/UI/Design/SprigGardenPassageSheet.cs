// Written by tools/sprig-garden/passage_sheets.py with Decor/garden-passage*.png and .jpg; do not edit by hand.
namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The pictures of Sprig's Garden's passage between gardens in their own pixels: the sheet's cells (<c>Decor/garden-passage.png</c>),
    /// the earth's broken edges (<c>Decor/garden-passage-edges.png</c>) and its face (<c>Decor/garden-passage-earth.jpg</c>).
    /// </summary>
    public static class SprigGardenPassageSheet
    {
        public const int Width = 1240, Height = 1545, EarthWidth = 1080, EarthHeight = 2340, EdgesWidth = 2030, EdgesHeight = 1553;

        /// <summary>How many page units one pixel of the edges' sheet is, and how deep the soil of the trench's four sides is outside their edge (units).</summary>
        public const float EdgeScale = 4 / 3f, LipSoil = 230f;

        /// <summary>The slide's two tongues and the trench's four sides, in the edges' sheet.</summary>
        public static readonly PassageCell LipBottom = new PassageCell(new Box(627f, 375f, 1872f, 630f), 0f, 0f, EdgeScale);
        public static readonly PassageCell LipLeft = new PassageCell(new Box(4f, 4f, 319f, 1549f), 0f, 0f, EdgeScale);
        public static readonly PassageCell LipRight = new PassageCell(new Box(323f, 4f, 623f, 1549f), 0f, 0f, EdgeScale);
        public static readonly PassageCell LipTop = new PassageCell(new Box(627f, 4f, 1872f, 371f), 0f, 0f, EdgeScale);
        public static readonly PassageCell SlideLeft = new PassageCell(new Box(627f, 634f, 1347f, 1472f), 360f, 418f, EdgeScale);
        public static readonly PassageCell SlideRight = new PassageCell(new Box(1351f, 634f, 2026f, 1354f), 337.5f, 360f, EdgeScale);

        /// <summary>How far down each tongue's earth reaches, in the middle of equal parts of its width (page units under its anchor).</summary>
        public static readonly float[] SlideLeftFoot = { 423f, 431f, 424f, 423f, 419f, 433f, 441f, 431f, 415f, 461f, 467f, 464f, 468f, 471f, 479f, 484f, 468f, 443f, 440f, 445f, 464f, 472f, 473f, 449f, 439f, 424f, 317f, 300f, 271f, 265f, 268f, 265f, 239f, 223f, 224f, 207f, 204f, 219f, 224f, 208f, 193f, 181f, 128f, 120f, 120f, 101f, -27f, -32f };
        public static readonly float[] SlideRightFoot = { 378f, 389f, 384f, 389f, 386f, 373f, 337f, 335f, 336f, 340f, 332f, 313f, 306f, 314f, 327f, 337f, 333f, 311f, 289f, 230f, 232f, 223f, 195f, 195f, 195f, 208f, 211f, 219f, 220f, 177f, 167f, 161f, 157f, 141f, 116f, 109f, 111f, 112f, 117f, 133f, 143f, 122f, 94f, 29f, 37f, 42f, 49f, 51f };

        /// <summary>The sheet's cells.</summary>
        public static readonly PassageCell Beetle = new PassageCell(new Box(1046f, 929f, 1204f, 1054f), 76f, 102f, 1f);
        public static readonly PassageCell Chest = new PassageCell(new Box(4f, 648f, 372f, 925f), 184f, 138.5f, 1f);
        public static readonly PassageCell FlowerLeft = new PassageCell(new Box(4f, 929f, 176f, 1165f), 119f, 145f, 1f);
        public static readonly PassageCell FlowerRight = new PassageCell(new Box(1011f, 648f, 1194f, 890f), 62f, 147f, 1f);
        public static readonly PassageCell Heap = new PassageCell(new Box(376f, 648f, 1007f, 912f), 316f, 76f, 1f);
        public static readonly PassageCell Leg = new PassageCell(new Box(1198f, 648f, 1218f, 689f), 7f, 4f, 1f);
        public static readonly PassageCell Puff = new PassageCell(new Box(1088f, 1169f, 1203f, 1256f), 58f, 43f, 2f);
        public static readonly PassageCell SignBoard = new PassageCell(new Box(269f, 4f, 1007f, 542f), 367f, 256f, 1f);
        public static readonly PassageCell SignPlank = new PassageCell(new Box(180f, 929f, 834f, 1135f), 325f, 93f, 1f);
        public static readonly PassageCell SignPost = new PassageCell(new Box(1011f, 4f, 1145f, 504f), 61f, 479f, 1f);
        public static readonly PassageCell Sprout1 = new PassageCell(new Box(422f, 1376f, 639f, 1531f), 104f, 131f, 1f);
        public static readonly PassageCell Sprout2 = new PassageCell(new Box(225f, 1376f, 418f, 1540f), 95f, 140f, 1f);
        public static readonly PassageCell Trowel = new PassageCell(new Box(4f, 4f, 265f, 644f), 117.26f, 640f, 1f);
        public static readonly PassageCell TrowelShade = new PassageCell(new Box(1149f, 4f, 1229f, 178f), 36.56f, 167f, 4f);
        public static readonly PassageCell Turf1 = new PassageCell(new Box(874f, 1169f, 1084f, 1335f), 99f, 76f, 1f);
        public static readonly PassageCell Turf2 = new PassageCell(new Box(432f, 1169f, 633f, 1364f), 88f, 100f, 1f);
        public static readonly PassageCell Turf3 = new PassageCell(new Box(4f, 1376f, 221f, 1541f), 101f, 67f, 1f);
        public static readonly PassageCell Turf4 = new PassageCell(new Box(838f, 929f, 1042f, 1134f), 92f, 96f, 1f);
        public static readonly PassageCell Turf5 = new PassageCell(new Box(637f, 1169f, 870f, 1362f), 103f, 106f, 1f);
        public static readonly PassageCell Welt = new PassageCell(new Box(4f, 1169f, 428f, 1372f), 211f, 60.2f, 1f);

        public static readonly PassageCell[] Turves = { Turf1, Turf2, Turf3, Turf4, Turf5 };
    }
}
