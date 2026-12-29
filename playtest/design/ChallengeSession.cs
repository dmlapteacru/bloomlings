using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Definitions;
using Bloomlings.Core.Rounds;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// What the two challenge pages have in common (the owner's word of 2026-12-29: "two types of challenges that take turns"): a launch of
    /// <see cref="Window"/> in a file of the data folder (<see cref="EventFile"/>), its chests paid once each before their show (<see cref="EventPayer"/>),
    /// the page's clock, and the scene's last whole frame.
    /// </summary>
    public abstract class ChallengeSession
    {
        /// <summary>A moment that has not come.</summary>
        public const float Never = float.MinValue;

        /// <summary>How long a launch runs from its first day (the calendar will say; until then the prototype starts the next one by itself).</summary>
        public static readonly TimeSpan Window = TimeSpan.FromDays(3);

        private readonly string? _folder;
        private readonly string _file;
        private int _timerSeconds = -1;
        private string _timerText = string.Empty;

        /// <summary>Whether the state in memory is newer than the file (a write that failed is made again with the next one, and as the page opens).</summary>
        private bool _unwritten;

        protected ChallengeSession(string? folder, string file)
        {
            _folder = folder;
            _file = file;
        }

        protected DesignApp? App { get; private set; }

        protected EventPayer Payer { get; } = new EventPayer();

        /// <summary>The app's clock as the page last had it, and when the page last opened.</summary>
        public float Clock { get; protected set; }

        public float OpenedAt { get; protected set; }

        /// <summary>When the scene's rest began (its idle motion goes on from there for ever), and how long it had gone on when a show took over from it.</summary>
        protected float RestAt { get; set; }

        protected float RestHeld { get; set; }

        /// <summary>How long the rest has gone on; while a show is on, how long it had when the show began.</summary>
        internal float RestFor(float since) => since < 0f ? Math.Max(0f, Clock - RestAt) : RestHeld;

        /// <summary>The seconds since the page opened.</summary>
        public float Shown => Math.Max(0f, Clock - OpenedAt);

        /// <summary>The chests' tooltip.</summary>
        public RewardTip Tip { get; } = new RewardTip();

        /// <summary>The last frame of the scene that was whole on the screen: it stays while the next one is still being read.</summary>
        internal string? ShownFrame { get; set; }

        internal string? ShownPlate { get; set; }

        internal ReelClip? ShownClip { get; set; }

        /// <summary>How many parts of what the page may show later were made ahead since it opened.</summary>
        internal int Warmed { get; set; }

        /// <summary>The preview's broken disk: every write fails while it is on.</summary>
        public bool FailWrites { get; set; }

        protected abstract string Run { get; }

        protected abstract long StartUtcTicks { get; }

        protected abstract IEnumerable<string> Lines { get; }

        /// <summary>A new launch, from now.</summary>
        protected abstract void Begin(string run, long startUtcTicks);

        /// <summary>Pays every chest reached that the save does not hold yet.</summary>
        protected abstract void Pay();

        /// <summary>Whether its bubble calls: something is done and waits for the player.</summary>
        public abstract bool Calling { get; }

        /// <summary><paramref name="amount"/> more of <paramref name="kind"/> was done somewhere in the game.</summary>
        public abstract void Count(ChallengeKind kind, int amount);

        public void Attach(DesignApp app)
        {
            App = app;
            Ensure();
        }

        /// <summary>A launch that is over gives way to the next one, which starts at once with a clean state.</summary>
        public void Ensure()
        {
            if (App != null && (StartUtcTicks <= 0 || Left(App.LocalNow) <= TimeSpan.Zero))
            {
                NextRun();
            }
        }

        /// <summary>The next launch now (its time is over, a new profile, the prototype's Play again).</summary>
        public void NextRun()
        {
            int dot = Run.LastIndexOf('.');
            int number = dot >= 0 && int.TryParse(Run.Substring(dot + 1), out int n) && StartUtcTicks > 0 ? n + 1 : 1;
            Begin(Run.Substring(0, dot) + "." + number.ToString(System.Globalization.CultureInfo.InvariantCulture), (App?.LocalNow ?? DateTime.Now).ToUniversalTime().Ticks);
            OpenedAt = Clock;
            RestAt = Clock;
            Tip.Reset();
            Save();
        }

        /// <summary>The time left of the launch.</summary>
        public TimeSpan Left(DateTime local) => new DateTime(StartUtcTicks, DateTimeKind.Utc) + Window - local.ToUniversalTime();

        /// <summary>The same in words, made anew once a second.</summary>
        internal string TimerText(DateTime local)
        {
            int seconds = (int)Math.Max(0.0, Left(local).TotalSeconds);
            if (seconds != _timerSeconds)
            {
                _timerSeconds = seconds;
                _timerText = OfferCatalog.TimeLeft(TimeSpan.FromSeconds(seconds));
            }

            return _timerText;
        }

        /// <summary>The page opens.</summary>
        public virtual void Opened(float now)
        {
            Ensure();
            if (_unwritten)
            {
                Save();
            }

            Pay();
            Clock = now;
            OpenedAt = now;
            RestAt = now;
            Tip.Reset();
            Warmed = 0;
            ShownFrame = null;
            ShownPlate = null;
        }

        /// <summary>The page is left: what it showed is over (it was saved and paid before it began), its sound stops.</summary>
        public virtual void Leave()
        {
            Tip.Reset();
            App?.Sound.Track(null);
        }

        protected void Credit(string key, string id, MakeoverChest chest)
        {
            if (App != null && !Payer.Paid(key, App.Meta.Events))
            {
                Payer.Credit(key, id, chest, null, App.Meta.Events);
            }
        }

        protected string Player => App?.Meta.Save.LocalPlayerId ?? string.Empty;

        protected void Save() => _unwritten = !EventFile.Write(_folder, _file, Lines, FailWrites);

        protected string[]? Read(Func<string[], bool> valid) => EventFile.Read(_folder, _file, valid);

        /// <summary>A share of a challenge's target: what a tap on its bar adds (the prototype's test, as the other games' free tokens).</summary>
        protected static int TestStep(ChallengeTask task) => Math.Max(1, (int)Math.Ceiling(task.Target * 0.34));
    }

    /// <summary>
    /// Lucky Catch as it is played (<see cref="LuckyCatchGame"/>) and what its page shows: the picked challenge's bar filling, and once it is full, by itself,
    /// the catch: Twig pulls the fish out, it is gone in a light that flies into the big bar, a chest it reached opens, and the three cards turn over to new challenges.
    /// The fish and the chest are written and paid as the catch begins, so leaving loses only the show.
    /// </summary>
    public sealed class LuckyCatchSession : ChallengeSession
    {
        public const string FileName = "lucky-catch.txt";

        /// <summary>From a challenge's bar full on the page to the catch.</summary>
        private const float FullFor = 0.25f;

        private readonly ProgressMotion[] _cards = { new ProgressMotion(), new ProgressMotion(), new ProgressMotion() };
        private float _doneAt = Never;
        private bool _tracked, _landed;

        public LuckyCatchSession(string? folder)
            : base(folder, FileName)
        {
            string[]? lines = Read(read => LuckyCatchGame.Parse(read) != null);
            Game = (lines != null ? LuckyCatchGame.Parse(lines) : null) ?? new LuckyCatchGame("lucky-catch.1", 0L);
            Before = CopyTasks();
        }

        public LuckyCatchGame Game { get; private set; }

        protected override string Run => Game.Run;

        protected override long StartUtcTicks => Game.StartUtcTicks;

        protected override IEnumerable<string> Lines => Game.Format();

        public override bool Calling => Game.Done;

        /// <summary>The catch on the page, when it began, and the challenges that stood there before it.</summary>
        public LuckyCatchResult? Caught { get; private set; }

        public float CaughtAt { get; private set; } = Never;

        public ChallengeTask[] Before { get; private set; }

        /// <summary>The card that was done then.</summary>
        public int BeforeActive { get; private set; } = LuckyCatchGame.None;

        /// <summary>When a challenge was picked or taken instead of another, for the card's little nod.</summary>
        public float PickedAt { get; private set; } = Never;

        /// <summary>The challenge the player wants instead of the one on, while the page asks (<see cref="Overlay.ChallengeSwitch"/>).</summary>
        public int Wanted { get; private set; } = LuckyCatchGame.None;

        /// <summary>The big bar's fill, in chests.</summary>
        internal ProgressMotion Bar { get; } = new ProgressMotion();

        /// <summary>The last chest's show, and the sounds of the two on the way.</summary>
        internal ChestEnd Chest { get; } = new ChestEnd(ChestPlan.LuckyCatch);

        internal ChestEnd First { get; } = new ChestEnd(ChestPlan.LuckyCatchFirst);

        internal readonly CachedText Fish = new CachedText("challenge.count");

        internal readonly CachedText[] Counts = { new CachedText("challenge.count"), new CachedText("challenge.count"), new CachedText("challenge.count") };

        /// <summary>The count on the card that asks before a switch.</summary>
        internal readonly CachedText Asked = new CachedText("challenge.count");

        /// <summary>What the chests hold, as the shows and tooltips draw it.</summary>
        internal static readonly IReadOnlyList<SlingshotStage>[] Held = { BingoLook.Rewards(LuckyCatchGame.Chests[0]), BingoLook.Rewards(LuckyCatchGame.Chests[1]), BingoLook.Rewards(LuckyCatchGame.Chests[2]) };

        protected override void Begin(string run, long startUtcTicks)
        {
            Game = new LuckyCatchGame(run, startUtcTicks);
            Forget();
            Bar.Shown(0f, Clock);
            Chest.Reset();
        }

        private void Forget()
        {
            Caught = null;
            CaughtAt = Never;
            BeforeActive = LuckyCatchGame.None;
            Before = CopyTasks();
            PickedAt = Never;
            Wanted = LuckyCatchGame.None;
            _doneAt = Never;
            _tracked = false;
        }

        protected override void Pay()
        {
            for (int k = 0; k < LuckyCatchGame.Reached(Game.Fish); k++)
            {
                Credit(Game.ChestKey(Player, k), "luckycatch.chest" + (k + 1), LuckyCatchGame.Chests[k]);
            }
        }

        public override void Opened(float now)
        {
            base.Opened(now);
            Forget();
            if (Game.Finished)
            {
                Chest.Resume(now);
            }
        }

        public override void Leave()
        {
            base.Leave();
            Forget();
        }

        public override void Count(ChallengeKind kind, int amount)
        {
            Ensure();
            if (Game.Count(kind, amount))
            {
                Save();
            }
        }

        /// <summary>The prototype's test: a third more of the picked challenge.</summary>
        public void Test()
        {
            if (Game.Active != LuckyCatchGame.None)
            {
                ChallengeTask task = Game.Tasks[Game.Active];
                Count(task.Kind, TestStep(task));
            }
        }

        /// <summary>The seconds since the catch began, less than none while none is on.</summary>
        public float Since(float now) => CaughtAt == Never ? -1f : now - CaughtAt;

        /// <summary>How many rewards the chest of this catch gives (0: it reached none on the way).</summary>
        public int ChestRewards => Caught != null && Caught.Chests.Count > 0 && Caught.Chests[0] < LuckyCatchGame.Chests.Count - 1 ? Held[Caught.Chests[0]].Count : 0;

        /// <summary>Whether the page is busy with a catch (or about to begin it), so no challenge is picked.</summary>
        public bool Busy(float now) => Game.Finished || Game.Done || (CaughtAt != Never && now - CaughtAt < ChallengeLook.PickFrom(ChestRewards));

        /// <summary>Whether only Twig's quiet fishing moves (the page may then be drawn at the calm rate).</summary>
        public bool Resting(float now) => !Game.Done && now - OpenedAt > 1f && (CaughtAt == Never || now - CaughtAt > ChallengeLook.PickFrom(ChestRewards) + 0.5f) && now - PickedAt > 0.8f && !Chest.Runs(now) && Tip.Shown < 0;

        /// <summary>A challenge's share as its bar shows it.</summary>
        internal float Share(int card, float target, float now) => _cards[card].Shown(target, now);

        /// <summary>The fish on the bar as counted now, in chests of ten.</summary>
        internal float ShownFish(float now)
        {
            int fish = Caught != null && Since(now) < ChallengeLook.LandAt ? Caught.From : Game.Fish;
            return Bar.Shown(fish / (float)LuckyCatchGame.ChestAt[0], now);
        }

        /// <summary>The page's frame: a full bar brings the catch, the catch its sound and its chest.</summary>
        internal void Advance(float now, bool covered)
        {
            Clock = now;
            if (Game.Done)
            {
                if (_doneAt == Never)
                {
                    _doneAt = Math.Max(now, OpenedAt + 0.45f);
                }

                if (!covered && now >= _doneAt + ProgressMotion.Seconds + FullFor && !Busy(now, done: false))
                {
                    Catch(now);
                }
            }

            float t = Since(now);
            if (t < 0f || Caught == null)
            {
                return;
            }

            if (!_tracked && t >= ChallengeLook.RunUp)
            {
                _tracked = true;
                App?.Sound.Track("luckycatch-catch");
            }

            if (!_landed && t >= ChallengeLook.LandAt)
            {
                _landed = true;
                App?.Sound.Play(SoundCue.Clear);
            }

            if (Game.Finished && t >= ChallengeLook.LandAt)
            {
                Chest.Start(CaughtAt + ChallengeLook.ChestAt);
            }
        }

        private bool Busy(float now, bool done) => done || (CaughtAt != Never && now - CaughtAt < ChallengeLook.PickFrom(ChestRewards));

        private void Catch(float now)
        {
            Before = CopyTasks();
            BeforeActive = Game.Active;
            LuckyCatchResult? caught = Game.Catch();
            if (caught == null)
            {
                return;
            }

            _doneAt = Never;
            _tracked = _landed = false;
            Caught = caught;
            RestHeld = now - RestAt;
            CaughtAt = now;
            RestAt = now + ChallengeLook.CalmAt - ChallengeLook.CalmPhase;
            Pay();
            Save();
            foreach (int k in caught.Chests)
            {
                if (k < LuckyCatchGame.Chests.Count - 1)
                {
                    Way(k).Leaves(now + ChallengeLook.ChestAt);
                }
            }
        }

        /// <summary>The show whose small chest is chest <paramref name="k"/> of the way.</summary>
        internal ChestEnd Way(int k) => k == 0 ? First : Chest;

        /// <summary>The tap on card <paramref name="card"/>'s button: it is picked, or, with another one on, the page asks first.</summary>
        public void Tap(int card, float now)
        {
            if (Busy(now) || card == Game.Active)
            {
                return;
            }

            if (Game.Active == LuckyCatchGame.None)
            {
                if (Game.Pick(card))
                {
                    Took(card, now);
                }

                return;
            }

            Wanted = card;
            App?.Sound.Play(SoundCue.Click);
            App?.OpenChallengeSwitch();
        }

        /// <summary>The player is sure: the other challenge from its beginning.</summary>
        public void Switch(float now)
        {
            if (Wanted != LuckyCatchGame.None && Game.Switch(Wanted))
            {
                Took(Wanted, now);
            }

            Wanted = LuckyCatchGame.None;
        }

        private void Took(int card, float now)
        {
            PickedAt = now;
            _cards[card].Shown(0f, now);
            App?.Sound.Play(SoundCue.Tap);
            Save();
        }

        /// <summary>The state of a review frame or a film.</summary>
        internal void Load(LuckyCatchGame game)
        {
            Game = game;
            Forget();
            Chest.Reset();
            Bar.Shown(game.Fish / (float)LuckyCatchGame.ChestAt[0], Clock);
            Save();
        }

        private ChallengeTask[] CopyTasks()
        {
            var copy = new ChallengeTask[LuckyCatchGame.Offers];
            for (int i = 0; i < copy.Length; i++)
            {
                copy[i] = Game.Tasks[i];
            }

            return copy;
        }
    }

    /// <summary>
    /// Movie Night as it is played (<see cref="MovieNightGame"/>) and what its page shows: a done challenge's Claim turning into its mark; with the last one the
    /// scene plays the thing's coming, which stays there, and the next list comes in; with the tickets the film begins, counts down and the chest leaves the strip.
    /// </summary>
    public sealed class MovieNightSession : ChallengeSession
    {
        public const string FileName = "movie-night.txt";

        private static readonly string[] s_tracks = { "movienight-popcorn", "movienight-drinks", "movienight-reel", "movienight-tickets" };

        private readonly ProgressMotion[] _rows = { new ProgressMotion(), new ProgressMotion(), new ProgressMotion(), new ProgressMotion() };
        private readonly float[] _claimedAt = { Never, Never, Never, Never };
        private bool _tracked = true;

        public MovieNightSession(string? folder)
            : base(folder, FileName)
        {
            string[]? lines = Read(read => MovieNightGame.Parse(read) != null);
            Game = (lines != null ? MovieNightGame.Parse(lines) : null) ?? new MovieNightGame("movie-night.1", 0L);
            Before = CopyTasks();
        }

        public MovieNightGame Game { get; private set; }

        protected override string Run => Game.Run;

        protected override long StartUtcTicks => Game.StartUtcTicks;

        protected override IEnumerable<string> Lines => Game.Format();

        public override bool Calling => Game.AnyReady;

        /// <summary>When the last thing was won, and the list that brought it (it stays, all marked, until the next comes).</summary>
        public float GotAt { get; private set; } = Never;

        public ChallengeTask[] Before { get; private set; }

        internal ChestEnd Chest { get; } = new ChestEnd(ChestPlan.MovieNight);

        internal static readonly IReadOnlyList<SlingshotStage> Held = BingoLook.Rewards(MovieNightGame.Chest);

        internal readonly CachedText Claims = new CachedText("challenge.count");

        internal readonly CachedText[] Counts = { new CachedText("challenge.count"), new CachedText("challenge.count"), new CachedText("challenge.count"), new CachedText("challenge.count") };

        protected override void Begin(string run, long startUtcTicks)
        {
            Game = new MovieNightGame(run, startUtcTicks);
            Forget();
            Chest.Reset();
        }

        private void Forget()
        {
            GotAt = Never;
            Before = CopyTasks();
            Array.Fill(_claimedAt, Never);
            _tracked = true;
        }

        protected override void Pay()
        {
            if (Game.Finished)
            {
                Credit(Game.ChestKey(Player), "movienight.chest", MovieNightGame.Chest);
            }
        }

        public override void Opened(float now)
        {
            base.Opened(now);
            Forget();
            if (Game.Finished)
            {
                Chest.Resume(now);
            }
        }

        public override void Leave()
        {
            base.Leave();
            Forget();
        }

        public override void Count(ChallengeKind kind, int amount)
        {
            Ensure();
            if (Game.Count(kind, amount))
            {
                Save();
            }
        }

        /// <summary>The prototype's test: a third more of challenge <paramref name="row"/>.</summary>
        public void Test(int row)
        {
            ChallengeTask task = Game.Tasks[row];
            Count(task.Kind, TestStep(task));
        }

        /// <summary>The seconds since the last thing was won, less than none while no show is on.</summary>
        public float Since(float now) => GotAt == Never ? -1f : now - GotAt;

        /// <summary>Whether the list that brought the last thing still stands there or is turning over to the next one: no Claim is taken.</summary>
        public bool Busy(float now) => GotAt != Never && (Game.Finished || Since(now) < ChallengeLook.ClaimFrom(Game.Got - 1));

        /// <summary>Whether only the heroes' quiet waiting moves (the page may then be drawn at the calm rate).</summary>
        public bool Resting(float now)
        {
            bool still = now - OpenedAt > 1f && (GotAt == Never || (!Game.Finished && Since(now) > ChallengeLook.ClaimFrom(Game.Got - 1) + 0.5f)) && !Chest.Runs(now) && Tip.Shown < 0;
            for (int i = 0; i < MovieNightGame.PerThing; i++)
            {
                still &= SinceClaim(i, now) > 1f;
            }

            return still;
        }

        /// <summary>The seconds since row <paramref name="row"/> was claimed on this page; <see cref="float.MaxValue"/> long ago.</summary>
        internal float SinceClaim(int row, float now) => _claimedAt[row] == Never ? float.MaxValue : now - _claimedAt[row];

        internal float Share(int row, float target, float now) => _rows[row].Shown(target, now);

        /// <summary>The seconds since row <paramref name="row"/>'s bar was seen to fill up: less than none before, <see cref="float.MaxValue"/> when it was full as the page opened.</summary>
        internal float SinceFull(int row, float now)
        {
            float at = _rows[row].ReachedAt(0.9999f);
            return float.IsPositiveInfinity(at) ? -1f : float.IsNegativeInfinity(at) ? float.MaxValue : now - at;
        }

        internal void Advance(float now)
        {
            Clock = now;
            float t = Since(now);
            if (!_tracked && t >= ChallengeLook.ThingAt)
            {
                _tracked = true;
                App?.Sound.Track(s_tracks[Game.Got - 1]);
            }

            if (Game.Finished && GotAt != Never && t >= ChallengeLook.StartAt - 0.2f)
            {
                Chest.Start(GotAt + ChallengeLook.StartAt);
            }
        }

        /// <summary>The Claim of row <paramref name="row"/>.</summary>
        public void Claim(int row, float now)
        {
            ChallengeTask[] list = CopyTasks();
            if (Busy(now) || !(Game.Claim(row) is int thing))
            {
                return;
            }

            _claimedAt[row] = now;
            App?.Sound.Play(thing < 0 ? SoundCue.Clear : SoundCue.Win);
            if (thing >= 0)
            {
                Before = list;
                RestHeld = now - RestAt;
                GotAt = now;
                RestAt = now + ChallengeLook.ThingAt + ChallengeLook.ComesFor(thing);
                _tracked = false;
                Pay();
            }

            Save();
        }

        /// <summary>The state of a review frame or a film.</summary>
        internal void Load(MovieNightGame game)
        {
            Game = game;
            Forget();
            Chest.Reset();
            Save();
        }

        private ChallengeTask[] CopyTasks()
        {
            var copy = new ChallengeTask[MovieNightGame.PerThing];
            for (int i = 0; i < copy.Length; i++)
            {
                copy[i] = Game.Tasks[i];
            }

            return copy;
        }
    }

    /// <summary>
    /// What the challenges count, gathered from the whole game: won levels say it themselves (<see cref="Won"/>); of the mini-games what grows is read every
    /// frame (<see cref="Follow"/>), a number that fell (the next garden, played again) being a new beginning.
    /// </summary>
    public sealed class ChallengeCounter
    {
        private readonly Dictionary<ChallengeKind, int> _seen = new Dictionary<ChallengeKind, int>();
        private readonly Action<ChallengeKind, int> _count;

        public ChallengeCounter(Action<ChallengeKind, int> count) => _count = count;

        /// <summary>A mini-game's number now: what it grew by since the last look is counted.</summary>
        public void Follow(ChallengeKind kind, int value)
        {
            if (_seen.TryGetValue(kind, out int before) && value > before)
            {
                _count(kind, value - before);
            }

            _seen[kind] = value;
        }

        /// <summary>A won level: itself, its class, whether at the first try, its cubes and those the flowers cleared.</summary>
        public void Won(RoundLevel level, DifficultyClass difficulty, int attempt)
        {
            int cubes = 0, flowers = 0;
            foreach (RoundPod pod in level.Pods)
            {
                cubes += pod.Count;
                flowers += RoundMaterial.Of(pod.Code).Family == Bloomlings.Core.Variants.Family.Bloom ? pod.Count : 0;
            }

            _count(ChallengeKind.Levels, 1);
            _count(ChallengeKind.HardLevels, difficulty == DifficultyClass.Normal ? 0 : 1);
            _count(ChallengeKind.FirstTry, attempt <= 1 ? 1 : 0);
            _count(ChallengeKind.Cubes, cubes);
            _count(ChallengeKind.Flowers, flowers);
        }
    }
}
