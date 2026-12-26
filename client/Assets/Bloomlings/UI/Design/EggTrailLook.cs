using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>How an egg stands at a moment of its opening: its turn on the nest (degrees), how far round the crack runs (0–1), how long it has been open (negative: whole). A new one is a whole egg at rest.</summary>
    public readonly struct EggPose
    {
        public EggPose(float turn, float crack, float open)
        {
            Turn = turn;
            Crack = crack;
            Open = open;
            IsOpen = open >= 0f;
        }

        public float Turn { get; }

        public float Crack { get; }

        public float Open { get; }

        public bool IsOpen { get; }
    }

    /// <summary>Where a flying piece is, in an egg's units from the egg's middle (y up), its turn (degrees, clockwise), its size and its opacity.</summary>
    public readonly struct EggPiece
    {
        public EggPiece(float x, float y, float turn, float scale, float alpha, int moment = 0)
        {
            X = x;
            Y = y;
            Turn = turn;
            Scale = scale;
            Alpha = alpha;
            Moment = moment;
        }

        public float X { get; }

        public float Y { get; }

        public float Turn { get; }

        public float Scale { get; }

        public float Alpha { get; }

        /// <summary>Which picture of the piece's turn (the shell's top, <see cref="EggTrailLook.Top"/>).</summary>
        public int Moment { get; }
    }

    /// <summary>
    /// Egg Trail, Easter's map page (the owner's word of 2026-12-25: "assemble it on your map", "the eggs more game-like", "we must go from below
    /// upward"): Heart Week's page (<see cref="TrailLook"/>) over a spring meadow, an egg in a nest at each stop. After a win a hare's prints run on
    /// up the trail; an egg they reach rocks, cracks round and opens, its top flying onto the grass, its rewards rising out of it, hanging and
    /// flying away, while the camera comes closer and draws back on the way to the next; the golden egg comes forward over the page, waits for a tap
    /// and gives the event's last rewards. Everything is a function of the seconds since its moment, nothing round shrinks, nothing stands still
    /// between two motions. The places are <see cref="EggTrailData"/>'s, the pictures <see cref="EggTrailSheet"/>'s. Engine-free.
    /// </summary>
    public static class EggTrailLook
    {
        /// <summary>The map: four tiles of 1080 x 2400, the logo's size, each stop's place (an egg in its nest, for taps and tooltips).</summary>
        public static TrailMap Map { get; } = new TrailMap(1080f, 9600f, new[] { "eggtrail-map-1.jpg", "eggtrail-map-2.jpg", "eggtrail-map-3.jpg", "eggtrail-map-4.jpg" }, (1298, 282), Spots());

        /// <summary>An egg's middle over the ground its nest stands on, in egg units.</summary>
        public const float Middle = 0.961f;

        private static TrailSpot[] Spots()
        {
            var spots = new TrailSpot[EggTrailData.Stops.Length / 2];
            for (int k = 0; k < spots.Length; k++)
            {
                bool gold = k == spots.Length - 1;
                float x = EggTrailData.Stops[2 * k], up = EggTrailData.Stops[(2 * k) + 1];
                spots[k] = gold ? new TrailSpot(x, up + 112f, 350f, 262f, false) : new TrailSpot(x, up + 76f, 224f, 188f, false);
            }

            return spots;
        }

        /// <summary>The middle of stop <paramref name="stop"/>'s egg on the map: x and height; its size there (map pixels an egg unit).</summary>
        public static (float X, float Up, float Unit) Egg(int stop)
        {
            float unit = stop == Map.Last ? EggTrailData.GoldUnit : EggTrailData.Unit;
            return (EggTrailData.Stops[2 * stop], EggTrailData.Stops[(2 * stop) + 1] + (Middle * unit), unit);
        }

        // ---- the prints ----

        /// <summary>A win's prints run up the trail in this long, a little after the page comes back; what they reach begins then.</summary>
        public const float WalkDelay = 0.35f, WalkSeconds = 0.85f, Arrive = WalkDelay + WalkSeconds;

        /// <summary>How many of the stretch's <paramref name="prints"/> are trodden with <paramref name="done"/> of its <paramref name="need"/> wins.</summary>
        public static int Trodden(int prints, int done, int need) => need <= 0 || done <= 0 ? 0 : done >= need ? prints : (int)Math.Round(prints * (double)done / need, MidpointRounding.AwayFromZero);

        /// <summary>When print <paramref name="i"/> of a win's (<paramref name="from"/> the first of them, <paramref name="to"/> past the last) comes down, seconds after the page came back.</summary>
        public static float Lands(int i, int from, int to) => WalkDelay + (WalkSeconds * (i - from) / Math.Max(1, to - from));

        /// <summary>A print <paramref name="age"/> seconds after it came down: its size and opacity.</summary>
        public static (float Scale, float Alpha) Print(float age) => age < 0f ? (1f, 0f) : (1.22f - (0.22f * Motion.Out(age / 0.16f)), Motion.Clamp01(age / 0.08f));

        /// <summary>The puff of sand round a print, <paramref name="age"/> seconds after it came down: how far it has spread (0–1), none past 1.</summary>
        public static float Puff(float age) => age < 0f ? 2f : age / 0.5f;

        // ---- a stop's egg ----

        /// <summary>The next egg rocks on its nest now and then: every so often, that long, that far.</summary>
        public const float IdleEvery = 6.5f, IdleSeconds = 1.3f, IdleTurn = 4.5f;

        /// <summary>How the next egg stands <paramref name="t"/> seconds into the page.</summary>
        public static EggPose Idle(float t)
        {
            float s = ((t + IdleEvery - 1.2f) % IdleEvery + IdleEvery) % IdleEvery;
            return new EggPose(t < 0f ? 0f : Motion.Rock(s, IdleTurn, 2.1f, IdleSeconds), 0f, -1f);
        }

        /// <summary>From the prints' arrival: the egg breaks open; its rewards leave, that long after it opened; then the map glides on.</summary>
        public const float Breaks = 0.85f, Leave = 2.15f, GoOn = Breaks + Leave;

        /// <summary>An egg at rest, open long ago.</summary>
        public static readonly EggPose Opened = new EggPose(0f, 1f, 100f);

        /// <summary>The egg the prints reached, <paramref name="s"/> seconds after they did: it rocks two times and a half, breaks as it swings through its middle and rings out from there.</summary>
        public static EggPose Opening(float s)
        {
            float open = s - Breaks;
            float turn = s <= 0f ? 0f : open < 0f ? 6.5f * Motion.Smooth(s / 0.35f) * (float)Math.Sin(2d * Math.PI * 2.5d * s / Breaks) : Motion.Ring(open, -5f, 2.6f, 0.9f);
            return new EggPose(turn, Motion.Smooth(Motion.Span(s, 0.12f, Breaks - 0.17f)), open < 0f ? -1f : open);
        }

        /// <summary>How near the camera has come (0–1) <paramref name="s"/> seconds after the prints' arrival, and how much larger it then shows the map.</summary>
        public static float Near(float s) => Motion.Glide(s, -0.35f, 1.15f) * (1f - Motion.Glide(s, GoOn - 0.1f, 1.5f));

        public static float Zoom(float s) => 1f + (Near(s) * (0.36f + (0.012f * Math.Max(0f, s))));

        /// <summary>The top's turn about itself at the end of its flight beside the nest (degrees), as the rendered moments have it, and how many there are.</summary>
        public const float RestTurn = -118f, GoldTurn = 205f;

        public const int Moments = 10;

        /// <summary>The point the top turns about, over the egg's middle; where it comes to lie; how high it flies; how long.</summary>
        public const float TopY = 0.577f, RestX = -1.34f, RestY = -0.74f, TopHigh = 1.75f, TopSeconds = 0.9f;

        /// <summary>The shell's top <paramref name="open"/> seconds after the egg broke: up and over in one arc, down on the grass beside the nest, where it rocks out.</summary>
        public static EggPiece Top(float open)
        {
            float k = Motion.Clamp01(open / TopSeconds);
            (float x, float y) = Motion.Hop(0f, -TopY, RestX, -RestY, TopHigh, k);
            (int moment, float turn) = Turn(k, RestTurn);
            return new EggPiece(x, -y, turn + Motion.Ring(open - TopSeconds, 11f, 2.1f, 1.1f), 1f, 1f, moment);
        }

        /// <summary>The rendered moment nearest to the share <paramref name="k"/> of a turn of <paramref name="whole"/> degrees, and what is left to turn it by.</summary>
        private static (int Moment, float Turn) Turn(float k, float whole)
        {
            int moment = (int)Math.Round(k * (Moments - 1));
            return (moment, whole * (k - (moment / (Moments - 1f))));
        }

        /// <summary>The light out of an open egg: its strength (0–1) and size (0–1).</summary>
        public static (float Alpha, float Size) Light(float open, float until = 1.55f) => (Motion.Smooth(open / 0.3f) * (1f - Motion.Glide(open, until, 0.9f)), 0.55f + (0.45f * Motion.Out(open / 0.7f)));

        /// <summary>The blossoms thrown up out of the shell and the bits of it: how many; the last of them has faded after <see cref="BurstSeconds"/>.</summary>
        public const int Blossoms = 16, Chips = 9;

        public const float BurstSeconds = 1.9f;

        /// <summary>Blossom or bit <paramref name="i"/> of show <paramref name="seed"/>, <paramref name="open"/> seconds after the egg broke.</summary>
        public static EggPiece Burst(int seed, int i, float open, float strength = 1f)
        {
            float s = open - (0.10f * Motion.Vary(seed, i));
            if (s <= 0f || s >= BurstSeconds)
            {
                return new EggPiece(0f, 0f, 0f, 1f, 0f);
            }

            double a = Math.PI * (0.13d + (0.74d * Motion.Vary(seed, i, 1)));
            float v = (4.0f + (3.4f * Motion.Vary(seed, i, 2))) * strength;
            (float x, float y) = Motion.Thrown((float)Math.Cos(a) * v * 0.62f, (float)-Math.Sin(a) * v, 8.2f * strength, s);
            return new EggPiece(x, 0.35f - y, 300f * (Motion.Vary(seed, i, 3) - 0.5f) * s, 0.7f + (0.6f * Motion.Vary(seed, i, 4)), 1f - Motion.Glide(s, 1.05f, 0.8f));
        }

        // ---- the rewards ----

        /// <summary>A reward comes out this long after the one before, takes this long to its place, and is this large there (egg units).</summary>
        public const float RewardEvery = 0.16f, RewardRises = 0.6f, RewardSize = 1.75f;

        /// <summary>From one reward of a row of <paramref name="count"/> to the next, and half the row with its pictures and counts (egg units).</summary>
        public static float RowStep(int count) => count > 3 ? 1.55f : 1.95f;

        public static float RowHalf(int count) => ((count - 1) * RowStep(count) / 2f) + (0.65f * RewardSize);

        /// <summary>How far a row over an egg at <paramref name="x"/> moves (egg units) so that all of it stays between <paramref name="left"/> and <paramref name="right"/>, an egg unit being <paramref name="unit"/> there.</summary>
        public static float RowLean(int count, float x, float left, float right, float unit)
        {
            float half = RowHalf(count) * unit;
            return (2f * half > right - left ? ((left + right) / 2f) - x : Math.Clamp(x, left + half, right - half) - x) / unit;
        }

        /// <summary>
        /// Reward <paramref name="i"/> of <paramref name="count"/> out of a stop's egg, <paramref name="open"/> seconds after it broke: up out of the shell to
        /// its place over it, swaying there, then away upward. Egg units from the egg's middle; <paramref name="lean"/> moves the row (an egg near the screen's side).
        /// </summary>
        public static EggPiece Reward(int i, int count, float open, float lean)
        {
            float a = open - 0.06f - (RewardEvery * i);
            if (a <= 0f)
            {
                return new EggPiece(0f, 0f, 0f, 0f, 0f);
            }

            float k = Motion.Smooth(a / RewardRises), row = (i - ((count - 1) / 2f)) * RowStep(count);
            float x = (row + lean) * k, y = Motion.Mix(0.15f, 2.65f, k) + (0.75f * (float)Math.Sin(Math.PI * k)) + (0.07f * k * (float)Math.Sin(a * 3.1f));
            float away = Motion.In(Motion.Span(open, Leave - 0.25f + (0.10f * i), 0.75f));
            return new EggPiece(x, y + (13f * away), 0f, 0.16f + (0.84f * Motion.Back(a / 0.62f, 1.5f)), Motion.Clamp01(a / 0.1f) * (1f - Motion.Glide(away, 0.35f, 0.6f)));
        }

        /// <summary>The check on an opened egg: its size after <paramref name="open"/> seconds.</summary>
        public static float Check(float open) => open < 1.6f ? 0f : Motion.Back((open - 1.6f) / 0.4f);

        // ---- the golden egg ----

        /// <summary>The golden egg's way: forward over the darkening page; its breaking after the tap; its last reward out; the button.</summary>
        public const float GoldForward = 1.0f, GoldBreaks = 0.85f, GoldAvatars = 1.05f, GoldButton = 2.7f;

        /// <summary>How far forward the golden egg is (0–1), <paramref name="s"/> seconds after its last win was shown.</summary>
        public static float Forward(float s) => Motion.Glide(s, 0f, GoldForward);

        /// <summary>The golden egg waiting for its tap, <paramref name="s"/> seconds after it began to come forward: it rocks as it arrives and then every few seconds.</summary>
        public static EggPose GoldWaits(float s) => new EggPose(s < GoldForward ? 0f : Motion.Rock((s - GoldForward) % 5.5f, 2.6f, 2.1f, 1.3f), 0f, -1f);

        /// <summary>The golden egg <paramref name="s"/> seconds after its tap.</summary>
        public static EggPose GoldOpening(float s)
        {
            float open = s - GoldBreaks;
            float turn = s <= 0f ? 0f : open < 0f ? 4.2f * Motion.Smooth(s / 0.35f) * (float)Math.Sin(2d * Math.PI * 2.5d * s / GoldBreaks) : Motion.Ring(open, -3.4f, 2.4f, 1f);
            return new EggPose(turn, Motion.Smooth(Motion.Span(s, 0.08f, GoldBreaks - 0.13f)), open < 0f ? -1f : open);
        }

        /// <summary>The golden egg's crowned top: up, over and out of the screen in one arc; gone (alpha 0) once out.</summary>
        public static EggPiece GoldTop(float open)
        {
            const float Out = 1.5f;
            float k = Motion.Clamp01(open / Out);
            (float x, float y) = Motion.Thrown(3.3f, -7.4f, 9.2f, Math.Max(0f, open));
            (int moment, float turn) = Turn(k, GoldTurn);
            return new EggPiece(x, TopY - y, turn, 1f, open < 0f || open >= Out ? 0f : 1f, moment);
        }

        /// <summary>A wing's beat (degrees up): slow while it waits, two strong ones as the egg opens.</summary>
        public static float Wing(float s, float open) => (3.5f * (float)Math.Sin(s * 4.2f)) + Motion.Ring(open, 20f, 2.2f, 1.6f);

        // ---- the golden egg's page, in the safe area ----

        /// <summary>Where the golden egg stands forward: its middle and its size (screen pixels an egg unit).</summary>
        public static (float X, float Y, float Unit) GoldPlace(Box safe) => (safe.CenterX, safe.Top + (0.665f * safe.Height), Math.Min(0.245f * safe.Width, 0.122f * safe.Height));

        /// <summary>Reward <paramref name="i"/> of <paramref name="count"/> over the open golden egg: a row that bows a little.</summary>
        public static Box GoldReward(Box safe, int i, int count)
        {
            float side = Math.Min(0.165f * safe.Width, 0.082f * safe.Height), step = Math.Min(0.19f * safe.Width, (safe.Width - side) / Math.Max(1, count)), off = i - ((count - 1) / 2f);
            return Box.FromCenter(safe.CenterX + (off * step), safe.Top + ((0.445f + (0.010f * Math.Abs(off))) * safe.Height), side, side);
        }

        /// <summary>Avatar <paramref name="i"/> of <paramref name="count"/> to choose, over the rewards.</summary>
        public static Box GoldAvatar(Box safe, int i, int count)
        {
            float size = Math.Min(Math.Min(0.27f * safe.Width, 0.135f * safe.Height), 0.94f * safe.Width / (1f + (1.42f * (count - 1))));
            return Box.FromCenter(safe.CenterX + ((i - ((count - 1) / 2f)) * size * 1.42f), safe.Top + (0.262f * safe.Height), size, size);
        }

        public static Box GoldCollect(Box safe) => Box.FromCenter(safe.CenterX, safe.Bottom - (0.075f * safe.Height), Math.Min(0.52f * safe.Width, 0.26f * safe.Height), 0.070f * safe.Height);

        // ---- what moves over the map ----

        /// <summary>The butterflies: how many there are over the whole map.</summary>
        public const int Butterflies = 12;

        /// <summary>Butterfly <paramref name="i"/> <paramref name="t"/> seconds into the page: its place on the map (x, height), its turn, and how far its wings are open (0.25–1).</summary>
        public static (float X, float Up, float Turn, float Open) Butterfly(int i, float t)
        {
            float a = (t * (0.50f + (0.07f * (i % 4)))) + (i * 2.4f);
            float x = 540f + (430f * (float)Math.Sin(a * 0.61f)) + (40f * (float)Math.Sin(a * 2.3f));
            float up = 420f + (i * 770f) + (170f * (float)Math.Sin(a * 0.83f)) + (22f * (float)Math.Sin(a * 3.1f));
            float dx = (430f * 0.61f * (float)Math.Cos(a * 0.61f)) + (92f * (float)Math.Cos(a * 2.3f)), dy = (170f * 0.83f * (float)Math.Cos(a * 0.83f)) + (68f * (float)Math.Cos(a * 3.1f));
            float turn = (float)(Math.Atan2(dx, dy + 220f) * 180d / Math.PI);
            return (x, up, turn, 0.62f + (0.38f * (float)Math.Cos((t * 16f) + (i * 1.7f))));
        }

        /// <summary>The mill's sails turn this many degrees a second.</summary>
        public const float SailsTurn = 24f;
    }
}
