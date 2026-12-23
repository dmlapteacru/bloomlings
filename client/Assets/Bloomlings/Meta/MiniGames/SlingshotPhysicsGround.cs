// The physics slingshot's ground: like the game, it needs Jitter2 (BLOOMLINGS_PHYSICS3D); Unity compiles it to nothing.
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
    public sealed partial class SlingshotPhysicsGame
    {
        // ---- The ground (the owner's recordings of 2026-12-22: what falls lands in view, breaks there or rolls and lies a moment) ----
        //
        // What leaves the table goes on in a world of its own: the ground, the tables' tops and legs as they stand, and what has fallen
        // before. It no longer counts and the shot no longer waits for it, so the next one may be taken while things still roll there;
        // and since nothing on the table ever meets it, the table comes out the same whether the player waited for it or not.

        /// <summary>
        /// How long a thing lies on the ground before it goes (seconds from its first touch), how long it takes to fade, and how long
        /// after it left the table it goes at the latest.
        /// </summary>
        public const float GroundSeconds = 1f, GroundFade = 0.3f, GroundLast = 3.5f;

        /// <summary>The most things lying on the ground at once: the longest there goes first, so a whole table down costs no more than a part of one.</summary>
        public const int GroundMost = 24;

        /// <summary>The ground's grip and bounce: trodden grass, softer than the table's top.</summary>
        public const float GroundFriction = 0.7f, GroundBounce = 0.3f;

        /// <summary>
        /// The knock (cells a second) that breaks on the ground what can break, whatever it has left: a fall from the table lands at
        /// about six. And how far from the tables (cells, to the sides and into the scene; toward the viewer) a thing may roll.
        /// </summary>
        public const float GroundBreaks = 2.4f, GroundReach = 13f, GroundFront = 5f;

        /// <summary>
        /// Over how many cells before that a thing fades into the distance (toward the viewer over the last one): a light thing struck alone
        /// on top flies far over the meadow, and must not be gone in the air at a stroke.
        /// </summary>
        public const float GroundHaze = 4f;

        /// <summary>
        /// How fast a thing goes on into the scene behind the tables (cells a second), and how quickly (a second) what is faster comes down to
        /// that. The page has no perspective, so how fast a thing goes away hardly shows; but the farther off it lands the higher it lies on
        /// the page: level with the table, as if it floated there, and what the acorn sent off at fifteen was at the meadow's end before it had come
        /// down, and faded in mid air. So it lands behind the table, under it on the page.
        /// </summary>
        public const float AwaySpeed = 2.5f, AwayEase = 8f;

        private readonly List<PhysicsItem> _fallen = new List<PhysicsItem>();
        private readonly List<PhysicsAcorn> _spent = new List<PhysicsAcorn>();
        private readonly List<PhysicsHit> _groundHits = new List<PhysicsHit>();
        private readonly List<PhysicsThud> _groundThuds = new List<PhysicsThud>();
        private readonly PhysicsRolling _groundRolling;
        private readonly GroundImpacts _groundImpacts;
        private World _ground;
        private int _groundSteps;

        /// <summary>
        /// The things off the table, falling, rolling and lying on the ground, each fading at its end (<see cref="PhysicsItem.Shown"/>).
        /// They no longer count.
        /// </summary>
        public IReadOnlyList<PhysicsItem> Fallen => _fallen;

        /// <summary>The acorns done with the table: rolling on the ground, or fading where they lay.</summary>
        public IReadOnlyList<PhysicsAcorn> SpentAcorns => _spent;

        /// <summary>What broke on the ground in the last <see cref="GroundKept"/> seconds, in time order (this shot's or the one's before): the page's debris, its sounds and shake.</summary>
        public IReadOnlyList<PhysicsHit> GroundHits => _groundHits;

        /// <summary>The hard landings on the ground in the last <see cref="GroundKept"/> seconds.</summary>
        public IReadOnlyList<PhysicsThud> GroundThuds => _groundThuds;

        /// <summary>How long the ground's hits and thuds are kept (seconds): longer than any debris shows.</summary>
        public const float GroundKept = 2f;

        /// <summary>Whether anything is on the ground or on its way there: the world under the table goes on between shots.</summary>
        public bool GroundBusy => _fallen.Count > 0 || _spent.Count > 0;

        /// <summary>
        /// Whether something off the table is still in the air, or on its way down behind it: it has not touched the ground yet, or stands on an end or
        /// hops there still, seen over the table's top, as a churn does that does not break. What hangs on a table's foot or flies far over the
        /// meadow is not waited for longer than <see cref="FallsFor"/> seconds, <see cref="TopplesFor"/> once it has touched the ground.
        /// </summary>
        public bool Falling
        {
            get
            {
                foreach (PhysicsItem item in _fallen)
                {
                    bool down = item.Lain >= 0 && (item.Lain * Step >= TopplesFor || item.Y - PhysicsView.FloorY <= 0.6f * Math.Max(item.Height, Math.Max(item.Width, item.Depth)));
                    if (item.Hp > 0 && !down && item.Away * Step < FallsFor)
                    {
                        return true;
                    }
                }

                foreach (PhysicsAcorn acorn in _spent)
                {
                    if (acorn.Body != null && acorn.Lain < 0 && acorn.Away * Step < AcornFallsFor)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>The longest a thing off the table is waited for (seconds), and the longest once it has touched the ground.</summary>
        public const float FallsFor = 1.6f, TopplesFor = 0.8f;

        /// <summary>The longest an acorn is waited for once it is past the table (seconds): down behind it, not off over the meadow.</summary>
        public const float AcornFallsFor = 0.7f;

        /// <summary>A thing is off the table: it goes on, as it goes, in the ground's world.</summary>
        private void Drop(PhysicsItem item)
        {
            RigidBody was = item.Body;
            RigidBody body = PhysicsBodies.Create(_ground, item.Spec, item.Placed, item.Parts, out _);
            Moving(body, was);
            body.Tag = item;
            Loosen(was);
            _world.Remove(was);
            item.Body = body;
            item.LastThud = -1;
            _items.Remove(item);
            _fallen.Add(item);
            Note(HitOf(item, body.Velocity.Length(), PhysicsBreakCause.Fall));
        }

        private void DropAcorn(PhysicsAcorn acorn)
        {
            RigidBody was = acorn.Body!, body = AcornBody(_ground);
            Moving(body, was);
            body.Tag = acorn;
            Loosen(was);
            _world.Remove(was);
            acorn.Body = body;
            Spend(acorn);
        }

        /// <summary>A body takes up another's place and way.</summary>
        private static void Moving(RigidBody body, RigidBody was)
        {
            body.Orientation = was.Orientation;
            body.Position = was.Position;
            body.Velocity = was.Velocity;
            body.AngularVelocity = was.AngularVelocity;
            body.DeactivationVelocity = (SleepSpeed, SleepSpeed);
        }

        /// <summary>Too many on the ground: those that have lain there longest start to go. What is still in the air falls and lands first: nothing goes on its way down.</summary>
        private void Crowd()
        {
            int over = -GroundMost;
            foreach (PhysicsItem item in _fallen)
            {
                over += item.Lain >= 0 ? 1 : 0;
            }

            for (int i = 0; i < _fallen.Count && over > 0; i++)
            {
                if (_fallen[i].Lain >= 0)
                {
                    _fallen[i].Lain = Math.Max(_fallen[i].Lain, StepsOf(GroundSeconds));
                    over--;
                }
            }
        }

        /// <summary>One fixed step of what is off the table.</summary>
        private void StepGround()
        {
            while (_groundHits.Count > 0 && Time - _groundHits[0].At > GroundKept)
            {
                _groundHits.RemoveAt(0);
            }

            while (_groundThuds.Count > 0 && Time - _groundThuds[0].At > GroundKept)
            {
                _groundThuds.RemoveAt(0);
            }

            if (!GroundBusy)
            {
                return;
            }

            _groundSteps++;
            foreach (PhysicsItem item in _fallen)
            {
                Ease(item.Body);
            }

            foreach (PhysicsAcorn acorn in _spent)
            {
                Ease(acorn.Body);
            }

            StepWorld(_ground, SlicesOf(_fallen, null));
            Crowd();
            for (int i = _fallen.Count - 1; i >= 0; i--)
            {
                PhysicsItem item = _fallen[i];
                if (item.Hp <= 0 || Gone(++item.Away, item.Lain = item.Lain >= 0 ? item.Lain + 1 : -1, item.Body.Position, out float shown))
                {
                    // What leaned on it goes on.
                    Loosen(item.Body);
                    _ground.Remove(item.Body);
                    _fallen.RemoveAt(i);
                    continue;
                }

                item.Shown = shown;
            }

            for (int i = _spent.Count - 1; i >= 0; i--)
            {
                PhysicsAcorn acorn = _spent[i];
                if (Gone(++acorn.Away, acorn.Lain = acorn.Lain >= 0 ? acorn.Lain + 1 : -1, new JVector(acorn.X, acorn.Y, acorn.Z), out float shown))
                {
                    if (acorn.Body != null)
                    {
                        _ground.Remove(acorn.Body);
                    }

                    _spent.RemoveAt(i);
                    continue;
                }

                acorn.Shown = shown;
            }
        }

        /// <summary>One step's share of <see cref="AwayEase"/>, for what is past the tables' back.</summary>
        private void Ease(RigidBody? body)
        {
            if (body != null && body.Velocity.Z > AwaySpeed && body.Position.Z > _back)
            {
                JVector v = body.Velocity;
                body.Velocity = new JVector(v.X, v.Y, v.Z - ((v.Z - AwaySpeed) * PerStep(AwayEase, Step)));
            }
        }

        /// <summary>Whether something off the table has had its time (steps since it left, and since it landed), or is out of the scene; else how much of it shows.</summary>
        private bool Gone(int away, int lain, in JVector at, out float shown)
        {
            float left = Math.Min(GroundSeconds - (lain * Step), GroundLast - (away * Step));
            float room = GroundReach - Math.Max(at.Z - _back, Math.Max(at.X - _right, _left - at.X)), front = at.Z - (_front - GroundFront);
            shown = Math.Max(0f, Math.Min(1f, Math.Min(1f + (left / GroundFade), Math.Min(room / GroundHaze, front))));
            return shown <= 0f || at.Y < PhysicsView.FloorY - 2f;
        }

        /// <summary>A contact under the table: what can break breaks where it lands, what cannot thuds, and from its first touch on it lies there.</summary>
        private bool GroundContact(RigidBodyShape shapeA, RigidBodyShape shapeB, in JVector point, in JVector normal)
        {
            RigidBody a = shapeA.RigidBody, b = shapeB.RigidBody;
            PhysicsItem? ia = a.Tag as PhysicsItem, ib = b.Tag as PhysicsItem;
            if ((ia != null && ia.Hp <= 0) || (ib != null && ib.Hp <= 0))
            {
                return false;
            }

            float approach = -JVector.Dot(VelocityAt(b, point) - VelocityAt(a, point), normal);
            bool floor = a.Tag == FloorTag || b.Tag == FloorTag;
            if (floor)
            {
                if ((ia ?? ib) is { } landed)
                {
                    landed.Lain = Math.Max(0, landed.Lain);
                }
                else if ((a.Tag as PhysicsAcorn ?? b.Tag as PhysicsAcorn) is { } acorn)
                {
                    acorn.Lain = Math.Max(0, acorn.Lain);
                }
            }

            if (approach <= 0f)
            {
                return true;
            }

            float ma = a.MotionType == MotionType.Dynamic ? a.Mass : float.PositiveInfinity, mb = b.MotionType == MotionType.Dynamic ? b.Mass : float.PositiveInfinity;
            bool broke = (ia != null && Lands(ia, approach * Share(mb, ma), point, floor)) | (ib != null && Lands(ib, approach * Share(ma, mb), point, floor));

            // On the ground the pieces stop with what broke; between two things the other goes on through.
            return !broke;
        }

        private bool Lands(PhysicsItem item, float speed, in JVector point, bool floor)
        {
            if (item.Spec.Breakable && speed >= (floor ? GroundBreaks : item.Spec.Threshold))
            {
                item.Hp = 0;
                _groundHits.Add(HitOf(item, speed, PhysicsBreakCause.Ground));
                return true;
            }

            if (speed >= ThudSpeed && (item.LastThud < 0 || _groundSteps - item.LastThud >= StepsOf(HitCooldown)))
            {
                item.LastThud = _groundSteps;
                _groundThuds.Add(new PhysicsThud(point.X, point.Y, point.Z, speed, item.Body.Mass, Time));
            }

            return false;
        }

        /// <summary>The ground's filter, as <see cref="Impacts"/> is the table's.</summary>
        private sealed class GroundImpacts : INarrowPhaseFilter
        {
            private readonly SlingshotPhysicsGame _game;

            public GroundImpacts(SlingshotPhysicsGame game)
            {
                _game = game;
            }

            public bool Filter(RigidBodyShape shapeA, RigidBodyShape shapeB, ref JVector pointA, ref JVector pointB, ref JVector normal, ref float penetration) =>
                _game.GroundContact(shapeA, shapeB, (pointA + pointB) * 0.5f, normal);
        }
    }
}
#endif
