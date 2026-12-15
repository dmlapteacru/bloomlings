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
    /// checkpoints, the tool in hand, and when each dig, found shape, scan and bomb was first seen on the page's clock (its
    /// motion plays from there).
    /// </summary>
    public sealed class SprigGardenSession
    {
        private readonly List<float> _digAt = new List<float>();
        private readonly List<float> _foundAt = new List<float>();
        private readonly List<float> _scanAt = new List<float>();

        public SprigGardenGame Game { get; private set; } = new SprigGardenGame();

        /// <summary>The bar's checkpoints: one a garden, each its own reward, the chest at the end.</summary>
        public SlingshotPhysicsCheckpoints Checkpoints { get; } = new SlingshotPhysicsCheckpoints(GardenStages.Rewards(GardenStages.All));

        /// <summary>The tool a tap on a bed uses: the shovel, or a bomb or a radar picked from the bottom.</summary>
        public GardenToolKind Armed { get; set; } = GardenToolKind.Shovel;

        /// <summary>The bombs gone off in this garden: their middle bed and when.</summary>
        public List<(int X, int Y, float At)> Bombs { get; } = new List<(int X, int Y, float At)>();

        /// <summary>When the garden on came on, when it was done (−1 before), and when a tap found no shovel (−1 never).</summary>
        public float StageAt { get; private set; }

        public float ClearedAt { get; private set; } = -1f;

        public float EmptyAt { get; set; } = -1f;

        /// <summary>When dig <paramref name="order"/> showed (the page's clock); a bomb's later beds a little after its middle.</summary>
        public float DigAt(int order) => order < _digAt.Count ? _digAt[order] : float.MaxValue;

        /// <summary>When the <paramref name="n"/>-th found shape (<see cref="SprigGardenGame.FoundOrder"/>) was found.</summary>
        public float FoundAt(int n) => n < _foundAt.Count ? _foundAt[n] : float.MaxValue;

        public float ScanAt(int n) => n < _scanAt.Count ? _scanAt[n] : float.MaxValue;

        /// <summary>Stamps the game's new digs, found shapes and scans with the page's clock <paramref name="now"/>.</summary>
        public void Sync(float now)
        {
            SprigGardenGame game = Game;
            while (_digAt.Count < game.Digs.Count)
            {
                GardenDig dig = game.Digs[_digAt.Count];
                float at = now;
                if (dig.By == GardenTool.Bomb && Bombs.Count > 0)
                {
                    (int bx, int by, float bombAt) = Bombs[Bombs.Count - 1];
                    at = bombAt + SprigGardenLook.BombDelay(dig.X, dig.Y, bx, by);
                }

                _digAt.Add(at);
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

            while (_scanAt.Count < game.Scans.Count)
            {
                _scanAt.Add(now);
            }

            if (game.StageCleared && ClearedAt < 0f)
            {
                ClearedAt = _foundAt.Count > 0 ? _foundAt[_foundAt.Count - 1] : now;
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
            _scanAt.Clear();
            Bombs.Clear();
            Armed = GardenToolKind.Shovel;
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
    /// crumbs, a gem's block pops in where a shape lies, a found shape glows), and the shovel, the bomb and the radar at the
    /// bottom with their counts and their "+" (a prototype's test). A tap on a bed digs it with the tool in hand: the
    /// shovel (one shovel), a bomb (the 3 × 3 round it) or a radar (shows what lies under the 3 × 3, digging none). The
    /// garden done, its card shows the checkpoint's reward and the next garden. Rewards are shown, not credited.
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
            SprigGardenRegions r = SprigGardenLook.Page(safe, p.U(1f), game.Width, game.Height);

            Backdrop(p, screen);
            Header(p, app, r);
            Progress(p, r, s, app.Now);
            OfferCards.Timer(p, r.Timer, OfferCatalog.TimeLeft(SlingshotScreen.UntilFriday(app.LocalNow)), prefix: false);
            Find(p, r, s, app.Now);
            Board(p, r, s, app.Now);
            bool open = !game.StageCleared && !game.Finished;
            if (open)
            {
                p.Hit(SprigGardenLook.Grid(r), () => Tap(app, r, p.TapPoint.X, p.TapPoint.Y));
            }

            Tools(p, app, r, s, app.Now);
            if (game.Shovels <= 0 && s.Armed == GardenToolKind.Shovel && open)
            {
                Box line = new Box(safe.Left, r.Tools[0].Top - p.U(52f), safe.Right, r.Tools[0].Top - p.U(8f));
                p.Mark("font.shop");
                p.Text(PlaytestText.T("minigame.garden.empty"), line.CenterX, line.CenterY, NavigationSkin.Balance, C.TextOnColor, line.Width * 0.9f, line.Height * 0.5f / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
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

        /// <summary>The checkpoints' bar (the game's, <see cref="ProgressBars"/>): a garden a checkpoint with its reward and count, the chest at the end; the fill grows with the shapes found.</summary>
        private static void Progress(IPainter p, SprigGardenRegions r, SprigGardenSession s, float now)
        {
            SprigGardenGame game = s.Game;
            SlingshotPhysicsCheckpoints bar = s.Checkpoints;
            int stage = Math.Min(game.Stage, game.StageCount - 1);
            float found = game.Shapes.Count == 0 ? 0f : game.FoundOrder.Count / (float)game.Shapes.Count;
            var state = new ProgressBarState
            {
                Track = bar.Track,
                Label = ProgressLabel.None,
                Progress = stage + found,
                Offset = bar.Offset(stage, now - s.StageAt),
                SinceReached = game.StageCleared && s.ClearedAt >= 0f ? now - s.ClearedAt : -1f,
            };
            p.Mark("ui.minigame.garden.progress");
            ProgressBars.Draw(p, r.Bar, state, "ui.minigame.garden.progress", (pp, k, box) => SlingshotPhysicsScreen.Checkpoint(pp, bar.All[k], box, SlingshotPhysicsCheckpoints.Reached(k, stage, game.StageCleared)));
        }

        /// <summary>The "Find:" panel: the garden's shapes, each on its cream tile with its count, checked and faded once found.</summary>
        private static void Find(IPainter p, SprigGardenRegions r, SprigGardenSession s, float now)
        {
            SprigGardenGame game = s.Game;
            p.Mark("ui.minigame.garden.find");
            Kit.RaisedRow(p, r.Find, r.Find.Height * 0.22f);
            Box label = SprigGardenLook.FindLabel(r);
            p.Mark("font.shop");
            p.Text(PlaytestText.T("minigame.garden.find"), label.CenterX + (label.Width * 0.1f), label.CenterY, NavigationSkin.Balance, C.InkBrown, label.Width * 0.86f, label.Height * 0.36f / p.U(NavigationSkin.Balance.Size), TextLook.Plain(C.InkBrown));
            Box[] tiles = SprigGardenLook.FindTiles(r, game.Shapes.Count, p.U(1f));
            for (int i = 0; i < tiles.Length; i++)
            {
                GardenShape shape = game.Shapes[i];
                int n = IndexOf(game.FoundOrder, i);
                float foundSince = n >= 0 ? now - s.FoundAt(n) : -1f;
                bool shown = n >= 0 && foundSince >= 0f;
                float pop = shown ? 1f + (0.18f * SprigGardenLook.FoundGlow(foundSince)) : 1f;
                Box tile = Box.FromCenter(tiles[i].CenterX, tiles[i].CenterY, tiles[i].Width * pop, tiles[i].Height * pop);
                Kit.RaisedRow(p, tile, tile.Height * 0.2f, GardenLook.White);
                if (shown)
                {
                    p.PushAlpha(0.45f);
                }

                foreach (Box block in SprigGardenLook.ShapeBlocks(shape.Kind, tile.Inset(tile.Width * 0.08f)))
                {
                    Gem(p, block, shape.Kind, 0f);
                }

                if (shown)
                {
                    p.PopAlpha();
                    float check = tile.Height * 0.42f;
                    Kit.CheckBadge(p, tile.Right - (check * 0.42f), tile.Bottom - (check * 0.42f), check);
                }
                else
                {
                    int same = 0;
                    foreach (GardenShape other in game.Shapes)
                    {
                        same += other.Kind == shape.Kind && !other.Found ? 1 : 0;
                    }

                    Count(p, new Box(tile.Right - (tile.Width * 0.5f), tile.Bottom - (tile.Height * 0.34f), tile.Right + (tile.Width * 0.06f), tile.Bottom + (tile.Height * 0.04f)), PlaytestText.F("offer.times", Math.Max(1, same)), pill: true);
                }
            }
        }

        /// <summary>
        /// The beds in the owner's frame: a bed not dug its soil tile (lifting off with crumbs for a moment after its dig), a
        /// dug one a shade in the soil with a gem's block popping in where a shape lies, a found shape glowing; a radar's
        /// marks on the beds it showed; a bomb's flash and a radar's ring.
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
                    if (game.IsScanned(x, y) && order < 0)
                    {
                        Peek(p, tile, game.ShapeAt(x, y) is int shape && shape >= 0 ? game.Shapes[shape].Kind : (GardenShapeKind?)null);
                    }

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

            foreach ((int bx, int by, float at) in s.Bombs)
            {
                (float radius, float alpha) = SprigGardenLook.BombFlash(now - at);
                if (alpha > 0f)
                {
                    Box bed = SprigGardenLook.Cell(r, bx, by);
                    p.Mark("ui.minigame.garden.bomb");
                    p.FillCircle(bed.CenterX, bed.CenterY, radius * cell, C.CreamTop.WithAlpha(0.55f * alpha));
                    p.StrokeCircle(bed.CenterX, bed.CenterY, radius * cell, cell * 0.08f, C.GardenGemO.WithAlpha(alpha));
                }
            }

            for (int i = 0; i < game.Scans.Count; i++)
            {
                (float radius, float alpha) = SprigGardenLook.RadarRing(now - s.ScanAt(i));
                if (alpha > 0f)
                {
                    Box bed = SprigGardenLook.Cell(r, game.Scans[i].X, game.Scans[i].Y);
                    p.Mark("ui.minigame.garden.radar");
                    p.StrokeCircle(bed.CenterX, bed.CenterY, radius * cell, cell * 0.07f, C.ButtonBlue.WithAlpha(alpha));
                    p.StrokeCircle(bed.CenterX, bed.CenterY, radius * cell * 0.7f, cell * 0.04f, C.CreamTop.WithAlpha(0.7f * alpha));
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

        /// <summary>A radar's mark on a bed it showed: a gem's colour peeking through (a sparkle) where a shape lies, a faint dot on plain soil.</summary>
        private static void Peek(IPainter p, Box tile, GardenShapeKind? kind)
        {
            p.Mark("ui.minigame.garden.radar");
            if (kind is GardenShapeKind k)
            {
                float s = tile.Width * 0.22f;
                p.FillCircle(tile.CenterX, tile.CenterY, s * 1.3f, C.CreamTop.WithAlpha(0.5f));
                Gem(p, Box.FromCenter(tile.CenterX, tile.CenterY, s * 1.6f, s * 1.6f), k, 0f);
            }
            else
            {
                p.FillCircle(tile.CenterX, tile.CenterY, tile.Width * 0.09f, C.CreamTop.WithAlpha(0.45f));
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
        /// The shovel, the bomb and the radar at the bottom: each on a cream tile with its count and the green "+"; the tool in
        /// hand lifted in a gold glow; a tap picks it (<see cref="PickTool"/>: one with none left gets more, the prototype's
        /// test); the shovel's tile shakes when a tap on a bed found no shovel.
        /// </summary>
        private static void Tools(IPainter p, DesignApp app, SprigGardenRegions r, SprigGardenSession s, float now)
        {
            SprigGardenGame game = s.Game;
            p.Mark("ui.minigame.garden.tools");
            for (int i = 0; i < 3; i++)
            {
                var kind = (GardenToolKind)i;
                Box tile = r.Tools[i];
                int count = kind switch { GardenToolKind.Shovel => game.Shovels, GardenToolKind.Bomb => game.Bombs, _ => game.Radars };
                bool armed = s.Armed == kind;
                if (kind == GardenToolKind.Shovel && s.EmptyAt >= 0f && now - s.EmptyAt < 0.4f)
                {
                    float t = (now - s.EmptyAt) / 0.4f;
                    tile = tile.Offset((float)Math.Sin(t * Math.PI * 6) * (1f - t) * tile.Width * 0.06f, 0f);
                }

                if (armed && kind != GardenToolKind.Shovel)
                {
                    tile = tile.Offset(0f, -tile.Height * 0.08f);
                    p.FillRound(tile.Inset(-p.U(10f)), tile.Height * 0.3f, C.GardenGemO.WithAlpha(0.55f));
                }

                Kit.RaisedRow(p, tile, tile.Height * 0.24f, armed ? GardenLook.White : GardenLook.RowCream);
                (Box icon, Box plus, Box countBox) = SprigGardenLook.Tool(tile);
                if (count <= 0)
                {
                    p.PushAlpha(0.5f);
                }

                ToolIcon(p, kind, icon);
                if (count <= 0)
                {
                    p.PopAlpha();
                }

                Count(p, countBox, PlaytestText.F("minigame.garden.count", count), pill: false);
                GardenToolKind picked = kind;
                p.Hit(tile, () => PickTool(app, picked));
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
        }

        /// <summary>
        /// A tap on a tool's tile: the shovel in hand; the bomb or the radar picked for the next bed (again, back to the
        /// shovel); a tool with none left gets more instead, as its green "+" says (a prototype's test: ten shovels, one bomb
        /// or radar).
        /// </summary>
        private static void PickTool(DesignApp app, GardenToolKind picked)
        {
            SprigGardenSession s = app.Garden;
            SprigGardenGame game = s.Game;
            int count = picked switch { GardenToolKind.Shovel => game.Shovels, GardenToolKind.Bomb => game.Bombs, _ => game.Radars };
            if (count <= 0)
            {
                switch (picked)
                {
                    case GardenToolKind.Shovel:
                        game.AddShovels(SprigGardenGame.TestShovels);
                        break;
                    case GardenToolKind.Bomb:
                        game.AddBombs(SprigGardenGame.TestTools);
                        break;
                    default:
                        game.AddRadars(SprigGardenGame.TestTools);
                        break;
                }
            }
            else if (picked == GardenToolKind.Shovel || s.Armed == picked)
            {
                s.Armed = GardenToolKind.Shovel;
            }
            else
            {
                s.Armed = picked;
            }

            app.Sound.Play(SoundCue.Click);
        }

        /// <summary>A tool's icon, drawn (the owner's pictures to come): a trowel, a navy bomb with a yellow flower, a blue radar.</summary>
        internal static void ToolIcon(IPainter p, GardenToolKind kind, Box box)
        {
            float s = box.Width;
            switch (kind)
            {
                case GardenToolKind.Shovel:
                    p.Mark("ui.minigame.garden.tool.shovel");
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
                    break;
                case GardenToolKind.Bomb:
                    p.Mark("ui.minigame.garden.tool.bomb");
                    float cx = box.CenterX, cy = box.CenterY + (s * 0.08f), rr = s * 0.36f;
                    p.Line(cx + (rr * 0.4f), cy - (rr * 0.85f), cx + (rr * 0.75f), cy - (rr * 1.25f), s * 0.05f, C.WoodMid);
                    p.FillCircle(cx + (rr * 0.8f), cy - (rr * 1.3f), s * 0.06f, C.GardenGemO);
                    p.FillRound(Box.FromCenter(cx + (rr * 0.3f), cy - (rr * 0.82f), rr * 0.5f, rr * 0.3f), rr * 0.08f, C.StoneFace.Darken(0.3f));
                    p.FillCircle(cx, cy, rr, C.ButtonDark);
                    p.FillCircle(cx - (rr * 0.1f), cy - (rr * 0.1f), rr * 0.82f, C.ButtonDark.Lighten(0.15f));
                    for (int k = 0; k < 5; k++)
                    {
                        double a = (k * Math.PI * 2.0 / 5.0) - (Math.PI / 2.0);
                        p.FillCircle(cx + (float)Math.Cos(a) * rr * 0.28f, cy + (float)Math.Sin(a) * rr * 0.28f, rr * 0.22f, C.GardenGemO);
                    }

                    p.FillCircle(cx, cy, rr * 0.16f, C.GardenGemJ);
                    p.FillCircle(cx - (rr * 0.45f), cy - (rr * 0.45f), rr * 0.14f, C.CreamTop.WithAlpha(0.7f));
                    break;
                default:
                    p.Mark("ui.minigame.garden.tool.radar");
                    float x0 = box.CenterX, y0 = box.CenterY, r0 = s * 0.42f;
                    p.FillCircle(x0, y0, r0, C.ButtonBlue.Darken(0.25f));
                    p.FillCircle(x0, y0, r0 * 0.88f, C.ButtonBlue);
                    p.StrokeCircle(x0, y0, r0 * 0.6f, s * 0.025f, C.CreamTop.WithAlpha(0.6f));
                    p.StrokeCircle(x0, y0, r0 * 0.32f, s * 0.025f, C.CreamTop.WithAlpha(0.6f));
                    float[] sweep =
                    {
                        x0, y0,
                        x0 + (r0 * 0.86f), y0 - (r0 * 0.1f),
                        x0 + (r0 * 0.6f), y0 - (r0 * 0.62f),
                    };
                    p.FillPolygon(sweep, 3, C.CreamTop.WithAlpha(0.45f));
                    p.FillCircle(x0, y0, s * 0.05f, C.CreamTop);
                    p.FillCircle(x0 - (r0 * 0.45f), y0 - (r0 * 0.45f), r0 * 0.14f, C.CreamTop.WithAlpha(0.55f));
                    break;
            }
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

        /// <summary>A tap on the beds: the bed under the finger dug with the tool in hand (the bomb and the radar go back to the shovel after one use).</summary>
        private static void Tap(DesignApp app, SprigGardenRegions r, float x, float y)
        {
            SprigGardenSession s = app.Garden;
            if (SprigGardenLook.CellAt(r, x, y) is not (int bx, int by))
            {
                return;
            }

            SprigGardenGame game = s.Game;
            switch (s.Armed)
            {
                case GardenToolKind.Bomb:
                    if (game.Bomb(bx, by))
                    {
                        s.Bombs.Add((bx, by, app.Now));
                        app.Sound.Play(SoundCue.Booster);
                    }

                    s.Armed = GardenToolKind.Shovel;
                    break;
                case GardenToolKind.Radar:
                    if (game.Radar(bx, by))
                    {
                        app.Sound.Play(SoundCue.Booster);
                    }

                    s.Armed = GardenToolKind.Shovel;
                    break;
                default:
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

                    break;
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
        /// shovel lit, its caption over it at the left (a tap digs a bed for a shovel); the bomb and the radar lit, their
        /// caption over them at the right.
        /// </summary>
        public static Explainer Guide(IPainter p, DesignApp app)
        {
            SprigGardenGame game = app.Garden.Game;
            float u = p.U(1f);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            SprigGardenRegions r = SprigGardenLook.Page(safe, u, game.Width, game.Height);
            var ex = new Explainer { Logo = DrawLogo, LogoBox = r.Logo };
            float margin = p.U(ExplainerLook.MarginUnits);

            var find = new ExplainItem(PlaytestText.T("minigame.garden.explain.find")) { CaptionUnits = 48f };
            (_, float findLine, Box findBlock) = Explainers.Caption(p, find);
            find.At(safe.CenterX, r.Find.Bottom + p.U(110f) + findLine)
                .Spot(r.Bar, 8f, (r.Bar.Height / 2f / u) + 8f)
                .Spot(r.Find, 8f, (r.Find.Height * 0.22f / u) + 8f)
                .ArrowTo(r.Find, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.5f);
            ex.Items.Add(find);

            Box shovel = r.Tools[0];
            var dig = new ExplainItem(PlaytestText.T("minigame.garden.explain.dig")) { CaptionUnits = 44f };
            (_, float digLine, Box digBlock) = Explainers.Caption(p, dig);
            dig.At(Math.Max(safe.Left + margin + (digBlock.Width / 2f), shovel.CenterX), shovel.Top - p.U(150f) - digLine)
                .Spot(shovel, 8f, (shovel.Height * 0.24f / u) + 8f)
                .ArrowTo(shovel, ExplainerEdge.Top, ExplainerEdge.Bottom, 0.5f);
            ex.Items.Add(dig);

            Box tools = new Box(r.Tools[1].Left, r.Tools[1].Top, r.Tools[2].Right, r.Tools[2].Bottom);
            var more = new ExplainItem(PlaytestText.T("minigame.garden.explain.tools")) { CaptionUnits = 44f };
            (_, float moreLine, Box moreBlock) = Explainers.Caption(p, more);
            more.At(Math.Min(safe.Right - margin - (moreBlock.Width / 2f), tools.CenterX + p.U(40f)), shovel.Top - p.U(330f) - moreLine)
                .Spot(r.Tools[1], 8f, (shovel.Height * 0.24f / u) + 8f)
                .Spot(r.Tools[2], 8f, (shovel.Height * 0.24f / u) + 8f)
                .ArrowTo(r.Tools[2], ExplainerEdge.Top, ExplainerEdge.Bottom, 0.5f);
            ex.Items.Add(more);
            _ = findBlock;
            // "Tap to continue" over the beds' middle (the tools at the page's bottom are lit).
            ex.TapY = r.Board.CenterY;
            return ex;
        }
    }
}
