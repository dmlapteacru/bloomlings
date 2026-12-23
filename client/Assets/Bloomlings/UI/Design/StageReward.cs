using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>A won reward's copy at a moment: its middle on the page, how big it is beside its checkpoint's icon, and the soft light behind it; one with no size is not drawn.</summary>
    public readonly struct StageRewardPose
    {
        public StageRewardPose(float x, float y, float size, float light)
        {
            X = x;
            Y = y;
            Size = size;
            Light = light;
        }

        public float X { get; }

        public float Y { get; }

        public float Size { get; }

        /// <summary>How much of the light shows, 0 to 1.</summary>
        public float Light { get; }

        public bool Shows => Size > 0.01f;
    }

    /// <summary>
    /// What a mini-game's stage gave, shown at its progress bar before the passage to the next stage (the owner's word of 2026-12-23, from the
    /// phone: "I have no time to see what the stage gave me and it is already the passage. The stages' reward need not be made much of: it simply comes
    /// out of the progress bar as a copy, hangs there a little, grows slightly, flies away up somewhere, and the passage"). The fill runs to the
    /// stage's checkpoint; a copy of what it shows comes off it and grows a little right there, hangs, several beside each other, and
    /// flies up off the screen as the checkpoint takes its check; the passage begins as it goes. The same in every mini-game and for one to
    /// five rewards of any kind. Everything is a function of the seconds since the stage was done and of the bar's places. Engine-free.
    /// </summary>
    public static class StageReward
    {
        /// <summary>The fill has reached the checkpoint: the first copy comes off it, and each next one so long after the one before.</summary>
        public const float OutAt = 0.42f, OutApart = 0.07f;

        /// <summary>How long a copy takes to come out to its place at its full size.</summary>
        public const float OutFor = 0.38f;

        /// <summary>How long they all hang there to be seen, and how much longer for each beyond the first.</summary>
        public const float HangFor = 0.70f, HangMore = 0.14f;

        /// <summary>How long a copy takes to leave the screen, and how long after it the next one leaves.</summary>
        public const float UpFor = 0.55f, UpApart = 0.07f;

        /// <summary>The passage begins so long after the last copy has set off: it is on its way out then, and nothing stands still in between.</summary>
        private const float ThenPassage = 0.46f;

        /// <summary>The check pops in on the checkpoint so long after the last copy has left it, over so long.</summary>
        private const float CheckAfter = 0.10f, CheckFor = 0.26f;

        /// <summary>How big a lone copy grows beside its checkpoint's icon, how far apart two middles are (in copies), and how near the row may come to the page's edge (shares of the icon).</summary>
        public const float Grown = 1.7f, Apart = 1.22f, Margin = 0.35f;

        /// <summary>How far the copies hang over the bar's middle (shares of the icon): the bar's own icon shows its foot under them.</summary>
        private const float Over = 0.34f;

        /// <summary>The first of <paramref name="count"/> copies sets off up; the others after it, <see cref="UpApart"/> apart.</summary>
        public static float UpAt(int count) => OutAt + (OutApart * (count - 1)) + OutFor + HangFor + (HangMore * (count - 1));

        /// <summary>When the passage begins, in seconds after the stage was done.</summary>
        public static float Seconds(int count) => UpAt(count) + (UpApart * (count - 1)) + ThenPassage;

        /// <summary>When the last copy is out of sight.</summary>
        public static float Gone(int count) => UpAt(count) + (UpApart * (count - 1)) + UpFor;

        /// <summary>How big each of <paramref name="count"/> copies hangs beside the checkpoint's icon of <paramref name="spot"/> px on a page <paramref name="width"/> px wide.</summary>
        public static float Full(int count, float spot, float width) => Math.Min(Grown, (width - (2f * Margin * spot)) / (spot * (1f + (Apart * (count - 1)))));

        /// <summary>
        /// Copy <paramref name="i"/> of <paramref name="count"/>, <paramref name="t"/> seconds after the stage was done: off the checkpoint at
        /// (<paramref name="spotX"/>, <paramref name="spotY"/>), whose icon is <paramref name="spot"/> px, out to its place over the bar, hanging
        /// there with a slow breath, and up off the screen, gathering way. The row keeps inside the page <paramref name="width"/> px wide.
        /// </summary>
        public static StageRewardPose Copy(float t, int i, int count, float spotX, float spotY, float spot, float width)
        {
            float own = t - OutAt - (OutApart * i), up = t - UpAt(count) - (UpApart * i);
            if (own <= 0f || up >= UpFor)
            {
                return default;
            }

            float full = Full(count, spot, width), side = full * spot, half = ((Apart * (count - 1)) + 1f) * side / 2f, edge = Margin * spot;
            float middle = Math.Max(edge + half, Math.Min(width - edge - half, spotX)), x = middle + ((i - ((count - 1) / 2f)) * Apart * side), y = spotY - (Over * spot);
            float k = Clamp(own / OutFor), there = Smooth(k), f = Clamp(up / UpFor);
            // One slow breath while it hangs: it is never quite still, and never shakes. On its way it only gathers speed.
            float hung = Math.Max(0f, own - (OutFor * 0.6f)), breath = (float)Math.Sin(hung * 2.6f) * Math.Min(1f, hung / 0.5f) * (1f - f);
            float rise = f * f * (0.35f + (0.65f * f)), way = y + (side * 0.75f);
            return new StageRewardPose(Mix(spotX, x, there), Mix(spotY, y, there) - (breath * 0.035f * spot) - (rise * way), Mix(1f, full, Grow(k)) * (1f + (0.012f * breath)), Smooth(Clamp(own / (OutFor * 0.8f))) * (1f - Smooth(Clamp(f * 1.4f))));
        }

        /// <summary>How big the check on the checkpoint is: it pops in once the last copy has gone, over its size a little and back.</summary>
        public static float Check(float t, int count)
        {
            float k = Clamp((t - UpAt(count) - (UpApart * (count - 1)) - CheckAfter) / CheckFor), u = k - 1f;
            return k <= 0f ? 0f : Math.Max(0f, 1f + (2.6f * u * u * u) + (1.6f * u * u));
        }

        /// <summary>How big the checkpoint's own count (and its "+2") still is: it goes with the copy that comes off it.</summary>
        public static float Count(float t) => 1f - Smooth(Clamp((t - OutAt) / 0.12f));

        /// <summary>Growing to its size, past it by a twentieth and back.</summary>
        private static float Grow(float k)
        {
            float u = k - 1f;
            return 1f + (2.1f * u * u * u) + (1.1f * u * u);
        }

        private static float Clamp(float v) => v < 0f ? 0f : v > 1f ? 1f : v;

        private static float Mix(float a, float b, float k) => a + ((b - a) * k);

        private static float Smooth(float k) => k * k * (3f - (2f * k));
    }
}
