using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Rounds;
using Bloomlings.Core.Variants;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Drop's well as both builds show it (rules 17 §8 «Drop Колодец», spec 006 FR-073; the owner's look B1 of 2026-12-27): the
    /// animator counts each delivery and opens the place at its event, the finish lasts <see cref="RoundAnimator.WellOpenUs"/> and keeps the
    /// board busy, a restore past it draws the well gone, the Bloomlings stop at its edge, jump into its water and never come back, and
    /// everything is a list of still pictures only moved, scaled and faded, in the order the layers of both builds need.
    /// </summary>
    public class WellLookTests
    {
        // A well for nine C (the bottom row of the picture) in the only way to the G behind it.
        private static readonly string[] RowsTop =
        {
            "#############",
            "#GGGGGGGGGGG#",
            "####.....####",
            "####.....####",
            "####.....####",
            "####.....####",
            "####.....####",
            "#CCCCCCCCCCC#",
            "#...........#",
            "######.######",
        };

        private const int Quota = 9;

        private static RoundLevel Toy(char code = 'C')
        {
            int w = RowsTop[0].Length, h = RowsTop.Length;
            var cells = new List<int>();
            for (int y = 2; y <= 6; y++)
            {
                for (int x = 4; x <= 8; x++)
                {
                    cells.Add(((h - 1 - y) * w) + x);
                }
            }

            cells.Sort();
            return new RoundLevel(1, w, h, RowsTop.Reverse().Select(r => r.Replace('C', code)).ToArray(), new[] { new RoundPod(code, 11 + Quota), new RoundPod('G', 11) },
                new IReadOnlyList<int>[] { new[] { 0 }, new[] { 1 } }, new[] { 6 }, wells: new[] { new RoundWell(cells, code, Quota) });
        }

        private static WellLook Look(out RoundBoardLayout board, char code = 'C')
        {
            RoundLevel level = Toy(code);
            board = RoundBoardLayout.Fit(new Box(0f, 0f, 390f, 330f), level);
            return WellLook.For(board, level).Single();
        }

        [Test]
        public void TheNumber_FallsWithEachDelivery_TheWaterRises_AndTheFinishKeepsTheBoardBusy()
        {
            var play = new RoundPlay(Toy());
            RoundAnimator a = play.Animator;
            Assert.That(a.WellCount, Is.EqualTo(1));
            Assert.That(a.WellLeft(0), Is.EqualTo(Quota));
            Assert.That(a.WellClosed(0) && a.WellShown(0) && a.WellFull(0) == 0f, Is.True);
            play.Commit(RoundAction.Tap(0));
            play.Commit(RoundAction.Tap(1));
            long opened = -1;
            int last = Quota;
            float water = 0f;
            for (int k = 0; k < 100_000 && (play.Timeline.Pending || a.Busy); k++)
            {
                foreach (RoundEvent e in play.Advance(1.0 / 60.0, 1))
                {
                    if (e.Type == RoundEventType.WellOpen)
                    {
                        opened = a.WellOpenedAt(0);
                        Assert.That(e.Well, Is.EqualTo(0));
                        Assert.That(a.WellClosed(0), Is.False, "a free way at its event");
                    }
                }

                Assert.That(a.WellLeft(0), Is.EqualTo(play.Timeline.State.WellLeft(0)).And.LessThanOrEqualTo(last), "the rules' number, never growing");
                Assert.That(a.WellFull(0), Is.GreaterThanOrEqualTo(water - 1e-4f), "the water only rises");
                last = a.WellLeft(0);
                water = a.WellFull(0);
                if (opened >= 0 && a.Now - opened < RoundAnimator.WellOpenUs)
                {
                    Assert.That(a.Busy && a.WellOpening && a.WellShown(0), Is.True, "the finish plays to its end");
                }
            }

            Assert.That(opened, Is.GreaterThanOrEqualTo(0));
            Assert.That(water, Is.EqualTo(1f).Within(1e-3f));
            Assert.That(play.Status, Is.EqualTo(RoundStatus.Won));
            Assert.That(a.Now - opened, Is.GreaterThanOrEqualTo(RoundAnimator.WellOpenUs), "the board settles only once the finish is over");
            Assert.That(a.WellShown(0), Is.False);
            Assert.That(a.ShowsRulesState(play.Timeline, out string difference), Is.True, difference);
        }

        [Test]
        public void ARestoreDuringTheFinish_DrawsTheWellGone_AndOneInTheMiddle_KeepsItsNumberAndWater()
        {
            var play = new RoundPlay(Toy());
            RoundAnimator a = play.Animator;
            play.Commit(RoundAction.Tap(0));
            for (int k = 0; k < 100_000 && a.WellLeft(0) > 4; k++)
            {
                play.Advance(1.0 / 60.0, 1);
            }

            var half = new RoundAnimator(play.Level);
            half.Reset(play.Timeline, a.Now);
            Assert.That(half.WellLeft(0), Is.EqualTo(play.Timeline.State.WellLeft(0)));
            Assert.That(half.WellFull(0), Is.EqualTo((Quota - half.WellLeft(0)) / (float)Quota).Within(1e-3f), "at rest, not rising");
            Assert.That(half.ShowsRulesState(play.Timeline, out string first), Is.True, first);
            for (int k = 0; k < 100_000 && a.WellClosed(0); k++)
            {
                play.Advance(1.0 / 60.0, 2);
            }

            play.Advance(0.4, 2);
            Assert.That(a.WellOpenSince(0), Is.EqualTo(0.8f).Within(0.06f), "×2 plays the finish on the display clock");
            var copy = new RoundAnimator(play.Level);
            copy.Reset(play.Timeline, a.Now);
            Assert.That(copy.WellClosed(0) || copy.WellShown(0), Is.False);
            Assert.That(copy.ShowsRulesState(play.Timeline, out string difference), Is.True, difference);
        }

        [Test]
        public void EveryBloomlingSentToIt_StopsAtItsEdge_JumpsIntoItsWater_AndIsSeenNoMore()
        {
            WellLook look = Look(out RoundBoardLayout board);
            var play = new RoundPlay(Toy());
            RoundAnimator a = play.Animator;
            play.Commit(RoundAction.Tap(0));
            var points = new List<(float X, float Y)>();
            var list = new FxList();
            var jumpers = new List<WellJumper>();
            var items = new List<WellItem>();
            var flew = new HashSet<int>();
            var under = new HashSet<int>();
            for (int k = 0; k < 100_000 && a.WellClosed(0); k++)
            {
                play.Advance(1.0 / 60.0, 1);
                look.Jumpers(a, board, jumpers);
                look.Items(a, k / 60f, jumpers, items);
                foreach (RoundWalk walk in a.ShownWalkers.Where(x => x.Well == 0))
                {
                    Assert.That(walk.Done, Is.EqualTo(walk.Clear), "nobody walks home");
                    WellLook.Way(board, a.Level.Wells[0], walk, points);
                    foreach ((float x, float y) in points)
                    {
                        float px = board.Grid.Left + (x * board.Cell), py = board.Grid.Top + (y * board.Cell);
                        Assert.That(px > look.Area.Left && px < look.Area.Right && py > look.Area.Top && py < look.Area.Bottom, Is.False, "the way ends before its stones");
                    }

                    // Either the plain walk or the well's jump draws it, never both and never neither.
                    list.Clear();
                    WellLook.Approach(list, points, walk, VariantId.Water, a.Now / 1_000_000f, 13f);
                    bool jumping = a.Now > WellLook.JumpAtUs(walk);
                    Assert.That(jumpers.Any(j => j.Id == walk.Id), Is.EqualTo(jumping && a.Now - walk.Clear < RoundAnimator.WellSplashUs));
                    if (jumping)
                    {
                        Assert.That(list.Items.Count, Is.EqualTo(0), "from its jump on the well draws it");
                    }
                }

                foreach (WellJumper j in jumpers)
                {
                    (j.Age < 0f ? flew : under).Add(j.Id);
                }

                foreach (WellItem item in items.Where(i => i.Cut.HasValue && i.Piece == WellPiece.Walker))
                {
                    (float X, float Y, float R) cut = item.Cut!.Value;
                    Assert.That(cut.X, Is.InRange(look.Area.Left + (look.Area.Width * 0.2f), look.Area.Right - (look.Area.Width * 0.2f)), "into the water, not onto the stones");
                    Assert.That(cut.Y + cut.R, Is.InRange(look.Area.Top + (look.Area.Height * 0.3f), look.Area.Bottom - (look.Area.Height * 0.15f)));
                }
            }

            Assert.That(flew.Count, Is.EqualTo(Quota), "every one is seen jumping");
            Assert.That(under.Count, Is.EqualTo(Quota), "and going under");
        }

        // The layers both builds draw in: the well to its rim, the number, the jumps, Drop, the water's edge round him.
        private static int Rank(WellPiece piece) => piece switch
        {
            WellPiece.Count => 1,
            WellPiece.Walker or WellPiece.Spray or WellPiece.Bead => 2,
            WellPiece.Hero => 3,
            WellPiece.Lip => 4,
            _ => 0,
        };

        [Test]
        public void EveryMoment_IsStillPicturesInOneOrder_ScaledEvenly_AndTheFinishLeavesNothing()
        {
            WellLook look = Look(out RoundBoardLayout board);
            var items = new List<WellItem>();
            var seen = new HashSet<WellPiece>();
            for (int i = 0; i <= 400; i++)
            {
                float q = -1f + (i * 0.005f);
                bool closed = q < 0f;
                WellJumper[] jumpers =
                {
                    new WellJumper(i % 7, look.Area.CenterX - 30f, look.Area.Bottom + 9f, look.WalkerPixels, Math.Min(1f, (i % 100) / 50f), i % 100 < 50 ? -1f : ((i % 100) - 50) * 0.015f),
                    new WellJumper((i % 5) + 7, look.Area.CenterX + 24f, look.Area.Bottom + 9f, look.WalkerPixels, Math.Min(1f, (i % 70) / 40f), i % 70 < 40 ? -1f : ((i % 70) - 40) * 0.015f),
                };
                look.Items(closed ? 1 + (i % 9) : 0, closed ? i / 200f : 1f, closed ? -1f : q, (i % 40) * 0.01f, i * 0.05f, jumpers, items);
                for (int k = 0; k < items.Count; k++)
                {
                    WellItem item = items[k];
                    seen.Add(item.Piece);
                    Assert.That(k == 0 || Rank(items[k - 1].Piece) <= Rank(item.Piece), Is.True, "order of " + item.Piece);
                    Assert.That(item.Alpha, Is.InRange(0f, 1f));
                    Assert.That(item.Cut == null || item.Piece == WellPiece.Walker || item.Piece == WellPiece.Hero, Is.True);
                    if (Rank(item.Piece) != 1 && item.Piece != WellPiece.Walker && item.Piece != WellPiece.Hero)
                    {
                        (float w, float h) = look.RestOf(item.Piece);
                        Assert.That(item.Box.Width / w, Is.EqualTo(item.Box.Height / h).Within(1e-3f), item.Piece + " is one picture scaled");
                        Assert.That(item.Box.Width / w, Is.LessThanOrEqualTo(item.Piece == WellPiece.Ring ? 1.5f : 1.2f), item.Piece + " is never drawn far above its size");
                    }
                }

                Assert.That(items.Count, Is.LessThanOrEqualTo(48), "a small list");
            }

            Assert.That(seen.Count, Is.EqualTo(Enum.GetValues(typeof(WellPiece)).Length), "every piece plays");
            look.Items(0, 1f, 0.999f, 99f, 0f, Array.Empty<WellJumper>(), items);
            Assert.That(items.All(i => i.Alpha < 0.05f), Is.True, "nothing is left as the finish ends");
        }

        [TestCase(5, 5)]
        [TestCase(10, 7)]
        [TestCase(6, 10)]
        [TestCase(8, 8)]
        public void ThePictures_AreDeterministic_InsideTheirBoxes_AndFewBytes(int wide, int tall)
        {
            int w = wide + 22, h = tall + 14;
            var rows = new List<string>();
            var cells = new List<int>();
            for (int y = 0; y < h; y++)
            {
                char[] row = new string(y == 0 || y == h - 1 ? '#' : 'A', w).ToCharArray();
                row[0] = row[w - 1] = '#';
                for (int x = 11; x < 11 + wide && y >= 7 && y < 7 + tall; x++)
                {
                    row[x] = '.';
                    cells.Add((y * w) + x);
                }

                rows.Add(new string(row));
            }

            float cell = 1040f / w;
            RoundBoardLayout board = RoundBoardLayout.Fit(new Box(0f, 0f, 1080f, h * cell), w, h, rows, Array.Empty<int>(), null);
            WellLook look = WellLook.Of(board, new RoundWell(cells, 'D', 20), 0);
            long bytes = 0;
            foreach ((WellPiece piece, int count) in WellLook.Pictures)
            {
                (float rw, float rh) = look.RestOf(piece);
                int pw = UiRaster.Quantize(rw), ph = UiRaster.Quantize(rh);
                for (int i = 0; i < count; i++)
                {
                    (string key, Func<int, int, byte[]> render) = look.Picture(piece, i);
                    bytes += AssertWhole(key, render, pw, ph, oneThread: i == 0);
                }
            }

            Assert.That(bytes, Is.LessThan(6L * 1024 * 1024), "all of a well's pictures together");
        }

        /// <summary>A look's still picture: it shows something, nothing of it is cut at an edge, and a worker's one thread makes the same bytes. Returns how many.</summary>
        internal static long AssertWhole(string key, Func<int, int, byte[]> render, int pw, int ph, bool oneThread = true)
        {
            byte[] rgba = render(pw, ph);
            Assert.That(rgba.Length, Is.EqualTo(pw * ph * 4));
            Assert.That(rgba.Where((_, k) => k % 4 == 3).Any(alpha => alpha > 0), Is.True, key + " shows something");
            if (oneThread)
            {
                Assert.That(UiRaster.OnOneThread(() => render(pw, ph)), Is.EqualTo(rgba), key + " is the same on a worker's one thread");
            }

            for (int x = 0; x < pw; x++)
            {
                Assert.That(rgba[(x * 4) + 3], Is.LessThan(40), key + " is cut at its top");
                Assert.That(rgba[((((ph - 1) * pw) + x) * 4) + 3], Is.LessThan(40), key + " is cut at its bottom");
            }

            for (int y = 0; y < ph; y++)
            {
                Assert.That(rgba[(y * pw * 4) + 3], Is.LessThan(40), key + " is cut at its left");
                Assert.That(rgba[(((y * pw) + pw - 1) * 4) + 3], Is.LessThan(40), key + " is cut at its right");
            }

            return rgba.Length;
        }

        [Test]
        public void OnlyTheWater_TakesTheColour_SoTwoWellsOfOneSizeShareTheirStones()
        {
            WellLook blue = Look(out _, 'D'), red = Look(out _, 'R');
            foreach (WellPiece piece in new[] { WellPiece.Slab, WellPiece.Shade, WellPiece.Hole, WellPiece.Rim, WellPiece.Stone })
            {
                Assert.That(blue.Picture(piece).Key, Is.EqualTo(red.Picture(piece).Key));
            }

            foreach (WellPiece piece in new[] { WellPiece.Water, WellPiece.Ring, WellPiece.Ripple, WellPiece.Spray, WellPiece.Bead, WellPiece.Lip })
            {
                Assert.That(blue.Picture(piece).Key, Is.Not.EqualTo(red.Picture(piece).Key));
            }

            Assert.That(WellLook.Pictures.Select(p => p.Piece), Is.EquivalentTo(Enum.GetValues(typeof(WellPiece)).Cast<WellPiece>().Except(new[] { WellPiece.Count, WellPiece.Walker, WellPiece.Hero })), "every picture is asked for ahead");
            Assert.That(WellLook.Resting, Is.SubsetOf(WellLook.Pictures.Select(p => p.Piece)));
        }

        [Test]
        public void TheCardsWell_CountsToZero_ItsBloomlingsJumpIn_AndItsPlaceIsFreeForAMoment()
        {
            var area = new Box(100f, 50f, 700f, 260f);
            RoundIntroWell card = RoundIntroWell.In(area);
            var items = new List<WellItem>();
            int last = RoundIntroWell.Count, walkers = 0;
            bool hero = false, free = false;
            for (float t = 0f; t < RoundIntroWell.LoopSeconds; t += 1f / 30f)
            {
                card.Items(t, items);
                int left = RoundIntroWell.Count - RoundIntroWell.Fallen(t);
                Assert.That(left, Is.InRange(0, last));
                last = left;
                foreach (WellItem item in items.Where(i => i.Piece == WellPiece.Count && t < RoundIntroWell.OpenAt))
                {
                    Assert.That(item.Index, Is.EqualTo(left));
                }

                foreach (WellItem item in items.Where(i => i.Piece == WellPiece.Walker && i.Cut == null))
                {
                    walkers++;
                    Assert.That(item.Box.Left > area.Left && item.Box.Right < area.Right && item.Box.Top > area.Top - 1f && item.Box.Bottom < area.Bottom + 1f, Is.True, "inside the picture");
                }

                hero |= items.Any(i => i.Piece == WellPiece.Hero);
                free |= t > RoundIntroWell.OpenAt && items.Count == 0;
            }

            Assert.That(last, Is.EqualTo(0));
            Assert.That(walkers, Is.GreaterThan(30));
            Assert.That(hero && free, Is.True);
            card.Items(0.2f, items);
            int first = items.Count;
            card.Items(0.2f + RoundIntroWell.LoopSeconds, items);
            Assert.That(items.Count, Is.EqualTo(first), "it begins again");
        }
    }
}
