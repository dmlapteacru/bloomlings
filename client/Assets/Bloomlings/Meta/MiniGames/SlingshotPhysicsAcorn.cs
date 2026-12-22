// The physics slingshot's acorn: like the game, it needs Jitter2 (BLOOMLINGS_PHYSICS3D); Unity compiles it to nothing.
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
    /// The shot's acorn once it has struck: a plain heavy ball of <see cref="SlingshotPhysicsGame.AcornRadius"/> in the world, where it
    /// is, how it is turned and how it moves (world cells, <see cref="PhysicsView"/>). The page draws it at its pose, among the items.
    /// It is no item: it is never counted. Once it is off the table (it goes on over the ground, <see cref="SlingshotPhysicsGame.SpentAcorns"/>),
    /// or has lain still on it, the shot no longer waits for it, and it fades (<see cref="Shown"/>).
    /// </summary>
    public sealed class PhysicsAcorn
    {
        private RigidBody? _body;
        private JVector _at, _velocity;
        private JQuaternion _turn;

        internal PhysicsAcorn(RigidBody body, float at)
        {
            _body = body;
            At = at;
            Still.Reset(body);
        }

        /// <summary>When it struck (the game's clock).</summary>
        public float At { get; }

        /// <summary>Its middle.</summary>
        public float X => Position.X;

        public float Y => Position.Y;

        public float Z => Position.Z;

        /// <summary>Its turn: upright (its stem up) at the strike, tumbling on from there.</summary>
        public PhysicsRotation Rotation
        {
            get
            {
                JQuaternion q = _body?.Orientation ?? _turn;
                return new PhysicsRotation(q.X, q.Y, q.Z, q.W);
            }
        }

        /// <summary>Its velocity, cells a second.</summary>
        public float Vx => Velocity.X;

        public float Vy => Velocity.Y;

        public float Vz => Velocity.Z;

        public float Speed => Velocity.Length();

        /// <summary>How much of it shows (1; toward 0 as it fades at its end).</summary>
        public float Shown { get; internal set; } = 1f;

        /// <summary>The body in the world it is in: the table's, then the ground's; none once it fades where it lay on the table.</summary>
        internal RigidBody? Body
        {
            get => _body;
            set
            {
                if (value == null && _body != null)
                {
                    (_at, _turn, _velocity) = (_body.Position, _body.Orientation, JVector.Zero);
                }

                _body = value;
            }
        }

        /// <summary>The ground's steps since it first touched the ground, or since it was taken off the table where it lay (−1: not yet), and since it left the table.</summary>
        internal int Lain { get; set; } = -1;

        internal int Away { get; set; }

        /// <summary>The shot it is, the steps it has been on the tables, and the step it last touched a table's top (−1: not yet).</summary>
        internal PhysicsShot? Shot { get; set; }

        internal int Steps { get; set; }

        internal int Touched { get; set; } = -1;

        internal PhysicsStill Still;

        private JVector Position => _body?.Position ?? _at;

        private JVector Velocity => _body?.Velocity ?? _velocity;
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
        // ---- The acorn: a heavy ball the engine collides ----

        /// <summary>
        /// The acorn's radius (cells) and its mass. It is three quarters of a building thing's unit (0.64) across, as the ball in the
        /// owner's recordings of 2026-12-22 (0.15 cells before: a pea beside what it felled), and weighs about as much as the two hollow things or
        /// blocks one behind the other that it strikes, a third of a stone beam: so it stops at them or comes back as there. (At 1 it went
        /// on through everything and ended behind the table in three shots of four.)
        /// </summary>
        public const float AcornRadius = 0.24f;

        public const float AcornMass = 0.65f;

        /// <summary>
        /// How fast it strikes (cells a second: enough that a stone beam under a loaded lintel slides back a third to a half of its width, as in the
        /// recordings, and what stood on it comes down after it; at 14 nothing came of such a blow), how much it still rises then (a share of its way into the scene: it comes up to the
        /// table from below), and its topspin (radians a second), which rubs what it strikes down onto what it stands on.
        /// </summary>
        public const float StrikeSpeed = 17f, AcornClimb = 0.06f, AcornSpin = 10f;

        /// <summary>Its own grip and bounce (off a thing it is the thing's <see cref="PhysicsItems.Rebound"/>), and its rolling resistance (a share of its radius): it rolls a few cells and lies.</summary>
        private const float AcornFriction = 0.5f, AcornBounce = 0.4f, AcornRolling = 0.12f;

        /// <summary>The lever arm of its rolling resistance (cells).</summary>
        internal const float AcornArm = AcornRolling * AcornRadius;

        /// <summary>It fades once it has lain still on the table this long, or this long after the strike whatever it does there.</summary>
        public const float AcornRest = 0.35f, AcornSeconds = 4f;

        /// <summary>From this closing speed the acorn's touch is a strike (cells a second), and from these one is seen on the page, on a thing and on the table.</summary>
        private const float StrikeFrom = 1f, TouchFrom = 2f, LandFrom = 1.5f;

        /// <summary>From this closing speed what never breaks rings and flashes (cells a second): a blow, not the acorn coming to rest on it.</summary>
        private const float RingFrom = 3f;

        /// <summary>How deep the acorn is set into what it meets, so the engine finds the contact in the very step it gets there (cells).</summary>
        private const float Kiss = 2e-3f;

        private readonly List<PhysicsTouch> _touches = new List<PhysicsTouch>();
        private readonly List<(PhysicsAcorn Acorn, float Mass, JVector Into)> _through = new List<(PhysicsAcorn, float, JVector)>();
        private readonly List<PhysicsAcorn> _acorns = new List<PhysicsAcorn>();

        /// <summary>The last shot's acorn as a body from the strike until it leaves the table or has lain still on it; null before the strike and after.</summary>
        public PhysicsAcorn? Acorn => _shots.Count > 0 ? _shots[_shots.Count - 1].Acorn : null;

        /// <summary>The acorns on the tables, one a shot that has struck, until the tables are done with them (<see cref="SpentAcorns"/>).</summary>
        public IReadOnlyList<PhysicsAcorn> Acting => _acorns;

        /// <summary>Where the acorn's middle is when it strikes (the end of the page's flight), for the last shot.</summary>
        public (float X, float Y, float Z) AcornFrom => _shots.Count > 0 ? _shots[_shots.Count - 1].From : default;

        /// <summary>What the acorns touched hard in the current or last run of shots, in time order.</summary>
        public IReadOnlyList<PhysicsTouch> Touches => _touches;

        /// <summary>The way the acorn goes at the strike: into the scene, rising a little, sideways as the aim is from the pouch.</summary>
        private static JVector AcornWay(in JVector to)
        {
            JVector level = JVector.Normalize(new JVector(to.X - PouchX, 0f, to.Z - PouchZ));
            return JVector.Normalize(new JVector(level.X, AcornClimb, level.Z));
        }

        /// <summary>
        /// Where the acorn, a ball, comes to touch the thing tapped before anything else: its middle there and its way. It comes the way
        /// of the shot (<see cref="AcornWay"/>) through the point tapped; when something beside or before that point is in the ball's way, by as
        /// little beside it as lets it past (within its own radius); and when nothing does (the top of what stands behind something as
        /// tall), down along the viewer's line. What is seen only through a slit no ball gets through leaves it to what it meets on that line.
        /// Null <paramref name="target"/>: a shot at nothing, straight through the point, to the first thing it brushes on its way.
        /// </summary>
        private (JVector At, JVector Way) Approach(in JVector point, PhysicsItem? target)
        {
            // The viewer's line through the point (the same everywhere without a camera's perspective).
            (float u, float v, _) = PhysicsView.Project(point.X, point.Y, point.Z);
            (_, (float dx, float dy, float dz)) = PhysicsView.Ray(u, v, RayStart);
            JVector shot = AcornWay(point), seen = new JVector(dx, dy, dz);
            (JVector At, JVector Way)? first = null, close = null;
            for (int from = 0; from < 2; from++)
            {
                JVector way = from == 0 ? shot : seen, right = JVector.Normalize(new JVector(way.Z, 0f, -way.X)), up = JVector.Cross(way, right);
                for (int ring = 0; ring <= Rings; ring++)
                {
                    for (int k = 0; k < (ring == 0 ? 1 : Around); k++)
                    {
                        // Straight up first: over what stands before it.
                        double turn = 2.0 * Math.PI * k / Around;
                        float off = AcornRadius * ring / Rings;
                        JVector through = point + (right * (off * (float)Math.Sin(turn))) + (up * (off * (float)Math.Cos(turn)));
                        JVector start = Clear(through, way) - (way * RunUp);
                        (PhysicsItem? met, float along, float next) = Met(start, way, RunUp + Beyond);
                        JVector at = start + (way * (met != null ? along + Kiss : RunUp));
                        first ??= from == 1 ? (at, way) : ((JVector, JVector)?)null;
                        if (target == null)
                        {
                            return (at, way);
                        }

                        if (met == target)
                        {
                            if (next - along > Alone)
                            {
                                return (at, way);
                            }

                            // It touches a neighbour as soon: good enough only when nothing better is found.
                            close ??= (at, way);
                        }
                    }
                }
            }

            return close ?? first!.Value;
        }

        /// <summary>The offsets the acorn's way to the thing tapped is tried at (<see cref="Approach"/>), how far before the point it is followed from, and how far past it.</summary>
        private const int Rings = 3, Around = 8;

        private const float RunUp = 3f, Beyond = 1.5f;

        /// <summary>How much sooner than anything else the acorn has to get to the thing tapped (cells) to strike it alone.</summary>
        private const float Alone = 0.02f;

        /// <summary>A point on the acorn's way, raised so the ball clears the table's top it is aimed over.</summary>
        private JVector Clear(JVector point, in JVector way)
        {
            foreach (PhysicsBoard board in Boards)
            {
                float over = board.Y + AcornRadius + Kiss;
                if (point.Y < over && point.Y > board.Y - AcornRadius && board.Over(point.X, point.Z, -AcornRadius))
                {
                    // It comes in rising: over the front edge already as high as it must be.
                    point.Y = over + Math.Max(0f, way.Y * board.Depth);
                }
            }

            return point;
        }

        /// <summary>
        /// The first thing the acorn touches going from <paramref name="from"/> along <paramref name="way"/> within
        /// <paramref name="reach"/> cells, how far on, and how far on the next one is; null: none.
        /// </summary>
        private (PhysicsItem? Item, float Along, float Next) Met(in JVector from, in JVector way, float reach)
        {
            PhysicsItem? met = null;
            float first = reach, next = reach;
            foreach (PhysicsItem item in _items)
            {
                float its = next;
                foreach (RigidBodyShape shape in item.Body.Shapes)
                {
                    its = Meets(shape, from, way, JVector.Zero, its) ?? its;
                }

                if (its < first)
                {
                    (met, first, next) = (item, its, first);
                }
                else
                {
                    next = Math.Min(next, its);
                }
            }

            return (met, first, next);
        }

        /// <summary>
        /// When the acorn going from <paramref name="from"/> at <paramref name="velocity"/> gets to a solid going at <paramref name="its"/>
        /// (exactly, whatever their speeds) within <paramref name="within"/>; 0 when it touches it and still goes into it; null: it does not.
        /// </summary>
        private static float? Meets(RigidBodyShape shape, in JVector from, in JVector velocity, in JVector its, float within)
        {
            JVector to = from + ((velocity - its) * within), pad = new JVector(AcornRadius + 0.01f);
            JVector low = JVector.Min(from, to) - pad, high = JVector.Max(from, to) + pad;
            JBoundingBox box = shape.WorldBoundingBox;
            if (low.X > box.Max.X || low.Y > box.Max.Y || low.Z > box.Max.Z || high.X < box.Min.X || high.Y < box.Min.Y || high.Z < box.Min.Z)
            {
                return null;
            }

            RigidBody body = shape.RigidBody;
            if (NarrowPhase.MprEpa(s_ball, shape, JQuaternion.Identity, body.Orientation, from, body.Position, out _, out _, out JVector into, out _))
            {
                return JVector.Dot(velocity - its, into) > 0.05f ? 0f : (float?)null;
            }

            if (!NarrowPhase.Sweep(s_ball, shape, JQuaternion.Identity, body.Orientation, from, body.Position, velocity, its, out _, out _, out _, out float at) || at > within)
            {
                return null;
            }

            // The sweep (as the cast) may give up on a solid it only grazes: it counts where the ball really touches.
            JVector there = from + (velocity * at), moved = body.Position + (its * at);
            return !NarrowPhase.Distance(new PointSupport(), shape, JQuaternion.Identity, body.Orientation, there, moved, out _, out _, out _, out float away) || away <= AcornRadius + (2f * RayPad)
                ? at
                : (float?)null;
        }

        private static readonly SphereShape s_ball = new SphereShape(AcornRadius);

        /// <summary>A ball of the acorn's weight in a world.</summary>
        private static RigidBody AcornBody(World world)
        {
            RigidBody body = world.CreateRigidBody();
            body.AddShape(new SphereShape(AcornRadius), MassInertiaUpdateMode.Preserve);
            float turn = 0.4f * AcornMass * AcornRadius * AcornRadius;
            body.SetMassInertia(new JSymmetricMatrix { M11 = turn, M22 = turn, M33 = turn }, AcornMass);
            body.Friction = AcornFriction;
            body.Restitution = AcornBounce;
            body.DeactivationVelocity = (SleepSpeed, SleepSpeed);
            PhysicsBodies.Pairs(body);
            return body;
        }

        /// <summary>The acorn becomes a body where its flight ends, touching what it strikes: the world's next step is the blow.</summary>
        private void ReleaseAcorn(PhysicsShot shot)
        {
            RigidBody body = AcornBody(_world);
            body.Position = shot.Middle;
            body.Velocity = shot.Way * StrikeSpeed;
            body.AngularVelocity = JVector.Normalize(new JVector(shot.Way.Z, 0f, -shot.Way.X)) * AcornSpin;
            var acorn = new PhysicsAcorn(body, Time) { Shot = shot };
            body.Tag = acorn;
            shot.Acorn = acorn;
            _acorns.Add(acorn);
        }

        /// <summary>
        /// Before each slice of a step: a fast acorn goes just as far as the first thing in its way in it, so it passes through
        /// nothing and the engine works the blow out where they touch, not half a ball deep. Slower, the engine's own contacts do.
        /// </summary>
        private void MoveAcorns(float slice)
        {
            foreach (PhysicsAcorn acorn in _acorns)
            {
                MoveAcorn(acorn.Body!, slice);
            }
        }

        private void MoveAcorn(RigidBody body, float slice)
        {
            JVector v = body.Velocity;
            float speed = v.Length();
            if (speed * Step < 0.25f * AcornRadius)
            {
                return;
            }

            float first = slice;
            foreach (PhysicsItem item in _items)
            {
                foreach (RigidBodyShape shape in item.Body.Shapes)
                {
                    first = Meets(shape, body.Position, v, item.Body.Velocity, first) ?? first;
                }
            }

            foreach (RigidBody board in _boards)
            {
                foreach (RigidBodyShape shape in board.Shapes)
                {
                    first = Meets(shape, body.Position, v, JVector.Zero, first) ?? first;
                }
            }

            if (first > 0f && first < slice)
            {
                body.Position += v * (first + (Kiss / speed));
            }
        }

        /// <summary>
        /// A contact of the acorn's the narrow phase found. Its first strike costs what it strikes a hit whatever it took, later ones by
        /// the thing's own threshold as any knock; what breaks lets it through, and takes from it what a dead stop between the two would
        /// (<see cref="PassThrough"/>). The blow itself is the engine's.
        /// </summary>
        private bool AcornContact(PhysicsAcorn acorn, RigidBody other, JVector point, float approach)
        {
            if (other.Tag is PhysicsAcorn)
            {
                // Two acorns pass through each other: one that lies there must not get in the next one's way.
                return false;
            }

            if (other.Tag is PhysicsItem item)
            {
                if (item.Hp <= 0)
                {
                    return false;
                }

                if (approach < StrikeFrom || (item.LastTouch >= 0 && item.TouchedBy == acorn && _shotSteps - item.LastTouch < StepsOf(HitCooldown)))
                {
                    return true;
                }

                item.LastTouch = _shotSteps;
                item.TouchedBy = acorn;
                // The first thing it touches; of two it touches in the same step, the one tapped.
                PhysicsShot shot = acorn.Shot!;
                bool first = shot.StruckId < 0 || (item == shot.Aimed && _shotSteps == shot.StruckStep);
                if (first)
                {
                    (shot.StruckId, shot.StruckKind, shot.StruckStep) = (item.Id, item.Kind, _shotSteps);

                    // A shot always costs what it strikes a hit, though a knock may have cost it one a moment before.
                    item.LastDamage = -1;
                }

                float took = approach * Share(AcornMass, item.Mass);
                item.Struck += first || approach >= RingFrom ? 1 : 0;
                if (approach >= TouchFrom)
                {
                    _touches.Add(new PhysicsTouch(point.X, point.Y, point.Z, approach, item.Kind, Time));
                }

                if (!item.Spec.Breakable)
                {
                    if (first || approach >= RingFrom)
                    {
                        item.HitAt = Time;
                        Note(HitOf(item, took, PhysicsBreakCause.Acorn));
                    }
                }
                else if ((first || took >= item.Spec.Threshold) && Damage(item, PhysicsBreakCause.Acorn, took) && item.Hp <= 0)
                {
                    _through.Add((acorn, item.Mass, acorn.Body!.Velocity - item.Body.Velocity));
                    return false;
                }

                return true;
            }

            if (other.Tag == TableTag && approach >= LandFrom && (acorn.Touched < 0 || _shotSteps - acorn.Touched >= StepsOf(HitCooldown)))
            {
                acorn.Touched = _shotSteps;
                _touches.Add(new PhysicsTouch(point.X, point.Y, point.Z, approach, null, Time));
            }

            return true;
        }

        /// <summary>What broke on the acorn took its share of the acorn's way: as much as it takes to carry the pieces along.</summary>
        private void PassThrough()
        {
            foreach ((PhysicsAcorn acorn, float mass, JVector into) in _through)
            {
                if (acorn.Body is { } body)
                {
                    body.Velocity -= into * Share(mass, AcornMass);
                }
            }

            _through.Clear();
        }

        /// <summary>After each step of the world: the tables are done with an acorn once it is off them (it goes on over the ground), has lain still, or has gone on too long.</summary>
        private void TrackAcorns()
        {
            for (int i = _acorns.Count - 1; i >= 0; i--)
            {
                PhysicsAcorn acorn = _acorns[i];
                RigidBody body = acorn.Body!;
                acorn.Steps++;
                acorn.Still.Track(body);
                if (Off(body.Position))
                {
                    DropAcorn(acorn);
                }
                else if (acorn.Still.Steps >= StepsOf(AcornRest) || acorn.Steps >= StepsOf(AcornSeconds))
                {
                    RestAcorn(acorn);
                }
            }
        }

        /// <summary>The acorn is taken out of the table's world where it is, to fade there; what leaned on it comes to rest anew, and the shot waits for it.</summary>
        private void RestAcorn(PhysicsAcorn acorn)
        {
            RigidBody body = acorn.Body!;
            Loosen(body);
            acorn.Body = null;
            _world.Remove(body);
            acorn.Lain = StepsOf(GroundSeconds);
            Spend(acorn);
        }

        private void Spend(PhysicsAcorn acorn)
        {
            _spent.Add(acorn);
            _acorns.Remove(acorn);
            if (acorn.Shot is { } shot)
            {
                shot.Acorn = null;
            }
        }
    }
}
#endif
