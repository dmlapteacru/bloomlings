using System;
using System.Collections.Generic;
using System.Threading;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Check
{
    internal static class PictureWorkChecks
    {
        public static IEnumerable<string> Run()
        {
            var failures = new List<string>();
            void Expect(bool condition, string message) { if (!condition) failures.Add(message); }
            bool Finished(PictureWorkQueue<object> queue) => SpinWait.SpinUntil(() => queue.Pending == 0, TimeSpan.FromSeconds(5));
            int caller = Environment.CurrentManagedThreadId, maker = caller, calls = 0;
            using var started = new ManualResetEventSlim();
            using var release = new ManualResetEventSlim();
            using var queue = new PictureWorkQueue<object>(8, _ => { });
            object result = new object();
            Func<object> make = () => { maker = Environment.CurrentManagedThreadId; Interlocked.Increment(ref calls); started.Set(); release.Wait(TimeSpan.FromSeconds(5)); return result; };
            Expect(queue.Request("level", 4, make), "the first producer owns its request");
            Expect(started.Wait(TimeSpan.FromSeconds(5)), "picture producer starts");
            Expect(!queue.Request("level", 4, make) && queue.Contains("level") && queue.Requested == 1,
                "duplicate requests do not take ownership or change the resource generation");
            Expect(queue.Pending == 1 && queue.Progress < 1 && calls == 1, "pending pictures deduplicate and keep loading incomplete");
            release.Set();
            Expect(Finished(queue) && maker != caller, "rasterization finishes on a different thread");
            Expect(queue.Progress == 1 && queue.TryTake("level", out object made) && ReferenceEquals(made, result), "ready results are adopted without regeneration");
            queue.Request("level", 4, make);
            Expect(Finished(queue) && calls == 2, "an evicted picture can be prepared again");

            int disposed = 0;
            using (var bounded = new PictureWorkQueue<object>(4, _ => Interlocked.Increment(ref disposed)))
            {
                bounded.Request("first", 4, () => new object());
                Expect(Finished(bounded), "first bounded picture finishes");
                bounded.Request("second", 4, () => new object());
                Expect(Finished(bounded) && bounded.ReadyBytes == 4 && disposed == 1, "ready images obey the memory budget and dispose the oldest");
                Expect(!bounded.TryTake("first", out _) && bounded.TryTake("second", out _), "the latest prepared image survives eviction");
                bounded.Request("first", 4, () => new object());
                Expect(Finished(bounded) && bounded.TryTake("first", out _), "evicted requests are not permanently marked as warmed");
            }
            int errors = 0;
            using (var faulted = new PictureWorkQueue<object>(8, _ => { }, error: _ => Interlocked.Increment(ref errors)))
            {
                faulted.Request("broken", 4, () => throw new InvalidOperationException("fixture"));
                faulted.Request("valid", 4, () => new object());
                Expect(Finished(faulted) && errors == 1 && faulted.Failed("broken") && faulted.TryTake("valid", out _), "a failed decode is reported and does not strand later work");
            }

            // Several workers: speculative work never takes the last one, so a visible request starts while two idle ones run.
            using (var release2 = new ManualResetEventSlim())
            using (var both = new CountdownEvent(2))
            using (var pool = new PictureWorkQueue<object>(64, _ => { }, workers: 3))
            {
                int urgentThread = 0;
                Func<object> blocked = () => { both.Signal(); release2.Wait(TimeSpan.FromSeconds(5)); return new object(); };
                pool.Request("idle-1", 4, blocked);
                pool.Request("idle-2", 4, blocked);
                pool.Request("idle-3", 4, () => new object());
                Expect(both.Wait(TimeSpan.FromSeconds(5)), "two idle pictures are made side by side");
                Thread.Sleep(100);
                Expect(!pool.Contains("idle-3") || pool.Pending == 3, "a third idle picture waits: the last worker stays free");
                pool.Request("visible", 4, () => { urgentThread = Environment.CurrentManagedThreadId; return new object(); }, urgent: true);
                Expect(SpinWait.SpinUntil(() => pool.TryTake("visible", out _), TimeSpan.FromSeconds(5)) && urgentThread != 0,
                    "a visible picture is made while the idle ones still run");
                release2.Set();
                Expect(Finished(pool) && pool.TryTake("idle-3", out _), "the idle pictures finish afterwards");
            }

            // A stand-in of another size: the nearest cached one within the ratio, none past it, none once evicted.
            var sized = new PictureCache<object>(1000, _ => { });
            object bar = new object();
            sized.Add("fill", 100, 40, bar, 16);
            Expect(sized.TryGetNear("fill", 108, 40, 1.6f, out object near, out int nw, out int nh) && ReferenceEquals(near, bar) && nw == 100 && nh == 40,
                "a picture a few pixels off stands in for the size being made");
            Expect(!sized.TryGetNear("fill", 400, 40, 1.6f, out _, out _, out _) && !sized.TryGetNear("other", 100, 40, 1.6f, out _, out _, out _),
                "no stand-in from a size far off or another key");
            Expect(!sized.TryGetNear("fill", 100, 60, 1.6f, out _, out _, out _), "no stand-in of other proportions");
            sized.NextFrame(); sized.NextFrame(); sized.NextFrame();
            Expect(!sized.TryGetNear("fill", 108, 40, 1.6f, out _, out _, out _), "no stand-in from a size not drawn lately (a page opening)");
            sized.TrimUnused();
            Expect(!sized.TryGetNear("fill", 100, 40, 1.6f, out _, out _, out _), "an evicted size no longer stands in");

            var evicted = new List<object>();
            var cache = new PictureCache<object>(100, evicted.Add);
            object previous = new object(), visible = new object();
            cache.Add("old screen", 1, 1, previous, 4);
            cache.NextFrame(); cache.NextFrame(); cache.NextFrame();
            cache.Add("visible", 1, 1, visible, 4);
            cache.TrimUnused();
            Expect(evicted.Count == 1 && ReferenceEquals(evicted[0], previous) && cache.TryGet("visible", 1, 1, out _), "memory pressure releases old screens while retaining current drawings");
            return failures;
        }
    }
}
