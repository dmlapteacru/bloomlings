using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Bloomlings.Core.Rounds;
using NUnit.Framework;

namespace Bloomlings.Core.Tests.Rounds
{
    /// <summary>
    /// Twig's repair of the fifth place (rules 17 §8 «Twig Ремонт пятого места», the owner's wave plan of 2026-12-13; spec
    /// 006 FR-071; <c>tools/rounds/README.md</c> «Repair»): the C# port against the reference engine on the fixture's
    /// <c>repairs</c> cases (written by <c>Fixtures/export-reference.cjs</c>: the small level of
    /// <c>tools/rounds/test/repair.test.mjs</c> and placed levels given a repair by a fixed rule), plus what the fixture
    /// cannot show: four places at the start, the repair with all four full, the place added at the right with nothing
    /// moved, a restored snapshot, the validator's refusals, Bloom Burst and Extra Slot.
    /// </summary>
    public class RoundRepairTests
    {
        private static IEnumerable<string> Cases() => RoundTestLevels.ReferenceRepairCases.Select(c => c.GetProperty("name").GetString()!).ToArray();

        private static RoundLevel LevelOf(JsonElement c) => RoundTestLevels.FromDefinition(1, c.GetProperty("definition"));

        private static RoundLevel Small(string name = "small") => LevelOf(RoundTestLevels.ReferenceRepairCase(name));

        [Test]
        public void TheFixtureHoldsTheSmallLevelAndThreePlacedLevels()
        {
            Assert.That(Cases(), Is.EqualTo(new[] { "small", "small-early", "small-D", "L0005+repair", "L0013+repair", "L0028+repair" }));
        }

        [TestCaseSource(nameof(Cases))]
        public void TheDefinitionIsValid(string name)
        {
            RoundLevel level = LevelOf(RoundTestLevels.ReferenceRepairCase(name));
            Assert.That(RoundLevelValidator.ValidateDefinition(level), Is.Empty);
            Assert.That(level.Mechanics, Does.Contain("repair"));
            RoundState s = RoundRules.Create(level);
            Assert.That(s.Slots, Has.Length.EqualTo(4), "four places at the start");
            Assert.That(s.Broken, Is.True);
            Assert.That(s.RepairLeft, Is.EqualTo(level.Repair!.Count));
        }

        [TestCaseSource(nameof(Cases))]
        public void TheSolutionMatchesTheReferenceLog(string name)
        {
            JsonElement c = RoundTestLevels.ReferenceRepairCase(name);
            List<string> lines = RoundReferenceTests.CheckSolution(c, LevelOf(c), name);
            var marks = new List<string>();
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].Contains(" repair ", StringComparison.Ordinal))
                {
                    marks.Add(i > 0 ? lines[i - 1] : string.Empty);
                    marks.Add(lines[i]);
                }
            }

            Assert.That(marks, Is.EqualTo(c.GetProperty("marks").EnumerateArray().Select(x => x.GetString()!)));
            if (c.TryGetProperty("lines", out JsonElement all))
            {
                Assert.That(lines, Is.EqualTo(all.EnumerateArray().Select(x => x.GetString()!)), "the whole canonical log");
            }
        }

        [TestCaseSource(nameof(Cases))]
        public void TheRouteOnARunningClockEndsTheSame(string name)
        {
            JsonElement c = RoundTestLevels.ReferenceRepairCase(name);
            RoundReferenceTests.CheckTimed(c, LevelOf(c), name);
        }

        [TestCaseSource(nameof(Cases))]
        public void RandomGamesEndTheSame(string name)
        {
            JsonElement c = RoundTestLevels.ReferenceRepairCase(name);
            RoundReferenceTests.CheckRandom(c, LevelOf(c), name);
        }

        [TestCaseSource(nameof(Cases))]
        public void ThePatientSolverAgrees(string name)
        {
            JsonElement c = RoundTestLevels.ReferenceRepairCase(name);
            RoundReferenceTests.CheckSolver(c, LevelOf(c));
        }

        [Test]
        public void ARepairLevelStartsWithFourPlacesWhateverTheCallerAsks()
        {
            RoundLevel level = Small();
            Assert.That(level.Capacity, Is.EqualTo(5), "the definition's capacity is the full row");
            Assert.That(RoundRules.Create(level, 5).Slots, Has.Length.EqualTo(4));
            Assert.That(RoundRules.Create(level, 3).Slots, Has.Length.EqualTo(4));
            Assert.That(new RoundTimeline(level).FreeSlots, Is.EqualTo(4));
        }

        [Test]
        public void FourFullPlacesWithNoWorkThatReachesTheCountJam()
        {
            var t = new RoundTimeline(Small());
            foreach (int p in new[] { 1, 2, 3, 4 })
            {
                Assert.That(t.Commit(RoundAction.Tap(p)).Accepted, Is.True);
            }

            t.AdvanceUntilIdle();
            Assert.That(t.State.Slots, Is.EqualTo(new[] { 1, 2, 3, 4 }));
            Assert.That(t.Status, Is.EqualTo(RoundStatus.Jammed));
        }

        [Test]
        public void TheCountReachedWithFourFullPlacesAddsTheFifthAtTheRightAndNothingMoves()
        {
            RoundLevel level = Small();
            var t = new RoundTimeline(level);
            foreach (int p in new[] { 1, 2, 3, 0 })
            {
                Assert.That(t.Commit(RoundAction.Tap(p)).Accepted, Is.True);
            }

            Assert.That(t.State.Slots, Is.EqualTo(new[] { 1, 2, 3, 0 }));
            Assert.That(RoundRules.Check(t.State, RoundAction.Tap(4)), Is.Not.EqualTo(RoundRefusal.None), "no fifth place yet");
            var events = new List<RoundEvent>();
            var left = new List<int>();
            while (t.Pending && t.State.Broken)
            {
                t.Advance(50_000);
                foreach (RoundEvent e in t.LastEvents)
                {
                    events.Add(e);
                    if (e.Type == RoundEventType.Clear && t.State.Broken)
                    {
                        left.Add(t.State.RepairLeft);
                    }
                }
            }

            int k = events.FindIndex(e => e.Type == RoundEventType.Repair);
            Assert.That(k, Is.GreaterThan(0));
            string grid = string.Concat(level.RowsBottomFirst);
            Assert.That(events.Take(k).Count(e => e.Type == RoundEventType.Clear && grid[e.Cell] == 'A'), Is.EqualTo(level.Repair!.Count), "the count's A clears, the last one just before the repair");
            Assert.That(grid[events[k - 1].Cell], Is.EqualTo('A'), "the tenth A clear repairs it");
            Assert.That(events[k - 1].Type, Is.EqualTo(RoundEventType.Clear));
            Assert.That(events[k].At, Is.EqualTo(events[k - 1].At));
            Assert.That(events[k].Slot, Is.EqualTo(4));
            Assert.That(RoundEvents.Line(events[k]), Is.EqualTo(events[k].At + " repair slot=4"));
            Assert.That(left.Distinct(), Is.EqualTo(Enumerable.Range(1, level.Repair.Count - 1).Select(i => level.Repair.Count - i)), "the count shown falls with each A clear");
            Assert.That(t.State.Slots, Has.Length.EqualTo(5));
            Assert.That(t.State.Slots.Take(4), Is.EqualTo(new[] { 1, 2, 3, 0 }), "every pod keeps its place");
            Assert.That(t.State.Slots[4], Is.EqualTo(-1));
            Assert.That(t.State.RepairLeft, Is.EqualTo(0));
            Assert.That(t.Commit(RoundAction.Tap(4)).Accepted, Is.True, "the fifth place takes the next pod");
            Assert.That(t.State.Slots[4], Is.EqualTo(4));
        }

        [Test]
        public void ARestoredSnapshotKeepsThePlacesAndRefusesPlacesThatDisagreeWithTheBoard()
        {
            RoundLevel level = Small();
            var t = new RoundTimeline(level);
            t.Commit(RoundAction.Tap(0));
            t.Advance(1_000);
            RoundSnapshot before = t.Snapshot();
            t.AdvanceUntilIdle();
            RoundSnapshot after = t.Snapshot();
            Assert.That(after.Slots, Has.Length.EqualTo(5));

            var u = new RoundTimeline(level);
            u.Restore(before);
            Assert.That(u.State.Slots, Has.Length.EqualTo(4));
            Assert.That(u.State.Broken, Is.True);
            u.Restore(after);
            Assert.That(u.State.Slots, Has.Length.EqualTo(5));
            Assert.That(u.State.Broken, Is.False);
            Assert.That(RoundEvents.Signature(u), Is.EqualTo(RoundEvents.Signature(t)));
        }

        [Test]
        public void BloomBurstCellsOfTheMaterialCountAndRepairRightAfterTheShutters()
        {
            RoundLevel level = Small();
            var t = new RoundTimeline(level);
            t.Commit(RoundAction.Tap(0));
            RoundCommitResult burst = RoundBoosters.BloomBurst(t, 'A');
            Assert.That(burst.Accepted, Is.True);
            int k = burst.Events.ToList().FindIndex(e => e.Type == RoundEventType.Repair);
            Assert.That(k, Is.GreaterThan(0), "the burst's A cells are work done: the fifth place is repaired right after it");
            Assert.That(burst.Events[k - 1].Type, Is.EqualTo(RoundEventType.BurstClear));
            Assert.That(t.State.Slots, Has.Length.EqualTo(5));
        }

        [Test]
        public void ExtraSlotBeforeTheRepairAddsItsPlaceAndTheRepairTheSixth()
        {
            RoundLevel level = Small();
            var t = new RoundTimeline(level);
            Assert.That(RoundBoosters.ExtraSlot(t).Accepted, Is.True);
            Assert.That(t.State.Slots, Has.Length.EqualTo(5));
            Assert.That(t.State.Broken, Is.True, "Extra Slot repairs nothing");
            t.Commit(RoundAction.Tap(0));
            RoundSnapshot early = t.Snapshot();
            t.AdvanceUntilIdle();
            Assert.That(t.State.Slots, Has.Length.EqualTo(6));
            Assert.That(t.State.Broken, Is.False);
            Assert.That(RoundBoosters.CanExtraSlot(t), Is.EqualTo(RoundRefusal.AlreadyUsed));

            var u = new RoundTimeline(level);
            u.Restore(early);
            Assert.That(u.State.Broken, Is.True, "five places with Extra Slot used: the fifth still broken");
        }

        [Test]
        public void TheValidatorRefusesABadRepairAndOneThatCanNeverBeReached()
        {
            RoundLevel level = Small();
            Assert.That(RoundLevelValidator.ValidateDefinition(level), Is.Empty);
            RoundLevel With(RoundRepair? repair, IReadOnlyList<string>? mechanics = null) => new RoundLevel(
                level.Number, level.Width, level.Height, level.RowsBottomFirst, level.Pods, level.Tray, level.Entries, null, level.Capacity,
                level.Class, mechanics: mechanics ?? level.Mechanics, repair: repair);
            Assert.That(RoundLevelValidator.ValidateDefinition(With(new RoundRepair('G', 3))), Does.Contain(RoundLevelValidator.Repair), "no G on the board");
            Assert.That(RoundLevelValidator.ValidateDefinition(With(new RoundRepair('A', 0))), Does.Contain(RoundLevelValidator.Repair));
            Assert.That(RoundLevelValidator.ValidateDefinition(With(new RoundRepair('A', 15))), Does.Contain(RoundLevelValidator.Repair), "more than its 14 cells");
            Assert.That(RoundLevelValidator.ValidateDefinition(With(new RoundRepair('D', 3))), Is.Empty);
            Assert.That(RoundLevelValidator.ValidateDefinition(With(null)), Does.Contain(RoundLevelValidator.Mechanics), "a repair mechanic without a repair");
            Assert.That(RoundLevelValidator.IntroductionTable, Does.Contain(("repair", 201, 203)));

            // D walled in for good: its count can never be reached
            var rows = new[] { "AAAAAAAAA", "A#######A", "A#AAAAA#A", "A#A###A#A", "A#A#D#A#A", "A#A###A#A", "A#AAAAA#A", "A#######A", "AAAAAAAAA" };
            var walled = new RoundLevel(1, 9, 9, rows, new[] { new RoundPod('A', 47), new RoundPod('A', 1), new RoundPod('D', 1) }, new IReadOnlyList<int>[] { new[] { 0 }, new[] { 1, 2 } },
                new[] { 4 }, mechanics: new[] { "repair" }, repair: new RoundRepair('D', 1));
            Assert.That(RoundLevelValidator.ValidateDefinition(walled), Does.Contain(RoundLevelValidator.RepairCountUnreachable));
        }
    }
}
