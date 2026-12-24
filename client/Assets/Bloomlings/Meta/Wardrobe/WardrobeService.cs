using System;
using System.Collections.Generic;
using Bloomlings.Client.Services.Economy;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.Meta.Profile;

namespace Bloomlings.Client.Meta.Wardrobe
{
    /// <summary>What the profile shows on Home and on the player's own leaderboard row.</summary>
    public sealed record ProfileLook(CosmeticItem? Frame, CosmeticItem? Badge, CosmeticItem? Marker)
    {
        public static ProfileLook None { get; } = new ProfileLook(null, null, null);

        public CosmeticItem? Get(CosmeticKind kind) => kind switch
        {
            CosmeticKind.Frame => Frame,
            CosmeticKind.Badge => Badge,
            CosmeticKind.Marker => Marker,
            _ => null,
        };
    }

    /// <summary>
    /// The profile decorations (FR-063, T143): the profile shows one owned frame, badge and marker (by default the newest
    /// one of each that is not free), stored in the save's <c>cosmetics.equipped.profile</c> slots. Items with a price can
    /// be bought with Petals. Free items (<see cref="CosmeticItem.Free"/>: the five drawn frames, spec 005 FR-037 as
    /// amended 2026-10-06) are owned by every player without a save entry and are never the default one; achievement
    /// badges are owned once their achievement is reached. Presentation only: nothing here reaches the level rules.
    /// Engine-free.
    /// <para>
    /// The service kept its name from the 3D-hero Wardrobe, whose hero outfits (equipping, the outfit shelves, the
    /// <c>system.wardrobe</c> starter items and the <c>feature.wardrobe</c> switch) were removed from the game on
    /// 2026-12-09 (the owner; archived in <c>archive/wardrobe-3d/</c>). The heroes always show their stock look.
    /// </para>
    /// </summary>
    public sealed class WardrobeService
    {
        /// <summary>Saved in a profile slot when the player explicitly chooses to show no item of that kind.</summary>
        public const string HiddenProfileItemId = "profile.none";

        private readonly PlayerSave _save;
        private readonly CosmeticCatalog _catalog;
        private readonly Action _persist;
        private readonly EconomyService? _economy;

        /// <param name="economy">Pays for priced profile items; without it nothing can be bought.</param>
        public WardrobeService(PlayerSave save, CosmeticCatalog catalog, Action persist, EconomyService? economy = null)
        {
            _save = save;
            _catalog = catalog;
            _persist = persist;
            _economy = economy;
        }

        public event Action? Changed;

        /// <summary>An item was bought with Petals.</summary>
        public event Action<CosmeticItem>? Bought;

        public CosmeticCatalog Catalog => _catalog;

        /// <summary>Whether the player owns an item: a free one always, an achievement badge once reached, any other once the save holds it.</summary>
        public bool Owns(CosmeticItem item) => item.Free || _save.Cosmetics.Owned.Contains(item.Id)
            || (item.Id.StartsWith(CosmeticCatalog.AchievementBadgePrefix, StringComparison.Ordinal)
                && Achievements.Unlocked(_save, item.Id.Substring(CosmeticCatalog.AchievementBadgePrefix.Length)));

        /// <summary>
        /// Owned items: the listed ones in catalog order (the free ones among them), the reached achievement badges, then
        /// the generated level badges and markers by level (unknown ids, such as a removed hero outfit's, are skipped).
        /// </summary>
        public IReadOnlyList<CosmeticItem> Owned => ListOwned(achievements: true);

        /// <param name="achievements">
        /// Whether to list the achievement badges, which counts every achievement's facts: not for a frame of Home.
        /// </param>
        private List<CosmeticItem> ListOwned(bool achievements)
        {
            var owned = new List<CosmeticItem>();
            foreach (CosmeticItem item in _catalog.Items)
            {
                if (Owns(item))
                {
                    owned.Add(item);
                }
            }

            if (achievements)
            {
                foreach (AchievementState state in Achievements.Of(_save))
                {
                    if (state.Tier > 0 && _catalog.TryGet(state.Def.BadgeId, out CosmeticItem? badge))
                        owned.Add(badge!);
                }
            }

            var generated = new List<CosmeticItem>();
            foreach (string id in _save.Cosmetics.Owned)
            {
                CosmeticItem? item = CosmeticCatalog.Generated(id);
                if (item?.MilestoneLevel != null)
                {
                    generated.Add(item);
                }
            }

            generated.Sort((a, b) => a.MilestoneLevel!.Value != b.MilestoneLevel!.Value
                ? a.MilestoneLevel.Value.CompareTo(b.MilestoneLevel.Value)
                : a.Kind.CompareTo(b.Kind));
            owned.AddRange(generated);
            return owned;
        }

        /// <summary>Owned items of one kind, in <see cref="Owned"/> order.</summary>
        public IReadOnlyList<CosmeticItem> OwnedOf(CosmeticKind kind) => ListOwnedOf(kind, achievements: kind == CosmeticKind.Badge);

        private IReadOnlyList<CosmeticItem> ListOwnedOf(CosmeticKind kind, bool achievements)
        {
            var items = new List<CosmeticItem>();
            foreach (CosmeticItem item in ListOwned(achievements))
            {
                if (item.Kind == kind)
                {
                    items.Add(item);
                }
            }

            return items;
        }

        /// <summary>Listed items with a price that the player does not own yet, in catalog order.</summary>
        public IReadOnlyList<CosmeticItem> ForSale
        {
            get
            {
                var items = new List<CosmeticItem>();
                foreach (CosmeticItem item in _catalog.Items)
                {
                    if (item.ForSale && PriceOf(item) > 0 && !Owns(item))
                    {
                        items.Add(item);
                    }
                }

                return items;
            }
        }

        /// <summary>An item's price in Petals (Remote Config's when the economy has one).</summary>
        public int PriceOf(CosmeticItem item) => _economy?.ItemPrice(item.Id, item.Price) ?? item.Price;

        public bool IsBuyable(CosmeticItem item) => item.ForSale && PriceOf(item) > 0 && !Owns(item) && _economy != null;

        /// <summary>Buys a priced profile item with Petals; false when it cannot be bought or the Petals are short.</summary>
        public bool TryBuy(string itemId)
        {
            if (!_catalog.TryGet(itemId, out CosmeticItem? item) || !IsBuyable(item!) || _economy!.Petals < item!.Price)
            {
                return false;
            }

            // The item is added first, so the one save that the spend makes holds both.
            _save.Cosmetics.Owned.Add(item.Id);
            if (!_economy.TrySpend(item.Price))
            {
                _save.Cosmetics.Owned.Remove(item.Id);
                return false;
            }

            Changed?.Invoke();
            Bought?.Invoke(item);
            return true;
        }

        /// <summary>Shows an owned frame, badge or marker on the profile; false when it is not owned.</summary>
        public bool Show(string itemId)
        {
            if (!_catalog.TryGet(itemId, out CosmeticItem? item) || !Owns(item!))
            {
                return false;
            }

            _save.Cosmetics.Equipped[CosmeticsData.Slot(CosmeticsData.ProfileOwner, CosmeticCatalog.KindName(item!.Kind))] = itemId;
            _persist();
            Changed?.Invoke();
            return true;
        }

        /// <summary>Explicitly shows no frame, badge or marker on the profile and keeps that choice across restarts.</summary>
        public void HideProfile(CosmeticKind kind)
        {
            string slot = CosmeticsData.Slot(CosmeticsData.ProfileOwner, CosmeticCatalog.KindName(kind));
            if (_save.Cosmetics.Equipped.TryGetValue(slot, out string? current) && current == HiddenProfileItemId)
            {
                return;
            }

            _save.Cosmetics.Equipped[slot] = HiddenProfileItemId;
            _persist();
            Changed?.Invoke();
        }

        /// <summary>
        /// The profile item shown of one kind: the chosen one while owned, else the newest owned one that is neither free
        /// nor an achievement badge (those show only when chosen); for a frame then the first free one (the owner's standard
        /// orange frame since 2026-12-18, when his standard frames replaced the old free ones); null for none.
        /// </summary>
        public CosmeticItem? Shown(CosmeticKind kind)
        {
            string slot = CosmeticsData.Slot(CosmeticsData.ProfileOwner, CosmeticCatalog.KindName(kind));
            if (_save.Cosmetics.Equipped.TryGetValue(slot, out string? saved) && saved == HiddenProfileItemId)
            {
                return null;
            }

            if (_save.Cosmetics.Equipped.TryGetValue(slot, out string? id)
                && _catalog.TryGet(id, out CosmeticItem? item)
                && item!.Kind == kind
                && Owns(item))
            {
                return item;
            }

            // Every player owns the free items, so the default stays the newest earned or bought one (none at first). Home asks
            // on every frame, so the achievement badges are not even counted.
            IReadOnlyList<CosmeticItem> owned = ListOwnedOf(kind, achievements: false);
            for (int i = owned.Count - 1; i >= 0; i--)
            {
                if (!owned[i].Free && !owned[i].Id.StartsWith(CosmeticCatalog.AchievementBadgePrefix, StringComparison.Ordinal))
                {
                    return owned[i];
                }
            }

            if (kind == CosmeticKind.Frame)
            {
                foreach (CosmeticItem free in owned)
                {
                    if (free.Free)
                    {
                        return free;
                    }
                }
            }

            return null;
        }

        /// <summary>The profile decorations shown on Home and on the player's leaderboard row.</summary>
        public ProfileLook Profile => new ProfileLook(Shown(CosmeticKind.Frame), Shown(CosmeticKind.Badge), Shown(CosmeticKind.Marker));
    }
}
