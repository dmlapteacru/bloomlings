using System;
using Sheet = Bloomlings.Client.UI.Design.SprigGardenPassageSheet;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>The trowel at a moment: where its tip stands (units), how far its handle leans to the right of upright (degrees), its size, how much of its blade is under the earth and how high it is over it.</summary>
    public readonly struct PassageTrowel
    {
        public PassageTrowel(float x, float y, float lean, float size, float depth, float height)
        {
            X = x;
            Y = y;
            Lean = lean;
            Size = size;
            Depth = depth;
            Height = height;
        }

        public float X { get; }

        public float Y { get; }

        public float Lean { get; }

        public float Size { get; }

        public float Depth { get; }

        public float Height { get; }

        public bool Shows => Size > 0f;
    }

    /// <summary>A smooth way through named places at shares of its time: Catmull-Rom lines on uneven times, at rest at both ends.</summary>
    internal sealed class PassageWay
    {
        private readonly float[] _at;

        public PassageWay(float[] at, float[] x, float[] y, float[] lean, float[] size)
        {
            _at = at;
            X = x;
            Y = y;
            Lean = lean;
            Size = size;
        }

        public float[] X { get; }

        public float[] Y { get; }

        public float[] Lean { get; }

        public float[] Size { get; }

        /// <summary>One of its lines at share <paramref name="u"/> of the way.</summary>
        public float At(float[] line, float u)
        {
            int i = 0, last = _at.Length - 2;
            while (i < last && u > _at[i + 1])
            {
                i++;
            }

            return SprigGardenPassage.Curve(u, _at[i], _at[i + 1], line[i], line[i + 1], i == 0 ? 0f : Slope(line, i), i == last ? 0f : Slope(line, i + 1));
        }

        private float Slope(float[] line, int i) => (line[i + 1] - line[i - 1]) / (_at[i + 1] - _at[i - 1]);
    }

    /// <summary>
    /// The sign at a moment: its foot, its scale and turn, and how each part swings about its own nail (degrees) and slips down (units)
    /// as it lands, sways and is struck. <see cref="Part"/> places a part of it.
    /// </summary>
    public readonly struct PassageSign
    {
        internal PassageSign(float x, float y, float scaleX, float scaleY, float turn, float board, float plank, float title, float flowerLeft, float flowerRight, float drop)
        {
            X = x;
            Y = y;
            ScaleX = scaleX;
            ScaleY = scaleY;
            Turn = turn;
            Board = board;
            Plank = plank;
            Title = title;
            FlowerLeft = flowerLeft;
            FlowerRight = flowerRight;
            Drop = drop;
        }

        public float X { get; }

        public float Y { get; }

        public float ScaleX { get; }

        public float ScaleY { get; }

        public float Turn { get; }

        public float Board { get; }

        public float Plank { get; }

        public float Title { get; }

        public float FlowerLeft { get; }

        public float FlowerRight { get; }

        public float Drop { get; }

        public bool Shows => ScaleX > 0f;

        /// <summary>
        /// A part whose middle is (<paramref name="dx"/>, <paramref name="dy"/>) from the foot of the upright sign, swinging by
        /// <paramref name="own"/> degrees about a nail <paramref name="nail"/> units over it, <paramref name="size"/> times its size.
        /// </summary>
        public PassagePose Part(float dx, float dy, float own, float nail = 0f, float size = 1f, float sizeY = -1f, float alpha = 1f)
        {
            (float ax, float ay) = SprigGardenPassage.Turned(dx * ScaleX, (dy - nail) * ScaleY, Turn);
            (float bx, float by) = SprigGardenPassage.Turned(0f, nail * ScaleY, Turn + own);
            return new PassagePose(X + ax + bx, Y + ay + by, ScaleX * size, ScaleY * (sizeY < 0f ? size : sizeY), Turn + own, alpha);
        }

        /// <summary>
        /// Something on the board, (<paramref name="dx"/>, <paramref name="dy"/>) from its middle: it swings and slips with the board, turned
        /// by <paramref name="own"/> degrees more, <paramref name="size"/> times its size.
        /// </summary>
        public PassagePose On(float dx, float dy, float own = 0f, float size = 1f, float sizeY = -1f, float alpha = 1f)
        {
            PassagePose board = Part(0f, SprigGardenPassage.BoardY + (Drop * 0.6f), Board, SprigGardenPassage.BoardNail);
            (float x, float y) = SprigGardenPassage.Turned(dx * ScaleX, dy * ScaleY, board.Turn);
            return new PassagePose(board.X + x, board.Y + y, ScaleX * size, ScaleY * (sizeY < 0f ? size : sizeY), board.Turn + own, alpha);
        }

        /// <summary>The small plank, on its own nail.</summary>
        public PassagePose SmallPlank => Part(0f, SprigGardenPassage.PlankY + Drop, Plank, 60f);

        /// <summary>Something on the small plank, (<paramref name="dx"/>, <paramref name="dy"/>) from its middle: it swings and slips with it.</summary>
        public PassagePose OnPlank(float dx, float dy)
        {
            PassagePose plank = SmallPlank;
            (float x, float y) = SprigGardenPassage.Turned(dx * ScaleX, dy * ScaleY, plank.Turn);
            return new PassagePose(plank.X + x, plank.Y + y, ScaleX, ScaleY, plank.Turn);
        }
    }

    /// <summary>The passage's sign with the next garden, the trowel that digs it out, and the won reward's flight to the bar.</summary>
    public static partial class SprigGardenPassage
    {
        // ---- The trowel -----------------------------------------------------------------------------------------------------

        /// <summary>How the trowel leans as it goes in, the first time and the second (degrees), and how deep its blade goes (units).</summary>
        private const float Lean1 = 35f, Lean2 = 24f, Depth1 = 205f, Depth2 = 170f;

        /// <summary>The tip's place when the blade is <paramref name="depth"/> in the earth at (x, y).</summary>
        private static (float X, float Y) Reach(float x, float y, float lean, float depth)
        {
            float a = Radians(lean);
            return (x - (Sin(a) * depth), y + (Cos(a) * depth));
        }

        /// <summary>
        /// The trowel: a swoop down its own axis, the first stab, the heave, up with the clods in one loop and down inside the trench against
        /// its far wall, the second stab and heave, which break that wall and throw it up to the left, and home in one arc on the screen: up with
        /// the wall, over, down at the right of the page, and in under the beds onto its card, hardly turning on the way.
        /// </summary>
        public static PassageTrowel Trowel(PassageScene s, float t)
        {
            if (t < TrowelFrom || t >= CardAt)
            {
                return default;
            }

            if (t < StabAt)
            {
                float u = Span(t, TrowelFrom, StabAt - TrowelFrom), e = In2(u), far = 880f * (1f - e), a = Radians(Lean1 + (8f * (1f - e))), size = Mix(1.16f, 1f, e);
                return new PassageTrowel(s.In1X + (Sin(a) * far), s.In1Y - (Cos(a) * far) - (40f * Sin((float)Math.PI * u)), Lean1 - (26f * (1f - u) * (1f - u)), size, 0f, 22f + (60f * Math.Abs(size - 1f)));
            }

            if (t < BiteAt)
            {
                float depth = Depth1 * Out2(Span(t, StabAt, 0.055f)), l = In2(Span(t, LeverAt, BiteAt - LeverAt)), lean = Lean1 + Wave(t - StabAt, 5f, 22f, 70f) + (27f * l);
                (float x, float y) = Reach(s.In1X + (10f * l), s.In1Y - (20f * l), lean, depth);
                return new PassageTrowel(x, y, lean, 1f, depth, 0f);
            }

            if (t < Stab2At)
            {
                float u = Span(t, BiteAt, Stab2At - BiteAt), e = (float)Math.Pow(u, 0.82), a = (1f - e) * (1f - e), b = 2f * e * (1f - e), c = e * e, size = 1f + (0.10f * Sin((float)Math.PI * u));
                (float x, float y) = Reach(s.In1X + 10f, s.In1Y - 20f, Lean1 + 27f, Depth1);
                return new PassageTrowel((a * x) + (b * (s.In2X + 210f)) + (c * s.In2X), (a * y) + (b * (s.In2Y - 330f)) + (c * s.In2Y), (a * (Lean1 + 27f)) + (b * 58f) + (c * Lean2), size, 0f, 22f + (60f * Math.Abs(size - 1f)));
            }

            if (t < Bite2At)
            {
                float depth = Depth2 * Out2(Span(t, Stab2At, 0.03f)), l = In2(Span(t, Lever2At, Bite2At - Lever2At)), lean = Lean2 + (30f * l);
                (float x, float y) = Reach(s.In2X, s.In2Y - (26f * l), lean, depth);
                return new PassageTrowel(x, y, lean, 1f, depth, 0f);
            }

            float way = Span(t, Bite2At, CardAt - Bite2At), scale = s.Home.At(s.Home.Size, way);
            return new PassageTrowel(s.Home.At(s.Home.X, way), s.Home.At(s.Home.Y, way), s.Home.At(s.Home.Lean, way), scale, 0f, 22f + (70f * scale * (1f - Span(t, CardAt - 0.2f, 0.2f))));
        }

        /// <summary>Whether the trowel on its way home has come to its card: the card's count and "+" lie over it from then on, as they do once it is there.</summary>
        public static bool OverCard(PassageScene s, float t)
        {
            PassageTrowel at = t < TapsAt - 0.05f ? default : Trowel(s, t);
            return at.Shows && at.X < s.Card.Right + 60f && at.Y > s.Card.Top - 60f;
        }

        /// <summary>The trowel's way home from the second bite: up with the wall it breaks, over and down in one arc, off the beds as they take taps, onto the card.</summary>
        internal static PassageWay HomeKeys(PassageScene s)
        {
            (float x0, float y0) = Reach(s.In2X, s.In2Y - 26f, Lean2 + 30f, Depth2);
            return new PassageWay(
                new[] { 0f, 0.14f, 0.30f, 0.565f, 0.81f, 1f },
                new[] { x0, s.In2X - 6f, s.In2X + 130f, s.TipX + 170f, s.TipX + 42f, s.TipX },
                new[] { y0, s.In2Y - 290f, s.In2Y - 90f, s.Card.Top + 84f, s.TipY - 12f, s.TipY },
                new[] { Lean2 + 30f, 60f, 66f, 76f, 56f, 45f },
                new[] { 1f, 0.88f, 0.60f, 0.42f, 0.30f, s.HomeSize });
        }

        /// <summary>A cubic from <paramref name="a"/> to <paramref name="b"/> over [<paramref name="from"/>, <paramref name="to"/>] with the slopes at its ends.</summary>
        internal static float Curve(float u, float from, float to, float a, float b, float slopeA, float slopeB)
        {
            float d = to - from, k = Clamp((u - from) / d), k2 = k * k, k3 = k2 * k;
            return (((2f * k3) - (3f * k2) + 1f) * a) + ((k3 - (2f * k2) + k) * slopeA * d) + (((3f * k2) - (2f * k3)) * b) + ((k3 - k2) * slopeB * d);
        }

        // ---- The sign -------------------------------------------------------------------------------------------------------

        /// <summary>The parts' middles over the sign's foot (units), and the flowered plank's scale (Decor/ui9-sign-flowers, 1061 × 255).</summary>
        public const float PostY = 24f, TitleY = -972f, BoardY = -688f, PlankY = -346f, TitleScale = 940f / 1061f, TitleWidth = 1061f, TitleHeight = 255f;

        /// <summary>The board hangs on a nail so far over its middle; "Next reward" on it, over the rewards' panel: inside the cream, from the board's middle.</summary>
        public const float BoardNail = 200f, NextY = -128f;

        public static readonly Box RewardPanel = new Box(-292f, -83f, 292f, 187f);

        /// <summary>The flowers of the plank, cut out to sway over its own: their middles in its picture.</summary>
        public const float FlowerLeftX = 119f, FlowerRightX = 940f, FlowerY = 147f;

        /// <summary>
        /// The sign: falling in, landing with a rattle of its parts, swaying a little while it is read, struck by the blade, heaved, and
        /// flung up and out with the first clods.
        /// </summary>
        public static PassageSign Sign(PassageScene s, float t)
        {
            if (t < SignFrom || t > BiteAt + 0.30f)
            {
                return default;
            }

            float u = Span(t, SignFrom, SignHitAt - SignFrom), d = Math.Max(0f, t - SignHitAt), h = Math.Max(0f, t - StabAt), w = t - SignHitAt, v = Span(t, BiteAt, 0.30f);
            float x = s.FootX, y = s.FootY - ((s.FootY + 260f) * (1f - In2(u))), size = Mix(1.14f, 1f, u);
            float squash = d > 0f ? Wave(d, 0.10f, 12f, 36f, 1.57f) : -0.05f * u;
            float rest = Clamp((w - 0.20f) / 0.3f) * (1f - Span(t, StabAt, 0.05f)), l = In2(Span(t, LeverAt, BiteAt - LeverAt)), lag = -14f * v;
            float turn = Mix(-7f, 0f, u) + Wave(d, 3f, 9f, 27f) + (rest * 0.55f * Sin(w * 3.3f)) + Wave(h, -4.5f, 9f, 40f) - (8f * l) - (58f * v);
            y -= Math.Abs(Wave(h, 13f, 12f, 30f)) + (24f * l) + ((s.FootY + 520f) * ((Out2(v) * 0.55f) + (v * 0.45f)));
            x -= 520f * v;
            size *= 1f + (0.16f * v);
            float board = Wave(d, 4f, 8f, 20f, -0.3f) + (rest * 0.8f * Sin((w * 3.3f) - 0.7f)) + Wave(h, -3f, 7f, 24f) + (lag * 0.6f);
            float plank = Wave(d, 8f, 7f, 23f, -0.5f) + (rest * 1.2f * Sin((w * 3.3f) - 1.3f)) + Wave(h, -7f, 7f, 26f) + lag;
            float title = Wave(d, 2f, 8f, 24f, 0.6f) + Wave(h, 2.5f, 7f, 28f) + (lag * 0.4f) - (rest * 0.35f * Sin((w * 3.3f) + 0.5f));
            float shaken = Wave(d, 9f, 6f, 19f) + Wave(h, 8f, 7f, 24f);
            return new PassageSign(x, y, size * (1f + (squash * 0.6f)), size * (1f - squash), turn, board, plank, title,
                title + shaken + (rest * 3f * Sin((w * 4.1f) + 1f)), title - shaken - (rest * 3f * Sin((w * 4.1f) - 1f)), Wave(d, 20f, 10f, 31f));
        }

        /// <summary>The sign's soft shade on the earth behind it, once it stands.</summary>
        public static PassagePose SignShade(PassageScene s, float t)
        {
            PassageSign sign = Sign(s, t);
            return !sign.Shows || t < SignHitAt || t >= BiteAt ? default : new PassagePose(sign.X + 16f, sign.Y + BoardY + 60f, 9.4f, 9.2f, 0f, 0.30f);
        }

        /// <summary>
        /// A next reward hopping out on the board, <paramref name="late"/> seconds after the first (<see cref="RewardLate"/>; its count
        /// <see cref="CountLate"/> after it), breathing while it is read: its scale and its own turn. A chest shoots over its size less,
        /// clear of the words over it.
        /// </summary>
        public static (float Scale, float Turn) Reward(float t, float late, bool chest, bool count = false)
        {
            float over = chest ? 1f : 1.8f, g = Span(t, SignHitAt + late + (count ? CountLate : 0f), RewardFor), own = count ? 0.4f : 1f;
            if (g <= 0f)
            {
                return (0f, 0f);
            }

            float breath = 1f + (0.018f * Sin(Math.Max(0f, t - SignHitAt - 0.30f) * 5.2f));
            return (Back(g, over) * breath, (Wave(t - SignHitAt, 10f, 9f, 24f) - (14f * Span(t, BiteAt, 0.30f))) * own);
        }

        /// <summary>How late next reward <paramref name="i"/> of <paramref name="count"/> hops out: several ripple out within a twentieth of a second, so that the reading rest stays.</summary>
        public static float RewardLate(int i, int count) => count <= 1 ? 0f : i * 0.05f / (count - 1);

        // ---- The won reward -------------------------------------------------------------------------------------------------

        /// <summary>
        /// Several won rewards spring out so long one after another, hang whole beside each other for a quarter of a second, so that the row is
        /// read before it goes, and set off so long one after another, so that each lands on its own.
        /// </summary>
        public const float PopApart = 0.05f, RowHeld = 0.25f, FlyApart = 0.08f;

        /// <summary>A reward has sprung out whole so long after it began to.</summary>
        private const float PopFor = CrouchAt - HoldEnds;

        /// <summary>When won reward <paramref name="i"/> of <paramref name="rewards"/> crouches to fly, in seconds after the last gem.</summary>
        private static float LeavesAt(int i, int rewards) => rewards <= 1 ? CrouchAt : HoldEnds + PopFor + ((rewards - 1) * PopApart) + RowHeld + (i * FlyApart);

        /// <summary>When it lands in the checkpoint.</summary>
        public static float LandsAt(int i, int rewards) => LeavesAt(i, rewards) + LandAt - CrouchAt;

        /// <summary>Won reward <paramref name="i"/>'s own time: a lone one's, begun later and standing still while the row hangs.</summary>
        private static float Own(float t, int i, int rewards)
        {
            float leaves = LeavesAt(i, rewards);
            return rewards <= 1 ? t : t >= leaves ? CrouchAt + t - leaves : Math.Min(CrouchAt, t - (i * PopApart));
        }

        /// <summary>
        /// How much later than a lone reward the last of the won ones lands: the check comes with it, and the earth holds back for it
        /// (<see cref="Tale"/>).
        /// </summary>
        public static float Late(int rewards) => rewards <= 1 ? 0f : LandsAt(rewards - 1, rewards) - LandAt;

        /// <summary>The sign is read a fifth of a second longer with several rewards on it, and a tenth more for each beyond the second.</summary>
        public static float Rest(int rewards) => rewards <= 1 ? 0f : 0.2f + ((rewards - 2) * 0.1f);

        /// <summary>The part of the reading the longer rest is spread over.</summary>
        private const float RestFrom = 1.65f;

        /// <summary>
        /// The passage's own time at <paramref name="t"/> seconds after the last gem landed, for a garden that won <paramref name="won"/>
        /// rewards with <paramref name="next"/> on the sign after it: the same to a lone reward's landing, slower until the last has landed and
        /// its check has stood for a moment, <see cref="Late"/> behind from the slide on, a little slower while the sign is read, and
        /// <see cref="Rest"/> further behind from the trowel's coming on. With one reward won and one next the two are one.
        /// </summary>
        public static float Tale(float t, int won, int next = 1)
        {
            float late = Late(won), rest = Rest(next), held = SlideAt - LandAt;
            if (late > 0f && t > LandAt)
            {
                t = t < SlideAt + late ? LandAt + ((t - LandAt) * held / (held + late)) : t - late;
            }

            float read = TrowelFrom - RestFrom;
            return rest <= 0f || t <= RestFrom ? t : t < TrowelFrom + rest ? RestFrom + ((t - RestFrom) * read / (read + rest)) : t - rest;
        }

        /// <summary>The size of each of several won rewards beside one alone, so that they hang side by side over the beds with a clear gap between them.</summary>
        public static float WonSize(int rewards) => rewards <= 1 ? 1f : Math.Min(0.8f, 2.9f / rewards);

        /// <summary>The middles of two of them are so many of their widths apart.</summary>
        private const float WonGap = 1.32f;

        /// <summary>How far from the beds' middle won reward <paramref name="i"/> hangs, and how much lower than the middle one.</summary>
        private static (float X, float Y) WonPlace(PassageScene s, int i, int rewards)
        {
            float from = i - ((rewards - 1) / 2f);
            return (from * 1.9f * WonGap * WonSize(rewards) * s.SpotSize, from * from * 9f);
        }

        /// <summary>
        /// Won reward <paramref name="i"/> of <paramref name="rewards"/>, in checkpoint icons (scale 1 is the bar's own), at <paramref name="t"/>
        /// seconds after the last gem (not <see cref="Tale"/>): it springs out of the beds, hangs, crouches and flies in an arc into the
        /// garden's checkpoint, shrinking to about a third over its last three frames. Nothing once it has landed: the bar's own icon answers
        /// then (<see cref="Bump"/>).
        /// </summary>
        public static PassagePose Won(PassageScene s, float t, int i = 0, int rewards = 1)
        {
            t = Own(t, i, rewards);
            if (t < HoldEnds || t >= LandAt)
            {
                return default;
            }

            float u = Span(t, HoldEnds, CrouchAt - HoldEnds), k = Back(u, 2f), f = Span(t, FlyAt, LandAt - FlyAt), crouch = Smooth(Span(t, CrouchAt, FlyAt - CrouchAt)) * (1f - Clamp(f * 6f));
            (float x, float y, float vx) = Flight(s, f, 26f * Smooth(Span(t, CrouchAt, FlyAt - CrouchAt)), WonPlace(s, i, rewards));
            float air = Sin((float)Math.PI * f), size = Mix(1.9f * WonSize(rewards), 1f, Smooth(f)) * Mix(1f, 0.33f, Span(t, LandAt - ShrinkFor, ShrinkFor - 0.010f));
            y += f <= 0f ? 150f * (1f - Out3(u)) : 0f;
            return new PassagePose(x, y, size * k * (1f + (0.13f * crouch) - (0.10f * air)), size * k * (1f - (0.17f * crouch) + (0.16f * air)), Math.Max(-26f, Math.Min(26f, vx * 0.045f)) * air);
        }

        /// <summary>A flying reward shrinks into the bar for so long before it lands; its count is gone by then.</summary>
        private const float ShrinkFor = 0.055f;

        /// <summary>How big won reward <paramref name="i"/>'s count is beside its icon: it hops out a beat after it, and is dropped on the way, before the reward shrinks into the bar.</summary>
        public static float WonCount(float t, int i = 0, int rewards = 1) =>
            Back(Span(t - (i * PopApart), HoldEnds + 0.06f, 0.17f), 2.2f) * (1f - Smooth(Span(Own(t, i, rewards), LandAt - ShrinkFor - 0.06f, 0.06f)));

        /// <summary>How many of the won rewards have landed in the checkpoint at <paramref name="t"/> seconds after the last gem.</summary>
        public static int Landed(float t, int rewards)
        {
            int n = 0;
            while (n < rewards && t >= LandsAt(n, rewards))
            {
                n++;
            }

            return n;
        }

        /// <summary>The checkpoint's answer to every reward but the last one's (that one pops it, with the check): how big its icon is.</summary>
        public static float Bump(float t, int rewards)
        {
            float bump = 0f;
            for (int i = 0; i + 1 < rewards; i++)
            {
                bump = Math.Max(bump, Sin((float)Math.PI * Span(t, LandsAt(i, rewards), 0.075f)));
            }

            return 1f + (0.20f * bump);
        }

        /// <summary>How big the checkpoint's own count still is once the last reward has landed: it shrinks away as the check comes, over five frames.</summary>
        public static float CountLeft(float t, int rewards) => 1f - Smooth(Span(t, LandsAt(rewards - 1, rewards), 0.08f));

        /// <summary>The way of the won reward at share <paramref name="f"/> of its flight: an arc swinging out to the other side first, and how fast it goes across.</summary>
        private static (float X, float Y, float SpeedX) Flight(PassageScene s, float f, float crouch, (float X, float Y) place)
        {
            float e = Mix(Smooth(f), In2(f), 0.45f), a = 1f - e;
            float x0 = s.BedsX + place.X, y0 = s.BedsY - 60f + crouch + place.Y, x2 = s.BedsX + ((s.BedsX - s.SpotX) * 0.75f) + 60f + (place.X * 0.6f), y2 = Mix(s.BedsY - 60f + crouch, s.SpotY, 0.42f);
            return ((a * a * x0) + (2f * a * e * x2) + (e * e * s.SpotX), (a * a * y0) + (2f * a * e * y2) + (e * e * s.SpotY), (2f * a * (x2 - x0)) + (2f * e * (s.SpotX - x2)));
        }

        /// <summary>Won reward <paramref name="i"/>'s shade on the beds, and the soft light round it.</summary>
        public static (PassagePose Shade, PassagePose Light) WonGround(PassageScene s, float t, int i = 0, int rewards = 1)
        {
            PassagePose won = Won(s, t, i, rewards);
            if (!won.Shows)
            {
                return default;
            }

            t = Own(t, i, rewards);
            (float dx, _) = WonPlace(s, i, rewards);
            float m = WonSize(rewards), u = Span(t, HoldEnds, CrouchAt - HoldEnds), k = Back(u, 2f) * m, f = Span(t, FlyAt, LandAt - FlyAt), glow = 5.6f * m * Out2(u) * Mix(1f, 0.5f, f);
            return (new PassagePose(s.BedsX + 8f + dx, s.BedsY + 92f, 2.7f * k * (1f - f), 0.8f * k * (1f - f), 0f, 0.75f * (1f - Span(f, 0f, 0.6f))), new PassagePose(won.X, won.Y, glow, glow, 0f, 0.55f * (1f - Smooth(f))));
        }

        /// <summary>
        /// The stars at <paramref name="t"/> seconds after the last gem: eight round the rewards as they spring out, seven the last one leaves
        /// on its way, six round the checkpoint as it lands.
        /// </summary>
        public const int Stars = 21;

        private static readonly float[] Strewn = { -26f, 22f, -12f, 30f, -20f, 12f, -8f };

        public static PassagePose Star(PassageScene s, int i, float t, int rewards = 1)
        {
            float pi = (float)Math.PI, last = Own(t, Math.Max(1, rewards) - 1, rewards), across = 1f + (0.35f * Math.Max(0, rewards - 1));
            if (i < 8)
            {
                float a = (i * pi / 4f) + 0.3f, w = Span(t, HoldEnds + 0.05f + (0.01f * (i % 3)), 0.34f), k = 1.5f * Sin(pi * w) * (0.7f + (0.3f * (i % 2)));
                return w <= 0f || w >= 1f ? default : new PassagePose(s.BedsX + (Cos(a) * across * Mix(100f, 270f, Out3(w))), s.BedsY - 60f + (Sin(a) * Mix(90f, 230f, Out3(w))), k, k, 80f * w);
            }

            if (i < 15)
            {
                float at = FlyAt + 0.03f + (0.034f * (i - 8)), w = Span(last, at, 0.24f), k = 1.25f * Sin(pi * w);
                (float x, float y, _) = Flight(s, Span(at, FlyAt, LandAt - FlyAt), 26f, WonPlace(s, Math.Max(0, rewards - 1), Math.Max(1, rewards)));
                return w <= 0f || w >= 1f || last >= LandAt ? default : new PassagePose(x + Strewn[i - 8], y + (40f * w), k, k, 80f * w);
            }

            float r = (i - 15) * pi / 3f + 0.5f, f = Span(last, LandAt, 0.22f), size = 1.1f * Sin(pi * f);
            return f <= 0f || f >= 1f ? default : new PassagePose(s.SpotX + (Cos(r) * Mix(60f, 150f, Out3(f))), s.SpotY + (Sin(r) * Mix(50f, 120f, Out3(f))), size, size, 70f * f);
        }

        /// <summary>The glow behind the checkpoint's icon as won reward <paramref name="i"/> lands in it, brightest for the last: never over it, so the icon keeps its colours.</summary>
        public static PassagePose Flash(PassageScene s, float t, int i = 0, int rewards = 1)
        {
            t = Own(t, i, rewards);
            float f = Span(t, LandAt, 0.22f), k = Mix(2.8f, 4.4f, Out3(f));
            return t < LandAt || f >= 1f ? default : new PassagePose(s.SpotX, s.SpotY, k, k, 0f, (i >= rewards - 1 ? 1f : 0.7f) * (1f - f));
        }

        /// <summary>The stars round the shovel's card as the trowel lands on it.</summary>
        public const int CardStars = 6;

        public static PassagePose CardStar(PassageScene s, int i, float t)
        {
            float f = Span(t, CardAt, 0.15f), a = (i * (float)Math.PI / 3f) + 0.4f, k = 1.2f * Sin((float)Math.PI * f);
            return f <= 0f || f >= 1f ? default : new PassagePose(s.Card.CenterX + (Cos(a) * Mix(80f, 175f, Out3(f))), s.Card.Top + 100f + (Sin(a) * Mix(60f, 140f, Out3(f))), k, k, 70f * f);
        }
    }
}
