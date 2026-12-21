using System;
using System.Collections.Generic;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>A flying thing at a moment: its centre (page pixels), its scale (1 = its full size), its opacity and its label's.</summary>
    public readonly struct FlightPose
    {
        public FlightPose(float x, float y, float scale, float alpha, float labelAlpha)
        {
            X = x;
            Y = y;
            Scale = scale;
            Alpha = alpha;
            LabelAlpha = labelAlpha;
        }

        public float X { get; }
        public float Y { get; }
        public float Scale { get; }
        public float Alpha { get; }
        public float LabelAlpha { get; }
    }

    /// <summary>A sparkle of a burst at a moment: its offset from the burst's centre as shares of the burst's radius, its scale and opacity.</summary>
    public readonly struct BurstSparkle
    {
        public BurstSparkle(float dx, float dy, float scale, float alpha)
        {
            Dx = dx;
            Dy = dy;
            Scale = scale;
            Alpha = alpha;
        }

        public float Dx { get; }
        public float Dy { get; }
        public float Scale { get; }
        public float Alpha { get; }
    }

    /// <summary>
    /// The rewards of a win handed out on Home (the owner's word and video of 2026-12-18: "after a round we go to Home, not on;
    /// there the player gets what he earned for the bubbles, the challenges and so on, with animations of getting them and of
    /// their spreading over the bubbles"), as a timeline in seconds from the moment Home is fully shown after the win:
    /// <list type="number">
    /// <item><description>Play's "Level N" turns to "Level N + 1" with a burst of sparkles and a pop (<see cref="NewLevel"/>,
    /// <see cref="LevelPop"/>, <see cref="LevelBurstAt"/>).</description></item>
    /// <item><description>A token of the progress bar pops out over Play with "+1", rises and flies into the bar's fill end
    /// (<see cref="BarToken"/>), and the bar fills once it lands (<see cref="BarLandAt"/>).</description></item>
    /// <item><description>Each mini-game's tokens pop out over Play in a fan with "+k", hover, and fly one after another in an
    /// arc into their bubbles (<see cref="Token"/>, <see cref="LandAt"/>); a bubble pops when its tokens land
    /// (<see cref="BubblePop"/>), a burst rings it and a "+k" pill shows beside it for a while (<see cref="PillAlpha"/>).</description></item>
    /// </list>
    /// Positions come from the host's layout (Play, the bar's fill end, the bubbles); the kit only times and shapes the flight.
    /// Engine-free.
    /// </summary>
    public static class HomeRewardFlight
    {
        // ------------------------------------------------------------------ the level on Play

        /// <summary>When Play's label turns to the next level, its burst going off.</summary>
        public const float LevelBurstAt = 0.25f;

        /// <summary>How long Play's pop lasts.</summary>
        public const float LevelPopSeconds = 0.4f;

        /// <summary>Whether Play shows the next level yet.</summary>
        public static bool NewLevel(float t) => t >= LevelBurstAt;

        /// <summary>Play's scale: a swell to 1.16 and back over <see cref="LevelPopSeconds"/> from the burst.</summary>
        public static float LevelPop(float t)
        {
            float u = (t - LevelBurstAt) / LevelPopSeconds;
            return u <= 0f || u >= 1f ? 1f : 1f + (0.16f * (float)Math.Sin(Math.PI * u) * (1f - (0.35f * u)));
        }

        // ------------------------------------------------------------------ a burst of sparkles

        /// <summary>How long a burst lasts.</summary>
        public const float BurstSeconds = 0.7f;

        /// <summary>
        /// A burst's sparkles <paramref name="age"/> seconds after it went off: <paramref name="count"/> of them thrown out evenly
        /// round (turned by <paramref name="turn"/>, a share of a turn), slowing as they go, growing then shrinking, fading in the
        /// last half; none outside the burst.
        /// </summary>
        public static IEnumerable<BurstSparkle> Burst(float age, int count, float turn = 0f)
        {
            if (age < 0f || age >= BurstSeconds || count <= 0)
            {
                yield break;
            }

            float u = age / BurstSeconds;
            float reach = 1f - ((1f - u) * (1f - u));
            float scale = u < 0.3f ? u / 0.3f : 1f - ((u - 0.3f) / 0.7f * 0.6f);
            float alpha = u < 0.5f ? 1f : 1f - ((u - 0.5f) / 0.5f);
            for (int i = 0; i < count; i++)
            {
                double a = 2.0 * Math.PI * ((i / (double)count) + turn);
                float far = reach * (i % 2 == 0 ? 1f : 0.72f);
                yield return new BurstSparkle((float)Math.Cos(a) * far, (float)Math.Sin(a) * far, scale * (i % 2 == 0 ? 1f : 0.7f), alpha);
            }
        }

        // ------------------------------------------------------------------ the bar's token

        /// <summary>When the bar's token pops out over Play, starts flying, and lands in the bar.</summary>
        public const float BarTokenAt = 0.4f;
        public const float BarFlyAt = 1.05f;
        public const float FlightSeconds = 0.55f;
        public const float BarLandAt = BarFlyAt + FlightSeconds;

        /// <summary>
        /// The bar's token at <paramref name="t"/>, or null before it pops out and once it landed: it pops out at
        /// <paramref name="from"/> (over Play), rises <paramref name="rise"/> pixels while it hovers with its "+1", then flies in an
        /// arc to <paramref name="to"/> (the bar's fill end), shrinking to 0.55.
        /// </summary>
        public static FlightPose? BarToken(float t, (float X, float Y) from, (float X, float Y) to, float rise) =>
            Pose(t, BarTokenAt, BarFlyAt, from, (from.X, from.Y - rise), to);

        // ------------------------------------------------------------------ the mini-games' tokens

        /// <summary>When the first mini-game token pops out, how far apart the next ones pop out, and how long they hover.</summary>
        public const float TokensAt = 1.35f;
        public const float TokenStagger = 0.08f;
        public const float HoverSeconds = 0.55f;

        /// <summary>How far apart the tokens take off.</summary>
        public const float FlyStagger = 0.12f;

        /// <summary>When token <paramref name="i"/> pops out.</summary>
        public static float PopAt(int i) => TokensAt + (i * TokenStagger);

        /// <summary>When token <paramref name="i"/> of <paramref name="n"/> takes off (after the last one popped out and hovered).</summary>
        public static float FlyAt(int i, int n) => PopAt(Math.Max(0, n - 1)) + HoverSeconds + (i * FlyStagger);

        /// <summary>When token <paramref name="i"/> of <paramref name="n"/> lands in its bubble.</summary>
        public static float LandAt(int i, int n) => FlyAt(i, n) + FlightSeconds;

        /// <summary>
        /// Where token <paramref name="i"/> of <paramref name="n"/> hovers before it flies: spread in a fan over
        /// <paramref name="from"/> (Play's top), <paramref name="spread"/> pixels apart, the middle ones a little higher.
        /// </summary>
        /// <summary>
        /// How far apart the fan's tokens hover, a share of the page's width: 0.15, closer when there are more, so the outer ones
        /// stand at most 0.36 of the width from the middle and stay on the page (a token is about 0.13 wide, 0.15 at its pop).
        /// </summary>
        public static float FanSpread(int n) => Math.Min(0.15f, 0.72f / Math.Max(1, n - 1));

        public static (float X, float Y) FanSpot(int i, int n, (float X, float Y) from, float spread)
        {
            float k = i - ((n - 1) / 2f);
            return (from.X + (k * spread), from.Y - (spread * 0.9f) + (Math.Abs(k) * spread * 0.22f));
        }

        /// <summary>The most tokens the fan holds in one row; more go in more rows (<see cref="FanPlace"/>).</summary>
        public const int FanRow = 7;

        /// <summary>How far the upper row stands over the lower one, a share of the page's width (a token and its "+k" under it).</summary>
        public const float FanRowLift = 0.22f;

        /// <summary>
        /// Where token <paramref name="i"/> of <paramref name="n"/> hovers over <paramref name="from"/> on a page
        /// <paramref name="unit"/> wide: one fan (<see cref="FanSpot"/>, <see cref="FanSpread"/>) while they fit in a row, else as many
        /// rows of at most <see cref="FanRow"/> as it takes, the first (the larger) on top, each <see cref="FanRowLift"/> over the next,
        /// so their "+k" never run together.
        /// </summary>
        public static (float X, float Y) FanPlace(int i, int n, (float X, float Y) from, float unit)
        {
            if (n <= FanRow)
            {
                return FanSpot(i, n, from, unit * FanSpread(n));
            }

            // As many rows as it takes (at most FanRow a row), the larger ones on top, each FanRowLift over the one under it.
            int rows = (n + FanRow - 1) / FanRow, start = 0;
            for (int row = 0; row < rows; row++)
            {
                int count = (n - start + (rows - row) - 1) / (rows - row);
                if (i < start + count)
                {
                    float lift = unit * FanRowLift * (rows - 1 - row);
                    return FanSpot(i - start, count, (from.X, from.Y - lift), unit * FanSpread(count));
                }

                start += count;
            }

            return from;
        }

        /// <summary>
        /// Token <paramref name="i"/> of <paramref name="n"/> at <paramref name="t"/>, or null before it pops out and once it
        /// landed: it pops out at Play's top <paramref name="from"/> and springs to its place in the fan (<paramref name="hover"/>),
        /// bobs there with its "+k", then flies in an arc to its bubble <paramref name="to"/>.
        /// </summary>
        public static FlightPose? Token(int i, int n, float t, (float X, float Y) from, (float X, float Y) hover, (float X, float Y) to) =>
            Pose(t, PopAt(i), FlyAt(i, n), from, hover, to);

        // ------------------------------------------------------------------ the bubbles

        /// <summary>How long a bubble's pop lasts once its tokens landed.</summary>
        public const float BubblePopSeconds = 0.35f;

        /// <summary>A bubble's scale <paramref name="age"/> seconds after its tokens landed: a swell to 1.14 and back.</summary>
        public static float BubblePop(float age)
        {
            float u = age / BubblePopSeconds;
            return u <= 0f || u >= 1f ? 1f : 1f + (0.14f * (float)Math.Sin(Math.PI * u));
        }

        /// <summary>How long the "+k" pill beside a bubble shows (in, held, out).</summary>
        public const float PillIn = 0.15f;
        public const float PillHold = 1.6f;
        public const float PillOut = 0.4f;

        /// <summary>The "+k" pill's opacity <paramref name="age"/> seconds after the bubble's tokens landed.</summary>
        public static float PillAlpha(float age)
        {
            if (age < 0f || age >= PillIn + PillHold + PillOut)
            {
                return 0f;
            }

            return age < PillIn ? age / PillIn : age < PillIn + PillHold ? 1f : 1f - ((age - PillIn - PillHold) / PillOut);
        }

        /// <summary>When the whole hand-out is over for <paramref name="tokens"/> mini-game tokens.</summary>
        public static float Duration(int tokens) =>
            Math.Max(BarLandAt + BurstSeconds, tokens > 0 ? LandAt(tokens - 1, tokens) + PillIn + PillHold + PillOut : 0f);

        // ------------------------------------------------------------------ the flight

        /// <summary>
        /// A flier's pose: popping out at <paramref name="from"/> at <paramref name="popAt"/> and springing to
        /// <paramref name="hover"/> in 0.25 s (scale 0 → 1.15 → 1), bobbing there, then at <paramref name="flyAt"/> flying in
        /// <see cref="FlightSeconds"/> along a curve rising over the straight line to <paramref name="to"/>, easing in and out,
        /// shrinking to 0.55; its label shown while it hovers.
        /// </summary>
        private static FlightPose? Pose(float t, float popAt, float flyAt, (float X, float Y) from, (float X, float Y) hover, (float X, float Y) to)
        {
            if (t < popAt || t >= flyAt + FlightSeconds)
            {
                return null;
            }

            if (t < flyAt)
            {
                float age = t - popAt;
                float s = Math.Min(1f, age / 0.25f);
                float ease = 1f - ((1f - s) * (1f - s));
                float scale = s < 1f ? 1.15f * ease : 1f + (0.15f * (float)Math.Max(0.0, 1.0 - ((age - 0.25) / 0.12)));
                float bob = (float)Math.Sin((age - 0.25f) * 7f) * (age > 0.25f ? 1f : 0f);
                float x = from.X + ((hover.X - from.X) * ease);
                float y = from.Y + ((hover.Y - from.Y) * ease) + (bob * Math.Abs(hover.Y - from.Y) * 0.04f);
                return new FlightPose(x, y, Math.Min(1.15f, scale), Math.Min(1f, age / 0.12f), Math.Min(1f, Math.Max(0f, (age - 0.12f) / 0.15f)));
            }

            float u = (t - flyAt) / FlightSeconds;
            float e = u * u * (3f - (2f * u));
            float mx = (hover.X + to.X) / 2f;
            float lift = Math.Abs(to.X - hover.X) * 0.35f + Math.Abs(to.Y - hover.Y) * 0.15f;
            float my = Math.Min(hover.Y, to.Y) - lift;
            float m = 1f - e;
            float fx = (m * m * hover.X) + (2f * m * e * mx) + (e * e * to.X);
            float fy = (m * m * hover.Y) + (2f * m * e * my) + (e * e * to.Y);
            return new FlightPose(fx, fy, 1f - (0.45f * e), 1f, Math.Max(0f, 1f - (u / 0.25f)));
        }
    }
}
