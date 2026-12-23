using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    public static partial class SlingshotPassage
    {
        // ---- The tables going down and coming up ------------------------------------------------------------------------------

        /// <summary>How far under its place empty table <paramref name="table"/> is (cells), a breath up first, then down for good; and how far it has turned (radians).</summary>
        public static (float Deep, float Turn) Sink(SlingshotPassageTimes times, float p, int table, in PhysicsBoard board)
        {
            float u = Span(p, times.SinkAt + (SinkLate * table), times.SunkAt - times.SinkAt);
            float deep = u < 0.22f ? -0.09f * Sin(Pi * u / 0.22f) : (board.Y - PhysicsView.FloorY + 0.22f) * Pow((u - 0.22f) / 0.78f, 1.9f);
            return (deep, 5.2f * Pow(u, 1.8f));
        }

        /// <summary>How much later a second empty table goes.</summary>
        private const float SinkLate = 0.04f;

        /// <summary>Whether anything of the empty tables is still over the ground.</summary>
        public static bool OldStands(SlingshotPassageTimes times, float p) => p < times.SunkAt + SinkLate + 0.01f;

        /// <summary>
        /// How much of what the last shots left lying round the tables still shows: gone as the reward springs up, so nothing sticks up over the table's
        /// back beside it, and nothing is left hanging when the table and the game go on.
        /// </summary>
        public static float Left(float p) => 1f - Smooth(Span(p, 0f, WonFor));

        /// <summary>How far under its place next table <paramref name="table"/> still is (cells), 0 once it stands; and how far up it has come (0 to 1).</summary>
        public static (float Deep, float Up) Rise(SlingshotPassageTimes times, float p, int table, in PhysicsBoard board)
        {
            float u = Span(p, times.RiseAt + (SecondTable * table), times.RisenAt - times.RiseAt);
            return (u >= 1f ? 0f : Pow(1f - u, 2.6f) * (board.Y - PhysicsView.FloorY + 0.25f), u);
        }

        /// <summary>Whether next table <paramref name="table"/> shows yet.</summary>
        public static bool Rises(SlingshotPassageTimes times, float p, int table) => p >= times.RiseAt + (SecondTable * table);

        /// <summary>How far the trodden earth has spread from the old tables' patch to the next ones' (0 to 1).</summary>
        public static float Ground(SlingshotPassageTimes times, float p) => Smooth(Span(p, times.SunkAt - 0.06f, 0.34f));

        /// <summary>How much of the old tables' shade on the ground is left; how much of the next tables' own there is; and how much of what stands on them, a step before each load lands.</summary>
        public static (float Old, float Tables, float Things) Shades(SlingshotPassageTimes times, float p, int tables)
        {
            float up = 0f, things = 0f;
            for (int j = 0; j < tables; j++)
            {
                up += Span(p, times.RiseAt + (SecondTable * j), times.RisenAt - times.RiseAt) / tables;
            }

            for (int i = 0; i < SlingshotPassageStack.Beats; i++)
            {
                things += Span(p, times.LoadAt(i) - 0.11f, 0.11f) * (i == 0 ? 0.5f : 0.25f);
            }

            return (1f - Smooth(Span(p, times.SinkAt + 0.04f, 0.26f)), In2(up) * (1f - things), things);
        }

        /// <summary>
        /// Whether table <paramref name="table"/> has the shade its things keep from it: from the moment the first of them stand on it and hide where it falls, all at
        /// once (a table fading from the bare one to the shaded one is seen through, grey and dirty).
        /// </summary>
        public static bool Shaded(SlingshotPassageStack stack, float p, int table) => p >= stack.FirstLandsAt(table);

        /// <summary>The soft shade of a table's first load on its top, in the last frames before it lands: under it, as wide as it is, nothing beside or before the top.</summary>
        public static SlingshotPassagePose LoadShade(in SlingshotPassageLoad load, float p, float u)
        {
            float near = Span(p, load.LandsAt - 0.055f, 0.055f);
            return load.Beat > 0 || near <= 0f || near >= 1f ? default : new SlingshotPassagePose((load.Left + load.Right) / 2f, load.Foot - (13f * u), (load.Right - load.Left) * Mix(0.8f, 1.02f, near) / 384f, 34f * u / 384f, 0f, 0.62f * near * near);
        }

        // ---- The grass -----------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Half the width of the grass a table passes behind (px): a hand wider than its top over the ground on either side, so its ends go down and come
        /// up behind it too, on the page as <see cref="SlingshotPhysicsLook.Project"/> shows them there.
        /// </summary>
        public static float GrassHalf(SlingshotRegions r, in PhysicsBoard board, float u)
        {
            float middle = SlingshotPhysicsLook.Project(r, board.X, PhysicsView.FloorY, board.Z).X, half = 0f, c = Cos(board.Turn), n = Sin(board.Turn);
            for (int corner = 0; corner < 4; corner++)
            {
                float x = (corner % 2 == 0 ? -0.5f : 0.5f) * board.Width, z = (corner < 2 ? -0.5f : 0.5f) * board.Depth;
                half = Math.Max(half, Math.Abs(SlingshotPhysicsLook.Project(r, board.X + (x * c) + (z * n), PhysicsView.FloorY, board.Z + (z * c) - (x * n)).X - middle));
            }

            return half + (22f * u);
        }

        /// <summary>
        /// From when the grass at a table's foot grows and from when it lies down again: it is full grown before the table moves, hides where the table meets
        /// the ground all the while it goes down or comes up; there is no hole in the earth (the owner's word of 2026-12-23 on the garden's, which drew
        /// together and stood still). Where one table goes down and one comes up in the same place it stays up for both (<paramref name="shared"/>), else
        /// each has its own: <paramref name="next"/> for a next one.
        /// </summary>
        public static (float From, float To) Grass(SlingshotPassageTimes times, int table, bool next, bool shared)
        {
            float late = (next ? SecondTable : SinkLate) * table;
            return next ? (times.RiseAt + late - GrassFor, times.RisenAt + late - GrassGone) : (times.GrassAt + late, shared ? times.RisenAt - GrassGone : times.SunkAt + late + 0.01f);
        }

        /// <summary>How long the grass takes to lie down again.</summary>
        private const float GrassGone = 0.20f;

        /// <summary>The grass's rows, the taller one behind, and how many tufts a row <paramref name="half"/> px wide to each side has.</summary>
        public const int GrassRows = 2;

        public static int Tufts(float half, int row, float u) => Math.Max(3, (int)Math.Ceiling(2f * half / ((row == 0 ? 96f : 88f) * u)) + row);

        /// <summary>
        /// Tuft <paramref name="i"/> of <paramref name="count"/> in a row of the grass at a table's foot at (<paramref name="x"/>, <paramref name="y"/>) on the page:
        /// each grows from nothing on its own, a moment after another, rustles all the while and lies down again. It stands on its
        /// <see cref="SlingshotPassageSheet.TuftX"/>, <see cref="SlingshotPassageSheet.TuftY"/>.
        /// </summary>
        public static SlingshotPassagePose Tuft(float x, float y, float half, (float From, float To) grass, float p, int row, int i, int count, float u, out SlingshotPassageCell cell)
        {
            int seed = (i * 7) + (row * 131) + 3;
            cell = SlingshotPassageSheet.Tufts[(row * 2) + (row == 0 ? i % 2 : i % 4 == 1 ? 1 : 0)];
            float up = Back(Pow(Span(p, grass.From + Random(seed, 1, 0f, 0.05f), GrassFor - 0.05f), 1.35f), 1.5f) * (1f - In2(Span(p, grass.To + Random(seed, 2, 0f, 0.05f), GrassGone - 0.05f)));
            if (p < grass.From || up <= 0f)
            {
                return default;
            }

            float side = ((2f * i) / (count - 1)) - 1f, far = Math.Abs(side), foot = Sag(half, u) * (float)Math.Sqrt(Math.Max(0f, 1f - (far * far * 0.84f)));
            float wide = u * Random(seed, 3, 0.94f, 1.10f) * (1f - (0.22f * far * far * far)), tall = u * up * Random(seed, 4, 0.88f, 1.10f) * (1f - (0.34f * far * far * far)) * (1f + (0.05f * Sin((p * 31f) + (1.9f * i))));
            float lean = (2.6f * Sin((p * 15f) + (0.9f * i) + (2.1f * row))) + (4f * side * far);
            return new SlingshotPassagePose(x + (side * (half - (40f * u))), y + foot, (Random(seed, 5, 0f, 1f) < 0.5f && !(row == 1 && i % 4 == 1) ? -wide : wide) * (0.55f + (0.45f * Clamp(up))), tall, lean);
        }

        /// <summary>How much lower the grass before the middle of a table's foot grows than at its ends: the round of the foot before it.</summary>
        private static float Sag(float half, float u) => 44f * u * Clamp(half / (262f * u));

        /// <summary>
        /// The circle a table on its way through the ground is cut to, so big that its lowest arc is where the grass grows from: its middle and its radius, for grass
        /// <paramref name="half"/> px to each side of the foot at (<paramref name="x"/>, <paramref name="y"/>) on the page.
        /// </summary>
        public static (float X, float Y, float Radius) Edge(float x, float y, float half, float u)
        {
            float b = Sag(half, u), r = half * half / b;
            return (x, y + b + (2f * u) - r, r);
        }

        // ---- The page trembles ------------------------------------------------------------------------------------------------------

        /// <summary>How far the scene and what stands before it are off their place (px) as the acorn strikes and the loads land.</summary>
        public static (float X, float Y) Shake(SlingshotPassageStack? stack, SlingshotPassageTimes times, float p, float u)
        {
            float t = p - times.HitAt, x = Ring(t, 9f * u, 16f, 62f), y = Ring(t, 12f * u, 15f, 54f);
            for (int i = 0; stack != null && i < stack.Loads.Count; i++)
            {
                y += Ring(p - stack.Loads[i].LandsAt, (5.5f - stack.Loads[i].Beat) * u, 17f, 56f);
            }

            return (x, y);
        }
    }

    /// <summary>
    /// The passage's dust and leaves, worked out once from where the tables stand and the loads land (px): puffs where a table goes down, comes up
    /// and stands, leaves torn off the grass as it goes through, and puffs at both ends of each load.
    /// </summary>
    public sealed class SlingshotPassageDust
    {
        private readonly struct Puff
        {
            public Puff(int seed, float at, float x, float y, float size, float life, float side)
            {
                Kind = seed % SlingshotPassageSheet.Puffs.Length;
                At = at;
                X = x;
                Y = y;
                Size = size;
                Life = life;
                Side = side;
            }

            public int Kind { get; }

            public float At { get; }

            public float X { get; }

            public float Y { get; }

            public float Size { get; }

            public float Life { get; }

            public float Side { get; }
        }

        private readonly struct Leaf
        {
            public Leaf(int seed, float at, float x, float y, float vx, float vy, float size, float spin, float life)
            {
                Kind = seed % SlingshotPassageSheet.Leaves.Length;
                At = at;
                X = x;
                Y = y;
                Vx = vx;
                Vy = vy;
                Size = size;
                Spin = spin;
                Life = life;
            }

            public int Kind { get; }

            public float At { get; }

            public float X { get; }

            public float Y { get; }

            public float Vx { get; }

            public float Vy { get; }

            public float Size { get; }

            public float Spin { get; }

            public float Life { get; }
        }

        private readonly Puff[] _earth, _loads;
        private readonly Leaf[] _leaves;
        private readonly float _u;

        /// <summary>
        /// The dust of a passage: <paramref name="old"/> and <paramref name="next"/> the tables' feet on the page and half the width of the grass there (px), and
        /// <paramref name="loads"/> as they fall (null while they are not known: their dust is <see cref="Of(SlingshotPassageStack, float)"/>).
        /// </summary>
        public SlingshotPassageDust(SlingshotPassageTimes times, IReadOnlyList<(float X, float Y, float Half)> old, IReadOnlyList<(float X, float Y, float Half)> next, float u)
        {
            _u = u;
            var earth = new List<Puff>();
            var leaves = new List<Leaf>();
            int n = 0;
            void Torn(int count, float at, float x, float y, float w)
            {
                for (int i = 0; i < count; i++)
                {
                    n++;
                    float side = i % 2 == 0 ? -1f : 1f, a = (side * SlingshotPassage.Random(n, 4, 0.25f, 0.95f)) - (SlingshotPassage.Pi / 2f), v = SlingshotPassage.Random(n, 5, 560f, 980f) * u;
                    leaves.Add(new Leaf(n, at + SlingshotPassage.Random(n, 6, 0f, 0.05f), x + (side * SlingshotPassage.Random(n, 7, 40f, 230f) * w * u), y - (30f * u), SlingshotPassage.Cos(a) * v, SlingshotPassage.Sin(a) * v,
                        SlingshotPassage.Random(n, 8, 0.65f, 1.05f) * u, SlingshotPassage.Random(n, 9, -420f, 420f), SlingshotPassage.Random(n, 10, 0.34f, 0.46f)));
                }
            }

            void Puffs(float at, float x, float y, float wide, float size, int count, float life)
            {
                for (int i = 0; i < count; i++)
                {
                    n++;
                    float side = (i * 2f / (count - 1)) - 1f;
                    earth.Add(new Puff(n, at + SlingshotPassage.Random(n, 1, 0f, 0.02f), x + (side * wide), y, size * SlingshotPassage.Random(n, 2, 0.88f, 1.15f), life * SlingshotPassage.Random(n, 3, 0.9f, 1.1f), side));
                }
            }

            // As wide as the table: its ends raise their own dust, and there is a leaf torn off for every hand of grass.
            foreach ((float x, float y, float half) in old)
            {
                int many = Math.Max(4, Math.Min(7, (int)Math.Round(half / (85f * u))));
                Puffs(times.SinkAt + 0.06f, x, y + (22f * u), half, 0.60f * u, 2, 0.40f);
                Puffs(times.SunkAt - 0.09f, x, y + (20f * u), half * 0.92f, 0.95f * u, many, 0.50f);
                Torn(many + 2, times.SunkAt - 0.12f, x, y, half / (262f * u));
            }

            for (int j = 0; j < next.Count; j++)
            {
                (float x, float y, float half) = next[j];
                float late = SlingshotPassage.SecondTable * j;
                int many = Math.Max(2, Math.Min(5, (int)Math.Round(half / (120f * u))));
                Puffs(times.RiseAt + late, x, y + (20f * u), half * 0.96f, 0.66f * u, many, 0.46f);
                Torn(many + 3, times.RiseAt + late + 0.01f, x, y, half / (262f * u));
                Puffs(times.RisenAt + late - 0.12f, x, y + (26f * u), 150f * u, 0.55f * u, 2, 0.42f);
            }

            _earth = earth.ToArray();
            _leaves = leaves.ToArray();
            _loads = Array.Empty<Puff>();
        }

        private SlingshotPassageDust(SlingshotPassageStack stack, float u)
        {
            _u = u;
            _earth = Array.Empty<Puff>();
            _leaves = Array.Empty<Leaf>();
            _loads = new Puff[stack.Loads.Count * 2];
            for (int i = 0; i < stack.Loads.Count; i++)
            {
                SlingshotPassageLoad o = stack.Loads[i];
                float size = (o.Beat == 0 ? 0.95f : 0.72f) * u;
                _loads[i * 2] = new Puff(i, o.LandsAt - 0.005f, o.Left - (4f * u), o.Foot + (6f * u), size, 0.36f, -1f);
                _loads[(i * 2) + 1] = new Puff(i + 1, o.LandsAt, o.Right + (4f * u), o.Foot + (6f * u), size, 0.36f, 1f);
            }
        }

        /// <summary>The dust at the ends of the loads as they land.</summary>
        public static SlingshotPassageDust Of(SlingshotPassageStack stack, float u) => new SlingshotPassageDust(stack, u);

        public int Puffs => _earth.Length + _loads.Length;

        public int Leaves => _leaves.Length;

        /// <summary>Puff <paramref name="i"/>: spreading, rising a little and thinning away; its picture's foot (<see cref="PuffFoot"/> of it down) stands on its place.</summary>
        public SlingshotPassagePose PuffAt(int i, float p, out SlingshotPassageCell cell)
        {
            Puff d = i < _earth.Length ? _earth[i] : _loads[i - _earth.Length];
            cell = SlingshotPassageSheet.Puffs[d.Kind];
            float u = (p - d.At) / d.Life;
            if (u <= 0f || u >= 1f)
            {
                return default;
            }

            float wide = SlingshotPassage.Out3(u);
            return new SlingshotPassagePose(d.X + (d.Side * 54f * d.Size * wide), d.Y - (30f * d.Size * SlingshotPassage.Out2(u)), d.Size * SlingshotPassage.Mix(0.34f, 1.1f, wide) * (d.Side < 0f ? -1f : 1f), d.Size * SlingshotPassage.Mix(0.30f, 0.95f, wide),
                d.Side * 10f * u, 0.92f * SlingshotPassage.Pow(1f - u, 1.2f) * SlingshotPassage.Clamp(u * 9f));
        }

        /// <summary>How far down a puff's picture its foot is.</summary>
        public const float PuffFoot = 0.74f;

        /// <summary>Leaf <paramref name="i"/>, thrown up and falling, small at both ends.</summary>
        public SlingshotPassagePose LeafAt(int i, float p, out SlingshotPassageCell cell)
        {
            Leaf c = _leaves[i];
            cell = SlingshotPassageSheet.Leaves[c.Kind];
            float t = p - c.At, u = t / c.Life;
            if (u <= 0f || u >= 1f)
            {
                return default;
            }

            float size = c.Size * SlingshotPassage.Clamp(u * 8f) * (1f - SlingshotPassage.In2(SlingshotPassage.Span(u, 0.7f, 0.3f)));
            return new SlingshotPassagePose(c.X + (c.Vx * t), c.Y + (c.Vy * t) + (1500f * _u * t * t), size, size, c.Spin * t);
        }
    }
}
