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

        internal float LastDamage { get; set; } = -1f;

        internal float LastThud { get; set; } = -1f;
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
    /// of 2026-12-13, reworked the same day to the owner's word: one table with all kinds of things stacked on it
    /// (<see cref="PhysicsItems"/>), bigger collapses, no nudging of stuck items, and a new balance.
    /// <list type="bullet">
    /// <item><description>World units are cells, y up: the table's top is y = 0 from x = 0 to <see cref="PhysicsItems.TableColumns"/>,
    /// the floor at <see cref="FloorY"/>; the slingshot's pouch is under the table's middle, the acorn flies in front of the
    /// table (it never hits it) and strikes what stands on it.</description></item>
    /// <item><description>The acorn's knock (an approach of <see cref="AcornHitSpeed"/> or more) takes one hit; what it breaks
    /// it goes through, a little slower (<see cref="PassThroughKeep"/>), so it can smash a column of glass; what it does not
    /// break it throws with its weight. It lives until it falls off the page.</description></item>
    /// <item><description>Knocks between items, and against the table, cost hits by the item's material
    /// (<see cref="PhysicsItemSpec.Threshold"/>: glass at any solid knock, wood only at hard ones, tin never); what an impact
    /// breaks lets the other body through (a falling stone crushes a stack of cups). A broken item throws its neighbours
    /// away from it (<see cref="PhysicsItemSpec.Burst"/>), so a tower over it topples rather than only sinking. An item that
    /// falls to the floor or off the page is gone (it broke, or rolled away).</description></item>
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

        /// <summary>Gravity, in cells a second squared: a little stronger than life, so falls read quickly on a phone.</summary>
        public const float Gravity = 20f;

        /// <summary>The table: its columns (its top runs from x = 0 to here), its thickness and its overhang past the end columns.</summary>
        public const float TableWidth = PhysicsItems.TableColumns, TableThickness = 0.24f, TableOverhang = 0.12f;

        /// <summary>The floor under the table, and the sides past which an item has left the page.</summary>
        public const float FloorY = -2.4f, LeftBound = -1.4f, RightBound = TableWidth + 1.4f;

        /// <summary>The acorn: its radius, and the slowest and fastest launch (a full pull).</summary>
        public const float AcornRadius = 0.16f, MaxSpeed = 22f, MinSpeed = 4f;

        /// <summary>The acorn's density: heavy for its size, so its push throws what one hit does not break.</summary>
        public const float AcornDensity = 14f;

        /// <summary>The acorn's slowest approach that still takes a hit off an item (a tumbling, spent acorn does not).</summary>
        public const float AcornHitSpeed = 4f;

        /// <summary>The share of its speed the acorn keeps as it breaks through an item.</summary>
        public const float PassThroughKeep = 0.72f;

        /// <summary>
        /// A shot ends once everything has been calm (slower than <see cref="CalmSpeed"/>) this long and at least
        /// <see cref="MinShotSeconds"/> passed; past <see cref="CapSeconds"/> once nothing is faster than <see cref="FreezeSpeed"/>;
        /// at <see cref="HardCapSeconds"/> whatever moves.
        /// </summary>
        public const float CalmSeconds = 0.25f, MinShotSeconds = 0.3f, CapSeconds = 4f, HardCapSeconds = 6f;

        public const float CalmSpeed = 0.08f, FreezeSpeed = 0.6f;

        /// <summary>The acorn is gone this long after its launch even if it is still on the page, or once it has struck something and slowed under <see cref="SpentSpeed"/>.</summary>
        public const float AcornLifeSeconds = 3f, SpentSpeed = 1.5f;

        /// <summary>The time between two hits (or two thuds) on one item: one impact is one hit, however many steps its contact lasts.</summary>
        public const float HitCooldown = 0.15f;

        /// <summary>A knock this hard (cells a second) that does no harm is a thud: the page's dust and shake.</summary>
        public const float ThudSpeed = 2.5f;

        /// <summary>How far past a broken item's box its burst still reaches a neighbour (cells).</summary>
        public const float BurstReach = 0.12f;

        /// <summary>Every body slows a little in the air: falls stay lively, but nothing slides for ever.</summary>
        public const float LinearDamping = 0.05f;

        /// <summary>The pouch, under the table's middle: the page draws the slingshot there on every phone.</summary>
        public const float PouchX = TableWidth / 2f, PouchY = -1.3f;

        private const Category TableCategory = Category.Cat1, ItemCategory = Category.Cat2, AcornCategory = Category.Cat3;

        private readonly IReadOnlyList<PhysicsStage> _stages;
        private readonly List<PhysicsItem> _items = new List<PhysicsItem>();
        private readonly List<PhysicsHit> _hits = new List<PhysicsHit>();
        private readonly List<PhysicsThud> _thuds = new List<PhysicsThud>();
        private readonly Dictionary<Body, PhysicsItem> _byBody = new Dictionary<Body, PhysicsItem>();
        private readonly List<(PhysicsItem Item, PhysicsBreakCause Cause, Vector2 From)> _pending = new List<(PhysicsItem, PhysicsBreakCause, Vector2)>();
        private SolverIterations _iterations = new SolverIterations { VelocityIterations = 10, PositionIterations = 8, TOIVelocityIterations = 8, TOIPositionIterations = 20, AutoClearForces = true };
        private World _world = new World();
        private Body? _acorn;
        private bool _acornTouched;
        private float _accumulator;
        private float _shotStart;
        private float _calmFor;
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

        /// <summary>Whether the table is empty after the last shot and the next stage waits for <see cref="NextStage"/>.</summary>
        public bool StageCleared { get; private set; }

        public PhysicsStage Current => _stages[Stage];

        /// <summary>The game's clock in seconds: it runs on through <see cref="Advance"/> between shots too (the debris' time), while the world stands still.</summary>
        public float Time { get; private set; }

        /// <summary>The fixed steps the world has taken since the game began (the determinism tests compare them).</summary>
        public int Steps { get; private set; }

        /// <summary>Whether a shot is playing (the world steps; no new shot until it ends).</summary>
        public bool Busy { get; private set; }

        /// <summary>The seconds since the shot was fired.</summary>
        public float ShotSeconds => Busy ? Time - _shotStart : 0f;

        /// <summary>When the last shot was fired, in the game's clock (−1 before the first).</summary>
        public float ShotAt { get; private set; } = -1f;

        /// <summary>The items standing, in their order on the table at the stage's start.</summary>
        public IReadOnlyList<PhysicsItem> Items => _items;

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

        /// <summary>The acorn in flight (null when none): its middle and turn.</summary>
        public (float X, float Y, float Angle)? Acorn => _acorn == null ? ((float, float, float)?)null : (_acorn.Position.X, _acorn.Position.Y, _acorn.Rotation);

        /// <summary>Where and when the acorn first hit an item (null before it hit), for the screen's little pop.</summary>
        public (float X, float Y, float At)? AcornPop { get; private set; }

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
        /// Launches an acorn from (<paramref name="x"/>, <paramref name="y"/>) at (<paramref name="vx"/>, <paramref name="vy"/>)
        /// cells a second (its speed is held between <see cref="MinSpeed"/> and <see cref="MaxSpeed"/>). False when no acorn
        /// is left, a shot plays, or the stage is cleared. The world steps on through <see cref="Advance"/>.
        /// </summary>
        public bool Fire(float x, float y, float vx, float vy)
        {
            if (Acorns <= 0 || Busy || StageCleared || Finished)
            {
                return false;
            }

            (vx, vy) = ClampSpeed(vx, vy);
            Acorns--;
            _hits.Clear();
            _thuds.Clear();
            AcornPop = null;
            _acornTouched = false;
            _accumulator = 0f;
            _calmFor = 0f;
            _shotStart = Time;
            ShotAt = Time;
            _acorn = _world.CreateCircle(AcornRadius, AcornDensity, new Vector2(x, y), BodyType.Dynamic);
            _acorn.IsBullet = true;
            _acorn.LinearVelocity = new Vector2(vx, vy);
            foreach (Fixture f in _acorn.FixtureList)
            {
                f.CollisionCategories = AcornCategory;
                f.CollidesWith = ItemCategory;
                f.Restitution = 0.3f;
                f.Friction = 0.4f;
            }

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
        /// The launch velocity that carries an acorn from (<paramref name="x"/>, <paramref name="y"/>) to the target in
        /// <paramref name="seconds"/> (the ballistic arc under <see cref="Gravity"/>), its speed held under <see cref="MaxSpeed"/>.
        /// </summary>
        public static (float Vx, float Vy) AimAt(float x, float y, float tx, float ty, float seconds = 0.42f)
        {
            float t = Math.Max(0.15f, seconds);
            float vx = (tx - x) / t;
            float vy = ((ty - y) / t) + (0.5f * Gravity * t);
            return ClampSpeed(vx, vy);
        }

        /// <summary>
        /// The launch speeds a tap tries, as shares of <see cref="MaxSpeed"/>: straight shots from the strongest down, then lobs
        /// from the shortest up (<see cref="Candidates"/>).
        /// </summary>
        public static readonly float[] AimShares = { 1f, 0.86f, 0.72f, 0.6f, 0.5f };

        /// <summary>
        /// The launch velocities at <paramref name="speed"/> whose arc passes through (<paramref name="tx"/>, <paramref name="ty"/>):
        /// the low (straight) one, then the high one (the lob); none when the point is out of its reach.
        /// </summary>
        public static IEnumerable<(float Vx, float Vy)> Launches(float x, float y, float tx, float ty, float speed)
        {
            float dx = tx - x, dy = ty - y;
            if (Math.Abs(dx) < 0.02f)
            {
                dx = dx < 0f ? -0.02f : 0.02f;
            }

            float v2 = speed * speed, adx = Math.Abs(dx);
            float disc = (v2 * v2) - (Gravity * ((Gravity * dx * dx) + (2f * dy * v2)));
            if (disc < 0f)
            {
                yield break;
            }

            float root = (float)Math.Sqrt(disc);
            foreach (float sign in new[] { -1f, 1f })
            {
                double angle = Math.Atan((v2 + (sign * root)) / (Gravity * adx));
                yield return ((float)(Math.Sign(dx) * speed * Math.Cos(angle)), (float)(speed * Math.Sin(angle)));
            }
        }

        /// <summary>
        /// The launches a tap on <paramref name="item"/> tries, in order: at its middle, then a little to either side and over its
        /// top (an item peeking out from behind another); for each point straight shots from the strongest down, then lobs
        /// from the shortest up.
        /// </summary>
        public static IEnumerable<(float Vx, float Vy)> Candidates(PhysicsItem item, float x, float y)
        {
            float c = (float)Math.Cos(item.Angle), s = (float)Math.Sin(item.Angle);
            float ox = item.Width * 0.3f, oy = item.Height * 0.3f;
            var points = new[] { (0f, 0f), (-ox, 0f), (ox, 0f), (0f, oy) };
            foreach ((float lx, float ly) in points)
            {
                float tx = item.X + (lx * c) - (ly * s), ty = item.Y + (lx * s) + (ly * c);
                foreach (float share in AimShares)
                {
                    foreach ((float vx, float vy) in Launches(x, y, tx, ty, MaxSpeed * share))
                    {
                        yield return (vx, vy);
                        break;
                    }
                }

                for (int i = AimShares.Length - 1; i >= 0; i--)
                {
                    int n = 0;
                    foreach ((float vx, float vy) in Launches(x, y, tx, ty, MaxSpeed * AimShares[i]))
                    {
                        if (n++ == 1)
                        {
                            yield return (vx, vy);
                        }
                    }
                }
            }
        }

        /// <summary>The launches of <see cref="Candidates"/> whose arc reaches <paramref name="item"/> before any other item, in the same order.</summary>
        public IEnumerable<(float Vx, float Vy)> AimsAt(PhysicsItem item, float x, float y)
        {
            foreach ((float vx, float vy) in Candidates(item, x, y))
            {
                if (FirstOnPath(x, y, vx, vy) == item)
                {
                    yield return (vx, vy);
                }
            }
        }

        /// <summary>
        /// The velocity a tap on <paramref name="item"/> fires with: the first of <see cref="Candidates"/> whose arc reaches it
        /// before any other item (a full-strength straight shot when it can), else the full-strength shot at its middle (it then
        /// hits what is in the way, as a real shot would).
        /// </summary>
        public (float Vx, float Vy) AimAtItem(PhysicsItem item, float x, float y)
        {
            foreach ((float vx, float vy) in AimsAt(item, x, y))
            {
                return (vx, vy);
            }

            foreach ((float vx, float vy) in Launches(x, y, item.X, item.Y, MaxSpeed))
            {
                return (vx, vy);
            }

            return AimAt(x, y, item.X, item.Y);
        }

        /// <summary>Whether some arc a tap tries reaches <paramref name="item"/> before any other item.</summary>
        public bool Reachable(PhysicsItem item, float x, float y)
        {
            foreach ((float _, float _) in AimsAt(item, x, y))
            {
                return true;
            }

            return false;
        }

        /// <summary>The item the acorn would hit first along its arc (null: none), the items standing as they are now.</summary>
        public PhysicsItem? FirstOnPath(float x, float y, float vx, float vy) => PathHit(x, y, vx, vy)?.Item;

        /// <summary>
        /// The item the acorn would hit first along its arc, where it would touch it and after how long (null: none), the items
        /// standing as they are now (the aim's dots end there).
        /// </summary>
        public (PhysicsItem Item, float X, float Y, float T)? PathHit(float x, float y, float vx, float vy)
        {
            (vx, vy) = ClampSpeed(vx, vy);
            float px = x, py = y;
            for (int i = 1; i <= 240; i++)
            {
                vy -= Gravity * Step;
                float nx = px + (vx * Step), ny = py + (vy * Step);
                PhysicsItem? hit = null;
                float best = float.MaxValue;
                foreach (PhysicsItem item in _items)
                {
                    float d = SegmentDistance(item, px, py, nx, ny, out float along);
                    if (d <= AcornRadius && along < best)
                    {
                        best = along;
                        hit = item;
                    }
                }

                if (hit != null)
                {
                    return (hit, px + ((nx - px) * best), py + ((ny - py) * best), (i - 1 + best) * Step);
                }

                px = nx;
                py = ny;
                if (py < FloorY - 2f || px < LeftBound - 1f || px > RightBound + 1f)
                {
                    return null;
                }
            }

            return null;
        }

        /// <summary>The acorn's arc from (x, y) at (vx, vy): <paramref name="count"/> points <paramref name="every"/> seconds apart, as the world's steps move it.</summary>
        public static IEnumerable<(float X, float Y, float T)> Trajectory(float x, float y, float vx, float vy, int count, float every)
        {
            (vx, vy) = ClampSpeed(vx, vy);
            int stepsEach = Math.Max(1, (int)Math.Round(every / Step));
            float px = x, py = y;
            for (int i = 1; i <= count * stepsEach; i++)
            {
                vy -= Gravity * Step;
                px += vx * Step;
                py += vy * Step;
                if (i % stepsEach == 0)
                {
                    yield return (px, py, i * Step);
                }
            }
        }

        /// <summary>A launch's speed held between the slowest and the fastest.</summary>
        public static (float Vx, float Vy) ClampSpeed(float vx, float vy)
        {
            float speed = (float)Math.Sqrt((vx * vx) + (vy * vy));
            if (speed < 1e-4f)
            {
                return (0f, MinSpeed);
            }

            float s = Math.Max(MinSpeed, Math.Min(MaxSpeed, speed)) / speed;
            return (vx * s, vy * s);
        }

        /// <summary>Whether everything stands still: no acorn, and every item slower than <see cref="CalmSpeed"/> (or asleep).</summary>
        public bool Calm()
        {
            if (_acorn != null)
            {
                return false;
            }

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

        /// <summary>One fixed step: the world moves, impacts are counted, broken items go, and the shot's end is checked.</summary>
        private void StepOnce()
        {
            _world.Step(Step, ref _iterations);
            Steps++;
            Time += Step;
            if (_damage)
            {
                AfterStep();
            }
        }

        private void AfterStep()
        {
            // The acorn is spent once it left the page, lived its time, or came to rest on what it struck.
            if (_acorn != null)
            {
                Vector2 a = _acorn.Position;
                bool resting = _acornTouched && _acorn.LinearVelocity.LengthSquared() < SpentSpeed * SpentSpeed;
                if (resting || a.Y < FloorY - 1f || a.X < LeftBound - 1f || a.X > RightBound + 1f || Time - _shotStart > AcornLifeSeconds)
                {
                    _world.Remove(_acorn);
                    _acorn = null;
                }
            }

            foreach (PhysicsItem item in _items)
            {
                if (item.Hp > 0 && item.Y - (item.Height / 2f) < FloorY || item.X < LeftBound || item.X > RightBound)
                {
                    Vector2 v = item.Body.LinearVelocity;
                    item.Hp = 0;
                    _hits.Add(new PhysicsHit(item.Id, item.Kind, 0, item.X, Math.Max(item.Y, FloorY + (item.Height / 2f)), item.Angle, v.X, v.Y, v.Length(), Time, PhysicsBreakCause.Fall));
                    _pending.Add((item, PhysicsBreakCause.Fall, item.Body.Position));
                }
            }

            ApplyPending();
            float shot = Time - _shotStart;
            _calmFor = Calm() ? _calmFor + Step : 0f;
            bool end = (shot >= MinShotSeconds && _calmFor >= CalmSeconds)
                || (shot >= CapSeconds && _acorn == null && !AnyFaster(FreezeSpeed))
                || shot >= HardCapSeconds;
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
            if (_acorn != null)
            {
                _world.Remove(_acorn);
                _acorn = null;
            }

            Freeze();
            Busy = false;
            _calmFor = 0f;
            StageCleared = _items.Count == 0;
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
        /// came from: the acorn, or the body that knocked it), at the point nearest the break, so a tower over it tips.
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
                float gap = d.Length() - (Math.Max(other.Width, other.Height) / 2f);
                if (gap > reach)
                {
                    continue;
                }

                float length = d.Length();
                Vector2 away = length > 1e-4f ? d / length : new Vector2(0f, 1f);
                Vector2 dir = away + (blow * 0.6f);
                float dirLength = dir.Length();
                dir = dirLength > 1e-4f ? dir / dirLength : away;

                // Nearer neighbours get more of it; the push lands between the two middles, off the neighbour's centre.
                float share = 1f - (0.5f * Math.Max(0f, gap) / reach);
                Vector2 at = other.Body.WorldCenter - (away * Math.Min(other.Width, other.Height) * 0.35f);
                other.Body.ApplyLinearImpulse(dir * other.Body.Mass * speed * share, at);
            }
        }

        /// <summary>
        /// Before each contact is solved: the acorn's knock on an item takes a hit (and lets it through what it breaks); any
        /// other knock costs an item a hit when the speed it takes away from that item passes its material's threshold (and lets
        /// the other body through what it breaks); a harmless hard knock is a thud.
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

            float approach = Approach(contact, a, b, out Vector2 point);
            if (a == _acorn || b == _acorn)
            {
                _acornTouched = true;
                PhysicsItem? target = a == _acorn ? ib : ia;
                if (target == null || target.Hp <= 0)
                {
                    // What broke this step is gone at its end: the acorn flies on through it.
                    contact.Enabled = false;
                    return;
                }

                if (approach >= AcornHitSpeed && Damage(target, PhysicsBreakCause.Acorn, approach, _acorn!.Position))
                {
                    AcornPop ??= (point.X, point.Y, Time);
                    if (target.Hp <= 0)
                    {
                        // Through what it breaks, a little slower.
                        contact.Enabled = false;
                        _acorn.LinearVelocity *= PassThroughKeep;
                    }
                }

                return;
            }

            if ((ia != null && ia.Hp <= 0) || (ib != null && ib.Hp <= 0))
            {
                // What broke this step is gone at its end: nothing rests on it meanwhile.
                contact.Enabled = false;
                return;
            }

            if (approach <= 0f)
            {
                return;
            }

            float ma = a.BodyType == BodyType.Dynamic ? a.Mass : float.PositiveInfinity;
            float mb = b.BodyType == BodyType.Dynamic ? b.Mass : float.PositiveInfinity;
            bool broke = false;
            if (ia != null)
            {
                broke |= Impact(ia, approach * Share(mb, ma), b.Position, point, Math.Min(ma, mb));
            }

            if (ib != null)
            {
                broke |= Impact(ib, approach * Share(ma, mb), a.Position, point, Math.Min(ma, mb));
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
        private bool Impact(PhysicsItem item, float speed, Vector2 from, Vector2 point, float lighter)
        {
            if (speed >= item.Spec.Threshold)
            {
                return Damage(item, PhysicsBreakCause.Impact, speed, from) && item.Hp <= 0;
            }

            if (speed >= ThudSpeed && (item.LastThud < 0f || Time - item.LastThud >= HitCooldown))
            {
                item.LastThud = Time;
                _thuds.Add(new PhysicsThud(point.X, point.Y, speed, Math.Max(item.Body.Mass, float.IsPositiveInfinity(lighter) ? 0f : lighter), Time));
            }

            return false;
        }

        /// <summary>One hit off <paramref name="item"/> (none within its cooldown); a broken one leaves at the step's end. True when it took the hit.</summary>
        private bool Damage(PhysicsItem item, PhysicsBreakCause cause, float strength, Vector2 from)
        {
            if (item.Hp <= 0 || (item.LastDamage >= 0f && Time - item.LastDamage < HitCooldown))
            {
                return false;
            }

            item.LastDamage = Time;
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

        /// <summary>The distance from a segment to an item's outline (its box turned, a circle round), and how far along the segment (0–1) it comes closest.</summary>
        private static float SegmentDistance(PhysicsItem item, float x0, float y0, float x1, float y1, out float along)
        {
            // Into the item's own frame, where its box is axis-aligned; a few samples along the short step are enough.
            float c = (float)Math.Cos(-item.Angle), s = (float)Math.Sin(-item.Angle);
            float hw = item.Width / 2f, hh = item.Height / 2f;
            bool round = item.Spec.Shape == PhysicsShape.Circle;
            float best = float.MaxValue;
            along = 1f;
            const int samples = 4;
            for (int i = 0; i <= samples; i++)
            {
                float t = i / (float)samples;
                float wx = x0 + ((x1 - x0) * t) - item.X, wy = y0 + ((y1 - y0) * t) - item.Y;
                float d;
                if (round)
                {
                    d = Math.Max(0f, (float)Math.Sqrt((wx * wx) + (wy * wy)) - hw);
                }
                else
                {
                    float lx = (wx * c) - (wy * s), ly = (wx * s) + (wy * c);
                    float dx = Math.Max(0f, Math.Abs(lx) - (hw * 0.96f)), dy = Math.Max(0f, Math.Abs(ly) - (hh * 0.98f));
                    d = (float)Math.Sqrt((dx * dx) + (dy * dy));
                }

                if (d < best)
                {
                    best = d;
                    along = t;
                }
            }

            return best;
        }

        private void Load(int stage)
        {
            Stage = stage;
            StageCleared = false;
            Busy = false;
            _items.Clear();
            _byBody.Clear();
            _hits.Clear();
            _thuds.Clear();
            _pending.Clear();
            AcornPop = null;
            _acorn = null;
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
