using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Client.Services.Save;
using Bloomlings.Core.Definitions;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>One of the race's five: its id (0 the player) and its name (the player's is "You" on the page).</summary>
    public sealed record GardenRacer(int Id, string Name);

    /// <summary>A racer's standing: its score, when it reached that score (seconds from the start, for ties) and its place (1 first).</summary>
    public readonly struct GardenStanding
    {
        public GardenStanding(GardenRacer racer, int score, double reachedSeconds, int place)
        {
            Racer = racer;
            Score = score;
            ReachedSeconds = reachedSeconds;
            Place = place;
        }

        public GardenRacer Racer { get; }

        public int Score { get; }

        public double ReachedSeconds { get; }

        public int Place { get; }
    }

    /// <summary>A place's prize (the first three): coins and booster charges.</summary>
    public sealed record GardenRacePrize(int Coins, BoosterGrant Boosters);

    /// <summary>
    /// The race's plan (the owner's GardenRace_Unity_Assets.zip of 2026-12-20, his README_RU.md "Rules"): five racers, two hours
    /// from the group's start, the highest score wins (no finish line, no score limit); a won level gives 1, 2 or 3 snails by its
    /// class, times the streak's multiplier taken before the streak grows (×1, ×2, ×5, ×10 after 0, 1, 2, 3 or more wins in a
    /// row); a lost level keeps the snails and only ends the streak. The prizes are his demo's (examples, as his README says).
    /// </summary>
    public static class GardenRacePlan
    {
        /// <summary>The race's length from the group's start.</summary>
        public static readonly TimeSpan Duration = TimeSpan.FromHours(2);

        /// <summary>The streak's multipliers, by the wins in a row before this one (the last for three or more).</summary>
        public static IReadOnlyList<int> Multipliers { get; } = new[] { 1, 2, 5, 10 };

        /// <summary>The racers: the player and his demo's four names.</summary>
        public static IReadOnlyList<GardenRacer> Racers { get; } = new[]
        {
            new GardenRacer(0, string.Empty),
            new GardenRacer(1, "Mia"),
            new GardenRacer(2, "Lily"),
            new GardenRacer(3, "Leo"),
            new GardenRacer(4, "Max"),
        };

        /// <summary>The game's four heroes, the only riders (the owner's word of 2026-12-20: "only the 4 heroes we have").</summary>
        public static IReadOnlyList<string> Heroes { get; } = new[] { "sprig", "bloom", "drop", "twig" };

        /// <summary>The middle lane, always the player's (the owner's word of 2026-12-20: "the player who sees the race always in the middle").</summary>
        public const int PlayerLane = 2;

        /// <summary>
        /// Each racer's hero by id: the player's <paramref name="playerHero"/> (the hero of their avatar, the owner's word of
        /// 2026-12-20), the others the other three heroes and one of them again, shuffled from the race's seed.
        /// </summary>
        public static string[] Riders(ulong seed, string playerHero)
        {
            string player = Index(Heroes, playerHero) >= 0 ? playerHero : Heroes[0];
            var others = new List<string>();
            foreach (string hero in Heroes)
            {
                if (hero != player)
                {
                    others.Add(hero);
                }
            }

            ulong state = seed ^ 0xA0761D6478BD642FUL;
            others.Add(others[(int)(Next(ref state) % (ulong)others.Count)]);
            Shuffle(others, ref state);
            var riders = new string[Racers.Count];
            riders[0] = player;
            for (int i = 1; i < riders.Length; i++)
            {
                riders[i] = others[i - 1];
            }

            return riders;
        }

        /// <summary>Each racer's lane by id (0 the top): the player's the middle one, the others the rest in an order shuffled from the race's seed.</summary>
        public static int[] Lanes(ulong seed)
        {
            var free = new List<int>();
            for (int lane = 0; lane < Racers.Count; lane++)
            {
                if (lane != PlayerLane)
                {
                    free.Add(lane);
                }
            }

            ulong state = seed ^ 0xE7037ED1A0B428DBUL;
            Shuffle(free, ref state);
            var lanes = new int[Racers.Count];
            lanes[0] = PlayerLane;
            for (int i = 1; i < lanes.Length; i++)
            {
                lanes[i] = free[i - 1];
            }

            return lanes;
        }

        private static void Shuffle<TItem>(List<TItem> list, ref ulong state)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = (int)(Next(ref state) % (ulong)(i + 1));
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        private static int Index(IReadOnlyList<string> list, string value)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == value)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>The prizes of places 1 to 3 (his demo's tooltip: 300 coins and Bloom Burst ×2, 150 and Shuffle ×1, 50 and Return ×1).</summary>
        public static IReadOnlyList<GardenRacePrize> Prizes { get; } = new[]
        {
            new GardenRacePrize(300, new BoosterGrant(0, 0, 0, 2)),
            new GardenRacePrize(150, new BoosterGrant(0, 1, 0, 0)),
            new GardenRacePrize(50, new BoosterGrant(0, 0, 1, 0)),
        };

        /// <summary>The multiplier after <paramref name="streak"/> wins in a row.</summary>
        public static int Multiplier(int streak) => Multipliers[Math.Max(0, Math.Min(Multipliers.Count - 1, streak))];

        /// <summary>The prize of <paramref name="place"/>, or null past the third.</summary>
        public static GardenRacePrize? Prize(int place) => place >= 1 && place <= Prizes.Count ? Prizes[place - 1] : null;

        /// <summary>
        /// The other racers' play (the prototype has no server, so they are simulated, the same on every device from the race's
        /// seed): each finishes a level every 1.5 to 5.5 minutes, winning it with its own chance (78, 70, 62, 54 %), its class
        /// Normal, Hard or Super Hard (60, 28, 12 %), with the same streak's multiplier as the player.
        /// </summary>
        public static (int Score, double Reached) Bot(ulong seed, int id, double seconds)
        {
            ulong state = seed ^ (0x9E3779B97F4A7C15UL * (ulong)(id + 1));
            int[] chance = { 0, 78, 70, 62, 54 };
            int score = 0, streak = 0;
            double t = 0, reached = 0, end = Math.Min(seconds, Duration.TotalSeconds);
            while (true)
            {
                t += 90 + (int)(Next(ref state) % 241UL);
                if (t > end)
                {
                    return (score, reached);
                }

                if ((int)(Next(ref state) % 100UL) < chance[Math.Max(0, Math.Min(4, id))])
                {
                    int roll = (int)(Next(ref state) % 100UL);
                    int snails = roll < 60 ? 1 : roll < 88 ? 2 : 3;
                    score += snails * Multiplier(streak);
                    streak++;
                    reached = t;
                }
                else
                {
                    streak = 0;
                }
            }
        }

        /// <summary>SplitMix64.</summary>
        private static ulong Next(ref ulong state)
        {
            ulong z = state += 0x9E3779B97F4A7C15UL;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }
    }

    /// <summary>
    /// Garden Race (the owner's GardenRace_Unity_Assets.zip of 2026-12-20): one race of five, its start, the player's snails, streak
    /// and when they reached their score, and whether its prize was claimed; the others' scores worked out from the seed
    /// (<see cref="GardenRacePlan.Bot"/>). The order: the most snails first, on a tie who reached it earlier, then the id. The
    /// state is a few lines of text (<see cref="Format"/>, <see cref="Parse"/>). Engine-free.
    /// </summary>
    public sealed class GardenRaceGame
    {
        public GardenRaceGame(string raceId, ulong seed, long startUtcTicks)
        {
            RaceId = raceId;
            Seed = seed;
            StartUtcTicks = startUtcTicks;
        }

        /// <summary>The race's id (<c>garden-race.1</c>, …).</summary>
        public string RaceId { get; }

        /// <summary>The seed the others' play comes from.</summary>
        public ulong Seed { get; }

        /// <summary>The group's start, in UTC ticks.</summary>
        public long StartUtcTicks { get; private set; }

        /// <summary>The race's end, in UTC ticks.</summary>
        public long EndUtcTicks => StartUtcTicks + GardenRacePlan.Duration.Ticks;

        /// <summary>The player's snails.</summary>
        public int Score { get; private set; }

        /// <summary>The player's wins in a row in this race.</summary>
        public int Streak { get; private set; }

        /// <summary>When the player reached their score, in seconds from the start.</summary>
        public double ReachedSeconds { get; private set; }

        /// <summary>Whether the prize (or, past the third place, the result) was taken and the race closed.</summary>
        public bool Claimed { get; private set; }

        /// <summary>The multiplier the next win takes.</summary>
        public int Multiplier => GardenRacePlan.Multiplier(Streak);

        /// <summary>The seconds since the start at <paramref name="utc"/>, within the race.</summary>
        public double Elapsed(DateTime utc) => Math.Max(0d, Math.Min(GardenRacePlan.Duration.TotalSeconds, (utc.Ticks - StartUtcTicks) / (double)TimeSpan.TicksPerSecond));

        /// <summary>Whether the race is over at <paramref name="utc"/> (its two hours run out).</summary>
        public bool Over(DateTime utc) => utc.Ticks >= EndUtcTicks;

        /// <summary>The time left at <paramref name="utc"/>.</summary>
        public TimeSpan Left(DateTime utc) => TimeSpan.FromTicks(Math.Max(0L, EndUtcTicks - utc.Ticks));

        /// <summary>The snails a won level of <paramref name="tokens"/> (1 Normal, 2 Hard, 3 Super Hard) would give now.</summary>
        public int WinAmount(int tokens) => Math.Max(0, tokens) * Multiplier;

        /// <summary>A won level's snails at <paramref name="utc"/> (the multiplier taken before the streak grows); none once the race is over. Returns them.</summary>
        public int Win(int tokens, DateTime utc)
        {
            if (Over(utc) || tokens <= 0)
            {
                return 0;
            }

            int snails = WinAmount(tokens);
            Score += snails;
            Streak++;
            ReachedSeconds = Elapsed(utc);
            return snails;
        }

        /// <summary>A won level of <paramref name="difficulty"/>.</summary>
        public int Win(DifficultyClass difficulty, DateTime utc) => Win(MiniGameTokens.ForWin(difficulty), utc);

        /// <summary>A lost level: the snails stay, the streak ends. False when there was no streak.</summary>
        public bool Lose()
        {
            if (Streak == 0)
            {
                return false;
            }

            Streak = 0;
            return true;
        }

        /// <summary>Closes the race (its prize taken, or its result seen past the third place).</summary>
        public void Claim() => Claimed = true;

        /// <summary>The five standings at <paramref name="utc"/>, first place first.</summary>
        public GardenStanding[] Standings(DateTime utc)
        {
            double seconds = Elapsed(utc);
            var rows = new (GardenRacer Racer, int Score, double Reached)[GardenRacePlan.Racers.Count];
            for (int i = 0; i < rows.Length; i++)
            {
                GardenRacer racer = GardenRacePlan.Racers[i];
                rows[i] = racer.Id == 0 ? (racer, Score, ReachedSeconds) : Bot(racer, seconds);
            }

            Array.Sort(rows, (a, b) =>
            {
                int c = b.Score.CompareTo(a.Score);
                if (c != 0)
                {
                    return c;
                }

                c = a.Reached.CompareTo(b.Reached);
                return c != 0 ? c : a.Racer.Id.CompareTo(b.Racer.Id);
            });
            var standings = new GardenStanding[rows.Length];
            for (int i = 0; i < rows.Length; i++)
            {
                standings[i] = new GardenStanding(rows[i].Racer, rows[i].Score, rows[i].Reached, i + 1);
            }

            return standings;
        }

        /// <summary>The player's place at <paramref name="utc"/>.</summary>
        public int Place(DateTime utc)
        {
            foreach (GardenStanding s in Standings(utc))
            {
                if (s.Racer.Id == 0)
                {
                    return s.Place;
                }
            }

            return GardenRacePlan.Racers.Count;
        }

        /// <summary>The key the prize is credited under once.</summary>
        public string PrizeKey(string playerId) => "gardenrace/" + playerId + "/" + RaceId + "/prize";

        /// <summary>The state as lines of text.</summary>
        public IReadOnlyList<string> Format() => new[]
        {
            "race=" + RaceId,
            "seed=" + Seed.ToString(CultureInfo.InvariantCulture),
            "start=" + StartUtcTicks.ToString(CultureInfo.InvariantCulture),
            "score=" + Score.ToString(CultureInfo.InvariantCulture),
            "streak=" + Streak.ToString(CultureInfo.InvariantCulture),
            "reached=" + ReachedSeconds.ToString("R", CultureInfo.InvariantCulture),
            "claimed=" + (Claimed ? "1" : "0"),
        };

        /// <summary>A state from its lines, or null when they do not hold one.</summary>
        public static GardenRaceGame? Parse(IEnumerable<string> lines)
        {
            var values = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (string line in lines)
            {
                int eq = line.IndexOf('=');
                if (eq > 0)
                {
                    values[line.Substring(0, eq).Trim()] = line.Substring(eq + 1).Trim();
                }
            }

            if (!values.TryGetValue("race", out string? race) || race.Length == 0
                || !values.TryGetValue("seed", out string? s) || !ulong.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out ulong seed)
                || !values.TryGetValue("start", out string? st) || !long.TryParse(st, NumberStyles.Integer, CultureInfo.InvariantCulture, out long start))
            {
                return null;
            }

            var game = new GardenRaceGame(race, seed, start);
            game.Score = Int(values, "score");
            game.Streak = Int(values, "streak");
            game.ReachedSeconds = values.TryGetValue("reached", out string? r) && double.TryParse(r, NumberStyles.Float, CultureInfo.InvariantCulture, out double reached) && reached >= 0 ? reached : 0d;
            game.Claimed = values.TryGetValue("claimed", out string? c) && c == "1";
            return game;
        }

        /// <summary>The prototype's test: the player's score and streak set (the preview starts mid-race, as his demo does).</summary>
        public void Set(int score, int streak, double reachedSeconds)
        {
            Score = Math.Max(0, score);
            Streak = Math.Max(0, streak);
            ReachedSeconds = Math.Max(0d, reachedSeconds);
        }

        private static int Int(Dictionary<string, string> values, string key) =>
            values.TryGetValue(key, out string? v) && int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) ? Math.Max(0, n) : 0;

        private (GardenRacer, int, double) Bot(GardenRacer racer, double seconds)
        {
            (int score, double reached) = GardenRacePlan.Bot(Seed, racer.Id, seconds);
            return (racer, score, reached);
        }
    }
}
