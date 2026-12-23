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
    /// Sprig's Garden's game in the app's memory (<see cref="SprigGardenGame"/>) with what its page needs beside it: the bar's
    /// checkpoints and when each dig and found shape was first seen on the page's clock (its motion plays from there).
    /// </summary>
    public sealed partial class SprigGardenSession
    {
        private readonly List<float> _digAt = new List<float>();
        private readonly List<float> _foundAt = new List<float>();
        private int _hits;
        private int _pops;

        public SprigGardenGame Game { get; private set; } = new SprigGardenGame();

        /// <summary>The bar's checkpoints: one a garden, each its own rewards, the chest at the end. The page takes every reward from them (<see cref="RewardsOf"/>).</summary>
        public SlingshotPhysicsCheckpoints Checkpoints { get; set; } = new SlingshotPhysicsCheckpoints(GardenStages.Rewards(GardenStages.All));

        /// <summary>When the garden on came on, when it was done (−1 before), and when a tap found no shovel (−1 never).</summary>
        public float StageAt { get; private set; }

        public float ClearedAt { get; private set; } = -1f;

        /// <summary>The bar's fill in motion (<see cref="ProgressMotion"/>, the owner's word of 2026-12-16: the filling animated).</summary>
        public ProgressMotion Fill { get; } = new ProgressMotion();

        public float EmptyAt { get; set; } = -1f;

        /// <summary>
        /// The last chest's opening (the owner's word of 2026-12-23, "a proper opening animation of the chest at the end"): it begins with the
        /// last garden done, at <see cref="ClearedAt"/>.
        /// </summary>
        public ChestEnd Chest { get; } = new ChestEnd(ChestPlan.Garden);

        /// <summary>When dig <paramref name="order"/> showed (the page's clock).</summary>
        public float DigAt(int order) => order < _digAt.Count ? _digAt[order] : float.MaxValue;

        /// <summary>When the <paramref name="n"/>-th found shape (<see cref="SprigGardenGame.FoundOrder"/>) was found.</summary>
        public float FoundAt(int n) => n < _foundAt.Count ? _foundAt[n] : float.MaxValue;

        /// <summary>When the <paramref name="n"/>-th found shape's last block landed in its silhouette in the "Find:" panel.</summary>
        public float LandedAt(int n) => n < _foundAt.Count ? _foundAt[n] + SprigGardenLook.LandedAfter() : float.MaxValue;

        /// <summary>The shapes whose blocks have all landed in the "Find:" panel at <paramref name="now"/>.</summary>
        public int Landed(float now)
        {
            int landed = 0;
            for (int n = 0; n < _foundAt.Count; n++)
            {
                landed += now >= LandedAt(n) ? 1 : 0;
            }

            return landed;
        }

        /// <summary>Stamps the game's new digs and found shapes with the page's clock <paramref name="now"/>.</summary>
        public void Sync(float now)
        {
            SprigGardenGame game = Game;
            while (_digAt.Count < game.Digs.Count)
            {
                _digAt.Add(now);
            }

            while (_foundAt.Count < game.FoundOrder.Count)
            {
                // A shape is found once the gem of its last bed is out of the earth.
                float last = now;
                foreach (GardenDig dig in game.Digs)
                {
                    if (dig.Shape == game.FoundOrder[_foundAt.Count])
                    {
                        last = Math.Max(last, _digAt[dig.Order]);
                    }
                }

                _foundAt.Add(last + SprigGardenDig.GemOutAt);
            }

            if (game.StageCleared && ClearedAt < 0f)
            {
                ClearedAt = _foundAt.Count > 0 ? LandedAt(_foundAt.Count - 1) : now;
                if (game.Stage + 1 >= game.StageCount)
                {
                    Chest.Start(ClearedAt);
                }
            }
        }

        /// <summary>
        /// The digs' sounds as the page's clock comes to them: the trowel going in (<see cref="SprigGardenDig.HitAt"/>) and a gem
        /// hopping out (<see cref="SprigGardenDig.GemPopAt"/>), each once and a little early, as a phone takes longer to sound than to
        /// show; one long past (the page was closed) stays silent.
        /// </summary>
        public void Sounds(float now, Action<SoundCue> play)
        {
            const float early = 0.04f, late = 0.25f;
            now += early;
            for (; _hits < _digAt.Count && now >= _digAt[_hits] + SprigGardenDig.HitAt; _hits++)
            {
                if (now < _digAt[_hits] + SprigGardenDig.HitAt + late)
                {
                    play(SoundCue.Dig);
                }
            }

            for (; _pops < _digAt.Count && now >= _digAt[_pops] + SprigGardenDig.GemPopAt; _pops++)
            {
                if (Game.Digs[_pops].Shape >= 0 && now < _digAt[_pops] + SprigGardenDig.GemPopAt + late)
                {
                    play(SoundCue.Clear);
                }
            }

            PassageSounds(now, late, play);
        }

        /// <summary>The next garden at once, without its passage (<see cref="Pass"/> brings it on in play).</summary>
        public void Next(float now)
        {
            EndPassage();
            Game.NextStage();
            Reset(now);
        }

        /// <summary>Starts over from the first garden (after the last), with the shovels left of the round before: they were won on levels.</summary>
        public void Restart(float now)
        {
            int left = Game.Shovels;
            Game = new SprigGardenGame();
            Game.AddShovels(left - SprigGardenGame.StartShovels);
            EndPassage();
            Reset(now);
        }

        private void Reset(float now)
        {
            _digAt.Clear();
            _foundAt.Clear();
            _hits = 0;
            _pops = 0;
            StageAt = now;
            ClearedAt = -1f;
            EmptyAt = -1f;
            Chest.Reset();
        }
    }

    /// <summary>
    /// Sprig's Garden's page (the owner's mockup and pictures of 2026-12-15: "the logic as in Battleship: the player opens the
    /// beds, and under them are shapes, gems, as in Tetris; collect shovels and dig by tapping a bed"): the owner's garden
    /// behind it, the header (the blue info button opening the explainer, the owner's logo, the red round close), the
    /// checkpoints' bar with each garden's reward and the chest, the time left, the "Find:" panel with the garden's shapes
    /// (each checked once found), the beds in the owner's wooden frame (the owner's soil tiles; the trowel digs a tapped one,
    /// <c>SprigGardenBeds.cs</c>, a gem's block hops out where a shape lies, a found shape glows), and the shovel at the bottom with its count and
    /// its "+" (no bomb and no radar: the owner's word of 2026-12-15). A tap on a bed digs it for one shovel. The garden
    /// done, the passage plays (<c>SprigGardenPassage.cs</c>, the owner's word of 2026-12-23): earth slides down over the page, a sign shows
    /// the next garden and its reward, and the trowel digs that garden out; after the last garden the chest at the bar's end opens
    /// (<c>SprigGardenChest.cs</c>, the owner's word of that day). Rewards are shown, not credited.
    /// </summary>
    public static partial class SprigGardenScreen
    {
        /// <summary>The owner's pictures by the painter's names (the Decor folder).</summary>
        public static readonly string Background = PainterBase.DecorPrefix + OwnerPictures.GardenBackgroundFile;

        public static readonly string Logo = PainterBase.DecorPrefix + OwnerPictures.GardenLogo;

        public static readonly string Frame = PainterBase.DecorPrefix + OwnerPictures.GardenFrame;

        public static readonly string Tile = PainterBase.DecorPrefix + OwnerPictures.GardenTile;

        /// <summary>The gems' sheet (<see cref="SprigGardenGemSheet"/>).</summary>
        public static readonly string Gems = PainterBase.DecorPrefix + OwnerPictures.GardenGems;

        public static void Draw(IPainter p, DesignApp app, float since)
        {
            SprigGardenSession s = app.Garden;
            SprigGardenGame game = s.Game;
            s.Sync(app.Now);
            s.Pass(app.Now, app.DrawingCovered);
            s.Sounds(app.Now, app.Sound.Play);
            p.Mark("ui.minigame.garden");
            Box screen = new Box(0f, 0f, p.Width, p.Height);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            SprigGardenRegions r = SprigGardenLook.Page(safe, p.U(1f), game.Width, game.Height, game.FitColumns, game.FitRows);
            if (game.Stage + 1 >= game.StageCount && s.Passage(app.Now) < 0f)
            {
                ChestOpeningView.Warm(p, s.Chest.Plan, ChestEnd.Rewards(s.Checkpoints.Chest.Reward));
            }

            if (app.DrawingCovered)
            {
                s.Chest.Hold(app.Now);
            }

            if (s.Chest.Runs(app.Now))
            {
                LastChest(p, app, screen, safe, r, s);
                return;
            }

            p.Hit(screen, () => { });

            // The passage between two gardens (SprigGardenPassage) lies over the page; where its earth does nothing of the page is drawn: only what is
            // still under the slide's foot, and what shows in the trench. Under all of it only the header's buttons work.
            AskForPassage(p, s, safe, app.Now);
            float passage = s.Passage(app.Now);
            if (passage >= 0f && SprigGardenPassage.Shut(passage))
            {
                Header(p, app, r);
                AskForPage(p, app);
            }
            else if (passage >= 0f && SprigGardenPassage.Seen(Show(p, s, safe).Scene, passage) is Box seen)
            {
                float u = p.U(1f);
                p.PushClip(new Box(seen.Left * u, seen.Top * u, seen.Right * u, seen.Bottom * u));
                Page(p, app);
                p.PopClip();
            }
            else
            {
                Page(p, app);
            }

            if (passage >= 0f)
            {
                Passage(p, s, safe, passage, app.Now);
            }
        }

        /// <summary>
        /// The page itself with the garden on. In a passage the beds, the shovel and the bar take no taps until the next garden's beds are clear, the
        /// header's buttons do all the time; the page under the opening earth settles from a little larger.
        /// </summary>
        private static void Page(IPainter p, DesignApp app)
        {
            SprigGardenSession s = app.Garden;
            SprigGardenGame game = s.Game;
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            SprigGardenRegions r = SprigGardenLook.Page(safe, p.U(1f), game.Width, game.Height, game.FitColumns, game.FitRows);
            float passage = s.Passage(app.Now), settle = SprigGardenPassage.PageScale(passage);
            bool waits = passage >= 0f && passage < SprigGardenPassage.TapsAt;
            // Its header, still under the earth as it settles, keeps its place.
            p.PushTransform(0f, 0f, settle, r.Board.CenterX, r.Board.CenterY);
            Backdrop(p, new Box(0f, 0f, p.Width, p.Height));
            p.PopTransform();
            Header(p, app, r);
            p.PushTransform(0f, 0f, settle, r.Board.CenterX, r.Board.CenterY);
            Progress(p, r, s, app.Now);
            // The bar takes no tap from a garden's last dig on: its popup would hide the passage, or the last chest, which wait for the last gem.
            if (!waits && !game.StageCleared && s.PassageAt <= app.Now)
            {
                MiniGameStagesCard.BarHit(p, app, r.Bar, MiniGameKind.Garden);
            }

            OfferCards.Timer(p, r.Timer, OfferCatalog.TimeLeft(SlingshotScreen.UntilFriday(app.LocalNow)), prefix: false);
            Find(p, r, s, app.Now);
            Board(p, r, s, app.Now);
            Flights(p, r, s, app.Now);
            bool open = !game.StageCleared && !game.Finished && !waits;
            if (open)
            {
                p.Hit(SprigGardenLook.Grid(r), () => Tap(app, r, p.TapPoint.X, p.TapPoint.Y));
            }

            Shovel(p, app, r, s, app.Now);
            p.PopTransform();
            if (game.Shovels <= 0 && open)
            {
                Box line = new Box(safe.Left, r.Shovel.Top - p.U(66f), safe.Right, r.Shovel.Top - p.U(10f));
                p.Mark("font.shop");
                p.Text(PlaytestText.T("minigame.garden.empty"), line.CenterX, line.CenterY, NavigationSkin.Balance, C.TextOnColor, line.Width * 0.9f, p.U(40f) / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
            }
        }

        /// <summary>The owner's garden behind the page, covering it (the drawn sky and lawn while it is missing).</summary>
        private static void Backdrop(IPainter p, Box screen)
        {
            p.Mark("ui.minigame.garden.ground");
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
        private static void Header(IPainter p, DesignApp app, SprigGardenRegions r)
        {
            Kit.InfoButton(p, r.Info.CenterX, r.Info.CenterY, r.Info.Width, app.DrawingCovered ? (Action?)null : () => app.OpenExplainer(pp => Guide(pp, app)));
            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", app.CardClose);
            DrawLogo(p, r.Logo);
        }

        private static void DrawLogo(IPainter p, Box box)
        {
            if (p.SpriteSize(Logo) is (int Width, int Height) size)
            {
                p.Mark("ui.minigame.garden.logo");
                float scale = Math.Min(box.Width / Math.Max(1, size.Width), box.Height / Math.Max(1, size.Height));
                p.Sprite(Logo, Box.FromCenter(box.CenterX, box.CenterY, size.Width * scale, size.Height * scale));
                return;
            }

            Kit.WoodSign(p, Box.FromCenter(box.CenterX, box.CenterY, box.Width, box.Height * 0.62f), PlaytestText.T("minigame.garden.title"), T.Title, SignDecor.Ivy);
        }

        /// <summary>The gardens done, as the stages popup counts them (<see cref="MiniGameStagesCard"/>).</summary>
        internal static int Reached(SprigGardenSession s) =>
            Math.Min(s.Checkpoints.Count, s.Game.Stage >= s.Game.StageCount ? s.Game.StageCount : s.Game.Stage + (s.Game.StageCleared ? 1 : 0));

        /// <summary>The checkpoints' bar (the game's, <see cref="ProgressBars"/>): a garden a checkpoint with its reward and count, the sprout chest at the end; the fill grows with the shapes found.</summary>
        private static void Progress(IPainter p, SprigGardenRegions r, SprigGardenSession s, float now)
        {
            SlingshotPhysicsCheckpoints bar = s.Checkpoints;
            RewardCards.Warm(p, bar);
            ProgressBarState state = BarState(s, now);
            p.Mark("ui.minigame.garden.progress");
            ProgressBars.Draw(p, r.Bar, state, "ui.minigame.garden.progress", (pp, k, box) =>
            {
                // While the garden's rewards fly into its checkpoint it answers each: a bump, "+N" one less, and with the last its count shrinks into the check.
                float t = k == s.PassageFrom && k == s.Game.Stage && s.PassageAt >= 0f ? now - s.PassageAt : -1f;
                float bump = t < 0f ? 1f : SprigGardenPassage.Bump(t, s.WonRewards);
                if (t >= 0f)
                {
                    LandingGlow(pp, t);
                }

                SlingshotPhysicsScreen.Checkpoint(pp, bar.All[k], Box.FromCenter(box.CenterX, box.CenterY, box.Width * bump, box.Height * bump), k < state.Reached, s.Chest,
                    t < 0f ? 0 : SprigGardenPassage.Landed(t, s.WonRewards), t < 0f ? -1f : SprigGardenPassage.CountLeft(t, s.WonRewards));
            });
        }

        /// <summary>What the bar shows at <paramref name="now"/>, in the passage too: the plaque, the fill, the last checkpoint reached with its pop and its check.</summary>
        public static ProgressBarState BarState(SprigGardenSession s, float now)
        {
            SprigGardenGame game = s.Game;
            SlingshotPhysicsCheckpoints bar = s.Checkpoints;
            int stage = Math.Min(game.Stage, game.StageCount - 1);
            float found = game.Shapes.Count == 0 ? 0f : s.Landed(now) / (float)game.Shapes.Count;
            float passage = s.Passage(now), filled = s.Fill.Shown(stage + found, now);
            (float wide, float tall, bool turned) = SprigGardenPassage.StageTurn(passage);
            float last = s.LastReward(now);
            // (Under a popup the passage waits with all the shapes in: nothing is reached yet.)
            bool left = stage == s.PassageFrom, landed = passage >= 0f && last >= SprigGardenPassage.LandAt, waiting = left && now < s.PassageAt;
            return s.Chest.OnBar(new ProgressBarState
            {
                Track = bar.Track,
                Label = ProgressLabel.Plaque,
                // The plaque turns over to the next garden's stage as it shows. The checkpoint is reached as the last reward lands in it,
                // wherever the fill's own run is (it starts when the page is first drawn); the one before keeps its check until then.
                Text = SlingshotPhysicsScreen.StageText(passage >= 0f && !left && !turned ? stage - 1 : stage, bar.Count),
                TextScaleX = wide,
                TextScaleY = tall,
                Progress = waiting ? Math.Min(filled, stage + 0.999f) : passage < 0f || !left ? filled : landed ? Math.Max(filled, stage + 1f) : Math.Min(filled, stage + 0.999f),
                Offset = bar.Offset(stage, now - s.StageAt),
                SinceReached = passage >= 0f && left ? (landed ? last - SprigGardenPassage.LandAt : -1f) : game.StageCleared && now >= s.ClearedAt ? s.Fill.SinceReached(stage + 1, now) : -1f,
                CheckScale = left && landed ? SprigGardenPassage.Check(last) : 1f,
            }, now);
        }

        /// <summary>
        /// The "Find:" panel on the shovel's card (the owner's word of 2026-12-16): the garden's shapes as silhouettes turned as
        /// they lie on the beds ("silhouettes, not their pictures"; "the silhouette must match the shape on the beds"); a found
        /// shape's blocks plop into its silhouette one after another as they land (<see cref="Flights"/>), and once all are in,
        /// the slot pops and takes the check.
        /// </summary>
        private static void Find(IPainter p, SprigGardenRegions r, SprigGardenSession s, float now)
        {
            SprigGardenGame game = s.Game;
            p.Mark("ui.minigame.garden.find");
            Card(p, r.Find);
            Box label = SprigGardenLook.FindLabel(r);
            p.Mark("font.shop");
            p.Text(PlaytestText.T("minigame.garden.find"), label.CenterX, label.CenterY, NavigationSkin.Balance, C.InkBrown, label.Width * 0.92f, label.Height * 0.4f / p.U(NavigationSkin.Balance.Size), TextLook.Plain(C.InkBrown));
            Box[] tiles = SprigGardenLook.FindTiles(r, game.Shapes.Count, p.U(1f));
            for (int i = 0; i < tiles.Length; i++)
            {
                GardenShape shape = game.Shapes[i];
                int n = IndexOf(game.FoundOrder, i);
                float since = n >= 0 ? now - s.FoundAt(n) : -1f;
                float allIn = n >= 0 ? now - s.LandedAt(n) : -1f;
                (float pop, float check) = SprigGardenLook.SlotPop(allIn);
                Box tile = Box.FromCenter(tiles[i].CenterX, tiles[i].CenterY, tiles[i].Width * pop, tiles[i].Height * pop);
                Box[] blocks = SprigGardenLook.ShapeBlocks(shape.Cells, SlotInside(tile));
                if (Hopping(p, s, now, i, tiles.Length, blocks))
                {
                    continue;
                }

                Silhouette(p, blocks);
                for (int k = 0; k < blocks.Length; k++)
                {
                    float landed = n >= 0 ? since - SprigGardenLook.LandAt(k) : -1f;
                    if (landed < 0f)
                    {
                        continue;
                    }

                    (float sx, float sy) = SprigGardenLook.Plop(landed);
                    Box b = blocks[k];
                    Gem(p, new Box(b.CenterX - (b.Width * sx / 2f), b.Bottom - (b.Height * sy), b.CenterX + (b.Width * sx / 2f), b.Bottom), shape.Kind, 0f);
                }

                if (check > 0f)
                {
                    float size = tile.Height * 0.4f * check;
                    Kit.CheckBadge(p, tile.Right - (size * 0.42f), tile.Bottom - (size * 0.42f), size);
                }
            }
        }

        /// <summary>Which of <paramref name="shape"/>'s blocks lies on bed (<paramref name="x"/>, <paramref name="y"/>).</summary>
        private static int BlockOf(GardenShape shape, int x, int y)
        {
            for (int k = 0; k < shape.Cells.Count; k++)
            {
                if (shape.Cells[k] == (x, y))
                {
                    return k;
                }
            }

            return 0;
        }

        /// <summary>The room a slot's shape takes inside it.</summary>
        private static Box SlotInside(Box tile) => tile.Inset(tile.Width * 0.02f);

        /// <summary>
        /// A shape's silhouette: its blocks as one flat shape in one soft shade on the card's well, the blocks joined where
        /// they touch.
        /// </summary>
        private static void Silhouette(IPainter p, Box[] blocks)
        {
            p.Mark("ui.minigame.garden.silhouette");
            if (blocks.Length == 0)
            {
                return;
            }

            float size = blocks[0].Width, r = size * 0.2f, over = Math.Max(0.5f, size * 0.01f);
            Rgba shade = C.CreamFace.Mix(C.InkBrown, 0.42f);
            foreach (Box b in blocks)
            {
                p.FillRound(b, r, shade);
            }

            // Touching blocks joined from middle to middle (one opaque shade, so the overlaps never show), the silhouette one
            // piece with its outer corners round.
            for (int a = 0; a < blocks.Length; a++)
            {
                for (int b = a + 1; b < blocks.Length; b++)
                {
                    Box x = blocks[a], y = blocks[b];
                    bool row = Math.Abs(x.CenterY - y.CenterY) < size * 0.1f && Math.Abs(Math.Abs(x.CenterX - y.CenterX) - size) < size * 0.1f;
                    bool column = Math.Abs(x.CenterX - y.CenterX) < size * 0.1f && Math.Abs(Math.Abs(x.CenterY - y.CenterY) - size) < size * 0.1f;
                    if (row)
                    {
                        p.FillRect(new Box(Math.Min(x.CenterX, y.CenterX), x.Top, Math.Max(x.CenterX, y.CenterX), x.Bottom), shade);
                    }
                    else if (column)
                    {
                        p.FillRect(new Box(x.Left, Math.Min(x.CenterY, y.CenterY), x.Right, Math.Max(x.CenterY, y.CenterY)), shade);
                    }
                }
            }

            // Where four blocks meet in a square, its middle filled too.
            foreach (Box b in blocks)
            {
                Box? right = null, down = null, diagonal = null;
                foreach (Box o in blocks)
                {
                    float dx = o.CenterX - b.CenterX, dy = o.CenterY - b.CenterY;
                    right = Math.Abs(dx - size) < size * 0.1f && Math.Abs(dy) < size * 0.1f ? o : right;
                    down = Math.Abs(dy - size) < size * 0.1f && Math.Abs(dx) < size * 0.1f ? o : down;
                    diagonal = Math.Abs(dx - size) < size * 0.1f && Math.Abs(dy - size) < size * 0.1f ? o : diagonal;
                }

                if (right != null && down != null && diagonal != null)
                {
                    p.FillRect(new Box(b.CenterX, b.CenterY, b.CenterX + size, b.CenterY + size).Inset(-over), shade);
                }
            }
        }

        /// <summary>
        /// The found shapes' flights (the owner's word of 2026-12-16: "after the find, the shape flies out of the beds and plops
        /// into its place in the find section"): each block lifts off its bed after the glow and flies, swelling a little, to
        /// its place in the shape's silhouette, one after another.
        /// </summary>
        private static void Flights(IPainter p, SprigGardenRegions r, SprigGardenSession s, float now)
        {
            SprigGardenGame game = s.Game;
            Box[] tiles = SprigGardenLook.FindTiles(r, game.Shapes.Count, p.U(1f));
            for (int n = 0; n < game.FoundOrder.Count; n++)
            {
                float since = now - s.FoundAt(n);
                if (since < SprigGardenLook.FlightStart(0) || since >= SprigGardenLook.LandedAfter())
                {
                    continue;
                }

                int i = game.FoundOrder[n];
                GardenShape shape = game.Shapes[i];
                Box[] blocks = SprigGardenLook.ShapeBlocks(shape.Cells, SlotInside(tiles[i]));
                for (int k = 0; k < shape.Cells.Count; k++)
                {
                    Box from = SprigGardenLook.Cell(r, shape.Cells[k].X, shape.Cells[k].Y).Inset(r.Cell * SprigGardenLook.GemInset);
                    if (SprigGardenLook.FlyBox(from, blocks[k], k, since) is Box fly)
                    {
                        p.Mark("ui.minigame.garden.flight");
                        Gem(p, fly, shape.Kind, 0.5f);
                    }
                }
            }
        }

        /// <summary>The owner's wooden frame round the soil (a 9-slice: its corner blocks whole, its bars and soil stretched), else a drawn frame.</summary>
        private static void DrawFrame(IPainter p, SprigGardenRegions r)
        {
            p.Mark("ui.minigame.garden.frame");
            Box b = r.Board;
            if (!p.HasSprite(Frame))
            {
                p.FillRound(b, r.Cell * 0.3f, C.WoodMid);
                p.FillRound(new Box(r.GridLeft - (r.Cell * SprigGardenLook.PadCells), r.GridTop - (r.Cell * SprigGardenLook.PadCells), r.GridLeft + ((r.Columns + SprigGardenLook.PadCells) * r.Cell), r.GridTop + ((r.Rows + SprigGardenLook.PadCells) * r.Cell)), r.Cell * 0.12f, C.WoodLine);
                return;
            }

            float k = SprigGardenLook.FrameScale(r), c = SprigGardenLook.FrameCorner;
            float w = SprigGardenLook.FrameWidth, h = SprigGardenLook.FrameHeight, d = c * k;
            float[] sx = { 0f, c, w - c, w }, sy = { 0f, c, h - c, h };
            float[] dx = { b.Left, (float)Math.Round(b.Left + d), (float)Math.Round(b.Right - d), b.Right };
            float[] dy = { b.Top, (float)Math.Round(b.Top + d), (float)Math.Round(b.Bottom - d), b.Bottom };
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

        /// <summary>A bed's soil tile: the owner's, else a drawn soft brown square with pebbles.</summary>
        private static void DrawTile(IPainter p, Box tile, bool picture)
        {
            if (picture)
            {
                p.Sprite(Tile, tile);
                return;
            }

            p.FillRoundGradient(tile, tile.Width * 0.18f, C.WoodMid.Lighten(0.1f), C.WoodDark);
            p.FillCircle(tile.Left + (tile.Width * 0.3f), tile.Top + (tile.Height * 0.3f), tile.Width * 0.08f, C.WoodLight.WithAlpha(0.6f));
            p.FillCircle(tile.Right - (tile.Width * 0.3f), tile.Bottom - (tile.Height * 0.3f), tile.Width * 0.08f, C.WoodLight.WithAlpha(0.6f));
        }

        /// <summary>
        /// A gem's block: the clear crystal in the shape's colour (<see cref="Gems"/>, the owner's pick of 2026-12-23), or while the
        /// sheet is missing the drawn candy block; <paramref name="glow"/> lays white over it (a found shape's pulse).
        /// </summary>
        internal static void Gem(IPainter p, Box at, GardenShapeKind kind, float glow)
        {
            p.Mark("ui.minigame.garden.gem");
            if (p.HasSprite(Gems))
            {
                p.SpritePart(Gems, SprigGardenLook.GemCell(kind), at);
                if (glow > 0f)
                {
                    p.FillRound(at.Inset(-at.Width * 0.06f * glow), at.Width * 0.22f, C.CreamTop.WithAlpha(0.6f * glow));
                }

                return;
            }

            ColorSet set = ColorSet.From("garden.gem." + kind, SprigGardenLook.GemColor(kind));

            // Drawn at one size under a scale, so a growing or flying gem asks the painter for no new gradient in each frame.
            const float side = 100f;
            p.PushSquash(at.Width / side, at.Height / side, at.CenterX, at.CenterY);
            Box box = Box.FromCenter(at.CenterX, at.CenterY, side, side);
            float r = box.Width * 0.2f;
            p.FillRound(box, r, set.Line);
            Box face = box.Inset(box.Width * 0.06f);
            p.FillRoundGradient(face, r * 0.85f, set.Top, set.Lip);
            Box top = new Box(face.Left + (face.Width * 0.1f), face.Top + (face.Height * 0.08f), face.Right - (face.Width * 0.1f), face.Top + (face.Height * 0.62f));
            p.FillRoundGradient(top, r * 0.7f, set.Top.Lighten(0.2f), set.Face);
            p.FillRound(new Box(face.Left + (face.Width * 0.16f), face.Top + (face.Height * 0.14f), face.Left + (face.Width * 0.42f), face.Top + (face.Height * 0.3f)), face.Height * 0.08f, C.CreamTop.WithAlpha(0.75f));
            if (glow > 0f)
            {
                p.FillRound(box.Inset(-box.Width * 0.06f * glow), r * 1.1f, C.CreamTop.WithAlpha(0.6f * glow));
            }

            p.PopTransform();
        }

        /// <summary>
        /// The shovel at the bottom with its count and the green "+" on its card (<see cref="Card"/>; no bomb and no radar since
        /// the owner's word of 2026-12-15); with none left a tap on it
        /// gets more (the prototype's test, as its "+" says); it shakes when a tap on a bed found no shovel.
        /// </summary>
        private static void Shovel(IPainter p, DesignApp app, SprigGardenRegions r, SprigGardenSession s, float now)
        {
            SprigGardenGame game = s.Game;
            p.Mark("ui.minigame.garden.tools");
            Box tile = r.Shovel;
            if (s.EmptyAt >= 0f && now - s.EmptyAt < 0.4f)
            {
                float t = (now - s.EmptyAt) / 0.4f;
                tile = tile.Offset((float)Math.Sin(t * Math.PI * 6) * (1f - t) * tile.Width * 0.06f, 0f);
            }

            // After a passage the trowel is still out digging: its card waits for it, gives as it lands, and takes no taps till then.
            float passage = s.Passage(now);
            bool away = passage >= SprigGardenPassage.ShutAt, waits = passage >= 0f && passage < SprigGardenPassage.TapsAt;
            (float across, float down, float trowel) = away ? SprigGardenPassage.Card(passage) : (1f, 1f, 1f);
            p.PushSquash(across, down, tile.CenterX, tile.Bottom);
            Card(p, tile);
            Box icon = SprigGardenLook.Tool(tile).Icon;
            if (game.Shovels <= 0)
            {
                p.PushAlpha(0.5f);
            }

            if (trowel > 0f)
            {
                p.PushTransform(0f, 0f, trowel, icon.CenterX, icon.CenterY);
                ShovelIcon(p, icon);
                p.PopTransform();
            }

            if (game.Shovels <= 0)
            {
                p.PopAlpha();
            }

            ShovelCount(p, tile, game);
            p.PopTransform();
            if (waits)
            {
                return;
            }

            p.Hit(tile, () =>
            {
                if (s.Game.Shovels <= 0)
                {
                    s.Game.AddShovels(SprigGardenGame.TestShovels);
                }

                app.Sound.Play(SoundCue.Click);
            });
        }

        /// <summary>The shovels left and the green "+" over the foot of the shovel's card <paramref name="tile"/>.</summary>
        private static void ShovelCount(IPainter p, Box tile, SprigGardenGame game)
        {
            (_, _, Box plus, Box countBox) = SprigGardenLook.Tool(tile);
            Count(p, countBox, PlaytestText.F("minigame.garden.count", game.Shovels), pill: false);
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

        /// <summary>The garden's card frame (the offers' orange frame without its corner flowers), by the painter's name.</summary>
        public static readonly string CardPicture = PainterBase.DecorPrefix + OwnerPictures.GardenCard;

        /// <summary>
        /// A garden card under the shovel or a shape (the offers' purchase card, the owner's word of 2026-12-15: "a proper plate,
        /// the popups have many new ones", then "remove the little flower from the plate"): a soft shadow, the cream panel, the
        /// orange frame without its flowers (<see cref="CardPicture"/>, stretched by its middle; the orange frame with them
        /// while it is missing, the wooden card frame without both) and a light well inside it, which it returns.
        /// </summary>
        internal static Box Card(IPainter p, Box card)
        {
            p.Mark("ui.minigame.garden.card");
            if (p.HasSprite(CardPicture) || p.HasSprite(PainterBase.DecorPrefix + OfferLook.FramePicture))
            {
                PopupFrameParts parts = PopupDesign.OrangeFrame(card);
                p.FillRound(card.Offset(0f, card.Height * 0.06f).Inset(card.Width * 0.04f, card.Height * 0.015f), parts.InnerRadius * 1.6f, C.GardenShadow.WithAlpha(0.3f));
                p.FillRoundGradient(PopupDesign.OrangePanel(card, parts), PopupDesign.OrangePanelRadius(parts), C.CreamTop, C.CreamFace);
                string frame = p.HasSprite(CardPicture) ? CardPicture : PainterBase.DecorPrefix + OfferLook.FramePicture;
                Kit.SlicedSprite(p, frame, card, OfferLook.FrameSliceX, OfferLook.FrameSliceY, parts.CornerY / Math.Max(1f, card.Height));
            }
            else
            {
                Kit.CardFrame(p, card);
            }

            Box well = SprigGardenLook.CardWell(card);
            float radius = Math.Min(well.Height, well.Width) * 0.18f;
            p.FillRoundGradient(well, radius, C.CreamFace.Mix(C.ButtonOrange, 0.16f), C.CreamFace.Mix(C.ButtonOrange, 0.1f));
            p.StrokeRound(well.Inset(p.U(1.5f)), Math.Max(0f, radius - p.U(1.5f)), p.U(2.5f), C.CreamTop.WithAlpha(0.8f));
            return well;
        }

        /// <summary>The owner's shovel (a trowel with an orange handle), by the painter's name.</summary>
        public static readonly string ShovelPicture = PainterBase.DecorPrefix + OwnerPictures.GardenShovel;

        /// <summary>The shovel's icon: the owner's trowel, or a drawn one while it is missing.</summary>
        internal static void ShovelIcon(IPainter p, Box box)
        {
            float s = box.Width;
            p.Mark("ui.minigame.garden.tool.shovel");
            if (p.HasSprite(ShovelPicture))
            {
                p.Sprite(ShovelPicture, box);
                return;
            }

            p.PushRotate(35f, box.CenterX, box.CenterY);
            p.FillRound(new Box(box.CenterX - (s * 0.09f), box.Top - (s * 0.02f), box.CenterX + (s * 0.09f), box.Top + (s * 0.44f)), s * 0.08f, C.WoodLine);
            p.FillRound(new Box(box.CenterX - (s * 0.07f), box.Top, box.CenterX + (s * 0.07f), box.Top + (s * 0.42f)), s * 0.06f, C.ButtonOrange);
            p.FillRound(new Box(box.CenterX - (s * 0.05f), box.Top + (s * 0.02f), box.CenterX - (s * 0.01f), box.Top + (s * 0.38f)), s * 0.02f, C.WoodLight);
            p.FillRound(new Box(box.CenterX - (s * 0.04f), box.Top + (s * 0.38f), box.CenterX + (s * 0.04f), box.Top + (s * 0.5f)), s * 0.02f, C.StoneFace.Darken(0.2f));
            float[] blade =
            {
                box.CenterX - (s * 0.2f), box.Top + (s * 0.48f),
                box.CenterX + (s * 0.2f), box.Top + (s * 0.48f),
                box.CenterX + (s * 0.16f), box.Top + (s * 0.8f),
                box.CenterX, box.Bottom,
                box.CenterX - (s * 0.16f), box.Top + (s * 0.8f),
            };
            float[] rim = (float[])blade.Clone();
            for (int k = 0; k < rim.Length; k += 2)
            {
                rim[k] = box.CenterX + ((rim[k] - box.CenterX) * 1.14f);
                rim[k + 1] = box.Top + (s * 0.64f) + ((rim[k + 1] - box.Top - (s * 0.64f)) * 1.14f);
            }

            p.FillPolygon(rim, 5, C.InkBrown.WithAlpha(0.85f));
            p.FillPolygon(blade, 5, C.ButtonBlue.Mix(C.StoneFace, 0.75f).Darken(0.12f));
            float[] shine =
            {
                box.CenterX - (s * 0.14f), box.Top + (s * 0.52f),
                box.CenterX, box.Top + (s * 0.52f),
                box.CenterX, box.Bottom - (s * 0.06f),
                box.CenterX - (s * 0.11f), box.Top + (s * 0.78f),
            };
            p.FillPolygon(shine, 4, C.CreamTop.WithAlpha(0.7f));
            p.PopTransform();
        }

        /// <summary>A count in the game's letters (white Lilita One in a dark brown outline), on a small gold pill when <paramref name="pill"/>.</summary>
        private static void Count(IPainter p, Box box, string text, bool pill)
        {
            p.Mark("font.shop");
            if (pill)
            {
                p.FillRound(box, box.Height / 2f, C.WoodLine);
                p.FillRound(box.Inset(box.Height * 0.08f), box.Height * 0.42f, C.GardenGemO);
            }

            TextLook look = NavigationSkin.TitleLetters;
            p.Text(text, box.CenterX, box.CenterY, OfferLook.CountType, look.FillTop, box.Width * (pill ? 0.86f : 1.2f), box.Height * (pill ? 0.72f : 0.92f) / p.U(OfferLook.CountType.Size), look);
        }

        /// <summary>A tap on the beds: the bed under the finger dug for one shovel.</summary>
        private static void Tap(DesignApp app, SprigGardenRegions r, float x, float y)
        {
            SprigGardenSession s = app.Garden;
            if (SprigGardenLook.CellAt(r, x, y) is not (int bx, int by))
            {
                return;
            }

            SprigGardenGame game = s.Game;
            if (game.IsDug(bx, by))
            {
                return;
            }

            if (!game.Dig(bx, by) && game.Shovels <= 0)
            {
                s.EmptyAt = app.Now;
                app.Sound.Play(SoundCue.Refused);
            }
        }

        /// <summary>Where <paramref name="value"/> stands in <paramref name="list"/>, or −1.</summary>
        private static int IndexOf(IReadOnlyList<int> list, int value)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == value)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// Sprig's Garden's explainer (<see cref="Explainers"/>, as Slingshot+'s): the logo bright; the bar and the "Find:" panel
        /// lit, their caption under the panel over the beds with an arrow up onto it (find the shapes for the rewards); the
        /// shovel lit, its caption over it (a tap digs a bed for a shovel).
        /// </summary>
        public static Explainer Guide(IPainter p, DesignApp app)
        {
            SprigGardenGame game = app.Garden.Game;
            float u = p.U(1f);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            SprigGardenRegions r = SprigGardenLook.Page(safe, u, game.Width, game.Height, game.FitColumns, game.FitRows);
            if (app.Garden.Chest.Runs(app.Now))
            {
                return ChestOpeningView.Guide(p, app.Garden.Chest.Plan, DrawLogo, r.Logo, ProgressBarLook.Parts(r.Bar).Final, r.Find);
            }

            var ex = new Explainer { Logo = DrawLogo, LogoBox = r.Logo };

            var find = new ExplainItem(PlaytestText.T("minigame.garden.explain.find")) { CaptionUnits = 48f };
            (_, float findLine, Box findBlock) = Explainers.Caption(p, find);
            find.At(safe.CenterX, r.Find.Bottom + p.U(110f) + findLine)
                .Spot(new Box(r.Bar.Left, r.Bar.Top - (ProgressBarLook.PlaqueRise * r.Bar.Height), r.Bar.Right, r.Bar.Bottom), 8f, (r.Bar.Height / 2f / u) + 8f)
                .Spot(r.Find, 8f, (r.Find.Height * 0.22f / u) + 8f)
                .ArrowTo(r.Find, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.5f);
            ex.Items.Add(find);

            Box shovel = r.Shovel;
            var dig = new ExplainItem(PlaytestText.T("minigame.garden.explain.dig")) { CaptionUnits = 46f };
            (_, float digLine, _) = Explainers.Caption(p, dig);
            dig.At(safe.CenterX, shovel.Top - p.U(170f) - digLine)
                .Spot(shovel, 8f, (shovel.Height * 0.24f / u) + 8f)
                .ArrowTo(shovel, ExplainerEdge.Top, ExplainerEdge.Bottom, 0.5f);
            ex.Items.Add(dig);
            _ = findBlock;
            // "Tap to continue" over the beds' middle (the tools at the page's bottom are lit).
            ex.TapY = r.Board.CenterY;
            return ex;
        }
    }
}
