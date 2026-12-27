using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Bloomlings.Core.Rounds;
using NUnit.Framework;

namespace Bloomlings.Core.Tests.Rounds
{
    /// <summary>
    /// Drop's well (rules 17 §8 «Drop Колодец», the owner, 2026-12-27: «чтобы персонажи … прыгали в него. Как будто исчезает
    /// там, то есть наполняется»; spec 006 FR-073; <c>tools/rounds/README.md</c> «Well»): the C# port against the reference
    /// engine on the fixture's <c>wells</c> cases (written by <c>Fixtures/export-reference.cjs</c>: the hand-made levels of
    /// <c>tools/rounds/perf/toys.mjs</c> and placed levels given a well by a fixed rule), plus what the fixture cannot show:
    /// the closed area, the target id past the cells, never more walkers than the number, the walker gone at its delivery, the
    /// order before the other counters, a restored snapshot, the boosters and the validator's refusals.
    /// </summary>
    public class RoundWellTests
    {
        private static IEnumerable<string> Cases() => RoundTestLevels.ReferenceWellCases.Select(c => c.GetProperty("name").GetString()!).ToArray();

        private static RoundLevel LevelOf(JsonElement c) => RoundTestLevels.FromDefinition(1, c.GetProperty("definition"));

        /// <summary>The toy: pods 0 A 10, 1 B 6, 2 G 7, 3 R 7 in four columns; one 5×2 well of A counting 5, closed in by A, B and G.</summary>
        private static RoundLevel Toy(string name = "well") => LevelOf(RoundTestLevels.ReferenceWellCase(name));

        private static List<RoundEvent> Run(RoundTimeline t, Action? each = null)
        {
            var events = new List<RoundEvent>();
            while (t.Pending)
            {
                t.Advance(50_000);
                events.AddRange(t.LastEvents);
                each?.Invoke();
            }

            return events;
        }

        private static RoundLevel With(RoundLevel level, IReadOnlyList<RoundWell>? wells, IReadOnlyList<RoundPod>? pods = null, IReadOnlyList<string>? rows = null,
            IReadOnlyList<RoundLatch>? latches = null, IReadOnlyList<IReadOnlyList<int>>? tray = null)
        {
            var mechanics = new List<string>();
            if (latches != null && latches.Count > 0)
            {
                mechanics.Add("latch");
            }

            if (wells != null && wells.Count > 0)
            {
                mechanics.Add("well");
            }

            return new RoundLevel(level.Number, level.Width, level.Height, rows ?? level.RowsBottomFirst, pods ?? level.Pods, tray ?? level.Tray, level.Entries,
                null, level.Capacity, level.Class, mechanics: mechanics, latches: latches, wells: wells);
        }

        [Test]
        public void TheFixtureHoldsTheToysAndThreePlacedLevels()
        {
            Assert.That(Cases(), Is.EqualTo(new[]
            {
                "well", "well late", "well only", "well pair", "well pair uneven", "well jam", "well all", "well latch", "L0005+well", "L0013+well", "L0028+well",
            }));
        }

        [TestCaseSource(nameof(Cases))]
        public void TheDefinitionIsValid(string name)
        {
            RoundLevel level = LevelOf(RoundTestLevels.ReferenceWellCase(name));

            // the jam toy plays with four places (the engine's own test adapter), which the game's validator refuses by itself
            List<string> errors = RoundLevelValidator.ValidateDefinition(level);
            Assert.That(errors, Is.EqualTo(name == "well jam" ? new[] { RoundLevelValidator.CapacityFive } : Array.Empty<string>()));
            Assert.That(level.Mechanics, Does.Contain("well"));
            RoundState s = RoundRules.Create(level);
            Assert.That(s.Well, Is.EqualTo(level.Wells.Select(x => x.Count)), "every delivery to come");
            foreach (RoundWell well in level.Wells)
            {
                foreach (int cell in well.Cells)
                {
                    Assert.That(s.Board[cell], Is.EqualTo(RoundLevel.Wall), "a closed area is no passage");
                    Assert.That(level.RowsBottomFirst[cell / level.Width][cell % level.Width], Is.EqualTo('.'), "and an empty cell of the board");
                }
            }
        }

        [TestCaseSource(nameof(Cases))]
        public void TheSolutionMatchesTheReferenceLog(string name)
        {
            JsonElement c = RoundTestLevels.ReferenceWellCase(name);
            RoundLevel level = LevelOf(c);
            List<string> lines = RoundReferenceTests.CheckSolution(c, level, name);
            string[] kinds = { " channelReady", " channelOpen ", " shutterOpen ", " budOpen ", " repair ", " wellOpen " };
            var marks = new List<string>();
            for (int i = 0; i < lines.Count; i++)
            {
                if (kinds.Any(k => lines[i].Contains(k, StringComparison.Ordinal)))
                {
                    marks.Add(i > 0 ? lines[i - 1] : string.Empty);
                    marks.Add(lines[i]);
                }
            }

            Assert.That(marks, Is.EqualTo(c.GetProperty("marks").EnumerateArray().Select(x => x.GetString()!)));
            Assert.That(lines.Count(m => m.Contains(" wellOpen ", StringComparison.Ordinal)), Is.EqualTo(level.Wells.Count), "every well is filled");
            Assert.That(lines.Count(m => m.Contains(" wellFill ", StringComparison.Ordinal)), Is.EqualTo(level.WellWork()), "one line a delivery");
            if (c.TryGetProperty("lines", out JsonElement all))
            {
                Assert.That(lines, Is.EqualTo(all.EnumerateArray().Select(x => x.GetString()!)), "the whole canonical log");
            }
        }

        [TestCaseSource(nameof(Cases))]
        public void TheRouteOnARunningClockEndsTheSame(string name)
        {
            JsonElement c = RoundTestLevels.ReferenceWellCase(name);
            RoundReferenceTests.CheckTimed(c, LevelOf(c), name);
        }

        [TestCaseSource(nameof(Cases))]
        public void RandomGamesEndTheSame(string name)
        {
            JsonElement c = RoundTestLevels.ReferenceWellCase(name);
            RoundReferenceTests.CheckRandom(c, LevelOf(c), name);
        }

        [TestCaseSource(nameof(Cases))]
        public void ThePatientSolverAgrees(string name)
        {
            JsonElement c = RoundTestLevels.ReferenceWellCase(name);
            RoundReferenceTests.CheckSolver(c, LevelOf(c));
        }

        [Test]
        public void AWellInReachIsOneTargetPastTheCells_TheNearestCellEndsItsWay()
        {
            RoundLevel level = Toy();
            RoundState s = RoundRules.Create(level);
            int n = s.Board.Length;
            Assert.That(s.Reach().Targets.Any(t => t >= n), Is.False, "closed in: no target yet");
            Assert.That(s.Reach().TargetDistance, Has.Count.EqualTo(n + 1));

            // the B cell left of the area's lower row gone: the next cell (B) and the well stand side by side at one distance
            int w = level.Width, low = level.Wells[0].Cells[0], beside = low - 1;
            Assert.That(s.Board[beside], Is.EqualTo((sbyte)RoundMaterial.IndexOf('B')));
            s.Board[beside] = RoundLevel.Open;
            s.BoardChanged();
            RoundReach r = s.Reach();
            Assert.That(r.Targets, Does.Contain(n), "the well: the id after the last cell");
            Assert.That(r.TargetDistance[n], Is.EqualTo(r.Distance[beside] + 1));
            Assert.That((RoundRules.WellAt(s, n), RoundRules.WellAt(s, 5)), Is.EqualTo((0, -1)));
            Assert.That(RoundRules.TargetColour(s, n), Is.EqualTo(RoundMaterial.IndexOf('A')), "what its material is");
            Assert.That(r.Targets.Select(t => (r.TargetDistance[t], t)), Is.Ordered, "by distance, then by id: a cell before a well as near");
            Assert.That(r.Targets.Where(t => t < n && r.TargetDistance[t] == r.TargetDistance[n]), Is.Not.Empty, "a cell as near");
            int[] route = RoundRules.RouteTo(s, n);
            Assert.That(route[route.Length - 1], Is.EqualTo(low), "the way ends on the area's nearest cell");
            Assert.That(route[route.Length - 2], Is.EqualTo(beside));
            Assert.That(w, Is.GreaterThan(5));
        }

        [Test]
        public void TheNumberIsPartOfTheSignature_AndACloneKeepsItsOwn()
        {
            RoundLevel level = Toy();
            RoundState s = RoundRules.Create(level);
            RoundState copy = s.Clone();
            copy.Well![0] = 1;
            Assert.That(s.Well, Is.EqualTo(new[] { 5 }));
            Assert.That(copy.Signature(), Is.Not.EqualTo(s.Signature()), "the board does not tell the number");
            Assert.That(s.Signature(), Does.EndWith("|-1|5|Playing"), "after the bridge, before the status");
            Assert.That((s.WellLeft(0), copy.WellLeft(0)), Is.EqualTo((5, 1)));

            RoundState plain = RoundRules.Create(With(level, null));
            Assert.That(plain.Well, Is.Null);
            Assert.That(plain.WellLeft(0), Is.EqualTo(0));
            Assert.That(plain.Signature(), Does.EndWith("|-1|Playing"), "a level without wells keeps its signature");
        }

        [Test]
        public void AWalkerSentToAWellIsGoneAtItsDelivery_AndTheLastOneOpensTheWholeArea()
        {
            RoundLevel level = Toy();
            RoundWell well = level.Wells[0];
            var t = new RoundTimeline(level);
            RoundCommitResult first = t.Commit(RoundAction.Tap(0));
            var jobs = new Dictionary<int, RoundCourier>();
            foreach (RoundCourier j in t.Couriers)
            {
                jobs[j.Id] = j;
            }

            int most = 0;
            List<RoundEvent> events = first.Events.Concat(Run(t, () =>
            {
                foreach (RoundCourier j in t.Couriers)
                {
                    jobs[j.Id] = j;
                }

                int out0 = t.Couriers.Count(j => j.Well == 0);
                most = Math.Max(most, out0);
                Assert.That(t.WellOut, Is.EqualTo(new[] { out0 }));
                Assert.That(out0, Is.LessThanOrEqualTo(t.State.WellLeft(0)), "never more on their way than the number");
            })).ToList();

            List<RoundCourier> deliveries = jobs.Values.Where(j => j.Well == 0).ToList();
            Assert.That(deliveries, Has.Count.EqualTo(5));
            Assert.That(most, Is.GreaterThan(1), "several at once");
            foreach (RoundCourier j in deliveries)
            {
                Assert.That(j.Done, Is.EqualTo(j.Clear), "home at once: nobody walks back");
                Assert.That(well.Cells, Does.Contain(j.Cell));
                Assert.That(j.Route[j.Route.Count - 1], Is.EqualTo(j.Cell));
                int k = events.FindIndex(e => e.Type == RoundEventType.Clear && e.Id == j.Id);
                Assert.That(events[k].Well, Is.EqualTo(0));
                Assert.That((events[k + 1].Type, events[k + 1].At, events[k + 1].Well), Is.EqualTo((RoundEventType.WellFill, j.Clear, 0)));
                Assert.That(events.Single(e => e.Type == RoundEventType.Return && e.Id == j.Id).At, Is.EqualTo(j.Clear));
                Assert.That(t.PoseOf(j, j.Clear).X, Is.EqualTo(j.Cell % level.Width), "drawn at the well to the end");
            }

            Assert.That(jobs.Values.Where(j => j.Well < 0).All(j => j.Done > j.Clear), Is.True, "the others walk back");
            Assert.That(events.Where(e => e.Type == RoundEventType.WellFill).Select(e => e.Count), Is.EqualTo(new[] { 4, 3, 2, 1, 0 }));
            int o = events.FindIndex(e => e.Type == RoundEventType.WellOpen);
            Assert.That(events[o].At, Is.EqualTo(events[o - 1].At));
            Assert.That(RoundEvents.Line(events[o - 1]), Is.EqualTo(events[o].At + " wellFill well=0 left=0"));
            Assert.That(RoundEvents.Line(events[o]), Is.EqualTo(events[o].At + " wellOpen well=0"));
            Assert.That(events.Count(e => e.Type == RoundEventType.WellOpen), Is.EqualTo(1));
            foreach (int cell in well.Cells)
            {
                Assert.That(t.State.Board[cell], Is.EqualTo(RoundLevel.Open));
                Assert.That(t.State.Reach().Distance[cell], Is.GreaterThan(0), "a passage now");
            }

            Assert.That(t.ProcessedCells, Is.EqualTo(10), "five cells and five deliveries");
            Assert.That(t.State.Remaining[0], Is.EqualTo(0), "each one unit of the pod");
            foreach (int p in new[] { 1, 2, 3 })
            {
                t.Commit(RoundAction.Tap(p));
            }

            t.AdvanceUntilIdle();
            Assert.That(t.Status, Is.EqualTo(RoundStatus.Won));
        }

        [Test]
        public void NoWinWhileADeliveryIsLeft_AndAFullRowThatCannotReachTheWellJams()
        {
            // the D pods (4 and 6) wait for the well; everything else cleared and one of them done: not won yet
            var t = new RoundTimeline(Toy("well only"));
            foreach (int p in new[] { 2, 3, 4, 0, 5 })
            {
                Assert.That(t.Commit(RoundAction.Tap(p)).Accepted, Is.True);
                t.AdvanceUntilIdle();
            }

            Assert.That(t.State.Board.Any(c => c >= 0), Is.False);
            Assert.That(t.State.Well, Is.EqualTo(new[] { 6 }));
            Assert.That(t.State.WorkLeft, Is.True);
            Assert.That(t.Status, Is.EqualTo(RoundStatus.Playing));
            t.Commit(RoundAction.Tap(1));
            t.AdvanceUntilIdle();
            Assert.That(t.State.WorkLeft, Is.False);
            Assert.That(t.Status, Is.EqualTo(RoundStatus.Won));

            var jam = new RoundTimeline(Toy("well jam"));
            foreach (int p in new[] { 0, 1, 2, 3 })
            {
                Assert.That(jam.Commit(RoundAction.Tap(p)).Accepted, Is.True);
            }

            Assert.That(jam.Pending, Is.False);
            Assert.That(jam.Status, Is.EqualTo(RoundStatus.Jammed));
        }

        [Test]
        public void InOneChangeTheWellOpensFirstThenTheShuttersTheBudsAndTheRepair()
        {
            RoundLevel level = Toy("well all");
            var t = new RoundTimeline(level);
            Assert.That((t.State.BudLeft(0), t.State.ShutterLeft(0), t.State.RepairLeft), Is.EqualTo((7, 7, 7)));
            t.Commit(RoundAction.Tap(0));
            List<RoundEvent> ev = Run(t, () =>
            {
                int left = 7 - t.ProcessedCells;
                Assert.That((t.State.BudLeft(0), t.State.ShutterLeft(0), t.State.RepairLeft), Is.EqualTo((left, left, left)), "the deliveries count too, once each");
            });
            int q = ev.FindIndex(e => e.Type == RoundEventType.WellOpen);
            Assert.That(ev.Skip(q - 2).Take(6).Select(e => e.Type), Is.EqualTo(new[]
            {
                RoundEventType.Clear, RoundEventType.WellFill, RoundEventType.WellOpen, RoundEventType.ShutterOpen, RoundEventType.BudOpen, RoundEventType.Repair,
            }));
            Assert.That(ev.Skip(q - 2).Take(6).Select(e => e.At), Is.All.EqualTo(ev[q].At));
            Assert.That(t.State.Slots, Has.Length.EqualTo(5));
        }

        [Test]
        public void TheOpenedAreaLetsAPathThrough_TheLatchBehindItOpensAtThatMoment()
        {
            var t = new RoundTimeline(Toy("well latch"));
            Assert.That(t.Check(RoundAction.Tap(2)), Is.EqualTo(RoundRefusal.NotExposed));
            t.Commit(RoundAction.Tap(0));
            List<RoundEvent> ev = Run(t);
            int q = ev.FindIndex(e => e.Type == RoundEventType.WellOpen);
            Assert.That((ev[q + 1].Type, ev[q + 1].At), Is.EqualTo((RoundEventType.LatchOpen, ev[q].At)));
            Assert.That(t.Check(RoundAction.Tap(2)), Is.EqualTo(RoundRefusal.None));
        }

        [Test]
        public void ARestoredSnapshotKeepsTheNumbersAndTheWalkersOnTheirWay()
        {
            foreach (string name in new[] { "well", "well only", "well pair uneven", "well all" })
            {
                RoundLevel level = Toy(name);
                var t = new RoundTimeline(level);
                for (int p = 0; p < 3; p++)
                {
                    if (t.Check(RoundAction.Tap(p)) == RoundRefusal.None)
                    {
                        t.Commit(RoundAction.Tap(p));
                    }
                }

                int mid = 0;
                for (int g = 0; g < 600 && t.Pending; g++)
                {
                    t.Advance(100_000);
                    RoundSnapshot snapshot = t.Snapshot();
                    Assert.That(snapshot.Well, Is.EqualTo(t.State.Well));
                    RoundTimeline u = RoundTimeline.FromSnapshot(level, snapshot);
                    Assert.That(u.State.Well, Is.EqualTo(t.State.Well), name);
                    Assert.That(u.WellOut, Is.EqualTo(t.WellOut));
                    Assert.That(u.State.Board, Is.EqualTo(t.State.Board));
                    Assert.That(u.State.Reach().Targets, Is.EqualTo(t.State.Reach().Targets));
                    Assert.That(RoundEvents.Signature(u), Is.EqualTo(RoundEvents.Signature(t)));
                    if (t.WellOut!.Any(k => k > 0) && mid++ == 0)
                    {
                        RoundTimeline copy = t.Copy();
                        Assert.That(RoundEvents.Text(Run(u)), Is.EqualTo(RoundEvents.Text(Run(copy))), name + ": it goes on the same");
                    }
                }

                Assert.That(mid, Is.GreaterThan(0), name + ": restored with walkers on their way");
            }

            // a snapshot of a level without the well is refused
            RoundLevel toy = Toy();
            RoundLevel plain = With(toy, null, toy.Pods.Select((p, i) => i == 0 ? new RoundPod(p.Code, 5) : p).ToArray());
            Assert.Throws<ArgumentException>(() => new RoundTimeline(plain).Restore(new RoundTimeline(toy).Snapshot()));
            Assert.Throws<ArgumentException>(() => new RoundTimeline(toy).Restore(new RoundTimeline(plain).Snapshot()));
        }

        [Test]
        public void NoBoosterFillsAWell()
        {
            // D has no cell at all: nothing to burst, and its pods keep their quota
            var only = new RoundTimeline(Toy("well only"));
            only.Commit(RoundAction.Tap(0));
            Assert.That(RoundBoosters.CanBloomBurst(only, 'D'), Is.EqualTo(RoundRefusal.NoFreeCells));

            // A: its five cells burst, its five deliveries stay with the pod, which goes on to the well at once
            RoundLevel level = Toy();
            var t = new RoundTimeline(level);
            RoundCommitResult burst = RoundBoosters.BloomBurst(t, 'A');
            Assert.That(burst.Accepted, Is.True);
            Assert.That(burst.Events.Count(e => e.Type == RoundEventType.BurstClear), Is.EqualTo(5));
            Assert.That(burst.Events.Any(e => e.Type == RoundEventType.WellFill || e.Type == RoundEventType.WellOpen), Is.False);
            Assert.That(t.State.Well, Is.EqualTo(new[] { 5 }));
            Assert.That(t.State.Remaining[0], Is.EqualTo(5), "one unit a delivery still to make");
            Assert.That(RoundBoosters.CanBloomBurst(t, 'A'), Is.EqualTo(RoundRefusal.NoFreeCells));
            RoundCommitResult tap = t.Commit(RoundAction.Tap(0));
            Assert.That(tap.Events.First(e => e.Type == RoundEventType.Depart).Well, Is.EqualTo(0));
            foreach (int p in new[] { 1, 2, 3 })
            {
                t.AdvanceUntilIdle();
                t.Commit(RoundAction.Tap(p));
            }

            t.AdvanceUntilIdle();
            Assert.That(t.Status, Is.EqualTo(RoundStatus.Won));

            // a burst's cells of the counters' material count beside the deliveries: 2 of the 7, the well's five do the rest
            var all = new RoundTimeline(Toy("well all"));
            Assert.That(RoundBoosters.BloomBurst(all, 'A').Accepted, Is.True);
            Assert.That((all.State.BudLeft(0), all.State.ShutterLeft(0), all.State.RepairLeft), Is.EqualTo((5, 5, 5)));
            all.Commit(RoundAction.Tap(0));
            all.AdvanceUntilIdle();
            Assert.That((all.State.BudLeft(0), all.State.ShutterLeft(0), all.State.RepairLeft), Is.EqualTo((0, 0, 0)));

            // Return takes a pod that waits for the well back with its whole quota
            var back = new RoundTimeline(Toy("well only"));
            back.Commit(RoundAction.Tap(1));
            Assert.That(RoundBoosters.Return(back, 1).Accepted, Is.True);
            Assert.That(back.State.Remaining[1], Is.EqualTo(6));
            Assert.That(back.State.Well, Is.EqualTo(new[] { 10 }));
        }

        [Test]
        public void TheValidatorRefusesABadWellAndOneThatCanNeverBeFilled()
        {
            RoundLevel level = Toy();
            IReadOnlyList<int> cells = level.Wells[0].Cells;
            int w = level.Width;
            List<string> V(params RoundWell[] wells) => RoundLevelValidator.ValidateDefinition(With(level, wells));
            string[] bad = { RoundLevelValidator.Well };

            Assert.That(V(new RoundWell(cells, 'A', 5)), Is.Empty);
            Assert.That(V(new RoundWell(cells.Skip(1).ToArray(), 'A', 5)), Is.EqualTo(bad), "a full rectangle");
            Assert.That(V(new RoundWell(cells.Reverse().ToArray(), 'A', 5)), Is.EqualTo(bad), "sorted");
            Assert.That(V(new RoundWell(new[] { cells[0], cells[0] }, 'A', 5)), Is.EqualTo(bad), "unique");
            Assert.That(V(new RoundWell(new[] { cells[0] - w, cells[0] }, 'A', 5)), Is.EqualTo(bad), "empty cells only (an A cell)");
            Assert.That(V(new RoundWell(new[] { level.Entries[0] }, 'A', 5)), Is.EqualTo(bad), "never an entry");
            Assert.That(V(new RoundWell(Array.Empty<int>(), 'A', 5)), Is.EqualTo(bad));
            Assert.That(V(new RoundWell(new[] { cells[0], 9999 }, 'A', 5)), Is.EqualTo(bad));
            Assert.That(V(new RoundWell(cells, 'A', 4)), Is.EqualTo(new[] { RoundLevelValidator.Accounting }), "quotas = cells + deliveries");
            Assert.That(V(new RoundWell(cells, 'A', 0)), Does.Contain(RoundLevelValidator.Well));
            Assert.That(V(new RoundWell(cells, '?', 5)), Does.Contain(RoundLevelValidator.Well));
            Assert.That(V(new RoundWell(new[] { cells[0], cells[1] }, 'A', 3), new RoundWell(new[] { cells[1], cells[2] }, 'A', 2)), Is.EqualTo(bad), "never over another well");

            // never on a latch's key
            RoundLevel latch = Toy("well latch");
            int key = latch.Latches[0].Key;
            Assert.That(RoundLevelValidator.ValidateDefinition(latch), Is.Empty);
            Assert.That(RoundLevelValidator.ValidateDefinition(With(latch, new[] { new RoundWell(new[] { key - 1, key }, 'A', 5) }, latches: latch.Latches)),
                Is.EqualTo(bad));

            // walled in for good: no way to its edge
            string[] walled = level.RowsBottomFirst.Select((row, y) => string.Concat(row.Select((c, x) =>
                !cells.Contains((y * w) + x) && cells.Any(i => Math.Abs((i % w) - x) + Math.Abs((i / w) - y) == 1) ? '#' : c))).ToArray();
            RoundLevel closed = With(level, level.Wells, rows: walled);
            Assert.That(RoundLevelValidator.ObjectsBlocked(closed).Wells, Is.EqualTo(new[] { 0 }));
            Assert.That(RoundLevelValidator.ValidateDefinition(closed), Does.Contain(RoundLevelValidator.WellUnreachable));

            // its material (and the B round the key) only behind a latch whose key lies behind the well: never filled
            RoundLevel cycle = With(latch, latch.Wells, latches: new[] { new RoundLatch(1, 0, key) }, tray: new[] { new[] { 2 }, new[] { 0, 1, 3 } });
            Assert.That(RoundLevelValidator.ObjectsBlocked(cycle).Wells, Is.EqualTo(new[] { 0 }));
            Assert.That(RoundLevelValidator.ObjectsBlocked(latch).Wells, Is.Empty);
            Assert.That(RoundLevelValidator.ObjectsBlocked(With(level, null)).Wells, Is.Empty);

            // the mechanic and its introductions (17 §9: L351 and L353)
            var unnamed = new RoundLevel(level.Number, level.Width, level.Height, level.RowsBottomFirst, level.Pods, level.Tray, level.Entries, null,
                level.Capacity, level.Class, wells: level.Wells);
            Assert.That(RoundLevelValidator.ValidateDefinition(unnamed), Does.Contain(RoundLevelValidator.Mechanics), "a well without its mechanic");
            Assert.That(RoundLevelValidator.IntroductionTable, Does.Contain(("well", 351, 353)));
        }
    }
}
