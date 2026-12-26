using System;
using System.Collections.Generic;
using System.IO;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>Egg Trail's page (the owner's words of 2026-12-25): the prints go up the trail, toes ahead; an egg opens without a halt or a jump; its rewards stay in view; its pictures.</summary>
    public sealed class EggTrailLookTests
    {
        private const float Step = 1f / 120f;

        [Test]
        public void ThePrints_GoUpTheTrail_ToesAhead_LeftAndRightInTurn()
        {
            Assert.That(EggTrailData.Prints.Length, Is.EqualTo(EggTrailLook.Map.Stops.Count), "a stretch to every stop");
            for (int k = 0; k < EggTrailData.Prints.Length; k++)
            {
                float[] q = EggTrailData.Prints[k];
                int n = q.Length / 4;
                Assert.That(n, Is.GreaterThanOrEqualTo(6), "stretch " + k + " is walked in a few steps");
                float along = 0f;
                for (int i = 0; i + 2 < n; i++)
                {
                    // The way on, from the print before to the one after: a print's toes point along it.
                    float dx = q[(4 * (i + 2))] - q[4 * i], dy = q[(4 * (i + 2)) + 1] - q[(4 * i) + 1];
                    double turn = q[(4 * (i + 1)) + 2] * Math.PI / 180d, length = Math.Sqrt((dx * dx) + (dy * dy));
                    if (length < 250d)
                    {
                        double ahead = ((dx * Math.Sin(turn)) + (dy * Math.Cos(turn))) / length;
                        Assert.That(ahead, Is.GreaterThan(0.75d), "print " + (i + 1) + " of stretch " + k + " points the way it goes");
                    }

                    along += dy;
                }

                Assert.That(along, Is.GreaterThan(0f), "stretch " + k + " climbs");
                int turns = 0;
                for (int i = 1; i < n; i++)
                {
                    turns += q[(4 * i) + 3] != q[(4 * (i - 1)) + 3] ? 1 : 0;
                }

                Assert.That(turns, Is.GreaterThan((n - 1) * 0.7f), "left and right in turn on stretch " + k);
            }
        }

        [Test]
        public void ThePrints_KeepOffTheLandings_AndInsideTheMap()
        {
            for (int k = 0; k < EggTrailData.Prints.Length; k++)
            {
                float[] q = EggTrailData.Prints[k];
                for (int i = 0; i < q.Length; i += 4)
                {
                    Assert.That(q[i], Is.InRange(20f, 1060f));
                    Assert.That(q[i + 1], Is.InRange(0f, 9600f));
                    for (int stop = 0; stop < EggTrailLook.Map.Last; stop++)
                    {
                        float dx = (q[i] - EggTrailData.Stops[2 * stop]) / 125f, dy = (q[i + 1] - EggTrailData.Stops[(2 * stop) + 1]) / 40f;
                        Assert.That((dx * dx) + (dy * dy), Is.GreaterThan(1f), "no print on landing " + stop);
                    }
                }
            }
        }

        [Test]
        public void TheFirstWinsPrints_AreSeen_OverTheLevelButton()
        {
            foreach ((float width, float height, Insets insets) in new[] { (1080f, 2340f, new Insets(110f, 63f)), (1080f, 1920f, new Insets(63f, 0f)), (1080f, 2520f, new Insets(120f, 70f)) })
            {
                TrailRegions r = TrailLook.Page(EggTrailLook.Map, new Box(0f, 0f, width, height), ScreenLayout.SafeArea(width, height, insets), DesignTokens.ScaleFor(width, height));
                float view = TrailLook.Focus(r, 0);
                float[] prints = EggTrailData.Prints[0];
                Assert.That(prints.Length / 4, Is.GreaterThanOrEqualTo(5), "one a win at least");
                for (int i = 0; i < prints.Length; i += 4)
                {
                    Assert.That(TrailLook.ScreenY(r, view, prints[i + 1]), Is.LessThan(r.Level.Top - (10f * r.Scale)), "print " + (i / 4) + " on " + width + "x" + height);
                }
            }
        }

        [Test]
        public void ANewPose_IsAWholeEggAtRest()
        {
            Assert.That(default(EggPose).IsOpen, Is.False, "the eggs ahead on the trail");
            Assert.That(default(EggPose).Crack, Is.EqualTo(0f));
        }

        [Test]
        public void EveryWin_TreadsMore_TheLastOneAll()
        {
            foreach (int need in new[] { 5, 6 })
            {
                int before = 0;
                for (int done = 0; done <= need; done++)
                {
                    int now = EggTrailLook.Trodden(26, done, need);
                    Assert.That(done == 0 ? now == 0 : now > before, Is.True, done + " of " + need);
                    before = now;
                }

                Assert.That(before, Is.EqualTo(26));
            }

            Assert.That(EggTrailLook.Lands(4, 4, 9), Is.EqualTo(EggTrailLook.WalkDelay));
            Assert.That(EggTrailLook.Lands(8, 4, 9), Is.LessThan(EggTrailLook.Arrive));
        }

        [Test]
        public void AnEggsOpening_NeverJumps_AndEndsAtRest()
        {
            Smooth("turn", s => EggTrailLook.Opening(s).Turn, -1f, 6f, 1.6f);
            Smooth("the crack", s => EggTrailLook.Opening(s).Crack, -1f, 6f, 0.02f);
            Smooth("the camera", EggTrailLook.Zoom, -1f, 8f, 0.006f);
            Smooth("the top across", s => EggTrailLook.Top(s).X, 0f, 6f, 0.02f);
            Smooth("the top up", s => EggTrailLook.Top(s).Y, 0f, 6f, 0.09f);
            Smooth("the light", s => EggTrailLook.Light(s).Alpha, 0f, 6f, 0.05f);
            Assert.That(EggTrailLook.Opening(0f).Turn, Is.EqualTo(0f));
            Assert.That(EggTrailLook.Opening(9f).Turn, Is.EqualTo(0f));
            Assert.That(EggTrailLook.Zoom(9f), Is.EqualTo(1f).Within(1e-4f));
            Assert.That(EggTrailLook.Zoom(-0.4f), Is.EqualTo(1f).Within(1e-4f));
            EggPiece rest = EggTrailLook.Top(9f);
            Assert.That((rest.X, rest.Y, rest.Turn), Is.EqualTo((EggTrailLook.RestX, EggTrailLook.RestY, 0f)), "the top lies beside the nest");
            Assert.That(rest.Moment, Is.EqualTo(EggTrailLook.Moments - 1));
        }

        [Test]
        public void TheCrack_OnlyGrows_AndIsWholeWhenTheEggBreaks()
        {
            float before = 0f;
            for (float s = 0f; s < EggTrailLook.Breaks; s += Step)
            {
                float crack = EggTrailLook.Opening(s).Crack;
                Assert.That(crack, Is.GreaterThanOrEqualTo(before));
                Assert.That(EggTrailLook.Opening(s).IsOpen, Is.False);
                before = crack;
            }

            Assert.That(before, Is.GreaterThan(0.99f));
            Assert.That(EggTrailLook.Opening(EggTrailLook.Breaks + 0.001f).IsOpen, Is.True);
        }

        [Test]
        public void TheRewards_HangLongEnoughToBeSeen_ThenGoBeforeTheMapDoes()
        {
            for (int count = 1; count <= 5; count++)
            {
                for (int i = 0; i < count; i++)
                {
                    int reward = i, of = count;
                    Smooth("reward " + i, s => EggTrailLook.Reward(reward, of, s, 0f).Y, 0.1f + (EggTrailLook.RewardEvery * i), 2.4f, 0.2f);
                    float seen = 0f;
                    for (float s = 0f; s < 6f; s += Step)
                    {
                        EggPiece piece = EggTrailLook.Reward(i, count, s, 0f);
                        seen += piece.Alpha > 0.95f && piece.Scale > 0.95f && piece.Y < 3.2f ? Step : 0f;
                        Assert.That(piece.Alpha, Is.InRange(0f, 1f));
                    }

                    Assert.That(seen, Is.GreaterThan(0.8f), "reward " + i + " of " + count + " hangs in view");
                    Assert.That(EggTrailLook.Reward(i, count, EggTrailLook.Leave + 1.2f, 0f).Alpha, Is.LessThan(0.02f), "gone");
                }
            }
        }

        [Test]
        public void ARow_StaysOnTheScreen_WhateverAnEggHolds()
        {
            for (int stop = 0; stop < EggTrailLook.Map.Last; stop++)
            {
                (float x, _, float unit) = EggTrailLook.Egg(stop);
                for (int count = 1; count <= 5; count++)
                {
                    float near = unit * EggTrailLook.Zoom(EggTrailLook.GoOn - 0.2f), lean = EggTrailLook.RowLean(count, x, 16f, 1064f, near), half = EggTrailLook.RowHalf(count) * near;
                    Assert.That(x + (lean * near) - half, Is.GreaterThanOrEqualTo(15.9f), count + " rewards at egg " + (stop + 1));
                    Assert.That(x + (lean * near) + half, Is.LessThanOrEqualTo(1064.1f), count + " rewards at egg " + (stop + 1));
                }
            }

            Assert.That(EggTrailLook.RowLean(2, 540f, 16f, 1064f, 88f), Is.EqualTo(0f), "in the middle it stands over its egg");
        }

        [Test]
        public void TheGoldenEgg_ComesForward_WaitsAndOpensWithoutAJump()
        {
            int still = 0, all = 0;
            for (float s = EggTrailLook.GoldForward + 2f; s < 40f; s += 0.05f)
            {
                still += EggTrailLook.GoldWaits(s).Turn == 0f ? 1 : 0;
                all++;
            }

            Assert.That(still / (float)all, Is.InRange(0.7f, 0.9f), "waiting, it rocks now and then");
            Smooth("forward", EggTrailLook.Forward, -1f, 3f, 0.02f);
            Smooth("waiting", s => EggTrailLook.GoldWaits(s).Turn, 0f, 12f, 0.5f);
            Smooth("opening", s => EggTrailLook.GoldOpening(s).Turn, -1f, 5f, 1.1f);
            Smooth("its top", s => EggTrailLook.GoldTop(s).Y, 0f, 1.4f, 0.13f);
            Smooth("a wing", s => EggTrailLook.Wing(s, s - 1f), 0f, 6f, 3.2f);
            Assert.That(EggTrailLook.GoldTop(2f).Alpha, Is.EqualTo(0f), "it flew out of the page");
        }

        [Test]
        public void TheNextEgg_RocksNowAndThen_AndIsStillInBetween()
        {
            int still = 0, all = 0;
            for (float t = 0f; t < 26f; t += 0.05f)
            {
                still += EggTrailLook.Idle(t).Turn == 0f ? 1 : 0;
                all++;
            }

            Assert.That(still / (float)all, Is.InRange(0.7f, 0.9f), "no endless motion");
            Smooth("idle", t => EggTrailLook.Idle(t).Turn, 0f, 20f, 0.7f);
        }

        [Test]
        public void TheButterflies_StayOverTheMap_AndFlySmoothly()
        {
            for (int i = 0; i < EggTrailLook.Butterflies; i++)
            {
                int one = i;
                Smooth("across", t => EggTrailLook.Butterfly(one, t).X, 0f, 60f, 5f);
                for (float t = 0f; t < 120f; t += 0.5f)
                {
                    (float x, float up, _, float open) = EggTrailLook.Butterfly(i, t);
                    Assert.That(x, Is.InRange(40f, 1040f));
                    Assert.That(up, Is.InRange(0f, 9600f));
                    Assert.That(open, Is.InRange(0.2f, 1.01f));
                }
            }
        }

        [Test]
        public void EveryCell_LiesOnItsSheet_InWholePixels()
        {
            var cells = new List<SheetCell>();
            foreach (SheetCell[] some in new[] { EggTrailSheet.Whole, EggTrailSheet.Low, EggTrailSheet.Front, EggTrailSheet.Rest, EggTrailSheet.Fly, EggTrailSheet.Chips, EggTrailSheet.Icons, EggTrailSheet.Paws, EggTrailSheet.Blossoms, EggTrailSheet.Butterflies, EggTrailSheet.Wings, EggTrailSheet.GoldFly })
            {
                cells.AddRange(some);
            }

            cells.AddRange(new[] { EggTrailSheet.NestBack, EggTrailSheet.NestFront, EggTrailSheet.Glow, EggTrailSheet.Shade, EggTrailSheet.Rays, EggTrailSheet.GoldStanding, EggTrailSheet.Gold, EggTrailSheet.GoldLow, EggTrailSheet.GoldFront, EggTrailSheet.GoldNestBack, EggTrailSheet.GoldNestFront, EggTrailSheet.Sails });
            Assert.That(EggTrailSheet.Whole.Length, Is.EqualTo(EggTrailLook.Map.Last), "an egg of its own at every stop but the golden one");
            Assert.That(EggTrailSheet.Fly.Length, Is.EqualTo(EggTrailSheet.Whole.Length * EggTrailLook.Moments));
            var sizes = new Dictionary<string, (int W, int H)>();
            foreach (SheetCell cell in cells)
            {
                if (!sizes.TryGetValue(cell.Sheet, out (int W, int H) size))
                {
                    size = PngSize(cell.Sheet + ".png");
                    sizes[cell.Sheet] = size;
                }

                Box b = cell.Source;
                Assert.That(b.Left >= 0f && b.Top >= 0f && b.Right <= size.W && b.Bottom <= size.H && b.Width > 0f && b.Height > 0f, Is.True, cell.Sheet + " " + b);
                Assert.That(b.Left % 1f == 0f && b.Top % 1f == 0f && b.Right % 1f == 0f && b.Bottom % 1f == 0f, Is.True, "whole pixels");
                Assert.That(cell.Scale, Is.InRange(0.2f, 2.1f), cell.Sheet + ": drawn near its own size");
            }
        }

        [Test]
        public void EveryPicture_IsRecorded_AsItIsNow()
        {
            string source = File.ReadAllText(Path.Combine(Decor, "..", "..", "SOURCE.md")), notices = File.ReadAllText(Path.Combine(Application.dataPath, "..", "THIRD_PARTY_NOTICES.md"));
            int pictures = 0;
            foreach (string file in Directory.GetFiles(Decor, "eggtrail-*"))
            {
                if (!file.EndsWith(".meta", StringComparison.Ordinal))
                {
                    using var sha = System.Security.Cryptography.SHA256.Create();
                    string name = Path.GetFileName(file), hash = BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(file))).Replace("-", string.Empty).ToLowerInvariant();
                    Assert.That(source, Does.Contain("| `" + name + "` |").And.Contain("`" + hash + "`"), name + ": run tools/egg-trail/sheets.py");
                    Assert.That(notices, Does.Contain("Decor/" + name + "` |"), name);
                    pictures++;
                }
            }

            Assert.That(pictures, Is.EqualTo(EggTrailLook.Map.Tiles.Count + EggTrailSheet.Whole.Length + 5), "the map, a sheet an egg, the golden one, the small things, the sails, the balloon, the logo");
        }

        [Test]
        public void TheGoldenEggsPage_StandsInTheSafeArea_NothingOverAnother()
        {
            foreach (Box safe in new[] { new Box(0f, 110f, 1080f, 2277f), new Box(0f, 0f, 1080f, 1920f), new Box(0f, 120f, 1080f, 2450f), new Box(0f, 48f, 1536f, 2016f) })
            {
                (float x, float y, float unit) = EggTrailLook.GoldPlace(safe);
                Box collect = EggTrailLook.GoldCollect(safe), first = EggTrailLook.GoldAvatar(safe, 0, 2), second = EggTrailLook.GoldAvatar(safe, 1, 2);
                Assert.That(y + (1.35f * unit), Is.LessThan(collect.Top), "the nest over Collect");
                Assert.That(x - (1.9f * unit) >= safe.Left && x + (1.9f * unit) <= safe.Right, Is.True, "its wings on the page");
                Assert.That(collect.Within(safe) && first.Within(safe) && second.Within(safe) && first.Right < second.Left, Is.True);
                for (int avatars = 1; avatars <= 4; avatars++)
                {
                    Assert.That(EggTrailLook.GoldAvatar(safe, 0, avatars).Within(safe) && EggTrailLook.GoldAvatar(safe, avatars - 1, avatars).Within(safe), Is.True, avatars + " avatars");
                }

                for (int count = 1; count <= 5; count++)
                {
                    for (int i = 0; i < count; i++)
                    {
                        Box reward = EggTrailLook.GoldReward(safe, i, count);
                        Assert.That(reward.Within(safe) && reward.Top > first.Bottom && reward.Bottom < y - (0.35f * unit), Is.True, "reward " + i + " of " + count + " between the avatars and the egg");
                        Assert.That(i == 0 || reward.Left >= EggTrailLook.GoldReward(safe, i - 1, count).Right, Is.True, "beside the one before");
                    }
                }
            }
        }

        private static string Decor => Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", "Decor");

        private static (int W, int H) PngSize(string name)
        {
            byte[] head = new byte[24];
            using FileStream f = File.OpenRead(Path.Combine(Decor, name));
            Assert.That(f.Read(head, 0, 24), Is.EqualTo(24));
            return ((head[16] << 24) | (head[17] << 16) | (head[18] << 8) | head[19], (head[20] << 24) | (head[21] << 16) | (head[22] << 8) | head[23]);
        }

        /// <summary>Finite, and no step of 1/120 s larger than <paramref name="most"/>.</summary>
        private static void Smooth(string what, Func<float, float> value, float from, float to, float most)
        {
            float before = value(from);
            for (float t = from + Step; t <= to; t += Step)
            {
                float v = value(t);
                Assert.That(float.IsNaN(v) || float.IsInfinity(v), Is.False, what + " at " + t);
                Assert.That(Math.Abs(v - before), Is.LessThan(most), what + " jumps at " + t);
                before = v;
            }
        }
    }
}
