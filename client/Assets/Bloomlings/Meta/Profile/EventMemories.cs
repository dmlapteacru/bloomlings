using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Client.Services.Save;

namespace Bloomlings.Client.Meta.Profile
{
    /// <summary>One finished event in the player's memories: its launch, the day its grand chest was collected (null when nobody knows it) and whether its photo was not opened yet.</summary>
    public sealed record EventMemory(string Id, DateTime? Day, bool New);

    /// <summary>
    /// The finished reconstruction events a player keeps (the profile's Memory Lane, the owner's word of 2026-12-24: "the final
    /// pictures must be kept in the player's profile"; the plan is <c>product/plans/event-memories-2026-12-24.md</c>). A memory belongs
    /// to an event's launch ("rooftop_romance_2027"), so next year's launch gives a photo of its own and a repeat of the same launch
    /// none. It is written when the grand chest is collected; for a player who finished an event before this existed it is found from
    /// what is left of it (<see cref="Find"/>: the event's own state, or the chest's entry in the save's grant ledger, either of which
    /// may be missing) and shows as new, with no guide. Kept in the save's statistic groups, which two devices' saves merge by the
    /// larger value: what was collected or seen on either stays so. Nothing here writes the save to the disk: the caller persists.
    /// </summary>
    public static class EventMemories
    {
        /// <summary>launch → the collecting's UTC second (<see cref="UnknownDay"/> when nobody knows it).</summary>
        public const string GotGroup = "memory.got";

        /// <summary>launch → 1 once the memories' page showed it (the plaque's and the avatar's "!" go).</summary>
        public const string SeenGroup = "memory.seen";

        /// <summary>launch → 1 once its photo was opened (its NEW goes).</summary>
        public const string OpenedGroup = "memory.opened";

        /// <summary>The guide of the first finished event: owed (1), how often it began, done (1).</summary>
        public const string GuideOwedCounter = "memory.guide.owed", GuideBegunCounter = "memory.guide.begun", GuideDoneCounter = "memory.guide.done";

        /// <summary>The guide begins at most this often: left half way twice, it does not come back.</summary>
        public const int GuideTries = 2;

        /// <summary>The recorded value of a memory whose day nobody knows (a server economy writes no ledger entry).</summary>
        public const long UnknownDay = 1;

        private static readonly DateTime Epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        /// <summary>
        /// Keeps the launch <paramref name="id"/>, collected at <paramref name="utc"/>: true when it was not kept yet. A launch collected
        /// again (the prototype's start over) keeps its first day but is new again, so its flight and its marks make sense.
        /// </summary>
        public static bool Keep(PlayerSave save, string id, DateTime? utc)
        {
            SortedDictionary<string, long> got = Group(save, GotGroup);
            bool first = !got.TryGetValue(id, out long at);
            if (first || at <= UnknownDay)
            {
                got[id] = utc == null ? UnknownDay : Math.Max(UnknownDay + 1, (long)(utc.Value.ToUniversalTime() - Epoch).TotalSeconds);
            }

            Remove(save, SeenGroup, id);
            Remove(save, OpenedGroup, id);
            return first;
        }

        /// <summary>
        /// Finds a memory of the launch <paramref name="id"/> made before the memories existed: from the event's own state
        /// (<paramref name="completed"/>: its chest was collected in this run or an earlier one) or from the chest's ledger entry, by its
        /// product <paramref name="grandReward"/> (never by its key: a merged save holds another device's player). Returns whether one was
        /// added; its day is the ledger's, when there is one.
        /// </summary>
        public static bool Find(PlayerSave save, string id, string grandReward, bool completed)
        {
            if (Has(save, id))
            {
                return false;
            }

            DateTime? day = null;
            foreach (LedgerEntry entry in save.Purchases.Ledger)
            {
                if (entry.ProductId == grandReward)
                {
                    completed = true;
                    if (DateTime.TryParse(entry.GrantedAt, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out DateTime at)
                        && (day == null || at < day))
                    {
                        day = at;
                    }
                }
            }

            return completed && Keep(save, id, day);
        }

        public static bool Has(PlayerSave save, string id) => Value(save, GotGroup, id) > 0;

        /// <summary>The kept memories among <paramref name="known"/> launches (the catalog's), the last collected first; an unknown day after the known ones, in the catalog's order.</summary>
        public static IReadOnlyList<EventMemory> All(PlayerSave save, IReadOnlyList<string> known)
        {
            var all = new List<(EventMemory Memory, long At, int Index)>();
            for (int i = 0; i < known.Count; i++)
            {
                long at = Value(save, GotGroup, known[i]);
                if (at > 0)
                {
                    all.Add((new EventMemory(known[i], at <= UnknownDay ? null : Epoch.AddSeconds(at), Value(save, OpenedGroup, known[i]) == 0), at, i));
                }
            }

            all.Sort((a, b) => a.At != b.At ? b.At.CompareTo(a.At) : b.Index.CompareTo(a.Index));
            var memories = new List<EventMemory>(all.Count);
            foreach ((EventMemory memory, _, _) in all)
            {
                memories.Add(memory);
            }

            return memories;
        }

        /// <summary>Whether one of <paramref name="known"/> was collected and the memories' page has not shown it yet (the plaque's "!").</summary>
        public static bool HasNews(PlayerSave save, IReadOnlyList<string> known)
        {
            foreach (string id in known)
            {
                if (Value(save, GotGroup, id) > 0 && Value(save, SeenGroup, id) == 0)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The memories' page opened: every kept one was shown. True when that changed something.</summary>
        public static bool MarkSeen(PlayerSave save)
        {
            if (!save.Stats.Groups.TryGetValue(GotGroup, out SortedDictionary<string, long>? got))
            {
                return false;
            }

            bool changed = false;
            foreach (string id in got.Keys)
            {
                changed |= Set(save, SeenGroup, id);
            }

            return changed;
        }

        /// <summary>A photo opened: its NEW goes. True when that changed something.</summary>
        public static bool MarkOpened(PlayerSave save, string id) => Has(save, id) && Set(save, OpenedGroup, id);

        // ---- The guide of the first finished event ----

        /// <summary>The guide waits: owed since a chest was collected, not finished, not begun too often.</summary>
        public static bool GuideWaits(PlayerSave save) =>
            Achievements.Count(save, GuideOwedCounter) > 0 && Achievements.Count(save, GuideDoneCounter) == 0 && Achievements.Count(save, GuideBegunCounter) < GuideTries;

        /// <summary>A grand chest was collected: the guide is owed, unless the player has been through it.</summary>
        public static bool OweGuide(PlayerSave save)
        {
            if (Achievements.Count(save, GuideDoneCounter) > 0 || Achievements.Count(save, GuideOwedCounter) > 0)
            {
                return false;
            }

            save.Stats.Counters[GuideOwedCounter] = 1;
            return true;
        }

        /// <summary>The guide began (its first step came up).</summary>
        public static void GuideBegun(PlayerSave save) => save.Stats.Counters[GuideBegunCounter] = Achievements.Count(save, GuideBegunCounter) + 1;

        /// <summary>The player opened a photo, led by the guide or alone. True the first time (the caller saves then).</summary>
        public static bool GuideDone(PlayerSave save)
        {
            if (Achievements.Count(save, GuideDoneCounter) > 0)
            {
                return false;
            }

            save.Stats.Counters[GuideDoneCounter] = 1;
            return true;
        }

        /// <summary>The prototype's start over: the guide may be seen again after the next chest.</summary>
        public static void ForgetGuide(PlayerSave save)
        {
            save.Stats.Counters.Remove(GuideOwedCounter);
            save.Stats.Counters.Remove(GuideBegunCounter);
            save.Stats.Counters.Remove(GuideDoneCounter);
        }

        private static long Value(PlayerSave save, string group, string id) =>
            save.Stats.Groups.TryGetValue(group, out SortedDictionary<string, long>? values) && values.TryGetValue(id, out long value) ? value : 0;

        private static SortedDictionary<string, long> Group(PlayerSave save, string group)
        {
            if (!save.Stats.Groups.TryGetValue(group, out SortedDictionary<string, long>? values))
            {
                values = new SortedDictionary<string, long>(StringComparer.Ordinal);
                save.Stats.Groups[group] = values;
            }

            return values;
        }

        private static bool Set(PlayerSave save, string group, string id)
        {
            if (Value(save, group, id) == 1)
            {
                return false;
            }

            Group(save, group)[id] = 1;
            return true;
        }

        private static void Remove(PlayerSave save, string group, string id)
        {
            if (save.Stats.Groups.TryGetValue(group, out SortedDictionary<string, long>? values) && values.Remove(id) && values.Count == 0)
            {
                save.Stats.Groups.Remove(group);
            }
        }
    }
}
