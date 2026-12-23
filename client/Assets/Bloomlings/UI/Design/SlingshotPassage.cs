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
    /// The moments of one passage, in seconds of its own clock from its first motion on (<see cref="Pace"/> says how fast it runs). Several next
    /// rewards hang longer to be read.
    /// </summary>
    public sealed class SlingshotPassageTimes
    {
        internal SlingshotPassageTimes(int next)
        {
            Next = next;
            SinkAt = GrassAt + SlingshotPassage.GrassFor;
            SunkAt = SinkAt + 0.35f;
            FallAt = GrassAt + 0.22f;
            CatchAt = FallAt + SlingshotPassage.FallFor;
            StageTurnAt = FallAt + 0.14f;
            ScrollAt = StageTurnAt + 0.18f;
            RiseAt = SunkAt + 0.02f;
            RisenAt = RiseAt + 0.40f;
            FlipAt = CatchAt + 0.78f + (0.10f * (next - 1));
            GoOnAt = Math.Max(RisenAt + SlingshotPassage.SecondTable + 0.005f, FlipAt - 0.12f);
            DrawAt = FlipAt + SlingshotPassage.FlipFor;
            ReleaseAt = DrawAt + SlingshotPassage.DrawFor;
            HitAt = ReleaseAt + SlingshotPassage.AcornFor;
            BurstAt = HitAt + 0.05f;
            TapsAt = HitAt + 0.55f;
            Ends = LoadAt(2) + 0.5f;
            Pace = new PassagePace((0f, 1.5f), (FallAt, 2.2f), (CatchAt, 2.2f), (CatchAt + 0.25f, 1f), (FlipAt - 0.10f, 1f), (FlipAt, 1.7f), (DrawAt, 1.3f), (ReleaseAt, 1.3f), (BurstAt, 2f), (BurstAt + 0.30f, 1.9f), (TapsAt, 1.6f), (Ends, 1.3f));
        }

        /// <summary>
        /// How fast the passage plays (the owner's word of 2026-12-23, from the phone: smoother and slower, or it ripples): the target's fall and its
        /// bursting are slowed the most, the reading not at all.
        /// </summary>
        public PassagePace Pace { get; }

        /// <summary>How many rewards the next table gives.</summary>
        public int Next { get; }

        /// <summary>"Stage 1/6" turns over to "Stage 2/6"; the bar scrolls on by one.</summary>
        public float StageTurnAt { get; }

        public float ScrollAt { get; }

        /// <summary>The grass grows at the empty table's foot, the first motion of all; full grown, the table turns down behind it.</summary>
        public float GrassAt => 0f;

        public float SinkAt { get; }

        public float SunkAt { get; }

        /// <summary>The target falls from over the screen and its ropes catch it.</summary>
        public float FallAt { get; }

        public float CatchAt { get; }

        /// <summary>From here to <see cref="FlipAt"/> the next table's number and its rewards hang to be read, only swaying.</summary>
        public float ReadableAt => CatchAt + 0.10f;

        /// <summary>The next tables come up from behind their grass, behind the target, and stand.</summary>
        public float RiseAt { get; }

        public float RisenAt { get; }

        /// <summary>
        /// The game goes on to the next table here, behind the show: the old one is long gone, what fell from it has faded, and nothing big moves (setting
        /// a table up takes the phone a frame or two).
        /// </summary>
        public float GoOnAt { get; }

        /// <summary>The middle board turns over with its rewards to the red and yellow eye.</summary>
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
    /// mini-game", his choice of three for the slingshot, "3"), engine-free. The bar shows what the empty table gave
    /// (<see cref="StageReward"/>), then "Stage 1/6" turns over; tall grass grows at the table's foot and it turns down behind it as a
    /// big round wooden target falls from over the screen on two ropes, behind the page's header: the next table's number on its flowered plank, "Next reward" and the one to
    /// five rewards on its middle board. While they are read the next table comes up behind it; the board turns over
    /// with its rewards to the red and yellow eye, and only then Twig draws his slingshot, his acorn in the pouch, and
    /// shoots: the target, which has swayed on its ropes all the while, is knocked back, splits and bursts into boards thrown aside
    /// and down, the plank springs up on its ropes, and the next table's things fall in from over the screen in three quick loads. No popup and
    /// no button between tables; the next one takes taps about 3.4 s after the first motion, a little later when there are several rewards.
    /// Everything is a function of the seconds of its own clock (<see cref="Times"/>) and of the page's regions
    /// (<see cref="SlingshotPassageScene"/>), so any table, screen, number of tables and list of rewards works; the pictures are
    /// <see cref="SlingshotPassageSheet"/>'s, and nothing about a reward, a number or a table is in them.
    /// </summary>
    public static partial class SlingshotPassage
    {
        /// <summary>How many rewards a table gives at most.</summary>
        public const int Most = Meta.MiniGames.SlingshotStage.Most;

        /// <summary>What its clock shows while the bar shows what the table gave: the page is still its own, nothing of the passage moves.</summary>
        public const float Waits = -0.06f;

        /// <summary>How long after the last thing went, or broke on the ground, the reward comes off the bar, once nothing falls any more: long enough to see the table empty, no standstill.</summary>
        public const float Quiet = 0.30f;

        /// <summary>
        /// How long what still lies round the table takes to fade, the plaque to turn, the bar to scroll, the grass to grow, the target to
        /// fall, its middle board to turn over, Twig to draw, his acorn to fly, a load of things to fall; and how much later a second table comes up.
        /// </summary>
        public const float ClearFor = 0.14f, StageTurnFor = 0.20f, ScrollFor = 0.42f, GrassFor = 0.15f, FallFor = 0.25f, FlipFor = 0.15f, DrawFor = 0.317f, AcornFor = 0.13f, LoadFor = 0.27f, SecondTable = 0.05f;

        private static readonly SlingshotPassageTimes[] AllTimes = MakeTimes();

        private static SlingshotPassageTimes[] MakeTimes()
        {
            var all = new SlingshotPassageTimes[Most];
            for (int i = 0; i < all.Length; i++)
            {
                all[i] = new SlingshotPassageTimes(i + 1);
            }

            return all;
        }

        /// <summary>The moments of a passage to a table that gives <paramref name="next"/> rewards.</summary>
        public static SlingshotPassageTimes Times(int next) => AllTimes[Math.Max(1, Math.Min(Most, next)) - 1];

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

        /// <summary>How far the bar has scrolled from the old window to the next one (0 to 1).</summary>
        public static float Scroll(SlingshotPassageTimes times, float p) => Smooth(Span(p, times.ScrollAt, ScrollFor));

        /// <summary>The plaque's words turning over: their scale across and down, and whether they are the next table's already.</summary>
        public static (float X, float Y, bool Next) StageTurn(SlingshotPassageTimes times, float p)
        {
            float f = Span(p, times.StageTurnAt, StageTurnFor);
            float y = f <= 0f || f >= 1f ? 1f : f < 0.4f ? 1f - (0.98f * In2(f / 0.4f)) : Mix(0.02f, 1f, Back((f - 0.4f) / 0.6f, 2.2f));
            return (1f + (0.05f * (1f - Math.Min(1f, y))), y, f > 0.4f);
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
