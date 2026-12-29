namespace Bloomlings.Client.UI.Design
{
    /// <summary>The Bloom Pass' divider in parts: the coin 1 across, the padlock 1 high. Written by <c>tools/bloom-pass/divider_sheet.py</c>; do not edit by hand.</summary>
    public static class BloomPassDividerSheet
    {
        /// <summary>The Decor picture of 640 x 188 pixels.</summary>
        public const string BloompassDivider = "bloompass-divider";

        /// <summary>The gold coin, its face empty.</summary>
        public static readonly SheetCell Coin = new SheetCell(BloompassDivider, new Box(8f, 8f, 180f, 180f), 86f, 86f, 0.00588789f);

        /// <summary>The padlock's body, about the whole padlock's middle.</summary>
        public static readonly SheetCell Body = new SheetCell(BloompassDivider, new Box(188f, 8f, 356f, 131f), 84f, 22.63f, 0.00498878f);

        /// <summary>Its shackle with the whole of its legs, about the foot of the right one.</summary>
        public static readonly SheetCell Shackle = new SheetCell(BloompassDivider, new Box(364f, 8f, 488f, 110f), 107.63f, 88.94f, 0.00500727f);

        /// <summary>The foot of the right leg from the padlock's middle (the padlock 1 high): where the shackle turns.</summary>
        public const float HingeX = 0.2264f, HingeY = -0.0533f;
    }
}
