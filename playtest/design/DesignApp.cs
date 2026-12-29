using System;
using Bloomlings.Client.Services.Backend;
using Bloomlings.Client.Services.Economy.Online;
using Bloomlings.Client.Services.Clock;
using System.Collections.Generic;
using Bloomlings.Client.Gameplay.Themes;
using Bloomlings.Client.Meta.Album;
using Bloomlings.Client.Meta.DailyReward;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Meta.Wardrobe;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Definitions;

namespace Bloomlings.Playtest.Design
{
    /// <summary>The full playtest's screens (spec 002 contracts/screen-map.md).</summary>
    public enum Screen
    {
        Splash,
        Home,
        Level,
        Wardrobe,
        Store,

        /// <summary>The Leaderboard page (spec 005 FR-030, contracts/look.md §6.8), a place of the bottom menu.</summary>
        Leaderboard,

        /// <summary>The Collection page (spec 005 FR-030, contracts/look.md §6.9), a place of the bottom menu.</summary>
        Collection,

        /// <summary>The profile page (spec 005 FR-037), opened from Home's avatar.</summary>
        Profile,

        /// <summary>The achievements' own page (the owner's word of 2026-12-24), opened from the profile's plaque.</summary>
        Achievements,

        /// <summary>Memory Lane: the finished events' final pictures (the owner's word of 2026-12-24), opened from the profile's plaque.</summary>
        Memories,

        /// <summary>The Scene Album page (spec 007-scene-album), a place of the bottom menu in the Collection's place.</summary>
        Album,

        /// <summary>
        /// A round level (spec 006) on the round rules' live timeline (<see cref="RoundLevelScreen"/>). Only a build with
        /// round content opens it.
        /// </summary>
        RoundLevel,
    }

    /// <summary>The cards shown over a screen.</summary>
    public enum Overlay
    {
        Pause,
        Settings,
        PrivacyPolicy,

        /// <summary>The round statistics' card (Settings' "Stats" beside Privacy policy, the owner's word of 2026-12-18).</summary>
        RoundStats,
        Account,
        CompetitionRules,
        DailyReward,
        DailyChallenge,

        /// <summary>The Remove Ads card (spec 005 FR-033), opened from Home's No Ads scene at every level.</summary>
        RemoveAds,

        /// <summary>The profile's "Edit profile" card (spec 005 FR-037), over the profile page.</summary>
        ProfileEdit,

        /// <summary>A finished event's final picture as a photo card over Memory Lane (the owner's word of 2026-12-24).</summary>
        MemoryPhoto,

        /// <summary>The purchase confirmation (spec 005 FR-040), over whatever asked: nothing is spent until its Buy.</summary>
        Purchase,

        /// <summary>The offer popup (<see cref="OfferCards"/>), opened from Home's offer bubble.</summary>
        Offer,

        /// <summary>
        /// "New levels soon" (spec 006 FR-060, T028), over Home: the player's level is past the last round level, so no
        /// level follows until the next wave is transferred.
        /// </summary>
        NewLevelsSoon,

        /// <summary>
        /// Twig's Slingshot's precomputed page (<see cref="SlingshotScreen"/>; the owner's prototype of 2026-12-13); no bubble
        /// opens it since 2026-12-14 (<see cref="DesignApp.OpenSlingshot"/>).
        /// </summary>
        MiniGame,

        /// <summary>
        /// The same mini-game with physics (<see cref="SlingshotPhysicsScreen"/>; the owner's comparison prototype of
        /// 2026-12-13), Twig's Slingshot+, opened from the slingshot's Home bubble (the only one since the owner's word of
        /// 2026-12-14).
        /// </summary>
        MiniGamePhysics,

        /// <summary>
        /// Slingshot+'s "How to play" card (<see cref="SlingshotPhysicsScreen.Info"/>), over its page; the page goes on drawing
        /// under it. Its info button opens the explainer since the owner's word of 2026-12-15; the card is kept for comparison.
        /// </summary>
        MiniGameInfo,

        /// <summary>
        /// Sprig's Garden (<see cref="SprigGardenScreen"/>; the owner's mockup of 2026-12-15): dig the beds, find the shapes
        /// under them; opened from its Home bubble.
        /// </summary>
        MiniGameGarden,

        /// <summary>
        /// Bloom's Nectar (<see cref="BloomNectarScreen"/>; the owner's mockup of 2026-12-16): guess the recipe in the jar, mixing
        /// ingredients as Wordle's letters; opened from its Home bubble.
        /// </summary>
        MiniGameNectar,

        /// <summary>
        /// Droplet Drop (<see cref="DropletDropScreen"/>; the owner's mockup of 2026-12-16): tap a drop, it bounces down the leaves
        /// into a pot of points; opened from its Home bubble.
        /// </summary>
        MiniGameDroplet,

        /// <summary>
        /// Ladybug Match (<see cref="LadybugMatchScreen"/>; the owner's pictures and preview of 2026-12-18): turn the leaf cards
        /// two at a time to find the pairs; opened from its Home bubble.
        /// </summary>
        MiniGameLadybug,

        /// <summary>
        /// Lucky Mushrooms (<see cref="LuckyMushroomsScreen"/>; the owner's pictures and preview of 2026-12-18): a basket opens a
        /// glade, its mushrooms open for free, take the basket before a snail comes out; opened from its Home bubble.
        /// </summary>
        MiniGameLucky,

        /// <summary>
        /// Rooftop Romance (<see cref="RooftopRomanceScreen"/>; the owner's scene of 2026-12-18): the hearts won in levels furnish a
        /// rooftop terrace for 14 February step by step; opened from its Home bubble.
        /// </summary>
        MiniGameRooftop,

        /// <summary>
        /// Butterfly Catch (<see cref="ButterflyCatchScreen"/>; the owner's demo of 2026-12-19 and his flight brief "A+"): nets
        /// thrown over a night meadow of butterflies and bees; opened from its Home bubble.
        /// </summary>
        MiniGameButterfly,

        /// <summary>
        /// Flower Pop (<see cref="FlowerPopScreen"/>; the owner's Flower_Pop.zip of 2026-12-19): a pond of flowers set off one
        /// watering can at a time, their rays popping the flowers they meet; opened from its Home bubble.
        /// </summary>
        MiniGameFlowerPop,
        /// Treasure Trail (<see cref="TreasureTrailScreen"/>; the owner's pack "V5 Light" of 2026-12-19): Twig the pirate hops an
        /// expedition of three regions a die at a time; opened from its Home bubble.
        /// </summary>
        MiniGameTreasure,

        /// <summary>
        /// Home's team editor, "My Glade" (<see cref="HomeTeamScreen"/>; the owner's mockup of 2026-12-17): everything leaves
        /// Home but the garden and the heroes; opened from the Looks bubble, a hero's card or a long press on a hero.
        /// </summary>
        HomeTeam,

        /// <summary>
        /// The explainer over a page (<see cref="Explainers"/>, <see cref="DesignApp.OpenExplainer"/>; the owner's word of
        /// 2026-12-15, Squeeze Pop's (i)): the page under it goes on drawing, dimmed, with the parts it explains lit.
        /// </summary>
        Explainer,

        /// <summary>
        /// A weekly mini-game's stages popup (<see cref="MiniGameStagesCard"/>; the owner's word of 2026-12-16), over its page,
        /// opened by a tap on the page's progress bar; the page goes on drawing under it.
        /// </summary>
        MiniGameStages,

        /// <summary>
        /// The popup of Home's progress bar (<see cref="BloomRewardsCard"/>; the owner's mockup "Bloom Rewards" of 2026-12-19):
        /// the milestones' rewards, over Home.
        /// </summary>
        BloomRewards,

        /// <summary>
        /// The Bloom Pass page (<see cref="BloomPassScreen"/>; the owner's mockup "Bloom Pass · Sweet Hearts" of 2026-12-20): the
        /// season's tiers with their free and premium rewards, a full page opened from its Home bubble.
        /// </summary>
        BloomPass,

        /// <summary>
        /// Garden Race (<see cref="GardenRaceScreen"/>; the owner's pack of 2026-12-20): five racers for two hours, the most snails
        /// winning; a full page opened from its Home bubble.
        /// </summary>
        GardenRace,

        /// <summary>
        /// Balloon Battle (<see cref="BalloonBattleScreen"/>; the owner's pack and mockup of 2026-12-21): Garden Race's race flown on
        /// balloons, its entry playing the change since the last look; a full page opened from its Home bubble.
        /// </summary>
        BalloonBattle,

        /// <summary>"Out of lives" (<see cref="LivesUi.OutOfLives"/>; the owner's word of 2026-12-20): Play tapped with no life left.</summary>
        NoLives,

        /// <summary>
        /// A trail event's map page (<see cref="TrailScreen"/>; Heart Week's first, the owner's word of
        /// 2026-12-15), the one of <see cref="DesignApp.Trail"/>: opened from its Home bubble and again after each of its levels.
        /// </summary>
        Trail,

        /// <summary>
        /// The bingo event's page (<see cref="BingoScreen"/>, Summer Bingo; the owner's word of 2026-12-26): opened from its Home bubble and again after
        /// each of its levels.
        /// </summary>
        Bingo,

        /// <summary>
        /// Earth Day (<see cref="EarthDayScreen"/>; the owner's park of 2026-12-20): the shovels won in levels clear a littered park
        /// and bring it back to life step by step; opened from its Home bubble.
        /// </summary>
        MiniGameEarthDay,

        /// <summary>
        /// Lucky Catch (<see cref="LuckyCatchScreen"/>; the owner's word of 2026-12-29): one of three challenges picked, Twig fishing for it; opened from
        /// its Home bubble.
        /// </summary>
        LuckyCatch,

        /// <summary>"Switch challenge?" over Lucky Catch's page (<see cref="LuckyCatchScreen.Confirm"/>): the count of the one on is lost.</summary>
        ChallengeSwitch,

        /// <summary>Movie Night (<see cref="MovieNightScreen"/>; the owner's word of 2026-12-29): a list of challenges for each of the four things; opened from its Home bubble.</summary>
        MovieNight,
    }

    /// <summary>
    /// The host's text entry (the profile's name, spec 005 FR-037): the APK asks with the system's text dialog and calls
    /// <c>done</c> with the typed text on the UI thread, or not at all when it is cancelled; the preview answers at once.
    /// </summary>
    public interface ITextPrompt
    {
        void Ask(string title, string text, int maxLength, Action<string> done);
    }

    /// <summary>The phone's share sheet for a text (the round statistics' CSV; the APK's, absent in the preview).</summary>
    public interface IShareText
    {
        void Share(string title, string text);
    }

    /// <summary>
    /// The full playtest in the design board's look (spec 002 FR-003):
    /// <list type="bullet">
    /// <item><description>the splash;</description></item>
    /// <item><description>Home (frames 2 and 3);</description></item>
    /// <item><description>the level (frames 7–14);</description></item>
    /// <item><description>the Wardrobe (preview frame 27; spec 005 FR-025), opened from the bottom menu;</description></item>
    /// <item><description>the Store page (preview frames 17 and 26; spec 005 FR-029), opened from the bottom menu or a
    /// Petals pill's "+";</description></item>
    /// <item><description>the Leaderboard page (preview frames 5 and 31) and the Collection page (frames 6 and 20; spec
    /// 005 FR-030, the owner's request of 2026-10-04: "All the menu's places must be a separate page. Not popups."), opened
    /// from the bottom menu;</description></item>
    /// <item><description>the bottom menu on Home and the four pages (spec 005 FR-030, <see cref="Navigate"/>), its five
    /// places always shown: a locked one with a padlock, its page saying from which level it is available;</description></item>
    /// <item><description>the profile page (preview frame 39; spec 005 FR-037), opened from Home's avatar, and its edit
    /// card (frames 40 and 41);</description></item>
    /// <item><description>the cards over them (frames 4, 10, 11, 15 and 16; the Remove Ads card of Home's No Ads scene,
    /// preview frame 32).</description></item>
    /// </list>
    /// The very first launch goes straight into Level 1, and later launches open Home (spec 001 US2). Progress, Petals,
    /// booster charges, milestones, the Daily Reward and the Collection come from the Unity client's engine-free
    /// services (<see cref="PlaytestMeta"/>). This class only navigates and draws. Engine-free: the APK hosts it in a
    /// <c>DesignView</c>, and the preview tool renders it to PNG files.
    /// </summary>
    public sealed class DesignApp : IDisposable
    {
        /// <summary>
        /// When the splash started to fade on the first screen, or −1 while it loads: its bar fills as the first screen's
        /// pictures are made (<see cref="SplashLoaded"/>), then it gives way. It never waits for a tap (spec 002 FR-016).
        /// </summary>
        private float _splashOpenSince = -1f;

        /// <summary>How many frames the splash has drawn (the first screen's pictures are warmed on its second).</summary>
        private int _splashFrames;

        /// <summary>When a menu page has been idle since (no card, no iris), or −1: it warms likely destinations.</summary>
        private float _homeIdleSince = -1f;

        /// <summary>How many of <see cref="WarmNext"/>'s steps an idle menu has warmed.</summary>
        private int _warmStep;

        /// <summary>The level whose Pause card was warmed, or null: a level warms it once, on the first frame after its start.</summary>
        private LevelScreen? _pauseWarmedFor;

        /// <summary>Runtime painters prepare resources behind the closed iris before revealing a level.</summary>
        private bool _runtimePreparation;
        private bool _levelPrepared;
        private LevelScreen? _firstPreparedLevel;
        private LevelScreen? _winWarmedFor;

        /// <summary>The round level whose finale's pictures were made ahead (<see cref="WinLooks.WarmDark"/>).</summary>
        private RoundLevelScreen? _roundWinWarmedFor;

        /// <summary>
        /// How far the splash's loading has come (0–1): with a warming painter (<see cref="IPictureWarmer"/>, the APK's)
        /// the share of the first screen's pictures made, so its bar fills as they are and the first screen then opens
        /// without a stall (when its resources are ready); without one, everything is loaded.
        /// </summary>
        public float SplashLoaded { get; private set; } = 1f;

        /// <summary>Whose turn it is among the four loading screens (the owner's word of 2026-12-23).</summary>
        public LoadingTurn Loading { get; }

        /// <summary>When the loading between two screens started (Play, the win's Continue), or −1.</summary>
        private float _transitionSince = -1f;

        /// <summary>The level the transition shows ("Level N") and starts under its closed cover.</summary>
        private int _transitionLevel;

        /// <summary>Whether the transition's level has started under the cover.</summary>
        private bool _transitionSwitched;

        /// <summary>The event's level that starts under the cover (<see cref="PlayEvent"/>) instead of the main run's.</summary>
        private (EventPack Pack, int Index, IEventPage Page)? _transitionEvent;

        /// <summary>Whether an event's level starts under a loading screen also with a painter that needs none (the preview's films: as on the phone).</summary>
        internal bool LoadingAlways { get; set; }

        /// <summary>Whether the transition goes Home after a win (the owner's word of 2026-12-18) instead of into a level.</summary>
        private bool _transitionHome;

        /// <summary>How the win gives way to Home (<see cref="WinLooks.Exit"/>), and the win fading over it, frozen as it was left.</summary>
        private WinExit _transitionExit;
        private RoundLevelScreen? _leftWin;
        private float _leftWinSince;

        /// <summary>Whether the pictures of the screen coming up under the loading are made (or it has waited long enough).</summary>
        private bool _transitionReady;
        private float _switchedAt;

        /// <summary>Whether the painter was making other pictures when the next screen came up.</summary>
        private bool _busyBefore;

        /// <summary>Whether a library finale leads Home by itself (<see cref="WinExit"/>), without a loading screen.</summary>
        private bool LeavesBare => _transitionHome && _transitionExit != WinExit.Loading;

        private float TransitionOpenAt => LeavesBare ? LotusIris.OpenAt : HeroLoading.OpenAt;

        /// <summary>When the running transition ends (on Home the hand-out then starts), the app's clock.</summary>
        public float TransitionEndsAt => _transitionSince + (LeavesBare ? LotusIris.TransitionSeconds : HeroLoading.TransitionSeconds);

        /// <summary>Whether the screen coming up under a loading is being drawn for its pictures only: nothing on it may start.</summary>
        public bool DrawingAhead { get; private set; }

        /// <summary>The running transition over the screen: the loading screen, or a library finale's bare cover opening.</summary>
        private void DrawTransition(IPainter p)
        {
            float t = Now - _transitionSince;
            if (!LeavesBare)
            {
                HeroLoadingPainter.Draw(p, this, HeroLoading.Cover(t));
            }
            else if (_transitionExit == WinExit.Open)
            {
                LotusPainter.Cover(p, LotusIris.Transition(t).Open);
            }
            else
            {
                p.Hit(new Box(0f, 0f, p.Width, p.Height), () => { });
            }
        }

        /// <summary>
        /// While the loading covers the screen, the screen coming up under it is drawn for its pictures, and the loading waits
        /// for them (<see cref="HeroLoading.LongestWait"/> at most): it would else stop on the phone's kept frame as it opens.
        /// </summary>
        private void PrepareUnderLoading(IPainter p, IPictureWarmer? warmer)
        {
            if (!_transitionSwitched || _transitionReady || Now <= _switchedAt)
            {
                return;
            }

            if (warmer == null || LeavesBare || (Screen != Screen.Home && Screen != Screen.RoundLevel))
            {
                _transitionReady = true;
                return;
            }

            void Coming()
            {
                if (Screen == Screen.Home)
                {
                    HomeScreen.Draw(p, this);
                }
                else
                {
                    Round!.Draw(p);
                }
            }

            // Drawn in passing under the full cover, not warmed: what it asks for is made before an idle menu's own work.
            Ahead(p, warmer, Coming);
            // The painter only knows when everything asked for is made: with other work on (the slingshot's first table) the
            // loading waits a short while only.
            _transitionReady = warmer.WarmProgress >= 1f || Now - _switchedAt >= (_busyBefore ? HeroLoading.BusyWait : HeroLoading.LongestWait);
            if (!_transitionReady && Now - _transitionSince > HeroLoading.OpenAt)
            {
                _transitionSince = Now - HeroLoading.OpenAt;
            }
        }

        /// <summary>Draws <paramref name="coming"/> for its pictures only (nothing on it starts), in passing where the painter can.</summary>
        private void Ahead(IPainter p, IPictureWarmer? warmer, Action coming)
        {
            DrawingAhead = Team.Still = true;
            if (p is ITransientPictures passing)
            {
                passing.Transient(coming);
            }
            else
            {
                warmer?.Warm(coming);
            }

            DrawingAhead = Team.Still = false;
        }

        /// <summary>
        /// Home drawn for its pictures only, under the finished scene of an event whose picture is about to fly into the avatar
        /// (<see cref="MemoryLaneHost"/>); true once they are all made (always where the painter makes them as they are drawn).
        /// </summary>
        public bool DrawHomeAhead(IPainter p)
        {
            IPictureWarmer? warmer = p is IPictureWarmer w && w.WarmsPictures ? w : null;
            if (warmer == null)
            {
                return true;
            }

            Ahead(p, warmer, () => HomeScreen.Draw(p, this));
            return warmer.WarmProgress >= 1f;
        }

        /// <summary>The event's page is left for Home under its finished scene (<see cref="MemoryLaneHost.Covers"/>).</summary>
        public void HomeUnderMemory()
        {
            if (Screen != Screen.Home || _overlays.Count > 0)
            {
                EnterHome(click: false);
            }
        }

        /// <summary>The last win's rewards being handed out on Home (<see cref="HomeAfterWin"/>), or null.</summary>
        public HomeReward? HomeReward { get; private set; }

        /// <summary>Every attempt at a round level, kept in the data folder (the owner's word of 2026-12-18; Settings' "Stats" beside Privacy policy).</summary>
        public RoundStatsHost Stats { get; }

        /// <summary>
        /// The app goes to the background (the host's lifecycle): the round statistics' clock stops, and Rooftop Romance's finale
        /// video stops with its sound (it counts as skipped: the chest waits on return).
        /// </summary>
        public void Suspend()
        {
            Stats.Suspend();
            Rooftop.Leave(Now, Sound);
            EarthDay.Leave(Now, Sound);
            if (IsOpen(Overlay.LuckyCatch) || IsOpen(Overlay.MovieNight)) Sound.Track(null);
        }

        /// <summary>The app is back in front: the round statistics' clock runs on.</summary>
        public void Resume() => Stats.Resume();

        /// <summary>What the profile shows of the achievements and the event memories, the photo's flight and its guide (the owner's word of 2026-12-24).</summary>
        public MemoryLaneHost Memory { get; }

        /// <summary>The last level this build carries (a level-number achievement past it is no goal yet).</summary>
        public int LastLevel => Rounds != null ? Rounds.LevelCount : Content.MaxLevel;

        private readonly string _dataFolder;

        /// <summary>The Scene Album's picture → level map of this build's round levels (spec 007).</summary>
        private readonly Func<string, int?> _albumLevels;

        /// <summary>The album's scenes when not the game's (the preview's event scenes), else null.</summary>
        private readonly AlbumCatalog? _album;
        private readonly List<(Overlay Overlay, float OpenedAt)> _overlays = new List<(Overlay, float)>();
        private readonly bool _firstLaunch;

        /// <param name="rounds">
        /// The round levels (spec 006 FR-060): the game builds' only levels; then <paramref name="content"/>'s legacy levels
        /// are never played. Null for the preview's design board frames, which still play the legacy levels.
        /// </param>
        /// <param name="events">The event series the build carries (<see cref="EventPack.Read"/>): those with a page of this build are <see cref="Trails"/>, the others are browsed.</param>
        /// <param name="album">
        /// The album's scenes; null: the game's. The preview's event scenes (frames 320+) pass an event's catalog, its objects
        /// bound by their level hints (the event levels).
        /// </param>
        public DesignApp(string dataFolder, ContentSet content, ISoundOut sound, bool showSplash = true, IAccountPanelGateway? accountGateway = null, OnlineEconomyClient? serverEconomy = null, bool activateServerEconomy = false, IRoundLevelSource? rounds = null, IReadOnlyList<EventPack>? events = null, AlbumCatalog? album = null)
        {
            _dataFolder = dataFolder;
            Stats = new RoundStatsHost(dataFolder);
            Team = new HomeTeamSession(dataFolder);
            BubbleSwitches = new HomeBubbleSwitches(dataFolder);
            Loading = new LoadingTurn(dataFolder);
            EventPlaces = new EventPlaces(dataFolder);
            Rooftop = new RooftopRomanceSession(dataFolder);
            EarthDay = new EarthDaySession(dataFolder);
            FlowerPop = new FlowerPopSession(dataFolder);
            Treasure = new TreasureTrailSession(dataFolder);
            Treasure.Attach(this);
            Pass = new BloomPassSession(dataFolder);
            Pass.Attach(this);
            Race = new GardenRaceSession(dataFolder);
            Race.Attach(this);
            Balloon = new BalloonBattleSession(dataFolder);
            Balloon.Race.Attach(this);
            Fishing = new LuckyCatchSession(dataFolder);
            Fishing.Attach(this);
            Film = new MovieNightSession(dataFolder);
            Film.Attach(this);
            Counter = new ChallengeCounter((kind, amount) =>
            {
                Fishing.Count(kind, amount);
                Film.Count(kind, amount);
            });
            Lives = new LivesSession(dataFolder);
            // A level of the main run ended without a win after a tap (restarted, left): the race's streak ends.
            Stats.Ended = a => { if (a.Set == "main" && a.Outcome != Bloomlings.Client.Meta.Stats.RoundOutcome.Won && (a.Taps > 0 || a.Jams > 0)) { Race.Lose(); Balloon.Race.Lose(); } };
            Content = content;
            Rounds = rounds;
            (Events, Trails, Bingo) = SplitEvents(events ?? Array.Empty<EventPack>(), dataFolder);
            RoundLook.UsePalette(null, string.Empty);
            Sound = sound;
            ServerClient = serverEconomy;
            _serverEconomy = serverEconomy == null ? null : new ServerEconomy(serverEconomy, OnlineRoutines.Run, activateServerEconomy);
            _album = album;
            _albumLevels = AlbumService.PictureLevels(album ?? PlaytestMeta.AlbumCatalog, album == null ? rounds : null);
            Meta = new PlaytestMeta(dataFolder, new SystemClock(), _serverEconomy, _albumLevels, album, rounds);
            foreach (TrailSession trail in Trails)
            {
                trail.Attach(this);
            }

            Bingo?.Attach(this);

            Memory = new MemoryLaneHost(this);
            Memory.Find();
            Purchase.Changed += PurchaseChanged;
            Account = new AccountPanel(accountGateway ?? (serverEconomy != null ? ServerAccountGateway() : new DelegateAccountPanelGateway(
                () => new AccountPanelSnapshot(Meta.Save.LocalPlayerId, Meta.Save.UpdatedAt,
                    Meta.Save.Profile.Name ?? "", Meta.CurrentLevel, Meta.Economy.Petals,
                    "account.panel.guest", AccountSaveState.Device),
                (_, __, done) => done(new AccountPanelReply("account.panel.unavailable")))));
            _firstLaunch = Meta.FirstLaunch;
            Screen = showSplash ? Screen.Splash : Screen.Home;
            if (showSplash)
            {
                Loading.Start();
            }

            StartHomeMotion();
            _serverEconomy?.Synchronize();
            if (!showSplash)
            {
                AfterSplash();
            }
        }

        public void Dispose()
        {
            OnlineRoutines.Dispose(); _serverEconomy?.Dispose(); Account.Close(); Purchase.Close();
        }

        public ContentSet Content { get; }

        /// <summary>
        /// The round levels (spec 006 FR-060), when the build carries them (both APKs): levels 1..<see cref="IRoundLevelSource.LevelCount"/>
        /// open as round levels, and a level past the last one shows "new levels soon" (<see cref="Overlay.NewLevelsSoon"/>).
        /// Null in the preview's legacy frames.
        /// </summary>
        public IRoundLevelSource? Rounds { get; }

        /// <summary>
        /// Home's event bubbles (the owner, 2026-12-09 / 2026-12-10): each the owner's picture sheet as a round set, browsed
        /// with ‹ › and never counted as progress, its pictures in their own colours; empty when the build carries none.
        /// </summary>
        public IReadOnlyList<EventPack> Events { get; }

        /// <summary>
        /// The trail events whose series the build carries (Heart Week, the owner's word of 2026-12-15, first): each with a map page of its
        /// own, its levels played in order, its wins counted and kept and its stops paid; empty when the build carries none.
        /// </summary>
        public IReadOnlyList<TrailSession> Trails { get; }

        /// <summary>The bingo event (<see cref="BingoSession"/>, Summer Bingo), or null when the build carries no series for its cards.</summary>
        public BingoSession? Bingo { get; }

        /// <summary>The trail event whose page is open or whose level plays (<see cref="Overlay.Trail"/>), the last one after.</summary>
        public TrailSession? Trail { get; private set; }

        /// <summary>The trail event of launch <paramref name="eventId"/> (<c>heart_week_2027</c>), or null when the build does not carry it.</summary>
        public TrailSession? TrailOf(string eventId)
        {
            foreach (TrailSession trail in Trails)
            {
                if (trail.Plan.EventId == eventId)
                {
                    return trail;
                }
            }

            return null;
        }

        /// <summary>The series with a page of this build and enough levels for its stops (<see cref="TrailEvents"/>) are trail events, one with every picture of the bingo's cards is the bingo; the others are browsed.</summary>
        private static (IReadOnlyList<EventPack> Browsed, IReadOnlyList<TrailSession> Trails, BingoSession? Bingo) SplitEvents(IReadOnlyList<EventPack> packs, string dataFolder)
        {
            var browsed = new List<EventPack>();
            var trails = new List<TrailSession>();
            BingoSession? bingo = null;
            foreach (EventPack pack in packs)
            {
                if (TrailEvents.Make(pack.Page) is TrailEvent trail && pack.Rounds.LevelCount >= trail.Plan.Stops)
                {
                    trails.Add(new TrailSession(trail, pack, dataFolder));
                }
                else if (bingo == null && pack.Page == BingoEvent.Page && BingoSession.Fits(pack))
                {
                    bingo = new BingoSession(pack, dataFolder);
                }
                else
                {
                    browsed.Add(pack);
                }
            }

            return (browsed, trails, bingo);
        }

        /// <summary>Opens a trail event's map page over Home (its bubble), the next stop in view.</summary>
        public void OpenTrail(TrailSession trail)
        {
            Trail = trail;
            trail.Opened(Now);
            OpenOverlay(Overlay.Trail);
        }

        /// <summary>Back from a trail event's level to its page over Home: a win just counted fills the bar there.</summary>
        public void ReturnToTrail(TrailSession trail)
        {
            GoHome();
            Trail = trail;
            trail.Returned(Now);
            OpenOverlay(Overlay.Trail);
        }

        /// <summary>The page's Level button: the event's next level (its levels play in order, a loss replays it).</summary>
        public void PlayTrail()
        {
            if (Lives.Count(LocalNow) <= 0)
            {
                OpenOverlay(Overlay.NoLives);
                return;
            }

            if (Trail is TrailSession trail && !trail.Game.Done)
            {
                PlayEvent(trail.Pack, trail.Cut.NextLevel(trail.Wins), trail);
            }
        }

        /// <summary>Opens the bingo's page over Home (its bubble), the card last looked at in view.</summary>
        public void OpenBingo()
        {
            Bingo?.Opened(Now);
            OpenOverlay(Overlay.Bingo);
        }

        /// <summary>Back from a bingo level to its page over Home: a win just counted shows there.</summary>
        public void ReturnToBingo()
        {
            GoHome();
            OpenBingo();
        }

        /// <summary>"Pick for me!": the draw that picks a picture and starts its level; with no life left the card that says so, at once.</summary>
        public void DrawBingo()
        {
            if (Lives.Count(LocalNow) <= 0)
            {
                OpenOverlay(Overlay.NoLives);
                return;
            }

            Bingo?.PickForMe(Now);
        }

        /// <summary>Plays the bingo's picture in <paramref name="cell"/> (a won one is not played again).</summary>
        public void PlayBingo(int cell)
        {
            if (Bingo is not BingoSession bingo || bingo.Game.Won(cell))
            {
                return;
            }

            if (Lives.Count(LocalNow) <= 0)
            {
                OpenOverlay(Overlay.NoLives);
                return;
            }

            PlayEvent(bingo.Pack, bingo.LevelOf(cell), bingo);
        }

        /// <summary>
        /// From an event's page into its level as Home's Play goes into one (the owner, 2026-12-26: "is the way to the game not too quick? and what about the loading screen?"): the loading
        /// screen fades in over the page, the level starts under it, and it fades out once the level's pictures are made.
        /// </summary>
        private void PlayEvent(EventPack pack, int index, IEventPage page)
        {
            if (Transitioning)
            {
                return;
            }

            if (!_runtimePreparation && !LoadingAlways)
            {
                OpenEvent(pack, index, page);
                return;
            }

            _transitionSince = Now;
            _transitionEvent = (pack, index, page);
            _transitionSwitched = false;
            _transitionReady = false;
            Loading.Start();
            Sound.Play(SoundCue.Click);
        }

        /// <summary>
        /// Opens level <paramref name="index"/> of <paramref name="pack"/> (1-based, clamped) on the round level screen; a
        /// <paramref name="page"/>'s level counts its win and goes back to it.
        /// </summary>
        public void OpenEvent(EventPack pack, int index, IEventPage? page = null, bool quiet = false)
        {
            int count = pack.Rounds.LevelCount;
            int number = Math.Max(1, Math.Min(count, index));
            if (page == null)
            {
                EventPlaces.Set(pack.Id, number);
            }

            Bloomlings.Core.Rounds.RoundLevel level = pack.Rounds.GetLevel(number);
            RoundPicture? picture = null;
            try
            {
                picture = pack.Rounds.GetPicture(level).Recolored(level.Recolor);
            }
            catch (Exception error) when (error is ContentIntegrityException || error is KeyNotFoundException || error is InvalidOperationException)
            {
            }

            if (!quiet)
            {
                Sound.Play(SoundCue.Click);
            }

            IReadOnlyDictionary<char, string>? palette = picture == null ? null : pack.PaletteOf(picture.Id);
            ShowRound(new RoundLevelScreen(this, number, level, picture, new RoundBrowse(pack, number, count, palette, pack.Id + "/" + (picture?.Id ?? number.ToString(System.Globalization.CultureInfo.InvariantCulture)), page)));
        }

        /// <summary>The round level <see cref="Screen.RoundLevel"/> plays (0 when none).</summary>
        public int RoundLevelNumber => Round?.Level ?? 0;

        /// <summary>The round level screen (spec 006 T026), while <see cref="Screen.RoundLevel"/> shows.</summary>
        public RoundLevelScreen? Round { get; private set; }

        /// <summary>A round level made ahead for its pictures (the splash, an idle Home), taken when it opens.</summary>
        private RoundLevelScreen? _preparedRound;

        /// <summary>Whether Play can start a level: always with round content (past the last one it says "new levels soon").</summary>
        public bool CanStartLevel => Rounds != null || Content.LevelCount > 0;

        /// <summary>
        /// Whether Home offers the Daily Challenge: never with round content (spec 006 FR-063: it stays off until it has round
        /// levels of its own; its card and code stay). The preview's legacy frames keep it.
        /// </summary>
        public bool DailyChallengeAvailable => Rounds == null;

        /// <summary>
        /// The colour of Home's Level plaque for <paramref name="level"/> (the owner, 2026-12-13: red before a Hard level, purple
        /// before a Super Hard one, as the plaque in the level; Play stays green): the round manifest's class, once the game shows that class's colour (the roadmap's
        /// <c>profile.hard</c> / <c>profile.super_hard</c>, as the level's plaque).
        /// </summary>
        public LevelTone ToneOf(int level)
        {
            if (Rounds == null || !Rounds.Has(level))
            {
                return LevelTone.Normal;
            }

            Bloomlings.Core.Rounds.RoundClass c = Rounds.Listed(level).Class;
            if (c == Bloomlings.Core.Rounds.RoundClass.SuperHard && Meta.Progression.IsUnlocked("profile.super_hard"))
            {
                return LevelTone.SuperHard;
            }

            return c == Bloomlings.Core.Rounds.RoundClass.Hard && Meta.Progression.IsUnlocked("profile.hard") ? LevelTone.Hard : LevelTone.Normal;
        }

        /// <summary>Whether <paramref name="level"/> is past the last round level, so "new levels soon" shows instead (spec 006 T028).</summary>
        public bool NewLevelsSoon(int level) => Rounds != null && PlaytestMeta.BeyondLastLevel(level, Rounds.LevelCount);

        public ISoundOut Sound { get; }

        /// <summary>The host's text entry for the profile's name; none in a host without one (the name then stays).</summary>
        public ITextPrompt? TextPrompt { get; set; }

        /// <summary>The phone's share sheet (the round statistics' Share), or null where there is none.</summary>
        public IShareText? ShareText { get; set; }

        /// <summary>The round statistics card's page.</summary>
        public int StatsPage { get; set; }

        /// <summary>When the statistics card's Clear was tapped once (a second tap within 3 s clears).</summary>
        public float StatsClearAt { get; set; } = float.NegativeInfinity;

        /// <summary>The open edit card's state (spec 005 FR-037), made when the card opens.</summary>
        public ProfileEditor? ProfileEditor { get; private set; }

        public PlaytestMeta Meta { get; private set; }

        public AccountPanel Account { get; }
        public OnlineEconomyClient? ServerClient { get; }
        private readonly ServerEconomy? _serverEconomy;

        private Screen _screen;
        public Screen Screen
        {
            get => _screen;
            private set { _screen = value; }
        }

        public LevelScreen? Level { get; private set; }


        /// <summary>Seconds since launch (menu motion and toasts).</summary>
        public float Now { get; private set; }

        /// <summary>
        /// Home's four heroes in motion (spec 005 FR-028), on <see cref="Now"/>'s clock: made when the splash or Home
        /// appears (the splash's carries on into Home, so nothing jumps), updated every drawn frame and tapped by Home's
        /// hero targets.
        /// </summary>
        public HomeMotion HomeMotion { get; private set; } = null!;

        /// <summary>
        /// Whether Home's last frame drew animated heroes or promo scenes (then Home keeps redrawing under a card too).
        /// </summary>
        public bool HomeMoving { get; set; }

        /// <summary>Whether Home shows the playtest's bubble constructor (<see cref="BubbleTuner"/>; the owner, 2026-12-13).</summary>
        public bool BubbleTuner { get; set; }

        /// <summary>
        /// Whether the APK draws its performance meter over the frames (Settings' "FPS" button beside Privacy policy and Stats; the frames drawn, the
        /// drawing time, the waits for pictures and the caches, measured on the phone). Kept in memory only.
        /// </summary>
        public bool PerfMeter { get; set; }

        /// <summary>
        /// How long Home keeps every display frame after it shows (its bar's fill runs then) before its idle motion (the heroes'
        /// breathing and takes, the bubbles' bobbing, the avatar's loop: 24 frames a second at most) is drawn at the calm rate.
        /// </summary>
        public const float HomeSettleSeconds = 1.6f;

        /// <summary>
        /// Seconds since Home was last shown (the clock of its promo scenes, spec 005 FR-032, <see cref="HomePromo.Layers"/>):
        /// from Home's first frame, also after the splash.
        /// </summary>
        public float PromoSeconds => Now - _promoOpenedAt;

        private float _promoOpenedAt;

        /// <summary>The Collection page's opened picture (an index into its entries), or −1 for its grid.</summary>
        public int CollectionDetail { get; set; } = -1;

        /// <summary>The Collection page's page of pictures.</summary>
        public int CollectionPage { get; set; }

        public int ProfileBadgePage { get; set; }
        public float ProfileScrollOffset { get; set; }

        /// <summary>The Store's selected tab (0 shop, 1 cosmetics).</summary>
        public int StoreTab { get; set; }

        /// <summary>The Store cosmetics' page of outfit cards.</summary>
        public int StorePage { get; set; }

        /// <summary>The Store Shop's page of rows (when the rows take more than the page).</summary>
        public int StoreRowsPage { get; set; }
        public float ShopScrollOffset { get; set; }
        public LeaderboardPage? PreviewLeaderboard { get; set; }
        public float LeaderboardScrollOffset { get; set; }
        public float CollectionScrollOffset { get; set; }

        /// <summary>
        /// The screen the Store page returns to: Home, or the page whose bottom menu or Petals "+" opened it (the Wardrobe,
        /// the Leaderboard or the Collection).
        /// </summary>
        public Screen StoreReturn { get; private set; } = Screen.Home;

        public IReadOnlyList<(Overlay Overlay, float OpenedAt)> Overlays => _overlays;

        /// <summary>
        /// The purchase waiting for the player's answer (spec 005 FR-040, the owner's request of 2026-10-06: "Every purchase
        /// needs a confirmation popup"), shown by <see cref="Overlay.Purchase"/>.
        /// </summary>
        public PurchasePanel Purchase { get; } = new PurchasePanel();

        /// <summary>The Android host supplies actual connectivity. Preview/local checks have an available network.</summary>
        public Func<bool> PurchaseNetworkAvailable { get; set; } = () => true;
        public UiRoutineQueue OnlineRoutines { get; } = new UiRoutineQueue();

        /// <summary>The asked item's picture in the confirmation's well, drawn each frame; none for a plain card.</summary>
        public Action<IPainter, Box>? PurchasePicture { get; private set; }

        /// <summary>
        /// The asked picture's height over its width: 1 for the square well, under 1 for a wide one (a clearing style's live
        /// preview takes the card's width; <see cref="ScreenLayout.PurchaseConfirm"/>).
        /// </summary>
        public float PurchaseAspect { get; private set; } = 1f;

        private Action? _purchaseCancelled;
        private Action? _purchaseSucceeded;

        /// <summary>
        /// Whether the Store page's last frame drew the Animations tab, whose live previews loop all the time (spec 005
        /// FR-038 as amended on 2026-10-06): the host keeps drawing frames for them.
        /// </summary>
        public bool StoreMoving { get; set; }

        /// <summary>Whether the card being drawn lies under another open card (it then shows no close button of its own).</summary>
        public bool DrawingCovered { get; private set; }

        /// <summary>The close action of the card being drawn: none for a covered card, so only the top card has a ✕.</summary>
        public Action? CardClose => DrawingCovered ? null : CloseOverlay;

        /// <summary><paramref name="close"/>, or none when the card being drawn is covered by another card.</summary>
        public Action? CardCloseWith(Action close) => DrawingCovered ? null : close;

        /// <summary>
        /// Whether the host should draw another frame soon: animations, the splash, toasts, the one breathing button
        /// (PLAY on Home, CLAIM on the Daily Reward; spec 003 FR-019) and Home's animated heroes, which keep moving under
        /// a card too (spec 005 FR-028), and whatever the last frame showed of the profile's animated avatars and moving
        /// frames (<see cref="Kit.MotionDrawn"/>), on any page.
        /// </summary>
        public bool NeedsFrames =>
            Screen == Screen.Splash
            || PreparingLevel
            || SplashOpening
            || Transitioning
            || (Level != null && Screen == Screen.Level && Level.NeedsFrames)
            || (Round != null && Screen == Screen.RoundLevel && Round.NeedsFrames)
            || (_overlays.Count > 0 && Now - _overlays[_overlays.Count - 1].OpenedAt < 0.4f)
            || (_homeToastUntil > Now)
            || (Screen == Screen.Home && (_overlays.Count == 0 || HomeMoving))
            || (Screen == Screen.Store && StoreMoving)
            || (Screen == Screen.Album && AlbumMoving)
            || IsOpen(Overlay.DailyReward)
            || IsOpen(Overlay.MiniGame)
            || IsOpen(Overlay.MiniGamePhysics)
            || IsOpen(Overlay.MiniGameGarden)
            || IsOpen(Overlay.MiniGameNectar)
            || IsOpen(Overlay.MiniGameDroplet)
            || IsOpen(Overlay.MiniGameLadybug)
            || IsOpen(Overlay.MiniGameLucky)
            || IsOpen(Overlay.MiniGameRooftop)
            || IsOpen(Overlay.MiniGameEarthDay)
            || IsOpen(Overlay.MiniGameButterfly)
            || IsOpen(Overlay.MiniGameFlowerPop)
            || IsOpen(Overlay.MiniGameTreasure)
            || IsOpen(Overlay.HomeTeam)
            || IsOpen(Overlay.Trail)
            || IsOpen(Overlay.Bingo)
            || IsOpen(Overlay.BloomRewards)
            || IsOpen(Overlay.BloomPass)
            || IsOpen(Overlay.GardenRace)
            || IsOpen(Overlay.BalloonBattle)
            || IsOpen(Overlay.NoLives)
            || IsOpen(Overlay.LuckyCatch)
            || IsOpen(Overlay.MovieNight)
            || (Screen == Screen.Home && LivesUi.Moving(this))
            || IsOpen(Overlay.Explainer)
            || Now - _explainerClosedAt < ExplainerClock.AfterCloseSeconds
            || (IsOpen(Overlay.RoundStats) && Now - StatsClearAt < RoundStatsCard.ClearSeconds + 0.1f)
            || Memory.Fast
            || Memory.Breathing
            || OnlineRoutines.HasWork
            || IsOpen(Overlay.Purchase)
            || (IsOpen(Overlay.Account) && Account.Busy)
            || Kit.MotionDrawn;

        /// <summary>
        /// Whether the only motion left is slow: the open win or milestone card's (turning rays, falling petals, Next
        /// breathing, the hero's 24 fps frames), or Home's heroes and petals under a settled card (but the Daily Reward's
        /// breathing CLAIM), or the profile's animated avatars and moving frames on the profile, Edit profile and the
        /// Leaderboard (24 frames a second at most). The host may then draw at about 30 frames a second instead of every display frame, to save
        /// battery.
        /// </summary>
        public bool Calm =>
            (_overlays.Count == 0 || Now - _overlays[_overlays.Count - 1].OpenedAt >= 0.4f)
            && _homeToastUntil <= Now
            && !Memory.Fast
            && ((Screen == Screen.Level && Level != null && Level.OnlyCelebrating)
                || (Screen == Screen.RoundLevel && Round != null && (Round.OnlyCelebrating || (_overlays.Count == 0 && !Transitioning && !SplashOpening && Round.OnlyIdling)))
                || (Screen == Screen.Home && _overlays.Count == 0 && HomeReward == null && !BubbleTuner && !Transitioning && !SplashOpening && Now - _promoOpenedAt >= HomeSettleSeconds)
                || (Screen == Screen.Home && _overlays.Count > 0 && !IsOpen(Overlay.DailyReward) && !IsOpen(Overlay.BloomRewards) && !IsOpen(Overlay.BloomPass) && !IsOpen(Overlay.GardenRace) && !IsOpen(Overlay.BalloonBattle) && !IsOpen(Overlay.NoLives) && !(IsOpen(Overlay.LuckyCatch) && !Fishing.Resting(Now)) && !(IsOpen(Overlay.MovieNight) && !Film.Resting(Now)) && !IsOpen(Overlay.MiniGame) && !IsOpen(Overlay.MiniGamePhysics) && !IsOpen(Overlay.MiniGameGarden) && !IsOpen(Overlay.MiniGameNectar) && !IsOpen(Overlay.MiniGameDroplet) && !IsOpen(Overlay.MiniGameLadybug) && !IsOpen(Overlay.MiniGameLucky) && !IsOpen(Overlay.MiniGameRooftop) && !IsOpen(Overlay.MiniGameEarthDay) && !IsOpen(Overlay.MiniGameButterfly) && !IsOpen(Overlay.MiniGameFlowerPop) && !IsOpen(Overlay.MiniGameTreasure) && !IsOpen(Overlay.HomeTeam) && !IsOpen(Overlay.Trail) && (!IsOpen(Overlay.Bingo) || (Bingo != null && Bingo.Resting(Now))) && !IsOpen(Overlay.Explainer))
                || (Screen == Screen.Store && StoreMoving && _overlays.Count == 0)
                || ((Kit.MotionDrawn || Memory.Breathing) && (Screen == Screen.Profile || Screen == Screen.Leaderboard)));

        private string? _homeToast;
        private float _homeToastUntil;

        /// <summary>Repeat only beyond the last bundled level; a missing level inside the catalog is a build error.</summary>
        public int Resolve(int levelNumber)
        {
            if (levelNumber < 1) throw new ArgumentOutOfRangeException(nameof(levelNumber));
            if (Content.TryGetLevel(levelNumber, out _)) return levelNumber;
            if (Content.LevelCount == 0 || levelNumber <= Content.MaxLevel)
                throw new ContentIntegrityException("levels", "Missing bundled level " + levelNumber + "; rebuild with the complete launch catalog and curated tutorials.");
            return Content.LevelNumbers[(levelNumber - 1) % Content.LevelCount];
        }

        // ---- Navigation ----

        private void AfterSplash()
        {
            if (_firstLaunch && Rounds != null)
            {
                OpenRound(Meta.CurrentLevel);
            }
            else if (_firstLaunch)
            {
                ClearOverlays();
                Level = _firstPreparedLevel ?? new LevelScreen(this, Meta.CurrentLevel);
                Level.RestartIntroAnimation();
                _firstPreparedLevel = null;
                Screen = Screen.Level;
                _levelPrepared = true;
            }
            else
            {
                GoHome();
            }
        }

        public void StartLevel()
        {
            // No life left (the owner's word of 2026-12-20): "Out of lives" with the time to the next one instead.
            if (Lives.Count(LocalNow) <= 0)
            {
                OpenOverlay(Overlay.NoLives);
                return;
            }

            if (NewLevelsSoon(Meta.CurrentLevel)) ShowNewLevelsSoon();
            else if (_runtimePreparation) NextLevel(); else LoadLevel(Meta.CurrentLevel);
        }

        /// <summary>
        /// On to the next level: a loading screen (<see cref="HeroLoading"/>) fades in, the level starts under it, and it
        /// fades out on the level once its pictures are made.
        /// </summary>
        public void NextLevel()
        {
            if (Transitioning)
            {
                return;
            }

            if (NewLevelsSoon(Meta.CurrentLevel))
            {
                // The last round level is won: no level follows yet (spec 006 T028).
                ShowNewLevelsSoon();
                return;
            }

            _transitionSince = Now;
            _transitionLevel = Meta.CurrentLevel;
            _transitionSwitched = false;
            _transitionReady = false;
            Loading.Start();
            Sound.Play(SoundCue.Click);
        }

        /// <summary>
        /// The win's Continue on a level of the main run (the owner's word and video of 2026-12-18: "after the rounds we go
        /// to Home, not on; the player starts the next level from there, and gets what he earned for the bubbles"): every
        /// mini-game gets its tokens for the win at once (<see cref="MiniGameTokens.ForWin"/>; the prototype has all four
        /// open), a loading screen fades in over the win and out on Home, and Home hands the rewards out
        /// (<see cref="HomeRewards"/>): Play's level turning, the bar's token, the tokens flying into their bubbles.
        /// </summary>
        public void HomeAfterWin(int wonLevel, DifficultyClass difficulty, WinExit exit = WinExit.Loading)
        {
            if (Transitioning)
            {
                return;
            }

            int tokens = MiniGameTokens.ForWin(difficulty);
            var games = new List<MiniGameToken>();
            var amounts = new List<int>();
            foreach (MiniGameToken game in MiniGameTokens.Prototype)
            {
                int amount = HomeRewards.Credit(this, game, game == MiniGameToken.Snail || game == MiniGameToken.Balloon ? tokens : MiniGameTokens.Amount(game, tokens));
                if (amount > 0)
                {
                    games.Add(game);
                    amounts.Add(amount);
                }
            }

            HomeReward = new HomeReward(wonLevel, Meta.CurrentLevel, tokens, games, amounts);
            // A finale that stands in Home's garden or on the closed cover goes straight to the opening (WinLooks).
            _transitionSince = exit == WinExit.Loading ? Now : Now - LotusIris.OpenAt;
            _transitionExit = exit;
            _leftWin = exit == WinExit.Loading ? null : Round;
            if (exit == WinExit.Fade)
            {
                Team.ArriveFromWin(Now);
            }

            _leftWinSince = Round != null ? Round.UiNow - Round.EndShownAt : 0f;
            _transitionLevel = Meta.CurrentLevel;
            _transitionSwitched = false;
            _transitionReady = false;
            _transitionHome = true;
            if (exit == WinExit.Loading)
            {
                Loading.Start();
            }

            Sound.Play(SoundCue.Click);
        }

        /// <summary>Whether a loading between two screens shows.</summary>
        public bool Transitioning => _transitionSince >= 0f;

        public bool PreparingLevel => _runtimePreparation && Screen == Screen.Level && !_levelPrepared;

        /// <summary>Whether the splash is fading out on the first screen.</summary>
        public bool SplashOpening => _splashOpenSince >= 0f;

        public void LoadLevel(int levelNumber)
        {
            if (Rounds != null)
            {
                OpenRound(levelNumber);
                return;
            }

            ClearOverlays();
            Level = _firstPreparedLevel?.Level == levelNumber ? _firstPreparedLevel : new LevelScreen(this, levelNumber);
            Level.RestartIntroAnimation();
            _firstPreparedLevel = null;
            _levelPrepared = false;
            Screen = Screen.Level;
        }

        /// <summary>
        /// Opens round level <paramref name="levelNumber"/> (spec 006 T026) on the round rules' level screen, or "new levels
        /// soon" past the last one: the one place every round level starts.
        /// </summary>
        private void OpenRound(int levelNumber)
        {
            if (Rounds == null || NewLevelsSoon(levelNumber))
            {
                ShowNewLevelsSoon();
                return;
            }

            ClearOverlays();
            Level = null;
            _firstPreparedLevel = null;
            _levelPrepared = true;
            int number = Math.Max(1, levelNumber);
            Round = _preparedRound?.Level == number ? _preparedRound : MakeRound(number);
            _preparedRound = null;
            Round.RestartIntroAnimation();
            Screen = Screen.RoundLevel;
        }

        /// <summary>Plays a given round level screen (the preview's and the frame-time harness's synthetic boards).</summary>
        public void ShowRound(RoundLevelScreen screen)
        {
            ClearOverlays();
            Level = null;
            _firstPreparedLevel = null;
            _levelPrepared = true;
            Round = screen;
            Screen = Screen.RoundLevel;
            // An event pack's picture shows in its own colours; every other level in the round palette.
            RoundLook.UsePalette(screen.Browse?.Palette, screen.Browse?.Tag ?? string.Empty);
        }

        /// <summary>A round level's screen from the round source, with its picture when the source carries it.</summary>
        private RoundLevelScreen MakeRound(int number)
        {
            Bloomlings.Core.Rounds.RoundLevel level = Rounds!.GetLevel(number);
            RoundPicture? picture = null;
            try
            {
                // the level's finished picture: the approved one with its recolouring (rules 17 §3 and §6, 2026-11-01)
                picture = Rounds.GetPicture(level).Recolored(level.Recolor);
            }
            catch (Exception error) when (error is ContentIntegrityException || error is KeyNotFoundException || error is InvalidOperationException)
            {
                // The win then shows the level's own rows as its finished picture.
            }

            return new RoundLevelScreen(this, number, level, picture);
        }

        /// <summary>Draws round level <paramref name="number"/> ahead for its pictures (the splash, an idle Home).</summary>
        private void WarmRound(IPainter p, int number)
        {
            if (_preparedRound?.Level != number)
            {
                _preparedRound = MakeRound(number);
            }

            _preparedRound.Draw(p);
        }

        /// <summary>Home with the "new levels soon" card over it (spec 006 FR-060, T028).</summary>
        public void ShowNewLevelsSoon()
        {
            if (Screen != Screen.Home)
            {
                GoHome();
            }
            else
            {
                ClearOverlays();
            }

            OpenOverlay(Overlay.NewLevelsSoon);
        }

        public void GoHome()
        {
            // Home's heroes start over, unless Home follows the splash, whose heroes already move.
            if (Screen != Screen.Splash)
            {
                StartHomeMotion();
            }

            ClearOverlays();
            Level = null;
            Round = null;
            RoundLook.UsePalette(null, string.Empty);
            Screen = Screen.Home;
            _promoOpenedAt = Now;

            // The Daily Reward no longer opens by itself (spec 005 FR-050, the owner, 2026-10-09): the Daily scene's "!"
            // calls for it until it is opened that day.
        }

        /// <summary>Opens the Wardrobe's "new looks are coming soon" page over Home (the 3D Wardrobe was removed on 2026-12-09).</summary>
        public void OpenWardrobe()
        {
            Sound.Play(SoundCue.Click);
            ClearOverlays();
            Screen = Screen.Wardrobe;
        }

        /// <summary>Back from the Wardrobe to Home (without reopening the Daily Reward).</summary>
        public void CloseWardrobe() => EnterHome(click: true);

        /// <summary>Home from a page (the Wardrobe, the Store, the Leaderboard or the Collection), without reopening the Daily Reward; its heroes start over.</summary>
        private void EnterHome(bool click)
        {
            if (click)
            {
                Sound.Play(SoundCue.Click);
            }

            ClearOverlays();
            StartHomeMotion();
            Screen = Screen.Home;
        }

        /// <summary>
        /// The bottom menu's place of the screen now (spec 005 FR-030): the Shop on the Store page, the Wardrobe on the
        /// Wardrobe, the Leaderboard and the Collection on their pages, else Home.
        /// </summary>
        public NavPlace ActivePlace => Screen switch
        {
            Screen.Store => NavPlace.Shop,
            Screen.Wardrobe => NavPlace.Wardrobe,
            Screen.Leaderboard => NavPlace.Leaderboard,
            Screen.Collection => NavPlace.Collection,
            Screen.Album => NavPlace.Album,
            _ => NavPlace.Home,
        };

        /// <summary>
        /// Whether a place of the bottom menu is open now (<see cref="BottomNav.IsOpen"/> with Home's look): a locked one
        /// still shows and opens its page, which says from which level it is available (<see cref="UnlockLevel"/>).
        /// </summary>
        public bool PlaceOpen(NavPlace place) => BottomNav.IsOpen(place, HomeScreen.Look(this));

        /// <summary>The level a locked place's page names: its unlock's level in the progression's own roadmap (<see cref="BottomNav.UnlockLevel"/>).</summary>
        public int UnlockLevel(NavPlace place) => BottomNav.UnlockLevel(place, Meta.Progression.Roadmap.LevelOf);

        /// <summary>
        /// A tap on a place of the bottom menu (spec 005 FR-030), with the click, straight from any page: the Shop opens the
        /// Store page (<see cref="OpenStore"/>, its back returning to the page it was opened from), the Wardrobe "My Glade" over
        /// Home (<see cref="OpenTeam"/>, what the Looks bubble did, the owner's word of 2026-12-20; its coming-soon page while
        /// Home's team is not in, <see cref="TeamReady"/>), Home returns to Home, the Leaderboard and the Collection open their pages (<see cref="OpenLeaderboard"/>,
        /// <see cref="OpenCollection"/>; the owner's request of 2026-10-04: "All the menu's places must be a separate page.
        /// Not popups."). The active place does nothing. A locked place opens its page all the same, which then shows the
        /// locked notice instead of its content (<see cref="PlaceOpen"/>; the owner's request of 2026-10-04).
        /// </summary>
        public void Navigate(NavPlace place)
        {
            if (place == ActivePlace)
            {
                return;
            }

            switch (place)
            {
                case NavPlace.Shop:
                    OpenStore();
                    break;
                case NavPlace.Wardrobe:
                    if (TeamReady)
                    {
                        if (Screen == Screen.Home)
                        {
                            Sound.Play(SoundCue.Click);
                        }
                        else
                        {
                            EnterHome(click: true);
                        }

                        OpenTeam(null);
                    }
                    else
                    {
                        OpenWardrobe();
                    }

                    break;
                case NavPlace.Leaderboard:
                    OpenLeaderboard();
                    break;
                case NavPlace.Collection:
                    // Switched off since spec 007 (not in the menu); kept so its page still opens if asked.
                    OpenCollection();
                    break;
                case NavPlace.Album:
                    OpenAlbum();
                    break;
                default:
                    EnterHome(click: true);
                    break;
            }
        }

        // ---- The Scene Album (spec 007-scene-album) ----

        /// <summary>The album's shown scene, an index into <see cref="AlbumService.Shown"/>.</summary>
        public int AlbumIndex { get; private set; }

        /// <summary>The object whose sheet is open (its id in the shown scene), or null.</summary>
        public string? AlbumSheet { get; private set; }

        /// <summary>When the object sheet opened (its rise, the golden outline, the card's lift).</summary>
        public float AlbumSheetSince => Now - _albumSheetAt;

        /// <summary>The last turn's direction (+1 to the next scene, −1 back) and the seconds since (the page turn, <see cref="AlbumNotebook.TurnSeconds"/>).</summary>
        public (int Step, float Since) AlbumTurn => (_albumTurnStep, Now - _albumTurnAt);

        /// <summary>The shown scene's new reveals (their colour's return) and the seconds since it showed.</summary>
        public (IReadOnlyList<string> Ids, float Since) AlbumReveals => (_albumReveals, Now - _albumShownAt);

        /// <summary>Whether the album page's last frame had motion (a reveal, a snap, the sheet): the host keeps drawing frames.</summary>
        public bool AlbumMoving { get; set; }

        /// <summary>Whether the chest's tooltip is open (spec 007 FR-012: a tap on the chest), and the seconds since it opened.</summary>
        public bool AlbumTipOpen { get; private set; }

        public float AlbumTipSince => Now - _albumTipAt;

        /// <summary>
        /// Whether All Scenes, the album's contents, is shown over the page (the owner's mockup of 2026-12-16: the four
        /// squares at the header's right), how far its list is scrolled and the seconds since it opened.
        /// </summary>
        public bool AlbumContents { get; private set; }

        public float AlbumContentsScroll { get; set; }

        public float AlbumContentsSince => Now - _albumContentsAt;

        private float _albumContentsAt = -10f;
        private float _albumTipAt = -10f;
        private float _albumSheetAt = -10f;
        private float _albumTurnAt = -10f;
        private int _albumTurnStep;
        private float _albumShownAt = -10f;
        private IReadOnlyList<string> _albumReveals = Array.Empty<string>();

        /// <summary>
        /// Opens the Scene Album page (spec 007 FR-004 as the owner set it on 2026-12-16, <see cref="AlbumService.OpeningIndex"/>):
        /// on the first scene with new pictures, else the first collected one whose reward waits, else the scene being
        /// collected, else the last viewed. Locked before L27, the page says so.
        /// </summary>
        public void OpenAlbum()
        {
            Sound.Play(SoundCue.Click);
            ClearOverlays();
            AlbumSheet = null;
            AlbumTipOpen = false;
            AlbumContents = false;
            _albumTurnAt = -10f;
            Screen = Screen.Album;
            if (Meta.Album.IsUnlocked)
            {
                AlbumIndex = Math.Max(0, Meta.Album.OpeningIndex());
                ShowAlbumScene();
            }
        }

        /// <summary>
        /// Turns the album by <paramref name="step"/> scenes (a swipe or an arrow: one page at a time, no cycling at the ends,
        /// the page turning over); the object sheet closes.
        /// </summary>
        public void TurnAlbum(int step)
        {
            int count = Meta.Album.Shown.Count;
            int next = AlbumIndex + Math.Sign(step);
            if (step == 0 || next < 0 || next >= count)
            {
                return;
            }

            Sound.Play(SoundCue.Click);
            AlbumSheet = null;
            AlbumTipOpen = false;
            AlbumIndex = next;
            _albumTurnStep = Math.Sign(step);
            _albumTurnAt = Now;
            ShowAlbumScene();

            // Its new pictures come back to colour once the page lies (the owner's page turn of 2026-12-16).
            _albumShownAt = Now + AlbumNotebook.TurnSeconds;
        }

        /// <summary>The shown scene: its new reveals start their colour's return and it counts as viewed (<see cref="AlbumService.Viewed"/>).</summary>
        private void ShowAlbumScene()
        {
            IReadOnlyList<Bloomlings.Client.Meta.Album.AlbumScene> shown = Meta.Album.Shown;
            if (AlbumIndex < 0 || AlbumIndex >= shown.Count)
            {
                return;
            }

            _albumReveals = Meta.Album.NewReveals(shown[AlbumIndex]);
            _albumShownAt = Now;
            Meta.Album.Viewed(shown[AlbumIndex]);
        }

        /// <summary>All Scenes' button: the album's contents open over the page, scrolled to the top.</summary>
        public void OpenAlbumContents()
        {
            Sound.Play(SoundCue.Click);
            AlbumSheet = null;
            AlbumTipOpen = false;
            AlbumContents = true;
            AlbumContentsScroll = 0f;
            _albumContentsAt = Now;
        }

        /// <summary>The book (or back) on All Scenes: the page shows again on the scene it showed.</summary>
        public void CloseAlbumContents()
        {
            Sound.Play(SoundCue.Click);
            AlbumContents = false;
        }

        /// <summary>
        /// A tap on an available scene's card in All Scenes: the album opens on that scene (no slide), its new pictures
        /// coming back to colour. A scene not available yet does nothing.
        /// </summary>
        public void OpenAlbumAt(int index)
        {
            if (!Meta.Album.IsAvailable(index))
            {
                return;
            }

            Sound.Play(SoundCue.Click);
            AlbumContents = false;
            AlbumSheet = null;
            AlbumTipOpen = false;
            AlbumIndex = index;
            _albumTurnAt = -10f;
            ShowAlbumScene();
        }

        /// <summary>A tap on an object or its medallion (spec 007 FR-009, FR-010): its sheet opens; the carousel stays.</summary>
        public void OpenAlbumObject(string id)
        {
            Sound.Play(SoundCue.Click);
            AlbumTipOpen = false;
            AlbumSheet = id;
            _albumSheetAt = Now;
        }

        /// <summary>A tap on the chest (spec 007 FR-012): its tooltip opens with the contents, a second tap closes it.</summary>
        public void ToggleAlbumChest()
        {
            Sound.Play(SoundCue.Click);
            AlbumTipOpen = !AlbumTipOpen;
            _albumTipAt = Now;
        }

        /// <summary>Closes the chest's tooltip (a tap outside it, the system back).</summary>
        public void CloseAlbumChest() => AlbumTipOpen = false;

        /// <summary>Closes the object sheet (its ×, a swipe down, a tap outside, the system back).</summary>
        public void CloseAlbumSheet()
        {
            if (AlbumSheet != null)
            {
                Sound.Play(SoundCue.Click);
                AlbumSheet = null;
            }
        }

        /// <summary>"Continue playing" (spec 007 FR-009): the next available level starts (not the object's level).</summary>
        public void AlbumContinue()
        {
            AlbumSheet = null;
            StartLevel();
        }

        /// <summary>
        /// The tooltip's Claim: claims the shown scene's chest once (spec 007 FR-012: Petals, a Return and an Extra Slot charge in
        /// one grant): a gift, no purchase confirmation; the tooltip stays and says "Reward claimed".
        /// </summary>
        public void ClaimAlbumReward()
        {
            IReadOnlyList<Bloomlings.Client.Meta.Album.AlbumScene> shown = Meta.Album.Shown;
            if (AlbumIndex < 0 || AlbumIndex >= shown.Count)
            {
                return;
            }

            long before = Meta.Economy.Petals;
            if (Meta.Album.Claim(shown[AlbumIndex]) != null)
            {
                Sound.Play(SoundCue.PodDone);
                RewardBurst(before);
            }
            else if (!Meta.Album.CanPay)
            {
                HomeToast(PlaytestText.T("purchase.server_reward_unavailable"));
            }
        }

        /// <summary>Back on the album: All Scenes goes back to the page, the tooltip or the object sheet closes, else Home.</summary>
        public void AlbumBack()
        {
            if (AlbumContents)
            {
                CloseAlbumContents();
                return;
            }

            if (AlbumTipOpen)
            {
                CloseAlbumChest();
                return;
            }

            if (AlbumSheet != null)
            {
                CloseAlbumSheet();
                return;
            }

            EnterHome(click: true);
        }

        /// <summary>Opens the Leaderboard page (spec 005 FR-030, contracts/look.md §6.8), locked before L10.</summary>
        public void OpenLeaderboard()
        {
            Sound.Play(SoundCue.Click);
            ClearOverlays();
            Screen = Screen.Leaderboard;
        }

        /// <summary>Back from the Leaderboard page to Home (without reopening the Daily Reward).</summary>
        public void CloseLeaderboard() => EnterHome(click: true);

        /// <summary>
        /// Opens the Collection page (spec 005 FR-030, contracts/look.md §6.9) on its grid's first page, locked before its
        /// first picture.
        /// </summary>
        public void OpenCollection()
        {
            Sound.Play(SoundCue.Click);
            ClearOverlays();
            CollectionDetail = -1;
            CollectionPage = 0;
            CollectionScrollOffset = 0;
            Screen = Screen.Collection;
        }

        /// <summary>
        /// Back on the Collection page (its back button and the system back): from a picture's detail to the grid, from the
        /// grid to Home (without reopening the Daily Reward).
        /// </summary>
        public void CollectionBack()
        {
            if (CollectionDetail >= 0)
            {
                Sound.Play(SoundCue.Click);
                CollectionDetail = -1;
                return;
            }

            EnterHome(click: true);
        }

        /// <summary>
        /// Opens the Store page (spec 005 FR-029) on its first pages: from Home (the bottom menu's Shop, the Petals pill's
        /// "+") or from the Wardrobe, the Leaderboard or the Collection page (the same two), where its back returns
        /// (<see cref="StoreReturn"/>).
        /// </summary>
        private ProfileEditor? _storeProfileDraft;
        private float _storeProfileScroll;
        public void OpenStoreFromProfileEdit()
        {
            var draft=ProfileEditor;float scroll=ProfileScrollOffset;OpenStore();_storeProfileDraft=draft;_storeProfileScroll=scroll;
        }

        public void OpenStore()
        {
            _storeProfileDraft=null;
            Sound.Play(SoundCue.Click);
            StoreReturn = Screen == Screen.Wardrobe || Screen == Screen.Leaderboard || Screen == Screen.Collection || Screen == Screen.Album || Screen == Screen.Profile ? Screen : Screen.Home;
            ClearOverlays();
            StorePage = 0;
            StoreRowsPage = 0;
            StoreTab = 0;
            ShopScrollOffset = 0f;
            Screen = Screen.Store;
        }

        /// <summary>Back from the Store page to where it was opened (Home without reopening the Daily Reward, or the page).</summary>
        public void CloseStore()
        {
            Sound.Play(SoundCue.Click);
            ClearOverlays();
            if (StoreReturn == Screen.Home)
            {
                StartHomeMotion();
            }

            Screen = StoreReturn;
            if(Screen==Screen.Profile&&_storeProfileDraft!=null)
            {
                ProfileEditor=_storeProfileDraft;ProfileScrollOffset=_storeProfileScroll;_storeProfileDraft=null;OpenOverlay(Overlay.ProfileEdit);
            }

        }

        /// <summary>
        /// The system back (Android): closes the top card as its close does (the Remove Ads card, the Daily Reward, Settings,
        /// the pause); else does what a page's back button does, on the Store page, the Wardrobe, the Leaderboard and the
        /// Collection (a picture's detail back to the grid, the grid to Home). False anywhere else (the host then does what
        /// the system does).
        /// </summary>
        public bool Back()
        {
            // The photo on its way into the profile, or the guide leading to it: back waits; so it does while an event's level is about to start under its loading.
            if (Memory.HoldsBack || _transitionEvent != null)
            {
                return true;
            }

            if (_overlays.Count > 0 && _overlays[_overlays.Count - 1].Overlay == Overlay.MemoryPhoto)
            {
                CloseMemory();
                return true;
            }

            // A makeover's finale plays by itself: back does nothing in its first seconds and skips its video once Skip shows (and
            // the event's own overlay closes first).
            if (_overlays.Count > 0 && MakeoverOn(_overlays[_overlays.Count - 1].Overlay) is MakeoverSession makeover && makeover.Back(Now, Sound))
            {
                return true;
            }

            if (_overlays.Count > 0 && _overlays[_overlays.Count - 1].Overlay == Overlay.HomeTeam)
            {
                CloseTeam(false);
                return true;
            }

            // Treasure Trail: back closes a chest's preview first, then the map, then the page.
            if (_overlays.Count > 0 && _overlays[_overlays.Count - 1].Overlay == Overlay.MiniGameTreasure && Treasure.Back())
            {
                return true;
            }

            // The pass: while a claimed reward's show covers the page back does what a tap does there.
            if (_overlays.Count > 0 && _overlays[_overlays.Count - 1].Overlay == Overlay.BloomPass && Pass.Show != null && Pass.Show.Covers(Now))
            {
                Pass.Show.Tap(Now);
                return true;
            }

            // The bingo: back puts the picture in front into its place first, then closes the page.
            if (_overlays.Count > 0 && _overlays[_overlays.Count - 1].Overlay == Overlay.Bingo && Bingo != null && Bingo.Back(Now))
            {
                return true;
            }

            if (_overlays.Count > 0)
            {
                CloseOverlay();
                return true;
            }

            switch (Screen)
            {
                case Screen.Store:
                    CloseStore();
                    return true;
                case Screen.Wardrobe:
                    CloseWardrobe();
                    return true;
                case Screen.Leaderboard:
                    CloseLeaderboard();
                    return true;
                case Screen.Collection:
                    CollectionBack();
                    return true;
                case Screen.Album:
                    AlbumBack();
                    return true;
                case Screen.Profile:
                    CloseProfile();
                    return true;
                case Screen.Achievements:
                case Screen.Memories:
                    ProfileBack();
                    return true;
                case Screen.RoundLevel:
                    if (WinLooks.Minimal && Round is { Won: true, EndShownAt: >= 0f } && (Round.Browse == null || Round.Browse.Page != null))
                    {
                        // No Pause on these finales: back is their button (an event's picture is left for Home, as before).
                        if (Round.UiNow - Round.EndShownAt >= WinLooks.TapAt)
                        {
                            Round.Next();
                        }

                        return true;
                    }

                    LeaveRound();
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>Home's heroes start their motion now (<see cref="HomeMotion"/>).</summary>
        private void StartHomeMotion()
        {
            HomeMotion = new HomeMotion(Now);
            _promoOpenedAt = Now;
            HeroMenu = null;
        }

        /// <summary>The hero whose video look's choice bubble is open on Home (the pilot of 2026-12-09), or null.</summary>
        public Bloomlings.Core.Variants.Family? HeroMenu { get; private set; }

        private float _heroMenuAt;

        /// <summary>Seconds since the hero's choice bubble opened.</summary>
        public float HeroMenuSince => Now - _heroMenuAt;

        /// <summary>A tap on a video hero: its choice bubble opens, or closes when open.</summary>
        public void ToggleHeroMenu(Bloomlings.Core.Variants.Family family)
        {
            HeroMenu = HeroMenu == family ? (Bloomlings.Core.Variants.Family?)null : family;
            _heroMenuAt = Now;
        }

        public void CloseHeroMenu() => HeroMenu = null;

        /// <summary>A choice in the bubble: the hero plays it now and the bubble closes.</summary>
        public void PlayHeroAction(Bloomlings.Core.Variants.Family family, HeroVideoAction action)
        {
            HomeMotion.Video(family)?.Play(action, Now);
            HeroMenu = null;
        }

        public void OpenOverlay(Overlay overlay)
        {
            if (overlay == Overlay.Account) Account.Open();
            if (overlay == Overlay.Settings) SettingsScroll = 0f;
            Sound.Play(SoundCue.Click);
            _overlays.Add((overlay, Now));
        }

        public void CloseOverlay()
        {
            if (_overlays.Count > 0)
            {
                MakeoverOn(_overlays[_overlays.Count - 1].Overlay)?.Leave(Now, Sound);
                if (_overlays[_overlays.Count - 1].Overlay == Overlay.MiniGameTreasure) Treasure.Leave();
                if (_overlays[_overlays.Count - 1].Overlay == Overlay.BloomPass)
                {
                    Pass.SeenAll();
                    Pass.EndShow();
                }

                if (_overlays[_overlays.Count - 1].Overlay == Overlay.Trail) Trail?.Leave();
                if (_overlays[_overlays.Count - 1].Overlay == Overlay.Bingo) Bingo?.Leave();
                if (_overlays[_overlays.Count - 1].Overlay == Overlay.LuckyCatch) Fishing.Leave();
                if (_overlays[_overlays.Count - 1].Overlay == Overlay.MovieNight) Film.Leave();
                if (_overlays[_overlays.Count - 1].Overlay == Overlay.Account) Account.Close();
                if (_overlays[_overlays.Count - 1].Overlay == Overlay.Explainer)
                {
                    _explainer = null;
                    _explainerClock = null;
                    _explainerClosedAt = Now;
                }

                bool purchase = _overlays[_overlays.Count - 1].Overlay == Overlay.Purchase;
                _overlays.RemoveAt(_overlays.Count - 1);
                Sound.Play(SoundCue.Click);
                if (purchase)
                {
                    // Closed without Buy (Cancel, the system back): nothing is bought.
                    DropPurchase();
                }
            }
        }

        /// <summary>Closes presentation; sent online purchases remain in their durable owner-scoped outbox.</summary>
        private void ClearOverlays()
        {
            if (IsOpen(Overlay.BloomPass))
            {
                Pass.SeenAll();
                Pass.EndShow();
            }

            if (IsOpen(Overlay.Trail)) Trail?.Leave();
            if (IsOpen(Overlay.Bingo)) Bingo?.Leave();
            if (IsOpen(Overlay.LuckyCatch)) Fishing.Leave();
            if (IsOpen(Overlay.MovieNight)) Film.Leave();
            _overlays.Clear();
            Purchase.Close();
            PurchasePicture = null;
            PurchaseAspect = 1f;
            _purchaseCancelled = null;
        }

        /// <summary>
        /// Asks to confirm a purchase (spec 005 FR-040): the confirmation card opens over everything with the item's
        /// <paramref name="picture"/>, its name and its price; <paramref name="buy"/> runs only on its Buy, and
        /// <paramref name="cancelled"/> when it is closed without (Cancel, the system back). Nothing is spent before.
        /// </summary>
        public void ConfirmPurchase(PurchaseOffer offer, Action<IPainter, Box>? picture, Func<bool> buy, Action? cancelled = null,
            Func<PurchaseOffer>? currentOffer = null, Action? onPurchased = null, float pictureAspect = 1f)
        {
            if (ServerClient != null)
            {
                if (offer.RealMoney || offer.ProductKind == null || offer.ProductTarget == null)
                { HomeToast(PlaytestText.T("purchase.server_billing_unavailable")); return; }
                ShowPurchase(offer, picture, new OnlinePurchaseOperation(ServerClient, offer.ProductKind, offer.ProductTarget, OnlineRoutines.Run), cancelled, onPurchased, pictureAspect);
                return;
            }
            var operation = new LocalPurchaseOperation(() => Meta.Save.LocalPlayerId, () => PurchaseNetworkAvailable(),
                () => Meta.Economy.Petals, currentOffer ?? (() => CurrentPurchaseOffer(offer)), buy);
            ShowPurchase(offer, picture, operation, cancelled, pictureAspect: pictureAspect);
        }

        private PurchaseOffer CurrentPurchaseOffer(PurchaseOffer offer)
        {
            if ((offer.ProductKind == "buy_booster" || offer.ProductKind == "consume_booster") &&
                Enum.TryParse(offer.ProductTarget, true, out Bloomlings.Client.Services.Save.BoosterKind kind))
                return offer.WithPrice(Meta.Economy.Price(kind));
            if (offer.ProductKind == "buy_cosmetic" && offer.ProductTarget != null)
            {
                if (ServerClient?.Catalog.QuoteItem(offer.ProductTarget) is EconomyQuote quote) return offer.WithPrice(quote.Price);
                if (PlaytestMeta.Cosmetics.TryGet(offer.ProductTarget, out CosmeticItem? item) && item != null) return offer.WithPrice(Meta.Wardrobe.PriceOf(item));
                var avatar = AvatarCatalog.Get(offer.ProductTarget);
                if (avatar != null) return offer.WithPrice(Meta.Profile.Price(avatar));
                var style = ClearStyles.Parse(offer.ProductTarget);
                if (style.HasValue) return offer.WithPrice(Meta.Clearing.PriceOf(style.Value));
            }
            return offer;
        }

        /// <summary>Used by a server-mode host after composing its authoritative wallet. Never runs local spending callbacks.</summary>
        public void ShowPurchase(PurchaseOffer offer, Action<IPainter, Box>? picture, IPurchaseOperation operation, Action? cancelled = null, Action? onPurchased = null, float pictureAspect = 1f)
        {
            PurchasePicture = picture;
            PurchaseAspect = pictureAspect;
            _purchaseCancelled = cancelled;
            _purchaseSucceeded = onPurchased;
            if (_overlays.Count == 0 || _overlays[_overlays.Count - 1].Overlay != Overlay.Purchase) OpenOverlay(Overlay.Purchase);
            Purchase.Open(offer, operation);
        }

        public void BuyConfirmed()
        {
            Sound.Play(SoundCue.Click);
            if (Purchase.CanCheck) Purchase.Check(); else Purchase.Confirm();
        }

        private void PurchaseChanged()
        {
            if (Purchase.Stage != PurchaseStage.Complete && Purchase.Stage != PurchaseStage.Cancelled) return;
            bool success = Purchase.Stage == PurchaseStage.Complete;
            Action? finished = success ? _purchaseSucceeded : _purchaseCancelled;
            if (_overlays.Count > 0 && _overlays[_overlays.Count - 1].Overlay == Overlay.Purchase)
                _overlays.RemoveAt(_overlays.Count - 1);
            PurchasePicture = null; PurchaseAspect = 1f; _purchaseCancelled = null; _purchaseSucceeded = null;
            Purchase.Close();
            finished?.Invoke();
            if (!success) HomeToast(PlaytestText.T("purchase.cancelled"));
        }

        public void OpenPendingPurchase()
        {
            PendingEconomyPurchase? pending = ServerClient?.PendingPurchase;
            if (pending == null) return;
            PurchaseOffer offer;
            Action<IPainter, Box>? picture = null;
            if (pending.Kind == "buy_cosmetic")
            {
                string name = PlaytestMeta.Cosmetics.TryGet(pending.Target, out CosmeticItem? item) && item != null ? MetaCards.ItemName(item) : pending.Target;
                offer = PurchaseOffer.ForItem(name, ServerClient!.Catalog.QuoteItem(pending.Target)?.Price ?? 0, pending.Target);
                if (item != null)
                    picture = (p,well) => MetaCards.ItemPicture(p, well, item);
            }
            else offer = PurchaseOffer.ForBooster(pending.Target, ServerClient!.Catalog.QuoteBooster(pending.Target)?.Price ?? 0, pending.Target, pending.Kind == "consume_booster");
            PurchasePicture = picture; PurchaseAspect = 1f; _purchaseCancelled = null; _purchaseSucceeded = null;
            OpenOverlay(Overlay.Purchase);
            Purchase.OpenPending(offer, new OnlinePurchaseOperation(ServerClient!, pending.Kind, pending.Target, OnlineRoutines.Run));
        }

        private IAccountPanelGateway ServerAccountGateway() => new DelegateAccountPanelGateway(
            () => new AccountPanelSnapshot(ServerClient!.SessionKey, Meta.Save.UpdatedAt, Meta.Save.Profile.Name ?? "", Meta.CurrentLevel,
                Meta.Economy.Petals, "account.panel.server_account", ServerClient.PendingCount > 0 || ServerClient.UnsettledRewardIds.Count > 0 ? AccountSaveState.Pending : AccountSaveState.Device,
                CanSync: ServerClient.IsOnline),
            (action, _, done) =>
            {
                if (action != AccountPanelAction.Sync) { done(new AccountPanelReply("account.panel.unavailable")); return; }
                OnlineRoutines.Run(SyncAccount(done));
            });
        private System.Collections.IEnumerator SyncAccount(Action<AccountPanelReply> done)
        {
            yield return ServerClient!.Refresh();
            if (ServerClient.LastCode == "loaded") yield return ServerClient.Flush();
            done(new AccountPanelReply(ServerClient.PendingCount > 0 || ServerClient.UnsettledRewardIds.Count > 0 ? "account.panel.server_pending" : "account.panel.economy_checked"));
        }

        /// <summary>Dismisses the purchase presentation; a sent request is not undone by closing its window.</summary>
        private void DropPurchase()
        {
            Action? cancelled = _purchaseCancelled;
            Purchase.Close();
            PurchasePicture = null;
            PurchaseAspect = 1f;
            _purchaseCancelled = null;
            _purchaseSucceeded = null;
            cancelled?.Invoke();
        }

        public bool IsOpen(Overlay overlay)
        {
            foreach ((Overlay o, float _) in _overlays)
            {
                if (o == overlay)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The player's local time (the offer's windows are local days); the preview sets a fixed one.</summary>
        public Func<DateTime> LocalClock { get; set; } = () => DateTime.Now;

        public DateTime LocalNow => LocalClock();

        /// <summary>
        /// The offer window Home shows now (<see cref="OfferCatalog"/>): the calendar's, else the playtest's stand-in so the
        /// owner sees the offer before the calendar starts (<see cref="OfferCatalog.Demo"/>).
        /// </summary>
        public OfferEntry OfferNow => OfferCatalog.Active(LocalNow) ?? OfferCatalog.Demo(LocalNow);

        /// <summary>Twig's Slingshot (the owner's prototype of 2026-12-13): its game in memory, played on its page.</summary>
        public SlingshotSession Slingshot { get; } = new SlingshotSession();

        /// <summary>
        /// Opens Twig's Slingshot's precomputed page (no bubble opens it since the owner's word of 2026-12-14, one slingshot
        /// bubble opening Slingshot+; kept for its preview frames).
        /// </summary>
        public void OpenSlingshot() => OpenOverlay(Overlay.MiniGame);

        /// <summary>The physics slingshot (the owner's comparison prototype of 2026-12-13): its game in memory, played on its page.</summary>
        public SlingshotPhysicsSession SlingshotPhysics { get; } = new SlingshotPhysicsSession();

        /// <summary>Opens the physics slingshot's page (Twig's Slingshot+) from the slingshot's Home bubble.</summary>
        public void OpenSlingshotPhysics() => OpenOverlay(Overlay.MiniGamePhysics);

        /// <summary>Opens Slingshot+'s "How to play" card (its info button opens the explainer since 2026-12-15; the card is kept for comparison).</summary>
        public void OpenSlingshotInfo() => OpenOverlay(Overlay.MiniGameInfo);

        /// <summary>Sprig's Garden (the owner's mockup of 2026-12-15): its game in memory, played on its page.</summary>
        public SprigGardenSession Garden { get; } = new SprigGardenSession();

        /// <summary>Opens Sprig's Garden's page from its Home bubble.</summary>
        public void OpenGarden() => OpenOverlay(Overlay.MiniGameGarden);

        /// <summary>Bloom's Nectar (the owner's mockup of 2026-12-16): its game in memory, played on its page.</summary>
        public BloomNectarSession Nectar { get; } = new BloomNectarSession();

        /// <summary>Opens Bloom's Nectar's page from its Home bubble.</summary>
        public void OpenNectar() => OpenOverlay(Overlay.MiniGameNectar);

        /// <summary>Droplet Drop (the owner's mockup of 2026-12-16): its game in memory, played on its page.</summary>
        public DropletDropSession Droplet { get; } = new DropletDropSession();

        /// <summary>Opens Droplet Drop's page from its Home bubble.</summary>
        public void OpenDroplet() => OpenOverlay(Overlay.MiniGameDroplet);

        /// <summary>Ladybug Match (the owner's pictures and preview of 2026-12-18): its game in memory, played on its page.</summary>
        public LadybugMatchSession Ladybug { get; } = new LadybugMatchSession();

        /// <summary>Opens Ladybug Match's page from its Home bubble.</summary>
        public void OpenLadybug() => OpenOverlay(Overlay.MiniGameLadybug);

        /// <summary>Lucky Mushrooms (the owner's pictures and preview of 2026-12-18): its game in memory, played on its page.</summary>
        public LuckyMushroomsSession Lucky { get; } = new LuckyMushroomsSession();

        /// <summary>Opens Lucky Mushrooms' page from its Home bubble.</summary>
        public void OpenLucky() => OpenOverlay(Overlay.MiniGameLucky);

        /// <summary>
        /// Whether an open overlay is a page that covers the whole screen with its own picture (the mini-games' pages and a trail
        /// event's map): the screen under it is then not drawn at all, a frame's work saved (the owner's lag report of
        /// 2026-12-19: Home's garden, heroes and bubbles were drawn under every mini-game).
        /// </summary>
        public bool PageHidden()
        {
            for (int i = 0; i < _overlays.Count; i++)
            {
                if (IsPage(_overlays[i].Overlay))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Whether <paramref name="overlay"/> is such a page. One list for both sides of it: a page the screen under it is left out for goes on
        /// being drawn under a card of its own (<see cref="DrawnUnderACard"/>), or the card would stand over nothing ("Out of lives" did, over
        /// Heart Week's map).
        /// </summary>
        private static bool IsPage(Overlay overlay)
        {
            switch (overlay)
            {
                case Overlay.MiniGame:
                case Overlay.MiniGamePhysics:
                case Overlay.MiniGameGarden:
                case Overlay.MiniGameNectar:
                case Overlay.MiniGameDroplet:
                case Overlay.MiniGameLadybug:
                case Overlay.MiniGameLucky:
                case Overlay.MiniGameRooftop:
                case Overlay.MiniGameEarthDay:
                case Overlay.MiniGameButterfly:
                case Overlay.MiniGameFlowerPop:
                case Overlay.MiniGameTreasure:
                case Overlay.BloomPass:
                case Overlay.GardenRace:
                case Overlay.BalloonBattle:
                case Overlay.Trail:
                case Overlay.Bingo:
                case Overlay.LuckyCatch:
                case Overlay.MovieNight:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>Whether <paramref name="overlay"/> is still drawn while a card lies over it: a page, Edit profile and "My Glade"; a card under another card is not.</summary>
        private static bool DrawnUnderACard(Overlay overlay) => IsPage(overlay) || overlay == Overlay.ProfileEdit || overlay == Overlay.HomeTeam;

        /// <summary>Rooftop Romance (the owner's scene of 2026-12-18): the terrace's progress and hearts, kept in the data folder.</summary>
        public RooftopRomanceSession Rooftop { get; }

        /// <summary>
        /// The makeover event whose page <paramref name="overlay"/> is (<see cref="MakeoverSession"/>; Rooftop Romance's), or null:
        /// the system back and closing the page go through it. A second makeover adds its overlay here.
        /// </summary>
        public MakeoverSession? MakeoverOn(Overlay overlay) =>
            overlay == Overlay.MiniGameRooftop ? Rooftop : overlay == Overlay.MiniGameEarthDay ? EarthDay : (MakeoverSession?)null;

        /// <summary>Earth Day (the owner's park of 2026-12-20): the park's progress, cleanup, shovels and marks, kept in the data folder.</summary>
        public EarthDaySession EarthDay { get; }

        /// <summary>Opens Earth Day's page from its Home bubble (its sketch shown on the first entry).</summary>
        public void OpenEarthDay()
        {
            OpenOverlay(Overlay.MiniGameEarthDay);
            EarthDay.Entered(Now);
        }

        /// <summary>Opens Rooftop Romance's page from its Home bubble.</summary>
        public void OpenRooftop()
        {
            OpenOverlay(Overlay.MiniGameRooftop);
            Rooftop.Entered(Now);
        }

        /// <summary>Butterfly Catch (the owner's demo of 2026-12-19): its game and flight in memory, played on its page.</summary>
        public ButterflyCatchSession Butterfly { get; } = new ButterflyCatchSession();

        /// <summary>Opens Butterfly Catch's page from its Home bubble.</summary>
        public void OpenButterfly() => OpenOverlay(Overlay.MiniGameButterfly);

        /// <summary>Flower Pop (the owner's Flower_Pop.zip of 2026-12-19): its pond, stage and cans, kept in the data folder.</summary>
        public FlowerPopSession FlowerPop { get; }

        /// <summary>Opens Flower Pop's page from its Home bubble.</summary>
        public void OpenFlowerPop() => OpenOverlay(Overlay.MiniGameFlowerPop);
        /// <summary>Treasure Trail (the owner's pack "V5 Light" of 2026-12-19): the expedition's run, kept in the data folder.</summary>
        public TreasureTrailSession Treasure { get; }

        /// <summary>Opens Treasure Trail's page from its Home bubble.</summary>
        public void OpenTreasure() => OpenOverlay(Overlay.MiniGameTreasure);

        /// <summary>The Bloom Pass (the owner's mockup of 2026-12-20): the season's hearts, premium and claims, kept in the data folder.</summary>
        public BloomPassSession Pass { get; }

        /// <summary>Opens the Bloom Pass page from its Home bubble, its rows on the tier being earned.</summary>
        public void OpenPass()
        {
            PassScroll = null;
            CardTip.Reset();
            Pass.Ensure(LocalNow);
            OpenOverlay(Overlay.BloomPass);

            // The hearts that came in since the page last showed them play in (the owner's word of 2026-12-21).
            Pass.Open(Now);
        }

        /// <summary>The pass page's rows' scroll (pixels), or null for the one that shows the tier being earned.</summary>
        public float? PassScroll { get; set; }

        /// <summary>The two challenge events (the owner's word of 2026-12-29: "two types of challenges that take turns"), kept in the data folder; both are on in the playtest.</summary>
        public LuckyCatchSession Fishing { get; }

        public MovieNightSession Film { get; }

        /// <summary>What the challenges count, from the whole game.</summary>
        public ChallengeCounter Counter { get; }

        /// <summary>Opens Lucky Catch's page from its Home bubble.</summary>
        public void OpenLuckyCatch()
        {
            Fishing.Opened(Now);
            OpenOverlay(Overlay.LuckyCatch);
        }

        /// <summary>Lucky Catch asks before the challenge on is given up for another.</summary>
        public void OpenChallengeSwitch() => OpenOverlay(Overlay.ChallengeSwitch);

        /// <summary>Opens Movie Night's page from its Home bubble.</summary>
        public void OpenMovieNight()
        {
            Film.Opened(Now);
            OpenOverlay(Overlay.MovieNight);
        }

        /// <summary>What grew in the mini-games since the last frame counts for the challenges.</summary>
        private void FollowChallenges()
        {
            Counter.Follow(ChallengeKind.SlingshotTables, SlingshotPhysics.Game.Stage + (SlingshotPhysics.Game.StageCleared ? 1 : 0));
            Counter.Follow(ChallengeKind.GardenBeds, Garden.Game.Digs.Count);
            Counter.Follow(ChallengeKind.NectarRecipes, Nectar.Game.Stage + (Nectar.Game.Solved ? 1 : 0));
            Counter.Follow(ChallengeKind.DropletPoints, Droplet.Game.Points);
            Counter.Follow(ChallengeKind.TreasureRolls, Treasure.Game.Rolls);
        }

        /// <summary>The player's lives (the owner's word of 2026-12-20), kept in the data folder.</summary>
        public LivesSession Lives { get; }

        /// <summary>
        /// Whether leaving the round level now would leave it in its middle (the owner's word of 2026-12-20: "you lose a life when
        /// you leave a round yourself, in the middle, not finished; a lost round costs none"): a round level after its first tap,
        /// neither won nor lost (jammed or stuck).
        /// </summary>
        public bool InMidRound => Screen == Screen.RoundLevel && Round != null && Round.Play.Status == Bloomlings.Core.Rounds.RoundStatus.Playing && Round.Play.Inputs.Count > 0;

        /// <summary>
        /// The player leaves the round level himself (the pause card's Home, an event level's back, the system back): a life lost when it is in
        /// its middle. An event's level goes back to its page.
        /// </summary>
        public void LeaveRound()
        {
            if (InMidRound)
            {
                Lives.Lose(LocalNow, Now);
            }

            if (Round?.Browse?.Page is IEventPage page)
            {
                page.Return(this);
            }
            else
            {
                GoHome();
            }
        }

        /// <summary>Garden Race (the owner's pack of 2026-12-20): the race, kept in the data folder.</summary>
        public GardenRaceSession Race { get; }

        /// <summary>Opens Garden Race's page from its Home bubble.</summary>
        public void OpenRace()
        {
            Race.Ensure(LocalNow);
            Race.CloseTip();
            OpenOverlay(Overlay.GardenRace);
        }

        /// <summary>Balloon Battle (the owner's pack of 2026-12-21): the race on balloons, kept in the data folder.</summary>
        public BalloonBattleSession Balloon { get; }

        /// <summary>Opens Balloon Battle's page from its Home bubble: its entry plays the change since the last look.</summary>
        public void OpenBalloon()
        {
            Balloon.Race.Ensure(LocalNow);
            Balloon.Enter(LocalNow, Now);
            OpenOverlay(Overlay.BalloonBattle);
        }

        /// <summary>Home's team (the owner's mockup of 2026-12-17): who stands on Home in which skin, kept in the data folder.</summary>
        public HomeTeamSession Team { get; }

        /// <summary>Which of Home's bubbles are switched off in Settings (the owner's word of 2026-12-19), kept in the data folder.</summary>
        public HomeBubbleSwitches BubbleSwitches { get; }

        /// <summary>The level each event bubble opens on: the one its pack was left on.</summary>
        public EventPlaces EventPlaces { get; }

        /// <summary>How far the Settings card's rows are scrolled up, in pixels (0 when it opens).</summary>
        public float SettingsScroll { get; set; }

        /// <summary>
        /// Whether Home shows the player's team (the mockup's Home with every take's pose in, set each frame by <see cref="Draw"/>):
        /// then the menu's Wardrobe opens "My Glade" and Settings lists the Looks bubble.
        /// </summary>
        public bool TeamReady { get; private set; }

        /// <summary>Opens "My Glade" on <paramref name="hero"/> (a hero's card or long press) or on the first hero on Home.</summary>
        public void OpenTeam(int? hero)
        {
            if (IsOpen(Overlay.HomeTeam))
            {
                return;
            }

            Team.Open(hero, Now);
            OpenOverlay(Overlay.HomeTeam);
        }

        /// <summary>Closes "My Glade": Done keeps the team ("Glade saved" on Home), Cancel and the system back drop the edits.</summary>
        public void CloseTeam(bool keep)
        {
            Team.Close(keep, Now);
            if (IsOpen(Overlay.HomeTeam))
            {
                CloseOverlay();
            }

            if (keep)
            {
                HomeToast(PlaytestText.T("team.saved"));
            }
        }

        /// <summary>The game whose stages popup is open (<see cref="OpenStages"/>).</summary>
        public MiniGameKind StagesGame { get; private set; }

        /// <summary>Opens the stages popup of <paramref name="kind"/> over its page (a tap on the page's progress bar).</summary>
        public void OpenStages(MiniGameKind kind)
        {
            StagesGame = kind;
            StagesScroll = null;
            CardTip.Reset();
            OpenOverlay(Overlay.MiniGameStages);
        }

        /// <summary>Opens the popup of Home's progress bar (a tap on the bar), its rows on the next milestone.</summary>
        public void OpenBloomRewards()
        {
            BloomRewardsScroll = null;
            CardTip.Reset();
            OpenOverlay(Overlay.BloomRewards);
        }

        /// <summary>The tooltip of the open rewards or stages popup's cards.</summary>
        public RewardTip CardTip { get; } = new RewardTip();

        /// <summary>The chests on the bar of the mini-game's page drawn now, and their tooltip.</summary>
        public BarChests BarChests { get; } = new BarChests();

        /// <summary>How far the player has scrolled the rewards popup's rows up (pixels), or null while it shows the next milestone.</summary>
        public float? BloomRewardsScroll { get; set; }

        /// <summary>How far the player has scrolled the stages popup's list up (pixels), or null while the view follows the green to the current stage.</summary>
        public float? StagesScroll { get; set; }

        /// <summary>The open explainer (<see cref="HowToPlay"/>) and its clock (made at its first frame).</summary>
        private Explainer? _explainer;

        private ExplainerClock? _explainerClock;

        /// <summary>When the last explainer closed: taps are swallowed <see cref="ExplainerClock.AfterCloseSeconds"/> after it.</summary>
        private float _explainerClosedAt = -100f;

        /// <summary>The open explainer's clock (null before its first frame or when none is open).</summary>
        public ExplainerClock? OpenExplainerClock => _explainerClock;

        /// <summary>
        /// Opens an explainer over the page on screen (the owner's word of 2026-12-15: Squeeze Pop's (i), "the info that shows
        /// how a screen or a feature works"; since his word of 2026-12-28 a "How to play?" that knows nothing of the page). A tap shows the next step at once, or closes it once everything has shown; the
        /// system back closes it.
        /// </summary>
        public void OpenExplainer(Explainer explainer)
        {
            _explainer = explainer;
            _explainerClock = null;
            OpenOverlay(Overlay.Explainer);
        }

        /// <summary>A tap on the open explainer: the next element at once, or the end.</summary>
        public void TapExplainer()
        {
            if (_explainerClock != null && _explainerClock.Tap(Now) == ExplainerTap.Close)
            {
                CloseOverlay();
            }
        }

        /// <summary>The offer the open popup shows, and when its window closes.</summary>
        public OfferPack? OfferShown { get; private set; }

        public DateTime OfferEnds { get; private set; }

        /// <summary>Opens the offer popup of <paramref name="pack"/>, its window closing at <paramref name="ends"/>.</summary>
        public void OpenOffer(OfferPack pack, DateTime ends)
        {
            OfferShown = pack;
            OfferEnds = ends;
            int style = Math.Max(0, IndexOf(OfferCatalog.Styles, pack.Style));
            int index = 0;
            for (int i = 0; i < OfferCatalog.Packs.Count; i++)
            {
                if (OfferCatalog.Packs[i].Id == pack.Id)
                {
                    index = i;
                }
            }

            OfferLookIndex = (style * OfferCatalog.Packs.Count) + index;
            OpenOverlay(Overlay.Offer);
        }

        private static int IndexOf(IReadOnlyList<OfferStyle> list, OfferStyle style)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == style)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// Whether the offer popup shows the playtest's switch through its looks (the owner's word of 2026-12-15, "so we can
        /// later choose among them"): on in the APK, off in the preview but for its own frame.
        /// </summary>
        public bool OfferLookSwitch { get; set; }

        /// <summary>The look the open offer shows: both offers in every look in turn (<see cref="OfferCatalog.Styles"/>).</summary>
        public int OfferLookIndex { get; private set; }

        /// <summary>The switch's tap: the next offer and look (the offer with one purchase, then with two, look by look).</summary>
        public void NextOfferLook()
        {
            int packs = OfferCatalog.Packs.Count;
            OfferLookIndex = (OfferLookIndex + 1) % (OfferCatalog.Styles.Count * packs);
            OfferShown = OfferCatalog.Styled(OfferCatalog.Packs[OfferLookIndex % packs], OfferCatalog.Styles[OfferLookIndex / packs]);
        }

        /// <summary>
        /// Opens the Daily Reward card (Home's Daily scene): its "!" hides until the next day (spec 005 FR-050).
        /// </summary>
        public void OpenDailyReward()
        {
            Meta.DailyReward.MarkSeen();
            _dailyClaimStep = 0;
            OpenOverlay(Overlay.DailyReward);
        }

        /// <summary>
        /// Claims the Daily Reward's next step from its card (spec 001 FR-055 as amended on 2026-10-09): an ad step with the
        /// ad's stand-in, as the playtest has no ads (<see cref="DailyRewardService.AdStub"/>). The card stays open; the
        /// Petals pill counts up and the row shows the claim (<see cref="DailyClaim"/>).
        /// </summary>
        public void ClaimDailyStep(DailyRewardStep step)
        {
            if (_serverEconomy != null)
            {
                bool queued = _serverEconomy.RequestDaily(step.Number);
                HomeToast(PlaytestText.T(queued ? "account.panel.pending_detail" : "purchase.server_reward_unavailable"));
                return;
            }
            long before = Meta.Economy.Petals;
            if (Meta.DailyReward.Claim(step.Number, adWatched: step.Ad && DailyRewardService.AdStub))
            {
                Sound.Play(SoundCue.Click);
                RewardBurst(before);
                _dailyClaimStep = step.Number;
                _dailyClaimAt = Now;
            }
        }

        /// <summary>The Daily Reward step claimed last on the open card (0 for none) and the seconds since.</summary>
        public (int Step, float Since) DailyClaim => (_dailyClaimStep, Now - _dailyClaimAt);

        private int _dailyClaimStep;
        private float _dailyClaimAt;

        /// <summary>
        /// A claimed reward (spec 003 FR-020): the Petals pill counts up from <paramref name="before"/> and sparkles burst
        /// around it.
        /// </summary>
        public void RewardBurst(long before)
        {
            _burstAt = Now;
            _burstFrom = before;
        }

        /// <summary>Seconds since the last <see cref="RewardBurst"/>.</summary>
        public float SinceRewardBurst => Now - _burstAt;

        /// <summary>The Petals balance as shown: counting up after a claim.</summary>
        public long ShownPetals
        {
            get
            {
                long now = Meta.Economy.Petals;
                return SinceRewardBurst < DesignTokens.Motion.CountUp.Seconds && now > _burstFrom
                    ? _burstFrom + GardenLook.CountUp(now - _burstFrom, SinceRewardBurst)
                    : now;
            }
        }

        private float _burstAt = -10f;
        private long _burstFrom;

        public void HomeToast(string message)
        {
            _homeToast = message;
            _homeToastUntil = Now + 1.6f;
        }

        public string? HomeToastText => _homeToastUntil > Now ? _homeToast : null;

        /// <summary>Home's profile avatar (spec 005 FR-037): opens the profile page.</summary>
        public void OpenProfile()
        {
            Sound.Play(SoundCue.Click);
            ClearOverlays();
            Screen = Screen.Profile;
            Memory.ProfileOpened();
        }

        /// <summary>The profile's Achievements plaque: their own page (the owner's word of 2026-12-24).</summary>
        public void OpenAchievements()
        {
            Sound.Play(SoundCue.Click);
            ClearOverlays();
            Screen = Screen.Achievements;
            Memory.AwardsOpened();
        }

        /// <summary>The profile's Memory Lane plaque: the finished events' page.</summary>
        public void OpenMemories()
        {
            Sound.Play(SoundCue.Click);
            ClearOverlays();
            Screen = Screen.Memories;
            Memory.LaneOpened();
        }

        /// <summary>Back from the achievements or Memory Lane to the profile.</summary>
        public void ProfileBack()
        {
            bool awards = Screen == Screen.Achievements;
            Sound.Play(SoundCue.Click);
            ClearOverlays();
            Screen = Screen.Profile;
            Memory.ProfileReturned(awards);
        }

        /// <summary>A memory's View: its photo card over the page.</summary>
        public void OpenMemory(int index)
        {
            Memory.PhotoOpened(index);
            OpenOverlay(Overlay.MemoryPhoto);
        }

        /// <summary>The photo's close (or the system back): it goes back into its card, then <see cref="MemoryClosed"/>.</summary>
        public void CloseMemory()
        {
            if (Memory.ClosePhoto())
            {
                Sound.Play(SoundCue.Click);
            }
        }

        /// <summary>The photo is back in its card.</summary>
        public void MemoryClosed() => _overlays.RemoveAll(o => o.Overlay == Overlay.MemoryPhoto);

        /// <summary>Back from the profile page to Home (without reopening the Daily Reward).</summary>
        public void CloseProfile()
        {
            ProfileEditor = null;
            EnterHome(click: true);
        }

        /// <summary>Opens the edit card on <paramref name="tab"/> (the avatar's tap: Avatar; the pencil: Name).</summary>
        public void OpenProfileEdit(ProfileTab tab)
        {
            ProfileBadgePage = 0;
            ProfileScrollOffset = 0;
            ProfileEditor = new ProfileEditor(Meta.Profile, Meta.Wardrobe, tab);
            OpenOverlay(Overlay.ProfileEdit);
        }

        /// <summary>
        /// The edit card's main button (<see cref="ProfileEditor.Confirm"/>): Save closes the card, a bought avatar shows
        /// "New avatar!", short Petals or an empty name say so. "Buy for N" asks the purchase confirmation first (spec 005
        /// FR-040): the avatar is bought only on its Buy.
        /// </summary>
        public void ConfirmProfileEdit()
        {
            ProfileEditor? editor = ProfileEditor;
            if (editor == null)
            {
                return;
            }

            if (editor.NeedsBuying && Meta.Economy.Petals >= editor.Price)
            {
                AvatarItem avatar = editor.Avatar;
                ConfirmPurchase(
                    PurchaseOffer.ForItem(PlaytestText.T("purchase.avatar"), editor.Price, avatar.Id),
                    (q, well) => Kit.AvatarPicture(q, well.Inset(well.Width * 0.08f), avatar),
                    () => { FinishProfileEdit(editor); return Meta.Profile.Owns(avatar); }, onPurchased: () => FinishProfileEdit(editor));
                return;
            }

            FinishProfileEdit(editor);
        }

        private void FinishProfileEdit(ProfileEditor editor)
        {
            switch (editor.Confirm())
            {
                case ProfileOutcome.Saved:
                    Sound.Play(SoundCue.Click);
                    CloseOverlay();
                    break;
                case ProfileOutcome.Bought:
                    Sound.Play(SoundCue.PodDone);
                    HomeToast(PlaytestText.T("profile.bought"));
                    break;
                case ProfileOutcome.NotEnoughPetals:
                    Sound.Play(SoundCue.Refused);
                    HomeToast(PlaytestText.T("gameplay.not_enough_petals"));
                    break;
                default:
                    Sound.Play(SoundCue.Refused);
                    HomeToast(PlaytestText.T("profile.name_empty"));
                    break;
            }
        }

        /// <summary>The Name tab's "Change name": asks the host for the name, then keeps it in the card until Save.</summary>
        public void AskProfileName()
        {
            ProfileEditor? editor = ProfileEditor;
            if (editor == null || TextPrompt == null)
            {
                return;
            }

            Sound.Play(SoundCue.Click);
            string current = editor.Name ?? PlaytestText.F("profile.default_name", Meta.Profile.DefaultNumber);
            TextPrompt.Ask(PlaytestText.T("profile.name_prompt"), current, ProfileService.MaxNameLength, text =>
            {
                if (!editor.EnterName(text))
                {
                    HomeToast(PlaytestText.T("profile.name_empty"));
                }
            });
        }

        /// <summary>
        /// Playtest control (spec 006 FR-063, T029): asks for a level number (the host's text entry) and jumps the save's
        /// progress there (<see cref="PlaytestMeta.JumpTo"/>), past the last round level too, so the meta of later levels
        /// (the Store's animations at L40, the milestone at L50) can be checked; Play then says "new levels soon".
        /// </summary>
        public void AskJumpToLevel()
        {
            if (TextPrompt == null || ServerClient != null)
            {
                return;
            }

            Sound.Play(SoundCue.Click);
            string current = Meta.CurrentLevel.ToString(System.Globalization.CultureInfo.InvariantCulture);
            TextPrompt.Ask(PlaytestText.T("round.jump.title"), current, 5, text => JumpToLevel(text));
        }

        /// <summary>The jump's answer: a level number from 1, else a toast and nothing changes.</summary>
        public bool JumpToLevel(string text)
        {
            if (!int.TryParse(text.Trim(), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out int level) || level < 1)
            {
                HomeToast(PlaytestText.T("round.jump.invalid"));
                return false;
            }

            Meta.JumpTo(level);
            if (Screen == Screen.Level || Screen == Screen.RoundLevel)
            {
                GoHome();
            }

            HomeToast(PlaytestText.F("round.jump.done", NumberText.Group(level)));
            return true;
        }

        /// <summary>Playtest control: a brand-new profile (Level 1, nothing unlocked).</summary>
        public void ResetProfile()
        {
            if (ServerClient != null) return;
            Meta = PlaytestMeta.ResetProfile(_dataFolder, _albumLevels, _album, Rounds);
            Treasure.NewRun(LocalNow);
            Pass.NewSeason(LocalNow);
            Race.NewRace(LocalNow);
            Balloon.Race.NewRace(LocalNow);
            Fishing.NextRun();
            Film.NextRun();
            foreach (TrailSession trail in Trails)
            {
                trail.Ensure();
            }

            Bingo?.Ensure();

            Memory.Find();
            HomeToast("New profile");
        }

        // ---- Frame ----

        /// <summary>Advances the clock and the level's animation, then draws the current screen and its cards.</summary>
        public void Draw(IPainter p, float dt)
        {
            OnlineRoutines.Tick();
            Now += Math.Max(0f, Math.Min(0.1f, dt));
            Kit.MotionDrawn = false;
            if ((Screen == Screen.Splash || Transitioning) && p is ITransientPictures passing)
            {
                // Asked in passing: a loading screen never waits for Home's pictures.
                passing.Transient(() => TeamReady = HomeScreen.Mock(p) && HomeTeamScreen.Ready(p));
            }
            else
            {
                TeamReady = HomeScreen.Mock(p) && HomeTeamScreen.Ready(p);
            }

            IPictureWarmer? warmer = p is IPictureWarmer w && w.WarmsPictures ? w : null;
            _runtimePreparation = warmer != null;
            Meta.PastWins.Tick(wait: warmer == null);
            if (Screen == Screen.Splash && warmer != null)
            {
                _splashFrames++;
                if (_splashFrames >= 2) warmer.Warm(() => DrawFirstScreen(p));
                SplashLoaded = _splashFrames < 2 ? 0f : warmer.WarmProgress;
            }

            if (Screen == Screen.Splash && HeroLoading.SplashFull(Now, SplashLoaded))
            {
                // The bar is full: the first screen comes up under the splash, which fades out on it.
                _splashOpenSince = Now;
                AfterSplash();
            }
            else if (SplashOpening && Now - _splashOpenSince >= HeroLoading.OpenSeconds)
            {
                _splashOpenSince = -1f;
            }

            if (Transitioning)
            {
                float since = Now - _transitionSince;
                if (!_transitionSwitched && since >= HeroLoading.SwitchAt)
                {
                    _transitionSwitched = true;
                    _switchedAt = Now;
                    _busyBefore = warmer != null && warmer.WarmProgress < 1f;
                    if (_transitionHome)
                    {
                        GoHome();
                    }
                    else if (_transitionEvent is (EventPack pack, int index, IEventPage page))
                    {
                        _transitionEvent = null;
                        OpenEvent(pack, index, page, quiet: true);
                    }
                    else
                    {
                        LoadLevel(_transitionLevel);
                    }
                }
                else if (Now >= TransitionEndsAt && _transitionReady && (warmer == null || _levelPrepared || _transitionHome))
                {
                    _transitionSince = -1f;
                    _transitionHome = false;
                    _leftWin = null;
                }
            }

            if (Transitioning)
            {
                PrepareUnderLoading(p, warmer);
                if (HomeReward != null && _transitionHome && _transitionSwitched)
                {
                    // The hand-out starts once Home is clear of the loading.
                    HomeReward.StartAt = TransitionEndsAt;
                }
            }
            else if (Screen != Screen.Splash)
            {
                HeroLoadingPainter.Warm(p, Loading);
            }

            if (HomeReward != null && HomeReward.StartAt >= 0f && (Screen != Screen.Home || Now - HomeReward.StartAt >= HomeReward.Duration))
            {
                // Handed out, or Home was left (the tokens were credited at the win).
                HomeReward = null;
            }

            if (Bingo != null && Screen == Screen.Home && _overlays.Count > 0 && _overlays[_overlays.Count - 1].Overlay == Overlay.Bingo && Bingo.TakeDrawn(Now) is int drawn && drawn >= 0)
            {
                // "Pick for me!" has fallen on a picture: its level starts.
                PlayBingo(drawn);
                if (!Transitioning && IsOpen(Overlay.Bingo))
                {
                    Bingo.StopDraw();
                }
            }

            // The round statistics follow the level's screen (an attempt's start, its end, the checkpoint).
            Stats.Observe(this);
            FollowChallenges();

            if (warmer != null && Screen == Screen.Level && Level != null && !_levelPrepared)
            {
                warmer.Warm(() => Level.Draw(p));
                _levelPrepared = warmer.WarmProgress >= 1f;
                if (!_levelPrepared)
                {
                    if (Transitioning && Now - _transitionSince > HeroLoading.OpenAt)
                        _transitionSince = Now - HeroLoading.OpenAt;
                    HeroLoadingPainter.Draw(p, this, 1f);
                    return;
                }
            }
            if (Transitioning && !LeavesBare && HeroLoading.Cover(Now - _transitionSince) >= 1f)
            {
                DrawTransition(p);
                return;
            }

            if (Screen == Screen.Splash || Screen == Screen.Home)
            {
                HomeMotion.Update(Now);
            }

            Memory.Tick(p);
            if (Memory.Covers)
            {
                // An event's finished scene stands over the whole screen while Home's pictures are made under it.
                Memory.DrawScene(p);
                return;
            }

            WarmWhileIdle(p, warmer);

            if (Screen != Screen.Splash && PageHidden())
            {
                // A mini-game's page covers the whole screen with its own picture: the screen under it is not drawn (its
                // level, if any, still runs on).
                if (Screen == Screen.Level)
                {
                    Level!.Advance(dt);
                }
                else if (Screen == Screen.RoundLevel)
                {
                    Round!.Advance(dt);
                }
            }
            else switch (Screen)
            {
                case Screen.Splash:
                    SplashScreen.Draw(p, this);
                    return;
                case Screen.Home:
                    HomeScreen.Draw(p, this);
                    break;
                case Screen.Wardrobe:
                    WardrobeScreen.Draw(p, this);
                    break;
                case Screen.Store:
                    StoreScreen.Draw(p, this);
                    break;
                case Screen.Leaderboard:
                    LeaderboardScreen.Draw(p, this);
                    break;
                case Screen.Collection:
                    CollectionScreen.Draw(p, this);
                    break;
                case Screen.Album:
                    AlbumScreen.Draw(p, this);
                    break;
                case Screen.Profile:
                    ProfileScreen.Draw(p, this);
                    break;
                case Screen.Achievements:
                    MemoryLane.AchievementsPage(p, this);
                    break;
                case Screen.Memories:
                    MemoryLane.Page(p, this);
                    break;
                case Screen.Level:
                    Level!.Advance(dt);
                    Level.Draw(p);
                    break;
                case Screen.RoundLevel:
                    Round!.Advance(dt);
                    Round.Draw(p);
                    if (Round.Won && Round.Browse?.Page is IEventPage ahead)
                    {
                        // Back on its page in a moment: the pictures are asked for while the board clears and the win shows.
                        ahead.Ahead(p, this);
                    }

                    break;
            }

            for (int i = 0; i < _overlays.Count; i++)
            {
                (Overlay overlay, float openedAt) = _overlays[i];
                float since = Now - openedAt;
                DrawingCovered = i < _overlays.Count - 1;
                bool underExplainer = i + 1 < _overlays.Count && _overlays[i + 1].Overlay == Overlay.Explainer;
                if (DrawingCovered && !underExplainer && !DrawnUnderACard(overlay))
                {
                    continue;
                }

                switch (overlay)
                {
                    case Overlay.Pause:
                        MenuCards.Pause(p, this, since);
                        break;
                    case Overlay.Settings:
                        MenuCards.Settings(p, this, since);
                        break;
                    case Overlay.Account:
                        AccountScreen.Draw(p, this, since);
                        break;
                    case Overlay.CompetitionRules:
                        LeaderboardScreen.Rules(p, this, since);
                        break;
                    case Overlay.PrivacyPolicy:
                        MenuCards.PrivacyPolicy(p,this,since);
                        break;
                    case Overlay.RoundStats:
                        RoundStatsCard.Draw(p, this, since);
                        break;
                    case Overlay.DailyReward:
                        MetaCards.DailyReward(p, this, since);
                        break;
                    case Overlay.DailyChallenge:
                        MetaCards.DailyChallenge(p,this,since);
                        break;
                    case Overlay.RemoveAds:
                        MetaCards.RemoveAds(p, this, since);
                        break;
                    case Overlay.Offer:
                        OfferCards.Draw(p, this, since);
                        break;
                    case Overlay.ProfileEdit:
                        ProfileScreen.Edit(p, this, since);

                        // The full-page editor owns the vertical catalog gesture; its navigation is fixed.
                        break;
                    case Overlay.MemoryPhoto:
                        MemoryLane.Photo(p, this);
                        break;
                    case Overlay.Purchase:
                        MetaCards.Purchase(p, this, since);
                        break;
                    case Overlay.NewLevelsSoon:
                        EndCards.NewLevelsSoon(p, this, since);
                        break;
                    case Overlay.MiniGame:
                        SlingshotScreen.Draw(p, this, since);
                        break;
                    case Overlay.MiniGamePhysics:
                        SlingshotPhysicsScreen.Draw(p, this, since);
                        break;
                    case Overlay.MiniGameGarden:
                        SprigGardenScreen.Draw(p, this, since);
                        break;
                    case Overlay.MiniGameNectar:
                        BloomNectarScreen.Draw(p, this, since);
                        break;
                    case Overlay.MiniGameDroplet:
                        DropletDropScreen.Draw(p, this, since);
                        break;
                    case Overlay.MiniGameLadybug:
                        LadybugMatchScreen.Draw(p, this, since);
                        break;
                    case Overlay.MiniGameLucky:
                        LuckyMushroomsScreen.Draw(p, this, since);
                        break;
                    case Overlay.MiniGameRooftop:
                        RooftopRomanceScreen.Draw(p, this, since);
                        break;
                    case Overlay.MiniGameEarthDay:
                        EarthDayScreen.Draw(p, this, since);
                        break;
                    case Overlay.MiniGameButterfly:
                        ButterflyCatchScreen.Draw(p, this, since);
                        break;
                    case Overlay.MiniGameFlowerPop:
                        FlowerPopScreen.Draw(p, this, since);
                        break;
                    case Overlay.MiniGameTreasure:
                        TreasureTrailScreen.Draw(p, this, since);
                        break;
                    case Overlay.HomeTeam:
                        HomeTeamScreen.Draw(p, this, since);
                        break;
                    case Overlay.MiniGameInfo:
                        SlingshotPhysicsScreen.Info(p, this, since);
                        break;
                    case Overlay.MiniGameStages:
                        MiniGameStagesCard.Draw(p, this, since);
                        break;
                    case Overlay.BloomRewards:
                        BloomRewardsCard.Draw(p, this, since);
                        break;
                    case Overlay.BloomPass:
                        BloomPassScreen.Draw(p, this, since);
                        break;
                    case Overlay.GardenRace:
                        GardenRaceScreen.Draw(p, this, since);
                        break;
                    case Overlay.BalloonBattle:
                        BalloonBattleScreen.Draw(p, this, since);
                        break;
                    case Overlay.NoLives:
                        LivesUi.OutOfLives(p, this, since);
                        break;
                    case Overlay.Trail:
                        TrailScreen.Draw(p, this);
                        break;
                    case Overlay.Bingo:
                        BingoScreen.Draw(p, this);
                        break;
                    case Overlay.LuckyCatch:
                        LuckyCatchScreen.Draw(p, this, since);
                        break;
                    case Overlay.ChallengeSwitch:
                        LuckyCatchScreen.Confirm(p, this, since);
                        break;
                    case Overlay.MovieNight:
                        MovieNightScreen.Draw(p, this, since);
                        break;
                    case Overlay.Explainer:
                        if (_explainer != null)
                        {
                            _explainerClock ??= new ExplainerClock(_explainer.Steps.Count, _explainer.Note != null, openedAt);
                            Explainers.Draw(p, _explainer, _explainerClock, Now, TapExplainer);
                        }

                        break;
                }
            }

            DrawingCovered = false;
            MiniGameStagesCard.BarTip(p, this);
            if (Memory.Flying != null)
            {
                // The event's picture over its page (the rewards going), then as a photo over Home into the avatar.
                if (Memory.FlightTime < 0f)
                {
                    Memory.DrawScene(p);
                }
                else
                {
                    Memory.DrawFlight(p);
                }
            }

            Memory.DrawGuide(p);
            if (Now - _explainerClosedAt < ExplainerClock.AfterCloseSeconds)
            {
                // Just closed: the page's buttons wait a moment (the second tap of a quick double tap would land on them).
                p.Hit(new Box(0f, 0f, p.Width, p.Height), () => { });
            }
            if (SplashOpening)
            {
                HeroLoadingPainter.Draw(p, this, HeroLoading.Cover(HeroLoading.OpenAt + Now - _splashOpenSince), 1f);
            }

            if (Transitioning)
            {
                DrawTransition(p);
                if (_leftWin != null)
                {
                    WinLooks.Leave(p, _leftWin, _leftWinSince, Now - _transitionSince - TransitionOpenAt);
                }
            }
        }

        /// <summary>
        /// The garden backdrop of a level band's theme (FR-008, FR-066), cached by the painter. <paramref name="picture"/>
        /// names another owner picture than the scene's (the Wardrobe's <see cref="OwnerPictures.Wardrobe"/>), with the
        /// scene's drawn garden as its stand-in; <paramref name="place"/> places the owner's picture from its size (the
        /// win's top-anchored garden), else it is cover-fitted.
        /// </summary>
        public static void DrawBackdrop(IPainter p, BackdropScene scene, int level, string? picture = null, Func<int, int, Box>? place = null)
        {
            BackgroundTheme theme = ThemeRotation.Default.ThemeFor(Math.Max(1, level));
            if (picture == null)
            {
                // The scene's own slot, then the picture it shows: the splash shows the Home garden until its own exists.
                p.Mark(OwnerPictures.SlotOf(OwnerPictures.Background(scene, theme.Id)));
                picture = OwnerPictures.Resolve(scene, theme.Id, HasBackground(p));
            }

            p.Mark(OwnerPictures.SlotOf(picture));
            var screen = new Box(0f, 0f, p.Width, p.Height);
            // The owner's picture when it is embedded (spec 005 pictures.md B), else the code-drawn garden; Home and the
            // splash in the warmer garden colors (spec 005 §4.2); the win's garden is the level's lawn, blurred.
            BackdropColors colors = DesignTokens.Backdrop(theme.Background, theme.Accent);
            bool warm = !BackdropRaster.IsLawn(scene);
            if (warm)
            {
                colors = HomeStage.Garden(colors);
            }

            Visuals.Background(p, screen, picture, () =>
                p.Backdrop(screen, colors, scene, theme.Id + "/" + scene + (warm ? "/warm" : string.Empty)), place);
        }

        /// <summary>The screen the splash opens on, drawn for its pictures only: Level 1 on a first launch, else Home.</summary>
        private void DrawFirstScreen(IPainter p)
        {
            if (_firstLaunch && Rounds != null)
            {
                if (!NewLevelsSoon(Meta.CurrentLevel)) WarmRound(p, Meta.CurrentLevel);
                else HomeScreen.Draw(p, this);
            }
            else if (_firstLaunch)
            {
                (_firstPreparedLevel ??= new LevelScreen(this, Meta.CurrentLevel)).Draw(p);
            }
            else
            {
                HomeScreen.Draw(p, this);
            }
        }

        /// <summary>
        /// On an idle menu page, warms one likely destination at a time, each once the last is made. Visible requests
        /// overtake this speculative work; publication still waits for the actual visible frame's dependencies.
        /// </summary>
        private void WarmWhileIdle(IPainter p, IPictureWarmer? warmer)
        {
            if (warmer != null && Screen == Screen.Level && Level != null && Level.Won && Meta.CurrentLevel != Level.Level
                && !Transitioning && warmer.WarmProgress >= 1f && _firstPreparedLevel?.Level != Meta.CurrentLevel)
            {
                // Prepare the next board while the player watches the win, rather than starting work at Next.
                _firstPreparedLevel = new LevelScreen(this, Meta.CurrentLevel);
                warmer.Warm(() => _firstPreparedLevel.Draw(p));
            }

            if (warmer != null && _levelPrepared && Screen == Screen.Level && Level != null && _pauseWarmedFor != Level && _overlays.Count == 0 && !Transitioning && warmer.WarmProgress >= 1f)
            {
                // A level warms its Pause card once (the same card for every level of a screen size, so mostly the first).
                _pauseWarmedFor = Level;
                warmer.Warm(() => MenuCards.Pause(p, this, 10f));
            }

            if (warmer != null && _levelPrepared && Screen == Screen.Level && Level != null && _pauseWarmedFor == Level && _winWarmedFor != Level && !Transitioning && _overlays.Count == 0 && warmer.WarmProgress >= 1f)
            {
                _winWarmedFor = Level;
                warmer.Warm(() => EndCards.Win(p, Level, 10f));
            }

            if (warmer != null && Screen == Screen.RoundLevel && Round != null && Round.Won && _roundWinWarmedFor != Round && WinLooks.Shown == WinLook.Dark)
            {
                // The board of a won round level still clears: its finale's light and button are made meanwhile.
                _roundWinWarmedFor = Round;
                warmer.Warm(() => WinLooks.WarmDark(p));
                if (Round.Browse?.Page is IEventPage back)
                {
                    back.Ahead(p, this, warmer);
                }
            }

            if (warmer == null || Screen == Screen.Splash || Screen == Screen.Level || _overlays.Count > 0 || SplashOpening || Transitioning)
            {
                _homeIdleSince = -1f;
                return;
            }

            if (_homeIdleSince < 0f)
            {
                _homeIdleSince = Now;
                return;
            }

            if (_warmStep == WarmSteps && Now - _homeIdleSince >= 1f)
            {
                // Then the slingshot's first table is built and painted on workers, so its page opens at once.
                _warmStep++;
                SlingshotPhysics.Prepare();
                SlingshotPhysics.Warm(p);
            }

            if (_warmStep < WarmSteps && Now - _homeIdleSince >= .6f + (.45f * _warmStep) && warmer.WarmProgress >= 1f)
            {
                int step = _warmStep++;
                warmer.Warm(() => WarmNext(p, step));
            }
        }

        /// <summary>The likely destinations an idle menu warms, in order.</summary>
        private const int WarmSteps = 7;

        /// <summary>Prepares Shop, Wardrobe, Leaderboard, the Scene Album, Profile, Settings, then the next level.</summary>
        private void WarmNext(IPainter p, int step)
        {
            switch (step)
            {
                case 0:
                    StoreScreen.Draw(p, this);
                    break;
                case 1:
                    WardrobeScreen.Draw(p, this);
                    break;
                case 2:
                    LeaderboardScreen.Draw(p, this);
                    break;
                case 3:
                    AlbumScreen.Draw(p, this);
                    break;
                case 4:
                    Memory.WarmPages(p);
                    break;
                case 5:
                    MenuCards.Settings(p, this, 10f);
                    break;
                default:
                    if (Rounds != null)
                    {
                        if (!NewLevelsSoon(Meta.CurrentLevel)) WarmRound(p, Meta.CurrentLevel);
                        break;
                    }

                    if (_firstPreparedLevel?.Level != Meta.CurrentLevel) _firstPreparedLevel = new LevelScreen(this, Meta.CurrentLevel);
                    _firstPreparedLevel.Draw(p);
                    break;
            }
        }

        /// <summary>Whether the painter has an owner background of that name (pictures.md B).</summary>
        public static Func<string, bool> HasBackground(IPainter p) => name => p.HasSprite(PainterBase.BackgroundPrefix + name);
    }
}
