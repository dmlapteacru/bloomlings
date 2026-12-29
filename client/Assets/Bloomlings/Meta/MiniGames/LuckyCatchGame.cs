using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Client.Services.Save;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>One catch: the challenge done, the fish before and after it, and the chests it reached.</summary>
    public sealed record LuckyCatchResult(ChallengeTask Task, int From, int To, IReadOnlyList<int> Chests);

    /// <summary>
    /// Lucky Catch, the challenge event where Twig fishes (the owner's word of 2026-12-29), engine-free: three challenges to choose from, one on at a
    /// time. The player picks one and from then on it counts; Switch takes another one and the count of the first is gone. A challenge done brings its
    /// fish (<see cref="Catch"/>) and at once three new ones to choose from; the fish fill the bar with its three chests
    /// (<see cref="Chests"/>), the last of which ends the launch.
    /// </summary>
    public sealed class LuckyCatchGame
    {
        /// <summary>How many challenges stand to choose from.</summary>
        public const int Offers = 3;

        /// <summary>No challenge picked.</summary>
        public const int None = -1;

        /// <summary>The fish each chest takes (the owner's mockup: 10, 20, 30).</summary>
        public static readonly IReadOnlyList<int> ChestAt = new[] { 10, 20, 30 };

        /// <summary>What the chests hold (the prototype's test data): the wooden, the purple and the red one.</summary>
        public static readonly IReadOnlyList<MakeoverChest> Chests = new[]
        {
            new MakeoverChest(100, new BoosterGrant(0, 0, 0, 0), Array.Empty<string>()), new MakeoverChest(150, new BoosterGrant(0, 1, 0, 0), Array.Empty<string>()), new MakeoverChest(300, new BoosterGrant(1, 1, 1, 1), Array.Empty<string>()),
        };

        /// <summary>The fish the three offers bring, from the small one to the big one (the owner's mockup: 3, 5, 8).</summary>
        public static readonly IReadOnlyList<int> Fishes = new[] { 3, 5, 8 };

        private readonly ChallengeTask[] _offers = new ChallengeTask[Offers];

        public LuckyCatchGame(string run, long startUtcTicks)
        {
            Run = run;
            StartUtcTicks = startUtcTicks;
            Deal(Array.Empty<ChallengeKind>());
        }

        /// <summary>The launch's name (<c>lucky-catch.3</c>).</summary>
        public string Run { get; }

        public long StartUtcTicks { get; }

        /// <summary>The fish caught so far, at most the last chest's.</summary>
        public int Fish { get; private set; }

        /// <summary>How many challenges are done, and so which set stands to choose from.</summary>
        public int Round { get; private set; }

        /// <summary>The challenge picked, or <see cref="None"/>, and how much of it is done.</summary>
        public int Active { get; private set; } = None;

        public int Progress { get; private set; }

        public IReadOnlyList<ChallengeTask> Tasks => _offers;

        public static int Goal => ChestAt[ChestAt.Count - 1];

        /// <summary>The last chest reached.</summary>
        public bool Finished => Fish >= Goal;

        /// <summary>The picked challenge is done and its fish waits to be caught.</summary>
        public bool Done => Active != None && Progress >= _offers[Active].Target;

        /// <summary>How many of the chests the fish have reached.</summary>
        public static int Reached(int fish)
        {
            int n = 0;
            while (n < ChestAt.Count && fish >= ChestAt[n])
            {
                n++;
            }

            return n;
        }

        /// <summary>Picks challenge <paramref name="i"/> while none is on.</summary>
        public bool Pick(int i)
        {
            if (Finished || Active != None || i < 0 || i >= Offers)
            {
                return false;
            }

            Active = i;
            Progress = 0;
            return true;
        }

        /// <summary>Takes challenge <paramref name="i"/> instead of the one on, whose count is gone. A challenge already done is not given away.</summary>
        public bool Switch(int i)
        {
            if (Finished || Active == None || Done || i == Active || i < 0 || i >= Offers)
            {
                return false;
            }

            Active = i;
            Progress = 0;
            return true;
        }

        /// <summary><paramref name="amount"/> more of <paramref name="kind"/> was done: counted for the picked challenge alone, up to its target. Whether it changed.</summary>
        public bool Count(ChallengeKind kind, int amount)
        {
            if (Finished || Active == None || amount <= 0 || _offers[Active].Kind != kind || Done)
            {
                return false;
            }

            Progress = (int)Math.Min(_offers[Active].Target, (long)Progress + amount);
            return true;
        }

        /// <summary>The done challenge's fish on the bar, and three new challenges to choose from; null when none is done.</summary>
        public LuckyCatchResult? Catch()
        {
            if (!Done)
            {
                return null;
            }

            ChallengeTask task = _offers[Active];
            int from = Fish, before = Reached(Fish);
            Fish = Math.Min(Goal, Fish + task.Reward);
            var chests = new List<int>();
            for (int k = before; k < Reached(Fish); k++)
            {
                chests.Add(k);
            }

            Round++;
            Active = None;
            Progress = 0;
            Deal(Array.ConvertAll(_offers, o => o.Kind));
            return new LuckyCatchResult(task, from, Fish, chests);
        }

        private void Deal(IReadOnlyCollection<ChallengeKind> before)
        {
            ulong seed = ChallengePlan.Seed(Run);
            List<ChallengeKind> kinds = ChallengePlan.Draw(seed, Round, Offers, 1, before);
            for (int i = 0; i < Offers; i++)
            {
                _offers[i] = ChallengePlan.Of(kinds[i], i, Fishes[i]);
            }
        }

        /// <summary>The key a chest's reward is credited under, once.</summary>
        public string ChestKey(string player, int chest) => "luckycatch/" + player + "/" + Run + "/" + chest.ToString(CultureInfo.InvariantCulture);

        /// <summary>The state as lines, read back by <see cref="Parse"/>.</summary>
        public IEnumerable<string> Format()
        {
            yield return "run=" + Run;
            yield return "start=" + StartUtcTicks.ToString(CultureInfo.InvariantCulture);
            yield return "fish=" + Fish.ToString(CultureInfo.InvariantCulture);
            yield return "round=" + Round.ToString(CultureInfo.InvariantCulture);
            yield return "active=" + (Active + 1).ToString(CultureInfo.InvariantCulture);
            yield return "progress=" + Progress.ToString(CultureInfo.InvariantCulture);
            foreach (ChallengeTask t in _offers)
            {
                yield return "task=" + t.Format();
            }
        }

        /// <summary>The game of saved lines, or null when they are not one.</summary>
        public static LuckyCatchGame? Parse(IEnumerable<string> lines)
        {
            string? run = null;
            long start = 0;
            int fish = 0, round = 0, active = 0, progress = 0;
            var tasks = new List<ChallengeTask>();
            foreach (string line in lines)
            {
                if (ChallengePlan.Text(line, "run=", out string v)) run = v;
                else if (ChallengePlan.Text(line, "start=", out v)) long.TryParse(v, NumberStyles.None, CultureInfo.InvariantCulture, out start);
                else if (ChallengePlan.Text(line, "fish=", out v)) fish = ChallengePlan.Number(v);
                else if (ChallengePlan.Text(line, "round=", out v)) round = ChallengePlan.Number(v);
                else if (ChallengePlan.Text(line, "active=", out v)) active = ChallengePlan.Number(v);
                else if (ChallengePlan.Text(line, "progress=", out v)) progress = ChallengePlan.Number(v);
                else if (ChallengePlan.Text(line, "task=", out v) && ChallengeTask.Parse(v) is ChallengeTask t) tasks.Add(t);
            }

            if (string.IsNullOrEmpty(run) || start <= 0 || start > DateTime.MaxValue.Ticks || tasks.Count != Offers)
            {
                return null;
            }

            var game = new LuckyCatchGame(run!, start) { Fish = Math.Min(Goal, fish), Round = round };
            tasks.CopyTo(game._offers);
            game.Active = game.Finished || active > Offers ? None : active - 1;
            game.Progress = game.Active == None ? 0 : Math.Min(tasks[game.Active].Target, progress);
            return game;
        }
    }
}
