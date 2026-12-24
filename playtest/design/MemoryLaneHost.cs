using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>The guide's step on the screen (the owner's word of 2026-12-24: the profile, Memory Lane, View).</summary>
    public enum MemoryGuideStep
    {
        None,
        Avatar,
        Plaque,
        View,
    }

    /// <summary>
    /// What the profile's plaques, their pages and Home's avatar show of the player's achievements and memories, and the way an event's
    /// final picture takes into the profile (the owner's word of 2026-12-24): after the grand chest's Collect the rewards go, the finished
    /// scene stands sharp, becomes a white photo over Home and flies into the avatar, which keeps the "!"; then, once in a player's life,
    /// the guide's three taps lead to it. The save holds what was collected and seen (<see cref="EventMemories"/>,
    /// <see cref="AchievementNews"/>); this holds the moments.
    /// </summary>
    public sealed class MemoryLaneHost
    {
        private readonly DesignApp _app;
        private long _readVersion = -1;
        private float _quietSince = -1f;

        public MemoryLaneHost(DesignApp app)
        {
            _app = app;
        }

        /// <summary>Writes what this has put into the save; where that fails, what was collected is found again from the chest's grant.</summary>
        private void Persist() => _app.Meta.TryPersist();

        // ---- What is new ----

        /// <summary>The achievements with a step reached that the player has not seen, the latest first; the closest goals; how many are earned.</summary>
        public IReadOnlyList<AchievementState> Fresh { get; private set; } = Array.Empty<AchievementState>();

        public IReadOnlyList<AchievementState> Goals { get; private set; } = Array.Empty<AchievementState>();

        /// <summary>The closest goals beside fewer than three new ones: never the next step of one that stands there new.</summary>
        public IReadOnlyList<AchievementState> Fill { get; private set; } = Array.Empty<AchievementState>();

        /// <summary>With every level won and no goal left to show: the latest earned ones that are not new, standing in the free places.</summary>
        public IReadOnlyList<AchievementState> Shelf { get; private set; } = Array.Empty<AchievementState>();

        public int Earned { get; private set; }

        /// <summary>The kept memories, the last collected first.</summary>
        public IReadOnlyList<(MemoryDef Def, EventMemory Memory)> Memories { get; private set; } = Array.Empty<(MemoryDef, EventMemory)>();

        /// <summary>Whether a memory waits that its page has not shown.</summary>
        public bool MemoryNews { get; private set; }

        /// <summary>The first memory not opened yet, else the first.</summary>
        public int NewIndex { get; private set; }

        /// <summary>Whether Home's avatar wears the "!": something new on either plaque, but not before the photo has landed there.</summary>
        public bool News => (Fresh.Count > 0 || MemoryNews) && (Flying == null || FlightTime >= MemoryLaneLook.MarkAt);

        /// <summary>Reads the save again (a page opened, a win, a chest collected; on Home after every write of it).</summary>
        public void Refresh()
        {
            var save = _app.Meta.Save;
            _readVersion = _app.Meta.SaveVersion;
            Fresh = AchievementNews.Fresh(save);
            Goals = AchievementNews.NextGoals(save, _app.LastLevel);
            var fill = new List<AchievementState>();
            foreach (AchievementState goal in Fresh.Count is > 0 and < 3 ? AchievementNews.NextGoals(save, _app.LastLevel, 3 + Fresh.Count) : Array.Empty<AchievementState>())
            {
                bool stands = false;
                foreach (AchievementState state in Fresh)
                {
                    stands |= state.Def.Id == goal.Def.Id;
                }

                if (!stands)
                {
                    fill.Add(goal);
                }
            }

            Fill = fill;
            Shelf = Goals.Count > 0 || Fresh.Count >= 3 ? Array.Empty<AchievementState>() : Latest(save, 3 - Fresh.Count);
            Earned = AchievementNews.Earned(save);
            var memories = new List<(MemoryDef, EventMemory)>();
            NewIndex = -1;
            foreach (EventMemory memory in EventMemories.All(save, MemoryCatalog.Ids))
            {
                if (memory.New && NewIndex < 0)
                {
                    NewIndex = memories.Count;
                }

                memories.Add((MemoryCatalog.ById(memory.Id)!, memory));
            }

            NewIndex = Math.Max(0, NewIndex);
            Memories = memories;
            MemoryNews = EventMemories.HasNews(save, MemoryCatalog.Ids);
        }

        /// <summary>The last <paramref name="count"/> achievements earned that are not new.</summary>
        private IReadOnlyList<AchievementState> Latest(PlayerSave save, int count)
        {
            var earned = new HashSet<string>(StringComparer.Ordinal);
            foreach (AchievementState state in Achievements.Of(save))
            {
                if (state.Tier > 0)
                {
                    earned.Add(state.Def.Id);
                }
            }

            foreach (AchievementState state in Fresh)
            {
                earned.Remove(state.Def.Id);
            }

            IReadOnlyList<AchievementState> page = AchievementNews.InPageOrder(save, earned);
            var last = new List<AchievementState>();
            for (int i = 0; i < Math.Min(count, earned.Count); i++)
            {
                last.Add(page[i]);
            }

            return last;
        }

        /// <summary>The memories of events finished before the profile kept them (<see cref="EventMemories.Find"/>), found when a profile is loaded.</summary>
        public void Find()
        {
            bool found = false;
            foreach (MakeoverSession session in new MakeoverSession[] { _app.Rooftop, _app.EarthDay })
            {
                if (MemoryCatalog.ById(session.Plan.EventId) != null)
                {
                    found |= EventMemories.Find(_app.Meta.Save, session.Plan.EventId, session.Plan.GrandReward, session.Game.Finale == MakeoverFinale.Completed || session.Game.Run > 1);
                }
            }

            if (found)
            {
                Persist();
            }

            Refresh();
        }

        // ---- The profile's pages ----

        /// <summary>When the profile opened (its plaques come up from then; a return from their pages shows them at once), and when the seen achievements began to give way (below 0: not).</summary>
        public float ProfileAt { get; private set; } = -10f;

        public float SwapAt { get; private set; } = -1f;

        /// <summary>The achievements that were new on the last visit to their page (they give way on the plaque after it).</summary>
        public IReadOnlyList<AchievementState> Before { get; private set; } = Array.Empty<AchievementState>();

        /// <summary>The goals that stood beside them.</summary>
        public IReadOnlyList<AchievementState> BeforeFill { get; private set; } = Array.Empty<AchievementState>();

        /// <summary>The achievements' page on this visit: its order, the ones that wear the ribbon, how far it is scrolled.</summary>
        public IReadOnlyList<AchievementState> Page { get; private set; } = Array.Empty<AchievementState>();

        public HashSet<string> VisitFresh { get; } = new HashSet<string>(StringComparer.Ordinal);

        public float AwardsScroll { get; set; }

        public float LaneScroll { get; set; }

        /// <summary>The profile opened from Home.</summary>
        public void ProfileOpened()
        {
            Refresh();
            ProfileAt = _app.Now;
            SwapAt = -1f;
            Before = Array.Empty<AchievementState>();
            BeforeFill = Before;
            if (Step == MemoryGuideStep.None && Memories.Count > 0 && EventMemories.GuideWaits(_app.Meta.Save))
            {
                // The player was quicker than the first step: the guide goes on from here.
                EventMemories.GuideBegun(_app.Meta.Save);
                Persist();
                Step = MemoryGuideStep.Avatar;
            }

            if (Step == MemoryGuideStep.Avatar)
            {
                Go(MemoryGuideStep.Plaque, MemoryLaneLook.PlaqueStepAt);
            }
        }

        /// <summary>Back on the profile from one of its pages.</summary>
        public void ProfileReturned(bool fromAwards)
        {
            Refresh();
            ProfileAt = _app.Now - 10f;
            SwapAt = fromAwards && Before.Count > 0 ? _app.Now : -1f;
        }

        /// <summary>The achievements' page opened: what is new is seen from now on, its ribbons stay for this visit.</summary>
        public void AwardsOpened()
        {
            Refresh();
            Before = Fresh;
            BeforeFill = Fill;
            VisitFresh.Clear();
            foreach (AchievementState state in Fresh)
            {
                VisitFresh.Add(state.Def.Id);
            }

            Page = AchievementNews.InPageOrder(_app.Meta.Save, VisitFresh);
            AwardsScroll = 0f;
            if (AchievementNews.MarkSeen(_app.Meta.Save))
            {
                Persist();
            }

            Refresh();
        }

        /// <summary>Memory Lane's page opened: its plaque's "!" goes; a photo's own ribbon stays until it is opened.</summary>
        public void LaneOpened()
        {
            LaneScroll = 0f;
            if (EventMemories.MarkSeen(_app.Meta.Save))
            {
                Persist();
            }

            Refresh();
            if (Step == MemoryGuideStep.Plaque)
            {
                Go(MemoryGuideStep.View, MemoryLaneLook.ViewStepAt);
            }
        }

        // ---- The open photo ----

        /// <summary>The open photo's memory, when it began to grow (its big picture may still be decoding before) and when it began to close (below 0: not).</summary>
        public int PhotoIndex { get; private set; } = -1;

        public float PhotoAt { get; private set; } = -1f;

        public float PhotoClosingAt { get; private set; } = -1f;

        private float _photoAskedAt;

        /// <summary>Whether the photo has left its card.</summary>
        public bool PhotoOut => PhotoAt >= 0f;

        /// <summary>The longest wait for the big picture before the photo opens anyway.</summary>
        private const float PhotoWait = 0.8f;

        public void PhotoOpened(int index)
        {
            PhotoIndex = index;
            PhotoAt = -1f;
            PhotoClosingAt = -1f;
            _photoAskedAt = _app.Now;
        }

        /// <summary>The close, or the system back: the photo goes back into its card. False while it is on its way already.</summary>
        public bool ClosePhoto()
        {
            if (PhotoClosingAt >= 0f || PhotoAt < 0f || _app.Now - PhotoAt < MemoryLaneLook.CloseShows)
            {
                return false;
            }

            PhotoClosingAt = _app.Now;
            return true;
        }

        private void TickPhoto(IPainter p)
        {
            if (!_app.IsOpen(Overlay.MemoryPhoto) || PhotoIndex < 0 || PhotoIndex >= Memories.Count)
            {
                return;
            }

            if (PhotoAt < 0f && (Ready(p, Memories[PhotoIndex].Def) || _app.Now - _photoAskedAt >= PhotoWait))
            {
                PhotoAt = _app.Now;
                string id = Memories[PhotoIndex].Def.Id;
                bool changed = EventMemories.MarkOpened(_app.Meta.Save, id);

                // Whoever has opened a photo, led by the guide or alone, needs no guide any more.
                changed |= EventMemories.GuideDone(_app.Meta.Save);

                if (changed)
                {
                    Persist();
                }

                Refresh();
            }

            if (PhotoClosingAt >= 0f && _app.Now - PhotoClosingAt >= MemoryLaneLook.CloseSeconds)
            {
                PhotoIndex = -1;
                PhotoAt = -1f;
                PhotoClosingAt = -1f;
                _app.MemoryClosed();
            }
        }

        /// <summary>Asks for a memory's big picture and its background without holding the page; whether they are there.</summary>
        public static bool Ready(IPainter p, MemoryDef def)
        {
            bool ready = false;
            Transient(p, () => ready = p.SpriteSize(PainterBase.DecorPrefix + MemoryCatalog.Photo(def)) != null
                & p.SpriteSize(PainterBase.DecorPrefix + MemoryCatalog.Blur(def)) != null & p.SpriteSize(PainterBase.DecorPrefix + def.Stamp) != null);
            return ready;
        }

        private static void Transient(IPainter p, Action draw)
        {
            if (p is ITransientPictures passing)
            {
                passing.Transient(draw);
            }
            else
            {
                draw();
            }
        }

        // ---- The photo's flight ----

        /// <summary>The memory on its way from the finished scene into the avatar, or null.</summary>
        public MemoryDef? Flying { get; private set; }

        private float _collectedAt;
        private float _takenAt = -1f;
        private float _swell = 1f;
        private float _drifted = -1f;

        /// <summary>Seconds since the picture was taken (below 0 while the finished scene still stands).</summary>
        public float FlightTime => Flying == null || _takenAt < 0f ? -1f : _app.Now - _takenAt;

        /// <summary>Whether the finished scene covers the whole screen: Home comes up under it, drawn for its pictures only.</summary>
        public bool Covers => Flying != null && _takenAt < 0f && _app.Now - _collectedAt >= MemoryLaneLook.SharpSeconds;

        /// <summary>A makeover's grand chest was collected: its launch is kept, the guide is owed, and its picture sets out for the profile. False for an event without a memory (its page then goes back to its scene).</summary>
        public bool Collected(string eventId)
        {
            MemoryDef? def = MemoryCatalog.ById(eventId);
            if (def == null)
            {
                return false;
            }

            EventMemories.Keep(_app.Meta.Save, def.Id, DateTime.UtcNow);
            EventMemories.OweGuide(_app.Meta.Save);
            Persist();
            Refresh();
            Flying = def;
            _collectedAt = _app.Now;
            _takenAt = -1f;
            _drifted = -1f;
            return true;
        }

        /// <summary>
        /// Moves the flight on: the scene sharp over the page, then Home entered under it and drawn for its pictures until they are made
        /// (<see cref="MemoryLaneLook.HoldSeconds"/> at least, <see cref="MemoryLaneLook.LongestHold"/> at most), then the picture is taken.
        /// </summary>
        public void Tick(IPainter p)
        {
            TickPhoto(p);
            AskAhead(p);
            if (Flying != null && _takenAt < 0f)
            {
                float since = _app.Now - _collectedAt;
                if (since >= MemoryLaneLook.SharpSeconds)
                {
                    _app.HomeUnderMemory();
                    // The white photo's own pictures too (the scene is drawn over this).
                    Transient(p, () => MemoryLane.Small(p, Flying, new PhotoPlace(p.Width / 2f, p.Height / 2f, p.Width * 0.3f, 0f)));
                    bool made = _app.DrawHomeAhead(p);
                    if ((since >= MemoryLaneLook.HoldSeconds && made) || since >= MemoryLaneLook.LongestHold)
                    {
                        _takenAt = _app.Now;
                        _swell = MemoryLaneLook.Swell(since - MemoryLaneLook.SharpSeconds);
                        _app.Sound.Play(SoundCue.Click);
                    }
                }
            }
            else if (Flying != null && (FlightTime >= MemoryLaneLook.FlightSeconds || _app.Screen != Screen.Home))
            {
                Flying = null;
            }

            // Whatever makes something new is saved with it, so an idle Home counts nothing again.
            if (_app.Screen == Screen.Home && _app.Meta.SaveVersion != _readVersion)
            {
                Refresh();
            }

            TickGuide();
        }

        private bool _pagesWarmed;
        private MemoryDef? _photoWarmed;

        /// <summary>
        /// The pictures of the way asked for ahead, so nothing on it holds the page: an event's big picture while its grand chest waits
        /// or is open, the profile and its pages while the photo flies, the big photos on Memory Lane.
        /// </summary>
        private void AskAhead(IPainter p)
        {
            foreach ((Overlay overlay, MakeoverSession session) in new (Overlay, MakeoverSession)[] { (Overlay.MiniGameRooftop, _app.Rooftop), (Overlay.MiniGameEarthDay, _app.EarthDay) })
            {
                if (_app.IsOpen(overlay) && session.Game.Finale is MakeoverFinale.Closed or MakeoverFinale.Opened && MemoryCatalog.ById(session.Plan.EventId) is MemoryDef def)
                {
                    Ready(p, def);
                    if (_photoWarmed != def && p is IPictureWarmer { WarmsPictures: true } early)
                    {
                        _photoWarmed = def;
                        early.Warm(() => MemoryLane.Small(p, def, new PhotoPlace(p.Width / 2f, p.Height / 2f, p.Width * 0.3f, 0f)));
                    }
                }
            }

            if (Flying == null)
            {
                _pagesWarmed = false;
            }
            else if (!_pagesWarmed && FlightTime >= MemoryLaneLook.ShrunkAt && p is IPictureWarmer { WarmsPictures: true } warmer)
            {
                _pagesWarmed = true;
                warmer.Warm(() => WarmPages(p));
            }

            if (_app.Screen == Screen.Achievements)
            {
                AskBadges(p);
            }

            if (_app.Screen == Screen.Memories)
            {
                foreach ((MemoryDef memory, _) in Memories)
                {
                    Ready(p, memory);
                }
            }
        }

        /// <summary>Every achievement's medal asked for without holding the page: the rows under the screen's edge come up ready.</summary>
        private static void AskBadges(IPainter p) => Transient(p, () =>
        {
            foreach (AchievementDef def in Achievements.All)
            {
                p.HasSprite(PainterBase.BadgePrefix + def.Id);
            }
        });

        /// <summary>The profile, the achievements' page and Memory Lane drawn for their pictures only.</summary>
        public void WarmPages(IPainter p)
        {
            if (Page.Count == 0)
            {
                Page = AchievementNews.InPageOrder(_app.Meta.Save, VisitFresh);
            }

            ProfileScreen.Draw(p, _app);
            AskBadges(p);
            MemoryLane.AchievementsPage(p, _app);
            MemoryLane.Page(p, _app);
        }

        /// <summary>A tap while the photo hangs over Home: it flies at once.</summary>
        private void Hurry()
        {
            if (FlightTime >= MemoryLaneLook.ShrunkAt && FlightTime < MemoryLaneLook.FlyAt)
            {
                // The drift it has reached goes on from there: no jump.
                _drifted = MemoryLaneLook.Drift(FlightTime);
                _takenAt = _app.Now - MemoryLaneLook.FlyAt;
            }
        }

        /// <summary>The finished scene over the event's page or alone on the screen.</summary>
        public void DrawScene(IPainter p)
        {
            if (Flying == null)
            {
                return;
            }

            float since = _app.Now - _collectedAt, alpha = Kit.Ease(MemoryLaneLook.In(since, 0.05f, MemoryLaneLook.SharpSeconds - 0.05f)), swell = MemoryLaneLook.Swell(since - MemoryLaneLook.SharpSeconds);
            p.Mark(MemoryLaneLook.FlightSlot);
            MemoryLane.Backdrop(p, Flying, alpha, 0f);
            p.PushAlpha(alpha);
            Picture(p, Flying, Box.FromCenter(p.Width / 2f, p.Height / 2f, p.Width * swell, p.Width * swell * MemoryLaneLook.PhotoAspect));
            p.PopAlpha();
            p.Hit(new Box(0f, 0f, p.Width, p.Height), () => { });
        }

        /// <summary>The photo over Home: taken with a soft flash, hanging, flying into the avatar, gone with a ring and sparkles.</summary>
        public void DrawFlight(IPainter p)
        {
            if (Flying == null || FlightTime < 0f)
            {
                return;
            }

            float w = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets).Width, t = FlightTime;
            var screen = new Box(0f, 0f, p.Width, p.Height);
            Box avatar = Avatar(p);
            MemoryFlightPose pose = MemoryLaneLook.Flight(t, p.Width, p.Height, w, avatar, _swell, _drifted);
            p.Mark(MemoryLaneLook.FlightSlot);
            if (pose.Home < 1f)
            {
                MemoryLane.Backdrop(p, Flying, 1f - pose.Home, 0f);
            }

            p.FillRect(screen, C.SketchVeil.WithAlpha(pose.Veil));
            if (t < MemoryLaneLook.LandAt)
            {
                for (int i = 0; i < 6; i++)
                {
                    (float x, float y, float size) = MemoryLaneLook.Trail(i, pose.Travel, t, p.Width, p.Height, w, avatar);
                    if (size > 0f)
                    {
                        p.Shape("fx.sparkle", Box.FromCenter(x, y, size, size), i % 2 == 0 ? C.PetalCenter : Rgba.White);
                    }
                }

                Fly(p, Flying, pose, w);
            }
            else
            {
                float ring = MemoryLaneLook.In(t, MemoryLaneLook.LandAt, 0.45f);
                if (ring < 1f)
                {
                    p.StrokeRound(avatar.Inset(-w * 0.05f * Kit.Ease(ring)), w * 0.05f, w * 0.014f * (1f - ring), C.GardenGlow.WithAlpha(0.95f * (1f - ring)));
                }

                Kit.SparkleBurst(p, avatar.CenterX, avatar.CenterY, avatar.Width * 0.62f, t - MemoryLaneLook.LandAt);
            }

            if (pose.Flash > 0f)
            {
                p.FillRect(screen, Rgba.White.WithAlpha(pose.Flash));
            }

            p.Hit(screen, Hurry);
        }

        /// <summary>The whole picture at its size and tilt, its white paper with the event's name growing round it.</summary>
        private static void Fly(IPainter p, MemoryDef def, MemoryFlightPose pose, float w)
        {
            float rim = pose.Wide * 0.055f * pose.Paper, foot = pose.Wide * 0.19f * pose.Paper, pictureWidth = pose.Wide - (2f * rim), pictureHeight = pictureWidth * MemoryLaneLook.PhotoAspect;
            Box card = Box.FromCenter(pose.X, pose.Y, pose.Wide, pictureHeight + rim + foot);
            var picture = new Box(card.Left + rim, card.Top + rim, card.Right - rim, card.Top + rim + pictureHeight);
            p.PushAlpha(pose.Alpha);
            p.PushRotate(pose.Turn, pose.X, pose.Y);
            if (pose.Paper > 0.02f)
            {
                MemoryLane.Paper(p, def, new PhotoShape(card, picture, new Box(0f, 0f, 1f, 1f), pose.Turn, pose.Wide * 0.035f * pose.Paper), w);
            }
            else
            {
                Picture(p, def, picture);
            }

            float name = MemoryLaneLook.In(pose.Paper, 0.6f, 0.4f);
            if (name > 0f)
            {
                p.PushAlpha(name);
                MemoryLane.Label(p, new Box(card.Left + rim, picture.Bottom, card.Right - rim, card.Bottom), PlaytestText.T(def.NameKey), MemoryLane.White(def.Deep), share: 0.62f);
                p.PopAlpha();
            }

            p.PopTransform();
            p.PopAlpha();
        }

        private static void Picture(IPainter p, MemoryDef def, Box box)
        {
            string name = PainterBase.DecorPrefix + MemoryCatalog.Photo(def);
            if (p.SpriteSize(name) != null)
            {
                p.Sprite(name, box);
            }
        }

        private static Box Avatar(IPainter p) => HomeScreen.AvatarBox(p, ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p)));

        // ---- The guide ----

        /// <summary>The guide's step now, and when it comes on (its page is seen first).</summary>
        public MemoryGuideStep Step { get; private set; }

        public float StepAt { get; private set; }

        /// <summary>How long Home rests before the guide begins.</summary>
        private const float QuietSeconds = 0.25f;

        private void Go(MemoryGuideStep step, float wait)
        {
            Step = step;
            StepAt = _app.Now + wait;
            StepShown = false;
        }

        /// <summary>The prototype's start over in an event: its guide may be seen again.</summary>
        public void ForgetGuide()
        {
            Step = MemoryGuideStep.None;
            EventMemories.ForgetGuide(_app.Meta.Save);
            Persist();
        }

        /// <summary>The guide begins on a quiet Home (no card, no loading, no hand-out, no flight); a step whose page is gone ends it, to begin again from the avatar.</summary>
        private void TickGuide()
        {
            bool home = _app.Screen == Screen.Home && _app.Overlays.Count == 0;
            bool stands = Step switch
            {
                MemoryGuideStep.Avatar => home,
                MemoryGuideStep.Plaque => _app.Screen == Screen.Profile && _app.Overlays.Count == 0,
                MemoryGuideStep.View => _app.Screen == Screen.Memories && _app.Overlays.Count == 0,
                _ => true,
            };
            if (!stands)
            {
                Step = MemoryGuideStep.None;
            }

            bool quiet = home && Step == MemoryGuideStep.None && Flying == null && !_app.Transitioning && !_app.SplashOpening && _app.HomeReward == null && _app.HeroMenu == null && _app.Team.Menu < 0 && !_app.BubbleTuner
                && Memories.Count > 0 && EventMemories.GuideWaits(_app.Meta.Save);
            if (!quiet)
            {
                _quietSince = -1f;
                return;
            }

            if (_quietSince < 0f)
            {
                _quietSince = _app.Now;
            }
            else if (_app.Now - _quietSince >= QuietSeconds)
            {
                _quietSince = -1f;
                EventMemories.GuideBegun(_app.Meta.Save);
                Persist();
                Go(MemoryGuideStep.Avatar, 0.2f);
            }
        }

        /// <summary>The step over its page: everything dark but the lit place, the ring, the message, the owner's glove; only the lit place takes a tap.</summary>
        public void DrawGuide(IPainter p)
        {
            if (Step == MemoryGuideStep.None)
            {
                return;
            }

            // Nothing else is tapped from the moment a step's page opens.
            p.Hit(new Box(0f, 0f, p.Width, p.Height), () => { });
            float since = _app.Now - StepAt;
            (MemoryStep step, Box? alert, Action act) = Now(p);
            if (p is IPictureWarmer { WarmsPictures: true } warmer && !StepShown)
            {
                // Its dark is a picture of its own: made before the step comes on, or the page would stop for it.
                warmer.Warm(() => GuidePainter.Memory(p, step, PlaytestText.T(step.Key), 1f));
                if (since >= 0f && since < LongestStepWait && warmer.WarmProgress < 1f)
                {
                    return;
                }

                StepAt = Math.Max(StepAt, since >= 0f ? _app.Now : StepAt);
                since = _app.Now - StepAt;
            }

            if (since < 0f)
            {
                return;
            }

            StepShown = true;
            GuidePainter.Memory(p, step, PlaytestText.T(step.Key), since);
            if (alert is Box badge)
            {
                // The "!" stands on the lit place's corner: over the dark, not half under it.
                p.PushAlpha(Visuals.Clamp01(since / GuidePainter.FadeSeconds));
                Kit.AlertBadge(p, badge);
                p.PopAlpha();
            }

            p.Hit(step.Ring, act);
        }

        private MemoryStep? _left;

        /// <summary>The last step's dark under the photo that View has opened: it stays while the picture is awaited and fades as the photo grows, so the page never flashes up between them.</summary>
        public void DrawLeft(IPainter p)
        {
            float shown = _left == null ? 0f : PhotoAt < 0f ? 1f : 1f - MemoryLaneLook.In(_app.Now - PhotoAt, 0f, MemoryLaneLook.OpenSeconds);
            if (_left == null || shown <= 0f || PhotoClosingAt >= 0f)
            {
                _left = null;
                return;
            }

            p.PushAlpha(shown);
            GuidePainter.Memory(p, _left, PlaytestText.T(_left.Key), _app.Now - StepAt);
            p.PopAlpha();
        }

        /// <summary>Whether the step has come on (its dark made, its place taking the tap).</summary>
        public bool StepShown { get; private set; }

        /// <summary>The longest a step waits for its dark to be made.</summary>
        private const float LongestStepWait = 1.5f;

        /// <summary>The step as it lies on this screen, the "!" beside it, and what its tap does.</summary>
        private (MemoryStep Step, Box? Alert, Action Act) Now(IPainter p)
        {
            ProfilePageRegions page = ProfilePageLook.Page(p.Width, p.Height, p.Insets);
            switch (Step)
            {
                case MemoryGuideStep.Avatar:
                    Box avatar = Avatar(p);
                    return (MemoryLaneLook.AvatarStep(p.Width, p.Height, p.Insets, avatar), MemoryLaneLook.AvatarAlert(avatar, page.W), _app.OpenProfile);
                case MemoryGuideStep.Plaque:
                    PlaqueRegions lane = MemoryLane.Layout(p, _app, page).Memories;
                    return (MemoryLaneLook.PlaqueStep(p.Width, p.Height, p.Insets, lane, NewIndex), lane.Alert, _app.OpenMemories);
                default:
                    int index = NewIndex;
                    MemoryStep view = MemoryLaneLook.ViewStep(p.Width, p.Height, p.Insets, MemoryLaneLook.Card(page, index, LaneScroll));
                    return (view, null, () =>
                    {
                        _left = view;
                        Step = MemoryGuideStep.None;
                        _app.OpenMemory(index);
                    });
            }
        }

        // ---- The frames ----

        /// <summary>Whether something quick is moving (the photo, a page's pieces coming in): every frame is drawn.</summary>
        public bool Fast => Flying != null || Step != MemoryGuideStep.None
            || (_app.Screen == Screen.Profile && (_app.Now - ProfileAt < 1.3f || (SwapAt >= 0f && _app.Now - SwapAt < MemoryLaneLook.SwapAt + MemoryLaneLook.SwapSeconds + 0.1f)))
            || (_app.IsOpen(Overlay.MemoryPhoto) && (PhotoAt < 0f || PhotoClosingAt >= 0f || _app.Now - PhotoAt < MemoryLaneLook.ShineAt + MemoryLaneLook.ShineSeconds + 0.1f));

        /// <summary>Whether only a new thing breathes on the profile (its light, its ribbon, the "!"): the calm rate does.</summary>
        public bool Breathing => _app.Screen == Screen.Profile && _app.Overlays.Count == 0 && (Fresh.Count > 0 || MemoryNews);

        /// <summary>The system back while the photo flies or the guide leads on a page: it waits (on Home it leaves the app as always).</summary>
        public bool HoldsBack => Flying != null || Step == MemoryGuideStep.Plaque || Step == MemoryGuideStep.View;
    }
}
