using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Client.Services.Save;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>What Sprig and Drop still need for their film, in the order they get it (the owner's video of 2026-12-29).</summary>
    public enum MovieThing
    {
        Popcorn,
        Drinks,
        Reel,
        Tickets,
    }

    /// <summary>
    /// Movie Night, the other challenge event (the owner's word of 2026-12-29), engine-free: a list of challenges for each of the four things, all of
    /// which must be done; they count side by side. A done one is claimed and marked; with the last one claimed its thing is there
    /// (<see cref="Claim"/>) and the next list comes. The tickets are the last thing: the film begins and the chest opens.
    /// </summary>
    public sealed class MovieNightGame
    {
        /// <summary>The things, and the challenges for each.</summary>
        public const int Things = 4, PerThing = 4;

        /// <summary>What the chest holds (the prototype's test data).</summary>
        public static readonly MakeoverChest Chest = new MakeoverChest(400, new BoosterGrant(1, 1, 1, 1), Array.Empty<string>());

        private readonly ChallengeTask[] _tasks = new ChallengeTask[PerThing];
        private readonly int[] _progress = new int[PerThing];
        private readonly bool[] _claimed = new bool[PerThing];

        public MovieNightGame(string run, long startUtcTicks)
        {
            Run = run;
            StartUtcTicks = startUtcTicks;
            Deal(Array.Empty<ChallengeKind>());
        }

        public string Run { get; }

        public long StartUtcTicks { get; }

        /// <summary>How many of the things are there.</summary>
        public int Got { get; private set; }

        public bool Finished => Got >= Things;

        public IReadOnlyList<ChallengeTask> Tasks => _tasks;

        public int Progress(int i) => _progress[i];

        public bool Claimed(int i) => _claimed[i];

        /// <summary>Challenge <paramref name="i"/> is done and waits for its Claim.</summary>
        public bool Ready(int i) => !Finished && !_claimed[i] && _progress[i] >= _tasks[i].Target;

        /// <summary>How many of the list are claimed.</summary>
        public int ClaimedCount
        {
            get
            {
                int n = 0;
                foreach (bool c in _claimed)
                {
                    n += c ? 1 : 0;
                }

                return n;
            }
        }

        /// <summary>Whether one of the list waits for its Claim.</summary>
        public bool AnyReady
        {
            get
            {
                for (int i = 0; i < PerThing; i++)
                {
                    if (Ready(i))
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary><paramref name="amount"/> more of <paramref name="kind"/> was done: counted for every challenge of the list that counts it. Whether one changed.</summary>
        public bool Count(ChallengeKind kind, int amount)
        {
            bool changed = false;
            for (int i = 0; i < PerThing && !Finished && amount > 0; i++)
            {
                if (_tasks[i].Kind == kind && _progress[i] < _tasks[i].Target)
                {
                    _progress[i] = (int)Math.Min(_tasks[i].Target, (long)_progress[i] + amount);
                    changed = true;
                }
            }

            return changed;
        }

        /// <summary>
        /// Claims the done challenge <paramref name="i"/>. Null when it is not to be claimed; else the thing this last one of the list brought, or
        /// −1 while the list goes on. With a thing the next list is dealt at once.
        /// </summary>
        public int? Claim(int i)
        {
            if (i < 0 || i >= PerThing || !Ready(i))
            {
                return null;
            }

            _claimed[i] = true;
            if (ClaimedCount < PerThing)
            {
                return -1;
            }

            int thing = Got++;
            if (!Finished)
            {
                Deal(Array.ConvertAll(_tasks, t => t.Kind));
            }

            return thing;
        }

        private void Deal(IReadOnlyCollection<ChallengeKind> before)
        {
            List<ChallengeKind> kinds = ChallengePlan.Draw(ChallengePlan.Seed(Run), Got, PerThing, 2, before);
            for (int i = 0; i < PerThing; i++)
            {
                // The lists grow: small ones for the popcorn, one more of the middle size for each thing after it.
                _tasks[i] = ChallengePlan.Of(kinds[i], i < Got ? 1 : 0);
                _progress[i] = 0;
                _claimed[i] = false;
            }
        }

        /// <summary>The key the chest's reward is credited under, once.</summary>
        public string ChestKey(string player) => "movienight/" + player + "/" + Run + "/chest";

        /// <summary>The state as lines, read back by <see cref="Parse"/>.</summary>
        public IEnumerable<string> Format()
        {
            yield return "run=" + Run;
            yield return "start=" + StartUtcTicks.ToString(CultureInfo.InvariantCulture);
            yield return "got=" + Got.ToString(CultureInfo.InvariantCulture);
            for (int i = 0; i < PerThing; i++)
            {
                yield return "task=" + _tasks[i].Format() + ":" + _progress[i].ToString(CultureInfo.InvariantCulture) + (_claimed[i] ? ":claimed" : ":open");
            }
        }

        /// <summary>The game of saved lines, or null when they are not one.</summary>
        public static MovieNightGame? Parse(IEnumerable<string> lines)
        {
            string? run = null;
            long start = 0;
            int got = 0;
            var tasks = new List<(ChallengeTask Task, int Progress, bool Claimed)>();
            foreach (string line in lines)
            {
                if (ChallengePlan.Text(line, "run=", out string v)) run = v;
                else if (ChallengePlan.Text(line, "start=", out v)) long.TryParse(v, NumberStyles.None, CultureInfo.InvariantCulture, out start);
                else if (ChallengePlan.Text(line, "got=", out v)) got = ChallengePlan.Number(v);
                else if (ChallengePlan.Text(line, "task=", out v))
                {
                    string[] part = v.Split(':');
                    if (part.Length == 5 && ChallengeTask.Parse(part[0] + ":" + part[1] + ":" + part[2]) is ChallengeTask t)
                    {
                        int progress = Math.Min(t.Target, ChallengePlan.Number(part[3]));
                        tasks.Add((t, progress, part[4] == "claimed" && progress >= t.Target));
                    }
                }
            }

            if (string.IsNullOrEmpty(run) || start <= 0 || start > DateTime.MaxValue.Ticks || tasks.Count != PerThing || got > Things)
            {
                return null;
            }

            var game = new MovieNightGame(run!, start) { Got = got };
            for (int i = 0; i < PerThing; i++)
            {
                (game._tasks[i], game._progress[i], game._claimed[i]) = tasks[i];
            }

            // A list wholly claimed has brought its thing already (both are written in one go); a file that says otherwise loses the last mark, not the thing.
            if (!game.Finished && game.ClaimedCount == PerThing)
            {
                game._claimed[PerThing - 1] = false;
            }

            return game;
        }
    }
}
