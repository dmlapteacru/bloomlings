using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Client.Services.Save;
using Bloomlings.Core.Progression;

namespace Bloomlings.Client.Meta.Profile
{
    public enum AchievementKind { LevelsWon, Pictures, DailyChallenges, WinFact, Prestige, Theme, HeroPicture }

    /// <summary>A stable achievement line. Its id also names its badge image and profile cosmetic.</summary>
    public sealed record AchievementDef(string Id, AchievementKind Kind, string NameKey, IReadOnlyList<long> Tiers)
    {
        public string BadgeId => "badge.achievement." + Id;
    }

    public readonly struct AchievementState
    {
        public AchievementState(AchievementDef def, long value)
        {
            Def = def;
            Value = Math.Max(0, value);
            int tier = 0;
            while (tier < def.Tiers.Count && Value >= def.Tiers[tier]) tier++;
            Tier = tier;
            Goal = def.Tiers[Math.Min(tier, def.Tiers.Count - 1)];
        }

        public AchievementDef Def { get; }
        public long Value { get; }
        public int Tier { get; }
        public long Goal { get; }
        public bool Complete => Tier >= Def.Tiers.Count;
        public long Shown => Math.Min(Value, Goal);
    }

    /// <summary>
    /// The game's badge catalog. Level facts are stored per level, so replaying a win and merging offline saves cannot
    /// double-count it. Old saves can reconstruct first win, collection, daily and prestige; a round level's win adds its facts
    /// through <see cref="RoundAchievements"/>, which also fills in the wins made before that.
    /// </summary>
    public static class Achievements
    {
        public const string DailyCounter = "dailyChallengesWon";
        public const string LevelsCounter = "levelsWon";
        public const string FactPrefix = "achievement.";
        public const string ThemePrefix = "achievement.theme.";

        /// <summary>
        /// The pictures of the round levels won, each by its code with the level it was won on. A code is counted by its key, so
        /// a picture is one whatever number stands beside it, and a level counts one picture (<see cref="PictureLevels"/>;
        /// <see cref="CollectionEntry"/> keeps the retired levels' pictures).
        /// </summary>
        public const string PictureGroup = FactPrefix + "picture_explorer";

        private static AchievementDef Def(string id, AchievementKind kind, params long[] tiers) =>
            new AchievementDef(id, kind, "profile.achievement." + id, tiers);

        public static IReadOnlyList<AchievementDef> All { get; } = new[]
        {
            Def("first_bloom", AchievementKind.LevelsWon, 1),
            Def("hero_sprig", AchievementKind.HeroPicture, 1),
            Def("hero_bloom", AchievementKind.HeroPicture, 1),
            Def("hero_drop", AchievementKind.HeroPicture, 1),
            Def("hero_twig", AchievementKind.HeroPicture, 1),
            Def("natural_talent", AchievementKind.WinFact, 1, 10, 50, 250),
            Def("breathing_room", AchievementKind.WinFact, 1, 10, 50),
            Def("tough_bloom", AchievementKind.WinFact, 1, 10, 50),
            Def("lotus_mind", AchievementKind.WinFact, 1, 5, 25),
            Def("chain_reaction", AchievementKind.WinFact, 1, 10, 50),
            Def("key_keeper", AchievementKind.WinFact, 5, 25, 100),
            Def("deep_roots", AchievementKind.WinFact, 1, 10, 50),
            Def("better_together", AchievementKind.WinFact, 1, 10, 50),
            Def("spring_keeper", AchievementKind.WinFact, 1, 10, 50),
            Def("picture_explorer", AchievementKind.Pictures, 5, 25, 100),
            Def("daily_bloom", AchievementKind.DailyChallenges, 1, 7, 30, 100),
            Def("young_gardener", AchievementKind.Prestige, 25),
            Def("seasoned_gardener", AchievementKind.Prestige, 100),
            Def("garden_master", AchievementKind.Prestige, 250),
            Def("grove_keeper", AchievementKind.Prestige, 500),
            Def("golden_gardener", AchievementKind.Prestige, 1000),
            Def("bloom_legend", AchievementKind.Prestige, 2500),
            Def("heart_of_bloomlings", AchievementKind.Prestige, 5000),
            Def("forest_friend", AchievementKind.Theme, 10),
            Def("sweet_life", AchievementKind.Theme, 10),
            Def("sea_stories", AchievementKind.Theme, 10),
            Def("space_garden", AchievementKind.Theme, 5),
        };

        private static readonly IReadOnlyDictionary<string, string> ThemeOf = new Dictionary<string, string>
        {
            ["forest_friend"] = "forest", ["sweet_life"] = "sweets",
            ["sea_stories"] = "sea", ["space_garden"] = "space",
        };

        public static AchievementDef? ById(string id)
        {
            foreach (AchievementDef def in All) if (def.Id == id) return def;
            return null;
        }

        public static IReadOnlyList<AchievementState> Of(PlayerSave save)
        {
            var states = new List<AchievementState>(All.Count);
            foreach (AchievementDef def in All) states.Add(new AchievementState(def, ValueOf(save, def)));
            return states;
        }

        private static long ValueOf(PlayerSave save, AchievementDef def) => def.Kind switch
        {
            AchievementKind.LevelsWon => Math.Min(1, save.Progression.HighestCompletedLevel),
            AchievementKind.Pictures => PictureLevels(save).Count,
            AchievementKind.DailyChallenges => Count(save, DailyCounter),
            AchievementKind.Prestige => Math.Min(save.Progression.HighestCompletedLevel, def.Tiers[0]),
            AchievementKind.Theme => SumGroup(save, ThemePrefix + ThemeOf[def.Id]),
            AchievementKind.HeroPicture => HeroCollected(save, def.Id) ? 1 : 0,
            _ => SumGroup(save, FactPrefix + def.Id),
        };

        /// <summary>
        /// The level whose win reached <paramref name="state"/>'s last step, read from the facts themselves (each knows its
        /// level); 0 when no step is reached or nothing tells the level (the Daily Challenge's wins are only counted).
        /// </summary>
        public static int ReachedAt(PlayerSave save, AchievementState state)
        {
            if (state.Tier == 0) return 0;
            AchievementDef def = state.Def;
            long goal = def.Tiers[state.Tier - 1];
            var facts = new List<(int Level, long Amount)>();
            switch (def.Kind)
            {
                case AchievementKind.LevelsWon:
                case AchievementKind.Prestige:
                    return (int)goal;
                case AchievementKind.HeroPicture:
                    foreach (HeroMilestone hero in HeroMilestones.All)
                        if (hero.PictureId == def.Id) return hero.Level;
                    return 0;
                case AchievementKind.DailyChallenges:
                    return 0;
                case AchievementKind.Pictures:
                    foreach (int level in PictureLevels(save).Values) facts.Add((level, 1));
                    break;
                case AchievementKind.Theme:
                    Dictionary<string, int> levels = PictureLevels(save);
                    foreach (KeyValuePair<string, long> fact in Facts(save, ThemePrefix + ThemeOf[def.Id]))
                        facts.Add((levels.TryGetValue(fact.Key, out int won) ? won : 0, fact.Value));
                    break;
                default:
                    foreach (KeyValuePair<string, long> fact in Facts(save, FactPrefix + def.Id))
                        facts.Add((int.TryParse(fact.Key, NumberStyles.None, CultureInfo.InvariantCulture, out int at) ? at : 0, fact.Value));
                    break;
            }

            facts.Sort((a, b) => a.Level.CompareTo(b.Level));
            long sum = 0;
            foreach ((int level, long amount) in facts)
            {
                sum += amount;
                if (sum >= goal) return level;
            }

            return 0;
        }

        /// <summary>Whether the first step is reached. Only this line is counted: a worn badge asks on every frame of Home.</summary>
        public static bool Unlocked(PlayerSave save, string id)
        {
            AchievementDef? def = ById(id);
            return def != null && ValueOf(save, def) >= def.Tiers[0];
        }

        public static long Count(PlayerSave save, string counter) =>
            save.Stats.Counters.TryGetValue(counter, out long value) ? value : 0;

        private static bool HeroCollected(PlayerSave save, string id)
        {
            foreach (HeroMilestone hero in HeroMilestones.All)
                if (hero.PictureId == id)
                    foreach (CollectionEntry entry in save.Collection)
                        if (entry.LevelNumber == hero.Level && entry.PictureId == hero.PictureId) return true;
            return false;
        }

        private static long SumGroup(PlayerSave save, string group)
        {
            long sum = 0;
            foreach (KeyValuePair<string, long> fact in Facts(save, group)) sum += fact.Value;
            return sum;
        }

        private static readonly SortedDictionary<string, long> NoFacts = new SortedDictionary<string, long>(StringComparer.Ordinal);

        private static SortedDictionary<string, long> Facts(PlayerSave save, string group) =>
            save.Stats.Groups.TryGetValue(group, out SortedDictionary<string, long>? facts) ? facts : NoFacts;

        /// <summary>
        /// Every picture won and the first level it was won on: the Collection's and the round levels'. A level gives one
        /// picture, so a round level's code counts only where nothing else stands at its level: not beside the Collection's
        /// picture of the retired level, nor beside another code (new content redrew the level, and it was won again or on
        /// another phone).
        /// </summary>
        private static Dictionary<string, int> PictureLevels(PlayerSave save)
        {
            SortedDictionary<string, long> rounds = Facts(save, PictureGroup);
            var levels = new Dictionary<string, int>(save.Collection.Count + rounds.Count, StringComparer.Ordinal);
            var told = new HashSet<int>(save.Collection.Count + rounds.Count);
            void Won(string picture, int level)
            {
                if (!levels.TryGetValue(picture, out int first) || level < first) levels[picture] = level;
            }

            foreach (CollectionEntry entry in save.Collection)
            {
                Won(entry.PictureId, entry.LevelNumber);
                told.Add(entry.LevelNumber);
            }

            foreach (KeyValuePair<string, long> fact in rounds)
                if (told.Add((int)fact.Value)) Won(fact.Key, (int)fact.Value);
            return levels;
        }
    }
}
