// The physics slingshot's acorn: like the game, it needs Jitter2 (BLOOMLINGS_PHYSICS3D); Unity compiles it to nothing.
#if BLOOMLINGS_PHYSICS3D
using System;
using System.Collections.Generic;
using Jitter2.Collision;
using Jitter2.Collision.Shapes;
using Jitter2.Dynamics;
using Jitter2.LinearMath;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>
    /// The shot's acorn once it has struck: a ball of <see cref="SlingshotPhysicsGame.AcornRadius"/> in the world, where it is, how
    /// it is turned and how it moves (world cells, <see cref="PhysicsView"/>). The page draws it at its pose, among the items.
    /// It is no item: it is never counted, and it is gone before the shot ends.
    /// </summary>
    public sealed class PhysicsAcorn
    {
        internal PhysicsAcorn(RigidBody body, float at)
        {
            Body = body;
            At = at;
            Still.Reset(body);
        }

        /// <summary>When it struck (the game's clock).</summary>
        public float At { get; }

        /// <summary>Its middle.</summary>
        public float X => Body.Position.X;

        public float Y => Body.Position.Y;

        public float Z => Body.Position.Z;

        /// <summary>Its turn: upright (its stem up) at the strike, tumbling on from there.</summary>
        public PhysicsRotation Rotation
        {
            get
            {
                JQuaternion q = Body.Orientation;
                return new PhysicsRotation(q.X, q.Y, q.Z, q.W);
            }
        }

        /// <summary>Its velocity, cells a second.</summary>
        public float Vx => Body.Velocity.X;

        public float Vy => Body.Velocity.Y;

        public float Vz => Body.Velocity.Z;

        public float Speed => Body.Velocity.Length();

        internal RigidBody Body { get; }

        internal PhysicsStill Still;
    }

    /// <summary>
    /// Something the acorn touched during a shot, hard enough to see: where, when, how hard (the closing speed, cells a second), and
    /// what it was (null: the table), for the page's dust and glints.
    /// </summary>
    public readonly struct PhysicsTouch
    {
        public PhysicsTouch(float x, float y, float z, float strength, PhysicsItemKind? kind, float at)
        {
            X = x;
            Y = y;
            Z = z;
            Strength = strength;
            Kind = kind;
            At = at;
        }

        public float X { get; }

        public float Y { get; }

        public float Z { get; }

        public float Strength { get; }

        public PhysicsItemKind? Kind { get; }

        public float At { get; }
    }

    /// <summary>
    /// How long a body has stood still: neither its middle nor its turn has left where they were that many steps ago by more than
    /// <see cref="SlingshotPhysicsGame.StillMove"/>.
    /// </summary>
    internal struct PhysicsStill
    {
        private JVector _at;
        private JQuaternion _turn;

        public int Steps { get; private set; }

        /// <summary>After each step of a shot: one more step still, or a new place to stand still from. Asleep is still.</summary>
        public void Track(RigidBody body)
        {
            const float move = SlingshotPhysicsGame.StillMove * SlingshotPhysicsGame.StillMove;
            if (!body.IsActive || ((body.Position - _at).LengthSquared() <= move && TurnSquared(body.Orientation, _turn) <= move))
            {
                Steps++;
                return;
            }

            Reset(body);
        }

        /// <summary>It counts as moving from here on, until it has stood still again.</summary>
        public void Reset(RigidBody body)
        {
            Steps = 0;
            _at = body.Position;
            _turn = body.Orientation;
        }

        /// <summary>The angle between two turns, squared (small ones, which a dot product would lose in rounding).</summary>
        private static float TurnSquared(JQuaternion a, JQuaternion b)
        {
            float dot = (a.X * b.X) + (a.Y * b.Y) + (a.Z * b.Z) + (a.W * b.W), s = dot < 0f ? -1f : 1f;
            float x = a.X - (s * b.X), y = a.Y - (s * b.Y), z = a.Z - (s * b.Z), w = a.W - (s * b.W);
            return 4f * ((x * x) + (y * y) + (z * z) + (w * w));
        }
    }

    public sealed partial class SlingshotPhysicsGame
    {
        // ---- The acorn as a body ----

        /// <summary>
        /// The acorn's radius where it strikes (cells) and its mass: a heavy slingshot stone, four fifths of a crate
        /// (0.75), so it springs back off a post or a boulder, shoves a keg along and a can or a cup out of its way.
        /// </summary>
        public const float AcornRadius = 0.15f, AcornMass = 0.6f;

        /// <summary>
        /// How fast it strikes (cells a second; the page's flight goes in at about 17, so it does not jump there), level into the scene
        /// but for this much of a dip, and its tumble in flight and at the strike (radians a second), head over heels.
        /// </summary>
        public const float StrikeSpeed = 18f, AcornDip = 0.08f, AcornSpin = 14f;

        /// <summary>
        /// What breaks takes the acorn's way by this share of what a dead stop between them would (a small jar an eighth of it, a
        /// large one two fifths): the rest carries it on into what stood behind. No more than <see cref="AcornPops"/> things
        /// break on the acorn itself in one shot; past the first it breaks what pops from <see cref="PopFrom"/> cells a second
        /// and what cracks from <see cref="CrackFrom"/>.
        /// </summary>
        public const float PopShare = 0.6f, PopFrom = 3f, CrackFrom = 4.5f;

        public const int AcornPops = 3;

        /// <summary>
        /// The fastest a blow sets a thing going (cells a second; the acorn loses the rest: a dent): one of a pack, which has the
        /// others to shove along, and one that stands alone, which slides or tips off the back from the table's middle and never
        /// shoots away (at 3.5 what lay in front took two shots, and a table's end was a chore); the fastest anything goes along
        /// the table (what is squeezed out of a pile would shoot off); and how fast it may rise, whatever levered it: a hand's
        /// breadth, no hop (the owner's word of 2026-12-14: "it jumps").
        /// </summary>
        public const float MostShove = 8f, AloneShove = 5f, MostSpeed = 9f, MostRise = 1.6f;

        /// <summary>
        /// The lowest a blow lands on what it strikes, as a share of its middle's height (lower down it would kick the foot away and
        /// spin the thing on the spot), and how much of its way off the middle sideways counts.
        /// </summary>
        public const float LowSpot = 0.75f, SideArm = 0.2f;

        /// <summary>
        /// A blow jolts loose what it strikes and what that knocks on: for this long they grip by this share of their grip, so a
        /// packed row is shoved however much stands on it; a knock from this fast (cells a second) passes the jolt on. What stands
        /// alone keeps its grip: its foot holds while its top goes over.
        /// </summary>
        public const float JoltSeconds = 0.5f, JoltGrip = 0.05f, JoltFrom = 0.6f;

        /// <summary>How the acorn springs up off what throws it back (a share of its speed, off the hardest stone).</summary>
        private const float Rise = 0.16f;

        /// <summary>
        /// Its own grip and bounce, and its rolling resistance (a share of its radius): an acorn is no marble, it rolls a cell or two
        /// and lies.
        /// </summary>
        private const float AcornFriction = 0.5f, AcornBounce = 0.3f, AcornRolling = 0.3f;

        /// <summary>The lever arm of its rolling resistance (cells).</summary>
        internal const float AcornArm = AcornRolling * AcornRadius;

        /// <summary>It vanishes with a puff once it has lain still this long, or this long after the strike whatever it does.</summary>
        public const float AcornRest = 0.35f, AcornSeconds = 4f;

        /// <summary>Slower than this toward a thing, the engine's own contacts carry on (cells a second); from this fast a touch is seen on the page.</summary>
        private const float AcornFast = 1.2f, TouchFrom = 2f, LandFrom = 1.5f;

        /// <summary>
        /// The farthest before what it strikes the acorn's flight may end (cells along the viewer's line; seen through a slit far
        /// in front of it, it pushes in between what stands there).
        /// </summary>
        private const float MostLead = 0.75f;

        /// <summary>The most things the acorn meets in one step.</summary>
        private const int Meetings = 6;

        private readonly List<PhysicsTouch> _touches = new List<PhysicsTouch>();
        private readonly List<PhysicsItem> _met = new List<PhysicsItem>();
        private JVector _acornFrom, _targetNormal;
        private int _acornPops, _acornSteps, _acornTouched;

        /// <summary>The acorn as a body from the strike until it is gone; null before the strike and after.</summary>
        public PhysicsAcorn? Acorn { get; private set; }

        /// <summary>Where the acorn's middle is when it strikes (the end of the page's flight), for the current or last shot.</summary>
        public (float X, float Y, float Z) AcornFrom => (_acornFrom.X, _acornFrom.Y, _acornFrom.Z);

        /// <summary>Where and when the acorn came to rest or landed and vanished (the page's small puff); null while it goes, or when it flew off.</summary>
        public (float X, float Y, float Z, float At)? AcornPuff { get; private set; }

        /// <summary>What the acorn touched hard in the current or last shot, in time order.</summary>
        public IReadOnlyList<PhysicsTouch> Touches => _touches;

        /// <summary>The way the acorn goes at the strike: level into the scene (dipping a little), sideways as the aim is from the pouch.</summary>
        private static JVector AcornWay(in JVector to)
        {
            JVector level = JVector.Normalize(new JVector(to.X - PouchX, 0f, to.Z - PouchZ));
            return JVector.Normalize(new JVector(level.X, -AcornDip, level.Z));
        }

        /// <summary>
        /// How the acorn is turned <paramref name="before"/> seconds before it strikes, tumbling as it does then: the page's flight
        /// ends upright, as the body starts.
        /// </summary>
        public PhysicsRotation AcornTurn(float before)
        {
            JVector way = AcornWay(_acornFrom);
            return PhysicsRotation.About(way.Z, 0f, -way.X, -AcornSpin * before);
        }

        /// <summary>The acorn becomes a body where its flight ends, touching what it strikes, and strikes it.</summary>
        private void ReleaseAcorn(PhysicsItem? struck)
        {
            RigidBody body = _world.CreateRigidBody();
            body.AddShape(new SphereShape(AcornRadius), MassInertiaUpdateMode.Preserve);
            float turn = 0.4f * AcornMass * AcornRadius * AcornRadius;
            body.SetMassInertia(new JSymmetricMatrix { M11 = turn, M22 = turn, M33 = turn }, AcornMass);
            body.Position = _acornFrom;
            JVector way = AcornWay(_acornFrom);
            body.Velocity = way * StrikeSpeed;
            body.AngularVelocity = new JVector(way.Z, 0f, -way.X) * AcornSpin;
            body.Friction = AcornFriction;
            body.Restitution = AcornBounce;
            body.Damping = (PerStep(LinearDamping), PerStep(AngularDamping));
            body.DeactivationVelocity = (SleepSpeed, SleepSpeed);
            PhysicsBodies.Pairs(body);
            var acorn = new PhysicsAcorn(body, Time);
            body.Tag = acorn;
            Acorn = acorn;
            _rolling.Acorn = acorn;
            _acornPops = 0;
            _acornSteps = 0;
            _acornTouched = -1;
            _met.Clear();
            if (struck != null)
            {
                // The world has not moved yet when the acorn first goes on: one blow, not two.
                _met.Add(struck);
                Meet(struck, _targetPoint, _targetNormal, true);
                ApplyPending();
            }
        }

        /// <summary>
        /// Where the acorn, its middle on the viewer's line through (<paramref name="u"/>, <paramref name="v"/>), first touches an
        /// item: its middle there and how far along the line; null: it touches nothing. A shot at nothing (through a gap narrower
        /// than the acorn, close by a thing's edge) goes on from there as a body, and so does one at something among others, which
        /// would stick in them at the very point tapped.
        /// </summary>
        private (JVector Middle, float Along)? Brushed(float u, float v)
        {
            (float ox, float oy, float oz) = PhysicsView.Unproject(u, v, -RayStart);
            (float dx, float dy, float dz) = PhysicsView.Direction;
            JVector origin = new JVector(ox, oy, oz), way = new JVector(dx, dy, dz);
            var ball = new SphereShape(AcornRadius);
            float first = float.MaxValue;
            foreach (PhysicsItem item in _items)
            {
                foreach (RigidBodyShape shape in item.Body.Shapes)
                {
                    if (NarrowPhase.Sweep(ball, shape, JQuaternion.Identity, item.Body.Orientation, origin, item.Body.Position, way, JVector.Zero, out _, out _, out _, out float at)
                        && at < first && at <= RayReach && Grazes(shape, origin + (way * at)))
                    {
                        first = at;
                    }
                }
            }

            return first < float.MaxValue ? (origin + (way * (first - RayPad)), first - RayPad) : null;
        }

        /// <summary>Whether the acorn with its middle at <paramref name="at"/> touches a solid (a sweep may give up on one far off, as a cast does).</summary>
        private static bool Grazes(RigidBodyShape shape, JVector at) =>
            !NarrowPhase.Distance(new PointSupport(), shape, JQuaternion.Identity, shape.RigidBody.Orientation, at, shape.RigidBody.Position, out _, out _, out _, out float away) || away <= AcornRadius + (2f * RayPad);

        /// <summary>
        /// Before each step of the world: what the acorn meets on its way in the step, one after another, each dealt with by
        /// <see cref="Meet"/> (swept, so a fast acorn passes through nothing).
        /// </summary>
        private void MoveAcorn()
        {
            if (Acorn is not { } acorn)
            {
                return;
            }

            RigidBody body = acorn.Body;
            if (_acornSteps > 0)
            {
                _met.Clear();
            }

            float left = Step;
            for (int i = 0; i < Meetings && left > 0f; i++)
            {
                JVector v = body.Velocity;
                if (v.LengthSquared() < AcornFast * AcornFast)
                {
                    return;
                }

                PhysicsItem? first = null;
                float when = left;
                JVector point = default, normal = default;
                foreach (PhysicsItem item in _items)
                {
                    if (_met.Contains(item))
                    {
                        continue;
                    }

                    JVector rel = v - item.Body.Velocity, from = body.Position, to = from + (rel * left);
                    JVector low = JVector.Min(from, to) - new JVector(AcornRadius + 0.01f), high = JVector.Max(from, to) + new JVector(AcornRadius + 0.01f);
                    foreach (RigidBodyShape shape in item.Body.Shapes)
                    {
                        JBoundingBox box = shape.WorldBoundingBox;
                        if (low.X > box.Max.X || low.Y > box.Max.Y || low.Z > box.Max.Z || high.X < box.Min.X || high.Y < box.Min.Y || high.Z < box.Min.Z)
                        {
                            continue;
                        }

                        if (!NarrowPhase.Sweep(body.Shapes[0], shape, body.Orientation, item.Body.Orientation, from, item.Body.Position, v, item.Body.Velocity, out _, out JVector on, out JVector n, out float at) || at > when)
                        {
                            continue;
                        }

                        if (at <= 0f && !NarrowPhase.MprEpa(body.Shapes[0], shape, body.Orientation, item.Body.Orientation, from, item.Body.Position, out _, out on, out n, out _))
                        {
                            continue;
                        }

                        // Its own way into the thing makes a blow; what falls on it or carries it along is a contact as any other.
                        if (JVector.Dot(rel, n) <= 0.05f || JVector.Dot(v, n) < AcornFast)
                        {
                            continue;
                        }

                        when = at;
                        first = item;
                        point = on + (item.Body.Velocity * at);
                        normal = -n;
                    }
                }

                if (first == null)
                {
                    return;
                }

                left -= when;
                if (when > 0f)
                {
                    body.Position += v * when;
                }

                _met.Add(first);
                Meet(first, point, normal, false);
                ApplyPending();
            }
        }

        /// <summary>From this share of its speed level into a thing on, the acorn has met it head on.</summary>
        private const float HeadOn = 0.5f;

        /// <summary>A first blow with less than this share of the acorn's speed in the way its face points goes the acorn's own way instead.</summary>
        private const float EdgeOn = 0.15f;

        /// <summary>The least the hardest stone throws the acorn back (a share of its speed).</summary>
        private const float HardBack = 0.14f;

        /// <summary>How a thing's material throws the acorn back: how springy the knock is, and the least it comes back at off what is heavier than it (shares of its speed).</summary>
        private static (float Spring, float Back) Rebound(PhysicsMaterial material) => material switch
        {
            PhysicsMaterial.Moss => (0.35f, 0.12f),
            PhysicsMaterial.Stone => (0.4f, HardBack),
            PhysicsMaterial.Tin => (0.3f, 0.1f),
            PhysicsMaterial.Rubber => (0.4f, 0.1f),
            PhysicsMaterial.Wool => (0f, 0f),
            _ => (0.12f, 0.06f),
        };

        /// <summary>Whether nothing but the table touches a thing.</summary>
        private static bool Alone(RigidBody body)
        {
            foreach (Arbiter arbiter in body.Contacts)
            {
                if ((arbiter.Body1 == body ? arbiter.Body2 : arbiter.Body1).Tag is PhysicsItem)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>The acorn meets a thing at a point of its surface (<paramref name="normal"/> out of it, toward the acorn).</summary>
        private void Meet(PhysicsItem item, JVector at, JVector normal, bool first)
        {
            RigidBody body = Acorn!.Body, its = item.Body;
            JVector v = body.Velocity, rel = v - VelocityAt(its, at);
            float hit = -JVector.Dot(rel, normal);
            if (hit <= 0f && !first)
            {
                return;
            }

            JVector push = new JVector(-normal.X, 0f, -normal.Z), level = new JVector(v.X, 0f, v.Z);
            level = level.LengthSquared() > 1e-4f ? JVector.Normalize(level) : new JVector(0f, 0f, 1f);
            push = JVector.Normalize(push + (level * 0.35f));
            if (first && JVector.Dot(rel, push) < EdgeOn * rel.Length())
            {
                // The side of a turned thing near an end, seen past its edge, faces away from the acorn's way: shoved along that, it
                // would come back toward the acorn. The acorn takes it along its own way.
                push = level;
            }

            float speed = first ? Math.Max(hit, JVector.Dot(rel, push)) : hit;
            float onIt = speed * Share(AcornMass, its.Mass);
            if (speed >= TouchFrom)
            {
                _touches.Add(new PhysicsTouch(at.X, at.Y, at.Z, speed, item.Kind, Time));
            }

            item.Struck += speed >= AcornFast ? 1 : 0;
            StruckId = StruckId < 0 ? item.Id : StruckId;
            if (item.Spec.Breakable)
            {
                bool pops = item.Hp <= 1;
                if (first || (speed >= (item.Spec.Class == PhysicsClass.Pops ? PopFrom : CrackFrom) && (!pops || _acornPops < AcornPops)))
                {
                    Damage(item, PhysicsBreakCause.Acorn, onIt);
                    if (item.Hp <= 0)
                    {
                        // Through what broke: it took only its share of the acorn's way.
                        _acornPops++;
                        body.Velocity = v - (rel * (PopShare * Share(its.Mass, AcornMass)));
                        return;
                    }
                }
            }
            else if (first || speed >= CrackFrom)
            {
                item.HitAt = Time;
                _hits.Add(HitOf(item, onIt, PhysicsBreakCause.Acorn));
            }

            // The shove: along the level way out of the acorn, no higher than its sweet spot.
            float low = float.MaxValue;
            foreach (RigidBodyShape shape in its.Shapes)
            {
                low = Math.Min(low, shape.WorldBoundingBox.Min.Y);
            }

            JVector across = new JVector(push.Z, 0f, -push.X);
            float h = Math.Max(0.01f, its.Position.Y - low), turn = 1f / JVector.Dot(across, JVector.Transform(across, its.Data.InverseInertiaWorld));
            at.Y = Math.Max(low + (h * LowSpot), Math.Min(at.Y, low + (SweetSpot * (h + (turn / (its.Mass * h))))));
            at.X = its.Position.X + ((at.X - its.Position.X) * SideArm);
            JVector arm = JVector.Cross(at - its.Position, push);
            float ease = (1f / its.Mass) + JVector.Dot(arm, JVector.Transform(arm, its.Data.InverseInertiaWorld));
            (float spring, float back) = Rebound(item.Spec.Material);
            bool alone = Alone(its), headOn = -((v.X * normal.X) + (v.Z * normal.Z)) > HeadOn * v.Length();
            if (!alone && (first || headOn) && !_jolted.Contains(item))
            {
                _jolted.Add(item);
            }

            _joltEnds = _shotSteps + StepsOf(JoltSeconds);

            // What was tapped takes the whole blow wherever it was tapped; later on a thing met from above is pressed, not shoved.
            float share = first ? 1f : (float)Math.Sqrt((normal.X * normal.X) + (normal.Z * normal.Z));
            float impulse = share * Math.Min((1f + spring) * speed / ((1f / AcornMass) + ease), (alone ? AloneShove : MostShove) * its.Mass);
            its.ApplyImpulse(push * impulse, at, true);

            // The acorn: what the shove cost it; met head on, no faster than the thing goes, and back off what is heavier. Over a
            // thing's top or past its side it goes on with what it has left.
            float along = JVector.Dot(v, push), after = along - (impulse / AcornMass);
            if (headOn)
            {
                after = Math.Min(after, JVector.Dot(VelocityAt(its, at), push));
                after = its.Mass > AcornMass ? Math.Min(after, -back * speed) : after;
            }

            v += push * (after - along);
            float into = JVector.Dot(v - VelocityAt(its, at), normal);
            v -= into < 0f ? normal * into : JVector.Zero;
            if (headOn && speed > CrackFrom)
            {
                v.Y = Math.Max(v.Y, Rise * speed * (back / HardBack));
            }

            body.Velocity = v;
            body.AngularVelocity *= 0.5f;
        }

        private readonly List<PhysicsItem> _jolted = new List<PhysicsItem>();
        private int _joltEnds;

        /// <summary>
        /// What the acorn has just struck, and what that knocks on, grips less for a moment (<see cref="JoltSeconds"/>): a blow
        /// jolts a loaded thing loose, so a packed row is shoved however much stands on it.
        /// </summary>
        private void Jolt(bool ends = false)
        {
            if (_jolted.Count == 0)
            {
                return;
            }

            bool over = ends || _shotSteps >= _joltEnds;
            foreach (PhysicsItem item in _jolted)
            {
                if (item.Hp <= 0 || !_items.Contains(item))
                {
                    continue;
                }

                // Two things rub with the root of their grips' product, so its own drops by the square; the contacts it makes
                // from here on take it from the body, the ones it has are told.
                item.Body.Friction = item.Spec.Friction * (over ? 1f : JoltGrip * JoltGrip);
                foreach (Arbiter arbiter in item.Body.Contacts)
                {
                    arbiter.Handle.Data.Friction = PhysicsItems.Between(arbiter.Body1.Friction, arbiter.Body2.Friction);
                }
            }

            if (over)
            {
                _jolted.Clear();
            }
        }

        /// <summary>After each step of the world: no thing goes faster along the table than <see cref="MostSpeed"/>, nor up than <see cref="MostRise"/>.</summary>
        private static void Calmed(RigidBody body)
        {
            JVector v = body.Velocity;
            float level = (float)Math.Sqrt((v.X * v.X) + (v.Z * v.Z)), share = level > MostSpeed ? MostSpeed / level : 1f;
            if (share < 1f || v.Y > MostRise)
            {
                body.Velocity = new JVector(v.X * share, Math.Min(v.Y, MostRise), v.Z * share);
            }
        }

        /// <summary>After each step of the world: the acorn is gone once it lands, flies off, has lain still, or has gone on too long.</summary>
        private void TrackAcorn()
        {
            if (Acorn is not { } acorn)
            {
                return;
            }

            _acornSteps++;
            acorn.Still.Track(acorn.Body);
            float x = acorn.X, y = acorn.Y, z = acorn.Z;
            if (y - AcornRadius <= PhysicsView.FloorY + FloorTouch)
            {
                RemoveAcorn(true);
            }
            else if (x < -OffX || x > PhysicsView.TableWidth + OffX || Math.Abs(z) > OffZ)
            {
                RemoveAcorn(false);
            }
            else if (acorn.Still.Steps >= StepsOf(AcornRest) || _acornSteps >= StepsOf(AcornSeconds))
            {
                RemoveAcorn(true);
            }
        }

        /// <summary>The acorn leaves the world; what leaned on it wakes, and the shot waits for it.</summary>
        private void RemoveAcorn(bool puff)
        {
            if (Acorn is not { } acorn)
            {
                return;
            }

            AcornPuff = puff ? (acorn.X, acorn.Y, acorn.Z, Time) : null;
            foreach (Arbiter arbiter in acorn.Body.Contacts)
            {
                RigidBody other = arbiter.Body1 == acorn.Body ? arbiter.Body2 : arbiter.Body1;
                if (other.Tag is PhysicsItem item)
                {
                    other.SetActivationState(true);
                    item.Unsettle();
                }
            }

            _world.Remove(acorn.Body);
            Acorn = null;
            _rolling.Acorn = null;
        }

        /// <summary>A contact of the acorn's the narrow phase found: none with what has broken, dust where it lands on the table.</summary>
        private bool AcornContact(RigidBody other, JVector point, float approach)
        {
            if (other.Tag is PhysicsItem item)
            {
                return item.Hp > 0;
            }

            if (other.Tag == TableTag && approach >= LandFrom && (_acornTouched < 0 || _shotSteps - _acornTouched >= StepsOf(HitCooldown)))
            {
                _acornTouched = _shotSteps;
                _touches.Add(new PhysicsTouch(point.X, point.Y, point.Z, approach, null, Time));
            }

            return true;
        }
    }
}
#endif
