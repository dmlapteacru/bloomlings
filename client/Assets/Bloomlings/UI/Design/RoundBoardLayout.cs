using System;
using System.Collections.Generic;
using Bloomlings.Core.Definitions;
using Bloomlings.Core.Rounds;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>What a cell of a round level's rows is on screen (<see cref="RoundBoardLayout.KindOf(int)"/>).</summary>
    public enum RoundCellKind
    {
        /// <summary>The rows' outer wall: drawn as the game's stone border, never as a cell.</summary>
        Frame,

        /// <summary>An entry in the wall: the game's entry arch, where the walkers set off.</summary>
        Gate,

        /// <summary>
        /// An open cell inside the frame (the walkway ring and the picture's background): the board's neutral surface shows
        /// through, nothing is drawn on it (the owner's decision of 2026-10-28).
        /// </summary>
        Path,

        /// <summary>A wall inside the frame that is the picture's own strip: the stream's water.</summary>
        Stream,

        /// <summary>
        /// A wall laid over the picture (the level's <see cref="RoundLevel.Overlay"/>, 17 §8 as amended on 2026-10-28): a stone
        /// wall (<see cref="RoundBoardLayout.WallSlot"/>).
        /// </summary>
        Wall,

        /// <summary>
        /// A bridge site of the Sprig bridge: its strip's ground (water, or stone on an overlay wall,
        /// <see cref="RoundBridgeSite.OnWall"/>) until its bridge is built, then a plank.
        /// </summary>
        BridgeSite,

        /// <summary>
        /// A material cell: the game's soft cube in the material's colour (<see cref="RoundLook"/>); once eaten, the neutral
        /// surface shows, no imprint of the cube (the owner's decision of 2026-10-28).
        /// </summary>
        Material,
    }

    /// <summary>A gate of a round level: its cell in the wall, the side it opens to, and where its arch and door are.</summary>
    public sealed class RoundGate
    {
        internal RoundGate(int cell, EntrySide side, Box innerCell, (float X, float Y) door, (Box Box, float Degrees) arch)
        {
            Cell = cell;
            Side = side;
            InnerCell = innerCell;
            Door = door;
            Arch = arch;
        }

        /// <summary>The gate's cell index in the rows (the level's <c>entries</c>).</summary>
        public int Cell { get; }

        /// <summary>The wall the gate is in (a gate in the bottom row opens at the bottom).</summary>
        public EntrySide Side { get; }

        /// <summary>The box of the cell inside the frame next to the gate.</summary>
        public Box InnerCell { get; }

        /// <summary>
        /// Where the walkers set off: the middle of the fixed stone frame, in line with <see cref="InnerCell"/>
        /// (<see cref="RoundBoardLayout.Point"/>).
        /// </summary>
        public (float X, float Y) Door { get; }

        /// <summary>The entry arch's box and its clockwise turn, sized by the frame's unit (<see cref="BoardLayout.ArchAt"/>).</summary>
        public (Box Box, float Degrees) Arch { get; }
    }

    /// <summary>Which way a Sprig bridge crosses its strip on screen, from its anchor on the near bank through its site.</summary>
    public enum RoundCrossing
    {
        /// <summary>The anchor is the cell below the site (a strip across the board).</summary>
        Up,

        /// <summary>The anchor is the cell above the site.</summary>
        Down,

        /// <summary>The anchor is the cell right of the site (a strip along the board, the far bank on the left).</summary>
        Left,

        /// <summary>The anchor is the cell left of the site (the far bank on the right).</summary>
        Right,
    }

    /// <summary>A site of the Sprig bridge: the strip cell it opens, its anchor on the near bank, and its plank.</summary>
    public sealed class RoundBridgeSite
    {
        internal RoundBridgeSite(int index, int cell, int anchor, string label, Box site, Box anchorCell, RoundCrossing crossing, bool onWall, bool shown)
        {
            Index = index;
            Cell = cell;
            Anchor = anchor;
            Label = label;
            Site = site;
            AnchorCell = anchorCell;
            Crossing = crossing;
            OnWall = onWall;
            Shown = shown;
        }

        /// <summary>
        /// Whether the site is drawn over the cubes from the level's start, a faint bridge until its approach opens (the level's
        /// <see cref="RoundBridgeChoice.Shown"/>; 17 §8 as amended on 2026-10-31). A site not shown appears only once it can be
        /// built.
        /// </summary>
        public bool Shown { get; }

        /// <summary>The choice's index in the level's bridge (the rules' <c>choice</c>).</summary>
        public int Index { get; }

        public int Cell { get; }

        public int Anchor { get; }

        public string Label { get; }

        /// <summary>The site cell's box.</summary>
        public Box Site { get; }

        /// <summary>The anchor cell's box (the near bank the approach must reach).</summary>
        public Box AnchorCell { get; }

        /// <summary>
        /// Which way the bridge crosses (17 §8 as amended on 2026-10-28: up, or left or right over a strip along the board;
        /// down for an anchor above the site).
        /// </summary>
        public RoundCrossing Crossing { get; }

        /// <summary>Whether the plank runs up and down (the anchor is a row below or above the site), else left to right.</summary>
        public bool Across => Crossing == RoundCrossing.Up || Crossing == RoundCrossing.Down;

        /// <summary>Whether the site is in a wall laid over the picture: its ground is stone, not water.</summary>
        public bool OnWall { get; }

        /// <summary>
        /// Where a buildable site glows: the site with <see cref="RoundBoardLayout.GlowReach"/> of a cell onto its own near
        /// bank, toward its anchor, so the glow shows the side the bridge is built from.
        /// </summary>
        public Box Glow
        {
            get
            {
                float r = Site.Width * RoundBoardLayout.GlowReach;
                return Crossing switch
                {
                    RoundCrossing.Up => new Box(Site.Left, Site.Top, Site.Right, Site.Bottom + r),
                    RoundCrossing.Down => new Box(Site.Left, Site.Top - r, Site.Right, Site.Bottom),
                    RoundCrossing.Left => new Box(Site.Left, Site.Top, Site.Right + r, Site.Bottom),
                    _ => new Box(Site.Left - r, Site.Top, Site.Right, Site.Bottom),
                };
            }
        }

        /// <summary>
        /// The built bridge's plank before it is turned: <see cref="RoundBoardLayout.PlankReach"/> beyond the site onto each
        /// bank, <see cref="RoundBoardLayout.PlankWidth"/> of a cell wide, round the site's middle.
        /// </summary>
        public Box Plank => Box.FromCenter(Site.CenterX, Site.CenterY, Site.Width * (1f + (2f * RoundBoardLayout.PlankReach)), Site.Width * RoundBoardLayout.PlankWidth);

        /// <summary>
        /// The plank picture's clockwise turn to its crossing: 90° for a bridge up or down (over a strip across the board),
        /// 0° for one left or right (over a strip along it). The plank is the same at both ends, so a crossing and its
        /// opposite share a turn and the plank keeps the light from the upper left.
        /// </summary>
        public float PlankDegrees => Across ? 90f : 0f;

        /// <summary>The plank's screen bounds once turned.</summary>
        public Box PlankBounds => Across ? Box.FromCenter(Plank.CenterX, Plank.CenterY, Plank.Height, Plank.Width) : Plank;
    }


    /// <summary>
    /// A stone bank along the stream (<see cref="RoundBoardLayout.Banks"/>, the owner, 2026-10-31): its band in the frame's
    /// cream stone and the dark line on its water side, screen pixels.
    /// </summary>
    public readonly struct RoundBank
    {
        public RoundBank(Box band, Box line)
        {
            Band = band;
            Line = line;
        }

        /// <summary>The bank's band (<c>stone.top</c>).</summary>
        public Box Band { get; }

        /// <summary>The line on its water side (<c>stone.line</c>).</summary>
        public Box Line { get; }
    }

    /// <summary>
    /// A piece of a strip carried on beyond the grid to the frame (<see cref="RoundBoardLayout.StripPieces"/>): the strip's ring
    /// cell, the virtual column and row the piece stands at (for the picture's seed) and its box, one cell in size.
    /// </summary>
    public readonly struct RoundStripPiece
    {
        public RoundStripPiece(int cell, int x, int y, Box box)
        {
            Cell = cell;
            X = x;
            Y = y;
            Box = box;
        }

        /// <summary>The ring cell of the strip the piece carries on (a <see cref="RoundCellKind.Stream"/> or <see cref="RoundCellKind.Wall"/>).</summary>
        public int Cell { get; }

        /// <summary>The column the piece stands at, as the rows would continue (negative left of the rows).</summary>
        public int X { get; }

        /// <summary>The row the piece stands at, as the rows would continue (row 0 at the bottom).</summary>
        public int Y { get; }

        /// <summary>The piece's box: one cell, the last one of a run laid against the frame.</summary>
        public Box Box { get; }
    }

    /// <summary>
    /// Where a round level's board goes on screen (spec 006 FR-040, research R7, contracts/presentation.md; the owner's board
    /// of 2026-10-28), from its <c>rowsBottomFirst</c> exactly as the rules read them:
    /// <list type="bullet">
    /// <item><description>One fixed board box for every level (<see cref="Outer"/>, <see cref="ReferenceGameplayRegions.RoundBoard"/>):
    /// its stone frame always <see cref="FrameThickness"/> thick (<see cref="Unit"/> = the box's shorter side over
    /// <see cref="FrameUnits"/>), whatever the picture's size. The rows' outer wall is that frame, never drawn per cell; a gate
    /// is the entry arch in the frame in line with its cell.</description></item>
    /// <item><description>Inside the frame one solid neutral surface (<see cref="Surface"/>, <see cref="SurfaceSlot"/>): no
    /// grid of cells, no grass, and no imprint where a cube was eaten.</description></item>
    /// <item><description>The cells inside the wall (the walkway ring and the picture) take the largest cube that fits the
    /// surface (<see cref="Cell"/>), keeping the picture's proportions, centred (<see cref="Grid"/>): a big matrix gets smaller
    /// cubes, a small one bigger cubes. Everything on the board (cubes, water, walls, planks, walkers) derives from that
    /// size.</description></item>
    /// </list>
    /// Inside the wall a <c>#</c> is the stream's water (a stone wall where the level's overlay laid it), carried on to the
    /// frame where it closes the ring (<see cref="StripPieces"/>); a bridge site is its strip's ground until its bridge is built and
    /// then a plank turned to its crossing (up, down, left or right); a material cell is the game's soft cube
    /// (<see cref="RoundLook"/>). Boards fit up to <see cref="MaxSide"/> × <see cref="MaxSide"/> with the wall. Cell indices
    /// are the rules' (<c>y × w + x</c>, row 0 at the bottom). Engine-free; presentation only.
    /// </summary>
    public sealed class RoundBoardLayout
    {
        /// <summary>The stream's asset slot (<see cref="UiRaster.Water"/>).</summary>
        public const string WaterSlot = "board.water";

        /// <summary>The built bridge's asset slot (its plank, <see cref="RoundBridgeSite.Plank"/>).</summary>
        public const string BridgeSlot = "board.bridge";

        /// <summary>A wall laid over the picture's asset slot (<see cref="UiRaster.WallStone"/>, <see cref="RoundCellKind.Wall"/>).</summary>
        public const string WallSlot = "board.wall";

        /// <summary>The board's solid neutral surface inside the frame (<see cref="UiRaster.BoardSurface"/>, <see cref="Surface"/>).</summary>
        public const string SurfaceSlot = "board.surface";

        /// <summary>The largest board side with the frame (<see cref="RoundLevel.MaxSide"/>).</summary>
        public const int MaxSide = RoundLevel.MaxSide;

        /// <summary>
        /// The fixed box's shorter side in frame units (<see cref="Unit"/>): the stone frame is <see cref="BoardLayout.Rim"/>
        /// units thick and its blocks about a unit long, on every level: the frame is <see cref="RoundScreenLook.FrameShare"/>
        /// of the box's shorter side (the owner's 0.042 of 2026-10-28).
        /// </summary>
        public const float FrameUnits = BoardLayout.Rim / RoundScreenLook.FrameShare;

        /// <summary>The surface's corner radius in frame units (the frame's dark gap round it is <see cref="BoardLayout.Gap"/>).</summary>
        public const float SurfaceRadius = 0.12f;

        /// <summary>How much a cube picture is inset into its column (each side, in cells): none (the picture keeps the gap itself, <see cref="RoundScreenLook.BoardCubeFill"/>).</summary>
        public const float CubeInset = 0f;

        /// <summary>A row's least pitch as a share of the column pitch (<see cref="RoundScreenLook.BoardRowShare"/>; a board's own is <see cref="RowPitch"/>).</summary>
        public const float RowShare = RoundScreenLook.BoardRowShare;

        /// <summary>A cube's front face as a share of the column pitch (<see cref="RoundScreenLook.BoardFrontShare"/>).</summary>
        public const float FrontShare = RoundScreenLook.BoardFrontShare;

        /// <summary>
        /// The cells of surface on each side of the rows' open ring (<see cref="RoundScreenLook.PadCells"/> less the ring the
        /// rows carry), counted when the cube size is fitted.
        /// </summary>
        public const int ExtraPad = RoundScreenLook.PadCells > 1 ? RoundScreenLook.PadCells - 1 : 0;

        /// <summary>How much of the open ring lies over the frame, both sides together, in cells (<see cref="RoundScreenLook.RingShare"/>).</summary>
        public const float RingOver = 2f * (1f - RoundScreenLook.RingShare);

        /// <summary>
        /// How far a bridge reaches beyond its site onto each bank, in cells (the owner, 2026-10-31: "make the bridges bigger,
        /// they are hard to see"; it was 0.22).
        /// </summary>
        public const float PlankReach = 0.85f;

        /// <summary>A bridge's width with its rails, in cells, half a cube wider than its strip (it was 0.78).</summary>
        public const float PlankWidth = 1.5f;

        /// <summary>
        /// A bridge shown from the start but not yet buildable is drawn this faint over the cubes (<see cref="RoundBridgeSite.Shown"/>):
        /// plainly a bridge to come, not one already built.
        /// </summary>
        public const float ShownBridgeAlpha = 0.72f;

        /// <summary>How much a buildable bridge breathes (its scale grows by this at the pulse's peak, <see cref="BridgePulse"/>).</summary>
        public const float BridgeBreath = 0.04f;

        /// <summary>How far a buildable bridge's outline stands round it at rest, in cells (<see cref="BridgeOutline"/>).</summary>
        public const float BridgeRingShare = 0.1f;

        /// <summary>How far the outline swells further out at the pulse's peak, in cells.</summary>
        public const float BridgeRingGrow = 0.14f;

        /// <summary>The outline's alpha at rest and at the pulse's peak.</summary>
        public const float BridgeRingAlphaLow = 0.45f;

        public const float BridgeRingAlphaHigh = 1f;

        /// <summary>The outline's stroke, in cells.</summary>
        public const float BridgeRingStroke = 0.13f;

        /// <summary>One pulse of a buildable bridge's outline, in seconds.</summary>
        public const float BridgePulseSeconds = 1.1f;

        /// <summary>
        /// A buildable bridge's pulse at <paramref name="seconds"/> (the owner, 2026-10-31: "the bridge's outline could pulse a
        /// little, so it shows better once it can be tapped"): 0 at rest to 1 at its peak, a smooth wave every
        /// <see cref="BridgePulseSeconds"/>.
        /// </summary>
        public static float BridgePulse(float seconds)
        {
            double phase = 2.0 * Math.PI * seconds / BridgePulseSeconds;
            return 0.5f - (0.5f * (float)Math.Cos(phase));
        }

        /// <summary>A buildable bridge's outline at <paramref name="pulse"/> (<see cref="BridgePulse"/>): its bounds swelling outward.</summary>
        public Box BridgeOutline(RoundBridgeSite site, float pulse) =>
            site.PlankBounds.Inset(-Cell * (BridgeRingShare + (BridgeRingGrow * pulse)));

        /// <summary>The outline's alpha at <paramref name="pulse"/>.</summary>
        public static float BridgeRingAlpha(float pulse) => BridgeRingAlphaLow + ((BridgeRingAlphaHigh - BridgeRingAlphaLow) * pulse);

        /// <summary>A stone bank's width along the water, in cells (<see cref="Banks"/>).</summary>
        public const float BankShare = 0.18f;

        /// <summary>The dark line on a bank's water side, in cells.</summary>
        public const float BankLineShare = 0.04f;

        /// <summary>How far a buildable site's glow reaches onto its near bank, in cells (<see cref="RoundBridgeSite.Glow"/>).</summary>
        public const float GlowReach = 0.25f;

        private readonly RoundCellKind[] _kinds;
        private readonly sbyte[] _materials;
        private readonly int[] _entries;
        private readonly IReadOnlyList<RoundBridgeChoice> _bridge;
        private readonly bool[] _stone;
        private readonly float _maxCell;

        private RoundBoardLayout(Box outer, int width, int height, RoundCellKind[] kinds, sbyte[] materials, int[] entries, IReadOnlyList<RoundBridgeChoice> bridge, bool[] stone, float maxCell, BoardCubeLook look)
        {
            _maxCell = maxCell;
            Outer = outer;
            Width = width;
            Height = height;
            _kinds = kinds;
            _materials = materials;
            _entries = entries;
            _bridge = bridge;
            _stone = stone;

            Unit = Math.Max(1f, Math.Min(outer.Width, outer.Height) / FrameUnits);
            Surface = outer.Inset(BoardLayout.Rim * Unit);
            int columns = width - 2;
            int rows = height - 2;
            // The oblique cubes (FR-064, the owner's cubes of 2026-10-28): a column pitch of Cell, a row pitch of
            // RowShare cells, and the nearest row's front face below the last row (the look's overhang: its front, the part of
            // its top beyond the row, and its shadow).
            // The ring round the picture keeps RingShare of a cell inside the frame; the rest of it lies over the frame (the
            // owner's "variant 2" of 2026-12-21).
            float across = columns + (2 * ExtraPad) - RingOver;
            float down = rows + (2 * ExtraPad) - RingOver;
            look = Opened(look, across, down, maxCell);
            Look = look;
            float tall = (down * look.RowShare) + look.Overhang;
            Cell = Math.Max(1f, Math.Min(maxCell, Math.Min(Surface.Width / across, Surface.Height / tall)));
            Grid = Box.FromCenter(Surface.CenterX, Surface.CenterY, Cell * columns, (Cell * look.RowShare * rows) + (Cell * look.Overhang));

            var gates = new List<RoundGate>();
            foreach (int cell in entries)
            {
                if (cell < 0 || cell >= width * height)
                {
                    continue;
                }

                int x = cell % width;
                int y = cell / width;
                if (IsInner(x, y))
                {
                    continue;
                }

                EntrySide side = SideOf(x, y);
                (float X, float Y) door = DoorAt(x, y);
                gates.Add(new RoundGate(cell, side, InnerBox(x, y), door, BoardLayout.ArchAt(door, side, Unit * RoundScreenLook.ArchScale)));
            }

            Gates = gates;

            var sites = new List<RoundBridgeSite>();
            for (int i = 0; i < bridge.Count; i++)
            {
                RoundBridgeChoice choice = bridge[i];
                int d = choice.Cell - choice.Anchor;
                RoundCrossing crossing = d == width ? RoundCrossing.Up : d == -width ? RoundCrossing.Down : d == -1 ? RoundCrossing.Left : RoundCrossing.Right;
                bool onWall = choice.Cell >= 0 && choice.Cell < stone.Length && stone[choice.Cell];
                sites.Add(new RoundBridgeSite(i, choice.Cell, choice.Anchor, choice.Label, CellBox(choice.Cell), CellBox(choice.Anchor), crossing, onWall, choice.Shown));
            }

            Bridges = sites;
            StripPieces = Pieces();
            Banks = BanksOf();
        }

        /// <summary>
        /// The look with its rows opened up where the picture's width decides the cube and the surface has height left: up to
        /// <see cref="RoundScreenLook.BoardRowMax"/> of a column, in hundredths (few pictures), never taller than the surface.
        /// </summary>
        private BoardCubeLook Opened(BoardCubeLook look, float across, float down, float maxCell)
        {
            float cell = Math.Min(maxCell, Surface.Width / across);
            float row = Math.Min(RoundScreenLook.BoardRowMax, ((Surface.Height / cell) - look.Overhang) / down);
            row = (float)Math.Floor((row + 1e-4f) * 100f) / 100f;
            return row > look.RowShare + 1e-4f ? look.WithRow(row) : look;
        }

        /// <summary>The rows' width, the wall included.</summary>
        public int Width { get; }

        /// <summary>The rows' height, the wall included.</summary>
        public int Height { get; }

        /// <summary>The columns inside the wall (the walkway ring and the picture): the cells the cube size is fitted to.</summary>
        public int Columns => Width - 2;

        /// <summary>The rows inside the wall.</summary>
        public int Rows => Height - 2;

        /// <summary>The fixed board box: the stone frame's outer edge, the same for every level of a screen.</summary>
        public Box Outer { get; }

        /// <summary>The frame's unit in pixels: <see cref="Outer"/>'s shorter side over <see cref="FrameUnits"/>.</summary>
        public float Unit { get; }

        /// <summary>The stone frame's thickness in pixels (its dark gap included): the same on every level.</summary>
        public float FrameThickness => BoardLayout.Rim * Unit;

        /// <summary>The solid neutral surface inside the frame: the board's background on every level.</summary>
        public Box Surface { get; }

        /// <summary>One cell's side (the cube size), in pixels: the largest that fits the cells inside the wall on <see cref="Surface"/>.</summary>
        public float Cell { get; }

        /// <summary>The cube look this board was laid out in (<see cref="BoardCubeLook.Current"/> when it was built; the game's <see cref="BoardCubeLook.Default"/>), its rows opened to the box (<see cref="BoardCubeLook.WithRow"/>).</summary>
        public BoardCubeLook Look { get; }

        /// <summary>One row's pitch on screen, in pixels: <see cref="RowShare"/> of <see cref="Cell"/>, up to a whole one where the box has the height (<see cref="RoundScreenLook.BoardRowMax"/>).</summary>
        public float RowPitch => Cell * Look.RowShare;

        /// <summary>A cube's top face on screen, in pixels (<see cref="BoardCubeLook.TopShare"/>): shorter than the row, so a band of its front shows under it.</summary>
        public float TopFace => Cell * Look.TopShare;

        /// <summary>A cube's front face under its top, in pixels: <see cref="FrontShare"/> of <see cref="Cell"/>.</summary>
        public float Front => Cell * Look.FrontShare;

        /// <summary>Where a side face turns from the top's shade to the front's (<see cref="BoardCubeLook.TopOfBody"/>; <see cref="TopShare"/> in the game's look).</summary>
        public float SideTopShare => Look.TopOfBody;

        /// <summary>The cells inside the wall, centred on <see cref="Surface"/>; its outer ring may reach half a cell over the frame (<see cref="RingOver"/>).</summary>
        public Box Grid { get; }

        /// <summary>The gates in the wall, in the level's <c>entries</c> order.</summary>
        public IReadOnlyList<RoundGate> Gates { get; }

        /// <summary>The Sprig bridge's sites, in the level's choice order (empty without a bridge).</summary>
        public IReadOnlyList<RoundBridgeSite> Bridges { get; }

        /// <summary>
        /// The strips carried on to the frame: a stream or wall cell of the walkway ring (a strip that closes the ring ends in the
        /// wall) continues in cell-sized pieces over the surface between the grid and the frame, so it never stops short of
        /// the frame on a picture narrower than the board. Drawn with the ring cell's own picture.
        /// </summary>
        public IReadOnlyList<RoundStripPiece> StripPieces { get; }

        /// <summary>
        /// Lays out <paramref name="level"/>'s board in the fixed board box <paramref name="box"/>: the stone frame on its edge,
        /// the surface inside it, and the cells inside the wall at the largest cube that fits, centred.
        /// </summary>
        public static RoundBoardLayout Fit(Box box, RoundLevel level, float maxCell = float.MaxValue) =>
            Fit(box, level.Width, level.Height, level.RowsBottomFirst, level.Entries, level.Bridge, level.OverlayCells(), maxCell);

        /// <summary>
        /// Lays out a round board of <paramref name="width"/> × <paramref name="height"/> cells (the wall included) from its
        /// <paramref name="rowsBottomFirst"/>, its gates (<paramref name="entries"/>) and its bridge sites, in the fixed board box
        /// <paramref name="box"/>. The walls among <paramref name="overlay"/>'s cells (the level's overlay,
        /// <see cref="RoundLevel.OverlayCells"/>) are a stone wall instead of water.
        /// </summary>
        public static RoundBoardLayout Fit(Box box, int width, int height, IReadOnlyList<string> rowsBottomFirst, IReadOnlyList<int> entries, IReadOnlyList<RoundBridgeChoice>? bridge, IReadOnlyList<int>? overlay = null, float maxCell = float.MaxValue, BoardCubeLook? look = null)
        {
            if (width < 3 || height < 3 || width > MaxSide || height > MaxSide)
            {
                throw new ArgumentOutOfRangeException(nameof(width), "A round board is 3 to " + MaxSide + " cells a side, its frame included.");
            }

            if (rowsBottomFirst.Count != height)
            {
                throw new ArgumentException("A round board needs one row per cell of its height.", nameof(rowsBottomFirst));
            }

            var entrySet = new HashSet<int>(entries);
            var siteSet = new HashSet<int>();
            if (bridge != null)
            {
                foreach (RoundBridgeChoice choice in bridge)
                {
                    siteSet.Add(choice.Cell);
                }
            }

            var stone = new bool[width * height];
            if (overlay != null)
            {
                foreach (int cell in overlay)
                {
                    if (cell >= 0 && cell < stone.Length)
                    {
                        stone[cell] = true;
                    }
                }
            }

            var kinds = new RoundCellKind[width * height];
            var materials = new sbyte[width * height];
            for (int y = 0; y < height; y++)
            {
                string row = rowsBottomFirst[y];
                if (row.Length != width)
                {
                    throw new ArgumentException("Every row of a round board is as long as its width.", nameof(rowsBottomFirst));
                }

                for (int x = 0; x < width; x++)
                {
                    int i = (y * width) + x;
                    char c = row[x];
                    bool edge = x == 0 || y == 0 || x == width - 1 || y == height - 1;
                    int material = c == '.' || c == '#' ? -1 : RoundMaterial.IndexOf(c);
                    if (c != '.' && c != '#' && material < 0)
                    {
                        throw new ArgumentException("Unknown round board cell '" + c + "'.", nameof(rowsBottomFirst));
                    }

                    materials[i] = (sbyte)material;
                    kinds[i] = entrySet.Contains(i) && edge ? RoundCellKind.Gate
                        : edge ? RoundCellKind.Frame
                        : siteSet.Contains(i) ? RoundCellKind.BridgeSite
                        : c == '#' ? (stone[i] ? RoundCellKind.Wall : RoundCellKind.Stream)
                        : material >= 0 ? RoundCellKind.Material
                        : RoundCellKind.Path;
                }
            }

            int[] entryCells = new int[entries.Count];
            for (int e = 0; e < entryCells.Length; e++)
            {
                entryCells[e] = entries[e];
            }

            return new RoundBoardLayout(box, width, height, kinds, materials, entryCells, bridge ?? Array.Empty<RoundBridgeChoice>(), stone, maxCell, look ?? BoardCubeLook.Current);
        }

        /// <summary>
        /// The board in the reference gameplay regions: in the fixed board box (<see cref="ReferenceGameplayRegions.RoundBoard"/>),
        /// the same on every level of the screen whatever its picture, badge or boosters.
        /// </summary>
        public static RoundBoardLayout In(ReferenceGameplayRegions regions, RoundLevel level) => Fit(regions.RoundBoard, level, MaxCell(regions.W));

        /// <summary><see cref="In(ReferenceGameplayRegions, RoundLevel)"/> in the cube look <paramref name="look"/>.</summary>
        public static RoundBoardLayout In(ReferenceGameplayRegions regions, RoundLevel level, BoardCubeLook look) =>
            Fit(regions.RoundBoard, level.Width, level.Height, level.RowsBottomFirst, level.Entries, level.Bridge, level.OverlayCells(), MaxCell(regions.W), look);

        /// <summary>
        /// The largest cell on a screen <paramref name="width"/> wide: <see cref="RoundScreenLook.BoardCubeMax"/> (pixels of a
        /// 1080-wide screen) scaled to it, over <see cref="RoundScreenLook.BoardCubeFill"/>; no cap while that is 0.
        /// </summary>
        public static float MaxCell(float width) =>
            RoundScreenLook.BoardCubeMax > 0f ? RoundScreenLook.BoardCubeMax * width / RoundScreenLook.ReferenceWidth / RoundScreenLook.BoardCubeFill : float.MaxValue;

        /// <summary>The same board moved so its frame's bottom is on <paramref name="bottom"/> (the cube size kept).</summary>
        public RoundBoardLayout DockBottom(float bottom) =>
            new RoundBoardLayout(Outer.Offset(0f, bottom - Outer.Bottom), Width, Height, _kinds, _materials, _entries, _bridge, _stone, _maxCell, Look);

        /// <summary>
        /// The stone banks along the stream (the owner, 2026-10-31: the water round the pictures "must stand out clearly", it
        /// blended with the blue cubes): on every side of a water cell inside the frame (a stream cell or a bridge site that
        /// is not stone) whose neighbour is neither water nor stone nor the frame, a band <see cref="BankShare"/> of a cell
        /// wide in the frame's cream stone with a dark line on its water side. Hosts draw them over the water and under the
        /// cubes, so a standing cube's front face covers the bank above it until it is eaten. Static: the strips never change.
        /// </summary>
        public IReadOnlyList<RoundBank> Banks { get; }

        private List<RoundBank> BanksOf()
        {
            var banks = new List<RoundBank>();
            float band = Math.Max(1f, Cell * BankShare);
            float line = Math.Max(1f, Cell * BankLineShare);
            for (int y = 1; y < Height - 1; y++)
            {
                for (int x = 1; x < Width - 1; x++)
                {
                    int cell = (y * Width) + x;
                    if (!IsWater(cell))
                    {
                        continue;
                    }

                    Box b = GroundBox(cell);
                    // Up on screen is the row above (y + 1), down the row below (y - 1).
                    if (IsShore(x, y + 1))
                    {
                        banks.Add(new RoundBank(new Box(b.Left, b.Top, b.Right, b.Top + band), new Box(b.Left, b.Top + band - line, b.Right, b.Top + band)));
                    }

                    if (IsShore(x, y - 1))
                    {
                        banks.Add(new RoundBank(new Box(b.Left, b.Bottom - band, b.Right, b.Bottom), new Box(b.Left, b.Bottom - band, b.Right, b.Bottom - band + line)));
                    }

                    if (IsShore(x - 1, y))
                    {
                        banks.Add(new RoundBank(new Box(b.Left, b.Top, b.Left + band, b.Bottom), new Box(b.Left + band - line, b.Top, b.Left + band, b.Bottom)));
                    }

                    if (IsShore(x + 1, y))
                    {
                        banks.Add(new RoundBank(new Box(b.Right - band, b.Top, b.Right, b.Bottom), new Box(b.Right - band, b.Top, b.Right - band + line, b.Bottom)));
                    }
                }
            }

            return banks;
        }

        /// <summary>Whether a cell is the stream's water: a stream cell, or a bridge site that is not in a stone wall.</summary>
        public bool IsWater(int cell) => _kinds[cell] == RoundCellKind.Stream || (_kinds[cell] == RoundCellKind.BridgeSite && !_stone[cell]);

        private bool IsShore(int x, int y)
        {
            if (!IsInner(x, y))
            {
                return false;
            }

            int cell = (y * Width) + x;
            return !IsWater(cell) && _kinds[cell] != RoundCellKind.Wall && _kinds[cell] != RoundCellKind.BridgeSite;
        }

        /// <summary>Whether (<paramref name="x"/>, <paramref name="y"/>) is inside the frame (row 0 at the bottom).</summary>
        public bool IsInner(int x, int y) => x > 0 && y > 0 && x < Width - 1 && y < Height - 1;

        /// <summary>What cell <paramref name="cell"/> is on screen.</summary>
        public RoundCellKind KindOf(int cell) => _kinds[cell];

        public RoundCellKind KindOf(int x, int y) => _kinds[(y * Width) + x];

        /// <summary>Whether a cell's ground is the stone wall laid over the picture (an overlay wall or site), not water.</summary>
        public bool IsStone(int cell) => _stone[cell];

        /// <summary>The material index of a cell in the rows (<see cref="RoundMaterial.Index"/>), or -1 for a cell without one.</summary>
        public int MaterialOf(int cell) => _materials[cell];

        /// <summary>
        /// The box of cell <paramref name="cell"/> on screen: a cell inside the wall is its grid cell; a wall cell's box lies a
        /// cell beyond the grid, as the grid would continue (the wall itself is the fixed frame).
        /// </summary>
        public Box CellBox(int cell) => CellBox(cell % Width, cell / Width);

        /// <summary>The box of the cell at (<paramref name="x"/>, <paramref name="y"/>) of the rows (row 0 at the bottom).</summary>
        public Box CellBox(int x, int y)
        {
            float left = Grid.Left + ((x - 1) * Cell);
            float top = Grid.Top + ((Height - 2 - y) * RowPitch);
            return new Box(left, top, left + Cell, top + RowPitch);
        }

        /// <summary>
        /// Where a strip cell's ground (water, a stone wall, a bridge site's) is drawn: its cell, cut at the surface's edge, so a
        /// strip that closes the ring ends at the frame and never lies over it.
        /// </summary>
        public Box GroundBox(int cell) => OnSurface(CellBox(cell));

        /// <summary>
        /// <paramref name="box"/> moved (never cut) to lie inside the board box: a well's ring or a touch target of a cell at the
        /// picture's side, which since 2026-12-21 stands close to the screen's edge.
        /// </summary>
        public Box Inside(Box box) => box.Offset(
            Math.Max(0f, Outer.Left - box.Left) - Math.Max(0f, box.Right - Outer.Right),
            Math.Max(0f, Outer.Top - box.Top) - Math.Max(0f, box.Bottom - Outer.Bottom));

        private Box OnSurface(Box box) => new Box(
            Math.Max(box.Left, Math.Min(Surface.Left, box.Right)), Math.Max(box.Top, Math.Min(Surface.Top, box.Bottom)),
            Math.Min(box.Right, Math.Max(Surface.Right, box.Left)), Math.Min(box.Bottom, Math.Max(Surface.Bottom, box.Top)));

        /// <summary>A cube's picture box in its cell (<see cref="CubeInset"/>): a column wide, <see cref="BoardCubeLook.PictureShare"/> of it tall from the cell's top.</summary>
        public Box CubeBox(int cell)
        {
            Box top = CellBox(cell);
            // The top face from the cell's top (the whole row in the game's look), its front under it, and the look's shadow.
            // The look's overlap reaches into the neighbours' columns, so touching cubes never let the surface through their seam.
            float reach = Cell * (Look.Overlap - CubeInset);
            return new Box(top.Left - reach, top.Top, top.Right + reach, top.Top + TopFace + Front + (Cell * Look.ShadowShare));
        }

        /// <summary>The share of a cube's body (top and front, no shadow) that is its top face in the game's look (<see cref="SideTopShare"/> for the board's own look).</summary>
        public const float TopShare = RoundScreenLook.BoardCubeTopShare / (RoundScreenLook.BoardCubeTopShare + FrontShare);

        /// <summary>A cube's body in its picture box: <see cref="CubeBox"/> less the gap at its sides and top (<see cref="RoundScreenLook.BoardCubeFill"/>) and its shadow below.</summary>
        public Box CubeBody(int cell)
        {
            Box box = CubeBox(cell);
            float hair = box.Width * (1f - Look.Fill) / 2f;
            return new Box(box.Left + hair, box.Top + hair, box.Right - hair, box.Bottom - (Cell * Look.ShadowShare));
        }

        /// <summary>
        /// The side face's step of a cube in cell <paramref name="cell"/> (constitution 1.2.0 VII, <see cref="RoundLook.SideStep"/>):
        /// by its column's distance from the grid's middle, the outermost columns at the full width; negative on the left.
        /// </summary>
        public int SideStepOf(int cell) => RoundLook.SideStep((cell % Width) - ((Width - 1) / 2f), (Width - 3) / 2f);

        /// <summary>The cell whose emptiness shows a cube's side face (its neighbour on the side it faces), or -1 at the middle.</summary>
        public int SideNeighbour(int cell)
        {
            int step = SideStepOf(cell);
            return step == 0 ? -1 : cell + Math.Sign(step);
        }

        /// <summary>Where the side face of the cube in <paramref name="cell"/> stands (empty at the middle, <see cref="RoundLook.SideBox"/>).</summary>
        public Box SideBox(int cell) => RoundLook.SideBox(CubeBody(cell), SideStepOf(cell), Look.CornerShare);

        /// <summary>
        /// Where a walker stands on cell <paramref name="cell"/> of its route: the middle of a cell inside the wall, or in the
        /// middle of the stone frame in line with the nearest inside cell for a wall cell or a gate (a gate's
        /// <see cref="RoundGate.Door"/>).
        /// </summary>
        public (float X, float Y) Point(int cell)
        {
            int x = cell % Width;
            int y = cell / Width;
            if (IsInner(x, y))
            {
                Box box = CellBox(x, y);
                return (box.CenterX, box.CenterY);
            }

            return DoorAt(x, y);
        }

        /// <summary>The cell of the rows under the screen point (<paramref name="px"/>, <paramref name="py"/>) inside the wall, or -1.</summary>
        public int CellAt(float px, float py)
        {
            int x = 1 + (int)Math.Floor((px - Grid.Left) / Cell);
            int y = Height - 2 - (int)Math.Floor((py - Grid.Top) / RowPitch);
            return IsInner(x, y) ? (y * Width) + x : -1;
        }

        /// <summary>The wall a frame cell is in: the bottom or top row first, then the left or right column.</summary>
        private EntrySide SideOf(int x, int y) =>
            y == 0 ? EntrySide.Bottom : y == Height - 1 ? EntrySide.Top : x == 0 ? EntrySide.Left : EntrySide.Right;

        /// <summary>The box of the inside cell nearest to (<paramref name="x"/>, <paramref name="y"/>).</summary>
        private Box InnerBox(int x, int y) =>
            CellBox(Math.Max(1, Math.Min(Width - 2, x)), Math.Max(1, Math.Min(Height - 2, y)));

        /// <summary>The middle of the stone frame on a wall cell's side, in line with its nearest inside cell.</summary>
        private (float X, float Y) DoorAt(int x, int y)
        {
            Box inner = InnerBox(x, y);
            float mid = (BoardLayout.Gap + (BoardLayout.Stone / 2f)) * Unit;
            return SideOf(x, y) switch
            {
                EntrySide.Top => (inner.CenterX, Surface.Top - mid),
                EntrySide.Left => (Surface.Left - mid, inner.CenterY),
                EntrySide.Right => (Surface.Right + mid, inner.CenterY),
                _ => (inner.CenterX, Surface.Bottom + mid),
            };
        }

        /// <summary>The pieces carrying the ring's strip cells on to the frame (<see cref="StripPieces"/>).</summary>
        private List<RoundStripPiece> Pieces()
        {
            var pieces = new List<RoundStripPiece>();
            var across = new List<(int Step, float Start)>();
            var down = new List<(int Step, float Start)>();
            for (int y = 1; y < Height - 1; y++)
            {
                for (int x = 1; x < Width - 1; x++)
                {
                    bool ring = x == 1 || y == 1 || x == Width - 2 || y == Height - 2;
                    RoundCellKind kind = KindOf(x, y);
                    if (!ring || (kind != RoundCellKind.Stream && kind != RoundCellKind.Wall))
                    {
                        continue;
                    }

                    // The run starts at the ring cell; where the ring already reaches the frame there is nothing to carry on.
                    Box box = CellBox(x, y);
                    Steps(across, box.Left, x == 1 ? Surface.Left : x == Width - 2 ? Surface.Right : box.Left, x == 1 ? -1 : 1, Cell);
                    Steps(down, box.Top, y == 1 ? Surface.Bottom : y == Height - 2 ? Surface.Top : box.Top, y == 1 ? 1 : -1, RowPitch);
                    int cell = (y * Width) + x;
                    foreach ((int sx, float left) in across)
                    {
                        foreach ((int sy, float top) in down)
                        {
                            if (sx != 0 || sy != 0)
                            {
                                pieces.Add(new RoundStripPiece(cell, x + sx, y - sy, OnSurface(new Box(left, top, left + Cell, top + RowPitch))));
                            }
                        }
                    }
                }
            }

            return pieces;
        }

        /// <summary>
        /// The starts of a run of cell-sized pieces from a cell starting at <paramref name="start"/> toward the frame's
        /// <paramref name="edge"/> (<paramref name="direction"/> -1 toward smaller coordinates): the cell itself (step 0),
        /// then whole cells, the last laid against the edge.
        /// </summary>
        private static void Steps(List<(int Step, float Start)> into, float start, float edge, int direction, float pitch)
        {
            into.Clear();
            into.Add((0, start));
            float room = direction < 0 ? start - edge : edge - (start + pitch);
            if (room < 0.5f)
            {
                return;
            }

            int count = (int)Math.Ceiling((room / pitch) - 0.01f);
            for (int k = 1; k <= count; k++)
            {
                float at = start + (direction * k * pitch);
                at = direction < 0 ? Math.Max(at, edge) : Math.Min(at, edge - pitch);
                into.Add((direction * k, at));
            }
        }
    }
}
