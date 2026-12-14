using System;
using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>
    /// The simple solids an item is built of, in its own frame (origin at the middle of its box, x to the right, y up, z away from
    /// the viewer): the physics uses them as its colliders and the page draws the same solids, so what is seen is what collides.
    /// </summary>
    public enum PhysicsPartShape
    {
        /// <summary>A box of the part's width, height and depth.</summary>
        Box,

        /// <summary>A round cylinder along the part's y axis: the width is its diameter (the depth equals it), the height its length.</summary>
        Cylinder,

        /// <summary>A cylinder narrowing to its foot: its top's diameter is the width, its foot's <see cref="PhysicsPart.Foot"/> of it.</summary>
        Frustum,

        /// <summary>A ball: the width is its diameter.</summary>
        Sphere,

        /// <summary>A squashed ball (the boulder, a stone): its width, height and depth are its three diameters.</summary>
        Ellipsoid,

        /// <summary>A gable roof: a triangle of the part's width at its foot rising to the part's height, run back the part's depth.</summary>
        Roof,
    }

    /// <summary>
    /// One solid of an item, in the item's frame: its shape, its middle, its size, its foot (a frustum's foot diameter as a share
    /// of its top's; 1 for the rest) and its tilt (radians about the item's z axis, counter-clockwise as the viewer sees it: a
    /// watering can's spout).
    /// </summary>
    public readonly struct PhysicsPart
    {
        public PhysicsPart(PhysicsPartShape shape, float x, float y, float z, float width, float height, float depth, float foot = 1f, float tilt = 0f)
        {
            Shape = shape;
            X = x;
            Y = y;
            Z = z;
            Width = width;
            Height = height;
            Depth = depth;
            Foot = foot;
            Tilt = tilt;
        }

        public PhysicsPartShape Shape { get; }

        public float X { get; }

        public float Y { get; }

        public float Z { get; }

        public float Width { get; }

        public float Height { get; }

        public float Depth { get; }

        public float Foot { get; }

        public float Tilt { get; }
    }

    /// <summary>
    /// How a stage sets an item down: upright as drawn; lying with its height along the table (x: a keg or a can lying so it rolls
    /// to or from the viewer, a post lying as a beam); lying with its height pointing at the viewer (z: its top toward the viewer,
    /// so a jar shows its lid, a keg or a can its lid and a bottle its neck, rolling left and right as the candies in the owner's
    /// video); or turned a quarter round its upright axis (a plank or a slab running back from the viewer, a boot pointing at the
    /// viewer).
    /// </summary>
    public enum PhysicsPose
    {
        Upright,
        LyingX,
        LyingZ,
        Turned,
    }

    /// <summary>A rotation (a unit quaternion), engine-free: the physics reports each item's turn as one and the page draws by it.</summary>
    public readonly struct PhysicsRotation
    {
        public PhysicsRotation(float x, float y, float z, float w)
        {
            X = x;
            Y = y;
            Z = z;
            W = w;
        }

        public static PhysicsRotation Identity => new PhysicsRotation(0f, 0f, 0f, 1f);

        public float X { get; }

        public float Y { get; }

        public float Z { get; }

        public float W { get; }

        /// <summary>A turn of <paramref name="radians"/> about the axis (ax, ay, az), counter-clockwise looking down the axis toward its origin.</summary>
        public static PhysicsRotation About(float ax, float ay, float az, float radians)
        {
            float length = (float)Math.Sqrt((ax * ax) + (ay * ay) + (az * az));
            if (length < 1e-6f)
            {
                return Identity;
            }

            float s = (float)Math.Sin(radians / 2f) / length;
            return new PhysicsRotation(ax * s, ay * s, az * s, (float)Math.Cos(radians / 2f));
        }

        /// <summary>This rotation after <paramref name="first"/>: rotating by the result is rotating by <paramref name="first"/>, then by this.</summary>
        public PhysicsRotation After(PhysicsRotation first) => new PhysicsRotation(
            (W * first.X) + (X * first.W) + (Y * first.Z) - (Z * first.Y),
            (W * first.Y) - (X * first.Z) + (Y * first.W) + (Z * first.X),
            (W * first.Z) + (X * first.Y) - (Y * first.X) + (Z * first.W),
            (W * first.W) - (X * first.X) - (Y * first.Y) - (Z * first.Z));

        /// <summary>The vector (x, y, z) turned by this rotation.</summary>
        public (float X, float Y, float Z) Rotate(float x, float y, float z)
        {
            // v + 2w(q × v) + 2q × (q × v)
            float cx = (Y * z) - (Z * y), cy = (Z * x) - (X * z), cz = (X * y) - (Y * x);
            float ccx = (Y * cz) - (Z * cy), ccy = (Z * cx) - (X * cz), ccz = (X * cy) - (Y * cx);
            return (x + (2f * ((W * cx) + ccx)), y + (2f * ((W * cy) + ccy)), z + (2f * ((W * cz) + ccz)));
        }

        /// <summary>The turn a stage's pose gives an item.</summary>
        public static PhysicsRotation Of(PhysicsPose pose) => pose switch
        {
            // Its height (y) along the table (x): a quarter turn about the viewer's line.
            PhysicsPose.LyingX => About(0f, 0f, 1f, -(float)Math.PI / 2f),

            // Its height (y) toward the viewer (−z): its top (a jar's lid, a keg's lid, a bottle's neck) faces the viewer, its
            // foot the back; its front (−z, where a label sits) turns down onto what it lies on.
            PhysicsPose.LyingZ => About(1f, 0f, 0f, -(float)Math.PI / 2f),
            PhysicsPose.Turned => About(0f, 1f, 0f, (float)Math.PI / 2f),
            _ => Identity,
        };
    }

    /// <summary>
    /// The scene's one fixed viewpoint (the owner's choice of 2026-12-14, "volumetric shapes": constitution VII as amended for the
    /// mini-games): world units are cells, x along the table to the right, y up, z away from the viewer; the table's top is y = 0
    /// over x from 0 to <see cref="TableWidth"/> and z from −<see cref="TableDepth"/>/2 (its front edge) to +<see cref="TableDepth"/>/2.
    /// The viewer looks along +z from a little above (<see cref="Pitch"/>), with no perspective: a world point maps to the view plane
    /// at (U, V) = (x, y·cos p + z·sin p), U to the right and V up, and lies <c>Depth</c> = z·cos p − y·sin p into the scene (larger is
    /// farther). A tap on the page is a point of the view plane; the acorn flies along the view's line through it.
    /// </summary>
    public static class PhysicsView
    {
        /// <summary>How far the viewer looks down, radians (16°): the table's top shows as a band, the back row stands over the front one.</summary>
        public const float Pitch = 0.28f;

        /// <summary>
        /// The table: its length along x, its depth along z, the thickness of its top. Its length is a little more than the widest
        /// stage's (about six cells) with a breath at each end, so the page, which fits the whole table to its width, draws every
        /// thing as big as it can (the owner's word of 2026-12-14: "elements must be bigger").
        /// </summary>
        public const float TableWidth = 6.6f, TableDepth = 2.2f, TableThickness = 0.3f;

        /// <summary>The table's middle along x: every stage stands round it, and the slingshot under it.</summary>
        public const float Mid = TableWidth / 2f;

        /// <summary>The ground under the table (y), where what falls off lands and is gone.</summary>
        public const float FloorY = -2.6f;

        private static readonly float Cos = (float)Math.Cos(Pitch), Sin = (float)Math.Sin(Pitch);

        /// <summary>The front edge (z) and the back edge of the table's top.</summary>
        public static float Front => -TableDepth / 2f;

        public static float Back => TableDepth / 2f;

        /// <summary>Where a world point shows on the view plane, and how far into the scene it lies.</summary>
        public static (float U, float V, float Depth) Project(float x, float y, float z) => (x, (y * Cos) + (z * Sin), (z * Cos) - (y * Sin));

        /// <summary>The world point at the view-plane point (u, v), <paramref name="depth"/> into the scene.</summary>
        public static (float X, float Y, float Z) Unproject(float u, float v, float depth) => (u, (v * Cos) - (depth * Sin), (v * Sin) + (depth * Cos));

        /// <summary>The direction the viewer looks in (into the scene and a little down), a unit vector.</summary>
        public static (float X, float Y, float Z) Direction => (0f, -Sin, Cos);
    }

    /// <summary>
    /// The items' solids and sizes (cells): each kind's box (width × height × depth, upright) and the parts it is built of. The
    /// physics makes its colliders from <see cref="Parts"/>, the page draws the same parts, so the two always agree. A stage
    /// gives four kinds their width (a piece's span, <see cref="TakesSpan"/>): a plank's and a slab's length
    /// (<see cref="Spans"/>), and the size of a jar and a stone, whose height and depth grow with it (<see cref="Scales"/>; the
    /// owner's word of 2026-12-14: "jars of different sizes, stones"); every other kind has its own.
    /// </summary>
    public static class PhysicsVolumes
    {
        /// <summary>A bottle's neck, a birdhouse's roof and a boot's sole, as shares of their height; a jar's lid.</summary>
        public const float NeckShare = 0.38f, RoofShare = 0.38f, SoleShare = 0.31f, LidShare = 0.14f;

        /// <summary>
        /// A brick's height, a course (the stages lay bricks as shelves, courses and bricks on end). A small, a medium and a
        /// large jar stand about as tall as two, three and four courses (<see cref="SmallJar"/>), so a shelf or a slab lies
        /// level on jars and bricks together.
        /// </summary>
        public const float Course = 0.32f;

        /// <summary>
        /// The jar's three sizes, its width (cells; its height is 1.2 times it, its lid and its label follow): a small one as
        /// tall as two courses of bricks, the medium one (the jar's own) as three, a large one as four. Glass pops at one hit
        /// whatever its size; its mass grows with its volume.
        /// </summary>
        public const float SmallJar = 0.54f, MediumJar = 0.8f, LargeJar = 1.06f;

        /// <summary>
        /// The stones' sizes, their width (cells; height and depth follow, a river stone's flattened round): a pebble, a cobble
        /// (the stone's own) and a big stone; the mossy boulder is the biggest stone of all. Stone never breaks: it is knocked off.
        /// </summary>
        public const float Pebble = 0.46f, Cobble = 0.64f, BigStone = 0.86f;

        /// <summary>A watering can's body (diameter as a share of its width, height as a share of its height).</summary>
        public const float CanBodyWidthShare = 0.6f, CanBodyHeightShare = 0.74f;

        /// <summary>A boot's shaft, as a share of its width (at the back, the left as drawn upright); its round toe cap's diameter, as a share of its depth.</summary>
        public const float ShaftShare = 0.58f, ToeShare = 1f;

        /// <summary>The foot of a cup, a vase and a flower pot, as a share of their top's diameter.</summary>
        public const float CupFoot = 0.64f, VaseFoot = 0.56f, PotFoot = 0.62f;

        // kind: width, height, depth (cells, upright; a plank's and a slab's width is their span).
        private static readonly (float Width, float Height, float Depth)[] Sizes =
        {
            (0.8f, 0.96f, 0.8f), // Jar
            (0.48f, 1.4f, 0.48f), // Bottle
            (0.7f, 0.56f, 0.7f), // Cup
            (1.1f, 0.16f, 1.1f), // Plate, lying flat
            (0.58f, 1.08f, 0.58f), // Vase
            (0.58f, 0.58f, 0.58f), // Apple
            (0.92f, 0.9f, 0.92f), // Pot
            (0.88f, 0.88f, 0.88f), // HoneyPot
            (1.04f, 0.94f, 1f), // Crate
            (1f, 0.22f, 0.7f), // Plank
            (1f, 1.12f, 0.9f), // Birdhouse
            (0.96f, 1.1f, 0.96f), // Keg
            (0.56f, 0.72f, 0.56f), // Can
            (1.2f, 0.88f, 0.62f), // WateringCan
            (0.62f, 0.62f, 0.62f), // Ball
            (0.66f, 0.66f, 0.66f), // Yarn
            (0.84f, 1.04f, 0.42f), // Boot
            (1f, 0.52f, 0.86f), // Slab
            (0.52f, 1.48f, 0.6f), // Post: as tall as a jar (or a keg lying) on a slab, so a slab can rest on posts and jars together
            (1.06f, 0.76f, 0.96f), // Boulder
            (Cobble, Cobble * 0.72f, Cobble * 0.88f), // Stone: a flattened round river stone (its size from the stage)
            (0.9f, Course, 0.45f), // Brick: twice as long as deep, a course tall
        };

        /// <summary>Whether a stage gives the kind its length along its width (a plank, a slab).</summary>
        public static bool Spans(PhysicsItemKind kind) => kind == PhysicsItemKind.Plank || kind == PhysicsItemKind.Slab;

        /// <summary>Whether a stage gives the kind a size, its height and depth growing with its width (a jar, a stone).</summary>
        public static bool Scales(PhysicsItemKind kind) => kind == PhysicsItemKind.Jar || kind == PhysicsItemKind.Stone;

        /// <summary>Whether a stage may give the kind its width (<see cref="Spans"/> or <see cref="Scales"/>); every other kind ignores a span.</summary>
        public static bool TakesSpan(PhysicsItemKind kind) => Spans(kind) || Scales(kind);

        /// <summary>
        /// The kind's upright box: width, height and depth in cells. When <paramref name="span"/> is over 0, a plank's or a
        /// slab's width is it, and a jar or a stone is scaled to it (its height and depth in proportion).
        /// </summary>
        public static (float Width, float Height, float Depth) Size(PhysicsItemKind kind, float span = 0f)
        {
            (float w, float h, float d) = Sizes[(int)kind];
            if (span > 0f && Spans(kind))
            {
                return (span, h, d);
            }

            if (span > 0f && Scales(kind))
            {
                float scale = span / w;
                return (span, h * scale, d * scale);
            }

            return (w, h, d);
        }

        /// <summary>The solids of an item of <paramref name="kind"/> (span: a plank's or a slab's width, a jar's or a stone's size), in its frame round its box's middle.</summary>
        public static IReadOnlyList<PhysicsPart> Parts(PhysicsItemKind kind, float span = 0f)
        {
            (float w, float h, float d) = Size(kind, span);
            float bottom = -h / 2f;
            switch (kind)
            {
                case PhysicsItemKind.Jar:
                {
                    float lid = h * LidShare;
                    return new[]
                    {
                        new PhysicsPart(PhysicsPartShape.Cylinder, 0f, bottom + ((h - lid) / 2f), 0f, w, h - lid, w),
                        new PhysicsPart(PhysicsPartShape.Cylinder, 0f, (h / 2f) - (lid / 2f), 0f, w * 0.9f, lid, w * 0.9f),
                    };
                }

                case PhysicsItemKind.Bottle:
                {
                    float neck = h * NeckShare;
                    return new[]
                    {
                        new PhysicsPart(PhysicsPartShape.Cylinder, 0f, bottom + ((h - neck) / 2f), 0f, w, h - neck, w),
                        new PhysicsPart(PhysicsPartShape.Cylinder, 0f, (h / 2f) - (neck / 2f), 0f, w * 0.42f, neck, w * 0.42f),
                    };
                }

                case PhysicsItemKind.Cup:
                    return new[] { new PhysicsPart(PhysicsPartShape.Frustum, 0f, 0f, 0f, w, h, w, CupFoot) };

                case PhysicsItemKind.Vase:
                    return new[] { new PhysicsPart(PhysicsPartShape.Frustum, 0f, 0f, 0f, w, h, w, VaseFoot) };

                case PhysicsItemKind.Pot:
                    return new[] { new PhysicsPart(PhysicsPartShape.Frustum, 0f, 0f, 0f, w, h, w, PotFoot) };

                case PhysicsItemKind.Plate:
                case PhysicsItemKind.Keg:
                case PhysicsItemKind.Can:
                    return new[] { new PhysicsPart(PhysicsPartShape.Cylinder, 0f, 0f, 0f, w, h, d) };

                case PhysicsItemKind.Apple:
                case PhysicsItemKind.HoneyPot:
                case PhysicsItemKind.Ball:
                case PhysicsItemKind.Yarn:
                    return new[] { new PhysicsPart(PhysicsPartShape.Sphere, 0f, 0f, 0f, w, w, w) };

                case PhysicsItemKind.Boulder:
                case PhysicsItemKind.Stone:
                    return new[] { new PhysicsPart(PhysicsPartShape.Ellipsoid, 0f, 0f, 0f, w, h, d) };

                case PhysicsItemKind.Birdhouse:
                {
                    float roof = h * RoofShare, body = h - roof;
                    return new[]
                    {
                        new PhysicsPart(PhysicsPartShape.Box, 0f, bottom + (body / 2f), 0f, w * 0.78f, body, d * 0.86f),
                        new PhysicsPart(PhysicsPartShape.Roof, 0f, (h / 2f) - (roof / 2f), 0f, w, roof, d),
                    };
                }

                case PhysicsItemKind.WateringCan:
                {
                    // The body at the left, the spout rising from its right side to the box's top right corner.
                    float bodyW = w * CanBodyWidthShare, bodyH = h * CanBodyHeightShare;
                    float bodyX = (-w / 2f) + (bodyW / 2f);
                    float x0 = (-w / 2f) + bodyW - 0.04f, y0 = bottom + (bodyH * 0.3f), x1 = w / 2f, y1 = h / 2f;
                    float length = (float)Math.Sqrt(((x1 - x0) * (x1 - x0)) + ((y1 - y0) * (y1 - y0)));
                    return new[]
                    {
                        new PhysicsPart(PhysicsPartShape.Cylinder, bodyX, bottom + (bodyH / 2f), 0f, bodyW, bodyH, bodyW),
                        new PhysicsPart(PhysicsPartShape.Box, (x0 + x1) / 2f, (y0 + y1) / 2f, 0f, length, 0.09f, 0.09f, 1f, (float)Math.Atan2(y1 - y0, x1 - x0)),
                    };
                }

                case PhysicsItemKind.Boot:
                {
                    // The shaft at the back, the foot running forward from it to a round rubber toe cap (a ball as wide as the
                    // boot is deep, its foot on the ground and its front at the box's end: the owner's word of 2026-12-14, "round").
                    float shaft = w * ShaftShare, sole = h * SoleShare, toe = d * ToeShare;
                    float toeX = (w / 2f) - (toe / 2f), footFrom = (-w / 2f) + shaft - 0.01f;
                    return new[]
                    {
                        new PhysicsPart(PhysicsPartShape.Box, (-w / 2f) + (shaft / 2f), 0f, 0f, shaft, h, d),
                        new PhysicsPart(PhysicsPartShape.Box, (footFrom + toeX) / 2f, bottom + (sole / 2f), 0f, toeX - footFrom, sole, d),
                        new PhysicsPart(PhysicsPartShape.Sphere, toeX, bottom + (toe / 2f), 0f, toe, toe, toe),
                    };
                }

                default:
                    // Crate, plank, slab, post, brick.
                    return new[] { new PhysicsPart(PhysicsPartShape.Box, 0f, 0f, 0f, w, h, d) };
            }
        }

        /// <summary>The box an item takes on the table in a pose (its extents along x, y and z), for stacking a stage.</summary>
        public static (float Width, float Height, float Depth) Posed(PhysicsItemKind kind, PhysicsPose pose, float span = 0f)
        {
            (float w, float h, float d) = Size(kind, span);
            return pose switch
            {
                PhysicsPose.LyingX => (h, w, d),
                PhysicsPose.LyingZ => (w, d, h),
                PhysicsPose.Turned => (d, h, w),
                _ => (w, h, d),
            };
        }
    }
}
