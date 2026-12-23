using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The page a passage plays on (<see cref="SlingshotPassage"/>), from its regions: where the target hangs and how big it is, the checkpoint the
    /// won rewards fly into, the pouch Twig's acorn leaves. In the page's pixels, so nothing in the passage knows the screen's size.
    /// </summary>
    public sealed class SlingshotPassageScene
    {
        /// <summary>From the target's middle (px of a 1080 px page): its sign's middle, how far aside its ropes hang, its highest point and its lowest; and how far over it the ropes' far ends are.</summary>
        public const float SignY = -452f, RopeX = 330f, TopY = -548f, FootY = 490f, RopesFar = 2200f;

        /// <summary>
        /// The scene on a page <paramref name="width"/> px wide with <paramref name="u"/> px a reference unit; <paramref name="spotX"/>,
        /// <paramref name="spotY"/> and <paramref name="spotSize"/> are the checkpoint's middle and its icon's side, and the pouch is
        /// <see cref="SlingshotPhysicsLook.ReleasePouch"/>.
        /// </summary>
        public SlingshotPassageScene(SlingshotRegions r, float width, float u, float spotX, float spotY, float spotSize, (float X, float Y) pouch)
        {
            U = u;
            (SpotX, SpotY, SpotSize) = (spotX, spotY, spotSize);
            (PouchX, PouchY) = pouch;
            // Between the timer and Twig's fork, as big as there is room for: on a phone as it was made, on a short page or a tablet smaller.
            float top = r.Timer.Bottom, fork = SlingshotPhysicsLook.Floor(r) - (ForkCells * r.Cell * SlingshotPhysicsLook.PageScale), room = fork - top;
            float side = Math.Min(r.Bar.Width + (24f * u), width) / 1080f;
            K = Math.Min(Math.Min(u, side), (room - (84f * u)) / (FootY - TopY));
            X = r.Bar.CenterX;
            Y = top + ((room - (K * (FootY - TopY))) * 0.46f) - (TopY * K);
            Away = Y + ((FootY + 20f) * K);
            // The ropes pass the header beside the logo and before the first checkpoint; where they would lie over either they hang behind it.
            ProgressBarParts bar = ProgressBarLook.Parts(r.Bar);
            RopesInFront = X - ((RopeX - 17f) * K) < Math.Min(bar.X(1f / 3f) - (bar.Checkpoint / 2f), r.Title.Left);
            Wide = Math.Max(1f, width / (1080f * K));
        }

        /// <summary>How high Twig's fork stands over the page's bottom line, in cells of what stands there.</summary>
        private const float ForkCells = 2.8f;

        /// <summary>The page's pixels a reference unit.</summary>
        public float U { get; }

        /// <summary>The target's size: the page's pixels a pixel of its pictures at their own scale.</summary>
        public float K { get; }

        /// <summary>The target's middle at rest.</summary>
        public float X { get; }

        public float Y { get; }

        /// <summary>How far up the target waits before it falls (px): all of it over the screen.</summary>
        public float Away { get; }

        /// <summary>Whether the ropes hang in front of the header, as the target falls; else behind it.</summary>
        public bool RopesInFront { get; }

        /// <summary>How much faster the broken pieces fly on a page wider than the target is made for.</summary>
        public float Wide { get; }

        public float SpotX { get; }

        public float SpotY { get; }

        public float SpotSize { get; }

        public float PouchX { get; }

        public float PouchY { get; }
    }

    public static partial class SlingshotPassage
    {
        /// <summary>How the target hangs at a moment: falling, caught by its ropes in a damped bounce, then only swaying.</summary>
        public static SlingshotPassageHang Hang(SlingshotPassageScene s, SlingshotPassageTimes times, float p)
        {
            float u = Span(p, times.FallAt, FallFor), t = p - times.CatchAt;
            return t <= 0f
                ? new SlingshotPassageHang(-s.Away * (1f - Pow(u, 1.9f)), -0.5f * (1f - u), 2f * (1f - u), 0.045f * u)
                : new SlingshotPassageHang(Ring(t, 100f, 12.5f, 21.5f) * s.K, Ring(t, 0.50f, 5.5f, 8.2f) + (0.05f * Sin(t * 3.1f) * Clamp(t * 2f)), Ring(t, 2.3f, 7.5f, 13f), Ring(t, 0.05f, 14f, 30f, 1.57f));
        }

        /// <summary>Whether the whole target is on the page at <paramref name="p"/>.</summary>
        public static bool Hangs(SlingshotPassageTimes times, float p) => p >= times.FallAt && p < times.BurstAt;

        /// <summary>A point that hangs on the ropes (px of the target, from its middle) on the page.</summary>
        public static (float X, float Y) OnRopes(SlingshotPassageScene s, in SlingshotPassageHang h, float x, float y)
        {
            float a = Radians(h.Sway), c = Cos(a), n = Sin(a), far = SlingshotPassageScene.RopesFar, px = x * s.K, py = (y + far) * s.K;
            return (s.X + (c * px) - (n * py), s.Y - (far * s.K) + (n * px) + (c * py) + h.Drop);
        }

        /// <summary>A point of the round boards (px of the target, from their middle) on the page: they hang under the sign and swing a little on their own.</summary>
        public static (float X, float Y) Boards(SlingshotPassageScene s, in SlingshotPassageHang h, float x, float y)
        {
            (float ox, float oy) = OnRopes(s, h, 0f, SlingshotPassageScene.SignY);
            float a = Radians(h.Turn), c = Cos(a), n = Sin(a), px = x * s.K * (1f - (h.Stretch * 0.6f)), py = (y - SlingshotPassageScene.SignY) * s.K * (1f + h.Stretch);
            return (ox + (c * px) - (n * py), oy + (n * px) + (c * py));
        }

        /// <summary>The blow pressing the boards in before they burst.</summary>
        private static float Press(SlingshotPassageTimes times, float p) => p <= times.HitAt ? 1f : 1f - (0.045f * Sin(Pi * 0.5f * Clamp((p - times.HitAt) / 0.035f)));

        /// <summary>The round boards (<see cref="SlingshotPassageSheet.Target"/>).</summary>
        public static SlingshotPassagePose Target(SlingshotPassageScene s, SlingshotPassageTimes times, float p)
        {
            if (!Hangs(times, p))
            {
                return default;
            }

            SlingshotPassageHang h = Hang(s, times, p);
            (float x, float y) = Boards(s, h, SlingshotPassageSheet.Target.X, SlingshotPassageSheet.Target.Y);
            float press = Press(times, p) * s.K;
            return new SlingshotPassagePose(x, y, press * (1f - (h.Stretch * 0.6f)), press * (1f + h.Stretch), h.Turn);
        }

        /// <summary>The board in the target's middle, turning over about its level axis, top to bottom: with the next rewards until <paramref name="eye"/> is true, then the red and yellow eye.</summary>
        public static SlingshotPassagePose Middle(SlingshotPassageScene s, SlingshotPassageTimes times, float p, out bool eye)
        {
            eye = false;
            if (!Hangs(times, p))
            {
                return default;
            }

            SlingshotPassageHang h = Hang(s, times, p);
            (float x, float y) = Boards(s, h, 0f, 0f);
            float u = Span(p, times.FlipAt, FlipFor), w = Cos(Pi * Smooth(u)), press = Press(times, p);
            float k = (1f + (0.06f * Sin(Pi * u)) + Ring(p - times.FlipAt - FlipFor, 0.045f, 16f, 45f, 1.57f)) * press * press * s.K;
            eye = w <= 0f;
            return new SlingshotPassagePose(x, y, k * (1f - (h.Stretch * 0.6f)), k * (1f + h.Stretch) * Math.Max(Math.Abs(w), 0.05f), h.Turn);
        }

        /// <summary>Under the words on the middle board, "Next reward" and its rewards' middle (px of the target, from its middle), the words' letters' height and how wide they may be.</summary>
        public const float WordsY = -144f, WordsLetters = 86f, WordsWidest = 452f, RewardsY = 72f;

        /// <summary>The sign's words ("Table 2") from its middle, their letters' height and how wide they may be; how wide its picture is.</summary>
        public const float SignWordsY = -4f, SignLetters = 116f, SignWidest = 560f, SignWidth = 790f;

        /// <summary>The gap between two words, a share of their letters' height: their thick outlines would close a space of its own.</summary>
        public const float WordGap = 0.29f;

        /// <summary>The next rewards on the middle board: their scale across and down (bouncing as the ropes catch it, nodding with their checkpoint) and their turn.</summary>
        public static (float X, float Y, float Turn) Reward(SlingshotPassageTimes times, float p)
        {
            float t = p - times.CatchAt, b = t > 0f ? Ring(t, 0.13f, 11f, 26f, 1.57f) : -0.05f * Span(p, times.FallAt, FallFor), nod = 1f + Ring(p - times.FlipAt + 0.06f, 0.10f, 8f, 22f);
            return ((1f + (b * 0.6f)) * nod, (1f - b) * nod, Ring(t, 4f, 8f, 19f));
        }

        /// <summary>The glints on the board's ring while it is read, one after another.</summary>
        public const int BoardGlints = 3;

        public static SlingshotPassagePose BoardGlint(SlingshotPassageScene s, SlingshotPassageTimes times, float p, int i)
        {
            float v = (p - times.CatchAt - (i == 0 ? 0.14f : i == 1 ? 0.38f : 0.60f)) / 0.36f;
            if (v <= 0f || v >= 1f || p >= times.FlipAt)
            {
                return default;
            }

            (float x, float y) = Boards(s, Hang(s, times, p), i == 0 ? 300f : i == 1 ? -262f : 236f, i == 0 ? -72f : i == 1 ? 150f : 206f);
            return Glint(x, y, (i == 0 ? 0.52f : i == 1 ? 0.46f : 0.50f) * Sin(Pi * v) * s.K, 50f * v);
        }

        /// <summary>The target's soft shade on the scene behind it.</summary>
        public static SlingshotPassagePose Shade(SlingshotPassageScene s, SlingshotPassageTimes times, float p)
        {
            if (p < times.FallAt || p >= times.BurstAt + 0.06f)
            {
                return default;
            }

            (float x, float y) = Boards(s, Hang(s, times, p), 0f, 0f);
            float near = Span(p, times.FallAt + 0.08f, FallFor - 0.08f) * (1f - Span(p, times.HitAt + 0.02f, 0.09f));
            return new SlingshotPassagePose(x + (16f * s.K), y + (44f * s.K), 0.925f * s.K, 0.925f * s.K, 0f, 0.30f * near);
        }

        /// <summary>The sign and its ropes after the blow: freed of the target's weight they spring up over the header and away (px up, and degrees); at rest before it.</summary>
        private static (float Lift, float Turn) Freed(SlingshotPassageScene s, SlingshotPassageTimes times, float p)
        {
            float f = Math.Max(0f, p - times.BurstAt);
            return (((2300f * f) + (9500f * f * f)) * s.K, -6f * Sin(Math.Min(1f, f / 0.3f) * 2.4f));
        }

        /// <summary>The sign over the target: the owner's flowered plank, on its way down with the target, hanging, then springing up.</summary>
        public static SlingshotPassagePose Sign(SlingshotPassageScene s, SlingshotPassageTimes times, float p)
        {
            (float lift, float turn) = Freed(s, times, p);
            if (p < times.FallAt || lift >= s.Y + (120f * s.K))
            {
                return default;
            }

            SlingshotPassageHang h = Hang(s, times, p);
            (float x, float y) = OnRopes(s, h, 0f, SlingshotPassageScene.SignY);
            return new SlingshotPassagePose(x, y - lift, s.K, s.K, h.Sway + turn);
        }

        /// <summary>The lower end of a rope (<paramref name="side"/> −1 the left one, 1 the right one), behind the sign's leaves; the ropes go up from there past the screen's top.</summary>
        public static SlingshotPassagePose Rope(SlingshotPassageScene s, SlingshotPassageTimes times, float p, int side)
        {
            SlingshotPassagePose sign = Sign(s, times, p);
            if (!sign.Shows)
            {
                return default;
            }

            float a = Radians(sign.Turn), aside = side * SlingshotPassageScene.RopeX * s.K;
            return new SlingshotPassagePose(sign.X + (Cos(a) * aside), sign.Y + (Sin(a) * aside) + (6f * s.K), s.K, s.K, Hang(s, times, p).Sway);
        }

        // ---- It breaks: aside and down -----------------------------------------------------------------------------------------

        /// <summary>The way each piece flies (degrees: 0 right, 90 down), how fast (px a second), its turn (degrees a second) and how much it grows: the target's eight boards in the order they are drawn, then the two halves of its eye.</summary>
        private static readonly (int Piece, float Way, float Speed, float Spin, float Grow)[] Broken =
        {
            (0, 171f, 3300f, -190f, 0.15f), (7, 9f, 3300f, 200f, 0.15f), (1, 203f, 3500f, -430f, 0.2f), (5, 340f, 3500f, 400f, 0.2f), (3, 318f, 3300f, 460f, 0.2f),
            (2, 137f, 3500f, 340f, 0.3f), (6, 44f, 3500f, -350f, 0.3f), (4, 96f, 3900f, -230f, 0.3f), (0, 158f, 3300f, -260f, 0.3f), (1, 24f, 3300f, 280f, 0.3f),
        };

        /// <summary>How many boards fly behind the sign, and how many pieces in all: the eye's halves fly over it.</summary>
        public const int BrokenBoards = 8, BrokenPieces = 10;

        /// <summary>Broken piece <paramref name="i"/>'s picture.</summary>
        public static SlingshotPassageCell BrokenCell(int i) => i < BrokenBoards ? SlingshotPassageSheet.Pieces[Broken[i].Piece] : SlingshotPassageSheet.Halves[Broken[i].Piece];

        /// <summary>Whether the pieces of the target are flying.</summary>
        public static bool Bursts(SlingshotPassageTimes times, float p) => p >= times.BurstAt && p < times.TapsAt;

        /// <summary>Broken piece <paramref name="i"/>: thrown aside or down from its place in the target, out of the page before the next table takes taps.</summary>
        public static SlingshotPassagePose BrokenPiece(SlingshotPassageScene s, SlingshotPassageTimes times, float p, int i)
        {
            if (!Bursts(times, p))
            {
                return default;
            }

            float f = p - times.BurstAt, g = f * (1f + (0.22f * Clamp(f / 0.08f))) / 1.22f, a = Radians(Broken[i].Way), far = (Broken[i].Speed * s.Wide * g) + (26f * Clamp(f / 0.02f));
            SlingshotPassageHang h = Hang(s, times, p);
            SlingshotPassageCell cell = BrokenCell(i);
            (float x, float y) = Boards(s, h, 0f, 0f);
            float grown = s.K * (1f + (Broken[i].Grow * f * 1.6f));
            return new SlingshotPassagePose(x + ((cell.X + (Cos(a) * far)) * s.K), y + ((cell.Y + (Sin(a) * far) + (2700f * f * f)) * s.K), grown, grown, h.Turn + (Broken[i].Spin * f), Gone(times, p));
        }

        /// <summary>The splinters, and the puffs of dust from the joints.</summary>
        public const int Splinters = 10, BurstPuffs = 4;

        public static SlingshotPassagePose Splinter(SlingshotPassageScene s, SlingshotPassageTimes times, float p, int i)
        {
            float f = p - times.BurstAt, life = Random(i, 33, 0.28f, 0.38f), u = f / life;
            if (u <= 0f || u >= 1f)
            {
                return default;
            }

            float a = Radians(i % 2 == 0 ? Random(i, 31, -30f, 60f) : Random(i, 31, 120f, 210f)), v = Random(i, 32, 1300f, 2600f) * s.Wide * f;
            (float x, float y) = Boards(s, Hang(s, times, p), 0f, 0f);
            float size = Random(i, 34, 0.8f, 1.35f) * s.K * (1f - In2(Span(u, 0.7f, 0.3f)));
            return new SlingshotPassagePose(x + (Cos(a) * (100f + v) * s.K), y + (((Sin(a) * (90f + v)) - (300f * f) + (2700f * f * f)) * s.K), size, size, (a * 57f) + (Random(i, 35, -700f, 700f) * f));
        }

        public static SlingshotPassagePose BurstPuff(SlingshotPassageScene s, SlingshotPassageTimes times, float p, int i)
        {
            float a = (i * Pi / 2f) + 0.5f, u = (p - times.BurstAt - (0.012f * (i % 3))) / 0.30f;
            if (u <= 0f || u >= 1f)
            {
                return default;
            }

            (float x, float y) = Boards(s, Hang(s, times, p), 0f, 0f);
            float size = Mix(0.8f, 1.9f, Out2(u)) * s.K;
            return new SlingshotPassagePose(x + (Cos(a) * Mix(110f, 430f, Out3(u)) * s.K), y + (((Sin(a) * Mix(90f, 330f, Out3(u))) + (40f * u)) * s.K), size, size, 30f * u, 0.60f * Pow(1f - u, 1.8f));
        }

        /// <summary>The cracks that run through the boards from the blow until they burst.</summary>
        public static SlingshotPassagePose Cracks(SlingshotPassageScene s, SlingshotPassageTimes times, float p)
        {
            if (p <= times.HitAt || p >= times.BurstAt)
            {
                return default;
            }

            (float x, float y) = Boards(s, Hang(s, times, p), 0f, 0f);
            float size = Mix(0.62f, 1.12f, Out2(Clamp((p - times.HitAt) / 0.05f))) * s.K;
            return new SlingshotPassagePose(x, y, size, size, 0f, 0.95f);
        }

        /// <summary>The blow's light: a glow and a star of rays, gone in a seventh of a second.</summary>
        public static (SlingshotPassagePose Glow, SlingshotPassagePose Star) Blow(SlingshotPassageScene s, SlingshotPassageTimes times, float p)
        {
            float u = (p - times.HitAt) / 0.15f;
            if (u < 0f || u >= 1f)
            {
                return default;
            }

            (float x, float y) = Boards(s, Hang(s, times, p), 0f, 0f);
            float glow = Mix(2f, 3.7f, Out2(u)) * s.K, star = Mix(0.42f, 1.15f, Out3(Math.Min(1f, u * 1.8f))) * s.K;
            return (new SlingshotPassagePose(x, y, glow, glow, 0f, 0.85f * (1f - u)), new SlingshotPassagePose(x, y, star, star, Mix(-8f, 6f, u), 1f - In2(Span(u, 0.40f, 0.60f))));
        }
    }
}
