// Twig's Slingshot with physics: the owner's comparison prototype of 2026-12-13. It needs the Aether.Physics2D package,
// which only the .NET builds reference (the full playtest's APK and preview, and client/DotnetCheck); they define
// BLOOMLINGS_PHYSICS2D. Unity compiles this file to nothing: a Unity port would use its built-in Physics2D instead
// (product/plans/minigames-and-hero-rewards-2026-12-13.md §4.4).
#if BLOOMLINGS_PHYSICS2D
using System;
using System.Collections.Generic;
using nkast.Aether.Physics2D.Collision;
using nkast.Aether.Physics2D.Common;
using nkast.Aether.Physics2D.Dynamics;
using nkast.Aether.Physics2D.Dynamics.Contacts;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>Why an item broke or took a hit: the acorn hit it, it struck something or was struck too hard, or it fell off the table.</summary>
    public enum PhysicsBreakCause
    {
        Acorn,
        Impact,
        Fall,
    }

    /// <summary>One item on the table as a rigid body: its id, kind, size, hits left, and where it is (world units, y up; a column is 1).</summary>
    public sealed class PhysicsItem
    {
        internal PhysicsItem(int id, PhysicsItemSpec spec, float width, Body body)
        {
            Id = id;
            Spec = spec;
            Hp = spec.Hp;
            Width = width;
            Body = body;
        }

        public int Id { get; }

        public PhysicsItemKind Kind => Spec.Kind;

        public PhysicsItemSpec Spec { get; }

        public int Hp { get; internal set; }

        /// <summary>Its box, in cells: the kind's width (a plank's from its row) and height.</summary>
        public float Width { get; }

        public float Height => Spec.Height;

        /// <summary>The item box's middle (its body's origin) and its turn in radians, counter-clockwise.</summary>
        public float X => Body.Position.X;

        public float Y => Body.Position.Y;

        public float Angle => Body.Rotation;

        /// <summary>Its velocity, cells a second.</summary>
        public float Vx => Body.LinearVelocity.X;

        public float Vy => Body.LinearVelocity.Y;

        /// <summary>Whether the body still moves (not asleep).</summary>
        public bool Moving => Body.Awake;

        /// <summary>When it last took a hit, in the game's clock (the screen's white flash), or −1.</summary>
        public float HitAt { get; internal set; } = -1f;

        internal Body Body { get; }

        /// <summary>The shot step of its last hit and its last thud (−1: none this shot): the rules count steps, never the float clock.</summary>
        internal int LastDamage { get; set; } = -1;

        internal int LastThud { get; set; } = -1;
    }

    /// <summary>
    /// A hit an item took during a shot: when (the game's clock), which item, its hits left after it, where, how it moved, how
    /// hard (the knock's speed; a fall's speed for a fall), and why.
    /// </summary>
    public readonly struct PhysicsHit
    {
        public PhysicsHit(int id, PhysicsItemKind kind, int hpAfter, float x, float y, float angle, float vx, float vy, float strength, float at, PhysicsBreakCause cause)
        {
            Id = id;
            Kind = kind;
            HpAfter = hpAfter;
            X = x;
            Y = y;
            Angle = angle;
            Vx = vx;
            Vy = vy;
            Strength = strength;
            At = at;
            Cause = cause;
        }

        public int Id { get; }

        public PhysicsItemKind Kind { get; }

        public int HpAfter { get; }

        public float X { get; }

        public float Y { get; }

        public float Angle { get; }

        /// <summary>The item's velocity at the hit (its debris flies on with it), cells a second.</summary>
        public float Vx { get; }

        public float Vy { get; }

        /// <summary>How hard, in cells a second: the knock's speed, the acorn's approach, or the fall's speed.</summary>
        public float Strength { get; }

        public float At { get; }

        public PhysicsBreakCause Cause { get; }

        public bool Broke => HpAfter <= 0;
    }

    /// <summary>A hard knock that did no harm (a crate landing, a barrel against a pot): where, when and how hard, for the page's dust and shake.</summary>
    public readonly struct PhysicsThud
    {
        public PhysicsThud(float x, float y, float strength, float mass, float at)
        {
            X = x;
            Y = y;
            Strength = strength;
            Mass = mass;
            At = at;
        }

        public float X { get; }

        public float Y { get; }

        /// <summary>The knock's speed, cells a second.</summary>
        public float Strength { get; }

        /// <summary>The heavier body's mass (a stone's thud shakes the page more than a cup's).</summary>
        public float Mass { get; }

        public float At { get; }
    }

    /// <summary>
    /// Twig's Slingshot with real 2D rigid bodies (Aether.Physics2D, a Box2D port in pure C#), the owner's comparison prototype
    /// of 2026-12-13, reworked the same day to the owner's word and the owner's videos of how the physics should work: one
    /// table with all kinds of things stacked on it (<see cref="PhysicsItems"/>) and mossy stone scaffolding that holds them up,
    /// the acorn striking where it is aimed, slow heavy collapses, nothing ever nudged.
    /// <list type="bullet">
    /// <item><description>World units are cells, y up: the table's top is y = 0 from x = 0 to <see cref="PhysicsItems.TableColumns"/>,
    /// the floor at <see cref="FloorY"/>. The slingshot stands in front of the table: its acorn flies into the scene for
    /// <see cref="FlightSeconds"/> and strikes the point it was aimed at (<see cref="FireAt"/>), whatever stands in front of it
    /// on the page; it never hits the table.</description></item>
    /// <item><description>The strike takes one hit off the item at the point (none off the scaffolding) and throws it away from
    /// the point (<see cref="StrikeImpulse"/>, at the point, so a hit on a side spins it), and everything within
    /// <see cref="BlastRadius"/> a little (<see cref="BlastImpulse"/>, fading with distance): light things fly, heavy ones
    /// tip.</description></item>
    /// <item><description>Knocks between items, and against the table, cost hits by the item's material
    /// (<see cref="PhysicsItemSpec.Threshold"/>: glass at any solid knock, wood only at hard ones, tin and the scaffolding
    /// never); what an impact breaks lets the other body through (a falling stone crushes a stack of cups). A broken item throws
    /// its neighbours away from it (<see cref="PhysicsItemSpec.Burst"/>). An item that falls to the floor or off the page is
    /// gone: it broke there, or rolled away. The stage is clear when no target is left (<see cref="PhysicsItemSpec.Target"/>);
    /// the scaffolding may stay.</description></item>
    /// <item><description>The world steps only during a shot, in fixed steps of <see cref="Step"/> seconds (an accumulator), so
    /// the result depends on the shots alone, never on the frame rate. A shot ends when everything has been calm for
    /// <see cref="CalmSeconds"/>; past <see cref="CapSeconds"/> it ends once nothing moves faster than <see cref="FreezeSpeed"/>,
    /// at <see cref="HardCapSeconds"/> in any case; what still moves then simply stops. Nothing is ever pushed or broken for
    /// resting where it rests: an item leaning on another or hanging over the edge is a target like any other.</description></item>
    /// </list>
    /// Engine-free; the same build and the same shots give the same table, bit for bit.
    /// </summary>
    public sealed class SlingshotPhysicsGame
    {
        /// <summary>The fixed step and the most steps one <see cref="Advance"/> takes (a slow frame does not spiral).</summary>
        public const float Step = 1f / 60f;

        public const int MaxStepsPerAdvance = 15;

        /// <summary>
        /// Gravity, in cells a second squared: much gentler than life on this scale, so a collapse unfolds over two to four
        /// seconds, as in the owner's videos: a frame that loses a post sags and racks over, and what stood on it slides and rolls
        /// off before it drops.
        /// </summary>
        public const float Gravity = 6f;

        /// <summary>The table: its columns (its top runs from x = 0 to here), its thickness and its overhang past the end columns.</summary>
        public const float TableWidth = PhysicsItems.TableColumns, TableThickness = 0.24f, TableOverhang = 0.12f;

        /// <summary>The floor under the table, and the sides past which an item has left the page.</summary>
        public const float FloorY = -2.4f, LeftBound = -1.4f, RightBound = TableWidth + 1.4f;

        /// <summary>The acorn's flight from the pouch into the scene, to the point it was aimed at.</summary>
        public const float FlightSeconds = 0.42f;

        /// <summary>How far from an item's outline (cells) a strike still finds it.</summary>
        public const float StrikeReach = 0.12f;

        /// <summary>
        /// The impulse the struck item takes (cell × mass a second): a crate struck off its middle is shoved a few cells along
        /// the table (struck in its middle it jumps two cells and lands with a thud), a post is shoved along under its slab, a
        /// slab rocks.
        /// </summary>
        public const float StrikeImpulse = 4.5f;

        /// <summary>
        /// The blast round the strike: how far it reaches (cells) and its impulse at the point, fading to nothing at its edge. It
        /// shoves a frame's posts apart and its slab up when a target inside it is struck, so the frame racks and spills.
        /// </summary>
        public const float BlastRadius = 2.6f, BlastImpulse = 4.5f;

        /// <summary>How much the strike and the blast throw upwards (the acorn comes from below, into the scene); the rest shoves sideways.</summary>
        public const float Lift = 0.35f;

        /// <summary>
        /// How much of the strike and the blast goes the way the acorn flew, from the pouch to the point (the rest away from
        /// the point): a hit right in an item's middle still shoves it, to the left on the left of the table, to the right on
        /// the right.
        /// </summary>
        public const float Travel = 0.3f;

        /// <summary>
        /// A shot ends once everything has been calm (slower than <see cref="CalmSpeed"/>) this long and at least
        /// <see cref="MinShotSeconds"/> passed after the strike; past <see cref="CapSeconds"/> once nothing is faster than
        /// <see cref="FreezeSpeed"/>; at <see cref="HardCapSeconds"/> whatever moves.
        /// </summary>
        public const float CalmSeconds = 0.3f, MinShotSeconds = 0.4f, CapSeconds = 4f, HardCapSeconds = 5.5f;

        public const float CalmSpeed = 0.06f, FreezeSpeed = 0.8f;

        /// <summary>The time between two hits (or two thuds) on one item: one impact is one hit, however many steps its contact lasts.</summary>
        public const float HitCooldown = 0.15f;

        /// <summary>A knock this hard (cells a second) that does no harm is a thud: the page's dust and shake.</summary>
        public const float ThudSpeed = 2.2f;

        /// <summary>How far past a broken item's box its burst still reaches a neighbour (cells).</summary>
        public const float BurstReach = 0.45f;

        /// <summary>Every body slows a little in the air: falls stay lively, but nothing slides for ever.</summary>
        public const float LinearDamping = 0.08f;

        /// <summary>The pouch, under the table's middle in front of it: the page draws the slingshot there on every phone.</summary>
        public const float PouchX = TableWidth / 2f, PouchY = -1.3f;

        private const Category TableCategory = Category.Cat1, ItemCategory = Category.Cat2;

        private readonly IReadOnlyList<PhysicsStage> _stages;
        private readonly List<PhysicsItem> _items = new List<PhysicsItem>();
        private readonly List<PhysicsHit> _hits = new List<PhysicsHit>();
        private readonly List<PhysicsThud> _thuds = new List<PhysicsThud>();
        private readonly Dictionary<Body, PhysicsItem> _byBody = new Dictionary<Body, PhysicsItem>();
        private readonly List<(PhysicsItem Item, PhysicsBreakCause Cause, Vector2 From)> _pending = new List<(PhysicsItem, PhysicsBreakCause, Vector2)>();
        private SolverIterations _iterations = new SolverIterations { VelocityIterations = 10, PositionIterations = 8, TOIVelocityIterations = 8, TOIPositionIterations = 20, AutoClearForces = true };
        private World _world = new World();
        private bool _striking;
        private float _accumulator;
        private int _calmSteps;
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
            Acorns = SlingshotGame.StartAcorns;
            Load(stage);
        }

        /// <summary>The stage on the table (0-based), and whether the last one is won.</summary>
        public int Stage { get; private set; }

        public bool Finished { get; private set; }

        public int Acorns { get; private set; }

        public int StageCount => _stages.Count;

        public IReadOnlyList<PhysicsStage> Stages => _stages;

        /// <summary>Whether no target is left after the last shot, and the next stage waits for <see cref="NextStage"/>.</summary>
        public bool StageCleared { get; private set; }

        public PhysicsStage Current => _stages[Stage];

        /// <summary>The game's clock in seconds: it runs on through <see cref="Advance"/> between shots too (the debris' time), while the world stands still.</summary>
        public float Time { get; private set; }

        /// <summary>The fixed steps the world has taken since the game began (the determinism tests compare them).</summary>
        public int Steps { get; private set; }

        /// <summary>Whether a shot is playing (the acorn flies, the world steps; no new shot until it ends).</summary>
        public bool Busy { get; private set; }

        /// <summary>The items standing (targets and scaffolding), in their order on the table at the stage's start.</summary>
        public IReadOnlyList<PhysicsItem> Items => _items;

        /// <summary>The targets left (the scaffolding is not one).</summary>
        public int TargetsLeft
        {
            get
            {
                int n = 0;
                foreach (PhysicsItem item in _items)
                {
                    n += item.Spec.Target ? 1 : 0;
                }

                return n;
            }
        }

        /// <summary>The hits of the current or last shot, in time order (the screen's sounds, flashes and debris).</summary>
        public IReadOnlyList<PhysicsHit> Hits => _hits;

        /// <summary>The harmless hard knocks of the current or last shot (the screen's dust and shake).</summary>
        public IReadOnlyList<PhysicsThud> Thuds => _thuds;

        /// <summary>The items the current or last shot broke.</summary>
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
        /// The current or last shot's strike: the point it was aimed at (world cells), when it was fired and when it strikes
        /// (the game's clock), and whether it has struck (null before the first shot). The page flies the acorn along it.
        /// </summary>
        public (float X, float Y, float FiredAt, float StrikeAt, bool Struck)? Strike { get; private set; }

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
        /// Shoots an acorn at the world point (<paramref name="x"/>, <paramref name="y"/>): it strikes there after
        /// <see cref="FlightSeconds"/>. False when no acorn is left, a shot plays, or the stage is cleared. The world steps on
        /// through <see cref="Advance"/>.
        /// </summary>
        public bool FireAt(float x, float y)
        {
            if (Acorns <= 0 || Busy || StageCleared || Finished || float.IsNaN(x) || float.IsNaN(y))
            {
                return false;
            }

            Acorns--;
            _hits.Clear();
            _thuds.Clear();
            _accumulator = 0f;
            _calmSteps = 0;
            _shotSteps = 0;
            StruckId = -1;
            foreach (PhysicsItem item in _items)
            {
                item.LastDamage = -1;
                item.LastThud = -1;
            }

            Strike = (x, y, Time, Time + FlightSeconds, false);
            _striking = true;
            _damage = true;
            Busy = true;
            return true;
        }

        /// <summary>
        /// Moves the game's clock on by <paramref name="seconds"/> of the screen's time: during a shot the world takes the fixed
        /// steps that fit (at most <see cref="MaxStepsPerAdvance"/>, the rest carried over), between shots it stands still.
        /// </summary>
        public void Advance(float seconds)
        {
            if (seconds <= 0f)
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
        /// The item a strike at the world point (x, y) would hit: the one the point is inside, else the nearest within
        /// <see cref="StrikeReach"/> of its outline; null: a miss.
        /// </summary>
        public PhysicsItem? ItemAt(float x, float y)
        {
            PhysicsItem? best = null;
            float bestDistance = StrikeReach;
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                // Later items stand in front: the first inside wins from the back of the list.
                PhysicsItem item = _items[i];
                float d = Distance(item, x, y);
                if (d < bestDistance || (d <= 0f && bestDistance > 0f))
                {
                    bestDistance = d;
                    best = item;
                }
            }

            return best;
        }

        /// <summary>How far (cells) the world point (x, y) is from an item's outline (its box turned, a circle round): 0 inside it.</summary>
        public static float Distance(PhysicsItem item, float x, float y)
        {
            float wx = x - item.X, wy = y - item.Y;
            if (item.Spec.Shape == PhysicsShape.Circle)
            {
                return Math.Max(0f, (float)Math.Sqrt((wx * wx) + (wy * wy)) - (item.Width / 2f));
            }

            float c = (float)Math.Cos(-item.Angle), s = (float)Math.Sin(-item.Angle);
            float lx = (wx * c) - (wy * s), ly = (wx * s) + (wy * c);
            float dx = Math.Max(0f, Math.Abs(lx) - (item.Width / 2f)), dy = Math.Max(0f, Math.Abs(ly) - (item.Height / 2f));
            return (float)Math.Sqrt((dx * dx) + (dy * dy));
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

        private static bool Faster(PhysicsItem item, float speed)
        {
            if (!item.Body.Awake)
            {
                return false;
            }

            // Its middle's speed, or its rim's as it turns.
            Vector2 v = item.Body.LinearVelocity;
            float rim = Math.Abs(item.Body.AngularVelocity) * Math.Max(item.Width, item.Height) / 2f;
            return (v.X * v.X) + (v.Y * v.Y) > speed * speed || rim > speed;
        }

        /// <summary>A length of time in whole fixed steps: the rules time a shot by its steps, so the float clock's size never matters.</summary>
        private static int StepsOf(float seconds) => (int)Math.Round(seconds / Step);

        /// <summary>One fixed step: the acorn strikes when its flight is over; the world moves, impacts are counted, broken items go, and the shot's end is checked.</summary>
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
                    strike = (strike.X, strike.Y, strike.FiredAt, Time, false);
                    StrikeNow(strike.X, strike.Y);
                    Strike = (strike.X, strike.Y, strike.FiredAt, strike.StrikeAt, true);
                    _striking = false;
                }

                // The acorn is still in the air: the table waits for it.
                return;
            }

            _world.Step(Step, ref _iterations);
            if (_damage)
            {
                AfterStep();
            }
        }

        /// <summary>
        /// The acorn strikes the point: one hit off the item there (none off the scaffolding), which is thrown away from the
        /// point at the point; everything within <see cref="BlastRadius"/> is thrown a little, away and up, the nearer the more.
        /// </summary>
        private void StrikeNow(float x, float y)
        {
            Vector2 point = new Vector2(x, y);
            PhysicsItem? struck = ItemAt(x, y);
            StruckId = struck?.Id ?? -1;

            // The way the acorn flew, flattened to the table: sideways as far as the point is from the pouch.
            Vector2 travel = new Vector2(x - PouchX, Math.Max(0.5f, y - PouchY));
            travel /= travel.Length();
            foreach (PhysicsItem item in _items)
            {
                Body body = item.Body;
                Vector2 away = body.WorldCenter - point;
                float d = away.Length();
                float impulse;
                if (item == struck)
                {
                    impulse = StrikeImpulse;
                }
                else
                {
                    float gap = Math.Max(0f, d - (Math.Min(item.Width, item.Height) / 2f));
                    if (gap >= BlastRadius)
                    {
                        continue;
                    }

                    impulse = BlastImpulse * (1f - (gap / BlastRadius));
                }

                away = d > 1e-4f ? away / d : Vector2.Zero;
                Vector2 dir = (away * (1f - Lift - Travel)) + (travel * Travel) + new Vector2(0f, Lift);
                float length = dir.Length();
                dir = length > 1e-4f ? dir / length : new Vector2(0f, 1f);
                body.Awake = true;
                body.ApplyLinearImpulse(dir * impulse, item == struck ? point : body.WorldCenter);
            }

            if (struck != null && struck.Spec.Target)
            {
                Damage(struck, PhysicsBreakCause.Acorn, StrikeImpulse / struck.Body.Mass, point - new Vector2(0f, 1f));
                ApplyPending();
            }
        }

        private void AfterStep()
        {
            foreach (PhysicsItem item in _items)
            {
                if (item.Hp > 0 && (item.Y - (item.Height / 2f) < FloorY || item.X < LeftBound || item.X > RightBound))
                {
                    Vector2 v = item.Body.LinearVelocity;
                    item.Hp = 0;
                    _hits.Add(new PhysicsHit(item.Id, item.Kind, 0, item.X, Math.Max(item.Y, FloorY + (item.Height / 2f)), item.Angle, v.X, v.Y, v.Length(), Time, PhysicsBreakCause.Fall));
                    _pending.Add((item, PhysicsBreakCause.Fall, item.Body.Position));
                }
            }

            ApplyPending();
            // Counted in whole steps from the strike (see StepsOf).
            int shot = _shotSteps - StepsOf(FlightSeconds);
            _calmSteps = Calm() ? _calmSteps + 1 : 0;
            bool end = (shot >= StepsOf(MinShotSeconds) && _calmSteps >= StepsOf(CalmSeconds))
                || (shot >= StepsOf(CapSeconds) && !AnyFaster(FreezeSpeed))
                || shot >= StepsOf(HardCapSeconds);
            if (end)
            {
                EndShot();
            }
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

        private void EndShot()
        {
            Freeze();
            Busy = false;
            _calmSteps = 0;
            StageCleared = TargetsLeft == 0;
        }

        /// <summary>The table stands still between shots: every body stops and sleeps, so waiting changes nothing.</summary>
        private void Freeze()
        {
            foreach (PhysicsItem item in _items)
            {
                item.Body.LinearVelocity = Vector2.Zero;
                item.Body.AngularVelocity = 0f;
                item.Body.Awake = false;
            }
        }

        /// <summary>
        /// The broken items leave the world: first each throws its neighbours away from it (its burst, along the way the
        /// blow came from) and wakes what touched it, so nothing hangs in the air where it stood.
        /// </summary>
        private void ApplyPending()
        {
            foreach ((PhysicsItem item, PhysicsBreakCause cause, Vector2 from) in _pending)
            {
                if (!_byBody.ContainsKey(item.Body))
                {
                    continue;
                }

                if (cause != PhysicsBreakCause.Fall)
                {
                    Burst(item, from);
                }

                for (ContactEdge? edge = item.Body.ContactList; edge != null; edge = edge.Next)
                {
                    edge.Other.Awake = true;
                }

                _byBody.Remove(item.Body);
                _items.Remove(item);
                _world.Remove(item.Body);
            }

            _pending.Clear();
        }

        /// <summary>
        /// A broken item's burst: every item whose box comes within <see cref="BurstReach"/> of its box is thrown away from it at
        /// its material's <see cref="PhysicsItemSpec.Burst"/>, along the blow's way (<paramref name="from"/> is where the blow
        /// came from: the strike, or the body that knocked it), at the point nearest the break, so a tower over it tips.
        /// </summary>
        private void Burst(PhysicsItem broken, Vector2 from)
        {
            float speed = broken.Spec.Burst;
            if (speed <= 0f)
            {
                return;
            }

            Vector2 centre = broken.Body.Position;
            Vector2 blow = centre - from;
            float blowLength = blow.Length();
            blow = blowLength > 1e-4f ? blow / blowLength : Vector2.Zero;
            float reach = (Math.Max(broken.Width, broken.Height) / 2f) + BurstReach;
            foreach (PhysicsItem other in _items)
            {
                if (other == broken || other.Hp <= 0)
                {
                    continue;
                }

                Vector2 d = other.Body.Position - centre;
                float length = d.Length();
                float gap = length - (Math.Max(other.Width, other.Height) / 2f);
                if (gap > reach)
                {
                    continue;
                }

                Vector2 away = length > 1e-4f ? d / length : new Vector2(0f, 1f);
                Vector2 dir = away + (blow * 0.6f);
                float dirLength = dir.Length();
                dir = dirLength > 1e-4f ? dir / dirLength : away;

                // Nearer neighbours get more of it; the push lands between the two middles, off the neighbour's centre.
                float share = 1f - (0.5f * Math.Max(0f, gap) / reach);
                Vector2 at = other.Body.WorldCenter - (away * Math.Min(other.Width, other.Height) * 0.35f);
                other.Body.ApplyLinearImpulse(dir * Math.Min(other.Body.Mass, broken.Body.Mass * 2f) * speed * share, at);
            }
        }

        /// <summary>
        /// Before each contact is solved: a knock costs an item a hit when the speed it takes away from that item passes its
        /// material's threshold (and lets the other body through what it breaks); a harmless hard knock is a thud.
        /// </summary>
        private void PreSolve(Contact contact, ref Manifold oldManifold)
        {
            if (!_damage || !contact.IsTouching)
            {
                return;
            }

            Body a = contact.FixtureA.Body, b = contact.FixtureB.Body;
            _byBody.TryGetValue(a, out PhysicsItem? ia);
            _byBody.TryGetValue(b, out PhysicsItem? ib);
            if (ia == null && ib == null)
            {
                return;
            }

            if ((ia != null && ia.Hp <= 0) || (ib != null && ib.Hp <= 0))
            {
                // What broke this step is gone at its end: nothing rests on it meanwhile.
                contact.Enabled = false;
                return;
            }

            float approach = Approach(contact, a, b, out Vector2 point);
            if (approach <= 0f)
            {
                return;
            }

            float ma = a.BodyType == BodyType.Dynamic ? a.Mass : float.PositiveInfinity;
            float mb = b.BodyType == BodyType.Dynamic ? b.Mass : float.PositiveInfinity;
            bool broke = false;
            // A break bursts away from where the knock landed (the contact point), never from the table's middle.
            if (ia != null)
            {
                broke |= Impact(ia, approach * Share(mb, ma), point, point, mb);
            }

            if (ib != null)
            {
                broke |= Impact(ib, approach * Share(ma, mb), point, point, ma);
            }

            if (broke)
            {
                contact.Enabled = false;
            }
        }

        /// <summary>The fastest the two bodies close along the contact's normal at any of its points, and where.</summary>
        private static float Approach(Contact contact, Body a, Body b, out Vector2 point)
        {
            contact.GetWorldManifold(out Vector2 normal, out FixedArray2<Vector2> points);
            int count = contact.Manifold.PointCount;
            float approach = 0f;
            point = count > 0 ? points[0] : a.Position;
            for (int i = 0; i < count; i++)
            {
                Vector2 p = points[i];
                Vector2 rel = b.GetLinearVelocityFromWorldPoint(p) - a.GetLinearVelocityFromWorldPoint(p);
                float closing = -((rel.X * normal.X) + (rel.Y * normal.Y));
                if (closing > approach)
                {
                    approach = closing;
                    point = p;
                }
            }

            return approach;
        }

        /// <summary>The share of the approach speed a body of mass <paramref name="mine"/> loses against <paramref name="other"/> (all of it against the table).</summary>
        private static float Share(float other, float mine) =>
            float.IsPositiveInfinity(other) ? 1f : float.IsPositiveInfinity(mine) ? 0f : other / (other + mine);

        /// <summary>A knock on <paramref name="item"/>: a hit over its threshold, else a thud when hard enough. True when it broke.</summary>
        private bool Impact(PhysicsItem item, float speed, Vector2 from, Vector2 point, float other)
        {
            if (speed >= item.Spec.Threshold)
            {
                return Damage(item, PhysicsBreakCause.Impact, speed, from) && item.Hp <= 0;
            }

            if (speed >= ThudSpeed && (item.LastThud < 0 || _shotSteps - item.LastThud >= StepsOf(HitCooldown)))
            {
                // The heavier of the two shakes the page: a stone's landing more than a cup's.
                item.LastThud = _shotSteps;
                _thuds.Add(new PhysicsThud(point.X, point.Y, speed, float.IsPositiveInfinity(other) ? item.Body.Mass : Math.Max(item.Body.Mass, other), Time));
            }

            return false;
        }

        /// <summary>One hit off <paramref name="item"/> (none within its cooldown); a broken one leaves at the step's end. True when it took the hit.</summary>
        private bool Damage(PhysicsItem item, PhysicsBreakCause cause, float strength, Vector2 from)
        {
            if (item.Hp <= 0 || !item.Spec.Target || (item.LastDamage >= 0 && _shotSteps - item.LastDamage < StepsOf(HitCooldown)))
            {
                return false;
            }

            item.LastDamage = _shotSteps;
            item.HitAt = Time;
            item.Hp--;
            Vector2 v = item.Body.LinearVelocity;
            _hits.Add(new PhysicsHit(item.Id, item.Kind, item.Hp, item.X, item.Y, item.Angle, v.X, v.Y, strength, Time, cause));
            if (item.Hp <= 0)
            {
                _pending.Add((item, cause, from));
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
            _byBody.Clear();
            _hits.Clear();
            _thuds.Clear();
            _pending.Clear();
            Strike = null;
            StruckId = -1;
            _world = new World(new Vector2(0f, -Gravity));

            // One thread: the contact solver's order, and so the result, never depends on the phone's cores.
            _world.ContactManager.CollideMultithreadThreshold = int.MaxValue;
            _world.ContactManager.VelocityConstraintsMultithreadThreshold = int.MaxValue;
            _world.ContactManager.PositionConstraintsMultithreadThreshold = int.MaxValue;
            _world.ContactManager.PreSolve = PreSolve;
            Body table = _world.CreateRectangle(TableWidth + (2f * TableOverhang), TableThickness, 1f, new Vector2(TableWidth / 2f, -TableThickness / 2f), 0f, BodyType.Static);
            foreach (Fixture f in table.FixtureList)
            {
                f.CollisionCategories = TableCategory;
                f.Friction = 0.6f;
            }

            foreach (PhysicsPlacement place in PhysicsItems.Place(_stages[stage].Rows))
            {
                PhysicsItem item = CreateItem(PhysicsItems.Of(place.Kind), place.Width, place.X, place.Y);
                _items.Add(item);
                _byBody[item.Body] = item;
            }

            // The stacks settle onto the table before the first shot, without damage, then rest asleep.
            _damage = false;
            for (int i = 0; i < 240; i++)
            {
                _world.Step(Step, ref _iterations);
                if (i >= 10 && Calm())
                {
                    break;
                }
            }

            Freeze();
        }

        /// <summary>A body for an item of <paramref name="spec"/>, <paramref name="width"/> wide, its box's middle at (x, y).</summary>
        private PhysicsItem CreateItem(PhysicsItemSpec spec, float width, float x, float y)
        {
            Body body = _world.CreateBody(new Vector2(x, y), 0f, BodyType.Dynamic);
            body.LinearDamping = LinearDamping;
            body.AngularDamping = spec.AngularDamping;
            foreach (Vertices? shape in Shapes(spec, width))
            {
                Fixture fixture = shape == null ? body.CreateCircle(width / 2f, spec.Density) : body.CreatePolygon(shape, spec.Density);
                fixture.Friction = spec.Friction;
                fixture.Restitution = spec.Restitution;
                fixture.CollisionCategories = ItemCategory;
            }

            return new PhysicsItem(_nextId++, spec, width, body);
        }

        /// <summary>The collider's polygons round the box's middle (null: a circle of the box's width), as the catalog shapes them.</summary>
        private static IEnumerable<Vertices?> Shapes(PhysicsItemSpec spec, float width)
        {
            float w = width / 2f, h = spec.Height / 2f;
            switch (spec.Shape)
            {
                case PhysicsShape.Circle:
                    yield return null;
                    break;

                case PhysicsShape.Chamfer:
                {
                    float k = Math.Min(spec.Detail, Math.Min(w, h) * 0.9f);
                    yield return new Vertices(new[]
                    {
                        new Vector2(-w + k, -h), new Vector2(w - k, -h), new Vector2(w, -h + k), new Vector2(w, h - k),
                        new Vector2(w - k, h), new Vector2(-w + k, h), new Vector2(-w, h - k), new Vector2(-w, -h + k),
                    });
                    break;
                }

                case PhysicsShape.Trapezoid:
                {
                    // On its narrow foot, its rim the box's width.
                    float foot = spec.Detail / 2f;
                    yield return new Vertices(new[] { new Vector2(-foot, -h), new Vector2(foot, -h), new Vector2(w, h), new Vector2(-w, h) });
                    break;
                }

                case PhysicsShape.Triangle:
                    yield return new Vertices(new[] { new Vector2(-w, -h), new Vector2(w, -h), new Vector2(0f, h) });
                    break;

                case PhysicsShape.Bottle:
                {
                    // The body, its shoulders cut, then the neck on it.
                    float neckH = spec.Height * PhysicsItems.NeckShare, top = h - neckH, neck = spec.Detail / 2f;
                    float shoulder = Math.Min(w - neck, (top + h) * 0.3f);
                    yield return new Vertices(new[]
                    {
                        new Vector2(-w, -h), new Vector2(w, -h), new Vector2(w, top - shoulder), new Vector2(w - shoulder, top),
                        new Vector2(-w + shoulder, top), new Vector2(-w, top - shoulder),
                    });
                    yield return new Vertices(new[] { new Vector2(-neck, top - 0.01f), new Vector2(neck, top - 0.01f), new Vector2(neck, h), new Vector2(-neck, h) });
                    break;
                }

                default:
                    yield return new Vertices(new[] { new Vector2(-w, -h), new Vector2(w, -h), new Vector2(w, h), new Vector2(-w, h) });
                    break;
            }
        }
    }
}
#endif
