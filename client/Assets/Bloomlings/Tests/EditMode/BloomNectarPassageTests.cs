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
    /// the rewards and the check before the flood, the recipe changed only while the nectar covers the board, the sign left time to be
    /// read, nothing jumping, nothing over the board once it takes taps, nothing left at its end; on phones and a tablet, for every recipe.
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
                        var scene = new NectarPassageScene(w / u, h / u, Over(b.Jar, u), Over(a.Timer, u), a.Bar.CenterY / u, spot / u, b.TrayTiles[1].Bottom / u, pieces, done.Kinds, next.Kinds);
                        yield return new Case(w + "×" + h + ", out of recipe " + (i + 1) + ", its row " + (row + 1), scene, safe, a, b, u);
                    }
                }
            }
        }

        private static Box Over(Box b, float u) => new Box(b.Left / u, b.Top / u, b.Right / u, b.Bottom / u);

        [Test]
        public void TheMoments_ComeInOrder_AndTheWhole_IsShort()
        {
            float[] moments =
            {
                Way.HoldEnds, Way.HopAt, Way.WonAt, Way.BrimAt, Way.JarLandsAt, Way.SpillAt, Way.LandedAt(1), Way.RiseAt, Way.SignFrom, Way.RewardAt, Way.FullAt, Way.SignUpAt, Way.CoveredAt, Way.DrainAt, Way.EmptyAt, Way.Seconds,
            };
            Assert.That(moments, Is.Ordered.Ascending);
            Assert.That(moments.Distinct().Count(), Is.EqualTo(moments.Length));
            Assert.That(Way.TapsAt, Is.EqualTo(Way.EmptyAt));
            Assert.That(Way.TapsAt - Way.HoldEnds, Is.LessThanOrEqualTo(2.5f), "from the first motion to the next recipe's first tap");
            Assert.That(Way.StopAt, Is.EqualTo(Way.SignFrom).Within(1e-4f), "the stream breaks off as the sign comes up");
            Assert.That(Way.Seconds - Way.TapsAt, Is.LessThanOrEqualTo(0.35f), "the rest settles soon after");
        }

        [Test]
        public void SeveralWonRewards_LandOneAfterAnother_TheCheckAndTheStageWithTheLast()
        {
            foreach (Case c in Cases)
            {
                for (int count = 1; count <= RewardRow.Most; count++)
                {
                    float last = Way.LandedAt(count);
                    Assert.That(last + Way.StageTurnAfter + Way.StageTurnFor, Is.LessThan(Way.DrainAt - 0.5f), c.Name);
                    Assert.That(last + Way.CheckAfter + Way.CheckFor, Is.LessThan(Way.SignUpAt + 0.05f), "the check stands as the sign comes up");
                    for (int i = 0; i < count; i++)
                    {
                        float from = Way.WonAt + (Way.NextWonAfter * i), to = Way.LandedAt(i + 1);
                        Assert.That(Way.Won(c.Scene, from - 0.001f, i, count).Shows, Is.False, c.Name);
                        Assert.That(Way.Won(c.Scene, to + 0.001f, i, count).Shows, Is.False, c.Name);
                        NectarPose out_ = Way.Won(c.Scene, from + 0.001f, i, count), in_ = Way.Won(c.Scene, to - 0.001f, i, count);
                        Assert.That(out_.Shows && in_.Shows, c.Name);
                        Assert.That(out_.X, Is.EqualTo(c.Scene.MouthX).Within(8f), c.Name + ": out of the jar's neck");
                        Assert.That(out_.Y, Is.LessThan(c.Scene.JarFoot).And.GreaterThan(c.Scene.MouthY - (0.6f * c.Scene.JarHeight)), c.Name);
                        Assert.That(in_.X, Is.EqualTo(c.Scene.SpotX).Within(12f), c.Name + ": into the checkpoint");
                        Assert.That(in_.Y, Is.EqualTo(c.Scene.BarY).Within(12f), c.Name);
                        Assert.That((in_.ScaleX + in_.ScaleY) / 2f, Is.EqualTo(1f).Within(0.05f), c.Name + ": the checkpoint's size");
                        Assert.That(Way.WonCountAlpha(to - 0.001f, i), Is.EqualTo(0f).Within(0.01f), "its count gone as it lands");
                        for (float t = from; t < to; t += Frame)
                        {
                            NectarPose at = Way.Won(c.Scene, t, i, count);
                            if (at.Shows)
                            {
                                float half = Way.WonSize * 0.5f * Math.Max(at.ScaleX, at.ScaleY);
                                Assert.That(at.X - half, Is.GreaterThan(0f), c.Name + ": reward " + (i + 1) + " of " + count + " on the page at " + t);
                                Assert.That(at.X + half, Is.LessThan(c.Scene.Width), c.Name);
                                Assert.That(at.Y - half, Is.GreaterThan(0f), c.Name);
                            }
                        }
                    }
                }
            }

            Assert.That(Way.Check(0f), Is.EqualTo(0f));
            Assert.That(Way.Check(Way.CheckAfter + Way.CheckFor + 0.001f), Is.EqualTo(1f).Within(1e-3f));
            Assert.That(Way.StageTurn(0f), Is.EqualTo((1f, false)));
            Assert.That(Way.StageTurn(1f), Is.EqualTo((1f, true)));
            float turns = Enumerable.Range(0, 100).Select(i => i * 0.005f).First(t => Way.StageTurn(t).Next);
            Assert.That(Way.StageTurn(turns).Scale, Is.LessThan(0.2f), "the words change while they are on edge");
        }

        [Test]
        public void TheRecipe_ChangesOnlyWhileTheNectar_CoversTheBoard()
        {
            foreach (Case c in Cases)
            {
                // What looks out over the nectar is the same in both recipes: the header, the bar, the time left, the jar, the frame's leaves.
                Assert.That((c.Next.Frame.Top, c.Next.Frame.Left, c.Next.Jar.Top, c.Next.Jar.Left, c.Next.Title.Top), Is.EqualTo((c.Done.Frame.Top, c.Done.Frame.Left, c.Done.Jar.Top, c.Done.Jar.Left, c.Done.Title.Top)), c.Name);
                Assert.That(c.Scene.Level, Is.GreaterThan(c.Timer.Bottom), c.Name + ": the time left stays over it");
                for (float t = Way.CoveredAt; t <= Way.DrainAt; t += Frame)
                {
                    NectarSurface surface = c.At(t);
                    Assert.That((surface.PageShowsTo + 4f) * c.Unit, Is.LessThanOrEqualTo(c.Next.Title.Top), c.Name + ": the board under it at " + t);
                    Assert.That(surface.Back.Min(), Is.GreaterThan(c.Timer.Bottom), c.Name + ": and it short of the time left at " + t);
                }

                foreach (NectarRowPiece piece in c.Scene.Row)
                {
                    Assert.That(piece.LiftAt, Is.GreaterThan(Way.RiseAt).And.LessThan(Way.CoveredAt), c.Name + ": the solved row lifted off before");
                }
            }
        }

        [Test]
        public void TheFlood_ComesUpAndRunsOut_ItsEdgesInOrder()
        {
            foreach (Case c in Cases)
            {
                Assert.That(Way.Level(c.Scene, Way.RiseAt - 0.001f), Is.GreaterThan(c.Scene.Height), c.Name);
                Assert.That(c.At(Way.RiseAt).Back.Min(), Is.GreaterThan(c.Scene.Height), c.Name + ": it comes from under the page");
                Assert.That(c.At(Way.EmptyAt - 0.001f).Back.Min(), Is.GreaterThan(c.Scene.Height), c.Name + ": and is gone under it");
                float before = float.MaxValue;
                for (float t = Way.RiseAt; t < Way.FullAt - 0.05f; t += Frame)
                {
                    float level = Way.Level(c.Scene, t);
                    Assert.That(level, Is.LessThanOrEqualTo(before), c.Name + ": rising at " + t);
                    before = level;
                }

                before = float.MinValue;
                for (float t = Way.DrainAt; t < Way.EmptyAt; t += Frame)
                {
                    float level = Way.Level(c.Scene, t);
                    Assert.That(level, Is.GreaterThanOrEqualTo(before), c.Name + ": sinking at " + t);
                    before = level;
                }

                for (float t = Way.RiseAt; t < Way.EmptyAt; t += Frame)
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
                // Up: one swell of speed, faster and then slower, no stop in between; it rests only once it stands.
                float[] up = Speeds(c, Way.RiseAt, Way.FullAt - 0.04f);
                int fastest = Array.IndexOf(up, up.Min());
                for (int i = 1; i < up.Length; i++)
                {
                    Assert.That(i <= fastest ? up[i] <= up[i - 1] + 0.5f : up[i] >= up[i - 1] - 0.5f, c.Name + ": no halt on its way up, frame " + i);
                    Assert.That(up[i], Is.LessThan(-12f), c.Name + ": moving all the way");
                }

                // Down: faster and faster, gone under the page at its fastest.
                float[] down = Speeds(c, Way.DrainAt, Way.EmptyAt - Frame);
                for (int i = 1; i < down.Length; i++)
                {
                    Assert.That(down[i], Is.GreaterThan(down[i - 1]), c.Name + ": no halt on its way down, frame " + i);
                }

                // The light turning on it only widens.
                for (float t = Way.DrainAt + 0.05f; t < Way.EmptyAt - Frame; t += Frame)
                {
                    NectarPose a = Way.Whirl(c.Scene, c.At(t), t), b = Way.Whirl(c.Scene, c.At(t + Frame), t + Frame);
                    Assert.That(b.ScaleX >= a.ScaleX && b.ScaleY > a.ScaleY && b.Turn < a.Turn - 5f, c.Name + ": turning and opening at " + t);
                }
            }
        }

        private static float[] Speeds(Case c, float from, float to) =>
            Enumerable.Range(0, (int)((to - from) / Frame)).Select(i => Way.Level(c.Scene, from + ((i + 1) * Frame)) - Way.Level(c.Scene, from + (i * Frame))).ToArray();

        [Test]
        public void TheSign_StandsStill_LongEnoughToBeRead_WholeOnThePage()
        {
            foreach (Case c in Cases)
            {
                float still = 0f, longest = 0f;
                for (float t = Way.SignUpAt; t < Way.DrainAt; t += Frame)
                {
                    NectarSign a = Way.Sign(c.Scene, c.At(t), t), b = Way.Sign(c.Scene, c.At(t + Frame), t + Frame);
                    still = Math.Abs(a.X - b.X) < 0.8f && Math.Abs(a.Y - b.Y) < 0.8f && Math.Abs(a.Turn - b.Turn) < 0.12f ? still + Frame : 0f;
                    longest = Math.Max(longest, still);
                }

                Assert.That(longest, Is.GreaterThan(0.7f), c.Name + ": the words rest, riding gently");
                NectarSign sign = Way.Sign(c.Scene, c.At(1.9f), 1.9f);
                Assert.That(sign.X - Sheet.SignRadius, Is.GreaterThan(c.Safe.Left), c.Name);
                Assert.That(sign.X + Sheet.SignRadius, Is.LessThan(c.Safe.Right), c.Name);
                Assert.That(sign.Y - Sheet.SignRadius, Is.GreaterThan(c.Timer.Bottom - 10f), c.Name + ": under the time left");
                Assert.That(sign.Y + Sheet.SignRadius, Is.LessThan(c.Safe.Bottom), c.Name);
                NectarPose left = Way.Tail(sign, 1.9f, right: false), right_ = Way.Tail(sign, 1.9f, right: true);
                const float clear = 35f;            // the clear pixels at the outer side of the tails' cells
                Assert.That(left.X - ((Sheet.TailLeft.AnchorX - clear) * Sheet.TailLeft.Scale), Is.GreaterThan(0f), c.Name + ": the ribbon's ends on the page");
                Assert.That(right_.X + ((Sheet.TailRight.Source.Width - Sheet.TailRight.AnchorX - clear) * Sheet.TailRight.Scale), Is.LessThan(c.Scene.Width), c.Name);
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
                for (float t = 0f; t < Way.Seconds + 0.1f; t += step)
                {
                    NectarPose[] now = Travellers(c, t);
                    for (int i = 0; before != null && i < now.Length; i++)
                    {
                        // One that has just come or is just gone does so out of sight, at no size, or where another takes it over.
                        if (now[i].Shows && before[i].Shows)
                        {
                            float far = Reach(now[i].X - before[i].X, now[i].Y - before[i].Y);
                            Assert.That(far, Is.LessThan(42f * tall), c.Name + ": piece " + i + " at " + t);
                            Assert.That(Math.Abs(now[i].Turn - before[i].Turn), Is.LessThan(i < 1 ? 4f : 9f), c.Name + ": piece " + i + " turning at " + t);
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

        /// <summary>The pieces that travel: the jar, the sign, the floating fruit.</summary>
        private static NectarPose[] Travellers(Case c, float t)
        {
            NectarPassageScene s = c.Scene;
            (float lift, float x, float y, float turn) = Way.Jar(s, t);
            NectarSurface? surface = Way.Floods(t) ? c.At(t) : null;
            NectarSign sign = surface == null ? default : Way.Sign(s, surface, t);
            var poses = new List<NectarPose> { new NectarPose(s.JarX, s.JarFoot - lift, x, y, turn), sign.Shows ? sign.Part(0f, 0f) : default };
            for (int i = 0; i < s.Row.Length; i++)
            {
                poses.Add(surface == null ? default : Way.RowFruit(s, surface, t, i));
            }

            for (int i = 0; i < Way.MoreFruit; i++)
            {
                poses.Add(surface == null ? default : Way.OtherFruit(s, surface, t, i));
            }

            return poses.ToArray();
        }

        [Test]
        public void FromTheTapsOn_NothingLiesOverTheBoard()
        {
            foreach (Case c in Cases)
            {
                for (float t = Way.TapsAt; t < Way.Seconds + 0.2f; t += Frame)
                {
                    Assert.That(Way.Floods(t), Is.False);
                    Assert.That(Way.Sign(c.Scene, c.At(Way.EmptyAt - 0.001f), t + 0.001f).Shows, Is.False, c.Name);
                    Assert.That(Way.Brim(c.Scene, t).Shows, Is.False, c.Name);
                    for (int i = 0; i < c.Scene.Drops.Length; i++)
                    {
                        Assert.That(Way.Drop(c.Scene, null, i, t).Shows, Is.False, c.Name);
                    }

                    // Every place and ingredient that takes a tap is there, if still springing.
                    Assert.That(Way.Place(c.Scene, t + 0.1f, c.Next.Columns - 1, c.Panel.Bottom), Is.GreaterThan(0.5f), c.Name);
                    Assert.That(Way.Tile(c.Scene, t + 0.1f, c.Next.TrayTiles.Count - 2).Y, Is.GreaterThan(0.4f), c.Name);
                }
            }
        }

        [Test]
        public void ThePlaces_HopInOnlyBehindTheSurface()
        {
            foreach (Case c in Cases)
            {
                for (float t = Way.CoveredAt; t < Way.EmptyAt; t += Frame)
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

                    if (t < Way.DrainAt)
                    {
                        Assert.That(Way.Tile(c.Scene, t, 0).Y, Is.EqualTo(0f), c.Name);
                    }
                }
            }
        }

        [Test]
        public void AtItsEnd_EverythingRests()
        {
            float t = Way.Seconds;
            foreach (Case c in Cases)
            {
                (float lift, float x, float y, float turn) = Way.Jar(c.Scene, t);
                Assert.That(lift, Is.EqualTo(0f).Within(0.01f));
                Assert.That(turn, Is.EqualTo(0f).Within(0.01f));
                Assert.That(x, Is.EqualTo(1f).Within(1e-3f));
                Assert.That(y, Is.EqualTo(1f).Within(1e-3f));
                Assert.That(Way.JarGlow(t), Is.EqualTo(1f));
                Assert.That(Way.JarShade(c.Scene, lift).Shows, Is.False);
                Assert.That(Way.MixScale(t), Is.EqualTo(1f).Within(1e-3f));
                for (int i = 0; i < c.Next.Columns; i++)
                {
                    Assert.That(Way.Place(c.Scene, t, i, c.Panel.Bottom), Is.EqualTo(1f).Within(1e-3f), c.Name);
                }

                for (int i = 0; i + 1 < c.Next.TrayTiles.Count; i++)
                {
                    (float wide, float tall) = Way.Tile(c.Scene, t, i);
                    Assert.That(wide, Is.EqualTo(1f).Within(1e-3f), c.Name);
                    Assert.That(tall, Is.EqualTo(1f).Within(1e-3f), c.Name);
                }

                for (int i = 0; i < Way.BoardStars; i++)
                {
                    Assert.That(Way.BoardStar(c.Panel, t, i).Shows, Is.False);
                }
            }

            Assert.That(Way.AnswerLight(t, 0f, 0f).Shows, Is.False);
            Assert.That(Way.AnswerScale(t, final: true), Is.EqualTo(1f).Within(1e-3f));
            Assert.That(Way.AnswerScale(t, final: false), Is.EqualTo(1f).Within(1e-3f));
        }

        [Test]
        public void TheStream_IsOneRibbon_FromTheLipToTheSurface()
        {
            foreach (Case c in Cases)
            {
                var stream = new NectarStream();
                var mesh = new NectarMesh();
                for (float t = Way.SpillAt + 0.05f; t < Way.StopAt; t += Frame)
                {
                    NectarSurface? surface = Way.Floods(t) ? c.At(t) : null;
                    stream.Set(c.Scene, t, surface, Way.Jar(c.Scene, t).Y);
                    Assert.That(stream.Drape.Shows, c.Name + ": the nectar over the lip at " + t);
                    if (stream.Count == 0)
                    {
                        continue;
                    }

                    for (int i = 0; i + 1 < stream.Count; i++)
                    {
                        Assert.That(stream.Y[i + 1], Is.GreaterThan(stream.Y[i]), c.Name);
                        Assert.That(stream.Half[i], Is.InRange(0f, 90f), c.Name + ": no sheet at " + t);
                        Assert.That(Math.Abs(stream.Half[i + 1] - stream.Half[i]), Is.LessThan(32f), c.Name + ": smooth at " + t);
                    }

                    // On its way down it runs out into a point: nowhere wider again toward its front, no head on it.
                    int last = stream.Count - 1;
                    if (surface == null && stream.Alpha[last] > 0.99f)
                    {
                        Assert.That(stream.Half[last], Is.LessThan(1f), c.Name + ": a point at " + t);
                        for (int i = 1; i <= last; i++)
                        {
                            float narrowest = stream.Half.Take(i).Min(), limit = i > last * 2 / 3 ? 1.02f : 1.14f;
                            Assert.That(stream.Half[i], Is.LessThan((narrowest * limit) + 0.5f), c.Name + ": narrowing to its point, but for the ripples far behind it, at " + t);
                        }
                    }

                    if (surface != null && t > Way.RiseAt + 0.05f)
                    {
                        Assert.That(stream.Y[stream.Count - 1], Is.EqualTo(surface.MiddleAt(c.Scene.MouthX) + 6f).Within(1f), c.Name + ": down to the surface at " + t);
                        Assert.That(stream.Alpha[stream.Count - 1], Is.EqualTo(0f).Within(0.02f), c.Name + ": melting into it");
                    }

                    mesh.Down(Sheet.Stream, Sheet.Width, Sheet.Height, stream, Sheet.StreamClear, c.Unit);
                    Assert.That(mesh.Quads, Is.GreaterThanOrEqualTo(stream.Count - 1).And.LessThan(60), c.Name);
                    InCell(mesh, Sheet.Stream, Sheet.Width, Sheet.Height, c.Name);
                }

                stream.Set(c.Scene, Way.FullAt + 0.01f, c.At(Way.FullAt + 0.01f), 1f);
                Assert.That(stream.Count == 0 && !stream.Drape.Shows && !stream.Ahead.Any(a => a.Shows), c.Name + ": none once the flood stands");
            }
        }

        [Test]
        public void TheSurfacesStrips_CoverThePagesWidth_WithoutAGap()
        {
            var mesh = new NectarMesh();
            foreach (Case c in Cases.Where(c => c.Name.Contains("recipe 1,")))
            {
                NectarSurface surface = c.At(1.6f);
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

                for (float t = Way.RiseAt; t < Way.EmptyAt; t += 0.05f)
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

            NectarCell[] cells = typeof(Sheet).GetFields().Where(f => f.FieldType == typeof(NectarCell)).Select(f => (NectarCell)f.GetValue(null)!).Concat(Sheet.Far).ToArray();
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
            var again = new NectarPassageScene(c.Scene.Width, c.Scene.Height, Over(c.Next.Jar, c.Unit), c.Timer, c.Scene.BarY, c.Scene.SpotX, c.Next.TrayTiles[1].Bottom / c.Unit,
                c.Scene.Row.Select(r => (r.Kind, r.X, r.Y, r.Size)).ToArray(), c.Scene.Kinds, c.Scene.Next);
            Assert.That(again.Drops.Select(d => (d.At, d.X, d.SpeedX, d.Size)), Is.EqualTo(c.Scene.Drops.Select(d => (d.At, d.X, d.SpeedX, d.Size))));
            Assert.That(again.Row.Select(r => r.LiftAt), Is.EqualTo(c.Scene.Row.Select(r => r.LiftAt)));
            Assert.That(again.Drops.Length, Is.EqualTo(40));
            Assert.That(again.Bubbles, Is.EqualTo(12));
            Assert.That(again.TrayPassedAt, Is.EqualTo(c.Scene.TrayPassedAt).And.InRange(Way.DrainAt, Way.EmptyAt));
        }
    }
}
