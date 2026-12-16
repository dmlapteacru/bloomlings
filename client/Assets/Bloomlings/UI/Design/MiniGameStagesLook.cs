using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>A stage's state in the stages popup: done, the one being played, or still ahead.</summary>
    public enum StageRowState
    {
        Done,
        Current,
        Later,
    }

    /// <summary>
    /// The stages popup's regions in screen pixels (<see cref="MiniGameStagesLook.Layout"/>): the time left on its pill at the
    /// top, the well, the track down the well's left, and a row and a node a stage, stage 0 at the bottom and the final prize at
    /// the top.
    /// </summary>
    public sealed record MiniGameStagesRegions(Box Timer, Box Well, Box Track, Box[] Rows, Box[] Nodes);

    /// <summary>A stage row's parts: the reward's icon, its amount, the stage's goal under it (where the game has one) and the badge at the right.</summary>
    public readonly struct StageRowParts
    {
        public StageRowParts(Box row, Box icon, Box amount, Box goal, Box badge)
        {
            Row = row;
            Icon = icon;
            Amount = amount;
            Goal = goal;
            Badge = badge;
        }

        public Box Row { get; }

        public Box Icon { get; }

        public Box Amount { get; }

        public Box Goal { get; }

        public Box Badge { get; }
    }

    /// <summary>
    /// The mini-games' stages popup (the owner's word of 2026-12-16: "a popup that opens when you tap the progress bar, say in
    /// the mini-games, showing all the achievements and stages of that mini-game", after the reference game's event card,
    /// "adapted to our design"), engine-free: the popups' card with the game's title on its sign, the time left on the dark
    /// pill under it, and a well holding the stages from the first at the bottom to the final prize at the top, as a road up
    /// to the chest. Down the well's left runs the Daily Reward's track (<see cref="DailyRewardCard"/>): a sunk groove, green
    /// from the first stage up to the one being played, and a node a stage with its number (a done stage's green ball, the
    /// current one's bigger green ball breathing in a warm glow, a later one's cream knob). Each stage's row is a raised cream
    /// slab with its reward's icon and amount (and the stage's goal where the game has one, such as Droplet Drop's points): a
    /// done stage's faded with the check at its right, the current one's in the own row's green, a later one's with the
    /// padlock; the final prize's row a little taller for the chest. On opening the green fills up the groove to the current
    /// stage (<see cref="FillSeconds"/>, quick then settling, as the bars' fill, <see cref="ProgressMotion"/>), each done node
    /// popping as it passes (<see cref="PassedAt"/>, <see cref="NodePop"/>).
    /// </summary>
    public static class MiniGameStagesLook
    {
        /// <summary>The time left: its pill's top gap, height and width, and the gap under it (reference units).</summary>
        public const float TimerTopUnits = 4f, TimerUnits = 62f, TimerWidthUnits = 280f, TimerGapUnits = 20f;

        /// <summary>The well: its padding, a stage row's height, the final prize's row's, and the gap between rows (reference units).</summary>
        public const float WellPadUnits = 18f, RowUnits = 128f, LastRowUnits = 164f, RowGapUnits = 14f;

        /// <summary>The track's column at the well's left, its groove's width, and a node's size (reference units).</summary>
        public const float TrackUnits = 108f, GrooveUnits = 14f, NodeUnits = 66f;

        /// <summary>The current stage's node is this much bigger than the others.</summary>
        public const float CurrentNodeScale = 1.2f;

        /// <summary>The space under the well (reference units).</summary>
        public const float BottomUnits = 12f;

        /// <summary>The fill up the groove on opening: its wait and how long it takes.</summary>
        public const float FillDelay = 0.2f, FillSeconds = 0.7f;

        /// <summary>A done node's pop as the fill passes it: how long, and how much it grows at its top.</summary>
        public const float NodePopSeconds = 0.35f, NodePopGrowth = 0.22f;

        /// <summary>The current node's breath: its period and how much it grows.</summary>
        public const float BreathSeconds = 1.6f, BreathGrowth = 0.07f;

        /// <summary>A done stage's reward is drawn at this opacity.</summary>
        public const float DoneAlpha = 0.6f;

        /// <summary>The card's content height in reference units for <paramref name="count"/> stages.</summary>
        public static float ContentUnits(int count) => TimerTopUnits + TimerUnits + TimerGapUnits + WellUnits(count) + BottomUnits;

        private static float WellUnits(int count)
        {
            int n = Math.Max(1, count);
            return (2f * WellPadUnits) + ((n - 1) * (RowUnits + RowGapUnits)) + LastRowUnits;
        }

        /// <summary>
        /// The popup's regions in the card's <paramref name="body"/> for <paramref name="count"/> stages (at least one): the
        /// timer's pill centred at the top, the well across the body under it, the rows at the track's right from stage 0 at
        /// the well's bottom up to the final prize at its top, each node on the track at its row's middle, and the groove from
        /// the first node up to the last.
        /// </summary>
        public static MiniGameStagesRegions Layout(Box body, float unit, int count)
        {
            int n = Math.Max(1, count);
            float timerTop = body.Top + (TimerTopUnits * unit);
            Box timer = Box.FromCenter(body.CenterX, timerTop + (TimerUnits * unit / 2f), TimerWidthUnits * unit, TimerUnits * unit);
            float wellTop = timer.Bottom + (TimerGapUnits * unit);
            var well = new Box(body.Left, wellTop, body.Right, wellTop + (WellUnits(n) * unit));
            float trackX = well.Left + (TrackUnits * unit / 2f) + (4f * unit);
            float node = NodeUnits * unit;
            var rows = new Box[n];
            var nodes = new Box[n];
            float bottom = well.Bottom - (WellPadUnits * unit);
            for (int i = 0; i < n; i++)
            {
                float h = (i == n - 1 ? LastRowUnits : RowUnits) * unit;
                rows[i] = new Box(well.Left + (TrackUnits * unit), bottom - h, well.Right - (WellPadUnits * unit), bottom);
                nodes[i] = Box.FromCenter(trackX, rows[i].CenterY, node, node);
                bottom = rows[i].Top - (RowGapUnits * unit);
            }

            float groove = GrooveUnits * unit;
            Box track = n > 1
                ? new Box(trackX - (groove / 2f), nodes[n - 1].CenterY, trackX + (groove / 2f), nodes[0].CenterY)
                : Box.FromCenter(trackX, nodes[0].CenterY, 0f, 0f);
            return new MiniGameStagesRegions(timer, well, track, rows, nodes);
        }

        /// <summary>Stage <paramref name="stage"/>'s state with <paramref name="reached"/> stages done.</summary>
        public static StageRowState State(int stage, int reached) =>
            stage < reached ? StageRowState.Done : stage == reached ? StageRowState.Current : StageRowState.Later;

        /// <summary>
        /// The node the green climbs to with <paramref name="reached"/> stages done: the current stage's, or the last one's when
        /// all are done.
        /// </summary>
        public static int FillTo(int reached, int count) => Math.Max(0, Math.Min(reached, count - 1));

        /// <summary>How much of the way up to its node the green has climbed <paramref name="since"/> seconds after opening: 0 until <see cref="FillDelay"/>, then quick and settling (an ease out).</summary>
        public static float FillShare(float since)
        {
            float t = (since - FillDelay) / FillSeconds;
            if (t <= 0f)
            {
                return 0f;
            }

            if (t >= 1f)
            {
                return 1f;
            }

            float k = 1f - t;
            return 1f - (k * k * k);
        }

        /// <summary>
        /// The groove's green <paramref name="since"/> seconds after opening, from the first node up toward
        /// <see cref="FillTo"/>'s (null while nothing is reached, or before it starts).
        /// </summary>
        public static Box? Fill(MiniGameStagesRegions r, int reached, float since)
        {
            int to = FillTo(reached, r.Nodes.Length);
            float share = FillShare(since);
            if (to <= 0 || share <= 0f || r.Track.Height <= 0f)
            {
                return null;
            }

            float from = r.Nodes[0].CenterY;
            float top = from + ((r.Nodes[to].CenterY - from) * share);
            return new Box(r.Track.Left, top, r.Track.Right, from);
        }

        /// <summary>
        /// When the climbing green passes node <paramref name="node"/> (seconds after opening) with <paramref name="reached"/>
        /// stages done: the first node at once, a later one when the ease-out has covered its share of the way.
        /// </summary>
        public static float PassedAt(int node, int reached, int count)
        {
            int to = FillTo(reached, count);
            if (node <= 0 || to <= 0)
            {
                return 0f;
            }

            float share = Math.Min(1f, node / (float)to);
            return FillDelay + (FillSeconds * (1f - (float)Math.Pow(1f - share, 1.0 / 3.0)));
        }

        /// <summary>A done node's scale <paramref name="since"/> seconds after the green passed it: up and back to 1 (1 before and after).</summary>
        public static float NodePop(float since)
        {
            if (since < 0f || since >= NodePopSeconds)
            {
                return 1f;
            }

            float t = since / NodePopSeconds;
            return 1f + (NodePopGrowth * (float)Math.Sin(Math.PI * t));
        }

        /// <summary>The current node's breathing scale at <paramref name="seconds"/>.</summary>
        public static float Breath(float seconds)
        {
            float t = (seconds % BreathSeconds) / BreathSeconds;
            return 1f + (BreathGrowth * (0.5f - (0.5f * (float)Math.Cos(t * 2.0 * Math.PI))));
        }

        /// <summary>
        /// A row's parts: the reward's icon from its left (0.66 of its height, 0.8 on the final prize's taller row), its
        /// amount after it, the badge (the check or the padlock) at its right; with a <paramref name="goal"/> the amount
        /// moves up and the goal takes a smaller line under it (an empty goal box without).
        /// </summary>
        public static StageRowParts Row(Box row, bool last, bool goal = false)
        {
            float h = row.Height;

            // The badge and the letters keep a stage row's size on the final prize's taller row.
            float b = last ? h * RowUnits / LastRowUnits : h;
            float icon = h * (last ? 0.8f : 0.66f);
            var iconBox = new Box(row.Left + (b * 0.16f), row.CenterY - (icon / 2f), row.Left + (b * 0.16f) + icon, row.CenterY + (icon / 2f));
            float badge = b * 0.56f;
            Box badgeBox = Box.FromCenter(row.Right - (b * 0.14f) - (badge / 2f), row.CenterY, badge, badge);
            float text = b * 0.26f;
            float left = iconBox.Right + (b * 0.1f), right = badgeBox.Left - (b * 0.12f);
            if (!goal)
            {
                var alone = new Box(left, row.CenterY - text, right, row.CenterY + text);
                return new StageRowParts(row, iconBox, alone, new Box(left, row.CenterY, left, row.CenterY), badgeBox);
            }

            float up = b * 0.15f, small = b * 0.17f;
            var amount = new Box(left, row.CenterY - up - text, right, row.CenterY - up + text);
            var line = new Box(left, amount.Bottom - (b * 0.02f), right, amount.Bottom - (b * 0.02f) + (2f * small));
            return new StageRowParts(row, iconBox, amount, line, badgeBox);
        }
    }
}
