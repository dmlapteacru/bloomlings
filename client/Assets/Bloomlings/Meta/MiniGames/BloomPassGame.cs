using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Services.Save;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>What a pass reward is.</summary>
    public enum BloomPassRewardKind
    {
        /// <summary>Coins (<see cref="BloomPassReward.Amount"/> of them).</summary>
        Coins,

        /// <summary>Charges of one booster.</summary>
        Booster,

        /// <summary>A booster without limit for <see cref="BloomPassReward.Amount"/> minutes (shown; the save has no timed boosters yet, so it credits nothing).</summary>
        Unlimited,

        /// <summary>A gift box: coins and booster charges.</summary>
        Gift,

        /// <summary>A profile avatar, owned and shown once claimed.</summary>
        Avatar,
    }

    /// <summary>One of the pass's rewards (the prototype's test data, <see cref="BloomPassPlan"/>).</summary>
    public sealed record BloomPassReward(BloomPassRewardKind Kind, int Amount, string? Booster = null, BoosterGrant? Gift = null, string? Avatar = null)
    {
        /// <summary>The coins it credits.</summary>
        public int Coins => Kind == BloomPassRewardKind.Coins || Kind == BloomPassRewardKind.Gift ? Amount : 0;

        /// <summary>The booster charges it credits, or null.</summary>
        public BoosterGrant? Boosters => Kind switch
        {
            BloomPassRewardKind.Booster => BloomPassPlan.Grant(Booster ?? string.Empty, Amount),
            BloomPassRewardKind.Gift => Gift,
            _ => null,
        };
    }

    /// <summary>One tier of the pass: its number (1 first) and its free and premium rewards.</summary>
    public sealed record BloomPassTier(int Number, BloomPassReward Free, BloomPassReward Premium);

    /// <summary>The pass's two reward rows.</summary>
    public enum BloomPassTrack
    {
        Free,
        Premium,
    }

    /// <summary>What a tap on a reward did.</summary>
    public enum BloomPassClaim
    {
        /// <summary>Claimed now (the page credits it under its key).</summary>
        Claimed,

        /// <summary>Its tier is not reached yet: nothing changed.</summary>
        NotReached,

        /// <summary>A premium reward while the premium pass is locked: nothing changed.</summary>
        Locked,

        /// <summary>Claimed before: nothing changed.</summary>
        Already,
    }

    /// <summary>
    /// The pass's season as the prototype runs it (the owner's mockup "Bloom Pass · Sweet Hearts" of 2026-12-20; its numbers are
    /// test data, as the mini-games' are): twenty tiers of ten hearts each, a free and a premium reward each, the season fourteen
    /// days from the first open, the premium pass at the mockup's $9.99. A won level gives the pass three hearts a token
    /// (<see cref="HeartsPerToken"/>: Normal 3, Hard 6, Super Hard 9), so a tier takes about three wins.
    /// </summary>
    public static class BloomPassPlan
    {
        /// <summary>The season's id, in its rewards' keys.</summary>
        public const string Season = "sweet-hearts";

        /// <summary>The hearts a tier takes.</summary>
        public const int PointsPerTier = 10;

        /// <summary>The season's length from the first open.</summary>
        public const int DurationDays = 14;

        /// <summary>The premium pass's price as the mockup shows it (the playtest has no store: its purchase is the local one).</summary>
        public const string PriceText = "$9.99";

        /// <summary>The hearts a won level's token gives the pass.</summary>
        public const int HeartsPerToken = 3;

        /// <summary>The booster ids, as <see cref="BoosterGrant"/> holds them.</summary>
        public const string ExtraSlot = "extra_slot", Shuffle = "shuffle", Return = "return", BloomBurst = "bloom_burst";

        /// <summary>The tiers, first to last.</summary>
        public static IReadOnlyList<BloomPassTier> Tiers { get; } = Build();

        /// <summary>The hearts the whole pass takes.</summary>
        public static int TotalPoints => Tiers.Count * PointsPerTier;

        /// <summary>A grant of <paramref name="count"/> charges of the booster <paramref name="id"/>.</summary>
        public static BoosterGrant Grant(string id, int count) => new BoosterGrant(
            id == ExtraSlot ? count : 0, id == Shuffle ? count : 0, id == Return ? count : 0, id == BloomBurst ? count : 0);

        private static BloomPassTier[] Build()
        {
            // Two rounds of ten; the mockup's tiers 7 to 10 as it shows them, the second round larger, each round ending on a gift
            // and an avatar (the profile's Heart Princess, then Heart King).
            static BloomPassReward Coins(int n) => new BloomPassReward(BloomPassRewardKind.Coins, n);
            static BloomPassReward Charges(string id, int n) => new BloomPassReward(BloomPassRewardKind.Booster, n, id);
            static BloomPassReward Unlimited(string id, int minutes) => new BloomPassReward(BloomPassRewardKind.Unlimited, minutes, id);
            static BloomPassReward Gift(int coins, int each) => new BloomPassReward(BloomPassRewardKind.Gift, coins, Gift: new BoosterGrant(each, each, each, each));
            static BloomPassReward Avatar(string id) => new BloomPassReward(BloomPassRewardKind.Avatar, 1, Avatar: AvatarCatalog.Prefix + id);

            var tiers = new List<BloomPassTier>();
            for (int round = 0; round < 2; round++)
            {
                int k = round + 1;
                tiers.Add(new BloomPassTier(tiers.Count + 1, Coins(25 * k), Coins(100 * k)));
                tiers.Add(new BloomPassTier(tiers.Count + 1, Charges(Shuffle, 1), Charges(Return, 2 * k)));
                tiers.Add(new BloomPassTier(tiers.Count + 1, Coins(40 * k), Charges(ExtraSlot, 2 * k)));
                tiers.Add(new BloomPassTier(tiers.Count + 1, Charges(Return, 1), Charges(BloomBurst, 2 * k)));
                tiers.Add(new BloomPassTier(tiers.Count + 1, Gift(60 * k, 1), Coins(200 * k)));
                tiers.Add(new BloomPassTier(tiers.Count + 1, Charges(ExtraSlot, 1), Charges(Shuffle, 3 * k)));
                tiers.Add(new BloomPassTier(tiers.Count + 1, Coins(50 * k), Coins(150 * k)));
                tiers.Add(new BloomPassTier(tiers.Count + 1, Charges(Return, k), Charges(ExtraSlot, 3 * k)));
                tiers.Add(new BloomPassTier(tiers.Count + 1, Charges(BloomBurst, k), Unlimited(Return, 15 * k)));
                tiers.Add(new BloomPassTier(tiers.Count + 1, Gift(100 * k, k), Avatar(round == 0 ? "bloom_heart_princess_motion" : "sprig_heart_king_motion")));
            }

            return tiers.ToArray();
        }
    }

    /// <summary>
    /// The Bloom Pass (the owner's mockup "Bloom Pass · Sweet Hearts" of 2026-12-20, "we need a golden pass; through a bubble, the
    /// bubble opens the pass's full page"): hearts from won levels fill the tiers one after another (<see cref="BloomPassPlan"/>);
    /// a reached tier's free reward can be claimed, and its premium one once the premium pass is unlocked; each reward once. The
    /// state is a few lines of text (<see cref="Format"/>, <see cref="Parse"/>) the page keeps in the data folder. Engine-free.
    /// </summary>
    public sealed class BloomPassGame
    {
        private ulong _free, _premium;

        public BloomPassGame(string season, long endsUtcTicks)
        {
            Season = season;
            EndsUtcTicks = endsUtcTicks;
        }

        /// <summary>The season's id (a launch: <c>sweet-hearts.1</c>, …).</summary>
        public string Season { get; }

        /// <summary>The season's end, in UTC ticks (0 until the first open sets it).</summary>
        public long EndsUtcTicks { get; private set; }

        /// <summary>The hearts earned this season (never more than the whole pass takes).</summary>
        public int Points { get; private set; }

        /// <summary>Whether the premium pass is unlocked.</summary>
        public bool Premium { get; private set; }

        /// <summary>
        /// The hearts the player last saw on the page (the owner's word of 2026-12-21, after the reference game's pass: the page
        /// opens on them and the bar fills from them to <see cref="Points"/>, tier by tier); never more than <see cref="Points"/>.
        /// </summary>
        public int Seen { get; private set; }

        /// <summary>Whether hearts came in since the page last showed them (its opening plays them).</summary>
        public bool Unseen => Seen < Points;

        /// <summary>The tiers reached as the player last saw them.</summary>
        public int SeenReached => Math.Min(BloomPassPlan.Tiers.Count, Seen / BloomPassPlan.PointsPerTier);

        /// <summary>The page has shown every heart (its opening played, or the page closed).</summary>
        public void MarkSeen() => Seen = Points;

        /// <summary>The tiers reached.</summary>
        public int Reached => Math.Min(BloomPassPlan.Tiers.Count, Points / BloomPassPlan.PointsPerTier);

        /// <summary>Whether every tier is reached.</summary>
        public bool Complete => Reached >= BloomPassPlan.Tiers.Count;

        /// <summary>The tier being earned (its number, 1 first), the last one once all are reached.</summary>
        public int Current => Math.Min(BloomPassPlan.Tiers.Count, Reached + 1);

        /// <summary>The hearts toward the tier being earned (all of the last one's once complete).</summary>
        public int InTier => Complete ? BloomPassPlan.PointsPerTier : Points - (Reached * BloomPassPlan.PointsPerTier);

        /// <summary>Whether the season is over at <paramref name="utc"/>.</summary>
        public bool Expired(DateTime utc) => EndsUtcTicks > 0 && utc.Ticks >= EndsUtcTicks;

        /// <summary>Sets the season's end (the first open).</summary>
        public void StartAt(DateTime utc) => EndsUtcTicks = utc.AddDays(BloomPassPlan.DurationDays).Ticks;

        /// <summary>Adds hearts (a win's, the prototype's test); none past the last tier.</summary>
        public void AddPoints(int count)
        {
            if (count > 0)
            {
                Points = Math.Min(BloomPassPlan.TotalPoints, Points + count);
            }
        }

        /// <summary>Unlocks the premium pass (after its purchase); false when it was unlocked before.</summary>
        public bool Unlock()
        {
            if (Premium)
            {
                return false;
            }

            Premium = true;
            return true;
        }

        /// <summary>Whether tier <paramref name="tier"/>'s reward on <paramref name="track"/> was claimed.</summary>
        public bool IsClaimed(int tier, BloomPassTrack track) => Valid(tier) && ((track == BloomPassTrack.Free ? _free : _premium) & Bit(tier)) != 0;

        /// <summary>What a tap on tier <paramref name="tier"/>'s reward on <paramref name="track"/> would do.</summary>
        public BloomPassClaim CanClaim(int tier, BloomPassTrack track)
        {
            if (!Valid(tier) || tier > Reached)
            {
                return BloomPassClaim.NotReached;
            }

            if (track == BloomPassTrack.Premium && !Premium)
            {
                return BloomPassClaim.Locked;
            }

            return IsClaimed(tier, track) ? BloomPassClaim.Already : BloomPassClaim.Claimed;
        }

        /// <summary>Claims tier <paramref name="tier"/>'s reward on <paramref name="track"/> if it can be claimed now.</summary>
        public BloomPassClaim Claim(int tier, BloomPassTrack track)
        {
            BloomPassClaim can = CanClaim(tier, track);
            if (can == BloomPassClaim.Claimed)
            {
                if (track == BloomPassTrack.Free)
                {
                    _free |= Bit(tier);
                }
                else
                {
                    _premium |= Bit(tier);
                }
            }

            return can;
        }

        /// <summary>The rewards waiting to be claimed now (the Home bubble's "!").</summary>
        public int Claimable
        {
            get
            {
                int n = 0;
                for (int tier = 1; tier <= Reached; tier++)
                {
                    n += IsClaimed(tier, BloomPassTrack.Free) ? 0 : 1;
                    n += Premium && !IsClaimed(tier, BloomPassTrack.Premium) ? 1 : 0;
                }

                return n;
            }
        }

        /// <summary>The key a reward is credited under once (the player, the season's launch, the tier and the row).</summary>
        public string RewardKey(string playerId, int tier, BloomPassTrack track) =>
            "bloompass/" + playerId + "/" + Season + "/" + tier.ToString(CultureInfo.InvariantCulture) + "/" + (track == BloomPassTrack.Free ? "free" : "premium");

        /// <summary>
        /// The state as lines of text; <c>seen=</c> only while some hearts are unseen, so a file without it (an older one, or
        /// everything seen) reads as everything seen.
        /// </summary>
        public IReadOnlyList<string> Format()
        {
            var lines = new List<string>(7)
            {
                "season=" + Season,
                "ends=" + EndsUtcTicks.ToString(CultureInfo.InvariantCulture),
                "points=" + Points.ToString(CultureInfo.InvariantCulture),
                "premium=" + (Premium ? "1" : "0"),
                "free=" + _free.ToString(CultureInfo.InvariantCulture),
                "paid=" + _premium.ToString(CultureInfo.InvariantCulture),
            };
            if (Unseen)
            {
                lines.Add("seen=" + Seen.ToString(CultureInfo.InvariantCulture));
            }

            return lines;
        }

        /// <summary>A state from its lines, or null when they do not hold one (no season).</summary>
        public static BloomPassGame? Parse(IEnumerable<string> lines)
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

            if (!values.TryGetValue("season", out string? season) || season.Length == 0)
            {
                return null;
            }

            long ends = values.TryGetValue("ends", out string? e) && long.TryParse(e, NumberStyles.Integer, CultureInfo.InvariantCulture, out long t) ? Math.Max(0L, t) : 0L;
            var game = new BloomPassGame(season, ends);
            if (values.TryGetValue("points", out string? p) && int.TryParse(p, NumberStyles.Integer, CultureInfo.InvariantCulture, out int points))
            {
                game.AddPoints(points);
            }

            game.Seen = values.TryGetValue("seen", out string? sn) && int.TryParse(sn, NumberStyles.Integer, CultureInfo.InvariantCulture, out int seen)
                ? Math.Max(0, Math.Min(game.Points, seen))
                : game.Points;
            game.Premium = values.TryGetValue("premium", out string? pr) && pr == "1";
            ulong mask = BloomPassPlan.Tiers.Count >= 64 ? ulong.MaxValue : (1UL << BloomPassPlan.Tiers.Count) - 1UL;
            game._free = values.TryGetValue("free", out string? f) && ulong.TryParse(f, NumberStyles.None, CultureInfo.InvariantCulture, out ulong fm) ? fm & mask : 0UL;
            game._premium = values.TryGetValue("paid", out string? pp) && ulong.TryParse(pp, NumberStyles.None, CultureInfo.InvariantCulture, out ulong pm) ? pm & mask : 0UL;
            return game;
        }

        private static bool Valid(int tier) => tier >= 1 && tier <= BloomPassPlan.Tiers.Count;

        private static ulong Bit(int tier) => 1UL << (tier - 1);
    }
}
