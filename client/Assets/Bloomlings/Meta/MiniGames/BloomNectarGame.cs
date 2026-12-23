using System;
using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>The ingredients of Bloom's Nectar: the owner's twelve pictures of 2026-12-16.</summary>
    public enum NectarIngredient
    {
        Hibiscus,
        Blueberries,
        Lemon,
        Honeycomb,
        Mint,
        Raspberry,
        Lavender,
        Daisy,
        Coconut,
        Ginger,
        Pomegranate,
        Vanilla,
    }

    /// <summary>How a mixed ingredient compares with the recipe's: in its place, in the recipe elsewhere, or not in it (as Wordle's).</summary>
    public enum NectarMark
    {
        Absent,
        Elsewhere,
        Right,
    }

    /// <summary>
    /// One recipe of the game: its places (<see cref="Slots"/>), the ingredients offered on the tray (<see cref="Kinds"/>),
    /// its seed, how often one ingredient may stand in it (<see cref="Repeats"/>) and its checkpoint's reward.
    /// </summary>
    public sealed class NectarRecipe
    {
        public NectarRecipe(int slots, NectarIngredient[] kinds, uint seed, int repeats, SlingshotStage reward)
        {
            if (slots < 1 || slots > BloomNectarGame.MaxSlots)
            {
                throw new ArgumentOutOfRangeException(nameof(slots));
            }

            if (kinds.Length < 2 || kinds.Length > BloomNectarGame.MaxKinds || repeats < 1 || kinds.Length * repeats < slots)
            {
                throw new ArgumentException("A recipe needs two to six ingredients enough for its places.", nameof(kinds));
            }

            Slots = slots;
            Kinds = kinds;
            Seed = seed;
            Repeats = repeats;
            Reward = reward;
        }

        public int Slots { get; }

        public NectarIngredient[] Kinds { get; }

        public uint Seed { get; }

        /// <summary>The most times one ingredient stands in the recipe.</summary>
        public int Repeats { get; }

        public SlingshotStage Reward { get; }
    }

    /// <summary>One mix: the ingredients in their places and how each compares with the recipe.</summary>
    public sealed class NectarGuess
    {
        public NectarGuess(NectarIngredient[] ingredients, NectarMark[] marks)
        {
            Ingredients = ingredients;
            Marks = marks;
        }

        public IReadOnlyList<NectarIngredient> Ingredients { get; }

        public IReadOnlyList<NectarMark> Marks { get; }

        public bool Solved
        {
            get
            {
                foreach (NectarMark mark in Marks)
                {
                    if (mark != NectarMark.Right)
                    {
                        return false;
                    }
                }

                return true;
            }
        }
    }

    /// <summary>
    /// The recipes in order (the owner's mockup and pictures of 2026-12-16; plan §1.5, "as Wordle": recipes grow from three
    /// places of four ingredients to five of six), each a checkpoint of the bar with its own reward and the chest at the end
    /// (as the other mini-games'). Every ingredient of the owner's twelve stands on some recipe's tray.
    /// </summary>
    public static class NectarRecipes
    {
        public static readonly IReadOnlyList<NectarRecipe> All = new[]
        {
            new NectarRecipe(3, new[] { NectarIngredient.Hibiscus, NectarIngredient.Blueberries, NectarIngredient.Lemon, NectarIngredient.Mint }, 13u, 1, Reward(SlingshotRewardKind.Coins, 50)),
            new NectarRecipe(3, new[] { NectarIngredient.Raspberry, NectarIngredient.Honeycomb, NectarIngredient.Daisy, NectarIngredient.Lavender }, 29u, 1, Reward(SlingshotRewardKind.Booster, 1, "shuffle")),
            new NectarRecipe(4, new[] { NectarIngredient.Hibiscus, NectarIngredient.Blueberries, NectarIngredient.Lemon, NectarIngredient.Honeycomb, NectarIngredient.Mint }, 43u, 2, Reward(SlingshotRewardKind.Coins, 100)),
            new NectarRecipe(4, new[] { NectarIngredient.Coconut, NectarIngredient.Ginger, NectarIngredient.Pomegranate, NectarIngredient.Vanilla, NectarIngredient.Raspberry }, 59u, 2, Reward(SlingshotRewardKind.Booster, 1, "extra_slot")),
            new NectarRecipe(5, new[] { NectarIngredient.Hibiscus, NectarIngredient.Blueberries, NectarIngredient.Lemon, NectarIngredient.Honeycomb, NectarIngredient.Mint }, 71u, 2, Reward(SlingshotRewardKind.CoinRush, 60)),
            new NectarRecipe(5, new[] { NectarIngredient.Lavender, NectarIngredient.Daisy, NectarIngredient.Raspberry, NectarIngredient.Coconut, NectarIngredient.Honeycomb, NectarIngredient.Vanilla }, 83u, 2, Reward(SlingshotRewardKind.Chest, 300).And(Reward(SlingshotRewardKind.Booster, 1, "shuffle"), Reward(SlingshotRewardKind.Booster, 1, "extra_slot"))),
        };

        /// <summary>The rewards of the recipes, in order (the progress bar's checkpoints).</summary>
        public static IReadOnlyList<SlingshotStage> Rewards(IReadOnlyList<NectarRecipe> recipes)
        {
            var rewards = new SlingshotStage[recipes.Count];
            for (int i = 0; i < rewards.Length; i++)
            {
                rewards[i] = recipes[i].Reward;
            }

            return rewards;
        }

        private static SlingshotStage Reward(SlingshotRewardKind kind, int amount, string? booster = null) =>
            new SlingshotStage(Array.Empty<string>(), Array.Empty<string>(), kind, amount, booster);
    }

    /// <summary>
    /// Bloom's Nectar, a weekly mini-game (the owner's mockup and pictures of 2026-12-16; plan §1.5: "the jar hides a recipe,
    /// a few ingredients in their order; the player puts them in the empty places and taps Mix for a drop; each place lights
    /// green, the right ingredient in its place, yellow, in the recipe elsewhere, grey, not in it"), engine-free and
    /// deterministic: each recipe's secret comes from its seed (<see cref="Secret"/>); ingredients go into the row's first empty
    /// place (<see cref="Put"/>), the last one put comes back (<see cref="Undo"/>), and a full row mixes for one drop
    /// (<see cref="Mix"/>), marked as Wordle marks a word (<see cref="Compare"/>). The recipe guessed, the next one comes on
    /// (<see cref="NextRecipe"/>). Drops are counted; none left, nothing mixes (the prototype's test adds more). Rewards are
    /// shown, not credited.
    /// </summary>
    public sealed class BloomNectarGame
    {
        /// <summary>The most places a recipe has, and the most ingredients on its tray.</summary>
        public const int MaxSlots = 5, MaxKinds = 6;

        /// <summary>
        /// The drops the game starts with (drops are to come from won levels, as the other mini-games' tokens), and how many the
        /// prototype's test adds.
        /// </summary>
        public const int StartDrops = 2, TestDrops = 10;

        private readonly IReadOnlyList<NectarRecipe> _recipes;
        private readonly List<NectarGuess> _guesses = new List<NectarGuess>();
        private readonly List<int> _putOrder = new List<int>();
        private NectarIngredient?[] _row = new NectarIngredient?[1];
        private NectarIngredient[] _secret = Array.Empty<NectarIngredient>();

        public BloomNectarGame(IReadOnlyList<NectarRecipe>? recipes = null, int stage = 0)
        {
            _recipes = recipes ?? NectarRecipes.All;
            if (_recipes.Count == 0)
            {
                throw new ArgumentException("A nectar game needs a recipe.", nameof(recipes));
            }

            Drops = StartDrops;
            Stage = Math.Max(0, Math.Min(_recipes.Count - 1, stage));
            Begin();
        }

        public IReadOnlyList<NectarRecipe> Recipes => _recipes;

        /// <summary>The recipe on (0-based); <see cref="StageCount"/> once all are brewed.</summary>
        public int Stage { get; private set; }

        public int StageCount => _recipes.Count;

        public bool Finished => Stage >= _recipes.Count;

        /// <summary>The recipe on (the last one once all are brewed).</summary>
        public NectarRecipe Current => _recipes[Math.Min(Stage, _recipes.Count - 1)];

        public int Slots => Current.Slots;

        public IReadOnlyList<NectarIngredient> Kinds => Current.Kinds;

        /// <summary>The most places and tray ingredients of any of the game's recipes: the page fits its places to them, so they are one size in every recipe.</summary>
        public int FitSlots
        {
            get
            {
                int most = 1;
                foreach (NectarRecipe recipe in _recipes)
                {
                    most = Math.Max(most, recipe.Slots);
                }

                return most;
            }
        }

        public int Drops { get; private set; }

        /// <summary>The mixes of this recipe, in order.</summary>
        public IReadOnlyList<NectarGuess> Guesses => _guesses;

        /// <summary>The row being filled: each place's ingredient, or null while it is empty.</summary>
        public IReadOnlyList<NectarIngredient?> Row => _row;

        /// <summary>How many places of the row are filled.</summary>
        public int Filled
        {
            get
            {
                int n = 0;
                foreach (NectarIngredient? kind in _row)
                {
                    n += kind.HasValue ? 1 : 0;
                }

                return n;
            }
        }

        public bool RowFull => Filled == _row.Length;

        /// <summary>Whether the last mix guessed the recipe.</summary>
        public bool Solved => _guesses.Count > 0 && _guesses[_guesses.Count - 1].Solved;

        /// <summary>The recipe's secret (for the tests and the page's end; never shown before it is guessed).</summary>
        public IReadOnlyList<NectarIngredient> SecretRecipe => _secret;

        /// <summary>
        /// Puts <paramref name="kind"/> in the row's first empty place; nothing when the row is full, the ingredient is not on
        /// the tray, the recipe is guessed or all are brewed. Returns the place, or −1.
        /// </summary>
        public int Put(NectarIngredient kind)
        {
            if (Finished || Solved || Array.IndexOf(Current.Kinds, kind) < 0)
            {
                return -1;
            }

            for (int i = 0; i < _row.Length; i++)
            {
                if (!_row[i].HasValue)
                {
                    _row[i] = kind;
                    _putOrder.Add(i);
                    return i;
                }
            }

            return -1;
        }

        /// <summary>Takes back the ingredient put last; returns its place, or −1 when the row is empty.</summary>
        public int Undo()
        {
            if (_putOrder.Count == 0)
            {
                return -1;
            }

            int slot = _putOrder[_putOrder.Count - 1];
            _putOrder.RemoveAt(_putOrder.Count - 1);
            _row[slot] = null;
            return slot;
        }

        /// <summary>
        /// Mixes the full row for one drop: marks it against the recipe and starts a new row (or ends the recipe once it is
        /// guessed). Nothing when the row is not full, no drop is left, the recipe is guessed or all are brewed.
        /// </summary>
        public NectarGuess? Mix()
        {
            if (Finished || Solved || !RowFull || Drops <= 0)
            {
                return null;
            }

            var ingredients = new NectarIngredient[_row.Length];
            for (int i = 0; i < _row.Length; i++)
            {
                ingredients[i] = _row[i]!.Value;
            }

            var guess = new NectarGuess(ingredients, Compare(_secret, ingredients));
            _guesses.Add(guess);
            Drops--;
            _row = new NectarIngredient?[Current.Slots];
            _putOrder.Clear();
            return guess;
        }

        /// <summary>The next recipe, once this one is guessed.</summary>
        public bool NextRecipe()
        {
            if (!Solved || Finished)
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

        public void AddDrops(int count)
        {
            Drops = Math.Max(0, Drops + Math.Max(0, count));
        }

        /// <summary>
        /// What the mixes so far tell of <paramref name="kind"/> (the tray's hint, as Wordle's keyboard): right somewhere, in the
        /// recipe somewhere, known not in it, or null while it was never mixed.
        /// </summary>
        public NectarMark? Known(NectarIngredient kind)
        {
            NectarMark? best = null;
            foreach (NectarGuess guess in _guesses)
            {
                for (int i = 0; i < guess.Ingredients.Count; i++)
                {
                    if (guess.Ingredients[i] == kind && (!best.HasValue || guess.Marks[i] > best.Value))
                    {
                        best = guess.Marks[i];
                    }
                }
            }

            return best;
        }

        /// <summary>
        /// Wordle's marks of <paramref name="guess"/> against <paramref name="secret"/>: a place with the recipe's ingredient is
        /// right; then, left to right, an ingredient the recipe holds more of than are right or already marked elsewhere is
        /// elsewhere; the rest are absent (so a doubled ingredient lights only as often as the recipe holds it).
        /// </summary>
        public static NectarMark[] Compare(IReadOnlyList<NectarIngredient> secret, IReadOnlyList<NectarIngredient> guess)
        {
            if (secret.Count != guess.Count)
            {
                throw new ArgumentException("A mix has as many places as its recipe.", nameof(guess));
            }

            var marks = new NectarMark[guess.Count];
            var left = new Dictionary<NectarIngredient, int>();
            for (int i = 0; i < guess.Count; i++)
            {
                if (guess[i] == secret[i])
                {
                    marks[i] = NectarMark.Right;
                }
                else
                {
                    left[secret[i]] = (left.TryGetValue(secret[i], out int n) ? n : 0) + 1;
                }
            }

            for (int i = 0; i < guess.Count; i++)
            {
                if (marks[i] == NectarMark.Right)
                {
                    continue;
                }

                if (left.TryGetValue(guess[i], out int n) && n > 0)
                {
                    marks[i] = NectarMark.Elsewhere;
                    left[guess[i]] = n - 1;
                }
            }

            return marks;
        }

        /// <summary>A recipe's secret from its seed (xorshift): each place an ingredient of its tray, none more than its <see cref="NectarRecipe.Repeats"/> times.</summary>
        public static NectarIngredient[] Secret(NectarRecipe recipe)
        {
            uint state = recipe.Seed == 0 ? 0x9E3779B9u : recipe.Seed;
            var secret = new NectarIngredient[recipe.Slots];
            var used = new int[recipe.Kinds.Length];
            for (int i = 0; i < secret.Length; i++)
            {
                int pick;
                do
                {
                    state = Next(state);
                    pick = (int)(state % (uint)recipe.Kinds.Length);
                }
                while (used[pick] >= recipe.Repeats);

                used[pick]++;
                secret[i] = recipe.Kinds[pick];
            }

            return secret;
        }

        private static uint Next(uint s)
        {
            s ^= s << 13;
            s ^= s >> 17;
            s ^= s << 5;
            return s;
        }

        private void Begin()
        {
            _secret = Secret(Current);
            _guesses.Clear();
            _putOrder.Clear();
            _row = new NectarIngredient?[Current.Slots];
        }
    }
}
