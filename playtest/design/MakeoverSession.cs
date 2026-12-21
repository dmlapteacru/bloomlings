using System;
using System.Collections.Generic;
using System.IO;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;

namespace Bloomlings.Playtest.Design
{
    /// <summary>What a makeover's page shows now (<see cref="MakeoverSession.Stage"/>).</summary>
    public enum MakeoverStage
    {
        /// <summary>The scene: building it, or done with Watch Again.</summary>
        Terrace,

        /// <summary>The finale's first five seconds: the piece placed, the bar filled, the interface fading, the zoom, the black.</summary>
        Sequence,

        /// <summary>The finale's video with its sound.</summary>
        Video,

        /// <summary>The grand chest over the blurred last frame: closed, opening, or open with its rewards and Collect.</summary>
        Chest,

        /// <summary>After Collect: the chest screen fading back to the done scene.</summary>
        Back,

        /// <summary>Watch Again: the black, the video, then back to the scene.</summary>
        Watch,
    }

    /// <summary>
    /// A makeover's game (<see cref="MakeoverGame"/> on its event's plan, <see cref="MakeoverEvent"/>) with what its page needs
    /// beside it: when the last piece was bought (its objects appear from then, and the purchase waits until they have), when a
    /// tap found too little currency, when a chapter's chest opened, when each cleanup item was cleared, the bar's fill in motion,
    /// and the finale's moments (the owner's Makeover_Finale.md: the sequence from the last purchase, the video, the chest's coming
    /// on, its opening, Collect, Watch Again). The state is kept in the app's data folder (the event's file, written whole and
    /// swapped in with a <c>.bak</c>; the owner's README: "on loading show it at once, do not play the sequence again"), a
    /// purchase counting only once it is written; a restart before the chest opened finds it closed, after it the rewards with
    /// Collect. Rooftop Romance's is <see cref="RooftopRomanceSession"/>.
    /// </summary>
    public class MakeoverSession
    {
        private readonly string? _folder;

        /// <summary>The cleanup items cleared on this page and when (their removal plays from then).</summary>
        private readonly Dictionary<string, float> _clearedAt = new Dictionary<string, float>();

        /// <summary>The event <paramref name="evt"/>'s game, read from its file in <paramref name="folder"/> (none: not kept).</summary>
        public MakeoverSession(MakeoverEvent evt, string? folder)
        {
            Event = evt;
            _folder = folder;
            Track = MakeoverLook.Track(evt.Plan.Chapters.Count);
            Anchors = step => Event.Anchor(this, step);
            string? file = folder == null ? null : Path.Combine(folder, evt.FileName);
            string[]? lines = file == null ? null : Read(file) ?? Read(file + ".bak");
            Game = MakeoverGame.Parse(evt.Plan, lines);
        }

        /// <summary>The event this session plays (its plan, file, video, scene and look).</summary>
        public MakeoverEvent Event { get; }

        /// <summary>The event's plan.</summary>
        public MakeoverPlan Plan => Event.Plan;

        /// <summary>The hands' anchors on the scene (the event's <see cref="MakeoverEvent.Anchor"/> for this session), made once.</summary>
        public Func<int, (float X, float Y)> Anchors { get; }

        /// <summary>A written state's lines, or null when the file is missing, unreadable or holds no progress (then the backup is read).</summary>
        private static string[]? Read(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    return null;
                }

                string[] lines = File.ReadAllLines(path);
                return Array.Exists(lines, l => l.StartsWith("progress=", StringComparison.Ordinal)) ? lines : null;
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

        public MakeoverGame Game { get; private set; }

        /// <summary>
        /// The bar's checkpoints: a chapter's chest each, the grand chest at the end, one chapter's chest in view at a time (the
        /// owner's word of 2026-12-18: the bar is shorter beside the currency's plaque, so "one in view; when it opens it moves
        /// left"), an opened one sliding out past the bar's start and the next coming in (<see cref="MakeoverLook.ChestsInView"/>).
        /// </summary>
        public CheckpointTrack Track { get; }

        /// <summary>The chest whose tooltip is open (−1 none) and when it opened.</summary>
        public int TipChest { get; private set; } = -1;

        public float TipAt { get; private set; } = -1f;

        /// <summary>Opens chest <paramref name="chapter"/>'s tooltip (a tap on it).</summary>
        public void OpenTip(int chapter, float now)
        {
            TipChest = chapter;
            TipAt = now;
        }

        /// <summary>Closes the tooltip (a tap anywhere).</summary>
        public void CloseTip() => TipChest = -1;

        /// <summary>When the sketch opened (−1: not open) and when it began to close (−1: not closing).</summary>
        public float SketchAt { get; private set; } = -1f;

        public float SketchClosedAt { get; private set; } = -1f;

        /// <summary>Whether the sketch is up (open, not closing).</summary>
        public bool SketchOpen => SketchAt >= 0f && SketchClosedAt < 0f;

        /// <summary>Opens the owner's sketch over the page (the first entry, the magnifier).</summary>
        public void OpenSketch(float now)
        {
            SketchAt = now;
            SketchClosedAt = -1f;
            CloseTip();
        }

        /// <summary>Starts closing the sketch; false when it was not open.</summary>
        public virtual bool CloseSketch(float now)
        {
            if (!SketchOpen)
            {
                return false;
            }

            SketchClosedAt = now;
            return true;
        }

        /// <summary>The sketch forgotten (the page's jump or start over).</summary>
        protected void ForgetSketch()
        {
            SketchAt = -1f;
            SketchClosedAt = -1f;
        }

        /// <summary>The bar's fill in motion (<see cref="ProgressMotion"/>).</summary>
        public ProgressMotion Fill { get; private set; } = new ProgressMotion();

        /// <summary>When the last step was bought (−1 none since the page came: the scene shows as it is), and which.</summary>
        public float BoughtAt { get; private set; } = -1f;

        public int BoughtStep { get; private set; } = -1;

        /// <summary>
        /// When the currency was last spent on this page (−1 none) and how much: a purchase's price, or the cleanup step's price with
        /// its first cleared item (not with the last one, which builds the step but spends nothing). The plaque's "−N" drops from here.
        /// </summary>
        public float SpentAt { get; private set; } = -1f;

        public int Spent { get; private set; }

        /// <summary>When a tap found too little currency (−1 never), and when the last chapter's chest opened (−1 none).</summary>
        public float ShortAt { get; set; } = -1f;

        public float ChapterAt { get; private set; } = -1f;

        /// <summary>The piece whose tap found too little currency (its hand shakes).</summary>
        public int ShortStep { get; private set; } = -1;

        /// <summary>When the chapter on came on (its checkpoint's scroll waits from here), and when the one before it did.</summary>
        public float StageAt { get; private set; } = -10f;

        public float StageBefore { get; private set; } = -10f;

        /// <summary>
        /// When the window's scroll for the chests reached at <paramref name="now"/> began: while a chapter's last piece is still
        /// appearing the bar shows the chapter before it, whose scroll began at <see cref="StageBefore"/> (else the window would
        /// jump back for that moment).
        /// </summary>
        public float StageFor(float now) => Busy(now) && Plan.Closes(BoughtCount) ? StageBefore : StageAt;

        /// <summary>How many pieces were built with the last purchase (its chapter's chest opens when that count closes one).</summary>
        public int BoughtCount { get; private set; } = -1;

        /// <summary>The seconds since step <paramref name="step"/> was bought at <paramref name="now"/>, or −1 when it was not just bought.</summary>
        public float Since(int step, float now) => BoughtStep == step && BoughtAt >= 0f ? now - BoughtAt : -1f;

        /// <summary>Whether the purchase waits: the last step's objects are still appearing.</summary>
        public bool Busy(float now) => BoughtStep >= 0 && MakeoverLook.Busy(Event.Seconds(BoughtStep), now - BoughtAt);

        // ---- The finale ----------------------------------------------------------------------------------------------------

        /// <summary>No such moment (the finale's times may be negative: a chest found waiting is dated back to its part's start).</summary>
        public const float Never = float.MinValue;

        /// <summary>When the live finale began: the last step bought on this page (−1 when the page opened on a done scene).</summary>
        public float FinaleAt { get; private set; } = Never;

        /// <summary>When the chest's part began: the video's end, its Skip, a missing video, or the page opened on a waiting chest.</summary>
        public float ChestAt { get; private set; } = Never;

        /// <summary>Whether the chest's part began from the video's natural end (its last frame then held) rather than the still.</summary>
        public bool Ended { get; private set; }

        /// <summary>When the chest was tapped open (−1 before; long ago when the page opened on an open chest).</summary>
        public float OpenAt { get; private set; } = Never;

        /// <summary>When Collect credited the chest (the chest screen fades back to the scene from then).</summary>
        public float CollectedAt { get; private set; } = Never;

        /// <summary>When Collect last failed to write (−1 never): its retry takes the same key.</summary>
        public float FailedAt { get; private set; } = Never;

        /// <summary>Watch Again: its tap, and its video's end or Skip (−1 none).</summary>
        public float WatchAt { get; private set; } = Never;

        public float WatchEndAt { get; private set; } = Never;

        /// <summary>Whether the video's sound plays.</summary>
        public bool TrackOn { get; private set; }

        /// <summary>The last video frame drawn (−1 none): shown again while the next one decodes.</summary>
        public int ShownFrame { get; private set; } = -1;

        /// <summary>When the frame shown last changed (a video stuck on one frame, or never showing one, counts as an error).</summary>
        public float ShownFrameAt { get; private set; } = Never;

        /// <summary>No frame ready yet at <paramref name="now"/>: the wait for the first one starts (a frame that never comes is an error).</summary>
        public void Waiting(float now)
        {
            if (ShownFrameAt == Never)
            {
                ShownFrameAt = now;
            }
        }

        /// <summary>A frame drawn at <paramref name="now"/>.</summary>
        public void Shown(int frame, float now)
        {
            if (frame != ShownFrame)
            {
                ShownFrame = frame;
                ShownFrameAt = now;
            }
        }

        /// <summary>The seconds a video may show no new frame before it counts as broken (the owner's "a video error": the still then).</summary>
        public const float StuckSeconds = 1.5f;

        /// <summary>The reward's ledger checked against the makeover's record once, as both were loaded (never after a write that failed in this run).</summary>
        private bool _reconciled;

        // The page's time at the last tick (a pick's failed write is dated with it).
        private float _clock;

        /// <summary>The preview's switch for a missing video (the still with the heroes in its place).</summary>
        public bool VideoMissing { get; set; }

        /// <summary>The seconds into the live finale (−1 when none plays).</summary>
        public float FinaleTime(float now) => FinaleAt > Never ? now - FinaleAt : -1f;

        /// <summary>What the page shows at <paramref name="now"/>.</summary>
        public MakeoverStage Stage(float now)
        {
            if (WatchAt > Never)
            {
                return MakeoverStage.Watch;
            }

            switch (Game.Finale)
            {
                case MakeoverFinale.Closed:
                case MakeoverFinale.Opened:
                    if (ChestAt == Never && FinaleAt > Never)
                    {
                        return now - FinaleAt < MakeoverFinaleLook.VideoStart ? MakeoverStage.Sequence : MakeoverStage.Video;
                    }

                    return MakeoverStage.Chest;
                case MakeoverFinale.Completed:
                    return CollectedAt > Never && now - CollectedAt < MakeoverFinaleLook.BackSeconds ? MakeoverStage.Back : MakeoverStage.Terrace;
                default:
                    return MakeoverStage.Terrace;
            }
        }

        /// <summary>
        /// The seconds into the video now playing (the live finale's or Watch Again's), or −1 when none plays: its sound's position
        /// while the sound plays (the frames follow it, so a slow frame never pulls them apart), else the page's clock.
        /// </summary>
        public float VideoTime(float now, ISoundOut? sound = null)
        {
            float clock;
            if (WatchAt > Never)
            {
                if (WatchEndAt != Never)
                {
                    return -1f;
                }

                clock = now - WatchAt - MakeoverFinaleLook.WatchVideo;
            }
            else if (Stage(now) == MakeoverStage.Video)
            {
                clock = now - FinaleAt - MakeoverFinaleLook.VideoStart;
            }
            else
            {
                return -1f;
            }

            return TrackOn && clock >= 0f && sound?.TrackSeconds is float heard ? heard : clock;
        }

        /// <summary>
        /// Moves the finale on at <paramref name="now"/>: a chest found waiting when the page opened (closed: it comes on over the
        /// still; open: its rewards shown with Collect); the video's end (or a missing video) starting the chest's part; Watch
        /// Again's end; a chest already credited under its key (a write that failed after the credit) completed; and the video's
        /// sound started with its first frame and stopped when it ends.
        /// </summary>
        public void Tick(float now, bool video, ISoundOut sound, EventRewards rewards, string playerId)
        {
            _clock = now;
            if (!_reconciled)
            {
                _reconciled = true;
                if (rewards.Credited(Plan.RewardKey(playerId)) && Game.CompleteCredited())
                {
                    Save();
                }
            }

            if ((Game.Finale == MakeoverFinale.Closed || Game.Finale == MakeoverFinale.Opened) && FinaleAt == Never && ChestAt == Never)
            {
                ChestAt = now - MakeoverFinaleLook.EnterAt;
                Ended = false;
                if (Game.Finale == MakeoverFinale.Opened)
                {
                    ChestAt = now - MakeoverFinaleLook.ReadyAt;
                    OpenAt = now - MakeoverFinaleLook.CollectAt(MakeoverFinaleLook.Count(Game.Chest ?? Plan.Grand));
                }
            }

            // A video that shows no frame, or no new one, for a while counts as broken (the still then).
            bool stuck = ShownFrameAt > Never && now - ShownFrameAt > StuckSeconds && ShownFrame < Event.Video.Frames - 1;
            if (Stage(now) == MakeoverStage.Video)
            {
                float t = VideoTime(now, sound);
                if (!video || (stuck && t > StuckSeconds))
                {
                    ChestAt = now;
                    Ended = false;
                }
                else if (t >= Event.Video.Seconds)
                {
                    ChestAt = now;
                    Ended = true;
                }
            }

            if (WatchAt > Never)
            {
                if (WatchEndAt == Never)
                {
                    float t = VideoTime(now, sound);
                    if ((!video || (stuck && t > StuckSeconds)) && t >= 0f)
                    {
                        WatchEndAt = now;
                    }
                    else if (t >= Event.Video.Seconds)
                    {
                        WatchEndAt = now;
                    }
                }
                else if (now - WatchEndAt >= MakeoverFinaleLook.BackSeconds)
                {
                    WatchAt = Never;
                    WatchEndAt = Never;
                }
            }

            float vt = VideoTime(now);
            bool playing = video && vt >= 0f && vt < Event.Video.Seconds;
            if (playing != TrackOn)
            {
                TrackOn = playing;
                sound.Track(playing ? Event.TrackName : null);
            }
        }

        /// <summary>Skip (after 2 s of the video): the live finale's chest over the still with the heroes, or Watch Again's way back.</summary>
        public void Skip(float now, ISoundOut sound)
        {
            if (WatchAt > Never && WatchEndAt == Never)
            {
                WatchEndAt = now;
            }
            else if (Stage(now) == MakeoverStage.Video)
            {
                ChestAt = now;
                Ended = false;
            }

            StopTrack(sound);
        }

        /// <summary>The page closed or the app went to the background: the video's sound stops and the video counts as skipped.</summary>
        public void Leave(float now, ISoundOut sound)
        {
            if (Stage(now) == MakeoverStage.Sequence)
            {
                // Left before the video: the finale counts as skipped (the chest over the still on return).
                ChestAt = now;
                Ended = false;
            }
            else if (TrackOn || Stage(now) == MakeoverStage.Video || (WatchAt > Never && WatchEndAt == Never))
            {
                Skip(now, sound);
            }

            StopTrack(sound);
        }

        /// <summary>
        /// The system back while the page is open: during the finale's first five seconds nothing (they play by themselves, the
        /// owner's), during a video Skip once it shows; else the event's own overlay closes, if it shows one; else the page closes (false).
        /// </summary>
        public bool Back(float now, ISoundOut sound)
        {
            MakeoverStage stage = Stage(now);
            if (stage == MakeoverStage.Sequence)
            {
                return true;
            }

            if (stage == MakeoverStage.Video || (stage == MakeoverStage.Watch && WatchEndAt == Never))
            {
                if (VideoTime(now) >= MakeoverFinaleLook.SkipAfter)
                {
                    Skip(now, sound);
                }

                return true;
            }

            // The event's own overlay (a sketch to compare) closes first.
            return stage == MakeoverStage.Terrace && Event.Back(this, now);
        }

        private void StopTrack(ISoundOut sound)
        {
            if (TrackOn)
            {
                TrackOn = false;
                sound.Track(null);
            }
        }

        /// <summary>A tap on the closed chest, once it waits: opened and written (a restart then finds the same rewards).</summary>
        public bool OpenChest(float now)
        {
            string[] before = Game.Format();
            if (Stage(now) != MakeoverStage.Chest || now - ChestAt < MakeoverFinaleLook.ReadyAt || !Game.Open())
            {
                return false;
            }

            if (!Save())
            {
                Game = MakeoverGame.Parse(Plan, before);
                FailedAt = now;
                return false;
            }

            OpenAt = now;
            return true;
        }

        /// <summary>Whether Collect shows at <paramref name="now"/>: the chest open, its rewards out.</summary>
        public bool CollectShown(float now) =>
            Game.Finale == MakeoverFinale.Opened && OpenAt > Never && now - OpenAt >= MakeoverFinaleLook.CollectAt(MakeoverFinaleLook.Count(Game.Chest ?? Plan.Grand));

        /// <summary>A tap on an avatar of the open chest: picked (another tap picks the other until Collect) and written.</summary>
        public bool Pick(int index)
        {
            MakeoverChest? chest = Game.Chest;
            string[] before = Game.Format();
            if (chest == null || index < 0 || index >= chest.Avatars.Count || !Game.ChooseAvatar(chest.Avatars[index]))
            {
                return false;
            }

            if (!Save())
            {
                Game = MakeoverGame.Parse(Plan, before);
                FailedAt = _clock;
                return false;
            }

            return true;
        }

        /// <summary>
        /// Collect: the chest's rewards credited once under its key (<see cref="EventRewards"/>: the ledger entry with the coins, the
        /// charges and the avatar in one save write), then the event completed and written. A write that fails leaves Collect for a
        /// retry with the same key; a second tap finds the event completed and does nothing.
        /// </summary>
        public EventCredit? Collect(float now, EventRewards rewards, string playerId)
        {
            MakeoverChest? chest = Game.Chest;
            if (!Game.CanCollect || chest == null || !CollectShown(now))
            {
                return null;
            }

            EventCredit credit;
            try
            {
                credit = rewards.Credit(Plan.RewardKey(playerId), Plan.GrandReward, chest.Coins, chest.Boosters, Game.Avatar);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is InvalidDataException)
            {
                // The save not written: Collect stays for a retry with the same key (the reward held once in memory).
                FailedAt = now;
                return null;
            }

            // A server economy pays no event rewards yet: the chest is completed here, its rewards shown, not credited.
            Game.Complete();
            CollectedAt = now;
            Save();
            return credit;
        }

        /// <summary>Watch Again on the done scene: the black, the video with its sound, then back to the scene without the chest.</summary>
        public void Watch(float now)
        {
            if (Game.Finale == MakeoverFinale.Completed && Stage(now) == MakeoverStage.Terrace)
            {
                WatchAt = now;
                WatchEndAt = Never;
                ShownFrame = -1;
                ShownFrameAt = Never;
            }
        }

        /// <summary>A tap building the first piece that can be built (the preview's frames and the motion video).</summary>
        public MakeoverBuy Buy(float now) => Buy(now, Game.Next);

        /// <summary>
        /// A tap on piece <paramref name="step"/>'s hand: built (unless the last piece is still appearing), or too little currency noted. A
        /// purchase counts only once it is written (the owner's "only after a successful save start the finale"); the last one starts
        /// the finale.
        /// </summary>
        public MakeoverBuy Buy(float now, int step)
        {
            if (Busy(now))
            {
                return MakeoverBuy.Done;
            }

            string[] before = Game.Format();
            int currency = Game.Currency;
            MakeoverBuy result = Game.Buy(step);
            if (result == MakeoverBuy.Bought)
            {
                if (!Save())
                {
                    Game = MakeoverGame.Parse(Plan, before);
                    return MakeoverBuy.Done;
                }

                Paid(now, currency - Game.Currency);
                Built(now, step);
            }
            else if (result == MakeoverBuy.Short)
            {
                ShortAt = now;
                ShortStep = step;
            }

            return result;
        }

        /// <summary>
        /// A tap on cleanup item <paramref name="id"/> on the scene (<see cref="MakeoverGame.Clear"/>): cleared (the step's price paid
        /// with the first one), or too little currency noted (the step's hand and the plaque shake). It counts only once it is
        /// written; the last item builds the cleanup step as a purchase builds a piece (its chapter's chest, the finale if it was the
        /// last). Nothing while a piece is still appearing (<see cref="MakeoverClear.Busy"/>) or when the write fails
        /// (<see cref="MakeoverClear.NotSaved"/>, the item back in place).
        /// </summary>
        public MakeoverClear Clear(float now, string id) => ClearGroup(now, new[] { id });

        /// <summary>
        /// One tap clearing the cleanup items <paramref name="ids"/> together (Earth Day's pile swept into the bin, the owner's word of
        /// 2026-12-21: "two or three taps to clear it all"), as <see cref="Clear(float, string)"/> clears one: the first of them pays
        /// the step's price if it is not paid yet, the last item of the cleanup builds the step, and it is written once (all or none:
        /// a failed write puts every one back). Items no longer there are passed over; nothing while the event's cleanup still shows
        /// its last tap (<see cref="MakeoverEvent.CleanupBusy"/>).
        /// </summary>
        public MakeoverClear ClearGroup(float now, IReadOnlyList<string> ids)
        {
            if (Busy(now) || Event.CleanupBusy(this, now))
            {
                return MakeoverClear.Busy;
            }

            string[] before = Game.Format();
            int currency = Game.Currency;
            MakeoverClear result = MakeoverClear.Locked;
            var cleared = new List<string>(ids.Count);
            foreach (string id in ids)
            {
                if (!Game.Remains(id))
                {
                    continue;
                }

                MakeoverClear one = Game.Clear(id);
                if (one == MakeoverClear.Cleared || one == MakeoverClear.Built)
                {
                    cleared.Add(id);
                    result = one;
                    if (one == MakeoverClear.Built)
                    {
                        break;
                    }
                }
                else
                {
                    if (cleared.Count == 0)
                    {
                        result = one;
                    }

                    break;
                }
            }

            if (cleared.Count > 0)
            {
                if (!Save())
                {
                    Game = MakeoverGame.Parse(Plan, before);
                    return MakeoverClear.NotSaved;
                }

                Paid(now, currency - Game.Currency);
                foreach (string id in cleared)
                {
                    _clearedAt[id] = now;
                }

                if (result == MakeoverClear.Built)
                {
                    Built(now, Plan.CleanupStep);
                }
            }
            else if (result == MakeoverClear.Short)
            {
                ShortAt = now;
                ShortStep = Plan.CleanupStep;
            }

            return result;
        }

        /// <summary>The currency spent at <paramref name="now"/> (nothing when <paramref name="amount"/> is 0: a cleanup item after the first).</summary>
        private void Paid(float now, int amount)
        {
            if (amount > 0)
            {
                SpentAt = now;
                Spent = amount;
            }
        }

        /// <summary>When cleanup item <paramref name="id"/> was cleared on this page (its removal plays from then), or −1 when it was not.</summary>
        public float ClearedAt(string id) => _clearedAt.TryGetValue(id, out float at) ? at : -1f;

        /// <summary>A piece built at <paramref name="now"/> (bought, or the cleanup's last item cleared), written: its appearance, its chapter's chest, the finale.</summary>
        private void Built(float now, int step)
        {
            BoughtAt = now;
            BoughtStep = step;
            BoughtCount = Game.Progress;
            if (Plan.Closes(Game.Progress))
            {
                ChapterAt = now + Event.Seconds(step);
                StageBefore = StageAt;
                StageAt = ChapterAt + ProgressMotion.Seconds;
            }

            if (Game.Finished)
            {
                FinaleAt = now;
                ChestAt = Never;
                OpenAt = Never;
                CollectedAt = Never;
                ShownFrame = -1;
                ShownFrameAt = Never;
            }
        }

        /// <summary>The page opened from its bubble at <paramref name="now"/> (the event's own first-entry show, <see cref="MakeoverEvent.Entered"/>).</summary>
        public void Entered(float now) => Event.Entered(this, now);

        /// <summary>
        /// Sets the event's mark <paramref name="flag"/> (<see cref="MakeoverGame.SetFlag"/>, e.g. Earth Day's sketch shown on the first
        /// entry) and writes it; false when it was set already.
        /// </summary>
        public bool Mark(string flag)
        {
            if (!Game.SetFlag(flag))
            {
                return false;
            }

            Save();
            return true;
        }

        /// <summary>The event's currency given (a win's, or the prototype's test tap).</summary>
        public void AddCurrency(int count)
        {
            Game.AddCurrency(count);
            Save();
        }

        /// <summary>The prototype's start over once the event is completed: the empty scene again in the event's next run.</summary>
        public void Restart(float now)
        {
            if (!Game.Restart())
            {
                return;
            }

            Reset(now);
            Save();
        }

        /// <summary>
        /// The playtest's own jump (the preview's frames): the scene at <paramref name="progress"/> with <paramref name="currency"/>,
        /// shown at once; a done scene with its chest <paramref name="finale"/> (completed unless said).
        /// </summary>
        public void Set(int progress, int currency, float now, MakeoverFinale finale = MakeoverFinale.Completed, string? avatar = null)
        {
            var next = new MakeoverGame(Plan, progress, currency, Game.Run, finale, null, avatar);
            next.KeepFlags(Game);
            Game = next;
            Reset(now);
            Save();
        }

        private void Reset(float now)
        {
            ForgetSketch();
            TipChest = -1;
            BoughtAt = -1f;
            BoughtStep = -1;
            BoughtCount = -1;
            SpentAt = -1f;
            Spent = 0;
            ShortAt = -1f;
            ChapterAt = -1f;
            StageAt = now - 10f;
            StageBefore = now - 10f;
            Fill = new ProgressMotion();
            FinaleAt = Never;
            ChestAt = Never;
            Ended = false;
            OpenAt = Never;
            CollectedAt = Never;
            FailedAt = Never;
            WatchAt = Never;
            WatchEndAt = Never;
            ShownFrame = -1;
            ShownFrameAt = Never;
            _clearedAt.Clear();
            Event.Reset(this, now);
        }

        /// <summary>The preview's broken disk: every write fails while it is on.</summary>
        public bool FailWrites { get; set; }

        /// <summary>Writes the state (whole, then swapped in); false when it could not be written.</summary>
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
                string path = Path.Combine(_folder, Event.FileName), part = path + ".part";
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

                // Swapped in with the last state kept beside it (read back when the main file is lost).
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
    }
}
