using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Head Bonk's act on a round level (the owner's of 2026-11-04): the walker stops at its cube, the cube jumps into its hands
    /// and grows there (<see cref="HeldShare"/> of the walker, held over its head), it throws the cube up, the cube falls on its
    /// head, bonks and shatters, stars circling its dizzy head; then it walks home. The rules' times stay; only the act after the
    /// clear is longer (<see cref="ClearStyles.HandsLinger"/>). The other styles play their own acts at the cube. (The walker
    /// mock's "in hands" acts of the other styles and the Creatures and Heroes walkers went with the owner's word of 2026-12-19:
    /// Classic is the only walker.)
    /// </summary>
    public static partial class ClearLook
    {
        /// <summary>The held cube's side as a share of the walker's box (the owner, 2026-11-03: once it is in its hands it is big and nice to watch).</summary>
        public const float HeldShare = 0.65f;

        /// <summary>Within Bonk's act (0–1): the cube jumps into the hands, growing, until this; the toss follows.</summary>
        public const float JumpEnd = 0.2f;

        /// <summary>Within Bonk's act: the toss is over by this; the walker then hops and turns for home.</summary>
        public const float TossEnd = 0.92f;

        /// <summary>
        /// How far before its cube's center the walker stops, in cells at most (and a third of its own size): it stands at the cube
        /// instead of on it, so the cube is seen being taken.
        /// </summary>
        public const float StopCells = 0.9f;

        // Bonk on a round level: out to a little before its cube, the act there, home from there.
        private static void BonkLive(FxList list, in ClearWalk walk, Spot spot)
        {
            float walker = WalkerSize * (_pop > 0f ? _pop : 1f);
            int segments = Math.Max(1, walk.Points.Count - 1);
            float stop = Math.Min(StopCells, walker / 3f);
            float end = Math.Max(0f, 1f - (stop / segments));
            switch (spot.Leg)
            {
                case Leg.Out:
                    (spot.X, spot.Y) = Along(walk.Points, spot.U * end);
                    Walking(list, walk, spot, WalkerSize);
                    return;
                case Leg.Act:
                {
                    (float x, float y) = Along(walk.Points, end);
                    BonkAct(list, walk, x, y, walker, spot.U);
                    return;
                }

                default:
                    (spot.X, spot.Y) = Along(walk.Points, (1f - spot.U) * end);
                    Walking(list, walk, spot, WalkerSize);
                    return;
            }
        }

        // The act at the cube: the jump into the hands (over its head: a flat family picture has no hands), the toss, then a hop.
        private static void BonkAct(FxList list, in ClearWalk walk, float x, float y, float walker, float u)
        {
            float g = HeldShare * walker;
            float feet = y + (0.4f * walker);
            float hx = x;
            float hy = feet - (1.02f * walker) - (0.32f * g);
            (float tx, float ty) = walk.Target;
            if (u < JumpEnd)
            {
                // The cube hops out of its cell into the hands, growing and turning a quarter.
                float k = Smooth(u / JumpEnd);
                float crouch = u < 0.08f ? 0.08f * (float)Math.Sin(u / 0.08f * Math.PI) : 0f;
                Figure(list, walk, x, y, 1f + crouch, 1f - crouch);
                float cx = Lerp(tx, hx, k);
                float cy = Lerp(ty, hy, k) - ((float)Math.Sin(k * Math.PI) * walker * 0.55f);
                Cube(list, walk, cx, cy, Lerp(1f, g, k), 90f * k * _facing);
                list.Lifted = true;
                if (k < 0.6f)
                {
                    list.Ring(tx, ty, 0.35f + (0.5f * k), 0.08f * (1f - k), Rgba.White.WithAlpha(0.85f * (1f - (k / 0.6f))));
                }

                list.Lifted = false;
                return;
            }

            float p = Clamp01((u - JumpEnd) / (TossEnd - JumpEnd));
            if (u > TossEnd)
            {
                // Done: a little happy hop, then home.
                float h = (float)Math.Sin(Clamp01((u - TossEnd) / (1f - TossEnd)) * Math.PI) * 0.06f;
                Figure(list, walk, x, y, 1f, 1f, h * walker);
                return;
            }

            Toss(list, walk, x, y, hx, hy, g, walker, p);
        }

        // Bonk on a level without the live timeline (the Store's previews): out, the toss onto its head, home, a hop into the arch.
        private static void BonkTrip(FxList list, in ClearWalk walk, Spot spot)
        {
            float walker = WalkerSize * (_pop > 0f ? _pop : 1f);
            switch (spot.Leg)
            {
                case Leg.Out:
                case Leg.Back:
                    Walking(list, walk, spot, WalkerSize);
                    return;
                case Leg.Act:
                    BonkAct(list, walk, spot.X, spot.Y, walker, spot.U);
                    return;
                default:
                {
                    float u = spot.U;
                    float sink = 1f - (0.35f * u);
                    Body(list, spot.X, spot.Y, WalkerSize, (float)Math.Sin(u * Math.PI) * 0.16f, 0f, sink, sink, 1f - u, walk.Variant);
                    return;
                }
            }
        }

        // Toss: it throws the cube up, the cube spins, falls on its head, bonks and shatters; stars circle its head.
        private static void Toss(FxList list, in ClearWalk walk, float x, float y, float hx, float hy, float g, float walker, float p)
        {
            float feet = y + (0.4f * walker);
            float headY = feet - (0.98f * walker) - (g * 0.35f);
            if (p < 0.1f)
            {
                float dip = 0.08f * walker * Smooth(p / 0.1f);
                Figure(list, walk, x, y, 1.04f, 0.94f);
                Cube(list, walk, hx, hy + dip, g, 0f);
                return;
            }

            const float Bonk = 0.6f;
            if (p < Bonk)
            {
                float t = (p - 0.1f) / (Bonk - 0.1f);
                float cy = Lerp(hy, headY, t) - (walker * 1.5f * 4f * t * (1f - t));
                Figure(list, walk, x, y, 1f, 1f + (0.04f * (1f - t)));
                Cube(list, walk, hx, cy, g, 540f * t * _facing);
                return;
            }

            float k = (p - Bonk) / (1f - Bonk);
            float squash = (float)Math.Sin(Clamp01(k / 0.35f) * Math.PI) * 0.18f;
            Figure(list, walk, x, y, 1f + (squash * 0.7f), 1f - squash);
            list.Lifted = true;
            for (int i = 0; i < 6; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                float spread = 0.3f + (0.25f * (i / 2));
                float px = x + (side * walker * spread * Ease(k));
                float py = headY - (walker * (0.35f + (0.1f * (i % 3))) * k) + (walker * 2.2f * k * k);
                float s = g * 0.42f * (1f - (0.3f * k));
                list.PushAlpha(1f - Smooth((k - 0.55f) / 0.45f));
                list.PushTurn(k * 420f * side, px, py);
                list.Tile(Box.FromCenter(px, py, s, s), walk.Variant);
                list.Pop();
                list.Pop();
            }

            // The stars circling its dizzy head.
            for (int i = 0; i < 3; i++)
            {
                double a = (k * Math.PI * 3.0) + (i * Math.PI * 2.0 / 3.0);
                float sx = x + ((float)Math.Cos(a) * walker * 0.38f);
                float sy = headY + (g * 0.2f) + ((float)Math.Sin(a) * walker * 0.1f);
                float size = walker * 0.26f;
                list.PushAlpha(1f - Smooth((k - 0.7f) / 0.3f));
                list.Shape("fx.sparkle", Box.FromCenter(sx, sy, size, size), DesignTokens.Colors.FxFireflyGlow);
                list.Pop();
            }

            list.Lifted = false;
        }

        // ---- Pieces ----

        // The walker at (x, y) (its shadow, then its figure), squashed and leaning about its feet.
        private static void Figure(FxList list, in ClearWalk walk, float x, float y, float sx = 1f, float sy = 1f, float hop = 0f, float lean = 0f)
        {
            Body(list, x, y, WalkerSize, hop, lean, sx, sy, 1f, walk.Variant);
        }

        // The held cube (the board's own cube picture in the hosts: FxItem.Lifted), drawn after every walker.
        private static void Cube(FxList list, in ClearWalk walk, float cx, float cy, float side, float turn, float sx = 1f, float sy = 1f, float alpha = 1f)
        {
            list.Lifted = true;
            list.PushAlpha(alpha);
            list.PushTurn(turn, cx, cy);
            list.PushSquash(sx, sy, cx, cy);
            list.Tile(Box.FromCenter(cx, cy, side, side), walk.Variant);
            list.Pop();
            list.Pop();
            list.Pop();
            list.Lifted = false;
        }

    }
}
