using System;
using System.Globalization;
using System.IO;
using Bloomlings.Client.Services.Clock;
using Bloomlings.Client.Services.Economy;
using Bloomlings.Client.Services.Save;
using Bloomlings.Core.Definitions;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>What crediting an event's reward did.</summary>
    public enum EventCredit
    {
        /// <summary>Credited now, its ledger entry and what it gives saved in one write.</summary>
        Credited,

        /// <summary>Credited before under the same key: nothing added again (the save written again, for a retry after a failed write).</summary>
        Already,

        /// <summary>Not paid here: the server economy is authoritative (it pays no event rewards yet); nothing changed.</summary>
        Unavailable,
    }

    /// <summary>
    /// An event's reward credited exactly once (the owner's Makeover_Finale.md of 2026-12-18: "on Collect use a unique key of the
    /// player, the event's launch and the reward; save the credit and the COMPLETED mark atomically; on a failure allow a retry with
    /// the same key"). The key is recorded in the save's grant ledger (<see cref="PurchasesData"/>, idempotent by id, research R13)
    /// together with the coins, the booster charges, the avatar and the frame it gives, in one save write (<see cref="SaveService"/> writes
    /// atomically), so that entry is the reward's completed mark: a repeated tap, a retry or a restart finds it and adds nothing.
    /// When the write fails the save in memory already holds the reward once; a retry with the same key writes it again.
    /// </summary>
    public sealed class EventRewards
    {
        private readonly PlayerSave _save;
        private readonly EconomyService _economy;
        private readonly IClock _clock;
        private readonly Action _persist;

        public EventRewards(PlayerSave save, EconomyService economy, IClock clock, Action persist)
        {
            _save = save;
            _economy = economy;
            _clock = clock;
            _persist = persist;
        }

        /// <summary>Whether the reward under <paramref name="key"/> was credited.</summary>
        public bool Credited(string key) => _save.Purchases.Contains(key);

        /// <summary>
        /// Credits the reward <paramref name="rewardId"/> under <paramref name="key"/> once: <paramref name="coins"/>,
        /// <paramref name="boosters"/>, <paramref name="avatar"/> and <paramref name="frame"/> (owned and shown on the profile), with the
        /// ledger entry, in one save write. A write that throws leaves the reward credited once in memory and the exception to the caller.
        /// </summary>
        public EventCredit Credit(string key, string rewardId, int coins, BoosterGrant? boosters, string? avatar, string? frame = null)
        {
            if (_economy.IsAuthoritative)
            {
                return EventCredit.Unavailable;
            }

            if (Credited(key))
            {
                _persist();
                return EventCredit.Already;
            }

            _save.Purchases.TryAdd(new LedgerEntry(key, rewardId, PlayerSave.FormatTime(_clock.UtcNow), Math.Max(0, coins), boosters));
            if (coins > 0)
            {
                _save.Wallet.AddPetals(coins);
            }

            if (boosters != null)
            {
                _save.Boosters.Add(BoosterKind.ExtraSlot, boosters.ExtraSlot);
                _save.Boosters.Add(BoosterKind.Shuffle, boosters.Shuffle);
                _save.Boosters.Add(BoosterKind.Return, boosters.Return);
                _save.Boosters.Add(BoosterKind.BloomBurst, boosters.BloomBurst);
            }

            if (avatar != null)
            {
                _save.Cosmetics.Owned.Add(avatar);
                _save.Cosmetics.Equipped[CosmeticsData.Slot(CosmeticsData.ProfileOwner, CosmeticsData.AvatarKind)] = avatar;
            }

            if (frame != null)
            {
                _save.Cosmetics.Owned.Add(frame);
                _save.Cosmetics.Equipped[CosmeticsData.Slot(CosmeticsData.ProfileOwner, CosmeticsData.FrameKind)] = frame;
            }

            _persist();
            return EventCredit.Credited;
        }

        /// <summary>
        /// The coins of a won level of the event <paramref name="eventId"/> (its launch), 1-based: what a main level of its class pays
        /// (<see cref="EconomyService.WinPetals"/>, the clean win's bonus without <paramref name="boostersUsed"/> too), once a level and
        /// <paramref name="run"/> (the owner's word of 2026-12-27: coins for every level won in an event too, by its difficulty). A run is the
        /// prototype's start over, so the events can be played through again with their coins; a released event has one. A save that
        /// cannot be written now holds the coins in memory, and the next write takes them along.
        /// </summary>
        public LevelReward CreditLevel(string eventId, int level, string player, int run, DifficultyClass difficulty, int boostersUsed)
        {
            string id = "event." + eventId + ".level" + level.ToString(CultureInfo.InvariantCulture);
            string key = id + ":" + player + (run > 1 ? ":run" + run.ToString(CultureInfo.InvariantCulture) : string.Empty);
            if (_economy.IsAuthoritative || Credited(key))
            {
                return new LevelReward(0, null);
            }

            int coins = _economy.WinPetals(difficulty, boostersUsed);
            TryCredit(key, id, coins, null);
            return new LevelReward(coins, null);
        }

        /// <summary>
        /// <see cref="Credit"/>, or null when the save could not be written: the reward is then held once in memory, and a retry with the same
        /// key writes it (<see cref="EventCredit.Already"/>) or, after a restart without it on the disk, credits it.
        /// </summary>
        public EventCredit? TryCredit(string key, string rewardId, int coins, BoosterGrant? boosters, string? avatar = null, string? frame = null)
        {
            try
            {
                return Credit(key, rewardId, coins, boosters, avatar, frame);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is InvalidDataException)
            {
                return null;
            }
        }
    }
}
