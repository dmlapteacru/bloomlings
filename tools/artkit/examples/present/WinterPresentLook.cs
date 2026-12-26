// Worked example, the kit's part of an opening (skill bloomlings-motion §1): where everything is at a moment, as pure functions of the seconds since it began.
// What it shows: a rocking that ends in a break (Knock, then Ring), a lid's arc with its rendered moments and the turn left over, a light, what comes out and flies away,
// small things thrown out of a box that change their layer where nothing covers them, a sprig that shakes along. In no build: a real one is <Feature>Look.cs in the kit.
using System;
using Bloomlings.Client.UI.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// A present as a stop of a winter trail, a draft of the preview only: shut it waits; opening, it rocks from corner to corner with its lid knocking,
    /// the lid flies off in one tumble and lies down in the snow, light and snowflakes come out, a gingerbread star rises, hangs and flies away. Pure
    /// functions of <c>s</c>, the seconds since it began to open (negative: it waits), in the box's units from the ground under its middle, y up; turns
    /// in degrees, clockwise. The pictures are <see cref="WinterPresentSheet"/>'s.
    /// </summary>
    internal static class WinterPresentLook
    {
        /// <summary>It rocks this long; everything after counts from there (<c>open</c>).</summary>
        public const float Opens = 0.85f;

        public const int Knocks = 5;

        /// <summary>The lid's arc (the accepted 0.9 s), where it comes to lie, how high it goes over the straight line.</summary>
        public const float LidSeconds = 0.9f, LidX = 2.24f, LidGround = -0.40f, LidHigh = 2.05f;

        /// <summary>The star: out this long after the lid, at its place after that long, there until it leaves, gone after that long.</summary>
        public const float StarAfter = 0.16f, StarRises = 0.80f, StarLeaves = 2.20f, StarAway = 0.80f, StarUp = 2.72f, StarSize = 1.22f;

        /// <summary>The whole of it.</summary>
        public const float Seconds = Opens + StarLeaves + StarAway + 0.25f;

        /// <summary>Half the box's foot, the corner it rocks on.</summary>
        public const float Corner = 0.92f;

        /// <summary>The box: its turn about the corner it leans on, and how tall it stands (the lid's leaving presses it down a little and it rings out).</summary>
        public static (float Turn, float Pivot, float Tall) Box(float s)
        {
            float open = s - Opens;
            float turn = open < 0f ? Motion.Knock(s, 4.2f, Knocks / 2f, Opens, 0.4f) : Motion.Ring(open, -3.6f, 2.8f, 0.75f);
            return (turn, turn < 0f ? -Corner : Corner, 1f + Motion.Ring(open, -0.055f, 2.6f, 0.7f));
        }

        /// <summary>How far the lid stands off the box while it rocks: it hops at each knock, higher every time.</summary>
        public static float LidHop(float s)
        {
            const float Beat = Opens / Knocks;
            int knock = (int)Math.Floor(s / Beat);
            if (s <= 0f || s >= Opens || knock < 1)
            {
                return 0f;
            }

            float u = (s - (knock * Beat)) / Beat;
            return 0.034f * knock * 4f * u * (1f - u);
        }

        /// <summary>The lid once it is off: its middle, its turn left over from the rendered moment, the moment, how near the ground (0–1); then it bounces once and rocks out on its bow.</summary>
        public static (float X, float Y, float Turn, int Moment, float Near) Lid(float open)
        {
            float k = Motion.Clamp01(open / LidSeconds);
            (float x, float y) = Motion.Hop(0f, -WinterPresentSheet.LidUp, LidX, -(LidGround + WinterPresentSheet.LidRests), LidHigh, k);
            int last = WinterPresentSheet.Lid.Length - 1, moment = (int)Math.Round(k * last);
            float turn = WinterPresentSheet.LidTurn * (k - (moment / (float)last)), after = open - LidSeconds;
            return (x, (0.13f * Motion.Bump(after, 0f, 0.24f)) - y, turn + Motion.Ring(after, 7.5f, 2.2f, 1.05f), moment, Motion.Smooth((k - 0.6f) / 0.4f));
        }

        /// <summary>The light: how strong (it grows in the shut box, seen only under the hopping lid) and how large.</summary>
        public static (float Alpha, float Size) Light(float s)
        {
            float open = s - Opens;
            return (Motion.Smooth(Motion.Mix(0.55f * Motion.Smooth((s - 0.15f) / 0.65f), 1f, Motion.Clamp01(open / 0.28f))) * (1f - Motion.Glide(open, StarLeaves - 0.15f, 0.9f)), 0.55f + (0.45f * Motion.Out(open / 0.7f)));
        }

        /// <summary>The star: its middle, its turn, its size, how far away it is (0–1). Under the near rim it is drawn inside the box.</summary>
        public static (float X, float Y, float Turn, float Size, float Away) Star(float open)
        {
            float a = open - StarAfter;
            float k = Motion.Smooth(a / StarRises), away = Motion.In(Motion.Span(open, StarLeaves, StarAway));
            float hang = Motion.Smooth(a / 0.9f), sway = Math.Max(0f, a);
            float y = Motion.Mix(0.40f, StarUp, k) + (0.30f * Motion.Bump(a, 0f, StarRises * 1.25f)) + (0.05f * hang * (float)Math.Sin(sway * 3.4f));
            y += (9.5f * away) - (0.17f * Motion.Bump(open, StarLeaves - 0.32f, 0.60f) * (1f - away));
            return (0.04f * hang * (float)Math.Sin(sway * 2.3f), y, (hang * 5f * (float)Math.Sin((sway * 2.9f) + 0.4f)) + Motion.Ring(a - 0.25f, 7f, 1.5f, 1.2f), StarSize * (0.36f + (0.64f * Motion.Back(a / 0.85f, 1.3f))), away);
        }

        /// <summary>The near rim's height at the box's middle and a little over it: a star whose foot is over it is out.</summary>
        public const float Rim = 0.86f;

        /// <summary>The far rim's height.</summary>
        public const float FarRim = 1.38f;

        public const int Flakes = 13;

        public const float FlakeSeconds = 2.2f;

        /// <summary>Snowflake <paramref name="i"/>: thrown up out of the box (inside it until it is over the far rim, then behind it, so its place among the layers changes where nothing covers it), floating down turning, gone in the air.</summary>
        public static (float X, float Y, float Turn, float Size, float Alpha, bool Inside) Flake(int i, float open)
        {
            float s = open - 0.04f - (0.22f * Motion.Vary(12, i));
            if (s <= 0f || s >= FlakeSeconds)
            {
                return (0f, 0.9f, 0f, 0f, 0f, true);
            }

            double a = Math.PI * (0.27d + (0.46d * ((i + Motion.Vary(12, i, 1)) / Flakes)));
            float v = 2.9f + (1.8f * Motion.Vary(12, i, 2));
            (float x, float y) = Motion.Thrown((float)Math.Cos(a) * v * 0.95f, (float)-Math.Sin(a) * v, 3.1f, s);
            float size = 0.34f + (0.36f * Motion.Vary(12, i, 4));
            return (x + (0.10f * Motion.Smooth(s) * (float)Math.Sin((s * 3.2f) + i)), 0.95f - y, 150f * (Motion.Vary(12, i, 3) - 0.5f) * s, size * Motion.Out(s / 0.25f), Motion.Clamp01(s / 0.08f) * (1f - Motion.Glide(s, 1.25f, 0.9f)), s < 0.6f && 0.95f - y - (0.35f * size) < FarRim);
        }

        public const int Puffs = 8;

        /// <summary>A puff of snow where the lid comes down, <paramref name="after"/> seconds after it did: from its lowest point, its size, its opacity.</summary>
        public static (float X, float Y, float Size, float Alpha) Puff(int i, float after)
        {
            if (after <= 0f || after >= 0.7f)
            {
                return (0f, 0f, 0f, 0f);
            }

            float side = ((i + 0.5f) / Puffs * 2f) - 1f, far = Motion.Out(after / 0.6f);
            return (side * (0.55f + (0.65f * far)), (0.05f + (0.30f * (1f - (side * side)) * Motion.Vary(5, i))) * far, 0.26f + (0.34f * far) + (0.12f * Motion.Vary(5, i, 1)), 0.9f * (1f - Motion.Smooth(after / 0.7f)));
        }

        /// <summary>The fir's sprig shakes with the box, as the lid goes and as it lands.</summary>
        public static float Sprig(float s) => (-0.35f * Box(s).Turn * (s < Opens ? 1f : 0f)) + Motion.Ring(s - Opens, 6f, 3.1f, 0.8f) + Motion.Ring(s - Opens - LidSeconds, 3f, 3.4f, 0.6f);
    }
}
