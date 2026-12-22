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
    /// <summary>
    /// Why an item broke or took a hit: the acorn hit it, it struck something or was struck too hard, it left the table (whole: it goes
    /// on over the ground), or it broke on the ground.
    /// </summary>
    public enum PhysicsBreakCause
    {
        Acorn,
        Impact,
        Fall,
        Ground,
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

        /// <summary>How much of it shows: 1 on the table and as it falls, toward 0 as it goes after lying on the ground.</summary>
        public float Shown { get; internal set; } = 1f;

        /// <summary>Its body, in the table's world, then (off the table) in the ground's.</summary>
        internal RigidBody Body { get; set; }

        /// <summary>The steps since it first touched the ground (−1: not yet), and since it left the table.</summary>
        internal int Lain { get; set; } = -1;

        internal int Away { get; set; }

        /// <summary>The step an acorn last struck it (−1: not in this run of shots).</summary>
        internal int LastTouch { get; set; } = -1;

        /// <summary>Which acorn that was.</summary>
        internal PhysicsAcorn? TouchedBy { get; set; }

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
        internal int StillSteps => _still.Steps;

        private PhysicsStill _still;

        internal void Track() => _still.Track(Body);

        internal void Unsettle() => _still.Reset(Body);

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

        /// <summary>Whether it took the item off the table: broken there, or gone over an edge (what breaks on the ground was gone before).</summary>
        public bool Took => Cause == PhysicsBreakCause.Fall || (Broke && Cause != PhysicsBreakCause.Ground);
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
    /// directions"; since his recordings of 2026-12-22 the engine alone decides a shot): big structures of things
    /// (<see cref="PhysicsItems"/>) on one table or two, a heavy acorn flying into the scene and striking the thing tapped, and the
    /// goal empty tables.
    /// <list type="bullet">
    /// <item><description>World cells as <see cref="PhysicsView"/> defines them: x along the tables, y up from the usual table's top,
    /// z away from the viewer, the ground at <see cref="PhysicsView.FloorY"/>. The stage names its tables
    /// (<see cref="PhysicsStage.Boards"/>): a thick top each, wherever, as wide and turned as it says, on one leg. Each item's
    /// solids are <see cref="PhysicsVolumes.Parts"/>, the same the page draws.</description></item>
    /// <item><description>A shot aims at a point of the view plane (<see cref="FireAt"/>): the acorn flies for
    /// <see cref="FlightSeconds"/> to where it, a ball, first touches the front-most thing on the viewer's line through it
    /// (<see cref="ItemAt"/>, <see cref="Approach"/>), and there becomes a body of the world (<see cref="Acorn"/>,
    /// SlingshotPhysicsAcorn.cs). From then on it only collides: nothing pushes, holds or clamps anything but
    /// <see cref="MostRise"/>. Its first strike costs what it strikes a hit; what breaks pops where it stands (no blast, the
    /// owner's word of 2026-12-14) and lets it through, slower by the pieces' share.</description></item>
    /// <item><description>Knocks between items, and against the tables, cost hits by the item's material
    /// (<see cref="PhysicsItemSpec.Threshold"/>); what an impact breaks lets the other body through (a falling boulder crushes
    /// a stack of cups).</description></item>
    /// <item><description>What sinks under the lowest table's top, or flies well past every edge, is off the table: it no longer counts and goes on in the ground's
    /// world (SlingshotPhysicsGround.cs), where it lands, breaks or lies for a second and fades. A stage is clear when nothing at
    /// all is left on its tables.</description></item>
    /// <item><description>The tables' world steps only during a shot, the ground's as long as anything is there, both in fixed
    /// steps of <see cref="Step"/> seconds, single-threaded, in Jitter2's deterministic mode; the rules count whole steps. A shot
    /// ends when everything on the tables has stood still for <see cref="StillSeconds"/> (nothing has left its place, however
    /// slowly it goes) and the acorn is done with them, so what topples plays on to its end; <see cref="CapSeconds"/> and
    /// <see cref="LastSeconds"/> are the last resorts. Then every body on them stops and sleeps, so waiting changes nothing, and
    /// nothing is left frozen in the air or half way over.</description></item>
    /// </list>
    /// Engine-free; the same build and the same shots give the same table, bit for bit. Dispose it (or let the finalizer) to
    /// free the physics world's memory.
    /// </summary>
    public sealed partial class SlingshotPhysicsGame : IDisposable
    {
        /// <summary>
        /// The acorns the game starts with (the precomputed slingshot keeps its own <see cref="SlingshotGame.StartAcorns"/>): two,
        /// the owner's word of 2026-12-15 ("at the start we give 2 acorns; then the player gets them for passing levels", the
        /// earning to come later). The six tables of the building set take a new player (tools/slingshot-physics' casual bot,
        /// two hundred seeds) about 59 acorns in all, 7 to 14 a table; until levels pay acorns the test button adds
        /// <see cref="SlingshotGame.TestAcorns"/> more.
        /// </summary>
        public const int StartAcorns = 2;

        /// <summary>The fixed step and the most steps one <see cref="Advance"/> takes (a slow frame does not spiral).</summary>
        public const float Step = 1f / 60f;

        public const int MaxStepsPerAdvance = 15;

        /// <summary>
        /// Gravity, in cells a second squared: a fall of two cells takes two thirds of a second, so things have weight, and a big
        /// collapse still unfolds over two to three seconds and can be followed. A fall of h cells lands at √(2·g·h); the
        /// materials' thresholds are set by it (<see cref="PhysicsItems.ThresholdOf"/>).
        /// </summary>
        public const float Gravity = 9f;

        /// <summary>The solver: substeps a step, and its iterations and relaxation sweeps a substep (stacks stand rock still).</summary>
        public const int Substeps = 4, Iterations = 6, Relaxations = 2;

        /// <summary>
        /// How far (cells) anything may go before the world looks again what it touches. A thing struck by the acorn goes at up to a
        /// dozen cells a second, a fifth of a cell a step: looked for once a step, it was half inside the one behind it before the two met,
        /// and they stayed so for a tenth of a second. So a step in which something is that fast is cut into <see cref="Substeps"/>
        /// slices at the most, each with its share of the substeps (<see cref="StepWorld"/>).
        /// </summary>
        public const float Reach = 0.05f;

        /// <summary>How far into the scene (z) an acorn that flies past everything has faded behind the owner's table pictures (the page's; the tables as objects need it no more, and the game lets anything go on to <see cref="GroundReach"/>).</summary>
        public const float OffZ = 9f;

        /// <summary>The acorn's flight from the pouch into the scene, to the point it strikes.</summary>
        public const float FlightSeconds = 0.2f;

        /// <summary>
        /// The pouch the acorn flies from: under the table's middle, in front of it and below its top, so the acorn's way runs
        /// into the scene, a little up, and sideways as far as the aim is from the middle.
        /// </summary>
        public const float PouchX = PhysicsView.Mid, PouchY = -1.5f, PouchZ = -(PhysicsView.TableDepth / 2f) - 6f;

        /// <summary>
        /// A shot ends once everything has stood still for <see cref="StillSeconds"/> and at least <see cref="MinShotSeconds"/>
        /// passed after the strike. Still is judged by the way a thing goes, never by its speed
        /// (<see cref="PhysicsItem.StillSteps"/>): it has not left where it stood by more than <see cref="StillMove"/> (cells, or
        /// radians) in that time. (A thing just past its balance starts to topple slower than any speed that would do for a pile
        /// at rest, and used to be frozen leaning.)
        /// </summary>
        public const float StillSeconds = 0.4f, MinShotSeconds = 0.4f, StillMove = 0.005f;

        /// <summary>
        /// A shot this long after the strike ends as soon as nothing is faster than <see cref="CapSpeed"/> (a pile that still
        /// creeps), and at <see cref="LastSeconds"/> whatever moves, which takes what is still on its way over an edge as fallen:
        /// the last resorts. Rolling resistance and grip bring nearly every shot to rest long before.
        /// </summary>
        public const float CapSeconds = 7f, CapSpeed = 0.1f, LastSeconds = 11f;

        /// <summary>
        /// The fastest a thing rises (cells a second): a third of a building thing (0.22 cells) in the air, as light things do in the owner's
        /// recordings. The one hand-made limit left (the owner's word of 2026-12-14: "it jumps"): without it a few shots in a hundred at a
        /// pack of light things throw one of them up by a cell and more, wedged up by the acorn or by what falls on its rim.
        /// </summary>
        public const float MostRise = 2f;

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
        private readonly List<RigidBody> _boards = new List<RigidBody>();
        private float _low, _high, _left, _right, _front, _back;
        private float _accumulator;
        private int _shotSteps, _struckLast;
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
            _rolling = new PhysicsRolling(_items, _acorns);
            _groundImpacts = new GroundImpacts(this);
            _groundRolling = new PhysicsRolling(_fallen, _spent);
            _world = new World();
            _ground = new World();
            Acorns = StartAcorns;
            Load(stage);
        }

        ~SlingshotPhysicsGame()
        {
            _world.Dispose();
            _ground.Dispose();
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

        /// <summary>The tables the stage stands on, one or two.</summary>
        public IReadOnlyList<PhysicsBoard> Boards => _stages[Stage].Boards;

        /// <summary>The game's clock in seconds: it runs on through <see cref="Advance"/> between shots too (the debris' time), while the world stands still.</summary>
        public float Time { get; private set; }

        /// <summary>The fixed steps the world has taken in shots since the game began (the determinism tests compare them).</summary>
        public int Steps { get; private set; }

        /// <summary>Whether shots are playing (an acorn flies, the tables' world steps). A new one may join them (<see cref="Shots"/>).</summary>
        public bool Busy { get; private set; }

        /// <summary>The items on the table (every one has to go), in their order at the stage's start.</summary>
        public IReadOnlyList<PhysicsItem> Items => _items;

        /// <summary>The hits of the current or last run of shots, in time order (the screen's sounds, flashes and debris).</summary>
        public IReadOnlyList<PhysicsHit> Hits => _hits;

        /// <summary>The harmless hard knocks of the current or last run of shots (the screen's dust and shake).</summary>
        public IReadOnlyList<PhysicsThud> Thuds => _thuds;

        /// <summary>The items the current or last run of shots took off the table (broken on it, or gone over an edge).</summary>
        public int Broken
        {
            get
            {
                int n = 0;
                foreach (PhysicsHit hit in _hits)
                {
                    n += hit.Took ? 1 : 0;
                }

                return n;
            }
        }

        /// <summary>
        /// The last shot's strike: the view-plane point it was aimed at (U, V), the world point it strikes (X, Y, Z:
        /// on the struck item's surface, or where the line leaves the table's back for a miss), when it was fired and when it
        /// strikes (the game's clock), and whether it has struck (null before the first shot). The page flies each acorn of <see cref="Shots"/> to
        /// its <see cref="PhysicsShot.From"/> and from the strike on draws it where it is (<see cref="Acting"/>).
        /// </summary>
        public (float U, float V, float X, float Y, float Z, float FiredAt, float StrikeAt, bool Struck)? Strike =>
            _shots.Count > 0 && _shots[_shots.Count - 1] is { } s ? (s.U, s.V, s.X, s.Y, s.Z, s.FiredAt, s.StrikeAt, s.Struck) : ((float, float, float, float, float, float, float, bool)?)null;

        /// <summary>The item the last shot hit (its id), or −1: a miss, or not yet.</summary>
        public int StruckId => _shots.Count > 0 ? _shots[_shots.Count - 1].StruckId : -1;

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
        /// strikes the first item on the viewer's line through it after <see cref="FlightSeconds"/> (through a gap narrower than
        /// the acorn, the first one the acorn brushes), and goes on from there as a body. What the shots before it set moving goes on
        /// meanwhile. False when no acorn is left or the table is empty. The world steps on through <see cref="Advance"/>.
        /// </summary>
        public bool FireAt(float u, float v)
        {
            var found = Cast(u, v);
            return Fire(u, v, found?.Item, found?.At ?? default);
        }

        /// <summary>
        /// Moves the game's clock on by <paramref name="seconds"/> of the screen's time: during a shot the world takes the fixed
        /// steps that fit (at most <see cref="MaxStepsPerAdvance"/>, the rest carried over), between shots the table stands still and only what
        /// rolls or lies on the ground goes on. A
        /// time that is not a finite positive number moves nothing (a NaN would stop the clock for good).
        /// </summary>
        public void Advance(float seconds)
        {
            if (!float.IsFinite(seconds) || seconds <= 0f)
            {
                return;
            }

            if (!Busy && !GroundBusy)
            {
                Time += seconds + _accumulator;
                _accumulator = 0f;
                return;
            }

            _accumulator += seconds;
            int steps = 0;
            while ((Busy || GroundBusy) && _accumulator >= Step && steps < MaxStepsPerAdvance)
            {
                _accumulator -= Step;
                if (Busy)
                {
                    StepOnce();
                }
                else
                {
                    // Between shots only what is off the table goes on.
                    Time += Step;
                    StepGround();
                }

                steps++;
            }

            if (!Busy && !GroundBusy)
            {
                // It ended inside this frame: the rest of the frame is the clock's, not the world's.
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
        public (PhysicsItem Item, float X, float Y, float Z)? ItemAt(float u, float v) =>
            Cast(u, v) is { } hit ? (hit.Item, hit.At.X, hit.At.Y, hit.At.Z) : null;

        /// <summary>The table nearest to a place along the page.</summary>
        internal PhysicsBoard Nearest(float x)
        {
            PhysicsBoard nearest = Boards[0];
            foreach (PhysicsBoard board in Boards)
            {
                nearest = Math.Abs(x - board.X) < Math.Abs(x - nearest.X) ? board : nearest;
            }

            return nearest;
        }

        /// <summary><see cref="ItemAt"/> with the way its surface faces there (out of the item) and how far along the viewer's line it is.</summary>
        private (PhysicsItem Item, JVector At, JVector Normal, float Along)? Cast(float u, float v, PhysicsItem? only = null)
        {
            if (!float.IsFinite(u) || !float.IsFinite(v))
            {
                return null;
            }

            ((float ox, float oy, float oz), (float dx, float dy, float dz)) = PhysicsView.Ray(u, v, RayStart);
            JVector origin = new JVector(ox, oy, oz), direction = new JVector(dx, dy, dz);
            PhysicsItem? best = null;
            float nearest = float.MaxValue;
            JVector normal = -direction;
            foreach (PhysicsItem item in _items)
            {
                if (only != null && item != only)
                {
                    continue;
                }

                foreach (RigidBodyShape shape in item.Body.Shapes)
                {
                    if (shape.RayCast(origin, direction, out JVector faces, out float lambda) && lambda < nearest && OnSolid(shape, origin, direction, lambda))
                    {
                        nearest = lambda;
                        best = item;
                        normal = JVector.Dot(faces, direction) < 0f ? JVector.Normalize(faces) : -direction;
                    }
                }
            }

            if (best == null)
            {
                return null;
            }

            return (best, origin + (direction * nearest), normal, nearest);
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
                StepWorld(_world, 1);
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
                StepWorld(_world, 1);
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
                StepWorld(_world, 1);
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
                StepWorld(_world, 1);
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
            _ground.Dispose();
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

        private static bool Faster(PhysicsItem item, float speed) => item.Body.IsActive && Speed(item) > speed;

        /// <summary>How fast a thing goes: its centre, or its rim as it turns, whichever is faster (cells a second).</summary>
        private static float Speed(PhysicsItem item)
        {
            float reach = Math.Max(item.Width, Math.Max(item.Height, item.Depth)) / 2f;
            return Math.Max(item.Body.Velocity.Length(), item.Body.AngularVelocity.Length() * reach);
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
            StepGround();
            bool struck = false;
            for (int i = 0; i < _shots.Count; i++)
            {
                if (!_shots[i].Struck && _shotSteps - _shots[i].FiredStep >= StepsOf(FlightSeconds))
                {
                    Arrive(_shots[i]);
                }

                struck |= _shots[i].Struck;
            }

            if (!struck)
            {
                // The first acorn is still in the air: the table waits for it.
                return;
            }

            StepWorld(_world, SlicesOf(_items, _acorns), MoveAcorns, AfterSlice);
            _worldSteps++;
            for (int i = 0; i < _shots.Count; i++)
            {
                if (!_shots[i].Struck)
                {
                    Follow(_shots[i]);
                }
            }

            if (_damage)
            {
                TrackAcorns();
                AfterStep();
            }
        }

        /// <summary>
        /// One fixed step of a world in <paramref name="slices"/> of it (1, 2 or 4): what touches what is found anew for each, while a substep is as
        /// long as ever, so the solver holds a pile the same way. <paramref name="before"/> and <paramref name="after"/> go round each slice.
        /// </summary>
        private void StepWorld(World world, int slices, Action<float>? before = null, Action? after = null)
        {
            float slice = Step / slices;
            world.SubstepCount = Substeps / slices;
            foreach (RigidBody body in world.RigidBodies)
            {
                body.Damping = (PerStep(LinearDamping, slice), PerStep(AngularDamping, slice));
            }

            for (int i = 0; i < slices; i++)
            {
                before?.Invoke(slice);
                world.Step(slice, false);
                after?.Invoke();
            }
        }

        /// <summary>
        /// After each slice: what broke in it is gone at once, while the world still knows what leaned on it, so that wakes and falls; and the
        /// acorn is slower by the pieces' share before it goes on.
        /// </summary>
        private void AfterSlice()
        {
            PassThrough();
            ApplyPending();
        }

        /// <summary>How many slices a step takes so that nothing goes farther than about <see cref="Reach"/> in one.</summary>
        private static int SlicesOf(IReadOnlyList<PhysicsItem> items, IReadOnlyList<PhysicsAcorn>? acorns)
        {
            float fastest = 0f;
            for (int i = 0; i < (acorns?.Count ?? 0); i++)
            {
                fastest = Math.Max(fastest, acorns![i].Body?.Velocity.Length() ?? 0f);
            }

            for (int i = 0; i < items.Count; i++)
            {
                fastest = Math.Max(fastest, items[i].Body.IsActive ? Speed(items[i]) : 0f);
            }

            float far = fastest * Step;
            return far <= Reach ? 1 : far <= 2f * Reach ? 2 : Substeps;
        }

        private void AfterStep()
        {
            foreach (PhysicsItem item in _items)
            {
                if (item.Hp <= 0)
                {
                    continue;
                }

                JVector v = item.Body.Velocity;
                if (v.Y > MostRise)
                {
                    item.Body.Velocity = new JVector(v.X, MostRise, v.Z);
                }

                if (Off(item.Body.Position))
                {
                    _off.Add(item);
                }
            }

            foreach (PhysicsItem item in _off)
            {
                Drop(item);
            }

            _off.Clear();
            bool still = _acorns.Count == 0;
            foreach (PhysicsItem item in _items)
            {
                item.Track();
                still &= item.StillSteps >= StepsOf(StillSeconds);
            }

            if (Flying)
            {
                if (_items.Count == 0 && !_forgiven)
                {
                    _forgiven = true;
                    Forgive();
                }

                // An acorn is on its way: nothing ends, stops or is taken off before it has struck.
                return;
            }

            // Counted in whole steps from the last strike (see StepsOf).
            int shot = _shotSteps - _struckLast;

            bool last = shot >= StepsOf(LastSeconds);
            if ((still && shot >= StepsOf(MinShotSeconds)) || (shot >= StepsOf(CapSeconds) && !AnyFaster(CapSpeed)) || last)
            {
                EndShot(last);
            }
        }

        private readonly List<PhysicsItem> _off = new List<PhysicsItem>();

        /// <summary>Whether the acorns in the air as this table was emptied were given back (<see cref="Forgive"/>).</summary>
        private bool _forgiven;

        /// <summary>
        /// Whether something is off the tables: its weight lower than any one's top, where nothing holds it up any more, or so far past
        /// all their edges (<see cref="Aside"/>) that it touches nothing on them again, however high it still flies. Between a higher table and
        /// a lower one it is off as soon as its weight hangs beside both under the higher one's top: a long thing caught there leans on their
        /// sides for good, and no acorn moved it (a churn took thirty-five).
        /// </summary>
        private bool Off(in JVector at) => at.Y < _low || (at.Y < _high && Beside(at)) || at.X < _left - Aside || at.X > _right + Aside || at.Z < _front - Aside || at.Z > _back + Aside;

        /// <summary>Whether a place lies over none of the tables' tops.</summary>
        private bool Beside(in JVector at)
        {
            foreach (PhysicsBoard board in Boards)
            {
                if (board.Over(at.X, at.Z))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>More than half the length of the longest thing, and the acorn beside it (cells).</summary>
        private const float Aside = 1.5f;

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
        /// Whether an item is on its way off its table: its centre of mass past the edges of every one, nothing under it on both sides that
        /// holds it up (a lintel from one table to the other lies over neither), and still moving.
        /// </summary>
        internal bool GoingOff(PhysicsItem item)
        {
            JVector c = item.Body.Position;
            foreach (PhysicsBoard board in Boards)
            {
                if (board.Over(c.X, c.Z) && c.Y >= board.Y)
                {
                    return false;
                }
            }

            return item.Body.IsActive && item.StillSteps < StepsOf(StillSeconds) && !Borne(item.Body);
        }

        /// <summary>Whether a body lies on what is under it: the places that press up against it stand all round its centre of mass, so it cannot tip.</summary>
        private static bool Borne(RigidBody body)
        {
            var ways = new List<double>();
            foreach (Arbiter arbiter in body.Contacts)
            {
                ref ContactData data = ref arbiter.Handle.Data;
                bool first = arbiter.Body1 == body;

                // The normal goes from the first body into the second: up into this one, what is under it carries.
                if ((first ? -data.Normal.Y : data.Normal.Y) < 0.5f)
                {
                    continue;
                }

                for (int k = 0; k < 4; k++)
                {
                    if ((data.UsageMask & (1u << k)) != 0)
                    {
                        JVector at = arbiter.Body1.Position + (k == 0 ? data.Contact0 : k == 1 ? data.Contact1 : k == 2 ? data.Contact2 : data.Contact3).RelativePosition1 - body.Position;
                        ways.Add(Math.Atan2(at.Z, at.X));
                    }
                }
            }

            ways.Sort();
            double widest = ways.Count == 0 ? 2.0 * Math.PI : ways[0] + (2.0 * Math.PI) - ways[ways.Count - 1];
            for (int i = 1; i < ways.Count; i++)
            {
                widest = Math.Max(widest, ways[i] - ways[i - 1]);
            }

            return widest < Math.PI;
        }

        /// <summary>
        /// The shot is over: the table stands still until the next one. What its end takes off the table may have carried something:
        /// that falls first, and the shot goes on, unless this is its <paramref name="last"/> step (<see cref="LastSeconds"/>).
        /// </summary>
        private void EndShot(bool last)
        {
            while (_acorns.Count > 0)
            {
                RestAcorn(_acorns[0]);
            }

            // What the end caught on its way over an edge falls on by itself, so nothing is left hanging off the table.
            foreach (PhysicsItem item in _items)
            {
                if (item.Hp > 0 && GoingOff(item))
                {
                    _off.Add(item);
                }
            }

            foreach (PhysicsItem item in _off)
            {
                Drop(item);
            }

            bool loosened = _off.Count > 0;
            _off.Clear();
            if ((ApplyPending() | loosened) && !last)
            {
                return;
            }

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
        /// each wakes what touched it, and that has to come to rest anew before the shot ends, so nothing hangs in the air where it
        /// stood. True when something did touch what left.
        /// </summary>
        private bool ApplyPending()
        {
            bool loosened = false;
            foreach (PhysicsItem item in _pending)
            {
                if (!_items.Remove(item))
                {
                    continue;
                }

                loosened |= Loosen(item.Body);
                _world.Remove(item.Body);
            }

            _pending.Clear();
            return loosened;
        }

        /// <summary>What touches a body that is about to leave the table's world wakes, and has to come to rest anew. True when something did.</summary>
        private static bool Loosen(RigidBody body)
        {
            bool loosened = false;
            foreach (Arbiter arbiter in body.Contacts)
            {
                RigidBody other = arbiter.Body1 == body ? arbiter.Body2 : arbiter.Body1;
                if (other.MotionType == MotionType.Dynamic)
                {
                    other.SetActivationState(true);
                }

                if (other.Tag is PhysicsItem neighbour && neighbour.Hp > 0)
                {
                    neighbour.Unsettle();
                    loosened = true;
                }
            }

            return loosened;
        }

        /// <summary>
        /// The tests' break of a thing in the middle of a shot, as a knock found in the last step would break it: it is gone at the
        /// next step's end.
        /// </summary>
        internal void Pop(PhysicsItem item)
        {
            item.Hp = 0;
            Note(HitOf(item, 0f, PhysicsBreakCause.Impact));
            _pending.Add(item);
        }

        /// <summary>
        /// A contact the narrow phase found this step: a knock costs an item a hit when the speed it takes away from that item
        /// passes its material's threshold, and lets the other body through what it breaks; a harmless hard knock is a thud.
        /// Nothing rests on what broke this step (it is gone at the step's end). Knocks on the floor are left to the fall.
        /// </summary>
        private bool Contact(RigidBodyShape shapeA, RigidBodyShape shapeB, JVector pointA, JVector pointB, JVector normal)
        {
            RigidBody a = shapeA.RigidBody, b = shapeB.RigidBody;
            if ((a.Tag as PhysicsAcorn ?? b.Tag as PhysicsAcorn) is { } acorn)
            {
                JVector mid = (pointA + pointB) * 0.5f;
                return AcornContact(acorn, a.Tag == acorn ? b : a, mid, -JVector.Dot(VelocityAt(b, mid) - VelocityAt(a, mid), normal));
            }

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
            Note(HitOf(item, strength, cause));
            if (item.Hp <= 0)
            {
                _pending.Add(item);
            }

            return true;
        }

        /// <summary>A hit happened; what it took off the tables counts for the combo.</summary>
        private void Note(in PhysicsHit hit)
        {
            _hits.Add(hit);
            if (hit.Took)
            {
                _combo.Add(hit.At);
            }
        }

        private void Load(int stage)
        {
            Stage = stage;
            StageCleared = false;
            Busy = false;
            _forgiven = false;
            _items.Clear();
            _hits.Clear();
            _thuds.Clear();
            _pending.Clear();
            _touches.Clear();
            _fallen.Clear();
            _spent.Clear();
            _groundHits.Clear();
            _groundThuds.Clear();
            _boards.Clear();
            _shots.Clear();
            _acorns.Clear();
            _through.Clear();
            _combo.Clear();
            _earlierHits.Clear();
            _earlierThuds.Clear();
            _earlierTouches.Clear();
            _world.Dispose();
            _ground.Dispose();
            _world = NewWorld(_impacts, _rolling);
            _ground = NewWorld(_groundImpacts, _groundRolling);
            (_low, _left, _right, _front, _back) = (float.MaxValue, float.MaxValue, float.MinValue, float.MaxValue, float.MinValue);
            _high = float.MinValue;
            foreach (PhysicsBoard board in Boards)
            {
                _boards.Add(Stand(_world, board));
                Stand(_ground, board);
                float cos = Math.Abs((float)Math.Cos(board.Turn)), sin = Math.Abs((float)Math.Sin(board.Turn));
                float halfX = ((board.Width * cos) + (board.Depth * sin)) / 2f, halfZ = ((board.Width * sin) + (board.Depth * cos)) / 2f;
                _low = Math.Min(_low, board.Y);
                _high = Math.Max(_high, board.Y);
                _left = Math.Min(_left, board.X - halfX);
                _right = Math.Max(_right, board.X + halfX);
                _front = Math.Min(_front, board.Z - halfZ);
                _back = Math.Max(_back, board.Z + halfZ);
            }

            foreach (PhysicsPlacement place in _stages[stage].Placements)
            {
                _items.Add(CreateItem(place));
            }

            // The stage settles onto the table before the first shot, without damage, then rests asleep.
            _damage = false;
            for (int i = 0; i < SettleSteps; i++)
            {
                StepWorld(_world, 1);
                if (i >= 10 && Calm())
                {
                    break;
                }
            }

            Freeze();
        }

        /// <summary>A world of the game's: its gravity and solver, with the ground under the tables.</summary>
        private static World NewWorld(INarrowPhaseFilter filter, PhysicsRolling rolling)
        {
            var world = new World
            {
                Gravity = new JVector(0f, -Gravity, 0f),
                SolveMode = SolveMode.Deterministic,
                SubstepCount = Substeps,
                SolverIterations = (Iterations, Relaxations),
                NarrowPhaseFilter = filter,
            };

            // Things resting on each other may sink this little into each other (cells), so five storeys do not settle by a hair each.
            world.ContactSettings.AllowedPenetration = 0.004f;
            rolling.Join(world);
            RigidBody floor = Fixed(world, new BoxShape(60f, 1f, 60f), new JVector(PhysicsView.Mid, PhysicsView.FloorY - 0.5f, 0f), FloorTag);
            floor.Friction = GroundFriction;
            floor.Restitution = GroundBounce;
            return world;
        }

        /// <summary>A table: its thick top where the stage has it, on one round leg and its foot.</summary>
        private static RigidBody Stand(World world, PhysicsBoard board)
        {
            const float thick = PhysicsView.TableThickness;
            RigidBody top = Fixed(world, new BoxShape(board.Width, thick, board.Depth), new JVector(board.X, board.Y - (thick / 2f), board.Z), TableTag);
            top.Orientation = JQuaternion.CreateRotationY(board.Turn);
            float tall = board.Y - thick - PhysicsView.FloorY;
            Fixed(world, new CylinderShape(tall, board.LegRadius), new JVector(board.X, PhysicsView.FloorY + (tall / 2f), board.Z), TableTag);
            Fixed(world, new CylinderShape(PhysicsBoard.FootHeight, board.FootRadius), new JVector(board.X, PhysicsView.FloorY + (PhysicsBoard.FootHeight / 2f), board.Z), TableTag);

            return top;
        }

        private static RigidBody Fixed(World world, RigidBodyShape shape, JVector at, object tag)
        {
            RigidBody body = world.CreateRigidBody();
            body.AddShape(shape);
            body.Position = at;
            body.MotionType = MotionType.Static;
            body.Friction = PhysicsItems.ClothFriction;
            body.Restitution = PhysicsItems.ClothRestitution;
            body.Tag = tag;
            return body;
        }

        /// <summary>A body for a placed piece (<see cref="PhysicsBodies.Create"/>).</summary>
        private PhysicsItem CreateItem(PhysicsPlacement place)
        {
            PhysicsItemSpec spec = PhysicsItems.Of(place.Kind);
            IReadOnlyList<PhysicsPart> parts = PhysicsVolumes.Parts(place.Kind, place.Span);
            RigidBody body = PhysicsBodies.Create(_world, spec, place, parts, out JVector com);
            body.DeactivationVelocity = (SleepSpeed, SleepSpeed);
            var item = new PhysicsItem(_nextId++, spec, place, parts, body, com);
            body.Tag = item;
            return item;
        }

        /// <summary>A damping rate a second as the share of velocity lost in a length of time.</summary>
        private static float PerStep(float rate, float seconds) => 1f - (float)Math.Exp(-rate * seconds);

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
