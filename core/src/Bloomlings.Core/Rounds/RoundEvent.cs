using System;
using System.Collections.Generic;

namespace Bloomlings.Core.Rounds
{
    /// <summary>The kinds of round timeline events (contract <c>conformance-fixture.md</c>, plus the booster events).</summary>
    public enum RoundEventType
    {
        /// <summary>A pod took a place.</summary>
        Commit,

        /// <summary>A hidden pod showed its material and count (depth: on reaching the top; sealed: on commit).</summary>
        Reveal,

        /// <summary>The Sprig bridge was built.</summary>
        Bridge,

        /// <summary>A courier left the entry for its reserved cell.</summary>
        Depart,

        /// <summary>A courier reached its cell and started to act.</summary>
        Arrive,

        /// <summary>A courier's cell cleared.</summary>
        Clear,

        /// <summary>A courier came back to the entry; its job ended.</summary>
        Return,

        /// <summary>A pod's place emptied (its link released together).</summary>
        Complete,

        /// <summary>Extra Slot added a place (booster).</summary>
        ExtraSlot,

        /// <summary>Return sent a pod back to the top of its column (booster).</summary>
        Recall,

        /// <summary>Shuffle reordered the columns (booster).</summary>
        Shuffle,

        /// <summary>Bloom Burst cleared a material's free cells (booster); one <see cref="BurstClear"/> per cell follows.</summary>
        Burst,

        /// <summary>One cell cleared by Bloom Burst.</summary>
        BurstClear,

        /// <summary>
        /// A hidden cell showed its material (rules 17 §8 «Скрытые клетки»): right after the clear, bridge or burst that
        /// opened its neighbour, at that change's time; several in increasing cell order.
        /// </summary>
        CellReveal,

        /// <summary>
        /// A latch opened (rules 17 §8 «Засов и жёлудь-ключ», 2026-11-01): it was its column's top and its acorn key's cell
        /// was reached by an open path from an entry. At the time of the change that made it true: a commit (after the
        /// commit and sealed-reveal events), a clear (after that clear's cell reveals) or a bridge or burst (after its cell
        /// reveals); several in increasing latch order. The depth reveals of the pods it exposes follow at the same time.
        /// <see cref="RoundEvent.Latch"/> is its index in <see cref="RoundLevel.Latches"/>, <see cref="RoundEvent.Column"/>
        /// its column and <see cref="RoundEvent.Cell"/> its key's cell.
        /// </summary>
        LatchOpen,

        /// <summary>
        /// The water channel became ready (rules 17 §8 «Drop Водный канал», 2026-11-05): its spring was reached by an open
        /// path from an active entry for the first time, at the time of the clear, bridge or burst that reached it (after
        /// that change's cell reveals and latches). Its exits can be chosen from now on.
        /// </summary>
        ChannelReady,

        /// <summary>
        /// The player chose exit <see cref="RoundEvent.Exit"/> of the water channel (the command's own event, at the commit
        /// time): it is an active entry from now on. The cell reveals and latches the new entry causes follow at that time.
        /// <see cref="RoundEvent.Cell"/> is the exit's cell.
        /// </summary>
        ChannelOpen,

        /// <summary>
        /// Shutter <see cref="RoundEvent.Shutter"/> opened (rules 17 §8 «Twig Деревянные створки», 2026-11-05): the work of
        /// its material done anywhere reached its count, at the time of the clear or burst that reached it, before that
        /// change's cell reveals; several in increasing order. Its cells are ordinary targets from now on.
        /// </summary>
        ShutterOpen,

        /// <summary>
        /// Bud <see cref="RoundEvent.Bud"/> opened (rules 17 §8 «Bloom Закрытый бутон», 2026-12-24): the work of every material
        /// done anywhere reached its count, at the time of the clear or burst that reached it, right after that change's
        /// shutter openings and before its repair and cell reveals; several in increasing order. Its cells are ordinary
        /// targets from now on; the opening clears nothing.
        /// </summary>
        BudOpen,

        /// <summary>
        /// Twig repaired the fifth place (rules 17 §8 «Twig Ремонт пятого места», 2026-12-13): the work of the repair's
        /// material done anywhere reached its count, at the time of the clear or burst that reached it, right after that
        /// change's shutter and bud openings and before its cell reveals. <see cref="RoundEvent.Slot"/> is the new place, added at
        /// the right end of the row (4 without boosters); no pod moves.
        /// </summary>
        Repair,

        /// <summary>
        /// A delivery fell into well <see cref="RoundEvent.Well"/> (rules 17 §8 «Drop Колодец», 2026-12-27): right after its
        /// walker's <see cref="Clear"/> (whose <see cref="RoundEvent.Cell"/> is the well's cell nearest to it), at its time.
        /// <see cref="RoundEvent.Count"/> is the number left on the well.
        /// </summary>
        WellFill,

        /// <summary>
        /// Well <see cref="RoundEvent.Well"/> is full (rules 17 §8 «Drop Колодец»): right after its last
        /// <see cref="WellFill"/> and before that change's shutters, buds, repair and cell reveals. Its whole area is open.
        /// </summary>
        WellOpen,

        /// <summary>
        /// Seed <see cref="RoundEvent.Seed"/> is ripe (rules 17 §8 «Bloom Семечко», 2026-12-28): its parent's work is done, at
        /// the time of its last clear or delivery (or of the burst that finished it), after everything else that change
        /// caused; several in increasing order. The time stands still until the first ripe one is planted.
        /// <see cref="RoundEvent.Pod"/> is its capsule.
        /// </summary>
        SeedRipe,

        /// <summary>
        /// The player planted the capsule <see cref="RoundEvent.Pod"/> of seed <see cref="RoundEvent.Seed"/> on top of column
        /// <see cref="RoundEvent.Column"/> (the command's own event).
        /// </summary>
        Plant,
    }

    /// <summary>
    /// One event of the round timeline at model time <see cref="At"/> (µs). Which fields are meaningful depends on the
    /// type; unused ones are -1. A depart carries its courier's whole plan (arrive, clear, done and the route), so an
    /// animator can draw the walk without asking the timeline again.
    /// </summary>
    public readonly struct RoundEvent
    {
        private RoundEvent(RoundEventType type, long at, int pod = -1, int slot = -1, int cell = -1, int id = -1,
            RoundMystery mode = RoundMystery.None, long arrive = -1, long clear = -1, long done = -1, int[]? route = null,
            int column = -1, char code = '\0', int count = -1, int latch = -1, int exit = -1, int shutter = -1, long ride = 0, int bud = -1, int well = -1, int seed = -1)
        {
            Type = type;
            At = at;
            Pod = pod;
            Slot = slot;
            Cell = cell;
            Id = id;
            Mode = mode;
            ArriveAt = arrive;
            ClearAt = clear;
            DoneAt = done;
            Route = route;
            Column = column;
            Code = code;
            Count = count;
            Latch = latch;
            Exit = exit;
            Shutter = shutter;
            RideUs = ride;
            Bud = bud;
            Well = well;
            Seed = seed;
        }

        public RoundEventType Type { get; }

        /// <summary>Model time in µs.</summary>
        public long At { get; }

        public int Pod { get; }

        public int Slot { get; }

        public int Cell { get; }

        /// <summary>The courier id of a depart, arrive, clear or return.</summary>
        public int Id { get; }

        /// <summary>The reveal mode of a reveal.</summary>
        public RoundMystery Mode { get; }

        public long ArriveAt { get; }

        public long ClearAt { get; }

        public long DoneAt { get; }

        /// <summary>A depart's route, entry first, target cell last (shared with the courier; do not change it).</summary>
        public IReadOnlyList<int>? Route { get; }

        /// <summary>The latch of a latch-open (its index in <see cref="RoundLevel.Latches"/>).</summary>
        public int Latch { get; }

        /// <summary>The exit of a channel-open (its index in the channel's exits).</summary>
        public int Exit { get; }

        /// <summary>The shutter of a shutter-open (its index in <see cref="RoundLevel.Shutters"/>).</summary>
        public int Shutter { get; }

        /// <summary>The bud of a bud-open (its index in <see cref="RoundLevel.Buds"/>).</summary>
        public int Bud { get; }

        /// <summary>
        /// The well of a well-fill or well-open (its index in <see cref="RoundLevel.Wells"/>), and of a depart, arrive, clear or
        /// return whose walker goes to one (it clears no cell; -1 for any other).
        /// </summary>
        public int Well { get; }

        /// <summary>The seed of a seed-ripe or a plant (its index in <see cref="RoundLevel.Seeds"/>).</summary>
        public int Seed { get; }

        /// <summary>A depart's channel ride in µs (0 unless its route starts at the chosen channel exit).</summary>
        public long RideUs { get; }

        /// <summary>The column of a recall, a latch-open or a plant.</summary>
        public int Column { get; }

        /// <summary>The material of a burst.</summary>
        public char Code { get; }

        /// <summary>The cleared cell count of a burst, the number left of a well-fill, or 1 for a changed shuffle (0 when it kept the order).</summary>
        public int Count { get; }

        internal static RoundEvent Commit(long at, int pod, int slot) => new RoundEvent(RoundEventType.Commit, at, pod: pod, slot: slot);

        internal static RoundEvent Reveal(long at, int pod, RoundMystery mode) => new RoundEvent(RoundEventType.Reveal, at, pod: pod, mode: mode);

        internal static RoundEvent BridgeBuilt(long at, int cell) => new RoundEvent(RoundEventType.Bridge, at, cell: cell);

        internal static RoundEvent Depart(RoundCourier job) => new RoundEvent(RoundEventType.Depart, job.Start, pod: job.Pod, cell: job.Cell,
            id: job.Id, arrive: job.Arrive, clear: job.Clear, done: job.Done, route: job.RouteArray, ride: job.RideUs, well: job.Well);

        internal static RoundEvent ArriveAtCell(long at, RoundCourier job) => new RoundEvent(RoundEventType.Arrive, at, pod: job.Pod, cell: job.Cell, id: job.Id, well: job.Well);

        internal static RoundEvent ClearCell(long at, RoundCourier job) => new RoundEvent(RoundEventType.Clear, at, pod: job.Pod, cell: job.Cell, id: job.Id, well: job.Well);

        internal static RoundEvent ReturnHome(long at, RoundCourier job) => new RoundEvent(RoundEventType.Return, at, pod: job.Pod, cell: job.Cell, id: job.Id, well: job.Well);

        internal static RoundEvent Complete(long at, int pod, int slot) => new RoundEvent(RoundEventType.Complete, at, pod: pod, slot: slot);

        internal static RoundEvent ExtraSlotAdded(long at, int slot) => new RoundEvent(RoundEventType.ExtraSlot, at, slot: slot);

        internal static RoundEvent Recall(long at, int pod, int slot, int column) => new RoundEvent(RoundEventType.Recall, at, pod: pod, slot: slot, column: column);

        internal static RoundEvent Shuffled(long at, bool changed) => new RoundEvent(RoundEventType.Shuffle, at, count: changed ? 1 : 0);

        internal static RoundEvent Burst(long at, char code, int count) => new RoundEvent(RoundEventType.Burst, at, code: code, count: count);

        internal static RoundEvent BurstCell(long at, int cell) => new RoundEvent(RoundEventType.BurstClear, at, cell: cell);

        internal static RoundEvent CellRevealed(long at, int cell) => new RoundEvent(RoundEventType.CellReveal, at, cell: cell);

        internal static RoundEvent LatchOpened(long at, int latch, RoundLatch info) =>
            new RoundEvent(RoundEventType.LatchOpen, at, cell: info.Key, column: info.Column, latch: latch);

        internal static RoundEvent ChannelReadied(long at) => new RoundEvent(RoundEventType.ChannelReady, at);

        internal static RoundEvent ChannelOpened(long at, int exit, int cell) => new RoundEvent(RoundEventType.ChannelOpen, at, cell: cell, exit: exit);

        internal static RoundEvent ShutterOpened(long at, int shutter) => new RoundEvent(RoundEventType.ShutterOpen, at, shutter: shutter);

        internal static RoundEvent BudOpened(long at, int bud) => new RoundEvent(RoundEventType.BudOpen, at, bud: bud);

        internal static RoundEvent RepairDone(long at, int slot) => new RoundEvent(RoundEventType.Repair, at, slot: slot);

        internal static RoundEvent WellFilled(long at, int well, int left) => new RoundEvent(RoundEventType.WellFill, at, count: left, well: well);

        internal static RoundEvent WellOpened(long at, int well) => new RoundEvent(RoundEventType.WellOpen, at, well: well);

        internal static RoundEvent SeedRipened(long at, int seed, int child) => new RoundEvent(RoundEventType.SeedRipe, at, pod: child, seed: seed);

        internal static RoundEvent Planted(long at, int seed, int child, int column) => new RoundEvent(RoundEventType.Plant, at, pod: child, column: column, seed: seed);

        /// <summary>The canonical line of this event (<see cref="RoundEvents.Line"/>).</summary>
        public override string ToString() => RoundEvents.Line(this);
    }

    /// <summary>
    /// A courier of the round timeline (reference <c>timeline.cjs</c> job): it left at <see cref="Start"/>, reaches its
    /// reserved cell at <see cref="Arrive"/>, clears it at <see cref="Clear"/> and is back at <see cref="Done"/>, walking
    /// <see cref="Route"/> (entry first) out and back. One sent to a well (<see cref="Well"/>) jumps in at its clear and is
    /// gone (<see cref="Done"/> = <see cref="Clear"/>): nobody walks back.
    /// </summary>
    public sealed class RoundCourier
    {
        internal RoundCourier(int id, int pod, int cell, long start, long arrive, long clear, long done, int[] route, int frontier, long rideUs = 0, int well = -1)
        {
            Id = id;
            Pod = pod;
            Cell = cell;
            Start = start;
            Arrive = arrive;
            Clear = clear;
            Done = done;
            RouteArray = route;
            Frontier = frontier;
            RideUs = rideUs;
            Well = well;
        }

        public int Id { get; }

        public int Pod { get; }

        /// <summary>The cell it clears, or the well's cell nearest to its way (<see cref="Well"/>).</summary>
        public int Cell { get; }

        public long Start { get; }

        public long Arrive { get; }

        public long Clear { get; }

        public long Done { get; }

        public IReadOnlyList<int> Route => RouteArray;

        /// <summary>How many cells of its material were free on the frontier when it left (itself included).</summary>
        public int Frontier { get; }

        internal int[] RouteArray { get; }

        /// <summary>
        /// The channel ride in µs (rules 17 §8 «Drop Водный канал»): its route starts at the chosen exit, so it rides the
        /// channel for this long after <see cref="Start"/> and for this long before <see cref="Done"/>; 0 otherwise.
        /// </summary>
        public long RideUs { get; }

        /// <summary>The well it delivers to (its index in <see cref="RoundLevel.Wells"/>; 17 §8 «Drop Колодец»), or -1.</summary>
        public int Well { get; }

        internal RoundCourier Copy() => new RoundCourier(Id, Pod, Cell, Start, Arrive, Clear, Done, (int[])RouteArray.Clone(), Frontier, RideUs, Well);
    }

    /// <summary>The kinds of scheduled steps, in the order they run within one moment (research R3).</summary>
    public enum RoundStepType
    {
        Clear = 0,
        Arrive = 1,
        Return = 2,
        Release = 3,
        Check = 4,
    }

    /// <summary>
    /// A scheduled step of the timeline: a courier's arrive, clear or return (by courier id), a link's release (by its
    /// first pod) or a pod's departure check (by pod). Steps run by time, then type, then id or pod.
    /// </summary>
    public readonly struct RoundStep : IComparable<RoundStep>
    {
        public RoundStep(RoundStepType type, long at, int key)
        {
            Type = type;
            At = at;
            Key = key;
        }

        public RoundStepType Type { get; }

        public long At { get; }

        /// <summary>The courier id (arrive, clear, return) or the pod (release, check).</summary>
        public int Key { get; }

        public int CompareTo(RoundStep other)
        {
            if (At != other.At)
            {
                return At < other.At ? -1 : 1;
            }

            if (Type != other.Type)
            {
                return ((int)Type).CompareTo((int)other.Type);
            }

            return Key.CompareTo(other.Key);
        }

        /// <summary>The step's word in the extended signature: clear, arrive, return, release, check.</summary>
        public static string TypeText(RoundStepType type) => type switch
        {
            RoundStepType.Clear => "clear",
            RoundStepType.Arrive => "arrive",
            RoundStepType.Return => "return",
            RoundStepType.Release => "release",
            _ => "check",
        };

        /// <summary>A courier step (arrive, return), not one that changes the rules state.</summary>
        public bool IsCourierMove => Type == RoundStepType.Arrive || Type == RoundStepType.Return;

        public override string ToString() => At + ":" + TypeText(Type) + ":" + Key;
    }
}
