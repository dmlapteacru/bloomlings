using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Client.Services.Save;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>A chest's tier, set by its place on the route (Small, Medium, Grand), never by the region's look.</summary>
    public enum TreasureChestTier
    {
        Small,
        Medium,
        Grand,
    }

    /// <summary>
    /// What a cell, a fork's cell or a chest gives (the config's reward objects): coins, dice (the game's own, added at once),
    /// and the four boosters' charges.
    /// </summary>
    public readonly struct TreasurePrize : IEquatable<TreasurePrize>
    {
        public TreasurePrize(int coins, int dice, int back, int shuffle, int extraSlot, int bloomBurst)
        {
            Coins = coins;
            Dice = dice;
            Return = back;
            Shuffle = shuffle;
            ExtraSlot = extraSlot;
            BloomBurst = bloomBurst;
        }

        public int Coins { get; }

        public int Dice { get; }

        public int Return { get; }

        public int Shuffle { get; }

        public int ExtraSlot { get; }

        public int BloomBurst { get; }

        /// <summary>A prize in the config's order: coin, die, return, shuffle, extraSlot, bloomBurst.</summary>
        public static TreasurePrize Of(int coins, int dice, int back, int shuffle, int extraSlot, int bloomBurst) =>
            new TreasurePrize(coins, dice, back, shuffle, extraSlot, bloomBurst);

        public bool IsEmpty => Coins == 0 && Dice == 0 && !HasBoosters;

        public bool HasBoosters => Return != 0 || Shuffle != 0 || ExtraSlot != 0 || BloomBurst != 0;

        /// <summary>The booster charges for the save's grant (null with none).</summary>
        public BoosterGrant? Boosters => HasBoosters ? new BoosterGrant(ExtraSlot, Shuffle, Return, BloomBurst) : null;

        public static TreasurePrize operator +(TreasurePrize a, TreasurePrize b) =>
            new TreasurePrize(a.Coins + b.Coins, a.Dice + b.Dice, a.Return + b.Return, a.Shuffle + b.Shuffle, a.ExtraSlot + b.ExtraSlot, a.BloomBurst + b.BloomBurst);

        /// <summary>Each reward's larger amount.</summary>
        public static TreasurePrize Max(TreasurePrize a, TreasurePrize b) => new TreasurePrize(Math.Max(a.Coins, b.Coins), Math.Max(a.Dice, b.Dice),
            Math.Max(a.Return, b.Return), Math.Max(a.Shuffle, b.Shuffle), Math.Max(a.ExtraSlot, b.ExtraSlot), Math.Max(a.BloomBurst, b.BloomBurst));

        /// <summary>Whether no reward is above <paramref name="limits"/>'.</summary>
        public bool Within(TreasurePrize limits) => Coins <= limits.Coins && Dice <= limits.Dice && Return <= limits.Return
            && Shuffle <= limits.Shuffle && ExtraSlot <= limits.ExtraSlot && BloomBurst <= limits.BloomBurst;

        /// <summary>The booster ids of the game's icons (<c>return</c>, <c>shuffle</c>, <c>extra_slot</c>, <c>bloom_burst</c>) this prize holds, with their counts.</summary>
        public int BoosterCount(string id) => id switch
        {
            "return" => Return,
            "shuffle" => Shuffle,
            "extra_slot" => ExtraSlot,
            "bloom_burst" => BloomBurst,
            _ => 0,
        };

        /// <summary>The game's booster ids, in the order a prize lists them.</summary>
        public static readonly string[] BoosterIds = { "return", "shuffle", "extra_slot", "bloom_burst" };

        public bool Equals(TreasurePrize other) => Coins == other.Coins && Dice == other.Dice && Return == other.Return && Shuffle == other.Shuffle
            && ExtraSlot == other.ExtraSlot && BloomBurst == other.BloomBurst;

        public override bool Equals(object? obj) => obj is TreasurePrize other && Equals(other);

        public override int GetHashCode() => (Coins * 397) ^ (Dice * 31) ^ (Return * 7) ^ (Shuffle * 11) ^ (ExtraSlot * 13) ^ (BloomBurst * 17);
    }

    /// <summary>A region of the config: its id (its look: sea, island, mini), its title, and the route slot it stands for.</summary>
    public sealed class TreasureRegion
    {
        public TreasureRegion(string id, string title, int steps, TreasureChestTier chest, string[] decor)
        {
            Id = id;
            Title = title;
            Steps = steps;
            Chest = chest;
            Decor = decor;
        }

        public string Id { get; }

        public string Title { get; }

        public int Steps { get; }

        public TreasureChestTier Chest { get; }

        public IReadOnlyList<string> Decor { get; }
    }

    /// <summary>A fork: after <see cref="After"/>, two cells to the left and two to the right (the same length), then they merge.</summary>
    public sealed class TreasureFork
    {
        public TreasureFork(int after, TreasurePrize[] left, TreasurePrize[] right)
        {
            if (left.Length != right.Length || left.Length < 1)
            {
                throw new ArgumentException("A fork's branches must be of one length.");
            }

            After = after;
            Left = left;
            Right = right;
        }

        public int After { get; }

        public IReadOnlyList<TreasurePrize> Left { get; }

        public IReadOnlyList<TreasurePrize> Right { get; }

        public int Length => Left.Count;

        /// <summary>The cell where the branches merge.</summary>
        public int Merge => After + Length + 1;

        /// <summary>Whether <paramref name="step"/> is one of the branches' cells.</summary>
        public bool Holds(int step) => step > After && step < Merge;
    }

    /// <summary>A cell with a prize.</summary>
    public readonly struct TreasureCell
    {
        public TreasureCell(int step, TreasurePrize prize)
        {
            Step = step;
            Prize = prize;
        }

        public int Step { get; }

        public TreasurePrize Prize { get; }
    }

    /// <summary>A fork's chosen branch.</summary>
    public enum TreasureBranch
    {
        None,
        Left,
        Right,
    }

    /// <summary>A route slot of the run: its region's look, its chest tier (by position), where it starts and its chest's step.</summary>
    public sealed class TreasureStage
    {
        public TreasureStage(int index, TreasureRegion region, TreasureChestTier tier, int start, int end)
        {
            Index = index;
            Region = region;
            Tier = tier;
            Start = start;
            End = end;
        }

        public int Index { get; }

        /// <summary>The region whose look this slot wears (the rotation's).</summary>
        public TreasureRegion Region { get; }

        public TreasureChestTier Tier { get; }

        /// <summary>The step before its first cell (0 or the last chest's) and its chest's step.</summary>
        public int Start { get; }

        public int End { get; }

        public int Length => End - Start;
    }

    /// <summary>
    /// The run's route (the brief's §8: the expedition, its theme and its schedule apart): the route slots in order, each with the
    /// steps and the chest tier of its position, wearing the region its rotation puts there; the chests at the sums of the steps
    /// (never fixed 20 / 40 / 60), the forks and the cells' prizes. Engine-free.
    /// </summary>
    public sealed class TreasureExpedition
    {
        private readonly TreasureStage[] _stages;
        private readonly Dictionary<int, TreasurePrize> _cells = new Dictionary<int, TreasurePrize>();

        /// <summary>The route with the regions in <paramref name="order"/> (indices into the config's regions; null: their first order).</summary>
        public TreasureExpedition(IReadOnlyList<int>? order = null)
        {
            TreasureRegion[] regions = TreasureTrailConfig.Regions;
            int n = regions.Length;
            Order = new int[n];
            for (int i = 0; i < n; i++)
            {
                Order[i] = order != null && order.Count == n ? order[i] : i;
            }

            var seen = new bool[n];
            foreach (int i in Order)
            {
                if (i < 0 || i >= n || seen[i])
                {
                    throw new ArgumentException("Not an order of the regions.", nameof(order));
                }

                seen[i] = true;
            }

            _stages = new TreasureStage[n];
            int start = 0;
            for (int k = 0; k < n; k++)
            {
                // The slot keeps its position's length and tier (Small → Medium → Grand); only the region's look moves.
                _stages[k] = new TreasureStage(k, regions[Order[k]], regions[k].Chest, start, start + regions[k].Steps);
                start += regions[k].Steps;
            }

            Total = start;
            foreach (TreasureCell cell in TreasureTrailConfig.Cells)
            {
                _cells[cell.Step] = cell.Prize;
            }

            Forks = TreasureTrailConfig.Forks;
        }

        /// <summary>The six orders of three regions (Rotation.html's), the first the config's own.</summary>
        public static IReadOnlyList<int[]> Orders { get; } = new[] { new[] { 0, 1, 2 }, new[] { 0, 2, 1 }, new[] { 1, 0, 2 }, new[] { 1, 2, 0 }, new[] { 2, 0, 1 }, new[] { 2, 1, 0 } };

        public int[] Order { get; }

        public IReadOnlyList<TreasureStage> Stages => _stages;

        public IReadOnlyList<TreasureFork> Forks { get; }

        /// <summary>The route's length: the last chest's step.</summary>
        public int Total { get; }

        /// <summary>The slot <paramref name="step"/> belongs to: a chest's step to the slot it ends.</summary>
        public int StageOf(int step)
        {
            for (int k = 0; k < _stages.Length; k++)
            {
                if (step <= _stages[k].End)
                {
                    return k;
                }
            }

            return _stages.Length - 1;
        }

        /// <summary>The slot whose look shows at <paramref name="step"/>: past a chest, the next one (a chest's own step still its slot's).</summary>
        public int ShownStage(int step, bool chestClaimed) =>
            ChestAt(step) is int k && chestClaimed && k < _stages.Length - 1 ? k + 1 : StageOf(step);

        /// <summary>The slot whose chest stands at <paramref name="step"/>, or null.</summary>
        public int? ChestAt(int step)
        {
            for (int k = 0; k < _stages.Length; k++)
            {
                if (_stages[k].End == step)
                {
                    return k;
                }
            }

            return null;
        }

        /// <summary>The fork that turns after <paramref name="step"/>, or null.</summary>
        public TreasureFork? ForkAfter(int step)
        {
            foreach (TreasureFork fork in Forks)
            {
                if (fork.After == step)
                {
                    return fork;
                }
            }

            return null;
        }

        /// <summary>The fork whose branches hold <paramref name="step"/> (its index), or −1.</summary>
        public int ForkHolding(int step)
        {
            for (int i = 0; i < Forks.Count; i++)
            {
                if (Forks[i].Holds(step))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>The index of <paramref name="fork"/> in <see cref="Forks"/>.</summary>
        public int IndexOf(TreasureFork fork)
        {
            for (int i = 0; i < Forks.Count; i++)
            {
                if (ReferenceEquals(Forks[i], fork))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// What the cell <paramref name="step"/> gives on <paramref name="branch"/> (a fork's cell: its branch's; a chest's step and a
        /// cell without a prize: nothing).
        /// </summary>
        public TreasurePrize CellPrize(int step, TreasureBranch branch)
        {
            if (ChestAt(step) != null)
            {
                return default;
            }

            int f = ForkHolding(step);
            if (f >= 0)
            {
                TreasureFork fork = Forks[f];
                int i = step - fork.After - 1;
                return branch == TreasureBranch.Left ? fork.Left[i] : branch == TreasureBranch.Right ? fork.Right[i] : default;
            }

            return _cells.TryGetValue(step, out TreasurePrize prize) ? prize : default;
        }

        /// <summary>The chest of slot <paramref name="stage"/>.</summary>
        public TreasurePrize ChestPrize(int stage) => _stages[stage].Tier switch
        {
            TreasureChestTier.Small => TreasureTrailConfig.SmallChest,
            TreasureChestTier.Medium => TreasureTrailConfig.MediumChest,
            _ => TreasureTrailConfig.GrandChest,
        };

        /// <summary>
        /// The most of each reward any path can give (the brief's §6: "check every allowed path before the start; the two branches
        /// of a fork are never both the player's"): every cell, each fork's richer branch reward by reward, and the chests.
        /// </summary>
        public TreasurePrize MaxRewards()
        {
            TreasurePrize sum = default;
            for (int step = 1; step <= Total; step++)
            {
                if (ForkHolding(step) < 0)
                {
                    sum += CellPrize(step, TreasureBranch.None);
                }
            }

            foreach (TreasureFork fork in Forks)
            {
                TreasurePrize left = default, right = default;
                for (int i = 0; i < fork.Length; i++)
                {
                    left += fork.Left[i];
                    right += fork.Right[i];
                }

                sum += TreasurePrize.Max(left, right);
            }

            for (int k = 0; k < _stages.Length; k++)
            {
                sum += ChestPrize(k);
            }

            return sum;
        }
    }

    /// <summary>Where the run stands between taps.</summary>
    public enum TreasurePhase
    {
        /// <summary>Waiting for Roll.</summary>
        Idle,

        /// <summary>A roll's steps left to hop (<see cref="TreasureTrailGame.Remaining"/>).</summary>
        Moving,

        /// <summary>At an unchosen fork: the choice opens before the next hop.</summary>
        Choice,

        /// <summary>At a region's chest: waiting for its Claim.</summary>
        Chest,

        /// <summary>The final chest claimed: the expedition is over.</summary>
        Finished,
    }

    /// <summary>What a prize came from (a credit key's source kind).</summary>
    public enum TreasureSource
    {
        Cell,
        Fork,
        Chest,
    }

    /// <summary>A prize the run gave: where (its source, step and branch) and what.</summary>
    public readonly struct TreasureEarned
    {
        public TreasureEarned(TreasureSource source, int step, TreasureBranch branch, TreasurePrize prize)
        {
            Source = source;
            Step = step;
            Branch = branch;
            Prize = prize;
        }

        public TreasureSource Source { get; }

        public int Step { get; }

        public TreasureBranch Branch { get; }

        public TreasurePrize Prize { get; }

        /// <summary>Its part of a credit key: <c>cell/11/-</c>, <c>fork/9/R</c>, <c>chest/20/-</c>.</summary>
        public string Id => (Source == TreasureSource.Cell ? "cell" : Source == TreasureSource.Fork ? "fork" : "chest") + "/"
            + Step.ToString(CultureInfo.InvariantCulture) + "/" + TreasureTrailGame.BranchLetter(Branch);
    }

    /// <summary>What one hop did.</summary>
    public enum TreasureHop
    {
        /// <summary>Nothing: no roll's steps to hop, or a choice or a chest waits.</summary>
        Refused,

        /// <summary>On a cell, steps still left (a fork ahead may now wait for its choice, <see cref="TreasurePhase.Choice"/>).</summary>
        Moved,

        /// <summary>The roll's last step: the cell's prize paid (if it has one), waiting for the next Roll.</summary>
        Landed,

        /// <summary>A region's chest: it waits for its Claim, the roll's steps kept.</summary>
        Chest,
    }

    /// <summary>
    /// Treasure Trail's rules (the owner's pack "Treasure Trail · Pirate Adventure V5 Light" of 2026-12-19, its brief §1, §2 and
    /// §6), engine-free and deterministic: one expedition of three regions (<see cref="TreasureExpedition"/>). A Roll spends a
    /// die and throws 1–4, equally likely, from the run's seed and the roll's number; the die and the result are saved before
    /// the first hop. Twig hops cell by cell (<see cref="Hop"/>); a cell pays only where he stops, and only if it has a prize. He
    /// stops at every region's chest (<see cref="TreasurePhase.Chest"/>); its Claim pays it, and the roll's remaining steps go on
    /// with no new die, but at the last chest, where they are lost and the expedition ends. At a fork the choice opens before the
    /// next hop (even inside a roll; on the fork itself at once): left coins, right boosters, two cells each, then they merge, the
    /// other branch closed for the run. Every prize is earned once (<see cref="Earned"/>, keyed by its source, step and branch);
    /// dice found go into the stock at once, the rest the host credits once under its key (<see cref="RewardKey"/>). A finished
    /// run takes no dice. Its state is written whole (<see cref="Format"/>, <see cref="Parse"/>), restored mid-roll, at a fork or
    /// before a Claim.
    /// </summary>
    public sealed class TreasureTrailGame
    {
        /// <summary>The dice to start with, and what a tap on none gives (the prototype's test).</summary>
        public const int StartDice = 3, TestDice = 10;

        private readonly TreasureBranch[] _branches;
        private readonly bool[] _chests;
        private readonly List<TreasureEarned> _earned = new List<TreasureEarned>();

        public TreasureTrailGame(string runId, ulong seed, IReadOnlyList<int>? order = null, long endsUtcTicks = 0)
        {
            RunId = runId;
            Seed = seed;
            Expedition = new TreasureExpedition(order);
            EndsUtcTicks = endsUtcTicks;
            _branches = new TreasureBranch[Expedition.Forks.Count];
            _chests = new bool[Expedition.Stages.Count];
            Dice = StartDice;
        }

        public string RunId { get; }

        public ulong Seed { get; }

        public TreasureExpedition Expedition { get; }

        /// <summary>When the run's window ends (UTC ticks; 0: never). New rolls stop then; a roll already made finishes.</summary>
        public long EndsUtcTicks { get; }

        /// <summary>Twig's step: 0 the empty platform before the first cell.</summary>
        public int Position { get; private set; }

        public int Dice { get; private set; }

        /// <summary>The rolls made (the next roll's number) and the last one's value.</summary>
        public int Rolls { get; private set; }

        public int Roll { get; private set; }

        /// <summary>The last roll's steps still to hop.</summary>
        public int Remaining { get; private set; }

        public TreasurePhase Phase { get; private set; }

        /// <summary>A forced next roll (the tests' and the preview's, as the owner's demo's fixed face), or 0.</summary>
        public int ForceNext { get; set; }

        public IReadOnlyList<TreasureBranch> Branches => _branches;

        public IReadOnlyList<bool> ChestsClaimed => _chests;

        /// <summary>Every prize given, in order.</summary>
        public IReadOnlyList<TreasureEarned> Earned => _earned;

        public bool Finished => Phase == TreasurePhase.Finished;

        /// <summary>The slot Twig is in (a chest's step: its slot until it is claimed, then the next one's look shows).</summary>
        public int Stage => Expedition.StageOf(Position);

        /// <summary>The fork waiting for its choice (<see cref="TreasurePhase.Choice"/>), or null.</summary>
        public TreasureFork? PendingFork => Phase == TreasurePhase.Choice ? Expedition.ForkAfter(Position) : null;

        /// <summary>Whether the run's window is over at <paramref name="utcNow"/>.</summary>
        public bool Expired(DateTime utcNow) => EndsUtcTicks > 0 && utcNow.Ticks >= EndsUtcTicks;

        /// <summary>Whether a Roll may be made now: waiting, a die left, the window open.</summary>
        public bool CanRoll(DateTime utcNow) => Phase == TreasurePhase.Idle && Dice > 0 && !Expired(utcNow);

        /// <summary>The branch taken at <paramref name="fork"/>'s cells.</summary>
        public TreasureBranch BranchOf(int fork) => fork >= 0 && fork < _branches.Length ? _branches[fork] : TreasureBranch.None;

        /// <summary>The branch Twig is on at <paramref name="step"/> (none off the forks).</summary>
        public TreasureBranch BranchAt(int step) => BranchOf(Expedition.ForkHolding(step));

        /// <summary>The roll number <paramref name="index"/>'s value from <paramref name="seed"/>: 1–4, equally likely (SplitMix64).</summary>
        public static int Value(ulong seed, int index)
        {
            ulong z = seed + (0x9E3779B97F4A7C15UL * (ulong)(index + 1));
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            z ^= z >> 31;
            int[] faces = TreasureTrailConfig.Faces;
            return faces[(int)(z % (ulong)faces.Length)];
        }

        /// <summary>
        /// Spends a die and throws it: the value and the steps to hop, saved together before the first hop (the host writes the
        /// state at once). False while a roll, a choice or a chest is pending, with no die, or after the window.
        /// </summary>
        public bool RollDie(DateTime utcNow)
        {
            if (!CanRoll(utcNow))
            {
                return false;
            }

            int value = ForceNext >= 1 && ForceNext <= 4 ? ForceNext : Value(Seed, Rolls);
            ForceNext = 0;
            Dice--;
            Rolls++;
            Roll = value;
            Remaining = value;
            Phase = TreasurePhase.Moving;
            OpenChoice();
            return true;
        }

        /// <summary>
        /// One hop of the roll: to the next cell (on a fork's cells along the chosen branch). On a region's chest it stops for its
        /// Claim; on the roll's last step the cell pays (once); on an unchosen fork the choice opens before the next hop.
        /// </summary>
        public TreasureHop Hop()
        {
            if (Phase != TreasurePhase.Moving || Remaining <= 0)
            {
                return TreasureHop.Refused;
            }

            Position++;
            Remaining--;
            if (Expedition.ChestAt(Position) != null)
            {
                Phase = TreasurePhase.Chest;
                return TreasureHop.Chest;
            }

            if (Remaining == 0)
            {
                Pay();
                Phase = TreasurePhase.Idle;
                OpenChoice();
                return TreasureHop.Landed;
            }

            OpenChoice();
            return TreasureHop.Moved;
        }

        /// <summary>Takes a branch at the fork waiting for it; the roll's steps go on (or Twig waits for the next Roll).</summary>
        public bool Choose(TreasureBranch branch)
        {
            TreasureFork? fork = PendingFork;
            if (fork == null || branch == TreasureBranch.None)
            {
                return false;
            }

            _branches[Expedition.IndexOf(fork)] = branch;
            Phase = Remaining > 0 ? TreasurePhase.Moving : TreasurePhase.Idle;
            return true;
        }

        /// <summary>
        /// The chest Twig stands at, claimed: its prize earned once; the roll's remaining steps go on with no new die, but at the
        /// last chest, which ends the expedition (the rest lost). Null when no chest waits.
        /// </summary>
        public TreasureEarned? Claim()
        {
            if (Phase != TreasurePhase.Chest || Expedition.ChestAt(Position) is not int stage)
            {
                return null;
            }

            _chests[stage] = true;
            var earned = new TreasureEarned(TreasureSource.Chest, Position, TreasureBranch.None, Expedition.ChestPrize(stage));
            _earned.Add(earned);
            if (stage == Expedition.Stages.Count - 1)
            {
                Remaining = 0;
                Phase = TreasurePhase.Finished;
                return earned;
            }

            Phase = Remaining > 0 ? TreasurePhase.Moving : TreasurePhase.Idle;
            OpenChoice();
            return earned;
        }

        /// <summary>The prize the cell <paramref name="step"/> shows (on its own branch for a fork's cell).</summary>
        public TreasurePrize PrizeAt(int step, TreasureBranch branch) => Expedition.CellPrize(step, branch);

        /// <summary>Whether the prize of a source was given.</summary>
        public bool HasEarned(TreasureSource source, int step, TreasureBranch branch)
        {
            foreach (TreasureEarned e in _earned)
            {
                if (e.Source == source && e.Step == step && e.Branch == branch)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>More dice (a won level's, the prototype's test); none once the expedition is over.</summary>
        public void AddDice(int count)
        {
            if (!Finished)
            {
                Dice = Math.Max(0, Dice + count);
            }
        }

        /// <summary>
        /// A prize's credit key (the brief's §6: "playerId / runId / sourceKind / step / branch"; the chest's independent of taps and
        /// attempts): <c>treasure/&lt;player&gt;/&lt;run&gt;/chest/20/-</c>.
        /// </summary>
        public static string RewardKey(string playerId, string runId, TreasureEarned earned) => "treasure/" + playerId + "/" + runId + "/" + earned.Id;

        /// <summary>The reward id the ledger records for a prize.</summary>
        public static string RewardId(TreasureEarned earned) => "treasure." + earned.Id.Replace('/', '.');

        public static string BranchLetter(TreasureBranch branch) => branch == TreasureBranch.Left ? "L" : branch == TreasureBranch.Right ? "R" : "-";

        private static TreasureBranch BranchOfLetter(string letter) => letter == "L" ? TreasureBranch.Left : letter == "R" ? TreasureBranch.Right : TreasureBranch.None;

        /// <summary>Pays the cell Twig stopped on, once: its dice into the stock at once, the rest earned for the host's credit.</summary>
        private void Pay()
        {
            int f = Expedition.ForkHolding(Position);
            TreasureBranch branch = f >= 0 ? _branches[f] : TreasureBranch.None;
            TreasurePrize prize = Expedition.CellPrize(Position, branch);
            TreasureSource source = f >= 0 ? TreasureSource.Fork : TreasureSource.Cell;
            if (prize.IsEmpty || HasEarned(source, Position, branch))
            {
                return;
            }

            _earned.Add(new TreasureEarned(source, Position, branch, prize));
            Dice += prize.Dice;
        }

        /// <summary>At an unchosen fork with the expedition going on, the choice opens.</summary>
        private void OpenChoice()
        {
            if ((Phase == TreasurePhase.Moving || Phase == TreasurePhase.Idle) && Expedition.ForkAfter(Position) is TreasureFork fork
                && _branches[Expedition.IndexOf(fork)] == TreasureBranch.None)
            {
                Phase = TreasurePhase.Choice;
            }
        }

        // ---- The state written whole ---------------------------------------------------------------------------------------

        /// <summary>The state as lines (<c>key=value</c>): the run, its seed, order and window, Twig's step, the dice, the rolls and the roll in hand with its phase, the branches, the chests and every prize given.</summary>
        public IReadOnlyList<string> Format()
        {
            var earned = new List<string>(_earned.Count);
            foreach (TreasureEarned e in _earned)
            {
                earned.Add(e.Id);
            }

            var branches = new string[_branches.Length];
            for (int i = 0; i < _branches.Length; i++)
            {
                branches[i] = BranchLetter(_branches[i]);
            }

            var chests = new string[_chests.Length];
            for (int i = 0; i < _chests.Length; i++)
            {
                chests[i] = _chests[i] ? "1" : "0";
            }

            string I(long v) => v.ToString(CultureInfo.InvariantCulture);
            return new[]
            {
                "run=" + RunId,
                "seed=" + Seed.ToString(CultureInfo.InvariantCulture),
                "order=" + string.Join(",", Array.ConvertAll(Expedition.Order, o => o.ToString(CultureInfo.InvariantCulture))),
                "ends=" + I(EndsUtcTicks),
                "position=" + I(Position),
                "dice=" + I(Dice),
                "rolls=" + I(Rolls),
                "roll=" + I(Roll),
                "remaining=" + I(Remaining),
                "phase=" + Phase,
                "branches=" + string.Join(",", branches),
                "chests=" + string.Join(",", chests),
                "earned=" + string.Join(";", earned),
            };
        }

        /// <summary>A state written by <see cref="Format"/>, or null when the lines hold none or something in them does not fit the route.</summary>
        public static TreasureTrailGame? Parse(IReadOnlyList<string>? lines)
        {
            if (lines == null)
            {
                return null;
            }

            var map = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (string line in lines)
            {
                int eq = line.IndexOf('=');
                if (eq > 0)
                {
                    map[line.Substring(0, eq)] = line.Substring(eq + 1);
                }
            }

            try
            {
                if (!map.TryGetValue("run", out string? run) || run.Length == 0)
                {
                    return null;
                }

                int[] order = Array.ConvertAll(map["order"].Split(','), s => int.Parse(s, CultureInfo.InvariantCulture));
                var game = new TreasureTrailGame(run, ulong.Parse(map["seed"], CultureInfo.InvariantCulture), order, long.Parse(map["ends"], CultureInfo.InvariantCulture));
                int Int(string key) => int.Parse(map[key], CultureInfo.InvariantCulture);
                game.Position = Int("position");
                game.Dice = Int("dice");
                game.Rolls = Int("rolls");
                game.Roll = Int("roll");
                game.Remaining = Int("remaining");
                game.Phase = (TreasurePhase)Enum.Parse(typeof(TreasurePhase), map["phase"]);
                string[] branches = map["branches"].Split(',');
                string[] chests = map["chests"].Split(',');
                if (branches.Length != game._branches.Length || chests.Length != game._chests.Length || game.Position < 0 || game.Position > game.Expedition.Total
                    || game.Dice < 0 || game.Remaining < 0 || game.Remaining > 4)
                {
                    return null;
                }

                for (int i = 0; i < branches.Length; i++)
                {
                    game._branches[i] = BranchOfLetter(branches[i]);
                }

                for (int i = 0; i < chests.Length; i++)
                {
                    game._chests[i] = chests[i] == "1";
                }

                foreach (string id in map["earned"].Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    string[] parts = id.Split('/');
                    if (parts.Length != 3)
                    {
                        return null;
                    }

                    TreasureSource source = parts[0] == "chest" ? TreasureSource.Chest : parts[0] == "fork" ? TreasureSource.Fork : TreasureSource.Cell;
                    int step = int.Parse(parts[1], CultureInfo.InvariantCulture);
                    TreasureBranch branch = BranchOfLetter(parts[2]);
                    TreasurePrize prize = source == TreasureSource.Chest && game.Expedition.ChestAt(step) is int k
                        ? game.Expedition.ChestPrize(k)
                        : game.Expedition.CellPrize(step, branch);
                    game._earned.Add(new TreasureEarned(source, step, branch, prize));
                }

                return game;
            }
            catch (Exception e) when (e is FormatException || e is OverflowException || e is KeyNotFoundException || e is ArgumentException)
            {
                return null;
            }
        }
    }
}
