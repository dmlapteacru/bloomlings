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
        /// <summary>
        /// The gap left under each placed piece: none, the pieces are set down touching, so a stage of five or six storeys does
        /// not sink a gap a storey as it settles before the first shot.
        /// </summary>
        public const float StackGap = 0f;

        /// <summary>The flat outline's bottle neck, house roof and boot sole, as shares of their height (the solids' own, <see cref="PhysicsVolumes"/>).</summary>
        public const float NeckShare = PhysicsVolumes.NeckShare, RoofShare = PhysicsVolumes.RoofShare, SoleShare = PhysicsVolumes.SoleShare;

        /// <summary>The flat outline's watering can body, as a share of its height (its spout rises to the top).</summary>
        public const float SpoutBodyShare = PhysicsVolumes.CanBodyHeightShare;

        private static readonly PhysicsItemSpec[] Specs =
        {
            // kind, code, material, flat outline (shape, fall, width, height, detail: the interim 2D drawing), density (a cubic
            // cell), friction, restitution, angular damping (a second). Mass = density x the volume of its solids (plan §4.6's
            // masses at the 3D sizes); round things damp their spin hard (no rolling resistance in the physics), the mossy stone
            // too, so a struck slab or boulder tilts and slides like heavy stone rather than cartwheeling; a keg a little less, so
            // one rolling off a fallen slab rolls on over the table's end instead of stopping on its edge.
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
            new PhysicsItemSpec(PhysicsItemKind.Keg, 'r', PhysicsMaterial.Wood, PhysicsShape.Circle, PhysicsFall.Roller, 0.8f, 0.8f, 0f, 1.6f, 0.6f, 0.05f, 1f),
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
        /// or a keg, a can, a jar or a bottle lying) on round ones settles into the groove between them, so a pyramid of them
        /// stands as it lies.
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
                case PhysicsItemKind.Jar:
                case PhysicsItemKind.Bottle:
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

        /// <summary>
        /// A pyramid of round things lying toward the viewer (end on, rolling left and right, as the candies of the owner's video):
        /// a row of <paramref name="bottom"/> touching round <paramref name="x"/>, and each row over it one fewer, nested in the
        /// grooves (<see cref="Place"/>), <paramref name="rows"/> rows in all, bottom first. It stands still only between two stops
        /// touching its bottom row's ends (<see cref="Stops"/>), or on stone for kegs: the rows touch with no gap, so the nested
        /// rows sink nothing as they settle.
        /// </summary>
        private static IEnumerable<PhysicsPiece> Pyramid(PhysicsItemKind kind, float x, float z, int bottom, int rows)
        {
            float pitch = PhysicsVolumes.Size(kind).Width;
            for (int row = 0; row < rows; row++)
            {
                int count = bottom - row;
                for (int i = 0; i < count; i++)
                {
                    yield return P(kind, x + ((i - ((count - 1) / 2f)) * pitch), z, PhysicsPose.LyingZ);
                }
            }
        }

        /// <summary>
        /// Two upright things touching both ends of a pyramid's bottom row of <paramref name="bottom"/> round
        /// <paramref name="kind"/> round <paramref name="x"/>: the stops that keep its bottom row from rolling apart.
        /// </summary>
        private static PhysicsPiece[] Stops(PhysicsItemKind stop, PhysicsItemKind kind, float x, float z, int bottom)
        {
            float reach = (bottom * PhysicsVolumes.Size(kind).Width / 2f) + (PhysicsVolumes.Size(stop).Width / 2f);
            return new[] { P(stop, x - reach, z), P(stop, x + reach, z) };
        }

        /// <summary>A row of <paramref name="count"/> things round <paramref name="x"/>, <paramref name="pitch"/> apart.</summary>
        private static IEnumerable<PhysicsPiece> Row(PhysicsItemKind kind, float x, float z, int count, float pitch, PhysicsPose pose = PhysicsPose.Upright)
        {
            for (int i = 0; i < count; i++)
            {
                yield return P(kind, x + ((i - ((count - 1) / 2f)) * pitch), z, pose);
            }
        }

        private const PhysicsItemKind Jar = PhysicsItemKind.Jar, Bottle = PhysicsItemKind.Bottle, Cup = PhysicsItemKind.Cup, Plate = PhysicsItemKind.Plate,
            Vase = PhysicsItemKind.Vase, Apple = PhysicsItemKind.Apple, Pot = PhysicsItemKind.Pot, Honey = PhysicsItemKind.HoneyPot, Crate = PhysicsItemKind.Crate,
            Plank = PhysicsItemKind.Plank, Birdhouse = PhysicsItemKind.Birdhouse, Keg = PhysicsItemKind.Keg, Can = PhysicsItemKind.Can,
            WateringCan = PhysicsItemKind.WateringCan, Ball = PhysicsItemKind.Ball, Yarn = PhysicsItemKind.Yarn, Boot = PhysicsItemKind.Boot,
            Slab = PhysicsItemKind.Slab, Post = PhysicsItemKind.Post, Boulder = PhysicsItemKind.Boulder;

        private const PhysicsPose LyingX = PhysicsPose.LyingX, Turned = PhysicsPose.Turned;

        /// <summary>The table's middle (x): every stage stands round it (<see cref="PhysicsView.Mid"/>).</summary>
        private const float Mid = PhysicsView.Mid;

        /// <summary>
        /// The structure's row (z): toward the table's back, its deepest pieces (a slab, a keg lying end on) ending at its back
        /// edge, so what a strike or a collapse tips back falls behind the table; and the front row before it.
        /// </summary>
        private const float Back = 0.54f, Front = -0.55f;

        /// <summary>
        /// The six stages (the owner's word of 2026-12-14 and the owner's video: big, dense structures right in the middle of the
        /// table, 3.7 to 4.3 cells tall and 5.6 to 5.9 wide, nearly as wide as the table): a long mossy slab on two jam jars at the
        /// table's back row, things lying inside the frame under it, and on it a pyramid of round things lying end on between two
        /// stops (jars showing their lids, cups, tin cans, kegs), with upright, lying and turned things round it; a second storey
        /// from the third stage on; one thing in the front row from the second. Every piece stands at an offset from the table's
        /// middle (<see cref="Mid"/>). One new class a stage (plan §4.6): glass and mossy stone, then porcelain and clay, the
        /// first tin can, crate and plank, everything that rolls, the boulder, birdhouse, watering can and boot, and all of them
        /// together. A strike on the slab shoves it back off the jars and everything on it goes over the table's back; a popped
        /// jar drops one end, the pyramid rolls off the slab and the glass breaks as it lands, the slab crushing what lies under
        /// it; what never breaks is left to knock off the back. Everything stands still when placed (tools/slingshot-physics has
        /// the bots' numbers: a new player clears a stage in about six to eight acorns, the first shot on the slab or a jar takes
        /// most of it).
        /// </summary>
        public static readonly IReadOnlyList<PhysicsStage> Stages = new[]
        {
            // 1. The jam gate (the owner's video): a mossy slab on two jam jars, two bottles lying inside the frame, a pyramid of
            // six jam jars lying end on (their gingham lids to the viewer) between two bottles on the slab and a jar at each of its
            // ends. Pop a jar and the slab comes down on the bottles while the pyramid rolls off and shatters; strike the slab and
            // it all goes over the back.
            new PhysicsStage(Pieces(
                new[] { P(Jar, Mid - 2.45f, Back), P(Jar, Mid + 2.45f, Back), P(Bottle, Mid - 0.8f, Back, LyingX), P(Bottle, Mid + 0.8f, Back, LyingX) },
                new[] { P(Slab, Mid, Back, span: 5.7f) },
                Stops(Bottle, Jar, Mid, Back, 3),
                Pyramid(Jar, Mid, Back, 3, 3),
                new[] { P(Jar, Mid - 2.4f, Back), P(Jar, Mid + 2.4f, Back) }), SlingshotGame.Stages[0]),

            // 2. The tea table: a long mossy slab on two jars, on it a pyramid of six cups crowned with a honey pot, a vase and a
            // flower pot at each side; a cup in front. The clay cracks first and breaks at its second knock.
            new PhysicsStage(Pieces(
                new[] { P(Jar, Mid - 2.45f, Back), P(Jar, Mid + 2.45f, Back), P(Slab, Mid, Back, span: 5.7f) },
                new[] { P(Pot, Mid - 2.3f, Back), P(Vase, Mid - 1.5f, Back) },
                Row(Cup, Mid, Back, 3, 0.72f), Row(Cup, Mid, Back, 2, 0.72f), Row(Cup, Mid, Back, 1, 0.72f),
                new[] { P(Honey, Mid, Back), P(Vase, Mid + 1.5f, Back), P(Pot, Mid + 2.3f, Back) },
                new[] { P(Cup, Mid - 0.8f, Front) }), SlingshotGame.Stages[1]),

            // 3. The tin stand: two storeys, the mossy slab on two jars and a plank on two crates over it; on the plank a pyramid
            // of six tin cans lying end on between two bottles; a vase in front. Tin is knocked off, never broken.
            new PhysicsStage(Pieces(
                new[] { P(Jar, Mid - 2.4f, Back), P(Jar, Mid + 2.4f, Back), P(Slab, Mid, Back, span: 5.6f) },
                new[] { P(Crate, Mid - 1.85f, Back), P(Crate, Mid + 1.85f, Back), P(Plank, Mid, Back, span: 4.7f) },
                Stops(Bottle, Can, Mid, Back, 3),
                Pyramid(Can, Mid, Back, 3, 3),
                new[] { P(Vase, Mid + 0.8f, Front) }), SlingshotGame.Stages[2]),

            // 4. The rollers' stall: a long mossy slab on two jars over two bottles lying, on it five kegs lying end on between two
            // jars, a ball of yarn in their groove and a ball on a jar; an apple in front. Pop a jar and the kegs roll off the end.
            new PhysicsStage(Pieces(
                new[] { P(Jar, Mid - 2.55f, Back), P(Jar, Mid + 2.55f, Back), P(Bottle, Mid - 0.75f, Back, LyingX), P(Bottle, Mid + 0.75f, Back, LyingX) },
                new[] { P(Slab, Mid, Back, span: 5.9f) },
                Stops(Jar, Keg, Mid, Back, 3),
                Pyramid(Keg, Mid, Back, 3, 2),
                new[] { P(Yarn, Mid, Back), P(Ball, Mid + 1.84f, Back), P(Apple, Mid - 0.8f, Front) }), SlingshotGame.Stages[3]),

            // 5. The keystone: two storeys of mossy slabs on jars, two bottles lying and a watering can inside them, the boulder
            // on top between a birdhouse and a boot pointing at the viewer; a vase in front. Pop a jar and the boulder comes down,
            // crushing what it lands on.
            new PhysicsStage(Pieces(
                new[] { P(Jar, Mid - 2.4f, Back), P(Jar, Mid + 2.4f, Back), P(Bottle, Mid - 0.95f, Back, LyingX), P(Bottle, Mid + 0.95f, Back, LyingX) },
                new[] { P(Slab, Mid, Back, span: 5.6f) },
                new[] { P(Jar, Mid - 1.9f, Back), P(Jar, Mid + 1.9f, Back), P(WateringCan, Mid, Back) },
                new[] { P(Slab, Mid, Back, span: 4.6f) },
                new[] { P(Birdhouse, Mid - 1.65f, Back), P(Boulder, Mid, Back), P(Boot, Mid + 1.65f, Back, Turned) },
                new[] { P(Vase, Mid + 0.8f, Front) }), SlingshotGame.Stages[4]),

            // 6. The castle, all of them together: the mossy slab on two jars, two mossy posts on it carrying a plank over a plate
            // with a cup and a vase, on the plank a birdhouse turned, a pyramid of three cups and a boot pointing at the viewer;
            // an apple in front.
            new PhysicsStage(Pieces(
                new[] { P(Jar, Mid - 2.4f, Back), P(Jar, Mid + 2.4f, Back), P(Slab, Mid, Back, span: 5.6f) },
                new[] { P(Post, Mid - 2.1f, Back), P(Post, Mid + 2.1f, Back), P(Plate, Mid, Back), P(Cup, Mid - 0.4f, Back), P(Vase, Mid + 0.4f, Back) },
                new[] { P(Plank, Mid, Back, span: 4.8f) },
                new[] { P(Birdhouse, Mid - 1.8f, Back, Turned) },
                Row(Cup, Mid, Back, 2, 0.72f), Row(Cup, Mid, Back, 1, 0.72f),
                new[] { P(Boot, Mid + 1.8f, Back, Turned), P(Apple, Mid - 0.8f, Front) }), SlingshotGame.Stages[5]),
        };
    }
}
