using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Content.Json;
using Newtonsoft.Json.Linq;

namespace Bloomlings.Client.App.Progression
{
    /// <summary>
    /// One milestone cadence: every <see cref="Every"/> levels, <see cref="Petals"/>, <see cref="BoosterCharges"/> of
    /// the unlocked booster with the fewest charges, and <see cref="EachBooster"/> charges of every booster.
    /// </summary>
    public sealed record MilestoneCadence(int Every, int Petals, int BoosterCharges, int EachBooster);

    /// <summary>
    /// The milestone cadences (FR-061, T142). <see cref="Default"/> mirrors <c>content/roadmap/milestones.json</c>
    /// (a client test keeps them equal). A level that matches several cadences gets only the largest cadence's reward.
    /// No frames, badges or leaderboard markers since the owner's word of 2026-12-27.
    /// </summary>
    public sealed class MilestoneTable
    {
        public MilestoneTable(IEnumerable<MilestoneCadence> cadences)
        {
            var list = new List<MilestoneCadence>(cadences);
            list.Sort((a, b) => a.Every.CompareTo(b.Every));
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Every < 1 || (i > 0 && list[i].Every == list[i - 1].Every))
                {
                    throw new ArgumentException($"Milestone cadences must be positive and distinct; found {list[i].Every}.", nameof(cadences));
                }
            }

            Cadences = list;
        }

        /// <summary>Ascending by <see cref="MilestoneCadence.Every"/>.</summary>
        public IReadOnlyList<MilestoneCadence> Cadences { get; }

        /// <summary>
        /// The milestone rewards. REMOTE-CONFIG-DEFERRED: local on purpose; whether they become Remote Config (FR-085) is
        /// decided at the end (tasks.md, "Local values, Remote Config decided at the end").
        /// </summary>
        public static MilestoneTable Default { get; } = new MilestoneTable(new[]
        {
            new MilestoneCadence(25, 50, 1, 0),
            new MilestoneCadence(50, 100, 0, 0),
            new MilestoneCadence(100, 300, 0, 1),
            new MilestoneCadence(250, 500, 0, 0),
            new MilestoneCadence(500, 500, 0, 0),
            new MilestoneCadence(1000, 500, 0, 0),
        });

        /// <summary>The cadence whose reward <paramref name="level"/> grants: the largest one it is a multiple of, or null.</summary>
        public MilestoneCadence? CadenceFor(int level)
        {
            if (level < 1)
            {
                return null;
            }

            for (int i = Cadences.Count - 1; i >= 0; i--)
            {
                if (level % Cadences[i].Every == 0)
                {
                    return Cadences[i];
                }
            }

            return null;
        }

        /// <summary>The first milestone level after <paramref name="highestCompleted"/>, or null without cadences.</summary>
        public int? NextMilestoneLevel(int highestCompleted)
        {
            int? next = null;
            foreach (MilestoneCadence cadence in Cadences)
            {
                int candidate = ((Math.Max(0, highestCompleted) / cadence.Every) + 1) * cadence.Every;
                if (!next.HasValue || candidate < next.Value)
                {
                    next = candidate;
                }
            }

            return next;
        }

        /// <summary>Reads <c>content/roadmap/milestones.json</c>: <c>{"cadences": [{every, tier, petals, boosterCharges, eachBooster, items}]}</c>.</summary>
        public static MilestoneTable Parse(string json)
        {
            JObject root = JsonDoc.ParseObject(json, "milestones");
            JsonDoc.AllowOnly(root, string.Empty, "note", "cadences");
            JArray array = JsonDoc.Array(JsonDoc.Required(root, string.Empty, "cadences"), "cadences");
            var cadences = new List<MilestoneCadence>();
            for (int i = 0; i < array.Count; i++)
            {
                string path = JsonDoc.Index("cadences", i);
                JObject item = JsonDoc.Object(array[i], path);
                JsonDoc.AllowOnly(item, path, "every", "petals", "boosterCharges", "eachBooster");
                cadences.Add(new MilestoneCadence(
                    JsonDoc.Int(JsonDoc.Required(item, path, "every"), JsonDoc.Join(path, "every"), min: 1),
                    OptionalInt(item, path, "petals"),
                    OptionalInt(item, path, "boosterCharges"),
                    OptionalInt(item, path, "eachBooster")));
            }

            return new MilestoneTable(cadences);
        }

        private static int OptionalInt(JObject item, string path, string name)
        {
            JToken? token = JsonDoc.Optional(item, name);
            return token == null ? 0 : JsonDoc.Int(token, JsonDoc.Join(path, name), min: 0);
        }
    }
}
