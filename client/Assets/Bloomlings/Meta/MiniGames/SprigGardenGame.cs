using System;
using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>The shapes hidden under Sprig's Garden's beds: the seven tetrominoes (the owner's word of 2026-12-15, "for now as in Tetris").</summary>
    public enum GardenShapeKind
    {
        I,
        O,
        T,
        L,
        J,
        S,
        Z,
    }

    /// <summary>The seven tetrominoes' cells and turns, engine-free.</summary>
    public static class GardenShapes
    {
        private static readonly Dictionary<GardenShapeKind, (int X, int Y)[]> Base = new Dictionary<GardenShapeKind, (int X, int Y)[]>
        {
            [GardenShapeKind.I] = new[] { (0, 0), (1, 0), (2, 0), (3, 0) },
            [GardenShapeKind.O] = new[] { (0, 0), (1, 0), (0, 1), (1, 1) },
            [GardenShapeKind.T] = new[] { (0, 0), (1, 0), (2, 0), (1, 1) },
            [GardenShapeKind.L] = new[] { (0, 0), (0, 1), (0, 2), (1, 2) },
            [GardenShapeKind.J] = new[] { (1, 0), (1, 1), (1, 2), (0, 2) },
            [GardenShapeKind.S] = new[] { (1, 0), (2, 0), (0, 1), (1, 1) },
            [GardenShapeKind.Z] = new[] { (0, 0), (1, 0), (1, 1), (2, 1) },
        };

        /// <summary>The shape's distinct turns (the I, S and Z have two, the O one, the T, L and J four).</summary>
        public static int Turns(GardenShapeKind kind) => kind switch
        {
            GardenShapeKind.O => 1,
            GardenShapeKind.I or GardenShapeKind.S or GardenShapeKind.Z => 2,
            _ => 4,
        };

        /// <summary>The shape's cells turned a quarter <paramref name="turn"/> times clockwise, moved so the least x and y are 0 (y down), in reading order.</summary>
        public static (int X, int Y)[] Cells(GardenShapeKind kind, int turn = 0)
        {
            (int X, int Y)[] cells = (( int X, int Y)[])Base[kind].Clone();
            for (int t = 0; t < ((turn % 4) + 4) % 4; t++)
            {
                for (int i = 0; i < cells.Length; i++)
                {
                    cells[i] = (-cells[i].Y, cells[i].X);
                }
            }

            int minX = int.MaxValue, minY = int.MaxValue;
            foreach ((int x, int y) in cells)
            {
                minX = Math.Min(minX, x);
                minY = Math.Min(minY, y);
            }

            for (int i = 0; i < cells.Length; i++)
            {
                cells[i] = (cells[i].X - minX, cells[i].Y - minY);
            }

            Array.Sort(cells, (a, b) => a.Y != b.Y ? a.Y.CompareTo(b.Y) : a.X.CompareTo(b.X));
            return cells;
        }
    }

    /// <summary>One hidden shape in a garden: its kind and its cells on the beds; found once every one of them is dug.</summary>
    public sealed class GardenShape
    {
        public GardenShape(GardenShapeKind kind, IReadOnlyList<(int X, int Y)> cells)
        {
            Kind = kind;
            Cells = cells;
        }

        public GardenShapeKind Kind { get; }

        public IReadOnlyList<(int X, int Y)> Cells { get; }

        /// <summary>Whether every cell of it is dug.</summary>
        public bool Found { get; internal set; }
    }

    /// <summary>
    /// One garden: its beds' columns and rows, the shapes hidden under them (each once), the seed that places them and the
    /// reward its checkpoint shows (<see cref="SlingshotStage"/>: coins, a booster's charge, a Coin Rush or the chest).
    /// </summary>
    public sealed class GardenStage
    {
        public GardenStage(int width, int height, GardenShapeKind[] shapes, uint seed, SlingshotStage reward)
        {
            if (width < 3 || height < 3 || width > SprigGardenGame.MaxSide || height > SprigGardenGame.MaxSide || shapes.Length == 0)
            {
                throw new ArgumentException("Not a garden: " + width + " × " + height + " with " + shapes.Length + " shapes.");
            }

            Width = width;
            Height = height;
            Shapes = shapes;
            Seed = seed;
            Reward = reward;
        }

        public int Width { get; }

        public int Height { get; }

        public GardenShapeKind[] Shapes { get; }

        public uint Seed { get; }

        public SlingshotStage Reward { get; }
    }

    /// <summary>
    /// The gardens in order (the owner's word of 2026-12-15, the mockup's 7 × 6 beds with four shapes; then "make sure the
    /// boards are of different sizes, I see a really big one on the screenshot; they must differ, so it is more
    /// interesting"): each of its own size and shape, small and wide, narrow and tall, square, growing from two shapes in 5 × 4
    /// beds to six in 8 × 8, each a checkpoint of the bar with its own reward and the chest at the end (as Slingshot+'s
    /// tables). A bed is one size in every garden (<see cref="SprigGardenGame.FitColumns"/>), so a small garden is small on
    /// the page too.
    /// </summary>
    public static class GardenStages
    {
        public static readonly IReadOnlyList<GardenStage> All = new[]
        {
            new GardenStage(5, 4, new[] { GardenShapeKind.O, GardenShapeKind.L }, 11u, Reward(SlingshotRewardKind.Coins, 50)),
            new GardenStage(4, 7, new[] { GardenShapeKind.I, GardenShapeKind.T, GardenShapeKind.O }, 23u, Reward(SlingshotRewardKind.Booster, 1, "shuffle")),
            new GardenStage(7, 5, new[] { GardenShapeKind.J, GardenShapeKind.S, GardenShapeKind.T }, 37u, Reward(SlingshotRewardKind.Coins, 100)),
            new GardenStage(7, 6, new[] { GardenShapeKind.L, GardenShapeKind.T, GardenShapeKind.O, GardenShapeKind.S }, 41u, Reward(SlingshotRewardKind.Booster, 1, "extra_slot")),
            new GardenStage(6, 8, new[] { GardenShapeKind.I, GardenShapeKind.J, GardenShapeKind.Z, GardenShapeKind.O, GardenShapeKind.T }, 53u, Reward(SlingshotRewardKind.CoinRush, 60)),
            new GardenStage(8, 8, new[] { GardenShapeKind.I, GardenShapeKind.L, GardenShapeKind.J, GardenShapeKind.T, GardenShapeKind.S, GardenShapeKind.Z }, 67u, Reward(SlingshotRewardKind.Chest, 300).And(Reward(SlingshotRewardKind.Booster, 1, "shuffle"), Reward(SlingshotRewardKind.Booster, 1, "extra_slot"))),
        };

        /// <summary>The rewards of the gardens, in order (the progress bar's checkpoints).</summary>
        public static IReadOnlyList<SlingshotStage> Rewards(IReadOnlyList<GardenStage> stages)
        {
            var rewards = new SlingshotStage[stages.Count];
            for (int i = 0; i < rewards.Length; i++)
            {
                rewards[i] = stages[i].Reward;
            }

            return rewards;
        }

        private static SlingshotStage Reward(SlingshotRewardKind kind, int amount, string? booster = null) =>
            new SlingshotStage(Array.Empty<string>(), Array.Empty<string>(), kind, amount, booster);
    }

    /// <summary>
    /// Sprig's Garden, a weekly mini-game (the owner's word of 2026-12-15: "the logic as in Battleship: the player opens the
    /// beds, and under them are different shapes, gems; for now as in Tetris; you collect shovels and dig by tapping a
    /// bed"; then "without the scanner and the bomb"), engine-free and deterministic: each garden hides its tetrominoes
    /// (<see cref="GardenStage.Shapes"/>, placed from its seed, never on each other and never side by side, <see cref="Place"/>);
    /// a tap digs a bed for one shovel (<see cref="Dig"/>). A shape is found once all its beds are dug; the garden is done once
    /// every shape is found, and the next one comes on (<see cref="NextStage"/>). The shovels are counted; none left, nothing
    /// digs (the prototype's test adds more). Rewards are shown, not credited.
    /// </summary>
    public sealed class SprigGardenGame
    {
        /// <summary>The most columns or rows a garden has.</summary>
        public const int MaxSide = 9;

        /// <summary>
        /// The shovels the game starts with (the owner: shovels are earned later, as Slingshot+'s acorns), and how many the
        /// prototype's test adds.
        /// </summary>
        public const int StartShovels = 2, TestShovels = 10;

        private readonly IReadOnlyList<GardenStage> _stages;
        private bool[,] _dug = new bool[1, 1];
        private int[,] _shapeAt = new int[1, 1];
        private readonly List<GardenShape> _shapes = new List<GardenShape>();
        private readonly List<GardenDig> _digs = new List<GardenDig>();
        private readonly List<int> _found = new List<int>();

        public SprigGardenGame(IReadOnlyList<GardenStage>? stages = null, int stage = 0)
        {
            _stages = stages ?? GardenStages.All;
            if (_stages.Count == 0)
            {
                throw new ArgumentException("A garden game needs a garden.", nameof(stages));
            }

            Shovels = StartShovels;
            Stage = Math.Max(0, Math.Min(_stages.Count - 1, stage));
            Begin();
        }

        public IReadOnlyList<GardenStage> Stages => _stages;

        /// <summary>The garden on (0-based); <see cref="StageCount"/> once all are done.</summary>
        public int Stage { get; private set; }

        public int StageCount => _stages.Count;

        public bool Finished => Stage >= _stages.Count;

        /// <summary>The garden on (the last one once all are done).</summary>
        public GardenStage Current => _stages[Math.Min(Stage, _stages.Count - 1)];

        public int Width => Current.Width;

        /// <summary>The most columns of any of the game's gardens: the page fits a bed's size to the biggest one, so it is one size in every garden.</summary>
        public int FitColumns
        {
            get
            {
                int most = 1;
                foreach (GardenStage stage in _stages)
                {
                    most = Math.Max(most, stage.Width);
                }

                return most;
            }
        }

        /// <summary>The most rows of any of the game's gardens (see <see cref="FitColumns"/>).</summary>
        public int FitRows
        {
            get
            {
                int most = 1;
                foreach (GardenStage stage in _stages)
                {
                    most = Math.Max(most, stage.Height);
                }

                return most;
            }
        }

        public int Height => Current.Height;

        public int Shovels { get; private set; }

        /// <summary>The shapes hidden in this garden, in its list's order.</summary>
        public IReadOnlyList<GardenShape> Shapes => _shapes;

        /// <summary>The beds dug in this garden, in order.</summary>
        public IReadOnlyList<GardenDig> Digs => _digs;

        /// <summary>The shapes found in this garden, in the order they were found (indices into <see cref="Shapes"/>).</summary>
        public IReadOnlyList<int> FoundOrder => _found;

        /// <summary>Whether every shape of this garden is found.</summary>
        public bool StageCleared => _found.Count == _shapes.Count;

        public bool InRange(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

        public bool IsDug(int x, int y) => InRange(x, y) && _dug[x, y];

        /// <summary>The shape under bed (x, y) (an index into <see cref="Shapes"/>), or −1 for plain soil.</summary>
        public int ShapeAt(int x, int y) => InRange(x, y) ? _shapeAt[x, y] : -1;

        /// <summary>Digs bed (x, y) for one shovel; nothing when it is dug already, out of the garden, no shovel is left or the garden is done.</summary>
        public bool Dig(int x, int y)
        {
            if (!InRange(x, y) || _dug[x, y] || Shovels <= 0 || StageCleared || Finished)
            {
                return false;
            }

            Shovels--;
            Uncover(x, y);
            return true;
        }

        /// <summary>The next garden, once this one is done (nothing before; <see cref="Finished"/> after the last).</summary>
        public bool NextStage()
        {
            if (!StageCleared || Finished)
            {
                return false;
            }

            Stage++;
            if (!Finished)
            {
                Begin();
            }

            return true;
        }

        public void AddShovels(int n) => Shovels += Math.Max(0, n);

        /// <summary>
        /// The shapes of a garden <paramref name="width"/> × <paramref name="height"/> placed from <paramref name="seed"/>: each
        /// kind in turn (the bigger reach first doesn't matter: they are all four beds) at a turn and place drawn from the
        /// seed among those that fit, never on another shape and never sharing a side with one (corners may touch); when a
        /// kind finds no place the whole garden is drawn again from the next numbers. The same seed gives the same garden.
        /// </summary>
        public static IReadOnlyList<(int X, int Y)[]> Place(int width, int height, IReadOnlyList<GardenShapeKind> kinds, uint seed)
        {
            uint state = seed == 0 ? 0x9E3779B9u : seed;
            for (int attempt = 0; attempt < 500; attempt++)
            {
                var taken = new int[width, height];
                var placed = new List<(int X, int Y)[]>(kinds.Count);
                bool ok = true;
                for (int k = 0; k < kinds.Count && ok; k++)
                {
                    var options = new List<(int X, int Y)[]>();
                    for (int turn = 0; turn < GardenShapes.Turns(kinds[k]); turn++)
                    {
                        (int X, int Y)[] cells = GardenShapes.Cells(kinds[k], turn);
                        int w = 0, h = 0;
                        foreach ((int cx, int cy) in cells)
                        {
                            w = Math.Max(w, cx + 1);
                            h = Math.Max(h, cy + 1);
                        }

                        for (int y = 0; y + h <= height; y++)
                        {
                            for (int x = 0; x + w <= width; x++)
                            {
                                if (Fits(taken, cells, x, y, width, height))
                                {
                                    var at = new (int X, int Y)[cells.Length];
                                    for (int i = 0; i < cells.Length; i++)
                                    {
                                        at[i] = (cells[i].X + x, cells[i].Y + y);
                                    }

                                    options.Add(at);
                                }
                            }
                        }
                    }

                    if (options.Count == 0)
                    {
                        ok = false;
                        break;
                    }

                    state = Next(state);
                    (int X, int Y)[] pick = options[(int)(state % (uint)options.Count)];
                    foreach ((int px, int py) in pick)
                    {
                        taken[px, py] = k + 1;
                    }

                    placed.Add(pick);
                }

                if (ok)
                {
                    return placed;
                }
            }

            throw new InvalidOperationException("The shapes do not fit a " + width + " × " + height + " garden.");
        }

        private static bool Fits(int[,] taken, (int X, int Y)[] cells, int x, int y, int width, int height)
        {
            foreach ((int cx, int cy) in cells)
            {
                int ax = cx + x, ay = cy + y;
                if (taken[ax, ay] != 0)
                {
                    return false;
                }

                // No side shared with another shape.
                if ((ax > 0 && taken[ax - 1, ay] != 0) || (ax + 1 < width && taken[ax + 1, ay] != 0)
                    || (ay > 0 && taken[ax, ay - 1] != 0) || (ay + 1 < height && taken[ax, ay + 1] != 0))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>A xorshift step: the same numbers on every machine.</summary>
        private static uint Next(uint s)
        {
            s ^= s << 13;
            s ^= s >> 17;
            s ^= s << 5;
            return s;
        }

        private void Begin()
        {
            GardenStage stage = Current;
            _dug = new bool[stage.Width, stage.Height];
            _shapeAt = new int[stage.Width, stage.Height];
            for (int y = 0; y < stage.Height; y++)
            {
                for (int x = 0; x < stage.Width; x++)
                {
                    _shapeAt[x, y] = -1;
                }
            }

            _shapes.Clear();
            _digs.Clear();
            _found.Clear();
            IReadOnlyList<(int X, int Y)[]> placed = Place(stage.Width, stage.Height, stage.Shapes, stage.Seed);
            for (int i = 0; i < placed.Count; i++)
            {
                _shapes.Add(new GardenShape(stage.Shapes[i], placed[i]));
                foreach ((int x, int y) in placed[i])
                {
                    _shapeAt[x, y] = i;
                }
            }
        }

        private void Uncover(int x, int y)
        {
            _dug[x, y] = true;
            int shape = _shapeAt[x, y];
            _digs.Add(new GardenDig(x, y, shape, _digs.Count));
            if (shape < 0 || _shapes[shape].Found)
            {
                return;
            }

            foreach ((int cx, int cy) in _shapes[shape].Cells)
            {
                if (!_dug[cx, cy])
                {
                    return;
                }
            }

            _shapes[shape].Found = true;
            _found.Add(shape);
        }
    }

    /// <summary>One bed dug: where, the shape under it (−1 for plain soil), and its place in the garden's order of digs.</summary>
    public readonly struct GardenDig
    {
        public GardenDig(int x, int y, int shape, int order)
        {
            X = x;
            Y = y;
            Shape = shape;
            Order = order;
        }

        public int X { get; }

        public int Y { get; }

        public int Shape { get; }

        public int Order { get; }

        /// <summary>Whether a shape's bed was dug (a gem shows).</summary>
        public bool Gem => Shape >= 0;
    }
}
