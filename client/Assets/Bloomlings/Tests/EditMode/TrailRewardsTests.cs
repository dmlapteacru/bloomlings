using System;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Clock;
using Bloomlings.Client.Services.Economy;
using Bloomlings.Client.Services.Save;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// A trail's stops paid (<see cref="TrailRewards"/>): each once when it is reached, whatever restarts, failed writes and start overs come
    /// between; a grand stop that waits only by Collect, with its avatar and frame; never to another player's progress.
    /// </summary>
    public class TrailRewardsTests
    {
        private sealed class FixedClock : IClock
        {
            public DateTime UtcNow => new DateTime(2027, 3, 20, 9, 0, 0, DateTimeKind.Utc);

            public DateTime UtcToday => UtcNow.Date;
        }

        /// <summary>A server economy that answers nothing.</summary>
        private sealed class Server : IAuthoritativeEconomy
        {
            public string OwnerId => "owner";

            public bool IsOnline => true;

            public int Petals => 0;

            public string? UtcDay => null;

            public int DailyClaimed => 0;

            public bool CanClaimDaily => false;

            public int Charges(BoosterKind kind) => 0;

            public int Price(BoosterKind kind) => 0;

            public int ItemPrice(string id) => 0;

            public void Bind(PlayerSave save, Action persist)
            {
            }

            public bool TryTakeCharge(BoosterKind kind) => false;

            public bool RequestDaily(int step) => false;

            public bool RecordWin(string claimId, int level, string evidenceJson, bool challenge = false) => false;

            public void Synchronize()
            {
            }
        }

        /// <summary>A player's save as it lies on the disk, broken when told.</summary>
        private sealed class Disk
        {
            private string _saved;

            public Disk(string player)
            {
                Save = PlayerSave.CreateNew(player, new DateTime(2027, 3, 19, 0, 0, 0, DateTimeKind.Utc));
                _saved = SaveSerializer.Write(Save);
                Open();
            }

            public PlayerSave Save { get; private set; }

            public EventRewards Rewards { get; private set; } = null!;

            public bool Broken { get; set; }

            public int Writes { get; private set; }

            private void Open()
            {
                Rewards = new EventRewards(Save, new EconomyService(Save, EconomyConfig.Bundled, Write), new FixedClock(), Write);
                Writes = 0;
            }

            private void Write()
            {
                if (Broken)
                {
                    throw new IOException("disk full");
                }

                Writes++;
                _saved = SaveSerializer.Write(Save);
            }

            /// <summary>The app closed and opened again: what the disk holds.</summary>
            public void Relaunch()
            {
                Save = SaveSerializer.Read(_saved);
                Open();
            }
        }

        private const int HeartLevels = 51, EggLevels = 52;

        private static readonly string Me = new string('a', 32), SomeoneNew = new string('b', 32);

        private static TrailGame Game(TrailPlan plan, int levels, int wins, string player)
        {
            var game = new TrailGame(plan, levels, player);
            for (int i = 0; i < wins; i++)
            {
                game.AddWin();
            }

            return game;
        }

        private static int Coins(TrailPlan plan, int stops) => plan.Chests.Take(stops).Sum(c => c.Coins);

        [Test]
        public void EveryStop_IsPaidOnce_AsItIsReached_AcrossRestartsAndStartOvers()
        {
            var disk = new Disk(Me);
            var rewards = new TrailRewards();
            int coins = disk.Save.Wallet.Petals;
            TrailGame game = Game(TrailPlans.HeartWeek, HeartLevels, 4, Me);
            Assert.That(rewards.CreditReached(game, disk.Rewards), Is.True);
            Assert.That(disk.Writes, Is.EqualTo(0), "no stop reached, nothing written");
            game.AddWin();
            rewards.CreditReached(game, disk.Rewards);
            Assert.That(disk.Save.Wallet.Petals - coins, Is.EqualTo(TrailPlans.HeartWeek.Chests[0].Coins));
            Assert.That(disk.Save.Purchases.Ledger.Single().ProductId, Is.EqualTo("event.heart_week_2027.stop1"));
            Assert.That(disk.Writes, Is.EqualTo(1));
            rewards.CreditReached(game, disk.Rewards);
            Assert.That(disk.Writes, Is.EqualTo(1), "the page opened again: nothing to pay, nothing written");

            disk.Relaunch();
            game = Game(TrailPlans.HeartWeek, HeartLevels, HeartLevels, Me);
            new TrailRewards().CreditReached(game, disk.Rewards);
            Assert.That(disk.Save.Wallet.Petals - coins, Is.EqualTo(Coins(TrailPlans.HeartWeek, 10)), "the others too, the grand chest among them: it does not wait");
            Assert.That(disk.Save.Purchases.Ledger.Count, Is.EqualTo(10));

            game.Restart();
            for (int i = 0; i < HeartLevels; i++)
            {
                game.AddWin();
                rewards.CreditReached(game, disk.Rewards);
            }

            Assert.That(disk.Save.Wallet.Petals - coins, Is.EqualTo(Coins(TrailPlans.HeartWeek, 10)), "a start over is never paid again");
        }

        [Test]
        public void AFailedWrite_IsTriedAgain_AndPaysOnce_WithOrWithoutARestartBetween()
        {
            var disk = new Disk(Me);
            var rewards = new TrailRewards();
            int coins = disk.Save.Wallet.Petals, first = TrailPlans.HeartWeek.Chests[0].Coins;
            TrailGame game = Game(TrailPlans.HeartWeek, HeartLevels, 5, Me);
            disk.Broken = true;
            Assert.That(rewards.CreditReached(game, disk.Rewards), Is.False);
            disk.Broken = false;
            Assert.That(rewards.CreditReached(game, disk.Rewards), Is.True);
            Assert.That(disk.Writes, Is.EqualTo(1), "the retry wrote it");
            disk.Relaunch();
            Assert.That(disk.Save.Wallet.Petals - coins, Is.EqualTo(first), "once");

            // The app closed before a retry: the disk holds neither the entry nor the coins, so the next open pays it.
            game = Game(TrailPlans.HeartWeek, HeartLevels, 10, Me);
            disk.Broken = true;
            Assert.That(rewards.CreditReached(game, disk.Rewards), Is.False);
            disk.Broken = false;
            disk.Relaunch();
            Assert.That(disk.Save.Wallet.Petals - coins, Is.EqualTo(first));
            Assert.That(new TrailRewards().CreditReached(game, disk.Rewards), Is.True);
            disk.Relaunch();
            Assert.That(disk.Save.Wallet.Petals - coins, Is.EqualTo(Coins(TrailPlans.HeartWeek, 2)));
        }

        [Test]
        public void ANewPlayer_GetsNothingOfTheOldOnesProgress()
        {
            var disk = new Disk(SomeoneNew);
            int coins = disk.Save.Wallet.Petals;
            TrailGame game = Game(TrailPlans.HeartWeek, HeartLevels, 40, Me).For(disk.Save.LocalPlayerId);
            Assert.That(new TrailRewards().CreditReached(game, disk.Rewards), Is.True);
            Assert.That((game.Wins, disk.Save.Wallet.Petals), Is.EqualTo((0, coins)));
            Assert.That(disk.Save.Purchases.Ledger, Is.Empty);
        }

        [Test]
        public void TheGoldenEgg_WaitsForCollect_AndGivesEverythingInOneWrite_Once()
        {
            TrailPlan plan = TrailPlans.EggTrail;
            var disk = new Disk(Me);
            var rewards = new TrailRewards();
            TrailGame game = Game(plan, EggLevels, EggLevels, Me);
            rewards.CreditReached(game, disk.Rewards);
            int coins = disk.Save.Wallet.Petals, burst = disk.Save.Boosters.Get(BoosterKind.BloomBurst), writes = disk.Writes;
            Assert.That(disk.Save.Purchases.Ledger.Count, Is.EqualTo(9), "the nine eggs, not the golden one");
            Assert.That(rewards.Collect(game, disk.Rewards), Is.Null, "closed");
            game.Open();
            Assert.That(rewards.Collect(game, disk.Rewards), Is.Null, "no avatar picked");
            game.ChooseAvatar(TrailPlans.EggAvatars[1]);

            disk.Broken = true;
            Assert.That(rewards.Collect(game, disk.Rewards), Is.Null);
            Assert.That(game.Finale, Is.EqualTo(MakeoverFinale.Opened), "Collect stays for another tap");
            disk.Broken = false;
            Assert.That(rewards.Collect(game, disk.Rewards), Is.EqualTo(EventCredit.Already), "the retry writes the one credit");
            Assert.That(disk.Writes, Is.EqualTo(writes + 1));
            Assert.That(game.Finale, Is.EqualTo(MakeoverFinale.Completed));
            Assert.That(rewards.Collect(game, disk.Rewards), Is.Null, "a second tap");

            disk.Relaunch();
            PlayerSave save = disk.Save;
            Assert.That((save.Wallet.Petals, save.Boosters.Get(BoosterKind.BloomBurst)), Is.EqualTo((coins + 500, burst + 2)));
            Assert.That(save.Cosmetics.Owned, Does.Contain(TrailPlans.EggAvatars[1]).And.Contain(TrailPlans.EggFrame).And.Not.Contain(TrailPlans.EggAvatars[0]));
            Assert.That((save.Cosmetics.Equipped["profile.avatar"], save.Cosmetics.Equipped["profile.frame"]), Is.EqualTo((TrailPlans.EggAvatars[1], TrailPlans.EggFrame)), "both put on");
            Assert.That(save.Purchases.Ledger.Single(e => e.ProductId == "event.egg_trail_2027.grand").GrantedPetals, Is.EqualTo(500));
        }

        [Test]
        public void ACollectWrittenButNotTheTrailsFile_IsCompletedOnTheNextLaunch()
        {
            var disk = new Disk(Me);
            TrailGame game = Game(TrailPlans.EggTrail, EggLevels, EggLevels, Me);
            game.Open();
            game.ChooseAvatar(TrailPlans.EggAvatars[0]);
            string[] file = game.Format();
            Assert.That(new TrailRewards().Reconcile(game, disk.Rewards), Is.False, "not collected");
            Assert.That(new TrailRewards().Collect(game, disk.Rewards), Is.EqualTo(EventCredit.Credited));
            disk.Relaunch();
            TrailGame read = TrailGame.Parse(TrailPlans.EggTrail, EggLevels, file)!;
            Assert.That(read.Finale, Is.EqualTo(MakeoverFinale.Opened));
            Assert.That(new TrailRewards().Reconcile(read, disk.Rewards), Is.True);
            Assert.That(read.Finale, Is.EqualTo(MakeoverFinale.Completed));
        }

        [Test]
        public void ACollectTheDiskRefused_IsNeverTakenForDone_AndIsPaidByTheRetryOrTheNextLaunch()
        {
            var disk = new Disk(Me);
            var rewards = new TrailRewards();
            TrailGame game = Game(TrailPlans.EggTrail, EggLevels, EggLevels, Me);
            rewards.CreditReached(game, disk.Rewards);
            int coins = disk.Save.Wallet.Petals;
            game.Open();
            game.ChooseAvatar(TrailPlans.EggAvatars[0]);
            string[] file = game.Format();
            disk.Broken = true;
            Assert.That(rewards.Pending(game), Is.False);
            Assert.That(rewards.Collect(game, disk.Rewards), Is.Null);
            Assert.That(rewards.Reconcile(game, disk.Rewards), Is.False, "the page opened again: the credit is in memory only, so Collect stays");
            Assert.That(rewards.Pending(game), Is.True, "its avatar is given already: no other may be picked until the retry");
            Assert.That(game.Finale, Is.EqualTo(MakeoverFinale.Opened));

            // The app closed before a retry: nothing of it is on the disk, so a new launch collects it.
            disk.Broken = false;
            disk.Relaunch();
            Assert.That(disk.Save.Wallet.Petals, Is.EqualTo(coins));
            TrailGame read = TrailGame.Parse(TrailPlans.EggTrail, EggLevels, file)!;
            var next = new TrailRewards();
            Assert.That(next.Reconcile(read, disk.Rewards), Is.False);
            Assert.That(next.Collect(read, disk.Rewards), Is.EqualTo(EventCredit.Credited));
            disk.Relaunch();
            Assert.That(disk.Save.Wallet.Petals, Is.EqualTo(coins + 500), "once");
        }

        [Test]
        public void ACollectedGrandStop_MissingFromTheSave_IsPaidAsTheOthersAre()
        {
            // The save read back from its backup, a write older than the trail's own file.
            var disk = new Disk(Me);
            TrailGame game = Game(TrailPlans.EggTrail, EggLevels, EggLevels, Me);
            game.Open();
            game.ChooseAvatar(TrailPlans.EggAvatars[1]);
            int coins = disk.Save.Wallet.Petals;
            Assert.That(new TrailRewards().CreditReached(game, disk.Rewards), Is.True);
            Assert.That(disk.Save.Wallet.Petals - coins, Is.EqualTo(Coins(TrailPlans.EggTrail, 9)), "open, not collected: not the golden one");
            game.Complete();
            Assert.That(new TrailRewards().CreditReached(game, disk.Rewards), Is.True);
            Assert.That(disk.Save.Wallet.Petals - coins, Is.EqualTo(Coins(TrailPlans.EggTrail, 10)));
            Assert.That(disk.Save.Cosmetics.Owned, Does.Contain(TrailPlans.EggAvatars[1]).And.Contain(TrailPlans.EggFrame));
            int writes = disk.Writes;
            new TrailRewards().CreditReached(game, disk.Rewards);
            Assert.That(disk.Writes, Is.EqualTo(writes), "once");
        }

        [Test]
        public void AServerEconomy_PaysNothingYet_AndTheTrailGoesOn()
        {
            PlayerSave save = PlayerSave.CreateNew(Me, new DateTime(2027, 3, 19, 0, 0, 0, DateTimeKind.Utc));
            int writes = 0;
            var economy = new EconomyService(save, EconomyConfig.Bundled, () => writes++, new Server());
            var rewards = new EventRewards(save, economy, new FixedClock(), () => writes++);
            TrailGame game = Game(TrailPlans.EggTrail, EggLevels, EggLevels, Me);
            var trail = new TrailRewards();
            Assert.That(trail.CreditReached(game, rewards), Is.True);
            game.Open();
            game.ChooseAvatar(TrailPlans.EggAvatars[0]);
            Assert.That(trail.Collect(game, rewards), Is.EqualTo(EventCredit.Unavailable));
            Assert.That(game.Finale, Is.EqualTo(MakeoverFinale.Completed));
            Assert.That(save.Purchases.Ledger, Is.Empty);
            Assert.That(writes, Is.EqualTo(0));
        }
    }
}
