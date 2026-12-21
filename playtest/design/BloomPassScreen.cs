using System;
using System.Collections.Generic;
using System.IO;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Services.Feedback;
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
            string[]? lines = folder == null ? null : Read(Path.Combine(folder, FileName)) ?? Read(Path.Combine(folder, FileName + ".bak"));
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
            _app.Sound.Play(SoundCue.Win);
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
                return BloomPassGame.Parse(lines) != null ? lines : null;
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

        private static readonly string s_premiumCard = PainterBase.DecorPrefix + OwnerPictures.BloomPassPremiumCard;

        private static readonly string[] s_chips = Array.ConvertAll(new[] { BloomRowState.Claimed, BloomRowState.Current, BloomRowState.Later }, st => PainterBase.DecorPrefix + OwnerPictures.BloomRewardsChip(st));

        private static readonly string s_gift = PainterBase.DecorPrefix + OwnerPictures.RooftopChest;

        /// <summary>The page laid out now: its rows scrolled where the player left them, or to the tier being earned.</summary>
        public static BloomPassRegions Regions(IPainter p, DesignApp app)
        {
            BloomPassSession s = app.Pass;
            BloomPassGame g = s.Game;
            int count = BloomPassPlan.Tiers.Count;
            BloomPassOpening? o = s.Opening;
            if (o != null)
            {
                // The opening: the rows as last seen, then scrolling to the new tier being earned.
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

        /// <summary>The tiers the rows show reached now (the opening's until its scroll starts).</summary>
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

            BloomPassRegions r = Regions(p, app);
            bool live = !app.DrawingCovered;
            bool playing = s.Playing(app.Now);
            p.Mark("ui.bloompass");
            p.FillRect(new Box(0f, 0f, p.Width, p.Height), C.BloomPassWell);

            // While the opening plays a tap on the page skips it to its end (its Claims then take taps).
            p.Hit(new Box(0f, 0f, p.Width, p.Height), playing && live ? s.SeenAll : (Action)(() => { }));
            HeaderScene(p, r);
            Panel(p, r);
            Bar(p, app, r, since, live);
            WellAndRows(p, app, r, since, live, playing);
            BarSparkles(p, r.Bar, UiRaster.ProgressWell(r.Bar), Pose(app).BurstAge);
            LogoAndTimer(p, app, r);
            Kit.InfoButton(p, r.Info.CenterX, r.Info.CenterY, r.Info.Width, live ? () => app.OpenExplainer(pp => Guide(pp, app)) : (Action?)null);
            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", live ? app.CloseOverlay : (Action?)null);

            if (live && !playing)
            {
                // A drag over the rows scrolls them, the rows following the finger (a finger moving down shows the ones above;
                // it ran the other way until the owner's word of 2026-12-21).
                float max = r.MaxScroll, scroll = r.Scroll;
                p.VerticalScroll(r.View, dy => app.PassScroll = Math.Max(0f, Math.Min(max, (app.PassScroll ?? scroll) - dy)));
            }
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
                p.Mark("ui.bloompass.fx");
                p.FillRound(well, well.Height / 2f, Rgba.White.WithAlpha(flash));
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
                    s.Open(app.Now);
                });
            }

            float pop = BloomPassLook.NodePop(pose.BurstAge);
            if (flash > 0f)
            {
                p.FillCircle(r.Badge.CenterX, r.Badge.CenterY, r.Badge.Height * 0.5f * pop, Rgba.White.WithAlpha(flash * 0.8f));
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

            p.Mark("ui.bloompass.fx");
            for (int i = 0; i < BloomPassLook.BarSparkles; i++)
            {
                if (!(BloomPassLook.BarSparkle(i, age) is (float x, float dy, float scale, float alpha, bool star)))
                {
                    continue;
                }

                float side = channel.Height * scale;
                if (side < 1f)
                {
                    continue;
                }

                float cx = well.Left + (well.Width * x), cy = channel.CenterY + (dy * channel.Height);
                p.PushAlpha(alpha);
                if (star)
                {
                    p.Picture("frame.sparkle", Box.FromCenter(cx, cy, side, side * 1.3f), (w, h) => ProfileFrameMotion.Star(w, h));
                }
                else
                {
                    p.Shape("fx.sparkle", Box.FromCenter(cx, cy, side * 0.7f, side * 0.7f), Rgba.White);
                }

                p.PopAlpha();
            }
        }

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
            Box pill = r.Timer;
            p.FillRound(pill.Offset(0f, pill.Height * 0.08f), pill.Height / 2f, C.GardenShadow.WithAlpha(0.25f));
            Box content = Kit.HasSkin(p, SkinSlices.PillCream) ? Kit.Skin(p, SkinSlices.PillCream, pill) : pill;
            if (!Kit.HasSkin(p, SkinSlices.PillCream))
            {
                p.FillRound(pill, pill.Height / 2f, C.CreamFace);
            }

            float icon = pill.Height * 0.74f;
            Box watch = Box.FromCenter(pill.Left + (pill.Height * 0.62f), pill.CenterY, icon, icon);
            p.Picture("ui.offer.stopwatch", watch, (w, h) => UiRaster.Stopwatch(Math.Max(w, h), C.MedalGold, C.CreamFace, C.InkBrown));
            var text = new Box(watch.Right + (pill.Height * 0.1f), content.Top, content.Right, content.Bottom);
            p.Mark("font.shop");
            p.Text(app.Pass.TimerText(app.LocalNow), text.CenterX, pill.CenterY, NavigationSkin.Balance, C.InkBrown, text.Width * 0.94f,
                pill.Height * 0.48f / p.U(NavigationSkin.Balance.Size), TextLook.Plain(C.InkBrown));
        }

        /// <summary>
        /// His red well with the head row, the track, the rows past the divider dimmed, the cards, the nodes and the divider (the
        /// owner's word of 2026-12-21: the thick gold line under the last reached tier with the padlock disc on the track; on an
        /// opening the old one fades as the rows scroll, the disc pops in at the new place and the line grows out of it), the rows
        /// clipped to its view; then the claims' copies of their rewards jumping out over everything.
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
            if (BloomPassLook.DimFrom(r, rows) is float dim && dim < r.View.Bottom)
            {
                p.Mark("ui.bloompass.divider");
                p.FillRect(new Box(r.Well.Left, Math.Max(r.View.Top, dim), r.Well.Right, r.Well.Bottom), C.BloomPassDim.WithAlpha(BloomPassLook.DimAlpha));
            }

            p.Mark("ui.bloompass.track");
            float reachedY = rows <= 0 ? r.Track.Top : rows >= count ? r.Track.Bottom : r.Line ?? r.Track.Top;
            p.FillRound(r.Track, r.Track.Width / 2f, C.BloomPassTrack);
            if (reachedY > r.Track.Top)
            {
                var fill = new Box(r.Track.Left, r.Track.Top, r.Track.Right, Math.Min(r.Track.Bottom, reachedY));
                p.FillRound(fill, fill.Width / 2f, C.BloomPassTrackFill);
            }

            float now = app.Now;
            float breath = BloomPassLook.Breath(since);
            Beams(p, r, now);
            Motes(p, r, now);
            for (int i = 0; i < count; i++)
            {
                if (r.Free[i].Bottom < r.View.Top || r.Free[i].Top > r.View.Bottom)
                {
                    continue;
                }

                int tier = i + 1;
                float claim = o == null ? 1f : o.ClaimShown(tier, t) ? o.ClaimScale(tier, t) : 0f;
                Card(p, app, r, tier, BloomPassTrack.Free, r.Free[i], now, breath, live, playing, claim);
                Card(p, app, r, tier, BloomPassTrack.Premium, r.Premium[i], now, breath, live, playing, claim);
            }

            for (int i = 0; i < count; i++)
            {
                if (r.Nodes[i].Bottom < r.View.Top || r.Nodes[i].Top > r.View.Bottom)
                {
                    continue;
                }

                BloomPassRowState state = BloomPassLook.State(i + 1, rows, count);
                float scale = state == BloomPassRowState.Current ? BloomPassLook.CurrentNodeScale * breath : 1f;
                Node(p, r.Nodes[i].Scale(scale, scale), i + 1, state, r.Nodes[i].Top >= r.View.Top && r.Nodes[i].Bottom <= r.View.Bottom);
            }

            if (o != null && t >= o.ScrollStart && o.Crossed > 0)
            {
                // The opening's divider: the old one fading, then the disc at the new place and the line growing out of it.
                float old = o.OldLineAlpha(t);
                if (old > 0f && BloomPassLook.LineAt(r.Free, o.FromReached) is float oldY)
                {
                    Divider(p, r, oldY, 1f, 1f, old);
                }

                if (r.Line is float y && t >= o.DiscAt)
                {
                    Divider(p, r, y, o.LineGrowth(t), o.DiscScale(t), 1f);
                }
            }
            else if (r.Line is float y)
            {
                Divider(p, r, y, 1f, 1f, 1f);
            }

            p.PopClip();
            p.PopClip();

            for (int i = 0; i < count; i++)
            {
                ClaimFlight(p, app, r, i + 1, BloomPassTrack.Free, r.Free[i], now);
                ClaimFlight(p, app, r, i + 1, BloomPassTrack.Premium, r.Premium[i], now);
            }
        }

        /// <summary>
        /// The soft gold beams behind the gold cards (the owner's word of 2026-12-21, "as in the video"): each rising from inside
        /// its card's top up through the gap above it, breathing; drawn before the cards, so only the part over the gap shows.
        /// </summary>
        private static void Beams(IPainter p, BloomPassRegions r, float now)
        {
            p.Mark("ui.bloompass.fx");
            for (int i = 0; i < r.Premium.Count; i++)
            {
                Box beam = BloomPassLook.Beam(r.Premium[i]);
                if (beam.Bottom < r.View.Top || beam.Top > r.View.Bottom)
                {
                    continue;
                }

                p.PushAlpha(BloomPassLook.BeamAlpha(now, i + 1));
                p.Picture(UiRaster.PassBeamKey, beam, (w, h) => UiRaster.PassBeam(w, h));
                p.PopAlpha();
            }
        }

        /// <summary>
        /// The gold motes rising smoothly out of each gold card (the owner's word of 2026-12-21, "golden particles flying smoothly
        /// out of the cards, as in the video"): drawn behind the cards with the beams, so they come out from behind a card's top
        /// edge and fade as they reach the row above; one picture at the largest size, each mote scaled down from it.
        /// </summary>
        private static void Motes(IPainter p, BloomPassRegions r, float now)
        {
            p.Mark("ui.bloompass.fx");
            for (int i = 0; i < r.Premium.Count; i++)
            {
                Box card = r.Premium[i];
                if (card.Bottom < r.View.Top || card.Top - (card.Height * BloomPassLook.MoteRise) > r.View.Bottom)
                {
                    continue;
                }

                float side = card.Height * BloomPassLook.MoteSize;
                for (int m = 0; m < BloomPassLook.Motes; m++)
                {
                    if (!(BloomPassLook.Mote(i + 1, m, now) is BloomPassMote mote))
                    {
                        continue;
                    }

                    float x = card.Left + (card.Width * mote.X), y = card.Top - (card.Height * mote.Y);
                    p.PushAlpha(mote.Alpha);
                    p.PushTransform(0f, 0f, mote.Scale, x, y);
                    p.Picture(UiRaster.PassMoteKey, Box.FromCenter(x, y, side, side), (w, h) => UiRaster.PassMote(w, h));
                    p.PopTransform();
                    p.PopAlpha();
                }
            }
        }

        /// <summary>The divider at <paramref name="y"/>: the gold line grown to <paramref name="growth"/> and the padlock disc at <paramref name="disc"/> of its size.</summary>
        private static void Divider(IPainter p, BloomPassRegions r, float y, float growth, float disc, float alpha)
        {
            p.Mark("ui.bloompass.divider");
            float k = r.K;
            (Box line, Box discBox) = BloomPassLook.Divider(r, y, growth);
            p.PushAlpha(alpha);
            if (line.Width > line.Height)
            {
                float rim = 2.5f * k;
                p.FillRound(line.Offset(0f, 3f * k), line.Height / 2f, C.GardenShadow.WithAlpha(0.3f));
                p.FillRound(line.Inset(-rim), (line.Height / 2f) + rim, C.BloomPassDiscRim);
                p.FillRoundGradient(line, line.Height / 2f, C.BloomPassGlow, C.BloomPassLine);
            }

            if (disc > 0.01f)
            {
                Box d = discBox.Scale(disc, disc);
                float rim = d.Width * 0.08f;
                p.FillCircle(d.CenterX, d.CenterY + (3f * k * disc), d.Width / 2f, C.GardenShadow.WithAlpha(0.35f));
                p.FillCircle(d.CenterX, d.CenterY, d.Width / 2f, C.BloomPassDiscRim);
                Box face = d.Inset(rim);
                p.FillRoundGradient(face, face.Width / 2f, C.BloomPassGlow, C.BloomPassLine);
                p.Shape("ui.lock", face.Scale(0.62f, 0.62f).Offset(0f, -face.Height * 0.02f), C.BloomPassDiscRim);
            }

            p.PopAlpha();
        }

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
            bool counted = reward.Kind == BloomPassRewardKind.Coins || reward.Kind == BloomPassRewardKind.Booster || reward.Kind == BloomPassRewardKind.Unlimited;
            Box icon = BloomPassLook.Card(card, counted).Icon;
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
                p.Picture("frame.sparkle", Box.FromCenter(copy.CenterX + (dx * copy.Width), copy.CenterY + (dy * copy.Height), side, side * 1.3f), (w, h) => ProfileFrameMotion.Star(w, h));
                p.PopAlpha();
            }
        }

        /// <summary>
        /// "Free" on the cream pill, "Premium" with the crown over the green price pill; once bought "Premium" with the crown alone,
        /// larger, in the price's place (the owner's word of 2026-12-21: "after the purchase do not show Unlocked, just Premium").
        /// </summary>
        private static void Head(IPainter p, DesignApp app, BloomPassRegions r, bool live)
        {
            BloomPassSession s = app.Pass;
            TextLook letters = NavigationSkin.TitleLetters;
            p.Mark("ui.skin.pill");
            Box free = r.FreePill;
            Box freeText = Kit.HasSkin(p, SkinSlices.PillCream) ? Kit.Skin(p, SkinSlices.PillCream, free) : free;
            if (!Kit.HasSkin(p, SkinSlices.PillCream))
            {
                Kit.RaisedRow(p, free, free.Height / 2f);
            }

            p.Mark("font.shop");
            p.Text(PlaytestText.T("bloompass.free"), free.CenterX, free.CenterY, NavigationSkin.Balance, C.InkBrown, freeText.Width * 0.9f, free.Height * 0.5f / p.U(NavigationSkin.Balance.Size), TextLook.Plain(C.InkBrown));

            if (s.Game.Premium)
            {
                p.Mark("ui.bloompass.unlock");
                Box place = r.Unlock;
                PremiumLabel(p, new Box(place.Left, place.Top + (place.Height * 0.1f), place.Right, place.Bottom - (place.Height * 0.1f)), letters);
                return;
            }

            PremiumLabel(p, r.PremiumLabel, letters);
            p.Mark("ui.bloompass.unlock");
            Kit.PrimaryButton(p, r.Unlock, BloomPassPlan.PriceText, live ? () => Buy(app) : (Action?)null);
        }

        /// <summary>
        /// A gold card's shimmer at <paramref name="at"/> (0 to 1, negative between sweeps): a soft gold band with a white core,
        /// slanted, sweeping from the card's left to its right, clipped to the card and fading in and out.
        /// </summary>
        private static void Shimmer(IPainter p, Box card, float at)
        {
            if (at < 0f)
            {
                return;
            }

            p.Mark("ui.bloompass.fx");
            float h = card.Height;
            float x = card.Left - h + ((card.Width + (2f * h)) * at);
            float alpha = (float)Math.Sin(Math.PI * at);
            p.PushClipRound(card.Inset(h * 0.05f), h * 0.18f);
            p.PushRotate(22f, x, card.CenterY);
            p.FillRect(Box.FromCenter(x, card.CenterY, h * 0.42f, h * 2.4f), C.OfferLogoGoldTop.WithAlpha(0.35f * alpha));
            p.FillRect(Box.FromCenter(x, card.CenterY, h * 0.14f, h * 2.4f), Rgba.White.WithAlpha(0.55f * alpha));
            p.PopTransform();
            p.PopClip();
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
        /// middles), the reward and its count, and its state: the green Claim and a soft glow (breathing) while it can be claimed, the
        /// game's check once claimed (popping in), the album's padlock while premium is locked (springing open after the purchase).
        /// </summary>
        private static void Card(IPainter p, DesignApp app, BloomPassRegions r, int tier, BloomPassTrack track, Box card, float now, float breath, bool live, bool playing, float claimShown)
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
            float scale = (claimable ? breath : 1f) * pop;
            Box box = card.Scale(scale, scale);

            p.Mark("ui.bloompass.card");
            if (claimable)
            {
                float glow = 8f * r.K;
                p.FillRound(box.Inset(-glow), box.Height * 0.2f + glow, C.BloomPassGlow.WithAlpha(0.45f + (0.25f * (breath - 1f) / 0.04f)));
            }

            string picture = track == BloomPassTrack.Free ? s_freeCard : s_premiumCard;
            if (p.HasSprite(picture))
            {
                Kit.SlicedSprite(p, picture, box, BloomPassLook.CardSliceX, BloomPassLook.CardSliceY, BloomPassLook.CardBorderShare);
            }
            else
            {
                Kit.RaisedRow(p, box, box.Height * 0.2f, track == BloomPassTrack.Premium ? GardenLook.Orange : null);
            }

            if (track == BloomPassTrack.Premium)
            {
                Shimmer(p, box, BloomPassLook.Shimmer(now, tier));
            }

            bool counted = reward.Kind == BloomPassRewardKind.Coins || reward.Kind == BloomPassRewardKind.Booster || reward.Kind == BloomPassRewardKind.Unlimited;
            BloomPassCardParts parts = BloomPassLook.Card(box, counted);
            Reward(p, reward, parts.Icon);
            TextLook letters = NavigationSkin.TitleLetters;
            if (counted && box.Bottom <= r.View.Bottom && box.Top >= r.View.Top)
            {
                // Coins "+N", boosters "×N" (the owner's word of 2026-12-21).
                string amount = reward.Kind switch
                {
                    BloomPassRewardKind.Unlimited => PlaytestText.F("bloompass.minutes", reward.Amount),
                    BloomPassRewardKind.Coins => PlaytestText.F("bloompass.plus", NumberText.Group(reward.Amount)),
                    _ => PlaytestText.F("offer.times", NumberText.Group(reward.Amount)),
                };
                Box count = claimable ? Box.FromCenter(parts.Icon.Right, parts.Icon.Bottom - (parts.Icon.Height * 0.12f), parts.Icon.Width * 0.9f, parts.Count.Height * 0.8f) : parts.Count;
                p.Text(amount, count.CenterX, count.CenterY, OfferLook.CountType, letters.FillTop, count.Width, count.Height * 0.86f / p.U(OfferLook.CountType.Size), letters);
            }

            // While the opening plays a Claim's tap only skips it to its end (the next tap claims).
            Action claim = playing ? s.SeenAll : (Action)(() => s.Claim(tier, track, app.Now));
            if (claimable && box.Bottom <= r.View.Bottom && box.Top >= r.View.Top)
            {
                p.Mark("ui.bloompass.card");
                Kit.PrimaryButton(p, parts.Claim.Scale(claimShown, claimShown), PlaytestText.T("bloompass.claim"), live ? claim : (Action?)null);
            }
            else if (claimed)
            {
                float since = claimedAt == BloomPassSession.Never ? 1f : now - claimedAt;
                float check = Math.Min(1f, Kit.Pop(since));
                Kit.CheckBadge(p, parts.Check.CenterX, parts.Check.CenterY, parts.Check.Width * check);
            }

            if (track == BloomPassTrack.Premium && (!g.Premium || (s.UnlockAt != BloomPassSession.Never && now - s.UnlockAt < BloomPassLook.UnlockSeconds)))
            {
                float lockScale = g.Premium ? BloomPassLook.PadlockScale(now - s.UnlockAt) : 1f;
                if (lockScale > 0.01f)
                {
                    Padlock(p, parts.Padlock.Scale(lockScale * BloomPassLook.PadlockScaleUp, lockScale * BloomPassLook.PadlockScaleUp));
                }
            }
        }

        /// <summary>A reward's picture: the coin heap that fits the amount, a booster, a booster without limit (its icon and the stopwatch), the gift chest, an avatar.</summary>
        private static void Reward(IPainter p, BloomPassReward reward, Box box)
        {
            switch (reward.Kind)
            {
                case BloomPassRewardKind.Coins:
                    Coins(p, box, reward.Amount);
                    break;
                case BloomPassRewardKind.Booster:
                    Kit.BoosterIcon(p, reward.Booster ?? BloomPassPlan.Return, box.Scale(0.92f, 0.92f));
                    break;
                case BloomPassRewardKind.Unlimited:
                    Kit.BoosterIcon(p, reward.Booster ?? BloomPassPlan.Return, box.Scale(0.92f, 0.92f));
                    float w = box.Width * 0.42f;
                    p.Picture("ui.offer.stopwatch", Box.FromCenter(box.Right - (w * 0.3f), box.Top + (w * 0.4f), w, w), (pw, ph) => UiRaster.Stopwatch(Math.Max(pw, ph), C.MedalGold, C.CreamFace, C.InkBrown));
                    break;
                case BloomPassRewardKind.Gift:
                    if (!Kit.OwnerPicture(p, s_gift, box))
                    {
                        Kit.Petal(p, box.Scale(0.8f, 0.8f));
                    }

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

        /// <summary>The coins: the owner's coin heap that fits the amount, or the coin while it is missing.</summary>
        private static void Coins(IPainter p, Box box, int coins)
        {
            p.Mark("ui.offer.lead");
            string heap = ShopBodyDesign.CoinPack(OfferStyleLook.CoinPicture(coins));
            if (p.SpriteSize(heap) is (int Width, int Height) size)
            {
                float scale = Math.Min(box.Width / size.Width, box.Height / size.Height);
                p.Sprite(heap, Box.FromCenter(box.CenterX, box.CenterY, size.Width * scale, size.Height * scale));
                return;
            }

            Kit.Petal(p, box.Scale(0.85f, 0.85f));
        }

        /// <summary>The album's gold padlock fitted in <paramref name="box"/>; the drawn one while it is missing.</summary>
        private static void Padlock(IPainter p, Box box)
        {
            p.Mark("ui.album.padlock");
            string picture = PainterBase.AlbumPrefix + AlbumNotebook.PadlockPicture;
            if (p.SpriteSize(picture) is (int Width, int Height) size)
            {
                p.Sprite(picture, AlbumLook.Fit(box, size.Width, size.Height));
            }
            else
            {
                p.Shape("ui.lock", box, C.MedalGold);
            }
        }

        /// <summary>A tier's node: Bloom Rewards' chip of its state with the tier's number (white in the dark outline, brown on the cream one).</summary>
        private static void Node(IPainter p, Box node, int tier, BloomPassRowState state, bool label = true)
        {
            p.Mark("ui.bloompass.node");
            string picture = s_chips[(int)state];
            float circle = node.Width * BloomPassLook.ChipCircleShare;
            if (p.HasSprite(picture))
            {
                p.Sprite(picture, node);
            }
            else
            {
                p.FillCircle(node.CenterX, node.CenterY, circle / 2f, state == BloomPassRowState.Later ? C.CreamFace : state == BloomPassRowState.Current ? C.MedalGold : C.BloomRewardsTrack);
            }

            if (!label)
            {
                return;
            }

            p.Mark("font.shop");
            string text = tier.ToString(System.Globalization.CultureInfo.InvariantCulture);
            TextLook look = state == BloomPassRowState.Later ? TextLook.Plain(C.InkBrown) : NavigationSkin.TitleLetters;
            float height = circle * (text.Length > 1 ? 0.4f : 0.46f);
            p.Text(text, node.CenterX, node.CenterY, NavigationSkin.Balance, look.FillTop, circle * 0.78f, height / p.U(NavigationSkin.Balance.Size), look);
        }

        /// <summary>The page's explainer (its (i)): the bar, the tier being earned's free card, and the Unlock pill while premium is locked.</summary>
        public static Explainer Guide(IPainter p, DesignApp app)
        {
            BloomPassGame g = app.Pass.Game;
            BloomPassRegions r = Regions(p, app);
            float u = p.U(1f);
            var ex = new Explainer { Logo = (pp, box) => TicketLogo(pp, box), LogoBox = r.Logo };

            var bar = new ExplainItem(PlaytestText.T("bloompass.explain.bar")) { CaptionUnits = 44f };
            (_, float barLine, _) = Explainers.Caption(p, bar);
            bar.At(p.Width * 0.62f, r.Timer.CenterY - (barLine * 0.5f))
                .Spot(r.Bar.Inset(-r.Heart.Width * 0.5f, 0f), 6f, (r.Bar.Height / 2f / u) + 10f)
                .ArrowTo(r.Bar, ExplainerEdge.Top, ExplainerEdge.Bottom, 0.5f);
            ex.Items.Add(bar);

            int index = Math.Max(0, Math.Min(BloomPassPlan.Tiers.Count - 1, g.Current - 1));
            Box free = r.Free[index];
            if (free.Top >= r.View.Top && free.Bottom <= r.View.Bottom)
            {
                var item = new ExplainItem(PlaytestText.T("bloompass.explain.free")) { CaptionUnits = 44f };
                (_, float line, _) = Explainers.Caption(p, item);
                bool below = free.Bottom + p.U(80f) + (line * 2f) < r.View.Bottom;
                if (below)
                {
                    item.At(p.Width / 2f, free.Bottom + p.U(70f) + line).Spot(free, 6f, 24f).ArrowTo(free, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.5f);
                }
                else
                {
                    item.At(p.Width / 2f, free.Top - p.U(70f) - line).Spot(free, 6f, 24f).ArrowTo(free, ExplainerEdge.Top, ExplainerEdge.Bottom, 0.5f);
                }

                ex.Items.Add(item);
            }

            if (!g.Premium)
            {
                var premium = new ExplainItem(PlaytestText.T("bloompass.explain.premium")) { CaptionUnits = 44f };
                (_, float line, _) = Explainers.Caption(p, premium);
                premium.At(p.Width / 2f, r.Unlock.Bottom + p.U(130f) + line)
                    .Spot(r.Unlock, 6f, (r.Unlock.Height / 2f / u) + 6f)
                    .ArrowTo(r.Unlock, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.5f);
                ex.Items.Add(premium);
            }

            return ex;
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
