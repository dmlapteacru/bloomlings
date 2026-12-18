using System;
using System.Collections.Generic;
using Bloomlings.Client.Services.Config;
using Bloomlings.Core.Variants;

namespace Bloomlings.Client.Meta.Profile
{
    /// <summary>
    /// The price tier of an avatar picture (spec 005 FR-037): the four free defaults, then the bought ones at the owner's
    /// 300, 600 and 1200 Petals (2026-10-05; Remote Config <c>economy.price.avatarCommon</c>, <c>avatarRare</c>,
    /// <c>avatarSpecial</c>).
    /// </summary>
    public enum AvatarTier
    {
        Free,
        Common,
        Rare,
        Special,
    }

    /// <summary>
    /// One avatar picture the profile can show (spec 005 FR-037): its id (<c>avatar.drop_sailor_sticker</c>, stored in
    /// the save's <c>cosmetics.owned</c> once bought and in <c>cosmetics.equipped.profile.avatar</c> once chosen), the
    /// owner's picture it shows (<c>Art/Avatars/Resources/Avatars/{Picture}.jpg</c>), the family it portrays and its
    /// tier. An animated one (the owner's loops of 2026-12-18) also has <see cref="MotionFrames"/> frames played at
    /// <see cref="MotionFps"/> a second, <c>avatar-{Picture}-001</c> on (the playtest's hero frames), its first one as its still:
    /// it plays its loop once, rests on its still for <see cref="MotionRestSeconds"/> and plays again (the owner's word of
    /// 2026-12-17, "play it every couple of seconds"), its turn shifted by <see cref="MotionPhase"/> so several on one
    /// page do not all move at once.
    /// </summary>
    public sealed record AvatarItem(string Id, string Picture, Family Family, AvatarTier Tier, int MotionFrames = 0, float MotionPhase = 0f)
    {
        /// <summary>How many frames an animated avatar plays a second.</summary>
        public const int MotionFps = 24;

        /// <summary>How long an animated avatar rests on its still between two plays of its loop.</summary>
        public const float MotionRestSeconds = 2f;

        public bool IsFree => Tier == AvatarTier.Free;

        /// <summary>Whether it is one of the animated avatars.</summary>
        public bool Animated => MotionFrames > 0;

        /// <summary>How long its loop plays (3 s for the owner's 72 frames).</summary>
        public float MotionLoopSeconds => MotionFrames / (float)MotionFps;

        /// <summary>One play and one rest.</summary>
        public float MotionCycleSeconds => MotionLoopSeconds + MotionRestSeconds;

        /// <summary>
        /// An animated avatar's frame at <paramref name="seconds"/> of the interface's clock (its name, without the painter's
        /// prefix), or null while it rests on its still (the loop's first frame, so a play starts and ends on it unseen).
        /// </summary>
        public string? MotionFrame(float seconds)
        {
            if (!Animated)
            {
                return null;
            }

            double cycle = MotionCycleSeconds;
            double t = (seconds + MotionPhase) % cycle;
            if (t < 0)
            {
                t += cycle;
            }

            int index = (int)Math.Floor(t * MotionFps);
            return index < MotionFrames ? MotionFrameName(index) : null;
        }

        /// <summary>The name of an animated avatar's frame of <paramref name="index"/> (from 0).</summary>
        public string MotionFrameName(int index) => "avatar-" + Picture + "-" + (index + 1).ToString("000", System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// The avatar catalog (spec 005 FR-037), with artwork of the four accepted V2 identities: one free default per family,
    /// then ten for Petals in three tiers, in the order the edit card lists them (free first, then by price). Avatars are
    /// pictures for the profile only (no gameplay effect, constitution V). Engine-free.
    /// </summary>
    public static class AvatarCatalog
    {
        /// <summary>The prefix of every avatar id.</summary>
        public const string Prefix = "avatar.";

        /// <summary>The avatar a new profile shows: Bloom's default, the hero Home's avatar showed before (<c>CharacterArt.ProfileHero</c>).</summary>
        public const string DefaultId = Prefix + "bloom_default";

        /// <summary>Every avatar, free ones first, then by tier.</summary>
        public static IReadOnlyList<AvatarItem> All { get; } = new[]
        {
            Item("sprig_default", Family.Sprig, AvatarTier.Free),
            Item("bloom_default", Family.Bloom, AvatarTier.Free),
            Item("drop_default", Family.Drop, AvatarTier.Free),
            Item("twig_default", Family.Twig, AvatarTier.Free),
            // The owner's animated avatars of 2026-12-18 (tools/profile-motion): Easter's and Valentine's, free in the prototype.
            Item("bloom_golden_egg_motion", Family.Bloom, AvatarTier.Free, 72, 0f),
            Item("twig_egg_detective_motion", Family.Twig, AvatarTier.Free, 72, 1.25f),
            Item("bloom_heart_princess_motion", Family.Bloom, AvatarTier.Free, 72, 2.5f),
            Item("sprig_heart_king_motion", Family.Sprig, AvatarTier.Free, 72, 3.75f),
            // The owner's second pair of that day, for Earth Day and March 8, in the turns between the first four's.
            Item("drop_earth_sprout_motion", Family.Drop, AvatarTier.Free, 72, 0.625f),
            Item("sprig_bouquet_motion", Family.Sprig, AvatarTier.Free, 72, 3.125f),
            Item("sprig_ladybug_watercolor", Family.Sprig, AvatarTier.Common),
            Item("bloom_ribbon_plush", Family.Bloom, AvatarTier.Common),
            Item("drop_sailor_sticker", Family.Drop, AvatarTier.Common),
            Item("twig_glasses_scarf_clay", Family.Twig, AvatarTier.Common),
            Item("sprig_dewdrop_papercut", Family.Sprig, AvatarTier.Rare),
            Item("sprig_flower_crown_3d", Family.Sprig, AvatarTier.Rare),
            Item("drop_bubble_shell_3d", Family.Drop, AvatarTier.Rare),
            Item("twig_autumn_wreath_3d", Family.Twig, AvatarTier.Rare),
            Item("bloom_pearl_tiara_3d", Family.Bloom, AvatarTier.Special),
            Item("bloom_jeweled_crown_magic", Family.Bloom, AvatarTier.Special),
        };

        /// <summary>The default avatar.</summary>
        public static AvatarItem Default => Get(DefaultId)!;

        /// <summary>The avatar of an id, or null for an unknown one (from newer content, or not an avatar).</summary>
        public static AvatarItem? Get(string? id)
        {
            if (id == null)
            {
                return null;
            }

            foreach (AvatarItem item in All)
            {
                if (string.Equals(item.Id, id, StringComparison.Ordinal))
                {
                    return item;
                }
            }

            return null;
        }

        /// <summary>The Remote Config price of a bought tier; null for the free one.</summary>
        public static IntKey? PriceKey(AvatarTier tier) => tier switch
        {
            AvatarTier.Common => RemoteConfigKeys.PriceAvatarCommon,
            AvatarTier.Rare => RemoteConfigKeys.PriceAvatarRare,
            AvatarTier.Special => RemoteConfigKeys.PriceAvatarSpecial,
            _ => null,
        };

        private static AvatarItem Item(string picture, Family family, AvatarTier tier, int motionFrames = 0, float motionPhase = 0f) => new AvatarItem(Prefix + picture, picture, family, tier, motionFrames, motionPhase);
    }
}
