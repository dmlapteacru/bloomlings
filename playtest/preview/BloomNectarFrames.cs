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
    /// Bloom's Nectar (the owner's mockup and pictures of 2026-12-16; frames 490–496): Home's nectar bubble opening the page,
    /// the first recipe, a recipe mid-guess (the latest mix turning over, the row being filled), no drop left, a recipe brewed
    /// with its reward flying out of the jar, the page's explainer, and the last recipe of five places with six ingredients; and the
    /// passage between two recipes (the owner's word of 2026-12-23; 498, 499 and 527–529): the stream and the flood rising, the sign
    /// read, several rewards, the nectar running out over the next recipe, and the chest before the last one.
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

            // Guesses the recipe on (one mix not right before it) and runs the page <t> seconds into the passage after it.
            void Guess(DesignApp app, SkiaPainter p, float t)
            {
                Run(app, p, 0.1f);
                MixAt(app, Turned(app.Nectar.Game));
                Run(app, p, BloomNectarLook.RevealSeconds(app.Nectar.Game.Slots) + 0.2f);
                MixAt(app, app.Nectar.Game.SecretRecipe);
                ToPassage(app, p, t);
            }

            // Home, the page closed, for <seconds> (a tenth of a second a frame: the app's longest step).
            void Away(DesignApp app, SkiaPainter p, float seconds)
            {
                for (float left = seconds; left > 0f; left -= 0.1f)
                {
                    Step(app, p, 0.1f);
                }
            }

            // A bar's popup would hide the passage: none opens on a tap there.
            void NoStages(DesignApp app, SkiaPainter p, string when)
            {
                Tap(p, Page(p, app.Nectar.Game).Bar);
                Step(app, p, 0.002f);
                Expect(!app.IsOpen(Overlay.MiniGameStages), "a tap on the bar opens no stages " + when);
            }

            yield return new Fixture(494, "nectar-brewed", "A recipe brewed: the last mix all green, the coins it gave come off the first checkpoint on the bar as a copy, grown a little and hanging there with their count (the owner's word of 2026-12-23 from the phone); no card between recipes (the owner's word of 2026-12-23)", (p, data) =>
            {
                DesignApp app = Open(p, data);
                BloomNectarSession s = app.Nectar;

                // The last recipe has no passage after it: the game stays there, the chest's opening comes (frame 497).
                int last = NectarRecipes.All.Count - 1;
                ToStage(app, p, last);
                MixAt(app, s.Game.SecretRecipe);
                Run(app, p, BloomNectarLook.RevealSeconds(s.Game.Slots) + BloomNectarLook.BrewedDelay + 0.6f);
                Expect(s.Game.Solved && s.Game.Stage == last && s.PassageFrom != last && s.Passage(app.Now) < 0f, "no passage after the last recipe");
                Expect(s.Chest.Runs(app.Now), "the chest in its place");
                s.Restart(app.Now);
                Run(app, p, 1f);

                BloomNectarRegions r = Page(p, s.Game);
                s.Game.AddDrops(2);
                Row(app, p, r, Turned(s.Game));
                Tap(p, r.Mix);
                Run(app, p, BloomNectarLook.RevealSeconds(s.Game.Slots) + 0.2f);
                Row(app, p, r, s.Game.SecretRecipe);
                Tap(p, r.Mix);
                Run(app, p, 0.1f);
                Expect(s.Game.Solved && s.PassageAt > app.Now, "the recipe guessed, its places still turning over");
                NoStages(app, p, "while they do");
                Tap(p, r.Info);
                Step(app, p, 0.002f);
                Expect(!app.IsOpen(Overlay.Explainer), "nor does the (i) open the explainer over the passage that is due");
                p.Slots.Clear();
                RunUntil(app, p, s.PassageAt + 0.1f);
                string count = SlingshotPhysicsScreen.CountText(s.Checkpoints.All[0].Reward);
                Expect(!p.Slots.Contains("ui.minigame.stage_reward") && p.Texts.Count(t => t.Text == count) == 1, "the fill running, the count on the bar");
                RunUntil(app, p, s.PassageAt + StageReward.UpAt(1) - 0.1f);
                Expect(p.Slots.Contains("ui.minigame.stage_reward") && !p.Slots.Contains("ui.minigame.reward") && s.Passage(app.Now) == 0f, "the reward over the bar, no card, nothing of the passage yet");
                Expect(p.Texts.Count(t => t.Text == count) == 1, "its count beside it, the bar's own gone");
                NoStages(app, p, "meanwhile");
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

            yield return new Fixture(498, "nectar-passage-pour", "The passage between two recipes (the owner's word of 2026-12-23, the nectar flood): the first checkpoint with its check, the jar tipped over beside its place and throwing its nectar out over the board in a wide uneven sheet, tongues and drops at its front; \"Stage 1/6\" until the sign stands", (p, data) =>
            {
                DesignApp app = Open(p, data);
                BloomNectarSession s = app.Nectar;
                Guess(app, p, 0.02f);
                p.Slots.Clear();
                ToPassage(app, p, NectarMoments.Tips);
                Expect(!Shows(p, SlingshotPhysicsScreen.CountText(s.Checkpoints.All[0].Reward)), "gone: neither its count nor the bar's is there");
                Expect(p.Slots.Contains("ui.check.round") && !p.Slots.Contains("ui.minigame.nectar.passage.pour"), "its check first, the nectar still in the jar");
                ToPassage(app, p, s.Moments.Spill + 0.24f);
                Expect(p.Slots.Contains("ui.minigame.nectar.passage.pour") && !p.Slots.Contains("ui.minigame.nectar.passage.sign"), "the nectar in the air, no sign yet");
                Expect(!Shows(p, SlingshotPhysicsScreen.StageText(1, s.Checkpoints.Count)) && s.Game.Stage == 0, "the plaque not turned yet, over the first recipe still");
            });

            yield return new Fixture(499, "nectar-passage-sign", "The sign floating in the nectar, read: \"Recipe 2\" on its berry ribbon, \"Next reward\" with Shuffle ×1, the next recipe's raspberry, honeycomb, daisy and lavender about its rim, the solved row adrift under it; \"Stage 2/6\" over the bar", (p, data) =>
            {
                DesignApp app = Open(p, data);
                BloomNectarSession s = app.Nectar;
                Guess(app, p, 1.30f);
                p.Slots.Clear();
                ToPassage(app, p, s.Moments.SignUp + 0.45f);
                Expect(Shows(p, PlaytestText.F("minigame.nectar.recipe", 2)) && Shows(p, PlaytestText.T("minigame.next_reward")) && Shows(p, SlingshotPhysicsScreen.StageText(1, s.Checkpoints.Count)), "the next recipe's number, Next reward, the plaque turned over");
                Expect(p.Texts.Count(t => t.Text == SlingshotPhysicsScreen.CountText(s.Checkpoints.All[1].Reward)) == 2, "its count on the sign and on the bar");
                Expect(s.Game.Stage == 1 && !p.Slots.Contains("ui.minigame.nectar.tray") && !p.Slots.Contains("ui.minigame.nectar.place"), "the second recipe under the nectar, not drawn");
                foreach ((string picture, (int, int) size) in new[] { (BloomNectarScreen.PassageBody, (BloomNectarPassageSheet.BodyWidth, BloomNectarPassageSheet.BodyHeight)), (BloomNectarScreen.PassageSign, (BloomNectarPassageSheet.SignWidth, BloomNectarPassageSheet.SignHeight)), (BloomNectarScreen.PassageSheet, (BloomNectarPassageSheet.Width, BloomNectarPassageSheet.Height)) })
                {
                    Expect(p.HasSprite(picture) && p.SpriteSize(picture) == size, picture + " in the build, its own size");
                }
            });

            yield return new Fixture(527, "nectar-passage-rewards", "The passage's sign with several rewards (the owner's word of 2026-12-23: rewards, how many a stage gives and the stages can be changed freely), a made-up list: 1000 coins, Shuffle ×10, a Coin Rush of 120 minutes, a chest and Return ×1 in two rows", (p, data) =>
            {
                DesignApp app = Open(p, data);
                BloomNectarSession s = app.Nectar;
                ToStage(app, p, 3);
                string[] words = MadeUp.Where(r => r.Reward != SlingshotRewardKind.Chest).Select(r => SlingshotPhysicsScreen.CountText(r)).ToArray();
                s.Checkpoints = MadeUpRewards(_ => 5);
                Guess(app, p, 0f);
                RunUntil(app, p, s.PassageAt + StageReward.UpAt(5) - 0.05f);
                Expect(words.All(w => Shows(p, w)) && s.Passage(app.Now) == 0f, "all five won rewards hanging over the bar with their counts, the passage waiting for them");
                var over = new Box(0f, 0f, p.Width, p.Height);
                Expect(p.Texts.Where(t => words.Contains(t.Text)).All(t => t.Box.Within(over)), "inside the screen");

                // One to five on the sign, each count inside its ring; the frame shows five.
                float at = s.Moments.SignUp, u = p.U(1f);
                foreach (int count in new[] { 1, 2, 3, 4, 5 })
                {
                    s.Checkpoints = MadeUpRewards(i => i < 4 ? 5 : count);
                    ToPassage(app, p, at += 0.07f);
                    BloomNectarRegions r = Page(p, s.Game);
                    Box ring = Box.FromCenter(p.Width / 2f, r.Timer.Bottom + (390f * u), 560f * u, 560f * u);
                    var counts = p.Texts.Where(t => words.Contains(t.Text) && t.Box.CenterY > r.Timer.Bottom).ToArray();
                    Expect(counts.Length == Math.Min(count, count > 3 ? count - 1 : count) && counts.All(t => t.Box.Within(ring)), count + " rewards inside the sign's ring");
                    Expect(Shows(p, PlaytestText.T(count > 1 ? "minigame.passage.next_rewards" : "minigame.next_reward")), "one next reward, or several");
                }
            });

            yield return new Fixture(528, "nectar-passage-drain", "The nectar running out, light turning on it, over the third recipe: its four places a row hopping in as the surface passes them, the sign going down with it, the next checkpoint answering with a soft light", (p, data) =>
            {
                DesignApp app = Open(p, data);
                BloomNectarSession s = app.Nectar;
                Guess(app, p, 0.02f);
                ToPassage(app, p, s.Moments.Taps - 0.03f);
                BloomNectarRegions r = Page(p, s.Game);
                NectarIngredient first = s.Game.Kinds[0];
                Put(p, r, s.Game, first);
                Tap(p, r.Drops);
                Step(app, p, 0.002f);
                Expect(s.Game.Stage == 1 && s.Game.Filled == 0, "no tap a moment before the board is clear");
                NoStages(app, p, "either");
                ToPassage(app, p, s.Moments.Taps + 0.001f);
                Put(p, r, s.Game, first);
                Expect(s.Game.Filled == 1, "the first tap puts at once");
                Tap(p, r.Bar);
                Step(app, p, 0.002f);
                Expect(app.IsOpen(Overlay.MiniGameStages) && app.Back(), "and the bar opens the stages again");
                s.Game.Undo();
                Run(app, p, 1f);
                Expect(s.Passage(app.Now) < 0f, "the passage over");

                Guess(app, p, 0.02f);
                ToPassage(app, p, s.Moments.Drain + 0.20f);
                p.Slots.Clear();
                ToPassage(app, p, s.Moments.Drain + 0.24f);
                Expect(s.Game.Stage == 2 && p.Slots.Contains("ui.minigame.nectar.place") && p.Slots.Contains("ui.minigame.nectar.passage.sign"), "the third recipe's places over the surface, the sign still in it");
            });

            yield return new Fixture(529, "nectar-passage-last", "The passage into the last recipe: \"Recipe 6\", the closed chest as the next reward, the last recipe's fruit about the sign", (p, data) =>
            {
                DesignApp app = Open(p, data);
                BloomNectarSession s = app.Nectar;
                Guess(app, p, 0f);
                RunUntil(app, p, s.PassageAt + 0.3f);

                // The page closed in the passage: opened a second and a half later it is as far on as the clock is, the recipe changed once;
                // opened long after, the next recipe is simply there.
                Expect(app.Back() && app.Overlays.Count == 0 && s.Game.Stage == 0, "the system back closes the page in the passage");
                Away(app, p, s.AfterDone(1.45f) - 0.3f);
                app.OpenNectar();
                p.Slots.Clear();
                Step(app, p, 0.01f);
                Expect(s.Passage(app.Now) > 1.35f && s.Passage(app.Now) < 1.6f, "as far on as the clock");
                Expect(s.Game.Stage == 1 && p.Slots.Contains("ui.minigame.nectar.passage.sign") && Shows(p, PlaytestText.F("minigame.nectar.recipe", 2)), "the sign, over the second recipe");
                Expect(!Shows(p, SlingshotPhysicsScreen.CountText(s.Checkpoints.All[0].Reward)), "the first checkpoint reached");
                RunUntil(app, p, s.PassageAt + s.AfterDone(s.Moments.Ends) + 0.5f);
                Guess(app, p, 0f);
                Expect(app.Back() && app.Overlays.Count == 0, "closed again");
                Away(app, p, 8f);
                app.OpenNectar();
                p.Slots.Clear();
                Step(app, p, 0.05f);
                Expect(s.Game.Stage == 2 && s.Passage(app.Now) < 0f && !p.Slots.Contains("ui.minigame.nectar.passage") && Shows(p, SlingshotPhysicsScreen.StageText(2, s.Checkpoints.Count)), "long past: the third recipe, no passage");

                // Each sound once, on the page's clock; those of a page closed meanwhile stay silent.
                var heard = new List<SoundCue>();
                BloomNectarSession Solved(float at)
                {
                    var other = new BloomNectarSession();
                    foreach (NectarIngredient kind in other.Game.SecretRecipe)
                    {
                        other.Game.Put(kind);
                    }

                    other.Game.Mix();
                    other.Sync(at);
                    other.Pass(at);
                    return other;
                }

                BloomNectarSession played = Solved(1f);
                for (float t = 1f; t < played.PassageAt + 8f; t += 1f / 60f)
                {
                    played.Pass(t);
                    played.PassageSounds(t, heard.Add);
                }

                Expect(heard.SequenceEqual(new[] { SoundCue.Key, SoundCue.Booster, SoundCue.Tap, SoundCue.Clear }) && played.Game.Stage == 1, "the reward, the pour, the sign, the clean board: each once");
                BloomNectarSession closed = Solved(1f);
                closed.Pass(60f);
                closed.PassageSounds(60f, heard.Add);
                Expect(heard.Count == 4 && closed.Game.Stage == 1, "nothing late");

                // Closed while the solving mix still turned over, and back under the sign: the checkpoint is reached all the same.
                s.Game.AddDrops(7);
                int drops = s.Game.Drops;
                s.Restart(app.Now);
                Expect(s.Game.Drops == drops && s.Game.Stage == 0, "Play again keeps the drops left");
                Run(app, p, 0.5f);
                MixAt(app, s.Game.SecretRecipe);
                Step(app, p, 0.1f);
                Expect(s.PassageAt > app.Now && app.Back() && app.Overlays.Count == 0, "closed before the passage began");
                Away(app, p, s.PassageAt + s.AfterDone(1.4f) - app.Now);
                app.OpenNectar();
                p.Slots.Clear();
                Step(app, p, 0.01f);
                Expect(s.Game.Stage == 1 && p.Slots.Contains("ui.check.round") && !Shows(p, SlingshotPhysicsScreen.CountText(s.Checkpoints.All[0].Reward)), "the first checkpoint reached, its check on it");
                RunUntil(app, p, s.PassageAt + s.AfterDone(s.Moments.Ends) + 0.5f);

                ToStage(app, p, NectarRecipes.All.Count - 2);
                Guess(app, p, 1.45f);
                Expect(Shows(p, PlaytestText.F("minigame.nectar.recipe", NectarRecipes.All.Count)) && s.Game.Stage == NectarRecipes.All.Count - 1, "the last recipe's sign");
            });
        }
    }
}
