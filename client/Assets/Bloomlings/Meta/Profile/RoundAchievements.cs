using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Client.Services.Save;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Rounds;

namespace Bloomlings.Client.Meta.Profile
{
    /// <summary>
    /// What a won round level tells the achievements. The first five come with the level, the last three only the attempt knows.
    /// </summary>
    /// <param name="Level">The level's number in the main run.</param>
    /// <param name="Class">Its difficulty class.</param>
    /// <param name="Picture">Its picture's code (P####), or null when it has none.</param>
    /// <param name="Linked">Whether it has linked pods.</param>
    /// <param name="Latches">The latches this attempt opened with their keys.</param>
    /// <param name="OwnBoosters">The boosters used but for a guided demo's free ones; the jam's free rescue counts.</param>
    /// <param name="AnyBooster">Whether any booster was used, a guided demo's too.</param>
    /// <param name="PeakPlaces">The most waiting places taken at once.</param>
    public sealed record RoundWinFacts(int Level, RoundClass Class, string? Picture, bool Linked, int Latches, int OwnBoosters, bool AnyBooster, int PeakPlaces)
    {
        /// <summary>The facts of a win of <paramref name="round"/> as level <paramref name="number"/>, as both builds' level screens tell them.</summary>
        /// <param name="boostersUsed">Every booster command of the attempt.</param>
        /// <param name="demoBoosters">Those of them a guided demo asked for.</param>
        public static RoundWinFacts Of(int number, RoundLevel round, int latchesOpened, int boostersUsed, int demoBoosters, int peakPlaces) =>
            new RoundWinFacts(number, round.Class, round.PictureId, RoundLevelFacts.HasLinks(round), latchesOpened, boostersUsed - demoBoosters, boostersUsed > 0, peakPlaces);
    }

    /// <summary>What a level's data alone tells of a win made before the wins were recorded.</summary>
    public sealed record RoundLevelFacts(int Level, RoundClass Class, string? Picture, bool Linked, int Latches)
    {
        /// <summary>Every latch counts as opened: the pods behind a closed one could not have been played.</summary>
        public static RoundLevelFacts Of(int number, RoundLevel round) =>
            new RoundLevelFacts(number, round.Class, round.PictureId, HasLinks(round), round.Latches.Count);

        public static bool HasLinks(RoundLevel round)
        {
            foreach (RoundPod pod in round.Pods)
            {
                if (pod.Group != null) return true;
            }

            return false;
        }
    }

    /// <summary>
    /// The achievements' facts of the round levels, the only levels played today (<see cref="AchievementAttempt"/> did it for the
    /// retired ones). Seven lines move: Tough Bloom, Lotus Mind, Natural Talent, Breathing Room, Better Together, Key Keeper and
    /// Picture Explorer. Each fact stands beside its level (a picture beside its code), the larger value kept, so a replayed level
    /// and a merge of two saves count once. Nothing here writes to disk: a win's facts go with the win's own save.
    /// </summary>
    public static class RoundAchievements
    {
        /// <summary>Natural Talent and Breathing Room count from here on: before it the boosters are still being taught.</summary>
        public const int MasteryFrom = 11;

        /// <summary>Breathing Room: at most this many waiting places taken at once.</summary>
        public const int CalmPlaces = 3;

        /// <summary>
        /// The counter that says how far the wins are on record, 1 to its value: a win moves it on by one, and what lies between
        /// it and the save's progress is filled in from the levels' data once (<see cref="Backfill"/>).
        /// </summary>
        public const string FilledCounter = "achievement.filled";

        /// <summary>Writes a win's facts into the save, before the win itself is saved (they go into one write).</summary>
        public static void Record(PlayerSave save, RoundWinFacts facts)
        {
            RecordLevel(save, facts.Level, facts.Class, facts.Picture, facts.Linked, facts.Latches);
            if (facts.Level >= MasteryFrom && facts.OwnBoosters <= 0) Fact(save, "natural_talent", facts.Level);
            if (facts.Level >= MasteryFrom && !facts.AnyBooster && facts.PeakPlaces <= CalmPlaces) Fact(save, "breathing_room", facts.Level);
            if (Filled(save) == facts.Level - 1) save.Stats.Counters[FilledCounter] = facts.Level;
        }

        /// <summary>The level up to which every win is on record.</summary>
        public static int Filled(PlayerSave save) => (int)Achievements.Count(save, FilledCounter);

        /// <summary>
        /// The past wins not on record yet that the content can tell of, up to <paramref name="lastLevel"/>; null when there are
        /// none. Progress past the last level (a tester's jump) waits for the levels to come.
        /// </summary>
        public static (int From, int To)? Missing(PlayerSave save, int lastLevel)
        {
            int from = Filled(save) + 1;
            int to = Math.Min(save.Progression.HighestCompletedLevel, lastLevel);
            return from <= to ? (from, to) : ((int, int)?)null;
        }

        /// <summary>The facts of levels <paramref name="from"/> to <paramref name="to"/>. It reads their pack: not for a frame.</summary>
        public static IReadOnlyList<RoundLevelFacts> Read(IRoundLevelSource levels, int from, int to)
        {
            var facts = new List<RoundLevelFacts>(Math.Max(0, to - from + 1));
            for (int n = from; n <= to; n++)
            {
                facts.Add(RoundLevelFacts.Of(n, levels.GetLevel(n)));
            }

            return facts;
        }

        /// <summary>
        /// Fills in wins made before they were recorded, from the levels' data (<paramref name="past"/>, in order): the class, the
        /// links, the latches and the picture. Never Natural Talent nor Breathing Room: nobody knows how those levels were won.
        /// Each level is filled in once, none past the save's progress. A level in the Collection was won in the retired catalog
        /// and <see cref="AchievementAttempt"/> wrote that win's own facts: today's level of its number adds none. True when the
        /// mark moved.
        /// </summary>
        public static bool Backfill(PlayerSave save, IReadOnlyList<RoundLevelFacts> past)
        {
            int before = Filled(save);
            int filled = before;
            var retired = new HashSet<int>();
            foreach (CollectionEntry entry in save.Collection) retired.Add(entry.LevelNumber);
            foreach (RoundLevelFacts facts in past)
            {
                if (facts.Level != filled + 1 || facts.Level > save.Progression.HighestCompletedLevel) continue;
                if (!retired.Contains(facts.Level)) RecordLevel(save, facts.Level, facts.Class, facts.Picture, facts.Linked, facts.Latches);
                filled++;
            }

            if (filled == before) return false;

            // The levels won while the data was read are on record by their own wins, which know better than the data.
            var won = new HashSet<long>();
            if (save.Stats.Groups.TryGetValue(Achievements.PictureGroup, out SortedDictionary<string, long>? pictures)) won.UnionWith(pictures.Values);
            while (won.Contains(filled + 1)) filled++;
            save.Stats.Counters[FilledCounter] = filled;
            return true;
        }

        /// <summary>
        /// Whether today's round levels can move <paramref name="def"/>, <paramref name="lastLevel"/> being the last of them. The
        /// Daily Challenge is off, no round level has layers, fountains or the heroes' and themes' pictures, and Chain Reaction
        /// has no rule for the live clock; a line of a level's number needs that level to exist.
        /// </summary>
        public static bool Moves(AchievementDef def, int lastLevel)
        {
            switch (def.Kind)
            {
                case AchievementKind.LevelsWon:
                case AchievementKind.Prestige:
                    return def.Tiers[0] <= lastLevel;
                case AchievementKind.Pictures:
                    return lastLevel > 0;
                case AchievementKind.WinFact:
                    return def.Id switch
                    {
                        "natural_talent" => lastLevel >= MasteryFrom,
                        "breathing_room" => lastLevel >= MasteryFrom,
                        "tough_bloom" => lastLevel > 0,
                        "lotus_mind" => lastLevel > 0,
                        "better_together" => lastLevel > 0,
                        "key_keeper" => lastLevel > 0,
                        _ => false,
                    };
                default:
                    return false;
            }
        }

        private static void RecordLevel(PlayerSave save, int level, RoundClass difficulty, string? picture, bool linked, int latches)
        {
            if (difficulty == RoundClass.Hard) Fact(save, "tough_bloom", level);
            if (difficulty == RoundClass.SuperHard) Fact(save, "lotus_mind", level);
            if (linked) Fact(save, "better_together", level);
            Fact(save, "key_keeper", level, latches);
            if (picture != null)
            {
                // Beside its code, not its level: a picture won on two levels is one.
                SortedDictionary<string, long> pictures = Group(save, Achievements.PictureGroup);
                if (!pictures.ContainsKey(picture)) pictures[picture] = level;
            }
        }

        private static void Fact(PlayerSave save, string id, int level, long amount = 1)
        {
            if (amount < 1) return;
            SortedDictionary<string, long> values = Group(save, Achievements.FactPrefix + id);
            string key = level.ToString(CultureInfo.InvariantCulture);
            values[key] = Math.Max(values.TryGetValue(key, out long old) ? old : 0, amount);
        }

        private static SortedDictionary<string, long> Group(PlayerSave save, string group)
        {
            if (!save.Stats.Groups.TryGetValue(group, out SortedDictionary<string, long>? values))
            {
                values = new SortedDictionary<string, long>(StringComparer.Ordinal);
                save.Stats.Groups[group] = values;
            }

            return values;
        }
    }
}
