using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>A cell of the passage's pictures (<see cref="SlingshotPassageSheet"/>): which of them, its box there, how many pixels of a 1080 px page one of its own is, and where its middle stands from the target's middle.</summary>
    public readonly struct SlingshotPassageCell
    {
        public SlingshotPassageCell(int picture, Box source, float scale, float x, float y)
        {
            Picture = picture;
            Source = source;
            Scale = scale;
            X = x;
            Y = y;
        }

        public int Picture { get; }

        public Box Source { get; }

        public float Scale { get; }

        public float X { get; }

        public float Y { get; }
    }

    /// <summary>A picture of the passage at a moment: where its middle stands on the page (px), its scale across and down, its turn (degrees clockwise) and its alpha.</summary>
    public readonly struct SlingshotPassagePose
    {
        public SlingshotPassagePose(float x, float y, float scaleX, float scaleY, float turn = 0f, float alpha = 1f)
        {
            X = x;
            Y = y;
            ScaleX = scaleX;
            ScaleY = scaleY;
            Turn = turn;
            Alpha = alpha;
        }

        public float X { get; }

        public float Y { get; }

        public float ScaleX { get; }

        public float ScaleY { get; }

        public float Turn { get; }

        public float Alpha { get; }

        /// <summary>Whether anything of it is to be drawn.</summary>
        public bool Shows => Alpha > 0.004f && Math.Abs(ScaleX) > 0.003f && Math.Abs(ScaleY) > 0.003f;
    }

    /// <summary>
    /// The moments of one passage, in seconds after its first motion (<see cref="SlingshotPassage.Hold"/> after it began). A table that gives several
    /// rewards sends them off one after another, five frames apart, and everything after them comes that much later; several next rewards leave the
    /// target one by one before it turns.
    /// </summary>
    public sealed class SlingshotPassageTimes
    {
        internal SlingshotPassageTimes(int won, int next)
        {
            Won = won;
            Next = next;
            Step = won < 2 ? 0f : 0.085f;

            // They spring out and stand at their full size to be seen, longer for more of them; the grass grows meanwhile.
            LeapAt = (won < 2 ? 0.17f : 0.15f) + 0.20f + (0.0375f * (won - 1));
            FirstLandAt = LeapAt + SlingshotPassage.FlightFor;
            LandAt = FirstLandAt + (Step * (won - 1));
            CheckAt = LandAt + 0.02f;
            StageTurnAt = LandAt + 0.04f;
            float gone = LeapAt + (Step * (won - 1));
            GrassAt = gone - 0.12f;
            SinkAt = GrassAt + SlingshotPassage.GrassFor;
            SunkAt = SinkAt + 0.35f;
            FallAt = LandAt - 0.10f;
            CatchAt = FallAt + SlingshotPassage.FallFor;
            ScrollAt = LandAt + 0.22f;
            RiseAt = SunkAt + 0.02f;
            RisenAt = RiseAt + 0.40f;
            LiftAt = CatchAt + (next < 2 ? 0.61f : 0.475f + (0.02f * next));
            GoOnAt = Math.Max(RisenAt + SlingshotPassage.SecondTable + 0.005f, LiftAt - 0.06f);
            FlyStep = next < 2 ? 0f : 0.045f;
            FlipAt = FliesOffAt(next - 1) + (next < 2 ? 0.08f : 0.07f);
            DrawAt = FlipAt + SlingshotPassage.FlipFor;
            ReleaseAt = DrawAt + SlingshotPassage.DrawFor;
            HitAt = ReleaseAt + SlingshotPassage.AcornFor;
            BurstAt = HitAt + 0.05f;
            TapsAt = HitAt + 0.55f;
            Ends = LoadAt(2) + 0.5f;
        }

        /// <summary>How many rewards the table emptied gave, and how many the next one gives.</summary>
        public int Won { get; }

        public int Next { get; }

        /// <summary>From one won reward's leap to the next one's; the first one leaps, lands; the last one lands, and the check pops in on its checkpoint.</summary>
        public float Step { get; }

        public float LeapAt { get; }

        public float FirstLandAt { get; }

        public float LandAt { get; }

        public float CheckAt { get; }

        /// <summary>When won reward <paramref name="i"/> lands in its checkpoint, and how many have by a moment.</summary>
        public float LandsAt(int i) => FirstLandAt + (Step * i);

        public int LandedBy(float p)
        {
            int n = 0;
            while (n < Won && p >= LandsAt(n))
            {
                n++;
            }

            return n;
        }

        /// <summary>"Stage 1/6" turns over to "Stage 2/6"; the bar scrolls on by one.</summary>
        public float StageTurnAt { get; }

        public float ScrollAt { get; }

        /// <summary>The grass grows at the empty table's foot while the last reward still stands over it; full grown, and the reward gone, the table turns down behind it.</summary>
        public float GrassAt { get; }

        public float SinkAt { get; }

        public float SunkAt { get; }

        /// <summary>The target falls from over the screen and its ropes catch it.</summary>
        public float FallAt { get; }

        public float CatchAt { get; }

        /// <summary>From here to <see cref="LiftAt"/> the next table's number and its rewards hang to be read, only swaying.</summary>
        public float ReadableAt => CatchAt + 0.10f;

        /// <summary>The next rewards lift off the target's middle board, all together, and fly up to their checkpoint one by one, <see cref="FlyStep"/> apart.</summary>
        public float LiftAt { get; }

        public float FlyStep { get; }

        /// <summary>When next reward <paramref name="i"/> flies off, and when it is in its checkpoint on the bar.</summary>
        public float FliesOffAt(int i) => LiftAt + (Next < 2 ? 0f : SlingshotPassage.LiftFor) + (FlyStep * i);

        public float FliesInAt(int i) => FliesOffAt(i) + SlingshotPassage.FlyFor;

        /// <summary>The next tables come up from behind their grass, behind the target, and stand.</summary>
        public float RiseAt { get; }

        public float RisenAt { get; }

        /// <summary>
        /// The game goes on to the next table here, behind the show: the old one is long gone, what fell from it has faded, and nothing big moves (setting
        /// a table up takes the phone a frame or two).
        /// </summary>
        public float GoOnAt { get; }

        /// <summary>With the last of them off it, the middle board turns over to the red and yellow eye.</summary>
        public float FlipAt { get; }

        /// <summary>Only with the eye open Twig draws, his acorn in the pouch; he lets go, it strikes the eye, and the target bursts.</summary>
        public float DrawAt { get; }

        public float ReleaseAt { get; }

        public float HitAt { get; }

        public float BurstAt { get; }

        /// <summary>The next table takes taps.</summary>
        public float TapsAt { get; }

        /// <summary>Everything is at rest and drawn by the page again.</summary>
        public float Ends { get; }

        /// <summary>When load <paramref name="beat"/> (0 to 2) of the next table's things lands: the first comes into sight once the boards are off the middle.</summary>
        public float LoadAt(int beat) => HitAt + 0.375f + (0.078f * beat);
    }

    /// <summary>The target on its ropes: how far it is from its place (px, up is less), how far the ropes and, under them, the round boards swing (degrees), how much longer the boards hang, and how far they are tipped back from their upper edge (the share of their height it takes).</summary>
    public readonly struct SlingshotPassageHang
    {
        public SlingshotPassageHang(float drop, float sway, float lag, float stretch, float tip = 0f)
        {
            Drop = drop;
            Sway = sway;
            Lag = lag;
            Stretch = stretch;
            Tip = tip;
        }

        public float Drop { get; }

        public float Sway { get; }

        public float Lag { get; }

        public float Stretch { get; }

        public float Tip { get; }

        /// <summary>The boards' own turn.</summary>
        public float Turn => Sway + Lag;
    }

    /// <summary>
    /// Twig's Slingshot+'s passage from one table to the next, "the bull's eye" (the owner's words of 2026-12-23: "a custom passage for each
    /// mini-game", his choice of three for the slingshot, "3"), engine-free. The reward the empty table gave springs up over it and flies into its
    /// checkpoint on the bar, which takes its check, and "Stage 1/6" turns over; tall grass grows at the table's foot and it turns down behind it as a
    /// big round wooden target falls from over the screen on two ropes, behind the page's header: the next table's number on its flowered plank, "Next reward" and the one to
    /// five rewards on its middle board. While they are read the next table comes up behind it; the rewards lift off the board up to their
    /// checkpoint, the board turns over to the red and yellow eye, and only then Twig draws his slingshot, his acorn in the pouch, and
    /// shoots: the target, which has swayed on its ropes all the while, is knocked back, splits and bursts into boards thrown aside
    /// and down, the plank springs up on its ropes, and the next table's things fall in from over the screen in three quick loads. No popup and
    /// no button between tables; the next one takes taps 2.5 s after the first motion, a little later when there are several rewards.
    /// Everything is a function of the seconds since the first motion (<see cref="Times"/>) and of the page's regions
    /// (<see cref="SlingshotPassageScene"/>), so any table, screen, number of tables and list of rewards works; the pictures are
    /// <see cref="SlingshotPassageSheet"/>'s, and nothing about a reward, a number or a table is in them.
    /// </summary>
    public static partial class SlingshotPassage
    {
        /// <summary>How many rewards a table gives at most.</summary>
        public const int Most = Meta.MiniGames.SlingshotStage.Most;

        /// <summary>From the passage's beginning to its first motion.</summary>
        public const float Hold = 0.06f;

        /// <summary>How long after the last thing went, or broke on the ground, the first motion comes, once nothing falls any more: long enough to see the table empty, no standstill.</summary>
        public const float Quiet = 0.40f;

        /// <summary>
        /// How long the won reward takes to spring out and to fly, its check to pop, the plaque to turn, the bar to scroll, the grass to grow, the target to
        /// fall, its middle board to turn over, the next rewards to lift off it and each to fly to the bar, Twig to draw, his acorn to fly, a load of things to fall; and how
        /// much later a second table comes up.
        /// </summary>
        public const float WonFor = 0.17f, FlightFor = 0.20f, CheckFor = 0.16f, StageTurnFor = 0.20f, ScrollFor = 0.42f, GrassFor = 0.15f, FallFor = 0.25f, FlipFor = 0.15f, LiftFor = 0.06f, FlyFor = 0.24f, DrawFor = 0.317f, AcornFor = 0.13f, LoadFor = 0.27f, SecondTable = 0.05f;

        private static readonly SlingshotPassageTimes[] AllTimes = MakeTimes();

        private static SlingshotPassageTimes[] MakeTimes()
        {
            var all = new SlingshotPassageTimes[Most * Most];
            for (int i = 0; i < all.Length; i++)
            {
                all[i] = new SlingshotPassageTimes((i / Most) + 1, (i % Most) + 1);
            }

            return all;
        }

        /// <summary>The moments of the passage out of a table that gives <paramref name="won"/> rewards to one that gives <paramref name="next"/>.</summary>
        public static SlingshotPassageTimes Times(int won, int next) => AllTimes[((Math.Max(1, Math.Min(Most, won)) - 1) * Most) + Math.Max(1, Math.Min(Most, next)) - 1];

        // ---- Small tools ------------------------------------------------------------------------------------------------

        internal const float Pi = (float)Math.PI;

        internal static float Clamp(float v) => v < 0f ? 0f : v > 1f ? 1f : v;

        internal static float Span(float p, float from, float time) => Clamp((p - from) / time);

        internal static float Mix(float a, float b, float k) => a + ((b - a) * k);

        internal static float Out2(float k) => 1f - ((1f - k) * (1f - k));

        internal static float Out3(float k) => 1f - ((1f - k) * (1f - k) * (1f - k));

        internal static float In2(float k) => k * k;

        internal static float Smooth(float k) => k * k * (3f - (2f * k));

        internal static float Sin(float v) => (float)Math.Sin(v);

        internal static float Cos(float v) => (float)Math.Cos(v);

        internal static float Pow(float v, float n) => (float)Math.Pow(v, n);

        internal static float Radians(float degrees) => degrees * (Pi / 180f);

        /// <summary>Out past the end by <paramref name="over"/> and back to it.</summary>
        internal static float Back(float k, float over)
        {
            float u = k - 1f;
            return 1f + ((over + 1f) * u * u * u) + (over * u * u);
        }

        /// <summary>A shake that dies away from its start on: nothing before it.</summary>
        internal static float Ring(float t, float size, float decay, float speed, float phase = 0f) =>
            t > 0f ? size * (float)(Math.Exp(-decay * t) * Math.Sin((speed * t) + phase)) : 0f;

        /// <summary>An even random number of [<paramref name="from"/>, <paramref name="to"/>), the same every time for a seed and a use.</summary>
        internal static float Random(int seed, int use, float from, float to)
        {
            uint x = unchecked((uint)(seed * 73856093) ^ (uint)(use * 19349663) ^ 0x9E3779B9u);
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            x = unchecked(x * 2654435761u);
            x ^= x >> 15;
            return from + ((to - from) * (x / 4294967296f));
        }

        // ---- What the page itself draws -----------------------------------------------------------------------------------

        /// <summary>The bar's fill and checkpoints: whether the last won reward has landed, so the checkpoint is reached.</summary>
        public static bool Landed(SlingshotPassageTimes times, float p) => p >= times.LandAt;

        /// <summary>How big the check on the checkpoint is: popping in once the last reward landed, over its size and back.</summary>
        public static float Check(SlingshotPassageTimes times, float p) => p < times.CheckAt ? 0f : Math.Max(0f, Back(Span(p, times.CheckAt, CheckFor), 2.8f));

        /// <summary>How far the bar has scrolled from the old window to the next one (0 to 1).</summary>
        public static float Scroll(SlingshotPassageTimes times, float p) => Smooth(Span(p, times.ScrollAt, ScrollFor));

        /// <summary>The plaque's words turning over: their scale across and down, and whether they are the next table's already.</summary>
        public static (float X, float Y, bool Next) StageTurn(SlingshotPassageTimes times, float p)
        {
            float f = Span(p, times.StageTurnAt, StageTurnFor);
            float y = f <= 0f || f >= 1f ? 1f : f < 0.4f ? 1f - (0.98f * In2(f / 0.4f)) : Mix(0.02f, 1f, Back((f - 0.4f) / 0.6f, 2.2f));
            return (1f + (0.05f * (1f - Math.Min(1f, y))), y, f > 0.4f);
        }

        /// <summary>
        /// The checkpoint the won rewards fly into: its icon's alpha (dim while they fly, so there are never two of it), its scale across and down
        /// (each landing knocks it, the last one hard) and its count's (gone as the first one comes to it).
        /// </summary>
        public static (float Alpha, float X, float Y, float Count) Spot(SlingshotPassageTimes times, float p)
        {
            float knock = 0f;
            for (int i = 0; i < times.Won; i++)
            {
                knock += Ring(p - times.LandsAt(i), i == times.Won - 1 ? 0.34f : 0.24f, 11f, 27f);
            }

            float dim = p < times.FirstLandAt ? 1f - (0.5f * Smooth(Span(p, times.LeapAt, 0.10f))) : 1f;
            return (dim, 1f + knock, 1f + (knock * 0.8f) - Ring(p - times.LandAt, 0.10f, 12f, 31f, 1.57f), 1f - Smooth(Span(p, times.FirstLandAt - 0.10f, 0.09f)));
        }

        /// <summary>The next rewards' checkpoint: how much bigger it is as each lands in it from the target's board, and how bright the glow behind it is until the target is gone.</summary>
        public static (float Scale, float Glow) NextSpot(SlingshotPassageTimes times, float p)
        {
            float knock = 0f;
            for (int i = 0; i < times.Next; i++)
            {
                knock += Ring(p - times.FliesInAt(i), i == times.Next - 1 ? 0.32f : 0.22f, 10f, 24f);
            }

            return (1f + knock, Clamp((p - times.FliesOffAt(0) - (0.6f * FlyFor)) / 0.10f) * (1f - Span(p, times.BurstAt + 0.12f, 0.30f)));
        }

        /// <summary>How dark the page is behind the target: the scene, Twig and his acorns alike, not the header.</summary>
        public static float Veil(SlingshotPassageTimes times, float p) => 0.17f * Smooth(Span(p, times.FallAt + 0.04f, 0.22f)) * (1f - Smooth(Span(p, times.BurstAt - 0.02f, 0.13f)));

        /// <summary>
        /// Twig's frame of the owner's animation at a moment: he draws as after a tap once the eye is open, never holding still, lets go
        /// <see cref="AcornFor"/> before his acorn strikes, and comes back to rest behind the falling boards; 0 before and after.
        /// </summary>
        public static int TwigFrame(SlingshotPassageTimes times, float p, TwigSlingAnimation twig) => twig.FrameAt(p - times.ReleaseAt + twig.ReleaseSeconds);

        /// <summary>
        /// How far Twig leans about his feet (degrees) as he holds the drawn band: back into the pull and trembling with it until he lets go, so
        /// he never stands still in his frames' last held ones.
        /// </summary>
        public static float Strain(SlingshotPassageTimes times, float p)
        {
            float t = p - times.DrawAt - 0.10f;
            return t <= 0f || p >= times.ReleaseAt ? 0f : -(1.5f * Smooth(Clamp(t / 0.2f))) + (0.55f * Clamp(t / 0.08f) * Sin(t * 88f));
        }

        /// <summary>The frame <paramref name="next"/> after the one at <paramref name="p"/> (from 1), or of his draw to come: what to have ready.</summary>
        public static int TwigAhead(SlingshotPassageTimes times, float p, TwigSlingAnimation twig, int next) => twig.Ahead(p - times.ReleaseAt + twig.ReleaseSeconds, next);

        // ---- The rewards -----------------------------------------------------------------------------------------------------

        /// <summary>
        /// Where reward <paramref name="i"/> of <paramref name="count"/> stands from the middle of them all, and its icon's side (px of a 1080 px
        /// page): one big, two or three in a row, four or five in two rows, all inside the target's middle board and no two counts touching; its count lies over its foot.
        /// </summary>
        public static (float X, float Y, float Size) Place(int i, int count)
        {
            switch (Math.Max(1, Math.Min(Most, count)))
            {
                case 1:
                    return (0f, 0f, 252f);
                case 2:
                    return (i == 0 ? -114f : 114f, 0f, 192f);
                case 3:
                    return ((i - 1) * 190f, 0f, 150f);
                case 4:
                    return (i % 2 == 0 ? -98f : 98f, i < 2 ? -94f : 94f, 152f);
                default:
                    return i < 3 ? ((i - 1) * 188f, -94f, 148f) : (i == 3 ? -94f : 94f, 94f, 148f);
            }
        }

        /// <summary>
        /// A reward's count over the foot of its icon <paramref name="size"/> px big: how far its middle is under the icon's, its letters' height, and how wide it may
        /// be (longer ones shrink to it), so that a digit's width stays free between two neighbours ("1000" and "×10" are two things).
        /// </summary>
        public static (float Down, float Letters, float Widest) Count(float size) => (size * 0.42f, size * (size > 200f ? 0.36f : 0.42f), size * (size > 200f ? 1f : 0.9f));

        /// <summary>How big a flying reward's count is, <paramref name="v"/> of the way: it is gone before the reward is at the bar, whose own numbers it would lie on.</summary>
        public static float FlyingCount(float v) => 1f - Smooth(Span(v, 0.50f, 0.18f));

        /// <summary>How far reward <paramref name="i"/> of the won ones is on its way to the bar (0 to 1).</summary>
        public static float WonWay(SlingshotPassageTimes times, float p, int i) => Span(p, times.LeapAt + (i * times.Step), FlightFor);

        /// <summary>
        /// Won reward <paramref name="i"/>: springing up over the empty table, crouching, flying in an arc and landing in its checkpoint; its scale is of its
        /// size on the target. The first one becomes the checkpoint's own icon, each other one shrinks into it.
        /// </summary>
        public static SlingshotPassagePose Won(SlingshotPassageScene s, SlingshotPassageTimes times, float p, int i)
        {
            float leap = times.LeapAt + (i * times.Step), v = WonWay(times, p, i);
            if (p <= 0f || v >= 1f)
            {
                return default;
            }

            (float ox, float oy, float side) = Place(i, times.Won);
            float u = Span(p, 0.012f * i, WonFor), k = Back(u, 1.9f), duck = Smooth(Span(p, leap - 0.06f, 0.06f)) * (1f - Clamp(v * 6f)), wait = 0.03f * Sin((p * 17f) + i) * Clamp((p - WonFor) * 8f) * (1f - Clamp(v * 2f));
            float x0 = s.X + (ox * s.K), y0 = s.Y + ((6f + oy) * s.K) + ((1f - Out3(u)) * 190f * s.K) + (30f * s.K * duck);
            return Flying(s, v, x0, y0, side, s.SpotX, s.SpotY, s.SpotSize * (i == 0 ? 1f : 0.42f), k * (1f + wait) * (1f + (0.12f * duck)), k * (1f - wait) * (1f - (0.14f * duck)));
        }

        /// <summary>A reward <paramref name="v"/> of the way from (<paramref name="x0"/>, <paramref name="y0"/>) in an arc up to the bar at (<paramref name="x1"/>, <paramref name="y1"/>), where it is <paramref name="size"/> px big.</summary>
        private static SlingshotPassagePose Flying(SlingshotPassageScene s, float v, float x0, float y0, float side, float x1, float y1, float size, float wide, float tall, float ease = 1.35f)
        {
            float e = Pow(v, ease), q = 1f - e, aside = x1 < s.X ? 1f : -1f, xc = x1 + (6f * aside * s.U), yc = y1 - (120f * s.U);
            float k = Mix(side * s.K, size, Smooth(Clamp(e * 1.05f))) / side, st = Clamp(v * 5f) * (1f - v);
            return new SlingshotPassagePose((q * q * x0) + (2f * e * q * xc) + (e * e * x1), (q * q * y0) + (2f * e * q * yc) + (e * e * y1), k * wide * (1f - (0.10f * st)), k * tall * (1f + (0.15f * st)), -10f * aside * Sin(Pi * e));
        }

        /// <summary>How far next reward <paramref name="i"/> is on its way from the target's board to the bar (0 to 1).</summary>
        public static float FlyWay(SlingshotPassageTimes times, float p, int i) => Span(p, times.FliesOffAt(i), FlyFor);

        /// <summary>
        /// Next reward <paramref name="i"/> on its way off the target's board: with the others it lifts toward the player, waits its turn there and flies up into
        /// its checkpoint at (<paramref name="x"/>, <paramref name="y"/>), <paramref name="size"/> px big there. The board turns to its eye once the last one is off
        /// it: Twig shoots at an eye, not at his prize. Its scale is of its size on the board; not shown before and after.
        /// </summary>
        public static SlingshotPassagePose Fly(SlingshotPassageScene s, SlingshotPassageTimes times, float p, int i, float x, float y, float size)
        {
            float v = FlyWay(times, p, i);
            if (p < times.LiftAt || v >= 1f)
            {
                return default;
            }

            (float ox, float oy, float side) = Place(i, times.Next);
            float off = Out2(Span(p, times.LiftAt, LiftFor)), big = 1f + (0.12f * off * (1f - v)), wait = 0.03f * Sin((p * 17f) + (1.7f * i)) * off;
            (float x0, float y0) = Boards(s, Hang(s, times, p), ox, RewardsY(times.Next) + oy);
            return Flying(s, v, x0, y0 - (26f * s.K * off), side, x, y, size * (i == 0 ? 1f : 0.42f), big + wait, big - wait, 1.1f);
        }

        /// <summary>The light behind the won rewards while they stand over the table.</summary>
        public static SlingshotPassagePose WonLight(SlingshotPassageScene s, SlingshotPassageTimes times, float p)
        {
            float into = p < 0f ? 0f : Out2(Span(p, 0f, WonFor));
            return new SlingshotPassagePose(s.X, s.Y + (6f * s.K), 3.6f * s.K * into, 3.6f * s.K * into, 0f, 0.55f * (1f - Span(p, times.LeapAt, 0.16f)));
        }

        /// <summary>The light on the checkpoint: as a reward lands in it (wide behind the bar, <paramref name="behind"/>, and small behind the icon), in scales of a glow as big as it is.</summary>
        public static (float Scale, float Alpha) LandLight(SlingshotPassageTimes times, float p, bool behind)
        {
            float t = p - times.LandAt, u = t / 0.45f;
            return t <= 0f || u >= 1f ? (0f, 0f) : (behind ? 1.3f + (0.5f * Out2(u)) : 0.85f, 0.90f * Clamp(t / 0.03f) * (1f - u));
        }

        /// <summary>How many glints fly out from the won rewards, and from their checkpoint as the last one lands.</summary>
        public const int Glints = 6;

        public static SlingshotPassagePose WonGlint(SlingshotPassageScene s, float p, int i)
        {
            float w = (p - 0.05f - (0.012f * (i % 3))) / 0.38f, a = (i * Pi / 3f) + 0.35f;
            return w <= 0f || w >= 1f ? default : Glint(s.X + (Cos(a) * Mix(120f, 300f, Out3(w)) * s.K), s.Y + ((6f + (Sin(a) * Mix(105f, 255f, Out3(w)))) * s.K), 0.52f * s.K * Sin(Pi * w) * (i % 2 == 0 ? 1f : 0.75f), 80f * w);
        }

        public static SlingshotPassagePose LandGlint(SlingshotPassageScene s, SlingshotPassageTimes times, float p, int i)
        {
            float w = (p - times.LandAt - (0.012f * (i % 3))) / 0.34f, a = (i * Pi / 3f) + 0.3f;
            return w <= 0f || w >= 1f ? default : Glint(s.SpotX + (Cos(a) * Mix(60f, 160f, Out3(w)) * s.U), s.SpotY + (Sin(a) * Mix(54f, 138f, Out3(w)) * s.U), 0.40f * s.U * Sin(Pi * w) * (i % 2 == 0 ? 1f : 0.75f), 70f * w);
        }

        private static SlingshotPassagePose Glint(float x, float y, float scale, float turn) => new SlingshotPassagePose(x, y, scale, scale, turn);

        // ---- The acorn -----------------------------------------------------------------------------------------------------

        /// <summary>
        /// Twig's pouch on the owner's frames of him (px of their canvas): the middle of its opening and its front lip, by frame from the draw's first to the
        /// one before he lets go; between two they are on the way.
        /// </summary>
        private static readonly (int Frame, float X, float Lip)[] Cups = { (6, 628f, 676f), (10, 626f, 698f), (14, 618f, 720f), (21, 612f, 734f), (39, 610f, 746f) };

        public static (float X, float Lip) Cup(int frame)
        {
            for (int i = 1; i < Cups.Length; i++)
            {
                if (frame < Cups[i].Frame)
                {
                    float k = Span(frame, Cups[i - 1].Frame, Cups[i].Frame - Cups[i - 1].Frame);
                    return (Mix(Cups[i - 1].X, Cups[i].X, k), Mix(Cups[i - 1].Lip, Cups[i].Lip, k));
                }
            }

            return (Cups[Cups.Length - 1].X, Cups[Cups.Length - 1].Lip);
        }

        /// <summary>How big the acorn in the pouch is (px of the frames' canvas), and how far its middle is over the pouch's front lip.</summary>
        public const float CupAcorn = 118f, CupAcornUp = 30f;

        /// <summary>Where Twig's acorn leaves his pouch on the page, and how big its picture is there: where it lay on his last drawn frame (the still picture's and the stand-in's pouch where the owner's frames are missing).</summary>
        public static (float X, float Y, float Size) Pouch(SlingshotRegions r, TwigSlingAnimation? twig)
        {
            float k = r.Cell * SlingshotPhysicsLook.PageScale / TwigSlingAnimation.CanvasCell;
            if (twig == null || twig.Still)
            {
                (float x, float y) = SlingshotPhysicsLook.ReleasePouch(r, twig);
                return (x, y, CupAcorn * k);
            }

            Box box = SlingshotPhysicsLook.TwigFrameBox(r, twig);
            (float cx, float lip) = Cup(twig.ReleaseFrame - 1);
            return (box.Left + (cx * k), box.Top + ((lip - CupAcornUp) * k), CupAcorn * k);
        }

        /// <summary>Whether Twig's acorn lies in the pouch: from his draw's start until he lets go.</summary>
        public static bool Loaded(SlingshotPassageTimes times, float p) => p >= times.DrawAt && p < times.ReleaseAt;

        /// <summary>The acorn in the pouch of Twig's frame <paramref name="frame"/>, drawn in <paramref name="box"/>: it drops in as he starts to draw; what is under the pouch's lip (<see cref="Cup"/>) is behind it.</summary>
        public static SlingshotPassagePose InPouch(SlingshotPassageTimes times, float p, int frame, in Box box)
        {
            if (!Loaded(times, p))
            {
                return default;
            }

            (float x, float lip) = Cup(frame);
            float k = box.Width / TwigSlingAnimation.CanvasWidth, u = Span(p, times.DrawAt - 0.017f, 0.075f), size = CupAcorn * k / AcornSide * Mix(0.55f, 1f, Out2(u));
            return new SlingshotPassagePose(box.Left + (x * k), box.Top + ((lip - CupAcornUp - (90f * (1f - u) * (1f - u))) * k), size, size, (14f * (1f - u)) + (2.5f * Sin(p * 41f)));
        }

        /// <summary>
        /// Twig's acorn on its way from the pouch to the eye, at first as big as it lay there; held where it struck while the target is knocked back; and
        /// bouncing off aside as it bursts. Its picture is <see cref="AcornSide"/> px at scale 1.
        /// </summary>
        public static SlingshotPassagePose Acorn(SlingshotPassageScene s, SlingshotPassageTimes times, float p)
        {
            float u = (p - times.ReleaseAt) / AcornFor, f = p - times.BurstAt, big = 0.36f * s.K;
            if (u < 0f || f >= 0.30f)
            {
                return default;
            }

            if (u < 1f)
            {
                float e = 1f - Pow(1f - u, 1.3f), size = Mix(s.PouchAcorn / AcornSide, big, e);
                (float x1, float y1) = Boards(s, Hang(s, times, p), 0f, 0f);
                return new SlingshotPassagePose(Mix(s.PouchX, x1, e) - (14f * s.K * Sin(Pi * e)), Mix(s.PouchY, y1, e), size, size * (1f + (0.16f * (1f - u))), 8f * Sin(u * 9f));
            }

            if (f < 0f)
            {
                (float x0, float y0) = Boards(s, Hang(s, times, p), 0f, 0f);
                float flat = Sin(Pi * Span(p, times.HitAt, times.BurstAt - times.HitAt));
                return new SlingshotPassagePose(x0, y0, big * (1f + (0.14f * flat)), big * (1f - (0.16f * flat)));
            }

            (float x, float y) = Boards(s, Hang(s, times, times.BurstAt), 0f, 0f);
            return new SlingshotPassagePose(x + (2300f * s.Wide * f * s.K), y + (((-900f * f) + (3000f * f * f)) * s.K), big, big, 900f * f, Gone(times, p));
        }

        /// <summary>The acorn's picture's side at scale 1.</summary>
        public const float AcornSide = 256f;

        /// <summary>The streak behind the flying acorn: where its head is and how long and wide it is; none before it flies and after it struck.</summary>
        public static SlingshotPassagePose Streak(SlingshotPassageScene s, SlingshotPassageTimes times, float p)
        {
            if (p < times.ReleaseAt || p >= times.HitAt)
            {
                return default;
            }

            SlingshotPassagePose acorn = Acorn(s, times, p);
            return new SlingshotPassagePose(acorn.X, acorn.Y + (24f * s.K), Math.Min(1f, (s.PouchY - acorn.Y) / (330f * s.K)) * s.K, acorn.ScaleX * 1.7f, -90f, 0.85f);
        }

        /// <summary>What still flies fades away just before the next table takes taps.</summary>
        private static float Gone(SlingshotPassageTimes times, float p) => 1f - Span(p, times.TapsAt - 0.07f, 0.07f);
    }
}
