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
    /// Rooftop Romance's game (<see cref="RooftopRomanceGame"/>) with what its page needs beside it: when the last step was bought
    /// (its objects appear from then, and the purchase waits until they have), when a tap found too few hearts, when a chapter's
    /// chest opened, and the bar's fill in motion. The progress and the hearts are kept in the app's data folder
    /// (<c>rooftop-romance.txt</c>; the owner's README: "keep an integer progress from 0 to 19; on loading show it at once, do not
    /// play the sequence again").
    /// </summary>
    public sealed class RooftopRomanceSession
    {
        private const string FileName = "rooftop-romance.txt";
        private readonly string? _folder;

        public RooftopRomanceSession(string? folder)
        {
            _folder = folder;
            string[]? lines = null;
            try
            {
                if (folder != null && File.Exists(Path.Combine(folder, FileName)))
                {
                    lines = File.ReadAllLines(Path.Combine(folder, FileName));
                }
            }
            catch (IOException)
            {
            }

            Game = RooftopRomanceGame.Parse(lines);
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

        /// <summary>The avatar tapped on the choice's card (−1 none yet).</summary>
        public int Picked { get; set; } = -1;

        /// <summary>When the avatar choice opens: after the surprise's objects land and the grand chest pops; at once when the page opens on a done terrace with none picked.</summary>
        public float ChoiceAt => BoughtStep == RooftopPlan.LastStep && BoughtAt >= 0f
            ? BoughtAt + RooftopRomanceLook.Seconds(RooftopPlan.LastStep) + ProgressMotion.Seconds + RooftopRomanceLook.ChoiceDelay
            : -10f;

        /// <summary>Whether the avatar choice shows at <paramref name="now"/>.</summary>
        public bool Choosing(float now) => Game.ChoosesAvatar && now >= ChoiceAt;

        /// <summary>Takes the picked avatar: the grand chest's, kept with the progress and shown on the profile.</summary>
        public bool TakeAvatar(Bloomlings.Client.Meta.Profile.ProfileService profile)
        {
            if (Picked < 0 || Picked >= RooftopPlan.Avatars.Count || !Game.ChooseAvatar(RooftopPlan.Avatars[Picked]))
            {
                return false;
            }

            profile.Choose(Game.Avatar!);
            Picked = -1;
            Save();
            return true;
        }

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

        /// <summary>When the chapter on came on (its checkpoint's scroll waits from here), and when the one before it did.</summary>
        public float StageAt { get; private set; } = -10f;

        public float StageBefore { get; private set; } = -10f;

        /// <summary>
        /// When the window's scroll for the chests reached at <paramref name="now"/> began: while a chapter's last piece is still
        /// appearing the bar shows the chapter before it, whose scroll began at <see cref="StageBefore"/> (else the window would
        /// jump back for that moment).
        /// </summary>
        public float StageFor(float now) => Busy(now) && RooftopPlan.Closes(BoughtStep) ? StageBefore : StageAt;

        /// <summary>The seconds since step <paramref name="step"/> was bought at <paramref name="now"/>, or −1 when it was not just bought.</summary>
        public float Since(int step, float now) => BoughtStep == step && BoughtAt >= 0f ? now - BoughtAt : -1f;

        /// <summary>Whether the purchase waits: the last step's objects are still appearing.</summary>
        public bool Busy(float now) => BoughtStep >= 0 && RooftopRomanceLook.Busy(BoughtStep, now - BoughtAt);

        /// <summary>A tap on the button: the next step bought (unless the last is still appearing), or too few hearts noted.</summary>
        public RooftopBuy Buy(float now)
        {
            if (Busy(now))
            {
                return RooftopBuy.Done;
            }

            RooftopBuy result = Game.Buy();
            if (result == RooftopBuy.Bought)
            {
                BoughtAt = now;
                BoughtStep = Game.Progress;
                if (RooftopPlan.Closes(Game.Progress))
                {
                    ChapterAt = now + RooftopRomanceLook.Seconds(Game.Progress);
                    StageBefore = StageAt;
                    StageAt = ChapterAt + ProgressMotion.Seconds;
                }

                Save();
            }
            else if (result == RooftopBuy.Short)
            {
                ShortAt = now;
            }

            return result;
        }

        /// <summary>Hearts given (a win's, or the prototype's test tap).</summary>
        public void AddHearts(int count)
        {
            Game.AddHearts(count);
            Save();
        }

        /// <summary>The prototype's start over: the empty terrace again.</summary>
        public void Restart(float now)
        {
            Game.Restart();
            TipChest = -1;
            Picked = -1;
            BoughtAt = -1f;
            BoughtStep = -1;
            ShortAt = -1f;
            ChapterAt = -1f;
            StageAt = now - 10f;
            StageBefore = now - 10f;
            Fill = new ProgressMotion();
            Save();
        }

        /// <summary>The playtest's own jump (the preview's frames): the terrace at <paramref name="progress"/> with <paramref name="hearts"/>, shown at once.</summary>
        public void Set(int progress, int hearts, float now)
        {
            Game = new RooftopRomanceGame(progress, hearts);
            TipChest = -1;
            Picked = -1;
            BoughtAt = -1f;
            BoughtStep = -1;
            ShortAt = -1f;
            ChapterAt = -1f;
            StageAt = now - 10f;
            StageBefore = now - 10f;
            Fill = new ProgressMotion();
            Save();
        }

        private void Save()
        {
            if (_folder == null)
            {
                return;
            }

            try
            {
                Directory.CreateDirectory(_folder);
                File.WriteAllLines(Path.Combine(_folder, FileName), Game.Format());
            }
            catch (IOException)
            {
            }
        }
    }

    /// <summary>
    /// Rooftop Romance (the owner's Rooftop_Romance_Full.zip of 2026-12-18, "a terrace for 14 February ready to assemble", and his
    /// README; the plan's Bloom Makeover, catalogue game 23): the owner's terrace scaled as a whole across the screen (the kit's
    /// <see cref="RooftopRomanceLook"/>), each of its layers in z order with its baked contact shadow, shown by the owner's rule;
    /// over its sky the header (info, the logo, close), the chests' bar with "Stage n/19" and the time left; over its floor the
    /// hearts' card and one button buying the next step for its hearts. A purchase brings its objects in the owner's way (0.48 s,
    /// 0.80 → 1.04 → 1.00 about the foot, from 16 px up; the linen fading in over the table, which goes after; the night fading
    /// in over the day in 0.95 s under every object) and the button waits until they have; the next step's objects stand faint in
    /// their places, breathing (the plan's sketch of the scene to come). Each chapter's last step opens its chest on the bar; the
    /// last step finishes the terrace (the heroes' date is a later stage, the owner's README). Rewards are shown, not credited.
    /// </summary>
    public static class RooftopRomanceScreen
    {
        /// <summary>A layer's picture by the painter's name (the Decor folder).</summary>
        public static string Picture(string picture) => PainterBase.DecorPrefix + OwnerPictures.RooftopFile(picture);

        public static readonly string Day = Picture(OwnerPictures.RooftopDay);

        public static readonly string Night = Picture(OwnerPictures.RooftopNight);

        /// <summary>The page's regions.</summary>
        public static RooftopRegions Regions(IPainter p) =>
            RooftopRomanceLook.Page(new Box(0f, 0f, p.Width, p.Height), ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));

        public static void Draw(IPainter p, DesignApp app, float since)
        {
            RooftopRomanceSession s = app.Rooftop;
            RooftopRomanceGame game = s.Game;
            float now = app.Now;
            p.Mark("ui.minigame.rooftop");
            RooftopRegions r = Regions(p);
            p.Hit(r.Screen, () => { });
            Scene(p, r, s, now);
            Header(p, app, r);
            Progress(p, app, r, s, now);
            OfferCards.Timer(p, r.Timer, OfferCatalog.TimeLeft(HeartWeekLook.EndsAt(app.LocalNow) - app.LocalNow), prefix: false);
            HeartsPlaque(p, app, r, s, now);
            Marker(p, app, r, s, now);
            Caption(p, r, s, now);
            Again(p, app, r, s, now);
            if (s.TipChest >= 0)
            {
                Tip(p, r, s, now);
            }

            if (s.Choosing(now))
            {
                Choice(p, app, s, now);
            }

            _ = since;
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
            int progress = s.Game.Progress;
            float night = progress < RooftopScene.NightStep ? 0f : s.Since(RooftopScene.NightStep, now) is float t && t >= 0f ? RooftopRomanceLook.Fade(t, RooftopRomanceLook.NightSeconds) : 1f;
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
            float since = s.Since(progress, now);
            bool sketch = !s.Game.Finished && !s.Busy(now);
            float faint = RooftopRomanceLook.Sketch(now);
            foreach (RooftopLayer l in RooftopScene.Layers)
            {
                if (!RooftopRomanceLook.Shown(l, progress, since))
                {
                    // The next step's objects faint in their places, breathing, in their own order among the others.
                    if (sketch && l.Step == s.Game.Next && !l.Background)
                    {
                        p.Mark("ui.minigame.rooftop.sketch");
                        Layer(p, r, l, faint, 1f, 0f, shadow: false);
                    }

                    continue;
                }

                if (l.Step == progress && since >= 0f)
                {
                    if (l.Background)
                    {
                        Layer(p, r, l, RooftopRomanceLook.Fade(since, RooftopRomanceLook.NightSeconds), 1f, 0f);
                    }
                    else if (progress == RooftopScene.LinenStep)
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

        /// <summary>The header: the blue info button (the explainer), the logo, the red round close.</summary>
        private static void Header(IPainter p, DesignApp app, RooftopRegions r)
        {
            Kit.InfoButton(p, r.Info.CenterX, r.Info.CenterY, r.Info.Width, app.DrawingCovered ? (Action?)null : () => app.OpenExplainer(pp => Guide(pp, app)));
            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", app.CardClose);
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
        private static void Progress(IPainter p, DesignApp app, RooftopRegions r, RooftopRomanceSession s, float now)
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
            var state = new ProgressBarState
            {
                Tint = ProgressTints.Pink,
                Track = track,
                Label = ProgressLabel.None,
                Progress = s.Fill.Shown(target, now),
                Offset = track.Offset(stage, now - s.StageFor(now), SlingshotPhysicsCheckpoints.ScrollDelay),
                SinceReached = reached > 0 && s.ChapterAt >= 0f ? s.Fill.SinceReached(reached, now) : -1f,
            };
            p.Mark("ui.minigame.rooftop.progress");
            ProgressBarParts parts = ProgressBars.Draw(p, r.Bar, state, "ui.minigame.rooftop.progress", (pp, k, box) => Chest(pp, box, k == track.Final));
            if (app.DrawingCovered || s.TipChest >= 0)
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

            p.Mark("font.shop");
            p.PushTransform(0f, 0f, pop, r.Caption.CenterX, r.Caption.CenterY);
            p.Text(text, r.Caption.CenterX, r.Caption.CenterY, NavigationSkin.Balance, C.TextOnColor, r.Caption.Width * 0.94f,
                r.Caption.Height * 0.62f / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
            p.PopTransform();
        }

        /// <summary>
        /// The hearts at the bar's right: a small cream plaque with the heart over its left end and the count (the owner's word of
        /// 2026-12-18: "the number of hearts minimal, a plaque beside the progress bar"); shaking when a tap found too few, a green
        /// "+" at its end while they are short, a tap then giving ten (the prototype's test); a purchase's price drops from it, "−N".
        /// </summary>
        private static void HeartsPlaque(IPainter p, DesignApp app, RooftopRegions r, RooftopRomanceSession s, float now)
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

            if (!app.DrawingCovered)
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
        /// Where the next piece goes (the owner's example of 2026-12-18: "where I can build something, a hand pointing its finger
        /// in a circle"; no green button): a white circle in a blue ring with the pointing hand, breathing and tapping, and a dark
        /// pill beside it with the heart and the price; a tap buys the step (the price's heart and count dimmed while the hearts
        /// are short, a tap then shaking the plaque). Hidden while a step appears; it pops in once the last one is in.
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
            (Box circle, Box pill, bool left, Box touch) = RooftopRomanceLook.Marker(r, game.Next);
            float shake = s.ShortAt >= 0f && now - s.ShortAt < RooftopRomanceLook.ShakeSeconds
                ? (float)Math.Sin((now - s.ShortAt) / RooftopRomanceLook.ShakeSeconds * Math.PI * 6) * (1f - ((now - s.ShortAt) / RooftopRomanceLook.ShakeSeconds)) * circle.Width * 0.06f
                : 0f;
            float scale = pop * RooftopRomanceLook.MarkerBreath(now);
            p.PushTransform(shake, 0f, scale, circle.CenterX, circle.CenterY);

            // The pill behind the circle: the heart and the price, faded while the hearts are short.
            p.Picture("ui.minigame.rooftop.pill", pill, (w, h) => UiRaster.HeaderPill(w, h, C.HeaderPill.WithAlpha(0.82f)));
            (Box heart, Box count) = RooftopRomanceLook.PillParts(circle, pill, left);
            bool short_ = !game.CanBuy;
            if (short_)
            {
                p.PushAlpha(0.55f);
            }

            Heart(p, heart);
            p.Mark("font.shop");
            var letters = new TextLook(C.TextOnColor, C.CreamFace, C.HeaderPill.Darken(0.55f), 0.06f, 0.02f, 0.12f);
            p.Text(game.Cost.ToString(System.Globalization.CultureInfo.InvariantCulture), count.CenterX, count.CenterY, NavigationSkin.Balance, letters.FillTop, count.Width * 1.3f, pill.Height * 0.56f / p.U(NavigationSkin.Balance.Size), letters);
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

            p.PopTransform();

            if (!app.DrawingCovered)
            {
                p.Hit(Kit.Touch(p, touch), () =>
                {
                    RooftopBuy result = s.Buy(app.Now);
                    app.Sound.Play(result == RooftopBuy.Bought ? (s.Game.Finished ? SoundCue.Win : SoundCue.PodDone) : SoundCue.Refused);
                });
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
        internal static Box MarkerTouch(IPainter p, int step) => RooftopRomanceLook.Marker(Regions(p), step).Touch;

        /// <summary>The avatar choice's card parts on this page (the preview's taps).</summary>
        internal static RooftopChoiceRegions ChoiceRegions(IPainter p) =>
            RooftopRomanceLook.Choice(ScreenLayout.Card(p.Width, p.Height, p.Insets, RooftopRomanceLook.ChoiceUnits).Body, p.U(1f));

        /// <summary>
        /// The grand chest's avatar, picked once the terrace is done (the owner's word of 2026-12-18: "at the end the player has to
        /// choose one or the other avatar for 14 February"): the popups' card over the page, no close (one must be taken), its line
        /// over the two avatars side by side with their names, a tap marking one in a green ring with the check, and Choose
        /// taking it (kept with the progress and shown on the profile).
        /// </summary>
        private static void Choice(IPainter p, DesignApp app, RooftopRomanceSession s, float now)
        {
            p.Mark("ui.minigame.rooftop.choice");
            CardRegions card = Kit.Card(p, RooftopRomanceLook.ChoiceUnits, PlaytestText.T("minigame.rooftop.choice_title"), null, Kit.Pop(now - Math.Max(0f, s.ChoiceAt)));
            RooftopChoiceRegions c = RooftopRomanceLook.Choice(card.Body, p.U(1f));
            p.Mark("font.shop");
            var ink = TextLook.Plain(C.InkBrown);
            p.Text(PlaytestText.T("minigame.rooftop.choice_line"), c.Line.CenterX, c.Line.CenterY, NavigationSkin.Balance, C.InkBrown, c.Line.Width, c.Line.Height * 0.62f / p.U(NavigationSkin.Balance.Size), ink);
            for (int i = 0; i < c.Avatars.Length; i++)
            {
                int k = i;
                string id = RooftopPlan.Avatars[i];
                Bloomlings.Client.Meta.Profile.AvatarItem avatar = Bloomlings.Client.Meta.Profile.AvatarCatalog.Get(id)!;
                Box tile = c.Avatars[i];
                bool picked = s.Picked == i;
                float radius = tile.Width * 0.16f;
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

                p.Text(PlaytestText.T("minigame.rooftop.avatar." + avatar.Picture), c.Names[i].CenterX, c.Names[i].CenterY, NavigationSkin.Balance, C.InkBrown, c.Names[i].Width, c.Names[i].Height * 0.7f / p.U(NavigationSkin.Balance.Size), ink);
                p.Hit(Kit.Touch(p, tile), () =>
                {
                    s.Picked = k;
                    app.Sound.Play(SoundCue.Click);
                });
            }

            Kit.PrimaryButton(p, c.Button, PlaytestText.T("minigame.rooftop.choose"), s.Picked < 0 ? null : () =>
            {
                if (s.TakeAvatar(app.Meta.Profile))
                {
                    app.Sound.Play(SoundCue.Win);
                }
            });
            Kit.EndCard(p);
        }

        /// <summary>Once the terrace is done: the prototype's start over, the cream button at the page's foot (no green button).</summary>
        private static void Again(IPainter p, DesignApp app, RooftopRegions r, RooftopRomanceSession s, float now)
        {
            if (!s.Game.Finished || s.Busy(now) || s.Game.ChoosesAvatar)
            {
                return;
            }

            Kit.SecondaryButton(p, r.Again, PlaytestText.T("minigame.rooftop.again"), app.DrawingCovered ? (Action?)null : () =>
            {
                s.Restart(app.Now);
                app.Sound.Play(SoundCue.Click);
            }, style: PopupDesign.Label);
        }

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
            Box marker = hand ? RooftopRomanceLook.Marker(r, game.Next).Touch : new Box(0f, 0f, 0f, 0f);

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
