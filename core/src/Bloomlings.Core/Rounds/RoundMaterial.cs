using System;
using System.Collections.Generic;
using Bloomlings.Core.Variants;

namespace Bloomlings.Core.Rounds
{
    /// <summary>
    /// One of the 24 materials of the round palette (spec 006 FR-004, research R6; the reference is
    /// <c>tools/rounds/engine/palette.cjs</c>; 24 materials, 6 per hero, since the owner's amendment of 2026-11-01 to rules
    /// 17 §3: the first 16 keep their codes, colours and places, the 8 new ones follow). A pod clears only cells of its own
    /// material; the materials of one hero are not interchangeable. <see cref="Index"/> is the channel index of the reference
    /// rules (<c>CHANNELS = "GPBACDVYOLMRKNSETUFHXWZJ"</c>), the value a board cell holds.
    /// </summary>
    public sealed class RoundMaterial
    {
        /// <summary>The material codes in channel order, the wire ids of round matrices and pods.</summary>
        public const string Codes = "GPBACDVYOLMRKNSETUFHXWZJ";

        private RoundMaterial(int index, string name, Family family, string colorHex, string accessibleHex, string symbol)
        {
            Index = index;
            Code = Codes[index];
            Name = name;
            Family = family;
            ColorHex = colorHex;
            AccessibleHex = accessibleHex;
            Symbol = symbol;
        }

        public int Index { get; }

        public char Code { get; }

        /// <summary>The material's name as the owner knows it; the clients show a localized key.</summary>
        public string Name { get; }

        /// <summary>The hero the material belongs to: its walkers are that hero, tinted (FR-048).</summary>
        public Family Family { get; }

        /// <summary>The normal palette colour (readability-checked under normal vision, FR-047).</summary>
        public string ColorHex { get; }

        public string AccessibleHex { get; }

        /// <summary>The material's symbol name (catalog data; the game's symbols mode of FR-047 that showed it went on 2026-12-19).</summary>
        public string Symbol { get; }

        /// <summary>The 24 materials in channel order.</summary>
        public static IReadOnlyList<RoundMaterial> All { get; } = new[]
        {
            new RoundMaterial(0, "Лист", Family.Sprig, "#5AB64C", "#009E73", "♧"),
            new RoundMaterial(1, "Лепесток", Family.Bloom, "#F96B91", "#CC79A7", "✿"),
            new RoundMaterial(2, "Вода", Family.Drop, "#00AAD2", "#56B4E9", "◆"),
            new RoundMaterial(3, "Янтарь", Family.Twig, "#A15B0F", "#E69F00", "●"),
            new RoundMaterial(4, "Жемчуг", Family.Drop, "#FFF5C7", "#F0E442", "◇"),
            new RoundMaterial(5, "Земля", Family.Twig, "#394D47", "#333333", "▰"),
            new RoundMaterial(6, "Слива", Family.Bloom, "#6C489B", "#0072B2", "✦"),
            new RoundMaterial(7, "Солнце", Family.Sprig, "#EDBC29", "#FFFFFF", "☀"),
            new RoundMaterial(8, "Тыква", Family.Twig, "#FC7F00", "#D55E00", "▲"),
            new RoundMaterial(9, "Лайм", Family.Sprig, "#C3EF2F", "#B8E186", "✚"),
            new RoundMaterial(10, "Мох", Family.Sprig, "#2B793D", "#1B7837", "♣"),
            new RoundMaterial(11, "Ягода", Family.Bloom, "#D1283C", "#B2182B", "♥"),
            new RoundMaterial(12, "Румянец", Family.Bloom, "#FFC3E0", "#FDDBC7", "❀"),
            new RoundMaterial(13, "Глубина", Family.Drop, "#085FA9", "#2166AC", "▼"),
            new RoundMaterial(14, "Небо", Family.Drop, "#ACF0FF", "#D1E5F0", "○"),
            new RoundMaterial(15, "Кора", Family.Twig, "#5E3019", "#8C510A", "■"),

            // The owner's 24 (2026-11-01): two more a hero, for character pictures (grey, white, black, skin) and saturation.
            new RoundMaterial(16, "Мята", Family.Sprig, "#06A796", "#5AB4AC", "❦"),
            new RoundMaterial(17, "Олива", Family.Sprig, "#838407", "#999933", "✕"),
            new RoundMaterial(18, "Фуксия", Family.Bloom, "#D902AA", "#AA4499", "★"),
            new RoundMaterial(19, "Лаванда", Family.Bloom, "#AE9BE6", "#C2A5CF", "☾"),
            new RoundMaterial(20, "Туман", Family.Drop, "#8D8D93", "#7A7A7A", "☁"),
            new RoundMaterial(21, "Снег", Family.Drop, "#F9F8FF", "#BDBDBD", "❄"),
            new RoundMaterial(22, "Песок", Family.Twig, "#DCB49B", "#D8B365", "⧗"),
            new RoundMaterial(23, "Уголь", Family.Twig, "#1E181E", "#000000", "⬢"),
        };

        /// <summary>The channel index of a material code, or -1.</summary>
        public static int IndexOf(char code) => Codes.IndexOf(code);

        public static RoundMaterial Of(char code)
        {
            int index = IndexOf(code);
            if (index < 0)
            {
                throw new ArgumentException($"Unknown round material code '{code}'.", nameof(code));
            }

            return All[index];
        }
    }
}
