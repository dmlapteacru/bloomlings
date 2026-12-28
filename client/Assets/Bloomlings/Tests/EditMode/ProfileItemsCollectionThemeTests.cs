using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.App.Progression;
using Bloomlings.Client.Art.Variants;
using Bloomlings.Client.Gameplay.Themes;
using Bloomlings.Client.Meta.Collection;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Meta.Wardrobe;
using Bloomlings.Client.Services.Config;
using Bloomlings.Client.Services.Content;
using Bloomlings.Client.Services.Economy;
using Bloomlings.Client.Services.Save;
using Bloomlings.Content.Json;
using Bloomlings.Content.Packs;
using Bloomlings.Core.Definitions;
using Bloomlings.Core.Rounds;
using Bloomlings.Core.Variants;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The profile items (frames, badges, markers; the 3D Wardrobe's hero items were removed on 2026-12-09 and archived in
    /// archive/wardrobe-3d/), the Collection (FR-065, T145) and the theme rotation (FR-066, T146).
    /// </summary>
    public class ProfileItemsCollectionThemeTests
    {
        private static string CatalogPath => Path.Combine(Application.dataPath, "Bloomlings", "Meta", "Wardrobe", "Resources", "CosmeticCatalog.json");

        private static CosmeticCatalog Catalog => CosmeticCatalog.Parse(File.ReadAllText(CatalogPath));

        [Test]
        public void TheCatalog_PassesItsChecks_AndListsProfileItemsOnly()
        {
            CosmeticCatalog catalog = Catalog;
            Assert.That(catalog.ReadabilityProblems(), Is.Empty);
            Assert.That(catalog.Items.Select(i => i.Kind).Distinct().OrderBy(k => k), Is.EqualTo(new[] { CosmeticKind.Frame, CosmeticKind.Badge }), "no leaderboard marker since levels give coins only (2026-12-27)");
            Assert.That(catalog.FreeOf(CosmeticKind.Frame).Count, Is.EqualTo(9), "the owner's four standard frames, his four animated ones and Summer Bingo's are everyone's");
        }

        [Test]
        public void TheCatalog_RefusesHeroItems()
        {
            Assert.Throws<ContentFormatException>(() => CosmeticCatalog.Parse("{\"items\":[{\"id\":\"hat.sprout_cap\",\"kind\":\"hat\",\"name\":\"Cap\",\"shape\":\"cap\",\"tint\":\"#999999\"}]}"),
                "hats and other hero items are no catalog kind since the Wardrobe's removal");
        }

        [Test]
        public void CatalogRules_FreeItemsAreNotSold_AndShapesAreChecked()
        {
            var catalog = new CosmeticCatalog(new[]
            {
                new CosmeticItem("frame.orange", CosmeticKind.Frame, "Orange Frame", "orange", "#FF7A12", Free: true),
                new CosmeticItem("frame.sold", CosmeticKind.Frame, "Sold", "frame", "#F1CD98", 100, Free: true),
                new CosmeticItem("frame.unknown", CosmeticKind.Frame, "Unknown", "lace", "#F1CD98"),
            });

            Assert.That(catalog.ReadabilityProblems(), Is.EqualTo(new[]
            {
                "frame.sold: a free item is everyone's from Level 1, not sold",
                "frame.unknown: shape 'lace' is not a frame shape",
            }));
            Assert.That(catalog.FreeOf(CosmeticKind.Frame).Select(i => i.Id), Is.EqualTo(new[] { "frame.orange", "frame.sold" }));
            Assert.That(CosmeticCatalog.Parse("{\"items\": [{\"id\": \"frame.orange\", \"kind\": \"frame\", \"name\": \"O\", \"shape\": \"orange\", \"tint\": \"#FF7A12\", \"free\": true}]}").Items.Single().Free, Is.True);
        }

        [Test]
        public void OldSaves_DropTheHeroesOutfits_AndKeepTheProfile()
        {
            PlayerSave save = PlayerSave.CreateNew("p1", DateTime.UtcNow);
            JObject json = JObject.Parse(SaveSerializer.Write(save));
            json["cosmetics"]!["owned"] = new JArray("hat.sprig_daisy", "frame.daisy", "badge.level_200", "marker.level_250", "frame.bramble");
            json["cosmetics"]!["equipped"] = new JObject
            {
                ["drop"] = new JObject { ["hat"] = "hat.drop_side_wave", ["clothes"] = "clothes.drop_overalls" },
                ["profile"] = new JObject { ["frame"] = "frame.daisy" },
            };

            PlayerSave read = SaveSerializer.Read(json.ToString());

            Assert.That(read.Cosmetics.Equipped, Is.EqualTo(new SortedDictionary<string, string> { ["profile.frame"] = "frame.daisy" }),
                "the heroes' slots are dropped on read");
            Assert.That(read.Cosmetics.Owned, Does.Contain("frame.daisy"));
            var wardrobe = new WardrobeService(read, Catalog, () => { });
            Assert.That(wardrobe.Owned.Where(i => !i.Free).Select(i => i.Id), Is.EqualTo(new[] { "frame.bramble" }), "an old hat's id is no catalog item, nor is a removed level reward's");
            Assert.That(wardrobe.Profile.Frame!.Id, Is.EqualTo("frame.bramble"), "a removed frame still worn in the save gives way to an owned one");
            json["cosmetics"]!["equipped"] = new JObject { ["profile"] = new JObject { ["hat"] = "hat.leaf_cap" } };
            Assert.Throws<ContentFormatException>(() => SaveSerializer.Read(json.ToString()), "the profile shows frames, badges and markers only");
        }

        [Test]
        public void Profile_ShowsTheChosenDecoration_ElseTheNewestOwned()
        {
            PlayerSave save = PlayerSave.CreateNew("p1", DateTime.UtcNow);
            var wardrobe = new WardrobeService(save, Catalog, () => { });
            Assert.That(wardrobe.Profile.Frame!.Id, Is.EqualTo("frame.orange"), "the standard frame worn until another is chosen or earned (the owner, 2026-12-18)");
            Assert.That(wardrobe.Profile.Badge == null && wardrobe.Profile.Marker == null, Is.True);

            save.Cosmetics.Owned.Add("frame.bramble");
            save.Cosmetics.Owned.Add("badge.watering_can");
            Assert.That(wardrobe.Profile.Frame!.Id, Is.EqualTo("frame.bramble"), "the newest owned frame by default");
            Assert.That(wardrobe.Profile.Badge!.Id, Is.EqualTo("badge.watering_can"));

            Assert.That(wardrobe.Show("frame.pink"), Is.True);
            Assert.That(wardrobe.Show("hat.sprout_cap"), Is.False, "not a catalog item");
            Assert.That(wardrobe.Profile.Frame!.Id, Is.EqualTo("frame.pink"));
            Assert.That(save.Cosmetics.Equipped["profile.frame"], Is.EqualTo("frame.pink"));
            Assert.That(SaveSerializer.Read(SaveSerializer.Write(save)).Cosmetics.Equipped["profile.frame"], Is.EqualTo("frame.pink"));
        }

        [TestCase(null)]
        [TestCase("tough_bloom")]
        public void TheProfileOnHome_CostsAFrameTheSame_HoweverManyLevelsAreWon(string? worn)
        {
            // Home asks for the frame, the badge and the marker on every frame it draws: a long player's facts must not be
            // counted for it.
            PlayerSave save = PlayerSave.CreateNew("p1", DateTime.UtcNow);
            var wardrobe = new WardrobeService(save, Catalog, () => { });
            RoundAchievements.Record(save, new RoundWinFacts(1, RoundClass.Hard, "P0001", true, 1, 0, false, 3));
            if (worn != null) Assert.That(wardrobe.Show(CosmeticCatalog.AchievementBadgePrefix + worn), Is.True);
            long Cost()
            {
                for (int i = 0; i < 3; i++) Assert.That(wardrobe.Profile.Badge?.Id, Is.EqualTo(worn == null ? null : CosmeticCatalog.AchievementBadgePrefix + worn));
                long before = GC.GetAllocatedBytesForCurrentThread();
                for (int i = 0; i < 100; i++) _ = wardrobe.Profile;
                return (GC.GetAllocatedBytesForCurrentThread() - before) / 100;
            }

            long first = Cost();
            for (int n = 2; n <= 250; n++) RoundAchievements.Record(save, new RoundWinFacts(n, RoundClass.Hard, "P" + n.ToString("0000"), true, 1, 0, false, 3));
            Assert.That(Cost(), Is.LessThanOrEqualTo(first + 512));
            Assert.That(wardrobe.OwnedOf(CosmeticKind.Badge).Select(b => b.Id), Does.Contain("badge.achievement.better_together"), "the profile's own list still has them");
        }

        [Test]
        public void ProfileItems_AreBoughtWithPetals_FromLevelOne()
        {
            PlayerSave save = PlayerSave.CreateNew("p1", DateTime.UtcNow);
            var economy = new EconomyService(save, EconomyConfig.From(new BundledRemoteConfigService()), () => { });
            var wardrobe = new WardrobeService(save, Catalog, () => { }, economy);
            CosmeticItem bramble = wardrobe.ForSale.Single(i => i.Id == "frame.bramble");
            save.Wallet.AddPetals(bramble.Price + 10);

            Assert.That(wardrobe.TryBuy("frame.pink"), Is.False, "a free frame is not sold");
            Assert.That(wardrobe.TryBuy(bramble.Id), Is.True, "no Wardrobe gate since its removal");
            Assert.That(economy.Petals, Is.EqualTo(10));
            Assert.That(wardrobe.OwnedOf(CosmeticKind.Frame).Select(i => i.Id), Does.Contain(bramble.Id));
            Assert.That(wardrobe.ForSale.Select(i => i.Id), Does.Not.Contain(bramble.Id));
            Assert.That(wardrobe.TryBuy(bramble.Id), Is.False, "owned");

            CosmeticItem can = wardrobe.ForSale.Single(i => i.Id == "badge.watering_can");
            Assert.That(wardrobe.TryBuy(can.Id), Is.False, "Petals are short");
            Assert.That((economy.Petals, save.Cosmetics.Owned.Contains(can.Id)), Is.EqualTo((10, false)));
        }

        [Test]
        public void InkOnVariantColors_IsDarkOnLightVariants_AndAlwaysReadable()
        {
            foreach (VariantInfo info in VariantCatalog.Default.All)
            {
                Assert.That(CosmeticCatalog.TryParseHex(info.ColorHex, out double r, out double g, out double b), Is.True);
                Assert.That(InkContrast.BestRatio(r, g, b), Is.GreaterThanOrEqualTo(3.0), info.Id.Key + ": icons and counts need 3:1");
                bool dark = InkContrast.UseDarkInk(r, g, b);
                // Spec 005 research D1: the saturated palette makes Moss light enough for the dark ink too.
                if (info.Id == VariantId.Leaf || info.Id == VariantId.Moss || info.Id == VariantId.Flower || info.Id == VariantId.Dew)
                {
                    Assert.That(dark, Is.True, info.Id.Key);
                }
                else if (info.Id == VariantId.VioletBud || info.Id == VariantId.Wood)
                {
                    Assert.That(dark, Is.False, info.Id.Key);
                }
            }
        }

        [Test]
        public void Collection_AddsEachWonLevelOnce()
        {
            ContentSet curated = DevContent.LoadCurated();
            LevelDefinition level = curated.GetLevel(curated.LevelNumbers[0]);
            PlayerSave save = PlayerSave.CreateNew("p1", DateTime.UtcNow);
            var collection = new CollectionService(save, () => { });

            Assert.That(collection.Add(level, 1), Is.True);
            Assert.That(collection.Add(level, 1), Is.False);
            CollectionEntry entry = collection.Entries.Single();
            Assert.That((entry.PictureId, entry.PictureVersion, entry.LevelNumber), Is.EqualTo((level.Picture.Id, level.Picture.Version, 1)));
            Assert.That(entry.MappingHash, Has.Length.EqualTo(16));
            Assert.That(CollectionService.MappingHash(level.Mapping.Reverse().ToDictionary(p => p.Key, p => p.Value)), Is.EqualTo(entry.MappingHash), "independent of key order");
            LevelDefinition updated = level with { Picture = level.Picture with { Id = "hero_sprig" } };
            Assert.That(collection.Add(updated, 1), Is.True, "new launch art can replace previously completed art");
            Assert.That(collection.Add(updated, 1), Is.False, "replaying the new art still counts only once");
            Assert.That(collection.Count, Is.EqualTo(2), "the old collected picture is retained");
        }

        [Test]
        public void Themes_RotateByBand_AndMirrorTheRoadmapFile()
        {
            ThemeRotation rotation = ThemeRotation.Default;
            Assert.That(new[] { 1, 99, 100, 149, 150, 200, 250, 300, 350, 399, 400, 449, 450, 499, 500, 550, 949, 950 }.Select(l => rotation.ThemeFor(l).Id), Is.EqualTo(new[]
            {
                "daylight_garden", "daylight_garden", "pond", "pond", "orchard", "moonlit_garden", "fern", "willow",
                "pear", "pear", "citrus", "citrus", "plum", "plum", "daylight_garden", "pond", "plum", "daylight_garden",
            }));

            ThemeRotation file = ThemeRotation.Parse(File.ReadAllText(Path.Combine(DevContent.RepositoryContentFolder, "roadmap", "themes.json")));
            Assert.That((file.StartLevel, file.BandLength), Is.EqualTo((rotation.StartLevel, rotation.BandLength)));
            Assert.That(file.Themes, Is.EqualTo(rotation.Themes));
            Assert.That(rotation.Themes.All(t => ThemeRotation.Luminance(t.Background) > 0.7), Is.True, "light backgrounds keep tiles readable");
        }
    }
}
