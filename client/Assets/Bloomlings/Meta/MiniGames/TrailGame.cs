using System;
using System.Collections.Generic;
using System.Globalization;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>
    /// A trail of levels cut into its stops (the owner's word of 2026-12-15 on Heart Week: "we divide the number of levels by the
    /// checkpoints"): the event's levels played one after another, the stops reached at even shares of them (the k-th of n stops after
    /// round(k · levels / n) wins, half away from zero), the last stop, the grand one, after the last level. Engine-free.
    /// </summary>
    public sealed class TrailCut
    {
        private readonly int[] _bounds;

        /// <summary>A trail of <paramref name="levels"/> levels and <paramref name="stops"/> stops (at least one level a stop).</summary>
        public TrailCut(int levels, int stops)
        {
            if (stops < 1)
            {
                throw new ArgumentException("A trail needs a stop.", nameof(stops));
            }

            if (levels < stops)
            {
                throw new ArgumentException("A trail needs at least one level a stop.", nameof(levels));
            }

            Levels = levels;
            Stops = stops;
            _bounds = new int[stops];
            for (int k = 0; k < stops; k++)
            {
                _bounds[k] = (int)Math.Round((k + 1) * (double)levels / stops, MidpointRounding.AwayFromZero);
            }
        }

        public int Levels { get; }

        public int Stops { get; }

        /// <summary>The wins that reach stop <paramref name="stop"/> (0-based).</summary>
        public int Bound(int stop) => _bounds[Math.Max(0, Math.Min(Stops - 1, stop))];

        /// <summary>The stops reached after <paramref name="wins"/> wins.</summary>
        public int Reached(int wins)
        {
            int reached = 0;
            while (reached < Stops && _bounds[reached] <= wins)
            {
                reached++;
            }

            return reached;
        }

        /// <summary>The next stop on the road after <paramref name="wins"/> wins (0-based; the last once every stop is reached).</summary>
        public int Next(int wins) => Math.Min(Stops - 1, Reached(wins));

        /// <summary>The wins toward the next stop and the wins it takes (the last stop's when every stop is reached).</summary>
        public (int Done, int Need) Toward(int wins)
        {
            int next = Next(wins);
            int start = next == 0 ? 0 : _bounds[next - 1];
            int need = _bounds[next] - start;
            return (Math.Max(0, Math.Min(need, wins - start)), need);
        }

        /// <summary>How far along: the stops reached plus the share of the way to the next (a checkpoint track's progress).</summary>
        public float Progress(int wins)
        {
            int reached = Reached(wins);
            if (reached >= Stops)
            {
                return Stops;
            }

            (int done, int need) = Toward(wins);
            return reached + (need > 0 ? done / (float)need : 0f);
        }

        /// <summary>The level the Level button plays after <paramref name="wins"/> wins (1-based; the last once all are won).</summary>
        public int NextLevel(int wins) => Math.Max(1, Math.Min(Levels, wins + 1));

        /// <summary>Whether every level is won.</summary>
        public bool Done(int wins) => wins >= Levels;
    }

    /// <summary>
    /// An event's window in local days (<see cref="Ends"/> excluded) and what its timers show: the window's end inside it, else the
    /// playtest's stand-in, the next Monday's start (at least a day away), so a timer counts before the calendar.
    /// </summary>
    public sealed class TrailWindow
    {
        public TrailWindow(DateTime starts, DateTime ends)
        {
            if (ends <= starts)
            {
                throw new ArgumentException("A window ends after it starts.", nameof(ends));
            }

            Starts = starts;
            Ends = ends;
        }

        public DateTime Starts { get; }

        /// <summary>The first moment after the window (its last day's midnight).</summary>
        public DateTime Ends { get; }

        /// <summary>When the window closes as a timer shows it at <paramref name="localNow"/>.</summary>
        public DateTime EndsAt(DateTime localNow)
        {
            if (localNow >= Starts && localNow < Ends)
            {
                return Ends;
            }

            DateTime day = localNow.Date.AddDays(1);
            while (day.DayOfWeek != DayOfWeek.Monday || (day - localNow).TotalDays < 1d)
            {
                day = day.AddDays(1);
            }

            return day;
        }
    }

    /// <summary>
    /// A trail event's plan (Heart Week's and Egg Trail's in <see cref="TrailPlans"/>): its launch, what each stop holds (the last the
    /// grand one, perhaps with avatars to pick one of and a profile frame), whether the grand one waits for the player's tap and Collect
    /// or is paid when it is reached as the others, and its window.
    /// </summary>
    public sealed class TrailPlan
    {
        /// <param name="eventId">The event's launch (<c>heart_week_2027</c>), part of every stop's reward id and key.</param>
        /// <param name="chests">What each stop holds, in order, the grand one last.</param>
        /// <param name="grandWaits">Whether the grand stop waits, opened by a tap and collected; else it is paid when it is reached.</param>
        /// <param name="window">The event's days.</param>
        public TrailPlan(string eventId, IReadOnlyList<MakeoverChest> chests, bool grandWaits, TrailWindow window)
        {
            if (string.IsNullOrEmpty(eventId) || eventId.IndexOf(':') >= 0)
            {
                throw new ArgumentException("An event's launch names its rewards.", nameof(eventId));
            }

            if (chests.Count == 0)
            {
                throw new ArgumentException("A trail needs a stop.", nameof(chests));
            }

            EventId = eventId;
            Chests = chests;
            GrandWaits = grandWaits;
            Window = window;
            _rewardIds = new string[chests.Count];
            for (int k = 0; k < chests.Count; k++)
            {
                _rewardIds[k] = "event." + eventId + (k == chests.Count - 1 ? ".grand" : ".stop" + (k + 1).ToString(CultureInfo.InvariantCulture));
            }
        }

        private readonly string[] _rewardIds;

        public string EventId { get; }

        /// <summary>What each stop holds, the grand one last.</summary>
        public IReadOnlyList<MakeoverChest> Chests { get; }

        public int Stops => Chests.Count;

        /// <summary>The last stop's index.</summary>
        public int GrandStop => Chests.Count - 1;

        public MakeoverChest Grand => Chests[Chests.Count - 1];

        public bool GrandWaits { get; }

        public TrailWindow Window { get; }

        /// <summary>
        /// Stop <paramref name="stop"/>'s reward, the product id of its ledger entry (<see cref="EventRewards"/>): <c>event.&lt;launch&gt;.stop3</c>
        /// (1-based), the grand one's <c>event.&lt;launch&gt;.grand</c>, as a makeover's (<see cref="MakeoverPlan.GrandReward"/>), so the event
        /// memories find it.
        /// </summary>
        public string RewardId(int stop) => _rewardIds[stop];

        /// <summary>The grand stop's reward.</summary>
        public string GrandReward => RewardId(GrandStop);

        /// <summary>Stop <paramref name="stop"/>'s reward key: the launch, the stop and the player; a start over keeps it, so a launch pays each stop once.</summary>
        public string RewardKey(int stop, string playerId) => RewardId(stop) + ":" + playerId;
    }

    /// <summary>
    /// A trail event's state: the levels won in order, how many of them the page has shown, and, with a grand stop that waits
    /// (<see cref="TrailPlan.GrandWaits"/>), the right to it with its contents from the last win on, opened by a tap and completed by Collect.
    /// It belongs to one player: a file of another profile's is never taken over (<see cref="For"/>), or a new profile would be paid every
    /// stop again. Saved as lines (<see cref="Format"/>, <see cref="Parse"/>). Engine-free.
    /// </summary>
    public sealed class TrailGame
    {
        public TrailGame(TrailPlan plan, int levels, string player)
        {
            Plan = plan;
            Cut = new TrailCut(levels, plan.Stops);
            Player = player;
        }

        public TrailPlan Plan { get; }

        public TrailCut Cut { get; }

        /// <summary>The player it belongs to (the save's local id).</summary>
        public string Player { get; }

        /// <summary>The prototype's start overs so far, plus one.</summary>
        public int Run { get; private set; } = 1;

        /// <summary>The levels won, in order.</summary>
        public int Wins { get; private set; }

        /// <summary>The wins the page has shown.</summary>
        public int Seen { get; private set; }

        /// <summary>Whether a win waits to be shown.</summary>
        public bool Unseen => Seen < Wins;

        /// <summary>The stops reached.</summary>
        public int Reached => Cut.Reached(Wins);

        /// <summary>Whether every level is won.</summary>
        public bool Done => Cut.Done(Wins);

        /// <summary>The waiting grand stop's state (<see cref="MakeoverFinale.None"/> until the last win, and always without <see cref="TrailPlan.GrandWaits"/>).</summary>
        public MakeoverFinale Finale { get; private set; }

        /// <summary>What the grand stop holds, kept from the last win on (a later change of the plan does not change it), or null.</summary>
        public MakeoverChest? Chest { get; private set; }

        /// <summary>The avatar picked from it, or null.</summary>
        public string? Avatar { get; private set; }

        /// <summary>Whether the grand stop's reward is the player's and not collected yet.</summary>
        public bool GrandWaiting => Finale == MakeoverFinale.Closed || Finale == MakeoverFinale.Opened;

        /// <summary>The state for <paramref name="player"/>: this one when it is theirs, else a fresh one.</summary>
        public TrailGame For(string player) => Player == player ? this : new TrailGame(Plan, Cut.Levels, player);

        /// <summary>
        /// Level <paramref name="index"/> won (1-based): counted once, when it is the next one. The last one gives the right to a grand stop
        /// that waits.
        /// </summary>
        public bool Won(int index)
        {
            if (index != Wins + 1 || Done)
            {
                return false;
            }

            Wins++;
            GiveGrand();
            return true;
        }

        /// <summary>One more win (the page's test button).</summary>
        public bool AddWin() => Won(Wins + 1);

        /// <summary>The page has shown every win.</summary>
        public void MarkSeen() => Seen = Wins;

        private void GiveGrand()
        {
            if (Done && Plan.GrandWaits && Finale == MakeoverFinale.None)
            {
                Finale = MakeoverFinale.Closed;
                Chest = Plan.Grand;
            }
        }

        /// <summary>
        /// A tap on the waiting grand stop: open from now on. It stood there to be tapped, so its last win was shown: a restart finds it open at once
        /// and does not play that win again under it.
        /// </summary>
        public bool Open()
        {
            if (Finale != MakeoverFinale.Closed)
            {
                return false;
            }

            Finale = MakeoverFinale.Opened;
            MarkSeen();
            return true;
        }

        /// <summary>Picks <paramref name="avatar"/> from the open grand stop's (another until Collect).</summary>
        public bool ChooseAvatar(string avatar)
        {
            if (Finale != MakeoverFinale.Opened || Chest == null || !Holds(Chest, avatar))
            {
                return false;
            }

            Avatar = avatar;
            return true;
        }

        private static bool Holds(MakeoverChest chest, string avatar)
        {
            for (int i = 0; i < chest.Avatars.Count; i++)
            {
                if (chest.Avatars[i] == avatar)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Whether Collect may take the grand stop: open, an avatar picked where there are some.</summary>
        public bool CanCollect => Finale == MakeoverFinale.Opened && Chest != null && (Chest.Avatars.Count == 0 || Avatar != null);

        /// <summary>The grand stop's rewards given.</summary>
        public bool Complete()
        {
            if (!CanCollect)
            {
                return false;
            }

            Finale = MakeoverFinale.Completed;
            return true;
        }

        /// <summary>
        /// The open grand stop's reward found credited under its key (Collect's save was written, this state was not): completed. One still
        /// closed is a new run's after a start over: it is opened again and pays nothing again.
        /// </summary>
        public bool CompleteCredited()
        {
            if (Finale != MakeoverFinale.Opened)
            {
                return false;
            }

            Finale = MakeoverFinale.Completed;
            return true;
        }

        /// <summary>
        /// The prototype's start over: the trail from its first level, the next run. Refused while the grand stop waits (its right would be
        /// lost); the reward keys stay the launch's, so nothing is ever paid twice.
        /// </summary>
        public bool Restart()
        {
            if (GrandWaiting)
            {
                return false;
            }

            Run++;
            Wins = 0;
            Seen = 0;
            Finale = MakeoverFinale.None;
            Chest = null;
            Avatar = null;
            return true;
        }

        private const string PlayerKey = "player=", RunKey = "run=", WinsKey = "wins=", SeenKey = "seen=", FinaleKey = "finale=", ChestKey = "chest=", AvatarKey = "avatar=";

        /// <summary>The state as lines: <c>seen=</c> only while a win waits to be shown, the grand stop's only once it is the player's.</summary>
        public string[] Format()
        {
            var lines = new List<string>
            {
                PlayerKey + Player,
                RunKey + Run.ToString(CultureInfo.InvariantCulture),
                WinsKey + Wins.ToString(CultureInfo.InvariantCulture),
            };
            if (Unseen)
            {
                lines.Add(SeenKey + Seen.ToString(CultureInfo.InvariantCulture));
            }

            if (Finale != MakeoverFinale.None)
            {
                lines.Add(FinaleKey + (Finale == MakeoverFinale.Closed ? "closed" : Finale == MakeoverFinale.Opened ? "opened" : "completed"));
                if (Chest != null)
                {
                    lines.Add(ChestKey + Chest.Format());
                }

                if (Avatar != null)
                {
                    lines.Add(AvatarKey + Avatar);
                }
            }

            return lines.ToArray();
        }

        /// <summary>
        /// The state written as <paramref name="lines"/>, or null when they hold none (no readable <c>wins=</c>: then the backup is read). Wins
        /// past the event's levels are cut to them; a grand stop that waits is the player's whenever every level is won, also when its line
        /// is lost.
        /// </summary>
        public static TrailGame? Parse(TrailPlan plan, int levels, IReadOnlyList<string>? lines)
        {
            if (lines == null)
            {
                return null;
            }

            string player = string.Empty;
            int run = 1, wins = -1, seen = -1;
            string? finale = null, avatar = null;
            MakeoverChest? chest = null;
            foreach (string raw in lines)
            {
                string line = raw.Trim();
                if (Value(line, PlayerKey) is string id)
                {
                    player = id;
                }
                else if (Value(line, RunKey) is string runs)
                {
                    run = Number(runs) is int n && n > 0 ? n : 1;
                }
                else if (Value(line, WinsKey) is string won)
                {
                    wins = Number(won) ?? -1;
                }
                else if (Value(line, SeenKey) is string shown)
                {
                    seen = Number(shown) ?? -1;
                }
                else if (Value(line, FinaleKey) is string state)
                {
                    finale = state;
                }
                else if (Value(line, ChestKey) is string contents)
                {
                    chest = MakeoverChest.Parse(contents);
                }
                else if (Value(line, AvatarKey) is string picked)
                {
                    avatar = picked;
                }
            }

            if (wins < 0)
            {
                return null;
            }

            var game = new TrailGame(plan, levels, player) { Run = run, Wins = Math.Min(levels, wins) };
            game.Seen = seen < 0 ? game.Wins : Math.Min(game.Wins, seen);
            if (game.Done && plan.GrandWaits)
            {
                game.Finale = finale == "opened" ? MakeoverFinale.Opened : finale == "completed" ? MakeoverFinale.Completed : MakeoverFinale.Closed;
                game.Chest = chest ?? plan.Grand;
                game.Avatar = game.Finale != MakeoverFinale.Closed && avatar != null && Holds(game.Chest, avatar) ? avatar : null;
                if (game.Finale != MakeoverFinale.Closed)
                {
                    // It is opened only after its win was shown (Open), whatever the lines say.
                    game.MarkSeen();
                }
            }

            return game;
        }

        private static string? Value(string line, string key) => line.StartsWith(key, StringComparison.Ordinal) ? line.Substring(key.Length).Trim() : null;

        private static int? Number(string text) =>
            int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int n) ? n : (int?)null;
    }
}
