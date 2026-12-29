using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>A piece of a chest's opening at a moment: where it stands, its scale across and down, its turn (degrees clockwise) and its alpha.</summary>
    public readonly struct ChestPose
    {
        public ChestPose(double x, double y, double scaleX, double scaleY, double turn = 0.0, double alpha = 1.0)
        {
            X = (float)x;
            Y = (float)y;
            ScaleX = (float)scaleX;
            ScaleY = (float)scaleY;
            Turn = (float)turn;
            Alpha = (float)Math.Max(0.0, Math.Min(1.0, alpha));
        }

        public float X { get; }

        public float Y { get; }

        public float ScaleX { get; }

        public float ScaleY { get; }

        public float Turn { get; }

        public float Alpha { get; }

        /// <summary>Whether there is anything to draw.</summary>
        public bool Shown => Alpha > 0.004f && ScaleX != 0f && ScaleY > 0.0005f;
    }

    /// <summary>
    /// Where a chest's opening stands on a page (<see cref="ChestOpening.Layout"/>), worked out from the page's own boxes for any
    /// screen: the chest's place on the progress bar, the sign's (the panel that turns into it), and under it, from top to bottom, the
    /// rewards (one to five), the open chest on the ground, the treasure on the grass and the button. <see cref="V"/> is the show's own unit: the
    /// page's, or smaller where the page has less room under the sign.
    /// </summary>
    public readonly struct ChestOpeningLayout
    {
        public ChestOpeningLayout(Box screen, Box bar, float u, float v, float signX, float signY, float rewardY, float ground, float buttonY)
        {
            Screen = screen;
            Bar = bar;
            U = u;
            V = v;
            X = signX;
            SignY = signY;
            RewardY = rewardY;
            Ground = ground;
            ButtonY = buttonY;
        }

        public Box Screen { get; }

        /// <summary>The chest's box at the progress bar's end.</summary>
        public Box Bar { get; }

        /// <summary>The page's unit and the show's.</summary>
        public float U { get; }

        public float V { get; }

        /// <summary>The middle of the show across the page.</summary>
        public float X { get; }

        /// <summary>The panel's middle line, about which it turns into the sign.</summary>
        public float SignY { get; }

        /// <summary>The middle of a lone reward's icon.</summary>
        public float RewardY { get; }

        /// <summary>The chest's foot on the ground.</summary>
        public float Ground { get; }

        public float ButtonY { get; }

        /// <summary>The chest's foot on the bar.</summary>
        public float BarX => Bar.CenterX;

        public float BarFoot => Bar.Bottom - (ChestOpening.BarFootShare * Bar.Height);

        /// <summary>The middle of "Tap to open".</summary>
        public float TapY => Ground + (218f * V);

        /// <summary>The sign: the owner's flowered plank at its own shape (<see cref="ChestOpening.SignWidth"/>).</summary>
        public Box Sign => Box.FromCenter(X, SignY, ChestOpening.SignWidth * U, ChestOpening.SignHeight * U);

        /// <summary>"Play again".</summary>
        public Box Button => Box.FromCenter(X, ButtonY, ChestOpening.ButtonWidth * V, ChestOpening.ButtonHeight * V);

        /// <summary>A chest's scale on the bar and on the ground: page pixels a rig unit.</summary>
        public float BarScale(ChestRig rig) => ChestOpening.BarShare * Bar.Width / rig.Width;

        public float Scale(ChestRig rig) => ChestOpening.ChestWidth / rig.Width * V;

        /// <summary>
        /// Where reward <paramref name="i"/> of <paramref name="count"/> (1 to <see cref="ChestOpening.MaxRewards"/>) stands: its icon's middle
        /// and its size (1: a lone reward's). The first ones stand in the middle, the later ones beside them; four and five in a gentle arc
        /// down at the lid's sides.
        /// </summary>
        public (float X, float Y, float Size) Slot(int i, int count)
        {
            (float x, float y, float size) = ChestOpening.Slots[Math.Max(1, Math.Min(ChestOpening.MaxRewards, count)) - 1][i];
            return (X + (x * V), RewardY + (y * V), size);
        }
    }

    /// <summary>
    /// The opening of a mini-game's chest at its end (the owner's words of 2026-12-23: "a proper opening animation of the chest at the
    /// end"; of the drafts shown he took "the chest from the bar"; then "the same chest everywhere", "a little simpler in the mini-games"),
    /// engine-free, for any mini-game with a progress bar and a chest at its end (<see cref="ChestPlan"/>). The bar's fill runs into the
    /// chest and it swells; the page's things drop off the page; the chest leaps off the bar down to the ground, and as it passes, the
    /// page's panel turns over into the sign (or the sign drops in); it lands with a squash and a little dust and waits for a tap as long
    /// as it takes. The tap: a crouch, trembling, with light in the seam, then the lid flies open on its hinge
    /// (<see cref="LidTurn"/>), coins and the game's little things rise from behind the front wall and fall wide, the rewards come up one after
    /// another with their counts, the open chest is back on the bar with its check, and "Play again" comes once the last coin lies.
    /// <para>
    /// Everything is a function of two times: <c>t</c>, the seconds since the show began (the last find landed, the last stage was won), and
    /// <c>tau</c>, the seconds since the tap (<see cref="Waiting"/> until it comes), so leaving the page and coming back shows what the clock
    /// says. Lengths are reference units, of the page (<see cref="ChestOpeningLayout.U"/>) at the bar and of the show
    /// (<see cref="ChestOpeningLayout.V"/>) on the ground; the pictures are the cells of <see cref="ChestOpeningSheet"/> and of the chest's own
    /// sheet, a shade and glints those of the digging sheet (<see cref="SprigGardenDigSheet"/>).
    /// </para>
    /// </summary>
    public static partial class ChestOpening
    {
        // ---- The moments --------------------------------------------------------------------------------------------------

        /// <summary><c>tau</c> while the chest waits for its tap.</summary>
        public const float Waiting = -10f;

        /// <summary>
        /// From the show's beginning (seconds): the chest swells as the bar's fill comes; the page's things crouch and drop; the chest
        /// leaps, the panel turning over as it passes; it lands; the words, and when they stand.
        /// </summary>
        public const float SwellAt = 0.10f, CrouchAt = 0.21f, DropAt = 0.28f, JumpAt = 0.50f, FlightSeconds = 0.58f, LandAt = JumpAt + FlightSeconds,
            FlipAt = 0.80f, FlipSeconds = 0.34f, DuskSeconds = 0.60f, WordsAt = 1.20f, ReadyAt = WordsAt + 0.26f;

        /// <summary>From the tap: the lid, after the one crouch before it.</summary>
        public const float OpenAt = 0.36f;

        /// <summary>The rewards set out one after another, their counts run up, and all stand; the open chest is back on the bar, then its check; the button (these last for one reward, <see cref="Later"/> with more).</summary>
        public const float RewardAt = OpenAt + 0.13f, RewardSeconds = 0.52f, RewardGap = 0.12f, CountAt = RewardAt + 0.36f, CountSeconds = 0.40f, SettledAt = 1.10f,
            BarBackAt = 1.40f, CheckAt = BarBackAt + 0.14f, ButtonAt = 1.60f, ButtonSeconds = 0.30f, DoneAt = ButtonAt + ButtonSeconds;

        /// <summary>
        /// How much later the end comes with <paramref name="rewards"/> rewards than with one (the moments from <see cref="BarBackAt"/> on): each
        /// more sets out <see cref="RewardGap"/> after the one before, and so has its count seen.
        /// </summary>
        public static float Later(int rewards) => RewardGap * (Math.Max(1, Math.Min(MaxRewards, rewards)) - 1);

        /// <summary>From when a tap opens the chest: the words are on their way.</summary>
        public const float TapFrom = WordsAt;

        /// <summary>From when "Play again" takes a tap, after a chest of <paramref name="rewards"/>: a player still tapping the chest open does not start the game over.</summary>
        public static float AgainFrom(int rewards) => ButtonAt + Later(rewards) + 0.6f;

        // ---- Sizes (reference units) --------------------------------------------------------------------------------------

        /// <summary>The chest's width on the ground; on the bar its width and its foot's height over the box's bottom in shares of its box there.</summary>
        public const float ChestWidth = 500f, BarShare = 152f / 176f, BarFootShare = 12f / 176f;

        /// <summary>The sign (the owner's flowered plank, 1061 × 255), a lone reward's icon, and the button.</summary>
        public const float SignWidth = 1061f * 0.86f, SignHeight = 255f * 0.86f, IconSize = 286f, ButtonWidth = 500f, ButtonHeight = 164f;

        /// <summary>
        /// The most rewards a chest gives, and where they stand for each number of them: from a lone reward's place (show units), and their size.
        /// The owner's word of 2026-12-23: any reward, any count, as many as we like, and the animation still works.
        /// </summary>
        public const int MaxRewards = Meta.MiniGames.SlingshotStage.Most;

        internal static readonly (float X, float Y, float Size)[][] Slots =
        {
            new[] { (0f, 0f, 1f) },
            new[] { (-172f, 6f, 0.88f), (172f, 6f, 0.88f) },
            new[] { (0f, -4f, 0.88f), (-300f, 16f, 0.78f), (300f, 16f, 0.78f) },
            new[] { (-125f, -14f, 0.74f), (125f, -14f, 0.74f), (-375f, 26f, 0.74f), (375f, 26f, 0.74f) },
            new[] { (0f, -26f, 0.66f), (-203f, -10f, 0.66f), (203f, -10f, 0.66f), (-406f, 34f, 0.66f), (406f, 34f, 0.66f) },
        };

        private static readonly float[] CountRooms = { 460f, 330f, 285f, 240f, 194f };

        /// <summary>The width a count has under its reward, one of <paramref name="rewards"/> (show units): a longer one ("120m") is drawn smaller.</summary>
        public static float CountRoom(int rewards) => CountRooms[Math.Max(1, Math.Min(MaxRewards, rewards)) - 1];

        /// <summary>The words' letters: the sign's, "Tap to open", a count and the button's.</summary>
        public const float TitleLetters = 92f * 0.86f, TapLetters = 84f, CountLetters = 104f, ButtonLetters = 80f;

        /// <summary>The middle of the sign's words under its own middle (units; its board stands a little above the leaves' middle), and the room they take of its width.</summary>
        public const float TitleDown = -1f, TitleRoom = 0.66f;

        /// <summary>The sign's words, "Tap to open", a count and the button's words: soft light letters in a thick dark outline, the button's as Home's Play.</summary>
        public static readonly TextLook TitleLook = new TextLook(DesignTokens.Colors.ChestTitleTop, DesignTokens.Colors.ChestTitleBottom, DesignTokens.Colors.ChestOutline, 7f / 92f, 5f / 92f, 0f),
            WordsLook = new TextLook(DesignTokens.Colors.TextOnColor, DesignTokens.Colors.ChestWordsBottom, DesignTokens.Colors.ChestOutline, 8f / 84f, 5f / 84f, 0f),
            CountLook = new TextLook(DesignTokens.Colors.TextOnColor, DesignTokens.Colors.ChestCountBottom, DesignTokens.Colors.ChestOutline, 10f / 104f, 6f / 104f, 0f),
            AgainLook = PrimaryActionDesign.MockPlayLetters;

        public static readonly TypeStyle AgainType = new TypeStyle("type.shop.chest_again", ButtonLetters, true, false, 0, 20);

        /// <summary>What the show needs under the sign: the rewards, the open chest, the treasure, the button, with the gaps.</summary>
        private const float RewardRoom = 334f, ChestRoom = 519f, TreasureRoom = 194f, ButtonRoom = 180f;

        /// <summary>The sign's place on a page without a panel: under its timer <paramref name="timer"/>, as Sprig's Garden's panel stands.</summary>
        public static Box SignPlace(Box timer, float u) => Box.FromCenter(timer.CenterX, timer.Bottom + (112f * u), SignWidth * u, 196f * u);

        /// <summary>The same for a show without a sign (<see cref="ChestPlan.TitleKey"/>): the rewards begin a little under the page's header.</summary>
        public static Box NoSignPlace(Box header, float u) => Box.FromCenter(header.CenterX, header.Bottom - (52f * u), SignWidth * u, 196f * u);

        /// <summary>
        /// The show on a page (<paramref name="screen"/>, its safe area <paramref name="safe"/>, <paramref name="u"/> px a unit) whose
        /// progress bar ends in the chest's box <paramref name="bar"/> and whose panel <paramref name="panel"/> turns into the sign (or in whose place it drops, <see cref="SignPlace"/>):
        /// full size where there is room, else smaller; what room is left goes between the rows. A page with something standing in the middle
        /// of its ground gives the row before it, <paramref name="floor"/>: the chest stands there, or as near it as leaves room under it.
        /// </summary>
        public static ChestOpeningLayout Layout(Box screen, Box safe, Box bar, Box panel, float u, float floor = 0f)
        {
            float low = panel.CenterY + (0.5f * 230f * 0.86f * u), need = RewardRoom + ChestRoom + TreasureRoom + ButtonRoom;
            float v = u * Math.Min(1f, (safe.Bottom - low) / u / need), slack = Math.Max(0f, ((safe.Bottom - low) / v) - need);
            float ground = low + ((RewardRoom + ChestRoom + (0.32f * slack)) * v), lower = Math.Max(0f, Math.Min(floor, safe.Bottom - ((TreasureRoom + ButtonRoom) * v)) - ground);
            ground += lower;
            return new ChestOpeningLayout(screen, bar, u, v, safe.CenterX, panel.CenterY, low + ((162f + (0.22f * slack)) * v) + (0.7f * lower), ground,
                Math.Min(safe.Bottom - (109f * v), ground + ((TreasureRoom + 93f + (0.24f * slack)) * v)));
        }

        // ---- Small tools --------------------------------------------------------------------------------------------------

        private static double Clamp(double v) => v < 0.0 ? 0.0 : v > 1.0 ? 1.0 : v;

        private static double Mix(double a, double b, double k) => a + ((b - a) * k);

        private static double Smooth(double k)
        {
            k = Clamp(k);
            return k * k * (3.0 - (2.0 * k));
        }

        private static double Out(double k)
        {
            k = 1.0 - Clamp(k);
            return 1.0 - (k * k * k);
        }

        private static double In(double k)
        {
            k = Clamp(k);
            return k * k * k;
        }

        private static double Back(double k, double over)
        {
            k = Clamp(k) - 1.0;
            return 1.0 + ((over + 1.0) * k * k * k) + (over * k * k);
        }

        private static double Bump(double k) => Math.Sin(Math.PI * Clamp(k));

        private static double Turns(double k) => Math.Sin(2.0 * Math.PI * k);

        /// <summary>A value through its keys (time, value), eased in and out between them.</summary>
        private static double Keys(double t, double[] keys)
        {
            if (t <= keys[0])
            {
                return keys[1];
            }

            for (int i = 2; i < keys.Length; i += 2)
            {
                if (t < keys[i])
                {
                    return Mix(keys[i - 1], keys[i + 1], Smooth((t - keys[i - 2]) / (keys[i] - keys[i - 2])));
                }
            }

            return keys[keys.Length - 1];
        }

        /// <summary>A small repeatable generator (xorshift): every run throws the same pieces.</summary>
        private struct Dice
        {
            private uint _x;

            public Dice(uint seed)
            {
                _x = unchecked(seed * 2654435761u);
                _x = _x == 0u ? 1u : _x;
            }

            public double Next(double from, double to)
            {
                _x ^= _x << 13;
                _x ^= _x >> 17;
                _x ^= _x << 5;
                return from + ((to - from) * (_x / 4294967296.0));
            }
        }

        // ---- The page -----------------------------------------------------------------------------------------------------

        /// <summary>
        /// A thing of the page dropping off it (the beds, a tool's card): a quick crouch on its foot, then down, turning a little. Its
        /// fall (page units), its squash about its foot's middle and its turn, for one that sets out <paramref name="late"/> seconds after
        /// <see cref="DropAt"/> and turns <paramref name="turn"/> degrees on its way.
        /// </summary>
        public static ChestPose Drop(float t, float late, float turn)
        {
            double a = t - DropAt - late, crouch = Smooth((t - CrouchAt - late) / (DropAt - CrouchAt));
            double fall = a < 0.0 ? 0.0 : (-520.0 * a) + (7750.0 * a * a), high = 1.0 - (0.035 * crouch * (1.0 - Clamp(a / 0.06))) + (0.02 * Bump((a - 0.03) / 0.12));
            return new ChestPose(0.0, fall, 1.0 - ((high - 1.0) * 0.5), high, a > 0.0 ? turn * Smooth(a / 0.5) : 0.0);
        }

        /// <summary>
        /// The page's panel turning over about its middle line, its back the sign: how high it stands (1 the panel's face, through 0 as it is
        /// edge on, to −1 the sign's), how much nearer it comes, its lift (page units) and the sign's rocking (degrees).
        /// </summary>
        public static (float Height, float Near, float Lift, float Rock) Panel(float t)
        {
            double a = t - FlipAt, w = Clamp(a / FlipSeconds);
            if (a <= 0.0)
            {
                return (1f, 1f, 0f, 0f);
            }

            double turn = Math.PI * Mix(Back(w, 1.9), Smooth(w), 0.35), rest = Math.Max(0.0, a - (FlipSeconds * 0.8));
            return ((float)Math.Cos(turn), (float)(1.0 + (0.05 * Math.Abs(Math.Sin(turn)))), (float)(-10.0 * Bump(w)), (float)(3.0 * Math.Exp(-7.0 * rest) * Turns(2.6 * rest)));
        }

        /// <summary>
        /// The sign of a page without such a panel, dropping in from over its place and swinging to rest: how high it still hangs over it
        /// (page units), its rocking (degrees) and its alpha.
        /// </summary>
        public static (float Over, float Rock, float Alpha) DropIn(float t)
        {
            double a = t - FlipAt, rest = Math.Max(0.0, a - (FlipSeconds * 0.55));
            return ((float)(330.0 * (1.0 - Back(a / FlipSeconds, 1.5))), (float)(4.0 * Math.Exp(-5.0 * rest) * Turns(1.9 * rest)), (float)Clamp(a / 0.07));
        }

        /// <summary>The dusk over the page, a little lighter once the chest is open.</summary>
        public static float Dusk(float t, float tau) => (float)(Smooth((t - JumpAt) / DuskSeconds) * Mix(1.0, 0.78, Smooth((tau - OpenAt - 0.3) / 0.6)));

        /// <summary>The whole page's shake (show units) as the chest lands and as its lid flies open.</summary>
        public static (float X, float Y) Shake(float t, float tau)
        {
            double a = t - LandAt, b = tau - OpenAt, land = a > 0.0 ? 15.0 * Math.Exp(-11.0 * a) : 0.0, open = b > 0.0 ? 9.0 * Math.Exp(-11.0 * b) : 0.0;
            if (land + open < 0.25)
            {
                return (0f, 0f);
            }

            return ((float)((land * 0.4 * Turns(11.0 * a)) + (open * 0.6 * Turns(13.0 * b))), (float)((land * Math.Cos(28.0 * Math.PI * a)) + (open * Math.Cos(24.0 * Math.PI * b))));
        }

        // ---- The chest ----------------------------------------------------------------------------------------------------

        private static readonly double[] SwellKeys = { 0, 1, 0.05, 0.95, 0.20, 1.34, 0.27, 1.27 }, SwellSquash = { 0, 1, 0.05, 0.86, 0.15, 1.13, 0.23, 1, 0.29, 1, JumpAt - SwellAt, 0.74 },
            FlightSquash = { 0, 0.74, 0.10, 1.20, 0.34, 1, 0.75, 1.05, 1, 1.13 }, FlightTurn = { 0, 0, 0.22, -15, 0.62, 9, 1, 2 }, LandSquash = { 0, 1.13, 0.045, 0.72, 0.14, 1.09, 0.23, 0.955, 0.32, 1.012, 0.40, 1 },
            OpenSquash = { 0, -0.20, 0.07, 0.17, 0.17, 0.03, 0.25, -0.10, 0.36, 0.035, 0.48, 0 };

        /// <summary>While it waits: its breath, and a shiver soon after it is ready and then every 2.2 s (squash, hop in show units, turn).</summary>
        private static (double Squash, double Hop, double Turn) Idle(double t)
        {
            double i = t - ReadyAt, q = i > 0.55 ? (i - 0.55) % 2.2 : 9.0, k = Bump(q / 0.36);
            return (0.011 * Turns(0.55 * i) * Smooth((i + 0.2) / 0.4), 7.0 * Math.Abs(Turns(4.5 * q)) * k, 1.9 * Turns(9.0 * q) * k);
        }

        /// <summary>
        /// The chest: its foot's middle on the page, its scale (page pixels a rig unit, squashed) and its turn. It swells on the bar as the
        /// fill runs in, crouches, leaps once, up a little and down to the ground, coming nearer, lands flat and hops; it breathes and
        /// shivers until the tap; then the crouch, held low and trembling, and the hop with the lid.
        /// </summary>
        public static ChestPose Chest(in ChestOpeningLayout l, ChestRig rig, float t, float tau)
        {
            double u = l.U, v = l.V, small = l.BarScale(rig), big = l.Scale(rig), bx = l.BarX, by = l.BarFoot, gx = l.X, gy = l.Ground;
            if (t < JumpAt)
            {
                double s = t - SwellAt, grown = Keys(s, SwellKeys);
                return Squashed(bx - (18.0 * u * Clamp((grown - 1.0) / 0.27)), by, small * grown, Keys(s, SwellSquash), s > 0.0 ? 5.0 * Turns(8.5 * s) * Bump((s - 0.08) / 0.24) : 0.0);
            }

            if (t < LandAt)
            {
                double s = t - JumpAt, w = s / FlightSeconds, rise = 64.0 * u, drop = gy - by, r = Math.Sqrt(2.0 * rise);
                double g = Math.Pow((r + Math.Sqrt((r * r) + (2.0 * drop))) / FlightSeconds, 2.0);
                double x = Mix(bx - (18.0 * u), gx, Math.Pow(w, 1.35)) + (10.0 * u * Bump(w / 0.35)), y = by - (Math.Sqrt(2.0 * g * rise) * s) + (g * s * s / 2.0);
                return Squashed(x, y, Mix(small * 1.27, big, w * w * (1.55 - (0.55 * w))), Keys(w, FlightSquash), Keys(w, FlightTurn));
            }

            double a = t - LandAt, squash = 1.0, up = 0.0, turn = 0.0, waits = tau < 0f ? 1.0 : 1.0 - Smooth(tau / 0.06);
            if (waits > 0.0)
            {
                (double breath, double hop, double shiver) = Idle(t);
                squash += waits * (Keys(a, LandSquash) - 1.0 + breath);
                up = waits * ((20.0 * Bump((a - 0.07) / 0.16)) + hop);
                turn = waits * ((2.0 * (1.0 - Smooth(a / 0.05))) - (2.4 * Bump((a - 0.07) / 0.17)) + shiver);
            }

            if (tau < 0f)
            {
                return Squashed(gx, gy - (up * v), big, squash, turn);
            }

            (double low, double aside, double lean) = Crouch(tau / OpenAt, tau);
            (double sprung, double high) = Sprung(tau - OpenAt);
            return Squashed(gx + (aside * v), gy - ((up + high) * v), big, squash + low + sprung, turn + lean);
        }

        /// <summary>The one crouch before the lid, <paramref name="w"/> its share so far: pulled in at once, then held low, trembling sideways (show units, degrees).</summary>
        private static (double Low, double Aside, double Lean) Crouch(double w, double time)
        {
            if (w <= 0.0 || w >= 1.0)
            {
                return (0.0, 0.0, 0.0);
            }

            double q = Smooth((w - 0.15) / 0.4);
            return (-0.20 * Out(w / 0.5), 4.5 * q * Turns(27.0 * time), q * Turns(21.0 * time));
        }

        /// <summary>The spring up with the lid, <paramref name="o"/> seconds after it: its stretch and its hop (show units), then a slow breath.</summary>
        private static (double Squash, double High) Sprung(double o)
        {
            double q = Clamp(o / 0.24);
            return o < 0.0 ? (0.0, 0.0) : (Keys(o, OpenSquash) + (0.006 * Turns(0.4 * (o - 0.6)) * Smooth((o - 0.6) / 0.4)), 40.0 * 4.0 * q * (1.0 - q));
        }

        /// <summary>The chest standing in its box at a progress bar's end (or on a card), <paramref name="box"/>: as it is before its opening.</summary>
        public static ChestPose AtRest(ChestRig rig, Box box) => new ChestPose(box.CenterX, box.Bottom - (BarFootShare * box.Height), BarShare * box.Width / rig.Width, BarShare * box.Width / rig.Width);

        /// <summary>Where the shut chest standing in a square box (<see cref="AtRest"/>) begins and ends, shares of the box's height from its top.</summary>
        public static (float Head, float Foot) RestSpan(ChestRig rig)
        {
            float foot = 1f - BarFootShare;
            return (foot - (BarShare * (rig.FootY - rig.TopShut) / rig.Width), foot);
        }

        /// <summary>The square box in which the shut chest stands in the middle of <paramref name="card"/>, <paramref name="share"/> of its height tall.</summary>
        public static Box RestIn(ChestRig rig, Box card, float share)
        {
            (float head, float foot) = RestSpan(rig);
            float side = share * card.Height / (foot - head);
            return Box.FromCenter(card.CenterX, card.CenterY + (side * (0.5f - ((head + foot) / 2f))), side, side);
        }

        private static ChestPose Squashed(double x, double y, double scale, double high, double turn) => new ChestPose(x, y, scale * (1.0 - ((high - 1.0) * 0.72)), scale * high, turn);

        /// <summary>
        /// The lid's turn on its hinge (degrees, <see cref="ChestRig.OpenTurn"/> as the open picture has it): ajar over the light while the
        /// chest crouches, then flung open: a spring a little slow to leave, open 0.10 s on, 22 degrees past at
        /// <see cref="SwapAt"/>, and back.
        /// </summary>
        public static float LidTurn(float tau)
        {
            double a = tau - OpenAt;
            if (a <= 0.0)
            {
                return (float)(tau <= 0f ? 0.0 : Ajar * Smooth((tau - 0.05) / 0.12) * (0.75 + (0.25 * Turns(24.0 * a))));
            }

            double b = a * a / (a + 0.030);
            return (float)Math.Max(Ajar * 0.75 * (1.0 - Clamp(a / 0.05)), ChestRig.OpenTurn * (1.0 - (Math.Exp(-10.0 * b) * Math.Cos(20.0 * b))));
        }

        private const double Ajar = 4.4;

        /// <summary>
        /// When the lid's outside becomes the open picture's: at its farthest swing, where the least of it shows, under the short flash
        /// (<see cref="AddFlash"/>).
        /// </summary>
        public const float SwapAt = OpenAt + 0.165f;

        /// <summary>The turned lid as the player sees it, a little from above: the rows of its lip and of its top (rig units).</summary>
        public static (float Lip, float Top) LidRows(ChestRig rig, float turn)
        {
            double lip = rig.Hinge - (rig.Arm * Math.Sin((turn - rig.Tilt) * Math.PI / 180.0)), shut = rig.Seam - rig.TopShut, open = rig.Lip - rig.TopOpen;
            double high = turn < ChestRig.OpenTurn ? Mix(shut, open, Smooth(turn / ChestRig.OpenTurn)) : open * Math.Max(0.3, 1.0 - ((turn - ChestRig.OpenTurn) / 44.0));
            return ((float)lip, (float)(lip - high));
        }

        /// <summary>How much wider the lid looks on its way, its lip nearer the eye.</summary>
        public static float LidWide(float turn) => (float)(1.0 + (0.035 * Math.Sin(Math.PI * Clamp(turn / ChestRig.OpenTurn))));

        /// <summary>
        /// The shut lid's picture on its way (drawn until <see cref="SwapAt"/>): stretched between its top's row and its lip's, a clasp that
        /// hangs under the lip along with it.
        /// </summary>
        public static ChestPart ShutLid(ChestRig rig, float turn)
        {
            (float lip, float top) = LidRows(rig, turn);
            float stretch = (lip - top) / (rig.Seam - rig.TopShut);
            Box at = rig.Lid.At;
            return new ChestPart(rig.Lid.Cell, new Box(at.Left, top + ((at.Top - rig.TopShut) * stretch), at.Right, top + ((at.Bottom - rig.TopShut) * stretch)));
        }

        /// <summary>How far the coins have risen in the box (0–1, a little past and back).</summary>
        public static float Coins(float tau) => tau > OpenAt ? (float)Math.Max(0.15, Back((tau - OpenAt - 0.03) / 0.32, 1.3)) : 0.15f;

        private static readonly double[] LightKeys = { 0.03, 0, 0.17, 0.6, OpenAt - 0.03, 1, OpenAt + 0.14, 1, OpenAt + 0.55, 0.45, OpenAt + 1.2, 0.26 },
            ClaspKeys = { 0, 0, 0.12, 0.75, 0.21, 0.5, OpenAt - 0.03, 1, OpenAt + 0.02, 1, OpenAt + 0.12, 0 };

        /// <summary>The light in the box (0–1): it fills the crouch and the opening, and stays as a glow.</summary>
        public static float Light(float tau) => tau <= 0f ? 0f : (float)Keys(tau, LightKeys);

        /// <summary>The light round the clasp (0–1), gone as the lid flies up.</summary>
        public static float Clasp(float tau) => tau <= 0f ? 0f : (float)Keys(tau, ClaspKeys);
    }
}
