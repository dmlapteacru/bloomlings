using System;
using System.Collections.Generic;
using System.Globalization;

namespace Bloomlings.Client.Meta.Lives
{
    /// <summary>
    /// The player's lives (the owner's word of 2026-12-20: "we bring in lives: 5 by default, each comes back in 25 minutes; a life is
    /// lost when the player leaves a round himself in its middle, not finished; a lost round costs none"). The count, and when the
    /// next life started to come back; each life comes back <see cref="RegenMinutes"/> after the one before, up to <see cref="Max"/>.
    /// The state is a couple of lines of text (<see cref="Format"/>, <see cref="Parse"/>). Engine-free; time is the caller's (UTC).
    /// </summary>
    public sealed class Lives
    {
        /// <summary>The lives a player has at most, and starts with.</summary>
        public const int Max = 5;

        /// <summary>The minutes a life takes to come back.</summary>
        public const int RegenMinutes = 25;

        /// <summary>The time a life takes to come back.</summary>
        public static readonly TimeSpan Regen = TimeSpan.FromMinutes(RegenMinutes);

        private int _count = Max;
        private long _regenFromTicks;

        /// <summary>The lives at <paramref name="utc"/> (the ones come back since counted in).</summary>
        public int Count(DateTime utc)
        {
            Refresh(utc);
            return _count;
        }

        /// <summary>Whether every life is there at <paramref name="utc"/>.</summary>
        public bool Full(DateTime utc) => Count(utc) >= Max;

        /// <summary>The time until the next life comes back at <paramref name="utc"/>, or null when every life is there.</summary>
        public TimeSpan? NextIn(DateTime utc)
        {
            Refresh(utc);
            if (_count >= Max)
            {
                return null;
            }

            long left = _regenFromTicks + Regen.Ticks - utc.Ticks;
            return TimeSpan.FromTicks(Math.Max(0L, Math.Min(Regen.Ticks, left)));
        }

        /// <summary>Spends a life at <paramref name="utc"/> (a round left in its middle); false with none left. The first one spent from full starts the clock.</summary>
        public bool Spend(DateTime utc)
        {
            Refresh(utc);
            if (_count <= 0)
            {
                return false;
            }

            if (_count >= Max)
            {
                _regenFromTicks = utc.Ticks;
            }

            _count--;
            return true;
        }

        /// <summary>Gives every life back (the prototype's test).</summary>
        public void Refill()
        {
            _count = Max;
            _regenFromTicks = 0L;
        }

        /// <summary>Sets the lives (the preview's and the tests' state): <paramref name="count"/> of them, the next coming back from <paramref name="regenFromUtc"/>.</summary>
        public void Set(int count, DateTime regenFromUtc)
        {
            _count = Math.Max(0, Math.Min(Max, count));
            _regenFromTicks = _count >= Max ? 0L : regenFromUtc.Ticks;
        }

        /// <summary>The state as lines of text.</summary>
        public IReadOnlyList<string> Format() => new[]
        {
            "lives=" + _count.ToString(CultureInfo.InvariantCulture),
            "from=" + _regenFromTicks.ToString(CultureInfo.InvariantCulture),
        };

        /// <summary>A state from its lines (every life there when they hold none).</summary>
        public static Lives Parse(IEnumerable<string> lines)
        {
            var lives = new Lives();
            foreach (string line in lines)
            {
                int eq = line.IndexOf('=');
                if (eq <= 0)
                {
                    continue;
                }

                string key = line.Substring(0, eq).Trim(), value = line.Substring(eq + 1).Trim();
                if (key == "lives" && int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n))
                {
                    lives._count = Math.Max(0, Math.Min(Max, n));
                }
                else if (key == "from" && long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out long t))
                {
                    lives._regenFromTicks = Math.Max(0L, t);
                }
            }

            return lives;
        }

        /// <summary>The time left as the header shows it: "m:ss" under an hour.</summary>
        public static string Clock(TimeSpan left)
        {
            int s = (int)Math.Max(0d, Math.Ceiling(left.TotalSeconds));
            return (s / 60).ToString(CultureInfo.InvariantCulture) + ":" + (s % 60).ToString("00", CultureInfo.InvariantCulture);
        }

        /// <summary>Counts in the lives come back by <paramref name="utc"/>.</summary>
        private void Refresh(DateTime utc)
        {
            if (_count >= Max)
            {
                return;
            }

            long elapsed = utc.Ticks - _regenFromTicks;
            if (elapsed < 0L)
            {
                // The clock went back: the next life counts from now.
                _regenFromTicks = utc.Ticks;
                return;
            }

            long back = elapsed / Regen.Ticks;
            if (back <= 0)
            {
                return;
            }

            _count = (int)Math.Min(Max, _count + back);
            _regenFromTicks = _count >= Max ? 0L : _regenFromTicks + (back * Regen.Ticks);
        }
    }
}
