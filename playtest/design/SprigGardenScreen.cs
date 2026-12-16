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
    public sealed class SprigGardenSession
    {
        private readonly List<float> _digAt = new List<float>();
        private readonly List<float> _foundAt = new List<float>();

        public SprigGardenGame Game { get; private set; } = new SprigGardenGame();

        /// <summary>The bar's checkpoints: one a garden, each its own reward, the chest at the end.</summary>
        public SlingshotPhysicsCheckpoints Checkpoints { get; } = new SlingshotPhysicsCheckpoints(GardenStages.Rewards(GardenStages.All));

        /// <summary>When the garden on came on, when it was done (−1 before), and when a tap found no shovel (−1 never).</summary>
        public float StageAt { get; private set; }

        public float ClearedAt { get; private set; } = -1f;

        /// <summary>The bar's fill in motion (<see cref="ProgressMotion"/>, the owner's word of 2026-12-16: the filling animated).</summary>
        public ProgressMotion Fill { get; } = new ProgressMotion();

        public float EmptyAt { get; set; } = -1f;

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
                // A shape is found once its last bed has lifted.
                float last = now;
                GardenShape shape = game.Shapes[game.FoundOrder[_foundAt.Count]];
                foreach (GardenDig dig in game.Digs)
                {
                    if (dig.Shape == game.FoundOrder[_foundAt.Count])
                    {
                        last = Math.Max(last, _digAt[dig.Order]);
                    }
                }

                _foundAt.Add(last + (SprigGardenLook.DigSeconds * 0.6f));
                _ = shape;
            }

            if (game.StageCleared && ClearedAt < 0f)
            {
                ClearedAt = _foundAt.Count > 0 ? LandedAt(_foundAt.Count - 1) : now;
            }
        }

        /// <summary>The next garden.</summary>
        public void Next(float now)
        {
            Game.NextStage();
            Reset(now);
        }

        /// <summary>Starts over from the first garden (after the last).</summary>
        public void Restart(float now)
        {
            Game = new SprigGardenGame();
            Reset(now);
        }

        private void Reset(float now)
        {
            _digAt.Clear();
            _foundAt.Clear();
            StageAt = now;
            ClearedAt = -1f;
            EmptyAt = -1f;
        }
    }

    /// <summary>
    /// Sprig's Garden's page (the owner's mockup and pictures of 2026-12-15: "the logic as in Battleship: the player opens the
    /// beds, and under them are shapes, gems, as in Tetris; collect shovels and dig by tapping a bed"): the owner's garden
    /// behind it, the header (the blue info button opening the explainer, the owner's logo, the red round close), the
    /// checkpoints' bar with each garden's reward and the chest, the time left, the "Find:" panel with the garden's shapes
    /// (each checked once found), the beds in the owner's wooden frame (the owner's soil tiles; a dug bed lifts off with
    /// crumbs, a gem's block pops in where a shape lies, a found shape glows), and the shovel at the bottom with its count and
    /// its "+" (no bomb and no radar: the owner's word of 2026-12-15). A tap on a bed digs it for one shovel. The garden
    /// done, its card shows the checkpoint's reward and the next garden. Rewards are shown, not credited.
    /// </summary>
    public static class SprigGardenScreen
    {
        /// <summary>The owner's pictures by the painter's names (the Decor folder).</summary>
        public static readonly string Background = PainterBase.DecorPrefix + OwnerPictures.GardenBackgroundFile;

        public static readonly string Logo = PainterBase.DecorPrefix + OwnerPictures.GardenLogo;

        public static readonly string Frame = PainterBase.DecorPrefix + OwnerPictures.GardenFrame;

        public static readonly string Tile = PainterBase.DecorPrefix + OwnerPictures.GardenTile;

        public static void Draw(IPainter p, DesignApp app, float since)
        {
            SprigGardenSession s = app.Garden;
            SprigGardenGame game = s.Game;
            s.Sync(app.Now);
            p.Mark("ui.minigame.garden");
            Box screen = new Box(0f, 0f, p.Width, p.Height);
            p.Hit(screen, () => { });
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            SprigGardenRegions r = SprigGardenLook.Page(safe, p.U(1f), game.Width, game.Height, game.FitColumns, game.FitRows);

            Backdrop(p, screen);
            Header(p, app, r);
            Progress(p, r, s, app.Now);
            MiniGameStagesCard.BarHit(p, app, r.Bar, MiniGameKind.Garden);
            OfferCards.Timer(p, r.Timer, OfferCatalog.TimeLeft(SlingshotScreen.UntilFriday(app.LocalNow)), prefix: false);
            Find(p, r, s, app.Now);
            Board(p, r, s, app.Now);
            Flights(p, r, s, app.Now);
            bool open = !game.StageCleared && !game.Finished;
            if (open)
            {
                p.Hit(SprigGardenLook.Grid(r), () => Tap(app, r, p.TapPoint.X, p.TapPoint.Y));
            }

            Shovel(p, app, r, s, app.Now);
            if (game.Shovels <= 0 && open)
            {
                Box line = new Box(safe.Left, r.Shovel.Top - p.U(66f), safe.Right, r.Shovel.Top - p.U(10f));
                p.Mark("font.shop");
                p.Text(PlaytestText.T("minigame.garden.empty"), line.CenterX, line.CenterY, NavigationSkin.Balance, C.TextOnColor, line.Width * 0.9f, p.U(40f) / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
            }

            if (game.StageCleared && s.ClearedAt >= 0f && app.Now - s.ClearedAt >= SprigGardenLook.ClearedDelay)
            {
                bool last = game.Stage + 1 >= game.StageCount;
                ClearedCard(p, s.Checkpoints.Next(game.Stage).Reward, last, () =>
                {
                    if (last)
                    {
                        s.Restart(app.Now);
                    }
                    else
                    {
                        s.Next(app.Now);
                    }
                });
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

        /// <summary>The checkpoints' bar (the game's, <see cref="ProgressBars"/>): a garden a checkpoint with its reward and count, the chest at the end; the fill grows with the shapes found.</summary>
        private static void Progress(IPainter p, SprigGardenRegions r, SprigGardenSession s, float now)
        {
            SprigGardenGame game = s.Game;
            SlingshotPhysicsCheckpoints bar = s.Checkpoints;
            int stage = Math.Min(game.Stage, game.StageCount - 1);
            float found = game.Shapes.Count == 0 ? 0f : s.Landed(now) / (float)game.Shapes.Count;
            var state = new ProgressBarState
            {
                Track = bar.Track,
                Label = ProgressLabel.Plaque,
                Text = SlingshotPhysicsScreen.StageText(stage, bar.Count),
                Progress = s.Fill.Shown(stage + found, now),
                Offset = bar.Offset(stage, now - s.StageAt),
                SinceReached = game.StageCleared && now >= s.ClearedAt ? s.Fill.SinceReached(stage + 1, now) : -1f,
            };
            p.Mark("ui.minigame.garden.progress");
            ProgressBars.Draw(p, r.Bar, state, "ui.minigame.garden.progress", (pp, k, box) => SlingshotPhysicsScreen.Checkpoint(pp, bar.All[k], box, k < state.Reached));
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

        /// <summary>
        /// The beds in the owner's frame: a bed not dug its soil tile (lifting off with crumbs for a moment after its dig), a
        /// dug one a shade in the soil with a gem's block popping in where a shape lies, a found shape glowing.
        /// </summary>
        private static void Board(IPainter p, SprigGardenRegions r, SprigGardenSession s, float now)
        {
            SprigGardenGame game = s.Game;
            DrawFrame(p, r);
            p.Mark("ui.minigame.garden.bed");
            float cell = r.Cell;
            var digOf = new int[game.Width, game.Height];
            for (int y = 0; y < game.Height; y++)
            {
                for (int x = 0; x < game.Width; x++)
                {
                    digOf[x, y] = -1;
                }
            }

            foreach (GardenDig dig in game.Digs)
            {
                digOf[dig.X, dig.Y] = dig.Order;
            }

            // The dug beds' shades and gems first, the tiles (and those still lifting) over them.
            for (int y = 0; y < game.Height; y++)
            {
                for (int x = 0; x < game.Width; x++)
                {
                    int order = digOf[x, y];
                    if (order < 0 || now < s.DigAt(order))
                    {
                        continue;
                    }

                    Box bed = SprigGardenLook.Cell(r, x, y);
                    p.FillRound(bed.Inset(cell * 0.06f), cell * 0.16f, C.InkBrown.WithAlpha(0.22f));
                    int shape = game.ShapeAt(x, y);
                    int found = shape >= 0 ? IndexOf(game.FoundOrder, shape) : -1;
                    if (found >= 0 && now - s.FoundAt(found) >= SprigGardenLook.FlightStart(BlockOf(game.Shapes[shape], x, y)))
                    {
                        continue;
                    }

                    if (shape >= 0)
                    {
                        float gemSince = now - s.DigAt(order) - (SprigGardenLook.DigSeconds * 0.35f);
                        float scale = SprigGardenLook.GemPop(gemSince);
                        if (scale > 0f)
                        {
                            int n = IndexOf(game.FoundOrder, shape);
                            float glow = n >= 0 ? SprigGardenLook.FoundGlow(now - s.FoundAt(n)) : 0f;
                            Box block = bed.Inset(cell * SprigGardenLook.GemInset);
                            Gem(p, Box.FromCenter(block.CenterX, block.CenterY, block.Width * scale, block.Height * scale), game.Shapes[shape].Kind, glow);
                        }
                    }
                }
            }

            for (int y = 0; y < game.Height; y++)
            {
                for (int x = 0; x < game.Width; x++)
                {
                    int order = digOf[x, y];
                    Box bed = SprigGardenLook.Cell(r, x, y);
                    float digSince = order < 0 ? -1f : now - s.DigAt(order);
                    if (order >= 0 && digSince >= SprigGardenLook.DigSeconds)
                    {
                        continue;
                    }

                    (float scale, float alpha, float rise) = SprigGardenLook.Lift(digSince);
                    Box tile = bed.Inset(cell * SprigGardenLook.TileInset);
                    tile = Box.FromCenter(tile.CenterX, tile.CenterY - (rise * cell), tile.Width * scale, tile.Height * scale);
                    if (alpha < 1f)
                    {
                        p.PushAlpha(alpha);
                    }

                    DrawTile(p, tile);

                    if (alpha < 1f)
                    {
                        p.PopAlpha();
                    }

                    if (order >= 0)
                    {
                        Crumbs(p, bed, digSince, cell);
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
        private static void DrawTile(IPainter p, Box tile)
        {
            if (p.HasSprite(Tile))
            {
                p.Sprite(Tile, tile);
                return;
            }

            p.FillRoundGradient(tile, tile.Width * 0.18f, C.WoodMid.Lighten(0.1f), C.WoodDark);
            p.FillCircle(tile.Left + (tile.Width * 0.3f), tile.Top + (tile.Height * 0.3f), tile.Width * 0.08f, C.WoodLight.WithAlpha(0.6f));
            p.FillCircle(tile.Right - (tile.Width * 0.3f), tile.Bottom - (tile.Height * 0.3f), tile.Width * 0.08f, C.WoodLight.WithAlpha(0.6f));
        }

        /// <summary>
        /// A gem's block (the mockup's candy blocks): a rounded square of the shape's colour, lighter on top, a darker rim and
        /// a white gloss at its top left; <paramref name="glow"/> lays white over it (a found shape's pulse).
        /// </summary>
        internal static void Gem(IPainter p, Box box, GardenShapeKind kind, float glow)
        {
            p.Mark("ui.minigame.garden.gem");
            ColorSet set = ColorSet.From("garden.gem." + kind, SprigGardenLook.GemColor(kind));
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
        }

        /// <summary>The crumbs of soil a bed throws when dug.</summary>
        private static void Crumbs(IPainter p, Box bed, float since, float cell)
        {
            for (int i = 0; i < SprigGardenLook.Crumbs; i++)
            {
                (float dx, float dy, float size, float alpha) = SprigGardenLook.Crumb(i, since);
                if (alpha > 0f)
                {
                    p.FillCircle(bed.CenterX + (dx * cell), bed.CenterY + (dy * cell), size * cell, C.WoodDark.WithAlpha(alpha));
                }
            }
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

            Card(p, tile);
            (_, Box icon, Box plus, Box countBox) = SprigGardenLook.Tool(tile);
            if (game.Shovels <= 0)
            {
                p.PushAlpha(0.5f);
            }

            ShovelIcon(p, icon);
            if (game.Shovels <= 0)
            {
                p.PopAlpha();
            }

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

            p.Hit(tile, () =>
            {
                if (s.Game.Shovels <= 0)
                {
                    s.Game.AddShovels(SprigGardenGame.TestShovels);
                }

                app.Sound.Play(SoundCue.Click);
            });
        }

        /// <summary>The garden's card frame (the offers' orange frame without its corner flowers), by the painter's name.</summary>
        public static readonly string CardPicture = PainterBase.DecorPrefix + OwnerPictures.GardenCard;

        /// <summary>
        /// A garden card under the shovel or a shape (the offers' purchase card, the owner's word of 2026-12-15: "a proper plate,
        /// the popups have many new ones", then "remove the little flower from the plate"): a soft shadow, the cream panel, the
        /// orange frame without its flowers (<see cref="CardPicture"/>, stretched by its middle as the popups'; the offers' frame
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
                if (p.HasSprite(CardPicture))
                {
                    Kit.SlicedSprite(p, CardPicture, card, OfferLook.FrameSliceX, OfferLook.FrameSliceY, parts.CornerY / Math.Max(1f, card.Height));
                }
                else
                {
                    Kit.PopupRim(p, card);
                }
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

            if (game.Dig(bx, by))
            {
                app.Sound.Play(game.ShapeAt(bx, by) >= 0 ? SoundCue.Clear : SoundCue.Tap);
            }
            else if (game.Shovels <= 0)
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

        /// <summary>The garden's card: "Garden cleared!" (or all done) with the checkpoint's reward and the next garden (or again).</summary>
        private static void ClearedCard(IPainter p, SlingshotStage reward, bool last, Action next)
        {
            p.Mark("ui.minigame.reward");
            string title = PlaytestText.T(last ? "minigame.garden.all_done" : "minigame.garden.cleared");
            string button = PlaytestText.T(last ? "minigame.slingshot.again" : "minigame.garden.next");
            CardRegions card = Kit.Card(p, 560f, title, null);
            Box body = card.Body;
            float icon = p.U(190f);
            Box iconBox = Box.FromCenter(body.CenterX, body.Top + p.U(40f) + (icon / 2f), icon, icon);
            SlingshotScreen.RewardIcon(p, reward, iconBox);
            p.Text(SlingshotScreen.RewardText(reward), body.CenterX, iconBox.Bottom + p.U(50f), T.Reward, C.InkBrown, body.Width * 0.9f, 0.8f, TextLook.Plain(C.InkBrown));
            p.Text(PlaytestText.T("minigame.prototype_note"), body.CenterX, iconBox.Bottom + p.U(120f), T.Caption, C.InkBrownSoft, body.Width * 0.9f);
            Box buttonBox = ScreenLayout.CardButton(body, body.Bottom - p.U(30f) - p.U(DesignTokens.Size.CardPrimaryHeight), true, p.U(1f));
            Kit.PrimaryButton(p, buttonBox, button, next);
            Kit.EndCard(p);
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
