using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>Where a claimed reward goes at the show's end, the place that slides in for it.</summary>
    public enum RewardShowPlace
    {
        /// <summary>The coins' pill, from over the screen's top.</summary>
        Coins,

        /// <summary>The profile's avatar, from over the screen's top.</summary>
        Avatar,

        /// <summary>Home's "Level N", from under the screen's bottom: the boosters are played there.</summary>
        Level,
    }

    /// <summary>
    /// Where a claimed reward's show stands on a screen: the lone reward's middle and size, its words, and the gift chest's own layout
    /// (<see cref="ChestOpening"/>). <see cref="U"/> is a page's unit in pixels.
    /// </summary>
    public readonly struct RewardShowLayout
    {
        public RewardShowLayout(Box screen, Box safe, float u, float side, float x, float y, float wordsY, in ChestOpeningLayout chest)
        {
            Screen = screen;
            Safe = safe;
            U = u;
            Side = side;
            X = x;
            Y = y;
            WordsY = wordsY;
            Chest = chest;
        }

        public Box Screen { get; }

        public Box Safe { get; }

        public float U { get; }

        /// <summary>A lone reward's side, and its middle.</summary>
        public float Side { get; }

        public float X { get; }

        public float Y { get; }

        /// <summary>The middle of "Tap to claim".</summary>
        public float WordsY { get; }

        public ChestOpeningLayout Chest { get; }
    }

    /// <summary>
    /// A claimed reward's show (the owner's word and recording of 2026-12-28, "the animation of getting a reward out of the pass; we need the
    /// same"), engine-free and for any page with a Claim: the copy of the reward has leapt out of its card (the page's own,
    /// <see cref="BloomPassLook.ClaimFly"/>); the page darkens and the reward flies in large from the right on an arc, turning, golden sparkles
    /// behind it; it settles in the middle in a burst of rays and stars with its count, and "Tap to claim" comes. A gift is a chest: it lands,
    /// "Tap to open", and opens as every chest of the game does (<see cref="ChestOpening"/>), then "Tap to claim". With that tap the places the
    /// rewards belong to slide in (<see cref="RewardShowPlace"/>), each reward flies into its own with a golden trail and a flash, the
    /// coins one by one while the number runs up, and the dark lifts off the page.
    /// <para>
    /// Everything is a function of the seconds since the claim (<c>t</c>), since the tap that opened the chest (<c>tau</c>,
    /// <see cref="ChestOpening.Waiting"/> until it comes) and since the tap that takes the rewards (<c>s</c>, negative until it comes). What is
    /// paid was paid before the show began. Lengths are in page units (<see cref="RewardShowLayout.U"/>), 1080 a phone's width.
    /// </para>
    /// </summary>
    public static class RewardShowLook
    {
        // ---- The moments --------------------------------------------------------------------------------------------------

        /// <summary>From the claim: the page darkens as the copy fades over its card, the reward sets out from the right and is there.</summary>
        public const float DarkAt = 0.38f, DarkFor = 0.32f, FlyAt = 0.46f, FlyFor = 0.68f, LandAt = FlyAt + FlyFor;

        /// <summary>A lone reward: its burst (as it slows down), its count, "Tap to claim", and from when a tap takes it.</summary>
        public const float BurstAt = LandAt - 0.14f, CountAt = LandAt - 0.02f, WordsAt = LandAt + 0.46f, TakeFrom = LandAt + 0.22f;

        /// <summary>The words' way up and away.</summary>
        public const float WordsFor = 0.28f, WordsGo = 0.12f;

        /// <summary>From the taking tap: the places slide in, the first reward leaves, the next ones after it, a flight's length.</summary>
        public const float PlacesFor = 0.36f, LeaveAt = 0.20f, LeaveApart = 0.11f, FlightFor = 0.60f;

        /// <summary>The coins of a sum: how many fly, one after another.</summary>
        public const int Coins = 9;

        public const float CoinApart = 0.055f;

        /// <summary>After the last landing: the flash is seen, then the dark lifts and the places slide away.</summary>
        public const float SeenFor = 0.42f, FadeFor = 0.38f, AwayFor = 0.30f;

        /// <summary>How dark the page gets.</summary>
        public const float Dark = 0.86f;

        /// <summary>From when a tap opens the gift chest: it stands (an earlier one is kept until then).</summary>
        public const float OpenFrom = LandAt + 0.06f;

        /// <summary>The seconds since the tap on a chest of <paramref name="count"/> rewards when "Tap to claim" comes, and from when a tap takes them.</summary>
        public static float HeldWordsAt(int count) => ChestOpening.SettledAt + ChestOpening.Later(count) + 0.12f;

        public static float HeldTakeFrom(int count) => ChestOpening.CountAt + ChestOpening.Later(count) + 0.15f;

        /// <summary>When reward <paramref name="i"/> leaves, and when the last of it lands (<paramref name="coins"/>: a sum of coins, flying one by one).</summary>
        public static float Leaves(int i) => LeaveAt + (LeaveApart * i);

        public static float Lands(int i, bool coins) => Leaves(i) + FlightFor + (coins ? CoinApart * (Coins - 1) : 0f);

        /// <summary>The last landing of <paramref name="count"/> rewards, the first of them coins or not.</summary>
        public static float LastLands(int count, bool coins) => Math.Max(Lands(0, coins), Lands(Math.Max(1, count) - 1, coins && count <= 1));

        /// <summary>When the dark begins to lift (the page takes taps again), and when nothing of the show is left.</summary>
        public static float LiftsAt(float lastLands) => lastLands + SeenFor;

        public static float Over(float lastLands) => LiftsAt(lastLands) + Math.Max(FadeFor, AwayFor);

        // ---- The page -----------------------------------------------------------------------------------------------------

        /// <summary>The letters of the words and of a lone reward's count.</summary>
        public const float WordLetters = 84f, CountLetters = 128f;

        /// <summary>The show on a <paramref name="screen"/> with its safe area <paramref name="safe"/>, <paramref name="u"/> pixels a unit.</summary>
        public static RewardShowLayout Layout(Box screen, Box safe, float u)
        {
            float side = Math.Min(560f * u, Math.Min(0.54f * safe.Width, 0.27f * safe.Height));
            float y = safe.Top + (0.435f * safe.Height);

            // The chest's rows between the place that slides in at the top and the button at the bottom.
            float head = 250f * u, foot = 150f * u;
            var sign = Box.FromCenter(safe.CenterX, safe.Top + head - (99f * u), 100f * u, 100f * u);
            var room = new Box(safe.Left, safe.Top, safe.Right, safe.Bottom - foot);
            ChestOpeningLayout chest = ChestOpening.Layout(screen, room, new Box(0f, 0f, 176f * u, 176f * u), sign, u);
            return new RewardShowLayout(screen, safe, u, side, safe.CenterX, y, Math.Min(y + (0.5f * side) + (330f * u), safe.Bottom - foot - (200f * u)), chest);
        }

        /// <summary>The dark over the page, <paramref name="s"/> seconds after the taking tap (below 0: not taken).</summary>
        public static float Darkness(float t, float s, float lastLands) =>
            Dark * Motion.Glide(t, DarkAt, DarkFor) * (s < 0f ? 1f : 1f - Motion.Glide(s, LiftsAt(lastLands), FadeFor));

        /// <summary>How far a place has slid in from outside the screen: 0 out, 1 there, a little past it on the way.</summary>
        public static float Place(float s, float lastLands)
        {
            if (s <= 0f)
            {
                return 0f;
            }

            return Motion.Back(s / PlacesFor, 1.1f) * (1f - Motion.In(Motion.Span(s, LiftsAt(lastLands), AwayFor)));
        }

        /// <summary>A place's swell as things land in it: <paramref name="since"/> seconds after a landing.</summary>
        public static float Landed(float since) => since <= 0f ? 0f : 0.12f * Motion.Bump(since, 0f, 0.24f);

        // ---- The way in ---------------------------------------------------------------------------------------------------

        /// <summary>
        /// A lone reward: its middle, its scale and its turn. It comes from the right, low, over an arc and settles with a swing that rings
        /// out; then it hangs softly.
        /// </summary>
        public static ChestPose Lone(in RewardShowLayout l, float t)
        {
            float w = Motion.Span(t, FlyAt, FlyFor), after = t - LandAt;
            (float x, float y) = LonePath(l, w);
            float hang = 7f * l.U * (float)Math.Sin(2.0 * Math.PI * 0.42 * after) * Motion.Smooth(after / 0.6f);
            float turn = (52f * (1f - Motion.Out(w))) + Motion.Ring(t - (LandAt - 0.16f), -7f, 1.05f, 1.7f);
            float scale = Motion.Mix(0.62f, 1f, Motion.Out(w)) * (1f + (0.13f * Motion.Bump(t, BurstAt, 0.34f)));
            return new ChestPose(x, y + hang, scale, scale, turn, w <= 0f ? 0.0 : 1.0);
        }

        /// <summary>Where a lone reward is after the share <paramref name="w"/> of its way's time.</summary>
        public static (float X, float Y) LonePath(in RewardShowLayout l, float w)
        {
            float k = 1f - (float)Math.Pow(1.0 - Motion.Clamp01(w), 2.3);
            return Curve(l.Screen.Right + (0.62f * l.Side), l.Y + (1.05f * l.Side), l.X + (0.62f * l.Side), l.Y - (0.42f * l.Side), l.X, l.Y, k);
        }

        /// <summary>
        /// The gift chest: from the right on an arc and down onto its ground, then as every chest that has landed and is opened
        /// (<see cref="ChestOpening.Chest"/>).
        /// </summary>
        public static ChestPose Chest(in RewardShowLayout l, ChestRig rig, float t, float tau)
        {
            float w = Motion.Span(t, FlyAt, FlyFor);
            if (w >= 1f)
            {
                return ChestOpening.Chest(l.Chest, rig, ChestTime(t), tau);
            }

            (float x, float y) = ChestPath(l, w);
            float scale = l.Chest.Scale(rig) * Motion.Mix(0.62f, 1f, Motion.Smooth(w)), high = 1f + (0.13f * w * w * w);
            return new ChestPose(x, y, scale * (1f - ((high - 1f) * 0.72f)), scale * high, Motion.Mix(46f, 2f, Motion.Out(w)), w <= 0f ? 0.0 : 1.0);
        }

        /// <summary>The chest's foot after the share <paramref name="w"/> of its way's time: it comes down as a thing that falls.</summary>
        public static (float X, float Y) ChestPath(in RewardShowLayout l, float w)
        {
            ChestOpeningLayout c = l.Chest;
            float k = Motion.Clamp01(w) * (1.3f - (0.3f * Motion.Clamp01(w)));
            return Curve(l.Screen.Right + (300f * c.V), c.Ground + (120f * c.V), c.X + (170f * c.V), c.Ground - (1040f * c.V), c.X, c.Ground, k);
        }

        /// <summary>The chests' own clock (<see cref="ChestOpening"/>) for this show's: they agree from the landing on.</summary>
        public static float ChestTime(float t) => ChestOpening.LandAt + (t - LandAt);

        private static (float X, float Y) Curve(float x0, float y0, float x1, float y1, float x2, float y2, float k)
        {
            float a = (1f - k) * (1f - k), b = 2f * k * (1f - k), c = k * k;
            return ((a * x0) + (b * x1) + (c * x2), (a * y0) + (b * y1) + (c * y2));
        }

        // ---- The burst ----------------------------------------------------------------------------------------------------

        public const int Rays = 18, Stars = 16, Halo = 12;

        /// <summary>Ray <paramref name="i"/> shooting out of a lone reward and gone: its foot, its stretch (across, along) and its turn from upright.</summary>
        public static ChestPose Ray(in RewardShowLayout l, int i, float t)
        {
            float a = t - BurstAt, life = 0.52f + (0.26f * Motion.Vary(1, i)), k = a / life;
            if (k <= 0f || k >= 1f)
            {
                return default;
            }

            double turn = ((360.0 / Rays) * i) + (13.0 * (Motion.Vary(1, i, 1) - 0.5));
            float far = Motion.Mix(0.26f, 0.86f + (0.5f * Motion.Vary(1, i, 2)), Motion.Out(k)) * l.Side, unit = l.Side / 384f;
            double r = turn * Math.PI / 180.0;
            return new ChestPose(l.X + (Math.Sin(r) * far), l.Y - (Math.Cos(r) * far), unit * (0.34f + (0.3f * Motion.Vary(1, i, 3))), unit * Motion.Mix(0.35f, 1.25f, Motion.Out(k * 1.4f)) * (1f - (0.35f * k)), turn, 0.95f * (1f - Motion.Smooth((k - 0.25f) / 0.75f)));
        }

        /// <summary>Ray <paramref name="i"/> of the soft crown that stays behind a lone reward, turning slowly; it goes with the reward (<paramref name="s"/>).</summary>
        public static ChestPose HaloRay(in RewardShowLayout l, int i, float t, float s)
        {
            float on = Motion.Glide(t, BurstAt + 0.1f, 0.6f) * (s < 0f ? 1f : 1f - Motion.Glide(s, 0.05f, 0.3f)), unit = l.Side / 384f;
            return new ChestPose(l.X, l.Y, unit * (i % 2 == 0 ? 0.95f : 0.62f), unit * (i % 2 == 0 ? 1.02f : 0.84f), ((360.0 / Halo) * i) + (9.0 * t), 0.42f * on);
        }

        /// <summary>The glow behind a lone reward, and the white flash as it comes to rest.</summary>
        public static ChestPose Glow(in RewardShowLayout l, float t, float s)
        {
            float on = Motion.Glide(t, BurstAt, 0.35f) * (s < 0f ? 1f : 1f - Motion.Glide(s, 0.05f, 0.3f)), z = l.Side / 192f * (1.75f + (0.45f * Motion.Bump(t, BurstAt, 0.5f)));
            return new ChestPose(l.X, l.Y, z, z, 0.0, 0.9f * on);
        }

        public static ChestPose Flash(in RewardShowLayout l, float t)
        {
            float k = (t - BurstAt) / 0.36f, z = l.Side / 192f * Motion.Mix(0.9f, 2.3f, Motion.Out(k));
            return k <= 0f || k >= 1f ? default : new ChestPose(l.X, l.Y, z, z, 0.0, Motion.Smooth(k / 0.12f) * (1f - Motion.Smooth((k - 0.12f) / 0.88f)));
        }

        /// <summary>Star <paramref name="i"/> thrown out of the burst and falling: its middle, its size beside the sparkle's cell and its turn.</summary>
        public static ChestPose Star(in RewardShowLayout l, int i, float t)
        {
            float a = t - BurstAt - (0.02f * Motion.Vary(2, i)), life = 0.75f + (0.45f * Motion.Vary(2, i, 1)), k = a / life;
            if (k <= 0f || k >= 1f)
            {
                return default;
            }

            double r = (2.0 * Math.PI / Stars * i) + (0.5 * Motion.Vary(2, i, 2));
            float speed = (1.15f + (0.75f * Motion.Vary(2, i, 3))) * l.Side, reach = 0.3f * l.Side;
            float gone = (1f - (float)Math.Exp(-2.6 * a)) / 2.6f;
            float x = l.X + ((float)Math.Cos(r) * (reach + (speed * gone))), y = l.Y + ((float)Math.Sin(r) * (reach + (speed * gone))) + (420f * l.U * a * a);
            float z = l.U * (0.85f + (0.75f * Motion.Vary(2, i, 4))) * Motion.Back(k / 0.2f, 1.6f) * (1f - (0.6f * Motion.Smooth((k - 0.4f) / 0.6f)));
            return new ChestPose(x, y, z, z, 40.0 * a * (i % 2 == 0 ? 1.0 : -1.0), 1f - Motion.Smooth((k - 0.6f) / 0.4f));
        }

        // ---- The words ----------------------------------------------------------------------------------------------------

        /// <summary>"Tap to claim", <paramref name="since"/> seconds after it is due: popping up, breathing a little while it waits, shrinking away with the tap (<paramref name="s"/>).</summary>
        public static float Words(float since, float s)
        {
            float wait = since - WordsFor;
            return since <= 0f || s >= WordsGo ? 0f
                : Motion.Back(since / WordsFor, 2f) * (1f + (0.045f * (float)Math.Sin(2.0 * Math.PI * 0.9 * wait) * Motion.Smooth(wait / 0.3f))) * (s > 0f ? 1f - Motion.In(s / WordsGo) : 1f);
        }

        // ---- The way to its place -----------------------------------------------------------------------------------------

        /// <summary>
        /// A reward on its way from (<paramref name="x0"/>, <paramref name="y0"/>) to its place, <paramref name="s"/> seconds after the taking tap, setting out at
        /// <paramref name="leaves"/>: a breath up, then faster and faster along a curve to one side (<paramref name="side"/>), smaller
        /// and leaning into it. Its scale is beside its own before; it is gone as it lands.
        /// </summary>
        public static ChestPose Flight(float s, float leaves, float x0, float y0, float x1, float y1, float side, float small)
        {
            float w = Motion.Span(s, leaves, FlightFor);
            (float x, float y) = FlightPath(w, x0, y0, x1, y1, side);
            float scale = Motion.Mix(1f, small, Motion.Smooth((w - 0.12f) / 0.88f)) * (1f + (0.12f * Motion.Bump(w, 0f, 0.36f)));
            return new ChestPose(x, y, scale, scale, 16f * side * (float)Math.Sin(Math.PI * w), w >= 1f ? 0.0 : 1.0);
        }

        /// <summary>Where that flight is after the share <paramref name="w"/> of its time.</summary>
        public static (float X, float Y) FlightPath(float w, float x0, float y0, float x1, float y1, float side)
        {
            w = Motion.Clamp01(w);
            float k = w * w * (1.7f - (0.7f * w)), dx = x1 - x0, dy = y1 - y0;
            return Curve(x0, y0, x0 + (0.35f * dx) - (0.24f * side * dy), y0 + (0.35f * dy) + (0.24f * side * dx), x1, y1, k);
        }

        /// <summary>The sparkles a reward leaves behind it: how many of a whole flight, and how long one glows.</summary>
        public const int Trail = 30;

        public const float TrailFor = 0.62f;

        /// <summary>
        /// Sparkle <paramref name="i"/> of a trail <paramref name="since"/> seconds after its flight began, <paramref name="length"/> seconds long: how far along the flight it was left
        /// (the share of its time) and how it glows now: its offset, its size and its alpha (<paramref name="spread"/> pixels wide a trail).
        /// Nothing before it is left and after it is out.
        /// </summary>
        public static (float At, ChestPose Glow) Sparkle(int seed, int i, float since, float length, float spread, float u)
        {
            float at = (i + Motion.Vary(seed, i)) / Trail, a = since - (at * length), life = TrailFor * (0.6f + (0.4f * Motion.Vary(seed, i, 1))), k = a / life;
            if (k <= 0f || k >= 1f)
            {
                return (at, default);
            }

            float dx = (Motion.Vary(seed, i, 2) - 0.5f) * spread, dy = ((Motion.Vary(seed, i, 3) - 0.5f) * spread) + (150f * u * a * a);
            float twinkle = 0.75f + (0.25f * (float)Math.Sin((22.0 * a) + (6.0 * Motion.Vary(seed, i, 5)))), z = u * (0.45f + (0.75f * Motion.Vary(seed, i, 4))) * Motion.Out(k / 0.15f) * (1f - (0.55f * k));
            return (at, new ChestPose(dx, dy, z, z, 30.0 * a, twinkle * (1f - Motion.Smooth((k - 0.45f) / 0.55f))));
        }

        /// <summary>The flash where a reward lands, <paramref name="since"/> seconds after it, about <paramref name="size"/> pixels wide at its most (a coin's is smaller).</summary>
        public static ChestPose LandFlash(float since, float x, float y, float size)
        {
            float k = since / 0.42f, z = size / 192f * Motion.Mix(0.45f, 1f, Motion.Out(k));
            return k <= 0f || k >= 1f ? default : new ChestPose(x, y, z, z, 0.0, 0.95f * (1f - Motion.Smooth(k)));
        }

        public const int LandStars = 8;

        /// <summary>Star <paramref name="i"/> springing out of a landing.</summary>
        public static ChestPose LandStar(int seed, int i, float since, float x, float y, float reach, float u)
        {
            float k = since / (0.36f + (0.2f * Motion.Vary(seed, i)));
            if (k <= 0f || k >= 1f)
            {
                return default;
            }

            double r = (2.0 * Math.PI / LandStars * i) + Motion.Vary(seed, i, 1);
            float far = reach * Motion.Out(k) * (0.7f + (0.3f * Motion.Vary(seed, i, 2))), z = u * (0.6f + (0.5f * Motion.Vary(seed, i, 3))) * (1f - Motion.In(k));
            return new ChestPose(x + (Math.Cos(r) * far), y + (Math.Sin(r) * far), z, z, 0.0, 1f - Motion.Smooth((k - 0.5f) / 0.5f));
        }

        /// <summary>The heap of coins as its coins leave it: it swells and shrinks away with the last of them.</summary>
        public static float Heap(float s, float leaves) =>
            (1f + (0.10f * Motion.Bump(s, leaves - 0.12f, 0.24f))) * (1f - Motion.Smooth((s - leaves) / (CoinApart * (Coins - 1))));

        /// <summary>The coins landed <paramref name="s"/> seconds after the taking tap of a sum of <paramref name="amount"/> that sets out at <paramref name="leaves"/>.</summary>
        public static int Counted(float s, float leaves, int amount)
        {
            float first = leaves + FlightFor, k = Motion.Span(s, first, (CoinApart * (Coins - 1)) + 0.12f);
            return s < first ? 0 : (int)Math.Round(amount * k);
        }
    }
}
