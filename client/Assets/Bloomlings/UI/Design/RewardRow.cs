using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>A reward's place in a panel: its icon's box, and its count's: the letters' height, and how wide they may be (longer words shrink to it).</summary>
    public readonly struct RewardPlace
    {
        public RewardPlace(Box icon, Box count)
        {
            Icon = icon;
            Count = count;
        }

        public Box Icon { get; }

        public Box Count { get; }
    }

    /// <summary>
    /// Where a stage's rewards stand in a panel (the owner's word of 2026-12-23: the rewards, how many a stage gives and how many stages
    /// there are can be changed freely, and the animations still work): one big with its count beside it, two or three in a row with
    /// their counts under them, four and more smaller in two rows with the count over each one's foot, as on the bar. Engine-free and
    /// in the panel's own units; the passages of the mini-games share it.
    /// </summary>
    public static class RewardRow
    {
        /// <summary>How many rewards a stage gives at most.</summary>
        public const int Most = Meta.MiniGames.SlingshotStage.Most;

        /// <summary>One reward's letters, the most its count takes across, and the gap to it, as shares of the panel's height; and how much of its box an icon's picture fills.</summary>
        private const float Letters = 0.49f, Widest = 0.87f, Gap = 0.133f, Seen = 0.94f;

        /// <summary>A lone reward without a count (a chest): its box's width by its height.</summary>
        private const float ChestShare = 1.378f;

        /// <summary>The height of a lone reward's count's letters in <paramref name="panel"/>: measure its words at it for <see cref="Places"/>.</summary>
        public static float LoneLetters(Box panel) => Side(panel) * Letters;

        /// <summary>
        /// The places of <paramref name="count"/> rewards in <paramref name="panel"/>. <paramref name="words"/> is how wide a lone
        /// reward's count is at <see cref="LoneLetters"/>, so that it and its icon stand in the middle as one: 0 for a reward without
        /// one, less for not known (as wide as it may be); several rewards take no notice of it.
        /// </summary>
        public static RewardPlace[] Places(int count, Box panel, float words = -1f)
        {
            var places = new RewardPlace[Math.Max(0, count)];
            if (count == 1)
            {
                places[0] = Lone(panel, words);
                return places;
            }

            int rows = count <= 3 ? 1 : 2, columns = (count + rows - 1) / rows;
            float wide = panel.Width / Math.Max(1, columns), high = panel.Height / rows, y = panel.Top;
            // Under the icon a third of the letters lies over its foot; in two rows the count stands on the foot, so that the icons stay big.
            float letters = rows == 1 ? 0.42f : 0.46f, below = rows == 1 ? 0.2f * letters : -0.1f, tall = 1f + below + (letters / 2f);
            float side = Math.Min(wide * 0.92f, (high * (rows == 1 ? 1f : 0.95f)) / tall);
            // A few of them keep together in the middle.
            wide = Math.Min(wide, side * (rows == 1 ? 1.28f : 1.75f));
            for (int i = 0; i < count; i++)
            {
                int row = i / columns, inRow = row == 0 ? columns : count - columns, column = i - (row * columns);
                float cx = panel.CenterX + ((column - ((inRow - 1) / 2f)) * wide), top = y + (row * high) + ((high - (side * tall)) / 2f);
                Box icon = new Box(cx - (side / 2f), top, cx + (side / 2f), top + side);
                places[i] = new RewardPlace(icon, Box.FromCenter(cx, icon.Bottom + (side * below), wide * 0.88f, side * letters));
            }

            return places;
        }

        private static RewardPlace Lone(Box panel, float words)
        {
            float side = Side(panel);
            if (words == 0f)
            {
                return new RewardPlace(Box.FromCenter(panel.CenterX, panel.CenterY, Math.Min(panel.Width, side * ChestShare), side), Box.FromCenter(panel.CenterX, panel.Bottom, 0f, 0f));
            }

            float text = words < 0f ? side * Widest : Math.Min(words, side * Widest), icon = side * Seen, gap = side * Gap, left = panel.CenterX - ((icon + gap + text) / 2f);
            return new RewardPlace(Box.FromCenter(left + (icon / 2f), panel.CenterY, side, side), Box.FromCenter(left + icon + gap + (text / 2f), panel.CenterY, text, side * Letters));
        }

        /// <summary>A lone reward's icon: the panel's height, less where its count would not fit beside it.</summary>
        private static float Side(Box panel) => Math.Min(panel.Height, panel.Width / (1f + Gap + Widest));
    }
}
