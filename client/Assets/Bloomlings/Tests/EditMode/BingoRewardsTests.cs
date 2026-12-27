using System;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Economy;
using Bloomlings.Client.Services.Save;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// A bingo's prizes paid (<see cref="BingoRewards"/>): each line and card once as it is won, the grand prize only by Collect, whatever restarts and failed
    /// writes come between.
    /// </summary>
    public class BingoRewardsTests
    {
        private static readonly BingoPlan Plan = BingoPlans.SummerFest;

        private static readonly string Me = new string('a', 32);

        private static BingoGame Won(string player, params int[] cells)
        {
            var game = new BingoGame(Plan, player);
            foreach (int cell in cells)
            {
                game.Win(cell);
            }

            return game;
        }

        [Test]
        public void ALine_IsPaidAsItIsWon_Once()
        {
            var disk = new EventDisk(Me);
            var rewards = new BingoRewards();
            int coins = disk.Save.Wallet.Petals;
            BingoGame game = Won(Me, 0, 1, 2);
            Assert.That(rewards.CreditReached(game, disk.Rewards), Is.True);
            Assert.That(disk.Writes, Is.EqualTo(0), "no line yet, nothing written");
            game.Win(3);
            rewards.CreditReached(game, disk.Rewards);
            Assert.That(disk.Save.Wallet.Petals - coins, Is.EqualTo(25));
            Assert.That(disk.Save.Purchases.Ledger.Single().ProductId, Is.EqualTo("event.summer_fest_2027.card1.row1"));
            rewards.CreditReached(game, disk.Rewards);
            disk.Relaunch();
            new BingoRewards().CreditReached(game, disk.Rewards);
            Assert.That(disk.Save.Wallet.Petals - coins, Is.EqualTo(25), "the page opened again, the app closed and opened: once");
        }

        [Test]
        public void ANewPlayer_AndAServerEconomy_ArePaidNothing()
        {
            var disk = new EventDisk(new string('b', 32));
            int coins = disk.Save.Wallet.Petals;
            BingoGame game = Won(Me, Enumerable.Range(0, 32).ToArray()).For(disk.Save.LocalPlayerId);
            Assert.That(new BingoRewards().CreditReached(game, disk.Rewards), Is.True);
            Assert.That((game.Wins, disk.Save.Wallet.Petals), Is.EqualTo((0, coins)));

            PlayerSave save = PlayerSave.CreateNew(Me, new DateTime(2027, 6, 18, 0, 0, 0, DateTimeKind.Utc));
            var server = new EventRewards(save, new EconomyService(save, EconomyConfig.Bundled, () => { }, new EventDisk.Server()), new EventDisk.FixedClock(), () => { });
            BingoGame all = Won(Me, Enumerable.Range(0, 64).ToArray());
            var rewards = new BingoRewards();
            Assert.That(rewards.CreditReached(all, server), Is.True);
            all.Open();
            all.Grand.Choose(BingoPlans.SummerAvatars[0]);
            Assert.That(rewards.Collect(all, server), Is.EqualTo(EventCredit.Unavailable));
            Assert.That(all.Grand.State, Is.EqualTo(MakeoverFinale.Completed));
            Assert.That(save.Purchases.Ledger, Is.Empty);
        }

        [Test]
        public void TheGrandPrize_WaitsForCollect_AndIsPaidByTheRetryOrTheNextLaunch_Once()
        {
            var disk = new EventDisk(Me);
            var rewards = new BingoRewards();
            BingoGame game = Won(Me, Enumerable.Range(0, 64).ToArray());
            rewards.CreditReached(game, disk.Rewards);
            int coins = disk.Save.Wallet.Petals;
            Assert.That(disk.Save.Purchases.Ledger.Count, Is.EqualTo(36), "every line and card, not the grand prize");
            Assert.That(rewards.Collect(game, disk.Rewards), Is.Null, "closed");
            game.Open();
            game.Grand.Choose(BingoPlans.SummerAvatars[0]);
            string[] file = game.Format();
            disk.Broken = true;
            Assert.That(rewards.Collect(game, disk.Rewards), Is.Null);
            Assert.That((rewards.Pending(game), rewards.Reconcile(game, disk.Rewards), game.Grand.State), Is.EqualTo((true, false, MakeoverFinale.Opened)), "in memory only: Collect stays");
            disk.Broken = false;
            disk.Relaunch();
            Assert.That(disk.Save.Wallet.Petals, Is.EqualTo(coins));
            BingoGame read = BingoGame.Parse(Plan, file)!;
            var next = new BingoRewards();
            Assert.That(next.Collect(read, disk.Rewards), Is.EqualTo(EventCredit.Credited));
            Assert.That(next.Collect(read, disk.Rewards), Is.Null, "a second tap");
            disk.Relaunch();
            Assert.That(disk.Save.Wallet.Petals, Is.EqualTo(coins + 500));
            Assert.That(disk.Save.Cosmetics.Owned, Does.Contain(BingoPlans.SummerAvatars[0]).And.Not.Contain(BingoPlans.SummerAvatars[1]));
            Assert.That(disk.Save.Cosmetics.Equipped["profile.avatar"], Is.EqualTo(BingoPlans.SummerAvatars[0]));

            // Collect's save was written, the bingo's own file was not.
            read = BingoGame.Parse(Plan, file)!;
            Assert.That(new BingoRewards().Reconcile(read, disk.Rewards), Is.True);
            Assert.That(read.Grand.State, Is.EqualTo(MakeoverFinale.Completed));
        }

        [Test]
        public void WhateverFailsAndCloses_EveryPrizeIsPaidOnce_ByTheEnd()
        {
            var random = new Random(11);
            for (int run = 0; run < 120; run++)
            {
                var disk = new EventDisk(Me);
                int coins = disk.Save.Wallet.Petals;
                var rewards = new BingoRewards();
                var game = new BingoGame(Plan, Me);
                string[] file = game.Format();
                while (game.Grand.State != MakeoverFinale.Completed)
                {
                    if (random.Next(12) == 0)
                    {
                        // The app closed: what the files hold is all there is.
                        disk.Broken = false;
                        disk.Relaunch();
                        rewards = new BingoRewards();
                        game = BingoGame.Parse(Plan, file)!;
                        rewards.Reconcile(game, disk.Rewards);
                    }

                    disk.Broken = random.Next(4) == 0;
                    if (!game.Done)
                    {
                        game.Win(random.Next(64));
                    }
                    else if (!game.Open() && !rewards.Pending(game) && !game.Grand.CanCollect)
                    {
                        game.Grand.Choose(BingoPlans.SummerAvatars[random.Next(2)]);
                    }

                    if (random.Next(5) > 0)
                    {
                        file = game.Format();
                    }

                    rewards.CreditReached(game, disk.Rewards);
                    if (game.Grand.CanCollect && rewards.Collect(game, disk.Rewards) != null && random.Next(2) > 0)
                    {
                        file = game.Format();
                    }
                }

                disk.Broken = false;
                rewards.CreditReached(game, disk.Rewards);
                disk.Relaunch();
                Assert.That(disk.Save.Wallet.Petals - coins, Is.EqualTo(2200), "run " + run);
                Assert.That(disk.Save.Purchases.Ledger.Select(e => e.TransactionId).Distinct().Count(), Is.EqualTo(37));
                Assert.That(BingoPlans.SummerAvatars.Count(a => disk.Save.Cosmetics.Owned.Contains(a)), Is.EqualTo(1), "one avatar, the one picked");
            }
        }
    }
}
