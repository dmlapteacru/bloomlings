using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Services.Save;
using Bloomlings.Core.Rounds;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// What the profile shows of the achievements first (<see cref="AchievementNews"/>): the steps not seen yet, the first start
    /// with it, the next goals and the page's order.
    /// </summary>
    public class AchievementNewsTests
    {
        private const int LastLevel = 250;

        private static PlayerSave NewSave(int highest = 0)
        {
            PlayerSave save = PlayerSave.CreateNew("0a1b2c3d4e5f60718293a4b5c6d7e8f9", new DateTime(2026, 12, 24, 0, 0, 0, DateTimeKind.Utc));
            save.Progression.HighestCompletedLevel = highest;
            return save;
        }

        /// <summary>Wins the next level, as the game does: its facts, then the progress.</summary>
        private static void Win(PlayerSave save, RoundClass roundClass = RoundClass.Normal, bool linked = false, int latches = 0, int own = 1, int peak = 5)
        {
            int level = save.Progression.CurrentLevel;
            RoundAchievements.Record(save, new RoundWinFacts(level, roundClass, "P" + level.ToString("0000"), linked, latches, own, own > 0, peak));
            save.Progression.HighestCompletedLevel = level;
        }

        private static void Fact(PlayerSave save, string id, int levels, int from = 1)
        {
            for (int n = from; n < from + levels; n++) save.Stats.Increment(Achievements.FactPrefix + id, n.ToString(), 1);
        }

        private static string Ids(IEnumerable<AchievementState> states) => string.Join(" ", states.Select(s => s.Def.Id));

        // ---- The steps not seen ----

        [Test]
        public void ANewStep_IsNewsUntilSeen_AndTheNextStepIsNewsAgain()
        {
            PlayerSave save = NewSave();
            AchievementNews.Seed(save);
            Assert.That(AchievementNews.Fresh(save), Is.Empty);
            Win(save);
            Assert.That(Ids(AchievementNews.Fresh(save)), Is.EqualTo("first_bloom"));
            Assert.That(AchievementNews.MarkSeen(save), Is.True);
            Assert.That(AchievementNews.Fresh(save), Is.Empty);
            Assert.That(AchievementNews.MarkSeen(save), Is.False, "nothing new: nothing to save");
            for (int n = 2; n <= 10; n++) Win(save, RoundClass.Hard);
            Assert.That(Ids(AchievementNews.Fresh(save)), Is.EqualTo("picture_explorer tough_bloom"));
            AchievementNews.MarkSeen(save);
            Win(save, RoundClass.Hard);
            AchievementState again = AchievementNews.Fresh(save).Single();
            Assert.That((again.Def.Id, again.Tier), Is.EqualTo(("tough_bloom", 2)), "its second step is news of its own");
        }

        [Test]
        public void TheNews_StartWithTheLatestStep_ReadFromTheLevels()
        {
            PlayerSave save = NewSave(100);
            Fact(save, "tough_bloom", 1, from: 80);
            Fact(save, "lotus_mind", 5, from: 30);
            Fact(save, "better_together", 1, from: 34);
            Fact(save, "natural_talent", 12, from: 88);
            save.Stats.Increment(Achievements.FactPrefix + "key_keeper", "9", 3);
            save.Stats.Increment(Achievements.FactPrefix + "key_keeper", "99", 3);
            // Level 100, the key at 99, the tenth of L88 on, 80, then 34 twice in the catalog's order, 25 and 1.
            Assert.That(Ids(AchievementNews.Fresh(save)), Is.EqualTo("seasoned_gardener key_keeper natural_talent tough_bloom lotus_mind better_together young_gardener first_bloom"));
        }

        [Test]
        public void TheLevelOfAStep_IsReadFromEveryKindOfFact()
        {
            PlayerSave save = NewSave(120);
            for (int n = 1; n <= 4; n++) save.Collection.Add(new CollectionEntry("old-" + n, 1, "a", n * 2));
            save.Collection.Add(new CollectionEntry("old-1", 2, "b", 90));
            save.Stats.Increment(Achievements.PictureGroup, "P0040", 40);
            save.Stats.Increment(Achievements.PictureGroup, "P0050", 50);
            for (int n = 1; n <= 10; n++)
            {
                save.Collection.Add(new CollectionEntry("wood-" + n, 1, "a", 100 + n));
                save.Stats.Increment(Achievements.ThemePrefix + "forest", "wood-" + n);
            }

            save.Stats.Increment(Achievements.DailyCounter, 8);
            Dictionary<string, AchievementState> of = Achievements.Of(save).ToDictionary(s => s.Def.Id);
            Assert.That(Achievements.ReachedAt(save, of["picture_explorer"]), Is.EqualTo(40), "the fifth picture, the old ones counted once");
            Assert.That(Achievements.ReachedAt(save, of["forest_friend"]), Is.EqualTo(110));
            Assert.That(Achievements.ReachedAt(save, of["daily_bloom"]), Is.Zero, "a counter knows no level");
            Assert.That(Achievements.ReachedAt(save, of["seasoned_gardener"]), Is.EqualTo(100));
            Assert.That(Achievements.ReachedAt(save, of["garden_master"]), Is.Zero, "not reached");
            Assert.That(AchievementNews.Fresh(save).Last().Def.Id, Is.EqualTo("daily_bloom"), "with no level to tell, it comes last");
        }

        [Test]
        public void TwoSavesMerged_KeepWhatEitherPlayerSaw()
        {
            PlayerSave local = NewSave(25);
            PlayerSave remote = NewSave(25);
            foreach (PlayerSave save in new[] { local, remote })
            {
                AchievementNews.Seed(save);
                Fact(save, "tough_bloom", 1, from: 5);
            }

            Fact(remote, "lotus_mind", 1, from: 15);
            AchievementNews.MarkSeen(local);
            PlayerSave merged = SaveMerge.Merge(local, remote);
            Assert.That(Ids(AchievementNews.Fresh(merged)), Is.EqualTo("lotus_mind"), "seen on one phone is seen on both; the other's own news stays");
            Assert.That(Ids(AchievementNews.Fresh(SaveMerge.Merge(remote, local))), Is.EqualTo("lotus_mind"));
        }

        // ---- The first start with the news ----

        [Test]
        public void AnOldSave_StartsWithItsStepsSeen_AndThePastWinsAreNews()
        {
            PlayerSave save = NewSave(30);
            Fact(save, "natural_talent", 10, from: 11);
            AchievementNews.Seed(save);
            Assert.That(AchievementNews.Fresh(save), Is.Empty, "First Sprout, Young Gardener and the retired levels' Natural Talent");
            var past = new List<RoundLevelFacts>();
            for (int n = 1; n <= 30; n++) past.Add(new RoundLevelFacts(n, n == 30 ? RoundClass.SuperHard : n == 20 ? RoundClass.Hard : RoundClass.Normal, "P" + n.ToString("0000"), false, 0));
            Assert.That(RoundAchievements.Backfill(save, past), Is.True);
            Assert.That(Ids(AchievementNews.Fresh(save)), Is.EqualTo("lotus_mind picture_explorer tough_bloom"), "L30, the 25th picture, L20");
            AchievementNews.Seed(save);
            Assert.That(AchievementNews.Fresh(save).Count, Is.EqualTo(3), "seeded once: the news wait for the player");
        }

        [Test]
        public void ANewProfile_IsSeededWithNothing()
        {
            PlayerSave save = NewSave();
            AchievementNews.Seed(save);
            Assert.That(save.Stats.Groups.ContainsKey(AchievementNews.SeenGroup), Is.False);
            Win(save);
            AchievementNews.Seed(save);
            Assert.That(Ids(AchievementNews.Fresh(save)), Is.EqualTo("first_bloom"), "the next start hides nothing");
            Assert.That(AchievementNews.Fresh(SaveMerge.Clone(save)).Count, Is.EqualTo(1), "nor does the save file");
        }

        [Test]
        public void TheSavesOwnNames_AreNoAchievements()
        {
            foreach (string name in new[] { AchievementNews.SeenGroup, AchievementNews.SeededCounter, RoundAchievements.FilledCounter })
                Assert.That(Achievements.All.Any(a => Achievements.FactPrefix + a.Id == name), Is.False, name);
            Assert.That(Achievements.ById("picture_explorer")!.Kind, Is.EqualTo(AchievementKind.Pictures));
            Assert.That(Achievements.PictureGroup, Is.EqualTo(Achievements.FactPrefix + "picture_explorer"));
        }

        // ---- The next goals ----

        [Test]
        public void TheNextGoals_AreTheClosest_InAStableOrder()
        {
            PlayerSave save = NewSave(20);
            Fact(save, "key_keeper", 4);
            Fact(save, "tough_bloom", 5);
            Fact(save, "better_together", 6);
            // 4/5, then 20/25 of the levels and the pictures' none; 6/10; 5/10.
            Assert.That(Ids(AchievementNews.NextGoals(save, LastLevel)), Is.EqualTo("key_keeper young_gardener better_together"));
            Assert.That(Ids(AchievementNews.NextGoals(save, LastLevel, 4)), Is.EqualTo("key_keeper young_gardener better_together tough_bloom"));
            Assert.That(AchievementNews.NextGoals(save, LastLevel, 0), Is.Empty);
            Assert.That(Ids(AchievementNews.NextGoals(NewSave(), LastLevel)), Is.EqualTo("first_bloom natural_talent breathing_room"), "a new player's, in the catalog's order");
        }

        [Test]
        public void TheNextGoals_NeverOfferALineTodaysLevelsCannotMove()
        {
            var never = new HashSet<string>
            {
                "daily_bloom", "deep_roots", "spring_keeper", "chain_reaction", "hero_sprig", "hero_bloom", "hero_drop", "hero_twig",
                "forest_friend", "sweet_life", "sea_stories", "space_garden", "grove_keeper", "golden_gardener", "bloom_legend", "heart_of_bloomlings",
            };
            PlayerSave save = NewSave(249);
            save.Stats.Increment(Achievements.DailyCounter, 99);
            foreach (string id in new[] { "deep_roots", "spring_keeper", "chain_reaction" }) Fact(save, id, 49);
            Fact(save, "theme.forest", 9);
            IReadOnlyList<AchievementState> goals = AchievementNews.NextGoals(save, LastLevel, 27);
            Assert.That(goals.Select(g => g.Def.Id).Where(never.Contains), Is.Empty);
            Assert.That(goals[0].Def.Id, Is.EqualTo("garden_master"));
            Assert.That(goals.Count, Is.EqualTo(8), "the seven lines and Garden Master");
            Assert.That(Ids(AchievementNews.NextGoals(save, 249, 27)), Does.Not.Contain("garden_master"), "Level 250 does not exist yet");
            Assert.That(Ids(AchievementNews.NextGoals(save, 500, 27)), Does.Contain("grove_keeper"), "and Level 500 one day does");
            Assert.That(AchievementNews.NextGoals(save, 0, 27), Is.Empty, "no levels, no goals");
            Assert.That(goals.Any(g => g.Complete), Is.False);
        }

        [Test]
        public void TheNextGoals_AreFewerWhenFewerAreLeft_AndNoneOnceTheLastLevelIsWon()
        {
            PlayerSave save = NewSave(LastLevel - 1);
            foreach (AchievementDef def in Achievements.All.Where(a => a.Kind == AchievementKind.WinFact)) Fact(save, def.Id, 250);
            for (int n = 1; n <= 100; n++) save.Stats.Increment(Achievements.PictureGroup, "P" + n.ToString("0000"), n);
            Assert.That(Ids(AchievementNews.NextGoals(save, LastLevel)), Is.EqualTo("garden_master"));

            PlayerSave last = NewSave(LastLevel);
            Fact(last, "key_keeper", 85);
            Fact(last, "tough_bloom", 29);
            Assert.That(AchievementNews.NextGoals(last, LastLevel), Is.Empty, "no level is left to move them");
            Assert.That(Ids(AchievementNews.NextGoals(last, LastLevel + 50)), Is.EqualTo("key_keeper tough_bloom natural_talent"), "the next levels do again");
            Assert.That(AchievementNews.NextGoals(NewSave(999), LastLevel), Is.Empty, "a tester's jump past them");
        }

        // ---- The page ----

        [Test]
        public void ThePage_StartsWithTheNewOnes_ThenTheEarned_TheMoving_AndTheRest()
        {
            PlayerSave save = NewSave(25);
            AchievementNews.Seed(save);
            Fact(save, "breathing_room", 1, from: 12);
            Fact(save, "lotus_mind", 1, from: 15);
            Fact(save, "key_keeper", 2, from: 20);
            List<string> fresh = AchievementNews.Fresh(save).Select(s => s.Def.Id).ToList();
            Assert.That(fresh, Is.EqualTo(new[] { "lotus_mind", "breathing_room" }));
            AchievementNews.MarkSeen(save);
            IReadOnlyList<AchievementState> page = AchievementNews.InPageOrder(save, fresh);
            Assert.That(page.Select(s => s.Def.Id), Is.EquivalentTo(Achievements.All.Select(a => a.Id)));
            Assert.That(Ids(page.Take(9)), Is.EqualTo("lotus_mind breathing_room first_bloom young_gardener key_keeper seasoned_gardener garden_master grove_keeper golden_gardener"));
            Assert.That(page[10].Def.Id, Is.EqualTo("heart_of_bloomlings"), "the last line the levels' number moves");
            Assert.That(Ids(page.Skip(11).Take(3)), Is.EqualTo("hero_sprig hero_bloom hero_drop"), "then the ones not begun, as in the catalog");
            Assert.That(Ids(AchievementNews.InPageOrder(save, Array.Empty<string>()).Take(4)), Is.EqualTo("first_bloom breathing_room lotus_mind young_gardener"));
            Assert.That(Ids(AchievementNews.InPageOrder(save, new HashSet<string> { "breathing_room", "lotus_mind", "no_such" }).Take(2)), Is.EqualTo("lotus_mind breathing_room"));
            Assert.That(AchievementNews.Earned(save), Is.EqualTo(4));
        }
    }
}
