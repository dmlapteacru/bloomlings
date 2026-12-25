using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>A reward card's tooltip on the screen (<see cref="RewardTipLook"/>).</summary>
    public readonly struct RewardTipRegions
    {
        public RewardTipRegions(Box bubble, float tailX, float tail, bool below, Box[] lines, Box[] icons, Box[] counts, Box[] pluses)
        {
            Bubble = bubble;
            TailX = tailX;
            Tail = tail;
            Below = below;
            Lines = lines;
            Icons = icons;
            Counts = counts;
            Pluses = pluses;
        }

        public Box Bubble { get; }

        /// <summary>The tail's middle and how far its tip stands out of the bubble.</summary>
        public float TailX { get; }

        public float Tail { get; }

        /// <summary>Whether the bubble hangs under what was tapped, its tail up (else it stands over it, its tail down).</summary>
        public bool Below { get; }

        /// <summary>The bubble's edge the tail leaves, and the tail's tip: the point the bubble grows out of.</summary>
        public float TailEdge => Below ? Bubble.Top : Bubble.Bottom;

        public float TipY => Below ? Bubble.Top - Tail : Bubble.Bottom + Tail;

        /// <summary>The words' lines (none over a chest's rewards).</summary>
        public Box[] Lines { get; }

        /// <summary>A chest's rewards, at most <see cref="RewardTipLook.Across"/> a row, each with its count over its foot, a "+" between two in a row.</summary>
        public Box[] Icons { get; }

        public Box[] Counts { get; }

        public Box[] Pluses { get; }
    }

    /// <summary>
    /// The tooltip of a reward card in a popup that opens from a progress bar, and of a chest on a mini-game's bar (the owner's word and
    /// recording of 2026-12-25: "a chest must be shown, and on a press a tooltip with the rewards in it; all the cards in the progress must have
    /// the press effect; you can see when the tooltip shows and which texts are there"): a cream bubble in a thick line with a tail on what was
    /// tapped. A card's says what wins it, over the card ("Complete stage 4 / to win this reward!"); a chest's shows what it holds, under the
    /// chest, the rewards in rows of three joined by "+"; either goes to the other side where it has no room. It pops out of its tail once the
    /// finger lifts and shrinks back into it when something else is tapped or the cards are scrolled. The card under the finger is a little
    /// smaller meanwhile (<see cref="HomePromo.PressScale"/>: 0.94, as measured on the recording). Engine-free; sizes in reference units.
    /// </summary>
    public static class RewardTipLook
    {
        /// <summary>The most rewards in a row.</summary>
        public const int Across = 3;

        /// <summary>The room round the content, a line of words, a reward's icon, the room of a "+", between them and between two rows.</summary>
        public const float Pad = 28f, Line = 52f, Icon = 148f, Plus = 42f, Gap = 4f, RowGap = 10f;

        /// <summary>The tail's length, how far the bubble covers the edge of what was tapped, the corner, the line and the shadow's drop.</summary>
        public const float Tail = 32f, Over = 6f, Radius = 30f, Stroke = 7f, Shadow = 8f;

        /// <summary>The letters' height, a share of their line's.</summary>
        public const float Letters = 0.76f;

        /// <summary>
        /// A tooltip of words <paramref name="textWidth"/> wide on <paramref name="lines"/> lines, over <paramref name="anchor"/> inside
        /// <paramref name="room"/>, <paramref name="unit"/> screen pixels a reference unit; with <paramref name="card"/> false the anchor is a chest
        /// on a bar, the bubble under it and clear of it.
        /// </summary>
        public static RewardTipRegions Words(Box anchor, Box room, float unit, float textWidth, int lines, bool card = true)
        {
            float pad = Pad * unit, line = Line * unit;
            float w = textWidth + (2f * pad), h = (lines * line) + (1.4f * pad);
            (Box bubble, float tailX, bool below) = Place(anchor, room, unit, w, h, !card, card);
            var rows = new Box[lines];
            for (int i = 0; i < lines; i++)
            {
                float top = bubble.Top + (0.7f * pad) + (i * line);
                rows[i] = new Box(bubble.Left + pad, top, bubble.Right - pad, top + line);
            }

            return new RewardTipRegions(bubble, tailX, Tail * unit, below, rows, Array.Empty<Box>(), Array.Empty<Box>(), Array.Empty<Box>());
        }

        /// <summary>
        /// A chest's tooltip with its <paramref name="rewards"/> rewards under <paramref name="anchor"/>, the chest's card or the chest itself on a
        /// bar, which the bubble leaves clear.
        /// </summary>
        public static RewardTipRegions Rewards(Box anchor, Box room, float unit, int rewards)
        {
            int n = Math.Max(1, rewards), across = n == 4 ? 2 : Math.Min(Across, n), rows = (n + across - 1) / across;
            float pad = Pad * unit, plus = Plus * unit, gap = Gap * unit, rowGap = RowGap * unit, between = plus + (2f * gap);
            float icon = Math.Min(Icon * unit, (room.Width - (2f * pad) - ((across - 1) * between)) / across);
            float w = (2f * pad) + (across * icon) + ((across - 1) * between), h = (1.5f * pad) + (rows * icon) + ((rows - 1) * rowGap);
            // Under a card it hangs clear of it, so that the card's padlock at its corner stays in sight.
            (Box bubble, float tailX, bool below) = Place(anchor, room, unit, w, h, true, false);
            var icons = new Box[n];
            var counts = new Box[n];
            var pluses = new Box[n - rows];
            for (int i = 0, p = 0; i < n; i++)
            {
                int row = i / across, col = i % across, inRow = Math.Min(across, n - (row * across));
                float x = bubble.CenterX - (((inRow * icon) + ((inRow - 1) * between)) / 2f) + (col * (icon + between));
                float y = bubble.Top + (0.65f * pad) + (row * (icon + rowGap));
                icons[i] = new Box(x, y, x + icon, y + icon);
                counts[i] = new Box(x - (0.12f * icon), y + (0.64f * icon), x + (1.12f * icon), y + (1.02f * icon));
                if (col < inRow - 1)
                {
                    pluses[p++] = Box.FromCenter(x + icon + (between / 2f), y + (icon / 2f), plus, plus);
                }
            }

            return new RewardTipRegions(bubble, tailX, Tail * unit, below, Array.Empty<Box>(), icons, counts, pluses);
        }

        /// <summary>
        /// The bubble's place beside <paramref name="anchor"/>: on the side asked for, on the other where only that has the room, in the middle
        /// over it as far as the room lets it, the tail on its middle. Over a <paramref name="card"/> its tail lies on the card; else the whole
        /// tail stands between the two.
        /// </summary>
        private static (Box Bubble, float TailX, bool Below) Place(Box anchor, Box room, float unit, float w, float h, bool below, bool card)
        {
            float off = card ? -Over * unit : Tail * 0.7f * unit;
            float over = anchor.Top - off - h, under = anchor.Bottom + off;
            bool fitsOver = over >= room.Top, fitsUnder = under + h <= room.Bottom;
            if (below ? !fitsUnder && fitsOver : !fitsOver && fitsUnder)
            {
                below = !below;
            }

            float top = Math.Max(room.Top, Math.Min(room.Bottom - h, below ? under : over));
            float left = Math.Max(room.Left, Math.Min(room.Right - w, anchor.CenterX - (w / 2f)));
            var bubble = new Box(left, top, left + w, top + h);
            float corner = (Radius + Tail) * unit;
            return (bubble, Math.Max(bubble.Left + corner, Math.Min(bubble.Right - corner, anchor.CenterX)), below);
        }

        /// <summary>How long a tapped card's padlock sways (seconds), how many times and how far it turns (degrees).</summary>
        public const float SwaySeconds = 1.2f, Sways = 2.5f, SwayTurn = 16f;

        /// <summary>
        /// The padlock of a tapped card <paramref name="since"/> seconds after the tap, as if reminding of itself: its turn about its shackle, side
        /// to side, starting and dying away softly, and its size, a touch bigger meanwhile (the owner's words of 2026-12-25: "it must jerk", then "smoother and
        /// slower"). <paramref name="from"/> is where an earlier tap's sway had it: it goes on from there, never with a jump.
        /// </summary>
        public static (float Turn, float Scale) Sway(float since, float from = 0f)
        {
            if (since >= SwaySeconds)
            {
                return (0f, 1f);
            }

            float u = Math.Max(0f, since) / SwaySeconds, left = 1f - u, before = Math.Max(0f, 1f - (Math.Max(0f, since) / 0.3f));
            float bump = (float)Math.Sin(Math.PI * u), start = Math.Min(1f, Math.Max(0f, since) / 0.16f);
            start *= start * (3f - (2f * start));
            return ((SwayTurn * start * left * left * (float)Math.Sin(2.0 * Math.PI * Sways * u)) + (from * before * before * (3f - (2f * before))), 1f + (0.05f * bump * bump));
        }

        /// <summary>
        /// What of a card at <paramref name="row"/> takes a finger: what shows of it in <paramref name="view"/>, clear of the open tooltip's
        /// <paramref name="bubble"/>; none where less than <paramref name="least"/> is left of it.
        /// </summary>
        public static Box? Touch(Box row, Box view, Box? bubble, float least)
        {
            float top = Math.Max(row.Top, view.Top), bottom = Math.Min(row.Bottom, view.Bottom);
            if (bubble is Box b && b.Top < bottom && b.Bottom > top && b.Left < row.Right && b.Right > row.Left)
            {
                (top, bottom) = b.Top - top >= bottom - b.Bottom ? (top, b.Top) : (b.Bottom, bottom);
            }

            return bottom - top >= least ? new Box(row.Left, top, row.Right, bottom) : (Box?)null;
        }

        /// <summary><paramref name="touch"/> moved inside <paramref name="room"/> at its own size, no bigger than the room.</summary>
        public static Box Inside(Box touch, Box room)
        {
            float w = Math.Min(touch.Width, room.Width), h = Math.Min(touch.Height, room.Height);
            float left = Math.Max(room.Left, Math.Min(room.Right - w, touch.Left)), top = Math.Max(room.Top, Math.Min(room.Bottom - h, touch.Top));
            return new Box(left, top, left + w, top + h);
        }

        /// <summary>How long the bubble takes to pop out, and to shrink back (seconds).</summary>
        public const float OpenSeconds = 0.22f, CloseSeconds = 0.12f;

        /// <summary>The bubble's size about its tail's tip <paramref name="since"/> seconds after the tap: out of a third, a little too big, then itself.</summary>
        public static float Open(float since)
        {
            if (since >= OpenSeconds)
            {
                return 1f;
            }

            float peak = OpenSeconds * 0.5f, t = Math.Max(0f, since);
            return t < peak ? 0.34f + (0.74f * Ease(t / peak)) : 1.08f - (0.08f * Ease((t - peak) / (OpenSeconds - peak)));
        }

        /// <summary>Its size as it goes, <paramref name="since"/> seconds after it was let go, and how much of it still shows (0: gone).</summary>
        public static (float Scale, float Alpha) Close(float since)
        {
            float u = Math.Max(0f, Math.Min(1f, since / CloseSeconds));
            return (1f - (0.6f * u * u), 1f - (u * u));
        }

        private static float Ease(float u) => 1f - ((1f - u) * (1f - u));
    }
}
