using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Bloom's Nectar's game in the app's memory (<see cref="BloomNectarGame"/>) with what its page needs beside it: the bar's
    /// checkpoints and when each ingredient was put and each mix made on the page's clock (its motion plays from there).
    /// </summary>
    public sealed partial class BloomNectarSession
    {
        private readonly List<float> _mixAt = new List<float>();
        private readonly float[] _putAt = new float[BloomNectarGame.MaxSlots];
        private readonly bool[] _filled = new bool[BloomNectarGame.MaxSlots];

        public BloomNectarGame Game { get; private set; } = new BloomNectarGame();

        /// <summary>The bar's checkpoints: one a recipe, each its own reward, the chest at the end.</summary>
        public SlingshotPhysicsCheckpoints Checkpoints { get; set; } = new SlingshotPhysicsCheckpoints(NectarRecipes.Rewards(NectarRecipes.All));

        /// <summary>When the recipe on came on, and when it showed guessed (its last mix's marks all shown; −1 before).</summary>
        public float StageAt { get; private set; }

        public float SolvedAt { get; private set; } = -1f;

        /// <summary>The bar's fill in motion (<see cref="ProgressMotion"/>, the owner's word of 2026-12-16: the filling animated).</summary>
        public ProgressMotion Fill { get; } = new ProgressMotion();

        /// <summary>The last chest's opening (the owner's word of 2026-12-23, "the same chest everywhere"): it begins where the last recipe's card came.</summary>
        public ChestEnd Chest { get; } = new ChestEnd(ChestPlan.Nectar);

        /// <summary>When a mix found no drop, and when one found the row not full (−1 never).</summary>
        public float EmptyAt { get; set; } = -1f;

        public float FillAt { get; set; } = -1f;

        /// <summary>When mix <paramref name="n"/> was made (the page's clock).</summary>
        public float MixAt(int n) => n < _mixAt.Count ? _mixAt[n] : float.MaxValue;

        /// <summary>When the row's place <paramref name="slot"/> was filled.</summary>
        public float PutAt(int slot) => slot < _putAt.Length ? _putAt[slot] : 0f;

        /// <summary>Stamps the game's new mixes and puts with the page's clock <paramref name="now"/>.</summary>
        public void Sync(float now)
        {
            BloomNectarGame game = Game;
            bool mixed = false;
            while (_mixAt.Count < game.Guesses.Count)
            {
                _mixAt.Add(now);
                mixed = true;
            }

            for (int i = 0; i < _filled.Length; i++)
            {
                bool filled = i < game.Row.Count && game.Row[i].HasValue;
                if (filled && (!_filled[i] || mixed))
                {
                    _putAt[i] = now;
                }

                _filled[i] = filled;
            }

            if (game.Solved && SolvedAt < 0f)
            {
                SolvedAt = MixAt(game.Guesses.Count - 1) + BloomNectarLook.RevealSeconds(game.Slots);
                if (game.Stage + 1 >= game.StageCount)
                {
                    Chest.Start(SolvedAt + BloomNectarLook.BrewedDelay);
                }
            }
        }

        /// <summary>The next recipe at once, without its passage (<see cref="Pass"/> brings it on in play).</summary>
        public void Next(float now)
        {
            EndPassage();
            Game.NextRecipe();
            Reset(now);
        }

        /// <summary>Starts over from the first recipe (after the last).</summary>
        public void Restart(float now)
        {
            // The drops left stay: they were won on levels.
            int left = Game.Drops;
            Game = new BloomNectarGame();
            Game.AddDrops(left - BloomNectarGame.StartDrops);
            EndPassage();
            Reset(now);
        }

        private void Reset(float now)
        {
            _mixAt.Clear();
            Array.Clear(_filled, 0, _filled.Length);
            StageAt = now;
            SolvedAt = -1f;
            EmptyAt = -1f;
            FillAt = -1f;
            Chest.Reset();
        }
    }

    /// <summary>
    /// Bloom's Nectar's page (the owner's mockup and pictures of 2026-12-16; plan §1.5, "as Wordle"): the owner's market
    /// garden behind it, the header (the blue info button opening the explainer, the owner's logo, the red round close), the
    /// checkpoints' bar with each recipe's reward and the chest, the time left, the owner's jar of nectar standing on the
    /// board's frame, the frame with "Guess the nectar recipe!" and the grid of places (the latest mixes with their marks, the
    /// row being filled under them), the tray of the recipe's ingredients on the owner's plank (the take-back tile first), Mix
    /// and the drops beside it. A tap on an ingredient puts it in the row's first empty place; Mix marks a full row for one
    /// drop, its places turning over one after another: green in its place, yellow in the recipe elsewhere, grey not in it.
    /// The recipe guessed, the passage plays (<c>BloomNectarPassage.cs</c>, the owner's word of 2026-12-23): what the recipe won
    /// springs out of the jar into its checkpoint, the jar tips over and its nectar floods the board, a sign floating in it shows the next
    /// recipe and its rewards, and it runs out over that recipe; after the last one the jar hops and sparkles and the chest opens (<see cref="LastChest"/>). Rewards
    /// are shown, not credited.
    /// </summary>
    public static partial class BloomNectarScreen
    {
        /// <summary>The owner's pictures by the painter's names (the Decor folder).</summary>
        public static readonly string Background = PainterBase.DecorPrefix + OwnerPictures.NectarBackgroundFile;

        public static readonly string Logo = PainterBase.DecorPrefix + OwnerPictures.NectarLogo;

        public static readonly string Jar = PainterBase.DecorPrefix + OwnerPictures.NectarJar;

        public static readonly string Frame = PainterBase.DecorPrefix + OwnerPictures.NectarFrame;

        public static readonly string Tray = PainterBase.DecorPrefix + OwnerPictures.NectarTray;

        public static readonly string Bottle = PainterBase.DecorPrefix + OwnerPictures.NectarBubble;

        /// <summary>An ingredient's picture in a place, by the place's height (the owner's pictures keep their own margin).</summary>
        private const float PlaceIcon = 1.12f;

        public static string Ingredient(NectarIngredient kind) => PainterBase.DecorPrefix + OwnerPictures.NectarIngredientPicture(kind);

        /// <summary>The page's regions for the game's recipe on this painter.</summary>
        public static BloomNectarRegions Regions(IPainter p, BloomNectarGame game) =>
            BloomNectarLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f), game.Slots, game.Kinds.Count, game.FitSlots);

        public static void Draw(IPainter p, DesignApp app, float since)
        {
            BloomNectarSession s = app.Nectar;
            BloomNectarGame game = s.Game;
            s.Sync(app.Now);
            s.Pass(app.Now);
            s.PassageSounds(app.Now, app.Sound.Play);
            p.Mark("ui.minigame.nectar");
            Box screen = new Box(0f, 0f, p.Width, p.Height);
            p.Hit(screen, () => { });
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            BloomNectarRegions r = Regions(p, game);
            float now = app.Now;
            if (game.Stage + 1 >= game.StageCount)
            {
                // The passage into this recipe comes first: its pictures, then the chest's.
                if (s.Passage(now) < 0f)
                {
                    ChestOpeningView.Warm(p, s.Chest.Plan, ChestEnd.Rewards(s.Checkpoints.Chest.Reward));
                }

                if (app.DrawingCovered)
                {
                    s.Chest.Hold(now);
                }

                if (s.Chest.Runs(now))
                {
                    LastChest(p, app, screen, safe, r, s);
                    return;
                }
            }

            // The passage between two recipes (BloomNectarPassage): the tray, Mix, the drops and the bar take no taps until the next
            // recipe's board is clear, the header's buttons do all the time. Where the nectar stands over the page nothing of it is drawn.
            AskForPassage(p, s, safe, now);
            float passage = s.Passage(now), seen = passage >= 0f ? Flow(p, s, safe, passage) : p.Height;
            bool waits = passage >= 0f && passage < s.Moments.Taps;
            p.PushClip(new Box(0f, 0f, p.Width, seen));
            Backdrop(p, screen);
            Header(p, app, r, s);
            Progress(p, r, s, now);
            // The bar takes no tap from the solving mix on either: its popup would hide the passage, which waits for the places to turn.
            if (!waits && s.PassageAt <= now)
            {
                MiniGameStagesCard.BarHit(p, app, r.Bar, MiniGameKind.Nectar);
            }

            OfferCards.Timer(p, r.Timer, OfferCatalog.TimeLeft(SlingshotScreen.UntilFriday(app.LocalNow)), prefix: false);
            if (r.Frame.Top < seen)
            {
                DrawFrame(p, r);
            }

            if (passage < 0f)
            {
                DrawJar(p, r, s, now);
            }

            if (r.Title.Top < seen)
            {
                Title(p, r);
            }

            if (r.Panel.Top < seen)
            {
                Grid(p, r, s, now, seen);
            }

            bool open = !game.Solved && !game.Finished;
            if (r.Tray.Top < seen)
            {
                TrayRow(p, app, r, s, open && !waits);
            }

            if (r.Mix.Top < seen)
            {
                Mix(p, app, r, s, open, now, waits);
                Drops(p, app, r, s, now, waits);
            }

            if (passage >= 0f)
            {
                // It leaps over the board.
                DrawJar(p, r, s, now);
            }

            string? message = null;
            if (open && !waits && game.Drops <= 0)
            {
                message = PlaytestText.T("minigame.nectar.empty");
            }
            else if (open && s.FillAt >= 0f && now - s.FillAt < 1.6f)
            {
                message = PlaytestText.T("minigame.nectar.fill");
            }

            if (message != null)
            {
                Box line = new Box(safe.Left, r.Tray.Top - p.U(56f), safe.Right, r.Tray.Top - p.U(4f));
                p.Mark("font.shop");
                p.Text(message, line.CenterX, line.CenterY, NavigationSkin.Balance, C.TextOnColor, line.Width * 0.9f, p.U(40f) / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
            }

            p.PopClip();
            if (passage >= 0f)
            {
                Passage(p, s, safe, passage, now);
            }
        }

        /// <summary>
        /// The page once the last recipe is brewed (<see cref="ChestOpening"/>): the tray with Mix and the drops, then the board with its jar
        /// drop away, and the chest leaps down onto the stone floor, waits for a tap and opens.
        /// </summary>
        private static void LastChest(IPainter p, DesignApp app, Box screen, Box safe, BloomNectarRegions r, BloomNectarSession s)
        {
            float now = app.Now;
            ChestShow show = ChestOpeningView.Begin(p, app, s.Chest, app.Now, screen, safe, ProgressBarLook.Parts(r.Bar).Final, ChestOpening.SignPlace(r.Timer, p.U(1f)), Backdrop);
            if (ChestOpeningView.PushDrop(p, show, new Box(r.Frame.Left, r.Tray.Top, r.Frame.Right, r.Mix.Bottom), -0.03f, -4f))
            {
                TrayRow(p, app, r, s, false);
                Mix(p, app, r, s, false, now);
                Drops(p, app, r, s, now);
                ChestOpeningView.PopDrop(p);
            }

            if (ChestOpeningView.PushDrop(p, show, new Box(r.Frame.Left, r.Jar.Top, r.Frame.Right, r.Frame.Bottom), 0f, 2.2f))
            {
                DrawFrame(p, r);
                DrawJar(p, r, s, now);
                Title(p, r);
                Grid(p, r, s, now);
                ChestOpeningView.PopDrop(p);
            }

            ChestOpeningView.Taps(p, s.Chest, app.Now, screen);
            Header(p, app, r, s);
            Progress(p, r, s, now);
            OfferCards.Timer(p, r.Timer, OfferCatalog.TimeLeft(SlingshotScreen.UntilFriday(app.LocalNow)), prefix: false);
            ChestOpeningView.Dim(p, show);
            ChestOpeningView.Draw(p, show, ChestEnd.Rewards(s.Checkpoints.Chest.Reward), () => s.Restart(app.Now));
        }

        /// <summary>The owner's market garden behind the page, covering it (the drawn sky and lawn while it is missing).</summary>
        private static void Backdrop(IPainter p, Box screen)
        {
            p.Mark("ui.minigame.nectar.ground");
            if (p.SpriteSize(Background) is (int Width, int Height) size && size.Width > 0 && size.Height > 0)
            {
                float scale = Math.Max(screen.Width / size.Width, screen.Height / size.Height);
                p.Sprite(Background, Box.FromCenter(screen.CenterX, screen.CenterY, size.Width * scale, size.Height * scale));
                return;
            }

            p.FillRoundGradient(new Box(0f, 0f, screen.Width, screen.Height * 0.4f), 0f, C.BackdropSkyTop, C.BackdropSkyBottom);
            p.FillRoundGradient(new Box(0f, screen.Height * 0.4f, screen.Width, screen.Height), 0f, C.BackdropHillFar, C.BackdropHillFar.Darken(0.15f));
        }

        /// <summary>The header: the blue info button (the explainer), the owner's logo, the red round close.</summary>
        private static void Header(IPainter p, DesignApp app, BloomNectarRegions r, BloomNectarSession s)
        {
            // While the solving mix turns over the passage is due: the explainer would hide it.
            Kit.InfoButton(p, r.Info.CenterX, r.Info.CenterY, r.Info.Width, app.DrawingCovered || s.PassageAt > app.Now ? (Action?)null : () => app.OpenExplainer(pp => Guide(pp, app)));
            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", app.CardClose);
            DrawLogo(p, r.Logo);
        }

        private static void DrawLogo(IPainter p, Box box)
        {
            if (p.SpriteSize(Logo) is (int Width, int Height) size)
            {
                p.Mark("ui.minigame.nectar.logo");
                float scale = Math.Min(box.Width / Math.Max(1, size.Width), box.Height / Math.Max(1, size.Height));
                p.Sprite(Logo, Box.FromCenter(box.CenterX, box.CenterY, size.Width * scale, size.Height * scale));
                return;
            }

            Kit.WoodSign(p, Box.FromCenter(box.CenterX, box.CenterY, box.Width, box.Height * 0.62f), PlaytestText.T("minigame.nectar.title"), T.Title, SignDecor.Ivy);
        }

        /// <summary>The recipes brewed <paramref name="now"/>, as the stages popup counts them (<see cref="MiniGameStagesCard"/>): the one solved once its marks have shown.</summary>
        internal static int Reached(BloomNectarSession s, float now)
        {
            BloomNectarGame game = s.Game;
            bool shown = game.Solved && s.SolvedAt >= 0f && now >= s.SolvedAt;
            return Math.Min(s.Checkpoints.Count, game.Stage >= game.StageCount ? game.StageCount : game.Stage + (shown ? 1 : 0));
        }

        /// <summary>How much of the recipe on is done, as the bar shows it: the stages popup's way to the next stage.</summary>
        internal static float Part(BloomNectarSession s, float now) =>
            s.Game.Stage >= s.Game.StageCount || (s.Game.Solved && s.SolvedAt >= 0f && now >= s.SolvedAt) ? 0f : Close(s.Game);

        /// <summary>How close the best mix is: its places found right, short of the whole recipe.</summary>
        private static float Close(BloomNectarGame game)
        {
            int right = 0;
            foreach (NectarGuess guess in game.Guesses)
            {
                int n = 0;
                foreach (NectarMark mark in guess.Marks)
                {
                    n += mark == NectarMark.Right ? 1 : 0;
                }

                right = Math.Max(right, n);
            }

            return 0.85f * right / Math.Max(1, game.Slots);
        }

        /// <summary>The checkpoints' bar (the game's, <see cref="ProgressBars"/>): a recipe a checkpoint with its reward and count, the chest at the end; the fill grows with the places found right.</summary>
        private static void Progress(IPainter p, BloomNectarRegions r, BloomNectarSession s, float now)
        {
            SlingshotPhysicsCheckpoints bar = s.Checkpoints;
            RewardCards.Warm(p, bar);
            ProgressBarState state = BarState(s, now);
            p.Mark("ui.minigame.nectar.progress");
            ProgressBars.Draw(p, r.Bar, state, "ui.minigame.nectar.progress", (pp, k, box) =>
            {
                // As the copies of what the recipe gave come off its checkpoint, its count goes with them.
                SlingshotPhysicsScreen.Checkpoint(pp, bar.All[k], box, k < state.Reached, s.Chest, k == s.PassageFrom && s.Passage(now) >= 0f ? StageReward.Count(now - s.PassageAt) : -1f);
            });
        }

        /// <summary>What the bar shows at <paramref name="now"/>, in the passage too: the plaque, the fill, the last checkpoint reached with its pop and its check.</summary>
        public static ProgressBarState BarState(BloomNectarSession s, float now)
        {
            BloomNectarGame game = s.Game;
            SlingshotPhysicsCheckpoints bar = s.Checkpoints;
            int stage = Math.Min(game.Stage, game.StageCount - 1);
            bool shown = game.Solved && s.SolvedAt >= 0f && now >= s.SolvedAt;
            float within = shown ? 1f : Close(game), filled = s.Fill.Shown(stage + within, now);
            if (s.Passage(now) >= 0f)
            {
                return PassageBar(s, now, filled);
            }

            return s.Chest.OnBar(new ProgressBarState
            {
                Track = bar.Track,
                Label = ProgressLabel.Plaque,
                Text = SlingshotPhysicsScreen.StageText(stage, bar.Count),
                Progress = filled,
                Offset = bar.Offset(stage, now - s.StageAt),
                SinceReached = shown ? s.Fill.SinceReached(stage + 1, now) : -1f,
            }, now);
        }

        /// <summary>The owner's jar standing on the frame in a soft pink glow, hopping and sparkling once the last recipe is guessed, in the passage's pose between two recipes (a drawn jar while it is missing).</summary>
        private static void DrawJar(IPainter p, BloomNectarRegions r, BloomNectarSession s, float now)
        {
            p.Mark("ui.minigame.nectar.jar");
            float since = s.SolvedAt >= 0f ? now - s.SolvedAt : -1f;
            (float hop, float glow) = BloomNectarLook.Brew(since);
            if (s.Passage(now) >= 0f)
            {
                (hop, glow, since) = (0f, 0f, -1f);
            }

            float halo = r.Jar.Width * (0.62f + (0.14f * glow)), soft = JarGlow(s, now);
            p.FillCircle(r.Jar.CenterX, r.Jar.CenterY, halo, C.NectarGlow.WithAlpha((0.18f + (0.22f * glow)) * soft));
            p.FillCircle(r.Jar.CenterX, r.Jar.CenterY, halo * 0.7f, C.CreamTop.WithAlpha((0.22f + (0.25f * glow)) * soft));
            if (s.Passage(now) is float passage && passage >= 0f && s_show is PassageShow show)
            {
                PassageJar(p, show, r.Jar, passage);
                return;
            }

            JarPicture(p, r.Jar.Offset(0f, -hop * r.Jar.Height));
            for (int i = 0; i < BloomNectarLook.Sparkles; i++)
            {
                (float dx, float dy, float size, float alpha) = BloomNectarLook.Sparkle(i, since);
                if (alpha > 0f)
                {
                    Star(p, r.Jar.CenterX + (dx * r.Jar.Height), r.Jar.CenterY + (dy * r.Jar.Height), size * r.Jar.Height, C.CreamTop.WithAlpha(alpha));
                }
            }
        }

        /// <summary>The owner's jar in its box, or a drawn one while it is missing.</summary>
        private static void JarPicture(IPainter p, Box jar)
        {
            if (p.HasSprite(Jar))
            {
                p.Sprite(Jar, jar);
                return;
            }

            Box body = new Box(jar.Left + (jar.Width * 0.08f), jar.Top + (jar.Height * 0.22f), jar.Right - (jar.Width * 0.08f), jar.Bottom);
            p.FillRound(body, body.Width * 0.42f, C.CreamTop.WithAlpha(0.7f));
            p.FillRound(body.Inset(body.Width * 0.06f).Offset(0f, body.Height * 0.12f), body.Width * 0.38f, C.NectarGlow);
            p.FillRound(new Box(jar.Left + (jar.Width * 0.24f), jar.Top + (jar.Height * 0.06f), jar.Right - (jar.Width * 0.24f), jar.Top + (jar.Height * 0.26f)), jar.Height * 0.08f, C.CreamTop);
        }

        /// <summary>A four-pointed sparkle.</summary>
        private static void Star(IPainter p, float cx, float cy, float s, Rgba color)
        {
            float[] points =
            {
                cx, cy - s, cx + (s * 0.22f), cy - (s * 0.22f), cx + s, cy, cx + (s * 0.22f), cy + (s * 0.22f),
                cx, cy + s, cx - (s * 0.22f), cy + (s * 0.22f), cx - s, cy, cx - (s * 0.22f), cy - (s * 0.22f),
            };
            p.FillPolygon(points, 0, 8, color);
        }

        /// <summary>The owner's wooden frame round the cream panel (a 9-slice: its top corners with the leaves and knobs whole, its bars and panel stretched), else a drawn card frame.</summary>
        private static void DrawFrame(IPainter p, BloomNectarRegions r)
        {
            p.Mark("ui.minigame.nectar.frame");
            Box b = r.Frame;
            if (!p.HasSprite(Frame))
            {
                Kit.CardFrame(p, new Box(b.Left, b.Top + ((BloomNectarLook.BarTop) * BloomNectarLook.FrameScale(r)), b.Right, b.Bottom));
                return;
            }

            float k = BloomNectarLook.FrameScale(r);
            float w = BloomNectarLook.FrameWidth, h = BloomNectarLook.FrameHeight, cx = BloomNectarLook.FrameCornerX;
            float top = BloomNectarLook.FrameTop, bottom = BloomNectarLook.FrameBottom;
            float[] sx = { 0f, cx, w - cx, w }, sy = { 0f, top, h - bottom, h };
            float[] dx = { b.Left, (float)Math.Round(b.Left + (cx * k)), (float)Math.Round(b.Right - (cx * k)), b.Right };
            float[] dy = { b.Top, (float)Math.Round(b.Top + (top * k)), (float)Math.Round(b.Bottom - (bottom * k)), b.Bottom };
            const float seam = 0.75f;
            for (int y = 0; y < 3; y++)
            {
                for (int x = 0; x < 3; x++)
                {
                    if (dx[x + 1] > dx[x] && dy[y + 1] > dy[y])
                    {
                        p.SpritePart(Frame, new Box(sx[x], sy[y], sx[x + 1], sy[y + 1]),
                            new Box(dx[x] - (x > 0 ? seam : 0f), dy[y] - (y > 0 ? seam : 0f), dx[x + 1] + (x < 2 ? seam : 0f), dy[y + 1] + (y < 2 ? seam : 0f)));
                    }
                }
            }
        }

        /// <summary>"Guess the nectar recipe!" on the cream pill over the frame's top bar.</summary>
        private static void Title(IPainter p, BloomNectarRegions r)
        {
            Box pill = r.Title;
            Box text = Kit.HasSkin(p, SkinSlices.PillCream) ? Kit.Skin(p, SkinSlices.PillCream, pill) : pill;
            if (!Kit.HasSkin(p, SkinSlices.PillCream))
            {
                Kit.RaisedRow(p, pill, pill.Height / 2f);
            }

            p.Mark("font.shop");
            p.Text(PlaytestText.T("minigame.nectar.guess"), pill.CenterX, pill.CenterY, NavigationSkin.Balance, C.InkBrown, text.Width * 0.94f, pill.Height * 0.46f / p.U(NavigationSkin.Balance.Size), TextLook.Plain(C.InkBrown));
        }

        /// <summary>
        /// The places: the latest mixes with their marks (each place turning over one after another after its mix), the row being
        /// filled under them (an ingredient popping into its place), empty cream wells below; the row shakes when a mix found it
        /// not full. After a passage the empty places hop in as the nectar leaves them; one lower than <paramref name="seen"/> is not drawn.
        /// </summary>
        private static void Grid(IPainter p, BloomNectarRegions r, BloomNectarSession s, float now, float seen = float.MaxValue)
        {
            BloomNectarGame game = s.Game;
            p.Mark("ui.minigame.nectar.place");
            bool open = !game.Solved && !game.Finished;
            (int first, int rowAt) = BloomNectarLook.Shown(r.Rows, game.Guesses.Count, open);
            for (int row = 0; row < r.Rows; row++)
            {
                int mix = first + row;
                float shake = row == rowAt && s.FillAt >= 0f ? BloomNectarLook.Shake(now - s.FillAt) : 0f;
                for (int column = 0; column < r.Columns; column++)
                {
                    Box cell = BloomNectarLook.Cell(r, column, row);
                    if (cell.Top >= seen)
                    {
                        continue;
                    }

                    if (mix < game.Guesses.Count)
                    {
                        NectarGuess guess = game.Guesses[mix];
                        (float scale, bool shows) = BloomNectarLook.Flip(now - s.MixAt(mix), column);
                        Box face = Box.FromCenter(cell.CenterX, cell.CenterY, cell.Width, cell.Height * scale);
                        Place(p, face, shows ? guess.Marks[column] : (NectarMark?)null, guess.Ingredients[column], scale);
                    }
                    else if (row == rowAt && game.Row[column] is NectarIngredient kind)
                    {
                        float pop = BloomNectarLook.Put(now - s.PutAt(column));
                        Box c = cell.Offset(shake * cell.Width * 4f, 0f);
                        Well(p, c, current: true);
                        Ingredient(p, BloomNectarLook.Icon(Box.FromCenter(c.CenterX, c.CenterY, c.Width * pop, c.Height * pop), PlaceIcon), kind);
                    }
                    else
                    {
                        float hop = PlaceScale(s, now, column, cell);
                        if (hop <= 0f)
                        {
                            continue;
                        }

                        if (hop != 1f)
                        {
                            p.PushTransform(0f, 0f, hop, cell.CenterX, cell.CenterY);
                        }

                        Well(p, cell.Offset(row == rowAt ? shake * cell.Width * 4f : 0f, 0f), current: row == rowAt);
                        if (hop != 1f)
                        {
                            p.PopTransform();
                        }
                    }
                }
            }
        }

        /// <summary>An empty place: a cream well pressed into the panel, a little brighter in the row being filled.</summary>
        private static void Well(IPainter p, Box cell, bool current)
        {
            float radius = cell.Height * 0.24f;
            p.FillRound(cell, radius, C.NectarWell.Darken(0.06f));
            p.FillRoundGradient(cell.Inset(cell.Height * 0.04f).Offset(0f, cell.Height * 0.03f), radius * 0.9f, C.NectarWell, current ? C.CreamTop : C.NectarWell.Lighten(0.04f));
            if (current)
            {
                p.StrokeRound(cell.Inset(p.U(1.5f)), radius, p.U(3f), C.WoodMid.WithAlpha(0.9f));
            }
        }

        /// <summary>A mixed place: the ingredient on a candy tile of its mark's colour (cream while it turns over before its mark shows).</summary>
        private static void Place(IPainter p, Box face, NectarMark? mark, NectarIngredient kind, float scale)
        {
            if (face.Height < 1f)
            {
                return;
            }

            if (mark is NectarMark m)
            {
                PlaceFace(p, face, ColorSet.From("nectar.mark." + m, BloomNectarLook.MarkColor(m)));
            }
            else
            {
                Well(p, face, current: true);
            }

            Box icon = BloomNectarLook.Icon(face, PlaceIcon);
            Ingredient(p, Box.FromCenter(icon.CenterX, icon.CenterY, icon.Width, icon.Height * scale), kind);
        }

        /// <summary>A mixed place's candy tile in its mark's colours.</summary>
        private static void PlaceFace(IPainter p, Box face, ColorSet set)
        {
            float radius = Math.Min(face.Height, face.Width) * 0.24f;
            p.FillRound(face, radius, set.Line);
            Box inner = face.Inset(face.Height * 0.05f);
            p.FillRoundGradient(inner, radius * 0.9f, set.Top, set.Lip);
            Box top = new Box(inner.Left + (inner.Width * 0.06f), inner.Top + (inner.Height * 0.06f), inner.Right - (inner.Width * 0.06f), inner.Top + (inner.Height * 0.55f));
            p.FillRoundGradient(top, radius * 0.7f, set.Top.Lighten(0.18f), set.Face);
        }

        /// <summary>An ingredient: the owner's picture, or a drawn disc of its hue while it is missing.</summary>
        internal static void Ingredient(IPainter p, Box box, NectarIngredient kind)
        {
            if (box.Width < 1f || box.Height < 1f)
            {
                return;
            }

            p.Mark("ui.minigame.nectar.ingredient");
            string name = Ingredient(kind);
            if (p.HasSprite(name))
            {
                p.Sprite(name, box);
                return;
            }

            Rgba hue = BloomNectarLook.FallbackColor(kind);
            p.FillCircle(box.CenterX, box.CenterY, Math.Min(box.Width, box.Height) * 0.36f, hue.Darken(0.25f));
            p.FillCircle(box.CenterX, box.CenterY - (box.Height * 0.02f), Math.Min(box.Width, box.Height) * 0.32f, hue);
            p.FillCircle(box.CenterX - (box.Width * 0.1f), box.CenterY - (box.Height * 0.12f), Math.Min(box.Width, box.Height) * 0.08f, C.CreamTop.WithAlpha(0.7f));
        }

        /// <summary>
        /// The tray: the owner's plank (a 9-slice by its rounded ends) with the take-back tile and one cream tile an ingredient of
        /// the recipe; an ingredient the mixes showed not in the recipe fades. A tap puts the ingredient in the row's first empty
        /// place; the take-back tile takes back the one put last. After a passage the ingredients hop in as the nectar leaves the tray.
        /// </summary>
        private static void TrayRow(IPainter p, DesignApp app, BloomNectarRegions r, BloomNectarSession s, bool open)
        {
            BloomNectarGame game = s.Game;
            p.Mark("ui.minigame.nectar.tray");
            DrawTray(p, r.Tray);
            for (int i = 0; i < r.TrayTiles.Count; i++)
            {
                Box tile = r.TrayTiles[i];
                Kit.RaisedRow(p, tile, tile.Height * 0.22f);
                if (i == 0)
                {
                    bool any = game.Filled > 0;
                    UndoGlyph(p, tile.Inset(tile.Width * 0.24f), any && open ? 1f : 0.4f);
                    if (open)
                    {
                        p.Hit(r.TrayHits[0], () =>
                        {
                            if (s.Game.Undo() >= 0)
                            {
                                app.Sound.Play(SoundCue.Tap);
                            }
                        });
                    }

                    continue;
                }

                NectarIngredient kind = game.Kinds[i - 1];
                bool absent = game.Known(kind) == NectarMark.Absent;
                if (absent)
                {
                    p.PushAlpha(0.38f);
                }

                float hop = TileScale(s, app.Now, i - 1);
                if (hop > 0f)
                {
                    Box icon = BloomNectarLook.Icon(tile, 1.02f);
                    Ingredient(p, hop == 1f ? icon : Box.FromCenter(icon.CenterX, icon.CenterY, icon.Width * hop, icon.Height * hop), kind);
                }

                if (absent)
                {
                    p.PopAlpha();
                }

                if (open)
                {
                    p.Hit(r.TrayHits[i], () =>
                    {
                        if (s.Game.Put(kind) >= 0)
                        {
                            app.Sound.Play(SoundCue.Tap);
                        }
                        else
                        {
                            app.Sound.Play(SoundCue.Refused);
                        }
                    });
                }
            }

            // The thin line after the take-back tile (the mockup's).
            if (r.TrayTiles.Count > 1)
            {
                float x = (r.TrayTiles[0].Right + r.TrayTiles[1].Left) / 2f;
                p.Line(x, r.TrayTiles[0].Top + (r.TrayTiles[0].Height * 0.12f), x, r.TrayTiles[0].Bottom - (r.TrayTiles[0].Height * 0.12f), p.U(3f), C.WoodDark.WithAlpha(0.45f));
            }
        }

        /// <summary>The owner's plank (its rounded ends whole, its middle stretched), else a drawn wooden plank.</summary>
        private static void DrawTray(IPainter p, Box b)
        {
            if (!p.HasSprite(Tray))
            {
                p.FillRound(b, b.Height / 2f, C.WoodLine);
                p.FillRoundGradient(b.Inset(b.Height * 0.08f), b.Height * 0.42f, C.ButtonOrange, C.WoodDark);
                return;
            }

            float k = b.Height / BloomNectarLook.TrayPictureHeight, end = BloomNectarLook.TrayEnd, w = BloomNectarLook.TrayWidth, h = BloomNectarLook.TrayPictureHeight;
            float[] sx = { 0f, end, w - end, w };
            float[] dx = { b.Left, (float)Math.Round(b.Left + (end * k)), (float)Math.Round(b.Right - (end * k)), b.Right };
            const float seam = 0.75f;
            for (int x = 0; x < 3; x++)
            {
                if (dx[x + 1] > dx[x])
                {
                    p.SpritePart(Tray, new Box(sx[x], 0f, sx[x + 1], h), new Box(dx[x] - (x > 0 ? seam : 0f), b.Top, dx[x + 1] + (x < 2 ? seam : 0f), b.Bottom));
                }
            }
        }

        /// <summary>The take-back arrow: a brown arc turning back to the left with its head at its start.</summary>
        private static void UndoGlyph(IPainter p, Box box, float alpha)
        {
            p.Mark("ui.minigame.nectar.undo");
            float cx = box.CenterX, cy = box.CenterY + (box.Height * 0.05f), radius = box.Width * 0.34f, width = box.Width * 0.13f;
            const int steps = 14;
            var arc = new float[(steps + 1) * 2];
            for (int i = 0; i <= steps; i++)
            {
                double a = (-150.0 + (240.0 * i / steps)) * Math.PI / 180.0;
                arc[i * 2] = cx + ((float)Math.Cos(a) * radius);
                arc[(i * 2) + 1] = cy + ((float)Math.Sin(a) * radius);
            }

            Rgba ink = C.InkBrown.WithAlpha(alpha);
            p.StrokePolygon(arc, 0, steps + 1, width, ink, closed: false);
            float hx = arc[0], hy = arc[1], s = width * 1.5f;
            float[] head = { hx - (s * 1.1f), hy - (s * 0.1f), hx + (s * 0.55f), hy - (s * 0.9f), hx + (s * 0.35f), hy + (s * 0.85f) };
            p.FillPolygon(head, 0, 3, ink);
        }

        /// <summary>Mix (the owner's green pill): a full row mixes for a drop; a row not full shakes and says so, no drop shakes the drops. While it <paramref name="waits"/> for the nectar to run out it is drawn ready, without taking taps.</summary>
        private static void Mix(IPainter p, DesignApp app, BloomNectarRegions r, BloomNectarSession s, bool open, float now, bool waits = false)
        {
            Action? mix = !open ? null : waits ? MixWaits : () =>
            {
                BloomNectarGame game = s.Game;
                if (!game.RowFull)
                {
                    s.FillAt = app.Now;
                    app.Sound.Play(SoundCue.Refused);
                }
                else if (game.Drops <= 0)
                {
                    s.EmptyAt = app.Now;
                    app.Sound.Play(SoundCue.Refused);
                }
                else if (game.Mix() is NectarGuess guess)
                {
                    app.Sound.Play(guess.Solved ? SoundCue.Clear : SoundCue.Tap);
                }
            };
            float beat = s.Passage(now) is float passage && passage >= 0f && s_show is PassageShow show ? BloomNectarPassage.MixScale(show.Scene, passage) : 1f;
            p.PushTransform(0f, 0f, beat, r.Mix.CenterX, r.Mix.CenterY);
            Kit.PrimaryButton(p, r.Mix, PlaytestText.T("minigame.nectar.mix"), mix);
            p.PopTransform();
        }

        /// <summary>
        /// The drops beside Mix: the owner's bottle with the count on it (a mix costs one), the green "+" once none is left (a tap
        /// then gets more: the prototype's test); it shakes when a mix found no drop.
        /// </summary>
        private static void Drops(IPainter p, DesignApp app, BloomNectarRegions r, BloomNectarSession s, float now, bool waits = false)
        {
            BloomNectarGame game = s.Game;
            p.Mark("ui.minigame.nectar.drops");
            Box box = r.Drops;
            if (s.EmptyAt >= 0f)
            {
                box = box.Offset(BloomNectarLook.Shake(now - s.EmptyAt) * box.Width * 1.2f, 0f);
            }

            Box bottle = Box.FromCenter(box.CenterX, box.CenterY - (box.Height * 0.06f), box.Width * 0.98f, box.Width * 0.98f * 455f / 512f);
            if (p.HasSprite(Bottle))
            {
                p.Sprite(Bottle, bottle);
            }
            else
            {
                p.FillCircle(bottle.CenterX, bottle.CenterY, bottle.Height * 0.4f, C.NectarGlow);
                p.FillCircle(bottle.CenterX - (bottle.Width * 0.1f), bottle.CenterY - (bottle.Height * 0.12f), bottle.Height * 0.1f, C.CreamTop.WithAlpha(0.7f));
            }

            Box count = new Box(box.Left + (box.Width * 0.2f), box.Bottom - (box.Height * 0.4f), box.Right - (box.Width * 0.2f), box.Bottom + (box.Height * 0.02f));
            Count(p, count, PlaytestText.F("minigame.nectar.count", game.Drops));
            if (game.Drops <= 0)
            {
                Box plus = Box.FromCenter(box.Right - (box.Width * 0.14f), box.Top + (box.Height * 0.16f), box.Width * 0.34f, box.Width * 0.34f);
                if (p.HasSprite(GameNavigationDesign.Plus))
                {
                    p.Sprite(GameNavigationDesign.Plus, plus);
                }
                else
                {
                    p.FillCircle(plus.CenterX, plus.CenterY, plus.Width / 2f, C.ButtonPrimary);
                    p.Line(plus.CenterX - (plus.Width * 0.22f), plus.CenterY, plus.CenterX + (plus.Width * 0.22f), plus.CenterY, plus.Width * 0.12f, C.TextOnColor);
                    p.Line(plus.CenterX, plus.CenterY - (plus.Width * 0.22f), plus.CenterX, plus.CenterY + (plus.Width * 0.22f), plus.Width * 0.12f, C.TextOnColor);
                }
            }

            if (waits)
            {
                return;
            }

            p.Hit(r.Drops, () =>
            {
                if (s.Game.Drops <= 0)
                {
                    s.Game.AddDrops(BloomNectarGame.TestDrops);
                }

                app.Sound.Play(SoundCue.Click);
            });
        }

        /// <summary>A count in the game's letters (white Lilita One in a dark brown outline).</summary>
        private static void Count(IPainter p, Box box, string text)
        {
            p.Mark("font.shop");
            TextLook look = NavigationSkin.TitleLetters;
            p.Text(text, box.CenterX, box.CenterY, OfferLook.CountType, look.FillTop, box.Width * 1.2f, box.Height * 0.92f / p.U(OfferLook.CountType.Size), look);
        }

        /// <summary>
        /// Bloom's Nectar's explainer (<see cref="Explainers"/>, as the other mini-games'): the logo bright; the bar and the jar lit,
        /// their caption under the jar (guess the recipe for the rewards); the marks' three colours as a picture with their caption
        /// over the grid; the tray and Mix lit, their caption over the tray (tap the ingredients, then Mix, a drop a mix).
        /// </summary>
        public static Explainer Guide(IPainter p, DesignApp app)
        {
            BloomNectarGame game = app.Nectar.Game;
            float u = p.U(1f);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            BloomNectarRegions r = Regions(p, game);
            if (app.Nectar.Chest.Runs(app.Now))
            {
                return ChestOpeningView.Guide(p, app.Nectar.Chest.Plan, DrawLogo, r.Logo, ProgressBarLook.Parts(r.Bar).Final, ChestOpening.SignPlace(r.Timer, u));
            }

            var ex = new Explainer { Logo = DrawLogo, LogoBox = r.Logo };

            var recipe = new ExplainItem(PlaytestText.T("minigame.nectar.explain.recipe")) { CaptionUnits = 48f };
            (_, float recipeLine, _) = Explainers.Caption(p, recipe);
            recipe.At(safe.CenterX, r.Panel.Top + p.U(90f) + recipeLine)
                .Spot(new Box(r.Bar.Left, r.Bar.Top - (ProgressBarLook.PlaqueRise * r.Bar.Height), r.Bar.Right, r.Bar.Bottom), 8f, (r.Bar.Height / 2f / u) + 8f)
                .SpotCircle(r.Jar.CenterX, r.Jar.CenterY, r.Jar.Width * 0.62f)
                .ArrowTo(r.Jar, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.5f);
            ex.Items.Add(recipe);

            var marks = new ExplainItem(PlaytestText.T("minigame.nectar.explain.marks")) { CaptionUnits = 40f };
            (_, float marksLine, _) = Explainers.Caption(p, marks);
            float cell = p.U(150f);
            Box art = Box.FromCenter(safe.CenterX, r.Panel.CenterY - p.U(10f), (cell * 3f) + p.U(40f), cell * BloomNectarLook.CellAspect);
            marks.Art(art, (pp, box) =>
            {
                float w = (box.Width - pp.U(40f)) / 3f;
                NectarMark[] order = { NectarMark.Right, NectarMark.Elsewhere, NectarMark.Absent };
                NectarIngredient[] kinds = { NectarIngredient.Hibiscus, NectarIngredient.Lemon, NectarIngredient.Mint };
                for (int i = 0; i < 3; i++)
                {
                    Box face = new Box(box.Left + (i * (w + pp.U(20f))), box.Top, box.Left + (i * (w + pp.U(20f))) + w, box.Bottom);
                    Place(pp, face, order[i], kinds[i], 1f);
                }
            });
            marks.At(safe.CenterX, art.Bottom + p.U(40f) + marksLine);
            ex.Items.Add(marks);

            var mix = new ExplainItem(PlaytestText.T("minigame.nectar.explain.mix")) { CaptionUnits = 46f };
            (_, float mixLine, _) = Explainers.Caption(p, mix);
            mix.At(safe.CenterX, r.Tray.Top - p.U(130f) - mixLine)
                .Spot(r.Tray, 6f, (r.Tray.Height / 2f / u) + 6f)
                .Spot(r.Mix, 8f, (r.Mix.Height / 2f / u) + 8f)
                .ArrowTo(r.Tray, ExplainerEdge.Top, ExplainerEdge.Bottom, 0.5f);
            ex.Items.Add(mix);
            // "Tap to continue" between the marks' caption and the tray's.
            float marksBottom = art.Bottom + p.U(40f) + (2f * marksLine), mixTop = r.Tray.Top - p.U(130f) - (2f * mixLine);
            ex.TapY = (marksBottom + mixTop) / 2f;
            return ex;
        }
    }
}
