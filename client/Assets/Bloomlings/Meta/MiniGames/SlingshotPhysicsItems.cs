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
    }

    /// <summary>
    /// The four classes the player reads from an item's material (the owner's decision of 2026-12-14, plan §4.6): it pops at one
    /// hit (glass, porcelain, fruit), cracks first and breaks at the second (clay, wood), never breaks and must be shoved off the
    /// table (tin, rubber, wool), or is mossy stone (the scaffolding and the boulder: never breaks, heavy, shoved off too). A stage
    /// is clear when nothing at all is left on the table.
    /// </summary>
    public enum PhysicsClass
    {
        Pops,
        Cracks,
        Shoves,
        Moss,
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

    /// <summary>The twenty things the owner approved on 2026-12-14 (plan §4.6), grouped by class.</summary>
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
    }

    /// <summary>
    /// One kind of item: its short code, material, the numbers its body uses, and the flat outline the interim 2D drawing gives
    /// it. Its solids and its size in 3D come from <see cref="PhysicsVolumes"/> (<see cref="Size"/>).
    /// </summary>
    public sealed class PhysicsItemSpec
    {
        public PhysicsItemSpec(PhysicsItemKind kind, char code, PhysicsMaterial material, PhysicsShape shape, PhysicsFall fall,
            float width, float height, float detail, float density, float friction, float restitution, float angularDamping)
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
            AngularDamping = angularDamping;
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

        /// <summary>Its mass a cubic cell: the body's mass is this times the volume of its solids.</summary>
        public float Density { get; }

        public float Friction { get; }

        public float Restitution { get; }

        /// <summary>
        /// How fast its spin dies away, a second (the physics has no rolling resistance): a round item's roll halves in about
        /// 0.7 / this seconds, so it rolls off an edge or stops within a cell or two, never for ever.
        /// </summary>
        public float AngularDamping { get; }

        /// <summary>Its upright box in 3D, cells (width, height, depth; a plank's and a slab's width is their span).</summary>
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

        /// <summary>Whether a stage gives it its width (a plank, a slab).</summary>
        public bool Spans => Kind == PhysicsItemKind.Plank || Kind == PhysicsItemKind.Slab;
    }

    /// <summary>
    /// One piece of a stage: its kind, where its middle stands on the table (x along it, z away from the viewer), its pose and,
    /// for a plank or a slab, its span (along its own width, so a turned slab spans along z). It drops onto what is under it.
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

        /// <summary>The reward (the precomputed version's stage of the same number: its reward, amount and booster).</summary>
        public SlingshotStage Reward { get; }
    }

    /// <summary>
    /// The physics slingshot's items and stages (the owner's decisions of 2026-12-13 and 2026-12-14, plan §4.5–4.6: twenty
    /// objects in four classes read from their material, no hit counters, the goal an empty table; big structures in the middle
    /// of the table since the owner's word of 2026-12-14), engine-free: the game builds its bodies from them, the page draws them.
    /// </summary>
    public static class PhysicsItems
    {
        /// <summary>The gap left under each placed piece (the stage settles onto itself before the first shot).</summary>
        public const float StackGap = 0.004f;

        /// <summary>The flat outline's bottle neck, house roof and boot sole, as shares of their height (the solids' own, <see cref="PhysicsVolumes"/>).</summary>
        public const float NeckShare = PhysicsVolumes.NeckShare, RoofShare = PhysicsVolumes.RoofShare, SoleShare = PhysicsVolumes.SoleShare;

        /// <summary>The flat outline's watering can body, as a share of its height (its spout rises to the top).</summary>
        public const float SpoutBodyShare = PhysicsVolumes.CanBodyHeightShare;

        private static readonly PhysicsItemSpec[] Specs =
        {
            // kind, code, material, flat outline (shape, fall, width, height, detail: the interim 2D drawing), density (a cubic
            // cell), friction, restitution, angular damping (a second). Mass = density x the volume of its solids (plan §4.6's
            // masses at the 3D sizes); round things damp their spin hard (no rolling resistance in the physics), the mossy stone
            // too, so a struck slab or boulder tilts and slides like heavy stone rather than cartwheeling.
            new PhysicsItemSpec(PhysicsItemKind.Jar, 'g', PhysicsMaterial.Glass, PhysicsShape.Chamfer, PhysicsFall.Stable, 0.64f, 0.78f, 0.08f, 1.2f, 0.45f, 0.05f, 0.45f),
            new PhysicsItemSpec(PhysicsItemKind.Bottle, 'b', PhysicsMaterial.Glass, PhysicsShape.Bottle, PhysicsFall.Tippy, 0.38f, 1.14f, 0.17f, 1.5f, 0.35f, 0.05f, 0.45f),
            new PhysicsItemSpec(PhysicsItemKind.Cup, 'u', PhysicsMaterial.Porcelain, PhysicsShape.Trapezoid, PhysicsFall.Stable, 0.56f, 0.44f, 0.36f, 1.7f, 0.4f, 0.05f, 0.45f),
            new PhysicsItemSpec(PhysicsItemKind.Plate, 'p', PhysicsMaterial.Porcelain, PhysicsShape.Box, PhysicsFall.Slider, 0.96f, 0.14f, 0f, 1.8f, 0.25f, 0.05f, 0.45f),
            new PhysicsItemSpec(PhysicsItemKind.Vase, 'v', PhysicsMaterial.Porcelain, PhysicsShape.Trapezoid, PhysicsFall.Tippy, 0.46f, 0.86f, 0.26f, 1.1f, 0.4f, 0.05f, 0.45f),
            new PhysicsItemSpec(PhysicsItemKind.Apple, 'a', PhysicsMaterial.Fruit, PhysicsShape.Circle, PhysicsFall.Roller, 0.46f, 0.46f, 0f, 2f, 0.5f, 0.2f, 2.5f),
            new PhysicsItemSpec(PhysicsItemKind.Pot, 'c', PhysicsMaterial.Clay, PhysicsShape.Trapezoid, PhysicsFall.Stable, 0.74f, 0.72f, 0.46f, 1.6f, 0.7f, 0.02f, 0.45f),
            new PhysicsItemSpec(PhysicsItemKind.HoneyPot, 'h', PhysicsMaterial.Clay, PhysicsShape.Circle, PhysicsFall.Roller, 0.72f, 0.72f, 0f, 1.7f, 0.6f, 0.03f, 2.5f),
            new PhysicsItemSpec(PhysicsItemKind.Crate, 'w', PhysicsMaterial.Wood, PhysicsShape.Box, PhysicsFall.Stable, 0.84f, 0.76f, 0f, 1.2f, 0.75f, 0.05f, 0.45f),
            new PhysicsItemSpec(PhysicsItemKind.Plank, '=', PhysicsMaterial.Wood, PhysicsShape.Box, PhysicsFall.Beam, 1f, 0.18f, 0f, 1f, 0.6f, 0.05f, 0.45f),
            new PhysicsItemSpec(PhysicsItemKind.Birdhouse, 'n', PhysicsMaterial.Wood, PhysicsShape.House, PhysicsFall.Tippy, 0.82f, 0.9f, 0.64f, 1f, 0.65f, 0.05f, 0.45f),
            new PhysicsItemSpec(PhysicsItemKind.Keg, 'r', PhysicsMaterial.Wood, PhysicsShape.Circle, PhysicsFall.Roller, 0.8f, 0.8f, 0f, 1.6f, 0.6f, 0.05f, 2.5f),
            new PhysicsItemSpec(PhysicsItemKind.Can, 't', PhysicsMaterial.Tin, PhysicsShape.Chamfer, PhysicsFall.Bouncer, 0.44f, 0.58f, 0.05f, 1.4f, 0.35f, 0.3f, 1.5f),
            new PhysicsItemSpec(PhysicsItemKind.WateringCan, 'l', PhysicsMaterial.Tin, PhysicsShape.Spout, PhysicsFall.Tippy, 0.96f, 0.7f, 0.58f, 1.2f, 0.4f, 0.15f, 0.4f),
            new PhysicsItemSpec(PhysicsItemKind.Ball, 'm', PhysicsMaterial.Rubber, PhysicsShape.Circle, PhysicsFall.Bouncer, 0.48f, 0.48f, 0f, 1.4f, 0.8f, 0.45f, 1.5f),
            new PhysicsItemSpec(PhysicsItemKind.Yarn, 'y', PhysicsMaterial.Wool, PhysicsShape.Circle, PhysicsFall.Roller, 0.52f, 0.52f, 0f, 1f, 1f, 0f, 3f),
            new PhysicsItemSpec(PhysicsItemKind.Boot, 's', PhysicsMaterial.Rubber, PhysicsShape.Boot, PhysicsFall.Tippy, 0.66f, 0.84f, 0.38f, 1.2f, 1f, 0.25f, 0.4f),
            new PhysicsItemSpec(PhysicsItemKind.Slab, '#', PhysicsMaterial.Moss, PhysicsShape.Chamfer, PhysicsFall.Beam, 1f, 0.42f, 0.06f, 3f, 0.9f, 0f, 3f),
            new PhysicsItemSpec(PhysicsItemKind.Post, '|', PhysicsMaterial.Moss, PhysicsShape.Chamfer, PhysicsFall.Tippy, 0.42f, 1.26f, 0.06f, 3f, 0.9f, 0f, 3f),
            new PhysicsItemSpec(PhysicsItemKind.Boulder, 'o', PhysicsMaterial.Moss, PhysicsShape.Chamfer, PhysicsFall.Crusher, 0.86f, 0.6f, 0.12f, 3.2f, 0.9f, 0f, 3f),
        };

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
            PhysicsMaterial.Moss => PhysicsClass.Moss,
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
        /// gravity 6 a fall of h cells lands at about √(12h)): glass and porcelain at a fall of a third of a cell or a topple,
        /// fruit a little more, clay at a fall off a shelf (about a cell), wood only at a heavy landing; never what does not break.
        /// </summary>
        public static float ThresholdOf(PhysicsMaterial material) => material switch
        {
            PhysicsMaterial.Glass => 2f,
            PhysicsMaterial.Porcelain => 2f,
            PhysicsMaterial.Fruit => 2.4f,
            PhysicsMaterial.Clay => 3.4f,
            PhysicsMaterial.Wood => 5.5f,
            _ => float.PositiveInfinity,
        };

        /// <summary>
        /// Where a stage puts its pieces, in order: each drops onto the highest earlier piece under its posed footprint
        /// (<see cref="PhysicsVolumes.Posed"/>), or the table (y = 0), with <see cref="StackGap"/> under it. A round piece (a ball,
        /// or a keg or a can lying) on round ones settles into the groove between them, so a pyramid of them stands as it lies.
        /// </summary>
        public static List<PhysicsPlacement> Place(IReadOnlyList<PhysicsPiece> pieces)
        {
            var placed = new List<PhysicsPlacement>();
            foreach (PhysicsPiece piece in pieces)
            {
                if (piece.Span < 0f || (piece.Span > 0f && !Of(piece.Kind).Spans))
                {
                    throw new ArgumentException("only a plank or a slab takes a span: " + piece.Kind);
                }

                (float w, float h, float d) = PhysicsVolumes.Posed(piece.Kind, piece.Pose, piece.Span);
                (Round shape, float radius) = RoundOf(piece.Kind, piece.Pose);
                float middle = h / 2f;
                foreach (PhysicsPlacement under in placed)
                {
                    if (Math.Abs(piece.X - under.X) >= ((w + under.Width) / 2f) - 0.02f || Math.Abs(piece.Z - under.Z) >= ((d + under.Depth) / 2f) - 0.02f)
                    {
                        continue;
                    }

                    float on = under.Top + (h / 2f);
                    (Round below, float r) = RoundOf(under.Kind, under.Pose);
                    float apart = Apart(shape, below, piece.X - under.X, piece.Z - under.Z);
                    if (apart >= 0f)
                    {
                        // Round on round: their middles one radius and the other apart.
                        float reach = radius + r;
                        if (apart >= reach)
                        {
                            continue;
                        }

                        on = under.Y + (float)Math.Sqrt((reach * reach) - (apart * apart));
                    }

                    middle = Math.Max(middle, on + StackGap);
                }

                if (middle == h / 2f)
                {
                    middle += StackGap;
                }

                placed.Add(new PhysicsPlacement(piece.Kind, piece.Pose, piece.Span, piece.X, middle, piece.Z, w, h, d));
            }

            return placed;
        }

        /// <summary>A round piece's shape on the table: a ball, a rod lying along x or along z, or none (flat on top).</summary>
        private enum Round
        {
            None,
            Ball,
            RodX,
            RodZ,
        }

        private static (Round Shape, float Radius) RoundOf(PhysicsItemKind kind, PhysicsPose pose)
        {
            (float w, _, _) = PhysicsVolumes.Size(kind);
            switch (kind)
            {
                case PhysicsItemKind.Apple:
                case PhysicsItemKind.HoneyPot:
                case PhysicsItemKind.Ball:
                case PhysicsItemKind.Yarn:
                    return (Round.Ball, w / 2f);
                case PhysicsItemKind.Keg:
                case PhysicsItemKind.Can:
                    return pose == PhysicsPose.LyingX ? (Round.RodX, w / 2f) : pose == PhysicsPose.LyingZ ? (Round.RodZ, w / 2f) : (Round.None, 0f);
                default:
                    return (Round.None, 0f);
            }
        }

        /// <summary>How far apart two round pieces' middles are across the line they touch on (−1: not both round, or rods crossing).</summary>
        private static float Apart(Round upper, Round lower, float dx, float dz)
        {
            if (upper == Round.None || lower == Round.None)
            {
                return -1f;
            }

            if (upper == Round.Ball && lower == Round.Ball)
            {
                return (float)Math.Sqrt((dx * dx) + (dz * dz));
            }

            if ((upper == Round.RodX && lower == Round.RodZ) || (upper == Round.RodZ && lower == Round.RodX))
            {
                return -1f;
            }

            // A rod along x touches along x, so they are apart across z (a ball on it too); along z, across x.
            return upper == Round.RodX || lower == Round.RodX ? Math.Abs(dz) : Math.Abs(dx);
        }

        private static PhysicsPiece P(PhysicsItemKind kind, float x, float z = 0f, PhysicsPose pose = PhysicsPose.Upright, float span = 0f) =>
            new PhysicsPiece(kind, x, z, pose, span);

        private const PhysicsItemKind Jar = PhysicsItemKind.Jar, Bottle = PhysicsItemKind.Bottle, Cup = PhysicsItemKind.Cup, Plate = PhysicsItemKind.Plate,
            Vase = PhysicsItemKind.Vase, Apple = PhysicsItemKind.Apple, Pot = PhysicsItemKind.Pot, Honey = PhysicsItemKind.HoneyPot, Crate = PhysicsItemKind.Crate,
            Plank = PhysicsItemKind.Plank, Birdhouse = PhysicsItemKind.Birdhouse, Keg = PhysicsItemKind.Keg, Can = PhysicsItemKind.Can,
            WateringCan = PhysicsItemKind.WateringCan, Ball = PhysicsItemKind.Ball, Yarn = PhysicsItemKind.Yarn, Boot = PhysicsItemKind.Boot,
            Slab = PhysicsItemKind.Slab, Post = PhysicsItemKind.Post, Boulder = PhysicsItemKind.Boulder;

        private const PhysicsPose LyingX = PhysicsPose.LyingX, LyingZ = PhysicsPose.LyingZ, Turned = PhysicsPose.Turned;

        /// <summary>
        /// The six stages (the owner's word of 2026-12-14: big structures in the middle of the table, as in the owner's video):
        /// one structure across the table's middle, about 4.6 cells wide and up to 4.5 tall, its long mossy slabs (or a plank)
        /// carried by breakable things (jars, kegs lying, tin cans), so a pop brings the stone down on what is under it; things on
        /// top lying, upright and turned (a row of cans lying with an apple in its groove, a boot pointing at the viewer); a front
        /// row. At most three pieces of mossy stone a stage: what never breaks has to be knocked off, and each stone left lying
        /// costs a shot. One new class a stage (plan §4.6): glass and mossy stone, then porcelain and clay, the first tin can,
        /// crate and plank, everything that rolls, the boulder, birdhouse, watering can and boot, and all of them together.
        /// Struck things tip back off the table, topple forward off its front or slide off its ends. Everything stands still when
        /// placed (tools/slingshot-physics has the bots' numbers).
        /// </summary>
        public static readonly IReadOnlyList<PhysicsStage> Stages = new[]
        {
            // 1. The jam tower: a long mossy slab on two jam jars, two more jars on it under a second slab, a mossy post, a
            // bottle and a jar on top. Pop a jar at its foot and the tower comes down, the stone breaking the glass it lands on.
            new PhysicsStage(new[]
            {
                P(Jar, 2.1f, 0.45f), P(Jar, 5.9f, 0.45f),
                P(Slab, 4f, 0.45f, span: 4.6f),
                P(Jar, 2.4f, 0.45f), P(Jar, 5.6f, 0.45f),
                P(Slab, 4f, 0.45f, span: 4.2f),
                P(Post, 2.3f, 0.45f), P(Bottle, 4f, 0.45f), P(Jar, 5.6f, 0.45f),
            }, SlingshotGame.Stages[0]),

            // 2. The china shelf: a long mossy slab on two jars with a flower pot between them, a mossy post, a plate with a cup,
            // a honey pot and a vase on it; a cup in front. The clay cracks first; the falling slab breaks it.
            new PhysicsStage(new[]
            {
                P(Jar, 2.1f, 0.45f), P(Pot, 4f, 0.45f), P(Jar, 5.9f, 0.45f),
                P(Slab, 4f, 0.45f, span: 4.6f),
                P(Post, 2f, 0.45f), P(Plate, 3.2f, 0.45f), P(Honey, 4.6f, 0.45f), P(Vase, 5.8f, 0.45f),
                P(Cup, 3.2f, 0.45f),
                P(Cup, 4f, -0.6f),
            }, SlingshotGame.Stages[1]),

            // 3. The tin stand: a long plank on two tin cans, a crate with a bottle on it and a jar with a cup on it on the plank;
            // a vase in front. Knock a can out (tin is knocked off, never broken) and the plank drops, the glass breaking as it
            // lands; the crate cracks first and breaks at its second hit.
            new PhysicsStage(new[]
            {
                P(Can, 2.1f, 0.45f), P(Can, 5.9f, 0.45f),
                P(Plank, 4f, 0.45f, span: 4.6f),
                P(Crate, 3f, 0.45f), P(Jar, 5f, 0.45f),
                P(Bottle, 3f, 0.45f), P(Cup, 5f, 0.45f),
                P(Vase, 4f, -0.6f),
            }, SlingshotGame.Stages[2]),

            // 4. The rollers' stall: a long mossy slab on two kegs lying with a honey pot between them, on it a row of tin cans
            // lying between two jars with an apple in its groove; a ball in front. Knock a keg out and everything rolls off.
            new PhysicsStage(new[]
            {
                P(Keg, 2.3f, 0.45f, LyingZ), P(Honey, 4f, 0.45f), P(Keg, 5.7f, 0.45f, LyingZ),
                P(Slab, 4f, 0.45f, span: 4.6f),
                P(Jar, 2.76f, 0.45f), P(Can, 3.44f, 0.45f, LyingZ), P(Can, 4f, 0.45f, LyingZ), P(Can, 4.56f, 0.45f, LyingZ), P(Jar, 5.24f, 0.45f),
                P(Apple, 3.72f, 0.45f),
                P(Ball, 4f, -0.6f),
            }, SlingshotGame.Stages[3]),

            // 5. The keystone: a long mossy slab on two jars over a watering can turned to the viewer, a birdhouse, the boulder
            // and a boot pointing at the viewer on it; a cup and a vase in front. Pop a jar and the boulder rolls down, crushing
            // what it falls on.
            new PhysicsStage(new[]
            {
                P(Jar, 2.1f, 0.45f), P(WateringCan, 4f, 0.45f, Turned), P(Jar, 5.9f, 0.45f),
                P(Slab, 4f, 0.45f, span: 4.6f),
                P(Birdhouse, 2.5f, 0.45f), P(Boulder, 4f, 0.45f), P(Boot, 5.5f, 0.45f, Turned),
                P(Cup, 3.3f, -0.6f), P(Vase, 4.7f, -0.6f),
            }, SlingshotGame.Stages[4]),

            // 6. The castle: two storeys of long mossy slabs, a keg lying and a jar under each, a birdhouse turned, a plate with a
            // cup and a boot pointing at the viewer on top; a ball of yarn in front.
            new PhysicsStage(new[]
            {
                P(Keg, 2.2f, 0.45f, LyingZ), P(Jar, 5.9f, 0.45f),
                P(Slab, 4f, 0.45f, span: 4.6f),
                P(Jar, 2.4f, 0.45f), P(Keg, 5.7f, 0.45f, LyingZ),
                P(Slab, 4f, 0.45f, span: 4.2f),
                P(Birdhouse, 2.4f, 0.45f, Turned), P(Plate, 4f, 0.45f), P(Boot, 5.6f, 0.45f, Turned),
                P(Cup, 4f, 0.45f),
                P(Yarn, 4f, -0.6f),
            }, SlingshotGame.Stages[5]),
        };
    }
}
