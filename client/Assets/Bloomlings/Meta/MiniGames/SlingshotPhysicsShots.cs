// The physics slingshot's shots, one after another and over each other: like the game, it needs Jitter2 (BLOOMLINGS_PHYSICS3D);
// Unity compiles it to nothing.
#if BLOOMLINGS_PHYSICS3D
using System;
using System.Collections.Generic;
using Jitter2.LinearMath;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>
    /// What a tap picked: the view-plane point under the finger and, when a thing showed there, that thing and the place on it. The thing may
    /// be moving, and goes on while Twig winds up: <see cref="SlingshotPhysicsGame.Where"/> says where it shows now, and a shot at it
    /// (<see cref="SlingshotPhysicsGame.FireAt(in PhysicsAim)"/>) strikes it where it is when the acorn gets there.
    /// </summary>
    public readonly struct PhysicsAim
    {
        internal PhysicsAim(float u, float v, int id, in JVector local, in JVector at, in JQuaternion turn)
        {
            U = u;
            V = v;
            Id = id;
            Local = local;
            At = at;
            Turn = turn;
        }

        /// <summary>The point as it was tapped.</summary>
        public float U { get; }

        public float V { get; }

        /// <summary>The thing that showed there, or −1.</summary>
        public int Id { get; }

        /// <summary>The place tapped in the thing's own frame, from its centre of mass, and where the thing was then.</summary>
        internal JVector Local { get; }

        internal JVector At { get; }

        internal JQuaternion Turn { get; }
    }

    /// <summary>
    /// One acorn shot, from the pouch to its end: where it was aimed and where it strikes, when it left and when it struck, what it struck, and the
    /// acorn itself. Several may be on at once: a new one flies while what the ones before it brought down still falls.
    /// </summary>
    public sealed class PhysicsShot
    {
        internal PhysicsShot(float u, float v, float firedAt)
        {
            U = u;
            V = v;
            FiredAt = firedAt;
            StrikeAt = firedAt + SlingshotPhysicsGame.FlightSeconds;
        }

        /// <summary>The view-plane point it is aimed at; once it has struck, where that was.</summary>
        public float U { get; internal set; }

        public float V { get; internal set; }

        /// <summary>The world point it strikes: on the struck thing's surface, or where the line leaves the table's back for a miss.</summary>
        public float X => Point.X;

        public float Y => Point.Y;

        public float Z => Point.Z;

        /// <summary>When it left the pouch and when it strikes (the game's clock), and whether it has.</summary>
        public float FiredAt { get; }

        public float StrikeAt { get; internal set; }

        public bool Struck { get; internal set; }

        /// <summary>The thing it struck first, and its kind; −1 and null: a miss, or not yet.</summary>
        public int StruckId { get; internal set; } = -1;

        public PhysicsItemKind? StruckKind { get; internal set; }

        /// <summary>Where the acorn's middle is when it strikes (the end of the page's flight); it goes with a thing that moves.</summary>
        public (float X, float Y, float Z) From => (Middle.X, Middle.Y, Middle.Z);

        /// <summary>The acorn as a body from the strike until the tables are done with it; null before and after.</summary>
        public PhysicsAcorn? Acorn { get; internal set; }

        /// <summary>
        /// How the acorn is turned <paramref name="before"/> seconds before it strikes, tumbling as it does then: the page's flight
        /// ends upright, as the body starts.
        /// </summary>
        public PhysicsRotation Turn(float before) => PhysicsRotation.About(Way.Z, 0f, -Way.X, -SlingshotPhysicsGame.AcornSpin * before);

        internal JVector Point { get; set; }

        internal JVector Middle { get; set; }

        internal JVector Way { get; set; }

        /// <summary>The thing it was aimed at (null: at nothing), the place on it, where that was as the acorn left, and where the acorn would have struck it then.</summary>
        internal PhysicsItem? Aimed { get; set; }

        internal JVector Local { get; set; }

        internal JVector AimedFrom { get; set; }

        internal JVector MiddleFrom { get; set; }

        /// <summary>The steps of the shots' run when it left and when it first struck something, and how many the tables' world had taken when it left.</summary>
        internal int FiredStep { get; set; }

        internal int StruckStep { get; set; }

        internal int WorldStep { get; set; }
    }

    public sealed partial class SlingshotPhysicsGame
    {
        // ---- Shots over each other (the owner's word of 2026-12-22: "about a second, and the second one can be shot") ----
        //
        // Nothing waits for the tables: a shot may leave while things of the ones before it still fall. The first one starts a run of the
        // tables' world, the later ones join it, and it ends when everything stands still with no acorn in the air or on a table. A
        // shot that had the tables to itself plays exactly as it always did.

        /// <summary>
        /// How long after the last thing went the next one still counts on (seconds): the combo of quick shots, as long as its caption
        /// shows. A shot that lands later starts its own.
        /// </summary>
        public const float ComboKeep = 1.4f;

        private readonly List<PhysicsShot> _shots = new List<PhysicsShot>();
        private readonly List<PhysicsHit> _earlierHits = new List<PhysicsHit>();
        private readonly List<PhysicsThud> _earlierThuds = new List<PhysicsThud>();
        private readonly List<PhysicsTouch> _earlierTouches = new List<PhysicsTouch>();
        private readonly List<float> _combo = new List<float>();
        private int _worldSteps;

        /// <summary>The shots of this run, in the order they left; after it, the last run's.</summary>
        public IReadOnlyList<PhysicsShot> Shots => _shots;

        /// <summary>The hits, thuds and touches of the run before this one that may still show (<see cref="GroundKept"/>): a new shot must not wipe out what the last one broke.</summary>
        public IReadOnlyList<PhysicsHit> EarlierHits => _earlierHits;

        public IReadOnlyList<PhysicsThud> EarlierThuds => _earlierThuds;

        public IReadOnlyList<PhysicsTouch> EarlierTouches => _earlierTouches;

        /// <summary>
        /// The combo: when each thing of it went (the game's clock). It counts on over quick shots for as long as things keep going
        /// (<see cref="ComboKeep"/>).
        /// </summary>
        public IReadOnlyList<float> Combo => _combo;

        /// <summary>Where along the page the shot that began the combo was aimed (U).</summary>
        public float ComboU { get; private set; }

        /// <summary>Whether an acorn is in the air, on its way to the tables.</summary>
        public bool Flying
        {
            get
            {
                foreach (PhysicsShot shot in _shots)
                {
                    if (!shot.Struck)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>What a tap at the view-plane point (<paramref name="u"/>, <paramref name="v"/>) picks: the front-most thing showing there, though it moves.</summary>
        public PhysicsAim Aim(float u, float v)
        {
            if (Cast(u, v) is not { } hit)
            {
                return new PhysicsAim(u, v, -1, default, default, default);
            }

            JVector at = hit.Item.Body.Position;
            JQuaternion turn = hit.Item.Body.Orientation;
            return new PhysicsAim(u, v, hit.Item.Id, JVector.ConjugatedTransform(hit.At - at, turn), at, turn);
        }

        /// <summary>
        /// The nearest view-plane point on a thing to (u, v), within <paramref name="reach"/> cells: the first of rings of points round it,
        /// nearest ring first, that the strike's line finds one through (null: none).
        /// </summary>
        public (float U, float V)? Near(float u, float v, float reach)
        {
            const int rings = 3, around = 12;
            for (int ring = 1; ring <= rings; ring++)
            {
                float far = reach * ring / rings;
                for (int k = 0; k < around; k++)
                {
                    double a = 2.0 * Math.PI * k / around;
                    float su = u + (far * (float)Math.Cos(a)), sv = v + (far * (float)Math.Sin(a));
                    if (Cast(su, sv) != null)
                    {
                        return (su, sv);
                    }
                }
            }

            return null;
        }

        /// <summary>Where the place tapped shows now: on its thing while that is on the tables, else where it was tapped.</summary>
        public (float U, float V) Where(in PhysicsAim aim)
        {
            if (Find(aim.Id) is not { } item || Still(aim, item))
            {
                return (aim.U, aim.V);
            }

            JVector at = On(item, aim.Local);
            (float u, float v, _) = PhysicsView.Project(at.X, at.Y, at.Z);
            return (u, v);
        }

        /// <summary>
        /// What a tap means a moment after it: the thing tapped, wherever it has got to, when it will still be on the tables
        /// <paramref name="after"/> seconds from now (the acorn's way there); else what shows where it was tapped, or within
        /// <paramref name="reach"/> of it; null: nothing is left there, and no acorn should go.
        /// </summary>
        public PhysicsAim? Renew(in PhysicsAim aim, float after, float reach)
        {
            if (Find(aim.Id) is { } item && !Off(item.Body.Position + Goes(item, default, after)))
            {
                return aim;
            }

            PhysicsAim here = Aim(aim.U, aim.V);
            return here.Id >= 0 ? here : Near(aim.U, aim.V, reach) is (float u, float v) ? Aim(u, v) : (PhysicsAim?)null;
        }

        /// <summary>
        /// Shoots an acorn at what a tap picked: at its thing, wherever that is when the acorn gets there (it is followed on its way), or at
        /// the point when it is gone. False as <see cref="FireAt(float, float)"/>.
        /// </summary>
        public bool FireAt(in PhysicsAim aim)
        {
            if (Find(aim.Id) is not { } item || Still(aim, item))
            {
                return FireAt(aim.U, aim.V);
            }

            (JVector at, float u, float v) = Seen(item, aim.Local);
            return Fire(u, v, item, at);
        }

        private bool Fire(float u, float v, PhysicsItem? item, in JVector at)
        {
            if (Acorns <= 0 || StageCleared || Finished || _items.Count == 0 || !float.IsFinite(u) || !float.IsFinite(v))
            {
                return false;
            }

            Acorns--;
            bool joins = Busy;
            if (!joins)
            {
                Begin();
            }

            var shot = new PhysicsShot(u, v, Time) { FiredStep = _shotSteps, WorldStep = _worldSteps };
            Send(shot, item, at);
            (shot.AimedFrom, shot.MiddleFrom) = (shot.Point, shot.Middle);
            if (item != null)
            {
                shot.Local = JVector.ConjugatedTransform(at - item.Body.Position, item.Body.Orientation);
            }

            if (joins)
            {
                Follow(shot);
            }

            _shots.Add(shot);
            Busy = true;
            _damage = true;
            return true;
        }

        /// <summary>A new run of the tables' world: its counters start anew, and what the last one left on the page goes on showing.</summary>
        private void Begin()
        {
            Pass(_hits, _earlierHits, hit => hit.At);
            Pass(_thuds, _earlierThuds, thud => thud.At);
            Pass(_touches, _earlierTouches, touch => touch.At);
            _shots.Clear();
            _accumulator = 0f;
            _shotSteps = 0;
            foreach (PhysicsItem item in _items)
            {
                item.LastDamage = -1;
                item.LastThud = -1;
                item.LastTouch = -1;
                item.Unsettle();
            }
        }

        private void Pass<T>(List<T> from, List<T> to, Func<T, float> at)
        {
            to.RemoveAll(one => Time - at(one) > GroundKept);
            foreach (T one in from)
            {
                if (Time - at(one) <= GroundKept)
                {
                    to.Add(one);
                }
            }

            from.Clear();
        }

        /// <summary>Where a shot goes: at a point on a thing, or (null) through the point of the line over the nearest table's middle, where it may still brush something.</summary>
        private void Send(PhysicsShot shot, PhysicsItem? item, JVector at)
        {
            if (item == null)
            {
                (float bx, float by, float bz) = PhysicsView.Unproject(shot.U, shot.V, (Nearest(shot.U).Z - (shot.V * Sin)) / Cos);
                at = new JVector(bx, by, bz);
            }

            shot.Aimed = item;
            shot.Point = at;
            (shot.Middle, shot.Way) = Approach(at, item);
        }

        /// <summary>An acorn on its way to something that moves is led to where that will be: it bends a little, a few hundredths of a second at a time.</summary>
        private void Follow(PhysicsShot shot)
        {
            if (shot.Aimed is not { Hp: > 0 } item || !_items.Contains(item))
            {
                return;
            }

            float left = Math.Max(0f, (StepsOf(FlightSeconds) - (_shotSteps - shot.FiredStep)) * Step);
            shot.Middle = shot.MiddleFrom + (On(item, shot.Local) - shot.AimedFrom) + Goes(item, shot.Local, left);
        }

        /// <summary>
        /// The acorn is there. When things moved while it flew, where it strikes is found anew: the thing aimed at as it is now, or, when
        /// that broke or fell meanwhile, whatever is on its line.
        /// </summary>
        private void Arrive(PhysicsShot shot)
        {
            if (shot.WorldStep != _worldSteps)
            {
                if (shot.Aimed is { Hp: > 0 } item && _items.Contains(item))
                {
                    (JVector at, float u, float v) = Seen(item, shot.Local);
                    (shot.U, shot.V) = (u, v);
                    Send(shot, item, at);
                }
                else
                {
                    var found = Cast(shot.U, shot.V);
                    Send(shot, found?.Item, found?.At ?? default);
                }
            }

            ReleaseAcorn(shot);

            // The page's clock for the flash: the strike happens now, whatever rounding the clock carries.
            shot.StrikeAt = Time;
            shot.Struck = true;
            _struckLast = _shotSteps;
            if (_combo.Count == 0 || Time - _combo[_combo.Count - 1] > ComboKeep)
            {
                _combo.Clear();
                ComboU = shot.U;
            }
        }

        /// <summary>The table is empty: what is still in the air finds nothing, so it costs nothing.</summary>
        private void Forgive()
        {
            foreach (PhysicsShot shot in _shots)
            {
                Acorns += shot.Struck ? 0 : 1;
            }
        }

        /// <summary>A place on a thing as the viewer sees it: the surface before it on the viewer's line, or (turned away by now) before its middle.</summary>
        private (JVector At, float U, float V) Seen(PhysicsItem item, in JVector local)
        {
            JVector at = On(item, local);
            for (int from = 0; ; from++)
            {
                (float u, float v, _) = PhysicsView.Project(at.X, at.Y, at.Z);
                if (Cast(u, v, item) is { } hit)
                {
                    return (hit.At, u, v);
                }

                if (from == 1)
                {
                    return (at, u, v);
                }

                at = item.Body.Position;
            }
        }

        private static JVector On(PhysicsItem item, in JVector local) => item.Body.Position + JVector.Transform(local, item.Body.Orientation);

        /// <summary>How far a place on a thing goes in <paramref name="seconds"/> as it goes now; what falls falls faster.</summary>
        private static JVector Goes(PhysicsItem item, in JVector local, float seconds)
        {
            JVector v = item.Body.Velocity + JVector.Cross(item.Body.AngularVelocity, JVector.Transform(local, item.Body.Orientation));
            JVector far = v * seconds;
            far.Y -= item.Body.Velocity.Y < -1f ? 0.5f * Gravity * seconds * seconds : 0f;
            return far;
        }

        /// <summary>Whether the thing stands where it stood at the tap, to the bit: the shot is then the one at the point itself.</summary>
        private static bool Still(in PhysicsAim aim, PhysicsItem item) => item.Body.Position == aim.At && item.Body.Orientation.Equals(aim.Turn);

        private PhysicsItem? Find(int id)
        {
            if (id >= 0)
            {
                foreach (PhysicsItem item in _items)
                {
                    if (item.Id == id && item.Hp > 0)
                    {
                        return item;
                    }
                }
            }

            return null;
        }
    }
}
#endif
