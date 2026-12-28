using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Bloomlings.Core.Rounds;
using NUnit.Framework;

namespace Bloomlings.Core.Tests.Rounds
{
    /// <summary>
    /// Bloom's seed (rules 17 §8 «Bloom Семечко», the owner, 2026-12-28: «Берём росток и грядки, начинай правила в движке»;
    /// spec 006 FR-074; <c>tools/rounds/README.md</c> «Seed»): the C# port against the reference engine on the fixture's
    /// <c>seeds</c> cases (written by <c>Fixtures/export-reference.cjs</c>: the hand-made levels of
    /// <c>tools/rounds/perf/toys.mjs</c> and placed levels given a seed by a fixed rule), plus what the fixture cannot show:
    /// the refusals while the choice is open, the time standing still, a state's own copy, a restored snapshot, the
    /// boosters and the validator's refusals.
    /// </summary>
    public class RoundSeedTests
    {
        private static IEnumerable<string> Cases() => RoundTestLevels.ReferenceSeedCases.Select(c => c.GetProperty("name").GetString()!).ToArray();

        private static RoundLevel LevelOf(JsonElement c) => RoundTestLevels.FromDefinition(1, c.GetProperty("definition"));

        /// <summary>
        /// The toy: pods 0 R 7, 1 B 7, 2 A 4, 3 G 4 and the capsule 4 G 6; columns [0, 3], [1], [2]; the seed of pod 0 for the
        /// first or the second column.
        /// </summary>
        private static RoundLevel Toy(string name = "seed") => LevelOf(RoundTestLevels.ReferenceSeedCase(name));

        private static RoundTimeline Live(RoundLevel level, params RoundAction[] actions)
        {
            var t = new RoundTimeline(level);
            foreach (RoundAction a in actions)
            {
                RoundCommitResult r = t.Commit(a);
                Assert.That(r.Accepted, Is.True, a + ": " + r.Reason);
            }

            return t;
        }

        private static RoundAction Tap(int pod) => RoundAction.Tap(pod);

        private static RoundAction Plant(int seed, int column) => RoundAction.Plant(seed, column);

        /// <summary>Plays to the next rest or choice in small steps.</summary>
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

        private static int[] Tops(RoundState s) => Enumerable.Range(0, s.Columns.Length).Select(s.TopOf).ToArray();

        private static RoundLevel With(RoundLevel level, IReadOnlyList<RoundSeed>? seeds, IReadOnlyList<RoundPod>? pods = null,
            IReadOnlyList<IReadOnlyList<int>>? tray = null, IReadOnlyList<RoundLatch>? latches = null)
        {
            var mechanics = new List<string>();
            if (latches != null && latches.Count > 0)
            {
                mechanics.Add("latch");
            }

            if (seeds != null && seeds.Count > 0)
            {
                mechanics.Add("seed");
            }

            return new RoundLevel(level.Number, level.Width, level.Height, level.RowsBottomFirst, pods ?? level.Pods, tray ?? level.Tray, level.Entries,
                null, level.Capacity, level.Class, mechanics: mechanics, latches: latches, seeds: seeds);
        }

        [Test]
        public void TheFixtureHoldsTheToysAndThreePlacedLevels()
        {
            Assert.That(Cases(), Is.EqualTo(new[]
            {
                "seed", "seed right", "seed pair", "seed latch", "seed open latch", "seed link", "seed jam", "seed all", "seed well", "L0005+seed", "L0013+seed", "L0028+seed",
            }));
        }

        [TestCaseSource(nameof(Cases))]
        public void TheDefinitionIsValid_AndTheCapsuleStandsInNoColumn(string name)
        {
            RoundLevel level = LevelOf(RoundTestLevels.ReferenceSeedCase(name));

            // the jam toy plays with four places (the engine's own test adapter), which the game's validator refuses by itself
            List<string> errors = RoundLevelValidator.ValidateDefinition(level);
            Assert.That(errors, Is.EqualTo(name == "seed jam" ? new[] { RoundLevelValidator.CapacityFive } : Array.Empty<string>()));
            Assert.That(level.Mechanics, Does.Contain("seed"));
            RoundState s = RoundRules.Create(level);
            Assert.That(s.Seed, Is.All.EqualTo(RoundSeedStage.Growing));
            Assert.That(s.RipeSeed, Is.EqualTo(-1));
            foreach (RoundSeed seed in level.Seeds)
            {
                Assert.That(s.ColumnOf[seed.Child], Is.EqualTo(-1));
                Assert.That(level.Tray.SelectMany(c => c), Does.Not.Contain(seed.Child).And.Contain(seed.Parent));
                Assert.That(RoundRules.Check(s, Tap(seed.Child)), Is.EqualTo(RoundRefusal.NotExposed));
                Assert.That(RoundRules.Check(s, Plant(0, seed.Columns[0])), Is.EqualTo(RoundRefusal.SeedNotRipe));
            }
        }

        [TestCaseSource(nameof(Cases))]
        public void TheSolutionMatchesTheReferenceLog(string name)
        {
            JsonElement c = RoundTestLevels.ReferenceSeedCase(name);
            RoundLevel level = LevelOf(c);
            List<string> lines = RoundReferenceTests.CheckSolution(c, level, name);
            string[] kinds = { " channelReady", " channelOpen ", " shutterOpen ", " budOpen ", " repair ", " wellOpen ", " seedRipe ", " plant " };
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
            Assert.That(lines.Count(m => m.Contains(" seedRipe ", StringComparison.Ordinal)), Is.EqualTo(level.Seeds.Count), "every seed ripens once");
            Assert.That(lines.Count(m => m.Contains(" plant ", StringComparison.Ordinal)), Is.EqualTo(level.Seeds.Count), "and is planted once");
            if (c.TryGetProperty("lines", out JsonElement all))
            {
                Assert.That(lines, Is.EqualTo(all.EnumerateArray().Select(x => x.GetString()!)), "the whole canonical log");
            }
        }

        [TestCaseSource(nameof(Cases))]
        public void TheRouteOnARunningClockEndsTheSame(string name)
        {
            JsonElement c = RoundTestLevels.ReferenceSeedCase(name);
            RoundReferenceTests.CheckTimed(c, LevelOf(c), name);
        }

        [TestCaseSource(nameof(Cases))]
        public void RandomGamesEndTheSame(string name)
        {
            JsonElement c = RoundTestLevels.ReferenceSeedCase(name);
            RoundReferenceTests.CheckRandom(c, LevelOf(c), name);
        }

        [TestCaseSource(nameof(Cases))]
        public void ThePatientSolverAgrees(string name)
        {
            JsonElement c = RoundTestLevels.ReferenceSeedCase(name);
            RoundReferenceTests.CheckSolver(c, LevelOf(c));
        }

        [Test]
        public void WhileTheChoiceIsOpenTheTimeStandsStillAndNothingElseIsTaken()
        {
            RoundTimeline t = Live(Toy(), Tap(2), Tap(0));
            List<RoundEvent> events = Run(t);
            RoundEvent ripe = events.Single(e => e.Type == RoundEventType.SeedRipe);
            Assert.That(ripe.At, Is.EqualTo(events.Last(e => e.Type == RoundEventType.Clear && e.Pod == 0).At), "at the clear that ends its parent's work");
            Assert.That((ripe.Seed, ripe.Pod), Is.EqualTo((0, 4)));
            Assert.That((t.Choosing, t.Pending, t.Status, t.Now), Is.EqualTo((true, false, RoundStatus.Playing, ripe.At)));
            Assert.That(t.Couriers, Is.Not.Empty, "the last ones are still on their way");

            string before = RoundEvents.Signature(t);
            Assert.That(t.Advance(5_000_000), Is.False);
            Assert.That(t.AdvanceUntilIdle(), Is.False);
            Assert.That(RoundEvents.Signature(t), Is.EqualTo(before), "no step ran, the time did not move");

            Assert.That(t.Legal(), Is.EqualTo(new[] { Plant(0, 0), Plant(0, 1) }));
            Assert.That(t.Check(Tap(1)), Is.EqualTo(RoundRefusal.PlantFirst));
            Assert.That(t.Check(Plant(0, 2)), Is.EqualTo(RoundRefusal.SeedColumn));
            Assert.That(t.Check(Plant(1, 0)), Is.EqualTo(RoundRefusal.SeedNotRipe));
            Assert.That(new[] { RoundRefusal.PlantFirst, RoundRefusal.SeedNotRipe, RoundRefusal.SeedColumn }.Select(RoundRules.ReasonText),
                Is.EqualTo(new[] { "plant-first", "seed-not-ripe", "seed-column" }), "the reference's words");

            // no booster either
            Assert.That(RoundBoosters.CanExtraSlot(t), Is.EqualTo(RoundRefusal.PlantFirst));
            Assert.That(RoundBoosters.CanShuffle(t), Is.EqualTo(RoundRefusal.PlantFirst));
            Assert.That(RoundBoosters.CanReturn(t, 0), Is.EqualTo(RoundRefusal.PlantFirst));
            Assert.That(RoundBoosters.CanBloomBurst(t, 'B'), Is.EqualTo(RoundRefusal.PlantFirst));

            RoundCommitResult planted = t.Commit(Plant(0, 1));
            Assert.That(planted.Events.Select(RoundEvents.Line), Is.EqualTo(new[] { ripe.At + " plant seed=0 pod=4 column=1" }));
            Assert.That((t.Choosing, t.Pending, t.Now), Is.EqualTo((false, true, ripe.At)));
            Assert.That(Tops(t.State), Is.EqualTo(new[] { 3, 4, -1 }), "before the column's top");
            Assert.That(t.State.Waiting(1), Is.EqualTo(new[] { 4, 1 }));
            Assert.That(t.State.WaitingCount(1), Is.EqualTo(2));
            Assert.That(t.State.ColumnOf[4], Is.EqualTo(1));
            Run(t);
            Assert.That(t.Couriers, Is.Empty);
        }

        [Test]
        public void SeveralRipeAtOneMomentArePlantedOneAfterAnother_TheLaterBeforeTheEarlier()
        {
            RoundTimeline t = Live(Toy("seed pair"), Tap(0), Tap(1));
            RoundEvent[] ripe = Run(t).Where(e => e.Type == RoundEventType.SeedRipe).ToArray();
            Assert.That(ripe.Select(e => e.Seed), Is.EqualTo(new[] { 0, 1 }));
            Assert.That(ripe[0].At, Is.EqualTo(ripe[1].At));
            Assert.That(t.Commit(Plant(1, 0)).Reason, Is.EqualTo("seed-not-ripe"), "in seed order");
            Assert.That(t.Commit(Plant(0, 0)).Accepted, Is.True);
            Assert.That(t.Pending, Is.False, "the next one waits already");
            Assert.That(t.Commit(Plant(1, 0)).Accepted, Is.True);
            Assert.That(t.State.Waiting(0).Take(2), Is.EqualTo(new[] { 5, 4 }));
            Assert.That(t.Pending, Is.True);
        }

        [Test]
        public void BeforeAClosedLatchTheCapsuleMayBeLaunched_TheLatchOpensOnlyOnceOnTop()
        {
            RoundLevel level = Toy("seed latch");
            RoundTimeline t = Live(level, Tap(0));
            Assert.That(t.State.TopLatchOf(1), Is.EqualTo(0));
            Run(t);
            t.Commit(Plant(0, 1));
            Assert.That((t.State.TopOf(1), t.State.TopLatchOf(1)), Is.EqualTo((4, -1)), "its top is a pod now");
            t.Commit(Tap(1));
            Assert.That(Run(t).Any(e => e.Type == RoundEventType.LatchOpen), Is.False, "the key is reached, the latch is under the capsule");
            RoundCommitResult launch = t.Commit(Tap(4));
            Assert.That(launch.Events.Single(e => e.Type == RoundEventType.LatchOpen).At, Is.EqualTo(t.Now));
            Assert.That(t.State.TopOf(1), Is.EqualTo(2));
        }

        [Test]
        public void TheStagesArePartOfTheSignature_AndACloneKeepsItsOwn()
        {
            RoundLevel level = Toy();
            RoundState s = RoundRules.Create(level);
            Assert.That(s.Signature(), Does.EndWith("|0|,,|Playing"), "the stages and the planted capsules before the status");
            RoundState copy = s.Clone();
            copy.Seed![0] = RoundSeedStage.Ripe;
            copy.Front![1].Add(4);
            Assert.That(s.Seed, Is.EqualTo(new[] { RoundSeedStage.Growing }));
            Assert.That(s.Front![1], Is.Empty);
            Assert.That(copy.Signature(), Does.EndWith("|1|,4,|Playing"));
            Assert.That(RoundRules.Create(Toy("seed latch")).Signature(), Does.EndWith("|0|,,|1|Playing"), "a capsule may cover a latch, so the latches are told too");

            RoundLevel plain = RoundTestLevels.Content(5);
            RoundState without = RoundRules.Create(plain);
            Assert.That((without.Seed, without.Front, without.RipeSeed), Is.EqualTo(((RoundSeedStage[]?)null, (List<int>[]?)null, -1)));
            Assert.That(without.Waiting(0), Is.EqualTo(plain.Tray[0]));
        }

        [Test]
        public void NoTailBeforeTheCapsuleIsLaunched_AndTheCommandTextRoundTrips()
        {
            RoundLevel toy = Toy();
            RoundLevel level = With(toy, toy.Seeds, tray: new[] { new[] { 0 }, new[] { 1 }, new[] { 2 }, new[] { 3 } });
            RoundTimeline t = Live(level, Tap(1), Tap(2), Tap(3), Tap(0));
            Assert.That((t.State.QueueEmpty, t.Tail), Is.EqualTo((false, false)), "a capsule is still to come");
            Run(t);
            t.Commit(Plant(0, 1));
            Assert.That(t.Tail, Is.False, "planted, not launched");
            Run(t);
            Assert.That(t.Status, Is.EqualTo(RoundStatus.Playing));
            t.Commit(Tap(4));
            Assert.That(t.Tail, Is.True);
            Run(t);
            Assert.That(t.Status, Is.EqualTo(RoundStatus.Won));

            RoundInput input = RoundInput.Plant(1, 2, 99);
            Assert.That(input.ToString(), Is.EqualTo("plant seed=1 column=2 at=99"));
            Assert.That(RoundInput.Parse(input.ToString()).Action, Is.EqualTo((RoundAction?)Plant(1, 2)));
            Assert.That((input.At(5).Seed, input.At(5).Value, input.At(5).AtUs), Is.EqualTo((1, 2, 5L)));
            Assert.That(Plant(0, 1), Is.Not.EqualTo(Plant(1, 1)));
            Assert.That(Plant(1, 2).ToString(), Is.EqualTo("plant seed=1 column=2"));
        }

        [Test]
        public void ARestoredSnapshotGoesOnTheSame_GrowingRipeAndPlanted()
        {
            foreach (string name in new[] { "seed", "seed pair", "seed latch", "seed well" })
            {
                JsonElement c = RoundTestLevels.ReferenceSeedCase(name);
                RoundLevel level = LevelOf(c);
                var seen = new HashSet<RoundSeedStage>();
                var t = new RoundTimeline(level);
                foreach (RoundAction a in c.GetProperty("route").EnumerateArray().Select(RoundTestLevels.Action))
                {
                    Assert.That(t.Commit(a).Accepted, Is.True);
                    for (int g = 0; ; g++)
                    {
                        RoundTimeline u = RoundTimeline.FromSnapshot(level, t.Snapshot());
                        Assert.That(RoundEvents.Signature(u), Is.EqualTo(RoundEvents.Signature(t)), name);
                        Assert.That((u.Choosing, u.Pending, u.Status), Is.EqualTo((t.Choosing, t.Pending, t.Status)));
                        if (g % 4 == 0)
                        {
                            Assert.That(RoundEvents.Text(Run(u)), Is.EqualTo(RoundEvents.Text(Run(t.Copy()))), name + ": it goes on the same");
                        }

                        seen.Add(t.State.Seed![0]);
                        if (!t.Pending)
                        {
                            break;
                        }

                        t.Advance(400_000);
                    }
                }

                Assert.That(t.Status, Is.EqualTo(RoundStatus.Won));
                Assert.That(seen, Is.EquivalentTo(new[] { RoundSeedStage.Growing, RoundSeedStage.Ripe, RoundSeedStage.Planted }), name);
            }

            // a snapshot of a level without the seed is refused, and the other way round
            RoundLevel toy = Toy();
            RoundLevel plain = With(toy, null, tray: new[] { new[] { 0, 3 }, new[] { 4, 1 }, new[] { 2 } });
            Assert.Throws<ArgumentException>(() => new RoundTimeline(plain).Restore(new RoundTimeline(toy).Snapshot()));
            Assert.Throws<ArgumentException>(() => new RoundTimeline(toy).Restore(new RoundTimeline(plain).Snapshot()));
        }

        [Test]
        public void TheSearchGoesOnFromTheWorkUnderWay()
        {
            // A and G still work when R's seed ripens: both columns from one state, each with the same couriers under way
            RoundLevel toy = Toy();
            RoundLevel level = With(toy, toy.Seeds, new[] { new RoundPod('R', 2), new RoundPod('B', 7), new RoundPod('A', 4), new RoundPod('G', 10), new RoundPod('R', 5) },
                new[] { new[] { 1, 2 }, new[] { 0 }, new[] { 3 } });
            Assert.That(RoundLevelValidator.ValidateDefinition(level), Is.Empty);
            RoundTimeline t = Live(level, Tap(3), Tap(0));
            RoundState rest = RoundSolver.Rest(t);
            Assert.That(rest.RipeSeed, Is.EqualTo(0));
            Assert.That(t.Couriers.Any(j => j.Clear > t.Now), Is.True, "work is under way");
            int all = RoundRules.Create(level).Board.Count(c => c >= 0);
            foreach (int column in new[] { 0, 1 })
            {
                RoundState next = RoundSolver.Step(rest, Plant(0, column))!;
                Assert.That(next.Board.Count(c => c >= 0), Is.EqualTo(all - 12), "nothing of it is lost");
                Assert.That(next.TopOf(column), Is.EqualTo(4));
            }

            Assert.That(rest.RipeSeed, Is.EqualTo(0), "the state itself is left as it was");
            Assert.That(new RoundSolver().Route(level).Win, Is.True);
        }

        [Test]
        public void ReturnPutsAPodOnTopOfWhatItsColumnHolds_PlantedCapsulesToo()
        {
            // the toy with its G closed in by B and A: a G pod waits in its place until they are gone
            RoundLevel toy = Toy();
            string[] rows = { "#####.#####", "#.........#", "#.BBBBBBB.#", "#.AGGGGGA.#", "#.AGGGGGA.#", "#.BBBBBBB.#", "#.RRRRRRR.#", "#.........#", "###########" };
            var level = new RoundLevel(1, 11, rows.Length, rows,
                new[] { new RoundPod('R', 7), new RoundPod('B', 14), new RoundPod('A', 4), new RoundPod('G', 4), new RoundPod('G', 6) },
                new[] { new[] { 0 }, new[] { 3, 1 }, new[] { 2 } }, toy.Entries, mechanics: new[] { "seed" }, seeds: toy.Seeds);
            Assert.That(RoundLevelValidator.ValidateDefinition(level), Is.Empty);
            RoundTimeline t = Live(level, Tap(3), Tap(0));
            Run(t);
            Assert.That(t.Choosing, Is.True);
            t.Commit(Plant(0, 1));
            Run(t);
            Assert.That(t.State.Slots, Does.Contain(3), "G waits for its cells");
            Assert.That(RoundBoosters.Return(t, 3).Accepted, Is.True);
            Assert.That(t.State.Waiting(1), Is.EqualTo(new[] { 3, 4, 1 }), "on top of the capsule planted there");

            // the capsule itself goes back to the column it was planted in
            Assert.That(t.Commit(Tap(3)).Accepted, Is.True);
            Assert.That(t.Commit(Tap(4)).Accepted, Is.True);
            Run(t);
            Assert.That(RoundBoosters.Return(t, 4).Accepted, Is.True);
            Assert.That(t.State.Waiting(1), Is.EqualTo(new[] { 4, 1 }));
            foreach (int p in new[] { 4, 1, 2 })
            {
                Assert.That(t.Commit(Tap(p)).Accepted, Is.True, "tap " + p);
                Run(t);
            }

            Assert.That(t.Status, Is.EqualTo(RoundStatus.Won));
        }

        [Test]
        public void ShuffleMovesAPlantedCapsuleToo_AndKeepsEveryPodOnce()
        {
            RoundTimeline t = Live(Toy(), Tap(0));
            Run(t);
            t.Commit(Plant(0, 0));
            Run(t);
            int[] before = Enumerable.Range(0, 3).SelectMany(c => t.State.Waiting(c)).ToArray();
            Assert.That(before, Is.EqualTo(new[] { 4, 3, 1, 2 }));
            RoundCommitResult r = RoundBoosters.Shuffle(t);
            Assert.That(r.Accepted, Is.True);
            int[] after = Enumerable.Range(0, 3).SelectMany(c => t.State.Waiting(c)).ToArray();
            Assert.That(after, Is.Not.EqualTo(before));
            Assert.That(after, Is.EquivalentTo(before));
            for (int c = 0; c < 3; c++)
            {
                Assert.That(t.State.Waiting(c).Select(p => t.State.ColumnOf[p]), Is.All.EqualTo(c));
            }

            Assert.DoesNotThrow(() => RoundTimeline.FromSnapshot(t.State.Level, t.Snapshot()));
        }

        [Test]
        public void ABurstThatEndsAParentsWorkRipensItsSeed_AndOneThatEndsACapsulesLeavesNothingToPlant()
        {
            // R's 7 cells burst before its pod was tapped: its whole work is done, the seed is ripe at once
            RoundTimeline t = new RoundTimeline(Toy());
            RoundCommitResult burst = RoundBoosters.BloomBurst(t, 'R');
            Assert.That(burst.Accepted, Is.True);
            Assert.That(burst.Events[burst.Events.Count - 1].Type, Is.EqualTo(RoundEventType.SeedRipe), "last of all its consequences");
            Assert.That(t.Choosing, Is.True);
            Assert.That(t.Commit(Plant(0, 1)).Accepted, Is.True);

            // G: the pod of the column first, then the capsule still in its seed; nothing is left to plant
            t = new RoundTimeline(Toy());
            Assert.That(RoundBoosters.BloomBurst(t, 'G').Accepted, Is.True);
            Assert.That((t.State.Remaining[3], t.State.Remaining[4]), Is.EqualTo((0, 0)));
            Assert.That(t.State.Seed, Is.EqualTo(new[] { RoundSeedStage.Planted }));
            foreach (int p in new[] { 2, 0, 1 })
            {
                Assert.That(t.Commit(Tap(p)).Accepted, Is.True);
                Assert.That(Run(t).Any(e => e.Type == RoundEventType.SeedRipe), Is.False);
            }

            Assert.That(t.Status, Is.EqualTo(RoundStatus.Won));
        }

        [Test]
        public void TheValidatorRefusesABadSeed()
        {
            RoundLevel level = Toy();
            RoundSeed good = level.Seeds[0];
            List<string> V(RoundSeed seed, IReadOnlyList<RoundPod>? pods = null) => RoundLevelValidator.ValidateDefinition(With(level, new[] { seed }, pods));
            string[] bad = { RoundLevelValidator.Seed };
            string[] badTray = { RoundLevelValidator.Seed, RoundLevelValidator.TrayPartition };
            RoundPod[] Pods(int i, Func<RoundPod, RoundPod> change) => level.Pods.Select((p, k) => k == i ? change(p) : p).ToArray();

            Assert.That(V(good), Is.Empty);
            Assert.That(RoundLevelValidator.ValidateDefinition(With(level, null)), Does.Contain(RoundLevelValidator.TrayPartition), "a pod in no column needs its seed");
            Assert.That(V(new RoundSeed(9, 4, good.Columns)), Is.EqualTo(bad), "a parent that is no pod");
            Assert.That(V(new RoundSeed(4, 4, good.Columns)), Is.EqualTo(bad), "its own capsule");
            Assert.That(V(new RoundSeed(0, 3, good.Columns)), Is.EquivalentTo(badTray), "a capsule that stands in a column");
            Assert.That(V(new RoundSeed(0, 4, new[] { 1, 1 })), Is.EqualTo(bad), "two different columns");
            Assert.That(V(new RoundSeed(0, 4, new[] { 1, 0 })), Is.EqualTo(bad), "the left one first");
            Assert.That(V(new RoundSeed(0, 4, new[] { 0, 3 })), Is.EqualTo(bad), "columns of the level");
            Assert.That(V(new RoundSeed(0, 4, new[] { 0 })), Is.EqualTo(bad), "two of them");
            Assert.That(V(good, Pods(4, p => new RoundPod(p.Code, p.Count, RoundMystery.Depth))), Does.Contain(RoundLevelValidator.Seed), "a shown capsule");
            Assert.That(V(good, Pods(0, p => new RoundPod(p.Code, p.Count, RoundMystery.Depth))), Does.Contain(RoundLevelValidator.Seed), "a shown parent");
            Assert.That(V(good, Pods(4, p => new RoundPod(p.Code, p.Count + 1))), Is.EqualTo(new[] { RoundLevelValidator.Accounting }), "the capsule's work counts");
            Assert.That(V(good, level.Pods.Select((p, i) => i < 2 ? new RoundPod(p.Code, p.Count, group: "x") : p).ToArray()), Does.Contain(RoundLevelValidator.Seed), "a single parent");
            Assert.That(RoundLevelValidator.ValidateDefinition(With(level, new[] { good, good })), Is.EquivalentTo(badTray), "no pod in two seeds");

            // a latch's key inside G, the G pod behind the latch: the capsule's G can be had only once its parent can
            RoundLevel latch = Toy("seed latch");
            List<string> L(int[][] tray, int a, int b) => RoundLevelValidator.ValidateDefinition(With(latch, new[] { new RoundSeed(0, 4, new[] { a, b }) }, tray: tray, latches: latch.Latches));
            Assert.That(L(new[] { new[] { 0 }, new[] { 1, 3 }, new[] { 2 } }, 1, 2), Is.Empty);
            Assert.That(L(new[] { new[] { 2 }, new[] { 0, 1, 3 } }, 0, 1), Is.Not.Empty, "its parent behind the latch");
        }

        [Test]
        public void ItIsIntroducedOnLevels451And453()
        {
            Assert.That(RoundLevelValidator.IntroductionTable.Single(t => t.Mechanic == "seed"), Is.EqualTo(("seed", 451, 453)));
        }
    }
}
