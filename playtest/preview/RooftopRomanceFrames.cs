using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;
using SkiaSharp;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Rooftop Romance (the owner's scene of 2026-12-18; the plan's Bloom Makeover, catalogue game 23; frames 640–660): Home's
    /// dinner-for-two bubble opening the page, the empty terrace with the lanterns' sketch, the piano appearing, the first chapter's
    /// chest, the linen fading in over the table, the night fading in, too few hearts, the explainer and the chests' tooltips; and
    /// the finale (the owner's Makeover_Finale.md and his video): the whole of it to the done terrace, the open chest's rewards,
    /// the bar's fill and glint, the zoom, the black, the video with Skip, the chest waiting, its opening, a missing video with a
    /// restart before and after the opening, and a double Collect, a write failing after the credit and Watch Again (the reward
    /// credited once in every case); <c>--rooftop-motion</c> writes the whole assembly's and the finale's video frames.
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

            void Buy(SkiaPainter p, DesignApp app) => Tap(p, RooftopRomanceScreen.MarkerTouch(p, app.Rooftop, app.Rooftop.Game.Next));

            // The grand chest's reward as the save holds it: the coins, each booster's charges, the ledger's entries for it.
            (long Coins, int Extra, int Shuffle, int Return, int Burst, int Entries) Wallet(DesignApp app) =>
                (app.Meta.Economy.Petals, app.Meta.Save.Boosters.Get(BoosterKind.ExtraSlot), app.Meta.Save.Boosters.Get(BoosterKind.Shuffle),
                    app.Meta.Save.Boosters.Get(BoosterKind.Return), app.Meta.Save.Boosters.Get(BoosterKind.BloomBurst),
                    app.Meta.Save.Purchases.Ledger.Count(e => e.ProductId == RooftopPlan.GrandReward));

            void CreditedOnce((long Coins, int Extra, int Shuffle, int Return, int Burst, int Entries) before, DesignApp app, string why)
            {
                var after = Wallet(app);
                MakeoverChest g = RooftopPlan.Grand;
                Expect(after.Coins == before.Coins + g.Coins && after.Extra == before.Extra + g.Boosters.ExtraSlot && after.Shuffle == before.Shuffle + g.Boosters.Shuffle
                    && after.Return == before.Return + g.Boosters.Return && after.Burst == before.Burst + g.Boosters.BloomBurst && after.Entries == before.Entries + 1,
                    "the grand chest credited exactly once: " + why);
            }

            // The finale from the gift's purchase on a terrace at 18: the seconds since it.
            DesignApp Gift(SkiaPainter p, string data)
            {
                DesignApp app = Open(p, data, RooftopPlan.LastStep - 1, 10);
                Buy(p, app);
                Run(app, p, 0.05f);
                Expect(app.Rooftop.Game.Finished && app.Rooftop.Game.Finale == MakeoverFinale.Closed && app.Rooftop.FinaleAt > RooftopRomanceSession.Never, "the gift bought: the chest's right saved, closed, the finale on");
                return app;
            }

            void To(SkiaPainter p, DesignApp app, float seconds) => Run(app, p, Math.Max(0.01f, app.Rooftop.FinaleAt + seconds - app.Now));

            Silence Sound(DesignApp app) => (Silence)app.Sound;

            yield return new Fixture(640, "rooftop-home", "Home with Rooftop Romance's bubble (the owner's dinner for two) at the right under Lucky Mushrooms, the time left on it, opening the terrace", (p, data) =>
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Expect(ShowsBubble(p, OwnerPictures.RooftopBubble), "the owner's dinner for two when the build carries it");
                Box bubble = HomeScreen.BubbleBox(Home(p), app, "minigame:rooftop");
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(bubble.Width > 0f && bubble.Within(safe), "in the safe area");
                Expect(bubble.Top > HomeScreen.BubbleBox(Home(p), app, "minigame:lucky").Bottom - 1f, "under Lucky Mushrooms");
                Tap(p, bubble);
                Run(app, p, 0.3f);
                Expect(app.IsOpen(Overlay.MiniGameRooftop), "the bubble opens the terrace");
                Expect(app.Back() && app.IsOpen(Overlay.MiniGameRooftop) && !app.Rooftop.SketchOpen, "back closes the first entry's sketch first");
                Expect(app.Back() && app.Overlays.Count == 0, "then back to Home");
                RunTo(app, p, 1.5f);
            });

            yield return new Fixture(641, "rooftop-empty", "The empty terrace: the owner's day scene across the screen, the logo, the pink bar with only the chapters' chests and no plaque, the hearts' cream plaque beside it (5), the time left; the lanterns faint in their places and the pointing hand in its circle on the middle one with ♥1", (p, data) =>
            {
                DesignApp app = Open(p, data, 0, RooftopRomanceGame.StartHearts);
                MakeoverRegions r = RooftopRomanceScreen.Regions(p);
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(new[] { r.Info, r.Close, r.Logo, r.Bar, r.Timer, r.Caption, r.Plaque, r.Again }.All(b => b.Within(safe)), "the page's parts in the safe area");
                Expect(r.Plaque.Left > r.Bar.Right && Math.Abs(r.Plaque.CenterY - r.Bar.CenterY) < 1f, "the hearts' plaque beside the bar");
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
                Expect(app.Rooftop.Game.Progress == 3 && app.Rooftop.Game.Currency == 4, "the piano bought for two hearts");
                Expect(app.Rooftop.Busy(app.Now), "the purchase waits while it appears");
                Expect(app.Rooftop.Buy(app.Now) == MakeoverBuy.Done && app.Rooftop.Game.Progress == 3 && app.Rooftop.Game.Currency == 4, "a second purchase while it appears does nothing (the owner's rule)");
                p.Slots.Clear();
                Run(app, p, 0.05f);
                Expect(p.Slots.Contains("ui.minigame.rooftop.shadow") && !p.Slots.Contains("ui.minigame.rooftop.sketch"), "the shadows, no sketch while it appears");
                Expect(!p.Slots.Contains("ui.minigame.rooftop.marker"), "no hand while it appears");
                Expect(MakeoverLook.Appear(app.Rooftop.Since(3, app.Now)).Scale < 1f, "the piano still growing");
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
                MakeoverRegions r = RooftopRomanceScreen.Regions(p);
                Tap(p, r.Plaque);
                Run(app, p, 0.1f);
                Expect(app.Rooftop.Game.Currency == 1 + RooftopRomanceGame.TestHearts, "a tap on the short hearts gives ten (the prototype's test)");
                app.Rooftop.Set(6, 1, app.Now);
                Run(app, p, 0.1f);
                Buy(p, app);
                Run(app, p, 0.12f);
                Expect(app.Rooftop.Game.Progress == 6 && app.Rooftop.ShortAt >= 0f, "nothing bought, the card shaking");
                Expect(Shows(p, PlaytestText.T("minigame.rooftop.empty")), "Win levels to earn hearts!");
            });

            yield return new Fixture(647, "rooftop-done", "The whole finale to the done terrace (the owner's Makeover_Finale.md): the gift bought, the bar filled with its glint and the chest's pulse, the interface faded and the zoom, the black, his video with its sound to the end, the chest over its last frame blurred, opened, the Heart King picked, Collect (the reward credited once, the avatar on the profile) and Home, then, opened again, the done terrace by night with back and Watch Again", (p, data) =>
            {
                DesignApp app = Gift(p, data);
                var before = Wallet(app);
                Expect(app.Rooftop.Buy(app.Now) == MakeoverBuy.Done && app.Rooftop.Game.Currency == 10 - RooftopPlan.Price(RooftopPlan.LastStep), "no second purchase");
                p.Slots.Clear();
                Run(app, p, 0.05f);
                Expect(!p.Slots.Contains("ui.minigame.rooftop.marker"), "no hand");
                To(p, app, 1.9f);
                Expect(app.Rooftop.Stage(app.Now) == MakeoverStage.Sequence, "the sequence plays");
                To(p, app, 4.35f);
                Expect(app.Rooftop.Stage(app.Now) == MakeoverStage.Sequence && MakeoverFinaleLook.Black(app.Now - app.Rooftop.FinaleAt) > 0.5f, "going to black");
                Expect(!Sound(app).Tracks.Contains(RooftopRomanceSession.TrackName), "no sound before the video");
                To(p, app, 5.3f);
                Expect(app.Rooftop.Stage(app.Now) == MakeoverStage.Video && Sound(app).Tracks.LastOrDefault() == RooftopRomanceSession.TrackName, "the video from 5 s with its sound");
                p.Slots.Clear();
                To(p, app, 6.5f);
                Expect(!p.Slots.Contains("ui.minigame.rooftop.skip"), "no Skip in its first 2 s");
                To(p, app, 7.4f);
                Expect(p.Slots.Contains("ui.minigame.rooftop.skip"), "Skip after 2 s");
                To(p, app, MakeoverFinaleLook.VideoStart + RooftopFinaleLook.VideoSeconds + 0.2f);
                Expect(app.Rooftop.Stage(app.Now) == MakeoverStage.Chest && app.Rooftop.Ended && Sound(app).Tracks.LastOrDefault() == null, "the video ended: the chest's part, the sound stopped");
                p.DrawnSprites.Clear();
                Run(app, p, 0.2f);
                Expect(p.DrawnSprites.Contains(RooftopRomanceScreen.FramePicture(RooftopScene.FinaleFrames - 1)), "its last frame held");
                Run(app, p, MakeoverFinaleLook.ReadyAt);
                Expect(Shows(p, PlaytestText.T("minigame.rooftop.complete")) && Shows(p, PlaytestText.T("minigame.rooftop.tap_open")), "Event Complete!, Tap to Open");
                Tap(p, new Box(40f, p.Height * 0.85f, 120f, p.Height * 0.85f + 80f));
                Run(app, p, 0.1f);
                Expect(app.Rooftop.Game.Finale == MakeoverFinale.Opened, "a tap anywhere opens it");
                Run(app, p, MakeoverFinaleLook.CollectAt(MakeoverFinaleLook.Count(RooftopPlan.Grand)) + 0.4f);
                MakeoverFinaleRegions f = RooftopRomanceScreen.FinaleRegions(p, RooftopPlan.Grand);
                Tap(p, f.Collect);
                Run(app, p, 0.1f);
                Expect(app.Rooftop.Game.Finale == MakeoverFinale.Opened && Wallet(app).Entries == before.Entries, "Collect waits for an avatar");
                Tap(p, f.Avatars[1]);
                Run(app, p, 0.1f);
                Tap(p, f.Collect);
                Run(app, p, 0.1f);
                string king = RooftopPlan.Avatars[1];
                Expect(app.Rooftop.Game.Finale == MakeoverFinale.Completed && app.Meta.Profile.Avatar.Id == king, "collected: the Heart King on the profile");
                CreditedOnce(before, app, "Collect");
                Run(app, p, MemoryLaneLook.LongestHold + MemoryLaneLook.FlightSeconds + 0.2f);
                Expect(app.Screen == Design.Screen.Home && app.Overlays.Count == 0 && app.Memory.Flying == null, "then Home, its picture in the profile (frames 869 to 872)");
                app.OpenRooftop();
                Run(app, p, 0.6f);
                Expect(app.Rooftop.Stage(app.Now) == MakeoverStage.Terrace && Shows(p, PlaytestText.T("minigame.rooftop.watch")) && Shows(p, PlaytestText.T("minigame.rooftop.ready")), "the done terrace, Watch Again");
                DesignApp again = App(data);
                again.OpenRooftop();
                Run(again, p, 0.3f);
                Expect(again.Rooftop.Game.Finale == MakeoverFinale.Completed && again.Rooftop.Stage(again.Now) == MakeoverStage.Terrace, "opened again: the terrace without the chest");
                CreditedOnce(before, again, "after a restart");
                Run(app, p, 0.2f);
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
                    Expect(guide.Items.Count == (progress == RooftopPlan.LastStep ? 3 : 4), "the magnifier's, and the hand's item only while a hand shows (" + progress + ")");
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
                                Expect(!Overlap(blocks[i], part), "caption " + i + " clear of the lit parts at progress " + progress + " " + blocks[i] + " vs " + part + " n" + guide.Items.Count);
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

            yield return new Fixture(651, "rooftop-rewards", "The grand chest open (the page opened on it: the same rewards at once): Event Complete!, the four boosters ×2 and 500 coins, Pick your Valentine's avatar over the Heart Princess (tapped, in a green ring with the check) and the Heart King, Collect", (p, data) =>
            {
                DesignApp app = Open(p, data, 0, 5);
                app.Rooftop.Set(RooftopPlan.LastStep, 5, app.Now, MakeoverFinale.Opened);
                Run(app, p, 0.2f);
                Expect(app.Rooftop.Stage(app.Now) == MakeoverStage.Chest && app.Rooftop.CollectShown(app.Now), "the open chest's rewards and Collect at once");
                MakeoverFinaleRegions f = RooftopRomanceScreen.FinaleRegions(p, RooftopPlan.Grand);
                Tap(p, f.Avatars[0]);
                p.Slots.Clear();
                Run(app, p, 0.4f);
                Expect(app.Rooftop.Game.Avatar == RooftopPlan.Avatars[0] && app.Rooftop.Game.CanCollect, "the princess picked, Collect ready");
                Expect(p.Slots.Contains("ui.minigame.rooftop.choice") && p.Slots.Contains("ui.minigame.rooftop.reward") && Shows(p, "500") && Shows(p, PlaytestText.F("offer.times", 2)), "the rewards");
                Expect(Shows(p, PlaytestText.T("minigame.rooftop.avatar.bloom_heart_princess_motion")) && Shows(p, PlaytestText.T("minigame.rooftop.avatar.sprig_heart_king_motion")), "both avatars with their names");
                Expect(Shows(p, PlaytestText.T("minigame.rooftop.pick")) && Shows(p, PlaytestText.T("minigame.rooftop.collect")), "the line and Collect");
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(f.Rewards.Concat(f.Avatars).Append(f.Collect).Append(f.Title).All(b => b.Within(safe.Inset(-1f))), "in the safe area");
                Expect(RooftopRomanceGame.Parse(File.ReadAllLines(Path.Combine(data, "rooftop-romance.txt"))).Avatar == RooftopPlan.Avatars[0], "the pick written");
            });

            yield return new Fixture(652, "rooftop-finale-fill", "The finale at 1.9 s: the gift in place, the bar filled to the end with its gold glint sweeping, the grand chest grown toward 120 %, still closed", (p, data) =>
            {
                DesignApp app = Gift(p, data);
                To(p, app, 1.4f);
                p.Slots.Clear();
                To(p, app, 1.9f);
                Expect(p.Slots.Contains("ui.minigame.rooftop.glint") && p.Slots.Contains("ui.minigame.rooftop.progress"), "the glint along the bar");
                Expect(MakeoverFinaleLook.Pulse(app.Now - app.Rooftop.FinaleAt) >= 1f, "the chest's pulse");
                Expect(!p.Slots.Contains("ui.minigame.rooftop.marker") && !Shows(p, PlaytestText.T("minigame.rooftop.ready")), "no hand, no caption");
                Expect(app.Rooftop.Game.Finale == MakeoverFinale.Closed, "the chest still closed");
            });

            yield return new Fixture(653, "rooftop-finale-zoom", "The finale at 3.2 s: the interface gone, the done terrace by night zooming in (4 % by 4 s)", (p, data) =>
            {
                DesignApp app = Gift(p, data);
                To(p, app, 3.2f);
                Expect(MakeoverFinaleLook.UiAlpha(app.Now - app.Rooftop.FinaleAt) < 0.01f && MakeoverFinaleLook.ZoomAt(app.Now - app.Rooftop.FinaleAt) > 1.01f, "the interface faded, the zoom on");
                MakeoverRegions r = RooftopRomanceScreen.Regions(p);
                Tap(p, r.Close);
                Run(app, p, 0.05f);
                Expect(app.IsOpen(Overlay.MiniGameRooftop), "nothing taps while the finale plays");
            });

            yield return new Fixture(654, "rooftop-finale-black", "The finale at 4.8 s: the black (in 0.4 s, held 0.2 s) going off the video's first frame", (p, data) =>
            {
                DesignApp app = Gift(p, data);
                To(p, app, 4.4f);
                p.DrawnSprites.Clear();
                To(p, app, 4.8f);
                Expect(p.DrawnSprites.Contains(RooftopRomanceScreen.FramePicture(0)), "the video's first frame under the black");
                Expect(app.Rooftop.Stage(app.Now) == MakeoverStage.Sequence, "before the video plays");
            });

            yield return new Fixture(655, "rooftop-finale-video", "The owner's video 4 s in (the heroes' date on the done terrace), its sound playing, Skip at the top right", (p, data) =>
            {
                DesignApp app = Gift(p, data);
                To(p, app, 8.6f);
                p.DrawnSprites.Clear();
                p.Slots.Clear();
                To(p, app, 9f);
                Expect(p.Slots.Contains("ui.minigame.rooftop.skip") && Shows(p, PlaytestText.T("minigame.rooftop.skip")), "Skip");
                Expect(p.DrawnSprites.Any(n => n.StartsWith(PainterBase.HeroMotionPrefix + "rooftop-finale-", StringComparison.Ordinal) && n != RooftopRomanceScreen.FramePicture(0)), "the video playing");
                Expect(app.Rooftop.TrackOn && Sound(app).Tracks.LastOrDefault() == RooftopRomanceSession.TrackName, "its sound");
            });

            yield return new Fixture(656, "rooftop-finale-chest", "Skipped: the still with the heroes blurred and darkened by 60 %, the closed grand chest in gold rays, Event Complete!, Tap to Open", (p, data) =>
            {
                DesignApp app = Gift(p, data);
                To(p, app, 7.6f);
                Tap(p, RooftopRomanceScreen.SkipBox(p, app.Rooftop));
                Run(app, p, 0.05f);
                Expect(app.Rooftop.Stage(app.Now) == MakeoverStage.Chest && !app.Rooftop.Ended && !app.Rooftop.TrackOn && Sound(app).Tracks.LastOrDefault() == null, "Skip: the chest, the sound stopped");
                p.DrawnSprites.Clear();
                Run(app, p, MakeoverFinaleLook.ReadyAt + 0.4f);
                Expect(p.DrawnSprites.Contains(RooftopRomanceScreen.Still) == p.HasSprite(RooftopRomanceScreen.Still), "the still with the heroes");
                Expect(p.DrawnSprites.Contains(RooftopRomanceScreen.Blurred) == p.HasSprite(RooftopRomanceScreen.Blurred), "blurred");
                Expect(Shows(p, PlaytestText.T("minigame.rooftop.complete")) && Shows(p, PlaytestText.T("minigame.rooftop.tap_open")) && app.Rooftop.Game.Finale == MakeoverFinale.Closed, "waiting for a tap");
                Expect(RooftopRomanceGame.Parse(File.ReadAllLines(Path.Combine(data, "rooftop-romance.txt"))).Finale == MakeoverFinale.Closed, "the chest's right written");
            });

            yield return new Fixture(657, "rooftop-finale-open", "The tap: the grand chest shaken and bursting into light, its first rewards flying out", (p, data) =>
            {
                DesignApp app = Open(p, data, 0, 5);
                app.Rooftop.Set(RooftopPlan.LastStep, 5, app.Now, MakeoverFinale.Closed);
                Run(app, p, MakeoverFinaleLook.EnterSeconds + 0.3f);
                Expect(app.Rooftop.Stage(app.Now) == MakeoverStage.Chest && app.Rooftop.Game.Finale == MakeoverFinale.Closed, "the closed chest");
                Tap(p, new Box(p.Width * 0.5f, p.Height * 0.5f, p.Width * 0.5f + 40f, p.Height * 0.5f + 40f));
                Run(app, p, 0.05f);
                Expect(app.Rooftop.Game.Finale == MakeoverFinale.Opened && app.Rooftop.OpenAt > RooftopRomanceSession.Never, "opened and written");
                p.Slots.Clear();
                Run(app, p, MakeoverFinaleLook.BurstAt + 0.35f);
                Expect(p.Slots.Contains("ui.minigame.rooftop.reward"), "the rewards coming out");
                Expect(!app.Rooftop.CollectShown(app.Now), "Collect after them");
            });

            yield return new Fixture(658, "rooftop-finale-restore", "No video in the build and a restart before the opening: the still with the heroes in the video's place, the closed chest found again on the next launch (opened, a restart then finds the same rewards with Collect); nothing credited until Collect", (p, data) =>
            {
                DesignApp app = Open(p, data, RooftopPlan.LastStep - 1, 10);
                app.Rooftop.VideoMissing = true;
                var before = Wallet(app);
                Buy(p, app);
                Run(app, p, 0.05f);
                p.DrawnSprites.Clear();
                To(p, app, 4.8f);
                Expect(!p.DrawnSprites.Any(n => n.StartsWith(PainterBase.HeroMotionPrefix + "rooftop-finale-", StringComparison.Ordinal)), "no video frame");
                Expect(p.DrawnSprites.Contains(RooftopRomanceScreen.Still) == p.HasSprite(RooftopRomanceScreen.Still), "the still in its place");
                To(p, app, 5.2f);
                Expect(app.Rooftop.Stage(app.Now) == MakeoverStage.Chest && !Sound(app).Tracks.Contains(RooftopRomanceSession.TrackName), "straight on to the chest, no sound");
                // A restart before the opening: the closed chest again.
                DesignApp next = App(data);
                next.OpenRooftop();
                next.Rooftop.VideoMissing = true;
                Run(next, p, 0.2f);
                Expect(next.Rooftop.Game.Finale == MakeoverFinale.Closed && next.Rooftop.Stage(next.Now) == MakeoverStage.Chest, "the closed chest restored");
                Run(next, p, MakeoverFinaleLook.EnterSeconds + 0.2f);
                Tap(p, new Box(60f, p.Height * 0.3f, 120f, p.Height * 0.3f + 60f));
                Run(next, p, 0.2f);
                Expect(next.Rooftop.Game.Finale == MakeoverFinale.Opened, "opened");
                // A restart after the opening: the same rewards with Collect.
                DesignApp third = App(data);
                third.OpenRooftop();
                Run(third, p, 0.2f);
                Expect(third.Rooftop.Game.Finale == MakeoverFinale.Opened && third.Rooftop.Game.Chest == RooftopPlan.Grand && third.Rooftop.CollectShown(third.Now), "the open chest restored with Collect");
                var now = Wallet(third);
                Expect(now.Coins == before.Coins && now.Entries == before.Entries, "nothing credited before Collect");
                // The frame: the restored closed chest.
                DesignApp shown = App(data);
                shown.Rooftop.Set(RooftopPlan.LastStep, 0, shown.Now, MakeoverFinale.Closed);
                DesignApp last = App(data);
                last.OpenRooftop();
                last.Rooftop.VideoMissing = true;
                Run(last, p, MakeoverFinaleLook.EnterSeconds + 0.6f);
                Expect(last.Rooftop.Stage(last.Now) == MakeoverStage.Chest && Shows(p, PlaytestText.T("minigame.rooftop.tap_open")), "the closed chest waits after a restart");
            });

            yield return new Fixture(659, "rooftop-finale-once", "Exactly once (the owner's checks): the player save failing to write on Collect (the chest stays open with the retry note, nothing completed off the unsaved credit), the retry with the same key once the save writes, a double tap, the terrace file failing after the credit and a restart (the ledger's entry completes it, nothing paid again); then Watch Again: the black, the video with its sound and Skip", (p, data) =>
            {
                DesignApp app = Open(p, data, 0, 5);
                app.Rooftop.Set(RooftopPlan.LastStep, 5, app.Now, MakeoverFinale.Opened);
                Run(app, p, 0.2f);
                var before = Wallet(app);
                MakeoverFinaleRegions f = RooftopRomanceScreen.FinaleRegions(p, RooftopPlan.Grand);
                Tap(p, f.Avatars[1]);
                Run(app, p, 0.1f);
                // The player save cannot be written (its temporary file's place taken by a folder).
                string blocker = Path.Combine(data, SaveService.FolderName, SaveService.FileName + ".tmp");
                Directory.CreateDirectory(blocker);
                Tap(p, f.Collect);
                Run(app, p, 0.1f);
                Expect(app.Rooftop.Game.Finale == MakeoverFinale.Opened && app.Rooftop.FailedAt > RooftopRomanceSession.Never, "the write failed: the chest stays open");
                Run(app, p, 0.3f);
                Expect(app.Rooftop.Game.Finale == MakeoverFinale.Opened && Shows(p, PlaytestText.T("minigame.rooftop.retry")), "never completed off the unsaved credit; the retry note");
                Tap(p, f.Collect);
                Run(app, p, 0.1f);
                Expect(app.Rooftop.Game.Finale == MakeoverFinale.Opened, "still not written: still open");
                CreditedOnce(before, app, "held once in memory across the failed tries");
                string? promised = app.Rooftop.Game.Avatar;
                Tap(p, f.Avatars[0]);
                Run(app, p, 0.1f);
                Expect(app.Rooftop.Game.Avatar == promised, "no other avatar meanwhile: that one is already held");
                // The save writes again; the terrace's own file fails; Collect tapped twice in one frame.
                Directory.Delete(blocker);
                app.Rooftop.FailWrites = true;
                Tap(p, f.Collect);
                Tap(p, f.Collect);
                Run(app, p, 0.05f);
                Tap(p, f.Collect);
                Run(app, p, 0.05f);
                Expect(app.Rooftop.Game.Finale == MakeoverFinale.Completed, "the retry with the same key completes it");
                CreditedOnce(before, app, "a retry and a double Collect");
                Expect(RooftopRomanceGame.Parse(File.ReadAllLines(Path.Combine(data, "rooftop-romance.txt"))).Finale == MakeoverFinale.Opened, "the terrace's file not written (its write failed)");
                DesignApp next = App(data);
                CreditedOnce(before, next, "on disk once");
                next.OpenRooftop();
                Run(next, p, 0.3f);
                Expect(next.Rooftop.Game.Finale == MakeoverFinale.Completed && next.Rooftop.Stage(next.Now) == MakeoverStage.Terrace, "the restart finds the ledger's entry: completed");
                CreditedOnce(before, next, "after the failed write and a restart");
                // Watch Again: back to the terrace without the chest.
                Run(next, p, 0.4f);
                Tap(p, RooftopRomanceScreen.Regions(p).Again);
                Run(next, p, 0.1f);
                Expect(next.Rooftop.Stage(next.Now) == MakeoverStage.Watch, "Watch Again");
                Run(next, p, MakeoverFinaleLook.WatchVideo + 0.3f);
                Expect(Sound(next).Tracks.LastOrDefault() == RooftopRomanceSession.TrackName, "the video with its sound");
                Run(next, p, MakeoverFinaleLook.SkipAfter + 0.2f);
                Tap(p, RooftopRomanceScreen.SkipBox(p, next.Rooftop));
                Run(next, p, MakeoverFinaleLook.BackSeconds + 0.2f);
                Expect(next.Rooftop.Stage(next.Now) == MakeoverStage.Terrace && next.Rooftop.Game.Finale == MakeoverFinale.Completed && Sound(next).Tracks.LastOrDefault() == null, "Skip: back to the terrace, no chest, the sound stopped");
                CreditedOnce(before, next, "after Watch Again");
                Tap(p, RooftopRomanceScreen.Regions(p).Again);
                Run(next, p, MakeoverFinaleLook.WatchVideo + MakeoverFinaleLook.SkipAfter + 0.6f);
            });

            yield return new Fixture(660, "rooftop-choice", "The player picks what to build (the owner's word of 2026-12-19): five hands on the empty terrace (the lanterns, the piano's rug, the arch, the big rug, the cake cart), the arch built first, then the big rug: the trees and the petals by the arch, the chairs, the table and the balloons on the rug get their hands, the table's linen not yet", (p, data) =>
            {
                DesignApp app = Open(p, data, 0, 30);
                MakeoverGame game = app.Rooftop.Game;
                Expect(game.Available.SequenceEqual(new[] { 1, 2, 5, 7, 14 }), "the lanterns, both rugs, the arch and the cart from the start");
                var markers = RooftopRomanceLook.Markers(RooftopRomanceScreen.Regions(p), game.Available);
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                for (int i = 0; i < markers.Count; i++)
                {
                    Expect(markers[i].Touch.Within(safe.Inset(-1f)), "hand " + markers[i].Step + " in the safe area");
                    for (int j = i + 1; j < markers.Count; j++)
                    {
                        Expect(!Overlap(markers[i].Touch, markers[j].Touch), "hands " + markers[i].Step + " and " + markers[j].Step + " apart");
                    }
                }

                Expect(app.Rooftop.Buy(app.Now, 9) == MakeoverBuy.Locked && game.Currency == 30, "the table waits for its rug");
                Tap(p, RooftopRomanceScreen.MarkerTouch(p, app.Rooftop, 5));
                Run(app, p, RooftopRomanceLook.AppearSeconds + 0.5f);
                Expect(game.IsBuilt(5) && !game.IsBuilt(1) && game.Progress == 1 && game.Currency == 30 - RooftopPlan.Price(5), "the arch built first, for its price");
                Expect(game.Available.Contains(6) && game.Available.Contains(16), "the trees and the petals by the arch now");
                Tap(p, RooftopRomanceScreen.MarkerTouch(p, app.Rooftop, 7));
                Run(app, p, RooftopRomanceLook.AppearSeconds + 0.6f);
                Expect(game.IsBuilt(7) && new[] { 8, 9, 15 }.All(game.Available.Contains) && !game.Available.Contains(10), "the chairs, the table and the balloons on the rug; the linen waits for the table");
                RooftopRomanceGame back = RooftopRomanceGame.Parse(File.ReadAllLines(Path.Combine(data, "rooftop-romance.txt")));
                Expect(back.Built == game.Built && back.Progress == 2, "the pieces built kept");
                markers = RooftopRomanceLook.Markers(RooftopRomanceScreen.Regions(p), game.Available);
                for (int i = 0; i < markers.Count; i++)
                {
                    for (int j = i + 1; j < markers.Count; j++)
                    {
                        Expect(!Overlap(markers[i].Touch, markers[j].Touch), "hands " + markers[i].Step + " and " + markers[j].Step + " apart");
                    }
                }

                p.Slots.Clear();
                Run(app, p, 0.4f);
                Expect(p.Slots.Contains("ui.minigame.rooftop.marker") && p.Slots.Contains("ui.minigame.rooftop.sketch"), "the hands and the pieces' sketches");
            });

            yield return new Fixture(661, "rooftop-sketch-first", "The first entry (the owner's word and sketch of 2026-12-21): the page darkened, the owner's pencil sketch of the finished terrace in the light wooden frame with the cream mat and the red pin, the note under it; shown once (the mark written in rooftop-romance.txt); back closes it, the page staying", (p, data) =>
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Tap(p, HomeScreen.BubbleBox(Home(p), app, "minigame:rooftop"));
                Run(app, p, 0.2f);
                Expect(app.Rooftop.SketchOpen, "the sketch on the first entry");
                Expect(app.Rooftop.Game.HasFlag(MakeoverLook.SketchSeen), "the mark written");
                Expect(app.Back() && app.IsOpen(Overlay.MiniGameRooftop) && !app.Rooftop.SketchOpen, "back closes it first");
                Run(app, p, 0.4f);
                Expect(app.Back() && app.Overlays.Count == 0, "then back to Home");
                RunTo(app, p, 1.5f);
                Tap(p, HomeScreen.BubbleBox(Home(p), app, "minigame:rooftop"));
                Run(app, p, 0.3f);
                Expect(app.IsOpen(Overlay.MiniGameRooftop) && !app.Rooftop.SketchOpen, "the next entry opens on the terrace");
                // The frame: a fresh terrace's first entry again.
                File.Delete(Path.Combine(data, "rooftop-romance.txt"));
                File.Delete(Path.Combine(data, "rooftop-romance.txt.bak"));
                DesignApp first = App(data);
                RunTo(first, p, 1.5f);
                Tap(p, HomeScreen.BubbleBox(Home(p), first, "minigame:rooftop"));
                p.Slots.Clear();
                p.Texts.Clear();
                Run(first, p, 0.6f);
                Expect(first.Rooftop.SketchOpen && p.Slots.Contains("ui.minigame.rooftop.preview"), "the card");
                Expect(p.DrawnSprites.Contains(RooftopRomanceScreen.SketchPicture) == p.HasSprite(RooftopRomanceScreen.SketchPicture), "the owner's sketch");
                Expect(Shows(p, PlaytestText.T("minigame.rooftop.sketch_note").Split('|')[0]), "the note under it");
            });

            yield return new Fixture(662, "rooftop-magnifier", "The footer (the owner's word of 2026-12-21, as Earth Day's): the red back at the left, the time in the middle, (i) and the magnifier at the right; the magnifier on a terrace half built opens the sketch's card, a tap anywhere closes it, building nothing", (p, data) =>
            {
                DesignApp app = Open(p, data, 9, 8);
                MakeoverRegions r = RooftopRomanceScreen.Regions(p);
                Expect(new[] { r.Close, r.Timer, r.Info, MakeoverLook.Magnifier(r) }.All(b => b.Top >= r.Footer.Top), "the back, the time, (i) and the magnifier in the footer");
                Expect(r.Close.Right < r.Timer.Left && r.Timer.Right < r.Info.Left && r.Info.Right < MakeoverLook.Magnifier(r).Left, "in a row");
                Expect(p.Slots.Contains("ui.minigame.rooftop.back") && p.Slots.Contains("ui.minigame.rooftop.band") && p.Slots.Contains("ui.minigame.rooftop.magnifier"), "the red back, the band and the magnifier");
                int built = app.Rooftop.Game.Built;
                Tap(p, MakeoverLook.Magnifier(r));
                Run(app, p, 0.5f);
                Expect(app.Rooftop.SketchOpen, "the magnifier opens the sketch");
                Tap(p, RooftopRomanceScreen.MarkerTouch(p, app.Rooftop, app.Rooftop.Game.Next));
                Run(app, p, 0.1f);
                Expect(!app.Rooftop.SketchOpen && app.Rooftop.Game.Built == built, "a tap closes it, building nothing");
                Tap(p, MakeoverLook.Magnifier(r));
                p.Slots.Clear();
                Run(app, p, 0.6f);
                Expect(app.Rooftop.SketchOpen && p.Slots.Contains("ui.minigame.rooftop.preview"), "open again");
            });
        }

        internal static bool Overlap(Box a, Box b) => a.Left < b.Right && b.Left < a.Right && a.Top < b.Bottom && b.Top < a.Bottom;

        /// <summary>
        /// The whole assembly's video (<c>--rooftop-motion</c>): the empty terrace and the first chest's tooltip, then every step
        /// bought in turn as each one's objects land (the night's longer), to the surprise, and the finale (the owner's video to its
        /// end, the chest opened, the Heart King picked, Collect), as half-size PNG frames at 30 a second into <paramref name="folder"/>
        /// (the finale's sound starts with the frame <see cref="RooftopMotionSoundFrame"/>, for the owner's video file).
        /// </summary>
        public static int RooftopMotionSoundFrame { get; private set; }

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
            for (int step = 1; step < RooftopPlan.LastStep; step++)
            {
                Tap(p, RooftopRomanceScreen.MarkerTouch(p, app.Rooftop, app.Rooftop.Game.Next));
                Shoot(step == RooftopScene.NightStep ? 1.6f : RooftopPlan.Closes(step) ? 1.9f : 0.9f);
            }

            Tap(p, RooftopRomanceScreen.MarkerTouch(p, app.Rooftop, app.Rooftop.Game.Next));
            RooftopMotionSoundFrame = n + (int)Math.Round(MakeoverFinaleLook.VideoStart / Frame);

            // The finale: the sequence, the owner's video to its end, the chest, its opening, the king picked, Collect, the done terrace.
            Shoot(MakeoverFinaleLook.VideoStart + RooftopFinaleLook.VideoSeconds - 0.9f);
            Shoot(MakeoverFinaleLook.ReadyAt + 0.6f);
            Tap(p, new Box(40f, p.Height * 0.85f, 120f, p.Height * 0.85f + 80f));
            Shoot(MakeoverFinaleLook.CollectAt(MakeoverFinaleLook.Count(RooftopPlan.Grand)) + 0.5f);
            MakeoverFinaleRegions f = RooftopRomanceScreen.FinaleRegions(p, RooftopPlan.Grand);
            Tap(p, f.Avatars[0]);
            Shoot(0.6f);
            Tap(p, f.Avatars[1]);
            Shoot(0.8f);
            Tap(p, f.Collect);
            Shoot(2.2f);
        }
    }
}
