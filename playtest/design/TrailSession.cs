using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Economy;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Definitions;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// A trail event as it is played (<see cref="TrailEvent"/>; the owner's Heart Week of 2026-12-15 first): its levels (<see cref="Pack"/>), its
    /// state (<see cref="TrailGame"/>), kept in the event's file of the data folder (<see cref="EventFile"/>), the stops' rewards, paid once each as
    /// they are reached (<see cref="TrailRewards"/>), and what the page shows of it: the bar filling after a win, a stop reached opening, the
    /// map gliding to the next one, a stop's tooltip, a grand stop that waits coming forward, opened and collected. What was paid is paid
    /// before its show: leaving, skipping or closing the app loses only the animation, and a win not shown yet plays on the next open.
    /// </summary>
    public sealed class TrailSession : IEventPage
    {
        /// <summary>A moment that has not come.</summary>
        public const float Never = float.MinValue;

        /// <summary><see cref="WonAt"/> with no win to show: long ago.</summary>
        private const float LongAgo = -100f;

        private readonly string? _folder;
        private readonly TrailRewards _rewards = new TrailRewards();
        private DesignApp? _app;

        /// <summary>Whether the state in memory is newer than the file (a write that failed is made again with the next one, and as the page opens).</summary>
        private bool _unwritten;

        private Dictionary<int, string>? _counts;
        private int _timerSeconds = -1;
        private string _timerText = string.Empty, _sign = string.Empty, _number = string.Empty;
        private int _signLevel = -1, _numberLevel = -1;

        /// <summary>The event <paramref name="evt"/> on its series <paramref name="pack"/>, its state read from its file in <paramref name="folder"/> (null: kept in memory only).</summary>
        public TrailSession(TrailEvent evt, EventPack pack, string? folder)
        {
            if (evt.Map.Stops.Count != evt.Plan.Stops)
            {
                throw new ArgumentException("The map has a place for every stop of the plan.", nameof(evt));
            }

            Event = evt;
            Pack = pack;
            _folder = folder;
            int levels = pack.Rounds.LevelCount;
            Game = TrailGame.Parse(evt.Plan, levels, EventFile.Read(folder, evt.FileName, lines => TrailGame.Parse(evt.Plan, levels, lines) != null))
                ?? new TrailGame(evt.Plan, levels, string.Empty);
            Track = new CheckpointTrack(evt.Plan.Stops, CheckpointTrack.DefaultWindow, keepReached: true);
            CloseTip = () => Tip.Close(Clock);
            BarBoxes = new Box?[evt.Plan.Stops];
            StopIcon = (p, k, box) =>
            {
                BarBoxes[k] = box;
                Event.DrawStopIcon(p, k, box, k == Track.Final);
            };
            TapStops = new Action[2 * evt.Plan.Stops];
            for (int k = 0; k < TapStops.Length; k++)
            {
                int stop = k;
                TapStops[k] = () =>
                {
                    Tip.Tap(stop, Clock);
                    _app?.Sound.Play(SoundCue.Click);
                };
            }
        }

        public TrailEvent Event { get; }

        public TrailPlan Plan => Event.Plan;

        string IEventPage.StatsSet => Event.StatsSet;

        LevelReward IEventPage.Pay(int level, DifficultyClass difficulty, int boostersUsed) =>
            _app?.Meta.Events.CreditLevel(Plan.EventId, level, Game.Player, Game.Run, difficulty, boostersUsed) ?? new LevelReward(0, null);

        void IEventPage.Return(DesignApp app) => app.ReturnToTrail(this);

        void IEventPage.Ahead(IPainter p, DesignApp app, IPictureWarmer? warmer) => TrailScreen.Ahead(p, app, this, warmer);

        /// <summary>The event's levels.</summary>
        public EventPack Pack { get; }

        public TrailGame Game { get; private set; }

        /// <summary>The levels cut into the stops.</summary>
        public TrailCut Cut => Game.Cut;

        /// <summary>The bar's checkpoints: a stop each, the grand one the final prize.</summary>
        public CheckpointTrack Track { get; }

        /// <summary>The levels won, in order.</summary>
        public int Wins => Game.Wins;

        /// <summary>The wins before the ones shown now (the bar fills from there, the prints before them lie already).</summary>
        public int WinsBefore { get; private set; }

        /// <summary>When the page came back after a counted win (its fill, the stop's opening and the glide run from there); far back when none.</summary>
        public float WonAt { get; private set; } = LongAgo;

        /// <summary>The app's clock as the page last had it.</summary>
        public float Clock { get; private set; }

        /// <summary>
        /// When a grand stop that waits came forward over the page (<see cref="TrailEvent.DrawFinale"/> runs from there), or <see cref="Never"/>
        /// until it does: it still stands on the map.
        /// </summary>
        public float GrandAt { get; private set; } = Never;

        /// <summary>When it is due to come forward (after the last win's fill), or <see cref="Never"/>.</summary>
        private float _grandDue = Never;

        /// <summary>When it was opened, when it was collected and when a write last failed, or <see cref="Never"/>.</summary>
        public float GrandOpenAt { get; private set; } = Never;

        public float CollectedAt { get; private set; } = Never;

        public float FailedAt { get; private set; } = Never;

        /// <summary>The map's height (its pixels from the bottom) at the screen's bottom; NaN until the page first draws.</summary>
        public float View { get; set; } = float.NaN;

        /// <summary>The stop the page puts in view when it draws first (<see cref="TrailLook.Focus"/>).</summary>
        public int FocusStop { get; private set; }

        /// <summary>The stop the view glides to (−1: none), from when, and from where (NaN until the glide starts).</summary>
        public int GlideStop { get; private set; } = -1;

        public float GlideAt { get; private set; }

        public float GlideFrom { get; set; } = float.NaN;

        /// <summary>The stop whose tooltip is open, and the one just let go: on the map by its number, on the bar by <see cref="TrailPlan.Stops"/> more.</summary>
        public RewardTip Tip { get; } = new RewardTip();

        /// <summary>When the page last opened (its idle motion's clock).</summary>
        public float OpenedAt { get; private set; }

        /// <summary>The next stop on the road (the grand one once every stop is reached).</summary>
        public int NextStop => Cut.Next(Wins);

        /// <summary>Whether the win shown now reached a stop.</summary>
        public bool ReachedNew => Cut.Reached(Wins) > Cut.Reached(WinsBefore);

        /// <summary>
        /// Whether the page has shown a whole frame since it opened: the clock stands while a frame waits for its pictures, so it has once the
        /// clock moved between two of its frames. From then on it is never held (<see cref="TrailScreen"/>).
        /// </summary>
        internal bool Whole { get; private set; }

        /// <summary>The page's clock at its last frame, NaN before its first.</summary>
        private float _drawnAt = float.NaN;

        /// <summary>How many parts of what it may show later were made ahead since it opened (<see cref="TrailScreen"/>).</summary>
        internal int Warmed { get; set; }

        // The page's taps and pictures of the bar, made once: a frame makes no delegate for them.
        internal Action CloseTip { get; }

        /// <summary>A tap on each stop's thing on the map, then, from <see cref="TrailPlan.Stops"/> on, on its picture on the bar (<see cref="StopOf"/>, <see cref="OnBar"/>).</summary>
        internal Action[] TapStops { get; }

        /// <summary>Where the bar drew each stop's picture this frame; null for those it does not show.</summary>
        internal Box?[] BarBoxes { get; }

        /// <summary>The stop whose tooltip is <paramref name="tip"/> (an index of <see cref="Tip"/>).</summary>
        public int StopOf(int tip) => tip % Plan.Stops;

        /// <summary>Whether the tooltip <paramref name="tip"/> hangs on the stop's picture on the bar, not on the map.</summary>
        public bool OnBar(int tip) => tip >= Plan.Stops;

        internal ProgressBars.CheckpointArt StopIcon { get; }

        /// <summary>The preview's broken disk: every write of the event's file fails while it is on.</summary>
        public bool FailWrites { get; set; }

        /// <summary>Ties the session to the app: its player, its save's rewards.</summary>
        public void Attach(DesignApp app)
        {
            _app = app;
            Ensure();
        }

        /// <summary>
        /// The state of the player whose save is loaded: another's is never taken over (a new profile starts the trail fresh), and a grand stop
        /// collected just before the app was closed is completed.
        /// </summary>
        public void Ensure()
        {
            if (_app == null)
            {
                return;
            }

            TrailGame game = Game.For(_app.Meta.Save.LocalPlayerId);
            if (game != Game)
            {
                Game = game;
                Forget(Clock);
            }

            if (_rewards.Reconcile(Game, _app.Meta.Events))
            {
                Save();
            }
        }

        /// <summary>What the page was showing, forgotten.</summary>
        private void Forget(float now)
        {
            WinsBefore = Game.Seen;
            WonAt = LongAgo;
            GlideStop = -1;
            GrandAt = Never;
            _grandDue = Never;
            GrandOpenAt = Never;
            CollectedAt = Never;
            FailedAt = Never;
            Tip.Reset();
            Event.Reset(this, now);
        }

        /// <summary>Opened from Home: the next stop in view, nothing moving; a win not shown yet plays.</summary>
        public void Opened(float now) => Show(now);

        /// <summary>Back from a level: a win counted there fills the bar, a stop it reached opens and the map glides on.</summary>
        public void Returned(float now) => Show(now);

        private void Show(float now)
        {
            Ensure();
            Retry();
            Clock = now;
            OpenedAt = now;
            View = float.NaN;
            Whole = false;
            _drawnAt = float.NaN;
            Warmed = 0;
            Forget(now);
            FocusStop = Cut.Next(WinsBefore);
            if (Game.Unseen)
            {
                ShowWin(now);
            }
            else if (Game.GrandWaiting)
            {
                // Left before it was collected: it comes forward again, an open one with everything out already.
                bool open = Game.Finale == MakeoverFinale.Opened;
                _grandDue = open ? now - Event.GrandEnterSeconds : now + Event.GrandDelay;
                GrandOpenAt = open ? now - Event.GrandOpenSeconds : Never;
            }
        }

        /// <summary>
        /// The view the page will open on when the player comes back from the level won just now, for its pictures (<see cref="TrailScreen.Ahead"/>);
        /// <see cref="Returned"/> starts from anew.
        /// </summary>
        internal void Prepare(TrailRegions r)
        {
            WinsBefore = Game.Seen;
            WonAt = LongAgo;
            View = TrailLook.Focus(r, Cut.Next(WinsBefore));
        }

        /// <summary>What a failed write left undone, tried again: the event's file and the reached stops' rewards.</summary>
        private void Retry()
        {
            if (_unwritten)
            {
                Save();
            }

            CreditReached();
        }

        private void CreditReached()
        {
            if (_app != null)
            {
                _rewards.CreditReached(Game, _app.Meta.Events);
            }
        }

        /// <summary>
        /// Level <paramref name="index"/> won (1-based): counted when it is the next one, written, and the stop it reached paid, all before the
        /// page shows it.
        /// </summary>
        public bool Won(int index)
        {
            Ensure();
            if (!Game.Won(index))
            {
                return false;
            }

            Save();
            CreditReached();
            return true;
        }

        /// <summary>The test button: one more win at once, shown on the page as a level's would be.</summary>
        public void AddWin(float now)
        {
            int before = Wins;
            if (!Game.AddWin())
            {
                return;
            }

            WinsBefore = before;
            Game.MarkSeen();
            Save();
            CreditReached();
            Tip.Reset();
            ShowWin(now);
        }

        /// <summary>The preview's jump: <paramref name="wins"/> wins, all shown, their stops paid as the page opens.</summary>
        public void Set(int wins, float now)
        {
            var game = new TrailGame(Plan, Cut.Levels, Game.Player);
            while (game.Wins < wins && game.AddWin())
            {
            }

            game.MarkSeen();
            Game = game;
            Forget(now);
            Save();
        }

        /// <summary>
        /// The test button once every level is won: the trail from its start, its stops paid already (a launch pays each once; a new profile is
        /// paid again). Nothing while the grand stop waits.
        /// </summary>
        public void Restart(float now)
        {
            if (!Game.Restart())
            {
                return;
            }

            Save();
            Forget(now);
            GlideFrom = float.NaN;
            GlideAt = now;
            GlideStop = 0;
        }

        /// <summary>Starts this win's fill on the page, and when it reached a stop the glide to the next one after what the event shows there.</summary>
        private void ShowWin(float now)
        {
            WonAt = now;
            if (ReachedNew)
            {
                GlideStop = NextStop;
                GlideAt = now + Event.GlideDelay(Cut.Reached(Wins) - 1);
                GlideFrom = float.NaN;
            }

            if (Game.GrandWaiting)
            {
                _grandDue = now + Event.FillDelay + Event.FillSeconds + Event.GrandDelay;
            }
        }

        /// <summary>When this win's show is over: the bar's fill, and after a stop the event's show there and the glide on.</summary>
        private float ShownBy => WonAt + (ReachedNew ? Event.GlideDelay(Cut.Reached(Wins) - 1) + Event.GlideSeconds : Event.FillDelay + Event.FillSeconds);

        /// <summary>The page has shown every win, or it is left in the middle of a show: written once.</summary>
        private void SeenAll()
        {
            if (Game.Unseen)
            {
                Game.MarkSeen();
                Save();
            }
        }

        /// <summary>The page is closed or left for a level: what it was showing counts as seen.</summary>
        public void Leave() => SeenAll();

        // ---- The grand stop that waits ----------------------------------------------------------------------------------------

        /// <summary>
        /// A session that keeps nothing, as this one will stand when the grand stop has come forward (<paramref name="open"/>: 0 still closed, else
        /// this share into its opening, 1 with everything out, the first avatar picked): its show is drawn with it unseen, for its pictures
        /// (<see cref="TrailScreen"/>).
        /// </summary>
        internal TrailSession Rehearsal(float now, float open)
        {
            var s = new TrailSession(Event, Pack, null) { Clock = now, OpenedAt = OpenedAt, View = View };
            while (s.Game.AddWin())
            {
            }

            s.Game.MarkSeen();
            s.WinsBefore = s.Wins;
            s.GrandAt = now - Event.GrandEnterSeconds - Event.GrandOpenSeconds;
            if (open > 0f && s.Game.Open())
            {
                s.GrandOpenAt = now - (open * Event.GrandOpenSeconds);
                if (s.Plan.Grand.Avatars.Count > 0)
                {
                    s.Game.ChooseAvatar(s.Plan.Grand.Avatars[0]);
                }
            }

            return s;
        }

        /// <summary>Whether its show lies over the page at <paramref name="now"/> (<see cref="TrailEvent.DrawFinale"/>): the page's own taps wait.</summary>
        public bool FinaleOn(float now) =>
            GrandAt != Never && (Game.GrandWaiting || (CollectedAt != Never && now - CollectedAt < Event.GrandBackSeconds));

        /// <summary>Whether a tap opens it now: it has come forward and is still closed.</summary>
        public bool CanOpenGrand(float now) => Game.Finale == MakeoverFinale.Closed && GrandAt != Never && now - GrandAt >= Event.GrandEnterSeconds;

        /// <summary>
        /// The tap that opens it, written before its show (closed again, <see cref="FailedAt"/>, when it cannot be written); true when it opens.
        /// </summary>
        public bool OpenGrand(float now)
        {
            if (!CanOpenGrand(now) || !Written(now, game => game.Open()))
            {
                return false;
            }

            GrandOpenAt = now;
            return true;
        }

        /// <summary>
        /// A tap on avatar <paramref name="index"/> of the open one: picked (another until Collect) and written. Not after a Collect the save refused:
        /// the one it was tapped with is given already (<see cref="TrailRewards.Pending"/>).
        /// </summary>
        public bool Pick(int index)
        {
            MakeoverChest? chest = Game.Chest;
            return chest != null && !_rewards.Pending(Game) && index >= 0 && index < chest.Avatars.Count && Written(Clock, game => game.ChooseAvatar(chest.Avatars[index]));
        }

        /// <summary>The avatar picked, by its place in the chest (−1: none yet).</summary>
        public int Picked
        {
            get
            {
                for (int i = 0; Game.Chest != null && Game.Avatar != null && i < Game.Chest.Avatars.Count; i++)
                {
                    if (Game.Chest.Avatars[i] == Game.Avatar)
                    {
                        return i;
                    }
                }

                return -1;
            }
        }

        /// <summary>Whether Collect takes a tap at <paramref name="now"/>: everything out, an avatar picked where there are some.</summary>
        public bool CanCollect(float now) => Game.CanCollect && GrandOpenAt != Never && now - GrandOpenAt >= Event.GrandOpenSeconds;

        /// <summary>
        /// Collect: everything it holds credited once under its key in one save write, then the trail completed. Null when it cannot be yet, or
        /// when the save could not be written (<see cref="FailedAt"/>): Collect stays for another tap.
        /// </summary>
        public EventCredit? Collect(float now)
        {
            if (_app == null || !CanCollect(now))
            {
                return null;
            }

            EventCredit? credit = _rewards.Collect(Game, _app.Meta.Events);
            if (credit == null)
            {
                FailedAt = now;
                return null;
            }

            CollectedAt = now;
            Save();
            return credit;
        }

        /// <summary>A change that counts only once it is written: undone, and the moment kept, when the file cannot be written.</summary>
        private bool Written(float now, Func<TrailGame, bool> change)
        {
            string[] before = Game.Format();
            if (!change(Game))
            {
                return false;
            }

            if (Save())
            {
                return true;
            }

            Game = TrailGame.Parse(Plan, Cut.Levels, before)!;
            FailedAt = now;
            return false;
        }

        /// <summary>Writes the state; false when it could not be written (tried again with the next write and as the page opens).</summary>
        private bool Save()
        {
            _unwritten = !EventFile.Write(_folder, Event.FileName, Game.Format(), FailWrites);
            return !_unwritten;
        }

        /// <summary>A drag: the map follows the finger (positive <paramref name="dy"/> down shows what is above), any glide stops, a tooltip closes.</summary>
        public void Scroll(TrailRegions r, float dy)
        {
            GlideStop = -1;
            Tip.Close(Clock);
            View = TrailLook.Clamp(r, (float.IsNaN(View) ? 0f : View) + (dy / r.Scale));
        }

        /// <summary>The page's clock moves on and the view with a glide (eased; a drag stops it).</summary>
        internal void Tick(TrailRegions r, float now)
        {
            Whole |= now > _drawnAt;
            _drawnAt = now;
            Clock = now;
            if (float.IsNaN(View))
            {
                View = TrailLook.Focus(r, FocusStop);
            }

            if (_grandDue != Never && now >= _grandDue)
            {
                (GrandAt, _grandDue) = (_grandDue, Never);
            }

            if (Game.Unseen && now >= ShownBy)
            {
                SeenAll();
            }

            if (GlideStop < 0 || now < GlideAt)
            {
                return;
            }

            if (float.IsNaN(GlideFrom))
            {
                GlideFrom = View;
            }

            float k = TrailLook.Ease(now - GlideAt, 0f, Event.GlideSeconds);
            View = GlideFrom + ((TrailLook.Focus(r, GlideStop) - GlideFrom) * k);
            if (k >= 1f)
            {
                GlideStop = -1;
                View = TrailLook.Clamp(r, View);
            }
        }

        /// <summary>How far the bar's fill has grown after this win (1 long after, and with none).</summary>
        public float Fill(float now) => TrailLook.Ease(now - WonAt, Event.FillDelay, Event.FillSeconds);

        /// <summary>The bar's progress now: the wins before, growing to the wins after over the fill after a win.</summary>
        public float ShownProgress(float now)
        {
            float from = Cut.Progress(WinsBefore), to = Cut.Progress(Wins);
            return from + ((to - from) * Fill(now));
        }

        /// <summary>The seconds since this win's stop was reached (at the fill's end), negative before or when it reached none.</summary>
        public float SinceReached(float now) => ReachedNew ? now - (WonAt + Event.FillDelay + Event.FillSeconds) : -1f;

        /// <summary>The stops the page shows as reached: one reached by this win only once the bar's fill gets there.</summary>
        public int ShownReached(float now) => Cut.Reached(ReachedNew && SinceReached(now) < 0f ? WinsBefore : Wins);

        // ---- The texts, made again only when they change ----------------------------------------------------------------------

        /// <summary>The bar's count ("3/6").</summary>
        internal string CountText(int done, int need)
        {
            _counts ??= new Dictionary<int, string>();
            int key = (done * 1000) + need;
            if (!_counts.TryGetValue(key, out string? text))
            {
                text = Event.F("count", done, need);
                _counts[key] = text;
            }

            return text;
        }

        /// <summary>The next level's number.</summary>
        internal string NumberOf(int level)
        {
            if (_numberLevel != level)
            {
                _numberLevel = level;
                _number = NumberText.Group(level);
            }

            return _number;
        }

        /// <summary>A level's sign ("Heart Week 24 / 51").</summary>
        public string Sign(int level)
        {
            if (_signLevel != level)
            {
                _signLevel = level;
                _sign = Event.F("sign", level, Cut.Levels);
            }

            return _sign;
        }

        /// <summary>The time left to the end of the event's window ("9d 04h").</summary>
        public string TimerText(DateTime localNow)
        {
            TimeSpan left = Plan.Window.EndsAt(localNow) - localNow;
            int seconds = (int)Math.Max(0d, Math.Min(int.MaxValue, left.TotalSeconds));
            if (seconds != _timerSeconds)
            {
                _timerSeconds = seconds;
                _timerText = OfferCatalog.TimeLeft(TimeSpan.FromSeconds(seconds));
            }

            return _timerText;
        }
    }
}
