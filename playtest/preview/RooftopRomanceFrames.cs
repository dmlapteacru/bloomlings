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
    /// Rooftop Romance (the owner's scene of 2026-12-18; the plan's Bloom Makeover, catalogue game 23; frames 640–651): Home's
    /// dinner-for-two bubble opening the page, the empty terrace with the lanterns' sketch, the piano appearing, the first chapter's
    /// chest, the linen fading in over the table, the night fading in, too few hearts, the terrace done, the explainer and the
    /// chests' tooltips; <c>--rooftop-motion</c> writes the whole assembly's video frames.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> RooftopRomance(ContentSet content)
        {
            DesignApp App(string data)
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
                CloseAll(app);
                return app;
            }

            ReferenceHomeRegions Home(SkiaPainter p) => ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));

            DesignApp Open(SkiaPainter p, string data, int progress, int hearts)
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Tap(p, HomeScreen.BubbleBox(Home(p), app, "minigame:rooftop"));
                Run(app, p, 0.3f);
                Expect(app.IsOpen(Overlay.MiniGameRooftop), "the dinner bubble opens Rooftop Romance");
                app.Rooftop.Set(progress, hearts, app.Now);
                Run(app, p, 0.1f);
                return app;
            }

            void Buy(SkiaPainter p, DesignApp app) => Tap(p, RooftopRomanceScreen.MarkerTouch(p, app.Rooftop.Game.Next));

            yield return new Fixture(640, "rooftop-home", "Home with Rooftop Romance's bubble (the owner's dinner for two) at the right under Lucky Mushrooms, the time left on it, opening the terrace", (p, data) =>
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                string picture = PainterBase.DecorPrefix + OwnerPictures.RooftopBubble;
                Expect(p.DrawnSprites.Contains(picture) == p.HasSprite(picture), "the owner's dinner for two when the build carries it");
                Box bubble = HomeScreen.BubbleBox(Home(p), app, "minigame:rooftop");
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(bubble.Width > 0f && bubble.Within(safe), "in the safe area");
                Expect(bubble.Top > HomeScreen.BubbleBox(Home(p), app, "minigame:lucky").Bottom - 1f, "under Lucky Mushrooms");
                Tap(p, bubble);
                Run(app, p, 0.3f);
                Expect(app.IsOpen(Overlay.MiniGameRooftop), "the bubble opens the terrace");
                Expect(app.Back() && app.Overlays.Count == 0, "back to Home");
                RunTo(app, p, 1.5f);
            });

            yield return new Fixture(641, "rooftop-empty", "The empty terrace: the owner's day scene across the screen, the logo, the pink bar with only the chapters' chests and no plaque, the hearts' cream plaque beside it (5), the time left; the lanterns faint in their places and the pointing hand in its circle on the middle one with ♥1", (p, data) =>
            {
                DesignApp app = Open(p, data, 0, RooftopRomanceGame.StartHearts);
                RooftopRegions r = RooftopRomanceScreen.Regions(p);
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(new[] { r.Info, r.Close, r.Logo, r.Bar, r.Timer, r.Caption, r.Hearts, r.Again }.All(b => b.Within(safe)), "the page's parts in the safe area");
                Expect(r.Hearts.Left > r.Bar.Right && Math.Abs(r.Hearts.CenterY - r.Bar.CenterY) < 1f, "the hearts' plaque beside the bar");
                Expect((Math.Abs(r.Scene.Width - p.Width) < 1f || Math.Abs(r.Scene.Height - p.Height) < 1f) && Math.Abs(r.Scene.Bottom - p.Height) < 1f, "the scene as a whole across the screen's width (whole and as tall on a wider screen), on its bottom");
                Expect(p.DrawnSprites.Contains(RooftopRomanceScreen.Day) == p.HasSprite(RooftopRomanceScreen.Day), "the owner's day");
                Expect(!p.Texts.Any(t => t.Text.StartsWith("Stage", StringComparison.Ordinal)), "no stage plaque on the bar");
                Expect(p.Slots.Contains("ui.minigame.rooftop.marker") && Shows(p, "1"), "the hand where the lanterns go, one heart");
                Expect(p.Slots.Contains("ui.minigame.rooftop.chest") && !p.DrawnSprites.Any(n => n.Contains("booster-", StringComparison.Ordinal)), "only chests on the bar (no booster icon drawn)");
                string chest = PainterBase.DecorPrefix + OwnerPictures.RooftopChest, grand = PainterBase.DecorPrefix + OwnerPictures.RooftopGrandChest;
                Expect(p.DrawnSprites.Contains(chest) == p.HasSprite(chest) && p.DrawnSprites.Contains(grand) == p.HasSprite(grand), "the owner's chests when the build carries them");
                Expect(p.DrawnSprites.Contains(RooftopRomanceScreen.HandPicture) == p.HasSprite(RooftopRomanceScreen.HandPicture), "the owner's glove");
                Expect(!Shows(p, PlaytestText.T("minigame.rooftop.again")), "no button");
                p.Slots.Clear();
                Run(app, p, 0.4f);
                Expect(p.Slots.Contains("ui.minigame.rooftop.sketch"), "the lanterns' sketch");
                Expect(!p.Slots.Contains("ui.minigame.rooftop.shadow"), "nothing on the terrace yet");
            });

            yield return new Fixture(642, "rooftop-appear", "The piano appearing a tenth of a second after its purchase (from 0.80 about its foot, coming down, fading in) over its rug, the lanterns in place with their shadows; no hand while it appears, the price −2 dropping from the hearts' plaque", (p, data) =>
            {
                DesignApp app = Open(p, data, 2, 6);
                Buy(p, app);
                Run(app, p, 0.04f);
                Expect(app.Rooftop.Game.Progress == 3 && app.Rooftop.Game.Hearts == 4, "the piano bought for two hearts");
                Expect(app.Rooftop.Busy(app.Now), "the purchase waits while it appears");
                Expect(app.Rooftop.Buy(app.Now) == RooftopBuy.Done && app.Rooftop.Game.Progress == 3 && app.Rooftop.Game.Hearts == 4, "a second purchase while it appears does nothing (the owner's rule)");
                p.Slots.Clear();
                Run(app, p, 0.05f);
                Expect(p.Slots.Contains("ui.minigame.rooftop.shadow") && !p.Slots.Contains("ui.minigame.rooftop.sketch"), "the shadows, no sketch while it appears");
                Expect(!p.Slots.Contains("ui.minigame.rooftop.marker"), "no hand while it appears");
                Expect(RooftopRomanceLook.Appear(app.Rooftop.Since(3, app.Now)).Scale < 1f, "the piano still growing");
            });

            yield return new Fixture(643, "rooftop-chapter", "The rose arch closing the first chapter: the bar's first chest reached with its check, Chapter 1 complete!, the next step's little trees faint by the arch", (p, data) =>
            {
                DesignApp app = Open(p, data, 4, 4);
                Buy(p, app);
                Run(app, p, RooftopRomanceLook.AppearSeconds + ProgressMotion.Seconds + 0.3f);
                Expect(app.Rooftop.Game.Progress == 5 && RooftopPlan.ChaptersDone(5) == 1, "the arch closes the first chapter");
                Expect(Shows(p, PlaytestText.F("minigame.rooftop.chapter", 1)), "Chapter 1 complete!");
            });

            yield return new Fixture(644, "rooftop-linen", "The tablecloth fading in over the table (the owner's step 10: the table kept under it while it appears, hidden once it has)", (p, data) =>
            {
                DesignApp app = Open(p, data, 9, 5);
                string table = RooftopRomanceScreen.Picture("rooftop-table");
                Buy(p, app);
                Run(app, p, RooftopRomanceLook.AppearSeconds + 0.1f);
                p.DrawnSprites.Clear();
                Run(app, p, 0.1f);
                Expect(!p.DrawnSprites.Contains(table), "the table gone once the linen is in");
                app.Rooftop.Set(9, 5, app.Now);
                Run(app, p, 0.1f);
                Buy(p, app);
                Run(app, p, 0.05f);
                p.DrawnSprites.Clear();
                Run(app, p, 0.2f);
                Expect(app.Rooftop.Game.Progress == RooftopScene.LinenStep, "the linen bought");
                Expect(p.DrawnSprites.Contains(table) == p.HasSprite(table), "the table under the linen while it appears");
            });

            yield return new Fixture(645, "rooftop-night", "Evening lights: the night fading in over the day under every object (the owner's 0.95 s: the garland, the moon and the windows come with it)", (p, data) =>
            {
                DesignApp app = Open(p, data, 16, 5);
                Buy(p, app);
                Run(app, p, 0.05f);
                Expect(app.Rooftop.Game.Progress == RooftopScene.NightStep && app.Rooftop.Busy(app.Now), "the night bought, appearing");
                Run(app, p, 0.6f);
                Expect(app.Rooftop.Busy(app.Now), "the purchase waits the night's 0.95 s");
                Expect(p.DrawnSprites.Contains(RooftopRomanceScreen.Night) == p.HasSprite(RooftopRomanceScreen.Night), "the owner's night");
                Run(app, p, 0.3f);
            });

            yield return new Fixture(646, "rooftop-short", "Too few hearts for the big rug: its price dimmed by the hand, the plaque and the hand shaking, a green plus on the plaque, Win levels to earn hearts!", (p, data) =>
            {
                DesignApp app = Open(p, data, 6, 1);
                RooftopRegions r = RooftopRomanceScreen.Regions(p);
                Tap(p, r.Hearts);
                Run(app, p, 0.1f);
                Expect(app.Rooftop.Game.Hearts == 1 + RooftopRomanceGame.TestHearts, "a tap on the short hearts gives ten (the prototype's test)");
                app.Rooftop.Set(6, 1, app.Now);
                Run(app, p, 0.1f);
                Buy(p, app);
                Run(app, p, 0.12f);
                Expect(app.Rooftop.Game.Progress == 6 && app.Rooftop.ShortAt >= 0f, "nothing bought, the card shaking");
                Expect(Shows(p, PlaytestText.T("minigame.rooftop.empty")), "Win levels to earn hearts!");
            });

            yield return new Fixture(647, "rooftop-done", "The terrace done by night after the grand chest's avatar was picked (Heart King, now the profile's avatar): the surprise on the table, The terrace is ready!, the grand chest reached, the prototype's cream Start over; opened again it shows at once as it was left", (p, data) =>
            {
                DesignApp app = Open(p, data, 18, 5);
                Buy(p, app);
                Run(app, p, 0.1f);
                Expect(!app.Rooftop.Choosing(app.Now), "the choice waits for the gift and the grand chest");
                Run(app, p, RooftopRomanceLook.AppearSeconds + ProgressMotion.Seconds + RooftopRomanceLook.ChoiceDelay + 0.4f);
                Expect(app.Rooftop.Game.Finished && app.Rooftop.Choosing(app.Now), "the surprise finishes the terrace, the avatar to pick");
                Expect(Shows(p, PlaytestText.T("minigame.rooftop.choice_title")) && !Shows(p, PlaytestText.T("minigame.rooftop.again")), "the choice before Start over");
                RooftopChoiceRegions c = RooftopRomanceScreen.ChoiceRegions(p);
                Tap(p, c.Button);
                Run(app, p, 0.1f);
                Expect(app.Rooftop.Game.ChoosesAvatar, "Choose waits for a pick");
                Tap(p, c.Avatars[1]);
                Run(app, p, 0.1f);
                Tap(p, c.Button);
                Run(app, p, 0.6f);
                string king = RooftopPlan.Avatars[1];
                Expect(app.Rooftop.Game.Avatar == king && app.Meta.Profile.Avatar.Id == king, "the Heart King picked, on the profile");
                Expect(Shows(p, PlaytestText.T("minigame.rooftop.ready")) && Shows(p, PlaytestText.T("minigame.rooftop.again")), "The terrace is ready!, Start over");
                DesignApp again = App(data);
                Expect(again.Rooftop.Game.Progress == RooftopPlan.LastStep && again.Rooftop.Game.Avatar == king && again.Rooftop.BoughtAt < 0f, "the progress and the pick kept in the data folder, shown at once");
            });

            yield return new Fixture(648, "rooftop-explainer", "Rooftop Romance's explainer: the bar lit (every chapter opens a chest), the hand lit where the next piece goes (tap it to build), the hearts' plaque lit (win levels to earn hearts)", (p, data) =>
            {
                DesignApp app = Open(p, data, 7, 8);
                // On every step (and once done) the captions stay apart from each other and from every lit part.
                for (int progress = 0; progress <= RooftopPlan.LastStep; progress++)
                {
                    app.Rooftop.Set(progress, 8, app.Now);
                    Explainer guide = RooftopRomanceScreen.Guide(p, app);
                    var blocks = guide.Items.Select(item => Explainers.Caption(p, item).Block).ToList();
                    Expect(guide.Items.Count == (progress == RooftopPlan.LastStep ? 2 : 3), "the hand's item only while a hand shows (" + progress + ")");
                    for (int i = 0; i < blocks.Count; i++)
                    {
                        for (int j = i + 1; j < blocks.Count; j++)
                        {
                            Expect(!Overlap(blocks[i], blocks[j]), "captions " + i + " and " + j + " apart at progress " + progress);
                        }

                        foreach (ExplainItem item in guide.Items)
                        {
                            foreach ((Box part, _, _, _) in item.Spots)
                            {
                                Expect(!Overlap(blocks[i], part), "caption " + i + " clear of the lit parts at progress " + progress);
                            }
                        }

                        Expect(guide.TapY > blocks[i].Bottom || guide.TapY < blocks[i].Top, "Tap to continue clear of caption " + i + " at progress " + progress);
                    }
                }

                app.Rooftop.Set(7, 8, app.Now);
                Run(app, p, 0.1f);
                Tap(p, RooftopRomanceScreen.Regions(p).Info);
                Run(app, p, 4.5f);
                Expect(app.IsOpen(Overlay.Explainer) && p.Slots.Contains("ui.explainer"), "the (i) opens the explainer");
            });

            yield return new Fixture(649, "rooftop-chest-tip", "A tap on the first chapter's chest three pieces in: its tooltip under it, 2 more pieces to earn: over its prizes joined by + (coins +50 and a booster ×1); a tap anywhere closes it", (p, data) =>
            {
                DesignApp app = Open(p, data, 3, 4);
                var chests = RooftopRomanceScreen.ChestsOf(p, app.Rooftop, app.Now);
                Expect(chests.Count == 2 && chests[0].Chapter == 0, "one chapter's chest in view and the grand one (the owner's)");
                Tap(p, chests[0].Box);
                Run(app, p, 0.1f);
                Expect(app.Rooftop.TipChest == 0, "the chest's tooltip opens");
                Tap(p, new Box(10f, p.Height * 0.8f, 60f, p.Height * 0.8f + 50f));
                Run(app, p, 0.1f);
                Expect(app.Rooftop.TipChest < 0 && app.Rooftop.Game.Progress == 3, "a tap anywhere closes it, buying nothing");
                Tap(p, chests[0].Box);
                p.Slots.Clear();
                Run(app, p, 0.4f);
                Expect(p.Slots.Contains("ui.minigame.rooftop.tip") && Shows(p, PlaytestText.F("minigame.rooftop.tip", 2)), "2 more pieces to earn:");
                Expect(Shows(p, "+50") && Shows(p, PlaytestText.F("offer.times", 1)), "its prizes");
            });

            yield return new Fixture(650, "rooftop-grand-tip", "The grand chest's tooltip twelve pieces in: 7 more pieces to finish the terrace and to earn:, over its five prizes joined by + (coins +500 and four boosters ×2) and the two avatars, 1 of 2", (p, data) =>
            {
                DesignApp app = Open(p, data, 12, 3);
                var chests = RooftopRomanceScreen.ChestsOf(p, app.Rooftop, app.Now);
                Tap(p, chests[chests.Count - 1].Box);
                p.Slots.Clear();
                Run(app, p, 0.4f);
                Expect(app.Rooftop.TipChest == RooftopPlan.Chapters.Count - 1, "the grand chest's tooltip");
                string[] lines = PlaytestText.F("minigame.rooftop.tip_final", 7).Split('|');
                Expect(lines.All(l => Shows(p, l)) && Shows(p, "+500"), "7 more pieces to finish the terrace, its prizes");
                Expect(Shows(p, PlaytestText.T("minigame.rooftop.one_of_two")) && p.Slots.Contains("ui.minigame.rooftop.choice"), "and the two avatars, 1 of 2");
            });

            yield return new Fixture(651, "rooftop-avatar-choice", "The grand chest's avatar to pick once the terrace is done (the owner's word: one or the other for 14 February): the card over the night terrace, the Heart Princess and the Heart King, the princess tapped in a green ring with the check, Choose", (p, data) =>
            {
                DesignApp app = Open(p, data, 18, 5);
                Buy(p, app);
                Run(app, p, RooftopRomanceLook.AppearSeconds + ProgressMotion.Seconds + RooftopRomanceLook.ChoiceDelay + 0.5f);
                RooftopChoiceRegions c = RooftopRomanceScreen.ChoiceRegions(p);
                Tap(p, c.Avatars[0]);
                p.Slots.Clear();
                Run(app, p, 0.4f);
                Expect(app.Rooftop.Picked == 0 && app.Rooftop.Game.ChoosesAvatar, "the princess picked, not taken yet");
                Expect(p.Slots.Contains("ui.minigame.rooftop.choice") && Shows(p, PlaytestText.T("minigame.rooftop.avatar.bloom_heart_princess_motion")) && Shows(p, PlaytestText.T("minigame.rooftop.avatar.sprig_heart_king_motion")), "both avatars with their names");
                Tap(p, new Box(4f, 4f, 40f, 40f));
                Run(app, p, 0.1f);
                Expect(app.Rooftop.Choosing(app.Now), "a tap beside the card does not close it: one must be taken");
            });
        }

        private static bool Overlap(Box a, Box b) => a.Left < b.Right && b.Left < a.Right && a.Top < b.Bottom && b.Top < a.Bottom;

        /// <summary>
        /// The whole assembly's video (<c>--rooftop-motion</c>): the empty terrace and the first chest's tooltip, then every step
        /// bought in turn as each one's objects land (the night's longer), to the surprise, and the grand chest's avatar picked, as half-size PNG frames at 30 a second into <paramref name="folder"/>.
        /// </summary>
        public static void RooftopMotionVideo(ContentSet content, string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "rooftop-motion");
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            CloseAll(app);
            app.OpenRooftop();
            app.Rooftop.Set(0, RooftopPlan.Total, app.Now);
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

            Shoot(1.2f);
            // The first chest's tooltip, then a tap anywhere closing it.
            Tap(p, RooftopRomanceScreen.ChestsOf(p, app.Rooftop, app.Now)[0].Box);
            Shoot(1.6f);
            Tap(p, new Box(20f, p.Height * 0.8f, 80f, p.Height * 0.8f + 60f));
            Shoot(0.4f);
            for (int step = 1; step <= RooftopPlan.LastStep; step++)
            {
                Tap(p, RooftopRomanceScreen.MarkerTouch(p, app.Rooftop.Game.Next));
                Shoot(step == RooftopScene.NightStep ? 1.6f : RooftopPlan.Closes(step) ? 1.9f : 0.9f);
            }

            // The grand chest's avatar: the princess tapped, then the king, then Choose.
            Shoot(0.6f);
            RooftopChoiceRegions c = RooftopRomanceScreen.ChoiceRegions(p);
            Tap(p, c.Avatars[0]);
            Shoot(0.7f);
            Tap(p, c.Avatars[1]);
            Shoot(0.7f);
            Tap(p, c.Button);
            Shoot(2f);
        }
    }
}
