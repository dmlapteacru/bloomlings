using System;
using System.IO;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Clock;
using Bloomlings.Client.Services.Economy;
using Bloomlings.Client.Services.Save;

namespace Bloomlings.Client.Tests
{
    /// <summary>A player's save as it lies on the disk, broken when told.</summary>
    internal sealed class EventDisk
    {
        public sealed class FixedClock : IClock
        {
            public DateTime UtcNow => new DateTime(2027, 3, 20, 9, 0, 0, DateTimeKind.Utc);

            public DateTime UtcToday => UtcNow.Date;
        }

        /// <summary>A server economy that answers nothing.</summary>
        public sealed class Server : IAuthoritativeEconomy
        {
            public string OwnerId => "owner";

            public bool IsOnline => true;

            public int Petals => 0;

            public string? UtcDay => null;

            public int DailyClaimed => 0;

            public bool CanClaimDaily => false;

            public int Charges(BoosterKind kind) => 0;

            public int Price(BoosterKind kind) => 0;

            public int ItemPrice(string id) => 0;

            public void Bind(PlayerSave save, Action persist)
            {
            }

            public bool TryTakeCharge(BoosterKind kind) => false;

            public bool RequestDaily(int step) => false;

            public bool RecordWin(string claimId, int level, string evidenceJson, bool challenge = false) => false;

            public void Synchronize()
            {
            }
        }

        private string _saved;

        public EventDisk(string player)
        {
            Save = PlayerSave.CreateNew(player, new DateTime(2027, 3, 19, 0, 0, 0, DateTimeKind.Utc));
            _saved = SaveSerializer.Write(Save);
            Open();
        }

        public PlayerSave Save { get; private set; }

        public EventRewards Rewards { get; private set; } = null!;

        public bool Broken { get; set; }

        public int Writes { get; private set; }

        private void Open()
        {
            Rewards = new EventRewards(Save, new EconomyService(Save, EconomyConfig.Bundled, Write), new FixedClock(), Write);
            Writes = 0;
        }

        private void Write()
        {
            if (Broken)
            {
                throw new IOException("disk full");
            }

            Writes++;
            _saved = SaveSerializer.Write(Save);
        }

        /// <summary>The app closed and opened again: what the disk holds.</summary>
        public void Relaunch()
        {
            Save = SaveSerializer.Read(_saved);
            Open();
        }
    }
}
