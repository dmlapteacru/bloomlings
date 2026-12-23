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
    /// Sprig's Garden (the owner's mockup and pictures of 2026-12-15; frames 480–488): Home's garden bubble opening the page,
    /// the first garden fresh, the mockup's garden (7 × 6, four shapes) mid-dig with a shape found, no shovel left, a garden
    /// done with its card, a found shape flying into Find:, the beds dug with the trowel, each at its own moment, and the page's
    /// explainer.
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

            yield return new Fixture(484, "garden-cleared", "A garden done: every shape found and checked on Find:, the bar's checkpoint reached, the card with its reward and Next garden", (p, data) =>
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

                Run(app, p, SprigGardenLook.LandedAfter() + SprigGardenLook.ClearedDelay + 0.8f);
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

                Run(app, p, SprigGardenLook.LandedAfter() + SprigGardenLook.ClearedDelay + 0.8f);
                Expect(Shows(p, PlaytestText.T("minigame.garden.cleared")), "the third garden done, its card over the page");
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
