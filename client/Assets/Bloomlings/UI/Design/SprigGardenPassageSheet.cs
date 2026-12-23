// Written by tools/sprig-garden/passage_sheets.py with Decor/garden-passage*.png and .jpg; do not edit by hand.
namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The pictures of Sprig's Garden's passage between gardens in their own pixels: the sheet's cells (<c>Decor/garden-passage.png</c>),
    /// the earth's broken edges (<c>Decor/garden-passage-edges.png</c>) and its face (<c>Decor/garden-passage-earth.jpg</c>).
    /// </summary>
    public static class SprigGardenPassageSheet
    {
        public const int Width = 1240, Height = 1555, EarthWidth = 1080, EarthHeight = 2340, EdgesWidth = 2030, EdgesHeight = 1553;

        /// <summary>How many page units one pixel of the edges' sheet is, and how deep the soil of the trench's four sides is outside their edge (units).</summary>
        public const float EdgeScale = 4 / 3f, LipSoil = 230f;

        /// <summary>The slide's two tongues and the trench's four sides, in the edges' sheet.</summary>
        public static readonly PassageCell LipBottom = new PassageCell(new Box(627f, 375f, 1872f, 630f), 0f, 0f, EdgeScale);
        public static readonly PassageCell LipLeft = new PassageCell(new Box(4f, 4f, 319f, 1549f), 0f, 0f, EdgeScale);
        public static readonly PassageCell LipRight = new PassageCell(new Box(323f, 4f, 623f, 1549f), 0f, 0f, EdgeScale);
        public static readonly PassageCell LipTop = new PassageCell(new Box(627f, 4f, 1872f, 371f), 0f, 0f, EdgeScale);
        public static readonly PassageCell SlideLeft = new PassageCell(new Box(627f, 634f, 1347f, 1420f), 360f, 366f, EdgeScale);
        public static readonly PassageCell SlideRight = new PassageCell(new Box(1351f, 634f, 2026f, 1309f), 337.5f, 315f, EdgeScale);

        /// <summary>How far down each tongue's earth reaches, in the middle of equal parts of its width (page units under its anchor).</summary>
        public static readonly float[] SlideLeftFoot = { 423f, 431f, 424f, 423f, 419f, 433f, 441f, 431f, 415f, 461f, 467f, 464f, 468f, 471f, 479f, 484f, 468f, 443f, 440f, 445f, 464f, 472f, 473f, 449f, 439f, 424f, 317f, 300f, 271f, 265f, 268f, 265f, 239f, 223f, 224f, 207f, 204f, 219f, 224f, 208f, 193f, 181f, 128f, 120f, 120f, 101f, -27f, -32f };
        public static readonly float[] SlideRightFoot = { 378f, 389f, 384f, 389f, 386f, 373f, 337f, 335f, 336f, 340f, 332f, 313f, 306f, 314f, 327f, 337f, 333f, 311f, 289f, 230f, 232f, 223f, 195f, 195f, 195f, 208f, 211f, 219f, 220f, 177f, 167f, 161f, 157f, 141f, 116f, 109f, 111f, 112f, 117f, 133f, 143f, 122f, 94f, 29f, 37f, 42f, 49f, 51f };

        /// <summary>How far the solid earth of each side of the trench reaches in over its edge, and out from it, in the middle of equal parts of its length (page units; a strip's length runs right or down).</summary>
        public static readonly float[] LipTopIn = { 139f, 148f, 153f, 155f, 113f, 107f, 88f, 84f, 102f, 88f, 73f, 76f, 81f, 89f, 96f, 129f, 107f, 118f, 115f, 118f, 121f, 98f, 82f, 99f, 95f, 119f, 165f, 157f, 154f, 141f, 139f, 151f, 165f, 177f, 133f, 123f, 148f, 164f, 160f, 144f, 140f, 122f, 133f, 132f, 22f, 36f, 36f, -230f };
        public static readonly float[] LipTopOut = { 136f, 128f, 124f, 125f, 127f, 135f, 133f, 182f, 145f, 152f, 151f, 165f, 139f, 158f, 155f, 173f, 170f, 154f, 148f, 155f, 137f, 230f, 154f, 192f, 146f, 152f, 144f, 150f, 146f, 139f, 141f, 153f, 149f, 142f, 144f, 144f, 138f, 109f, 109f, 137f, 145f, 152f, 149f, 144f, 128f, 110f, 106f, -230f };
        public static readonly float[] LipLeftIn = { -230f, -13f, 33f, 31f, 69f, 105f, 145f, 133f, 51f, 85f, 87f, 64f, 32f, 25f, 46f, 46f, 27f, 19f, 136f, 144f, 146f, 80f, 82f, 43f, 41f, 40f, 30f, 50f, 52f, 52f, 22f, 54f, 54f, 26f, 41f, 17f, 19f, 29f, 57f, 56f, 80f, 81f, 25f, 23f, 53f, 57f, 57f, 70f };
        public static readonly float[] LipLeftOut = { -230f, 151f, 141f, 140f, 120f, 126f, 142f, 157f, 146f, 134f, 127f, 147f, 142f, 151f, 143f, 149f, 123f, 133f, 145f, 146f, 154f, 159f, 154f, 150f, 139f, 124f, 148f, 129f, 129f, 132f, 138f, 153f, 150f, 144f, 189f, 149f, 200f, 130f, 125f, 135f, 138f, 147f, 132f, 160f, 171f, 154f, 147f, 150f };
        public static readonly float[] LipBottomIn = { -230f, -107f, 15f, 27f, 44f, 30f, 30f, 52f, 41f, 21f, 13f, -3f, -13f, -11f, 37f, 31f, 11f, 24f, 34f, 37f, 66f, 48f, 59f, 40f, 51f, 50f, 61f, 61f, 28f, 26f, 24f, 32f, 39f, 48f, 44f, 29f, 35f, 46f, 64f, 72f, 35f, 2f, -9f, 3f, 59f, 56f, 54f, 66f };
        public static readonly float[] LipBottomOut = { -230f, 132f, 159f, 168f, 165f, 165f, 147f, 149f, 130f, 137f, 148f, 144f, 147f, 142f, 145f, 145f, 140f, 136f, 132f, 141f, 152f, 142f, 150f, 147f, 124f, 126f, 118f, 185f, 137f, 147f, 140f, 136f, 127f, 128f, 133f, 153f, 151f, 147f, 142f, 131f, 145f, 157f, 149f, 149f, 150f, 144f, 145f, 141f };
        public static readonly float[] LipRightIn = { 64f, 52f, 15f, 28f, 24f, 10f, 14f, 42f, 42f, 42f, 41f, 24f, 50f, 52f, 40f, 42f, 57f, 60f, 60f, 78f, 70f, 58f, 57f, 25f, 31f, 20f, 4f, 16f, 43f, 69f, 90f, 86f, 85f, 85f, 57f, 75f, 66f, 51f, 90f, 98f, 65f, 61f, 52f, 50f, 43f, 55f, 36f, -230f };
        public static readonly float[] LipRightOut = { 134f, 142f, 119f, 127f, 162f, 150f, 142f, 139f, 124f, 158f, 144f, 150f, 143f, 148f, 145f, 139f, 223f, 157f, 150f, 148f, 137f, 147f, 143f, 136f, 129f, 166f, 152f, 173f, 140f, 123f, 131f, 152f, 155f, 149f, 109f, 119f, 126f, 135f, 136f, 129f, 161f, 158f, 123f, 127f, 122f, 136f, 131f, -230f };

        /// <summary>The stones in the face of the earth: middle and reach, in its own pixels. No crumb flies across one.</summary>
        public static readonly (float X, float Y, float Reach)[] Stones =
        {
            (330f, 190f, 101f), (100f, 830f, 100f), (1000f, 1420f, 86f), (70f, 1610f, 82f), (945f, 1690f, 84f), (610f, 2190f, 101f), (1015f, 2230f, 95f),
            (90f, 2260f, 81f), (560f, 120f, 79f), (80f, 240f, 77f), (345f, 1935f, 65f), (720f, 330f, 65f), (60f, 1060f, 58f), (1035f, 1230f, 42f),
            (470f, 2010f, 58f), (760f, 2250f, 49f), (470f, 330f, 46f), (235f, 350f, 40f), (185f, 1420f, 41f), (820f, 1840f, 42f), (70f, 1290f, 49f),
            (215f, 700f, 40f), (980f, 660f, 45f), (610f, 470f, 32f), (1000f, 1890f, 40f), (250f, 1850f, 41f),
        };

        /// <summary>The sheet's cells.</summary>
        public static readonly PassageCell Beetle = new PassageCell(new Box(643f, 1386f, 801f, 1511f), 76f, 102f, 1f);
        public static readonly PassageCell Chest = new PassageCell(new Box(4f, 648f, 372f, 925f), 184f, 138.5f, 1f);
        public static readonly PassageCell FlowerLeft = new PassageCell(new Box(842f, 929f, 1014f, 1165f), 119f, 145f, 1f);
        public static readonly PassageCell FlowerRight = new PassageCell(new Box(1011f, 648f, 1194f, 890f), 62f, 147f, 1f);
        public static readonly PassageCell Heap = new PassageCell(new Box(376f, 648f, 1007f, 910f), 316f, 74f, 1f);
        public static readonly PassageCell Leg = new PassageCell(new Box(1198f, 648f, 1218f, 689f), 7f, 4f, 1f);
        public static readonly PassageCell Puff = new PassageCell(new Box(1088f, 1181f, 1203f, 1268f), 58f, 43f, 2f);
        public static readonly PassageCell SignBoard = new PassageCell(new Box(269f, 4f, 1007f, 542f), 367f, 256f, 1f);
        public static readonly PassageCell SignPlank = new PassageCell(new Box(4f, 929f, 838f, 1177f), 415f, 114f, 1f);
        public static readonly PassageCell SignPost = new PassageCell(new Box(1011f, 4f, 1145f, 504f), 61f, 479f, 1f);
        public static readonly PassageCell Sprout1 = new PassageCell(new Box(422f, 1386f, 639f, 1541f), 104f, 131f, 1f);
        public static readonly PassageCell Sprout2 = new PassageCell(new Box(225f, 1386f, 418f, 1550f), 95f, 140f, 1f);
        public static readonly PassageCell Trowel = new PassageCell(new Box(4f, 4f, 265f, 644f), 117.26f, 640f, 1f);
        public static readonly PassageCell TrowelShade = new PassageCell(new Box(1149f, 4f, 1229f, 178f), 36.56f, 167f, 4f);
        public static readonly PassageCell Turf1 = new PassageCell(new Box(874f, 1181f, 1084f, 1347f), 99f, 76f, 1f);
        public static readonly PassageCell Turf2 = new PassageCell(new Box(432f, 1181f, 633f, 1376f), 88f, 100f, 1f);
        public static readonly PassageCell Turf3 = new PassageCell(new Box(4f, 1386f, 221f, 1551f), 101f, 67f, 1f);
        public static readonly PassageCell Turf4 = new PassageCell(new Box(1018f, 929f, 1222f, 1134f), 92f, 96f, 1f);
        public static readonly PassageCell Turf5 = new PassageCell(new Box(637f, 1181f, 870f, 1374f), 103f, 106f, 1f);
        public static readonly PassageCell Welt = new PassageCell(new Box(4f, 1181f, 428f, 1382f), 211f, 58.2f, 1f);

        public static readonly PassageCell[] Turves = { Turf1, Turf2, Turf3, Turf4, Turf5 };
    }
}
