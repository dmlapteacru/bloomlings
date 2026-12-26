using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Meta.Wardrobe;
using Bloomlings.Client.Services.Clock;
using Bloomlings.Client.Services.Config;
using Bloomlings.Client.Services.Economy;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Variants;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>The profile page's data (spec 005 FR-037): avatars, name, ID, joining day, the edit card and the save.</summary>
    public class ProfileServiceTests
    {
        private static readonly DateTime Today = new DateTime(2026, 10, 5, 0, 0, 0, DateTimeKind.Utc);

        /// <summary>The five free frames (the owner, 2026-10-06), in the catalog's and the edit card's order.</summary>
        private static readonly string[] FreeFrames = { "frame.orange", "frame.pink", "frame.blue", "frame.green", "frame.royal_hearts", "frame.egg_trail", "frame.earth_day", "frame.march_8", "frame.summer_fest" };

        private static string AvatarFolder => Path.Combine(Application.dataPath, "Bloomlings", "Art", "Avatars", "Resources", "Avatars");

        private static string CatalogPath => Path.Combine(Application.dataPath, "Bloomlings", "Meta", "Wardrobe", "Resources", "CosmeticCatalog.json");

        [Test]
        public void TheCatalog_HasFourFreeDefaults_AndTenForPetalsAtTheOwnersPrices()
        {
            Assert.That(AvatarCatalog.All.Count, Is.EqualTo(20));
            Assert.That(AvatarCatalog.All.Select(a => a.Id).Distinct().Count(), Is.EqualTo(20));
            Assert.That(AvatarCatalog.All.Where(a => a.IsFree && !a.Animated).Select(a => a.Family), Is.EquivalentTo(new[] { Family.Sprig, Family.Bloom, Family.Drop, Family.Twig }));
            Assert.That(AvatarCatalog.All.Where(a => a.Animated).Select(a => a.Id), Is.EqualTo(new[]
            {
                "avatar.bloom_golden_egg_motion", "avatar.twig_egg_detective_motion", "avatar.bloom_heart_princess_motion", "avatar.sprig_heart_king_motion",
                "avatar.drop_earth_sprout_motion", "avatar.sprig_bouquet_motion",
            }), "the owner's six animated avatars of 2026-12-18, free in the prototype, after the defaults");
            Assert.That(AvatarCatalog.All.Where(a => a.Animated).All(a => a.IsFree && a.MotionFrames == 72), Is.True);
            Assert.That(AvatarCatalog.All.Count(a => a.Tier == AvatarTier.Common), Is.EqualTo(4));
            Assert.That(AvatarCatalog.All.Count(a => a.Tier == AvatarTier.Rare), Is.EqualTo(4));
            Assert.That(AvatarCatalog.All.Count(a => a.Tier == AvatarTier.Special), Is.EqualTo(2));
            Assert.That(AvatarCatalog.Default.IsFree, Is.True);
            Assert.That(AvatarCatalog.All.Select(a => (int)a.Tier), Is.Ordered, "free first, then by price");

            ProfileService profile = Service(out _, out _);
            Assert.That(AvatarCatalog.All.Where(a => !a.IsFree).Select(profile.Price).Distinct(), Is.EquivalentTo(new[] { 300, 600, 1200 }));
            foreach (AvatarItem avatar in AvatarCatalog.All)
            {
                Assert.That(avatar.Id, Is.EqualTo(AvatarCatalog.Prefix + avatar.Picture));
                Assert.That(avatar.Picture, Does.StartWith(avatar.Family.ToString().ToLowerInvariant() + "_"), "the picture portrays its family");
            }
        }

        [Test]
        public void EveryAvatar_HasItsPicture_Square_AndSmall()
        {
            foreach (AvatarItem avatar in AvatarCatalog.All)
            {
                string path = Path.Combine(AvatarFolder, avatar.Picture + ".jpg");
                Assert.That(File.Exists(path), Is.True, path);
                byte[] bytes = File.ReadAllBytes(path);
                Assert.That(bytes.Length, Is.LessThan(80 * 1024), avatar.Picture + ": kept small (384 px JPEG)");
                (int w, int h) = JpegSize(bytes);
                Assert.That((w, h), Is.EqualTo((384, 384)), avatar.Picture);
            }

            Assert.That(Directory.GetFiles(AvatarFolder, "*.jpg").Length, Is.EqualTo(AvatarCatalog.All.Count), "no picture without an avatar");
        }

        [Test]
        public void AnimatedAvatars_HaveTheirLoopFrames_AndPlayThemOnTheClock()
        {
            string frames = Path.Combine(Application.dataPath, "..", "..", "playtest", "herovideo");
            foreach (AvatarItem avatar in AvatarCatalog.All.Where(a => a.Animated))
            {
                for (int i = 0; i < avatar.MotionFrames; i++)
                {
                    Assert.That(File.Exists(Path.Combine(frames, avatar.MotionFrameName(i) + ".webp")), Is.True, avatar.MotionFrameName(i));
                }

                Assert.That(File.Exists(Path.Combine(frames, avatar.MotionFrameName(avatar.MotionFrames) + ".webp")), Is.False, "no frame past the loop");
                // A play starts where the clock plus its phase is a whole number of cycles (3 s of play, 2 s of rest).
                Assert.That(avatar.MotionLoopSeconds, Is.EqualTo(3f));
                Assert.That(avatar.MotionCycleSeconds, Is.EqualTo(5f), "a play every 5 s: the owner's \"every couple of seconds\"");
                float start = avatar.MotionCycleSeconds - avatar.MotionPhase;
                Assert.That(avatar.MotionFrame(start), Is.EqualTo(avatar.MotionFrameName(0)), avatar.Id);
                Assert.That(avatar.MotionFrame(start + 1f), Is.EqualTo(avatar.MotionFrameName(24)), "24 frames a second");
                Assert.That(avatar.MotionFrame(start + 2.99f), Is.EqualTo(avatar.MotionFrameName(71)), "the loop's last frame");
                Assert.That(avatar.MotionFrame(start + 3.5f), Is.Null, "then a rest on its still");
                Assert.That(avatar.MotionFrame(start + 4.99f), Is.Null);
                Assert.That(avatar.MotionFrame(start + 5f), Is.EqualTo(avatar.MotionFrameName(0)), "and the next play by itself");
            }

            List<float> phases = AvatarCatalog.All.Where(a => a.Animated).Select(a => a.MotionPhase).ToList();
            Assert.That(phases.Distinct().Count(), Is.EqualTo(phases.Count), "each in its own turn, so a page of them never moves all at once");
            Assert.That(AvatarCatalog.All.Where(a => !a.Animated).All(a => a.MotionFrame(1f) == null), Is.True, "a still avatar has no frames");
        }

        [Test]
        public void FreeAvatars_AreOwned_AndTheDefaultIsShown()
        {
            ProfileService profile = Service(out PlayerSave save, out _);
            Assert.That(profile.Avatar.Id, Is.EqualTo(AvatarCatalog.DefaultId));
            Assert.That(AvatarCatalog.All.Where(a => a.IsFree).All(profile.Owns), Is.True);
            Assert.That(profile.Choose("avatar.drop_default"), Is.True);
            Assert.That(profile.Avatar.Id, Is.EqualTo("avatar.drop_default"));
            Assert.That(save.Cosmetics.Equipped["profile.avatar"], Is.EqualTo("avatar.drop_default"));
            Assert.That(profile.Choose("avatar.drop_sailor_sticker"), Is.False, "not bought");
            Assert.That(profile.Choose("avatar.unknown"), Is.False);

            // An unknown or unowned choice in the save falls back to the default.
            save.Cosmetics.Equipped["profile.avatar"] = "avatar.bloom_pearl_tiara_3d";
            Assert.That(profile.Avatar.Id, Is.EqualTo(AvatarCatalog.DefaultId));
        }

        [Test]
        public void Buying_SpendsPetalsOnce_AndShowsTheAvatar()
        {
            ProfileService profile = Service(out PlayerSave save, out EconomyService economy);
            int bought = 0;
            profile.Bought += _ => bought++;
            economy.Grant(299, null);
            Assert.That(profile.TryBuy("avatar.drop_sailor_sticker"), Is.False, "Petals short");
            Assert.That(save.Cosmetics.Owned, Is.Empty);
            Assert.That(save.Cosmetics.Equipped.ContainsKey("profile.avatar"), Is.False, "the failed buy left nothing behind");

            economy.Grant(1, null);
            Assert.That(profile.TryBuy("avatar.drop_sailor_sticker"), Is.True);
            Assert.That(economy.Petals, Is.EqualTo(0));
            Assert.That(save.Cosmetics.Owned, Does.Contain("avatar.drop_sailor_sticker"));
            Assert.That(profile.Avatar.Id, Is.EqualTo("avatar.drop_sailor_sticker"));
            Assert.That(bought, Is.EqualTo(1));

            economy.Grant(1000, null);
            Assert.That(profile.TryBuy("avatar.drop_sailor_sticker"), Is.False, "bought once");
            Assert.That(profile.TryBuy("avatar.bloom_default"), Is.False, "free avatars are not sold");
            Assert.That(economy.Petals, Is.EqualTo(1000));
        }

        [Test]
        public void Names_AreCleaned_AndTheDefaultNumberIsStable()
        {
            Assert.That(ProfileService.CleanName("  Rose   Petal  "), Is.EqualTo("Rose Petal"));
            Assert.That(ProfileService.CleanName("Ёжик_42"), Is.EqualTo("Ёжик_42"));
            Assert.That(ProfileService.CleanName("a<b>c\n\td😀"), Is.EqualTo("abc d"));
            Assert.That(ProfileService.CleanName("   "), Is.Null);
            Assert.That(ProfileService.CleanName("!!!"), Is.Null);
            Assert.That(ProfileService.CleanName(new string('x', 30))!.Length, Is.EqualTo(ProfileService.MaxNameLength));
            Assert.That(ProfileService.CleanName("abcdefghijklmno pq"), Is.EqualTo("abcdefghijklmno"), "no space left at the cut");

            ProfileService profile = Service(out PlayerSave save, out _);
            Assert.That(profile.Name, Is.Null);
            Assert.That(profile.DefaultNumber, Is.InRange(1000, 9999));
            Assert.That(Service(out _, out _).DefaultNumber, Is.EqualTo(profile.DefaultNumber), "the same player ID, the same number");
            Assert.That(profile.Rename("  "), Is.False);
            Assert.That(profile.Rename(" Rosie "), Is.True);
            Assert.That(save.Profile.Name, Is.EqualTo("Rosie"));
            Assert.That(profile.ShortId, Is.EqualTo("0A1B2C3D"));
        }

        [Test]
        public void TheJoiningDay_IsSetOnce()
        {
            ProfileService profile = Service(out PlayerSave save, out _);
            Assert.That(save.Profile.JoinedAt, Is.EqualTo("2026-10-05"));
            Assert.That(profile.JoinedMonth, Is.EqualTo("10/2026"));
            var later = new ProfileService(save, new BundledRemoteConfigService(), new Clock(Today.AddDays(40)), () => { });
            Assert.That(later.JoinedAt, Is.EqualTo(Today), "kept");
        }

        [Test]
        public void TheProfile_RoundTripsThroughTheSave_AndMerges()
        {
            ProfileService profile = Service(out PlayerSave save, out EconomyService economy);
            economy.Grant(600, null);
            Assert.That(profile.TryBuy("avatar.twig_autumn_wreath_3d"), Is.True);
            profile.Rename("Moss");

            PlayerSave read = SaveSerializer.Read(SaveSerializer.Write(save));
            Assert.That(read.Profile.Name, Is.EqualTo("Moss"));
            Assert.That(read.Profile.JoinedAt, Is.EqualTo("2026-10-05"));
            Assert.That(read.Cosmetics.Equipped["profile.avatar"], Is.EqualTo("avatar.twig_autumn_wreath_3d"));
            Assert.That(read.Cosmetics.Owned, Does.Contain("avatar.twig_autumn_wreath_3d"));

            PlayerSave other = PlayerSave.CreateNew("p2", Today);
            other.Profile.JoinedAt = "2026-09-30";
            PlayerSave merged = SaveMerge.Merge(read, other);
            Assert.That(merged.Profile.Name, Is.EqualTo("Moss"));
            Assert.That(merged.Profile.JoinedAt, Is.EqualTo("2026-09-30"), "the earlier day");

            PlayerSave fresh = PlayerSave.CreateNew("p3", Today);
            Assert.That(SaveSerializer.ToJObject(fresh)["profile"], Is.Null, "no profile until something is set");
        }

        [Test]
        public void TheEditor_BuysThenSaves_AndListsEveryOwnedFrame()
        {
            ProfileService profile = Service(out PlayerSave save, out EconomyService economy);
            var wardrobe = new WardrobeService(save, CosmeticCatalog.Parse(File.ReadAllText(CatalogPath)), () => { }, economy);
            save.Cosmetics.Owned.Add("frame.daisy");

            var editor = new ProfileEditor(profile, wardrobe);
            Assert.That(editor.Owned(CosmeticKind.Frame).Select(i => i.Id), Is.EqualTo(FreeFrames.Concat(new[] { "frame.daisy" })), "every owned frame from Level 1 (no Wardrobe gate since its removal)");

            editor.PickAvatar("avatar.bloom_ribbon_plush");
            Assert.That(editor.Action, Is.EqualTo(ProfileAction.Buy));
            Assert.That(editor.Price, Is.EqualTo(300));
            Assert.That(editor.Confirm(), Is.EqualTo(ProfileOutcome.NotEnoughPetals));
            economy.Grant(300, null);
            Assert.That(editor.Confirm(), Is.EqualTo(ProfileOutcome.Bought));
            Assert.That(editor.Action, Is.EqualTo(ProfileAction.Save));

            editor.PickAvatar("avatar.sprig_default");
            Assert.That(editor.EnterName("***"), Is.False);
            Assert.That(editor.EnterName("Sprout"), Is.True);
            Assert.That(profile.Name, Is.Null, "kept only on Save");
            Assert.That(editor.Confirm(), Is.EqualTo(ProfileOutcome.Saved));
            Assert.That(profile.Avatar.Id, Is.EqualTo("avatar.sprig_default"));
            Assert.That(profile.Name, Is.EqualTo("Sprout"));

            save.Cosmetics.Owned.Add("frame.ivy");
            editor = new ProfileEditor(profile, wardrobe, ProfileTab.Frame);
            Assert.That(editor.Owned(CosmeticKind.Frame).Select(i => i.Id), Is.EqualTo(FreeFrames.Concat(new[] { "frame.daisy", "frame.ivy" })), "the free frames first");
            editor.PickFrame("frame.daisy");
            editor.PickFrame("frame.aurora");
            Assert.That(editor.FrameId, Is.EqualTo("frame.daisy"), "not owned: the pick stays");
            Assert.That(editor.Confirm(), Is.EqualTo(ProfileOutcome.Saved));
            Assert.That(wardrobe.Profile.Frame!.Id, Is.EqualTo("frame.daisy"));
        }

        /// <summary>
        /// The owner's request of 2026-10-06: five different free frames from Level 1. They are owned without a save entry
        /// (no migration), listed and picked in the edit card, shown on the profile once
        /// saved (the standard orange one worn while none is chosen), never sold; the Badge tab remains available for its "No badge" choice.
        /// </summary>
        [Test]
        public void TheFreeFrames_AreOwnedFromLevelOne_AndCanBePickedAndShown()
        {
            ProfileService profile = Service(out PlayerSave save, out EconomyService economy);
            CosmeticCatalog catalog = CosmeticCatalog.Parse(File.ReadAllText(CatalogPath));
            var wardrobe = new WardrobeService(save, catalog, () => { }, economy);
            IReadOnlyList<CosmeticItem> free = catalog.FreeOf(CosmeticKind.Frame);
            Assert.That(free.Select(i => i.Id), Is.EqualTo(FreeFrames));
            Assert.That(free.Take(4).Select(i => ProfileFrameMotion.Of(i.Shape)), Is.EqualTo(ProfileFrameMotion.Standard), "the owner's four standard frames (2026-12-18, instead of the five drawn ones)");
            Assert.That(free.Skip(4).Select(i => ProfileFrameMotion.Of(i.Shape)), Is.EqualTo(ProfileFrameMotion.All.Append(ProfileFrameMotion.SummerShore)), "then the owner's four animated ones (2026-12-18), then Summer Bingo's (2026-12-26)");
            Assert.That(catalog.Items.Where(i => i.Free).All(i => i.Kind == CosmeticKind.Frame && !i.ForSale), Is.True);
            Assert.That(catalog.Items.Where(i => i.Kind == CosmeticKind.Frame && !i.Free).Select(i => i.Shape).Distinct(), Is.EqualTo(new[] { "frame" }), "the earlier frames keep their plain ring");

            // Level 1: nothing stored, every free frame owned, the standard orange one worn until the player picks another.
            Assert.That(free.All(wardrobe.Owns), Is.True);
            Assert.That(save.Cosmetics.Owned, Is.Empty, "owned without a save entry");
            Assert.That(wardrobe.Profile.Frame!.Id, Is.EqualTo("frame.orange"), "the standard frame until the player picks one");
            Assert.That(wardrobe.Profile.Badge, Is.Null);
            Assert.That(save.Cosmetics.Equipped.ContainsKey("profile.frame"), Is.False, "nothing stored for it");
            Assert.That(free.Any(wardrobe.IsBuyable) || wardrobe.ForSale.Any(i => i.Free), Is.False, "never sold");

            var editor = new ProfileEditor(profile, wardrobe, ProfileTab.Frame);
            Assert.That(editor.IsLocked(CosmeticKind.Frame), Is.False, "the Frame tab is open at Level 1");
            Assert.That(editor.IsLocked(CosmeticKind.Badge), Is.False, "No badge is available from Level 1");
            Assert.That(editor.Owned(CosmeticKind.Badge), Is.Empty);
            Assert.That(editor.FrameId, Is.EqualTo("frame.orange"), "the card opens on the standard frame");
            editor.PickFrame("frame.daisy");
            Assert.That(editor.FrameId, Is.EqualTo("frame.orange"), "not owned: nothing picked");
            editor.PickFrame("frame.blue");
            Assert.That(editor.Frame!.Name, Is.EqualTo("Blue Frame"), "the preview shows the pick");
            Assert.That(wardrobe.Profile.Frame!.Id, Is.EqualTo("frame.orange"), "kept only on Save");
            Assert.That(editor.Confirm(), Is.EqualTo(ProfileOutcome.Saved));
            Assert.That(wardrobe.Profile.Frame!.Id, Is.EqualTo("frame.blue"), "shown from Level 1");
            Assert.That(wardrobe.Profile.Badge, Is.Null);
            Assert.That(save.Cosmetics.Equipped["profile.frame"], Is.EqualTo("frame.blue"));
            Assert.That(save.Cosmetics.Owned, Is.Empty, "still nothing stored as owned");
            Assert.That(SaveSerializer.Read(SaveSerializer.Write(save)).Cosmetics.Equipped["profile.frame"], Is.EqualTo("frame.blue"), "the save keeps the choice");

            // Another free frame through the editor again; the choice stays once frames are earned.
            editor = new ProfileEditor(profile, wardrobe, ProfileTab.Frame);
            Assert.That(editor.FrameId, Is.EqualTo("frame.blue"), "the card opens on the shown frame");
            editor.PickFrame("frame.green");
            Assert.That(editor.Confirm(), Is.EqualTo(ProfileOutcome.Saved));
            save.Cosmetics.Owned.Add("frame.daisy");
            Assert.That(wardrobe.Profile.Frame!.Id, Is.EqualTo("frame.green"), "a chosen free frame stays chosen");
            Assert.That(wardrobe.OwnedOf(CosmeticKind.Frame).Select(i => i.Id), Is.EqualTo(FreeFrames.Concat(new[] { "frame.daisy" })), "the owned frames list them too");

            // Nothing chosen: the default is the newest earned frame, else the standard orange one.
            save.Cosmetics.Equipped.Remove("profile.frame");
            Assert.That(wardrobe.Profile.Frame!.Id, Is.EqualTo("frame.daisy"));
            save.Cosmetics.Owned.Remove("frame.daisy");
            Assert.That(wardrobe.Profile.Frame!.Id, Is.EqualTo("frame.orange"));

            // A save that chose one of the removed drawn frames wears the standard one.
            save.Cosmetics.Equipped["profile.frame"] = "frame.golden_ribbon";
            Assert.That(wardrobe.Profile.Frame!.Id, Is.EqualTo("frame.orange"), "the old drawn frames are gone from the catalog");
        }

        [Test]
        public void HeroMedal_CanBeEquippedAndRestoredWithTheProfile()
        {
            _ = Service(out PlayerSave save, out EconomyService economy);
            CosmeticCatalog catalog = CosmeticCatalog.Parse(File.ReadAllText(CatalogPath));
            var wardrobe = new WardrobeService(save, catalog, () => { }, economy);
            const string badge = "badge.achievement.hero_sprig";
            Assert.That(wardrobe.Show(badge), Is.False, "the portrait must be completed first");
            save.Collection.Add(new CollectionEntry("hero_sprig", 1, "won", 100));
            Assert.That(wardrobe.Show(badge), Is.True);
            PlayerSave restored = SaveSerializer.Read(SaveSerializer.Write(save));
            Assert.That(Achievements.Unlocked(restored, "hero_sprig"), Is.True);
            var reopened = new WardrobeService(restored, catalog, () => { });
            Assert.That(reopened.Profile.Badge!.Id, Is.EqualTo(badge));
        }

        [Test]
        public void NoBadge_IsAnExplicitChoice_AndSurvivesARestart()
        {
            ProfileService profile = Service(out PlayerSave save, out EconomyService economy);
            CosmeticCatalog catalog = CosmeticCatalog.Parse(File.ReadAllText(CatalogPath));
            var wardrobe = new WardrobeService(save, catalog, () => { }, economy);
            save.Progression.HighestCompletedLevel = 1;
            Assert.That(wardrobe.Show("badge.achievement.first_bloom"), Is.True);
            Assert.That(wardrobe.Profile.Badge!.Id, Is.EqualTo("badge.achievement.first_bloom"));

            var editor = new ProfileEditor(profile, wardrobe, ProfileTab.Badge);
            editor.ClearBadge();
            Assert.That(editor.Confirm(), Is.EqualTo(ProfileOutcome.Saved));
            Assert.That(wardrobe.Profile.Badge, Is.Null);
            Assert.That(save.Cosmetics.Equipped["profile.badge"], Is.EqualTo(WardrobeService.HiddenProfileItemId));

            PlayerSave restored = SaveSerializer.Read(SaveSerializer.Write(save));
            var afterRestart = new WardrobeService(restored, catalog, () => { });
            Assert.That(afterRestart.Profile.Badge, Is.Null);
        }

        private static ProfileService Service(out PlayerSave save, out EconomyService economy)
        {
            save = PlayerSave.CreateNew("0a1b2c3d4e5f60718293a4b5c6d7e8f9", Today);
            economy = new EconomyService(save, EconomyConfig.Bundled, () => { });
            return new ProfileService(save, new BundledRemoteConfigService(), new Clock(Today), () => { }, economy);
        }

        /// <summary>The width and height in a JPEG's first start-of-frame marker.</summary>
        private static (int Width, int Height) JpegSize(byte[] bytes)
        {
            int i = 2;
            while (i + 9 < bytes.Length)
            {
                if (bytes[i] != 0xFF)
                {
                    i++;
                    continue;
                }

                byte marker = bytes[i + 1];
                int length = (bytes[i + 2] << 8) | bytes[i + 3];
                if (marker >= 0xC0 && marker <= 0xC2)
                {
                    return ((bytes[i + 7] << 8) | bytes[i + 8], (bytes[i + 5] << 8) | bytes[i + 6]);
                }

                i += 2 + length;
            }

            return (0, 0);
        }

        private sealed class Clock : IClock
        {
            public Clock(DateTime now) => UtcNow = now;

            public DateTime UtcNow { get; }

            public DateTime UtcToday => UtcNow.Date;
        }
    }
}
