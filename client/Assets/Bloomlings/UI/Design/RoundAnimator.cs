using System;
using System.Collections.Generic;
using Bloomlings.Core.Rounds;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// One walker of a round level (a courier of the live timeline, spec 006 FR-042, FR-048): it leaves the gate at
    /// <see cref="Start"/>, reaches <see cref="Cell"/> at <see cref="Arrive"/>, acts until the rules clear the cell at
    /// <see cref="Clear"/> and is back home at <see cref="Done"/>, walking <see cref="Route"/> (the rules' cell indices, the
    /// gate first, the target last) out and back. Times are the host's display clock in µs. A walker whose route starts at the
    /// water channel's chosen exit (rules 17 §8 «Drop Водный канал») rides the channel for <see cref="RideUs"/> before
    /// <see cref="Start"/> and after it is home (<see cref="RoundAnimator.HomeUs"/>): <see cref="Start"/> and <see cref="Done"/>
    /// are its walk from and back to the exit, the ride's parts lie outside them (<see cref="ChannelLook.Rider"/>). One sent to
    /// one of Drop's wells (<see cref="Well"/>, rules 17 §8 «Drop Колодец») jumps in at <see cref="Clear"/> and is gone: it has
    /// no way home (<see cref="WellLook"/> draws its jump).
    /// </summary>
    public readonly struct RoundWalk
    {
        public RoundWalk(int id, int pod, int material, int cell, long start, long arrive, long clear, long done, IReadOnlyList<int> route, long rideUs = 0, int well = -1)
        {
            RideUs = rideUs;
            Well = well;
            Id = id;
            Pod = pod;
            Material = material;
            Cell = cell;
            Start = start;
            Arrive = arrive;
            Clear = clear;
            Done = done;
            Route = route;
        }

        /// <summary>The courier's id (the timeline's).</summary>
        public int Id { get; }

        /// <summary>The pod it works for.</summary>
        public int Pod { get; }

        /// <summary>Its pod's material (<see cref="RoundMaterial.Index"/>): the cube it eats, and its tint.</summary>
        public int Material { get; }

        public int Cell { get; }

        public long Start { get; }

        public long Arrive { get; }

        public long Clear { get; }

        public long Done { get; }

        public IReadOnlyList<int> Route { get; }

        /// <summary>
        /// Its ride along the water channel each way, display µs (0 unless its route starts at the chosen exit): out from the
        /// spring to the exit until <see cref="Start"/>, back from the exit to the spring after it is home.
        /// </summary>
        public long RideUs { get; }

        /// <summary>The well it jumps into (its index in <see cref="RoundLevel.Wells"/>), or -1.</summary>
        public int Well { get; }

        /// <summary>The same walk <paramref name="us"/> later: the time stood still while it was on its way (<see cref="RoundAnimator.Hold"/>).</summary>
        public RoundWalk Later(long us) => new RoundWalk(Id, Pod, Material, Cell, Start + us, Arrive + us, Clear + us, Done + us, Route, RideUs, Well);
    }

    /// <summary>
    /// A delivery that fell into one of Drop's wells during play (rules 17 §8 «Drop Колодец»): the <see cref="Well"/>, the
    /// <see cref="Material"/> it took (<see cref="RoundMaterial.Index"/>), the display time <see cref="At"/> and the well's
    /// <see cref="Cell"/> it fell at. It counts as a cleared cube of its material for the shutters, the repair and the buds.
    /// </summary>
    public readonly struct RoundDelivery
    {
        public RoundDelivery(int well, int material, long at, int cell)
        {
            Well = well;
            Material = material;
            At = at;
            Cell = cell;
        }

        public int Well { get; }

        public int Material { get; }

        public long At { get; }

        public int Cell { get; }
    }

    /// <summary>Where a link tube is drawn: between two pods in the columns, or between their places.</summary>
    public enum RoundTubePlace
    {
        Columns,
        Places,
    }

    /// <summary>
    /// One thing a column shows in its queue (spec 006 FR-068, rules 17 §8): a pod, or a latch at its place among the pods
    /// (<see cref="IsLatch"/>), at display row <see cref="Row"/> (0 = the top). A latch is drawn on the pod it holds (the
    /// owner's look of 2026-11-01): it shares that pod's row (<see cref="Holds"/>, the pod the next item), so the column
    /// shows one item where it holds one pod.
    /// </summary>
    public readonly struct RoundQueueItem
    {
        public RoundQueueItem(bool isLatch, int id, int depth, int row, bool holds = false)
        {
            IsLatch = isLatch;
            Id = id;
            Depth = depth;
            Row = row;
            Holds = holds;
        }

        /// <summary>
        /// A latch drawn on the pod it holds, the next item at the same row; false for a pod, and for a latch with no pod of
        /// its own right behind it (one whose pod has left while it opens, drawn over its row; or one with none at all, drawn
        /// in a row of its own).
        /// </summary>
        public bool Holds { get; }

        /// <summary>A latch (its index in <see cref="RoundLevel.Latches"/> is <see cref="Id"/>), else a pod.</summary>
        public bool IsLatch { get; }

        /// <summary>The pod, or the latch's index.</summary>
        public int Id { get; }

        /// <summary>A pod's depth in its column (0 = the top pod, the one that takes the tap); a latch's: the pods before it.</summary>
        public int Depth { get; }

        /// <summary>The row the item is drawn in: its depth plus the latches before it that take a row of their own.</summary>
        public int Row { get; }
    }

    /// <summary>A link tube to draw (spec 006 FR-043): the linked pods <see cref="First"/> and <see cref="Second"/> and where they stand.</summary>
    public readonly struct RoundTube
    {
        public RoundTube(int first, int second, RoundTubePlace place)
        {
            First = first;
            Second = second;
            Place = place;
        }

        public int First { get; }

        public int Second { get; }

        public RoundTubePlace Place { get; }
    }

    /// <summary>
    /// A linked pair whose partner waits deeper than the tray shows (the owner's phone report of 2026-11-02, L54: "it says there
    /// is a link, but I can't see it", and the owner's reviews of the same day: "a straight tube, just under the other pods ...
    /// not behind the phone, to the edge of the bottom row of pods"; spec 006 FR-043, contracts/presentation.md): the shown pod
    /// <see cref="Pod"/> in <see cref="ShownColumn"/>, its hidden partner <see cref="Partner"/> at row <see cref="Row"/> of
    /// <see cref="Column"/>. Hosts draw one straight tube (<see cref="LinkTube.HiddenTube"/>) under the pods from the shown pod
    /// to the bottom edge of the partner column's last shown row, in <see cref="Material"/>'s colour (the shown pod's: the
    /// player never learns a hidden pod's colour from it). When the partner comes into the shown rows the normal tube
    /// (<see cref="RoundAnimator.Tubes"/>) replaces it. Presentation only.
    /// </summary>
    public readonly struct RoundLinkMark
    {
        public RoundLinkMark(int pod, int shownColumn, int partner, int column, int row, int material)
        {
            Pod = pod;
            ShownColumn = shownColumn;
            Partner = partner;
            Column = column;
            Row = row;
            Material = material;
        }

        /// <summary>The shown pod.</summary>
        public int Pod { get; }

        /// <summary>The shown pod's column.</summary>
        public int ShownColumn { get; }

        /// <summary>The hidden partner.</summary>
        public int Partner { get; }

        /// <summary>The hidden partner's column.</summary>
        public int Column { get; }

        /// <summary>The hidden partner's row (<see cref="RoundAnimator.RowOf"/>), at or past the shown rows.</summary>
        public int Row { get; }

        /// <summary>The tube's colour (<see cref="RoundMaterial.Index"/>): the shown pod's material.</summary>
        public int Material { get; }

        /// <summary>Whether the partner's column is to the right of the shown pod's.</summary>
        public bool ToRight => Column > ShownColumn;
    }

    /// <summary>
    /// What a round level shows each frame (spec 006 T043, research R8, contracts/presentation.md), shared by both builds:
    /// it reads the live timeline's events and state, never changes them, and keeps for the painters
    /// <list type="bullet">
    /// <item><description>the board as shown: each cell's material until its <c>clear</c> (or Bloom Burst) moment, and that
    /// moment for the cube's clear animation (FR-042); the built bridge; each hidden cell veiled until its
    /// <c>cellReveal</c> moment, and that moment for its pop (17 §8 «Скрытые клетки», FR-066);</description></item>
    /// <item><description>the walkers: every courier from its <c>depart</c> (which carries its whole plan) to its
    /// <c>return</c>, with its route and its four times;</description></item>
    /// <item><description>the places and the columns as the rules hold them, with when each pod took its place, when a
    /// finished pod left one (its puff) and when a hidden pod revealed (its glow, FR-045);</description></item>
    /// <item><description>the link tubes between linked pods in the columns and in the places (FR-043), and the pairs whose
    /// partner waits deeper than the rows show, for a straight tube to that column (<see cref="LinkMarks"/>);</description></item>
    /// <item><description>the latches (17 §8 «Засов и жёлудь-ключ», FR-068): each closed until its <c>latchOpen</c> moment, and
    /// that moment for its opening; the columns' queues with the latches at their places on the pods they hold
    /// (<see cref="ColumnItems"/>); each key's colour and the pips that tell latches of one colour apart;</description></item>
    /// <item><description>Drop's wells (17 §8 «Drop Колодец», FR-073): each one's deliveries (<see cref="Deliveries"/>), the number
    /// still to go, its water and its finish from the <c>wellOpen</c> moment.</description></item>
    /// </list>
    /// Its clock is the host's display clock in µs (<see cref="Now"/>): the model time plus the time that passed while
    /// nothing was pending (the timeline stands still then, <see cref="RoundReplay"/>). The host passes that offset with
    /// each batch of events, so an event's display time is its model time plus the offset. Engine-free; presentation
    /// only: the same events always give the same picture, whatever the display speed.
    /// </summary>
    public sealed class RoundAnimator
    {
        /// <summary>How long a committed pod flies from its column to its place (display µs).</summary>
        public const long FlightUs = 280_000;

        /// <summary>How long a finished pod puffs off its place (display µs).</summary>
        public const long ExitUs = 300_000;

        /// <summary>How long a cube cleared by Bloom Burst puffs away (display µs).</summary>
        public const long BurstUs = 400_000;

        /// <summary>How long the board keeps moving after the last event: the cleared cubes' restore effects (display µs).</summary>
        public const long SettleUs = 1_000_000;

        /// <summary>How long a hidden cell's reveal pops (display µs; <c>RoundLook.CellRevealSeconds</c> in seconds).</summary>
        public const long CellRevealUs = 360_000;

        /// <summary>
        /// How long a latch's opening plays (display µs; <c>RoundLook.LatchOpenSeconds</c>; the owner's look of 2026-11-02): the key
        /// flies from its cell to the padlock's keyhole and turns, the shackle springs open, the padlock drops and the Twig hero
        /// steps aside from the pod, which takes taps from the event on. Presentation only.
        /// </summary>
        public const long LatchOpenUs = 900_000;

        /// <summary>A cell's clear moment when it was cleared before the animator started (a restored attempt): no animation.</summary>
        public const long Before = long.MinValue / 4;

        /// <summary>The moment of something that has not happened yet (the channel's readiness or choice, a shutter's opening).</summary>
        public const long NotYet = long.MaxValue / 4;

        /// <summary>
        /// How long a shutter's opening plays (display µs; <see cref="ShutterLook.OpenSeconds"/>; the owner's look B of 2026-11-05):
        /// the crate lid's slats pop off one after another with dust and leaves. Its cells are targets from the event on.
        /// </summary>
        public const long ShutterOpenUs = 950_000;

        /// <summary>
        /// How long Twig's repair of the fifth place plays (display µs; the owner's look B of 2026-12-13,
        /// 1.9 s by the owner's «1,9 с ок, искры оставляем»): Twig comes, hammers and the crossed planks fall off. The place takes pods from
        /// the event on.
        /// </summary>
        public const long RepairUs = 1_900_000;

        /// <summary>
        /// How long Bloom's opening of a closed bud plays (display µs; <see cref="BudLook.Seconds"/>; the owner's look A of
        /// 2026-12-24, its approved clip): the counter bursts at Bloom's tap, the bud opens as a lotus, its petals fall, the leaves
        /// draw back and Bloom cheers and leaves. Its cells are targets from the event on.
        /// </summary>
        public const long BudOpenUs = 1_800_000;

        /// <summary>
        /// How long the finish of a full well plays (display µs; <see cref="WellLook.Seconds"/>; the owner's look B1 of 2026-12-27):
        /// Drop bobs up, cheers and dips back, the rim's stones hop off and the water fades. Its area is a free way from the event on.
        /// </summary>
        public const long WellOpenUs = 1_600_000;

        /// <summary>How long a jump's splash is drawn after its delivery (display µs; <see cref="WellLook.SplashSeconds"/>).</summary>
        public const long WellSplashUs = 750_000;

        /// <summary>How long a well's water takes to rise by a delivery (display µs; <see cref="WellLook.RiseSeconds"/>).</summary>
        public const long WellRiseUs = 300_000;

        /// <summary>
        /// Bloom's seed (17 §8 «Bloom Семечко», FR-074; the owner's look A «Росток и грядки» of 2026-12-28): the sprout's hop from
        /// its pod's place into Bloom's hands, the capsule's flight to its column and its settling there.
        /// </summary>
        public const long SeedHopUs = 500_000;

        public const long SeedFlyUs = 500_000;

        public const long SeedSettleUs = 450_000;

        private readonly RoundPrepared _prepared;
        private readonly sbyte[] _shown;
        private readonly long[] _clearedAt;
        private readonly bool[] _burst;

        // Hidden cells (17 §8 «Скрытые клетки»): which cells are veiled as the events hold them, and when each revealed.
        private readonly bool[] _veiled;
        private readonly long[] _cellRevealedAt;
        private readonly bool[] _burstVeiled;

        // Latch + key (17 §8 «Засов и жёлудь-ключ»): which latches are closed as the events hold them, and when each opened.
        private readonly bool[] _latched;
        private readonly long[] _latchOpenedAt;
        private readonly int[] _latchPips;

        // Water channel (17 §8 «Drop Водный канал»): when it was ready, the chosen exit and when it was chosen.
        private long _channelReadyAt = NotYet;
        private int _channelExit = -1;
        private long _channelOpenAt = NotYet;

        // Wooden shutters (17 §8 «Twig Деревянные створки»): when each opened, and each one's material cells (its count).
        private readonly long[] _shutterOpenedAt;
        private readonly int[][] _shutterCells;

        // Twig's repair of the fifth place (17 §8, FR-071): when it was repaired and which place it added; the repair's cells.
        private long _repairedAt = NotYet;
        private int _repairSlot = -1;
        private readonly int[] _repairCells;

        // Bloom's closed buds (17 §8 «Bloom Закрытый бутон», FR-072): when each opened, and the colour cells of the start board
        // (any material's work counts); the work shown done at the display clock, kept for the frame it was counted at.
        private readonly long[] _budOpenedAt;
        private readonly int[] _colourCells;
        private long _budDoneAt = long.MinValue;
        private int _budDone;
        private long _budCounted = Before;

        // Drop's wells (17 §8 «Drop Колодец», FR-073): when each opened, the deliveries it had before the animator started, and
        // those seen since, in their order.
        private readonly long[] _wellOpenedAt;
        private readonly int[] _wellBefore;
        private readonly List<RoundDelivery> _deliveries = new List<RoundDelivery>();
        private readonly List<RoundWalk> _walkers = new List<RoundWalk>();

        // Walkers the rules have home already whose look still walks back (ClearStyles.LiveLinger), and the list to draw.
        private readonly List<RoundWalk> _homing = new List<RoundWalk>();
        private readonly List<RoundWalk> _drawn = new List<RoundWalk>();
        private bool _drawnDirty = true;

        /// <summary>How long a walker's act is drawn after the rules' clear (<see cref="ClearStyles.LiveLinger"/>), display µs.</summary>
        public static long LingerUs => (long)Math.Round(ClearStyles.Linger * 1_000_000.0);

        /// <summary>
        /// When a walker's look is home again, display µs (<see cref="ClearStyles.LiveHomeAt"/>): its act to the clear plus the
        /// linger, then home at its way out's pace. One that jumped into a well is gone with its splash (<see cref="WellLook.SplashSeconds"/>).
        /// </summary>
        public static long HomeUs(RoundWalk walk) => walk.Well >= 0 ? walk.Clear + WellSplashUs : walk.Clear + LingerUs + Math.Max(walk.Done - walk.Clear, walk.Arrive - walk.Start);

        /// <summary>Until when a walker is drawn, display µs: home (<see cref="HomeUs"/>), then its ride back along the channel.</summary>
        public static long ShownUntilUs(RoundWalk walk) => walk.Well >= 0 ? HomeUs(walk) : HomeUs(walk) + walk.RideUs;
        private readonly long[] _revealedAt;
        private readonly long[] _committedAt;
        private readonly long[] _recalledAt;
        private readonly int[] _remaining;
        private readonly bool[] _revealed;
        private readonly int[] _placeOf;
        private readonly int[] _columnOf;
        private readonly int[] _depthOf;
        private readonly List<RoundTube> _tubes = new List<RoundTube>();
        private readonly int[] _rowOf;
        private readonly List<RoundQueueItem> _rowItems = new List<RoundQueueItem>();
        private int[] _slots = Array.Empty<int>();
        private (int Pod, long At)[] _leaving = Array.Empty<(int, long)>();
        private int[][] _columns = Array.Empty<int[]>();
        private int[] _heads = Array.Empty<int>();

        // Bloom's seed (17 §8 «Bloom Семечко», FR-074): how many planted capsules stand before each column's own head; they lie
        // in _columns right after the taken pods, so a latch's depth moves on by as many.
        private int[] _fronts = Array.Empty<int>();
        private readonly long[] _seedFreedAt;
        private readonly long[] _seedRipeAt;
        private readonly long[] _seedPlantedAt;
        private readonly int[] _seedColumn;
        private readonly int[] _seedPlace;

        public RoundAnimator(RoundLevel level)
        {
            Level = level ?? throw new ArgumentNullException(nameof(level));
            _prepared = level.Prepare();
            int cells = level.CellCount;
            int pods = level.Pods.Count;
            _shown = new sbyte[cells];
            _clearedAt = new long[cells];
            _burst = new bool[cells];
            _veiled = new bool[cells];
            _cellRevealedAt = new long[cells];
            _burstVeiled = new bool[cells];
            _latched = new bool[level.Latches.Count];
            _latchOpenedAt = new long[level.Latches.Count];
            _latchPips = LatchMarks(level);
            _shutterOpenedAt = new long[level.Shutters.Count];
            _shutterCells = new int[level.Shutters.Count][];
            for (int i = 0; i < _shutterCells.Length; i++)
            {
                int material = RoundMaterial.IndexOf(level.Shutters[i].Code);
                var cellsOf = new List<int>();
                for (int c = 0; c < cells; c++)
                {
                    if (_prepared.Board[c] == material && material >= 0)
                    {
                        cellsOf.Add(c);
                    }
                }

                _shutterCells[i] = cellsOf.ToArray();
            }

            {
                int material = level.Repair == null ? -1 : RoundMaterial.IndexOf(level.Repair.Code);
                var cellsOf = new List<int>();
                for (int c = 0; c < cells && material >= 0; c++)
                {
                    if (_prepared.Board[c] == material)
                    {
                        cellsOf.Add(c);
                    }
                }

                _repairCells = cellsOf.ToArray();
            }

            _budOpenedAt = new long[level.Buds.Count];
            {
                var colour = new List<int>();
                for (int c = 0; c < cells && level.Buds.Count > 0; c++)
                {
                    if (_prepared.Board[c] >= 0)
                    {
                        colour.Add(c);
                    }
                }

                _colourCells = colour.ToArray();
            }

            _wellOpenedAt = new long[level.Wells.Count];
            _wellBefore = new int[level.Wells.Count];
            _seedFreedAt = new long[level.Seeds.Count];
            _seedRipeAt = new long[level.Seeds.Count];
            _seedPlantedAt = new long[level.Seeds.Count];
            _seedColumn = new int[level.Seeds.Count];
            _seedPlace = new int[level.Seeds.Count];
            _revealedAt = new long[pods];
            _committedAt = new long[pods];
            _recalledAt = new long[pods];
            _remaining = new int[pods];
            _revealed = new bool[pods];
            _placeOf = new int[pods];
            _columnOf = new int[pods];
            _depthOf = new int[pods];
            _rowOf = new int[pods];
        }

        public RoundLevel Level { get; }

        public int Width => Level.Width;

        public int Height => Level.Height;

        /// <summary>The display clock in µs (<see cref="SetTime"/>).</summary>
        public long Now { get; private set; }

        /// <summary>The display time of the last event seen.</summary>
        public long LastEventAt { get; private set; } = Before;

        /// <summary>The built bridge's choice, or -1.</summary>
        public int Bridge { get; private set; } = -1;

        /// <summary>When the bridge was built (display µs).</summary>
        public long BridgeAt { get; private set; } = Before;

        /// <summary>The couriers on the way, in departure order (the rules' couriers: <see cref="MatchesRules"/> counts them).</summary>
        public IReadOnlyList<RoundWalk> Walkers => _walkers;

        /// <summary>
        /// The walkers to draw: the couriers on the way, then those the rules have home already whose look still walks back,
        /// until <see cref="HomeUs"/> (the act lasts past the clear by <see cref="ClearStyles.LiveLinger"/>, the walk home at the
        /// way out's pace). Presentation only.
        /// </summary>
        public IReadOnlyList<RoundWalk> ShownWalkers
        {
            get
            {
                if (_drawnDirty)
                {
                    _drawn.Clear();
                    _drawn.AddRange(_walkers);
                    _drawn.AddRange(_homing);
                    _drawnDirty = false;
                }

                return _drawn;
            }
        }

        /// <summary>The number of places (6 after Extra Slot).</summary>
        public int PlaceCount => _slots.Length;

        public int ColumnCount => _columns.Length;

        /// <summary>Whether the board still moves: a walker on the way, or a clear's effects within <see cref="SettleUs"/>.</summary>
        public bool Busy => _walkers.Count > 0 || _homing.Count > 0 || Now - LastEventAt < SettleUs || BudOpening || WellOpening || SeedMoving;

        /// <summary>Whether a bud's opening plays now (it lasts past <see cref="SettleUs"/>).</summary>
        public bool BudOpening
        {
            get
            {
                for (int i = 0; i < _budOpenedAt.Length; i++)
                {
                    if (BudOpenSince(i) >= 0f)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>Starts over from <paramref name="timeline"/> (a new or restored attempt) at display time <paramref name="nowUs"/>.</summary>
        public void Reset(RoundTimeline timeline, long nowUs)
        {
            if (timeline == null)
            {
                throw new ArgumentNullException(nameof(timeline));
            }

            Now = nowUs;
            LastEventAt = Before;
            long offset = nowUs - timeline.Now;
            sbyte[] board = timeline.State.Board;
            for (int c = 0; c < _shown.Length; c++)
            {
                _shown[c] = board[c];
                _burst[c] = false;
                _clearedAt[c] = _prepared.Board[c] >= 0 && board[c] < 0 ? Before : -1;
                _veiled[c] = !timeline.State.Known(c);
                _cellRevealedAt[c] = Before;
                _burstVeiled[c] = false;
            }

            for (int i = 0; i < _latched.Length; i++)
            {
                _latched[i] = timeline.State.Latched != null && timeline.State.Latched[i];
                _latchOpenedAt[i] = Before;
            }

            for (int p = 0; p < _revealedAt.Length; p++)
            {
                _revealedAt[p] = Before;
                _committedAt[p] = Before;
                _recalledAt[p] = Before;
            }

            RoundState rs = timeline.State;
            _channelExit = Level.Channel != null ? rs.Channel : -1;
            _channelOpenAt = _channelExit >= 0 ? Before : NotYet;
            _channelReadyAt = Level.Channel != null && (rs.SpringReached || rs.Channel >= 0) ? Before : NotYet;
            for (int i = 0; i < _shutterOpenedAt.Length; i++)
            {
                _shutterOpenedAt[i] = rs.Shut != null && rs.Shut[i] ? NotYet : Before;
            }

            _repairedAt = Level.Repair != null && rs.Broken ? NotYet : Before;
            for (int i = 0; i < _budOpenedAt.Length; i++)
            {
                _budOpenedAt[i] = rs.BudClosed != null && rs.BudClosed[i] ? NotYet : Before;
            }

            _deliveries.Clear();
            for (int i = 0; i < _wellOpenedAt.Length; i++)
            {
                _wellOpenedAt[i] = rs.WellLeft(i) > 0 ? NotYet : Before;
                _wellBefore[i] = Level.Wells[i].Count - rs.WellLeft(i);
            }

            for (int i = 0; i < _seedRipeAt.Length; i++)
            {
                RoundSeedStage stage = rs.Seed![i];
                int parent = Level.Seeds[i].Parent;
                bool standing = Array.IndexOf(rs.Slots, parent) >= 0 || rs.Remaining[parent] > 0;
                _seedFreedAt[i] = standing && stage == RoundSeedStage.Growing ? NotYet : Before;
                _seedRipeAt[i] = stage == RoundSeedStage.Growing ? NotYet : Before;
                _seedPlantedAt[i] = stage == RoundSeedStage.Planted ? Before : NotYet;
                _seedColumn[i] = -1;
                _seedPlace[i] = -1;
            }

            _budDoneAt = long.MinValue;
            _repairSlot = Level.Repair != null && !rs.Broken ? RoundRules.Capacity - 1 : -1;

            Bridge = timeline.State.Bridge;
            BridgeAt = Before;
            _walkers.Clear();
            _homing.Clear();
            _drawnDirty = true;
            foreach (RoundCourier j in timeline.Couriers)
            {
                _walkers.Add(Walk(j.Id, j.Pod, j.Cell, j.Start + offset, j.Arrive + offset, j.Clear + offset, j.Done + offset, j.Route, j.RideUs, j.Well));
            }

            _leaving = Array.Empty<(int, long)>();
            Sync(timeline);
        }

        /// <summary>Moves the display clock to <paramref name="nowUs"/> (never back).</summary>
        public void SetTime(long nowUs)
        {
            if (nowUs > Now)
            {
                Now = nowUs;
            }

            // A walker home in the rules is drawn until its look is home too.
            for (int w = _homing.Count - 1; w >= 0; w--)
            {
                if (ShownUntilUs(_homing[w]) <= Now)
                {
                    _homing.RemoveAt(w);
                    _drawnDirty = true;
                }
            }
        }

        /// <summary>
        /// The model time stood still for <paramref name="us"/> of the display clock from display time <paramref name="fromUs"/> on
        /// (a seed's planting is open, 17 §8 «Bloom Семечко»): whoever is on the way to a cube then stands where they are, and all
        /// of their walk comes that much later; who has cleared one already walks on home.
        /// </summary>
        public void Hold(long us, long fromUs)
        {
            for (int w = 0; us > 0 && w < _walkers.Count; w++)
            {
                if (_walkers[w].Clear > fromUs)
                {
                    _walkers[w] = _walkers[w].Later(us);
                    _drawnDirty = true;
                }
            }
        }

        /// <summary>
        /// Takes a batch of the timeline's events (a command's, a booster's or an advance's <see cref="RoundTimeline.LastEvents"/>),
        /// each shown at its model time plus <paramref name="offsetUs"/>.
        /// </summary>
        public void Observe(IReadOnlyList<RoundEvent> events, long offsetUs)
        {
            for (int i = 0; i < events.Count; i++)
            {
                RoundEvent e = events[i];
                long at = e.At + offsetUs;
                LastEventAt = Math.Max(LastEventAt, at);
                switch (e.Type)
                {
                    case RoundEventType.Commit:
                        _committedAt[e.Pod] = at;
                        break;
                    case RoundEventType.Reveal:
                        _revealedAt[e.Pod] = at;
                        break;
                    case RoundEventType.Bridge:
                        _shown[e.Cell] = RoundLevel.Open;
                        BridgeAt = at;
                        break;
                    case RoundEventType.Depart:
                        _walkers.Add(Walk(e.Id, e.Pod, e.Cell, at, e.ArriveAt + offsetUs, e.ClearAt + offsetUs, e.DoneAt + offsetUs, e.Route ?? Array.Empty<int>(), e.RideUs, e.Well));
                        _drawnDirty = true;
                        break;
                    case RoundEventType.Clear when e.Well >= 0:
                        // A jump into a well: no cube goes, the well takes it.
                        _deliveries.Add(new RoundDelivery(e.Well, RoundMaterial.IndexOf(Level.Wells[e.Well].Code), at, e.Cell));
                        _budDoneAt = long.MinValue;
                        break;
                    case RoundEventType.Clear:
                    case RoundEventType.BurstClear:
                        _shown[e.Cell] = RoundLevel.Open;
                        _clearedAt[e.Cell] = at;
                        _burst[e.Cell] = e.Type == RoundEventType.BurstClear;
                        _budDoneAt = long.MinValue;

                        // A veiled cell Bloom Burst took clears unseen: it puffs away as the "?" cube (BurstVeiled).
                        _burstVeiled[e.Cell] = _veiled[e.Cell];
                        _veiled[e.Cell] = false;
                        break;
                    case RoundEventType.CellReveal:
                        _veiled[e.Cell] = false;
                        _cellRevealedAt[e.Cell] = at;
                        break;
                    case RoundEventType.LatchOpen:
                        _latched[e.Latch] = false;
                        _latchOpenedAt[e.Latch] = at;
                        break;
                    case RoundEventType.ChannelReady:
                        if (_channelReadyAt == NotYet)
                        {
                            _channelReadyAt = at;
                        }

                        break;
                    case RoundEventType.ChannelOpen:
                        _channelExit = e.Exit;
                        _channelOpenAt = at;
                        break;
                    case RoundEventType.ShutterOpen:
                        _shutterOpenedAt[e.Shutter] = at;
                        break;
                    case RoundEventType.Repair:
                        _repairedAt = at;
                        _repairSlot = e.Slot;
                        break;
                    case RoundEventType.BudOpen:
                        _budOpenedAt[e.Bud] = at;
                        break;
                    case RoundEventType.WellOpen:
                        _wellOpenedAt[e.Well] = at;
                        foreach (int c in Level.Wells[e.Well].Cells)
                        {
                            _shown[c] = RoundLevel.Open;
                        }

                        break;
                    case RoundEventType.Return:
                        for (int w = 0; w < _walkers.Count; w++)
                        {
                            if (_walkers[w].Id == e.Id)
                            {
                                if (ShownUntilUs(_walkers[w]) > Now)
                                {
                                    _homing.Add(_walkers[w]);
                                }

                                _walkers.RemoveAt(w);
                                _drawnDirty = true;
                                break;
                            }
                        }

                        break;
                    case RoundEventType.SeedRipe:
                        _seedRipeAt[e.Seed] = at;
                        _seedFreedAt[e.Seed] = Math.Min(_seedFreedAt[e.Seed], at);
                        break;
                    case RoundEventType.Plant:
                        _seedPlantedAt[e.Seed] = at;
                        _seedColumn[e.Seed] = e.Column;
                        break;
                    case RoundEventType.Complete:
                        for (int seed = 0; seed < _seedFreedAt.Length; seed++)
                        {
                            if (Level.Seeds[seed].Parent == e.Pod)
                            {
                                _seedFreedAt[seed] = Math.Min(_seedFreedAt[seed], at);
                                _seedPlace[seed] = e.Slot;
                            }
                        }

                        if (e.Slot >= 0)
                        {
                            EnsureLeaving(e.Slot + 1);
                            _leaving[e.Slot] = (e.Pod, at);
                        }

                        break;
                    case RoundEventType.Recall:
                        _recalledAt[e.Pod] = at;
                        break;
                }
            }
        }

        /// <summary>Copies the rules' places, counts, reveals and columns (call after every command and advance).</summary>
        public void Sync(RoundTimeline timeline)
        {
            RoundState s = timeline.State;
            Bridge = s.Bridge;
            if (_slots.Length != s.Slots.Length)
            {
                _slots = new int[s.Slots.Length];
            }

            EnsureLeaving(_slots.Length);
            Array.Copy(s.Slots, _slots, _slots.Length);
            Array.Copy(s.Remaining, _remaining, _remaining.Length);
            Array.Copy(s.Revealed, _revealed, _revealed.Length);
            for (int p = 0; p < _placeOf.Length; p++)
            {
                _placeOf[p] = -1;
                _columnOf[p] = -1;
                _depthOf[p] = -1;
            }

            for (int k = 0; k < _slots.Length; k++)
            {
                if (_slots[k] >= 0)
                {
                    _placeOf[_slots[k]] = k;
                }
            }

            if (_columns.Length != s.Columns.Length)
            {
                _columns = new int[s.Columns.Length][];
                _heads = new int[s.Columns.Length];
                _fronts = new int[s.Columns.Length];
            }

            for (int c = 0; c < _columns.Length; c++)
            {
                List<int> stack = s.Columns[c];
                int front = s.Front == null ? 0 : s.Front[c].Count;
                if (_columns[c] == null || _columns[c].Length != stack.Count + front)
                {
                    _columns[c] = new int[stack.Count + front];
                }

                int[] column = _columns[c];
                _heads[c] = s.Heads[c];
                _fronts[c] = front;
                stack.CopyTo(0, column, 0, _heads[c]);
                stack.CopyTo(_heads[c], column, _heads[c] + front, stack.Count - _heads[c]);
                if (front > 0)
                {
                    s.Front![c].CopyTo(column, _heads[c]);
                }

                for (int k = _heads[c]; k < column.Length; k++)
                {
                    _columnOf[column[k]] = c;
                    _depthOf[column[k]] = k - _heads[c];
                }
            }
        }

        // ---- The board ----

        /// <summary>The material a cell shows now (<see cref="RoundMaterial.Index"/>), <see cref="RoundLevel.Open"/> or <see cref="RoundLevel.Wall"/>.</summary>
        public int MaterialAt(int cell) => _shown[cell];

        /// <summary>The material a cell had in the level (its cleared look), or a negative value for a cell without one.</summary>
        public int OriginalMaterial(int cell) => _prepared.Board[cell];

        /// <summary>When the cell's cube was cleared (display µs), <see cref="Before"/> for one cleared before, or -1.</summary>
        public long ClearedAt(int cell) => _clearedAt[cell];

        /// <summary>Whether the cell's cube was cleared by Bloom Burst (it puffs away instead of being eaten).</summary>
        public bool Burst(int cell) => _burst[cell];

        /// <summary>
        /// Whether the cell is drawn as the hidden cell's neutral "?" cube now (17 §8 «Скрытые клетки»): a hidden cell whose
        /// <c>cellReveal</c> has not been seen, or whose reveal's display time is still ahead of <see cref="Now"/>. Its material
        /// stays unknown to the player until then (Bloom Burst cannot pick it).
        /// </summary>
        public bool Veiled(int cell) => _veiled[cell] || _cellRevealedAt[cell] > Now;

        /// <summary>Whether Bloom Burst took the cell while it was still veiled: its puff is the "?" cube.</summary>
        public bool BurstVeiled(int cell) => _burstVeiled[cell];

        /// <summary>When the hidden cell revealed during play (display µs), or <see cref="Before"/>.</summary>
        public long CellRevealedAt(int cell) => _cellRevealedAt[cell];

        /// <summary>
        /// Seconds since the cell's reveal at <see cref="Now"/> while its pop plays (<see cref="CellRevealUs"/>), else -1: the
        /// painters scale its cube by <see cref="RoundLook.CellRevealScale"/> and fade the "?" over it by
        /// <see cref="RoundLook.CellRevealVeil"/>.
        /// </summary>
        public float CellRevealSince(int cell)
        {
            long at = _cellRevealedAt[cell];
            if (at == Before || at > Now || Now - at >= CellRevealUs)
            {
                return -1f;
            }

            return (Now - at) / 1_000_000f;
        }

        // ---- The water channel (17 §8 «Drop Водный канал», FR-069; the owner's look A of 2026-11-05) ----

        /// <summary>Whether the level has the water channel.</summary>
        public bool HasChannel => Level.Channel != null;

        /// <summary>When the channel became ready (display µs): <see cref="Before"/> when it was before the animator started, <see cref="NotYet"/>.</summary>
        public long ChannelReadyAt => _channelReadyAt;

        /// <summary>Whether the channel is shown ready now (its spring reached, the exits asking for the choice until one is chosen).</summary>
        public bool ChannelReady => _channelReadyAt <= Now;

        /// <summary>The chosen exit as shown now (its <c>channelOpen</c> seen and not ahead of <see cref="Now"/>), or -1.</summary>
        public int ChannelExit => _channelOpenAt <= Now ? _channelExit : -1;

        /// <summary>When the exit was chosen (display µs), <see cref="Before"/> or <see cref="NotYet"/>.</summary>
        public long ChannelOpenAt => _channelOpenAt;

        /// <summary>Seconds since <paramref name="at"/> at <see cref="Now"/>: a large value for <see cref="Before"/>, negative for <see cref="NotYet"/> or ahead.</summary>
        public float SecondsSince(long at) => at == Before ? 1000f : at >= NotYet ? -1f : (Now - at) / 1_000_000f;

        // ---- The wooden shutters (17 §8 «Twig Деревянные створки», FR-070; the owner's look B of 2026-11-05) ----

        /// <summary>The level's shutters (<see cref="RoundLevel.Shutters"/>).</summary>
        public int ShutterCount => _shutterOpenedAt.Length;

        /// <summary>Whether shutter <paramref name="shutter"/> is drawn closed now: its <c>shutterOpen</c> not seen, or still ahead of <see cref="Now"/>.</summary>
        public bool ShutterClosed(int shutter) => _shutterOpenedAt[shutter] > Now;

        /// <summary>When the shutter opened (display µs), <see cref="Before"/> or <see cref="NotYet"/>.</summary>
        public long ShutterOpenedAt(int shutter) => _shutterOpenedAt[shutter];

        /// <summary>Seconds since the shutter opened while its opening plays (<see cref="ShutterOpenUs"/>), else -1.</summary>
        public float ShutterOpenSince(int shutter)
        {
            long at = _shutterOpenedAt[shutter];
            if (at == Before || at > Now || Now - at >= ShutterOpenUs)
            {
                return -1f;
            }

            return (Now - at) / 1_000_000f;
        }

        /// <summary>Whether the shutter's lid is drawn now: closed, or opening.</summary>
        public bool ShutterShown(int shutter) => ShutterClosed(shutter) || ShutterOpenSince(shutter) >= 0f;

        /// <summary>The cells of the shutter's material on the level's board (its count counts their clears anywhere).</summary>
        public IReadOnlyList<int> ShutterCells(int shutter) => _shutterCells[shutter];

        /// <summary>
        /// The count shown on shutter <paramref name="shutter"/>'s tag now (the rules' <see cref="RoundState.ShutterLeft"/> at the
        /// display clock): its count less its material's cubes cleared by <see cref="Now"/>, never under 0.
        /// </summary>
        public int ShutterLeft(int shutter)
        {
            int done = 0;
            foreach (int c in _shutterCells[shutter])
            {
                long at = _clearedAt[c];
                if (at != -1 && at <= Now)
                {
                    done++;
                }
            }

            return Math.Max(0, Level.Shutters[shutter].Count - done - Delivered(RoundMaterial.IndexOf(Level.Shutters[shutter].Code)));
        }

        // ---- Twig's repair of the fifth place (17 §8 «Twig Ремонт пятого места», FR-071; the owner's look B of 2026-12-13) ----

        /// <summary>Whether the level has Twig's repair of the fifth place.</summary>
        public bool HasRepair => Level.Repair != null;

        /// <summary>Whether the fifth place is drawn broken now (boarded up): its <c>repair</c> not seen, or still ahead of <see cref="Now"/>.</summary>
        public bool RepairBroken => HasRepair && _repairedAt > Now;

        /// <summary>When the fifth place was repaired (display µs), <see cref="Before"/> or <see cref="NotYet"/>.</summary>
        public long RepairedAt => _repairedAt;

        /// <summary>Seconds since the repair while it plays (<see cref="RepairUs"/>), else -1.</summary>
        public float RepairSince()
        {
            if (_repairedAt == Before || _repairedAt > Now || Now - _repairedAt >= RepairUs)
            {
                return -1f;
            }

            return (Now - _repairedAt) / 1_000_000f;
        }

        /// <summary>
        /// The place the broken or repairing fifth place is drawn at: the rules' added place once repaired (4 without
        /// boosters), else the one after the places the rules hold (<see cref="PlaceCount"/>); -1 without a repair or once the
        /// repair has played.
        /// </summary>
        public int RepairPlace => !HasRepair ? -1 : _repairedAt == NotYet ? PlaceCount : _repairedAt > Now || RepairSince() >= 0f ? _repairSlot : -1;

        /// <summary>The places the row is laid out for: the rules' places and, while the fifth is broken, that one too.</summary>
        public int RowPlaces => HasRepair && _repairedAt == NotYet ? PlaceCount + 1 : PlaceCount;

        /// <summary>The cells of the repair's material on the level's board (its count counts their clears anywhere).</summary>
        public IReadOnlyList<int> RepairCells => _repairCells;

        /// <summary>
        /// The count shown on the broken place's tag now (the rules' <see cref="RoundState.RepairLeft"/> at the display clock):
        /// its count less its material's cubes cleared by <see cref="Now"/>, never under 0; 0 without a repair.
        /// </summary>
        public int RepairLeft
        {
            get
            {
                if (!HasRepair)
                {
                    return 0;
                }

                int done = 0;
                foreach (int c in _repairCells)
                {
                    long at = _clearedAt[c];
                    if (at != -1 && at <= Now)
                    {
                        done++;
                    }
                }

                return Math.Max(0, Level.Repair!.Count - done - Delivered(RoundMaterial.IndexOf(Level.Repair.Code)));
            }
        }

        /// <summary>When the repair last counted a cube (display µs, at or before <see cref="Now"/>; <see cref="Before"/> for none since the start).</summary>
        public long RepairCountedAt
        {
            get
            {
                long last = Before;
                foreach (int c in _repairCells)
                {
                    long at = _clearedAt[c];
                    if (at != -1 && at <= Now && at > last)
                    {
                        last = at;
                    }
                }

                return HasRepair ? Math.Max(last, DeliveredAt(RoundMaterial.IndexOf(Level.Repair!.Code))) : last;
            }
        }

        /// <summary>When the shutter last counted a cube (display µs, at or before <see cref="Now"/>; <see cref="Before"/> for none since the start).</summary>
        public long ShutterCountedAt(int shutter)
        {
            long last = Before;
            foreach (int c in _shutterCells[shutter])
            {
                long at = _clearedAt[c];
                if (at != -1 && at <= Now && at > last)
                {
                    last = at;
                }
            }

            return Math.Max(last, DeliveredAt(RoundMaterial.IndexOf(Level.Shutters[shutter].Code)));
        }

        // ---- Bloom's closed buds (17 §8 «Bloom Закрытый бутон», FR-072; the owner's look A of 2026-12-24) ----

        /// <summary>The level's buds (<see cref="RoundLevel.Buds"/>).</summary>
        public int BudCount => _budOpenedAt.Length;

        /// <summary>Whether bud <paramref name="bud"/> is drawn closed now: its <c>budOpen</c> not seen, or still ahead of <see cref="Now"/>.</summary>
        public bool BudClosed(int bud) => _budOpenedAt[bud] > Now;

        /// <summary>When the bud opened (display µs), <see cref="Before"/> or <see cref="NotYet"/>.</summary>
        public long BudOpenedAt(int bud) => _budOpenedAt[bud];

        /// <summary>Seconds since the bud opened while its opening plays (<see cref="BudOpenUs"/>), else -1.</summary>
        public float BudOpenSince(int bud)
        {
            long at = _budOpenedAt[bud];
            if (at == Before || at > Now || Now - at >= BudOpenUs)
            {
                return -1f;
            }

            return (Now - at) / 1_000_000f;
        }

        /// <summary>Whether the bud is drawn now: closed, or opening.</summary>
        public bool BudShown(int bud) => BudClosed(bud) || BudOpenSince(bud) >= 0f;

        /// <summary>Whether <paramref name="cell"/> lies under a bud drawn closed now (its cube is hidden by the leaves, no target).</summary>
        public bool UnderClosedBud(int cell)
        {
            for (int i = 0; i < _budOpenedAt.Length; i++)
            {
                if (_budOpenedAt[i] > Now && Contains(Level.Buds[i].Cells, cell))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// The work of any material shown done by <see cref="Now"/> (the rules' <c>RoundState.WorkDone</c> at the display clock):
        /// the colour cells of the start board whose clear has been drawn.
        /// </summary>
        public int BudWorkDone
        {
            get
            {
                Count();
                return _budDone;
            }
        }

        /// <summary>
        /// The count shown on bud <paramref name="bud"/>'s counter now (the rules' <see cref="RoundState.BudLeft"/> at the display
        /// clock): its count less the cubes of any material cleared by <see cref="Now"/>, never under 0.
        /// </summary>
        public int BudLeft(int bud) => Math.Max(0, Level.Buds[bud].Count - BudWorkDone);

        /// <summary>When a bud last counted a cube (display µs, at or before <see cref="Now"/>; <see cref="Before"/> for none since the start).</summary>
        public long BudCountedAt
        {
            get
            {
                Count();
                return _budCounted;
            }
        }

        /// <summary>The colour cells of the level's start board (every bud counts their clears).</summary>
        public IReadOnlyList<int> ColourCells => _colourCells;

        private void Count()
        {
            if (_budDoneAt == Now)
            {
                return;
            }

            int done = 0;
            long last = Before;
            foreach (int c in _colourCells)
            {
                long at = _clearedAt[c];
                if (at != -1 && at <= Now)
                {
                    done++;
                    if (at > last)
                    {
                        last = at;
                    }
                }
            }

            _budDone = done + Delivered(-1);
            _budCounted = Math.Max(last, DeliveredAt(-1));
            _budDoneAt = Now;
        }

        // ---- Drop's wells (17 §8 «Drop Колодец», FR-073; the owner's look B1 of 2026-12-27) ----

        /// <summary>The level's wells (<see cref="RoundLevel.Wells"/>).</summary>
        public int WellCount => _wellOpenedAt.Length;

        /// <summary>The deliveries seen since the animator started, in their order (one may still be ahead of <see cref="Now"/>).</summary>
        public IReadOnlyList<RoundDelivery> Deliveries => _deliveries;

        /// <summary>Whether well <paramref name="well"/> still takes deliveries as drawn now: its <c>wellOpen</c> not seen, or still ahead of <see cref="Now"/>.</summary>
        public bool WellClosed(int well) => _wellOpenedAt[well] > Now;

        /// <summary>When the well was full (display µs), <see cref="Before"/> or <see cref="NotYet"/>.</summary>
        public long WellOpenedAt(int well) => _wellOpenedAt[well];

        /// <summary>Seconds since the well was full while its finish plays (<see cref="WellOpenUs"/>), else -1.</summary>
        public float WellOpenSince(int well)
        {
            long at = _wellOpenedAt[well];
            return at == Before || at > Now || Now - at >= WellOpenUs ? -1f : (Now - at) / 1_000_000f;
        }

        /// <summary>Whether the well is drawn now: still taking deliveries, or its finish playing.</summary>
        public bool WellShown(int well) => WellClosed(well) || WellOpenSince(well) >= 0f;

        /// <summary>Whether a well's finish plays now (it lasts past <see cref="SettleUs"/>).</summary>
        public bool WellOpening
        {
            get
            {
                for (int i = 0; i < _wellOpenedAt.Length; i++)
                {
                    if (WellOpenSince(i) >= 0f)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>The number shown on well <paramref name="well"/> now (the rules' <see cref="RoundState.WellLeft"/> at the display clock).</summary>
        public int WellLeft(int well)
        {
            int done = _wellBefore[well];
            foreach (RoundDelivery d in _deliveries)
            {
                done += d.Well == well && d.At <= Now ? 1 : 0;
            }

            return Math.Max(0, Level.Wells[well].Count - done);
        }

        /// <summary>The share of well <paramref name="well"/>'s water shown now, 0 to 1: each delivery raises it over <see cref="WellLook.RiseSeconds"/>.</summary>
        public float WellFull(int well)
        {
            float done = _wellBefore[well];
            foreach (RoundDelivery d in _deliveries)
            {
                if (d.Well == well && d.At <= Now)
                {
                    float k = Math.Min(1f, (Now - d.At) / (float)WellRiseUs);
                    done += k * k * (3f - (2f * k));
                }
            }

            return Math.Min(1f, done / Math.Max(1, Level.Wells[well].Count));
        }

        /// <summary>When well <paramref name="well"/> last took a delivery (display µs, at or before <see cref="Now"/>; <see cref="Before"/> for none since the start).</summary>
        public long WellFilledAt(int well)
        {
            long last = Before;
            foreach (RoundDelivery d in _deliveries)
            {
                if (d.Well == well && d.At <= Now && d.At > last)
                {
                    last = d.At;
                }
            }

            return last;
        }

        // The deliveries of a material (-1: of any) shown by now, those before the start included: they count as cleared cubes.
        private int Delivered(int material)
        {
            int done = 0;
            for (int i = 0; i < _wellBefore.Length; i++)
            {
                done += material < 0 || RoundMaterial.IndexOf(Level.Wells[i].Code) == material ? _wellBefore[i] : 0;
            }

            foreach (RoundDelivery d in _deliveries)
            {
                done += (material < 0 || d.Material == material) && d.At <= Now ? 1 : 0;
            }

            return done;
        }

        private long DeliveredAt(int material)
        {
            long last = Before;
            foreach (RoundDelivery d in _deliveries)
            {
                if ((material < 0 || d.Material == material) && d.At <= Now && d.At > last)
                {
                    last = d.At;
                }
            }

            return last;
        }

        private static bool Contains(IReadOnlyList<int> sorted, int cell)
        {
            int lo = 0, hi = sorted.Count - 1;
            while (lo <= hi)
            {
                int mid = (lo + hi) >> 1;
                int v = sorted[mid];
                if (v == cell)
                {
                    return true;
                }

                if (v < cell)
                {
                    lo = mid + 1;
                }
                else
                {
                    hi = mid - 1;
                }
            }

            return false;
        }

        // ---- Latches and their keys (17 §8, FR-068; the owner's look of 2026-11-01) ----

        /// <summary>The level's latches (<see cref="RoundLevel.Latches"/>).</summary>
        public int LatchCount => _latched.Length;

        /// <summary>Whether latch <paramref name="latch"/> is drawn closed now: its <c>latchOpen</c> not seen, or still ahead of <see cref="Now"/>.</summary>
        public bool LatchClosed(int latch) => _latched[latch] || _latchOpenedAt[latch] > Now;

        /// <summary>When the latch opened during play (display µs), or <see cref="Before"/>.</summary>
        public long LatchOpenedAt(int latch) => _latchOpenedAt[latch];

        /// <summary>
        /// Seconds since the latch opened at <see cref="Now"/> while its opening plays (<see cref="LatchOpenUs"/>), else -1: the
        /// painters lift the key off its cell, spring the padlock open and let the acorn hero hop off the pod.
        /// </summary>
        public float LatchOpenSince(int latch)
        {
            long at = _latchOpenedAt[latch];
            if (_latched[latch] || at == Before || at > Now || Now - at >= LatchOpenUs)
            {
                return -1f;
            }

            return (Now - at) / 1_000_000f;
        }

        /// <summary>Whether the latch (its padlock and key) is drawn now: closed, or opening.</summary>
        public bool LatchShown(int latch) => LatchClosed(latch) || LatchOpenSince(latch) >= 0f;

        /// <summary>
        /// The pod latch <paramref name="latch"/> holds: the one right behind it in its column (<see cref="RoundLatch.Depth"/>
        /// of the level's tray; the pods a latch holds keep their places, so it is the same pod all level long).
        /// </summary>
        public int HeldPod(int latch)
        {
            RoundLatch l = Level.Latches[latch];
            return Level.Tray[l.Column][l.Depth];
        }

        /// <summary>The material of the pod latch <paramref name="latch"/> holds (its key's colour), or -1 for a hidden pod (a brass key).</summary>
        public int KeyMaterial(int latch) => KeyMaterial(Level, latch);

        /// <summary>
        /// The white pips on latch <paramref name="latch"/>'s padlock and key: 0 when no other latch of the level holds a pod of
        /// its colour (the colour tells them apart), else its place among those latches, 1 to 3.
        /// </summary>
        public int LatchPips(int latch) => _latchPips[latch];

        /// <summary>The material of the pod <paramref name="level"/>'s latch <paramref name="latch"/> holds, or -1 for a hidden pod (<see cref="KeyMaterial(int)"/>).</summary>
        public static int KeyMaterial(RoundLevel level, int latch)
        {
            RoundLatch l = level.Latches[latch];
            RoundPod pod = level.Pods[level.Tray[l.Column][l.Depth]];
            return pod.Mystery != RoundMystery.None ? -1 : RoundMaterial.IndexOf(pod.Code);
        }

        /// <summary>The pips of <paramref name="level"/>'s latch <paramref name="latch"/> (<see cref="LatchPips(int)"/>).</summary>
        public static int LatchPipsOf(RoundLevel level, int latch) => LatchMarks(level)[latch];

        private static int[] LatchMarks(RoundLevel level)
        {
            int n = level.Latches.Count;
            var pips = new int[n];
            for (int i = 0; i < n; i++)
            {
                int colour = KeyMaterial(level, i);
                int before = 0;
                int same = 0;
                for (int j = 0; j < n; j++)
                {
                    if (j != i && KeyMaterial(level, j) == colour)
                    {
                        same++;
                        before += j < i ? 1 : 0;
                    }
                }

                pips[i] = same == 0 ? 0 : Math.Min(3, before + 1);
            }

            return pips;
        }

        /// <summary>The latch whose key lies on <paramref name="cell"/>, or -1.</summary>
        public int LatchOfKey(int cell)
        {
            IReadOnlyList<RoundLatch> latches = Level.Latches;
            for (int i = 0; i < latches.Count; i++)
            {
                if (latches[i].Key == cell)
                {
                    return i;
                }
            }

            return -1;
        }

        // ---- Bloom's seeds (17 §8 «Bloom Семечко», FR-074) ----

        public int SeedCount => _seedRipeAt.Length;

        /// <summary>
        /// The pod seed <paramref name="seed"/> still grows on (its sprout is drawn on that pod, in its column, on its way and in its
        /// place), or -1 once that pod has left its place or the seed is planted.
        /// </summary>
        public int SeedPod(int seed) => _seedFreedAt[seed] <= Now ? -1 : Level.Seeds[seed].Parent;

        /// <summary>When the sprout left its pod for Bloom's hands (display µs), or <see cref="NotYet"/>.</summary>
        public long SeedFreedAt(int seed) => _seedFreedAt[seed];

        /// <summary>The place its pod left (the sprout hops up from there), or -1.</summary>
        public int SeedPlace(int seed) => _seedPlace[seed];

        /// <summary>When the capsule was planted (display µs), or <see cref="NotYet"/>.</summary>
        public long SeedPlantedAt(int seed) => _seedPlantedAt[seed];

        /// <summary>The column the capsule was planted in during play, or -1.</summary>
        public int SeedColumn(int seed) => _seedColumn[seed];

        /// <summary>Whether the seed's two columns are still marked: its capsule is not planted yet.</summary>
        public bool SeedWaits(int seed) => _seedPlantedAt[seed] > Now;

        /// <summary>Whether the capsule is on its way from Bloom's hands to its column: it is drawn there only after.</summary>
        public bool SeedFlies(int seed) => _seedPlantedAt[seed] <= Now && Now < _seedPlantedAt[seed] + SeedFlyUs + SeedSettleUs;

        /// <summary>The seed whose capsule <paramref name="pod"/> is, or -1.</summary>
        public int SeedOfCapsule(int pod)
        {
            for (int i = 0; i < Level.Seeds.Count; i++)
            {
                if (Level.Seeds[i].Child == pod)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// When seed <paramref name="seed"/>'s planting shows: once it is ripe, its sprout is in Bloom's hands and the capsule
        /// planted before it has settled; <see cref="NotYet"/> before.
        /// </summary>
        public long SeedChoiceAt(int seed)
        {
            if (_seedRipeAt[seed] >= NotYet)
            {
                return NotYet;
            }

            long at = Math.Max(_seedRipeAt[seed], _seedFreedAt[seed] + SeedHopUs);
            for (int i = 0; i < SeedCount; i++)
            {
                if (i < seed && _seedPlantedAt[i] >= NotYet && _seedRipeAt[i] < NotYet)
                {
                    return NotYet;
                }

                if (i != seed && _seedPlantedAt[i] < NotYet)
                {
                    at = Math.Max(at, _seedPlantedAt[i] + SeedFlyUs + SeedSettleUs);
                }
            }

            return at;
        }

        /// <summary>Whether a sprout, a new pod or Bloom is on the move: from its leaving its pod, from its planting's opening, from the planting.</summary>
        public bool SeedMoving
        {
            get
            {
                for (int i = 0; i < SeedCount; i++)
                {
                    long choice = SeedChoiceAt(i), planted = _seedPlantedAt[i];
                    if ((_seedFreedAt[i] <= Now && Now < _seedFreedAt[i] + SeedHopUs)
                        || (choice < NotYet && planted >= NotYet && Now < choice + SeedHopUs)
                        || (planted <= Now && Now < planted + SeedFlyUs + SeedSettleUs))
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>The seed the player plants now (the rules' first ripe one, once its planting shows), or -1.</summary>
        public int ChoosingSeed
        {
            get
            {
                for (int i = 0; i < SeedCount; i++)
                {
                    if (_seedPlantedAt[i] >= NotYet && SeedChoiceAt(i) <= Now)
                    {
                        return i;
                    }
                }

                return -1;
            }
        }

        /// <summary>
        /// Rows column <paramref name="column"/> has made free before its top pod: one while the capsule may be planted there, so
        /// that the player sees where it would stand.
        /// </summary>
        public int RoomIn(int column)
        {
            int seed = ChoosingSeed;
            return seed >= 0 && (Level.Seeds[seed].Columns[0] == column || Level.Seeds[seed].Columns[1] == column) ? 1 : 0;
        }

        /// <summary>
        /// Column <paramref name="column"/>'s queue as drawn (FR-068), top first, into <paramref name="into"/> (cleared): its
        /// waiting pods with every shown latch (<see cref="LatchShown"/>) of the column at its place among them, a latch
        /// just before the pod at its depth, each item at its row; at most <paramref name="maxRows"/> rows (0: all). A latch
        /// shares the row of the pod it holds (<see cref="RoundQueueItem.Holds"/>: the padlock is drawn on that pod); an
        /// opening latch whose pod has already left is drawn over the row it stood in, taking none; a closed latch with no
        /// pod right behind it takes a row of its own. While a capsule may be planted in the column everything stands a row
        /// lower (<see cref="RoomIn"/>).
        /// </summary>
        public void ColumnItems(int column, int maxRows, List<RoundQueueItem> into)
        {
            into.Clear();
            int head = _heads[column];
            int front = _fronts[column];
            int waiting = _columns[column].Length - head;
            int limit = maxRows > 0 ? maxRows : int.MaxValue;
            IReadOnlyList<RoundLatch> latches = Level.Latches;
            int row = RoomIn(column);
            for (int k = 0; k <= waiting && row < limit; k++)
            {
                // The latches standing before the pod at depth k (an opening one the head has passed stays on top).
                for (int depth = 0; depth < 64 && latches.Count > 0; depth++)
                {
                    int found = -1;
                    for (int i = 0; i < latches.Count; i++)
                    {
                        if (latches[i].Column == column && LatchShown(i) && Math.Max(0, latches[i].Depth + front - head) == k
                            && (found < 0 || latches[i].Depth < latches[found].Depth) && !Listed(into, i))
                        {
                            found = i;
                        }
                    }

                    if (found < 0 || row >= limit)
                    {
                        break;
                    }

                    bool holds = k < waiting && head + k == latches[found].Depth + front;
                    into.Add(new RoundQueueItem(true, found, k, row, holds));
                    if (!holds && LatchClosed(found))
                    {
                        row++;
                    }
                }

                if (k < waiting && row < limit)
                {
                    into.Add(new RoundQueueItem(false, _columns[column][head + k], k, row++));
                }
            }
        }

        /// <summary>
        /// Whether the queue item at <paramref name="index"/> of <paramref name="items"/> (<see cref="ColumnItems"/>) stands
        /// behind a latch still drawn closed: such a pod is no top pod, drawn as a waiting one, and takes no tap.
        /// </summary>
        public bool HeldBehind(IReadOnlyList<RoundQueueItem> items, int index)
        {
            for (int k = 0; k < index && k < items.Count; k++)
            {
                if (items[k].IsLatch && LatchClosed(items[k].Id))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool Listed(List<RoundQueueItem> items, int latch)
        {
            foreach (RoundQueueItem item in items)
            {
                if (item.IsLatch && item.Id == latch)
                {
                    return true;
                }
            }

            return false;
        }

        // ---- Pods, places and columns ----

        /// <summary>The pod's unsent count, as the rules hold it (a courier takes one at its departure).</summary>
        public int Remaining(int pod) => _remaining[pod];

        public bool Revealed(int pod) => _revealed[pod];

        /// <summary>When the pod revealed during play (display µs), or <see cref="Before"/>.</summary>
        public long RevealedAt(int pod) => _revealedAt[pod];

        /// <summary>When the pod took its place (display µs), or <see cref="Before"/>.</summary>
        public long CommittedAt(int pod) => _committedAt[pod];

        /// <summary>When Return sent the pod back to its column (display µs), or <see cref="Before"/>.</summary>
        public long RecalledAt(int pod) => _recalledAt[pod];

        /// <summary>The pod in place <paramref name="place"/>, or -1.</summary>
        public int PodIn(int place) => _slots[place];

        /// <summary>The place the pod is in, or -1.</summary>
        public int PlaceOf(int pod) => _placeOf[pod];

        /// <summary>The pod that last left place <paramref name="place"/> and when (its puff), or (-1, <see cref="Before"/>).</summary>
        public (int Pod, long At) Leaving(int place) => place < _leaving.Length ? _leaving[place] : (-1, Before);

        /// <summary>
        /// Column <paramref name="column"/>'s pods top first, the taken ones before <see cref="Head"/>; a planted capsule (17 §8
        /// «Bloom Семечко») stands before the pods it was planted on.
        /// </summary>
        public IReadOnlyList<int> Column(int column) => _columns[column];

        /// <summary>The index of column <paramref name="column"/>'s top pod in <see cref="Column"/>.</summary>
        public int Head(int column) => _heads[column];

        /// <summary>How many pods still wait in column <paramref name="column"/>.</summary>
        public int Waiting(int column) => _columns[column].Length - _heads[column];

        /// <summary>The pod at <paramref name="depth"/> (0 = the top) of column <paramref name="column"/>, or -1.</summary>
        public int At(int column, int depth)
        {
            int k = _heads[column] + depth;
            return depth >= 0 && k < _columns[column].Length ? _columns[column][k] : -1;
        }

        /// <summary>The column a waiting pod is in, or -1.</summary>
        public int ColumnOf(int pod) => _columnOf[pod];

        /// <summary>A waiting pod's depth in its column (0 = the top), or -1.</summary>
        public int DepthOf(int pod) => _depthOf[pod];

        /// <summary>The pods linked with <paramref name="pod"/> (itself included), in pod order.</summary>
        public IReadOnlyList<int> GroupOf(int pod) => _prepared.Groups[pod];

        /// <summary>The material of a pod (<see cref="RoundMaterial.Index"/>).</summary>
        public int MaterialOf(int pod) => _prepared.Colours[pod];

        /// <summary>
        /// The link tubes to draw now (FR-043): each linked pair whose members both stand in the places, or both wait in the
        /// columns within the <paramref name="shownRows"/> rows the tray shows (<see cref="RowOf"/>: a latch with a row of its own
        /// counts). The list is reused between calls.
        /// </summary>
        public IReadOnlyList<RoundTube> Tubes(int shownRows)
        {
            _tubes.Clear();
            int[][] groups = _prepared.Groups;
            bool rows = false;
            for (int p = 0; p < groups.Length; p++)
            {
                int[] group = groups[p];
                if (group.Length < 2 || group[0] != p)
                {
                    continue;
                }

                if (!rows)
                {
                    FillRows();
                    rows = true;
                }

                for (int m = 1; m < group.Length; m++)
                {
                    int a = group[m - 1];
                    int b = group[m];
                    if (_placeOf[a] >= 0 && _placeOf[b] >= 0)
                    {
                        _tubes.Add(new RoundTube(a, b, RoundTubePlace.Places));
                    }
                    else if (_rowOf[a] >= 0 && _rowOf[b] >= 0 && _rowOf[a] < shownRows && _rowOf[b] < shownRows)
                    {
                        _tubes.Add(new RoundTube(a, b, RoundTubePlace.Columns));
                    }
                }
            }

            return _tubes;
        }

        /// <summary>
        /// The row a waiting pod is drawn in (<see cref="ColumnItems"/>: its depth plus the latches before it that take a row of
        /// their own), or -1 for a pod not waiting in a column.
        /// </summary>
        public int RowOf(int pod)
        {
            FillRows();
            return _rowOf[pod];
        }

        /// <summary>
        /// The linked pairs whose partner waits deeper than the <paramref name="shownRows"/> rows the tray shows, into
        /// <paramref name="into"/> (cleared; the owner's phone report and reviews of 2026-11-02): each pair waiting in two
        /// columns, one member shown and the other not, once, in group order. A pair both shown has its tube
        /// (<see cref="Tubes"/>) and no mark; a pair both hidden, or in the places, none.
        /// </summary>
        public void LinkMarks(int shownRows, List<RoundLinkMark> into)
        {
            into.Clear();
            int[][] groups = _prepared.Groups;
            bool rows = false;
            for (int p = 0; p < groups.Length; p++)
            {
                int[] group = groups[p];
                if (group.Length < 2 || group[0] != p)
                {
                    continue;
                }

                if (!rows)
                {
                    FillRows();
                    rows = true;
                }

                for (int m = 1; m < group.Length; m++)
                {
                    int a = group[m - 1];
                    int b = group[m];
                    if (_rowOf[a] < 0 || _rowOf[b] < 0 || _columnOf[a] == _columnOf[b])
                    {
                        continue;
                    }

                    bool aShown = _rowOf[a] < shownRows;
                    bool bShown = _rowOf[b] < shownRows;
                    if (aShown == bShown)
                    {
                        continue;
                    }

                    int shown = aShown ? a : b;
                    int hidden = aShown ? b : a;
                    into.Add(new RoundLinkMark(shown, _columnOf[shown], hidden, _columnOf[hidden], _rowOf[hidden], _prepared.Colours[shown]));
                }
            }
        }

        /// <summary>Each waiting pod's drawn row (<see cref="ColumnItems"/>), -1 for the others.</summary>
        private void FillRows()
        {
            for (int p = 0; p < _rowOf.Length; p++)
            {
                _rowOf[p] = -1;
            }

            for (int c = 0; c < _columns.Length; c++)
            {
                ColumnItems(c, 0, _rowItems);
                foreach (RoundQueueItem item in _rowItems)
                {
                    if (!item.IsLatch)
                    {
                        _rowOf[item.Id] = item.Row;
                    }
                }
            }
        }

        /// <summary>
        /// Whether what the animator shows equals the rules' state of <paramref name="timeline"/> (the playtest check, T031):
        /// the board, the places, the counts, the reveals and the columns, and no walker once nothing is pending.
        /// </summary>
        public bool ShowsRulesState(RoundTimeline timeline, out string difference)
        {
            RoundState s = timeline.State;
            for (int c = 0; c < _shown.Length; c++)
            {
                if (_shown[c] != s.Board[c])
                {
                    difference = Diagnostic("cell {0} shows {1}, the rules hold {2}", c, _shown[c], s.Board[c]);
                    return false;
                }

                if (_veiled[c] != (s.Board[c] >= 0 && !s.Known(c)))
                {
                    difference = Diagnostic("cell {0}: veiled {1}, the rules hold {2}", c, _veiled[c], !s.Known(c));
                    return false;
                }
            }

            if (_slots.Length != s.Slots.Length)
            {
                difference = Diagnostic("{0} places shown, the rules hold {1}", _slots.Length, s.Slots.Length);
                return false;
            }

            for (int k = 0; k < _slots.Length; k++)
            {
                if (_slots[k] != s.Slots[k])
                {
                    difference = Diagnostic("place {0} shows pod {1}, the rules hold {2}", k, _slots[k], s.Slots[k]);
                    return false;
                }
            }

            for (int p = 0; p < _remaining.Length; p++)
            {
                if (_remaining[p] != s.Remaining[p] || _revealed[p] != s.Revealed[p])
                {
                    difference = Diagnostic("pod {0} differs", p);
                    return false;
                }
            }

            for (int c = 0; c < _heads.Length; c++)
            {
                if (_heads[c] != s.Heads[c])
                {
                    difference = Diagnostic("column {0}: its head differs", c);
                    return false;
                }

                if (Waiting(c) != s.WaitingCount(c) || (s.Front != null && s.Front[c].Count > 0 && At(c, 0) != s.Front[c][0]))
                {
                    difference = Diagnostic("column {0}: its waiting pods differ", c);
                    return false;
                }
            }

            for (int i = 0; i < _latched.Length; i++)
            {
                if (_latched[i] != (s.Latched != null && s.Latched[i]))
                {
                    difference = Diagnostic("latch {0}: closed {1}, the rules differ", i, _latched[i]);
                    return false;
                }
            }

            if (_channelExit != (Level.Channel != null ? s.Channel : -1))
            {
                difference = Diagnostic("channel: exit {0} shown, the rules hold {1}", _channelExit, s.Channel);
                return false;
            }

            for (int i = 0; i < _shutterOpenedAt.Length; i++)
            {
                if ((_shutterOpenedAt[i] == NotYet) != (s.Shut != null && s.Shut[i]))
                {
                    difference = Diagnostic("shutter {0}: closed {1}, the rules differ", i, _shutterOpenedAt[i] == NotYet);
                    return false;
                }
            }

            for (int i = 0; i < _budOpenedAt.Length; i++)
            {
                if ((_budOpenedAt[i] == NotYet) != (s.BudClosed != null && s.BudClosed[i]))
                {
                    difference = Diagnostic("bud {0}: closed {1}, the rules differ", i, _budOpenedAt[i] == NotYet);
                    return false;
                }
            }

            for (int i = 0; i < _wellOpenedAt.Length; i++)
            {
                int left = Level.Wells[i].Count - _wellBefore[i];
                foreach (RoundDelivery d in _deliveries)
                {
                    left -= d.Well == i ? 1 : 0;
                }

                if (left != s.WellLeft(i) || (_wellOpenedAt[i] == NotYet) != (s.WellLeft(i) > 0))
                {
                    difference = Diagnostic("well {0}: {1} to go shown, the rules hold {2}", i, left, s.WellLeft(i));
                    return false;
                }
            }

            for (int i = 0; i < _seedRipeAt.Length; i++)
            {
                RoundSeedStage shown = _seedPlantedAt[i] < NotYet ? RoundSeedStage.Planted : _seedRipeAt[i] < NotYet ? RoundSeedStage.Ripe : RoundSeedStage.Growing;
                if (shown != s.Seed![i])
                {
                    difference = Diagnostic("seed {0}: {1} shown, the rules hold {2}", i, shown, s.Seed[i]);
                    return false;
                }
            }

            if (HasRepair && (_repairedAt == NotYet) != s.Broken)
            {
                difference = Diagnostic("repair: broken {0} shown, the rules differ", _repairedAt == NotYet);
                return false;
            }

            if (_walkers.Count != timeline.Couriers.Count)
            {
                difference = Diagnostic("{0} walkers shown, {1} couriers on the way", _walkers.Count, timeline.Couriers.Count);
                return false;
            }

            difference = string.Empty;
            return true;
        }

        // A check's diagnostic for developers (never shown to players).
        private static string Diagnostic(string format, params object[] values) =>
            string.Format(System.Globalization.CultureInfo.InvariantCulture, format, values);

        // A walker's walk: a channel rider walks from the exit after its ride and is home there before its ride back.
        // One sent to a well has no way back.
        private RoundWalk Walk(int id, int pod, int cell, long start, long arrive, long clear, long done, IReadOnlyList<int> route, long ride, int well) =>
            new RoundWalk(id, pod, _prepared.Colours[pod], cell, start + ride, arrive, clear, well >= 0 ? done : done - ride, route, ride, well);

        private void EnsureLeaving(int count)
        {
            if (_leaving.Length >= count)
            {
                return;
            }

            var grown = new (int Pod, long At)[count];
            for (int k = 0; k < grown.Length; k++)
            {
                grown[k] = k < _leaving.Length ? _leaving[k] : (-1, Before);
            }

            _leaving = grown;
        }
    }
}
