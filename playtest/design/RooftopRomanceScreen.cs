using System;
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

        /// <summary>The bar's checkpoints: a chapter's chest each, the grand chest at the end.</summary>
        public SlingshotPhysicsCheckpoints Checkpoints { get; } = new SlingshotPhysicsCheckpoints(RooftopPlan.Rewards());

        /// <summary>The bar's fill in motion (<see cref="ProgressMotion"/>).</summary>
        public ProgressMotion Fill { get; } = new ProgressMotion();

        /// <summary>When the last step was bought (−1 none since the page came: the scene shows as it is), and which.</summary>
        public float BoughtAt { get; private set; } = -1f;

        public int BoughtStep { get; private set; } = -1;

        /// <summary>When a tap found too few hearts (−1 never), and when the last chapter's chest opened (−1 none).</summary>
        public float ShortAt { get; set; } = -1f;

        public float ChapterAt { get; private set; } = -1f;

        /// <summary>When the chapter on came on (its checkpoint's scroll waits from here).</summary>
        public float StageAt { get; private set; } = -10f;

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
            BoughtAt = -1f;
            BoughtStep = -1;
            ShortAt = -1f;
            ChapterAt = -1f;
            StageAt = now - 10f;
            Save();
        }

        /// <summary>The playtest's own jump (the preview's frames): the terrace at <paramref name="progress"/> with <paramref name="hearts"/>, shown at once.</summary>
        public void Set(int progress, int hearts, float now)
        {
            Game = new RooftopRomanceGame(progress, hearts);
            BoughtAt = -1f;
            BoughtStep = -1;
            ShortAt = -1f;
            ChapterAt = -1f;
            StageAt = now - 10f;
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
            Progress(p, r, s, now);
            MiniGameStagesCard.BarHit(p, app, r.Bar, MiniGameKind.Rooftop);
            OfferCards.Timer(p, r.Timer, OfferCatalog.TimeLeft(HeartWeekLook.EndsAt(app.LocalNow) - app.LocalNow), prefix: false);
            HeartsPlaque(p, app, r, s, now);
            Marker(p, app, r, s, now);
            Caption(p, r, s, now);
            Again(p, app, r, s, now);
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

        /// <summary>The chests reached, as the stages popup counts them (<see cref="MiniGameStagesCard"/>).</summary>
        internal static int Reached(RooftopRomanceSession s) => RooftopPlan.ChaptersDone(s.Game.Progress);

        /// <summary>
        /// The checkpoints' bar (the game's, <see cref="ProgressBars"/>, pink for the Valentine's terrace): a chapter's chest a
        /// checkpoint, the grand chest at the end (chests only, the plan's); the fill runs along the chapter's steps once the step's objects
        /// are in; the plaque counts the steps, "Stage 7/19" (the owner's demo's "7 / 19").
        /// </summary>
        private static void Progress(IPainter p, RooftopRegions r, RooftopRomanceSession s, float now)
        {
            RooftopRomanceGame game = s.Game;
            SlingshotPhysicsCheckpoints bar = s.Checkpoints;
            int progress = game.Progress;
            // The fill waits for the objects to land.
            if (s.Busy(now))
            {
                progress = Math.Max(0, progress - 1);
            }

            float target = RooftopPlan.Along(progress);
            int reached = RooftopPlan.ChaptersDone(progress);
            int stage = Math.Min(bar.Count - 1, reached);
            var state = new ProgressBarState
            {
                Tint = ProgressTints.Pink,
                Track = bar.Track,
                Label = ProgressLabel.Plaque,
                Text = PlaytestText.F("minigame.stage", progress, RooftopPlan.LastStep),
                Progress = s.Fill.Shown(target, now),
                Offset = bar.Offset(stage, now - s.StageAt),
                SinceReached = reached > 0 && s.ChapterAt >= 0f ? s.Fill.SinceReached(reached, now) : -1f,
            };
            p.Mark("ui.minigame.rooftop.progress");
            ProgressBars.Draw(p, r.Bar, state, "ui.minigame.rooftop.progress", (pp, k, box) => Chest(pp, box, k == bar.Count - 1));
        }

        /// <summary>
        /// A checkpoint on the bar: only chests (the base plan's "a bar with intermediate chests"): the owner's Valentine chest
        /// of Heart Week for a chapter, his grand chest at the end (the album's chest while one is missing); what each holds
        /// shows in the stages popup.
        /// </summary>
        internal static void Chest(IPainter p, Box box, bool grand)
        {
            p.Mark("ui.minigame.rooftop.chest");
            string picture = PainterBase.DecorPrefix + (grand ? HeartWeekMap.GrandChest : HeartWeekMap.Chest);
            Box b = box;
            if (!Kit.OwnerPicture(p, picture, b) && !Kit.OwnerPicture(p, PainterBase.AlbumPrefix + Bloomlings.Client.Meta.Album.AlbumCatalog.ChestPicture, b))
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

        /// <summary>A glossy red heart in a deep line, a white shine at its upper left (the hearts' icon).</summary>
        internal static void Heart(IPainter p, Box box)
        {
            p.Mark("ui.minigame.rooftop.heart");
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
            Box hand = Box.FromCenter(circle.CenterX + (rad * 0.02f) - (tap * 0.35f), circle.CenterY + (rad * 0.06f) - tap, rad * 1.5f, rad * 1.5f);
            p.PushRotate(-20f, hand.CenterX, hand.CenterY);
            Hand(p, hand);
            p.PopTransform();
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
        /// A white cartoon glove pointing its finger up (the owner's example of 2026-12-18), in a navy line: the palm and the cuff,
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

        /// <summary>Once the terrace is done: the prototype's start over, the cream button at the page's foot (no green button).</summary>
        private static void Again(IPainter p, DesignApp app, RooftopRegions r, RooftopRomanceSession s, float now)
        {
            if (!s.Game.Finished || s.Busy(now))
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
        /// The (i)'s explainer over the page (the game's, <see cref="Explainer"/>): the chests along the bar, the pointing hand where
        /// the next piece goes (its sketch faint under it), and the hearts' plaque.
        /// </summary>
        public static Explainer Guide(IPainter p, DesignApp app)
        {
            RooftopRomanceGame game = app.Rooftop.Game;
            float u = p.U(1f);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            RooftopRegions r = Regions(p);
            var ex = new Explainer { Logo = DrawLogo, LogoBox = r.Logo };

            var chests = new ExplainItem(PlaytestText.T("minigame.rooftop.explain.chests")) { CaptionUnits = 44f };
            (_, float chestsLine, _) = Explainers.Caption(p, chests);
            float chestsY = r.Timer.Bottom + p.U(150f) + chestsLine;
            chests.At(safe.CenterX, chestsY)
                .Spot(r.Bar, 8f, (r.Bar.Height / 2f / u) + 8f)
                .ArrowTo(r.Bar, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.6f);
            ex.Items.Add(chests);

            var sketch = new ExplainItem(PlaytestText.T("minigame.rooftop.explain.sketch")) { CaptionUnits = 44f };
            Box marker = RooftopRomanceLook.Marker(r, Math.Min(RooftopPlan.LastStep, game.Next)).Touch;
            bool above = marker.CenterY > safe.CenterY;
            sketch.At(safe.CenterX, above ? marker.Top - p.U(170f) : marker.Bottom + p.U(170f))
                .Spot(marker, 10f, 40f)
                .ArrowTo(marker, above ? ExplainerEdge.Top : ExplainerEdge.Bottom, above ? ExplainerEdge.Bottom : ExplainerEdge.Top, 0.5f);
            ex.Items.Add(sketch);

            var hearts = new ExplainItem(PlaytestText.T("minigame.rooftop.explain.hearts")) { CaptionUnits = 44f };
            (_, float heartsLine, _) = Explainers.Caption(p, hearts);
            hearts.At(safe.CenterX, chestsY + p.U(120f) + (2f * heartsLine))
                .Spot(r.Hearts, 8f, (r.Hearts.Height / 2f / u) + 8f)
                .ArrowTo(r.Hearts, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.6f);
            ex.Items.Add(hearts);
            ex.TapY = above ? Math.Min(safe.Bottom - p.U(140f), marker.Bottom + p.U(220f)) : Math.Max(marker.Bottom + p.U(380f), safe.CenterY);
            return ex;
        }
    }
}
