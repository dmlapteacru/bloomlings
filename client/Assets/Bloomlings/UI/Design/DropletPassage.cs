using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>One stroke of a letter (<see cref="DropletPassageSheet"/>): its points one after another (x and y in ems from the letter's left on the line, the finger's time there, how wide the band laid along it may be to its left and its right), and where it turns a corner.</summary>
    public readonly struct DropletStroke
    {
        /// <summary>The numbers a point has.</summary>
        public const int Stride = 5;

        public DropletStroke(int[] corners, float[] points)
        {
            Corners = corners;
            Points = points;
        }

        /// <summary>The stroke's first point, its corners and its last point.</summary>
        public int[] Corners { get; }

        public float[] Points { get; }

        public int Count => Points.Length / Stride;
    }

    /// <summary>A letter or digit the drop can write: how far it moves the next one on (ems), its picture's cell and where that begins from the letter's left on the line (ems), its strokes.</summary>
    public readonly struct DropletGlyph
    {
        public DropletGlyph(char letter, float advance, Box cell, float atX, float atY, params DropletStroke[] strokes)
        {
            Letter = letter;
            Advance = advance;
            Cell = cell;
            AtX = atX;
            AtY = atY;
            Strokes = strokes;
        }

        public char Letter { get; }

        public float Advance { get; }

        public Box Cell { get; }

        public float AtX { get; }

        public float AtY { get; }

        public DropletStroke[] Strokes { get; }
    }

    /// <summary>
    /// The moments of one passage, in seconds after its milestone was reached. The next drop may fall at most 2.5 s after the first motion, and
    /// later only by the time that more rewards take to be seen: several won hang together in the air for a moment (<see cref="Hang"/>) and land
    /// one after another, and each next one beyond the second is given 0.1 s to be read.
    /// </summary>
    public sealed class DropletPassageTimes
    {
        /// <summary>The reached milestone stands still first; how long the words and the rewards stand still together, and how much longer for each reward beyond the second.</summary>
        public const float Hold = 0.27f, Rest = 0.66f, RestMore = 0.10f;

        /// <summary>The plaque turns over; the breath spreads over the page, a place mists over in; the clear place round the checkpoint closes in.</summary>
        public const float TurnFor = 0.16f, BreathFor = 0.20f, FadeFor = 0.12f, ZoneFor = 0.16f;

        /// <summary>
        /// Several won rewards: the time from one out of the pot to the next, how long all of them hang together in the air, the time from one landing
        /// to the next; and how long one that has landed is seen going into its checkpoint.
        /// </summary>
        public const float FanGap = 0.022f, Hang = 0.27f, Gap = 0.04f, Meet = 0.06f;

        /// <param name="won">How many rewards the milestone gave.</param>
        /// <param name="coming">How many the next one gives.</param>
        /// <param name="writing">What the drop writes.</param>
        public DropletPassageTimes(int won, int coming, DropletPassageWriting writing)
        {
            Won = Math.Max(1, won);
            bool several = Won > 1;
            float quick = several ? 0.92f : 1f;
            Out = Hold + (several ? 0.03f : 0.045f);
            Rise = several ? 0.05f : 0.065f;
            Fly = several ? 0.17f : 0.285f;
            Leave = Out + Rise + (several ? Fly + (FanGap * (Won - 1)) + Hang : 0f);
            Dive = several ? 0.19f : Fly;
            First = Leave + Dive;
            Land = First + (Gap * (Won - 1));
            Turn = Land + 0.06f;
            Zone = Land + 0.27f;
            Breath = Land - (several ? 0.05f : 0f);
            Write = Breath + 0.11f;
            Written = Write + (several ? 0.56f : 0.60f);
            Go = Breath;
            Drop = Written - 0.005f;
            Burst = Written + (several ? 0.09f : 0.10f);
            Come = Burst + 0.135f + Rest + (RestMore * Math.Max(0, coming - 2));
            Over1 = Come + (0.235f * quick);
            Bow2 = Over1 + (0.06f * quick);
            Over2 = Bow2 + (0.20f * quick);
        }

        /// <summary>How many rewards were won.</summary>
        public int Won { get; }

        /// <summary>
        /// The first won reward begins to rise out of the pot, how long it rises behind the pot's lip, how long it flies then: to the bar, or, one of
        /// several, to its place in their fan.
        /// </summary>
        public float Out { get; }

        public float Rise { get; }

        public float Fly { get; }

        /// <summary>
        /// The first of several leaves the fan for the bar (a single one flies on without a halt), how long each takes there, when the first one lands
        /// and the last one: the check comes with that.
        /// </summary>
        public float Leave { get; }

        public float Dive { get; }

        public float First { get; }

        public float Land { get; }

        /// <summary>The plaque begins to turn over; the clear place round the checkpoint and the plaque begins to close.</summary>
        public float Turn { get; }

        public float Zone { get; }

        /// <summary>The breath comes over the glass, once nothing but the last reward's last bit of way is left.</summary>
        public float Breath { get; }

        /// <summary>A drop lets go of the branch, writes (the glass under it has misted over by then), has written.</summary>
        public float Go { get; }

        public float Write { get; }

        public float Written { get; }

        /// <summary>Only then a drop falls from the lowest letter, and opens the clear window: the new number is seen first.</summary>
        public float Drop { get; }

        public float Burst { get; }

        /// <summary>The words and the rewards have been read: the leaf comes in, wiping the upper bow as it comes; it is past the right edge, wipes the lower bow back, is gone.</summary>
        public float Come { get; }

        public float Over1 { get; }

        public float Bow2 { get; }

        public float Over2 { get; }

        /// <summary>The next drop may fall.</summary>
        public float Taps => Over2;

        /// <summary>The whole page lies under the mist from here on, until the leaf wipes it: nothing under it need be drawn; the next milestone comes on then.</summary>
        public float Covered => Zone + ZoneFor + 0.11f;

        /// <summary>Everything of the passage is at rest and drawn by the page again.</summary>
        public float Seconds => Taps + 0.34f;
    }

    /// <summary>
    /// Droplet Drop's passage from one milestone to the next, "the misted glass" (the owner's words of 2026-12-23: "a custom passage for each
    /// mini-game"; of three shown for the drops he took the second), engine-free. The reward won leaps out of the pot the last drop fell into
    /// (several fan out in the air first and hang there together) and lands in its checkpoint, which takes its check; then the greenhouse's glass
    /// mists over, the garden's colours shining through it,
    /// and a drop from the branch writes "Stage 2" on it with a finger's stroke. A drop runs off the g and opens a clear window with the next
    /// reward under "Next reward". Then a big wet leaf wipes the glass in two bows, the words with the first one, the window and the reward
    /// with the second: nothing shrinks or closes by itself (the owner's word of 2026-12-23 on such a covering). The reward's checkpoint
    /// answers with a soft light as the leaf uncovers it, the next milestone's points count up, six new drops swell on the branch, and the
    /// next one may fall 2.5 s after the first motion. No
    /// popup and no button between milestones; any rewards, 1 to 5 of them, and any number of stages.
    /// Everything is a function of the seconds since the milestone was reached and of the page's boxes (<see cref="DropletPassageScene"/>), in
    /// surface pixels, y down; the pictures are <see cref="DropletPassageSheet"/>'s.
    /// </summary>
    public static class DropletPassage
    {
        // ---- Small tools ------------------------------------------------------------------------------------------------

        internal static float Clamp(float v) => v < 0f ? 0f : v > 1f ? 1f : v;

        internal static float Span(float t, float from, float time) => Clamp((t - from) / time);

        internal static float Mix(float a, float b, float k) => a + ((b - a) * k);

        internal static float Out2(float k) => 1f - ((1f - k) * (1f - k));

        internal static float Out3(float k) => 1f - ((1f - k) * (1f - k) * (1f - k));

        internal static float In2(float k) => k * k;

        internal static float Smooth(float k) => k * k * (3f - (2f * k));

        internal static float Sin(float v) => (float)Math.Sin(v);

        internal static float Cos(float v) => (float)Math.Cos(v);

        internal static float Pow(float v, float n) => (float)Math.Pow(Math.Max(0f, v), n);

        internal const float Pi = (float)Math.PI;

        /// <summary>Out past the end by <paramref name="over"/> and back to it.</summary>
        internal static float Back(float k, float over)
        {
            float u = k - 1f;
            return 1f + ((over + 1f) * u * u * u) + (over * u * u);
        }

        /// <summary>A shake that dies away: nothing before its start.</summary>
        internal static float Spring(float t, float size, float decay, float speed) => t > 0f ? size * (float)(Math.Exp(-decay * t) * Math.Sin(speed * t)) : 0f;

        // ---- What the page itself draws -----------------------------------------------------------------------------------

        /// <summary>How big the check on the checkpoint is: popping in as the last reward lands on it.</summary>
        public static float Check(DropletPassageTimes at, float t) => t < at.Land ? 0f : Math.Max(0f, Back(Span(t, at.Land + 0.02f, 0.17f), 2.6f));

        /// <summary>The bar's plaque turning over: its words' height, and whether they are the next stage's already.</summary>
        public static (float Tall, bool Next) Turn(DropletPassageTimes at, float t)
        {
            float v = (t - at.Turn) / DropletPassageTimes.TurnFor;
            return v <= 0f ? (1f, false) : v < 0.42f ? (1f - (In2(v / 0.42f) * 0.98f), false) : (Math.Max(0.02f, Back(Clamp((v - 0.42f) / 0.58f), 1.6f)), true);
        }

        /// <summary>The struck pot's gulp about its foot: down in a few frames, then up as each reward leaves it.</summary>
        public static (float X, float Y) Pot(DropletPassageTimes at, float t)
        {
            if (t <= DropletPassageTimes.Hold || t > at.Land + 0.8f)
            {
                return (1f, 1f);
            }

            float k = 0.16f * Smooth(Span(t, DropletPassageTimes.Hold, 0.055f)) * (1f - Smooth(Span(t, at.Out + (0.4f * at.Rise), 0.07f)));
            for (int i = 0; i < at.Won; i++)
            {
                k -= Spring(t - at.Out - (0.6f * at.Rise) - (DropletPassageTimes.FanGap * i), i == 0 ? 0.15f : 0.02f, 10f, 22f);
            }

            return (1f + (0.75f * k), 1f - k);
        }

        /// <summary>How many won rewards have reached their checkpoint.</summary>
        public static int Landed(DropletPassageTimes at, float t) => t < at.First ? 0 : Math.Min(at.Won, 1 + (int)(((t - at.First) / DropletPassageTimes.Gap) + 1e-4f));

        /// <summary>How big the checkpoint is as the rewards before the last go into it, one bump each (the last one's is the bar's own pop).</summary>
        public static float Bump(DropletPassageTimes at, float t)
        {
            float bump = 0f;
            for (int i = 0; i + 1 < at.Won; i++)
            {
                bump = Math.Max(bump, Sin(Pi * Span(t, at.First + (DropletPassageTimes.Gap * i), 0.07f)));
            }

            return 1f + (0.20f * bump);
        }

        /// <summary>How big the checkpoint's count still is, and the milestone's points beside it, nought left of them: they draw in as the first reward lands on them, never a speck.</summary>
        public static float Count(DropletPassageTimes at, float t)
        {
            float v = Span(t, at.First, 0.075f);
            return v >= 1f ? 0f : 1f - (0.4f * Smooth(v));
        }
    }
}
