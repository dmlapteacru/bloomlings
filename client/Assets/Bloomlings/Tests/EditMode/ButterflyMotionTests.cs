using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Butterfly Catch's flight (the owner's A+ brief of 2026-12-19, its checklist): passes both ways and a U-turn through ±π
    /// without a side slip, a jerk or a full turn round; the flight rectangle kept, after a flight in too; the inner wing narrowed
    /// on a turn (read off the drawn heading) and the widths in range; no two butterflies flapping in step; glides open; the
    /// altitude in range; pairs that meet and part; a startle fleeing away, in a corner too; the net testing only the logical
    /// centre; the catch's animation on the thrown net's timeline and a net with a bee holding, then freeing its insects; a
    /// pause; 30, 60, 240 and uneven frames flying the same meadow, captures and frees too; odd settings never hanging it;
    /// nothing allocated.
    /// </summary>
    public class ButterflyMotionTests
    {
        private const float Frame = 1f / 60f;

        /// <summary>The owner's demo meadow (his <c>preview.html</c>; kind 6 a bee) and three more, fifteen in all.</summary>
        private static readonly (float X, float Y, int Kind)[] Places =
        {
            (153, 470, 0), (410, 537, 1), (695, 485, 2), (205, 729, 3), (642, 699, 6), (392, 836, 4), (619, 876, 5),
            (155, 1000, 1), (418, 1080, 3), (720, 1140, 4), (204, 1250, 5), (475, 1292, 6), (300, 640, 0), (560, 1000, 2),
            (760, 600, 6),
        };

        private static List<ButterflyInsect> Meadow(int count, uint salt = 1, bool bees = true)
        {
            var insects = new List<ButterflyInsect>();
            for (int i = 0; i < count; i++)
            {
                (float x, float y, int kind) = Places[i % Places.Length];
                bool bee = bees && kind == 6;
                var color = bee ? ButterflyColor.Orange : (ButterflyColor)(kind == 6 ? i % 6 : kind);
                insects.Add(new ButterflyInsect(i, bee, color, x, y, (salt * 7919u) + ((uint)i * 104729u) + 17u));
            }

            return insects;
        }

        private static List<ButterflyInsect> SixButterflies(uint salt = 3)
        {
            var insects = new List<ButterflyInsect>();
            for (int i = 0; i < 6; i++)
            {
                (float x, float y, _) = Places[i];
                insects.Add(new ButterflyInsect(i, false, (ButterflyColor)i, x, y, (salt * 7919u) + ((uint)i * 104729u) + 17u));
            }

            return insects;
        }

        private static double Wrap(double a) => Math.Atan2(Math.Sin(a), Math.Cos(a));

        private static bool InFlight(ButterflyPose p, float slack) =>
            p.X >= ButterflyField.FlightLeft - slack && p.X <= ButterflyField.FlightRight + slack
            && p.Y >= ButterflyField.FlightTop - slack && p.Y <= ButterflyField.FlightBottom + slack;

        [Test]
        public void TheSettings_HoldTheBriefsStartingValues_AndDefaultIsAFreshInstance()
        {
            ButterflyFlightSettings s = ButterflyFlightSettings.Default;
            Assert.That(ButterflyFlightSettings.Default, Is.Not.SameAs(s), "a new instance each time");
            Assert.That((s.CalmHzMin, s.CalmHzMax, s.FastHz), Is.EqualTo((1.8f, 2.4f, 3.4f)), "livelier than the brief's 1.5–2 and 3 Hz (the owner's word of 2026-12-20)");
            Assert.That((s.GlideMinSeconds, s.GlideMaxSeconds, s.GlideEaseSeconds), Is.EqualTo((0.3f, 0.7f, 0.12f)));
            Assert.That((s.HoverMinSeconds, s.HoverMaxSeconds, s.HeadingRate), Is.EqualTo((0.45f, 0.9f, 14f)));
            Assert.That((s.SoftTurnInner, s.SharpTurnInner, s.WidthMid, s.WidthAmp), Is.EqualTo((0.85f, 0.65f, 0.76f, 0.24f)));
            Assert.That((s.AltitudeMin, s.AltitudeMax, s.AltitudePeriodMin, s.AltitudePeriodMax), Is.EqualTo((0.92f, 1.05f, 4f, 7f)));
            Assert.That((s.BeeWingHz, s.BeeWingSwingDegrees, s.BeeAngrySeconds), Is.EqualTo((9f, 17f, 1.4f)));
            float across = ButterflyField.Width / ((s.CalmSpeedMin + s.CalmSpeedMax) / 2f);
            Assert.That(across, Is.InRange(3.2f, 4.6f), "a calm butterfly crosses the field's width in 3.2–4.6 s (livelier since 2026-12-20)");
        }

        [TestCase(false)]
        [TestCase(true)]
        public void EveryInsect_KeepsInsideTheFlightRectangle_ForThreeMinutes(bool enter)
        {
            var motion = new ButterflyMotion(Meadow(15), null, enter);
            int entering = 0;
            for (int frame = 0; frame < 3 * 60 * 60; frame++)
            {
                motion.Update(Frame);
                for (int i = 0; i < 15; i++)
                {
                    ButterflyPose p = motion.Pose(i);
                    if (enter && p.State == ButterflyState.Entering)
                    {
                        // Only the flight in may cross the side (and the plaque or the tray on its way).
                        entering++;
                        continue;
                    }

                    if (p.State != ButterflyState.Flying || !InFlight(p, 0.01f))
                    {
                        Assert.Fail("insect " + i + " " + p.State + " at " + p.X + ", " + p.Y + " (frame " + frame + "): never under the UI");
                    }
                }
            }

            Assert.That(entering > 0, Is.EqualTo(enter), "the flight in is skipped only while it lasts");
        }

        [Test]
        public void TheWidths_TheScale_AndTheBees_StayInTheirRanges()
        {
            var motion = new ButterflyMotion(Meadow(15));
            ButterflyFlightSettings s = motion.Settings;
            float low = (s.SharpTurnInner * (s.WidthMid - s.WidthAmp)) - 1e-3f;
            float swing = (float)(s.BeeWingSwingDegrees * Math.PI / 180) + 1e-4f;
            float minScale = 9f, maxScale = 0f;
            for (int frame = 0; frame < 120 * 60; frame++)
            {
                motion.Update(Frame);
                for (int i = 0; i < 15; i++)
                {
                    ButterflyPose p = motion.Pose(i);
                    Assert.That(p.Scale, Is.InRange(s.AltitudeMin - 1e-5f, s.AltitudeMax + 1e-5f));
                    minScale = Math.Min(minScale, p.Scale);
                    maxScale = Math.Max(maxScale, p.Scale);
                    Assert.That(p.Angle, Is.InRange(-(float)Math.PI - 1e-5f, (float)Math.PI + 1e-5f));
                    if (motion.Insects[i].Bee)
                    {
                        Assert.That((p.LeftWidth, p.RightWidth), Is.EqualTo((1f, 1f)));
                        Assert.That(Math.Abs(p.WingAngle), Is.LessThanOrEqualTo(swing));
                    }
                    else
                    {
                        Assert.That(p.LeftWidth, Is.InRange(low, 1f + 1e-6f));
                        Assert.That(p.RightWidth, Is.InRange(low, 1f + 1e-6f));
                        Assert.That(p.WingAngle, Is.EqualTo(0f));
                    }
                }
            }

            Assert.That(minScale, Is.LessThan(0.93f), "the altitude swells all the way down");
            Assert.That(maxScale, Is.GreaterThan(1.04f), "and up");
        }

        [Test]
        public void StartlesAnywhere_AndUnevenFrames_KeepTheFlightInsideAndSmooth()
        {
            double worstOut = 0, worstStep = 0, worstJump = 0;
            int startles = 0, moving = 0, aligned = 0;
            for (int salt = 1; salt <= 6; salt++)
            {
                var random = new Random(salt);
                var insects = new List<ButterflyInsect>();
                for (int i = 0; i < 15; i++)
                {
                    float x = (float)(random.NextDouble() * ButterflyField.Width), y = (float)(300 + (random.NextDouble() * 1200));
                    insects.Add(new ButterflyInsect(i, i % 5 == 4, (ButterflyColor)(i % 6), x, y, (uint)random.Next()));
                }

                var motion = new ButterflyMotion(insects);
                ButterflyPose[] last = Enumerable.Range(0, 15).Select(motion.Pose).ToArray();
                for (int frame = 0; frame < 40 * 60; frame++)
                {
                    if (random.NextDouble() < 0.02)
                    {
                        // A net with a bee lands anywhere round a butterfly, the edges and the corners too.
                        int id = random.Next(15);
                        ButterflyPose at = motion.Pose(id);
                        motion.Startle(id, at.X + (float)((random.NextDouble() * 200) - 100), at.Y + (float)((random.NextDouble() * 200) - 100));
                        startles++;
                    }

                    float dt = (float)(0.008 + (random.NextDouble() * 0.03));
                    motion.Update(dt);
                    for (int i = 0; i < 15; i++)
                    {
                        ButterflyPose p = motion.Pose(i);
                        worstOut = Math.Max(worstOut, Math.Max(Math.Max(ButterflyField.FlightLeft - p.X, p.X - ButterflyField.FlightRight), Math.Max(ButterflyField.FlightTop - p.Y, p.Y - ButterflyField.FlightBottom)));
                        worstStep = Math.Max(worstStep, Math.Abs(Wrap(p.Angle - last[i].Angle)) * Frame / dt);
                        worstJump = Math.Max(worstJump, Math.Max(Math.Abs(p.LeftWidth - last[i].LeftWidth), Math.Abs(p.RightWidth - last[i].RightWidth)) * Frame / dt);
                        double dx = p.X - last[i].X, dy = p.Y - last[i].Y;
                        if (Math.Sqrt((dx * dx) + (dy * dy)) / dt > 40)
                        {
                            moving++;
                            aligned += Math.Abs(Wrap(p.Angle - Math.Atan2(dx, -dy))) < 35 * Math.PI / 180 ? 1 : 0;
                        }

                        last[i] = p;
                    }
                }
            }

            Assert.That(startles, Is.GreaterThan(200));
            Assert.That(worstOut, Is.LessThanOrEqualTo(0.01), "inside the flight rectangle, fleeing from anywhere");
            Assert.That(worstStep, Is.LessThan(0.35), "no jerk in the heading (per 1/60 s)");
            Assert.That(worstJump, Is.LessThan(0.15), "no jump in the widths (per 1/60 s)");
            Assert.That(aligned, Is.GreaterThanOrEqualTo(0.95 * moving), "antennae forward after a re-plan mid-leg too: no side slip");
        }

        [Test]
        public void AStartle_FleesAwayFromTheNet_ForItsWholeWhile_EvenInACorner()
        {
            // A butterfly by a corner of the flight rectangle, the net landing on its meadow side: it flees away the whole time
            // it is startled (every leg a flight away, none a calm arc toward the middle and the net), then calms down.
            float[] xs = { ButterflyField.FlightLeft, ButterflyField.FlightRight };
            float[] ys = { ButterflyField.FlightTop, ButterflyField.FlightBottom };
            float midX = (ButterflyField.FlightLeft + ButterflyField.FlightRight) / 2, midY = (ButterflyField.FlightTop + ButterflyField.FlightBottom) / 2;
            int startles = 0, away = 0;
            double nearest = double.MaxValue;
            for (uint seed = 1; seed <= 30; seed++)
            {
                foreach (float cx in xs)
                {
                    foreach (float cy in ys)
                    {
                        var motion = new ButterflyMotion(new[] { new ButterflyInsect(0, false, ButterflyColor.Pink, cx, cy, seed) });
                        ButterflyFlightSettings s = motion.Settings;
                        for (int frame = 0; frame < 12; frame++)
                        {
                            motion.Update(Frame);
                        }

                        ButterflyPose at = motion.Pose(0);
                        double tx = midX - at.X, ty = midY - at.Y, tl = Math.Sqrt((tx * tx) + (ty * ty));
                        float netX = at.X + (float)(tx / tl * 70), netY = at.Y + (float)(ty / tl * 70);
                        motion.Startle(0, netX, netY);
                        startles++;
                        int frames = (int)(s.StartleSeconds / Frame);
                        for (int frame = 0; frame < frames; frame++)
                        {
                            motion.Update(Frame);
                            ButterflyPose p = motion.Pose(0);
                            Assert.That(p.Leg, Is.EqualTo(ButterflyLeg.Flee), "seed " + seed + " at " + cx + ", " + cy + ": fleeing while startled");
                        }

                        ButterflyPose end = motion.Pose(0);
                        double gone = Math.Sqrt(Math.Pow(end.X - netX, 2) + Math.Pow(end.Y - netY, 2));
                        nearest = Math.Min(nearest, gone);

                        // Startled 70 units from the net, it ends well over that (a corner first takes a turn round, then the edge).
                        away += gone > 120 ? 1 : 0;
                        for (int frame = 0; frame < 3 * 60; frame++)
                        {
                            motion.Update(Frame);
                        }

                        Assert.That(motion.Pose(0).Leg, Is.Not.EqualTo(ButterflyLeg.Flee), "calmed down");
                    }
                }
            }

            Assert.That(away, Is.EqualTo(startles), "well away from the net once the startle is over (nearest " + nearest + ")");
        }

        [TestCase(0f, 110f)]
        [TestCase(-5f, 110f)]
        [TestCase(18f, float.PositiveInfinity)]
        public void OddTurnSettings_NeverHangTheFlight(float minTurnRadius, float turnArcRadiusMax)
        {
            // A tuner may set the tightest turn to nothing or a turning arc's radius to anything while the meadow flies; the
            // search for a turning arc is bounded, so the flight goes on (startled into the corners, many targets lie behind).
            var settings = new ButterflyFlightSettings { MinTurnRadius = minTurnRadius, TurnArcRadiusMax = turnArcRadiusMax };
            Exception? error = null;
            int flying = 0;
            var thread = new System.Threading.Thread(() =>
            {
                try
                {
                    var motion = new ButterflyMotion(Meadow(15), settings);
                    var random = new Random(5);
                    for (int frame = 0; frame < 30 * 60; frame++)
                    {
                        if (frame % 20 == 0)
                        {
                            int id = random.Next(15);
                            ButterflyPose at = motion.Pose(id);
                            float toX = at.X < ButterflyField.Width / 2 ? 1 : -1, toY = at.Y < ButterflyField.Height / 2 ? 1 : -1;
                            motion.Startle(id, at.X + (toX * 60), at.Y + (toY * 60));
                        }

                        motion.Update(Frame);
                    }

                    flying = motion.Flying;
                }
                catch (Exception e)
                {
                    error = e;
                }
            })
            { IsBackground = true };
            thread.Start();
            Assert.That(thread.Join(TimeSpan.FromSeconds(60)), Is.True, "the flight never hangs");
            Assert.That(error, Is.Null);
            Assert.That(flying, Is.EqualTo(15));
        }

        [Test]
        public void LongPasses_CrossTheMeadow_BothWays_WithinAMinute()
        {
            var motion = new ButterflyMotion(Meadow(15));
            int[] legs = new int[15];
            float[] startX = new float[15];
            ButterflyLeg[] kinds = new ButterflyLeg[15];
            int rightward = 0, leftward = 0;
            for (int i = 0; i < 15; i++)
            {
                legs[i] = motion.Pose(i).Legs;
                startX[i] = motion.Pose(i).X;
                kinds[i] = motion.Pose(i).Leg;
            }

            for (int frame = 0; frame < 60 * 60; frame++)
            {
                motion.Update(Frame);
                for (int i = 0; i < 15; i++)
                {
                    ButterflyPose p = motion.Pose(i);
                    if (p.Legs == legs[i])
                    {
                        continue;
                    }

                    if (kinds[i] == ButterflyLeg.Pass)
                    {
                        float dx = p.X - startX[i];
                        rightward += dx > 300 ? 1 : 0;
                        leftward += dx < -300 ? 1 : 0;
                    }

                    legs[i] = p.Legs;
                    startX[i] = p.X;
                    kinds[i] = p.Leg;
                }
            }

            Assert.That(rightward, Is.GreaterThanOrEqualTo(3), "passes left to right");
            Assert.That(leftward, Is.GreaterThanOrEqualTo(3), "passes right to left");
        }

        [Test]
        public void AUTurnThroughPi_TurnsTheShortWay_WithoutAJerk()
        {
            // A butterfly flying in from the left heads right (π/2); startled from above on its right, it flees down and left:
            // clockwise through π, about half a turn, never a turn and a half.
            ButterflyMotion? motion = null;
            for (uint seed = 1; seed < 60 && motion == null; seed++)
            {
                var m = new ButterflyMotion(new[] { new ButterflyInsect(0, false, ButterflyColor.Blue, 700, 820, seed) }, null, enter: true);
                if (m.Pose(0).X < 0)
                {
                    motion = m;
                }
            }

            Assert.That(motion, Is.Not.Null, "some seed enters from the left");
            Assert.That(motion!.Pose(0).Angle, Is.EqualTo((float)(Math.PI / 2)), "the start's heading set at once, antennae forward");
            while (motion.Pose(0).X < 430)
            {
                motion.Update(Frame);
            }

            ButterflyPose start = motion.Pose(0);
            Assert.That(Math.Abs(Wrap(start.Angle - (Math.PI / 2))), Is.LessThan(0.6), "heading right before the turn");
            motion.Startle(0, start.X + 200, start.Y - 150);
            int legs = motion.Pose(0).Legs;
            Assert.That(motion.Pose(0).Leg, Is.EqualTo(ButterflyLeg.Flee));
            double total = 0, most = 0, biggestStep = 0;
            bool throughPi = false;
            float last = start.Angle;
            for (int frame = 0; frame < 90 && motion.Pose(0).Legs < legs + 2; frame++)
            {
                motion.Update(Frame);
                float angle = motion.Pose(0).Angle;
                double step = Wrap(angle - last);
                biggestStep = Math.Max(biggestStep, Math.Abs(step));
                total += step;
                most = Math.Max(most, Math.Abs(total));
                throughPi |= Math.Abs(angle) > 3.0;
                last = angle;
            }

            Assert.That(biggestStep, Is.LessThan(0.35), "no jerk between frames");
            Assert.That(throughPi, Is.True, "the turn passes ±π");
            Assert.That(total, Is.InRange(1.6, 3.8), "clockwise, about half a turn");
            Assert.That(most, Is.LessThan(1.3 * Math.PI), "never a full turn round");
        }

        [Test]
        public void TheHeading_FollowsTheFlight_WithoutSideSlip()
        {
            var motion = new ButterflyMotion(Meadow(15));
            var last = new ButterflyPose[15];
            for (int i = 0; i < 15; i++)
            {
                last[i] = motion.Pose(i);
            }

            int moving = 0, aligned = 0;
            double biggestStep = 0;
            for (int frame = 0; frame < 90 * 60; frame++)
            {
                motion.Update(Frame);
                for (int i = 0; i < 15; i++)
                {
                    ButterflyPose p = motion.Pose(i);
                    double dx = p.X - last[i].X, dy = p.Y - last[i].Y;
                    biggestStep = Math.Max(biggestStep, Math.Abs(Wrap(p.Angle - last[i].Angle)));
                    if (Math.Sqrt((dx * dx) + (dy * dy)) / Frame > 40)
                    {
                        moving++;
                        if (Math.Abs(Wrap(p.Angle - Math.Atan2(dx, -dy))) < 35 * Math.PI / 180)
                        {
                            aligned++;
                        }
                    }

                    last[i] = p;
                }
            }

            Assert.That(moving, Is.GreaterThan(15 * 60 * 60), "they fly most of the time");
            Assert.That(aligned, Is.GreaterThanOrEqualTo(0.95 * moving), "antennae forward, no side slip");
            Assert.That(biggestStep, Is.LessThan(0.35), "no jerk anywhere");
        }

        [Test]
        public void TheInnerWing_NarrowsOnATurn_AndBothComeBackOnAStraight()
        {
            // The turn is read off the drawn heading itself (delta > 0: the angle growing, clockwise on the screen with y down),
            // never off the flight's own idea of it, so a turn's sign mixed up anywhere would narrow the wrong wing and fail here.
            var motion = new ButterflyMotion(SixButterflies());
            float soft = motion.Settings.SoftTurnRate, straightRate = motion.Settings.StraightTurnRate;
            var turning = new int[6];
            var straight = new int[6];
            var open = new int[6];
            var last = new ButterflyPose[6];
            for (int i = 0; i < 6; i++)
            {
                last[i] = motion.Pose(i);
            }

            int clockwise = 0, counter = 0, straights = 0, agreeing = 0, signed = 0;
            for (int frame = 0; frame < 120 * 60; frame++)
            {
                motion.Update(Frame);
                for (int i = 0; i < 6; i++)
                {
                    ButterflyPose p = motion.Pose(i);
                    double d = Wrap(p.Angle - last[i].Angle) / Frame;
                    last[i] = p;
                    turning[i] = d > soft ? Math.Max(1, turning[i] + 1) : d < -soft ? Math.Min(-1, turning[i] - 1) : 0;
                    straight[i] = Math.Abs(d) < straightRate && p.Speed > 20 ? straight[i] + 1 : 0;

                    // The wings held open (a glide, a hover's pause) and the few frames they take to close again are no flap.
                    open[i] = p.Gliding || p.Hovering ? 12 : Math.Max(0, open[i] - 1);
                    if (Math.Abs(d) > soft)
                    {
                        signed++;
                        agreeing += Math.Sign(p.TurnRate) == Math.Sign(d) ? 1 : 0;
                    }

                    if (open[i] > 0)
                    {
                        continue;
                    }

                    if (turning[i] >= 15)
                    {
                        clockwise++;
                        Assert.That(p.RightWidth, Is.LessThan(p.LeftWidth), "the heading turning clockwise (delta > 0): the right wing is the inner one");
                    }
                    else if (turning[i] <= -15)
                    {
                        counter++;
                        Assert.That(p.LeftWidth, Is.LessThan(p.RightWidth), "the heading turning anticlockwise: the left wing is the inner one");
                    }
                    else if (straight[i] >= 36)
                    {
                        straights++;
                        Assert.That(p.LeftWidth, Is.EqualTo(p.RightWidth).Within(0.01f), "both wings alike on a straight");
                    }
                }
            }

            Assert.That(clockwise, Is.GreaterThan(100));
            Assert.That(counter, Is.GreaterThan(100));
            Assert.That(straights, Is.GreaterThan(100));
            Assert.That(agreeing, Is.GreaterThanOrEqualTo(0.98 * signed), "the pose's TurnRate has the drawn heading's sign");
        }

        [Test]
        public void NoTwoButterflies_FlapInStep()
        {
            var motion = new ButterflyMotion(SixButterflies());
            for (int frame = 0; frame < 120; frame++)
            {
                motion.Update(Frame);
            }

            var widths = new double[6][];
            for (int i = 0; i < 6; i++)
            {
                widths[i] = new double[600];
            }

            for (int frame = 0; frame < 600; frame++)
            {
                motion.Update(Frame);
                for (int i = 0; i < 6; i++)
                {
                    widths[i][frame] = motion.Pose(i).LeftWidth;
                }
            }

            for (int a = 0; a < 6; a++)
            {
                for (int b = a + 1; b < 6; b++)
                {
                    double ma = widths[a].Average(), mb = widths[b].Average(), sab = 0, saa = 0, sbb = 0;
                    for (int k = 0; k < 600; k++)
                    {
                        sab += (widths[a][k] - ma) * (widths[b][k] - mb);
                        saa += (widths[a][k] - ma) * (widths[a][k] - ma);
                        sbb += (widths[b][k] - mb) * (widths[b][k] - mb);
                    }

                    double correlation = sab / Math.Sqrt(saa * sbb);
                    Assert.That(correlation, Is.LessThan(0.9), "butterflies " + a + " and " + b);
                }
            }
        }

        [Test]
        public void AGlide_HoldsTheWingsOpen_AndTheWidthsNeverJump()
        {
            var motion = new ButterflyMotion(SixButterflies());
            int held = 0;
            var gliding = new int[6];
            var last = new ButterflyPose[6];
            for (int i = 0; i < 6; i++)
            {
                last[i] = motion.Pose(i);
            }

            double jump = 0;
            int eased = (int)Math.Ceiling(motion.Settings.GlideEaseSeconds / Frame) + 1;
            for (int frame = 0; frame < 120 * 60; frame++)
            {
                motion.Update(Frame);
                for (int i = 0; i < 6; i++)
                {
                    ButterflyPose p = motion.Pose(i);
                    gliding[i] = p.Gliding ? gliding[i] + 1 : 0;
                    if (gliding[i] > eased)
                    {
                        held++;
                        Assert.That(p.LeftWidth, Is.EqualTo(1f).Within(1e-5f), "the wings open in a glide");
                        Assert.That(p.RightWidth, Is.EqualTo(1f).Within(1e-5f));
                        Assert.That(p.Speed, Is.GreaterThan(30f), "still flying forward");
                    }

                    jump = Math.Max(jump, Math.Max(Math.Abs(p.LeftWidth - last[i].LeftWidth), Math.Abs(p.RightWidth - last[i].RightWidth)));
                    last[i] = p;
                }
            }

            Assert.That(held, Is.GreaterThan(200), "glides happen");
            Assert.That(jump, Is.LessThan(0.15), "no jump in the widths between frames");
        }

        [Test]
        public void AHover_ByAnEdge_AlternatesBurstsWithPauses()
        {
            var motion = new ButterflyMotion(SixButterflies());
            ButterflyFlightSettings s = motion.Settings;
            float edge = s.HoverInset + 30f;
            int hovers = 0, open = 0, flapping = 0;
            var was = new bool[6];
            var lasted = new int[6];
            double shortest = double.MaxValue, longest = 0;
            for (int frame = 0; frame < 120 * 60; frame++)
            {
                motion.Update(Frame);
                for (int i = 0; i < 6; i++)
                {
                    ButterflyPose p = motion.Pose(i);
                    lasted[i] = p.Hovering ? lasted[i] + 1 : lasted[i];
                    if (!p.Hovering && was[i])
                    {
                        shortest = Math.Min(shortest, lasted[i] * Frame);
                        longest = Math.Max(longest, lasted[i] * Frame);
                        lasted[i] = 0;
                    }

                    if (p.Hovering && !was[i])
                    {
                        hovers++;
                        float near = Math.Min(Math.Min(p.X - ButterflyField.FlightLeft, ButterflyField.FlightRight - p.X), Math.Min(p.Y - ButterflyField.FlightTop, ButterflyField.FlightBottom - p.Y));
                        Assert.That(near, Is.LessThan(edge), "a butterfly hovers by an edge");
                    }

                    if (p.Hovering)
                    {
                        Assert.That(p.Speed, Is.LessThan(60f), "nearly still");
                        open += p.LeftWidth > 0.995f && p.RightWidth > 0.995f ? 1 : 0;
                        flapping += p.LeftWidth < 0.8f ? 1 : 0;
                    }

                    was[i] = p.Hovering;
                }
            }

            Assert.That(hovers, Is.GreaterThan(5));
            Assert.That(shortest, Is.GreaterThanOrEqualTo(s.HoverMinSeconds - 0.05), "each hover lasts its 0.5-1.5 s");
            Assert.That(longest, Is.LessThanOrEqualTo(s.HoverMaxSeconds + 0.1), "each hover lasts its 0.5-1.5 s");
            Assert.That(open, Is.GreaterThan(20), "pauses with the wings held open");
            Assert.That(flapping, Is.GreaterThan(20), "bursts of flaps");
        }

        [Test]
        public void TheNet_TestsOnlyTheLogicalCentre_AndNeverACaughtInsect()
        {
            var motion = new ButterflyMotion(Meadow(15));
            var hits = new List<int>(32);
            var thrown = new List<int>(32);
            var shapes = (NetShape[])Enum.GetValues(typeof(NetShape));
            int found = 0;
            for (int frame = 0; frame < 30 * 60; frame++)
            {
                motion.Update(Frame);
                if (frame == 600)
                {
                    motion.Capture(3, 400, 800, 450, 280);
                }

                if (frame % 7 != 0)
                {
                    continue;
                }

                foreach (NetShape shape in shapes)
                {
                    for (float x = 120; x < 800; x += 170)
                    {
                        for (float y = 450; y < 1300; y += 170)
                        {
                            var expected = new List<int>();
                            for (int i = 0; i < 15; i++)
                            {
                                ButterflyPose p = motion.Pose(i);
                                if (p.State == ButterflyState.Flying && ButterflyNets.Contains(shape, p.X - x, p.Y - y))
                                {
                                    expected.Add(i);
                                }
                            }

                            Assert.That(motion.Contains(shape, x, y, hits), Is.EqualTo(expected.Count));
                            Assert.That(hits, Is.EqualTo(expected));
                            ButterflyPose before = motion.Pose(0);
                            Assert.That(motion.Throw(shape, x, y, thrown), Is.EqualTo(expected.Count));
                            Assert.That(thrown, Is.EqualTo(expected), "the release fixes the same catch");
                            Assert.That(motion.Pose(0), Is.EqualTo(before), "a throw changes nothing by itself");
                            if (frame > 600)
                            {
                                Assert.That(hits, Does.Not.Contain(3), "a caught or gone insect is never hit");
                            }

                            found += expected.Count;
                        }
                    }
                }
            }

            Assert.That(found, Is.GreaterThan(1000), "the nets catch plenty");
        }

        /// <summary>Where the net's timeline puts a caught butterfly <paramref name="t"/> seconds after its capture (the contract).</summary>
        private static (double X, double Y, bool InNet, double Scale, double Alpha) Expected(
            float fromX, float fromY, float netX, float netY, float toX, float toY, int order, double t)
        {
            float leave = ButterflyNetThrow.LeaveAt(order);
            if (t < leave)
            {
                double share = ButterflyNetThrow.InNet(NetThrowKind.Caught, (float)t);
                return (netX + ((fromX - netX) * share), netY + ((fromY - netY) * share), true, ButterflyNetThrow.InNetSize((float)t), 1);
            }

            (float way, float size, float alpha) = ButterflyNetThrow.Flight((float)((t - leave) / ButterflyNetThrow.FlySeconds));
            double kept = ButterflyNetThrow.InNet(NetThrowKind.Caught, leave);
            (float cx, float cy) = ButterflyNetThrow.ArcControl(netX, netY, toX, toY, order);
            (float ax, float ay) = ButterflyNetThrow.Arc(netX, netY, cx, cy, toX, toY, way);
            return (ax + ((fromX - netX) * kept * (1 - way)), ay + ((fromY - netY) * kept * (1 - way)), false, size, alpha);
        }

        [TestCase(0)]
        [TestCase(2)]
        public void ACapture_FollowsTheNetsTimeline_SnappedShut_ThenOutAlongItsArc_ThenIsGone(int order)
        {
            var motion = new ButterflyMotion(SixButterflies());
            for (int frame = 0; frame < 60; frame++)
            {
                motion.Update(Frame);
            }

            ButterflyPose at = motion.Pose(2);
            float netX = at.X + 30, netY = at.Y - 20;
            const float ToX = 449, ToY = 120;
            motion.Capture(2, netX, netY, ToX, ToY, order);
            ButterflyPose taken = motion.Pose(2);
            Assert.That(taken.State, Is.EqualTo(ButterflyState.Caught));
            Assert.That(taken.InNet, Is.True, "under the net");
            Assert.That((taken.X, taken.Y), Is.EqualTo((at.X, at.Y)), "taken over where it was");
            Assert.That((taken.CatchScale, taken.Alpha, taken.Angle), Is.EqualTo((1f, 1f, at.Angle)));
            Assert.That(motion.AnyCaught, Is.True);
            Assert.That(motion.AnyHeld, Is.False);
            Assert.That(motion.Flying, Is.EqualTo(5));
            var hits = new List<int>(8);
            motion.Contains(NetShape.Circle, at.X, at.Y, hits);
            Assert.That(hits, Does.Not.Contain(2), "never hit again");

            float leave = ButterflyNetThrow.LeaveAt(order), arrive = ButterflyNetThrow.ArriveAt(order);
            double t = 0;
            float minLeft = 1, maxLeft = 0;
            bool sawFlight = false, checkedHeading = false;
            void Go(float dt)
            {
                ButterflyPose before = motion.Pose(2);
                motion.Update(dt);
                t += dt;
                ButterflyPose p = motion.Pose(2);
                if (t < arrive - 1e-4)
                {
                    Assert.That(p.State, Is.EqualTo(ButterflyState.Caught), "caught at " + t);
                    var e = Expected(at.X, at.Y, netX, netY, ToX, ToY, order, t);
                    Assert.That(p.InNet, Is.EqualTo(e.InNet), "under the net until it leaves it, at " + t);
                    Assert.That(p.X, Is.EqualTo(e.X).Within(0.05), "x at " + t);
                    Assert.That(p.Y, Is.EqualTo(e.Y).Within(0.05), "y at " + t);
                    Assert.That(p.CatchScale, Is.EqualTo(e.Scale).Within(1e-4), "size at " + t);
                    Assert.That(p.Alpha, Is.EqualTo(e.Alpha).Within(1e-4), "opacity at " + t);
                    if (p.InNet)
                    {
                        Assert.That(p.Angle, Is.EqualTo(at.Angle), "the heading kept in the net");
                    }
                    else if (!sawFlight)
                    {
                        sawFlight = true;
                        Assert.That(before.InNet, Is.True);
                        Assert.That(t - dt, Is.LessThan(leave + 1e-5), "the flag flips at LeaveAt");
                        Assert.That(Wrap(p.Angle - at.Angle), Is.LessThan(0.6), "turning from the kept heading, no snap");
                    }

                    if (t < 0.2)
                    {
                        minLeft = Math.Min(minLeft, p.LeftWidth);
                        maxLeft = Math.Max(maxLeft, p.LeftWidth);
                    }

                    if (!checkedHeading && t > leave + ((arrive - leave) * 0.5))
                    {
                        // The heading along the arc's tangent: the way the next instant moves it.
                        checkedHeading = true;
                        motion.Update(1e-3f);
                        t += 1e-3f;
                        ButterflyPose q = motion.Pose(2);
                        double along = Math.Atan2(q.X - p.X, -(q.Y - p.Y));
                        Assert.That(Math.Abs(Wrap(q.Angle - along)), Is.LessThan(0.05), "facing along the arc");
                        Assert.That(q.LeftWidth, Is.InRange(0.5f, 1f));
                    }
                }
                else if (t >= arrive + 1e-4)
                {
                    Assert.That(p.State, Is.EqualTo(ButterflyState.Gone), "gone once it arrived, within a frame (" + t + ")");
                }
            }

            // Frames of 1/60 s, with one split exactly round LeaveAt for the arc's start.
            while (t + Frame < leave - 1e-4)
            {
                Go(Frame);
            }

            Go((float)(leave - 1e-4 - t));
            ButterflyPose lastIn = motion.Pose(2);
            Assert.That(lastIn.InNet, Is.True);
            Go(2e-4f);
            ButterflyPose firstOut = motion.Pose(2);
            Assert.That(firstOut.InNet, Is.False);
            Assert.That(Math.Sqrt(Math.Pow(firstOut.X - lastIn.X, 2) + Math.Pow(firstOut.Y - lastIn.Y, 2)), Is.LessThan(0.5), "the arc starts where it stood in the net");
            double inNetAtLeave = ButterflyNetThrow.InNet(NetThrowKind.Caught, leave);
            Assert.That(firstOut.X, Is.EqualTo(netX + ((at.X - netX) * inNetAtLeave)).Within(0.5));
            Assert.That(firstOut.Y, Is.EqualTo(netY + ((at.Y - netY) * inNetAtLeave)).Within(0.5));
            while (t < arrive - Frame - 1e-4)
            {
                Go(Frame);
            }

            ButterflyPose last = motion.Pose(2);
            Assert.That(last.State, Is.EqualTo(ButterflyState.Caught));
            Assert.That(Math.Sqrt(Math.Pow(last.X - ToX, 2) + Math.Pow(last.Y - ToY, 2)), Is.LessThan(25), "nearly at the bar a frame before");
            Go(Frame);
            ButterflyPose gone = motion.Pose(2);
            Assert.That(gone.State, Is.EqualTo(ButterflyState.Gone), "gone at ArriveAt, within one frame");
            Assert.That((gone.X, gone.Y, gone.Alpha, gone.InNet), Is.EqualTo((ToX, ToY, 0f, false)), "at its target, faded");
            Assert.That(sawFlight && checkedHeading, Is.True);
            Assert.That(maxLeft - minLeft, Is.GreaterThan(0.15f), "the wings struggle in the net");
            Assert.That(motion.AnyCaught, Is.False);
            Assert.That(motion.Flying, Is.EqualTo(5));
            motion.Capture(2, 0, 0, 0, 0);
            motion.Free(2, 0, 0);
            motion.Startle(2, 0, 0);
            motion.Update(1f);
            Assert.That(motion.Pose(2).State, Is.EqualTo(ButterflyState.Gone), "gone for good");
        }

        [TestCase(false)]
        [TestCase(true)]
        public void AFreedInsect_IsHeldUnderTheNet_UntilItBursts_ThenFleesOrFliesOnAngry(bool bee)
        {
            var motion = new ButterflyMotion(Meadow(15));
            int id = bee ? 4 : 1;
            Assert.That(motion.Insects[id].Bee, Is.EqualTo(bee));
            const float Inside = 60;
            int warm = 0;
            ButterflyPose from;
            do
            {
                motion.Update(Frame);
                from = motion.Pose(id);
            }
            while (++warm < 20 * 60 && (warm < 120 || from.State != ButterflyState.Flying || from.X < ButterflyField.FlightLeft + Inside
                || from.X > ButterflyField.FlightRight - Inside || from.Y < ButterflyField.FlightTop + Inside || from.Y > ButterflyField.FlightBottom - Inside));
            Assert.That(warm, Is.LessThan(20 * 60), "flying well inside the meadow");

            // The net's centre 40 units toward the meadow's middle.
            double mx = ((ButterflyField.FlightLeft + ButterflyField.FlightRight) / 2) - from.X;
            double my = ((ButterflyField.FlightTop + ButterflyField.FlightBottom) / 2) - from.Y;
            double ml = Math.Max(1, Math.Sqrt((mx * mx) + (my * my)));
            float netX = from.X + (float)(40 * mx / ml), netY = from.Y + (float)(40 * my / ml);
            motion.Free(id, netX, netY);
            ButterflyPose held = motion.Pose(id);
            Assert.That(held.State, Is.EqualTo(ButterflyState.Held));
            Assert.That(held.InNet, Is.True);
            Assert.That((held.X, held.Y), Is.EqualTo((from.X, from.Y)), "held where it was");
            Assert.That(motion.AnyHeld, Is.True);
            Assert.That(motion.AnyCaught, Is.False);
            Assert.That(motion.Flying, Is.EqualTo(14));
            var hits = new List<int>(16);
            double t = 0;
            float minLeft = 1, maxLeft = 0;
            ButterflyPose lastHeld = held;
            while (t + Frame < ButterflyNetThrow.BurstAt - 1e-4)
            {
                motion.Update(Frame);
                t += Frame;
                ButterflyPose p = motion.Pose(id);
                Assert.That(p.State, Is.EqualTo(ButterflyState.Held), "held at " + t);
                Assert.That(p.InNet, Is.True);
                double share = ButterflyNetThrow.InNet(NetThrowKind.Freed, (float)t);
                Assert.That(p.X, Is.EqualTo(netX + ((from.X - netX) * share)).Within(0.05), "held at the contract's place at " + t);
                Assert.That(p.Y, Is.EqualTo(netY + ((from.Y - netY) * share)).Within(0.05));
                Assert.That(p.Angle, Is.EqualTo(from.Angle), "its heading kept");
                Assert.That(p.Speed, Is.EqualTo(0f));
                Assert.That(motion.Contains(NetShape.Circle, p.X, p.Y, hits), Is.GreaterThanOrEqualTo(0));
                Assert.That(hits, Does.Not.Contain(id), "never hit while held");
                motion.Throw(NetShape.Square, p.X, p.Y, hits);
                Assert.That(hits, Does.Not.Contain(id));
                if (bee)
                {
                    Assert.That(p.Angry, Is.True, "an angry bee in the net");
                }
                else if (t < 0.2)
                {
                    minLeft = Math.Min(minLeft, p.LeftWidth);
                    maxLeft = Math.Max(maxLeft, p.LeftWidth);
                }

                lastHeld = p;
            }

            if (!bee)
            {
                Assert.That(maxLeft - minLeft, Is.GreaterThan(0.15f), "the wings struggle");
            }

            double heldDistance = Math.Sqrt(Math.Pow(lastHeld.X - netX, 2) + Math.Pow(lastHeld.Y - netY, 2));
            float fastest = 0;
            bool fled = false;
            ButterflyPose firstFree = default;
            for (int frame = 0; frame < 60; frame++)
            {
                motion.Update(Frame);
                t += Frame;
                ButterflyPose p = motion.Pose(id);
                if (t < ButterflyNetThrow.BurstAt + (2 * Frame))
                {
                    continue;
                }

                if (firstFree.State != ButterflyState.Flying)
                {
                    firstFree = p;
                    Assert.That(p.InNet, Is.False);
                    Assert.That(Math.Sqrt(Math.Pow(p.X - lastHeld.X, 2) + Math.Pow(p.Y - lastHeld.Y, 2)), Is.LessThan(5), "no jump at the burst");
                }

                Assert.That(p.State, Is.EqualTo(ButterflyState.Flying), "free at " + t);
                fastest = Math.Max(fastest, p.Speed);
                fled |= p.Leg == ButterflyLeg.Flee;
                if (bee)
                {
                    Assert.That(p.Angry, Is.True, "flying on angry");
                    Assert.That(p.Leg, Is.Not.EqualTo(ButterflyLeg.Flee));
                }
            }

            ButterflyPose after = motion.Pose(id);
            double distance = Math.Sqrt(Math.Pow(after.X - netX, 2) + Math.Pow(after.Y - netY, 2));
            Assert.That(firstFree.State, Is.EqualTo(ButterflyState.Flying));
            Assert.That(Math.Sqrt(Math.Pow(after.X - lastHeld.X, 2) + Math.Pow(after.Y - lastHeld.Y, 2)), Is.GreaterThan(40), "flying again");
            Assert.That(motion.AnyHeld, Is.False);
            Assert.That(motion.Flying, Is.EqualTo(15));
            if (bee)
            {
                motion.Update(motion.Settings.BeeAngrySeconds);
                Assert.That(motion.Pose(id).Angry, Is.False, "it calms down");
            }
            else
            {
                Assert.That(fled, Is.True, "a butterfly flees");
                Assert.That(fastest, Is.GreaterThan(motion.Settings.CalmSpeedMax), "fast");
                Assert.That(distance, Is.GreaterThan(heldDistance + 80), "away from the net");
            }
        }

        // An insect under a bee's net by the field's side: (a) one still entering, inside the field but outside the flight
        // rectangle, the net 30 units toward the meadow; (b) one flying within 20 units of the rectangle's side, the net at the
        // field's side, so its held place at the burst lies outside the rectangle. Held exactly at the contract's place (never
        // eased in from under its mesh), then free and back in the meadow; also startled while still held.
        [TestCase(false, false, false)]
        [TestCase(false, true, false)]
        [TestCase(false, false, true)]
        [TestCase(true, false, false)]
        [TestCase(true, true, false)]
        [TestCase(true, false, true)]
        public void AnInsectFreedByTheFieldsSide_IsHeldAtTheContractsPlace_ThenComesBackIntoTheMeadow(bool edge, bool bee, bool startle)
        {
            // A hover by the edge stops 8 units in, so a flier soon comes within 20 units of a side.
            var motion = new ButterflyMotion(Meadow(15), edge ? new ButterflyFlightSettings { HoverInset = 8 } : null, enter: !edge);
            int id = -1;
            ButterflyPose from = default;
            for (int frame = 0; frame < 180 * 60 && id < 0; frame++)
            {
                motion.Update(Frame);
                for (int i = 0; i < motion.Insects.Count && id < 0; i++)
                {
                    ButterflyPose p = motion.Pose(i);
                    bool wanted = edge
                        ? p.State == ButterflyState.Flying && p.Y > ButterflyField.FlightTop + 60 && p.Y < ButterflyField.FlightBottom - 60
                            && (p.X - ButterflyField.FlightLeft < 20 || ButterflyField.FlightRight - p.X < 20)
                        : p.State == ButterflyState.Entering && p.X >= 0 && p.X <= ButterflyField.Width
                            && (p.X < ButterflyField.FlightLeft - 30 || p.X > ButterflyField.FlightRight + 30);
                    if (wanted && motion.Insects[i].Bee == bee)
                    {
                        id = i;
                        from = p;
                    }
                }
            }

            Assert.That(id, Is.GreaterThanOrEqualTo(0), "an insect by the side");
            bool left = from.X < ButterflyField.Width / 2;
            float netX = edge ? (left ? 0f : ButterflyField.Width) : from.X + (left ? 30f : -30f), netY = from.Y;
            Assert.That(ButterflyField.InThrowArea(netX, netY), Is.True, "a net the player can throw");
            var hits = new List<int>(16);
            if (!edge)
            {
                Assert.That(motion.Contains(NetShape.Circle, netX, netY, hits), Is.GreaterThan(0));
                Assert.That(hits, Does.Contain(id), "the net does hit it");
            }

            motion.Free(id, netX, netY);
            ButterflyPose last = motion.Pose(id);
            Assert.That((last.X, last.Y, last.State), Is.EqualTo((from.X, from.Y, ButterflyState.Held)));
            double t = 0;
            float stopAt = startle ? ButterflyNetThrow.BurstAt - 0.1f : ButterflyNetThrow.BurstAt;
            while (t + Frame < stopAt - 1e-4)
            {
                motion.Update(Frame);
                t += Frame;
                ButterflyPose p = motion.Pose(id);
                Assert.That(p.State, Is.EqualTo(ButterflyState.Held), "held at " + t);
                Assert.That(p.InNet, Is.True);
                double share = ButterflyNetThrow.InNet(NetThrowKind.Freed, (float)t);
                Assert.That(p.X, Is.EqualTo(netX + ((from.X - netX) * share)).Within(0.05), "held at the contract's place at " + t);
                Assert.That(p.Y, Is.EqualTo(netY + ((from.Y - netY) * share)).Within(0.05));
                motion.Contains(NetShape.Circle, p.X, p.Y, hits);
                Assert.That(hits, Does.Not.Contain(id), "never hit while held");
                last = p;
            }

            if (!startle)
            {
                double atBurst = netX + ((from.X - netX) * ButterflyNetThrow.InNet(NetThrowKind.Freed, ButterflyNetThrow.BurstAt));
                Assert.That(atBurst < ButterflyField.FlightLeft || atBurst > ButterflyField.FlightRight, Is.True, "held outside the flight rectangle at the burst");
            }
            else
            {
                motion.Startle(id, netX, netY);
                ButterflyPose s = motion.Pose(id);
                Assert.That((s.State, s.InNet), Is.EqualTo((InFlight(s, 0) ? ButterflyState.Flying : ButterflyState.Entering, false)), "out of its net at once");
                Assert.That(Math.Sqrt(Math.Pow(s.X - last.X, 2) + Math.Pow(s.Y - last.Y, 2)), Is.LessThan(0.5), "from where it was held");
                Assert.That(s.Leg, Is.EqualTo(ButterflyLeg.Flee));
                last = s;
            }

            double heldDistance = Math.Sqrt(Math.Pow(last.X - netX, 2) + Math.Pow(last.Y - netY, 2)), farthest = 0;
            bool free = false, backIn = false;
            for (int frame = 0; frame < 6 * 60; frame++)
            {
                motion.Update(Frame);
                t += Frame;
                ButterflyPose p = motion.Pose(id);
                if (p.State == ButterflyState.Held)
                {
                    Assert.That(t, Is.LessThan(ButterflyNetThrow.BurstAt + Frame), "bursts on time");
                    Assert.That(startle, Is.False, "startled out of its net at once");
                    last = p;
                    continue;
                }

                if (!free)
                {
                    free = true;
                    Assert.That(p.InNet, Is.False);
                    Assert.That(Math.Sqrt(Math.Pow(p.X - last.X, 2) + Math.Pow(p.Y - last.Y, 2)), Is.LessThan(8), "no jump out of the net");
                }

                Assert.That(p.State, Is.EqualTo(ButterflyState.Entering).Or.EqualTo(ButterflyState.Flying), "free at " + t);
                if (p.State == ButterflyState.Flying)
                {
                    Assert.That(InFlight(p, 1), Is.True, "a flier of the meadow flies in the flight rectangle (" + p.X + ", " + p.Y + ")");
                    backIn = true;
                }

                if (bee && !startle && t < ButterflyNetThrow.BurstAt + motion.Settings.BeeAngrySeconds - 0.05)
                {
                    Assert.That(p.Angry, Is.True, "flying on angry");
                }

                farthest = Math.Max(farthest, Math.Sqrt(Math.Pow(p.X - netX, 2) + Math.Pow(p.Y - netY, 2)));
            }

            ButterflyPose after = motion.Pose(id);
            Assert.That(free && backIn, Is.True, "free and back in the meadow");
            Assert.That(after.State, Is.EqualTo(ButterflyState.Flying));
            Assert.That(motion.AnyHeld, Is.False);
            Assert.That(motion.Contains(NetShape.Circle, after.X, after.Y, hits), Is.GreaterThan(0));
            Assert.That(hits, Does.Contain(id), "a net can catch it again");
            if (!bee)
            {
                Assert.That(farthest, Is.GreaterThan(heldDistance + 80), "a butterfly flees away from the net");
            }
        }

        [Test]
        public void APause_FreezesCapturesAndFrees_AndThirtyAndSixtyFramesAgree()
        {
            // Three runs: 60 frames a second, 60 with pauses, 30 frames a second; the same nets at the same game time.
            var sixty = new ButterflyMotion(Meadow(15));
            var paused = new ButterflyMotion(Meadow(15));
            var thirty = new ButterflyMotion(Meadow(15));
            for (int frame = 0; frame < 90; frame++)
            {
                sixty.Update(Frame);
                paused.Update(Frame);
                if (frame % 2 == 1)
                {
                    thirty.Update(2 * Frame);
                }
            }

            foreach (ButterflyMotion m in new[] { sixty, paused, thirty })
            {
                ButterflyPose a = m.Pose(0), b = m.Pose(3);
                m.Capture(0, a.X + 20, a.Y, 449, 120, 0);
                m.Capture(3, a.X + 20, a.Y, 449, 120, 1);
                ButterflyPose c = m.Pose(1);
                m.Free(1, c.X - 25, c.Y + 10);
                m.Free(4, c.X - 25, c.Y + 10);
                m.Free(6, b.X, b.Y);
            }

            int[] watched = { 0, 1, 3, 4, 6, 9 };
            bool sawHeld = false, sawCaught = false, sawFreed = false;
            for (int frame = 0; frame < 3 * 30; frame++)
            {
                for (int k = 0; k < 2; k++)
                {
                    sixty.Update(Frame);
                    paused.Update(Frame);
                    if (frame % 7 == 3 && k == 0)
                    {
                        ButterflyPose[] before = Enumerable.Range(0, 15).Select(paused.Pose).ToArray();
                        float time = paused.Time;
                        foreach (float dt in new[] { 0f, -1f, float.NaN, float.PositiveInfinity, 0f })
                        {
                            paused.Update(dt);
                        }

                        Assert.That(paused.Time, Is.EqualTo(time));
                        for (int i = 0; i < 15; i++)
                        {
                            Assert.That(paused.Pose(i), Is.EqualTo(before[i]), "paused: insect " + i + " bit for bit");
                        }
                    }
                }

                thirty.Update(2 * Frame);
                foreach (int i in watched)
                {
                    ButterflyPose a = sixty.Pose(i), b = thirty.Pose(i), c = paused.Pose(i);
                    Assert.That(c, Is.EqualTo(a), "a pause changes nothing after it: insect " + i);
                    Assert.That((b.State, b.InNet, b.Legs, b.Leg, b.Angry), Is.EqualTo((a.State, a.InNet, a.Legs, a.Leg, a.Angry)), "insect " + i + " at frame " + frame);
                    Assert.That(b.X, Is.EqualTo(a.X).Within(0.01f), "insect " + i + " at frame " + frame);
                    Assert.That(b.Y, Is.EqualTo(a.Y).Within(0.01f));
                    Assert.That(b.Angle, Is.EqualTo(a.Angle).Within(1e-3f));
                    Assert.That(b.CatchScale, Is.EqualTo(a.CatchScale).Within(1e-4f));
                    Assert.That(b.Alpha, Is.EqualTo(a.Alpha).Within(1e-4f));
                    sawHeld |= a.State == ButterflyState.Held;
                    sawCaught |= a.State == ButterflyState.Caught && !a.InNet;
                    sawFreed |= (i == 1 || i == 4) && frame > 30 && a.State == ButterflyState.Flying;
                }
            }

            Assert.That(sawHeld && sawCaught && sawFreed, Is.True, "the frees and the captures were in flight");
            Assert.That(sixty.Pose(0).State, Is.EqualTo(ButterflyState.Gone));
            Assert.That(sixty.Pose(3).State, Is.EqualTo(ButterflyState.Gone));
        }

        [Test]
        public void APause_ChangesNothing_AndTheFlightGoesOnFromWhereItStopped()
        {
            var paused = new ButterflyMotion(Meadow(15));
            var straight = new ButterflyMotion(Meadow(15));
            for (int frame = 0; frame < 180; frame++)
            {
                paused.Update(Frame);
                straight.Update(Frame);
            }

            paused.Anger(4);
            straight.Anger(4);
            ButterflyPose[] before = Enumerable.Range(0, 15).Select(paused.Pose).ToArray();
            float time = paused.Time;
            foreach (float dt in new[] { 0f, -1f, float.NaN, float.PositiveInfinity, float.NegativeInfinity, 0f })
            {
                paused.Update(dt);
            }

            Assert.That(paused.Time, Is.EqualTo(time));
            for (int i = 0; i < 15; i++)
            {
                Assert.That(paused.Pose(i), Is.EqualTo(before[i]), "insect " + i + " bit for bit");
            }

            for (int frame = 0; frame < 600; frame++)
            {
                paused.Update(Frame);
                straight.Update(Frame);
            }

            for (int i = 0; i < 15; i++)
            {
                Assert.That(paused.Pose(i), Is.EqualTo(straight.Pose(i)), "the paused flight goes on as if never paused");
            }
        }

        [Test]
        public void ThirtyAndSixtyFramesASecond_FlyTheSameRoutes()
        {
            var thirty = new ButterflyMotion(Meadow(15));
            var sixty = new ButterflyMotion(Meadow(15));
            var routes30 = new List<(int, ButterflyLeg)>[15];
            var routes60 = new List<(int, ButterflyLeg)>[15];
            for (int i = 0; i < 15; i++)
            {
                routes30[i] = new List<(int, ButterflyLeg)>();
                routes60[i] = new List<(int, ButterflyLeg)>();
            }

            for (int frame = 0; frame < 20 * 30; frame++)
            {
                thirty.Update(1f / 30f);
                sixty.Update(1f / 60f);
                sixty.Update(1f / 60f);
                for (int i = 0; i < 15; i++)
                {
                    Note(routes30[i], thirty.Pose(i));
                    Note(routes60[i], sixty.Pose(i));
                }
            }

            for (int i = 0; i < 15; i++)
            {
                Assert.That(routes30[i], Is.EqualTo(routes60[i]), "insect " + i + "'s route choices");
                Assert.That(routes30[i].Count, Is.GreaterThan(5));
                Assert.That(thirty.Pose(i).X, Is.EqualTo(sixty.Pose(i).X).Within(0.01f));
                Assert.That(thirty.Pose(i).Y, Is.EqualTo(sixty.Pose(i).Y).Within(0.01f));
            }

            static void Note(List<(int, ButterflyLeg)> route, ButterflyPose p)
            {
                if (route.Count == 0 || route[route.Count - 1].Item1 != p.Legs)
                {
                    route.Add((p.Legs, p.Leg));
                }
            }
        }

        [Test]
        public void UnevenFrames_FlyTheSameMeadow_AsSteadyOnes()
        {
            // A phone's frames are never exactly 1/60 s: two in a row of 16.6 and 16.7 ms, say. The flight's fixed steps make the
            // meadow the same: after every pair of frames that adds up to two steady ones, every insect is where it is at 60
            // frames a second, and a frame shorter than a step still moves it (drawn between the steps).
            var steady = new ButterflyMotion(Meadow(15));
            var uneven = new ButterflyMotion(Meadow(15));
            var random = new Random(7);
            var legs = new Dictionary<int, ButterflyLeg>[15];
            for (int i = 0; i < 15; i++)
            {
                legs[i] = new Dictionary<int, ButterflyLeg>();
            }

            double worst = 0;
            int changes = 0;
            for (int pair = 0; pair < 20 * 30; pair++)
            {
                float first = pair == 0 ? 0.0166f : (float)((1.0 / 60) + ((random.NextDouble() * 0.004) - 0.002));
                float second = (float)((2.0 * (1f / 60f)) - first);
                steady.Update(Frame);
                steady.Update(Frame);
                uneven.Update(first);
                uneven.Update(second);
                for (int i = 0; i < 15; i++)
                {
                    ButterflyPose a = steady.Pose(i), b = uneven.Pose(i);
                    worst = Math.Max(worst, Math.Max(Math.Abs(a.X - b.X), Math.Abs(a.Y - b.Y)));
                    Assert.That((b.Legs, b.Leg, b.State), Is.EqualTo((a.Legs, a.Leg, a.State)), "insect " + i + "'s route choices");
                    if (!legs[i].ContainsKey(a.Legs))
                    {
                        legs[i][a.Legs] = a.Leg;
                        changes++;
                    }
                }
            }

            Assert.That(changes, Is.GreaterThan(15 * 6), "the routes went on");
            Assert.That(worst, Is.LessThan(0.01), "the same places, frame pair by frame pair");

            // Frames anywhere from 240 to 30 a second, mixed, adding up to the steady run's 20 s.
            var mixed = new ButterflyMotion(Meadow(15));
            double left = 20 * 60 * (double)Frame;
            int frames = 0;
            while (left > 1e-9)
            {
                float dt = left < 0.035 ? (float)left : (float)(0.004 + (random.NextDouble() * 0.03));
                mixed.Update(dt);
                left -= dt;
                frames++;
            }

            Assert.That(frames, Is.GreaterThan(800));
            for (int i = 0; i < 15; i++)
            {
                ButterflyPose a = steady.Pose(i), b = mixed.Pose(i);
                Assert.That((b.Legs, b.Leg, b.State), Is.EqualTo((a.Legs, a.Leg, a.State)), "insect " + i + "'s routes");
                Assert.That(b.X, Is.EqualTo(a.X).Within(0.01f));
                Assert.That(b.Y, Is.EqualTo(a.Y).Within(0.01f));
            }

            // At 240 frames a second (half a step a frame) a flying insect moves on every frame, evenly.
            var fast = new ButterflyMotion(Meadow(15));
            ButterflyPose[] last = Enumerable.Range(0, 15).Select(fast.Pose).ToArray();
            double[] lastStep = new double[15];
            int checkedFrames = 0;
            for (int frame = 0; frame < 5 * 240; frame++)
            {
                fast.Update(1f / 240f);
                for (int i = 0; i < 15; i++)
                {
                    ButterflyPose p = fast.Pose(i);
                    double step = Math.Sqrt(Math.Pow(p.X - last[i].X, 2) + Math.Pow(p.Y - last[i].Y, 2));
                    if (frame > 2 && p.Speed > 60 && last[i].Speed > 60)
                    {
                        checkedFrames++;
                        Assert.That(step, Is.GreaterThan(0.1), "insect " + i + " moves on every frame (frame " + frame + ")");
                        Assert.That(step, Is.LessThan((2.5 * lastStep[i]) + 0.2), "and evenly, no step drawn twice in one frame");
                    }

                    lastStep[i] = step;
                    last[i] = p;
                }
            }

            Assert.That(checkedFrames, Is.GreaterThan(5000));
        }

        [Test]
        public void TheFlight_AllocatesNothing_AfterAWarmUp()
        {
            var motion = new ButterflyMotion(Meadow(15));
            var hits = new List<int>(32);
            float sum = 0;
            for (int frame = 0; frame < 120; frame++)
            {
                motion.Update(Frame);
                motion.Contains(NetShape.Oval, 449, 875, hits);
                motion.Throw(NetShape.Diamond, 300, 700, hits);
                for (int i = 0; i < 15; i++)
                {
                    sum += motion.Pose(i).X;
                }
            }

            // A warm-up catch and free, so the measured ones run code already jitted.
            motion.Capture(12, 449, 875, 449, 120, 0);
            motion.Free(13, 449, 875);
            motion.Free(14, 449, 875);
            for (int frame = 0; frame < 240; frame++)
            {
                motion.Update(Frame);
            }

            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int frame = 0; frame < 600; frame++)
            {
                if (frame % 150 == 0)
                {
                    // Captures, frees (a butterfly and a bee) and an immediate startle out of a net, all in flight.
                    int k = frame / 150;
                    motion.Capture(k, 449, 875, 449, 120, k % 3);
                    motion.Free(4 + k, 300, 700);
                    motion.Free(6, 300, 700);
                    motion.Startle(4 + k, 300, 700);
                }

                motion.Update(Frame);
                motion.Contains(NetShape.Oval, 449, 875, hits);
                motion.Throw(NetShape.Diamond, 300, 700, hits);
                for (int i = 0; i < 15; i++)
                {
                    sum += motion.Pose(i).X + motion.Pose(i).LeftWidth;
                }
            }

            // Read into a variable of its own, used twice, so an optimized build reads the counter before it boxes the
            // assertion's value (24 bytes that are not the flight's).
            long after = GC.GetAllocatedBytesForCurrentThread();
            Assert.That(after - before, Is.EqualTo(0), "bytes allocated by 600 frames of 15 insects (" + before + " to " + after + ")");
            Assert.That(sum, Is.GreaterThan(0));
        }

        [Test]
        public void Entering_FliesInFromTheSides_ToTheStartPoints_ThenFlies()
        {
            List<ButterflyInsect> insects = Meadow(15);
            var motion = new ButterflyMotion(insects, null, enter: true);
            var hits = new List<int>(32);
            int left = 0, right = 0;
            for (int i = 0; i < 15; i++)
            {
                ButterflyPose p = motion.Pose(i);
                Assert.That(p.State, Is.EqualTo(ButterflyState.Entering));
                Assert.That(p.Leg, Is.EqualTo(ButterflyLeg.Enter));
                Assert.That(p.X < 0 || p.X > ButterflyField.Width, Is.True, "outside the side");
                Assert.That(Math.Abs(p.Angle), Is.EqualTo((float)(Math.PI / 2)), "heading in at once");
                left += p.X < 0 ? 1 : 0;
                right += p.X > ButterflyField.Width ? 1 : 0;
                Assert.That(motion.Contains(NetShape.Circle, p.X, p.Y, hits), Is.EqualTo(0), "no net catches outside the field");
            }

            Assert.That(left, Is.GreaterThan(0));
            Assert.That(right, Is.GreaterThan(0));
            var arrived = new bool[15];
            for (int frame = 0; frame < 10 * 60 && arrived.Any(a => !a); frame++)
            {
                motion.Update(Frame);
                for (int i = 0; i < 15; i++)
                {
                    ButterflyPose p = motion.Pose(i);
                    if (p.State == ButterflyState.Entering && p.X >= 0 && p.X <= ButterflyField.Width)
                    {
                        Assert.That(motion.Contains(NetShape.Circle, p.X, p.Y, hits), Is.GreaterThan(0), "caught once inside the field");
                        Assert.That(hits, Does.Contain(i));
                    }

                    if (!arrived[i] && p.State == ButterflyState.Flying)
                    {
                        arrived[i] = true;
                        double dx = p.X - insects[i].X, dy = p.Y - insects[i].Y;
                        Assert.That(Math.Sqrt((dx * dx) + (dy * dy)), Is.LessThan(8), "insect " + i + " arrived at its start point");
                    }
                }
            }

            Assert.That(arrived.All(a => a), Is.True, "all in within 10 s");
        }

        [Test]
        public void AStartle_FleesFast_ThenCalms_AndAnAngryBee_KeepsFlying()
        {
            var motion = new ButterflyMotion(Meadow(15));
            for (int frame = 0; frame < 120; frame++)
            {
                motion.Update(Frame);
            }

            ButterflyFlightSettings s = motion.Settings;
            ButterflyPose from = motion.Pose(1);
            motion.Startle(1, from.X + 10, from.Y + 10);
            Assert.That(motion.Pose(1).Leg, Is.EqualTo(ButterflyLeg.Flee));
            Assert.That(motion.Pose(1).Legs, Is.EqualTo(from.Legs + 1), "a new leg at once");
            float fastest = 0;
            for (int frame = 0; frame < 60; frame++)
            {
                motion.Update(Frame);
                fastest = Math.Max(fastest, motion.Pose(1).Speed);
            }

            ButterflyPose away = motion.Pose(1);
            Assert.That(fastest, Is.GreaterThan(s.CalmSpeedMax), "fast");
            double gone = Math.Sqrt(Math.Pow(away.X - from.X, 2) + Math.Pow(away.Y - from.Y, 2));
            Assert.That(gone, Is.GreaterThan(150), "away from the net");
            for (int frame = 0; frame < 4 * 60; frame++)
            {
                motion.Update(Frame);
            }

            Assert.That(motion.Pose(1).Leg, Is.Not.EqualTo(ButterflyLeg.Flee), "calmed down");
            Assert.That(motion.Pose(1).State, Is.EqualTo(ButterflyState.Flying), "no capture");

            Assert.That(motion.Insects[4].Bee, Is.True);
            motion.Anger(4);
            motion.Anger(1);
            Assert.That(motion.Pose(4).Angry, Is.True);
            Assert.That(motion.Pose(1).Angry, Is.False, "a butterfly is never angry");
            ButterflyPose angry = motion.Pose(4);
            motion.Update(s.BeeAngrySeconds - 0.05f);
            Assert.That(motion.Pose(4).Angry, Is.True);
            Assert.That(motion.Pose(4).State, Is.EqualTo(ButterflyState.Flying), "it keeps flying");
            Assert.That(motion.Pose(4).X != angry.X || motion.Pose(4).Y != angry.Y, Is.True);
            motion.Update(0.1f);
            Assert.That(motion.Pose(4).Angry, Is.False);
        }

        [Test]
        public void TheBees_TurnRoundWithAHysteresis_AndNeverPair()
        {
            var motion = new ButterflyMotion(Meadow(15));
            float hysteresis = motion.Settings.BeeFacingHysteresis;
            int[] bees = Enumerable.Range(0, 15).Where(i => motion.Insects[i].Bee).ToArray();
            Assert.That(bees.Length, Is.EqualTo(3));
            var last = bees.Select(motion.Pose).ToArray();
            var before = bees.Select(motion.Pose).ToArray();
            var lastFlip = new int[bees.Length];
            var flipped = new int[bees.Length];
            int flips = 0, butterflyPairs = 0;
            for (int frame = 1; frame <= 120 * 60; frame++)
            {
                motion.Update(Frame);
                for (int i = 0; i < 15; i++)
                {
                    ButterflyPose q = motion.Pose(i);
                    if (!motion.Insects[i].Bee && q.Partner >= 0)
                    {
                        butterflyPairs++;
                        Assert.That(motion.Insects[q.Partner].Bee, Is.False, "a butterfly never pairs with a bee");
                    }
                }

                for (int b = 0; b < bees.Length; b++)
                {
                    ButterflyPose p = motion.Pose(bees[b]);
                    Assert.That(p.Leg, Is.Not.EqualTo(ButterflyLeg.Pair));
                    Assert.That(p.Partner, Is.EqualTo(-1), "a bee never pairs");
                    if (flipped[b] == frame - 1 && frame > 1)
                    {
                        // Its velocity across the turn (the frame before it to the frame after; the pose is drawn a step behind).
                        float vx = (p.X - before[b].X) / (2 * Frame);
                        Assert.That(p.FacingLeft ? vx < -hysteresis * 0.5f : vx > hysteresis * 0.5f, Is.True, "turned round only flying across that way (" + vx + ")");
                    }

                    if (p.FacingLeft != last[b].FacingLeft)
                    {
                        flips++;
                        flipped[b] = frame;
                        Assert.That(frame - lastFlip[b], Is.GreaterThan(6), "no flicker");
                        lastFlip[b] = frame;
                    }

                    before[b] = last[b];
                    last[b] = p;
                }
            }

            Assert.That(flips, Is.GreaterThan(10));
            Assert.That(butterflyPairs, Is.GreaterThan(0), "the butterflies of the same meadow do pair");
        }

        [Test]
        public void TwoButterflies_ComeClose_ForAWhile_ThenPart()
        {
            // Each pair by its partners (Pose.Partner): they come close, stay together a while, then fly apart, from the moment
            // the first of them leaves, farther than two dancers on their circles round the meeting point can ever be.
            var motion = new ButterflyMotion(SixButterflies());
            const int After = 4 * 60;
            double dance = 2 * 1.15 * motion.Settings.PairOrbit;
            var since = new int[6, 6];
            var closest = new double[6, 6];
            var parted = new int[6, 6];
            var apart = new double[6, 6];
            int pairs = 0, partings = 0, longest = 0;
            for (int a = 0; a < 6; a++)
            {
                for (int b = 0; b < 6; b++)
                {
                    since[a, b] = -1;
                    parted[a, b] = -1;
                }
            }

            for (int frame = 0; frame < 150 * 60; frame++)
            {
                motion.Update(Frame);
                for (int a = 0; a < 6; a++)
                {
                    ButterflyPose p = motion.Pose(a);
                    for (int b = a + 1; b < 6; b++)
                    {
                        ButterflyPose q = motion.Pose(b);
                        double distance = Math.Sqrt(Math.Pow(p.X - q.X, 2) + Math.Pow(p.Y - q.Y, 2));
                        bool together = p.Partner == b && q.Partner == a;
                        if (together && since[a, b] < 0)
                        {
                            Assert.That(parted[a, b] < 0, Is.True, "the last parting of " + a + " and " + b + " was seen through");
                            since[a, b] = frame;
                            closest[a, b] = distance;
                            pairs++;
                        }
                        else if (together)
                        {
                            closest[a, b] = Math.Min(closest[a, b], distance);
                        }
                        else if (since[a, b] >= 0)
                        {
                            longest = Math.Max(longest, frame - since[a, b]);
                            Assert.That(closest[a, b], Is.LessThan(dance), "butterflies " + a + " and " + b + " come close");
                            since[a, b] = -1;
                            parted[a, b] = frame;
                            apart[a, b] = distance;
                        }
                        else if (parted[a, b] >= 0)
                        {
                            apart[a, b] = Math.Max(apart[a, b], distance);
                            if (frame - parted[a, b] >= After)
                            {
                                Assert.That(apart[a, b], Is.GreaterThan(dance + 20), "butterflies " + a + " and " + b + " fly apart after their dance");
                                partings++;
                                parted[a, b] = -1;
                            }
                        }
                    }
                }
            }

            Assert.That(pairs, Is.GreaterThanOrEqualTo(4), "pairs come together now and then");
            Assert.That(partings, Is.GreaterThanOrEqualTo(3), "and part");
            Assert.That(longest, Is.LessThan(12 * 60), "for a while, then they part");
        }

        [Test]
        public void Chaos_GrowsMeadowByMeadow_AndNoneLeavesTheBriefsFlight()
        {
            Assert.That(ButterflyMotion.ChaosFor(0, 3), Is.GreaterThan(0f), "a little chaos from the first meadow");
            Assert.That(ButterflyMotion.ChaosFor(1, 3), Is.GreaterThan(ButterflyMotion.ChaosFor(0, 3)));
            Assert.That(ButterflyMotion.ChaosFor(2, 3), Is.EqualTo(1f), "full on the last");
            var calm = new ButterflyMotion(Meadow(15));
            var same = new ButterflyMotion(Meadow(15)) { Chaos = 0f };
            Assert.That(same.React(400f, 900f), Is.Zero, "no chaos: a throw startles nothing");
            for (int frame = 0; frame < 20 * 60; frame++)
            {
                calm.Update(Frame);
                same.Update(Frame);
            }

            for (int i = 0; i < 15; i++)
            {
                Assert.That((same.Pose(i).X, same.Pose(i).Y), Is.EqualTo((calm.Pose(i).X, calm.Pose(i).Y)), "the brief's flight untouched at no chaos");
            }
        }

        [Test]
        public void FullChaos_Darts_ButKeepsEveryInsideTheFlightRectangle()
        {
            var motion = new ButterflyMotion(Meadow(15)) { Chaos = 1f };
            ButterflyFlightSettings s = motion.Settings;
            int darting = 0, beeDarts = 0;
            var last = new ButterflyPose[15];
            for (int frame = 0; frame < 3 * 60 * 60; frame++)
            {
                motion.Update(Frame);
                for (int i = 0; i < 15; i++)
                {
                    ButterflyPose p = motion.Pose(i);
                    Assert.That(p.State == ButterflyState.Flying && InFlight(p, 0.01f), Is.True, "insect " + i + " at " + p.X + ", " + p.Y + " (frame " + frame + ")");
                    if (p.Speed > s.DartSpeed * 0.85f && last[i].Speed <= s.DartSpeed * 0.85f)
                    {
                        darting++;
                        beeDarts += motion.Insects[i].Bee ? 1 : 0;
                    }

                    last[i] = p;
                }
            }

            Assert.That(darting, Is.GreaterThan(40), "sudden darts all over the meadow in three minutes (" + darting + ")");
            Assert.That(beeDarts, Is.GreaterThan(0), "the bees dart too");
        }

        [Test]
        public void ANetThrownNearABee_DrawsItIn_AtFullChaos()
        {
            int tried = 0, lured = 0, arrived = 0;
            for (uint salt = 1; salt <= 12; salt++)
            {
                var motion = new ButterflyMotion(Meadow(15, salt)) { Chaos = 1f };
                for (int frame = 0; frame < 90; frame++)
                {
                    motion.Update(Frame);
                }

                int bee = Enumerable.Range(0, 15).First(i => motion.Insects[i].Bee);
                ButterflyPose b = motion.Pose(bee);
                // A throw 150 units ahead of where the bee flies.
                float x = b.X + ((float)Math.Sin(b.Angle) * 150f), y = b.Y - ((float)Math.Cos(b.Angle) * 150f);
                x = Math.Max(ButterflyField.FlightLeft + 60f, Math.Min(ButterflyField.FlightRight - 60f, x));
                y = Math.Max(ButterflyField.FlightTop + 60f, Math.Min(ButterflyField.FlightBottom - 60f, y));
                double before = Math.Sqrt(((b.X - x) * (b.X - x)) + ((b.Y - y) * (b.Y - y)));
                tried++;
                if (motion.React(x, y) == 0)
                {
                    continue;
                }

                lured++;
                for (int frame = 0; frame < 12; frame++)
                {
                    motion.Update(Frame);
                }

                ButterflyPose a = motion.Pose(bee);
                double after = Math.Sqrt(((a.X - x) * (a.X - x)) + ((a.Y - y) * (a.Y - y)));
                arrived += after < before - 60 ? 1 : 0;
            }

            Assert.That(lured, Is.GreaterThanOrEqualTo(tried / 2), "most bees near a net dart at it (" + lured + " of " + tried + ")");
            Assert.That(arrived, Is.GreaterThanOrEqualTo((lured * 2) / 3), "and close in on it within the net's flight (" + arrived + " of " + lured + ")");
        }
    }
}
