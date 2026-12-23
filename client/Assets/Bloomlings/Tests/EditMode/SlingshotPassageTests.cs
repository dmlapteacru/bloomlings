using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using UnityEngine;
using Sheet = Bloomlings.Client.UI.Design.SlingshotPassageSheet;
using Way = Bloomlings.Client.UI.Design.SlingshotPassage;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Slingshot+'s passage between tables (the owner's word of 2026-12-23, his choice "3", the target): its moments in order, the next number and
    /// reward left time to be read, nothing jumping, nothing of it left once the next table takes taps, on phones and a tablet, for
    /// every table, any of one to five rewards and any stack of things.
    /// </summary>
    public class SlingshotPassageTests
    {
        private const float Frame = 1f / 240f;

        private static readonly TwigSlingAnimation Twig = new TwigSlingAnimation(74, 60f, 40, 603.9f, 696f, 1150f, 6, 22, 37);

        /// <summary>One passage on one screen.</summary>
        private sealed class Case
        {
            public Case(string name, SlingshotRegions page, SlingshotPassageScene scene, Box safe, float width, float height, float u)
            {
                (Name, Page, Scene, Safe, Width, Height, U) = (name, page, scene, safe, width, height, u);
            }

            public string Name { get; }

            public SlingshotRegions Page { get; }

            public SlingshotPassageScene Scene { get; }

            public Box Safe { get; }

            public float Width { get; }

            public float Height { get; }

            public float U { get; }
        }

        private static readonly Lazy<Case[]> s_cases = new Lazy<Case[]>(() => Build().ToArray());

        private static Case[] Cases => s_cases.Value;

        /// <summary>The passages out of every table with one after it, on the smallest phone's shape, two tall phones and a tablet, as the page has them.</summary>
        private static IEnumerable<Case> Build()
        {
            SlingshotPhysicsCheckpoints bar = SlingshotPhysicsCheckpoints.Of(PhysicsItems.Stages);
            foreach ((float w, float h, float top, float bottom) in new[] { (1080f, 2340f, 110f, 63f), (1080f, 1920f, 72f, 0f), (1080f, 2520f, 120f, 70f), (1536f, 2048f, 48f, 32f) })
            {
                Box safe = new Box(0f, top, w, h - bottom);
                float u = DesignTokens.ScaleFor(w, h);
                SlingshotRegions r = SlingshotPhysicsLook.Page(safe, u);
                ProgressBarParts parts = ProgressBarLook.Parts(r.Bar);
                for (int i = 0; i + 1 < PhysicsItems.Stages.Count; i++)
                {
                    var scene = new SlingshotPassageScene(r, w, u, parts.X(bar.Track.At(i, bar.Track.First(i))), r.Bar.CenterY, parts.Checkpoint, SlingshotPhysicsLook.ReleasePouch(r, Twig));
                    yield return new Case(w + "×" + h + ", out of table " + (i + 1), r, scene, safe, w, h, u);
                }
            }
        }

        private static IEnumerable<SlingshotPassageTimes> All => Enumerable.Range(1, Way.Most).Select(Way.Times);

        [Test]
        public void TheMoments_ComeInOrder_AndTheWhole_IsShort()
        {
            SlingshotPassageTimes one = Way.Times(1);
            foreach (SlingshotPassageTimes t in All)
            {
                Assert.That(new[] { t.LeapAt, t.LandAt, t.CheckAt, t.StageTurnAt, t.SinkAt, t.FallAt, t.ScrollAt, t.CatchAt, t.RiseAt, t.RisenAt, t.GoOnAt, t.FlipAt, t.HitAt, t.BurstAt, t.LoadAt(0), t.LoadAt(1), t.LoadAt(2), t.TapsAt, t.Ends }, Is.Ordered.Ascending);
                Assert.That(t.FallAt, Is.GreaterThan(t.LandAt), "the won reward is in its checkpoint before the target falls");
                Assert.That(t.RiseAt, Is.GreaterThanOrEqualTo(t.SunkAt), "the empty table is under the ground before the next one comes up");
                Assert.That(t.GoOnAt, Is.InRange(t.RisenAt, t.FlipAt), "the game goes on while the target hangs still");
                Assert.That(t.GoOnAt, Is.GreaterThan(t.SunkAt + 0.05f), "the empty table is gone by then");
                Assert.That(t.FlipAt - t.ReadableAt, Is.GreaterThanOrEqualTo(0.8f), "time to read the number and the reward");
                Assert.That(t.TapsAt, Is.LessThanOrEqualTo(2.5f), "from the first motion to the next shot");
                Assert.That(t.LoadAt(2), Is.LessThan(t.TapsAt), "everything stands when taps are taken");
                Assert.That(t.Ends - t.TapsAt, Is.LessThanOrEqualTo(0.55f), "little settles after that");
                Assert.That(t.TapsAt - one.TapsAt, Is.InRange(0f, 0.0701f), "several rewards take hardly longer");
                Assert.That(t.LandAt, Is.EqualTo(t.FirstLandAt + (t.Step * (t.Won - 1))).Within(1e-5f));
            }

            Assert.That(Way.Times(0), Is.SameAs(one));
            Assert.That(Way.Times(99), Is.SameAs(Way.Times(Way.Most)));
        }

        [Test]
        public void TheRewards_OneToFive_StandInsideTheMiddleBoard_ApartFromTheWordsAndEachOther()
        {
            for (int count = 1; count <= Way.Most; count++)
            {
                var icons = new List<Box>();
                for (int i = 0; i < count; i++)
                {
                    (float x, float y, float size) = Way.Place(i, count);
                    var icon = Box.FromCenter(x, y + Way.RewardsY, size, size);
                    (float down, float letters, float widest) = Way.Count(size);
                    // The count as wide as it may be, with its outline.
                    var text = Box.FromCenter(x, y + Way.RewardsY + down, widest, letters * 0.85f);
                    Assert.That(Round(icon).Max(Far), Is.LessThanOrEqualTo(Sheet.Bed), count + " rewards: " + i + " is on the board's face");
                    Assert.That(Corners(text).Max(Far), Is.LessThanOrEqualTo(Sheet.Bed + 30f), count + " rewards: the longest count of " + i + " reaches its turned ring at the most");

                    Assert.That(icon.Top, Is.GreaterThan(Way.WordsY + (Way.WordsLetters * 0.35f)), count + " rewards: under the words");
                    Assert.That(icons.All(o => Math.Abs(o.CenterX - icon.CenterX) >= size - 1f || Math.Abs(o.CenterY - icon.CenterY) >= size - 1f), Is.True, count + " rewards: apart");
                    icons.Add(icon);
                }

                Assert.That(icons.Average(b => b.CenterX), Is.EqualTo(0f).Within(1f), count + " rewards: in the middle");
            }

            float words = Way.WordsWidest / 2f, high = -Way.WordsY + (Way.WordsLetters / 2f);
            Assert.That(Math.Sqrt((words * words) + (high * high)), Is.LessThanOrEqualTo(Sheet.Bed + 12f), "the words fit over them");
        }

        [Test]
        public void TheTarget_HangsBetweenTheTimerAndTheSlingshot_OnEveryScreen()
        {
            foreach (Case c in Cases)
            {
                SlingshotPassageScene s = c.Scene;
                SlingshotPassageTimes t = Way.Times(1);
                float rest = t.FlipAt - 0.15f;
                SlingshotPassagePose target = Way.Target(s, t, rest);
                Assert.That(target.Shows && s.K > 0.55f * c.U, Is.True, c.Name + ": big enough to read, " + (s.K / c.U));
                Assert.That(s.Y + (SlingshotPassageScene.TopY * s.K), Is.GreaterThanOrEqualTo(c.Page.Timer.Bottom - 1f), c.Name + ": under the timer");
                Assert.That(s.Y + (SlingshotPassageScene.FootY * s.K), Is.LessThan(SlingshotPhysicsLook.Floor(c.Page)), c.Name + ": over Twig's feet");
                Assert.That(target.X - (Sheet.Radius * s.K), Is.GreaterThanOrEqualTo(0f), c.Name + ": its left edge is on the page");
                Assert.That(target.X + (Sheet.Radius * s.K), Is.LessThanOrEqualTo(c.Width), c.Name + ": its right edge too");
                Assert.That(Math.Abs(Way.Hang(s, t, rest).Drop), Is.LessThan(2f * s.K), c.Name + ": still while it is read");
                SlingshotPassagePose before = Way.Target(s, t, t.FallAt);
                Assert.That(before.Y + (SlingshotPassageScene.FootY * s.K), Is.LessThanOrEqualTo(1f), c.Name + ": it comes from over the screen");
                foreach (int side in new[] { -1, 1 })
                {
                    Assert.That(Way.Rope(s, t, rest, side).X, Is.InRange(0f, c.Width), c.Name + ": both ropes on the page");
                }
            }
        }

        [Test]
        public void Nothing_Jumps()
        {
            foreach (Case c in Cases)
            {
                SlingshotPassageScene s = c.Scene;
                for (int won = 1; won <= Way.Most; won++)
                {
                    SlingshotPassageTimes t = Way.Times(won);
                    for (float p = 0f; p < t.Ends; p += Frame)
                    {
                        SlingshotPassageHang a = Way.Hang(s, t, p), b = Way.Hang(s, t, p + Frame);
                        Assert.That(Math.Abs(b.Drop - a.Drop) / s.K, Is.LessThan(75f), c.Name + ": the target at " + p);
                        Assert.That(Math.Abs(b.Turn - a.Turn) + Math.Abs(b.Sway - a.Sway), Is.LessThan(0.6f), c.Name + ": its swing at " + p);
                        for (int i = 0; i < won; i++)
                        {
                            Step(c, "reward " + i, p, Way.Won(s, t, p, i), Way.Won(s, t, p + Frame, i), 90f);
                        }

                        Step(c, "the sign", p, Way.Sign(s, t, p), Way.Sign(s, t, p + Frame), 75f);
                        Step(c, "the acorn", p, Way.Acorn(s, t, p), Way.Acorn(s, t, p + Frame), 60f * s.Wide);
                        Assert.That(Math.Abs(Way.Veil(t, p + Frame) - Way.Veil(t, p)), Is.LessThan(0.02f));
                        Assert.That(Math.Abs(Way.Scroll(t, p + Frame) - Way.Scroll(t, p)), Is.LessThan(0.03f));
                        Assert.That(Math.Abs(Way.Ground(t, p + Frame) - Way.Ground(t, p)), Is.LessThan(0.03f));
                    }

                    // A won reward ends in its checkpoint, as big as its icon there.
                    SlingshotPassagePose landing = Way.Won(s, t, t.FirstLandAt - 1e-4f, 0);
                    Assert.That(Math.Abs(landing.X - s.SpotX) + Math.Abs(landing.Y - s.SpotY), Is.LessThan(3f * s.U), c.Name + ": it lands in its checkpoint");
                    Assert.That(landing.ScaleX * Way.Place(0, won).Size, Is.InRange(0.7f * s.SpotSize, 1.05f * s.SpotSize), c.Name + ": at the checkpoint's size");

                    // The pieces start where the target was.
                    for (int i = 0; i < Way.BrokenPieces; i++)
                    {
                        SlingshotPassagePose piece = Way.BrokenPiece(s, t, t.BurstAt + 1e-5f, i);
                        SlingshotPassageCell cell = Way.BrokenCell(i);
                        (float x, float y) = Way.Boards(s, Way.Hang(s, t, t.BurstAt), 0f, 0f);
                        Assert.That(Math.Abs(piece.X - x - (cell.X * s.K)) + Math.Abs(piece.Y - y - (cell.Y * s.K)), Is.LessThan(2f * s.K), c.Name + ": piece " + i + " leaves from its place");
                    }
                }
            }
        }

        [Test]
        public void OnceTheNextTableTakesTaps_NothingOfTheTarget_IsLeft()
        {
            foreach (Case c in Cases)
            {
                SlingshotPassageScene s = c.Scene;
                foreach (SlingshotPassageTimes t in All)
                {
                    for (float p = t.TapsAt; p < t.Ends + 0.1f; p += 0.01f)
                    {
                        bool any = Way.Hangs(t, p) || Way.Bursts(t, p) || Way.Sign(s, t, p).Shows || Way.Acorn(s, t, p).Shows || Way.Streak(s, t, p).Shows || Way.Shade(s, t, p).Shows || Way.Cracks(s, t, p).Shows
                            || Way.Blow(s, t, p).Glow.Shows || Way.Blow(s, t, p).Star.Shows || Way.Veil(t, p) > 0f || Enumerable.Range(0, Way.Splinters).Any(i => Way.Splinter(s, t, p, i).Shows) || Enumerable.Range(0, Way.BurstPuffs).Any(i => Way.BurstPuff(s, t, p, i).Shows);
                        Assert.That(any, Is.False, c.Name + ": something of the target at " + p + " of " + t.TapsAt);
                    }

                    // The big pieces are off the page before they fade.
                    float gone = t.TapsAt - 0.05f;
                    int still = Enumerable.Range(0, Way.BrokenPieces).Count(i =>
                    {
                        SlingshotPassagePose piece = Way.BrokenPiece(s, t, gone, i);
                        SlingshotPassageCell cell = Way.BrokenCell(i);
                        float reach = 0.5f * (float)Math.Sqrt((cell.Source.Width * cell.Source.Width) + (cell.Source.Height * cell.Source.Height)) * cell.Scale * piece.ScaleX;
                        return piece.X + reach > 0f && piece.X - reach < c.Width && piece.Y - reach < c.Height && piece.Y + reach > 0f;
                    });
                    Assert.That(still, Is.LessThanOrEqualTo(1), c.Name + ": the pieces leave the page");
                }
            }
        }

        [Test]
        public void TheBar_TakesTheCheck_TurnsItsPlaque_AndScrollsOn_WithNoTraceLeft()
        {
            foreach (SlingshotPassageTimes t in All)
            {
                Assert.That(Way.Check(t, t.LandAt), Is.EqualTo(0f), "no check before the last reward lands");
                Assert.That(Way.Check(t, t.CheckAt + Way.CheckFor), Is.EqualTo(1f).Within(1e-3f));
                Assert.That(Enumerable.Range(0, 100).Max(i => Way.Check(t, t.CheckAt + (i * Way.CheckFor / 100f))), Is.InRange(1.05f, 1.35f), "it pops");
                Assert.That(Way.Landed(t, t.LandAt - 1e-3f), Is.False);
                Assert.That(Way.Landed(t, t.LandAt), Is.True);
                Assert.That(Way.StageTurn(t, t.StageTurnAt), Is.EqualTo((1f, 1f, false)));
                Assert.That(Way.StageTurn(t, t.StageTurnAt + Way.StageTurnFor), Is.EqualTo((1f, 1f, true)));
                Assert.That(Way.Scroll(t, t.LandAt + 0.1f), Is.EqualTo(0f), "the checkpoint takes its check where it stands");
                Assert.That(Way.Scroll(t, t.ScrollAt + Way.ScrollFor), Is.EqualTo(1f));
                Assert.That(t.ScrollAt + Way.ScrollFor, Is.LessThan(t.FlipAt), "the next checkpoint stands before it nods");
                (float alpha, float x, float y, float count) = Way.Spot(t, 0f);
                Assert.That((alpha, x, y, count), Is.EqualTo((1f, 1f, 1f, 1f)), "the checkpoint as the page draws it");
                (alpha, x, y, count) = Way.Spot(t, t.TapsAt);
                Assert.That(alpha == 1f && count == 0f && Math.Abs(x - 1f) < 2e-3f && Math.Abs(y - 1f) < 2e-3f, Is.True, "at rest and without its count");
                Assert.That(Math.Abs(Way.NextSpot(t, t.Ends).Scale - 1f), Is.LessThan(2e-3f));
                Assert.That(Way.NextSpot(t, t.TapsAt).Glow, Is.EqualTo(0f));
            }
        }

        [Test]
        public void TheTables_GoDownAndComeUp_BehindTheGrass_ThatNeverStandsStill()
        {
            foreach (SlingshotPassageTimes t in All)
            {
                foreach (PhysicsStage stage in PhysicsItems.Stages)
                {
                    for (int j = 0; j < stage.Boards.Count; j++)
                    {
                        PhysicsBoard b = stage.Boards[j];
                        float height = b.Y - PhysicsView.FloorY;
                        Assert.That(Way.Sink(t, t.SinkAt, j, b).Deep, Is.EqualTo(0f).Within(1e-4f));
                        Assert.That(Way.Sink(t, t.SunkAt + 0.05f, j, b).Deep, Is.GreaterThan(height), "all of it under the ground before it is left out");
                        Assert.That(Way.OldStands(t, t.SunkAt + 0.05f), Is.False);
                        Assert.That(Way.Rise(t, t.RiseAt + (Way.SecondTable * j), j, b).Deep, Is.GreaterThan(height), "and it comes up from under it");
                        Assert.That(Way.Rise(t, t.GoOnAt, j, b), Is.EqualTo((0f, 1f)), "standing before the game goes on");
                        for (float p = t.SinkAt; p < t.GoOnAt; p += Frame)
                        {
                            Assert.That(Math.Abs(Way.Sink(t, p + Frame, j, b).Deep - Way.Sink(t, p, j, b).Deep), Is.LessThan(0.12f));
                        }
                    }
                }

                // The grass is up while a table goes through the ground, and lies flat before and after.
                foreach (bool shared in new[] { true, false })
                {
                    Assert.That(Way.Grass(t, t.SinkAt - 0.06f, 0, false, shared), Is.EqualTo(0f));
                    Assert.That(Way.Grass(t, t.SinkAt + 0.06f, 0, false, shared), Is.GreaterThan(0.9f), "up before the table is cut by the ground");
                    Assert.That(Way.Grass(t, t.SunkAt, 0, false, shared), Is.GreaterThan(0.9f));
                    Assert.That(Way.Grass(t, t.FlipAt, 0, false, shared), Is.EqualTo(0f));
                    Assert.That(Way.Grass(t, t.RiseAt + 0.15f, 0, false, shared) > 0.9f, Is.EqualTo(shared), "the same grass where one table follows one");
                }

                for (int j = 0; j < 2; j++)
                {
                    Assert.That(Way.Grass(t, t.RiseAt + (Way.SecondTable * j), j, true, false), Is.GreaterThan(0.9f));
                    Assert.That(Way.Grass(t, t.FlipAt, j, true, false), Is.EqualTo(0f));
                }

                // It rustles in every frame it shows: nothing at a table's foot ever halts while the tables change.
                for (float p = t.SinkAt - 0.03f; p < t.RisenAt - 0.02f; p += 1f / 60f)
                {
                    float before = Way.Grass(t, p, 0, false, true), after = Way.Grass(t, p + (1f / 60f), 0, false, true);
                    float moved = Enumerable.Range(0, Way.GrassLayers).Max(l =>
                    {
                        SlingshotPassagePose a = Way.GrassAt(540f, 1700f, 1f, before, p, l, 1f), b = Way.GrassAt(540f, 1700f, 1f, after, p + (1f / 60f), l, 1f);
                        return Math.Abs(b.X - a.X) + (110f * Math.Abs(b.ScaleY - a.ScaleY));
                    });
                    Assert.That(moved, Is.GreaterThan(0.6f), "the grass stands still at " + p);
                }

                (float old, float tables, float things) = Way.Shades(t, 0f, 2);
                Assert.That((old, tables, things), Is.EqualTo((1f, 0f, 0f)));
                (old, tables, things) = Way.Shades(t, t.FlipAt, 2);
                Assert.That((old, tables, things), Is.EqualTo((0f, 1f, 0f)));
                (old, tables, things) = Way.Shades(t, t.LoadAt(2), 2);
                Assert.That(old == 0f && tables < 1e-4f && things > 0.9999f, Is.True, "the shade of the whole at the end");
                Assert.That(Way.Ground(t, t.SinkAt) == 0f && Way.Ground(t, t.RisenAt) == 1f && Way.Shaded(t, t.LoadAt(0) + 0.05f) == 1f, Is.True);
            }

            // The circle a table is cut to is where the grass grows from.
            (float cx, float cy, float radius) = Way.Edge(540f, 1700f, 1f, 1f);
            Assert.That(cx, Is.EqualTo(540f));
            Assert.That(cy + radius, Is.EqualTo(1700f + Sheet.GrassB).Within(3f));
            Assert.That(radius, Is.GreaterThan(4f * Sheet.GrassA));
        }

        [Test]
        public void Twig_ShootsAtTheEye_AndIsBackAtRest_BeforeTheNextTap()
        {
            foreach (SlingshotPassageTimes t in All)
            {
                Assert.That(Way.TwigFrame(t, 0f, Twig), Is.EqualTo(0));
                Assert.That(Way.TwigFrame(t, t.HitAt - Way.AcornFor + 1e-3f, Twig), Is.EqualTo(Twig.ReleaseFrame), "the acorn leaves on his release frame");
                Assert.That(Way.TwigFrame(t, t.TapsAt, Twig), Is.EqualTo(0));
                Assert.That(Way.TwigFrame(t, t.FlipAt - 0.45f, Twig), Is.EqualTo(0).Or.InRange(Twig.EntryFrame, Twig.HoldFrom), "the target is read before he draws");
                int last = 0;
                for (float p = 0f; p < t.TapsAt; p += 1f / 60f)
                {
                    int frame = Way.TwigFrame(t, p, Twig);
                    Assert.That(frame, Is.InRange(0, Twig.Frames - 1));
                    Assert.That(frame == 0 || last == 0 || frame - last is 0 or 1 or 2, Is.True, "no frame of his is skipped: " + last + ", " + frame);
                    last = frame;
                }

                foreach (Case c in Cases)
                {
                    SlingshotPassagePose leaving = Way.Acorn(c.Scene, t, t.HitAt - Way.AcornFor + 1e-5f), hit = Way.Acorn(c.Scene, t, t.HitAt - 1e-5f);
                    Assert.That(Math.Abs(leaving.X - c.Scene.PouchX) + Math.Abs(leaving.Y - c.Scene.PouchY), Is.LessThan(2f * c.U), c.Name + ": from his pouch");
                    Assert.That(Math.Abs(hit.X - c.Scene.X) + Math.Abs(hit.Y - c.Scene.Y), Is.LessThan(12f * c.U), c.Name + ": into the eye's middle");
                }
            }
        }

        [Test]
        public void AnyStack_FallsInThreeLoads_TheLowerFirst_AndStandsStill()
        {
            var random = new System.Random(7);
            for (int round = 0; round < 60; round++)
            {
                int tables = 1 + (round % 2), count = 1 + random.Next(50);
                float[] heights = Enumerable.Range(0, count).Select(_ => (float)random.NextDouble() * 4.5f).ToArray();
                int[] on = Enumerable.Range(0, count).Select(_ => random.Next(tables)).ToArray();
                int[] beats = SlingshotPassageStack.Split(heights, on);
                for (int i = 0; i < count; i++)
                {
                    Assert.That(beats[i], Is.InRange(0, SlingshotPassageStack.Beats - 1));
                    for (int j = 0; j < count; j++)
                    {
                        Assert.That(on[i] != on[j] || heights[i] > heights[j] || beats[i] <= beats[j], Is.True, "what stands lower never lands later");
                    }
                }
            }

            foreach (SlingshotPassageTimes t in All)
            {
                const float High = 60f;
                SlingshotPassageLoad[] loads = Enumerable.Range(0, 2).SelectMany(j => Enumerable.Range(0, SlingshotPassageStack.Beats).Select(b => new SlingshotPassageLoad(b, j, 200f + (400f * j), 500f + (400f * j), 1500f - (200f * b), t.LoadAt(b) + (SlingshotPassageStack.SecondLate * j)))).ToArray();
                var stack = new SlingshotPassageStack(loads, new[] { 1800f, 1800f }, High);
                Assert.That(loads.Min(o => o.LandsAt) - Way.LoadFor, Is.GreaterThanOrEqualTo(t.HitAt - 0.03f), "they come once the acorn strikes");
                for (int i = 0; i < loads.Length; i++)
                {
                    Assert.That(stack.Load(i, loads[i].LandsAt - Way.LoadFor, out _, out _), Is.False, "not there before it falls");
                    Assert.That(stack.Load(i, loads[i].LandsAt - Way.LoadFor + 1e-4f, out float down, out float squash), Is.True);
                    Assert.That(loads[i].Foot + down, Is.LessThan(-High + 5f), "from over the page");
                    float before = down;
                    for (float p = loads[i].LandsAt - Way.LoadFor + Frame; p < t.Ends; p += Frame)
                    {
                        stack.Load(i, p, out down, out squash);
                        Assert.That(Math.Abs(down - before), Is.LessThan(70f), "load " + i + " at " + p);
                        Assert.That(Math.Abs(squash), Is.LessThan(0.17f), "it stays itself");
                        before = down;
                    }

                    Assert.That(Math.Abs(down), Is.LessThan(0.6f), "at rest where it stands");
                    Assert.That(Math.Abs(squash), Is.LessThan(2e-3f));
                }

                Assert.That(Math.Abs(stack.Table(0, t.Ends)), Is.LessThan(1e-3f));
                (float sx, float sy) = Way.Shake(stack, t, t.Ends, 1f);
                Assert.That(Math.Abs(sx) + Math.Abs(sy), Is.LessThan(0.1f), "nothing trembles at the end");
                Assert.That(Way.Shake(stack, t, t.HitAt, 1f), Is.EqualTo((0f, 0f)), "nor before the blow");
                SlingshotPassageDust dust = SlingshotPassageDust.Of(stack, 1f);
                Assert.That(Enumerable.Range(0, dust.Puffs).Any(i => dust.PuffAt(i, t.Ends, out _).Shows), Is.False, "the dust has settled");
            }
        }

        [Test]
        public void ThePartsOfAPicture_DrawTheSameScene_WhateverItIs()
        {
            var random = new System.Random(11);
            for (int round = 0; round < 80; round++)
            {
                int count = 1 + random.Next(60), whose = 1 + random.Next(5);
                int[] keys = Enumerable.Range(0, count).Select(_ => random.Next(whose) - 1).ToArray();
                var boxes = new float[count * 4];
                for (int i = 0; i < count; i++)
                {
                    float l = (float)random.NextDouble() * 6f, b = (float)random.NextDouble() * 6f;
                    (boxes[i * 4], boxes[(i * 4) + 1], boxes[(i * 4) + 2], boxes[(i * 4) + 3]) = (l, b, l + 0.2f + ((float)random.NextDouble() * 1.6f), b + 0.2f + ((float)random.NextDouble() * 1.6f));
                }

                List<(int Key, int[] Drawings)> parts = SlingshotPassageStack.Pictures(keys, boxes);
                int[] order = parts.SelectMany(q => q.Drawings).ToArray();
                Assert.That(order.OrderBy(i => i), Is.EqualTo(Enumerable.Range(0, count)), "every drawing once");
                Assert.That(parts.All(q => q.Drawings.All(i => keys[i] == q.Key) && q.Drawings.SequenceEqual(q.Drawings.OrderBy(i => i))), Is.True, "each part of one load, in its order");
                var at = new int[count];
                for (int i = 0; i < count; i++)
                {
                    at[order[i]] = i;
                }

                for (int i = 0; i < count; i++)
                {
                    for (int j = i + 1; j < count; j++)
                    {
                        bool over = boxes[i * 4] < boxes[(j * 4) + 2] && boxes[(i * 4) + 2] > boxes[j * 4] && boxes[(i * 4) + 1] < boxes[(j * 4) + 3] && boxes[(i * 4) + 3] > boxes[(j * 4) + 1];
                        Assert.That(!over || at[i] < at[j], Is.True, "drawings " + i + " and " + j + " lie over each other and keep their order");
                    }
                }
            }
        }

        [Test]
        public void TheDust_AndTheLeaves_AreGone_BeforeTheTargetBursts()
        {
            foreach (SlingshotPassageTimes t in All)
            {
                var feet = new[] { (300f, 1700f, 0.7f), (800f, 1720f, 0.8f) };
                var dust = new SlingshotPassageDust(t, feet.Take(1).ToArray(), feet, 1f);
                Assert.That(dust.Puffs > 0 && dust.Leaves > 0, Is.True);
                for (int i = 0; i < dust.Leaves; i++)
                {
                    Assert.That(dust.LeafAt(i, t.HitAt, out _).Shows || dust.LeafAt(i, 0f, out _).Shows, Is.False);
                }

                for (int i = 0; i < dust.Puffs; i++)
                {
                    Assert.That(dust.PuffAt(i, t.HitAt, out _).Shows || dust.PuffAt(i, 0f, out _).Shows, Is.False);
                    float most = Enumerable.Range(0, 400).Max(k => dust.PuffAt(i, k * 0.005f, out _).Alpha);
                    Assert.That(most, Is.InRange(0.3f, 0.95f), "each is seen, none is solid");
                }
            }
        }

        [Test]
        public void ThePictures_AreTheirSizes_AndTheirCells_LieApart()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder);
            string notices = File.ReadAllText(Path.Combine(Application.dataPath, "..", "THIRD_PARTY_NOTICES.md"));
            string source = File.ReadAllText(Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "SOURCE.md"));
            long bytes = 0;
            Assert.That(Sheet.Pictures.Length, Is.EqualTo(Sheet.Sizes.Length));
            for (int i = 0; i < Sheet.Pictures.Length; i++)
            {
                string name = Sheet.Pictures[i], file = Path.Combine(folder, name + ".png");
                Assert.That(name, Does.StartWith(OwnerPictures.SlingshotPassagePrefix));
                Assert.That(PngSize(file), Is.EqualTo(Sheet.Sizes[i]), name);
                Assert.That(OwnerPictures.SlotOf(name), Does.StartWith("ui.minigame.slingshot.passage"), name);
                Assert.That(AssetSlots.Has(OwnerPictures.SlotOf(name)), Is.True, name);
                Assert.That(notices, Does.Contain(name + ".png`"), name);
                using (var sha = System.Security.Cryptography.SHA256.Create())
                {
                    Assert.That(source, Does.Contain(string.Concat(sha.ComputeHash(File.ReadAllBytes(file)).Select(b => b.ToString("x2")))), name + "'s record");
                }

                bytes += new FileInfo(file).Length;
            }

            Assert.That(bytes, Is.LessThan(900_000), "the passage's weight");
            SlingshotPassageCell[] cells = typeof(Sheet).GetFields().Where(f => f.FieldType == typeof(SlingshotPassageCell)).Select(f => (SlingshotPassageCell)f.GetValue(null)!).ToArray();
            Assert.That(cells.Length, Is.GreaterThan(25));
            for (int i = 0; i < cells.Length; i++)
            {
                Box a = cells[i].Source;
                (int w, int h) = Sheet.Sizes[cells[i].Picture];
                Assert.That(a.Within(new Box(0f, 0f, w, h)) && a.Width > 8f && a.Height > 8f && cells[i].Scale > 0f, Is.True, a.ToString());
                Assert.That((a.Left % 1f) + (a.Top % 1f) + (a.Right % 1f) + (a.Bottom % 1f), Is.EqualTo(0f), "whole pixels: the phone cuts on them");
                for (int j = i + 1; j < cells.Length; j++)
                {
                    Box b = cells[j].Source;
                    Assert.That(cells[i].Picture != cells[j].Picture || a.Right <= b.Left || b.Right <= a.Left || a.Bottom <= b.Top || b.Bottom <= a.Top, Is.True, a + " and " + b + " would run into each other");
                }
            }
        }

        // ---- Tools ----------------------------------------------------------------------------------------------------------

        private static void Step(Case c, string what, float p, in SlingshotPassagePose a, in SlingshotPassagePose b, float most)
        {
            if (a.Shows && b.Shows)
            {
                Assert.That((Math.Abs(b.X - a.X) + Math.Abs(b.Y - a.Y)) / c.Scene.K, Is.LessThan(most), c.Name + ": " + what + " at " + p);
                Assert.That(Math.Abs(b.ScaleX - a.ScaleX) / c.Scene.K, Is.LessThan(0.16f), c.Name + ": " + what + "'s size at " + p);
            }
        }

        private static (int Width, int Height) PngSize(string file)
        {
            byte[] png = File.ReadAllBytes(file);
            return ((png[16] << 24) | (png[17] << 16) | (png[18] << 8) | png[19], (png[20] << 24) | (png[21] << 16) | (png[22] << 8) | png[23]);
        }

        private static double Far((float X, float Y) at) => Math.Sqrt((at.X * at.X) + (at.Y * at.Y));

        private static IEnumerable<(float X, float Y)> Corners(Box b) => new[] { (b.Left, b.Top), (b.Right, b.Top), (b.Left, b.Bottom), (b.Right, b.Bottom) };

        /// <summary>The outline of an icon: they are all about round in their boxes.</summary>
        private static IEnumerable<(float X, float Y)> Round(Box b) => Enumerable.Range(0, 24).Select(i => (b.CenterX + (b.Width / 2f * (float)Math.Cos(i * Math.PI / 12.0)), b.CenterY + (b.Height / 2f * (float)Math.Sin(i * Math.PI / 12.0))));
    }
}
