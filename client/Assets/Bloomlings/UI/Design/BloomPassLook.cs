using System;
using System.Collections.Generic;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>A pass tier's state on the page: reached, the one being earned, or further on.</summary>
    public enum BloomPassRowState
    {
        Reached,
        Current,
        Later,
    }

    /// <summary>The parts of one reward card: its icon, its count (under the icon), its Claim pill, its check and its padlock.</summary>
    public readonly struct BloomPassCardParts
    {
        public BloomPassCardParts(Box card, Box icon, Box count, Box claim, Box check, Box padlock)
        {
            Card = card;
            Icon = icon;
            Count = count;
            Claim = claim;
            Check = check;
            Padlock = padlock;
        }

        public Box Card { get; }

        public Box Icon { get; }

        public Box Count { get; }

        public Box Claim { get; }

        public Box Check { get; }

        public Box Padlock { get; }
    }

    /// <summary>The pass page's boxes (screen pixels): see <see cref="BloomPassLook.Layout"/>.</summary>
    public sealed class BloomPassRegions
    {
        /// <summary>His header scene, covering the page's top.</summary>
        public Box Header { get; init; }

        public Box Info { get; init; }

        public Box Close { get; init; }

        /// <summary>His logo ("Bloom Pass" on the wooden sign, "Sweet Hearts" on the ribbon).</summary>
        public Box Logo { get; init; }

        /// <summary>The time left on the cream pill under the logo.</summary>
        public Box Timer { get; init; }

        /// <summary>The cream panel from under the scene to the screen's bottom (its top corners round).</summary>
        public Box Panel { get; init; }

        /// <summary>The bar's channel (the hearts toward the next tier).</summary>
        public Box Bar { get; init; }

        /// <summary>The heart at the bar's left end.</summary>
        public Box Heart { get; init; }

        /// <summary>The next tier's node at the bar's right end.</summary>
        public Box Badge { get; init; }

        /// <summary>His red well with hearts, the rows in it.</summary>
        public Box Well { get; init; }

        /// <summary>The free row's cream pill "Free".</summary>
        public Box FreePill { get; init; }

        /// <summary>"Premium" with the crown over the premium row.</summary>
        public Box PremiumLabel { get; init; }

        /// <summary>The green "Unlock · $9.99" pill (the premium pill once unlocked).</summary>
        public Box Unlock { get; init; }

        /// <summary>The well's part the rows scroll in (clipped).</summary>
        public Box View { get; init; }

        /// <summary>The track down the middle, behind the nodes.</summary>
        public Box Track { get; init; }

        /// <summary>Each tier's free card, the first tier (index 0) at the top.</summary>
        public IReadOnlyList<Box> Free { get; init; } = Array.Empty<Box>();

        /// <summary>Each tier's premium card.</summary>
        public IReadOnlyList<Box> Premium { get; init; } = Array.Empty<Box>();

        /// <summary>Each tier's node on the track (the owner's chip canvas, its circle in the middle).</summary>
        public IReadOnlyList<Box> Nodes { get; init; } = Array.Empty<Box>();

        /// <summary>How far the rows scroll at most (pixels).</summary>
        public float MaxScroll { get; init; }

        /// <summary>The rows' scroll as laid out.</summary>
        public float Scroll { get; init; }

        /// <summary>Screen pixels a mockup unit (the page is <see cref="BloomPassLook.Units"/> wide).</summary>
        public float K { get; init; }

        /// <summary>The y of the gold line between the reached tiers and the rest, or null when there is none (none reached, or all).</summary>
        public float? Line { get; init; }
    }

    /// <summary>
    /// The Bloom Pass page (the owner's mockup "Bloom Pass · Sweet Hearts" and his pictures of 2026-12-20, "we need a golden pass;
    /// through a bubble, the bubble opens the pass's full page"), in units of his mockup (935 wide): his header scene (Bloom as a
    /// cupid with a letter) over the page's top with the game's blue (i) and red round close in its corners, his logo at its left
    /// with the time left on a cream pill under it; a cream panel from under the scene down with the bar (his heart at its left, the
    /// game's channel with the pink fill and "n/10", the next tier's node at its right); his red well with hearts holding "Free"
    /// and "Premium" over the two rows, the green Unlock pill, the track down the middle with each tier's node (Bloom Rewards' green
    /// chip once reached, the gold with leaves for the one being earned, the cream further on), each tier a cream free card and a
    /// gold premium card (the game's check once claimed, the album's padlock while premium is locked, the green Claim while it can
    /// be claimed), the gold line under the last reached tier. The rows scroll, the first tier at the top.
    /// </summary>
    public static class BloomPassLook
    {
        /// <summary>The mockup's width in units.</summary>
        public const float Units = 935f;

        /// <summary>The scene's height under the safe area's top, and where the panel starts.</summary>
        public const float HeaderHeight = 440f, PanelTop = 430f, PanelRadius = 44f;

        /// <summary>The header's buttons: their centre from the corner and their size.</summary>
        public const float ButtonInset = 64f, ButtonY = 62f, ButtonSize = 96f;

        /// <summary>The logo's centre and width (his picture's aspect kept), the timer pill's centre and size.</summary>
        public const float LogoX = 272f, LogoY = 212f, LogoWidth = 470f, LogoAspect = 1024f / 516f, TimerX = 272f, TimerY = 362f, TimerWidth = 250f, TimerHeight = 62f;

        /// <summary>The bar: its middle's y, the channel's ends and height, the heart and the badge.</summary>
        public const float BarY = 492f, BarLeft = 110f, BarRight = 812f, BarHeight = 66f, HeartX = 96f, HeartSize = 118f, BadgeX = 822f, BadgeWidth = 140f, BadgeHeight = 108f;

        /// <summary>The well: its top under the panel's top, its side and foot gaps and its corners.</summary>
        public const float WellTop = 560f, WellSide = 14f, WellFoot = 14f, WellRadius = 36f;

        /// <summary>The head row in the well: "Free", "Premium" and Unlock.</summary>
        public const float FreeX = 238f, FreeY = 96f, FreeWidth = 300f, FreeHeight = 84f, PremiumX = 692f, PremiumY = 36f, PremiumWidth = 300f, PremiumHeight = 50f,
            UnlockY = 104f, UnlockWidth = 390f, UnlockHeight = 82f, HeadHeight = 162f;

        /// <summary>The rows: the cards' x, width and height, the pitch, the gaps over the first and under the last.</summary>
        public const float FreeLeft = 40f, PremiumLeft = 523f, CardWidth = 372f, CardHeight = 196f, RowPitch = 218f, RowHead = 14f, RowFoot = 20f;

        /// <summary>The track's x (the page's middle) and width, the nodes' size (Bloom Rewards' chip canvas) and the one being earned's scale.</summary>
        public const float TrackX = Units / 2f, TrackWidth = 12f, NodeWidth = 118f, NodeHeight = 91f, CurrentNodeScale = 1.2f, ChipCircleShare = 0.73f;

        /// <summary>The cards' 9-slice (Bloom Rewards' cards: the corner's share of the picture and of the card's height).</summary>
        public const float CardSliceX = 0.09f, CardSliceY = 0.28f, CardBorderShare = 0.24f;

        /// <summary>The rows above the one being earned when the page opens (the mockup's two).</summary>
        public const int RowsAbove = 2;

        /// <summary>The bar's fill on opening: its delay and its run (s).</summary>
        public const float BarDelay = 0.15f, BarSeconds = 0.6f;

        /// <summary>A claim's pop and the premium's padlocks springing open after the purchase (s).</summary>
        public const float ClaimSeconds = 0.5f, UnlockSeconds = 0.6f;

        /// <summary>The page laid out on a <paramref name="width"/> × <paramref name="height"/> screen with <paramref name="count"/> tiers, the rows scrolled by <paramref name="scroll"/>.</summary>
        public static BloomPassRegions Layout(float width, float height, Insets insets, int count, int reached, float scroll = 0f)
        {
            float k = width / Units;
            float top = insets.Top;
            Box At(float x, float y, float w, float h) => Box.FromCenter(x * k, top + (y * k), w * k, h * k);

            var well = new Box(WellSide * k, top + (WellTop * k), width - (WellSide * k), Math.Max(top + ((WellTop + HeadHeight + CardHeight) * k), height - insets.Bottom - (WellFoot * k)));
            var view = new Box(well.Left, well.Top + (HeadHeight * k), well.Right, well.Bottom - (6f * k));
            float content = (RowHead + RowFoot + (count * RowPitch) - (RowPitch - CardHeight)) * k;
            float max = Math.Max(0f, content - view.Height);
            float shift = Math.Max(0f, Math.Min(max, scroll));
            var free = new Box[count];
            var premium = new Box[count];
            var nodes = new Box[count];
            for (int i = 0; i < count; i++)
            {
                float t = view.Top + ((RowHead + (i * RowPitch)) * k) - shift;
                free[i] = new Box(FreeLeft * k, t, (FreeLeft + CardWidth) * k, t + (CardHeight * k));
                premium[i] = new Box(PremiumLeft * k, t, (PremiumLeft + CardWidth) * k, t + (CardHeight * k));
                nodes[i] = Box.FromCenter(TrackX * k, free[i].CenterY, NodeWidth * k, NodeHeight * k);
            }

            float? line = reached > 0 && reached < count ? (free[reached - 1].Bottom + free[reached].Top) / 2f : (float?)null;
            float trackTop = count > 0 ? free[0].CenterY : view.Top, trackBottom = count > 0 ? free[count - 1].CenterY : view.Top;
            return new BloomPassRegions
            {
                Header = new Box(0f, 0f, width, top + (HeaderHeight * k)),
                Info = At(ButtonInset, ButtonY, ButtonSize, ButtonSize),
                Close = At(Units - ButtonInset, ButtonY, ButtonSize, ButtonSize),
                Logo = At(LogoX, LogoY, LogoWidth, LogoWidth / LogoAspect),
                Timer = At(TimerX, TimerY, TimerWidth, TimerHeight),
                Panel = new Box(0f, top + (PanelTop * k), width, height),
                Bar = new Box(BarLeft * k, top + ((BarY - (BarHeight / 2f)) * k), BarRight * k, top + ((BarY + (BarHeight / 2f)) * k)),
                Heart = At(HeartX, BarY, HeartSize, HeartSize),
                Badge = At(BadgeX, BarY, BadgeWidth, BadgeHeight),
                Well = well,
                FreePill = Box.FromCenter(FreeX * k, well.Top + (FreeY * k), FreeWidth * k, FreeHeight * k),
                PremiumLabel = Box.FromCenter(PremiumX * k, well.Top + (PremiumY * k), PremiumWidth * k, PremiumHeight * k),
                Unlock = Box.FromCenter(PremiumX * k, well.Top + (UnlockY * k), UnlockWidth * k, UnlockHeight * k),
                View = view,
                Track = new Box((TrackX - (TrackWidth / 2f)) * k, trackTop, (TrackX + (TrackWidth / 2f)) * k, trackBottom),
                Free = free,
                Premium = premium,
                Nodes = nodes,
                MaxScroll = max,
                Scroll = shift,
                K = k,
                Line = line,
            };
        }

        /// <summary>The scroll that shows the tier being earned (index <paramref name="current"/>) with <see cref="RowsAbove"/> rows over it, as his mockup.</summary>
        public static float Focus(BloomPassRegions unscrolled, int current)
        {
            if (unscrolled.Free.Count == 0)
            {
                return 0f;
            }

            int first = Math.Max(0, Math.Min(unscrolled.Free.Count - 1, current - RowsAbove));
            float scroll = unscrolled.Free[first].Top - unscrolled.View.Top - (RowHead * unscrolled.K);
            return Math.Max(0f, Math.Min(unscrolled.MaxScroll, scroll));
        }

        /// <summary>A tier's state for the page: reached, the one being earned, or later.</summary>
        public static BloomPassRowState State(int tier, int reached, int count) =>
            tier <= reached ? BloomPassRowState.Reached : tier == Math.Min(count, reached + 1) ? BloomPassRowState.Current : BloomPassRowState.Later;

        /// <summary>
        /// A card's parts: the reward's icon over its count (<paramref name="counted"/>; else the icon larger in the middle), the
        /// green Claim pill along its foot in the count's place, the check and the padlock at its bottom right.
        /// </summary>
        public static BloomPassCardParts Card(Box card, bool counted)
        {
            float w = card.Width, h = card.Height;
            float icon = counted ? h * 0.56f : h * 0.6f;
            Box iconBox = Box.FromCenter(card.CenterX, card.Top + (h * (counted ? 0.38f : 0.4f)), icon, icon);
            Box count = Box.FromCenter(card.CenterX, card.Top + (h * 0.8f), w * 0.7f, h * 0.26f);
            Box claim = Box.FromCenter(card.CenterX, card.Top + (h * 0.8f), w * 0.58f, h * 0.3f);
            float badge = h * 0.3f;
            Box check = Box.FromCenter(card.Left + (w * 0.86f), card.Top + (h * 0.76f), badge, badge);
            Box padlock = Box.FromCenter(card.Left + (w * 0.89f), card.Top + (h * 0.78f), badge * 0.86f, badge * 0.86f);
            return new BloomPassCardParts(card, iconBox, count, claim, check, padlock);
        }

        /// <summary>The bar's fill share on opening: running from empty to <paramref name="share"/> (ease-out).</summary>
        public static float Fill(float share, float since)
        {
            float u = Math.Max(0f, Math.Min(1f, (since - BarDelay) / BarSeconds));
            return share * (1f - ((1f - u) * (1f - u) * (1f - u)));
        }

        /// <summary>A just claimed card's scale: a pop up and back over <see cref="ClaimSeconds"/>.</summary>
        public static float ClaimPop(float since)
        {
            if (since < 0f || since >= ClaimSeconds)
            {
                return 1f;
            }

            float u = since / ClaimSeconds;
            return 1f + (0.12f * (float)Math.Sin(Math.PI * u) * (1f - (u * 0.5f)));
        }

        /// <summary>A padlock's scale after the purchase: 1 before, shrinking to nothing over <see cref="UnlockSeconds"/> (a little swell first).</summary>
        public static float PadlockScale(float sinceUnlock)
        {
            if (sinceUnlock < 0f)
            {
                return 1f;
            }

            float u = Math.Min(1f, sinceUnlock / UnlockSeconds);
            return u < 0.3f ? 1f + (0.25f * u / 0.3f) : Math.Max(0f, 1.25f * (1f - ((u - 0.3f) / 0.7f)));
        }

        /// <summary>The breathing of a claimable card's glow and of the node being earned.</summary>
        public static float Breath(float since) => 1f + (0.04f * (float)Math.Sin(since * 2.0 * Math.PI / 1.6));
    }
}
