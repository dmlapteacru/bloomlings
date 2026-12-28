using System;
using System.Collections.Generic;
using System.Text;

namespace Bloomlings.Core.Rounds
{
    /// <summary>The status of a round attempt, as the reference's <c>status</c> (research R3).</summary>
    public enum RoundStatus
    {
        Playing,
        Won,
        Jammed,
        Stuck,
    }

    /// <summary>The stage of one of Bloom's seeds (rules 17 §8 «Bloom Семечко»; reference <c>state.seed</c> 0, 1, 2).</summary>
    public enum RoundSeedStage
    {
        /// <summary>Its parent's work is not done yet.</summary>
        Growing,

        /// <summary>Ripe: its planting is open, or next after an earlier ripe one's.</summary>
        Ripe,

        /// <summary>Its capsule was planted (or a Bloom Burst did all its work before that: nothing is left to plant).</summary>
        Planted,
    }

    /// <summary>
    /// The rules state of a round attempt (spec 006 data model RoundState), the port of the reference's state object in
    /// <c>rules.cjs</c>:
    /// - <see cref="Board"/>: per cell, a material index, <see cref="RoundLevel.Open"/> or <see cref="RoundLevel.Wall"/>;
    /// - <see cref="Remaining"/>: per pod, its unsent count (a courier takes one at its departure);
    /// - <see cref="Columns"/> and <see cref="Heads"/>: per column, its pods (top first) and the index of its top pod;
    /// - <see cref="Slots"/>: per place, a pod or -1;
    /// - <see cref="Ages"/>: per pod, its commit order (<see cref="Serial"/> counts commits);
    /// - <see cref="Revealed"/>, <see cref="Bridge"/> (the built site or -1) and <see cref="Status"/>;
    /// - <see cref="Veiled"/>: per cell, whether it is a hidden cell not revealed yet (null without hidden cells);
    /// - <see cref="Latched"/>: per latch, whether it is still closed (null without latches);
    /// - <see cref="Channel"/>: the chosen exit of the water channel or -1, and <see cref="SpringReached"/>;
    /// - <see cref="Shut"/>: per shutter, whether it is still closed (null without shutters);
    /// - <see cref="BudClosed"/>: per bud, whether it is still closed (null without buds);
    /// - <see cref="Well"/>: per well, the deliveries still to come (null without wells);
    /// - <see cref="Seed"/> and <see cref="Front"/>: per seed its stage and per column the planted capsules before it (null
    ///   without seeds).
    /// The columns start as a copy of the level's tray. Only Return and Shuffle change them; without boosters they equal
    /// the tray, as the reference's fixed tray (research R10).
    /// </summary>
    public sealed class RoundState
    {
        private RoundReach? _reach;

        internal RoundState(RoundLevel level, int capacity)
        {
            Level = level;
            Prepared = level.Prepare();
            Board = (sbyte[])Prepared.Board.Clone();
            int pods = level.Pods.Count;
            Remaining = new int[pods];
            Revealed = new bool[pods];
            for (int p = 0; p < pods; p++)
            {
                Remaining[p] = level.Pods[p].Count;
                Revealed[p] = level.Pods[p].Mystery == RoundMystery.None;
            }

            Columns = new List<int>[level.Tray.Count];
            ColumnOf = new int[pods];
            foreach (RoundSeed seed in level.Seeds)
            {
                // A seed's capsule belongs to no column until it is planted (17 §8 «Bloom Семечко»).
                if (seed.Child >= 0 && seed.Child < pods)
                {
                    ColumnOf[seed.Child] = -1;
                }
            }

            for (int c = 0; c < Columns.Length; c++)
            {
                Columns[c] = new List<int>(level.Tray[c]);
                foreach (int p in level.Tray[c])
                {
                    if (p >= 0 && p < pods)
                    {
                        ColumnOf[p] = c;
                    }
                }
            }

            Heads = new int[Columns.Length];
            Slots = new int[capacity];
            for (int s = 0; s < capacity; s++)
            {
                Slots[s] = -1;
            }

            Ages = new int[pods];
            Bridge = -1;
            Channel = -1;
            Status = RoundStatus.Playing;
            if (level.Seeds.Count > 0)
            {
                Seed = new RoundSeedStage[level.Seeds.Count];
                Front = new List<int>[Columns.Length];
                for (int c = 0; c < Front.Length; c++)
                {
                    Front[c] = new List<int>();
                }
            }
        }

        private RoundState(RoundState other)
        {
            Level = other.Level;
            Prepared = other.Prepared;
            Board = (sbyte[])other.Board.Clone();
            Remaining = (int[])other.Remaining.Clone();
            Columns = new List<int>[other.Columns.Length];
            for (int c = 0; c < Columns.Length; c++)
            {
                Columns[c] = new List<int>(other.Columns[c]);
            }

            ColumnOf = (int[])other.ColumnOf.Clone();
            ColumnsChanged = other.ColumnsChanged;
            Heads = (int[])other.Heads.Clone();
            Slots = (int[])other.Slots.Clone();
            Ages = (int[])other.Ages.Clone();
            Revealed = (bool[])other.Revealed.Clone();
            Serial = other.Serial;
            Bridge = other.Bridge;
            Status = other.Status;
            Veiled = other.Veiled == null ? null : (bool[])other.Veiled.Clone();
            VeiledLeft = other.VeiledLeft;
            Latched = other.Latched == null ? null : (bool[])other.Latched.Clone();
            LatchedLeft = other.LatchedLeft;
            Channel = other.Channel;
            SpringReached = other.SpringReached;
            Shut = other.Shut == null ? null : (bool[])other.Shut.Clone();
            ShutLeft = other.ShutLeft;
            BudClosed = other.BudClosed == null ? null : (bool[])other.BudClosed.Clone();
            BudsClosed = other.BudsClosed;
            Broken = other.Broken;
            Well = other.Well == null ? null : (int[])other.Well.Clone();
            if (other.Seed != null)
            {
                Seed = (RoundSeedStage[])other.Seed.Clone();
                Front = new List<int>[other.Front!.Length];
                for (int c = 0; c < Front.Length; c++)
                {
                    Front[c] = new List<int>(other.Front[c]);
                }
            }

            _reach = other._reach;
        }

        public RoundLevel Level { get; }

        public RoundPrepared Prepared { get; }

        public sbyte[] Board { get; }

        public int[] Remaining { get; }

        /// <summary>Per column, its pods top first (a mutable copy of the tray; consumed pods stay before the head).</summary>
        public List<int>[] Columns { get; }

        /// <summary>Per pod, the column it belongs to (Return sends a pod back there); -1 for a seed's capsule not planted yet.</summary>
        public int[] ColumnOf { get; }

        /// <summary>True once a booster changed the columns; the extended signature then lists them.</summary>
        public bool ColumnsChanged { get; internal set; }

        public int[] Heads { get; }

        /// <summary>Per place, the pod in it or -1. Extra Slot replaces the array with a longer one.</summary>
        public int[] Slots { get; internal set; }

        public int[] Ages { get; }

        public bool[] Revealed { get; }

        public int Serial { get; internal set; }

        public int Bridge { get; internal set; }

        public RoundStatus Status { get; internal set; }

        /// <summary>
        /// Per cell, true while it is a hidden cell not revealed yet (reference <c>state.veiled</c>, rules 17 §8 «Скрытые
        /// клетки»); null on a level without hidden cells. A function of the board (a hidden material cell that is not a
        /// target), so the signature leaves it out; <see cref="RoundRules.RevealCells"/> keeps it up to date.
        /// </summary>
        public bool[]? Veiled { get; internal set; }

        /// <summary>How many cells are still veiled (reference <c>state.veiledLeft</c>).</summary>
        public int VeiledLeft { get; internal set; }

        /// <summary>
        /// What a player may know about cell <paramref name="cell"/> (reference <c>known</c>): false only for a hidden
        /// cell not revealed yet, whose material is shown as a neutral «?».
        /// </summary>
        public bool Known(int cell) => Veiled == null || !Veiled[cell];

        /// <summary>
        /// Per latch, true while it is closed (reference <c>state.latched</c>, rules 17 §8 «Засов и жёлудь-ключ»); null on a
        /// level without latches. Without boosters a function of the heads and the board (a latch is open exactly when its
        /// column's head has passed it, or stands at it with its key reached), so the signature leaves it out;
        /// <see cref="RoundRules.OpenLatches"/> keeps it up to date and a restored snapshot recomputes it.
        /// </summary>
        public bool[]? Latched { get; internal set; }

        /// <summary>How many latches are still closed (reference <c>state.latchedLeft</c>).</summary>
        public int LatchedLeft { get; internal set; }

        /// <summary>
        /// The chosen exit of the water channel (rules 17 §8 «Drop Водный канал», 2026-11-05; reference
        /// <c>state.channel</c>), or -1 while none is chosen (always -1 without a channel). The chosen exit is an active
        /// entry; the extended signature lists it on a channel level.
        /// </summary>
        public int Channel { get; internal set; }

        /// <summary>
        /// Whether the channel's spring has been reached by an open path from an active entry (reference
        /// <c>state.springReached</c>): a function of the board and the choice, kept only to time
        /// <see cref="RoundEventType.ChannelReady"/>.
        /// </summary>
        public bool SpringReached { get; internal set; }

        /// <summary>
        /// Per shutter, true while it is closed (rules 17 §8 «Twig Деревянные створки», 2026-11-05; reference
        /// <c>state.shut</c>); null on a level without shutters. A function of the board (a shutter is open exactly when the
        /// work done of its material, its start cells minus its cells now, is at least its count), so the signature leaves
        /// it out; <see cref="RoundRules.OpenShutters"/> keeps it up to date and a restored snapshot recomputes it.
        /// </summary>
        public bool[]? Shut { get; internal set; }

        /// <summary>How many shutters are still closed (reference <c>state.shutLeft</c>).</summary>
        public int ShutLeft { get; internal set; }

        /// <summary>
        /// Per bud, true while it is closed (Bloom's closed bud, rules 17 §8 «Bloom Закрытый бутон», 2026-12-24; reference
        /// <c>state.bud</c>); null on a level without buds. A function of the board (a bud is open exactly when the work done
        /// of every material together, <see cref="WorkDone"/>, is at least its count), so the signature leaves it out;
        /// <see cref="RoundRules.OpenBuds"/> keeps it up to date and a restored snapshot recomputes it.
        /// </summary>
        public bool[]? BudClosed { get; internal set; }

        /// <summary>How many buds are still closed (reference <c>state.budLeft</c>).</summary>
        public int BudsClosed { get; internal set; }

        /// <summary>
        /// Per well, the deliveries still to come, the number shown on it (Drop's well, rules 17 §8 «Drop Колодец», 2026-12-27;
        /// reference <c>state.well</c>); null on a level without wells. While it is above 0 the well's area is closed. The
        /// board does not tell it, so the signature and a snapshot hold it.
        /// </summary>
        public int[]? Well { get; internal set; }

        /// <summary>The number still shown on well <paramref name="well"/> (reference <c>wellLeft</c>); 0 without wells.</summary>
        public int WellLeft(int well) => Well == null ? 0 : Well[well];

        /// <summary>
        /// Per seed, its stage (Bloom's seed, rules 17 §8 «Bloom Семечко», 2026-12-28; reference <c>state.seed</c>); null on a
        /// level without seeds. The board does not tell it, so the signature and a snapshot hold it.
        /// </summary>
        public RoundSeedStage[]? Seed { get; internal set; }

        /// <summary>
        /// Per column, the pods that stand before its head and were not launched yet, the top one first (reference
        /// <c>state.front</c>): the planted capsules, and a pod Return sent back on top of one. A planting never changes
        /// <see cref="Columns"/> or <see cref="Heads"/>, so a latch keeps its depth. Null on a level without seeds.
        /// </summary>
        public List<int>[]? Front { get; internal set; }

        /// <summary>The seed whose planting is open, the first ripe one (reference <c>ripeSeed</c>), or -1.</summary>
        public int RipeSeed => Seed == null ? -1 : Array.IndexOf(Seed, RoundSeedStage.Ripe);

        /// <summary>Whether a pod stands before column <paramref name="column"/>'s own queue.</summary>
        internal bool Covered(int column) => Front != null && Front[column].Count > 0;

        /// <summary>How many pods still wait in column <paramref name="column"/>, planted capsules included.</summary>
        public int WaitingCount(int column) => (Front == null ? 0 : Front[column].Count) + Math.Max(0, Columns[column].Count - Heads[column]);

        /// <summary>
        /// The pods still waiting in column <paramref name="column"/>, the top one first: the planted capsules, then its own
        /// queue (a closed latch keeps its place before the pod at its depth, <see cref="RoundLatch.Depth"/> of
        /// <see cref="Columns"/>).
        /// </summary>
        public List<int> Waiting(int column)
        {
            var result = new List<int>(WaitingCount(column));
            if (Front != null)
            {
                result.AddRange(Front[column]);
            }

            List<int> stack = Columns[column];
            for (int k = Heads[column]; k < stack.Count; k++)
            {
                result.Add(stack[k]);
            }

            return result;
        }

        /// <summary>Whether any work is left (reference <c>workLeft</c>): a colour cell or a delivery. None left is a win.</summary>
        public bool WorkLeft
        {
            get
            {
                foreach (sbyte c in Board)
                {
                    if (c >= 0)
                    {
                        return true;
                    }
                }

                return DeliveriesLeft(-1) > 0;
            }
        }

        /// <summary>The deliveries still to come of <paramref name="material"/> over all wells, of every material for -1.</summary>
        internal int DeliveriesLeft(int material)
        {
            if (Well == null)
            {
                return 0;
            }

            int left = 0;
            for (int i = 0; i < Well.Length; i++)
            {
                if (material < 0 || Prepared.WellMaterial![i] == material)
                {
                    left += Well[i];
                }
            }

            return left;
        }

        /// <summary>
        /// The work of every material done since the start (the colour cells and deliveries at the start minus those left now;
        /// reference <c>workDone</c>): what every bud counts. 0 without buds.
        /// </summary>
        public int WorkDone
        {
            get
            {
                if (Prepared.BudCell == null)
                {
                    return 0;
                }

                int left = 0;
                foreach (sbyte c in Board)
                {
                    if (c >= 0)
                    {
                        left++;
                    }
                }

                return Prepared.BudStart - left - DeliveriesLeft(-1);
            }
        }

        /// <summary>
        /// The count still shown on bud <paramref name="bud"/> (reference <c>budLeft</c>): its count minus the work of every
        /// material done so far, 0 once it is open.
        /// </summary>
        public int BudLeft(int bud) => BudClosed == null || !BudClosed[bud] ? 0 : Math.Max(0, Level.Buds[bud].Count - WorkDone);

        /// <summary>Whether cell <paramref name="cell"/> lies under a closed bud (reference <c>budAt</c>).</summary>
        public bool BudAt(int cell) => BudClosed != null && Prepared.BudCell![cell] >= 0 && BudClosed[Prepared.BudCell[cell]];

        /// <summary>
        /// Whether the fifth place is still broken (Twig's repair, rules 17 §8 «Twig Ремонт пятого места», 2026-12-13;
        /// reference <c>broken(state)</c>, there <c>state.slots.length &lt; 5</c>): true from the start of a level with a
        /// repair until <see cref="RoundRules.RepairPlace"/> adds the place. Without boosters it is exactly "four places",
        /// so the signature (the places) tells it; Extra Slot may add its place first (the row then has five, still broken).
        /// </summary>
        public bool Broken { get; internal set; }

        /// <summary>
        /// The work of the repair's material done since the start (its cells and deliveries at the start minus those left now;
        /// reference <c>repairDone</c>); 0 without a repair.
        /// </summary>
        public int RepairDone
        {
            get
            {
                int m = Prepared.RepairMaterial;
                if (m < 0)
                {
                    return 0;
                }

                int left = 0;
                foreach (sbyte c in Board)
                {
                    if (c == m)
                    {
                        left++;
                    }
                }

                return Prepared.RepairStart - left - DeliveriesLeft(m);
            }
        }

        /// <summary>The count still shown on the broken place (reference <c>repairLeft</c>): 0 once repaired or without a repair.</summary>
        public int RepairLeft => Broken && Level.Repair != null ? Math.Max(0, Level.Repair.Count - RepairDone) : 0;

        /// <summary>Whether cell <paramref name="cell"/> lies under a closed shutter (reference <c>shutAt</c>).</summary>
        public bool ShutAt(int cell) => Shut != null && Prepared.ShutCell![cell] >= 0 && Shut[Prepared.ShutCell[cell]];

        /// <summary>
        /// The count still shown on shutter <paramref name="shutter"/> (reference <c>shutterLeft</c>): its count minus the
        /// work of its material done so far, 0 once it is open.
        /// </summary>
        public int ShutterLeft(int shutter)
        {
            if (Shut == null || !Shut[shutter])
            {
                return 0;
            }

            int material = Prepared.ShutMaterial![shutter];
            int left = 0;
            foreach (sbyte c in Board)
            {
                if (c == material)
                {
                    left++;
                }
            }

            return Math.Max(0, Level.Shutters[shutter].Count - (Prepared.ShutStart![material] - left - DeliveriesLeft(material)));
        }

        /// <summary>
        /// The depth of column <paramref name="column"/>'s first closed latch (reference <c>blockAt</c>): the pods at that
        /// index and behind it are held; <see cref="int.MaxValue"/> when no closed latch stands in the column.
        /// </summary>
        public int BlockAt(int column)
        {
            if (Latched == null || LatchedLeft == 0)
            {
                return int.MaxValue;
            }

            foreach (int i in Prepared.LatchColumns![column])
            {
                if (Latched[i])
                {
                    return Level.Latches[i].Depth;
                }
            }

            return int.MaxValue;
        }

        /// <summary>
        /// The closed latch on top of column <paramref name="column"/> (its index in <see cref="RoundLevel.Latches"/>), or
        /// -1: the column's head stands at its first closed latch and no planted capsule before it, so the column has no top pod.
        /// </summary>
        public int TopLatchOf(int column)
        {
            if (Latched == null || LatchedLeft == 0 || Covered(column))
            {
                return -1;
            }

            foreach (int i in Prepared.LatchColumns![column])
            {
                if (Latched[i])
                {
                    return Level.Latches[i].Depth == Heads[column] ? i : -1;
                }
            }

            return -1;
        }

        /// <summary>The columns whose top is a closed latch (reference <c>blockedColumns</c>; 17 §8: 3 columns at most 1, 4 at most 2).</summary>
        public List<int> BlockedColumns()
        {
            var result = new List<int>();
            for (int c = 0; c < Columns.Length; c++)
            {
                if (TopLatchOf(c) >= 0)
                {
                    result.Add(c);
                }
            }

            return result;
        }

        /// <summary>A copy that shares nothing mutable (the cached reach is immutable and shared).</summary>
        public RoundState Clone() => new RoundState(this);

        /// <summary>The breadth-first reach from the entries, cached until the board changes (reference <c>reach</c>).</summary>
        public RoundReach Reach() => _reach ??= RoundReach.Of(this);

        /// <summary>Drops the cached reach; call after any change of <see cref="Board"/>.</summary>
        internal void BoardChanged() => _reach = null;

        /// <summary>
        /// The pod on top of column <paramref name="column"/>, or -1 when the column is empty or its head stands at a closed
        /// latch (reference <c>topPods</c>: a pod behind a closed latch is no top pod). A planted capsule stands before both.
        /// </summary>
        public int TopOf(int column)
        {
            if (Covered(column))
            {
                return Front![column][0];
            }

            List<int> stack = Columns[column];
            int head = Heads[column];
            return head < stack.Count && head < BlockAt(column) ? stack[head] : -1;
        }

        /// <summary>
        /// True when nothing is left to launch (the reference's <c>queueEmpty</c>): every column is empty, no planted capsule
        /// waits and none is still to come.
        /// </summary>
        public bool QueueEmpty
        {
            get
            {
                for (int c = 0; c < Columns.Length; c++)
                {
                    if (Heads[c] < Columns[c].Count || Covered(c))
                    {
                        return false;
                    }
                }

                return Seed == null || Array.TrueForAll(Seed, k => k == RoundSeedStage.Planted);
            }
        }

        public int FreeSlots
        {
            get
            {
                int free = 0;
                foreach (int p in Slots)
                {
                    if (p < 0)
                    {
                        free++;
                    }
                }

                return free;
            }
        }

        internal int SlotOf(int pod) => Array.IndexOf(Slots, pod);

        /// <summary>The occupied places' pods, oldest commit first.</summary>
        public int[] ActiveByAge()
        {
            var active = new List<int>(Slots.Length);
            foreach (int p in Slots)
            {
                if (p >= 0)
                {
                    active.Add(p);
                }
            }

            int[] result = active.ToArray();
            int[] ages = Ages;
            Array.Sort(result, (a, b) => ages[a].CompareTo(ages[b]));
            return result;
        }

        /// <summary>
        /// The reference's <c>signature(state)</c>, exactly: board letters with '.' and '#', remaining, heads, slots, the
        /// active pods by age, revealed as 0/1 digits, the bridge, the chosen channel exit (only on a channel level), the wells'
        /// numbers (only on a level with wells), the seeds' stages, planted capsules and latches (only on a level with seeds) and
        /// the status, joined by '|'.
        /// </summary>
        public string Signature()
        {
            var sb = new StringBuilder(Board.Length + 256);
            AppendSignature(sb);
            return sb.ToString();
        }

        internal void AppendSignature(StringBuilder sb)
        {
            foreach (sbyte c in Board)
            {
                sb.Append(c == RoundLevel.Open ? '.' : c == RoundLevel.Wall ? '#' : RoundMaterial.Codes[c]);
            }

            sb.Append('|');
            AppendJoined(sb, Remaining);
            sb.Append('|');
            AppendJoined(sb, Heads);
            sb.Append('|');
            AppendJoined(sb, Slots);
            sb.Append('|');
            AppendJoined(sb, ActiveByAge());
            sb.Append('|');
            foreach (bool r in Revealed)
            {
                sb.Append(r ? '1' : '0');
            }

            sb.Append('|').Append(Bridge.ToString(System.Globalization.CultureInfo.InvariantCulture));
            if (Level.Channel != null)
            {
                // The chosen channel exit, only on a channel level (17 §8, 2026-11-05).
                sb.Append('|').Append(Channel.ToString(System.Globalization.CultureInfo.InvariantCulture));
            }

            if (Well != null)
            {
                // The wells' numbers, only on a level with wells (17 §8, 2026-12-27).
                sb.Append('|');
                AppendJoined(sb, Well);
            }

            if (Seed != null)
            {
                // The seeds' stages, the planted capsules before each column and the latches they may cover, only on a level
                // with seeds (17 §8, 2026-12-28).
                sb.Append('|');
                foreach (RoundSeedStage stage in Seed)
                {
                    sb.Append((char)('0' + (int)stage));
                }

                sb.Append('|');
                for (int c = 0; c < Front!.Length; c++)
                {
                    if (c > 0)
                    {
                        sb.Append(',');
                    }

                    for (int k = 0; k < Front[c].Count; k++)
                    {
                        sb.Append(k > 0 ? "." : string.Empty).Append(Front[c][k].ToString(System.Globalization.CultureInfo.InvariantCulture));
                    }
                }

                if (Latched != null)
                {
                    sb.Append('|');
                    foreach (bool closed in Latched)
                    {
                        sb.Append(closed ? '1' : '0');
                    }
                }
            }

            sb.Append('|').Append(StatusText(Status));
        }

        /// <summary>The reference's status words: Playing, Won, Jammed, Stuck.</summary>
        public static string StatusText(RoundStatus status) => status switch
        {
            RoundStatus.Won => "Won",
            RoundStatus.Jammed => "Jammed",
            RoundStatus.Stuck => "Stuck",
            _ => "Playing",
        };

        internal static void AppendJoined(StringBuilder sb, int[] values)
        {
            for (int i = 0; i < values.Length; i++)
            {
                if (i > 0)
                {
                    sb.Append(',');
                }

                sb.Append(values[i].ToString(System.Globalization.CultureInfo.InvariantCulture));
            }
        }
    }

    /// <summary>
    /// The reach of a board (reference <c>reach</c>): breadth-first distances from the entries, then the chosen channel
    /// exit, over open cells (a source is 1), each open cell's parent towards the entry, and the targets: material cells touching a reached cell
    /// (or an entry), each at the nearest such neighbour's distance + 1 (an entry cell at 1), sorted by distance, then by
    /// cell index; a cell under a closed shutter or a closed bud is no target. A well with deliveries to come is one target of
    /// its own (17 §8 «Drop Колодец»): the id "cells of the board + its index", at its nearest cell's distance, so a cell
    /// comes before a well at the same distance; <see cref="RoundRules.WellAt"/> and <see cref="RoundRules.TargetColour"/>
    /// read an id. Immutable once built.
    /// </summary>
    public sealed class RoundReach
    {
        private RoundReach(int[] targets, int[] distance, int[] targetDistance, int[] parent)
        {
            Targets = targets;
            Distance = distance;
            TargetDistance = targetDistance;
            Parent = parent;
        }

        /// <summary>
        /// The reachable material cells in work order (the dispatch frontier), and on a level with wells the ids of those still
        /// filling: never an index into the board without asking <see cref="RoundRules.WellAt"/>.
        /// </summary>
        public IReadOnlyList<int> Targets { get; }

        /// <summary>Per cell, its breadth-first distance (entries 1), or -1 when not reached.</summary>
        public IReadOnlyList<int> Distance { get; }

        /// <summary>Per target id its distance (cells, then wells), 0 for what is no target.</summary>
        public IReadOnlyList<int> TargetDistance { get; }

        public IReadOnlyList<int> Parent { get; }

        internal int[] TargetArray => (int[])Targets;

        internal static RoundReach Of(RoundState state)
        {
            sbyte[] board = state.Board;
            RoundPrepared meta = state.Prepared;
            int[] neighbours = meta.Neighbours;
            int n = board.Length;
            var distance = new int[n];
            var parent = new int[n];
            Array.Fill(distance, -1);
            Array.Fill(parent, -1);
            int wells = state.Well == null ? 0 : state.Well.Length;
            int ids = n + wells;
            int[] queue = Scratch(ids);

            int head = 0;
            int tail = 0;
            foreach (int entry in meta.Entries)
            {
                if (board[entry] == RoundLevel.Open && distance[entry] < 0)
                {
                    distance[entry] = 1;
                    queue[tail++] = entry;
                }
            }

            // The chosen channel exit: an active entry after the level's entries (17 §8 «Drop Водный канал»).
            RoundChannel? channel = state.Level.Channel;
            if (channel != null && state.Channel >= 0)
            {
                int exit = channel.Exits[state.Channel].Cell;
                if (board[exit] == RoundLevel.Open && distance[exit] < 0)
                {
                    distance[exit] = 1;
                    queue[tail++] = exit;
                }
            }

            while (head < tail)
            {
                int i = queue[head++];
                int next = distance[i] + 1;
                for (int d = 0; d < 4; d++)
                {
                    int j = neighbours[i * 4 + d];
                    if (j >= 0 && board[j] == RoundLevel.Open && distance[j] < 0)
                    {
                        distance[j] = next;
                        parent[j] = i;
                        queue[tail++] = j;
                    }
                }
            }

            // Each target is keyed by distance × ids + id: sorting the keys gives distance order, ties by id (cells, then wells).
            int[] keys = queue;
            int count = 0;
            var targetDistance = new int[ids];
            bool[]? shut = state.Shut;
            int[]? shutCell = meta.ShutCell;
            bool[]? bud = state.BudClosed;
            int[]? budCell = meta.BudCell;
            for (int i = 0; i < n; i++)
            {
                if (board[i] < 0)
                {
                    continue;
                }

                // A cell under a closed shutter is no target (17 §8 «Twig Деревянные створки»).
                if (shut != null && shutCell![i] >= 0 && shut[shutCell[i]])
                {
                    continue;
                }

                // Nor a cell under a closed bud (17 §8 «Bloom Закрытый бутон»).
                if (bud != null && budCell![i] >= 0 && bud[budCell[i]])
                {
                    continue;
                }

                int best = meta.IsEntry[i] ? 1 : int.MaxValue;
                for (int d = 0; d < 4; d++)
                {
                    int j = neighbours[i * 4 + d];
                    if (j >= 0 && distance[j] > 0)
                    {
                        best = Math.Min(best, distance[j] + 1);
                    }
                }

                if (best < int.MaxValue)
                {
                    keys[count++] = best * ids + i;
                    targetDistance[i] = best;
                }
            }

            // A well with deliveries to come is one target at its nearest cell's distance (17 §8 «Drop Колодец»).
            for (int k = 0; k < wells; k++)
            {
                if (state.Well![k] <= 0)
                {
                    continue;
                }

                int best = int.MaxValue;
                foreach (int i in state.Level.Wells[k].Cells)
                {
                    for (int d = 0; d < 4; d++)
                    {
                        int j = neighbours[i * 4 + d];
                        if (j >= 0 && distance[j] > 0)
                        {
                            best = Math.Min(best, distance[j] + 1);
                        }
                    }
                }

                if (best < int.MaxValue)
                {
                    keys[count++] = best * ids + n + k;
                    targetDistance[n + k] = best;
                }
            }

            Array.Sort(keys, 0, count);
            var sorted = new int[count];
            for (int k = 0; k < count; k++)
            {
                sorted[k] = keys[k] % ids;
            }

            return new RoundReach(sorted, distance, targetDistance, parent);
        }

        // A reusable work array per thread (the breadth-first queue, then the target keys); never kept in a result.
        [ThreadStatic]
        private static int[]? _scratch;

        private static int[] Scratch(int n)
        {
            if (_scratch == null || _scratch.Length < n)
            {
                _scratch = new int[n];
            }

            return _scratch;
        }
    }
}
