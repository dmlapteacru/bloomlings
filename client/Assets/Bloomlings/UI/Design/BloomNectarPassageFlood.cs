using System;
using Bloomlings.Client.Meta.MiniGames;
using static Bloomlings.Client.UI.Design.BloomNectarPassage;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The nectar running over the jar's lip at a moment (<see cref="Set"/>): one round clear stream that hugs the lip, draws in and falls,
    /// thinner the farther it has come. Its front runs out into a point with a few loose drops before it (never a rounded head: nothing
    /// here may be open to a crude joke, the owner's word of 2026-12-23 on the garden's hole); at the end it thins under the lip, breaks
    /// off, and its tail falls away. Its middle, half width and alpha at points down the page (reference units); set every frame, never
    /// made anew.
    /// </summary>
    public sealed class NectarStream
    {
        /// <summary>How big the lip's two pictures (<see cref="BloomNectarPassageSheet.Drape"/>, <see cref="BloomNectarPassageSheet.Brim"/>) are beside a jar 200 high.</summary>
        internal const float LipScale = 0.625f;

        private const int Steps = 29;

        public float[] Y { get; } = new float[Steps + 1];

        public float[] X { get; } = new float[Steps + 1];

        public float[] Half { get; } = new float[Steps + 1];

        public float[] Alpha { get; } = new float[Steps + 1];

        /// <summary>How many points it has; none when no stream falls.</summary>
        public int Count { get; private set; }

        /// <summary>How far the nectar in it has run (reference units).</summary>
        public float Run { get; private set; }

        /// <summary>The nectar over the lip it runs out from under.</summary>
        public NectarPose Drape { get; private set; }

        /// <summary>The loose drops before its front, on their way down until the flood is up.</summary>
        public NectarPose[] Ahead { get; } = new NectarPose[3];

        private static readonly float[] AheadBy = { 34f, 96f, 146f }, AheadX = { -9f, 13f, -5f }, AheadSize = { 0.66f, 0.52f, 0.38f };

        /// <summary>The stream at <paramref name="t"/> over <paramref name="surface"/> (null before the flood is up), the jar <paramref name="tall"/> of its height.</summary>
        public void Set(NectarPassageScene s, float t, NectarSurface? surface, float tall)
        {
            Count = 0;
            Drape = default;
            Array.Clear(Ahead, 0, Ahead.Length);
            float spill = SpillAt, stop = StopAt;
            if (t <= spill || t > FullAt)
            {
                return;
            }

            float x = s.MouthX, y0 = s.JarFoot - ((s.JarFoot - s.MouthY) * tall), j = s.JarHeight / 200f, since = t - spill, broke = t - stop;
            float end = y0 + (20f * j) + (NectarPassageScene.PourSpeed * since) + (0.5f * s.FallPull * since * since);
            float thin = Smooth(Span(t, stop - ThinFor, ThinFor)), start = y0 + (58f * j);
            float top = broke < 0f ? start : y0 + (40f * j) + (320f * broke) + (30000f * broke * broke);
            float land = surface != null ? surface.MiddleAt(x) : s.Height + 400f, low = Math.Min(end, land + 6f), front = Math.Min(460f, 0.85f * (end - top));
            bool lands = end > land;

            float Middle(float y) => x + (10f * Clamp((y - start) / 500f) * Sin((y / 330f) - (t * 7.5f))) + (3f * Clamp((y - start) / 300f) * Sin((y / 120f) - (t * 13f) + 1f));

            float Wide(float y)
            {
                // From under the pool on the lip it draws in to its own width, narrower the farther it has fallen, and ripples as it runs.
                float under = Clamp((((y - y0) / (LipScale * j)) - 12f) / 160f);
                float h = Mix(93f, 73f, Smooth(Clamp((under - 0.10f) / 0.90f))) * LipScale * j;
                h *= 1f - (0.30f * Clamp((y - y0 - (150f * j)) / 1500f));
                // Its ripples die away toward the front, so that nothing swells there.
                float ripples = Clamp((y - start) / 260f) * (lands ? 1f : Clamp((end - y - (0.5f * front)) / Math.Max(1f, front)));
                h *= 1f + (ripples * ((0.040f * Sin((y / 118f) - (t * 15f))) + (0.022f * Sin((y / 51f) - (t * 24f) + 2f))));
                h *= broke < 0f
                    ? 1f - (0.80f * thin * (1f - Smooth(Clamp((y - y0 - (30f * j)) / 230f))))
                    : Smooth(Clamp((y - top) / 380f)) * Mix(1f, 0.40f, Clamp(broke / 0.09f));
                if (!lands)
                {
                    // Running out into a point.
                    float k = Clamp((end - y) / Math.Max(1f, front));
                    return h * k * (1.6f - (0.6f * k));
                }

                // Spreading as it melts into the surface.
                float melt = Clamp((y - land + 74f) / 80f);
                return h * (1f + (0.60f * melt * melt));
            }

            if (low > top + 8f)
            {
                float step = (low - top) / (Steps - 1);
                Count = lands ? Steps + 1 : Steps;
                for (int i = 0; i < Count; i++)
                {
                    // Four points close together where it fades into the surface.
                    float y = !lands || i < Steps - 3 ? top + (step * i) : low - (step * MeltSteps[i - (Steps - 3)]);
                    Y[i] = y;
                    X[i] = Middle(y);
                    Half[i] = Wide(y);
                    Alpha[i] = lands ? 1f - Smooth(Clamp((y - land + 40f) / 44f)) : 1f;
                }
            }

            Run = t * 1500f;
            for (int i = 0; i < Ahead.Length; i++)
            {
                float y = end + (AheadBy[i] * Clamp(since / 0.14f)), size = AheadSize[i] * Clamp(since / 0.05f);
                Ahead[i] = y < Math.Min(land, s.Height + 60f) ? new NectarPose(Middle(end) + AheadX[i], y, size, size * 1.25f) : default;
            }

            float reach = Span(t, spill - 0.01f, 0.075f) * (1f - Span(broke, -0.015f, 0.055f));
            Drape = broke < 0.05f && reach > 0.02f ? new NectarPose(x, y0, j * (1f - (0.52f * thin)), j * Mix(0.18f, 1f, reach)) : default;
        }

        private static readonly float[] MeltSteps = { 2f, 1.3f, 0.65f, 0f };
    }

    public static partial class BloomNectarPassage
    {
        /// <summary>What pulls a thrown drop down (reference units a second, a second).</summary>
        private const float Gravity = 5600f;

        /// <summary>Whether the flood is on the page.</summary>
        public static bool Floods(float t) => t >= RiseAt && t < EmptyAt;

        /// <summary>The surface's height in the page's middle, without its waves: under the page before and after, <see cref="NectarPassageScene.Level"/> while the flood stands.</summary>
        public static float Level(NectarPassageScene s, float t)
        {
            if (t < RiseAt)
            {
                return s.Low;
            }

            if (t < DrainAt)
            {
                float u = Span(t, RiseAt, FullAt - RiseAt), e = (0.30f * Smooth(u)) + (0.70f * (1f - Pow(1f - u, 1.9f)) * Pow(u, 0.45f));
                return Mix(s.Height + 170f, s.Level, e) + Wave(t - FullAt + 0.04f, -20f, 6f, 13f);
            }

            float v = Span(t, DrainAt, EmptyAt - DrainAt);
            return Mix(s.Level, s.Height + 165f, (0.38f * v * v) + (0.62f * Pow(v, 1.6f)));
        }

        // ---- The drops in the air, the nectar on the lip, where the stream lands ----------------------------------------------------

        /// <summary>Drop <paramref name="i"/> in the air, stretched along its way; one that has fallen into the nectar is gone.</summary>
        public static NectarPose Drop(NectarPassageScene s, NectarSurface? surface, int i, float t)
        {
            NectarDrop drop = s.Drops[i];
            float w = t - drop.At;
            if (w <= 0f || w >= drop.Time)
            {
                return default;
            }

            float x = drop.X + (drop.SpeedX * w), y = drop.Y + (drop.SpeedY * w) + (0.5f * Gravity * w * w), down = drop.SpeedY + (Gravity * w);
            if (surface != null && x > 0f && x < s.Width && y > surface.At(x) + 4f)
            {
                return default;
            }

            float k = Math.Min(0.5f, (float)Math.Sqrt((drop.SpeedX * drop.SpeedX) + (down * down)) / 5000f);
            float size = drop.Size * Clamp(w * 18f) * (1f - In2(Span(w, drop.Time * 0.72f, drop.Time * 0.28f)));
            return new NectarPose(x, y, size * (1f - (0.28f * k)), size * (1f + (0.9f * k)), ((float)Math.Atan2(down, drop.SpeedX) * 180f / Pi) - 90f);
        }

        /// <summary>The nectar frothing up over the jar's neck (<see cref="BloomNectarPassageSheet.Brim"/>): it trembles, and sinks as the jar runs dry.</summary>
        public static NectarPose Brim(NectarPassageScene s, float t)
        {
            if (t < BrimAt || t > StopAt + 0.22f)
            {
                return default;
            }

            (float lift, float wide, float tall, _) = Jar(s, t);
            float j = s.JarHeight / 200f, u = Span(t, BrimAt, 0.14f), high = Back(u, 1.6f) * (1f - Smooth(Span(t, StopAt - 0.02f, 0.20f))), q = 0.035f * Sin(t * 34f) * u;
            float across = Mix(0.74f, 1f, u) * (1f - (0.30f * Smooth(Span(t, StopAt, 0.20f))));
            return new NectarPose(s.MouthX, s.JarFoot - ((s.JarFoot - s.MouthY) * tall) - lift, j * wide * across * (1f + q), j * Math.Max(0.05f, high) * (1f - q));
        }

        /// <summary>The ripples running out from where the stream goes in, open arcs of light one after another; they only ever widen.</summary>
        public const int Rings = 3;

        public static NectarPose Ring(NectarPassageScene s, NectarSurface surface, float t, int i)
        {
            float on = Lands(t), c = ((t - RiseAt) / 0.36f) - (i / (float)Rings);
            if (on <= 0f || c <= 0f)
            {
                return default;
            }

            c -= (float)Math.Floor(c);
            float r = Mix(74f, 300f, Out2(c)) / 128f, flat = Math.Min(0.34f, surface.Open / (s.Width * 0.5f) * 1.25f);
            return new NectarPose(s.MouthX, surface.MiddleAt(s.MouthX) + 8f, r, r * flat, 0f, on * Pow(1f - c, 0.8f) * 0.95f);
        }

        private static float Lands(float t) => Span(t, RiseAt + 0.015f, 0.06f) * (1f - Smooth(Span(t, StopAt + 0.06f, 0.14f)));

        /// <summary>The low crowns thrown up round the stream's foot, one after another: the far wall of crown <paramref name="i"/> behind the stream, the near one, lower, before it.</summary>
        public const int Crowns = 2;

        public static NectarPose Crown(NectarPassageScene s, NectarSurface surface, float t, int i, bool near)
        {
            float since = t - RiseAt;
            if (since <= i * 0.11f || t >= StopAt + 0.10f)
            {
                return default;
            }

            float c = (since / 0.22f) + (i * 0.5f), deep = Math.Min(24f, surface.Open * 0.30f);
            c -= (float)Math.Floor(c);
            float falls = Span(c, 0.45f, 0.55f), big = Mix(1.12f, 0.84f, Span(t, RiseAt, 0.16f)), up = Mix(0.35f, 0.80f, Out2(Clamp(c * 1.8f))) * (1f - (0.55f * falls));
            return new NectarPose(s.MouthX + (i == 0 ? -6f : 8f), surface.MiddleAt(s.MouthX) + (near ? deep : -deep * 0.5f) + 14f, (i == 0 ? -1f : 1f) * big * Mix(0.60f, 1.06f, Out2(c)), big * up * (near ? 0.46f : 1f), 0f, (1f - In2(falls)) * Clamp(c * 8f));
        }

        /// <summary>The nectar turning as it runs out: open arcs of light sweeping round on its surface, no eye in their middle (<see cref="BloomNectarPassageSheet.Whirl"/>), turned by the pose's turn, then laid flat by its scales.</summary>
        public static NectarPose Whirl(NectarPassageScene s, NectarSurface surface, float t)
        {
            float v = t - DrainAt;
            return v <= 0f ? default : new NectarPose(s.Width / 2f, surface.Level + 1f, 0.5f * s.Width / 480f * Mix(0.75f, 1.02f, Clamp(v / 0.3f)), surface.Open / 480f * 0.97f, (-640f * v) - 180f, Span(v, 0.02f, 0.14f));
        }

        // ---- In the nectar ----------------------------------------------------------------------------------------------------------

        /// <summary>The body of the nectar under the surface: how much its picture is stretched across and down to fill the page, and its sway.</summary>
        public static (float Wide, float Tall, float Sway) Body(NectarPassageScene s, float t) =>
            (Math.Max(1f, (s.Width + 60f) / (BloomNectarPassageSheet.BodyWidth * BloomNectarPassageSheet.BodyScale)),
                Math.Max(0.66f, (s.Height + 40f - s.Level) / (BloomNectarPassageSheet.BodyHeight * BloomNectarPassageSheet.BodyScale)), 16f * Sin(t * 1.25f));

        /// <summary>The net of light under the surface: how far it has drifted, and its alpha.</summary>
        public static (float Slide, float Alpha) Net(float t) => ((46f * t) + (12f * Sin(t * 2f)), 0.5f * Span(t, RiseAt + 0.05f, 0.2f));

        /// <summary>The rays of light that fall into the standing nectar.</summary>
        public const int Rays = 3;

        private static readonly float[] RayX = { 0.12f, 0.40f, 0.86f }, RayTurn = { 14f, 4f, -13f }, RayWide = { 1.15f, 1.5f, 1.35f };

        public static NectarPose Ray(NectarPassageScene s, NectarSurface surface, float t, int i)
        {
            float shine = Span(t, FullAt - 0.22f, 0.4f) * (1f - Span(t, DrainAt, 0.25f)), x = (RayX[i] * s.Width) + (20f * Sin((t * 1.2f) + (i * 2f)));
            return new NectarPose(x, surface.At(x) + 6f, RayWide[i], Math.Min(1f, (s.Height - s.Level) / 1250f), RayTurn[i] + (2f * Sin((t * 0.9f) + (i * 1.7f))), shine * (0.70f + (0.30f * Sin((t * (2.1f + (0.3f * i))) + (i * 2.4f)))));
        }

        /// <summary>The plumes of air the stream drives under as it falls in.</summary>
        public const int Plumes = 2;

        public static NectarPose Plume(NectarPassageScene s, NectarSurface surface, float t, int i)
        {
            float a = Span(t, RiseAt + 0.04f, 0.08f) * (1f - Span(t, StopAt + 0.08f, 0.24f)), size = i == 0 ? 1f : 1.15f, x = s.MouthX + (i == 0 ? -70f : 60f) + (10f * Sin((t * 14f) + i));
            return a <= 0f ? default : new NectarPose(x, surface.At(x) + 6f, size, size * Mix(0.7f, 1.05f, Span(t, RiseAt, 0.4f)), 0f, a);
        }

        /// <summary>The glints deep in the nectar.</summary>
        public const int Glints = 7;

        private static readonly float[] GlintAt = { 0.86f, 1.02f, 1.20f, 1.36f, 1.50f, 1.64f, 1.76f }, GlintX = { 0.10f, 0.90f, 0.36f, 0.93f, 0.62f, 0.12f, 0.84f },
            GlintY = { 0.36f, 0.58f, 0.80f, 0.20f, 0.56f, 0.62f, 0.90f }, GlintSize = { 1.25f, 1.1f, 1.3f, 1.2f, 1f, 1.3f, 1.2f };

        public static NectarPose Glint(NectarPassageScene s, NectarSurface surface, float t, int i)
        {
            float u = Span(t, HoldEnds + GlintAt[i], 0.42f), size = GlintSize[i] * Sin(Pi * u);
            return u <= 0f || u >= 1f ? default : new NectarPose(GlintX[i] * s.Width, Mix(s.Level + 60f, s.Height, GlintY[i]) + (t > DrainAt ? surface.Level - s.Level : 0f), size, size, 45f * u);
        }

        /// <summary>Bubble <paramref name="i"/>, rising round and round and gone at the surface.</summary>
        public static NectarPose Bubble(NectarPassageScene s, NectarSurface surface, float t, int i, bool near)
        {
            NectarBubble b = s.BubbleBits[i];
            if (b.Near != near || t < RiseAt + 0.10f || t > EmptyAt)
            {
                return default;
            }

            float span = s.Height - s.Level + 80f, way = (b.Phase * span) + (b.Speed * (t - RiseAt)) + (420f * Out2(Span(t, RiseAt, 0.7f)));
            float x = (b.Place * s.Width) + (b.Sway * Sin((t * b.Beat) + b.Turn)), y = s.Height + 60f - (way % span) + (t > DrainAt ? (surface.Level - s.Level) * 0.85f : 0f), under = y - surface.At(x);
            if (under < 8f)
            {
                return default;
            }

            float q = 0.05f * Sin((t * 11f) + b.Turn), size = b.Size * Clamp(under / 60f) * Clamp((t - RiseAt - 0.10f) / 0.2f);
            return new NectarPose(x, y, size * (1f + q), size * (1f - q));
        }

        // The floating fruit: across the page, down the room under the sign, size, turn and spin of the solved row's own (which of them a
        // row of three, four and five takes), of two more that rise with the flood, and of the ones far down in it (the first two beside the sign).
        private static readonly float[] NearX = { 0.19f, 0.81f, 0.50f, 0.27f, 0.74f }, NearY = { 0.24f, 0.27f, 0.38f, 0.72f, 0.75f }, NearSize = { 0.94f, 0.98f, 0.84f, 0.86f, 0.92f }, NearTurn = { -14f, 12f, 24f, -30f, 16f }, NearSpin = { 20f, -22f, 20f, -18f, 24f };

        private static readonly int[] RowOfThree = { 0, 1, 2 }, RowOfFour = { 0, 4, 3, 1 }, RowOfFive = { 0, 3, 2, 4, 1 };

        private static readonly float[] MoreX = { 0.50f, 0.09f }, MoreY = { 0.94f, 0.98f }, MoreSize = { 0.66f, 0.60f }, MoreTurn = { 140f, -50f }, MoreSpin = { -16f, 18f };

        private static readonly float[] FarX = { 0.065f, 0.935f, 0.64f, 0.055f, 0.945f, 0.40f }, FarY = { -20f, 170f, 0.13f, 0.50f, 0.52f, 0.60f }, FarSize = { 0.80f, 0.74f, 0.70f, 0.84f, 0.88f, 0.62f }, FarTurn = { 20f, -30f, 10f, 60f, -14f, 40f }, FarSpin = { 18f, -16f, 14f, -15f, 16f, -14f };

        /// <summary>The side of a floating ingredient's picture (reference units) at its size 1.</summary>
        private const float FruitSize = 236f;

        /// <summary>
        /// Ingredient <paramref name="i"/> of the solved row, lifted off its place by the flood and floating: its picture's side is its
        /// scale (reference units). Nothing until the nectar has reached it: the board shows it.
        /// </summary>
        public static NectarPose RowFruit(NectarPassageScene s, NectarSurface surface, float t, int i)
        {
            NectarRowPiece piece = s.Row[i];
            if (t <= DrainAt && surface.At(piece.X) > piece.Y - 30f)
            {
                return default;
            }

            int[] spots = s.Row.Length <= 3 ? RowOfThree : s.Row.Length == 4 ? RowOfFour : RowOfFive;
            int spot = spots[i % spots.Length];
            float u = Smooth(Span(t, piece.LiftAt, 0.62f)), grown = Out2(Span(t, piece.LiftAt, 0.62f));
            (float x, float y, float turn) = Drift(s, surface, t, Mix(piece.X, NearX[spot] * s.Width, u), Mix(piece.Y, Mix(s.UnderSign, s.Bed, NearY[spot]), u), i, NearSpin[spot]);
            float size = Mix(piece.Size, FruitSize * NearSize[spot] * s.Fruit, grown);
            return new NectarPose(x, Math.Max(y, surface.At(x) + (size * 0.30f)), size, size, (NearTurn[spot] + turn) * grown);
        }

        /// <summary>The other fruit in the nectar: two pieces that rise with it, their scale their picture's side as the row's.</summary>
        public const int MoreFruit = 2;

        public static NectarPose OtherFruit(NectarPassageScene s, NectarSurface surface, float t, int i)
        {
            float u = Span(t, RiseAt + 0.12f + (0.05f * i), 0.60f);
            if (u <= 0f)
            {
                return default;
            }

            (float x, float y, float turn) = Drift(s, surface, t, MoreX[i] * s.Width, Mix(s.UnderSign, s.Bed, MoreY[i]) + (420f * (1f - Out3(u))), i + 5, MoreSpin[i]);
            float size = FruitSize * MoreSize[i] * s.Fruit;
            return new NectarPose(x, y, size, size, MoreTurn[i] + turn);
        }

        /// <summary>The ones far down in it (<see cref="BloomNectarPassageSheet.Far"/>), hazy behind everything.</summary>
        public const int FarFruit = 6;

        public static NectarPose DeepFruit(NectarPassageScene s, NectarSurface surface, float t, int i)
        {
            float u = Span(t, RiseAt + 0.10f + (0.02f * i), 0.60f);
            if (u <= 0f)
            {
                return default;
            }

            float home = i < 2 ? s.SignY + FarY[i] : Mix(s.UnderSign, s.Bed, FarY[i]), size = FarSize[i] * s.Fruit;
            (float x, float y, float turn) = Drift(s, surface, t, FarX[i] * s.Width, home + (560f * (1f - Out3(u))), i + 7, FarSpin[i]);
            return new NectarPose(x, y, size, size, FarTurn[i] + turn, Clamp((y - surface.At(x) - 70f) / 80f));
        }

        /// <summary>Which ingredient of the solved recipe the other and the deep fruit is.</summary>
        public static NectarIngredient OtherKind(NectarPassageScene s, int i) => s.Kinds[(i + 1) % s.Kinds.Count];

        public static NectarIngredient DeepKind(NectarPassageScene s, int i) => s.Kinds[i % s.Kinds.Count];

        /// <summary>Something floating: it bobs and sways about its place; as the nectar runs out it sinks with it and is drawn toward its middle.</summary>
        private static (float X, float Y, float Turn) Drift(NectarPassageScene s, NectarSurface surface, float t, float x, float y, int i, float spin)
        {
            float px = x + (13f * Sin((t * 1.5f) + (i * 1.3f))), py = y + (16f * Sin((t * 1.9f) + (i * 2.1f))), turn = spin * Sin((t * 1.25f) + i);
            if (t > DrainAt)
            {
                float g = Span(t, DrainAt, EmptyAt - DrainAt);
                py += ((surface.Level - s.Level) * Mix(1f, 0.80f, Clamp((y - s.Level) / (s.Height - s.Level)))) + (40f * g);
                px = Mix(px, s.Width / 2f, 0.46f * Smooth(Clamp(g * 1.2f)));
                turn += (spin > 0f ? 150f : -150f) * In2(g);
            }

            return (px, py, turn);
        }

        /// <summary>The foam along the surface: how far it has drifted, how it breathes, and its alpha.</summary>
        public static (float Slide, float Tall, float Alpha) Foam(float t) => ((t * 34f) + 150f, 1f + (0.05f * Sin(t * 6.2f)), Span(t, RiseAt + 0.05f, 0.1f));
    }
}
