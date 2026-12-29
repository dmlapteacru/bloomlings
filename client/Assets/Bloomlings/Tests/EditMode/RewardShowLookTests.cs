using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using Look = Bloomlings.Client.UI.Design.RewardShowLook;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// A claimed reward's show (the owner's word and recording of 2026-12-28): its moments in order, no jump and no halt on the way in and to its place,
    /// everything gone at the end, the coins counted exactly, and its place on phones and a tablet.
    /// </summary>
    public class RewardShowLookTests
    {
        private const float Dt = 1f / 120f;

        private static IEnumerable<(RewardShowLayout L, Box Screen, string Name)> Pages()
        {
            foreach ((float w, float h, float top, float bottom) in new[] { (1080f, 2340f, 110f, 63f), (1080f, 1920f, 72f, 0f), (1080f, 2520f, 120f, 70f), (1536f, 2048f, 48f, 32f) })
            {
                var screen = new Box(0f, 0f, w, h);
                yield return (Look.Layout(screen, new Box(0f, top, w, h - bottom), DesignTokens.ScaleFor(w, h)), screen, w + "×" + h);
            }
        }

        [Test]
        public void TheMoments_ComeInOrder_AndNothingTakesLong()
        {
            Assert.That(new[] { 0f, Look.DarkAt, Look.FlyAt, Look.BurstAt, Look.CountAt, Look.LandAt, Look.TakeFrom, Look.WordsAt }, Is.Ordered.And.Unique);
            Assert.That(Look.WordsAt, Is.InRange(1.2f, 1.8f), "\"Tap to claim\" about a second and a half after the Claim");
            Assert.That(Look.DarkAt + Look.DarkFor, Is.LessThan(Look.BurstAt), "the page is dark before the burst");
            for (int count = 1; count <= ChestOpening.MaxRewards; count++)
            {
                Assert.That(Look.HeldTakeFrom(count), Is.LessThan(Look.HeldWordsAt(count)));
                Assert.That(ChestOpening.RewardOut(count - 1, Look.HeldTakeFrom(count)).Shown, Is.True, "all " + count + " are out before a tap can take them");
                foreach (bool coins in new[] { true, false })
                {
                    float last = Look.LastLands(count, coins);
                    for (int i = 0; i < count; i++)
                    {
                        Assert.That(Look.Lands(i, coins && i == 0), Is.LessThanOrEqualTo(last + 1e-5f));
                    }

                    Assert.That(Look.Over(last), Is.LessThan(2.4f), count + " rewards are in their places soon after the tap");
                }
            }
        }

        /// <summary>Everything that moves: its place in pixels, its size and turn, over the whole show without a jump, finite before it and long after.</summary>
        [Test]
        public void TheWay_InAndToItsPlace_HasNoJump()
        {
            foreach ((RewardShowLayout l, Box screen, string name) in Pages())
            {
                Smooth(t => Look.Lone(l, t), Look.FlyAt, 6f, screen.Width, name + ", a lone reward");
                Smooth(t => Look.Chest(l, ChestRig.Purple, t, ChestOpening.Waiting), Look.FlyAt, 6f, screen.Width, name + ", the chest", scale: l.Chest.Scale(ChestRig.Purple));
                Smooth(s => Look.Flight(s, 0.3f, l.X, l.Y, 0.2f * screen.Width, 0.05f * screen.Height, 1f, 0.3f), 0.3f, 0.3f + Look.FlightFor - Dt, screen.Width, name + ", its flight");
                Smooth(s => Look.Flight(s, 0.3f, l.X, l.Y, 0.5f * screen.Width, 0.85f * screen.Height, -1f, 0.3f), 0.3f, 0.3f + Look.FlightFor - Dt, screen.Width, name + ", its flight down");
            }
        }

        private static void Smooth(Func<float, ChestPose> pose, float from, float to, float width, string what, float scale = 1f)
        {
            Finite(pose(-1f), what);
            Finite(pose(100f), what);
            ChestPose before = pose(from + 0.001f);
            float speed = 0f;
            for (float t = from + Dt; t < to; t += Dt)
            {
                ChestPose now = pose(t);
                Finite(now, what);
                float step = (float)Math.Sqrt(((now.X - before.X) * (now.X - before.X)) + ((now.Y - before.Y) * (now.Y - before.Y)));
                Assert.That(step, Is.LessThan(0.05f * width), what + " jumps at " + t);
                Assert.That(Math.Abs(now.ScaleX - before.ScaleX), Is.LessThan(0.09f * scale), what + " changes its size at once at " + t);
                Assert.That(Math.Abs(now.Turn - before.Turn), Is.LessThan(4f), what + " turns at once at " + t);
                speed = Math.Max(speed, step);
                before = now;
            }

            Assert.That(speed, Is.GreaterThan(0.004f * width), what + " moves");
        }

        private static void Finite(ChestPose p, string what) =>
            Assert.That(float.IsFinite(p.X) && float.IsFinite(p.Y) && float.IsFinite(p.ScaleX) && float.IsFinite(p.ScaleY) && float.IsFinite(p.Turn), Is.True, what);

        [Test]
        public void TheLoneReward_ComesFromTheRight_AndStandsInTheMiddle_ClearOfItsWords()
        {
            foreach ((RewardShowLayout l, Box screen, string name) in Pages())
            {
                Assert.That(Look.Lone(l, Look.FlyAt + 0.001f).X - (0.4f * l.Side), Is.GreaterThan(screen.Right - 1f), name + ": off the screen at first");
                ChestPose there = Look.Lone(l, Look.LandAt);
                Assert.That((there.X, there.Y), Is.EqualTo((l.X, l.Y)), name);
                Assert.That(there.ScaleX, Is.EqualTo(1f).Within(0.14f));
                Assert.That(l.X - (0.5f * l.Side), Is.GreaterThan(screen.Left));
                Assert.That(l.WordsY - (0.5f * Look.WordLetters * l.U), Is.GreaterThan(l.Y + (0.5f * l.Side) + (34f * l.U) + (0.5f * Look.CountLetters * l.U)), name + ": the count, then the words");
                Assert.That(l.WordsY, Is.LessThan(l.Safe.Bottom - (200f * l.U)), name);
                Assert.That(l.Chest.Ground, Is.LessThan(l.Chest.TapY));
                Assert.That(l.Chest.RewardY, Is.GreaterThan(l.Safe.Top + (250f * l.U)), name + ": the gift's rewards under the place that slides in");
                Assert.That(l.Chest.ButtonY, Is.LessThan(l.Safe.Bottom), name);
            }
        }

        /// <summary>The chest's own flight hands over to the chests' clock (<see cref="ChestOpening"/>) at the landing.</summary>
        [Test]
        public void TheChest_LandsAsEveryChestDoes()
        {
            foreach ((RewardShowLayout l, _, string name) in Pages())
            {
                ChestPose falls = Look.Chest(l, ChestRig.Purple, Look.LandAt - 0.001f, ChestOpening.Waiting), stands = Look.Chest(l, ChestRig.Purple, Look.LandAt + 0.001f, ChestOpening.Waiting);
                Assert.That(falls.X, Is.EqualTo(stands.X).Within(3f), name);
                Assert.That(falls.Y, Is.EqualTo(stands.Y).Within(8f), name);
                Assert.That(falls.ScaleY, Is.EqualTo(stands.ScaleY).Within(0.06f * stands.ScaleY), name);
                Assert.That(falls.Turn, Is.EqualTo(stands.Turn).Within(0.6f), name);
            }
        }

        [Test]
        public void TheDark_ComesOnceAndLifts_AndThePlaces_AreGoneAtTheEnd()
        {
            float last = Look.LastLands(5, true), before = 0f;
            for (float t = 0f; t < 3f; t += Dt)
            {
                float dark = Look.Darkness(t, -1f, last);
                Assert.That(dark, Is.GreaterThanOrEqualTo(before), "it only darkens");
                before = dark;
            }

            Assert.That(before, Is.EqualTo(Look.Dark).Within(1e-4f));
            for (float s = 0f; s < Look.Over(last); s += Dt)
            {
                float dark = Look.Darkness(9f, s, last);
                Assert.That(dark, Is.LessThanOrEqualTo(before), "and only lifts");
                before = dark;
            }

            Assert.That(Look.Darkness(9f, Look.Over(last), last), Is.Zero);
            Assert.That(Look.Place(-1f, last), Is.Zero);
            Assert.That(Look.Place(Look.PlacesFor, last), Is.EqualTo(1f).Within(1e-3f));
            Assert.That(Look.Place(Look.LeaveAt + Look.FlightFor, last), Is.EqualTo(1f).Within(1e-3f), "there before the first thing lands");
            Assert.That(Look.Place(Look.Over(last), last), Is.EqualTo(0f).Within(1e-3f));
        }

        [Test]
        public void TheCoins_AreCountedUp_ToTheLastOne()
        {
            foreach (int amount in new[] { 1, 25, 150, 400 })
            {
                int before = 0;
                for (float s = 0f; s < 3f; s += Dt)
                {
                    int counted = Look.Counted(s, Look.Leaves(0), amount);
                    Assert.That(counted, Is.GreaterThanOrEqualTo(before));
                    before = counted;
                }

                Assert.That(before, Is.EqualTo(amount));
                Assert.That(Look.Counted(Look.Leaves(0) + Look.FlightFor - 0.01f, Look.Leaves(0), amount), Is.Zero, "none before the first lands");
                Assert.That(Look.Counted(Look.LiftsAt(Look.LastLands(1, true)), Look.Leaves(0), amount), Is.EqualTo(amount), "all before the dark lifts");
            }

            Assert.That(Look.Heap(0f, Look.Leaves(0)), Is.EqualTo(1f).Within(1e-4f));
            Assert.That(Look.Heap(Look.Lands(0, true), Look.Leaves(0)), Is.EqualTo(0f).Within(1e-4f));
        }

        [Test]
        public void EverySparkle_GoesOut()
        {
            (RewardShowLayout l, _, _) = System.Linq.Enumerable.First(Pages());
            for (int i = 0; i < Look.Trail; i++)
            {
                (float at, ChestPose glow) = Look.Sparkle(7, i, -0.1f, Look.FlightFor, 100f, l.U);
                Assert.That(at, Is.InRange(0f, 1f));
                Assert.That(glow.Shown, Is.False);
                Assert.That(Look.Sparkle(7, i, Look.FlightFor + Look.TrailFor, Look.FlightFor, 100f, l.U).Glow.Shown, Is.False);
            }

            for (int i = 0; i < Look.Stars; i++)
            {
                Assert.That(Look.Star(l, i, Look.BurstAt + 1.3f).Shown || Look.Star(l, i, Look.BurstAt - 0.01f).Shown, Is.False);
            }

            for (int i = 0; i < Look.Rays; i++)
            {
                Assert.That(Look.Ray(l, i, Look.BurstAt + 0.8f).Shown || Look.Ray(l, i, Look.BurstAt).Shown, Is.False);
            }

            Assert.That(Look.Words(-0.1f, -1f) + Look.Words(3f, Look.WordsGo), Is.Zero);
        }
    }
}
