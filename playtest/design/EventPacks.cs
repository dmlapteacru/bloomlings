using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Bloomlings.Content.Rounds;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// One of Home's event bubbles (the owner, 2026-12-09 / 2026-12-10): the owner's event as a browse-only round set
    /// (<c>content/events/events.json</c> and its README): its levels, its title's string key and each picture's own
    /// colours (material code → hex), shown in its levels instead of the round palette (<see cref="Client.UI.Design.RoundLook.UsePalette"/>).
    /// </summary>
    public sealed class EventPack
    {
        private readonly IReadOnlyDictionary<string, IReadOnlyDictionary<char, string>> _palettes;

        public EventPack(string id, string titleKey, IRoundLevelSource rounds, IReadOnlyDictionary<string, IReadOnlyDictionary<char, string>> palettes)
        {
            Id = id;
            TitleKey = titleKey;
            Rounds = rounds;
            _palettes = palettes;
        }

        public string Id { get; }

        /// <summary>The bubble's and the level sign's title, a Strings_en.csv key.</summary>
        public string TitleKey { get; }

        public IRoundLevelSource Rounds { get; }

        /// <summary>The picture's own colours, or null when it shows in the round palette.</summary>
        public IReadOnlyDictionary<char, string>? PaletteOf(string pictureId) =>
            _palettes.TryGetValue(pictureId, out IReadOnlyDictionary<char, string>? colors) ? colors : null;

        /// <summary>
        /// The packs of <c>events.json</c> in its order, each from <c>&lt;id&gt;/published/</c> (the round set) and
        /// <c>&lt;id&gt;/palette.json</c> or <c>&lt;id&gt;/game/palette.json</c>, all read through <paramref name="read"/> (a path under the events folder → its bytes,
        /// null when missing); a pack without its published set is left out. Empty without <c>events.json</c>.
        /// </summary>
        public static IReadOnlyList<EventPack> Read(Func<string, byte[]?> read)
        {
            var packs = new List<EventPack>();
            byte[]? index = read("events.json");
            if (index == null)
            {
                return packs;
            }

            using JsonDocument doc = JsonDocument.Parse(index);
            foreach (JsonElement e in doc.RootElement.GetProperty("events").EnumerateArray())
            {
                string id = e.GetProperty("id").GetString()!;
                string title = e.GetProperty("title").GetString()!;
                string prefix = id + "/published/";
                if (read(prefix + RoundContentManifest.FileName) == null)
                {
                    continue;
                }

                RoundContentSet rounds = RoundContentSet.Read(path => read(prefix + path));
                if (rounds.LevelCount > 0)
                {
                    packs.Add(new EventPack(id, title, rounds, Palettes(read(id + "/palette.json") ?? read(id + "/game/palette.json"))));
                }
            }

            return packs;
        }

        /// <summary>
        /// One season's set (Heart Week's, the owner's word of 2026-12-15: the Valentine series of <c>content/events/valentine</c>,
        /// playtest/Catalog.props): its published round set under <c>published/</c> and its pictures' own colours in
        /// <c>palette.json</c>, read through <paramref name="read"/>; null when the build carries none.
        /// </summary>
        public static EventPack? ReadSet(string id, string titleKey, Func<string, byte[]?> read)
        {
            if (read("published/" + RoundContentManifest.FileName) == null)
            {
                return null;
            }

            RoundContentSet rounds = RoundContentSet.Read(path => read("published/" + path));
            return rounds.LevelCount > 0 ? new EventPack(id, titleKey, rounds, Palettes(read("palette.json"))) : null;
        }

        private static IReadOnlyDictionary<string, IReadOnlyDictionary<char, string>> Palettes(byte[]? json)
        {
            var palettes = new Dictionary<string, IReadOnlyDictionary<char, string>>();
            if (json == null)
            {
                return palettes;
            }

            using JsonDocument doc = JsonDocument.Parse(Encoding.UTF8.GetString(json));
            foreach (JsonProperty picture in doc.RootElement.EnumerateObject())
            {
                var colors = new Dictionary<char, string>();
                foreach (JsonProperty color in picture.Value.EnumerateObject())
                {
                    if (color.Name.Length == 1)
                    {
                        colors[color.Name[0]] = color.Value.GetString()!;
                    }
                }

                palettes[picture.Name] = colors;
            }

            return palettes;
        }
    }
}
