using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Rounds;
using Bloomlings.Pipeline.Rounds;
using NUnit.Framework;

namespace Bloomlings.Pipeline.Tests.Rounds
{
    /// <summary>
    /// The game's round levels (<c>content/game/rounds/</c>) replay exactly as the reference engine recorded them in their
    /// conformance fixtures (T032, SC-001, SC-002), and a one-millisecond change of the release lag is caught with the
    /// level and the first differing window named (T033, SC-005). They sit here rather than in the content tests because
    /// the replay lives in the pipeline (<see cref="RoundReplayConformance"/>).
    /// </summary>
    // The levels are replayed side by side on every core: a replay reads its own level and keeps its work arrays per thread.
    [TestFixture]
    [Parallelizable(ParallelScope.Children)]
    public class RoundConformanceTests
    {
        private static string RepositoryRoot
        {
            get
            {
                DirectoryInfo? dir = new DirectoryInfo(AppContext.BaseDirectory);
                while (dir != null && !File.Exists(Path.Combine(dir.FullName, "core", "Bloomlings.sln")))
                {
                    dir = dir.Parent;
                }

                return dir?.FullName ?? throw new DirectoryNotFoundException("Repository root not found.");
            }
        }

        private static readonly Lazy<RoundContent> GameRounds = new Lazy<RoundContent>(() =>
            RoundContent.Load(Path.Combine(RepositoryRoot, "content", "game", "rounds")));

        // A level that `rounds validate` or an earlier run of this test replayed with these very rules is not replayed again.
        private static readonly Lazy<RoundReplayMemory> Memory = new Lazy<RoundReplayMemory>(() => RoundReplayMemory.OfThisComputer());

        private static IEnumerable<int> Levels()
        {
            string folder = Path.Combine(RepositoryRoot, "content", "game", "rounds", RoundContent.LevelsFolder);
            return Directory.Exists(folder)
                ? Directory.GetFiles(folder, "L*.json").Select(f => int.Parse(Path.GetFileNameWithoutExtension(f).Substring(1))).OrderBy(n => n)
                : Enumerable.Empty<int>();
        }

        private static (RoundLevel Level, RoundProof Proof, RoundConformanceFixture Fixture) Set(int number)
        {
            RoundContent content = GameRounds.Value;
            Assert.That(content.Issues.Where(i => i.IsError), Is.Empty, "the game's round content reads cleanly");
            return (content.Levels[number].Value!, content.Proofs[number].Value!, content.Fixtures[number].Value!);
        }

        [Test]
        public void TheGameHasRoundLevels()
        {
            Assert.That(Levels(), Is.Not.Empty, "content/game/rounds/levels holds the transferred round levels");
        }

        [TestCaseSource(nameof(Levels))]
        public void TheLevel_ReplaysAsTheReference(int number)
        {
            (_, RoundProof proof, RoundConformanceFixture fixture) = Set(number);
            RoundContent content = GameRounds.Value;

            IReadOnlyList<string> errors = Memory.Value.Check(
                new RoundReplayConformance(), content.Levels[number], content.Proofs[number], content.Fixtures[number], out bool replayed);

            // tools/checks/run.mjs counts these lines.
            if (!replayed)
            {
                TestContext.Out.WriteLine("unchanged since its replay");
            }

            Assert.That(errors, Is.Empty, string.Join("\n", errors));
            Assert.That(fixture.Games.Count, Is.EqualTo(proof.RandomTest.Runs), "every random game of the proof is in the fixture");
            Assert.That(fixture.RandomWins, Is.EqualTo(proof.RandomTest.Wins), "the fixture's wins are the proof's");
        }

        [Test]
        public void ABridgeLevelsRandomGames_BuildOnlyItsTestBridge_AndDifferWithoutTheRestriction()
        {
            // rules 17 §5 as amended on 2026-10-30: a bridge level's class test plays its best bridge only
            int[] restricted = Levels().Where(n => Set(n).Proof.RandomTest.Bridge.HasValue).ToArray();
            Assume.That(restricted, Is.Not.Empty, "no transferred level restricts its random test to one bridge");
            foreach (int number in restricted)
            {
                (_, RoundProof proof, RoundConformanceFixture fixture) = Set(number);
                Assert.That(fixture.RandomBridge, Is.EqualTo(proof.RandomTest.Bridge), $"L{number:0000}: the fixture names the proof's bridge");
            }

            // That each of these games builds only its bridge is part of the replay above (RoundReplayConformance), which plays
            // them all; here the restriction itself is shown to matter, up to the first game it changes.
            bool anyDiffers = restricted.Any(number =>
            {
                (RoundLevel level, _, RoundConformanceFixture fixture) = Set(number);
                return Enumerable.Range(0, fixture.Games.Count).Any(n =>
                {
                    uint seed = RoundRandomPolicy.SeedOf(fixture.RandomSeedBase, n);
                    RoundRandomGame kept = RoundRandomPolicy.Play(level, seed, RoundRandomPolicy.KeepBridge(fixture.RandomBridge));
                    RoundRandomGame free = RoundRandomPolicy.Play(level, seed);
                    return free.EndUs != kept.EndUs || RoundEvents.SignatureHash(free.Timeline) != RoundEvents.SignatureHash(kept.Timeline);
                });
            });

            Assert.That(anyDiffers, Is.True, "leaving the restriction out changes some random game");
        }

        [Test]
        public void AChangedReleaseLag_FailsAndNamesTheLevelAndTheWindow()
        {
            var broken = new RoundReplayConformance(new RoundProfile(releaseLag: 299_000));
            foreach (int number in Levels())
            {
                (RoundLevel level, RoundProof proof, RoundConformanceFixture fixture) = Set(number);
                IReadOnlyList<string> errors = broken.Check(level, proof, fixture);
                if (errors.Count > 0)
                {
                    Assert.That(errors[0], Does.StartWith("L" + number.ToString("0000") + " solution window "));
                    Assert.That(errors[0], Does.Contain("differ"));
                    return;
                }
            }

            Assert.Fail("A release lag of 299 ms replayed every level unchanged.");
        }
    }
}
