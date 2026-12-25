using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Rounds;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Bloom's closed bud as both builds show it (rules 17 §8 «Bloom Закрытый бутон», spec 006 FR-072; the owner's look A of
    /// 2026-12-24): the animator follows <c>budOpen</c> and counts the work of any material as the clears are drawn, the
    /// opening lasts <see cref="RoundAnimator.BudOpenUs"/> and keeps the board busy, a restore past it draws the bud open, the
    /// pictures are deterministic and nothing they draw falls outside their boxes, and the opening's frames stay in budget.
    /// </summary>
    public class BudLookTests
    {
        // The engine's bud toy in the shutters' shape: an A frame round 10 G cells under a bud counting 5 units of any material.
        private static readonly string[] RowsTop =
        {
            "###########",
            "#.........#",
            "#.AAAAAAA.#",
            "#.AGGGGGA.#",
            "#.AGGGGGA.#",
            "#.AAAAAAA.#",
            "#.BBBBBBB.#",
            "#.........#",
            "#####.#####",
        };

        private static int At(int x, int y) => ((RowsTop.Length - 1 - (y + 2)) * RowsTop[0].Length) + x + 2;

        private static RoundLevel Toy(int count = 5)
        {
            var cells = new List<int>();
            for (int y = 1; y <= 2; y++)
            {
                for (int x = 1; x <= 5; x++)
                {
                    cells.Add(At(x, y));
                }
            }

            cells.Sort();
            return new RoundLevel(1, 11, 9, RowsTop.Reverse().ToArray(), new[] { new RoundPod('A', 18), new RoundPod('B', 7), new RoundPod('G', 10) },
                new IReadOnlyList<int>[] { new[] { 0 }, new[] { 1 }, new[] { 2 } }, new[] { 5 }, buds: new[] { new RoundBud(cells, count) });
        }

        // A bw × bh bud in the middle of a picture of A cubes with room round it: at the phone's cell (about 28 px on a 1080 px
        // screen) a 7×4 bud is the size the budget is stated for.
        private static RoundLevel Wide(int bw = 7, int bh = 4)
        {
            int w = Math.Max(bw + 16, 38), h = bh + 14;
            var rows = new string[h];
            for (int y = 0; y < h; y++)
            {
                char[] row = new string('A', w).ToCharArray();
                row[0] = row[w - 1] = '#';
                if (y == 0 || y == h - 1)
                {
                    row = new string('#', w).ToCharArray();
                }

                rows[y] = new string(row);
            }

            char[] gate = rows[0].ToCharArray();
            gate[w / 2] = '.';
            rows[0] = new string(gate);
            var cells = new List<int>();
            for (int y = 5; y < 5 + bh; y++)
            {
                for (int x = (w - bw) / 2; x < ((w - bw) / 2) + bw; x++)
                {
                    cells.Add((y * w) + x);
                }
            }

            cells.Sort();
            return new RoundLevel(1, w, h, rows, new[] { new RoundPod('A', (w - 2) * (h - 2)) }, new IReadOnlyList<int>[] { new[] { 0 } }, new[] { w / 2 }, buds: new[] { new RoundBud(cells, 40) });
        }

        private static BudLook PhoneLook(RoundLevel level, out RoundBoardLayout board)
        {
            board = RoundBoardLayout.Fit(new Box(0f, 0f, 1064f, 2000f), level);
            return BudLook.For(board, level).Single();
        }

        [Test]
        public void TheCounter_ShowsTheRulesCount_TheBudOpensAtItsEvent_AndTheOpeningKeepsTheBoardBusy()
        {
            var play = new RoundPlay(Toy());
            RoundAnimator a = play.Animator;
            Assert.That(a.BudCount, Is.EqualTo(1));
            Assert.That(a.BudLeft(0), Is.EqualTo(5));
            Assert.That(a.BudClosed(0) && a.BudShown(0), Is.True);
            Assert.That(a.UnderClosedBud(At(3, 1)) && !a.UnderClosedBud(At(0, 0)), Is.True);
            play.Commit(RoundAction.Tap(1));
            play.Commit(RoundAction.Tap(0));
            play.Commit(RoundAction.Tap(2));
            long opened = -1;
            for (int k = 0; k < 100_000 && (play.Timeline.Pending || a.Busy); k++)
            {
                foreach (RoundEvent e in play.Advance(1.0 / 60.0, 1))
                {
                    if (e.Type == RoundEventType.BudOpen)
                    {
                        opened = a.Now;
                        Assert.That(e.Bud, Is.EqualTo(0));
                        Assert.That(a.BudClosed(0), Is.False, "open at its event");
                        Assert.That(a.UnderClosedBud(At(3, 1)), Is.False);
                    }
                }

                RoundState s = play.Timeline.State;
                if (s.BudClosed![0])
                {
                    Assert.That(a.BudLeft(0), Is.EqualTo(s.BudLeft(0)), "the counter shows the rules' count");
                }

                if (opened >= 0 && a.Now - opened < RoundAnimator.BudOpenUs)
                {
                    Assert.That(a.Busy && a.BudOpening && a.BudShown(0), Is.True, "the opening plays to its end");
                }
            }

            Assert.That(opened, Is.GreaterThanOrEqualTo(0));
            Assert.That(play.Status, Is.EqualTo(RoundStatus.Won));
            Assert.That(a.Now - opened, Is.GreaterThanOrEqualTo(RoundAnimator.BudOpenUs), "the board settles only once the opening is over");
            Assert.That(a.BudShown(0), Is.False);
            Assert.That(a.ShowsRulesState(play.Timeline, out string difference), Is.True, difference);
        }

        [Test]
        public void ARestoreDuringTheOpening_DrawsTheBudOpen_AndAtFastForwardItPlaysInHalfTheTime()
        {
            var play = new RoundPlay(Toy());
            RoundAnimator a = play.Animator;
            play.Commit(RoundAction.Tap(1));
            long opened = -1;
            for (int k = 0; k < 100_000 && opened < 0; k++)
            {
                foreach (RoundEvent e in play.Advance(1.0 / 60.0, 2))
                {
                    if (e.Type == RoundEventType.BudOpen)
                    {
                        opened = a.Now;
                    }
                }
            }

            Assert.That(opened, Is.GreaterThanOrEqualTo(0));
            play.Advance(0.45, 2);
            Assert.That(a.BudOpenSince(0), Is.EqualTo(0.9f).Within(0.05f), "×2 plays the opening on the display clock");

            // A restored attempt in the middle of the opening: the rules hold it open, so it is drawn open at once.
            var copy = new RoundAnimator(play.Level);
            copy.Reset(play.Timeline, a.Now);
            Assert.That(copy.BudClosed(0) || copy.BudShown(0), Is.False);
            Assert.That(copy.BudLeft(0), Is.EqualTo(0));
            Assert.That(copy.ShowsRulesState(play.Timeline, out string difference), Is.True, difference);
        }

        [TestCase(7, 4)]
        [TestCase(10, 12)]
        [TestCase(12, 3)]
        [TestCase(3, 8)]
        [TestCase(2, 6)]
        [TestCase(5, 5)]
        [TestCase(14, 9)]
        public void TheClosedPartsAndTheOpeningsFrames_DrawNothingOutsideTheirBoxes(int bw, int bh)
        {
            BudLook look = PhoneLook(Wide(bw, bh), out RoundBoardLayout board);
            Assert.That(board.Cell, Is.InRange(25f, 32f), "the phone's cell");
            foreach (BudLayers layer in BudLook.Parts)
            {
                BudFrame f = look.Frame(-1f, 0, 99f, 0f);
                f.Layers = layer;
                AssertInside(f, look.PartBox(layer), look, layer.ToString());
            }

            for (int i = 0; i <= 25; i++)
            {
                float q = Math.Min(0.999f, i / 25f);
                BudFrame f = look.Frame(q, 0, 99f, 0f);
                f.Layers = BudLook.OpenLayers;
                Box box = q >= BudLook.EmptyFrom ? new Box(look.Area.CenterX, look.Area.CenterY, look.Area.CenterX, look.Area.CenterY) : look.BoxAt(q);
                AssertInside(f, q >= BudLook.EmptyFrom ? new Box(1e6f, 1e6f, 1e6f, 1e6f) : box, look, "opening " + q.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
            }
        }

        private static void AssertInside(BudFrame f, Box box, BudLook look, string what)
        {
            float m = look.Cell * 8f;
            var big = new Box(look.PictureBox.Left - m, look.PictureBox.Top - m, look.PictureBox.Right + m, look.PictureBox.Bottom + m);
            int w = (int)Math.Ceiling(big.Width), h = (int)Math.Ceiling(big.Height);
            byte[] rgba = BudLook.Render(f, big, w, h);
            int outside = 0, worst = 0;
            float l = float.MaxValue, t = float.MaxValue, r = float.MinValue, b = float.MinValue;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    byte alpha = rgba[(((y * w) + x) * 4) + 3];
                    float px = big.Left + x + 0.5f, py = big.Top + y + 0.5f;
                    if (alpha > 2)
                    {
                        l = Math.Min(l, px);
                        t = Math.Min(t, py);
                        r = Math.Max(r, px);
                        b = Math.Max(b, py);
                    }

                    if (alpha > 2 && (px < box.Left - 1f || px > box.Right + 1f || py < box.Top - 1f || py > box.Bottom + 1f))
                    {
                        outside++;
                        worst = Math.Max(worst, alpha);
                    }
                }
            }

            Box a = look.Area;
            float c = look.Cell;
            string reach = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0.0} left, {1:0.0} above, {2:0.0} right, {3:0.0} below the patch (cells)", (a.Left - l) / c, (a.Top - t) / c, (r - a.Right) / c, (b - a.Bottom) / c);
            Assert.That(outside, Is.EqualTo(0), what + ": " + outside + " pixels drawn outside its box (alpha up to " + worst + "); it reaches " + reach);
        }

        [Test]
        public void TheOpeningsFrames_StayInTheirBudget_AndAPhonesSevenByFourBudKeepsThirtyFramesASecond()
        {
            BudLook look = PhoneLook(Wide(), out _);
            BudLook big = PhoneLook(Wide(10, 12), out _);
            BudLook huge = PhoneLook(Wide(26, 24), out _);
            TestContext.WriteLine($"7×4: {look.Frames} frames at {look.FrameRate} fps ×{look.FrameScale:0.00}, {look.FramesBytes / 1048576.0:0.0} MiB; 10×12: {big.Frames} at {big.FrameRate} ×{big.FrameScale:0.00}, {big.FramesBytes / 1048576.0:0.0} MiB; 26×24: {huge.Frames} at {huge.FrameRate} ×{huge.FrameScale:0.00}, {huge.FramesBytes / 1048576.0:0.0} MiB");
            Assert.That(look.FramesBytes, Is.LessThanOrEqualTo(BudLook.FrameBudgetBytes));
            Assert.That(look.FrameRate, Is.EqualTo(30f));
            Assert.That(look.FrameScale, Is.EqualTo(1f), "a 7×4 bud's frames at the screen's resolution");
            Assert.That(look.FrameAt(0f), Is.EqualTo(0));
            Assert.That(look.FrameAt((BudLook.EmptyFrom * BudLook.Seconds) - 0.001f), Is.EqualTo(look.Frames - 1));
            Assert.That(look.FrameAt(BudLook.EmptyFrom * BudLook.Seconds), Is.EqualTo(-1), "nothing is left to draw");
            Assert.That(look.FrameAt(-0.01f), Is.EqualTo(-1));

            Assert.That(big.FramesBytes, Is.LessThanOrEqualTo(BudLook.FrameBudgetBytes));
            Assert.That(huge.FramesBytes, Is.LessThanOrEqualTo(BudLook.FrameBudgetBytes));
            Assert.That(huge.FrameRate, Is.EqualTo(BudLook.FrameRates[BudLook.FrameRates.Length - 1]), "a huge bud slows to the least rate");
            Assert.That(huge.FrameScale, Is.GreaterThanOrEqualTo(BudLook.FrameScaleLeast));
        }

        [Test]
        public void ThreeBudsOnOneLevel_ShareTheLevelsBudget()
        {
            RoundLevel wide = Wide(33, 12);
            int w = wide.Width;
            var buds = new List<RoundBud>();
            for (int b = 0; b < 3; b++)
            {
                List<int> part = wide.Buds[0].Cells.Where(c => (c % w) - (wide.Buds[0].Cells[0] % w) >= b * 11 && (c % w) - (wide.Buds[0].Cells[0] % w) < (b * 11) + 10).ToList();
                buds.Add(new RoundBud(part, 40 + b));
            }

            var level = new RoundLevel(1, w, wide.Height, wide.RowsBottomFirst, wide.Pods, wide.Tray, wide.Entries, buds: buds);
            List<BudLook> looks = BudLook.For(RoundBoardLayout.Fit(new Box(0f, 0f, 1064f, 2000f), level), level);
            Assert.That(looks.Count, Is.EqualTo(3));
            TestContext.WriteLine(string.Join("; ", looks.Select(l => $"{l.Frames} frames at {l.FrameRate} fps ×{l.FrameScale:0.00}, {l.FramesBytes / 1048576.0:0.0} MiB")));
            Assert.That(looks.Sum(l => l.FramesBytes), Is.LessThanOrEqualTo(BudLook.LevelBudgetBytes));
            Assert.That(looks.Select(l => l.OpenFrame(0).Key).Distinct().Count(), Is.EqualTo(1), "buds of one size share their pictures");
        }

        // The shapes the round builder makes, on the biggest board: the counter stays readable and inside its patch, Bloom beside the flower, on the board.
        [TestCase(3, 3)]
        [TestCase(4, 4)]
        [TestCase(5, 5)]
        [TestCase(4, 8)]
        [TestCase(8, 4)]
        [TestCase(8, 8)]
        public void ASmallBudsCounter_IsReadable_AndBloomStandsBesideTheFlower(int bw, int bh)
        {
            BudLook look = PhoneLook(Wide(bw, bh), out RoundBoardLayout board);
            Box counter = BudArt.CounterBox(look.Frame(-1f, 40, 99f, 0f));
            float least = Math.Min(look.Area.Width, look.Area.Height) * 0.64f;
            Assert.That(counter.Height, Is.GreaterThanOrEqualTo(Math.Min(least, board.Outer.Width * BudLook.CounterLeastShare * 2f) - 0.01f));
            Assert.That(counter.Left >= look.Area.Left && counter.Right <= look.Area.Right && counter.Top >= look.Area.Top && counter.Bottom <= look.Area.Bottom, Is.True);
            (Box _, Box hero, float _, bool shown) = look.Hero(0.4f, new List<BudSprite>());
            Assert.That(shown, Is.True);
            Assert.That(hero.Left, Is.GreaterThan(look.Area.CenterX), "the flower's middle stays in view");
            Assert.That(hero.Right, Is.LessThanOrEqualTo(board.Outer.Right));
        }

        [Test]
        public void TheOpening_IsMadeAhead_WhereOneBurstCouldReachTheCount()
        {
            BudLook wide = PhoneLook(Wide(), out _);
            Assert.That(wide.Near(wide.Bud.Count), Is.True, "one colour outside the bud holds more than its whole count");
            Assert.That(wide.Materials.Count, Is.EqualTo(1));
        }

        [Test]
        public void EveryTwinkleTheBudShows_IsOneOfTheColoursMadeAhead()
        {
            BudLook look = PhoneLook(Toy(30), out _);
            var items = new List<BudSprite>();
            var colors = new HashSet<Rgba>();
            for (float t = 0f; t < 6f; t += 0.25f)
            {
                look.Motes(t, items);
                colors.UnionWith(items.Where(i => i.Kind == BudSpriteKind.Twinkle).Select(i => i.Color));
                look.Hero(t / 6f, items);
                colors.UnionWith(items.Where(i => i.Kind == BudSpriteKind.Twinkle).Select(i => i.Color));
            }

            Assert.That(colors.Count, Is.GreaterThan(1));
            Assert.That(colors.IsSubsetOf(BudArt.TwinkleColors), Is.True);
        }

        [Test]
        public void ThePictures_AreDeterministic_AndTheNearShareStartsTheirMaking()
        {
            BudLook look = PhoneLook(Toy(30), out _);
            (Box box, string key, Func<int, int, byte[]> render) = look.Part(BudLayers.Bud);
            int w = UiRaster.Quantize(box.Width), h = UiRaster.Quantize(box.Height);
            Assert.That(render(w, h), Is.EqualTo(render(w, h)));
            Assert.That(key, Does.StartWith(BudLook.Slot + "/bud/"));
            (Box fb, string fk, Func<int, int, byte[]> fr) = look.OpenFrame(10);
            Assert.That(fk, Is.Not.EqualTo(look.OpenFrame(11).Key));
            byte[] frame = fr(UiRaster.Quantize(fb.Width), UiRaster.Quantize(fb.Height));
            Assert.That(frame.Where((b, i) => i % 4 == 3 && b > 0).Count(), Is.GreaterThan(100), "a frame of the opening shows the flower");
            BudLook far = PhoneLook(Toy(60), out _);
            Assert.That(far.Near(60) || far.Near(46), Is.False, "neither its share nor one burst (18 A cubes) is near");
            Assert.That(far.Near(45), Is.True);
            Assert.That(look.Near(12), Is.True);
            BudPose rest = look.Pose(0f, 30, 99f);
            BudPose later = look.Pose(1.1f, 30, 99f);
            Assert.That(rest.Tilt, Is.EqualTo(rest.RestTilt));
            Assert.That(later.Tilt, Is.Not.EqualTo(later.RestTilt), "the closed bud sways by a turn");
            Assert.That(look.Pose(0f, 29, 0.1f).CounterScale, Is.GreaterThan(1f), "a counted cube bumps the counter");
            Assert.That(look.Pose(0f, 30, 99f).NumberAlpha, Is.EqualTo(1f));
        }
    }
}
