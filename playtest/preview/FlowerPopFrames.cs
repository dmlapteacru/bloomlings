using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;
using SkiaSharp;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Flower Pop (the owner's Flower_Pop.zip of 2026-12-19, catalogue game 10; frames 690–699): Home's Flower Pop bubble
    /// opening the page, the first pond, a flower chosen with its rays' arrows, the watering's drop in the air, the chain
    /// popping, the sakura wave after the first pond (the next stage on its plaque) and after the second (the chest won with its
    /// reward), out of water, the end with the red chest, and the explainer; <c>--flowerpop-motion</c> writes a play's video
    /// frames.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> FlowerPop(ContentSet content)
        {
            DesignApp App(string data)
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
                CloseAll(app);
                return app;
            }

            ReferenceHomeRegions Home(SkiaPainter p) => ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));

            DesignApp Open(SkiaPainter p, string data)
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Tap(p, HomeScreen.BubbleBox(Home(p), app, "minigame:flowerpop"));
                Run(app, p, 0.5f);
                Expect(app.IsOpen(Overlay.MiniGameFlowerPop), "the Flower Pop bubble opens the game");
                return app;
            }

            yield return new Fixture(690, "flowerpop-home", "Home with Flower Pop's bubble (the owner's flowers on a pad by a watering can) at the left under Butterfly Catch, opening the game", (p, data) =>
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Expect(Shows(p, PlaytestText.T("minigame.flowerpop.bubble")), "the Flower Pop bubble");
                string picture = PainterBase.DecorPrefix + OwnerPictures.FlowerPopBubble;
                Expect(p.DrawnSprites.Contains(picture) == p.HasSprite(picture), "the owner's bubble when the build carries it");
                Box bubble = HomeScreen.BubbleBox(Home(p), app, "minigame:flowerpop");
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(bubble.Width > 0f && bubble.Within(safe), "in the safe area");
                Tap(p, bubble);
                Run(app, p, 0.5f);
                Expect(app.IsOpen(Overlay.MiniGameFlowerPop), "the bubble opens the game");
                Expect(app.Back() && app.Overlays.Count == 0, "back to Home");
                RunTo(app, p, 1.5f);
            });

            yield return new Fixture(691, "flowerpop-pond", "Flower Pop's first pond: the owner's pond, the game's (i) and red close round his title plank, his bar with two purple chests and the red one, Stage 1/6 with 21 flowers left, his play board's flowers with their numbers on five by five pads, his koi under them, his can with ×5", (p, data) =>
            {
                DesignApp app = Open(p, data);
                Run(app, p, 1.5f);
                FlowerPopSession s = app.FlowerPop;
                FlowerPopRegions r = FlowerPopScreen.Regions(p);
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(new[] { r.Title, r.Info, r.Close, r.Track, r.Pill, r.Can, r.CanPill }.All(b => b.Within(safe.Inset(-1f))), "the controls in the safe area");
                Expect(Enumerable.Range(0, 25).All(i => r.Pad(i).Within(r.Screen)), "every pad on the screen");
                foreach (string picture in new[] { FlowerPopScreen.Pond, FlowerPopScreen.Art("pad"), FlowerPopScreen.Art("title"), FlowerPopScreen.Art("can"), ChestOpeningView.Purple, ChestOpeningView.Red, FlowerPopScreen.Art("koi-a"), FlowerPopScreen.Flower(0) })
                {
                    Expect(p.DrawnSprites.Contains(picture) == p.HasSprite(picture), "the owner's " + picture + " when the build carries it");
                }

                Expect(s.Game.Stage == 0 && s.Game.Flowers == 21, "his play board: 21 flowers");
                Expect(Shows(p, PlaytestText.F("minigame.flowerpop.stage", 1, 6)) && Shows(p, PlaytestText.F("minigame.flowerpop.count", 21)), "Stage 1/6, 21 left");
                Expect(Shows(p, PlaytestText.F("minigame.flowerpop.cans", FlowerPopPlanData.StartCans)), "×5 cans");
                Expect(!p.DrawnSprites.Contains(PainterBase.DecorPrefix + "flowerpop-back") && !p.DrawnSprites.Contains(PainterBase.DecorPrefix + "flowerpop-info"), "the game's own buttons, not his");
                Expect(app.Back() && app.Overlays.Count == 0, "the system back closes it");
                app.OpenFlowerPop();
                Run(app, p, 0.2f);
            });

            yield return new Fixture(692, "flowerpop-chosen", "A tap chooses the centre's pink 2 (free): his ring breathing round it and his four arrows along its rays", (p, data) =>
            {
                DesignApp app = Open(p, data);
                Run(app, p, 0.5f);
                FlowerPopRegions r = FlowerPopScreen.Regions(p);
                Tap(p, r.Hit(12));
                Run(app, p, 0.4f);
                FlowerPopSession s = app.FlowerPop;
                Expect(s.Selected == 12 && s.Game.Cans == FlowerPopPlanData.StartCans, "chosen, nothing spent");
                Tap(p, r.Hit(3));
                Run(app, p, 0.1f);
                Expect(s.Selected == -1, "an empty pad clears the choice");
                Tap(p, r.Hit(0));
                Run(app, p, 0.1f);
                Expect(s.Selected == 0, "another flower changes the choice");
                Tap(p, r.Hit(12));
                Run(app, p, 0.5f);
                Expect(s.Selected == 12 && p.Slots.Contains("ui.minigame.flowerpop.select"), "the ring and arrows");
            });

            yield return new Fixture(693, "flowerpop-drop", "A second tap waters it for one can: his drop arcing from the can's spout to the flower, the can tipping, ×4", (p, data) =>
            {
                DesignApp app = Open(p, data);
                Run(app, p, 0.5f);
                FlowerPopRegions r = FlowerPopScreen.Regions(p);
                FlowerPopSession s = app.FlowerPop;
                Tap(p, r.Hit(12));
                Run(app, p, 0.1f);
                Tap(p, r.Hit(12));
                Expect(s.Plan != null && s.Game.Cans == FlowerPopPlanData.StartCans - 1, "watered for one can");
                Expect(s.Plan!.Hits.Count == 12, "his: the centre sets off 12 of 21");
                Run(app, p, 0.17f);
                Expect(p.Slots.Contains("ui.minigame.flowerpop.drop"), "the drop in the air");
                Tap(p, r.Hit(0));
                Expect(s.Selected == -1 && s.Plan != null, "taps wait while the chain plays");
            });

            yield return new Fixture(694, "flowerpop-chain", "The chain: the centre popped, his petals flying along its rays cell by cell, the flowers they met swelling and popping with ripples, the count going down", (p, data) =>
            {
                DesignApp app = Open(p, data);
                Run(app, p, 0.5f);
                FlowerPopSession s = app.FlowerPop;
                FlowerPopWater(p, app, 12, FlowerPopLook.ShowSeconds(720));
                Expect(s.Plan != null && p.Slots.Contains("ui.minigame.flowerpop.petal"), "the rays' petals");
                FlowerPopPlan plan = s.Plan!;
                int popped = plan.Hits.Count(h => h.AtMs <= 720);
                Expect(popped > 1 && popped < plan.Hits.Count, "part of the chain popped");
                Expect(Shows(p, PlaytestText.F("minigame.flowerpop.count", 21 - popped)), "the count follows the pops");
            });

            yield return new Fixture(695, "flowerpop-wave", "His pond cleared by his path (21, 4, 19, 5): the sakura wave from the top down, its turquoise foam with his petals, slowing in the middle with his plaque of the next stage and its chest, the next pond's buds opening row by row above it", (p, data) =>
            {
                DesignApp app = Open(p, data);
                Run(app, p, 0.5f);
                FlowerPopSession s = app.FlowerPop;
                foreach (int cell in new[] { 21, 4, 19 })
                {
                    FlowerPopWater(p, app, cell, FlowerPopSettled);
                }

                FlowerPopWater(p, app, 5, FlowerPopLook.ShowSeconds(FlowerPopRules.Plan(s.Game.Board, 5).EndMs) + FlowerPopLook.PassageDelay + 0.95f);
                Expect(s.PassageAt != FlowerPopSession.Never && s.Game.Stage == 1, "the wave, the next pond laid out");
                Expect(s.PassageReward == null, "the first stage has no chest");
                Expect(Shows(p, PlaytestText.F("minigame.flowerpop.next", 2)), "the plaque: Stage 2");
                Expect(p.Slots.Contains("ui.minigame.flowerpop.wave"), "the foam");
            });

            yield return new Fixture(696, "flowerpop-chest", "The second pond cleared by his path (0, 23, 24): the chest won flown off the bar onto the wave's plaque and opened by itself over its reward (50 coins and a shuffle), credited once before the show", (p, data) =>
            {
                DesignApp app = Open(p, data);
                Run(app, p, 0.5f);
                FlowerPopSession s = app.FlowerPop;
                s.AddCans(5);
                foreach (int cell in new[] { 21, 4, 19, 5 })
                {
                    FlowerPopWater(p, app, cell, FlowerPopSettled);
                }

                Run(app, p, FlowerPopLook.PassageSeconds + FlowerPopLook.BloomSeconds + 0.3f);
                Expect(s.PassageAt == FlowerPopSession.Never && s.Game.Stage == 1, "the second pond, its wave over");
                int coins = app.Meta.Save.Wallet.Petals;
                foreach (int cell in new[] { 0, 23 })
                {
                    FlowerPopWater(p, app, cell, FlowerPopSettled);
                }

                FlowerPopWater(p, app, 24, FlowerPopLook.ShowSeconds(FlowerPopRules.Plan(s.Game.Board, 24).EndMs) + FlowerPopLook.PassageDelay + 1.4f);
                Expect(s.PassageReward != null && s.PassageReward.Coins == 50, "the chest won rides the wave");
                Expect(s.PassageReward!.Given.Contents.All(reward => Shows(p, SlingshotPhysicsScreen.CountText(reward))) && p.Slots.Contains("ui.minigame.chest_opening.reward"), "open over what it gives");
                Expect(((Silence)app.Sound).Cues.TakeLast(2).SequenceEqual(new[] { SoundCue.Key, SoundCue.Clear }), "its lid and its count sound once");
                Expect(app.Meta.Events.Credited(FlowerPopGame.RewardKey(1, app.Meta.Save.LocalPlayerId)), "credited once under its key");
                Expect(app.Meta.Save.Wallet.Petals == coins + 50, "its coins in the wallet");
            });

            yield return new Fixture(697, "flowerpop-dry", "Out of water with flowers left: his plaque in the pond's middle (win levels to fill the can), the can's ×0 with the game's green plus, its tap giving ten (the prototype's test)", (p, data) =>
            {
                DesignApp app = Open(p, data);
                Run(app, p, 0.5f);
                FlowerPopSession s = app.FlowerPop;
                for (int k = 0; k < FlowerPopPlanData.StartCans; k++)
                {
                    FlowerCell[] board = s.Game.Board.ToArray();
                    int weakest = Enumerable.Range(0, 25).Where(i => board[i].IsFlower).OrderBy(i => FlowerPopRules.Plan(board, i).Hits.Count).First();
                    FlowerPopWater(p, app, weakest, FlowerPopSettled);
                }

                Expect(s.Game.Cans == 0 && s.Game.Flowers > 0, "no can, flowers left");
                FlowerPopRegions r = FlowerPopScreen.Regions(p);
                Run(app, p, 0.3f);
                Expect(Shows(p, PlaytestText.T("minigame.flowerpop.out")) && p.Slots.Contains("ui.minigame.flowerpop.caption"), "out of water");
                int first = s.Game.Board.ToList().FindIndex(c => c.IsFlower);
                Tap(p, r.Hit(first));
                Run(app, p, 0.1f);
                Tap(p, r.Hit(first));
                Run(app, p, 0.1f);
                Expect(s.Plan == null && s.Game.Cans == 0, "no watering without a can");
                FlowerPopSession again = new FlowerPopSession(data);
                Expect(again.Game.Cans == 0 && again.Game.Board.Select(c => c.Code).SequenceEqual(s.Game.Board.Select(c => c.Code)), "written: a new launch reads the same pond");
                Run(app, p, 0.6f);
            });

            yield return new Fixture(698, "flowerpop-end", "Every pond cleared: the last wave passed, the can dropped away, the red chest leapt off the bar onto a big lily pad and tapped open: its five rewards, a few flowers beside it, \"The pond is in bloom!\" on the sign, Play again (tapped here first into a fresh first pond, then all of it once more, then as the next launch opens on it)", (p, data) =>
            {
                DesignApp app = Open(p, data);
                Run(app, p, 0.5f);
                FlowerPopSession s = app.FlowerPop;
                FlowerPopRegions r = FlowerPopScreen.Regions(p);
                for (int k = 0; k < FlowerPopPlanData.StartCans; k++)
                {
                    FlowerCell[] board = s.Game.Board.ToArray();
                    FlowerPopWater(p, app, Enumerable.Range(0, 25).Where(i => board[i].IsFlower).OrderBy(i => FlowerPopRules.Plan(board, i).Hits.Count).First(), FlowerPopSettled);
                }

                Expect(s.Game.Cans == 0, "dry");
                Tap(p, r.CanPill);
                Run(app, p, 0.1f);
                Expect(s.Game.Cans == FlowerPopPlanData.TestCans, "the empty can's tap gives the test's ten");
                int coins = app.Meta.Save.Wallet.Petals;
                for (int round = 0; round < 2; round++)
                {
                    s.AddCans(40);
                    for (int stage = 0; stage < FlowerPopPlanData.Stages; stage++)
                    {
                        while (s.Game.StagesDone <= stage)
                        {
                            FlowerCell[] board = s.Game.Board.ToArray();
                            int best = Enumerable.Range(0, 25).Where(i => board[i].IsFlower).OrderByDescending(i => FlowerPopRules.Plan(board, i).Hits.Count).First();
                            FlowerPopWater(p, app, best, FlowerPopSettled);
                            string plaque = PlaytestText.F("minigame.flowerpop.stage", stage + 1, FlowerPopPlanData.Stages);
                            Expect(p.Texts.Any(text => text.Text == plaque), "the plaque keeps the pond's own stage while its last water runs: " + plaque);
                        }

                        if (stage < FlowerPopPlanData.Stages - 1)
                        {
                            Run(app, p, FlowerPopLook.PassageSeconds + FlowerPopLook.BloomSeconds + 0.2f);
                        }
                    }

                    Expect(new[] { 1, 3, 5 }.All(st => app.Meta.Events.Credited(FlowerPopGame.RewardKey(st, app.Meta.Save.LocalPlayerId))) && !s.Chest.Runs(s.Clock), "every chest credited once, the last one before its show");
                    Expect(app.Meta.Save.Wallet.Petals == coins + 50 + 100 + 250, "the chests' coins, once in both rounds");
                    Run(app, p, FlowerPopLook.PassageDelay + (FlowerPopLook.PassageSeconds / 2f));
                    Expect(s.Game.Finished && s.FinalAt != FlowerPopSession.Never, "the end");
                    OpenLastChest(app, p, s.Chest, () => s.Clock, FlowerPopPlanData.Reward(FlowerPopPlanData.Stages - 1)!.Given.Contents, again: round == 0);
                    Expect(round > 0 || (s.Game.Stage == 0 && !s.Game.Finished && s.FinalAt == FlowerPopSession.Never), "the first pond again");
                }

                // The next launch: the page opens on the last chest as it was left, open over what it gave. No wave, no tap, no sound, nothing paid.
                DesignApp later = App(data);
                RunTo(later, p, 1.5f);
                int petals = later.Meta.Save.Wallet.Petals;
                Tap(p, HomeScreen.BubbleBox(Home(p), later, "minigame:flowerpop"));
                p.Slots.Clear();
                p.Texts.Clear();
                ((Silence)later.Sound).Cues.Clear();
                Run(later, p, 0.1f);
                FlowerPopSession kept = later.FlowerPop;
                Expect(kept.Game.Finished && kept.Chest.TappedAt >= 0f && kept.Passage(kept.Clock) < 0f && !p.Slots.Contains("ui.minigame.flowerpop.wave"), "a new launch: the chest lies open, no wave");
                Expect(!Shows(p, PlaytestText.T("minigame.tap_open")) && Shows(p, PlaytestText.T("minigame.slingshot.again")), "Play again, nothing to tap open");
                Expect(FlowerPopPlanData.Reward(FlowerPopPlanData.Stages - 1)!.Given.Contents.All(reward => Shows(p, SlingshotPhysicsScreen.CountText(reward))), "what it gave stands over it");
                Run(later, p, 2f);
                Expect(((Silence)later.Sound).Cues.Count == 0 && later.Meta.Save.Wallet.Petals == petals && kept.Game.Finished, "no sound and no second payment");
            });

            yield return new Fixture(699, "flowerpop-explainer", "Flower Pop's explainer: the bar lit (clear every pond to reach the chests), the centre's flower in a ring (tap to see its rays, again to water), three flowers with 1, 2 and 3 (how far the rays fly, setting off what they meet), the can lit (one can for the whole chain)", (p, data) =>
            {
                DesignApp app = Open(p, data);
                FlowerPopRegions r = FlowerPopScreen.Regions(p);
                Tap(p, r.Info);
                Run(app, p, 4.5f);
                Expect(app.IsOpen(Overlay.Explainer) && p.Slots.Contains("ui.explainer"), "the (i) opens the explainer");
                float before = app.FlowerPop.Clock;
                Run(app, p, 0.5f);
                Expect(app.FlowerPop.Clock == before, "the page's clock stops under the explainer");
            });
        }

        /// <summary>For <see cref="FlowerPopWater"/>: run until the watering's show has ended (played slower than his times), then a moment.</summary>
        private const float FlowerPopSettled = -1f;

        /// <summary>Chooses and waters the flower on <paramref name="cell"/>, then runs <paramref name="after"/> seconds (or until its show ends).</summary>
        private static void FlowerPopWater(SkiaPainter p, DesignApp app, int cell, float after)
        {
            FlowerPopRegions r = FlowerPopScreen.Regions(p);
            Tap(p, r.Hit(cell));
            Run(app, p, 0.05f);
            Tap(p, r.Hit(cell));
            if (after >= 0f)
            {
                Run(app, p, after);
                return;
            }

            for (int guard = 0; guard < 600 && app.FlowerPop.Plan != null; guard++)
            {
                Run(app, p, Frame);
            }

            Run(app, p, 0.3f);
        }

        /// <summary>
        /// A play's video (<c>--flowerpop-motion</c>): the first pond, a flower chosen, his path 21, 4, 19, 5 watered one by one
        /// (the drop, the chains), the sakura wave, the second pond by his path 0, 23, 24 and its wave with the chest won, as
        /// half-size PNG frames at 30 a second into <paramref name="folder"/>.
        /// </summary>
        public static void FlowerPopMotionVideo(ContentSet content, string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "flowerpop-motion");
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            CloseAll(app);
            app.OpenFlowerPop();
            app.FlowerPop.AddCans(3);
            int n = 0;
            void Shoot(float seconds)
            {
                for (float t = 0f; t < seconds; t += Frame)
                {
                    Run(app, p, Frame);
                    using SKImage image = p.Snapshot();
                    using SKBitmap full = SKBitmap.FromImage(image);
                    using SKBitmap half = full.Resize(new SKImageInfo(540, 1170), new SKSamplingOptions(SKCubicResampler.Mitchell));
                    using SKData png = half.Encode(SKEncodedImageFormat.Png, 90);
                    File.WriteAllBytes(Path.Combine(folder, (n++).ToString("0000") + ".png"), png.ToArray());
                }
            }

            FlowerPopRegions r = FlowerPopScreen.Regions(p);
            void Water(int cell)
            {
                float end = FlowerPopLook.ShowSeconds(FlowerPopRules.Plan(app.FlowerPop.Game.Board, cell).EndMs);
                Tap(p, r.Hit(cell));
                Shoot(0.7f);
                Tap(p, r.Hit(cell));
                Shoot(end + 0.5f);
            }

            Shoot(1.2f);
            foreach (int cell in new[] { 21, 4, 19, 5 })
            {
                Water(cell);
            }

            Shoot(FlowerPopLook.PassageDelay + FlowerPopLook.PassageSeconds + FlowerPopLook.BloomSeconds + 0.6f);
            foreach (int cell in new[] { 0, 23, 24 })
            {
                Water(cell);
            }

            Shoot(FlowerPopLook.PassageDelay + FlowerPopLook.PassageSeconds + FlowerPopLook.BloomSeconds + 1.0f);
            Console.WriteLine($"flowerpop-motion: {n} frames, stage {app.FlowerPop.Game.Stage + 1}, cans {app.FlowerPop.Game.Cans}");
        }
    }
}
