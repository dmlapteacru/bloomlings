using System;
using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>What a physics item is made of: its class, its knock threshold and how it breaks (or lands) follow from it.</summary>
    public enum PhysicsMaterial
    {
        Glass,
        Porcelain,
        Fruit,
        Clay,
        Wood,
        Tin,
        Rubber,
        Wool,

        /// <summary>The garden wall's mossy stone: scaffolding and the boulder, which nothing breaks.</summary>
        Moss,

        /// <summary>Grey river stone: the stones from a pebble to a big one, which nothing breaks either.</summary>
        Stone,
    }

    /// <summary>
    /// The four classes the player reads from an item's material (the owner's decision of 2026-12-14, plan §4.6): it pops at one
    /// hit (glass, porcelain, fruit), cracks first and breaks at the second (clay, wood: the pots and the bricks), never breaks
    /// and must be shoved off the table (tin, rubber, wool), or is stone (the mossy scaffolding, the boulder and the grey
    /// stones: never breaks, heavy, shoved off too). A stage is clear when nothing at all is left on the table.
    /// </summary>
    public enum PhysicsClass
    {
        Pops,
        Cracks,
        Shoves,
        Stone,
    }

    /// <summary>
    /// How an item falls: stands firm, tips over (tall or top-heavy), rolls (round), slides (flat), bridges two towers (a plank
    /// or a slab), bounces (rubber), or crushes what it lands on (the boulder).
    /// </summary>
    public enum PhysicsFall
    {
        Stable,
        Tippy,
        Roller,
        Slider,
        Beam,
        Bouncer,
        Crusher,
    }

    /// <summary>
    /// How an item ends, for its debris and sound: glass and porcelain shatter, fruit splats, clay crumbles, wood splinters; what
    /// never breaks only lands on the floor: tin clanks, rubber bounces, wool flops, stone thuds.
    /// </summary>
    public enum PhysicsBreak
    {
        Shatter,
        Splat,
        Crumble,
        Splinter,
        Clank,
        Bounce,
        Flop,
        Thud,
    }

    /// <summary>
    /// The flat outline the 2D drawing gives an item (the interim art, playtest/design/SlingshotPhysicsArt.cs), around its box's
    /// middle: a box, a box with cut corners, a trapezoid standing on its narrow foot, a circle, a bottle, a house, a watering
    /// can, a boot. The physics builds its solids from <see cref="PhysicsVolumes.Parts"/>, never from this.
    /// </summary>
    public enum PhysicsShape
    {
        Box,
        Chamfer,
        Trapezoid,
        Circle,
        Bottle,
        House,
        Spout,
        Boot,
    }

    /// <summary>
    /// The things on the table: the twenty the owner approved on 2026-12-14 (plan §4.6), grouped by class, then the stone and
    /// the brick of the owner's word later that day ("round; jars of different sizes, stones, bricks": plan §4.7).
    /// </summary>
    public enum PhysicsItemKind
    {
        Jar,
        Bottle,
        Cup,
        Plate,
        Vase,
        Apple,
        Pot,
        HoneyPot,
        Crate,
        Plank,
        Birdhouse,
        Keg,
        Can,
        WateringCan,
        Ball,
        Yarn,
        Boot,
        Slab,
        Post,
        Boulder,
        Stone,
        Brick,

        // The building set of the owner's word of 2026-12-22 ("revise our things, or stack them more logically, so it looks
        // organic"): eight kinds in whole units (PhysicsVolumes.Unit), one material and one big emblem each, of the four families.

        /// <summary>A painted wooden block, one unit, its emblem raised in a sunk panel on every side.</summary>
        Block,

        /// <summary>A pale stone beam, three units, a leaf on it: standing a pillar, lying a lintel.</summary>
        Beam,

        /// <summary>A small oak barrel, one unit, an acorn on it.</summary>
        Barrel,

        /// <summary>A tall enamel churn, three units, a drop on it.</summary>
        Churn,

        /// <summary>A jar of jam, one unit, a big fruit on it.</summary>
        Preserve,

        /// <summary>A glazed flower pot, one unit, a flower on it.</summary>
        Planter,

        /// <summary>A toadstool's cap for a tower's roof, one unit: soft, it pops as fruit does.</summary>
        Toadstool,

        /// <summary>A tiled roof, three units long, a flower in its gable.</summary>
        Gable,
    }

    /// <summary>
    /// One kind of item: its short code, material, the numbers its body uses, and the flat outline the interim 2D drawing gives
    /// it. Its solids and its size in 3D come from <see cref="PhysicsVolumes"/> (<see cref="Size"/>).
    /// </summary>
    public sealed class PhysicsItemSpec
    {
        public PhysicsItemSpec(PhysicsItemKind kind, char code, PhysicsMaterial material, PhysicsShape shape, PhysicsFall fall,
            float width, float height, float detail, float density, float friction, float restitution, float rolling = 0f, float wall = 0f, float fill = 0f, float level = 0f)
        {
            Kind = kind;
            Code = code;
            Material = material;
            Shape = shape;
            Fall = fall;
            Width = width;
            Height = height;
            Detail = detail;
            Density = density;
            Friction = friction;
            Restitution = restitution;
            Rolling = rolling;
            Wall = wall;
            Fill = fill;
            Level = level;
        }

        public PhysicsItemKind Kind { get; }

        /// <summary>A one-character name (the balance tool's traces).</summary>
        public char Code { get; }

        public PhysicsMaterial Material { get; }

        /// <summary>The flat outline of the interim 2D drawing (see <see cref="PhysicsShape"/>).</summary>
        public PhysicsShape Shape { get; }

        public PhysicsFall Fall { get; }

        /// <summary>
        /// The flat drawing's box, in its own cells (its widest extent and its height; a circle's diameter both): the interim 2D
        /// art draws into a box of the item's 3D width and height scaled from it. The body's size is <see cref="Size"/>.
        /// </summary>
        public float Width { get; }

        public float Height { get; }

        /// <summary>
        /// The flat outline's one more number, in the same cells: a trapezoid's foot width, a chamfer's cut, a bottle's neck
        /// width, a house's body width, a watering can's body width, a boot's shaft width; 0 for the others.
        /// </summary>
        public float Detail { get; }

        /// <summary>
        /// Its mass a cubic cell, hollows counted in: the body's mass is this times the volume of its solids
        /// (<see cref="PhysicsPart.Volume"/>), so a jar or a stone twice as big weighs eight times as much.
        /// </summary>
        public float Density { get; }

        /// <summary>
        /// Its grip and its bounce. Two things rub with the geometric mean of their grips and bounce with that of their bounces
        /// (<see cref="PhysicsItems.Between"/>), so tin on tin slips where rubber on wood holds.
        /// </summary>
        public float Friction { get; }

        public float Restitution { get; }

        /// <summary>
        /// Its rolling resistance: the lever arm of the turning force that holds a round thing back where it touches, as a share of
        /// its round body's radius (so a large jar runs out about as far as a small one). A ball on a flat rolls to a stop as in
        /// life and one at rest stays at rest; two things touching share the sum of theirs. 0: flat things, which never roll.
        /// </summary>
        public float Rolling { get; }

        /// <summary>
        /// How its mass lies in its body (part 0; a flower pot's rim too, <see cref="PhysicsVolumes.Hollows"/>): the wall of a
        /// hollow one (cells; 0: solid through), and what is in it, its
        /// density as a share of the wall's (<see cref="Fill"/>) up to a share of the hollow's height (<see cref="Level"/>): an
        /// empty boot is all shell, a bottle has its weight at its foot, a jar of jam is solid. Only where the weight lies
        /// (the centre of mass, the turning inertia); how much there is, is <see cref="Density"/>'s.
        /// </summary>
        public float Wall { get; }

        public float Fill { get; }

        public float Level { get; }

        /// <summary>Its upright box in 3D, cells (width, height, depth; a plank's and a slab's width is their span, a jar's and a stone's their size).</summary>
        public (float Width, float Height, float Depth) Size => PhysicsVolumes.Size(Kind);

        public PhysicsClass Class => PhysicsItems.ClassOf(Material);

        /// <summary>The hits it takes to break: one for what pops, two for what cracks; 0: it never breaks (shove it off).</summary>
        public int Hits => Class switch
        {
            PhysicsClass.Pops => 1,
            PhysicsClass.Cracks => 2,
            _ => 0,
        };

        public bool Breakable => Hits > 0;

        public PhysicsBreak Break => PhysicsItems.BreakOf(Material);

        /// <summary>The knock (the speed an impact takes away from it, cells a second) that costs it one hit; infinity: knocks never do.</summary>
        public float Threshold => PhysicsItems.ThresholdOf(Material);

        /// <summary>Whether a stage gives it its width (<see cref="PhysicsVolumes.TakesSpan"/>): a plank's and a slab's length, a jar's and a stone's size.</summary>
        public bool Spans => PhysicsVolumes.TakesSpan(Kind);

        /// <summary>Whether its span is a size, its height and depth growing with it (a jar, a stone: <see cref="PhysicsVolumes.Scales"/>).</summary>
        public bool Scales => PhysicsVolumes.Scales(Kind);
    }

    /// <summary>
    /// One piece of a stage: its kind, where its middle stands on the table (x along it, z away from the viewer), its pose and,
    /// for a plank or a slab, its span (along its own width, so a turned slab spans along z), for a jar or a stone its size (its
    /// width: <see cref="PhysicsVolumes.SmallJar"/>, <see cref="PhysicsVolumes.Pebble"/>; 0 its own). It drops onto what is under it.
    /// </summary>
    public readonly struct PhysicsPiece
    {
        public PhysicsPiece(PhysicsItemKind kind, float x, float z, PhysicsPose pose = PhysicsPose.Upright, float span = 0f, int look = 0, float turn = 0f)
        {
            Look = look;
            Turn = turn;
            Kind = kind;
            X = x;
            Z = z;
            Pose = pose;
            Span = span;
        }

        public PhysicsItemKind Kind { get; }

        public float X { get; }

        public float Z { get; }

        public PhysicsPose Pose { get; }

        public float Span { get; }

        /// <summary>Which of its kind's looks it wears, from 1 (<see cref="PhysicsSet.Wear"/>); 0: the page chooses among its neighbours'. The rules never ask.</summary>
        public int Look { get; }

        /// <summary>How far it is turned about the upright axis from its pose (radians, as <see cref="PhysicsBoard.Turn"/>): what stands on a turned table turns with it.</summary>
        public float Turn { get; }
    }

    /// <summary>
    /// One piece where a stage puts it: its kind, pose and span, its box's middle (cells; y up from the table's top) and the box
    /// it takes in its pose (its extents along x, y and z).
    /// </summary>
    public readonly struct PhysicsPlacement
    {
        public PhysicsPlacement(PhysicsItemKind kind, PhysicsPose pose, float span, float x, float y, float z, float width, float height, float depth, int look = 0, float turn = 0f)
        {
            Look = look;
            Turn = turn;
            Kind = kind;
            Pose = pose;
            Span = span;
            X = x;
            Y = y;
            Z = z;
            Width = width;
            Height = height;
            Depth = depth;
        }

        public PhysicsItemKind Kind { get; }

        public PhysicsPose Pose { get; }

        public float Span { get; }

        public float X { get; }

        public float Y { get; }

        public float Z { get; }

        /// <summary>Its extents along x, y and z in its pose.</summary>
        public float Width { get; }

        public float Height { get; }

        public float Depth { get; }

        public float Top => Y + (Height / 2f);

        /// <summary>The look its stage gives it (<see cref="PhysicsPiece.Look"/>).</summary>
        public int Look { get; }

        /// <summary>Its turn about the upright axis from its pose (<see cref="PhysicsPiece.Turn"/>).</summary>
        public float Turn { get; }

        public PhysicsRotation Rotation => PhysicsRotation.Of(Pose, Turn);
    }

    /// <summary>One stage of the physics slingshot: its pieces, placed in order, and its reward (the precomputed version's stage of the same number).</summary>
    public sealed class PhysicsStage
    {
        public PhysicsStage(IReadOnlyList<PhysicsPiece> pieces, SlingshotStage reward, IReadOnlyList<PhysicsBoard>? boards = null)
        {
            Pieces = pieces;
            Reward = reward;
            Boards = boards ?? PhysicsBoard.One;
        }

        /// <summary>The tables it stands on, one or two.</summary>
        public IReadOnlyList<PhysicsBoard> Boards { get; }

        public IReadOnlyList<PhysicsPiece> Pieces { get; }

        private IReadOnlyList<PhysicsPlacement>? _placements;

        /// <summary>Where the pieces stand (<see cref="PhysicsItems.Place"/>), worked out once: the same stage is loaded many times over.</summary>
        public IReadOnlyList<PhysicsPlacement> Placements => _placements ??= PhysicsItems.Place(Pieces, Boards);

        /// <summary>The reward (the precomputed version's stage of the same number: its reward, amount and booster).</summary>
        public SlingshotStage Reward { get; }
    }

    /// <summary>
    /// The physics slingshot's items and stages (the owner's decisions of 2026-12-13 and 2026-12-14, plan §4.5–4.7: twenty
    /// objects in four classes read from their material, no hit counters, the goal an empty table; big structures in the middle
    /// of the table; then "round; jars of different sizes, stones, bricks": jars in three sizes, stones from a pebble to a big
    /// one, bricks), engine-free: the game builds its bodies from them, the page draws them.
    /// </summary>
    public static class PhysicsItems
    {
        /// <summary>The flat outline's bottle neck, house roof and boot sole, as shares of their height (the solids' own, <see cref="PhysicsVolumes"/>).</summary>
        public const float NeckShare = PhysicsVolumes.NeckShare, RoofShare = PhysicsVolumes.RoofShare, SoleShare = PhysicsVolumes.SoleShare;

        /// <summary>The flat outline's watering can body, as a share of its height (its spout rises to the top).</summary>
        public const float SpoutBodyShare = PhysicsVolumes.CanBodyHeightShare;

        private static readonly PhysicsItemSpec[] Specs =
        {
            // kind, code, material, flat outline (shape, fall, width, height, detail: the interim 2D drawing), density (a cubic
            // cell), friction, restitution; then, named, the rolling resistance and how a hollow one's weight lies.
            //
            // The masses that come of it (density x the volume of its solids), beside the acorn's 0.65 (the recordings of 2026-12-22: a
            // hollow thing or a block about a half of the ball that fells it, a stone beam three times it), squeezed so that light things
            // carry heavy ones in one stack:
            //   plate 0.13, plank 0.14 a cell of its length, apple, ball and yarn 0.15, small jar 0.16, cup 0.17, pebble and can 0.20,
            //   vase 0.26, brick 0.27, bottle 0.29, watering can 0.32, boot 0.35, keg (an empty one, for the show) and pot 0.49,
            //   jar 0.55, cobble 0.56, birdhouse and honey pot 0.67, crate 0.75, large jar 1.31, big stone 1.34, slab 2.5 a cell of its
            //   length, post 2.6, boulder 2.7. (The stones weighed half as much while the acorn weighed 0.6: it went on past them.)
            // The keg, the crate and the honey pot weighed 1.26, 1.10 and 0.94 until the packed tables (2026-12-22): one such
            // thing was then a shot of its own, two rows of them never went over together.
            new PhysicsItemSpec(PhysicsItemKind.Jar, 'g', PhysicsMaterial.Glass, PhysicsShape.Chamfer, PhysicsFall.Stable, 0.64f, 0.78f, 0.08f, 1.2f, 0.4f, 0.05f, rolling: 0.12f),
            new PhysicsItemSpec(PhysicsItemKind.Bottle, 'b', PhysicsMaterial.Glass, PhysicsShape.Bottle, PhysicsFall.Tippy, 0.38f, 1.14f, 0.17f, 1.95f, 0.4f, 0.05f, rolling: 0.12f, wall: 0.045f, fill: 0.45f, level: 0.45f),
            new PhysicsItemSpec(PhysicsItemKind.Cup, 'u', PhysicsMaterial.Porcelain, PhysicsShape.Trapezoid, PhysicsFall.Stable, 0.56f, 0.44f, 0.36f, 1f, 0.45f, 0.05f, rolling: 0.12f, wall: 0.06f, fill: 0.25f, level: 0.8f),
            new PhysicsItemSpec(PhysicsItemKind.Plate, 'p', PhysicsMaterial.Porcelain, PhysicsShape.Box, PhysicsFall.Slider, 0.96f, 0.14f, 0f, 2.4f, 0.35f, 0.05f, rolling: 0.12f),
            new PhysicsItemSpec(PhysicsItemKind.Vase, 'v', PhysicsMaterial.Porcelain, PhysicsShape.Trapezoid, PhysicsFall.Tippy, 0.46f, 0.86f, 0.26f, 1.5f, 0.45f, 0.05f, rolling: 0.12f, wall: 0.06f, fill: 0.3f, level: 0.4f),
            new PhysicsItemSpec(PhysicsItemKind.Apple, 'a', PhysicsMaterial.Fruit, PhysicsShape.Circle, PhysicsFall.Roller, 0.46f, 0.46f, 0f, 1.5f, 0.55f, 0.12f, rolling: 0.12f),
            new PhysicsItemSpec(PhysicsItemKind.Pot, 'c', PhysicsMaterial.Clay, PhysicsShape.Trapezoid, PhysicsFall.Stable, 0.74f, 0.72f, 0.46f, 1.15f, 0.75f, 0.02f, rolling: 0.12f, wall: 0.08f, fill: 0.45f, level: 0.9f),
            new PhysicsItemSpec(PhysicsItemKind.HoneyPot, 'h', PhysicsMaterial.Clay, PhysicsShape.Circle, PhysicsFall.Stable, 0.72f, 0.72f, 0f, 1.4f, 0.65f, 0.03f, rolling: 0.12f, wall: 0.08f, fill: 0.7f, level: 0.9f),
            new PhysicsItemSpec(PhysicsItemKind.Crate, 'w', PhysicsMaterial.Wood, PhysicsShape.Box, PhysicsFall.Stable, 0.84f, 0.76f, 0f, 0.75f, 0.7f, 0.08f, wall: 0.08f, fill: 0.4f, level: 0.85f),
            new PhysicsItemSpec(PhysicsItemKind.Plank, '=', PhysicsMaterial.Wood, PhysicsShape.Box, PhysicsFall.Beam, 1f, 0.18f, 0f, 0.9f, 0.7f, 0.08f),
            new PhysicsItemSpec(PhysicsItemKind.Birdhouse, 'n', PhysicsMaterial.Wood, PhysicsShape.House, PhysicsFall.Tippy, 0.82f, 0.9f, 0.64f, 1.1f, 0.7f, 0.08f, wall: 0.08f),
            new PhysicsItemSpec(PhysicsItemKind.Keg, 'r', PhysicsMaterial.Wood, PhysicsShape.Circle, PhysicsFall.Roller, 0.8f, 0.8f, 0f, 1f, 0.7f, 0.05f, rolling: 0.12f, wall: 0.08f, fill: 0.8f, level: 0.95f),
            new PhysicsItemSpec(PhysicsItemKind.Can, 't', PhysicsMaterial.Tin, PhysicsShape.Chamfer, PhysicsFall.Bouncer, 0.44f, 0.58f, 0.05f, 1.36f, 0.4f, 0.25f, rolling: 0.12f, wall: 0.03f, fill: 0.35f, level: 1f),
            new PhysicsItemSpec(PhysicsItemKind.WateringCan, 'l', PhysicsMaterial.Tin, PhysicsShape.Spout, PhysicsFall.Tippy, 0.96f, 0.7f, 0.58f, 1.75f, 0.45f, 0.15f, rolling: 0.12f, wall: 0.04f, fill: 0.25f, level: 0.35f),
            new PhysicsItemSpec(PhysicsItemKind.Ball, 'm', PhysicsMaterial.Rubber, PhysicsShape.Circle, PhysicsFall.Bouncer, 0.48f, 0.48f, 0f, 1.2f, 0.9f, 0.55f, rolling: 0.1f, wall: 0.06f),
            new PhysicsItemSpec(PhysicsItemKind.Yarn, 'y', PhysicsMaterial.Wool, PhysicsShape.Circle, PhysicsFall.Roller, 0.52f, 0.52f, 0f, 1f, 1f, 0f, rolling: 0.25f),
            new PhysicsItemSpec(PhysicsItemKind.Boot, 's', PhysicsMaterial.Rubber, PhysicsShape.Boot, PhysicsFall.Tippy, 0.66f, 0.84f, 0.38f, 1.45f, 0.95f, 0.2f, rolling: 0.15f, wall: 0.05f),
            new PhysicsItemSpec(PhysicsItemKind.Slab, '#', PhysicsMaterial.Moss, PhysicsShape.Chamfer, PhysicsFall.Beam, 1f, 0.42f, 0.06f, 5.6f, 0.95f, 0f),
            new PhysicsItemSpec(PhysicsItemKind.Post, '|', PhysicsMaterial.Moss, PhysicsShape.Chamfer, PhysicsFall.Tippy, 0.42f, 1.26f, 0.06f, 5.6f, 0.95f, 0f),
            new PhysicsItemSpec(PhysicsItemKind.Boulder, 'o', PhysicsMaterial.Moss, PhysicsShape.Chamfer, PhysicsFall.Crusher, 0.86f, 0.6f, 0.12f, 5.8f, 0.95f, 0f, rolling: 0.23f),

            // The stones tumble a turn or two and settle on a flat, as dense as the mossy stone; the brick is the clay pot's clay,
            // rough and steady in a wall.
            new PhysicsItemSpec(PhysicsItemKind.Stone, 'q', PhysicsMaterial.Stone, PhysicsShape.Chamfer, PhysicsFall.Roller, 0.52f, 0.38f, 0.1f, 5.6f, 0.85f, 0.05f, rolling: 0.19f),
            new PhysicsItemSpec(PhysicsItemKind.Brick, 'k', PhysicsMaterial.Clay, PhysicsShape.Chamfer, PhysicsFall.Stable, 0.72f, 0.26f, 0.03f, 2.1f, 0.8f, 0.02f),

            // The building set: a block 0.29, a beam 1.42, a barrel 0.23, a churn 0.44, a jar 0.24, a pot 0.25, a toadstool 0.13, a gable 0.51.
            new PhysicsItemSpec(PhysicsItemKind.Block, 'B', PhysicsMaterial.Wood, PhysicsShape.Box, PhysicsFall.Stable, 0.64f, 0.64f, 0f, 1.1f, 0.7f, 0.08f),
            new PhysicsItemSpec(PhysicsItemKind.Beam, 'I', PhysicsMaterial.Stone, PhysicsShape.Box, PhysicsFall.Beam, 0.42f, 1.26f, 0f, 1.8f, 0.85f, 0.02f),
            new PhysicsItemSpec(PhysicsItemKind.Barrel, 'K', PhysicsMaterial.Wood, PhysicsShape.Chamfer, PhysicsFall.Roller, 0.64f, 0.64f, 0.05f, 1.2f, 0.65f, 0.08f, rolling: 0.12f, wall: 0.06f, fill: 0.4f, level: 0.9f),
            new PhysicsItemSpec(PhysicsItemKind.Churn, 'T', PhysicsMaterial.Tin, PhysicsShape.Chamfer, PhysicsFall.Tippy, 0.42f, 1.26f, 0.04f, 0.72f, 0.5f, 0.2f, rolling: 0.12f, wall: 0.04f, fill: 0.3f, level: 0.5f),
            new PhysicsItemSpec(PhysicsItemKind.Preserve, 'J', PhysicsMaterial.Glass, PhysicsShape.Chamfer, PhysicsFall.Stable, 0.64f, 0.64f, 0.08f, 1.2f, 0.45f, 0.05f, rolling: 0.12f),
            new PhysicsItemSpec(PhysicsItemKind.Planter, 'P', PhysicsMaterial.Clay, PhysicsShape.Trapezoid, PhysicsFall.Stable, 0.64f, 0.64f, 0.5f, 1.4f, 0.7f, 0.02f, rolling: 0.12f, wall: 0.06f, fill: 0.5f, level: 0.9f),
            new PhysicsItemSpec(PhysicsItemKind.Toadstool, 'A', PhysicsMaterial.Fruit, PhysicsShape.Circle, PhysicsFall.Stable, 0.64f, 0.64f, 0f, 0.95f, 0.65f, 0.1f, rolling: 0.14f),
            new PhysicsItemSpec(PhysicsItemKind.Gable, 'M', PhysicsMaterial.Clay, PhysicsShape.Box, PhysicsFall.Stable, 1.26f, 0.42f, 0f, 1.3f, 0.75f, 0.02f),
        };

        /// <summary>
        /// The grip or the bounce between two things from each one's own (the geometric mean): the tablecloth's
        /// (<see cref="ClothFriction"/>, <see cref="ClothRestitution"/>) and an item's, or two items'.
        /// </summary>
        public static float Between(float a, float b) => (float)Math.Sqrt(a * b);

        /// <summary>
        /// How the acorn, hard and round, springs back off a material (the share of the speed between them that comes back), about half: it
        /// comes away at a walking pace from a stone that weighs three or four times as much, and hardly goes on after two light things.
        /// What breaks lets it through instead.
        /// </summary>
        public static float Rebound(PhysicsMaterial material) => material switch
        {
            PhysicsMaterial.Stone => 0.55f,
            PhysicsMaterial.Moss => 0.55f,
            PhysicsMaterial.Rubber => 0.5f,
            PhysicsMaterial.Tin => 0.5f,
            PhysicsMaterial.Wool => 0.05f,
            PhysicsMaterial.Fruit => 0.1f,
            _ => 0.5f,
        };

        /// <summary>The table's cloth: how it grips what stands on it and how little it lets things bounce.</summary>
        public const float ClothFriction = 0.6f, ClothRestitution = 0.4f;

        /// <summary>Every kind, in the enum's order.</summary>
        public static IReadOnlyList<PhysicsItemSpec> All => Specs;

        public static PhysicsItemSpec Of(PhysicsItemKind kind) => Specs[(int)kind];

        public static PhysicsClass ClassOf(PhysicsMaterial material) => material switch
        {
            PhysicsMaterial.Glass => PhysicsClass.Pops,
            PhysicsMaterial.Porcelain => PhysicsClass.Pops,
            PhysicsMaterial.Fruit => PhysicsClass.Pops,
            PhysicsMaterial.Clay => PhysicsClass.Cracks,
            PhysicsMaterial.Wood => PhysicsClass.Cracks,
            PhysicsMaterial.Moss => PhysicsClass.Stone,
            PhysicsMaterial.Stone => PhysicsClass.Stone,
            _ => PhysicsClass.Shoves,
        };

        public static PhysicsBreak BreakOf(PhysicsMaterial material) => material switch
        {
            PhysicsMaterial.Glass => PhysicsBreak.Shatter,
            PhysicsMaterial.Porcelain => PhysicsBreak.Shatter,
            PhysicsMaterial.Fruit => PhysicsBreak.Splat,
            PhysicsMaterial.Clay => PhysicsBreak.Crumble,
            PhysicsMaterial.Wood => PhysicsBreak.Splinter,
            PhysicsMaterial.Tin => PhysicsBreak.Clank,
            PhysicsMaterial.Rubber => PhysicsBreak.Bounce,
            PhysicsMaterial.Wool => PhysicsBreak.Flop,
            _ => PhysicsBreak.Thud,
        };

        /// <summary>
        /// The knock that costs an item of <paramref name="material"/> one hit (see <see cref="PhysicsItemSpec.Threshold"/>; at
        /// gravity 9 a fall of h cells lands at about √(18h)): glass and porcelain at a fall of a third of a cell or a topple,
        /// fruit a little more, clay at a fall off a shelf (about a cell), wood only at a heavy landing; never what does not break.
        /// </summary>
        public static float ThresholdOf(PhysicsMaterial material) => material switch
        {
            PhysicsMaterial.Glass => 2.4f,
            PhysicsMaterial.Porcelain => 2.4f,
            PhysicsMaterial.Fruit => 2.9f,
            PhysicsMaterial.Clay => 4.1f,
            PhysicsMaterial.Wood => 6.6f,
            _ => float.PositiveInfinity,
        };

        /// <summary>
        /// Where a stage puts its pieces, in order: each comes down from straight above onto whatever earlier pieces it meets, or
        /// the table under it (<paramref name="boards"/>; the usual one's top, y = 0, when none is given), and stands touching it exactly. It is the solids that meet (<see cref="PhysicsVolumes.Parts"/>, the
        /// colliders' own), so a can lying on two cans settles into their groove, a plate on a plate sits in its dish, a cup beside
        /// a bottle's shoulder passes it by, and nothing is ever set into anything else.
        /// </summary>
        public static List<PhysicsPlacement> Place(IReadOnlyList<PhysicsPiece> pieces, IReadOnlyList<PhysicsBoard>? boards = null)
        {
            var placed = new List<PhysicsPlacement>();
            var solids = new List<PhysicsSolid[]>();
            foreach (PhysicsPiece piece in pieces)
            {
                if (piece.Span < 0f || (piece.Span > 0f && !Of(piece.Kind).Spans))
                {
                    throw new ArgumentException("only a plank, a slab, a jar or a stone takes a span: " + piece.Kind);
                }

                (float w, float h, float d) = PhysicsVolumes.Posed(piece.Kind, piece.Pose, piece.Span, piece.Turn);
                PhysicsRotation turn = PhysicsRotation.Of(piece.Pose, piece.Turn);
                IReadOnlyList<PhysicsPart> parts = PhysicsVolumes.Parts(piece.Kind, piece.Span);
                PhysicsSolid[] coming = Solids(parts, turn, piece.X, 0f, piece.Z);

                // On the table by its lowest point, or higher up on whatever stands in its way.
                double middle = double.MinValue;
                foreach (PhysicsSolid solid in coming)
                {
                    middle = Math.Max(middle, solid.Reach(0.0, -1.0, 0.0));
                }

                middle += Under(piece.X, piece.Z, boards);
                for (int i = 0; i < placed.Count; i++)
                {
                    PhysicsPlacement under = placed[i];
                    if (Math.Abs(piece.X - under.X) >= (w + under.Width) / 2f || Math.Abs(piece.Z - under.Z) >= (d + under.Depth) / 2f || under.Top + (h / 2f) <= middle)
                    {
                        continue;
                    }

                    foreach (PhysicsSolid upper in coming)
                    {
                        foreach (PhysicsSolid lower in solids[i])
                        {
                            middle = Math.Max(middle, PhysicsSolid.Drop(upper, lower, middle));
                        }
                    }
                }

                var at = new PhysicsPlacement(piece.Kind, piece.Pose, piece.Span, piece.X, (float)middle, piece.Z, w, h, d, piece.Look, piece.Turn);
                placed.Add(at);
                solids.Add(Solids(parts, turn, at.X, at.Y, at.Z));
            }

            return placed;
        }

        /// <summary>The height of the table's top under a place: the table it lies over, the higher of two; else the nearest one's.</summary>
        private static float Under(float x, float z, IReadOnlyList<PhysicsBoard>? boards)
        {
            float top = float.MinValue, near = 0f, nearest = float.MaxValue;
            foreach (PhysicsBoard board in boards ?? PhysicsBoard.One)
            {
                float dx = x - board.X, dz = z - board.Z, away = (dx * dx) + (dz * dz);
                top = board.Over(x, z) ? Math.Max(top, board.Y) : top;
                (nearest, near) = away < nearest ? (away, board.Y) : (nearest, near);
            }

            return top > float.MinValue ? top : near;
        }

        /// <summary>The least of a thing that has to stand over what carries it (cells; <see cref="Lifted"/>).</summary>
        public const float LeastBearing = 0.1f;

        /// <summary>
        /// The pieces of a layout that something catches at its side: a neighbour they overlap by less than
        /// <see cref="LeastBearing"/> holds them higher than all they really stand on would (a cup on the edge of the next one's
        /// handle, a pile of plates on a jar's shoulder), so they seem to hang. A stage has none: move them apart, or over it.
        /// </summary>
        public static List<int> Lifted(IReadOnlyList<PhysicsPlacement> placed, IReadOnlyList<PhysicsBoard>? boards = null)
        {
            var lifted = new List<int>();
            var solids = new List<PhysicsSolid[]>();
            for (int i = 0; i < placed.Count; i++)
            {
                PhysicsPlacement at = placed[i];
                PhysicsSolid[] own = Solids(PhysicsVolumes.Parts(at.Kind, at.Span), at.Rotation, at.X, at.Y, at.Z);
                solids.Add(own);

                // How much lower it would come (0: as it stands) on the table and on what it stands well over.
                double drop = double.MinValue;
                foreach (PhysicsSolid solid in own)
                {
                    drop = Math.Max(drop, solid.Reach(0.0, -1.0, 0.0) + Under(at.X, at.Z, boards));
                }

                for (int j = 0; j < i && drop < -Hanging; j++)
                {
                    foreach (PhysicsSolid upper in own)
                    {
                        foreach (PhysicsSolid lower in solids[j])
                        {
                            if (PhysicsSolid.Bearing(upper, lower) >= LeastBearing)
                            {
                                drop = Math.Max(drop, PhysicsSolid.Drop(upper, lower, drop));
                            }
                        }
                    }
                }

                if (drop < -Hanging)
                {
                    lifted.Add(i);
                }
            }

            return lifted;
        }

        /// <summary>How much higher than its real support a piece may stand and not be <see cref="Lifted"/> (cells).</summary>
        private const double Hanging = 0.01;

        private static PhysicsSolid[] Solids(IReadOnlyList<PhysicsPart> parts, PhysicsRotation turn, float x, float y, float z)
        {
            var solids = new PhysicsSolid[parts.Count];
            for (int i = 0; i < solids.Length; i++)
            {
                solids[i] = new PhysicsSolid(parts[i], turn, x, y, z);
            }

            return solids;
        }

        // ---- Packs: the runs of pieces stages are built of (the owner's word of 2026-12-21: "stacked in packs, in several levels,
        // layers, rows"). Each gives its pieces from the bottom up, so a stage lists its packs and shelves in the order they stand.

        /// <summary>
        /// A block of like things round (<paramref name="x"/>, <paramref name="z"/>): <paramref name="columns"/> along the table,
        /// <paramref name="rows"/> deep, <paramref name="layers"/> high, each touching its neighbours and standing on the one under
        /// it (<paramref name="gap"/> cells between columns, when they should not touch). One layer of what cannot carry
        /// (<see cref="PhysicsVolumes.Carries"/>: bottles, boots, round things).
        /// </summary>
        public static IEnumerable<PhysicsPiece> Block(PhysicsItemKind kind, float x, float z, int columns, int rows, int layers = 1, PhysicsPose pose = PhysicsPose.Upright, float size = 0f, float gap = 0f)
        {
            Stacks(kind, pose, layers);
            (float w, _, float d) = PhysicsVolumes.Posed(kind, pose, size);
            for (int layer = 0; layer < layers; layer++)
            {
                for (int row = rows - 1; row >= 0; row--)
                {
                    for (int i = 0; i < columns; i++)
                    {
                        yield return P(kind, x + (Off(i, columns) * (w + gap)), z + (Off(row, rows) * d), pose, size);
                    }
                }
            }
        }

        /// <summary>
        /// Things standing in a stepped wall, each layer one column fewer and each thing over the joint of two under it (a wall of
        /// cans or cups at a fair), <paramref name="rows"/> deep. For things with a flat top wide enough: cans, cups and pots
        /// (upside down best), jars, crates, kegs, honey pots; <paramref name="gap"/> cells between columns (under a half of a thing's
        /// top).
        /// </summary>
        public static IEnumerable<PhysicsPiece> Steps(PhysicsItemKind kind, float x, float z, int bottom, int rows, int layers, PhysicsPose pose = PhysicsPose.Upright, float size = 0f, float gap = 0f)
        {
            Stacks(kind, pose, layers);
            for (int layer = 0; layer < layers && layer < bottom; layer++)
            {
                foreach (PhysicsPiece piece in Block(kind, x, z, bottom - layer, rows, 1, pose, size, gap))
                {
                    yield return piece;
                }
            }
        }

        /// <summary>
        /// A brick wall in running bond: <paramref name="bricks"/> bricks long, <paramref name="rows"/> deep (an even number, so a
        /// brick turned across closes the wall's ends where the joints shift by half a brick), <paramref name="courses"/> high.
        /// </summary>
        public static IEnumerable<PhysicsPiece> Courses(float x, float z, int bricks, int rows, int courses)
        {
            if (rows < 2 || rows % 2 != 0)
            {
                throw new ArgumentException("a wall in bond is an even number of bricks deep");
            }

            (float w, _, float d) = PhysicsVolumes.Size(PhysicsItemKind.Brick);
            for (int course = 0; course < courses; course++)
            {
                if (course % 2 == 0)
                {
                    foreach (PhysicsPiece piece in Block(PhysicsItemKind.Brick, x, z, bricks, rows))
                    {
                        yield return piece;
                    }

                    continue;
                }

                foreach (PhysicsPiece piece in Block(PhysicsItemKind.Brick, x, z, bricks - 1, rows))
                {
                    yield return piece;
                }

                for (int end = -1; end <= 1; end += 2)
                {
                    for (int pair = 0; pair < rows / 2; pair++)
                    {
                        yield return P(PhysicsItemKind.Brick, x + (end * ((bricks * w) - d) / 2f), z + (Off(pair, rows / 2) * w), PhysicsPose.Turned);
                    }
                }
            }
        }

        /// <summary>
        /// A shelf: <paramref name="boards"/> planks (or slabs) of the length <paramref name="span"/> side by side from the back to
        /// the front, round (<paramref name="x"/>, <paramref name="z"/>). Three planks (2.1) lie over any pack on the table, two
        /// slabs (1.72) over crates, kegs or jars two deep.
        /// </summary>
        public static IEnumerable<PhysicsPiece> Shelf(float x, float z, float span, int boards = 3, PhysicsItemKind kind = PhysicsItemKind.Plank) =>
            Block(kind, x, z, 1, boards, 1, PhysicsPose.Upright, span);

        /// <summary>
        /// Round things lying with their tops to the viewer, <paramref name="bottom"/> touching side by side and each layer over
        /// them one fewer, nested in the grooves, <paramref name="rows"/> deep. The bottom layer needs a stop at each end
        /// (<see cref="Stops"/>), or it rolls apart under the weight.
        /// </summary>
        public static IEnumerable<PhysicsPiece> Lying(PhysicsItemKind kind, float x, float z, int bottom, int rows, int layers, float size = 0f) =>
            Steps(kind, x, z, bottom, rows, layers, PhysicsPose.LyingZ, size);

        /// <summary>
        /// The stops of a lying pile (<see cref="Lying"/>): one at each end of its bottom layer for each of its <paramref name="rows"/>,
        /// touching it. A brick (standing on its long edge, or two), a crate, a stone or a post does.
        /// </summary>
        public static IEnumerable<PhysicsPiece> Stops(PhysicsItemKind stop, PhysicsItemKind kind, float x, float z, int bottom, int rows, float size = 0f, float stopSize = 0f, PhysicsPose pose = PhysicsPose.Upright)
        {
            (float w, _, float d) = PhysicsVolumes.Posed(kind, PhysicsPose.LyingZ, size);
            (float stopW, _, float stopD) = PhysicsVolumes.Posed(stop, pose, stopSize);
            float reach = ((bottom * w) + stopW) / 2f;
            d = Math.Max(d, stopD);
            for (int row = rows - 1; row >= 0; row--)
            {
                for (int end = -1; end <= 1; end += 2)
                {
                    yield return P(stop, x + (end * reach), z + (Off(row, rows) * d), pose, stopSize);
                }
            }
        }

        /// <summary>
        /// A pile of <paramref name="count"/> like things on one spot (plates in each other's dishes, three to a course; bricks,
        /// crates).
        /// </summary>
        public static IEnumerable<PhysicsPiece> Pile(PhysicsItemKind kind, float x, float z, int count, PhysicsPose pose = PhysicsPose.Upright, float size = 0f) =>
            Block(kind, x, z, 1, 1, count, pose, size);

        /// <summary>A pack over one layer high is of things that carry each other (<see cref="PhysicsVolumes.Carries"/>), or lies.</summary>
        private static void Stacks(PhysicsItemKind kind, PhysicsPose pose, int layers)
        {
            if (layers > 1 && pose != PhysicsPose.LyingX && pose != PhysicsPose.LyingZ && !PhysicsVolumes.Carries(kind))
            {
                throw new ArgumentException("nothing stands on a " + kind + ": a top layer only");
            }
        }

        /// <summary>The place of the <paramref name="i"/>th of <paramref name="count"/> in a row round its middle, in pitches.</summary>
        private static float Off(int i, int count) => i - ((count - 1) / 2f);

        private static PhysicsPiece P(PhysicsItemKind kind, float x, float z, PhysicsPose pose, float span = 0f) => new PhysicsPiece(kind, x, z, pose, span);

        /// <summary>The six tables, built of the set in whole units, growing from one to the next (<see cref="PhysicsSetStages"/>).</summary>
        public static IReadOnlyList<PhysicsStage> Stages => PhysicsSetStages.Stages;
    }
}
