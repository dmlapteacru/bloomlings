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

        /// <summary>
        /// A squashed ball (the boulder, a stone, an apple), cut flat at its foot and its top so it rests and carries as the real
        /// thing does: its width and depth are its diameters at the middle, its height what is left between the two flats, and
        /// <see cref="PhysicsPart.Foot"/> that height as a share of the whole ball's (1: not cut).
        /// </summary>
        Ellipsoid,

        /// <summary>A gable roof: a triangle of the part's width at its foot rising to the part's height, run back the part's depth.</summary>
        Roof,

        /// <summary>
        /// A round body turned on a lathe (a bottle's shoulder, a keg's bulge, a mug, a honey pot's belly): its half outline is
        /// <see cref="PhysicsPart.Profile"/>, straight between its rings and never hollow (convex), its width the widest ring's diameter.
        /// </summary>
        Turned,
    }

    /// <summary>
    /// The half outline of a turned solid (<see cref="PhysicsPartShape.Turned"/>), its rings from the foot up: each ring's radius
    /// as a share of the solid's (its widest: 1) and its height as a share of the half height (−1 the foot, 1 the top). Convex, so
    /// the physics' support of it is exact; at most <see cref="MaxRings"/> rings, so the page's mesh has a row for each.
    /// </summary>
    public sealed class PhysicsProfile
    {
        public const int MaxRings = 6;

        private readonly float[] _r, _y;

        public PhysicsProfile(params (float Radius, float Y)[] rings)
        {
            if (rings.Length < 2 || rings.Length > MaxRings || rings[0].Y != -1f || rings[rings.Length - 1].Y != 1f)
            {
                throw new ArgumentException("a profile runs from the foot (-1) to the top (1) in two to " + MaxRings + " rings");
            }

            _r = new float[rings.Length];
            _y = new float[rings.Length];
            float widest = 0f, before = float.PositiveInfinity;
            for (int i = 0; i < rings.Length; i++)
            {
                (_r[i], _y[i]) = rings[i];
                widest = Math.Max(widest, _r[i]);
                if (i > 0)
                {
                    float slope = (_r[i] - _r[i - 1]) / (_y[i] - _y[i - 1]);
                    if (!(_y[i] > _y[i - 1]) || slope > before + 1e-4f)
                    {
                        throw new ArgumentException("a profile is convex, its rings from the foot up");
                    }

                    before = slope;
                }
            }

            if (widest != 1f)
            {
                throw new ArgumentException("a profile's widest ring is 1");
            }
        }

        /// <summary>How many rings it has.</summary>
        public int Count => _r.Length;

        /// <summary>A ring's radius as a share of the solid's.</summary>
        public float Radius(int ring) => _r[ring];

        /// <summary>A ring's height as a share of the half height (−1 the foot, 1 the top).</summary>
        public float Y(int ring) => _y[ring];

        /// <summary>The foot's and the top's radius as shares of the solid's: the flat it stands on and the flat that carries.</summary>
        public float Foot => _r[0];

        public float Top => _r[_r.Length - 1];

        /// <summary>The radius (a share) at the height share <paramref name="y"/> (−1 to 1).</summary>
        public float At(float y)
        {
            y = Math.Max(-1f, Math.Min(1f, y));
            int i = 0;
            while (i + 2 < _r.Length && _y[i + 1] < y)
            {
                i++;
            }

            return _r[i] + ((_r[i + 1] - _r[i]) * (y - _y[i]) / (_y[i + 1] - _y[i]));
        }
    }

    /// <summary>
    /// One solid of an item, in the item's frame: its shape, its middle, its size, its foot (a frustum's foot diameter as a share
    /// of its top's, a cut ball's height as a share of the whole one's; 1 for the rest), its tilt (radians about the item's z axis,
    /// counter-clockwise as the viewer sees it: a watering can's spout) and, for a turned solid, its half outline.
    /// </summary>
    public readonly struct PhysicsPart
    {
        public PhysicsPart(PhysicsPartShape shape, float x, float y, float z, float width, float height, float depth, float foot = 1f, float tilt = 0f, PhysicsProfile? profile = null)
        {
            if ((shape == PhysicsPartShape.Turned) != (profile != null))
            {
                throw new ArgumentException("a turned solid has a profile, no other does");
            }

            Shape = shape;
            X = x;
            Y = y;
            Z = z;
            Width = width;
            Height = height;
            Depth = depth;
            Foot = foot;
            Tilt = tilt;
            Profile = profile;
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

        /// <summary>A turned solid's half outline (<see cref="PhysicsPartShape.Turned"/>), else null.</summary>
        public PhysicsProfile? Profile { get; }

        /// <summary>The solid's volume (cubic cells).</summary>
        public float Volume
        {
            get
            {
                float round = (float)Math.PI / 4f * Width * Height;
                switch (Shape)
                {
                    case PhysicsPartShape.Cylinder:
                        return round * Width;
                    case PhysicsPartShape.Frustum:
                        return round * Width * (1f + Foot + (Foot * Foot)) / 3f;
                    case PhysicsPartShape.Sphere:
                        return (float)Math.PI / 6f * Width * Width * Width;
                    case PhysicsPartShape.Ellipsoid:
                        return round * Depth * (1f - (Foot * Foot / 3f));
                    case PhysicsPartShape.Turned:
                    {
                        float sum = 0f;
                        for (int i = 0; i + 1 < Profile!.Count; i++)
                        {
                            float a = Profile.Radius(i), b = Profile.Radius(i + 1);
                            sum += (Profile.Y(i + 1) - Profile.Y(i)) / 2f * ((a * a) + (a * b) + (b * b)) / 3f;
                        }

                        return round * Width * sum;
                    }

                    case PhysicsPartShape.Roof:
                        return Width * Height * Depth / 2f;
                    default:
                        return Width * Height * Depth;
                }
            }
        }
    }

    /// <summary>
    /// How a stage sets an item down: upright as drawn; lying with its height along the table (x: a keg or a can lying so it rolls
    /// to or from the viewer, a post lying as a beam); lying with its height pointing at the viewer (z: its top toward the viewer,
    /// so a jar shows its lid, a keg or a can its lid and a bottle its neck, rolling left and right as the candies in the owner's
    /// video); turned a quarter round its upright axis (a plank or a slab running back from the viewer, a boot pointing at the
    /// viewer); or standing on its top (cups and flower pots stacked upside down, a wide rim on narrow feet).
    /// </summary>
    public enum PhysicsPose
    {
        Upright,
        LyingX,
        LyingZ,
        Turned,
        Inverted,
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

        /// <summary>The turn a stage's pose gives an item, then turned about the upright axis (<see cref="PhysicsPiece.Turn"/>).</summary>
        public static PhysicsRotation Of(PhysicsPose pose, float turn) => turn == 0f ? Of(pose) : About(0f, 1f, 0f, turn).After(Of(pose));

        /// <summary>The turn a stage's pose gives an item.</summary>
        public static PhysicsRotation Of(PhysicsPose pose) => pose switch
        {
            // Its height (y) along the table (x): a quarter turn about the viewer's line.
            PhysicsPose.LyingX => About(0f, 0f, 1f, -(float)Math.PI / 2f),

            // Its height (y) toward the viewer (−z): its top (a jar's lid, a keg's lid, a bottle's neck) faces the viewer, its
            // foot the back; its front (−z, where a label sits) turns down onto what it lies on.
            PhysicsPose.LyingZ => About(1f, 0f, 0f, -(float)Math.PI / 2f),
            PhysicsPose.Turned => About(0f, 1f, 0f, (float)Math.PI / 2f),

            // On its top, turned over about the table's length, so its right stays right (a cup's handle).
            PhysicsPose.Inverted => new PhysicsRotation(1f, 0f, 0f, 0f),
            _ => Identity,
        };
    }

    /// <summary>
    /// The scene's one fixed viewpoint (the owner's choice of 2026-12-14, "volumetric shapes": constitution VII as amended for the
    /// mini-games): world units are cells, x along the table to the right, y up, z away from the viewer; the table's top is y = 0
    /// over x from 0 to <see cref="TableWidth"/> and z from −<see cref="TableDepth"/>/2 (its front edge) to +<see cref="TableDepth"/>/2.
    /// The viewer looks along +z from a little above (<see cref="Pitch"/>) through a gentle camera since the owner's word of 2026-12-22
    /// ("with perspective", <see cref="CameraDegrees"/>; none before): a world point lies at (x, y·cos p + z·sin p) of the view, U to the
    /// right and V up, and <c>Depth</c> = z·cos p − y·sin p into the scene (larger is farther), and is drawn the smaller the farther it
    /// lies. A tap on the page is a point of the view plane; the acorn flies along the view's line through it.
    /// </summary>
    public static class PhysicsView
    {
        /// <summary>
        /// How far the viewer looks down, radians (10°; 16° until 2026-12-22): low enough that a stack shows its fronts, storey on
        /// storey, as one looks at a fair's table from before it, and high enough that the table's top shows as a band, the back row
        /// peeps over the front one and the ground is wide enough to see things land on.
        /// </summary>
        public const float Pitch = 0.17f;

        /// <summary>
        /// The table: its length along x, its depth along z, the thickness of its top. Its length is a little more than the widest
        /// stage's (about four cells and a half) with a breath at each end, so the page, which fits the whole table to its width,
        /// draws every thing as big as it can (the owner's word of 2026-12-14: "elements must be bigger"; 6.6 cells until the
        /// packs of 2026-12-22, which filled a half of it and looked small on the phone).
        /// </summary>
        public const float TableWidth = 5.4f, TableDepth = 2.2f, TableThickness = 0.42f;

        /// <summary>The table's middle along x: every stage stands round it, and the slingshot under it.</summary>
        public const float Mid = TableWidth / 2f;

        /// <summary>
        /// The ground under the tables (y), where what falls off lands: a table is a third as high as the widest is long, so the
        /// page has room for seven storeys of a unit over it and for the ground before it (2.15 while the owner's table
        /// pictures were drawn).
        /// </summary>
        public const float FloorY = -1.8f;

        private static readonly float Cos = (float)Math.Cos(Pitch), Sin = (float)Math.Sin(Pitch);

        /// <summary>The front edge (z) and the back edge of the table's top.</summary>
        public static float Front => -TableDepth / 2f;

        public static float Back => TableDepth / 2f;

        /// <summary>
        /// The one switch of the camera's perspective: its angle of view (degrees) over <see cref="CameraSpan"/> cells of the
        /// view plane's height, the game's <see cref="GentleCamera"/> (the owner's word of 2026-12-22, constitution VII), 0 for the
        /// parallel projection it had before, kept for the comparison pictures and the tests. Everything goes by it: <see cref="Project"/>, <see cref="Unproject"/>, a tap's ray
        /// (<see cref="Ray"/>), which sides show, what stands before what, the light. The view plane goes through the world's
        /// origin (the table's front to back middle), so what stands in the table's middle keeps its size and its place on the page.
        /// </summary>
        public static float CameraDegrees
        {
            get => s_degrees;
            set
            {
                s_degrees = Math.Max(0f, Math.Min(60f, value));
                s_eye = s_degrees > 0f ? EyeOf(s_degrees) : float.PositiveInfinity;
            }
        }

        /// <summary>The page's scene is about so many cells high; the camera looks at the view-plane point (<see cref="Mid"/>, <see cref="EyeV"/>).</summary>
        public const float CameraSpan = 9.5f, EyeV = -0.9f;

        /// <summary>The game's camera: a gentle angle of view.</summary>
        public const float GentleCamera = 28f;

        private static float s_degrees = GentleCamera, s_eye = EyeOf(GentleCamera);

        private static float EyeOf(float degrees) => CameraSpan / 2f / (float)Math.Tan(degrees * Math.PI / 360.0);

        /// <summary>Where the level ground's horizon shows on the view plane (V), the game's camera's also while the perspective is off.</summary>
        public static float HorizonV => EyeV + ((s_degrees > 0f ? s_eye : EyeOf(GentleCamera)) * (Sin / Cos));

        /// <summary>Whether the camera's perspective is on.</summary>
        public static bool Camera => s_degrees > 0f;

        /// <summary>How far before the view plane the camera's eye is (cells; without perspective infinitely far).</summary>
        public static float EyeDepth => s_eye;

        /// <summary>The camera's eye in the world (only with perspective).</summary>
        public static (float X, float Y, float Z) Eye => Parallel(Mid, EyeV, -s_eye);

        /// <summary>How big a thing <paramref name="depth"/> into the scene is drawn, as a share of its size on the view plane (1 without perspective).</summary>
        public static float ScaleAt(float depth) => s_degrees > 0f ? s_eye / Math.Max(0.5f, s_eye + depth) : 1f;

        /// <summary>Where a world point shows on the view plane, and how far into the scene it lies.</summary>
        public static (float U, float V, float Depth) Project(float x, float y, float z)
        {
            float v = (y * Cos) + (z * Sin), depth = (z * Cos) - (y * Sin);
            if (s_degrees <= 0f)
            {
                return (x, v, depth);
            }

            float k = ScaleAt(depth);
            return (Mid + ((x - Mid) * k), EyeV + ((v - EyeV) * k), depth);
        }

        /// <summary>The world point at the view-plane point (u, v), <paramref name="depth"/> into the scene.</summary>
        public static (float X, float Y, float Z) Unproject(float u, float v, float depth)
        {
            if (s_degrees <= 0f)
            {
                return Parallel(u, v, depth);
            }

            float k = ScaleAt(depth);
            return Parallel(Mid + ((u - Mid) / k), EyeV + ((v - EyeV) / k), depth);
        }

        private static (float X, float Y, float Z) Parallel(float u, float v, float depth) => (u, (v * Cos) - (depth * Sin), (v * Sin) + (depth * Cos));

        /// <summary>The direction the viewer looks in (into the scene and a little down), a unit vector: the middle of the view, with perspective.</summary>
        public static (float X, float Y, float Z) Direction => (0f, -Sin, Cos);

        /// <summary>
        /// The viewer's line through the view-plane point (<paramref name="u"/>, <paramref name="v"/>): a point on it
        /// <paramref name="before"/> cells before the view plane (with perspective never behind the eye), and its direction into
        /// the scene, a unit vector. What a tap strikes first lies on it.
        /// </summary>
        public static ((float X, float Y, float Z) From, (float X, float Y, float Z) Way) Ray(float u, float v, float before)
        {
            if (s_degrees <= 0f)
            {
                return (Parallel(u, v, -before), Direction);
            }

            (float X, float Y, float Z) from = Unproject(u, v, -Math.Min(before, s_eye * 0.8f)), on = Unproject(u, v, 0f);
            float dx = on.X - from.X, dy = on.Y - from.Y, dz = on.Z - from.Z, l = (float)Math.Sqrt((dx * dx) + (dy * dy) + (dz * dz));
            return (from, (dx / l, dy / l, dz / l));
        }

        /// <summary>The direction from a world point toward the viewer, a unit vector.</summary>
        public static (float X, float Y, float Z) Toward(float x, float y, float z)
        {
            if (s_degrees <= 0f)
            {
                return (0f, Sin, -Cos);
            }

            (float ex, float ey, float ez) = Eye;
            float dx = ex - x, dy = ey - y, dz = ez - z, l = Math.Max(1e-6f, (float)Math.Sqrt((dx * dx) + (dy * dy) + (dz * dz)));
            return (dx / l, dy / l, dz / l);
        }
    }

    /// <summary>
    /// The items' solids and sizes (cells): each kind's box (width × height × depth, upright) and the parts it is built of. The
    /// physics makes its colliders from <see cref="Parts"/>, the page draws the same parts, so the two always agree. A stage
    /// gives four kinds their width (a piece's span, <see cref="TakesSpan"/>): a plank's and a slab's length
    /// (<see cref="Spans"/>), and the size of a jar and a stone, whose height and depth grow with it (<see cref="Scales"/>; the
    /// owner's word of 2026-12-14: "jars of different sizes, stones"); every other kind has its own.
    /// <para>
    /// The storeys (the owner's word of 2026-12-21: "stacked in packs, in several levels, layers, rows"): heights are whole
    /// courses (<see cref="Course"/>, a brick's 0.32), so different things of one storey carry one level shelf (those that <see cref="Carries"/>).
    /// </para>
    /// <list type="table">
    /// <item><description>S1 = 1 course, 0.32: a brick lying; three plates in a pile; a pebble (0.33).</description></item>
    /// <item><description>S2 = 2 courses, 0.64: a cup, a can, a small jar; two bricks; six plates.</description></item>
    /// <item><description>S3 = 3 courses, 0.96: a medium jar, a vase, a flower pot, a honey pot, a crate, a keg standing;
    /// three bricks; a brick on its end (0.9) is a little lower.</description></item>
    /// <item><description>S4 = 4 courses, 1.28: a large jar; four bricks; a cup, a can or a small jar on another.</description></item>
    /// <item><description>As tall, but only for a top layer, never under a shelf or each other (<see cref="Carries"/>): a boot
    /// (0.96) and a bottle (1.28).</description></item>
    /// <item><description>A shelf of planks adds <see cref="Board"/> 0.22; a slab, or a post lying, 0.52; a post stands 1.48 (S3 and
    /// a slab). Round things lying: a keg 0.84, a can or a small jar 0.54, a medium jar 0.8.</description></item>
    /// </list>
    /// <para>
    /// The packs on the 2.2 deep table (rows touching, front to back): cups 0.64, cans and small jars 0.54, bottles 0.48 three
    /// deep; crates and plates 1.0, large jars 1.06, kegs standing 0.84 or lying end on 0.96, medium jars 0.8, pots 0.92, honey
    /// pots 0.94, slabs 0.86 two deep; bricks 0.45 four deep (two turned ones, 0.9, the same); planks 0.7: three side by side make a
    /// shelf 2.1 deep over all of them, two (1.4) one over two rows of cans, cups or small jars.
    /// </para>
    /// </summary>
    public static class PhysicsVolumes
    {
        /// <summary>A bottle's neck with its cork, a birdhouse's roof and a boot's foot, as shares of their height; a jar's lid.</summary>
        public const float NeckShare = 0.36f, RoofShare = 0.38f, SoleShare = 0.32f, LidShare = 0.14f;

        /// <summary>
        /// A brick's height, a course, and the storeys in courses: every thing that can carry a shelf stands two, three or four
        /// courses tall (the table above), so a shelf lies level on different things together.
        /// </summary>
        public const float Course = 0.32f, Storey2 = 2f * Course, Storey3 = 3f * Course, Storey4 = 4f * Course;

        /// <summary>A plank's thickness and depth: a shelf's board (three side by side reach over the table's depth).</summary>
        public const float Board = 0.22f, BoardDepth = 0.7f;

        /// <summary>
        /// The jar's three sizes, its width (cells; its height is 1.2 times it, its lid and its label follow): a small one as
        /// tall as two courses of bricks, the medium one (the jar's own) as three, a large one as four. Glass pops at one hit
        /// whatever its size; its mass grows with its volume.
        /// </summary>
        public const float SmallJar = Storey2 / 1.2f, MediumJar = 0.8f, LargeJar = Storey4 / 1.2f;

        /// <summary>
        /// The stones' sizes, their width (cells; height and depth follow, a river stone's flattened round): a pebble, a cobble
        /// (the stone's own) and a big stone; the mossy boulder is the biggest stone of all. Stone never breaks: it is knocked off.
        /// </summary>
        public const float Pebble = 0.46f, Cobble = 0.64f, BigStone = 0.86f;

        /// <summary>
        /// How much of a ball is left when its foot and top are cut flat: a river stone and the boulder, worn flat enough to lie
        /// and to carry, and an apple, which sits on its foot.
        /// </summary>
        public const float StoneCut = 0.86f, AppleCut = 0.95f;

        /// <summary>A plate's rise in a pile: three plates to a course; the rim stands over the next one's foot (<see cref="PlateHeight"/>).</summary>
        public const float PlatePitch = Course / 3f, PlateHeight = 0.135f;

        /// <summary>A watering can's body (diameter as a share of its width, height as a share of its height).</summary>
        public const float CanBodyWidthShare = 0.515f, CanBodyHeightShare = 0.7f;

        /// <summary>A boot's round shaft, its diameter as a share of its depth (at the back, the left as drawn upright); its round toe cap's, as a share of its depth.</summary>
        public const float ShaftShare = 1f, ToeShare = 0.94f;

        /// <summary>
        /// The building set's unit (the owner's word of 2026-12-22: "stacked more logically, so it looks organic"): every piece of
        /// the set is one or three of it along each side, exactly, so any mix of them stands touching, without a gap and with every
        /// top level. Two courses, so the set's storeys meet the older things' too.
        /// </summary>
        public const float Unit = Storey2;

        /// <summary>A gable's length and a beam's: three units.</summary>
        public const float LongUnit = 3f * Unit;

        /// <summary>The set's jam jar's lid and its flower pot's rim, as shares of their height: broad, to be read small.</summary>
        public const float SetLidShare = 0.2f, SetRimShare = 0.3f;

        /// <summary>A cup's handle past its round body (cells).</summary>
        public const float CupHandle = 0.12f;

        // kind: width, height, depth (cells, upright; a plank's and a slab's width is their span).
        private static readonly (float Width, float Height, float Depth)[] Sizes =
        {
            (MediumJar, Storey3, MediumJar), // Jar
            (0.48f, Storey4, 0.48f), // Bottle
            (0.64f + CupHandle, Storey2, 0.64f), // Cup, its handle to the right
            (1f, PlateHeight, 1f), // Plate, lying flat
            (0.6f, Storey3, 0.6f), // Vase
            (0.58f, 0.54f, 0.58f), // Apple
            (0.92f, Storey3, 0.92f), // Pot
            (0.94f, Storey3, 0.94f), // HoneyPot
            (1.04f, Storey3, 1f), // Crate
            (1f, Board, BoardDepth), // Plank
            (1f, 1.12f, 0.9f), // Birdhouse
            (0.84f, Storey3, 0.84f), // Keg
            (0.54f, Storey2, 0.54f), // Can
            (1.2f, 0.88f, 0.62f), // WateringCan
            (0.62f, 0.62f, 0.62f), // Ball
            (0.66f, 0.66f, 0.66f), // Yarn
            (0.84f, Storey3, 0.46f), // Boot
            (1f, 0.52f, 0.86f), // Slab
            (0.52f, Storey3 + 0.52f, 0.6f), // Post: as tall as a jar on a slab, so a slab can rest on posts and jars together
            (1.06f, 0.76f, 0.96f), // Boulder
            (Cobble, Cobble * 0.72f, Cobble * 0.88f), // Stone: a flattened round river stone (its size from the stage)
            (0.9f, Course, 0.45f), // Brick: twice as long as deep, a course tall
            (Unit, Unit, Unit), // Block: the building set from here on, whole units
            (Unit, LongUnit, Unit), // Beam: standing a pillar, lying a lintel
            (Unit, Unit, Unit), // Barrel, as long as wide: it stands and lies in the same place
            (Unit, LongUnit, Unit), // Churn
            (Unit, Unit, Unit), // Preserve
            (Unit, Unit, Unit), // Planter
            (Unit, Unit, Unit), // Toadstool
            (LongUnit, Unit, Unit), // Gable
        };

        // The turned bodies' half outlines (convex, foot to top; PhysicsProfile).
        private static readonly PhysicsProfile
            JarGlass = new PhysicsProfile((0.92f, -1f), (1f, -0.88f), (1f, 0.62f), (0.96f, 0.84f), (0.88f, 1f)),
            BottleGlass = new PhysicsProfile((0.92f, -1f), (1f, -0.92f), (1f, 0.4f), (0.86f, 0.68f), (0.44f, 1f)),
            CupBody = new PhysicsProfile((0.62f, -1f), (0.8f, -0.62f), (0.94f, -0.05f), (1f, 0.6f), (1f, 1f)),
            PlateDish = new PhysicsProfile((0.56f, -1f), (0.66f, -0.7f), (1f, 1f)),
            VaseBelly = new PhysicsProfile((0.6f, -1f), (0.86f, -0.6f), (1f, -0.05f), (0.92f, 0.45f), (0.58f, 1f)),
            HoneyBelly = new PhysicsProfile((0.66f, -1f), (0.92f, -0.6f), (1f, -0.1f), (0.94f, 0.45f), (0.66f, 1f)),
            KegStaves = new PhysicsProfile((0.85f, -1f), (0.95f, -0.62f), (1f, -0.3f), (1f, 0.3f), (0.95f, 0.62f), (0.85f, 1f)),
            CanBody = new PhysicsProfile((0.94f, -1f), (1f, -0.88f), (0.94f, 1f)),
            BootShaft = new PhysicsProfile((0.92f, -1f), (0.98f, 0f), (1f, 1f)),
            BarrelStaves = new PhysicsProfile((0.9f, -1f), (1f, -0.42f), (1f, 0.42f), (0.9f, 1f)),
            ChurnBody = new PhysicsProfile((0.95f, -1f), (1f, -0.96f), (1f, 0.96f), (0.95f, 1f)),
            PreserveGlass = new PhysicsProfile((0.9f, -1f), (1f, -0.82f), (1f, 0.74f), (0.93f, 1f)),
            CapDome = new PhysicsProfile((0.62f, -1f), (1f, -0.2f), (0.97f, 0.16f), (0.8f, 0.55f), (0.46f, 0.88f), (0.18f, 1f));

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

        /// <summary>
        /// Whether things may stand on the kind when it stands (upright or upside down), its own kind or a shelf: not what is
        /// round or has a ridge on top, nor a bottle (all its load would stand on a cork a fifth of a cell wide) nor a boot (its
        /// shaft stands at one end of its foot): three high those fall on a table tilted by 5 degrees, where cans and jars stand
        /// at 13 and crates at 34. They go on top, or between other things.
        /// </summary>
        public static bool Carries(PhysicsItemKind kind) => kind switch
        {
            PhysicsItemKind.Bottle => false,
            PhysicsItemKind.Boot => false,
            PhysicsItemKind.Apple => false,
            PhysicsItemKind.Ball => false,
            PhysicsItemKind.Yarn => false,
            PhysicsItemKind.Birdhouse => false,
            PhysicsItemKind.WateringCan => false,
            PhysicsItemKind.Toadstool => false,
            PhysicsItemKind.Gable => false,
            _ => true,
        };

        /// <summary>
        /// How many of a hollow kind's solids, from part 0 on, its hollow runs through (<see cref="PhysicsItemSpec.Wall"/>): only
        /// the body's, but a flower pot's goes up through its rim, soil and all.
        /// </summary>
        public static int Hollows(PhysicsItemKind kind) => kind == PhysicsItemKind.Pot || kind == PhysicsItemKind.Planter ? 2 : 1;

        private static PhysicsPart Round(PhysicsProfile profile, float x, float bottom, float width, float height) =>
            new PhysicsPart(PhysicsPartShape.Turned, x, bottom + (height / 2f), 0f, width, height, width, profile: profile);

        private static PhysicsPart Disc(float x, float bottom, float width, float height) =>
            new PhysicsPart(PhysicsPartShape.Cylinder, x, bottom + (height / 2f), 0f, width, height, width);

        /// <summary>A thin round bar from (x0, y0) to (x1, y1) in the item's middle plane (a spout, a handle).</summary>
        private static PhysicsPart Bar(float x0, float y0, float x1, float y1, float width)
        {
            float dx = x1 - x0, dy = y1 - y0;
            return new PhysicsPart(PhysicsPartShape.Cylinder, (x0 + x1) / 2f, (y0 + y1) / 2f, 0f, width, (float)Math.Sqrt((dx * dx) + (dy * dy)), width, 1f, (float)Math.Atan2(-dx, dy));
        }

        /// <summary>
        /// The solids of an item of <paramref name="kind"/> (span: a plank's or a slab's width, a jar's or a stone's size), in its
        /// frame round its box's middle. Part 0 is always the body (the one that can be hollow, <see cref="PhysicsItemSpec.Wall"/>):
        /// jar 0 glass with its shoulder, 1 lid; bottle 0 body and shoulder, 1 neck with its cork; cup 0 body, 1 handle; plate 0 dish
        /// (to the height the next plate, or anything on it, rests at; the rim over it is only drawn); vase 0 belly, 1 neck and lip;
        /// flower pot 0 body, 1 rim; honey pot 0 belly, 1 neck and lid; birdhouse 0 body, 1 roof; watering can 0 body, 1 spout, 2 rose,
        /// 3 the handle's front half, 4 its back half; boot 0 shaft, 1 foot, 2 toe cap; the set's preserve 0 glass, 1 lid, its
        /// planter 0 body, 1 rim; every other kind one solid.
        /// </summary>
        public static IReadOnlyList<PhysicsPart> Parts(PhysicsItemKind kind, float span = 0f)
        {
            (float w, float h, float d) = Size(kind, span);
            float bottom = -h / 2f;
            switch (kind)
            {
                case PhysicsItemKind.Jar:
                {
                    float lid = h * LidShare;
                    return new[] { Round(JarGlass, 0f, bottom, w, h - lid), Disc(0f, (h / 2f) - lid, w * 0.9f, lid) };
                }

                case PhysicsItemKind.Bottle:
                {
                    float neck = h * NeckShare;
                    return new[] { Round(BottleGlass, 0f, bottom, w, h - neck), Disc(0f, (h / 2f) - neck, w * 0.42f, neck) };
                }

                case PhysicsItemKind.Cup:
                {
                    // The body at the left, the handle's bow (a thin box) sunk into its right side.
                    float body = w - CupHandle, reach = CupHandle + 0.05f;
                    return new[]
                    {
                        Round(CupBody, -CupHandle / 2f, bottom, body, h),
                        new PhysicsPart(PhysicsPartShape.Box, (w / 2f) - (reach / 2f), h * 0.06f, 0f, reach, h * 0.5f, 0.07f),
                    };
                }

                case PhysicsItemKind.Plate:
                    return new[] { Round(PlateDish, 0f, bottom, w, PlatePitch) };

                case PhysicsItemKind.Vase:
                {
                    float neck = h * 0.26f;
                    return new[]
                    {
                        Round(VaseBelly, 0f, bottom, w, h - neck),
                        new PhysicsPart(PhysicsPartShape.Frustum, 0f, (h / 2f) - (neck / 2f), 0f, w * 0.72f, neck, w * 0.72f, 0.66f),
                    };
                }

                case PhysicsItemKind.Pot:
                {
                    float rim = h * 0.22f;
                    return new[]
                    {
                        new PhysicsPart(PhysicsPartShape.Frustum, 0f, bottom + ((h - rim) / 2f), 0f, w * 0.9f, h - rim, w * 0.9f, 0.68f),
                        Disc(0f, (h / 2f) - rim, w, rim),
                    };
                }

                case PhysicsItemKind.HoneyPot:
                {
                    // It stands on its flat foot and carries on its flat lid (the owner's word of 2026-12-21: things like themselves).
                    float neck = h * 0.24f;
                    return new[] { Round(HoneyBelly, 0f, bottom, w, h - neck), Disc(0f, (h / 2f) - neck, w * 0.7f, neck) };
                }

                case PhysicsItemKind.Keg:
                    return new[] { Round(KegStaves, 0f, bottom, w, h) };

                case PhysicsItemKind.Can:
                    return new[] { Disc(0f, bottom, w, h) };

                case PhysicsItemKind.Apple:
                    return new[] { new PhysicsPart(PhysicsPartShape.Ellipsoid, 0f, 0f, 0f, w, h, d, AppleCut) };

                case PhysicsItemKind.Ball:
                case PhysicsItemKind.Yarn:
                    return new[] { new PhysicsPart(PhysicsPartShape.Sphere, 0f, 0f, 0f, w, w, w) };

                case PhysicsItemKind.Boulder:
                case PhysicsItemKind.Stone:
                    return new[] { new PhysicsPart(PhysicsPartShape.Ellipsoid, 0f, 0f, 0f, w, h, d, StoneCut) };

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
                    // The body in the middle, its spout rising from its right side to the rose at the box's right end, the handle's
                    // arch from the top's front over to its back in two thin bars.
                    float bodyW = w * CanBodyWidthShare, bodyH = h * CanBodyHeightShare, bodyX = -w * 0.2f;
                    float topY = bottom + bodyH, side = bodyX + (bodyW / 2f), back = bodyX - (bodyW / 2f);
                    const float rose = 0.2f, bar = 0.07f;
                    float x0 = side - 0.08f, y0 = bottom + (bodyH * 0.28f), x1 = (w / 2f) - 0.09f, y1 = bottom + (h * 0.78f);
                    float tilt = (float)Math.Atan2(-(x1 - x0), y1 - y0);
                    float apexX = bodyX - (bodyW * 0.12f), apexY = (h / 2f) - (bar / 2f);
                    return new[]
                    {
                        new PhysicsPart(PhysicsPartShape.Turned, bodyX, bottom + (bodyH / 2f), 0f, bodyW, bodyH, bodyW, profile: CanBody),
                        Bar(x0, y0, x1, y1, 0.1f),
                        new PhysicsPart(PhysicsPartShape.Frustum, x1, y1, 0f, rose, 0.1f, rose, 0.5f, tilt),
                        Bar(side - 0.1f, topY - 0.04f, apexX, apexY, bar),
                        Bar(apexX, apexY, back + 0.03f, topY - 0.1f, bar),
                    };
                }

                case PhysicsItemKind.Boot:
                {
                    // The round shaft at the back, the foot running forward from it to a round rubber toe cap (a ball, its foot on
                    // the ground and its front at the box's end: the owner's word of 2026-12-14, "round").
                    float shaft = d * ShaftShare, sole = h * SoleShare, toe = d * ToeShare;
                    float shaftX = (-w / 2f) + (shaft / 2f), toeX = (w / 2f) - (toe / 2f);
                    return new[]
                    {
                        Round(BootShaft, shaftX, bottom, shaft, h),
                        new PhysicsPart(PhysicsPartShape.Box, (shaftX + toeX) / 2f, bottom + (sole / 2f), 0f, toeX - shaftX, sole, d * 0.9f),
                        new PhysicsPart(PhysicsPartShape.Sphere, toeX, bottom + (toe / 2f), 0f, toe, toe, toe),
                    };
                }

                case PhysicsItemKind.Barrel:
                    return new[] { Round(BarrelStaves, 0f, bottom, w, h) };

                case PhysicsItemKind.Churn:
                    return new[] { Round(ChurnBody, 0f, bottom, w, h) };

                case PhysicsItemKind.Preserve:
                {
                    float lid = h * SetLidShare;
                    return new[] { Round(PreserveGlass, 0f, bottom, w, h - lid), Disc(0f, (h / 2f) - lid, w * 0.96f, lid) };
                }

                case PhysicsItemKind.Planter:
                {
                    float rim = h * SetRimShare;
                    return new[]
                    {
                        new PhysicsPart(PhysicsPartShape.Frustum, 0f, bottom + ((h - rim) / 2f), 0f, w * 0.92f, h - rim, w * 0.92f, 0.84f),
                        Disc(0f, (h / 2f) - rim, w, rim),
                    };
                }

                case PhysicsItemKind.Toadstool:
                    return new[] { Round(CapDome, 0f, bottom, w, h) };

                case PhysicsItemKind.Gable:
                    return new[] { new PhysicsPart(PhysicsPartShape.Roof, 0f, 0f, 0f, w, h, d) };

                default:
                    // Crate, plank, slab, post, brick, block, beam.
                    return new[] { new PhysicsPart(PhysicsPartShape.Box, 0f, 0f, 0f, w, h, d) };
            }
        }

        /// <summary>The box an item takes on the table in a pose turned about the upright axis.</summary>
        public static (float Width, float Height, float Depth) Posed(PhysicsItemKind kind, PhysicsPose pose, float span, float turn)
        {
            (float w, float h, float d) = Posed(kind, pose, span);
            float cos = Math.Abs((float)Math.Cos(turn)), sin = Math.Abs((float)Math.Sin(turn));
            return turn == 0f ? (w, h, d) : ((w * cos) + (d * sin), h, (w * sin) + (d * cos));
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

    /// <summary>
    /// One solid where it stands: a part in the world, for laying a stage out exactly (<see cref="PhysicsItems.Place"/>). What it
    /// answers is how far the solid reaches along any direction, the same answer the physics' colliders give.
    /// </summary>
    internal readonly struct PhysicsSolid
    {
        private readonly PhysicsPart _part;
        private readonly double _x, _y, _z, _ax, _ay, _az, _bx, _by, _bz, _wx, _wy, _wz, _hx, _hy, _hz;

        /// <summary>The part of an item turned by <paramref name="turn"/> whose box's middle stands at (x, y, z).</summary>
        public PhysicsSolid(in PhysicsPart part, PhysicsRotation turn, float x, float y, float z)
        {
            _part = part;
            PhysicsRotation own = part.Tilt != 0f ? turn.After(PhysicsRotation.About(0f, 0f, 1f, part.Tilt)) : turn;
            (float ox, float oy, float oz) = turn.Rotate(part.X, part.Y, part.Z);
            (_x, _y, _z) = ((double)x + ox, (double)y + oy, (double)z + oz);
            (_ax, _ay, _az) = own.Rotate(1f, 0f, 0f);
            (_bx, _by, _bz) = own.Rotate(0f, 1f, 0f);
            (_wx, _wy, _wz) = own.Rotate(0f, 0f, 1f);
            _hx = part.Width / 2.0;
            _hy = part.Height / 2.0;
            _hz = part.Depth / 2.0;
        }

        public double X => _x;

        public double Z => _z;

        /// <summary>The farthest the solid reaches along (nx, ny, nz): the largest n·p over it.</summary>
        public double Reach(double nx, double ny, double nz)
        {
            double a = (nx * _ax) + (ny * _ay) + (nz * _az), b = (nx * _bx) + (ny * _by) + (nz * _bz), w = (nx * _wx) + (ny * _wy) + (nz * _wz);
            double middle = (nx * _x) + (ny * _y) + (nz * _z);
            switch (_part.Shape)
            {
                case PhysicsPartShape.Sphere:
                    return middle + (_hx * Math.Sqrt((a * a) + (b * b) + (w * w)));
                case PhysicsPartShape.Ellipsoid:
                {
                    double level = Math.Sqrt((_hx * a * _hx * a) + (_hz * w * _hz * w)), whole = _hy / _part.Foot;
                    double length = Math.Sqrt((level * level) + (whole * b * whole * b));

                    // Past the flat: its rim.
                    return middle + (whole * whole * Math.Abs(b) <= _hy * length ? length : (_hy * Math.Abs(b)) + (level * Math.Sqrt(Math.Max(0.0, 1.0 - ((double)_part.Foot * _part.Foot)))));
                }

                case PhysicsPartShape.Cylinder:
                    return middle + (_hx * Math.Sqrt((a * a) + (w * w))) + (_hy * Math.Abs(b));
                case PhysicsPartShape.Frustum:
                {
                    double radial = _hx * Math.Sqrt((a * a) + (w * w));
                    return middle + Math.Max(radial + (_hy * b), (radial * _part.Foot) - (_hy * b));
                }

                case PhysicsPartShape.Turned:
                {
                    double radial = _hx * Math.Sqrt((a * a) + (w * w)), most = double.MinValue;
                    PhysicsProfile profile = _part.Profile!;
                    for (int i = 0; i < profile.Count; i++)
                    {
                        most = Math.Max(most, (radial * profile.Radius(i)) + (_hy * b * profile.Y(i)));
                    }

                    return middle + most;
                }

                case PhysicsPartShape.Roof:
                    return middle + Math.Max((_hx * Math.Abs(a)) - (_hy * b), _hy * b) + (_hz * Math.Abs(w));
                default:
                    return middle + (_hx * Math.Abs(a)) + (_hy * Math.Abs(b)) + (_hz * Math.Abs(w));
            }
        }

        /// <summary>How little two solids' footprints may overlap and still only touch side by side (cells).</summary>
        public const double SideTouch = 0.004;

        /// <summary>
        /// The height (added to <paramref name="upper"/>'s) at which it comes down onto <paramref name="lower"/> from straight above,
        /// touching it exactly; −∞ when it would pass beside it. <paramref name="floor"/>: a height it already rests at (a lower
        /// answer need not be exact). Every plane that parts the two leaves it at a height or above, so the resting height is the
        /// least over the planes: a convex search over their two slopes, over at once where a flat lies on a flat.
        /// </summary>
        public static double Drop(in PhysicsSolid upper, in PhysicsSolid lower, double floor)
        {
            double dx = lower._x - upper._x, dz = lower._z - upper._z, apart = Math.Sqrt((dx * dx) + (dz * dz));
            if (apart > 1e-6 && Beside(upper, lower, dx / apart, dz / apart))
            {
                return double.NegativeInfinity;
            }

            for (int k = 0; k < Around; k++)
            {
                if (Beside(upper, lower, Cos[k], Sin[k]))
                {
                    return double.NegativeInfinity;
                }
            }

            double level = At(upper, lower, 0.0, 0.0);
            if (level <= floor)
            {
                return level;
            }

            bool flat = true;
            for (int k = 0; k < Around && flat; k++)
            {
                flat = At(upper, lower, 1e-3 * Cos[k], 1e-3 * Sin[k]) >= level - 1e-9;
            }

            if (flat)
            {
                return level;
            }

            // Golden sections, one in the other: the slope along x, and for each the best slope along z.
            double lo = -Steepest, hi = Steepest;
            double p = hi - (Golden * (hi - lo)), q = lo + (Golden * (hi - lo)), fp = Least(upper, lower, p), fq = Least(upper, lower, q);
            for (int i = 0; i < Sections; i++)
            {
                if (fp <= fq)
                {
                    (hi, q, fq) = (q, p, fp);
                    p = hi - (Golden * (hi - lo));
                    fp = Least(upper, lower, p);
                }
                else
                {
                    (lo, p, fp) = (p, q, fq);
                    q = lo + (Golden * (hi - lo));
                    fq = Least(upper, lower, q);
                }
            }

            return Math.Min(fp, fq);
        }

        /// <summary>
        /// How far <paramref name="upper"/> would have to go sideways to clear <paramref name="lower"/> (cells): how much of it
        /// stands over it. 0 or less: beside it.
        /// </summary>
        public static double Bearing(in PhysicsSolid upper, in PhysicsSolid lower)
        {
            double least = double.MaxValue;
            double dx = lower._x - upper._x, dz = lower._z - upper._z, apart = Math.Sqrt((dx * dx) + (dz * dz));
            for (int k = apart > 1e-6 ? -1 : 0; k < Around; k++)
            {
                double x = k < 0 ? dx / apart : Cos[k], z = k < 0 ? dz / apart : Sin[k];
                least = Math.Min(least, upper.Reach(x, 0.0, z) + lower.Reach(-x, 0.0, -z));
            }

            return least;
        }

        private const int Around = 16, Sections = 26;

        private const double Steepest = 12.0, Golden = 0.6180339887498949;

        private static readonly double[] Cos = Ring(true), Sin = Ring(false);

        private static double[] Ring(bool cosine)
        {
            var values = new double[Around];
            for (int k = 0; k < Around; k++)
            {
                double a = 2.0 * Math.PI * k / Around;
                values[k] = cosine ? Math.Cos(a) : Math.Sin(a);
            }

            return values;
        }

        /// <summary>Whether <paramref name="lower"/> lies wholly past <paramref name="upper"/> along the level direction (x, z).</summary>
        private static bool Beside(in PhysicsSolid upper, in PhysicsSolid lower, double x, double z) =>
            upper.Reach(x, 0.0, z) + lower.Reach(-x, 0.0, -z) <= SideTouch;

        /// <summary>The height at which a plane of the slopes (p, q) parts the two.</summary>
        private static double At(in PhysicsSolid upper, in PhysicsSolid lower, double p, double q) => lower.Reach(p, 1.0, q) + upper.Reach(-p, -1.0, -q);

        private static double Least(in PhysicsSolid upper, in PhysicsSolid lower, double p)
        {
            double lo = -Steepest, hi = Steepest;
            double a = hi - (Golden * (hi - lo)), b = lo + (Golden * (hi - lo)), fa = At(upper, lower, p, a), fb = At(upper, lower, p, b);
            for (int i = 0; i < Sections; i++)
            {
                if (fa <= fb)
                {
                    (hi, b, fb) = (b, a, fa);
                    a = hi - (Golden * (hi - lo));
                    fa = At(upper, lower, p, a);
                }
                else
                {
                    (lo, a, fa) = (a, b, fb);
                    b = lo + (Golden * (hi - lo));
                    fb = At(upper, lower, p, b);
                }
            }

            return Math.Min(fa, fb);
        }
    }
}
