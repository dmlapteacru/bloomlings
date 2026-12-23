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
                    var scene = new SlingshotPassageScene(r, w, u, parts.X(bar.Track.At(i, bar.Track.First(i))), r.Bar.CenterY, parts.Checkpoint, Way.Pouch(r, Twig));
                    yield return new Case(w + "×" + h + ", out of table " + (i + 1), r, scene, safe, w, h, u);
                }
            }
        }

        private static IEnumerable<SlingshotPassageTimes> All => Enumerable.Range(1, Way.Most).SelectMany(won => Enumerable.Range(1, Way.Most).Select(next => Way.Times(won, next)));

        /// <summary>The passages between tables that give as many rewards each.</summary>
        private static IEnumerable<SlingshotPassageTimes> Even => Enumerable.Range(1, Way.Most).Select(n => Way.Times(n, n));

        [Test]
        public void TheMoments_ComeInOrder_AndTheWhole_IsShort()
        {
            SlingshotPassageTimes one = Way.Times(1, 1);
            Assert.That(one.TapsAt, Is.LessThanOrEqualTo(2.56f), "from the first motion to the next shot");
            Assert.That(Way.Hold, Is.LessThan(0.1f), "no standstill before it");
            Assert.That(Way.Quiet, Is.LessThan(SlingshotPhysicsLook.ClearedDelay - 0.2f), "nor after the last thing went");
            foreach (SlingshotPassageTimes t in All)
            {
                string name = t.Won + " won, " + t.Next + " next";
                Assert.That(new[] { t.LeapAt, t.LandAt, t.CheckAt, t.StageTurnAt, t.CatchAt, t.ScrollAt, t.LiftAt, t.FlipAt, t.DrawAt, t.ReleaseAt, t.HitAt, t.BurstAt, t.LoadAt(0), t.LoadAt(1), t.LoadAt(2), t.TapsAt, t.Ends }, Is.Ordered.Ascending, name);
                Assert.That(new[] { t.GrassAt, t.SinkAt, t.SunkAt, t.RiseAt, t.RisenAt, t.GoOnAt }, Is.Ordered.Ascending, name);
                float last = t.LeapAt + (t.Step * (t.Won - 1));
                Assert.That(t.LeapAt - Way.WonFor, Is.InRange(0.17f, 0.36f), name + ": the won rewards stand at their full size to be seen, longer for more");
                Assert.That(t.SinkAt, Is.InRange(last, last + 0.05f), name + ": the table goes once the last reward has left it");
                Assert.That(t.SinkAt - t.GrassAt, Is.InRange(6f / 60f, 9.1f / 60f), "the grass from nothing to its height, frame by frame, before the table moves");
                Assert.That(t.RiseAt, Is.GreaterThanOrEqualTo(t.SunkAt), "the empty table is under the ground before the next one comes up");
                Assert.That(t.GoOnAt, Is.InRange(t.RisenAt, t.LiftAt), name + ": the game goes on while the target only sways");
                Assert.That(t.LiftAt - t.CatchAt, Is.GreaterThanOrEqualTo(0.5f), name + ": time to read the number and the rewards");
                Assert.That(t.FlipAt - t.FliesOffAt(t.Next - 1), Is.InRange(0.06f, 0.09f), name + ": the board turns once the last reward is off it");
                Assert.That(t.Next == 1 || t.FliesOffAt(0) - t.LiftAt >= 0.05f, Is.True, name + ": they lift off together before the first flies");
                Assert.That(t.DrawAt, Is.GreaterThanOrEqualTo(t.FlipAt + Way.FlipFor - 1e-5f), "Twig draws once the eye is open");
                Assert.That(t.ReleaseAt - t.DrawAt, Is.GreaterThanOrEqualTo(0.3f), "and it is open 0.3 s before the acorn flies");
                Assert.That(t.FliesInAt(t.Next - 1), Is.LessThan(t.ReleaseAt), "every next reward is on the bar before he lets go");
                Assert.That(t.BurstAt - t.HitAt, Is.LessThanOrEqualTo(3.1f / 60f), "it bursts while it is still knocked back");
                Assert.That(t.LoadAt(0) - Way.LoadFor, Is.GreaterThan(t.BurstAt + 0.04f), "the boards are flying before the first things come");
                Assert.That(t.LoadAt(2), Is.LessThan(t.TapsAt), "everything stands when taps are taken");
                Assert.That(t.Ends - t.TapsAt, Is.LessThanOrEqualTo(0.55f), "little settles after that");
                Assert.That(Enumerable.Range(0, t.Won).Select(t.LandsAt).Max(), Is.EqualTo(t.LandAt).Within(1e-5f));
                Assert.That(t.Won == 1 || (t.Step >= 5f / 60f && t.Step <= 6f / 60f), Is.True, "five or six frames from one arrival to the next");
                Assert.That((t.LandedBy(t.FirstLandAt - 1e-4f), t.LandedBy(t.FirstLandAt + 1e-4f), t.LandedBy(t.LandAt + 1e-4f)), Is.EqualTo((0, 1, t.Won)));
            }

            Assert.That(Way.Times(5, 5).TapsAt, Is.LessThan(3.25f), "five rewards and five: the time to see each, no more");
            Assert.That(Way.Times(0, 0), Is.SameAs(one));
            Assert.That(Way.Times(99, 99), Is.SameAs(Way.Times(Way.Most, Way.Most)));
        }

        [Test]
        public void TheRewards_OneToFive_StandInsideTheMiddleBoard_ApartFromTheWordsAndEachOther()
        {
            for (int count = 1; count <= Way.Most; count++)
            {
                var icons = new List<Box>();
                var counts = new List<Box>();
                float middle = Way.RewardsY(count);
                (float high, float tall, float wide) = Way.Words(count);
                for (int i = 0; i < count; i++)
                {
                    (float x, float y, float size) = Way.Place(i, count);
                    var icon = Box.FromCenter(x, y + middle, size, size);
                    (float down, float letters, float widest) = Way.Count(size);
                    // The count as wide as it may be, with its outline.
                    var text = Box.FromCenter(x, y + middle + down, widest, letters * 0.85f);
                    Assert.That(Round(icon).Max(Far), Is.LessThanOrEqualTo(Sheet.Bed), count + " rewards: " + i + " is on the board's face");
                    Assert.That(Corners(text).Max(Far), Is.LessThanOrEqualTo(Sheet.Bed + 30f), count + " rewards: the longest count of " + i + " reaches its turned ring at the most");
                    Assert.That(icon.Top, Is.GreaterThan(high + (tall * 0.35f)), count + " rewards: under the words");
                    Assert.That(icons.All(o => Math.Abs(o.CenterX - icon.CenterX) >= size - 1f || Math.Abs(o.CenterY - icon.CenterY) >= size - 1f), Is.True, count + " rewards: apart");
                    float digit = 0.6f * letters;
                    Assert.That(counts.All(o => o.Left >= text.Right + digit || o.Right <= text.Left - digit || o.Top >= text.Bottom || o.Bottom <= text.Top), Is.True, count + " rewards: a digit's width between two counts, \"1000\" and \"×10\" are two things");
                    icons.Add(icon);
                    counts.Add(text);
                }

                Assert.That(icons.Average(b => b.CenterX), Is.EqualTo(0f).Within(1f), count + " rewards: in the middle");
                float words = wide / 2f, top = -high + (tall / 2f);
                Assert.That(Math.Sqrt((words * words) + (top * top)), Is.LessThanOrEqualTo(Sheet.Bed + 12f), count + " rewards: the words fit over them");
            }
        }

        [Test]
        public void TheTarget_NeverHangsStill_UntilItIsHit_AndThenIsKnockedBack_NotDrawnTogether()
        {
            foreach (SlingshotPassageTimes t in Even)
            {
                foreach (Case c in Cases)
                {
                    SlingshotPassageScene s = c.Scene;
                    for (float p = t.CatchAt; p < t.HitAt; p += 1f / 60f)
                    {
                        // Its foot, three frames on: never at the same place (a third of a second's halt is what the owner saw).
                        (float x0, float y0) = Way.Boards(s, Way.Hang(s, t, p), 0f, SlingshotPassageScene.FootY);
                        float moved = Enumerable.Range(1, 3).Max(i =>
                        {
                            (float x, float y) = Way.Boards(s, Way.Hang(s, t, p + (i / 60f)), 0f, SlingshotPassageScene.FootY);
                            return Math.Abs(x - x0) + Math.Abs(y - y0);
                        });
                        Assert.That(moved, Is.GreaterThan(0.9f * s.K), c.Name + ": it halts at " + p);
                    }

                    // The blow takes its height, not its width: it tips away from its upper edge and swings aside, and bursts while it still does.
                    SlingshotPassagePose before = Way.Target(s, t, t.HitAt), back = Way.Target(s, t, t.BurstAt - 1e-4f), going = Way.Target(s, t, t.BurstAt - (1f / 60f));
                    Assert.That(going.ScaleY - back.ScaleY, Is.GreaterThan(0.012f * s.K), c.Name + ": it never settles in the shortened shape");
                    Assert.That(Math.Abs((back.ScaleX / before.ScaleX) - 1f), Is.LessThan(0.004f), c.Name);
                    Assert.That(back.ScaleY / before.ScaleY, Is.InRange(0.84f, 0.9f), c.Name);
                    Assert.That(Math.Abs(back.Turn - before.Turn), Is.GreaterThan(4f), c.Name);
                }
            }

        }

        [Test]
        public void TheMiddleBoard_TurnsAsABoard_WithAnEdgeAndAShadow_NothingBeforeIt()
        {
            foreach (SlingshotPassageTimes t in Even)
            {
                SlingshotPassageScene s = Cases[0].Scene;
                Assert.That((Way.Body(t, t.FlipAt), Way.MiddleShade(s, t, t.FlipAt).Shows), Is.EqualTo((0f, false)), "flat until it turns");
                Assert.That(Math.Abs(Way.Body(t, t.DrawAt)), Is.LessThan(0.01f), "and flat again");
                Assert.That(Way.MiddleShade(s, t, t.DrawAt).Shows, Is.False);
                Assert.That(Enumerable.Range(1, 8).Max(i => Math.Abs(Way.Body(t, t.FlipAt + (i / 60f)))), Is.GreaterThan(30f), "its edge is seen as it turns");
                (float x, float y) = (Cases[0].Page.Bar.CenterX + (90f * Cases[0].U), Cases[0].Page.Bar.CenterY);
                SlingshotPassagePose first = Way.Middle(s, t, t.FlipAt - (1f / 60f), out _);
                (float bx, float by) = (first.X, first.Y);
                for (float p = t.FlipAt; p < t.HitAt; p += Frame)
                {
                    SlingshotPassagePose middle = Way.Middle(s, t, p, out bool eye);
                    // The middle of its thickness, half way from the face to the back.
                    (float mx, float my) = (middle.X, middle.Y + (0.5f * Way.Body(t, p) * s.K));
                    Assert.That(Math.Abs(mx - bx) + Math.Abs(my - by), Is.LessThan(4f * s.K), "it turns in its place, at " + p);
                    (bx, by) = (mx, my);
                    if (Math.Abs(middle.ScaleY / middle.ScaleX) > 0.9f && !eye)
                    {
                        continue;
                    }

                    // From where it plainly turns on: every reward is over the board's ring.
                    for (int i = 0; i < t.Next; i++)
                    {
                        SlingshotPassagePose reward = Way.Fly(s, t, p, i, x, y, s.SpotSize);
                        float foot = reward.Y + (0.6f * Way.Place(i, t.Next).Size * reward.ScaleY);
                        Assert.That(!reward.Shows || foot < s.Y - (0.78f * Sheet.Rim * s.K), Is.True, t.Next + " next: reward " + i + " hangs before the turning board at " + (p - t.FlipAt));
                    }
                }
            }
        }

        [Test]
        public void TheNextRewards_LeaveTheTarget_ForTheBar_BeforeTwigShoots()
        {
            foreach (SlingshotPassageTimes t in Even)
            {
                foreach (Case c in Cases)
                {
                    SlingshotPassageScene s = c.Scene;
                    (float x, float y, float size) = (c.Page.Bar.CenterX + (90f * c.U), c.Page.Bar.CenterY, s.SpotSize);
                    for (int i = 0; i < t.Next; i++)
                    {
                        Assert.That(Way.Fly(s, t, t.LiftAt - 1e-4f, i, x, y, size).Shows, Is.False, "on the board until they lift off");
                        (float ox, float oy, float side) = Way.Place(i, t.Next);
                        (float bx, float by) = Way.Boards(s, Way.Hang(s, t, t.LiftAt), ox, Way.RewardsY(t.Next) + oy);
                        SlingshotPassagePose first = Way.Fly(s, t, t.LiftAt + 1e-4f, i, x, y, size), last = Way.Fly(s, t, t.FliesInAt(i) - 1e-4f, i, x, y, size);
                        Assert.That(Math.Abs(first.X - bx) + Math.Abs(first.Y - by), Is.LessThan(2f * c.U), c.Name + ": from its place on the board");
                        Assert.That(first.ScaleX, Is.EqualTo(s.K).Within(0.02f * s.K));
                        Assert.That(Math.Abs(last.X - x) + Math.Abs(last.Y - y), Is.LessThan(4f * c.U), c.Name + ": into its checkpoint");
                        Assert.That(last.ScaleX * side / size, i == 0 ? Is.EqualTo(1f).Within(0.06f) : (NUnit.Framework.Constraints.IResolveConstraint)Is.LessThan(0.5f), "the first becomes its icon, the others shrink into it");
                        Assert.That(Way.Fly(s, t, t.FliesInAt(i) + 1e-4f, i, x, y, size).Shows, Is.False);
                    }
                }

                Assert.That(Way.FlyingCount(0.4f), Is.EqualTo(1f));
                Assert.That(Way.FlyingCount(0.7f), Is.EqualTo(0f), "no number of it over the bar's");
            }
        }

        [Test]
        public void NoBoard_FallsOverTwig()
        {
            foreach (Case c in Cases)
            {
                SlingshotPassageTimes t = Way.Times(1, 1);
                Box frame = SlingshotPhysicsLook.TwigFrameBox(c.Page, Twig);
                // Him and his slingshot, without the frame's empty rim.
                Box twig = new Box(frame.Left + (0.06f * frame.Width), frame.Top + (0.12f * frame.Height), frame.Left + (0.79f * frame.Width), frame.Top + (0.95f * frame.Height));
                for (float p = t.BurstAt; p < t.TapsAt; p += Frame)
                {
                    for (int i = 0; i < Way.BrokenPieces; i++)
                    {
                        SlingshotPassagePose at = Way.BrokenPiece(c.Scene, t, p, i);
                        SlingshotPassageCell cell = Way.BrokenCell(i);
                        float share = Covered(twig, at, cell.Source.Width * cell.Scale * at.ScaleX, cell.Source.Height * cell.Scale * at.ScaleY);
                        Assert.That(share, Is.LessThan(i < Way.BrokenBoards ? 0.02f : 0.12f), c.Name + ": piece " + i + " hides him at " + (p - t.BurstAt));
                    }
                }
            }
        }

        /// <summary>The share of a box a turned picture lies over, asked at 20 × 20 places.</summary>
        private static float Covered(in Box box, in SlingshotPassagePose at, float w, float h)
        {
            int over = 0;
            double a = -at.Turn * Math.PI / 180.0;
            for (int i = 0; i < 400; i++)
            {
                double x = box.Left + (box.Width * ((i % 20) + 0.5f) / 20f) - at.X, y = box.Top + (box.Height * ((i / 20) + 0.5f) / 20f) - at.Y;
                over += at.Shows && Math.Abs((x * Math.Cos(a)) - (y * Math.Sin(a))) < w / 2f && Math.Abs((x * Math.Sin(a)) + (y * Math.Cos(a))) < h / 2f ? 1 : 0;
            }

            return over / 400f;
        }

        [Test]
        public void TheTarget_HangsBetweenTheTimerAndTheSlingshot_OnEveryScreen()
        {
            foreach (Case c in Cases)
            {
                SlingshotPassageScene s = c.Scene;
                SlingshotPassageTimes t = Way.Times(1, 1);
                float rest = t.FlipAt - 0.15f;
                SlingshotPassagePose target = Way.Target(s, t, rest);
                Assert.That(target.Shows && s.K > 0.55f * c.U, Is.True, c.Name + ": big enough to read, " + (s.K / c.U));
                Assert.That(s.Y + (SlingshotPassageScene.TopY * s.K), Is.GreaterThanOrEqualTo(c.Page.Timer.Bottom - 1f), c.Name + ": under the timer");
                Assert.That(s.Y + (SlingshotPassageScene.FootY * s.K), Is.LessThan(SlingshotPhysicsLook.Floor(c.Page)), c.Name + ": over Twig's feet");
                Assert.That(target.X - (Sheet.Radius * s.K), Is.GreaterThanOrEqualTo(0f), c.Name + ": its left edge is on the page");
                Assert.That(target.X + (Sheet.Radius * s.K), Is.LessThanOrEqualTo(c.Width), c.Name + ": its right edge too");
                Assert.That(Math.Abs(Way.Hang(s, t, rest).Drop), Is.LessThan(5f * s.K), c.Name + ": at its height while it is read");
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
                foreach (SlingshotPassageTimes t in Even)
                {
                    int won = t.Won;
                    (float x1, float y1) = (c.Page.Bar.CenterX + (90f * c.U), c.Page.Bar.CenterY);
                    for (float p = 0f; p < t.Ends; p += Frame)
                    {
                        SlingshotPassageHang a = Way.Hang(s, t, p), b = Way.Hang(s, t, p + Frame);
                        Assert.That(Math.Abs(b.Drop - a.Drop) / s.K, Is.LessThan(75f), c.Name + ": the target at " + p);
                        Assert.That(Math.Abs(b.Turn - a.Turn) + Math.Abs(b.Sway - a.Sway), Is.LessThan(0.8f), c.Name + ": its swing at " + p);
                        Assert.That(Math.Abs(b.Tip - a.Tip), Is.LessThan(0.02f), c.Name + ": its tip at " + p);
                        for (int i = 0; i < won; i++)
                        {
                            Step(c, "reward " + i, p, Way.Won(s, t, p, i), Way.Won(s, t, p + Frame, i), 90f);
                            Step(c, "next reward " + i, p, Way.Fly(s, t, p, i, x1, y1, s.SpotSize), Way.Fly(s, t, p + Frame, i, x1, y1, s.SpotSize), 90f);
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
                    Assert.That(landing.ScaleX * Way.Place(0, won).Size, Is.InRange(0.95f * s.SpotSize, 1.05f * s.SpotSize), c.Name + ": at the checkpoint's size");

                    // The pieces start where the target was.
                    for (int i = 0; i < Way.BrokenPieces; i++)
                    {
                        SlingshotPassagePose piece = Way.BrokenPiece(s, t, t.BurstAt + 1e-5f, i);
                        SlingshotPassageCell cell = Way.BrokenCell(i);
                        SlingshotPassageHang back = Way.Hang(s, t, t.BurstAt);
                        (float x, float y) = Way.Boards(s, back, cell.X, cell.Y);
                        Assert.That(Math.Abs(piece.X - x) + Math.Abs(piece.Y - y), Is.LessThan(2f * s.K), c.Name + ": piece " + i + " leaves from its place");
                        Assert.That(piece.ScaleY, Is.EqualTo(s.K * (1f - back.Tip)).Within(0.002f * s.K), c.Name + ": piece " + i + " as it was tipped");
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
                            || Way.Blow(s, t, p).Glow.Shows || Way.Blow(s, t, p).Dust.Shows || Way.Veil(t, p) > 0f || Enumerable.Range(0, Way.Splinters).Any(i => Way.Splinter(s, t, p, i).Shows) || Enumerable.Range(0, Way.BurstPuffs).Any(i => Way.BurstPuff(s, t, p, i).Shows);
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
                Assert.That(t.ScrollAt + Way.ScrollFor, Is.LessThan(t.LiftAt), "the next checkpoint stands before its rewards fly to it");
                Assert.That(Way.Spot(t, t.FirstLandAt).Count, Is.EqualTo(0f), "its count is gone as the first reward comes");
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

                // The grass is up while a table goes through the ground, grown from nothing before, and lies flat after.
                foreach (bool shared in new[] { true, false })
                {
                    (float, float) grass = Way.Grass(t, 0, false, shared);
                    Assert.That(Tall(grass, t.GrassAt - 0.001f), Is.EqualTo(0f));
                    Assert.That(Tall(grass, t.GrassAt + (1f / 60f)), Is.LessThan(0.35f), "never whole at a stroke");
                    Assert.That(Tall(grass, t.SinkAt), Is.GreaterThan(0.8f), "up before the table turns");
                    Assert.That(Tall(grass, t.SunkAt), Is.GreaterThan(0.8f));
                    Assert.That(Tall(grass, t.FlipAt), Is.EqualTo(0f));
                    Assert.That(Tall(grass, t.RiseAt + 0.18f) > 0.8f, Is.EqualTo(shared), "the same grass where one table follows one");
                }

                for (int j = 0; j < 2; j++)
                {
                    (float, float) grass = Way.Grass(t, j, true, false);
                    Assert.That(Tall(grass, t.RiseAt + (Way.SecondTable * j)), Is.GreaterThan(0.8f));
                    Assert.That(Tall(grass, t.FlipAt), Is.EqualTo(0f));
                }

                // It rustles in every frame it shows: nothing at a table's foot ever halts while the tables change.
                for (float p = t.GrassAt + 0.01f; p < t.RisenAt - 0.02f; p += 1f / 60f)
                {
                    (float, float) grass = Way.Grass(t, 0, false, true);
                    float moved = Enumerable.Range(0, 11).Max(i =>
                    {
                        SlingshotPassagePose a = Way.Tuft(540f, 1700f, 480f, grass, p, 1, i, 11, 1f, out _), b = Way.Tuft(540f, 1700f, 480f, grass, p + (1f / 60f), 1, i, 11, 1f, out _);
                        return (110f * Math.Abs(b.ScaleY - a.ScaleY)) + (1.6f * Math.Abs(b.Turn - a.Turn));
                    });
                    Assert.That(moved, Is.GreaterThan(0.6f), "the grass stands still at " + p);
                }

                (float old, float tables, float things) = Way.Shades(t, 0f, 2);
                Assert.That((old, tables, things), Is.EqualTo((1f, 0f, 0f)));
                Assert.That((Way.Left(0f), Way.Left(t.GrassAt + 0.01f)), Is.EqualTo((1f, 0f)), "what the shots left lying is gone as the reward springs up");
                (old, tables, things) = Way.Shades(t, t.FlipAt, 2);
                Assert.That((old, tables, things), Is.EqualTo((0f, 1f, 0f)));
                (old, tables, things) = Way.Shades(t, t.LoadAt(2), 2);
                Assert.That(old == 0f && tables < 1e-4f && things > 0.9999f, Is.True, "the shade of the whole at the end");
                Assert.That(Way.Ground(t, t.SinkAt) == 0f && Way.Ground(t, t.GoOnAt) == 1f, Is.True);
            }

            // The grass is as wide as the table's top on the page, whatever the table, with no gap in it; and a table is cut along it.
            foreach (Case c in Cases)
            {
                foreach (PhysicsBoard b in PhysicsItems.Stages.SelectMany(stage => stage.Boards))
                {
                    float half = Way.GrassHalf(c.Page, b, c.U), x = SlingshotPhysicsLook.Project(c.Page, b.X, PhysicsView.FloorY, b.Z).X;
                    float left = SlingshotPhysicsLook.Project(c.Page, b.X - (b.Width / 2f), PhysicsView.FloorY, b.Z - (b.Depth / 2f)).X, right = SlingshotPhysicsLook.Project(c.Page, b.X + (b.Width / 2f), PhysicsView.FloorY, b.Z - (b.Depth / 2f)).X;
                    Assert.That(x - half < left && x + half > right, Is.True, c.Name + ": the ends of a table " + b.Width + " wide go behind it");
                    for (int row = 0; row < Way.GrassRows; row++)
                    {
                        int count = Way.Tufts(half, row, c.U);
                        float[] at = Enumerable.Range(0, count).Select(i => Way.Tuft(x, 0f, half, (0f, 9f), 1f, row, i, count, c.U, out _).X).ToArray();
                        Assert.That(at.Zip(at.Skip(1), (m, n) => n - m).Max(), Is.LessThan(110f * c.U), c.Name + ": one tuft beside another");
                        Assert.That(at[0] - (108f * c.U) <= x - half + (2f * c.U) && at[count - 1] + (108f * c.U) >= x + half - (2f * c.U), Is.True, c.Name + ": to both ends");
                    }

                    (float cx, float cy, float radius) = Way.Edge(x, 1700f, half, c.U);
                    Assert.That(cx, Is.EqualTo(x));
                    Assert.That(cy + radius, Is.InRange(1700f + (24f * c.U), 1700f + (48f * c.U)), c.Name);
                    Assert.That(radius, Is.GreaterThan(3f * half));
                }
            }
        }

        /// <summary>How tall the grass stands at a moment: the middle one of its tufts.</summary>
        private static float Tall((float, float) grass, float p) => Enumerable.Range(0, 11).Select(i => Way.Tuft(540f, 1700f, 480f, grass, p, 0, i, 11, 1f, out _).ScaleY).OrderBy(v => v).ElementAt(5);

        [Test]
        public void Twig_ShootsAtTheEye_AndIsBackAtRest_BeforeTheNextTap()
        {
            foreach (SlingshotPassageTimes t in All)
            {
                Assert.That(Way.TwigFrame(t, 0f, Twig), Is.EqualTo(0));
                Assert.That(Way.TwigFrame(t, t.ReleaseAt + 1e-3f, Twig), Is.EqualTo(Twig.ReleaseFrame), "the acorn leaves on his release frame");
                Assert.That(Way.TwigFrame(t, t.TapsAt, Twig), Is.EqualTo(0));
                Assert.That((Way.Strain(t, t.DrawAt), Way.Strain(t, t.ReleaseAt)), Is.EqualTo((0f, 0f)));
                for (float p = t.DrawAt + 0.11f; p < t.ReleaseAt - (1f / 60f); p += 1f / 60f)
                {
                    float at = Way.Strain(t, p), on = Way.Strain(t, p + (0.5f / 60f)), after = Way.Strain(t, p + (0.99f / 60f));
                    Assert.That(Math.Max(Math.Abs(on - at), Math.Abs(after - at)), Is.InRange(0.02f, 1f), "he pulls and trembles until he lets go, at " + p);
                }

                Assert.That(Way.TwigFrame(t, t.DrawAt - 0.005f, Twig), Is.EqualTo(0), "the eye is open before he draws");
                int last = 0;
                for (float p = 0f; p < t.TapsAt; p += 1f / 60f)
                {
                    int frame = Way.TwigFrame(t, p, Twig);
                    Assert.That(frame, Is.InRange(0, Twig.Frames - 1));
                    Assert.That(frame == 0 || last == 0 || frame - last is 1 or 2 || (last < Twig.HoldTo && frame >= Twig.HoldTo), Is.True, "he moves in every frame of his draw: " + last + ", " + frame);
                    last = frame;
                }

                foreach (Case c in Cases)
                {
                    Box box = SlingshotPhysicsLook.TwigFrameBox(c.Page, Twig);
                    SlingshotPassagePose lies = Way.InPouch(t, t.ReleaseAt - 1e-4f, Twig.ReleaseFrame - 1, box);
                    SlingshotPassagePose leaving = Way.Acorn(c.Scene, t, t.ReleaseAt + 1e-5f), hit = Way.Acorn(c.Scene, t, t.HitAt - 1e-5f);
                    (float ex, float ey) = Way.Boards(c.Scene, Way.Hang(c.Scene, t, t.HitAt), 0f, 0f);
                    Assert.That(Way.InPouch(t, t.DrawAt + 0.03f, Twig.EntryFrame, box).Shows && !Way.InPouch(t, t.DrawAt - 0.03f, 0, box).Shows && !Way.InPouch(t, t.ReleaseAt, Twig.ReleaseFrame, box).Shows, Is.True, c.Name + ": in the pouch from his draw's start until he lets go");
                    Assert.That(Math.Abs(leaving.X - lies.X) + Math.Abs(leaving.Y - lies.Y), Is.LessThan(2f * c.U), c.Name + ": it leaves from where it lay");
                    Assert.That(leaving.ScaleX, Is.EqualTo(lies.ScaleX).Within(0.01f * lies.ScaleX), c.Name + ": as big as it lay there");
                    Assert.That(Math.Abs(leaving.X - c.Scene.PouchX) + Math.Abs(leaving.Y - c.Scene.PouchY), Is.LessThan(2f * c.U), c.Name + ": from his pouch");
                    Assert.That(Math.Abs(hit.X - ex) + Math.Abs(hit.Y - ey), Is.LessThan(12f * c.U), c.Name + ": into the middle of the yellow");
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
                Assert.That(loads.Min(o => o.LandsAt) - Way.LoadFor, Is.GreaterThanOrEqualTo(t.HitAt + 0.10f), "they come once the acorn has struck and the boards fly");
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
                Assert.That((stack.FirstLandsAt(0), stack.FirstLandsAt(1), stack.FirstLandsAt(7)), Is.EqualTo((t.LoadAt(0), t.LoadAt(0) + SlingshotPassageStack.SecondLate, t.LoadAt(0))));
                Assert.That(Way.Shaded(stack, t.LoadAt(0) - 1e-3f, 0) || !Way.Shaded(stack, t.LoadAt(0), 0), Is.False, "a table takes its things' shade as they stand on it, at once");
                foreach (SlingshotPassageLoad load in loads)
                {
                    Assert.That(Way.LoadShade(load, load.LandsAt - 0.06f, 1f).Shows || Way.LoadShade(load, load.LandsAt, 1f).Shows, Is.False, "their soft shade on its top is there for the last frames alone");
                    Assert.That(Way.LoadShade(load, load.LandsAt - 0.012f, 1f).Shows, Is.EqualTo(load.Beat == 0));
                }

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
                var feet = new[] { (300f, 1700f, 240f), (800f, 1720f, 260f) };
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
