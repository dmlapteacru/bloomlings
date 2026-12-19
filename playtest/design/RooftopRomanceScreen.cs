using System;
using System.Collections.Generic;
using System.IO;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>What Rooftop Romance's page shows now (<see cref="RooftopRomanceSession.Stage"/>).</summary>
    public enum RooftopStage
    {
        /// <summary>The terrace: building it, or done with Watch Again.</summary>
        Terrace,

        /// <summary>The finale's first five seconds: the piece placed, the bar filled, the interface fading, the zoom, the black.</summary>
        Sequence,

        /// <summary>The finale's video with its sound.</summary>
        Video,

        /// <summary>The grand chest over the blurred last frame: closed, opening, or open with its rewards and Collect.</summary>
        Chest,

        /// <summary>After Collect: the chest screen fading back to the done terrace.</summary>
        Back,

        /// <summary>Watch Again: the black, the video, then back to the terrace.</summary>
        Watch,
    }

    /// <summary>
    /// Rooftop Romance's game (<see cref="RooftopRomanceGame"/>) with what its page needs beside it: when the last step was bought
    /// (its objects appear from then, and the purchase waits until they have), when a tap found too few hearts, when a chapter's
    /// chest opened, the bar's fill in motion, and the finale's moments (the owner's Makeover_Finale.md: the sequence from the last
    /// purchase, the video, the chest's coming on, its opening, Collect, Watch Again). The state is kept in the app's data folder
    /// (<c>rooftop-romance.txt</c>; the owner's README: "keep an integer progress from 0 to 19; on loading show it at once, do not
    /// play the sequence again"), a purchase counting only once it is written; a restart before the chest opened finds it closed,
    /// after it the rewards with Collect.
    /// </summary>
    public sealed class RooftopRomanceSession
    {
        private const string FileName = "rooftop-romance.txt";

        /// <summary>The finale video's sound (<c>playtest/audio/rooftop-finale.m4a</c>).</summary>
        public const string TrackName = "rooftop-finale";

        private readonly string? _folder;

        public RooftopRomanceSession(string? folder)
        {
            _folder = folder;
            string[]? lines = folder == null ? null : Read(Path.Combine(folder, FileName)) ?? Read(Path.Combine(folder, FileName + ".bak"));
            Game = RooftopRomanceGame.Parse(lines);
        }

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

        public RooftopRomanceGame Game { get; private set; }

        /// <summary>
        /// The bar's checkpoints: a chapter's chest each, the grand chest at the end, one chapter's chest in view at a time (the
        /// owner's word of 2026-12-18: the bar is shorter beside the hearts' plaque, so "one in view; when it opens it moves
        /// left"), an opened one sliding out past the bar's start and the next coming in (<see cref="RooftopRomanceLook.ChestsInView"/>).
        /// </summary>
        public CheckpointTrack Track { get; } = RooftopRomanceLook.Track();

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

        /// <summary>The bar's fill in motion (<see cref="ProgressMotion"/>).</summary>
        public ProgressMotion Fill { get; private set; } = new ProgressMotion();

        /// <summary>When the last step was bought (−1 none since the page came: the scene shows as it is), and which.</summary>
        public float BoughtAt { get; private set; } = -1f;

        public int BoughtStep { get; private set; } = -1;

        /// <summary>When a tap found too few hearts (−1 never), and when the last chapter's chest opened (−1 none).</summary>
        public float ShortAt { get; set; } = -1f;

        public float ChapterAt { get; private set; } = -1f;

        /// <summary>The piece whose tap found too few hearts (its hand shakes).</summary>
        public int ShortStep { get; private set; } = -1;

        /// <summary>When the chapter on came on (its checkpoint's scroll waits from here), and when the one before it did.</summary>
        public float StageAt { get; private set; } = -10f;

        public float StageBefore { get; private set; } = -10f;

        /// <summary>
        /// When the window's scroll for the chests reached at <paramref name="now"/> began: while a chapter's last piece is still
        /// appearing the bar shows the chapter before it, whose scroll began at <see cref="StageBefore"/> (else the window would
        /// jump back for that moment).
        /// </summary>
        public float StageFor(float now) => Busy(now) && RooftopPlan.Closes(BoughtCount) ? StageBefore : StageAt;

        /// <summary>How many pieces were built with the last purchase (its chapter's chest opens when that count closes one).</summary>
        public int BoughtCount { get; private set; } = -1;

        /// <summary>The seconds since step <paramref name="step"/> was bought at <paramref name="now"/>, or −1 when it was not just bought.</summary>
        public float Since(int step, float now) => BoughtStep == step && BoughtAt >= 0f ? now - BoughtAt : -1f;

        /// <summary>Whether the purchase waits: the last step's objects are still appearing.</summary>
        public bool Busy(float now) => BoughtStep >= 0 && RooftopRomanceLook.Busy(BoughtStep, now - BoughtAt);

        // ---- The finale ----------------------------------------------------------------------------------------------------

        /// <summary>No such moment (the finale's times may be negative: a chest found waiting is dated back to its part's start).</summary>
        public const float Never = float.MinValue;

        /// <summary>When the live finale began: the last step bought on this page (−1 when the page opened on a done terrace).</summary>
        public float FinaleAt { get; private set; } = Never;

        /// <summary>When the chest's part began: the video's end, its Skip, a missing video, or the page opened on a waiting chest.</summary>
        public float ChestAt { get; private set; } = Never;

        /// <summary>Whether the chest's part began from the video's natural end (its last frame then held) rather than the still.</summary>
        public bool Ended { get; private set; }

        /// <summary>When the chest was tapped open (−1 before; long ago when the page opened on an open chest).</summary>
        public float OpenAt { get; private set; } = Never;

        /// <summary>When Collect credited the chest (the chest screen fades back to the terrace from then).</summary>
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

        /// <summary>The reward's ledger checked against the terrace's record once, as both were loaded (never after a write that failed in this run).</summary>
        private bool _reconciled;

        // The page's time at the last tick (a pick's failed write is dated with it).
        private float _clock;

        /// <summary>The preview's switch for a missing video (the still with the heroes in its place).</summary>
        public bool VideoMissing { get; set; }

        /// <summary>The seconds into the live finale (−1 when none plays).</summary>
        public float FinaleTime(float now) => FinaleAt > Never ? now - FinaleAt : -1f;

        /// <summary>What the page shows at <paramref name="now"/>.</summary>
        public RooftopStage Stage(float now)
        {
            if (WatchAt > Never)
            {
                return RooftopStage.Watch;
            }

            switch (Game.Finale)
            {
                case RooftopFinale.Closed:
                case RooftopFinale.Opened:
                    if (ChestAt == Never && FinaleAt > Never)
                    {
                        return now - FinaleAt < RooftopFinaleLook.VideoStart ? RooftopStage.Sequence : RooftopStage.Video;
                    }

                    return RooftopStage.Chest;
                case RooftopFinale.Completed:
                    return CollectedAt > Never && now - CollectedAt < RooftopFinaleLook.BackSeconds ? RooftopStage.Back : RooftopStage.Terrace;
                default:
                    return RooftopStage.Terrace;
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

                clock = now - WatchAt - RooftopFinaleLook.WatchVideo;
            }
            else if (Stage(now) == RooftopStage.Video)
            {
                clock = now - FinaleAt - RooftopFinaleLook.VideoStart;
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
                if (rewards.Credited(RooftopRomanceGame.RewardKey(playerId)) && Game.CompleteCredited())
                {
                    Save();
                }
            }

            if ((Game.Finale == RooftopFinale.Closed || Game.Finale == RooftopFinale.Opened) && FinaleAt == Never && ChestAt == Never)
            {
                ChestAt = now - RooftopFinaleLook.EnterAt;
                Ended = false;
                if (Game.Finale == RooftopFinale.Opened)
                {
                    ChestAt = now - RooftopFinaleLook.ReadyAt;
                    OpenAt = now - RooftopFinaleLook.CollectAt(RooftopFinaleLook.Count(Game.Chest ?? RooftopPlan.Grand));
                }
            }

            // A video that shows no frame, or no new one, for a while counts as broken (the still then).
            bool stuck = ShownFrameAt > Never && now - ShownFrameAt > StuckSeconds && ShownFrame < RooftopScene.FinaleFrames - 1;
            if (Stage(now) == RooftopStage.Video)
            {
                float t = VideoTime(now, sound);
                if (!video || (stuck && t > StuckSeconds))
                {
                    ChestAt = now;
                    Ended = false;
                }
                else if (t >= RooftopFinaleLook.VideoSeconds)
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
                    else if (t >= RooftopFinaleLook.VideoSeconds)
                    {
                        WatchEndAt = now;
                    }
                }
                else if (now - WatchEndAt >= RooftopFinaleLook.BackSeconds)
                {
                    WatchAt = Never;
                    WatchEndAt = Never;
                }
            }

            float vt = VideoTime(now);
            bool playing = video && vt >= 0f && vt < RooftopFinaleLook.VideoSeconds;
            if (playing != TrackOn)
            {
                TrackOn = playing;
                sound.Track(playing ? TrackName : null);
            }
        }

        /// <summary>Skip (after 2 s of the video): the live finale's chest over the still with the heroes, or Watch Again's way back.</summary>
        public void Skip(float now, ISoundOut sound)
        {
            if (WatchAt > Never && WatchEndAt == Never)
            {
                WatchEndAt = now;
            }
            else if (Stage(now) == RooftopStage.Video)
            {
                ChestAt = now;
                Ended = false;
            }

            StopTrack(sound);
        }

        /// <summary>The page closed or the app went to the background: the video's sound stops and the video counts as skipped.</summary>
        public void Leave(float now, ISoundOut sound)
        {
            if (Stage(now) == RooftopStage.Sequence)
            {
                // Left before the video: the finale counts as skipped (the chest over the still on return).
                ChestAt = now;
                Ended = false;
            }
            else if (TrackOn || Stage(now) == RooftopStage.Video || (WatchAt > Never && WatchEndAt == Never))
            {
                Skip(now, sound);
            }

            StopTrack(sound);
        }

        /// <summary>
        /// The system back while the page is open: during the finale's first five seconds nothing (they play by themselves, the
        /// owner's), during a video Skip once it shows; else the page closes (false).
        /// </summary>
        public bool Back(float now, ISoundOut sound)
        {
            RooftopStage stage = Stage(now);
            if (stage == RooftopStage.Sequence)
            {
                return true;
            }

            if (stage == RooftopStage.Video || (stage == RooftopStage.Watch && WatchEndAt == Never))
            {
                if (VideoTime(now) >= RooftopFinaleLook.SkipAfter)
                {
                    Skip(now, sound);
                }

                return true;
            }

            return false;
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
            if (Stage(now) != RooftopStage.Chest || now - ChestAt < RooftopFinaleLook.ReadyAt || !Game.Open())
            {
                return false;
            }

            if (!Save())
            {
                Game = RooftopRomanceGame.Parse(before);
                FailedAt = now;
                return false;
            }

            OpenAt = now;
            return true;
        }

        /// <summary>Whether Collect shows at <paramref name="now"/>: the chest open, its rewards out.</summary>
        public bool CollectShown(float now) =>
            Game.Finale == RooftopFinale.Opened && OpenAt > Never && now - OpenAt >= RooftopFinaleLook.CollectAt(RooftopFinaleLook.Count(Game.Chest ?? RooftopPlan.Grand));

        /// <summary>A tap on an avatar of the open chest: picked (another tap picks the other until Collect) and written.</summary>
        public bool Pick(int index)
        {
            RooftopChest? chest = Game.Chest;
            string[] before = Game.Format();
            if (chest == null || index < 0 || index >= chest.Avatars.Count || !Game.ChooseAvatar(chest.Avatars[index]))
            {
                return false;
            }

            if (!Save())
            {
                Game = RooftopRomanceGame.Parse(before);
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
            RooftopChest? chest = Game.Chest;
            if (!Game.CanCollect || chest == null || !CollectShown(now))
            {
                return null;
            }

            EventCredit credit;
            try
            {
                credit = rewards.Credit(RooftopRomanceGame.RewardKey(playerId), RooftopPlan.GrandReward, chest.Coins, chest.Boosters, Game.Avatar);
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

        /// <summary>Watch Again on the done terrace: the black, the video with its sound, then back to the terrace without the chest.</summary>
        public void Watch(float now)
        {
            if (Game.Finale == RooftopFinale.Completed && Stage(now) == RooftopStage.Terrace)
            {
                WatchAt = now;
                WatchEndAt = Never;
                ShownFrame = -1;
                ShownFrameAt = Never;
            }
        }

        /// <summary>A tap building the first piece that can be built (the preview's frames and the motion video).</summary>
        public RooftopBuy Buy(float now) => Buy(now, Game.Next);

        /// <summary>
        /// A tap on piece <paramref name="step"/>'s hand: built (unless the last piece is still appearing), or too few hearts noted. A
        /// purchase counts only once it is written (the owner's "only after a successful save start the finale"); the last one starts
        /// the finale.
        /// </summary>
        public RooftopBuy Buy(float now, int step)
        {
            if (Busy(now))
            {
                return RooftopBuy.Done;
            }

            string[] before = Game.Format();
            RooftopBuy result = Game.Buy(step);
            if (result == RooftopBuy.Bought)
            {
                if (!Save())
                {
                    Game = RooftopRomanceGame.Parse(before);
                    return RooftopBuy.Done;
                }

                BoughtAt = now;
                BoughtStep = step;
                BoughtCount = Game.Progress;
                if (RooftopPlan.Closes(Game.Progress))
                {
                    ChapterAt = now + RooftopRomanceLook.Seconds(step);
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
            else if (result == RooftopBuy.Short)
            {
                ShortAt = now;
                ShortStep = step;
            }

            return result;
        }

        /// <summary>Hearts given (a win's, or the prototype's test tap).</summary>
        public void AddHearts(int count)
        {
            Game.AddHearts(count);
            Save();
        }

        /// <summary>The prototype's start over once the event is completed: the empty terrace again in the event's next run.</summary>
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
        /// The playtest's own jump (the preview's frames): the terrace at <paramref name="progress"/> with <paramref name="hearts"/>,
        /// shown at once; a done terrace with its chest <paramref name="finale"/> (completed unless said).
        /// </summary>
        public void Set(int progress, int hearts, float now, RooftopFinale finale = RooftopFinale.Completed, string? avatar = null)
        {
            Game = new RooftopRomanceGame(progress, hearts, Game.Run, finale, null, avatar);
            Reset(now);
            Save();
        }

        private void Reset(float now)
        {
            TipChest = -1;
            BoughtAt = -1f;
            BoughtStep = -1;
            BoughtCount = -1;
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

    /// <summary>
    /// Rooftop Romance (the owner's Rooftop_Romance_Full.zip of 2026-12-18, "a terrace for 14 February ready to assemble", and his
    /// README; the plan's Bloom Makeover, catalogue game 23): the owner's terrace scaled as a whole across the screen (the kit's
    /// <see cref="RooftopRomanceLook"/>), each of its layers in z order with its baked contact shadow, shown by the owner's rule;
    /// over its sky the header (info, the logo, close), the chests' bar and the hearts' plaque, the time left; where the next piece
    /// goes the pointing hand with its price. A purchase brings its objects in the owner's way (0.48 s, 0.80 → 1.04 → 1.00 about the
    /// foot, from 16 px up; the linen fading in over the table, which goes after; the night fading in over the day in 0.95 s under
    /// every object) and the hand waits until they have; the next step's objects stand faint in their places, breathing (the plan's
    /// sketch of the scene to come). Each chapter's last step opens its chest on the bar. The last step plays the finale (the
    /// owner's Makeover_Finale.md and his video, the kit's <see cref="RooftopFinaleLook"/>): the bar filling with a gold glint and
    /// the grand chest's pulse, the interface fading as the scene zooms in, the black, the video with its sound and Skip, then the
    /// grand chest over the blurred last frame, opened by a tap, its rewards (the avatars to pick last) and Collect, which credits
    /// them once; the done terrace then keeps back and Watch Again.
    /// </summary>
    public static class RooftopRomanceScreen
    {
        /// <summary>A layer's picture by the painter's name (the Decor folder).</summary>
        public static string Picture(string picture) => PainterBase.DecorPrefix + OwnerPictures.RooftopFile(picture);

        public static readonly string Day = Picture(OwnerPictures.RooftopDay);

        public static readonly string Night = Picture(OwnerPictures.RooftopNight);

        /// <summary>The finale's still with the heroes (the video's last frame) and its blurred copy, by the painter's names.</summary>
        public static readonly string Still = Picture(OwnerPictures.RooftopFinaleStill);

        public static readonly string Blurred = Picture(OwnerPictures.RooftopFinaleBlur);

        /// <summary>A video frame by the painter's name (drawn as the heroes' takes, decoded on demand).</summary>
        public static string FramePicture(int index) => PainterBase.HeroMotionPrefix + RooftopFinaleLook.FrameName(index);

        /// <summary>The page's regions.</summary>
        public static RooftopRegions Regions(IPainter p) =>
            RooftopRomanceLook.Page(new Box(0f, 0f, p.Width, p.Height), ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));

        /// <summary>The finale's chest screen on this page for <paramref name="chest"/>.</summary>
        public static RooftopFinaleRegions FinaleRegions(IPainter p, RooftopChest chest) =>
            RooftopFinaleLook.Layout(new Box(0f, 0f, p.Width, p.Height), ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f),
                RooftopFinaleLook.Rewards(chest).Count, chest.Avatars.Count);

        /// <summary>Whether this build carries the finale's video (else the still with the heroes stands in).</summary>
        public static bool VideoReady(IPainter p, RooftopRomanceSession s) => !s.VideoMissing && p.HasSprite(FramePicture(0));

        public static void Draw(IPainter p, DesignApp app, float since)
        {
            RooftopRomanceSession s = app.Rooftop;
            float now = app.Now;
            s.Tick(now, VideoReady(p, s), app.Sound, app.Meta.Events, app.Meta.Save.LocalPlayerId);
            p.Mark("ui.minigame.rooftop");
            RooftopRegions r = Regions(p);
            p.Hit(r.Screen, () => { });
            RooftopStage stage = s.Stage(now);
            switch (stage)
            {
                case RooftopStage.Video:
                    Video(p, r, s, s.VideoTime(now, app.Sound), now);
                    Skip(p, app, s, s.VideoTime(now, app.Sound));
                    return;
                case RooftopStage.Chest:
                    ChestScreen(p, app, r, s, now);
                    return;
                case RooftopStage.Watch:
                    WatchScreen(p, app, r, s, now);
                    return;
            }

            // The terrace, the finale's first five seconds over it, or the chest screen fading off it after Collect.
            float t = stage == RooftopStage.Sequence ? s.FinaleTime(now) : -1f;
            bool live = t < 0f;
            float ui = live ? 1f : RooftopFinaleLook.UiAlpha(t);
            float zoom = live ? 1f : RooftopFinaleLook.ZoomAt(t);
            if (zoom != 1f)
            {
                p.PushTransform(0f, 0f, zoom, r.Scene.CenterX, r.Scene.CenterY);
            }

            Scene(p, r, s, now);
            if (zoom != 1f)
            {
                p.PopTransform();
            }

            if (ui > 0.001f)
            {
                if (ui < 1f)
                {
                    p.PushAlpha(ui);
                }

                Header(p, app, r, live);
                Progress(p, app, r, s, now, t);
                OfferCards.Timer(p, r.Timer, OfferCatalog.TimeLeft(HeartWeekLook.EndsAt(app.LocalNow) - app.LocalNow), prefix: false);
                HeartsPlaque(p, app, r, s, now, live);
                if (live)
                {
                    Marker(p, app, r, s, now);
                    Caption(p, r, s, now);
                    Again(p, app, r, s, now);
                }

                if (ui < 1f)
                {
                    p.PopAlpha();
                }
            }

            if (!live)
            {
                Black(p, r, s, t, now);
            }

            if (stage == RooftopStage.Back)
            {
                // The chest screen fading off the done terrace.
                p.PushAlpha(1f - Math.Max(0f, Math.Min(1f, (now - s.CollectedAt) / RooftopFinaleLook.BackSeconds)));
                ChestScreen(p, app, r, s, now, fading: true);
                p.PopAlpha();
                return;
            }

            if (live && s.TipChest >= 0)
            {
                Tip(p, r, s, now);
            }

            _ = since;
        }

        // ---- The finale ----------------------------------------------------------------------------------------------------

        /// <summary>
        /// The finale's black (the owner's: "fade the screen out in 0.4 s, hold 0.2 s, show the first frame in 0.4 s"): over the
        /// faded page, then over the video's first frame (the still with the heroes when the video is missing).
        /// </summary>
        private static void Black(IPainter p, RooftopRegions r, RooftopRomanceSession s, float t, float now)
        {
            float black = RooftopFinaleLook.Black(t);
            if (t >= RooftopFinaleLook.FillEnd)
            {
                // The first frames and the still asked for ahead, so the video starts without waiting.
                Ahead(p, -1);
            }

            if (RooftopFinaleLook.VideoUp(t))
            {
                Video(p, r, s, 0f, now);
            }

            if (black > 0f)
            {
                p.Mark("ui.minigame.rooftop.finale");
                p.FillRect(r.Screen, C.RooftopFinaleBlack.WithAlpha(black));
            }
        }

        /// <summary>
        /// The video's frame due <paramref name="videoTime"/> seconds in, covering the screen (its aspect is the scene's): the last
        /// one drawn while it decodes (the still with the heroes until the first one is ready), the next ones asked for ahead
        /// without holding the page; the still when the video is missing.
        /// </summary>
        private static void Video(IPainter p, RooftopRegions r, RooftopRomanceSession s, float videoTime, float now)
        {
            p.Mark("ui.minigame.rooftop.finale");
            p.FillRect(r.Screen, C.RooftopFinaleBlack);
            if (!VideoReady(p, s))
            {
                Cover(p, r, Still);
                return;
            }

            int frame = RooftopFinaleLook.Frame(videoTime);
            if (frame != s.ShownFrame && !Ready(p, FramePicture(frame)))
            {
                if (s.ShownFrame < 0)
                {
                    s.Waiting(now);
                    Cover(p, r, Still);
                    Ahead(p, frame - 1);
                    return;
                }

                frame = s.ShownFrame;
            }

            s.Shown(frame, now);
            Cover(p, r, FramePicture(frame));
            Ahead(p, frame);
        }

        /// <summary>Whether a picture is decoded, asked for without holding the page when it is not.</summary>
        private static bool Ready(IPainter p, string picture)
        {
            bool ready = true;
            Transient(p, () => ready = p.SpriteSize(picture) != null);
            return ready;
        }

        /// <summary>The video's frames after <paramref name="frame"/> and the chest's pictures asked for ahead, without holding the page.</summary>
        private static void Ahead(IPainter p, int frame)
        {
            Transient(p, () =>
            {
                for (int ahead = 1; ahead <= FramesAhead && frame + ahead < RooftopScene.FinaleFrames; ahead++)
                {
                    p.SpriteSize(FramePicture(frame + ahead));
                }

                p.SpriteSize(Still);
                p.SpriteSize(Blurred);
            });
        }

        /// <summary>The video frames asked for ahead of the one shown.</summary>
        private const int FramesAhead = 8;

        private static void Transient(IPainter p, Action draw)
        {
            if (p is ITransientPictures transient)
            {
                transient.Transient(draw);
            }
            else
            {
                draw();
            }
        }

        /// <summary>A picture covering the screen about its middle (the video's frames, the still and its blur).</summary>
        private static void Cover(IPainter p, RooftopRegions r, string picture)
        {
            if (p.SpriteSize(picture) is (int Width, int Height) size && size.Width > 0)
            {
                p.Sprite(picture, RooftopFinaleLook.Cover(r.Screen, size.Width, size.Height));
            }
        }

        /// <summary>The video's Skip, at the top right after its first 2 s (the owner's): a dark pill with "Skip".</summary>
        private static void Skip(IPainter p, DesignApp app, RooftopRomanceSession s, float videoTime)
        {
            if (videoTime < RooftopFinaleLook.SkipAfter)
            {
                return;
            }

            float pop = Kit.Pop(videoTime - RooftopFinaleLook.SkipAfter);
            Box box = SkipBox(p, s);
            p.Mark("ui.minigame.rooftop.skip");
            p.PushTransform(0f, 0f, pop, box.CenterX, box.CenterY);
            p.Picture("ui.minigame.rooftop.skip", box, (w, h) => UiRaster.HeaderPill(w, h, C.HeaderPill.WithAlpha(0.78f)));
            p.Mark("font.shop");
            var letters = new TextLook(C.TextOnColor, C.CreamFace, C.HeaderPill.Darken(0.55f), 0.06f, 0.02f, 0.12f);
            p.Text(PlaytestText.T("minigame.rooftop.skip"), box.CenterX, box.CenterY, NavigationSkin.Balance, letters.FillTop, box.Width * 0.8f,
                box.Height * 0.5f / p.U(NavigationSkin.Balance.Size), letters);
            p.PopTransform();
            p.Hit(Kit.Touch(p, box), () =>
            {
                s.Skip(app.Now, app.Sound);
                app.Sound.Play(SoundCue.Click);
            });
        }

        /// <summary>Skip's box on this page (the preview's taps).</summary>
        internal static Box SkipBox(IPainter p, RooftopRomanceSession s) => FinaleRegions(p, s.Game.Chest ?? RooftopPlan.Grand).Skip;

        /// <summary>
        /// The grand chest's screen (the owner's: "hold the last frame 0.5 s; on a skip or a video error the still with the heroes;
        /// blur the background and darken it by 60 %; in 1 s the closed chest in the middle, gold rays and Event Complete!; Tap to
        /// Open, waiting for a tap anywhere; on the tap shake and open the chest in 1.5–2 s; the rewards 0.2 s apart, the most
        /// valuable last; then Collect"). The avatars are the last reward: a tap picks one (the other on a second tap), and Collect
        /// takes the chest once one is picked.
        /// </summary>
        private static void ChestScreen(IPainter p, DesignApp app, RooftopRegions r, RooftopRomanceSession s, float now, bool fading = false)
        {
            RooftopChest chest = s.Game.Chest ?? RooftopPlan.Grand;
            RooftopFinaleRegions f = FinaleRegions(p, chest);
            float c = now - s.ChestAt;
            p.Mark("ui.minigame.rooftop.finale");

            // The background: the video's last frame held (or the still), then its blurred copy and the dark coming in.
            p.FillRect(r.Screen, C.RooftopFinaleBlack);
            if (s.Ended && VideoReady(p, s) && Ready(p, FramePicture(RooftopScene.FinaleFrames - 1)))
            {
                Cover(p, r, FramePicture(RooftopScene.FinaleFrames - 1));
            }
            else
            {
                Cover(p, r, Still);
            }

            float blur = RooftopFinaleLook.Blur(c);
            if (blur > 0f)
            {
                p.PushAlpha(blur);
                Cover(p, r, Blurred);
                p.PopAlpha();
                p.FillRect(r.Screen, C.RooftopFinaleBlack.WithAlpha(RooftopFinaleLook.Darken * blur));
            }

            (float enter, float shown) = RooftopFinaleLook.Enter(c);
            if (shown <= 0f)
            {
                return;
            }

            bool opened = s.Game.Finale != RooftopFinale.Closed && s.OpenAt > RooftopRomanceSession.Never;
            float o = opened ? now - s.OpenAt : -1f;

            // The rays and the chest (shaking, then bursting into light), the title over them.
            p.PushAlpha(shown);
            float raysAlpha = opened ? Math.Max(0.35f, 1f - (o / 2f)) : 1f;
            p.PushAlpha(raysAlpha);
            GoldRays(p, f.Chest.CenterX, f.Chest.CenterY, f.RaysRadius * enter, now);
            p.PopAlpha();
            (float burstScale, float burstAlpha, float flash) = opened ? RooftopFinaleLook.Burst(o) : (1f, 1f, 0f);
            if (burstAlpha > 0.01f)
            {
                float tilt = opened ? RooftopFinaleLook.Shake(o) : 0f;
                float breath = opened || c < RooftopFinaleLook.ReadyAt ? 1f : 1f + (0.03f * (float)Math.Sin((c - RooftopFinaleLook.ReadyAt) * Math.PI * 2 / 1.4));
                p.PushAlpha(burstAlpha);
                p.PushTransform(0f, 0f, enter * burstScale * breath, f.Chest.CenterX, f.Chest.CenterY);
                p.PushRotate(tilt, f.Chest.CenterX, f.Chest.Bottom);
                Chest(p, f.Chest, grand: true);
                p.PopTransform();
                p.PopTransform();
                p.PopAlpha();
            }

            if (flash > 0f)
            {
                p.FillCircle(f.Chest.CenterX, f.Chest.CenterY, f.Chest.Width * (0.35f + (0.6f * flash)), C.RayLight.WithAlpha(0.85f * flash));
                p.FillCircle(f.Chest.CenterX, f.Chest.CenterY, f.Chest.Width * (0.18f + (0.3f * flash)), Rgba.White.WithAlpha(0.9f * flash));
            }

            Title(p, f.Title, enter);
            p.PopAlpha();

            if (!opened)
            {
                if (c >= RooftopFinaleLook.ReadyAt)
                {
                    float pulse = 1f + (0.05f * (float)Math.Sin((c - RooftopFinaleLook.ReadyAt) * Math.PI * 2 / 1.2));
                    p.Mark("font.shop");
                    p.PushTransform(0f, 0f, Kit.Pop(c - RooftopFinaleLook.ReadyAt) * pulse, f.Hint.CenterX, f.Hint.CenterY);
                    p.Text(PlaytestText.T("minigame.rooftop.tap_open"), f.Hint.CenterX, f.Hint.CenterY, NavigationSkin.Balance, C.TextOnColor,
                        f.Hint.Width, f.Hint.Height * 0.62f / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
                    p.PopTransform();
                    if (!fading)
                    {
                        p.Hit(r.Screen, () =>
                        {
                            if (s.OpenChest(app.Now))
                            {
                                app.Sound.Play(SoundCue.Win);
                            }
                        });
                    }
                }

                return;
            }

            Rewards(p, app, f, s, chest, o, fading);
        }

        /// <summary>
        /// The gold rays behind the chest (the owner's "gold rays"): a warm gold glow and twelve slowly turning wedges of gold, every
        /// other one shorter, fading toward their ends.
        /// </summary>
        private static void GoldRays(IPainter p, float cx, float cy, float radius, float seconds)
        {
            p.Mark("ui.minigame.rooftop.finale");
            for (int k = 6; k >= 0; k--)
            {
                p.FillCircle(cx, cy, radius * (0.12f + (0.09f * k)), C.OfferLogoGold.WithAlpha(0.06f));
            }

            double turn = seconds * 0.06 * 2.0 * Math.PI;
            var wedge = new float[6];
            for (int i = 0; i < 12; i++)
            {
                double a = turn + (i * Math.PI / 6.0);
                float reach = radius * (i % 2 == 0 ? 1f : 0.74f), half = i % 2 == 0 ? 0.11f : 0.08f;
                for (int band = 0; band < 3; band++)
                {
                    // Each wedge in three nested bands, brighter toward the middle, so it fades toward its end.
                    float r = reach * (1f - (band * 0.28f)), w = half * (1f - (band * 0.3f));
                    wedge[0] = cx;
                    wedge[1] = cy;
                    wedge[2] = cx + (r * (float)Math.Cos(a - w));
                    wedge[3] = cy + (r * (float)Math.Sin(a - w));
                    wedge[4] = cx + (r * (float)Math.Cos(a + w));
                    wedge[5] = cy + (r * (float)Math.Sin(a + w));
                    p.FillPolygon(wedge, 3, (band == 2 ? C.OfferLogoGoldTop : C.OfferLogoGold).WithAlpha(0.16f + (band * 0.08f)));
                }
            }
        }

        /// <summary>"Event Complete!" over the chest: the logo's letters, gold, popping in with it.</summary>
        private static void Title(IPainter p, Box box, float scale)
        {
            p.Mark("font.shop");
            var gold = new TextLook(C.OfferLogoGoldTop, C.OfferLogoGold, C.RooftopLogoOutline, 0.11f, 0.07f, 0.3f);
            TypeStyle style = NavigationSkin.Title;
            p.PushTransform(0f, 0f, Math.Max(0f, scale), box.CenterX, box.CenterY);
            p.Text(PlaytestText.T("minigame.rooftop.complete"), box.CenterX, box.CenterY, style, gold.FillTop, box.Width, box.Height * 0.62f / p.U(style.Size), gold);
            p.PopTransform();
        }

        /// <summary>
        /// The open chest's rewards coming out 0.2 s apart from where it burst, the most valuable last: each booster's charges and
        /// the coins (big icons, their counts over their feet), then the line asking for an avatar over the two avatars with their
        /// names (a tap picks one in a green ring with the check), then Collect (faded until an avatar is picked).
        /// </summary>
        private static void Rewards(IPainter p, DesignApp app, RooftopFinaleRegions f, RooftopRomanceSession s, RooftopChest chest, float o, bool fading)
        {
            IReadOnlyList<HeartWeekPrize> rewards = RooftopFinaleLook.Rewards(chest);
            TextLook count = NavigationSkin.TitleLetters;
            p.Mark("ui.minigame.rooftop.reward");
            for (int i = 0; i < rewards.Count; i++)
            {
                float k = RooftopFinaleLook.RewardIn(i, o);
                if (k <= 0f)
                {
                    continue;
                }

                Box home = f.Rewards[i];
                float x = f.Chest.CenterX + ((home.CenterX - f.Chest.CenterX) * RooftopRomanceLook.EaseOut(k));
                float y = f.Chest.CenterY + ((home.CenterY - f.Chest.CenterY) * RooftopRomanceLook.EaseOut(k));
                float scale = RooftopFinaleLook.RewardScale(k);
                p.PushTransform(x - home.CenterX, y - home.CenterY, scale, home.CenterX, home.CenterY);
                p.FillCircle(home.CenterX, home.CenterY, home.Width * 0.56f, C.RayLight.WithAlpha(0.22f));
                HeartWeekPrize prize = rewards[i];
                if (prize.Coins)
                {
                    Kit.Petal(p, home.Inset(home.Width * 0.1f));
                }
                else
                {
                    Kit.BoosterIcon(p, prize.Booster!, home);
                }

                Box c = f.Counts[i];
                string amount = prize.Coins ? NumberText.Group(prize.Amount) : PlaytestText.F("offer.times", prize.Amount);
                p.Text(amount, c.CenterX, c.CenterY, OfferLook.CountType, count.FillTop, c.Width, c.Height * 0.86f / p.U(OfferLook.CountType.Size), count);
                p.PopTransform();
            }

            if (chest.Avatars.Count > 0)
            {
                float k = RooftopFinaleLook.RewardIn(rewards.Count, o);
                if (k > 0f)
                {
                    p.Mark("ui.minigame.rooftop.choice");
                    p.PushAlpha(Math.Min(1f, k * 2f));
                    p.Mark("font.shop");
                    p.Text(PlaytestText.T("minigame.rooftop.pick"), f.Pick.CenterX, f.Pick.CenterY, NavigationSkin.Balance, C.TextOnColor, f.Pick.Width,
                        f.Pick.Height * 0.66f / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
                    p.PopAlpha();
                    for (int i = 0; i < f.Avatars.Length && i < chest.Avatars.Count; i++)
                    {
                        int index = i;
                        Bloomlings.Client.Meta.Profile.AvatarItem? avatar = Bloomlings.Client.Meta.Profile.AvatarCatalog.Get(chest.Avatars[i]);
                        if (avatar == null)
                        {
                            continue;
                        }

                        Box tile = f.Avatars[i];
                        bool picked = s.Game.Avatar == chest.Avatars[i];
                        float radius = tile.Width * 0.16f;
                        p.PushTransform(0f, 0f, RooftopFinaleLook.RewardScale(k), tile.CenterX, tile.CenterY);
                        if (picked)
                        {
                            p.FillRound(tile.Inset(-p.U(12f)), radius + p.U(12f), C.ButtonPrimary);
                        }

                        Kit.AvatarPicture(p, tile, avatar, ring: true, radius: radius);
                        if (picked)
                        {
                            float check = tile.Width * 0.26f;
                            Kit.CheckBadge(p, tile.Right - (check * 0.25f), tile.Top + (check * 0.25f), check);
                        }

                        p.Text(PlaytestText.T("minigame.rooftop.avatar." + avatar.Picture), f.Names[i].CenterX, f.Names[i].CenterY, NavigationSkin.Balance,
                            C.TextOnColor, f.Names[i].Width, f.Names[i].Height * 0.7f / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
                        p.PopTransform();
                        if (!fading && s.Game.Finale == RooftopFinale.Opened)
                        {
                            p.Hit(Kit.Touch(p, tile), () =>
                            {
                                if (s.Pick(index))
                                {
                                    app.Sound.Play(SoundCue.Click);
                                }
                            });
                        }
                    }
                }
            }

            if (!s.CollectShown(app.Now) && !fading)
            {
                return;
            }

            float since = o - RooftopFinaleLook.CollectAt(RooftopFinaleLook.Count(chest));
            p.PushTransform(0f, 0f, fading ? 1f : Kit.Pop(since), f.Collect.CenterX, f.Collect.CenterY);
            bool ready = s.Game.CanCollect && !fading;
            Kit.PrimaryButton(p, f.Collect, PlaytestText.T("minigame.rooftop.collect"), ready ? () =>
            {
                EventCredit? credit = s.Collect(app.Now, app.Meta.Events, app.Meta.Save.LocalPlayerId);
                app.Sound.Play(credit == EventCredit.Credited || credit == EventCredit.Already ? SoundCue.Win : SoundCue.Refused);
            } : (Action?)null);
            p.PopTransform();
            if (s.FailedAt > RooftopRomanceSession.Never && !fading && app.Now - s.FailedAt < 3f)
            {
                p.Mark("font.shop");
                Box note = f.Collect.Offset(0f, f.Collect.Height * 0.9f);
                p.Text(PlaytestText.T("minigame.rooftop.retry"), note.CenterX, note.CenterY, NavigationSkin.Balance, C.TextOnColor, note.Width * 1.6f,
                    note.Height * 0.36f / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
            }
        }

        /// <summary>
        /// Watch Again (the owner's: "watching again comes back to the terrace without the chest"): the black over the terrace, the
        /// video with its sound and Skip, then the video fading back to the done terrace.
        /// </summary>
        private static void WatchScreen(IPainter p, DesignApp app, RooftopRegions r, RooftopRomanceSession s, float now)
        {
            float w = now - s.WatchAt;
            if (s.WatchEndAt > RooftopRomanceSession.Never)
            {
                // Back: the done terrace with its interface (still) under the video's last frame shown, fading.
                Terrace(p, app, r, s, now);
                p.PushAlpha(1f - Math.Max(0f, Math.Min(1f, (now - s.WatchEndAt) / RooftopFinaleLook.BackSeconds)));
                Video(p, r, s, (Math.Max(0, s.ShownFrame) + 0.5f) / RooftopScene.FinaleFps, now);
                p.PopAlpha();
                return;
            }

            if (w < RooftopFinaleLook.BlackIn + RooftopFinaleLook.BlackHold)
            {
                Terrace(p, app, r, s, now);
                Ahead(p, -1);
            }
            else
            {
                Video(p, r, s, Math.Max(0f, s.VideoTime(now, app.Sound)), now);
            }

            float black = RooftopFinaleLook.WatchBlack(w);
            if (black > 0f)
            {
                p.FillRect(r.Screen, C.RooftopFinaleBlack.WithAlpha(black));
            }

            Skip(p, app, s, s.VideoTime(now, app.Sound));
        }

        /// <summary>The done terrace with its interface, nothing tapping (under Watch Again's black and its fade back).</summary>
        private static void Terrace(IPainter p, DesignApp app, RooftopRegions r, RooftopRomanceSession s, float now)
        {
            Scene(p, r, s, now);
            Header(p, app, r, interactive: false);
            Progress(p, app, r, s, now, interactive: false);
            OfferCards.Timer(p, r.Timer, OfferCatalog.TimeLeft(HeartWeekLook.EndsAt(app.LocalNow) - app.LocalNow), prefix: false);
            HeartsPlaque(p, app, r, s, now, interactive: false);
            Caption(p, r, s, now);
            Again(p, app, r, s, now, interactive: false);
        }

        // ---- The scene ---------------------------------------------------------------------------------------------------------

        /// <summary>
        /// The owner's terrace: its edges mirrored out beside it on a wider screen, the sky's top row carried up over the free
        /// height on a taller one, then every layer in z order as the progress shows it (the step just bought appearing), and the next step's objects
        /// faint in their places, breathing (the plan's sketch of the scene to come), while nothing appears and the terrace is not
        /// done (never the night, the whole sky).
        /// </summary>
        private static void Scene(IPainter p, RooftopRegions r, RooftopRomanceSession s, float now)
        {
            p.Mark("ui.minigame.rooftop.ground");
            p.FillRect(r.Screen, C.RooftopBackdrop);
            RooftopRomanceGame game = s.Game;
            float night = !game.IsBuilt(RooftopScene.NightStep) ? 0f : s.Since(RooftopScene.NightStep, now) is float t && t >= 0f ? RooftopRomanceLook.Fade(t, RooftopRomanceLook.NightSeconds) : 1f;
            if (r.Scene.Top > r.Screen.Top + 0.5f)
            {
                var band = new Box(r.Scene.Left, r.Screen.Top, r.Scene.Right, r.Scene.Top + 1f);
                TopRow(p, Day, band);
                if (night > 0f)
                {
                    p.PushAlpha(night);
                    TopRow(p, Night, band);
                    p.PopAlpha();
                }
            }

            if (r.Scene.Left > r.Screen.Left + 0.5f)
            {
                Sides(p, r, Day);
                if (night > 0f)
                {
                    p.PushAlpha(night);
                    Sides(p, r, Night);
                    p.PopAlpha();
                }

                p.FillRect(new Box(r.Screen.Left, r.Scene.Top, r.Scene.Left, r.Scene.Bottom), C.RooftopBackdrop.WithAlpha(0.35f));
                p.FillRect(new Box(r.Scene.Right, r.Scene.Top, r.Screen.Right, r.Scene.Bottom), C.RooftopBackdrop.WithAlpha(0.35f));
            }

            p.PushClip(r.Scene);
            int built = game.Built, bought = s.BoughtStep;
            float since = s.Since(bought, now);
            bool sketch = !game.Finished && !s.Busy(now);
            float faint = RooftopRomanceLook.Sketch(now);
            foreach (RooftopLayer l in RooftopScene.Layers)
            {
                if (!RooftopRomanceLook.Shown(l, built, bought, since))
                {
                    // The objects of every piece that can be built now faint in their places, breathing, in their own order.
                    if (sketch && game.CanBuild(l.Step) && !l.Background)
                    {
                        p.Mark("ui.minigame.rooftop.sketch");
                        Layer(p, r, l, faint, 1f, 0f, shadow: false);
                    }

                    continue;
                }

                if (l.Step == bought && since >= 0f)
                {
                    if (l.Background)
                    {
                        Layer(p, r, l, RooftopRomanceLook.Fade(since, RooftopRomanceLook.NightSeconds), 1f, 0f);
                    }
                    else if (bought == RooftopScene.LinenStep)
                    {
                        // The owner's Rooftop_Romance.html fades the linen in place over the table (as the night), with no
                        // grow: the two tables share their foot (his README), so the linen covers the table exactly.
                        Layer(p, r, l, RooftopRomanceLook.Fade(since, RooftopRomanceLook.AppearSeconds), 1f, 0f);
                    }
                    else
                    {
                        (float alpha, float scale, float up) = RooftopRomanceLook.Appear(since);
                        Layer(p, r, l, alpha, scale, up);
                    }
                }
                else
                {
                    Layer(p, r, l, 1f, 1f, 0f);
                }
            }

            p.PopClip();
        }

        /// <summary>
        /// The picture's edges mirrored out beside the scene on a wider screen (a tablet), so the terrace runs on past its sides
        /// (the band dimmed a little in the plum, outside the scene proper).
        /// </summary>
        private static void Sides(IPainter p, RooftopRegions r, string picture)
        {
            if (!(p.SpriteSize(picture) is (int Width, int Height) size) || size.Width <= 0)
            {
                return;
            }

            float band = r.Scene.Left - r.Screen.Left, k = band / r.Scale * size.Width / RooftopScene.Width;
            float cy = r.Scene.CenterY;
            p.PushSquash(-1f, 1f, r.Scene.Left, cy);
            p.SpritePart(picture, new Box(0f, 0f, k, size.Height), new Box(r.Scene.Left, r.Scene.Top, r.Scene.Left + band, r.Scene.Bottom));
            p.PopTransform();
            p.PushSquash(-1f, 1f, r.Scene.Right, cy);
            p.SpritePart(picture, new Box(size.Width - k, 0f, size.Width, size.Height), new Box(r.Scene.Right - band, r.Scene.Top, r.Scene.Right, r.Scene.Bottom));
            p.PopTransform();
        }

        /// <summary>The picture's top row stretched over <paramref name="band"/> (the sky above the scene on a taller screen).</summary>
        private static void TopRow(IPainter p, string picture, Box band)
        {
            if (p.SpriteSize(picture) is (int Width, int Height) size && size.Width > 0)
            {
                p.SpritePart(picture, new Box(0f, 0f, size.Width, 1f), band);
            }
        }

        /// <summary>
        /// One layer: its contact shadow, then its picture, stretched to its box (the owner's "no preserve aspect"), mirrored about
        /// its middle when flipped, faded, grown and lifted as it appears about its foot.
        /// </summary>
        private static void Layer(IPainter p, RooftopRegions r, RooftopLayer l, float alpha, float scale, float up, bool shadow = true)
        {
            string picture = Picture(l.Picture);
            if (!(p.SpriteSize(picture) is (int Width, int Height) size) || size.Width <= 0)
            {
                return;
            }

            p.Mark(l.Background ? "ui.minigame.rooftop.ground" : "ui.minigame.rooftop.layer");
            Box box = RooftopRomanceLook.Layer(r, l);
            bool moved = scale != 1f || up != 0f;
            if (alpha < 1f)
            {
                p.PushAlpha(alpha);
            }

            if (moved)
            {
                (float px, float py) = RooftopRomanceLook.Pivot(box);
                p.PushTransform(0f, -up * r.Scale, scale, px, py);
            }

            if (l.Flip)
            {
                p.PushSquash(-1f, 1f, box.CenterX, box.CenterY);
            }

            if (shadow && l.ShadowPicture != null && p.SpriteSize(Picture(l.ShadowPicture)) is { } under && under.Width > 0)
            {
                p.Mark("ui.minigame.rooftop.shadow");
                p.SpritePart(Picture(l.ShadowPicture), new Box(0f, 0f, under.Width, under.Height), RooftopRomanceLook.Shadow(r, l));
            }

            p.SpritePart(picture, new Box(0f, 0f, size.Width, size.Height), box);
            if (l.Flip)
            {
                p.PopTransform();
            }

            if (moved)
            {
                p.PopTransform();
            }

            if (alpha < 1f)
            {
                p.PopAlpha();
            }
        }

        // ---- The header and the bar --------------------------------------------------------------------------------------------

        /// <summary>The header: the blue info button (the explainer), the logo, the red round close (still while the finale plays).</summary>
        private static void Header(IPainter p, DesignApp app, RooftopRegions r, bool interactive = true)
        {
            bool taps = interactive && !app.DrawingCovered;
            Kit.InfoButton(p, r.Info.CenterX, r.Info.CenterY, r.Info.Width, taps ? () => app.OpenExplainer(pp => Guide(pp, app)) : (Action?)null);
            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", taps ? app.CardClose : null);
            DrawLogo(p, r.Logo);
        }

        /// <summary>The title as a logo (no picture of the owner's yet): "Rooftop" in gold over "Romance" in pink, chunky letters in a deep wine outline, leaning a little.</summary>
        internal static void DrawLogo(IPainter p, Box box)
        {
            p.Mark("ui.minigame.rooftop.logo");
            p.Mark("font.shop");
            (string first, string second) = OfferStyleLook.LogoLines(PlaytestText.T("minigame.rooftop.title"));
            TypeStyle style = NavigationSkin.Title;
            var gold = new TextLook(C.OfferLogoGoldTop, C.OfferLogoGold, C.RooftopLogoOutline, 0.11f, 0.07f, 0.3f);
            var pink = new TextLook(C.RooftopLogoPinkTop, C.RooftopLogoPink, C.RooftopLogoOutline, 0.11f, 0.07f, 0.3f);
            p.PushRotate(-3f, box.CenterX, box.CenterY);
            if (second.Length == 0)
            {
                p.Text(first, box.CenterX, box.CenterY, style, gold.FillTop, box.Width, box.Height * 0.62f / p.U(style.Size), gold);
            }
            else
            {
                float h1 = box.Height * 0.46f, h2 = box.Height - h1;
                p.Text(first, box.CenterX, box.Top + (h1 * 0.55f), style, gold.FillTop, box.Width, h1 * 0.8f / p.U(style.Size), gold);
                p.Text(second, box.CenterX, box.Top + h1 + (h2 * 0.42f), style, pink.FillTop, box.Width, h2 * 0.84f / p.U(style.Size), pink);
            }

            p.PopTransform();
        }

        /// <summary>
        /// The checkpoints' bar (the game's, <see cref="ProgressBars"/>, pink for the Valentine's terrace): only chests on it (the
        /// base plan's "a bar with intermediate chests"), a chapter's chest a checkpoint, the grand chest at the end, no plaque
        /// over it (the owner's word of 2026-12-18); the fill runs along the chapter's steps once the step's objects are in; a tap
        /// on a chest opens its tooltip (the owner's screenshot of that day).
        /// </summary>
        private static void Progress(IPainter p, DesignApp app, RooftopRegions r, RooftopRomanceSession s, float now, float finale = -1f, bool interactive = true)
        {
            RooftopRomanceGame game = s.Game;
            CheckpointTrack track = s.Track;
            int progress = game.Progress;
            // The fill waits for the objects to land.
            if (s.Busy(now))
            {
                progress = Math.Max(0, progress - 1);
            }

            float target = RooftopPlan.Along(progress);
            int reached = RooftopPlan.ChaptersDone(progress);
            int stage = Math.Min(track.Count - 1, reached);
            float shown = s.Fill.Shown(target, now);
            if (finale >= 0f)
            {
                // The finale (the owner's 1–2.5 s): the fill runs on to the end, the grand chest still closed (no check yet).
                float from = RooftopPlan.Along(RooftopPlan.LastStep - 1), end = track.Count - 0.001f;
                shown = from + ((end - from) * RooftopFinaleLook.Fill(finale));
                stage = Math.Min(track.Count - 1, RooftopPlan.ChaptersDone(RooftopPlan.LastStep - 1));
            }

            var state = new ProgressBarState
            {
                Tint = ProgressTints.Pink,
                Track = track,
                Label = ProgressLabel.None,
                Progress = shown,
                Offset = track.Offset(stage, now - s.StageFor(now), SlingshotPhysicsCheckpoints.ScrollDelay),
                SinceReached = finale < 0f && reached > 0 && s.ChapterAt >= 0f ? s.Fill.SinceReached(reached, now) : -1f,
            };
            p.Mark("ui.minigame.rooftop.progress");
            float pulse = finale >= 0f ? RooftopFinaleLook.Pulse(finale) : 1f;
            ProgressBarParts parts = ProgressBars.Draw(p, r.Bar, state, "ui.minigame.rooftop.progress", (pp, k, box) =>
            {
                bool grand = k == track.Final;
                if (grand && pulse != 1f)
                {
                    pp.PushTransform(0f, 0f, pulse, box.CenterX, box.CenterY);
                    Chest(pp, box, true);
                    pp.PopTransform();
                }
                else
                {
                    Chest(pp, box, grand);
                }
            });
            if (finale >= 0f)
            {
                Glint(p, parts, track, state, RooftopFinaleLook.Glint(finale));
                return;
            }

            if (app.DrawingCovered || s.TipChest >= 0 || !interactive)
            {
                return;
            }

            foreach ((int chapter, Box box) in RooftopRomanceLook.Chests(parts, track, state.Offset))
            {
                p.Hit(Kit.Touch(p, box), () =>
                {
                    s.OpenTip(chapter, app.Now);
                    app.Sound.Play(SoundCue.Click);
                });
            }
        }

        /// <summary>
        /// The finale's gold glint along the full bar (the owner's "run a gold glint"): a bright slanted band sweeping from the bar's
        /// start to its end over the fill, clipped to the channel.
        /// </summary>
        private static void Glint(IPainter p, ProgressBarParts parts, CheckpointTrack track, ProgressBarState state, float at)
        {
            if (at < 0f)
            {
                return;
            }

            p.Mark("ui.minigame.rooftop.glint");
            Box channel = parts.Channel;
            float end = parts.X(track.Fill(state.Progress, state.Offset));
            var fill = new Box(channel.Left, channel.Top, Math.Max(channel.Left, end), channel.Bottom);
            float x = fill.Left + ((fill.Width + channel.Height * 2f) * at) - channel.Height;
            float alpha = (float)Math.Sin(Math.PI * Math.Max(0f, Math.Min(1f, at)));
            p.PushClipRound(fill, channel.Height / 2f);
            p.PushRotate(20f, x, channel.CenterY);
            p.FillRect(Box.FromCenter(x, channel.CenterY, channel.Height * 0.9f, channel.Height * 3f), C.OfferLogoGoldTop.WithAlpha(0.55f * alpha));
            p.FillRect(Box.FromCenter(x, channel.CenterY, channel.Height * 0.32f, channel.Height * 3f), Rgba.White.WithAlpha(0.8f * alpha));
            p.PopTransform();
            p.PopClip();
        }

        /// <summary>The chests on the bar now (the preview's taps).</summary>
        internal static List<(int Chapter, Box Box)> ChestsOf(IPainter p, RooftopRomanceSession s, float now)
        {
            RooftopRegions r = Regions(p);
            int reached = RooftopPlan.ChaptersDone(s.Busy(now) ? Math.Max(0, s.Game.Progress - 1) : s.Game.Progress);
            float offset = s.Track.Offset(Math.Min(s.Track.Count - 1, reached), now - s.StageFor(now), SlingshotPhysicsCheckpoints.ScrollDelay);
            return RooftopRomanceLook.Chests(ProgressBarLook.Parts(r.Bar), s.Track, offset);
        }

        /// <summary>
        /// A chest's tooltip (the owner's screenshot of 2026-12-18): a cream bubble in a blue line under the chest, its tail on it,
        /// "N more pieces to earn:" (the grand chest's "to finish the terrace and to earn:", "You earned:" once open) in blue over
        /// the prizes in a row joined by "+", each its big icon with its count over its foot; a tap anywhere closes it. The prizes
        /// are stand-ins, shown, not credited.
        /// </summary>
        private static void Tip(IPainter p, RooftopRegions r, RooftopRomanceSession s, float now)
        {
            p.Mark("ui.minigame.rooftop.tip");
            p.Hit(r.Screen, s.CloseTip);
            int chapter = s.TipChest;
            List<(int Chapter, Box Box)> chests = ChestsOf(p, s, now);
            Box chest = r.Bar;
            foreach ((int k, Box box) in chests)
            {
                if (k == chapter)
                {
                    chest = box;
                }
            }

            IReadOnlyList<HeartWeekPrize> prizes = RooftopRomanceLook.Prizes(chapter);
            int left = RooftopPlan.Left(chapter, s.Game.Progress);
            bool grand = chapter == RooftopPlan.Chapters.Count - 1;
            string title = left <= 0 ? PlaytestText.T("minigame.rooftop.tip_done")
                : grand ? PlaytestText.F(left == 1 ? "minigame.rooftop.tip_final_one" : "minigame.rooftop.tip_final", left)
                : PlaytestText.F(left == 1 ? "minigame.rooftop.tip_one" : "minigame.rooftop.tip", left);
            string[] lines = title.Split('|');
            TypeStyle type = NavigationSkin.Balance;
            float u = p.U(1f), lineH = RooftopRomanceLook.TipLine * u, letters = lineH * 0.78f / p.U(type.Size);
            float titleW = 0f;
            foreach (string line in lines)
            {
                titleW = Math.Max(titleW, p.MeasureText(line, type, letters));
            }

            bool avatars = grand;
            RooftopTipRegions t = RooftopRomanceLook.Tip(r, chest, prizes.Count + (avatars ? 1 : 0), lines.Length, titleW);
            Box b = t.Bubble;
            p.PushTransform(0f, 0f, HeartWeekLook.TipPop(now - s.TipAt), t.TailX, b.Top - t.Tail);
            float radius = RooftopRomanceLook.TipRadius * u, stroke = RooftopRomanceLook.TipStroke * u;
            // The tail (a turned square in the line), the bubble's line and its face, then the tail's face again over the seam.
            Box diamond = Box.FromCenter(t.TailX, b.Top, t.Tail * 1.2f, t.Tail * 1.2f);
            p.FillRound(new Box(b.Left, b.Top + (8f * u), b.Right, b.Bottom + (8f * u)), radius, C.RooftopMarkerEdge.WithAlpha(0.18f));
            p.PushRotate(45f, t.TailX, b.Top);
            p.FillRound(diamond, 5f * u, C.RooftopMarkerRing);
            p.PopTransform();
            p.FillRound(b, radius, C.RooftopMarkerRing);
            p.FillRound(b.Inset(stroke), Math.Max(1f, radius - stroke), C.RooftopTipFace);
            p.PushRotate(45f, t.TailX, b.Top);
            p.FillRound(diamond.Inset(stroke), 4f * u, C.RooftopTipFace);
            p.PopTransform();

            p.Mark("font.shop");
            var ink = TextLook.Plain(C.RooftopTipInk);
            for (int i = 0; i < lines.Length; i++)
            {
                p.Text(lines[i], t.Title.CenterX, t.Title.Top + ((i + 0.5f) * lineH), type, C.RooftopTipInk, t.Title.Width, letters, ink);
            }

            TextLook count = NavigationSkin.TitleLetters;
            for (int i = 0; i < prizes.Count; i++)
            {
                HeartWeekPrize prize = prizes[i];
                Box icon = t.Icons[i];
                if (prize.Coins)
                {
                    Kit.Petal(p, icon.Inset(icon.Width * 0.08f));
                }
                else
                {
                    Kit.BoosterIcon(p, prize.Booster!, icon);
                }

                string amount = prize.Coins ? "+" + NumberText.Group(prize.Amount) : PlaytestText.F("offer.times", prize.Amount);
                Box c = t.Counts[i];
                p.Text(amount, c.CenterX, c.CenterY, OfferLook.CountType, count.FillTop, c.Width, c.Height * 0.86f / p.U(OfferLook.CountType.Size), count);
            }

            if (avatars)
            {
                Box cell = t.Icons[prizes.Count];
                p.Mark("ui.minigame.rooftop.choice");
                if (s.Game.Avatar is string chosen && Bloomlings.Client.Meta.Profile.AvatarCatalog.Get(chosen) is { } item)
                {
                    Kit.AvatarPicture(p, cell.Inset(cell.Width * 0.06f), item);
                }
                else
                {
                    (Box back, Box front) = RooftopRomanceLook.AvatarPair(cell);
                    Kit.AvatarPicture(p, back, Bloomlings.Client.Meta.Profile.AvatarCatalog.Get(RooftopPlan.Avatars[0])!);
                    Kit.AvatarPicture(p, front, Bloomlings.Client.Meta.Profile.AvatarCatalog.Get(RooftopPlan.Avatars[1])!);
                    Box c = t.Counts[prizes.Count];
                    p.Text(PlaytestText.T("minigame.rooftop.one_of_two"), c.CenterX, c.CenterY, OfferLook.CountType, count.FillTop, c.Width, c.Height * 0.8f / p.U(OfferLook.CountType.Size), count);
                }
            }

            foreach (Box plus in t.Pluses)
            {
                p.Text("+", plus.CenterX, plus.CenterY, OfferLook.CountType, count.FillTop, plus.Width * 1.4f, plus.Height / p.U(OfferLook.CountType.Size), count);
            }

            if (left <= 0)
            {
                float check = t.Icons[0].Height * 0.4f;
                Kit.CheckBadge(p, b.Right - (check * 0.3f), b.Top + (check * 0.3f), check);
            }

            p.PopTransform();
        }

        /// <summary>
        /// A checkpoint on the bar: only chests (the base plan's "a bar with intermediate chests"): the owner's blue chest with a
        /// heart for a chapter and his crowned red and gold chest at the end (his pictures sent after the first look); Heart Week's
        /// chests, then the album's, stand in while one is missing.
        /// </summary>
        internal static void Chest(IPainter p, Box box, bool grand)
        {
            p.Mark("ui.minigame.rooftop.chest");
            string own = PainterBase.DecorPrefix + (grand ? OwnerPictures.RooftopGrandChest : OwnerPictures.RooftopChest);
            string standIn = PainterBase.DecorPrefix + (grand ? HeartWeekMap.GrandChest : HeartWeekMap.Chest);
            if (!Kit.OwnerPicture(p, own, box) && !Kit.OwnerPicture(p, standIn, box)
                && !Kit.OwnerPicture(p, PainterBase.AlbumPrefix + Bloomlings.Client.Meta.Album.AlbumCatalog.ChestPicture, box))
            {
                Kit.Petal(p, box.Inset(box.Width * 0.12f));
            }
        }

        // ---- The bottom row ----------------------------------------------------------------------------------------------------

        /// <summary>
        /// The line at the page's foot: "The terrace is ready!" once done, "Chapter N complete!" for a while after a chest, "Win
        /// levels to earn hearts!" while the hearts are short, nothing else (the scene speaks for itself).
        /// </summary>
        private static void Caption(IPainter p, RooftopRegions r, RooftopRomanceSession s, float now)
        {
            RooftopRomanceGame game = s.Game;
            string? text = null;
            float pop = 1f;
            if (game.Finished && !s.Busy(now))
            {
                text = PlaytestText.T("minigame.rooftop.ready");
            }
            else if (s.ChapterAt >= 0f && now >= s.ChapterAt && now - s.ChapterAt < RooftopRomanceLook.ChapterSeconds)
            {
                text = PlaytestText.F("minigame.rooftop.chapter", RooftopPlan.ChaptersDone(game.Progress));
                pop = Kit.Pop(now - s.ChapterAt);
            }
            else if (!game.Finished && !game.CanBuy && !s.Busy(now))
            {
                text = PlaytestText.T("minigame.rooftop.empty");
            }

            if (text == null)
            {
                return;
            }

            // Over the start over once the event is completed.
            Box box = game.Finale == RooftopFinale.Completed ? r.Caption.Offset(0f, RestartBox(r).Top - r.Caption.Bottom - (r.Unit * RooftopRomanceLook.Gap)) : r.Caption;
            p.Mark("font.shop");
            p.PushTransform(0f, 0f, pop, box.CenterX, box.CenterY);
            p.Text(text, box.CenterX, box.CenterY, NavigationSkin.Balance, C.TextOnColor, box.Width * 0.94f,
                box.Height * 0.62f / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
            p.PopTransform();
        }

        /// <summary>
        /// The hearts at the bar's right: a small cream plaque with the heart over its left end and the count (the owner's word of
        /// 2026-12-18: "the number of hearts minimal, a plaque beside the progress bar"); shaking when a tap found too few, a green
        /// "+" at its end while they are short, a tap then giving ten (the prototype's test); a purchase's price drops from it, "−N".
        /// </summary>
        private static void HeartsPlaque(IPainter p, DesignApp app, RooftopRegions r, RooftopRomanceSession s, float now, bool interactive = true)
        {
            RooftopRomanceGame game = s.Game;
            p.Mark("ui.minigame.rooftop.hearts");
            Box plaque = r.Hearts;
            if (s.ShortAt >= 0f && now - s.ShortAt < RooftopRomanceLook.ShakeSeconds)
            {
                float k = (now - s.ShortAt) / RooftopRomanceLook.ShakeSeconds;
                plaque = plaque.Offset((float)Math.Sin(k * Math.PI * 6) * (1f - k) * plaque.Height * 0.18f, 0f);
            }

            p.Picture("ui.minigame.rooftop.hearts", plaque, (w, h) => UiRaster.HeaderPill(w, h, C.CreamFace));
            (Box icon, Box count, Box plus) = RooftopRomanceLook.Hearts(plaque);
            Heart(p, icon);
            p.Mark("font.shop");
            var look = TextLook.Plain(C.InkBrown);
            p.Text(game.Hearts.ToString(System.Globalization.CultureInfo.InvariantCulture), count.CenterX, count.CenterY, NavigationSkin.Balance, C.InkBrown, count.Width, plaque.Height * 0.56f / p.U(NavigationSkin.Balance.Size), look);
            bool short_ = !game.CanBuy && !game.Finished;
            if (short_)
            {
                if (p.HasSprite(GameNavigationDesign.Plus))
                {
                    p.Sprite(GameNavigationDesign.Plus, plus);
                }
                else
                {
                    p.FillCircle(plus.CenterX, plus.CenterY, plus.Width / 2f, C.ButtonPrimary);
                }
            }

            // The price spent drops from the plaque and fades.
            if (s.BoughtAt >= 0f && now - s.BoughtAt < 0.9f && s.BoughtStep >= 1)
            {
                float k = (now - s.BoughtAt) / 0.9f;
                p.PushAlpha(1f - (k * k));
                p.Text("−" + RooftopPlan.Price(s.BoughtStep), plaque.CenterX, plaque.Bottom + (plaque.Height * (0.4f + (0.5f * k))), OfferLook.CountType, C.RooftopHeartTop, plaque.Width,
                    plaque.Height * 0.5f / p.U(OfferLook.CountType.Size), new TextLook(C.RooftopHeartTop, C.RooftopHeart, C.RooftopHeartDeep, 0.1f, 0.03f, 0.1f));
                p.PopAlpha();
            }

            if (!app.DrawingCovered && interactive)
            {
                p.Hit(Kit.Touch(p, plaque), () =>
                {
                    if (!s.Game.CanBuy && !s.Game.Finished)
                    {
                        s.AddHearts(RooftopRomanceGame.TestHearts);
                    }

                    app.Sound.Play(SoundCue.Click);
                });
            }
        }

        /// <summary>The owner's heart and glove (sent after the first look), by the painter's names.</summary>
        public static readonly string HeartPicture = PainterBase.DecorPrefix + OwnerPictures.RooftopHeart;

        public static readonly string HandPicture = PainterBase.DecorPrefix + OwnerPictures.RooftopHand;

        /// <summary>The hearts' icon: the owner's glossy red heart in a gold rim, fitted to <paramref name="box"/>; a drawn one while it is missing.</summary>
        internal static void Heart(IPainter p, Box box)
        {
            p.Mark("ui.minigame.rooftop.heart");
            if (p.SpriteSize(HeartPicture) is (int Width, int Height) size && size.Width > 0)
            {
                float k = Math.Min(box.Width / size.Width, box.Height / size.Height);
                p.Sprite(HeartPicture, Box.FromCenter(box.CenterX, box.CenterY, size.Width * k, size.Height * k));
                return;
            }

            float[] outline = HeartWeekScreen.HeartPoints(box, 1f);
            float[] face = HeartWeekScreen.HeartPoints(box.Offset(0f, -box.Height * 0.02f), 0.84f);
            float[] top = HeartWeekScreen.HeartPoints(Box.FromCenter(box.CenterX, box.CenterY - (box.Height * 0.1f), box.Width * 0.8f, box.Height * 0.7f), 0.8f);
            p.FillPolygon(outline, outline.Length / 2, C.RooftopHeartDeep);
            p.FillPolygon(face, face.Length / 2, C.RooftopHeart);
            p.PushAlpha(0.55f);
            p.FillPolygon(top, top.Length / 2, C.RooftopHeartTop);
            p.PopAlpha();
            float[] shine = HeartWeekScreen.HeartPoints(Box.FromCenter(box.CenterX - (box.Width * 0.2f), box.CenterY - (box.Height * 0.2f), box.Width * 0.24f, box.Height * 0.2f), 1f);
            p.FillPolygon(shine, shine.Length / 2, Rgba.White.WithAlpha(0.75f));
        }

        /// <summary>
        /// Where a piece can be built (the owner's example of 2026-12-18: "where I can build something, a hand pointing its finger in
        /// a circle"; no green button; and his word of 2026-12-19: "several hands at once, the player chooses what to build"): one
        /// marker for each piece that can be built now (<see cref="RooftopRomanceLook.Markers"/>), a white circle in a blue ring with
        /// the pointing hand, breathing and tapping each in its own turn, and a dark pill beside it with the heart and that piece's
        /// price; a tap builds that piece (its price dimmed while the hearts are short of it, a tap then shaking it and the plaque).
        /// Hidden while a piece appears; they pop in once it is in.
        /// </summary>
        private static void Marker(IPainter p, DesignApp app, RooftopRegions r, RooftopRomanceSession s, float now)
        {
            RooftopRomanceGame game = s.Game;
            if (game.Finished || s.Busy(now))
            {
                return;
            }

            float due = s.BoughtStep >= 0 && s.BoughtAt >= 0f ? s.BoughtAt + RooftopRomanceLook.Seconds(s.BoughtStep) : -10f;
            float pop = RooftopRomanceLook.MarkerPop(now - due);
            if (pop <= 0f)
            {
                return;
            }

            p.Mark("ui.minigame.rooftop.marker");
            var markers = RooftopRomanceLook.Markers(r, game.Available);
            for (int i = 0; i < markers.Count; i++)
            {
                (int step, Box circle, Box pill, bool left, Box touch) = markers[i];
                bool shaking = s.ShortAt >= 0f && s.ShortStep == step && now - s.ShortAt < RooftopRomanceLook.ShakeSeconds;
                float shake = shaking
                    ? (float)Math.Sin((now - s.ShortAt) / RooftopRomanceLook.ShakeSeconds * Math.PI * 6) * (1f - ((now - s.ShortAt) / RooftopRomanceLook.ShakeSeconds)) * circle.Width * 0.06f
                    : 0f;
                float phase = i * 0.37f;
                float scale = pop * RooftopRomanceLook.MarkerBreath(now + phase);
                p.PushTransform(shake, 0f, scale, circle.CenterX, circle.CenterY);
                Hand(p, game, step, circle, pill, left, now + phase);
                p.PopTransform();
                if (!app.DrawingCovered)
                {
                    int piece = step;
                    p.Hit(Kit.Touch(p, touch), () =>
                    {
                        RooftopBuy result = s.Buy(app.Now, piece);
                        app.Sound.Play(result == RooftopBuy.Bought ? (s.Game.Finished ? SoundCue.Win : SoundCue.PodDone) : SoundCue.Refused);
                    });
                }
            }
        }

        /// <summary>One marker: the pill with the heart and the piece's price (faded while the hearts are short of it), the circle and the hand tapping.</summary>
        private static void Hand(IPainter p, RooftopRomanceGame game, int step, Box circle, Box pill, bool left, float now)
        {
            p.Picture("ui.minigame.rooftop.pill", pill, (w, h) => UiRaster.HeaderPill(w, h, C.HeaderPill.WithAlpha(0.82f)));
            (Box heart, Box count) = RooftopRomanceLook.PillParts(circle, pill, left);
            bool short_ = !game.CanAfford(step);
            if (short_)
            {
                p.PushAlpha(0.55f);
            }

            Heart(p, heart);
            p.Mark("font.shop");
            var letters = new TextLook(C.TextOnColor, C.CreamFace, C.HeaderPill.Darken(0.55f), 0.06f, 0.02f, 0.12f);
            p.Text(RooftopPlan.Price(step).ToString(System.Globalization.CultureInfo.InvariantCulture), count.CenterX, count.CenterY, NavigationSkin.Balance, letters.FillTop, count.Width * 1.3f, pill.Height * 0.56f / p.U(NavigationSkin.Balance.Size), letters);
            if (short_)
            {
                p.PopAlpha();
            }

            // The circle: a dark edge, the blue ring, the white face with a soft shade at its foot, and the hand.
            float rad = circle.Width / 2f;
            p.FillCircle(circle.CenterX, circle.CenterY + (rad * 0.06f), rad, C.RooftopMarkerEdge.WithAlpha(0.35f));
            p.FillCircle(circle.CenterX, circle.CenterY, rad, C.RooftopMarkerEdge);
            p.FillCircle(circle.CenterX, circle.CenterY, rad * 0.93f, C.RooftopMarkerRing);
            p.FillCircle(circle.CenterX, circle.CenterY, rad * 0.78f, C.RooftopMarkerEdge);
            p.FillCircle(circle.CenterX, circle.CenterY, rad * 0.74f, Rgba.White);
            p.FillCircle(circle.CenterX, circle.CenterY + (rad * 0.12f), rad * 0.62f, C.RooftopMarkerShade);
            p.FillCircle(circle.CenterX, circle.CenterY - (rad * 0.04f), rad * 0.62f, Rgba.White);
            float tap = RooftopRomanceLook.FingerTap(now) * circle.Width;
            if (p.SpriteSize(HandPicture) is (int Width, int Height) size && size.Width > 0)
            {
                // The owner's glove, its finger up and to the left, tapping toward its point.
                Box fit = Box.FromCenter(circle.CenterX + (rad * 0.04f) - (tap * 0.45f), circle.CenterY + (rad * 0.02f) - tap, rad * 1.3f, rad * 1.3f);
                float k = Math.Min(fit.Width / size.Width, fit.Height / size.Height);
                p.Sprite(HandPicture, Box.FromCenter(fit.CenterX, fit.CenterY, size.Width * k, size.Height * k));
            }
            else
            {
                Box hand = Box.FromCenter(circle.CenterX + (rad * 0.02f) - (tap * 0.35f), circle.CenterY + (rad * 0.06f) - tap, rad * 1.5f, rad * 1.5f);
                p.PushRotate(-20f, hand.CenterX, hand.CenterY);
                Hand(p, hand);
                p.PopTransform();
            }
        }

        /// <summary>
        /// The drawn stand-in for the owner's glove: a white cartoon glove pointing its finger up, in a navy line: the palm and the cuff,
        /// the index finger, the thumb at its left and the three curled fingers' knuckles over the palm's right, each in a thin
        /// line with a soft shade, a band across the cuff.
        /// </summary>
        internal static void Hand(IPainter p, Box box)
        {
            Rgba line = C.RooftopMarkerEdge, shade = C.RooftopMarkerShade;
            p.ShapeOf("rooftop.hand/line", (x, y) => HandShape(x, y) - 0.075f, box, line);
            p.ShapeOf("rooftop.hand", HandShape, box, Rgba.White);
            p.ShapeOf("rooftop.hand/shade", (x, y) => Math.Max(HandShape(x, y) + 0.05f, -(x - 0.12f)), box, shade);
            p.ShapeOf("rooftop.hand/cuff-line", (x, y) => Cuff(x, y) - 0.05f, box, line);
            p.ShapeOf("rooftop.hand/cuff", Cuff, box, Rgba.White);
            p.ShapeOf("rooftop.hand/band", (x, y) => Math.Max(Cuff(x, y), Math.Abs(y + 0.6f) - 0.035f), box, shade);
            for (int k = 0; k < Knuckles.Length; k++)
            {
                (float cx, float cy, float r) = Knuckles[k];
                p.ShapeOf("rooftop.hand/knuckle-line-" + k, (x, y) => Circle(x, y, cx, cy, r) - 0.04f, box, line);
                p.ShapeOf("rooftop.hand/knuckle-" + k, (x, y) => Circle(x, y, cx, cy, r), box, Rgba.White);
                p.ShapeOf("rooftop.hand/knuckle-shade-" + k, (x, y) => Math.Max(Circle(x, y, cx, cy, r), -(y - cy + (r * 0.35f))), box, shade);
            }
        }

        /// <summary>The three curled fingers' knuckles over the palm's right (centre and radius in the hand's box, y up).</summary>
        private static readonly (float X, float Y, float R)[] Knuckles = { (0.06f, 0.0f, 0.16f), (0.3f, -0.06f, 0.15f), (0.47f, -0.2f, 0.13f) };

        /// <summary>The glove's silhouette: the palm, the index finger up, the thumb, the knuckles (a signed distance, the box being −1…1, y up).</summary>
        private static float HandShape(float x, float y)
        {
            float palm = RoundBox(x, y, 0.1f, -0.32f, 0.38f, 0.3f, 0.22f);
            float finger = Capsule(x, y, -0.13f, -0.15f, -0.13f, 0.74f, 0.15f);
            float thumb = Capsule(x, y, -0.22f, -0.36f, -0.5f, -0.1f, 0.13f);
            float knuckles = Math.Min(Circle(x, y, Knuckles[0].X, Knuckles[0].Y, Knuckles[0].R), Math.Min(Circle(x, y, Knuckles[1].X, Knuckles[1].Y, Knuckles[1].R), Circle(x, y, Knuckles[2].X, Knuckles[2].Y, Knuckles[2].R)));
            return Math.Min(Math.Min(palm, finger), Math.Min(thumb, knuckles));
        }

        /// <summary>The glove's cuff under the palm.</summary>
        private static float Cuff(float x, float y) => RoundBox(x, y, 0.08f, -0.7f, 0.34f, 0.14f, 0.09f);

        private static float Circle(float x, float y, float cx, float cy, float r) => (float)Math.Sqrt(((x - cx) * (x - cx)) + ((y - cy) * (y - cy))) - r;

        private static float RoundBox(float x, float y, float cx, float cy, float hx, float hy, float r)
        {
            float qx = Math.Abs(x - cx) - hx + r, qy = Math.Abs(y - cy) - hy + r;
            float ox = Math.Max(qx, 0f), oy = Math.Max(qy, 0f);
            return (float)Math.Sqrt((ox * ox) + (oy * oy)) + Math.Min(Math.Max(qx, qy), 0f) - r;
        }

        private static float Capsule(float x, float y, float ax, float ay, float bx, float by, float r)
        {
            float px = x - ax, py = y - ay, dx = bx - ax, dy = by - ay;
            float h = Math.Max(0f, Math.Min(1f, ((px * dx) + (py * dy)) / ((dx * dx) + (dy * dy))));
            float ex = px - (dx * h), ey = py - (dy * h);
            return (float)Math.Sqrt((ex * ex) + (ey * ey)) - r;
        }

        /// <summary>The marker's touch box for step <paramref name="step"/> on this page (the preview's taps).</summary>
        internal static Box MarkerTouch(IPainter p, RooftopRomanceSession s, int step)
        {
            foreach (var m in RooftopRomanceLook.Markers(Regions(p), s.Game.Available))
            {
                if (m.Step == step)
                {
                    return m.Touch;
                }
            }

            return new Box(0f, 0f, 0f, 0f);
        }

        /// <summary>
        /// Once the event is completed (the owner's: "keep back and Watch Again"): Watch Again, the cream button at the page's foot,
        /// and the prototype's start over as plain text over it (the event's next run, for testing).
        /// </summary>
        private static void Again(IPainter p, DesignApp app, RooftopRegions r, RooftopRomanceSession s, float now, bool interactive = true)
        {
            if (s.Game.Finale != RooftopFinale.Completed || s.Busy(now))
            {
                return;
            }

            bool taps = !app.DrawingCovered && interactive;
            Kit.SecondaryButton(p, r.Again, PlaytestText.T("minigame.rooftop.watch"), taps ? () =>
            {
                s.Watch(app.Now);
                app.Sound.Play(SoundCue.Click);
            } : (Action?)null, style: PopupDesign.Label);
            // The start over: plain text in the caption's white letters (the floor under it is dark wood at night).
            Box test = RestartBox(r);
            p.Mark("ui.button.text");
            p.Mark("font.shop");
            p.Text(PlaytestText.T("minigame.rooftop.again"), test.CenterX, test.CenterY, NavigationSkin.Balance, C.TextOnColor, test.Width,
                test.Height * 0.36f / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
            if (taps)
            {
                p.Hit(Kit.Touch(p, test), () =>
                {
                    s.Restart(app.Now);
                    app.Sound.Play(SoundCue.Click);
                });
            }
        }

        /// <summary>The prototype's start over over Watch Again (the preview's taps).</summary>
        internal static Box RestartBox(RooftopRegions r) =>
            new Box(r.Again.Left + (r.Again.Width * 0.1f), r.Again.Top - (r.Unit * RooftopRomanceLook.Gap) - r.Again.Height, r.Again.Right - (r.Again.Width * 0.1f),
                r.Again.Top - (r.Unit * RooftopRomanceLook.Gap));

        // ---- The explainer -----------------------------------------------------------------------------------------------------

        /// <summary>
        /// The (i)'s explainer over the page (the game's, <see cref="Explainer"/>): side by side under the timer, the chests on the
        /// bar (at the left, its arrow up to the bar) and the hearts' plaque (at the right, its arrow up to it); then the pointing
        /// hand where the next piece goes, its caption on the side of the hand with room, clear of the two (left out once the
        /// terrace is done or while a piece appears: no hand shows then); "Tap to continue" under all of them.
        /// </summary>
        public static Explainer Guide(IPainter p, DesignApp app)
        {
            RooftopRomanceSession s = app.Rooftop;
            RooftopRomanceGame game = s.Game;
            float u = p.U(1f);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            RooftopRegions r = Regions(p);
            var ex = new Explainer { Logo = DrawLogo, LogoBox = r.Logo };
            float margin = p.U(ExplainerLook.MarginUnits), arrow = p.U(120f), gap = p.U(36f);

            var chests = new ExplainItem(PlaytestText.T("minigame.rooftop.explain.chests")) { CaptionUnits = 44f };
            var hearts = new ExplainItem(PlaytestText.T("minigame.rooftop.explain.hearts")) { CaptionUnits = 44f };
            (_, _, Box chestsBlock) = Explainers.Caption(p, chests);
            (_, _, Box heartsBlock) = Explainers.Caption(p, hearts);
            float bandH = Math.Max(chestsBlock.Height, heartsBlock.Height);
            bool hand = !game.Finished && !s.Busy(app.Now);
            // The first of the hands (each piece that can be built has one).
            var markers = hand ? RooftopRomanceLook.Markers(r, game.Available) : null;
            Box marker = markers != null && markers.Count > 0 ? markers[0].Touch : new Box(0f, 0f, 0f, 0f);
            hand = hand && markers != null && markers.Count > 0;

            // The two side by side under the timer, or under the hand when the hand stands there (it is lit: no caption on it).
            float bandTop = r.Timer.Bottom + arrow;
            if (hand && marker.Top < bandTop + bandH + gap)
            {
                bandTop = Math.Max(bandTop, marker.Bottom + gap);
            }

            float bandBottom = bandTop + bandH;
            chests.At(safe.Left + margin + (chestsBlock.Width / 2f), bandTop + (chestsBlock.Height / 2f))
                .Spot(r.Bar, 8f, (r.Bar.Height / 2f / u) + 8f)
                .ArrowTo(r.Bar, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.3f);
            ex.Items.Add(chests);
            hearts.At(safe.Right - margin - (heartsBlock.Width / 2f), bandTop + (heartsBlock.Height / 2f))
                .Spot(r.Hearts, 8f, (r.Hearts.Height / 2f / u) + 8f)
                .ArrowTo(r.Hearts, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.5f);
            ex.Items.Add(hearts);

            float lowest = bandBottom;
            if (hand)
            {
                var item = new ExplainItem(PlaytestText.T("minigame.rooftop.explain.sketch")) { CaptionUnits = 44f };
                (_, _, Box block) = Explainers.Caption(p, item);
                // Over the hand when there is room between it and the two, else under the hand, else under the two.
                float overTop = marker.Top - arrow - block.Height;
                float cy;
                bool above;
                if (marker.Top > bandBottom && overTop >= bandBottom + gap)
                {
                    cy = overTop + (block.Height / 2f);
                    above = true;
                }
                else
                {
                    float under = Math.Max(marker.Bottom + arrow, marker.Bottom < bandTop ? bandBottom + gap : 0f);
                    cy = under + (block.Height / 2f);
                    above = false;
                }

                item.At(safe.CenterX, cy)
                    .Spot(marker, 10f, 40f)
                    .ArrowTo(marker, above ? ExplainerEdge.Top : ExplainerEdge.Bottom, above ? ExplainerEdge.Bottom : ExplainerEdge.Top, 0.5f);
                ex.Items.Add(item);
                lowest = Math.Max(lowest, Math.Max(marker.Bottom, cy + (block.Height / 2f)));
            }

            ex.TapY = Math.Min(safe.Bottom - p.U(120f), lowest + p.U(150f));
            return ex;
        }
    }
}
