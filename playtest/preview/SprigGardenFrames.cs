using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Sprig's Garden (the owner's mockup and pictures of 2026-12-15; frames 470–475): Home's garden bubble opening the page,
    /// the first garden fresh, the mockup's garden (7 × 6, four shapes) mid-dig with a shape found and a radar's marks, a bomb
    /// going off, a garden done with its card, and the page's explainer.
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
                SprigGardenLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f), game.Width, game.Height);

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

            // Moves the session to garden <stage> (each one before it dug out) and lets its bar settle.
            void ToStage(DesignApp app, SkiaPainter p, int stage)
            {
                SprigGardenSession s = app.Garden;
                while (s.Game.Stage < stage)
                {
                    s.Game.AddShovels(60);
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

            yield return new Fixture(470, "garden-home", "Home with Sprig's Garden's bubble (the owner's garden bed) under the slingshot's, opening the garden", (p, data) =>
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

            yield return new Fixture(471, "garden-page", "Sprig's Garden: the header (info, the owner's logo, close), the bar with each garden's reward and the chest, the time left, Find: with the first garden's two shapes, the owner's frame and soil tiles, the shovel, the bomb and the radar", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SprigGardenGame game = app.Garden.Game;
                SprigGardenRegions r = Page(p, game);
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(new[] { r.Info, r.Close, r.Logo, r.Bar, r.Timer, r.Find, r.Board }.Concat(r.Tools).All(b => b.Within(safe)), "everything in the safe area");
                Expect(r.Info.Right < r.Logo.Left && r.Logo.Right < r.Close.Left, "info, the logo, close");
                Expect(r.Bar.Top >= r.Logo.Bottom - 1f && r.Timer.Top >= r.Bar.Bottom && r.Find.Top >= r.Timer.Bottom && r.Board.Top >= r.Find.Bottom && r.Tools[0].Top >= r.Board.Bottom, "the rows in the mockup's order");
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

            yield return new Fixture(472, "garden-digging", "The mockup's garden (7 × 6, four shapes) mid-dig: plain soil and gems dug, the L found and checked on Find:, a radar's marks, a bed lifting off with crumbs", (p, data) =>
            {
                DesignApp app = Open(p, data);
                ToStage(app, p, 2);
                SprigGardenSession s = app.Garden;
                SprigGardenGame game = s.Game;
                SprigGardenRegions r = Page(p, game);
                Expect(game.Width == 7 && game.Height == 6 && game.Shapes.Count == 4, "the mockup's 7 × 6 with four shapes");
                game.AddShovels(20);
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
                Run(app, p, 0.5f);

                // The radar on a bed next to the third shape.
                Tap(p, r.Tools[2]);
                Run(app, p, 0.1f);
                Expect(s.Armed == GardenToolKind.Radar, "the radar in hand");
                (int rx, int ry) = game.Shapes[2].Cells[1];
                TapBed(p, r, rx, ry);
                Run(app, p, 1.0f);
                Expect(game.Scans.Count == 1 && s.Armed == GardenToolKind.Shovel, "one scan, back to the shovel");
                Expect(found.Found && game.FoundOrder.Count == 1, "the first shape found");
                Expect(p.Slots.Contains("ui.minigame.garden.radar") && p.Slots.Contains("ui.minigame.garden.gem"), "the radar's marks and the gems");

                // One more bed caught mid-lift.
                for (int y = game.Height - 1; y >= 0; y--)
                {
                    int x = game.Width - 1;
                    if (!game.IsDug(x, y) && game.ShapeAt(x, y) < 0 && !game.IsScanned(x, y))
                    {
                        TapBed(p, r, x, y);
                        break;
                    }
                }

                Run(app, p, 0.12f);
            });

            yield return new Fixture(473, "garden-bomb", "A bomb going off on the mockup's garden: the bomb in hand, its flash and ring over the 3 × 3 it digs, the beds lifting one ring after another", (p, data) =>
            {
                DesignApp app = Open(p, data);
                ToStage(app, p, 2);
                SprigGardenSession s = app.Garden;
                SprigGardenGame game = s.Game;
                SprigGardenRegions r = Page(p, game);
                int bombs = game.Bombs;
                Tap(p, r.Tools[1]);
                Run(app, p, 0.1f);
                Expect(s.Armed == GardenToolKind.Bomb, "the bomb in hand");
                int shovels = game.Shovels;
                TapBed(p, r, 3, 2);
                Run(app, p, 0.16f);
                Expect(game.Bombs == bombs - 1 && game.Shovels == shovels && game.Digs.Count == 9, "a bomb digs the 3 × 3 for no shovel");
                Expect(s.Armed == GardenToolKind.Shovel, "back to the shovel");
                Expect(p.Slots.Contains("ui.minigame.garden.bomb"), "the bomb's flash");
            });

            yield return new Fixture(474, "garden-cleared", "A garden done: every shape found and checked on Find:, the bar's checkpoint reached, the card with its reward and Next garden", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SprigGardenSession s = app.Garden;
                SprigGardenGame game = s.Game;
                SprigGardenRegions r = Page(p, game);
                game.AddShovels(30);
                foreach (GardenShape shape in game.Shapes)
                {
                    foreach ((int x, int y) in shape.Cells)
                    {
                        TapBed(p, r, x, y);
                        Run(app, p, 0.06f);
                    }
                }

                Run(app, p, SprigGardenLook.ClearedDelay + 1f);
                Expect(game.StageCleared, "every shape found");
                Expect(Shows(p, PlaytestText.T("minigame.garden.cleared")) && Shows(p, PlaytestText.T("minigame.garden.next")), "the card and Next garden");
                Expect(Shows(p, SlingshotScreen.RewardText(s.Checkpoints.All[0].Reward)), "its reward");
                Tap(p, p.Hits.Last(h => h.Box.Width > p.U(200f)).Box);
                Run(app, p, 0.3f);
                Expect(game.Stage == 1 && !game.StageCleared && game.Digs.Count == 0, "Next garden: the second one");
                Run(app, p, 1.2f);
                for (int i = 0; i < 2; i++)
                {
                    s.Game.AddShovels(30);
                    foreach (GardenShape shape in s.Game.Shapes)
                    {
                        foreach ((int x, int y) in shape.Cells)
                        {
                            s.Game.Dig(x, y);
                        }
                    }

                    if (i == 0)
                    {
                        s.Next(app.Now);
                        Run(app, p, 0.2f);
                    }
                }

                Run(app, p, SprigGardenLook.ClearedDelay + 0.8f);
                Expect(Shows(p, PlaytestText.T("minigame.garden.cleared")), "the third garden done, its card over the page");
            });

            yield return new Fixture(475, "garden-explainer", "Sprig's Garden's explainer: the bar and Find: lit with their caption, the shovel lit with its, the bomb and the radar lit with theirs, Tap to continue", (p, data) =>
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
