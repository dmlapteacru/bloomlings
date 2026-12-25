using System;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>The shared curves (<see cref="Motion"/>): safe at any time, at rest at their ends, without jumps.</summary>
    public sealed class MotionTests
    {
        private static readonly (string Name, Func<float, float> Curve, float First, float Last)[] Shares =
        {
            ("Smooth", Motion.Smooth, 0f, 1f), ("Out", Motion.Out, 0f, 1f), ("In", Motion.In, 0f, 1f), ("Back", k => Motion.Back(k), 0f, 1f), ("Clamp01", Motion.Clamp01, 0f, 1f),
        };

        [Test]
        public void EveryShare_HoldsItsEnds_AndNeverJumps()
        {
            foreach ((string name, Func<float, float> curve, float first, float last) in Shares)
            {
                Assert.That(curve(-3f), Is.EqualTo(first).Within(1e-5f), name + " before its start");
                Assert.That(curve(0f), Is.EqualTo(first).Within(1e-5f), name + " at its start");
                Assert.That(curve(1f), Is.EqualTo(last).Within(1e-5f), name + " at its end");
                Assert.That(curve(9f), Is.EqualTo(last).Within(1e-5f), name + " long after");
                for (int i = 0; i < 240; i++)
                {
                    Assert.That(Math.Abs(curve((i + 1) / 240f) - curve(i / 240f)), Is.LessThan(0.025f), name + " at " + i);
                }
            }
        }

        [Test]
        public void ASpan_IsTheShareOfItsTime()
        {
            Assert.That(Motion.Span(1.5f, 1f, 2f), Is.EqualTo(0.25f).Within(1e-6f));
            Assert.That(Motion.Span(0f, 1f, 2f), Is.EqualTo(0f));
            Assert.That(Motion.Span(9f, 1f, 2f), Is.EqualTo(1f));
            Assert.That(Motion.Span(1f, 1f, 0f), Is.EqualTo(1f), "no length: over at once");
            Assert.That(Motion.Glide(2f, 1f, 2f), Is.EqualTo(0.5f).Within(1e-6f));
        }

        [Test]
        public void ARingAndARock_BeginAndEndAtRest()
        {
            foreach (Func<float, float> move in new Func<float, float>[] { t => Motion.Ring(t, 10f, 2.5f, 1f), t => Motion.Rock(t, 10f, 2.5f, 1f) })
            {
                Assert.That(move(-0.1f), Is.EqualTo(0f));
                Assert.That(move(0f), Is.EqualTo(0f));
                Assert.That(move(1f), Is.EqualTo(0f));
                float most = 0f;
                for (int i = 0; i <= 600; i++)
                {
                    float a = move(-0.1f + (i / 500f)), b = move(-0.1f + ((i + 1) / 500f));
                    most = Math.Max(most, Math.Abs(a));
                    Assert.That(Math.Abs(b - a), Is.LessThan(0.35f), "no jump at " + i);
                }

                Assert.That(most, Is.InRange(3f, 10f));
            }
        }

        [Test]
        public void AHop_StartsAndLandsWhereItShould_HighestInItsMiddle()
        {
            Assert.That(Motion.Hop(1f, 2f, 5f, 4f, 3f, 0f), Is.EqualTo((1f, 2f)));
            Assert.That(Motion.Hop(1f, 2f, 5f, 4f, 3f, 1f), Is.EqualTo((5f, 4f)));
            Assert.That(Motion.Hop(1f, 2f, 5f, 4f, 3f, 0.5f), Is.EqualTo((3f, 0f)), "three over the line's middle, y down");
        }

        [Test]
        public void EachThingsNumber_IsItsOwn_AndAlwaysTheSame()
        {
            float sum = 0f, least = 1f, most = 0f;
            for (int i = 0; i < 2000; i++)
            {
                float v = Motion.Vary(7, i, 1);
                Assert.That(v, Is.EqualTo(Motion.Vary(7, i, 1)));
                Assert.That(v, Is.InRange(0f, 1f));
                (sum, least, most) = (sum + v, Math.Min(least, v), Math.Max(most, v));
            }

            Assert.That(sum / 2000f, Is.EqualTo(0.5f).Within(0.03f));
            Assert.That(least, Is.LessThan(0.01f));
            Assert.That(most, Is.GreaterThan(0.99f));
            Assert.That(Motion.Vary(7, 3, 1), Is.Not.EqualTo(Motion.Vary(7, 3, 2)));
            Assert.That(Motion.Vary(7, 3, 1), Is.Not.EqualTo(Motion.Vary(8, 3, 1)));
        }
    }
}
