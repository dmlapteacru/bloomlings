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
        public PhysicsPiece(PhysicsItemKind kind, float x, float z, PhysicsPose pose = PhysicsPose.Upright, float span = 0f)
        {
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
    }

    /// <summary>
    /// One piece where a stage puts it: its kind, pose and span, its box's middle (cells; y up from the table's top) and the box
    /// it takes in its pose (its extents along x, y and z).
    /// </summary>
    public readonly struct PhysicsPlacement
    {
        public PhysicsPlacement(PhysicsItemKind kind, PhysicsPose pose, float span, float x, float y, float z, float width, float height, float depth)
        {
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

        public PhysicsRotation Rotation => PhysicsRotation.Of(Pose);
    }

    /// <summary>One stage of the physics slingshot: its pieces, placed in order, and its reward (the precomputed version's stage of the same number).</summary>
    public sealed class PhysicsStage
    {
        public PhysicsStage(IReadOnlyList<PhysicsPiece> pieces, SlingshotStage reward)
        {
            Pieces = pieces;
            Reward = reward;
        }

        public IReadOnlyList<PhysicsPiece> Pieces { get; }

        private IReadOnlyList<PhysicsPlacement>? _placements;

        /// <summary>Where the pieces stand (<see cref="PhysicsItems.Place"/>), worked out once: the same stage is loaded many times over.</summary>
        public IReadOnlyList<PhysicsPlacement> Placements => _placements ??= PhysicsItems.Place(Pieces);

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
            // The masses that come of it (density x the volume of its solids), as in life but squeezed so that light things carry
            // heavy ones and heavy ones light in one stack (about 12 to 1 from the boulder to a pebble):
            //   pebble 0.10, plate 0.13, plank 0.14 a cell of its length, apple, ball and yarn 0.15, small jar 0.16, cup 0.17,
            //   can 0.20, vase 0.26, brick 0.27, cobble 0.28, bottle 0.29, watering can 0.32, boot 0.35, pot 0.49, jar 0.55,
            //   big stone and birdhouse 0.67, honey pot 0.94, crate 1.10, slab 1.25 a cell of its length, keg 1.26, post 1.29,
            //   large jar 1.31, boulder 1.33. (A slab over a cell long is the one heavier thing: a lintel, not a shelf.)
            new PhysicsItemSpec(PhysicsItemKind.Jar, 'g', PhysicsMaterial.Glass, PhysicsShape.Chamfer, PhysicsFall.Stable, 0.64f, 0.78f, 0.08f, 1.2f, 0.4f, 0.05f, rolling: 0.12f),
            new PhysicsItemSpec(PhysicsItemKind.Bottle, 'b', PhysicsMaterial.Glass, PhysicsShape.Bottle, PhysicsFall.Tippy, 0.38f, 1.14f, 0.17f, 1.95f, 0.4f, 0.05f, rolling: 0.12f, wall: 0.045f, fill: 0.45f, level: 0.45f),
            new PhysicsItemSpec(PhysicsItemKind.Cup, 'u', PhysicsMaterial.Porcelain, PhysicsShape.Trapezoid, PhysicsFall.Stable, 0.56f, 0.44f, 0.36f, 1f, 0.45f, 0.05f, rolling: 0.12f, wall: 0.06f, fill: 0.25f, level: 0.8f),
            new PhysicsItemSpec(PhysicsItemKind.Plate, 'p', PhysicsMaterial.Porcelain, PhysicsShape.Box, PhysicsFall.Slider, 0.96f, 0.14f, 0f, 2.4f, 0.35f, 0.05f, rolling: 0.12f),
            new PhysicsItemSpec(PhysicsItemKind.Vase, 'v', PhysicsMaterial.Porcelain, PhysicsShape.Trapezoid, PhysicsFall.Tippy, 0.46f, 0.86f, 0.26f, 1.5f, 0.45f, 0.05f, rolling: 0.12f, wall: 0.06f, fill: 0.3f, level: 0.4f),
            new PhysicsItemSpec(PhysicsItemKind.Apple, 'a', PhysicsMaterial.Fruit, PhysicsShape.Circle, PhysicsFall.Roller, 0.46f, 0.46f, 0f, 1.5f, 0.55f, 0.12f, rolling: 0.12f),
            new PhysicsItemSpec(PhysicsItemKind.Pot, 'c', PhysicsMaterial.Clay, PhysicsShape.Trapezoid, PhysicsFall.Stable, 0.74f, 0.72f, 0.46f, 1.15f, 0.75f, 0.02f, rolling: 0.12f, wall: 0.08f, fill: 0.45f, level: 0.9f),
            new PhysicsItemSpec(PhysicsItemKind.HoneyPot, 'h', PhysicsMaterial.Clay, PhysicsShape.Circle, PhysicsFall.Stable, 0.72f, 0.72f, 0f, 1.95f, 0.65f, 0.03f, rolling: 0.12f, wall: 0.08f, fill: 0.7f, level: 0.9f),
            new PhysicsItemSpec(PhysicsItemKind.Crate, 'w', PhysicsMaterial.Wood, PhysicsShape.Box, PhysicsFall.Stable, 0.84f, 0.76f, 0f, 1.1f, 0.7f, 0.08f, wall: 0.08f, fill: 0.4f, level: 0.85f),
            new PhysicsItemSpec(PhysicsItemKind.Plank, '=', PhysicsMaterial.Wood, PhysicsShape.Box, PhysicsFall.Beam, 1f, 0.18f, 0f, 0.9f, 0.7f, 0.08f),
            new PhysicsItemSpec(PhysicsItemKind.Birdhouse, 'n', PhysicsMaterial.Wood, PhysicsShape.House, PhysicsFall.Tippy, 0.82f, 0.9f, 0.64f, 1.1f, 0.7f, 0.08f, wall: 0.08f),
            new PhysicsItemSpec(PhysicsItemKind.Keg, 'r', PhysicsMaterial.Wood, PhysicsShape.Circle, PhysicsFall.Roller, 0.8f, 0.8f, 0f, 2.6f, 0.7f, 0.05f, rolling: 0.12f, wall: 0.08f, fill: 0.8f, level: 0.95f),
            new PhysicsItemSpec(PhysicsItemKind.Can, 't', PhysicsMaterial.Tin, PhysicsShape.Chamfer, PhysicsFall.Bouncer, 0.44f, 0.58f, 0.05f, 1.36f, 0.4f, 0.25f, rolling: 0.12f, wall: 0.03f, fill: 0.35f, level: 1f),
            new PhysicsItemSpec(PhysicsItemKind.WateringCan, 'l', PhysicsMaterial.Tin, PhysicsShape.Spout, PhysicsFall.Tippy, 0.96f, 0.7f, 0.58f, 1.75f, 0.45f, 0.15f, rolling: 0.12f, wall: 0.04f, fill: 0.25f, level: 0.35f),
            new PhysicsItemSpec(PhysicsItemKind.Ball, 'm', PhysicsMaterial.Rubber, PhysicsShape.Circle, PhysicsFall.Bouncer, 0.48f, 0.48f, 0f, 1.2f, 0.9f, 0.55f, rolling: 0.1f, wall: 0.06f),
            new PhysicsItemSpec(PhysicsItemKind.Yarn, 'y', PhysicsMaterial.Wool, PhysicsShape.Circle, PhysicsFall.Roller, 0.52f, 0.52f, 0f, 1f, 1f, 0f, rolling: 0.25f),
            new PhysicsItemSpec(PhysicsItemKind.Boot, 's', PhysicsMaterial.Rubber, PhysicsShape.Boot, PhysicsFall.Tippy, 0.66f, 0.84f, 0.38f, 1.45f, 0.95f, 0.2f, rolling: 0.15f, wall: 0.05f),
            new PhysicsItemSpec(PhysicsItemKind.Slab, '#', PhysicsMaterial.Moss, PhysicsShape.Chamfer, PhysicsFall.Beam, 1f, 0.42f, 0.06f, 2.8f, 0.95f, 0f),
            new PhysicsItemSpec(PhysicsItemKind.Post, '|', PhysicsMaterial.Moss, PhysicsShape.Chamfer, PhysicsFall.Tippy, 0.42f, 1.26f, 0.06f, 2.8f, 0.95f, 0f),
            new PhysicsItemSpec(PhysicsItemKind.Boulder, 'o', PhysicsMaterial.Moss, PhysicsShape.Chamfer, PhysicsFall.Crusher, 0.86f, 0.6f, 0.12f, 2.9f, 0.95f, 0f, rolling: 0.23f),

            // The stones tumble a turn or two and settle on a flat, as dense as the mossy stone; the brick is the clay pot's clay,
            // rough and steady in a wall.
            new PhysicsItemSpec(PhysicsItemKind.Stone, 'q', PhysicsMaterial.Stone, PhysicsShape.Chamfer, PhysicsFall.Roller, 0.52f, 0.38f, 0.1f, 2.8f, 0.85f, 0.05f, rolling: 0.19f),
            new PhysicsItemSpec(PhysicsItemKind.Brick, 'k', PhysicsMaterial.Clay, PhysicsShape.Chamfer, PhysicsFall.Stable, 0.72f, 0.26f, 0.03f, 2.1f, 0.8f, 0.02f),
        };

        /// <summary>
        /// The grip or the bounce between two things from each one's own (the geometric mean): the tablecloth's
        /// (<see cref="ClothFriction"/>, <see cref="ClothRestitution"/>) and an item's, or two items'.
        /// </summary>
        public static float Between(float a, float b) => (float)Math.Sqrt(a * b);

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
        /// the table (y = 0), and stands touching it exactly. It is the solids that meet (<see cref="PhysicsVolumes.Parts"/>, the
        /// colliders' own), so a can lying on two cans settles into their groove, a plate on a plate sits in its dish, a cup beside
        /// a bottle's shoulder passes it by, and nothing is ever set into anything else.
        /// </summary>
        public static List<PhysicsPlacement> Place(IReadOnlyList<PhysicsPiece> pieces)
        {
            var placed = new List<PhysicsPlacement>();
            var solids = new List<PhysicsSolid[]>();
            foreach (PhysicsPiece piece in pieces)
            {
                if (piece.Span < 0f || (piece.Span > 0f && !Of(piece.Kind).Spans))
                {
                    throw new ArgumentException("only a plank, a slab, a jar or a stone takes a span: " + piece.Kind);
                }

                (float w, float h, float d) = PhysicsVolumes.Posed(piece.Kind, piece.Pose, piece.Span);
                PhysicsRotation turn = PhysicsRotation.Of(piece.Pose);
                IReadOnlyList<PhysicsPart> parts = PhysicsVolumes.Parts(piece.Kind, piece.Span);
                PhysicsSolid[] coming = Solids(parts, turn, piece.X, 0f, piece.Z);

                // On the table by its lowest point, or higher up on whatever stands in its way.
                double middle = double.MinValue;
                foreach (PhysicsSolid solid in coming)
                {
                    middle = Math.Max(middle, solid.Reach(0.0, -1.0, 0.0));
                }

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

                var at = new PhysicsPlacement(piece.Kind, piece.Pose, piece.Span, piece.X, (float)middle, piece.Z, w, h, d);
                placed.Add(at);
                solids.Add(Solids(parts, turn, at.X, at.Y, at.Z));
            }

            return placed;
        }

        /// <summary>The least of a thing that has to stand over what carries it (cells; <see cref="Lifted"/>).</summary>
        public const float LeastBearing = 0.1f;

        /// <summary>
        /// The pieces of a layout that something catches at its side: a neighbour they overlap by less than
        /// <see cref="LeastBearing"/> holds them higher than all they really stand on would (a cup on the edge of the next one's
        /// handle, a pile of plates on a jar's shoulder), so they seem to hang. A stage has none: move them apart, or over it.
        /// </summary>
        public static List<int> Lifted(IReadOnlyList<PhysicsPlacement> placed)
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
                    drop = Math.Max(drop, solid.Reach(0.0, -1.0, 0.0));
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
        /// (upside down best), jars, crates, kegs, honey pots.
        /// </summary>
        public static IEnumerable<PhysicsPiece> Steps(PhysicsItemKind kind, float x, float z, int bottom, int rows, int layers, PhysicsPose pose = PhysicsPose.Upright, float size = 0f)
        {
            Stacks(kind, pose, layers);
            for (int layer = 0; layer < layers && layer < bottom; layer++)
            {
                foreach (PhysicsPiece piece in Block(kind, x, z, bottom - layer, rows, 1, pose, size))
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

        private static PhysicsPiece P(PhysicsItemKind kind, float x, float z = 0f, PhysicsPose pose = PhysicsPose.Upright, float span = 0f) =>
            new PhysicsPiece(kind, x, z, pose, span);

        /// <summary>A jar or a stone of a size (its width: <see cref="PhysicsVolumes.SmallJar"/>, <see cref="PhysicsVolumes.Pebble"/>).</summary>
        private static PhysicsPiece S(PhysicsItemKind kind, float size, float x, float z = 0f, PhysicsPose pose = PhysicsPose.Upright) =>
            new PhysicsPiece(kind, x, z, pose, size);

        /// <summary>The pieces of a stage in order (each drops onto those before it), from runs of pieces.</summary>
        private static PhysicsPiece[] Pieces(params IEnumerable<PhysicsPiece>[] parts)
        {
            var list = new List<PhysicsPiece>();
            foreach (IEnumerable<PhysicsPiece> part in parts)
            {
                list.AddRange(part);
            }

            return list.ToArray();
        }

        /// <summary>A row of <paramref name="count"/> things round <paramref name="x"/>, <paramref name="pitch"/> apart.</summary>
        private static IEnumerable<PhysicsPiece> Row(PhysicsItemKind kind, float x, float z, int count, float pitch, PhysicsPose pose = PhysicsPose.Upright, float size = 0f)
        {
            for (int i = 0; i < count; i++)
            {
                yield return P(kind, x + ((i - ((count - 1) / 2f)) * pitch), z, pose, size);
            }
        }

        /// <summary>
        /// Things side by side round <paramref name="x"/>, each touching the next (their widths as posed): a row packed tight.
        /// A piece's own z, when it has one, places it (a plate or a watering can a little forward); else <paramref name="z"/>.
        /// </summary>
        private static IEnumerable<PhysicsPiece> Touching(float x, float z, params PhysicsPiece[] pieces)
        {
            float total = 0f;
            foreach (PhysicsPiece piece in pieces)
            {
                total += PhysicsVolumes.Posed(piece.Kind, piece.Pose, piece.Span).Width;
            }

            float at = x - (total / 2f);
            foreach (PhysicsPiece piece in pieces)
            {
                float width = PhysicsVolumes.Posed(piece.Kind, piece.Pose, piece.Span).Width;
                yield return new PhysicsPiece(piece.Kind, at + (width / 2f), piece.Z != 0f ? piece.Z : z, piece.Pose, piece.Span);
                at += width;
            }
        }

        private const PhysicsItemKind Jar = PhysicsItemKind.Jar, Bottle = PhysicsItemKind.Bottle, Cup = PhysicsItemKind.Cup, Plate = PhysicsItemKind.Plate,
            Vase = PhysicsItemKind.Vase, Apple = PhysicsItemKind.Apple, Pot = PhysicsItemKind.Pot, Honey = PhysicsItemKind.HoneyPot, Crate = PhysicsItemKind.Crate,
            Plank = PhysicsItemKind.Plank, Birdhouse = PhysicsItemKind.Birdhouse, Keg = PhysicsItemKind.Keg, Can = PhysicsItemKind.Can,
            WateringCan = PhysicsItemKind.WateringCan, Ball = PhysicsItemKind.Ball, Yarn = PhysicsItemKind.Yarn, Boot = PhysicsItemKind.Boot,
            Slab = PhysicsItemKind.Slab, Post = PhysicsItemKind.Post, Boulder = PhysicsItemKind.Boulder, Stone = PhysicsItemKind.Stone,
            Brick = PhysicsItemKind.Brick;

        private const PhysicsPose Upright = PhysicsPose.Upright, LyingX = PhysicsPose.LyingX, LyingZ = PhysicsPose.LyingZ, Turned = PhysicsPose.Turned;

        /// <summary>The jars' and the stones' sizes (<see cref="PhysicsVolumes"/>).</summary>
        private const float Sm = PhysicsVolumes.SmallJar, L = PhysicsVolumes.LargeJar, Pebble = PhysicsVolumes.Pebble, Cobble = PhysicsVolumes.Cobble, Big = PhysicsVolumes.BigStone;

        /// <summary>The table's middle (x): every stage stands round it (<see cref="PhysicsView.Mid"/>).</summary>
        private const float Mid = PhysicsView.Mid;

        /// <summary>
        /// The structure's row (z): toward the table's back, its deepest pieces (a slab, a keg lying end on) ending at its back
        /// edge, so what a strike or a collapse tips back falls behind the table; and the front row before it.
        /// </summary>
        private const float Back = 0.54f, Front = -0.55f;

        /// <summary>
        /// The six stages (the owner's words of 2026-12-14 and the owner's video: big, dense structures right in the middle of the
        /// table, 4 to 4.4 cells tall and 5.8 wide, nearly as wide as the table; "round; jars of different sizes, stones, bricks";
        /// then "every object on the table, so I can try them all", the things stacking "more and more as the levels go on,
        /// tightly against each other, so they cannot be knocked off with 3 acorns, but don't overdo it: about 10 at most"): a
        /// long mossy slab on two jam jars at the table's back row with the stage's structure on it (a pyramid of round things
        /// lying end on between two stops, cups on brick shelves, a tin stand on crates, kegs, the boulder between kegs), and
        /// under it and in front of it a lower storey of things that each want an acorn of their own: small jars lying end on
        /// packed under the slab, and a front row that grows from one thing to five, the fifth stage's packed side by side.
        /// Under a slab stand only things that break (a slab that comes down on tin or rubber would pin it for good); what never
        /// breaks stands up on the slab, where a strike sends it over the back, or alone in the front row. Every one of the
        /// twenty-two kinds stands on some table, jars in three sizes and stones from a pebble to a big one, most tables showing
        /// seven to ten kinds. One shot on the slab or a jar still brings the big structure down (the show), but the lower storey
        /// stays: no bot clears a table in three acorns, the simple bot takes 4, 5, 6, 7, 8 and 9, a new player about 9 to 12
        /// (tools/slingshot-physics has the numbers). Everything stands still when placed.
        /// </summary>
        public static readonly IReadOnlyList<PhysicsStage> Stages = new[]
        {
            // 1. The jam gate: a mossy slab on two large jam jars over two small jars lying end on, on it a pyramid of six jars
            // lying end on (their gingham lids to the viewer) wedged between two big stones, a mossy post at each end like a
            // gatepost; two bottles in front. Pop a large jar and the slab comes down on the small ones while the pyramid rolls off
            // and shatters; knock a stone away and the pyramid rolls apart; the bottles and what lands on the table stay.
            new PhysicsStage(Pieces(
                new[] { S(Jar, L, Mid - 2.42f, Back), S(Jar, L, Mid + 2.42f, Back) },
                new[] { S(Jar, Sm, Mid - 0.9f, Back - 0.05f, LyingZ), S(Jar, Sm, Mid + 0.9f, Back - 0.05f, LyingZ) },
                new[] { P(Slab, Mid, Back, span: 5.8f) },
                Stops(Stone, Jar, Mid, Back, 3, 1, 0f, Big),
                Lying(Jar, Mid, Back, 3, 1, 3),
                new[] { P(Post, Mid - 2.6f, Back), P(Post, Mid + 2.6f, Back) },
                new[] { P(Bottle, Mid - 0.9f, -0.4f), P(Bottle, Mid + 0.9f, -0.4f) }), SlingshotGame.Stages[0]),

            // 2. The tea stall: a mossy slab on two large jars over two small jars lying end on, on it a stack of cups on brick
            // shelves (three cups, two bricks across them, two cups, a brick) crowned with a stone, a vase at each end; a flower
            // pot in front. The clay cracks first and breaks at its second knock; a brick knocked from under a cup drops it.
            new PhysicsStage(Pieces(
                new[] { S(Jar, L, Mid - 2.42f, Back), S(Jar, L, Mid + 2.42f, Back) },
                new[] { S(Jar, Sm, Mid - 0.9f, Back - 0.05f, LyingZ), S(Jar, Sm, Mid + 0.9f, Back - 0.05f, LyingZ) },
                new[] { P(Slab, Mid, Back, span: 5.8f) },
                Row(Cup, Mid, Back, 3, 0.9f), Row(Brick, Mid, Back, 2, 0.9f), Row(Cup, Mid, Back, 2, 0.9f), Row(Brick, Mid, Back, 1, 0.9f),
                new[] { S(Stone, Cobble, Mid, Back), P(Vase, Mid - 2.45f, Back), P(Vase, Mid + 2.45f, Back) },
                new[] { P(Pot, Mid, -0.5f) }), SlingshotGame.Stages[1]),

            // 3. The tin stand: two storeys, the mossy slab on two jars over four small jars lying end on side by side, with a
            // brick standing on end at each of its ends, and a plank on two crates over it; on the plank a pyramid of six tin cans
            // lying end on between two bottles; a tin can in front. Tin is knocked off, never broken.
            new PhysicsStage(Pieces(
                new[] { P(Jar, Mid - 2.4f, Back), P(Jar, Mid + 2.4f, Back) },
                Row(Jar, Mid, Back - 0.05f, 4, Sm, LyingZ, Sm),
                new[] { P(Slab, Mid, Back, span: 5.8f) },
                new[] { P(Crate, Mid - 1.85f, Back), P(Crate, Mid + 1.85f, Back), P(Plank, Mid, Back, span: 4.5f) },
                Stops(Bottle, Can, Mid, Back, 3, 1),
                Lying(Can, Mid, Back, 3, 1, 3),
                new[] { P(Brick, Mid - 2.62f, Back, LyingX), P(Brick, Mid + 2.62f, Back, LyingX) },
                new[] { P(Can, Mid, -0.5f) }), SlingshotGame.Stages[2]),

            // 4. The rollers' stall: a mossy slab on two large jars, on it five kegs lying end on wedged between two big stones, a
            // honey pot in their groove, a small jar at each end carrying a ball and a ball of yarn; in front a keg standing
            // between an apple and a ball. Pop a jar or knock a stone away and the kegs roll off the end.
            new PhysicsStage(Pieces(
                new[] { S(Jar, L, Mid - 2.42f, Back), S(Jar, L, Mid + 2.42f, Back), P(Slab, Mid, Back, span: 5.8f) },
                Stops(Stone, Keg, Mid, Back, 3, 1, 0f, Big),
                Lying(Keg, Mid, Back, 3, 1, 2),
                new[] { P(Honey, Mid, Back), S(Jar, Sm, Mid - 2.6f, Back), S(Jar, Sm, Mid + 2.6f, Back) },
                new[] { P(Ball, Mid - 2.6f, Back), P(Yarn, Mid + 2.6f, Back) },
                new[] { P(Keg, Mid, -0.5f), P(Apple, Mid - 1f, -0.6f), P(Ball, Mid + 1f, -0.6f) }), SlingshotGame.Stages[3]),

            // 5. The keystone: a mossy slab on two large jars over two small jars lying end on, on it the boulder between two kegs
            // lying end on, a birdhouse and a boot pointing at the viewer at its ends; in front a row packed side by side, a
            // watering can, two jars round a cup and a plate. Strike the slab and the boulder goes over the back with it; the
            // row in front takes an acorn a thing.
            new PhysicsStage(Pieces(
                new[] { S(Jar, L, Mid - 2.42f, Back), S(Jar, L, Mid + 2.42f, Back) },
                Row(Jar, Mid, Back - 0.05f, 2, Sm, LyingZ, Sm),
                new[] { P(Slab, Mid, Back, span: 5.8f) },
                new[] { P(Boulder, Mid, Back), P(Keg, Mid - 1.01f, Back, LyingZ), P(Keg, Mid + 1.01f, Back, LyingZ) },
                new[] { P(Birdhouse, Mid - 2.35f, Back), P(Boot, Mid + 2.35f, Back, Turned) },
                Touching(Mid, -0.5f, P(WateringCan, 0f, -0.55f), P(Jar, 0f), P(Cup, 0f), P(Jar, 0f), P(Plate, 0f, -0.55f))), SlingshotGame.Stages[4]),

            // 6. The castle, all of them together: a mossy slab on two large jars over two small jars lying end on, on it five
            // kegs lying end on between two big stones with a plank across the top two carrying two cups and a pebble, a vase
            // and a bottle at its ends; in front two large jars round a plate, a ball of yarn and an apple.
            new PhysicsStage(Pieces(
                new[] { S(Jar, L, Mid - 2.42f, Back), S(Jar, L, Mid + 2.42f, Back) },
                new[] { S(Jar, Sm, Mid - 0.9f, Back - 0.05f, LyingZ), S(Jar, Sm, Mid + 0.9f, Back - 0.05f, LyingZ) },
                new[] { P(Slab, Mid, Back, span: 5.8f) },
                Stops(Stone, Keg, Mid, Back, 3, 1, 0f, Big),
                Lying(Keg, Mid, Back, 3, 1, 2),
                new[] { P(Plank, Mid, Back, span: 2.4f) },
                Row(Cup, Mid - 0.23f, Back, 2, 0.8f),
                new[] { S(Stone, Pebble, Mid + 0.92f, Back), P(Vase, Mid - 2.6f, Back), P(Bottle, Mid + 2.6f, Back) },
                new[] { S(Jar, L, Mid - 1.3f, Front), P(Plate, Mid, Front), S(Jar, L, Mid + 1.3f, Front), P(Yarn, Mid - 2.4f, -0.6f), P(Apple, Mid + 2.4f, -0.6f) }), SlingshotGame.Stages[5]),
        };
    }
}
