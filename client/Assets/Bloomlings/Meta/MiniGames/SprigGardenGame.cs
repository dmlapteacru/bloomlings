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

    /// <summary>What dug a bed: a shovel (one bed, one shovel), a bomb (a 3 × 3 square, no shovel) or the stage itself.</summary>
    public enum GardenTool
    {
        Shovel,
        Bomb,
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
    /// The gardens in order (the owner's word of 2026-12-15, the mockup's 7 × 6 beds with four shapes): they grow from two
    /// shapes in 6 × 5 beds to five in 7 × 7, each a checkpoint of the bar with its own reward and the chest at the end (as
    /// Slingshot+'s tables).
    /// </summary>
    public static class GardenStages
    {
        public static readonly IReadOnlyList<GardenStage> All = new[]
        {
            new GardenStage(6, 5, new[] { GardenShapeKind.L, GardenShapeKind.O }, 11u, Reward(SlingshotRewardKind.Coins, 50)),
            new GardenStage(6, 6, new[] { GardenShapeKind.T, GardenShapeKind.O, GardenShapeKind.L }, 23u, Reward(SlingshotRewardKind.Booster, 1, "shuffle")),
            new GardenStage(7, 6, new[] { GardenShapeKind.L, GardenShapeKind.T, GardenShapeKind.O, GardenShapeKind.S }, 37u, Reward(SlingshotRewardKind.Coins, 100)),
            new GardenStage(7, 6, new[] { GardenShapeKind.J, GardenShapeKind.T, GardenShapeKind.Z, GardenShapeKind.O }, 41u, Reward(SlingshotRewardKind.Booster, 1, "extra_slot")),
            new GardenStage(7, 7, new[] { GardenShapeKind.I, GardenShapeKind.L, GardenShapeKind.T, GardenShapeKind.S, GardenShapeKind.O }, 53u, Reward(SlingshotRewardKind.CoinRush, 60)),
            new GardenStage(7, 7, new[] { GardenShapeKind.I, GardenShapeKind.J, GardenShapeKind.T, GardenShapeKind.Z, GardenShapeKind.O }, 67u, Reward(SlingshotRewardKind.Chest, 300)),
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
    /// bed"), engine-free and deterministic: each garden hides its tetrominoes (<see cref="GardenStage.Shapes"/>, placed from
    /// its seed, never on each other and never side by side, <see cref="Place"/>); a tap digs a bed for one shovel
    /// (<see cref="Dig"/>), a bomb digs a 3 × 3 square for none (<see cref="Bomb"/>) and a radar shows what lies under a
    /// 3 × 3 square without digging it (<see cref="Radar"/>). A shape is found once all its beds are dug; the garden is done
    /// once every shape is found, and the next one comes on (<see cref="NextStage"/>). Shovels, bombs and radars are counted;
    /// none left, nothing digs (the prototype's test buttons add more). Rewards are shown, not credited.
    /// </summary>
    public sealed class SprigGardenGame
    {
        /// <summary>The most columns or rows a garden has.</summary>
        public const int MaxSide = 9;

        /// <summary>
        /// The shovels, bombs and radars the game starts with (the owner: shovels are earned later, as Slingshot+'s acorns),
        /// and how many a test button adds (a prototype's).
        /// </summary>
        public const int StartShovels = 2, StartBombs = 1, StartRadars = 1, TestShovels = 10, TestTools = 1;

        private readonly IReadOnlyList<GardenStage> _stages;
        private bool[,] _dug = new bool[1, 1];
        private bool[,] _scanned = new bool[1, 1];
        private int[,] _shapeAt = new int[1, 1];
        private readonly List<GardenShape> _shapes = new List<GardenShape>();
        private readonly List<GardenDig> _digs = new List<GardenDig>();
        private readonly List<int> _found = new List<int>();
        private readonly List<(int X, int Y)> _scans = new List<(int X, int Y)>();

        public SprigGardenGame(IReadOnlyList<GardenStage>? stages = null, int stage = 0)
        {
            _stages = stages ?? GardenStages.All;
            if (_stages.Count == 0)
            {
                throw new ArgumentException("A garden game needs a garden.", nameof(stages));
            }

            Shovels = StartShovels;
            Bombs = StartBombs;
            Radars = StartRadars;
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

        public int Height => Current.Height;

        public int Shovels { get; private set; }

        public int Bombs { get; private set; }

        public int Radars { get; private set; }

        /// <summary>The shapes hidden in this garden, in its list's order.</summary>
        public IReadOnlyList<GardenShape> Shapes => _shapes;

        /// <summary>The beds dug in this garden, in order (a bomb's beds one after another, row by row).</summary>
        public IReadOnlyList<GardenDig> Digs => _digs;

        /// <summary>The shapes found in this garden, in the order they were found (indices into <see cref="Shapes"/>).</summary>
        public IReadOnlyList<int> FoundOrder => _found;

        /// <summary>The radar's scans in this garden (their middle beds), in order.</summary>
        public IReadOnlyList<(int X, int Y)> Scans => _scans;

        /// <summary>Whether every shape of this garden is found.</summary>
        public bool StageCleared => _found.Count == _shapes.Count;

        public bool InRange(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

        public bool IsDug(int x, int y) => InRange(x, y) && _dug[x, y];

        /// <summary>Whether a radar has shown what lies under bed (x, y) (and it is not dug yet).</summary>
        public bool IsScanned(int x, int y) => InRange(x, y) && _scanned[x, y] && !_dug[x, y];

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
            Uncover(x, y, GardenTool.Shovel);
            return true;
        }

        /// <summary>A bomb on bed (x, y): digs every bed of the 3 × 3 square round it that is not dug, for no shovel; nothing without a bomb.</summary>
        public bool Bomb(int x, int y)
        {
            if (!InRange(x, y) || Bombs <= 0 || StageCleared || Finished)
            {
                return false;
            }

            Bombs--;
            for (int yy = y - 1; yy <= y + 1; yy++)
            {
                for (int xx = x - 1; xx <= x + 1; xx++)
                {
                    if (InRange(xx, yy) && !_dug[xx, yy])
                    {
                        Uncover(xx, yy, GardenTool.Bomb);
                    }
                }
            }

            return true;
        }

        /// <summary>A radar on bed (x, y): shows what lies under each bed of the 3 × 3 square round it, digging none; nothing without a radar.</summary>
        public bool Radar(int x, int y)
        {
            if (!InRange(x, y) || Radars <= 0 || StageCleared || Finished)
            {
                return false;
            }

            Radars--;
            _scans.Add((x, y));
            for (int yy = y - 1; yy <= y + 1; yy++)
            {
                for (int xx = x - 1; xx <= x + 1; xx++)
                {
                    if (InRange(xx, yy))
                    {
                        _scanned[xx, yy] = true;
                    }
                }
            }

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

        public void AddBombs(int n) => Bombs += Math.Max(0, n);

        public void AddRadars(int n) => Radars += Math.Max(0, n);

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
            _scanned = new bool[stage.Width, stage.Height];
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
            _scans.Clear();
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

        private void Uncover(int x, int y, GardenTool by)
        {
            _dug[x, y] = true;
            int shape = _shapeAt[x, y];
            _digs.Add(new GardenDig(x, y, shape, by, _digs.Count));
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

    /// <summary>One bed dug: where, the shape under it (−1 for plain soil), what dug it, and its place in the garden's order of digs.</summary>
    public readonly struct GardenDig
    {
        public GardenDig(int x, int y, int shape, GardenTool by, int order)
        {
            X = x;
            Y = y;
            Shape = shape;
            By = by;
            Order = order;
        }

        public int X { get; }

        public int Y { get; }

        public int Shape { get; }

        public GardenTool By { get; }

        public int Order { get; }

        /// <summary>Whether a shape's bed was dug (a gem shows).</summary>
        public bool Gem => Shape >= 0;
    }
}
