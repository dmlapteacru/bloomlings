using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>A Daily Reward row's parts (<see cref="DailyRewardCard.Row"/>).</summary>
    public readonly struct DailyRowParts
    {
        public DailyRowParts(Box row, Box coin, Box amount, Box icon2, Box amount2, Box button)
        {
            Row = row;
            Coin = coin;
            Amount = amount;
            Icon2 = icon2;
            Amount2 = amount2;
            Button = button;
        }

        public Box Row { get; }

        /// <summary>The first reward's icon at the row's left: the coin, or a booster step's booster.</summary>
        public Box Coin { get; }

        /// <summary>The first reward's amount, left-aligned after its icon ("80", or "×1" for a booster).</summary>
        public Box Amount { get; }

        /// <summary>A second reward's icon (step 5's booster after its coins); empty on a row of one reward.</summary>
        public Box Icon2 { get; }

        /// <summary>A second reward's amount ("×1"), left-aligned after <see cref="Icon2"/>.</summary>
        public Box Amount2 { get; }

        /// <summary>At the row's right: the step's button (see <see cref="DailyRewardCard.ButtonLabelKey"/>), or the check.</summary>
        public Box Button { get; }
    }

    /// <summary>
    /// The Daily Reward card's regions (the owner, 2026-12-13: "rows from top to bottom, as in Squeeze Pop, in our design"):
    /// step 1 on its own row at the top, the other steps in a sunk well under it, linked by a progress track down their left
    /// (<see cref="Stops"/>, one stop a row; <c>Stops[0]</c> is empty), and the reset caption under the well.
    /// </summary>
    public sealed record DailyRewardRegions(Box First, Box Well, Box[] Rows, Box[] Stops, Box Track, Box Caption);

    /// <summary>
    /// The Daily Reward card's layout (spec 005 FR-050 as changed by the owner on 2026-12-13, after the Daily Rewards of the
    /// owner's other game): the steps as rows from top to bottom, each with its coin, its amount and its own button at the
    /// right. The next step's button is the green "Claim" (an ad step's with the clapperboard, FR-051); a later step's is
    /// the cream button, greyed, with the padlock badge, saying "Free" on a free step and the clapperboard with "Claim" on
    /// an ad step; a claimed step shows the check and no label. The track's stops: a claimed step's check, the next step's
    /// green ball with a star, a later step's cream knob.
    /// </summary>
    public static class DailyRewardCard
    {
        public const float TopUnits = 22f, FirstRowUnits = 136f, WellGapUnits = 24f, WellPadUnits = 18f;
        public const float RowUnits = 124f, RowGapUnits = 16f, TrackUnits = 92f, StopUnits = 58f;
        public const float CaptionGapUnits = 18f, CaptionUnits = 62f, BottomUnits = 10f;
        public const float RiseSeconds = .9f;

        /// <summary>The card's content height in reference units for <paramref name="steps"/> steps.</summary>
        public static float ContentUnits(int steps) =>
            TopUnits + FirstRowUnits + WellGapUnits + WellUnits(steps) + CaptionGapUnits + CaptionUnits + BottomUnits;

        private static float WellUnits(int steps)
        {
            int rows = Math.Max(1, steps - 1);
            return (2f * WellPadUnits) + (rows * RowUnits) + ((rows - 1) * RowGapUnits);
        }

        public static DailyRewardRegions Layout(Box body, float unit, int steps)
        {
            float side = 8f * unit;
            float top = body.Top + (TopUnits * unit);
            var first = new Box(body.Left + side, top, body.Right - side, top + (FirstRowUnits * unit));
            float wellTop = first.Bottom + (WellGapUnits * unit);
            var well = new Box(body.Left, wellTop, body.Right, wellTop + (WellUnits(steps) * unit));
            var rows = new Box[steps];
            var stops = new Box[steps];
            rows[0] = first;
            float trackX = well.Left + (TrackUnits * unit / 2f) + (4f * unit);
            float stop = StopUnits * unit;
            for (int i = 1; i < steps; i++)
            {
                float rowTop = well.Top + (WellPadUnits * unit) + ((i - 1) * (RowUnits + RowGapUnits) * unit);
                rows[i] = new Box(well.Left + (TrackUnits * unit), rowTop, well.Right - (WellPadUnits * unit), rowTop + (RowUnits * unit));
                stops[i] = Box.FromCenter(trackX, rows[i].CenterY, stop, stop);
            }

            float trackWidth = 14f * unit;
            Box track = steps > 2
                ? new Box(trackX - (trackWidth / 2f), stops[1].CenterY, trackX + (trackWidth / 2f), stops[steps - 1].CenterY)
                : Box.FromCenter(trackX, well.CenterY, 0f, 0f);
            float captionTop = well.Bottom + (CaptionGapUnits * unit);
            var caption = new Box(body.Left, captionTop, body.Right, captionTop + (CaptionUnits * unit));
            return new DailyRewardRegions(first, well, rows, stops, track, caption);
        }

        /// <summary>
        /// A row's parts: its reward's icon and amount from its left, the button at its right; with <paramref name="two"/>
        /// rewards (step 5: coins and a booster) the first amount takes 0.9 of the row's height and the second reward follows.
        /// </summary>
        public static DailyRowParts Row(Box row, bool two = false)
        {
            float h = row.Height;
            Box button = new Box(row.Right - (h * 0.12f) - (h * 1.78f), row.CenterY - (h * 0.35f), row.Right - (h * 0.12f), row.CenterY + (h * 0.35f));
            float iconSize = h * (two ? 0.6f : 0.66f);
            Box Icon(float left) => new Box(left, row.CenterY - (iconSize / 2f), left + iconSize, row.CenterY + (iconSize / 2f));
            Box Text(float left, float right) => new Box(left, row.CenterY - (h * 0.26f), right, row.CenterY + (h * 0.26f));
            Box coin = Icon(row.Left + (h * 0.18f));
            float end = button.Left - (h * 0.1f);
            if (!two)
            {
                Box none = new Box(end, row.CenterY, end, row.CenterY);
                return new DailyRowParts(row, coin, Text(coin.Right + (h * 0.1f), end), none, none, button);
            }

            Box amount = Text(coin.Right + (h * 0.08f), coin.Right + (h * 0.86f));
            Box icon2 = Icon(amount.Right + (h * 0.06f));
            return new DailyRowParts(row, coin, amount, icon2, Text(icon2.Right + (h * 0.06f), end), button);
        }

        /// <summary>
        /// The string of a step's button (the owner, 2026-12-13): <c>daily_reward.claim</c> on the next step and on a later
        /// ad step (which wears the clapperboard), <c>common.free</c> on a later free step (greyed: it says what the step will
        /// be); a claimed step has no button.
        /// </summary>
        public static string ButtonLabelKey(bool ad, bool next) => next || ad ? "daily_reward.claim" : "common.free";

        /// <summary>
        /// The track's green part: from the first stop down to the next step's stop (or the last one), or null while step 2
        /// is not reached. <paramref name="claimed"/> is the steps claimed today.
        /// </summary>
        public static Box? TrackFill(DailyRewardRegions d, int claimed)
        {
            int last = Math.Min(claimed, d.Stops.Length - 1);
            if (last < 2)
            {
                return null;
            }

            return new Box(d.Track.Left, d.Track.Top, d.Track.Right, d.Stops[last].CenterY);
        }

        /// <summary>The padlock badge over a later step's button's top-right corner: half its height.</summary>
        public static Box LockBox(Box button)
        {
            float s = button.Height * 0.56f;
            return Box.FromCenter(button.Right - (s * 0.2f), button.Top + (s * 0.12f), s, s);
        }

        /// <summary>A claimed step's check in the middle of its row's button box: 0.86 of its height.</summary>
        public static Box Badge(Box button)
        {
            float s = button.Height * 0.86f;
            return Box.FromCenter(button.CenterX, button.CenterY, s, s);
        }

        /// <summary>
        /// The "!" badge over the top-right corner of Home's Daily scene's plate (<see cref="HomePromo.PlateBox"/>): a disc
        /// 0.3 of the plate's shorter side, its center 0.3 of the disc inside the corner.
        /// </summary>
        public static Box BadgeDisc(Box plate)
        {
            float s = Math.Min(plate.Width, plate.Height) * 0.3f;
            return Box.FromCenter(plate.Right - (s * 0.3f), plate.Top + (s * 0.3f), s, s);
        }

        /// <summary>The "!" badge's scale at <paramref name="seconds"/>: a soft pulse of 8% every 1.6 s.</summary>
        public static float BadgePulse(float seconds)
        {
            float t = (seconds % 1.6f) / 1.6f;
            return 1f + (0.08f * (0.5f - (0.5f * (float)Math.Cos(t * 2.0 * Math.PI))));
        }

        /// <summary>The "+N" rising from a claimed row at <paramref name="since"/> seconds: its rise in rows and its alpha, or null when gone.</summary>
        public static (float Rise, float Alpha)? Rise(float since)
        {
            if (since < 0f || since >= RiseSeconds)
            {
                return null;
            }

            float t = since / RiseSeconds;
            return (0.55f * (1f - ((1f - t) * (1f - t))), t < 0.6f ? 1f : 1f - ((t - 0.6f) / 0.4f));
        }

        /// <summary>A claimed step's check popping in at <paramref name="since"/> seconds after the claim (its scale).</summary>
        public static float CheckPop(float since)
        {
            if (since < 0f || since >= 0.35f)
            {
                return 1f;
            }

            float t = since / 0.35f;
            return t < 0.6f ? 1.18f * (t / 0.6f) : 1.18f - (0.18f * ((t - 0.6f) / 0.4f));
        }

        /// <summary>
        /// A duration's string and its numbers: <c>common.hours_minutes</c> with the hours and minutes from an hour on, else
        /// <c>common.minutes</c> with the minutes.
        /// </summary>
        public static (string Key, object[] Args) Duration(int minutes) =>
            minutes >= 60 ? ("common.hours_minutes", new object[] { minutes / 60, minutes % 60 }) : ("common.minutes", new object[] { Math.Max(1, minutes) });

        /// <summary>The caption's string under the well: <c>daily_reward.next_in</c> while a step waits, else <c>daily_reward.all_claimed</c>.</summary>
        public static string CaptionKey(bool stepsLeft) => stepsLeft ? "daily_reward.next_in" : "daily_reward.all_claimed";
    }
}
