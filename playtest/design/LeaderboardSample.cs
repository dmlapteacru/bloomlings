using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Services.Backend;
using Bloomlings.Client.UI.Design;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The playtest's stand-in board while the Bloom League is not live (the playtest has no backend): the top
    /// <see cref="LeaderboardLeagueLook.Top"/> places with made-up gardeners, their season's Golden Sprouts falling from
    /// about 3600 at the first place, their levels and the game's avatars and frames, the same on every launch. The
    /// player stands past the top with no points (the playtest earns none yet). Presentation only: it never ranks anyone.
    /// </summary>
    internal static class LeaderboardSample
    {
        private static readonly string[] First =
        {
            "Rosie", "Fern", "Pip", "Juniper", "Hazel", "Clover", "Willow", "Bramble", "Poppy", "Sage",
            "Basil", "Ivy", "Maple", "Olive", "Thistle", "Birch", "Daisy", "Reed", "Wren", "Moss",
        };

        private static readonly string[] Second =
        {
            "", "Bloom", "Leaf", "Sprout", "Petal", "Root", "Seed", "Dew", "Gardener", "Acorn",
        };

        private static readonly string[] Frames =
        {
            "frame.orange", "frame.pink", "frame.blue", "frame.green", "frame.royal_hearts", "frame.egg_trail", "frame.earth_day", "frame.march_8",
        };

        private static IReadOnlyList<LeaderboardEntry>? entries;

        /// <summary>The sample board with the player's own row (<paramref name="you"/>, at <paramref name="level"/>) past the top.</summary>
        public static LeaderboardPage For(string you, int level)
        {
            entries ??= Build();
            return new LeaderboardPage(entries, new LeaderboardEntry(0, you, level, true));
        }

        private static IReadOnlyList<LeaderboardEntry> Build()
        {
            var list = new List<LeaderboardEntry>(LeaderboardLeagueLook.Top);
            uint seed = 0x9E3779B9u;
            uint Next()
            {
                seed ^= seed << 13;
                seed ^= seed >> 17;
                seed ^= seed << 5;
                return seed;
            }

            double last = double.MaxValue;
            for (int rank = 1; rank <= LeaderboardLeagueLook.Top; rank++)
            {
                double points = Math.Floor(40d + (3560d * Math.Exp(-(rank - 1) / 230d)) - (Next() % 6));
                points = Math.Min(points, last);
                last = points;
                string name = First[Next() % (uint)First.Length];
                string second = Second[Next() % (uint)Second.Length];
                name = second.Length == 0 ? name + (10 + (Next() % 90)) : name + " " + second;
                int level = 30 + (int)(points / 5d) + (int)(Next() % 140);
                AvatarItem avatar = AvatarCatalog.All[(int)(Next() % (uint)AvatarCatalog.All.Count)];
                string? frame = Next() % 3 == 0 ? Frames[Next() % (uint)Frames.Length] : null;
                list.Add(new LeaderboardEntry(rank, name, level, false, points, new LeaderboardAppearance(avatar.Id, frame, null, null)));
            }

            return list;
        }
    }
}
