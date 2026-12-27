using System;
using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>
    /// Pays an event's rewards through the save's ledger (<see cref="EventRewards"/>), each once under its key, and remembers which are held in memory
    /// only because the save could not be written: those never count as paid and are written again by the next call with the same key, so nothing is
    /// lost and nothing is paid twice. Shared by the trail events (<see cref="TrailRewards"/>) and the bingo (<see cref="BingoRewards"/>).
    /// </summary>
    public sealed class EventPayer
    {
        /// <summary>The keys credited in memory whose save was not written.</summary>
        private readonly HashSet<string> _unwritten = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>Whether the reward under <paramref name="key"/> is in the written save.</summary>
        public bool Paid(string key, EventRewards rewards) => rewards.Credited(key) && !_unwritten.Contains(key);

        /// <summary>Whether the reward under <paramref name="key"/> is in memory only, the disk having refused it.</summary>
        public bool Pending(string key) => _unwritten.Contains(key);

        /// <summary>
        /// Credits what <paramref name="chest"/> holds, its frame and <paramref name="avatar"/> among it, in one save write; null when it could not be
        /// written (call it again later with the same key).
        /// </summary>
        public EventCredit? Credit(string key, string rewardId, MakeoverChest chest, string? avatar, EventRewards rewards)
        {
            EventCredit? credit = rewards.TryCredit(key, rewardId, chest.Coins, chest.Boosters, avatar, chest.Frame);
            if (credit == null)
            {
                _unwritten.Add(key);
            }
            else
            {
                _unwritten.Remove(key);
            }

            return credit;
        }
    }
}
