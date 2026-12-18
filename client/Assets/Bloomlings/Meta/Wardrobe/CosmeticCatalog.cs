using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Content.Json;
using Bloomlings.Client.Meta.Profile;
using Newtonsoft.Json.Linq;

namespace Bloomlings.Client.Meta.Wardrobe
{
    /// <summary>
    /// What a profile cosmetic is: frames, badges and markers decorate the profile (one of each is shown). The hero outfit
    /// kinds (skins, hats, trails, expressions, glasses, backpacks, scarves, clothes) left the game with the 3D-hero
    /// Wardrobe on 2026-12-09 (the owner; archived in <c>archive/wardrobe-3d/</c>).
    /// </summary>
    public enum CosmeticKind
    {
        Frame,
        Badge,
        Marker,
    }

    /// <summary>
    /// One profile cosmetic (FR-063). <see cref="Shape"/> names the placeholder art; <see cref="Tint"/> is
    /// <c>#RRGGBB</c>. An item with a <see cref="Price"/> can be bought for Petals; the others come from milestones only.
    /// <see cref="MilestoneLevel"/> is set on the generated level badges and markers. <see cref="Free"/> items (the five
    /// drawn profile frames, spec 005 FR-037 as amended 2026-10-06) are every player's from Level 1 without being stored
    /// in the save, and the profile's edit card lists them first.
    /// </summary>
    public sealed record CosmeticItem(string Id, CosmeticKind Kind, string Name, string Shape, string Tint, int Price = 0, int? MilestoneLevel = null, bool Free = false)
    {
        public bool ForSale => Price > 0;
    }

    /// <summary>
    /// The profile cosmetic catalog (T143), read from <c>Meta/Wardrobe/Resources/CosmeticCatalog.json</c>: the frames,
    /// badges and markers of the profile and the leaderboard row. Cosmetics have no gameplay effect.
    /// <para>
    /// Milestone rewards never run out (FR-061): once a cadence's listed items are all owned, it grants a generated
    /// level badge (<c>badge.level_N</c>) or, for prestige cadences, a level marker (<c>marker.level_N</c>).
    /// <see cref="TryGet"/> resolves those ids without listing them. Ids of the removed hero outfits (<c>hat.*</c>,
    /// <c>clothes.*</c> and the others, 2026-12-09) are unknown: a save that still names one simply skips it.
    /// </para>
    /// </summary>
    public sealed class CosmeticCatalog
    {
        private const string LevelBadgePrefix = "badge.level_";
        private const string LevelMarkerPrefix = "marker.level_";
        public const string AchievementBadgePrefix = "badge.achievement.";

        /// <summary>The shapes the placeholder art can draw, by kind.</summary>
        public static readonly IReadOnlyDictionary<CosmeticKind, string[]> Shapes = new Dictionary<CosmeticKind, string[]>
        {
            // The plain ring its tint colors, the five drawn frames (UiRaster.ProfileFrame, ProfileFrames.StyleOf), then the
            // owner's two animated pictures (ProfileFrameMotion, 2026-12-18).
            [CosmeticKind.Frame] = new[] { "frame", "wood_ring", "leaf_ring", "flower_wreath", "stone_ring", "golden_ribbon", "royal_hearts", "egg_trail", "earth_day", "march_8" },
            [CosmeticKind.Badge] = new[] { "badge" },
            [CosmeticKind.Marker] = new[] { "marker" },
        };

        private readonly Dictionary<string, CosmeticItem> _byId = new Dictionary<string, CosmeticItem>(StringComparer.Ordinal);

        public CosmeticCatalog(IEnumerable<CosmeticItem> items)
        {
            var list = new List<CosmeticItem>();
            foreach (CosmeticItem item in items)
            {
                if (_byId.ContainsKey(item.Id))
                {
                    throw new ArgumentException($"Duplicate cosmetic '{item.Id}'.", nameof(items));
                }

                _byId.Add(item.Id, item);
                list.Add(item);
            }

            Items = list;
        }

        /// <summary>The profile kinds, in the profile's order.</summary>
        public static IReadOnlyList<CosmeticKind> ProfileKinds { get; } = new[] { CosmeticKind.Frame, CosmeticKind.Badge, CosmeticKind.Marker };

        /// <summary>The listed items (generated level badges and markers are not listed).</summary>
        public IReadOnlyList<CosmeticItem> Items { get; }

        /// <summary>The free items of one kind in catalog order, everyone's from Level 1 (<see cref="CosmeticItem.Free"/>).</summary>
        public IReadOnlyList<CosmeticItem> FreeOf(CosmeticKind kind)
        {
            var items = new List<CosmeticItem>();
            foreach (CosmeticItem item in Items)
            {
                if (item.Free && item.Kind == kind)
                {
                    items.Add(item);
                }
            }

            return items;
        }

        /// <summary>A listed item, or a generated level or achievement badge or level marker.</summary>
        public bool TryGet(string id, out CosmeticItem? item)
        {
            if (_byId.TryGetValue(id, out item))
            {
                return true;
            }

            item = Generated(id);
            return item != null;
        }

        /// <summary>The generated badge of a milestone level (a profile reward that never runs out).</summary>
        public static string LevelBadgeId(int level) => LevelBadgePrefix + level.ToString(CultureInfo.InvariantCulture);

        /// <summary>The generated leaderboard marker of a prestige milestone level.</summary>
        public static string LevelMarkerId(int level) => LevelMarkerPrefix + level.ToString(CultureInfo.InvariantCulture);

        /// <summary>
        /// The generated item behind <c>badge.level_N</c>, <c>marker.level_N</c> or <c>badge.achievement.*</c>, or null.
        /// A level item's tint grows with the level: neutral, silver from every 250th level, gold from every 1000th.
        /// </summary>
        public static CosmeticItem? Generated(string id)
        {
            if (id.StartsWith(AchievementBadgePrefix, StringComparison.Ordinal))
            {
                AchievementDef? achievement = Achievements.ById(id.Substring(AchievementBadgePrefix.Length));
                return achievement == null ? null : new CosmeticItem(id, CosmeticKind.Badge, achievement.NameKey, "badge", "#FFFFFF");
            }
            bool badge = id.StartsWith(LevelBadgePrefix, StringComparison.Ordinal);
            if (!badge && !id.StartsWith(LevelMarkerPrefix, StringComparison.Ordinal))
            {
                return null;
            }

            string number = id.Substring(badge ? LevelBadgePrefix.Length : LevelMarkerPrefix.Length);
            if (number.Length == 0 || number[0] == '0'
                || !int.TryParse(number, NumberStyles.None, CultureInfo.InvariantCulture, out int level) || level < 1)
            {
                return null;
            }

            string tint = level % 1000 == 0 ? "#D9C27A" : level % 250 == 0 ? "#C0C4C8" : "#B8C4A8";
            // The display name comes from the localization table (cosmetic.level_badge, cosmetic.level_marker).
            return new CosmeticItem(id, badge ? CosmeticKind.Badge : CosmeticKind.Marker, id, badge ? "badge" : "marker", tint, 0, level);
        }

        /// <summary>Reads <c>{"items": [{id, kind, name, shape, tint, price?, free?}]}</c>.</summary>
        public static CosmeticCatalog Parse(string json)
        {
            JObject root = JsonDoc.ParseObject(json, "cosmetics");
            JsonDoc.AllowOnly(root, string.Empty, "note", "items");
            JArray array = JsonDoc.Array(JsonDoc.Required(root, string.Empty, "items"), "items");
            var items = new List<CosmeticItem>();
            for (int i = 0; i < array.Count; i++)
            {
                string path = JsonDoc.Index("items", i);
                JObject item = JsonDoc.Object(array[i], path);
                JsonDoc.AllowOnly(item, path, "id", "kind", "name", "shape", "tint", "price", "free");
                JToken? price = JsonDoc.Optional(item, "price");
                JToken? free = JsonDoc.Optional(item, "free");
                items.Add(new CosmeticItem(
                    JsonDoc.String(JsonDoc.Required(item, path, "id"), JsonDoc.Join(path, "id")),
                    ParseKind(JsonDoc.String(JsonDoc.Required(item, path, "kind"), JsonDoc.Join(path, "kind")), JsonDoc.Join(path, "kind")),
                    JsonDoc.String(JsonDoc.Required(item, path, "name"), JsonDoc.Join(path, "name")),
                    JsonDoc.String(JsonDoc.Required(item, path, "shape"), JsonDoc.Join(path, "shape")),
                    JsonDoc.String(JsonDoc.Required(item, path, "tint"), JsonDoc.Join(path, "tint")),
                    price == null ? 0 : JsonDoc.Int(price, JsonDoc.Join(path, "price"), min: 1),
                    Free: free != null && JsonDoc.Bool(free, JsonDoc.Join(path, "free"))));
            }

            return new CosmeticCatalog(items);
        }

        /// <summary>The catalog rules (FR-063); empty when every item passes.</summary>
        public IReadOnlyList<string> ReadabilityProblems()
        {
            var problems = new List<string>();
            foreach (CosmeticItem item in Items)
            {
                string prefix = KindName(item.Kind) + ".";
                if (!item.Id.StartsWith(prefix, StringComparison.Ordinal))
                {
                    problems.Add($"{item.Id}: the id must start with '{prefix}'");
                }

                if (Generated(item.Id) != null)
                {
                    problems.Add($"{item.Id}: level badge and marker ids are generated, not listed");
                }

                if (item.Free && item.ForSale)
                {
                    problems.Add($"{item.Id}: a free item is everyone's from Level 1, not sold");
                }

                if (Array.IndexOf(Shapes[item.Kind], item.Shape) < 0)
                {
                    problems.Add($"{item.Id}: shape '{item.Shape}' is not a {KindName(item.Kind)} shape");
                }

                if (!TryParseHex(item.Tint, out _, out _, out _))
                {
                    problems.Add($"{item.Id}: tint '{item.Tint}' is not #RRGGBB");
                }
            }

            return problems;
        }

        public static string KindName(CosmeticKind kind) => kind switch
        {
            CosmeticKind.Frame => "frame",
            CosmeticKind.Badge => "badge",
            _ => "marker",
        };

        public static bool TryParseHex(string hex, out double r, out double g, out double b)
        {
            r = g = b = 0;
            if (hex.Length != 7 || hex[0] != '#'
                || !int.TryParse(hex.Substring(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int rgb))
            {
                return false;
            }

            r = ((rgb >> 16) & 0xFF) / 255.0;
            g = ((rgb >> 8) & 0xFF) / 255.0;
            b = (rgb & 0xFF) / 255.0;
            return true;
        }

        /// <summary>The kind named by an id's prefix (<c>frame.ivy</c> → Frame), or null (also for a removed outfit kind).</summary>
        public static CosmeticKind? KindOfId(string id)
        {
            int dot = id.IndexOf('.');
            return dot <= 0 ? null : KindOfName(id.Substring(0, dot));
        }

        public static CosmeticKind? KindOfName(string name) => name switch
        {
            "frame" => CosmeticKind.Frame,
            "badge" => CosmeticKind.Badge,
            "marker" => CosmeticKind.Marker,
            _ => null,
        };

        private static CosmeticKind ParseKind(string text, string path) => KindOfName(text)
            ?? throw new ContentFormatException(path, $"'{text}' is not a cosmetic kind");
    }
}
