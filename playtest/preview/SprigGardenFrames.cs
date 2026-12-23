using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Sprig's Garden (the owner's mockup and pictures of 2026-12-15; frames 480–488 and 509–519): Home's garden bubble opening the page,
    /// the first garden fresh, the mockup's garden (7 × 6, four shapes) mid-dig with a shape found, no shovel left, the garden
    /// after one done, a found shape flying into Find:, the beds dug with the trowel, each at its own moment, and the page's
    /// explainer; 509–514 the passage between two gardens (the owner's word of 2026-12-23): a sign with several rewards, the reward
    /// landing, the sign, the first bite, the chest's sign, the page open again; 515–519 the last garden's chest (his word of that day):
    /// leaping off the bar, waiting for its tap, opening, open with "Play again", and the page left and opened again.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> SprigGarden(ContentSet content)
        {
            DesignApp App(string data)
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
                CloseAll(app);
                return app;
            }

            ReferenceHomeRegions Regions(SkiaPainter p) => ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));

            SprigGardenRegions Page(SkiaPainter p, SprigGardenGame game) =>
                SprigGardenLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f), game.Width, game.Height, game.FitColumns, game.FitRows);

            static int IndexIn(IReadOnlyList<int> list, int value) => Enumerable.Range(0, list.Count).First(i => list[i] == value);

            DesignApp Open(SkiaPainter p, string data)
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Tap(p, HomeScreen.BubbleBox(Regions(p), app, "minigame:garden"));
                Run(app, p, 0.3f);
                Expect(app.IsOpen(Overlay.MiniGameGarden), "the garden's bubble opens Sprig's Garden");
                return app;
            }

            void TapBed(SkiaPainter p, SprigGardenRegions r, int x, int y) => Tap(p, SprigGardenLook.Cell(r, x, y));

            // Moves the session to garden <stage> (each one before it dug out with exactly the shovels its shapes take, so the
            // count is the start's again) and lets its bar settle.
            void ToStage(DesignApp app, SkiaPainter p, int stage)
            {
                SprigGardenSession s = app.Garden;
                while (s.Game.Stage < stage)
                {
                    s.Game.AddShovels(s.Game.Shapes.Sum(shape => shape.Cells.Count));
                    foreach (GardenShape shape in s.Game.Shapes)
                    {
                        foreach ((int x, int y) in shape.Cells)
                        {
                            s.Game.Dig(x, y);
                        }
                    }

                    s.Next(app.Now);
                }

                Run(app, p, 1.4f);
            }

            yield return new Fixture(480, "garden-home", "Home with Sprig's Garden's bubble (the owner's garden bed) under the slingshot's, opening the garden", (p, data) =>
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Expect(Shows(p, PlaytestText.T("minigame.garden.bubble")), "the garden's bubble");
                Expect(HomeScreen.Bubbles(app, HomeScreen.Look(app)).Count(b => b.Key == "minigame:garden") == 1, "one garden bubble");
                string picture = PainterBase.DecorPrefix + OwnerPictures.GardenBubble;
                Expect(p.DrawnSprites.Contains(picture) == p.HasSprite(picture), "the owner's garden bed when the build carries it");
                Tap(p, HomeScreen.BubbleBox(Regions(p), app, "minigame:garden"));
                Run(app, p, 0.3f);
                Expect(app.IsOpen(Overlay.MiniGameGarden), "the bubble opens the garden");
                Expect(app.Back() && app.Overlays.Count == 0, "back to Home");
                RunTo(app, p, 1.5f);
            });

            yield return new Fixture(481, "garden-page", "Sprig's Garden: the header (info, the owner's logo, close), the bar with each garden's reward and the chest, the time left, Find: with the first garden's two shapes, the owner's frame and soil tiles, the shovel", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SprigGardenGame game = app.Garden.Game;
                SprigGardenRegions r = Page(p, game);
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(new[] { r.Info, r.Close, r.Logo, r.Bar, r.Timer, r.Find, r.Board, r.Shovel }.All(b => b.Within(safe)), "everything in the safe area");
                Expect(r.Info.Right < r.Logo.Left && r.Logo.Right < r.Close.Left, "info, the logo, close");
                Expect(r.Bar.Top >= r.Logo.Bottom - 1f && r.Timer.Top >= r.Bar.Bottom && r.Find.Top >= r.Timer.Bottom && r.Board.Top >= r.Find.Bottom && r.Shovel.Top >= r.Board.Bottom, "the rows in the mockup's order");
                Expect(p.DrawnSprites.Contains(SprigGardenScreen.Logo) == p.HasSprite(SprigGardenScreen.Logo), "the owner's logo when the build carries it");
                Expect(p.DrawnSprites.Contains(SprigGardenScreen.Background) == p.HasSprite(SprigGardenScreen.Background), "the owner's garden behind it when the build carries it");
                Expect(p.HasSprite(SprigGardenScreen.Tile) == p.DrawnSprites.Contains(SprigGardenScreen.Tile), "the owner's soil tiles");
                Expect(Shows(p, PlaytestText.T("minigame.garden.find")), "Find:");
                Expect(Shows(p, PlaytestText.F("minigame.garden.count", SprigGardenGame.StartShovels)), "the shovels' count");
                Expect(Shows(p, SlingshotPhysicsScreen.CountText(app.Garden.Checkpoints.All[0].Reward)), "the first checkpoint's count on its icon");
                Expect(game.Stage == 0 && game.Digs.Count == 0 && game.Shapes.Count == 2, "the first garden, nothing dug");
                Expect(Math.Abs(SprigGardenLook.Cell(r, 0, 0).Width - SprigGardenLook.Cell(r, 0, 0).Height) < 0.5f, "square beds");
                Expect(app.Back() && app.Overlays.Count == 0, "the system back closes it");
            });

            yield return new Fixture(482, "garden-digging", "The mockup's garden (7 × 6, four shapes, the fourth) mid-dig: plain soil and gems dug, the L found and checked on Find:, a bed levered up by the trowel", (p, data) =>
            {
                DesignApp app = Open(p, data);
                ToStage(app, p, 3);
                SprigGardenSession s = app.Garden;
                SprigGardenGame game = s.Game;
                SprigGardenRegions r = Page(p, game);
                Expect(game.Width == 7 && game.Height == 6 && game.Shapes.Count == 4, "the mockup's 7 × 6 with four shapes");
                game.AddShovels(14);
                GardenShape found = game.Shapes[0];
                foreach ((int x, int y) in found.Cells)
                {
                    TapBed(p, r, x, y);
                    Run(app, p, 0.12f);
                }

                // A few plain beds and one bed of another shape.
                int plain = 0;
                for (int y = 0; y < game.Height && plain < 5; y++)
                {
                    for (int x = 0; x < game.Width && plain < 5; x++)
                    {
                        if (game.ShapeAt(x, y) < 0 && !game.IsDug(x, y) && (x + y) % 3 == 0)
                        {
                            TapBed(p, r, x, y);
                            Run(app, p, 0.08f);
                            plain++;
                        }
                    }
                }

                (int ox, int oy) = game.Shapes[1].Cells[0];
                TapBed(p, r, ox, oy);
                Run(app, p, SprigGardenDig.GemOutAt + SprigGardenLook.LandedAfter() + SprigGardenLook.SlotPopSeconds);
                Expect(s.Landed(app.Now) == 1, "the first shape in its silhouette, checked on Find:");

                Expect(found.Found && game.FoundOrder.Count == 1, "the first shape found");
                Expect(p.Slots.Contains("ui.minigame.garden.gem") && !p.Slots.Contains("ui.minigame.garden.radar"), "the gems, no radar");

                // One more bed caught as the blade levers it up.
                for (int y = game.Height - 1; y >= 0; y--)
                {
                    int x = game.Width - 1;
                    if (!game.IsDug(x, y) && game.ShapeAt(x, y) < 0)
                    {
                        TapBed(p, r, x, y);
                        break;
                    }
                }

                Run(app, p, SprigGardenDig.FreeAt - 0.03f);
                Expect(p.Slots.Contains("ui.minigame.garden.dig") && p.Slots.Contains("ui.minigame.garden.pit"), "the trowel digging, the pits of the dug beds");
            });

            yield return new Fixture(483, "garden-no-shovels", "No shovel left: a tap on a bed digs nothing, the shovel shakes and the page says so; a tap on the shovel gets more (the prototype's test); only the shovel at the bottom (no bomb, no radar: the owner's word of 2026-12-15)", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SprigGardenSession s = app.Garden;
                SprigGardenGame game = s.Game;
                SprigGardenRegions r = Page(p, game);
                Expect(!p.Slots.Contains("ui.minigame.garden.tool.bomb") && !p.Slots.Contains("ui.minigame.garden.tool.radar"), "only the shovel at the bottom");
                int x = 0, y = 0;
                while (game.Shovels > 0)
                {
                    TapBed(p, r, x, y);
                    Run(app, p, 0.1f);
                    x++;
                }

                int dug = game.Digs.Count;
                TapBed(p, r, game.Width - 1, game.Height - 1);
                Run(app, p, 0.12f);
                Expect(game.Digs.Count == dug && game.Shovels == 0, "no shovel, no dig");
                Expect(s.EmptyAt >= 0f && Shows(p, PlaytestText.T("minigame.garden.empty")), "the shovel shakes, the page says so");
                Tap(p, r.Shovel);
                Run(app, p, 0.1f);
                Expect(game.Shovels == SprigGardenGame.TestShovels, "a tap on the empty shovel gets more (the prototype's test)");
                Tap(p, r.Shovel);
                Run(app, p, 0.1f);
                Expect(game.Shovels == SprigGardenGame.TestShovels, "and only while none is left");

                // Spent again, the frame ends on the shake and the message.
                for (int i = 0; i < SprigGardenGame.TestShovels; i++)
                {
                    game.Dig(i % game.Width, game.Height - 1 - (i / game.Width));
                }

                // Those beds dug and still, then the tap that finds no shovel.
                Run(app, p, SprigGardenDig.Seconds + 0.1f);
                TapBed(p, r, game.Width - 2, 1);
                Run(app, p, 0.15f);
            });

            // Digs the garden on out with taps and runs to <at> seconds of the passage after it (from the last gem's landing on "Find:").
            void DigOut(DesignApp app, SkiaPainter p, float at)
            {
                SprigGardenSession s = app.Garden;
                SprigGardenGame game = s.Game;
                SprigGardenRegions r = Page(p, game);
                int from = game.Stage;
                game.AddShovels(game.Shapes.Sum(shape => shape.Cells.Count));
                foreach (GardenShape shape in game.Shapes.ToArray())
                {
                    foreach ((int x, int y) in shape.Cells)
                    {
                        TapBed(p, r, x, y);
                        Run(app, p, 0.06f);
                    }
                }

                Expect(game.StageCleared, "every shape found");
                Expect(app.Now < s.PassageAt && !Takes(p, BarTap(r)), "the bar takes no tap while the last gems fly: its popup would hide the passage");
                ToPassage(app, p, at);
                Expect(s.PassageFrom == from, "the passage from the garden done");
            }

            // Digs every shape of the garden on out.
            static void FindAll(SprigGardenGame game)
            {
                game.AddShovels(game.Shapes.Sum(shape => shape.Cells.Count));
                foreach (GardenShape shape in game.Shapes.ToArray())
                {
                    foreach ((int x, int y) in shape.Cells)
                    {
                        game.Dig(x, y);
                    }
                }
            }

            // Runs the page at 60 frames a second until the passage's clock stands at <at>.
            static void ToPassage(DesignApp app, SkiaPainter p, float at)
            {
                for (int i = 0; i < 600 && (app.Garden.PassageAt < 0f || app.Now - app.Garden.PassageAt < at - 0.001f); i++)
                {
                    float step = app.Garden.PassageAt >= 0f ? Math.Min(1f / 60f, Math.Max(0.002f, app.Garden.PassageAt + at - app.Now)) : 1f / 60f;
                    p.Now += step;
                    p.BeginFrame();
                    app.Draw(p, step);
                }
            }

            // The bar's touch target (MiniGameStagesCard.BarHit): its plaque with it.
            static Box BarTap(SprigGardenRegions r) => new Box(r.Bar.Left, r.Bar.Top - (ProgressBarLook.PlaqueRise * r.Bar.Height), r.Bar.Right, r.Bar.Bottom);

            static bool Takes(SkiaPainter p, Box box) => p.Hits.Any(h => Math.Abs(h.Box.CenterX - box.CenterX) < 1f && Math.Abs(h.Box.CenterY - box.CenterY) < 1f && Math.Abs(h.Box.Width - box.Width) < 1f);

            yield return new Fixture(484, "garden-next", "A garden done, and the next one on after the passage (the owner's word of 2026-12-23): no card and no button between them, the checkpoint reached with its check, \"Stage 2/6\", the second garden's three silhouettes on Find: and its beds taking taps", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SprigGardenSession s = app.Garden;
                SprigGardenGame game = s.Game;
                Box shovel = Page(p, game).Shovel, bar = BarTap(Page(p, game));
                Expect(Takes(p, bar) && Takes(p, shovel) && Takes(p, SprigGardenLook.Grid(Page(p, game))), "the beds, the shovel and the bar take taps before");
                DigOut(app, p, 0.5f);
                Expect(game.Stage == 0 && !Takes(p, SprigGardenLook.Grid(Page(p, game))) && !Takes(p, shovel) && !Takes(p, bar), "in the passage the beds, the shovel and the bar take no taps");
                ToPassage(app, p, SprigGardenPassage.ShutAt + 0.02f);
                Expect(game.Stage == 1 && !game.StageCleared && game.Digs.Count == 0, "the second garden on as the earth covers the page");
                ToPassage(app, p, 1.9f);
                Tap(p, Page(p, game).Info);
                Run(app, p, 0.1f);
                Expect(app.IsOpen(Overlay.Explainer) && app.Back() && !app.IsOpen(Overlay.Explainer), "the info button works under the earth");
                ToPassage(app, p, SprigGardenPassage.Seconds + 1.2f);
                Expect(game.Stage == 1 && s.Passage(app.Now) < 0f, "once, and the passage is over");
                Expect(Shows(p, SlingshotPhysicsScreen.StageText(1, 6)) && Takes(p, SprigGardenLook.Grid(Page(p, game))) && Takes(p, shovel) && Takes(p, bar), "Stage 2/6, everything taking taps");

                // A page closed as the last gem flew and opened a minute later: the next garden is on, once, and nothing sounds late.
                var other = new SprigGardenSession();
                FindAll(other.Game);

                var heard = new List<SoundCue>();
                other.Sync(1f);
                other.Pass(1f);
                Expect(other.Game.Stage == 0 && other.PassageAt == other.ClearedAt && other.Passage(1f) < 0f, "the passage waits for the last gem");
                other.Sync(61f);
                other.Pass(61f);
                other.Sounds(61f, heard.Add);
                Expect(other.Game.Stage == 1 && other.Passage(61f) < 0f && other.ClearedAt < 0f && heard.Count == 0, "the next garden after a long absence, silent");
                for (int i = 0; i < 5; i++)
                {
                    other.Sync(62f + i);
                    other.Pass(62f + i);
                }

                Expect(other.Game.Stage == 1, "and only the next one");

                // Out of the second garden the first one's checkpoint keeps its check until the reward lands, and the second takes its own then,
                // also on a page opened again just before that, whose fill has not run yet.
                foreach (float opened in new[] { 0f, SprigGardenPassage.LandAt - 0.1f })
                {
                    var bars = new SprigGardenSession();
                    while (bars.Game.Stage < 1)
                    {
                        FindAll(bars.Game);
                        bars.Next(1f);
                    }

                    SprigGardenScreen.BarState(bars, 1f);
                    FindAll(bars.Game);
                    bars.Sync(5f);
                    bars.Pass(5f);
                    for (float t = opened; t < SprigGardenPassage.ShutAt - 0.01f; t += 1f / 60f)
                    {
                        ProgressBarState state = SprigGardenScreen.BarState(bars, bars.PassageAt + t);
                        bool landed = t >= SprigGardenPassage.LandAt + 0.001f;
                        if (landed || t < SprigGardenPassage.LandAt - 0.001f)
                        {
                            Expect(state.Reached == (landed ? 2 : 1) && (landed ? state.SinceReached >= 0f : state.SinceReached < 0f && state.CheckScale == 1f), "the checkpoint reached and its check at " + t + ", opened at " + opened);
                        }
                    }
                }

                // Played on: each of its sounds once, as the clock comes to it.
                FindAll(other.Game);

                other.Sync(100f);
                other.Sounds(100f + SprigGardenDig.Seconds, _ => { });
                for (float now = 100f; now < 110f; now += 1f / 60f)
                {
                    other.Sync(now);
                    other.Pass(now);
                    if (other.PassageAt >= 0f && now >= other.PassageAt)
                    {
                        other.Sounds(now, heard.Add);
                    }
                }

                Expect(other.Game.Stage == 2 && heard.SequenceEqual(new[] { SoundCue.Key, SoundCue.Slide, SoundCue.Dig, SoundCue.Dig, SoundCue.Dig }), "the reward's landing, the earth's rumble, the sign, the two stabs");

                // The explainer opened while the last gems fly holds the passage up, the garden's end with it, and closed it plays from its start.
                DesignApp held = Open(p, data);
                DigOut(held, p, -0.3f);
                Tap(p, Page(p, held.Garden.Game).Info);
                Run(held, p, 3f);
                Expect(held.IsOpen(Overlay.Explainer) && held.Garden.Passage(held.Now) < 0f && held.Garden.Game.Stage == 0 && held.Garden.ClearedAt == held.Garden.PassageAt && held.Garden.PassageAt > held.Now, "it waits under the explainer");
                Expect(SprigGardenScreen.BarState(held.Garden, held.Now).Reached == 0, "the checkpoint not reached meanwhile");
                Expect(held.Back(), "the explainer closes");
                Run(held, p, 0.5f);
                Expect(held.Garden.Passage(held.Now) is > 0.2f and < 0.6f && held.Garden.Game.Stage == 0, "and it plays from its start");

                // The last garden done: the bar takes no tap until its chest leaps.
                DesignApp end = Open(p, data);
                ToStage(end, p, GardenStages.All.Count - 1);
                FindAll(end.Garden.Game);
                Run(end, p, 0.3f);
                Expect(!end.Garden.Chest.Runs(end.Now) && !Takes(p, BarTap(Page(p, end.Garden.Game))), "no stages popup over the last chest");
                end.Garden.Game.AddShovels(7);
                int left = end.Garden.Game.Shovels;
                end.Garden.Restart(end.Now);
                Expect(end.Garden.Game.Stage == 0 && end.Garden.Game.Shovels == left, "Play again keeps the shovels left");
                Run(app, p, 0.05f);
            });

            yield return new Fixture(509, "garden-passage-rewards", "The passage's sign with several rewards (the owner's word of 2026-12-23: rewards, how many a stage gives and the stages can be changed freely), a made-up list: 1000 coins, Bloom Burst ×10 and a Coin Rush of 120 minutes in a row with their counts under them; the two won before them (a Coin Rush of 120 minutes and Bloom Burst ×10) landed one after another", (p, data) =>
            {
                SlingshotStage coins = SlingshotStage.Of(SlingshotRewardKind.Coins, 1000), burst = SlingshotStage.Of(SlingshotRewardKind.Booster, 10, "bloom_burst"), rush = SlingshotStage.Of(SlingshotRewardKind.CoinRush, 120);
                DesignApp app = Open(p, data);
                SprigGardenSession s = app.Garden;
                void Give(params SlingshotStage[] next) =>
                    s.Checkpoints = new SlingshotPhysicsCheckpoints(GardenStages.Rewards(GardenStages.All).Select((own, i) => i == 0 ? rush.And(burst) : i == 1 ? next[0].And(next.Skip(1).ToArray()) : own).ToArray());
                int Times(SlingshotStage reward) => p.Texts.Count(t => t.Text == SlingshotPhysicsScreen.CountText(reward));
                Give(coins, burst, rush);
                DigOut(app, p, 0.58f);
                Expect(Times(rush) == 2 && Times(burst) == 1 && Shows(p, PlaytestText.F("minigame.reward.more", 1)), "both won rewards in the air with their counts, the first's on the bar too with the \"+1\"");
                p.Slots.Clear();
                ToPassage(app, p, SprigGardenPassage.LandsAt(0, 2) + 0.04f);
                Expect(Times(rush) == 1 && Times(burst) == 0 && p.Slots.Contains("ui.minigame.garden.passage.reward"), "the first landed, the second about to with its count dropped, the checkpoint not reached yet");
                ToPassage(app, p, SprigGardenPassage.LandsAt(1, 2) + 0.1f);
                Expect(Times(rush) == 0 && Times(burst) == 0, "reached as the last lands");
                ToPassage(app, p, SprigGardenPassage.ShutAt + 0.05f);
                Expect(s.Game.Stage == 0, "the earth held back for the second one");

                // One to five on the sign, each inside the board; the frame shows three.
                float at = SprigGardenPassage.ReadableAt + SprigGardenPassage.Late(2) + 0.06f;
                foreach (int count in new[] { 1, 2, 4, 5, 3 })
                {
                    Give(new[] { coins, burst, rush, coins, burst }.Take(count).ToArray());
                    ToPassage(app, p, at += 0.06f);
                    float u = p.U(1f), cx = p.Width / 2f, cy = (p.Height * 0.735f) + (SprigGardenPassage.BoardY * u);
                    var board = new Box(cx - (316f * u), cy - (216f * u), cx + (316f * u), cy + (216f * u));
                    var counts = p.Texts.Where(t => t.Text == SlingshotPhysicsScreen.CountText(coins) || t.Text == SlingshotPhysicsScreen.CountText(burst) || t.Text == SlingshotPhysicsScreen.CountText(rush)).ToArray();
                    Expect(s.Game.Stage == 1 && counts.Length == count && counts.All(t => t.Box.Within(board)), count + " counts inside the board");
                    Expect(Shows(p, PlaytestText.T(count > 1 ? "minigame.passage.next_rewards" : "minigame.next_reward")), "\"Next reward\", or \"Next rewards\" for more than one");
                }
            });

            yield return new Fixture(510, "garden-passage-slide", "The passage between two gardens (the owner's word of 2026-12-23): the 50 coins the first garden won have landed in their checkpoint, and the slide of earth he chose comes down over the page, its left tongue ahead, clods and crumbs tumbling before it", (p, data) =>
            {
                DesignApp app = Open(p, data);
                DigOut(app, p, 0.58f);
                Expect(p.Slots.Contains("ui.minigame.garden.passage.reward") && !p.DrawnSprites.Contains(SprigGardenScreen.PassageEarth), "the reward in the air, no earth yet");
                Expect(p.Texts.Count(t => t.Text == SlingshotPhysicsScreen.CountText(app.Garden.Checkpoints.All[0].Reward)) >= 2, "its count beside it and on the bar still");
                ToPassage(app, p, SprigGardenPassage.SlideAt - 0.01f);
                Expect(!Shows(p, SlingshotPhysicsScreen.CountText(app.Garden.Checkpoints.All[0].Reward)), "landed: neither its count nor the bar's is there");
                Expect(SprigGardenScreen.BarState(app.Garden, app.Now) is { CheckScale: > 0.9f, Reached: 1 }, "its check stands before the earth comes");
                ToPassage(app, p, 1.16f);
                Expect(app.Garden.Game.Stage == 0 && !Shows(p, PlaytestText.F("minigame.garden.number", 2)), "the first garden still, no sign yet");
                Expect(p.HasSprite(SprigGardenScreen.PassageEdges) == p.DrawnSprites.Contains(SprigGardenScreen.PassageEdges), "the slide's tongues when the build carries them");
            });

            yield return new Fixture(511, "garden-passage-sign", "The passage's sign standing in the earth, read: \"Garden 2\" on the owner's flowered plank, \"Next reward\" with Shuffle ×1, \"Find:\" and the three shapes carved in the small plank; sprouts, a daisy, a green beetle walking by, buried crystals", (p, data) =>
            {
                DesignApp app = Open(p, data);
                DigOut(app, p, 2.2f);
                Expect(Shows(p, PlaytestText.F("minigame.garden.number", 2)) && Shows(p, PlaytestText.T("minigame.next_reward")) && Shows(p, PlaytestText.T("minigame.garden.find")), "the next garden's number, Next reward, Find:");
                Expect(Shows(p, SlingshotPhysicsScreen.CountText(app.Garden.Checkpoints.All[1].Reward)) && p.Slots.Contains("ui.minigame.garden.passage.carving"), "its count, the shapes carved");
                Expect(p.HasSprite(SprigGardenScreen.PassageSheet) == p.DrawnSprites.Contains(SprigGardenScreen.PassageSheet) && p.HasSprite(SprigGardenScreen.PassageEarth) == p.DrawnSprites.Contains(SprigGardenScreen.PassageEarth), "the passage's pictures when the build carries them");
                Expect(p.SpriteSize(SprigGardenScreen.PassageSheet) == (SprigGardenPassageSheet.Width, SprigGardenPassageSheet.Height) && p.SpriteSize(SprigGardenScreen.PassageEdges) == (SprigGardenPassageSheet.EdgesWidth, SprigGardenPassageSheet.EdgesHeight) && p.SpriteSize(SprigGardenScreen.PassageEarth) == (SprigGardenPassageSheet.EarthWidth, SprigGardenPassageSheet.EarthHeight), "each its own size");

                // Under the earth nobody draws the page, but on a phone its pictures stay asked for, so that no memory call drops one before the first bite.
                SkiaPainter.Warms = true;
                p.DrawnSprites.Clear();
                Run(app, p, 0.02f);
                SkiaPainter.Warms = false;
                Expect(new[] { SprigGardenScreen.Background, SprigGardenScreen.Frame, SprigGardenScreen.Tile }.All(p.DrawnSprites.Contains), "the page's pictures asked for under the earth");
                Run(app, p, 0.02f);
            });

            yield return new Fixture(512, "garden-passage-bite", "The trowel's first bite: the sign flung away with the first clods, the second garden's beds, frame and lawn showing at once in the trench, the trowel looping back down inside it for the second", (p, data) =>
            {
                DesignApp app = Open(p, data);
                DigOut(app, p, SprigGardenPassage.BiteAt - 0.02f);
                p.Slots.Clear();
                ToPassage(app, p, SprigGardenPassage.BiteAt + 0.07f);
                Expect(p.Slots.Contains("ui.minigame.garden.passage.trowel") && p.Slots.Contains("ui.minigame.garden.bed"), "the trowel, and the next garden's beds under the earth");
                Expect(app.Garden.Game.Stage == 1, "the second garden");
            });

            yield return new Fixture(513, "garden-passage-chest", "The passage into the last garden: \"Garden 6\", the closed wooden sprout chest as the next reward, its six shapes carved in the plank", (p, data) =>
            {
                DesignApp app = Open(p, data);
                ToStage(app, p, GardenStages.All.Count - 2);
                DigOut(app, p, 2.0f);
                Expect(Shows(p, PlaytestText.F("minigame.garden.number", GardenStages.All.Count)) && app.Garden.Game.Stage == GardenStages.All.Count - 1, "the last garden's sign");
            });

            yield return new Fixture(514, "garden-passage-open", "The page open again: the earth gone, a bed tapped at once and being dug while \"Stage 2/6\" has turned over, the last shape settles on Find: and the trowel lands on its card", (p, data) =>
            {
                DesignApp app = Open(p, data);
                DigOut(app, p, SprigGardenPassage.TapsAt - 0.03f);
                SprigGardenGame game = app.Garden.Game;
                SprigGardenRegions r = Page(p, game);
                TapBed(p, r, 1, 2);
                Expect(game.Digs.Count == 0, "no tap a moment before the beds are clear");
                ToPassage(app, p, SprigGardenPassage.TapsAt + 0.001f);
                TapBed(p, r, 1, 2);
                Expect(game.Digs.Count == 1 && game.IsDug(1, 2), "the first tap digs at once");
                p.Slots.Clear();
                ToPassage(app, p, SprigGardenPassage.CardAt + 0.04f);
                Expect(p.Slots.Contains("ui.minigame.garden.dig") && Shows(p, SlingshotPhysicsScreen.StageText(1, 6)), "the bed being dug, Stage 2/6");
            });

            yield return new Fixture(487, "garden-flight", "A shape found (the owner's word of 2026-12-16): its gems flying out of the beds one after another into its silhouette on Find:, the first one almost in its place; the other shapes' silhouettes turned as they lie on the beds", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SprigGardenSession s = app.Garden;
                SprigGardenGame game = s.Game;
                SprigGardenRegions r = Page(p, game);
                game.AddShovels(30);
                GardenShape shape = game.Shapes[0];
                foreach ((int x, int y) in shape.Cells)
                {
                    TapBed(p, r, x, y);
                    Run(app, p, 0.06f);
                }

                Run(app, p, SprigGardenDig.GemOutAt + SprigGardenLook.FlightStart(2) + (SprigGardenLook.FlySeconds * 0.45f));
                Expect(shape.Found && s.Landed(app.Now) == 0, "the shape found, its blocks still on their way");
                Expect(p.Slots.Contains("ui.minigame.garden.flight") && p.Slots.Contains("ui.minigame.garden.silhouette"), "the gems in flight over the silhouettes");
            });

            yield return new Fixture(488, "garden-dig", "Digging the beds (the owner's word of 2026-12-22, \"a small animation of digging the bed with the trowel\"): beds tapped one after another, each at its own moment: the trowel swinging in, stabbed in with the crust cracked, levering a clod up, the clod thrown and a gem hopping out of the earth, the clod's crumbs on the bed beside it, an empty pit", (p, data) =>
            {
                DesignApp app = Open(p, data);
                ToStage(app, p, 3);
                SprigGardenSession s = app.Garden;
                SprigGardenGame game = s.Game;
                SprigGardenRegions r = Page(p, game);
                game.AddShovels(14);
                Expect(!p.HasSprite(SprigGardenScreen.DigSheet) || p.SpriteSize(SprigGardenScreen.DigSheet) == ((int)SprigGardenDigSheet.Width, (int)SprigGardenDigSheet.Height), "the digging sheet its own size");
                (int X, int Y) Bed(bool gem, int from) => Enumerable.Range(from, game.Width * game.Height).Select(i => i % (game.Width * game.Height)).Select(i => (X: i % game.Width, Y: i / game.Width))
                    .First(b => b.X > 0 && b.X < game.Width - 1 && b.Y > 0 && game.ShapeAt(b.X, b.Y) >= 0 == gem && !game.IsDug(b.X, b.Y) && game.Digs.All(d => Math.Abs(d.X - b.X) + Math.Abs(d.Y - b.Y) > 1));

                // Each tap waits for none: seven beds open within a second.
                foreach ((bool gem, int from, float wait) in new[] { (false, 8, 0.36f), (true, 30, 0.15f), (true, 10, 0.15f), (true, 24, 0.12f), (false, 36, 0.15f), (true, 12, 0.12f), (false, 20, 0.08f) })
                {
                    (int x, int y) = Bed(gem, from);
                    int before = game.Digs.Count;
                    TapBed(p, r, x, y);
                    Run(app, p, wait);
                    Expect(game.Digs.Count == before + 1, "a tap digs its bed while others are still being dug");
                }

                Expect(app.Now - s.DigAt(0) > SprigGardenDig.Seconds && app.Now - s.DigAt(1) < SprigGardenDig.Seconds, "the first done, six at once");
                Expect(p.Slots.Contains("ui.minigame.garden.dig") && p.Slots.Contains("ui.minigame.garden.pit"), "the digging and the pits");
                Expect(p.DrawnSprites.Contains(SprigGardenScreen.DigSheet) == p.HasSprite(SprigGardenScreen.DigSheet), "the owner's soil, cut for the digging, when the build carries it");

                // A clod falls neither on the wooden frame nor on a gem, also on one whose bed is tapped just after its own.
                var beside = new SprigGardenSession();
                beside.Game.AddShovels(90);
                float at = 1f;
                for (int y = 0; y < beside.Game.Height; y++)
                {
                    for (int x = beside.Game.Width - 1; x >= 0; x--)
                    {
                        beside.Game.Dig(x, y);
                        beside.Sync(at);
                        at += 0.1f;
                    }
                }

                foreach (GardenDig dig in beside.Game.Digs)
                {
                    (float lx, float ly) = SprigGardenScreen.LandingOf(beside, dig.Order);
                    int tx = dig.X + (int)Math.Round(lx), ty = dig.Y + (int)Math.Round(ly);
                    Expect(beside.Game.InRange(tx, ty), "the clod comes down in the garden");
                    GardenDig? under = beside.Game.Digs.Where(d => d.X == tx && d.Y == ty).Select(d => (GardenDig?)d).FirstOrDefault();
                    bool open = under is GardenDig u && u.Shape >= 0 && beside.DigAt(u.Order) < beside.DigAt(dig.Order) + SprigGardenDig.FreeAt;
                    Expect(!open || beside.FoundAt(IndexIn(beside.Game.FoundOrder, under!.Value.Shape)) < beside.DigAt(dig.Order) + SprigGardenDig.LandAt || Math.Abs(Math.Abs(lx) - 0.5f) < 0.01f, "and never on an open gem");
                }

                // The sounds come with the blade and the gem, each once; those of a page closed meanwhile stay silent.
                var other = new SprigGardenSession();
                GardenShape shape = other.Game.Shapes[0];
                var heard = new List<SoundCue>();
                other.Game.Dig(shape.Cells[0].X, shape.Cells[0].Y);
                other.Sync(1f);
                other.Sounds(1.02f, heard.Add);
                Expect(heard.Count == 0, "no sound before the blade is in");
                other.Sounds(1f + SprigGardenDig.HitAt, heard.Add);
                other.Sounds(1f + SprigGardenDig.HitAt + 0.02f, heard.Add);
                Expect(heard.SequenceEqual(new[] { SoundCue.Dig }), "the digging as the blade goes in, once");
                other.Sounds(1f + SprigGardenDig.GemPopAt, heard.Add);
                Expect(heard.SequenceEqual(new[] { SoundCue.Dig, SoundCue.Clear }), "the gem as it hops out");
                other.Game.Dig(shape.Cells[1].X, shape.Cells[1].Y);
                other.Sync(3f);
                other.Sounds(60f, heard.Add);
                Expect(heard.Count == 2, "nothing late");
            });

            yield return new Fixture(486, "garden-big", "The last garden (8 × 8, six shapes, the chest's) mid-dig: its board fills the room, its beds the size of the first garden's (every garden its own size: the owner's word of 2026-12-15)", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SprigGardenRegions first = Page(p, app.Garden.Game);
                ToStage(app, p, GardenStages.All.Count - 1);
                SprigGardenSession s = app.Garden;
                SprigGardenGame game = s.Game;
                SprigGardenRegions r = Page(p, game);
                Expect(game.Width == 8 && game.Height == 8 && game.Shapes.Count == 6, "the last garden: 8 × 8 with six shapes");
                Expect(Math.Abs(r.Cell - first.Cell) < 0.01f, "a bed the first garden's size");
                Expect(r.Board.Width * r.Board.Height > first.Board.Width * first.Board.Height * 2.2f, "a board much bigger than the first garden's");
                Expect(r.Board.Width > ScreenLayout.SafeArea(p.Width, p.Height, p.Insets).Width * 0.8f || r.Board.Height > (r.Shovel.Top - r.Find.Bottom) * 0.8f, "filling the room");
                game.AddShovels(15);
                foreach ((int x, int y) in game.Shapes[2].Cells)
                {
                    TapBed(p, r, x, y);
                    Run(app, p, 0.1f);
                }

                for (int i = 0; i < 9; i++)
                {
                    int x = (i * 3) % game.Width, y = (i * 5) % game.Height;
                    if (!game.IsDug(x, y))
                    {
                        TapBed(p, r, x, y);
                        Run(app, p, 0.08f);
                    }
                }

                Run(app, p, 1.2f);
                Expect(game.Shapes[2].Found, "a shape found");
            });

            // The last garden's last bed dug by a tap, run on to <at> seconds after its shape landed in Find:.
            SprigGardenRegions LastChest(DesignApp app, SkiaPainter p, float at)
            {
                SprigGardenSession s = app.Garden;
                bool seen = p.Slots.Contains("ui.minigame.chest_opening");
                ToLastFind(app, p, 1);
                SprigGardenRegions r = Page(p, s.Game);
                Expect(!s.Chest.Runs(app.Now) && p.Slots.Contains("ui.minigame.chest_opening") == seen && p.Slots.Contains("ui.minigame.chest_opening.chest"), "the sprout chest shut on the bar until the last shape lands");
                (int x, int y) = s.Game.Shapes.SelectMany(q => q.Cells).First(c => !s.Game.IsDug(c.X, c.Y));
                TapBed(p, r, x, y);
                Run(app, p, 0f);
                Run(app, p, s.ClearedAt - app.Now + at);
                Expect(s.Chest.Runs(app.Now) && !Shows(p, PlaytestText.T("minigame.slingshot.again")), "the chest instead of a card with its button");
                return r;
            }

            ChestOpeningLayout Show(SkiaPainter p, SprigGardenRegions r) =>
                ChestOpening.Layout(new Box(0f, 0f, p.Width, p.Height), ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), ProgressBarLook.Parts(r.Bar).Final, r.Find, p.U(1f));

            yield return new Fixture(515, "garden-chest-leap", "The last garden done (the owner's word of 2026-12-23, \"a proper opening animation of the chest at the end\"): the beds and the shovel have dropped off the page, the chest leaping off the bar down to the lawn with glints behind it, the Find: panel about to turn over; nothing but the info and close buttons takes a tap", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SprigGardenRegions r = LastChest(app, p, 0.12f);
                SprigGardenSession s = app.Garden;
                int shovels = s.Game.Shovels;
                Expect(shovels == 0 || shovels == SprigGardenGame.StartShovels, "the shovels all used but the start's (" + shovels + ")");
                Tap(p, r.Shovel);
                Run(app, p, 0.02f);
                Tap(p, r.Bar);
                Run(app, p, 0.02f);
                Tap(p, SprigGardenLook.Cell(r, 0, 0));
                Run(app, p, 0.02f);
                Expect(s.Game.Shovels == shovels && !app.IsOpen(Overlay.MiniGameStages) && s.Chest.TappedAt < 0f, "no shovel, no stages popup, no bed and no opening yet");
                Run(app, p, s.ClearedAt + 0.74f - app.Now);
                Expect(p.Slots.Contains("ui.minigame.chest_opening") && p.DrawnSprites.Contains(ChestOpeningView.Sprout) == p.HasSprite(ChestOpeningView.Sprout), "the owner's chest in the air when the build carries it");
                Expect(Shows(p, PlaytestText.T("minigame.garden.find")), "Find: not turned over yet");
            });

            yield return new Fixture(516, "garden-chest-waits", "The chest landed in turned earth, \"All gardens done!\" on the sign the Find: panel turned into, \"Tap to open\" under it, as long as it takes; the (i) and the close work", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SprigGardenRegions r = LastChest(app, p, ChestOpening.WordsAt - 0.1f);
                SprigGardenSession s = app.Garden;
                Box anywhere = Box.FromCenter(p.Width * 0.2f, p.Height * 0.45f, 4f, 4f);
                Tap(p, anywhere);
                Run(app, p, 0.05f);
                Expect(s.Chest.TappedAt < 0f, "a tap before the words are due is ignored");
                Run(app, p, 1f);
                Tap(p, r.Info);
                Run(app, p, 1.6f);
                Expect(app.IsOpen(Overlay.Explainer) && s.Chest.TappedAt < 0f, "the (i) opens the explainer, not the chest");
                Expect(app.Back() && !app.IsOpen(Overlay.Explainer), "and back");
                Run(app, p, 1.3f);
                Expect(Shows(p, PlaytestText.T("minigame.tap_open")) && Shows(p, PlaytestText.T("minigame.garden.all_done")), "Tap to open under the chest, the title on the sign");
                Expect(!Shows(p, PlaytestText.T("minigame.garden.find")), "the panel turned over");
                ChestOpeningLayout l = Show(p, r);
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(l.Sign.Within(safe) && l.Button.Within(safe) && l.TapY < safe.Bottom, "all in the safe area");
            });

            yield return new Fixture(517, "garden-chest-opens", "A tap anywhere: after one crouch the lid is thrown open on its hinge, coins and crystals fly up out of the light, the coin reward rising as it turns", (p, data) =>
            {
                DesignApp app = Open(p, data);
                LastChest(app, p, ChestOpening.ReadyAt + 0.6f);
                SprigGardenSession s = app.Garden;
                Tap(p, Box.FromCenter(p.Width * 0.2f, p.Height * 0.45f, 4f, 4f));
                Run(app, p, 0.02f);
                Expect(s.Chest.TappedAt >= 0f, "a tap anywhere opens it");
                float tapped = s.Chest.TappedAt;
                Tap(p, Box.FromCenter(p.Width * 0.8f, p.Height * 0.45f, 4f, 4f));
                Run(app, p, tapped + ChestOpening.OpenAt + 0.3f - app.Now);
                Expect(s.Chest.TappedAt == tapped, "a second tap changes nothing");
                Expect(p.Slots.Contains("ui.minigame.chest_opening.treasure") && p.Slots.Contains("ui.minigame.chest_opening.reward"), "the treasure and the reward on their way");
                Expect(!Shows(p, PlaytestText.T("minigame.tap_open")), "the words gone");
            });

            yield return new Fixture(518, "garden-chest-open", "The chest open on the lawn, a little treasure on the grass at its sides, the coins' reward over it, the open chest with its check back on the bar, \"Play again\" (tapped here first into a fresh first garden, then all of it once more)", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SprigGardenSession s = app.Garden;
                int coins = app.Meta.Economy.Petals;
                for (int round = 0; round < 2; round++)
                {
                    LastChest(app, p, ChestOpening.ReadyAt + 0.3f);
                    Tap(p, Box.FromCenter(p.Width * 0.5f, p.Height * 0.6f, 4f, 4f));
                    Run(app, p, ChestOpening.DoneAt + 0.9f);
                    Expect(Shows(p, PlaytestText.T("minigame.slingshot.again")) && Shows(p, PlaytestText.F("minigame.reward.coins", GardenStages.All[GardenStages.All.Count - 1].Reward.Amount)), "the coins' count and Play again");
                    Expect(app.Meta.Economy.Petals == coins, "shown, not credited");
                    if (round == 0)
                    {
                        Tap(p, p.Hits.Last(h => h.Box.Width > p.U(200f)).Box);
                        Run(app, p, 0.3f);
                        Expect(s.Game.Stage == 0 && s.Game.Digs.Count == 0 && s.ClearedAt < 0f && s.Chest.TappedAt < 0f && Shows(p, PlaytestText.T("minigame.garden.find")), "Play again: a fresh first garden");
                    }
                }
            });

            yield return new Fixture(519, "garden-chest-return", "The page left while the chest opened and opened again later: it stands as the clock says, open with its rewards and \"Play again\", nothing played again and nothing credited; here the chest gives five rewards of every kind (the owner's word of 2026-12-23: any reward, any number of them), a long count shrunk to its room", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SprigGardenSession s = app.Garden;
                int coins = app.Meta.Economy.Petals;
                s.Checkpoints = LastGives(GardenStages.Rewards(GardenStages.All), ChestOpening.MaxRewards);
                SprigGardenRegions r = LastChest(app, p, ChestOpening.ReadyAt + 0.3f);
                Expect(app.Back() && app.Overlays.Count == 0, "left while it waits");
                Run(app, p, 2f);
                app.OpenGarden();
                Run(app, p, 0.4f);
                Expect(Shows(p, PlaytestText.T("minigame.tap_open")), "back: it still waits");
                Tap(p, Box.FromCenter(p.Width * 0.5f, p.Height * 0.6f, 4f, 4f));
                Run(app, p, 0.5f);
                Expect(s.Chest.TappedAt >= 0f && app.Back() && app.Overlays.Count == 0, "left as it opens");
                float left = app.Now;
                Run(app, p, 6f);
                Expect(!s.Chest.Sound(app.Now, out _), "no sound of what was missed");
                app.OpenGarden();
                Run(app, p, 0.4f);
                Expect(app.Now > left + 6f && Shows(p, PlaytestText.T("minigame.slingshot.again")) && app.Meta.Economy.Petals == coins, "back: open, Play again, nothing credited");
                var counts = new List<Box>();
                foreach (SlingshotStage gift in s.Checkpoints.Chest.Reward.Contents)
                {
                    string text = SlingshotPhysicsScreen.CountText(gift.Reward, gift.Amount);
                    Expect(Shows(p, text), "the count " + text);
                    counts.Add(p.Texts.Last(t => t.Text == text).Box);
                }

                Expect(counts.All(a => a.Within(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets)) && counts.All(b => a.Equals(b) || a.Right < b.Left || b.Right < a.Left)), "every count clear of the others, on the screen");
                Expect(counts.All(a => a.Top > Show(p, r).Sign.Bottom), "under the sign");
            });

            yield return new Fixture(485, "garden-explainer", "Sprig's Garden's explainer: the bar and Find: lit with their caption, the shovel lit with its, Tap to continue", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SprigGardenRegions r = Page(p, app.Garden.Game);
                Tap(p, r.Info);
                Run(app, p, 3.2f);
                Expect(app.IsOpen(Overlay.Explainer), "the (i) opens the explainer");
                Expect(Shows(p, PlaytestText.T("explainer.tap")), "every item shown, Tap to continue");
            });
        }
    }
}
