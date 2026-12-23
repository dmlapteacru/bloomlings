using System;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>The floating sign at a moment: its middle on the page (reference units), its turn (degrees clockwise) and its scale. Everything on it is placed from its middle.</summary>
    public readonly struct NectarSign
    {
        public NectarSign(float x, float y, float turn, float scale)
        {
            X = x;
            Y = y;
            Turn = turn;
            Scale = scale;
        }

        public float X { get; }

        public float Y { get; }

        public float Turn { get; }

        public float Scale { get; }

        /// <summary>Whether it is on the page.</summary>
        public bool Shows => Scale > 0f;

        /// <summary>Something standing on it <paramref name="dx"/>, <paramref name="dy"/> from its middle, turned by its own turn beside the sign's.</summary>
        public NectarPose Part(float dx, float dy, float own = 0f, float scaleX = 1f, float scaleY = 1f, float alpha = 1f)
        {
            (float x, float y) = BloomNectarPassage.Turned(dx * Scale, dy * Scale, Turn);
            return new NectarPose(X + x, Y + y, scaleX * Scale, scaleY * Scale, Turn + own, alpha);
        }
    }

    /// <summary>A reward's place on the sign, from its middle: its icon's middle and the side of its square.</summary>
    public readonly struct NectarRewardPlace
    {
        public NectarRewardPlace(float x, float y, float side)
        {
            X = x;
            Y = y;
            Side = side;
        }

        public float X { get; }

        public float Y { get; }

        public float Side { get; }
    }

    public static partial class BloomNectarPassage
    {
        /// <summary>From the sign's middle: "Next reward", the ribbon with the recipe's number, and the rewards' panel's middle.</summary>
        public const float WordsY = -116f, RibbonY = -238f, TitleY = RibbonY - 5f, RewardsY = 54f;

        /// <summary>The words' letters (reference units high), and how wide they may be.</summary>
        public const float TitleLetters = 106f, WordsLetters = 60f, TitleWidest = 600f, WordsWidest = 470f;

        /// <summary>
        /// The sign at <paramref name="t"/>: it comes up through the nectar leaning, in one motion a little over its place and back, rides on
        /// the nectar with a gentle bob and tilt all the time it stands, and goes down with it as it runs out, turning.
        /// </summary>
        public static NectarSign Sign(NectarPassageScene s, NectarSurface surface, float t)
        {
            NectarMoments m = s.At;
            if (t < m.SignFrom || t > m.Empty)
            {
                return default;
            }

            float radius = BloomNectarPassageSheet.SignRadius, up = Swing(t - m.SignFrom, NectarMoments.SignFor, 0.84f), d = t - m.SignUp, v = t - m.Drain;
            float rides = Smooth(Span(d, -0.10f, 0.45f)) * (1f - Span(v, 0f, 0.1f)), low = s.Height - s.SignY + radius + 90f;
            float x = s.SignX, y = s.SignY + surface.Level - s.Level + (low * (1f - up)) + (5.5f * rides * Sin(d * 5.2f)), scale = Mix(0.86f, 1f, Clamp(up));
            float turn = (11f * (1f - up)) + Wave(d + 0.02f, -2f, 6.5f, 15f) + (1.6f * rides * Sin((d * 4.1f) + 0.6f));
            if (v > 0f)
            {
                float g = Span(v, 0f, NectarMoments.DrainFor);
                y += 270f * Smooth(Span(v, 0f, 0.24f));
                turn += (-26f * In2(g)) - (3f * Sin(Pi * Clamp(g * 2.2f)));
                scale *= 1f - (0.20f * In2(g));
                x += 46f * Sin(Pi * g);
            }

            return y - (radius * 1.1f) > s.Height ? default : new NectarSign(x, y, turn, scale);
        }

        /// <summary>One of the ribbon's two tails (<paramref name="right"/>), swaying behind the ring and lagging behind the sign.</summary>
        public static NectarPose Tail(NectarPassageScene s, in NectarSign sign, float t, bool right)
        {
            float lag = (-9f * (1f - Smooth(Span(t, s.At.SignFrom, NectarMoments.SignFor + 0.05f)))) + Wave(t - s.At.SignUp, 8f, 6f, 15f) + (t > s.At.Drain ? 16f * Smooth(Span(t, s.At.Drain, 0.2f)) : 0f), side = right ? 1f : -1f;
            return sign.Part(side * 298f, RibbonY + 26f, side * ((lag * 0.9f) + (2.2f * Sin((t * 3.4f) + side))));
        }

        /// <summary>The ribbon over the ring.</summary>
        public static NectarPose Ribbon(NectarPassageScene s, in NectarSign sign, float t) => sign.Part(0f, RibbonY, Wave(t - s.At.SignUp, 1.4f, 7f, 20f));

        // The next recipe's own ingredients about the ring: the first two before its lower edge, the next two peeping from behind it.
        private static readonly float[] BunchX = { -322f, 324f, -248f, 254f }, BunchY = { 196f, 190f, 302f, 298f }, BunchSize = { 214f, 208f, 176f, 170f }, BunchTurn = { -14f, 12f, -34f, 30f };

        public const int Bunch = 4, BunchBefore = 2;

        /// <summary>Ingredient <paramref name="i"/> tucked about the ring (its scale its picture's side), and which of the next recipe's it is.</summary>
        public static NectarPose BunchFruit(NectarPassageScene s, in NectarSign sign, float t, int i) =>
            sign.Part(BunchX[i], BunchY[i], BunchTurn[i] + Wave(t - s.At.SignUp, i % 2 == 0 ? 7f : -7f, 5f, 13f) + (1.6f * Sin((t * 2.3f) + (i * 1.7f))), BunchSize[i], BunchSize[i]);

        public static NectarIngredient BunchKind(NectarPassageScene s, int i) => s.Next[i % s.Next.Count];

        /// <summary>The shade a front one throws on the ring.</summary>
        public static NectarPose BunchShade(in NectarSign sign, int i) => sign.Part((BunchX[i] * 0.97f) + 4f, BunchY[i] + 16f, 0f, BunchSize[i] / 84f, BunchSize[i] / 100f, 0.38f);

        /// <summary>The foam gathering where the ring looks out of the surface, behind the ribbon.</summary>
        public static NectarPose SignFoam(NectarPassageScene s, NectarSurface surface, in NectarSign sign, float t, bool right)
        {
            float d = t - s.At.SignUp, v = t - s.At.Drain;
            if (d <= 0f || v >= 0.05f)
            {
                return default;
            }

            float side = right ? 1f : -1f, x = sign.X + (side * (188f + (4f * Sin(t * 3f)))), g = 0.86f * Back(Span(d, 0.02f, 0.2f), 1.6f) * (1f - Span(v, -0.02f, 0.07f));
            return new NectarPose(x, surface.At(x) + 3f, side * g, g);
        }

        /// <summary>The piece of <see cref="BloomNectarPassageSheet.Foam"/> it is, and the point of it that is placed (the cell's pixels).</summary>
        public static readonly NectarCell FoamPiece = new NectarCell(new Box(BloomNectarPassageSheet.Foam.Source.Left + 188f, BloomNectarPassageSheet.Foam.Source.Top + 6f,
            BloomNectarPassageSheet.Foam.Source.Left + 258f, BloomNectarPassageSheet.Foam.Source.Top + 100f), 34f, 50f, BloomNectarPassageSheet.Foam.Scale);

        // ---- The next rewards on it ---------------------------------------------------------------------------------------------------

        /// <summary>The soft light behind the rewards.</summary>
        public static NectarPose RewardsLight(NectarPassageScene s, in NectarSign sign, float t)
        {
            float b = 1f + (0.05f * Sin((t - s.At.SignUp) * 4f));
            return sign.Part(0f, RewardsY, 0f, 4.9f * b, 3.7f * b, 0.50f);
        }

        /// <summary>
        /// Where the next stage's rewards stand in the sign's round (from its middle): one big, two or three in a row, four and five in two
        /// rows (<see cref="RewardRow"/> lays them out in the other passages' oblong panels).
        /// </summary>
        public static NectarRewardPlace[] RewardPlaces(int count)
        {
            int n = Math.Max(1, Math.Min(RewardRow.Most, count)), first = n <= 3 ? n : (n + 1) / 2;
            var places = new NectarRewardPlace[n];
            for (int i = 0; i < n; i++)
            {
                bool under = i >= first;
                int inRow = under ? n - first : first, at = under ? i - first : i;
                places[i] = new NectarRewardPlace((at - ((inRow - 1) / 2f)) * RewardApart[n], (n > 3 ? (under ? 88f : -58f) : n == 1 ? 0f : 4f) + RewardsY, RewardSides[n]);
            }

            return places;
        }

        private static readonly float[] RewardSides = { 0f, 232f, 182f, 144f, 136f, 130f }, RewardApart = { 0f, 0f, 214f, 166f, 186f, 157f };

        /// <summary>A reward's count's letters by how many there are (reference units), and how wide the count may be beside its icon's side.</summary>
        public static float RewardLetters(int count) => count <= 1 ? 92f : count == 2 ? 74f : count == 3 ? 62f : 54f;

        public static float RewardWidest(int count, float side) => side * (count > 1 ? 1.05f : 1.25f);

        /// <summary>How much bigger than its square a chest's picture is: it has no count under it.</summary>
        public const float ChestOver = 1.16f;

        /// <summary>How long a reward's hop takes as the sign comes up into the light, and how long after it the next one's.</summary>
        private const float RewardFor = 0.17f, RewardStep = 0.02f;

        /// <summary>
        /// Reward <paramref name="i"/> on the sign: its picture (its scale its picture's longer side), the shade under it and its count. It is
        /// there from the first; as it comes up into the light it gives a hop, and then breathes.
        /// </summary>
        public static (NectarPose Picture, NectarPose Shade, NectarPose Count) Reward(NectarPassageScene s, in NectarSign sign, float t, int i, NectarRewardPlace place, bool chest)
        {
            float since = t - s.At.Rewards - (RewardStep * i), jump = Sin(Pi * Clamp(since / RewardFor)), hit = Wave(since - (RewardFor * 0.8f), 0.09f, 14f, 32f), breath = 1f + (0.012f * Sin(((t - s.At.SignUp) * 4.6f) + i)), own = Wave(since, 8f, 8f, 22f);
            float side = place.Side * (chest ? ChestOver : 1f), foot = place.Y + (chest ? 10f : -6f), high = place.Side / RewardSides[1];
            NectarPose shade = sign.Part(place.X + 3f, foot + (side * 0.43f), 0f, side / 74f * (1f - (0.25f * jump)), side / 330f * (1f - (0.25f * jump)), 0.42f);
            NectarPose picture = sign.Part(place.X, foot - (12f * jump * high), own, side * (1f + (0.10f * jump) + hit) * breath, side * (1f + (0.10f * jump) - hit) * breath);
            NectarPose count = sign.Part(place.X, foot + (side * 0.47f) - (6f * jump * high), own * 0.4f, 1f + (0.10f * jump), 1f + (0.10f * jump));
            return (picture, shade, count);
        }
    }
}
