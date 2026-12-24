using System;
using System.Linq;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Rounds;
using Bloomlings.Core.Variants;
using SkiaSharp;

namespace Bloomlings.ArtGen
{
    /// <summary>Renders any picture of the set by its name (<see cref="CharacterArt"/>) to PNG bytes.</summary>
    public static class ArtSet
    {
        /// <summary>The cube's colour a walker picture is drawn for, or null for any other picture.</summary>
        public static string? WalkerColor(string name) =>
            RoundMaterial.All.FirstOrDefault(m => CharacterArt.WalkerPicture(m) == name)?.ColorHex
            ?? CharacterArt.CatalogWalkers.Where(v => CharacterArt.WalkerPicture(v) == name).Select(v => VariantCatalog.Default.Get(v).ColorHex).FirstOrDefault();

        public static byte[] Render(string name)
        {
            foreach (VariantId variant in CharacterArt.CatalogWalkers.Where(v => CharacterArt.WalkerPicture(v) == name))
            {
                // a walker of the Shop's previews in its variant's colour: 2d/walker-leaf-happy
                VariantInfo info = VariantCatalog.Default.Get(variant);
                using SKBitmap shop = Characters2D.Walker(info.IconId, Rgba.FromHex(info.ColorHex), CharacterArt.SizeOf(name).Width);
                return Png.Encode(shop);
            }

            if (name.StartsWith("2d/walker-", StringComparison.Ordinal))
            {
                // a round walker in its cube's colour: 2d/walker-{code}-happy
                char code = char.ToUpperInvariant(name["2d/walker-".Length]);
                RoundMaterial material = RoundMaterial.All.First(m => m.Code == code);
                string icon = VariantCatalog.Default.Get(RoundLook.WalkerVariant(material.Family)).IconId;
                using SKBitmap walker = Characters2D.Walker(icon, RoundLook.ColorOf(material), CharacterArt.SizeOf(name).Width);
                return Png.Encode(walker);
            }

            if (name.StartsWith("2d/", StringComparison.Ordinal))
            {
                string stem = name.Substring(3);
                int dash = stem.LastIndexOf('-');
                string icon = stem.Substring(0, dash);
                CharacterMood mood = CharacterArt.Moods.First(m => CharacterArt.MoodName(m) == stem.Substring(dash + 1));
                VariantInfo variant = VariantCatalog.Default.All.First(v => v.IconId == icon);
                using SKBitmap bitmap = Characters2D.Render(variant, mood);
                return Png.Encode(bitmap);
            }

            (int w, int h) = CharacterArt.SizeOf(name);
            using SKBitmap hero = Png.FromRgba(w, h, Render3D(name, 1));
            return Png.Encode(hero);
        }

        /// <summary>
        /// A fresh render's straight-alpha RGBA rows, for the art check. 3D pictures render only every
        /// <paramref name="rowStride"/>-th row (rows are independent, so those rows equal a full render's).
        /// </summary>
        public static (int Width, int Height, byte[] Rgba) Pixels(string name, int rowStride)
        {
            if (name.StartsWith("2d/", StringComparison.Ordinal))
            {
                return Png.Decode(Render(name));
            }

            (int w, int h) = CharacterArt.SizeOf(name);
            return (w, h, Render3D(name, rowStride));
        }

        private static byte[] Render3D(string name, int rowStride)
        {
            if (name == CharacterArt.Group)
            {
                return Heroes3D.Group(rowStride);
            }

            string hero = name.Substring(3);
            bool blank = hero.EndsWith("-blank", StringComparison.Ordinal);
            string familyName = blank ? hero.Substring(0, hero.Length - 6) : hero;
            Family family = CharacterArt.Families.First(f => CharacterArt.FamilyName(f) == familyName);
            return Heroes3D.Solo(family, blank, rowStride);
        }
    }
}
