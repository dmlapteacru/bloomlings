// The physics slingshot's bodies: like the game, they need Jitter2 (BLOOMLINGS_PHYSICS3D); Unity compiles them to nothing.
#if BLOOMLINGS_PHYSICS3D
using System;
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
    /// the rolling resistance that stops a ball (<see cref="PhysicsItemSpec.Rolling"/>).
    /// </summary>
    internal static class PhysicsBodies
    {
        /// <summary>A body for a placed piece, its centre of mass in the item's frame (from its box's middle) in <paramref name="com"/>: the body turns about it.</summary>
        public static RigidBody Create(World world, PhysicsItemSpec spec, PhysicsPlacement place, IReadOnlyList<PhysicsPart> parts, out JVector com)
        {
            Weigh(spec, parts, out float mass, out com, out JSymmetricMatrix inertia);
            var solids = new List<RigidBodyShape>();
            foreach (PhysicsPart part in parts)
            {
                solids.Add(Collider(part, -com));
            }

            RigidBody body = world.CreateRigidBody();
            body.AddShapes(solids, MassInertiaUpdateMode.Preserve);
            body.SetMassInertia(inertia, mass);
            PhysicsRotation turn = place.Rotation;
            var orientation = new JQuaternion(turn.X, turn.Y, turn.Z, turn.W);
            body.Orientation = orientation;
            body.Position = new JVector(place.X, place.Y, place.Z) + JVector.Transform(com, orientation);
            body.Friction = spec.Friction;
            body.Restitution = spec.Restitution;
            body.BeginCollide += s_pair;
            return body;
        }

        // ---- Grip and bounce, by pair ----

        private static readonly Action<Arbiter> s_pair = Pair;

        /// <summary>
        /// Two bodies start to touch: their contact takes the pair's grip and bounce (the engine would take the larger of the two).
        /// Called for each of the two; the second time changes nothing.
        /// </summary>
        private static void Pair(Arbiter arbiter)
        {
            RigidBody a = arbiter.Body1, b = arbiter.Body2;
            ref ContactData data = ref arbiter.Handle.Data;
            float bounce = PhysicsItems.Between(a.Restitution, b.Restitution);
            data.Friction = PhysicsItems.Between(a.Friction, b.Friction);
            if (data.Restitution > bounce)
            {
                // The first touch's bounce is already worked out with the larger one.
                float share = bounce / data.Restitution;
                data.Contact0.Bias *= share;
                data.Contact1.Bias *= share;
                data.Contact2.Bias *= share;
                data.Contact3.Bias *= share;
                data.Restitution = bounce;
            }
        }

        // ---- Rolling resistance ----

        /// <summary>
        /// After each substep of the world: where round things touch, a turning force against their rolling on each other, as
        /// strong as they press times the sum of their lever arms (<see cref="PhysicsItemSpec.Rolling"/>), and never more than
        /// stops it. So a keg at rest in a pile holds like one with a chock under it, a struck ball rolls out over a cell or two,
        /// and a thing in the air spins on freely.
        /// </summary>
        public static void Roll(IReadOnlyList<PhysicsItem> items)
        {
            for (int i = 0; i < items.Count; i++)
            {
                RigidBody body = items[i].Body;
                if (!body.IsActive)
                {
                    continue;
                }

                foreach (Arbiter arbiter in body.Contacts)
                {
                    RigidBody other = arbiter.Body1 == body ? arbiter.Body2 : arbiter.Body1;
                    var its = other.Tag as PhysicsItem;
                    if (its != null && arbiter.Body1 != body)
                    {
                        // A pair of items is held once, from its first body.
                        continue;
                    }

                    float arm = items[i].Spec.Rolling + (its != null ? its.Spec.Rolling : 0f);
                    if (arm <= 0f)
                    {
                        continue;
                    }

                    ref ContactData data = ref arbiter.Handle.Data;
                    float press = 0f;
                    uint mask = data.UsageMask;
                    press += (mask & ContactData.MaskContact0) != 0 ? data.Contact0.Impulse : 0f;
                    press += (mask & ContactData.MaskContact1) != 0 ? data.Contact1.Impulse : 0f;
                    press += (mask & ContactData.MaskContact2) != 0 ? data.Contact2.Impulse : 0f;
                    press += (mask & ContactData.MaskContact3) != 0 ? data.Contact3.Impulse : 0f;
                    if (press <= 0f)
                    {
                        continue;
                    }

                    JVector spin = body.AngularVelocity - other.AngularVelocity;
                    float speed = spin.Length();
                    if (speed < 1e-6f)
                    {
                        continue;
                    }

                    // The turning impulse that would stop the spin between them, or the resistance's if that is less.
                    JVector axis = spin * (1f / speed);
                    bool dynamic = its != null;
                    float ease = JVector.Dot(axis, JVector.Transform(axis, body.Data.InverseInertiaWorld)) + (dynamic ? JVector.Dot(axis, JVector.Transform(axis, other.Data.InverseInertiaWorld)) : 0f);
                    float hold = Math.Min(arm * press, speed / ease);
                    body.AngularVelocity -= JVector.Transform(axis * hold, body.Data.InverseInertiaWorld);
                    if (dynamic)
                    {
                        other.AngularVelocity += JVector.Transform(axis * hold, other.Data.InverseInertiaWorld);
                    }
                }
            }
        }

        // ---- Weight ----

        /// <summary>The thin slices a solid's weight is summed over, from its foot to its top.</summary>
        private const int Slices = 48;

        /// <summary>
        /// An item's mass (its density over the volume of its solids), its centre of mass and its turning inertia about it, in its
        /// own frame: every solid through, but the body (part 0) of a hollow thing a shell with what is in it.
        /// </summary>
        public static void Weigh(PhysicsItemSpec spec, IReadOnlyList<PhysicsPart> parts, out float mass, out JVector com, out JSymmetricMatrix inertia)
        {
            double m = 0.0, mx = 0.0, my = 0.0, mz = 0.0;
            double xx = 0.0, yy = 0.0, zz = 0.0, xy = 0.0;
            float volume = 0f;
            for (int p = 0; p < parts.Count; p++)
            {
                PhysicsPart part = parts[p];
                volume += part.Volume;
                bool hollow = p == 0 && spec.Wall > 0f;
                double thick = part.Height / (double)Slices, cos = Math.Cos(part.Tilt), sin = Math.Sin(part.Tilt);
                double floor = (-part.Height / 2.0) + spec.Wall, brim = floor + ((part.Height - spec.Wall) * spec.Level);
                for (int i = 0; i < Slices; i++)
                {
                    double y = (-part.Height / 2.0) + ((i + 0.5) * thick);
                    Section(part, y, out double hx, out double hz, out bool round);
                    Add(hx, hz, 1.0);
                    if (hollow && y > floor)
                    {
                        // The hollow taken out, its contents put back.
                        Add(Math.Max(0.0, hx - spec.Wall), Math.Max(0.0, hz - spec.Wall), (y < brim ? spec.Fill : 0.0) - 1.0);
                    }

                    void Add(double a, double b, double density)
                    {
                        // The slice's weight, its middle in the item's frame, and its spread along its own two level axes and across.
                        double w = (round ? Math.PI : 4.0) * a * b * thick * density, spread = round ? 0.25 : 1.0 / 3.0;
                        double x = part.X - (sin * y), up = part.Y + (cos * y), z = part.Z;
                        double sa = w * a * a * spread, sb = w * b * b * spread, sy = w * thick * thick / 12.0;
                        m += w;
                        mx += w * x;
                        my += w * up;
                        mz += w * z;

                        // Second moments (the sum of w·x·x and so on): the inertia follows from them.
                        xx += (w * x * x) + (sa * cos * cos) + (sy * sin * sin);
                        yy += (w * up * up) + (sa * sin * sin) + (sy * cos * cos);
                        zz += (w * z * z) + sb;
                        xy += (w * x * up) + ((sa - sy) * sin * cos);
                    }
                }
            }

            mass = spec.Density * volume;
            double scale = mass / m;
            double cx = mx / m, cy = my / m, cz = mz / m;
            com = new JVector((float)cx, (float)cy, (float)cz);
            xx = scale * (xx - (m * cx * cx));
            yy = scale * (yy - (m * cy * cy));
            zz = scale * (zz - (m * cz * cz));
            xy = scale * (xy - (m * cx * cy));
            inertia = JSymmetricMatrix.Zero;
            inertia.M11 = (float)(yy + zz);
            inertia.M22 = (float)(xx + zz);
            inertia.M33 = (float)(xx + yy);
            inertia.M21 = (float)-xy;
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
}
#endif
