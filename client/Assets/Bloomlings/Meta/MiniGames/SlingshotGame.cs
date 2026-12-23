using System;
using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>What stands on Twig's shelves: a glass jar breaks at one hit, a clay pot at two, a wooden crate at three.</summary>
    public enum ShelfItemKind
    {
        Glass,
        Clay,
        Crate,
    }

    /// <summary>One thing on a shelf: its id (stable for the stage), kind, hits left and height in its column (0 on the plank).</summary>
    public readonly struct ShelfItem
    {
        public ShelfItem(int id, ShelfItemKind kind, int hp, int level)
        {
            Id = id;
            Kind = kind;
            Hp = hp;
            Level = level;
        }

        public int Id { get; }

        public ShelfItemKind Kind { get; }

        public int Hp { get; }

        public int Level { get; }

        public ShelfItem With(int hp, int level) => new ShelfItem(Id, Kind, hp, level);
    }

    /// <summary>One item's fall in a step of a shot: from its level to a lower one.</summary>
    public readonly struct ShelfFall
    {
        public ShelfFall(int id, int from, int to)
        {
            Id = id;
            From = from;
            To = to;
        }

        public int Id { get; }

        public int From { get; }

        public int To { get; }
    }

    /// <summary>One item's damage in a step of a shot: its hits left after it (0: it breaks).</summary>
    public readonly struct ShelfDamage
    {
        public ShelfDamage(int id, int hpAfter)
        {
            Id = id;
            HpAfter = hpAfter;
        }

        public int Id { get; }

        public int HpAfter { get; }
    }

    /// <summary>
    /// One step of a shot's chain: the items that fall together (none in the first step, the hit) and the damage dealt when
    /// they land (the first step: the acorn's hit).
    /// </summary>
    public sealed class ShotStep
    {
        public ShotStep(IReadOnlyList<ShelfFall> falls, IReadOnlyList<ShelfDamage> damage)
        {
            Falls = falls;
            Damage = damage;
        }

        public IReadOnlyList<ShelfFall> Falls { get; }

        public IReadOnlyList<ShelfDamage> Damage { get; }
    }

    /// <summary>
    /// A shot worked out to its end the moment it is fired: the column it hit as it stood before, the target and the chain
    /// of steps. The game's state is already the end's; the screen plays the steps back (<c>SlingshotLook.Pose</c>).
    /// </summary>
    public sealed class SlingshotShot
    {
        public SlingshotShot(int shelf, int column, int targetId, IReadOnlyList<ShelfItem> before, IReadOnlyList<ShotStep> steps, bool cleared)
        {
            Shelf = shelf;
            Column = column;
            TargetId = targetId;
            Before = before;
            Steps = steps;
            Cleared = cleared;
        }

        public int Shelf { get; }

        public int Column { get; }

        public int TargetId { get; }

        public IReadOnlyList<ShelfItem> Before { get; }

        public IReadOnlyList<ShotStep> Steps { get; }

        /// <summary>Whether the shot left both shelves empty (the stage is won).</summary>
        public bool Cleared { get; }

        /// <summary>How many items the shot broke.</summary>
        public int Broken
        {
            get
            {
                int n = 0;
                foreach (ShotStep step in Steps)
                {
                    foreach (ShelfDamage d in step.Damage)
                    {
                        if (d.HpAfter == 0) n++;
                    }
                }

                return n;
            }
        }
    }

    /// <summary>A stage's reward as the screen shows it (the prototype shows it and credits nothing).</summary>
    public enum SlingshotRewardKind
    {
        Coins,
        Booster,
        CoinRush,
        Chest,
    }

    /// <summary>
    /// One stage: its two shelves' columns (bottom first, <c>g</c> glass, <c>c</c> clay, <c>w</c> crate) and its rewards. The other mini-games
    /// take it as their stages' rewards too, without shelves (<see cref="Of"/>). A stage gives one reward or more, up to <see cref="Most"/>
    /// (the owner's word of 2026-12-23: the kinds, the amounts, how many rewards a stage gives and how many stages there are can be changed
    /// freely): <see cref="Reward"/>, <see cref="Amount"/> and <see cref="Booster"/> are its first, <see cref="And"/> adds more, and every
    /// screen reads them from here alone: <see cref="All"/>, or <see cref="Contents"/> where a chest is opened.
    /// </summary>
    public sealed class SlingshotStage
    {
        /// <summary>The most rewards a stage gives, a chest's contents too.</summary>
        public const int Most = 5;

        public SlingshotStage(string[] upper, string[] lower, SlingshotRewardKind reward, int amount, string? booster = null)
            : this(upper, lower, reward, amount, booster, Array.Empty<SlingshotStage>())
        {
        }

        private SlingshotStage(string[] upper, string[] lower, SlingshotRewardKind reward, int amount, string? booster, SlingshotStage[] more)
        {
            Upper = upper;
            Lower = lower;
            Reward = reward;
            Amount = amount;
            Booster = booster;
            More = more;

            // A chest is one thing until it is opened: what is added to it lies in it, after its coins.
            var all = new List<SlingshotStage> { this };
            var held = new List<SlingshotStage>();
            if (reward == SlingshotRewardKind.Chest)
            {
                if (amount > 0)
                {
                    held.Add(Of(SlingshotRewardKind.Coins, amount));
                }
            }
            else
            {
                all.AddRange(more);
                held.Add(this);
            }

            foreach (SlingshotStage one in more)
            {
                if (one.Reward == SlingshotRewardKind.Chest)
                {
                    held.AddRange(one.Contents);
                }
                else
                {
                    held.Add(one);
                }
            }

            if (Math.Max(all.Count, held.Count) > Most)
            {
                throw new ArgumentException("A stage gives at most " + Most + " rewards.", nameof(more));
            }

            All = all;
            Contents = held;
        }

        /// <summary>A reward alone, without shelves.</summary>
        public static SlingshotStage Of(SlingshotRewardKind reward, int amount, string? booster = null) =>
            new SlingshotStage(Array.Empty<string>(), Array.Empty<string>(), reward, amount, booster);

        /// <summary>The same stage giving the rewards of <paramref name="more"/> too, after its own; a chest holds them.</summary>
        public SlingshotStage And(params SlingshotStage[] more)
        {
            var added = new List<SlingshotStage>(More);
            foreach (SlingshotStage stage in more)
            {
                added.AddRange(stage.All);
            }

            return new SlingshotStage(Upper, Lower, Reward, Amount, Booster, added.ToArray());
        }

        public string[] Upper { get; }

        public string[] Lower { get; }

        /// <summary>The first reward: the one a progress bar shows with its amount.</summary>
        public SlingshotRewardKind Reward { get; }

        public int Amount { get; }

        /// <summary>The booster's id for a booster reward (<c>shuffle</c>, <c>extra_slot</c>, …).</summary>
        public string? Booster { get; }

        /// <summary>What was added to the first reward (<see cref="And"/>).</summary>
        private IReadOnlyList<SlingshotStage> More { get; }

        /// <summary>The rewards the stage gives, this first one, then the more; a chest is one, whatever it holds. The same list every time.</summary>
        public IReadOnlyList<SlingshotStage> All { get; }

        /// <summary>What the player gets: a chest's contents (its coins, then what was added to it), or <see cref="All"/> as it is.</summary>
        public IReadOnlyList<SlingshotStage> Contents { get; }
    }

    /// <summary>
    /// Twig's Slingshot, the mini-game of the week (`product/plans/minigames-and-hero-rewards-2026-12-13.md` §1.4) as the
    /// owner's prototype of 2026-12-13: "make me precomputed falls in the game and a bubble, I'll go in and try the slingshot".
    /// No physics: each shelf is a row of columns, each column a stack of items standing on each other. An acorn hits the
    /// item tapped (one hit off); a broken item's column above it falls down; a falling glass jar breaks when it lands, a clay
    /// pot loses one hit (cracks), a crate holds. What breaks on landing lets the items above it fall again: the chain. The
    /// same shot on the same shelf always ends the same way. Engine-free and deterministic.
    /// </summary>
    public sealed class SlingshotGame
    {
        /// <summary>Columns per shelf and the highest stack.</summary>
        public const int Columns = 6, MaxStack = 4, Shelves = 2;

        /// <summary>The prototype's acorns at the start and the test button's top-up.</summary>
        public const int StartAcorns = 25, TestAcorns = 10;

        /// <summary>
        /// The prototype's six shelves: first a tower of glass to show the chain, then clay that cracks on a fall, crates that
        /// hold what stands on them, and mixes. Shelf 0 is the upper one.
        /// </summary>
        public static readonly IReadOnlyList<SlingshotStage> Stages = new[]
        {
            new SlingshotStage(new[] { "", "", "c", "", "", "" }, new[] { "g", "gg", "", "ggg", "", "g" }, SlingshotRewardKind.Coins, 50),
            new SlingshotStage(new[] { "g", "", "gg", "", "", "g" }, new[] { "cg", "ggg", "", "gg", "cgg", "" }, SlingshotRewardKind.Booster, 1, "shuffle"),
            new SlingshotStage(new[] { "", "cc", "", "", "gg", "" }, new[] { "gcc", "", "ggg", "gc", "", "ggc" }, SlingshotRewardKind.Coins, 100),
            new SlingshotStage(new[] { "w", "", "gg", "", "wg", "" }, new[] { "gwg", "ggg", "", "wgg", "gg", "g" }, SlingshotRewardKind.Booster, 1, "extra_slot"),
            new SlingshotStage(new[] { "gg", "c", "", "gcg", "", "gw" }, new[] { "ggg", "", "gwgg", "c", "gcc", "gg" }, SlingshotRewardKind.CoinRush, 60),
            new SlingshotStage(new[] { "ggg", "", "wgg", "", "cg", "g" }, new[] { "gcgg", "gw", "ggg", "ggcg", "", "gwg" }, SlingshotRewardKind.Chest, 300)
                .And(SlingshotStage.Of(SlingshotRewardKind.Booster, 1, "shuffle"), SlingshotStage.Of(SlingshotRewardKind.Booster, 1, "extra_slot")),
        };

        private readonly List<ShelfItem>[,] _columns = new List<ShelfItem>[Shelves, Columns];
        private int _nextId;

        public SlingshotGame()
        {
            Acorns = StartAcorns;
            Load(0);
        }

        /// <summary>The stage on the shelves (0-based), and whether the last one is won.</summary>
        public int Stage { get; private set; }

        public bool Finished { get; private set; }

        public int Acorns { get; private set; }

        /// <summary>Whether the shelves are empty and the next stage waits for <see cref="NextStage"/>.</summary>
        public bool StageCleared { get; private set; }

        public SlingshotStage Current => Stages[Stage];

        /// <summary>The items standing in a column, bottom first.</summary>
        public IReadOnlyList<ShelfItem> Column(int shelf, int column) => _columns[shelf, column];

        /// <summary>Whether a shelf is empty.</summary>
        public bool Empty
        {
            get
            {
                foreach (List<ShelfItem> column in _columns)
                {
                    if (column.Count > 0) return false;
                }

                return true;
            }
        }

        public void AddAcorns(int count) => Acorns += Math.Max(0, count);

        /// <summary>The next stage onto the shelves once this one is cleared; past the last one the game is finished.</summary>
        public void NextStage()
        {
            if (!StageCleared)
            {
                return;
            }

            if (Stage + 1 >= Stages.Count)
            {
                Finished = true;
                return;
            }

            Load(Stage + 1);
        }

        /// <summary>
        /// Fires one acorn at the item at <paramref name="level"/> of <paramref name="column"/> on <paramref name="shelf"/>.
        /// Null when no acorn is left, the stage is cleared or nothing stands there. The chain is worked out at once.
        /// </summary>
        public SlingshotShot? Shoot(int shelf, int column, int level)
        {
            if (Acorns <= 0 || StageCleared || Finished || shelf < 0 || shelf >= Shelves || column < 0 || column >= Columns)
            {
                return null;
            }

            List<ShelfItem> stack = _columns[shelf, column];
            if (level < 0 || level >= stack.Count)
            {
                return null;
            }

            Acorns--;
            var before = new List<ShelfItem>(stack);
            var steps = new List<ShotStep>();
            ShelfItem target = stack[level];
            int hp = target.Hp - 1;
            steps.Add(new ShotStep(Array.Empty<ShelfFall>(), new[] { new ShelfDamage(target.Id, hp) }));
            if (hp > 0)
            {
                stack[level] = target.With(hp, level);
            }
            else
            {
                stack.RemoveAt(level);
                Chain(stack, steps);
            }

            StageCleared = Empty;
            return new SlingshotShot(shelf, column, target.Id, before, steps, StageCleared);
        }

        /// <summary>
        /// The falls after a break: every item now standing lower than its level falls to its place together, and each takes
        /// its landing (glass breaks, clay loses a hit, a crate holds); while a landing breaks something, the items over it
        /// fall again.
        /// </summary>
        private static void Chain(List<ShelfItem> stack, List<ShotStep> steps)
        {
            while (true)
            {
                var falls = new List<ShelfFall>();
                var damage = new List<ShelfDamage>();
                for (int i = 0; i < stack.Count; i++)
                {
                    ShelfItem item = stack[i];
                    if (item.Level == i)
                    {
                        continue;
                    }

                    falls.Add(new ShelfFall(item.Id, item.Level, i));
                    int hp = item.Kind switch
                    {
                        ShelfItemKind.Glass => 0,
                        ShelfItemKind.Clay => item.Hp - 1,
                        _ => item.Hp,
                    };
                    if (hp != item.Hp)
                    {
                        damage.Add(new ShelfDamage(item.Id, hp));
                    }

                    stack[i] = item.With(hp, i);
                }

                if (falls.Count == 0)
                {
                    return;
                }

                steps.Add(new ShotStep(falls, damage));
                if (stack.RemoveAll(item => item.Hp <= 0) == 0)
                {
                    return;
                }
            }
        }

        /// <summary>The hits an item of <paramref name="kind"/> takes to break.</summary>
        public static int HitsOf(ShelfItemKind kind) => kind switch
        {
            ShelfItemKind.Glass => 1,
            ShelfItemKind.Clay => 2,
            _ => 3,
        };

        private void Load(int stage)
        {
            Stage = stage;
            StageCleared = false;
            SlingshotStage s = Stages[stage];
            for (int shelf = 0; shelf < Shelves; shelf++)
            {
                string[] columns = shelf == 0 ? s.Upper : s.Lower;
                for (int c = 0; c < Columns; c++)
                {
                    var stack = new List<ShelfItem>();
                    string code = c < columns.Length ? columns[c] : string.Empty;
                    for (int i = 0; i < code.Length && i < MaxStack; i++)
                    {
                        ShelfItemKind kind = code[i] switch
                        {
                            'c' => ShelfItemKind.Clay,
                            'w' => ShelfItemKind.Crate,
                            _ => ShelfItemKind.Glass,
                        };
                        stack.Add(new ShelfItem(_nextId++, kind, HitsOf(kind), i));
                    }

                    _columns[shelf, c] = stack;
                }
            }
        }
    }
}
