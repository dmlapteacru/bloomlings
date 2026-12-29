using System;
using System.Collections.Generic;

namespace Bloomlings.Core.Rounds
{
    /// <summary>The difficulty class of a round level (rules 17 §5).</summary>
    public enum RoundClass
    {
        Normal,
        Hard,
        SuperHard,
    }

    /// <summary>How a hidden pod reveals (reference <c>rules.cjs</c>): round levels use <see cref="Depth"/>.</summary>
    public enum RoundMystery
    {
        None,

        /// <summary>Reveals as soon as it is the top pod of its column, before any choice.</summary>
        Depth,

        /// <summary>Reveals only when committed (kept for the reference's older mode; not used by round levels).</summary>
        Sealed,
    }

    /// <summary>A pod of a round level: its material, its count, whether it is hidden, its link group.</summary>
    public sealed class RoundPod
    {
        public RoundPod(char code, int count, RoundMystery mystery = RoundMystery.None, string? group = null)
        {
            Code = code;
            Count = count;
            Mystery = mystery;
            Group = group;
        }

        public char Code { get; }

        public int Count { get; }

        public RoundMystery Mystery { get; }

        /// <summary>The link group name ("A", "B" …), or null for a single pod.</summary>
        public string? Group { get; }
    }

    /// <summary>
    /// One site of the Sprig bridge: the wall cell it opens and its anchor, the orthogonal neighbour on the near bank (below,
    /// above or beside it; 17 §8 as amended on 2026-10-28). The crossing goes from the anchor through the cell.
    /// </summary>
    public sealed class RoundBridgeChoice
    {
        public RoundBridgeChoice(int cell, int anchor, string label, bool shown = true)
        {
            Cell = cell;
            Anchor = anchor;
            Label = label;
            Shown = shown;
        }

        public int Cell { get; }

        public int Anchor { get; }

        public string Label { get; }

        /// <summary>
        /// Presentation only (17 §8 as amended on 2026-10-31, the owner): whether the site is drawn over the cubes from the
        /// level's start; a site not shown appears only once its approach opens. Normal shows both, Hard half of a wave's
        /// bridge levels, Super Hard none but a bridge that provably loses (a lure). The rules never read it.
        /// </summary>
        public bool Shown { get; }
    }

    /// <summary>
    /// A strip laid over an approved picture (17 §8 "Где стоит мост", 2026-10-28; <c>board.overlay</c> of
    /// <c>round-level.v1</c>): cells in picture coordinates (x from the left, y from the top) that become walls, and the
    /// bridge sites among or beside them. The cells under it are no work: the board's rows already hold the wall. Since
    /// the owner's amendment of 2026-11-03 (rules 17 §8 «Засов», open question 8) it may also take key spots: colour cells
    /// of the picture the level leaves empty ('.'), so a latch's key stands there; the approved picture stays as it is.
    /// </summary>
    public sealed class RoundOverlay
    {
        public RoundOverlay(IReadOnlyList<(int X, int Y)> walls, IReadOnlyList<(int X, int Y)> sites, IReadOnlyList<(int X, int Y)>? keys = null, IReadOnlyList<(int X, int Y)>? water = null)
        {
            Walls = walls ?? throw new ArgumentNullException(nameof(walls));
            Sites = sites ?? throw new ArgumentNullException(nameof(sites));
            Keys = keys ?? Array.Empty<(int X, int Y)>();
            Water = water ?? Array.Empty<(int X, int Y)>();
        }

        /// <summary>
        /// Picture cells that become water ('#', <c>overlay.water</c>): the ring round a water channel's island (rules 17 §8
        /// «Остров за водой», the owner, 2026-11-07). The rules read them as any wall; they are drawn as the stream in cream
        /// stone banks, never as a stone wall, so <see cref="RoundLevel.OverlayCells"/> leaves them out.
        /// </summary>
        public IReadOnlyList<(int X, int Y)> Water { get; }

        /// <summary>Picture colour cells the level leaves empty ('.') (<c>overlay.keys</c>): latch key spots and a water channel's spring and exits.</summary>
        public IReadOnlyList<(int X, int Y)> Keys { get; }

        /// <summary>Picture cells that become a wall ('#').</summary>
        public IReadOnlyList<(int X, int Y)> Walls { get; }

        /// <summary>Picture cells that become a bridge site ('b': a wall the bridge may open).</summary>
        public IReadOnlyList<(int X, int Y)> Sites { get; }
    }

    /// <summary>
    /// A latch with its acorn key (rules 17 §8 «Засов и жёлудь-ключ», the owner, 2026-11-01; an item of <c>latches</c> of
    /// <c>round-level.v1</c>; <c>tools/rounds/README.md</c> «Latch and key»). A latch is an element of its column's queue,
    /// not a pod: no quota, no place. It stands after the first <see cref="Depth"/> pods of tray column
    /// <see cref="Column"/> and holds every pod behind it until it is the column's top and its key cell
    /// <see cref="Key"/> (an empty '.' cell of the board, never an entry) is reached by an open path from an entry; then it
    /// opens by itself (<see cref="RoundEventType.LatchOpen"/>).
    /// </summary>
    public sealed class RoundLatch
    {
        public RoundLatch(int column, int depth, int key)
        {
            Column = column;
            Depth = depth;
            Key = key;
        }

        /// <summary>The tray column the latch stands in.</summary>
        public int Column { get; }

        /// <summary>How many pods of its column stand before it (0: it starts on top); at least one pod stands behind it.</summary>
        public int Depth { get; }

        /// <summary>The acorn key's cell, an index <c>y * w + x</c> of the rows (row 0 at the bottom).</summary>
        public int Key { get; }
    }

    /// <summary>
    /// One exit of the Drop water channel (<see cref="RoundChannel"/>): its cell (an empty '.' cell of its own, often an
    /// enclosed pocket inside the picture), the channel's cells from the spring to it (presentation: drawn over the cubes)
    /// and the ride a walker takes along it, in µs (whole milliseconds).
    /// </summary>
    public sealed class RoundChannelExit
    {
        public RoundChannelExit(int cell, IReadOnlyList<int> route, long rideUs)
        {
            Cell = cell;
            Route = route ?? throw new ArgumentNullException(nameof(route));
            RideUs = rideUs;
        }

        /// <summary>The exit's cell, an index <c>y * w + x</c> of the rows (row 0 at the bottom).</summary>
        public int Cell { get; }

        /// <summary>The channel's cells from the spring (first) to this exit (last), each beside the one before.</summary>
        public IReadOnlyList<int> Route { get; }

        /// <summary>
        /// A walker's ride along the channel: added once on its way out (before it walks from the exit) and once on its way
        /// back (after it walked back to the exit) when its route starts at this exit, the chosen one.
        /// </summary>
        public long RideUs { get; }
    }

    /// <summary>
    /// The Drop water channel (rules 17 §8 «Drop Водный канал», the owner, 2026-11-05; <c>board.channel</c> of
    /// <c>round-level.v1</c>; spec 006 FR-069; <c>tools/rounds/README.md</c> «Channel»). It is ready at the first moment the
    /// <see cref="Spring"/> (an empty '.' cell) is reached by an open path from an active entry
    /// (<see cref="RoundEventType.ChannelReady"/>); the player then chooses one of the two <see cref="Exits"/>
    /// (<see cref="RoundAction.ChooseExit"/>: free, no place), which becomes an additional active entry
    /// (<see cref="RoundEventType.ChannelOpen"/>); the other never does.
    /// </summary>
    public sealed class RoundChannel
    {
        public RoundChannel(int spring, IReadOnlyList<RoundChannelExit> exits)
        {
            Spring = spring;
            Exits = exits ?? throw new ArgumentNullException(nameof(exits));
        }

        /// <summary>The spring's cell, an index <c>y * w + x</c> of the rows.</summary>
        public int Spring { get; }

        /// <summary>The two exits; index <c>i</c> is exit <c>i</c> of the command and the events.</summary>
        public IReadOnlyList<RoundChannelExit> Exits { get; }
    }

    /// <summary>
    /// Twig's wooden shutters (rules 17 §8 «Twig Деревянные створки», the owner, 2026-11-05; an item of
    /// <c>board.shutters</c> of <c>round-level.v1</c>; spec 006 FR-070; <c>tools/rounds/README.md</c> «Shutters»): a lid
    /// over a full rectangle of material <see cref="Cells"/>. While closed the cells are no targets and no passage; it counts
    /// the work of material <see cref="Code"/> actually done anywhere since the start and opens when that reaches
    /// <see cref="Count"/> (<see cref="RoundEventType.ShutterOpen"/>); its cells are then ordinary work.
    /// </summary>
    public sealed class RoundShutter
    {
        public RoundShutter(IReadOnlyList<int> cells, char code, int count)
        {
            Cells = cells ?? throw new ArgumentNullException(nameof(cells));
            Code = code;
            Count = count;
        }

        /// <summary>The covered cells, indices <c>y * w + x</c> of the rows, sorted ascending.</summary>
        public IReadOnlyList<int> Cells { get; }

        /// <summary>The exact material it counts.</summary>
        public char Code { get; }

        /// <summary>How many units of that material must be done before it opens (at least 1).</summary>
        public int Count { get; }
    }

    /// <summary>
    /// Twig's repair of the fifth place (rules 17 §8 «Twig Ремонт пятого места», the owner's wave plan of 2026-12-13;
    /// <c>repair</c> of <c>round-level.v1</c>; spec 006 FR-071; <c>tools/rounds/README.md</c> «Repair»): the level starts
    /// with four places, the fifth shown broken at the right; it counts the work of material <see cref="Code"/> actually
    /// done anywhere since the start, and when that reaches <see cref="Count"/> Twig repairs the fifth place
    /// (<see cref="RoundEventType.Repair"/>): no tap, no free place needed, nothing moves, five places to the end.
    /// </summary>
    public sealed class RoundRepair
    {
        public RoundRepair(char code, int count)
        {
            Code = code;
            Count = count;
        }

        /// <summary>The exact material whose work counts.</summary>
        public char Code { get; }

        /// <summary>How many units of that material must be done before the fifth place is repaired (at least 1).</summary>
        public int Count { get; }
    }

    /// <summary>
    /// Bloom's closed bud (rules 17 §8 «Bloom Закрытый бутон», the owner, 2026-12-24: «Утверждаю, встраивай бутон в движок.»;
    /// an item of <c>board.buds</c> of <c>round-level.v1</c>; spec 006 FR-072; <c>tools/rounds/README.md</c> «Bud»): a bud over
    /// a full rectangle of colour <see cref="Cells"/>, exactly as a shutter but with no material. While closed the cells are no
    /// targets (and, being colour cells, no passage); it counts the work of ANY material actually done anywhere since the start
    /// (the colour cells on the start board minus those now), every bud in parallel, and opens when that reaches
    /// <see cref="Count"/> (<see cref="RoundEventType.BudOpen"/>); its cells are then ordinary work.
    /// </summary>
    public sealed class RoundBud
    {
        public RoundBud(IReadOnlyList<int> cells, int count)
        {
            Cells = cells ?? throw new ArgumentNullException(nameof(cells));
            Count = count;
        }

        /// <summary>The covered cells, indices <c>y * w + x</c> of the rows, sorted ascending.</summary>
        public IReadOnlyList<int> Cells { get; }

        /// <summary>How many units of work of any material must be done before it opens (at least 1).</summary>
        public int Count { get; }
    }

    /// <summary>
    /// Drop's well (rules 17 §8 «Drop Колодец», the owner, 2026-12-27: «чтобы персонажи … прыгали в него. Как будто исчезает там,
    /// то есть наполняется»; an item of <c>board.wells</c> of <c>round-level.v1</c>; spec 006 FR-073;
    /// <c>tools/rounds/README.md</c> «Well»): a full rectangle of empty <see cref="Cells"/> that takes <see cref="Count"/>
    /// deliveries of one exact material, each one unit of a pod's quota (so W = N + E + D). While deliveries are left the
    /// area is closed (no passage, no work) and the well is one target of its material at its nearest cell; the walker sent
    /// there jumps in and is gone. After the last delivery the whole area is open at once
    /// (<see cref="RoundEventType.WellOpen"/>).
    /// </summary>
    public sealed class RoundWell
    {
        public RoundWell(IReadOnlyList<int> cells, char code, int count)
        {
            Cells = cells ?? throw new ArgumentNullException(nameof(cells));
            Code = code;
            Count = count;
        }

        /// <summary>The well's cells, indices <c>y * w + x</c> of the rows, sorted ascending.</summary>
        public IReadOnlyList<int> Cells { get; }

        /// <summary>The material it takes.</summary>
        public char Code { get; }

        /// <summary>How many deliveries fill it (at least 1).</summary>
        public int Count { get; }
    }

    /// <summary>
    /// Bloom's seed (rules 17 §8 «Bloom Семечко», the owner, 2026-12-28: «Берём росток и грядки, начинай правила в движке»; an
    /// item of <c>seeds</c> of <c>round-level.v1</c>; spec 006 FR-074; <c>tools/rounds/README.md</c> «Seed»): the pod
    /// <see cref="Parent"/> does its ordinary work and carries one capsule, the pod <see cref="Child"/>, which stands in no
    /// column at the start. When the parent's work is done the seed is ripe (<see cref="RoundEventType.SeedRipe"/>): the time
    /// stands still until the player plants the capsule on top of one of the two <see cref="Columns"/>
    /// (<see cref="RoundEventType.Plant"/>). Everything about it is known from the start.
    /// </summary>
    public sealed class RoundSeed
    {
        public RoundSeed(int parent, int child, IReadOnlyList<int> columns)
        {
            Parent = parent;
            Child = child;
            Columns = columns ?? throw new ArgumentNullException(nameof(columns));
        }

        /// <summary>The pod of a column that carries the seed.</summary>
        public int Parent { get; }

        /// <summary>The capsule: a pod of <see cref="RoundLevel.Pods"/> that stands in no column of the tray.</summary>
        public int Child { get; }

        /// <summary>The two columns it may be planted in, the left one first.</summary>
        public IReadOnlyList<int> Columns { get; }
    }

    /// <summary>The mechanic a level introduces, and whether it is its second meeting (spec 006 FR-045).</summary>
    public sealed class RoundIntroduction
    {
        public RoundIntroduction(string mechanic, bool second)
        {
            Mechanic = mechanic;
            Second = second;
        }

        public string Mechanic { get; }

        public bool Second { get; }
    }

    /// <summary>A documented exception to one named rule of the level generation rules (e.g. L18's bridge).</summary>
    public sealed class RoundException
    {
        public RoundException(string rule, string reason, string decidedBy, string decidedAt)
        {
            Rule = rule;
            Reason = reason;
            DecidedBy = decidedBy;
            DecidedAt = decidedAt;
        }

        public string Rule { get; }

        public string Reason { get; }

        public string DecidedBy { get; }

        public string DecidedAt { get; }
    }

    /// <summary>The fingerprints (SHA-256, hex) of the reference round engine a level was measured on (research R12).</summary>
    public sealed class RoundEngineVersion
    {
        public RoundEngineVersion(string rules, string timeline, string palette, string clock)
        {
            Rules = rules;
            Timeline = timeline;
            Palette = palette;
            Clock = clock;
        }

        public string Rules { get; }

        public string Timeline { get; }

        public string Palette { get; }

        public string Clock { get; }
    }

    /// <summary>
    /// A round level definition (spec 006 FR-020, data model RoundLevel; wire format <c>round-level.v1</c>). The rows are
    /// the reference engine's input: bottom row first, '.' open, '#' wall, a material code otherwise; the frame ring and
    /// wall are part of the rows. <see cref="Prepare"/> gives the indexed form the rules work on, exactly as the
    /// reference's <c>prepare</c>.
    /// </summary>
    public sealed class RoundLevel
    {
        /// <summary>The largest board side with the frame (64 × 64: the event large scenes, up to 60 × 60, the owner,
        /// 2026-12-10; calendar pictures stay within 44 × 44 by 17 §2).</summary>
        public const int MaxSide = 64;

        public const sbyte Open = -1;

        public const sbyte Wall = -2;

        private RoundPrepared? _prepared;

        public RoundLevel(
            int number,
            int width,
            int height,
            IReadOnlyList<string> rowsBottomFirst,
            IReadOnlyList<RoundPod> pods,
            IReadOnlyList<IReadOnlyList<int>> tray,
            IReadOnlyList<int>? entries = null,
            IReadOnlyList<RoundBridgeChoice>? bridge = null,
            int capacity = 5,
            RoundClass roundClass = RoundClass.Normal,
            int definitionVersion = 1,
            RoundIntroduction? introduction = null,
            string? pictureId = null,
            int pictureVersion = 1,
            IReadOnlyList<string>? mechanics = null,
            RoundException? exception = null,
            RoundEngineVersion? engine = null,
            RoundOverlay? overlay = null,
            IReadOnlyList<int>? hiddenCells = null,
            IReadOnlyList<(int X, int Y, char Code)>? recolor = null,
            IReadOnlyList<RoundLatch>? latches = null,
            RoundChannel? channel = null,
            IReadOnlyList<RoundShutter>? shutters = null,
            RoundRepair? repair = null,
            IReadOnlyList<RoundBud>? buds = null,
            IReadOnlyList<RoundWell>? wells = null,
            IReadOnlyList<RoundSeed>? seeds = null)
        {
            Number = number;
            Width = width;
            Height = height;
            RowsBottomFirst = rowsBottomFirst ?? throw new ArgumentNullException(nameof(rowsBottomFirst));
            Pods = pods ?? throw new ArgumentNullException(nameof(pods));
            Tray = tray ?? throw new ArgumentNullException(nameof(tray));
            Entries = entries ?? new[] { width / 2 };
            Bridge = bridge;
            Capacity = capacity;
            Class = roundClass;
            DefinitionVersion = definitionVersion;
            Introduction = introduction;
            PictureId = pictureId;
            PictureVersion = pictureVersion;
            Mechanics = mechanics ?? Array.Empty<string>();
            Exception = exception;
            Engine = engine;
            Overlay = overlay;
            HiddenCells = hiddenCells ?? Array.Empty<int>();
            Recolor = recolor ?? Array.Empty<(int X, int Y, char Code)>();
            Latches = latches ?? Array.Empty<RoundLatch>();
            Channel = channel;
            Shutters = shutters ?? Array.Empty<RoundShutter>();
            Repair = repair;
            Buds = buds ?? Array.Empty<RoundBud>();
            Wells = wells ?? Array.Empty<RoundWell>();
            Seeds = seeds ?? Array.Empty<RoundSeed>();
        }

        public int Number { get; }

        public int Width { get; }

        public int Height { get; }

        public IReadOnlyList<string> RowsBottomFirst { get; }

        public IReadOnlyList<RoundPod> Pods { get; }

        /// <summary>Columns of pod indices, top (exposed) pod first; a seed's capsule (<see cref="Seeds"/>) stands in none.</summary>
        public IReadOnlyList<IReadOnlyList<int>> Tray { get; }

        /// <summary>Entry (gate) cell indices; one gate in the middle of the bottom row by default.</summary>
        public IReadOnlyList<int> Entries { get; }

        /// <summary>The Sprig bridge's sites, or null when the level has no bridge.</summary>
        public IReadOnlyList<RoundBridgeChoice>? Bridge { get; }

        public int Capacity { get; }

        public RoundClass Class { get; }

        public int DefinitionVersion { get; }

        public RoundIntroduction? Introduction { get; }

        public string? PictureId { get; }

        public int PictureVersion { get; }

        public IReadOnlyList<string> Mechanics { get; }

        public RoundException? Exception { get; }

        public RoundEngineVersion? Engine { get; }

        /// <summary>The strip laid over the picture (walls and sites in picture coordinates), or null.</summary>
        public RoundOverlay? Overlay { get; }

        /// <summary>
        /// The hidden cells (rules 17 §8 «Скрытые клетки», the owner, 2026-11-01; <c>board.hiddenCells</c> of
        /// <c>round-level.v1</c>): cell indices <c>y * w + x</c> of <see cref="RowsBottomFirst"/>, sorted ascending, each a
        /// material cell. Its material is fixed from the start but shown as a neutral «?» until the cell gets an open
        /// neighbour reachable from an entry (or is an entry cell), the moment it would become a target. Empty on a level
        /// without hidden cells; never on a level with hidden pods.
        /// </summary>
        public IReadOnlyList<int> HiddenCells { get; }

        /// <summary>
        /// The level's recolouring of its approved picture (rules 17 §3 and §6 «Акценты», the owner, 2026-11-01;
        /// <c>board.recolor</c> of <c>round-level.v1</c>): picture cells (x from the left, y from the top) that this level
        /// paints another material, applied before the <see cref="Overlay"/>. The rows already hold the new materials; the
        /// picture ↔ board check rebuilds them from the picture with this list. Empty on a level without one.
        /// </summary>
        public IReadOnlyList<(int X, int Y, char Code)> Recolor { get; }

        /// <summary>
        /// The latches with their acorn keys (rules 17 §8 «Засов и жёлудь-ключ», the owner, 2026-11-01; <c>latches</c> of
        /// <c>round-level.v1</c>): index <c>i</c> is latch <c>i</c> of the events. Empty on a level without latches.
        /// </summary>
        public IReadOnlyList<RoundLatch> Latches { get; }

        /// <summary>The Drop water channel (rules 17 §8, 2026-11-05; <c>board.channel</c>), or null.</summary>
        public RoundChannel? Channel { get; }

        /// <summary>
        /// The wooden shutters (rules 17 §8, 2026-11-05; <c>board.shutters</c>): index <c>i</c> is shutter <c>i</c> of the
        /// events. Empty on a level without shutters.
        /// </summary>
        public IReadOnlyList<RoundShutter> Shutters { get; }

        /// <summary>
        /// Twig's repair of the fifth place (rules 17 §8, 2026-12-13; <c>repair</c>), or null. With it the level starts with
        /// four places (<see cref="RoundRules.Create"/>) whatever <see cref="Capacity"/> says (the full row, 5).
        /// </summary>
        public RoundRepair? Repair { get; }

        /// <summary>
        /// Bloom's closed buds (rules 17 §8, 2026-12-24; <c>board.buds</c>): index <c>i</c> is bud <c>i</c> of the events. Empty
        /// on a level without buds.
        /// </summary>
        public IReadOnlyList<RoundBud> Buds { get; }

        /// <summary>
        /// Drop's wells (rules 17 §8, 2026-12-27; <c>board.wells</c>): index <c>i</c> is well <c>i</c> of the events. Empty on a
        /// level without wells.
        /// </summary>
        public IReadOnlyList<RoundWell> Wells { get; }

        /// <summary>
        /// Bloom's seeds (rules 17 §8, 2026-12-28; <c>seeds</c>): index <c>i</c> is seed <c>i</c> of the events. Empty on a
        /// level without seeds.
        /// </summary>
        public IReadOnlyList<RoundSeed> Seeds { get; }

        /// <summary>The deliveries of material <paramref name="code"/> over all wells (reference <c>wellWork</c>); of every material without one.</summary>
        public int WellWork(char? code = null)
        {
            int work = 0;
            foreach (RoundWell well in Wells)
            {
                if (code == null || well.Code == code)
                {
                    work += well.Count;
                }
            }

            return work;
        }

        /// <summary>
        /// The board cell of a picture cell (x from the left, y from the top): the picture sits inside a wall frame and an
        /// open ring, so (x, y) is column x + 2 of row y + 2 from the top.
        /// </summary>
        public int PictureCell(int x, int y) => ((Height - 1 - (y + 2)) * Width) + x + 2;

        /// <summary>
        /// The board cells the overlay lays (presentation: they are drawn as a stone wall): each wall and site, and where it
        /// stands on the picture's edge the ring cell it closes outward (a corner both), as the reference's <c>boardOf</c>
        /// closes them. Empty without an overlay. Its water (<see cref="RoundOverlay.Water"/>) is not among them: it is drawn
        /// as the stream.
        /// </summary>
        public IReadOnlyList<int> OverlayCells()
        {
            if (Overlay == null)
            {
                return Array.Empty<int>();
            }

            int pw = Width - 4;
            int ph = Height - 4;
            var cells = new List<int>(Overlay.Walls.Count + Overlay.Sites.Count);
            void Add(int x, int y)
            {
                cells.Add(PictureCell(x, y));
                if (x == 0)
                {
                    cells.Add(PictureCell(-1, y));
                }

                if (x == pw - 1)
                {
                    cells.Add(PictureCell(pw, y));
                }

                if (y == 0)
                {
                    cells.Add(PictureCell(x, -1));
                }

                if (y == ph - 1)
                {
                    cells.Add(PictureCell(x, ph));
                }
            }

            foreach ((int x, int y) in Overlay.Walls)
            {
                Add(x, y);
            }

            foreach ((int x, int y) in Overlay.Sites)
            {
                Add(x, y);
            }

            return cells;
        }

        public int CellCount => Width * Height;

        /// <summary>The indexed form (neighbours, board, pod colours, entries, groups), built once.</summary>
        public RoundPrepared Prepare() => _prepared ??= new RoundPrepared(this);
    }

    /// <summary>
    /// The indexed form of a round level, as the reference's <c>prepare</c>: neighbours in the fixed order
    /// <c>i - w</c> (the row below; rows are bottom first), left, right, <c>i + w</c> (the row above), -1 off the board;
    /// the board as material index, <see cref="RoundLevel.Open"/> or <see cref="RoundLevel.Wall"/>; each pod's material
    /// index; the entry set; and each pod's group (the indices of the pods sharing its group name, in pod order, or the
    /// pod alone).
    /// </summary>
    public sealed class RoundPrepared
    {
        internal RoundPrepared(RoundLevel level)
        {
            int w = level.Width;
            int n = level.CellCount;
            Neighbours = new int[n * 4];
            for (int i = 0; i < n; i++)
            {
                int x = i % w;
                int y = i / w;
                int at = i * 4;
                Neighbours[at] = y > 0 ? i - w : -1;
                Neighbours[at + 1] = x > 0 ? i - 1 : -1;
                Neighbours[at + 2] = x + 1 < w ? i + 1 : -1;
                Neighbours[at + 3] = y + 1 < level.Height ? i + w : -1;
            }

            Board = new sbyte[n];
            int k = 0;
            foreach (string row in level.RowsBottomFirst)
            {
                foreach (char c in row)
                {
                    if (k >= n)
                    {
                        throw new ArgumentException("The rows hold more cells than width × height.");
                    }

                    Board[k++] = c == '.' ? RoundLevel.Open : c == '#' ? RoundLevel.Wall : (sbyte)RoundMaterial.IndexOf(c);
                }
            }

            if (k != n)
            {
                throw new ArgumentException("The rows hold fewer cells than width × height.");
            }

            Colours = new sbyte[level.Pods.Count];
            for (int p = 0; p < level.Pods.Count; p++)
            {
                Colours[p] = (sbyte)RoundMaterial.IndexOf(level.Pods[p].Code);
            }

            Entries = new int[level.Entries.Count];
            IsEntry = new bool[n];
            for (int e = 0; e < level.Entries.Count; e++)
            {
                Entries[e] = level.Entries[e];
                if (Entries[e] >= 0 && Entries[e] < n)
                {
                    IsEntry[Entries[e]] = true;
                }
            }

            Groups = new int[level.Pods.Count][];
            for (int p = 0; p < level.Pods.Count; p++)
            {
                string? group = level.Pods[p].Group;
                if (group == null)
                {
                    Groups[p] = new[] { p };
                    continue;
                }

                var members = new List<int>();
                for (int q = 0; q < level.Pods.Count; q++)
                {
                    if (string.Equals(level.Pods[q].Group, group, StringComparison.Ordinal))
                    {
                        members.Add(q);
                    }
                }

                Groups[p] = members.ToArray();
            }

            if (level.HiddenCells.Count > 0)
            {
                Hidden = new bool[n];
                foreach (int cell in level.HiddenCells)
                {
                    if (cell >= 0 && cell < n)
                    {
                        Hidden[cell] = true;
                    }
                }
            }

            if (level.Latches.Count > 0)
            {
                IReadOnlyList<RoundLatch> latches = level.Latches;
                LatchColumns = new int[level.Tray.Count][];
                for (int c = 0; c < LatchColumns.Length; c++)
                {
                    var mine = new List<int>();
                    for (int i = 0; i < latches.Count; i++)
                    {
                        if (latches[i].Column == c)
                        {
                            mine.Add(i);
                        }
                    }

                    mine.Sort((a, b) => latches[a].Depth != latches[b].Depth ? latches[a].Depth.CompareTo(latches[b].Depth) : a.CompareTo(b));
                    LatchColumns[c] = mine.ToArray();
                }
            }

            if (level.Shutters.Count > 0)
            {
                ShutCell = new int[n];
                Array.Fill(ShutCell, -1);
                ShutMaterial = new int[level.Shutters.Count];
                for (int i = 0; i < level.Shutters.Count; i++)
                {
                    ShutMaterial[i] = RoundMaterial.IndexOf(level.Shutters[i].Code);
                    foreach (int cell in level.Shutters[i].Cells)
                    {
                        if (cell >= 0 && cell < n)
                        {
                            ShutCell[cell] = i;
                        }
                    }
                }

                ShutStart = new int[RoundMaterial.Codes.Length];
                foreach (sbyte c in Board)
                {
                    if (c >= 0)
                    {
                        ShutStart[c]++;
                    }
                }
            }

            if (level.Buds.Count > 0)
            {
                BudCell = new int[n];
                Array.Fill(BudCell, -1);
                for (int i = 0; i < level.Buds.Count; i++)
                {
                    foreach (int cell in level.Buds[i].Cells)
                    {
                        if (cell >= 0 && cell < n)
                        {
                            BudCell[cell] = i;
                        }
                    }
                }

                foreach (sbyte c in Board)
                {
                    if (c >= 0)
                    {
                        BudStart++;
                    }
                }
            }

            if (level.Repair != null)
            {
                RepairMaterial = RoundMaterial.IndexOf(level.Repair.Code);
                foreach (sbyte c in Board)
                {
                    if (c >= 0 && c == RepairMaterial)
                    {
                        RepairStart++;
                    }
                }
            }

            // Drop's wells (17 §8, 2026-12-27; reference prepare): the areas start closed, and every counter's start counts
            // the deliveries as work of their material.
            if (level.Wells.Count > 0)
            {
                WellCell = new int[n];
                Array.Fill(WellCell, -1);
                WellMaterial = new int[level.Wells.Count];
                for (int i = 0; i < level.Wells.Count; i++)
                {
                    RoundWell well = level.Wells[i];
                    WellMaterial[i] = RoundMaterial.IndexOf(well.Code);
                    foreach (int cell in well.Cells)
                    {
                        if (cell >= 0 && cell < n)
                        {
                            WellCell[cell] = i;
                            Board[cell] = RoundLevel.Wall;
                        }
                    }

                    if (ShutStart != null && WellMaterial[i] >= 0)
                    {
                        ShutStart[WellMaterial[i]] += well.Count;
                    }

                    if (level.Buds.Count > 0)
                    {
                        BudStart += well.Count;
                    }

                    if (level.Repair != null && WellMaterial[i] == RepairMaterial)
                    {
                        RepairStart += well.Count;
                    }
                }
            }
        }

        public int[] Neighbours { get; }

        public sbyte[] Board { get; }

        public sbyte[] Colours { get; }

        public int[] Entries { get; }

        public bool[] IsEntry { get; }

        public int[][] Groups { get; }

        /// <summary>The hidden cells' mask (reference <c>prepare</c>'s <c>hidden</c>), or null on a level without them.</summary>
        public bool[]? Hidden { get; }

        /// <summary>
        /// Per tray column, the indices of its latches by increasing depth (ties by index; reference <c>prepare</c>'s
        /// <c>latchCols</c>), or null on a level without latches.
        /// </summary>
        public int[][]? LatchColumns { get; }

        /// <summary>Per cell, the shutter over it or -1 (reference <c>prepare</c>'s <c>shutCell</c>); null without shutters.</summary>
        public int[]? ShutCell { get; }

        /// <summary>Per shutter, the material index it counts; null without shutters.</summary>
        public int[]? ShutMaterial { get; }

        /// <summary>Per material index, its work at the start, cells and deliveries (reference <c>shutStart</c>); null without shutters.</summary>
        public int[]? ShutStart { get; }

        /// <summary>Per cell, the bud over it or -1 (reference <c>prepare</c>'s <c>budCell</c>); null without buds.</summary>
        public int[]? BudCell { get; }

        /// <summary>The work of every material at the start, cells and deliveries (reference <c>budStart</c>); 0 without buds.</summary>
        public int BudStart { get; }

        /// <summary>The material index the repair counts (reference <c>prepare</c>'s <c>repair.material</c>); -1 without a repair.</summary>
        public int RepairMaterial { get; } = -1;

        /// <summary>The repair material's work at the start, cells and deliveries (reference <c>repairStart</c>); 0 without a repair.</summary>
        public int RepairStart { get; }

        /// <summary>Per cell, the well on it or -1 (reference <c>prepare</c>'s <c>wellCell</c>); null without wells.</summary>
        public int[]? WellCell { get; }

        /// <summary>Per well, the material index it takes; null without wells.</summary>
        public int[]? WellMaterial { get; }
    }
}
