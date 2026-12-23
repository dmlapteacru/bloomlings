using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using UnityEngine;
using Sheet = Bloomlings.Client.UI.Design.SprigGardenPassageSheet;
using Way = Bloomlings.Client.UI.Design.SprigGardenPassage;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Sprig's Garden's passage between gardens (the owner's word of 2026-12-23, his choice "passage 1"): its moments in order, the check
    /// and the sign left time to be seen, nothing jumping, nothing over the beds once they take taps, nothing left at its end, on
    /// phones and a tablet, for every garden.
    /// </summary>
    public class SprigGardenPassageTests
    {
        /// <summary>One passage on one screen: its scene, the safe area and the next garden's beds, all in reference units.</summary>
        private sealed class Case
        {
            public Case(string name, PassageScene scene, Box safe, SprigGardenRegions next, float u)
            {
                (Name, Scene, Safe, Beds) = (name, scene, safe, Over(SprigGardenLook.Grid(next), u));
            }

            public string Name { get; }

            public PassageScene Scene { get; }

            public Box Safe { get; }

            public Box Beds { get; }
        }

        private static readonly Lazy<Case[]> s_cases = new Lazy<Case[]>(() => Build().ToArray());

        private static Case[] Cases => s_cases.Value;

        /// <summary>The passages out of the first five gardens on the smallest phone's shape, two tall phones and a tablet, their boxes as the page has them.</summary>
        private static IEnumerable<Case> Build()
        {
            var game = new SprigGardenGame();
            var bar = new SlingshotPhysicsCheckpoints(GardenStages.Rewards(GardenStages.All));
            foreach ((float w, float h, float top, float bottom) in new[] { (1080f, 2340f, 110f, 63f), (1080f, 1920f, 72f, 0f), (1080f, 2520f, 120f, 70f), (1536f, 2048f, 48f, 32f) })
            {
                var safe = new Box(0f, top, w, h - bottom);
                float u = DesignTokens.ScaleFor(w, h);
                for (int i = 0; i + 1 < GardenStages.All.Count; i++)
                {
                    GardenStage done = GardenStages.All[i], next = GardenStages.All[i + 1];
                    SprigGardenRegions a = SprigGardenLook.Page(safe, u, done.Width, done.Height, game.FitColumns, game.FitRows), b = SprigGardenLook.Page(safe, u, next.Width, next.Height, game.FitColumns, game.FitRows);
                    ProgressBarParts parts = ProgressBarLook.Parts(a.Bar);
                    float spot = parts.X(bar.Track.At(i, bar.Track.First(i)));
                    var scene = new PassageScene(w / u, h / u, Over(b.Board, u), Over(a.Board, u), spot / u, a.Bar.CenterY / u, parts.Checkpoint / u, Over(b.Shovel, u), Over(SprigGardenLook.Tool(b.Shovel).Icon, u));
                    yield return new Case(w + "×" + h + ", out of garden " + (i + 1), scene, Over(safe, u), b, u);
                }
            }
        }

        private static Box Over(Box b, float u) => new Box(b.Left / u, b.Top / u, b.Right / u, b.Bottom / u);

        [Test]
        public void TheMoments_ComeInOrder_AndTheWhole_IsShort()
        {
            float[] moments =
            {
                Way.HoldEnds, Way.EarthAt, Way.CrouchAt, Way.FlyAt, Way.LandAt, Way.CheckWholeAt, Way.SurgeAt, Way.SignFrom, Way.HeapAt, Way.ShutAt, Way.SignHitAt, Way.SproutsAt, Way.ReadableAt, Way.WormAt,
                Way.TrowelFrom, Way.StabAt, Way.LeverAt, Way.BiteAt, Way.Stab2At, Way.Lever2At, Way.Bite2At, Way.StageTurnAt, Way.ShapesAt, Way.TapsAt, Way.OpenAt, Way.CardAt, Way.Seconds,
            };
            Assert.That(moments, Is.Ordered.Ascending);
            Assert.That(moments.Distinct().Count(), Is.EqualTo(moments.Length));
            Assert.That(Way.TapsAt - Way.HoldEnds, Is.LessThanOrEqualTo(2.6f + 1e-4f), "from the first motion to the next bed");
            Assert.That(Way.TapsAt, Is.LessThanOrEqualTo(3f), "from the last gem to the next bed");
            Assert.That(Way.Seconds - Way.TapsAt, Is.LessThan(0.5f), "little settles after that");
            Assert.That(Way.StageOnAt, Is.InRange(Way.BiteAt, Way.StageTurnAt), "the bar goes on once the earth opens");
            Assert.That(Way.Shut(Way.ShutAt - 0.001f) || Way.Shut(Way.BiteAt), Is.False);
            Assert.That(Way.Shut(Way.ShutAt) && Way.Shut(Way.BiteAt - 0.001f), Is.True);
        }

        [Test]
        public void TheSign_StandsStill_LongEnoughToBeRead()
        {
            for (int count = 1; count <= RewardRow.Most; count++)
            {
                Assert.That(Way.StabAt - Way.ReadableAt - Way.RewardLate(count - 1, count), Is.GreaterThanOrEqualTo(0.8f - 1e-4f), "\"Next reward\", its " + count + " and the shapes need most of a second");
            }

            foreach (Case c in Cases)
            {
                PassageSign first = Way.Sign(c.Scene, Way.ReadableAt + 0.1f);
                for (float t = Way.ReadableAt; t < Way.StabAt; t += 1f / 60f)
                {
                    PassageSign sign = Way.Sign(c.Scene, t);
                    Assert.That((sign.X, sign.Y), Is.EqualTo((first.X, first.Y)), c.Name + ": the post stands");
                    Assert.That(Math.Abs(sign.Turn), Is.LessThan(1f), c.Name + ": it only sways");
                    Assert.That(Math.Abs(sign.Board) + Math.Abs(sign.Plank) + Math.Abs(sign.Title), Is.LessThan(5f), c.Name + " at " + t);
                    Assert.That(Way.Reward(t, 0f, chest: false, count: true).Scale, Is.EqualTo(1f).Within(0.03f), "the reward and its count at " + t);
                }
            }
        }

        [Test]
        public void TheCheck_StandsWhole_AFifthOfASecondBeforeTheEarthReachesIt()
        {
            Assert.That(Way.Check(Way.LandAt - 0.001f), Is.EqualTo(0f), "no check before the reward lands");
            Assert.That(Way.Check(Way.CheckWholeAt), Is.EqualTo(1f).Within(0.001f));
            foreach (Case c in Cases)
            {
                PassageScene s = c.Scene;
                float k = s.SpotSize / 122f, x = s.SpotX + (41f * k), y = s.SpotY + (43f * k), r = 30f * k;
                for (float t = Way.CheckWholeAt; t <= Way.CheckWholeAt + 0.2f; t += 1f / 240f)
                {
                    Assert.That(Way.Check(t), Is.EqualTo(1f).Within(0.06f), "it stands at " + t);
                    Box hole = Way.Hole(s, t)!.Value;
                    foreach ((float dx, float dy) in new[] { (-r, -r), (r, -r), (-r, r), (r, r) })
                    {
                        Assert.That(Inside(hole, x + dx, y + dy), Is.True, c.Name + ": the lip at " + t);
                    }

                    for (int i = 0; i < PassageScene.ClodCount; i++)
                    {
                        PassagePose clod = Way.Clod(s, i, t, hole);
                        PassageCell cell = Sheet.Clods[s.Clods[i].Kind];
                        float reach = 0.42f * Math.Min(cell.Source.Width, cell.Source.Height) * clod.ScaleX;
                        Assert.That(Apart(clod.X, clod.Y, x, y), Is.GreaterThan(reach + (r * 0.6f)), c.Name + ": clod " + i + " at " + t);
                    }
                }
            }
        }

        [Test]
        public void SeveralWonRewards_LandOneAfterAnother_TheCheckWithTheLast_BeforeTheEarthComes()
        {
            Assert.That(Way.Late(1), Is.EqualTo(0f));
            for (int count = 1; count <= RewardRow.Most; count++)
            {
                float late = (count - 1) * 0.06f;
                Assert.That(Way.Late(count), Is.EqualTo(late).Within(1e-5f));

                // The passage's own time: the page's until the first lands, held back while the others do, then that much behind.
                Assert.That(Way.Tale(0.5f, count), Is.EqualTo(0.5f));
                Assert.That(Way.Tale(Way.LandAt, count), Is.EqualTo(Way.LandAt).Within(1e-5f));
                Assert.That(Way.Tale(Way.SurgeAt + late, count), Is.EqualTo(Way.SurgeAt).Within(1e-5f));
                Assert.That(Way.Tale(Way.TapsAt + late, count), Is.EqualTo(Way.TapsAt).Within(1e-5f));
                for (float t = 0f; t < 4f; t += 1f / 240f)
                {
                    Assert.That(Way.Tale(t + (1f / 240f), count) - Way.Tale(t, count), Is.InRange(0.3f / 240f, 1.01f / 240f), "it runs on evenly at " + t);
                }

                foreach (Case c in Cases)
                {
                    PassageScene s = c.Scene;
                    for (int i = 0; i < count; i++)
                    {
                        float at = i * 0.06f;
                        Assert.That(Way.Won(s, Way.HoldEnds + at - 0.001f, i, count).Shows, Is.False, "it leaps out in its turn");
                        Assert.That(Way.Won(s, Way.LandAt + at + 0.001f, i, count).Shows, Is.False, "and is in the bar's icon in its turn");
                        PassagePose last = Way.Won(s, Way.LandAt + at - 0.0001f, i, count), rest = Way.Won(s, Way.CrouchAt + at, i, count);
                        Assert.That(Apart(last.X, last.Y, s.SpotX, s.SpotY), Is.LessThan(3f), c.Name + ": all in the one checkpoint");
                        Assert.That(last.ScaleX, Is.EqualTo(1f).Within(0.02f), c.Name);
                        float half = rest.ScaleX * s.SpotSize / 2f;
                        Assert.That(rest.X - half > 0f && rest.X + half < s.Width, Is.True, c.Name + ": " + count + " hang side by side on the page");
                        if (i > 0)
                        {
                            PassagePose before = Way.Won(s, Way.CrouchAt + at - 0.06f, i - 1, count);
                            Assert.That(rest.X - before.X, Is.GreaterThan(half * 1.9f), c.Name + ": clear of each other");
                        }

                        for (float t = Way.HoldEnds + at; t < Way.LandAt + at; t += 1f / 60f)
                        {
                            PassagePose won = Way.Won(s, t, i, count);
                            Assert.That(won.X > 0f && won.X < s.Width && won.Y > 0f && won.Y < s.Height, Is.True, c.Name + ": on the page all the way at " + t);
                        }
                    }

                    // The last lands late seconds after the first, the check stands 0.09 s later, and the earth is as far then as with one.
                    Box one = Way.Hole(s, Way.SurgeAt)!.Value, several = Way.Hole(s, Way.Tale(Way.SurgeAt + late, count))!.Value;
                    Assert.That(Math.Abs(one.Top - several.Top) + Math.Abs(one.Left - several.Left), Is.LessThan(0.5f), c.Name);
                }
            }
        }

        [Test]
        public void TheHole_OnlyShutsAndThenOnlyOpens()
        {
            const float dt = 1f / 240f;
            foreach (Case c in Cases)
            {
                PassageScene s = c.Scene;
                var screen = new Box(0f, 0f, s.Width, s.Height);
                Assert.That(Way.Hole(s, Way.EarthAt - 0.001f), Is.Null, "no earth before it comes");
                Assert.That(Clear(Way.Hole(s, Way.EarthAt)!.Value, screen), Is.True, c.Name + ": it comes from outside the screen");
                Assert.That(Clear(Way.Hole(s, Way.OpenAt - 0.0001f)!.Value, screen), Is.True, c.Name + ": and goes out of it");
                for (float t = Way.EarthAt; t + dt < Way.ShutAt; t += dt)
                {
                    Box a = Way.Hole(s, t)!.Value, b = Way.Hole(s, t + dt)!.Value;
                    Assert.That(b.Left >= a.Left && b.Top >= a.Top && b.Right <= a.Right && b.Bottom <= a.Bottom && b.Width > 0f && b.Height > 0f, Is.True, c.Name + ": it shuts at " + t);
                }

                for (float t = Way.ShutAt; t < Way.BiteAt; t += dt)
                {
                    Assert.That(Way.Hole(s, t), Is.Null, "shut at " + t);
                }

                for (float t = Way.BiteAt; t + dt < Way.OpenAt; t += dt)
                {
                    Box a = Way.Hole(s, t)!.Value, b = Way.Hole(s, t + dt)!.Value;
                    Assert.That(b.Left <= a.Left && b.Top <= a.Top && b.Right >= a.Right && b.Bottom >= a.Bottom, Is.True, c.Name + ": it opens at " + t);
                }
            }
        }

        [Test]
        public void FromTheTapsOn_NothingLiesOverTheBeds()
        {
            foreach (Case c in Cases)
            {
                PassageScene s = c.Scene;
                for (float t = Way.TapsAt; t < Way.Seconds; t += 1f / 240f)
                {
                    if (Way.Hole(s, t) is Box hole)
                    {
                        Assert.That(Clear(hole, c.Beds), Is.True, c.Name + ": the earth is off them at " + t);
                        for (int i = 0; i < PassageScene.ClodCount; i++)
                        {
                            Off(c, Way.Clod(s, i, t, hole), Sheet.Clods[s.Clods[i].Kind], "clod " + i + " at " + t);
                        }
                    }

                    PassageTrowel trowel = Way.Trowel(s, t);
                    for (int i = 0; trowel.Shows && i < TrowelOutline.Length; i++)
                    {
                        (float X, float Y) p = OnTrowel(trowel, TrowelOutline[i]), q = OnTrowel(trowel, TrowelOutline[(i + 1) % TrowelOutline.Length]);
                        Assert.That(c.Beds.Contains(p.X, p.Y) || c.Beds.Contains((p.X + q.X) / 2f, (p.Y + q.Y) / 2f), Is.False, c.Name + ": the trowel lies over the beds " + c.Beds + " at " + t);
                    }

                    Assert.That(Way.Sign(s, t).Shows, Is.False, "the sign is gone at " + t);
                    for (int i = 0; i < Way.Sprouts; i++)
                    {
                        Assert.That(Way.Sprout(s, i, t).Shows, Is.False, "sprout " + i + " is gone at " + t);
                    }

                    for (int i = 0; i < Way.ThrownClods; i++)
                    {
                        Off(c, Way.ThrownClod(s, i, t), Sheet.Clods[Way.ThrownKind(i)], "thrown clod " + i + " at " + t);
                    }

                    for (int i = 0; i < s.Puffs.Length; i++)
                    {
                        Off(c, Way.Puff(s, i, t), Sheet.Puff, "puff " + i + " at " + t);
                    }

                    foreach (PassagePose bit in Enumerable.Range(0, s.Crumbs.Length).Select(i => Way.Crumb(s, i, t)).Concat(Enumerable.Range(0, s.Leaves.Length).Select(i => Way.Leaf(s, i, t))).Where(p => p.Shows))
                    {
                        Assert.That(c.Beds.Contains(bit.X, bit.Y), Is.False, c.Name + ": a crumb or a leaf at " + t);
                    }
                }
            }
        }

        [Test]
        public void NothingJumps_FromFrameToFrame()
        {
            // At 60 frames a second nothing goes further than its quickest leg allows; between two moments a five-thousandth of a second
            // apart nothing goes further than a few units, so no key changes with a leap. Only a blow strikes at once: the sign's landing,
            // the stabs and the bites squash and shake what they hit.
            const float fine = 1f / 4800f;
            foreach (Case c in Cases.Where((_, i) => i % 5 == 1 || i % 5 == 4))
            {
                PassageScene s = c.Scene;
                float drop = s.Height / 1080f;
                foreach ((string name, Func<float, PassagePose> pose, float frame, float turn) in Pieces(s))
                {
                    for (float t = 0f; t < Way.Seconds; t += 1f / 60f)
                    {
                        Near(pose(t), pose(t + (1f / 60f)), frame * drop, turn, 1.3f, c.Name + ": " + name + " at " + t);
                    }

                    for (float t = 0f; t < Way.Seconds; t += fine)
                    {
                        if (!Blows.Any(at => t <= at && t + fine >= at))
                        {
                            Near(pose(t), pose(t + fine), 5f * drop, 1f, 0.03f, c.Name + ": " + name + " just after " + t);
                        }
                    }
                }

                for (float t = 0f; t < Way.Seconds; t += fine)
                {
                    if (Way.Hole(s, t) is Box a && Way.Hole(s, t + fine) is Box b)
                    {
                        Assert.That(Math.Abs(a.Left - b.Left) + Math.Abs(a.Top - b.Top) + Math.Abs(a.Right - b.Right) + Math.Abs(a.Bottom - b.Bottom), Is.LessThan(20f * drop), c.Name + ": the hole just after " + t);
                    }
                }
            }
        }

        private static readonly float[] Blows = { Way.SignHitAt, Way.StabAt, Way.BiteAt, Way.Stab2At, Way.Bite2At };

        /// <summary>The pieces that travel, each with how far it may go in a sixtieth of a second (units on a page as tall as it is wide, more on a taller one) and how far it may turn.</summary>
        private static IEnumerable<(string Name, Func<float, PassagePose> Pose, float Frame, float Turn)> Pieces(PassageScene s)
        {
            yield return ("the trowel", t => Way.Trowel(s, t) is { Shows: true } w ? new PassagePose(w.X, w.Y, w.Size, w.Size, w.Lean) : default, 190f, 75f);
            yield return ("the sign", t => Way.Sign(s, t) is { Shows: true } w ? w.Part(0f, Way.BoardY, w.Board, 200f) : default, 230f, 8f);
            yield return ("the plank", t => Way.Sign(s, t) is { Shows: true } w ? w.Part(0f, Way.PlankY, w.Plank, 60f) : default, 230f, 8f);
            yield return ("the won reward", t => Way.Won(s, t), 60f, 8f);
            yield return ("the heap", t => t < Way.BiteAt - 0.001f ? Way.Heap(s, t) : default, 20f, 4f);
            for (int i = 0; i < PassageScene.ClodCount; i += 3)
            {
                int k = i;
                yield return ("clod " + k + " shutting", t => t >= Way.EarthAt && t < Way.BiteAt ? Way.Clod(s, k, t, Way.Hole(s, t)) : default, 170f, 12f);
                yield return ("clod " + k + " opening", t => t >= Way.BiteAt && t < Way.OpenAt ? Way.Clod(s, k, t, Way.Hole(s, t)) : default, 170f, 12f);
            }

            for (int i = 0; i < Way.ThrownClods; i++)
            {
                int k = i;
                yield return ("thrown clod " + k, t => Way.ThrownClod(s, k, t), 220f, 14f);
            }

            for (int i = 0; i < Way.Sprouts; i++)
            {
                int k = i;
                yield return ("sprout " + k, t => Way.Sprout(s, k, t), 45f, 18f);
            }
        }

        private static void Near(PassagePose a, PassagePose b, float far, float turn, float size, string what)
        {
            if (!a.Shows || !b.Shows)
            {
                return;
            }

            Assert.That(Apart(a.X, a.Y, b.X, b.Y), Is.LessThan(far), what);
            Assert.That(Math.Abs(a.Turn - b.Turn), Is.LessThan(turn), what + ": its turn");
            Assert.That(Math.Abs(a.ScaleX - b.ScaleX) + Math.Abs(a.ScaleY - b.ScaleY), Is.LessThan(size), what + ": its size");
        }

        [Test]
        public void TheTravellers_ComeFromOutsideTheScreen_AndTheTrowelEndsOnItsCard()
        {
            foreach (Case c in Cases)
            {
                PassageScene s = c.Scene;
                var screen = new Box(0f, 0f, s.Width, s.Height);
                PassageTrowel first = Way.Trowel(s, Way.TrowelFrom);
                Assert.That(Corners(new PassagePose(first.X, first.Y, first.Size, first.Size, first.Lean), Sheet.Trowel).All(p => p.X >= screen.Right), Is.True, c.Name + ": the trowel comes in from the right");
                PassageTrowel last = Way.Trowel(s, Way.CardAt - 0.0001f);
                Assert.That(Apart(last.X, last.Y, s.TipX, s.TipY), Is.LessThan(2f), c.Name + ": and lands where its icon stands");
                Assert.That(last.Size, Is.EqualTo(s.HomeSize).Within(0.01f), c.Name);
                Assert.That(last.Lean % 360f, Is.EqualTo(45f).Within(1.5f), c.Name + ": turned as its icon");
                PassageSign falling = Way.Sign(s, Way.SignFrom), flung = Way.Sign(s, Way.BiteAt + 0.2999f);
                Assert.That(Corners(falling.Part(0f, Way.PostY, 0f), Sheet.SignPost).All(p => p.Y <= 0f), Is.True, c.Name + ": the sign falls in from above");
                Assert.That(Corners(flung.Part(0f, Way.PostY, 0f), Sheet.SignPost).All(p => p.Y <= 0f || p.X <= 0f), Is.True, c.Name + ": and is flung out up there");
                PassagePose won = Way.Won(s, Way.LandAt - 0.0001f);
                Assert.That(Apart(won.X, won.Y, s.SpotX, s.SpotY), Is.LessThan(3f), c.Name + ": the reward lands on its checkpoint");
                Assert.That(won.ScaleX, Is.EqualTo(1f).Within(0.02f), c.Name + ": at the size of the bar's icon");
            }
        }

        [Test]
        public void AtItsEnd_EverythingRests()
        {
            foreach (Case c in Cases)
            {
                PassageScene s = c.Scene;
                const float t = Way.Seconds;
                Assert.That(Way.Hole(s, t), Is.Null);
                Assert.That(Way.Trowel(s, t).Shows || Way.Sign(s, t).Shows || Way.Won(s, t).Shows || Way.Heap(s, t).Shows, Is.False, c.Name);
                Assert.That(Enumerable.Range(0, s.Crumbs.Length).Any(i => Way.Crumb(s, i, t).Shows) || Enumerable.Range(0, s.Leaves.Length).Any(i => Way.Leaf(s, i, t).Shows) || Enumerable.Range(0, s.Puffs.Length).Any(i => Way.Puff(s, i, t).Shows), Is.False, c.Name);
                Assert.That(Enumerable.Range(0, Way.ThrownClods).Any(i => Way.ThrownClod(s, i, t).Shows) || Enumerable.Range(0, Way.Stars).Any(i => Way.Star(s, i, t).Shows) || Enumerable.Range(0, Way.CardStars).Any(i => Way.CardStar(s, i, t).Shows), Is.False, c.Name);
            }

            Assert.That(Way.PageScale(Way.Seconds), Is.EqualTo(1f));
            Assert.That(Way.StageTurn(0f), Is.EqualTo((1f, 1f, false)), "the plaque before it turns");
            (float x, float y, bool next) = Way.StageTurn(Way.Seconds);
            Assert.That(next, Is.True);
            Assert.That(x + y, Is.EqualTo(2f).Within(0.001f));
            (float cx, float cy, float trowel) = Way.Card(Way.Seconds);
            Assert.That(Math.Abs(cx - 1f) + Math.Abs(cy - 1f) + Math.Abs(trowel - 1f), Is.LessThan(0.02f), "the shovel's card stands");
            foreach (GardenStage stage in GardenStages.All)
            {
                int count = stage.Shapes.Length;
                for (int i = 0; i < count; i++)
                {
                    Assert.That(Way.ShapeAt(i, count) + Way.ShapeFor, Is.LessThan(Way.Seconds), "every shape stands on Find: by the end");
                    (float rise, float across, float down, float turn) = Way.Shape(Way.Seconds, i, count);
                    Assert.That(Math.Abs(rise) + Math.Abs(turn) + Math.Abs(across - 1f) + Math.Abs(down - 1f), Is.LessThan(0.001f));
                    Assert.That(Way.Shape(Way.ShapesAt, i, count).X, Is.EqualTo(0f), "and none before they come");
                }
            }
        }

        [Test]
        public void ThePlaces_FitTheScreen_OnEveryPhone_ForEveryGarden()
        {
            foreach (Case c in Cases)
            {
                PassageScene s = c.Scene;
                var screen = new Box(0f, 0f, s.Width, s.Height);
                Assert.That(s.Hole.Within(screen), Is.True, c.Name + ": the first hole " + s.Hole);
                Assert.That(s.Hole.Top, Is.LessThan(c.Beds.Bottom - 150f), c.Name + ": the next garden's beds show in it at once");
                Assert.That(s.Hole.Bottom, Is.GreaterThan(s.Next.Bottom), c.Name + ": and the lawn under its frame");
                Assert.That(s.Hole.Width, Is.GreaterThan(500f), c.Name);
                Assert.That(s.FootY - s.Hole.Top, Is.GreaterThan(150f), c.Name + ": the sign stands over it");
                Assert.That(screen.Contains(s.In1X, s.In1Y) && screen.Contains(s.In2X, s.In2Y), Is.True, c.Name + ": the blade bites on the page");
                Assert.That(s.Card.Contains(s.TipX, s.TipY), Is.True, c.Name + ": the trowel's place on its card");
                Assert.That(screen.Contains(s.SpotX, s.SpotY) && s.SpotSize > 60f, Is.True, c.Name);
                PassageSign sign = Way.Sign(s, Way.ReadableAt + 0.3f);
                PassagePose title = sign.Part(0f, Way.TitleY, 0f);
                Assert.That(title.Y - (Way.TitleHeight * Way.TitleScale / 2f), Is.GreaterThan(c.Safe.Top), c.Name + ": the garden's number under the phone's notch");
                Assert.That(Way.TitleWidth * Way.TitleScale, Is.LessThan(s.Width), c.Name);
            }
        }

        [Test]
        public void TheEarth_IsDrawnOnce_AndLeavesNoGap()
        {
            var boxes = new Box[8];
            foreach (Case c in Cases.Where((_, i) => i % 5 == 0))
            {
                PassageScene s = c.Scene;
                foreach (float t in new[] { 0.45f, 0.8f, 1.05f, 1.15f, 1.21f, 2.47f, 2.6f, 2.7f, 2.8f, 2.9f, 1.8f })
                {
                    Box? hole = Way.Hole(s, t);
                    int n = Way.FaceBoxes(s, hole, boxes);
                    Box? opening = hole is Box o ? Way.Opening(o) : (Box?)null;
                    (float left, float top, float k) = Way.Face(s, t);
                    Assert.That(left <= 0f && top <= 0f && left + (Sheet.EarthWidth * k) >= s.Width && top + (Sheet.EarthHeight * k) >= s.Height, Is.True, c.Name + ": the earth's picture covers the screen, shaken or not, at " + t);
                    for (float y = 3f; y < s.Height; y += 23f)
                    {
                        for (float x = 3f; x < s.Width; x += 23f)
                        {
                            int covers = 0;
                            for (int i = 0; i < n; i++)
                            {
                                covers += boxes[i].Contains(x, y) ? 1 : 0;
                            }

                            bool plus = hole is Box h && InPlus(h, x, y);
                            Assert.That(covers, Is.EqualTo(plus ? 0 : 1), c.Name + ": (" + x + ", " + y + ") at " + t);
                            Assert.That(!plus || opening!.Value.Contains(x, y), Is.True, c.Name + ": the page is drawn wherever it shows, (" + x + ", " + y + ") at " + t);
                        }
                    }
                }
            }

            // The lip's strips meet and leave only the clear box in the middle, well inside the hole.
            var ring = new Box(0f, 0f, Sheet.RingWidth, Sheet.RingHeight);
            Assert.That(Way.RingStrips.All(b => b.Within(ring) && b.Left % 1f == 0f && b.Top % 1f == 0f && b.Right % 1f == 0f && b.Bottom % 1f == 0f), Is.True, "whole pixels");
            float gap = (Sheet.RingWidth * (float)Sheet.RingHeight) - Way.RingStrips.Sum(b => b.Width * b.Height), a = Sheet.HoleA * Sheet.Clear * 2f / Sheet.RingScale, d = Sheet.HoleB * Sheet.Clear * 2f / Sheet.RingScale;
            Assert.That(gap, Is.EqualTo(a * d).Within(a + d + a + d));
            Assert.That(Math.Pow(Sheet.Clear, Sheet.HoleN) * 2.0, Is.LessThan(1.0), "the clear box's corners are inside the hole");
            Assert.That(Math.Pow(Sheet.PlusLong, Sheet.HoleN), Is.GreaterThan(1.0), "the plus sign's ends are under the lip");
        }

        [Test]
        public void TheCarving_ShowsEveryGardensShapes_WithoutSeams_TheSameEveryTime()
        {
            for (int stage = 1; stage < GardenStages.All.Count; stage++)
            {
                IReadOnlyList<GardenShape> shapes = new SprigGardenGame(GardenStages.All, stage).Shapes;
                Box[] blocks = Way.CarvedBlocks(shapes, out float width, out float height);
                Assert.That(blocks.Length, Is.EqualTo(shapes.Sum(shape => shape.Cells.Count)));
                Assert.That(width, Is.LessThanOrEqualTo(520f), "garden " + (stage + 1) + ": the row fits the plank");
                Assert.That(height, Is.LessThanOrEqualTo(140f));
                Assert.That(blocks.All(b => b.Within(new Box(0f, 0f, width, height)) && b.Width > 14f), Is.True, "garden " + (stage + 1));
                int w = (int)Math.Ceiling(width), h = (int)Math.Ceiling(height);
                DesignTokensTones(out Rgba deep, out Rgba floor, out Rgba light);
                byte[] one = Way.Carved(w, h, blocks, width, deep, floor, light), two = Way.Carved(w, h, blocks, width, deep, floor, light);
                Assert.That(one, Is.EqualTo(two));
                float k = width / w;
                foreach (Box b in blocks)
                {
                    foreach (Box n in blocks.Where(n => Math.Abs(n.Left - b.Right) < 0.01f && Math.Abs(n.Top - b.Top) < 0.01f))
                    {
                        int at = (((int)(b.CenterY / k) * w) + (int)(b.Right / k)) * 4;
                        Assert.That(one[at + 3], Is.EqualTo(255), "no seam between two blocks of one shape");
                        Assert.That(new Rgba(one[at], one[at + 1], one[at + 2]), Is.EqualTo(new Rgba(one[at - 16], one[at - 15], one[at - 14])), "one floor");
                    }
                }
            }
        }

        [Test]
        public void TheCarving_HoldsOneToSevenShapes_OfAnyGarden()
        {
            var kinds = (GardenShapeKind[])Enum.GetValues(typeof(GardenShapeKind));
            for (int count = 1; count <= 7; count++)
            {
                // Every shape lying, then standing: the row stays inside the plank, its shapes apart.
                for (int turn = 0; turn < 4; turn++)
                {
                    GardenShape[] shapes = Enumerable.Range(0, count).Select(i => new GardenShape(kinds[i % kinds.Length], GardenShapes.Cells(kinds[i % kinds.Length], turn))).ToArray();
                    Box[] blocks = Way.CarvedBlocks(shapes, out float width, out float height);
                    Assert.That(width <= 520f && height <= 140f && blocks.Length == shapes.Sum(s => s.Cells.Count), Is.True, count + " shapes: " + width + " × " + height);
                    Assert.That(blocks.All(b => b.Within(new Box(0f, 0f, width + 0.01f, height + 0.01f)) && b.Width > 10f), Is.True, count + " shapes, turned " + turn);
                    for (int i = 0; i < count; i++)
                    {
                        Assert.That(Way.ShapeAt(i, count) + Way.ShapeFor, Is.LessThan(Way.Seconds), "each on Find: by the end");
                    }
                }
            }
        }

        private static void DesignTokensTones(out Rgba deep, out Rgba floor, out Rgba light) =>
            (deep, floor, light) = (DesignTokens.Colors.GardenCarveDeep, DesignTokens.Colors.GardenCarve, DesignTokens.Colors.GardenCarveLight);

        [Test]
        public void TheSheetsCells_LieInIt_ApartFromEachOther_AndThePicturesAreTheirSizes()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder);
            Assert.That(PngSize(Path.Combine(folder, OwnerPictures.GardenPassage + ".png")), Is.EqualTo((Sheet.Width, Sheet.Height)));
            Assert.That(PngSize(Path.Combine(folder, OwnerPictures.GardenPassageRing + ".png")), Is.EqualTo((Sheet.RingWidth, Sheet.RingHeight)));
            Assert.That(new[] { OwnerPictures.GardenPassage + ".png", OwnerPictures.GardenPassageRing + ".png", OwnerPictures.GardenPassageEarthFile }.Sum(f => new FileInfo(Path.Combine(folder, f)).Length), Is.LessThan(2_400_000), "the passage's weight");
            PassageCell[] cells = typeof(Sheet).GetFields().Where(f => f.FieldType == typeof(PassageCell)).Select(f => (PassageCell)f.GetValue(null)!).ToArray();
            Assert.That(cells.Length, Is.EqualTo(22));
            var sheet = new Box(0f, 0f, Sheet.Width, Sheet.Height);
            for (int i = 0; i < cells.Length; i++)
            {
                Box a = cells[i].Source;
                Assert.That(a.Within(sheet) && a.Width > 8f && a.Height > 8f, Is.True, a.ToString());
                Assert.That(a.Left % 1f + a.Top % 1f + a.Right % 1f + a.Bottom % 1f, Is.EqualTo(0f), "whole pixels: the phone cuts on them");
                Assert.That(cells[i].AnchorX >= 0f && cells[i].AnchorX <= a.Width && cells[i].AnchorY >= 0f && cells[i].AnchorY <= a.Height && cells[i].Scale > 0f, Is.True, a.ToString());
                for (int j = i + 1; j < cells.Length; j++)
                {
                    Box b = cells[j].Source;
                    Assert.That(a.Right + 2f <= b.Left || b.Right + 2f <= a.Left || a.Bottom + 2f <= b.Top || b.Bottom + 2f <= a.Top, Is.True, a + " and " + b + " would run into each other");
                }
            }
        }

        // ---- Tools ----------------------------------------------------------------------------------------------------------

        private static (int Width, int Height) PngSize(string file)
        {
            byte[] png = File.ReadAllBytes(file);
            return ((png[16] << 24) | (png[17] << 16) | (png[18] << 8) | png[19], (png[20] << 24) | (png[21] << 16) | (png[22] << 8) | png[23]);
        }

        private static float Apart(float ax, float ay, float bx, float by) => (float)Math.Sqrt(((ax - bx) * (ax - bx)) + ((ay - by) * (ay - by)));

        /// <summary>Whether a point is inside the hole's rounded oval.</summary>
        private static bool Inside(Box hole, float x, float y) =>
            Math.Pow(Math.Abs(x - hole.CenterX) / (hole.Width / 2f), Sheet.HoleN) + Math.Pow(Math.Abs(y - hole.CenterY) / (hole.Height / 2f), Sheet.HoleN) < 1.0;

        /// <summary>Whether all of <paramref name="box"/> is inside the hole.</summary>
        private static bool Clear(Box hole, Box box) => Inside(hole, box.Left, box.Top) && Inside(hole, box.Right, box.Top) && Inside(hole, box.Left, box.Bottom) && Inside(hole, box.Right, box.Bottom);

        /// <summary>Whether a point is in the plus sign inside the lip, where the earth's face is not drawn.</summary>
        private static bool InPlus(Box hole, float x, float y)
        {
            float dx = Math.Abs(x - hole.CenterX) / (hole.Width / 2f), dy = Math.Abs(y - hole.CenterY) / (hole.Height / 2f);
            return (dx < Sheet.PlusLong && dy < Sheet.PlusShort) || (dx < Sheet.PlusShort && dy < Sheet.PlusLong);
        }

        private static (float X, float Y)[] Corners(PassagePose p, PassageCell cell)
        {
            float a = p.Turn * (float)(Math.PI / 180.0), cos = (float)Math.Cos(a), sin = (float)Math.Sin(a);
            float l = -cell.AnchorX * cell.Scale * p.ScaleX, t = -cell.AnchorY * cell.Scale * p.ScaleY, r = (cell.Source.Width - cell.AnchorX) * cell.Scale * p.ScaleX, b = (cell.Source.Height - cell.AnchorY) * cell.Scale * p.ScaleY;
            return new[] { (l, t), (r, t), (r, b), (l, b) }.Select(v => (p.X + (cos * v.Item1) - (sin * v.Item2), p.Y + (sin * v.Item1) + (cos * v.Item2))).ToArray();
        }

        /// <summary>The trowel's outline in its cell, handle up (the sheet's pixels).</summary>
        private static readonly (float X, float Y)[] TrowelOutline =
        {
            (104f, 0f), (121f, 0f), (187f, 40f), (190f, 80f), (172f, 240f), (231f, 280f), (259f, 360f), (248f, 440f), (220f, 520f), (169f, 600f), (117f, 640f), (65f, 600f), (16f, 520f), (0f, 400f), (17f, 320f), (71f, 240f),
            (45f, 80f), (47f, 40f),
        };

        private static (float X, float Y) OnTrowel(PassageTrowel t, (float X, float Y) at)
        {
            float a = t.Lean * (float)(Math.PI / 180.0), x = (at.X - Sheet.Trowel.AnchorX) * t.Size, y = (at.Y - Sheet.Trowel.AnchorY) * t.Size;
            return (t.X + ((float)Math.Cos(a) * x) - ((float)Math.Sin(a) * y), t.Y + ((float)Math.Sin(a) * x) + ((float)Math.Cos(a) * y));
        }

        /// <summary>A picture's turned box is off the next garden's beds (sampled along it).</summary>
        private static void Off(Case c, PassagePose pose, PassageCell cell, string what)
        {
            if (!pose.Shows)
            {
                return;
            }

            (float X, float Y)[] q = Corners(pose, cell);
            for (int i = 0; i <= 12; i++)
            {
                for (int j = 0; j <= 12; j++)
                {
                    float a = i / 12f, b = j / 12f, x = ((1f - b) * (((1f - a) * q[0].X) + (a * q[1].X))) + (b * (((1f - a) * q[3].X) + (a * q[2].X))), y = ((1f - b) * (((1f - a) * q[0].Y) + (a * q[1].Y))) + (b * (((1f - a) * q[3].Y) + (a * q[2].Y)));
                    Assert.That(c.Beds.Contains(x, y), Is.False, c.Name + ": " + what + " lies over the beds " + c.Beds);
                }
            }
        }
    }
}
