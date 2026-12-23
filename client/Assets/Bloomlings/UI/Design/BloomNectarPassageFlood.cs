using System;
using Bloomlings.Client.Meta.MiniGames;
using static Bloomlings.Client.UI.Design.BloomNectarPassage;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The nectar in the air as the tipped jar throws it out (<see cref="Set"/>): a sheet of up to <see cref="Rows"/> × <see cref="Lanes"/>
    /// points, each row what left the neck at one moment, each lane thrown a little farther or shorter than the one beside it, so that it
    /// spreads as it falls, uneven, off to one side. The picture on it is the sheet laid flat (<see cref="BloomNectarPassageSheet.ThrowTop"/>,
    /// its tail a thread and drops; <see cref="BloomNectarPassageSheet.ThrowFront"/>, its front moment after moment: tongues that run out at
    /// their own speeds and pinch off into drops). It is never one column and never the same on both sides (nothing here may be open to a
    /// crude joke, the owner's word of 2026-12-23 on the garden's hole). Set every frame, never made anew.
    /// </summary>
    public sealed class NectarThrow
    {
        /// <summary>The points across it and along it: along its front, and along the rest of it, from the row where its pictures meet.</summary>
        public const int Lanes = 8, FrontRows = 12, TopRows = 8, Rows = FrontRows + TopRows;

        /// <summary>How much of the picture's length what left first takes: its front stretches, its tail is drawn thin.</summary>
        private const float Early = 0.62f;

        /// <summary>How long its front goes on changing after the first of it left the jar: until the flood has it.</summary>
        private const float Changes = 0.46f;

        /// <summary>The share of the picture's length, from its foot, that the front's own pictures show.</summary>
        internal const float FrontShare = 1f - (BloomNectarPassageSheet.ThrowCut / (float)BloomNectarPassageSheet.ThrowLength);

        public float[] X { get; } = new float[Rows * Lanes];

        public float[] Y { get; } = new float[Rows * Lanes];

        /// <summary>Where along the picture each row lies (0 its top, the last nectar out of the jar, 1 its foot, the first).</summary>
        public float[] Along { get; } = new float[Rows];

        public float[] Alpha { get; } = new float[Rows * Lanes];

        /// <summary>How many rows of its points are there: none, its front's, or all.</summary>
        public int Count { get; private set; }

        /// <summary>Which of its front's pictures shows, and which of its top's: the thread it hung by on the jar's lip, drawing in, snapped into drops.</summary>
        public int Moment { get; private set; }

        public int Top { get; private set; }

        /// <summary>Whether any of it is in the air.</summary>
        public bool Shows { get; private set; }

        /// <summary>The sheet at <paramref name="t"/> over <paramref name="surface"/> (null before the flood is up): it melts into the nectar where it falls into it.</summary>
        public void Set(NectarPassageScene s, float t, NectarSurface? surface)
        {
            float spill = s.At.Spill;
            Shows = false;
            Count = 0;
            if (t <= spill + 0.002f || t > s.At.Full)
            {
                return;
            }

            float last = Pow(Clamp((t - spill) / NectarMoments.SpillFor), Early), comes = Span(t, spill, 0.03f), front = Math.Min(last, FrontShare);
            Moment = Math.Min(BloomNectarPassageSheet.ThrowFront.Length - 1, (int)(Span(t, spill, Changes) * BloomNectarPassageSheet.ThrowFront.Length));
            Top = (int)(Span(t, s.At.Stop, 0.12f) * (BloomNectarPassageSheet.ThrowTop.Length - 1));
            Count = last > FrontShare + 0.001f ? Rows : FrontRows;
            for (int row = 0; row < Count; row++)
            {
                float along = row < FrontRows ? front * row / (FrontRows - 1) : Mix(FrontShare, last, (row - FrontRows) / (TopRows - 1f)), left = spill + (NectarMoments.SpillFor * Pow(along, 1f / Early));
                Along[row] = 1f - along;
                (float x, float y, float acrossX, float acrossY) = Neck(s, left);
                for (int lane = 0; lane < Lanes; lane++)
                {
                    float a = lane / (Lanes - 1f);
                    int i = (row * Lanes) + lane;
                    (X[i], Y[i]) = At(s, a, left, t, x, y, acrossX, acrossY);
                    Alpha[i] = comes;
                    if (surface != null)
                    {
                        float over = Math.Max(0f, Math.Min(s.Width, X[i]));
                        Alpha[i] *= 1f - Smooth(Clamp((Y[i] - surface.MiddleAt(over) + 30f) / 46f));
                    }

                    Shows |= Alpha[i] > 0.01f && Y[i] < s.Height + 40f;
                }
            }
        }

        /// <summary>How fast the nectar of lane <paramref name="a"/> (0–1 across the sheet) leaves the jar at the moment <paramref name="left"/> (reference units a second).</summary>
        internal static (float X, float Y) Speed(NectarPassageScene s, float a, float left)
        {
            float age = (left - s.At.Spill) / NectarMoments.SpillFor;
            return ((Mix(1420f, 330f, Pow(Clamp(a), 0.85f)) + (80f * Sin((a * 9f) + (age * 5f)))) * (1f - (0.22f * age)) * s.Width / 1080f, Mix(-520f, 210f, a) + (60f * Sin((a * 7f) + 1f + (age * 4f))));
        }

        /// <summary>Where the nectar of lane <paramref name="a"/> that left the neck at <paramref name="left"/> is at <paramref name="t"/>; the neck as <see cref="Neck"/> had it then.</summary>
        internal static (float X, float Y) At(NectarPassageScene s, float a, float left, float t, float neckX, float neckY, float alongX, float alongY)
        {
            float w = t - left, wide = (a - 0.5f) * 0.33f * s.JarHeight;
            (float speedX, float speedY) = Speed(s, a, left);
            return (neckX + (alongX * wide) + (speedX * w), neckY + (alongY * wide) + (speedY * w) + (0.5f * s.FallPull * w * w));
        }
    }

    public static partial class BloomNectarPassage
    {
        /// <summary>What pulls a thrown drop down (reference units a second, a second).</summary>
        private const float Gravity = 5600f;

        /// <summary>Whether the flood is on the page.</summary>
        public static bool Floods(NectarPassageScene s, float t) => t >= s.At.Rise && t < s.At.Empty;

        /// <summary>
        /// The surface's height in the page's middle, without its waves: under the page before and after. It comes up in one motion, eases
        /// over its line (<see cref="NectarPassageScene.Level"/>) and back to it, and stands there until it runs out.
        /// </summary>
        public static float Level(NectarPassageScene s, float t)
        {
            NectarMoments m = s.At;
            if (t < m.Rise)
            {
                return s.Low;
            }

            float level = Mix(s.Height + 170f, s.Level, Swing(t - m.Rise, NectarMoments.FillFor, 0.82f));
            if (t < m.Drain)
            {
                return level;
            }

            float v = Span(t, m.Drain, NectarMoments.DrainFor);
            return Mix(level, s.Height + 165f, (0.38f * v * v) + (0.62f * Pow(v, 1.6f)));
        }

        // ---- The drops in the air, where the nectar lands --------------------------------------------------------------------------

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

        /// <summary>Loose drop <paramref name="i"/> flying beside the thrown sheet, stretched along its way; gone in the nectar and under the page.</summary>
        public static NectarPose Flung(NectarPassageScene s, NectarSurface? surface, int i, float t)
        {
            NectarFling drop = s.Flung[i];
            float left = s.At.Spill + drop.At, w = t - left;
            if (w <= 0f || w > 0.8f)
            {
                return default;
            }

            (float neckX, float neckY, float alongX, float alongY) = Neck(s, left);
            (float x, float y) = NectarThrow.At(s, drop.Across, left, t, neckX, neckY, alongX, alongY);
            (float speedX, float speedY) = NectarThrow.Speed(s, drop.Across, left);
            x += drop.SpeedX * w;
            y += drop.SpeedY * w;
            speedX += drop.SpeedX;
            speedY += drop.SpeedY + (s.FallPull * w);
            if (y > s.Height + 60f || (surface != null && x > 0f && x < s.Width && y > surface.At(x) - 6f))
            {
                return default;
            }

            float k = Math.Min(0.5f, (float)Math.Sqrt((speedX * speedX) + (speedY * speedY)) / 9000f), size = drop.Size * Clamp(w * 22f);
            return new NectarPose(x, y, size * (1f - (0.25f * k)), size * (1f + k), ((float)Math.Atan2(speedY, speedX) * 180f / Pi) - 90f);
        }

        /// <summary>
        /// The crown thrown up where the nectar comes down, once: it shoots up and out, whole, and sinks back into the flood; the body of the
        /// nectar hides its foot.
        /// </summary>
        public static NectarPose Crown(NectarPassageScene s, NectarSurface surface, float t)
        {
            float c = (t - s.At.Rise + 0.015f) / 0.30f;
            if (c <= 0f || c >= 1f)
            {
                return default;
            }

            float x = (NectarPassageScene.LandsShare - 0.01f) * s.Width, up = Out2(Clamp(c / 0.32f)) * (1f - In2(Span(c, 0.36f, 0.64f)));
            return new NectarPose(x, surface.MiddleAt(x) + 22f, Mix(0.66f, 1.12f, Out2(c)), 1.15f * up);
        }

        /// <summary>The nectar turning as it runs out: open arcs of light sweeping round on its surface, no eye in their middle (<see cref="BloomNectarPassageSheet.Whirl"/>), turned by the pose's turn, then laid flat by its scales.</summary>
        public static NectarPose Whirl(NectarPassageScene s, NectarSurface surface, float t)
        {
            float v = t - s.At.Drain;
            return v <= 0f ? default : new NectarPose(s.Width / 2f, surface.Level + 1f, 0.5f * s.Width / 480f * Mix(0.75f, 1.02f, Clamp(v / 0.3f)), surface.Open / 480f * 0.97f, (-640f * v) - 180f, Span(v, 0.02f, 0.14f));
        }

        // ---- In the nectar ----------------------------------------------------------------------------------------------------------

        /// <summary>The body of the nectar under the surface: how much its picture is stretched across and down to fill the page, and its sway.</summary>
        public static (float Wide, float Tall, float Sway) Body(NectarPassageScene s, float t) =>
            (Math.Max(1f, (s.Width + 60f) / (BloomNectarPassageSheet.BodyWidth * BloomNectarPassageSheet.BodyScale)),
                Math.Max(0.66f, (s.Height + 90f - s.Level) / (BloomNectarPassageSheet.BodyHeight * BloomNectarPassageSheet.BodyScale)), 16f * Sin(t * 1.25f));

        /// <summary>The net of light under the surface: how far it has drifted, and its alpha.</summary>
        public static (float Slide, float Alpha) Net(NectarPassageScene s, float t) => ((46f * t) + (12f * Sin(t * 2f)), 0.5f * Span(t, s.At.Rise + 0.05f, 0.2f));

        /// <summary>The rays of light that fall into the standing nectar.</summary>
        public const int Rays = 3;

        private static readonly float[] RayX = { 0.12f, 0.40f, 0.86f }, RayTurn = { 14f, 4f, -13f }, RayWide = { 1.15f, 1.5f, 1.35f };

        public static NectarPose Ray(NectarPassageScene s, NectarSurface surface, float t, int i)
        {
            float shine = Span(t, s.At.Full - 0.22f, 0.4f) * (1f - Span(t, s.At.Drain, 0.25f)), x = (RayX[i] * s.Width) + (20f * Sin((t * 1.2f) + (i * 2f)));
            return new NectarPose(x, surface.At(x) + 6f, RayWide[i], Math.Min(1f, (s.Height - s.Level) / 1250f), RayTurn[i] + (2f * Sin((t * 0.9f) + (i * 1.7f))), shine * (0.70f + (0.30f * Sin((t * (2.1f + (0.3f * i))) + (i * 2.4f)))));
        }

        /// <summary>The plumes of air the falling nectar drives under.</summary>
        public const int Plumes = 3;

        private static readonly float[] PlumeX = { -0.13f, -0.03f, 0.09f }, PlumeSize = { 0.8f, 1.1f, 1f };

        public static NectarPose Plume(NectarPassageScene s, NectarSurface surface, float t, int i)
        {
            float since = t - s.At.Rise, a = Span(since, 0.12f, 0.10f) * (1f - Span(since, 0.36f, 0.24f)), size = PlumeSize[i], x = ((NectarPassageScene.LandsShare + PlumeX[i]) * s.Width) + (10f * Sin((t * 14f) + (i * 3f)));
            return a <= 0f ? default : new NectarPose(x, surface.At(x) + 6f, size, size * Mix(0.7f, 1.05f, Span(since, 0f, 0.4f)), 0f, a);
        }

        /// <summary>The glints deep in the nectar.</summary>
        public const int Glints = 7;

        private static readonly float[] GlintAt = { -0.22f, -0.06f, 0.12f, 0.30f, 0.46f, 0.60f, 0.74f }, GlintX = { 0.10f, 0.90f, 0.36f, 0.93f, 0.62f, 0.12f, 0.84f },
            GlintY = { 0.36f, 0.58f, 0.80f, 0.20f, 0.56f, 0.62f, 0.90f }, GlintSize = { 1.25f, 1.1f, 1.3f, 1.2f, 1f, 1.3f, 1.2f };

        public static NectarPose Glint(NectarPassageScene s, NectarSurface surface, float t, int i)
        {
            float u = Span(t, s.At.Full + GlintAt[i], 0.42f), size = GlintSize[i] * Sin(Pi * u);
            return u <= 0f || u >= 1f ? default : new NectarPose(GlintX[i] * s.Width, Mix(s.Level + 60f, s.Height, GlintY[i]) + (t > s.At.Drain ? surface.Level - s.Level : 0f), size, size, 45f * u);
        }

        /// <summary>Bubble <paramref name="i"/>, rising round and round and gone at the surface.</summary>
        public static NectarPose Bubble(NectarPassageScene s, NectarSurface surface, float t, int i, bool near)
        {
            NectarBubble b = s.BubbleBits[i];
            float since = t - s.At.Rise;
            if (b.Near != near || since < 0.10f || t > s.At.Empty)
            {
                return default;
            }

            float span = s.Height - s.Level + 80f, way = (b.Phase * span) + (b.Speed * since) + (420f * Out2(Span(since, 0f, 0.7f)));
            float x = (b.Place * s.Width) + (b.Sway * Sin((t * b.Beat) + b.Turn)), y = s.Height + 60f - (way % span) + (t > s.At.Drain ? (surface.Level - s.Level) * 0.85f : 0f), under = y - surface.At(x);
            if (under < 8f)
            {
                return default;
            }

            float q = 0.05f * Sin((t * 11f) + b.Turn), size = b.Size * Clamp(under / 60f) * Clamp((since - 0.10f) / 0.2f);
            return new NectarPose(x, y, size * (1f + q), size * (1f - q));
        }

        // The floating fruit: across the page, down the room under the sign, size, turn and spin of the solved row's own (which of them a
        // row of three, four and five takes), and of the ones far down in it (the first two beside the sign). All of them whole on the page.
        private static readonly float[] NearX = { 0.19f, 0.81f, 0.50f, 0.27f, 0.74f }, NearY = { 0.24f, 0.27f, 0.38f, 0.72f, 0.75f }, NearSize = { 0.94f, 0.98f, 0.84f, 0.86f, 0.92f }, NearTurn = { -14f, 12f, 24f, -30f, 16f }, NearSpin = { 20f, -22f, 20f, -18f, 24f };

        private static readonly int[] RowOfThree = { 0, 1, 2 }, RowOfFour = { 0, 4, 3, 1 }, RowOfFive = { 0, 3, 2, 4, 1 };

        private static readonly float[] FarX = { 0.112f, 0.888f, 0.42f, 0.125f, 0.875f, 0.52f }, FarY = { -30f, 150f, 0.57f, 0.50f, 0.52f, 0.88f }, FarSize = { 0.80f, 0.74f, 0.70f, 0.84f, 0.88f, 0.62f }, FarTurn = { 20f, -30f, 10f, 60f, -14f, 40f }, FarSpin = { 18f, -16f, 14f, -15f, 16f, -14f };

        /// <summary>The side of a floating ingredient's picture (reference units) at its size 1.</summary>
        private const float FruitSize = 236f;

        /// <summary>
        /// Ingredient <paramref name="i"/> of the solved row: under the nectar on its place at first (from where the surface has reached the
        /// place's foot), then lifted off it and floating; its picture's side is its scale (reference units).
        /// </summary>
        public static NectarPose RowFruit(NectarPassageScene s, NectarSurface surface, float t, int i)
        {
            NectarRowPiece piece = s.Row[i];
            if (t < piece.LiftAt)
            {
                return surface.At(piece.X) < piece.Y + (0.5f * piece.Size) ? new NectarPose(piece.X, piece.Y, piece.Size, piece.Size) : default;
            }

            int[] spots = s.Row.Length <= 3 ? RowOfThree : s.Row.Length == 4 ? RowOfFour : RowOfFive;
            int spot = spots[i % spots.Length];
            float u = Smooth(Span(t, piece.LiftAt, 0.62f)), grown = Out2(Span(t, piece.LiftAt, 0.62f));
            (float x, float y, float turn) = Drift(s, surface, t, Mix(piece.X, NearX[spot] * s.Width, u), Mix(piece.Y, Mix(s.UnderSign, s.Bed, NearY[spot]), u), i, NearSpin[spot], Span(t, piece.LiftAt, 0.3f));
            float size = Mix(piece.Size, FruitSize * NearSize[spot] * s.Fruit, grown);
            return new NectarPose(x, Math.Max(y, surface.At(x) + (size * NectarPassageScene.LiftShare)), size, size, (NearTurn[spot] + turn) * grown);
        }

        /// <summary>How much of its place's green tile still shows under it in the nectar: whole until it lifts off, then fading.</summary>
        public static float RowTile(NectarPassageScene s, float t, int i) => 1f - Span(t, s.Row[i].LiftAt, 0.10f);

        /// <summary>The ones far down in it (<see cref="BloomNectarPassageSheet.Far"/>), hazy behind everything.</summary>
        public const int FarFruit = 6;

        public static NectarPose DeepFruit(NectarPassageScene s, NectarSurface surface, float t, int i)
        {
            float u = Span(t, s.At.Rise + 0.12f + (0.02f * i), 0.60f);
            if (u <= 0f)
            {
                return default;
            }

            float home = i < 2 ? s.SignY + FarY[i] : Mix(s.UnderSign, s.Bed, FarY[i]), size = FarSize[i] * s.Fruit;
            (float x, float y, float turn) = Drift(s, surface, t, FarX[i] * s.Width, home + (560f * (1f - Out3(u))), i + 7, FarSpin[i]);
            return new NectarPose(x, y, size, size, FarTurn[i] + turn, Clamp((y - surface.At(x) - 70f) / 80f));
        }

        /// <summary>Which ingredient of the solved recipe the deep one is.</summary>
        public static NectarIngredient DeepKind(NectarPassageScene s, int i) => s.Deep[i % s.Deep.Count];

        /// <summary>Something floating: it bobs and sways about its place (as far as it is <paramref name="loose"/>); as the nectar runs out it sinks with it and is drawn toward its middle.</summary>
        private static (float X, float Y, float Turn) Drift(NectarPassageScene s, NectarSurface surface, float t, float x, float y, int i, float spin, float loose = 1f)
        {
            float px = x + (13f * loose * Sin((t * 1.5f) + (i * 1.3f))), py = y + (16f * loose * Sin((t * 1.9f) + (i * 2.1f))), turn = spin * Sin((t * 1.25f) + i);
            if (t > s.At.Drain)
            {
                float g = Span(t, s.At.Drain, NectarMoments.DrainFor);
                py += ((surface.Level - s.Level) * Mix(1f, 0.80f, Clamp((y - s.Level) / (s.Height - s.Level)))) + (40f * g);
                px = Mix(px, s.Width / 2f, 0.46f * Smooth(Clamp(g * 1.2f)));
                turn += (spin > 0f ? 150f : -150f) * In2(g);
            }

            return (px, py, turn);
        }

        /// <summary>The foam along the surface, there from the flood's first moment: how far it has drifted, how it breathes, and its alpha.</summary>
        public static (float Slide, float Tall, float Alpha) Foam(NectarPassageScene s, float t) => ((t * 34f) + 150f, 1f + (0.05f * Sin(t * 6.2f)), t >= s.At.Rise ? 1f : 0f);
    }
}
