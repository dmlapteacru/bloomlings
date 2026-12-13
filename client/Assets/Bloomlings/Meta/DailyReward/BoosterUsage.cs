using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Client.Services.Save;

namespace Bloomlings.Client.Meta.DailyReward
{
    /// <summary>The Daily Reward's two boosters of a day (the owner, 2026-12-13): step 3's to try and step 5's most used.</summary>
    public readonly struct DayBoosters
    {
        public DayBoosters(BoosterKind trial, BoosterKind favourite)
        {
            Trial = trial;
            Favourite = favourite;
        }

        /// <summary>Step 3's: another booster than <see cref="Favourite"/>, the less used one, for the player to try.</summary>
        public BoosterKind Trial { get; }

        /// <summary>Step 5's: the booster the player used most over the last days.</summary>
        public BoosterKind Favourite { get; }
    }

    /// <summary>
    /// The player's booster uses and the Daily Reward's boosters of the day (the owner, 2026-12-13: "the 5th step gives the
    /// booster used most, the 3rd another one to try; Color Burst" (our Bloom Burst) "never"; "at first the cheapest one,
    /// later adjusted every day from the statistics, worked out at the app's load from the past"). Engine-free.
    /// <para>
    /// Each charge taken in a level (bought or held; never the free guided demo) counts in the save's stats: the lifetime
    /// group <c>boostersUsed</c> (kind id → uses) and the group <c>boostersByDay</c> (<c>yyyy-MM-dd:kind</c> → uses), kept for
    /// <see cref="WindowDays"/> days. The day's boosters come from the days before today only, so today's uses never move
    /// them during the day.
    /// </para>
    /// <para>
    /// The candidates are Extra Slot, Shuffle and Return (never Bloom Burst), cheapest per charge first. With fewer than
    /// <see cref="ColdStartUses"/> uses in the window the two cheapest take turns by the day (one on step 5, the other on
    /// step 3). After that step 5 takes the most used (a tie: the cheaper) and step 3 the less used of the other two (a tie:
    /// they take turns by the day).
    /// </para>
    /// REMOTE-CONFIG-DEFERRED: the window, the cold start and the one charge a step are local, like the free-booster ad's cap.
    /// </summary>
    public static class BoosterUsage
    {
        public const string LifetimeGroup = "boostersUsed";
        public const string DailyGroup = "boostersByDay";

        /// <summary>The days of uses the day's boosters look at (before today).</summary>
        public const int WindowDays = 14;

        /// <summary>Below this many uses in the window the cheapest boosters take turns.</summary>
        public const int ColdStartUses = 5;

        /// <summary>The boosters the Daily Reward gives, in the order the ties break (cheapest per charge first: Extra Slot and
        /// Shuffle 400, Return 500).</summary>
        public static readonly BoosterKind[] Candidates = { BoosterKind.ExtraSlot, BoosterKind.Shuffle, BoosterKind.Return };

        /// <summary>A booster's id in the stats (the booster bar's and the owner's icons' ids).</summary>
        public static string IdOf(BoosterKind kind) => kind switch
        {
            BoosterKind.ExtraSlot => "extra_slot",
            BoosterKind.Shuffle => "shuffle",
            BoosterKind.Return => "return",
            _ => "bloom_burst",
        };

        /// <summary>One use of <paramref name="kind"/> on <paramref name="utcDay"/>; days that left the window are dropped.</summary>
        public static void Record(PlayerSave save, BoosterKind kind, DateTime utcDay)
        {
            save.Stats.Increment(LifetimeGroup, IdOf(kind));
            save.Stats.Increment(DailyGroup, KeyOf(utcDay, kind));
            Prune(save, utcDay);
        }

        /// <summary>A refused use given back: the count recorded for it is taken back.</summary>
        public static void Unrecord(PlayerSave save, BoosterKind kind, DateTime utcDay)
        {
            Take(save, LifetimeGroup, IdOf(kind));
            Take(save, DailyGroup, KeyOf(utcDay, kind));
        }

        /// <summary>The uses of <paramref name="kind"/> in the <see cref="WindowDays"/> days before <paramref name="utcToday"/>.</summary>
        public static long UsesBefore(PlayerSave save, BoosterKind kind, DateTime utcToday)
        {
            if (!save.Stats.Groups.TryGetValue(DailyGroup, out SortedDictionary<string, long>? days))
            {
                return 0;
            }

            long uses = 0;
            for (int d = 1; d <= WindowDays; d++)
            {
                if (days.TryGetValue(KeyOf(utcToday.AddDays(-d), kind), out long n))
                {
                    uses += n;
                }
            }

            return uses;
        }

        /// <summary>The Daily Reward's boosters of <paramref name="utcToday"/>.</summary>
        public static DayBoosters For(PlayerSave save, DateTime utcToday)
        {
            bool odd = (utcToday.Date - new DateTime(2000, 1, 1)).Days % 2 != 0;
            var uses = new long[Candidates.Length];
            long total = 0;
            for (int i = 0; i < Candidates.Length; i++)
            {
                uses[i] = UsesBefore(save, Candidates[i], utcToday);
                total += uses[i];
            }

            if (total < ColdStartUses)
            {
                return odd ? new DayBoosters(Candidates[0], Candidates[1]) : new DayBoosters(Candidates[1], Candidates[0]);
            }

            int favourite = 0;
            for (int i = 1; i < Candidates.Length; i++)
            {
                if (uses[i] > uses[favourite])
                {
                    favourite = i;
                }
            }

            int a = -1, b = -1;
            for (int i = 0; i < Candidates.Length; i++)
            {
                if (i == favourite) continue;
                if (a < 0) a = i; else b = i;
            }

            int trial = uses[a] < uses[b] ? a : uses[b] < uses[a] ? b : (odd ? b : a);
            return new DayBoosters(Candidates[trial], Candidates[favourite]);
        }

        private static string KeyOf(DateTime utcDay, BoosterKind kind) =>
            utcDay.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ":" + IdOf(kind);

        private static void Take(PlayerSave save, string group, string key)
        {
            if (save.Stats.Groups.TryGetValue(group, out SortedDictionary<string, long>? counts) && counts.TryGetValue(key, out long n) && n > 0)
            {
                counts[key] = n - 1;
            }
        }

        private static void Prune(PlayerSave save, DateTime utcToday)
        {
            if (!save.Stats.Groups.TryGetValue(DailyGroup, out SortedDictionary<string, long>? days))
            {
                return;
            }

            string oldest = utcToday.AddDays(-WindowDays).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            var gone = new List<string>();
            foreach (string key in days.Keys)
            {
                if (string.CompareOrdinal(key, oldest) < 0)
                {
                    gone.Add(key);
                }
            }

            foreach (string key in gone)
            {
                days.Remove(key);
            }
        }
    }
}
