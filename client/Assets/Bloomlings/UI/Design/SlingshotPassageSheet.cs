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

        public static readonly (int Width, int Height)[] Sizes = { (960, 986), (712, 712), (712, 712), (900, 1560), (966, 449), (700, 516) };

        /// <summary>The target's radius and its middle board's bed's (px of a 1080 px page).</summary>
        public const float Radius = 462f, Bed = 288f;

        /// <summary>The grass a table goes down and comes up behind: where the middle of the table's foot is from its cells' corner, and the half axes of the foot's near edge it follows.</summary>
        public const float GrassX = 320f, GrassY = 112f, GrassA = 262f, GrassB = 44f;

        public static readonly SlingshotPassageCell Chip0 = new SlingshotPassageCell(4, new Box(3f, 406f, 135f, 446f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Chip1 = new SlingshotPassageCell(4, new Box(217f, 406f, 323f, 440f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Chip2 = new SlingshotPassageCell(4, new Box(793f, 182f, 881f, 226f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Chip3 = new SlingshotPassageCell(4, new Box(326f, 406f, 474f, 440f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Chip4 = new SlingshotPassageCell(4, new Box(138f, 406f, 214f, 444f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Crack = new SlingshotPassageCell(5, new Box(3f, 3f, 333f, 333f), 2f, 0f, 0f);
        public static readonly SlingshotPassageCell Eye = new SlingshotPassageCell(2, new Box(0f, 0f, 712f, 712f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Flash = new SlingshotPassageCell(5, new Box(336f, 3f, 656f, 323f), 2f, 0f, 0f);
        public static readonly SlingshotPassageCell Glow = new SlingshotPassageCell(5, new Box(3f, 336f, 131f, 464f), 2f, 0f, 0f);
        public static readonly SlingshotPassageCell Grass0 = new SlingshotPassageCell(4, new Box(3f, 3f, 643f, 179f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Grass1 = new SlingshotPassageCell(4, new Box(3f, 182f, 643f, 358f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Ground = new SlingshotPassageCell(5, new Box(571f, 336f, 667f, 432f), 4f, 0f, 0f);
        public static readonly SlingshotPassageCell Half0 = new SlingshotPassageCell(3, new Box(3f, 662f, 384f, 1129f), 1.3333f, -74f, 32.25f);
        public static readonly SlingshotPassageCell Half1 = new SlingshotPassageCell(3, new Box(387f, 662f, 764f, 1126f), 1.3333f, 76.75f, -18.75f);
        public static readonly SlingshotPassageCell Leaf0 = new SlingshotPassageCell(4, new Box(646f, 182f, 692f, 228f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Leaf1 = new SlingshotPassageCell(4, new Box(695f, 182f, 741f, 228f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Leaf2 = new SlingshotPassageCell(4, new Box(744f, 182f, 790f, 228f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Piece0 = new SlingshotPassageCell(3, new Box(236f, 3f, 466f, 638f), 1.1765f, -333.5f, -47.75f);
        public static readonly SlingshotPassageCell Piece1 = new SlingshotPassageCell(3, new Box(120f, 1132f, 233f, 1555f), 1.1765f, -134f, -206.25f);
        public static readonly SlingshotPassageCell Piece2 = new SlingshotPassageCell(3, new Box(586f, 3f, 700f, 480f), 1.1765f, -134.25f, 187.5f);
        public static readonly SlingshotPassageCell Piece3 = new SlingshotPassageCell(3, new Box(469f, 3f, 583f, 508f), 1.1765f, -2f, -165.75f);
        public static readonly SlingshotPassageCell Piece4 = new SlingshotPassageCell(3, new Box(3f, 1132f, 117f, 1557f), 1.1765f, -2f, 226.75f);
        public static readonly SlingshotPassageCell Piece5 = new SlingshotPassageCell(3, new Box(767f, 662f, 881f, 1104f), 1.1765f, 130.5f, -198.75f);
        public static readonly SlingshotPassageCell Piece6 = new SlingshotPassageCell(3, new Box(703f, 3f, 818f, 477f), 1.1765f, 130.5f, 193.5f);
        public static readonly SlingshotPassageCell Piece7 = new SlingshotPassageCell(3, new Box(3f, 3f, 233f, 659f), 1.1765f, 331f, 47.5f);
        public static readonly SlingshotPassageCell Puff0 = new SlingshotPassageCell(5, new Box(265f, 336f, 415f, 440f), 1.7333f, 0f, 0f);
        public static readonly SlingshotPassageCell Puff1 = new SlingshotPassageCell(5, new Box(418f, 336f, 568f, 440f), 1.7333f, 0f, 0f);
        public static readonly SlingshotPassageCell Reward = new SlingshotPassageCell(1, new Box(0f, 0f, 712f, 712f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Rope = new SlingshotPassageCell(4, new Box(3f, 361f, 963f, 403f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Shade = new SlingshotPassageCell(5, new Box(134f, 336f, 262f, 464f), 8f, 0f, 0f);
        public static readonly SlingshotPassageCell Streak = new SlingshotPassageCell(5, new Box(3f, 467f, 213f, 513f), 2f, 0f, 0f);
        public static readonly SlingshotPassageCell Target = new SlingshotPassageCell(0, new Box(0f, 0f, 960f, 986f), 1f, 0f, 13f);

        public static readonly SlingshotPassageCell[] Pieces = { Piece0, Piece1, Piece2, Piece3, Piece4, Piece5, Piece6, Piece7 };

        public static readonly SlingshotPassageCell[] Halves = { Half0, Half1 };

        public static readonly SlingshotPassageCell[] Puffs = { Puff0, Puff1 };

        public static readonly SlingshotPassageCell[] Leaves = { Leaf0, Leaf1, Leaf2 };

        public static readonly SlingshotPassageCell[] Grass = { Grass0, Grass1 };

        public static readonly SlingshotPassageCell[] Chips = { Chip0, Chip1, Chip2, Chip3, Chip4 };
    }
}
