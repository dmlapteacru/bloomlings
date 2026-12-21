namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The round level screen's sizes and its pods' queue (spec 006 FR-049, FR-064; contracts/presentation.md; the owner's
    /// level screen of 2026-10-28: "a bigger board and a bigger picture; the pods without their extra box, volumetric like
    /// cubes, in exactly 3 rows one after another, no indicator of how many more; as in the reference game"). Every size is the
    /// owner's value from the board constructor (<c>tools/board-constructor</c>, its "copy the values" block of 2026-10-28),
    /// one named constant each under the constructor's key, so new values plug in without touching the layout
    /// (<c>ScreenLayout.RoundGameplay</c>).
    /// <list type="bullet">
    /// <item><description>The constructor draws a 1080 × 2340 phone (<see cref="ReferenceWidth"/>, <see cref="ReferenceHeight"/>):
    /// widths and cubes are shares of the screen's width W, heights shares of its height H. The game takes H as the
    /// reference phone's (W × 2340 / 1080), so the owner's proportions hold on every phone.</description></item>
    /// <item><description>Where the safe area is shorter than that stack (a 16:9 phone, or the insets of a notch), the places,
    /// the boosters and the pod cubes shrink by one factor until they fit (<c>ScreenLayout.RoundFit</c>). The board no longer
    /// shrinks with them (the owner's choice "variant 2" of 2026-12-21, "the cubes look small when there are many"): it keeps its
    /// width and takes all the height between the top bar and the places.</description></item>
    /// <item><description>The board box is one fixed box on every level of a screen, from the fullest layout (the booster
    /// row, and the Hard badge's room where the host shows one).</description></item>
    /// </list>
    /// No dependency beyond the language: the level tester links this file alone for its minimal look.
    /// </summary>
    public static class RoundScreenLook
    {
        /// <summary>The constructor's phone width in pixels (<c>screen</c>).</summary>
        public const float ReferenceWidth = 1080f;

        /// <summary>The constructor's phone height in pixels: shares of H are of W × this / <see cref="ReferenceWidth"/>.</summary>
        public const float ReferenceHeight = 2340f;

        // ---- The board box ----

        /// <summary>
        /// The board box's width, as a share of W, on every phone (the owner's "variant 2" of 2026-12-21: nearly to the edges;
        /// 0.953 times the stack's shrink before, 0.90 of a 19.5:9 phone and 0.75 of a 16:9 one).
        /// </summary>
        public const float BoardWidthShare = 0.985f;

        /// <summary>The tallest the board box may be, as a share of its width: it takes the height left over the places up to this.</summary>
        public const float BoardTallest = 1.08f;

        /// <summary>The places' bar's and the boosters' width, as a share of W (the board box's own until 2026-12-21).</summary>
        public const float TrayWidthShare = 0.953f;

        /// <summary>
        /// The board's height the tray's sizes are fitted with, as a share of H (constructor <c>boardHeightShare</c>): the
        /// places, the boosters and the pods stay the size they had beside a board this tall (<c>ScreenLayout.RoundFit</c>).
        /// </summary>
        public const float BoardHeightShare = 0.44f;

        /// <summary>
        /// The room over the board the tray's sizes are fitted with, from the screen's top, as a share of H (constructor
        /// <c>boardTopShare</c>). The box itself starts <see cref="BarGapShare"/> under the top bar.
        /// </summary>
        public const float BoardTopShare = 0.1f;

        /// <summary>
        /// The top bar's band (Pause, the level's sign, the speed pill), as a share of H (constructor <c>topBarShare</c>): the
        /// constructor's picture of it. The game keeps its buttons' own sizes under the top inset; the board box keeps clear of
        /// them by <see cref="BarGapShare"/>.
        /// </summary>
        public const float TopBarShare = 0.105f;

        /// <summary>The air between the top bar's buttons (or the Hard badge's room under them) and the board box, as a share of W.</summary>
        public const float BarGapShare = 0.015f;

        /// <summary>
        /// The stone frame's thickness, as a share of the box's shorter side (constructor <c>frameShare</c>), the same on every
        /// level; the frame's unit is <c>RoundBoardLayout.FrameUnits</c> = <c>BoardLayout.Rim</c> / this. The owner's "smaller
        /// borders" of 2026-12-21 (0.042 before).
        /// </summary>
        public const float FrameShare = 0.018f;

        /// <summary>The entry arch in frame units over the frame's own (the arch keeps about its size in the thinner frame).</summary>
        public const float ArchScale = 1.9f;

        /// <summary>
        /// How much of the open ring round the picture the cube size leaves inside the frame, in cells (the owner's "the picture
        /// closer to the edges" of 2026-12-21; a whole cell before): the ring's other half lies over the frame, where the walkers
        /// pass along the picture's sides.
        /// </summary>
        public const float RingShare = 0.5f;

        /// <summary>
        /// The walkway ring round the picture, in cubes (constructor <c>padCells</c>): the level's rows carry one open ring
        /// inside their wall, so 1 fits the rows as they are; each cube more leaves one more cell of surface on each side.
        /// </summary>
        public const int PadCells = 1;

        /// <summary>
        /// A board cube's body as a share of its column (the owner's look "E3" of 2026-11-03, after 0.98 of 2026-10-28 and E2's
        /// 0.955: "a strong grey strip between the cubes, look at the reference game"): the cubes touch, parted only by each
        /// cube's own darker edge (<see cref="BoardEdge"/>) and, between rows, by the band of its front.
        /// </summary>
        public const float BoardCubeFill = 1f;

        /// <summary>
        /// How far a board cube's picture reaches into each neighbour's column, as a share of the column (E3): touching pictures
        /// drawn at fractional pixels overlap a little, so the surface never shows through their antialiased seam.
        /// </summary>
        public const float BoardCubeOverlap = 0.025f;

        /// <summary>The dark edge of a board cube's own deeper shade round its body, its strongest alpha (E3; 0.45 before): the seam between touching cubes.</summary>
        public const float BoardEdge = 0.7f;

        /// <summary>
        /// The board's oblique cubes (the owner's "like the reference game, somehow at an angle", 2026-10-28; flat 2D, no vanishing
        /// point, constitution VII): a row's pitch as a share of the column pitch, so each cube's top is wider than tall
        /// (the reference game's 30 px rows on 34 px columns).
        /// </summary>
        public const float BoardRowShare = 0.88f;

        /// <summary>
        /// The most a row's pitch opens up to, as a share of the column pitch (the owner's "stretch the picture over the board" of
        /// 2026-12-21): where the picture's width decides the cube and the box has height left, the rows open from
        /// <see cref="BoardRowShare"/> up to square cells (<see cref="BoardCubeLook.WithRow"/>), never past the box.
        /// </summary>
        public const float BoardRowMax = 1f;

        /// <summary>
        /// A board cube's top face, from its cell's top to its front, as a share of the cube's width (the owner's look "E2"/"E3" of
        /// 2026-11-03: "every cube still reads as a cube in the middle of a big picture"): shorter than the row
        /// (<see cref="BoardRowShare"/>), so every cube shows a darker band of its front, <see cref="BoardRowShare"/> − this
        /// tall, under its top even where the cell in front is filled.
        /// </summary>
        public const float BoardCubeTopShare = 0.755f;

        /// <summary>
        /// A board cube's front face under its top, as a share of the cube's width (the owner's look "E2"/"E3" of 2026-11-03, after
        /// 0.38 of 2026-10-28). Drawn far rows first, the nearer cube hides all of it but its top band; the whole front shows
        /// on the picture's bottom edge, at steps of the silhouette and where a cube was eaten.
        /// </summary>
        public const float BoardFrontShare = 0.30f;

        /// <summary>The rounded bevel along a cube top's lower edge, as a share of the column pitch.</summary>
        public const float BoardBevelShare = 0.10f;

        // The board cube's shading of the owner's look "E2"/"E3" of 2026-11-03 (BoardCubeLook.Default; the pods keep the old shading).

        /// <summary>How strong the light rim along a board cube top's upper and left edges is (1 was the old look).</summary>
        public const float BoardRim = 1.2f;

        /// <summary>How much lighter than its hue a board cube's top is (0.1 was the old look).</summary>
        public const float BoardTopLift = 0.12f;

        /// <summary>How dark the bevel turning down along the top's lower edge gets (0.6 was the old look).</summary>
        public const float BoardBevelDark = 0.5f;

        /// <summary>The front's darkening at its upper edge, the band every cube shows (0.12 was the old look).</summary>
        public const float BoardFrontLight = 0.24f;

        /// <summary>The front's darkening at its foot (0.32 was the old look).</summary>
        public const float BoardFrontDeep = 0.44f;

        /// <summary>The dark seam round a board cube's top (0.45 was the old look).</summary>
        public const float BoardSeam = 0.5f;

        /// <summary>The soft light spot's radius as a share of the width (0.085 was the old look).</summary>
        public const float BoardGlossSize = 0.06f;

        /// <summary>The soft shadow under a board cube's foot onto the surface, how far below it, as a share of the width.</summary>
        public const float BoardShadowShare = 0.05f;

        /// <summary>The board cube's shadow's strongest alpha.</summary>
        public const float BoardShadowAlpha = 0.35f;

        /// <summary>Whether the shadow also darkens the gaps between cubes (E3: no, only under a cube's foot onto the surface).</summary>
        public const bool BoardShadowSides = false;

        /// <summary>
        /// A cube's side face at the board's outermost column, as a share of the cube's width (constitution 1.2.0 VII, the
        /// owner's "with side faces" of 2026-10-28; the reference game's 0.10 at 34 px cells): a cube left of the centre shows its
        /// left side, right of it its right side, linear in the distance from the centre and 0 there, and only where the
        /// neighbouring cell on that side is empty. Pods and places alike, by their place across the screen.
        /// </summary>
        public const float SideShare = 0.10f;

        /// <summary>How many widths a side face takes on each side of the centre (the side pictures a colour has).</summary>
        public const int SideSteps = 5;

        /// <summary>
        /// The board cubes' soft light spot at their top's lower right, its strongest alpha (the owner's "softer gloss" of
        /// 2026-10-28: a small blurred glow fading out); none on the pods and in the places.
        /// </summary>
        public const float CubeGloss = 0.8f;

        /// <summary>A board cube's corner radius, as a share of its width (the reference game's soft corners; the owner's look "E2"/"E3" of 2026-11-03, after 0.12).</summary>
        public const float CubeCornerShare = 0.16f;

        /// <summary>The square cube tiles' light spot (the finished picture's tiles; the board's old look, kept when the board changed on 2026-11-03).</summary>
        public const float TileGloss = 0.32f;

        /// <summary>A pod's, a place's and a square cube tile's corner radius, as a share of its width (kept at the board's old 0.12 on 2026-11-03).</summary>
        public const float PodCornerShare = 0.12f;

        /// <summary>The bevel along a pod's, a place's and a square cube tile's top, as a share of its width (× 0.8; kept at the board's old 0.12 on 2026-11-03).</summary>
        public const float PodBevelShare = 0.12f;

        /// <summary>
        /// A pod's front face (its base) under its top, as a share of its height: the pods, the cubes in the places and the
        /// flights (the owner's choice of 2026-10-28: lower than the board's, "у лотов пониже").
        /// </summary>
        public const float CubeDepthShare = 0.26f;

        /// <summary>How much of <see cref="CubeDepthShare"/> a waiting pod's flatter base keeps (rows 2 and 3).</summary>
        public const float WaitingFlatten = 0.7f;

        /// <summary>A waiting pod's front face: <see cref="CubeDepthShare"/> × <see cref="WaitingFlatten"/>.</summary>
        public const float WaitingDepthShare = CubeDepthShare * WaitingFlatten;

        /// <summary>The white outline round a top-row pod (the one that takes the tap), as a share of its width.</summary>
        public const float PodRingShare = 0.05f;

        /// <summary>How opaque a waiting pod's number is (the reference game's half-clear numbers under the top row).</summary>
        public const float WaitingCountAlpha = 0.6f;

        /// <summary>
        /// The largest a board cube's side may be, in pixels of a 1080-wide screen (scaled with W; constructor
        /// <c>boardCubeMaxPx</c>); 0 (the owner's null) puts no cap, so a small picture fills the box.
        /// </summary>
        public const float BoardCubeMax = 0f;

        // ---- The tray ----

        /// <summary>The gap between the board box and the places' row, as a share of H (constructor <c>gapAfterBoardShare</c>).</summary>
        public const float GapAfterBoardShare = 0.03f;

        /// <summary>
        /// The places' row, as a share of H (constructor <c>slotsRowShare</c>): one cream bar as wide as the board box holding
        /// the places (five, six with Extra Slot).
        /// </summary>
        public const float SlotsRowShare = 0.085f;

        /// <summary>The booster row, as a share of H (constructor <c>boostersRowShare</c>), right under the places.</summary>
        public const float BoostersRowShare = 0.075f;

        /// <summary>A booster tile's side, as a share of the booster row's height (the constructor's 0.86).</summary>
        public const float BoosterTileShare = 0.86f;

        /// <summary>A pod cube's side, as a share of W (constructor <c>podCubeShare</c>); narrower only where the columns need it.</summary>
        public const float PodCubeShare = 0.15f;

        /// <summary>The gap between two cubes of a column, as a share of W (constructor <c>podGapShare</c>); 1.5 of it above the pods.</summary>
        public const float PodGapShare = 0.02f;

        /// <summary>The gap between two columns, in cubes (the constructor's 0.7 of a cube).</summary>
        public const float ColumnGap = 0.7f;

        /// <summary>The widest the columns may spread, as a share of W: six columns of cubes and their gaps fit it.</summary>
        public const float ColumnsShare = 0.96f;

        /// <summary>
        /// How many pods of a column the tray shows (constructor <c>podRows</c>; the owner, 2026-10-28): the top pod and the
        /// next two, one after another, never under each other, and no "+N" for the rest.
        /// </summary>
        public const int PodRows = 3;

        /// <summary>The space under the pods, above the bottom inset, as a share of W.</summary>
        public const float BottomShare = 0.02f;

        // ---- The pods' look ----

        /// <summary>
        /// How far a waiting pod's colour (rows 2 and 3) is lightened toward white (constructor <c>inactiveLighten</c>): the
        /// owner's choice of 2026-10-28 (0.12, as the reference game barely lightens; the waiting cue is the half-clear number and the
        /// flatter base), within <see cref="ReadableInactiveLighten"/>.
        /// </summary>
        public const float InactiveLighten = 0.12f;

        /// <summary>
        /// The most a waiting pod's colour may be lightened while every waiting colour stays at least the palette's readability
        /// bound (CIEDE2000 10) from every other material's colour, top row or waiting (FR-047's measure): above it, a waiting
        /// water reads as sky and a waiting petal as blush. <see cref="InactiveLighten"/> above this is the owner's choice.
        /// </summary>
        public const float ReadableInactiveLighten = 0.18f;

        /// <summary>The count's type size on a pod cube, as a share of the cube's side.</summary>
        public const float CountShare = 0.42f;

    }
}
