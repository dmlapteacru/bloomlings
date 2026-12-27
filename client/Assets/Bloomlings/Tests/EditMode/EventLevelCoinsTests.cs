using Bloomlings.Client.Services.Economy;
using Bloomlings.Core.Definitions;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>A won event level's coins (<see cref="Bloomlings.Client.Meta.MiniGames.EventRewards.CreditLevel"/>): a main level's for its class, once a level and run.</summary>
    public class EventLevelCoinsTests
    {
        private const string Event = "egg_trail_2027";

        private static readonly string Me = new string('a', 32), SomeoneElse = new string('b', 32);

        [TestCase(DifficultyClass.Normal, 0)]
        [TestCase(DifficultyClass.Normal, 1)]
        [TestCase(DifficultyClass.Hard, 0)]
        [TestCase(DifficultyClass.SuperHard, 2)]
        public void ALevel_PaysAMainLevelsCoins_ForItsClass(DifficultyClass difficulty, int boosters)
        {
            var disk = new EventDisk(Me);
            int had = disk.Save.Wallet.Petals, due = new EconomyService(disk.Save, EconomyConfig.Bundled, () => { }).WinPetals(difficulty, boosters);
            LevelReward reward = disk.Rewards.CreditLevel(Event, 7, Me, 1, difficulty, boosters);
            Assert.That(reward, Is.EqualTo(new LevelReward(due, null)));
            Assert.That(disk.Save.Wallet.Petals - had, Is.EqualTo(due));
            Assert.That(disk.Save.Purchases.Ledger[0].ProductId, Is.EqualTo("event." + Event + ".level7"));
        }

        [Test]
        public void ALevel_PaysOnce_AcrossRestarts_AndAgainOnlyAfterAStartOver()
        {
            var disk = new EventDisk(Me);
            int due = disk.Rewards.CreditLevel(Event, 1, Me, 1, DifficultyClass.Hard, 0).Petals, had = disk.Save.Wallet.Petals;
            Assert.That(disk.Rewards.CreditLevel(Event, 1, Me, 1, DifficultyClass.Hard, 0).Petals, Is.Zero);
            disk.Relaunch();
            Assert.That(disk.Rewards.CreditLevel(Event, 1, Me, 1, DifficultyClass.Hard, 0).Petals, Is.Zero);
            Assert.That(disk.Save.Wallet.Petals, Is.EqualTo(had));
            Assert.That(disk.Rewards.CreditLevel(Event, 2, Me, 1, DifficultyClass.Hard, 0).Petals, Is.EqualTo(due), "another level");
            Assert.That(disk.Rewards.CreditLevel(Event, 1, Me, 2, DifficultyClass.Hard, 0).Petals, Is.EqualTo(due), "the prototype's start over");
            Assert.That(disk.Rewards.CreditLevel(Event, 1, SomeoneElse, 1, DifficultyClass.Hard, 0).Petals, Is.EqualTo(due), "a new profile");
        }

        [Test]
        public void AFullDisk_HoldsTheCoins_UntilTheNextWrite()
        {
            var disk = new EventDisk(Me);
            int had = disk.Save.Wallet.Petals;
            disk.Broken = true;
            int due = disk.Rewards.CreditLevel(Event, 1, Me, 1, DifficultyClass.Normal, 0).Petals;
            Assert.That(due, Is.GreaterThan(0));
            disk.Broken = false;
            int next = disk.Rewards.CreditLevel(Event, 2, Me, 1, DifficultyClass.Normal, 0).Petals;
            disk.Relaunch();
            Assert.That(disk.Save.Wallet.Petals - had, Is.EqualTo(due + next));
        }
    }
}
