using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Services.Content;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Rounds;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The achievements' facts of the round levels (<see cref="RoundAchievements"/>): what a win records, that a replay and a
    /// merge count once, and the wins made before they were recorded, filled in once from the levels' data
    /// (<see cref="RoundPastWins"/>).
    /// </summary>
    public class RoundAchievementsTests
    {
        private static PlayerSave NewSave(int highest = 0)
        {
            PlayerSave save = PlayerSave.CreateNew("0a1b2c3d4e5f60718293a4b5c6d7e8f9", new DateTime(2026, 12, 24, 0, 0, 0, DateTimeKind.Utc));
            save.Progression.HighestCompletedLevel = highest;
            return save;
        }

        private static RoundWinFacts Win(int level, RoundClass roundClass = RoundClass.Normal, string? picture = null, bool linked = false,
            int latches = 0, int own = 0, bool any = false, int peak = 5) =>
            new RoundWinFacts(level, roundClass, picture ?? "P" + level.ToString("0000"), linked, latches, own, any, peak);

        private static long Value(PlayerSave save, string id) => Achievements.Of(save).Single(s => s.Def.Id == id).Value;

        private static string Values(PlayerSave save) =>
            string.Join(" ", Achievements.Of(save).Where(s => s.Value > 0 && s.Def.Kind != AchievementKind.Prestige && s.Def.Kind != AchievementKind.LevelsWon).Select(s => s.Def.Id + "=" + s.Value));

        /// <summary>A made-up content of small levels: every 5th Hard, every 15th Super Hard, links on even levels, a latch on every 7th.</summary>
        private sealed class Levels : IRoundLevelSource
        {
            public Levels(int count) => LevelCount = count;

            public int Reads { get; private set; }

            public bool Broken { get; set; }

            public int ContentVersion => 1;

            public int LevelCount { get; set; }

            public bool Has(int levelNumber) => levelNumber >= 1 && levelNumber <= LevelCount;

            public RoundManifestLevel Listed(int levelNumber) => throw new NotSupportedException();

            public RoundPicture GetPicture(RoundLevel level) => throw new NotSupportedException();

            public RoundLevel GetLevel(int n)
            {
                if (Broken || !Has(n)) throw new InvalidDataException("no level " + n);
                Reads++;
                string? group = n % 2 == 0 ? "A" : null;
                return new RoundLevel(n, 7, 5, new[] { "###.###", "#.....#", "#.GGPP#", "#.....#", "#######" },
                    new[] { new RoundPod('G', 2, group: group), new RoundPod('P', 2, group: group) }, new IReadOnlyList<int>[] { new[] { 0 }, new[] { 1 } },
                    roundClass: n % 15 == 0 ? RoundClass.SuperHard : n % 5 == 0 ? RoundClass.Hard : RoundClass.Normal,
                    pictureId: "P" + n.ToString("0000"), latches: n % 7 == 0 ? new[] { new RoundLatch(0, 1, 1) } : null);
            }
        }

        // ---- What a win records ----

        [Test]
        public void AWin_MovesTheSevenLines_AndNoOther()
        {
            PlayerSave save = NewSave(69);
            RoundAchievements.Record(save, Win(70, RoundClass.Hard, "P0123", linked: true, latches: 3, peak: 3));
            Assert.That(Values(save), Is.EqualTo("natural_talent=1 breathing_room=1 tough_bloom=1 key_keeper=3 better_together=1 picture_explorer=1"));
            RoundAchievements.Record(save, Win(75, RoundClass.SuperHard));
            Assert.That(Value(save, "lotus_mind"), Is.EqualTo(1));
            Assert.That(Value(save, "tough_bloom"), Is.EqualTo(1), "Super Hard is not Hard");
            Assert.That(Value(save, "better_together") + Value(save, "key_keeper"), Is.EqualTo(4), "no links and no latch on the second");
            Assert.That(Value(save, "picture_explorer"), Is.EqualTo(2));
            foreach (string id in new[] { "chain_reaction", "deep_roots", "spring_keeper", "daily_bloom", "forest_friend", "hero_sprig" })
                Assert.That(Value(save, id), Is.Zero, id);
        }

        [TestCase(10, 0, false, 1, 0, 0, TestName = "Mastery_StartsAtLevel11")]
        [TestCase(11, 0, false, 3, 1, 1, TestName = "Mastery_NoBoosterAndThreePlaces")]
        [TestCase(11, 0, false, 4, 1, 0, TestName = "Mastery_FourPlacesAreNoBreathingRoom")]
        [TestCase(11, 0, true, 2, 1, 0, TestName = "Mastery_AGuidedDemoCostsBreathingRoomOnly")]
        [TestCase(11, 1, true, 2, 0, 0, TestName = "Mastery_ABoosterOfOnesOwnCostsBoth")]
        public void MasteryOfAWin(int level, int own, bool any, int peak, int talent, int room)
        {
            PlayerSave save = NewSave(level - 1);
            RoundAchievements.Record(save, Win(level, own: own, any: any, peak: peak));
            Assert.That((Value(save, "natural_talent"), Value(save, "breathing_room")), Is.EqualTo(((long)talent, (long)room)));
        }

        [Test]
        public void AReplayedLevel_CountsOnce_AndKeepsItsBestWin()
        {
            PlayerSave save = NewSave(69);
            RoundAchievements.Record(save, Win(70, RoundClass.Hard, linked: true, latches: 2, peak: 3));
            string first = Values(save);
            RoundAchievements.Record(save, Win(70, RoundClass.Hard, linked: true, latches: 1, own: 2, any: true));
            Assert.That(Values(save), Is.EqualTo(first), "a worse win takes nothing back");
            RoundAchievements.Record(save, Win(70, RoundClass.Hard, linked: true, latches: 3, peak: 3));
            Assert.That(Value(save, "key_keeper"), Is.EqualTo(3), "the larger count of one level, not the sum");
        }

        [Test]
        public void ThePictures_AreCountedOnceEach_WithTheRetiredLevelsCollection()
        {
            PlayerSave save = NewSave(3);
            save.Collection.Add(new CollectionEntry("forest-fox", 1, "a", 1));
            save.Collection.Add(new CollectionEntry("forest-fox", 2, "b", 2));
            save.Collection.Add(new CollectionEntry("P0004", 1, "c", 3));
            RoundAchievements.Record(save, Win(4));
            RoundAchievements.Record(save, Win(5));
            RoundAchievements.Record(save, Win(6, picture: "P0005"));
            Assert.That(Value(save, "picture_explorer"), Is.EqualTo(3), "the fox, P0004 (in both) and P0005 (on two levels)");
        }

        [Test]
        public void ALevelRedrawnByNewContent_StillGivesOnePicture()
        {
            PlayerSave save = NewSave(9);
            RoundAchievements.Record(save, Win(9));
            RoundAchievements.Record(save, Win(10));
            RoundAchievements.Record(save, Win(10, picture: "P0310"));
            Assert.That(Value(save, "picture_explorer"), Is.EqualTo(2), "a tester went back and won the redrawn L10");

            PlayerSave other = NewSave(10);
            foreach (int n in new[] { 9, 10 }) RoundAchievements.Record(other, Win(n, picture: "P04" + n.ToString("00")));
            Assert.That(Value(SaveMerge.Merge(save, other), "picture_explorer"), Is.EqualTo(2), "another phone won the same two levels in other pictures");
        }

        [Test]
        public void TwoSavesMerged_CountEveryLevelOnce()
        {
            PlayerSave local = NewSave(12);
            PlayerSave remote = NewSave(13);
            for (int n = 11; n <= 12; n++) RoundAchievements.Record(local, Win(n, RoundClass.Hard, linked: true, latches: 1, peak: 3));
            for (int n = 12; n <= 13; n++) RoundAchievements.Record(remote, Win(n, RoundClass.Hard, linked: true, latches: 2, peak: 3));
            PlayerSave merged = SaveMerge.Merge(local, remote);
            Assert.That(Values(merged), Is.EqualTo("natural_talent=3 breathing_room=3 tough_bloom=3 key_keeper=5 better_together=3 picture_explorer=3"));
            Assert.That(Values(SaveMerge.Merge(merged, remote)), Is.EqualTo(Values(merged)));
        }

        [Test]
        public void TheFacts_SurviveTheSaveFile()
        {
            PlayerSave save = NewSave(69);
            RoundAchievements.Record(save, Win(70, RoundClass.Hard, linked: true, latches: 3, peak: 3));
            AchievementNews.MarkSeen(save);
            PlayerSave read = SaveMerge.Clone(save);
            Assert.That(Values(read), Is.EqualTo(Values(save)));
            Assert.That(AchievementNews.Fresh(read), Is.Empty);
        }

        [Test]
        public void ThePeakOfPlaces_IsTheMostTakenAtOnce_AndStartsOverWithTheLevel()
        {
            // Two pods of two cubes each: tapped together they stand in two places, one after the other in one.
            RoundLevel level = new Levels(3).GetLevel(3);
            var play = new RoundPlay(level);
            Assert.That(play.PeakPlaces, Is.Zero);
            play.Commit(RoundAction.Tap(0));
            play.Commit(RoundAction.Tap(1));
            Assert.That(play.PeakPlaces, Is.EqualTo(2));
            while (play.Timeline.Pending) play.Advance(0.05, 1);
            Assert.That(play.Status, Is.EqualTo(RoundStatus.Won));
            Assert.That(play.PeakPlaces, Is.EqualTo(2), "kept once the places are empty again");
            play.Restart();
            Assert.That(play.PeakPlaces, Is.Zero, "a restart is a new attempt");
            foreach (int pod in new[] { 0, 1 })
            {
                play.Commit(RoundAction.Tap(pod));
                while (play.Timeline.Pending) play.Advance(0.05, 1);
            }

            Assert.That(play.PeakPlaces, Is.EqualTo(1));
            RoundWinFacts facts = RoundWinFacts.Of(12, level, play.LatchesOpened, 2, 1, play.PeakPlaces);
            Assert.That(facts, Is.EqualTo(new RoundWinFacts(12, RoundClass.Normal, "P0003", false, 0, 1, true, 1)), "one of the two boosters was a demo's");
        }

        [Test]
        public void ThePeakOfPlaces_HoldsWithBoosters_LinksAndTheRepair()
        {
            // Random play with boosters on levels with links, latches and the broken fifth place: the peak must equal the one
            // counted from the rules' own events.
            RoundContentSet levels = RoundContentLoader.ReadFolder(RoundContentLoader.RepositoryPublishedFolder);
            var random = new Random(5);
            var used = new HashSet<RoundInputType>();
            bool repaired = false;
            foreach (int n in new[] { 70, 201, 203, 201, 203, 70 })
            {
                RoundLevel level = levels.GetLevel(n);
                var play = new RoundPlay(level);
                int taken = 0;
                int peak = 0;
                void Count(IReadOnlyList<RoundEvent> events)
                {
                    foreach (RoundEvent e in events)
                    {
                        taken += e.Type == RoundEventType.Commit ? 1 : e.Type == RoundEventType.Complete || e.Type == RoundEventType.Recall ? -1 : 0;
                        peak = Math.Max(peak, taken);
                    }

                    Assert.That(taken, Is.EqualTo(play.Timeline.State.Slots.Count(p => p >= 0)));
                }

                for (int step = 0; step < 400 && (play.Status == RoundStatus.Playing || play.Timeline.Pending); step++)
                {
                    RoundTimeline now = play.Timeline;
                    List<RoundAction> legal = now.Legal();
                    int returned = now.State.Slots.Where(p => p >= 0 && RoundBoosters.CanReturn(now, p) == RoundRefusal.None).DefaultIfEmpty(-1).First();
                    if (step == 3 && RoundBoosters.CanExtraSlot(now) == RoundRefusal.None) play.Apply(RoundInput.ExtraSlot(0));
                    else if (step % 9 == 5 && returned >= 0) play.Apply(RoundInput.Return(returned, 0));
                    else if (step % 40 == 20 && RoundBoosters.CanShuffle(now) == RoundRefusal.None) play.Apply(RoundInput.Shuffle(0));
                    else if (legal.Count > 0 && random.Next(3) == 0) play.Commit(legal[random.Next(legal.Count)]);
                    else play.Advance(random.NextDouble() * 1.5, 1);
                    Count(play.Fresh);
                }

                used.UnionWith(play.Inputs.Select(i => i.Type));
                repaired |= level.Repair != null && !play.Timeline.State.Broken;
                Assert.That(play.PeakPlaces, Is.EqualTo(peak), "L" + n);
            }

            Assert.That(used, Is.SupersetOf(new[] { RoundInputType.Tap, RoundInputType.ExtraSlot, RoundInputType.Return, RoundInputType.Shuffle }));
            Assert.That(repaired, Is.True, "a fifth place was repaired on the way");
        }

        // ---- The wins made before they were recorded ----

        [Test]
        public void PastWins_AreFilledInFromTheLevels_NeverHowTheyWereWon()
        {
            PlayerSave save = NewSave(30);
            var saved = 0;
            var past = new RoundPastWins(save, new Levels(250), () => saved++);
            past.Start();
            Assert.That(past.Tick(wait: true), Is.True);
            Assert.That(Values(save), Is.EqualTo("tough_bloom=4 lotus_mind=2 key_keeper=4 better_together=15 picture_explorer=30"));
            Assert.That((saved, RoundAchievements.Filled(save), past.Reading), Is.EqualTo((1, 30, false)));
        }

        [Test]
        public void ARetiredLevelsWin_KeepsItsOwnFacts_AndIsNotCountedAgain()
        {
            // L1 to L20 won in the retired catalog: their pictures in the Collection, two of them Hard.
            PlayerSave save = NewSave(30);
            for (int n = 1; n <= 20; n++) save.Collection.Add(new CollectionEntry("old-" + n, 1, "a", n));
            foreach (string n in new[] { "7", "14" }) save.Stats.Increment(Achievements.FactPrefix + "tough_bloom", n);
            Assert.That(RoundAchievements.Backfill(save, RoundAchievements.Read(new Levels(250), 1, 30)), Is.True);
            Assert.That(Values(save), Is.EqualTo("tough_bloom=3 lotus_mind=1 key_keeper=2 better_together=5 picture_explorer=30"), "thirty wins, thirty pictures; L25 and L30, the links and latches of L21 to L30");
            Assert.That(RoundAchievements.Filled(save), Is.EqualTo(30), "and none is asked for again");
        }

        [Test]
        public void PastWins_AreFilledInOnce_AndAWinMovesTheMarkOn()
        {
            var levels = new Levels(250);
            PlayerSave save = NewSave(30);
            var past = new RoundPastWins(save, levels, () => { });
            past.Start();
            past.Tick(wait: true);
            save.Progression.HighestCompletedLevel = 31;
            RoundAchievements.Record(save, Win(31));
            string values = Values(save);
            int reads = levels.Reads;
            past.Start();
            Assert.That(past.Reading, Is.False, "every win is on record: the content is not touched");
            Assert.That(past.Tick(wait: true), Is.False);
            Assert.That((levels.Reads, Values(save)), Is.EqualTo((reads, values)));
            Assert.That(RoundAchievements.Backfill(save, RoundAchievements.Read(levels, 1, 31)), Is.False, "the same facts again change nothing");
        }

        [Test]
        public void ANewProfile_NeverReadsTheContent()
        {
            var levels = new Levels(250);
            PlayerSave save = NewSave();
            var past = new RoundPastWins(save, levels, () => Assert.Fail("nothing to save"));
            past.Start();
            Assert.That((past.Reading, past.Tick(wait: true)), Is.EqualTo((false, false)));
            for (int n = 1; n <= 3; n++)
            {
                RoundAchievements.Record(save, Win(n));
                save.Progression.HighestCompletedLevel = n;
            }

            past.Start();
            Assert.That((past.Reading, levels.Reads), Is.EqualTo((false, 0)));
        }

        [Test]
        public void ALevelWonWhileThePastIsRead_KeepsItsOwnFacts()
        {
            PlayerSave save = NewSave(13);
            IReadOnlyList<RoundLevelFacts> read = RoundAchievements.Read(new Levels(250), 1, 13);
            save.Progression.HighestCompletedLevel = 14;
            RoundAchievements.Record(save, Win(14, latches: 0));
            Assert.That(RoundAchievements.Backfill(save, read), Is.True);
            Assert.That(RoundAchievements.Filled(save), Is.EqualTo(14), "L14 is on record by its own win");
            Assert.That(RoundAchievements.Missing(save, 250), Is.Null);
            Assert.That(Value(save, "key_keeper"), Is.EqualTo(1), "L7's latch; L14's was not opened in its win");
        }

        [Test]
        public void ATestersJump_CountsAsPastWins_ThePartPastTheLastLevelLater()
        {
            var levels = new Levels(20);
            PlayerSave save = NewSave(999);
            var past = new RoundPastWins(save, levels, () => { });
            past.Start();
            past.Tick(wait: true);
            Assert.That((RoundAchievements.Filled(save), Value(save, "picture_explorer")), Is.EqualTo((20, 20L)));
            Assert.That(RoundAchievements.Missing(save, 20), Is.Null);
            levels.LevelCount = 30;
            past.Start();
            past.Tick(wait: true);
            Assert.That((RoundAchievements.Filled(save), Value(save, "picture_explorer")), Is.EqualTo((30, 30L)), "the next wave's levels");
        }

        [Test]
        public void AJumpWhileThePastIsRead_IsReadNext()
        {
            PlayerSave save = NewSave(5);
            var past = new RoundPastWins(save, new Levels(250), () => { });
            past.Start();
            save.Progression.HighestCompletedLevel = 40;
            past.Start();
            Assert.That(past.Tick(wait: true), Is.True);
            Assert.That(past.Reading, Is.True);
            Assert.That(past.Tick(wait: true), Is.True);
            Assert.That((RoundAchievements.Filled(save), past.Reading), Is.EqualTo((40, false)));
        }

        [Test]
        public void MissingOrBrokenContent_FillsInNothing_AndIsAskedAgain()
        {
            PlayerSave save = NewSave(12);
            var none = new RoundPastWins(save, null, () => Assert.Fail("nothing to save"));
            none.Start();
            Assert.That((none.Reading, none.Tick(wait: true)), Is.EqualTo((false, false)));

            var levels = new Levels(250) { Broken = true };
            var broken = new RoundPastWins(save, levels, () => { });
            broken.Start();
            Assert.That(broken.Tick(wait: true), Is.False);
            Assert.That((Values(save), RoundAchievements.Filled(save), broken.Reading), Is.EqualTo((string.Empty, 0, false)));
            levels.Broken = false;
            broken.Start();
            Assert.That(broken.Tick(wait: true), Is.True);
            Assert.That(RoundAchievements.Filled(save), Is.EqualTo(12));
        }

        [Test]
        public void APhoneThatCannotSave_StillOpensTheGame()
        {
            PlayerSave save = NewSave(12);
            var past = new RoundPastWins(save, new Levels(250), () => throw new IOException("no space left"));
            past.Start();
            Assert.That(past.Tick(wait: true), Is.True, "the frame that writes the facts goes on");
            Assert.That((RoundAchievements.Filled(save), past.Reading), Is.EqualTo((12, false)), "the save's next write carries them");
        }

        [Test]
        public void AMergeWithAnOlderBuildsSave_LeavesItsLevelsToFillIn()
        {
            PlayerSave local = NewSave(10);
            RoundAchievements.Backfill(local, RoundAchievements.Read(new Levels(250), 1, 10));
            PlayerSave older = NewSave(20);
            older.Stats.Increment(Achievements.FactPrefix + "natural_talent", "12");
            PlayerSave merged = SaveMerge.Merge(local, older);
            Assert.That(RoundAchievements.Missing(merged, 250), Is.EqualTo(((int, int)?)(11, 20)));
            Assert.That(RoundAchievements.Backfill(merged, RoundAchievements.Read(new Levels(250), 11, 20)), Is.True);
            Assert.That(Values(merged), Is.EqualTo("natural_talent=1 tough_bloom=3 lotus_mind=1 key_keeper=2 better_together=10 picture_explorer=20"), "with the retired levels' fact");
        }

        [Test]
        public void ThePublishedLevels_FillInWhatTheirWinsWouldRecord()
        {
            RoundContentSet levels = RoundContentLoader.ReadFolder(RoundContentLoader.RepositoryPublishedFolder);
            PlayerSave filled = NewSave(levels.LevelCount);
            Assert.That(RoundAchievements.Backfill(filled, RoundAchievements.Read(levels, 1, levels.LevelCount)), Is.True);
            PlayerSave won = NewSave();
            for (int n = 1; n <= levels.LevelCount; n++)
            {
                RoundLevel level = levels.GetLevel(n);
                RoundAchievements.Record(won, RoundWinFacts.Of(n, level, level.Latches.Count, 1, 0, 5));
            }

            Assert.That(Values(filled), Is.EqualTo(Values(won)));
            Assert.That(Value(filled, "picture_explorer"), Is.EqualTo(levels.LevelCount), "each level has a picture of its own");
            foreach (string id in new[] { "tough_bloom", "lotus_mind", "better_together", "key_keeper" })
                Assert.That(Value(filled, id), Is.GreaterThanOrEqualTo(Achievements.ById(id)!.Tiers[1]), id + "'s second step is within today's levels");
        }
    }
}
