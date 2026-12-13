using System;
using System.Collections.Generic;
using Bloomlings.Client.Services.Save;
using Bloomlings.Core.Definitions;

namespace Bloomlings.Client.Services.Economy
{
    /// <summary>What a won level paid (FR-041, FR-047), for the Win screen.</summary>
    public sealed record LevelReward(int Petals, BoosterKind? DroppedBooster);

    /// <summary>
    /// Petals and booster charges (T119). Every change is saved at once through the persist callback, and the save's
    /// mutators keep "Petals and charges are never negative". Engine-free, so it runs in the .NET check:
    /// <list type="bullet">
    /// <item>a won level pays base, plus the clean-clear bonus without boosters, plus the Hard/Super Hard bonus (FR-041);</item>
    /// <item>the L3, L4 and L6 unlocks grant a charge once; Bloom Burst's guided demo is free but its unlock grants none;</item>
    /// <item>regular drops start at L20, repeat every <c>economy.drop.everyLevels</c> levels except on L50 milestones,
    /// and rotate through the first three unlocked boosters; Bloom Burst is reserved for milestone rewards and purchases;</item>
    /// <item>Petal purchases grant three charges of the first three boosters, or one Bloom Burst;</item>
    /// <item>milestones and rewarded ads grant through <see cref="Grant"/>.</item>
    /// </list>
    /// </summary>
    public sealed class EconomyService
    {
        /// <summary>The booster unlocks of the roadmap, in the fixed drop rotation order.</summary>
        public static readonly IReadOnlyList<(string UnlockId, BoosterKind Kind)> BoosterUnlocks = new[]
        {
            ("booster.extra_slot", BoosterKind.ExtraSlot),
            ("booster.shuffle", BoosterKind.Shuffle),
            ("booster.return", BoosterKind.Return),
            ("booster.bloom_burst", BoosterKind.BloomBurst),
        };

        private const string GrantedPrefix = "granted.";

        private readonly PlayerSave _save;
        private readonly Action _persist;
        private readonly IAuthoritativeEconomy? _authority;
        public bool IsAuthoritative => _authority != null;
        public IAuthoritativeEconomy? Authority => _authority;

        public EconomyService(PlayerSave save, EconomyConfig config, Action persist, IAuthoritativeEconomy? authority = null)
        {
            _authority = authority;
            _save = save ?? throw new ArgumentNullException(nameof(save));
            if (save.ServerEconomyOwnerId != null && (authority == null || authority.OwnerId != save.ServerEconomyOwnerId))
                throw new InvalidOperationException("This profile requires its authoritative economy adapter.");
            Config = config ?? throw new ArgumentNullException(nameof(config));
            _persist = persist ?? throw new ArgumentNullException(nameof(persist));
        }

        /// <summary>Raised after Petals or charges change (the booster bar and the Home header listen).</summary>
        public event Action? Changed;

        /// <summary>A charge taken for a use in a level (never a free guided demo, which takes none), before the save is
        /// written: the Daily Reward counts it (<c>BoosterUsage</c>).</summary>
        public event Action<BoosterKind>? ChargeTaken;

        /// <summary>A taken charge given back (<see cref="Refund"/>): its use is not counted.</summary>
        public event Action<BoosterKind>? ChargeRefunded;

        public EconomyConfig Config { get; set; }

        public int Petals => _authority?.Petals ?? _save.Wallet.Petals;

        /// <summary>Settings tester control; changes only the wallet, clamps safely and persists once.</summary>
        public void AdjustPetalsForTesting(int delta)
        {
            if (IsAuthoritative) return;
            int next = (int)Math.Max(0L, Math.Min(int.MaxValue, (long)Petals + delta));
            if (next == Petals) return;
            _save.Wallet.SetPetals(next);
            Save();
        }

        public int Charges(BoosterKind kind) => _authority?.Charges(kind) ?? _save.Boosters.Get(kind);

        public int Price(BoosterKind kind) => _authority?.Price(kind) ?? Config.Price(kind);

        public int ItemPrice(string id, int bundledPrice) => _authority?.ItemPrice(id) ?? bundledPrice;

        /// <summary>The number of charges in one Petal purchase of this booster.</summary>
        public static int PurchaseQuantity(BoosterKind kind) => kind == BoosterKind.BloomBurst ? 1 : 3;

        public bool IsUnlocked(BoosterKind kind)
        {
            foreach ((string id, BoosterKind k) in BoosterUnlocks)
            {
                if (k == kind)
                {
                    return _save.Unlocks.IsSet(id);
                }
            }

            return false;
        }

        /// <summary>Owned, or affordable with Petals: the booster can be used now (the Jam screen lists only these).</summary>
        public bool CanAfford(BoosterKind kind) => IsUnlocked(kind) && (Charges(kind) > 0 || Petals >= Price(kind));

        /// <summary>The Petals of a win (FR-041).</summary>
        public int WinPetals(DifficultyClass difficulty, int boostersUsed)
        {
            int petals = Config.PetalsBase;
            if (boostersUsed == 0)
            {
                petals += Config.CleanBonus;
            }

            petals += difficulty switch
            {
                DifficultyClass.Hard => Config.HardBonus,
                DifficultyClass.SuperHard => Config.SuperHardBonus,
                _ => 0,
            };
            return petals;
        }

        /// <summary>Pays a newly completed level: Petals and, on every Nth level, one booster charge.</summary>
        public LevelReward GrantLevelReward(int level, DifficultyClass difficulty, int boostersUsed)
        {
            if (IsAuthoritative) return new LevelReward(0, null);
            if (level < 1) throw new ArgumentOutOfRangeException(nameof(level));
            string claim = "reward.level." + level.ToString(System.Globalization.CultureInfo.InvariantCulture);
            if (_save.Unlocks.IsSet(claim)) return new LevelReward(0, null);
            // Claim and payout are part of the same persisted snapshot. A repeated completion callback
            // (including after restart) cannot pay this level twice.
            _save.Unlocks.Flags[claim] = true;
            int petals = WinPetals(difficulty, boostersUsed);
            _save.Wallet.AddPetals(petals);
            BoosterKind? drop = DropFor(level);
            if (drop.HasValue)
            {
                _save.Boosters.Add(drop.Value, 1);
            }

            Save();
            return new LevelReward(petals, drop);
        }

        /// <summary>The regular drop from L20 onward, except on L50 milestones, rotating only through the first three boosters.</summary>
        public BoosterKind? DropFor(int level)
        {
            if (level < 20 || level % 50 == 0 || (level - 20) % Config.DropEveryLevels != 0)
            {
                return null;
            }

            var unlocked = new List<BoosterKind>();
            foreach ((string _, BoosterKind kind) in BoosterUnlocks)
            {
                if (kind != BoosterKind.BloomBurst && IsUnlocked(kind))
                {
                    unlocked.Add(kind);
                }
            }

            if (unlocked.Count == 0)
            {
                return null;
            }

            int earlierDrops = 0;
            for (int scheduled = 20; scheduled < level; scheduled += Config.DropEveryLevels)
            {
                if (scheduled % 50 != 0)
                {
                    earlierDrops++;
                }
            }

            return unlocked[earlierDrops % unlocked.Count];
        }

        /// <summary>A basic booster unlock grants its free charge once; Bloom Burst's unlock grants none.</summary>
        public void OnUnlock(string unlockId)
        {
            if (IsAuthoritative) return;
            foreach ((string id, BoosterKind kind) in BoosterUnlocks)
            {
                if (id == unlockId && kind != BoosterKind.BloomBurst && !_save.Unlocks.IsSet(GrantedPrefix + id))
                {
                    _save.Boosters.Add(kind, Config.UnlockGrant);
                    _save.Unlocks.Flags[GrantedPrefix + id] = true;
                    Save();
                }
            }
        }

        /// <summary>Buys a three-charge pack, or one Bloom Burst, with Petals.</summary>
        public bool TryBuy(BoosterKind kind)
        {
            if (IsAuthoritative) return false;
            if (!IsUnlocked(kind) || !_save.Wallet.TrySpendPetals(Price(kind)))
            {
                return false;
            }

            _save.Boosters.Add(kind, PurchaseQuantity(kind));
            Save();
            return true;
        }

        /// <summary>Spends Petals on something else the Store sells (a cosmetic); false when they are short.</summary>
        public bool TrySpend(int petals)
        {
            if (IsAuthoritative) return false;
            if (petals <= 0 || !_save.Wallet.TrySpendPetals(petals))
            {
                return false;
            }

            Save();
            return true;
        }

        /// <summary>Takes a charge for one use, buying it first if needed; false when neither is possible.</summary>
        public bool TryTakeCharge(BoosterKind kind)
        {
            if (_authority != null)
            {
                bool taken = IsUnlocked(kind) && _authority.TryTakeCharge(kind);
                if (taken && ChargeTaken != null)
                {
                    ChargeTaken(kind);
                    _persist();
                }

                return taken;
            }

            if (!IsUnlocked(kind))
            {
                return false;
            }

            if (Charges(kind) == 0 && !TryBuy(kind))
            {
                return false;
            }

            bool used = _save.Boosters.TryUse(kind);
            if (used)
            {
                ChargeTaken?.Invoke(kind);
            }

            Save();
            return used;
        }

        /// <summary>Gives back a charge whose use the level refused (the charge was taken optimistically).</summary>
        public void Refund(BoosterKind kind)
        {
            ChargeRefunded?.Invoke(kind);
            if (IsAuthoritative)
            {
                _persist();
                return;
            }

            _save.Boosters.Add(kind, 1);
            Save();
        }

        /// <summary>Milestones, rewarded ads and purchases (FR-047).</summary>
        public void Grant(int petals, BoosterGrant? boosters)
        {
            if (IsAuthoritative) return;
            if (petals > 0)
            {
                _save.Wallet.AddPetals(petals);
            }

            if (boosters != null)
            {
                _save.Boosters.Add(BoosterKind.ExtraSlot, boosters.ExtraSlot);
                _save.Boosters.Add(BoosterKind.Shuffle, boosters.Shuffle);
                _save.Boosters.Add(BoosterKind.Return, boosters.Return);
                _save.Boosters.Add(BoosterKind.BloomBurst, boosters.BloomBurst);
            }

            Save();
        }

        private void Save()
        {
            _persist();
            Changed?.Invoke();
        }
    }
}
