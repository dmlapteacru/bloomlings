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

    /// <summary>One row of the rewards popup: the milestone's level, its state and what it grants (null for one already granted).</summary>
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
    /// milestones as rows from the oldest at the bottom: his green node and pale green card with the check once granted, his gold
    /// node with leaves and gold card for the next one, his cream node and card with the game's padlock further on, each card the
    /// milestone's rewards (the coins, the boosters, the item) with "×N". Measured on his mockup (941 × 1672) in units of his card,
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

        /// <summary>A row's card: from the well's left, its width and height, and the step between rows (units).</summary>
        public const float RowLeft = 220f;

        public const float RowWidth = 480f;

        public const float RowHeight = 212f;

        public const float RowPitch = 238f;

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
        /// </summary>
        public static BloomRewardsRegions Layout(float screenWidth, Box area, int count, float scroll = 0f)
        {
            float k = Math.Min(screenWidth * WidthShare, area.Width) / CardUnits;
            float least = WellTop + RowHead + RowHeight + RowFoot + WellFoot;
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

            Box well = new Box(card.Left + (WellSide * k), card.Top + (WellTop * k), card.Right - (WellSide * k), card.Bottom - (WellFoot * k));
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
                Bar = U(BarInset, BarTop, CardUnits - BarInset, BarTop + BarHeight),
                Pill = Box.FromCenter(card.CenterX, card.Top + (PillY * k), PillWidth * k, PillHeight * k),
                Well = well,
                View = well,
                Track = new Box(nodeX - (TrackWidth * k / 2f), well.Top, nodeX + (TrackWidth * k / 2f), well.Bottom),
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
        /// A card's parts for <paramref name="rewards"/> rewards: one reward big at the card's middle left with its "×N" beside
        /// it, as his; two side by side, each with its "×N" beside it; three or more in two rows (the owner's word of 2026-12-20,
        /// "the rewards in two rows if they don't fit"), the top row the longer, each its icon with its "×N" beside it; the check
        /// in the middle; the padlock at the bottom right.
        /// </summary>
        public static BloomRowParts Row(Box row, int rewards)
        {
            float w = row.Width, h = row.Height;
            Box check = Box.FromCenter(row.CenterX, row.CenterY, h * 0.56f, h * 0.56f);
            Box padlock = Box.FromCenter(row.Left + (w * 0.912f), row.Top + (h * 0.78f), h * 0.25f, h * 0.275f);
            var slots = new List<(Box Icon, Box Count)>();
            float left = row.Left + (w * 0.05f), right = row.Left + (w * 0.86f);
            if (rewards == 1)
            {
                // His one big reward with its "×N" beside it.
                float side = h * 0.62f;
                slots.Add((Box.FromCenter(row.Left + (w * 0.4f), row.CenterY, side, side),
                    new Box(row.Left + (w * 0.55f), row.CenterY - (h * 0.2f), row.Left + (w * 0.86f), row.CenterY + (h * 0.2f))));
            }
            else if (rewards == 2)
            {
                Line(slots, left, right, row.CenterY, h * 0.56f, h * 0.36f, 2);
            }
            else if (rewards > 2)
            {
                int top = (rewards + 1) / 2;
                float band = h * 0.42f;
                Line(slots, left, right, row.Top + (h * 0.27f), band * 0.86f, band * 0.66f, top);
                Line(slots, left, right, row.Top + (h * 0.71f), band * 0.86f, band * 0.66f, rewards - top, top);
            }

            return new BloomRowParts(row, slots, check, padlock);
        }

        /// <summary>
        /// <paramref name="count"/> rewards side by side between <paramref name="left"/> and <paramref name="right"/> on the line
        /// <paramref name="cy"/>, centred in cells as wide as a line of <paramref name="cells"/> (so a shorter second row lines
        /// up under the first), each its icon at most <paramref name="iconMax"/> with its "×N" beside it.
        /// </summary>
        private static void Line(List<(Box Icon, Box Count)> slots, float left, float right, float cy, float iconMax, float countHeight, int count, int cells = 0)
        {
            int across = Math.Max(count, cells);
            float cell = (right - left) / across;
            float side = Math.Min(iconMax, cell * 0.52f);
            float start = left + ((right - left) - (cell * count)) / 2f;
            for (int i = 0; i < count; i++)
            {
                float x = start + (cell * i);
                Box icon = Box.FromCenter(x + (cell * 0.3f), cy, side, side);
                slots.Add((icon, new Box(icon.Right - (side * 0.04f), cy - (countHeight / 2f), x + (cell * 0.98f), cy + (countHeight / 2f))));
            }
        }

        /// <summary>How long the green takes to climb the track to the next milestone's node when the popup opens (seconds).</summary>
        public const float ClimbSeconds = 0.6f;

        /// <summary>The track's green from the well's foot up to the next milestone's node, climbing over <see cref="ClimbSeconds"/> after the popup opens; null before it starts.</summary>
        public static Box? Fill(BloomRewardsRegions r, int current, float since)
        {
            float u = Math.Max(0f, Math.Min(1f, since / ClimbSeconds));
            if (u <= 0f)
            {
                return null;
            }

            float eased = 1f - ((1f - u) * (1f - u) * (1f - u));
            float target = r.Rows.Count == 0 ? r.Track.Bottom
                : current >= r.Rows.Count ? r.Track.Top
                : r.Nodes[Math.Max(0, current)].CenterY;
            target = Math.Max(r.Track.Top, Math.Min(r.Track.Bottom, target));
            float top = r.Track.Bottom - ((r.Track.Bottom - target) * eased);
            return new Box(r.Track.Left, top, r.Track.Right, r.Track.Bottom);
        }

        /// <summary>When the climbing green passes a granted node (seconds after opening): its pop starts then.</summary>
        public static float PassedAt(BloomRewardsRegions r, int index, int current)
        {
            if (r.Rows.Count == 0 || r.Track.Height <= 0f)
            {
                return 0f;
            }

            float target = current >= r.Rows.Count ? r.Track.Top : r.Nodes[Math.Max(0, current)].CenterY;
            float span = Math.Max(1f, r.Track.Bottom - Math.Max(r.Track.Top, target));
            float share = Math.Max(0f, Math.Min(1f, (r.Track.Bottom - r.Nodes[index].CenterY) / span));
            // The inverse of Fill's ease-out cubic.
            return ClimbSeconds * (1f - (float)Math.Pow(1f - share, 1.0 / 3.0));
        }

        /// <summary>A granted node's pop as the green passes it: up to 1.12 and back over 0.3 s.</summary>
        public static float NodePop(float t)
        {
            if (t <= 0f || t >= 0.3f)
            {
                return 1f;
            }

            return 1f + (0.12f * (float)Math.Sin(Math.PI * t / 0.3f));
        }

        /// <summary>The next milestone's node and card breathing: 1 ± 3 % over 1.6 s.</summary>
        public static float Breath(float t) => 1f + (0.03f * (float)Math.Sin(2.0 * Math.PI * Math.Max(0f, t) / 1.6));
    }
}
