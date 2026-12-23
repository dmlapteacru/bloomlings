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
    /// Bloom's Nectar's passage from one recipe to the next, "the nectar flood" (the owner's word of 2026-12-23: a custom passage for each
    /// mini-game; his choice for the nectar "1"), engine-free. The solved recipe's places have all turned green; the jar crouches and
    /// hops, and what the recipe won springs out of its neck and flies in an arc into its checkpoint on the bar, which takes its check as
    /// the plaque turns over to the next stage. The nectar heaves over the jar's lip and runs down the board in one smooth stream; from
    /// its splash at the page's foot the flood rises and covers the board, the solved row lifting off its places and floating in it. A
    /// round sign comes up through the surface and rides on it like a buoy: "Recipe 2" on its ribbon, "Next reward" with the rewards,
    /// the next recipe's own fruit tucked behind its rim. Then the nectar runs out, turning, and takes the sign with it, the next
    /// checkpoint answers with a soft light, and the next recipe's places and ingredients hop in as the surface passes them. No popup
    /// and no button between recipes; the tray takes taps the moment the page is clear (<see cref="TapsAt"/>), 2.5 s after the first
    /// motion.
    /// Everything is a function of the seconds since the last place showed green and of the page's boxes (<see cref="NectarPassageScene"/>),
    /// in reference units (a 1080 px wide page's pixels), y down; the pictures are <see cref="BloomNectarPassageSheet"/>'s, the glints,
    /// shades and lights <see cref="SprigGardenDigSheet"/>'s.
    /// </summary>
    public static partial class BloomNectarPassage
    {
        // ---- The moments, in seconds after the last place showed green --------------------------------------------------------

        /// <summary>The solved recipe stands still; the jar gathers itself, hops and comes down.</summary>
        public const float HoldEnds = 0.27f, HopAt = HoldEnds + 0.09f, JarLandsAt = HoldEnds + 0.31f;

        /// <summary>A won reward leaves the jar's neck, how long it flies, and how long after it the next one follows.</summary>
        public const float WonAt = HoldEnds + 0.12f, FlyFor = 0.34f, NextWonAfter = 0.06f;

        /// <summary>After the last one's landing: the check pops in, the plaque turns over to the next stage.</summary>
        public const float CheckAfter = 0.05f, CheckFor = 0.15f, StageTurnAfter = 0.12f, StageTurnFor = 0.24f;

        /// <summary>The nectar swells over the neck, runs over its lip, and how long it falls to the page's foot.</summary>
        public const float BrimAt = HoldEnds + 0.29f, SpillAt = HoldEnds + 0.37f, FallFor = 0.235f;

        /// <summary>The stream breaks off the lip, thinning there before it does.</summary>
        public const float StopAt = HoldEnds + 0.80f, ThinFor = 0.11f;

        /// <summary>The flood comes up out of the splash, and stands full.</summary>
        public const float RiseAt = SpillAt + FallFor, FullAt = HoldEnds + 1.03f;

        /// <summary>The surface is over the board, all but the jar and the frame's leaves, which are the same in every recipe: the recipe changes under it then.</summary>
        public const float CoveredAt = 1.34f;

        /// <summary>The sign comes up through the nectar, and floats.</summary>
        public const float SignFrom = HoldEnds + 0.80f, SignUpAt = HoldEnds + 1.05f;

        /// <summary>Its rewards hop as it comes up into the light, one after another.</summary>
        public const float RewardAt = HoldEnds + 0.97f, RewardFor = 0.17f, RewardStep = 0.02f;

        /// <summary>The nectar runs out, turning as it goes: from when, and the page is clear.</summary>
        public const float DrainAt = HoldEnds + 2.08f, EmptyAt = HoldEnds + 2.48f;

        /// <summary>The next recipe takes taps.</summary>
        public const float TapsAt = EmptyAt;

        /// <summary>A place, and an ingredient on the tray, hopping in once the surface has passed it.</summary>
        public const float PlaceFor = 0.17f, TileFor = 0.20f;

        /// <summary>Everything of the passage is at rest and drawn by the page again.</summary>
        public const float Seconds = 3.05f;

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

        internal static (float X, float Y) Turned(float x, float y, float degrees)
        {
            float a = Radians(degrees), c = Cos(a), s = Sin(a);
            return ((c * x) - (s * y), (s * x) + (c * y));
        }

        // ---- What the page itself draws -----------------------------------------------------------------------------------------

        /// <summary>When the last of <paramref name="won"/> rewards lands in its checkpoint.</summary>
        public static float LandedAt(int won) => WonAt + FlyFor + (NextWonAfter * (Math.Max(1, won) - 1));

        /// <summary>The check on the checkpoint, <paramref name="since"/> seconds after the last reward landed in it: popping in over its size and back.</summary>
        public static float Check(float since) => since <= CheckAfter ? 0f : Math.Max(0f, Back(Span(since, CheckAfter, CheckFor), 2.8f));

        /// <summary>The bar's plaque turning over, <paramref name="since"/> seconds after the last landing: its words' height, and whether they are the next stage's already.</summary>
        public static (float Scale, bool Next) StageTurn(float since)
        {
            float u = Span(since, StageTurnAfter, StageTurnFor);
            float turn = u <= 0f || u >= 1f ? 1f : u < 0.4f ? 1f - In2(u / 0.4f) : Back((u - 0.4f) / 0.6f, 2.2f);
            return (Math.Max(0.02f, turn), u >= 0.4f);
        }

        /// <summary>The jar: how far off the board it is (reference units), its scale across and down about its foot, and its turn. It gathers itself, hops with a turn, lands, and trembles while it pours.</summary>
        public static (float Lift, float X, float Y, float Turn) Jar(NectarPassageScene scene, float t)
        {
            if (t < HoldEnds)
            {
                return (0f, 1f, 1f, 0f);
            }

            float crouch = Smooth(Span(t, HoldEnds, HopAt - HoldEnds)), u = Span(t, HopAt, JarLandsAt - HopAt);
            bool flies = u > 0f && u < 1f;
            float squash = (0.16f * crouch * (1f - Span(t, HopAt, 0.05f))) - (flies ? 0.12f * Sin(Pi * Clamp(u * 1.4f)) : 0f);
            squash += t >= JarLandsAt ? Wave(t - JarLandsAt, 0.17f, 9f, 30f, 1.57f) : 0f;
            squash += 0.014f * Span(t, SpillAt, 0.08f) * (1f - Span(t, StopAt, 0.12f)) * Sin(t * 46f);
            return (0.30f * scene.JarHeight * 4f * u * (1f - u), 1f + (squash * 0.72f), 1f - squash, flies ? 7f * Sin(2f * Pi * u) : 0f);
        }

        /// <summary>How much of the jar's soft glow shows: gone as it moves, back as the nectar runs out.</summary>
        public static float JarGlow(float t) => t < DrainAt ? 1f - Smooth(Span(t, HoldEnds, 0.1f)) : Span(t, DrainAt, 0.3f);

        /// <summary>The jar's shade on the frame while it is off it.</summary>
        public static NectarPose JarShade(NectarPassageScene scene, float lift) =>
            lift <= 1f ? default : new NectarPose(scene.JarX, scene.JarFoot + 4f, 1.9f * (1f - (lift / 300f)), 0.26f, 0f, 0.5f);

        /// <summary>A place of the next recipe hopping in once the surface has passed its foot: its scale (0 before).</summary>
        public static float Place(NectarPassageScene scene, float t, int column, float foot)
        {
            float u = Span(t, scene.PassedAt(foot) + (0.012f * column), PlaceFor);
            return u <= 0f ? 0f : Back(u, 1.1f);
        }

        /// <summary>Ingredient <paramref name="tile"/> of the next recipe's tray hopping in: its scale across and down about its foot (0 before).</summary>
        public static (float X, float Y) Tile(NectarPassageScene scene, float t, int tile)
        {
            float u = Span(t, scene.TrayPassedAt - 0.03f + (0.022f * tile), TileFor);
            if (u <= 0f)
            {
                return (0f, 0f);
            }

            float e = Back(u, 1.8f);
            return (Mix(0.5f, 1f, e), Math.Max(0f, e));
        }

        /// <summary>Mix gives a small beat as the page is clear.</summary>
        public static float MixScale(float t) => 1f + (0.05f * Sin(Pi * Span(t, EmptyAt - 0.03f, 0.22f)));

        // ---- The won rewards: out of the jar's neck, each into the checkpoint -----------------------------------------------------

        /// <summary>A won reward's size at the top of its arc by how many fly, and how far they fan out there.</summary>
        private static readonly float[] WonSizes = { 0f, 1.72f, 1.36f, 1.12f, 1.04f, 0.98f }, WonFans = { 0f, 0f, 160f, 146f, 112f, 92f };

        /// <summary>The side of a won reward's picture as it lands (reference units), and its count's letters and how far under its middle they stand.</summary>
        public const float WonSize = 122f, WonCount = 56f, WonCountY = 58f;

        /// <summary>
        /// Won reward <paramref name="i"/> of <paramref name="count"/> in its arc from the neck to the checkpoint (its scale 1 the
        /// checkpoint's size); nothing before it leaves and once it has landed.
        /// </summary>
        public static NectarPose Won(NectarPassageScene scene, float t, int i, int count)
        {
            float u = (t - WonAt - (NextWonAfter * i)) / FlyFor;
            if (u < 0f || u >= 1f)
            {
                return default;
            }

            int n = Math.Max(1, Math.Min(RewardRow.Most, count));
            float x0 = scene.MouthX, y0 = scene.MouthY - (0.30f * scene.JarHeight), top = scene.BarY - 205f, big = WonSizes[n];
            float fan = (i - ((count - 1) / 2f)) * WonFans[n] * Sin(Pi * Clamp(u * 1.05f)), late = (u - 0.58f) / 0.42f;
            float x = Mix(x0, scene.SpotX, Pow(u, 1.25f)) + fan, y = u < 0.58f ? Mix(y0, top, Out3(Clamp(u / 0.52f))) : Mix(top, scene.BarY, In2(late));
            float size = u < 0.58f ? Mix(0.35f, big, Out2(Clamp(u / 0.42f))) : Mix(big, 1f, Smooth(late));
            float stretch = (u < 0.3f ? 0.22f * (1f - (u / 0.3f)) : 0f) + (0.16f * Span(u, 0.82f, 0.15f));
            return new NectarPose(x, y, size * (1f - stretch), size * (1f + stretch), Mix(-22f, 0f, Smooth(u)) * (scene.SpotX < x0 ? 1f : -1f));
        }

        /// <summary>How much of its count shows: the count is gone as it lands, the checkpoint keeps its own.</summary>
        public static float WonCountAlpha(float t, int i) => 1f - Span((t - WonAt - (NextWonAfter * i)) / FlyFor, 0.86f, 0.12f);

        /// <summary>A won reward still in the neck is cut by its rim: down to where it shows, or the whole page once it is out.</summary>
        public static float WonCut(NectarPassageScene scene, float t, int i) =>
            (t - WonAt - (NextWonAfter * i)) / FlyFor < 0.2f ? scene.MouthY - Jar(scene, t).Lift + 8f : scene.Height;

        /// <summary>The soft light it flies in.</summary>
        public static NectarPose WonLight(NectarPassageScene scene, float t, int i, int count)
        {
            NectarPose at = Won(scene, t, i, count);
            float u = (t - WonAt - (NextWonAfter * i)) / FlyFor;
            return at.Shows ? new NectarPose(at.X, at.Y, 3.3f * at.ScaleX, 3.3f * at.ScaleX, 0f, 0.55f * (1f - (0.6f * u))) : default;
        }

        /// <summary>The sparkles a won reward trails: how many, and sparkle <paramref name="k"/>.</summary>
        public static int WonStars(int count) => count <= 1 ? 4 : 2;

        public static NectarPose WonStar(NectarPassageScene scene, float t, int i, int count, int k)
        {
            if ((t - WonAt - (NextWonAfter * i)) / FlyFor <= 0.16f || !Won(scene, t, i, count).Shows)
            {
                return default;
            }

            NectarPose at = Won(scene, t - (0.034f * (k + 1)), i, count);
            float size = 0.95f * (1f - (k / 5f));
            return at.Shows ? new NectarPose(at.X + StarX[k], at.Y + StarY[k], size, size, (40f * k) + (200f * t), 0.95f) : default;
        }

        private static readonly float[] StarX = { -30f, 26f, -14f, 20f }, StarY = { 14f, 24f, 40f, 6f };

        /// <summary>The flash on the checkpoint as reward <paramref name="i"/> lands in it, the last one's the biggest.</summary>
        public static NectarPose Flash(NectarPassageScene scene, float t, int i, int count)
        {
            float f = (t - LandedAt(i + 1)) / 0.24f;
            if (f <= 0f || f >= 1f)
            {
                return default;
            }

            float size = Mix(1.7f, 4f, Out3(f)) * (i == count - 1 ? 1f : 0.7f);
            return new NectarPose(scene.SpotX, scene.BarY, size, size, 0f, 0.85f * (1f - f));
        }

        /// <summary>The sparkles that fly out of the checkpoint as the last reward lands.</summary>
        public const int LandingStars = 7;

        public static NectarPose LandingStar(NectarPassageScene scene, float t, int count, int k)
        {
            float f = (t - LandedAt(count)) / 0.30f;
            if (f <= 0f || f >= 1f)
            {
                return default;
            }

            float a = (k * Pi * 2f / LandingStars) + 0.5f, size = 1.25f * Sin(Pi * f);
            return new NectarPose(scene.SpotX + (Cos(a) * Mix(56f, 150f, Out3(f))), scene.BarY + (Sin(a) * Mix(50f, 128f, Out3(f))), size, size, 70f * f);
        }

        // ---- The next checkpoint's answer, as the sign goes under -------------------------------------------------------------------

        private const float AnswerAt = DrainAt + 0.04f, AnswerFor = 0.62f;

        /// <summary>The soft light on the next checkpoint at (<paramref name="x"/>, <paramref name="y"/>) as the sign goes under.</summary>
        public static NectarPose AnswerLight(float t, float x, float y)
        {
            float g = Span(t, AnswerAt, AnswerFor);
            return g <= 0f || g >= 1f ? default : new NectarPose(x, y, 3.6f + (0.5f * g), 3.6f + (0.5f * g), 0f, 0.95f * Sin(Pi * Pow(g, 0.8f)));
        }

        /// <summary>The next checkpoint's own size as it answers, 1 at rest; <paramref name="final"/> the chest at the bar's end.</summary>
        public static float AnswerScale(float t, bool final)
        {
            float g = Span(t, AnswerAt, final ? AnswerFor : 0.60f);
            return final ? 1f + (0.09f * Sin(Pi * g)) : 1f + (0.13f * Sin(Pi * g) * (1f - (0.3f * g)));
        }

        public const int AnswerStars = 4;

        public static NectarPose AnswerStar(float t, float x, float y, int k)
        {
            float f = Span(Span(t, AnswerAt, AnswerFor), 0.08f + (0.13f * k), 0.42f), a = (k * 1.7f) + 0.4f, size = 1.05f * Sin(Pi * f);
            return f <= 0f || f >= 1f ? default : new NectarPose(x + (Cos(a) * 74f), y + (Sin(a) * 62f), size, size, 50f * f);
        }

        /// <summary>The glints over the clean board (<paramref name="panel"/>) as the nectar leaves it.</summary>
        public const int BoardStars = 4;

        private static readonly float[] BoardX = { 0.10f, 0.92f, 0.12f, 0.88f }, BoardY = { 0.10f, 0.30f, 0.74f, 0.90f }, BoardLate = { 0f, 0.05f, 0.10f, 0.13f };

        public static NectarPose BoardStar(Box panel, float t, int k)
        {
            float u = Span(t, DrainAt + 0.22f + BoardLate[k], 0.30f), size = 1.7f * Sin(Pi * u);
            return u <= 0f || u >= 1f ? default : new NectarPose(Mix(panel.Left, panel.Right, BoardX[k]), Mix(panel.Top, panel.Bottom, BoardY[k]), size, size, 50f * u);
        }
    }
}
