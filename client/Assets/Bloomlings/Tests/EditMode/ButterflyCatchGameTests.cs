using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>Butterfly Catch's rules, variant B (the owner's V2 demo of 2026-12-19; the plan's addendum 02 §3, game 16).</summary>
    public class ButterflyCatchGameTests
    {
        private static SlingshotStage Coins(int amount) =>
            new SlingshotStage(Array.Empty<string>(), Array.Empty<string>(), SlingshotRewardKind.Coins, amount);

        /// <summary>A throw whose net held <paramref name="ids"/>, the bee flags taken from the meadow as the page would.</summary>
        private static ButterflyThrowOutcome Throw(ButterflyCatchGame game, params int[] ids) =>
            game.Throw(ids, ids.Select(game.IsBee).ToArray());

        private static int[] ButterflyIds(ButterflyCatchGame game) => game.Insects.Where(i => !i.Bee).Select(i => i.Id).ToArray();

        private static int FirstBee(ButterflyCatchGame game) => game.Insects.First(i => i.Bee).Id;

        /// <summary>Catches every butterfly of the meadow one throw each.</summary>
        private static void CatchAll(ButterflyCatchGame game)
        {
            foreach (int id in ButterflyIds(game))
            {
                Assert.That(Throw(game, id).Result, Is.EqualTo(ButterflyThrowResult.Caught));
            }
        }

        private static void AssertLaidOut(ButterflyMeadow meadow, IReadOnlyList<ButterflyInsect> insects)
        {
            Assert.That(insects.Count, Is.EqualTo(meadow.Butterflies + meadow.Bees));
            for (int i = 0; i < insects.Count; i++)
            {
                ButterflyInsect insect = insects[i];
                Assert.That(insect.Id, Is.EqualTo(i), "ids are the places");
                Assert.That(insect.Bee, Is.EqualTo(i >= meadow.Butterflies), "the butterflies first, then the bees");
                Assert.That(insect.X, Is.InRange(ButterflyField.FlightLeft, ButterflyField.FlightRight), "inside the flight's box");
                Assert.That(insect.Y, Is.InRange(ButterflyField.FlightTop, ButterflyField.FlightBottom), "inside the flight's box");
                Assert.That(insect.Seed, Is.Not.EqualTo(0u));
                for (int k = 0; k < i; k++)
                {
                    float dx = insects[k].X - insect.X, dy = insects[k].Y - insect.Y;
                    Assert.That(Math.Sqrt((dx * dx) + (dy * dy)), Is.GreaterThanOrEqualTo(ButterflyCatchGame.Spacing), "insects " + k + " and " + i + " apart");
                }
            }

            Assert.That(insects.Select(i => i.Seed).Distinct().Count(), Is.EqualTo(insects.Count), "each insect its own seed");
            int[] counts = insects.Where(i => !i.Bee).GroupBy(i => i.Color).Select(g => g.Count()).ToArray();
            if (meadow.Butterflies <= 6)
            {
                Assert.That(counts.All(c => c == 1), Is.True, "no colour twice while fewer than seven");
            }
            else
            {
                Assert.That(counts.Length, Is.EqualTo(6), "all six colours");
                Assert.That(counts.Max() - counts.Min(), Is.LessThanOrEqualTo(1), "as even as can be");
            }
        }

        [Test]
        public void TheMeadows_HoldFourSixAndEightButterflies_WithOneTwoAndThreeBees()
        {
            Assert.That(ButterflyMeadows.All.Select(m => m.Butterflies), Is.EqualTo(new[] { 4, 6, 8 }));
            Assert.That(ButterflyMeadows.All.Select(m => m.Bees), Is.EqualTo(new[] { 1, 2, 3 }));
            IReadOnlyList<SlingshotStage> rewards = ButterflyMeadows.Rewards(ButterflyMeadows.All);
            Assert.That(rewards.Select(r => r.Reward), Is.EqualTo(new[] { SlingshotRewardKind.Coins, SlingshotRewardKind.Booster, SlingshotRewardKind.Chest }));
            Assert.That(rewards.Select(r => r.Amount), Is.EqualTo(new[] { 50, 1, 300 }));
            Assert.That(rewards[1].Booster, Is.EqualTo("shuffle"));
            Assert.That(rewards.All(r => r.Upper.Length == 0 && r.Lower.Length == 0), Is.True);
            Assert.That(ButterflyMeadows.All.Select(m => m.Seed).Distinct().Count(), Is.EqualTo(3), "each meadow its own seed");
        }

        [Test]
        public void AMeadow_TakesOneToTwelveButterflies_AndUpToFourBees()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new ButterflyMeadow(0, 0, 1u, Coins(1)));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ButterflyMeadow(13, 0, 1u, Coins(1)));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ButterflyMeadow(1, -1, 1u, Coins(1)));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ButterflyMeadow(1, 5, 1u, Coins(1)));
            Assert.Throws<ArgumentNullException>(() => new ButterflyMeadow(1, 0, 1u, null!));
            Assert.That(new ButterflyMeadow(12, 4, 1u, Coins(1)).Insects, Is.EqualTo(16));
            Assert.Throws<ArgumentException>(() => new ButterflyCatchGame(Array.Empty<ButterflyMeadow>()));
        }

        [Test]
        public void ALayout_IsTheSameFromItsSeed_InsideTheBox_Spaced_AndItsColoursSpread()
        {
            var meadows = new List<ButterflyMeadow>(ButterflyMeadows.All);
            for (uint seed = 0; seed < 40; seed++)
            {
                meadows.Add(new ButterflyMeadow(12, 4, seed, Coins(1)));
                meadows.Add(new ButterflyMeadow(1 + (int)(seed % 12), (int)(seed % 5), seed * 7919u, Coins(1)));
            }

            foreach (ButterflyMeadow meadow in meadows)
            {
                IReadOnlyList<ButterflyInsect> insects = ButterflyCatchGame.Layout(meadow);
                AssertLaidOut(meadow, insects);
                IReadOnlyList<ButterflyInsect> again = ButterflyCatchGame.Layout(meadow);
                Assert.That(again.Select(i => (i.Id, i.Bee, i.Color, i.X, i.Y, i.Seed)), Is.EqualTo(insects.Select(i => (i.Id, i.Bee, i.Color, i.X, i.Y, i.Seed))), "the same seed, the same meadow");
            }

            foreach (ButterflyMeadow meadow in ButterflyMeadows.All)
            {
                Assert.That(ButterflyCatchGame.Layout(meadow).Select(i => (i.X, i.Y)), Is.Not.EqualTo(ButterflyCatchGame.Layout(meadow, 0).Select(i => (i.X, i.Y))), "scattered, not the fallback grid");
            }

            IReadOnlyList<ButterflyInsect> a = ButterflyCatchGame.Layout(new ButterflyMeadow(8, 3, 37u, Coins(1)));
            IReadOnlyList<ButterflyInsect> b = ButterflyCatchGame.Layout(new ButterflyMeadow(8, 3, 38u, Coins(1)));
            Assert.That(a.Select(i => (i.X, i.Y)), Is.Not.EqualTo(b.Select(i => (i.X, i.Y))), "another seed, another meadow");
            Assert.That(a.Select(i => i.Seed), Is.Not.EqualTo(b.Select(i => i.Seed)));
        }

        [Test]
        public void ALayoutWithoutRoom_FallsBackToASpacedGrid()
        {
            foreach ((int butterflies, int bees) in new[] { (1, 0), (2, 0), (3, 1), (6, 2), (8, 3), (12, 4) })
            {
                var meadow = new ButterflyMeadow(butterflies, bees, 99u, Coins(1));
                IReadOnlyList<ButterflyInsect> grid = ButterflyCatchGame.Layout(meadow, 0);
                AssertLaidOut(meadow, grid);
                Assert.That(ButterflyCatchGame.Layout(meadow, 0).Select(i => (i.X, i.Y)), Is.EqualTo(grid.Select(i => (i.X, i.Y))), "the grid is deterministic too");
            }
        }

        [Test]
        public void TheGame_LaysOutTheMeadowItIsOn()
        {
            var game = new ButterflyCatchGame();
            Assert.That(game.Meadows, Is.SameAs(ButterflyMeadows.All));
            Assert.That(game.Meadow, Is.EqualTo(0));
            Assert.That(game.Current, Is.SameAs(ButterflyMeadows.All[0]));
            Assert.That(game.Insects.Select(i => (i.X, i.Y, i.Seed)), Is.EqualTo(ButterflyCatchGame.Layout(game.Current).Select(i => (i.X, i.Y, i.Seed))));
            Assert.That((game.Nets, game.Thrown, game.Caught, game.Butterflies, game.ButterfliesLeft), Is.EqualTo((ButterflyCatchGame.StartNets, 0, 0, 4, 4)));
            Assert.That((game.MeadowDone, game.AllDone, game.CanThrow, game.BonusCoins), Is.EqualTo((false, false, true, 0)));
        }

        [Test]
        public void AThrow_SpendsOneNet_AndTheQueueMovesOn()
        {
            var game = new ButterflyCatchGame();
            var expected = new[] { NetShape.Oval, NetShape.Triangle, NetShape.Circle, NetShape.Square, NetShape.Diamond, NetShape.Oval, NetShape.Triangle };
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.That(game.Net, Is.EqualTo(expected[i]));
                Assert.That(game.NextNet, Is.EqualTo(ButterflyNets.At(i + 1)));
                ButterflyThrowOutcome miss = Throw(game);
                Assert.That((miss.Result, miss.Net, miss.Caught, miss.Bees, miss.Bonus), Is.EqualTo((ButterflyThrowResult.Missed, expected[i], 0, 0, 0)));
                Assert.That(game.Nets, Is.EqualTo(ButterflyCatchGame.StartNets - i - 1), "exactly one net a throw");
                Assert.That(game.Thrown, Is.EqualTo(i + 1));
            }
        }

        [Test]
        public void ARefusedThrow_SpendsNothing()
        {
            var game = new ButterflyCatchGame();
            while (game.Nets > 0)
            {
                Throw(game);
            }

            Assert.That(game.CanThrow, Is.False, "no net");
            int thrown = game.Thrown;
            NetShape net = game.Net;
            ButterflyThrowOutcome refused = Throw(game, 0);
            Assert.That((refused.Result, refused.Net, refused.Caught), Is.EqualTo((ButterflyThrowResult.Refused, net, 0)));
            Assert.That((game.Nets, game.Thrown, game.Caught, game.IsCaught(0)), Is.EqualTo((0, thrown, 0, false)));

            game.AddNets(10);
            CatchAll(game);
            Assert.That(game.MeadowDone, Is.True);
            int nets = game.Nets;
            thrown = game.Thrown;
            refused = Throw(game, FirstBee(game));
            Assert.That((refused.Result, refused.MeadowDone, refused.AllDone), Is.EqualTo((ButterflyThrowResult.Refused, true, false)), "the meadow already done");
            Assert.That((game.Nets, game.Thrown), Is.EqualTo((nets, thrown)));
        }

        [Test]
        public void ACaughtButterfly_CountsOnce()
        {
            var game = new ButterflyCatchGame();
            ButterflyThrowOutcome caught = Throw(game, 0, 0);
            Assert.That((caught.Result, caught.Caught, caught.Bonus), Is.EqualTo((ButterflyThrowResult.Caught, 1, 0)), "a repeated id counts once");
            Assert.That((game.Caught, game.ButterfliesLeft, game.IsCaught(0), game.IsCaught(1)), Is.EqualTo((1, 3, true, false)));
            ButterflyThrowOutcome again = Throw(game, 0);
            Assert.That((again.Result, again.Caught), Is.EqualTo((ButterflyThrowResult.Missed, 0)), "already caught");
            Assert.That(game.Caught, Is.EqualTo(1));
            Assert.That(game.Nets, Is.EqualTo(ButterflyCatchGame.StartNets - 2), "the miss still spent its net");
        }

        [Test]
        public void ABee_FreesTheWholeCatch_AndSpendsTheNet()
        {
            var game = new ButterflyCatchGame(new[] { new ButterflyMeadow(6, 2, 5u, Coins(1)) });
            int bee = FirstBee(game);
            ButterflyThrowOutcome freed = Throw(game, 0, bee, 1, 2);
            Assert.That((freed.Result, freed.Caught, freed.Freed, freed.Bees, freed.Bonus), Is.EqualTo((ButterflyThrowResult.Freed, 0, 3, 1, 0)));
            Assert.That((game.Caught, game.IsCaught(0), game.IsCaught(1), game.IsCaught(2)), Is.EqualTo((0, false, false, false)), "nothing caught");
            Assert.That((game.Nets, game.Thrown, game.BonusCoins), Is.EqualTo((ButterflyCatchGame.StartNets - 1, 1, 0)), "the net spent, no bonus");

            Throw(game, 3);
            ButterflyThrowOutcome partly = Throw(game, 3, 4, bee + 1);
            Assert.That((partly.Result, partly.Freed, partly.Bees), Is.EqualTo((ButterflyThrowResult.Freed, 1, 1)), "an already caught one is not freed");
            Assert.That((game.Caught, game.IsCaught(3), game.IsCaught(4)), Is.EqualTo((1, true, false)), "one caught before stays caught");
        }

        [Test]
        public void BeesAlone_AreAMiss_AndNeverCaught()
        {
            var game = new ButterflyCatchGame(new[] { new ButterflyMeadow(2, 2, 3u, Coins(1)) });
            int bee = FirstBee(game);
            ButterflyThrowOutcome bees = Throw(game, bee, bee + 1, bee);
            Assert.That((bees.Result, bees.Bees, bees.Caught, bees.Freed), Is.EqualTo((ButterflyThrowResult.Missed, 2, 0, 0)));
            Assert.That((game.IsCaught(bee), game.IsCaught(bee + 1), game.Caught), Is.EqualTo((false, false, 0)));
            Assert.That(game.Nets, Is.EqualTo(ButterflyCatchGame.StartNets - 1));
        }

        [Test]
        public void TheGroupBonus_IsTenCoinsForEachButterflyBeyondTheFirst()
        {
            var game = new ButterflyCatchGame(new[] { new ButterflyMeadow(6, 1, 5u, Coins(1)) });
            Assert.That(Throw(game, 0).Bonus, Is.EqualTo(0), "none for one");
            ButterflyThrowOutcome two = Throw(game, 1, 2);
            Assert.That((two.Result, two.Caught, two.Bonus), Is.EqualTo((ButterflyThrowResult.Caught, 2, ButterflyCatchGame.BonusPerExtra)));
            ButterflyThrowOutcome three = Throw(game, 3, 4, 5);
            Assert.That((three.Caught, three.Bonus), Is.EqualTo((3, 2 * ButterflyCatchGame.BonusPerExtra)));
            Assert.That(game.BonusCoins, Is.EqualTo(30));
            Assert.That((two.Bonus, three.Bonus), Is.EqualTo((10, 20)), "the prototype's test values");
        }

        [Test]
        public void TheLastButterfly_FinishesTheMeadow_AndTheNextOneIsLaidOutAfterThePassage()
        {
            var game = new ButterflyCatchGame();
            Assert.That(game.NextMeadow(), Is.False, "not before the meadow is done");
            Assert.That(game.Meadow, Is.EqualTo(0));

            int[] ids = ButterflyIds(game);
            for (int i = 0; i < ids.Length - 1; i++)
            {
                Assert.That(Throw(game, ids[i]).MeadowDone, Is.False);
            }

            ButterflyThrowOutcome last = Throw(game, ids[^1]);
            Assert.That((last.Result, last.MeadowDone, last.AllDone), Is.EqualTo((ButterflyThrowResult.Caught, true, false)));
            Assert.That((game.MeadowDone, game.ButterfliesLeft, game.CanThrow, game.Meadow), Is.EqualTo((true, 0, false, 0)), "it waits for the passage");

            int nets = game.Nets, thrown = game.Thrown;
            Assert.That(game.NextMeadow(), Is.True);
            Assert.That((game.Meadow, game.Butterflies, game.Insects.Count), Is.EqualTo((1, 6, 8)));
            Assert.That(game.Insects.Select(i => (i.X, i.Y)), Is.EqualTo(ButterflyCatchGame.Layout(ButterflyMeadows.All[1]).Select(i => (i.X, i.Y))));
            Assert.That((game.Caught, game.MeadowDone, game.IsCaught(0)), Is.EqualTo((0, false, false)), "its catches cleared");
            Assert.That((game.Nets, game.Thrown), Is.EqualTo((nets, thrown)), "no cost; the queue goes on");
        }

        [Test]
        public void TheLastMeadowDone_IsAllDone()
        {
            var game = new ButterflyCatchGame();
            game.AddNets(20);
            for (int meadow = 0; meadow < game.MeadowCount; meadow++)
            {
                Assert.That(game.Meadow, Is.EqualTo(meadow));
                Assert.That(game.AllDone, Is.False);
                CatchAll(game);
                if (meadow < game.MeadowCount - 1)
                {
                    Assert.That(game.NextMeadow(), Is.True);
                }
            }

            Assert.That((game.MeadowDone, game.AllDone, game.CanThrow), Is.EqualTo((true, true, false)));
            Assert.That(game.NextMeadow(), Is.False, "no meadow after the last");
            Assert.That(game.Meadow, Is.EqualTo(game.MeadowCount - 1));
            ButterflyThrowOutcome refused = Throw(game, 0);
            Assert.That((refused.Result, refused.AllDone), Is.EqualTo((ButterflyThrowResult.Refused, true)));
        }

        [Test]
        public void TheTestRefill_ComesOnlyWithNoNetLeft_AndAWinsTokensAddNets()
        {
            var game = new ButterflyCatchGame();
            Assert.That(game.Refill(), Is.False, "nets still in stock");
            Assert.That(game.Nets, Is.EqualTo(ButterflyCatchGame.StartNets));
            while (game.Nets > 0)
            {
                Throw(game);
            }

            Assert.That(game.Refill(), Is.True);
            Assert.That(game.Nets, Is.EqualTo(ButterflyCatchGame.TestNets));
            Assert.That(game.Refill(), Is.False, "once the stock is empty only");

            game.AddNets(3);
            Assert.That(game.Nets, Is.EqualTo(ButterflyCatchGame.TestNets + 3));
            game.AddNets(-7);
            Assert.That(game.Nets, Is.EqualTo(ButterflyCatchGame.TestNets + 3), "no negative gift");
        }

        [Test]
        public void Restart_PlaysAgainFromTheFirstMeadow_TheNetsStay()
        {
            var game = new ButterflyCatchGame();
            CatchAll(game);
            Throw(game);
            game.NextMeadow();
            Throw(game, 0, 1);
            Assert.That((game.Meadow, game.BonusCoins), Is.EqualTo((1, 10)));
            int nets = game.Nets;

            game.Restart();
            Assert.That((game.Meadow, game.Caught, game.Thrown, game.Net, game.BonusCoins, game.Nets), Is.EqualTo((0, 0, 0, NetShape.Oval, 0, nets)));
            Assert.That(game.Insects.Select(i => (i.X, i.Y)), Is.EqualTo(ButterflyCatchGame.Layout(ButterflyMeadows.All[0]).Select(i => (i.X, i.Y))));
            Assert.That((game.IsCaught(0), game.MeadowDone, game.CanThrow), Is.EqualTo((false, false, true)));
        }

        [Test]
        public void IdsOutOfRange_AreIgnored_AndTheBeeFlagsAreTheMeadows()
        {
            var game = new ButterflyCatchGame();
            ButterflyThrowOutcome caught = game.Throw(new[] { -1, 99, game.Insects.Count, 0 }, new[] { false, true, true, false });
            Assert.That((caught.Result, caught.Caught, caught.Bees), Is.EqualTo((ButterflyThrowResult.Caught, 1, 0)), "a stray id is no bee");
            Assert.That((game.IsCaught(-1), game.IsCaught(99), game.IsCaught(0)), Is.EqualTo((false, false, true)));

            ButterflyThrowOutcome stray = game.Throw(new[] { -5 }, new[] { false });
            Assert.That((stray.Result, game.Nets), Is.EqualTo((ButterflyThrowResult.Missed, ButterflyCatchGame.StartNets - 2)), "a throw of strays is a miss and spends its net");

            int bee = FirstBee(game);
            ButterflyThrowOutcome flagsIgnored = game.Throw(new[] { 1, bee }, Array.Empty<bool>());
            Assert.That((flagsIgnored.Result, flagsIgnored.Freed, flagsIgnored.Bees), Is.EqualTo((ButterflyThrowResult.Freed, 1, 1)), "the bee is known from the meadow");
            Assert.That(game.Throw(new[] { 1 }, new[] { true }).Result, Is.EqualTo(ButterflyThrowResult.Caught), "a wrong flag makes no bee");
        }
    }
}
