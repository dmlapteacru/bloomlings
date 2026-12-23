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
    /// Sprig's Garden's passage between gardens (the owner's word of 2026-12-23, his choice "passage 1" with the slide as its covering): its
    /// moments in order, the earth covering the page and opening it again without ever standing still, the check and the sign left time
    /// to be seen, nothing jumping, nothing over the beds once they take taps, nothing left at its end, on phones and a tablet, for every
    /// garden.
    /// </summary>
    public class SprigGardenPassageTests
    {
        /// <summary>One passage on one screen: its scene, the safe area and the next garden's beds, all in reference units.</summary>
        private sealed class Case
        {
            public Case(string name, PassageScene scene, Box safe, SprigGardenRegions next, float u)
            {
                (Name, Scene, Safe, Beds, Find) = (name, scene, safe, Over(SprigGardenLook.Grid(next), u), Over(next.Find, u));
            }

            public string Name { get; }

            public PassageScene Scene { get; }

            public Box Safe { get; }

            public Box Beds { get; }

            /// <summary>The "Find:" panel, empty until its shapes hop in.</summary>
            public Box Find { get; }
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
                Way.HoldEnds, Way.CrouchAt, Way.FlyAt, Way.LandAt, Way.CheckWholeAt, Way.SlideAt, Way.SignFrom, Way.ShutAt, Way.HeapAt, Way.SignHitAt, Way.SproutsAt, Way.BeetleAt, Way.ReadableAt,
                Way.TrowelFrom, Way.StabAt, Way.LeverAt, Way.BiteAt, Way.Stab2At, Way.Lever2At, Way.Bite2At, Way.StageTurnAt, Way.ShapesAt, Way.TapsAt, Way.OpenAt, Way.CardAt, Way.Seconds,
            };
            Assert.That(moments, Is.Ordered.Ascending);
            Assert.That(moments.Distinct().Count(), Is.EqualTo(moments.Length));
            Assert.That(Way.TapsAt - Way.HoldEnds, Is.LessThanOrEqualTo(2.62f), "from the first motion to the next bed");
            Assert.That(Way.TapsAt, Is.LessThanOrEqualTo(3f), "from the last gem to the next bed");
            Assert.That(Way.Seconds - Way.TapsAt, Is.LessThan(0.5f), "little settles after that");
            Assert.That(Way.StageOnAt + SlingshotPhysicsCheckpoints.ScrollDelay, Is.EqualTo(Way.StageTurnAt).Within(1e-4f), "the bar scrolls on as the plaque turns over");
            Assert.That(Way.StageOnAt, Is.GreaterThan(Way.ShutAt));
            Assert.That(Way.Shut(Way.ShutAt - 0.001f) || Way.Shut(Way.BiteAt), Is.False);
            Assert.That(Way.Shut(Way.ShutAt) && Way.Shut(Way.BiteAt - 0.001f), Is.True);
        }

        [Test]
        public void TheSign_StandsStill_LongEnoughToBeRead()
        {
            for (int count = 1; count <= RewardRow.Most; count++)
            {
                Assert.That(Way.Rest(count), Is.EqualTo(count == 1 ? 0f : 0.2f + ((count - 2) * 0.1f)).Within(1e-5f), "a fifth of a second for several, a tenth more for each beyond the second");
                Assert.That(Way.StabAt - Way.ReadableAt - Way.RewardLate(count - 1, count) + Way.Rest(count), Is.GreaterThanOrEqualTo((count == 1 ? 0.8f : 0.95f + (0.1f * (count - 2))) - 1e-4f), "\"Next reward\", its " + count + " and the shapes need most of a second, several about one");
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

        /// <summary>
        /// The owner's measure of the covering (his word of 2026-12-23: the first one drew together, stood still for a fraction of a second
        /// and looked like something else): from the first of the earth on the page until all of it is covered more and more of it is, at
        /// every 120th of a second at least a little, and it never gives any back.
        /// </summary>
        [Test]
        public void TheSlide_CoversMoreAndMore_AndNeverStandsStill()
        {
            const float dt = 1f / 120f;
            foreach (Case c in Cases)
            {
                PassageScene s = c.Scene;
                Assert.That(Way.Covered(s, Way.SlideAt - 0.001f), Is.EqualTo(0f), "no earth before it comes");
                float before = 0f, full = 0f, quickest = 0f;
                for (float t = Way.SlideAt; t < Way.BiteAt; t += dt)
                {
                    float covered = Way.Covered(s, t), gain = covered - before;
                    Assert.That(gain, Is.GreaterThanOrEqualTo(0f), c.Name + ": it gives nothing back at " + t);
                    if (before > 0.001f && before < 0.99f)
                    {
                        Assert.That(gain, Is.GreaterThan(0.003f), c.Name + ": it stands still at " + t + ", " + before + " covered");
                    }

                    quickest = Math.Max(quickest, gain);
                    before = covered;
                    full = covered >= 1f && full == 0f ? t : full;
                }

                Assert.That(before, Is.EqualTo(1f), c.Name);
                Assert.That(quickest, Is.LessThan(0.05f), c.Name + ": it comes down, it does not appear");
                Assert.That(full, Is.InRange(Way.ShutAt - 0.06f, Way.ShutAt + 1e-3f), c.Name + ": all is covered as the garden changes under it, and the sign is falling then");
                for (float t = Way.SlideAt; t < Way.ShutAt; t += dt)
                {
                    Assert.That(Way.Hole(s, t), Is.Null, "nothing round draws together in it: there is no hole at all");
                    Assert.That(Way.Front(s.Height, 300f, t + dt), Is.GreaterThan(Way.Front(s.Height, 300f, t) + (s.Height * 0.008f)), c.Name + ": its front rushes on at " + t);
                }
            }
        }

        /// <summary>The same measure of the opening: from the first bite to the second and on until all of the page is open more and more of it is.</summary>
        [Test]
        public void TheTrench_OpensMoreAndMore_AndNeverStandsStill()
        {
            const float dt = 1f / 120f;
            foreach (Case c in Cases)
            {
                PassageScene s = c.Scene;
                var screen = new Box(0f, 0f, s.Width, s.Height);
                Assert.That(Way.Hole(s, Way.BiteAt - 0.0001f), Is.Null);
                Assert.That(Way.Opened(s, Way.BiteAt - 0.0001f), Is.EqualTo(0f));
                float before = Way.Opened(s, Way.BiteAt), quickest = 0f;
                Assert.That(before, Is.InRange(0.001f, 0.02f), c.Name + ": a split first, not all of it at once");
                Assert.That(Way.Opened(s, Way.BiteAt + (3f / 60f)), Is.LessThan(0.75f * Way.Opened(s, Way.BiteAt + (6f / 60f))), c.Name + ": and it tears open over four frames and more");
                for (float t = Way.BiteAt + dt; t < Way.Seconds; t += dt)
                {
                    float opened = Way.Opened(s, t), gain = opened - before;
                    Assert.That(gain, Is.GreaterThanOrEqualTo(0f), c.Name + ": it gives nothing back at " + t);
                    if (before < 0.98f)
                    {
                        Assert.That(gain, Is.GreaterThan(0.002f), c.Name + ": it stands still at " + t + ", " + before + " open");
                    }

                    quickest = Math.Max(quickest, gain);
                    before = opened;
                }

                Assert.That(before, Is.EqualTo(1f));
                Assert.That(quickest, Is.LessThan(0.06f), c.Name);
                Assert.That(screen.Within(Way.Hole(s, Way.OpenAt - 0.0001f)!.Value), Is.True, c.Name + ": its edges go out of the screen");
                for (float t = Way.BiteAt; t + (dt / 2f) < Way.OpenAt; t += dt / 2f)
                {
                    Box a = Way.Hole(s, t)!.Value, b = Way.Hole(s, t + (dt / 2f))!.Value;
                    Assert.That(b.Left <= a.Left && b.Top <= a.Top && b.Right >= a.Right && b.Bottom >= a.Bottom, Is.True, c.Name + ": each edge only goes out, at " + t);
                }
            }
        }

        /// <summary>The earth's face comes down with the slide and brakes only in the last frames, a little too far and back, its foot never over the screen's again.</summary>
        [Test]
        public void TheEarth_ComesToRest_AsTheSignStrikes()
        {
            foreach (Case c in Cases)
            {
                PassageScene s = c.Scene;
                float most = 0f;
                for (float t = Way.SlideAt; t < Way.StabAt; t += 1f / 240f)
                {
                    float a = Way.FaceFoot(s, t), b = Way.FaceFoot(s, t + (1f / 240f));
                    most = Math.Max(most, b);
                    if (a < s.Height)
                    {
                        Assert.That(b - a, Is.GreaterThan(5f), c.Name + ": it does not creep in at " + t);
                    }
                    else
                    {
                        Assert.That(b, Is.GreaterThan(s.Height + 14f - 1e-2f).Or.GreaterThan(a), c.Name + ": the page stays covered at " + t);
                        Assert.That(a - b, Is.LessThan(2.5f), c.Name + ": and it settles softly at " + t);
                    }
                }

                Assert.That(most, Is.InRange(s.Height + 45f, s.Height + 51f), c.Name + ": a little too far");
                Assert.That(Way.FaceFoot(s, Way.SignHitAt + 0.05f), Is.EqualTo(s.Height + 35f).Within(4f), c.Name + ": and at rest with the sign");
                for (float t = Way.ShutAt; t < Way.BiteAt; t += 1f / 240f)
                {
                    (float left, float top, float k) = Way.Face(s, t);
                    Assert.That(left <= 0f && top <= 0f && left + (Sheet.EarthWidth * k) >= s.Width && top + (Sheet.EarthHeight * k) >= s.Height, Is.True, c.Name + ": it covers the screen, shaken or not, at " + t);
                }
            }
        }

        [Test]
        public void TheCheck_StandsWhole_BeforeTheEarthComes()
        {
            Assert.That(Way.Check(Way.LandAt - 0.001f), Is.EqualTo(0f), "no check before the reward lands");
            Assert.That(Way.Check(Way.CheckWholeAt), Is.EqualTo(1f).Within(0.001f));
            Assert.That(Way.SlideAt - Way.CheckWholeAt, Is.GreaterThanOrEqualTo(0.15f - 1e-4f), "it is seen for a moment");
            for (float t = Way.CheckWholeAt; t < Way.SlideAt; t += 1f / 240f)
            {
                Assert.That(Way.Check(t), Is.EqualTo(1f).Within(0.06f), "it stands at " + t);
                foreach (Case c in Cases)
                {
                    PassageScene s = c.Scene;
                    Assert.That(Way.Seen(s, t), Is.Null, c.Name + ": all of the page shows at " + t);
                    Assert.That(s.Puffs.All(p => p.At >= Way.SlideAt) && s.Crumbs.All(p => p.At >= Way.SlideAt), Is.True, "and nothing flies over it yet");
                }
            }
        }

        [Test]
        public void SeveralWonRewards_LandOneAfterAnother_TheCheckWithTheLast_BeforeTheEarthComes()
        {
            Assert.That(Way.Late(1), Is.EqualTo(0f));
            for (int count = 1; count <= RewardRow.Most; count++)
            {
                float late = Way.Late(count);
                Assert.That(Way.LandsAt(count - 1, count), Is.EqualTo(Way.LandAt + late).Within(1e-5f));
                Assert.That(Way.Landed(Way.LandsAt(0, count) - 0.001f, count), Is.EqualTo(0));
                Assert.That(Way.Landed(Way.LandAt + late + 0.001f, count), Is.EqualTo(count));
                for (int next = 1; next <= RewardRow.Most; next++)
                {
                    // The passage's own time: the page's until a lone one would land, held back while they do, then that much behind, and more from the trowel on.
                    float rest = Way.Rest(next);
                    Assert.That(Way.Tale(0.5f, count, next), Is.EqualTo(0.5f));
                    Assert.That(Way.Tale(Way.LandAt, count, next), Is.EqualTo(Way.LandAt).Within(1e-5f));
                    Assert.That(Way.Tale(Way.SlideAt + late, count, next), Is.EqualTo(Way.SlideAt).Within(1e-5f));
                    Assert.That(Way.Tale(Way.ReadableAt + late, count, next), Is.EqualTo(Way.ReadableAt).Within(1e-5f));
                    Assert.That(Way.Tale(Way.TrowelFrom + late + rest, count, next), Is.EqualTo(Way.TrowelFrom).Within(1e-5f));
                    Assert.That(Way.Tale(Way.TapsAt + late + rest, count, next), Is.EqualTo(Way.TapsAt).Within(1e-5f));
                    for (float t = 0f; t < 5f; t += 1f / 240f)
                    {
                        Assert.That(Way.Tale(t + (1f / 240f), count, next) - Way.Tale(t, count, next), Is.InRange(0.2f / 240f, 1.01f / 240f), "it runs on at " + t);
                    }
                }

                foreach (Case c in Cases)
                {
                    PassageScene s = c.Scene;
                    for (int i = 0; i < count; i++)
                    {
                        float lands = Way.LandsAt(i, count);
                        Assert.That(Way.Won(s, Way.HoldEnds + (i * Way.PopApart) - 0.001f, i, count).Shows, Is.False, "it leaps out in its turn");
                        Assert.That(Way.Won(s, lands + 0.001f, i, count).Shows, Is.False, "and is in the bar's icon in its turn");
                        PassagePose last = Way.Won(s, lands - 0.0001f, i, count);
                        Assert.That(Apart(last.X, last.Y, s.SpotX, s.SpotY), Is.LessThan(3f), c.Name + ": all in the one checkpoint");
                        Assert.That(last.ScaleX, Is.EqualTo(0.33f).Within(0.01f), c.Name + ": shrunk to a third of the bar's icon");
                        Assert.That(Way.Won(s, lands - 0.056f, i, count).ScaleX, Is.GreaterThan(0.9f), c.Name + ": over its last three frames");
                        Assert.That(Way.WonCount(lands - 0.13f, i, count), Is.EqualTo(1f).Within(0.01f), "its count flies with it");
                        Assert.That(Way.WonCount(lands - 0.055f, i, count), Is.LessThan(0.001f), "and is dropped before that");
                        Assert.That(Way.WonGround(s, lands - 0.001f, i, count).Light.Alpha, Is.LessThan(0.01f), "its light never lies over the bar's icon");
                        for (float t = Way.HoldEnds + (i * Way.PopApart); t < lands; t += 1f / 60f)
                        {
                            PassagePose won = Way.Won(s, t, i, count);
                            Assert.That(won.X > 0f && won.X < s.Width && won.Y > 0f && won.Y < s.Height, Is.True, c.Name + ": on the page all the way at " + t);
                        }
                    }

                    // Several hang whole beside each other, a clear gap between them, for a quarter of a second before the first flies.
                    float from = Way.HoldEnds + 0.12f + ((count - 1) * Way.PopApart);
                    for (float t = from; count > 1 && t < from + 0.249f; t += 1f / 120f)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            PassagePose one = Way.Won(s, t, i, count);
                            float half = one.ScaleX * s.SpotSize / 2f;
                            Assert.That(one.X - half > 20f && one.X + half < s.Width - 20f, Is.True, c.Name + ": " + count + " hang side by side on the page");
                            Assert.That((one.X, one.Y), Is.EqualTo((Way.Won(s, from, i, count).X, Way.Won(s, from, i, count).Y)), "still");
                            Assert.That(Way.WonCount(t, i, count), Is.EqualTo(1f).Within(0.2f), "its count with it");
                            if (i > 0)
                            {
                                Assert.That(one.X - half - (Way.Won(s, t, i - 1, count).X + half), Is.GreaterThan(half * 0.5f), c.Name + ": clear of each other");
                            }
                        }
                    }

                    // The last lands late seconds after a lone one would, and the earth waits for it: none of it is there until its check has stood as long as one's.
                    Assert.That(Way.Seen(s, Way.Tale(Way.LandAt + late + Way.CheckFor + 0.149f, count)), Is.Null, c.Name + ": " + count + " rewards");
                    Assert.That(Way.Covered(s, Way.Tale(1.2f + late, count)), Is.EqualTo(Way.Covered(s, 1.2f)).Within(0.001f), c.Name + ": and it comes down as with one");
                }

                // The checkpoint answers each: a bump for all but the last, whose count then shrinks into the check over four to five frames.
                for (int i = 0; i + 1 < count; i++)
                {
                    Assert.That(Way.Bump(Way.LandsAt(i, count) + 0.0375f, count), Is.EqualTo(1.2f).Within(0.01f));
                }

                Assert.That(Way.Bump(Way.LandAt + late, count), Is.EqualTo(1f).Within(0.01f));
                Assert.That(Way.CountLeft(Way.LandAt + late - 0.001f, count), Is.EqualTo(1f));
                Assert.That(Way.CountLeft(Way.LandAt + late + (4f / 60f), count), Is.InRange(0.001f, 0.5f));
                Assert.That(Way.CountLeft(Way.LandAt + late + (5f / 60f), count), Is.EqualTo(0f));
            }
        }

        [Test]
        public void FromTheTapsOn_NothingLiesOverTheBeds()
        {
            var pieces = new PassagePiece[Way.LipPieces];
            foreach (Case c in Cases)
            {
                PassageScene s = c.Scene;
                for (float t = Way.TapsAt; t < Way.Seconds; t += 1f / 240f)
                {
                    if (Way.Hole(s, t) is Box hole)
                    {
                        Assert.That(c.Beds.Within(hole), Is.True, c.Name + ": the earth is off them at " + t);
                        for (int i = 0, n = Way.Lips(s, hole, t, pieces); i < n; i++)
                        {
                            // The upper edge hangs into the trench by its wall's height; the others by a clod.
                            Box to = pieces[i].To;
                            Assert.That(to.Right <= c.Beds.Left || to.Left >= c.Beds.Right || to.Bottom <= c.Beds.Top || to.Top >= c.Beds.Bottom, Is.True, c.Name + ": the edge " + to + " lies over the beds " + c.Beds + " at " + t);
                        }

                        for (int i = 0; i < Way.LooseClods; i++)
                        {
                            Off(c, Way.Loose(s, i, t), Sheet.Turves[Way.LooseKind(i)], "loose clod " + i + " at " + t);
                        }

                        for (int i = 0; i < Way.JointClods; i++)
                        {
                            Off(c, Way.Joint(s, i, t), Sheet.Turves[Way.JointKind(i)], "corner clod " + i + " at " + t);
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
                        Off(c, Way.ThrownClod(s, i, t), Sheet.Turves[Way.ThrownKind(i)], "thrown clod " + i + " at " + t);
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
                        Near(pose(t), pose(t + (1f / 60f)), frame * drop, turn, 1.4f, c.Name + ": " + name + " at " + t);
                    }

                    for (float t = 0f; t < Way.Seconds; t += fine)
                    {
                        if (!Blows.Any(at => t <= at && t + fine >= at))
                        {
                            Near(pose(t), pose(t + fine), 5f * drop, 1f, 0.035f, c.Name + ": " + name + " just after " + t);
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
            yield return ("the sign", t => Way.Sign(s, t) is { Shows: true } w ? w.Part(0f, Way.BoardY, w.Board, 200f) : default, 240f, 8f);
            yield return ("the plank", t => Way.Sign(s, t) is { Shows: true } w ? w.Part(0f, Way.PlankY, w.Plank, 60f) : default, 240f, 8f);
            yield return ("the won reward", t => Way.Won(s, t), 60f, 8f);
            yield return ("the heap", t => Way.Heap(s, t), 20f, 4f);
            yield return ("the beetle", t => t > Way.StabAt && t < Way.StabAt + 0.15f ? default : Way.Beetle(s, -1, t), 50f, 12f);
            yield return ("the left tongue", t => Way.Tongue(s, false, t), 110f, 1f);
            yield return ("the right tongue", t => Way.Tongue(s, true, t), 110f, 1f);
            for (int i = 0; i < s.Ahead.Length; i += 3)
            {
                int k = i;
                yield return ("tumbling clod " + k, t => Way.Ahead(s, k, t).Clod, 140f, 30f);
                yield return ("rolling clod " + k, t => k < s.Rolls.Length ? Way.Roll(s, k, t) : default, 140f, 30f);
            }

            for (int i = 0; i < Way.LooseClods; i++)
            {
                int k = i;
                yield return ("loose clod " + k, t => Way.Loose(s, k, t), 110f, 14f);
            }

            for (int i = 0; i < Way.JointClods; i++)
            {
                int k = i;
                yield return ("corner clod " + k, t => Way.Joint(s, k, t), 210f, 14f);
            }

            yield return ("the heap bursting", t => Way.HeapBursts(s, t), 20f, 4f);

            for (int i = 0; i < Way.ThrownClods; i++)
            {
                int k = i;
                yield return ("thrown clod " + k, t => Way.ThrownClod(s, k, t), 220f, 14f);
            }

            for (int i = 0; i < Way.Sprouts; i++)
            {
                int k = i;
                yield return ("sprout " + k, t => Way.Sprout(s, k, t), 60f, 18f);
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
                Assert.That(won.ScaleX, Is.EqualTo(0.33f).Within(0.01f), c.Name + ": a third of the bar's icon");

                // The card's count and "+" lie over the trowel from before it touches the card until the card draws it itself.
                bool over = false;
                for (float t = Way.Bite2At; t < Way.CardAt; t += 1f / 240f)
                {
                    PassageTrowel at = Way.Trowel(s, t);
                    Assert.That(over && !Way.OverCard(s, t), Is.False, c.Name + ": not under it again at " + t);
                    over = Way.OverCard(s, t);
                    Assert.That(over || t < Way.TapsAt || !TrowelOutline.Any(o => { (float X, float Y) p = OnTrowel(at, o); return s.Card.Contains(p.X, p.Y); }), Is.True, c.Name + ": the trowel is over the card's count at " + t);
                }

                Assert.That(over, Is.True, c.Name);
            }
        }

        [Test]
        public void TheFirstBite_BreaksTheHeap_AndCoversTheTrenchsJoints()
        {
            foreach (Case c in Cases)
            {
                PassageScene s = c.Scene;

                // The heap gives way over three frames, thinning and spreading from where it stood, and is gone before the beds are to be seen.
                PassagePose before = Way.Heap(s, Way.BiteAt - 0.0011f), burst = Way.HeapBursts(s, Way.BiteAt);
                Assert.That((burst.X, burst.Y, burst.ScaleX, burst.Alpha), Is.EqualTo((before.X, before.Y, before.ScaleX, 1f)).Using<(float X, float Y, float K, float A)>((a, b) => Apart(a.X, a.Y, b.X, b.Y) < 1f && Math.Abs(a.K - b.K) < 0.02f && Math.Abs(a.A - b.A) < 0.01f), c.Name);
                for (int frame = 1; frame <= 3; frame++)
                {
                    PassagePose next = Way.HeapBursts(s, Way.BiteAt + (frame / 60f));
                    Assert.That(next.Shows && next.Alpha < burst.Alpha && next.ScaleX > burst.ScaleX, Is.True, c.Name + ": frame " + frame);
                    burst = next;
                }

                Assert.That(Way.HeapBursts(s, Way.BiteAt + 0.06f).Shows, Is.False, c.Name);

                // Where the right side of the trench ends over the lower one a clod lies over every part of the joint.
                for (float t = Way.BiteAt + 0.03f; t < Way.OpenAt; t += 1f / 120f)
                {
                    if (Way.Hole(s, t) is not Box h || h.Right > s.Width || h.Bottom > s.Height)
                    {
                        continue;
                    }

                    for (float down = 0f; down <= 150f; down += 10f)
                    {
                        Assert.That(Enumerable.Range(0, Way.JointClods).Any(i => Covers(Way.Joint(s, i, t), Sheet.Turves[Way.JointKind(i)], h.Right - 50f, h.Bottom + down)), Is.True, c.Name + ": " + down + " down the joint at " + t);
                    }
                }

                // No leaf off the sign hangs over the empty "Find:".
                for (float t = Way.BiteAt; t < Way.OpenAt; t += 1f / 240f)
                {
                    for (int i = 0; i < s.Leaves.Length && Way.Hole(s, t) is Box hole && hole.Top < c.Find.Bottom; i++)
                    {
                        PassagePose leaf = Way.Leaf(s, i, t);
                        Assert.That(leaf.Shows && c.Find.Contains(leaf.X, leaf.Y), Is.False, c.Name + ": leaf " + i + " at " + t);
                    }
                }
            }
        }

        /// <summary>Whether a cell at its pose covers a point: its box, less a tenth all round for its ragged outline.</summary>
        private static bool Covers(PassagePose at, PassageCell cell, float x, float y)
        {
            float a = -at.Turn * (float)Math.PI / 180f, dx = x - at.X, dy = y - at.Y, cos = (float)Math.Cos(a), sin = (float)Math.Sin(a);
            float px = (((dx * cos) - (dy * sin)) / (at.ScaleX * cell.Scale)) + cell.AnchorX, py = (((dx * sin) + (dy * cos)) / (at.ScaleY * cell.Scale)) + cell.AnchorY;
            return at.Shows && px > cell.Source.Width * 0.1f && px < cell.Source.Width * 0.9f && py > cell.Source.Height * 0.1f && py < cell.Source.Height * 0.9f;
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
            var boxes = new Box[4];
            var lips = new PassagePiece[Way.LipPieces];
            var heap = new PassagePiece[4];
            var edges = new Box(0f, 0f, Sheet.EdgesWidth, Sheet.EdgesHeight);
            foreach (Case c in Cases)
            {
                PassageScene s = c.Scene;
                for (float t = Way.BiteAt; t < Way.OpenAt; t += 1f / 60f)
                {
                    Box hole = Way.Hole(s, t)!.Value, seen = Way.Seen(s, t)!.Value;
                    int n = Way.FaceBoxes(s, hole, boxes), m = Way.Lips(s, hole, t, lips);
                    (float left, float top, float k) = Way.Face(s, t);
                    Assert.That(left <= 0f && top <= 0f && left + (Sheet.EarthWidth * k) >= s.Width && top + (Sheet.EarthHeight * k) >= s.Height, Is.True, c.Name + ": the earth's picture covers the screen at " + t);
                    for (float y = 3f; y < s.Height; y += 31f)
                    {
                        for (float x = 3f; x < s.Width; x += 31f)
                        {
                            int covers = 0;
                            for (int i = 0; i < n; i++)
                            {
                                covers += boxes[i].Contains(x, y) ? 1 : 0;
                            }

                            Assert.That(covers, Is.LessThanOrEqualTo(1), c.Name + ": once, (" + x + ", " + y + ") at " + t);
                            Assert.That(covers == 1 || seen.Contains(x, y), Is.True, c.Name + ": the page is drawn wherever it shows, (" + x + ", " + y + ") at " + t);
                        }
                    }

                    for (int i = 0; i < m; i++)
                    {
                        Whole(lips[i], edges, Sheet.EdgeScale, Sheet.EdgeScale, c.Name + ": edge " + i + " at " + t);
                    }

                    PassagePose at = Way.Heap(s, t);
                    for (int i = 0, h = Way.HeapLeft(s, hole, t, heap); i < h; i++)
                    {
                        Whole(heap[i], Sheet.Heap.Source, at.ScaleX, at.ScaleY, c.Name + ": the heap at " + t);
                    }
                }

                // While the slide comes down the page is drawn wherever its face does not reach.
                for (float t = Way.SlideAt; t < Way.ShutAt; t += 1f / 60f)
                {
                    Assert.That(Way.Seen(s, t)!.Value.Top, Is.LessThan(Math.Max(1f, Way.FaceFoot(s, t))), c.Name);
                }
            }
        }

        /// <summary>
        /// On every phone the broken edge reaches along all of each side that is on the screen, from corner to corner, as far as its
        /// picture's earth is solid there, not its box: the side walls used to stand as loose columns with a sawn-off top on tall ones.
        /// </summary>
        [Test]
        public void TheTrenchsSides_ReachFromCornerToCorner_WhileTheyAreInView()
        {
            var lips = new PassagePiece[Way.LipPieces];
            foreach (Case c in Cases)
            {
                PassageScene s = c.Scene;
                for (float t = Way.BiteAt; t < Way.OpenAt; t += 1f / 240f)
                {
                    Box hole = Way.Hole(s, t)!.Value;
                    int m = Way.Lips(s, hole, t, lips);
                    for (int k = 0; k <= 60; k++)
                    {
                        // Points where the face is cut, and just inside the edge where the wall itself stands, all round.
                        float x = hole.Left - 20f + (k / 60f * (hole.Width + 40f)), y = hole.Top - 20f + (k / 60f * (hole.Height + 40f));
                        foreach ((float px, float py) in new[] { (x, hole.Top - 21f), (x, hole.Bottom + 21f), (hole.Left - 21f, y), (hole.Right + 21f, y) })
                        {
                            if (px > 0f && py > 0f && px < s.Width && py < s.Height)
                            {
                                Assert.That(Enumerable.Range(0, m).Any(i => Solid(lips[i], px, py, 0f)), Is.True, c.Name + ": the face's cut is bare at (" + px + ", " + py + "), " + t);
                            }
                        }
                    }

                    // While any of a side wall's earth is in view it begins under the upper edge's earth and ends in the lower one's.
                    foreach ((float edge, float reach, bool right) in new[] { (hole.Left, Sheet.LipLeftIn.Max(), false), (hole.Right, Sheet.LipRightIn.Max(), true) })
                    {
                        bool seen = right ? edge - reach < s.Width : edge + reach > 0f;
                        for (float y = Math.Max(0f, hole.Top); seen && y < Math.Min(s.Height, hole.Bottom); y += 20f)
                        {
                            float x = right ? edge + 40f : edge - 40f;
                            Assert.That(Enumerable.Range(0, m).Any(i => Solid(lips[i], x, y, 0f)), Is.True, c.Name + ": the " + (right ? "right" : "left") + " wall is gone at " + y + ", " + t);
                        }
                    }
                }

                Box last = Way.Hole(s, Way.OpenAt - 0.0001f)!.Value;
                Assert.That(last.Left + Sheet.LipLeftIn.Max() <= 0f && last.Right - Sheet.LipRightIn.Max() >= s.Width && last.Top + Sheet.LipTopIn.Max() <= 0f && last.Bottom - Sheet.LipBottomIn.Max() >= s.Height, Is.True, c.Name + ": nothing of it is left at the end");
            }
        }

        /// <summary>Whether a piece of the trench's edges has solid earth at a point, by its picture's own depths.</summary>
        private static bool Solid(PassagePiece piece, float x, float y, float near)
        {
            if (!piece.To.Contains(x, y))
            {
                return false;
            }

            float px = (piece.Source.Left + ((x - piece.To.Left) / Sheet.EdgeScale)), py = piece.Source.Top + ((y - piece.To.Top) / Sheet.EdgeScale);
            foreach ((PassageCell cell, float[] inward, float[] outward, bool flat, bool ends) in new[]
            {
                (Sheet.LipTop, Sheet.LipTopIn, Sheet.LipTopOut, true, false), (Sheet.LipBottom, Sheet.LipBottomIn, Sheet.LipBottomOut, true, true),
                (Sheet.LipLeft, Sheet.LipLeftIn, Sheet.LipLeftOut, false, false), (Sheet.LipRight, Sheet.LipRightIn, Sheet.LipRightOut, false, true),
            })
            {
                Box b = cell.Source;
                if (px < b.Left || px >= b.Right || py < b.Top || py >= b.Bottom)
                {
                    continue;
                }

                // How far inward of the trench's edge the point is, by the strip's own picture (its soil is LipSoil deep outside it).
                float along = flat ? (px - b.Left) / b.Width : (py - b.Top) / b.Height, deep = (flat ? ends ? b.Bottom - py : py - b.Top : ends ? b.Right - px : px - b.Left) * Sheet.EdgeScale;
                int i = Math.Min(inward.Length - 1, (int)(along * inward.Length));
                return deep - Sheet.LipSoil < inward[i] + near && Sheet.LipSoil - deep < outward[i] + near;
            }

            return false;
        }

        /// <summary>No crumb flies across a stone in the earth, and the clods the bites throw leave the screen at their own size.</summary>
        [Test]
        public void TheCrumbs_KeepOffTheStones_AndTheClodsFlyOut()
        {
            foreach (Case c in Cases)
            {
                PassageScene s = c.Scene;
                int flying = 0;
                for (int i = 0; i < s.Crumbs.Length; i++)
                {
                    flying += s.Crumbs[i].Time > 0f ? 1 : 0;
                    for (float t = s.Crumbs[i].At; t < s.Crumbs[i].At + s.Crumbs[i].Time; t += 1f / 120f)
                    {
                        PassagePose crumb = Way.Crumb(s, i, t);
                        Assert.That(crumb.Shows && Way.OnAStone(s, crumb.X, crumb.Y, 0f, t), Is.False, c.Name + ": crumb " + i + " over a stone at " + t);
                    }
                }

                Assert.That(flying, Is.GreaterThan(s.Crumbs.Length / 2), c.Name + ": most of them fly");
                for (int i = 0; i < Way.ThrownClods; i++)
                {
                    PassagePose last = default;
                    float shows = 0f;
                    for (float t = Way.BiteAt; t < Way.Seconds; t += 1f / 480f)
                    {
                        PassagePose at = Way.ThrownClod(s, i, t);
                        if (at.Shows)
                        {
                            Assert.That(!last.Shows || at.ScaleX >= last.ScaleX, Is.True, "it does not shrink away");
                            (last, shows) = (at, t);
                        }
                    }

                    PassageCell cell = Sheet.Turves[Way.ThrownKind(i)];
                    (float X, float Y)[] box = Corners(last, cell);
                    Assert.That(box.All(q => q.X <= 0f) || box.All(q => q.X >= s.Width) || box.All(q => q.Y <= 0f), Is.True, c.Name + ": clod " + i + " is out of the screen as it goes, at " + shows + ": " + last.X + ", " + last.Y);
                }
            }
        }

        /// <summary>The trowel comes home in one arc: hardly turning, all of it on the screen once it is on its way down.</summary>
        [Test]
        public void TheTrowel_ComesHome_InOneArcOnTheScreen()
        {
            foreach (Case c in Cases)
            {
                PassageScene s = c.Scene;
                float turned = 0f, least = float.MaxValue, most = float.MinValue;
                for (float t = Way.Bite2At; t + (1f / 240f) < Way.CardAt; t += 1f / 240f)
                {
                    PassageTrowel a = Way.Trowel(s, t), b = Way.Trowel(s, t + (1f / 240f));
                    turned += Math.Abs(a.Lean - b.Lean);
                    (least, most) = (Math.Min(least, a.Lean), Math.Max(most, a.Lean));
                    Assert.That(Math.Abs(a.Lean - b.Lean), Is.LessThan(3f), c.Name + ": it never spins, at " + t);
                    Assert.That(TrowelOutline.Select(q => OnTrowel(a, q)).All(q => q.X > 0f && q.X < s.Width + 20f && q.Y > 0f && q.Y < s.Height), Is.True, c.Name + ": on the screen at " + t);
                }

                Assert.That(turned, Is.LessThan(180f), c.Name + ": half a turn at the most, all in all");
            }
        }

        /// <summary>A shape hops into its own place on "Find:" and out of nobody's: a twentieth over at the most.</summary>
        [Test]
        public void TheShapes_StayInTheirPlaces()
        {
            for (float t = Way.ShapesAt; t < Way.Seconds; t += 1f / 240f)
            {
                for (int i = 0; i < 7; i++)
                {
                    (float rise, float across, float down, float turn) = Way.Shape(t, i, 7);
                    Assert.That(across <= 1.05f && down <= 1.05f && Math.Abs(turn) <= 4f && rise is >= -0.001f and <= 8f, Is.True, "shape " + i + " at " + t);
                }
            }
        }

        /// <summary>A piece is cut at whole pixels inside its picture and drawn at its own size.</summary>
        private static void Whole(PassagePiece piece, Box picture, float across, float down, string what)
        {
            Box s = piece.Source;
            Assert.That(s.Within(picture) && s.Left % 1f == 0f && s.Top % 1f == 0f && s.Right % 1f == 0f && s.Bottom % 1f == 0f, Is.True, what);
            Assert.That(piece.To.Width, Is.EqualTo(s.Width * across).Within(0.05f), what + ": it never stretches");
            Assert.That(piece.To.Height, Is.EqualTo(s.Height * down).Within(0.05f), what + ": it never stretches");
        }

        [Test]
        public void TheCarving_ShowsEveryGardensShapes_WithoutSeams_TheSameEveryTime()
        {
            for (int stage = 1; stage < GardenStages.All.Count; stage++)
            {
                IReadOnlyList<GardenShape> shapes = new SprigGardenGame(GardenStages.All, stage).Shapes;
                Box[] blocks = Way.CarvedBlocks(shapes, out float width, out float height);
                Assert.That(blocks.Length, Is.EqualTo(shapes.Sum(shape => shape.Cells.Count)));
                Assert.That(width, Is.LessThanOrEqualTo(694f), "garden " + (stage + 1) + ": the row fits the plank");
                Assert.That(height, Is.LessThanOrEqualTo(174f));
                Assert.That(blocks.All(b => b.Within(new Box(0f, 0f, width, height)) && b.Width > 33f), Is.True, "garden " + (stage + 1));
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
        public void ThePlank_HoldsFind_BeforeTheShapes_AtTheirFullSize()
        {
            // "Find:" as wide as it may be and up to six shapes: side by side, in the middle, inside the plank's rim; the shapes as big as without it.
            for (int stage = 1; stage < GardenStages.All.Count; stage++)
            {
                IReadOnlyList<GardenShape> shapes = new SprigGardenGame(GardenStages.All, stage).Shapes;
                Box[] blocks = Way.CarvedBlocks(shapes, out float width, out _);
                Assert.That(blocks[0].Width, Is.InRange(37.3f, 40.01f), "garden " + (stage + 1) + ": as big as before the word was there");
                foreach (float words in new[] { 60f, 130f, 400f })
                {
                    (float find, float carved) = Way.PlankRow(words, width);
                    float w = Math.Min(words, Way.FindWidest), left = find - (w / 2f), right = carved + (width / 2f);
                    Assert.That(carved - (width / 2f) - (find + (w / 2f)), Is.GreaterThan(28f), "garden " + (stage + 1) + ": a gap between them");
                    Assert.That(left, Is.GreaterThan(48f - (Way.PlankWidth / 2f)), "garden " + (stage + 1));
                    Assert.That(right, Is.LessThan((Way.PlankWidth / 2f) - 48f), "garden " + (stage + 1));
                    Assert.That(left + right, Is.EqualTo(0f).Within(7f), "in the middle");
                }
            }

            Assert.That(Sheet.SignPlank.Source.Width, Is.InRange(Way.PlankWidth, Way.PlankWidth + 80f), "the plank's picture");
            Assert.That(Way.PlankWidth, Is.LessThan(1080f - 60f), "on a phone's page");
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
                    Assert.That(width <= 694f && height <= 174f && blocks.Length == shapes.Sum(s => s.Cells.Count), Is.True, count + " shapes: " + width + " × " + height);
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
            Assert.That(PngSize(Path.Combine(folder, OwnerPictures.GardenPassageEdges + ".png")), Is.EqualTo((Sheet.EdgesWidth, Sheet.EdgesHeight)));
            Assert.That(new[] { OwnerPictures.GardenPassage + ".png", OwnerPictures.GardenPassageEdges + ".png", OwnerPictures.GardenPassageEarthFile }.Sum(f => new FileInfo(Path.Combine(folder, f)).Length), Is.LessThan(3_800_000), "the passage's weight");
            PassageCell[] cells = typeof(Sheet).GetFields().Where(f => f.FieldType == typeof(PassageCell)).Select(f => (PassageCell)f.GetValue(null)!).ToArray();
            Assert.That(cells.Length, Is.EqualTo(6 + 20));
            Assert.That(Sheet.SlideLeftFoot.Length == 48 && Sheet.SlideRightFoot.Length == 48, Is.True, "each tongue's foot along its width");
            var sheet = new Box(0f, 0f, Sheet.Width, Sheet.Height);
            var edges = new Box(0f, 0f, Sheet.EdgesWidth, Sheet.EdgesHeight);
            for (int i = 0; i < cells.Length; i++)
            {
                Box a = cells[i].Source;
                bool edge = cells[i].Scale == Sheet.EdgeScale;
                Assert.That(a.Within(edge ? edges : sheet) && a.Width > 8f && a.Height > 8f, Is.True, a.ToString());
                Assert.That(a.Left % 1f + a.Top % 1f + a.Right % 1f + a.Bottom % 1f, Is.EqualTo(0f), "whole pixels: the phone cuts on them");
                Assert.That(cells[i].AnchorX >= 0f && cells[i].AnchorX <= a.Width && cells[i].AnchorY >= 0f && cells[i].AnchorY <= a.Height && cells[i].Scale > 0f, Is.True, a.ToString());
                for (int j = i + 1; j < cells.Length; j++)
                {
                    Box b = cells[j].Source;
                    Assert.That((cells[j].Scale == Sheet.EdgeScale) != edge || a.Right + 2f <= b.Left || b.Right + 2f <= a.Left || a.Bottom + 2f <= b.Top || b.Bottom + 2f <= a.Top, Is.True, a + " and " + b + " would run into each other");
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
