using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>A piece of Sprig's Garden's digging at a moment: its middle from the dug bed's middle (beds), its turn (degrees clockwise), its scale, its squash and its alpha.</summary>
    public readonly struct DigPose
    {
        public DigPose(float x, float y, float turn, float scale, float squashX = 1f, float squashY = 1f, float alpha = 1f)
        {
            X = x;
            Y = y;
            Turn = turn;
            Scale = scale;
            SquashX = squashX;
            SquashY = squashY;
            Alpha = alpha;
        }

        public float X { get; }

        public float Y { get; }

        public float Turn { get; }

        public float Scale { get; }

        public float SquashX { get; }

        public float SquashY { get; }

        public float Alpha { get; }
    }

    /// <summary>
    /// A bed of Sprig's Garden dug with the trowel (the owner's word of 2026-12-22: "a small animation of digging the bed with the
    /// trowel, so it is nicer to look at; now it simply disappears"), engine-free: one clean scoop in <see cref="Seconds"/>. The
    /// owner's trowel swings back a little and stabs into the bed (<see cref="HitAt"/>), the crust cracks and comes loose, the
    /// blade levers the piece in front of it up with the dark earth under it and throws it (<see cref="FreeAt"/>), the clod
    /// tumbles over a seam onto the bed beside it (<see cref="Landing"/>) and falls to crumbs (<see cref="LandAt"/>); a pit with its own rim stays, and
    /// a gem, half in the earth, hops out of it (<see cref="GemPopAt"/>). Everything is a function of the seconds since the tap
    /// (and of the bed, for small differences), so taps never wait and any number of beds may be dug at once. Lengths are in
    /// beds, y down; the pictures are the cells of <see cref="SprigGardenDigSheet"/>.
    /// </summary>
    public static class SprigGardenDig
    {
        /// <summary>The moments of a dig, in seconds after the tap.</summary>
        public const float HitAt = 0.125f, DeepAt = 0.175f, LooseAt = 0.15f, LiftAt = 0.215f, FreeAt = 0.365f, TrowelGoneAt = 0.56f, LandAt = 0.61f, Seconds = 0.92f;

        /// <summary>A gem's: it shows between the earth, hops out, and is all there (a shape counts as found then).</summary>
        public const float GemPeekAt = 0.30f, GemPopAt = 0.42f, GemOutAt = 0.52f;

        /// <summary>
        /// The slit the blade cuts, from the bed's middle, and the way up the trowel's handle as it goes in: the sheet's, whose
        /// piece has its upper edge along it.
        /// </summary>
        public const float SlitX = SprigGardenDigSheet.SlitX, SlitY = SprigGardenDigSheet.SlitY, HandleX = SprigGardenDigSheet.HandleX, HandleY = SprigGardenDigSheet.HandleY;

        /// <summary>
        /// The owner's trowel (<c>garden-shovel.png</c>, 384 × 385): its blade's tip in its own pixels and its size on the page
        /// (beds across the picture).
        /// </summary>
        public const float TrowelPixels = 384f, TipX = 13f, TipY = 371f, TrowelBeds = 1.02f;

        /// <summary>The trowel's turn as it goes in: its picture's handle leans 45°, the slit's 31° from upright.</summary>
        private const float InTurn = -14.3f;

        // ---- Small tools ------------------------------------------------------------------------------------------------

        private static float Clamp(float v) => v < 0f ? 0f : v > 1f ? 1f : v;

        private static float Span(float t, float from, float to) => Clamp((t - from) / (to - from));

        private static float Mix(float a, float b, float k) => a + ((b - a) * k);

        private static float Out(float k, float power = 2f) => 1f - (float)Math.Pow(1f - k, power);

        private static float In(float k, float power = 2f) => (float)Math.Pow(k, power);

        private static float Smooth(float k) => k * k * (3f - (2f * k));

        private static float Back(float k, float over)
        {
            float a = k - 1f;
            return 1f + (a * a * (((over + 1f) * a) + over));
        }

        private static (float X, float Y) Turn(float x, float y, float degrees)
        {
            double a = degrees * Math.PI / 180.0;
            float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
            return ((x * c) - (y * s), (x * s) + (y * c));
        }

        /// <summary>A bed's own number 0–1 for its <paramref name="i"/>-th small difference: the same in every frame.</summary>
        public static float Vary(int x, int y, int i)
        {
            unchecked
            {
                uint n = (uint)((x * 73856093) ^ (y * 19349663) ^ ((i + 7) * 83492791));
                n = (n ^ (n >> 13)) * 1274126177u;
                n ^= n >> 16;
                return (n % 10007u) / 10007f;
            }
        }

        /// <summary>A value through its keys (time, value), each leg eased by the key it ends on: 0 even, 1 slowing, 2 quickening, 3 both.</summary>
        private static float Keys(float t, float[] keys)
        {
            if (t <= keys[0])
            {
                return keys[1];
            }

            for (int i = 3; i < keys.Length; i += 3)
            {
                if (t < keys[i])
                {
                    float k = (t - keys[i - 3]) / (keys[i] - keys[i - 3]);
                    float e = keys[i + 2] == 1f ? Out(k) : keys[i + 2] == 2f ? In(k) : keys[i + 2] == 3f ? Smooth(k) : k;
                    return Mix(keys[i - 2], keys[i + 1], e);
                }
            }

            return keys[keys.Length - 2];
        }

        // ---- The bed ----------------------------------------------------------------------------------------------------

        /// <summary>The whole bed's give (its squash and drop) as the blade goes in, ringing out.</summary>
        public static (float SquashX, float SquashY, float Drop) Give(float t)
        {
            float q = t - HitAt;
            if (q < 0f || q > 0.32f)
            {
                return (1f, 1f, 0f);
            }

            float w = (float)(Math.Exp(-q * 19.0) * Math.Cos(q * 46.0));
            return (1f + (0.030f * w), 1f - (0.060f * w), 0.022f * w);
        }

        /// <summary>How far a whole bed beside the dug one is pushed away as the blade goes in (beds).</summary>
        public static float Push(float t)
        {
            float q = t - HitAt;
            return q < 0f || q > 0.28f ? 0f : (float)(0.011 * Math.Exp(-q * 17.0) * Math.Cos(q * 40.0));
        }

        /// <summary>The whole tile's alpha over its pit: it is there until the crust comes loose, then the rim under it shows through.</summary>
        public static float Tile(float t) => 1f - Span(t, LooseAt, LooseAt + 0.05f);

        /// <summary>The cracks: how far they have run (their scale about the slit) and their alpha, gone as the piece lifts.</summary>
        public static (float Scale, float Alpha) Cracks(float t)
        {
            float k = Out(Span(t, HitAt, HitAt + 0.075f));
            return t < HitAt ? (0f, 0f) : (Mix(0.55f, 1f, k), Clamp((t - HitAt) / 0.03f) * (1f - Span(t, LiftAt + 0.02f, LiftAt + 0.10f)));
        }

        /// <summary>The middles of the two bits of crust left behind the slit, from the bed's middle: they turn about them.</summary>
        public static float CornerX(int i) => i == 0 ? -0.02f : 0.28f;

        public static float CornerY(int i) => i == 0 ? -0.29f : -0.17f;

        /// <summary>The bits of crust left behind the slit (0 the upper one, 1 the right one): they lie until the piece lifts, then slump into the pit and crumble.</summary>
        public static DigPose Corner(int i, float t)
        {
            float k = Span(t, LiftAt + (0.03f * i), LiftAt + 0.19f + (0.03f * i)), e = In(k, 1.7f);
            return i == 0
                ? new DigPose(CornerX(0) - (0.03f * e), CornerY(0) + (0.24f * e), -26f * e, 1f - (0.52f * e), 1f, 1f, 1f - In(Span(k, 0.6f, 1f)))
                : new DigPose(CornerX(1) - (0.13f * e), CornerY(1) + (0.20f * e), 34f * e, 1f - (0.52f * e), 1f, 1f, 1f - In(Span(k, 0.6f, 1f)));
        }

        // ---- The trowel -------------------------------------------------------------------------------------------------

        // Its blade's tip past the slit (beds, along the blade), its turn off the way it goes in, and the slit's point carried up with it.
        private static readonly float[] PastKeys = { 0f, -0.27f, 0f, 0.068f, -0.43f, 1f, HitAt, 0f, 2f, DeepAt, 0.50f, 1f, LiftAt, 0.53f, 3f, 0.44f, 0.50f, 3f, TrowelGoneAt, 0.40f, 3f };
        private static readonly float[] TurnKeys = { 0f, 6f, 0f, 0.068f, -5f, 1f, HitAt, 1f, 2f, DeepAt, 0f, 1f, LiftAt, -6f, 3f, FreeAt, 40f, 2f, 0.42f, 66f, 1f, TrowelGoneAt, 40f, 3f };
        private static readonly float[] RiseXKeys = { 0f, 0f, 0f, LiftAt, 0f, 0f, FreeAt, 0.02f, 3f, 0.43f, 0.18f, 1f, TrowelGoneAt, 0.98f, 2f };
        private static readonly float[] RiseYKeys = { 0f, 0f, 0f, LiftAt, 0f, 0f, FreeAt, -0.17f, 2f, 0.43f, -0.42f, 1f, TrowelGoneAt, -1.10f, 2f };

        /// <summary>
        /// The trowel's clock when another bed is tapped <paramref name="sinceNext"/> seconds ago (negative: none yet): from its
        /// throw on it hurries off, out of the next one's way.
        /// </summary>
        public static float TrowelTime(float t, float sinceNext)
        {
            float late = Math.Min(sinceNext, t - FreeAt);
            return late > 0f ? t + (late * 0.8f) : t;
        }

        /// <summary>The trowel's tip, turn, scale and alpha <paramref name="t"/> after the tap (alpha 0 once it is gone).</summary>
        public static DigPose Trowel(float t)
        {
            if (t < 0f || t >= TrowelGoneAt)
            {
                return new DigPose(0f, 0f, 0f, 1f, 1f, 1f, 0f);
            }

            float past = Keys(t, PastKeys), turn = Keys(t, TurnKeys);
            (float ux, float uy) = Turn(HandleX, HandleY, turn);
            float scale = Mix(0.74f, 1f, Out(Span(t, 0f, 0.068f))) * Mix(1f, 0.86f, Span(t, 0.44f, TrowelGoneAt));
            float alpha = Clamp((t + 0.012f) / 0.03f) * (1f - Span(t, TrowelGoneAt - 0.045f, TrowelGoneAt));
            return new DigPose(SlitX + Keys(t, RiseXKeys) - (ux * past), SlitY + Keys(t, RiseYKeys) - (uy * past), InTurn + turn, scale, 1f, 1f, alpha);
        }

        /// <summary>How high the trowel hangs over the bed (0–1), for its shadow.</summary>
        public static float TrowelHeight(float t) =>
            Clamp(Math.Max(-Keys(t, PastKeys) / 0.43f, -Keys(t, RiseYKeys) / 0.5f));

        // ---- The clod ---------------------------------------------------------------------------------------------------

        /// <summary>The middle of the piece the blade lifts, from the bed's middle: it turns about it in the air.</summary>
        public const float PieceX = -0.05f, PieceY = 0.09f;

        /// <summary>
        /// Where a clod comes down, from the dug bed's middle (beds): past a seam round the bed, the left one first, where the bed
        /// on its other side is in the garden (<paramref name="outside"/>: whether the place so many beds across and down is not)
        /// and no gem lies open in it (<paramref name="gem"/>), so it falls neither on a gem nor on the wooden frame; with a gem on
        /// every side, onto a corner where four beds meet, which the gems' own round corners leave free.
        /// </summary>
        public static (float X, float Y) Landing(Func<int, int, bool> outside, Func<int, int, bool> gem)
        {
            for (int side = 0; side < 4; side++)
            {
                int dx = side == 0 ? -1 : side == 3 ? 1 : 0, dy = side == 1 ? -1 : side == 2 ? 1 : 0;
                if (!outside(dx, dy) && !gem(dx, dy))
                {
                    return side == 0 ? (-0.74f, 0.16f) : side == 1 ? (-0.16f, -0.70f) : side == 2 ? (-0.20f, 0.74f) : (0.74f, 0.20f);
                }
            }

            return (outside(-1, 0) ? 0.5f : -0.5f, outside(0, -1) ? 0.5f : -0.5f);
        }

        /// <summary>
        /// The clod <paramref name="t"/> after the tap: lying in the bed until <see cref="LiftAt"/>, up on the blade until
        /// <see cref="FreeAt"/>, then tumbling over in an arc to <paramref name="landing"/>; alpha 0 before it is loose and once it has landed.
        /// </summary>
        public static DigPose Clod(float t, (float X, float Y) landing)
        {
            if (t < HitAt || t >= LandAt)
            {
                return new DigPose(PieceX, PieceY, 0f, 1f, 1f, 1f, 0f);
            }

            if (t <= FreeAt)
            {
                return Held(t);
            }

            DigPose from = Held(FreeAt);
            float k = Span(t, FreeAt, LandAt), way = Mix(k, Out(k), 0.3f), arc = 4f * k * (1f - k);
            float high = landing.Y < -0.3f ? 0.34f : 0.50f;
            float spin = landing.X > 0f ? 1f : -1f;
            float thin = 1f - (0.10f * (float)Math.Pow(Math.Sin(Math.PI * k), 2.0));
            return new DigPose(Mix(from.X, landing.X, way), Mix(from.Y, landing.Y, k) - (high * arc), from.Turn + (spin * 190f * Out(k, 1.3f)), Mix(from.Scale, ClodDown, k), 1f, thin);
        }

        /// <summary>The clod's size as it comes down.</summary>
        private const float ClodDown = 0.68f;

        /// <summary>The clod on the ground: it flattens (its squash upright, however it lies) and falls apart in <see cref="SplatSeconds"/> as its crumbs burst out of it.</summary>
        public const float SplatSeconds = 0.06f;

        public static DigPose Splat(float t, (float X, float Y) landing)
        {
            if (t < LandAt || t >= LandAt + SplatSeconds)
            {
                return new DigPose(landing.X, landing.Y, 0f, ClodDown, 1f, 1f, 0f);
            }

            float k = (t - LandAt) / SplatSeconds;
            DigPose down = Clod(LandAt - 1e-4f, landing);
            return new DigPose(landing.X, landing.Y + (0.06f * k), down.Turn, ClodDown * (1f - (0.12f * k)), 1f + (0.24f * k), 1f - (0.42f * k), 1f - In(k, 3f));
        }

        /// <summary>The piece lying in the bed or up on the blade: fixed to the trowel while it levers.</summary>
        private static DigPose Held(float t)
        {
            float k = Span(t, LiftAt, FreeAt);
            float turn = Keys(t, TurnKeys) - Keys(LiftAt, TurnKeys);
            if (t < LiftAt)
            {
                return new DigPose(PieceX, PieceY - (0.012f * Span(t, LooseAt, LiftAt)), 0f, 1f + (0.012f * Span(t, LooseAt, LiftAt)));
            }

            (float x, float y) = Turn(PieceX - SlitX, PieceY - 0.012f - SlitY, turn * 0.8f);
            return new DigPose(SlitX + Keys(t, RiseXKeys) + x, SlitY + Keys(t, RiseYKeys) + y - (0.05f * k * k), turn * 0.8f, 1.012f - (0.14f * Smooth(k)));
        }

        /// <summary>How much of a round clod the piece has become (0 the flat crust in the bed, 1 the clod in the air).</summary>
        public static float Round(float t) => Smooth(Span(t, LiftAt, FreeAt - 0.03f));

        /// <summary>How thick the earth under the piece shows (beds, straight down).</summary>
        public static float Thick(float t) => 0.085f * Out(Span(t, LiftAt, LiftAt + 0.10f));

        /// <summary>The clod's shadow on the ground: where it lies, its width (beds) and its strength.</summary>
        public static (float X, float Y, float Width, float Alpha) Shadow(float t, (float X, float Y) landing)
        {
            if (t < FreeAt - 0.03f || t >= LandAt + 0.05f)
            {
                return (0f, 0f, 0f, 0f);
            }

            DigPose clod = Clod(Math.Min(t, LandAt - 0.001f), landing);
            float k = Span(t, FreeAt, LandAt), arc = 4f * k * (1f - k);
            float fade = Span(t, FreeAt - 0.03f, FreeAt + 0.06f) * (1f - Span(t, LandAt, LandAt + 0.05f));
            return (clod.X, Mix(PieceY + 0.1f, landing.Y + 0.05f, k), 0.95f * clod.Scale, fade * (0.8f - (0.4f * arc)));
        }

        // ---- Crumbs -----------------------------------------------------------------------------------------------------

        /// <summary>How many crumbs of each kind a dig has at most.</summary>
        public const int Mound = 5, Spray = 6, Trail = 4, Burst = 9, Cover = 6;

        // Along the slit (beds), off it toward the handle, size (beds), turn, crumb.
        private static readonly float[] MoundAt = { -0.21f, 0.02f, 0.15f, 10f, 0f, -0.10f, 0.035f, 0.19f, 70f, 3f, 0.02f, 0.02f, 0.21f, -20f, 2f, 0.13f, 0.03f, 0.17f, 40f, 5f, 0.23f, 0.01f, 0.13f, 0f, 4f };

        /// <summary>The earth the blade pushes up along its slit: it rides on the piece's edge, then falls off it. Alpha 0 when none.</summary>
        public static (DigPose Pose, int Crumb) MoundCrumb(int i, float t, int x, int y)
        {
            float up = Span(t, HitAt - 0.012f + (0.003f * i), HitAt + 0.028f + (0.003f * i));
            if (up <= 0f || t >= FreeAt + 0.06f)
            {
                return (new DigPose(0f, 0f, 0f, 0f, 1f, 1f, 0f), 0);
            }

            int n = i * 5;
            float along = MoundAt[n] + (0.03f * (Vary(x, y, 40 + i) - 0.5f)), off = MoundAt[n + 1];
            DigPose piece = Held(Math.Min(t, FreeAt));
            (float px, float py) = Turn(SlitX - PieceX + (-HandleY * along) + (HandleX * off), SlitY - PieceY + (HandleX * along) + (HandleY * off), piece.Turn);
            float fall = In(Span(t, LiftAt + 0.03f + (0.012f * i), FreeAt + 0.03f));
            float size = MoundAt[n + 2] * Back(up, 1.6f) * (1f - In(Span(t, FreeAt - 0.04f, FreeAt + 0.06f)));
            return (new DigPose(piece.X + (px * piece.Scale) + (0.05f * fall), piece.Y + (py * piece.Scale) + (0.34f * fall), MoundAt[n + 3] + (40f * fall), size), (int)MoundAt[n + 4]);
        }

        /// <summary>The crumbs the blade throws up as it goes in: a fan to both sides of it.</summary>
        public static (DigPose Pose, int Crumb) SprayCrumb(int i, float t, int x, int y)
        {
            float k = (t - HitAt - (0.005f * (i % 3))) / (0.25f + (0.06f * Vary(x, y, i)));
            if (k <= 0f || k >= 1f)
            {
                return (new DigPose(0f, 0f, 0f, 0f, 1f, 1f, 0f), 0);
            }

            bool left = i % 2 == 0;
            float reach = (left ? -1f : 1f) * (0.13f + (0.17f * (i / 2)) + (0.06f * Vary(x, y, 10 + i)));
            float up = 0.20f + (0.09f * (i / 2)) + (0.10f * Vary(x, y, 20 + i)), size = 0.095f + (0.05f * Vary(x, y, 30 + i));
            return (new DigPose(SlitX + (reach * 0.35f) + (reach * Out(k, 1.5f)), SlitY + (reach * 0.2f) - (4f * up * k * (1f - k)) + (0.20f * k * k), (left ? -70f : 70f) * k, size * Mix(0.6f, 1f, Clamp(k * 6f)) * (1f - In(Span(k, 0.68f, 1f)))), (i * 5) % 6);
        }

        /// <summary>The crumbs the clod sheds as it flies.</summary>
        public static (DigPose Pose, int Crumb) TrailCrumb(int i, float t, int x, int y, (float X, float Y) landing)
        {
            float start = FreeAt - 0.01f + (0.035f * i), k = (t - start) / (0.24f + (0.05f * Vary(x, y, 50 + i)));
            if (k <= 0f || k >= 1f)
            {
                return (new DigPose(0f, 0f, 0f, 0f, 1f, 1f, 0f), 0);
            }

            DigPose clod = Clod(start, landing);
            float side = Vary(x, y, 60 + i) - 0.5f;
            float px = clod.X + (0.22f * side) + ((landing.X - PieceX) * 0.28f * k), py = clod.Y + 0.14f + (0.62f * k * k) - (0.10f * k);
            return (new DigPose(px, py, 80f * k * (side < 0f ? -1f : 1f), (0.09f + (0.05f * Vary(x, y, 70 + i))) * (1f - In(Span(k, 0.62f, 1f)))), (i + 1) % 6);
        }

        // Across (−1 to 1), down, size (beds), how far it rolls, crumb.
        private static readonly float[] BurstAt =
        {
            -0.42f, 0.30f, 0.25f, 0.07f, 1f, 0.40f, 0.34f, 0.24f, 0.08f, 3f, 0.02f, 0.62f, 0.21f, 0.09f, 5f, -0.95f, -0.10f, 0.17f, 0.15f, 0f, 0.92f, -0.16f, 0.17f, 0.15f, 2f,
            0.05f, -0.75f, 0.16f, 0.10f, 4f, -0.80f, 0.80f, 0.12f, 0.19f, 3f, 0.78f, 0.85f, 0.12f, 0.20f, 1f, -0.35f, -0.95f, 0.10f, 0.15f, 5f,
        };

        /// <summary>The clod's bits as it comes down: they burst out of it, roll a little and crumble away.</summary>
        public static (DigPose Pose, int Crumb) BurstCrumb(int i, float t, int x, int y, (float X, float Y) landing)
        {
            float k = (t - LandAt + 0.012f) / (Seconds - LandAt + 0.012f);
            if (k <= 0f || k >= 1f)
            {
                return (new DigPose(0f, 0f, 0f, 0f, 1f, 1f, 0f), 0);
            }

            int n = i * 5;
            float ax = BurstAt[n], ay = BurstAt[n + 1], vary = Vary(x, y, 80 + i), way = Out(k, 2.8f);
            float far = 0.11f + ((BurstAt[n + 3] + (0.05f * vary)) * way), hop = Clamp(k * 2.6f);
            float gone = In(Span(k, 0.42f + (0.22f * Vary(x, y, 90 + i)), 1f), 1.6f);
            return (new DigPose(landing.X + (ax * far), landing.Y + 0.03f + (ay * far * 0.72f) - (0.30f * (0.5f + vary) * hop * (1f - hop)), ((vary - 0.5f) * 50f) + (45f * ax * way), BurstAt[n + 2] * (0.9f + (0.2f * vary)) * (1f - gone)), (int)BurstAt[n + 4]);
        }

        /// <summary>The puffs of dry earth, one at the slit (0) and one where the clod lands (1): their middle, width (beds) and alpha.</summary>
        public static (float X, float Y, float Width, float Alpha) Dust(int i, float t, (float X, float Y) landing)
        {
            float k = (t - (i == 0 ? HitAt : LandAt - 0.02f)) / 0.30f;
            if (k <= 0f || k >= 1f)
            {
                return (0f, 0f, 0f, 0f);
            }

            float alpha = (float)Math.Pow(1f - k, 1.4) * Clamp(k * 20f);
            return i == 0 ? (SlitX, SlitY - (0.05f * k), Mix(0.35f, 0.75f, Out(k)), 0.8f * alpha) : (landing.X, landing.Y + 0.03f - (0.05f * k), Mix(0.40f, 0.95f, Out(k)), alpha);
        }

        // ---- The gem ----------------------------------------------------------------------------------------------------

        /// <summary>
        /// The gem in its pit: small and turned between the earth once the clod is up, then hopping out past its full size and
        /// settling; scale 0 before it shows, 1 at rest.
        /// </summary>
        public static DigPose Gem(float t)
        {
            if (t < GemPeekAt)
            {
                return new DigPose(0f, 0f, 0f, 0f, 1f, 1f, 0f);
            }

            if (t >= GemPopAt + 0.30f)
            {
                return new DigPose(0f, 0f, 0f, 1f);
            }

            float peek = Out(Span(t, GemPeekAt, GemPopAt)), pop = Span(t, GemPopAt, GemPopAt + 0.26f);
            float size = Mix(0.44f, 0.60f, peek) + (0.40f * Back(Out(pop, 1.5f), 2.6f) * (pop > 0f ? 1f : 0f));
            if (pop <= 0f)
            {
                return new DigPose(-0.01f, Mix(0.07f, 0.03f, peek), Mix(-16f, -11f, peek), size);
            }

            float hop = (float)Math.Sin(Math.PI * Span(t, GemPopAt, GemPopAt + 0.20f));
            float land = Span(t, GemPopAt + 0.17f, GemPopAt + 0.30f), flat = (float)Math.Sin(Math.PI * land) * 0.05f, stretch = 0.06f * hop;
            return new DigPose(-0.01f * (1f - pop), (0.03f * (1f - pop)) - (0.10f * hop), -11f * (1f - Out(pop)), size, 1f - stretch + flat, 1f + stretch - flat);
        }

        /// <summary>How dark the gap between the gem and its pit's edge is (0 in the earth, 1 once it sits in the pit).</summary>
        public static float GemGap(float t) => Span(t, GemPopAt, GemOutAt);

        /// <summary>How deep the earth's shade lies on the gem (1 in the earth, 0 out).</summary>
        public static float GemShade(float t) => 1f - Span(t, GemPopAt - 0.02f, GemPopAt + 0.07f);

        // Where the earth lies on the gem, where it slides off to, its size, turn and crumb.
        private static readonly float[] CoverAt =
        {
            -0.24f, 0.20f, -0.42f, 0.34f, 0.26f, 20f, 1f, 0.02f, 0.27f, 0.05f, 0.46f, 0.29f, -10f, 3f, 0.25f, 0.18f, 0.43f, 0.32f, 0.25f, 50f, 5f,
            -0.27f, -0.06f, -0.46f, -0.10f, 0.19f, 0f, 3f, 0.28f, -0.08f, 0.46f, -0.14f, 0.18f, 30f, 1f, 0.10f, -0.20f, 0.16f, -0.42f, 0.15f, -30f, 5f,
        };

        /// <summary>The earth over the gem (or, in an empty pit, loose on its floor): it slides off as the gem hops out, or settles and crumbles away.</summary>
        public static (DigPose Pose, int Crumb) CoverCrumb(int i, float t, int x, int y, bool gem)
        {
            if (t < LiftAt || t > Seconds)
            {
                return (new DigPose(0f, 0f, 0f, 0f, 1f, 1f, 0f), 0);
            }

            int n = i * 7;
            float vary = Vary(x, y, 100 + i), size = CoverAt[n + 4] * (0.88f + (0.24f * vary)), show = Span(t, LiftAt, LiftAt + 0.03f);
            int crumb = (int)CoverAt[n + 6];
            if (!gem)
            {
                float k = Span(t, FreeAt - 0.05f + (0.02f * i), Seconds - 0.10f + (0.015f * i));
                float settle = Out(Span(t, LiftAt + 0.05f, FreeAt + 0.10f));
                return (new DigPose(CoverAt[n] * 1.05f, CoverAt[n + 1] + (0.05f * settle), CoverAt[n + 5] + (24f * settle), size * 0.85f * (1f - In(k, 1.5f)), 1f, 1f, show), crumb);
            }

            float off = Span(t, GemPopAt - 0.01f + (0.006f * i), GemPopAt + 0.20f + (0.01f * i)), e = Out(off);
            float px = Mix(CoverAt[n], CoverAt[n + 2], e), py = Mix(CoverAt[n + 1], CoverAt[n + 3], e) - (0.16f * 4f * off * (1f - off) * (0.5f + vary));
            return (new DigPose(px, py, CoverAt[n + 5] + (45f * e * (px < 0f ? -1f : 1f)), size * (1f - (0.35f * e)) * (1f - In(Span(t, GemPopAt + 0.18f, GemPopAt + 0.36f))), 1f, 1f, show), crumb);
        }

        /// <summary>The glints on a gem just out: how many, and each one's place and size (beds).</summary>
        public const int Glints = 3;

        public static (float X, float Y, float Size) Glint(int i, float t)
        {
            float k = Span(t, GemPopAt + 0.10f + (0.06f * i), GemPopAt + 0.36f + (0.06f * i));
            float size = (0.10f - (0.02f * i)) * (float)Math.Sin(Math.PI * k);
            return i == 0 ? (-0.33f, -0.36f, size) : i == 1 ? (0.37f, -0.24f, size) : (0.30f, 0.33f, size);
        }
    }
}
