using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>Digging a bed of Sprig's Garden (the owner's word of 2026-12-22): its moments in order, nothing jumping, nothing left over.</summary>
    public class SprigGardenDigTests
    {
        private static readonly (float X, float Y) Left = SprigGardenDig.Landing((x, y) => false, (x, y) => false);

        /// <summary>Every place a clod may come down: past each seam, and on a corner with gems all round.</summary>
        private static IEnumerable<(float X, float Y)> Landings()
        {
            foreach ((int fx, int fy) in new[] { (-1, 0), (0, -1), (0, 1), (1, 0), (9, 9) })
            {
                yield return SprigGardenDig.Landing((x, y) => false, (x, y) => (x, y) != (fx, fy));
            }
        }

        [Test]
        public void TheMoments_ComeInOrder_AndTheGemIsOutWellBeforeTheEnd()
        {
            float[] moments =
            {
                0f, SprigGardenDig.HitAt, SprigGardenDig.LooseAt, SprigGardenDig.DeepAt, SprigGardenDig.LiftAt, SprigGardenDig.GemPeekAt, SprigGardenDig.FreeAt,
                SprigGardenDig.GemPopAt, SprigGardenDig.GemOutAt, SprigGardenDig.TrowelGoneAt, SprigGardenDig.LandAt, SprigGardenDig.Seconds,
            };
            Assert.That(moments, Is.Ordered.Ascending);
            Assert.That(moments.Distinct().Count(), Is.EqualTo(moments.Length));
            Assert.That(SprigGardenDig.Seconds, Is.LessThan(1f), "a small animation");
        }

        [Test]
        public void TheTrowel_SwingsBack_ThenGoesIntoTheTappedBed_AndLeaves()
        {
            Assert.That(SprigGardenDig.Trowel(-0.01f).Alpha, Is.EqualTo(0f));
            Assert.That(SprigGardenDig.Trowel(SprigGardenDig.TrowelGoneAt).Alpha, Is.EqualTo(0f));
            DigPose start = SprigGardenDig.Trowel(0.001f), back = SprigGardenDig.Trowel(0.068f), hit = SprigGardenDig.Trowel(SprigGardenDig.HitAt), deep = SprigGardenDig.Trowel(SprigGardenDig.DeepAt);
            Assert.That(back.Y, Is.LessThan(start.Y), "it swings back");
            Assert.That((hit.X, hit.Y), Is.EqualTo((SprigGardenDig.SlitX, SprigGardenDig.SlitY)).Using<(float, float)>((a, b) => Math.Abs(a.Item1 - b.Item1) + Math.Abs(a.Item2 - b.Item2) < 1e-3f), "its tip at the slit");
            Assert.That(Math.Abs(hit.X) < 0.3f && Math.Abs(hit.Y) < 0.3f, Is.True, "inside the tapped bed");
            Assert.That(Math.Abs(deep.X) < 0.5f && Math.Abs(deep.Y) < 0.5f, Is.True, "and still inside it at its deepest");
            Assert.That(deep.Y, Is.GreaterThan(hit.Y + 0.3f), "going in");
        }

        [Test]
        public void NothingJumps_FromFrameToFrame()
        {
            // At 120 frames a second no piece moves further than its quickest leg allows, so no picture leaps when its keys change.
            const float dt = 1f / 120f;
            for (float t = 0f; t < SprigGardenDig.Seconds; t += dt)
            {
                Near(SprigGardenDig.Trowel(t), SprigGardenDig.Trowel(t + dt), 0.24f, 12f, "the trowel at " + t);
                Near(SprigGardenDig.Trowel(SprigGardenDig.TrowelTime(t, t - 0.2f)), SprigGardenDig.Trowel(SprigGardenDig.TrowelTime(t + dt, t + dt - 0.2f)), 0.30f, 18f, "the trowel hurried off at " + t);
                Near(SprigGardenDig.Gem(t), SprigGardenDig.Gem(t + dt), 0.03f, 5f, "the gem at " + t);
                Near(SprigGardenDig.Corner(0, t), SprigGardenDig.Corner(0, t + dt), 0.03f, 5f, "a corner at " + t);
                foreach ((float X, float Y) landing in Landings())
                {
                    Near(SprigGardenDig.Clod(t, landing), SprigGardenDig.Clod(t + dt, landing), 0.11f, 12f, "the clod to " + landing + " at " + t);
                }
            }

            foreach ((float X, float Y) landing in Landings())
            {
                Near(SprigGardenDig.Clod(SprigGardenDig.LandAt - 1e-3f, landing), SprigGardenDig.Splat(SprigGardenDig.LandAt, landing), 0.03f, 3f, "the clod on the ground at " + landing);
            }
        }

        private static void Near(DigPose a, DigPose b, float far, float turn, string what)
        {
            if (a.Alpha <= 0f || b.Alpha <= 0f)
            {
                return;
            }

            Assert.That(Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y), Is.LessThan(far), what);
            Assert.That(Math.Abs(a.Turn - b.Turn), Is.LessThan(turn), what + ": its turn");
            Assert.That(Math.Abs(a.Scale - b.Scale), Is.LessThan(0.12f), what + ": its size");
        }

        [Test]
        public void TheClod_LiesInTheBed_UntilTheBladeLiftsIt_ThenComesDownOnASeamWithNoGem()
        {
            DigPose lying = SprigGardenDig.Clod(SprigGardenDig.HitAt, Left);
            Assert.That((lying.X, lying.Y, lying.Turn, lying.Scale), Is.EqualTo((SprigGardenDig.PieceX, SprigGardenDig.PieceY, 0f, 1f)), "the crust exactly where the tile shows it");
            DigPose down = SprigGardenDig.Clod(SprigGardenDig.LandAt - 1e-4f, Left);
            Assert.That(Math.Abs(down.X - Left.X) + Math.Abs(down.Y - Left.Y), Is.LessThan(0.01f));
            Assert.That(SprigGardenDig.Clod(SprigGardenDig.LandAt, Left).Alpha, Is.EqualTo(0f), "crumbs from here on");
            Assert.That(Left.X, Is.LessThan(-0.6f), "to the left first");
        }

        [Test]
        public void TheClod_FallsNeitherOnAGem_NorOnTheWoodenFrame()
        {
            static bool No(int x, int y) => false;
            Assert.That(SprigGardenDig.Landing(No, (x, y) => (x, y) == (-1, 0)).Y, Is.LessThan(-0.6f), "a gem at the left: up");
            Assert.That(SprigGardenDig.Landing(No, (x, y) => (x, y) == (-1, 0) || (x, y) == (0, -1)).Y, Is.GreaterThan(0.6f), "at the left and above: down");
            Assert.That(SprigGardenDig.Landing(No, (x, y) => (x, y) != (1, 0)).X, Is.GreaterThan(0.6f), "everywhere but at the right: right");
            Assert.That(SprigGardenDig.Landing((x, y) => x < 0, No).Y, Is.LessThan(-0.6f), "the leftmost column: up, not onto the frame");
            Assert.That(SprigGardenDig.Landing((x, y) => x < 0 || y < 0, No).Y, Is.GreaterThan(0.6f), "the top left bed: down");
            foreach ((int ox, int oy) in new[] { (-1, -1), (1, -1), (-1, 1), (1, 1) })
            {
                // A corner bed with gems on both its sides: the one corner that lies in the garden.
                (float x, float y) = SprigGardenDig.Landing((dx, dy) => dx == ox || dy == oy, (dx, dy) => true);
                Assert.That((Math.Sign(x), Math.Sign(y)), Is.EqualTo((-ox, -oy)), ox + " " + oy);
                Assert.That(Math.Abs(x) + Math.Abs(y), Is.EqualTo(1f).Within(1e-5f), "where four beds meet");
            }
        }

        [Test]
        public void TheGem_LiesInTheEarth_ThenHopsOutPastItsSize_AndRests()
        {
            Assert.That(SprigGardenDig.Gem(SprigGardenDig.GemPeekAt - 0.01f).Scale, Is.EqualTo(0f));
            Assert.That(SprigGardenDig.Gem(SprigGardenDig.GemPopAt - 0.01f).Scale, Is.InRange(0.5f, 0.65f), "small between the earth");
            Assert.That(SprigGardenDig.GemShade(SprigGardenDig.GemPopAt - 0.03f), Is.EqualTo(1f));
            Assert.That(Enumerable.Range(0, 30).Max(i => SprigGardenDig.Gem(SprigGardenDig.GemPopAt + (i * 0.01f)).Scale), Is.InRange(1.03f, 1.2f), "a little past full");
            Assert.That(SprigGardenDig.Gem(SprigGardenDig.GemOutAt).Scale, Is.GreaterThan(0.9f), "there once the shape counts as found");
            DigPose rest = SprigGardenDig.Gem(SprigGardenDig.Seconds);
            Assert.That((rest.X, rest.Y, rest.Turn, rest.Scale, rest.SquashX, rest.SquashY), Is.EqualTo((0f, 0f, 0f, 1f, 1f, 1f)));
            Assert.That(SprigGardenDig.GemShade(SprigGardenDig.Seconds), Is.EqualTo(0f));
        }

        [Test]
        public void EveryCrumb_IsGone_WhenTheDigEnds()
        {
            float end = SprigGardenDig.Seconds;
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    Assert.That(Enumerable.Range(0, SprigGardenDig.Mound).All(i => Shown(SprigGardenDig.MoundCrumb(i, end, x, y)) < 0.01f), Is.True);
                    Assert.That(Enumerable.Range(0, SprigGardenDig.Spray).All(i => Shown(SprigGardenDig.SprayCrumb(i, end, x, y)) < 0.01f), Is.True);
                    Assert.That(Enumerable.Range(0, SprigGardenDig.Trail).All(i => Shown(SprigGardenDig.TrailCrumb(i, end, x, y, Left)) < 0.01f), Is.True);
                    Assert.That(Enumerable.Range(0, SprigGardenDig.Burst).All(i => Shown(SprigGardenDig.BurstCrumb(i, end, x, y, Left)) < 0.01f), Is.True);
                    foreach (bool gem in new[] { false, true })
                    {
                        Assert.That(Enumerable.Range(0, SprigGardenDig.Cover).All(i => Shown(SprigGardenDig.CoverCrumb(i, end, x, y, gem)) < 0.01f), Is.True, "over " + (gem ? "a gem" : "an empty pit"));
                    }
                }
            }

            Assert.That(SprigGardenDig.Give(end), Is.EqualTo((1f, 1f, 0f)));
            Assert.That(SprigGardenDig.Push(end), Is.EqualTo(0f));
            Assert.That(SprigGardenDig.Tile(end), Is.EqualTo(0f));
            Assert.That(SprigGardenDig.Tile(0f), Is.EqualTo(1f));
            Assert.That(SprigGardenDig.Dust(0, end, Left).Alpha, Is.EqualTo(0f));
            Assert.That(SprigGardenDig.Dust(1, end, Left).Alpha, Is.EqualTo(0f));
            Assert.That(SprigGardenDig.Shadow(end, Left).Alpha, Is.EqualTo(0f));
            Assert.That(SprigGardenDig.Splat(end, Left).Alpha, Is.EqualTo(0f));
            Assert.That(SprigGardenDig.Cracks(end).Alpha, Is.EqualTo(0f));
            Assert.That(SprigGardenDig.Corner(0, end).Alpha + SprigGardenDig.Corner(1, end).Alpha, Is.EqualTo(0f));
            Assert.That(SprigGardenDig.Trowel(end).Alpha, Is.EqualTo(0f));
            Assert.That(Enumerable.Range(0, SprigGardenDig.Glints).Max(i => SprigGardenDig.Glint(i, end).Size), Is.LessThan(1e-3f));
        }

        private static float Shown((DigPose Pose, int Crumb) c)
        {
            Assert.That(c.Crumb, Is.InRange(0, SprigGardenDigSheet.Crumbs.Length - 1));
            return c.Pose.Alpha * c.Pose.Scale;
        }

        [Test]
        public void AnotherTap_SendsTheTrowelOffSooner_WithoutAJump()
        {
            float t = SprigGardenDig.FreeAt + 0.1f;
            Assert.That(SprigGardenDig.TrowelTime(t, -1f), Is.EqualTo(t), "no other tap");
            Assert.That(SprigGardenDig.TrowelTime(t, 0f), Is.EqualTo(t), "just tapped: from where it is");
            Assert.That(SprigGardenDig.TrowelTime(t, 0.05f), Is.EqualTo(t + 0.04f).Within(1e-5f));
            Assert.That(SprigGardenDig.TrowelTime(SprigGardenDig.LiftAt, 0.2f), Is.EqualTo(SprigGardenDig.LiftAt), "its scoop is never cut short");
            Assert.That(SprigGardenDig.TrowelTime(t, 5f), Is.EqualTo(t + 0.08f).Within(1e-5f), "only its way out is quicker");
        }

        [Test]
        public void TheSheetsCells_LieInIt_ApartFromEachOther()
        {
            byte[] png = File.ReadAllBytes(Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder, OwnerPictures.GardenDig + ".png"));
            Assert.That(((png[16] << 24) | (png[17] << 16) | (png[18] << 8) | png[19], (png[20] << 24) | (png[21] << 16) | (png[22] << 8) | png[23]), Is.EqualTo((SprigGardenDigSheet.Width, SprigGardenDigSheet.Height)));
            Box[] cells = typeof(SprigGardenDigSheet).GetFields().Where(f => f.FieldType == typeof(Box)).Select(f => (Box)f.GetValue(null)!).ToArray();
            Assert.That(cells.Length, Is.EqualTo(20));
            var sheet = new Box(0f, 0f, SprigGardenDigSheet.Width, SprigGardenDigSheet.Height);
            for (int i = 0; i < cells.Length; i++)
            {
                Assert.That(cells[i].Within(sheet), Is.True);
                for (int k = i + 1; k < cells.Length; k++)
                {
                    bool apart = cells[i].Right < cells[k].Left || cells[k].Right < cells[i].Left || cells[i].Bottom < cells[k].Top || cells[k].Bottom < cells[i].Top;
                    Assert.That(apart, Is.True, i + " and " + k);
                }
            }
        }
    }
}
