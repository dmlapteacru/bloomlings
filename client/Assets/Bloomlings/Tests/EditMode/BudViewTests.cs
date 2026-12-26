using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Bloomlings.Client.Art;
using Bloomlings.Client.Gameplay.Board;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Rounds;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The engine-free half of the Unity client's closed bud (spec 006 FR-072, <see cref="BudView"/>): pictures made ahead by
    /// workers and uploaded on the main thread without ever waiting (<see cref="PicturesAhead{T}"/>), the opening's frames asked
    /// for near the count, shown newest made first and let go as they pass (<see cref="BudFrames{T}"/>), and the kit's moments
    /// both builds share.
    /// </summary>
    public class BudViewTests
    {
        private sealed class Loaded
        {
            public string Key = string.Empty;
            public byte[] Rows = Array.Empty<byte>();
        }

        private sealed class Stock
        {
            public readonly List<string> Loads = new List<string>();
            public readonly List<string> Unloads = new List<string>();
            public readonly PicturesAhead<Loaded> Pictures;

            public Stock(int workers = 0)
            {
                Pictures = new PicturesAhead<Loaded>(
                    (key, w, h, rows) =>
                    {
                        Loads.Add(key);
                        return new Loaded { Key = key, Rows = rows };
                    },
                    loaded => Unloads.Add(loaded.Key),
                    workers);
            }
        }

        private static byte[] Flat(int w, int h, byte v) => Enumerable.Repeat(v, w * h * 4).ToArray();

        private static RoundLevel Toy(int count)
        {
            string[] top =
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
            var cells = new List<int>();
            for (int y = 4; y <= 5; y++)
            {
                for (int x = 3; x <= 7; x++)
                {
                    cells.Add((y * 11) + x);
                }
            }

            return new RoundLevel(1, 11, 9, top.Reverse().ToArray(), new[] { new RoundPod('A', 18), new RoundPod('B', 7), new RoundPod('G', 10) },
                new IReadOnlyList<int>[] { new[] { 0 }, new[] { 1 }, new[] { 2 } }, new[] { 5 }, buds: new[] { new RoundBud(cells, count) });
        }

        // A small screen, so a test that renders frames stays quick.
        private static BudLook Look(int count = 5)
        {
            RoundLevel level = Toy(count);
            return BudLook.For(RoundBoardLayout.Fit(new Box(0f, 0f, 90f, 80f), level), level).Single();
        }

        [Test]
        public void APicture_IsMadeByTheWorker_AndUploadedOnlyWhenAskedFor()
        {
            var stock = new Stock();
            byte[] picture = { 1, 2, 3, 255, 4, 5, 6, 255 };
            string id = stock.Pictures.Hold("a", 1, 2, (w, h) => picture);
            Assert.That(stock.Pictures.Ready(id), Is.False);
            Assert.That(stock.Pictures.Waiting(id), Is.True);
            Assert.That(stock.Pictures.Get(id), Is.Null, "never waited for");
            Assert.That(stock.Pictures.MakeNext(), Is.True);
            Assert.That(stock.Pictures.Ready(id), Is.True);
            Assert.That(stock.Loads, Is.Empty, "the worker does not touch the engine");
            Loaded got = stock.Pictures.Get(id)!;
            Assert.That(got.Rows, Is.EqualTo(PicturePixels.ForTexture(picture, 1, 2)), "ready for the texture");
            Assert.That(stock.Pictures.Get(id), Is.SameAs(got), "uploaded once");
            Assert.That(stock.Pictures.LoadedBytes, Is.EqualTo(8));
            Assert.That(stock.Pictures.MakeNext(), Is.False);
        }

        [Test]
        public void APicture_GoesWithItsLastHolder_AndOneLetGoBeforeItsTurnIsNeverMade()
        {
            var stock = new Stock();
            int made = 0;
            Func<int, int, byte[]> render = (w, h) =>
            {
                made++;
                return Flat(w, h, 9);
            };
            string a = stock.Pictures.Hold("a", 8, 8, render);
            Assert.That(stock.Pictures.Hold("a", 8, 8, render), Is.EqualTo(a), "two buds of one size share it");
            string b = stock.Pictures.Hold("b", 8, 8, render);
            Assert.That(stock.Pictures.Hold("a", 16, 8, render), Is.Not.EqualTo(a), "another size is another picture");
            stock.Pictures.Release(b);
            while (stock.Pictures.MakeNext())
            {
            }

            Assert.That(made, Is.EqualTo(2), "b was let go before its turn");
            Assert.That(stock.Pictures.Pump(1), Is.EqualTo(1));
            Assert.That(stock.Pictures.Pump(5), Is.EqualTo(1), "what is left");
            Assert.That(stock.Loads.First(), Is.EqualTo(a), "in the order asked");
            stock.Pictures.Release(a);
            Assert.That(stock.Unloads, Is.Empty, "still held once");
            stock.Pictures.Release(a);
            Assert.That(stock.Unloads, Is.EqualTo(new[] { a }));
            Assert.That(stock.Pictures.Get(a), Is.Null);
            stock.Pictures.Dispose();
            Assert.That(stock.Unloads.Count, Is.EqualTo(2), "the owner's end lets the rest go");
            Assert.That(stock.Pictures.Count, Is.EqualTo(0));
        }

        [Test]
        public void Workers_MakeEverything_OffTheCallersThread_AndWaitGivesOneNow()
        {
            var stock = new Stock(2);
            int caller = Thread.CurrentThread.ManagedThreadId;
            var threads = new System.Collections.Concurrent.ConcurrentBag<int>();
            var ids = new List<string>();
            for (int i = 0; i < 24; i++)
            {
                byte v = (byte)(i + 1);
                ids.Add(stock.Pictures.Hold("p" + i, 16, 16, (w, h) =>
                {
                    threads.Add(Thread.CurrentThread.ManagedThreadId);
                    return Flat(w, h, v);
                }));
            }

            Assert.That(SpinWait.SpinUntil(() => ids.All(stock.Pictures.Ready), 30_000), Is.True, "the workers made them all");
            Assert.That(threads, Has.No.Member(caller));
            for (int i = 0; i < ids.Count; i++)
            {
                Assert.That(stock.Pictures.Get(ids[i])!.Rows[0], Is.EqualTo((byte)(i + 1)));
            }

            // Workers that ran out of work take it up again, and Wait gives a picture whoever makes it.
            string late = stock.Pictures.Hold("late", 8, 8, (w, h) => Flat(w, h, 77));
            Assert.That(stock.Pictures.Wait(late)!.Rows[0], Is.EqualTo(77));
            stock.Pictures.Dispose();
        }

        [Test]
        public void ARenderThatFails_LeavesItsPictureOut_AndTheOthersGoOn()
        {
            var stock = new Stock();
            string bad = stock.Pictures.Hold("bad", 8, 8, (w, h) => throw new InvalidOperationException("no picture"));
            string good = stock.Pictures.Hold("good", 8, 8, (w, h) => Flat(w, h, 3));
            Assert.That(stock.Pictures.MakeNext() && stock.Pictures.MakeNext(), Is.True);
            Assert.That(stock.Pictures.Ready(bad), Is.False);
            Assert.That(stock.Pictures.Wait(bad), Is.Null);
            Assert.That(stock.Pictures.Get(good), Is.Not.Null);
        }

        [Test]
        public void TheOpeningsFrames_AreAskedForAhead_ShownNewestMadeFirst_AndLetGoAsTheyPass()
        {
            BudLook look = Look();
            var stock = new Stock();
            var frames = new BudFrames<Loaded>(look, stock.Pictures);
            frames.Ask();
            frames.Ask();
            Assert.That(stock.Pictures.Count, Is.EqualTo(look.Frames), "the whole opening, once");
            float step = 1f / look.FrameRate;
            Assert.That(frames.Show(0f), Is.EqualTo(-1), "none made yet: the closed bud stands in");
            Assert.That(frames.Picture(-1), Is.Null);

            // Four made; the opening has reached frame 6: the newest made is shown, those before it and the unbegun ones go.
            for (int i = 0; i < 4; i++)
            {
                stock.Pictures.MakeNext();
            }

            Assert.That(frames.Show(6.5f * step), Is.EqualTo(3));
            Assert.That(frames.Picture(3), Is.Not.Null);
            Assert.That(stock.Pictures.Count, Is.EqualTo(look.Frames - 6 + 1), "frame 3 and those from the due one on");
            Assert.That(frames.Show(6.6f * step), Is.EqualTo(3), "it stands until a newer one is made");
            stock.Pictures.MakeNext();
            Assert.That(frames.Show(7.5f * step), Is.EqualTo(6), "the worker went on with the due one, not with those missed");
            Assert.That(stock.Pictures.LoadedBytes, Is.EqualTo(0), "frame 3's texture is gone");
            Assert.That(stock.Unloads.Count, Is.EqualTo(1));

            // A restart in mid-opening, and the bud near its count again: what was let go is asked for again.
            frames.Ask();
            Assert.That(stock.Pictures.Count, Is.EqualTo(look.Frames));
            frames.Release();
            Assert.That(stock.Pictures.Count, Is.EqualTo(0));
        }

        [Test]
        public void ABurstThatOpensAFarBud_AsksForItsFramesFromTheDueOne_AndACardsLoopKeepsThem()
        {
            BudLook look = Look(30);
            var stock = new Stock();
            var frames = new BudFrames<Loaded>(look, stock.Pictures);
            float since = 5.5f / look.FrameRate;
            Assert.That(frames.Show(since), Is.EqualTo(-1));
            Assert.That(stock.Pictures.Count, Is.EqualTo(look.Frames - 5));
            Assert.That(frames.Show(BudLook.EmptyFrom * BudLook.Seconds), Is.EqualTo(-1), "nothing is left to draw");
            frames.Release();
            Assert.That(stock.Pictures.Count, Is.EqualTo(0));

            var loop = new BudFrames<Loaded>(look, stock.Pictures, loops: true);
            loop.Ask();
            stock.Pictures.MakeNext();
            Assert.That(loop.Show(since), Is.EqualTo(0));
            loop.Release();
            Assert.That(stock.Pictures.Count, Is.EqualTo(look.Frames), "the next turn finds them made");
            stock.Pictures.Dispose();
        }

        [Test]
        public void TheFrames_AreTheKitsPictures_ByteForByte()
        {
            BudLook look = Look();
            var stock = new Stock();
            var frames = new BudFrames<Loaded>(look, stock.Pictures);
            frames.Ask();
            stock.Pictures.MakeNext();
            Assert.That(frames.Show(0f), Is.EqualTo(0));
            (Box box, string _, Func<int, int, byte[]> render) = look.OpenFrame(0);
            int w = UiRaster.Quantize(box.Width), h = UiRaster.Quantize(box.Height);
            Assert.That(frames.Picture(0)!.Rows, Is.EqualTo(PicturePixels.ForTexture(render(w, h), w, h)));
            Assert.That(UiRaster.OnOneThread(() => render(w, h)), Is.EqualTo(render(w, h)), "the same on a worker's one thread");
            stock.Pictures.Dispose();
        }

        [Test]
        public void ASparksTail_TurnedAboutItsMiddle_LiesWhereTheKitTurnsItAboutItsHead()
        {
            BudLook look = Look();
            Box rest = look.SparkTailBox;
            foreach ((float dx, float dy, float r) in new[] { (30f, 0f, 5f), (12f, -25f, 4.2f), (-18f, 9f, 3.9f) })
            {
                var head = new VPoint(200f, 300f);
                var end = new VPoint(head.X - dx, head.Y - dy);
                (Box box, float degrees) = look.SparkTail(head, r, end)!.Value;

                // The playtest's: turned clockwise and stretched about the head.
                double length = Math.Sqrt((dx * dx) + (dy * dy));
                double turn = Math.Atan2(dy, dx);
                foreach ((float u, float v) in new[] { (0f, 0f), (1f, 0f), (0f, 1f), (1f, 1f) })
                {
                    double x = (rest.Left + (u * rest.Width)) * length / look.SparkTailLength;
                    double y = (rest.Top + (v * rest.Height)) * r / look.SparkRadius;
                    double kitX = head.X + (x * Math.Cos(turn)) - (y * Math.Sin(turn));
                    double kitY = head.Y + (x * Math.Sin(turn)) + (y * Math.Cos(turn));
                    double bx = (u - 0.5) * box.Width, by = (v - 0.5) * box.Height, a = degrees * Math.PI / 180.0;
                    Assert.That(box.CenterX + (bx * Math.Cos(a)) - (by * Math.Sin(a)), Is.EqualTo(kitX).Within(0.05));
                    Assert.That(box.CenterY + (bx * Math.Sin(a)) + (by * Math.Cos(a)), Is.EqualTo(kitY).Within(0.05));
                }
            }

            Assert.That(look.SparkTail(new VPoint(1f, 1f), 4f, new VPoint(1f, 1.2f)), Is.Null, "a spark that has only just left has no tail");
        }

        [Test]
        public void TheSparks_AreTheCubesClearedInTheLastMoment_AndTheStandInFadesOnceThePetalsWouldFly()
        {
            var play = new RoundPlay(Toy(20));
            RoundAnimator a = play.Animator;
            RoundBoardLayout board = RoundBoardLayout.Fit(new Box(0f, 0f, 1000f, 900f), play.Level);
            var sparks = new List<(Box From, float Since, Rgba Color)>();
            BudLook.Sparks(a, board, sparks);
            Assert.That(sparks, Is.Empty);
            Assert.That(BudLook.SinceCount(a), Is.GreaterThan(10f), "nothing counted yet");
            play.Commit(RoundAction.Tap(1));
            int most = 0;
            for (int k = 0; k < 2000 && (play.Timeline.Pending || a.Busy); k++)
            {
                play.Advance(1.0 / 60.0, 1);
                BudLook.Sparks(a, board, sparks);
                most = Math.Max(most, sparks.Count);
                Assert.That(sparks.All(s => s.Since >= 0f && s.Since <= BudLook.SparkSeconds && s.Color.Equals(RoundLook.ColorOf(RoundMaterial.IndexOf('B')))), Is.True);
                if (sparks.Count > 0)
                {
                    Assert.That(BudLook.SinceCount(a), Is.EqualTo(sparks.Min(s => s.Since)).Within(0.001f));
                }
            }

            Assert.That(most, Is.GreaterThan(0));
            Assert.That(BudLook.StandInAlpha(0f), Is.EqualTo(1f));
            Assert.That(BudLook.StandInAlpha(0.8f), Is.InRange(0.1f, 0.9f));
            Assert.That(BudLook.StandInAlpha(BudLook.EmptyFrom), Is.EqualTo(0f));
        }
    }
}
