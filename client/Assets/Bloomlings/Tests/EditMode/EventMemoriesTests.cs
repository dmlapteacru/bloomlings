using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>The finished events a player keeps (<see cref="EventMemories"/>, the owner's word of 2026-12-24).</summary>
    public sealed class EventMemoriesTests
    {
        private static readonly DateTime Day = new DateTime(2027, 2, 14, 12, 0, 0, DateTimeKind.Utc);
        private static readonly string[] Known = { "rooftop_romance_2027", "earth_day_2027", "rooftop_romance_2028" };

        private static PlayerSave Save() => PlayerSave.CreateNew("player", Day);

        [Test]
        public void ACollectedEvent_IsKeptOnce_WithItsDay_AndIsNewUntilItIsLookedAt()
        {
            PlayerSave save = Save();
            Assert.That(EventMemories.HasNews(save, Known), Is.False);
            Assert.That(EventMemories.Keep(save, Known[0], Day), Is.True);
            EventMemory memory = EventMemories.All(save, Known).Single();
            Assert.That(memory, Is.EqualTo(new EventMemory(Known[0], Day, true)));
            Assert.That(EventMemories.HasNews(save, Known), Is.True);

            Assert.That(EventMemories.MarkSeen(save), Is.True);
            Assert.That(EventMemories.MarkSeen(save), Is.False, "seen already");
            Assert.That(EventMemories.HasNews(save, Known), Is.False, "the page takes the plaque's mark");
            Assert.That(EventMemories.All(save, Known).Single().New, Is.True, "the photo's own ribbon stays until it is opened");
            Assert.That(EventMemories.MarkOpened(save, Known[0]), Is.True);
            Assert.That(EventMemories.All(save, Known).Single().New, Is.False);
            Assert.That(EventMemories.MarkOpened(save, Known[1]), Is.False, "nothing to open");
        }

        [Test]
        public void TheLastCollected_ComesFirst_AndEachLaunchHasItsOwn()
        {
            PlayerSave save = Save();
            EventMemories.Keep(save, Known[2], Day.AddYears(1));
            EventMemories.Keep(save, Known[0], Day);
            EventMemories.Keep(save, Known[1], Day.AddMonths(2));
            Assert.That(EventMemories.All(save, Known).Select(m => m.Id), Is.EqualTo(new[] { Known[2], Known[1], Known[0] }));
            Assert.That(EventMemories.All(save, new[] { Known[1] }).Count, Is.EqualTo(1), "only what the catalog shows");
        }

        [Test]
        public void CollectedAgain_KeepsItsFirstDay_AndIsNewAgain()
        {
            PlayerSave save = Save();
            EventMemories.Keep(save, Known[0], Day);
            EventMemories.MarkSeen(save);
            EventMemories.MarkOpened(save, Known[0]);
            Assert.That(EventMemories.Keep(save, Known[0], Day.AddDays(3)), Is.False);
            Assert.That(EventMemories.All(save, Known).Single(), Is.EqualTo(new EventMemory(Known[0], Day, true)));
            Assert.That(EventMemories.HasNews(save, Known), Is.True);
        }

        [Test]
        public void AnEarlierFinisher_IsFoundByTheEventOrTheLedger_WithoutAGuide()
        {
            PlayerSave save = Save();
            const string reward = "event.earth_day_2027.grand";
            Assert.That(EventMemories.Find(save, Known[1], reward, completed: false), Is.False, "not finished: nothing to keep");
            save.Purchases.TryAdd(new LedgerEntry(reward + ":another-device", reward, "2027-04-22T10:00:00Z", 500, null));
            Assert.That(EventMemories.Find(save, Known[1], reward, completed: false), Is.True, "the ledger knows, whichever device's player it names");
            Assert.That(EventMemories.All(save, Known).Single().Day, Is.EqualTo(new DateTime(2027, 4, 22, 10, 0, 0, DateTimeKind.Utc)));
            Assert.That(EventMemories.Find(save, Known[1], reward, completed: true), Is.False, "found once");

            // A server economy writes no ledger entry: the event's own state is enough, the day unknown.
            Assert.That(EventMemories.Find(save, Known[0], "event.rooftop_romance_2027.grand", completed: true), Is.True);
            Assert.That(EventMemories.All(save, Known).Select(m => m.Day == null), Is.EqualTo(new[] { false, true }), "the unknown day last");
            Assert.That(EventMemories.GuideWaits(save), Is.False);
        }

        [Test]
        public void AnUnknownDay_IsReplacedByARealOne()
        {
            PlayerSave save = Save();
            EventMemories.Keep(save, Known[0], null);
            EventMemories.Keep(save, Known[0], Day);
            Assert.That(EventMemories.All(save, Known).Single().Day, Is.EqualTo(Day));
        }

        [Test]
        public void TheGuide_RunsOnce_AndIsOfferedTwiceAtMost()
        {
            PlayerSave save = Save();
            Assert.That(EventMemories.GuideWaits(save), Is.False);
            Assert.That(EventMemories.OweGuide(save), Is.True);
            Assert.That(EventMemories.OweGuide(save), Is.False, "owed already");
            Assert.That(EventMemories.GuideWaits(save), Is.True);
            EventMemories.GuideBegun(save);
            Assert.That(EventMemories.GuideWaits(save), Is.True, "left half way it comes once more");
            EventMemories.GuideBegun(save);
            Assert.That(EventMemories.GuideWaits(save), Is.False, "then no more");

            PlayerSave other = Save();
            EventMemories.OweGuide(other);
            EventMemories.GuideBegun(other);
            EventMemories.GuideDone(other);
            Assert.That(EventMemories.GuideWaits(other), Is.False);
            Assert.That(EventMemories.OweGuide(other), Is.False, "a later event owes none");
            EventMemories.ForgetGuide(other);
            Assert.That(EventMemories.OweGuide(other), Is.True, "the prototype's start over shows it again");
        }

        [Test]
        public void MemoriesSurviveTheFile_AndTwoDevicesMerge()
        {
            PlayerSave phone = Save(), tablet = Save();
            EventMemories.Keep(phone, Known[0], Day);
            EventMemories.MarkSeen(phone);
            EventMemories.MarkOpened(phone, Known[0]);
            EventMemories.Keep(tablet, Known[1], Day.AddMonths(2));
            PlayerSave read = SaveSerializer.Read(SaveSerializer.ToJObject(phone));
            Assert.That(EventMemories.All(read, Known).Single(), Is.EqualTo(new EventMemory(Known[0], Day, false)));
            PlayerSave merged = SaveMerge.Merge(phone, tablet);
            Assert.That(EventMemories.All(merged, Known).Select(m => (m.Id, m.New)), Is.EqualTo(new[] { (Known[1], true), (Known[0], false) }));
            Assert.That(EventMemories.HasNews(merged, Known), Is.True, "the tablet's was not looked at");
        }

        [Test]
        public void EveryMakeoverEvent_HasItsMemory()
        {
            foreach (MakeoverPlan plan in new[] { RooftopPlan.Plan, EarthDayPlan.Plan })
            {
                MemoryDef? def = MemoryCatalog.ById(plan.EventId);
                Assert.That(def, Is.Not.Null, plan.EventId);
                Assert.That(plan.GrandReward, Is.EqualTo("event." + plan.EventId + ".grand"));
            }

            Assert.That(MemoryCatalog.Ids.Distinct().Count(), Is.EqualTo(MemoryCatalog.All.Count));
        }
    }
}
