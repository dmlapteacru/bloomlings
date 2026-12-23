using System;
using System.Collections.Generic;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>The three colours of a progress bar's volumetric fill: its light top, its middle and its deep bottom.</summary>
    public readonly struct ProgressTint
    {
        public ProgressTint(string name, Rgba top, Rgba fill, Rgba deep)
        {
            Name = name;
            Top = top;
            Fill = fill;
            Deep = deep;
        }

        /// <summary>The tint's name, part of its picture's cache key.</summary>
        public string Name { get; }

        public Rgba Top { get; }

        public Rgba Fill { get; }

        public Rgba Deep { get; }
    }

    /// <summary>
    /// The progress bars' fills (the owner's word of 2026-12-15: "the bar we have is good; make sure it can be of different
    /// colours"): the green of Home's bar (<c>ui.progress.fill*</c>) and six more (<c>ui.progress.&lt;tint&gt;.*</c>), each lit
    /// the same way by <see cref="UiRaster.ProgressFill(int, int, ProgressTint)"/>.
    /// </summary>
    public static class ProgressTints
    {
        public static readonly ProgressTint Green = new ProgressTint("green", C.ProgressFillTop, C.ProgressFill, C.ProgressFillDeep);
        public static readonly ProgressTint Blue = new ProgressTint("blue", C.ProgressBlueTop, C.ProgressBlue, C.ProgressBlueDeep);
        public static readonly ProgressTint Orange = new ProgressTint("orange", C.ProgressOrangeTop, C.ProgressOrange, C.ProgressOrangeDeep);
        public static readonly ProgressTint Pink = new ProgressTint("pink", C.ProgressPinkTop, C.ProgressPink, C.ProgressPinkDeep);
        public static readonly ProgressTint Purple = new ProgressTint("purple", C.ProgressPurpleTop, C.ProgressPurple, C.ProgressPurpleDeep);
        public static readonly ProgressTint Gold = new ProgressTint("gold", C.ProgressGoldTop, C.ProgressGold, C.ProgressGoldDeep);
        public static readonly ProgressTint Red = new ProgressTint("red", C.ProgressRedTop, C.ProgressRed, C.ProgressRedDeep);

        /// <summary>Every tint, green first.</summary>
        public static IReadOnlyList<ProgressTint> All { get; } = new[] { Green, Blue, Orange, Pink, Purple, Gold, Red };

        /// <summary>The tint named <paramref name="name"/>, green when there is none.</summary>
        public static ProgressTint Named(string? name)
        {
            foreach (ProgressTint tint in All)
            {
                if (string.Equals(tint.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    return tint;
                }
            }

            return Green;
        }
    }

    /// <summary>
    /// Where a progress bar shows its count: nowhere, over the bar itself ("3/10"; for a bar without checkpoints, which would
    /// stand over it), or on a plaque over its top ("Stage 4/20").
    /// </summary>
    public enum ProgressLabel
    {
        None,
        OnBar,
        Plaque,
    }

    /// <summary>
    /// The checkpoints along a progress bar (the owner's word of 2026-12-15, after the reference game's "Cannon Fest"): any
    /// number of checkpoints, the last one the final prize, always at the bar's right end, never moving; at most
    /// <see cref="Window"/> others show at a time between the bar's start and the final one, at even steps. The last one
    /// reached keeps the first place with its check (<see cref="KeepReached"/>) and the next ones follow it, so when a
    /// checkpoint in the middle is reached, after its pop the window scrolls left (<see cref="Offset"/>): the reached one
    /// slides to the first place, the one before it slides out past the bar's start and a new one comes in from under the
    /// final prize. Near the end the window holds and the last ones are reached in their places. Places along the bar run from
    /// 0 (its start) to 1 (the final prize). Engine-free; both builds draw it from these numbers.
    /// </summary>
    public sealed class CheckpointTrack
    {
        /// <summary>
        /// The checkpoints shown at a time between the bar's start and the final prize: two since the owner's word of
        /// 2026-12-16 ("on the progress bar everywhere only 2 intermediate goals instead of 3").
        /// </summary>
        public const int DefaultWindow = 2;

        /// <summary>The scroll: how long it takes (eased in and out).</summary>
        public const float ScrollSeconds = 0.7f;

        /// <summary>The pop of a checkpoint as it is reached: how long, and how much it grows at its top.</summary>
        public const float PopSeconds = 0.45f, PopGrowth = 0.28f;

        /// <summary>The wait after the reach before the window scrolls: the pop, then a short hold.</summary>
        public const float AfterPop = PopSeconds + 0.15f;

        /// <summary>A track of <paramref name="count"/> checkpoints (at least one: the final prize alone).</summary>
        /// <param name="window">How many show at a time before the final prize.</param>
        /// <param name="keepReached">
        /// Whether the last one reached keeps the window's first place (the reference's look, the default), or the window
        /// starts at the next one (the reached one scrolls out).
        /// </param>
        public CheckpointTrack(int count, int window = DefaultWindow, bool keepReached = true)
        {
            if (count < 1)
            {
                throw new ArgumentException("A track needs at least its final checkpoint.", nameof(count));
            }

            if (window < 1)
            {
                throw new ArgumentException("A window shows at least one checkpoint.", nameof(window));
            }

            Count = count;
            Window = window;
            KeepReached = keepReached;
        }

        /// <summary>The checkpoints, the final prize last.</summary>
        public int Count { get; }

        public int Window { get; }

        public bool KeepReached { get; }

        /// <summary>The steps: every checkpoint but the final prize.</summary>
        public int Steps => Count - 1;

        /// <summary>The steps shown at a time: <see cref="Window"/>, or all of them when there are fewer.</summary>
        public int Shown => Math.Min(Window, Steps);

        /// <summary>The final prize's index.</summary>
        public int Final => Count - 1;

        /// <summary>Whether checkpoint <paramref name="checkpoint"/> is reached when <paramref name="reached"/> of them are.</summary>
        public static bool IsReached(int checkpoint, int reached) => checkpoint < reached;

        /// <summary>
        /// The window's first checkpoint once <paramref name="reached"/> checkpoints are reached: the last reached one
        /// (<see cref="KeepReached"/>) or the next one, held at the last window, whose last step sits next to the final prize.
        /// </summary>
        public int First(int reached)
        {
            int first = KeepReached ? reached - 1 : reached;
            return Math.Max(0, Math.Min(first, Steps - Shown));
        }

        /// <summary>
        /// The window's place now, <paramref name="since"/> seconds after the <paramref name="reached"/>-th checkpoint was
        /// reached: the window before it until <paramref name="delay"/> (the pop, <see cref="AfterPop"/>), then sliding to the
        /// new one over <see cref="ScrollSeconds"/>, eased in and out (in checkpoints, fractional while it moves).
        /// </summary>
        public float Offset(int reached, float since, float delay = AfterPop)
        {
            int to = First(reached);
            int from = reached > 0 ? First(reached - 1) : to;
            if (from == to)
            {
                return to;
            }

            float t = Math.Max(0f, Math.Min(1f, (since - delay) / ScrollSeconds));
            float eased = t * t * (3f - (2f * t));
            return from + ((to - from) * eased);
        }

        /// <summary>
        /// The place of a checkpoint along the bar with the window at <paramref name="offset"/>: the final prize always at 1;
        /// the steps at even places from the bar's start, the window's first at 1 / (<see cref="Shown"/> + 1) (below 0 or over 1
        /// for those scrolled out or still to come).
        /// </summary>
        public float At(int checkpoint, float offset) =>
            checkpoint >= Steps ? 1f : (checkpoint - offset + 1f) / (Shown + 1f);

        /// <summary>
        /// How much of a checkpoint shows at <paramref name="offset"/> (0–1): the final prize always; a step in full at its
        /// window's places, fading out as it slides past the bar's start and in as it comes from under the final prize.
        /// </summary>
        public float Opacity(int checkpoint, float offset)
        {
            if (checkpoint >= Steps)
            {
                return 1f;
            }

            float steps = Shown + 1f;
            float at = At(checkpoint, offset) * steps;
            return Math.Max(0f, Math.Min(1f, Math.Min(at, steps - at)));
        }

        /// <summary>
        /// The fill's end along the bar (0–1) with the window at <paramref name="offset"/> and <paramref name="progress"/>
        /// checkpoints' worth done (those reached plus the share of the way to the next): on a checkpoint's place once it is
        /// reached, moving along with the window as it scrolls.
        /// </summary>
        public float Fill(float progress, float offset) => Math.Max(0f, Math.Min(1f, (progress - offset) / (Shown + 1f)));

        /// <summary>A reached checkpoint's pop, <paramref name="since"/> seconds after it was reached: its scale, up and back to 1.</summary>
        public static float Pop(float since)
        {
            if (since < 0f || since >= PopSeconds)
            {
                return 1f;
            }

            return 1f + (PopGrowth * (float)Math.Sin(Math.PI * since / PopSeconds));
        }
    }

    /// <summary>The parts of a progress bar on the screen (<see cref="ProgressBarLook.Parts"/>).</summary>
    public readonly struct ProgressBarParts
    {
        public ProgressBarParts(Box bar, Box channel, Box well, Box final, float checkpoint, float start, float end)
        {
            Bar = bar;
            Channel = channel;
            Well = well;
            Final = final;
            Checkpoint = checkpoint;
            Start = start;
            End = end;
        }

        /// <summary>The bar's whole box: the checkpoints' row.</summary>
        public Box Bar { get; }

        /// <summary>The channel in its thick outline (<see cref="UiRaster.ProgressChannel"/>).</summary>
        public Box Channel { get; }

        /// <summary>The fill's well inside the channel (<see cref="UiRaster.ProgressWell"/>).</summary>
        public Box Well { get; }

        /// <summary>The final prize's box at the bar's right end (empty width without one).</summary>
        public Box Final { get; }

        /// <summary>A step checkpoint's size (its icon's side).</summary>
        public float Checkpoint { get; }

        /// <summary>Where the places run on the screen: 0 at the well's start, 1 at the final prize's middle (or the well's end).</summary>
        public float Start { get; }

        public float End { get; }

        /// <summary>A place along the bar (<see cref="CheckpointTrack.At"/>, <see cref="CheckpointTrack.Fill"/>) on the screen.</summary>
        public float X(float place) => Start + (place * (End - Start));
    }

    /// <summary>
    /// The game's progress bar (the owner's word of 2026-12-15: "the bar we have is good"; Home's channel in a thick outline
    /// with a cream rim and the volumetric fill), laid out for any screen: a tint (<see cref="ProgressTints"/>), the count on the
    /// bar or on a plaque over its top (<see cref="ProgressLabel"/>), and checkpoints along it with the final prize at its right
    /// end (<see cref="CheckpointTrack"/>). The playtest draws it with <c>ProgressBars</c>.
    /// </summary>
    public static class ProgressBarLook
    {
        /// <summary>The channel's height, a step checkpoint's size and the check on a reached one, as shares of the bar's height (the final prize fills it).</summary>
        public const float ChannelShare = 0.52f, CheckpointShare = 0.74f, CheckShare = 0.4f;

        /// <summary>The plaque's height as a share of the bar's, how far its bottom tucks under the channel (a share of the channel's height), and its sides' room beside the text (a share of its height).</summary>
        public const float PlaqueShare = 0.56f, PlaqueTuck = 0.12f, PlaquePad = 0.7f;

        /// <summary>
        /// The count's height on the bar, a share of the channel's; on the plaque, a share of the plaque's, and where its middle
        /// sits down the plaque (high enough that a step standing in the bar's middle, rising over the channel, never covers it).
        /// </summary>
        public const float OnBarText = 0.6f, PlaqueText = 0.5f, PlaqueTextAt = 0.4f;

        /// <summary>A step checkpoint's caption tag under it ("15 min", "x2"): its height and width as shares of the checkpoint's size.</summary>
        public const float TagHeight = 0.4f, TagWidth = 1.15f;

        /// <summary>The next checkpoint's breath: how much it grows, and how fast (radians a second).</summary>
        public const float Breath = 0.04f, BreathSpeed = 3.2f;

        /// <summary>A reached checkpoint's opacity under its check (the reference keeps it in full colour).</summary>
        public const float ReachedAlpha = 1f;

        /// <summary>
        /// The parts of the bar <paramref name="bar"/> (the checkpoints' row): with a final prize, it fills the bar's height at
        /// its right end and the channel runs from the bar's start to a little past its middle; without one the channel fills
        /// the bar's width. The places run from the well's start to the final prize's middle (or the well's end).
        /// </summary>
        public static ProgressBarParts Parts(Box bar, bool final = true)
        {
            float h = bar.Height, channelH = h * ChannelShare;
            Box prize = final ? new Box(bar.Right - h, bar.Top, bar.Right, bar.Bottom) : new Box(bar.Right, bar.Top, bar.Right, bar.Bottom);
            float channelRight = final ? prize.CenterX + (h * 0.2f) : bar.Right;
            Box channel = new Box(bar.Left, bar.CenterY - (channelH / 2f), channelRight, bar.CenterY + (channelH / 2f));
            Box well = UiRaster.ProgressWell(channel);
            return new ProgressBarParts(bar, channel, well, prize, h * CheckpointShare, well.Left, final ? prize.CenterX : well.Right);
        }

        /// <summary>
        /// The plaque over the bar's top for a count <paramref name="textWidth"/> wide (at the plaque's letter size): centred on
        /// the bar, its bottom tucked under the channel's top edge, so it rises <see cref="PlaqueRise"/> over the bar's top.
        /// </summary>
        public static Box Plaque(ProgressBarParts parts, float textWidth)
        {
            float h = parts.Bar.Height * PlaqueShare;
            float w = Math.Min(parts.Bar.Width * 0.8f, Math.Max(h * 2.6f, textWidth + (2f * h * PlaquePad)));
            float bottom = parts.Channel.Top + (parts.Channel.Height * PlaqueTuck);
            float cx = parts.Bar.CenterX;
            return new Box(cx - (w / 2f), bottom - h, cx + (w / 2f), bottom);
        }

        /// <summary>How far the plaque rises over the bar's top, a share of the bar's height: room a screen leaves over the bar.</summary>
        public static float PlaqueRise => PlaqueShare - ((1f - ChannelShare) / 2f) - (ChannelShare * PlaqueTuck);

        /// <summary>A step checkpoint's caption tag under its icon <paramref name="icon"/>.</summary>
        public static Box Tag(Box icon)
        {
            float h = icon.Height * TagHeight, w = icon.Width * TagWidth;
            return new Box(icon.CenterX - (w / 2f), icon.Bottom - (h * 0.62f), icon.CenterX + (w / 2f), icon.Bottom + (h * 0.38f));
        }

        /// <summary>
        /// The scale of checkpoint <paramref name="checkpoint"/> now: the one just reached pops (<paramref name="sinceReached"/>
        /// seconds after it was), the next one breathes, the others stand still.
        /// </summary>
        public static float Scale(int checkpoint, int reached, float sinceReached, float now)
        {
            if (checkpoint == reached - 1 && sinceReached >= 0f && sinceReached < CheckpointTrack.PopSeconds)
            {
                return CheckpointTrack.Pop(sinceReached);
            }

            return checkpoint == reached ? 1f + (Breath * (float)Math.Sin(now * BreathSpeed)) : 1f;
        }
    }

    /// <summary>
    /// What a progress bar shows this frame (<see cref="ProgressBarLook"/>): its tint, its count and where, its checkpoints
    /// (none for a plain bar) and how far along they are. The screens fill it; the playtest's <c>ProgressBars.Draw</c> draws it.
    /// </summary>
    public sealed class ProgressBarState
    {
        /// <summary>The fill's colours.</summary>
        public ProgressTint Tint { get; set; } = ProgressTints.Green;

        /// <summary>Where the count shows.</summary>
        public ProgressLabel Label { get; set; } = ProgressLabel.OnBar;

        /// <summary>The count's text ("3/10", "Stage 4/20"); none hides it.</summary>
        public string? Text { get; set; }

        /// <summary>The checkpoints, the final prize at the bar's end; none for a plain bar.</summary>
        public CheckpointTrack? Track { get; set; }

        /// <summary>
        /// How far along: with checkpoints, those reached plus the share of the way to the next (4.5: four reached, half way to
        /// the fifth); without, the share of the bar filled (0–1).
        /// </summary>
        public float Progress { get; set; }

        /// <summary>The checkpoints' window now (<see cref="CheckpointTrack.Offset"/>).</summary>
        public float Offset { get; set; }

        /// <summary>The seconds since the last checkpoint was reached (its pop), negative when none just was.</summary>
        public float SinceReached { get; set; } = -1f;

        /// <summary>
        /// How far (0–1) the fill runs on from where it stands to the channel's own end: while the final prize is off the bar (a chest
        /// opening on the page, <see cref="ChestOpening"/>), so no empty end shows in its place.
        /// </summary>
        public float Past { get; set; }

        /// <summary>How big the check on the last checkpoint reached is, 1 its own size: a screen that pops it in says so here.</summary>
        public float CheckScale { get; set; } = 1f;

        /// <summary>The plaque's words across and down about their middle, 1 as they stand: a screen that turns them over to the next stage says so here.</summary>
        public float TextScaleX { get; set; } = 1f;

        public float TextScaleY { get; set; } = 1f;

        /// <summary>The checkpoints reached (<see cref="Progress"/>'s whole part).</summary>
        public int Reached => (int)Math.Floor(Progress + 1e-4f);
    }
}
