using System;
using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>
    /// The starting values of Butterfly Catch's flight (the owner's A+ brief of 2026-12-19: "the parameters below are starting
    /// values, put them in settings"): the flaps' rhythm, the glides and the hovers, the heading, the inner wing's narrowing on a
    /// turn, the altitude, the speeds and the routes, the pairs, the bees and the catch's animation. Speeds and distances are in
    /// field units (<see cref="ButterflyField"/>, 898 × 1751), angles in radians, times in game seconds. A motion reads them on
    /// every step, so a tuner may change them while the meadow flies.
    /// </summary>
    public sealed class ButterflyFlightSettings
    {
        /// <summary>
        /// A new instance holding every starting value (changing it changes no other motion's): the brief's, livelier since the
        /// owner's word of 2026-12-20 ("a bit of dynamics; improve the flight's pattern a little, and the bees'"): faster legs and
        /// flaps, more fast arcs, shorter and rarer hovers and glides, quicker turns, and bees faster with fewer hovers.
        /// </summary>
        public static ButterflyFlightSettings Default => new ButterflyFlightSettings();

        /// <summary>The calm flight's flaps a second: each leg draws its own rate between these (the brief: 1.5–2 Hz).</summary>
        public float CalmHzMin { get; set; } = 1.8f;

        /// <summary>The calm flight's fastest rate (see <see cref="CalmHzMin"/>).</summary>
        public float CalmHzMax { get; set; } = 2.4f;

        /// <summary>A long pass's rate, between the calm and the fast rhythm.</summary>
        public float PassHz { get; set; } = 2.7f;

        /// <summary>The fast rhythm: fast legs, fleeing, struggling in the net (the brief: "speeding up to 3 Hz").</summary>
        public float FastHz { get; set; } = 3.4f;

        /// <summary>How quickly the rhythm moves to a new rate, per second (the phase runs on, so a new rate never jumps the wings).</summary>
        public float HzEaseRate { get; set; } = 4f;

        /// <summary>The wings' width through a flap is <c>WidthMid + WidthAmp · cos(phase)</c> (the brief: 0.76 + 0.24 cos), 0.52 to 1.</summary>
        public float WidthMid { get; set; } = 0.76f;

        /// <summary>The flap's swing round <see cref="WidthMid"/>.</summary>
        public float WidthAmp { get; set; } = 0.24f;

        /// <summary>A glide's shortest length (the brief: "sometimes glide 0.3–0.7 s with the wings open").</summary>
        public float GlideMinSeconds { get; set; } = 0.3f;

        /// <summary>A glide's longest length.</summary>
        public float GlideMaxSeconds { get; set; } = 0.7f;

        /// <summary>How long the wings take to open into a glide or a hover's pause and to flap again after it (the brief: 0.1–0.15 s).</summary>
        public float GlideEaseSeconds { get; set; } = 0.12f;

        /// <summary>The fewest flaps between two chances of a glide (the brief: "after several flaps").</summary>
        public int GlideAfterFlapsMin { get; set; } = 3;

        /// <summary>The most flaps between two chances of a glide.</summary>
        public int GlideAfterFlapsMax { get; set; } = 6;

        /// <summary>How often such a chance becomes a glide ("sometimes").</summary>
        public float GlideChance { get; set; } = 0.35f;

        /// <summary>The slowest a butterfly glides at (slower, on a hover's approach or a tight turn, it keeps flapping).</summary>
        public float GlideMinSpeed { get; set; } = 60f;

        /// <summary>A hover's shortest length (the brief: "while hovering 0.5–1.5 s").</summary>
        public float HoverMinSeconds { get; set; } = 0.45f;

        /// <summary>A hover's longest length.</summary>
        public float HoverMaxSeconds { get; set; } = 0.9f;

        /// <summary>The rate of a hover's short bursts of flaps.</summary>
        public float HoverBurstHz { get; set; } = 2.5f;

        /// <summary>The fewest flaps of a hover's burst.</summary>
        public int HoverBurstFlapsMin { get; set; } = 1;

        /// <summary>The most flaps of a hover's burst.</summary>
        public int HoverBurstFlapsMax { get; set; } = 3;

        /// <summary>A hover's shortest pause between bursts, the wings held open.</summary>
        public float HoverPauseMinSeconds { get; set; } = 0.15f;

        /// <summary>A hover's longest pause between bursts.</summary>
        public float HoverPauseMaxSeconds { get; set; } = 0.35f;

        /// <summary>The shortest drift of a hover: it keeps a little way on, so its heading stays put.</summary>
        public float HoverDriftMin { get; set; } = 10f;

        /// <summary>The longest drift of a hover.</summary>
        public float HoverDriftMax { get; set; } = 20f;

        /// <summary>How far inside the flight rectangle's edge a hover by the edge stops.</summary>
        public float HoverInset { get; set; } = 34f;

        /// <summary>How far from a corner a hover by an edge stops (so it leaves with room ahead).</summary>
        public float HoverCornerKeep { get; set; } = 150f;

        /// <summary>The speed an approach to a hover slows down to before the hover starts.</summary>
        public float HoverApproachSpeed { get; set; } = 40f;

        /// <summary>How much a hover's drift turns toward the meadow's middle (radians).</summary>
        public float HoverTurn { get; set; } = 0.35f;

        /// <summary>The heading's smoothing rate (the brief's <c>angle += delta · (1 − exp(−14 · dt))</c>).</summary>
        public float HeadingRate { get; set; } = 14f;

        /// <summary>Below this speed the heading holds (the brief: "at almost zero speed keep the previous heading").</summary>
        public float HeadingMinSpeed { get; set; } = 6f;

        /// <summary>The inner wing's share on a soft turn (the brief: "multiplied smoothly by 0.85 on a soft turn").</summary>
        public float SoftTurnInner { get; set; } = 0.85f;

        /// <summary>The inner wing's share on a sharp turn ("down to 0.65 on a sharp one").</summary>
        public float SharpTurnInner { get; set; } = 0.65f;

        /// <summary>The turning rate (radians a second) below which the flight counts as straight: both wings are alike.</summary>
        public float StraightTurnRate { get; set; } = 0.25f;

        /// <summary>The turning rate of a soft turn: from a straight to this the inner wing goes from 1 to <see cref="SoftTurnInner"/>.</summary>
        public float SoftTurnRate { get; set; } = 0.8f;

        /// <summary>The turning rate of a sharp turn: from soft to this the inner wing goes on to <see cref="SharpTurnInner"/>.</summary>
        public float SharpTurnRate { get; set; } = 2.6f;

        /// <summary>How quickly the wings' turn shares follow the turn, per second (they never jump, and come back to 1 on a straight).</summary>
        public float TurnEaseRate { get; set; } = 9f;

        /// <summary>The altitude's smallest visual scale (the brief: 0.92–1.05 of the base size).</summary>
        public float AltitudeMin { get; set; } = 0.92f;

        /// <summary>The altitude's largest visual scale.</summary>
        public float AltitudeMax { get; set; } = 1.05f;

        /// <summary>The altitude's shortest period (the brief: 4–7 s; each cycle draws its own).</summary>
        public float AltitudePeriodMin { get; set; } = 4f;

        /// <summary>The altitude's longest period.</summary>
        public float AltitudePeriodMax { get; set; } = 7f;

        /// <summary>The calm flight's slowest speed: each leg draws its own (about 4.7–6 s across the field's width).</summary>
        public float CalmSpeedMin { get; set; } = 180f;

        /// <summary>The calm flight's fastest speed.</summary>
        public float CalmSpeedMax { get; set; } = 235f;

        /// <summary>A long pass's speed (about 4.3 s across the field's width).</summary>
        public float PassSpeed { get; set; } = 265f;

        /// <summary>The fast speed: fleeing, and the odd fast arc.</summary>
        public float FastSpeed { get; set; } = 380f;

        /// <summary>How often a short arc is a fast one (fast speed and rhythm).</summary>
        public float FastArcChance { get; set; } = 0.28f;

        /// <summary>The speed of a pair's dance round each other.</summary>
        public float PairSpeed { get; set; } = 135f;

        /// <summary>The speed of the flight in from the side.</summary>
        public float EnterSpeed { get; set; } = 250f;

        /// <summary>The slowest a curve slows a flight to (a hover's drift is slower).</summary>
        public float MinSpeed { get; set; } = 35f;

        /// <summary>How quickly a flight speeds up, in field units a second each second.</summary>
        public float Acceleration { get; set; } = 560f;

        /// <summary>How quickly a flight slows down ahead of a turn or a hover.</summary>
        public float Deceleration { get; set; } = 640f;

        /// <summary>
        /// The fastest a flight turns (radians a second): a curve of radius r is flown at no more than r times this, so a flight
        /// slows down before a sharp turn and takes it along an arc (the brief's point 2).
        /// </summary>
        public float TurnRateMax { get; set; } = 3.5f;

        /// <summary>The tightest radius a turning arc may shrink to, twice this, when it has no room for its drawn one.</summary>
        public float MinTurnRadius { get; set; } = 18f;

        /// <summary>A target further off the heading than this (radians) is reached through a turning arc first, never a hook.</summary>
        public float TurnArcAngle { get; set; } = 1.75f;

        /// <summary>A turning arc's smallest radius (smaller only while it has no room).</summary>
        public float TurnArcRadiusMin { get; set; } = 55f;

        /// <summary>A turning arc's largest radius.</summary>
        public float TurnArcRadiusMax { get; set; } = 110f;

        /// <summary>The bees' speed against the butterflies' ("a bit faster").</summary>
        public float BeeSpeedScale { get; set; } = 1.3f;

        /// <summary>A short arc's shortest reach.</summary>
        public float ArcMin { get; set; } = 150f;

        /// <summary>A short arc's longest reach.</summary>
        public float ArcMax { get; set; } = 320f;

        /// <summary>How far off the heading a short arc's target may lie (radians).</summary>
        public float ArcTurnMax { get; set; } = 1.9f;

        /// <summary>How often a short arc bends the other way than the last leg did (a meander; the rest bend on, which makes the odd loop).</summary>
        public float MeanderChance { get; set; } = 0.65f;

        /// <summary>How often a short arc turns back (its target behind, 115–155° off the heading).</summary>
        public float TurnBackChance { get; set; } = 0.12f;

        /// <summary>How far in from the far side a long pass ends, at most (beyond <see cref="TargetInset"/>).</summary>
        public float PassReach { get; set; } = 120f;

        /// <summary>How far up or down a long pass may drift.</summary>
        public float PassDrift { get; set; } = 260f;

        /// <summary>How far inside the flight rectangle every target lies, so its curve has room for its arms.</summary>
        public float TargetInset { get; set; } = 40f;

        /// <summary>A leg's control arms against its chord (the cubic's first and last control points).</summary>
        public float ArmShare { get; set; } = 0.38f;

        /// <summary>A leg's shortest control arm (a short leg's are shorter, at most 0.45 of its chord).</summary>
        public float MinArm { get; set; } = 40f;

        /// <summary>A leg's longest control arm.</summary>
        public float MaxArm { get; set; } = 220f;

        /// <summary>A turning-back leg's shortest first arm, so its turn is an arc, never a hook.</summary>
        public float UTurnArm { get; set; } = 90f;

        /// <summary>The room a leg's end keeps ahead along its arrival, so the next leg starts on the same tangent.</summary>
        public float MinAhead { get; set; } = 100f;

        /// <summary>A butterfly's share of short arcs among its moves.</summary>
        public float ArcWeight { get; set; } = 0.56f;

        /// <summary>A butterfly's share of long passes across the meadow.</summary>
        public float PassWeight { get; set; } = 0.22f;

        /// <summary>A butterfly's share of hovers by an edge.</summary>
        public float HoverWeight { get; set; } = 0.12f;

        /// <summary>A butterfly's share of pair approaches (a short arc when no partner is free).</summary>
        public float PairWeight { get; set; } = 0.1f;

        /// <summary>A bee's share of short arcs.</summary>
        public float BeeArcWeight { get; set; } = 0.5f;

        /// <summary>A bee's share of long passes.</summary>
        public float BeePassWeight { get; set; } = 0.25f;

        /// <summary>A bee's share of hovers, by an edge or anywhere ("more hovering").</summary>
        public float BeeHoverWeight { get; set; } = 0.25f;

        /// <summary>How far apart two butterflies may be to start a pair.</summary>
        public float PairReach { get; set; } = 520f;

        /// <summary>The radius two paired butterflies dance round their meeting point at, each on the other side.</summary>
        public float PairOrbit { get; set; } = 80f;

        /// <summary>How far off the opposite side a dancer's next point may lie (radians).</summary>
        public float PairOrbitJitter { get; set; } = 0.7f;

        /// <summary>The shortest dance after the meeting.</summary>
        public float PairMinSeconds { get; set; } = 1.8f;

        /// <summary>The longest dance after the meeting.</summary>
        public float PairMaxSeconds { get; set; } = 3f;

        /// <summary>How long a butterfly waits after a pair before it pairs again (also the first pair's latest start).</summary>
        public float PairCooldownSeconds { get; set; } = 12f;

        /// <summary>The shortest leg two butterflies part on, away from each other.</summary>
        public float PartMin { get; set; } = 200f;

        /// <summary>The longest leg two butterflies part on.</summary>
        public float PartMax { get; set; } = 340f;

        /// <summary>How long a startled butterfly keeps the fast rhythm (the rules: "it flees for a second or so, then calms down").</summary>
        public float StartleSeconds { get; set; } = 1.1f;

        /// <summary>A flight's shortest flee.</summary>
        public float FleeMin { get; set; } = 240f;

        /// <summary>A flight's longest flee.</summary>
        public float FleeMax { get; set; } = 360f;

        /// <summary>How far outside the field's side an entering insect starts.</summary>
        public float EnterOffset { get; set; } = 110f;

        /// <summary>How far up or down of its start point an entering insect comes in.</summary>
        public float EnterSpread { get; set; } = 150f;

        /// <summary>The bees' wing rate (the owner's README: "±17° at 9 Hz").</summary>
        public float BeeWingHz { get; set; } = 9f;

        /// <summary>The bees' wing swing, in degrees each way.</summary>
        public float BeeWingSwingDegrees { get; set; } = 17f;

        /// <summary>How fast across a bee must fly before it turns round (so it never flickers flying straight up or down).</summary>
        public float BeeFacingHysteresis { get; set; } = 36f;

        /// <summary>
        /// A dart (the owner's word of 2026-12-20: "with the levels, sudden moves: a butterfly stands, then suddenly flies fast
        /// to the side; the bee too; a bit of chaos"): its speed, how fast it gets there, and how often one comes with the
        /// meadow's chaos (<see cref="ButterflyMotion.Chaos"/>, 0 none): instead of a leg, and after a hover (a standing still).
        /// </summary>
        public float DartSpeed { get; set; } = 640f;

        public float DartAcceleration { get; set; } = 4200f;

        public float DartChance { get; set; } = 0.3f;

        public float DartAfterHover { get; set; } = 0.85f;

        /// <summary>
        /// A net thrown near a bee (the owner's word of 2026-12-20: "so the bee flies into the net; a player never taps a bee"): a
        /// bee within this reach of where the net lands darts at it, with this chance at full chaos, at this speed.
        /// </summary>
        public float LureReach { get; set; } = 320f;

        public float LureChance { get; set; } = 0.8f;

        public float LureSpeed { get; set; } = 900f;

        /// <summary>A butterfly within this reach of where a net lands may dodge away (this chance at full chaos).</summary>
        public float DodgeReach { get; set; } = 210f;

        public float DodgeChance { get; set; } = 0.35f;

        /// <summary>How long a netted bee stays angry.</summary>
        public float BeeAngrySeconds { get; set; } = 1.4f;
    }

    /// <summary>Where an insect of <see cref="ButterflyMotion"/> stands.</summary>
    public enum ButterflyState
    {
        /// <summary>Flying in from outside the field's side to its start point (no net catches it outside the field).</summary>
        Entering,

        /// <summary>Flying its routes over the meadow.</summary>
        Flying,

        /// <summary>In the catch's animation: under the closing net, then flying out of it to its target (<see cref="ButterflyNetThrow"/>).</summary>
        Caught,

        /// <summary>Under a net with a bee in it, held there until the net bursts open (<see cref="ButterflyNetThrow.BurstAt"/>), then flying again.</summary>
        Held,

        /// <summary>Gone: never drawn, never caught again.</summary>
        Gone,
    }

    /// <summary>What an insect's current leg is (the brief's routes, point 1).</summary>
    public enum ButterflyLeg
    {
        /// <summary>The flight in from the side.</summary>
        Enter,

        /// <summary>A short arc.</summary>
        Arc,

        /// <summary>A long pass across the meadow.</summary>
        Pass,

        /// <summary>The way to a hover, slowing down at its end.</summary>
        Approach,

        /// <summary>A hover: bursts of flaps and pauses, drifting a little.</summary>
        Hover,

        /// <summary>A pair's approach and dance round their meeting point.</summary>
        Pair,

        /// <summary>Fleeing, fast (startled out of a net).</summary>
        Flee,
    }

    /// <summary>
    /// How an insect of <see cref="ButterflyMotion"/> is to be drawn now, seen from above (the A+ brief: "after each update the
    /// position, the angle, the overall visual scale and the two wings' widths"). Its place, heading, scale and wings are drawn
    /// between the flight's last two fixed steps; its states, leg, speed and turn are the last step's. A plain struct: reading
    /// it allocates nothing.
    /// </summary>
    public struct ButterflyPose
    {
        /// <summary>The logical centre (the body's middle) in field units: the only thing a net tests.</summary>
        public float X;

        /// <summary>The logical centre's y, down.</summary>
        public float Y;

        /// <summary>The heading in radians, clockwise from straight up (antennae forward), y down: <c>atan2(vx, −vy)</c>, in (−π, π].</summary>
        public float Angle;

        /// <summary>The altitude's visual scale, 0.92 to 1.05 (times <see cref="ButterflyField.ButterflyScale"/> or <see cref="ButterflyField.BeeScale"/>); never moves X, Y.</summary>
        public float Scale;

        /// <summary>The left wing's horizontal scale round its hinge (butterflies; the body is never squeezed; 1 for a bee).</summary>
        public float LeftWidth;

        /// <summary>The right wing's horizontal scale round its hinge.</summary>
        public float RightWidth;

        /// <summary>Whether it is gliding, the wings held open.</summary>
        public bool Gliding;

        /// <summary>Whether it is hovering: bursts of flaps and pauses.</summary>
        public bool Hovering;

        /// <summary>A bee: whether the whole bee is drawn mirrored, flying left (with a hysteresis, so it never flickers).</summary>
        public bool FacingLeft;

        /// <summary>A bee: its wings' swing in radians (±17° at 9 Hz) round their own angles.</summary>
        public float WingAngle;

        /// <summary>A bee: netted, angry for <see cref="ButterflyFlightSettings.BeeAngrySeconds"/>.</summary>
        public bool Angry;

        /// <summary>1 flying or under a net; fading out at the end of the catch's flight to its target; 0 once gone.</summary>
        public float Alpha;

        /// <summary>1 flying; bunched up under the closing net, then popping out and shrinking along the catch's flight to its target.</summary>
        public float CatchScale;

        /// <summary>
        /// Whether it is under a thrown net: caught, until it leaves the closed net (<see cref="ButterflyNetThrow.LeaveAt"/>), or
        /// held under a net with a bee until the net bursts. The page draws it under the net's mesh then.
        /// </summary>
        public bool InNet;

        public ButterflyState State;

        /// <summary>The speed along its path, field units a second.</summary>
        public float Speed;

        /// <summary>How fast its heading turns, radians a second (positive clockwise: the right wing is the inner one).</summary>
        public float TurnRate;

        /// <summary>Its current leg.</summary>
        public ButterflyLeg Leg;

        /// <summary>How many legs it has started (a new number is a new leg).</summary>
        public int Legs;

        /// <summary>A butterfly in a pair: its partner's id, from their approach until they part; −1 otherwise (always for a bee).</summary>
        public int Partner;
    }

    /// <summary>
    /// Butterfly Catch's flight (the owner's A+ brief of 2026-12-19): the six colours of butterflies and the bees seen from above,
    /// the calculation apart from the drawing. Each insect has its own timers and its own random numbers (small xorshifts seeded
    /// by <see cref="ButterflyInsect.Seed"/>), and flies legs that are cubic Bézier curves joined on a shared tangent (the next
    /// leg's first arm the mirror of the last one's wherever that makes a good leg, see <see cref="Shape"/>), each chosen
    /// when the last one ends: short arcs, long passes across the meadow, hovers by an edge and, for two butterflies at a time,
    /// an approach and a dance round each other before they part. A leg's every control point lies in the flight rectangle
    /// (<see cref="ButterflyField.FlightLeft"/> to <see cref="ButterflyField.FlightBottom"/>), so its curve does too (a cubic
    /// stays in the hull of its control points); it is flown by arc length at a speed that slows ahead of a tight curve or a
    /// hover. The heading follows the flight, smoothed; the wings flap from each insect's own phase, the inner one narrowed on a
    /// turn; glides and hovers hold the wings open; the altitude scales the whole insect, never its centre. A caught insect is
    /// taken over by the catch's animation, on the thrown net's timeline (<see cref="ButterflyNetThrow"/>; <see cref="Capture"/>),
    /// and one under a net with a bee is held until the net bursts (<see cref="Free"/>). Time is game time: <see cref="Update"/>
    /// with no time changes nothing. The flight is flown in fixed steps of exactly 1/120 s whatever the frames are: the time a frame leaves over is carried to the next one,
    /// and the pose is drawn between the last two steps by that time (one step, 8 ms, behind). So the steps, and with them every
    /// route choice and every place on them, depend only on the game time flown, never on the frame rate or its unevenness: 30,
    /// 60 or 144 frames a second, steady or not, fly the same meadow. The catch's animation chooses nothing and is a function of
    /// the game time since its throw; a held insect goes free on the first step from its net's burst. Nothing is allocated
    /// after the construction. Engine-free and deterministic.
    /// </summary>
    public sealed class ButterflyMotion
    {
        private const int Samples = 24;
        private const double StepsPerSecond = 120.0;
        private const double StepSeconds = 1.0 / StepsPerSecond;

        /// <summary>
        /// How much less than a whole step the carried time may be and still be flown as one (a frame's float seconds round, so
        /// frames meant to make whole steps may leave the carry a hair short of one; the hair is dropped, never carried on).
        /// </summary>
        private const double StepTolerance = 1e-7;

        private const double MaxUpdateSeconds = 10.0;
        private const int RadiusTries = 12;

        /// <summary>The longest a mirrored first arm may be against its leg's chord (longer, the leg would overshoot its target).</summary>
        private const double MirrorChordShare = 0.6;
        private const double TwoPi = Math.PI * 2.0;
        private const int Tries = 10;
        private const double CuspShare = 0.15;
        private const double BestShare = 0.5;
        private const double TurnRateSlack = 1.25;
        private const double StartInset = 20.0;
        private const double Margin = 0.5;

        /// <summary>How long a caught butterfly takes to turn from its kept heading to face along its arc out of the net.</summary>
        private const double CatchTurnSeconds = 0.12;

        private readonly ButterflyInsect[] _insects;
        private readonly Flier[] _fliers;
        private readonly ButterflyPose[] _poses;

        /// <summary>The fixed steps flown so far; <see cref="_time"/> is their time, the flight's own clock.</summary>
        private long _steps;

        private double _time;

        /// <summary>The game time fed in but not flown yet, less than a step: where the pose is drawn between the last two steps.</summary>
        private double _carry;

        /// <summary>
        /// A meadow's flight. With <paramref name="enter"/> every insect starts just outside the field's left or right side (by
        /// its seed) and flies in to its start point (<see cref="ButterflyState.Entering"/> until it arrives); otherwise it starts
        /// at its start point, flying. A start point is kept 20 units inside the flight rectangle.
        /// </summary>
        public ButterflyMotion(IReadOnlyList<ButterflyInsect> insects, ButterflyFlightSettings? settings = null, bool enter = false)
        {
            if (insects == null)
            {
                throw new ArgumentNullException(nameof(insects));
            }

            Settings = settings ?? new ButterflyFlightSettings();
            _insects = new ButterflyInsect[insects.Count];
            _fliers = new Flier[insects.Count];
            _poses = new ButterflyPose[insects.Count];
            for (int i = 0; i < insects.Count; i++)
            {
                ButterflyInsect insect = insects[i];
                if (insect.Id != i)
                {
                    throw new ArgumentException("Insect " + i + " has the id " + insect.Id + "; an insect's id is its index.", nameof(insects));
                }

                _insects[i] = insect;
                _fliers[i] = new Flier(insect);
            }

            foreach (Flier f in _fliers)
            {
                Start(f, enter);
            }

            for (int i = 0; i < _fliers.Length; i++)
            {
                Keep(_fliers[i]);
                Refresh(i);
            }
        }

        public IReadOnlyList<ButterflyInsect> Insects => _insects;

        public ButterflyFlightSettings Settings { get; }

        /// <summary>
        /// The meadow's chaos, 0 to 1 (the owner's word of 2026-12-20: "with the levels ... a bit of chaos";
        /// <see cref="ChaosFor"/>): how often insects dart (<see cref="ButterflyFlightSettings.DartChance"/>), how likely a bee near
        /// a thrown net darts into it and a butterfly near it dodges (<see cref="React"/>). 0, the brief's flight, draws nothing
        /// more.
        /// </summary>
        public float Chaos { get; set; }

        /// <summary>The chaos of meadow <paramref name="meadow"/> of <paramref name="meadows"/>: a third more each meadow, full on the last.</summary>
        public static float ChaosFor(int meadow, int meadows) => meadows <= 0 ? 0f : Math.Max(0f, Math.Min(1f, (meadow + 1) / (float)meadows));

        /// <summary>
        /// A net was thrown at (<paramref name="x"/>, <paramref name="y"/>) (field units, where it lands): with the meadow's chaos
        /// each flying bee within <see cref="ButterflyFlightSettings.LureReach"/> may dart straight at it, and each butterfly within
        /// <see cref="ButterflyFlightSettings.DodgeReach"/> may flee from it, darting. The net still decides where it lands what it
        /// holds. Returns how many bees darted at it. Nothing happens at no chaos.
        /// </summary>
        public int React(float x, float y)
        {
            if (Chaos <= 0f)
            {
                return 0;
            }

            ButterflyFlightSettings s = Settings;
            int lured = 0;
            foreach (Flier f in _fliers)
            {
                if (f.State != ButterflyState.Flying)
                {
                    continue;
                }

                double dx = f.X - x, dy = f.Y - y, d = Math.Sqrt((dx * dx) + (dy * dy));
                double roll = Unit(ref f.ChaosRng);
                if (f.Bee)
                {
                    if (d < s.LureReach && roll < s.LureChance * Chaos)
                    {
                        f.AwayX = x;
                        f.AwayY = y;
                        f.Gliding = false;
                        f.Pausing = false;
                        f.HoverNext = false;
                        f.ArmIn = 0;
                        double speed = s.LureSpeed * SpeedScale(f);
                        Plan(f, Move.Toward, ButterflyLeg.Arc, speed, s.FastHz, speed * 0.5);
                        f.Darting = true;
                        Refresh(f.Id);
                        lured++;
                    }
                }
                else if (d < s.DodgeReach && roll < s.DodgeChance * Chaos)
                {
                    Flee(f, x, y);
                    f.Darting = true;
                    Refresh(f.Id);
                }
            }

            return lured;
        }

        /// <summary>The game seconds flown so far (it stops while the game is paused).</summary>
        public float Time => (float)(_time + _carry);

        /// <summary>Whether some insect is in the catch's animation (caught, not gone yet).</summary>
        public bool AnyCaught
        {
            get
            {
                foreach (Flier f in _fliers)
                {
                    if (f.State == ButterflyState.Caught)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>Whether some insect is held under a net with a bee, waiting for the net to burst open.</summary>
        public bool AnyHeld
        {
            get
            {
                foreach (Flier f in _fliers)
                {
                    if (f.State == ButterflyState.Held)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>How many insects are flying or entering (neither caught, held nor gone).</summary>
        public int Flying
        {
            get
            {
                int n = 0;
                foreach (Flier f in _fliers)
                {
                    if (f.State == ButterflyState.Entering || f.State == ButterflyState.Flying)
                    {
                        n++;
                    }
                }

                return n;
            }
        }

        /// <summary>Insect <paramref name="id"/>'s pose now (its id is its index).</summary>
        public ButterflyPose Pose(int id)
        {
            if ((uint)id >= (uint)_poses.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(id));
            }

            return _poses[id];
        }

        /// <summary>
        /// Flies <paramref name="dt"/> game seconds (a hitch over 10 s flies 10 s): as many whole fixed steps of 1/120 s as the
        /// time carried from the last frame and this one make, the rest carried on to the next frame, the pose drawn between the
        /// last two steps by it; the nets' timelines run on by the frame's whole time. No time, a negative or a non-finite one
        /// changes nothing: a paused game stops every timer of the flight.
        /// </summary>
        public void Update(float dt)
        {
            if (!(dt > 0f) || float.IsInfinity(dt))
            {
                return;
            }

            double d = Math.Min(dt, MaxUpdateSeconds);
            _carry += d;
            while (_carry >= StepSeconds - StepTolerance)
            {
                double start = _time;
                _carry -= StepSeconds;
                _steps++;
                _time = _steps / StepsPerSecond;
                foreach (Flier f in _fliers)
                {
                    // A net with a bee bursts open on the first step from its burst on, whatever the frames: the flight goes on
                    // from the held place, so the routes stay the same at any frame rate.
                    if (f.State == ButterflyState.Held && start - f.CatchStart >= ButterflyNetThrow.BurstAt - 1e-9)
                    {
                        Burst(f);
                    }

                    Keep(f);
                    Step(f, StepSeconds);
                }
            }

            if (_carry < 0)
            {
                _carry = 0;
            }

            double now = Now;
            foreach (Flier f in _fliers)
            {
                if (f.State == ButterflyState.Caught && now - f.CatchStart >= ButterflyNetThrow.ArriveAt(f.CatchOrder) - 1e-9)
                {
                    f.State = ButterflyState.Gone;
                }
            }

            for (int i = 0; i < _fliers.Length; i++)
            {
                Refresh(i);
            }
        }

        /// <summary>
        /// Puts into <paramref name="into"/> (cleared first) the insects a net of <paramref name="shape"/> centred at
        /// (<paramref name="x"/>, <paramref name="y"/>) holds now: those flying (or entering, once inside the field) whose logical
        /// centre lies inside it (<see cref="ButterflyNets.Contains"/>). The flaps, the altitude and the net's later flight never
        /// change the answer. Returns how many. Allocates nothing while <paramref name="into"/> has the room.
        /// </summary>
        public int Contains(NetShape shape, float x, float y, List<int> into)
        {
            if (into == null)
            {
                throw new ArgumentNullException(nameof(into));
            }

            into.Clear();
            for (int i = 0; i < _poses.Length; i++)
            {
                ButterflyPose p = _poses[i];
                bool catchable = p.State == ButterflyState.Flying
                    || (p.State == ButterflyState.Entering && p.X >= 0f && p.X <= ButterflyField.Width && p.Y >= 0f && p.Y <= ButterflyField.Height);
                if (catchable && ButterflyNets.Contains(shape, p.X - x, p.Y - y))
                {
                    into.Add(i);
                }
            }

            return into.Count;
        }

        /// <summary>
        /// The insects a net of <paramref name="shape"/> at (<paramref name="x"/>, <paramref name="y"/>) would hold in
        /// <paramref name="seconds"/> if each flew straight on at its speed (a rough look ahead, as a player aims ahead of a
        /// butterfly; the flight's own curve decides where it really is), filled into <paramref name="into"/> (cleared first).
        /// </summary>
        public int ContainsAhead(NetShape shape, float x, float y, float seconds, List<int> into)
        {
            if (into == null)
            {
                throw new ArgumentNullException(nameof(into));
            }

            into.Clear();
            for (int i = 0; i < _poses.Length; i++)
            {
                ButterflyPose p = _poses[i];
                (float ax, float ay) = Ahead(p, seconds);
                bool catchable = p.State == ButterflyState.Flying
                    || (p.State == ButterflyState.Entering && ax >= 0f && ax <= ButterflyField.Width && ay >= 0f && ay <= ButterflyField.Height);
                if (catchable && ButterflyNets.Contains(shape, ax - x, ay - y))
                {
                    into.Add(i);
                }
            }

            return into.Count;
        }

        /// <summary>Where a pose would be in <paramref name="seconds"/> flying straight on (its heading clockwise from up, y down).</summary>
        public static (float X, float Y) Ahead(ButterflyPose p, float seconds) =>
            (p.X + ((float)Math.Sin(p.Angle) * p.Speed * seconds), p.Y - ((float)Math.Cos(p.Angle) * p.Speed * seconds));

        /// <summary>
        /// The moment of a throw's release (the owner's README: "the catch is fixed at the release"): the same test as
        /// <see cref="Contains"/>, which fixes the catch's make-up. It changes nothing by itself; the rules decide what follows
        /// (<see cref="Capture"/>, <see cref="Startle"/>, <see cref="Anger"/>).
        /// </summary>
        public int Throw(NetShape shape, float x, float y, List<int> hits) => Contains(shape, x, y, hits);

        /// <summary>
        /// The catch's animation takes insect <paramref name="id"/> over (the brief: "after the capture the catch animation drives
        /// the movement"), on the thrown net's timeline (<see cref="ButterflyNetThrow"/>, its seconds counted from this call in
        /// game time, so a pause stops it): under the net (<see cref="ButterflyPose.InNet"/>) it stays where it was while the net
        /// flies and lands, then is pulled toward the net's centre (<paramref name="netX"/>, <paramref name="netY"/>) as the net
        /// snaps shut (<see cref="ButterflyNetThrow.InNet"/>), bunched up (<see cref="ButterflyNetThrow.InNetSize"/>), its heading
        /// kept, its wings struggling at the fast rhythm; at <see cref="ButterflyNetThrow.LeaveAt"/> of its
        /// <paramref name="order"/> in the catch (0, 1, ...) it flies out along the catch's arc to (<paramref name="targetX"/>,
        /// <paramref name="targetY"/>) (<see cref="ButterflyNetThrow.Flight"/>, <see cref="ButterflyNetThrow.Arc"/>), turning to
        /// face along it, and at <see cref="ButterflyNetThrow.ArriveAt"/> it is gone. A caught or gone insect is left as it is.
        /// </summary>
        public void Capture(int id, float netX, float netY, float targetX, float targetY, int order = 0, float since = 0f)
        {
            Flier f = Get(id);
            if (f.State == ButterflyState.Caught || f.State == ButterflyState.Gone)
            {
                return;
            }

            Take(f, ButterflyState.Caught, netX, netY, since);
            f.CatchOrder = Math.Max(0, order);
            f.ToX = targetX;
            f.ToY = targetY;
            Refresh(id);
        }

        /// <summary>
        /// Insect <paramref name="id"/> under a net with a bee in it (the owner's word: "a bee in the net frees the whole catch"):
        /// held there at once (<see cref="ButterflyState.Held"/>, <see cref="ButterflyPose.InNet"/>), never hit by a net, pulled
        /// part way toward the net's centre as it closes (<see cref="ButterflyNetThrow.InNet"/> of
        /// <see cref="NetThrowKind.Freed"/>), its heading kept, its wings struggling; at <see cref="ButterflyNetThrow.BurstAt"/>
        /// the net bursts open and it goes free from where it is held: a butterfly flees away from the net's centre as
        /// <see cref="Startle"/> does, a bee flies on angry as <see cref="Anger"/> makes it (it is angry in the net too). A caught,
        /// held or gone insect is left as it is.
        /// </summary>
        public void Free(int id, float netX, float netY, float since = 0f)
        {
            Flier f = Get(id);
            if (f.State == ButterflyState.Caught || f.State == ButterflyState.Held || f.State == ButterflyState.Gone)
            {
                return;
            }

            Take(f, ButterflyState.Held, netX, netY, since);
            f.CatchOrder = 0;
            f.ToX = f.FromX;
            f.ToY = f.FromY;
            Refresh(id);
        }

        /// <summary>
        /// A butterfly freed from a net with a bee in it: it flees away from (<paramref name="fromX"/>, <paramref name="fromY"/>)
        /// at once, fast and at the fast rhythm, for <see cref="ButterflyFlightSettings.StartleSeconds"/>, then calms down. No
        /// capture; a caught or gone insect is left as it is, a held one leaves its net at once from where it is held.
        /// </summary>
        public void Startle(int id, float fromX, float fromY)
        {
            Flier f = Get(id);
            if (f.State == ButterflyState.Caught || f.State == ButterflyState.Gone)
            {
                return;
            }

            if (f.State == ButterflyState.Held)
            {
                Unhold(f, _poses[id].X, _poses[id].Y);
                Keep(f);
            }

            Flee(f, fromX, fromY);
            Refresh(id);
        }

        /// <summary>
        /// A bee netted: angry for <see cref="ButterflyFlightSettings.BeeAngrySeconds"/>; it keeps flying (a held one stays held
        /// until its net bursts). A butterfly is left as it is.
        /// </summary>
        public void Anger(int id)
        {
            Flier f = Get(id);
            if (!f.Bee || f.State == ButterflyState.Gone)
            {
                return;
            }

            f.AngryUntil = Now + Settings.BeeAngrySeconds;
            Refresh(id);
        }

        /// <summary>The game time now: the steps flown and the time carried past them.</summary>
        private double Now => _time + _carry;

        /// <summary>
        /// A net takes the flier over where it is drawn now: its place, its heading; its route and its pair dropped. The net's
        /// timeline started <paramref name="since"/> seconds ago (a net that landed: its flight is behind it).
        /// </summary>
        private void Take(Flier f, ButterflyState state, float netX, float netY, float since = 0f)
        {
            ButterflyPose p = _poses[f.Id];
            f.HeldFrom = f.State;
            f.State = state;
            f.CatchStart = Now - Math.Max(0f, since);
            f.FromX = p.X;
            f.FromY = p.Y;
            f.HeadAngle = p.Angle;
            f.Angle = p.Angle;
            f.NetX = netX;
            f.NetY = netY;
            f.TurnRate = 0;
            f.Gliding = false;
            f.Pausing = false;
            f.HoverNext = false;
            f.HasGoal = false;
            f.PairWith = -1;

            // Struggling at once: the rhythm jumps to the fast one (the phase runs on, so the wings never jump).
            f.Hz = Math.Max(f.Hz, Settings.FastHz);
        }

        /// <summary>A held flier's net bursts open (on the step from <see cref="ButterflyNetThrow.BurstAt"/>): it goes free from its held place.</summary>
        private void Burst(Flier f)
        {
            HeldAt(f, ButterflyNetThrow.BurstAt, out double x, out double y);
            Unhold(f, x, y);
            if (f.Bee)
            {
                f.AngryUntil = f.CatchStart + ButterflyNetThrow.BurstAt + Settings.BeeAngrySeconds;
                PlanNext(f);
            }
            else
            {
                Flee(f, f.NetX, f.NetY);
            }
        }

        /// <summary>
        /// A held flier flies again from (<paramref name="x"/>, <paramref name="y"/>) on its kept heading, slowly at first: entering
        /// again when it was entering before its net or is held outside the flight rectangle (a net by the field's side), so its
        /// next leg brings it in and its end makes it a flier of the meadow (<see cref="EndLeg"/>), as for an entering insect
        /// startled before.
        /// </summary>
        private void Unhold(Flier f, double x, double y)
        {
            ButterflyFlightSettings s = Settings;
            f.State = f.HeldFrom == ButterflyState.Entering || !InFlight(x, y) ? ButterflyState.Entering : ButterflyState.Flying;
            f.X = x;
            f.Y = y;
            f.Angle = f.HeadAngle;
            f.Dx = Math.Sin(f.HeadAngle);
            f.Dy = -Math.Cos(f.HeadAngle);
            f.Speed = s.MinSpeed * SpeedScale(f);
            f.TurnRate = 0;

            // Its old leg is left behind: the new one leaves on the heading, with no last arm to mirror.
            f.ArmIn = 0;
        }

        /// <summary>
        /// Where a held flier stands <paramref name="t"/> seconds after its net's throw: exactly the contract's place, pulled toward
        /// the net's centre as the net closes part way (<see cref="ButterflyNetThrow.InNet"/> of <see cref="NetThrowKind.Freed"/>),
        /// so it never slides out from under its mesh; one held outside the flight rectangle comes back in by entering again
        /// (<see cref="Unhold"/>).
        /// </summary>
        private static void HeldAt(Flier f, double t, out double x, out double y)
        {
            double share = ButterflyNetThrow.InNet(NetThrowKind.Freed, (float)t);
            x = f.NetX + ((f.FromX - f.NetX) * share);
            y = f.NetY + ((f.FromY - f.NetY) * share);
        }

        /// <summary>A flee away from (<paramref name="fromX"/>, <paramref name="fromY"/>): fast, at the fast rhythm, for a while.</summary>
        private void Flee(Flier f, double fromX, double fromY)
        {
            ButterflyFlightSettings s = Settings;
            f.StartleUntil = _time + s.StartleSeconds;
            f.AwayX = fromX;
            f.AwayY = fromY;
            f.Gliding = false;
            f.Pausing = false;
            f.HoverNext = false;
            f.PairWith = -1;

            // Mid-leg there is no last arm to mirror: the new leg leaves on the curve's own tangent.
            f.ArmIn = 0;
            double speed = s.FastSpeed * SpeedScale(f);
            Plan(f, Move.Flee, ButterflyLeg.Flee, speed, s.FastHz, speed);
        }

        private Flier Get(int id)
        {
            if ((uint)id >= (uint)_fliers.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(id));
            }

            return _fliers[id];
        }

        // ---- The start ----------------------------------------------------------------------------------------------

        private void Start(Flier f, bool enter)
        {
            ButterflyFlightSettings s = Settings;
            f.Phase = TwoPi * Rhythm(f);
            f.Hz = Lerp(s.CalmHzMin, s.CalmHzMax, Rhythm(f));
            f.AltPhase = TwoPi * Rhythm(f);
            f.AltPeriod = Lerp(s.AltitudePeriodMin, s.AltitudePeriodMax, Rhythm(f));
            f.WingPhase = TwoPi * Rhythm(f);
            f.GlideAfter = NextInt(ref f.RhythmRng, s.GlideAfterFlapsMin, s.GlideAfterFlapsMax);
            f.PairCooldownUntil = s.PairCooldownSeconds * (0.25 + (0.75 * Route(f)));
            double sx = Clamp(f.Insect.X, ButterflyField.FlightLeft + StartInset, ButterflyField.FlightRight - StartInset);
            double sy = Clamp(f.Insect.Y, ButterflyField.FlightTop + StartInset, ButterflyField.FlightBottom - StartInset);
            if (enter)
            {
                bool left = Route(f) < 0.5;
                f.X = left ? -s.EnterOffset : ButterflyField.Width + s.EnterOffset;
                f.Y = Clamp(sy + (((Route(f) * 2) - 1) * s.EnterSpread), ButterflyField.FlightTop + StartInset, ButterflyField.FlightBottom - StartInset);
                f.Dx = left ? 1 : -1;
                f.Dy = 0;
                f.State = ButterflyState.Entering;
                f.Speed = s.EnterSpeed * SpeedScale(f);
                f.Angle = Math.Atan2(f.Dx, -f.Dy);
                f.FacingLeft = !left;
                f.GoalX = sx;
                f.GoalY = sy;
                Plan(f, Move.Enter, ButterflyLeg.Enter, f.Speed, s.CalmHzMax, f.Speed);
                return;
            }

            f.X = sx;
            f.Y = sy;
            double a = TwoPi * Route(f);
            double ex = Math.Sin(a), ey = -Math.Cos(a);
            TurnTowardRoom(sx, sy, ref ex, ref ey, s.MinAhead, 0);
            f.Dx = ex;
            f.Dy = ey;
            f.State = ButterflyState.Flying;
            f.Speed = Lerp(s.CalmSpeedMin, s.CalmSpeedMax, Route(f)) * SpeedScale(f);
            f.Angle = Math.Atan2(f.Dx, -f.Dy);
            f.FacingLeft = f.Dx < 0;
            PlanNext(f);
        }

        // ---- One step -----------------------------------------------------------------------------------------------

        private void Step(Flier f, double h)
        {
            ButterflyFlightSettings s = Settings;
            if (f.State == ButterflyState.Gone)
            {
                return;
            }

            if (f.State == ButterflyState.Caught || f.State == ButterflyState.Held)
            {
                // Its place is the net's timeline's (a function of the game time); the wings struggle on.
                f.TurnRate = 0;
                Wings(f, h);
                Altitude(f, h);
                return;
            }

            Locate(f, out int c, out double u);
            double cap = f.Cap[c] + ((f.Cap[c + 1] - f.Cap[c]) * u);
            double want = Math.Min(f.LegSpeed, cap);
            double acceleration = f.Darting ? s.DartAcceleration : s.Acceleration;
            f.Speed = f.Speed < want ? Math.Min(want, f.Speed + (acceleration * h)) : Math.Max(want, f.Speed - (s.Deceleration * 1.5 * h));
            f.Along += f.Speed * h;
            if (f.Along >= f.Length)
            {
                double left = f.Along - f.Length;
                EndLeg(f);
                f.Along = Math.Min(left, f.Length * 0.5);
            }

            Evaluate(f);
            if (f.Speed > s.HeadingMinSpeed)
            {
                double target = Math.Atan2(f.Dx, -f.Dy);
                double delta = Wrap(target - f.Angle);
                double turn = delta * (1 - Math.Exp(-s.HeadingRate * h));
                f.Angle = Wrap(f.Angle + turn);
                f.TurnRate = turn / h;
            }
            else
            {
                f.TurnRate = 0;
            }

            if (f.Bee)
            {
                double vx = f.Dx * f.Speed;
                if (vx < -s.BeeFacingHysteresis)
                {
                    f.FacingLeft = true;
                }
                else if (vx > s.BeeFacingHysteresis)
                {
                    f.FacingLeft = false;
                }
            }

            Wings(f, h);
            Altitude(f, h);
        }

        /// <summary>The flaps (the brief's points 3 and 4): the phase, the rhythm, the glides, the hover's bursts and pauses, the turn's shares; a bee's swing.</summary>
        private void Wings(Flier f, double h)
        {
            ButterflyFlightSettings s = Settings;
            if (f.Bee)
            {
                f.WingPhase += TwoPi * s.BeeWingHz * h;
                if (f.WingPhase >= TwoPi)
                {
                    f.WingPhase -= TwoPi * Math.Floor(f.WingPhase / TwoPi);
                }

                return;
            }

            bool caught = f.State == ButterflyState.Caught || f.State == ButterflyState.Held;
            if (f.Gliding && _time >= f.GlideUntil)
            {
                f.Gliding = false;
            }

            if (f.Pausing && _time >= f.PauseUntil)
            {
                f.Pausing = false;
                f.BurstLeft = NextInt(ref f.RhythmRng, s.HoverBurstFlapsMin, s.HoverBurstFlapsMax);
            }

            bool open = !caught && (f.Gliding || f.Pausing);
            double ease = s.GlideEaseSeconds > 1e-4 ? h / s.GlideEaseSeconds : 1;
            f.Open = open ? Math.Min(1, f.Open + ease) : Math.Max(0, f.Open - ease);
            double gs = Smooth(f.Open);
            double hz = caught || _time < f.StartleUntil ? s.FastHz : f.LegHz;
            f.Hz += (hz - f.Hz) * (1 - Math.Exp(-s.HzEaseRate * h));
            f.Phase += TwoPi * f.Hz * (1 - gs) * h;
            if (f.Phase >= TwoPi)
            {
                f.Phase -= TwoPi * Math.Floor(f.Phase / TwoPi);
                if (!caught)
                {
                    Flapped(f);
                }
            }

            double rate = Math.Abs(f.TurnRate);
            double straight = Math.Max(0, s.StraightTurnRate);
            double soft = Math.Max(straight + 1e-3, s.SoftTurnRate), sharp = Math.Max(soft + 1e-3, s.SharpTurnRate);
            double inner = rate <= straight ? 1
                : rate <= soft ? Lerp(1, s.SoftTurnInner, (rate - straight) / (soft - straight))
                : Lerp(s.SoftTurnInner, s.SharpTurnInner, Math.Min(1, (rate - soft) / (sharp - soft)));
            double tl = 1, tr = 1;
            if (!caught && f.TurnRate > 0)
            {
                tr = inner;
            }
            else if (!caught && f.TurnRate < 0)
            {
                tl = inner;
            }

            double k = 1 - Math.Exp(-s.TurnEaseRate * h);
            f.TurnL += (tl - f.TurnL) * k;
            f.TurnR += (tr - f.TurnR) * k;
        }

        /// <summary>A flap done, the wings fully open: a hover's burst counts down to a pause; a calm flight may start a glide.</summary>
        private void Flapped(Flier f)
        {
            ButterflyFlightSettings s = Settings;
            if (f.Leg == ButterflyLeg.Hover)
            {
                if (--f.BurstLeft <= 0)
                {
                    f.Pausing = true;
                    f.PauseUntil = _time + Lerp(s.HoverPauseMinSeconds, s.HoverPauseMaxSeconds, Rhythm(f));
                }

                return;
            }

            if (f.Gliding || _time < f.StartleUntil || f.Leg == ButterflyLeg.Flee || f.Speed < s.GlideMinSpeed)
            {
                f.Flaps = 0;
                return;
            }

            if (++f.Flaps < f.GlideAfter)
            {
                return;
            }

            f.Flaps = 0;
            f.GlideAfter = NextInt(ref f.RhythmRng, s.GlideAfterFlapsMin, s.GlideAfterFlapsMax);
            if (Rhythm(f) < s.GlideChance)
            {
                f.Gliding = true;
                f.GlideUntil = _time + Lerp(s.GlideMinSeconds, s.GlideMaxSeconds, Rhythm(f));
            }
        }

        /// <summary>The altitude (the brief's point 5): a slow swell of the scale, each cycle its own period, apart from the flaps.</summary>
        private void Altitude(Flier f, double h)
        {
            ButterflyFlightSettings s = Settings;
            f.AltPhase += TwoPi * h / Math.Max(0.1, f.AltPeriod);
            if (f.AltPhase >= TwoPi)
            {
                f.AltPhase -= TwoPi * Math.Floor(f.AltPhase / TwoPi);
                f.AltPeriod = Lerp(s.AltitudePeriodMin, s.AltitudePeriodMax, Rhythm(f));
            }
        }

        // ---- Routes (the brief's point 1) ---------------------------------------------------------------------------

        private enum Move
        {
            Arc,
            Pass,
            EdgeApproach,
            SpotApproach,
            Hover,
            Orbit,
            Part,
            Flee,
            Enter,
            Centre,
            Goal,
            Toward,
        }

        private void EndLeg(Flier f)
        {
            f.X = f.P3x;
            f.Y = f.P3y;
            f.Dx = f.Ex;
            f.Dy = f.Ey;
            if (f.State == ButterflyState.Entering)
            {
                f.State = ButterflyState.Flying;
            }

            bool stood = f.Leg == ButterflyLeg.Hover;
            if (stood)
            {
                f.Pausing = false;
            }

            if (stood && !f.HasGoal && !f.HoverNext && Chaos > 0f && Unit(ref f.ChaosRng) < Settings.DartAfterHover * Chaos)
            {
                // It stood still, then suddenly darts off to the side.
                Dart(f);
                return;
            }

            if (f.HasGoal)
            {
                Plan(f, Move.Goal, f.GoalLeg, f.GoalSpeed, f.GoalHz, f.GoalEnd);
                return;
            }

            if (f.HoverNext)
            {
                f.HoverNext = false;
                StartHover(f);
                return;
            }

            PlanNext(f);
        }

        /// <summary>The next leg, chosen as the last one ends.</summary>
        private void PlanNext(Flier f)
        {
            ButterflyFlightSettings s = Settings;
            double scale = SpeedScale(f);
            if (_time < f.StartleUntil)
            {
                // Still startled: on away from the net, never a random arc back toward it.
                double fast = s.FastSpeed * scale;
                Plan(f, Move.Flee, ButterflyLeg.Flee, fast, s.FastHz, fast);
                return;
            }

            if (f.PairWith >= 0)
            {
                Flier p = _fliers[f.PairWith];
                if (_time < f.PairUntil && p.PairWith == f.Id && p.State == ButterflyState.Flying)
                {
                    f.OrbitAngle = p.OrbitAngle + Math.PI + (((Route(f) * 2) - 1) * s.PairOrbitJitter);
                    Plan(f, Move.Orbit, ButterflyLeg.Pair, s.PairSpeed * scale, CalmHz(f), s.PairSpeed * scale);
                    return;
                }

                f.AwayX = p.X;
                f.AwayY = p.Y;
                f.PairWith = -1;
                double part = CalmSpeed(f);
                Plan(f, Move.Part, ButterflyLeg.Arc, part, CalmHz(f), part);
                return;
            }

            if (Chaos > 0f && Unit(ref f.ChaosRng) < s.DartChance * Chaos)
            {
                Dart(f);
                return;
            }

            double r = Route(f);
            double arc, pass, hover, pair;
            if (f.Bee)
            {
                arc = s.BeeArcWeight;
                pass = s.BeePassWeight;
                hover = s.BeeHoverWeight;
                pair = 0;
            }
            else
            {
                arc = s.ArcWeight;
                pass = s.PassWeight;
                hover = s.HoverWeight;
                pair = s.PairWeight;
            }

            double total = Math.Max(1e-6, arc + pass + hover + pair);
            r *= total;
            if (r < pass)
            {
                double speed = s.PassSpeed * scale;
                Plan(f, Move.Pass, ButterflyLeg.Pass, speed, s.PassHz, speed);
                return;
            }

            if (r < pass + hover)
            {
                f.HoverNext = true;
                Move move = f.Bee && Route(f) < 0.5 ? Move.SpotApproach : Move.EdgeApproach;
                Plan(f, move, ButterflyLeg.Approach, CalmSpeed(f), CalmHz(f), s.HoverApproachSpeed);
                return;
            }

            if (r < pass + hover + pair && _time >= f.PairCooldownUntil && TryPair(f))
            {
                return;
            }

            if (Route(f) < s.FastArcChance)
            {
                double fast = s.FastSpeed * 0.82 * scale;
                Plan(f, Move.Arc, ButterflyLeg.Arc, fast, s.FastHz, fast);
                return;
            }

            double calm = CalmSpeed(f);
            Plan(f, Move.Arc, ButterflyLeg.Arc, calm, CalmHz(f), calm);
        }

        /// <summary>A dart: a short arc to the side at <see cref="ButterflyFlightSettings.DartSpeed"/>, reached almost at once, at the fast rhythm.</summary>
        private void Dart(Flier f)
        {
            ButterflyFlightSettings s = Settings;
            f.Gliding = false;
            f.Pausing = false;
            double speed = s.DartSpeed * SpeedScale(f);
            Plan(f, Move.Arc, ButterflyLeg.Arc, speed, s.FastHz, speed * 0.6);
            f.Darting = true;
        }

        private void StartHover(Flier f)
        {
            ButterflyFlightSettings s = Settings;
            double seconds = Lerp(s.HoverMinSeconds, s.HoverMaxSeconds, Route(f));
            double drift = Lerp(s.HoverDriftMin, s.HoverDriftMax, Route(f));
            f.BurstLeft = NextInt(ref f.RhythmRng, s.HoverBurstFlapsMin, s.HoverBurstFlapsMax);
            f.Gliding = false;
            f.Pausing = false;
            f.Drift = drift;
            double speed = drift / Math.Max(0.05, seconds);
            Plan(f, Move.Hover, ButterflyLeg.Hover, speed, s.HoverBurstHz, speed);
        }

        /// <summary>Starts a pair with the nearest free butterfly: both fly to their sides of a meeting point between them, then dance.</summary>
        private bool TryPair(Flier f)
        {
            ButterflyFlightSettings s = Settings;
            Flier? best = null;
            double reach = (double)s.PairReach * s.PairReach;
            foreach (Flier p in _fliers)
            {
                if (p == f || p.Bee || p.State != ButterflyState.Flying || p.PairWith >= 0 || _time < p.StartleUntil
                    || p.Leg == ButterflyLeg.Hover || p.HoverNext || _time < p.PairCooldownUntil)
                {
                    continue;
                }

                double dx = p.X - f.X, dy = p.Y - f.Y, d = (dx * dx) + (dy * dy);
                if (d < reach)
                {
                    reach = d;
                    best = p;
                }
            }

            if (best == null)
            {
                return false;
            }

            double inset = s.TargetInset + (s.PairOrbit * 1.15);
            double mx = Clamp((f.X + best.X) / 2, ButterflyField.FlightLeft + inset, ButterflyField.FlightRight - inset);
            double my = Clamp((f.Y + best.Y) / 2, ButterflyField.FlightTop + inset, ButterflyField.FlightBottom - inset);
            double half = Math.Sqrt(reach) / 2;
            double until = _time + (half / Math.Max(1, s.PairSpeed)) + Lerp(s.PairMinSeconds, s.PairMaxSeconds, Route(f));
            double angle = (Math.Abs(f.X - mx) + Math.Abs(f.Y - my)) > 1 ? Math.Atan2(f.Y - my, f.X - mx) : TwoPi * Route(f);
            Join(f, best.Id, until, mx, my, angle);
            Join(best, f.Id, until, mx, my, angle + Math.PI);

            // The partner turns to the meeting mid-leg: no join there, so no last arm to mirror.
            best.ArmIn = 0;
            double scale = SpeedScale(f);
            Plan(f, Move.Orbit, ButterflyLeg.Pair, s.CalmSpeedMax * scale, CalmHz(f), s.PairSpeed * scale);
            Plan(best, Move.Orbit, ButterflyLeg.Pair, s.CalmSpeedMax * scale, CalmHz(best), s.PairSpeed * scale);
            return true;
        }

        private void Join(Flier f, int partner, double until, double mx, double my, double angle)
        {
            f.PairWith = partner;
            f.PairUntil = until;
            f.PairCooldownUntil = until + Settings.PairCooldownSeconds;
            f.PairX = mx;
            f.PairY = my;
            f.OrbitAngle = angle;
            f.Gliding = false;
        }

        /// <summary>
        /// Shapes the next leg from where the flier is now, on its current tangent: a few candidates of the move, the first that
        /// is acceptable (<see cref="Sample"/>), through a turning arc when it lies behind; else the best of them when it is
        /// nearly acceptable. When none is, the move keeps its intent: a flight in still ends at its start point and a flight
        /// away still goes away from the net (the best of their candidates, whatever its quality); any other leg flies toward
        /// the meadow's middle instead with its own kind, speed and rhythm, but a hover's way or drift becomes a calm arc and
        /// the hover is dropped (a hover belongs by an edge).
        /// </summary>
        private void Plan(Flier f, Move move, ButterflyLeg leg, double speed, double hz, double endSpeed)
        {
            f.HasGoal = false;
            double bestQ = -1, btx = 0, bty = 0, bbx = 0, bby = 0, bj = 0;
            for (int k = 0; k < Tries; k++)
            {
                if (!Target(f, move, k, out double tx, out double ty, out double bx, out double by, out double jitter))
                {
                    continue;
                }

                double q = Try(f, tx, ty, bx, by, jitter, leg, speed, hz, endSpeed);
                if (q >= 1)
                {
                    return;
                }

                if (q > bestQ)
                {
                    bestQ = q;
                    btx = tx;
                    bty = ty;
                    bbx = bx;
                    bby = by;
                    bj = jitter;
                }
            }

            bool keepsWay = leg == ButterflyLeg.Enter || leg == ButterflyLeg.Flee;
            if (bestQ < BestShare && !(keepsWay && bestQ >= 0))
            {
                // Nothing fit: toward the meadow's middle instead, the leg's own kind, speed and rhythm (a hover's calm).
                bool hover = leg == ButterflyLeg.Approach || leg == ButterflyLeg.Hover;
                ButterflyLeg fleg = hover ? ButterflyLeg.Arc : leg;
                double fspeed = hover ? CalmSpeed(f) : speed, fhz = hover ? CalmHz(f) : hz, fend = hover ? fspeed : endSpeed;
                Target(f, Move.Centre, 0, out double cx, out double cy, out double cbx, out double cby, out double cj);
                double q = Try(f, cx, cy, cbx, cby, cj, fleg, fspeed, fhz, fend);
                if (q >= BestShare || bestQ < 0)
                {
                    if (hover)
                    {
                        f.HoverNext = false;
                    }

                    if (q < 1)
                    {
                        Commit(f, fleg, fspeed, fhz);
                    }

                    return;
                }
            }

            Shape(f, btx, bty, bbx, bby, bj, speed, endSpeed);
            Commit(f, leg, speed, hz);
        }

        /// <summary>
        /// One candidate: through a turning arc first when it lies behind, else straight on its cubic; committed when it is
        /// acceptable (its quality, 1 or more, is returned).
        /// </summary>
        private double Try(Flier f, double tx, double ty, double bx, double by, double jitter, ButterflyLeg leg, double speed, double hz, double endSpeed)
        {
            if (Behind(f, tx, ty) && Arc(f, tx, ty, speed))
            {
                f.HasGoal = true;
                f.GoalX = tx;
                f.GoalY = ty;
                f.GoalBx = bx;
                f.GoalBy = by;
                f.GoalJitter = jitter;
                f.GoalLeg = leg;
                f.GoalSpeed = speed;
                f.GoalHz = hz;
                f.GoalEnd = endSpeed;
                Commit(f, leg, speed, hz);
                return 1;
            }

            double q = Shape(f, tx, ty, bx, by, jitter, speed, endSpeed);
            if (q >= 1)
            {
                Commit(f, leg, speed, hz);
            }

            return q;
        }

        /// <summary>Whether a target lies so far off the heading that a turning arc must come first.</summary>
        private bool Behind(Flier f, double tx, double ty)
        {
            double cx = tx - f.X, cy = ty - f.Y, len = Math.Sqrt((cx * cx) + (cy * cy));
            return len > 1e-6 && ((f.Dx * cx) + (f.Dy * cy)) / len < Math.Cos(Settings.TurnArcAngle);
        }

        /// <summary>
        /// A turning arc toward a target behind (the brief: "before a sharp turn slow down and take the turn along an arc"): a
        /// circular arc on the current tangent, a little less than the turn needed, on the target's side or, without room there,
        /// on the other; its radius drawn, smaller while it has no room. The target is the next leg's, chosen as the arc ends.
        /// </summary>
        private bool Arc(Flier f, double tx, double ty, double speed)
        {
            ButterflyFlightSettings s = Settings;
            double x0 = f.X, y0 = f.Y, dx = f.Dx, dy = f.Dy;
            double cx = tx - x0, cy = ty - y0;
            double off = Math.Atan2((dx * cy) - (dy * cx), (dx * cx) + (dy * cy));
            double sweep = Clamp(Math.Abs(off) - 0.5, 1.2, 1.9);
            double first = off >= 0 ? 1 : -1;
            double radius = Lerp(s.TurnArcRadiusMin, s.TurnArcRadiusMax, Route(f));
            double room = InFlight(x0, y0) ? RoomAhead(x0, y0, dx, dy) - Margin : double.MaxValue;
            double arm0 = 4.0 / 3.0 * Math.Tan(sweep / 4);

            // A bounded search whatever the settings (a tightest radius of zero, or a huge drawn one, would never end it).
            double rMin = Math.Max(1.0, s.MinTurnRadius * 2.0);
            for (int pass = 0; pass < 4; pass++)
            {
                double turn = pass % 2 == 0 ? first : -first;
                double ahead = pass < 2 ? s.MinAhead : s.MinAhead * 0.5;
                double r = radius;
                for (int j = 0; j < RadiusTries && r >= rMin; j++, r *= 0.8)
                {
                    double arm = arm0 * r;
                    if (arm > room)
                    {
                        continue;
                    }

                    double nx = dx, ny = dy;
                    Rotate(ref nx, ref ny, turn * Math.PI / 2);
                    double ox = x0 + (nx * r), oy = y0 + (ny * r);
                    double wx = x0 - ox, wy = y0 - oy;
                    Rotate(ref wx, ref wy, turn * sweep);
                    wx += ox;
                    wy += oy;
                    double ex = dx, ey = dy;
                    Rotate(ref ex, ref ey, turn * sweep);
                    double x2 = wx - (ex * arm), y2 = wy - (ey * arm);
                    if (!InFlight(wx, wy) || !InFlight(x2, y2) || RoomAhead(wx, wy, ex, ey) < ahead)
                    {
                        continue;
                    }

                    f.P0x = x0;
                    f.P0y = y0;
                    f.P1x = x0 + (dx * arm);
                    f.P1y = y0 + (dy * arm);
                    f.P2x = x2;
                    f.P2y = y2;
                    f.P3x = wx;
                    f.P3y = wy;
                    f.Ex = ex;
                    f.Ey = ey;
                    f.ArmOut = arm;
                    if (Sample(f, speed, speed) >= 1)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private void Commit(Flier f, ButterflyLeg leg, double speed, double hz)
        {
            double turn = ((f.P1x - f.P0x) * (f.P3y - f.P2y)) - ((f.P1y - f.P0y) * (f.P3x - f.P2x));
            f.LastTurn = turn >= 0 ? 1 : -1;
            f.ArmIn = f.ArmOut;
            f.Darting = false;
            f.Leg = leg;
            f.Legs++;
            f.LegSpeed = speed;
            f.LegHz = hz;
            f.Along = 0;
            f.Cursor = 0;
        }

        /// <summary>
        /// One candidate target of a move (attempt <paramref name="k"/>), in the targets' rectangle, with the base direction it is
        /// to be reached along (zero: along the way from the leg's first arm) and that direction's jitter; false when the draw failed.
        /// </summary>
        private bool Target(Flier f, Move move, int k, out double tx, out double ty, out double bx, out double by, out double jitter)
        {
            ButterflyFlightSettings s = Settings;
            double l = ButterflyField.FlightLeft + s.TargetInset, r = ButterflyField.FlightRight - s.TargetInset;
            double t = ButterflyField.FlightTop + s.TargetInset, b = ButterflyField.FlightBottom - s.TargetInset;
            bx = 0;
            by = 0;
            jitter = ((Route(f) * 2) - 1) * 0.35;
            double dx, dy, dist;
            switch (move)
            {
                case Move.Pass:
                {
                    tx = f.X < ButterflyField.Width / 2 ? r - (Route(f) * s.PassReach) : l + (Route(f) * s.PassReach);
                    ty = Clamp(f.Y + (((Route(f) * 2) - 1) * s.PassDrift), t, b);
                    return true;
                }

                case Move.EdgeApproach:
                {
                    double inset = s.HoverInset, keep = s.HoverCornerKeep;
                    int edge = Route(f) < 0.6 ? NearestEdge(f.X, f.Y) : NextInt(ref f.RouteRng, 0, 3);
                    double ex = edge < 2 ? 0 : 1, ey = edge < 2 ? 1 : 0;
                    if (edge < 2)
                    {
                        tx = edge == 0 ? ButterflyField.FlightLeft + inset : ButterflyField.FlightRight - inset;
                        ty = Lerp(ButterflyField.FlightTop + keep, ButterflyField.FlightBottom - keep, Route(f));
                    }
                    else
                    {
                        tx = Lerp(ButterflyField.FlightLeft + keep, ButterflyField.FlightRight - keep, Route(f));
                        ty = edge == 2 ? ButterflyField.FlightTop + inset : ButterflyField.FlightBottom - inset;
                    }

                    dx = tx - f.X;
                    dy = ty - f.Y;
                    if ((dx * dx) + (dy * dy) < 140.0 * 140.0)
                    {
                        return false;
                    }

                    if ((dx * ex) + (dy * ey) < 0)
                    {
                        ex = -ex;
                        ey = -ey;
                    }

                    double cx = (ButterflyField.FlightLeft + ButterflyField.FlightRight) / 2 - tx, cy = (ButterflyField.FlightTop + ButterflyField.FlightBottom) / 2 - ty;
                    Rotate(ref ex, ref ey, ((ex * cy) - (ey * cx)) >= 0 ? 0.15 : -0.15);
                    bx = ex;
                    by = ey;
                    jitter = 0;
                    return true;
                }

                case Move.Hover:
                {
                    double ex = f.Dx, ey = f.Dy;
                    double cx = (ButterflyField.FlightLeft + ButterflyField.FlightRight) / 2 - f.X, cy = (ButterflyField.FlightTop + ButterflyField.FlightBottom) / 2 - f.Y;
                    double bend = s.HoverTurn * (1 - (0.1 * k));
                    Rotate(ref ex, ref ey, ((ex * cy) - (ey * cx)) >= 0 ? bend : -bend);
                    double mx = f.Dx + ex, my = f.Dy + ey, ml = Math.Sqrt((mx * mx) + (my * my));
                    if (ml < 1e-6)
                    {
                        mx = ex;
                        my = ey;
                        ml = 1;
                    }

                    tx = f.X + (mx / ml * f.Drift);
                    ty = f.Y + (my / ml * f.Drift);
                    bx = ex;
                    by = ey;
                    jitter = 0;
                    return true;
                }

                case Move.Orbit:
                {
                    double radius = s.PairOrbit * (0.85 + (0.3 * Route(f)));
                    double angle = f.OrbitAngle + (k == 0 ? 0 : ((k % 2 == 1 ? 1 : -1) * 0.5 * ((k + 1) / 2)));
                    tx = f.PairX + (Math.Cos(angle) * radius);
                    ty = f.PairY + (Math.Sin(angle) * radius);
                    dx = tx - f.X;
                    dy = ty - f.Y;
                    if ((dx * dx) + (dy * dy) < 50.0 * 50.0)
                    {
                        angle += Math.PI / 2;
                        tx = f.PairX + (Math.Cos(angle) * radius);
                        ty = f.PairY + (Math.Sin(angle) * radius);
                    }

                    tx = Clamp(tx, l, r);
                    ty = Clamp(ty, t, b);
                    return true;
                }

                case Move.Part:
                case Move.Flee:
                {
                    dx = f.X - f.AwayX;
                    dy = f.Y - f.AwayY;
                    double len = Math.Sqrt((dx * dx) + (dy * dy));
                    if (len < 1e-6)
                    {
                        dx = f.Dx;
                        dy = f.Dy;
                    }
                    else
                    {
                        dx /= len;
                        dy /= len;
                    }

                    double turn = (k % 2 == 1 ? 1 : -1) * 0.4 * ((k + 1) / 2);
                    if (move == Move.Part)
                    {
                        turn += ((Route(f) * 2) - 1) * 0.5;
                    }

                    Rotate(ref dx, ref dy, turn);
                    dist = move == Move.Flee ? Lerp(s.FleeMin, s.FleeMax, Route(f)) : Lerp(s.PartMin, s.PartMax, Route(f));
                    tx = Clamp(f.X + (dx * dist), l, r);
                    ty = Clamp(f.Y + (dy * dist), t, b);
                    double gx = tx - f.X, gy = ty - f.Y;
                    return (gx * gx) + (gy * gy) >= 0.36 * dist * dist;
                }

                case Move.Enter:
                {
                    tx = f.GoalX;
                    ty = f.GoalY;
                    if (k == 0)
                    {
                        jitter = 0;
                    }

                    return true;
                }

                case Move.Goal:
                {
                    tx = f.GoalX;
                    ty = f.GoalY;
                    bx = f.GoalBx;
                    by = f.GoalBy;
                    if (((tx - f.X) * bx) + ((ty - f.Y) * by) < 0)
                    {
                        // An edge's tangent either way: the one the flier now comes along.
                        bx = -bx;
                        by = -by;
                    }

                    jitter = f.GoalJitter + (k == 0 ? 0 : (k % 2 == 1 ? 1 : -1) * 0.25 * ((k + 1) / 2));
                    return true;
                }

                case Move.Toward:
                {
                    // Straight at a point (a net about to land), a little past it so it arrives on its way.
                    dx = f.AwayX - f.X;
                    dy = f.AwayY - f.Y;
                    double len = Math.Sqrt((dx * dx) + (dy * dy));
                    double past = len < 1e-6 ? 0 : 60.0 / len;
                    tx = Clamp(f.AwayX + (dx * past), l, r);
                    ty = Clamp(f.AwayY + (dy * past), t, b);
                    jitter = 0;
                    double gx = tx - f.X, gy = ty - f.Y;
                    return k == 0 || (gx * gx) + (gy * gy) >= 40.0 * 40.0;
                }

                case Move.Centre:
                {
                    tx = ((l + r) / 2) + (((Route(f) * 2) - 1) * 150);
                    ty = ((t + b) / 2) + (((Route(f) * 2) - 1) * 150);
                    return true;
                }

                default:
                {
                    // A short arc (and a bee's way to a hover anywhere): mostly ahead, now and then turning back, more often
                    // bending the other way than the last leg (a meander rather than circles).
                    double off = Route(f) * s.ArcTurnMax * (Route(f) < s.MeanderChance ? -f.LastTurn : f.LastTurn);
                    if (Route(f) < s.TurnBackChance)
                    {
                        off = (off >= 0 ? 1 : -1) * Lerp(2.0, 2.7, Route(f));
                    }

                    dist = Lerp(s.ArcMin, s.ArcMax, Route(f));
                    dx = f.Dx;
                    dy = f.Dy;
                    Rotate(ref dx, ref dy, off);
                    tx = Clamp(f.X + (dx * dist), l, r);
                    ty = Clamp(f.Y + (dy * dist), t, b);
                    double gx = tx - f.X, gy = ty - f.Y;
                    return (gx * gx) + (gy * gy) >= 0.25 * s.ArcMin * s.ArcMin;
                }
            }
        }

        /// <summary>
        /// Lays the cubic from the flier's place on its tangent to (<paramref name="tx"/>, <paramref name="ty"/>), the arrival
        /// turned until the next leg has room ahead and the last arm shortened to stay inside, then samples it
        /// (<see cref="Sample"/>) and returns its quality. The first arm lies on the tangent: at a join it is the mirror of the
        /// last leg's last arm (its first control point the last one's mirror through the join, so the curve's derivative runs
        /// on unbroken), shortened if needed to stay inside and to at most 0.6 of the new chord (a longer one would overshoot a
        /// short leg's target). Only when that leg is not acceptable (an arm too short to turn on after a hover's tiny drift,
        /// say) is the arm drawn from the leg's own chord instead, still on the same tangent, whichever of the two is better
        /// kept. Mid-leg (a startle, a partner turning to a pair) and at the start there is no last arm to mirror.
        /// </summary>
        private double Shape(Flier f, double tx, double ty, double bx, double by, double jitter, double speed, double endSpeed)
        {
            ButterflyFlightSettings s = Settings;
            double x0 = f.X, y0 = f.Y, dx = f.Dx, dy = f.Dy;
            double cx = tx - x0, cy = ty - y0, chord = Math.Sqrt((cx * cx) + (cy * cy));
            if (chord < 1e-3)
            {
                tx = x0 + (dx * 1e-3);
                ty = y0 + (dy * 1e-3);
                cx = tx - x0;
                cy = ty - y0;
                chord = 1e-3;
            }

            double room = InFlight(x0, y0) ? Math.Max(0, RoomAhead(x0, y0, dx, dy) - Margin) : double.MaxValue;
            double arm = Math.Min(s.MaxArm, chord * s.ArmShare);
            double shortest = Math.Min(s.MinArm, chord * 0.45);
            double own = Math.Max(arm, shortest);
            if ((dx * cx) + (dy * cy) < 0)
            {
                own = Math.Max(own, Math.Min(s.UTurnArm, chord * 0.6));
            }

            own = Math.Min(own, room);
            if (!(f.ArmIn > 1e-6))
            {
                return Lay(f, own, tx, ty, bx, by, jitter, arm, shortest, speed, endSpeed);
            }

            double mirror = Math.Min(Math.Min(f.ArmIn, room), chord * MirrorChordShare);
            double q = Lay(f, mirror, tx, ty, bx, by, jitter, arm, shortest, speed, endSpeed);
            if (q >= 1 || Math.Abs(own - mirror) < 1e-9)
            {
                return q;
            }

            double qOwn = Lay(f, own, tx, ty, bx, by, jitter, arm, shortest, speed, endSpeed);
            return qOwn >= q ? qOwn : Lay(f, mirror, tx, ty, bx, by, jitter, arm, shortest, speed, endSpeed);
        }

        /// <summary>Lays the cubic of <see cref="Shape"/> with its first arm <paramref name="a1"/> and samples it.</summary>
        private double Lay(Flier f, double a1, double tx, double ty, double bx, double by, double jitter, double arm, double shortest, double speed, double endSpeed)
        {
            ButterflyFlightSettings s = Settings;
            double x0 = f.X, y0 = f.Y, dx = f.Dx, dy = f.Dy;
            double cx = tx - x0, cy = ty - y0, chord = Math.Sqrt((cx * cx) + (cy * cy));
            double x1 = x0 + (dx * a1), y1 = y0 + (dy * a1);
            double ex = bx, ey = by;
            if (ex == 0 && ey == 0)
            {
                ex = tx - x1;
                ey = ty - y1;
                double el = Math.Sqrt((ex * ex) + (ey * ey));
                if (el < 1e-6)
                {
                    ex = cx / chord;
                    ey = cy / chord;
                }
                else
                {
                    ex /= el;
                    ey /= el;
                }
            }

            Rotate(ref ex, ref ey, jitter);
            TurnTowardRoom(tx, ty, ref ex, ref ey, s.MinAhead, s.MinArm);
            double a2 = Math.Max(arm, shortest);
            a2 = Math.Min(a2, Math.Max(0, RoomAhead(tx, ty, -ex, -ey) - Margin));
            double x2 = tx - (ex * a2), y2 = ty - (ey * a2);
            f.P0x = x0;
            f.P0y = y0;
            f.P1x = x1;
            f.P1y = y1;
            f.P2x = x2;
            f.P2y = y2;
            f.P3x = tx;
            f.P3y = ty;
            f.Ex = ex;
            f.Ey = ey;
            f.ArmOut = a2;
            return Sample(f, speed, endSpeed);
        }

        /// <summary>
        /// Samples the leg's cubic into its arc-length table and its speed limits (a curve of radius r at no more than r times
        /// <see cref="ButterflyFlightSettings.TurnRateMax"/>, then braking ahead of the tight parts and the end). Returns its
        /// quality, 1 or more when it has no cusp, no turn faster than the heading can follow and no sudden brake at its start.
        /// </summary>
        private double Sample(Flier f, double speed, double endSpeed)
        {
            ButterflyFlightSettings s = Settings;
            double x0 = f.P0x, y0 = f.P0y, x1 = f.P1x, y1 = f.P1y, x2 = f.P2x, y2 = f.P2y, tx = f.P3x, ty = f.P3y;
            double minD = double.MaxValue, sum = 0, px = x0, py = y0;
            for (int i = 0; i <= Samples; i++)
            {
                double t = (double)i / Samples, mt = 1 - t;
                double qx = (mt * mt * mt * x0) + (3 * mt * mt * t * x1) + (3 * mt * t * t * x2) + (t * t * t * tx);
                double qy = (mt * mt * mt * y0) + (3 * mt * mt * t * y1) + (3 * mt * t * t * y2) + (t * t * t * ty);
                double d1x = 3 * ((mt * mt * (x1 - x0)) + (2 * mt * t * (x2 - x1)) + (t * t * (tx - x2)));
                double d1y = 3 * ((mt * mt * (y1 - y0)) + (2 * mt * t * (y2 - y1)) + (t * t * (ty - y2)));
                double d2x = 6 * ((mt * (x2 - (2 * x1) + x0)) + (t * (tx - (2 * x2) + x1)));
                double d2y = 6 * ((mt * (y2 - (2 * y1) + y0)) + (t * (ty - (2 * y2) + y1)));
                double sp = Math.Sqrt((d1x * d1x) + (d1y * d1y));
                if (i > 0 && i < Samples && sp < minD)
                {
                    minD = sp;
                }

                double kappa = sp > 1e-9 ? Math.Abs((d1x * d2y) - (d1y * d2x)) / (sp * sp * sp) : 1e9;
                if (i > 0)
                {
                    double gx = qx - px, gy = qy - py;
                    sum += Math.Sqrt((gx * gx) + (gy * gy));
                }

                f.S[i] = sum;
                f.K[i] = kappa;
                f.Cap[i] = kappa > 1e-12 ? Math.Max(s.MinSpeed, s.TurnRateMax / kappa) : 1e9;
                px = qx;
                py = qy;
            }

            f.Length = Math.Max(sum, 1e-6);
            f.Cap[Samples] = Math.Min(f.Cap[Samples], endSpeed);
            for (int i = Samples - 1; i >= 0; i--)
            {
                double ds = f.S[i + 1] - f.S[i];
                f.Cap[i] = Math.Min(f.Cap[i], Math.Sqrt((f.Cap[i + 1] * f.Cap[i + 1]) + (2 * s.Deceleration * ds)));
            }

            // The fastest the heading must turn where the curve is flown at its speed (only a curve tighter than the slowest
            // speed allows turns faster than TurnRateMax).
            double turning = 0;
            for (int i = 0; i <= Samples; i++)
            {
                turning = Math.Max(turning, Math.Min(speed, f.Cap[i]) * f.K[i]);
            }

            double quality = Math.Min(minD / (CuspShare * f.Length), s.TurnRateMax * TurnRateSlack / Math.Max(turning, 1e-9));
            double brake = 0.6 * Math.Min(f.Speed, speed);
            if (brake > 1)
            {
                quality = Math.Min(quality, f.Cap[0] / brake);
            }

            return quality;
        }

        private void Locate(Flier f, out int c, out double u)
        {
            double s = f.Along;
            c = f.Cursor;
            while (c < Samples - 1 && s > f.S[c + 1])
            {
                c++;
            }

            f.Cursor = c;
            double span = f.S[c + 1] - f.S[c];
            u = span > 1e-9 ? Clamp((s - f.S[c]) / span, 0, 1) : 0;
        }

        /// <summary>The flier's place and tangent at its arc length along the leg.</summary>
        private void Evaluate(Flier f)
        {
            Locate(f, out int c, out double u);
            double t = (c + u) / Samples, mt = 1 - t;
            f.X = (mt * mt * mt * f.P0x) + (3 * mt * mt * t * f.P1x) + (3 * mt * t * t * f.P2x) + (t * t * t * f.P3x);
            f.Y = (mt * mt * mt * f.P0y) + (3 * mt * mt * t * f.P1y) + (3 * mt * t * t * f.P2y) + (t * t * t * f.P3y);
            double dx = (mt * mt * (f.P1x - f.P0x)) + (2 * mt * t * (f.P2x - f.P1x)) + (t * t * (f.P3x - f.P2x));
            double dy = (mt * mt * (f.P1y - f.P0y)) + (2 * mt * t * (f.P2y - f.P1y)) + (t * t * (f.P3y - f.P2y));
            double len = Math.Sqrt((dx * dx) + (dy * dy));
            if (len > 1e-9)
            {
                f.Dx = dx / len;
                f.Dy = dy / len;
            }
        }

        // ---- The pose -----------------------------------------------------------------------------------------------

        /// <summary>Keeps the flier's drawn look as it is before a step: the pose is drawn between it and the step's.</summary>
        private void Keep(Flier f)
        {
            f.KeptX = f.X;
            f.KeptY = f.Y;
            f.KeptAngle = f.Angle;
            Look(f, out f.KeptLeft, out f.KeptRight, out f.KeptScale, out f.KeptWing);
        }

        /// <summary>The flier's drawn look at its last step: the wings' widths (a bee's are 1), the altitude's scale, a bee's swing.</summary>
        private void Look(Flier f, out double left, out double right, out double scale, out double wing)
        {
            ButterflyFlightSettings s = Settings;
            double mid = (s.AltitudeMin + (double)s.AltitudeMax) / 2, amp = (s.AltitudeMax - (double)s.AltitudeMin) / 2;
            scale = mid + (amp * Math.Sin(f.AltPhase));
            if (f.Bee)
            {
                left = 1;
                right = 1;
                wing = s.BeeWingSwingDegrees * Math.PI / 180 * Math.Sin(f.WingPhase);
                return;
            }

            double gs = Smooth(f.Open);
            double flap = s.WidthMid + (s.WidthAmp * Math.Cos(f.Phase));
            double l = flap * f.TurnL, r = flap * f.TurnR;
            left = l + ((1 - l) * gs);
            right = r + ((1 - r) * gs);
            wing = 0;
        }

        private void Refresh(int i)
        {
            Flier f = _fliers[i];
            ref ButterflyPose p = ref _poses[i];

            // Drawn between the look kept before the last step and the step's own, by the time carried past it.
            double a = Clamp(_carry / StepSeconds, 0, 1);
            Look(f, out double left, out double right, out double scale, out double wing);
            p.State = f.State;
            p.Leg = f.Leg;
            p.Legs = f.Legs;
            p.Angle = (float)Wrap(f.KeptAngle + (Wrap(f.Angle - f.KeptAngle) * a));
            p.Speed = (float)f.Speed;
            p.TurnRate = (float)f.TurnRate;
            p.Partner = f.PairWith;
            p.Scale = (float)Lerp(f.KeptScale, scale, a);
            p.LeftWidth = (float)Lerp(f.KeptLeft, left, a);
            p.RightWidth = (float)Lerp(f.KeptRight, right, a);
            bool flying = f.State == ButterflyState.Flying || f.State == ButterflyState.Entering;
            p.Hovering = flying && f.Leg == ButterflyLeg.Hover;
            p.InNet = false;
            if (f.Bee)
            {
                p.Gliding = false;
                p.FacingLeft = f.FacingLeft;
                p.WingAngle = (float)Lerp(f.KeptWing, wing, a);
                p.Angry = f.State == ButterflyState.Held || Now < f.AngryUntil;
            }
            else
            {
                p.Gliding = flying && f.Gliding;
                p.FacingLeft = false;
                p.WingAngle = 0f;
                p.Angry = false;
            }

            if (f.State == ButterflyState.Gone)
            {
                p.X = (float)f.ToX;
                p.Y = (float)f.ToY;
                p.Alpha = 0f;
                p.CatchScale = ButterflyNetThrow.Flight(1f).Size;
                p.Speed = 0f;
                return;
            }

            if (f.State == ButterflyState.Held)
            {
                HeldAt(f, Math.Min(Now - f.CatchStart, ButterflyNetThrow.BurstAt), out double hx, out double hy);
                p.X = (float)hx;
                p.Y = (float)hy;
                p.Angle = (float)f.HeadAngle;
                p.Alpha = 1f;
                p.CatchScale = 1f;
                p.InNet = true;
                p.Speed = 0f;
                return;
            }

            if (f.State == ButterflyState.Caught)
            {
                CaughtAt(f, ref p);
                p.Speed = 0f;
                return;
            }

            p.X = (float)Lerp(f.KeptX, f.X, a);
            p.Y = (float)Lerp(f.KeptY, f.Y, a);
            p.Alpha = 1f;
            p.CatchScale = 1f;
        }

        /// <summary>A caught flier's place, heading, size and opacity on the thrown net's timeline (<see cref="Capture"/>).</summary>
        private void CaughtAt(Flier f, ref ButterflyPose p)
        {
            float t = (float)(Now - f.CatchStart);
            float leave = ButterflyNetThrow.LeaveAt(f.CatchOrder);
            if (t < leave)
            {
                double share = ButterflyNetThrow.InNet(NetThrowKind.Caught, t);
                p.X = (float)(f.NetX + ((f.FromX - f.NetX) * share));
                p.Y = (float)(f.NetY + ((f.FromY - f.NetY) * share));
                p.Angle = (float)f.HeadAngle;
                p.Alpha = 1f;
                p.CatchScale = ButterflyNetThrow.InNetSize(t);
                p.InNet = true;
                return;
            }

            // Out of the closed net along the catch's arc, from its place in the net (its offset there fading along the way).
            (float way, float size, float alpha) = ButterflyNetThrow.Flight((t - leave) / ButterflyNetThrow.FlySeconds);
            double kept = ButterflyNetThrow.InNet(NetThrowKind.Caught, leave);
            double ox = (f.FromX - f.NetX) * kept, oy = (f.FromY - f.NetY) * kept;
            float nx = (float)f.NetX, ny = (float)f.NetY, tx = (float)f.ToX, ty = (float)f.ToY;
            (float cx, float cy) = ButterflyNetThrow.ArcControl(nx, ny, tx, ty, f.CatchOrder);
            (float ax, float ay) = ButterflyNetThrow.Arc(nx, ny, cx, cy, tx, ty, way);
            p.X = (float)(ax + (ox * (1 - way)));
            p.Y = (float)(ay + (oy * (1 - way)));
            p.Alpha = alpha;
            p.CatchScale = size;

            // Facing along the arc (its tangent by the way), turned there from the kept heading over the first moments.
            double vx = (2 * (1 - way) * (cx - nx)) + (2 * way * (tx - cx)) - ox;
            double vy = (2 * (1 - way) * (cy - ny)) + (2 * way * (ty - cy)) - oy;
            double heading = (vx * vx) + (vy * vy) > 1e-9 ? Math.Atan2(vx, -vy) : f.HeadAngle;
            double turn = Smooth(Clamp((t - leave) / CatchTurnSeconds, 0, 1));
            p.Angle = (float)Wrap(f.HeadAngle + (Wrap(heading - f.HeadAngle) * turn));
        }

        // ---- Helpers ------------------------------------------------------------------------------------------------

        private double SpeedScale(Flier f) => f.Bee ? Settings.BeeSpeedScale : 1.0;

        private double CalmSpeed(Flier f) => Lerp(Settings.CalmSpeedMin, Settings.CalmSpeedMax, Route(f)) * SpeedScale(f);

        private double CalmHz(Flier f) => Lerp(Settings.CalmHzMin, Settings.CalmHzMax, Route(f));

        private static double Route(Flier f) => Unit(ref f.RouteRng);

        private static double Rhythm(Flier f) => Unit(ref f.RhythmRng);

        private static uint Xorshift(ref uint state)
        {
            uint x = state;
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            state = x;
            return x;
        }

        private static double Unit(ref uint state) => (Xorshift(ref state) >> 8) * (1.0 / 16777216.0);

        private static int NextInt(ref uint state, int min, int max)
        {
            if (max <= min)
            {
                return min;
            }

            return Math.Min(max, min + (int)(Unit(ref state) * (max - min + 1)));
        }

        /// <summary>A stream's start from a seed and a salt (a hash, so near seeds fly apart; never zero, xorshift's dead state).</summary>
        private static uint Mix(uint seed, uint salt)
        {
            uint z = (seed * 0x9E3779B9u) + salt;
            z ^= z >> 16;
            z *= 0x85EBCA6Bu;
            z ^= z >> 13;
            z *= 0xC2B2AE35u;
            z ^= z >> 16;
            return z == 0 ? 0x6D2B79F5u : z;
        }

        private static bool InFlight(double x, double y) =>
            x >= ButterflyField.FlightLeft - 1e-6 && x <= ButterflyField.FlightRight + 1e-6 && y >= ButterflyField.FlightTop - 1e-6 && y <= ButterflyField.FlightBottom + 1e-6;

        /// <summary>How far from (x, y) along (dx, dy) the flight rectangle's edge is.</summary>
        private static double RoomAhead(double x, double y, double dx, double dy)
        {
            double t = double.MaxValue;
            if (dx > 1e-9)
            {
                t = Math.Min(t, (ButterflyField.FlightRight - x) / dx);
            }
            else if (dx < -1e-9)
            {
                t = Math.Min(t, (ButterflyField.FlightLeft - x) / dx);
            }

            if (dy > 1e-9)
            {
                t = Math.Min(t, (ButterflyField.FlightBottom - y) / dy);
            }
            else if (dy < -1e-9)
            {
                t = Math.Min(t, (ButterflyField.FlightTop - y) / dy);
            }

            return Math.Max(0, t);
        }

        /// <summary>Turns a leg's arrival toward the meadow's middle until it has room ahead (and behind, for its last arm).</summary>
        private static void TurnTowardRoom(double x, double y, ref double ex, ref double ey, double ahead, double behind)
        {
            double cx = ((ButterflyField.FlightLeft + ButterflyField.FlightRight) / 2) - x;
            double cy = ((ButterflyField.FlightTop + ButterflyField.FlightBottom) / 2) - y;
            for (int i = 0; i < 32; i++)
            {
                if (RoomAhead(x, y, ex, ey) >= ahead && RoomAhead(x, y, -ex, -ey) >= behind)
                {
                    return;
                }

                Rotate(ref ex, ref ey, ((ex * cy) - (ey * cx)) >= 0 ? 0.2 : -0.2);
            }
        }

        private static int NearestEdge(double x, double y)
        {
            double left = x - ButterflyField.FlightLeft, right = ButterflyField.FlightRight - x;
            double top = y - ButterflyField.FlightTop, bottom = ButterflyField.FlightBottom - y;
            double m = Math.Min(Math.Min(left, right), Math.Min(top, bottom));
            return m == left ? 0 : m == right ? 1 : m == top ? 2 : 3;
        }

        /// <summary>Turns (x, y) by <paramref name="a"/> radians: clockwise on the screen (y down), as the heading turns.</summary>
        private static void Rotate(ref double x, ref double y, double a)
        {
            double c = Math.Cos(a), s = Math.Sin(a);
            double nx = (x * c) - (y * s);
            y = (x * s) + (y * c);
            x = nx;
        }

        /// <summary>An angle into (−π, π].</summary>
        private static double Wrap(double a)
        {
            if (a > Math.PI || a <= -Math.PI)
            {
                a -= TwoPi * Math.Floor((a + Math.PI) / TwoPi);
                if (a <= -Math.PI)
                {
                    a += TwoPi;
                }
            }

            return a;
        }

        private static double Lerp(double a, double b, double t) => a + ((b - a) * t);

        private static double Clamp(double v, double min, double max) => v < min ? min : v > max ? max : v;

        private static double Smooth(double u) => u * u * (3 - (2 * u));

        /// <summary>One insect's flight: its random numbers, its leg and its table, its motion, its wings and its timers.</summary>
        private sealed class Flier
        {
            public readonly ButterflyInsect Insect;
            public readonly int Id;
            public readonly bool Bee;
            public readonly double[] S = new double[Samples + 1];
            public readonly double[] Cap = new double[Samples + 1];
            public readonly double[] K = new double[Samples + 1];
            public uint RouteRng;
            public uint RhythmRng;
            public ButterflyState State;

            /// <summary>The state a net took the flier over from (<see cref="Take"/>): an entering one enters again when let go.</summary>
            public ButterflyState HeldFrom;

            public double P0x, P0y, P1x, P1y, P2x, P2y, P3x, P3y, Ex, Ey;
            public double Length, Along;
            public int Cursor;
            public ButterflyLeg Leg;
            public int Legs;
            public double LegSpeed, LegHz;
            public bool HoverNext;
            public double Drift;
            public bool HasGoal;
            public double LastTurn = 1;

            /// <summary>The committed leg's arriving arm (the next leg's first arm mirrors it; 0 when there is none to mirror).</summary>
            public double ArmIn;

            /// <summary>The arriving arm of the leg last laid out (a candidate's, until one is committed).</summary>
            public double ArmOut;

            /// <summary>The drawn look kept before the last step (see <see cref="Keep"/>).</summary>
            public double KeptX, KeptY, KeptAngle, KeptLeft, KeptRight, KeptScale, KeptWing;
            public double GoalX, GoalY, GoalBx, GoalBy, GoalJitter, GoalSpeed, GoalHz, GoalEnd;
            public ButterflyLeg GoalLeg;

            public double X, Y, Dx, Dy, Speed, Angle, TurnRate;
            public double TurnL = 1, TurnR = 1;

            public double Phase, Hz, Open;
            public int Flaps, GlideAfter, BurstLeft;
            public bool Gliding, Pausing;
            public double GlideUntil, PauseUntil;
            public double AltPhase, AltPeriod;

            public double WingPhase;
            public bool FacingLeft;
            public double AngryUntil;

            public int PairWith = -1;
            public double PairUntil, PairCooldownUntil, PairX, PairY, OrbitAngle;
            public double StartleUntil, AwayX, AwayY;

            /// <summary>The chaos's own random numbers (so a meadow without chaos flies exactly the brief's flight), and a dart on.</summary>
            public uint ChaosRng;
            public bool Darting;

            /// <summary>A net's hold on it: when the net was thrown (game time), where it stood and faced then, the net's centre, its target, its place in the catch.</summary>
            public double CatchStart, FromX, FromY, HeadAngle, NetX, NetY, ToX, ToY;
            public int CatchOrder;

            public Flier(ButterflyInsect insect)
            {
                Insect = insect;
                Id = insect.Id;
                Bee = insect.Bee;
                RouteRng = Mix(insect.Seed, 0x632BE5ABu);
                RhythmRng = Mix(insect.Seed, 0x1B873593u);
                ChaosRng = Mix(insect.Seed, 0x9E3779B9u);
            }
        }
    }
}
