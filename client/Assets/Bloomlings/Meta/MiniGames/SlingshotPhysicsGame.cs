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
    /// <summary>Why an item broke: the acorn hit it, it struck something or was struck too hard, it fell off its shelf, or it stayed stuck after the nudge.</summary>
    public enum PhysicsBreakCause
    {
        Acorn,
        Impact,
        Fall,
        Stuck,
    }

    /// <summary>One jar, pot or crate as a rigid body: its id, kind, hits left, and where it is (world units, y up; a cell is 1).</summary>
    public sealed class PhysicsItem
    {
        internal PhysicsItem(int id, ShelfItemKind kind, Body body)
        {
            Id = id;
            Kind = kind;
            Hp = SlingshotGame.HitsOf(kind);
            Body = body;
        }

        public int Id { get; }

        public ShelfItemKind Kind { get; }

        public int Hp { get; internal set; }

        /// <summary>The item box's middle (its body's origin) and its turn in radians, counter-clockwise.</summary>
        public float X => Body.Position.X;

        public float Y => Body.Position.Y;

        public float Angle => Body.Rotation;

        /// <summary>Whether the body still moves (not asleep).</summary>
        public bool Moving => Body.Awake;

        /// <summary>When it last took a hit, in the game's clock (the screen's white flash), or −1.</summary>
        public float HitAt { get; internal set; } = -1f;

        internal Body Body { get; }

        internal float LastDamage { get; set; } = -1f;
    }

    /// <summary>A hit an item took during a shot: when (the game's clock), which item, its hits left after it, where, and why.</summary>
    public readonly struct PhysicsHit
    {
        public PhysicsHit(int id, ShelfItemKind kind, int hpAfter, float x, float y, float angle, float at, PhysicsBreakCause cause)
        {
            Id = id;
            Kind = kind;
            HpAfter = hpAfter;
            X = x;
            Y = y;
            Angle = angle;
            At = at;
            Cause = cause;
        }

        public int Id { get; }

        public ShelfItemKind Kind { get; }

        public int HpAfter { get; }

        public float X { get; }

        public float Y { get; }

        public float Angle { get; }

        public float At { get; }

        public PhysicsBreakCause Cause { get; }

        public bool Broke => HpAfter <= 0;
    }

    /// <summary>
    /// Twig's Slingshot with real 2D rigid bodies (Aether.Physics2D, a Box2D port in pure C#), the owner's ask of 2026-12-13 to
    /// compare with the precomputed falls of <see cref="SlingshotGame"/>: the same six stages, rewards, items and acorns.
    /// <list type="bullet">
    /// <item><description>World units are cells, y up: the lower plank's top is y = 0, the upper one's
    /// <see cref="UpperPlankTop"/>; a shelf runs from x = 0 to <see cref="SlingshotGame.Columns"/> with a little overhang and
    /// no lip. Jars are chamfered boxes, pots trapezoids on their narrow foot, crates boxes.</description></item>
    /// <item><description>A shot is an acorn launched from a point with a velocity (the screen's pull, or <see cref="AimAt"/>
    /// for a tap). It flies in front of the planks and hits the first item on its path: one hit off it, its momentum
    /// pushes, and it is gone.</description></item>
    /// <item><description>Damage comes from impacts: the speed an item's contact takes away from it (the approach speed shared by
    /// the two masses) over its material's threshold costs one hit; glass breaks on any solid knock or fall, clay cracks,
    /// crates hold all but hard hits. An item that falls off its shelf or the screen breaks.</description></item>
    /// <item><description>The world steps only during a shot, in fixed steps of <see cref="Step"/> seconds (an accumulator), so
    /// the result depends on the shots alone, never on the frame rate. A shot ends when every body sleeps, or at
    /// <see cref="CapSeconds"/>; then an item leaning on another, hanging over an end or still moving gets one nudge, and
    /// what is still stuck <see cref="NudgeSeconds"/> later breaks: nothing stays stuck.</description></item>
    /// </list>
    /// Engine-free; the same build and the same shots give the same shelf, bit for bit.
    /// </summary>
    public sealed class SlingshotPhysicsGame
    {
        /// <summary>The fixed step and the most steps one <see cref="Advance"/> takes (a slow frame does not spiral).</summary>
        public const float Step = 1f / 60f;

        public const int MaxStepsPerAdvance = 15;

        /// <summary>Gravity, in cells a second squared: a little stronger than life, so falls read quickly on a phone.</summary>
        public const float Gravity = 20f;

        /// <summary>The lower plank's top is 0; the upper one's is four cells of items, a plank and half a cell higher (the page's layout).</summary>
        public const float UpperPlankTop = SlingshotGame.MaxStack + 0.2f + 0.5f;

        public const float PlankThickness = 0.2f, PlankOverhang = 0.18f;

        /// <summary>An item's box (the drawing's), as a share of a cell: the same as the precomputed version's.</summary>
        public const float ItemWidth = 0.78f, ItemHeight = 0.92f;

        /// <summary>Below this line (under the lower plank) or past these sides an item has fallen to the floor or off the screen.</summary>
        public const float FloorY = -1.2f, LeftBound = -1.6f, RightBound = SlingshotGame.Columns + 1.6f;

        /// <summary>The acorn: its radius, and the fastest launch (a full pull).</summary>
        public const float AcornRadius = 0.16f, MaxSpeed = 21f, MinSpeed = 4f;

        /// <summary>The acorn's density: heavy for its size, so its push topples what one hit does not break.</summary>
        public const float AcornDensity = 14f;

        /// <summary>A shot's longest run before the nudge, the nudge's run, and the shortest shot (a body may sleep at once).</summary>
        public const float CapSeconds = 3f, NudgeSeconds = 1.2f, MinShotSeconds = 0.3f;

        /// <summary>The acorn is gone this long after its launch if it hit nothing (off the screen long before).</summary>
        public const float AcornLifeSeconds = 2.5f;

        /// <summary>An item leans when its turn is this far (radians) from lying on a side; it then rests on something it should not.</summary>
        public const float LeanTolerance = 0.27f;

        /// <summary>Faster than this (cells a second) at the shot's check an item still moves: it is pushed, and breaks if it moves on.</summary>
        public const float StuckSpeed = 0.5f;

        /// <summary>The time between two hits on one item: one impact is one hit, however many steps its contact lasts.</summary>
        public const float HitCooldown = 0.15f;

        /// <summary>The pouch, under the shelves' middle, a little below the lower plank: the page draws the slingshot there on every phone.</summary>
        public const float PouchX = SlingshotGame.Columns / 2f, PouchY = -1.3f;

        private const Category PlankCategory = Category.Cat1, ItemCategory = Category.Cat2, AcornCategory = Category.Cat3;

        private readonly IReadOnlyList<SlingshotStage> _stages;
        private readonly List<PhysicsItem> _items = new List<PhysicsItem>();
        private readonly List<PhysicsHit> _hits = new List<PhysicsHit>();
        private readonly Dictionary<Body, PhysicsItem> _byBody = new Dictionary<Body, PhysicsItem>();
        private readonly List<(PhysicsItem Item, PhysicsBreakCause Cause)> _pending = new List<(PhysicsItem, PhysicsBreakCause)>();
        private SolverIterations _iterations = new SolverIterations { VelocityIterations = 10, PositionIterations = 8, TOIVelocityIterations = 8, TOIPositionIterations = 20, AutoClearForces = true };
        private World _world = new World();
        private Body? _acorn;
        private bool _acornHit;
        private float _accumulator;
        private float _shotStart;
        private float _nudgeStart = -1f;
        private bool _damage;
        private int _nextId;

        public SlingshotPhysicsGame()
            : this(SlingshotGame.Stages)
        {
        }

        /// <summary>A game on its own stages (tests use small shelves).</summary>
        public SlingshotPhysicsGame(IReadOnlyList<SlingshotStage> stages)
        {
            _stages = stages;
            Acorns = SlingshotGame.StartAcorns;
            Load(0);
        }

        /// <summary>The stage on the shelves (0-based), and whether the last one is won.</summary>
        public int Stage { get; private set; }

        public bool Finished { get; private set; }

        public int Acorns { get; private set; }

        public int StageCount => _stages.Count;

        /// <summary>Whether the shelves are empty after the last shot and the next stage waits for <see cref="NextStage"/>.</summary>
        public bool StageCleared { get; private set; }

        public SlingshotStage Current => _stages[Stage];

        /// <summary>The game's clock in seconds: it runs on through <see cref="Advance"/> between shots too (the shards' time), while the world stands still.</summary>
        public float Time { get; private set; }

        /// <summary>The fixed steps the world has taken since the game began (the determinism tests compare them).</summary>
        public int Steps { get; private set; }

        /// <summary>Whether a shot is playing (the world steps; no new shot until it ends).</summary>
        public bool Busy { get; private set; }

        /// <summary>The seconds since the shot was fired.</summary>
        public float ShotSeconds => Busy ? Time - _shotStart : 0f;

        /// <summary>Whether the last shot needed the nudge (an item leaning, hanging or still moving at the cap).</summary>
        public bool Nudged { get; private set; }

        /// <summary>The items standing, in their order on the shelves at the stage's start.</summary>
        public IReadOnlyList<PhysicsItem> Items => _items;

        /// <summary>The hits of the current or last shot, in time order (the screen's sounds, flashes and shards).</summary>
        public IReadOnlyList<PhysicsHit> Hits => _hits;

        /// <summary>The acorn in flight (null when none): its middle and turn.</summary>
        public (float X, float Y, float Angle)? Acorn => _acorn == null ? ((float, float, float)?)null : (_acorn.Position.X, _acorn.Position.Y, _acorn.Rotation);

        /// <summary>Where and when the acorn hit its item (null before it hit), for the screen's little pop.</summary>
        public (float X, float Y, float At)? AcornPop { get; private set; }

        public void AddAcorns(int count) => Acorns += Math.Max(0, count);

        /// <summary>The next stage onto the shelves once this one is cleared; past the last one the game is finished.</summary>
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
            AcornPop = null;
            _acornHit = false;
            _nudgeStart = -1f;
            Nudged = false;
            _accumulator = 0f;
            _shotStart = Time;
            _acorn = _world.CreateCircle(AcornRadius, AcornDensity, new Vector2(x, y), BodyType.Dynamic);
            _acorn.IsBullet = true;
            _acorn.LinearVelocity = new Vector2(vx, vy);
            foreach (Fixture f in _acorn.FixtureList)
            {
                f.CollisionCategories = AcornCategory;
                f.CollidesWith = ItemCategory;
                f.Restitution = 0.2f;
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

        /// <summary>Plays the shot to its end at once (tests, the bot and the preview's setup).</summary>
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
        /// The velocity a tap on <paramref name="item"/> fires with: the quickest of a few arcs whose path reaches it before any
        /// other item, else the plain one (it then hits what is in the way, as a real shot would).
        /// </summary>
        public (float Vx, float Vy) AimAtItem(PhysicsItem item, float x, float y)
        {
            float[] times = { 0.36f, 0.45f, 0.55f, 0.66f, 0.78f, 0.9f };
            foreach (float t in times)
            {
                (float vx, float vy) = AimAt(x, y, item.X, item.Y, t);
                if (FirstOnPath(x, y, vx, vy) == item)
                {
                    return (vx, vy);
                }
            }

            return AimAt(x, y, item.X, item.Y, times[1]);
        }

        /// <summary>The item the acorn would hit first along its arc (null: none), the items standing as they are now.</summary>
        public PhysicsItem? FirstOnPath(float x, float y, float vx, float vy)
        {
            (vx, vy) = ClampSpeed(vx, vy);
            float px = x, py = y;
            for (int i = 0; i < 240; i++)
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
                    return hit;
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
            // The acorn is spent once it hit (its push is in the step that hit) or left the screen.
            if (_acorn != null)
            {
                Vector2 a = _acorn.Position;
                if (_acornHit || a.Y < FloorY - 3f || a.X < LeftBound - 1f || a.X > RightBound + 1f || Time - _shotStart > AcornLifeSeconds)
                {
                    _world.Remove(_acorn);
                    _acorn = null;
                }
            }

            foreach (PhysicsItem item in _items)
            {
                if (item.Y < FloorY || item.X < LeftBound || item.X > RightBound)
                {
                    _pending.Add((item, PhysicsBreakCause.Fall));
                }
            }

            ApplyPending();
            float shot = Time - _shotStart;
            bool resting = _acorn == null && AllAsleep();
            if (_nudgeStart < 0f)
            {
                if ((resting && shot >= MinShotSeconds) || shot >= CapSeconds)
                {
                    List<PhysicsItem> stuck = Stuck();
                    if (stuck.Count == 0)
                    {
                        EndShot();
                        return;
                    }

                    Nudge(stuck);
                }

                return;
            }

            if ((resting && Time - _nudgeStart >= MinShotSeconds) || Time - _nudgeStart >= NudgeSeconds)
            {
                // What the nudge could not free breaks: nothing stays stuck on the shelf.
                foreach (PhysicsItem item in Stuck())
                {
                    _pending.Add((item, PhysicsBreakCause.Stuck));
                }

                ApplyPending();
                EndShot();
            }
        }

        private void EndShot()
        {
            if (_acorn != null)
            {
                _world.Remove(_acorn);
                _acorn = null;
            }

            foreach (PhysicsItem item in _items)
            {
                // The shelf stands still between shots: what rests is put to sleep, so waiting changes nothing.
                item.Body.LinearVelocity = Vector2.Zero;
                item.Body.AngularVelocity = 0f;
                item.Body.Awake = false;
            }

            Busy = false;
            _nudgeStart = -1f;
            StageCleared = _items.Count == 0;
        }

        private bool AllAsleep()
        {
            foreach (PhysicsItem item in _items)
            {
                if (item.Body.Awake)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// The items that rest where they should not: leaning (not lying on a side), hanging past a plank's end, or still
        /// moving at a speed (an upright item merely awake beside a moving one is not stuck).
        /// </summary>
        public List<PhysicsItem> Stuck()
        {
            var stuck = new List<PhysicsItem>();
            foreach (PhysicsItem item in _items)
            {
                Vector2 v = item.Body.LinearVelocity;
                bool moving = (v.X * v.X) + (v.Y * v.Y) > StuckSpeed * StuckSpeed || Math.Abs(item.Body.AngularVelocity) > StuckSpeed * 2f;
                if (moving || Leaning(item.Angle) || item.X < -PlankOverhang || item.X > SlingshotGame.Columns + PlankOverhang)
                {
                    stuck.Add(item);
                }
            }

            return stuck;
        }

        /// <summary>Whether a turn is far from every side's flat rest (0, 90, 180 and 270 degrees).</summary>
        public static bool Leaning(float angle)
        {
            const float quarter = (float)(Math.PI / 2);
            float a = angle % quarter;
            if (a < 0f)
            {
                a += quarter;
            }

            return Math.Min(a, quarter - a) > LeanTolerance;
        }

        /// <summary>One push for each stuck item: off the end it hangs over, else towards the nearer end, a little up.</summary>
        private void Nudge(List<PhysicsItem> stuck)
        {
            Nudged = true;
            _nudgeStart = Time;
            const float middle = SlingshotGame.Columns / 2f;
            foreach (PhysicsItem item in stuck)
            {
                float side = item.X < middle ? -1f : 1f;
                Body b = item.Body;
                b.Awake = true;
                b.ApplyLinearImpulse(new Vector2(side * b.Mass * 2.6f, b.Mass * 1.2f), b.WorldCenter + new Vector2(0f, ItemHeight * 0.3f));
            }
        }

        private void ApplyPending()
        {
            foreach ((PhysicsItem item, PhysicsBreakCause cause) in _pending)
            {
                if (!_byBody.ContainsKey(item.Body))
                {
                    continue;
                }

                if (cause == PhysicsBreakCause.Fall || cause == PhysicsBreakCause.Stuck)
                {
                    item.Hp = 0;
                }

                if (cause != PhysicsBreakCause.Impact && cause != PhysicsBreakCause.Acorn)
                {
                    _hits.Add(new PhysicsHit(item.Id, item.Kind, 0, item.X, item.Y, item.Angle, Time, cause));
                }

                if (item.Hp <= 0)
                {
                    _byBody.Remove(item.Body);
                    _items.Remove(item);
                    _world.Remove(item.Body);
                }
            }

            _pending.Clear();
        }

        /// <summary>
        /// Before each contact is solved: the acorn's first touch on an item is its one hit; any other touch costs an item a
        /// hit when the speed it takes away from that item passes the item's threshold.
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

            if (a == _acorn || b == _acorn)
            {
                PhysicsItem? target = a == _acorn ? ib : ia;
                if (!_acornHit && target != null)
                {
                    _acornHit = true;
                    Vector2 at = _acorn!.Position;
                    AcornPop = (at.X, at.Y, Time);
                    Damage(target, PhysicsBreakCause.Acorn);
                }

                return;
            }

            contact.GetWorldManifold(out Vector2 normal, out FixedArray2<Vector2> points);
            int count = contact.Manifold.PointCount;
            float approach = 0f;
            for (int i = 0; i < count; i++)
            {
                Vector2 p = points[i];
                Vector2 rel = b.GetLinearVelocityFromWorldPoint(p) - a.GetLinearVelocityFromWorldPoint(p);
                approach = Math.Max(approach, -((rel.X * normal.X) + (rel.Y * normal.Y)));
            }

            if (approach <= 0f)
            {
                return;
            }

            float ma = a.BodyType == BodyType.Dynamic ? a.Mass : float.PositiveInfinity;
            float mb = b.BodyType == BodyType.Dynamic ? b.Mass : float.PositiveInfinity;
            if (ia != null)
            {
                Impact(ia, approach * Share(mb, ma));
            }

            if (ib != null)
            {
                Impact(ib, approach * Share(ma, mb));
            }
        }

        /// <summary>The share of the approach speed a body of mass <paramref name="mine"/> loses against <paramref name="other"/> (all of it against a plank).</summary>
        private static float Share(float other, float mine) =>
            float.IsPositiveInfinity(other) ? 1f : float.IsPositiveInfinity(mine) ? 0f : other / (other + mine);

        /// <summary>The speed an impact must take away from an item of <paramref name="kind"/> to cost it a hit.</summary>
        public static float Threshold(ShelfItemKind kind) => kind switch
        {
            ShelfItemKind.Glass => 2.2f,
            ShelfItemKind.Clay => 3.6f,
            _ => 5.5f,
        };

        private void Impact(PhysicsItem item, float speed)
        {
            if (speed >= Threshold(item.Kind))
            {
                Damage(item, PhysicsBreakCause.Impact);
            }
        }

        private void Damage(PhysicsItem item, PhysicsBreakCause cause)
        {
            if (item.Hp <= 0 || (item.LastDamage >= 0f && Time - item.LastDamage < HitCooldown))
            {
                return;
            }

            item.LastDamage = Time;
            item.HitAt = Time;
            item.Hp--;
            _hits.Add(new PhysicsHit(item.Id, item.Kind, item.Hp, item.X, item.Y, item.Angle, Time, cause));
            if (item.Hp <= 0)
            {
                _pending.Add((item, cause));
            }
        }

        /// <summary>The distance from a segment to an item's box (turned), and how far along the segment (0–1) it comes closest.</summary>
        private static float SegmentDistance(PhysicsItem item, float x0, float y0, float x1, float y1, out float along)
        {
            // Into the item's own frame, where its box is axis-aligned; a few samples along the short step are enough.
            float c = (float)Math.Cos(-item.Angle), s = (float)Math.Sin(-item.Angle);
            float best = float.MaxValue;
            along = 1f;
            const int samples = 4;
            for (int i = 0; i <= samples; i++)
            {
                float t = i / (float)samples;
                float wx = x0 + ((x1 - x0) * t) - item.X, wy = y0 + ((y1 - y0) * t) - item.Y;
                float lx = (wx * c) - (wy * s), ly = (wx * s) + (wy * c);
                float dx = Math.Max(0f, Math.Abs(lx) - (ItemWidth * 0.42f)), dy = Math.Max(0f, Math.Abs(ly) - (ItemHeight * 0.46f));
                float d = (float)Math.Sqrt((dx * dx) + (dy * dy));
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
            _pending.Clear();
            AcornPop = null;
            _acorn = null;
            _world = new World(new Vector2(0f, -Gravity));

            // One thread: the contact solver's order, and so the result, never depends on the phone's cores.
            _world.ContactManager.CollideMultithreadThreshold = int.MaxValue;
            _world.ContactManager.VelocityConstraintsMultithreadThreshold = int.MaxValue;
            _world.ContactManager.PositionConstraintsMultithreadThreshold = int.MaxValue;
            _world.ContactManager.PreSolve = PreSolve;
            for (int s = 0; s < SlingshotGame.Shelves; s++)
            {
                float top = s == 0 ? UpperPlankTop : 0f;
                float width = SlingshotGame.Columns + (2f * PlankOverhang);
                Body plank = _world.CreateRectangle(width, PlankThickness, 1f, new Vector2(SlingshotGame.Columns / 2f, top - (PlankThickness / 2f)), 0f, BodyType.Static);
                foreach (Fixture f in plank.FixtureList)
                {
                    f.CollisionCategories = PlankCategory;
                    f.Friction = 0.6f;
                }
            }

            SlingshotStage st = _stages[stage];
            for (int s = 0; s < SlingshotGame.Shelves; s++)
            {
                string[] columns = s == 0 ? st.Upper : st.Lower;
                float plankTop = s == 0 ? UpperPlankTop : 0f;
                for (int c = 0; c < SlingshotGame.Columns; c++)
                {
                    string code = c < columns.Length ? columns[c] : string.Empty;
                    float y = plankTop;
                    for (int i = 0; i < code.Length && i < SlingshotGame.MaxStack; i++)
                    {
                        ShelfItemKind kind = code[i] switch
                        {
                            'c' => ShelfItemKind.Clay,
                            'w' => ShelfItemKind.Crate,
                            _ => ShelfItemKind.Glass,
                        };
                        PhysicsItem item = CreateItem(kind, c + 0.5f, y);
                        _items.Add(item);
                        _byBody[item.Body] = item;
                        y += ShapeHeight(kind) + 0.004f;
                    }
                }
            }

            // The stacks settle onto their planks before the first shot, without damage, then rest asleep.
            _damage = false;
            for (int i = 0; i < 240 && !AllAsleep(); i++)
            {
                _world.Step(Step, ref _iterations);
            }

            foreach (PhysicsItem item in _items)
            {
                item.Body.LinearVelocity = Vector2.Zero;
                item.Body.AngularVelocity = 0f;
                item.Body.Awake = false;
            }
        }

        /// <summary>The collider's height inside the item's box: crates are a little shorter (the drawing's).</summary>
        public static float ShapeHeight(ShelfItemKind kind) => kind == ShelfItemKind.Crate ? ItemHeight * 0.92f : ItemHeight;

        /// <summary>A body standing with its collider's foot at <paramref name="foot"/>; its origin is the drawn box's middle.</summary>
        private PhysicsItem CreateItem(ShelfItemKind kind, float x, float foot)
        {
            const float hh = ItemHeight / 2f;
            Body body = _world.CreateBody(new Vector2(x, foot + hh), 0f, BodyType.Dynamic);
            body.SleepingAllowed = true;
            body.AngularDamping = 0.6f;
            body.LinearDamping = 0.05f;
            Vertices shape;
            float density, friction;
            switch (kind)
            {
                case ShelfItemKind.Glass:
                {
                    // A jar: a chamfered box the width of the drawn glass.
                    float w = ItemWidth * 0.4f, k = 0.08f;
                    shape = new Vertices(new[]
                    {
                        new Vector2(-w + k, -hh), new Vector2(w - k, -hh), new Vector2(w, -hh + k), new Vector2(w, hh - k),
                        new Vector2(w - k, hh), new Vector2(-w + k, hh), new Vector2(-w, hh - k), new Vector2(-w, -hh + k),
                    });
                    density = 1f;
                    friction = 0.45f;
                    break;
                }

                case ShelfItemKind.Clay:
                {
                    // A pot: wide at its rim, narrow at its foot, so it tips more easily.
                    float rim = ItemWidth * 0.48f, narrow = ItemWidth * 0.3f;
                    shape = new Vertices(new[] { new Vector2(-narrow, -hh), new Vector2(narrow, -hh), new Vector2(rim, hh), new Vector2(-rim, hh) });
                    density = 1.7f;
                    friction = 0.7f;
                    break;
                }

                default:
                {
                    float w = ItemWidth * 0.46f, h = ShapeHeight(kind);
                    shape = new Vertices(new[] { new Vector2(-w, -hh), new Vector2(w, -hh), new Vector2(w, -hh + h), new Vector2(-w, -hh + h) });
                    density = 2.4f;
                    friction = 0.8f;
                    break;
                }
            }

            Fixture fixture = body.CreatePolygon(shape, density);
            fixture.Friction = friction;
            fixture.Restitution = 0.05f;
            fixture.CollisionCategories = ItemCategory;
            return new PhysicsItem(_nextId++, kind, body);
        }
    }
}
#endif
