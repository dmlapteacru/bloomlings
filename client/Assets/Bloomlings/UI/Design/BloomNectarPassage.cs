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
    /// When what happens in a passage, in seconds after the last place showed green: it depends only on how many rewards the recipe won
    /// (each lands on its own, and the jar tips over once the last one is in its checkpoint and its check has popped in) and on how many
    /// the next stage gives (each beyond the second is given <see cref="ReadMore"/> to be read).
    /// </summary>
    public sealed class NectarMoments
    {
        /// <summary>The solved recipe stands still that long before the jar gathers itself.</summary>
        public const float HoldEnds = 0.05f;

        /// <summary>A won reward leaves the jar's neck, how long it flies, and how long after it the next one follows.</summary>
        public const float WonAt = 0.15f, FlyFor = 0.32f, NextWonAfter = 0.08f;

        /// <summary>After the last one's landing: the check pops in, the jar throws its nectar out.</summary>
        public const float CheckAfter = 0.03f, CheckFor = 0.14f, SpillAfter = 0.19f;

        /// <summary>How long the nectar runs out of the jar, how long it falls to where the flood comes up from, and how long that takes to its line.</summary>
        public const float SpillFor = 0.30f, FallFor = 0.37f, FillFor = 0.50f;

        /// <summary>How long the sign takes to come up through the nectar.</summary>
        public const float SignFor = 0.30f;

        /// <summary>How long it stands there, how much longer for each reward beyond the second, and how long the nectar runs out.</summary>
        public const float ReadFor = 0.80f, ReadMore = 0.10f, DrainFor = 0.40f;

        /// <summary>The plaque's words turning over.</summary>
        public const float StageTurnFor = 0.24f;

        /// <param name="won">How many rewards the recipe won.</param>
        /// <param name="next">How many the next stage gives.</param>
        public NectarMoments(int won, int next)
        {
            Won = Math.Max(1, won);
            Next = Math.Max(1, next);
        }

        public int Won { get; }

        public int Next { get; }

        /// <summary>Won reward <paramref name="i"/> leaves the neck, and lands in its checkpoint.</summary>
        public static float LeavesAt(int i) => WonAt + (NextWonAfter * i);

        public static float LandsAt(int i) => LeavesAt(i) + FlyFor;

        /// <summary>The last won reward lands in its checkpoint.</summary>
        public float Landed => LandsAt(Won - 1);

        /// <summary>How many of the won rewards have landed <paramref name="t"/> seconds in.</summary>
        public int LandedBy(float t)
        {
            int landed = 0;
            while (landed < Won && t >= LandsAt(landed))
            {
                landed++;
            }

            return landed;
        }

        /// <summary>The nectar leaves the jar, and the last of it does.</summary>
        public float Spill => Landed + SpillAfter;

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
    /// mini-game; his choice for the nectar "1"), engine-free. The solved recipe's places have all turned green; the jar crouches, and what
    /// the recipe won springs out of its neck and flies in an arc into its checkpoint on the bar, which takes its check. Then the jar leaps
    /// aside, tips over in the air and throws its nectar out as one throws out a bucket: a wide clear uneven sheet that spreads as it falls
    /// into tongues and drops; it lands on its foot again, nearly empty. Where the nectar lands the flood comes up and covers the board, the
    /// solved row lifting off its places and floating in it, the jar going under. A round sign comes up through the surface and rides on it
    /// like a buoy: "Recipe 2" on its ribbon, "Next reward" with the rewards, the next recipe's own fruit tucked behind its rim; the plaque
    /// turns over to the next stage. Then the nectar runs out, turning, and takes the sign with it, the jar bobs up full, the next
    /// checkpoint answers with a soft light, and the next recipe's places and ingredients hop in as the surface passes them. No popup and
    /// no button between recipes; the tray takes taps the moment the page is clear (<see cref="NectarMoments.Taps"/>).
    /// Nothing in it may be open to a crude joke (the owner's word of 2026-12-23 on the garden's hole): the nectar is never one column and
    /// never the same on both sides, nothing has a dark eye, and nothing halts between two motions.
    /// Everything is a function of the seconds since the last place showed green and of the page's boxes and the passage's moments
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

        /// <summary>The check on the checkpoint, <paramref name="since"/> seconds after the last reward landed in it: popping in over its size and back.</summary>
        public static float Check(float since) => since <= NectarMoments.CheckAfter ? 0f : Math.Max(0f, Back(Span(since, NectarMoments.CheckAfter, NectarMoments.CheckFor), 2.8f));

        /// <summary>The checkpoint's own count then: it shrinks away as the check comes.</summary>
        public static float SpotCount(float since) => 1f - Smooth(Span(since, 0f, 0.10f));

        /// <summary>How the checkpoint's picture gives as each reward lands on it: how much flatter it is about its foot (and wider by as much).</summary>
        public static float SpotSquash(NectarPassageScene scene, float t)
        {
            float squash = 0f;
            for (int i = 0; i < scene.At.Won; i++)
            {
                squash += Wave(t - NectarMoments.LandsAt(i), 0.24f, 16f, 27f);
            }

            return Math.Max(-0.12f, Math.Min(0.22f, squash));
        }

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
        /// The jar: it gathers itself, springs up as the won rewards leave it, leans back, leaps aside and tips over, its nectar lying level in it
        /// all the while; it throws it out with a tremble, less and less in it, swings back onto its foot, nearly empty, and gives as it lands; the flood takes it under and lets it bob up again,
        /// full, as it runs out.
        /// </summary>
        public static NectarJar Jar(NectarPassageScene scene, float t)
        {
            NectarMoments m = scene.At;
            float k = scene.JarHeight / 200f, landed = m.Landed, spill = m.Spill, stop = m.Stop, down = m.Drain - 0.04f;
            float squash = (0.17f * Smooth(Span(t, NectarMoments.HoldEnds, 0.08f)) * (1f - Span(t, NectarMoments.HoldEnds + 0.08f, 0.05f))) + Wave(t - NectarMoments.HoldEnds - 0.13f, -0.08f, 9f, 26f);
            float lean = Span(t, landed - 0.05f, 0.10f), over = Span(t, landed + 0.03f, 0.25f), back = Span(t, stop - 0.02f, 0.20f), go = Smooth(over) * (1f - Smooth(back));
            squash += 0.12f * Sin(Pi * lean);
            float turn = (-9f * Smooth(lean) * (1f - Smooth(Span(t, landed + 0.03f, 0.10f)))) + (JarTips * (Smooth(over) + (0.05f * Sin(Pi * Span(over, 0.62f, 0.38f)))) * (1f - Smooth(back))) - (10f * Sin(Pi * Span(t, stop + 0.14f, 0.18f)));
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
            return new NectarJar(scene.JarX + (x * k), scene.JarFoot - (JarMiddle * scene.JarHeight * (1f - squash)) + (y * k) + sinks, turn, 1f + (squash * 0.7f), 1f - squash, t >= down ? 1f : 1f - Span(t, landed + 0.03f, 0.05f),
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
        public static float JarGlow(NectarPassageScene scene, float t) => t < scene.At.Drain ? 1f - Smooth(Span(t, NectarMoments.HoldEnds, 0.1f)) : Span(t, scene.At.Drain, 0.3f);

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

        // ---- The won rewards: out of the jar's neck, each into the checkpoint -----------------------------------------------------

        /// <summary>A won reward's size at the top of its arc by how many fly, and how far they fan out on the way.</summary>
        private static readonly float[] WonSizes = { 0f, 1.10f, 1.00f, 0.94f, 0.88f, 0.84f }, WonFans = { 0f, 0f, 130f, 124f, 112f, 100f };

        /// <summary>How far over the checkpoint's middle the arc's top is by how many fly: under the plaque, lower as they fan out beneath it.</summary>
        private static readonly float[] WonOvers = { 0f, 26f, 12f, 2f, 0f, 0f };

        /// <summary>A won reward's count's letters and how far under its middle they stand, as the checkpoint's own (shares of the picture's side).</summary>
        public const float WonCount = 0.46f, WonCountY = 0.40f;

        /// <summary>How far won reward <paramref name="i"/> is on its way (below 0 before it leaves, 1 landed).</summary>
        private static float WonWay(float t, int i) => (t - NectarMoments.LeavesAt(i)) / NectarMoments.FlyFor;

        /// <summary>
        /// Won reward <paramref name="i"/> in its arc from the neck to the checkpoint, aside first and then down onto it: it comes in exactly
        /// on the checkpoint's own picture (its scale 1 that one's size); nothing before it leaves and once it has landed.
        /// </summary>
        public static NectarPose Won(NectarPassageScene scene, float t, int i)
        {
            float u = WonWay(t, i);
            if (u < 0f || u >= 1f)
            {
                return default;
            }

            int count = scene.At.Won, n = Math.Min(RewardRow.Most, count);
            float x0 = scene.MouthX, y0 = scene.MouthY - (0.06f * scene.JarHeight), top = scene.BarY - WonOvers[n], big = WonSizes[n];
            // A thrown thing's way: up to its highest point and down again.
            float up = (float)Math.Sqrt(y0 - top), turns = up / (up + (float)Math.Sqrt(WonOvers[n])), q = (u - turns) / turns, fan = (i - ((count - 1) / 2f)) * WonFans[n] * Sin(Pi * u);
            float x = Mix(x0, scene.SpotX, Out2(u)) + fan, y = top + ((y0 - top) * q * q);
            float size = u < 0.5f ? Mix(0.35f, big, Out2(u / 0.5f)) : Mix(big, 1f, Smooth((u - 0.5f) / 0.5f)), stretch = 0.20f * (1f - Span(u, 0f, 0.35f));
            return new NectarPose(x, y, size * (1f - stretch), size * (1f + stretch), 20f * Sin(Pi * Out2(u)) * (scene.SpotX < x0 ? -1f : 1f));
        }

        /// <summary>Its count's own size: it is gone before the reward meets the checkpoint, which has its own.</summary>
        public static float WonCountScale(float t, int i) => 1f - Smooth(Span(WonWay(t, i), 0.10f, 0.14f));

        /// <summary>A won reward still in the neck is cut by its rim: down to where it shows, or the whole page once it is out.</summary>
        public static float WonCut(NectarPassageScene scene, float t, int i) => WonWay(t, i) < 0.2f ? Neck(scene, t).Y + (0.04f * scene.JarHeight) : scene.Height;

        /// <summary>The soft light it flies in.</summary>
        public static NectarPose WonLight(NectarPassageScene scene, float t, int i)
        {
            NectarPose at = Won(scene, t, i);
            return at.Shows ? new NectarPose(at.X, at.Y, 2.9f * at.ScaleX, 2.9f * at.ScaleX, 0f, 0.50f * (1f - (0.6f * WonWay(t, i)))) : default;
        }

        /// <summary>The sparkles a won reward trails: how many, and sparkle <paramref name="k"/>.</summary>
        public static int WonStars(int count) => count <= 1 ? 4 : 2;

        public static NectarPose WonStar(NectarPassageScene scene, float t, int i, int k)
        {
            if (WonWay(t, i) <= 0.16f || !Won(scene, t, i).Shows)
            {
                return default;
            }

            NectarPose at = Won(scene, t - (0.034f * (k + 1)), i);
            float size = 0.95f * (1f - (k / 5f));
            return at.Shows ? new NectarPose(at.X + StarX[k], at.Y + StarY[k], size, size, (40f * k) + (200f * t), 0.95f) : default;
        }

        private static readonly float[] StarX = { -30f, 26f, -14f, 20f }, StarY = { 14f, 24f, 40f, 6f };

        /// <summary>The flash on the checkpoint as reward <paramref name="i"/> lands in it, the last one's the biggest.</summary>
        public static NectarPose Flash(NectarPassageScene scene, float t, int i)
        {
            float f = (t - NectarMoments.LandsAt(i)) / 0.24f;
            if (f <= 0f || f >= 1f)
            {
                return default;
            }

            float size = Mix(1.7f, 4f, Out3(f)) * (i == scene.At.Won - 1 ? 1f : 0.7f);
            return new NectarPose(scene.SpotX, scene.BarY, size, size, 0f, (i == scene.At.Won - 1 ? 0.85f : 0.30f) * (1f - f));
        }

        /// <summary>The sparkles that fly out of the checkpoint as the last reward lands.</summary>
        public const int LandingStars = 7;

        public static NectarPose LandingStar(NectarPassageScene scene, float t, int k)
        {
            float f = (t - scene.At.Landed) / 0.30f;
            if (f <= 0f || f >= 1f)
            {
                return default;
            }

            float a = (k * Pi * 2f / LandingStars) + 0.5f, size = 1.25f * Sin(Pi * f);
            return new NectarPose(scene.SpotX + (Cos(a) * Mix(56f, 124f, Out3(f))), scene.BarY + (Sin(a) * Mix(50f, 92f, Out3(f))), size, size, 70f * f);
        }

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
