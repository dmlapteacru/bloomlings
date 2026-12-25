using System;
using System.Collections.Generic;
using Bloomlings.Client.App.Progression;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>A milestone's row in the rewards popup: granted, the next one, or one further on.</summary>
    public enum BloomRowState
    {
        Claimed,
        Current,
        Later,
    }

    /// <summary>A reward popup's well (the cards the same cream and light green in all; the Bloom Pass alone has its own red and gold).</summary>
    public enum RewardTheme
    {
        /// <summary>The owner's green well (Bloom Rewards, the popup of Home's bar, as his mockup).</summary>
        Leaf,

        /// <summary>The neutral sand well (every mini-game's stages: no event's or pass' colour, the owner's word of 2026-12-22).</summary>
        Sand,
    }

    /// <summary>One row of the rewards popup: the milestone's level, its state and what it grants (null for one already granted: its card shows only the check).</summary>
    public sealed record BloomStep(int Level, BloomRowState State, MilestoneGrant? Grant);

    /// <summary>The parts of one reward card: its card, the reward slots (each an icon and its count), the check and the padlock.</summary>
    public readonly struct BloomRowParts
    {
        public BloomRowParts(Box row, IReadOnlyList<(Box Icon, Box Count)> slots, Box check, Box padlock)
        {
            Row = row;
            Slots = slots;
            Check = check;
            Padlock = padlock;
        }

        public Box Row { get; }

        public IReadOnlyList<(Box Icon, Box Count)> Slots { get; }

        public Box Check { get; }

        public Box Padlock { get; }
    }

    /// <summary>The rewards popup's boxes (screen pixels): see <see cref="BloomRewardsLook.Layout"/>.</summary>
    public sealed class BloomRewardsRegions
    {
        public Box Card { get; init; }

        public Box Sign { get; init; }

        public Box Info { get; init; }

        public Box Close { get; init; }

        public Box Bar { get; init; }

        public Box Pill { get; init; }

        public Box Well { get; init; }

        /// <summary>The well's inside the rows scroll in (clipped).</summary>
        public Box View { get; init; }

        /// <summary>The track down the well, behind the nodes.</summary>
        public Box Track { get; init; }

        /// <summary>The rows' cards, the oldest (index 0) at the bottom.</summary>
        public IReadOnlyList<Box> Rows { get; init; } = Array.Empty<Box>();

        /// <summary>The rows' nodes (the owner's chip canvas, its circle in the middle), centred on the track.</summary>
        public IReadOnlyList<Box> Nodes { get; init; } = Array.Empty<Box>();

        /// <summary>How far the rows scroll up at most (pixels; 0 shows the bottom).</summary>
        public float MaxScroll { get; init; }

        /// <summary>Screen pixels a mockup unit (the card is <see cref="BloomRewardsLook.CardUnits"/> wide).</summary>
        public float K { get; init; }
    }

    /// <summary>
    /// The popup of Home's progress bar (the owner's mockup "Bloom Rewards" and his BloomRewards_Sprites.zip of 2026-12-19: "Home
    /// has a progress bar; implement its opening, like the mockup; the buttons and some things from our game; the title"): his
    /// cream card under the game's wooden title sign with the game's blue (i) and red round close over its top corners, Home's bar
    /// (the wins toward the next milestone), a cream pill with the wins to go, and his green well with the track and the
    /// milestones as rows from the oldest at the bottom. Since his word of 2026-12-21 ("we made excellent reward cards in the pass,
    /// this is the ideal; bring the popups that a progress bar with rewards opens to this format, the cream popup and the same cards
    /// as in the pass, in texture and structure") the rows are laid out as the Bloom Pass'; since his word of 2026-12-22 ("nowhere but in
    /// the pass may the cards sparkle; not gold cards everywhere; simply cream") each card is his cream one, a granted one's his light
    /// green one, still, each reward's icon big with its count right under it
    /// (coins "+N", boosters "×N") overlapping its foot a little, the padlock big over the card's bottom right corner, a granted one's card with only the
    /// check in its middle (his word of that day: "for the claimed rewards just the check in the middle, without the reward"); no divider and no dim (his word of 2026-12-22: "in the
    /// ordinary progresses we don't put the divider with the padlock, only the padlock on the cards"). The mini-games' stages popup (<see cref="MiniGameStagesLook"/>) is
    /// laid out by the same <see cref="Layout"/> without the bar. Measured on his mockup (941 × 1672) in units of his card,
    /// <see cref="CardUnits"/> wide. Engine-free.
    /// </summary>
    public static class BloomRewardsLook
    {
        /// <summary>The card's width in mockup units (his card from x 45 to 895).</summary>
        public const float CardUnits = 850f;

        /// <summary>The card's height in mockup units (from under the sign's top to the well's foot and the rim).</summary>
        public const float CardTallUnits = 1282f;

        /// <summary>The card's width as a share of the screen's (850 of his 941).</summary>
        public const float WidthShare = 0.903f;

        /// <summary>How far the title sign stands over the card's top edge (units).</summary>
        public const float SignRise = 16f;

        public const float SignWidth = 610f;

        public const float SignHeight = 112f;

        /// <summary>The (i) and the close: their centres' inset from the card's sides and their y on the sign's line (units).</summary>
        public const float ButtonInset = 62f;

        public const float ButtonY = 40f;

        public const float ButtonSize = 96f;

        public const float BarTop = 132f;

        public const float BarHeight = 92f;

        public const float BarInset = 52f;

        public const float PillY = 268f;

        public const float PillWidth = 340f;

        public const float PillHeight = 58f;

        public const float WellTop = 300f;

        /// <summary>The pill's middle and the well's top without the bar (the mini-games' stages popup, the time left right under the sign; units).</summary>
        public const float PlainPillY = 148f, PlainWellTop = 200f;

        /// <summary>The pill's height without the bar, where it has the room under the sign to itself (units).</summary>
        public const float PlainPillHeight = 72f;

        public const float WellSide = 35f;

        public const float WellFoot = 35f;

        /// <summary>
        /// The well's corner radius (units): round enough to stay inside the card's inner corner (the owner's word of
        /// 2026-12-20: "the inner green box covers the outer one at the bottom, the corners"), with his card's corner drawn
        /// <see cref="CardBorderUnits"/> big.
        /// </summary>
        public const float WellRadius = 60f;

        /// <summary>The track's middle from the well's left, and its width (units).</summary>
        public const float TrackX = 135f;

        public const float TrackWidth = 22f;

        /// <summary>A node's box: the owner's chip canvas (624 × 480), its circle about 0.73 of it wide (units).</summary>
        public const float NodeWidth = 137f;

        public const float NodeHeight = 105f;

        /// <summary>The next milestone's node, a little larger, as his.</summary>
        public const float CurrentNodeScale = 1.1f;

        /// <summary>
        /// A row's card: from the well's left, its width and height, and the step between rows (units): the pass' card grown to one
        /// column, the same gap between the rows as the pass' (<see cref="BloomPassLook.RowPitch"/> less its card).
        /// </summary>
        public const float RowLeft = 214f;

        public const float RowWidth = 520f;

        public const float RowHeight = 230f;

        public const float RowPitch = 274f;

        /// <summary>The first row's gap over the well's foot and the last one's under its top (units).</summary>
        public const float RowFoot = 30f;

        public const float RowHead = 38f;

        /// <summary>His cream card's 9-slice: the corner's share of the picture (966 × 1452) across and down.</summary>
        public const float CardSliceX = 0.16f;

        public const float CardSliceY = 0.107f;

        /// <summary>
        /// How big his card's corner piece (155 of its pixels) is drawn (units): its outer corner about 105 units round, its
        /// cream bevel about 24 units, so the well's corners at <see cref="WellSide"/> and <see cref="WellRadius"/> stay inside.
        /// </summary>
        public const float CardBorderUnits = 125f;

        /// <summary>His node's circle across the chip's canvas (about 456 of its 624 pixels).</summary>
        public const float ChipCircleShare = 0.73f;

        /// <summary>The bar's fill running from empty as the popup opens: its delay and length (seconds).</summary>
        public const float BarDelay = 0.15f;

        public const float BarSeconds = 0.6f;

        /// <summary>
        /// The wins done and the span of Home's bar, as Home counts them: from the last milestone of any cadence before
        /// <paramref name="nextLevel"/> to it.
        /// </summary>
        public static (int Done, int Span) Span(MilestoneTable table, int nextLevel, int winsToGo)
        {
            int previous = 0;
            foreach (MilestoneCadence cadence in table.Cadences)
            {
                previous = Math.Max(previous, ((Math.Max(1, nextLevel) - 1) / cadence.Every) * cadence.Every);
            }

            int span = Math.Max(1, nextLevel - previous);
            return (Math.Max(0, Math.Min(span, span - winsToGo)), span);
        }

        /// <summary>How many granted milestones the list keeps under the next one, and how many it shows ahead.</summary>
        public const int ClaimedShown = 2;

        public const int AheadShown = 8;

        /// <summary>The rows of the popup for a player who has won up to <paramref name="highestCompleted"/>: the last granted milestones, then the next ones.</summary>
        public static IReadOnlyList<BloomStep> Steps(MilestoneService milestones, int highestCompleted)
        {
            var steps = new List<BloomStep>();
            var claimed = new List<int>();
            int after = 0;
            while (milestones.Table.NextMilestoneLevel(after) is int level && level <= highestCompleted)
            {
                claimed.Add(level);
                after = level;
            }

            for (int i = Math.Max(0, claimed.Count - ClaimedShown); i < claimed.Count; i++)
            {
                steps.Add(new BloomStep(claimed[i], BloomRowState.Claimed, null));
            }

            IReadOnlyList<MilestoneGrant> ahead = milestones.Upcoming(highestCompleted, AheadShown);
            for (int i = 0; i < ahead.Count; i++)
            {
                steps.Add(new BloomStep(ahead[i].Level, i == 0 ? BloomRowState.Current : BloomRowState.Later, ahead[i]));
            }

            return steps;
        }

        /// <summary>The index of the next milestone's row (the first not granted), or the count when all are granted.</summary>
        public static int CurrentIndex(IReadOnlyList<BloomStep> steps)
        {
            for (int i = 0; i < steps.Count; i++)
            {
                if (steps[i].State != BloomRowState.Claimed)
                {
                    return i;
                }
            }

            return steps.Count;
        }

        /// <summary>
        /// The popup laid out in <paramref name="area"/> (the room between Home's header and the bottom menu, screen pixels):
        /// the card <see cref="WidthShare"/> of the screen wide (narrower where the area is short), filling the area's height
        /// under its sign, as his does between the header and the menu; <paramref name="count"/> rows, scrolled up by <paramref name="scroll"/> pixels.
        /// Without <paramref name="bar"/> (the mini-games' stages) the pill and the well move up into its room and the track runs
        /// from the first node to the last, as the pass'.
        /// </summary>
        public static BloomRewardsRegions Layout(float screenWidth, Box area, int count, float scroll = 0f, bool bar = true)
        {
            float wellTop = bar ? WellTop : PlainWellTop;
            float k = Math.Min(screenWidth * WidthShare, area.Width) / CardUnits;
            float least = wellTop + RowHead + RowHeight + RowFoot + WellFoot;
            if (!bar)
            {
                // The stages popup is no taller than its stages need (Butterfly Catch and Flower Pop have three).
                float needs = SignRise + wellTop + RowHead + RowFoot + (count * RowHeight) + (Math.Max(0, count - 1) * (RowPitch - RowHeight)) + WellFoot;
                float spare = Math.Max(0f, area.Height - (needs * k));
                area = new Box(area.Left, area.Top + (spare / 2f), area.Right, area.Bottom - (spare / 2f));
            }

            float room = area.Height - (SignRise * k);
            if (room < least * k)
            {
                k = Math.Max(1e-3f, room / least);
            }

            // On a phone taller than his mockup the card grows down to the bottom menu: more rows in view.
            float width = CardUnits * k, height = Math.Max(least * k, room);
            float top = area.Top + (SignRise * k) + Math.Max(0f, (room - height) / 2f);
            var card = new Box(area.CenterX - (width / 2f), top, area.CenterX + (width / 2f), top + height);
            Box U(float l, float t, float r, float b) => new Box(card.Left + (l * k), card.Top + (t * k), card.Left + (r * k), card.Top + (b * k));

            Box well = new Box(card.Left + (WellSide * k), card.Top + (wellTop * k), card.Right - (WellSide * k), card.Bottom - (WellFoot * k));
            float content = (RowHead + RowFoot + (count * RowHeight) + (Math.Max(0, count - 1) * (RowPitch - RowHeight))) * k;
            float max = Math.Max(0f, content - well.Height);
            float shift = Math.Max(0f, Math.Min(max, scroll));
            var rows = new Box[count];
            var nodes = new Box[count];
            float nodeX = well.Left + (TrackX * k);
            for (int i = 0; i < count; i++)
            {
                float bottom = well.Bottom - (RowFoot * k) - (i * RowPitch * k) + shift;
                rows[i] = new Box(well.Left + (RowLeft * k), bottom - (RowHeight * k), well.Left + ((RowLeft + RowWidth) * k), bottom);
                nodes[i] = Box.FromCenter(nodeX, rows[i].CenterY, NodeWidth * k, NodeHeight * k);
            }

            return new BloomRewardsRegions
            {
                Card = card,
                Sign = Box.FromCenter(card.CenterX, card.Top - (SignRise * k) + (SignHeight * k / 2f), SignWidth * k, SignHeight * k),
                Info = Box.FromCenter(card.Left + (ButtonInset * k), card.Top + (ButtonY * k), ButtonSize * k, ButtonSize * k),
                Close = Box.FromCenter(card.Right - (ButtonInset * k), card.Top + (ButtonY * k), ButtonSize * k, ButtonSize * k),
                Bar = bar ? U(BarInset, BarTop, CardUnits - BarInset, BarTop + BarHeight) : Box.FromCenter(card.CenterX, card.Top + (PlainPillY * k), 0f, 0f),
                Pill = Box.FromCenter(card.CenterX, card.Top + ((bar ? PillY : PlainPillY) * k), PillWidth * k, (bar ? PillHeight : PlainPillHeight) * k),
                Well = well,
                View = well,
                Track = new Box(nodeX - (TrackWidth * k / 2f), bar || count == 0 ? well.Top : nodes[count - 1].CenterY, nodeX + (TrackWidth * k / 2f), well.Bottom),
                Rows = rows,
                Nodes = nodes,
                MaxScroll = max,
                K = k,
            };
        }

        /// <summary>
        /// The scroll that shows the next milestone's row (index <paramref name="current"/>) with the granted ones under it, as his
        /// mockup (two granted under the next): the bottom of the list unless the next row would sit too high.
        /// </summary>
        public static float Focus(BloomRewardsRegions unscrolled, int current)
        {
            if (unscrolled.Rows.Count == 0)
            {
                return 0f;
            }

            int index = Math.Max(0, Math.Min(unscrolled.Rows.Count - 1, current));
            // Two rows under it (the list's bottom when that fits), but the row itself always whole in view on a short well.
            float under = Math.Max(0, index - ClaimedShown) * RowPitch * unscrolled.K;
            Box row = unscrolled.Rows[index];
            float least = unscrolled.View.Top - row.Top, most = unscrolled.View.Bottom - row.Bottom;
            float scroll = Math.Max(least, Math.Min(most, under));
            return Math.Max(0f, Math.Min(unscrolled.MaxScroll, scroll));
        }

        /// <summary>
        /// A card's parts for <paramref name="rewards"/> rewards, after the pass' card (<see cref="BloomPassLook.Card"/>): one reward
        /// big in the middle with its count right under it; two or three side by side, each with its count under it; four or more in
        /// two rows (the owner's word of 2026-12-20, "the rewards in two rows if they don't fit"), the top row the longer; the
        /// padlock big over the bottom right corner, the rewards clear of it; a claimed card's check big in its middle.
        /// </summary>
        public static BloomRowParts Row(Box row, int rewards)
        {
            float w = row.Width, h = row.Height;
            BloomPassCardParts pass = BloomPassLook.Card(row, true);
            var slots = new List<(Box Icon, Box Count)>();
            float left = row.Left + (w * 0.05f), right = row.Left + (w * 0.845f);
            if (rewards == 1)
            {
                slots.Add((pass.Icon, pass.Count));
            }
            else if (rewards <= 3)
            {
                Line(slots, left, right, row.Top + (h * 0.09f), h * 0.6f, h * 0.24f, rewards);
            }
            else
            {
                int top = (rewards + 1) / 2;
                Line(slots, left, right, row.Top + (h * 0.06f), h * 0.33f, h * 0.17f, top);
                Line(slots, left, right, row.Top + (h * 0.5f), h * 0.33f, h * 0.17f, rewards - top, top);
            }

            return new BloomRowParts(row, slots, Box.FromCenter(row.CenterX, row.CenterY, h * CheckShare, h * CheckShare), pass.Padlock.Scale(BloomPassLook.PadlockScaleUp, BloomPassLook.PadlockScaleUp));
        }

        /// <summary>A claimed card's check in its middle, of the card's height.</summary>
        public const float CheckShare = 0.62f;

        /// <summary>Where a count's letters show in its box, over and under its middle, and how far a reward's picture reaches under their top (shares of the box's height).</summary>
        public const float CountHead = 0.35f, CountFoot = 0.38f, CountOverlap = 0.2f;

        /// <summary>
        /// The rewards settled so that each count overlaps its picture a little (the owner's word of 2026-12-21: "the text must
        /// lie slightly over the rewards' icons"), whatever clear room a picture has in its box: each icon moved down onto its
        /// count by where the picture shows in the box (<paramref name="seen"/>: its top and bottom as shares of the box), the
        /// counts of a line staying on one line; then all of them moved together so what shows is centred on <paramref name="card"/>.
        /// </summary>
        public static IReadOnlyList<(Box Icon, Box Count)> Settle(Box card, IReadOnlyList<(Box Icon, Box Count)> slots, IReadOnlyList<(float Head, float Foot)> seen)
        {
            var settled = new (Box Icon, Box Count)[slots.Count];
            float top = float.MaxValue, bottom = float.MinValue;
            for (int i = 0; i < slots.Count; i++)
            {
                (Box icon, Box count) = slots[i];
                float foot = count.CenterY + ((CountOverlap - CountHead) * count.Height);
                Box moved = icon.Offset(0f, foot - (icon.Top + (seen[i].Foot * icon.Height)));
                settled[i] = (moved, count);
                top = Math.Min(top, moved.Top + (seen[i].Head * moved.Height));
                bottom = Math.Max(bottom, count.CenterY + (CountFoot * count.Height));
            }

            float shift = slots.Count == 0 ? 0f : card.CenterY - ((top + bottom) / 2f);
            for (int i = 0; i < settled.Length; i++)
            {
                settled[i] = (settled[i].Icon.Offset(0f, shift), settled[i].Count.Offset(0f, shift));
            }

            return settled;
        }

        /// <summary>
        /// <paramref name="count"/> rewards side by side between <paramref name="left"/> and <paramref name="right"/> from
        /// <paramref name="top"/>, centred in cells as wide as a line of <paramref name="cells"/> (so a shorter second row lines
        /// up under the first), each its icon at most <paramref name="iconMax"/> with its count right under it, touching it.
        /// </summary>
        private static void Line(List<(Box Icon, Box Count)> slots, float left, float right, float top, float iconMax, float countHeight, int count, int cells = 0)
        {
            int across = Math.Max(count, cells);
            float cell = (right - left) / across;
            float side = Math.Min(iconMax, cell * 0.94f);
            float start = left + ((right - left) - (cell * count)) / 2f;
            float cy = top + (iconMax / 2f);
            for (int i = 0; i < count; i++)
            {
                float x = start + (cell * (i + 0.5f));
                Box icon = Box.FromCenter(x, cy, side, side);
                float countTop = icon.Bottom - (countHeight * 0.2f);
                slots.Add((icon, new Box(x - (cell * 0.47f), countTop, x + (cell * 0.47f), countTop + countHeight)));
            }
        }

        /// <summary>How long the lime fill takes to climb the track to the current node when the popup opens (seconds).</summary>
        public const float ClimbSeconds = 0.6f;

        /// <summary>
        /// Where the track's fill ends with <paramref name="reached"/> rows reached and <paramref name="part"/> of the way to the next one done
        /// (the owner's word of 2026-12-25: "the progress must reflect everything correctly"): the last reached node, then from its edge up to the
        /// edge of the next one, which it touches only as that row is reached; the track's top once all are. The first row's way starts at the track's foot.
        /// </summary>
        private static float ClimbTo(BloomRewardsRegions r, int reached, float part)
        {
            float end;
            if (reached >= r.Nodes.Count)
            {
                end = r.Track.Top;
            }
            else if (part <= 0f)
            {
                end = reached <= 0 ? r.Track.Bottom : r.Nodes[reached - 1].CenterY;
            }
            else
            {
                float circle = r.Nodes[reached].Width * BloomPassLook.ChipCircleShare / 2f;
                float from = reached <= 0 ? r.Track.Bottom : r.Nodes[reached - 1].CenterY - circle, to = r.Nodes[reached].CenterY + (circle * CurrentNodeScale);
                end = from + ((to - from) * Math.Min(1f, part));
            }

            return Math.Max(r.Track.Top, Math.Min(r.Track.Bottom, end));
        }

        /// <summary>
        /// The share of its way up the fill has climbed <paramref name="since"/> seconds after the popup opens (0 to 1, quick then
        /// settling).
        /// </summary>
        public static float ClimbShare(float since)
        {
            float u = Math.Max(0f, Math.Min(1f, since / ClimbSeconds));
            return 1f - ((1f - u) * (1f - u) * (1f - u));
        }

        /// <summary>
        /// The track's lime fill from its foot up over the reached nodes and <paramref name="part"/> of the way to the next one, climbing over
        /// <see cref="ClimbSeconds"/> after the popup opens; null before it starts and while nothing is done.
        /// </summary>
        public static Box? Fill(BloomRewardsRegions r, int reached, float part, float since)
        {
            float share = ClimbShare(since);
            if (share <= 0f || (reached <= 0 && part <= 0f) || r.Rows.Count == 0)
            {
                return null;
            }

            return new Box(r.Track.Left, r.Track.Bottom - ((r.Track.Bottom - ClimbTo(r, reached, part)) * share), r.Track.Right, r.Track.Bottom);
        }

        /// <summary>When the climbing fill passes a reached node (seconds after opening): its pop starts then.</summary>
        public static float PassedAt(BloomRewardsRegions r, int index, int reached, float part)
        {
            if (r.Rows.Count == 0 || r.Track.Height <= 0f)
            {
                return 0f;
            }

            float span = Math.Max(1f, r.Track.Bottom - ClimbTo(r, reached, part));
            float share = Math.Max(0f, Math.Min(1f, (r.Track.Bottom - r.Nodes[index].CenterY) / span));

            // The inverse of ClimbShare's ease-out cubic.
            return ClimbSeconds * (1f - (float)Math.Pow(1f - share, 1.0 / 3.0));
        }

        /// <summary>A reached node's pop as the fill passes it: up to 1.12 and back over 0.3 s.</summary>
        public static float NodePop(float t)
        {
            if (t <= 0f || t >= 0.3f)
            {
                return 1f;
            }

            return 1f + (0.12f * (float)Math.Sin(Math.PI * t / 0.3f));
        }

        /// <summary>
        /// The next row's node and card as the climbing fill gets to them: one soft swell of 4 % over 0.6 s, then still for good (the owner's word
        /// of 2026-12-25: "the next stage's plaque must not pulse endlessly").
        /// </summary>
        public static float Arrive(float since)
        {
            float u = (since - (ClimbSeconds * 0.7f)) / 0.6f;
            if (u <= 0f || u >= 1f)
            {
                return 1f;
            }

            float swell = (float)Math.Sin(Math.PI * u);
            return 1f + (0.04f * swell * swell);
        }
    }
}
