using System;
using System.Collections.Generic;
using System.Globalization;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>What a challenge counts: levels of the rounds, or what is done in one of the mini-games.</summary>
    public enum ChallengeKind
    {
        /// <summary>Levels won.</summary>
        Levels,

        /// <summary>Hard and Super Hard levels won.</summary>
        HardLevels,

        /// <summary>Levels won on the first try.</summary>
        FirstTry,

        /// <summary>Cubes of won levels, of any colour.</summary>
        Cubes,

        /// <summary>Cubes of won levels the flowers clear (Bloom's colours).</summary>
        Flowers,

        /// <summary>Tables cleared in Twig's Slingshot.</summary>
        SlingshotTables,

        /// <summary>Beds dug in Sprig's Garden.</summary>
        GardenBeds,

        /// <summary>Recipes guessed in Bloom's Nectar.</summary>
        NectarRecipes,

        /// <summary>Points scored in Droplet Drop.</summary>
        DropletPoints,

        /// <summary>Rolls of the die in Treasure Trail.</summary>
        TreasureRolls,
    }

    /// <summary>A challenge: what it counts, how much of it, and what it brings (Lucky Catch: the fish; Movie Night's bring their thing together, 0).</summary>
    public sealed record ChallengeTask(ChallengeKind Kind, int Target, int Reward = 0)
    {
        /// <summary>"Cubes:1500:3", read back by <see cref="Parse"/>.</summary>
        public string Format() => Kind + ":" + Target.ToString(CultureInfo.InvariantCulture) + ":" + Reward.ToString(CultureInfo.InvariantCulture);

        /// <summary>The challenge of a <see cref="Format"/> line, or null.</summary>
        public static ChallengeTask? Parse(string text)
        {
            string[] part = text.Split(':');
            return part.Length == 3 && Enum.TryParse(part[0], out ChallengeKind kind) && Enum.IsDefined(typeof(ChallengeKind), kind) && !char.IsDigit(part[0][0])
                && int.TryParse(part[1], NumberStyles.None, CultureInfo.InvariantCulture, out int target) && target > 0
                && int.TryParse(part[2], NumberStyles.None, CultureInfo.InvariantCulture, out int reward)
                ? new ChallengeTask(kind, target, reward)
                : null;
        }
    }

    /// <summary>
    /// The challenges the two pages draw from (a first list so that both can be played; the owner, 2026-12-29: "the list of challenges we sort out
    /// later"), and how: seeded, so a set is the same after a restart. Every set holds at least one that levels alone fill
    /// (<see cref="ByLevels"/>), so nobody waits for a mini-game that is not on.
    /// </summary>
    public static class ChallengePlan
    {
        /// <summary>A kind's sizes: small, middle and big.</summary>
        private static readonly (ChallengeKind Kind, int Small, int Middle, int Big)[] Sizes =
        {
            (ChallengeKind.Levels, 2, 4, 6),
            (ChallengeKind.HardLevels, 1, 2, 3),
            (ChallengeKind.FirstTry, 1, 3, 5),
            (ChallengeKind.Cubes, 1500, 3500, 6000),
            (ChallengeKind.Flowers, 200, 500, 900),
            (ChallengeKind.SlingshotTables, 1, 3, 5),
            (ChallengeKind.GardenBeds, 15, 30, 50),
            (ChallengeKind.NectarRecipes, 1, 2, 4),
            (ChallengeKind.DropletPoints, 100, 250, 500),
            (ChallengeKind.TreasureRolls, 3, 6, 8),
        };

        /// <summary>How many of the kinds, first in <see cref="Sizes"/>, levels alone fill.</summary>
        private const int LevelKinds = 5;

        /// <summary>Whether won levels fill it, whatever mini-game is on.</summary>
        public static bool ByLevels(ChallengeKind kind) => Array.FindIndex(Sizes, s => s.Kind == kind) < LevelKinds;

        /// <summary>A challenge of <paramref name="kind"/> at <paramref name="size"/> 0 (small) to 2 (big).</summary>
        public static ChallengeTask Of(ChallengeKind kind, int size, int reward = 0)
        {
            (ChallengeKind Kind, int Small, int Middle, int Big) s = Sizes[Array.FindIndex(Sizes, x => x.Kind == kind)];
            return new ChallengeTask(kind, size <= 0 ? s.Small : size == 1 ? s.Middle : s.Big, reward);
        }

        /// <summary>
        /// <paramref name="count"/> different kinds for set number <paramref name="round"/> of the launch <paramref name="seed"/>, at least
        /// <paramref name="levels"/> of them by levels alone and at least one in a mini-game, none of the <paramref name="before"/> where that leaves enough.
        /// </summary>
        public static List<ChallengeKind> Draw(ulong seed, int round, int count, int levels, IReadOnlyCollection<ChallengeKind> before)
        {
            ulong state = (seed ^ (0x9E3779B97F4A7C15UL * (ulong)(round + 1))) | 1UL;
            int Next(int below)
            {
                state ^= state << 13;
                state ^= state >> 7;
                state ^= state << 17;
                return (int)((state >> 20) % (ulong)below);
            }

            List<ChallengeKind> Mixed(int from, int to)
            {
                var kinds = new List<ChallengeKind>();
                for (int i = from; i < to; i++)
                {
                    kinds.Insert(Next(kinds.Count + 1), Sizes[i].Kind);
                }

                // Those of the set before come last.
                var fresh = new List<ChallengeKind>();
                foreach (ChallengeKind k in kinds)
                {
                    if (!Contains(before, k))
                    {
                        fresh.Add(k);
                    }
                }

                foreach (ChallengeKind k in kinds)
                {
                    if (Contains(before, k))
                    {
                        fresh.Add(k);
                    }
                }

                return fresh;
            }

            List<ChallengeKind> byLevels = Mixed(0, LevelKinds), inGames = Mixed(LevelKinds, Sizes.Length);
            int own = Math.Max(1, Math.Min(count - 1, levels + Next(Math.Max(1, count - levels))));
            var drawn = new List<ChallengeKind>();
            drawn.AddRange(byLevels.GetRange(0, own));
            drawn.AddRange(inGames.GetRange(0, count - own));
            for (int i = drawn.Count - 1; i > 0; i--)
            {
                int j = Next(i + 1);
                (drawn[i], drawn[j]) = (drawn[j], drawn[i]);
            }

            return drawn;
        }

        private static bool Contains(IReadOnlyCollection<ChallengeKind> kinds, ChallengeKind kind)
        {
            foreach (ChallengeKind k in kinds)
            {
                if (k == kind)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>A launch's seed from its name.</summary>
        public static ulong Seed(string run)
        {
            ulong hash = 14695981039346656037UL;
            foreach (char c in run)
            {
                hash = (hash ^ c) * 1099511628211UL;
            }

            return hash;
        }

        internal static bool Text(string line, string key, out string value)
        {
            bool found = line.StartsWith(key, StringComparison.Ordinal);
            value = found ? line.Substring(key.Length).Trim() : string.Empty;
            return found;
        }

        internal static int Number(string text) => int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int n) ? n : 0;
    }
}
