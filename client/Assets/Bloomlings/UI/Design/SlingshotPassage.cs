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
    /// The moments of one passage, in seconds after its first motion (<see cref="SlingshotPassage.Hold"/> after it began): a table that gives several
    /// rewards sends them off one after another, and everything after the last one's landing comes that much later, 0.07 s at the most.
    /// </summary>
    public sealed class SlingshotPassageTimes
    {
        internal SlingshotPassageTimes(int won)
        {
            Won = won;
            Step = won < 2 ? 0f : Math.Min(0.06f, 0.11f / (won - 1));
            LeapAt = won < 2 ? 0.21f : 0.17f;
            FirstLandAt = LeapAt + SlingshotPassage.FlightFor;
            LandAt = FirstLandAt + (Step * (won - 1));
            CheckAt = LandAt + 0.02f;
            StageTurnAt = LandAt + 0.05f;
            SinkAt = LandAt + 0.10f;
            SunkAt = SinkAt + 0.36f;
            FallAt = LandAt + 0.16f;
            CatchAt = FallAt + SlingshotPassage.FallFor;
            ScrollAt = CatchAt - 0.02f;
            RiseAt = CatchAt + 0.14f;
            RisenAt = RiseAt + 0.46f;
            GoOnAt = RisenAt + SlingshotPassage.SecondTable;
            FlipAt = CatchAt + 0.91f;
            HitAt = FlipAt + 0.21f;
            BurstAt = HitAt + 0.05f;
            TapsAt = HitAt + 0.475f;
            Ends = LoadAt(2) + 0.55f;
        }

        /// <summary>How many rewards the table emptied gave.</summary>
        public int Won { get; }

        /// <summary>From one won reward's leap to the next one's; the first one leaps, lands; the last one lands, and the check pops in on its checkpoint.</summary>
        public float Step { get; }

        public float LeapAt { get; }

        public float FirstLandAt { get; }

        public float LandAt { get; }

        public float CheckAt { get; }

        /// <summary>"Stage 1/6" turns over to "Stage 2/6"; the bar scrolls on by one.</summary>
        public float StageTurnAt { get; }

        public float ScrollAt { get; }

        /// <summary>The empty table turns down behind the grass at its foot and is gone.</summary>
        public float SinkAt { get; }

        public float SunkAt { get; }

        /// <summary>The target falls from over the screen and its ropes catch it.</summary>
        public float FallAt { get; }

        public float CatchAt { get; }

        /// <summary>From here to <see cref="FlipAt"/> the next table's number and its reward hang still to be read.</summary>
        public float ReadableAt => CatchAt + 0.10f;

        /// <summary>The next tables come up from behind their grass, behind the target, and stand.</summary>
        public float RiseAt { get; }

        public float RisenAt { get; }

        /// <summary>
        /// The game goes on to the next table here, behind the show: the old one is long gone, what fell from it has faded, and nothing big moves (setting
        /// a table up takes the phone a frame or two).
        /// </summary>
        public float GoOnAt { get; }

        /// <summary>The middle board turns over to the red and yellow eye; Twig's acorn strikes it; the target bursts.</summary>
        public float FlipAt { get; }

        public float HitAt { get; }

        public float BurstAt { get; }

        /// <summary>The next table takes taps.</summary>
        public float TapsAt { get; }

        /// <summary>Everything is at rest and drawn by the page again.</summary>
        public float Ends { get; }

        /// <summary>When load <paramref name="beat"/> (0 to 2) of the next table's things lands.</summary>
        public float LoadAt(int beat) => HitAt + 0.245f + (0.09f * beat);
    }

    /// <summary>The target on its ropes: how far it is from its place (px, up is less), how far the ropes and, under them, the round boards swing (degrees), and how much longer the boards hang.</summary>
    public readonly struct SlingshotPassageHang
    {
        public SlingshotPassageHang(float drop, float sway, float lag, float stretch)
        {
            Drop = drop;
            Sway = sway;
            Lag = lag;
            Stretch = stretch;
        }

        public float Drop { get; }

        public float Sway { get; }

        public float Lag { get; }

        public float Stretch { get; }

        /// <summary>The boards' own turn.</summary>
        public float Turn => Sway + Lag;
    }

    /// <summary>
    /// Twig's Slingshot+'s passage from one table to the next, "the bull's eye" (the owner's words of 2026-12-23: "a custom passage for each
    /// mini-game", his choice of three for the slingshot, "3"), engine-free. The reward the empty table gave springs up over it and flies into its
    /// checkpoint on the bar, which takes its check, and "Stage 1/6" turns over; tall grass shoots up at the table's foot and it turns down behind it as a big round wooden
    /// target falls from over the screen on two ropes: the next table's number on its flowered plank, "Next reward" and the one to five rewards on
    /// its middle board. While they are read the next table comes up behind it and Twig draws his slingshot; the board turns over to the
    /// red and yellow eye as the reward's checkpoint nods and glows, his acorn strikes it, the target bursts into boards thrown aside and down, the
    /// plank springs up on its ropes, and the next table's things fall in from over the screen in three quick loads. No popup and no button
    /// between tables; the next one takes taps 2.4 to 2.5 s after the first motion.
    /// Everything is a function of the seconds since the first motion (<see cref="Times"/>) and of the page's regions
    /// (<see cref="SlingshotPassageScene"/>), so any table, screen, number of tables and list of rewards works; the pictures are
    /// <see cref="SlingshotPassageSheet"/>'s, and nothing about a reward, a number or a table is in them.
    /// </summary>
    public static partial class SlingshotPassage
    {
        /// <summary>How many rewards a table gives at most.</summary>
        public const int Most = Meta.MiniGames.SlingshotStage.Most;

        /// <summary>The empty table stands still from the passage's beginning to its first motion.</summary>
        public const float Hold = 0.28f;

        /// <summary>How long the won reward takes to spring out and to fly, its check to pop, the plaque to turn, the bar to scroll, the target to fall, its middle board to turn over, the acorn to fly to it, a load of things to fall; and how much later a second table comes up.</summary>
        public const float WonFor = 0.19f, FlightFor = 0.21f, CheckFor = 0.16f, StageTurnFor = 0.20f, ScrollFor = 0.42f, FallFor = 0.25f, FlipFor = 0.15f, AcornFor = 0.15f, LoadFor = 0.27f, SecondTable = 0.07f;

        private static readonly SlingshotPassageTimes[] AllTimes = MakeTimes();

        private static SlingshotPassageTimes[] MakeTimes()
        {
            var all = new SlingshotPassageTimes[Most];
            for (int i = 0; i < Most; i++)
            {
                all[i] = new SlingshotPassageTimes(i + 1);
            }

            return all;
        }

        /// <summary>The moments of the passage out of a table that gives <paramref name="won"/> rewards.</summary>
        public static SlingshotPassageTimes Times(int won) => AllTimes[Math.Max(1, Math.Min(Most, won)) - 1];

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
        /// (each landing knocks it, the last one hard) and its count's (gone with the first landing).
        /// </summary>
        public static (float Alpha, float X, float Y, float Count) Spot(SlingshotPassageTimes times, float p)
        {
            float knock = 0f;
            for (int i = 0; i < times.Won; i++)
            {
                knock += Ring(p - times.FirstLandAt - (i * times.Step), i == times.Won - 1 ? 0.34f : 0.16f, 11f, 27f);
            }

            float dim = p < times.FirstLandAt ? 1f - (0.5f * Smooth(Span(p, times.LeapAt, 0.10f))) : 1f;
            return (dim, 1f + knock, 1f + (knock * 0.8f) - Ring(p - times.LandAt, 0.10f, 12f, 31f, 1.57f), 1f - In2(Span(p, times.FirstLandAt, 0.07f)));
        }

        /// <summary>The next reward's checkpoint as the target's board turns over: how much bigger it nods, and how bright the glow behind it is.</summary>
        public static (float Scale, float Glow) NextSpot(SlingshotPassageTimes times, float p)
        {
            float g = p - times.FlipAt + 0.06f;
            return (1f + Ring(g, 0.26f, 6.5f, 15f), Clamp(g / 0.10f) * (1f - Span(p, times.BurstAt + 0.12f, 0.30f)));
        }

        /// <summary>How dark the page is behind the target: the scene, Twig and his acorns alike, not the header.</summary>
        public static float Veil(SlingshotPassageTimes times, float p) => 0.17f * Smooth(Span(p, times.FallAt + 0.04f, 0.22f)) * (1f - Smooth(Span(p, times.BurstAt - 0.02f, 0.13f)));

        /// <summary>
        /// Twig's frame of the owner's animation at a moment: he draws (all the held frames too, unlike after a tap) so that his acorn leaves the
        /// pouch <see cref="AcornFor"/> before it strikes, and is back at rest before the next table takes taps; 0 before and after.
        /// </summary>
        public static int TwigFrame(SlingshotPassageTimes times, float p, TwigSlingAnimation twig)
        {
            float since = p - (times.HitAt - AcornFor - ((twig.ReleaseFrame - twig.EntryFrame) / twig.Fps));
            int frame = since < -TwigSlingAnimation.Slack ? 0 : twig.EntryFrame + (int)Math.Floor((since + TwigSlingAnimation.Slack) * twig.Fps);
            return frame >= twig.Frames ? 0 : frame;
        }

        // ---- The rewards -----------------------------------------------------------------------------------------------------

        /// <summary>
        /// Where reward <paramref name="i"/> of <paramref name="count"/> stands from the middle of them all, and its icon's side (px of a 1080 px
        /// page): one big, two or three in a row, four or five in two rows, all inside the target's middle board; its count lies over its foot.
        /// </summary>
        public static (float X, float Y, float Size) Place(int i, int count)
        {
            switch (Math.Max(1, Math.Min(Most, count)))
            {
                case 1:
                    return (0f, 0f, 252f);
                case 2:
                    return (i == 0 ? -112f : 112f, 0f, 196f);
                case 3:
                    return ((i - 1) * 174f, 0f, 170f);
                case 4:
                    return (i % 2 == 0 ? -92f : 92f, i < 2 ? -84f : 84f, 158f);
                default:
                    return i < 3 ? ((i - 1) * 170f, -84f, 156f) : (i == 3 ? -86f : 86f, 84f, 156f);
            }
        }

        /// <summary>A reward's count over the foot of its icon <paramref name="size"/> px big: how far its middle is under the icon's, its letters' height, and how wide it may be (longer ones shrink to it).</summary>
        public static (float Down, float Letters, float Widest) Count(float size) => (size * 0.42f, size * (size > 200f ? 0.36f : 0.43f), size * 1.04f);

        /// <summary>Won reward <paramref name="i"/>: springing up over the empty table, crouching, flying in an arc and landing in its checkpoint; its scale is of its size on the target.</summary>
        public static SlingshotPassagePose Won(SlingshotPassageScene s, SlingshotPassageTimes times, float p, int i)
        {
            float leap = times.LeapAt + (i * times.Step), v = Span(p, leap, FlightFor);
            if (p <= 0f || v >= 1f)
            {
                return default;
            }

            (float ox, float oy, float side) = Place(i, times.Won);
            float u = Span(p, 0.012f * i, WonFor), k = Back(u, 1.9f), duck = Smooth(Span(p, leap - 0.06f, 0.06f)) * (1f - Clamp(v * 6f)), e = Pow(v, 1.35f), q = 1f - e;
            float x0 = s.X + (ox * s.K), y0 = s.Y + ((6f + oy) * s.K) + ((1f - Out3(u)) * 190f * s.K) + (30f * s.K * duck), aside = s.SpotX < s.X ? 1f : -1f;
            float x1 = s.SpotX + (6f * aside * s.U), y1 = s.SpotY - (120f * s.U), size = Mix(side * s.K, s.SpotSize * (times.Won == 1 ? 1f : 0.8f), Smooth(Clamp(e * 1.05f))) / side, st = Clamp(v * 5f) * (1f - v);
            return new SlingshotPassagePose((q * q * x0) + (2f * e * q * x1) + (e * e * s.SpotX), (q * q * y0) + (2f * e * q * y1) + (e * e * s.SpotY),
                size * k * (1f + (0.12f * duck) - (0.10f * st)), size * k * (1f - (0.14f * duck) + (0.15f * st)), -10f * aside * Sin(Pi * e));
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

        /// <summary>Twig's acorn on its way from the pouch to the eye, or bouncing off aside as the target bursts; its picture is <see cref="AcornSide"/> px at scale 1.</summary>
        public static SlingshotPassagePose Acorn(SlingshotPassageScene s, SlingshotPassageTimes times, float p)
        {
            float u = (p - times.HitAt + AcornFor) / AcornFor, f = p - times.BurstAt;
            if (u >= 0f && u < 1f)
            {
                float e = 1f - Pow(1f - u, 1.3f), size = Mix(0.54f, 0.44f, e) * s.K;
                (float x1, float y1) = Boards(s, Hang(s, times, p), 0f, 0f);
                return new SlingshotPassagePose(Mix(s.PouchX, x1, e) - (14f * s.K * Sin(Pi * e)), Mix(s.PouchY, y1, e), size, size * (1f + (0.16f * (1f - u))), 180f + (8f * Sin(u * 9f)));
            }

            if (f < 0f || f >= 0.30f)
            {
                return default;
            }

            (float x, float y) = Boards(s, Hang(s, times, times.BurstAt), 0f, 0f);
            return new SlingshotPassagePose(x + (2300f * s.Wide * f * s.K), y + (((-900f * f) + (3000f * f * f)) * s.K), 0.44f * s.K, 0.44f * s.K, 180f + (900f * f), Gone(times, p));
        }

        /// <summary>The acorn's picture's side at scale 1.</summary>
        public const float AcornSide = 256f;

        /// <summary>The streak behind the flying acorn: where its head is and how long and wide it is; none before it flies and after it struck.</summary>
        public static SlingshotPassagePose Streak(SlingshotPassageScene s, SlingshotPassageTimes times, float p)
        {
            if (p < times.HitAt - AcornFor || p >= times.HitAt)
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
