using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Services.Save;

namespace Bloomlings.Client.Meta.Profile
{
    /// <summary>
    /// What the profile shows of the achievements first (product/plans/event-memories-2026-12-24.md, rules 4 to 8): the ones that
    /// reached a step the player has not looked at, and once those were looked at, the goals closest to their next step. The
    /// steps looked at stand in the save's counter group <see cref="SeenGroup"/>, which a merge of two saves joins by the larger
    /// value: seen on one phone is seen on both. Nothing here writes to disk.
    /// </summary>
    public static class AchievementNews
    {
        /// <summary>Per achievement id, the step the player has seen.</summary>
        public const string SeenGroup = Achievements.FactPrefix + "seen";

        /// <summary>The counter that says <see cref="Seed"/> has run in this profile.</summary>
        public const string SeededCounter = "achievement.seeded";

        /// <summary>
        /// The achievements that reached a step not seen yet, the latest first. No clock tells which is the latest: it is the one
        /// whose step came with the highest level (<see cref="Achievements.ReachedAt"/>); equal ones keep the catalog's order.
        /// </summary>
        public static IReadOnlyList<AchievementState> Fresh(PlayerSave save) =>
            LatestFirst(save, Achievements.Of(save).Where(state => state.Tier > Seen(save, state.Def.Id)));

        /// <summary>Everything reached so far is seen. True when anything was new (the caller saves then).</summary>
        public static bool MarkSeen(PlayerSave save)
        {
            bool changed = false;
            foreach (AchievementState state in Achievements.Of(save))
            {
                if (state.Tier <= Seen(save, state.Def.Id))
                {
                    continue;
                }

                if (!save.Stats.Groups.TryGetValue(SeenGroup, out SortedDictionary<string, long>? seen))
                {
                    seen = new SortedDictionary<string, long>(StringComparer.Ordinal);
                    save.Stats.Groups[SeenGroup] = seen;
                }

                seen[state.Def.Id] = state.Tier;
                changed = true;
            }

            return changed;
        }

        /// <summary>
        /// On a profile's first start with the news, the steps it had reached before count as seen, once. It runs before the past
        /// wins are filled in (<see cref="RoundPastWins"/>), so what they add is news. A new profile starts with nothing seen. It
        /// needs no save of its own: until something else is saved, the next start finds the same steps.
        /// </summary>
        public static void Seed(PlayerSave save)
        {
            if (Achievements.Count(save, SeededCounter) > 0)
            {
                return;
            }

            MarkSeen(save);
            save.Stats.Counters[SeededCounter] = 1;
        }

        /// <summary>
        /// The unfinished achievements with the largest share of their next step done (the count and the goal the page shows), only
        /// those today's levels can move (<see cref="RoundAchievements.Moves"/>); equal shares keep the catalog's order. Fewer than
        /// <paramref name="count"/> when fewer are left, and none once the last level is won: nothing moves until new levels come.
        /// </summary>
        /// <param name="lastLevel">The last level the build carries.</param>
        public static IReadOnlyList<AchievementState> NextGoals(PlayerSave save, int lastLevel, int count = 3)
        {
            if (save.Progression.HighestCompletedLevel >= lastLevel)
            {
                return Array.Empty<AchievementState>();
            }

            return Achievements.Of(save)
                .Where(state => !state.Complete && RoundAchievements.Moves(state.Def, lastLevel))
                .OrderByDescending(state => (double)state.Shown / state.Goal)
                .Take(Math.Max(0, count))
                .ToList();
        }

        /// <summary>How many achievements reached at least their first step (the page's "9/27").</summary>
        public static int Earned(PlayerSave save) => Achievements.Of(save).Count(state => state.Tier > 0);

        /// <summary>
        /// The page's order: the new ones of this visit, latest first, then the other earned ones, the ones in progress and the
        /// rest, each in the catalog's order.
        /// </summary>
        /// <param name="fresh">The ids <see cref="Fresh"/> gave when the page opened (they are marked seen by then).</param>
        public static IReadOnlyList<AchievementState> InPageOrder(PlayerSave save, IReadOnlyCollection<string> fresh)
        {
            IReadOnlyList<AchievementState> all = Achievements.Of(save);
            var ordered = new List<AchievementState>(all.Count);
            ordered.AddRange(LatestFirst(save, all.Where(state => fresh.Contains(state.Def.Id))));
            ordered.AddRange(all.Where(state => !fresh.Contains(state.Def.Id))
                .OrderBy(state => state.Tier > 0 ? 0 : state.Value > 0 ? 1 : 2));
            return ordered;
        }

        private static long Seen(PlayerSave save, string id) =>
            save.Stats.Groups.TryGetValue(SeenGroup, out SortedDictionary<string, long>? seen) && seen.TryGetValue(id, out long tier) ? tier : 0;

        private static IReadOnlyList<AchievementState> LatestFirst(PlayerSave save, IEnumerable<AchievementState> states) =>
            states.OrderByDescending(state => Achievements.ReachedAt(save, state)).ToList();
    }
}
