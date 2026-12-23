using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;
using SkiaSharp;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Ladybug Match (the owner's pictures, preview and curtains of 2026-12-18; the plan's addendum 02 §3, game 05; frames
    /// 600–609): Home's ladybug bubble opening the page, the first layout face down, a pair found with a card up, a miss held up,
    /// the golden pair's show, the curtains closed with the next scene and its reward, the curtains opening on the next layout,
    /// no leaves left, the explainer, and every layout done; <c>--ladybug-motion</c> writes a play's video frames.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> LadybugMatch(ContentSet content)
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
                Tap(p, HomeScreen.BubbleBox(Home(p), app, "minigame:ladybug"));
                Run(app, p, 0.3f);
                Expect(app.IsOpen(Overlay.MiniGameLadybug), "the ladybug's bubble opens Ladybug Match");
                return app;
            }

            yield return new Fixture(600, "ladybug-home", "Home with Ladybug Match's bubble (the owner's ladybug with two leaf cards) under the drip's, opening the game", (p, data) =>
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Expect(Shows(p, PlaytestText.T("minigame.ladybug.bubble")), "the ladybug's bubble");
                string picture = PainterBase.DecorPrefix + OwnerPictures.LadybugBubble;
                Expect(p.DrawnSprites.Contains(picture) == p.HasSprite(picture), "the owner's ladybug when the build carries it");
                Box bubble = HomeScreen.BubbleBox(Home(p), app, "minigame:ladybug");
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(bubble.Width > 0f && bubble.Within(safe), "in the safe area");
                Tap(p, bubble);
                Run(app, p, 0.3f);
                Expect(app.IsOpen(Overlay.MiniGameLadybug), "the bubble opens the game");
                Expect(app.Back() && app.Overlays.Count == 0, "back to Home");
                RunTo(app, p, 1.5f);
            });

            yield return new Fixture(601, "ladybug-page", "Ladybug Match: the header (info, the owner's logo, close), the bar with each layout's reward and the chest, the time left, Find the pairs · 0 / 3, the first layout's six leaf cards face down over the theatre, five leaves on their card", (p, data) =>
            {
                DesignApp app = Open(p, data);
                LadybugRegions r = Regions(p, app);
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(new[] { r.Info, r.Close, r.Logo, r.Bar, r.Timer, r.Caption, r.Board, r.Leaves }.All(b => b.Within(safe)), "everything in the safe area");
                Expect(r.Info.Right < r.Logo.Left && r.Logo.Right < r.Close.Left && r.Bar.Top >= r.Logo.Bottom - 1f && r.Caption.Top >= r.Timer.Bottom && r.Board.Top > r.Caption.Bottom && r.Leaves.Top > r.Board.Bottom, "the rows in order");
                foreach (string picture in new[] { LadybugMatchScreen.Logo, LadybugMatchScreen.Background, LadybugMatchScreen.Back, LadybugMatchScreen.Leaf })
                {
                    Expect(p.DrawnSprites.Contains(picture) == p.HasSprite(picture), "the owner's " + picture + " when the build carries it");
                }

                Expect(Shows(p, PlaytestText.F("minigame.stage", 1, LadybugStages.All.Count)), "Stage 1/5 on the bar's plaque");
                Expect(Shows(p, PlaytestText.F("minigame.ladybug.find", 0, 3)), "the caption");
                Expect(Shows(p, PlaytestText.F("minigame.garden.count", LadybugMatchGame.StartLeaves)), "the leaves' count");
                Expect((r.Columns, r.Rows) == (2, 3) && r.Card <= p.U(LadybugMatchLook.MaxCard) + 0.5f, "two by three cards, as big as allowed");
                Expect(app.Ladybug.Game.States.All(s => s == LadybugCardState.Down), "all face down");
                Expect(app.Back() && app.Overlays.Count == 0, "the system back closes it");
            });

            yield return new Fixture(602, "ladybug-pair", "A pair found (its check popping in at the corner) and the next attempt's first card turned up; the caption counts 1 / 3, no leaf spent", (p, data) =>
            {
                DesignApp app = Open(p, data);
                LadybugMatchGame game = app.Ladybug.Game;
                (int a, int b) = PairOf(game, 0);
                TapCard(p, app, a);
                Run(app, p, 0.3f);
                TapCard(p, app, b);
                Run(app, p, 0.45f);
                int c = Enumerable.Range(0, game.Items.Count).First(i => game.States[i] == LadybugCardState.Down);
                TapCard(p, app, c);
                Run(app, p, 0.35f);
                Expect(game.Found == 1 && game.First == c && game.Leaves == LadybugMatchGame.StartLeaves, "a pair, a card up, no leaf spent");
                Expect(Shows(p, PlaytestText.F("minigame.ladybug.find", 1, 3)), "1 / 3");
                Expect(p.Slots.Contains("ui.minigame.ladybug.check") && p.Slots.Contains("ui.minigame.ladybug.item"), "the pictures and the check");
            });

            yield return new Fixture(603, "ladybug-miss", "A miss held up: two different pictures shaking a moment before they turn back, a leaf spent (four left)", (p, data) =>
            {
                DesignApp app = Open(p, data);
                LadybugMatchGame game = app.Ladybug.Game;
                (int a, int b) = MissOf(game);
                TapCard(p, app, a);
                Run(app, p, 0.3f);
                TapCard(p, app, b);
                Run(app, p, 0.42f);
                Expect(game.Missed == (a, b) && game.Leaves == LadybugMatchGame.StartLeaves - 1, "held up, a leaf spent");
                Expect(app.Ladybug.Busy(app.Now), "taps wait while it is held");
                Run(app, p, 0.6f);
                Expect(game.Missed == (-1, -1) && game.States[a] == LadybugCardState.Down, "then turned back");
                // Again, for the picture: the next miss mid-hold.
                (a, b) = MissOf(game);
                TapCard(p, app, a);
                Run(app, p, 0.3f);
                TapCard(p, app, b);
                Run(app, p, 0.42f);
            });

            yield return new Fixture(604, "ladybug-golden", "The golden pair found on the second layout: every card still down shows its picture for two seconds under Remember them!, the found pairs open with their checks", (p, data) =>
            {
                DesignApp app = Open(p, data);
                LadybugMatchSession s = app.Ladybug;
                SolveLayout(p, app);
                Run(app, p, app.Ladybug.AfterDone(LadybugMatchLook.PassageSeconds) + 0.2f);
                LadybugMatchGame game = s.Game;
                Expect(game.Stage == 1 && game.Items.Contains(LadybugItem.Star), "the second layout, with the golden pair");
                (int a, int b) = PairOf(game, Array.IndexOf(game.Items.ToArray(), LadybugItem.Star));
                (int x, int y) = PairOf(game, Enumerable.Range(0, game.Items.Count).First(i => game.Items[i] != LadybugItem.Star));
                TapCard(p, app, x);
                Run(app, p, 0.3f);
                TapCard(p, app, y);
                Run(app, p, 0.5f);
                TapCard(p, app, a);
                Run(app, p, 0.3f);
                TapCard(p, app, b);
                Run(app, p, 0.05f);
                Expect(s.Busy(app.Now), "no attempt starts while the golden pair turns up, before the show");
                Run(app, p, 0.85f);
                Expect(s.RevealAt >= 0f && LadybugMatchLook.Revealing(app.Now - s.RevealAt) && s.Busy(app.Now), "the show plays, taps wait");
                Expect(Shows(p, PlaytestText.T("minigame.ladybug.remember")) && p.Slots.Contains("ui.minigame.ladybug.reveal"), "Remember them!");
                Expect(p.DrawnSprites.Contains(LadybugMatchScreen.Gold) == p.HasSprite(LadybugMatchScreen.Gold), "the gold faces");
            });

            yield return new Fixture(605, "ladybug-curtains", "The passage after the first layout's last pair (the owner's curtains, no popup): the curtains closed over the page, on them the running ladybug, Scene 2, its reward (a booster's charge) big in a soft light, and Find 6 pairs to win it!", (p, data) =>
            {
                DesignApp app = Open(p, data);
                LadybugMatchSession s = app.Ladybug;
                SolveLayout(p, app);
                Expect(s.Game.Stage == 1 && s.PassageAt >= 0f, "the next layout on at once, its passage playing");
                string gave = SlingshotPhysicsScreen.CountText(s.Checkpoints.All[0].Reward);
                p.Slots.Clear();
                RunUntil(app, p, s.PassageAt + LadybugMatchLook.PairSeconds + StageReward.UpAt(1) - 0.1f);
                Expect(p.Slots.Contains("ui.minigame.stage_reward") && p.Texts.Count(t => t.Text == gave) == 1 && s.Passage(app.Now) == 0f && s.Busy(app.Now), "what the layout gave over the bar first, the curtains open yet (the owner's word of 2026-12-23 from the phone)");
                RunUntil(app, p, s.PassageAt + s.AfterDone(LadybugMatchLook.HoldSeconds + (LadybugMatchLook.CloseSeconds * 0.5f)));
                Expect(p.Slots.Contains("ui.minigame.ladybug.curtain") && Shows(p, PlaytestText.F("minigame.ladybug.find", 3, 3)), "closing over the layout just done");
                RunUntil(app, p, s.PassageAt + s.AfterDone(LadybugMatchLook.ClosedAt + 0.6f));
                Expect(Shows(p, PlaytestText.F("minigame.ladybug.scene", 2)) && Shows(p, PlaytestText.T("minigame.ladybug.next_reward")) && Shows(p, PlaytestText.F("minigame.ladybug.win_it", 6)), "the next scene, its reward and what wins it");
                Expect(Shows(p, SlingshotPhysicsScreen.CountText(s.Checkpoints.All[1].Reward)), "its reward's count");
                Expect(p.Slots.Contains("ui.minigame.ladybug.runner"), "the ladybug");
                string left = LadybugMatchScreen.CurtainLeft;
                Expect(p.DrawnSprites.Contains(left) == p.HasSprite(left), "the owner's curtains when the build carries them");
                Expect(s.Busy(app.Now), "taps wait");
                Expect(!p.Slots.Contains("ui.card"), "no popup between stages");
            });

            yield return new Fixture(606, "ladybug-open", "The curtains opening on the second layout's twelve cards face down; then the cards take taps at once and the bar fills to the first checkpoint, which pops", (p, data) =>
            {
                DesignApp app = Open(p, data);
                LadybugMatchSession s = app.Ladybug;
                SolveLayout(p, app);
                RunUntil(app, p, s.PassageAt + s.AfterDone(LadybugMatchLook.PassageSeconds + 0.05f));
                Expect(!s.Busy(app.Now), "playable at once");
                TapCard(p, app, 0);
                Run(app, p, 0.05f);
                Expect(s.Game.First == 0, "the first tap turns a card");
                // Again, for the picture: the curtains half open.
                s.Restart(app.Now);
                SolveLayout(p, app);
                RunUntil(app, p, s.PassageAt + s.AfterDone(LadybugMatchLook.OpenAt + (LadybugMatchLook.OpenSeconds * 0.45f)));
                Expect(p.Slots.Contains("ui.minigame.ladybug.curtain"), "opening");
            });

            yield return new Fixture(607, "ladybug-empty", "No leaves left (five misses): No leaves left, win levels to get more over the faded leaf; a tap on a card shakes the card, a tap on the leaves' card adds ten (the prototype's test)", (p, data) =>
            {
                DesignApp app = Open(p, data);
                LadybugMatchGame game = app.Ladybug.Game;
                while (game.Leaves > 0)
                {
                    (int a, int b) = MissOf(game);
                    TapCard(p, app, a);
                    Run(app, p, 0.1f);
                    TapCard(p, app, b);
                    Run(app, p, LadybugMatchLook.MissHold + 0.1f);
                }

                Run(app, p, 0.2f);
                Expect(Shows(p, PlaytestText.T("minigame.ladybug.empty")), "the empty line");
                TapCard(p, app, 0);
                Run(app, p, 0.1f);
                Expect(game.First < 0 && app.Ladybug.EmptyAt >= 0f, "no leaf, no attempt");
                LadybugRegions r = Regions(p, app);
                Tap(p, r.Leaves);
                Run(app, p, 0.1f);
                Expect(game.Leaves == LadybugMatchGame.TestLeaves, "ten more");
                game.AddLeaves(-1);
                while (game.Leaves > 0)
                {
                    (int a, int b) = MissOf(game);
                    TapCard(p, app, a);
                    Run(app, p, 0.1f);
                    TapCard(p, app, b);
                    Run(app, p, LadybugMatchLook.MissHold + 0.1f);
                }

                Run(app, p, 0.5f);
            });

            yield return new Fixture(608, "ladybug-explainer", "Ladybug Match's explainer: the bar lit (find the pairs for rewards), the golden pair's card (it shows every card for a moment), the leaves' card lit (a miss costs a leaf, a pair is free)", (p, data) =>
            {
                DesignApp app = Open(p, data);
                LadybugRegions r = Regions(p, app);
                Tap(p, r.Info);
                Run(app, p, 4f);
                Expect(app.IsOpen(Overlay.Explainer) && p.Slots.Contains("ui.explainer"), "the (i) opens the explainer");
                Expect(Shows(p, "Tap to continue") || p.Slots.Contains("ui.explainer.tap"), "everything shown");
            });

            yield return new Fixture(609, "ladybug-done", "Every layout done: the curtains showed Bravo!, the chest and You won the grand prize!, then opened on the bare stage, where the purple chest leapt down off the bar and was tapped open: its rewards, a few of the cards' pictures on the boards, All pairs found! on the sign, Play again (tapped here first into a fresh first layout, then all of it once more)", (p, data) =>
            {
                DesignApp app = Open(p, data);
                LadybugMatchSession s = app.Ladybug;
                for (int round = 0; round < 2; round++)
                {
                    s.Game.AddLeaves(20);
                    while (!s.Game.Finished)
                    {
                        SolveLayout(p, app);
                        if (!s.Game.Finished)
                        {
                            Run(app, p, s.AfterDone(LadybugMatchLook.PassageSeconds) + 0.6f);
                        }
                    }

                    RunUntil(app, p, s.PassageAt + s.AfterDone(LadybugMatchLook.ClosedAt + 0.6f));
                    Expect(Shows(p, PlaytestText.T("minigame.ladybug.bravo")) && Shows(p, PlaytestText.T("minigame.ladybug.grand")) && !s.Chest.Runs(app.Now), "the curtains' last card, no chest yet");
                    Expect(LadybugMatchScreen.Reached(s) == LadybugStages.All.Count, "every checkpoint reached");
                    RunUntil(app, p, s.PassageAt + s.AfterDone(LadybugMatchLook.PassageSeconds + 0.05f));
                    Expect(p.Slots.Contains("ui.minigame.ladybug.stage") == p.HasSprite(LadybugMatchScreen.Background) && !Shows(p, PlaytestText.F("minigame.ladybug.find", 12, 12)), "the curtains open on the bare stage");
                    OpenLastChest(app, p, s.Chest, () => app.Now, LadybugStages.All[LadybugStages.All.Count - 1].Reward.Contents, again: round == 0);
                    Expect(round > 0 || (s.Game.Stage == 0 && !s.Game.Finished), "the first layout again");
                }
            });

            yield return new Fixture(610, "ladybug-final-curtains", "After the last layout: the curtains closed with Bravo!, Grand prize over the chest on its medallion and You won the grand prize!", (p, data) =>
            {
                DesignApp app = Open(p, data);
                LadybugMatchSession s = app.Ladybug;
                while (!s.Game.Finished)
                {
                    SolveLayout(p, app);
                    if (!s.Game.Finished)
                    {
                        Run(app, p, s.AfterDone(LadybugMatchLook.PassageSeconds) + 0.6f);
                    }
                }

                RunUntil(app, p, s.PassageAt + s.AfterDone(LadybugMatchLook.ClosedAt + 0.6f));
                Expect(Shows(p, PlaytestText.T("minigame.ladybug.grand_prize")) && p.Slots.Contains("ui.minigame.chest"), "the grand prize on the curtains");
            });
        }

        /// <summary>The page's regions for the layout on.</summary>
        private static LadybugRegions Regions(SkiaPainter p, DesignApp app) =>
            LadybugMatchLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f), app.Ladybug.Game.Columns, app.Ladybug.Game.Rows);

        /// <summary>Taps card <paramref name="i"/> of the layout on (its middle, through the page's touch target).</summary>
        private static void TapCard(SkiaPainter p, DesignApp app, int i) => Tap(p, LadybugMatchLook.Card(Regions(p, app), i));

        /// <summary>Card <paramref name="i"/> and its partner.</summary>
        private static (int A, int B) PairOf(LadybugMatchGame game, int i)
        {
            int j = Enumerable.Range(0, game.Items.Count).First(k => k != i && game.Items[k] == game.Items[i]);
            return (i, j);
        }

        /// <summary>Two cards face down with different pictures.</summary>
        private static (int A, int B) MissOf(LadybugMatchGame game)
        {
            for (int a = 0; a < game.Items.Count; a++)
            {
                for (int b = a + 1; b < game.Items.Count; b++)
                {
                    if (game.States[a] == LadybugCardState.Down && game.States[b] == LadybugCardState.Down && game.Items[a] != game.Items[b])
                    {
                        return (a, b);
                    }
                }
            }

            throw new InvalidOperationException("no miss left");
        }

        /// <summary>Finds every pair of the layout on through the page's taps (each pair's cards one after another).</summary>
        private static void SolveLayout(SkiaPainter p, DesignApp app)
        {
            LadybugMatchSession s = app.Ladybug;
            int stage = s.Game.Stage;
            for (int guard = 0; guard < 40 && s.Game.Stage == stage && !s.Game.Finished; guard++)
            {
                int a = Enumerable.Range(0, s.Game.Items.Count).First(i => s.Game.States[i] == LadybugCardState.Down);
                (_, int b) = PairOf(s.Game, a);
                while (s.Busy(app.Now))
                {
                    Run(app, p, Frame);
                }

                TapCard(p, app, a);
                Run(app, p, 0.15f);
                TapCard(p, app, b);
                Run(app, p, 0.15f);
                while (s.Game.Stage == stage && s.Busy(app.Now))
                {
                    Run(app, p, Frame);
                }
            }
        }

        /// <summary>
        /// A play's video (<c>--ladybug-motion</c>): the first layout with a miss and its pairs, the passage, then on the second
        /// layout a miss, a pair and the golden pair's show, as half-size PNG frames at 30 a second into <paramref name="folder"/>.
        /// </summary>
        public static void LadybugMotionVideo(ContentSet content, string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "ladybug-motion");
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            CloseAll(app);
            app.OpenLadybug();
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

            LadybugMatchSession s = app.Ladybug;
            void Attempt(int a, int b, float after)
            {
                while (s.Busy(app.Now))
                {
                    Shoot(Frame);
                }

                TapCard(p, app, a);
                Shoot(0.45f);
                TapCard(p, app, b);
                Shoot(after);
            }

            Shoot(0.6f);
            (int ma, int mb) = MissOf(s.Game);
            Attempt(ma, mb, 1.0f);
            int stage = s.Game.Stage;
            while (s.Game.Stage == stage)
            {
                int a = Enumerable.Range(0, s.Game.Items.Count).First(i => s.Game.States[i] == LadybugCardState.Down);
                Attempt(a, PairOf(s.Game, a).B, 0.5f);
            }

            Shoot(s.AfterDone(LadybugMatchLook.PassageSeconds) + 0.4f);
            (ma, mb) = MissOf(s.Game);
            Attempt(ma, mb, 1.0f);
            int plain = Enumerable.Range(0, s.Game.Items.Count).First(i => s.Game.Items[i] != LadybugItem.Star && s.Game.States[i] == LadybugCardState.Down);
            Attempt(plain, PairOf(s.Game, plain).B, 0.5f);
            int star = Array.IndexOf(s.Game.Items.ToArray(), LadybugItem.Star);
            Attempt(star, PairOf(s.Game, star).B, LadybugMatchLook.RevealSeconds + 0.8f);
        }
    }
}
