using System;
using System.Collections.Generic;
using System.IO;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Treasure Trail's run in the app (<see cref="TreasureTrailGame"/>, the rules) with what its page needs beside it, kept in
    /// the data folder (<c>treasure-trail.txt</c>, written whole and swapped in with a <c>.bak</c>, as Rooftop Romance's): the
    /// position, the dice, the branches, the chests, a roll in hand and its phase, restored on reopening (mid-roll the hops go
    /// on, at a fork its choice, at a chest its Claim). Every prize is credited once under its key through the save's ledger
    /// (<see cref="EventRewards"/>); one not written yet is credited on the next open. The motion runs on the page's own clock
    /// (it stops while the page is covered or closed): the die's spin, the hops, the chest's opening, the region's cross-fade,
    /// the map unfolding.
    /// </summary>
    public sealed class TreasureTrailSession
    {
        private const string FileName = "treasure-trail.txt";

        /// <summary>No time yet (the page's clock starts at 0, so −1 would be a real time).</summary>
        public const float Never = float.MinValue;

        /// <summary>A pause before the hops go on after a choice, and after the page opens on a roll in hand.</summary>
        public const float AfterChoice = 0.3f, AfterOpen = 0.45f;

        private readonly string? _folder;
        private float _lastNow = float.NaN;
        private float _clock;
        private int _credited;
        private DesignApp? _app;
        private int _timerSeconds = int.MinValue;
        private string _timerText = string.Empty;

        public TreasureTrailSession(string? folder)
        {
            _folder = folder;
            string[]? lines = folder == null ? null : Read(Path.Combine(folder, FileName)) ?? Read(Path.Combine(folder, FileName + ".bak"));
            Loaded = TreasureTrailGame.Parse(lines);
            Game = Loaded ?? new TreasureTrailGame(TreasureTrailConfig.RunId, Seed(TreasureTrailConfig.RunId));
            Roll = () => RollDie();
            Map = () => OpenMap();
            CloseMapAction = () => CloseMap();
            Refill = () => AddDice(TreasureTrailGame.TestDice);
            Left = () => Choose(TreasureBranch.Left);
            Right = () => Choose(TreasureBranch.Right);
            ClaimAction = () => Claim();
            CloseTipAction = () => CloseTip();
            Tips = new Action[TreasureTrailConfig.Regions.Length];
            for (int i = 0; i < Tips.Length; i++)
            {
                int k = i;
                Tips[i] = () => OpenTip(k);
            }

            Swallow = () => { };
        }

        /// <summary>The state read at the start (null: none, a fresh run starts when the page first needs one).</summary>
        private TreasureTrailGame? Loaded { get; }

        public TreasureTrailGame Game { get; private set; }

        // The page's taps (made once: a frame makes no delegate).
        public Action Roll { get; }

        public Action Map { get; }

        public Action CloseMapAction { get; }

        public Action Refill { get; }

        public Action Left { get; }

        public Action Right { get; }

        public Action ClaimAction { get; }

        public Action CloseTipAction { get; }

        public Action[] Tips { get; }

        public Action Swallow { get; }

        public Action? Info { get; private set; }

        public Action? Close { get; private set; }

        /// <summary>The page's own clock in seconds: it moves only while the page runs.</summary>
        public float Clock => _clock;

        /// <summary>When the die was thrown (its face spins), when the current hop started (and from, to which step), when the last one landed.</summary>
        public float RollAt { get; private set; } = Never;

        public float HopAt { get; private set; } = Never;

        public int HopFrom { get; private set; }

        public TreasureHop LastHop { get; private set; }

        public float LandAt { get; private set; } = Never;

        /// <summary>The prize of the last stop (its caption rises over Twig from <see cref="LandAt"/>).</summary>
        public TreasurePrize LandPrize { get; private set; }

        /// <summary>When Twig reached a chest (its hop, opening and flight, then the reward's popup).</summary>
        public float ChestAt { get; private set; } = Never;

        /// <summary>The cross-fade to the next region (its start and the slot it left).</summary>
        public float CrossAt { get; private set; } = Never;

        public int CrossFrom { get; private set; }

        /// <summary>When the choice opened, and when (and which branch) it was made.</summary>
        public float ChoiceAt { get; private set; } = Never;

        public float ChosenAt { get; private set; } = Never;

        /// <summary>The map: when it opened and when it began to close (the parchment folding back into the scroll); the chest whose tooltip shows (−1 none).</summary>
        public float MapAt { get; private set; } = Never;

        public float MapClosingAt { get; private set; } = Never;

        public int Tip { get; private set; } = -1;

        public float TipAt { get; private set; } = Never;

        /// <summary>When a tap found no die (the stock shakes) and when the hops may start (after the die, a choice, the cross-fade).</summary>
        public float EmptyAt { get; private set; } = Never;

        public float ReadyAt { get; private set; } = Never;

        /// <summary>Whether the final's Claim was made (the page then closes to Home).</summary>
        public bool FinalClaimed { get; private set; }

        /// <summary>The preview's broken disk: every write fails while it is on.</summary>
        public bool FailWrites { get; set; }

        /// <summary>The texts the page shows, made again only when what they say changes (a frame builds no string).</summary>
        internal readonly CachedText CountText = new CachedText("offer.times");

        /// <summary>"N steps left" over Twig while a roll's steps are in hand.</summary>
        internal readonly CachedText StepsText = new CachedText("minigame.treasure.left");

        internal readonly CachedText ProgressText = new CachedText("minigame.treasure.progress");

        internal readonly CachedText LandText = new CachedText("minigame.treasure.plus");

        internal readonly CachedText TipText = new CachedText("minigame.treasure.tip");

        /// <summary>Binds the app (its sound, its clock, its rewards and its close), once.</summary>
        public void Attach(DesignApp app)
        {
            _app = app;
            Info = () => app.OpenExplainer(pp => TreasureTrailScreen.Guide(pp, app));
            Close = app.CloseOverlay;
        }

        /// <summary>
        /// The run for the window at <paramref name="localNow"/>: a fresh one (72 h from now) when none was ever started; a new
        /// launch when the window is over and no roll is in hand (the prototype's schedule: one launch after another; the unused
        /// dice do not carry over).
        /// </summary>
        public void Ensure(DateTime localNow)
        {
            DateTime utc = localNow.ToUniversalTime();
            if (Game.EndsUtcTicks == 0)
            {
                // The window starts now; what was done before (a win's dice) is kept.
                var lines = new List<string>(Game.Format());
                Replace(lines, "ends", utc.AddHours(TreasureTrailConfig.DurationHours).Ticks.ToString(System.Globalization.CultureInfo.InvariantCulture));
                Game = TreasureTrailGame.Parse(lines) ?? Game;
                Save();
            }
            else if (Game.Expired(utc) && (Game.Phase == TreasurePhase.Idle || Game.Phase == TreasurePhase.Finished))
            {
                NewRun(localNow);
            }
        }

        /// <summary>A new launch (the next run id, a clean state; the prototype's start over and the dev row's new profile).</summary>
        public void NewRun(DateTime localNow)
        {
            string id = NextRunId(Game.RunId);
            Game = new TreasureTrailGame(id, Seed(id), null, localNow.ToUniversalTime().AddHours(TreasureTrailConfig.DurationHours).Ticks);
            RollAt = HopAt = LandAt = ChestAt = CrossAt = ChoiceAt = ChosenAt = MapAt = MapClosingAt = TipAt = EmptyAt = ReadyAt = Never;
            Tip = -1;
            FinalClaimed = false;
            _credited = 0;
            Save();
        }

        /// <summary>Whether Home shows the bubble: a run going on (hidden once the expedition is over, until the next launch).</summary>
        public bool ShowsBubble => !Game.Finished;

        /// <summary>The time left on the run's window at <paramref name="localNow"/>, its text made again only once a second.</summary>
        public string TimerText(DateTime localNow)
        {
            TimeSpan left = new DateTime(Math.Max(0L, Game.EndsUtcTicks), DateTimeKind.Utc) - localNow.ToUniversalTime();
            int seconds = (int)Math.Max(0d, Math.Min(int.MaxValue, left.TotalSeconds));
            if (seconds != _timerSeconds)
            {
                _timerSeconds = seconds;
                _timerText = OfferCatalog.TimeLeft(TimeSpan.FromSeconds(seconds));
            }

            return _timerText;
        }

        /// <summary>Twig's place on the path now: his step plus the hop's eased share.</summary>
        public float P(float now) => HopAt != Never ? HopFrom + TreasureTrailLook.HopShare(now - HopAt) : Game.Position;

        /// <summary>Whether a hop is in the air.</summary>
        public bool Hopping(float now) => HopAt != Never && now - HopAt < TreasureTrailLayout.HopSeconds;

        /// <summary>The region's cross-fade at <paramref name="now"/> (0–1), or −1 when none plays.</summary>
        public float Cross(float now) => CrossAt == Never ? -1f : TreasureTrailLook.Ease((now - CrossAt) / TreasureTrailLayout.CrossfadeSeconds);

        /// <summary>Whether the board is still (no die spinning, no hop, no chest opening, no cross-fade): the map and the choice may open.</summary>
        public bool Still(float now) => HopAt == Never && CrossAt == Never && (RollAt == Never || now - RollAt >= TreasureTrailLook.DiceSeconds)
            && Game.Phase != TreasurePhase.Moving && Game.Phase != TreasurePhase.Chest;

        /// <summary>The slot whose look shows: past a claimed chest, the next one.</summary>
        public int ShownStage
        {
            get
            {
                int step = Game.Position;
                bool claimed = Game.Expedition.ChestAt(step) is int k && Game.ChestsClaimed[k];
                return Game.Expedition.ShownStage(step, claimed);
            }
        }

        /// <summary>Whether the map is up (opening, open or closing).</summary>
        public bool MapShown(float now) => MapAt != Never && (MapClosingAt == Never || now - MapClosingAt < TreasureTrailLook.MapSeconds);

        /// <summary>
        /// Moves the page's clock on by the app's time since the last frame (none while <paramref name="running"/> is false) and
        /// runs the roll: the hops one after another once the die has spun (each written before it flies), a stop's prize, the
        /// chest's moments, the cross-fade's end.
        /// </summary>
        public void Advance(float appNow, bool running)
        {
            float dt = running && !float.IsNaN(_lastNow) ? Math.Max(0f, Math.Min(0.1f, appNow - _lastNow)) : 0f;
            bool first = float.IsNaN(_lastNow);
            _lastNow = appNow;
            if (first)
            {
                // The page opens on a roll in hand (a restart): the hops go on after a breath; a choice or a Claim waits as it was.
                ReadyAt = _clock + AfterOpen;
                CreditPending();
            }

            if (!running)
            {
                return;
            }

            _clock += dt;
            float now = _clock;
            if (HopAt != Never && now - HopAt >= TreasureTrailLayout.HopSeconds)
            {
                LandAt = HopAt + TreasureTrailLayout.HopSeconds;
                HopAt = Never;
                if (LastHop == TreasureHop.Chest)
                {
                    ChestAt = LandAt;
                }
            }

            if (CrossAt != Never && now - CrossAt >= TreasureTrailLayout.CrossfadeSeconds)
            {
                CrossAt = Never;
            }

            if (Game.Phase == TreasurePhase.Moving && HopAt == Never && CrossAt == Never && now >= ReadyAt
                && (RollAt == Never || now - RollAt >= TreasureTrailLook.DiceSeconds))
            {
                HopFrom = Game.Position;
                int before = Game.Earned.Count;
                LastHop = Game.Hop();
                if (LastHop != TreasureHop.Refused)
                {
                    HopAt = now;
                    LandPrize = Game.Earned.Count > before ? Game.Earned[Game.Earned.Count - 1].Prize : default;
                    Save();
                    CreditPending();
                    _app?.Sound.Play(SoundCue.Tap);
                }
            }

            if (Game.Phase == TreasurePhase.Chest && HopAt == Never && ChestAt == Never)
            {
                // Restored at a chest: its popup at once (the brief: "if a Claim waits, restore that window").
                ChestAt = now - TreasureTrailLook.PopupAt;
            }

            if (Game.Phase == TreasurePhase.Choice && HopAt == Never && ChoiceAt == Never)
            {
                ChoiceAt = now;
            }
        }

        /// <summary>The time since the chest was reached (its moments), or −1 when none waits.</summary>
        public float ChestTime(float now) => ChestAt == Never || Game.Phase != TreasurePhase.Chest ? -1f : now - ChestAt;

        /// <summary>Whether the reward's popup with Claim shows.</summary>
        public bool PopupShown(float now)
        {
            float t = ChestTime(now);
            return t >= (Final ? TreasureTrailLook.FinalPopupAt : TreasureTrailLook.PopupAt);
        }

        /// <summary>Whether the chest waiting is the last one (the final).</summary>
        public bool Final => Game.Expedition.ChestAt(Game.Position) == Game.Expedition.Stages.Count - 1;

        /// <summary>Roll: a die spent and thrown, written with its value before the first hop; with none, the stock shakes.</summary>
        public void RollDie()
        {
            if (_app == null || !Still(_clock) || MapShown(_clock))
            {
                return;
            }

            if (Game.Dice <= 0)
            {
                EmptyAt = _clock;
                _app.Sound.Play(SoundCue.Refused);
                return;
            }

            if (Game.RollDie(_app.LocalNow.ToUniversalTime()))
            {
                RollAt = _clock;
                ChoiceAt = Never;
                Save();
                _app.Sound.Play(SoundCue.Booster);
            }
        }

        /// <summary>A branch taken at the fork waiting; the hops go on after a breath.</summary>
        public void Choose(TreasureBranch branch)
        {
            if (HopAt != Never || !Game.Choose(branch))
            {
                return;
            }

            ChosenAt = _clock;
            ChoiceAt = Never;
            ReadyAt = _clock + AfterChoice;
            Save();
            _app?.Sound.Play(SoundCue.Click);
        }

        /// <summary>
        /// Claim on the reward's popup: the chest's prize earned and written, then credited once; the roll's rest goes on after the
        /// next region's cross-fade, or, at the final, the expedition ends and the page closes to Home (its bubble hidden).
        /// </summary>
        public void Claim()
        {
            if (!PopupShown(_clock))
            {
                return;
            }

            int stage = Game.Stage;
            if (Game.Claim() == null)
            {
                return;
            }

            Save();
            CreditPending();
            _app?.Sound.Play(SoundCue.Win);
            ChestAt = Never;
            if (Game.Finished)
            {
                FinalClaimed = true;
                if (_app != null && _app.IsOpen(Overlay.MiniGameTreasure))
                {
                    _app.CloseOverlay();
                }

                return;
            }

            CrossAt = _clock;
            CrossFrom = stage;
            ReadyAt = _clock;
        }

        /// <summary>More dice (a won level's, the prototype's test); none once the expedition is over.</summary>
        public void AddDice(int count)
        {
            Game.AddDice(count);
            Save();
        }

        public void OpenMap()
        {
            if (MapShown(_clock) || !Still(_clock))
            {
                return;
            }

            MapAt = _clock;
            MapClosingAt = Never;
            Tip = -1;
            _app?.Sound.Play(SoundCue.Click);
        }

        public void CloseMap()
        {
            if (MapAt != Never && MapClosingAt == Never)
            {
                Tip = -1;
                MapClosingAt = _clock;
                _app?.Sound.Play(SoundCue.Click);
            }
        }

        /// <summary>A map chest's contents shown (nothing claimed, nothing credited).</summary>
        public void OpenTip(int stage)
        {
            Tip = stage;
            TipAt = _clock;
            _app?.Sound.Play(SoundCue.Click);
        }

        public void CloseTip() => Tip = -1;

        /// <summary>The system back: the chest's preview first, then the map; false when neither is up (the page then closes).</summary>
        public bool Back()
        {
            if (Tip >= 0)
            {
                CloseTip();
                return true;
            }

            if (MapAt != Never && MapClosingAt == Never)
            {
                CloseMap();
                return true;
            }

            return false;
        }

        /// <summary>The page closed: the map folds away (the run stays as written).</summary>
        public void Leave()
        {
            MapAt = MapClosingAt = Never;
            Tip = -1;
            _lastNow = float.NaN;
        }

        /// <summary>
        /// Moves the run to <paramref name="step"/> (the owner's demo's "go to the island" buttons; the preview's and the tests'):
        /// the chests before claimed, the forks before on <paramref name="branch"/>, nothing paid, waiting for a Roll.
        /// </summary>
        public void JumpTo(int step, TreasureBranch branch = TreasureBranch.Right)
        {
            Game = TreasureTrailGame.Parse(JumpLines(Game, step, branch)) ?? Game;
            RollAt = HopAt = LandAt = ChestAt = CrossAt = ChoiceAt = ChosenAt = ReadyAt = Never;
            Save();
        }

        private static List<string> JumpLines(TreasureTrailGame game, int step, TreasureBranch branch)
        {
            var lines = new List<string>(game.Format());
            TreasureExpedition route = game.Expedition;
            var branches = new string[route.Forks.Count];
            for (int i = 0; i < branches.Length; i++)
            {
                branches[i] = route.Forks[i].After < step ? TreasureTrailGame.BranchLetter(branch) : "-";
            }

            var chests = new string[route.Stages.Count];
            for (int k = 0; k < chests.Length; k++)
            {
                chests[k] = route.Stages[k].End < step ? "1" : "0";
            }

            bool atFork = route.ForkAfter(step) != null;
            Replace(lines, "position", step.ToString(System.Globalization.CultureInfo.InvariantCulture));
            Replace(lines, "remaining", "0");
            Replace(lines, "phase", atFork ? "Choice" : "Idle");
            Replace(lines, "branches", string.Join(",", branches));
            Replace(lines, "chests", string.Join(",", chests));
            Replace(lines, "earned", string.Empty);
            return lines;
        }

        private static void Replace(List<string> lines, string key, string value)
        {
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].StartsWith(key + "=", StringComparison.Ordinal))
                {
                    lines[i] = key + "=" + value;
                }
            }
        }

        /// <summary>
        /// Credits the prizes given and not credited yet, each once under its key (coins and boosters; dice went into the stock
        /// as they were found). A write that fails leaves it for the next try (the key keeps it from paying twice).
        /// </summary>
        private void CreditPending()
        {
            if (_app == null)
            {
                return;
            }

            EventRewards rewards = _app.Meta.Events;
            string player = _app.Meta.Save.LocalPlayerId;
            IReadOnlyList<TreasureEarned> earned = Game.Earned;
            int done = _credited;
            for (int i = _credited; i < earned.Count; i++)
            {
                TreasureEarned e = earned[i];
                if (e.Prize.Coins <= 0 && !e.Prize.HasBoosters)
                {
                    done = i + 1;
                    continue;
                }

                string key = TreasureTrailGame.RewardKey(player, Game.RunId, e);
                try
                {
                    if (!rewards.Credited(key))
                    {
                        rewards.Credit(key, TreasureTrailGame.RewardId(e), e.Prize.Coins, e.Prize.Boosters, null);
                    }

                    done = i + 1;
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is InvalidDataException)
                {
                    // Not written: the next open tries again under the same key.
                    break;
                }
            }

            _credited = done;
        }

        /// <summary>A written state's lines, or null when the file is missing or unreadable (then the backup is read).</summary>
        private static string[]? Read(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    return null;
                }

                string[] lines = File.ReadAllLines(path);
                return TreasureTrailGame.Parse(lines) != null ? lines : null;
            }
            catch (IOException)
            {
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return null;
            }
        }

        /// <summary>Writes the state (whole, then swapped in with the last one kept beside it); false when it could not be written.</summary>
        private bool Save()
        {
            if (_folder == null)
            {
                return true;
            }

            try
            {
                if (FailWrites)
                {
                    throw new IOException("the preview's broken disk");
                }

                Directory.CreateDirectory(_folder);
                string path = Path.Combine(_folder, FileName), part = path + ".part";
                using (var stream = new FileStream(part, FileMode.Create, FileAccess.Write, FileShare.None))
                using (var writer = new StreamWriter(stream, new System.Text.UTF8Encoding(false)))
                {
                    foreach (string line in Game.Format())
                    {
                        writer.WriteLine(line);
                    }

                    writer.Flush();
                    stream.Flush(true);
                }

                if (File.Exists(path))
                {
                    File.Replace(part, path, path + ".bak");
                }
                else
                {
                    File.Move(part, path);
                }

                return true;
            }
            catch (IOException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
        }

        /// <summary>A run's seed from its id (FNV-1a), so a run's rolls are the same on every device and after a restart.</summary>
        public static ulong Seed(string runId)
        {
            ulong h = 14695981039346656037UL;
            foreach (char c in runId)
            {
                h ^= c;
                h *= 1099511628211UL;
            }

            return h;
        }

        /// <summary>The next launch's id: the config's run id with the launch's number (<c>pirate-test-001.2</c>, …).</summary>
        public static string NextRunId(string runId)
        {
            int dot = runId.LastIndexOf('.');
            int n = dot > 0 && int.TryParse(runId.Substring(dot + 1), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out int k) ? k : 1;
            return TreasureTrailConfig.RunId + "." + (n + 1).ToString(System.Globalization.CultureInfo.InvariantCulture);
        }
    }

    /// <summary>
    /// Treasure Trail · Pirate Adventure (the owner's pack "V5 Light" of 2026-12-19, his brief and motion demo): the Light board
    /// (his sea and shore still, the ship bobbing in the day's regions, a region's change cross-faded in 1.4 s), the perspective
    /// path of platforms and bridges with Twig hopping cell by cell (his four poses), the next six cells' prizes shown and the
    /// unknown sign beyond, the fog at the horizon, the reward island with its chest coming into view; the game's header (the
    /// blue info button opening the explainer, his logo, the red round close) and the time left under it; at the bottom the map's
    /// scroll in the game's round button, Roll on the game's green pill with his die (his face of the throw over it while a roll
    /// runs) and the dice left. A fork lights both branches with the album's arrows; a chest hops, opens and its prizes fly out,
    /// then the game's popup with Claim; the final adds the sparkles and Twig's joy, and its Claim goes Home. The map (his
    /// parchment unfolding from the scroll) shows the route dashed along his curves, the islands with their chests (a tap shows
    /// a chest's contents), the game's check on an opened one, his cross on the last, his marker on the current segment and the
    /// count.
    /// </summary>
    public static class TreasureTrailScreen
    {
        private static string D(string name) => PainterBase.DecorPrefix + name;

        public static readonly string Logo = D(OwnerPictures.TreasureLogo);

        public static readonly string Shore = D(OwnerPictures.TreasureShore);

        public static readonly string Ship = D(OwnerPictures.TreasureShip);

        public static readonly string Platform = D(OwnerPictures.TreasurePlatform);

        public static readonly string Bridge = D(OwnerPictures.TreasureBridge);

        public static readonly string Die = D(OwnerPictures.TreasureDie);

        public static readonly string Fog = D(OwnerPictures.TreasureFog);

        public static readonly string Scroll = D(OwnerPictures.TreasureScroll);

        public static readonly string Unknown = D(OwnerPictures.TreasureUnknown);

        public static readonly string Parchment = D(OwnerPictures.TreasureParchment);

        public static readonly string Marker = D(OwnerPictures.TreasureMarker);

        public static readonly string Cross = D(OwnerPictures.TreasureCross);

        private static readonly string[] Faces = { D(OwnerPictures.TreasureFace(1)), D(OwnerPictures.TreasureFace(2)), D(OwnerPictures.TreasureFace(3)), D(OwnerPictures.TreasureFace(4)) };

        private static readonly string TwigIdle = D(OwnerPictures.TreasureTwig("idle")), TwigWave = D(OwnerPictures.TreasureTwig("wave")),
            TwigJump = D(OwnerPictures.TreasureTwig("jump")), TwigJoy = D(OwnerPictures.TreasureTwig("joy"));

        private static readonly Dictionary<string, string> Seas = new Dictionary<string, string>(StringComparer.Ordinal);
        private static readonly Dictionary<string, string> Islands = new Dictionary<string, string>(StringComparer.Ordinal);
        private static readonly Dictionary<string, string> Minis = new Dictionary<string, string>(StringComparer.Ordinal);
        private static readonly Dictionary<string, string> Titles = new Dictionary<string, string>(StringComparer.Ordinal);
        private static readonly string[] ChestPictures = new string[6];
        private static readonly string[] Numbers = new string[1001];
        private static readonly string[] TimesTexts = new string[100];
        private static readonly Func<int, int, byte[]> ShadowRender = (w, h) => UiRaster.RoundShadow(w, h, w * 0.18f, h * 0.18f, h * 0.3f, h * 0.16f, 1f, C.TreasureShadow);
        private static readonly Func<int, int, byte[]> LightRender = (w, h) => UiRaster.RoundShadow(w, h, w * 0.2f, h * 0.2f, h * 0.3f, h * 0.18f, 1f, C.TreasureLight);
        private static readonly Func<int, int, byte[]> GlowRender = (w, h) => UiRaster.RoundShadow(w, h, w * 0.16f, h * 0.16f, h * 0.32f, h * 0.12f, 1f, C.TreasureChoice);
        private static readonly Func<int, int, byte[]> RoundRender = (w, h) => ShopBodyRaster.RoundButton(Math.Min(w, h), 0.085f, ShopBodyDesign.RoundCreamRing, ShopBodyDesign.RoundBlueFace);

        /// <summary>A region's sea (its picture's name).</summary>
        public static string Sea(string regionId) => Named(Seas, regionId, id => D(OwnerPictures.TreasureSeaFile(id)));

        public static string Island(string regionId) => Named(Islands, regionId, id => D(OwnerPictures.TreasureIsland(id)));

        public static string Mini(string regionId) => Named(Minis, regionId, id => D(OwnerPictures.TreasureMini(id)));

        /// <summary>A region's title (the strings' <c>minigame.treasure.region.&lt;id&gt;</c>).</summary>
        public static string Title(string regionId) => Named(Titles, regionId, id => PlaytestText.T("minigame.treasure.region." + id.ToLowerInvariant()));

        /// <summary>A chest's picture, closed or open.</summary>
        public static string Chest(TreasureChestTier tier, bool open)
        {
            int i = ((int)tier * 2) + (open ? 1 : 0);
            return ChestPictures[i] ??= D(OwnerPictures.TreasureChest(tier, open));
        }

        private static string Named(Dictionary<string, string> cache, string key, Func<string, string> make)
        {
            if (!cache.TryGetValue(key, out string? name))
            {
                name = make(key);
                cache[key] = name;
            }

            return name;
        }

        /// <summary>A number's text, made once.</summary>
        private static string Num(int n) => n >= 0 && n < Numbers.Length ? Numbers[n] ??= NumberText.Group(n) : NumberText.Group(n);

        /// <summary>"×N", made once.</summary>
        private static string Times(int n) => n >= 0 && n < TimesTexts.Length ? TimesTexts[n] ??= PlaytestText.F("offer.times", n) : PlaytestText.F("offer.times", n);

        public static TreasureRegions Regions(IPainter p) =>
            TreasureTrailLook.Page(new Box(0f, 0f, p.Width, p.Height), ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));

        public static void Draw(IPainter p, DesignApp app, float since)
        {
            TreasureTrailSession s = app.Treasure;
            s.Ensure(app.LocalNow);
            s.Advance(app.Now, !app.DrawingCovered);
            float now = s.Clock;
            p.Mark("ui.minigame.treasure");
            TreasureRegions r = Regions(p);
            p.Hit(r.Screen, s.Swallow);
            bool interactive = !app.DrawingCovered;

            Board(p, s, r, now);
            bool final = s.Final && s.Game.Phase == TreasurePhase.Chest;
            Header(p, app, s, r, interactive, final);
            if (!final)
            {
                BottomRow(p, s, r, now, interactive);
            }

            if (s.Game.Phase == TreasurePhase.Choice && s.HopAt == TreasureTrailSession.Never && !s.MapShown(now))
            {
                Choice(p, s, r, now, interactive);
            }

            float cross = s.Cross(now);
            if (cross >= 0f)
            {
                Banner(p, s, r, now);
            }

            if (s.PopupShown(now))
            {
                RewardPopup(p, s, now, interactive);
            }

            if (s.MapShown(now))
            {
                MapPopup(p, s, r, now, interactive);
            }
        }

        // ---- The board ------------------------------------------------------------------------------------------------------

        /// <summary>
        /// The Light board (the brief's §3, the demo's <c>board</c>): the sea and the shore (the next region's cross-fading in),
        /// the bridges between the cells far to near, the platforms with their prizes, the reward island with its chest, the fog,
        /// Twig.
        /// </summary>
        private static void Board(IPainter p, TreasureTrailSession s, TreasureRegions r, float now)
        {
            TreasureTrailGame game = s.Game;
            TreasureExpedition route = game.Expedition;
            TreasureWorld wd = r.World;
            float cross = Math.Max(0f, s.Cross(now));
            int stage = s.CrossAt != TreasureTrailSession.Never ? s.CrossFrom : s.ShownStage;
            Scene(p, r, route.Stages[stage].Region.Id, 1f, now);
            if (s.CrossAt != TreasureTrailSession.Never && stage + 1 < route.Stages.Count)
            {
                Scene(p, r, route.Stages[stage + 1].Region.Id, cross, now);
            }

            float pp = s.P(now);
            int pos = game.Position;
            bool jump = s.Hopping(now);
            int end = route.Stages[stage].End;
            int top = Math.Min(route.Total, Math.Min((jump ? s.HopFrom : pos) + 10 + (jump ? 1 : 0), end + (s.CrossAt != TreasureTrailSession.Never ? 10 : 0)));
            int low = Math.Max(-4, (jump ? s.HopFrom : pos) - 4);

            p.Mark("ui.minigame.treasure.path");
            // The bridges, far to near: between each cell and the one before, on every branch drawn.
            for (int n = top; n > low; n--)
            {
                for (int b = 0; b < 3; b++)
                {
                    var bn = (TreasureBranch)b;
                    if (!Shows(game, n, bn))
                    {
                        continue;
                    }

                    for (int b2 = 0; b2 < 3; b2++)
                    {
                        var bm = (TreasureBranch)b2;
                        if (!Shows(game, n - 1, bm) || (bn != TreasureBranch.None && bm != TreasureBranch.None && bn != bm))
                        {
                            continue;
                        }

                        float alpha = (n > end ? cross : 1f) * TreasureTrailLook.CellAlpha(n, pp) * Math.Min(Closed(game, n, bn), Closed(game, n - 1, bm));
                        BridgeBetween(p, wd, route, n, bn, n - 1, bm, pp, alpha);
                    }
                }
            }

            // The platforms far to near, the reward island at a chest's cell.
            for (int n = top; n >= low; n--)
            {
                if (n > 0 && route.ChestAt(n) is int chest)
                {
                    IslandAt(p, s, wd, route, n, chest, pp, now, n > end ? cross : 1f);
                    continue;
                }

                for (int b = 0; b < 3; b++)
                {
                    var bn = (TreasureBranch)b;
                    if (Shows(game, n, bn))
                    {
                        float alpha = (n > end ? cross : 1f) * TreasureTrailLook.CellAlpha(n, pp) * Closed(game, n, bn);
                        PlatformAt(p, s, wd, route, n, bn, pp, alpha, now);
                    }
                }
            }

            float fog = TreasureTrailLook.Fog(end, pp, cross);
            if (fog > 0f)
            {
                p.Mark("ui.minigame.treasure.fog");
                float[] a = TreasureTrailLook.FogNear, c = TreasureTrailLook.FogFar;
                p.PushAlpha(TreasureTrailLook.FogNearAlpha * fog);
                Fit(p, Fog, wd.Box(a[0], a[1], a[2], a[3]), C.TreasureFog, stretch: true);
                p.PopAlpha();
                p.PushAlpha(TreasureTrailLook.FogFarAlpha * fog);
                Fit(p, Fog, wd.Box(c[0], c[1], c[2], c[3]), C.TreasureFog, stretch: true);
                p.PopAlpha();
            }

            Box twig = TwigOnBoard(p, s, wd, route, pp, now);
            StepsLeft(p, s, twig, now);
            LandCaption(p, s, wd, now);
        }

        /// <summary>Whether cell <paramref name="n"/> is drawn on <paramref name="branch"/>: a fork's cells on its two branches, the others on none.</summary>
        private static bool Shows(TreasureTrailGame game, int n, TreasureBranch branch) =>
            game.Expedition.ForkHolding(n) >= 0 ? branch != TreasureBranch.None : branch == TreasureBranch.None;

        /// <summary>A branch not taken fades (closed for the run): 0.3 once chosen.</summary>
        private static float Closed(TreasureTrailGame game, int n, TreasureBranch branch)
        {
            if (branch == TreasureBranch.None)
            {
                return 1f;
            }

            TreasureBranch chosen = game.BranchAt(n);
            return chosen == TreasureBranch.None || chosen == branch ? 1f : 0.3f;
        }

        /// <summary>A region's sea, the ship (in the day's regions) and the shore, at <paramref name="alpha"/>.</summary>
        private static void Scene(IPainter p, TreasureRegions r, string regionId, float alpha, float now)
        {
            if (alpha <= 0f)
            {
                return;
            }

            TreasureWorld wd = r.World;
            p.PushAlpha(alpha);
            p.Mark("ui.minigame.treasure.ground");
            string sea = Sea(regionId);
            if (p.HasSprite(sea))
            {
                p.Sprite(sea, wd.Box(TreasureTrailLook.Sea(regionId)));
            }
            else
            {
                p.FillRoundGradient(r.Screen, 0f, regionId == "Moon" ? C.TreasureNightTop : C.TreasureSeaTop, regionId == "Moon" ? C.TreasureNightBottom : C.TreasureSeaBottom);
            }

            if (TreasureTrailLook.HasShip(regionId))
            {
                p.Mark("ui.minigame.treasure.ship");
                float[] ship = TreasureTrailLayout.Ship;
                (float bob, float roll) = TreasureTrailLook.Ship(now);
                Shadow(p, wd.Box(ship[0], ship[1] + (ship[2] * 0.39f), ship[2] * 0.82f, 6f), 0.33f);
                if (p.SpriteSize(Ship) is (int sw, int sh) && sw > 0)
                {
                    Box box = wd.Box(ship[0], ship[1] + bob, ship[2], ship[2] * sh / sw);
                    p.PushRotate(roll, box.CenterX, box.CenterY);
                    p.Sprite(Ship, box);
                    p.PopTransform();
                }
            }

            if (p.HasSprite(Shore))
            {
                p.Sprite(Shore, wd.Box(TreasureTrailLayout.Shore));
            }

            p.PopAlpha();
        }

        /// <summary>His bridge's end caps (the rope posts), a share of its picture's length, kept whole as it stretches.</summary>
        private const float BridgeCap = 0.1f;

        private static void BridgeBetween(IPainter p, TreasureWorld wd, TreasureExpedition route, int n, TreasureBranch bn, int m, TreasureBranch bm, float pp, float alpha)
        {
            if (alpha <= 0.01f)
            {
                return;
            }

            TreasureCellPose a = TreasureTrailLook.Point(route, n, bn, pp), b = TreasureTrailLook.Point(route, m, bm, pp);
            float x0 = wd.X(a.X), y0 = wd.Y(a.Y), x1 = wd.X(b.X), y1 = wd.Y(b.Y);
            float length = (float)Math.Sqrt(((x1 - x0) * (x1 - x0)) + ((y1 - y0) * (y1 - y0))) + (3f * wd.Scale);
            float width = a.W * TreasureTrailLook.BridgeShare * wd.Scale;
            float degrees = (float)(-Math.Atan2(x1 - x0, y1 - y0) * 180.0 / Math.PI);
            float cx = (x0 + x1) / 2f, cy = (y0 + y1) / 2f;
            p.PushAlpha(alpha);
            p.PushRotate(degrees, cx, cy);
            Box box = Box.FromCenter(cx, cy, width, length);
            if (p.SpriteSize(Bridge) is (int bw, int bh) && bw > 0 && bh > 0)
            {
                // Stretched along its length, its two ends (the rope posts) kept whole (the owner's word of 2026-12-20: "some
                // islands are badly joined, as if the bridge must be longer": a whole picture kept its proportions, so a long gap
                // got a short bridge floating between the platforms).
                float cap = width * (bh * BridgeCap) / bw;
                Kit.SlicedSprite(p, Bridge, box, 0f, BridgeCap, Math.Min(0.45f, cap / Math.Max(1f, length)));
            }
            else
            {
                p.FillRound(box, width * 0.2f, C.TreasureWood);
            }

            p.PopTransform();
            p.PopAlpha();
        }

        /// <summary>A platform with its soft shadow, and its prize while Twig has not reached it (the unknown sign beyond six cells).</summary>
        private static void PlatformAt(IPainter p, TreasureTrailSession s, TreasureWorld wd, TreasureExpedition route, int n, TreasureBranch branch, float pp, float alpha, float now)
        {
            if (alpha <= 0.01f)
            {
                return;
            }

            TreasureCellPose c = TreasureTrailLook.Point(route, n, branch, pp);
            p.PushAlpha(alpha);
            Shadow(p, wd.Box(c.X, c.Y + (c.W * 0.17f), c.W * 0.98f, c.W * 0.3f), 0.35f);
            Box plate = wd.Box(c.X, c.Y, c.W, c.W * TreasureTrailLook.PlatformAspect);
            if (!Fit(p, Platform, plate, C.TreasureWood, stretch: true))
            {
                p.FillRound(plate, plate.Height / 2f, C.TreasureWood);
            }

            TreasureTrailGame game = s.Game;
            if (n > game.Position)
            {
                float prize = TreasureTrailLook.PrizeAlpha(n, pp) * (Closed(game, n, branch) < 1f ? 0f : 1f);
                if (prize > 0.01f)
                {
                    p.PushAlpha(prize);
                    Box spot = wd.Box(c.X, c.Y - (c.W * 0.094f), c.W, c.W * 0.5f);
                    if (!TreasureTrailLook.Revealed(n, game.Position))
                    {
                        p.Mark("ui.minigame.treasure.prize");
                        Fit(p, Unknown, Box.FromCenter(spot.CenterX, spot.CenterY - (c.W * 0.04f * wd.Scale), c.W * 0.28f * wd.Scale, c.W * 0.4f * wd.Scale), C.TreasureWood);
                    }
                    else
                    {
                        PrizeOnCell(p, game.PrizeAt(n, branch), spot, c.W * wd.Scale);
                    }

                    p.PopAlpha();
                }
            }

            p.PopAlpha();
        }

        /// <summary>A cell's prize on its platform: the game's coin with its amount, his die, a booster's icon with ×N.</summary>
        private static void PrizeOnCell(IPainter p, TreasurePrize prize, Box spot, float w)
        {
            if (prize.IsEmpty)
            {
                return;
            }

            p.Mark("ui.minigame.treasure.prize");
            if (prize.Coins > 0)
            {
                Box coin = Box.FromCenter(spot.CenterX - (w * 0.13f), spot.CenterY, w * 0.32f, w * 0.32f);
                Kit.Petal(p, coin);
                Amount(p, Num(prize.Coins), new Box(coin.Right - (w * 0.02f), spot.CenterY - (w * 0.12f), coin.Right + (w * 0.3f), spot.CenterY + (w * 0.12f)), w * 0.19f, left: true);
                return;
            }

            if (prize.Dice > 0)
            {
                Fit(p, Die, Box.FromCenter(spot.CenterX, spot.CenterY, w * 0.36f, w * 0.36f), C.TreasureDie);
                return;
            }

            foreach (string id in TreasurePrize.BoosterIds)
            {
                int count = prize.BoosterCount(id);
                if (count > 0)
                {
                    Kit.BoosterIcon(p, id, Box.FromCenter(spot.CenterX, spot.CenterY - (w * 0.02f), w * 0.38f, w * 0.38f));
                    return;
                }
            }
        }

        /// <summary>
        /// The reward island at a chest's cell (the brief's §5; the demo's <c>island</c>): his island of the slot's region growing
        /// into view on the approach, a soft light behind the chest, its shadow on the sand, the chest closed until it opens (a hop
        /// first), the prizes flying out of it.
        /// </summary>
        private static void IslandAt(IPainter p, TreasureTrailSession s, TreasureWorld wd, TreasureExpedition route, int n, int chest, float pp, float now, float fade)
        {
            float d = n - pp;
            TreasureCellPose c = TreasureTrailLook.Point(route, n, pp);
            var isle = TreasureTrailLook.Island(c, d);
            float alpha = isle.Alpha * fade;
            if (alpha <= 0.01f)
            {
                return;
            }

            TreasureStage stage = route.Stages[chest];
            TreasureTrailGame game = s.Game;
            float t = game.Position == n ? s.ChestTime(now) : -1f;
            bool open = game.ChestsClaimed[chest] || (t >= TreasureTrailLook.OpenAt);
            float bounce = t >= 0f ? TreasureTrailLook.ChestHop(t) : 0f;
            p.PushAlpha(alpha);
            p.Mark("ui.minigame.treasure.island");
            string island = Island(stage.Region.Id);
            if (p.SpriteSize(island) is (int iw, int ih) && iw > 0)
            {
                p.Sprite(island, wd.Box(isle.X, isle.Y, isle.W, isle.W * ih / iw));
            }

            float cy = isle.ChestY - (TreasureTrailLook.ChestHopHeight * bounce);
            float lightR = isle.W * 0.62f;
            p.Picture("ui.minigame.treasure.light", wd.Box(isle.ChestX, cy, lightR, lightR), LightRender);
            Shadow(p, wd.Box(isle.ChestX, isle.Y + (isle.W * 0.095f), isle.W * 0.28f, isle.W * 0.052f), 0.4f);
            p.Mark("ui.minigame.treasure.chest");
            string picture = Chest(stage.Tier, open);
            float chestW = isle.ChestW * (1f + (bounce * 0.09f));
            if (p.SpriteSize(picture) is (int cw, int ch) && cw > 0)
            {
                p.Sprite(picture, wd.Box(isle.ChestX, cy, chestW, chestW * ch / cw));
            }

            if (t >= 0f)
            {
                Flight(p, s, wd, game.Expedition.ChestPrize(chest), isle.ChestX, cy, t, chest == route.Stages.Count - 1);
            }

            p.PopAlpha();
        }

        /// <summary>The prizes flying out of the opened chest; at the final the game's sparkles burst too.</summary>
        private static void Flight(IPainter p, TreasureTrailSession s, TreasureWorld wd, TreasurePrize prize, float cx, float cy, float t, bool final)
        {
            int items = TreasureTrailLook.Items(prize);
            if (final && t >= TreasureTrailLook.OpenAt)
            {
                p.Mark("ui.minigame.treasure.final");
                Kit.SparkleBurst(p, wd.X(cx), wd.Y(cy), 70f * wd.Scale, t - TreasureTrailLook.OpenAt);
                Kit.SparkleBurst(p, wd.X(cx), wd.Y(cy - 20f), 46f * wd.Scale, t - TreasureTrailLook.OpenAt - 0.25f);
            }

            int i = 0;
            float size = 40f * wd.Scale;
            if (prize.Coins > 0)
            {
                FlyOne(p, wd, cx, cy, i++, items, t, size, null);
            }

            foreach (string id in TreasurePrize.BoosterIds)
            {
                if (prize.BoosterCount(id) > 0)
                {
                    FlyOne(p, wd, cx, cy, i++, items, t, size, id);
                }
            }
        }

        private static void FlyOne(IPainter p, TreasureWorld wd, float cx, float cy, int i, int count, float t, float size, string? booster)
        {
            if (TreasureTrailLook.Fly(i, count, t) is (float dx, float dy, float alpha, float scale))
            {
                Box box = Box.FromCenter(wd.X(cx + dx), wd.Y(cy + dy), size * scale, size * scale);
                p.PushAlpha(alpha);
                if (booster == null)
                {
                    Kit.Petal(p, box);
                }
                else
                {
                    Kit.BoosterIcon(p, booster, box);
                }

                p.PopAlpha();
            }
        }

        /// <summary>
        /// Twig on his cell (the demo's): his feet on the platform's top at the line, rising in an arc while he hops (his jump pose,
        /// mirrored when he hops left), crouching to take off and squashing on landing, waving now and then, his joy at an open
        /// chest; beside a chest he stands left of it.
        /// </summary>
        private static Box TwigOnBoard(IPainter p, TreasureTrailSession s, TreasureWorld wd, TreasureExpedition route, float pp, float now)
        {
            p.Mark("ui.minigame.treasure.twig");
            TreasureTrailGame game = s.Game;
            bool jump = s.Hopping(now);
            int from = jump ? s.HopFrom : game.Position, to = jump ? s.HopFrom + 1 : game.Position;
            float v = jump ? TreasureTrailLook.HopShare(now - s.HopAt) : 0f;
            float lift = jump ? TreasureTrailLook.HopLift(now - s.HopAt) : 0f;
            TreasureCellPose a = TreasureTrailLook.Point(route, from, game.BranchAt(from), pp), b = TreasureTrailLook.Point(route, to, game.BranchAt(to), pp);
            float offA = route.ChestAt(from) != null && from > 0 ? -TreasureTrailLook.BesideChest : 0f, offB = route.ChestAt(to) != null && to > 0 ? -TreasureTrailLook.BesideChest : 0f;
            float x = a.X + offA + ((b.X + offB - a.X - offA) * v);
            float upA = offA != 0f ? TreasureTrailLook.BesideChestUp : 0f, upB = offB != 0f ? TreasureTrailLook.BesideChestUp : 0f;
            float feet = TreasureTrailLook.FeetY - (upA + ((upB - upA) * v));
            float sinceLand = s.LandAt == TreasureTrailSession.Never ? -1f : now - s.LandAt;
            float h = TreasureTrailLook.TwigHeight + ((float)Math.Sin(now * 3.25f) * TreasureTrailLook.Breath)
                - TreasureTrailLook.HopSquash(jump ? now - s.HopAt : -1f, sinceLand);
            Shadow(p, wd.Box(x, feet - 1f, (82f - (36f * lift)), 18f - (6f * lift)), 0.32f);
            float chest = s.ChestTime(now);
            bool joy = game.Finished || (chest >= TreasureTrailLook.OpenAt && game.Phase == TreasurePhase.Chest);
            string pose = jump ? TwigJump : joy ? TwigJoy : (now % TreasureTrailLook.WaveCycle) < TreasureTrailLook.WaveSeconds ? TwigWave : TwigIdle;
            bool flip = jump && b.X < a.X;
            if (p.SpriteSize(pose) is (int w, int hh) && w > 0)
            {
                float width = h * w / hh;
                Box box = wd.Box(x, feet - (h / 2f) - (TreasureTrailLook.Lift * lift), width, h);
                if (flip)
                {
                    p.PushSquash(-1f, 1f, box.CenterX, box.CenterY);
                }

                p.Sprite(pose, box);
                if (flip)
                {
                    p.PopTransform();
                }

                return box;
            }

            p.FillCircle(wd.X(x), wd.Y(feet - (h / 2f) - (TreasureTrailLook.Lift * lift)), h * 0.3f * wd.Scale, C.TreasureWood);
            return wd.Box(x, feet - (h / 2f) - (TreasureTrailLook.Lift * lift), h * 0.6f, h);
        }

        /// <summary>
        /// The steps still in hand over Twig's head while a roll runs, at a fork's choice and at a chest with steps left (the
        /// owner's word of 2026-12-20: "show while hopping how many are left, especially useful at the forks"): the game's cream
        /// pill with "N steps left", popping each time a hop takes one (at a fork's choice under "Choose your path!").
        /// </summary>
        private static void StepsLeft(IPainter p, TreasureTrailSession s, Box twig, float now)
        {
            TreasureTrailGame game = s.Game;
            int left = game.Remaining;
            // At a fork's choice the count stands under "Choose your path!" instead (over the branches' glow).
            bool rolling = game.Phase == TreasurePhase.Moving || (game.Phase == TreasurePhase.Chest && left > 0);
            if (!rolling || left <= 0 || game.Finished)
            {
                return;
            }

            p.Mark("ui.minigame.treasure.steps");
            float since = s.HopAt != TreasureTrailSession.Never ? now - s.HopAt : 1f;
            float pop = since < 0.25f ? 1f + (0.18f * (float)Math.Sin(Math.PI * since / 0.25f)) : 1f;
            float h = p.U(64f) * pop, w = p.U(300f) * pop;
            Box pill = Box.FromCenter(twig.CenterX, twig.Top - (h * 0.5f) - p.U(8f), w, h);
            string text = left == 1 ? PlaytestText.T("minigame.treasure.left_one") : s.StepsText.For(left);
            CreamPill(p, pill, text, h * 0.52f);
        }

        /// <summary>A stop's prize rising over Twig ("+10" with its icon), 0.9 s from the landing.</summary>
        private static void LandCaption(IPainter p, TreasureTrailSession s, TreasureWorld wd, float now)
        {
            if (s.LandAt == TreasureTrailSession.Never || s.LandPrize.IsEmpty || s.LastHop != TreasureHop.Landed || s.Hopping(now))
            {
                return;
            }

            float t = now - s.LandAt;
            if (t < 0f || t > 0.9f)
            {
                return;
            }

            p.Mark("ui.minigame.treasure.caption");
            float k = t / 0.9f;
            float y = TreasureTrailLook.FeetY - TreasureTrailLook.TwigHeight - 10f - (50f * TreasureTrailLook.Ease(k * 1.4f));
            TreasureCellPose c = TreasureTrailLook.Point(s.Game.Expedition, s.Game.Position, s.Game.BranchAt(s.Game.Position), s.Game.Position);
            p.PushAlpha(1f - (k * k));
            TreasurePrize prize = s.LandPrize;
            int amount = prize.Coins > 0 ? prize.Coins : prize.Dice > 0 ? prize.Dice : prize.Return + prize.Shuffle + prize.ExtraSlot + prize.BloomBurst;
            float icon = 46f * wd.Scale;
            Box iconBox = Box.FromCenter(wd.X(c.X) - (icon * 0.7f), wd.Y(y), icon, icon);
            PrizeIcon(p, prize, iconBox);
            Amount(p, s.LandText.For(amount), new Box(iconBox.Right, iconBox.Top, iconBox.Right + (icon * 2f), iconBox.Bottom), icon * 0.78f, left: true);
            p.PopAlpha();
        }

        /// <summary>A prize's one icon: the game's coin, his die, or its first booster's icon.</summary>
        private static void PrizeIcon(IPainter p, TreasurePrize prize, Box box)
        {
            if (prize.Coins > 0)
            {
                Kit.Petal(p, box);
            }
            else if (prize.Dice > 0)
            {
                Fit(p, Die, box, C.TreasureDie);
            }
            else
            {
                foreach (string id in TreasurePrize.BoosterIds)
                {
                    if (prize.BoosterCount(id) > 0)
                    {
                        Kit.BoosterIcon(p, id, box);
                        return;
                    }
                }
            }
        }

        // ---- The fork -------------------------------------------------------------------------------------------------------

        /// <summary>
        /// The choice at a fork (the brief's §2: "light the choices, use the project's arrows"): both branches' cells glowing, the
        /// album's green arrows pointing to each, a caption on the cream pill; a tap on a side takes that branch.
        /// </summary>
        private static void Choice(IPainter p, TreasureTrailSession s, TreasureRegions r, float now, bool interactive)
        {
            TreasureTrailGame game = s.Game;
            TreasureFork? fork = game.PendingFork;
            if (fork == null)
            {
                return;
            }

            p.Mark("ui.minigame.treasure.fork");
            TreasureWorld wd = r.World;
            TreasureExpedition route = game.Expedition;
            float pp = game.Position;
            float pulse = 0.75f + (0.25f * (float)Math.Sin((now - s.ChoiceAt) * 5f));
            float bandTop = float.MaxValue, bandBottom = float.MinValue;
            for (int i = 1; i <= fork.Length; i++)
            {
                for (int b = 1; b <= 2; b++)
                {
                    var branch = (TreasureBranch)b;
                    TreasureCellPose c = TreasureTrailLook.Point(route, fork.After + i, branch, pp);
                    Box glow = wd.Box(c.X, c.Y, c.W * 1.35f, c.W * 0.9f);
                    p.PushAlpha(pulse);
                    p.Picture("ui.minigame.treasure.fork.glow", glow, GlowRender);
                    p.PopAlpha();
                    bandTop = Math.Min(bandTop, glow.Top);
                    bandBottom = Math.Max(bandBottom, glow.Bottom);
                }
            }

            // The album's arrows beside the first branch cells, pointing out to each side.
            TreasureCellPose l = TreasureTrailLook.Point(route, fork.After + 1, TreasureBranch.Left, pp), rr = TreasureTrailLook.Point(route, fork.After + 1, TreasureBranch.Right, pp);
            float arrow = 120f * p.U(1f);
            float nudge = (float)Math.Sin((now - s.ChoiceAt) * 6f) * arrow * 0.06f;
            Box leftArrow = Box.FromCenter(Math.Max(r.Safe.Left + (arrow * 0.6f), wd.X(l.X - (l.W * 0.62f)) - nudge), wd.Y(l.Y), arrow, arrow);
            Box rightArrow = Box.FromCenter(Math.Min(r.Safe.Right - (arrow * 0.6f), wd.X(rr.X + (rr.W * 0.62f)) + nudge), wd.Y(rr.Y), arrow, arrow);
            Arrow(p, leftArrow, false);
            Arrow(p, rightArrow, true);

            Box pill = Box.FromCenter(r.Safe.CenterX, Math.Max(r.Timer.Bottom + p.U(70f), bandTop - p.U(70f)), p.U(560f), p.U(92f));
            CreamPill(p, pill, PlaytestText.T("minigame.treasure.choose"), p.U(46f));
            if (s.Game.Remaining > 0)
            {
                // The steps still in hand, so the player sees how far each branch takes him (the owner's word of 2026-12-20).
                p.Mark("ui.minigame.treasure.steps");
                Box steps = Box.FromCenter(pill.CenterX, pill.Bottom + p.U(46f), p.U(320f), p.U(68f));
                CreamPill(p, steps, s.Game.Remaining == 1 ? PlaytestText.T("minigame.treasure.left_one") : s.StepsText.For(s.Game.Remaining), p.U(36f));
            }

            if (interactive)
            {
                float top = Math.Max(r.Timer.Bottom + p.U(10f), bandTop), bottom = Math.Min(r.Roll.Top - p.U(240f), bandBottom + p.U(40f));
                if (bottom > top)
                {
                    p.Hit(new Box(r.Safe.Left, top, r.Safe.CenterX, bottom), s.Left);
                    p.Hit(new Box(r.Safe.CenterX, top, r.Safe.Right, bottom), s.Right);
                }
            }
        }

        /// <summary>The album's green turn arrow (its drawn arrow button while the picture is missing).</summary>
        private static void Arrow(IPainter p, Box box, bool right)
        {
            string picture = PainterBase.AlbumPrefix + AlbumNotebook.ArrowPicture(right, true);
            if (p.HasSprite(picture))
            {
                p.Sprite(picture, box);
            }
            else
            {
                Kit.ArrowButton(p, box.CenterX, box.CenterY, box.Width, right, null);
            }
        }

        // ---- The header and the bottom row -------------------------------------------------------------------------------

        /// <summary>The game's blue info button (the explainer), his logo whole, the red round close; the time left under the logo (hidden at the final).</summary>
        private static void Header(IPainter p, DesignApp app, TreasureTrailSession s, TreasureRegions r, bool interactive, bool final)
        {
            Kit.InfoButton(p, r.Info.CenterX, r.Info.CenterY, r.Info.Width, interactive ? s.Info : null);
            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", interactive ? s.Close : null);
            DrawLogo(p, r.Logo);
            if (!final)
            {
                OfferCards.Timer(p, r.Timer, s.TimerText(app.LocalNow), prefix: false);
            }
        }

        internal static void DrawLogo(IPainter p, Box box)
        {
            p.Mark("ui.minigame.treasure.logo");
            if (p.HasSprite(Logo))
            {
                p.Sprite(Logo, box);
                return;
            }

            Kit.WoodSign(p, Box.FromCenter(box.CenterX, box.CenterY, box.Width, box.Height * 0.62f), PlaytestText.T("minigame.treasure.title"), DesignTokens.Type.Title, SignDecor.Ivy);
        }

        /// <summary>
        /// The bottom row: the map's scroll in the game's round button (left), Roll on the green pill with his die (his face of the
        /// throw over it while a roll runs), the dice left on the cream pill (right; with none, its plus gives ten, the prototype's
        /// test) and a line saying how to get more.
        /// </summary>
        private static void BottomRow(IPainter p, TreasureTrailSession s, TreasureRegions r, float now, bool interactive)
        {
            TreasureTrailGame game = s.Game;
            bool still = s.Still(now) && !s.MapShown(now);

            // The map's scroll in the game's round button.
            p.Mark("ui.minigame.treasure.scroll");
            p.Mark("ui.round.glossy");
            float depth = Kit.Press(p, r.Scroll, interactive && still);
            Kit.Squash(p, r.Scroll, depth);
            Kit.SoftShadow(p, r.Scroll, r.Scroll.Width / 2f, 0.28f, 0.06f);
            p.Picture("ui.round.glossy/" + ShopBodyDesign.RoundBlueFace.Name, r.Scroll, RoundRender);
            Fit(p, Scroll, r.Scroll.Inset(r.Scroll.Width * 0.14f), C.TreasureWood);
            p.PopTransform();
            if (interactive && still)
            {
                p.Hit(Kit.Touch(p, r.Scroll), s.Map);
            }

            // Roll, or the die's face while a roll runs.
            bool rolling = game.Phase == TreasurePhase.Moving || s.Hopping(now) || (s.RollAt != TreasureTrailSession.Never && now - s.RollAt < TreasureTrailLook.DiceSeconds);
            p.Mark("ui.minigame.treasure.die");
            if (rolling && s.RollAt != TreasureTrailSession.Never)
            {
                (int face, float degrees) = TreasureTrailLook.Face(game.Roll, now - s.RollAt);
                p.PushRotate(degrees, r.Face.CenterX, r.Face.CenterY);
                Fit(p, Faces[Math.Max(1, Math.Min(4, face)) - 1], r.Face, C.TreasureDie);
                p.PopTransform();
            }
            else
            {
                bool can = game.Phase == TreasurePhase.Idle && game.Dice > 0;
                Kit.PrimaryButton(p, r.Roll, PlaytestText.T("minigame.treasure.roll"), interactive && can && still ? s.Roll : null);
                float icon = r.Roll.Height * 0.74f;
                Fit(p, Die, Box.FromCenter(r.Roll.Left + (r.Roll.Height * 0.62f), r.Roll.CenterY - (r.Roll.Height * 0.04f), icon, icon), C.TreasureDie);
                if (interactive && game.Phase == TreasurePhase.Idle && game.Dice <= 0)
                {
                    p.Hit(Kit.Touch(p, r.Roll), s.Roll);
                }
            }

            // The dice left.
            Box pill = r.Count;
            if (s.EmptyAt != TreasureTrailSession.Never && now - s.EmptyAt < 0.4f)
            {
                float k = (now - s.EmptyAt) / 0.4f;
                pill = pill.Offset((float)Math.Sin(k * Math.PI * 6) * (1f - k) * pill.Width * 0.06f, 0f);
            }

            Box text = CreamPill(p, pill, s.CountText.For(game.Dice), pill.Height * 0.5f, iconShare: 0.95f);
            Box dieBox = Box.FromCenter(pill.Left + (pill.Height * 0.42f), pill.CenterY, pill.Height * 0.86f, pill.Height * 0.86f);
            Fit(p, Die, dieBox, C.TreasureDie);
            _ = text;
            if (game.Dice <= 0 && !game.Finished)
            {
                Box plus = Box.FromCenter(dieBox.Right - (dieBox.Width * 0.1f), dieBox.Bottom - (dieBox.Height * 0.1f), dieBox.Width * 0.5f, dieBox.Width * 0.5f);
                if (p.HasSprite(GameNavigationDesign.Plus))
                {
                    p.Sprite(GameNavigationDesign.Plus, plus);
                }
                else
                {
                    p.FillCircle(plus.CenterX, plus.CenterY, plus.Width / 2f, C.ButtonPrimary);
                }

                if (interactive)
                {
                    p.Hit(Kit.Touch(p, pill), s.Refill);
                }

                if (game.Phase == TreasurePhase.Idle)
                {
                    Letters(p, r.Empty, PlaytestText.T("minigame.treasure.empty"), p.U(40f));
                }
            }
        }

        /// <summary>A cream pill (the game's) with its text: an icon's room at its left when <paramref name="iconShare"/> is set; returns the text's box.</summary>
        private static Box CreamPill(IPainter p, Box pill, string text, float height, float iconShare = 0f)
        {
            p.Mark("ui.minigame.treasure.pill");
            Box content = pill;
            if (Kit.HasSkin(p, SkinSlices.PillCream))
            {
                content = Kit.Skin(p, SkinSlices.PillCream, pill);
            }
            else
            {
                p.FillRound(pill, pill.Height / 2f, C.CreamFace);
                p.StrokeRound(pill, pill.Height / 2f, pill.Height * 0.05f, C.MedalGold);
            }

            float left = iconShare > 0f ? pill.Left + (pill.Height * iconShare) : content.Left;
            var line = new Box(left, content.Top, content.Right, content.Bottom);
            p.Mark("font.shop");
            p.Text(text, line.CenterX, pill.CenterY, NavigationSkin.Balance, C.TreasureInk, line.Width * 0.96f, height / p.U(NavigationSkin.Balance.Size), TextLook.Plain(C.TreasureInk));
            return line;
        }

        /// <summary>White Lilita One letters in a dark outline (the mini-games' captions).</summary>
        private static void Letters(IPainter p, Box line, string text, float height)
        {
            p.Mark("font.shop");
            p.Text(text, line.CenterX, line.CenterY, NavigationSkin.Balance, C.TextOnColor, line.Width * 0.94f, height / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
        }

        /// <summary>An amount in the counts' letters (white Lilita One in a dark outline).</summary>
        private static void Amount(IPainter p, string text, Box box, float height, bool left = false)
        {
            p.Mark("font.shop");
            TextLook look = NavigationSkin.TitleLetters;
            float scale = height / p.U(OfferLook.CountType.Size);
            if (left)
            {
                p.TextLeft(text, box.Left, box.CenterY, OfferLook.CountType, look.FillTop, box.Width * 1.6f, scale, look);
            }
            else
            {
                p.Text(text, box.CenterX, box.CenterY, OfferLook.CountType, look.FillTop, box.Width * 1.3f, scale, look);
            }
        }

        /// <summary>The next region's title on the cream pill while its sea fades in (the demo's banner).</summary>
        private static void Banner(IPainter p, TreasureTrailSession s, TreasureRegions r, float now)
        {
            TreasureExpedition route = s.Game.Expedition;
            int next = Math.Min(route.Stages.Count - 1, s.CrossFrom + 1);
            float t = (now - s.CrossAt) / TreasureTrailLayout.CrossfadeSeconds;
            float alpha = t < 0.15f ? t / 0.15f : t > 0.8f ? Math.Max(0f, (1f - t) / 0.2f) : 1f;
            p.Mark("ui.minigame.treasure.banner");
            p.PushAlpha(alpha);
            Box pill = Box.FromCenter(r.Safe.CenterX, r.World.Y(298f), p.U(620f), p.U(130f));
            CreamPill(p, pill, Title(route.Stages[next].Region.Id), p.U(60f));
            p.PopAlpha();
        }

        // ---- The reward popup ------------------------------------------------------------------------------------------------

        /// <summary>The reward popup's sizes in reference units: the chest, the prizes' row, and the whole body.</summary>
        private const float chestUnits = 300f, prizeUnits = 170f, PopupUnits = 16f + chestUnits + 18f + prizeUnits + 40f + DesignTokens.Size.CardPrimaryHeight + 20f;

        /// <summary>Claim's box on the reward popup (as <see cref="RewardPopup"/> lays it out, once it has popped).</summary>
        public static Box ClaimBox(IPainter p)
        {
            CardRegions r = ScreenLayout.Card(p.Width, p.Height, p.Insets, PopupUnits);
            return ScreenLayout.CardButton(r.Body, r.Body.Top + p.U(16f + chestUnits + 18f + prizeUnits + 40f), true, p.Scale);
        }

        /// <summary>
        /// The chest's reward in the game's popup (the orange card): its open chest, its prizes (the game's coin and boosters with
        /// their amounts) and the green Claim; at the final "Treasure found!" and the count of the route.
        /// </summary>
        private static void RewardPopup(IPainter p, TreasureTrailSession s, float now, bool interactive)
        {
            TreasureTrailGame game = s.Game;
            if (game.Expedition.ChestAt(game.Position) is not int k)
            {
                return;
            }

            bool final = k == game.Expedition.Stages.Count - 1;
            float since = s.ChestTime(now) - (final ? TreasureTrailLook.FinalPopupAt : TreasureTrailLook.PopupAt);
            p.Mark("ui.minigame.treasure.reward");
            CardRegions r = Kit.Card(p, PopupUnits, PlaytestText.T(final ? "minigame.treasure.final_title" : "minigame.treasure.chest_title"), null, Kit.Pop(since), sign: SignDecor.None);
            float y = r.Body.Top + p.U(16f);
            TreasureStage stage = game.Expedition.Stages[k];
            string picture = Chest(stage.Tier, true);
            float chestH = p.U(chestUnits);
            if (p.SpriteSize(picture) is (int w, int h) && w > 0)
            {
                float cw = chestH * w / h;
                p.Picture("ui.minigame.treasure.light", Box.FromCenter(r.Body.CenterX, y + (chestH / 2f), cw * 1.5f, chestH * 1.4f), LightRender);
                p.Sprite(picture, Box.FromCenter(r.Body.CenterX, y + (chestH / 2f), cw, chestH));
            }

            y += chestH + p.U(18f);
            PrizeRow(p, game.Expedition.ChestPrize(k), new Box(r.Body.Left, y, r.Body.Right, y + p.U(prizeUnits)));
            y += p.U(prizeUnits) + p.U(40f);
            Box claim = ScreenLayout.CardButton(r.Body, y, true, p.Scale);
            Kit.PrimaryButton(p, claim, PlaytestText.T("minigame.treasure.claim"), interactive ? s.ClaimAction : null);
            Kit.EndCard(p);
        }

        /// <summary>A prize's items in a row: the game's coin and its amount, his die, each booster's icon with ×N.</summary>
        private static void PrizeRow(IPainter p, TreasurePrize prize, Box row)
        {
            int items = TreasureTrailLook.Items(prize);
            if (items == 0)
            {
                return;
            }

            float icon = Math.Min(row.Height * 0.78f, row.Width / (items * 1.35f)), gap = icon * 0.35f;
            float x = row.CenterX - (((items * icon) + ((items - 1) * gap)) / 2f);
            float y = row.Top + (row.Height * 0.42f);
            if (prize.Coins > 0)
            {
                Item(p, new Box(x, y - (icon / 2f), x + icon, y + (icon / 2f)), null, Num(prize.Coins), false);
                x += icon + gap;
            }

            if (prize.Dice > 0)
            {
                Item(p, new Box(x, y - (icon / 2f), x + icon, y + (icon / 2f)), null, Times(prize.Dice), true);
                x += icon + gap;
            }

            foreach (string id in TreasurePrize.BoosterIds)
            {
                int n = prize.BoosterCount(id);
                if (n > 0)
                {
                    Item(p, new Box(x, y - (icon / 2f), x + icon, y + (icon / 2f)), id, Times(n), false);
                    x += icon + gap;
                }
            }
        }

        private static void Item(IPainter p, Box box, string? booster, string amount, bool die)
        {
            if (die)
            {
                Fit(p, Die, box.Inset(box.Width * 0.06f), C.TreasureDie);
            }
            else if (booster == null)
            {
                Kit.Petal(p, box.Inset(box.Width * 0.06f));
            }
            else
            {
                Kit.BoosterIcon(p, booster, box);
            }

            Amount(p, amount, new Box(box.Left, box.Bottom - (box.Height * 0.2f), box.Right, box.Bottom + (box.Height * 0.16f)), box.Height * 0.34f);
        }

        // ---- The map --------------------------------------------------------------------------------------------------------

        /// <summary>
        /// The map (the brief's §4): the board shaded, his parchment unfolding from the scroll in 0.25 s (folding back on close), the
        /// route dashed along his curves split by arc length, each slot's island with its label on the cream pill and its chest (the
        /// game's check on an opened one, his cross on the last until it is reached), a soft light on the current island, his
        /// marker's tip on the current segment, "Treasure Map", the red round close and "current / total". A tap on a chest shows
        /// its contents; a tap elsewhere closes the map.
        /// </summary>
        private static void MapPopup(IPainter p, TreasureTrailSession s, TreasureRegions r, float now, bool interactive)
        {
            float open = s.MapClosingAt != TreasureTrailSession.Never ? 1f - TreasureTrailLook.Unfold(now - s.MapClosingAt) : TreasureTrailLook.Unfold(now - s.MapAt);
            if (s.MapClosingAt != TreasureTrailSession.Never && open <= 0f)
            {
                return;
            }

            p.Mark("ui.minigame.treasure.map");
            p.FillRect(r.Screen, C.TreasureShade.WithAlpha(0.58f * open));
            p.Hit(r.Screen, interactive ? s.CloseMapAction : s.Swallow);
            TreasureMapRegions m = TreasureTrailLook.Map(r.Safe);
            TreasureWorld f = m.Frame;
            float k = 0.06f + (0.94f * open);
            p.PushTransform(0f, 0f, k, r.Scroll.CenterX, r.Scroll.CenterY);
            if (!Fit(p, Parchment, m.Parchment, C.TreasureParchment, stretch: true))
            {
                p.FillRound(m.Parchment, m.Parchment.Width * 0.06f, C.TreasureParchment);
            }

            p.Hit(m.Parchment, s.Swallow);
            p.Mark("font.shop");
            p.Text(PlaytestText.T("minigame.treasure.map"), m.Title.CenterX, m.Title.CenterY, NavigationSkin.Balance, C.TreasureInk, m.Title.Width * 1.1f,
                TreasureTrailLook.TitleSize * f.Scale / p.U(NavigationSkin.Balance.Size), TextLook.Plain(C.TreasureInk));

            // The route: his curves dashed, under the islands.
            float[] dashes = TreasureTrailLook.Dashes;
            float width = TreasureTrailLook.DashWidth * f.Scale * k;
            for (int i = 0; i + 5 < dashes.Length; i += 6)
            {
                p.Line(f.X(dashes[i]), f.Y(dashes[i + 1]), f.X(dashes[i + 2]), f.Y(dashes[i + 3]), width, C.TreasureRoute);
                p.Line(f.X(dashes[i + 2]), f.Y(dashes[i + 3]), f.X(dashes[i + 4]), f.Y(dashes[i + 5]), width, C.TreasureRoute);
            }

            TreasureTrailGame game = s.Game;
            TreasureExpedition route = game.Expedition;
            int current = s.ShownStage;
            for (int j = 0; j < route.Stages.Count; j++)
            {
                TreasureStage stage = route.Stages[j];
                (float x, float y) = TreasureTrailLook.Slot(j);
                bool done = game.ChestsClaimed[j];
                if (j == current && !game.Finished)
                {
                    p.Picture("ui.minigame.treasure.light", f.Box(x, y + 10f, TreasureTrailLook.MiniWidth * 1.15f, TreasureTrailLook.MiniWidth * 0.85f), LightRender);
                }

                string mini = Mini(stage.Region.Id);
                if (p.SpriteSize(mini) is (int mw, int mh) && mw > 0)
                {
                    p.Sprite(mini, f.Box(x, y, TreasureTrailLook.MiniWidth, TreasureTrailLook.MiniWidth * mh / mw));
                }

                CreamPill(p, f.Box(x, y + TreasureTrailLook.LabelDy, TreasureTrailLook.LabelWidth, TreasureTrailLook.LabelHeight), Title(stage.Region.Id), TreasureTrailLook.LabelHeight * 0.44f * f.Scale);
                string chest = Chest(stage.Tier, done);
                if (p.SpriteSize(chest) is (int cw, int ch) && cw > 0)
                {
                    p.Sprite(chest, f.Box(x, y + TreasureTrailLook.ChestDy, TreasureTrailLook.ChestWidth, TreasureTrailLook.ChestWidth * ch / cw));
                }

                if (done)
                {
                    Kit.CheckBadge(p, f.X(x + TreasureTrailLook.CheckDx), f.Y(y + TreasureTrailLook.CheckDy), TreasureTrailLook.CheckSize * f.Scale * 0.84f);
                }
                else if (j == route.Stages.Count - 1)
                {
                    Fit(p, Cross, f.Box(x + TreasureTrailLook.CrossDx, y + TreasureTrailLook.CrossDy, TreasureTrailLook.CrossWidth, TreasureTrailLook.CrossWidth), C.TreasureRoute);
                }

                if (interactive && open >= 1f)
                {
                    (float tx, float ty, float tw, float th) = TreasureTrailLook.ChestTouch(j);
                    p.Hit(f.Box(tx, ty, tw, th), s.Tips[j]);
                }
            }

            // His marker's tip on the current segment.
            int last = route.Stages.Count - 1;
            bool claimed = route.ChestAt(game.Position) is int at && game.ChestsClaimed[at];
            (int segment, float fraction) = TreasureTrailLook.MarkerPlace(route, game.Position, claimed);
            (float mx, float my) = TreasureTrailLook.Marker(segment, fraction);
            if (p.SpriteSize(Marker) is (int kw, int kh) && kw > 0)
            {
                float mh2 = TreasureTrailLook.MarkerWidth * kh / kw;
                p.Sprite(Marker, f.Box(mx, my - (mh2 / 2f), TreasureTrailLook.MarkerWidth, mh2));
            }
            else
            {
                p.FillCircle(f.X(mx), f.Y(my), 12f * f.Scale, C.TreasureRoute);
            }

            _ = last;
            p.Mark("font.shop");
            p.Text(s.ProgressText.For(game.Position, route.Total), m.Count.CenterX, m.Count.CenterY, NavigationSkin.Balance, C.TreasureInk, m.Count.Width * 1.4f,
                TreasureTrailLook.CountSize * f.Scale / p.U(NavigationSkin.Balance.Size), TextLook.Plain(C.TreasureInk));
            Kit.RoundButton(p, m.Close.CenterX, m.Close.CenterY, m.Close.Width, "ui.close", interactive && open >= 1f ? s.CloseMapAction : null);
            p.PopTransform();

            if (s.Tip >= 0 && open >= 1f)
            {
                MapTip(p, s, r, m, now);
            }
        }

        /// <summary>
        /// A map chest's contents (the brief's §4.3: a preview popup, no Claim, nothing credited; the same data as the real chest):
        /// the game's soft tooltip bubble with its title ("N steps to go" or "Received") over the prizes, its tail on the chest, the
        /// check once opened. A tap anywhere closes it.
        /// </summary>
        private static void MapTip(IPainter p, TreasureTrailSession s, TreasureRegions r, TreasureMapRegions m, float now)
        {
            TreasureTrailGame game = s.Game;
            int j = s.Tip;
            TreasureStage stage = game.Expedition.Stages[j];
            TreasurePrize prize = game.Expedition.ChestPrize(j);
            (float x, float y) = TreasureTrailLook.Slot(j);
            Box chest = m.Frame.Box(x, y + TreasureTrailLook.ChestDy, TreasureTrailLook.ChestWidth, TreasureTrailLook.ChestWidth * 0.9f);
            int items = TreasureTrailLook.Items(prize);
            var t = TreasureTrailLook.Tip(r.Safe, chest, items, p.U(1f));
            p.Mark("ui.minigame.treasure.tip");
            p.Hit(r.Screen, s.CloseTipAction);
            Box b = t.Bubble;
            float tailY = t.Below ? b.Top : b.Bottom;
            p.PushTransform(0f, 0f, TreasureTrailLook.TipPop(now - s.TipAt), t.TailX, tailY);
            float radius = p.U(HeartWeekLook.TipRadius), line = p.U(HeartWeekLook.TipLine), drop = p.U(HeartWeekLook.TipShadowDrop), tail = p.U(TreasureTrailLook.TipTail);
            Rgba tailFace = t.Below ? C.HeartWeekTipTop : C.HeartWeekTipBottom;
            Box diamond = Box.FromCenter(t.TailX, tailY, tail * 1.1f, tail * 1.1f);
            p.FillRound(new Box(b.Left, b.Top + drop, b.Right, b.Bottom + drop), radius, C.HeartWeekTipShadow.WithAlpha(HeartWeekLook.TipShadowAlpha));
            p.PushRotate(45f, t.TailX, tailY);
            p.FillRound(diamond, p.U(5f), tailFace);
            p.StrokeRound(diamond, p.U(5f), line, C.HeartWeekTipLine);
            p.PopTransform();
            p.FillRoundGradient(b, radius, C.HeartWeekTipTop, C.HeartWeekTipBottom);
            p.StrokeRound(b, radius, line, C.HeartWeekTipLine);
            p.PushRotate(45f, t.TailX, tailY);
            p.FillRound(Box.FromCenter(t.TailX, tailY, (tail * 1.1f) - (2f * line), (tail * 1.1f) - (2f * line)), p.U(4f), tailFace);
            p.PopTransform();

            bool done = game.ChestsClaimed[j];
            int left = stage.End - game.Position;
            string title = done ? PlaytestText.T("minigame.treasure.tip_done") : left == 1 ? PlaytestText.T("minigame.treasure.tip_one") : s.TipText.For(left);
            p.Mark("font.shop");
            p.Text(title, t.Title.CenterX, t.Title.CenterY, NavigationSkin.Balance, C.TreasureInk, t.Title.Width, t.Title.Height * 0.72f / p.U(NavigationSkin.Balance.Size), TextLook.Plain(C.TreasureInk));
            int i = 0;
            if (prize.Coins > 0)
            {
                Item(p, t.Icons[i++], null, Num(prize.Coins), false);
            }

            foreach (string id in TreasurePrize.BoosterIds)
            {
                int n = prize.BoosterCount(id);
                if (n > 0 && i < t.Icons.Length)
                {
                    Item(p, t.Icons[i++], id, Times(n), false);
                }
            }

            if (done)
            {
                float check = t.Icons[0].Height * 0.45f;
                Kit.CheckBadge(p, b.Right - (check * 0.3f), b.Top + (check * 0.3f), check);
            }

            p.PopTransform();
        }

        // ---- Helpers ---------------------------------------------------------------------------------------------------------

        /// <summary>A soft oval shadow (the board's), at <paramref name="alpha"/>.</summary>
        private static void Shadow(IPainter p, Box box, float alpha)
        {
            p.PushAlpha(alpha);
            p.Picture("ui.minigame.treasure.shadow", box.Inset(-box.Width * 0.12f, -box.Height * 0.4f), ShadowRender);
            p.PopAlpha();
        }

        /// <summary>An owner's picture in <paramref name="box"/> (stretched to it, or fitted keeping its aspect); false, drawing a soft disc of <paramref name="standIn"/>, while it is missing.</summary>
        private static bool Fit(IPainter p, string picture, Box box, Rgba standIn, bool stretch = false)
        {
            if (p.SpriteSize(picture) is (int w, int h) && w > 0 && h > 0)
            {
                if (stretch)
                {
                    p.Sprite(picture, box);
                }
                else
                {
                    float k = Math.Min(box.Width / w, box.Height / h);
                    p.Sprite(picture, Box.FromCenter(box.CenterX, box.CenterY, w * k, h * k));
                }

                return true;
            }

            if (!stretch)
            {
                p.FillCircle(box.CenterX, box.CenterY, Math.Min(box.Width, box.Height) * 0.36f, standIn);
            }

            return false;
        }

        /// <summary>His Home art (the bubble's token; the dice's flight on Home).</summary>
        internal static void DieIcon(IPainter p, Box box) => Fit(p, Die, box, C.TreasureDie);

        // ---- The explainer ---------------------------------------------------------------------------------------------------

        /// <summary>
        /// Treasure Trail's explainer (its (i)): Roll lit (a die a roll, 1 to 4 steps), the dice left lit (win levels to get dice),
        /// the path ahead lit (a cell pays where Twig stops), a fork (left coins, right boosters), the chest at a region's end, and
        /// the map's scroll lit.
        /// </summary>
        public static Explainer Guide(IPainter p, DesignApp app)
        {
            TreasureTrailSession s = app.Treasure;
            float u = p.U(1f);
            TreasureRegions r = Regions(p);
            var ex = new Explainer { Logo = DrawLogo, LogoBox = r.Logo };
            float margin = p.U(ExplainerLook.MarginUnits);

            Box safe = r.Safe;
            float h = safe.Height;

            // The path ahead at the top, its arrow down onto the cell two steps on.
            TreasureExpedition route = s.Game.Expedition;
            int ahead = Math.Min(route.Total, s.Game.Position + 2);
            TreasureCellPose cellPose = TreasureTrailLook.Point(route, ahead, s.Game.BranchAt(ahead), s.Game.Position);
            Box cell = r.World.Box(cellPose.X, cellPose.Y, cellPose.W, cellPose.W * TreasureTrailLook.PlatformAspect);
            var path = new ExplainItem(PlaytestText.T("minigame.treasure.explain.path")) { CaptionUnits = 44f };
            (_, float pathLine, _) = Explainers.Caption(p, path);
            path.At(safe.CenterX, r.Timer.Bottom + p.U(40f) + pathLine)
                .Spot(cell, 8f, 40f)
                .ArrowTo(cell, ExplainerEdge.Top, ExplainerEdge.Bottom, 0.5f);
            ex.Items.Add(path);

            // A fork and a chest as pictures in the middle, their captions under them, side by side.
            float art = p.U(170f);
            float artY = safe.Top + (h * 0.29f);
            var fork = new ExplainItem(PlaytestText.T("minigame.treasure.explain.fork")) { CaptionUnits = 40f };
            fork.Art(Box.FromCenter(safe.Left + (safe.Width * 0.27f), artY, art * 2f, art), (pp, box) =>
            {
                Box a = new Box(box.Left, box.Top, box.CenterX - (box.Width * 0.06f), box.Bottom), b = new Box(box.CenterX + (box.Width * 0.06f), box.Top, box.Right, box.Bottom);
                Kit.Petal(pp, a.Inset(a.Width * 0.18f));
                Kit.BoosterIcon(pp, "shuffle", b.Inset(b.Width * 0.12f));
            });
            ex.Items.Add(fork);

            var chest = new ExplainItem(PlaytestText.T("minigame.treasure.explain.chest")) { CaptionUnits = 40f };
            chest.Art(Box.FromCenter(safe.Left + (safe.Width * 0.74f), artY, art * 1.3f, art * 1.15f), (pp, box) => Fit(pp, Chest(TreasureChestTier.Grand, false), box, C.TreasureWood));
            ex.Items.Add(chest);

            // The map's scroll and Roll at the bottom: the map's caption higher at the left, Roll's right over its pill.
            var map = new ExplainItem(PlaytestText.T("minigame.treasure.explain.map")) { CaptionUnits = 42f };
            (_, float mapLine, Box mapBlock) = Explainers.Caption(p, map);
            map.At(safe.Left + margin + (mapBlock.Width / 2f), r.Scroll.Top - p.U(330f) - mapLine)
                .SpotCircle(r.Scroll.CenterX, r.Scroll.CenterY, r.Scroll.Width / 2f)
                .ArrowTo(r.Scroll, ExplainerEdge.Top, ExplainerEdge.Bottom, 0.5f);
            ex.Items.Add(map);

            var roll = new ExplainItem(PlaytestText.T("minigame.treasure.explain.roll")) { CaptionUnits = 42f };
            (_, float rollLine, Box rollBlock) = Explainers.Caption(p, roll);
            roll.At(Math.Min(safe.Right - margin - (rollBlock.Width / 2f), r.Roll.CenterX + p.U(80f)), r.Roll.Top - p.U(120f) - rollLine)
                .Spot(r.Roll, 8f, (r.Roll.Height / 2f / u) + 8f)
                .ArrowTo(r.Roll, ExplainerEdge.Top, ExplainerEdge.Bottom, 0.5f);
            ex.Items.Add(roll);
            ex.TapY = safe.Top + (h * 0.58f);
            return ex;
        }
    }
}
