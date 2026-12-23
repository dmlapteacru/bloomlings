using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The idle acts of Home's bubbles (the owner's word of 2026-12-23: "super small, just catching the eye a little ... and so from time to
    /// time"): each its own, tiny, over in about a second, at rest before and after, and the bubbles in turns.
    /// </summary>
    public sealed class BubbleIdleTests
    {
        private static IEnumerable<string?> Parts(BubbleAct act) => act.Moves.Select(m => m.Part).Distinct();

        [Test]
        public void EveryPicturesAct_NamesItsOwnParts_AndIsShort()
        {
            foreach (BubbleRig rig in BubbleIdleSheet.Rigs)
            {
                Assert.That(BubbleIdle.Of(rig.Picture), Is.Not.SameAs(BubbleIdle.Nod), rig.Picture + " has an act");
            }

            foreach (BubbleAct act in BubbleIdle.Acts.Append(BubbleIdle.Nod))
            {
                Assert.That(act.Seconds, Is.InRange(0.5f, 1.3f), act.Picture);
                BubbleRig? rig = BubbleIdle.Rig(act.Picture);
                IEnumerable<string?> named = Parts(act).Concat(act.Lights.SelectMany(l => new[] { l.Part, l.With })).Where(n => n != null);
                foreach (string? name in named)
                {
                    Assert.That(rig, Is.Not.Null, act.Picture);
                    Assert.That(rig!.IndexOf(name!), Is.GreaterThanOrEqualTo(0), act.Picture + ": " + name);
                }
            }
        }

        [Test]
        public void EveryMove_IsTiny_NeverJumps_AndEndsAtRest()
        {
            const float step = 1f / 240f;
            foreach (BubbleAct act in BubbleIdle.Acts.Append(BubbleIdle.Nod))
            {
                foreach (string? part in Parts(act))
                {
                    string what = act.Picture + ": " + part;
                    BubblePose last = BubblePose.Rest;
                    for (float t = -0.1f; t < act.Seconds + 0.1f; t += step)
                    {
                        BubblePose p = BubbleIdle.Pose(act, part, t);
                        Assert.That(Math.Abs(p.Turn), Is.LessThanOrEqualTo(15f), what);
                        Assert.That(p.ScaleX, Is.InRange(0.6f, 1.1f), what);
                        Assert.That(p.ScaleY, Is.InRange(0.9f, 1.15f), what);
                        Assert.That(Math.Max(Math.Abs(p.Right), Math.Abs(p.Down)), Is.LessThanOrEqualTo(0.08f), what);
                        Assert.That(Math.Abs(p.Turn - last.Turn), Is.LessThan(1.5f), what);
                        Assert.That(Math.Abs(p.ScaleX - last.ScaleX) + Math.Abs(p.ScaleY - last.ScaleY), Is.LessThan(0.03f), what);
                        Assert.That(Math.Abs(p.Down - last.Down), Is.LessThan(0.005f), what);
                        last = p;
                    }

                    Assert.That(BubbleIdle.Pose(act, part, 0f).AtRest && BubbleIdle.Pose(act, part, act.Seconds).AtRest, Is.True, what);
                    if (part == null)
                    {
                        Assert.That(act.Moves.Where(m => m.Part == null).All(m => Math.Abs(m.Turn) <= 4f && Math.Abs(m.Down) <= 0.05f), Is.True, what + ": a whole picture moves even less");
                    }
                }
            }
        }

        [Test]
        public void TheBubbles_TakeTurns_OneOrTwoAtATime_NeverNeighboursInARow()
        {
            for (int count = 1; count <= 24; count++)
            {
                int[] turns = Enumerable.Range(0, count).Select(i => BubbleIdle.Turn(i, count)).ToArray();
                Assert.That(turns.OrderBy(t => t), Is.EqualTo(Enumerable.Range(0, count)), "each its own turn of " + count);
                if (count >= 7)
                {
                    for (int i = 1; i < count; i++)
                    {
                        Assert.That(Math.Abs(turns[i] - turns[i - 1]), Is.GreaterThan(1), "neighbours of " + count);
                    }
                }

                var acted = new HashSet<int>();
                for (float t = 0f; t < BubbleIdle.FirstAfter + (2f * BubbleIdle.Cycle(count)); t += 0.05f)
                {
                    int busy = 0;
                    for (int i = 0; i < count; i++)
                    {
                        float since = BubbleIdle.Since(t, i, count, false);
                        if (since > 0f && since < 1.25f)
                        {
                            busy++;
                            acted.Add(i);
                        }
                    }

                    Assert.That(busy, Is.LessThanOrEqualTo(2), count + " bubbles at " + t);
                    Assert.That(t >= BubbleIdle.FirstAfter || busy == 0, Is.True, "nothing before the first turn");
                }

                Assert.That(acted.Count, Is.EqualTo(count));
            }
        }

        [Test]
        public void ABubbleThatCalls_PlaysMoreOften_WithASmallHop()
        {
            int Starts(bool calling)
            {
                int n = 0;
                float last = -1f;
                for (float t = 0f; t < 120f; t += 0.02f)
                {
                    float since = BubbleIdle.Since(t, 5, 16, calling);
                    n += since >= 0f && (last < 0f || since < last) ? 1 : 0;
                    last = since;
                }

                return n;
            }

            Assert.That(Starts(true), Is.GreaterThan(Starts(false) * 2));
            Assert.That(BubbleIdle.Hop(BubbleIdle.CallHopSeconds / 2f), Is.EqualTo(BubbleIdle.CallHop).Within(0.0001f));
            Assert.That(BubbleIdle.CallHop, Is.LessThanOrEqualTo(0.06f));
            Assert.That(BubbleIdle.Hop(-1f) + BubbleIdle.Hop(0f) + BubbleIdle.Hop(BubbleIdle.CallHopSeconds + 0.01f), Is.EqualTo(0f));
        }

        [Test]
        public void AGlint_CrossesOnce_FromNothingToNothing()
        {
            float Most(float u)
            {
                float most = 0f;
                for (int i = 0; i <= 10; i++)
                {
                    for (int j = 0; j <= 10; j++)
                    {
                        most = Math.Max(most, BubbleIdle.GlintAt(i / 10f, j / 10f, u));
                    }
                }

                return most;
            }

            Assert.That(Most(0f), Is.EqualTo(0f));
            Assert.That(Most(1f), Is.EqualTo(0f));
            Assert.That(Most(0.5f), Is.InRange(0.5f, BubbleIdle.GlintPeak + 0.001f));
            Assert.That(BubbleIdle.GlintAt(0f, 0.5f, 0.35f), Is.GreaterThan(BubbleIdle.GlintAt(1f, 0.5f, 0.35f)), "from the left");
            Assert.That(BubbleIdle.GlintAt(1f, 0.5f, 0.65f), Is.GreaterThan(BubbleIdle.GlintAt(0f, 0.5f, 0.65f)), "to the right");
        }

        [Test]
        public void TheSheetsCells_LieInIt_ApartFromEachOther_AndTheirPlacesInThePicture()
        {
            var sheet = new Box(0f, 0f, BubbleIdleSheet.Width, BubbleIdleSheet.Height);
            var cells = new List<Box> { BubbleIdleSheet.Star, BubbleIdleSheet.Glow, BubbleIdleSheet.Bead };
            foreach (BubbleRig rig in BubbleIdleSheet.Rigs)
            {
                var picture = new Box(-1f, -1f, rig.Width + 1f, rig.Height + 1f);
                Assert.That(rig.At.Within(picture), Is.True, rig.Picture);
                Assert.That((rig.Cell.Width, rig.Cell.Height), Is.EqualTo((rig.At.Width, rig.At.Height)), rig.Picture);
                cells.Add(rig.Cell);
                foreach (BubblePart part in rig.Parts)
                {
                    Assert.That(part.At.Within(picture), Is.True, rig.Picture + ": " + part.Name);
                    Assert.That((part.Cell.Width, part.Cell.Height), Is.EqualTo((part.At.Width, part.At.Height)), rig.Picture + ": " + part.Name);
                    cells.Add(part.Cell);
                }
            }

            for (int i = 0; i < cells.Count; i++)
            {
                Assert.That(cells[i].Within(sheet), Is.True);
                for (int j = 0; j < i; j++)
                {
                    Box a = cells[i], b = cells[j];
                    Assert.That(a.Right + 4f <= b.Left || b.Right + 4f <= a.Left || a.Bottom + 4f <= b.Top || b.Bottom + 4f <= a.Top, Is.True, a + " and " + b);
                }
            }
        }
    }
}
