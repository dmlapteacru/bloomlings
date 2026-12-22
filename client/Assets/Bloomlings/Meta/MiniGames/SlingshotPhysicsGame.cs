// Twig's Slingshot with physics: the owner's comparison prototype of 2026-12-13, in 3D since the owner's word of 2026-12-14.
// It needs the Jitter2 package (MIT), which only the .NET builds reference (the full playtest's APK and preview,
// client/DotnetCheck and tools/slingshot-physics); they define BLOOMLINGS_PHYSICS3D. Unity compiles this file to nothing:
// a Unity port would use Unity's own 3D physics instead (product/plans/minigames-and-hero-rewards-2026-12-13.md §4.4).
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
    /// <summary>Why an item broke or took a hit: the acorn hit it, it struck something or was struck too hard, or it fell off the table.</summary>
    public enum PhysicsBreakCause
    {
        Acorn,
        Impact,
        Fall,
    }

    /// <summary>
    /// One item on the table as a rigid body: its id, kind, its upright box (cells), hits left, where its box's middle is and how
    /// it is turned (world cells: x along the table, y up, z away from the viewer; <see cref="PhysicsView"/>).
    /// </summary>
    public sealed class PhysicsItem
    {
        internal PhysicsItem(int id, PhysicsItemSpec spec, PhysicsPlacement placed, IReadOnlyList<PhysicsPart> parts, RigidBody body, JVector com)
        {
            Id = id;
            Spec = spec;
            Span = placed.Span;
            Placed = placed;
            Parts = parts;
            Hp = spec.Breakable ? spec.Hits : 1;
            (Width, Height, Depth) = PhysicsVolumes.Size(spec.Kind, placed.Span);
            Body = body;
            Com = com;
            Arm = spec.Rolling * parts[0].Width / 2f;
        }

        public int Id { get; }

        public PhysicsItemKind Kind => Spec.Kind;

        public PhysicsItemSpec Spec { get; }

        /// <summary>A plank's or a slab's span (its width), else 0.</summary>
        public float Span { get; }

        /// <summary>Where the stage put it (before it settled).</summary>
        public PhysicsPlacement Placed { get; }

        /// <summary>Its solids in its frame round its box's middle (<see cref="PhysicsVolumes.Parts"/>): its colliders, and what the page draws.</summary>
        public IReadOnlyList<PhysicsPart> Parts { get; }

        /// <summary>The hits it has left (what never breaks keeps 1); the page shows the damage, never the number.</summary>
        public int Hp { get; internal set; }

        /// <summary>How many times the acorn has struck it (a tin can's dents, a ball's squash).</summary>
        public int Struck { get; internal set; }

        /// <summary>Its upright box, cells: width (x), height (y) and depth (z) before it is turned (<see cref="PhysicsVolumes.Size"/>).</summary>
        public float Width { get; }

        public float Height { get; }

        public float Depth { get; }

        /// <summary>Its box's middle, world cells (the drawing's origin; the body turns about its centre of mass, a little off it).</summary>
        public float X => Middle.X;

        public float Y => Middle.Y;

        public float Z => Middle.Z;

        /// <summary>How it is turned from upright (its box's axes in the world).</summary>
        public PhysicsRotation Rotation
        {
            get
            {
                JQuaternion q = Body.Orientation;
                return new PhysicsRotation(q.X, q.Y, q.Z, q.W);
            }
        }

        /// <summary>Its velocity (its centre of mass), cells a second.</summary>
        public float Vx => Body.Velocity.X;

        public float Vy => Body.Velocity.Y;

        public float Vz => Body.Velocity.Z;

        /// <summary>Its mass (density × the volume of its solids).</summary>
        public float Mass => Body.Mass;

        /// <summary>Whether the body still moves (awake); between shots everything sleeps.</summary>
        public bool Moving => Body.IsActive;

        /// <summary>When it last took a hit, in the game's clock (the screen's white flash), or −1.</summary>
        public float HitAt { get; internal set; } = -1f;

        internal RigidBody Body { get; }

        /// <summary>The lever arm of its rolling resistance (cells): <see cref="PhysicsItemSpec.Rolling"/> of its round body's radius.</summary>
        internal float Arm { get; }

        /// <summary>The centre of mass in the item's frame, from its box's middle (the body's origin is the centre of mass).</summary>
        internal JVector Com { get; }

        /// <summary>The shot step of its last hit and its last thud (−1: none this shot): the rules count steps, never the float clock.</summary>
        internal int LastDamage { get; set; } = -1;

        internal int LastThud { get; set; } = -1;

        /// <summary>
        /// The steps it has stood still (<see cref="Track"/>): neither its middle nor its turn has left where they were that many
        /// steps ago by more than <see cref="SlingshotPhysicsGame.StillMove"/>.
        /// </summary>
        internal int StillSteps { get; private set; }

        private JVector _stillAt;
        private JQuaternion _stillTurn;

        /// <summary>After each step of a shot: one more step still, or a new place to stand still from. Asleep is still.</summary>
        internal void Track()
        {
            const float move = SlingshotPhysicsGame.StillMove * SlingshotPhysicsGame.StillMove;
            if (!Body.IsActive || ((Body.Position - _stillAt).LengthSquared() <= move && TurnSquared(Body.Orientation, _stillTurn) <= move))
            {
                StillSteps++;
                return;
            }

            Unsettle();
        }

        /// <summary>It counts as moving from here on, until it has stood still again.</summary>
        internal void Unsettle()
        {
            StillSteps = 0;
            _stillAt = Body.Position;
            _stillTurn = Body.Orientation;
        }

        /// <summary>The angle between two turns, squared (small ones, which a dot product would lose in rounding).</summary>
        private static float TurnSquared(JQuaternion a, JQuaternion b)
        {
            float dot = (a.X * b.X) + (a.Y * b.Y) + (a.Z * b.Z) + (a.W * b.W), s = dot < 0f ? -1f : 1f;
            float x = a.X - (s * b.X), y = a.Y - (s * b.Y), z = a.Z - (s * b.Z), w = a.W - (s * b.W);
            return 4f * ((x * x) + (y * y) + (z * z) + (w * w));
        }

        private JVector Middle => Body.Position - JVector.Transform(Com, Body.Orientation);
    }

    /// <summary>
    /// A hit an item took during a shot: when (the game's clock), which item, its hits left after it, where and how it was
    /// turned, how it moved, how hard (the knock's speed; a fall's speed for a fall), and why.
    /// </summary>
    public readonly struct PhysicsHit
    {
        public PhysicsHit(int id, PhysicsItemKind kind, int hpAfter, float x, float y, float z, PhysicsRotation rotation, float vx, float vy, float vz, float strength, float at, PhysicsBreakCause cause, float span = 0f)
        {
            Id = id;
            Kind = kind;
            HpAfter = hpAfter;
            X = x;
            Y = y;
            Z = z;
            Rotation = rotation;
            Vx = vx;
            Vy = vy;
            Vz = vz;
            Strength = strength;
            At = at;
            Cause = cause;
            Span = span;
        }

        public int Id { get; }

        public PhysicsItemKind Kind { get; }

        public int HpAfter { get; }

        /// <summary>The item's box's middle at the hit, world cells.</summary>
        public float X { get; }

        public float Y { get; }

        public float Z { get; }

        public PhysicsRotation Rotation { get; }

        /// <summary>The item's velocity at the hit (its debris flies on with it), cells a second.</summary>
        public float Vx { get; }

        public float Vy { get; }

        public float Vz { get; }

        /// <summary>How hard, in cells a second: the knock's speed, the acorn's push, or the fall's speed.</summary>
        public float Strength { get; }

        public float At { get; }

        public PhysicsBreakCause Cause { get; }

        /// <summary>The item's span (a plank's or slab's length, a jar's or stone's size; 0 for its kind's own), so its pieces are cut at its size.</summary>
        public float Span { get; }

        public bool Broke => HpAfter <= 0;
    }

    /// <summary>A hard knock that did no harm (a crate landing, a keg against a pot): where, when and how hard, for the page's dust and shake.</summary>
    public readonly struct PhysicsThud
    {
        public PhysicsThud(float x, float y, float z, float strength, float mass, float at)
        {
            X = x;
            Y = y;
            Z = z;
            Strength = strength;
            Mass = mass;
            At = at;
        }

        /// <summary>The contact point, world cells.</summary>
        public float X { get; }

        public float Y { get; }

        public float Z { get; }

        /// <summary>The knock's speed, cells a second.</summary>
        public float Strength { get; }

        /// <summary>The heavier body's mass (a stone's thud shakes the page more than a cup's).</summary>
        public float Mass { get; }

        public float At { get; }
    }

    /// <summary>
    /// Twig's Slingshot with real 3D rigid bodies (Jitter2, pure C#), the owner's comparison prototype of 2026-12-13, reworked
    /// to the owner's words and videos (plan §4.5–4.6, the owner's word of 2026-12-14: "realistic physics, in all four
    /// directions"): one table with big structures of twenty-two kinds of things on it (<see cref="PhysicsItems"/>), the acorn flying
    /// into the scene and striking the first thing on its line, struck things tipping back off the table, toppling forward off
    /// its front or sliding off its ends, slow heavy collapses, and the goal an empty table.
    /// <list type="bullet">
    /// <item><description>World cells as <see cref="PhysicsView"/> defines them: the table's top is y = 0 over x from 0 to
    /// <see cref="PhysicsView.TableWidth"/> and z within ±<see cref="PhysicsView.TableDepth"/>/2, the floor at
    /// <see cref="PhysicsView.FloorY"/>. Each item's solids are <see cref="PhysicsVolumes.Parts"/>, the same the page draws.</description></item>
    /// <item><description>A shot aims at a point of the view plane (<see cref="FireAt"/>): the acorn flies for
    /// <see cref="FlightSeconds"/> and strikes the front-most item surface on the viewer's line through it (<see cref="ItemAt"/>);
    /// a miss does nothing. A breakable item loses one hit, and its last hit pops it where it stands, pushing nothing (the owner's
    /// word of 2026-12-14); anything else is shoved at the point along the acorn's way from the pouch (in front of the table and
    /// under it: into the scene, a little up and sideways by the aim), its speed held between <see cref="MinStrikeSpeed"/> and
    /// <see cref="MaxStrikeSpeed"/>, so a tall thing struck high goes over backwards and one struck low slides back.</description></item>
    /// <item><description>Knocks between items, and against the table, cost hits by the item's material
    /// (<see cref="PhysicsItemSpec.Threshold"/>); what an impact breaks lets the other body through (a falling boulder crushes
    /// a stack of cups). An item that touches the floor, or flies far off, is gone (a fall), and so is one the shot's end finds
    /// with its middle under the table's top (on its way over an edge). The stage is clear when nothing at all is left on the
    /// table.</description></item>
    /// <item><description>The world steps only during a shot, in fixed steps of <see cref="Step"/> seconds, single-threaded, in
    /// Jitter2's deterministic mode; the rules count whole steps. A shot ends when everything has stood still for
    /// <see cref="StillSeconds"/> (nothing has left its place, however slowly it goes), so what falls, topples or rolls
    /// plays on to its end; <see cref="CapSeconds"/> and <see cref="LastSeconds"/> are the last resorts. Then every body stops
    /// and sleeps, so waiting changes nothing, and nothing is left frozen in the air or half way over.</description></item>
    /// </list>
    /// Engine-free; the same build and the same shots give the same table, bit for bit. Dispose it (or let the finalizer) to
    /// free the physics world's memory.
    /// </summary>
    public sealed class SlingshotPhysicsGame : IDisposable
    {
        /// <summary>
        /// The acorns the game starts with (the precomputed slingshot keeps its own <see cref="SlingshotGame.StartAcorns"/>): two,
        /// the owner's word of 2026-12-15 ("at the start we give 2 acorns; then the player gets them for passing levels", the
        /// earning to come later). The six dense tables of 2026-12-14 take a new player (tools/slingshot-physics' casual bot,
        /// forty seeds) about 62 acorns in all, 9 to 12 a table; until levels pay acorns the test button adds
        /// <see cref="SlingshotGame.TestAcorns"/> more.
        /// </summary>
        public const int StartAcorns = 2;

        /// <summary>The fixed step and the most steps one <see cref="Advance"/> takes (a slow frame does not spiral).</summary>
        public const float Step = 1f / 60f;

        public const int MaxStepsPerAdvance = 15;

        /// <summary>
        /// Gravity, in cells a second squared: much gentler than life on this scale, so a collapse unfolds over two to three
        /// seconds as in the owner's video (a frame that loses a post racks over, what stood on it slides and rolls off before
        /// it drops), and the material thresholds keep their meaning (a fall of h cells lands at √(2·g·h)).
        /// </summary>
        public const float Gravity = 6f;

        /// <summary>The solver: substeps a step, and its iterations and relaxation sweeps a substep (stacks stand rock still).</summary>
        public const int Substeps = 4, Iterations = 6, Relaxations = 2;

        /// <summary>How far an item may fly off before it is gone (x past either end, z past either edge), cells.</summary>
        public const float OffX = 4f, OffZ = 5f;

        /// <summary>The acorn's flight from the pouch into the scene, to the point it strikes.</summary>
        public const float FlightSeconds = 0.42f;

        /// <summary>
        /// The pouch the acorn flies from: under the table's middle, in front of it and below its top, so the acorn's way runs
        /// into the scene, a little up, and sideways as far as the aim is from the middle.
        /// </summary>
        public const float PouchX = PhysicsView.Mid, PouchY = -1.5f, PouchZ = -(PhysicsView.TableDepth / 2f) - 6f;

        /// <summary>
        /// The impulse the struck item takes (cell × mass a second), as a speed: impulse / mass, held between
        /// <see cref="MinStrikeSpeed"/> and <see cref="MaxStrikeSpeed"/> cells a second. Against this slow gravity a push much
        /// over 3 cells a second is a kick (it would launch a boot into the air, the owner's word of 2026-12-14); in this band a
        /// struck thing tips over or slides back a cell or so, as in life only slower, and heavy mossy stone still budges.
        /// </summary>
        public const float StrikeImpulse = 4.4f, MinStrikeSpeed = 2.4f, MaxStrikeSpeed = 2.8f;

        /// <summary>How much of the acorn's rise the push keeps (1: all of it): a strike knocks things over rather than lifting them.</summary>
        public const float Lift = 0.5f;

        /// <summary>How far past the struck thing's box (cells) the push's point may lie: never, but for a rounding's breath.</summary>
        private const float StrikePad = 0.05f;

        /// <summary>
        /// The highest a push lands on what it strikes, as a share of the height of its centre of percussion over its foot: a push
        /// there would tip it without its foot sliding at all, one a good way under it tips it over its back edge and never swings
        /// it off the table (a boot has it low, over its heavy foot; a post high). A strike higher up lands here.
        /// </summary>
        public const float SweetSpot = 0.7f;

        /// <summary>
        /// A shot ends once everything has stood still for <see cref="StillSeconds"/> and at least <see cref="MinShotSeconds"/>
        /// passed after the strike. Still is judged by the way a thing goes, never by its speed
        /// (<see cref="PhysicsItem.StillSteps"/>): it has not left where it stood by more than <see cref="StillMove"/> (cells, or
        /// radians) in that time. (A thing just past its balance starts to topple slower than any speed that would do for a pile
        /// at rest, and used to be frozen leaning.)
        /// </summary>
        public const float StillSeconds = 0.5f, MinShotSeconds = 0.5f, StillMove = 0.005f;

        /// <summary>
        /// A shot this long after the strike ends as soon as nothing is faster than <see cref="CapSpeed"/> (a pile that still
        /// creeps), and at <see cref="LastSeconds"/> whatever moves, which takes what is still on its way over an edge as fallen:
        /// the last resorts. Rolling resistance and grip bring nearly every shot to rest long before.
        /// </summary>
        public const float CapSeconds = 7f, CapSpeed = 0.1f, LastSeconds = 11f;

        /// <summary>Slower than this (cells a second, its rim's turn counted in) a thing is calm: a stage's settling, the tests.</summary>
        public const float CalmSpeed = 0.06f;

        /// <summary>
        /// The world puts what touches each other to sleep together once all of it has been slower than this (cells and radians a
        /// second) for a second. The engine's own bound is sixteen times as high: it would stop a slow topple half way over.
        /// </summary>
        public const float SleepSpeed = 0.02f;

        /// <summary>The time between two hits (or two thuds) on one item: one impact is one hit, however many steps its contact lasts.</summary>
        public const float HitCooldown = 0.15f;

        /// <summary>A knock this hard (cells a second) that does no harm is a thud: the page's dust and shake.</summary>
        public const float ThudSpeed = 2.2f;

        /// <summary>Every body slows a little in the air (a second): falls stay lively, but nothing slides for ever.</summary>
        public const float LinearDamping = 0.1f;

        /// <summary>
        /// Every body's spin slows a little in the air too (a second); what stops a rolling thing is the ground's rolling
        /// resistance (<see cref="PhysicsRolling"/>), not this.
        /// </summary>
        public const float AngularDamping = 0.35f;

        /// <summary>How near the floor (cells) an item's lowest point counts as landed.</summary>
        public const float FloorTouch = 0.05f;

        /// <summary>Steps the stage may take to settle before the first shot (it rests sooner).</summary>
        public const int SettleSteps = 240;

        private static readonly object TableTag = new object(), FloorTag = new object();

        private readonly IReadOnlyList<PhysicsStage> _stages;
        private readonly List<PhysicsItem> _items = new List<PhysicsItem>();
        private readonly List<PhysicsHit> _hits = new List<PhysicsHit>();
        private readonly List<PhysicsThud> _thuds = new List<PhysicsThud>();
        private readonly List<PhysicsItem> _pending = new List<PhysicsItem>();
        private readonly Impacts _impacts;
        private readonly PhysicsRolling _rolling;
        private World _world;
        private RigidBody? _target;
        private JVector _targetPoint;
        private bool _striking;
        private float _accumulator;
        private int _shotSteps;
        private bool _damage;
        private int _nextId;

        public SlingshotPhysicsGame()
            : this(PhysicsItems.Stages)
        {
        }

        /// <summary>A game on its own stages (tests use small tables), from <paramref name="stage"/> (the bot replays a stage from its start).</summary>
        public SlingshotPhysicsGame(IReadOnlyList<PhysicsStage> stages, int stage = 0)
        {
            _stages = stages;
            _impacts = new Impacts(this);
            _rolling = new PhysicsRolling(_items);
            _world = new World();
            Acorns = StartAcorns;
            Load(stage);
        }

        ~SlingshotPhysicsGame()
        {
            _world.Dispose();
        }

        /// <summary>The stage on the table (0-based), and whether the last one is won.</summary>
        public int Stage { get; private set; }

        public bool Finished { get; private set; }

        public int Acorns { get; private set; }

        public int StageCount => _stages.Count;

        public IReadOnlyList<PhysicsStage> Stages => _stages;

        /// <summary>Whether nothing is left on the table after the last shot, and the next stage waits for <see cref="NextStage"/>.</summary>
        public bool StageCleared { get; private set; }

        public PhysicsStage Current => _stages[Stage];

        /// <summary>The game's clock in seconds: it runs on through <see cref="Advance"/> between shots too (the debris' time), while the world stands still.</summary>
        public float Time { get; private set; }

        /// <summary>The fixed steps the world has taken in shots since the game began (the determinism tests compare them).</summary>
        public int Steps { get; private set; }

        /// <summary>Whether a shot is playing (the acorn flies, the world steps; no new shot until it ends).</summary>
        public bool Busy { get; private set; }

        /// <summary>The items on the table (every one has to go), in their order at the stage's start.</summary>
        public IReadOnlyList<PhysicsItem> Items => _items;

        /// <summary>The hits of the current or last shot, in time order (the screen's sounds, flashes and debris).</summary>
        public IReadOnlyList<PhysicsHit> Hits => _hits;

        /// <summary>The harmless hard knocks of the current or last shot (the screen's dust and shake).</summary>
        public IReadOnlyList<PhysicsThud> Thuds => _thuds;

        /// <summary>The items the current or last shot took off the table (broke, or knocked off).</summary>
        public int Broken
        {
            get
            {
                int n = 0;
                foreach (PhysicsHit hit in _hits)
                {
                    n += hit.Broke ? 1 : 0;
                }

                return n;
            }
        }

        /// <summary>
        /// The current or last shot's strike: the view-plane point it was aimed at (U, V), the world point it strikes (X, Y, Z:
        /// on the struck item's surface, or where the line leaves the table's back for a miss), when it was fired and when it
        /// strikes (the game's clock), and whether it has struck (null before the first shot). The page flies the acorn along it.
        /// </summary>
        public (float U, float V, float X, float Y, float Z, float FiredAt, float StrikeAt, bool Struck)? Strike { get; private set; }

        /// <summary>The item the last strike hit (its id), or −1: a miss, or not yet.</summary>
        public int StruckId { get; private set; } = -1;

        public void AddAcorns(int count) => Acorns += Math.Max(0, count);

        /// <summary>The next stage onto the table once this one is cleared; past the last one the game is finished.</summary>
        public void NextStage()
        {
            if (!StageCleared || Busy)
            {
                return;
            }

            if (Stage + 1 >= _stages.Count)
            {
                Finished = true;
                return;
            }

            Load(Stage + 1);
        }

        /// <summary>
        /// Shoots an acorn at the view-plane point (<paramref name="u"/>, <paramref name="v"/>) (<see cref="PhysicsView"/>): it
        /// strikes the first item on the viewer's line through it after <see cref="FlightSeconds"/>. False when no acorn is
        /// left, a shot plays, or the stage is cleared. The world steps on through <see cref="Advance"/>.
        /// </summary>
        public bool FireAt(float u, float v)
        {
            if (Acorns <= 0 || Busy || StageCleared || Finished || !float.IsFinite(u) || !float.IsFinite(v))
            {
                return false;
            }

            Acorns--;
            _hits.Clear();
            _thuds.Clear();
            _accumulator = 0f;
            _shotSteps = 0;
            StruckId = -1;
            foreach (PhysicsItem item in _items)
            {
                item.LastDamage = -1;
                item.LastThud = -1;
                item.Unsettle();
            }

            // Nothing moves between shots, so the line finds now what the acorn strikes when it lands.
            (float X, float Y, float Z) point;
            if (ItemAt(u, v) is { } found)
            {
                _target = found.Item.Body;
                point = (found.X, found.Y, found.Z);
            }
            else
            {
                _target = null;
                float depth = (PhysicsView.Back - (v * Sin)) / Cos;
                point = PhysicsView.Unproject(u, v, Math.Max(0f, depth));
            }

            _targetPoint = new JVector(point.X, point.Y, point.Z);
            Strike = (u, v, point.X, point.Y, point.Z, Time, Time + FlightSeconds, false);
            _striking = true;
            _damage = true;
            Busy = true;
            return true;
        }

        /// <summary>
        /// Moves the game's clock on by <paramref name="seconds"/> of the screen's time: during a shot the world takes the fixed
        /// steps that fit (at most <see cref="MaxStepsPerAdvance"/>, the rest carried over), between shots it stands still. A
        /// time that is not a finite positive number moves nothing (a NaN would stop the clock for good).
        /// </summary>
        public void Advance(float seconds)
        {
            if (!float.IsFinite(seconds) || seconds <= 0f)
            {
                return;
            }

            if (!Busy)
            {
                Time += seconds;
                return;
            }

            _accumulator += seconds;
            int steps = 0;
            while (Busy && _accumulator >= Step && steps < MaxStepsPerAdvance)
            {
                _accumulator -= Step;
                StepOnce();
                steps++;
            }

            if (!Busy)
            {
                // The shot ended inside this frame: the rest of the frame is the clock's, not the world's.
                Time += _accumulator;
                _accumulator = 0f;
            }
            else if (_accumulator > Step * MaxStepsPerAdvance)
            {
                _accumulator = Step * MaxStepsPerAdvance;
            }
        }

        /// <summary>Plays the shot to its end at once (tests, the bots and the preview's setup).</summary>
        public void RunShot()
        {
            while (Busy)
            {
                StepOnce();
            }
        }

        /// <summary>
        /// The item a strike at the view-plane point (<paramref name="u"/>, <paramref name="v"/>) would hit: the front-most item
        /// surface on the viewer's line through it (a cast against every item's solids, each hit checked to lie on its solid,
        /// <see cref="OnSolid"/>), and the world point it meets; null: a miss.
        /// </summary>
        public (PhysicsItem Item, float X, float Y, float Z)? ItemAt(float u, float v)
        {
            if (!float.IsFinite(u) || !float.IsFinite(v))
            {
                return null;
            }

            (float ox, float oy, float oz) = PhysicsView.Unproject(u, v, -RayStart);
            (float dx, float dy, float dz) = PhysicsView.Direction;
            JVector origin = new JVector(ox, oy, oz), direction = new JVector(dx, dy, dz);
            PhysicsItem? best = null;
            float nearest = float.MaxValue;
            foreach (PhysicsItem item in _items)
            {
                foreach (RigidBodyShape shape in item.Body.Shapes)
                {
                    if (shape.RayCast(origin, direction, out _, out float lambda) && lambda < nearest && OnSolid(shape, origin, direction, lambda))
                    {
                        nearest = lambda;
                        best = item;
                    }
                }
            }

            if (best == null)
            {
                return null;
            }

            JVector hit = origin + (direction * nearest);
            return (best, hit.X, hit.Y, hit.Z);
        }

        /// <summary>
        /// The tests' check that nothing was left frozen in the air: wakes every item, lets the world run <paramref name="seconds"/>
        /// more without damage, and gives the farthest any item dropped (cells). Something frozen on its way off drops to the
        /// floor; what rests on the table, or on what holds it up, settles a little at most. The table is no longer the game's
        /// after it (only for a game at its end).
        /// </summary>
        internal float DropWhenWoken(float seconds)
        {
            var start = new List<float>();
            foreach (PhysicsItem item in _items)
            {
                start.Add(item.Body.Position.Y);
                item.Body.SetActivationState(true);
            }

            _damage = false;
            _world.AllowDeactivation = false;
            for (int i = 0; i < StepsOf(seconds); i++)
            {
                _world.Step(Step, false);
            }

            float most = 0f;
            for (int i = 0; i < _items.Count; i++)
            {
                most = Math.Max(most, start[i] - _items[i].Body.Position.Y);
            }

            return most;
        }

        /// <summary>
        /// The tests' push on the whole table: every item set moving at (<paramref name="vx"/>, <paramref name="vz"/>) cells a
        /// second along it, as if the table had been knocked under them, then <paramref name="seconds"/> of the world without
        /// damage. The table is no longer the game's after it.
        /// </summary>
        internal void Nudge(float vx, float vz, float seconds)
        {
            foreach (PhysicsItem item in _items)
            {
                item.Body.SetActivationState(true);
                item.Body.Velocity = new JVector(vx, 0f, vz);
            }

            _damage = false;
            _world.AllowDeactivation = false;
            for (int i = 0; i < StepsOf(seconds); i++)
            {
                _world.Step(Step, false);
            }
        }

        /// <summary>The tests' drop: the first item from <paramref name="height"/> cells over where it stands; how far it comes back up after its first landing.</summary>
        internal float Bounce(float height)
        {
            RigidBody body = _items[0].Body;
            float rest = body.Position.Y, back = 0f;
            body.SetActivationState(true);
            body.Position += new JVector(0f, height, 0f);
            body.Velocity = JVector.Zero;
            _damage = false;
            bool landed = false;
            for (int i = 0; i < StepsOf(4f); i++)
            {
                _world.Step(Step, false);
                landed |= body.Position.Y < rest + 0.03f;
                back = landed ? Math.Max(back, body.Position.Y - rest) : 0f;
            }

            return back;
        }

        /// <summary>
        /// The tests' tilt of the whole table: leaned slowly over to <paramref name="degrees"/> toward (<paramref name="x"/>,
        /// <paramref name="z"/>) and held there, without damage. What stands well inside what carries it stays; what barely holds
        /// falls. The table is no longer the game's after it.
        /// </summary>
        internal void Lean(float degrees, float x, float z)
        {
            _damage = false;
            _world.AllowDeactivation = false;
            foreach (PhysicsItem item in _items)
            {
                item.Body.SetActivationState(true);
            }

            for (int i = 1; i <= 180; i++)
            {
                double lean = degrees * Math.PI / 180.0 * Math.Min(1.0, i / 90.0);
                float along = Gravity * (float)Math.Sin(lean);
                _world.Gravity = new JVector(along * x, -Gravity * (float)Math.Cos(lean), along * z);
                _world.Step(Step, false);
            }

            _world.Gravity = new JVector(0f, -Gravity, 0f);
        }

        /// <summary>Whether everything stands still: every item slower than <see cref="CalmSpeed"/> (or asleep).</summary>
        public bool Calm()
        {
            foreach (PhysicsItem item in _items)
            {
                if (Faster(item, CalmSpeed))
                {
                    return false;
                }
            }

            return true;
        }

        public void Dispose()
        {
            _world.Dispose();
            GC.SuppressFinalize(this);
        }

        /// <summary>How far in front of the viewer's plane through the scene's middle the strike's line starts (cells).</summary>
        private const float RayStart = 30f;

        /// <summary>
        /// The farthest a strike's line reaches (cells from its start: through the scene and well past it), and how far off its
        /// solid (cells) a cast's hit may lie and still count.
        /// </summary>
        private const float RayReach = (2f * RayStart) + (2f * OffZ), RayPad = 2e-3f;

        /// <summary>
        /// Whether a cast's hit (<paramref name="lambda"/> along the line from <paramref name="origin"/>) lies on the solid it hit.
        /// Jitter2's cast (GJK) also reports a hit when it gives up on a line that only grazes a solid, its point then far off in
        /// the scene (millions of cells): a hit counts only within the line's reach, inside the solid's box as it stands, and no
        /// farther from the solid than <see cref="RayPad"/> (its distance measured between the point and the solid).
        /// </summary>
        private static bool OnSolid(RigidBodyShape shape, in JVector origin, in JVector direction, float lambda)
        {
            if (!(lambda >= 0f && lambda <= RayReach))
            {
                return false;
            }

            RigidBody body = shape.RigidBody;
            JQuaternion orientation = body.Orientation;
            JVector position = body.Position, at = origin + (direction * lambda);
            shape.CalculateBoundingBox(orientation, position, out JBoundingBox box);
            if (at.X < box.Min.X - RayPad || at.Y < box.Min.Y - RayPad || at.Z < box.Min.Z - RayPad
                || at.X > box.Max.X + RayPad || at.Y > box.Max.Y + RayPad || at.Z > box.Max.Z + RayPad)
            {
                return false;
            }

            // Separated: false only when the point touches the solid (or the search stalls on it).
            JQuaternion identity = JQuaternion.Identity;
            bool apart = NarrowPhase.Distance(new PointSupport(), shape, identity, orientation, at, position, out _, out _, out _, out float gap);
            return !apart || gap <= RayPad;
        }

        private static readonly float Cos = (float)Math.Cos(PhysicsView.Pitch), Sin = (float)Math.Sin(PhysicsView.Pitch);

        private static bool Faster(PhysicsItem item, float speed)
        {
            RigidBody body = item.Body;
            if (!body.IsActive)
            {
                return false;
            }

            // Its centre's speed, or its rim's as it turns.
            JVector v = body.Velocity, w = body.AngularVelocity;
            float reach = Math.Max(item.Width, Math.Max(item.Height, item.Depth)) / 2f;
            return v.LengthSquared() > speed * speed || w.LengthSquared() * reach * reach > speed * speed;
        }

        /// <summary>The steps of a shot that ran into <see cref="CapSeconds"/> (the tests).</summary>
        internal static int CapSteps => StepsOf(FlightSeconds) + StepsOf(CapSeconds);

        /// <summary>A length of time in whole fixed steps: the rules time a shot by its steps, so the float clock's size never matters.</summary>
        private static int StepsOf(float seconds) => (int)Math.Round(seconds / Step);

        /// <summary>One fixed step: the acorn strikes when its flight is over; the world moves, impacts are counted, broken and fallen items go, and the shot's end is checked.</summary>
        private void StepOnce()
        {
            Steps++;
            _shotSteps++;
            Time += Step;
            if (_striking)
            {
                if (Strike is { } strike && _shotSteps >= StepsOf(FlightSeconds))
                {
                    // The page's clock for the flash: the strike happens now, whatever rounding the clock carries.
                    StrikeNow();
                    Strike = (strike.U, strike.V, strike.X, strike.Y, strike.Z, strike.FiredAt, Time, true);
                    _striking = false;
                }

                // The acorn is still in the air: the table waits for it.
                return;
            }

            _world.Step(Step, false);
            if (_damage)
            {
                AfterStep();
            }
        }

        /// <summary>
        /// The acorn strikes the point, and moves only what it hits: a breakable item loses one hit, and its last hit pops it
        /// where it stands (no push, so nothing round it moves); anything else is shoved at the point along the acorn's way from
        /// the pouch (its rise kept by <see cref="Lift"/>), its speed held between <see cref="MinStrikeSpeed"/> and
        /// <see cref="MaxStrikeSpeed"/>. A miss does nothing.
        /// </summary>
        private void StrikeNow()
        {
            PhysicsItem? struck = _target?.Tag as PhysicsItem;
            if (struck == null || !_items.Contains(struck))
            {
                StruckId = -1;
                return;
            }

            StruckId = struck.Id;
            struck.Struck++;
            RigidBody body = struck.Body;
            float speed = Math.Max(MinStrikeSpeed, Math.Min(MaxStrikeSpeed, StrikeImpulse / body.Mass));
            if (struck.Spec.Breakable)
            {
                Damage(struck, PhysicsBreakCause.Acorn, speed);
                if (struck.Hp <= 0)
                {
                    ApplyPending();
                    return;
                }
            }
            else
            {
                // What never breaks only rings: a hit the page flashes and sounds, its hits left unchanged.
                struck.HitAt = Time;
                _hits.Add(HitOf(struck, speed, PhysicsBreakCause.Acorn));
            }

            JVector low = new JVector(float.MaxValue), high = new JVector(float.MinValue);
            foreach (RigidBodyShape shape in body.Shapes)
            {
                low = JVector.Min(low, shape.WorldBoundingBox.Min);
                high = JVector.Max(high, shape.WorldBoundingBox.Max);
            }

            JVector way = _targetPoint - new JVector(PouchX, PouchY, PouchZ);

            // Pushed no higher than its sweet spot: struck above it, a thing would kick its foot out towards the viewer and hop; at
            // it, it tips cleanly over its back edge (the owner's word of 2026-12-14: "it jumps"). Its centre of percussion over
            // its foot is h + I/(m·h): h its middle's height, I its inertia about the level axis across the push.
            JVector across = JVector.Normalize(new JVector(way.Z, 0f, -way.X));
            float h = Math.Max(0.01f, body.Position.Y - low.Y), turn = 1f / JVector.Dot(across, JVector.Transform(across, body.Data.InverseInertiaWorld));
            float sweet = low.Y + (SweetSpot * (h + (turn / (body.Mass * h))));

            // The point on its solid (ItemAt found it there), held to its box all the same: the push's arm is never longer than the thing.
            JVector pad = new JVector(StrikePad);
            JVector at = JVector.Max(low - pad, JVector.Min(high + pad, _targetPoint));
            at = new JVector(at.X, Math.Min(at.Y, sweet), at.Z);
            way = JVector.Normalize(new JVector(way.X, way.Y * Lift, way.Z));
            body.ApplyImpulse(way * (speed * body.Mass), at, true);
        }

        private void AfterStep()
        {
            foreach (PhysicsItem item in _items)
            {
                if (item.Hp <= 0)
                {
                    continue;
                }

                // Off the table: down on the floor (it lands and breaks where it lands), or flown far off.
                float lowest = float.MaxValue;
                foreach (RigidBodyShape shape in item.Body.Shapes)
                {
                    lowest = Math.Min(lowest, shape.WorldBoundingBox.Min.Y);
                }

                float x = item.X, z = item.Z;
                if (lowest <= PhysicsView.FloorY + FloorTouch || x < -OffX || x > PhysicsView.TableWidth + OffX || Math.Abs(z) > OffZ)
                {
                    item.Hp = 0;
                    JVector v = item.Body.Velocity;
                    _hits.Add(HitOf(item, v.Length(), PhysicsBreakCause.Fall));
                    _pending.Add(item);
                }
            }

            ApplyPending();
            // Counted in whole steps from the strike (see StepsOf).
            int shot = _shotSteps - StepsOf(FlightSeconds);
            bool still = true;
            foreach (PhysicsItem item in _items)
            {
                item.Track();
                still &= item.StillSteps >= StepsOf(StillSeconds);
            }

            if ((still && shot >= StepsOf(MinShotSeconds)) || (shot >= StepsOf(CapSeconds) && !AnyFaster(CapSpeed)) || shot >= StepsOf(LastSeconds))
            {
                EndShot();
            }
        }

        private PhysicsHit HitOf(PhysicsItem item, float strength, PhysicsBreakCause cause)
        {
            JVector v = item.Body.Velocity;
            return new PhysicsHit(item.Id, item.Kind, item.Hp, item.X, item.Y, item.Z, item.Rotation, v.X, v.Y, v.Z, strength, Time, cause, item.Span);
        }

        private bool AnyFaster(float speed)
        {
            foreach (PhysicsItem item in _items)
            {
                if (Faster(item, speed))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Whether an item is on its way off the table: its centre of mass past an edge (beyond either end, past the front or the
        /// back, or under the top's plane), where the table no longer holds it up, and still moving.
        /// </summary>
        private static bool GoingOff(PhysicsItem item)
        {
            JVector c = item.Body.Position;
            bool off = c.X < 0f || c.X > PhysicsView.TableWidth || Math.Abs(c.Z) > PhysicsView.TableDepth / 2f || c.Y < 0f;
            return off && item.Body.IsActive && item.StillSteps < StepsOf(StillSeconds);
        }

        private void EndShot()
        {
            // What the end caught on its way off the table (its middle under the table's top, or still going over an edge at the
            // cap) has fallen: the floor takes it, so nothing is left hanging off the table.
            foreach (PhysicsItem item in _items)
            {
                if (item.Hp > 0 && (item.Y < 0f || GoingOff(item)))
                {
                    item.Hp = 0;
                    _hits.Add(HitOf(item, item.Body.Velocity.Length(), PhysicsBreakCause.Fall));
                    _pending.Add(item);
                }
            }

            ApplyPending();
            Freeze();
            Busy = false;
            _damage = false;
            StageCleared = _items.Count == 0;
        }

        /// <summary>The table stands still between shots: every body stops and sleeps, so waiting changes nothing.</summary>
        private void Freeze()
        {
            foreach (PhysicsItem item in _items)
            {
                item.Body.Velocity = JVector.Zero;
                item.Body.AngularVelocity = JVector.Zero;
            }

            foreach (PhysicsItem item in _items)
            {
                if (item.Body.IsActive)
                {
                    _world.ForceSleepIsland(item.Body.Island);
                }
            }
        }

        /// <summary>
        /// The broken and fallen items leave the world, popping in place (they push nothing, the owner's word of 2026-12-14):
        /// each wakes what touched it, so nothing hangs in the air where it stood.
        /// </summary>
        private void ApplyPending()
        {
            foreach (PhysicsItem item in _pending)
            {
                if (!_items.Remove(item))
                {
                    continue;
                }

                RigidBody body = item.Body;
                foreach (Arbiter arbiter in body.Contacts)
                {
                    RigidBody other = arbiter.Body1 == body ? arbiter.Body2 : arbiter.Body1;
                    if (other.MotionType == MotionType.Dynamic)
                    {
                        other.SetActivationState(true);
                    }
                }

                _world.Remove(body);
            }

            _pending.Clear();
        }

        /// <summary>
        /// A contact the narrow phase found this step: a knock costs an item a hit when the speed it takes away from that item
        /// passes its material's threshold, and lets the other body through what it breaks; a harmless hard knock is a thud.
        /// Nothing rests on what broke this step (it is gone at the step's end). Knocks on the floor are left to the fall.
        /// </summary>
        private bool Contact(RigidBodyShape shapeA, RigidBodyShape shapeB, JVector pointA, JVector pointB, JVector normal)
        {
            RigidBody a = shapeA.RigidBody, b = shapeB.RigidBody;
            PhysicsItem? ia = a.Tag as PhysicsItem, ib = b.Tag as PhysicsItem;
            if ((ia != null && ia.Hp <= 0) || (ib != null && ib.Hp <= 0))
            {
                return false;
            }

            if (!_damage || (ia == null && ib == null) || a.Tag == FloorTag || b.Tag == FloorTag)
            {
                return true;
            }

            // The closing speed along the normal (it pushes b along it, a against it), at the middle of the two points.
            JVector point = (pointA + pointB) * 0.5f;
            JVector rel = VelocityAt(b, point) - VelocityAt(a, point);
            float approach = -JVector.Dot(rel, normal);
            if (approach <= 0f)
            {
                return true;
            }

            float ma = a.MotionType == MotionType.Dynamic ? a.Mass : float.PositiveInfinity;
            float mb = b.MotionType == MotionType.Dynamic ? b.Mass : float.PositiveInfinity;
            bool broke = false;
            if (ia != null)
            {
                broke |= Impact(ia, approach * Share(mb, ma), point, mb);
            }

            if (ib != null)
            {
                broke |= Impact(ib, approach * Share(ma, mb), point, ma);
            }

            return !broke;
        }

        private static JVector VelocityAt(RigidBody body, JVector point) =>
            body.MotionType == MotionType.Dynamic ? body.Velocity + JVector.Cross(body.AngularVelocity, point - body.Position) : JVector.Zero;

        /// <summary>The share of the approach speed a body of mass <paramref name="mine"/> loses against <paramref name="other"/> (all of it against the table).</summary>
        private static float Share(float other, float mine) =>
            float.IsPositiveInfinity(other) ? 1f : float.IsPositiveInfinity(mine) ? 0f : other / (other + mine);

        /// <summary>A knock on <paramref name="item"/>: a hit over its threshold, else a thud when hard enough. True when it broke.</summary>
        private bool Impact(PhysicsItem item, float speed, JVector point, float other)
        {
            if (speed >= item.Spec.Threshold)
            {
                return Damage(item, PhysicsBreakCause.Impact, speed) && item.Hp <= 0;
            }

            if (speed >= ThudSpeed && (item.LastThud < 0 || _shotSteps - item.LastThud >= StepsOf(HitCooldown)))
            {
                // The heavier of the two shakes the page: a stone's landing more than a cup's.
                item.LastThud = _shotSteps;
                float mass = float.IsPositiveInfinity(other) ? item.Body.Mass : Math.Max(item.Body.Mass, other);
                _thuds.Add(new PhysicsThud(point.X, point.Y, point.Z, speed, mass, Time));
            }

            return false;
        }

        /// <summary>One hit off <paramref name="item"/> (none within its cooldown); a broken one leaves at the step's end. True when it took the hit.</summary>
        private bool Damage(PhysicsItem item, PhysicsBreakCause cause, float strength)
        {
            if (item.Hp <= 0 || !item.Spec.Breakable || (item.LastDamage >= 0 && _shotSteps - item.LastDamage < StepsOf(HitCooldown)))
            {
                return false;
            }

            item.LastDamage = _shotSteps;
            item.HitAt = Time;
            item.Hp--;
            _hits.Add(HitOf(item, strength, cause));
            if (item.Hp <= 0)
            {
                _pending.Add(item);
            }

            return true;
        }

        private void Load(int stage)
        {
            Stage = stage;
            StageCleared = false;
            Busy = false;
            _striking = false;
            _items.Clear();
            _hits.Clear();
            _thuds.Clear();
            _pending.Clear();
            _target = null;
            Strike = null;
            StruckId = -1;
            _world.Dispose();
            _world = new World
            {
                Gravity = new JVector(0f, -Gravity, 0f),
                SolveMode = SolveMode.Deterministic,
                SubstepCount = Substeps,
                SolverIterations = (Iterations, Relaxations),
                NarrowPhaseFilter = _impacts,
            };

            // Things resting on each other may sink this little into each other (cells), so five storeys do not settle by a hair each.
            _world.ContactSettings.AllowedPenetration = 0.004f;
            _rolling.Join(_world);
            RigidBody table = _world.CreateRigidBody();
            table.AddShape(new BoxShape(PhysicsView.TableWidth, PhysicsView.TableThickness, PhysicsView.TableDepth));
            table.Position = new JVector(PhysicsView.TableWidth / 2f, -PhysicsView.TableThickness / 2f, 0f);
            table.MotionType = MotionType.Static;
            table.Friction = PhysicsItems.ClothFriction;
            table.Restitution = PhysicsItems.ClothRestitution;
            table.Tag = TableTag;
            RigidBody floor = _world.CreateRigidBody();
            floor.AddShape(new BoxShape(PhysicsView.TableWidth + (4f * OffX), 1f, 4f * OffZ));
            floor.Position = new JVector(PhysicsView.TableWidth / 2f, PhysicsView.FloorY - 0.5f, 0f);
            floor.MotionType = MotionType.Static;
            floor.Friction = PhysicsItems.ClothFriction;
            floor.Restitution = PhysicsItems.ClothRestitution;
            floor.Tag = FloorTag;

            foreach (PhysicsPlacement place in _stages[stage].Placements)
            {
                _items.Add(CreateItem(place));
            }

            // The stage settles onto the table before the first shot, without damage, then rests asleep.
            _damage = false;
            for (int i = 0; i < SettleSteps; i++)
            {
                _world.Step(Step, false);
                if (i >= 10 && Calm())
                {
                    break;
                }
            }

            Freeze();
        }

        /// <summary>A body for a placed piece (<see cref="PhysicsBodies.Create"/>).</summary>
        private PhysicsItem CreateItem(PhysicsPlacement place)
        {
            PhysicsItemSpec spec = PhysicsItems.Of(place.Kind);
            IReadOnlyList<PhysicsPart> parts = PhysicsVolumes.Parts(place.Kind, place.Span);
            RigidBody body = PhysicsBodies.Create(_world, spec, place, parts, out JVector com);
            body.Damping = (PerStep(LinearDamping), PerStep(AngularDamping));
            body.DeactivationVelocity = (SleepSpeed, SleepSpeed);
            var item = new PhysicsItem(_nextId++, spec, place, parts, body, com);
            body.Tag = item;
            return item;
        }

        /// <summary>A damping rate a second as the share of velocity lost each step.</summary>
        private static float PerStep(float rate) => 1f - (float)Math.Exp(-rate * Step);

        /// <summary>A point as a solid (a cast's hit, for its distance from the solid it hit).</summary>
        private readonly struct PointSupport : ISupportMappable
        {
            public void SupportMap(in JVector direction, out JVector result) => result = JVector.Zero;

            public void GetCenter(out JVector point) => point = JVector.Zero;
        }

        /// <summary>The narrow phase's filter: each contact it finds goes through <see cref="Contact"/> (one thread, so in a fixed order).</summary>
        private sealed class Impacts : INarrowPhaseFilter
        {
            private readonly SlingshotPhysicsGame _game;

            public Impacts(SlingshotPhysicsGame game)
            {
                _game = game;
            }

            public bool Filter(RigidBodyShape shapeA, RigidBodyShape shapeB, ref JVector pointA, ref JVector pointB, ref JVector normal, ref float penetration) =>
                _game.Contact(shapeA, shapeB, pointA, pointB, normal);
        }
    }
}
#endif
