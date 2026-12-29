using System;
using System.Collections.Generic;

namespace Bloomlings.Core.Rounds
{
    /// <summary>The kind of a player action on a round level.</summary>
    public enum RoundActionType
    {
        Tap,
        Bridge,

        /// <summary>Choosing an exit of the water channel (rules 17 §8 «Drop Водный канал», 2026-11-05).</summary>
        Channel,

        /// <summary>Planting a ripe seed's capsule in one of its two columns (rules 17 §8 «Bloom Семечко», 2026-12-28).</summary>
        Plant,
    }

    /// <summary>
    /// A player action of the round rules: a tap on a pod (for a link, any member launches the whole link; legal moves
    /// name its first member), building the Sprig bridge at one of its sites, choosing an exit of the Drop water channel, or
    /// planting the capsule of a ripe seed in a column.
    /// </summary>
    public readonly struct RoundAction : IEquatable<RoundAction>
    {
        private RoundAction(RoundActionType type, int value, int seed = -1)
        {
            Type = type;
            Value = value;
            Seed = seed;
        }

        public RoundActionType Type { get; }

        /// <summary>The pod of a tap, the site index of a bridge, the exit index of a channel choice or the column of a planting.</summary>
        public int Value { get; }

        /// <summary>The seed of a planting, else -1.</summary>
        public int Seed { get; }

        public int Pod => Type == RoundActionType.Tap ? Value : -1;

        public int Choice => Type == RoundActionType.Bridge ? Value : -1;

        /// <summary>The exit of a channel choice, else -1.</summary>
        public int Exit => Type == RoundActionType.Channel ? Value : -1;

        /// <summary>The column of a planting, else -1.</summary>
        public int Column => Type == RoundActionType.Plant ? Value : -1;

        public static RoundAction Tap(int pod) => new RoundAction(RoundActionType.Tap, pod);

        public static RoundAction BuildBridge(int choice) => new RoundAction(RoundActionType.Bridge, choice);

        /// <summary>Choosing exit <paramref name="exit"/> of the water channel (reference <c>{type:'channel', exit}</c>).</summary>
        public static RoundAction ChooseExit(int exit) => new RoundAction(RoundActionType.Channel, exit);

        /// <summary>Planting seed <paramref name="seed"/> in column <paramref name="column"/> (reference <c>{type:'plant', seed, column}</c>).</summary>
        public static RoundAction Plant(int seed, int column) => new RoundAction(RoundActionType.Plant, column, seed);

        public bool Equals(RoundAction other) => Type == other.Type && Value == other.Value && Seed == other.Seed;

        public override bool Equals(object? obj) => obj is RoundAction other && Equals(other);

        public override int GetHashCode() => ((int)Type * 397) ^ Value ^ ((Seed + 1) << 16);

        public override string ToString() => Type switch
        {
            RoundActionType.Tap => "tap pod=" + Value,
            RoundActionType.Bridge => "bridge choice=" + Value,
            RoundActionType.Channel => "channel exit=" + Value,
            _ => "plant seed=" + Seed + " column=" + Value,
        };
    }

    /// <summary>
    /// Why a round action is refused (reference <c>check</c> / <c>canTap</c>). The reference's reason strings are given by
    /// <see cref="RoundRules.ReasonText"/>.
    /// </summary>
    public enum RoundRefusal
    {
        None,
        Finished,
        BridgeNotReady,

        /// <summary>The channel cannot be chosen: its spring is not reached yet, an exit is already chosen, or no such exit.</summary>
        ChannelNotReady,
        UnknownAction,
        UnknownPod,
        NotExposed,
        PartnerNotExposed,
        PairNeedsTwoSlots,
        NoSlot,

        /// <summary>A seed is ripe: its capsule must be planted before anything else, boosters included.</summary>
        PlantFirst,

        /// <summary>That seed's planting is not open.</summary>
        SeedNotRipe,

        /// <summary>The seed may not be planted in that column.</summary>
        SeedColumn,

        /// <summary>A booster: the level is won.</summary>
        LevelWon,

        /// <summary>Extra Slot: already used in this attempt.</summary>
        AlreadyUsed,

        /// <summary>Return: the pod (or a member of its link) is not waiting in a place with unsent work.</summary>
        NotReturnable,

        /// <summary>Return: a courier of the pod (or of a member of its link) is still on the way.</summary>
        CourierInFlight,

        /// <summary>Shuffle: fewer than two pods in the columns may move.</summary>
        NothingToShuffle,

        /// <summary>Bloom Burst: an unknown material, or none of its pods is revealed and still to do.</summary>
        MaterialNotRevealed,

        /// <summary>Bloom Burst: no cell of the material is free of a courier.</summary>
        NoFreeCells,
    }

    /// <summary>
    /// The round rules, a line-by-line port of the reference <c>tools/rounds/engine/rules.cjs</c> (spec 006 FR-001 to
    /// FR-010, research R1, R3). Pure functions of a <see cref="RoundState"/>; every list comes out in the reference's
    /// order (column order, index order, legal taps then bridges), and no hash-ordered collection is iterated.
    /// The settled (instant) work of the reference's <c>settle</c> is not ported: round levels play on
    /// <see cref="RoundTimeline"/>, and the patient model of <see cref="RoundSolver"/> uses it too.
    /// </summary>
    public static class RoundRules
    {
        /// <summary>The default number of places.</summary>
        public const int Capacity = 5;

        /// <summary>
        /// A fresh state: opens the latches already open at the start (silently), reveals the top pods (depth mode), the
        /// hidden cells already on the start front (silently: part of the start state) and sets the status (reference
        /// <c>create</c>).
        /// </summary>
        public static RoundState Create(RoundLevel level, int capacity = 0)
        {
            if (level == null)
            {
                throw new ArgumentNullException(nameof(level));
            }

            if (capacity == 0)
            {
                capacity = level.Capacity > 0 ? level.Capacity : Capacity;
            }

            // Twig's repair (17 §8, 2026-12-13): a repair level always starts with four places, whatever the caller passes.
            if (level.Repair != null)
            {
                capacity = Capacity - 1;
            }

            if (capacity < 3 || capacity > 5)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be 3, 4 or 5.");
            }

            var state = new RoundState(level, capacity);

            // Drop's wells (17 §8, 2026-12-27): every one with all its deliveries to come, its area closed (the prepared board
            // holds it as wall), before anything counts the work.
            if (level.Wells.Count > 0)
            {
                state.Well = new int[level.Wells.Count];
                for (int i = 0; i < state.Well.Length; i++)
                {
                    state.Well[i] = level.Wells[i].Count;
                }
            }

            // Shutters (17 §8, 2026-11-05): all closed at the start (each counts at least 1), before any reach is taken.
            SyncShutters(state);

            // Bloom's closed buds (17 §8, 2026-12-24): all closed at the start (each counts at least 1; reference syncBuds).
            SyncBuds(state);

            // Twig's repair (17 §8): broken at the start (its count is at least 1; reference syncRepair).
            state.Broken = level.Repair != null;
            SyncRepair(state);

            // A latch on top at the start whose key is already reached starts open (before the tops reveal).
            SyncLatches(state);
            RevealTops(state, null);
            SyncCells(state);
            SyncChannel(state);
            state.Status = StatusOf(state);
            return state;
        }

        /// <summary>
        /// Reveals every veiled cell that is a target now (reference <c>revealCells</c>, rules 17 §8 «Скрытые клетки»): a
        /// hidden cell reveals as soon as it has an orthogonal neighbour that is open and reached from an entry, or is itself
        /// an entry cell. Called after every board change (a clear, a bridge, a burst); the cells come in increasing cell
        /// order, each as a <see cref="RoundEventType.CellReveal"/> at <paramref name="at"/> when <paramref name="events"/>
        /// is given. Open cells never close, so a target stays a target until cleared: the reveal changes no other rule.
        /// </summary>
        public static void RevealCells(RoundState state, List<RoundEvent>? events, long at = 0)
        {
            bool[]? veiled = state.Veiled;
            if (veiled == null || state.VeiledLeft == 0)
            {
                return;
            }

            IReadOnlyList<int> targets = state.Reach().Targets;
            List<int>? found = null;
            foreach (int i in targets)
            {
                // A well's id lies past the board's cells.
                if (i < veiled.Length && veiled[i])
                {
                    (found ??= new List<int>()).Add(i);
                }
            }

            if (found == null)
            {
                return;
            }

            found.Sort();
            foreach (int i in found)
            {
                veiled[i] = false;
                state.VeiledLeft--;
                events?.Add(RoundEvent.CellRevealed(at, i));
            }
        }

        /// <summary>
        /// Recomputes the veiled cells from the board (reference <c>syncCells</c>; a fresh state or a restored snapshot):
        /// every hidden material cell, then the silent reveal of the targets among them.
        /// </summary>
        public static void SyncCells(RoundState state)
        {
            bool[]? hidden = state.Prepared.Hidden;
            if (hidden == null)
            {
                state.Veiled = null;
                state.VeiledLeft = 0;
                return;
            }

            var veiled = new bool[hidden.Length];
            int left = 0;
            for (int i = 0; i < hidden.Length; i++)
            {
                if (hidden[i] && state.Board[i] >= 0)
                {
                    veiled[i] = true;
                    left++;
                }
            }

            state.Veiled = veiled;
            state.VeiledLeft = left;
            RevealCells(state, null);
        }

        /// <summary>
        /// Opens every closed latch that is its column's top with its key cell reached by an open path from an entry
        /// (reference <c>openLatches</c>, rules 17 §8 «Засов и жёлудь-ключ»), in increasing latch order, each as a
        /// <see cref="RoundEventType.LatchOpen"/> at <paramref name="at"/> when <paramref name="events"/> is given. Called
        /// after every change that can make it true: a tap's commits, a bridge, a clear and a burst (each after its cell
        /// reveals). Opening changes no reach, and a column's next latch stands at least one pod deeper, so one pass finds
        /// every latch that opens. Returns how many opened; the caller then reveals the tops they exposed.
        /// </summary>
        public static int OpenLatches(RoundState state, List<RoundEvent>? events, long at = 0)
        {
            bool[]? latched = state.Latched;
            if (latched == null || state.LatchedLeft == 0)
            {
                return 0;
            }

            IReadOnlyList<RoundLatch> latches = state.Level.Latches;
            IReadOnlyList<int>? distance = null;
            int opened = 0;
            for (int i = 0; i < latches.Count; i++)
            {
                RoundLatch latch = latches[i];
                if (!latched[i] || state.Heads[latch.Column] != latch.Depth || state.Covered(latch.Column))
                {
                    continue;
                }

                distance ??= state.Reach().Distance;
                if (distance[latch.Key] > 0)
                {
                    latched[i] = false;
                    state.LatchedLeft--;
                    opened++;
                    events?.Add(RoundEvent.LatchOpened(at, i, latch));
                }
            }

            return opened;
        }

        /// <summary>
        /// Recomputes the latches from the heads and the board (reference <c>syncLatches</c>; a fresh state or a restored
        /// snapshot): a latch its column's head has passed is open, the rest closed, then the opening rule silently. A latch
        /// already open in <paramref name="before"/> (a snapshot's <see cref="RoundState.Latched"/>) stays open too: latches
        /// never close, and only Return moves a head back onto an open latch (a booster the reference does not play; without
        /// boosters <paramref name="before"/> changes nothing).
        /// </summary>
        public static void SyncLatches(RoundState state, bool[]? before = null)
        {
            IReadOnlyList<RoundLatch> latches = state.Level.Latches;
            if (latches.Count == 0)
            {
                state.Latched = null;
                state.LatchedLeft = 0;
                return;
            }

            var latched = new bool[latches.Count];
            int left = 0;
            for (int i = 0; i < latches.Count; i++)
            {
                bool passed = state.Heads[latches[i].Column] > latches[i].Depth || (before != null && i < before.Length && !before[i]);
                latched[i] = !passed;
                if (!passed)
                {
                    left++;
                }
            }

            state.Latched = latched;
            state.LatchedLeft = left;
            OpenLatches(state, null);
        }

        /// <summary>
        /// Opens every closed shutter whose count is reached (reference <c>openShutters</c>, rules 17 §8 «Twig Деревянные
        /// створки»): the work done of its material (its cells and deliveries at the start minus those left) is at least its count. Called
        /// after every change of the board's material cells (a clear, a burst), first of all, before the cell reveals; the
        /// shutters come in increasing order, each as a <see cref="RoundEventType.ShutterOpen"/> at <paramref name="at"/>
        /// when <paramref name="events"/> is given. Their cells become targets (the cached reach is dropped). Returns how
        /// many opened.
        /// </summary>
        public static int OpenShutters(RoundState state, List<RoundEvent>? events, long at = 0)
        {
            bool[]? shut = state.Shut;
            if (shut == null || state.ShutLeft == 0)
            {
                return 0;
            }

            int[]? left = null;
            int opened = 0;
            IReadOnlyList<RoundShutter> shutters = state.Level.Shutters;
            for (int i = 0; i < shutters.Count; i++)
            {
                if (!shut[i])
                {
                    continue;
                }

                left ??= MaterialLeft(state);
                int material = state.Prepared.ShutMaterial![i];
                if (state.Prepared.ShutStart![material] - left[material] >= shutters[i].Count)
                {
                    shut[i] = false;
                    state.ShutLeft--;
                    opened++;
                    events?.Add(RoundEvent.ShutterOpened(at, i));
                }
            }

            if (opened > 0)
            {
                state.BoardChanged();
            }

            return opened;
        }

        /// <summary>
        /// Opens every closed bud whose count is reached (reference <c>openBuds</c>, rules 17 §8 «Bloom Закрытый бутон»,
        /// 2026-12-24): the work done of every material together (the cells and deliveries at the start minus those left) is at
        /// least its count. Called after every change of the board's colour cells (a clear, a burst), right after the shutters
        /// it opens and before the repair, the cell reveals, latches and the channel; the buds come in increasing order, each
        /// as a <see cref="RoundEventType.BudOpen"/> at <paramref name="at"/> when <paramref name="events"/> is given. Their
        /// cells become targets (the cached reach is dropped). The opening clears nothing and spends no quota. Returns how
        /// many opened.
        /// </summary>
        public static int OpenBuds(RoundState state, List<RoundEvent>? events, long at = 0)
        {
            bool[]? closed = state.BudClosed;
            if (closed == null || state.BudsClosed == 0)
            {
                return 0;
            }

            int done = state.WorkDone;
            int opened = 0;
            IReadOnlyList<RoundBud> buds = state.Level.Buds;
            for (int i = 0; i < buds.Count; i++)
            {
                if (!closed[i] || done < buds[i].Count)
                {
                    continue;
                }

                closed[i] = false;
                state.BudsClosed--;
                opened++;
                events?.Add(RoundEvent.BudOpened(at, i));
            }

            if (opened > 0)
            {
                state.BoardChanged();
            }

            return opened;
        }

        /// <summary>Recomputes the buds from the board (reference <c>syncBuds</c>; a fresh state or a restored snapshot), silently.</summary>
        public static void SyncBuds(RoundState state)
        {
            IReadOnlyList<RoundBud> buds = state.Level.Buds;
            if (buds.Count == 0)
            {
                state.BudClosed = null;
                state.BudsClosed = 0;
                return;
            }

            int done = state.WorkDone;
            var closed = new bool[buds.Count];
            int count = 0;
            for (int i = 0; i < buds.Count; i++)
            {
                closed[i] = done < buds[i].Count;
                if (closed[i])
                {
                    count++;
                }
            }

            state.BudClosed = closed;
            state.BudsClosed = count;
            state.BoardChanged();
        }

        /// <summary>
        /// Repairs the fifth place when its count is reached (reference <c>repairPlace</c>, rules 17 §8 «Twig Ремонт пятого
        /// места», 2026-12-13): a place is added at the right end of the row (-1; every pod keeps its place, nothing
        /// compacts) with a <see cref="RoundEventType.Repair"/> at <paramref name="at"/> naming it. Called after every board
        /// change, right after the shutters and buds it opens (before the cell reveals, latches and the channel). No tap and no free
        /// place needed. Returns whether it repaired.
        /// </summary>
        public static bool RepairPlace(RoundState state, List<RoundEvent>? events, long at = 0)
        {
            RoundRepair? r = state.Level.Repair;
            if (r == null || !state.Broken || state.RepairDone < r.Count)
            {
                return false;
            }

            Grow(state);
            events?.Add(RoundEvent.RepairDone(at, state.Slots.Length - 1));
            return true;
        }

        /// <summary>Repairs silently when the board already reached the count (reference <c>syncRepair</c>; a fresh state).</summary>
        public static void SyncRepair(RoundState state)
        {
            RoundRepair? r = state.Level.Repair;
            if (r != null && state.Broken && state.RepairDone >= r.Count)
            {
                Grow(state);
            }
        }

        /// <summary>Whether the board says the fifth place is repaired (reference <c>repairDue</c>), whatever the places are.</summary>
        public static bool RepairDue(RoundState state) => state.Level.Repair != null && state.RepairDone >= state.Level.Repair.Count;

        private static void Grow(RoundState state)
        {
            var slots = new int[state.Slots.Length + 1];
            Array.Copy(state.Slots, slots, state.Slots.Length);
            slots[slots.Length - 1] = -1;
            state.Slots = slots;
            state.Broken = false;
        }

        /// <summary>Recomputes the shutters from the board (reference <c>syncShutters</c>; a fresh state or a restored snapshot), silently.</summary>
        public static void SyncShutters(RoundState state)
        {
            IReadOnlyList<RoundShutter> shutters = state.Level.Shutters;
            if (shutters.Count == 0)
            {
                state.Shut = null;
                state.ShutLeft = 0;
                return;
            }

            int[] left = MaterialLeft(state);
            var shut = new bool[shutters.Count];
            int closed = 0;
            for (int i = 0; i < shutters.Count; i++)
            {
                int material = state.Prepared.ShutMaterial![i];
                shut[i] = state.Prepared.ShutStart![material] - left[material] < shutters[i].Count;
                if (shut[i])
                {
                    closed++;
                }
            }

            state.Shut = shut;
            state.ShutLeft = closed;
            state.BoardChanged();
        }

        private static int[] MaterialLeft(RoundState state)
        {
            var left = new int[RoundMaterial.Codes.Length];
            foreach (sbyte c in state.Board)
            {
                if (c >= 0)
                {
                    left[c]++;
                }
            }

            // A delivery still to come is work of its material (17 §8 «Drop Колодец»).
            if (state.Well != null)
            {
                for (int i = 0; i < state.Well.Length; i++)
                {
                    left[state.Prepared.WellMaterial![i]] += state.Well[i];
                }
            }

            return left;
        }

        /// <summary>
        /// Which well target <paramref name="target"/> of <see cref="RoundReach.Targets"/> is (reference <c>wellAt</c>), or -1
        /// for a cell.
        /// </summary>
        public static int WellAt(RoundState state, int target) => target >= state.Board.Length ? target - state.Board.Length : -1;

        /// <summary>The material index a target works for (reference <c>targetColour</c>): a cell's colour or its well's material.</summary>
        public static int TargetColour(RoundState state, int target)
        {
            int well = WellAt(state, target);
            return well < 0 ? state.Board[target] : state.Prepared.WellMaterial![well];
        }

        /// <summary>
        /// One delivery done (reference <c>deliver</c>, rules 17 §8 «Drop Колодец»): the well's number falls by one
        /// (<see cref="RoundEventType.WellFill"/>), and at zero its whole area opens at once
        /// (<see cref="RoundEventType.WellOpen"/>), both at <paramref name="at"/> when <paramref name="events"/> is given. The
        /// counters (shutters, buds, the repair) and reveals follow as after a clear.
        /// </summary>
        public static void Deliver(RoundState state, int well, List<RoundEvent>? events, long at = 0)
        {
            int left = --state.Well![well];
            if (left < 0)
            {
                throw new InvalidOperationException("A well took more than its count.");
            }

            events?.Add(RoundEvent.WellFilled(at, well, left));
            if (left == 0)
            {
                foreach (int cell in state.Level.Wells[well].Cells)
                {
                    state.Board[cell] = RoundLevel.Open;
                }

                events?.Add(RoundEvent.WellOpened(at, well));
            }

            state.BoardChanged();
        }

        /// <summary>Puts the wells' areas on the board from their numbers (reference <c>syncWells</c>; a restored snapshot), silently.</summary>
        public static void SyncWells(RoundState state)
        {
            if (state.Well == null)
            {
                return;
            }

            for (int i = 0; i < state.Well.Length; i++)
            {
                foreach (int cell in state.Level.Wells[i].Cells)
                {
                    state.Board[cell] = state.Well[i] > 0 ? RoundLevel.Wall : RoundLevel.Open;
                }
            }

            state.BoardChanged();
        }

        /// <summary>
        /// Ripens every growing seed whose parent's work is done (reference <c>ripen</c>, rules 17 §8 «Bloom Семечко»,
        /// 2026-12-28): nothing of its quota left to send and none of its walkers before their clear
        /// (<paramref name="outbound"/> per pod; the returns are not awaited), in seed order, each as a
        /// <see cref="RoundEventType.SeedRipe"/> at <paramref name="at"/>. Called after every clear, last of all its
        /// consequences. A capsule whose whole work a Bloom Burst has done is spent: nothing is left to plant. Returns how many
        /// ripened.
        /// </summary>
        public static int Ripen(RoundState state, int[]? outbound, List<RoundEvent>? events, long at = 0)
        {
            RoundSeedStage[]? seed = state.Seed;
            if (seed == null)
            {
                return 0;
            }

            int ripe = 0;
            for (int k = 0; k < seed.Length; k++)
            {
                RoundSeed s = state.Level.Seeds[k];
                if (seed[k] != RoundSeedStage.Growing)
                {
                    continue;
                }

                if (state.Remaining[s.Child] == 0)
                {
                    seed[k] = RoundSeedStage.Planted;
                    continue;
                }

                if (state.Remaining[s.Parent] > 0 || (outbound != null && outbound[s.Parent] > 0))
                {
                    continue;
                }

                seed[k] = RoundSeedStage.Ripe;
                ripe++;
                events?.Add(RoundEvent.SeedRipened(at, k, s.Child));
            }

            return ripe;
        }

        /// <summary>
        /// The open planting as actions (reference <c>plantChoices</c>): the first ripe seed in each of its two columns, the
        /// left one first; empty while no seed is ripe.
        /// </summary>
        public static List<RoundAction> PlantChoices(RoundState state)
        {
            var result = new List<RoundAction>();
            int k = state.RipeSeed;
            if (k >= 0)
            {
                foreach (int column in state.Level.Seeds[k].Columns)
                {
                    result.Add(RoundAction.Plant(k, column));
                }
            }

            return result;
        }

        /// <summary>
        /// Plants seed <paramref name="seed"/>'s capsule before everything column <paramref name="column"/> holds now, a closed
        /// latch and earlier capsules included (reference <c>plant</c>).
        /// </summary>
        internal static void Plant(RoundState state, int seed, int column, List<RoundEvent>? events, long at)
        {
            int child = state.Level.Seeds[seed].Child;
            state.Front![column].Insert(0, child);
            state.ColumnOf[child] = column;
            state.Seed![seed] = RoundSeedStage.Planted;
            events?.Add(RoundEvent.Planted(at, seed, child, column));
        }

        /// <summary>The top pod of column <paramref name="column"/> leaves it for its place (reference <c>launch</c>).</summary>
        internal static void Launch(RoundState state, int column)
        {
            if (state.Covered(column))
            {
                state.Front![column].RemoveAt(0);
            }
            else
            {
                state.Heads[column]++;
            }
        }

        /// <summary>
        /// The exits that can be chosen now (reference <c>channelChoices</c>, rules 17 §8 «Drop Водный канал»): both, once
        /// the spring is reached by an open path from an active entry and no exit is chosen yet; else none.
        /// </summary>
        public static List<int> ChannelChoices(RoundState state)
        {
            var result = new List<int>();
            RoundChannel? channel = state.Level.Channel;
            if (channel == null || state.Channel >= 0 || !(state.Reach().Distance[channel.Spring] > 0))
            {
                return result;
            }

            for (int i = 0; i < channel.Exits.Count; i++)
            {
                result.Add(i);
            }

            return result;
        }

        private static bool AnyChannelChoice(RoundState state)
        {
            RoundChannel? channel = state.Level.Channel;
            return channel != null && state.Channel < 0 && state.Reach().Distance[channel.Spring] > 0;
        }

        /// <summary>
        /// Marks the spring reached the first time it is (reference <c>readyChannel</c>), adding a
        /// <see cref="RoundEventType.ChannelReady"/> at <paramref name="at"/> when <paramref name="events"/> is given and no
        /// exit is chosen. Called after every board change (a clear, a bridge, a burst), after its cell reveals and latches.
        /// </summary>
        public static bool ReadyChannel(RoundState state, List<RoundEvent>? events, long at = 0)
        {
            RoundChannel? channel = state.Level.Channel;
            if (channel == null || state.SpringReached || !(state.Reach().Distance[channel.Spring] > 0))
            {
                return false;
            }

            state.SpringReached = true;
            if (state.Channel < 0)
            {
                events?.Add(RoundEvent.ChannelReadied(at));
            }

            return true;
        }

        /// <summary>Recomputes <see cref="RoundState.SpringReached"/> from the board and the choice (reference <c>syncChannel</c>), silently.</summary>
        public static void SyncChannel(RoundState state)
        {
            if (state.Level.Channel == null)
            {
                return;
            }

            state.SpringReached = false;
            ReadyChannel(state, null);
        }

        /// <summary>
        /// The ride of a walker on <paramref name="route"/> (reference <c>rideOf</c>): the chosen exit's ride when the route
        /// starts at the chosen exit, else 0.
        /// </summary>
        public static long RideOf(RoundState state, int[] route)
        {
            RoundChannel? channel = state.Level.Channel;
            if (channel == null || state.Channel < 0)
            {
                return 0;
            }

            RoundChannelExit exit = channel.Exits[state.Channel];
            return route.Length > 0 && route[0] == exit.Cell ? exit.RideUs : 0;
        }

        /// <summary>
        /// Reveals every top pod that is still hidden and not sealed (depth mode), in column order, adding a reveal event
        /// at <paramref name="at"/> for each when <paramref name="events"/> is given.
        /// </summary>
        public static void RevealTops(RoundState state, List<RoundEvent>? events, long at = 0)
        {
            for (int c = 0; c < state.Columns.Length; c++)
            {
                int pod = state.TopOf(c);
                if (pod >= 0 && !state.Revealed[pod] && state.Level.Pods[pod].Mystery != RoundMystery.Sealed)
                {
                    state.Revealed[pod] = true;
                    events?.Add(RoundEvent.Reveal(at, pod, RoundMystery.Depth));
                }
            }
        }

        /// <summary>
        /// The path from an entry to <paramref name="cell"/> (reference <c>routeTo</c>): entry first, target last. A well's id
        /// leads to its nearest cell (the smaller index of two as near), which the route ends on.
        /// </summary>
        public static int[] RouteTo(RoundState state, int cell)
        {
            RoundReach reach = state.Reach();
            RoundPrepared meta = state.Prepared;
            int well = WellAt(state, cell);
            if (well >= 0)
            {
                int near = -1;
                int far = int.MaxValue;
                foreach (int i in state.Level.Wells[well].Cells)
                {
                    for (int d = 0; d < 4; d++)
                    {
                        int j = meta.Neighbours[i * 4 + d];
                        if (j >= 0 && reach.Distance[j] > 0 && reach.Distance[j] < far)
                        {
                            far = reach.Distance[j];
                            near = i;
                        }
                    }
                }

                if (near < 0)
                {
                    throw new InvalidOperationException("No route to target.");
                }

                cell = near;
            }

            if (meta.IsEntry[cell])
            {
                return new[] { cell };
            }

            // The open neighbour with the smallest distance; the first one in neighbour order wins a tie.
            int best = -1;
            for (int d = 0; d < 4; d++)
            {
                int j = meta.Neighbours[cell * 4 + d];
                if (j >= 0 && reach.Distance[j] > 0 && (best < 0 || reach.Distance[j] < reach.Distance[best]))
                {
                    best = j;
                }
            }

            if (best < 0)
            {
                throw new InvalidOperationException("No route to target.");
            }

            var path = new List<int> { cell };
            for (int i = best; i >= 0; i = reach.Parent[i])
            {
                path.Add(i);
            }

            path.Reverse();
            return path.ToArray();
        }

        /// <summary>The bridge sites that can be built now: a wall whose anchor is reached, none once a bridge stands.</summary>
        public static List<int> BridgeChoices(RoundState state)
        {
            var result = new List<int>();
            IReadOnlyList<RoundBridgeChoice>? sites = state.Level.Bridge;
            if (sites == null || state.Bridge >= 0)
            {
                return result;
            }

            RoundReach reach = state.Reach();
            for (int i = 0; i < sites.Count; i++)
            {
                if (state.Board[sites[i].Cell] == RoundLevel.Wall && reach.Distance[sites[i].Anchor] > 0)
                {
                    result.Add(i);
                }
            }

            return result;
        }

        private static bool AnyBridgeChoice(RoundState state)
        {
            IReadOnlyList<RoundBridgeChoice>? sites = state.Level.Bridge;
            if (sites == null || state.Bridge >= 0)
            {
                return false;
            }

            RoundReach reach = state.Reach();
            foreach (RoundBridgeChoice site in sites)
            {
                if (state.Board[site.Cell] == RoundLevel.Wall && reach.Distance[site.Anchor] > 0)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// The top pods in column order, empty columns and columns whose top is a closed latch skipped (reference
        /// <c>topPods</c>).
        /// </summary>
        public static List<int> TopPods(RoundState state)
        {
            var result = new List<int>(state.Columns.Length);
            for (int c = 0; c < state.Columns.Length; c++)
            {
                int pod = state.TopOf(c);
                if (pod >= 0)
                {
                    result.Add(pod);
                }
            }

            return result;
        }

        /// <summary>
        /// The settled status (reference <c>status</c>): Won when no material cell and no delivery remains; Playing while a planting is
        /// open, a bridge can be built or a channel exit chosen; Jammed when no place is free; else Playing when some top pod can be tapped, else Stuck. The timeline
        /// reports Playing while steps are pending.
        /// </summary>
        public static RoundStatus StatusOf(RoundState state)
        {
            if (!state.WorkLeft)
            {
                return RoundStatus.Won;
            }

            if (state.RipeSeed >= 0)
            {
                return RoundStatus.Playing;
            }

            if (AnyBridgeChoice(state))
            {
                return RoundStatus.Playing;
            }

            if (AnyChannelChoice(state))
            {
                return RoundStatus.Playing;
            }

            if (Array.IndexOf(state.Slots, -1) < 0)
            {
                return RoundStatus.Jammed;
            }

            foreach (int pod in TopPods(state))
            {
                if (CanTap(state, pod) == RoundRefusal.None)
                {
                    return RoundStatus.Playing;
                }
            }

            return RoundStatus.Stuck;
        }

        /// <summary>
        /// Packs the occupied places to the left, keeping their order (reference <c>compactSlots</c>). Only an accepted
        /// link admission repacks.
        /// </summary>
        public static void CompactSlots(RoundState state)
        {
            int[] slots = state.Slots;
            int k = 0;
            for (int s = 0; s < slots.Length; s++)
            {
                if (slots[s] >= 0)
                {
                    slots[k++] = slots[s];
                }
            }

            for (; k < slots.Length; k++)
            {
                slots[k] = -1;
            }
        }

        /// <summary>
        /// Whether a pod can be tapped now (reference <c>canTap</c>): it must be a top pod; each member of its link must be
        /// on top of a column, or below its column's top with only members of the same link above it and no closed latch
        /// before it; and there must be a free place for each member.
        /// </summary>
        public static RoundRefusal CanTap(RoundState state, int pod)
        {
            if (pod < 0 || pod >= state.Level.Pods.Count)
            {
                return RoundRefusal.UnknownPod;
            }

            List<int> heads = TopPods(state);
            if (!heads.Contains(pod))
            {
                return RoundRefusal.NotExposed;
            }

            int[] group = state.Prepared.Groups[pod];
            foreach (int member in group)
            {
                if (!heads.Contains(member) && !UnderOwnGroup(state, member, group))
                {
                    return RoundRefusal.PartnerNotExposed;
                }
            }

            if (state.FreeSlots < group.Length)
            {
                return group.Length > 1 ? RoundRefusal.PairNeedsTwoSlots : RoundRefusal.NoSlot;
            }

            return RoundRefusal.None;
        }

        // Some column holds the member at or below its head with only members of the group between the head and it. A planted
        // capsule before the column puts it off (17 §8 «Bloom Семечко»), a member Return sent back on top of one does not.
        private static bool UnderOwnGroup(RoundState state, int member, int[] group)
        {
            for (int c = 0; c < state.Columns.Length; c++)
            {
                if (state.Covered(c))
                {
                    List<int> front = state.Front![c];
                    int before = front.IndexOf(member);
                    if (front.GetRange(0, before < 0 ? front.Count : before).Exists(p => Array.IndexOf(group, p) < 0))
                    {
                        continue;
                    }

                    if (before >= 0)
                    {
                        return true;
                    }
                }

                List<int> stack = state.Columns[c];
                int at = stack.IndexOf(member);
                int head = state.Heads[c];

                // A partner behind a closed latch is not exposed (17 §8 «Засов и жёлудь-ключ»).
                if (at < head || at >= state.BlockAt(c))
                {
                    continue;
                }

                bool clear = true;
                for (int k = head; k < at; k++)
                {
                    if (Array.IndexOf(group, stack[k]) < 0)
                    {
                        clear = false;
                        break;
                    }
                }

                if (clear)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// The legal actions (reference <c>legal</c>): none unless Playing; while a planting is open only its two columns; else one
        /// tap per tappable link, named by its first member, in top-pod order; then each buildable bridge site; then each channel exit once the channel is ready.
        /// </summary>
        public static List<RoundAction> Legal(RoundState state)
        {
            var moves = new List<RoundAction>();
            if (state.Status != RoundStatus.Playing)
            {
                return moves;
            }

            // An open planting comes before everything else (17 §8 «Bloom Семечко»).
            if (state.RipeSeed >= 0)
            {
                return PlantChoices(state);
            }

            var seen = new List<int>();
            foreach (int pod in TopPods(state))
            {
                if (CanTap(state, pod) == RoundRefusal.None)
                {
                    int first = state.Prepared.Groups[pod][0];
                    if (!seen.Contains(first))
                    {
                        seen.Add(first);
                        moves.Add(RoundAction.Tap(first));
                    }
                }
            }

            foreach (int choice in BridgeChoices(state))
            {
                moves.Add(RoundAction.BuildBridge(choice));
            }

            foreach (int exit in ChannelChoices(state))
            {
                moves.Add(RoundAction.ChooseExit(exit));
            }

            return moves;
        }

        /// <summary>Why an action is refused, or <see cref="RoundRefusal.None"/> (reference <c>check</c>).</summary>
        public static RoundRefusal Check(RoundState state, RoundAction action)
        {
            if (state.Status != RoundStatus.Playing)
            {
                return RoundRefusal.Finished;
            }

            int ripe = state.RipeSeed;
            if (action.Type == RoundActionType.Plant)
            {
                return ripe < 0 || action.Seed != ripe ? RoundRefusal.SeedNotRipe
                    : PlantChoices(state).Contains(action) ? RoundRefusal.None : RoundRefusal.SeedColumn;
            }

            if (ripe >= 0)
            {
                return RoundRefusal.PlantFirst;
            }

            if (action.Type == RoundActionType.Bridge)
            {
                return BridgeChoices(state).Contains(action.Choice) ? RoundRefusal.None : RoundRefusal.BridgeNotReady;
            }

            if (action.Type == RoundActionType.Channel)
            {
                return ChannelChoices(state).Contains(action.Exit) ? RoundRefusal.None : RoundRefusal.ChannelNotReady;
            }

            if (action.Type != RoundActionType.Tap)
            {
                return RoundRefusal.UnknownAction;
            }

            return CanTap(state, action.Pod);
        }

        /// <summary>The reference's reason string of a refusal ("not-exposed", "no-slot" …), or null for none.</summary>
        public static string? ReasonText(RoundRefusal refusal) => refusal switch
        {
            RoundRefusal.None => null,
            RoundRefusal.Finished => "finished",
            RoundRefusal.BridgeNotReady => "bridge-not-ready",
            RoundRefusal.ChannelNotReady => "channel-not-ready",
            RoundRefusal.UnknownAction => "unknown-action",
            RoundRefusal.UnknownPod => "unknown-pod",
            RoundRefusal.NotExposed => "not-exposed",
            RoundRefusal.PartnerNotExposed => "partner-not-exposed",
            RoundRefusal.PairNeedsTwoSlots => "pair-needs-two-slots",
            RoundRefusal.NoSlot => "no-slot",
            RoundRefusal.PlantFirst => "plant-first",
            RoundRefusal.SeedNotRipe => "seed-not-ripe",
            RoundRefusal.SeedColumn => "seed-column",
            RoundRefusal.LevelWon => "level-won",
            RoundRefusal.AlreadyUsed => "already-used",
            RoundRefusal.NotReturnable => "not-returnable",
            RoundRefusal.CourierInFlight => "courier-in-flight",
            RoundRefusal.NothingToShuffle => "nothing-to-shuffle",
            RoundRefusal.MaterialNotRevealed => "material-not-revealed",
            RoundRefusal.NoFreeCells => "no-free-cells",
            _ => "unknown",
        };
    }
}
