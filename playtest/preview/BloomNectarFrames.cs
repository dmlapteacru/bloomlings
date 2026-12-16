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
    /// Bloom's Nectar (the owner's mockup and pictures of 2026-12-16; frames 490–496): Home's nectar bubble opening the page,
    /// the first recipe, a recipe mid-guess (the latest mix turning over, the row being filled), no drop left, a recipe brewed
    /// with its card, the page's explainer, and the last recipe of five places with six ingredients.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> BloomNectar(ContentSet content)
        {
            DesignApp App(string data)
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
                CloseAll(app);
                return app;
            }

            ReferenceHomeRegions Regions(SkiaPainter p) => ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));

            BloomNectarRegions Page(SkiaPainter p, BloomNectarGame game) => BloomNectarScreen.Regions(p, game);

            DesignApp Open(SkiaPainter p, string data)
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Tap(p, HomeScreen.BubbleBox(Regions(p), app, "minigame:nectar"));
                Run(app, p, 0.3f);
                Expect(app.IsOpen(Overlay.MiniGameNectar), "the nectar's bubble opens Bloom's Nectar");
                return app;
            }

            // Taps the tray's tile of <kind> (or the take-back tile).
            void Put(SkiaPainter p, BloomNectarRegions r, BloomNectarGame game, NectarIngredient kind)
            {
                int i = game.Kinds.ToList().IndexOf(kind);
                Expect(i >= 0, "the ingredient on the tray");
                Tap(p, r.TrayHits[i + 1]);
            }

            void Row(DesignApp app, SkiaPainter p, BloomNectarRegions r, IEnumerable<NectarIngredient> row, float step = 0.08f)
            {
                foreach (NectarIngredient kind in row)
                {
                    Put(p, r, app.Nectar.Game, kind);
                    Run(app, p, step);
                }
            }

            // Moves the session to recipe <stage> (each one before it guessed at once) and lets its bar settle.
            void ToStage(DesignApp app, SkiaPainter p, int stage)
            {
                BloomNectarSession s = app.Nectar;
                while (s.Game.Stage < stage)
                {
                    s.Game.AddDrops(1);
                    foreach (NectarIngredient kind in s.Game.SecretRecipe)
                    {
                        s.Game.Put(kind);
                    }

                    s.Game.Mix();
                    s.Sync(app.Now);
                    s.Next(app.Now);
                }

                Run(app, p, 1.4f);
            }

            // A row the marks would light partly: the recipe turned by one place.
            NectarIngredient[] Turned(BloomNectarGame game) => game.SecretRecipe.Skip(1).Concat(game.SecretRecipe.Take(1)).ToArray();

            yield return new Fixture(490, "nectar-home", "Home with Bloom's Nectar's bubble (the owner's bottle of nectar) under the garden's, opening the nectar", (p, data) =>
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Expect(Shows(p, PlaytestText.T("minigame.nectar.bubble")), "the nectar's bubble");
                Expect(HomeScreen.Bubbles(app, HomeScreen.Look(app)).Count(b => b.Key == "minigame:nectar") == 1, "one nectar bubble");
                string picture = PainterBase.DecorPrefix + OwnerPictures.NectarBubble;
                Expect(p.DrawnSprites.Contains(picture) == p.HasSprite(picture), "the owner's bottle when the build carries it");
                Tap(p, HomeScreen.BubbleBox(Regions(p), app, "minigame:nectar"));
                Run(app, p, 0.3f);
                Expect(app.IsOpen(Overlay.MiniGameNectar), "the bubble opens the nectar");
                Expect(app.Back() && app.Overlays.Count == 0, "back to Home");
                RunTo(app, p, 1.5f);
            });

            yield return new Fixture(491, "nectar-page", "Bloom's Nectar: the header (info, the owner's logo, close), the bar with each recipe's reward and the chest, the time left, the jar on the owner's frame, Guess the nectar recipe!, the first recipe's three places, the tray of four ingredients, Mix and two drops", (p, data) =>
            {
                DesignApp app = Open(p, data);
                BloomNectarGame game = app.Nectar.Game;
                BloomNectarRegions r = Page(p, game);
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(new[] { r.Info, r.Close, r.Logo, r.Bar, r.Timer, r.Jar, r.Frame, r.Tray, r.Mix, r.Drops }.All(b => b.Within(safe)), "everything in the safe area");
                Expect(r.Info.Right < r.Logo.Left && r.Logo.Right < r.Close.Left, "info, the logo, close");
                Expect(r.Bar.Top >= r.Logo.Bottom - 1f && r.Timer.Top >= r.Bar.Bottom && r.Jar.Top >= r.Timer.Bottom && r.Frame.Top < r.Jar.Bottom && r.Tray.Top >= r.Frame.Bottom && r.Mix.Top >= r.Tray.Bottom, "the rows in the mockup's order, the jar on the frame");
                foreach (string picture in new[] { BloomNectarScreen.Logo, BloomNectarScreen.Background, BloomNectarScreen.Jar, BloomNectarScreen.Frame, BloomNectarScreen.Tray })
                {
                    Expect(p.DrawnSprites.Contains(picture) == p.HasSprite(picture), "the owner's " + picture + " when the build carries it");
                }

                Expect(Shows(p, PlaytestText.T("minigame.nectar.guess")) && Shows(p, PlaytestText.T("minigame.nectar.mix")), "Guess the nectar recipe! and Mix!");
                Expect(Shows(p, PlaytestText.F("minigame.nectar.count", BloomNectarGame.StartDrops)), "the drops' count");
                Expect(Shows(p, SlingshotPhysicsScreen.CountText(app.Nectar.Checkpoints.All[0].Reward)), "the first checkpoint's count on its icon");
                Expect(game.Stage == 0 && game.Slots == 3 && r.Columns == 3 && r.TrayTiles.Count == 5, "the first recipe: three places, four ingredients and the take-back tile");
                Expect(r.Rows >= BloomNectarLook.LeastRows, "at least five rows shown");
                Expect(app.Back() && app.Overlays.Count == 0, "the system back closes it");
            });

            yield return new Fixture(492, "nectar-guessing", "The mockup's recipe (four places of hibiscus, blueberries, lemon, honeycomb and mint, the third) mid-guess: two mixes with their marks, the latest turning over, the row being filled under them, a tray ingredient faded where a mix showed it not in the recipe", (p, data) =>
            {
                DesignApp app = Open(p, data);
                ToStage(app, p, 2);
                BloomNectarSession s = app.Nectar;
                BloomNectarGame game = s.Game;
                BloomNectarRegions r = Page(p, game);
                Expect(game.Slots == 4 && game.Kinds.Count == 5, "four places of five ingredients");
                game.AddDrops(10);
                NectarIngredient missing = game.Kinds.First(k => !game.SecretRecipe.Contains(k));
                Row(app, p, r, Enumerable.Repeat(missing, 1).Concat(game.SecretRecipe.Skip(1)));
                Tap(p, r.Mix);
                Run(app, p, BloomNectarLook.RevealSeconds(game.Slots) + 0.3f);
                Expect(game.Guesses.Count == 1 && game.Known(missing) == NectarMark.Absent, "a mix, one ingredient known not in it");
                Row(app, p, r, Turned(game));
                Tap(p, r.Mix);
                Run(app, p, 0.4f);
                Row(app, p, r, game.SecretRecipe.Take(2));
                Tap(p, r.TrayHits[0]);
                Run(app, p, 0.1f);
                Expect(game.Filled == 1, "the take-back tile took the last one back");
                Put(p, r, game, game.SecretRecipe[1]);
                Run(app, p, 0.06f);
                Expect(game.Guesses.Count == 2 && game.Filled == 2 && !game.Solved, "two mixes and a row half filled");
                Expect(p.Slots.Contains("ui.minigame.nectar.place") && p.Slots.Contains("ui.minigame.nectar.undo"), "the places and the take-back tile");
            });

            yield return new Fixture(493, "nectar-no-drops", "No drop left: Mix shakes the drops and the page says so; a tap on the drops gets more (the prototype's test); a row not full says to fill it", (p, data) =>
            {
                DesignApp app = Open(p, data);
                BloomNectarSession s = app.Nectar;
                BloomNectarGame game = s.Game;
                BloomNectarRegions r = Page(p, game);
                Row(app, p, r, game.SecretRecipe.Take(1));
                Tap(p, r.Mix);
                Run(app, p, 0.2f);
                Expect(game.Guesses.Count == 0 && s.FillAt >= 0f && Shows(p, PlaytestText.T("minigame.nectar.fill")), "a row not full: no mix, the page says to fill it");
                while (game.Drops > 0)
                {
                    while (!game.RowFull)
                    {
                        Put(p, r, game, Turned(game)[game.Filled]);
                        Run(app, p, 0.05f);
                    }

                    Tap(p, r.Mix);
                    Run(app, p, BloomNectarLook.RevealSeconds(game.Slots) + 0.1f);
                }

                Row(app, p, r, game.SecretRecipe);
                Tap(p, r.Mix);
                Run(app, p, 0.12f);
                Expect(!game.Solved && game.Drops == 0 && s.EmptyAt >= 0f && Shows(p, PlaytestText.T("minigame.nectar.empty")), "no drop, no mix: the drops shake, the page says so");
                Tap(p, r.Drops);
                Run(app, p, 0.1f);
                Expect(game.Drops == BloomNectarGame.TestDrops, "a tap on the empty drops gets more (the prototype's test)");
                Tap(p, r.Drops);
                Run(app, p, 0.1f);
                Expect(game.Drops == BloomNectarGame.TestDrops, "and only while none is left");

                // Spent again, the frame ends on the shake and the message.
                while (game.Drops > 0)
                {
                    game.Undo();
                    game.Undo();
                    game.Undo();
                    foreach (NectarIngredient kind in Turned(game))
                    {
                        game.Put(kind);
                    }

                    game.Mix();
                }

                Row(app, p, r, game.SecretRecipe);
                Run(app, p, 0.5f);
                Tap(p, r.Mix);
                Run(app, p, 0.15f);
            });

            yield return new Fixture(494, "nectar-brewed", "A recipe brewed: the last mix all green, the jar hopping and sparkling, the bar's checkpoint reached, the card with its reward and Next recipe", (p, data) =>
            {
                DesignApp app = Open(p, data);
                BloomNectarSession s = app.Nectar;
                BloomNectarGame game = s.Game;
                BloomNectarRegions r = Page(p, game);
                Row(app, p, r, Turned(game));
                Tap(p, r.Mix);
                Run(app, p, BloomNectarLook.RevealSeconds(game.Slots) + 0.2f);
                Row(app, p, r, game.SecretRecipe);
                Tap(p, r.Mix);
                Run(app, p, BloomNectarLook.RevealSeconds(game.Slots) + BloomNectarLook.BrewedDelay + 0.6f);
                Expect(game.Solved && s.SolvedAt >= 0f, "the recipe guessed");
                Expect(Shows(p, PlaytestText.T("minigame.nectar.cleared")) && Shows(p, PlaytestText.T("minigame.nectar.next")), "the card and Next recipe");
                Expect(Shows(p, SlingshotScreen.RewardText(s.Checkpoints.All[0].Reward)), "its reward");
                Tap(p, p.Hits.Last(h => h.Box.Width > p.U(200f)).Box);
                Run(app, p, 0.3f);
                Expect(game.Stage == 1 && !game.Solved && game.Guesses.Count == 0, "Next recipe: the second one");
                Run(app, p, 1.2f);
                s.Game.AddDrops(2);
                foreach (NectarIngredient kind in s.Game.SecretRecipe)
                {
                    s.Game.Put(kind);
                }

                s.Game.Mix();
                Run(app, p, BloomNectarLook.RevealSeconds(s.Game.Slots) + 0.5f);
                Expect(s.Game.Solved, "the second guessed at once");
                Run(app, p, BloomNectarLook.BrewedDelay + 0.6f);
                Expect(Shows(p, PlaytestText.T("minigame.nectar.cleared")), "its card over the page");
            });

            yield return new Fixture(495, "nectar-explainer", "Bloom's Nectar's explainer: the bar and the jar lit with their caption, the marks' three colours, the tray and Mix lit with theirs, Tap to continue", (p, data) =>
            {
                DesignApp app = Open(p, data);
                BloomNectarRegions r = Page(p, app.Nectar.Game);
                Tap(p, r.Info);
                Run(app, p, 3.2f);
                Expect(app.IsOpen(Overlay.Explainer), "the (i) opens the explainer");
                Expect(Shows(p, PlaytestText.T("explainer.tap")), "every item shown, Tap to continue");
            });

            yield return new Fixture(496, "nectar-last", "The last recipe (five places of six ingredients, the chest's) after four mixes, every row its marks, the row being filled: the places the first recipe's size, the grid five wide", (p, data) =>
            {
                DesignApp app = Open(p, data);
                BloomNectarRegions first = Page(p, app.Nectar.Game);
                ToStage(app, p, NectarRecipes.All.Count - 1);
                BloomNectarSession s = app.Nectar;
                BloomNectarGame game = s.Game;
                BloomNectarRegions r = Page(p, game);
                Expect(game.Slots == 5 && game.Kinds.Count == 6 && r.TrayTiles.Count == 7, "the last recipe: five places, six ingredients");
                Expect(Math.Abs(r.CellWidth - first.CellWidth) < 0.01f && Math.Abs(r.CellHeight - first.CellHeight) < 0.01f, "a place the first recipe's size");
                game.AddDrops(10);
                NectarIngredient[] secret = game.SecretRecipe.ToArray();
                NectarIngredient[][] rows =
                {
                    game.Kinds.Take(5).ToArray(),
                    game.Kinds.Skip(1).Take(5).ToArray(),
                    Turned(game),
                    new[] { secret[0], secret[1], secret[3], secret[2], secret[4] },
                };
                foreach (NectarIngredient[] row in rows)
                {
                    Row(app, p, r, row, 0.04f);
                    Tap(p, r.Mix);
                    Run(app, p, 0.25f);
                }

                Run(app, p, BloomNectarLook.RevealSeconds(game.Slots));
                Row(app, p, r, secret.Take(3));
                Run(app, p, 0.4f);
                Expect(!game.Solved && game.Guesses.Count == 4 && game.Filled == 3, "four mixes, three put");
            });
        }
    }
}
