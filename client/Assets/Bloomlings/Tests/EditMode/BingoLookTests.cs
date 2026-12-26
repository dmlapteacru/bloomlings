using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Summer Bingo's page (<see cref="BingoLook"/>): everything in its place on every phone, a win's show without a jump or a halt and in its order, the rewards hanging long enough to be read,
    /// the avatars clear of the sign and the rewards; its pencil drawings; its pictures' records.
    /// </summary>
    public sealed class BingoLookTests
    {
        private const float Step = 1f / 120f;

        private static readonly (float Width, float Height, Insets Insets)[] Phones =
        {
            (1080f, 2340f, new Insets(110f, 63f)), (1080f, 1920f, new Insets(63f, 0f)), (1080f, 2520f, new Insets(120f, 70f)), (1440f, 3200f, new Insets(140f, 80f)), (1536f, 2048f, new Insets(48f, 32f)),
        };

        private static IEnumerable<(string On, BingoRegions Page)> Pages() => Phones.Select(f => (f.Width + "x" + f.Height,
            BingoLook.Page(new Box(0f, 0f, f.Width, f.Height), ScreenLayout.SafeArea(f.Width, f.Height, f.Insets), DesignTokens.ScaleFor(f.Width, f.Height))));

        [Test]
        public void ThePage_KeepsItsThingsApart_InTheSafeArea()
        {
            foreach ((string on, BingoRegions r) in Pages())
            {
                Box[] rows = { r.Sign, r.Timer, r.Tabs[0], r.Name, r.Cells[0], r.Cells[4], r.Cells[8], r.Cells[12], r.Prizes[4], r.Bar, r.Play };
                for (int i = 1; i < rows.Length; i++)
                {
                    // The timer hangs from the sign, as every page's does; nothing else touches what is over it.
                    Assert.That(rows[i].Top, Is.GreaterThanOrEqualTo(rows[i - 1].Bottom - (i == 1 ? 8f * r.Unit : 0.5f)), $"row {i} on {on}");
                }

                foreach (Box box in new[] { r.Info, r.Close, r.Sign, r.Timer, r.Grand, r.Card, r.Name, r.Play, r.Test, r.Words, r.Big, r.Marks, r.Start }.Concat(r.Tabs))
                {
                    Assert.That(box.Within(r.Safe), Is.True, $"{box.Left:0},{box.Top:0} {box.Width:0}x{box.Height:0} in the safe area on {on}");
                }

                Box[] things = r.Cells.Concat(r.Prizes).Append(r.Bar).ToArray();
                for (int i = 0; i < things.Length; i++)
                {
                    Assert.That(things[i].Within(r.Card), Is.True, $"thing {i} on the card on {on}");
                    Assert.That(things.Skip(i + 1).Any(other => things[i].Left < other.Right && other.Left < things[i].Right && things[i].Top < other.Bottom && other.Top < things[i].Bottom), Is.False, $"thing {i} clear of the others on {on}");
                }

                Assert.That(r.Card.Bottom, Is.LessThan(r.Play.Top), "the card clear of the button on " + on);
                Assert.That(r.Test.Right, Is.LessThan(r.Play.Left), "the test button beside it on " + on);
                Assert.That(r.Cells[0].Width, Is.GreaterThan(0.105f * r.Screen.Width), "a picture is big enough to be told on " + on);
                Assert.That(r.Words.Top, Is.GreaterThan(r.Name.Bottom), "\"Solved!\" under the card's name on " + on);
                Assert.That(r.Prizes[0].Width, Is.GreaterThan(0.07f * r.Screen.Width), "a prize too on " + on);
            }
        }

        [Test]
        public void APicture_KeepsItsShape_InItsTile()
        {
            var tile = new Box(10f, 20f, 110f, 120f);
            Box wide = BingoLook.Picture(tile, 40, 20), tall = BingoLook.Picture(tile, 20, 40);
            Assert.That((wide.Width, wide.Height), Is.EqualTo((80f, 40f)));
            Assert.That((tall.Width, tall.Height), Is.EqualTo((40f, 80f)));
            Assert.That((wide.CenterX, wide.CenterY), Is.EqualTo((tile.CenterX, tile.CenterY)));
            Assert.That(new[] { 676, 1000, 1001, 1700, 1701, 2704 }.Select(BingoLook.Length), Is.EqualTo(new[]
            {
                BingoLength.Short, BingoLength.Short, BingoLength.Medium, BingoLength.Medium, BingoLength.Long, BingoLength.Long,
            }));
        }

        [Test]
        public void AWinsShow_GoesInItsOrder()
        {
            Assert.That(BingoLook.ColourAt + BingoLook.ColourFor, Is.LessThan(BingoLook.FlyAt), "coloured before it leaves, and looked at");
            Assert.That(BingoLook.FlyAt - BingoLook.ColourAt - BingoLook.ColourFor, Is.GreaterThanOrEqualTo(0.35f));
            Assert.That(BingoLook.SweepAt, Is.GreaterThan(BingoLook.Land));
            Assert.That(BingoLook.PrizeAt, Is.InRange(BingoLook.SweepAt, BingoLook.SweepAt + BingoLook.SweepFor), "the prize leaves as the light gets to it");
            Assert.That(BingoLook.HangFor, Is.GreaterThanOrEqualTo(0.7f), "long enough to be read");
            Assert.That(BingoLook.ChestAt, Is.GreaterThanOrEqualTo(BingoLook.CheckAt), "the card's chest after its lines' prizes");
            Assert.That(BingoLook.NextAt, Is.GreaterThan(BingoLook.ChestAt + BingoLook.ChestStays));
            Assert.That(BingoLook.ShownBy(0, false), Is.LessThan(BingoLook.ShownBy(1, false)));
            Assert.That(BingoLook.ShownBy(2, false), Is.LessThan(BingoLook.ShownBy(2, true)));
            Assert.That(BingoLook.FreeAt(false), Is.LessThan(BingoLook.ShownBy(0, false) + 0.01f), "a player in a hurry goes on once the picture is in its cell");
            Assert.That(BingoLook.HopAt(BingoPlan.Side), Is.LessThanOrEqualTo(BingoLook.PrizeAt), "the last picture has hopped as the prize leaves");
            Assert.That(BingoLook.PickAt, Is.LessThan(BingoLook.CollectAt));
        }

        [Test]
        public void NothingJumps_AndNothingHalts()
        {
            Smooth("the colours", BingoLook.Coloured, 0f, 3f, 0.03f);
            Smooth("the picture on its way", BingoLook.InFront, 0f, 3f, 0.04f);
            Smooth("the knock", BingoLook.Knock, BingoLook.Land - 0.1f, BingoLook.Land + 1f, 0.03f);
            Smooth("a hop", t => BingoLook.Hop(t, 2f), BingoLook.SweepAt, BingoLook.SweepAt + 1f, 0.02f);
            Smooth("the page's way back", BingoLook.Rise, 0f, 1f, 0.05f);
            Smooth("the show's end", BingoLook.Fade, 0f, 1f, 0.05f);
            Assert.That((BingoLook.Rise(0f), BingoLook.Rise(1f), BingoLook.Fade(0f), BingoLook.Fade(1f)), Is.EqualTo((1f, 0f, 1f, 0f)));
            Smooth("the check", BingoLook.Check, BingoLook.CheckAt - 0.1f, BingoLook.CheckAt + 1f, 0.15f);
            Assert.That(BingoLook.Knock(BingoLook.Land - 0.01f), Is.EqualTo(1f));
            Assert.That(BingoLook.Knock(BingoLook.Land + BingoLook.KnockFor), Is.EqualTo(1f).Within(1e-3f));
            foreach ((string on, BingoRegions r) in Pages())
            {
                for (int count = 1; count <= 2; count++)
                {
                    for (int i = 0; i < count; i++)
                    {
                        BingoPose At(float t) => BingoLook.Prize(t, i, count, r.Prizes[i * 5], r.Card, r.Screen.Top);
                        float from = BingoLook.PrizeAt + (0.08f * i) + Step, to = BingoLook.PrizeGone + (0.08f * i) - Step, still = 0f;
                        for (float t = from; t + Step < to; t += Step)
                        {
                            BingoPose a = At(t), b = At(t + Step);
                            float moved = (Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y)) / r.Unit;
                            Assert.That(moved, Is.LessThan(60f), $"prize {i} at {t:0.00} on {on}");
                            still = moved < 0.002f && Math.Abs(a.Scale - b.Scale) < 1e-5f ? still + Step : 0f;
                            Assert.That(still, Is.LessThan(0.03f), $"prize {i} stands still at {t:0.00} on {on}");
                        }

                        BingoPose hangs = At(from + BingoLook.OutFor + (0.5f * BingoLook.HangFor));
                        float half = 0.5f * hangs.Scale * r.Prizes[i * 5].Width;
                        Assert.That(new Box(hangs.X - half, hangs.Y - half, hangs.X + half, hangs.Y + half).Within(r.Card), Is.True, $"prize {i} of {count} hangs over the card on {on}");
                        Assert.That(At(to).Y + half, Is.LessThan(r.Screen.Top + (0.1f * r.Screen.Height)), "it goes off the page's top");
                    }

                    if (count == 2)
                    {
                        BingoPose one = BingoLook.Prize(BingoLook.PrizeAt + 0.7f, 0, 2, r.Prizes[0], r.Card, 0f), two = BingoLook.Prize(BingoLook.PrizeAt + 0.78f, 1, 2, r.Prizes[5], r.Card, 0f);
                        Assert.That(two.X - one.X, Is.GreaterThan(one.Scale * r.Prizes[0].Width), "two prizes beside each other on " + on);
                    }
                }
            }
        }

        [Test]
        public void ACardsBar_StandsInItsMiddle_ItsCountInTheMiddleOfWhatShows()
        {
            foreach ((string on, BingoRegions r) in Pages())
            {
                Box chest = BingoLook.CardChest(r.Bar);
                Assert.That((r.Bar.Left + chest.Right) / 2f, Is.EqualTo(r.Card.CenterX).Within(1f), "the bar and its chest in the card's middle on " + on);
                Assert.That(chest.Right - r.Bar.Left, Is.LessThan(0.78f * r.Card.Width), "shorter than the card on " + on);
                Assert.That(chest.Top + (0.06f * chest.Height), Is.GreaterThan(r.Prizes[7].Bottom - 0.5f), "the chest under the last column's prize, clear of it, on " + on);
                Assert.That(chest.Within(r.Card), Is.True, "on the card on " + on);
                var channel = new Box(r.Bar.Left, r.Bar.Top, chest.CenterX, r.Bar.Bottom);
                Box well = channel.Inset(4f);
                float shows = chest.CenterX - (0.5f * ChestOpening.BarShare * chest.Width), before = well.Left;
                Assert.That(BingoLook.CardBar(channel, well, chest, 0f).End, Is.EqualTo(well.Left), "nothing won, no fill");
                Assert.That(BingoLook.CardBar(channel, well, chest, 8f).End, Is.EqualTo((well.Left + shows) / 2f).Within(0.5f), "half won, half of what shows on " + on);
                Assert.That(BingoLook.CardBar(channel, well, chest, 16f).End, Is.EqualTo(well.Right).Within(0.5f), "all won: on under the chest");
                Assert.That(BingoLook.CardBar(channel, well, chest, 5f).Middle, Is.EqualTo((channel.Left + shows) / 2f).Within(0.5f));
                for (float won = 0f; won <= 16f; won += 0.05f)
                {
                    float end = BingoLook.CardBar(channel, well, chest, won).End;
                    Assert.That(end, Is.InRange(before - 0.01f, before + (0.05f * (well.Right - well.Left))), "it only grows, without a jump, at " + won);
                    before = end;
                }
            }
        }

        [Test]
        public void TheDraw_SlowsDown_AlwaysHasAPictureLit_AndIsShort()
        {
            foreach (int steps in new[] { 1, BingoLook.DrawSteps })
            {
                float gap = 0f;
                for (int i = 1; i < steps; i++)
                {
                    float next = BingoLook.DrawAt(i, steps) - BingoLook.DrawAt(i - 1, steps);
                    Assert.That(next, Is.GreaterThan(gap), "slower and slower");
                    gap = next;
                }

                float ends = BingoLook.DrawEnds(steps);
                Assert.That(ends, Is.InRange(0.7f, 2.3f), "a short one");
                for (float t = BingoLook.DrawAt(0, steps) + 0.05f; t < ends; t += Step)
                {
                    float most = Enumerable.Range(0, steps).Max(i => BingoLook.Lit(t, i, steps));
                    Assert.That(most, Is.GreaterThan(0.45f), $"something is lit at {t:0.00} of {steps}");
                }

                Assert.That(BingoLook.Lit(ends, steps - 1, steps), Is.EqualTo(1f), "the chosen one stays lit");
                Smooth("the flashes", t => BingoLook.Flash(t, steps), 0f, ends + 0.2f, 0.11f);
                int peaks = 0;
                for (float t = Step; t < ends; t += Step)
                {
                    peaks += BingoLook.Flash(t, steps) > 0.98f && BingoLook.Flash(t, steps) >= BingoLook.Flash(t - Step, steps) && BingoLook.Flash(t, steps) > BingoLook.Flash(t + Step, steps) ? 1 : 0;
                }

                Assert.That(peaks, Is.EqualTo(2), "it flashes twice");
                Assert.That(BingoLook.Flash(ends, steps), Is.EqualTo(0f).Within(1e-3f));
            }
        }

        [Test]
        public void ATappedPicture_ComesForward_AndGoesBackFromWhereverItIs()
        {
            Smooth("forward", t => BingoLook.Forward(t, -1f), 0f, 1f, 0.10f);
            Assert.That(BingoLook.Forward(0f, -1f), Is.EqualTo(0f));
            Assert.That(BingoLook.Forward(BingoLook.ForwardFor, -1f), Is.EqualTo(1f));
            foreach (float let in new[] { 0.05f, 0.15f, 0.6f })
            {
                float held = BingoLook.Forward(let, -1f);
                Assert.That(BingoLook.Forward(let, 0f), Is.EqualTo(held).Within(1e-4f), "no jump as it is let go");
                Assert.That(BingoLook.Forward(let + BingoLook.BackFor, BingoLook.BackFor), Is.EqualTo(0f).Within(1e-4f));
                Smooth("back from " + let, c => BingoLook.Forward(let + c, c), 0f, 0.5f, 0.10f);
            }

            var cell = new Box(0f, 0f, 100f, 100f);
            var big = new Box(200f, 300f, 800f, 900f);
            Assert.That(BingoLook.Between(cell, big, 0f).Width, Is.EqualTo(100f));
            Assert.That(BingoLook.Between(cell, big, 1f).Width, Is.EqualTo(600f));
        }

        [Test]
        public void AnotherCard_ComesInWithoutAGap()
        {
            foreach (bool forward in new[] { true, false })
            {
                (float going, float coming) = BingoLook.Slide(0f, forward);
                Assert.That((going, coming), Is.EqualTo((0f, forward ? 1f : -1f)));
                (going, coming) = BingoLook.Slide(BingoLook.SlideFor, forward);
                Assert.That((going, coming), Is.EqualTo((forward ? -1f : 1f, 0f)));
                for (float t = 0f; t < BingoLook.SlideFor; t += Step)
                {
                    (going, coming) = BingoLook.Slide(t, forward);
                    Assert.That(Math.Abs(coming - going), Is.EqualTo(1f).Within(1e-4f), "side by side all the way");
                }
            }
        }

        [Test]
        public void TheAvatars_AreClearOfTheSignTheRewardsAndTheChest()
        {
            foreach ((string on, BingoRegions r) in Pages())
            {
                float u = r.Unit;
                ChestOpeningLayout l = ChestOpening.Layout(r.Screen, r.Safe, r.Grand, ChestOpening.SignPlace(new Box(r.Sign.Left, r.Sign.Top, r.Sign.Right, r.Info.Bottom - (8f * u)), u), u, r.Safe.Bottom);
                float rewards = l.RewardY - (0.5f * ChestOpening.IconSize * 0.72f * l.V), chest = 0.5f * ChestOpening.ChestWidth * l.V;
                Box a = BingoLook.Avatar(r.Safe, l, u, 0, 2), b = BingoLook.Avatar(r.Safe, l, u, 1, 2);
                Assert.That(a.Top, Is.GreaterThan(l.Sign.Bottom - (6f * u)), "under the sign on " + on);
                Assert.That(a.Bottom < rewards + 1f || (a.Right < l.X - chest && b.Left > l.X + chest), Is.True, "over the rewards or at the chest's sides on " + on);
                Assert.That(a.Within(r.Safe) && b.Within(r.Safe) && a.Bottom < l.Ground, Is.True, "in the safe area, over the treasure on " + on);
                Assert.That(b.Left - a.Right, Is.GreaterThan(0.2f * a.Width), "apart on " + on);
                Assert.That(a.Width, Is.GreaterThan(0.10f * r.Safe.Width), "big enough to tap on " + on);
            }
        }

        [Test]
        public void APencilDrawing_HasNoColourOfItsPicture_AndKeepsItsLightAndDark()
        {
            string[] rows = { "ab", "b." };
            Rgba dark = new Rgba(120, 20, 40), light = new Rgba(250, 220, 90);
            Rgba? Of(char c) => c == 'a' ? dark : c == 'b' ? light : (Rgba?)null;
            Rgba paper = DesignTokens.Colors.BingoPaper;
            byte[] colour = UiRaster.CubePicture(64, 64, rows, Of, false, paper), pale = UiRaster.CubePicture(64, 64, rows, Of, true, paper);
            (int R, int G, int B, int A) Pixel(byte[] rgba, int x, int y) => (rgba[4 * ((y * 64) + x)], rgba[(4 * ((y * 64) + x)) + 1], rgba[(4 * ((y * 64) + x)) + 2], rgba[(4 * ((y * 64) + x)) + 3]);
            (int R, int G, int B, int A) a = Pixel(colour, 16, 14), pa = Pixel(pale, 16, 14), pb = Pixel(pale, 48, 14);
            Assert.That(a.R - a.B, Is.GreaterThan(50), "the picture's own colour");
            Assert.That(Math.Abs((pa.R - pa.B) - (pb.R - pb.B)), Is.LessThan(30), "one tint for all of the drawing");
            Assert.That(pb.R + pb.G + pb.B, Is.GreaterThan(pa.R + pa.G + pa.B + 60), "light stays lighter than dark");
            Assert.That(pa.A, Is.EqualTo(255));
        }

        [Test]
        public void ThePictures_AreThereWithTheirRecords()
        {
            string decor = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor"), record = File.ReadAllText(Path.Combine(decor, "SOURCE.md"));
            foreach (string file in new[] { OwnerPictures.BingoThings + ".png", "summerbingo-beach.jpg", "summerbingo-meadow.jpg", "bubble-summer-fest.png" })
            {
                Assert.That(File.Exists(Path.Combine(decor, "Resources", "Decor", file)), Is.True, file);
                Assert.That(record, Does.Contain(file), file + " has its record");
            }
        }

        private static void Smooth(string what, Func<float, float> f, float from, float to, float most)
        {
            for (float s = from; s < to; s += Step)
            {
                Assert.That(Math.Abs(f(s + Step) - f(s)), Is.LessThan(most), $"{what} at {s:0.000}");
            }
        }
    }
}
