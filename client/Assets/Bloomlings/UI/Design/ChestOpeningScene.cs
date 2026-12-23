using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>What a piece of the treasure is.</summary>
    public enum ChestPieceKind
    {
        /// <summary>The game's coin: in the air a cell of its half turn, on the ground lying.</summary>
        Coin,
        CoinLying,

        /// <summary>One of the game's own little things (<see cref="ChestPlan.Things"/>).</summary>
        Thing,
    }

    /// <summary>A piece of the treasure at a moment: what it is, which cell of its kind, its pose (its scale for its picture's pixels, a thing's for its own size) and its shade on the ground once it lies.</summary>
    public readonly struct ChestPiece
    {
        public ChestPiece(ChestPieceKind kind, int cell, ChestPose pose, ChestPose shade)
        {
            Kind = kind;
            Cell = cell;
            Pose = pose;
            Shade = shade;
        }

        public ChestPieceKind Kind { get; }

        public int Cell { get; }

        public ChestPose Pose { get; }

        public ChestPose Shade { get; }
    }

    /// <summary>What lies round and flies out of the chest (<see cref="ChestOpening"/>): the light, the ground, the treasure, the rewards.</summary>
    public static partial class ChestOpening
    {
        /// <summary>A glint of <paramref name="size"/> <paramref name="since"/> the seconds it started, turning as it swells and goes.</summary>
        private static ChestPose Glint(double since, double life, double x, double y, double size)
        {
            double w = since / life;
            if (w <= 0.0 || w >= 1.0)
            {
                return default;
            }

            double z = size * Math.Pow(Math.Sin(Math.PI * w), 1.2);
            return new ChestPose(x, y, z, z, 50.0 * (w - 0.5));
        }

        /// <summary>A point of the chest's picture (rig units) on the page.</summary>
        public static (float X, float Y) On(in ChestPose chest, ChestRig rig, float x, float y)
        {
            double turn = chest.Turn * Math.PI / 180.0, c = Math.Cos(turn), s = Math.Sin(turn), px = (x - rig.FootX) * chest.ScaleX, py = (y - rig.FootY) * chest.ScaleY;
            return ((float)(chest.X + (px * c) - (py * s)), (float)(chest.Y + (px * s) + (py * c)));
        }

        // ---- The light ----------------------------------------------------------------------------------------------------

        /// <summary>The rays behind the chest: each its turn from upright (degrees), its width and its length.</summary>
        private static readonly (double Turn, double Wide, double Long)[] Rays =
        {
            (-78.0, 1.0, 1.0), (-58.5, 0.66, 0.88), (-39.0, 0.86, 0.72), (-19.5, 1.0, 1.0), (0.0, 0.66, 0.88), (19.5, 0.86, 0.72), (39.0, 1.0, 1.0), (58.5, 0.66, 0.88), (78.0, 0.86, 0.72),
        };

        private static readonly double[] BigKeys = { 0, 0.45, 0.14, 1, 0.7, 0.72 }, BeamKeys = { 0.02, 0, 0.10, 1, 0.40, 0.75, 1.1, 0.34 }, MouthKeys = { 0, 0.3, 0.05, 1, 0.16, 0.85, 0.36, 0 },
            FlashKeys = { 0.095, 0, 0.165, 1, 0.27, 0 }, EarthKeys = { 0, 0.25, 0.07, 1.14, 0.16, 0.96, 0.24, 1 };

        private static void AddRays(ChestMesh mesh, double x, double y, double size, double alpha, double sway, double wide)
        {
            for (int i = 0; i < Rays.Length; i++)
            {
                mesh.Add(ChestOpeningSheet.Ray, new ChestPose(x, y, size * Rays[i].Wide * 0.58 * wide, size * Rays[i].Long * (1.0 + (0.05 * Math.Sin((sway * 1.7) + (i * 2.1)))),
                    (Rays[i].Turn * 0.97) + (2.6 * Math.Sin(sway + (i * 1.3))), alpha * (0.80 + (0.20 * Math.Sin((sway * 1.3) + (i * 2.7))))), 0.5f, 1f);
            }
        }

        /// <summary>
        /// Behind the chest: the warm glow and the rays over the ground, faint while it waits, rising with the crouch and full once it is
        /// open, the ring that runs out as the lid flies up, and the glow of the chest swelling on the bar.
        /// </summary>
        public static void AddLight(ChestMesh mesh, in ChestOpeningLayout l, in ChestPose chest, float t, float tau)
        {
            double a = t - LandAt, o = tau - OpenAt, v = l.V, on = Smooth((a - 0.10) / 0.5);
            if (on > 0.0)
            {
                double kick = tau > 0f && o < 0.0 ? 0.45 * Smooth((tau - 0.06) / 0.22) : 0.0, big = o > 0.0 ? Keys(o, BigKeys) : 0.0;
                mesh.Add(ChestOpeningSheet.Glow, new ChestPose(l.X, l.Ground - (190.0 * v), (3.1 + (0.5 * kick) + (1.5 * big)) * v, (2.5 + (0.4 * kick) + (1.3 * big)) * v, 0.0, on * (0.62 + (0.3 * Math.Max(kick, big)))));
                if (o > 0.02 && o < 0.26)
                {
                    double z = Mix(2.4, 4.6, Out((o - 0.02) / 0.24)) * v;
                    mesh.Add(ChestOpeningSheet.Ring, new ChestPose(l.X, l.Ground - (320.0 * v), z, z, 0.0, 0.85 * (1.0 - Smooth((o - 0.02) / 0.23))));
                }

                AddRays(mesh, l.X, l.Ground - (120.0 * v), (2.05 + (0.25 * kick) + (0.72 * big)) * v * Mix(0.6, 1.0, Out((a - 0.10) / 0.5)), on * Math.Min(1.0, 0.55 + (0.35 * kick) + (0.45 * big)), t * 0.9, 1.0);
            }

            if (t > SwellAt && t < JumpAt + 0.2f)
            {
                double z = 1.45 * l.U * Back((t - SwellAt) / 0.25, 1.7);
                mesh.Add(ChestOpeningSheet.Glow, new ChestPose(chest.X, chest.Y - (70.0 * l.U), z, z, 0.0, 0.95 * (1.0 - Smooth((t - JumpAt) / 0.2))));
            }
        }

        /// <summary>The light leaking round the lid of the shut chest, from behind it.</summary>
        public static void AddLeak(ChestMesh mesh, in ChestOpeningLayout l, ChestRig rig, in ChestPose chest, float t, float tau)
        {
            float light = Light(tau);
            if (tau > 0f && tau < OpenAt + 0.12f && light > 0f)
            {
                (float x, float y) = On(chest, rig, rig.FootX, rig.Seam);
                AddRays(mesh, x, y, (0.95 + (0.35 * light)) * l.V, 0.85 * light * (1.0 - Smooth((tau - OpenAt) / 0.12)), t * 3.0, 0.62);
            }
        }

        /// <summary>
        /// The light in the box, in the rig's own units from the chest's foot (drawn under the chest's pose): behind the coins, over them
        /// (<paramref name="over"/>).
        /// </summary>
        public static void AddBoxLight(ChestMesh mesh, ChestRig rig, float turn, float light, bool over)
        {
            double up = Clamp((turn - rig.Tilt) / 60.0), deep = rig.Rim - 23.0;
            mesh.Add(over ? ChestOpeningSheet.Flash : ChestOpeningSheet.Glow, over ? new ChestPose(0.0, deep - rig.FootY, 1.75, 0.30, 0.0, 0.62 * light)
                : new ChestPose(0.0, Mix(deep, rig.Hinge - 16.0, up) - rig.FootY, 2.0, Mix(0.42, 1.0, up), 0.0, light));
        }

        /// <summary>The light through the crack of a lid ajar, over the front (under a clasped lid), in the rig's own units from the chest's foot.</summary>
        public static void AddCrack(ChestMesh mesh, ChestRig rig, float turn, float light)
        {
            double gap = rig.Seam - LidRows(rig, turn).Lip, crack = turn > 0.05f ? Clamp(light * 1.2) * (1.0 - Smooth((turn - 20.0) / 30.0)) : 0.0;
            mesh.Add(ChestOpeningSheet.Flash, new ChestPose(0.0, rig.Seam - Math.Max(1.0, gap / 2.0) - rig.FootY, 2.05, 0.10 + (0.010 * Math.Max(0.0, Math.Min(gap, rig.Seam - rig.Hinge))), 0.0, crack * 0.9));
        }

        /// <summary>The light standing out of the open box: a beam and the burst that lights the lid's inside.</summary>
        public static void AddBeam(ChestMesh mesh, in ChestOpeningLayout l, ChestRig rig, in ChestPose chest, float tau)
        {
            double o = tau - OpenAt, v = l.V;
            if (o <= 0.0)
            {
                return;
            }

            (float x, float y) = On(chest, rig, rig.FootX, rig.Rim - 19f);
            mesh.Add(ChestOpeningSheet.Ray, new ChestPose(x, y, 3.3 * v, Mix(0.5, 1.9, Out((o - 0.02) / 0.16)) * v, 0.0, 0.70 * Keys(o, BeamKeys)), 0.5f, 1f);
            mesh.Add(ChestOpeningSheet.Flash, new ChestPose(x, y - (26.0 * v), Mix(1.7, 2.5, Out(o / 0.16)) * v, Mix(0.7, 1.9, Out(o / 0.16)) * v, 0.0, 0.9 * Keys(o, MouthKeys)));
        }

        /// <summary>The short flash over the lid's lip while its picture changes (<see cref="SwapAt"/>).</summary>
        public static void AddFlash(ChestMesh mesh, in ChestOpeningLayout l, ChestRig rig, in ChestPose chest, float turn, float tau)
        {
            double o = tau - OpenAt;
            if (o > FlashKeys[0] && o < FlashKeys[4])
            {
                (float x, float y) = On(chest, rig, rig.FootX, LidRows(rig, turn).Lip - 6f);
                mesh.Add(ChestOpeningSheet.Flash, new ChestPose(x, y, 3.0 * l.V, 1.05 * l.V, 0.0, 0.92 * Keys(o, FlashKeys)));
            }
        }

        /// <summary>The ring that answers the tap.</summary>
        public static void AddTapRing(ChestMesh mesh, in ChestOpeningLayout l, float tau)
        {
            if (tau > 0f && tau < 0.34f)
            {
                double z = Mix(0.6, 4.2, Out(tau / 0.34)) * l.V;
                mesh.Add(ChestOpeningSheet.Ring, new ChestPose(l.X, l.Ground - (190.0 * l.V), z, z, 0.0, 0.9 * (1.0 - Smooth(tau / 0.34))));
            }
        }

        // ---- The ground ---------------------------------------------------------------------------------------------------

        /// <summary>
        /// Under the chest as it lands: the puffs that roll out behind it and, where the game has it (<paramref name="earth"/>), the patch of
        /// turned earth it stands in, one picture that comes up as it strikes.
        /// </summary>
        public static void AddGround(ChestMesh mesh, in ChestOpeningLayout l, float t, float tau, bool earth)
        {
            double a = t - LandAt;
            if (a <= 0.0)
            {
                return;
            }

            AddPuffs(mesh, l, a, false);
            if (earth)
            {
                (float sx, float sy) = Shake(t, tau);
                mesh.Add(ChestOpeningSheet.Soil, new ChestPose(l.X + (sx * 0.4 * l.V), l.Ground + (sy * 0.4 * l.V), Mix(0.80, 1.0, Out(a / 0.12)) * l.V, Keys(a, EarthKeys) * l.V, 0.0, a / 0.03),
                    0.5f, ChestOpeningSheet.SoilFoot / ChestOpeningSheet.Soil.Height);
            }
        }

        /// <summary>The lily pads on a pond's water (<see cref="ChestPlan.Pad"/>): a big one under the chest, two small ones under the treasure at its sides.</summary>
        public const int Pads = 3;

        /// <summary>
        /// Lily pad <paramref name="i"/>, seen from above and aslant as the chest is: it opens on the water while the chest comes down, growing to its
        /// size and never back, dips a little as the chest lands and rocks to rest. A pose for the pad's picture <see cref="PadWidth"/> wide.
        /// </summary>
        public static ChestPose Pad(int i, in ChestOpeningLayout l, float t)
        {
            (double x, double y, double size, double late) = PadPlaces[i];
            double w = t - PadAt - late, a = t - LandAt - late;
            if (w <= 0.0)
            {
                return default;
            }

            double open = Out(w / 0.36) * size, dip = a > 0.0 ? (i == 0 ? 14.0 : 8.0) * Math.Exp(-4.5 * a) * Math.Sin(11.0 * a) : 0.0;
            return new ChestPose(l.X + (x * l.V), l.Ground + ((y + dip) * l.V), (i == 2 ? -open : open) * l.V, open * PadFlat * l.V);
        }

        /// <summary>The big pad's width (show units), and how flat the pads lie.</summary>
        public const float PadWidth = 720f;

        private const float PadAt = JumpAt - 0.06f, PadFlat = 0.40f;

        private static readonly (double X, double Y, double Size, double Late)[] PadPlaces = { (0, 6, 1.0, 0.0), (-376, 140, 0.46, 0.10), (376, 138, 0.46, 0.14) };

        /// <summary>
        /// The chest's shade where it lands on no turned earth: long and low as the chest and of no colour of its own, so it never looks like an
        /// opening in the ground; on a lily pad (<paramref name="pad"/>) only as the chest is close, so no dark spot lies where the pad's veins meet.
        /// A pose for a soft shadow <see cref="FlatShadeWidth"/> wide and <see cref="FlatShadeHeight"/> high.
        /// </summary>
        public static ChestPose FlatShade(in ChestOpeningLayout l, float t, bool pad)
        {
            double lead = pad ? 0.12 : 0.34, near = Smooth((t - (LandAt - lead)) / lead);
            return near <= 0.0 ? default : new ChestPose(l.X, l.Ground + (2.0 * l.V), Mix(pad ? 0.9 : 0.6, 1.0, near) * l.V, l.V, 0.0, 0.8 * near);
        }

        public const float FlatShadeWidth = 600f, FlatShadeHeight = 74f;

        /// <summary>The rings on the water round the pad as the chest lands on it.</summary>
        public static void AddRings(ChestMesh mesh, in ChestOpeningLayout l, float t)
        {
            for (int i = 0; i < 2; i++)
            {
                double w = (t - LandAt - (0.16 * i)) / 0.9;
                if (w > 0.0 && w < 1.0)
                {
                    double wide = PadWidth * Mix(0.82, 1.45, Out(w)) / ChestOpeningSheet.Ring.Width * l.V;
                    mesh.Add(ChestOpeningSheet.Ring, new ChestPose(l.X, l.Ground + (6.0 * l.V), wide, wide * PadFlat, 0.0, 0.36 * (1.0 - Smooth(w)) * Smooth(w / 0.12)));
                }
            }
        }

        /// <summary>The puffs before the chest.</summary>
        public static void AddDust(ChestMesh mesh, in ChestOpeningLayout l, float t) => AddPuffs(mesh, l, t - LandAt, true);

        private readonly struct Puff
        {
            public Puff(double x, double y, double up, double size, double life, double late, int side, int cell)
            {
                X = x;
                Y = y;
                Up = up;
                Size = size;
                Life = life;
                Late = late;
                Side = side;
                Cell = cell;
            }

            public readonly double X, Y, Up, Size, Life, Late;
            public readonly int Side, Cell;
        }

        private static readonly Puff[] Puffs = MakePuffs();

        private static Puff[] MakePuffs()
        {
            var dice = new Dice(11u);
            var puffs = new Puff[12];
            for (int i = 0; i < puffs.Length; i++)
            {
                int side = i % 2 == 1 ? 1 : -1;
                double far = (i / 2) / 5.0, y = dice.Next(-2, 40), up = dice.Next(14, 78) * (1.2 - far), size = dice.Next(0.80, 1.30) * (1.1 - (0.35 * far)), life = dice.Next(0.30, 0.46), late = dice.Next(0, 0.04);
                puffs[i] = new Puff(side * Mix(212, 380, far), y, up, size, life, late, side, i / 2 % 2);
            }

            return puffs;
        }

        private static void AddPuffs(ChestMesh mesh, in ChestOpeningLayout l, double a, bool front)
        {
            foreach (Puff puff in Puffs)
            {
                double w = (a - puff.Late) / puff.Life;
                if (w <= 0.0 || w >= 1.0 || puff.Y > 16.0 != front)
                {
                    continue;
                }

                double e = Out(w), z = puff.Size * Mix(0.35, 1.12, Out(w / 0.5)) * (1.0 - (0.45 * In((w - 0.35) / 0.65))) * l.V;
                mesh.Add(ChestOpeningSheet.Puffs[puff.Cell], new ChestPose(l.X + (puff.X * (0.78 + (0.44 * e)) * l.V), l.Ground + ((puff.Y - (puff.Up * e) - (14.0 * puff.Size)) * l.V), z * puff.Side, z * 0.88, puff.Side * 26.0 * w, 0.92 * (1.0 - Smooth((w - 0.35) / 0.65))));
            }
        }

        private readonly struct Thrown
        {
            public Thrown(double at, double x, double vx, double vy, double size, double spin, double turn, double land, int thing)
            {
                At = at;
                X = x;
                Vx = vx;
                Vy = vy;
                Size = size;
                Spin = spin;
                Turn = turn;
                Land = land;
                Thing = thing;
            }

            public readonly double At, X, Vx, Vy, Size, Spin, Turn, Land;
            public readonly int Thing;
        }

        /// <summary>
        /// The chest's shade on the garden's turned earth (the digging sheet's soft shade): under it as it comes down, and where it stands.
        /// </summary>
        public static ChestPose Shade(in ChestOpeningLayout l, float t)
        {
            double a = t - LandAt, v = l.V;
            if (a > 0.0)
            {
                double still = Smooth(a / 0.06);
                return new ChestPose(l.X, l.Ground - (Mix(6.0, 8.0, still) * v), Mix(6.2, 6.3, still) * v, Mix(1.35, 1.05, still) * v, 0.0, Mix(0.9, 0.85, still));
            }

            double w = Smooth((t - JumpAt - 0.2) / (FlightSeconds - 0.2));
            return w <= 0.0 ? default : new ChestPose(l.X + (60.0 * v * (1.0 - w)), l.Ground - (6.0 * v), Mix(2.4, 6.2, w) * v, Mix(0.6, 1.35, w) * v, 0.0, 0.9 * w);
        }

        // ---- The glints ---------------------------------------------------------------------------------------------------

        private static readonly (double X, double Y, double Size)[] TrailAt = MakeTrail();

        private static (double X, double Y, double Size)[] MakeTrail()
        {
            var trail = new (double X, double Y, double Size)[7];
            for (int i = 0; i < trail.Length; i++)
            {
                var dice = new Dice((uint)(30 + i));
                trail[i] = (dice.Next(-60, 60), dice.Next(-40, 40), dice.Next(0.7, 1.3));
            }

            return trail;
        }

        /// <summary>The glints there are at most at a time (<see cref="Glint(int, in ChestOpeningLayout, ChestRig, in ChestPose, float, float)"/>).</summary>
        public const int Glints = 7;

        /// <summary>
        /// Glint <paramref name="i"/> (the digging sheet's star): left in the air by the leaping chest, then now and then on the bands of the
        /// chest that waits, and on the coins of the open one.
        /// </summary>
        public static ChestPose Glint(int i, in ChestOpeningLayout l, ChestRig rig, in ChestPose chest, float t, float tau)
        {
            if (t < JumpAt + 0.75f)
            {
                float at = JumpAt + 0.03f + (0.05f * i);
                if (t <= at)
                {
                    return default;
                }

                ChestPose then = Chest(l, rig, at, Waiting);
                return Glint(t - at, 0.38, then.X + (TrailAt[i].X * l.U), then.Y - ((then.ScaleX + (0.72 * then.ScaleY)) / 1.72 * 110.0) + (TrailAt[i].Y * l.U), TrailAt[i].Size * l.U);
            }

            if (tau < 0f)
            {
                double q = t - ReadyAt - 0.2;
                if (i > 0 || q < 0.0)
                {
                    return default;
                }

                (float x, float y) = On(chest, rig, rig.FootX + ((int)(q / 1.9) % 2 == 0 ? -92f : 108f), rig.TopShut + 23f);
                return Glint(q % 1.9, 0.5, x, y, l.V);
            }

            double o = tau - OpenAt - 1.2 - (0.8 * i);
            if (i > 2 || o <= 0.0)
            {
                return default;
            }

            (float gx, float gy) = On(chest, rig, rig.FootX + (i == 0 ? -34f : i == 1 ? 74f : -92f), rig.Rim - (i == 0 ? 73f : i == 1 ? 41f : 29f));
            return Glint(o % 2.4, 0.55, gx, gy, 0.9 * l.V);
        }

        // ---- The treasure -------------------------------------------------------------------------------------------------

        /// <summary>The pieces: those that stay on the ground and those that fly off past the page's sides.</summary>
        private const int Lying = 8, Flying = 6;

        public const int PieceCount = Lying + Flying;

        /// <summary>Where the staying ones lie (show units from the chest's foot), their size, which of the game's things (−1 a coin), and how long they fly.</summary>
        private static readonly (double X, double Y, double Size, int Thing, double Seconds)[] Rest =
        {
            (-392, 88, 0.94, -1, 0.62), (386, 86, 0.92, -1, 0.66), (-298, 114, 0.98, 0, 0.74), (302, 118, 1.0, 1, 0.70), (-440, 150, 0.88, 2, 0.80), (440, 146, 0.90, 3, 0.78),
            (-352, 168, 1.0, -1, 0.68), (346, 172, 0.98, -1, 0.72),
        };

        private static readonly int[] FlyingThings = { -1, 4, -1, 5, 6, -1 };

        private const double Gravity = 6800.0, Mouth = -150.0, SettleSeconds = 0.18;

        private static readonly Thrown[] Pieces = MakePieces();

        private static Thrown[] MakePieces()
        {
            var pieces = new Thrown[PieceCount];
            var dice = new Dice(23u);
            for (int i = 0; i < Lying; i++)
            {
                (double x, double y, double size, int thing, double seconds) = Rest[i];
                int side = x > 0 ? 1 : -1;
                double from = side * dice.Next(60, 150), at = 0.05 + (0.016 * i) + dice.Next(0, 0.02), spin = side * dice.Next(420, 820), turn = dice.Next(0, 360);
                pieces[i] = new Thrown(at, from, (x - from) / seconds, (y - Mouth - (Gravity * seconds * seconds / 2.0)) / seconds, size, spin, turn, seconds, thing);
            }

            for (int i = 0; i < Flying; i++)
            {
                int side = i % 2 == 1 ? 1 : -1;
                double at = 0.05 + (0.032 * i) + dice.Next(0, 0.02), from = side * dice.Next(20, 120), vx = side * dice.Next(900, 1500), vy = -dice.Next(1500, 2350), size = dice.Next(0.74, 0.98), spin = side * dice.Next(500, 1000), turn = dice.Next(0, 360);
                pieces[Lying + i] = new Thrown(at, from, vx, vy, size, spin, turn, -1.0, FlyingThings[i]);
            }

            return pieces;
        }

        /// <summary>When the last piece lies still, after the tap.</summary>
        public static float LastDown
        {
            get
            {
                double last = 0.0;
                for (int i = 0; i < Lying; i++)
                {
                    last = Math.Max(last, Pieces[i].At + Pieces[i].Land);
                }

                return (float)(OpenAt + last + SettleSeconds);
            }
        }

        /// <summary>When the <paramref name="n"/>-th coin (from 0) comes down on the ground, after the tap.</summary>
        public static float CoinDown(int n)
        {
            var down = new System.Collections.Generic.List<double>();
            for (int i = 0; i < Lying; i++)
            {
                if (Pieces[i].Thing < 0)
                {
                    down.Add(OpenAt + Pieces[i].At + Pieces[i].Land);
                }
            }

            down.Sort();
            return (float)down[n];
        }

        /// <summary>
        /// Piece <paramref name="i"/> of the treasure, or none now: it rises from behind the chest's front wall
        /// (<paramref name="inside"/>: only while it does, drawn there; else only once it is out), the staying ones hop once where
        /// they fall and lie, the others leave past the page's sides.
        /// </summary>
        public static bool Piece(int i, in ChestOpeningLayout l, float tau, bool inside, out ChestPiece piece)
        {
            piece = default;
            Thrown p = Pieces[i];
            double s = tau - OpenAt - p.At, v = l.V, y = Mouth + (p.Vy * s) + (Gravity * s * s / 2.0);
            if (s <= 0.0 || inside == (y < -262.0 || s > 0.16))
            {
                return false;
            }

            bool stays = p.Land > 0.0;
            if (!stays || s < p.Land)
            {
                double x = l.X + ((p.X + (p.Vx * s)) * v), z = p.Size * (stays ? 1.0 : 0.9 + (0.35 * s));
                if (!stays && (s >= 1.4 || Math.Abs(x - l.X) >= (l.Screen.Width / 2f) + (90.0 * v)))
                {
                    return false;
                }

                piece = Turning(p.Thing, x, l.Ground + (y * v), z * v, p.Turn + (p.Spin * s));
                return true;
            }

            double q = Clamp((s - p.Land) / SettleSeconds), hop = 136.0 * p.Size * v * q * (1.0 - q), gx = l.X + ((p.X + (p.Vx * p.Land)) * v), gy = l.Ground + ((Mouth + (p.Vy * p.Land) + (Gravity * p.Land * p.Land / 2.0)) * v), size = p.Size * v, spun = p.Turn + (p.Spin * p.Land);
            var shade = new ChestPose(gx, gy + ((p.Thing >= 0 ? 30.0 : 22.0) * size), 1.35 * size, 0.42 * size, 0.0, 0.8 * Clamp(q * 2.0));
            double tilt = (Rem((spun * 0.35) + 45.0, 90.0) - 45.0) * (1.0 - Smooth(q));
            piece = p.Thing < 0 ? new ChestPiece(ChestPieceKind.CoinLying, 0, new ChestPose(gx, gy - hop, 0.98 * size, 0.98 * size * Mix(1.5, 1.0, Smooth(q / 0.5))), shade)
                : new ChestPiece(ChestPieceKind.Thing, p.Thing, new ChestPose(gx, gy - hop, size, size, tilt + (9.0 * Math.Sin(spun) * Smooth(q))), shade);
            return true;
        }

        /// <summary>A coin or a thing in the air, <paramref name="spun"/> degrees round: the coin the nearest phase of its half turn, its width put right.</summary>
        private static ChestPiece Turning(int thing, double x, double y, double size, double spun)
        {
            if (thing >= 0)
            {
                return new ChestPiece(ChestPieceKind.Thing, thing, new ChestPose(x, y, size, size, spun * 0.35), default);
            }

            int phases = ChestOpeningSheet.Spin.Length;
            double h = Rem(spun, 180.0) / 180.0 * phases, here = Math.PI * h / phases;
            int i = Math.Min(phases - 1, (int)h);
            double drawn = Math.Cos(Math.PI * (i + 0.5) / phases), wide = Math.Abs(drawn) > 0.35 ? Math.Min(1.2, Math.Max(0.8, Math.Abs(Math.Cos(here) / drawn))) : 1.0;
            return new ChestPiece(ChestPieceKind.Coin, i, new ChestPose(x, y, size * 0.92 * wide, size * 0.92, 16.0 * Math.Sin(spun * 0.31 * Math.PI / 180.0)), default);
        }

        private static double Rem(double a, double b) => a - (b * Math.Floor(a / b));

        // ---- The rewards --------------------------------------------------------------------------------------------------

        /// <summary>The seconds a reward spends behind the chest's front wall.</summary>
        private const double RewardInside = 0.075;

        /// <summary>Whether reward <paramref name="i"/> is still rising inside the chest, or not out at all yet.</summary>
        public static (bool Shown, bool Inside) RewardOut(int i, float tau)
        {
            double a = tau - RewardAt - (RewardGap * i);
            return (a > 0.0, a < RewardInside);
        }

        /// <summary>
        /// Reward <paramref name="i"/> of <paramref name="count"/>: its icon's middle, its scale (1: <see cref="IconSize"/> show units, times
        /// the unit) stretched as it shoots up and rung as it stops, and its turn (the side ones lean outwards); it comes out of the chest, a little past its place and back,
        /// and hangs there softly.
        /// </summary>
        public static ChestPose Reward(int i, int count, in ChestOpeningLayout l, float tau)
        {
            (float x1, float y1, float size) = l.Slot(i, count);
            double a = tau - RewardAt - (RewardGap * i), w = Clamp(a / RewardSeconds), v = l.V, ring = a - (RewardSeconds * 0.62), hang = tau - SettledAt - Later(count);
            double x = Mix(l.X, x1, Smooth(w * 1.05)), y = Mix(l.Ground - (150.0 * v), y1, Back(w, 1.15)) + (6.0 * v * Math.Sin((2.0 * Math.PI * 0.42 * hang) + (1.3 * i)) * Smooth(hang / 0.6));
            double z = size * Mix(0.42, 1.0, Back(a / (RewardSeconds * 0.86), 1.5)) * v, high = 1.0 + (0.14 * Bump(w / 0.45)) - (ring > 0.0 ? 0.09 * Math.Exp(-7.0 * ring) * Turns(3.1 * ring) : 0.0);
            return new ChestPose(x, y, z / high, z * high, 16.0 * (1.0 - Out(w)) * (x1 < l.X - 1.0 ? -1.0 : 1.0));
        }

        /// <summary>The coin reward's turn about its upright axis (degrees): once round as it comes up.</summary>
        public static float CoinTurn(int i, float tau) => (float)(360.0 * (1.0 - Out((tau - RewardAt - (RewardGap * i)) / (RewardSeconds * 1.05))));

        /// <summary>The soft glow behind a reward: its scale beside the icon's, and its alpha.</summary>
        public static (float Scale, float Alpha) RewardGlow(int i, float tau)
        {
            double a = tau - RewardAt - (RewardGap * i);
            return ((float)(2.55 * Mix(1.25, 1.0, Out((a - 0.2) / 0.45))), (float)(0.95 * Smooth(a / RewardSeconds / 0.5)));
        }

        /// <summary>
        /// A reward's count: the number to show (a big one, coins, runs up from nothing), its scale (popping once it is all there),
        /// and the seconds since that pop.
        /// </summary>
        public static (int Shown, float Scale, float Popped) Count(int i, int amount, float tau)
        {
            double b = tau - CountAt - (RewardGap * i);
            if (b <= 0.0)
            {
                return (0, 0f, -1f);
            }

            bool runs = amount > 9;
            double pop = b - (runs ? CountSeconds : 0.0);
            return (runs ? Math.Max(1, (int)Math.Round(amount * Out(b / CountSeconds))) : amount, (float)(0.98 * Back(b / 0.22, 2.2) * (pop > 0.0 ? 1.0 + (0.16 * Bump(pop / 0.22)) : 1.0)), (float)pop);
        }

        /// <summary>The middle of a count under its icon's middle (show units, for a lone reward).</summary>
        public const float CountDown = 132f;

        /// <summary>The glints round a reward as its count pops.</summary>
        public const int RewardGlints = 6;

        public static ChestPose RewardGlint(int j, float popped, float x, float y, float scale)
        {
            double an = ((60.0 * j) - 75.0) * Math.PI / 180.0, far = scale * (150.0 + (70.0 * Out(popped / 0.4)));
            return popped <= 0f ? default : Glint(popped - (0.015 * j), 0.45, x + (Math.Cos(an) * far), y + (Math.Sin(an) * far), scale * (j % 2 == 1 ? 1.0 : 0.7));
        }

        // ---- The words, the bar, the button -------------------------------------------------------------------------------

        /// <summary>"Tap to open": its scale, popping up from nothing, breathing while it waits and shrinking away with the tap (letters are never half clear: their outline would show through them).</summary>
        public static float Words(float t, float tau)
        {
            double b = t - WordsAt, wait = t - ReadyAt;
            return b <= 0.0 || tau >= 0.12f ? 0f : (float)(Back(b / 0.26, 2.0) * (1.0 + (0.045 * Turns(0.9 * wait) * Smooth(wait / 0.3))) * (1.0 - (tau > 0f ? In(tau / 0.12) : 0.0)));
        }

        /// <summary>The open chest back on the bar: its scale beside its size there, its check's scale, and the alpha of the glow behind it, after the tap for <paramref name="rewards"/> rewards.</summary>
        public static (float Chest, float Check, float Glow) BarBack(float tau, int rewards)
        {
            tau -= Later(rewards);
            double b = tau - BarBackAt;
            return b <= 0.0 ? (0f, 0f, 0f) : ((float)Mix(0.3, 1.0, Back(b / 0.24, 2.4)), tau > CheckAt ? (float)Back((tau - CheckAt) / 0.22, 2.6) : 0f, (float)(0.9 * Bump(b / 0.7)));
        }

        /// <summary>Its check's middle in from the box's lower right corner, and its size (shares of the box; its picture is a fifth larger).</summary>
        public const float CheckRight = 44f / 176f, CheckUp = 36f / 176f, CheckSize = 82f / 1.2f / 176f;

        private static readonly double[] BarGlintX = { -70, 66, -48, 40 }, BarGlintY = { -120, -132, -20, -60 };

        /// <summary>The glints round the chest come back to the bar.</summary>
        public const int BarGlints = 4;

        public static ChestPose BarGlint(int j, in ChestOpeningLayout l, float tau, int rewards) => Glint(tau - Later(rewards) - BarBackAt - 0.10 - (0.05 * j), 0.42, l.BarX + (BarGlintX[j] * l.U), l.BarFoot + (BarGlintY[j] * l.U), 1.1 * l.U);

        /// <summary>"Play again" popping up into its place: its scale (it breathes softly) and how far under its place it still is (show units).</summary>
        public static (float Scale, float Down) Again(float tau, int rewards)
        {
            double b = tau - Later(rewards) - ButtonAt;
            return b <= 0.0 ? (0f, 0f) : ((float)(Back(b / ButtonSeconds, 1.7) * (1.0 + (0.02 * Turns(0.8 * (b - 0.4)) * Smooth((b - 0.4) / 0.4)))), (float)(50.0 * (1.0 - Out(b / ButtonSeconds))));
        }
    }
}
