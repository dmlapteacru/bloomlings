// Written by tools/slingshot-skins/passage_sheets.py with Decor/slingshot-passage-*.png; do not edit by hand.
namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The pictures of Twig's Slingshot+'s passage between tables (<c>Decor/slingshot-passage-*.png</c>, <see cref="Pictures"/>) in their own
    /// pixels: each cell's picture, its box, how many pixels of a 1080 px page one of its own is, and where its middle stands from the target's.
    /// </summary>
    public static class SlingshotPassageSheet
    {
        /// <summary>The pictures, in the order the cells count them, and their sizes.</summary>
        public static readonly string[] Pictures = { "slingshot-passage-target", "slingshot-passage-reward", "slingshot-passage-eye", "slingshot-passage-pieces", "slingshot-passage-bits", "slingshot-passage-light" };

        public static readonly (int Width, int Height)[] Sizes = { (960, 986), (712, 712), (712, 712), (900, 1606), (966, 295), (700, 443) };

        /// <summary>The target's radius and its middle board's bed's (px of a 1080 px page).</summary>
        public const float Radius = 462f, Bed = 288f;

        /// <summary>A tuft of the grass a table goes down and comes up behind: where the ground is under its middle, from its cell's corner.</summary>
        public const float TuftX = 108f, TuftY = 116f;

        /// <summary>Where on its middle board the acorn strikes the target, from its middle: on the jagged line the board breaks along, off its rings' middle.</summary>
        public const float StrikeX = 50.0308f, StrikeY = -54.8463f;

        public static readonly SlingshotPassageCell Chip0 = new SlingshotPassageCell(4, new Box(3f, 252f, 135f, 292f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Chip1 = new SlingshotPassageCell(4, new Box(217f, 252f, 323f, 286f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Chip2 = new SlingshotPassageCell(4, new Box(101f, 158f, 189f, 202f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Chip3 = new SlingshotPassageCell(4, new Box(326f, 252f, 474f, 286f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Chip4 = new SlingshotPassageCell(4, new Box(138f, 252f, 214f, 290f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Crack = new SlingshotPassageCell(5, new Box(3f, 3f, 333f, 333f), 2f, 0f, 0f);
        public static readonly SlingshotPassageCell Eye = new SlingshotPassageCell(2, new Box(0f, 0f, 712f, 712f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Glow = new SlingshotPassageCell(5, new Box(336f, 3f, 464f, 131f), 2f, 0f, 0f);
        public static readonly SlingshotPassageCell Ground = new SlingshotPassageCell(5, new Box(309f, 336f, 405f, 432f), 4f, 0f, 0f);
        public static readonly SlingshotPassageCell Half0 = new SlingshotPassageCell(3, new Box(3f, 662f, 415f, 1154f), 1.3333f, -53.25f, 15.25f);
        public static readonly SlingshotPassageCell Half1 = new SlingshotPassageCell(3, new Box(3f, 1157f, 325f, 1603f), 1.3333f, 113.5f, -30.75f);
        public static readonly SlingshotPassageCell Leaf0 = new SlingshotPassageCell(4, new Box(879f, 3f, 925f, 49f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Leaf1 = new SlingshotPassageCell(4, new Box(3f, 158f, 49f, 204f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Leaf2 = new SlingshotPassageCell(4, new Box(52f, 158f, 98f, 204f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Piece0 = new SlingshotPassageCell(3, new Box(236f, 3f, 466f, 638f), 1.1765f, -333.5f, -47.75f);
        public static readonly SlingshotPassageCell Piece1 = new SlingshotPassageCell(3, new Box(562f, 1157f, 675f, 1580f), 1.1765f, -134f, -206.25f);
        public static readonly SlingshotPassageCell Piece2 = new SlingshotPassageCell(3, new Box(418f, 662f, 532f, 1139f), 1.1765f, -134.25f, 187.5f);
        public static readonly SlingshotPassageCell Piece3 = new SlingshotPassageCell(3, new Box(469f, 3f, 583f, 508f), 1.1765f, -2f, -165.75f);
        public static readonly SlingshotPassageCell Piece4 = new SlingshotPassageCell(3, new Box(445f, 1157f, 559f, 1582f), 1.1765f, -2f, 226.75f);
        public static readonly SlingshotPassageCell Piece5 = new SlingshotPassageCell(3, new Box(328f, 1157f, 442f, 1599f), 1.1765f, 130.5f, -198.75f);
        public static readonly SlingshotPassageCell Piece6 = new SlingshotPassageCell(3, new Box(535f, 662f, 650f, 1136f), 1.1765f, 130.5f, 193.5f);
        public static readonly SlingshotPassageCell Piece7 = new SlingshotPassageCell(3, new Box(3f, 3f, 233f, 659f), 1.1765f, 331f, 47.5f);
        public static readonly SlingshotPassageCell Puff0 = new SlingshotPassageCell(5, new Box(3f, 336f, 153f, 440f), 1.7333f, 0f, 0f);
        public static readonly SlingshotPassageCell Puff1 = new SlingshotPassageCell(5, new Box(156f, 336f, 306f, 440f), 1.7333f, 0f, 0f);
        public static readonly SlingshotPassageCell Reward = new SlingshotPassageCell(1, new Box(0f, 0f, 712f, 712f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Rope = new SlingshotPassageCell(4, new Box(3f, 207f, 963f, 249f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Shade = new SlingshotPassageCell(5, new Box(467f, 3f, 595f, 131f), 8f, 0f, 0f);
        public static readonly SlingshotPassageCell Streak = new SlingshotPassageCell(5, new Box(408f, 336f, 618f, 382f), 2f, 0f, 0f);
        public static readonly SlingshotPassageCell Target = new SlingshotPassageCell(0, new Box(0f, 0f, 960f, 986f), 1f, 0f, 13f);
        public static readonly SlingshotPassageCell Tuft0 = new SlingshotPassageCell(4, new Box(3f, 3f, 219f, 155f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Tuft1 = new SlingshotPassageCell(4, new Box(222f, 3f, 438f, 155f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Tuft2 = new SlingshotPassageCell(4, new Box(441f, 3f, 657f, 155f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Tuft3 = new SlingshotPassageCell(4, new Box(660f, 3f, 876f, 155f), 1f, 0f, 0f);

        public static readonly SlingshotPassageCell[] Pieces = { Piece0, Piece1, Piece2, Piece3, Piece4, Piece5, Piece6, Piece7 };

        public static readonly SlingshotPassageCell[] Halves = { Half0, Half1 };

        public static readonly SlingshotPassageCell[] Puffs = { Puff0, Puff1 };

        public static readonly SlingshotPassageCell[] Leaves = { Leaf0, Leaf1, Leaf2 };

        public static readonly SlingshotPassageCell[] Tufts = { Tuft0, Tuft1, Tuft2, Tuft3 };

        public static readonly SlingshotPassageCell[] Chips = { Chip0, Chip1, Chip2, Chip3, Chip4 };
    }
}
