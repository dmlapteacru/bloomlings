using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// A trail event as it is played (<see cref="TrailEvent"/>; the owner's Heart Week of 2026-12-15 first): its levels (<see cref="Pack"/>), its
    /// state (<see cref="TrailGame"/>) and what the page shows of it (the bar filling after a win, a stop reached opening, the map gliding
    /// to the next one, a stop's tooltip). In memory only: a prototype, nothing is saved or paid.
    /// </summary>
    public sealed class TrailSession
    {
        /// <summary>A moment that has not come.</summary>
        public const float Never = float.MinValue;

        /// <summary><see cref="WonAt"/> with no win to show: long ago.</summary>
        private const float LongAgo = -100f;

        private Dictionary<int, string>? _counts;
        private int _timerSeconds = -1;
        private string _timerText = string.Empty, _sign = string.Empty, _number = string.Empty;
        private int _signLevel = -1, _numberLevel = -1;

        public TrailSession(TrailEvent evt, EventPack pack)
        {
            if (evt.Map.Stops.Count != evt.Plan.Stops)
            {
                throw new ArgumentException("The map has a place for every stop of the plan.", nameof(evt));
            }

            Event = evt;
            Pack = pack;
            Game = new TrailGame(evt.Plan, pack.Rounds.LevelCount, string.Empty);
            Track = new CheckpointTrack(evt.Plan.Stops, CheckpointTrack.DefaultWindow, keepReached: true);
            CloseTip = () => Tip.Close(Clock);
            StopIcon = (p, k, box) => Event.DrawStopIcon(p, k, box, k == Track.Final);
            TapStops = new Action[evt.Plan.Stops];
            for (int k = 0; k < TapStops.Length; k++)
            {
                int stop = k;
                TapStops[k] = () => Tip.Tap(stop, Clock);
            }
        }

        public TrailEvent Event { get; }

        public TrailPlan Plan => Event.Plan;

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

        /// <summary>The map's height (its pixels from the bottom) at the screen's bottom; NaN until the page first draws.</summary>
        public float View { get; set; } = float.NaN;

        /// <summary>The stop the page puts in view when it draws first (<see cref="TrailLook.Focus"/>).</summary>
        public int FocusStop { get; private set; }

        /// <summary>The stop the view glides to (−1: none), from when, and from where (NaN until the glide starts).</summary>
        public int GlideStop { get; private set; } = -1;

        public float GlideAt { get; private set; }

        public float GlideFrom { get; set; } = float.NaN;

        /// <summary>The stop whose tooltip is open, and the one just let go.</summary>
        public RewardTip Tip { get; } = new RewardTip();

        /// <summary>When the page last opened (its idle motion's clock).</summary>
        public float OpenedAt { get; private set; }

        /// <summary>The next stop on the road (the grand one once every stop is reached).</summary>
        public int NextStop => Cut.Next(Wins);

        /// <summary>Whether the win shown now reached a stop.</summary>
        public bool ReachedNew => Cut.Reached(Wins) > Cut.Reached(WinsBefore);

        // The page's taps and pictures of the bar, made once: a frame makes no delegate for them.
        internal Action CloseTip { get; }

        internal Action[] TapStops { get; }

        internal ProgressBars.CheckpointArt StopIcon { get; }

        /// <summary>Opened from Home: the next stop in view, nothing moving; a win not shown yet plays.</summary>
        public void Opened(float now) => Show(now);

        /// <summary>Back from a level: a win counted there fills the bar, a stop it reached opens and the map glides on.</summary>
        public void Returned(float now) => Show(now);

        private void Show(float now)
        {
            Clock = now;
            OpenedAt = now;
            View = float.NaN;
            Tip.Reset();
            GlideStop = -1;
            Event.Reset(this, now);
            WinsBefore = Game.Seen;
            WonAt = LongAgo;
            FocusStop = Cut.Next(WinsBefore);
            if (Game.Unseen)
            {
                Game.MarkSeen();
                ShowWin(now);
            }
        }

        /// <summary>Level <paramref name="index"/> won (1-based): counted when it is the next one.</summary>
        public bool Won(int index) => Game.Won(index);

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
            Tip.Reset();
            ShowWin(now);
        }

        /// <summary>The test button once every level is won: the trail from its start; nothing while the grand stop waits.</summary>
        public void Restart(float now)
        {
            if (!Game.Restart())
            {
                return;
            }

            WinsBefore = 0;
            WonAt = LongAgo;
            Tip.Reset();
            GlideFrom = float.NaN;
            GlideAt = now;
            GlideStop = 0;
            Event.Reset(this, now);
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
            Clock = now;
            if (float.IsNaN(View))
            {
                View = TrailLook.Focus(r, FocusStop);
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
