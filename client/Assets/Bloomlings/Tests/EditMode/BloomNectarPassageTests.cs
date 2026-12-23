using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using UnityEngine;
using Sheet = Bloomlings.Client.UI.Design.BloomNectarPassageSheet;
using Way = Bloomlings.Client.UI.Design.BloomNectarPassage;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Bloom's Nectar's passage between recipes (the owner's word of 2026-12-23, his choice "1", the nectar flood): its moments in order,
    /// the rewards and the check before the jar tips, its nectar thrown wide and to one side and never one column, the recipe changed only
    /// while the nectar covers the board, the sign left time to be read and riding on it, nothing jumping or halting, nothing over the
    /// board once it takes taps, nothing left at its end; on phones and a tablet, for every recipe and any number of rewards.
    /// </summary>
    public class BloomNectarPassageTests
    {
        /// <summary>One passage on one screen: its scene and the page's boxes before and after it, all in reference units.</summary>
        private sealed class Case
        {
            public Case(string name, NectarPassageScene scene, Box safe, BloomNectarRegions done, BloomNectarRegions next, float u)
            {
                (Name, Scene, Unit) = (name, scene, u);
                (Safe, Timer, Frame, Panel, Tray) = (Over(safe, u), Over(next.Timer, u), Over(next.Frame, u), Over(next.Panel, u), Over(next.Tray, u));
                (Done, Next) = (done, next);
            }

            public string Name { get; }

            public NectarPassageScene Scene { get; }

            public NectarMoments Moments => Scene.At;

            public float Unit { get; }

            public Box Safe { get; }

            public Box Timer { get; }

            public Box Frame { get; }

            public Box Panel { get; }

            public Box Tray { get; }

            public BloomNectarRegions Done { get; }

            public BloomNectarRegions Next { get; }

            public NectarSurface At(float t)
            {
                var surface = new NectarSurface(Scene.Width);
                surface.Set(Scene, t);
                return surface;
            }
        }

        private const float Frame = 1f / 60f;

        private static readonly Lazy<Case[]> s_cases = new Lazy<Case[]>(() => Build().ToArray());

        private static Case[] Cases => s_cases.Value;

        /// <summary>The passages out of the first five recipes on the smallest phone's shape, two tall phones and a tablet, their boxes as the page has them; the row solved at the first mix and at the grid's last row.</summary>
        private static IEnumerable<Case> Build()
        {
            var game = new BloomNectarGame();
            var bar = new SlingshotPhysicsCheckpoints(NectarRecipes.Rewards(NectarRecipes.All));
            foreach ((float w, float h, float top, float bottom) in new[] { (1080f, 2340f, 110f, 63f), (1080f, 1920f, 72f, 0f), (1080f, 2520f, 120f, 70f), (1536f, 2048f, 48f, 32f) })
            {
                var safe = new Box(0f, top, w, h - bottom);
                float u = DesignTokens.ScaleFor(w, h);
                for (int i = 0; i + 1 < NectarRecipes.All.Count; i++)
                {
                    NectarRecipe done = NectarRecipes.All[i], next = NectarRecipes.All[i + 1];
                    BloomNectarRegions a = BloomNectarLook.Page(safe, u, done.Slots, done.Kinds.Length, game.FitSlots), b = BloomNectarLook.Page(safe, u, next.Slots, next.Kinds.Length, game.FitSlots);
                    float spot = ProgressBarLook.Parts(a.Bar).X(bar.Track.At(i, bar.Track.First(i)));
                    foreach (int row in new[] { 0, a.Rows - 1 })
                    {
                        var pieces = BloomNectarGame.Secret(done).Select((kind, c) => (kind, BloomNectarLook.Cell(a, c, row).CenterX / u, BloomNectarLook.Cell(a, c, row).CenterY / u, a.CellHeight * 1.12f / u)).ToArray();
                        var moments = row == 0 ? new NectarMoments(1, 1) : new NectarMoments((i % RewardRow.Most) + 1, ((i * 2) % RewardRow.Most) + 1);
                        var scene = new NectarPassageScene(moments, w / u, h / u, Over(b.Jar, u), Over(a.Timer, u), a.Bar.CenterY / u, spot / u, b.TrayTiles[1].Bottom / u, pieces, done.Kinds, next.Kinds);
                        yield return new Case(w + "×" + h + ", out of recipe " + (i + 1) + ", its row " + (row + 1) + ", " + moments.Won + " won, " + moments.Next + " next", scene, safe, a, b, u);
                    }
                }
            }
        }

        private static Box Over(Box b, float u) => new Box(b.Left / u, b.Top / u, b.Right / u, b.Bottom / u);

        [Test]
        public void TheMoments_ComeInOrder_AndTheWhole_IsShort()
        {
            for (int won = 1; won <= RewardRow.Most; won++)
            {
                for (int next = 1; next <= RewardRow.Most; next++)
                {
                    var m = new NectarMoments(won, next);
                    string name = won + " won, " + next + " next";
                    float[] moments =
                    {
                        NectarMoments.HoldEnds, NectarMoments.WonAt, m.Landed, m.Landed + NectarMoments.CheckAfter, m.Spill, m.Stop, m.Rise, m.SignFrom, m.Covered, m.Full, m.SignUp, m.StageTurn, m.StageTurn + NectarMoments.StageTurnFor,
                        m.Drain, m.Empty, m.Ends,
                    };
                    Assert.That(moments, Is.Ordered.Ascending, name);
                    Assert.That(moments.Distinct().Count(), Is.EqualTo(moments.Length), name);
                    Assert.That(m.Spill - m.Landed, Is.EqualTo(0.19f).Within(1e-4f), name + ": the reward lands and its check pops in before the jar gives its nectar");
                    Assert.That((m.LandedBy(0f), m.LandedBy(NectarMoments.LandsAt(0)), m.LandedBy(m.Landed - 0.001f), m.LandedBy(m.Landed)), Is.EqualTo((0, 1, won - 1, won)), name + ": how many have landed");
                    Assert.That(m.Taps, Is.EqualTo(m.Empty));
                    Assert.That(m.Taps, Is.EqualTo(2.84f + (0.08f * (won - 1)) + (0.1f * Math.Max(0, next - 2))).Within(0.05f), name + ": from the last place green to the next recipe's first tap");
                    Assert.That(m.Drain - m.SignUp, Is.EqualTo(0.8f + (0.1f * Math.Max(0, next - 2))).Within(1e-3f), name + ": time to read the sign, more for each reward beyond the second");
                }
            }

            Assert.That(new NectarMoments(0, 0).Taps, Is.EqualTo(new NectarMoments(1, 1).Taps));
        }

        [Test]
        public void SeveralWonRewards_LandOneAfterAnother_ExactlyOnTheCheckpoint()
        {
            foreach (Case c in Cases)
            {
                int count = c.Moments.Won;
                Assert.That(c.Moments.Landed + NectarMoments.CheckAfter + NectarMoments.CheckFor, Is.LessThan(c.Moments.Stop), "the check stands before the jar is empty");
                for (int i = 0; i < count; i++)
                {
                    float from = NectarMoments.LeavesAt(i), to = NectarMoments.LandsAt(i);
                    Assert.That(Way.Won(c.Scene, from - 0.001f, i).Shows, Is.False, c.Name);
                    Assert.That(Way.Won(c.Scene, to + 0.001f, i).Shows, Is.False, c.Name);
                    NectarPose out_ = Way.Won(c.Scene, from + 0.001f, i), in_ = Way.Won(c.Scene, to - 0.0001f, i);
                    Assert.That(out_.Shows && in_.Shows, c.Name);
                    Assert.That(out_.X, Is.EqualTo(c.Scene.MouthX).Within(8f), c.Name + ": out of the jar's neck");
                    Assert.That(out_.Y, Is.LessThan(c.Scene.JarFoot).And.GreaterThan(c.Scene.MouthY - (0.2f * c.Scene.JarHeight)), c.Name);
                    Assert.That((in_.X, in_.Y, in_.ScaleX, in_.ScaleY, in_.Turn), Is.EqualTo((c.Scene.SpotX, c.Scene.BarY, 1f, 1f, 0f)).Using<(float, float, float, float, float)>(
                        (a, b) => Math.Abs(a.Item1 - b.Item1) < 0.6f && Math.Abs(a.Item2 - b.Item2) < 0.6f && Math.Abs(a.Item3 - b.Item3) < 0.004f && Math.Abs(a.Item4 - b.Item4) < 0.004f && Math.Abs(a.Item5 - b.Item5) < 0.2f), c.Name + ": exactly onto the checkpoint, its size");
                    NectarPose meets = Way.Won(c.Scene, from + (0.24f * NectarMoments.FlyFor), i);
                    Assert.That(Way.WonCountScale(from + (0.24f * NectarMoments.FlyFor), i), Is.EqualTo(0f).Within(0.02f), c.Name + ": its count gone");
                    Assert.That(count > 1 || Reach(meets.X - c.Scene.SpotX, meets.Y - c.Scene.BarY) > 80f, c.Name + ": before it meets the checkpoint, but for their rims: " + Reach(meets.X - c.Scene.SpotX, meets.Y - c.Scene.BarY));
                    for (float t = from; t < to; t += Frame)
                    {
                        NectarPose at = Way.Won(c.Scene, t, i);
                        float half = 61f * Math.Max(at.ScaleX, at.ScaleY);
                        Assert.That(at.ScaleX, Is.LessThan(1.2f), c.Name + ": never big over the title");
                        Assert.That(at.X - half > 0f && at.X + half < c.Scene.Width, c.Name + ": reward " + (i + 1) + " of " + count + " on the page at " + t);
                        Assert.That(at.Y, Is.GreaterThan(c.Scene.BarY - 62f), c.Name + ": under the plaque and the title at " + t);
                    }

                    Assert.That(Way.SpotSquash(c.Scene, to + 0.04f), Is.GreaterThan(0.03f), c.Name + ": the checkpoint gives as it lands");
                }

                Assert.That(Way.SpotSquash(c.Scene, NectarMoments.LandsAt(0)), Is.EqualTo(0f), c.Name);
                Assert.That(Way.SpotSquash(c.Scene, c.Moments.Landed + 0.6f), Is.EqualTo(0f).Within(1e-3f), c.Name);
            }

            Assert.That((Way.SpotCount(-1f), Way.SpotCount(0f), Way.SpotCount(0.1f)), Is.EqualTo((1f, 1f, 0f)), "its count shrinks away in a tenth of a second");
            Assert.That(Way.Check(0f), Is.EqualTo(0f));
            Assert.That(Way.Check(NectarMoments.CheckAfter + NectarMoments.CheckFor + 0.001f), Is.EqualTo(1f).Within(1e-3f));
            Assert.That((Way.StageTurn(-1f), Way.StageTurn(0f), Way.StageTurn(1f)), Is.EqualTo(((1f, false), (1f, false), (1f, true))));
            float turns = Enumerable.Range(0, 100).Select(i => i * 0.005f).First(t => Way.StageTurn(t).Next);
            Assert.That(Way.StageTurn(turns).Scale, Is.LessThan(0.2f), "the words change while they are on edge");
        }

        [Test]
        public void TheJar_KeepsClearOfTheTimeLeft_AndIsUnderTheNectar_WhileTheSignStands()
        {
            foreach (Case c in Cases)
            {
                NectarMoments m = c.Moments;
                float h = c.Scene.JarHeight;
                for (float t = 0f; t < m.Ends; t += Frame)
                {
                    NectarJar jar = Way.Jar(c.Scene, t);
                    float a = jar.Turn * (float)Math.PI / 180f, s = (float)Math.Sin(a), k = (float)Math.Cos(a);
                    // The two ends of the neck's rim (the picture's own, 0.2 of its height to each side), and the belly's round.
                    foreach (float side in new[] { -0.20f, 0.20f })
                    {
                        float dx = side * h * jar.ScaleX, dy = -0.60f * h * jar.ScaleY, x = jar.X + (dx * k) - (dy * s), y = jar.Y + (dx * s) + (dy * k);
                        Assert.That(y > c.Timer.Bottom - 1f || x < c.Timer.Left || x > c.Timer.Right, c.Name + ": under the pill at " + t);
                    }

                    Assert.That(jar.Y - (0.40f * h), Is.GreaterThan(c.Timer.Bottom), c.Name);
                    if (jar.Whole < 1f)
                    {
                        // The nectar in it lies level, its top inside the glass and as wide as it is there, and only sways a little.
                        NectarPose top = Way.JarTop(c.Scene, jar);
                        Assert.That(Math.Abs(top.Turn), Is.LessThan(6f), c.Name + ": level at " + t);
                        Assert.That(Reach(top.X - jar.X, top.Y - jar.Y), Is.LessThan(0.40f * h), c.Name + ": in the jar at " + t);
                        Assert.That(top.ScaleX * 98f * Sheet.JarTop.Scale, Is.InRange(0.2f * h, 0.52f * h), c.Name);
                    }
                }

                for (float t = m.SignUp - 0.06f; t < m.Drain - 0.02f; t += Frame)
                {
                    NectarJar jar = Way.Jar(c.Scene, t);
                    Assert.That(jar.Y - (0.62f * h), Is.GreaterThan(c.At(t).At(jar.X)), c.Name + ": all of it under the surface at " + t);
                }

                // Its nectar's level stays where it is while the jar tips, and falls all the while it runs out.
                Assert.That(Way.Jar(c.Scene, m.Spill).Surface, Is.EqualTo(Way.Jar(c.Scene, m.Landed).Surface), c.Name);
                float[] levels = Enumerable.Range(0, 20).Select(i => Way.Jar(c.Scene, m.Spill + ((i + 0.5f) * NectarMoments.SpillFor / 20f)).Surface).ToArray();
                Assert.That(levels, Is.Ordered.Ascending, c.Name);
                float[] turns = Enumerable.Range(0, 16).Select(i => Way.Jar(c.Scene, m.Landed + 0.03f + (i * Frame)).Turn).TakeWhile(v => v < 100f).ToArray();
                Assert.That(turns.Length, Is.GreaterThanOrEqualTo(10), c.Name + ": it takes its time to tip over");
                Assert.That(Way.Jar(c.Scene, m.Stop + 0.3f).Surface, Is.GreaterThan(0.15f), c.Name + ": nearly empty when it stands again");
                Assert.That(Way.Jar(c.Scene, m.Drain).Whole, Is.EqualTo(1f), c.Name + ": full once more under the nectar");
                float over = Enumerable.Range(0, 40).Select(i => Way.Jar(c.Scene, m.Spill + (i * NectarMoments.SpillFor / 40f)).Turn).Min();
                Assert.That(over, Is.GreaterThan(45f), c.Name + ": tipped well over from the first drop to the last");
                Assert.That(Way.Jar(c.Scene, m.Spill + 0.12f).Turn, Is.InRange(100f, 132f), c.Name);
                // As it comes up again its foot is hidden until it stands where it should.
                for (float t = m.Drain - 0.02f; t < m.Drain + 0.12f; t += Frame)
                {
                    NectarJar jar = Way.Jar(c.Scene, t);
                    float foot = jar.Y + (Way.JarMiddle * h * jar.ScaleY);
                    Assert.That(foot < c.Scene.JarFoot + 6f || c.At(Math.Max(t, m.Drain)).Highest < c.Scene.JarFoot + 6f, c.Name + ": never seen before the frame at " + t);
                }
            }
        }

        [Test]
        public void TheRecipe_ChangesOnlyWhileTheNectar_CoversTheBoard()
        {
            foreach (Case c in Cases)
            {
                // What looks out over the nectar is the same in both recipes: the header, the bar, the time left, the jar, the frame's leaves.
                Assert.That((c.Next.Frame.Top, c.Next.Frame.Left, c.Next.Jar.Top, c.Next.Jar.Left, c.Next.Title.Top), Is.EqualTo((c.Done.Frame.Top, c.Done.Frame.Left, c.Done.Jar.Top, c.Done.Jar.Left, c.Done.Title.Top)), c.Name);
                Assert.That(c.Scene.Level, Is.GreaterThan(c.Timer.Bottom), c.Name + ": the time left stays over it");
                for (float t = c.Moments.Covered; t <= c.Moments.Drain; t += Frame)
                {
                    NectarSurface surface = c.At(t);
                    Assert.That((surface.PageShowsTo + 4f) * c.Unit, Is.LessThanOrEqualTo(c.Next.Title.Top), c.Name + ": the board under it at " + t);
                }

                // The foam's own top is 66 units over the front edge (the sheet's cell, breathing by a twentieth).
                for (float t = c.Moments.Rise; t <= c.Moments.Empty; t += Frame)
                {
                    NectarSurface surface = c.At(t);
                    for (float x = c.Timer.Left - 20f; x <= c.Timer.Right + 20f; x += 10f)
                    {
                        Assert.That(surface.At(x) - 70f, Is.GreaterThan(c.Timer.Bottom + 2f), c.Name + ": and its foam short of the time left at " + t);
                    }
                }

                foreach (NectarRowPiece piece in c.Scene.Row)
                {
                    Assert.That(piece.LiftAt, Is.GreaterThan(c.Moments.Rise).And.LessThan(c.Moments.Covered), c.Name + ": the solved row lifted off before");
                }
            }
        }

        [Test]
        public void TheFlood_ComesUpAndRunsOut_ItsEdgesInOrder()
        {
            foreach (Case c in Cases)
            {
                Assert.That(Way.Level(c.Scene, c.Moments.Rise - 0.001f), Is.GreaterThan(c.Scene.Height), c.Name);
                Assert.That(c.At(c.Moments.Rise).Back.Min(), Is.GreaterThan(c.Scene.Height), c.Name + ": it comes from under the page");
                Assert.That(c.At(c.Moments.Empty - 0.001f).Back.Min(), Is.GreaterThan(c.Scene.Height), c.Name + ": and is gone under it");
                float before = float.MaxValue;
                for (float t = c.Moments.Rise; t < c.Moments.Full - 0.05f; t += Frame)
                {
                    float level = Way.Level(c.Scene, t);
                    Assert.That(level, Is.LessThanOrEqualTo(before), c.Name + ": rising at " + t);
                    before = level;
                }

                before = float.MinValue;
                for (float t = c.Moments.Drain; t < c.Moments.Empty; t += Frame)
                {
                    float level = Way.Level(c.Scene, t);
                    Assert.That(level, Is.GreaterThanOrEqualTo(before), c.Name + ": sinking at " + t);
                    before = level;
                }

                for (float t = c.Moments.Rise; t < c.Moments.Empty; t += Frame)
                {
                    NectarSurface surface = c.At(t);
                    for (int i = 0; i < NectarSurface.Points; i++)
                    {
                        Assert.That(surface.Back[i], Is.LessThan(surface.Front[i] + 20f), c.Name + ": its back edge behind its front one at " + t);
                    }

                    Assert.That(surface.X[0], Is.EqualTo(0f));
                    Assert.That(surface.X[NectarSurface.Points - 1], Is.EqualTo(c.Scene.Width).Within(0.01f));
                }
            }
        }

        [Test]
        public void TheFlood_NeverHalts_OnItsWayUpNorDown()
        {
            foreach (Case c in Cases)
            {
                // Up: one swell of speed, faster and then slower, a little over its line and back, no stop in between.
                float[] up = Speeds(c, c.Moments.Rise, c.Moments.Drain);
                int fastest = Array.IndexOf(up, up.Min()), over = Array.FindIndex(up, v => v >= 0f), settles = Array.IndexOf(up, up.Max());
                for (int i = 1; i <= settles; i++)
                {
                    Assert.That(i <= fastest ? up[i] <= up[i - 1] + 0.5f : up[i] >= up[i - 1] - 0.01f, c.Name + ": no halt on its way up and back to its line, frame " + i);
                }

                float turnsAt = c.Moments.Rise + (over * Frame);
                Assert.That(turnsAt, Is.EqualTo(c.Moments.Full + 0.10f).Within(0.09f), c.Name + ": it turns just past its line");
                Assert.That(c.Scene.Level - Way.Level(c.Scene, turnsAt), Is.InRange(8f, 28f), c.Name + ": one slosh over it");
                Assert.That(Way.Level(c.Scene, c.Moments.SignUp + 0.3f), Is.EqualTo(c.Scene.Level).Within(6f), c.Name + ": and then it stands");

                // Down: faster and faster, gone under the page at its fastest.
                float[] down = Speeds(c, c.Moments.Drain, c.Moments.Empty - Frame);
                for (int i = 1; i < down.Length; i++)
                {
                    Assert.That(down[i], Is.GreaterThan(down[i - 1]), c.Name + ": no halt on its way down, frame " + i);
                }

                // The light turning on it only widens.
                for (float t = c.Moments.Drain + 0.05f; t < c.Moments.Empty - Frame; t += Frame)
                {
                    NectarPose a = Way.Whirl(c.Scene, c.At(t), t), b = Way.Whirl(c.Scene, c.At(t + Frame), t + Frame);
                    Assert.That(b.ScaleX >= a.ScaleX && b.ScaleY > a.ScaleY && b.Turn < a.Turn - 5f, c.Name + ": turning and opening at " + t);
                }
            }
        }

        private static float[] Speeds(Case c, float from, float to) =>
            Enumerable.Range(0, (int)((to - from) / Frame)).Select(i => Way.Level(c.Scene, from + ((i + 1) * Frame)) - Way.Level(c.Scene, from + (i * Frame))).ToArray();

        [Test]
        public void TheSign_ComesUpInOneMotion_RidesOnTheNectar_AndIsReadable()
        {
            foreach (Case c in Cases)
            {
                NectarMoments m = c.Moments;
                NectarSign At(float t) => Way.Sign(c.Scene, c.At(t), t);
                Assert.That(Way.Level(c.Scene, m.SignFrom + 0.1f), Is.LessThan(c.Scene.Level + (0.09f * c.Scene.Height)), c.Name + ": the surface near its line as it comes into view");
                float before = float.MinValue;
                for (float t = m.SignFrom + 0.06f; t < m.SignUp; t += Frame)
                {
                    float speed = At(t + Frame).Y - At(t).Y;
                    Assert.That(speed < -2f && speed > before - 12f, c.Name + ": up without a halt at " + t);
                    before = Math.Max(before, speed);
                }

                // It rides on the nectar: up and down by a few units and leaning a little, never still for long, slow enough to be read.
                float high = float.MaxValue, low = float.MinValue, left = 0f, right = 0f, still = 0f;
                for (float t = m.SignUp + 0.25f; t < m.Drain - Frame; t += Frame)
                {
                    NectarSign a = At(t), b = At(t + Frame);
                    (high, low, left, right) = (Math.Min(high, a.Y), Math.Max(low, a.Y), Math.Min(left, a.Turn), Math.Max(right, a.Turn));
                    Assert.That(Math.Abs(a.X - b.X) < 0.8f && Math.Abs(a.Y - b.Y) < 2f && Math.Abs(a.Turn - b.Turn) < 0.25f, c.Name + ": its words rest at " + t + ": " + (b.X - a.X) + ", " + (b.Y - a.Y) + ", " + (b.Turn - a.Turn));
                    still = Math.Abs(a.Y - b.Y) < 0.05f && Math.Abs(a.Turn - b.Turn) < 0.012f ? still + Frame : 0f;
                    Assert.That(still, Is.LessThan(0.08f), c.Name + ": afloat all the time");
                }

                Assert.That(low - high, Is.InRange(6f, 26f), c.Name + ": it bobs");
                Assert.That(right - left, Is.InRange(1.5f, 6f), c.Name + ": and leans");
                for (float t = m.SignUp; t < m.Drain; t += 0.05f)
                {
                    NectarSign sign = At(t);
                    Assert.That(sign.X - Sheet.SignRadius, Is.GreaterThan(c.Safe.Left), c.Name);
                    Assert.That(sign.X + Sheet.SignRadius, Is.LessThan(c.Safe.Right), c.Name);
                    Assert.That(sign.Y - Sheet.SignRadius, Is.GreaterThan(c.Timer.Bottom), c.Name + ": under the time left");
                    Assert.That(sign.Y + Sheet.SignRadius, Is.LessThan(c.Safe.Bottom), c.Name);
                    NectarPose tail = Way.Tail(c.Scene, sign, t, right: false), other = Way.Tail(c.Scene, sign, t, right: true);
                    const float clear = 35f;            // the clear pixels at the outer side of the tails' cells
                    Assert.That(tail.X - ((Sheet.TailLeft.AnchorX - clear) * Sheet.TailLeft.Scale), Is.GreaterThan(-4f), c.Name + ": the ribbon's ends on the page");
                    Assert.That(other.X + ((Sheet.TailRight.Source.Width - Sheet.TailRight.AnchorX - clear) * Sheet.TailRight.Scale), Is.LessThan(c.Scene.Width + 4f), c.Name);
                }
            }
        }

        [Test]
        public void TheRewards_OneToFive_StandInTheSignsRound_ApartFromEachOther()
        {
            // The cream round inside the ring of honey (the cell's own pixels, tools/bloom-nectar/passage_sheets.py: FACE).
            float round = 258f * Sheet.Medal.Scale;
            for (int count = 1; count <= RewardRow.Most; count++)
            {
                NectarRewardPlace[] places = Way.RewardPlaces(count);
                Assert.That(places.Length, Is.EqualTo(count));
                foreach (NectarRewardPlace place in places)
                {
                    float half = place.Side / 2f, foot = place.Y + (place.Side * 0.47f) - 6f + (Way.RewardLetters(count) * 0.4f), wide = Way.RewardWidest(count, place.Side) / 2f;
                    Assert.That(Reach(Math.Abs(place.X) + (half * 0.8f), place.Y - (half * 0.8f)), Is.LessThan(round), count + " rewards: the icon in the round");
                    Assert.That(Reach(Math.Abs(place.X) + (wide * 0.8f), foot), Is.LessThan(round), count + " rewards: its count too");
                    Assert.That(place.Y - (half * 0.96f), Is.GreaterThan(Way.WordsY + 12f), count + " rewards: under \"Next reward\"");
                }

                foreach ((NectarRewardPlace a, NectarRewardPlace b) in places.SelectMany((a, i) => places.Skip(i + 1).Select(b => (a, b))))
                {
                    Assert.That(Math.Abs(a.X - b.X) >= a.Side - 0.5f || Math.Abs(a.Y - b.Y) >= a.Side - 0.5f, count + " rewards: none on another");
                }
            }

            Assert.That(Way.RewardPlaces(0).Length, Is.EqualTo(1), "a stage without a list shows one place");
            Assert.That(Way.RewardPlaces(9).Length, Is.EqualTo(RewardRow.Most));
        }

        private static float Reach(float x, float y) => (float)Math.Sqrt((x * x) + (y * y));

        [Test]
        public void NothingJumps_FromFrameToFrame()
        {
            const float step = 1f / 240f;
            foreach (Case c in Cases)
            {
                float tall = Math.Max(1f, c.Scene.Height / c.Scene.Width);
                NectarPose[]? before = null;
                for (float t = 0f; t < c.Moments.Ends + 0.1f; t += step)
                {
                    NectarPose[] now = Travellers(c, t);
                    for (int i = 0; before != null && i < now.Length; i++)
                    {
                        // One that has just come or is just gone does so out of sight, at no size, or where another takes it over.
                        if (now[i].Shows && before[i].Shows)
                        {
                            float far = Reach(now[i].X - before[i].X, now[i].Y - before[i].Y);
                            Assert.That(far, Is.LessThan(42f * tall), c.Name + ": piece " + i + " at " + t);
                            Assert.That(Math.Abs(now[i].Turn - before[i].Turn), Is.LessThan(i < 1 ? 11f : 9f), c.Name + ": piece " + i + " turning at " + t);
                        }
                    }

                    before = now;
                }

                for (int i = 0; i < c.Scene.Row.Length; i++)
                {
                    NectarRowPiece piece = c.Scene.Row[i];
                    float t = piece.LiftAt + 0.001f;
                    NectarPose lifted = Way.RowFruit(c.Scene, c.At(t), t, i);
                    Assert.That(lifted.Shows && Math.Abs(lifted.X - piece.X) < 16f && Math.Abs(lifted.ScaleX - piece.Size) < 4f, c.Name + ": the row's piece lifts off where it stood");
                    Assert.That(lifted.Y - piece.Y, Is.GreaterThan(-20f).And.LessThan(110f), c.Name);
                }
            }
        }

        /// <summary>The pieces that travel: the jar (while it is not under the nectar), the sign, the floating fruit.</summary>
        private static NectarPose[] Travellers(Case c, float t)
        {
            NectarPassageScene s = c.Scene;
            NectarJar jar = Way.Jar(s, t);
            NectarSurface? surface = Way.Floods(s, t) ? c.At(t) : null;
            NectarSign sign = surface == null ? default : Way.Sign(s, surface, t);
            var poses = new List<NectarPose> { t > c.Moments.Full + 0.05f && t < c.Moments.Drain ? default : new NectarPose(jar.X, jar.Y, jar.ScaleX, jar.ScaleY, jar.Turn), sign.Shows ? sign.Part(0f, 0f) : default };
            for (int i = 0; i < s.Row.Length; i++)
            {
                poses.Add(surface == null ? default : Way.RowFruit(s, surface, t, i));
            }

            for (int i = 0; i < Way.FarFruit; i++)
            {
                poses.Add(surface == null ? default : Way.DeepFruit(s, surface, t, i));
            }

            return poses.ToArray();
        }

        [Test]
        public void TheFruitInTheNectar_IsWholeOnThePage_WhileTheSignStands()
        {
            foreach (Case c in Cases)
            {
                for (float t = c.Moments.SignUp + 0.2f; t < c.Moments.Drain; t += 0.05f)
                {
                    NectarSurface surface = c.At(t);
                    for (int i = 0; i < Way.FarFruit + c.Scene.Row.Length; i++)
                    {
                        bool deep = i < Way.FarFruit;
                        NectarPose at = deep ? Way.DeepFruit(c.Scene, surface, t, i) : Way.RowFruit(c.Scene, surface, t, i - Way.FarFruit);
                        // An ingredient fills some 0.86 of its picture; the sheet's far ones keep a margin more (100 of their 120 pixels).
                        float half = deep ? 50f * Sheet.Far[0].Scale * at.ScaleX * 0.86f : 0.43f * at.ScaleX;
                        Assert.That(at.X - half > -1f && at.X + half < c.Scene.Width + 1f && at.Y + half < c.Scene.Height + 1f, c.Name + ": fruit " + i + " whole at " + t + ": " + at.X + ", " + at.Y + " by " + (2f * half));
                    }
                }

                Assert.That(c.Scene.Deep, Has.None.EqualTo(NectarIngredient.Ginger).And.None.EqualTo(NectarIngredient.Coconut).And.None.EqualTo(NectarIngredient.Vanilla), c.Name + ": nothing pale and soft deep in the pink");
            }
        }

        [Test]
        public void FromTheTapsOn_NothingLiesOverTheBoard()
        {
            foreach (Case c in Cases)
            {
                for (float t = c.Moments.Taps; t < c.Moments.Ends + 0.2f; t += Frame)
                {
                    Assert.That(Way.Floods(c.Scene, t), Is.False);
                    Assert.That(Way.Sign(c.Scene, c.At(c.Moments.Empty - 0.001f), t + 0.001f).Shows, Is.False, c.Name);
                    for (int i = 0; i < c.Scene.Flung.Length; i++)
                    {
                        Assert.That(Way.Flung(c.Scene, null, i, t).Shows, Is.False, c.Name);
                    }

                    for (int i = 0; i < c.Scene.Drops.Length; i++)
                    {
                        Assert.That(Way.Drop(c.Scene, null, i, t).Shows, Is.False, c.Name);
                    }

                    // Every place and ingredient that takes a tap is there, if still springing.
                    Assert.That(Way.Place(c.Scene, t + 0.1f, c.Next.Columns - 1, c.Panel.Bottom), Is.GreaterThan(0.5f), c.Name);
                    Assert.That(Way.Tile(c.Scene, t + 0.1f, c.Next.TrayTiles.Count - 2), Is.GreaterThan(0.6f), c.Name);
                }
            }
        }

        [Test]
        public void ThePlaces_HopInOnlyBehindTheSurface()
        {
            foreach (Case c in Cases)
            {
                for (float t = c.Moments.Covered; t < c.Moments.Empty; t += Frame)
                {
                    NectarSurface surface = c.At(t);
                    for (int row = 0; row < c.Next.Rows; row++)
                    {
                        Box cell = Over(BloomNectarLook.Cell(c.Next, 0, row), c.Unit);
                        if (Way.Place(c.Scene, t, 0, cell.Bottom) > 0f)
                        {
                            Assert.That(surface.Highest, Is.GreaterThan(cell.Bottom - 1f), c.Name + ": row " + (row + 1) + " at " + t);
                        }
                    }

                    if (t < c.Moments.Drain)
                    {
                        Assert.That(Way.Tile(c.Scene, t, 0), Is.EqualTo(0f), c.Name);
                    }

                    float hop = Way.Tile(c.Scene, t, 1);
                    Assert.That(hop == 0f || hop >= Way.TileFrom, c.Name + ": an ingredient comes in at more than half its size");
                }
            }
        }

        [Test]
        public void AtItsEnd_EverythingRests()
        {
            foreach (Case c in Cases)
            {
                float t = c.Moments.Ends;
                NectarJar jar = Way.Jar(c.Scene, t);
                Assert.That(jar.X, Is.EqualTo(c.Scene.JarX).Within(0.01f));
                Assert.That(jar.Y, Is.EqualTo(c.Scene.JarFoot - (Way.JarMiddle * c.Scene.JarHeight)).Within(1f));
                Assert.That(jar.Turn, Is.EqualTo(0f).Within(0.01f));
                Assert.That(jar.ScaleX, Is.EqualTo(1f).Within(6e-3f));
                Assert.That(jar.ScaleY, Is.EqualTo(1f).Within(6e-3f));
                Assert.That(jar.Whole, Is.EqualTo(1f));
                Assert.That(Way.JarGlow(c.Scene, t), Is.EqualTo(1f));
                Assert.That(Way.JarShade(c.Scene, t).Shows, Is.False);
                Assert.That(Way.MixScale(c.Scene, t), Is.EqualTo(1f).Within(1e-3f));
                for (int i = 0; i < c.Next.Columns; i++)
                {
                    Assert.That(Way.Place(c.Scene, t, i, c.Panel.Bottom), Is.EqualTo(1f).Within(1e-3f), c.Name);
                }

                for (int i = 0; i + 1 < c.Next.TrayTiles.Count; i++)
                {
                    Assert.That(Way.Tile(c.Scene, t, i), Is.EqualTo(1f).Within(1e-3f), c.Name);
                }

                for (int i = 0; i < Way.BoardStars; i++)
                {
                    Assert.That(Way.BoardStar(c.Scene, c.Panel, t, i).Shows, Is.False);
                }

                Assert.That(Way.AnswerLight(c.Scene, t, 0f, 0f).Shows, Is.False);
                Assert.That(Way.AnswerScale(c.Scene, t, final: true), Is.EqualTo(1f).Within(1e-3f));
                Assert.That(Way.AnswerScale(c.Scene, t, final: false), Is.EqualTo(1f).Within(1e-3f));
            }
        }

        [Test]
        public void TheThrownNectar_IsAWideSheetToOneSide_NeverAColumn_NeverBeforeTheJar()
        {
            foreach (Case c in Cases)
            {
                NectarMoments m = c.Moments;
                var sheet = new NectarThrow();
                var mesh = new NectarMesh();
                sheet.Set(c.Scene, m.Spill, null);
                Assert.That(sheet.Shows, Is.False, c.Name + ": none before the jar gives it");
                int moment = 0;
                for (float t = m.Spill + 0.01f; t < m.Full; t += Frame)
                {
                    NectarSurface? surface = Way.Floods(c.Scene, t) ? c.At(t) : null;
                    sheet.Set(c.Scene, t, surface);
                    if (!sheet.Shows)
                    {
                        Assert.That(t, Is.GreaterThan(m.Rise + 0.1f), c.Name + ": it falls until the flood has it");
                        continue;
                    }

                    float since = t - m.Spill, k = c.Scene.JarHeight / 200f;
                    const int lanes = NectarThrow.Lanes, front = 0;
                    float left = sheet.X.Take(lanes).Min(), right = sheet.X.Take(lanes).Max(), across = right - left, middle = (left + right) / 2f;
                    if (since > 0.12f)
                    {
                        // Its front: far wider than the neck it left and than the jar, off to the jar's right, its two sides at different heights.
                        Assert.That(across, Is.GreaterThan(1.1f * 66f * k), c.Name + ": spread at " + t);
                        Assert.That(middle, Is.GreaterThan(Way.Jar(c.Scene, t).X + (0.55f * c.Scene.JarHeight)), c.Name + ": to one side of the jar at " + t);
                        Assert.That(Math.Abs(sheet.Y[front] - sheet.Y[lanes - 1]), Is.GreaterThan(20f), c.Name + ": uneven at " + t);
                    }

                    if (since > 0.25f)
                    {
                        Assert.That(across, Is.GreaterThan(220f * c.Scene.Width / 1080f), c.Name + ": a sheet, no column, at " + t);
                    }

                    // While it runs out of the jar it is nowhere before the jar's belly.
                    for (int i = 0; t < m.Stop && i < sheet.Count * lanes; i++)
                    {
                        NectarJar jar = Way.Jar(c.Scene, t);
                        Assert.That(Reach(sheet.X[i] - jar.X, sheet.Y[i] - jar.Y), Is.GreaterThan(0.42f * c.Scene.JarHeight), c.Name + ": not over the jar at " + t);
                    }

                    // Each lane's nectar keeps its place in the row, and nothing of the sheet folds over.
                    for (int row = 0; row < sheet.Count; row++)
                    {
                        for (int lane = 0; lane + 1 < lanes; lane++)
                        {
                            Assert.That(sheet.X[(row * lanes) + lane + 1], Is.LessThan(sheet.X[(row * lanes) + lane] + (34f * k)), c.Name);
                        }
                    }

                    if (surface != null)
                    {
                        for (int i = 0; i < sheet.Count * lanes; i++)
                        {
                            float x = Math.Max(0f, Math.Min(c.Scene.Width, sheet.X[i]));
                            Assert.That(sheet.Alpha[i], Is.InRange(0f, 1f));
                            Assert.That(sheet.Y[i] < surface.MiddleAt(x) + 17f || sheet.Alpha[i] < 0.01f, c.Name + ": melted into the flood at " + t);
                        }
                    }

                    // Its front's picture goes on from moment to moment; its two pictures meet without a gap.
                    Assert.That(sheet.Moment, Is.GreaterThanOrEqualTo(moment), c.Name);
                    moment = sheet.Moment;
                    mesh.Sheet(Sheet.Width, Sheet.Height, sheet, c.Unit);
                    bool whole = sheet.Count == NectarThrow.Rows;
                    Assert.That(mesh.Quads, Is.EqualTo((NectarThrow.FrontRows - 1 + (whole ? NectarThrow.TopRows - 1 : 0)) * (lanes - 1)), c.Name);
                    if (whole)
                    {
                        Assert.That(sheet.Y[(NectarThrow.FrontRows - 1) * lanes], Is.EqualTo(sheet.Y[NectarThrow.FrontRows * lanes]).Within(0.01f), c.Name);
                        Assert.That(sheet.Along[NectarThrow.FrontRows - 1] * Sheet.ThrowLength, Is.EqualTo((float)Sheet.ThrowCut).Within(0.01f), c.Name);
                    }
                }

                sheet.Set(c.Scene, m.Full + 0.01f, c.At(m.Full + 0.01f));
                Assert.That(sheet.Shows, Is.False, c.Name + ": none once the flood stands");
                Assert.That((moment, sheet.Top), Is.EqualTo((Sheet.ThrowFront.Length - 1, Sheet.ThrowTop.Length - 1)), c.Name + ": every picture of it shown");
                Assert.That(Way.RowTile(c.Scene, c.Scene.Row[0].LiftAt, 0), Is.EqualTo(1f), "the solved row's tile whole as it lifts off");
                Assert.That(Way.RowTile(c.Scene, c.Scene.Row[0].LiftAt + 0.101f, 0), Is.EqualTo(0f));
            }
        }

        [Test]
        public void TheSurfacesStrips_CoverThePagesWidth_WithoutAGap()
        {
            var mesh = new NectarMesh();
            foreach (Case c in Cases.Where(c => c.Name.Contains("recipe 1,")))
            {
                NectarSurface surface = c.At(c.Moments.Full + 0.2f);
                foreach (NectarCell cell in new[] { Sheet.Band, Sheet.Edge, Sheet.Foam, Sheet.Caustic })
                {
                    foreach (float slide in new[] { 0f, 37f, 511.3f, 2222f })
                    {
                        mesh.Across(cell, Sheet.Width, Sheet.Height, surface.X, surface.Front, -10f, surface.Front, 40f, slide, 1f, true, c.Unit);
                        float x = 0f;
                        for (int q = 0; q < mesh.Quads; q++)
                        {
                            Assert.That(mesh.Positions[q * 8], Is.EqualTo(x).Within(0.02f), c.Name + ": quad " + q + " begins where the one before ends");
                            x = mesh.Positions[(q * 8) + 2];
                            Assert.That(mesh.Uvs[(q * 8) + 2], Is.GreaterThan(mesh.Uvs[q * 8]), c.Name);
                        }

                        Assert.That(x, Is.EqualTo(c.Scene.Width * c.Unit).Within(0.05f), c.Name);
                        InCell(mesh, cell, Sheet.Width, Sheet.Height, c.Name);
                    }
                }

                for (float t = c.Moments.Rise; t < c.Moments.Empty; t += 0.05f)
                {
                    (float wide, float tall, float sway) = Way.Body(c.Scene, t);
                    surface = c.At(t);
                    var body = new NectarCell(new Box(0f, 0f, Sheet.BodyWidth, Sheet.BodyHeight), 0f, 0f, Sheet.BodyScale);
                    mesh.Across(body, Sheet.BodyWidth, Sheet.BodyHeight, surface.X, surface.Front, 0f, surface.Front, Sheet.BodyHeight * Sheet.BodyScale * tall, sway, wide, false, c.Unit);
                    InCell(mesh, body, Sheet.BodyWidth, Sheet.BodyHeight, c.Name + ": the body never runs out at the sides");
                    Assert.That(surface.Front.Min() + (Sheet.BodyHeight * Sheet.BodyScale * tall), Is.GreaterThan(c.Scene.Height), c.Name + ": nor at the foot at " + t);
                }
            }
        }

        private static void InCell(NectarMesh mesh, NectarCell cell, float width, float height, string name)
        {
            for (int v = 0; v < mesh.Quads * 4; v++)
            {
                Assert.That(mesh.Uvs[v * 2] * width, Is.InRange(cell.Source.Left - 0.05f, cell.Source.Right + 0.05f), name);
                Assert.That(mesh.Uvs[(v * 2) + 1] * height, Is.InRange(cell.Source.Top - 0.05f, cell.Source.Bottom + 0.05f), name);
            }
        }

        [Test]
        public void TheSheetsCells_LieInThem_ApartFromEachOther_AndThePicturesAreTheirSizes()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder);
            foreach ((string file, int width, int height) in new[] { (OwnerPictures.NectarPassage + ".png", Sheet.Width, Sheet.Height), (OwnerPictures.NectarPassageSign + ".png", Sheet.SignWidth, Sheet.SignHeight) })
            {
                byte[] png = File.ReadAllBytes(Path.Combine(folder, file));
                Assert.That(((png[16] << 24) | (png[17] << 16) | (png[18] << 8) | png[19], (png[20] << 24) | (png[21] << 16) | (png[22] << 8) | png[23]), Is.EqualTo((width, height)), file);
            }

            NectarCell[] cells = typeof(Sheet).GetFields().Where(f => f.FieldType == typeof(NectarCell)).Select(f => (NectarCell)f.GetValue(null)!).Concat(Sheet.Far).Concat(Sheet.ThrowFront).Concat(Sheet.ThrowTop).ToArray();
            Assert.That(Sheet.Far.Length, Is.EqualTo(Enum.GetValues(typeof(NectarIngredient)).Length));
            foreach (bool sign in new[] { false, true })
            {
                NectarCell[] own = cells.Where(c => c.Sign == sign).ToArray();
                Box all = sign ? new Box(0f, 0f, Sheet.SignWidth, Sheet.SignHeight) : new Box(0f, 0f, Sheet.Width, Sheet.Height);
                Assert.That(own.Length, Is.GreaterThan(3));
                for (int i = 0; i < own.Length; i++)
                {
                    Assert.That(own[i].Source.Within(all), "cell " + i);
                    Assert.That(own[i].Scale, Is.GreaterThan(0f));
                    for (int k = i + 1; k < own.Length; k++)
                    {
                        Assert.That(own[i].Source.Inset(-1.5f).Overlaps(own[k].Source.Inset(-1.5f)), Is.False, "cells " + i + " and " + k + " apart");
                    }
                }
            }

            // The body is a baseline JPEG (a phone draws a progressive one slower), of its own size.
            byte[] jpeg = File.ReadAllBytes(Path.Combine(folder, OwnerPictures.NectarPassageBodyFile));
            int at = 2;
            while (jpeg[at] == 0xFF && jpeg[at + 1] != 0xC0 && jpeg[at + 1] != 0xC2)
            {
                at += 2 + ((jpeg[at + 2] << 8) | jpeg[at + 3]);
            }

            Assert.That(jpeg[at + 1], Is.EqualTo(0xC0), "baseline");
            Assert.That(((jpeg[at + 7] << 8) | jpeg[at + 8], (jpeg[at + 5] << 8) | jpeg[at + 6]), Is.EqualTo((Sheet.BodyWidth, Sheet.BodyHeight)));
        }

        [Test]
        public void ThePassage_IsTheSame_EveryTime()
        {
            Case c = Cases[0];
            var again = new NectarPassageScene(c.Moments, c.Scene.Width, c.Scene.Height, Over(c.Next.Jar, c.Unit), c.Timer, c.Scene.BarY, c.Scene.SpotX, c.Next.TrayTiles[1].Bottom / c.Unit,
                c.Scene.Row.Select(r => (r.Kind, r.X, r.Y, r.Size)).ToArray(), NectarRecipes.All[0].Kinds, c.Scene.Next);
            Assert.That(again.Drops.Select(d => (d.At, d.X, d.SpeedX, d.Size)), Is.EqualTo(c.Scene.Drops.Select(d => (d.At, d.X, d.SpeedX, d.Size))));
            Assert.That(again.Row.Select(r => r.LiftAt), Is.EqualTo(c.Scene.Row.Select(r => r.LiftAt)));
            Assert.That(again.Flung.Select(d => (d.At, d.Across, d.SpeedX, d.Size)), Is.EqualTo(c.Scene.Flung.Select(d => (d.At, d.Across, d.SpeedX, d.Size))));
            Assert.That((again.Drops.Length, again.Flung.Length), Is.EqualTo((32, 14)));
            Assert.That(again.Bubbles, Is.EqualTo(12));
            Assert.That(again.TrayPassedAt, Is.EqualTo(c.Scene.TrayPassedAt).And.InRange(c.Moments.Drain, c.Moments.Empty));
        }
    }
}
