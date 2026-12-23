using System;
using System.Collections.Generic;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>Where a piece of a bubble's picture is drawn: before the rest of it, over it, or only as the mask of a glint.</summary>
    public enum BubbleLayer
    {
        Behind,
        Over,
        Glint,
    }

    /// <summary>
    /// A moving part of a bubble's picture (<see cref="BubbleRig"/>): its cell in the sheet, its place in the picture, the point it turns
    /// and grows about, and for one that narrows (a wing) the lean of the line it narrows toward, in degrees clockwise from upright.
    /// Everything in the sheet's pixels, the places from the picture's top left corner.
    /// </summary>
    public sealed class BubblePart
    {
        public BubblePart(string name, BubbleLayer layer, Box cell, Box at, float pivotX, float pivotY, float axis)
        {
            Name = name;
            Layer = layer;
            Cell = cell;
            At = at;
            PivotX = pivotX;
            PivotY = pivotY;
            Axis = axis;
        }

        public string Name { get; }

        public BubbleLayer Layer { get; }

        public Box Cell { get; }

        public Box At { get; }

        public float PivotX { get; }

        public float PivotY { get; }

        public float Axis { get; }
    }

    /// <summary>
    /// A bubble's picture taken apart (<c>tools/home-bubbles/bubble_sheet.py</c>): the rest of it, its moving parts' places filled in,
    /// and the parts. Laid over the rest at rest they give the owner's picture back.
    /// </summary>
    public sealed class BubbleRig
    {
        public BubbleRig(string picture, float width, float height, Box cell, Box at, params BubblePart[] parts)
        {
            Picture = picture;
            Width = width;
            Height = height;
            Cell = cell;
            At = at;
            Parts = parts;
        }

        /// <summary>The owner's picture it is made of (<c>Decor/&lt;picture&gt;.png</c>).</summary>
        public string Picture { get; }

        public float Width { get; }

        public float Height { get; }

        public Box Cell { get; }

        public Box At { get; }

        public IReadOnlyList<BubblePart> Parts { get; }

        /// <summary>The part called <paramref name="name"/>, or −1.</summary>
        public int IndexOf(string name)
        {
            for (int i = 0; i < Parts.Count; i++)
            {
                if (Parts[i].Name == name)
                {
                    return i;
                }
            }

            return -1;
        }
    }

    /// <summary>How a move runs over its time: <see cref="Bump"/> goes out and comes back, softly at both ends; <see cref="Swing"/> goes to one side and the other, dying away.</summary>
    public enum BubbleWave
    {
        Bump,
        Swing,
    }

    /// <summary>
    /// One small move of an act: which part (null: the whole picture), when it starts and how long it takes (seconds), how many times it
    /// goes there and back, and how far at the most: a turn in degrees (clockwise), growth across and up (shares of the part), and a shift
    /// (shares of the picture's width and height; down is positive).
    /// </summary>
    public sealed class BubbleMove
    {
        public BubbleMove(string? part, BubbleWave wave, float start, float length, int times = 1, float turn = 0f, float wide = 0f, float high = 0f, float right = 0f, float down = 0f)
        {
            Part = part;
            Wave = wave;
            Start = start;
            Length = length;
            Times = times;
            Turn = turn;
            Wide = wide;
            High = high;
            Right = right;
            Down = down;
        }

        public string? Part { get; }

        public BubbleWave Wave { get; }

        public float Start { get; }

        public float Length { get; }

        public int Times { get; }

        public float Turn { get; }

        public float Wide { get; }

        public float High { get; }

        public float Right { get; }

        public float Down { get; }
    }

    /// <summary>
    /// A light or a drop of an act: a <see cref="Glint"/> (a slanted band of light running once over a mask of the sheet), a
    /// <see cref="Star"/> (a little four-pointed sparkle coming and going), a <see cref="Glow"/> (a soft warm light swelling and fading), a
    /// <see cref="Bead"/> (a small pale bubble rising) and a <see cref="Drop"/> (a drop of water falling).
    /// </summary>
    public enum BubbleLightKind
    {
        Glint,
        Star,
        Glow,
        Bead,
        Drop,
    }

    /// <summary>
    /// One light of an act: its kind, the part a glint runs over, the part it goes along with (null: the picture), its place in tenths of
    /// the picture (a bead and a drop travel from Y to ToY), its size (a share of the picture's width) and its time.
    /// </summary>
    public sealed class BubbleLight
    {
        private BubbleLight(BubbleLightKind kind, string? part, string? with, float x, float y, float toY, float size, float start, float length)
        {
            Kind = kind;
            Part = part;
            With = with;
            X = x;
            Y = y;
            ToY = toY;
            Size = size;
            Start = start;
            Length = length;
        }

        public BubbleLightKind Kind { get; }

        public string? Part { get; }

        public string? With { get; }

        public float X { get; }

        public float Y { get; }

        public float ToY { get; }

        public float Size { get; }

        public float Start { get; }

        public float Length { get; }

        public static BubbleLight Glint(string part, float start, float length, string? with = null) => new BubbleLight(BubbleLightKind.Glint, part, with, 0f, 0f, 0f, 0f, start, length);

        public static BubbleLight Star(float x, float y, float size, float start, float length = 0.5f) => new BubbleLight(BubbleLightKind.Star, null, null, x, y, y, size, start, length);

        public static BubbleLight Glow(float x, float y, float size, float start, float length) => new BubbleLight(BubbleLightKind.Glow, null, null, x, y, y, size, start, length);

        public static BubbleLight Bead(float x, float y, float toY, float size, float start, float length) => new BubbleLight(BubbleLightKind.Bead, null, null, x, y, toY, size, start, length);

        public static BubbleLight Drop(float x, float y, float toY, float size, float start, float length) => new BubbleLight(BubbleLightKind.Drop, null, null, x, y, toY, size, start, length);
    }

    /// <summary>A bubble's act: its small moves and its lights, all over within <see cref="Seconds"/>.</summary>
    public sealed class BubbleAct
    {
        public BubbleAct(string? picture, BubbleMove[] moves, params BubbleLight[] lights)
        {
            Picture = picture;
            Moves = moves;
            Lights = lights;
            foreach (BubbleMove m in moves)
            {
                Seconds = Math.Max(Seconds, m.Start + m.Length);
            }

            foreach (BubbleLight l in lights)
            {
                Seconds = Math.Max(Seconds, l.Start + l.Length);
            }
        }

        public string? Picture { get; }

        public IReadOnlyList<BubbleMove> Moves { get; }

        public IReadOnlyList<BubbleLight> Lights { get; }

        public float Seconds { get; }
    }

    /// <summary>Where a part (or the whole picture) is at a moment: its turn in degrees, its growth across and up, its shift in shares of the picture.</summary>
    public readonly struct BubblePose
    {
        public BubblePose(float turn, float scaleX, float scaleY, float right, float down)
        {
            Turn = turn;
            ScaleX = scaleX;
            ScaleY = scaleY;
            Right = right;
            Down = down;
        }

        public float Turn { get; }

        public float ScaleX { get; }

        public float ScaleY { get; }

        public float Right { get; }

        public float Down { get; }

        public static BubblePose Rest => new BubblePose(0f, 1f, 1f, 0f, 0f);

        public bool AtRest => Turn == 0f && ScaleX == 1f && ScaleY == 1f && Right == 0f && Down == 0f;
    }

    /// <summary>
    /// The idle life of Home's bubbles (the owner's word of 2026-12-23: "work on the idle animations of all the bubbles; super small, just
    /// catching the eye a little; Heart Week's chest, say: a glint over the heart and the wings flap once, and that is all; and so from
    /// time to time"). Every bubble has one act of its own, about a second long: a part of its picture moves a little
    /// (<see cref="BubbleIdleSheet"/>) or a light runs over it, then it rests. The bubbles take turns (<see cref="Since"/>), so about one
    /// moves at a time and never two neighbours one after the other. Pure functions of the seconds since Home was shown.
    /// </summary>
    public static class BubbleIdle
    {
        /// <summary>The first act starts this long after Home shows (its bar fills before).</summary>
        public const float FirstAfter = 1.2f;

        /// <summary>From one bubble's act to the next one's, and the shortest a bubble rests between two of its own (with few bubbles on Home).</summary>
        public const float Step = 0.95f, LeastCycle = 9f;

        /// <summary>A bubble that calls (a reward waits in it) plays its act this often, with a small hop.</summary>
        public const float CallEvery = 6f;

        /// <summary>The small hop of a bubble that calls: its height (a share of the picture's) and its time.</summary>
        public const float CallHop = 0.05f, CallHopSeconds = 0.42f;

        /// <summary>How long until a bubble's act comes round again with <paramref name="count"/> bubbles on Home.</summary>
        public static float Cycle(int count) => Math.Max(LeastCycle, count * Step);

        /// <summary>
        /// The turn of bubble <paramref name="index"/> of <paramref name="count"/>, 0 first: a stride through the list that shares no
        /// divisor with its length, so every bubble gets its own turn and the next one is always somewhere else on Home.
        /// </summary>
        public static int Turn(int index, int count)
        {
            if (count <= 2)
            {
                return index;
            }

            int stride = Math.Max(1, (int)Math.Round(count * 0.38));
            while (Divisor(stride, count) != 1)
            {
                stride++;
            }

            return index * stride % count;
        }

        /// <summary>
        /// Seconds since bubble <paramref name="index"/>'s last act began, <paramref name="seconds"/> after Home was shown (negative before
        /// its first one).
        /// </summary>
        public static float Since(float seconds, int index, int count, bool calling)
        {
            float cycle = Cycle(count), every = calling ? CallEvery : cycle;
            float t = seconds - FirstAfter - ((Turn(index, count) * cycle / Math.Max(1, count)) % every);
            return t < 0f ? t : t % every;
        }

        /// <summary>The act of the bubble showing <paramref name="picture"/>: its own, or a small nod for a picture that has none yet.</summary>
        public static BubbleAct Of(string? picture) => picture != null && ByPicture.TryGetValue(picture, out BubbleAct? act) ? act : Nod;

        /// <summary>The picture's moving parts, or null for one drawn whole.</summary>
        public static BubbleRig? Rig(string? picture) => picture != null && Rigs.TryGetValue(picture, out BubbleRig? rig) ? rig : null;

        /// <summary>Where <paramref name="part"/> (null: the whole picture) is <paramref name="t"/> seconds into the act.</summary>
        public static BubblePose Pose(BubbleAct act, string? part, float t)
        {
            if (t <= 0f || t >= act.Seconds)
            {
                return BubblePose.Rest;
            }

            float turn = 0f, sx = 1f, sy = 1f, right = 0f, down = 0f;
            for (int i = 0; i < act.Moves.Count; i++)
            {
                BubbleMove m = act.Moves[i];
                if (m.Part != part)
                {
                    continue;
                }

                float k = Wave(m.Wave, (t - m.Start) / m.Length, m.Times);
                turn += m.Turn * k;
                sx += m.Wide * k;
                sy += m.High * k;
                right += m.Right * k;
                down += m.Down * k;
            }

            return new BubblePose(turn, sx, sy, right, down);
        }

        /// <summary>A move's course at <paramref name="u"/> (0 its start, 1 its end; at rest outside).</summary>
        public static float Wave(BubbleWave wave, float u, int times)
        {
            if (u <= 0f || u >= 1f)
            {
                return 0f;
            }

            float s = (float)Math.Sin(u * Math.PI * times * (wave == BubbleWave.Swing ? 2 : 1));
            if (wave == BubbleWave.Bump)
            {
                return s * s;
            }

            // Swings softly off and dies away.
            float off = Math.Min(1f, u / 0.12f);
            return s * off * (1f - u) * (1f - (0.35f * u));
        }

        /// <summary>A light's course: 0 to 1 over its time, or −1 while it is not there.</summary>
        public static float Course(BubbleLight light, float t)
        {
            float u = (t - light.Start) / light.Length;
            return u <= 0f || u >= 1f ? -1f : u;
        }

        /// <summary>How bright a light is at <paramref name="u"/> of its course.</summary>
        public static float Brightness(BubbleLight light, float u)
        {
            float s = (float)Math.Sin(u * Math.PI);
            switch (light.Kind)
            {
                case BubbleLightKind.Bead:
                case BubbleLightKind.Drop:
                    return Math.Min(1f, s * 2.5f);
                case BubbleLightKind.Glow:
                    return s * s;
                default:
                    return s;
            }
        }

        /// <summary>Half a glint's band across, as a share of its mask's width, its lean (to the right going up, a share of the height) and its peak.</summary>
        public const float GlintHalf = 0.3f, GlintLean = 0.45f, GlintPeak = 0.8f;

        /// <summary>
        /// How bright a glint is at a point of its mask (<paramref name="x"/>, <paramref name="y"/> 0 to 1 from the top left),
        /// <paramref name="u"/> of its way across: a band leaning to the right, bright in its middle, gone at both ends of the way.
        /// </summary>
        public static float GlintAt(float x, float y, float u)
        {
            float eased = u * u * (3f - (2f * u));
            float across = x - (GlintLean * (1f - y));
            float middle = -GlintLean - GlintHalf + (eased * (1f + GlintLean + (2f * GlintHalf)));
            float d = Math.Abs(across - middle) / GlintHalf;
            return d >= 1f ? 0f : GlintPeak * (1f - d) * (1f - d) * (1f + (2f * d));
        }

        /// <summary>The small hop of a bubble that calls, <paramref name="t"/> seconds into its act: its lift, a share of the picture's height.</summary>
        public static float Hop(float t)
        {
            if (t <= 0f || t >= CallHopSeconds)
            {
                return 0f;
            }

            return CallHop * (float)Math.Sin(t / CallHopSeconds * Math.PI);
        }

        private static int Divisor(int a, int b)
        {
            while (b != 0)
            {
                (a, b) = (b, a % b);
            }

            return a;
        }

        private static BubbleMove Bump(string? part, float start, float length, int times = 1, float turn = 0f, float wide = 0f, float high = 0f, float right = 0f, float down = 0f) =>
            new BubbleMove(part, BubbleWave.Bump, start, length, times, turn, wide, high, right, down);

        private static BubbleMove Swing(string? part, float start, float length, int times, float turn) =>
            new BubbleMove(part, BubbleWave.Swing, start, length, times, turn);

        private static BubbleMove[] Moves(params BubbleMove[] moves) => moves;

        /// <summary>A bubble whose picture has no act of its own yet: it nods.</summary>
        public static readonly BubbleAct Nod = new BubbleAct(null, Moves(Swing(null, 0f, 0.9f, 2, 3f), Bump(null, 0f, 0.45f, 1, wide: 0.02f, high: 0.03f)));

        /// <summary>Every bubble's act.</summary>
        public static readonly BubbleAct[] Acts =
        {
            // A glint over the heart, and the wings flap once (the owner's own example).
            new BubbleAct(
                "bubble-heartweek",
                Moves(
                    Bump("wing left", 0.4f, 0.34f, 1, turn: 13f), Bump("wing right", 0.4f, 0.34f, 1, turn: -13f),
                    Bump("wing left", 0.7f, 0.34f, 1, turn: -5f), Bump("wing right", 0.7f, 0.34f, 1, turn: 5f)),
                BubbleLight.Glint("heart", 0f, 0.6f)),

            // The ticket's heart beats once, its little wings flutter.
            new BubbleAct(
                "bubble-bloompass",
                Moves(
                    Bump("heart", 0f, 0.4f, 1, wide: 0.06f, high: 0.06f),
                    Bump("wing left", 0.2f, 0.6f, 2, turn: 13f), Bump("wing right", 0.2f, 0.6f, 2, turn: -13f))),

            // The band gives under the acorn and tosses it up a little.
            new BubbleAct(
                "bubble-slingshot",
                Moves(
                    Bump("acorn", 0f, 0.36f, 1, down: 0.018f), Bump("acorn", 0.28f, 0.42f, 1, down: -0.06f),
                    Bump("acorn", 0.68f, 0.24f, 1, down: -0.014f), Swing("acorn", 0.3f, 0.7f, 1, -11f))),

            // The sprout stretches up and sways.
            new BubbleAct(
                "bubble-garden",
                Moves(Bump("sprout", 0f, 0.45f, 1, wide: -0.03f, high: 0.08f), Swing("sprout", 0.2f, 0.95f, 2, 8f))),

            // The nectar's own stars twinkle one after another, two bubbles rise in it.
            new BubbleAct(
                "bubble-nectar",
                Moves(),
                BubbleLight.Star(4.4f, 6.85f, 0.2f, 0f), BubbleLight.Star(7.1f, 6.45f, 0.17f, 0.24f), BubbleLight.Star(4.33f, 5.3f, 0.13f, 0.5f),
                BubbleLight.Bead(5.6f, 7.9f, 5.5f, 0.042f, 0.1f, 0.9f), BubbleLight.Bead(6.3f, 7.3f, 5.3f, 0.03f, 0.35f, 0.8f)),

            // The drop draws out, as if to fall, and springs back.
            new BubbleAct(
                "bubble-droplet",
                Moves(
                    Bump("drop", 0f, 0.56f, 1, wide: -0.06f, high: 0.1f), Bump("drop", 0.42f, 0.34f, 1, wide: 0.05f, high: -0.07f),
                    Bump("drop", 0.7f, 0.28f, 1, wide: -0.02f, high: 0.03f))),

            // Its clear wings buzz.
            new BubbleAct(
                "bubble-ladybug",
                Moves(Bump("wing left", 0f, 0.75f, 4, turn: 13f), Bump("wing right", 0f, 0.75f, 4, turn: -13f))),

            // Both butterflies close and open their wings, one after the other.
            new BubbleAct(
                "bubble-butterfly",
                Moves(
                    Bump("orange left", 0f, 0.8f, 2, wide: -0.26f), Bump("orange right", 0f, 0.8f, 2, wide: -0.26f),
                    Bump("blue left", 0.34f, 0.66f, 2, wide: -0.34f), Bump("blue right", 0.34f, 0.66f, 2, wide: -0.34f))),

            // The can tips, two drops fall, the flower's middle swells.
            new BubbleAct(
                "bubble-flowerpop",
                Moves(Bump("can", 0f, 0.95f, 1, turn: -8f), Bump("core", 0.72f, 0.42f, 1, wide: 0.07f, high: 0.07f)),
                BubbleLight.Drop(3.75f, 7.75f, 9.1f, 0.05f, 0.34f, 0.36f), BubbleLight.Drop(4.15f, 7.95f, 9.2f, 0.042f, 0.5f, 0.34f)),

            // The set's sprout sways, a glint crosses its screen.
            new BubbleAct(
                "bubble-noads",
                Moves(Swing("sprout", 0f, 1f, 2, 11f)),
                BubbleLight.Glint("screen", 0.3f, 0.65f)),

            // The lotus opens a little with a sparkle on its middle, then the bow puffs.
            new BubbleAct(
                "bubble-daily",
                Moves(Bump("lotus", 0f, 0.55f, 1, wide: 0.045f, high: 0.055f), Bump("bow", 0.5f, 0.42f, 1, wide: 0.05f, high: 0.05f)),
                BubbleLight.Star(6.6f, 3.35f, 0.26f, 0.2f, 0.55f)),

            // Drop waves the coin, which glints.
            new BubbleAct(
                "bubble-offer-bloom-chest",
                Moves(Swing("hand", 0f, 1f, 2, -9f)),
                BubbleLight.Glint("coin", 0.3f, 0.6f, "hand")),

            // The snail's eyes on their stalks wiggle, the coin glints.
            new BubbleAct(
                "bubble-lucky",
                Moves(Swing("stalk left", 0f, 0.9f, 2, -14f), Swing("stalk right", 0.08f, 0.9f, 2, 14f)),
                BubbleLight.Glint("coin", 0.45f, 0.6f)),

            // The candles glow up, a sparkle on each glass, the roses stir.
            new BubbleAct(
                "bubble-rooftop",
                Moves(Swing("roses", 0f, 1.1f, 2, 5f)),
                BubbleLight.Glow(4.35f, 3.3f, 0.3f, 0f, 1.1f), BubbleLight.Glow(5.65f, 3.3f, 0.3f, 0.1f, 1.1f),
                BubbleLight.Star(3.6f, 2.35f, 0.16f, 0.25f), BubbleLight.Star(6.38f, 2.35f, 0.16f, 0.5f)),

            // The pirate's scarf flutters, his gold twinkles.
            new BubbleAct(
                "bubble-treasure",
                Moves(Swing("scarf", 0f, 1f, 2, 13f)),
                BubbleLight.Star(4.1f, 6.35f, 0.2f, 0.15f), BubbleLight.Star(6.9f, 6.65f, 0.16f, 0.42f)),

            // The flag waves, the snail's eyes follow.
            new BubbleAct(
                "bubble-gardenrace",
                Moves(Swing("flag", 0f, 1.05f, 2, 11f), Swing("stalk left", 0.12f, 0.9f, 2, -9f), Swing("stalk right", 0.18f, 0.9f, 2, 9f))),

            // The balloon rises a little and comes down, its basket swinging.
            new BubbleAct(
                "bubble-balloonbattle",
                Moves(Bump(null, 0f, 1.25f, 1, down: -0.035f), Swing("basket", 0.1f, 1.15f, 2, 6f))),

            // The hen's comb shakes, the egg glints.
            new BubbleAct(
                "bubble-easter",
                Moves(Swing("comb", 0f, 0.8f, 2, 10f)),
                BubbleLight.Glint("egg", 0.3f, 0.65f)),

            // The pennant on the tent flutters.
            new BubbleAct(
                "bubble-summer-fest",
                Moves(Bump("flag", 0f, 1f, 3, wide: -0.2f), Swing("flag", 0f, 1f, 2, 12f))),

            // The shirt sways on its hanger, the paint sparkles.
            new BubbleAct(
                "bubble-looks",
                Moves(Swing(null, 0f, 0.95f, 2, 3.5f)),
                BubbleLight.Star(8.95f, 2.3f, 0.2f, 0.3f)),

            // The little sun rises over the board, a glint runs over its tiles.
            new BubbleAct(
                "promo-challenge-board",
                Moves(Bump("sun", 0f, 0.55f, 1, wide: 0.09f, high: 0.14f)),
                BubbleLight.Glint("board", 0.25f, 0.75f)),
        };

        private static readonly Dictionary<string, BubbleAct> ByPicture = ActsByPicture();

        private static readonly Dictionary<string, BubbleRig> Rigs = RigsByPicture();

        private static Dictionary<string, BubbleAct> ActsByPicture()
        {
            var map = new Dictionary<string, BubbleAct>(StringComparer.Ordinal);
            foreach (BubbleAct act in Acts)
            {
                map.Add(act.Picture!, act);
            }

            return map;
        }

        private static Dictionary<string, BubbleRig> RigsByPicture()
        {
            var map = new Dictionary<string, BubbleRig>(StringComparer.Ordinal);
            foreach (BubbleRig rig in BubbleIdleSheet.Rigs)
            {
                map.Add(rig.Picture, rig);
            }

            return map;
        }
    }
}
