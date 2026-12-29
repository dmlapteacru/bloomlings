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
        public const float DividerThickness = 14f, DividerInset = 10f, DiscSize = 90f;

        /// <summary>The padlock's height on the coin (a share of the coin's width).</summary>
        public const float LockOnDisc = 0.6f;

        /// <summary>How strongly the rows past the divider are dimmed (the well's dim over them).</summary>
        public const float DimAlpha = 0.6f;

        /// <summary>The padlock picture's box over the corner badge's: its picture has a clear edge, so it is drawn larger to stand as big as the check.</summary>
        public const float PadlockScaleUp = 1.4f;

        /// <summary>The bar's burst at a full tier (s): its flash and the node's swell, and the life of its sparkles; how many of them.</summary>
        public const float BurstSeconds = 0.34f, SparkleSeconds = 0.62f;

        public const int BarSparkles = 30;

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
        /// The y of the boundary after <paramref name="tiers"/> tiers, a whole number (<see cref="LineAt"/>'s place) or any part between two: an
        /// opening moves it through the rows.
        /// </summary>
        public static float EdgeY(IReadOnlyList<Box> free, float tiers)
        {
            if (free.Count == 0)
            {
                return 0f;
            }

            float pitch = free.Count > 1 ? free[1].Top - free[0].Top : free[0].Height;
            return free[0].Top - ((pitch - free[0].Height) / 2f) + (tiers * pitch);
        }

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
            float life = SparkleSeconds * (0.7f + (0.3f * Motion.Vary(7, i, 1)));
            if (age < 0f || age >= life || i < 0 || i >= BarSparkles)
            {
                return null;
            }

            // Out of the bar's two edges, spread along them, up and down in turn, the farther the slower.
            float u = age / life;
            float x = ((i + 0.5f) / BarSparkles) + (0.05f * (Motion.Vary(7, i, 2) - 0.5f)) + (0.03f * (Motion.Vary(7, i, 3) - 0.5f) * u);
            float side = i % 2 == 0 ? -1f : 1f;
            float far = 0.42f + ((0.25f + (0.75f * Motion.Vary(7, i, 4))) * Motion.Out(u));
            bool star = i % 3 == 0;
            float scale = (star ? 0.5f + (0.35f * Motion.Vary(7, i, 5)) : 0.22f + (0.26f * Motion.Vary(7, i, 5))) * (u < 0.15f ? u / 0.15f : 1f - (0.7f * Motion.Span(u, 0.15f, 0.85f)));
            return (Motion.Clamp01(x), side * far, scale, 1f - Motion.Smooth(Motion.Span(u, 0.45f, 0.55f)), star);
        }

        /// <summary>The bar's flash at a burst (alpha): at once, then gone over <see cref="BurstSeconds"/>.</summary>
        public static float BurstFlash(float age) => age < 0f || age >= BurstSeconds ? 0f : (1f - (age / BurstSeconds)) * (1f - (age / BurstSeconds));

        /// <summary>The bar's node popping to the next tier at a burst: a swell and back over <see cref="BurstSeconds"/>.</summary>
        public static float NodePop(float age) => age < 0f ? 1f : 1f + (0.28f * Motion.Bump(age, 0f, BurstSeconds));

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
}
