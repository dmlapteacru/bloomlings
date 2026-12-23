using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The quick opening of a chest won in the middle of a game (the owner's word of 2026-12-23, the same chests in the other mini-games
    /// too), without a tap: a crouch, the lid flies open with a little light, a few pieces hop out, and the rewards come up over it and
    /// settle, about a second in all. The chest stands in any box of a page, shut there before it as on a progress bar
    /// (<see cref="AtRest"/>). Everything is a function of the seconds since it began.
    /// </summary>
    public static partial class ChestOpening
    {
        /// <summary>When the lid flies open, when the first reward sets out, and how much faster than at a game's end the rewards come.</summary>
        public const float QuickOpenAt = 0.12f, QuickRewardAt = 0.16f, QuickPace = 1.05f;

        /// <summary>When the first reward's count pops.</summary>
        public const float QuickCountAt = QuickRewardAt + ((CountAt - RewardAt) / QuickPace);

        /// <summary>The pieces that hop out.</summary>
        public const int QuickPieceCount = 6;

        /// <summary>How long it takes until the last of <paramref name="rewards"/> rewards is up and counted; after it the open chest stays with a soft glow.</summary>
        public static float QuickSeconds(int rewards) => Math.Max(0.8f, QuickRewardAt + ((CountAt - RewardAt + CountSeconds + Later(rewards)) / QuickPace));

        /// <summary>
        /// A stage's chest from its place on the progress bar (the owner's choice "the chest from the bar", small): how long it flies to where it
        /// opens, and how long it goes away again at the end of its stay.
        /// </summary>
        public const float FetchSeconds = 0.50f, LeaveSeconds = 0.26f;

        /// <summary>When the opened chest of <paramref name="rewards"/> rewards is back on the bar with its check, after it left it.</summary>
        public static float FetchedBackAt(int rewards) => FetchSeconds + QuickSeconds(rewards) + 0.05f;

        /// <summary>
        /// The box of a stage's chest <paramref name="t"/> seconds after it left its place on the bar (<paramref name="bar"/>) for the place it opens in
        /// (<paramref name="to"/>), growing on its way along a small arc.
        /// </summary>
        public static Box Fetched(Box bar, Box to, float t)
        {
            double w = Clamp(t / FetchSeconds), k = Smooth(w), side = Mix(bar.Width, to.Width, k), swing = Bump(w) * 0.16 * (to.CenterY - bar.CenterY);
            return Box.FromCenter((float)(Mix(bar.CenterX, to.CenterX, k) + ((bar.CenterX < to.CenterX ? -1.0 : 1.0) * swing)), (float)Mix(bar.CenterY, to.CenterY, k), (float)side, (float)side);
        }

        /// <summary>The opened chest and its rewards going away, by its foot, <paramref name="left"/> seconds before they are gone: their scale.</summary>
        public static float Leaving(float left) => left >= LeaveSeconds ? 1f : (float)(1.0 - In(1.0 - Clamp(left / LeaveSeconds)));

        /// <summary>The opened chest coming back up in its place on the bar and its check, <paramref name="since"/> seconds after (<see cref="FetchedBackAt"/>): their scales.</summary>
        public static (float Chest, float Check) FetchedBack(float since) =>
            since <= 0f ? (0f, 0f) : ((float)Mix(0.3, 1.0, Back(since / 0.24, 2.4)), since > 0.12f ? (float)Back((since - 0.12) / 0.22, 2.6) : 0f);

        /// <summary>The show round a chest that stands in <paramref name="box"/>: its unit from the chest's width, the rewards just over the open lid.</summary>
        public static ChestOpeningLayout QuickLayout(Box box)
        {
            float v = BarShare * box.Width / ChestWidth, ground = box.Bottom - (BarFootShare * box.Height);
            return new ChestOpeningLayout(box, box, v, v, box.CenterX, box.Top, ground - (686f * v), ground, ground);
        }

        /// <summary>The time of the lid's own functions (<see cref="LidTurn"/>, <see cref="Light"/>, <see cref="Coins"/>) for <paramref name="t"/>, and of the rewards'.</summary>
        public static float QuickTau(float t) => t <= 0f ? 0f : t - QuickOpenAt + OpenAt;

        public static float QuickRewardTau(float t) => RewardAt + ((t - QuickRewardAt) * QuickPace);

        /// <summary>How far the crouch has come (0–1): the light and the lid ajar come with it, as the show starts in its middle.</summary>
        public static float QuickCrouch(float t) => (float)Smooth(t / (QuickOpenAt * 0.8));

        /// <summary>The chest: a crouch and the spring up with its lid.</summary>
        public static ChestPose QuickChest(in ChestOpeningLayout l, ChestRig rig, float t)
        {
            (double sprung, double high) = Sprung(t - QuickOpenAt);
            return Squashed(l.X, l.Ground - (high * l.V), l.Scale(rig), t < QuickOpenAt ? 1.0 - (0.20 * Out(t / (QuickOpenAt * 0.85))) : 1.0 + sprung, 0.0);
        }

        /// <summary>The light behind it: a warm glow and short rays that flare as the lid opens and stay faint.</summary>
        public static void AddQuickLight(ChestMesh mesh, in ChestOpeningLayout l, float t)
        {
            double o = t - QuickOpenAt, v = l.V, flare = o > 0.0 ? Keys(o, BigKeys) : 0.4 * Smooth(t / QuickOpenAt), on = Smooth(t / QuickOpenAt);
            if (on > 0.0)
            {
                mesh.Add(ChestOpeningSheet.Glow, new ChestPose(l.X, l.Ground - (230.0 * v), (2.6 + (1.0 * flare)) * v, (2.3 + (0.9 * flare)) * v, 0.0, on * (0.45 + (0.35 * flare))));
                AddRays(mesh, l.X, l.Ground - (120.0 * v), (1.2 + (0.8 * flare)) * v, on * (0.35 + (0.5 * flare)), t * 0.9, 1.0);
            }
        }

        /// <summary>How long a quick piece flies, and from when it shrinks away.</summary>
        private const double QuickFlight = 0.56, QuickGone = 0.44, QuickGravity = 7000.0;

        private static readonly Thrown[] QuickPieces = MakeQuickPieces();

        private static Thrown[] MakeQuickPieces()
        {
            var pieces = new Thrown[QuickPieceCount];
            var dice = new Dice(77u);
            for (int i = 0; i < pieces.Length; i++)
            {
                int side = i % 2 == 1 ? 1 : -1;
                double at = 0.02 + (0.018 * i) + dice.Next(0, 0.01), from = side * dice.Next(40, 130), vx = side * (330.0 + (130.0 * (i / 2)) + dice.Next(0, 80)), vy = -dice.Next(1650, 2050), size = dice.Next(0.86, 1.02), spin = side * dice.Next(420, 820), turn = dice.Next(0, 360);
                pieces[i] = new Thrown(at, from, vx, vy, size, spin, turn, QuickFlight, i % 3 == 1 ? i / 3 : -1);
            }

            return pieces;
        }

        /// <summary>
        /// Piece <paramref name="i"/> of the quick opening, or none now: up from behind the front wall (<paramref name="inside"/>: only while it
        /// is there, as <see cref="Piece"/>), over the rim and down beside the chest, gone before it lands.
        /// </summary>
        public static bool QuickPiece(int i, in ChestOpeningLayout l, float t, bool inside, out ChestPiece piece)
        {
            piece = default;
            Thrown p = QuickPieces[i];
            double s = t - QuickOpenAt - p.At, y = Mouth + (p.Vy * s) + (QuickGravity * s * s / 2.0);
            if (s <= 0.0 || s >= QuickFlight || inside == (y < -262.0 || s > 0.16))
            {
                return false;
            }

            piece = Turning(p.Thing, l.X + ((p.X + (p.Vx * s)) * l.V), l.Ground + (y * l.V), p.Size * l.V * (1.0 - Smooth((s - QuickGone) / (QuickFlight - QuickGone))), p.Turn + (p.Spin * s));
            return true;
        }
    }
}
