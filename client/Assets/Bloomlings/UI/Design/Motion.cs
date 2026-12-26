using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The game's shared motions: every move of a page, a passage or a prop is a pure function of the seconds since it began, made of these
    /// (the owner's word of 2026-12-25: reuse the techniques, "not invent the wheel each time"). All take any time: before their start they give
    /// their first value, after their end their last, so nothing runs away. Older files keep their own copies until they are touched; new
    /// motion uses these. How to put them together, and what the owner accepts and refuses: <c>.claude/skills/bloomlings-motion</c>. Engine-free.
    /// </summary>
    public static class Motion
    {
        /// <summary><paramref name="v"/> kept from 0 to 1.</summary>
        public static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;

        public static float Mix(float from, float to, float k) => from + ((to - from) * k);

        /// <summary>How much of a span <paramref name="length"/> seconds long that starts at <paramref name="from"/> has passed at <paramref name="t"/>, 0 to 1, even.</summary>
        public static float Span(float t, float from, float length) => length <= 0f ? (t >= from ? 1f : 0f) : Clamp01((t - from) / length);

        /// <summary>The same span eased in and out (a camera, a page, anything large).</summary>
        public static float Glide(float t, float from, float length) => Smooth(Span(t, from, length));

        /// <summary>Slow, fast, slow.</summary>
        public static float Smooth(float k)
        {
            k = Clamp01(k);
            return k * k * (3f - (2f * k));
        }

        /// <summary>Quick at first, settling (what arrives).</summary>
        public static float Out(float k)
        {
            k = 1f - Clamp01(k);
            return 1f - (k * k * k);
        }

        /// <summary>Slow at first, then away (what leaves).</summary>
        public static float In(float k)
        {
            k = Clamp01(k);
            return k * k * k;
        }

        /// <summary>Out of nothing, a little past its size, and there, never standing still on the way (what pops up); <paramref name="over"/> how far past.</summary>
        public static float Back(float k, float over = 1.7f)
        {
            float q = Clamp01(k) - 1f;
            return 1f + ((over + 1f) * q * q * q) + (over * q * q);
        }

        /// <summary>There and back over <paramref name="length"/> seconds from <paramref name="from"/>: 0, 1 in the middle, 0.</summary>
        public static float Bump(float t, float from, float length) => (float)Math.Sin(Math.PI * Span(t, from, length));

        /// <summary>A knock that rings out: <paramref name="most"/> at its first swing, <paramref name="swings"/> swings a second, gone after about <paramref name="length"/> seconds; 0 before it.</summary>
        public static float Ring(float t, float most, float swings, float length) =>
            t <= 0f || t >= length ? 0f : most * (float)(Math.Exp(-3.2d * t / length) * Math.Sin(2d * Math.PI * swings * t)) * Smooth((length - t) / (0.25f * length));

        /// <summary>A soft rocking for <paramref name="length"/> seconds that begins and ends at rest: up to <paramref name="most"/>, <paramref name="swings"/> swings a second.</summary>
        public static float Rock(float t, float most, float swings, float length) =>
            t <= 0f || t >= length ? 0f : most * (float)(Math.Sin(Math.PI * t / length) * Math.Sin(2d * Math.PI * swings * t));

        /// <summary>
        /// A rocking that ends in a break: it grows to <paramref name="most"/> within <paramref name="grows"/> seconds, swings <paramref name="swings"/> times in all its
        /// <paramref name="length"/> seconds and is over as it passes its middle at full speed. A <see cref="Ring"/> from that moment takes over without a halt: of the
        /// opposite sign after a whole number of swings and a half (2.5), of the same sign after a whole number.
        /// </summary>
        public static float Knock(float t, float most, float swings, float length, float grows = 0.35f) =>
            t <= 0f || t >= length ? 0f : most * Smooth(t / grows) * (float)Math.Sin(2d * Math.PI * swings * t / length);

        /// <summary>Where a thrown thing is after the share <paramref name="k"/> of its way between two points, <paramref name="high"/> over the straight line at its middle (y down).</summary>
        public static (float X, float Y) Hop(float x0, float y0, float x1, float y1, float high, float k)
        {
            k = Clamp01(k);
            return (Mix(x0, x1, k), Mix(y0, y1, k) - (4f * high * k * (1f - k)));
        }

        /// <summary>Where a thing thrown at (<paramref name="vx"/>, <paramref name="vy"/>) a second is after <paramref name="t"/> seconds of falling by <paramref name="gravity"/> (y down).</summary>
        public static (float X, float Y) Thrown(float vx, float vy, float gravity, float t) => (vx * t, (vy * t) + (0.5f * gravity * t * t));

        /// <summary>A value of its own from 0 to 1 for thing <paramref name="i"/> of show <paramref name="seed"/>, always the same (no list of random numbers kept).</summary>
        public static float Vary(int seed, int i, int use = 0)
        {
            unchecked
            {
                uint h = ((uint)seed * 374761393u) + ((uint)i * 668265263u) + ((uint)use * 2246822519u);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                h *= 2654435769u;
                return ((h ^ (h >> 15)) & 0xFFFFFFu) / 16777216f;
            }
        }
    }
}
