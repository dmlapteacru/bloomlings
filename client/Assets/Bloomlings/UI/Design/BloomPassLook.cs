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

    /// <summary>
    /// A gold card's rising mote (<see cref="BloomPassLook.Mote"/>): across the card (0 left, 1 right), how high over its top (card
    /// heights, negative inside it), its size (of <see cref="BloomPassLook.MoteSize"/>) and alpha.
    /// </summary>
    public readonly struct BloomPassMote
    {
        public BloomPassMote(float x, float y, float scale, float alpha)
        {
            X = x;
            Y = y;
            Scale = scale;
            Alpha = alpha;
        }

        public float X { get; }

        public float Y { get; }

        public float Scale { get; }

        public float Alpha { get; }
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
    /// gold premium card (the game's check once claimed, the album's padlock while premium is locked, both big over the card's
    /// bottom right corner, the green Claim on its bottom edge while it can be claimed), the divider under the last reached tier
    /// (the owner's word of 2026-12-21: a thick gold line across the well with the padlock disc on the track, the rows past it
    /// dimmed; <see cref="Divider"/>). The rows scroll, the first tier at the top. An opening after hearts came in plays as
    /// <see cref="BloomPassOpening"/>.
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

        /// <summary>The bar in the page's middle: its middle's y, the channel's ends and height, the heart and the badge (the owner's word of 2026-12-25: the bar half as long, the heart a little smaller).</summary>
        public const float BarY = 492f, BarLeft = 281f, BarRight = 632f, BarHeight = 66f, HeartX = 272f, HeartSize = 98f, BadgeX = 642f, BadgeWidth = 140f, BadgeHeight = 108f;

        /// <summary>The well: its top under the panel's top, its side and foot gaps and its corners.</summary>
        public const float WellTop = 560f, WellSide = 14f, WellFoot = 14f, WellRadius = 36f;

        /// <summary>
        /// The head row in the well, each part in the middle over its cards: "Free", "Premium" and Unlock (the owner's word of 2026-12-25: the
        /// purchase button shorter and a little taller).
        /// </summary>
        public const float FreeX = 226f, FreeY = 113f, FreeWidth = 244f, FreeHeight = 76f, PremiumX = 709f, PremiumY = 36f, PremiumWidth = 300f, PremiumHeight = 50f,
            UnlockY = 113f, UnlockWidth = 284f, UnlockHeight = 98f, HeadHeight = 174f;

        /// <summary>The rows: the cards' x, width and height, the pitch, the gaps over the first and under the last.</summary>
        public const float FreeLeft = 40f, PremiumLeft = 523f, CardWidth = 372f, CardHeight = 216f, RowPitch = 260f, RowHead = 14f, RowFoot = 20f;

        /// <summary>The track's x (the page's middle) and width, the nodes' size (Bloom Rewards' chip canvas) and the one being earned's scale.</summary>
        public const float TrackX = Units / 2f, TrackWidth = 12f, NodeWidth = 118f, NodeHeight = 91f, CurrentNodeScale = 1.2f, ChipCircleShare = 0.73f;

        /// <summary>The cards' 9-slice (Bloom Rewards' cards: the corner's share of the picture and of the card's height).</summary>
        public const float CardSliceX = 0.09f, CardSliceY = 0.28f, CardBorderShare = 0.24f;

        /// <summary>The rows above the one being earned when the page opens (the mockup's two).</summary>
        public const int RowsAbove = 2;

        /// <summary>A claim's pop and the premium's padlocks springing open after the purchase (s).</summary>
        public const float ClaimSeconds = 0.5f, UnlockSeconds = 0.6f;

        /// <summary>
        /// The check's and the padlock's size (a share of the card's height) and their centre's inset from the card's right and
        /// bottom edges (a share of their size), so they overhang the corner (less downwards, clear of the divider in the row gap);
        /// the Claim pill's middle (a share of the card's height: on its bottom edge).
        /// </summary>
        public const float CornerShare = 0.37f, CornerInsetX = 0.26f, CornerInsetY = 0.4f, ClaimY = 0.88f;

        /// <summary>The divider: its gold line's thickness, its ends' gap from the well's sides and the padlock disc's size (units).</summary>
        public const float DividerThickness = 12f, DividerInset = 10f, DiscSize = 78f;

        /// <summary>How strongly the rows past the divider are dimmed (the well's dim over them).</summary>
        public const float DimAlpha = 0.6f;

        /// <summary>The padlock picture's box over the corner badge's: its picture has a clear edge, so it is drawn larger to stand as big as the check.</summary>
        public const float PadlockScaleUp = 1.4f;

        /// <summary>
        /// The opening's timings (s; the owner's word of 2026-12-21 and the reference game's pass): a wait before the bar moves, a
        /// whole tier's fill (a part tier's in proportion, never shorter than <see cref="MinFillSeconds"/>), the burst at a full tier
        /// before the next fill, the sparkles' life, the pause after the bar, the scroll to the new tier, the old divider's fade,
        /// the padlock disc's pop (the Claims popping with it), the line's growth out of it.
        /// </summary>
        public const float OpenDelay = 0.3f, TierFillSeconds = 0.55f, MinFillSeconds = 0.2f, BurstSeconds = 0.3f, SparkleSeconds = 0.5f,
            AfterBarSeconds = 0.15f, ScrollSeconds = 0.45f, OldLineFadeSeconds = 0.15f, DiscSeconds = 0.2f, LineSeconds = 0.3f,
            ClaimShowSeconds = 0.3f;

        /// <summary>The bursts an opening shows at most (more tiers crossed: the bar starts that many tiers before the end).</summary>
        public const int MaxBursts = 3;

        /// <summary>The sparkles a burst throws along the bar.</summary>
        public const int BarSparkles = 14;

        /// <summary>A claim's flight (s): the reward's copy jumping up out of the card with little stars and fading above it.</summary>
        public const float ClaimFlySeconds = 0.75f;

        /// <summary>
        /// The gold cards' shimmer (the owner's word of 2026-12-21 with the reference pass's recording, "a light golden animation on
        /// the cards"): every <see cref="ShimmerLoop"/> s a light band sweeps across each gold card in <see cref="ShimmerSeconds"/>,
        /// each tier <see cref="ShimmerStagger"/> s after the one above, so it ripples down the column.
        /// </summary>
        public const float ShimmerLoop = 3.4f, ShimmerSeconds = 0.85f, ShimmerStagger = 0.18f;

        /// <summary>Where tier <paramref name="tier"/>'s shimmer is at <paramref name="t"/> (0 to 1 across the card), or -1 between sweeps.</summary>
        public static float Shimmer(float t, int tier)
        {
            float u = (t - (tier * ShimmerStagger)) % ShimmerLoop;
            if (u < 0f)
            {
                u += ShimmerLoop;
            }

            return u >= ShimmerSeconds ? -1f : u / ShimmerSeconds;
        }

        /// <summary>
        /// The gold cards' rising motes (the owner's word of 2026-12-21 with the reference pass's recording, "golden particles
        /// flying smoothly out of the cards, as in the video"): over each gold card <see cref="Motes"/> soft gold motes, each on
        /// its own loop of about <see cref="MoteLoop"/> s, come out from behind the card's top edge and rise slowly up through
        /// the gap above it, swaying a little and twinkling, fading out as they reach the row above (drawn behind the cards, as the
        /// soft gold beam rising from the card's top, <see cref="Beam"/>, breathing, <see cref="BeamAlpha"/>).
        /// </summary>
        public const int Motes = 10;

        /// <summary>A mote's loop (s, ±20 % each), where it starts and how high it rises (card heights over the card's top, negative inside it), its largest size (a card height's share).</summary>
        public const float MoteLoop = 3.2f, MoteStart = -0.04f, MoteRise = 0.34f, MoteSize = 0.2f;

        /// <summary>Mote <paramref name="index"/> of tier <paramref name="tier"/>'s gold card at <paramref name="t"/>, or null while it is unseen.</summary>
        public static BloomPassMote? Mote(int tier, int index, float t)
        {
            float loop = MoteLoop * (0.8f + (0.4f * Hash(tier, index, 1)));
            float u = (t + (Hash(tier, index, 2) * loop)) % loop;
            if (u < 0f)
            {
                u += loop;
            }

            u /= loop;
            float alpha = Smooth(Math.Min(1f, u / 0.12f)) * (1f - Smooth(Math.Max(0f, (u - 0.6f) / 0.4f)));
            if (alpha <= 0.01f)
            {
                return null;
            }

            float twinkle = 0.78f + (0.22f * (float)Math.Sin(2.0 * Math.PI * ((u * 3f) + Hash(tier, index, 3))));
            float rise = MoteRise * (0.75f + (0.25f * Hash(tier, index, 4)));
            float y = MoteStart + ((rise - MoteStart) * u * (1.4f - (0.4f * u)));
            float x = 0.14f + (0.72f * Hash(tier, index, 5)) + (0.035f * (float)Math.Sin(2.0 * Math.PI * ((u * 1.3f) + Hash(tier, index, 6))));
            float scale = (0.45f + (0.55f * Hash(tier, index, 7))) * (1f - (0.3f * u));
            return new BloomPassMote(x, y, scale, alpha * twinkle);
        }

        /// <summary>The soft gold beam behind <paramref name="card"/>: from inside its top up through the gap above it.</summary>
        public static Box Beam(Box card) =>
            new Box(card.Left + (card.Width * 0.06f), card.Top - (card.Height * 0.6f), card.Right - (card.Width * 0.06f), card.Top + (card.Height * 0.35f));

        /// <summary>The beam's alpha at <paramref name="t"/> (s), breathing on its own phase per tier.</summary>
        public static float BeamAlpha(float t, int tier) => 0.7f + (0.3f * (float)Math.Sin(2.0 * Math.PI * ((t / 2.6f) + (tier * 0.21f))));

        private static float Hash(int a, int b, int c)
        {
            unchecked
            {
                uint h = ((uint)a * 0x9E3779B1u) ^ ((uint)b * 0x85EBCA77u) ^ ((uint)c * 0xC2B2AE3Du);
                h ^= h >> 15;
                h *= 0x2C1B3C6Du;
                h ^= h >> 12;
                h *= 0x297A2D39u;
                h ^= h >> 15;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        private static float Smooth(float x) => x * x * (3f - (2f * x));

        /// <summary>How high the copy rises (a share of the card's height) and how much it grows.</summary>
        public const float ClaimFlyRise = 0.95f, ClaimFlyGrow = 0.25f;

        /// <summary>The little stars round a claim's flight.</summary>
        public const int ClaimStars = 6;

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

            float? line = LineAt(free, reached);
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

        /// <summary>The y of the divider under <paramref name="reached"/> tiers in rows laid out as <paramref name="free"/>, or null when there is none (none reached, or all).</summary>
        public static float? LineAt(IReadOnlyList<Box> free, int reached) =>
            reached > 0 && reached < free.Count ? (free[reached - 1].Bottom + free[reached].Top) / 2f : (float?)null;

        /// <summary>
        /// Where the rows past the divider start being dimmed (the owner's word of 2026-12-21, after the reference game's pass: the
        /// tiers not reached sit darker): the divider's y, the view's top while none is reached, or null once all are.
        /// </summary>
        public static float? DimFrom(BloomPassRegions r, int reached) =>
            reached <= 0 ? r.View.Top : LineAt(r.Free, reached);

        /// <summary>
        /// The divider at <paramref name="y"/> (the owner's word of 2026-12-21): the thick gold line across the well grown to
        /// <paramref name="growth"/> (0 none, 1 whole) out of the gold disc with the padlock on the track, both ways at once.
        /// </summary>
        public static (Box Line, Box Disc) Divider(BloomPassRegions r, float y, float growth)
        {
            float k = r.K;
            float cx = TrackX * k;
            float left = r.Well.Left + (DividerInset * k), right = r.Well.Right - (DividerInset * k);
            float g = Math.Max(0f, Math.Min(1f, growth));
            float half = DividerThickness * k / 2f;
            var line = new Box(cx - ((cx - left) * g), y - half, cx + ((right - cx) * g), y + half);
            return (line, Box.FromCenter(cx, y, DiscSize * k, DiscSize * k));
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
            // The icons 15 % larger and the count right under the icon, touching it (the owner's word of 2026-12-21).
            float icon = counted ? h * 0.644f : h * 0.69f;
            Box iconBox = Box.FromCenter(card.CenterX, card.Top + (h * (counted ? 0.4f : 0.44f)), icon, icon);
            Box count = Box.FromCenter(card.CenterX, card.Top + (h * 0.75f), w * 0.7f, h * 0.26f);
            Box claim = Box.FromCenter(card.CenterX, card.Top + (h * ClaimY), w * 0.58f, h * 0.3f);

            // The check and the padlock at the bottom right corner, overhanging it (the owner's word of 2026-12-21).
            float badge = h * CornerShare;
            float x = card.Right - (badge * CornerInsetX), y = card.Bottom - (badge * CornerInsetY);
            Box check = Box.FromCenter(x, y, badge, badge);
            Box padlock = Box.FromCenter(x, y, badge, badge);
            return new BloomPassCardParts(card, iconBox, count, claim, check, padlock);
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

        /// <summary>
        /// A claim's copy of the reward <paramref name="since"/> s after the tap: its rise (a share of the card's height), its scale
        /// and its alpha; null outside the flight. It leaps fast, slows at the top and fades over its second half.
        /// </summary>
        public static (float Rise, float Scale, float Alpha)? ClaimFly(float since)
        {
            if (since < 0f || since >= ClaimFlySeconds)
            {
                return null;
            }

            float u = since / ClaimFlySeconds;
            float rise = ClaimFlyRise * (1f - ((1f - u) * (1f - u) * (1f - u)));
            float scale = 1f + (ClaimFlyGrow * Math.Min(1f, u * 2.5f));
            float alpha = u < 0.45f ? 1f : Math.Max(0f, 1f - ((u - 0.45f) / 0.55f));
            return (rise, scale, alpha);
        }

        /// <summary>
        /// Star <paramref name="i"/> of a claim's flight round the copy (its offset in the copy's sizes, its scale and alpha), or null
        /// outside the flight: they spring out round it as it leaves the card and twinkle out.
        /// </summary>
        public static (float Dx, float Dy, float Scale, float Alpha)? ClaimStar(int i, float since)
        {
            if (since < 0f || since >= ClaimFlySeconds || i < 0 || i >= ClaimStars)
            {
                return null;
            }

            float u = since / ClaimFlySeconds;
            double a = (2.0 * Math.PI * i / ClaimStars) + 0.4;
            float reach = 0.45f + (0.45f * (1f - ((1f - u) * (1f - u))));
            float far = reach * (i % 2 == 0 ? 1f : 0.78f);
            float scale = (u < 0.2f ? u / 0.2f : 1f - ((u - 0.2f) / 0.8f * 0.7f)) * (i % 2 == 0 ? 0.32f : 0.24f);
            float alpha = u < 0.55f ? 1f : Math.Max(0f, 1f - ((u - 0.55f) / 0.45f));
            return ((float)Math.Cos(a) * far, (float)Math.Sin(a) * far * 0.8f, scale, alpha);
        }

        /// <summary>
        /// Sparkle <paramref name="i"/> of the bar's burst <paramref name="age"/> s after it went off: its place along the bar
        /// (0 left, 1 right), its rise (a share of the bar's height, up negative), its scale (a share of the bar's height) and its
        /// alpha, and whether it is a star (else a white glint); null outside <see cref="SparkleSeconds"/>.
        /// </summary>
        public static (float X, float Dy, float Scale, float Alpha, bool Star)? BarSparkle(int i, float age)
        {
            if (age < 0f || age >= SparkleSeconds || i < 0 || i >= BarSparkles)
            {
                return null;
            }

            float u = age / SparkleSeconds;

            // Spread evenly along the bar with a fixed jitter, half thrown up and half down.
            float x = (i + 0.5f) / BarSparkles;
            x += 0.03f * (float)Math.Sin(i * 2.399);
            float side = i % 2 == 0 ? -1f : 1f;
            float throwOut = (0.5f + (0.35f * (float)Math.Abs(Math.Cos(i * 1.7)))) * (1f - ((1f - u) * (1f - u)));
            float scale = (u < 0.25f ? u / 0.25f : 1f - ((u - 0.25f) / 0.75f * 0.6f)) * (i % 3 == 0 ? 0.95f : 0.65f);
            float alpha = u < 0.5f ? 1f : Math.Max(0f, 1f - ((u - 0.5f) / 0.5f));
            return (Math.Max(0f, Math.Min(1f, x)), side * throwOut, scale, alpha, i % 3 == 0);
        }

        /// <summary>The bar's white flash at a burst (alpha), fading over <see cref="BurstSeconds"/>.</summary>
        public static float BurstFlash(float age) => age < 0f || age >= BurstSeconds ? 0f : 0.85f * (1f - (age / BurstSeconds));

        /// <summary>The bar's node popping to the next tier at a burst: a swell and back over <see cref="BurstSeconds"/>.</summary>
        public static float NodePop(float age)
        {
            if (age < 0f || age >= BurstSeconds)
            {
                return 1f;
            }

            float u = age / BurstSeconds;
            return 1f + (0.3f * (float)Math.Sin(Math.PI * u) * (1f - (0.3f * u)));
        }

        /// <summary>An ease that overshoots a little and settles (the divider's disc, the Claims popping in).</summary>
        public static float PopIn(float since, float seconds)
        {
            if (since <= 0f)
            {
                return 0f;
            }

            if (since >= seconds)
            {
                return 1f;
            }

            float u = since / seconds;
            const float s = 1.9f;
            float v = u - 1f;
            return 1f + (v * v * (((s + 1f) * v) + s));
        }
    }

    /// <summary>One fill of the opening's bar: within the tier <see cref="Tier"/> (its number) from one share to another, then a burst if it ends full.</summary>
    public readonly struct BloomPassFill
    {
        public BloomPassFill(int tier, float from, float to, float start, float end, bool burst)
        {
            Tier = tier;
            From = from;
            To = to;
            Start = start;
            End = end;
            Burst = burst;
        }

        /// <summary>The tier being filled (its number, 1 first; the bar's node shows it).</summary>
        public int Tier { get; }

        public float From { get; }

        public float To { get; }

        /// <summary>When the fill starts and reaches <see cref="To"/> (s since the page opened).</summary>
        public float Start { get; }

        public float End { get; }

        /// <summary>Whether it ends at the tier's end, so the bar bursts, empties and its node pops to the next tier.</summary>
        public bool Burst { get; }
    }

    /// <summary>What the opening's bar shows at a moment: its fill share, the hearts on it, its node's tier and state, the last burst's age.</summary>
    public readonly struct BloomPassBarPose
    {
        public BloomPassBarPose(float share, int hearts, int node, bool nodeReached, float burstAge)
        {
            Share = share;
            Hearts = hearts;
            Node = node;
            NodeReached = nodeReached;
            BurstAge = burstAge;
        }

        public float Share { get; }

        /// <summary>The hearts toward the node's tier (the "n/10" on the bar).</summary>
        public int Hearts { get; }

        /// <summary>The tier at the bar's right (its number).</summary>
        public int Node { get; }

        /// <summary>Whether that tier is reached (the pass complete).</summary>
        public bool NodeReached { get; }

        /// <summary>Seconds since the last burst, or a negative number when none went off yet.</summary>
        public float BurstAge { get; }
    }

    /// <summary>
    /// The pass page's opening after hearts came in (the owner's word of 2026-12-21, "update the golden pass slightly: the
    /// animations and a bit of the layout with the padlocks and the divider; this is how it must work", after the reference game's
    /// pass), as a timeline in seconds from the page's opening: the bar starts at the hearts the player last saw and fills to the
    /// new ones, bursting at each tier's end (sparkles and stars along it), emptying and its node popping to the next tier, then
    /// filling to the rest (<see cref="Bar"/>); then, if a tier was reached, the rows scroll to the new tier being earned
    /// (<see cref="ScrollShare"/>) as the old divider fades and the dimmed rows move with it, the padlock disc pops in at the new
    /// boundary with the new Claims (<see cref="DiscAt"/>) and the gold line grows out of it both ways (<see cref="LineGrowth"/>).
    /// Engine-free.
    /// </summary>
    public sealed class BloomPassOpening
    {
        private readonly BloomPassFill[] _fills;

        public BloomPassOpening(int from, int to, int perTier, int tiers)
        {
            int total = Math.Max(1, perTier) * Math.Max(0, tiers);
            perTier = Math.Max(1, perTier);
            To = Math.Max(0, Math.Min(total, to));
            From = Math.Max(0, Math.Min(To, from));
            Tiers = tiers;
            PerTier = perTier;
            FromReached = Math.Min(tiers, From / perTier);
            ToReached = Math.Min(tiers, To / perTier);

            // More tiers crossed than the bursts shown: the bar starts that many tiers before the end.
            int barFrom = ToReached - FromReached > BloomPassLook.MaxBursts ? (ToReached - BloomPassLook.MaxBursts) * perTier : From;
            BarFrom = barFrom;
            var fills = new List<BloomPassFill>();
            float t = BloomPassLook.OpenDelay;
            int v = barFrom;
            while (v < To)
            {
                int tierStart = (v / perTier) * perTier;
                int end = Math.Min(To, tierStart + perTier);
                float span = (end - v) / (float)perTier;
                float seconds = Math.Max(BloomPassLook.MinFillSeconds, BloomPassLook.TierFillSeconds * span);
                bool burst = end == tierStart + perTier;
                fills.Add(new BloomPassFill((v / perTier) + 1, (v - tierStart) / (float)perTier, (end - tierStart) / (float)perTier, t, t + seconds, burst));
                t += seconds + (burst ? BloomPassLook.BurstSeconds : 0f);
                v = end;
            }

            _fills = fills.ToArray();
            BarEnd = t;
            if (ToReached > FromReached)
            {
                ScrollStart = BarEnd + BloomPassLook.AfterBarSeconds;
                DiscAt = ScrollStart + BloomPassLook.ScrollSeconds;
                LineStart = DiscAt + BloomPassLook.DiscSeconds;
                Total = LineStart + BloomPassLook.LineSeconds;
            }
            else
            {
                ScrollStart = DiscAt = LineStart = Total = BarEnd;
            }
        }

        /// <summary>The hearts last seen and now.</summary>
        public int From { get; }

        public int To { get; }

        /// <summary>The hearts the bar starts at (<see cref="From"/>, or <see cref="BloomPassLook.MaxBursts"/> tiers before the end).</summary>
        public int BarFrom { get; }

        public int Tiers { get; }

        public int PerTier { get; }

        /// <summary>The tiers reached as last seen and now.</summary>
        public int FromReached { get; }

        public int ToReached { get; }

        /// <summary>The tiers newly reached (the bar's bursts are at most <see cref="BloomPassLook.MaxBursts"/> of them).</summary>
        public int Crossed => ToReached - FromReached;

        /// <summary>The bar's fills in order.</summary>
        public IReadOnlyList<BloomPassFill> Fills => _fills;

        /// <summary>When the bar is done, the scroll starts (the old divider fading, the dimmed rows moving), the disc pops with the new Claims, the line starts growing, and all is done (s).</summary>
        public float BarEnd { get; }

        public float ScrollStart { get; }

        public float DiscAt { get; }

        public float LineStart { get; }

        public float Total { get; }

        /// <summary>Whether the opening is over at <paramref name="t"/>.</summary>
        public bool Done(float t) => t >= Total;

        /// <summary>The bar at <paramref name="t"/>.</summary>
        public BloomPassBarPose Bar(float t)
        {
            float burstAge = -1f;
            if (_fills.Length == 0 || t >= BarEnd)
            {
                bool complete = ToReached >= Tiers;
                int node = complete ? Tiers : ToReached + 1;
                foreach (BloomPassFill f in _fills)
                {
                    if (f.Burst && t >= f.End)
                    {
                        burstAge = t - f.End;
                    }
                }

                return new BloomPassBarPose(complete ? 1f : (To - (ToReached * PerTier)) / (float)PerTier, complete ? PerTier : To - (ToReached * PerTier), node, complete, burstAge);
            }

            BloomPassFill shown = _fills[0];
            float share = shown.From;
            int tier = shown.Tier;
            bool reached = false;
            for (int i = 0; i < _fills.Length; i++)
            {
                BloomPassFill f = _fills[i];
                if (t < f.Start)
                {
                    break;
                }

                if (t < f.End)
                {
                    float u = (t - f.Start) / Math.Max(1e-4f, f.End - f.Start);
                    float eased = 1f - ((1f - u) * (1f - u));
                    share = f.From + ((f.To - f.From) * eased);
                    tier = f.Tier;
                    break;
                }

                // The fill is done: full and burst (then empty, the node on the next tier, or full on the last), or at its end.
                if (f.Burst)
                {
                    burstAge = t - f.End;
                    bool last = f.Tier >= Tiers;
                    share = last ? 1f : 0f;
                    tier = last ? Tiers : f.Tier + 1;
                    reached = last;
                }
                else
                {
                    share = f.To;
                    tier = f.Tier;
                }
            }

            int hearts = (int)Math.Floor((share * PerTier) + 1e-3f);
            return new BloomPassBarPose(share, hearts, tier, reached, burstAge);
        }

        /// <summary>The tiers the rows show reached at <paramref name="t"/> (the nodes, the dim, the divider's place): the old ones until the scroll starts.</summary>
        public int RowsReached(float t) => t < ScrollStart ? FromReached : ToReached;

        /// <summary>The scroll's progress from the old tier being earned to the new one (0 to 1, eased in and out).</summary>
        public float ScrollShare(float t)
        {
            if (Crossed <= 0 || t <= ScrollStart)
            {
                return 0f;
            }

            float u = Math.Min(1f, (t - ScrollStart) / BloomPassLook.ScrollSeconds);
            return u * u * (3f - (2f * u));
        }

        /// <summary>The old divider's alpha as it fades when the scroll starts.</summary>
        public float OldLineAlpha(float t) => Crossed <= 0 || t < ScrollStart ? 1f : Math.Max(0f, 1f - ((t - ScrollStart) / BloomPassLook.OldLineFadeSeconds));

        /// <summary>The new divider's disc scale (0 before <see cref="DiscAt"/>, popping to 1).</summary>
        public float DiscScale(float t) => Crossed <= 0 ? 1f : BloomPassLook.PopIn(t - DiscAt, BloomPassLook.DiscSeconds);

        /// <summary>The new divider's line growth out of the disc (0 to 1, ease-out).</summary>
        public float LineGrowth(float t)
        {
            if (Crossed <= 0 || t >= Total)
            {
                return 1f;
            }

            float u = Math.Max(0f, Math.Min(1f, (t - LineStart) / BloomPassLook.LineSeconds));
            return 1f - ((1f - u) * (1f - u));
        }

        /// <summary>Whether tier <paramref name="tier"/>'s Claims are shown at <paramref name="t"/> (a newly reached tier's from <see cref="DiscAt"/>).</summary>
        public bool ClaimShown(int tier, float t) => tier <= FromReached || t >= DiscAt;

        /// <summary>A newly reached tier's Claim's scale as it pops in with the disc.</summary>
        public float ClaimScale(int tier, float t) => tier <= FromReached ? 1f : BloomPassLook.PopIn(t - DiscAt, BloomPassLook.ClaimShowSeconds);
    }
}
