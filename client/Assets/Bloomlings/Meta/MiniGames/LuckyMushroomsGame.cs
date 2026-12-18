using System;
using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>What a mushroom of Lucky Mushrooms hides.</summary>
    public enum LuckyFindKind
    {
        /// <summary>Coins (5 to 25) into the basket.</summary>
        Coins,

        /// <summary>A booster's charge into the basket (never multiplied).</summary>
        Booster,

        /// <summary>A crystal multiplying the basket's coins (×2, ×3, ×5).</summary>
        Multiplier,

        /// <summary>A snail: the glade closes at once and the basket is lost.</summary>
        Snail,
    }

    /// <summary>A find under a mushroom: its kind, its amount (the coins, or the multiplier's factor, or 1) and a booster's id.</summary>
    public readonly struct LuckyFind
    {
        public LuckyFind(LuckyFindKind kind, int amount, string? booster = null)
        {
            Kind = kind;
            Amount = amount;
            Booster = booster;
        }

        public LuckyFindKind Kind { get; }

        public int Amount { get; }

        public string? Booster { get; }
    }

    /// <summary>
    /// One glade of Lucky Mushrooms (the plan's addendum 02 §3, game 09): its mushrooms in columns, its snails, the factors of
    /// its crystals and the boosters it hides; the rest of its mushrooms hide coins.
    /// </summary>
    public sealed class LuckyGlade
    {
        public LuckyGlade(int columns, int mushrooms, int snails, int[] multipliers, string[] boosters)
        {
            if (columns < 2 || mushrooms < 4 || snails < 1 || snails + multipliers.Length + boosters.Length >= mushrooms)
            {
                throw new ArgumentException("Not a glade: " + mushrooms + " mushrooms, " + snails + " snails.");
            }

            Columns = columns;
            Mushrooms = mushrooms;
            Snails = snails;
            Multipliers = multipliers;
            Boosters = boosters;
        }

        public int Columns { get; }

        public int Rows => (Mushrooms + Columns - 1) / Columns;

        public int Mushrooms { get; }

        public int Snails { get; }

        public IReadOnlyList<int> Multipliers { get; }

        public IReadOnlyList<string> Boosters { get; }

        /// <summary>How many mushrooms hide coins.</summary>
        public int CoinMushrooms => Mushrooms - Snails - Multipliers.Count - Boosters.Count;
    }

    /// <summary>
    /// The glades in turn (the addendum's HTML: 6, 9, 12 and 16 mushrooms with 1, 1, 2 and 3 snails, crystals of ×2, ×3 and ×5),
    /// round and round: glade n is <see cref="All"/>[n mod 4], laid out from its own number.
    /// </summary>
    public static class LuckyGlades
    {
        public static IReadOnlyList<LuckyGlade> All { get; } = new[]
        {
            new LuckyGlade(3, 6, 1, new[] { 2 }, Array.Empty<string>()),
            new LuckyGlade(3, 9, 1, new[] { 3 }, new[] { "shuffle" }),
            new LuckyGlade(3, 12, 2, new[] { 2, 3 }, new[] { "extra_slot" }),
            new LuckyGlade(4, 16, 3, new[] { 3, 5 }, new[] { "shuffle", "return" }),
        };

        /// <summary>Glade <paramref name="number"/> (0 the first).</summary>
        public static LuckyGlade Of(int number) => All[((number % All.Count) + All.Count) % All.Count];
    }

    /// <summary>Where a glade stands: waiting for its basket, open, saved (taken) or lost to a snail.</summary>
    public enum LuckyState
    {
        Ready,
        Open,
        Saved,
        Lost,
    }

    /// <summary>What a tap on a mushroom did.</summary>
    public enum LuckyPick
    {
        /// <summary>Nothing: the glade is not open, the mushroom is already open, or out of range.</summary>
        Refused,

        /// <summary>A find into the basket; the glade stays open.</summary>
        Found,

        /// <summary>The last safe mushroom: its find in the basket and the basket saved at once.</summary>
        Cleared,

        /// <summary>A snail: the basket lost, the glade closed.</summary>
        Snail,
    }

    /// <summary>
    /// Lucky Mushrooms' rules (the owner's pictures and preview of 2026-12-18; the plan's addendum 02 §3, game 09: "decide how
    /// much loot to take from one glade"), engine-free and deterministic. One basket opens a glade (<see cref="Open"/>); its
    /// mushrooms then open for free (<see cref="Pick"/>): coins, a booster or a crystal go into the basket, a crystal multiplying
    /// its coins (an empty basket's from a base of <see cref="MultiplierBase"/>, the prototype's rule), and a snail closes the
    /// glade and loses the basket. <see cref="Take"/> saves the basket (its coins into the saved coins, its boosters into the
    /// saved boosters) and ends the glade; the last safe mushroom saves it by itself. <see cref="Next"/> lays out the next
    /// glade, waiting for its basket. No points, no quota: what is saved is the reward (shown, not credited, in the prototype).
    /// </summary>
    public sealed class LuckyMushroomsGame
    {
        /// <summary>The baskets to start with, and what a tap on none gives (the prototype's test).</summary>
        public const int StartBaskets = 3, TestBaskets = 10;

        /// <summary>What a crystal multiplies when the basket holds no coin yet (the prototype's rule; addendum 02 §3).</summary>
        public const int MultiplierBase = 5;

        private LuckyFind[] _finds = Array.Empty<LuckyFind>();
        private bool[] _opened = Array.Empty<bool>();
        private readonly List<string> _basketBoosters = new List<string>();

        public LuckyMushroomsGame()
        {
            Baskets = StartBaskets;
            Lay();
        }

        /// <summary>The glade on (0 the first; the glades go round, <see cref="LuckyGlades.Of"/>).</summary>
        public int Number { get; private set; }

        public LuckyGlade Glade => LuckyGlades.Of(Number);

        public LuckyState State { get; private set; }

        public int Baskets { get; private set; }

        /// <summary>The coins and the booster charges saved so far.</summary>
        public int SavedCoins { get; private set; }

        public int SavedBoosters { get; private set; }

        /// <summary>The basket's coins and boosters now (what a snail takes and <see cref="Take"/> saves).</summary>
        public int BasketCoins { get; private set; }

        public IReadOnlyList<string> BasketBoosters => _basketBoosters;

        /// <summary>The basket's coins and booster charges the glade ended with: saved (<see cref="LuckyState.Saved"/>) or lost (<see cref="LuckyState.Lost"/>).</summary>
        public int Outcome { get; private set; }

        public int OutcomeBoosters { get; private set; }

        public IReadOnlyList<LuckyFind> Finds => _finds;

        public IReadOnlyList<bool> Opened => _opened;

        /// <summary>The mushroom the snail came out of (−1 none).</summary>
        public int SnailAt { get; private set; } = -1;

        /// <summary>The mushrooms still closed, and the snails among them (the addendum: "how many snails fall on the closed mushrooms").</summary>
        public int Closed
        {
            get
            {
                int n = 0;
                foreach (bool o in _opened)
                {
                    if (!o)
                    {
                        n++;
                    }
                }

                return n;
            }
        }

        public int SnailsLeft => State == LuckyState.Lost ? 0 : Glade.Snails;

        /// <summary>Whether the basket holds anything (<see cref="Take"/> needs it).</summary>
        public bool HasLoot => BasketCoins > 0 || _basketBoosters.Count > 0;

        /// <summary>Spends a basket on the glade waiting for it; false with none left or a glade already open.</summary>
        public bool Open()
        {
            if (State != LuckyState.Ready || Baskets <= 0)
            {
                return false;
            }

            Baskets--;
            State = LuckyState.Open;
            return true;
        }

        /// <summary>Opens mushroom <paramref name="i"/>: its find into the basket, or the snail.</summary>
        public LuckyPick Pick(int i)
        {
            if (State != LuckyState.Open || i < 0 || i >= _finds.Length || _opened[i])
            {
                return LuckyPick.Refused;
            }

            _opened[i] = true;
            LuckyFind find = _finds[i];
            switch (find.Kind)
            {
                case LuckyFindKind.Snail:
                    SnailAt = i;
                    Outcome = BasketCoins;
                    OutcomeBoosters = _basketBoosters.Count;
                    BasketCoins = 0;
                    _basketBoosters.Clear();
                    State = LuckyState.Lost;
                    return LuckyPick.Snail;
                case LuckyFindKind.Coins:
                    BasketCoins += find.Amount;
                    break;
                case LuckyFindKind.Booster:
                    _basketBoosters.Add(find.Booster ?? "shuffle");
                    break;
                case LuckyFindKind.Multiplier:
                    BasketCoins = (BasketCoins > 0 ? BasketCoins : MultiplierBase) * find.Amount;
                    break;
            }

            if (SafeClosed() == 0)
            {
                Save();
                return LuckyPick.Cleared;
            }

            return LuckyPick.Found;
        }

        /// <summary>Saves the basket and ends the glade; false while it is empty or the glade is not open.</summary>
        public bool Take()
        {
            if (State != LuckyState.Open || !HasLoot)
            {
                return false;
            }

            Save();
            return true;
        }

        /// <summary>After a glade ended, lays out the next one, waiting for its basket.</summary>
        public bool Next()
        {
            if (State != LuckyState.Saved && State != LuckyState.Lost)
            {
                return false;
            }

            Number++;
            Lay();
            return true;
        }

        /// <summary>More baskets (a won level's tokens, the prototype's test button).</summary>
        public void AddBaskets(int count) => Baskets = Math.Max(0, Baskets + count);

        /// <summary>
        /// Glade <paramref name="number"/>'s finds, mushroom by mushroom (reading order), laid out from its number: its snails,
        /// crystals and boosters and coins of 5 to 25 for the rest, shuffled (xorshift).
        /// </summary>
        public static LuckyFind[] Layout(int number)
        {
            LuckyGlade glade = LuckyGlades.Of(number);
            uint s = 0x9E3779B9u ^ (uint)((number + 1) * 2654435761u);
            uint Next()
            {
                s ^= s << 13;
                s ^= s >> 17;
                s ^= s << 5;
                return s;
            }

            for (int i = 0; i < 4; i++)
            {
                Next();
            }

            var finds = new List<LuckyFind>(glade.Mushrooms);
            for (int i = 0; i < glade.Snails; i++)
            {
                finds.Add(new LuckyFind(LuckyFindKind.Snail, 0));
            }

            foreach (int m in glade.Multipliers)
            {
                finds.Add(new LuckyFind(LuckyFindKind.Multiplier, m));
            }

            foreach (string b in glade.Boosters)
            {
                finds.Add(new LuckyFind(LuckyFindKind.Booster, 1, b));
            }

            for (int i = 0; i < glade.CoinMushrooms; i++)
            {
                finds.Add(new LuckyFind(LuckyFindKind.Coins, 5 * (1 + (int)(Next() % 5))));
            }

            LuckyFind[] all = finds.ToArray();
            for (int i = all.Length - 1; i > 0; i--)
            {
                int j = (int)(Next() % (uint)(i + 1));
                (all[i], all[j]) = (all[j], all[i]);
            }

            return all;
        }

        /// <summary>
        /// What glade <paramref name="number"/> holds besides its snails, as the walls' sign shows it ahead (the owner's word of
        /// 2026-12-18: "only icons, ×1, ×2 or the coins' amount"): all its coins as one find with their total, each kind of booster
        /// with its count, then each crystal with its factor, smallest first.
        /// </summary>
        public static IReadOnlyList<LuckyFind> Loot(int number)
        {
            LuckyFind[] finds = Layout(number);
            var loot = new List<LuckyFind>();
            int coins = 0;
            foreach (LuckyFind f in finds)
            {
                if (f.Kind == LuckyFindKind.Coins)
                {
                    coins += f.Amount;
                }
            }

            if (coins > 0)
            {
                loot.Add(new LuckyFind(LuckyFindKind.Coins, coins));
            }

            var boosters = new List<string>();
            foreach (LuckyFind f in finds)
            {
                if (f.Kind == LuckyFindKind.Booster && !boosters.Contains(f.Booster ?? "shuffle"))
                {
                    boosters.Add(f.Booster ?? "shuffle");
                }
            }

            foreach (string id in boosters)
            {
                int n = 0;
                foreach (LuckyFind f in finds)
                {
                    if (f.Kind == LuckyFindKind.Booster && (f.Booster ?? "shuffle") == id)
                    {
                        n++;
                    }
                }

                loot.Add(new LuckyFind(LuckyFindKind.Booster, n, id));
            }

            var factors = new List<int>(LuckyGlades.Of(number).Multipliers);
            factors.Sort();
            foreach (int m in factors)
            {
                loot.Add(new LuckyFind(LuckyFindKind.Multiplier, m));
            }

            return loot;
        }

        private int SafeClosed()
        {
            int n = 0;
            for (int i = 0; i < _finds.Length; i++)
            {
                if (!_opened[i] && _finds[i].Kind != LuckyFindKind.Snail)
                {
                    n++;
                }
            }

            return n;
        }

        private void Save()
        {
            Outcome = BasketCoins;
            OutcomeBoosters = _basketBoosters.Count;
            SavedCoins += BasketCoins;
            SavedBoosters += _basketBoosters.Count;
            BasketCoins = 0;
            _basketBoosters.Clear();
            State = LuckyState.Saved;
        }

        private void Lay()
        {
            _finds = Layout(Number);
            _opened = new bool[_finds.Length];
            BasketCoins = 0;
            _basketBoosters.Clear();
            Outcome = 0;
            OutcomeBoosters = 0;
            SnailAt = -1;
            State = LuckyState.Ready;
        }
    }
}
