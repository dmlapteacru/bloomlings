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

        /// <summary>Catches every butterfly of the meadow still free, one throw each.</summary>
        private static void CatchAll(ButterflyCatchGame game)
        {
            foreach (int id in ButterflyIds(game).Where(id => !game.IsCaught(id)).ToArray())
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

        /// <summary>Whether an insect stands on one of the fallback grid's places (up to four columns over the flight's box).</summary>
        private static bool OnGrid(ButterflyMeadow meadow, ButterflyInsect insect)
        {
            int n = meadow.Butterflies + meadow.Bees, columns = Math.Min(n, 4), rows = (n + columns - 1) / columns;
            float width = ButterflyField.FlightRight - ButterflyField.FlightLeft, height = ButterflyField.FlightBottom - ButterflyField.FlightTop;
            bool column = Enumerable.Range(0, columns).Any(c => Math.Abs(insect.X - (columns == 1 ? ButterflyField.FlightLeft + (width / 2f) : ButterflyField.FlightLeft + (width * c / (columns - 1)))) < 0.01f);
            bool row = Enumerable.Range(0, rows).Any(r => Math.Abs(insect.Y - (rows == 1 ? ButterflyField.FlightTop + (height / 2f) : ButterflyField.FlightTop + (height * r / (rows - 1)))) < 0.01f);
            return column && row;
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
            Assert.Throws<ArgumentException>(() => new ButterflyCatchGame(new[] { new ButterflyMeadow(1, 0, 1u, Coins(1)), null! }), "no meadow missing");
        }

        [Test]
        public void TheGame_CopiesACallersMeadows()
        {
            var first = new ButterflyMeadow(1, 0, 1u, Coins(1));
            var second = new ButterflyMeadow(2, 1, 2u, Coins(2));
            var meadows = new List<ButterflyMeadow> { first, second };
            var game = new ButterflyCatchGame(meadows);
            meadows[1] = new ButterflyMeadow(9, 4, 3u, Coins(3));
            meadows.Add(new ButterflyMeadow(1, 0, 4u, Coins(4)));

            Assert.That(game.Meadows, Is.EqualTo(new[] { first, second }), "a later change to the list changes nothing");
            CatchAll(game);
            Assert.That(game.NextMeadow(), Is.True);
            Assert.That((game.Meadow, game.Current, game.Insects.Count), Is.EqualTo((1, second, 3)));
            CatchAll(game);
            Assert.That((game.AllDone, game.NextMeadow()), Is.EqualTo((true, false)));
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
                ButterflyInsect[] laid = ButterflyCatchGame.Lay(meadow, ButterflyCatchGame.LayoutTries, out bool scattered);
                Assert.That(scattered, Is.True, "the real meadows are scattered, never the fallback grid");
                Assert.That(laid.Select(i => (i.X, i.Y, i.Seed)), Is.EqualTo(ButterflyCatchGame.Layout(meadow).Select(i => (i.X, i.Y, i.Seed))), "Layout is that scatter");
                Assert.That(laid.All(i => OnGrid(meadow, i)), Is.False, "not every insect on the grid's places");
            }

            IReadOnlyList<ButterflyInsect> a = ButterflyCatchGame.Layout(new ButterflyMeadow(8, 3, 37u, Coins(1)));
            IReadOnlyList<ButterflyInsect> b = ButterflyCatchGame.Layout(new ButterflyMeadow(8, 3, 38u, Coins(1)));
            Assert.That(a.Select(i => (i.X, i.Y)), Is.Not.EqualTo(b.Select(i => (i.X, i.Y))), "another seed, another meadow");
            Assert.That(a.Select(i => i.Seed), Is.Not.EqualTo(b.Select(i => i.Seed)));
        }

        [Test]
        public void ALayoutWithoutRoom_FallsBackToASpacedGrid()
        {
            foreach ((int butterflies, int bees) in new[] { (1, 0), (2, 0), (3, 1), (5, 0), (6, 2), (8, 3), (12, 4) })
            {
                var meadow = new ButterflyMeadow(butterflies, bees, 99u, Coins(1));
                ButterflyInsect[] grid = ButterflyCatchGame.Lay(meadow, 0, out bool scattered);
                Assert.That(scattered, Is.False, "no try, the grid");
                AssertLaidOut(meadow, grid);
                Assert.That(grid.All(i => OnGrid(meadow, i)), Is.True, "every insect on a grid's place");
                Assert.That(grid.Select(i => (i.X, i.Y)).Distinct().Count(), Is.EqualTo(grid.Length), "each its own place");
                Assert.That(ButterflyCatchGame.Lay(meadow, 0, out _).Select(i => (i.X, i.Y)), Is.EqualTo(grid.Select(i => (i.X, i.Y))), "the grid is deterministic too");
            }
        }

        [Test]
        public void ALayout_IsPinned_SoThePreviewFramesKeepTheirMeadows()
        {
            // The layout's numbers (the xorshift, its mixes, the order the state is drawn in) are part of the game: the first
            // meadow and a full 12 + 4 one, as (x, y, colour, seed); a bee's colour is the default.
            AssertPinned(ButterflyMeadows.All[0], new[]
            {
                (204f, 513f, ButterflyColor.Green, 37280277u),
                (629f, 1277f, ButterflyColor.Blue, 916776317u),
                (591f, 982f, ButterflyColor.Gold, 4237392931u),
                (151f, 1138f, ButterflyColor.Orange, 2484105553u),
                (324f, 1216f, ButterflyColor.Orange, 2201074741u),
            });
            AssertPinned(new ButterflyMeadow(12, 4, 7u, Coins(1)), new[]
            {
                (473f, 1068f, ButterflyColor.Orange, 794113839u),
                (499f, 570f, ButterflyColor.Pink, 936987538u),
                (330f, 894f, ButterflyColor.Green, 1858727777u),
                (353f, 528f, ButterflyColor.Blue, 1913445066u),
                (296f, 1072f, ButterflyColor.Violet, 518935079u),
                (171f, 667f, ButterflyColor.Gold, 4151147154u),
                (566f, 1275f, ButterflyColor.Orange, 403245406u),
                (656f, 1087f, ButterflyColor.Pink, 2694861043u),
                (281f, 1288f, ButterflyColor.Green, 2335473836u),
                (593f, 714f, ButterflyColor.Blue, 1267290136u),
                (789f, 541f, ButterflyColor.Violet, 1486751612u),
                (728f, 1231f, ButterflyColor.Gold, 995469791u),
                (465f, 414f, ButterflyColor.Orange, 3446863603u),
                (349f, 725f, ButterflyColor.Orange, 4007159731u),
                (127f, 1305f, ButterflyColor.Orange, 3150918482u),
                (133f, 1065f, ButterflyColor.Orange, 2766652189u),
            });
        }

        private static void AssertPinned(ButterflyMeadow meadow, (float X, float Y, ButterflyColor Color, uint Seed)[] pinned)
        {
            ButterflyCatchGame.Lay(meadow, ButterflyCatchGame.LayoutTries, out bool scattered);
            Assert.That(scattered, Is.True);
            Assert.That(ButterflyCatchGame.Layout(meadow).Select(i => (i.X, i.Y, i.Color, i.Seed)), Is.EqualTo(pinned));
        }

        [Test]
        public void Layout_StaysAPlainMethodGroup()
        {
            // Compiles only while Layout has no overload that Select's indexed form would match too.
            IReadOnlyList<ButterflyInsect>[] layouts = ButterflyMeadows.All.Select(ButterflyCatchGame.Layout).ToArray();
            Assert.That(layouts.Select(l => l.Count), Is.EqualTo(new[] { 5, 8, 11 }));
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
            var expected = new[]
            {
                NetShape.Circle, NetShape.Capsule, NetShape.Triangle, NetShape.Heart, NetShape.Square, NetShape.Corner, NetShape.Star,
                NetShape.Oval, NetShape.Cross, NetShape.Hexagon, NetShape.Diamond, NetShape.Flower,
            };
            Assert.That(expected.Length, Is.EqualTo(ButterflyCatchGame.StartNets), "a whole round of the queue in the first stock");
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.That(game.Net, Is.EqualTo(expected[i]));
                Assert.That(game.NextNet, Is.EqualTo(ButterflyNets.At(i + 1)));
                ButterflyThrowOutcome miss = Throw(game);
                Assert.That((miss.Result, miss.Net, miss.Caught, miss.Bees, miss.Bonus), Is.EqualTo((ButterflyThrowResult.Missed, expected[i], 0, 0, 0)));
                Assert.That(game.Nets, Is.EqualTo(ButterflyCatchGame.StartNets - i - 1), "exactly one net a throw");
                Assert.That(game.Thrown, Is.EqualTo(i + 1));
            }

            Assert.That((game.Net, game.NextNet), Is.EqualTo((NetShape.Circle, NetShape.Capsule)), "round and round");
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
            Assert.That(game.NextMeadow(), Is.True);
            Throw(game, 0, 1);
            Assert.That((game.Meadow, game.BonusCoins, game.Caught), Is.EqualTo((1, 10, 2)));
            int nets = game.Nets;

            game.Restart();
            AssertRestarted(game, nets);
        }

        [Test]
        public void Restart_AfterTheLastMeadow_PlaysAgain()
        {
            var game = new ButterflyCatchGame();
            game.AddNets(20);
            CatchAll(game);
            Assert.That(game.NextMeadow(), Is.True);
            CatchAll(game);
            Assert.That(game.NextMeadow(), Is.True);
            Assert.That(Throw(game, 0, 1).Bonus, Is.EqualTo(ButterflyCatchGame.BonusPerExtra));
            CatchAll(game);
            Assert.That((game.AllDone, game.CanThrow, game.Meadow), Is.EqualTo((true, false, 2)));
            int nets = game.Nets;

            game.Restart();
            AssertRestarted(game, nets);
            Assert.That(game.AllDone, Is.False);
            Assert.That(Throw(game, 0).Result, Is.EqualTo(ButterflyThrowResult.Caught), "playable again");
        }

        private static void AssertRestarted(ButterflyCatchGame game, int nets)
        {
            Assert.That((game.Meadow, game.Current, game.Caught, game.Thrown, game.Net, game.BonusCoins, game.Nets), Is.EqualTo((0, ButterflyMeadows.All[0], 0, 0, NetShape.Circle, 0, nets)), "the nets stay");
            Assert.That(game.Insects.Select(i => (i.X, i.Y, i.Seed)), Is.EqualTo(ButterflyCatchGame.Layout(ButterflyMeadows.All[0]).Select(i => (i.X, i.Y, i.Seed))));
            Assert.That(game.Insects.Select(i => i.Id).Any(game.IsCaught), Is.False, "no catch left over");
            Assert.That((game.ButterfliesLeft, game.MeadowDone, game.CanThrow), Is.EqualTo((4, false, true)));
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

        [Test]
        public void ARelease_SpendsTheNetAtTheTap_AndItsLanding_DecidesTheCatch()
        {
            var game = new ButterflyCatchGame();
            int nets = game.Nets, thrown = game.Thrown;
            NetShape first = game.Net;
            Assert.That(game.Release(out NetShape net), Is.True);
            Assert.That(net, Is.EqualTo(first), "the queue's net leaves the hand");
            Assert.That((game.Nets, game.Thrown), Is.EqualTo((nets - 1, thrown + 1)), "spent at the tap, the queue on");
            Assert.That(game.Caught, Is.Zero, "nothing caught in the air");
            int butterfly = game.Insects.First(i => !i.Bee).Id;
            ButterflyThrowOutcome landed = game.Land(net, new[] { butterfly });
            Assert.That(landed.Result, Is.EqualTo(ButterflyThrowResult.Caught));
            Assert.That((game.Nets, game.Thrown, game.Caught), Is.EqualTo((nets - 1, thrown + 1, 1)), "the landing spends nothing more");
            ButterflyThrowOutcome missed = game.Throw(Array.Empty<int>());
            Assert.That(missed.Result, Is.EqualTo(ButterflyThrowResult.Missed), "a net landing on nothing misses");
            Assert.That(game.Nets, Is.EqualTo(nets - 2));
        }

        [Test]
        public void NoNet_IsReleased_WithoutStock()
        {
            var game = new ButterflyCatchGame();
            while (game.Nets > 0)
            {
                Assert.That(game.Release(out _), Is.True);
            }

            int thrown = game.Thrown;
            Assert.That(game.Release(out _), Is.False);
            Assert.That(game.Thrown, Is.EqualTo(thrown), "nothing spent");
        }
    }
}
