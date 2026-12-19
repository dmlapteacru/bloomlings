using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Butterfly Catch's flight (the owner's A+ brief of 2026-12-19, its checklist): passes both ways and a U-turn through ±π
    /// without a side slip, a jerk or a full turn round; the flight rectangle kept; the inner wing narrowed on a turn and the
    /// widths in range; no two butterflies flapping in step; glides open; the altitude in range; the net testing only the logical
    /// centre; the catch's animation; a pause; 30 and 60 frames a second; nothing allocated.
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
            Assert.That((s.CalmHzMin, s.CalmHzMax, s.FastHz), Is.EqualTo((1.5f, 2f, 3f)));
            Assert.That((s.GlideMinSeconds, s.GlideMaxSeconds, s.GlideEaseSeconds), Is.EqualTo((0.3f, 0.7f, 0.12f)));
            Assert.That((s.HoverMinSeconds, s.HoverMaxSeconds, s.HeadingRate), Is.EqualTo((0.5f, 1.5f, 14f)));
            Assert.That((s.SoftTurnInner, s.SharpTurnInner, s.WidthMid, s.WidthAmp), Is.EqualTo((0.85f, 0.65f, 0.76f, 0.24f)));
            Assert.That((s.AltitudeMin, s.AltitudeMax, s.AltitudePeriodMin, s.AltitudePeriodMax), Is.EqualTo((0.92f, 1.05f, 4f, 7f)));
            Assert.That((s.BeeWingHz, s.BeeWingSwingDegrees, s.BeeAngrySeconds), Is.EqualTo((9f, 17f, 1.4f)));
            Assert.That(s.GatherSeconds, Is.EqualTo(ButterflyField.NetFlightSeconds));
            Assert.That(s.FlySeconds, Is.InRange(0.5f, 0.7f));
            float across = ButterflyField.Width / ((s.CalmSpeedMin + s.CalmSpeedMax) / 2f);
            Assert.That(across, Is.InRange(4f, 6f), "a calm butterfly crosses the field's width in 4–6 s");
        }

        [Test]
        public void EveryInsect_KeepsInsideTheFlightRectangle_ForThreeMinutes()
        {
            var motion = new ButterflyMotion(Meadow(15));
            for (int frame = 0; frame < 3 * 60 * 60; frame++)
            {
                motion.Update(Frame);
                for (int i = 0; i < 15; i++)
                {
                    ButterflyPose p = motion.Pose(i);
                    if (p.State != ButterflyState.Flying || !InFlight(p, 0.01f))
                    {
                        Assert.Fail("insect " + i + " " + p.State + " at " + p.X + ", " + p.Y + " (frame " + frame + "): never under the UI");
                    }
                }
            }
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
            int startles = 0;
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
                        last[i] = p;
                    }
                }
            }

            Assert.That(startles, Is.GreaterThan(200));
            Assert.That(worstOut, Is.LessThanOrEqualTo(0.01), "inside the flight rectangle, fleeing from anywhere");
            Assert.That(worstStep, Is.LessThan(0.35), "no jerk in the heading (per 1/60 s)");
            Assert.That(worstJump, Is.LessThan(0.15), "no jump in the widths (per 1/60 s)");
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
            var motion = new ButterflyMotion(SixButterflies());
            float soft = motion.Settings.SoftTurnRate, straightRate = motion.Settings.StraightTurnRate;
            var turning = new int[6];
            var straight = new int[6];
            int clockwise = 0, counter = 0, straights = 0;
            for (int frame = 0; frame < 120 * 60; frame++)
            {
                motion.Update(Frame);
                for (int i = 0; i < 6; i++)
                {
                    ButterflyPose p = motion.Pose(i);
                    turning[i] = p.TurnRate > soft ? Math.Max(1, turning[i] + 1) : p.TurnRate < -soft ? Math.Min(-1, turning[i] - 1) : 0;
                    straight[i] = Math.Abs(p.TurnRate) < straightRate && p.Speed > 20 ? straight[i] + 1 : 0;
                    if (p.Gliding || p.Hovering)
                    {
                        continue;
                    }

                    if (turning[i] >= 15)
                    {
                        clockwise++;
                        Assert.That(p.RightWidth, Is.LessThan(p.LeftWidth), "turning clockwise (delta > 0) the right wing is the inner one");
                    }
                    else if (turning[i] <= -15)
                    {
                        counter++;
                        Assert.That(p.LeftWidth, Is.LessThan(p.RightWidth), "turning anticlockwise the left wing is the inner one");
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
            float edge = motion.Settings.HoverInset + 30f;
            int hovers = 0, open = 0, flapping = 0;
            var was = new bool[6];
            for (int frame = 0; frame < 120 * 60; frame++)
            {
                motion.Update(Frame);
                for (int i = 0; i < 6; i++)
                {
                    ButterflyPose p = motion.Pose(i);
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

        [Test]
        public void ACapture_GathersIntoTheNet_FliesToItsTarget_ThenIsGone()
        {
            var motion = new ButterflyMotion(SixButterflies());
            for (int frame = 0; frame < 60; frame++)
            {
                motion.Update(Frame);
            }

            ButterflyFlightSettings s = motion.Settings;
            ButterflyPose at = motion.Pose(2);
            float netX = at.X + 30, netY = at.Y - 20;
            motion.Capture(2, netX, netY, 449, 280);
            Assert.That(motion.Pose(2).State, Is.EqualTo(ButterflyState.Caught));
            Assert.That((motion.Pose(2).X, motion.Pose(2).Y), Is.EqualTo((at.X, at.Y)), "taken over where it was");
            Assert.That(motion.AnyCaught, Is.True);
            Assert.That(motion.Flying, Is.EqualTo(5));
            motion.Update(s.GatherSeconds / 2);
            ButterflyPose half = motion.Pose(2);
            Assert.That(Math.Abs(half.X - at.X), Is.GreaterThan(15f), "eased: more than half the way at half the time");
            motion.Update(s.GatherSeconds / 2);
            ButterflyPose gathered = motion.Pose(2);
            Assert.That(gathered.X, Is.EqualTo(netX).Within(0.5f), "in the net's centre after the net's flight");
            Assert.That(gathered.Y, Is.EqualTo(netY).Within(0.5f));
            Assert.That((gathered.Alpha, gathered.CatchScale), Is.EqualTo((1f, 1f)));
            motion.Update(s.FlySeconds / 2);
            ButterflyPose flying = motion.Pose(2);
            Assert.That(flying.State, Is.EqualTo(ButterflyState.Caught));
            Assert.That(flying.CatchScale, Is.LessThan(1f).And.GreaterThan(s.CatchEndScale));
            Assert.That(flying.Y, Is.LessThan(netY).And.GreaterThan(280f));
            motion.Update(s.FlySeconds / 2);
            ButterflyPose gone = motion.Pose(2);
            Assert.That(gone.State, Is.EqualTo(ButterflyState.Gone));
            Assert.That((gone.X, gone.Y), Is.EqualTo((449f, 280f)), "at its target");
            Assert.That(gone.Alpha, Is.EqualTo(0f));
            Assert.That(gone.CatchScale, Is.EqualTo(s.CatchEndScale).Within(1e-6f));
            Assert.That(motion.AnyCaught, Is.False);
            Assert.That(motion.Flying, Is.EqualTo(5));
            motion.Capture(2, 0, 0, 0, 0);
            motion.Startle(2, 0, 0);
            motion.Update(1f);
            Assert.That(motion.Pose(2).State, Is.EqualTo(ButterflyState.Gone), "gone for good");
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
                Assert.That(thirty.Pose(i).X, Is.EqualTo(sixty.Pose(i).X).Within(3f));
                Assert.That(thirty.Pose(i).Y, Is.EqualTo(sixty.Pose(i).Y).Within(3f));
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

            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int frame = 0; frame < 600; frame++)
            {
                motion.Update(Frame);
                motion.Contains(NetShape.Oval, 449, 875, hits);
                motion.Throw(NetShape.Diamond, 300, 700, hits);
                for (int i = 0; i < 15; i++)
                {
                    sum += motion.Pose(i).X + motion.Pose(i).LeftWidth;
                }
            }

            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.That(allocated, Is.EqualTo(0), "bytes allocated by 600 frames of 15 insects");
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
            var lastFlip = new int[bees.Length];
            int flips = 0;
            for (int frame = 1; frame <= 120 * 60; frame++)
            {
                motion.Update(Frame);
                for (int b = 0; b < bees.Length; b++)
                {
                    ButterflyPose p = motion.Pose(bees[b]);
                    Assert.That(p.Leg, Is.Not.EqualTo(ButterflyLeg.Pair));
                    if (p.FacingLeft != last[b].FacingLeft)
                    {
                        flips++;
                        float vx = (p.X - last[b].X) / Frame;
                        Assert.That(p.FacingLeft ? vx < -hysteresis * 0.5f : vx > hysteresis * 0.5f, Is.True, "turned round only flying across that way");
                        Assert.That(frame - lastFlip[b], Is.GreaterThan(6), "no flicker");
                        lastFlip[b] = frame;
                    }

                    last[b] = p;
                }
            }

            Assert.That(flips, Is.GreaterThan(10));
        }

        [Test]
        public void TwoButterflies_ComeClose_ForAWhile_ThenPart()
        {
            var motion = new ButterflyMotion(SixButterflies());
            int pairs = 0;
            double closest = double.MaxValue;
            int longest = 0;
            var paired = new int[6];
            for (int frame = 0; frame < 120 * 60; frame++)
            {
                motion.Update(Frame);
                for (int a = 0; a < 6; a++)
                {
                    ButterflyPose p = motion.Pose(a);
                    paired[a] = p.Leg == ButterflyLeg.Pair ? paired[a] + 1 : 0;
                    longest = Math.Max(longest, paired[a]);
                    if (paired[a] == 1)
                    {
                        pairs++;
                    }

                    for (int b = a + 1; b < 6; b++)
                    {
                        ButterflyPose q = motion.Pose(b);
                        if (p.Leg == ButterflyLeg.Pair && q.Leg == ButterflyLeg.Pair)
                        {
                            closest = Math.Min(closest, Math.Sqrt(Math.Pow(p.X - q.X, 2) + Math.Pow(p.Y - q.Y, 2)));
                        }
                    }
                }
            }

            Assert.That(pairs, Is.GreaterThanOrEqualTo(4), "pairs come together now and then");
            Assert.That(closest, Is.LessThan(200), "close");
            Assert.That(longest, Is.LessThan(12 * 60), "for a while, then they part");
        }
    }
}
