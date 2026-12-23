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
        /// <paramref name="spotY"/> and <paramref name="spotSize"/> are the checkpoint's middle and its icon's side, and <paramref name="pouch"/> is
        /// where Twig's acorn leaves (<see cref="SlingshotPassage.Pouch"/>).
        /// </summary>
        public SlingshotPassageScene(SlingshotRegions r, float width, float u, float spotX, float spotY, float spotSize, (float X, float Y, float Size) pouch)
        {
            U = u;
            (SpotX, SpotY, SpotSize) = (spotX, spotY, spotSize);
            (PouchX, PouchY, PouchAcorn) = pouch;
            // Between the timer and Twig's fork, as big as there is room for: on a phone as it was made, on a short page or a tablet smaller.
            float top = r.Timer.Bottom, fork = SlingshotPhysicsLook.Floor(r) - (ForkCells * r.Cell * SlingshotPhysicsLook.PageScale), room = fork - top;
            float side = Math.Min(r.Bar.Width + (24f * u), width) / 1080f;
            K = Math.Min(Math.Min(u, side), (room - (84f * u)) / (FootY - TopY));
            X = r.Bar.CenterX;
            Y = top + ((room - (K * (FootY - TopY))) * 0.46f) - (TopY * K);
            Away = Y + ((FootY + 20f) * K);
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

        /// <summary>How much faster the broken pieces fly on a page wider than the target is made for.</summary>
        public float Wide { get; }

        public float SpotX { get; }

        public float SpotY { get; }

        public float SpotSize { get; }

        public float PouchX { get; }

        public float PouchY { get; }

        /// <summary>How big the acorn's picture is as it leaves the pouch (px).</summary>
        public float PouchAcorn { get; }
    }

    public static partial class SlingshotPassage
    {
        /// <summary>
        /// How the target hangs at a moment: falling, caught by its ropes in a damped bounce, then swaying like a heavy board on long ropes until it is
        /// hit (it never hangs still: the owner's word of 2026-12-23 on a "halt for a split second"), and then knocked back: it tips away from its upper edge and
        /// swings aside, and bursts while it still does.
        /// </summary>
        public static SlingshotPassageHang Hang(SlingshotPassageScene s, SlingshotPassageTimes times, float p)
        {
            float u = Span(p, times.FallAt, FallFor), t = p - times.CatchAt;
            if (t <= 0f)
            {
                return new SlingshotPassageHang(-s.Away * (1f - Pow(u, 1.9f)), -0.5f * (1f - u), 2f * (1f - u), 0.045f * u);
            }

            float swing = 2f * Pi * t / SwayFor, into = Smooth(Clamp(t / 0.35f)), back = Out2(Span(p, times.HitAt, KnockFor));
            return new SlingshotPassageHang((Ring(t, 100f, 12.5f, 21.5f) + (3f * into * Sin((2f * swing) - 1.4f))) * s.K, Ring(t, 0.50f, 5.5f, 8.2f) + (0.24f * into * Sin(swing)) + (0.20f * back), Ring(t, 2.3f, 7.5f, 13f) + (1.05f * into * Sin(swing - 1.1f)) - (6f * back),
                Ring(t, 0.05f, 14f, 30f, 1.57f), 0.13f * back);
        }

        /// <summary>One swing of the hanging target, there and back (seconds). It rides up and down a little twice in each, fastest where it turns back, so there is no moment it stands still.</summary>
        private const float SwayFor = 1.3f;

        /// <summary>How long the blow would take to swing it all the way back (seconds): it bursts before.</summary>
        private const float KnockFor = 0.09f;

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
            float a = Radians(h.Turn), c = Cos(a), n = Sin(a), px = x * s.K * (1f - (h.Stretch * 0.6f)), py = (y - SlingshotPassageScene.SignY) * s.K * (1f + h.Stretch) * (1f - h.Tip);
            return (ox + (c * px) - (n * py), oy + (n * px) + (c * py));
        }

        /// <summary>The round boards (<see cref="SlingshotPassageSheet.Target"/>).</summary>
        public static SlingshotPassagePose Target(SlingshotPassageScene s, SlingshotPassageTimes times, float p)
        {
            if (!Hangs(times, p))
            {
                return default;
            }

            SlingshotPassageHang h = Hang(s, times, p);
            (float x, float y) = Boards(s, h, SlingshotPassageSheet.Target.X, SlingshotPassageSheet.Target.Y);
            return new SlingshotPassagePose(x, y, s.K * (1f - (h.Stretch * 0.6f)), s.K * (1f + h.Stretch) * (1f - h.Tip), h.Turn);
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
            float u = Span(p, times.FlipAt, FlipFor), w = Cos(Pi * Smooth(u)), half = Body(times, p) * 0.5f * s.K, a = Radians(h.Turn);
            float k = (1f + (0.06f * Sin(Pi * u)) + Ring(p - times.FlipAt - FlipFor, 0.045f, 16f, 45f, 1.57f)) * s.K;
            eye = w <= 0f;
            return new SlingshotPassagePose(x + (Sin(a) * half), y - (Cos(a) * half), k * (1f - (h.Stretch * 0.6f)), k * (1f + h.Stretch) * (1f - h.Tip) * Math.Max(Math.Abs(w), 0.02f), h.Turn);
        }

        /// <summary>How thick the middle board is (px of the target).</summary>
        private const float Thick = 40f;

        /// <summary>
        /// How much of the turning middle board's wooden edge shows, and on which side of its face (px of the target: above it below 0, under it over 0; 0 while it lies
        /// flat): its face nods down, so the edge is over it, and the eye comes up from below with the edge under it.
        /// </summary>
        public static float Body(SlingshotPassageTimes times, float p)
        {
            float angle = Pi * Smooth(Span(p, times.FlipAt, FlipFor));
            return Thick * Sin(angle) * (Cos(angle) > 0f ? -1f : 1f);
        }

        /// <summary>The turning middle board's shadow on the planks behind it, a little under it: narrow as the board stands on its edge.</summary>
        public static SlingshotPassagePose MiddleShade(SlingshotPassageScene s, SlingshotPassageTimes times, float p)
        {
            float off = Sin(Pi * Smooth(Span(p, times.FlipAt, FlipFor)));
            SlingshotPassagePose middle = Middle(s, times, p, out _);
            const float Wide = SlingshotPassageSheet.Rim * 2.3f / 1024f;
            return off < 0.01f ? default : new SlingshotPassagePose(middle.X + (14f * off * s.K), middle.Y + (46f * off * s.K), Wide * middle.ScaleX, Wide * ((middle.ScaleY * 0.94f) + (0.16f * s.K)), middle.Turn, 0.62f * Math.Min(1f, off * 1.6f));
        }

        /// <summary>
        /// "Next reward" on the middle board over <paramref name="count"/> rewards: its middle (px of the target, from its middle), its letters' height and how
        /// wide it may be; smaller and higher over two rows of them, which need the room.
        /// </summary>
        public static (float Y, float Letters, float Widest) Words(int count) => count > 3 ? (-191f, 60f, 372f) : (-144f, 86f, 452f);

        /// <summary>The middle of the next rewards on the middle board, under those words.</summary>
        public static float RewardsY(int count) => count > 2 ? 50f : 72f;

        /// <summary>The sign's words ("Table 2") from its middle, their letters' height and how wide they may be; how wide its picture is.</summary>
        public const float SignWordsY = -4f, SignLetters = 116f, SignWidest = 560f, SignWidth = 790f;

        /// <summary>The gap between two words, a share of their letters' height: their thick outlines would close a space of its own.</summary>
        public const float WordGap = 0.29f;

        /// <summary>The next rewards on the middle board: their scale across and down (bouncing as the ropes catch it) and their turn.</summary>
        public static (float X, float Y, float Turn) Reward(SlingshotPassageTimes times, float p)
        {
            float t = p - times.CatchAt, b = t > 0f ? Ring(t, 0.13f, 11f, 26f, 1.57f) : -0.05f * Span(p, times.FallAt, FallFor);
            return (1f + (b * 0.6f), 1f - b, Ring(t, 4f, 8f, 19f));
        }

        /// <summary>The glints on the board's ring while it is read, one after another, for as long as it hangs (more for more rewards).</summary>
        public const int BoardGlints = 6;

        /// <summary>Where on the ring they come, one place after another (px of the target, from its middle).</summary>
        private static readonly (float X, float Y)[] GlintsAt = { (300f, -72f), (-262f, 150f), (236f, 206f), (-296f, -88f), (96f, 294f), (278f, -140f) };

        public static SlingshotPassagePose BoardGlint(SlingshotPassageScene s, SlingshotPassageTimes times, float p, int i)
        {
            const float For = 0.30f;
            float from = times.CatchAt + 0.12f + (0.155f * i), v = (p - from) / For;
            if (v <= 0f || v >= 1f || from + For > times.FlipAt + 0.02f)
            {
                return default;
            }

            (float x, float y) = Boards(s, Hang(s, times, p), GlintsAt[i].X, GlintsAt[i].Y);
            return Glint(x, y, (i % 2 == 0 ? 0.52f : 0.46f) * Sin(Pi * v) * s.K, 50f * v);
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
            (2, 137f, 3500f, 340f, 0.3f), (6, 44f, 3500f, -350f, 0.3f), (4, 38f, 3900f, -230f, 0.3f), (0, 158f, 3300f, -260f, 0.3f), (1, 24f, 3300f, 280f, 0.3f),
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

            // From where the boards were knocked back to, no longer tipped once they fly.
            float f = p - times.BurstAt, g = f * (1f + (0.22f * Clamp(f / 0.08f))) / 1.22f, a = Radians(Broken[i].Way), far = (Broken[i].Speed * s.Wide * g) + (26f * Clamp(f / 0.02f));
            SlingshotPassageHang h = Hang(s, times, times.BurstAt);
            SlingshotPassageCell cell = BrokenCell(i);
            (float x, float y) = Boards(s, h, cell.X, cell.Y);
            float grown = s.K * (1f + (Broken[i].Grow * f * 1.6f)), tip = h.Tip * (1f - Out2(Clamp(f / 0.05f)));
            return new SlingshotPassagePose(x + (Cos(a) * far * s.K), y + (((Sin(a) * far) + (2700f * f * f)) * s.K), grown, grown * (1f - tip), h.Turn + (Broken[i].Spin * f), Gone(times, p));
        }

        /// <summary>The splinters: the first few fly from where the acorn strikes, the others as the target bursts; and the puffs of dust from the joints.</summary>
        public const int Splinters = 14, Struck = 4, BurstPuffs = 4;

        public static SlingshotPassagePose Splinter(SlingshotPassageScene s, SlingshotPassageTimes times, float p, int i)
        {
            bool struck = i < Struck;
            float f = p - (struck ? times.HitAt : times.BurstAt), life = struck ? 0.24f : Random(i, 33, 0.28f, 0.38f), u = f / life;
            if (u <= 0f || u >= 1f)
            {
                return default;
            }

            float a = Radians(struck ? -25f - (43f * i) : i % 2 == 0 ? Random(i, 31, -30f, 60f) : Random(i, 31, 120f, 210f)), v = Random(i, 32, struck ? 900f : 1300f, struck ? 1500f : 2600f) * s.Wide * f, from = struck ? 30f : 100f;
            (float x, float y) = Boards(s, Hang(s, times, struck ? p : times.BurstAt), 0f, 0f);
            float size = Random(i, 34, 0.8f, 1.35f) * (struck ? 0.55f : 1f) * s.K * (1f - In2(Span(u, 0.7f, 0.3f)));
            return new SlingshotPassagePose(x + (Cos(a) * (from + v) * s.K), y + (((Sin(a) * ((from * 0.9f) + v)) - (300f * f) + (2700f * f * f)) * s.K), size, size, (a * 57f) + (Random(i, 35, -700f, 700f) * f));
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

        /// <summary>The split that runs both ways from where the acorn struck, along the line the middle board breaks along, until they burst.</summary>
        public static SlingshotPassagePose Cracks(SlingshotPassageScene s, SlingshotPassageTimes times, float p)
        {
            if (p <= times.HitAt || p >= times.BurstAt)
            {
                return default;
            }

            SlingshotPassageHang h = Hang(s, times, p);
            (float x, float y) = Boards(s, h, 0f, 0f);
            float size = Mix(0.45f, 1f, Out2(Clamp((p - times.HitAt) / 0.04f))) * s.K;
            return new SlingshotPassagePose(x, y, size, size * (1f - h.Tip), h.Turn, 0.95f);
        }

        /// <summary>The blow: a small light and a puff of dust off where the acorn struck, gone in an eighth of a second. No star of rays there (the owner's word on the garden's hole).</summary>
        public static (SlingshotPassagePose Glow, SlingshotPassagePose Dust) Blow(SlingshotPassageScene s, SlingshotPassageTimes times, float p)
        {
            float u = (p - times.HitAt) / 0.12f;
            if (u < 0f || u >= 1f)
            {
                return default;
            }

            (float x, float y) = Boards(s, Hang(s, times, p), 0f, 0f);
            float glow = Mix(0.7f, 1.05f, Out2(u)) * s.K, dust = Mix(0.45f, 0.95f, Out2(u)) * s.K;
            return (new SlingshotPassagePose(x, y, glow, glow, 0f, 0.8f * (1f - u)), new SlingshotPassagePose(x + (30f * s.K), y - (34f * u * s.K), dust, dust, 20f * u, 0.8f * Pow(1f - u, 1.4f)));
        }
    }
}
