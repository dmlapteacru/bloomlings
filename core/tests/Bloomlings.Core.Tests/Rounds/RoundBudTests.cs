using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Bloomlings.Core.Rounds;
using NUnit.Framework;

namespace Bloomlings.Core.Tests.Rounds
{
    /// <summary>
    /// Bloom's closed bud (rules 17 §8 «Bloom Закрытый бутон», the owner, 2026-12-24: «Утверждаю, встраивай бутон в
    /// движок.»; spec 006 FR-072; <c>tools/rounds/README.md</c> «Bud»): the C# port against the reference engine on the
    /// fixture's <c>buds</c> cases (written by <c>Fixtures/export-reference.cjs</c>: the hand-made levels of
    /// <c>tools/rounds/perf/toys.mjs</c> and placed levels given a bud by a fixed rule), plus what the fixture cannot show:
    /// the cells under a closed bud are no targets, the count of the work of any material, buds counting in parallel, the
    /// order after the shutters and before the repair, a restored snapshot, Bloom Burst and the validator's refusals.
    /// </summary>
    public class RoundBudTests
    {
        private static IEnumerable<string> Cases() => RoundTestLevels.ReferenceBudCases.Select(c => c.GetProperty("name").GetString()!).ToArray();

        private static RoundLevel LevelOf(JsonElement c) => RoundTestLevels.FromDefinition(1, c.GetProperty("definition"));

        /// <summary>The toy: pods 0 G 10, 1 R 7, 2 B 7, 3 A 4 in four columns; one bud over the G rectangle counting 10.</summary>
        private static RoundLevel Toy(string name = "bud") => LevelOf(RoundTestLevels.ReferenceBudCase(name));

        private static List<RoundEvent> Run(RoundTimeline t)
        {
            var events = new List<RoundEvent>();
            while (t.Pending)
            {
                t.Advance(50_000);
                events.AddRange(t.LastEvents);
            }

            return events;
        }

        private static int ColourCells(RoundState s) => s.Board.Count(c => c >= 0);

        private static RoundLevel With(RoundLevel level, IReadOnlyList<RoundBud>? buds, IReadOnlyList<RoundShutter>? shutters = null,
            IReadOnlyList<int>? hiddenCells = null)
        {
            var mechanics = new List<string>();
            if (hiddenCells != null && hiddenCells.Count > 0)
            {
                mechanics.Add("cells");
            }

            if (shutters != null && shutters.Count > 0)
            {
                mechanics.Add("shutters");
            }

            if (buds != null && buds.Count > 0)
            {
                mechanics.Add("bud");
            }

            return new RoundLevel(level.Number, level.Width, level.Height, level.RowsBottomFirst, level.Pods, level.Tray, level.Entries, null,
                level.Capacity, level.Class, mechanics: mechanics, hiddenCells: hiddenCells, shutters: shutters, buds: buds);
        }

        [Test]
        public void TheFixtureHoldsTheToysAndThreePlacedLevels()
        {
            Assert.That(Cases(), Is.EqualTo(new[] { "bud", "bud 18", "bud pair", "bud pair equal", "bud jam", "bud all", "L0005+bud", "L0013+bud", "L0028+bud" }));
        }

        [TestCaseSource(nameof(Cases))]
        public void TheDefinitionIsValid(string name)
        {
            RoundLevel level = LevelOf(RoundTestLevels.ReferenceBudCase(name));

            // the jam toy plays with four places (the engine's own test adapter), which the game's validator refuses by itself
            List<string> errors = RoundLevelValidator.ValidateDefinition(level);
            Assert.That(errors, Is.EqualTo(name == "bud jam" ? new[] { RoundLevelValidator.CapacityFive } : Array.Empty<string>()));
            Assert.That(level.Mechanics, Does.Contain("bud"));
            RoundState s = RoundRules.Create(level);
            Assert.That(s.BudClosed, Is.All.True, "every bud starts closed");
            Assert.That(s.BudsClosed, Is.EqualTo(level.Buds.Count));
            for (int i = 0; i < level.Buds.Count; i++)
            {
                Assert.That(s.BudLeft(i), Is.EqualTo(level.Buds[i].Count));
            }
        }

        [TestCaseSource(nameof(Cases))]
        public void TheSolutionMatchesTheReferenceLog(string name)
        {
            JsonElement c = RoundTestLevels.ReferenceBudCase(name);
            List<string> lines = RoundReferenceTests.CheckSolution(c, LevelOf(c), name);
            var marks = new List<string>();
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].EndsWith(" channelReady", StringComparison.Ordinal) || lines[i].Contains(" channelOpen ", StringComparison.Ordinal)
                    || lines[i].Contains(" shutterOpen ", StringComparison.Ordinal) || lines[i].Contains(" budOpen ", StringComparison.Ordinal)
                    || lines[i].Contains(" repair ", StringComparison.Ordinal))
                {
                    marks.Add(i > 0 ? lines[i - 1] : string.Empty);
                    marks.Add(lines[i]);
                }
            }

            Assert.That(marks, Is.EqualTo(c.GetProperty("marks").EnumerateArray().Select(x => x.GetString()!)));
            Assert.That(marks.Count(m => m.Contains(" budOpen ", StringComparison.Ordinal)), Is.GreaterThan(0), "every case opens a bud");
            if (c.TryGetProperty("lines", out JsonElement all))
            {
                Assert.That(lines, Is.EqualTo(all.EnumerateArray().Select(x => x.GetString()!)), "the whole canonical log");
            }
        }

        [TestCaseSource(nameof(Cases))]
        public void TheRouteOnARunningClockEndsTheSame(string name)
        {
            JsonElement c = RoundTestLevels.ReferenceBudCase(name);
            RoundReferenceTests.CheckTimed(c, LevelOf(c), name);
        }

        [TestCaseSource(nameof(Cases))]
        public void RandomGamesEndTheSame(string name)
        {
            JsonElement c = RoundTestLevels.ReferenceBudCase(name);
            RoundReferenceTests.CheckRandom(c, LevelOf(c), name);
        }

        [TestCaseSource(nameof(Cases))]
        public void ThePatientSolverAgrees(string name)
        {
            JsonElement c = RoundTestLevels.ReferenceBudCase(name);
            RoundReferenceTests.CheckSolver(c, LevelOf(c));
        }

        [Test]
        public void TheCellsUnderAClosedBudAreNoTargetsAndTheSignatureLeavesTheBudOut()
        {
            RoundLevel level = Toy();
            RoundBud bud = level.Buds[0];
            RoundState s = RoundRules.Create(level);
            foreach (int cell in bud.Cells)
            {
                Assert.That(s.Reach().Targets, Does.Not.Contain(cell), "under the closed bud: no target");
                Assert.That(s.BudAt(cell), Is.True);
            }

            RoundState plain = RoundRules.Create(With(level, null));
            Assert.That(bud.Cells.Any(c => plain.Reach().Targets.Contains(c)), Is.True, "without the bud its bottom row is a target");
            Assert.That(plain.BudClosed, Is.Null);
            Assert.That(plain.BudsClosed, Is.EqualTo(0));
            Assert.That(plain.BudAt(bud.Cells[0]), Is.False);
            Assert.That(plain.BudLeft(0), Is.EqualTo(0));
            Assert.That(s.Signature(), Is.EqualTo(plain.Signature()), "a function of the board: the signature leaves it out");

            RoundState copy = s.Clone();
            copy.BudClosed![0] = false;
            Assert.That(s.BudClosed![0], Is.True, "a clone copies the buds");
        }

        [Test]
        public void TheCountFallsWithTheWorkOfAnyMaterialAndTheBudOpensAtTheExactTimeOfTheClear()
        {
            RoundLevel level = Toy();
            var t = new RoundTimeline(level);
            int start = ColourCells(t.State);
            RoundCommitResult g = t.Commit(RoundAction.Tap(0));
            Assert.That(g.Events.Any(e => e.Type == RoundEventType.Depart), Is.False, "its work waits");
            t.Commit(RoundAction.Tap(1));
            t.Commit(RoundAction.Tap(2));
            var events = new List<RoundEvent>();
            var shown = new List<int>();
            while (t.Pending)
            {
                t.Advance(50_000);
                foreach (RoundEvent e in t.LastEvents)
                {
                    events.Add(e);
                    if (e.Type == RoundEventType.Clear && t.State.BudClosed![0])
                    {
                        shown.Add(t.State.BudLeft(0));
                    }
                }

                if (t.State.BudClosed![0])
                {
                    Assert.That(t.State.BudLeft(0), Is.EqualTo(Math.Max(0, 10 - (start - ColourCells(t.State)))));
                    Assert.That(t.State.WorkDone, Is.EqualTo(start - ColourCells(t.State)));
                }
            }

            int k = events.FindIndex(e => e.Type == RoundEventType.BudOpen);
            Assert.That(k, Is.GreaterThan(0));
            Assert.That(events.Take(k).Count(e => e.Type == RoundEventType.Clear), Is.EqualTo(10), "the tenth clear of R and B opens it");
            Assert.That(events[k - 1].Type, Is.EqualTo(RoundEventType.Clear));
            Assert.That(events[k].At, Is.EqualTo(events[k - 1].At));
            Assert.That(events[k].Bud, Is.EqualTo(0));
            Assert.That(RoundEvents.Line(events[k]), Is.EqualTo(events[k].At + " budOpen bud=0"));
            Assert.That(shown.Distinct(), Is.EqualTo(Enumerable.Range(1, 9).Select(i => 10 - i)), "the count shown falls by one a clear");
            RoundEvent firstG = events.First(e => e.Type == RoundEventType.Depart && e.Pod == 0);
            Assert.That(firstG.At, Is.EqualTo(events[k].At), "the waiting pod leaves at that moment");
            Assert.That(events.Count(e => e.Type == RoundEventType.BudOpen), Is.EqualTo(1));
            Assert.That(t.State.BudClosed, Is.EqualTo(new[] { false }));
            Assert.That(t.State.BudsClosed, Is.EqualTo(0));
            Assert.That(t.State.BudLeft(0), Is.EqualTo(0));
            t.Commit(RoundAction.Tap(3));
            t.AdvanceUntilIdle();
            Assert.That(t.Status, Is.EqualTo(RoundStatus.Won));
        }

        [Test]
        public void EveryBudCountsInParallelAndOneChangeOpensThemInIncreasingOrder()
        {
            // bud 1 (7) opens with R's seven units while bud 0 (10) shows 3
            var t = new RoundTimeline(Toy("bud pair"));
            Assert.That(new[] { t.State.BudLeft(0), t.State.BudLeft(1) }, Is.EqualTo(new[] { 10, 7 }));
            t.Commit(RoundAction.Tap(0));
            t.Commit(RoundAction.Tap(1));
            List<RoundEvent> ev = Run(t);
            Assert.That(ev.Where(e => e.Type == RoundEventType.BudOpen).Select(e => e.Bud), Is.EqualTo(new[] { 1 }));
            Assert.That(new[] { t.State.BudLeft(0), t.State.BudLeft(1) }, Is.EqualTo(new[] { 3, 0 }));
            Assert.That(t.State.BudClosed, Is.EqualTo(new[] { true, false }));
            Assert.That(t.State.BudsClosed, Is.EqualTo(1));

            // equal counts: both at the time of the tenth clear, bud 0 first, right after it
            var u = new RoundTimeline(Toy("bud pair equal"));
            u.Commit(RoundAction.Tap(1));
            u.Commit(RoundAction.Tap(0));
            u.Commit(RoundAction.Tap(2));
            List<RoundEvent> all = Run(u);
            int k = all.FindIndex(e => e.Type == RoundEventType.BudOpen);
            Assert.That(all.Skip(k).Take(2).Select(e => (e.Type, e.Bud)), Is.EqualTo(new[] { (RoundEventType.BudOpen, 0), (RoundEventType.BudOpen, 1) }));
            Assert.That(all[k + 1].At, Is.EqualTo(all[k].At));
            List<RoundEvent> clears = all.Where(e => e.Type == RoundEventType.Clear).ToList();
            Assert.That(clears[9].At, Is.EqualTo(all[k].At));
            Assert.That(all.IndexOf(clears[9]), Is.EqualTo(k - 1));
            u.Commit(RoundAction.Tap(3));
            u.AdvanceUntilIdle();
            Assert.That(u.Status, Is.EqualTo(RoundStatus.Won));
        }

        [Test]
        public void InOneChangeTheShuttersOpenFirstThenTheBudsThenTheRepair()
        {
            RoundLevel level = Toy("bud all");
            var t = new RoundTimeline(level);
            Assert.That(t.State.Slots, Has.Length.EqualTo(4));
            Assert.That((t.State.BudLeft(0), t.State.ShutterLeft(0), t.State.RepairLeft), Is.EqualTo((7, 7, 7)));
            t.Commit(RoundAction.Tap(0));
            t.Commit(RoundAction.Tap(1));
            List<RoundEvent> ev = Run(t);
            int q = ev.FindIndex(e => e.Type == RoundEventType.ShutterOpen);
            Assert.That(q, Is.GreaterThan(0));
            Assert.That(ev.Skip(q).Take(3).Select(e => e.Type), Is.EqualTo(new[] { RoundEventType.ShutterOpen, RoundEventType.BudOpen, RoundEventType.Repair }));
            Assert.That(ev[q - 1].Type, Is.EqualTo(RoundEventType.Clear));
            Assert.That(ev.Skip(q).Take(3).Select(e => e.At), Is.All.EqualTo(ev[q - 1].At));
            Assert.That(ev.Take(q).Count(e => e.Type == RoundEventType.Clear), Is.EqualTo(7));
            RoundEvent firstG = ev.First(e => e.Type == RoundEventType.Depart && e.Pod == 0);
            Assert.That(firstG.At, Is.EqualTo(ev[q].At), "the G pod tapped before waited and departs at that very moment");
            Assert.That(t.State.Slots, Has.Length.EqualTo(5));
            t.Commit(RoundAction.Tap(2));
            t.Commit(RoundAction.Tap(3));
            t.AdvanceUntilIdle();
            Assert.That(t.Status, Is.EqualTo(RoundStatus.Won));
        }

        [Test]
        public void AFullRowOfPodsWhoseWorkIsUnderTheClosedBudJams()
        {
            var t = new RoundTimeline(Toy("bud jam"));
            foreach (int p in new[] { 0, 1, 2, 3 })
            {
                Assert.That(t.Commit(RoundAction.Tap(p)).Accepted, Is.True);
            }

            Assert.That(t.Pending, Is.False);
            Assert.That(t.State.Slots, Is.EqualTo(new[] { 0, 1, 2, 3 }));
            Assert.That(t.Status, Is.EqualTo(RoundStatus.Jammed));
            Assert.That(t.State.BudLeft(0), Is.EqualTo(10));
        }

        [Test]
        public void ARestoredSnapshotRecomputesTheBudsFromTheBoard()
        {
            foreach (string name in new[] { "bud pair", "bud all" })
            {
                RoundLevel level = Toy(name);
                var t = new RoundTimeline(level);
                t.Commit(RoundAction.Tap(0));
                t.Commit(RoundAction.Tap(1));
                t.Commit(RoundAction.Tap(2));
                int seen = 0;
                for (int g = 0; g < 400 && t.Pending; g++)
                {
                    t.Advance(100_000);
                    RoundSnapshot snapshot = t.Snapshot();
                    var u = new RoundTimeline(level);
                    u.Restore(snapshot);
                    Assert.That(u.State.BudClosed, Is.EqualTo(t.State.BudClosed), name);
                    Assert.That(u.State.BudsClosed, Is.EqualTo(t.State.BudsClosed));
                    Assert.That(Enumerable.Range(0, level.Buds.Count).Select(u.State.BudLeft), Is.EqualTo(Enumerable.Range(0, level.Buds.Count).Select(t.State.BudLeft)));
                    Assert.That(u.State.Reach().Targets, Is.EqualTo(t.State.Reach().Targets));
                    Assert.That(RoundEvents.Signature(u), Is.EqualTo(RoundEvents.Signature(t)));
                    RoundTimeline copy = t.Copy();
                    Assert.That(copy.State.BudClosed, Is.EqualTo(t.State.BudClosed));
                    if (t.State.BudsClosed < level.Buds.Count)
                    {
                        seen++;
                    }
                }

                Assert.That(seen, Is.GreaterThan(0), name + ": restored after an opening too");
                t.AdvanceUntilIdle();
                t.Commit(RoundAction.Tap(3));
                t.AdvanceUntilIdle();
                Assert.That(t.Status, Is.EqualTo(RoundStatus.Won), name);
            }
        }

        [Test]
        public void BloomBurstLeavesTheCellsUnderAClosedBudButItsCellsOfAnyMaterialCount()
        {
            RoundLevel level = Toy();
            var t = new RoundTimeline(level);
            t.Commit(RoundAction.Tap(0));
            Assert.That(RoundBoosters.CanBloomBurst(t, 'G'), Is.EqualTo(RoundRefusal.NoFreeCells), "every G cell is under the closed bud");

            // R 7 and B 7 (their pods still on top, no cell reserved): the first burst counts 7 of the 10, the second opens it,
            // right after its last cell
            RoundCommitResult r = RoundBoosters.BloomBurst(t, 'R');
            Assert.That(r.Accepted, Is.True);
            Assert.That(r.Events.Any(e => e.Type == RoundEventType.BudOpen), Is.False);
            Assert.That(t.State.BudLeft(0), Is.EqualTo(3));
            RoundCommitResult b = RoundBoosters.BloomBurst(t, 'B');
            Assert.That(b.Accepted, Is.True);
            int k = b.Events.ToList().FindIndex(e => e.Type == RoundEventType.BudOpen);
            Assert.That(k, Is.GreaterThan(0), "the burst's cells are work done: the bud opens right after it");
            Assert.That(b.Events[k - 1].Type, Is.EqualTo(RoundEventType.BurstClear));
            Assert.That(b.Events[k].At, Is.EqualTo(t.Now));
            Assert.That(RoundBoosters.CanBloomBurst(t, 'G'), Is.EqualTo(RoundRefusal.None), "now its cells are work");
            Assert.That(b.Events.Any(e => e.Type == RoundEventType.Depart && e.Pod == 0), Is.True, "the waiting G pod departs at once");
            t.Commit(RoundAction.Tap(3));
            t.AdvanceUntilIdle();
            Assert.That(t.Status, Is.EqualTo(RoundStatus.Won));
        }

        [Test]
        public void BloomBurstOpensTheBudsAfterTheShuttersAndBeforeTheRepair()
        {
            RoundLevel level = Toy("bud all");
            var t = new RoundTimeline(level);
            RoundCommitResult burst = RoundBoosters.BloomBurst(t, 'R');
            Assert.That(burst.Accepted, Is.True);
            List<RoundEventType> marks = burst.Events.Select(e => e.Type)
                .Where(x => x == RoundEventType.ShutterOpen || x == RoundEventType.BudOpen || x == RoundEventType.Repair).ToList();
            Assert.That(marks, Is.EqualTo(new[] { RoundEventType.ShutterOpen, RoundEventType.BudOpen, RoundEventType.Repair }));
            int q = burst.Events.ToList().FindIndex(e => e.Type == RoundEventType.ShutterOpen);
            Assert.That(burst.Events[q - 1].Type, Is.EqualTo(RoundEventType.BurstClear));
            Assert.That(burst.Events[q + 1].Type, Is.EqualTo(RoundEventType.BudOpen));
            Assert.That(burst.Events[q + 2].Type, Is.EqualTo(RoundEventType.Repair));
        }

        [Test]
        public void TheValidatorRefusesABadBudAndOneThatCanNeverBeReached()
        {
            RoundLevel level = Toy();
            IReadOnlyList<int> g = level.Buds[0].Cells, left = Toy("bud pair").Buds[1].Cells;
            RoundShutter right = Toy("bud all").Shutters[0];
            int w = level.Width;
            List<string> V(params RoundBud[] buds) => RoundLevelValidator.ValidateDefinition(With(level, buds));

            Assert.That(V(new RoundBud(g, 18)), Is.Empty, "all the work outside");
            Assert.That(V(new RoundBud(g, 19)), Is.EqualTo(new[] { RoundLevelValidator.BudCountUnreachable }), "never its own cells");
            Assert.That(V(new RoundBud(g.Skip(1).ToArray(), 5)), Is.EqualTo(new[] { RoundLevelValidator.Bud }), "a full rectangle");
            Assert.That(V(new RoundBud(g.Reverse().ToArray(), 5)), Is.EqualTo(new[] { RoundLevelValidator.Bud }), "sorted");
            Assert.That(V(new RoundBud(new[] { g[0], g[0] }, 5)), Is.EqualTo(new[] { RoundLevelValidator.Bud }), "unique");
            Assert.That(V(new RoundBud(g, 0)), Is.EqualTo(new[] { RoundLevelValidator.Bud }));
            Assert.That(V(new RoundBud(Array.Empty<int>(), 1)), Is.EqualTo(new[] { RoundLevelValidator.Bud }));
            Assert.That(V(new RoundBud(new[] { level.Entries[0] }, 1)), Is.EqualTo(new[] { RoundLevelValidator.Bud }), "an entry is no colour cell");
            Assert.That(V(new RoundBud(new[] { g[0] - w }, 1)), Is.EqualTo(new[] { RoundLevelValidator.Bud }), "an empty cell");
            Assert.That(V(new RoundBud(g, 5), new RoundBud(new[] { g[5], g[6] }, 5)), Is.EqualTo(new[] { RoundLevelValidator.Bud }), "never over another bud");
            Assert.That(RoundLevelValidator.ValidateDefinition(With(level, level.Buds, new[] { new RoundShutter(new[] { g[5], g[6] }, 'R', 1) })),
                Is.EqualTo(new[] { RoundLevelValidator.Bud }), "never under a shutter");
            Assert.That(RoundLevelValidator.ValidateDefinition(With(level, level.Buds, hiddenCells: new[] { g[0] })), Is.EqualTo(new[] { RoundLevelValidator.Bud }),
                "never a hidden cell");

            // with a shutter: the cells under a closed shutter are no work outside; the shutter may wait for the bud (a chain)
            // but not in a cycle
            Assert.That(RoundLevelValidator.ValidateDefinition(With(level, new[] { new RoundBud(g, 16) }, new[] { new RoundShutter(right.Cells, 'G', 1) })), Is.Empty,
                "the bud opens without the shutter, then the shutter");
            Assert.That(RoundLevelValidator.ValidateDefinition(With(level, new[] { new RoundBud(g, 17) }, new[] { new RoundShutter(right.Cells, 'G', 1) })),
                Is.EqualTo(new[] { RoundLevelValidator.ShutterCountUnreachable, RoundLevelValidator.BudCountUnreachable }), "a cycle");

            // two buds: one may wait for the other's cells (a chain), never for itself
            Assert.That(V(new RoundBud(g, 16), new RoundBud(left, 18)), Is.Empty, "a chain");
            Assert.That(V(new RoundBud(g, 17), new RoundBud(left, 17)), Is.EqualTo(new[] { RoundLevelValidator.BudCountUnreachable }), "a cycle of two buds");
            Assert.That(RoundLevelValidator.ObjectsBlocked(With(level, new[] { new RoundBud(g, 19) })).Buds, Is.EqualTo(new[] { 0 }));
            Assert.That(RoundLevelValidator.ObjectsBlocked(level).Buds, Is.Empty);
            Assert.That(RoundLevelValidator.ObjectsBlocked(With(level, null)).Buds, Is.Empty);

            // the mechanic and its introductions (17 §9: L251 and L253)
            RoundLevel unnamed = new RoundLevel(level.Number, level.Width, level.Height, level.RowsBottomFirst, level.Pods, level.Tray, level.Entries, null,
                level.Capacity, level.Class, buds: level.Buds);
            Assert.That(RoundLevelValidator.ValidateDefinition(unnamed), Does.Contain(RoundLevelValidator.Mechanics), "a bud without its mechanic");
            Assert.That(RoundLevelValidator.ValidateDefinition(With(level, null).WithMechanics("bud")), Does.Contain(RoundLevelValidator.Mechanics), "the mechanic without a bud");
            Assert.That(RoundLevelValidator.IntroductionTable, Does.Contain(("bud", 251, 253)));
        }
    }

    internal static class RoundBudTestLevels
    {
        /// <summary>The same level with exactly <paramref name="mechanics"/>.</summary>
        public static RoundLevel WithMechanics(this RoundLevel level, params string[] mechanics) =>
            new RoundLevel(level.Number, level.Width, level.Height, level.RowsBottomFirst, level.Pods, level.Tray, level.Entries, level.Bridge,
                level.Capacity, level.Class, mechanics: mechanics, hiddenCells: level.HiddenCells, latches: level.Latches, channel: level.Channel,
                shutters: level.Shutters, repair: level.Repair, buds: level.Buds);
    }
}
