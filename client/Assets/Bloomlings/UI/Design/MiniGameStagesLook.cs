using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The mini-games' stages popup (the owner's word of 2026-12-16: "a popup that opens when you tap the progress bar, say in
    /// the mini-games, showing all the achievements and stages of that mini-game"), engine-free: every stage from the first at the
    /// bottom to the chest at the top as a road, about four a screen, scrolling, no points on them. Since his word of 2026-12-21
    /// ("bring the popups a progress bar with rewards opens to this format: the cream popup, and the cards the same as in the pass, in
    /// texture and structure") it is Bloom Rewards' cream card, laid out by <see cref="BloomRewardsLook.Layout"/> without its bar:
    /// the game's title on the wooden sign, the red round close, the time left on the cream pill, and a well with the pass' rows: a
    /// stage's card with its reward big in the middle and the amount right under it, the padlock over a later one's corner. Since his
    /// word of 2026-12-22 the pass alone has gold cards, sparkles and the divider: here every card is cream on a neutral sand well, a
    /// claimed one light green with only the check in its middle. On opening the lime fill climbs the track to the current stage, each
    /// claimed node popping as it passes, the view following it (<see cref="Following"/>) until the player drags.
    /// </summary>
    public static class MiniGameStagesLook
    {
        /// <summary>The popup's card's height as a share of the screen's, less where its stages need less (the owner's word of 2026-12-16: "the popup itself at 75 % of the screen").</summary>
        public const float ScreenShare = 0.75f;

        /// <summary>The room the popup takes: the screen's width, its card <see cref="ScreenShare"/> of the height in the safe area's middle, the sign rising over it.</summary>
        public static Box Area(float width, float height, Insets insets)
        {
            float top = insets.Top, bottom = height - insets.Bottom;
            float tall = Math.Min(bottom - top, (ScreenShare * height) + (BloomRewardsLook.SignRise * width * BloomRewardsLook.WidthShare / BloomRewardsLook.CardUnits));
            float cy = (top + bottom) / 2f;
            return new Box(0f, cy - (tall / 2f), width, cy + (tall / 2f));
        }

        /// <summary>The popup's regions for <paramref name="count"/> stages, scrolled up by <paramref name="scroll"/> pixels (0 shows the first stage at the well's foot).</summary>
        public static BloomRewardsRegions Layout(float width, float height, Insets insets, int count, float scroll = 0f) =>
            BloomRewardsLook.Layout(width, Area(width, height, insets), count, scroll, bar: false);

        /// <summary>Stage <paramref name="stage"/>'s state with <paramref name="reached"/> stages done.</summary>
        public static BloomRowState State(int stage, int reached) =>
            stage < reached ? BloomRowState.Claimed : stage == reached ? BloomRowState.Current : BloomRowState.Later;

        /// <summary>
        /// The scroll that brings stage <paramref name="stage"/>'s card to the view's middle (as near as the list's ends allow),
        /// from regions laid out unscrolled.
        /// </summary>
        public static float Focus(BloomRewardsRegions unscrolled, int stage)
        {
            if (unscrolled.Rows.Count == 0)
            {
                return 0f;
            }

            int i = Math.Max(0, Math.Min(unscrolled.Rows.Count - 1, stage));
            return Math.Max(0f, Math.Min(unscrolled.MaxScroll, unscrolled.View.CenterY - unscrolled.Rows[i].CenterY));
        }

        /// <summary>
        /// The view's scroll <paramref name="since"/> seconds after opening while the player has not dragged it: following the
        /// fill from the bottom up to <see cref="Focus"/> on the current stage (the chest once every stage is done).
        /// </summary>
        public static float Following(BloomRewardsRegions unscrolled, int reached, float since) =>
            Focus(unscrolled, reached) * BloomRewardsLook.ClimbShare(since);
    }
}
