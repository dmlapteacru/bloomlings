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
    /// The moments of one passage, in seconds of its own clock (<see cref="Pace"/> says how fast it runs). Several next rewards take longer to be
    /// read: each one beyond the second is given 0.1 s.
    /// </summary>
    public sealed class DropletPassageTimes
    {
        /// <summary>How long the words and the rewards stand still together, and how much longer for each reward beyond the second.</summary>
        public const float Rest = 0.66f, RestMore = 0.10f;

        /// <summary>The plaque turns over; the breath spreads over the page, a place mists over in; the clear place round the checkpoint closes in.</summary>
        public const float TurnFor = 0.16f, BreathFor = 0.20f, FadeFor = 0.12f, ZoneFor = 0.16f;

        /// <summary>The drop that writes swells on its branch for so long before it lets go.</summary>
        public const float PenSwellFor = 0.12f;

        /// <param name="coming">How many rewards the next milestone gives.</param>
        /// <param name="writing">What the drop writes.</param>
        public DropletPassageTimes(int coming, DropletPassageWriting writing)
        {
            Turn = 0.02f;
            Breath = PenSwellFor;
            Zone = Breath + 0.27f;
            Go = Breath;
            Write = Breath + 0.11f;
            Written = Write + 0.60f;
            Drop = Written - 0.005f;
            Burst = Written + 0.10f;
            Come = Burst + 0.135f + Rest + (RestMore * Math.Max(0, coming - 2));
            Over1 = Come + 0.235f;
            Bow2 = Over1 + 0.06f;
            Over2 = Bow2 + 0.20f;
            Pace = new PassagePace((0f, 1.4f), (Written, 1.4f), (Burst + 0.2f, 1f), (Come - 0.12f, 1f), (Come + 0.04f, 2.3f), (Over2, 2.3f), (Seconds, 1.4f));
        }

        /// <summary>
        /// How fast the passage plays (the owner's word of 2026-12-23, from the phone: smoother and slower, or it ripples): the leaf's two bows, which
        /// wipe the whole screen, are slowed the most, the reading not at all.
        /// </summary>
        public PassagePace Pace { get; }

        /// <summary>The plaque begins to turn over; the clear place round the checkpoint and the plaque begins to close.</summary>
        public float Turn { get; }

        public float Zone { get; }

        /// <summary>The breath comes over the glass.</summary>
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
    /// mini-game"; of three shown for the drops he took the second), engine-free. The bar shows what the milestone gave
    /// (<see cref="StageReward"/>); then the greenhouse's glass
    /// mists over, the garden's colours shining through it,
    /// and a drop from the branch writes "Stage 2" on it with a finger's stroke. A drop runs off the g and opens a clear window with the next
    /// reward under "Next reward". Then a big wet leaf wipes the glass in two bows, the words with the first one, the window and the reward
    /// with the second: nothing shrinks or closes by itself (the owner's word of 2026-12-23 on such a covering). The reward's checkpoint
    /// answers with a soft light as the leaf uncovers it, the next milestone's points count up, six new drops swell on the branch, and the
    /// next one may fall as the leaf leaves, about three seconds after the breath. No
    /// popup and no button between milestones; any rewards, 1 to 5 of them, and any number of stages.
    /// Everything is a function of the seconds of its own clock and of the page's boxes (<see cref="DropletPassageScene"/>), in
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

        /// <summary>The bar's plaque turning over: its words' height, and whether they are the next stage's already.</summary>
        public static (float Tall, bool Next) Turn(DropletPassageTimes at, float t)
        {
            float v = (t - at.Turn) / DropletPassageTimes.TurnFor;
            return v <= 0f ? (1f, false) : v < 0.42f ? (1f - (In2(v / 0.42f) * 0.98f), false) : (Math.Max(0.02f, Back(Clamp((v - 0.42f) / 0.58f), 1.6f)), true);
        }
    }
}
