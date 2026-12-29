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

    /// <summary>
    /// How a move runs over its time: <see cref="Bump"/> goes out and comes back, softly at both ends; <see cref="Swing"/> goes to one side
    /// and the other, dying away; <see cref="Hold"/> goes out, stays there and comes back; <see cref="Round"/> goes one way only (for a whole
    /// turn, which ends as it began).
    /// </summary>
    public enum BubbleWave
    {
        Bump,
        Swing,
        Hold,
        Round,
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

    /// <summary>
    /// A bubble's act: its small moves and its lights, all over within <see cref="Seconds"/>. The whole picture turns and grows about
    /// (<see cref="PivotX"/>, <see cref="PivotY"/>), in tenths of it: its foot's middle unless <see cref="About"/> says otherwise.
    /// </summary>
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

        public float PivotX { get; private set; } = 5f;

        public float PivotY { get; private set; } = 10f;

        /// <summary>The act with the whole picture turning about another point (tenths of it).</summary>
        public BubbleAct About(float x, float y)
        {
            PivotX = x;
            PivotY = y;
            return this;
        }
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
    /// time to time"; then: "a touch more animation, and not all of them should glint; some individuality"). Every bubble has one act of its
    /// own, a second or so long, in the character of what it shows: the picture and its parts (<see cref="BubbleIdleSheet"/>) make one
    /// gesture, then it rests. Only the Heart Week heart, the pirate's gold and the candles shine. The bubbles take turns (<see cref="Since"/>), so about one
    /// moves at a time and never two neighbours one after the other. Pure functions of the seconds since Home was shown.
    /// </summary>
    public static class BubbleIdle
    {
        /// <summary>The first act starts this long after Home shows (its bar fills before).</summary>
        public const float FirstAfter = 1.2f;

        /// <summary>From one bubble's act to the next one's, and the shortest a bubble rests between two of its own (with few bubbles on Home).</summary>
        public const float Step = 0.85f, LeastCycle = 8f;

        /// <summary>A bubble that calls (a reward waits in it) plays its act this often, with a small hop.</summary>
        public const float CallEvery = 6f;

        /// <summary>The small hop of a bubble that calls: its height (a share of the picture's) and its time.</summary>
        public const float CallHop = 0.06f, CallHopSeconds = 0.42f;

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

            if (wave == BubbleWave.Round)
            {
                return u * u * (3f - (2f * u)) * times;
            }

            if (wave == BubbleWave.Hold)
            {
                float k = Math.Min(1f, Math.Min(u, 1f - u) / 0.22f);
                return k * k * (3f - (2f * k));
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

        private static BubbleMove Swing(string? part, float start, float length, int times, float turn = 0f, float right = 0f) =>
            new BubbleMove(part, BubbleWave.Swing, start, length, times, turn, right: right);

        private static BubbleMove Hold(string? part, float start, float length, float wide = 0f, float high = 0f) =>
            new BubbleMove(part, BubbleWave.Hold, start, length, 1, wide: wide, high: high);

        private static BubbleMove Round(string? part, float start, float length) => new BubbleMove(part, BubbleWave.Round, start, length, 1, 360f);

        private static BubbleMove[] Moves(params BubbleMove[] moves) => moves;

        /// <summary>A bubble whose picture has no act of its own yet: it nods.</summary>
        public static readonly BubbleAct Nod = new BubbleAct(null, Moves(Swing(null, 0f, 0.9f, 2, 3f), Bump(null, 0f, 0.45f, 1, wide: 0.02f, high: 0.03f)));

        /// <summary>Every bubble's act.</summary>
        public static readonly BubbleAct[] Acts =
        {
            // A glint over the heart, and one good flap of the wings lifts the chest (the owner's own example).
            new BubbleAct(
                "bubble-heartweek",
                Moves(
                    Bump("wing left", 0.4f, 0.4f, turn: 21f), Bump("wing right", 0.4f, 0.4f, turn: -21f),
                    Bump("wing left", 0.74f, 0.42f, turn: -8f), Bump("wing right", 0.74f, 0.42f, turn: 8f),
                    Bump(null, 0.56f, 0.5f, down: -0.045f), Bump(null, 1.02f, 0.24f, wide: 0.02f, high: -0.03f)),
                BubbleLight.Glint("heart", 0f, 0.6f)),

            // The heart beats twice, then the ticket flutters up on its little wings.
            new BubbleAct(
                "bubble-bloompass",
                Moves(
                    Bump("heart", 0f, 0.3f, wide: 0.1f, high: 0.1f), Bump("heart", 0.26f, 0.34f, wide: 0.07f, high: 0.07f),
                    Bump("wing left", 0.5f, 0.9f, 4, turn: 17f), Bump("wing right", 0.5f, 0.9f, 4, turn: -17f),
                    Bump(null, 0.5f, 1f, down: -0.09f), Swing(null, 0.55f, 0.95f, 1, 4f))).About(5f, 5f),

            // The band goes down under the acorn and tosses it: a somersault, caught again.
            new BubbleAct(
                "bubble-slingshot",
                Moves(
                    Bump("acorn", 0f, 0.46f, down: 0.035f), Bump("acorn", 0.34f, 0.66f, down: -0.17f), Round("acorn", 0.38f, 0.58f),
                    Bump("acorn", 0.96f, 0.3f, down: 0.025f), Swing(null, 0.32f, 0.9f, 2, 3f))),

            // The sprout ducks down and springs out of its bed, swaying.
            new BubbleAct(
                "bubble-garden",
                Moves(
                    Bump("sprout", 0f, 0.46f, wide: 0.09f, high: -0.24f), Bump("sprout", 0.36f, 0.44f, wide: -0.06f, high: 0.17f),
                    Swing("sprout", 0.5f, 1f, 2, 13f))),

            // The round jar rocks on its bottom, and bubbles rise in it.
            new BubbleAct(
                "bubble-nectar",
                Moves(Swing(null, 0f, 1.5f, 3, 7.5f)),
                BubbleLight.Bead(5.6f, 8f, 5.4f, 0.05f, 0.15f, 0.95f), BubbleLight.Bead(6.5f, 7.6f, 5.3f, 0.036f, 0.4f, 0.85f),
                BubbleLight.Bead(4.6f, 7.7f, 5.2f, 0.04f, 0.6f, 0.9f)),

            // The drop bounces on the earth like a ball, twice.
            new BubbleAct(
                "bubble-droplet",
                Moves(
                    Bump("drop", 0f, 0.36f, wide: -0.05f, high: 0.07f, down: -0.03f), Bump("drop", 0.26f, 0.34f, wide: 0.17f, high: -0.2f, down: 0.07f),
                    Bump("drop", 0.5f, 0.44f, wide: -0.06f, high: 0.07f, down: -0.08f), Bump("drop", 0.86f, 0.26f, wide: 0.1f, high: -0.12f, down: 0.04f),
                    Bump("drop", 1.06f, 0.28f, high: 0.03f, down: -0.025f))),

            // The ladybug's wings buzz, and it hangs in the air, darting from side to side.
            new BubbleAct(
                "bubble-ladybug",
                Moves(
                    Bump("wing left", 0f, 1.3f, 7, turn: 17f), Bump("wing right", 0f, 1.3f, 7, turn: -17f),
                    Bump(null, 0.1f, 1.2f, down: -0.05f), Swing(null, 0.15f, 1.1f, 2, 3f, 0.035f))).About(6f, 7f),

            // The butterflies stir: the blue one beats fast and hops off first, the orange one after it, slowly.
            new BubbleAct(
                "bubble-butterfly",
                Moves(
                    Bump("blue left", 0f, 0.75f, 4, wide: -0.42f), Bump("blue right", 0f, 0.75f, 4, wide: -0.42f),
                    Bump("blue left", 0.05f, 0.75f, down: -0.05f), Bump("blue right", 0.05f, 0.75f, down: -0.05f), Bump("blue body", 0.05f, 0.75f, down: -0.05f),
                    Bump("orange left", 0.5f, 1f, 2, wide: -0.42f), Bump("orange right", 0.5f, 1f, 2, wide: -0.42f),
                    Bump("orange left", 0.6f, 0.95f, down: -0.035f), Bump("orange right", 0.6f, 0.95f, down: -0.035f), Bump("orange body", 0.6f, 0.95f, down: -0.035f))),

            // The can waters, and the flower's middle swells with it.
            new BubbleAct(
                "bubble-flowerpop",
                Moves(Bump("can", 0f, 1.1f, turn: -13f), Bump("core", 0.8f, 0.36f, wide: 0.13f, high: 0.13f), Bump("core", 1.12f, 0.3f, wide: 0.05f, high: 0.05f)),
                BubbleLight.Drop(3.45f, 7.9f, 9.2f, 0.058f, 0.32f, 0.34f), BubbleLight.Drop(3.9f, 8.2f, 9.4f, 0.048f, 0.46f, 0.34f),
                BubbleLight.Drop(3.55f, 8f, 9.3f, 0.052f, 0.62f, 0.34f)),

            // The set shakes its head: no ads. Its sprout whips after it.
            new BubbleAct(
                "bubble-noads",
                Moves(Swing(null, 0f, 1.05f, 3, 2.5f, 0.06f), Swing("sprout", 0.07f, 1.25f, 3, -20f))),

            // Something in the present wants out: it trembles, then the lotus pops up and the bow puffs.
            new BubbleAct(
                "bubble-daily",
                Moves(
                    Swing(null, 0f, 0.7f, 5, 3.6f), Bump(null, 0.5f, 0.3f, wide: 0.03f, high: -0.05f), Bump(null, 0.72f, 0.36f, high: 0.03f, down: -0.035f),
                    Bump("lotus", 0.66f, 0.55f, wide: 0.1f, high: 0.15f), Bump("bow", 0.76f, 0.46f, wide: 0.1f, high: 0.1f))),

            // Drop waves the coin at the player, wide.
            new BubbleAct(
                "bubble-offer-bloom-chest",
                Moves(Swing("hand", 0f, 1.4f, 3, -19f), Swing(null, 0f, 1.2f, 1, -2f))),

            // The snail pulls its eyes in, waits, and out they pop.
            new BubbleAct(
                "bubble-lucky",
                Moves(
                    Hold("stalk left", 0f, 0.85f, wide: -0.1f, high: -0.6f), Hold("stalk right", 0.06f, 0.85f, wide: -0.1f, high: -0.6f),
                    Bump("stalk left", 0.8f, 0.3f, high: 0.2f), Bump("stalk right", 0.86f, 0.3f, high: 0.2f),
                    Swing("stalk left", 0.9f, 0.7f, 2, -15f), Swing("stalk right", 0.94f, 0.7f, 2, 15f))),

            // The calm one: the candles flicker, the roses stir.
            new BubbleAct(
                "bubble-rooftop",
                Moves(Swing("roses", 0.1f, 1.5f, 2, 10f)),
                BubbleLight.Glow(4.35f, 3.3f, 0.36f, 0f, 0.8f), BubbleLight.Glow(5.65f, 3.3f, 0.36f, 0.22f, 0.8f),
                BubbleLight.Glow(4.35f, 3.3f, 0.3f, 0.74f, 0.7f), BubbleLight.Glow(5.65f, 3.3f, 0.32f, 0.95f, 0.65f)),

            // The pirate rolls as on a ship, his scarf in the wind, his gold twinkling once.
            new BubbleAct(
                "bubble-treasure",
                Moves(Swing(null, 0f, 1.6f, 1, 7f), Swing("scarf", 0f, 1.4f, 4, 19f)),
                BubbleLight.Star(4.1f, 6.35f, 0.22f, 0.5f)),

            // The snail draws back and dashes ahead; the flag flies, its eyes lag behind.
            new BubbleAct(
                "bubble-gardenrace",
                Moves(
                    Bump(null, 0f, 0.5f, turn: 2f, wide: -0.03f, right: -0.035f), Bump(null, 0.36f, 0.85f, turn: -4.5f, wide: 0.03f, right: 0.075f),
                    Swing("flag", 0.3f, 1.2f, 4, 16f), Bump("stalk left", 0.36f, 0.5f, turn: -20f), Bump("stalk right", 0.4f, 0.5f, turn: -20f),
                    Swing("stalk left", 0.84f, 0.6f, 2, 11f), Swing("stalk right", 0.88f, 0.6f, 2, 11f))),

            // The balloon floats up slowly and comes down, its basket swinging under it.
            new BubbleAct(
                "bubble-balloonbattle",
                Moves(Bump(null, 0f, 1.65f, down: -0.09f), Swing(null, 0f, 1.65f, 1, 3f, 0.03f), Swing("basket", 0.12f, 1.5f, 2, 11f))),

            // The hen pecks twice, her comb shaking after.
            new BubbleAct(
                "bubble-easter",
                Moves(
                    Bump(null, 0f, 0.36f, turn: 8f), Bump(null, 0.34f, 0.36f, turn: 8f), Swing("comb", 0.1f, 1.1f, 4, 17f),
                    Bump(null, 0.72f, 0.36f, turn: -3f))),

            // A gust of wind: the pennant flutters fast, the tent leans into it.
            new BubbleAct(
                "bubble-summer-fest",
                Moves(
                    Bump("flag", 0f, 1.4f, 5, wide: -0.32f), Swing("flag", 0f, 1.4f, 3, 20f), Bump(null, 0.05f, 0.6f, turn: 2.5f, high: -0.02f),
                    Bump(null, 0.6f, 0.5f, turn: -1.2f, high: 0.015f))),

            // The fish jumps: up out of the bubble with a wriggle, down on its belly, and once more, lower (the owner's word of 2026-12-29).
            new BubbleAct(
                "bubble-luckycatch",
                Moves(
                    Bump(null, 0f, 0.3f, wide: 0.045f, high: -0.055f), Bump(null, 0.2f, 0.66f, down: -0.23f), Swing(null, 0.2f, 0.72f, 1, -11.5f),
                    Bump(null, 0.76f, 0.26f, wide: 0.045f, high: -0.05f), Bump(null, 0.94f, 0.46f, down: -0.14f), Swing(null, 0.94f, 0.54f, 1, 9f),
                    Bump(null, 1.34f, 0.24f, wide: 0.025f, high: -0.04f))),

            // The reel turns once round, as if the film ran (the owner's word of 2026-12-29).
            new BubbleAct("bubble-movienight", Moves(Round("wheel", 0f, 1.7f), Swing(null, 0f, 1.7f, 2, 3f))),

            // The shirt swings by its collar.
            new BubbleAct("bubble-looks", Moves(Swing(null, 0f, 1.5f, 2, 9f))).About(4f, 0.8f),

            // Good morning: the board crouches and jumps, and its little sun shoots up.
            new BubbleAct(
                "promo-challenge-board",
                Moves(
                    Bump(null, 0f, 0.34f, wide: 0.025f, high: -0.05f), Bump(null, 0.28f, 0.46f, down: -0.075f), Bump(null, 0.68f, 0.28f, wide: 0.02f, high: -0.04f),
                    Bump("sun", 0.32f, 0.56f, wide: 0.12f, high: 0.36f), Bump("sun", 0.84f, 0.32f, wide: 0.03f, high: 0.1f))),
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
