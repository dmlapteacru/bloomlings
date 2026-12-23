// Written by tools/home-bubbles/bubble_sheet.py from the cells of Decor/bubble-idle.png; do not edit by hand.
namespace Bloomlings.Client.UI.Design
{
    /// <summary>The cells of Home's bubbles' sheet (<c>Decor/bubble-idle.png</c>): each picture's rest and its moving parts (<see cref="BubbleRig"/>).</summary>
    public static class BubbleIdleSheet
    {
        public const int Width = 1493, Height = 1097;

        /// <summary>The little lights of the acts: a sparkle, a candle's light and a pale bubble.</summary>
        public static readonly Box Star = new Box(1012f, 922f, 1084f, 994f), Glow = new Box(1318f, 922f, 1382f, 986f), Bead = new Box(842f, 1034f, 870f, 1062f);

        /// <summary>Every picture that has moving parts.</summary>
        public static readonly BubbleRig[] Rigs =
        {
            new BubbleRig("bubble-heartweek", 256f, 225f, new Box(1158f, 274f, 1349f, 499f), new Box(32f, 0f, 223f, 225f),
                new BubblePart("wing left", BubbleLayer.Behind, new Box(752f, 774f, 822f, 887f), new Box(0f, 34f, 70f, 147f), 48.64f, 119.25f, 0f),
                new BubblePart("wing right", BubbleLayer.Behind, new Box(834f, 774f, 904f, 887f), new Box(186f, 34f, 256f, 147f), 207.36f, 119.25f, 0f),
                new BubblePart("heart", BubbleLayer.Glint, new Box(1231f, 922f, 1306f, 988f), new Box(90f, 111f, 165f, 177f), 128f, 112.5f, 0f)),
            new BubbleRig("bubble-bloompass", 256f, 166f, new Box(989f, 540f, 1245f, 706f), new Box(0f, 0f, 256f, 166f),
                new BubblePart("wing left", BubbleLayer.Over, new Box(934f, 922f, 1000f, 997f), new Box(26f, 52f, 92f, 127f), 74.24f, 92.96f, 0f),
                new BubblePart("wing right", BubbleLayer.Over, new Box(676f, 922f, 742f, 1003f), new Box(159f, 37f, 225f, 118f), 181.76f, 87.98f, 0f),
                new BubblePart("heart", BubbleLayer.Over, new Box(611f, 774f, 740f, 888f), new Box(60f, 26f, 189f, 140f), 126.72f, 86.32f, 0f)),
            new BubbleRig("bubble-slingshot", 228f, 256f, new Box(499f, 274f, 727f, 515f), new Box(0f, 15f, 228f, 256f),
                new BubblePart("acorn", BubbleLayer.Over, new Box(843f, 922f, 922f, 999f), new Box(77f, 0f, 156f, 77f), 115.14f, 38.4f, 0f)),
            new BubbleRig("bubble-garden", 256f, 203f, new Box(509f, 540f, 765f, 735f), new Box(0f, 8f, 256f, 203f),
                new BubblePart("sprout", BubbleLayer.Over, new Box(213f, 922f, 357f, 1014f), new Box(39f, 0f, 183f, 92f), 119.04f, 87.29f, 0f)),
            new BubbleRig("bubble-droplet", 181f, 256f, new Box(1257f, 540f, 1438f, 692f), new Box(0f, 104f, 181f, 256f),
                new BubblePart("drop", BubbleLayer.Over, new Box(1140f, 774f, 1220f, 882f), new Box(52f, 0f, 132f, 108f), 92.31f, 104.96f, 0f)),
            new BubbleRig("bubble-ladybug", 256f, 222f, new Box(6f, 540f, 262f, 762f), new Box(0f, 0f, 256f, 222f),
                new BubblePart("wing left", BubbleLayer.Over, new Box(75f, 1034f, 164f, 1089f), new Box(39f, 137f, 128f, 192f), 125.44f, 157.62f, 0f),
                new BubblePart("wing right", BubbleLayer.Over, new Box(213f, 1034f, 279f, 1088f), new Box(184f, 128f, 250f, 182f), 188.16f, 159.84f, 0f),
                new BubblePart("body", BubbleLayer.Over, new Box(462f, 922f, 557f, 1011f), new Box(111f, 99f, 206f, 188f), 153.6f, 199.8f, 0f)),
            new BubbleRig("bubble-butterfly", 256f, 256f, new Box(941f, 274f, 1146f, 506f), new Box(13f, 13f, 218f, 245f),
                new BubblePart("orange left", BubbleLayer.Over, new Box(6f, 922f, 93f, 1022f), new Box(62f, 85f, 149f, 185f), 148.48f, 126.72f, -14f),
                new BubblePart("orange right", BubbleLayer.Over, new Box(1059f, 774f, 1128f, 885f), new Box(147f, 50f, 216f, 161f), 148.48f, 126.72f, -14f),
                new BubblePart("orange body", BubbleLayer.Over, new Box(1413f, 774f, 1471f, 875f), new Box(109f, 68f, 167f, 169f), 148.48f, 126.72f, 0f),
                new BubblePart("blue left", BubbleLayer.Over, new Box(1394f, 922f, 1437f, 985f), new Box(16f, 25f, 59f, 88f), 56.32f, 70.4f, 17f),
                new BubblePart("blue right", BubbleLayer.Over, new Box(6f, 1034f, 63f, 1091f), new Box(50f, 47f, 107f, 104f), 56.32f, 70.4f, 17f),
                new BubblePart("blue body", BubbleLayer.Over, new Box(1449f, 922f, 1487f, 981f), new Box(43f, 35f, 81f, 94f), 56.32f, 70.4f, 0f)),
            new BubbleRig("bubble-flowerpop", 256f, 256f, new Box(251f, 274f, 487f, 524f), new Box(2f, 2f, 238f, 252f),
                new BubblePart("can", BubbleLayer.Over, new Box(1232f, 774f, 1401f, 876f), new Box(86f, 152f, 255f, 254f), 225.28f, 245.76f, 0f),
                new BubblePart("core", BubbleLayer.Over, new Box(105f, 922f, 201f, 1020f), new Box(64f, 55f, 160f, 153f), 112.128f, 103.68f, 0f)),
            new BubbleRig("bubble-noads", 226f, 256f, new Box(274f, 540f, 497f, 741f), new Box(2f, 54f, 225f, 255f),
                new BubblePart("sprout", BubbleLayer.Behind, new Box(1096f, 922f, 1219f, 993f), new Box(55f, 1f, 178f, 72f), 115.26f, 60.16f, 0f)),
            new BubbleRig("bubble-daily", 236f, 256f, new Box(1010f, 6f, 1246f, 261f), new Box(0f, 0f, 236f, 255f),
                new BubblePart("bow", BubbleLayer.Over, new Box(916f, 774f, 1047f, 886f), new Box(0f, 143f, 131f, 255f), 61.36f, 194.56f, 0f),
                new BubblePart("lotus", BubbleLayer.Over, new Box(274f, 774f, 452f, 901f), new Box(58f, 41f, 236f, 168f), 151.04f, 163.84f, 0f)),
            new BubbleRig("bubble-offer-bloom-chest", 247f, 256f, new Box(492f, 6f, 739f, 262f), new Box(0f, 0f, 247f, 256f),
                new BubblePart("hand", BubbleLayer.Over, new Box(369f, 922f, 450f, 1014f), new Box(146f, 25f, 227f, 117f), 156.845f, 108.8f, 0f)),
            new BubbleRig("bubble-lucky", 233f, 256f, new Box(247f, 6f, 480f, 262f), new Box(0f, 0f, 233f, 256f),
                new BubblePart("stalk left", BubbleLayer.Over, new Box(577f, 1034f, 608f, 1079f), new Box(66f, 107f, 97f, 152f), 89.705f, 140.8f, 0f),
                new BubblePart("stalk right", BubbleLayer.Over, new Box(620f, 1034f, 641f, 1078f), new Box(97f, 103f, 118f, 147f), 106.015f, 138.24f, 0f),
                new BubblePart("head", BubbleLayer.Over, new Box(340f, 1034f, 396f, 1084f), new Box(75f, 132f, 131f, 182f), 102.52f, 166.4f, 0f)),
            new BubbleRig("bubble-rooftop", 256f, 167f, new Box(6f, 774f, 262f, 910f), new Box(0f, 31f, 256f, 167f),
                new BubblePart("roses", BubbleLayer.Over, new Box(653f, 1034f, 720f, 1077f), new Box(94f, 0f, 161f, 43f), 126.72f, 39.245f, 0f),
                new BubblePart("vase", BubbleLayer.Over, new Box(804f, 1034f, 830f, 1062f), new Box(114f, 35f, 140f, 63f), 126.72f, 50.1f, 0f)),
            new BubbleRig("bubble-treasure", 210f, 256f, new Box(739f, 274f, 929f, 515f), new Box(11f, 6f, 201f, 247f),
                new BubblePart("scarf", BubbleLayer.Behind, new Box(408f, 1034f, 471f, 1082f), new Box(11f, 111f, 74f, 159f), 61.95f, 133.12f, 0f)),
            new BubbleRig("bubble-gardenrace", 255f, 256f, new Box(6f, 6f, 235f, 262f), new Box(26f, 0f, 255f, 256f),
                new BubblePart("flag", BubbleLayer.Behind, new Box(569f, 922f, 664f, 1008f), new Box(0f, 71f, 95f, 157f), 77.775f, 143.36f, 0f),
                new BubblePart("stalk left", BubbleLayer.Behind, new Box(176f, 1034f, 201f, 1088f), new Box(200f, 90f, 225f, 144f), 212.925f, 135.68f, 0f),
                new BubblePart("stalk right", BubbleLayer.Behind, new Box(291f, 1034f, 328f, 1086f), new Box(218f, 94f, 255f, 146f), 228.225f, 138.24f, 0f)),
            new BubbleRig("bubble-balloonbattle", 203f, 256f, new Box(777f, 540f, 977f, 722f), new Box(1f, 4f, 201f, 186f),
                new BubblePart("basket", BubbleLayer.Over, new Box(464f, 774f, 599f, 894f), new Box(34f, 136f, 169f, 256f), 101.5f, 143.36f, 0f)),
            new BubbleRig("bubble-easter", 233f, 256f, new Box(6f, 274f, 239f, 528f), new Box(0f, 2f, 233f, 256f),
                new BubblePart("comb", BubbleLayer.Behind, new Box(754f, 922f, 831f, 1000f), new Box(60f, 0f, 137f, 78f), 107.18f, 43.52f, 0f)),
            new BubbleRig("bubble-summer-fest", 247f, 256f, new Box(751f, 6f, 998f, 262f), new Box(0f, 0f, 247f, 256f),
                new BubblePart("flag", BubbleLayer.Behind, new Box(732f, 1034f, 792f, 1069f), new Box(122f, 4f, 182f, 39f), 123.006f, 20.48f, 0f)),
            new BubbleRig("promo-challenge-board", 256f, 256f, new Box(1258f, 6f, 1484f, 261f), new Box(15f, 0f, 241f, 255f),
                new BubblePart("sun", BubbleLayer.Over, new Box(483f, 1034f, 565f, 1080f), new Box(87f, 0f, 169f, 46f), 128f, 44.032f, 0f)),
        };
    }
}
