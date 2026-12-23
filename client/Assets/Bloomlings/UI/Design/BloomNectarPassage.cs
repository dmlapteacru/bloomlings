using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>A cell of the passage's pictures (<see cref="BloomNectarPassageSheet"/>): its box in its picture, the point of it that is placed and turned about (from the cell's corner), how many page units one of its pixels is, and whether it lies in the sign's picture.</summary>
    public readonly struct NectarCell
    {
        public NectarCell(Box source, float anchorX, float anchorY, float scale, bool sign = false)
        {
            Source = source;
            AnchorX = anchorX;
            AnchorY = anchorY;
            Scale = scale;
            Sign = sign;
        }

        public Box Source { get; }

        public float AnchorX { get; }

        public float AnchorY { get; }

        public float Scale { get; }

        public bool Sign { get; }
    }

    /// <summary>A picture of the passage at a moment: where its anchor stands on the page (reference units), its scale across (below 0 mirrored) and down, its turn (degrees clockwise) and its alpha; one with no alpha is not drawn.</summary>
    public readonly struct NectarPose
    {
        public NectarPose(float x, float y, float scaleX, float scaleY, float turn = 0f, float alpha = 1f)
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
    /// The jar in the passage at a moment: the middle of its belly on the page (reference units), about which it turns, its turn (degrees
    /// clockwise) and its scale across and down; how much of the owner's own full jar shows (1: only it), and under it the same jar empty
    /// with its nectar cut at its surface, that lies level however the jar is turned: how far it is under the belly's middle (a share of the
    /// jar's height) and how far it leans as it sways (degrees).
    /// </summary>
    public readonly struct NectarJar
    {
        public NectarJar(float x, float y, float turn, float scaleX, float scaleY, float whole, float surface, float sway)
        {
            X = x;
            Y = y;
            Turn = turn;
            ScaleX = scaleX;
            ScaleY = scaleY;
            Whole = whole;
            Surface = surface;
            Sway = sway;
        }

        public float X { get; }

        public float Y { get; }

        public float Turn { get; }

        public float ScaleX { get; }

        public float ScaleY { get; }

        public float Whole { get; }

        public float Surface { get; }

        public float Sway { get; }
    }

    /// <summary>
    /// When what happens in a passage, in seconds of its own clock (<see cref="Pace"/> says how fast it runs): it depends only on how many
    /// rewards the next stage gives (each beyond the second is given <see cref="ReadMore"/> to be read).
    /// </summary>
    public sealed class NectarMoments
    {
        /// <summary>The jar gathers itself, leans back and leaps aside; so long after that it throws its nectar out.</summary>
        public const float Tips = 0.20f, SpillAfter = 0.19f;

        /// <summary>How long the nectar runs out of the jar, how long it falls to where the flood comes up from, and how long that takes to its line.</summary>
        public const float SpillFor = 0.30f, FallFor = 0.37f, FillFor = 0.50f;

        /// <summary>How long the sign takes to come up through the nectar.</summary>
        public const float SignFor = 0.30f;

        /// <summary>How long it stands there, how much longer for each reward beyond the second, and how long the nectar runs out.</summary>
        public const float ReadFor = 0.80f, ReadMore = 0.10f, DrainFor = 0.40f;

        /// <summary>The plaque's words turning over.</summary>
        public const float StageTurnFor = 0.24f;

        /// <param name="next">How many rewards the next stage gives.</param>
        public NectarMoments(int next)
        {
            Next = Math.Max(1, next);
            float read = SignUp + 0.10f, run = Math.Max(read + 0.1f, Drain - 0.14f);
            Pace = new PassagePace((0f, 1.2f), (Spill, 1.25f), (Rise, 1.6f), (Rise + 0.3f, 2f), (Full, 1.6f), (read, 1f), (run, 1f), (Drain, 2f), (Empty, 2f), (Ends, 1.3f));
        }

        public int Next { get; }

        /// <summary>
        /// How fast the passage plays (the owner's word of 2026-12-23, from the phone: smoother and slower, or it ripples): the flood's rise and its
        /// running out, which move the whole screen, are slowed the most, the sign's reading not at all.
        /// </summary>
        public PassagePace Pace { get; }

        /// <summary>The nectar leaves the jar, and the last of it does.</summary>
        public float Spill => Tips + SpillAfter;

        public float Stop => Spill + SpillFor;

        /// <summary>The flood comes up where the nectar lands, and reaches its line.</summary>
        public float Rise => Spill + FallFor;

        public float Full => Rise + FillFor;

        /// <summary>The surface is over the board, all but the jar and the frame's leaves, which are the same in every recipe: the recipe changes under it then.</summary>
        public float Covered => Full - 0.04f;

        /// <summary>The sign sets out from the page's foot, the surface near its line, and floats.</summary>
        public float SignFrom => Rise + 0.29f;

        public float SignUp => SignFrom + SignFor;

        /// <summary>Its rewards hop as it comes up into the light, one after another.</summary>
        public float Rewards => SignUp - 0.08f;

        /// <summary>The bar's plaque turns over to the next stage while the sign stands, and the bar scrolls on.</summary>
        public float StageTurn => SignUp + 0.10f;

        /// <summary>The nectar runs out, turning as it goes: from when, and the page is clear.</summary>
        public float Drain => SignUp + ReadFor + (ReadMore * Math.Max(0, Next - 2));

        public float Empty => Drain + DrainFor;

        /// <summary>The next recipe takes taps.</summary>
        public float Taps => Empty;

        /// <summary>Everything of the passage is at rest and drawn by the page again.</summary>
        public float Ends => Empty + 0.40f;
    }

    /// <summary>
    /// Bloom's Nectar's passage from one recipe to the next, "the nectar flood" (the owner's word of 2026-12-23: a custom passage for each
    /// mini-game; his choice for the nectar "1"), engine-free. The solved recipe's places have all turned green, and the bar shows what
    /// the recipe gave (<see cref="StageReward"/>). Then the jar crouches, leaps
    /// aside, tips over in the air and throws its nectar out as one throws out a bucket: a wide clear uneven sheet that spreads as it falls
    /// into tongues and drops; it lands on its foot again, nearly empty. Where the nectar lands the flood comes up and covers the board, the
    /// solved row lifting off its places and floating in it, the jar going under. A round sign comes up through the surface and rides on it
    /// like a buoy: "Recipe 2" on its ribbon, "Next reward" with the rewards, the next recipe's own fruit tucked behind its rim; the plaque
    /// turns over to the next stage. Then the nectar runs out, turning, and takes the sign with it, the jar bobs up full, the next
    /// checkpoint answers with a soft light, and the next recipe's places and ingredients hop in as the surface passes them. No popup and
    /// no button between recipes; the tray takes taps the moment the page is clear (<see cref="NectarMoments.Taps"/>).
    /// Nothing in it may be open to a crude joke (the owner's word of 2026-12-23 on the garden's hole): the nectar is never one column and
    /// never the same on both sides, nothing has a dark eye, and nothing halts between two motions.
    /// Everything is a function of the seconds of its own clock and of the page's boxes and the passage's moments
    /// (<see cref="NectarPassageScene"/>, <see cref="NectarMoments"/>), in reference units (a 1080 px wide page's pixels), y down; the
    /// pictures are <see cref="BloomNectarPassageSheet"/>'s, the glints, shades and lights <see cref="SprigGardenDigSheet"/>'s.
    /// </summary>
    public static partial class BloomNectarPassage
    {
        /// <summary>A place, and an ingredient on the tray, hopping in once the surface has passed it, and the size that one starts from.</summary>
        public const float PlaceFor = 0.17f, TileFor = 0.20f, TileFrom = 0.60f;

        // ---- Small tools ------------------------------------------------------------------------------------------------------

        private const float Pi = (float)Math.PI;

        internal static float Clamp(float v) => v < 0f ? 0f : v > 1f ? 1f : v;

        internal static float Span(float t, float from, float time) => Clamp((t - from) / time);

        internal static float Mix(float a, float b, float k) => a + ((b - a) * k);

        internal static float Out2(float k) => 1f - ((1f - k) * (1f - k));

        internal static float Out3(float k) => 1f - ((1f - k) * (1f - k) * (1f - k));

        internal static float In2(float k) => k * k;

        internal static float Smooth(float k) => k * k * (3f - (2f * k));

        internal static float Sin(float v) => (float)Math.Sin(v);

        internal static float Cos(float v) => (float)Math.Cos(v);

        internal static float Exp(float v) => (float)Math.Exp(v);

        internal static float Pow(float v, float p) => (float)Math.Pow(v, p);

        internal static float Radians(float degrees) => degrees * (Pi / 180f);

        /// <summary>Out past the end by <paramref name="over"/> and back to it.</summary>
        internal static float Back(float k, float over = 1.7f)
        {
            float u = k - 1f;
            return 1f + ((over + 1f) * u * u * u) + (over * u * u);
        }

        /// <summary>A shake that dies away from its start on: nothing before it.</summary>
        internal static float Wave(float t, float size, float decay, float speed, float phase = 0f) =>
            t > 0f ? size * Exp(-decay * t) * Sin((speed * t) + phase) : 0f;

        /// <summary>
        /// The way to a place that swings a little past it and comes to rest there, in one motion without a halt: 0 at first, 1 for the
        /// first time after <paramref name="time"/>, going past by less the nearer <paramref name="damped"/> is to 1.
        /// </summary>
        internal static float Swing(float t, float time, float damped)
        {
            if (t <= 0f)
            {
                return 0f;
            }

            float own = (float)Math.Sqrt(1f - (damped * damped)), beat = (Pi - (float)Math.Acos(damped)) / time, dies = damped / own * beat;
            return 1f - (Exp(-dies * t) * (Cos(beat * t) + (damped / own * Sin(beat * t))));
        }

        internal static (float X, float Y) Turned(float x, float y, float degrees)
        {
            float a = Radians(degrees), c = Cos(a), s = Sin(a);
            return ((c * x) - (s * y), (s * x) + (c * y));
        }

        // ---- What the page itself draws -----------------------------------------------------------------------------------------

        /// <summary>The bar's plaque turning over while the sign stands, <paramref name="since"/> seconds after it begins to: its words' height, and whether they are the next stage's already.</summary>
        public static (float Scale, bool Next) StageTurn(float since)
        {
            float u = Span(since, 0f, NectarMoments.StageTurnFor);
            float turn = u <= 0f || u >= 1f ? 1f : u < 0.4f ? 1f - In2(u / 0.4f) : Back((u - 0.4f) / 0.6f, 2.2f);
            return (Math.Max(0.02f, turn), u >= 0.4f);
        }

        /// <summary>How far the jar leaps aside as it tips over (beside a jar 200 high), and how far it turns.</summary>
        private const float JarAside = 185f, JarTips = 118f;

        /// <summary>The middle of the jar's belly over its foot, and its neck's rim over that middle, as shares of its height.</summary>
        internal const float JarMiddle = 0.383f, JarNeck = 0.50f;

        /// <summary>
        /// The jar: it gathers itself, leans back, leaps aside and tips over, its nectar lying level in it
        /// all the while; it throws it out with a tremble, less and less in it, swings back onto its foot, nearly empty, and gives as it lands; the flood takes it under and lets it bob up again,
        /// full, as it runs out.
        /// </summary>
        public static NectarJar Jar(NectarPassageScene scene, float t)
        {
            NectarMoments m = scene.At;
            float k = scene.JarHeight / 200f, tips = NectarMoments.Tips, spill = m.Spill, stop = m.Stop, down = m.Drain - 0.04f;
            float squash = 0.15f * Smooth(Span(t, 0f, 0.13f)) * (1f - Smooth(Span(t, 0.13f, 0.10f)));
            float lean = Span(t, tips - 0.05f, 0.10f), over = Span(t, tips + 0.03f, 0.25f), back = Span(t, stop - 0.02f, 0.20f), go = Smooth(over) * (1f - Smooth(back));
            squash += 0.12f * Sin(Pi * lean);
            float turn = (-9f * Smooth(lean) * (1f - Smooth(Span(t, tips + 0.03f, 0.10f)))) + (JarTips * (Smooth(over) + (0.05f * Sin(Pi * Span(over, 0.62f, 0.38f)))) * (1f - Smooth(back))) - (10f * Sin(Pi * Span(t, stop + 0.14f, 0.18f)));
            turn += 3f * Span(t, spill, 0.05f) * (1f - Span(t, stop - 0.03f, 0.05f)) * Sin(t * 38f);
            squash += Wave(t - stop - 0.18f, 0.13f, 9f, 30f);
            // Over the time left's pill it keeps low, and rises once it is beside it.
            float x = -JarAside * go, y = (24f * go * (1f - go)) - (26f * go * go), sinks = 0f;
            if (t > m.Full - 0.14f)
            {
                float under = Smooth(Span(t, m.Full - 0.14f, 0.18f)) * (1f - Smooth(Span(t, down, 0.10f)));
                sinks = scene.JarSinks * under;
                turn += t < down ? -13f * under : 0f;
                squash += Wave(t - down - 0.10f, -0.07f, 9f, 26f);
            }

            // The nectar's level falls only while it runs out.
            float runs = Span(t, spill, NectarMoments.SpillFor);
            return new NectarJar(scene.JarX + (x * k), scene.JarFoot - (JarMiddle * scene.JarHeight * (1f - squash)) + (y * k) + sinks, turn, 1f + (squash * 0.7f), 1f - squash, t >= down ? 1f : 1f - Span(t, tips + 0.03f, 0.05f),
                Mix(JarFull, JarLow, (0.4f * runs) + (0.6f * Smooth(runs))), Wave(t - stop - 0.12f, 7f, 6f, 15f));
        }

        /// <summary>The nectar's surface in the full jar and in the one that has thrown it out, under its belly's middle (shares of its height), and the inside's half width and half height.</summary>
        private const float JarFull = -0.21f, JarLow = 0.17f, JarWide = 0.445f, JarHigh = 0.335f;

        /// <summary>The nectar's surface in the jar, seen a little from above: as wide as the glass is there (<see cref="BloomNectarPassageSheet.JarTop"/>).</summary>
        public static NectarPose JarTop(NectarPassageScene scene, in NectarJar jar)
        {
            float a = Radians(jar.Turn + jar.Sway), s = Sin(a), c = Cos(a), q = jar.Surface, wide = 1f / (JarWide * JarWide), high = 1f / (JarHigh * JarHigh), along = (c * c * wide) + (s * s * high);
            float reach = (JarWide * JarWide * s * s) + (JarHigh * JarHigh * c * c), half = JarWide * JarHigh * (float)Math.Sqrt(Math.Max(0f, reach - (q * q))) / reach, middle = -q * s * c * (wide - high) / along;
            (float x, float y) = Turned(((s * q) + (c * middle)) * scene.JarHeight * jar.ScaleX, ((c * q) - (s * middle)) * scene.JarHeight * jar.ScaleY, jar.Turn);
            float k = scene.JarHeight / 200f;
            return new NectarPose(jar.X + x, jar.Y + y, half * scene.JarHeight / (98f * BloomNectarPassageSheet.JarTop.Scale), k, -jar.Sway);
        }

        /// <summary>The middle of the jar's neck at a moment, and the way along its rim (from its side that is up as it tips over to the other).</summary>
        internal static (float X, float Y, float AlongX, float AlongY) Neck(NectarPassageScene scene, float t)
        {
            NectarJar jar = Jar(scene, t);
            float a = Radians(jar.Turn), s = Sin(a), c = Cos(a), high = JarNeck * scene.JarHeight;
            return (jar.X + (high * s), jar.Y - (high * c), c, s);
        }

        /// <summary>How much of the jar's soft glow shows: gone as it moves, back as the nectar runs out.</summary>
        public static float JarGlow(NectarPassageScene scene, float t) => t < scene.At.Drain ? 1f - Smooth(Span(t, 0f, 0.1f)) : Span(t, scene.At.Drain, 0.3f);

        /// <summary>The jar's shade on the frame while it is off it.</summary>
        public static NectarPose JarShade(NectarPassageScene scene, float t)
        {
            float off = Clamp((scene.JarX - Jar(scene, t).X) / (JarAside * scene.JarHeight / 200f));
            return off <= 0.02f ? default : new NectarPose(scene.JarX - (0.6f * off * JarAside), scene.JarFoot + 4f, 1.9f - (0.5f * off), 0.26f, 0f, 0.45f * Clamp(off * 4f));
        }

        /// <summary>A place of the next recipe hopping in once the surface has passed its foot: its scale (0 before).</summary>
        public static float Place(NectarPassageScene scene, float t, int column, float foot)
        {
            float u = Span(t, scene.PassedAt(foot) + (0.012f * column), PlaceFor);
            return u <= 0f ? 0f : Back(u, 1.1f);
        }

        /// <summary>Ingredient <paramref name="tile"/> of the next recipe's tray hopping in, a little before the surface has left it: its scale (0 before), from <see cref="TileFrom"/> on.</summary>
        public static float Tile(NectarPassageScene scene, float t, int tile)
        {
            float u = Span(t, scene.TrayPassedAt - 0.055f + (0.014f * tile), TileFor);
            return u <= 0f ? 0f : Mix(TileFrom, 1f, Back(u, 2.4f));
        }

        /// <summary>Mix gives a small beat as the page is clear.</summary>
        public static float MixScale(NectarPassageScene scene, float t) => 1f + (0.05f * Sin(Pi * Span(t, scene.At.Empty - 0.03f, 0.22f)));

        // ---- The next checkpoint's answer, as the sign goes under -------------------------------------------------------------------

        private const float AnswerAfter = 0.04f, AnswerFor = 0.62f;

        private static float Answers(NectarPassageScene scene, float t, float time = AnswerFor) => Span(t, scene.At.Drain + AnswerAfter, time);

        /// <summary>The soft light on the next checkpoint at (<paramref name="x"/>, <paramref name="y"/>) as the sign goes under.</summary>
        public static NectarPose AnswerLight(NectarPassageScene scene, float t, float x, float y)
        {
            float g = Answers(scene, t);
            return g <= 0f || g >= 1f ? default : new NectarPose(x, y, 3.6f + (0.5f * g), 3.6f + (0.5f * g), 0f, 0.95f * Sin(Pi * Pow(g, 0.8f)));
        }

        /// <summary>The next checkpoint's own size as it answers, 1 at rest; <paramref name="final"/> the chest at the bar's end.</summary>
        public static float AnswerScale(NectarPassageScene scene, float t, bool final)
        {
            float g = Answers(scene, t, final ? AnswerFor : 0.60f);
            return final ? 1f + (0.09f * Sin(Pi * g)) : 1f + (0.13f * Sin(Pi * g) * (1f - (0.3f * g)));
        }

        public const int AnswerStars = 4;

        public static NectarPose AnswerStar(NectarPassageScene scene, float t, float x, float y, int k)
        {
            float f = Span(Answers(scene, t), 0.08f + (0.13f * k), 0.42f), a = (k * 1.7f) + 0.4f, size = 1.05f * Sin(Pi * f);
            return f <= 0f || f >= 1f ? default : new NectarPose(x + (Cos(a) * 74f), y + (Sin(a) * 62f), size, size, 50f * f);
        }

        /// <summary>The glints over the clean board (<paramref name="panel"/>) as the nectar leaves it.</summary>
        public const int BoardStars = 4;

        private static readonly float[] BoardX = { 0.10f, 0.92f, 0.12f, 0.88f }, BoardY = { 0.10f, 0.30f, 0.74f, 0.90f }, BoardLate = { 0f, 0.05f, 0.10f, 0.13f };

        public static NectarPose BoardStar(NectarPassageScene scene, Box panel, float t, int k)
        {
            float u = Span(t, scene.At.Drain + 0.22f + BoardLate[k], 0.30f), size = 1.7f * Sin(Pi * u);
            return u <= 0f || u >= 1f ? default : new NectarPose(Mix(panel.Left, panel.Right, BoardX[k]), Mix(panel.Top, panel.Bottom, BoardY[k]), size, size, 50f * u);
        }
    }
}
