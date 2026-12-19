using System;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>A thrown net's timeline in Butterfly Catch (the owner's word of 2026-12-19: the net flies, snaps shut on a catch, and the butterflies fly out into the bar).</summary>
    public class ButterflyNetThrowTests
    {
        private static float[] Times(float until, float step = 0.005f) => Enumerable.Range(0, (int)(until / step) + 1).Select(i => i * step).ToArray();

        [Test]
        public void TheTimeline_RunsFlight_Landing_Closing_Bundle_ThenTheCatchesLeaveOneAfterAnother()
        {
            Assert.That(ButterflyNetThrow.CloseAt, Is.EqualTo(ButterflyNetThrow.FlightSeconds + ButterflyNetThrow.LandSeconds).Within(1e-6f));
            Assert.That(ButterflyNetThrow.ClosedAt, Is.GreaterThan(ButterflyNetThrow.CloseAt));
            Assert.That(ButterflyNetThrow.LeaveAt(0), Is.GreaterThan(ButterflyNetThrow.ClosedAt));
            Assert.That(ButterflyNetThrow.LeaveAt(1) - ButterflyNetThrow.LeaveAt(0), Is.EqualTo(ButterflyNetThrow.FlyStagger).Within(1e-6f));
            Assert.That(ButterflyNetThrow.ArriveAt(0) - ButterflyNetThrow.LeaveAt(0), Is.EqualTo(ButterflyNetThrow.FlySeconds).Within(1e-6f));
            Assert.That(ButterflyNetThrow.LeaveAt(-3), Is.EqualTo(ButterflyNetThrow.LeaveAt(0)), "no order below the first");
            Assert.That(ButterflyNetThrow.NextThrowAt, Is.LessThanOrEqualTo(ButterflyNetThrow.CloseAt), "the next tap may throw once this net has landed");
            Assert.That(ButterflyNetThrow.BurstAt, Is.GreaterThan(ButterflyNetThrow.CloseAt));
            foreach (NetThrowKind kind in Enum.GetValues(typeof(NetThrowKind)))
            {
                foreach (int caught in new[] { 0, 1, 3, 8 })
                {
                    float end = ButterflyNetThrow.EndAt(kind, caught);
                    Assert.That(end, Is.GreaterThan(ButterflyNetThrow.CloseAt), kind + " " + caught);
                    Assert.That(ButterflyNetThrow.NetAlpha(kind, caught, end), Is.EqualTo(0f).Within(1e-4f), kind + ": gone at its end");
                    Assert.That(ButterflyNetThrow.NetAlpha(kind, caught, ButterflyNetThrow.CloseAt), Is.EqualTo(1f), kind + ": whole as it lands");
                }
            }

            Assert.That(ButterflyNetThrow.NetAlpha(NetThrowKind.Caught, 3, ButterflyNetThrow.ClosedAt), Is.EqualTo(0f).Within(1e-5f), "squeezed to nothing once shut");
            Assert.That(ButterflyNetThrow.EndAt(NetThrowKind.Caught, 1), Is.GreaterThanOrEqualTo(ButterflyNetThrow.ClosedAt + ButterflyNetThrow.PopSeconds), "a catch's shot lasts through its pop");
            Assert.That(ButterflyNetThrow.EndAt(NetThrowKind.Caught, 8), Is.GreaterThan(ButterflyNetThrow.LeaveAt(7) + 0.05f), "and a little past its last butterfly leaving, whatever the catch");
            Assert.That(ButterflyNetThrow.Pop(ButterflyNetThrow.ClosedAt - 0.01f), Is.EqualTo(-1f), "no pop before the net is shut");
            Assert.That(ButterflyNetThrow.Pop(ButterflyNetThrow.ClosedAt), Is.EqualTo(0f).Within(1e-5f));
            Assert.That(ButterflyNetThrow.Pop(ButterflyNetThrow.ClosedAt + ButterflyNetThrow.PopSeconds), Is.EqualTo(-1f));
            Assert.That(ButterflyNetThrow.LeaveAt(0), Is.LessThan(ButterflyNetThrow.ClosedAt + ButterflyNetThrow.PopSeconds), "the butterflies burst out while it pops");
        }

        [Test]
        public void TheNet_FliesUpAndDown_LandsWhole_SnapsShutOnACatch_AndABeesBurstsOpen()
        {
            Assert.That(ButterflyNetThrow.Along(0f), Is.EqualTo(0f));
            Assert.That(ButterflyNetThrow.Along(ButterflyNetThrow.FlightSeconds), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(ButterflyNetThrow.Height(0f), Is.EqualTo(0f));
            Assert.That(ButterflyNetThrow.Height(ButterflyNetThrow.FlightSeconds / 2f), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(ButterflyNetThrow.FlightScale(0f), Is.LessThan(0.5f), "small as it leaves the tray");
            Assert.That(Times(ButterflyNetThrow.FlightSeconds).Max(ButterflyNetThrow.FlightScale), Is.GreaterThan(1f), "larger near the top of its arc");
            Assert.That(ButterflyNetThrow.FlightScale(ButterflyNetThrow.FlightSeconds), Is.EqualTo(1f).Within(1e-4f), "its full size as it lands");

            float prev = float.MaxValue;
            Assert.That(Times(ButterflyNetThrow.ClosedAt).Where(x => x >= ButterflyNetThrow.CloseAt).Max(x => ButterflyNetThrow.NetScale(NetThrowKind.Caught, x)), Is.GreaterThan(1.03f), "it swells a little before it squeezes");
            foreach (float t in Times(ButterflyNetThrow.ClosedAt).Where(x => x >= ButterflyNetThrow.CloseAt + (ButterflyNetThrow.CloseSeconds * ButterflyNetThrow.SwellShare)))
            {
                float s = ButterflyNetThrow.NetScale(NetThrowKind.Caught, t);
                Assert.That(s, Is.LessThanOrEqualTo(prev + 1e-5f), "the net only shrinks as it squeezes");
                prev = s;
            }

            Assert.That(ButterflyNetThrow.NetScale(NetThrowKind.Caught, ButterflyNetThrow.ClosedAt), Is.EqualTo(ButterflyNetThrow.ClosedScale).Within(1e-4f));
            Assert.That(ButterflyNetThrow.NetScale(NetThrowKind.Empty, ButterflyNetThrow.ClosedAt), Is.EqualTo(ButterflyNetThrow.ClosedScale).Within(1e-4f));
            Assert.That(ButterflyNetThrow.ClosedScale, Is.LessThan(0.06f), "squeezed almost to nothing (the owner's word of 2026-12-19)");
            Assert.That(ButterflyNetThrow.NetScale(NetThrowKind.Caught, ButterflyNetThrow.ClosedAt + 1f), Is.EqualTo(ButterflyNetThrow.ClosedScale).Within(1e-4f), "and stays so");
            Assert.That(ButterflyNetThrow.Twist(NetThrowKind.Caught, ButterflyNetThrow.ClosedAt), Is.GreaterThan(5f), "a twist as it snaps shut");

            Assert.That(ButterflyNetThrow.NetScale(NetThrowKind.Freed, ButterflyNetThrow.BurstAt), Is.EqualTo(ButterflyNetThrow.FreedScale).Within(1e-3f), "a bee's net closes part way");
            Assert.That(ButterflyNetThrow.NetScale(NetThrowKind.Freed, ButterflyNetThrow.BurstAt + ButterflyNetThrow.BurstSeconds), Is.GreaterThan(1f), "then bursts open");
            Assert.That(Times(ButterflyNetThrow.BurstAt).Where(x => x > ButterflyNetThrow.CloseAt).Select(x => Math.Abs(ButterflyNetThrow.Twist(NetThrowKind.Freed, x))).Max(), Is.GreaterThan(4f), "shaking before it bursts");
        }

        [Test]
        public void TheInsectsUnderIt_StayUnderItsMesh_AndACatchFliesOutAlongAnArc()
        {
            foreach (float t in Times(ButterflyNetThrow.LeaveAt(0)))
            {
                Assert.That(ButterflyNetThrow.InNet(NetThrowKind.Caught, t), Is.LessThanOrEqualTo(Math.Max(1f, ButterflyNetThrow.NetScale(NetThrowKind.Caught, t)) + 1e-5f));
                Assert.That(ButterflyNetThrow.InNet(NetThrowKind.Caught, t), Is.GreaterThan(0f));
            }

            Assert.That(ButterflyNetThrow.InNet(NetThrowKind.Caught, ButterflyNetThrow.CloseAt - 0.01f), Is.EqualTo(1f), "pinned where it was while the net comes down");
            Assert.That(ButterflyNetThrow.InNetSize(ButterflyNetThrow.ClosedAt), Is.EqualTo(ButterflyNetThrow.BunchedSize).Within(1e-5f), "squeezed with the net once shut");
            Assert.That(ButterflyNetThrow.BunchedSize, Is.LessThan(0.2f));
            Assert.That(ButterflyNetThrow.InNet(NetThrowKind.Caught, ButterflyNetThrow.ClosedAt), Is.EqualTo(ButterflyNetThrow.ClosedScale).Within(1e-5f), "pulled into its dot");

            (float w0, float s0, float a0) = ButterflyNetThrow.Flight(0f);
            (float w1, _, float a1) = ButterflyNetThrow.Flight(1f);
            Assert.That(w0, Is.EqualTo(0f));
            Assert.That(w1, Is.EqualTo(1f).Within(1e-5f));
            Assert.That(a0, Is.EqualTo(1f));
            Assert.That(a1, Is.EqualTo(0f).Within(1e-5f));
            Assert.That(s0, Is.EqualTo(ButterflyNetThrow.BunchedSize).Within(1e-5f), "bursting out at the size it was squeezed to");
            Assert.That(Times(1f, 0.01f).Select(u => ButterflyNetThrow.Flight(u).Size).Max(), Is.GreaterThan(1f), "a little over its own size on the way");

            (float cx, float cy) = ButterflyNetThrow.ArcControl(400f, 900f, 300f, 200f, 0);
            (float dx, float dy) = ButterflyNetThrow.ArcControl(400f, 900f, 300f, 200f, 1);
            Assert.That(Math.Sign(cx - 350f), Is.Not.EqualTo(Math.Sign(dx - 350f)), "two catches fan out to either side");
            (float sx, float sy) = ButterflyNetThrow.Arc(400f, 900f, cx, cy, 300f, 200f, 0f);
            (float ex, float ey) = ButterflyNetThrow.Arc(400f, 900f, cx, cy, 300f, 200f, 1f);
            Assert.That((sx, sy), Is.EqualTo((400f, 900f)));
            Assert.That(ex, Is.EqualTo(300f).Within(1e-3f));
            Assert.That(ey, Is.EqualTo(200f).Within(1e-3f));
        }
    }
}
