using System;
using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>The pictures under Ladybug Match's cards (the owner's sixteen of 2026-12-18); the star is the golden pair's.</summary>
    public enum LadybugItem
    {
        Acorn,
        Apple,
        Bee,
        Blueberries,
        Butterfly,
        Caterpillar,
        Cherries,
        Daisy,
        Ladybug,
        Lemon,
        Mushroom,
        Snail,
        Star,
        Strawberry,
        Sunflower,
        Tulip,
    }

    /// <summary>
    /// One layout of Ladybug Match: its columns and rows of cards (an even number), whether one of its pairs is the golden
    /// pair, the seed that picks and shuffles its pictures and the reward its checkpoint shows (<see cref="SlingshotStage"/>).
    /// </summary>
    public sealed class LadybugStage
    {
        public LadybugStage(int columns, int rows, bool golden, uint seed, SlingshotStage reward)
        {
            if (columns < 2 || rows < 2 || (columns * rows) % 2 != 0 || columns * rows / 2 > LadybugMatchGame.MaxPairs)
            {
                throw new ArgumentException("Not a layout: " + columns + " × " + rows + ".");
            }

            Columns = columns;
            Rows = rows;
            Golden = golden;
            Seed = seed;
            Reward = reward;
        }

        public int Columns { get; }

        public int Rows { get; }

        /// <summary>Its pairs: half its cards.</summary>
        public int Pairs => Columns * Rows / 2;

        /// <summary>Whether one of its pairs is the golden pair (the star on gold faces), which shows the rest for a moment once found.</summary>
        public bool Golden { get; }

        public uint Seed { get; }

        public SlingshotStage Reward { get; }
    }

    /// <summary>
    /// Ladybug Match's layouts in order (the owner's plan of 2026-12-18: the catalogue's growth 2 × 3, 3 × 4, 4 × 4, 4 × 5,
    /// 4 × 6; addendum 02's test had 3, 6 and 8 pairs), each a checkpoint of the bar with its own reward and the chest at the
    /// end; the golden pair from the second layout on (the first is too small to need it).
    /// </summary>
    public static class LadybugStages
    {
        public static readonly IReadOnlyList<LadybugStage> All = new[]
        {
            new LadybugStage(2, 3, false, 5u, Reward(SlingshotRewardKind.Coins, 50)),
            new LadybugStage(3, 4, true, 19u, Reward(SlingshotRewardKind.Booster, 1, "shuffle")),
            new LadybugStage(4, 4, true, 29u, Reward(SlingshotRewardKind.Coins, 100)),
            new LadybugStage(4, 5, true, 43u, Reward(SlingshotRewardKind.Booster, 1, "extra_slot")),
            new LadybugStage(4, 6, true, 61u, Reward(SlingshotRewardKind.Chest, 300).And(Reward(SlingshotRewardKind.Booster, 1, "shuffle"), Reward(SlingshotRewardKind.Booster, 1, "extra_slot"))),
        };

        /// <summary>The rewards of the layouts, in order (the progress bar's checkpoints).</summary>
        public static IReadOnlyList<SlingshotStage> Rewards(IReadOnlyList<LadybugStage> stages)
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

    /// <summary>A card's state: face down (its leaf), face up for the attempt on, or found (its pair stays open).</summary>
    public enum LadybugCardState
    {
        Down,
        Up,
        Found,
    }

    /// <summary>What a tap on a card did.</summary>
    public enum LadybugFlipKind
    {
        /// <summary>Nothing: the card is open or found, the layout done, or no leaf is left to start an attempt.</summary>
        Refused,

        /// <summary>The attempt's first card turned up.</summary>
        First,

        /// <summary>The second card matched the first: the pair stays open and the leaf comes back.</summary>
        Match,

        /// <summary>The second card did not match: a leaf is spent and both stay up until <see cref="LadybugMatchGame.Conceal"/>.</summary>
        Mismatch,
    }

    /// <summary>A tap's outcome: its kind, the pair's cards, whether it was the golden pair and whether it finished the layout.</summary>
    public readonly struct LadybugFlip
    {
        public LadybugFlip(LadybugFlipKind kind, int first = -1, int second = -1, bool golden = false, bool cleared = false)
        {
            Kind = kind;
            First = first;
            Second = second;
            Golden = golden;
            Cleared = cleared;
        }

        public LadybugFlipKind Kind { get; }

        public int First { get; }

        public int Second { get; }

        public bool Golden { get; }

        /// <summary>Whether this match found the layout's last pair (the game is on the next layout already).</summary>
        public bool Cleared { get; }
    }

    /// <summary>A layout as it stood: its columns, its cards' pictures and states (the one just finished, for its passage).</summary>
    public sealed class LadybugBoard
    {
        public LadybugBoard(int stage, int columns, int rows, LadybugItem[] items, LadybugCardState[] states)
        {
            Stage = stage;
            Columns = columns;
            Rows = rows;
            Items = items;
            States = states;
        }

        public int Stage { get; }

        public int Columns { get; }

        public int Rows { get; }

        public IReadOnlyList<LadybugItem> Items { get; }

        public IReadOnlyList<LadybugCardState> States { get; }

        /// <summary>Its pairs.</summary>
        public int Pairs => Items.Count / 2;
    }

    /// <summary>
    /// Ladybug Match, a mini-game (the owner's pictures and preview of 2026-12-18, "making the mini-game"; the plan's addendum
    /// 02 §3, game 05), engine-free and deterministic: each layout hides its pictures in pairs under leaf cards (picked and
    /// shuffled from its seed, <see cref="Layout"/>). A tap turns a card up (<see cref="Flip"/>): an attempt is two cards; a pair
    /// that matches stays open and costs nothing, one that does not costs a leaf and stays up until it is turned back
    /// (<see cref="Conceal"/>, the page's moment later, or the next tap). An attempt starts only with a leaf in hand (the
    /// addendum's "allow the first turn while there is a leaf, charge after the second"), and its first card stays up when
    /// the page is left. The golden pair (the star) lets the page show the rest for a moment. The last pair found, the next
    /// layout comes on at once (the outcome fixed before the page's passage shows it; <see cref="Previous"/> keeps the one
    /// done). Rewards are shown, not credited.
    /// </summary>
    public sealed class LadybugMatchGame
    {
        /// <summary>The most pairs a layout has (the pictures but the star, and the star).</summary>
        public const int MaxPairs = 16;

        /// <summary>The leaves the game starts with, and how many the prototype's test adds (the empty leaves' card).</summary>
        public const int StartLeaves = 5, TestLeaves = 10;

        private readonly IReadOnlyList<LadybugStage> _stages;
        private LadybugItem[] _items = Array.Empty<LadybugItem>();
        private LadybugCardState[] _states = Array.Empty<LadybugCardState>();

        public LadybugMatchGame(IReadOnlyList<LadybugStage>? stages = null, int stage = 0)
        {
            _stages = stages ?? LadybugStages.All;
            if (_stages.Count == 0)
            {
                throw new ArgumentException("A ladybug game needs a layout.", nameof(stages));
            }

            Leaves = StartLeaves;
            Stage = Math.Max(0, Math.Min(_stages.Count - 1, stage));
            Begin();
        }

        public IReadOnlyList<LadybugStage> Stages => _stages;

        /// <summary>The layout on (0-based); <see cref="StageCount"/> once all are done.</summary>
        public int Stage { get; private set; }

        public int StageCount => _stages.Count;

        public bool Finished => Stage >= _stages.Count;

        /// <summary>The layout on (the last one once all are done).</summary>
        public LadybugStage Current => _stages[Math.Min(Stage, _stages.Count - 1)];

        public int Columns => Current.Columns;

        public int Rows => Current.Rows;

        /// <summary>The most columns and rows of the game's layouts: the page fits a card's size to the biggest, so it is one size in every layout.</summary>
        public int FitColumns
        {
            get
            {
                int most = 1;
                foreach (LadybugStage stage in _stages)
                {
                    most = Math.Max(most, stage.Columns);
                }

                return most;
            }
        }

        public int FitRows
        {
            get
            {
                int most = 1;
                foreach (LadybugStage stage in _stages)
                {
                    most = Math.Max(most, stage.Rows);
                }

                return most;
            }
        }

        public int Leaves { get; private set; }

        /// <summary>The cards' pictures in reading order.</summary>
        public IReadOnlyList<LadybugItem> Items => _items;

        /// <summary>The cards' states in reading order.</summary>
        public IReadOnlyList<LadybugCardState> States => _states;

        /// <summary>The attempt's first card up (−1 when none).</summary>
        public int First { get; private set; } = -1;

        /// <summary>The last attempt's two cards when they did not match and are still up (−1 when none).</summary>
        public (int A, int B) Missed { get; private set; } = (-1, -1);

        /// <summary>The pairs found in this layout.</summary>
        public int Found { get; private set; }

        public int Pairs => _items.Length / 2;

        /// <summary>The layout just done, as it stood when its last pair was found (null before the first).</summary>
        public LadybugBoard? Previous { get; private set; }

        /// <summary>How many attempts did not match in this layout (the leaves spent on it).</summary>
        public int Misses { get; private set; }

        /// <summary>
        /// A tap on card <paramref name="i"/>: a mismatched pair still up turns back first; then the card turns up as the
        /// attempt's first (only with a leaf in hand) or second, the second matching (the pair stays open, nothing spent) or
        /// not (a leaf spent, both up until <see cref="Conceal"/>). Nothing on a card up or found, or once all layouts are done.
        /// </summary>
        public LadybugFlip Flip(int i)
        {
            if (Finished || i < 0 || i >= _items.Length)
            {
                return new LadybugFlip(LadybugFlipKind.Refused);
            }

            if (Missed.A >= 0 && (i == Missed.A || i == Missed.B))
            {
                return new LadybugFlip(LadybugFlipKind.Refused);
            }

            if (_states[i] != LadybugCardState.Down)
            {
                return new LadybugFlip(LadybugFlipKind.Refused);
            }

            if (First < 0 && Leaves <= 0)
            {
                return new LadybugFlip(LadybugFlipKind.Refused);
            }

            Conceal();
            if (First < 0)
            {
                First = i;
                _states[i] = LadybugCardState.Up;
                return new LadybugFlip(LadybugFlipKind.First, i);
            }

            int first = First;
            First = -1;
            if (_items[first] == _items[i])
            {
                _states[first] = LadybugCardState.Found;
                _states[i] = LadybugCardState.Found;
                Found++;
                bool golden = _items[i] == LadybugItem.Star;
                bool cleared = Found == Pairs;
                if (cleared)
                {
                    Previous = new LadybugBoard(Stage, Columns, Rows, (LadybugItem[])_items.Clone(), (LadybugCardState[])_states.Clone());
                    Stage++;
                    if (!Finished)
                    {
                        Begin();
                    }
                }

                return new LadybugFlip(LadybugFlipKind.Match, first, i, golden, cleared);
            }

            _states[i] = LadybugCardState.Up;
            Missed = (first, i);
            Leaves--;
            Misses++;
            return new LadybugFlip(LadybugFlipKind.Mismatch, first, i);
        }

        /// <summary>Turns a mismatched pair back down (the page's moment after the miss, or the next tap).</summary>
        public void Conceal()
        {
            if (Missed.A < 0)
            {
                return;
            }

            _states[Missed.A] = LadybugCardState.Down;
            _states[Missed.B] = LadybugCardState.Down;
            Missed = (-1, -1);
        }

        public void AddLeaves(int n) => Leaves += Math.Max(0, n);

        /// <summary>
        /// The pictures of a layout of <paramref name="pairs"/> pairs from <paramref name="seed"/>: its pictures drawn from the
        /// fifteen (the star only as the golden pair, which then takes one of the places), each twice, shuffled (Fisher–Yates on
        /// xorshift numbers). The same seed gives the same layout on every machine.
        /// </summary>
        public static LadybugItem[] Layout(int pairs, bool golden, uint seed)
        {
            if (pairs < 1 || pairs > MaxPairs)
            {
                throw new ArgumentOutOfRangeException(nameof(pairs));
            }

            uint state = seed == 0 ? 0x9E3779B9u : seed;
            var pool = new List<LadybugItem>();
            foreach (LadybugItem item in (LadybugItem[])Enum.GetValues(typeof(LadybugItem)))
            {
                if (item != LadybugItem.Star)
                {
                    pool.Add(item);
                }
            }

            var chosen = new List<LadybugItem>();
            if (golden)
            {
                chosen.Add(LadybugItem.Star);
            }

            while (chosen.Count < pairs)
            {
                state = Next(state);
                int k = (int)(state % (uint)pool.Count);
                chosen.Add(pool[k]);
                pool.RemoveAt(k);
            }

            var cards = new LadybugItem[pairs * 2];
            for (int i = 0; i < pairs; i++)
            {
                cards[2 * i] = chosen[i];
                cards[(2 * i) + 1] = chosen[i];
            }

            for (int i = cards.Length - 1; i > 0; i--)
            {
                state = Next(state);
                int j = (int)(state % (uint)(i + 1));
                (cards[i], cards[j]) = (cards[j], cards[i]);
            }

            return cards;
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
            LadybugStage stage = Current;
            _items = Layout(stage.Pairs, stage.Golden, stage.Seed);
            _states = new LadybugCardState[_items.Length];
            First = -1;
            Missed = (-1, -1);
            Found = 0;
            Misses = 0;
        }
    }
}
