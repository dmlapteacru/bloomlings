using System;
using System.Collections.Generic;
using System.IO;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The Bloom Pass' season in the playtest (the owner's mockup of 2026-12-20): the kit's <see cref="BloomPassGame"/>, kept in the
    /// data folder (<c>bloom-pass.txt</c>, written whole and swapped in with a <c>.bak</c>, as Treasure Trail's), its season fourteen
    /// days from the first open (a new launch once it is over), the hearts a win gives, the premium pass bought through the purchase
    /// confirmation (the playtest's local purchase), and each reward credited once through the save's grant ledger
    /// (<see cref="EventRewards"/>, under <see cref="BloomPassGame.RewardKey"/>) before it is marked claimed.
    /// </summary>
    public sealed class BloomPassSession
    {
        /// <summary>The state's file in the data folder.</summary>
        public const string FileName = "bloom-pass.txt";

        /// <summary>No time yet.</summary>
        public const float Never = float.MinValue;

        private readonly string? _folder;
        private readonly Dictionary<int, float> _claimedAt = new Dictionary<int, float>();
        private DesignApp? _app;
        private int _timerSeconds = -1;
        private string _timerText = string.Empty;

        public BloomPassSession(string? folder)
        {
            _folder = folder;
            string[]? lines = EventFile.Read(folder, FileName, read => BloomPassGame.Parse(read) != null);
            Game = (lines != null ? BloomPassGame.Parse(lines) : null) ?? new BloomPassGame(BloomPassPlan.Season + ".1", 0L);
        }

        /// <summary>The season's state.</summary>
        public BloomPassGame Game { get; private set; }

        /// <summary>When the premium pass was unlocked on the app's clock (its padlocks springing open), or <see cref="Never"/>.</summary>
        public float UnlockAt { get; private set; } = Never;

        /// <summary>
        /// The page's opening after hearts came in (the owner's word of 2026-12-21; <see cref="BloomPassOpening"/>), or null when
        /// it shows everything already; its time runs from <see cref="OpeningAt"/> on the app's clock.
        /// </summary>
        public BloomPassOpening? Opening { get; private set; }

        /// <summary>When the opening started on the app's clock.</summary>
        public float OpeningAt { get; private set; } = Never;

        /// <summary>Whether the opening is still playing at <paramref name="now"/> (Claims and the rows' drag wait; a tap skips it).</summary>
        public bool Playing(float now) => Opening != null && !Opening.Done(now - OpeningAt);

        /// <summary>The page opens at <paramref name="now"/>: its opening plays the hearts not seen yet, if any.</summary>
        public void Open(float now)
        {
            Opening = Game.Unseen ? new BloomPassOpening(Game.Seen, Game.Points, BloomPassPlan.PointsPerTier, BloomPassPlan.Tiers.Count) : null;
            OpeningAt = now;
            _openingSounds = null;
            if (!(Opening is BloomPassOpening o))
            {
                return;
            }

            // Its sounds: each burst of the bar, the padlock clicking open, the new one stamped on its coin.
            _openingSounds = new MomentSounds();
            foreach (BloomPassFill fill in o.Fills)
            {
                if (fill.Burst)
                {
                    _openingSounds.Add(now + fill.End, SoundCue.Clear);
                }
            }

            if (o.Crossed > 0 && o.HadLine)
            {
                _openingSounds.Add(now + o.TopAt - 0.07f, SoundCue.Key);
            }

            if (o.Crossed > 0 && o.HasLine)
            {
                _openingSounds.Add(now + o.StampedAt, SoundCue.Click);
            }
        }

        /// <summary>The opening's sounds due now, each once.</summary>
        internal void PlayOpening(float now)
        {
            while (Opening != null && _openingSounds != null && _openingSounds.Next(now, out SoundCue cue))
            {
                _app?.Sound.Play(cue);
            }
        }

        private MomentSounds? _openingSounds;

        /// <summary>The show of the reward claimed last (<see cref="RewardShow"/>; the owner's word and recording of 2026-12-28), or null once it is over.</summary>
        public RewardShow? Show { get; private set; }

        /// <summary>The page is left, or its show is over: what was claimed is credited long since.</summary>
        public void EndShow() => Show = null;

        /// <summary>A tap on a Claim: <see cref="Claim"/>, and the reward's show over the page.</summary>
        public void ClaimWithShow(int tier, BloomPassTrack track, float now)
        {
            if (_app == null)
            {
                return;
            }

            long coins = _app.ShownPetals;
            AvatarItem avatar = _app.Meta.Profile.Avatar;
            if (Claim(tier, track, now))
            {
                Show = BloomPassScreen.ShowOf(BloomPassScreen.RewardOf(tier, track), now, coins, avatar);
            }
        }

        /// <summary>The page has shown every heart (its opening played or was skipped, or the page closed): written once.</summary>
        public void SeenAll()
        {
            Opening = null;
            if (Game.Unseen)
            {
                Game.MarkSeen();
                Save();
            }
        }

        /// <summary>When the test failed writes (the preview's broken disk).</summary>
        public bool FailWrites { get; set; }

        /// <summary>Ties the session to the app (its rewards, its sound, its purchase).</summary>
        public void Attach(DesignApp app) => _app = app;

        /// <summary>The season at <paramref name="localNow"/>: started (fourteen days from now) on the first open, a new launch once it is over.</summary>
        public void Ensure(DateTime localNow)
        {
            DateTime utc = localNow.ToUniversalTime();
            if (Game.EndsUtcTicks == 0)
            {
                Game.StartAt(utc);
                Save();
            }
            else if (Game.Expired(utc))
            {
                NewSeason(localNow);
            }
        }

        /// <summary>A new launch: the next season id, a clean state (the dev row's new profile, a season over).</summary>
        public void NewSeason(DateTime localNow)
        {
            string id = Game.Season;
            int dot = id.LastIndexOf('.');
            int n = dot > 0 && int.TryParse(id.Substring(dot + 1), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out int k) ? k : 1;
            Game = new BloomPassGame(BloomPassPlan.Season + "." + (n + 1).ToString(System.Globalization.CultureInfo.InvariantCulture), 0L);
            Game.StartAt(localNow.ToUniversalTime());
            UnlockAt = Never;
            Opening = null;
            Show = null;
            _claimedAt.Clear();
            Save();
        }

        /// <summary>The season's time left at <paramref name="localNow"/>, its text made again only once a second.</summary>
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

        /// <summary>Adds hearts (a win's; the bar's heart, the prototype's test, adds ten).</summary>
        public void AddHearts(int count)
        {
            Game.AddPoints(count);
            Save();
        }

        /// <summary>
        /// Claims tier <paramref name="tier"/>'s reward on <paramref name="track"/>: credited first under its key (once: a repeated
        /// claim after a failed write finds its ledger entry), then marked claimed and the state written. False when nothing was claimed.
        /// </summary>
        public bool Claim(int tier, BloomPassTrack track, float now)
        {
            if (Game.CanClaim(tier, track) != BloomPassClaim.Claimed || _app == null)
            {
                return false;
            }

            BloomPassTier t = BloomPassPlan.Tiers[tier - 1];
            BloomPassReward reward = track == BloomPassTrack.Free ? t.Free : t.Premium;
            string key = Game.RewardKey(_app.Meta.Save.LocalPlayerId, tier, track);
            try
            {
                _app.Meta.Events.Credit(key, key, reward.Coins, reward.Boosters, reward.Avatar);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // The save in memory holds it once; the next tap finds its ledger entry and only marks it claimed.
                _app.HomeToast(PlaytestText.T("bloompass.not_saved"));
                return false;
            }

            Game.Claim(tier, track);
            _claimedAt[Index(tier, track)] = now;
            Save();
            _app.Sound.Play(SoundCue.Clear);
            return true;
        }

        /// <summary>When tier <paramref name="tier"/>'s reward on <paramref name="track"/> was claimed this run, or <see cref="Never"/>.</summary>
        public float ClaimedAt(int tier, BloomPassTrack track) => _claimedAt.TryGetValue(Index(tier, track), out float at) ? at : Never;

        /// <summary>Unlocks the premium pass (after its purchase), its padlocks springing open from <paramref name="now"/>.</summary>
        public bool Unlock(float now)
        {
            if (!Game.Unlock())
            {
                return false;
            }

            UnlockAt = now;
            Save();
            return true;
        }

        private static int Index(int tier, BloomPassTrack track) => (tier * 2) + (track == BloomPassTrack.Premium ? 1 : 0);

        /// <summary>Writes the state (whole, then swapped in with the last one kept beside it); false when it could not be written.</summary>
        private bool Save() => EventFile.Write(_folder, FileName, Game.Format(), FailWrites);
    }

    /// <summary>
    /// The Bloom Pass page (the owner's mockup "Bloom Pass · Sweet Hearts" and his pictures of 2026-12-20: "we need a golden pass";
    /// "through a bubble, the bubble opens the pass's full page"; the kit's <see cref="BloomPassLook"/>): his header scene with the
    /// game's blue (i) and red round close, his logo and the time left; the cream panel with the hearts bar (his heart, the game's
    /// channel in pink, the next tier's gold node); his red well with "Free", "Premium" and the green price pill over the two rows,
    /// the track with the tiers' nodes, each tier a cream free card and a gold premium card (the game's check once claimed, the
    /// album's padlock while premium is locked, a soft glow and the green Claim while it can be claimed). Its (i) is the explainer.
    /// </summary>
    public static class BloomPassScreen
    {
        /// <summary>The Home bubble's key (the win's hearts fly into it).</summary>
        public const string BubbleKey = "bloompass";

        public static readonly string Header = PainterBase.DecorPrefix + OwnerPictures.BloomPassHeaderFile;

        public static readonly string Well = PainterBase.DecorPrefix + OwnerPictures.BloomPassWellFile;

        public static readonly string Logo = PainterBase.DecorPrefix + OwnerPictures.BloomPassLogo;

        public static readonly string Ticket = PainterBase.DecorPrefix + OwnerPictures.BloomPassBubble;

        private static readonly string s_freeCard = PainterBase.DecorPrefix + OwnerPictures.BloomPassFreeCard;

        /// <summary>A button under the explainer: it does nothing there, but keeps its look (none would grey it).</summary>
        private static readonly Action s_covered = () => { };

        /// <summary>The page laid out now: its rows scrolled where the player left them, or to the tier being earned.</summary>
        public static BloomPassRegions Regions(IPainter p, DesignApp app)
        {
            BloomPassSession s = app.Pass;
            BloomPassGame g = s.Game;
            int count = BloomPassPlan.Tiers.Count;
            BloomPassOpening? o = s.Opening;
            if (o != null)
            {
                // The opening: the rows as last seen, then on their way up to the new tier being earned.
                float t = app.Now - s.OpeningAt;
                BloomPassRegions rows = BloomPassLook.Layout(p.Width, p.Height, p.Insets, count, o.RowsReached(t));
                float from = BloomPassLook.Focus(rows, Math.Min(count, o.FromReached + 1) - 1);
                float to = BloomPassLook.Focus(rows, Math.Min(count, o.ToReached + 1) - 1);
                return BloomPassLook.Layout(p.Width, p.Height, p.Insets, count, o.RowsReached(t), from + ((to - from) * o.ScrollShare(t)));
            }

            BloomPassRegions unscrolled = BloomPassLook.Layout(p.Width, p.Height, p.Insets, count, g.Reached);
            float scroll = app.PassScroll ?? BloomPassLook.Focus(unscrolled, g.Current - 1);
            return BloomPassLook.Layout(p.Width, p.Height, p.Insets, count, g.Reached, scroll);
        }

        /// <summary>The tiers the rows show reached now (on an opening those the boundary has passed).</summary>
        private static int RowsReached(DesignApp app) =>
            app.Pass.Opening is BloomPassOpening o ? o.RowsReached(app.Now - app.Pass.OpeningAt) : app.Pass.Game.Reached;

        /// <summary>The page.</summary>
        public static void Draw(IPainter p, DesignApp app, float since)
        {
            BloomPassSession s = app.Pass;
            if (s.Opening is BloomPassOpening done && done.Done(app.Now - s.OpeningAt))
            {
                s.SeenAll();
            }

            s.PlayOpening(app.Now);
            BloomPassRegions r = Regions(p, app);
            bool shows = s.Show != null && s.Show.Covers(app.Now);
            bool live = !app.DrawingCovered && !shows;
            bool playing = s.Playing(app.Now);
            p.Mark("ui.bloompass");
            p.FillRect(new Box(0f, 0f, p.Width, p.Height), C.BloomPassWell);

            // While the opening plays a tap on the page skips it to its end (its Claims then take taps).
            p.Hit(new Box(0f, 0f, p.Width, p.Height), playing && live ? s.SeenAll : (Action)(() => app.CardTip.Close(app.Now)));
            HeaderScene(p, r);
            Panel(p, r);
            Bar(p, app, r, since, live);
            WellAndRows(p, app, r, since, live, playing);
            BarSparkles(p, r.Bar, UiRaster.ProgressWell(r.Bar), Pose(app).BurstAge);
            LogoAndTimer(p, app, r);
            Kit.InfoButton(p, r.Info.CenterX, r.Info.CenterY, r.Info.Width, live ? () => app.OpenExplainer(HowToPlay.Pass()) : (Action?)null);
            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", live ? app.CloseOverlay : (Action?)null);
            Tips(p, app, r, since);

            if (live && !playing)
            {
                // A drag over the rows scrolls them, the rows following the finger (a finger moving down shows the ones above;
                // it ran the other way until the owner's word of 2026-12-21).
                float max = r.MaxScroll, scroll = r.Scroll;
                p.VerticalScroll(r.View, dy =>
                {
                    app.CardTip.Close(app.Now);
                    app.PassScroll = Math.Max(0f, Math.Min(max, (app.PassScroll ?? scroll) - dy));
                });
            }

            Shows(p, app, r, since);
        }

        /// <summary>The claimed reward's show over the page (<see cref="RewardShowView"/>), and what the next ones will need asked for ahead while Claims wait.</summary>
        private static void Shows(IPainter p, DesignApp app, BloomPassRegions r, float since)
        {
            BloomPassSession s = app.Pass;
            if (s.Show != null)
            {
                if (!RewardShowView.Draw(p, app, s.Show))
                {
                    s.EndShow();
                }

                return;
            }

            if (p is IPictureWarmer { WarmsPictures: true } warmer)
            {
                // What an opening brings into view: asked for while its bar fills, so the rows never stop for it on their way; and always the little
                // that any opening needs, for the next one.
                warmer.Warm(() =>
                {
                    RewardShowView.AskStars(p);
                    RewardCards.AskChips(p);
                    p.HasSprite(PassDivider.Sheet);
                    for (int i = s.Opening?.FromReached ?? BloomPassPlan.Tiers.Count; i < Math.Min(BloomPassPlan.Tiers.Count, (s.Opening?.ToReached ?? 0) + RowsAhead); i++)
                    {
                        foreach (BloomPassTrack track in s_tracks)
                        {
                            BloomPassReward reward = RewardOf(i + 1, track);
                            Reward(p, reward, BloomPassLook.Card(track == BloomPassTrack.Free ? r.Free[i] : r.Premium[i], Counts(reward)).Icon);
                        }
                    }
                });
            }

            // The Claims in view: their rewards at the show's size and the places they go to.
            if (p is IPictureWarmer { WarmsPictures: true } && s.Game.Claimable > 0)
            {
                s_claims.Clear();
                for (int i = 0; i < BloomPassPlan.Tiers.Count && s_claims.Count < MostWarmed; i++)
                {
                    foreach (BloomPassTrack track in s_tracks)
                    {
                        if (s.Game.CanClaim(i + 1, track) == BloomPassClaim.Claimed && r.Free[i].Bottom > r.View.Top && r.Free[i].Top < r.View.Bottom)
                        {
                            s_claims.Add(ShowOf(RewardOf(i + 1, track), 0f, 0L, app.Meta.Profile.Avatar));
                        }
                    }
                }

                RewardShowView.Warm(p, app, s_claims);
            }
        }

        /// <summary>The rows under the new divider that may come into view (a tall phone's).</summary>
        private const int RowsAhead = 6;

        private const int MostWarmed = 8;

        private static readonly BloomPassTrack[] s_tracks = { BloomPassTrack.Free, BloomPassTrack.Premium };

        private static readonly List<RewardShow> s_claims = new List<RewardShow>();

        /// <summary>The show of <paramref name="reward"/> claimed at <paramref name="at"/>, the page's coins and avatar before it given: the reward alone, or a gift chest with what it holds.</summary>
        internal static RewardShow ShowOf(BloomPassReward reward, float at, long coins, AvatarItem avatar)
        {
            var items = new List<RewardShowItem>();
            if (reward.Kind != BloomPassRewardKind.Gift)
            {
                RewardShowPlace place = reward.Kind == BloomPassRewardKind.Coins ? RewardShowPlace.Coins : reward.Kind == BloomPassRewardKind.Avatar ? RewardShowPlace.Avatar : RewardShowPlace.Level;
                items.Add(new RewardShowItem((p, box) => Reward(p, reward, box), Amount(reward), place, reward.Kind == BloomPassRewardKind.Coins ? reward.Amount : 0));
                return new RewardShow(items, null, at, coins, avatar);
            }

            void Holds(SlingshotStage held, RewardShowPlace place, int sum) =>
                items.Add(new RewardShowItem((p, box) => SlingshotScreen.RewardIcon(p, held, box), string.Empty, place, sum, held));
            if (reward.Amount > 0)
            {
                Holds(SlingshotStage.Of(SlingshotRewardKind.Coins, reward.Amount), RewardShowPlace.Coins, reward.Amount);
            }

            if (reward.Gift is BoosterGrant grant)
            {
                foreach ((string id, int count) in new[] { (BloomPassPlan.ExtraSlot, grant.ExtraSlot), (BloomPassPlan.Shuffle, grant.Shuffle), (BloomPassPlan.Return, grant.Return), (BloomPassPlan.BloomBurst, grant.BloomBurst) })
                {
                    if (count > 0)
                    {
                        Holds(SlingshotStage.Of(SlingshotRewardKind.Booster, count, id), RewardShowPlace.Level, 0);
                    }
                }
            }

            return new RewardShow(items, ChestPlan.Pass, at, coins, avatar);
        }

        /// <summary>What a reward's count says: coins "+N", boosters "×N" (the owner's word of 2026-12-21), minutes; nothing for a gift or an avatar.</summary>
        private static string Amount(BloomPassReward reward) => reward.Kind switch
        {
            BloomPassRewardKind.Unlimited => PlaytestText.F("bloompass.minutes", reward.Amount),
            BloomPassRewardKind.Coins => PlaytestText.F("bloompass.plus", NumberText.Group(reward.Amount)),
            BloomPassRewardKind.Booster => PlaytestText.F("offer.times", NumberText.Group(reward.Amount)),
            _ => string.Empty,
        };

        /// <summary>The cards' tooltips over the page, shared with the reward popups (<see cref="RewardCards"/>; the owner's word of 2026-12-25: "in the pass too").</summary>
        private static void Tips(IPainter p, DesignApp app, BloomPassRegions r, float since)
        {
            BloomPassGame g = app.Pass.Game;
            float margin = p.U(28f);
            var room = new Box(margin, r.View.Top, p.Width - margin, r.View.Bottom);
            RewardTips.Warm(p, since, () => new[] { Held(p, BloomPassPlan.Tiers[Math.Min(BloomPassPlan.Tiers.Count, g.Current) - 1].Free), Held(p, BloomPassPlan.Tiers[BloomPassPlan.Tiers.Count - 1].Free) });
            RewardCards.Tip(p, app.CardTip, app.Now, i => Track(i) == BloomPassTrack.Free ? r.Free[(i / 2) - 1] : r.Premium[(i / 2) - 1], room, new Box(0f, r.View.Top, p.Width, r.View.Bottom),
                i => Said(g, i / 2, Track(i)),
                i => g.IsClaimed(i / 2, Track(i)) ? null : Held(p, RewardOf(i / 2, Track(i))));
        }

        /// <summary>A card's index for its tooltip: two a tier, the free one first.</summary>
        internal static int CardIndex(int tier, BloomPassTrack track) => (tier * 2) + (track == BloomPassTrack.Premium ? 1 : 0);

        private static BloomPassTrack Track(int card) => card % 2 == 0 ? BloomPassTrack.Free : BloomPassTrack.Premium;

        internal static BloomPassReward RewardOf(int tier, BloomPassTrack track) => track == BloomPassTrack.Free ? BloomPassPlan.Tiers[tier - 1].Free : BloomPassPlan.Tiers[tier - 1].Premium;

        /// <summary>What a gift chest holds: its coins, then its boosters (null: another reward).</summary>
        private static IReadOnlyList<RewardCards.Item>? Held(IPainter p, BloomPassReward reward)
        {
            if (reward.Kind != BloomPassRewardKind.Gift)
            {
                return null;
            }

            var held = new List<RewardCards.Item>();
            if (reward.Amount > 0)
            {
                held.Add(RewardCards.CoinsItem(p, reward.Amount));
            }

            if (reward.Gift is BoosterGrant boosters)
            {
                held.AddRange(RewardCards.BoosterItems(boosters));
            }

            return held;
        }

        /// <summary>What a card's tooltip says: what still stands between the player and the reward, that it waits for its Claim, or that it is taken.</summary>
        internal static string Said(BloomPassGame g, int tier, BloomPassTrack track)
        {
            bool reached = tier <= g.Reached;
            string number = NumberText.Group(tier);
            return g.IsClaimed(tier, track) ? PlaytestText.T("rewardtip.claimed")
                : track == BloomPassTrack.Premium && !g.Premium ? (reached ? PlaytestText.T("rewardtip.premium") : PlaytestText.F("rewardtip.premium_tier", number))
                : reached ? PlaytestText.T("rewardtip.ready")
                : PlaytestText.F("rewardtip.tier", number);
        }

        /// <summary>His header scene covering the page's top (its bottom kept, its middle centred); a rose gradient while it is missing.</summary>
        private static void HeaderScene(IPainter p, BloomPassRegions r)
        {
            p.Mark("ui.bloompass.header");
            Box box = r.Header.Offset(0f, 0f);
            if (p.SpriteSize(Header) is (int Width, int Height) size)
            {
                float cover = Math.Max(box.Width / size.Width, box.Height / size.Height);
                float w = size.Width * cover, h = size.Height * cover;
                p.PushClipRound(box, 0f);
                p.Sprite(Header, new Box(box.CenterX - (w / 2f), box.Bottom - h, box.CenterX + (w / 2f), box.Bottom));
                p.PopClip();
            }
            else
            {
                p.FillRoundGradient(box, 0f, C.ProgressPinkTop, C.BloomPassTrack);
            }
        }

        /// <summary>The cream panel from under the scene to the bottom, its top corners round, a warm rim along its top.</summary>
        private static void Panel(IPainter p, BloomPassRegions r)
        {
            float radius = BloomPassLook.PanelRadius * r.K;
            Box panel = new Box(r.Panel.Left, r.Panel.Top, r.Panel.Right, r.Panel.Bottom + radius);
            p.FillRound(panel.Offset(0f, -3f * r.K), radius, C.BloomPassPanelRim);
            p.FillRound(panel, radius, C.BloomPassPanel);
        }

        /// <summary>
        /// The hearts bar: the game's channel with the pink fill and "n/10" on it, his heart at its left (a tap adds ten hearts, the
        /// prototype's test, and plays them in), the next tier's gold node at its right. On an opening (the owner's word of
        /// 2026-12-21) it fills from the hearts last seen, bursting at each tier's end with a white flash, glints and stars along
        /// it, emptying and popping its node to the next tier.
        /// </summary>
        private static void Bar(IPainter p, DesignApp app, BloomPassRegions r, float since, bool live)
        {
            BloomPassSession s = app.Pass;
            BloomPassBarPose pose = Pose(app);
            p.Mark("ui.bloompass.bar");
            Box channel = r.Bar;
            Box well = UiRaster.ProgressWell(channel);
            float share = pose.Share;
            float right = share > 1e-3f ? well.Left + Math.Max(well.Height * Math.Min(1f, share * BloomPassPlan.PointsPerTier), well.Width * share) : well.Left;
            ProgressBars.ChannelAndFill(p, channel, right, ProgressTints.Pink, "ui.bloompass.bar");
            float flash = BloomPassLook.BurstFlash(pose.BurstAge);
            if (flash > 0f)
            {
                // White hot along the whole channel, the hottest at its edges (over the full bar, then over the empty one: no white veil on the dark).
                p.Mark("ui.bloompass.fx");
                float u = channel.Height;
                if (pose.Share > 0.99f)
                {
                    p.FillRound(well, well.Height / 2f, Rgba.White.WithAlpha(0.8f * flash));
                }

                for (int ring = 3; ring >= 1; ring--)
                {
                    p.StrokeRound(well.Inset(-0.04f * u), (well.Height / 2f) + (0.04f * u), 0.11f * u * ring, (ring == 1 ? Rgba.White : C.BloomPassLine).WithAlpha(flash * (ring == 1 ? 1f : 0.5f)));
                }
            }

            ProgressBars.OnBar(p, channel, channel.CenterX, well.Width, pose.Hearts + "/" + BloomPassPlan.PointsPerTier);
            RooftopRomanceScreen.Heart(p, r.Heart);
            if (live)
            {
                p.Hit(Kit.Touch(p, r.Heart), () =>
                {
                    // What was playing counts as seen; the new hearts play in from there.
                    s.SeenAll();
                    s.AddHearts(BloomPassPlan.PointsPerTier);
                    app.PassScroll = null;
                    app.CardTip.Reset();
                    s.Open(app.Now);
                });
            }

            float pop = BloomPassLook.NodePop(pose.BurstAge);
            if (flash > 0f)
            {
                float wide = r.Badge.Height * 0.5f * pop;
                p.FillCircle(r.Badge.CenterX, r.Badge.CenterY, wide * 1.14f, C.BloomPassLine.WithAlpha(flash));
                p.StrokeCircle(r.Badge.CenterX, r.Badge.CenterY, wide * (1.05f + (0.55f * Motion.Out(pose.BurstAge / BloomPassLook.BurstSeconds))), wide * 0.16f, C.BloomPassLine.WithAlpha(flash));
            }

            Node(p, r.Badge.Scale(pop, pop), pose.Node, pose.NodeReached ? BloomPassRowState.Reached : BloomPassRowState.Current);
        }

        /// <summary>What the bar shows now: the opening's pose, or the hearts toward the tier being earned.</summary>
        private static BloomPassBarPose Pose(DesignApp app)
        {
            BloomPassSession s = app.Pass;
            BloomPassGame g = s.Game;
            return s.Opening is BloomPassOpening o
                ? o.Bar(app.Now - s.OpeningAt)
                : new BloomPassBarPose(g.InTier / (float)BloomPassPlan.PointsPerTier, g.InTier, g.Current, g.Complete, -1f);
        }

        /// <summary>The burst's white glints and the profile frames' four-pointed stars thrown up and down along the bar.</summary>
        private static void BarSparkles(IPainter p, Box channel, Box well, float age)
        {
            if (age < 0f || age >= BloomPassLook.SparkleSeconds)
            {
                return;
            }

            // Gold, orange and pink: white ones would be lost on the cream panel.
            for (int i = 0; i < BloomPassLook.BarSparkles; i++)
            {
                if (BloomPassLook.BarSparkle(i, age) is (float x, float dy, float scale, float alpha, bool star))
                {
                    float side = channel.Height * scale * (star ? 1f : 0.8f);
                    RewardShowView.Star(well.Left + (well.Width * x), channel.CenterY + (dy * channel.Height), side, star ? 0f : 45f, alpha, s_sparkles[i % s_sparkles.Length]);
                }
            }

            RewardShowView.Stars(p, "ui.bloompass.fx");
        }

        /// <summary>The burst's sparkles (0xRRGGBB).</summary>
        private static readonly uint[] s_sparkles = { 0xFFC21Au, 0xFF7FB4u, 0xFFA21Fu, 0xFFE27Au, 0xFF5C93u };

        /// <summary>His logo and the season's time left on the cream pill with the stopwatch under it.</summary>
        private static void LogoAndTimer(IPainter p, DesignApp app, BloomPassRegions r)
        {
            p.Mark("ui.bloompass.logo");
            if (p.SpriteSize(Logo) is (int Width, int Height) size)
            {
                float k = Math.Min(r.Logo.Width / size.Width, r.Logo.Height / size.Height);
                p.Sprite(Logo, Box.FromCenter(r.Logo.CenterX, r.Logo.CenterY, size.Width * k, size.Height * k));
            }
            else
            {
                Kit.WoodSign(p, r.Logo.Scale(1f, 0.5f), PlaytestText.T("bloompass.title"), T.Title, SignDecor.Ivy);
            }

            p.Mark("ui.bloompass.timer");
            RewardCards.Timer(p, r.Timer, app.Pass.TimerText(app.LocalNow));
        }

        /// <summary>
        /// His red well with the head row, the track, the rows past the divider dimmed, the cards, the nodes and the divider (the
        /// owner's word of 2026-12-21: the thick gold line under the last reached tier with the padlock's coin on the track; on an opening the
        /// line runs into its coin, the padlock springs off it, the rows go up through the boundary's light and the new coin grows the line
        /// again, <see cref="PassDivider"/>), the rows clipped to its view; then the claims' copies of their rewards jumping out over everything.
        /// </summary>
        private static void WellAndRows(IPainter p, DesignApp app, BloomPassRegions r, float since, bool live, bool playing)
        {
            BloomPassSession s = app.Pass;
            BloomPassOpening? o = s.Opening;
            float t = app.Now - s.OpeningAt;
            float k = r.K;
            float radius = BloomPassLook.WellRadius * k;
            int count = BloomPassPlan.Tiers.Count;
            int rows = RowsReached(app);
            p.Mark("ui.bloompass.well");
            p.FillRound(r.Well.Offset(0f, 4f * k), radius, C.GardenShadow.WithAlpha(0.25f));
            p.PushClipRound(r.Well, radius);
            p.FillRound(r.Well, radius, C.BloomPassWell);
            if (p.SpriteSize(Well) is (int Width, int Height) size)
            {
                float cover = Math.Max(r.Well.Width / size.Width, r.Well.Height / size.Height);
                p.Sprite(Well, Box.FromCenter(r.Well.CenterX, r.Well.CenterY, size.Width * cover, size.Height * cover));
            }

            Head(p, app, r, live);

            // The rows, clipped to the view under the head row; those not reached yet sit darker.
            p.PushClipRound(r.View, 0f);
            float? edge = o != null && o.Crossed > 0 ? BloomPassLook.EdgeY(r.Free, o.Edge(t)) : BloomPassLook.DimFrom(r, rows);
            if (edge is float dim && dim < r.View.Bottom)
            {
                if (o != null)
                {
                    PassDivider.Light(p, r, dim, o.Light(t), t);
                }

                p.Mark("ui.bloompass.divider");
                p.FillRect(new Box(r.Well.Left, Math.Max(r.View.Top, dim), r.Well.Right, r.Well.Bottom), C.BloomPassDim.WithAlpha(BloomPassLook.DimAlpha));
            }

            p.Mark("ui.bloompass.track");
            float reachedY = o != null && o.Crossed > 0 ? edge!.Value : rows <= 0 ? r.Track.Top : rows >= count ? r.Track.Bottom : r.Line ?? r.Track.Top;
            p.FillRound(r.Track, r.Track.Width / 2f, C.BloomPassTrack);
            if (reachedY > r.Track.Top)
            {
                var fill = new Box(r.Track.Left, r.Track.Top, r.Track.Right, Math.Min(r.Track.Bottom, reachedY));
                p.FillRound(fill, fill.Width / 2f, C.BloomPassTrackFill);
            }

            float now = app.Now;
            float swell = BloomRewardsLook.Arrive(since);
            app.CardTip.Padlocks.Clear();
            for (int i = 0; i < count; i++)
            {
                RewardCards.Beam(p, r.Premium[i], r.View, i + 1, now);
            }

            for (int i = 0; i < count; i++)
            {
                RewardCards.Motes(p, r.Premium[i], r.View, i + 1, now);
            }

            for (int i = 0; i < count; i++)
            {
                if (r.Free[i].Bottom < r.View.Top || r.Free[i].Top > r.View.Bottom)
                {
                    continue;
                }

                int tier = i + 1;
                float claim = o == null ? 1f : o.ClaimShown(tier, t) ? o.ClaimScale(tier, t) : 0f;
                Card(p, app, r, tier, BloomPassTrack.Free, r.Free[i], now, since, live, playing, claim);
                Card(p, app, r, tier, BloomPassTrack.Premium, r.Premium[i], now, since, live, playing, claim);
            }

            for (int i = 0; i < count; i++)
            {
                if (r.Nodes[i].Bottom < r.View.Top || r.Nodes[i].Top > r.View.Bottom)
                {
                    continue;
                }

                BloomPassRowState state = BloomPassLook.State(i + 1, rows, count);
                float scale = (state == BloomPassRowState.Current ? BloomPassLook.CurrentNodeScale * swell : 1f) * (o?.NodeSwell(i + 1, t) ?? 1f);
                Node(p, r.Nodes[i].Scale(scale, scale), i + 1, state, r.Nodes[i].Top >= r.View.Top && r.Nodes[i].Bottom <= r.View.Bottom);
            }

            if (o != null && o.Crossed > 0)
            {
                PassDivider.Opening(p, r, o, edge!.Value, t);
            }
            else if (r.Line is float y)
            {
                PassDivider.Rest(p, r, y);
            }

            p.PopClip();
            p.PopClip();

            for (int i = 0; i < count; i++)
            {
                ClaimFlight(p, app, r, i + 1, BloomPassTrack.Free, r.Free[i], now);
                ClaimFlight(p, app, r, i + 1, BloomPassTrack.Premium, r.Premium[i], now);
            }
        }

        /// <summary>Whether a reward's card has a count on it.</summary>
        private static bool Counts(BloomPassReward reward) => reward.Kind == BloomPassRewardKind.Coins || reward.Kind == BloomPassRewardKind.Booster || reward.Kind == BloomPassRewardKind.Unlimited;

        /// <summary>
        /// A claim's copy of its reward jumping up out of its card with little stars and fading above it (the owner's word of
        /// 2026-12-21, after the reference game's pass), drawn over the page for <see cref="BloomPassLook.ClaimFlySeconds"/>.
        /// </summary>
        private static void ClaimFlight(IPainter p, DesignApp app, BloomPassRegions r, int tier, BloomPassTrack track, Box card, float now)
        {
            float at = app.Pass.ClaimedAt(tier, track);
            if (at == BloomPassSession.Never || !(BloomPassLook.ClaimFly(now - at) is (float rise, float scale, float alpha)))
            {
                return;
            }

            BloomPassTier t = BloomPassPlan.Tiers[tier - 1];
            BloomPassReward reward = track == BloomPassTrack.Free ? t.Free : t.Premium;
            Box icon = BloomPassLook.Card(card, Counts(reward)).Icon;
            Box copy = Box.FromCenter(icon.CenterX, icon.CenterY - (rise * card.Height), icon.Width * scale, icon.Height * scale);
            p.Mark("ui.bloompass.fx");
            p.PushAlpha(alpha);
            p.FillCircle(copy.CenterX, copy.CenterY, copy.Width * 0.55f, C.BloomPassGlow.WithAlpha(0.35f));
            Reward(p, reward, copy);
            p.PopAlpha();
            for (int i = 0; i < BloomPassLook.ClaimStars; i++)
            {
                if (!(BloomPassLook.ClaimStar(i, now - at) is (float dx, float dy, float starScale, float starAlpha)))
                {
                    continue;
                }

                float side = copy.Width * starScale;
                if (side < 1f)
                {
                    continue;
                }

                p.PushAlpha(starAlpha);
                RewardShowView.Glint(p, copy.CenterX + (dx * copy.Width), copy.CenterY + (dy * copy.Height), side);
                p.PopAlpha();
            }
        }

        /// <summary>
        /// "Free" on a crimson pill as its cards, so it does not draw the eye (the owner's word of 2026-12-25), "Premium" with the crown over the green price pill; once bought "Premium" with the crown alone,
        /// larger, in the price's place (the owner's word of 2026-12-21: "after the purchase do not show Unlocked, just Premium").
        /// </summary>
        private static void Head(IPainter p, DesignApp app, BloomPassRegions r, bool live)
        {
            BloomPassSession s = app.Pass;
            TextLook letters = NavigationSkin.TitleLetters;
            p.Mark("ui.bloompass.free");
            Box free = r.FreePill, freeText = free;
            if (Kit.HasSkin(p, SkinSlices.PillCrimson))
            {
                freeText = Kit.Skin(p, SkinSlices.PillCrimson, free);
            }
            else
            {
                p.FillRound(free, free.Height / 2f, C.BloomPassWell);
            }

            p.Mark("font.shop");
            p.Text(PlaytestText.T("bloompass.free"), free.CenterX, free.CenterY, NavigationSkin.Balance, C.BloomPassPanel, freeText.Width * 0.9f, free.Height * 0.5f / p.U(NavigationSkin.Balance.Size), TextLook.Plain(C.BloomPassPanel));

            if (s.Game.Premium)
            {
                p.Mark("ui.bloompass.unlock");
                PremiumLabel(p, Box.FromCenter(r.Unlock.CenterX, r.Unlock.CenterY, BloomPassLook.CardWidth * r.K, 66f * r.K), letters);
                return;
            }

            PremiumLabel(p, r.PremiumLabel, letters);
            p.Mark("ui.bloompass.unlock");
            Kit.PrimaryButton(p, r.Unlock, BloomPassPlan.PriceText, live ? () => Buy(app) : s_covered);
        }

        /// <summary>The crown and "Premium" centred in <paramref name="label"/>.</summary>
        private static void PremiumLabel(IPainter p, Box label, TextLook letters)
        {
            float crown = label.Height * 1.05f;
            string premium = PlaytestText.T("bloompass.premium");
            float scale = label.Height * 0.78f / p.U(NavigationSkin.Balance.Size);
            float width = Math.Min(label.Width - crown, p.MeasureText(premium, NavigationSkin.Balance, scale));
            float left = label.CenterX - ((crown + width) / 2f);
            p.Shape("cosmetic.crown", Box.FromCenter(left + (crown / 2f), label.CenterY - (label.Height * 0.08f), crown, crown), C.MedalGold);
            p.Text(premium, left + crown + (width / 2f), label.CenterY, NavigationSkin.Balance, letters.FillTop, width, scale, letters);
        }

        /// <summary>
        /// The price pill's purchase. No purchase confirmation of the game's (the owner's word of 2026-12-20: "the purchase is paid
        /// through Google, which shows its own popup when the player taps the button"): the store's own dialog will confirm it; the
        /// playtest has no store, so a tap unlocks the premium pass at once (with a server economy, which sells no pass yet, nothing).
        /// </summary>
        public static void Buy(DesignApp app)
        {
            if (app.ServerClient != null)
            {
                app.HomeToast(PlaytestText.T("purchase.server_billing_unavailable"));
                return;
            }

            if (app.Pass.Unlock(app.Now))
            {
                app.Sound.Play(SoundCue.Win);
            }
        }

        /// <summary>His golden ticket fitted in <paramref name="box"/> (a gold heart while it is missing).</summary>
        public static void TicketArt(IPainter p, Box box)
        {
            if (p.SpriteSize(Ticket) is (int Width, int Height) size)
            {
                float k = Math.Min(box.Width / size.Width, box.Height / size.Height);
                p.Sprite(Ticket, Box.FromCenter(box.CenterX, box.CenterY, size.Width * k, size.Height * k));
                return;
            }

            RooftopRomanceScreen.Heart(p, box.Scale(0.7f, 0.7f));
        }

        /// <summary>
        /// A tier's reward card: the free row's cream card, the premium row's gold one (Bloom Rewards' cards, stretched by their
        /// middles), the reward and its count, and its state: the green Claim and a soft glow while it can be claimed, the
        /// game's check once claimed (popping in), the album's padlock while premium is locked (springing open after the purchase). It gives under the finger, and
        /// a tap opens its tooltip and sways its padlock, as on every reward card (<see cref="RewardCards.Touched"/>); nothing pulses since the owner's word of 2026-12-25.
        /// </summary>
        private static void Card(IPainter p, DesignApp app, BloomPassRegions r, int tier, BloomPassTrack track, Box card, float now, float since, bool live, bool playing, float claimShown)
        {
            BloomPassSession s = app.Pass;
            BloomPassGame g = s.Game;
            BloomPassTier t = BloomPassPlan.Tiers[tier - 1];
            BloomPassReward reward = track == BloomPassTrack.Free ? t.Free : t.Premium;
            BloomPassClaim can = g.CanClaim(tier, track);

            // On an opening a newly reached tier's Claim waits for the divider's disc (claimShown 0) and pops in with it.
            bool claimable = can == BloomPassClaim.Claimed && claimShown > 0f, claimed = g.IsClaimed(tier, track);
            float claimedAt = s.ClaimedAt(tier, track);
            float pop = claimedAt == BloomPassSession.Never ? 1f : BloomPassLook.ClaimPop(now - claimedAt);
            bool whole = card.Bottom <= r.View.Bottom && card.Top >= r.View.Top;
            float press = live && !playing ? RewardCards.Touched(p, app, app.CardTip, CardIndex(tier, track), card, r.View, since, claimable && whole ? BloomPassLook.Card(card, true).Claim : (Box?)null) : 1f;
            float scale = press * pop;
            Box box = card.Scale(scale, scale);

            p.Mark("ui.bloompass.card");
            if (claimable)
            {
                float glow = 8f * r.K;
                p.FillRound(box.Inset(-glow), box.Height * 0.2f + glow, C.BloomPassGlow.WithAlpha(0.5f));
            }

            RewardCards.Face(p, box, track == BloomPassTrack.Free ? s_freeCard : RewardCards.Gold, track == BloomPassTrack.Premium, BloomPassLook.Shimmer(now, tier));
            bool counted = reward.Kind == BloomPassRewardKind.Coins || reward.Kind == BloomPassRewardKind.Booster || reward.Kind == BloomPassRewardKind.Unlimited;
            BloomPassCardParts parts = BloomPassLook.Card(box, counted);
            // The count lies a little over the picture's foot, as in the reward popups (the owner's word of 2026-12-21).
            (Box icon, Box amountBox) = counted && !claimable ? BloomRewardsLook.Settle(box, new[] { (parts.Icon, parts.Count) }, new[] { Seen(p, reward) })[0] : (parts.Icon, parts.Count);
            Reward(p, reward, icon);
            if (counted && box.Bottom <= r.View.Bottom && box.Top >= r.View.Top)
            {
                Box count = claimable ? Box.FromCenter(parts.Icon.Right, parts.Icon.Bottom - (parts.Icon.Height * 0.12f), parts.Icon.Width * 0.9f, parts.Count.Height * 0.8f) : amountBox;
                RewardCards.Count(p, Amount(reward), count);
            }

            // While the opening plays a Claim's tap only skips it to its end (the next tap claims).
            Action claim = playing ? s.SeenAll : (Action)(() =>
            {
                app.CardTip.Close(app.Now);
                s.ClaimWithShow(tier, track, app.Now);
            });
            if (claimable && box.Bottom <= r.View.Bottom && box.Top >= r.View.Top)
            {
                p.Mark("ui.bloompass.card");
                Kit.PrimaryButton(p, parts.Claim.Scale(claimShown, claimShown), PlaytestText.T("bloompass.claim"), live ? claim : s_covered);
            }
            else if (claimed)
            {
                float check = Math.Min(1f, Kit.Pop(claimedAt == BloomPassSession.Never ? 1f : now - claimedAt));
                Kit.CheckBadge(p, parts.Check.CenterX, parts.Check.CenterY, parts.Check.Width * check);
            }

            if (track == BloomPassTrack.Premium && (!g.Premium || (s.UnlockAt != BloomPassSession.Never && now - s.UnlockAt < BloomPassLook.UnlockSeconds)))
            {
                float lockScale = g.Premium ? BloomPassLook.PadlockScale(now - s.UnlockAt) : 1f;
                if (lockScale > 0.01f)
                {
                    RewardCards.Lock(p, app.CardTip, CardIndex(tier, track), parts.Padlock.Scale(lockScale * BloomPassLook.PadlockScaleUp, lockScale * BloomPassLook.PadlockScaleUp), now);
                }
            }
        }

        /// <summary>Where a counted reward's picture shows in its box (top and bottom, as shares).</summary>
        private static (float Head, float Foot) Seen(IPainter p, BloomPassReward reward)
        {
            RewardCards.Item item = reward.Kind == BloomPassRewardKind.Coins ? RewardCards.CoinsItem(p, reward.Amount) : RewardCards.BoosterItem(reward.Booster ?? BloomPassPlan.Return, reward.Amount).Scaled(0.92f);
            return (item.Head, item.Foot);
        }

        /// <summary>A reward's picture: the coin heap that fits the amount, a booster, a booster without limit (its icon and the stopwatch), the gift chest, an avatar.</summary>
        private static void Reward(IPainter p, BloomPassReward reward, Box box)
        {
            switch (reward.Kind)
            {
                case BloomPassRewardKind.Coins:
                    RewardCards.Coins(p, box, reward.Amount);
                    break;
                case BloomPassRewardKind.Booster:
                    Kit.BoosterIcon(p, reward.Booster ?? BloomPassPlan.Return, box.Scale(0.92f, 0.92f));
                    break;
                case BloomPassRewardKind.Unlimited:
                    Kit.BoosterIcon(p, reward.Booster ?? BloomPassPlan.Return, box.Scale(0.92f, 0.92f));
                    RewardCards.Stopwatch(p, box);
                    break;
                case BloomPassRewardKind.Gift:
                    // The game's own chest, which opens as every chest does once it is claimed (the owner's word of 2026-12-28; it was the rooftop's before).
                    ChestOpeningView.Rest(p, ChestPlan.Pass.Rig, ChestOpening.RestIn(ChestPlan.Pass.Rig, box, 0.98f));
                    break;
                case BloomPassRewardKind.Avatar:
                    if (reward.Avatar != null && AvatarCatalog.Get(reward.Avatar) is AvatarItem avatar)
                    {
                        Box square = box.Scale(0.9f, 0.9f);
                        Kit.AvatarPicture(p, square, avatar, ring: true);
                        p.Mark("ui.bloompass.card");
                        float heart = square.Width * 0.38f;
                        RooftopRomanceScreen.Heart(p, Box.FromCenter(square.Right - (heart * 0.25f), square.Top + (heart * 0.25f), heart, heart));
                    }

                    break;
            }
        }

        /// <summary>A tier's node: Bloom Rewards' chip of its state with the tier's number.</summary>
        private static void Node(IPainter p, Box node, int tier, BloomPassRowState state, bool label = true)
        {
            p.Mark("ui.bloompass.node");
            string text = tier.ToString(System.Globalization.CultureInfo.InvariantCulture);
            RewardCards.Node(p, node, text, (BloomRowState)(int)state, text.Length > 1 ? 0.4f : 0.46f, label);
        }

        /// <summary>His logo for the explainer's top (bright over the veil).</summary>
        private static void TicketLogo(IPainter p, Box box)
        {
            if (p.SpriteSize(Logo) is (int Width, int Height) size)
            {
                float k = Math.Min(box.Width / size.Width, box.Height / size.Height);
                p.Sprite(Logo, Box.FromCenter(box.CenterX, box.CenterY, size.Width * k, size.Height * k));
            }
        }
    }
}
