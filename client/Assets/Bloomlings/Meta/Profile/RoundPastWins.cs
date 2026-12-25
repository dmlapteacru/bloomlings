using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Bloomlings.Client.Services.Save;
using Bloomlings.Content.Rounds;

namespace Bloomlings.Client.Meta.Profile
{
    /// <summary>
    /// Fills in the achievements of the wins made before they were recorded (<see cref="RoundAchievements.Backfill"/>) without
    /// holding the game: the pack of 250 levels takes 0.1 to 0.3 s to read on a desktop and longer on a phone, so it is read on
    /// a background task (<see cref="Start"/>) and its facts are written into the save on the UI thread, by the frame that finds
    /// them ready (<see cref="Tick"/>). Missing or broken content fills in nothing and is asked again at the next launch; so is
    /// what a full phone could not save.
    /// Engine-free.
    /// </summary>
    public sealed class RoundPastWins
    {
        private readonly PlayerSave _save;
        private readonly IRoundLevelSource? _levels;
        private readonly Action _persist;
        private Task<IReadOnlyList<RoundLevelFacts>>? _reading;

        /// <param name="levels">The build's round levels; null: a host without them, where nothing is filled in.</param>
        public RoundPastWins(PlayerSave save, IRoundLevelSource? levels, Action persist)
        {
            _save = save;
            _levels = levels;
            _persist = persist;
        }

        /// <summary>Whether past wins are being read now.</summary>
        public bool Reading => _reading != null;

        /// <summary>Reads the past wins not on record yet; does nothing when every win is, or while a reading runs.</summary>
        public void Start()
        {
            if (_reading != null || _levels == null)
            {
                return;
            }

            (int From, int To)? missing = RoundAchievements.Missing(_save, _levels.LevelCount);
            if (missing == null)
            {
                return;
            }

            IRoundLevelSource levels = _levels;
            (int from, int to) = missing.Value;
            _reading = Task.Run<IReadOnlyList<RoundLevelFacts>>(() =>
            {
                try
                {
                    return RoundAchievements.Read(levels, from, to);
                }
                catch (Exception)
                {
                    return Array.Empty<RoundLevelFacts>();
                }
            });
        }

        /// <summary>
        /// Called every frame on the UI thread: writes the facts of a finished reading into the save. True when it added any.
        /// </summary>
        /// <param name="wait">Waits for a reading in progress: for a host with no frame to hold (still pictures, checks).</param>
        public bool Tick(bool wait = false)
        {
            if (_reading == null || (!wait && !_reading.IsCompleted))
            {
                return false;
            }

            IReadOnlyList<RoundLevelFacts> past = _reading.GetAwaiter().GetResult();
            _reading = null;
            if (!RoundAchievements.Backfill(_save, past))
            {
                return false;
            }

            try
            {
                _persist();
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                // Nobody tapped anything: a phone that cannot write now must still open the game. The facts are in the save in
                // memory and go out with its next write; without one, the next launch fills them in again.
            }

            // The progress may have moved on meanwhile (a tester's jump).
            Start();
            return true;
        }
    }
}
