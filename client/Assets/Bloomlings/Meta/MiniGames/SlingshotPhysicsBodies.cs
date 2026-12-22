// The physics slingshot's bodies: like the game, they need Jitter2 (BLOOMLINGS_PHYSICS3D); Unity compiles them to nothing.
#if BLOOMLINGS_PHYSICS3D
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Jitter2;
using Jitter2.Collision;
using Jitter2.Collision.Shapes;
using Jitter2.Dynamics;
using Jitter2.LinearMath;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>
    /// How the slingshot's things become rigid bodies: a collider for each of an item's solids (<see cref="PhysicsVolumes.Parts"/>;
    /// the turned ones and the cut balls have exact shapes of their own, so a keg rolls on its belly and stands on its end), the
    /// weight where it lies in life (a hollow boot is all shell, a bottle heavy at its foot:
    /// <see cref="PhysicsItemSpec.Wall"/>), the grip and bounce of each pair of things (<see cref="PhysicsItems.Between"/>), and
    /// the rolling resistance that stops a ball (<see cref="PhysicsRolling"/>).
    /// </summary>
    internal static class PhysicsBodies
    {
        /// <summary>A body for a placed piece, its centre of mass in the item's frame (from its box's middle) in <paramref name="com"/>: the body turns about it; with <paramref name="play"/> beside its neighbours.</summary>
        public static RigidBody Create(World world, PhysicsItemSpec spec, PhysicsPlacement place, IReadOnlyList<PhysicsPart> parts, out JVector com, float play = Clearance)
        {
            (float mass, JVector middle, JSymmetricMatrix inertia) = s_weights.GetOrAdd((place.Kind, PhysicsItems.Of(place.Kind).Spans ? place.Span : 0f), _ =>
            {
                Weigh(spec, parts, out float m, out JVector c, out JSymmetricMatrix i);
                return (m, c, i);
            });
            com = middle;
            PhysicsRotation turn = place.Rotation;
            var orientation = new JQuaternion(turn.X, turn.Y, turn.Z, turn.W);
            JVector up = JVector.ConjugatedTransform(JVector.UnitY, orientation);
            var solids = new List<RigidBodyShape>();
            foreach (PhysicsPart part in parts)
            {
                solids.Add(Collider(Eased(part, up, play), -com));
            }

            RigidBody body = world.CreateRigidBody();
            body.AddShapes(solids, MassInertiaUpdateMode.Preserve);
            body.SetMassInertia(inertia, mass);
            body.Orientation = orientation;
            body.Position = new JVector(place.X, place.Y, place.Z) + JVector.Transform(com, orientation);
            body.Friction = spec.Friction;
            body.Restitution = spec.Restitution;
            body.BeginCollide += s_pair;
            return body;
        }

        /// <summary>
        /// The play a thing has beside its neighbours, all of it (cells: a page's pixel or two). A stage lays things side by side with nothing
        /// between them; bodies that fit so exactly wedge each other: with the jar under it gone, one stayed in the air between two pillars
        /// that leaned on it by a hair (after one shot in seventy on the building set's tables), as nothing in life does.
        /// </summary>
        public const float Clearance = 0.01f;

        /// <summary>
        /// A solid as it collides: as drawn, <paramref name="play"/> narrower across what is level as the thing was set down (its height
        /// stays, so every storey does). What touches in points or lines (a ball, what lies on its round side) keeps its size.
        /// </summary>
        private static PhysicsPart Eased(in PhysicsPart part, in JVector up, float play)
        {
            float x = Math.Abs(up.X), y = Math.Abs(up.Y), z = Math.Abs(up.Z);
            bool upright = y >= x && y >= z, box = part.Shape == PhysicsPartShape.Box;
            if (play <= 0f || part.Tilt != 0f || Math.Min(part.Width, part.Depth) < 20f * play
                || part.Shape == PhysicsPartShape.Sphere || part.Shape == PhysicsPartShape.Ellipsoid || !(upright || box))
            {
                return part;
            }

            float width = upright || z > x ? part.Width - play : part.Width, height = upright ? part.Height : part.Height - play, depth = upright || x >= z ? part.Depth - play : part.Depth;
            return new PhysicsPart(part.Shape, part.X, part.Y, part.Z, width, height, depth, part.Foot, part.Tilt, part.Profile);
        }

        /// <summary>Each kind's and size's weight, worked out once (a table has many of a kind, and is loaded anew for every table and trial).</summary>
        private static readonly ConcurrentDictionary<(PhysicsItemKind, float), (float, JVector, JSymmetricMatrix)> s_weights = new ConcurrentDictionary<(PhysicsItemKind, float), (float, JVector, JSymmetricMatrix)>();

        // ---- Grip and bounce, by pair ----

        private static readonly Action<Arbiter> s_pair = Pair;

        /// <summary>The contacts of a body made elsewhere (the acorn) take the pair's grip and bounce too.</summary>
        public static void Pairs(RigidBody body) => body.BeginCollide += s_pair;

        /// <summary>
        /// Two bodies start to touch: their contact takes the pair's grip and bounce (the engine would take the larger of the two).
        /// Called for each of the two; the second time changes nothing.
        /// </summary>
        private static void Pair(Arbiter arbiter)
        {
            RigidBody a = arbiter.Body1, b = arbiter.Body2;
            ref ContactData data = ref arbiter.Handle.Data;
            float bounce = a.Tag is PhysicsAcorn && b.Tag is PhysicsItem struck ? PhysicsItems.Rebound(struck.Spec.Material)
                : b.Tag is PhysicsAcorn && a.Tag is PhysicsItem hit ? PhysicsItems.Rebound(hit.Spec.Material) : PhysicsItems.Between(a.Restitution, b.Restitution);
            data.Friction = PhysicsItems.Between(a.Friction, b.Friction);
            if (data.Restitution != bounce)
            {
                // The first touch's bounce is already worked out with the larger one of the two.
                float share = data.Restitution > 0f ? bounce / data.Restitution : 0f;
                data.Contact0.Bias *= share;
                data.Contact1.Bias *= share;
                data.Contact2.Bias *= share;
                data.Contact3.Bias *= share;
                data.Restitution = bounce;
            }
        }

        // ---- Weight ----

        /// <summary>The thin slices a thing's weight is summed over from its foot to its top, and the lines across each slice.</summary>
        private const int Slices = 40, Lines = 40;

        /// <summary>
        /// An item's mass (its density over the volume of its solids), its centre of mass and its turning inertia about it, in its
        /// own frame. Where its weight lies is that of the whole thing: solids that run into each other (a boot's foot and its
        /// shaft) count once, and the hollow of a hollow one (<see cref="PhysicsItemSpec.Wall"/>, through as many of its solids as
        /// <see cref="PhysicsVolumes.Hollows"/> says) holds only what is in it. Thin tilted bars (a watering can's spout and
        /// handle) are added on their own.
        /// </summary>
        public static void Weigh(PhysicsItemSpec spec, IReadOnlyList<PhysicsPart> parts, out float mass, out JVector com, out JSymmetricMatrix inertia)
        {
            var sum = new Moments();
            var cuts = new List<double>();
            float volume = 0f;
            int hollows = spec.Wall > 0f ? PhysicsVolumes.Hollows(spec.Kind) : 0;
            double floor = double.PositiveInfinity, brim = floor, deep = 0.0;
            for (int p = 0; p < parts.Count; p++)
            {
                PhysicsPart part = parts[p];
                volume += part.Volume;
                if (part.Tilt != 0f)
                {
                    Bar(part, sum);
                    continue;
                }

                cuts.Add(part.Y - (part.Height / 2.0));
                cuts.Add(part.Y + (part.Height / 2.0));
                deep = Math.Max(deep, part.Depth / 2.0);
            }

            if (hollows > 0)
            {
                PhysicsPart last = parts[hollows - 1];
                floor = parts[0].Y - (parts[0].Height / 2.0) + spec.Wall;
                brim = floor + ((last.Y + (last.Height / 2.0) - floor) * spec.Level);
                cuts.Add(floor);
                cuts.Add(brim);
            }

            // The slices never straddle a solid's end, so each is one section through and through.
            cuts.Sort();
            double slice = (cuts[cuts.Count - 1] - cuts[0]) / Slices;
            Span<double> from = stackalloc double[parts.Count], to = stackalloc double[parts.Count];
            Span<double> solidFrom = stackalloc double[parts.Count], solidTo = stackalloc double[parts.Count];
            for (int c = 0; c + 1 < cuts.Count; c++)
            {
                int count = (int)Math.Ceiling(((cuts[c + 1] - cuts[c]) / slice) - 1e-6);
                double thick = count > 0 ? (cuts[c + 1] - cuts[c]) / count : 0.0;
                for (int i = 0; i < count; i++)
                {
                    double y = cuts[c] + ((i + 0.5) * thick);
                    bool hollow = y > floor;
                    double held = y < brim ? spec.Fill : 0.0;
                    for (int k = 0; k < Lines; k++)
                    {
                        // Lines along x, closer together toward the front and the back, where a round narrows fast.
                        double a = Math.PI * (k + 0.5) / Lines, z = -deep * Math.Cos(a), wide = deep * Math.Sin(a) * Math.PI / Lines;

                        // Everything the line runs through, then the hollow of it not taken up by its other solids, less what is in it.
                        int n = Crossed(parts, 0, parts.Count, 0.0, y, z, from, to);
                        for (int e = 0; e < n; e++)
                        {
                            sum.Line(from[e], to[e], y, z, thick * wide, 1.0);
                        }

                        if (!hollow)
                        {
                            continue;
                        }

                        n = Crossed(parts, 0, hollows, spec.Wall, y, z, from, to);
                        int solids = Crossed(parts, hollows, parts.Count, 0.0, y, z, solidFrom, solidTo);
                        for (int e = 0; e < n; e++)
                        {
                            double at = from[e];
                            for (int q = 0; q < solids && at < to[e]; q++)
                            {
                                sum.Line(at, Math.Min(to[e], solidFrom[q]), y, z, thick * wide, held - 1.0);
                                at = Math.Max(at, solidTo[q]);
                            }

                            sum.Line(at, to[e], y, z, thick * wide, held - 1.0);
                        }
                    }
                }
            }

            mass = spec.Density * volume;
            double m = sum.M, scale = mass / m;
            double cx = sum.X / m, cy = sum.Y / m, cz = sum.Z / m;
            com = new JVector((float)cx, (float)cy, (float)cz);
            double xx = scale * (sum.XX - (m * cx * cx)), yy = scale * (sum.YY - (m * cy * cy)), zz = scale * (sum.ZZ - (m * cz * cz)), xy = scale * (sum.XY - (m * cx * cy));
            inertia = JSymmetricMatrix.Zero;
            inertia.M11 = (float)(yy + zz);
            inertia.M22 = (float)(xx + zz);
            inertia.M33 = (float)(xx + yy);
            inertia.M21 = (float)-xy;
        }

        /// <summary>
        /// The stretches of the line along x at (<paramref name="y"/>, <paramref name="z"/>) inside any of the upright parts from
        /// <paramref name="first"/> to before <paramref name="end"/>, each drawn in by <paramref name="wall"/>: joined where they
        /// meet, from left to right, their count returned.
        /// </summary>
        private static int Crossed(IReadOnlyList<PhysicsPart> parts, int first, int end, double wall, double y, double z, Span<double> from, Span<double> to)
        {
            int n = 0;
            for (int p = first; p < end; p++)
            {
                PhysicsPart part = parts[p];
                double up = y - part.Y;
                if (part.Tilt != 0f || Math.Abs(up) > part.Height / 2.0)
                {
                    continue;
                }

                Section(part, up, out double hx, out double hz, out bool round);
                hx -= wall;
                hz -= wall;
                double off = Math.Abs(z - part.Z);
                if (hx <= 0.0 || hz <= 0.0 || off >= hz)
                {
                    continue;
                }

                double half = round ? hx * Math.Sqrt(1.0 - (off * off / (hz * hz))) : hx, left = part.X - half, right = part.X + half;

                // Into its place, taking in what it touches.
                int keep = 0;
                for (int i = 0; i < n; i++)
                {
                    if (from[i] <= right && to[i] >= left)
                    {
                        left = Math.Min(left, from[i]);
                        right = Math.Max(right, to[i]);
                    }
                    else
                    {
                        (from[keep], to[keep]) = (from[i], to[i]);
                        keep++;
                    }
                }

                n = keep;
                while (keep > 0 && from[keep - 1] > left)
                {
                    (from[keep], to[keep]) = (from[keep - 1], to[keep - 1]);
                    keep--;
                }

                (from[keep], to[keep]) = (left, right);
                n++;
            }

            return n;
        }

        /// <summary>A tilted solid through and through, in slices across its own axis.</summary>
        private static void Bar(in PhysicsPart part, Moments sum)
        {
            double thick = part.Height / (double)Slices, cos = Math.Cos(part.Tilt), sin = Math.Sin(part.Tilt);
            for (int i = 0; i < Slices; i++)
            {
                double y = (-part.Height / 2.0) + ((i + 0.5) * thick);
                Section(part, y, out double a, out double b, out bool round);

                // The slice's weight, its middle in the item's frame, and its spread along its own two level axes and across.
                double w = (round ? Math.PI : 4.0) * a * b * thick, spread = round ? 0.25 : 1.0 / 3.0;
                double x = part.X - (sin * y), up = part.Y + (cos * y);
                double sa = w * a * a * spread, sb = w * b * b * spread, sy = w * thick * thick / 12.0;
                sum.Add(w, x, up, part.Z, (sa * cos * cos) + (sy * sin * sin), (sa * sin * sin) + (sy * cos * cos), sb, (sa - sy) * sin * cos);
            }
        }

        /// <summary>Weight, first and second moments (the sums of w, w·x, w·x·x and so on), summed bit by bit.</summary>
        private sealed class Moments
        {
            public double M, X, Y, Z, XX, YY, ZZ, XY;

            /// <summary>A bit of weight <paramref name="w"/> at (x, y, z) with its own spread about its middle.</summary>
            public void Add(double w, double x, double y, double z, double sx, double sy, double sz, double sxy)
            {
                M += w;
                X += w * x;
                Y += w * y;
                Z += w * z;
                XX += (w * x * x) + sx;
                YY += (w * y * y) + sy;
                ZZ += (w * z * z) + sz;
                XY += (w * x * y) + sxy;
            }

            /// <summary>A stretch along x of the section <paramref name="area"/>; nothing when it is empty.</summary>
            public void Line(double from, double to, double y, double z, double area, double density)
            {
                double length = to - from;
                if (length > 0.0)
                {
                    double w = length * area * density;
                    Add(w, (from + to) / 2.0, y, z, w * length * length / 12.0, 0.0, 0.0, 0.0);
                }
            }
        }

        /// <summary>A solid's level section at a height in its frame: its half sizes along x and z, a round or a box.</summary>
        private static void Section(in PhysicsPart part, double y, out double hx, out double hz, out bool round)
        {
            hx = part.Width / 2.0;
            hz = part.Depth / 2.0;
            round = true;
            double t = 2.0 * y / part.Height;
            switch (part.Shape)
            {
                case PhysicsPartShape.Box:
                    round = false;
                    break;
                case PhysicsPartShape.Roof:
                    round = false;
                    hx *= (1.0 - t) / 2.0;
                    break;
                case PhysicsPartShape.Frustum:
                    hx = hz = hx * (part.Foot + ((1.0 - part.Foot) * (t + 1.0) / 2.0));
                    break;
                case PhysicsPartShape.Turned:
                    hx = hz = hx * part.Profile!.At((float)t);
                    break;
                case PhysicsPartShape.Sphere:
                case PhysicsPartShape.Ellipsoid:
                {
                    double share = Math.Sqrt(Math.Max(0.0, 1.0 - (t * t * part.Foot * part.Foot)));
                    hx *= share;
                    hz *= share;
                    break;
                }
            }
        }

        // ---- Colliders ----

        /// <summary>One solid of an item as a collider, moved by <paramref name="shift"/> (the item's frame round its centre of mass).</summary>
        public static RigidBodyShape Collider(in PhysicsPart part, JVector shift)
        {
            float r = part.Width / 2f, h = part.Height / 2f;
            RigidBodyShape shape;
            switch (part.Shape)
            {
                case PhysicsPartShape.Cylinder:
                    shape = new CylinderShape(part.Height, r);
                    break;
                case PhysicsPartShape.Sphere:
                    shape = new SphereShape(r);
                    break;
                case PhysicsPartShape.Ellipsoid:
                    shape = new CutBallShape(r, h, part.Depth / 2f, part.Foot);
                    break;
                case PhysicsPartShape.Frustum:
                    shape = new TurnedShape(new[] { r * part.Foot, r }, new[] { -h, h });
                    break;
                case PhysicsPartShape.Turned:
                {
                    PhysicsProfile profile = part.Profile!;
                    var rings = new float[profile.Count];
                    var heights = new float[profile.Count];
                    for (int i = 0; i < rings.Length; i++)
                    {
                        rings[i] = r * profile.Radius(i);
                        heights[i] = h * profile.Y(i);
                    }

                    shape = new TurnedShape(rings, heights);
                    break;
                }

                case PhysicsPartShape.Roof:
                {
                    float d = part.Depth / 2f;
                    shape = new PointCloudShape((IEnumerable<JVector>)new[]
                    {
                        new JVector(-r, -h, -d), new JVector(r, -h, -d), new JVector(0f, h, -d),
                        new JVector(-r, -h, d), new JVector(r, -h, d), new JVector(0f, h, d),
                    });
                    break;
                }

                default:
                    shape = new BoxShape(part.Width, part.Height, part.Depth);
                    break;
            }

            return new TransformedShape(shape, new JVector(part.X, part.Y, part.Z) + shift, part.Tilt != 0f ? JMatrix.CreateRotationZ(part.Tilt) : JMatrix.Identity);
        }

        /// <summary>
        /// How deep two items stand in each other (cells; 0: apart or just touching): the deepest of their solids' overlaps, as the
        /// physics finds them (the tests of the stages' placing).
        /// </summary>
        public static float Overlap(PhysicsItem a, PhysicsItem b)
        {
            float deepest = 0f;
            foreach (RigidBodyShape one in a.Body.Shapes)
            {
                foreach (RigidBodyShape two in b.Body.Shapes)
                {
                    if (NarrowPhase.MprEpa(one, two, a.Body.Orientation, b.Body.Orientation, a.Body.Position, b.Body.Position, out _, out _, out _, out float depth))
                    {
                        deepest = Math.Max(deepest, depth);
                    }
                }
            }

            return deepest;
        }

        /// <summary>The eight points a flat round face gives the engine to rest on (their cosines and sines).</summary>
        private static readonly float[] s_cos = Rim(true), s_sin = Rim(false);

        private static float[] Rim(bool cosine)
        {
            var values = new float[ISupportFeature.MaxVertices];
            for (int i = 0; i < values.Length; i++)
            {
                double a = 2.0 * Math.PI * i / values.Length;
                values[i] = (float)(cosine ? Math.Cos(a) : Math.Sin(a));
            }

            return values;
        }

        /// <summary>
        /// A convex body of revolution about y, exactly by its half outline (rings from the foot up): it rests on its flat ends, on
        /// the straight stretch of its side as a line, else on a point.
        /// </summary>
        private sealed class TurnedShape : RigidBodyShape
        {
            private readonly float[] _r, _y;

            public TurnedShape(float[] rings, float[] heights)
            {
                _r = rings;
                _y = heights;
                UpdateWorldBoundingBox();
            }

            public override void GetCenter(out JVector point) => point = JVector.Zero;

            public override void SupportMap(in JVector direction, out JVector result)
            {
                float level = MathF.Sqrt((direction.X * direction.X) + (direction.Z * direction.Z));
                Out(Farthest(level, direction.Y), direction, level, out result);
            }

            private int Farthest(float level, float up)
            {
                int best = 0;
                float most = (_r[0] * level) + (_y[0] * up);
                for (int i = 1; i < _r.Length; i++)
                {
                    float reach = (_r[i] * level) + (_y[i] * up);
                    if (reach > most)
                    {
                        most = reach;
                        best = i;
                    }
                }

                return best;
            }

            private void Out(int ring, in JVector direction, float level, out JVector point)
            {
                float share = level > 0f ? _r[ring] / level : 0f;
                point = new JVector(direction.X * share, _y[ring], direction.Z * share);
            }

            public override int SupportFeature(in JVector direction, float tolerance, Span<JVector> vertices)
            {
                float level = MathF.Sqrt((direction.X * direction.X) + (direction.Z * direction.Z)), length = direction.Length();
                if (level < tolerance * length)
                {
                    int end = direction.Y > 0f ? _r.Length - 1 : 0;
                    for (int i = 0; i < s_cos.Length; i++)
                    {
                        vertices[i] = new JVector(_r[end] * s_cos[i], _y[end], _r[end] * s_sin[i]);
                    }

                    return s_cos.Length;
                }

                int best = Farthest(level, direction.Y);
                for (int from = Math.Max(0, best - 1); from <= best && from + 1 < _r.Length; from++)
                {
                    // Along the side between two rings: how far the direction leans off its square.
                    float dr = _r[from + 1] - _r[from], dy = _y[from + 1] - _y[from];
                    if (MathF.Abs((level * dr) + (direction.Y * dy)) < tolerance * length * MathF.Sqrt((dr * dr) + (dy * dy)))
                    {
                        Out(from, direction, level, out vertices[0]);
                        Out(from + 1, direction, level, out vertices[1]);
                        return 2;
                    }
                }

                Out(best, direction, level, out vertices[0]);
                return 1;
            }
        }

        /// <summary>
        /// A squashed ball cut flat at its foot and top (<see cref="PhysicsPartShape.Ellipsoid"/>), exactly: it rolls on its round side
        /// and rests on its flats.
        /// </summary>
        private sealed class CutBallShape : RigidBodyShape
        {
            private readonly float _x, _y, _z, _whole, _flat;

            /// <param name="cut">The height left as a share of the whole ball's (1: a whole one).</param>
            public CutBallShape(float x, float y, float z, float cut)
            {
                (_x, _y, _z) = (x, y, z);
                _whole = y / cut;
                _flat = MathF.Sqrt(MathF.Max(0f, 1f - (cut * cut)));
                UpdateWorldBoundingBox();
            }

            public override void GetCenter(out JVector point) => point = JVector.Zero;

            public override void SupportMap(in JVector direction, out JVector result)
            {
                float x = _x * direction.X, y = _whole * direction.Y, z = _z * direction.Z;
                float length = MathF.Sqrt((x * x) + (y * y) + (z * z));
                if (length <= 0f)
                {
                    result = new JVector(0f, _y, 0f);
                    return;
                }

                float up = _whole * y / length;
                if (MathF.Abs(up) <= _y)
                {
                    result = new JVector(_x * x / length, up, _z * z / length);
                    return;
                }

                // Past the flat's rim.
                float level = MathF.Sqrt((x * x) + (z * z)), share = level > 0f ? _flat / level : 0f;
                result = new JVector(_x * x * share, y > 0f ? _y : -_y, _z * z * share);
            }

            public override int SupportFeature(in JVector direction, float tolerance, Span<JVector> vertices)
            {
                float level = MathF.Sqrt((direction.X * direction.X) + (direction.Z * direction.Z));
                if (_flat > 0.05f && level < tolerance * direction.Length())
                {
                    float y = direction.Y > 0f ? _y : -_y;
                    for (int i = 0; i < s_cos.Length; i++)
                    {
                        vertices[i] = new JVector(_x * _flat * s_cos[i], y, _z * _flat * s_sin[i]);
                    }

                    return s_cos.Length;
                }

                SupportMap(direction, out vertices[0]);
                return 1;
            }
        }
    }

    /// <summary>
    /// Rolling resistance: where round things touch, a turning force against their rolling on each other, as strong as they press
    /// times the sum of their lever arms (<see cref="PhysicsItem.Arm"/>), and never more than stops it. So a keg at rest in a
    /// pile holds like one with a chock under it, a struck ball rolls out over a cell or two, and a thing in the air spins on freely.
    /// <para>
    /// It is worked out after each substep of the world and what it took is given again before the next one, as the engine does
    /// with its own contacts: a thing on a slope is then held by a steady force. Only braking it afterwards, substep by substep,
    /// would let gravity turn it a hair each time, and a pile at rest would creep for ever.
    /// </para>
    /// </summary>
    internal sealed class PhysicsRolling
    {
        private readonly IReadOnlyList<PhysicsItem> _items;
        private readonly IReadOnlyList<PhysicsAcorn>? _acorns;

        /// <summary>The shot's acorn while it is in the world: it rolls to a stop as the items do.</summary>
        public PhysicsAcorn? Acorn { get; set; }

        /// <summary>A body's lever arm: an item's or the acorn's own, 0 for the table's.</summary>
        private static float ArmOf(RigidBody body) => body.Tag is PhysicsItem item ? item.Arm : body.Tag is PhysicsAcorn ? SlingshotPhysicsGame.AcornArm : 0f;

        private Dictionary<ArbiterKey, JVector> _held = new Dictionary<ArbiterKey, JVector>(), _next = new Dictionary<ArbiterKey, JVector>();

        /// <param name="items">The things of the world.</param>
        /// <param name="acorns">Its acorns, when it may hold more than the shot's one (the ground's).</param>
        public PhysicsRolling(IReadOnlyList<PhysicsItem> items, IReadOnlyList<PhysicsAcorn>? acorns = null)
        {
            _items = items;
            _acorns = acorns;
        }

        private int Count => _items.Count + (_acorns?.Count ?? (Acorn != null ? 1 : 0));

        private RigidBody? BodyAt(int i) => i < _items.Count ? _items[i].Body : _acorns != null ? _acorns[i - _items.Count].Body : Acorn!.Body;

        /// <summary>Its hooks round a world's substeps.</summary>
        public void Join(World world)
        {
            _held.Clear();
            world.PreSubStep += _ => Pass(false);
            world.PostSubStep += _ => Pass(true);
        }

        private void Pass(bool after)
        {
            if (!after && _held.Count == 0)
            {
                return;
            }

            for (int i = 0; i < Count; i++)
            {
                if (BodyAt(i) is not { } body)
                {
                    continue;
                }

                bool awake = body.IsActive;
                if (!awake && !after)
                {
                    continue;
                }

                foreach (Arbiter arbiter in body.Contacts)
                {
                    RigidBody other = arbiter.Body1 == body ? arbiter.Body2 : arbiter.Body1;
                    bool its = other.Tag is PhysicsItem || other.Tag is PhysicsAcorn;
                    if (its && arbiter.Body1 != body)
                    {
                        // A pair of items is held once, from its first body.
                        continue;
                    }

                    float arm = ArmOf(body) + ArmOf(other);
                    if (arm <= 0f)
                    {
                        continue;
                    }

                    ref ContactData data = ref arbiter.Handle.Data;
                    bool holds = _held.TryGetValue(data.Key, out JVector held);
                    if (!awake)
                    {
                        // Asleep it leans on what holds it: it wakes to the same forces.
                        if (holds)
                        {
                            _next[data.Key] = held;
                        }

                        continue;
                    }

                    if (!after)
                    {
                        Turn(body, its ? other : null, held);
                        continue;
                    }

                    float most = arm * Press(ref data);
                    JVector spin = body.AngularVelocity - other.AngularVelocity;
                    float speed = spin.Length();
                    JVector hold = held;
                    if (speed > 1e-7f)
                    {
                        // The turning impulse that would stop the spin left between them.
                        JVector axis = spin * (1f / speed);
                        float ease = JVector.Dot(axis, JVector.Transform(axis, body.Data.InverseInertiaWorld))
                            + (its ? JVector.Dot(axis, JVector.Transform(axis, other.Data.InverseInertiaWorld)) : 0f);
                        hold -= axis * (speed / ease);
                    }

                    // No more than the resistance has.
                    float length = hold.Length();
                    hold = length > most ? hold * (most / length) : hold;
                    Turn(body, its ? other : null, hold - held);
                    if (most > 0f)
                    {
                        _next[data.Key] = hold;
                    }
                }
            }

            if (after)
            {
                (_held, _next) = (_next, _held);
                _next.Clear();
            }
        }

        /// <summary>How hard a contact presses (its points' impulses in the last substep).</summary>
        private static float Press(ref ContactData data)
        {
            uint mask = data.UsageMask;
            float press = (mask & ContactData.MaskContact0) != 0 ? data.Contact0.Impulse : 0f;
            press += (mask & ContactData.MaskContact1) != 0 ? data.Contact1.Impulse : 0f;
            press += (mask & ContactData.MaskContact2) != 0 ? data.Contact2.Impulse : 0f;
            press += (mask & ContactData.MaskContact3) != 0 ? data.Contact3.Impulse : 0f;
            return Math.Max(0f, press);
        }

        /// <summary>A turning impulse on a body, and against it on the other (null: the table, which never turns).</summary>
        private static void Turn(RigidBody body, RigidBody? other, JVector impulse)
        {
            body.AngularVelocity += JVector.Transform(impulse, body.Data.InverseInertiaWorld);
            if (other != null)
            {
                other.AngularVelocity -= JVector.Transform(impulse, other.Data.InverseInertiaWorld);
            }
        }
    }
}
#endif
