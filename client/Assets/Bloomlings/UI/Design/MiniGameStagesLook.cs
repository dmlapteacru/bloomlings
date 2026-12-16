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
    /// top, the well, the view the stages scroll in (the well less its rim), the track down the well's left, a card and a node
    /// a stage (stage 0 at the bottom and the final prize at the top, moved by the scroll), and how far the stages scroll.
    /// </summary>
    public sealed record MiniGameStagesRegions(Box Timer, Box Well, Box View, Box Track, Box[] Rows, Box[] Nodes, float MaxScroll);

    /// <summary>
    /// A stage card's parts: the reward's big icon in its middle with the light behind it, its amount under the icon, the
    /// padlock on its bottom right corner and the check in its middle once claimed.
    /// </summary>
    public readonly struct StageRowParts
    {
        public StageRowParts(Box row, Box light, Box icon, Box amount, Box badge, Box check)
        {
            Row = row;
            Check = check;
            Light = light;
            Icon = icon;
            Amount = amount;
            Badge = badge;
        }

        public Box Row { get; }

        public Box Light { get; }

        public Box Icon { get; }

        public Box Amount { get; }

        public Box Badge { get; }

        /// <summary>A claimed stage's check, in the card's middle instead of the reward.</summary>
        public Box Check { get; }
    }

    /// <summary>
    /// The mini-games' stages popup (the owner's word of 2026-12-16: "a popup that opens when you tap the progress bar, say in
    /// the mini-games, showing all the achievements and stages of that mini-game", after the reference game's event card,
    /// "adapted to our design"), engine-free: the popups' card with the game's title on its sign, the time left on the dark
    /// pill under it, and a well holding the stages from the first at the bottom to the final prize at the top, as a road up
    /// to the chest, each stage a big card with its reward big in its middle (the owner's word of that day: "not narrow
    /// reward cards; as in the reference, big cards and the reward big in the middle"). Down the well's left runs the Daily Reward's track (<see cref="DailyRewardCard"/>): a sunk groove, green
    /// from the first stage up to the one being played, and a node a stage with its number (a done stage's green ball, the
    /// current one's bigger green ball breathing in a warm glow, a later one's cream knob). The stages scroll in the well, about
    /// <see cref="VisibleCards"/> cards at a time (the owner's next word: "they must scroll; about 4 must fit on one full
    /// screen"; the popup <see cref="ScreenShare"/> of the screen's height), and on opening the view follows the green up to the current stage
    /// (<see cref="Focus"/>) until the player drags it. Each stage's card is the Store's
    /// card, its gold border round a warm cream face, the current stage's in the green border (the owner's words: "other
    /// cards, with an outline, not right against the edges: gaps from the edge and from the progress dots", then "smaller
    /// boxes, the boxes of the Store's cards"), clear of the track and of the well's sides (<see cref="CardGapUnits"/>,
    /// <see cref="CardSideUnits"/>), with no goal on it (the owner: "do not show the points in this popup"): a claimed stage's card shows the check instead of its reward ("the ones already taken: a check instead of the
    /// reward"), the current one's its reward big in the middle on a soft light and its amount under it, a later
    /// one's its reward and the album's gold padlock on its bottom right corner ("the padlock we have as an asset, from the
    /// new album; put it on the card's bottom right corner").  On opening the green fills up the groove to the current
    /// stage (<see cref="FillSeconds"/>, quick then settling, as the bars' fill, <see cref="ProgressMotion"/>), each done node
    /// popping as it passes (<see cref="PassedAt"/>, <see cref="NodePop"/>).
    /// </summary>
    public static class MiniGameStagesLook
    {
        /// <summary>The time left: its pill's top gap, height and width, and the gap under it (reference units).</summary>
        public const float TimerTopUnits = 4f, TimerUnits = 62f, TimerWidthUnits = 280f, TimerGapUnits = 20f;

        /// <summary>The well: its padding at the list's ends, its rim the view keeps clear of, and the gap between cards (reference units).</summary>
        public const float WellPadUnits = 24f, WellRimUnits = 6f, RowGapUnits = 22f;

        /// <summary>How many cards the well shows at a time: a little over four, the fifth peeking to say the list scrolls.</summary>
        public const float VisibleCards = 4.3f;

        /// <summary>The popup's height as a share of the screen's (the owner's word of 2026-12-16: "the popup itself at 75 % of the screen").</summary>
        public const float ScreenShare = 0.75f;

        /// <summary>A card's gap from the track's nodes at its left and from the well's side at its right (reference units).</summary>
        public const float CardGapUnits = 26f, CardSideUnits = 36f;

        /// <summary>The track's column at the well's left, its groove's width, and a node's size (reference units).</summary>
        public const float TrackUnits = 112f, GrooveUnits = 16f, NodeUnits = 72f;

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

        /// <summary>A claimed stage's check, in its card's middle instead of the reward, as a share of the card's height.</summary>
        public const float DoneCheckShare = 0.5f;

        /// <summary>
        /// The card's content height in reference units that makes the popup <see cref="ScreenShare"/> of a
        /// <paramref name="width"/> × <paramref name="height"/> screen's height (the card's own cap still holds).
        /// </summary>
        public static float ContentUnits(float width, float height, Insets insets)
        {
            float unit = DesignTokens.ScaleFor(width, height);
            float empty = ScreenLayout.Card(width, height, insets, 0f).Card.Height;
            return Math.Max(0f, ((ScreenShare * height) - empty) / unit);
        }

        /// <summary>
        /// The popup's regions in the card's <paramref name="body"/> for <paramref name="count"/> stages (at least one),
        /// scrolled up by <paramref name="scroll"/> pixels (clamped to 0 … <see cref="MiniGameStagesRegions.MaxScroll"/>; 0 shows
        /// the first stage at the well's bottom): the timer's pill centred at the top, the well filling the body under it, the
        /// cards a size that shows <see cref="VisibleCards"/> of them, at the track's right from stage 0 up to the final prize,
        /// each node on the track at its card's middle, and the groove from the first node up to the last.
        /// </summary>
        public static MiniGameStagesRegions Layout(Box body, float unit, int count, float scroll = 0f)
        {
            int n = Math.Max(1, count);
            float timerTop = body.Top + (TimerTopUnits * unit);
            Box timer = Box.FromCenter(body.CenterX, timerTop + (TimerUnits * unit / 2f), TimerWidthUnits * unit, TimerUnits * unit);
            float wellTop = timer.Bottom + (TimerGapUnits * unit);
            var well = new Box(body.Left, wellTop, body.Right, Math.Max(wellTop + unit, body.Bottom - (BottomUnits * unit)));
            float rim = WellRimUnits * unit;
            var view = new Box(well.Left, well.Top + rim, well.Right, well.Bottom - rim);
            float pad = WellPadUnits * unit, gap = RowGapUnits * unit;
            float h = Math.Max(unit, ((well.Height - (2f * pad) + gap) / VisibleCards) - gap);
            float content = (2f * pad) + (n * h) + ((n - 1) * gap);
            float max = Math.Max(0f, content - well.Height);
            float shift = Math.Max(0f, Math.Min(max, scroll));
            float trackX = well.Left + (TrackUnits * unit / 2f) + (4f * unit);
            float node = NodeUnits * unit;
            var rows = new Box[n];
            var nodes = new Box[n];
            float bottom = well.Bottom - pad + shift;
            for (int i = 0; i < n; i++)
            {
                rows[i] = new Box(well.Left + ((TrackUnits + CardGapUnits) * unit), bottom - h, well.Right - (CardSideUnits * unit), bottom);
                nodes[i] = Box.FromCenter(trackX, rows[i].CenterY, node, node);
                bottom = rows[i].Top - gap;
            }

            float groove = GrooveUnits * unit;
            Box track = n > 1
                ? new Box(trackX - (groove / 2f), nodes[n - 1].CenterY, trackX + (groove / 2f), nodes[0].CenterY)
                : Box.FromCenter(trackX, nodes[0].CenterY, 0f, 0f);
            return new MiniGameStagesRegions(timer, well, view, track, rows, nodes, max);
        }

        /// <summary>
        /// The scroll that brings stage <paramref name="stage"/>'s card to the view's middle (as near as the list's ends allow),
        /// from regions laid out unscrolled.
        /// </summary>
        public static float Focus(MiniGameStagesRegions unscrolled, int stage)
        {
            int i = Math.Max(0, Math.Min(unscrolled.Rows.Length - 1, stage));
            return Math.Max(0f, Math.Min(unscrolled.MaxScroll, unscrolled.View.CenterY - unscrolled.Rows[i].CenterY));
        }

        /// <summary>
        /// The view's scroll <paramref name="since"/> seconds after opening while the player has not dragged it: following the
        /// green from the bottom up to <see cref="Focus"/> on the current stage.
        /// </summary>
        public static float Following(MiniGameStagesRegions unscrolled, int reached, float since) =>
            Focus(unscrolled, FillTo(reached, unscrolled.Rows.Length)) * FillShare(since);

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
        /// A stage card's parts: the reward's icon big in the middle (0.52 of the card's height, at most a third of its width,
        /// a little above its middle) on a soft light round it, its amount under the icon, the check in the middle instead of
        /// them once claimed (<see cref="DoneCheckShare"/>), the padlock (<see cref="PadlockShare"/> of the height) on the
        /// card's bottom right corner, a little out over it.
        /// </summary>
        public static StageRowParts Row(Box row)
        {
            float h = row.Height;
            float icon = Math.Min(h * 0.52f, row.Width * 0.34f);
            float iconY = row.Top + (h * 0.09f) + (icon / 2f);
            Box iconBox = Box.FromCenter(row.CenterX, iconY, icon, icon);
            float light = icon * 1.5f;
            Box lightBox = Box.FromCenter(row.CenterX, iconY, light, light);
            float text = h * 0.13f;
            float amountY = row.Bottom - (h * 0.08f) - text;
            var amount = new Box(row.CenterX - (row.Width * 0.28f), amountY - text, row.CenterX + (row.Width * 0.28f), amountY + text);
            float badge = h * PadlockShare;
            Box badgeBox = Box.FromCenter(row.Right - (badge * 0.32f), row.Bottom - (badge * 0.32f), badge, badge);
            float check = h * DoneCheckShare;
            Box checkBox = Box.FromCenter(row.CenterX, row.CenterY, check, check);
            return new StageRowParts(row, lightBox, iconBox, amount, badgeBox, checkBox);
        }

        /// <summary>The padlock's size as a share of its card's height.</summary>
        public const float PadlockShare = 0.36f;
    }
}
