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

        public static readonly (int Width, int Height)[] Sizes = { (960, 986), (712, 712), (712, 712), (900, 1560), (966, 244), (700, 516) };

        /// <summary>The target's radius and its middle board's bed's (px of a 1080 px page).</summary>
        public const float Radius = 462f, Bed = 288f;

        /// <summary>The hole in the earth: its middle from its cell's corner and its half axes.</summary>
        public const float HoleX = 348f, HoleY = 62f, HoleA = 262f, HoleB = 44f;

        public static readonly SlingshotPassageCell Chip0 = new SlingshotPassageCell(4, new Box(3f, 201f, 135f, 241f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Chip1 = new SlingshotPassageCell(4, new Box(217f, 201f, 323f, 235f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Chip2 = new SlingshotPassageCell(4, new Box(849f, 3f, 937f, 47f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Chip3 = new SlingshotPassageCell(4, new Box(326f, 201f, 474f, 235f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Chip4 = new SlingshotPassageCell(4, new Box(138f, 201f, 214f, 239f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Clod0 = new SlingshotPassageCell(4, new Box(702f, 3f, 748f, 49f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Clod1 = new SlingshotPassageCell(4, new Box(751f, 3f, 797f, 49f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Clod2 = new SlingshotPassageCell(4, new Box(800f, 3f, 846f, 49f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Crack = new SlingshotPassageCell(5, new Box(3f, 3f, 333f, 333f), 2f, 0f, 0f);
        public static readonly SlingshotPassageCell Eye = new SlingshotPassageCell(2, new Box(0f, 0f, 712f, 712f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Flash = new SlingshotPassageCell(5, new Box(336f, 3f, 656f, 323f), 2f, 0f, 0f);
        public static readonly SlingshotPassageCell Glow = new SlingshotPassageCell(5, new Box(3f, 336f, 131f, 464f), 2f, 0f, 0f);
        public static readonly SlingshotPassageCell Ground = new SlingshotPassageCell(5, new Box(571f, 336f, 667f, 432f), 4f, 0f, 0f);
        public static readonly SlingshotPassageCell Half0 = new SlingshotPassageCell(3, new Box(3f, 662f, 384f, 1129f), 1.3333f, -74f, 32.25f);
        public static readonly SlingshotPassageCell Half1 = new SlingshotPassageCell(3, new Box(387f, 662f, 764f, 1126f), 1.3333f, 76.75f, -18.75f);
        public static readonly SlingshotPassageCell Hole = new SlingshotPassageCell(4, new Box(3f, 3f, 699f, 153f), 1f, 0f, 0f);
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
        public static readonly SlingshotPassageCell Rope = new SlingshotPassageCell(4, new Box(3f, 156f, 963f, 198f), 1f, 0f, 0f);
        public static readonly SlingshotPassageCell Shade = new SlingshotPassageCell(5, new Box(134f, 336f, 262f, 464f), 8f, 0f, 0f);
        public static readonly SlingshotPassageCell Streak = new SlingshotPassageCell(5, new Box(3f, 467f, 213f, 513f), 2f, 0f, 0f);
        public static readonly SlingshotPassageCell Target = new SlingshotPassageCell(0, new Box(0f, 0f, 960f, 986f), 1f, 0f, 13f);

        public static readonly SlingshotPassageCell[] Pieces = { Piece0, Piece1, Piece2, Piece3, Piece4, Piece5, Piece6, Piece7 };

        public static readonly SlingshotPassageCell[] Halves = { Half0, Half1 };

        public static readonly SlingshotPassageCell[] Puffs = { Puff0, Puff1 };

        public static readonly SlingshotPassageCell[] Clods = { Clod0, Clod1, Clod2 };

        public static readonly SlingshotPassageCell[] Chips = { Chip0, Chip1, Chip2, Chip3, Chip4 };
    }
}
