using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>The two challenge events' rules (the owner's word of 2026-12-29): <see cref="LuckyCatchGame"/>, one of three at a time, and <see cref="MovieNightGame"/>, four side by side.</summary>
    public sealed class ChallengeGamesTests
    {
        private static LuckyCatchGame Lucky(int n = 1) => new LuckyCatchGame("lucky-catch." + n, 638_000_000_000_000_000L);

        private static MovieNightGame Movie(int n = 1) => new MovieNightGame("movie-night." + n, 638_000_000_000_000_000L);

        private static LuckyCatchGame Again(LuckyCatchGame g) => LuckyCatchGame.Parse(g.Format())!;

        private static MovieNightGame Again(MovieNightGame g) => MovieNightGame.Parse(g.Format())!;

        [Test]
        public void EverySet_HasDifferentKinds_OneForLevelsAlone_AndOneInAMiniGame()
        {
            for (int run = 1; run <= 40; run++)
            {
                LuckyCatchGame g = Lucky(run);
                MovieNightGame m = Movie(run);
                var before = new List<ChallengeKind>();
                for (int round = 0; !g.Finished; round++)
                {
                    ChallengeKind[] kinds = g.Tasks.Select(t => t.Kind).ToArray();
                    Assert.That(kinds.Distinct().Count(), Is.EqualTo(LuckyCatchGame.Offers));
                    Assert.That(kinds.Any(ChallengePlan.ByLevels), Is.True, "a player with no mini-game on is never stuck");
                    Assert.That(kinds.Any(k => !ChallengePlan.ByLevels(k)), Is.True);
                    Assert.That(kinds.Intersect(before), Is.Empty, "all three are new");
                    Assert.That(g.Tasks.Select(t => t.Reward), Is.EqualTo(LuckyCatchGame.Fishes));
                    before = kinds.ToList();
                    Assert.That(g.Pick(round % 3), Is.True);
                    g.Count(g.Tasks[g.Active].Kind, int.MaxValue);
                    Assert.That(g.Catch(), Is.Not.Null);
                }

                while (!m.Finished)
                {
                    Assert.That(m.Tasks.Select(t => t.Kind).Distinct().Count(), Is.EqualTo(MovieNightGame.PerThing));
                    Assert.That(m.Tasks.Count(t => ChallengePlan.ByLevels(t.Kind)), Is.InRange(2, 3));
                    for (int i = 0; i < MovieNightGame.PerThing; i++)
                    {
                        m.Count(m.Tasks[i].Kind, int.MaxValue);
                        m.Claim(i);
                    }
                }
            }
        }

        [Test]
        public void OnlyThePickedChallengeCounts_AndSwitchLosesItsCount()
        {
            LuckyCatchGame g = Lucky();
            Assert.That(g.Tasks.All(t => !g.Count(t.Kind, 1)), Is.True, "nothing counts before a pick");
            Assert.That(g.Switch(1), Is.False, "there is nothing to switch from");
            Assert.That(g.Pick(2), Is.True);
            Assert.That(g.Pick(0), Is.False, "a second one is a switch, asked about first");
            Assert.That(g.Count(g.Tasks[0].Kind, 1), Is.False);
            Assert.That(g.Count(g.Tasks[2].Kind, 1), Is.True);
            Assert.That(g.Progress, Is.EqualTo(1));
            Assert.That(g.Switch(2), Is.False);
            Assert.That(g.Switch(0), Is.True);
            Assert.That((g.Active, g.Progress), Is.EqualTo((0, 0)));
            Assert.That(g.Switch(2), Is.True);
            Assert.That(g.Progress, Is.Zero, "going back does not bring the count back");
        }

        [Test]
        public void ADoneChallenge_WaitsForItsFish_AndBringsThreeNewOnes()
        {
            LuckyCatchGame g = Lucky();
            g.Pick(1);
            ChallengeTask task = g.Tasks[1];
            Assert.That(g.Catch(), Is.Null);
            g.Count(task.Kind, task.Target + 5);
            Assert.That((g.Done, g.Progress), Is.EqualTo((true, task.Target)));
            Assert.That(g.Switch(0), Is.False, "a done one is not given away");
            ChallengeKind[] before = g.Tasks.Select(t => t.Kind).ToArray();
            LuckyCatchResult won = g.Catch()!;
            Assert.That((won.Task, won.From, won.To, won.Chests.Count), Is.EqualTo((task, 0, 5, 0)));
            Assert.That((g.Active, g.Progress, g.Round, g.Fish), Is.EqualTo((LuckyCatchGame.None, 0, 1, 5)));
            Assert.That(g.Tasks.Select(t => t.Kind).Intersect(before), Is.Empty);
            Assert.That(g.Catch(), Is.Null, "the fish is caught once");
        }

        [Test]
        public void TheFishReachEachChestOnce_AndTheRedOneEndsIt()
        {
            LuckyCatchGame g = Lucky(7);
            var chests = new List<int>();
            for (int n = 0; !g.Finished; n++)
            {
                Assert.That(n, Is.LessThan(10));
                g = Again(g);
                g.Pick(2);
                g = Again(g);
                g.Count(g.Tasks[2].Kind, int.MaxValue);
                g = Again(g);
                chests.AddRange(g.Catch()!.Chests);
            }

            Assert.That(chests, Is.EqualTo(new[] { 0, 1, 2 }));
            Assert.That(g.Fish, Is.EqualTo(LuckyCatchGame.Goal), "never past the last chest");
            Assert.That(g.Pick(0) || g.Count(g.Tasks[0].Kind, 1), Is.False);
            Assert.That(Enumerable.Range(0, 3).Select(k => g.ChestKey("p", k)).Distinct().Count(), Is.EqualTo(3));
            Assert.That(LuckyCatchGame.Chests.Count, Is.EqualTo(LuckyCatchGame.ChestAt.Count));
        }

        [Test]
        public void AllFourCountSideBySide_AndAThingComesWithTheLastClaim()
        {
            MovieNightGame g = Movie(3);
            for (int thing = 0; thing < MovieNightGame.Things; thing++)
            {
                Assert.That(g.Got, Is.EqualTo(thing));
                ChallengeTask[] tasks = g.Tasks.ToArray();
                Assert.That(tasks.Select((t, i) => g.Claim(i)), Is.All.Null, "nothing to claim yet");
                foreach (ChallengeTask t in tasks)
                {
                    Assert.That(g.Count(t.Kind, t.Target), Is.True);
                    Assert.That(g.Count(t.Kind, 1), Is.False, "full");
                }

                g = Again(g);
                Assert.That(g.AnyReady, Is.True);
                Assert.That(new[] { g.Claim(3), g.Claim(1), g.Claim(1), g.Claim(0) }, Is.EqualTo(new int?[] { -1, -1, null, -1 }));
                g = Again(g);
                Assert.That((g.ClaimedCount, g.Claimed(2)), Is.EqualTo((3, false)));
                Assert.That(g.Claim(2), Is.EqualTo(thing));
                if (!g.Finished)
                {
                    Assert.That((g.ClaimedCount, g.AnyReady), Is.EqualTo((0, false)), "the next list");
                }

                g = Again(g);
            }

            Assert.That((g.Finished, g.AnyReady), Is.EqualTo((true, false)));
            Assert.That(g.Count(g.Tasks[0].Kind, 5) || g.Claim(0) != null, Is.False);
        }

        [Test]
        public void ASetIsTheSameAfterARestart_AndOtherLaunchesHaveOtherSets()
        {
            Assert.That(Again(Lucky(4)).Tasks, Is.EqualTo(Lucky(4).Tasks));
            Assert.That(Enumerable.Range(1, 20).Select(n => string.Join(",", Lucky(n).Tasks.Select(t => t.Kind))).Distinct().Count(), Is.GreaterThan(10));
            Assert.That(Enumerable.Range(1, 60).SelectMany(n => Lucky(n).Tasks.Select(t => t.Kind)).Distinct().Count(), Is.EqualTo(Enum.GetValues(typeof(ChallengeKind)).Length), "every kind comes up");
        }

        [Test]
        public void ABrokenFile_IsNoGame()
        {
            Assert.That(LuckyCatchGame.Parse(Array.Empty<string>()), Is.Null);
            Assert.That(LuckyCatchGame.Parse(Lucky().Format().Take(7)), Is.Null);
            Assert.That(LuckyCatchGame.Parse(Lucky().Format().Select(l => l.Replace("start=6", "start=-"))), Is.Null);
            Assert.That(MovieNightGame.Parse(Movie().Format().Select(l => l.Replace("got=0", "got=9"))), Is.Null);
            Assert.That(MovieNightGame.Parse(Movie().Format().Take(5)), Is.Null);
            LuckyCatchGame odd = LuckyCatchGame.Parse(Lucky().Format().Select(l => l.Replace("active=0", "active=9").Replace("fish=0", "fish=99")))!;
            Assert.That((odd.Active, odd.Fish), Is.EqualTo((LuckyCatchGame.None, LuckyCatchGame.Goal)));
            Assert.That(ChallengeTask.Parse("3:5:1"), Is.Null);
            Assert.That(ChallengeTask.Parse("Cubes:0:1"), Is.Null);

            // A list written as wholly claimed without its thing: the last mark goes, so the thing can still be had.
            MovieNightGame half = Movie();
            foreach (ChallengeTask t in half.Tasks)
            {
                half.Count(t.Kind, t.Target);
            }

            MovieNightGame mended = MovieNightGame.Parse(half.Format().Select(l => l.Replace(":open", ":claimed")))!;
            Assert.That((mended.ClaimedCount, mended.Claim(3)), Is.EqualTo((3, (int?)0)));
        }
    }
}
