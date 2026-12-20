using System;
using System.IO;
using Bloomlings.Client.Meta.Lives;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>The lives (the owner's word of 2026-12-20): five, each coming back 25 minutes after the one before, spent one at a time, saved as text, and their pictures.</summary>
    public class LivesTests
    {
        private static readonly DateTime Start = new DateTime(2026, 12, 20, 12, 0, 0, DateTimeKind.Utc);

        [Test]
        public void ANewPlayer_HasFiveLives_AndNoClock()
        {
            var lives = new Lives();
            Assert.That(Lives.Max, Is.EqualTo(5));
            Assert.That(Lives.RegenMinutes, Is.EqualTo(25));
            Assert.That(lives.Count(Start), Is.EqualTo(5));
            Assert.That(lives.Full(Start), Is.True);
            Assert.That(lives.NextIn(Start), Is.Null);
        }

        [Test]
        public void SpendingFromFull_StartsTheClock_AndALifeComesBackAfter25Minutes()
        {
            var lives = new Lives();
            Assert.That(lives.Spend(Start), Is.True);
            Assert.That(lives.Count(Start), Is.EqualTo(4));
            Assert.That(lives.NextIn(Start), Is.EqualTo(TimeSpan.FromMinutes(25)));
            Assert.That(lives.NextIn(Start.AddMinutes(10)), Is.EqualTo(TimeSpan.FromMinutes(15)));
            Assert.That(lives.Count(Start.AddMinutes(24.9)), Is.EqualTo(4));
            Assert.That(lives.Count(Start.AddMinutes(25)), Is.EqualTo(5));
            Assert.That(lives.NextIn(Start.AddMinutes(25)), Is.Null);
        }

        [Test]
        public void EachLife_ComesBack25MinutesAfterTheOneBefore_NotAfterItWasSpent()
        {
            var lives = new Lives();
            lives.Spend(Start);
            lives.Spend(Start.AddMinutes(10));
            lives.Spend(Start.AddMinutes(20));
            Assert.That(lives.Count(Start.AddMinutes(20)), Is.EqualTo(2));
            // The first comes back at 25 minutes, the next at 50, the third at 75.
            Assert.That(lives.Count(Start.AddMinutes(26)), Is.EqualTo(3));
            Assert.That(lives.NextIn(Start.AddMinutes(26)), Is.EqualTo(TimeSpan.FromMinutes(24)));
            Assert.That(lives.Count(Start.AddMinutes(51)), Is.EqualTo(4));
            Assert.That(lives.Count(Start.AddMinutes(75)), Is.EqualTo(5));
        }

        [Test]
        public void WithNoLifeLeft_NoneCanBeSpent()
        {
            var lives = new Lives();
            for (int i = 0; i < Lives.Max; i++)
            {
                Assert.That(lives.Spend(Start.AddSeconds(i)), Is.True);
            }

            Assert.That(lives.Count(Start.AddSeconds(5)), Is.EqualTo(0));
            Assert.That(lives.Spend(Start.AddSeconds(6)), Is.False);
            Assert.That(lives.Count(Start.AddSeconds(6)), Is.EqualTo(0));
            Assert.That(lives.Count(Start.AddHours(3)), Is.EqualTo(5), "all back after five times 25 minutes");
        }

        [Test]
        public void AClockGoingBack_RestartsTheNextLifesWait_AndNeverGivesLives()
        {
            var lives = new Lives();
            lives.Spend(Start);
            Assert.That(lives.Count(Start.AddMinutes(-30)), Is.EqualTo(4));
            Assert.That(lives.NextIn(Start.AddMinutes(-30)), Is.EqualTo(TimeSpan.FromMinutes(25)));
        }

        [Test]
        public void TheState_IsSavedAsText_AndReadBack()
        {
            var lives = new Lives();
            lives.Spend(Start);
            lives.Spend(Start.AddMinutes(5));
            Lives read = Lives.Parse(lives.Format());
            Assert.That(read.Count(Start.AddMinutes(5)), Is.EqualTo(3));
            Assert.That(read.NextIn(Start.AddMinutes(5)), Is.EqualTo(TimeSpan.FromMinutes(20)));
            Assert.That(Lives.Parse(Array.Empty<string>()).Count(Start), Is.EqualTo(5), "nothing saved: every life");
            Assert.That(Lives.Parse(new[] { "lives=-3", "from=" + Start.Ticks }).Count(Start), Is.EqualTo(0), "a count below none is none");
            Assert.That(Lives.Parse(new[] { "lives=2", "from=x" }).Count(Start), Is.EqualTo(5), "no readable clock: long ago, every life back");
            Assert.That(Lives.Parse(new[] { "lives=99" }).Count(Start), Is.EqualTo(5));
        }

        [Test]
        public void Set_And_Refill()
        {
            var lives = new Lives();
            lives.Set(2, Start.AddMinutes(-10));
            Assert.That(lives.Count(Start), Is.EqualTo(2));
            Assert.That(lives.NextIn(Start), Is.EqualTo(TimeSpan.FromMinutes(15)));
            lives.Refill();
            Assert.That(lives.Count(Start), Is.EqualTo(5));
            Assert.That(lives.NextIn(Start), Is.Null);
        }

        [Test]
        public void TheClock_ShowsMinutesAndSeconds()
        {
            Assert.That(Lives.Clock(TimeSpan.FromMinutes(25)), Is.EqualTo("25:00"));
            Assert.That(Lives.Clock(TimeSpan.FromSeconds(61.2)), Is.EqualTo("1:02"));
            Assert.That(Lives.Clock(TimeSpan.FromSeconds(9)), Is.EqualTo("0:09"));
            Assert.That(Lives.Clock(TimeSpan.FromSeconds(-4)), Is.EqualTo("0:00"));
        }

        [Test]
        public void TheOwnersHearts_AreInTheDecorFolder_WithTheirSlotsAndRecords()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder);
            string notices = File.ReadAllText(Path.Combine(Application.dataPath, "..", "THIRD_PARTY_NOTICES.md"));
            string source = File.ReadAllText(Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "SOURCE.md"));
            foreach (string picture in new[] { OwnerPictures.LifeHeart, OwnerPictures.LifeHeartBroken })
            {
                string file = picture + ".png";
                Assert.That(File.Exists(Path.Combine(folder, file)), Is.True, file);
                Assert.That(notices, Does.Contain("| `client/Assets/Bloomlings/Art/Decor/Resources/Decor/" + file + "` |"), file);
                Assert.That(source, Does.Contain("| `" + file + "` |"), file);
                Assert.That(AssetSlots.Has(OwnerPictures.SlotOf(picture)), Is.True, picture);
            }
        }
    }
}
