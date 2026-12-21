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
    /// Earth Day (the owner's makeover pack of 2026-12-20, the park for 22 April; frames 780–799): Home's planet-in-leaves bubble, the
    /// sketch on the first entry, the littered park with the hand and the hint ring, the litter tapped away, too few shovels, the
    /// fence's boards dropping, the pond filling and its water flowing, the tulips growing, a chapter's chest, its tooltip, the lotus
    /// opening into the finale (the bar's glint, the video with its sound and Skip, the chest waiting, its rewards, Collect credited
    /// once, the done park with Watch Again), the explainer, the sketch through the magnifier and several hands at once;
    /// <c>--earthday-motion</c> writes the whole park's and the finale's video frames.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> EarthDay(ContentSet content)
        {
            DesignApp App(string data)
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
                CloseAll(app);
                return app;
            }

            ReferenceHomeRegions Home(SkiaPainter p) => ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));

            // The page opened from its bubble (the first entry's sketch closed by the jump) at <progress> pieces with <shovels>.
            DesignApp Open(SkiaPainter p, string data, int progress, int shovels)
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Tap(p, HomeScreen.BubbleBox(Home(p), app, EarthDayScreen.BubbleKey));
                Run(app, p, 0.3f);
                Expect(app.IsOpen(Overlay.MiniGameEarthDay), "the planet bubble opens Earth Day");
                app.EarthDay.Set(progress, shovels, app.Now);
                Run(app, p, 0.1f);
                Expect(!app.EarthDay.SketchOpen, "the jump closes the sketch");
                return app;
            }

            void Buy(SkiaPainter p, DesignApp app, int step)
            {
                Box touch = MakeoverScreen.MarkerTouch(p, app.EarthDay, step);
                Expect(touch.Width > 0f, "a hand on step " + step);
                Tap(p, touch);
            }

            // A tap in the middle of a cleanup item on the page (as a finger would, with whatever lies on top of it).
            Box Item(SkiaPainter p, string id)
            {
                (float x, float y) = EarthDayScreen.ItemOnPage(EarthDayScreen.Regions(p), id);
                return Box.FromCenter(x, y, 2f, 2f);
            }

            (long Coins, int Extra, int Shuffle, int Return, int Burst, int Entries) Wallet(DesignApp app) =>
                (app.Meta.Economy.Petals, app.Meta.Save.Boosters.Get(BoosterKind.ExtraSlot), app.Meta.Save.Boosters.Get(BoosterKind.Shuffle),
                    app.Meta.Save.Boosters.Get(BoosterKind.Return), app.Meta.Save.Boosters.Get(BoosterKind.BloomBurst),
                    app.Meta.Save.Purchases.Ledger.Count(e => e.ProductId == EarthDayPlan.Plan.GrandReward));

            void CreditedOnce((long Coins, int Extra, int Shuffle, int Return, int Burst, int Entries) before, DesignApp app, string why)
            {
                var after = Wallet(app);
                MakeoverChest g = EarthDayPlan.Grand;
                Expect(after.Coins == before.Coins + g.Coins && after.Extra == before.Extra + g.Boosters.ExtraSlot && after.Shuffle == before.Shuffle + g.Boosters.Shuffle
                    && after.Return == before.Return + g.Boosters.Return && after.Burst == before.Burst + g.Boosters.BloomBurst && after.Entries == before.Entries + 1,
                    "the grand chest credited exactly once: " + why);
            }

            // The finale from the lotus's purchase on a park at 18.
            DesignApp Lotus(SkiaPainter p, string data)
            {
                DesignApp app = Open(p, data, EarthDayPlan.LastStep - 1, 10);
                Buy(p, app, EarthDayPlan.LastStep);
                Run(app, p, 0.05f);
                Expect(app.EarthDay.Game.Finished && app.EarthDay.Game.Finale == MakeoverFinale.Closed && app.EarthDay.FinaleAt > MakeoverSession.Never, "the lotus bought: the chest's right saved, closed, the finale on");
                return app;
            }

            void To(SkiaPainter p, DesignApp app, float seconds) => Run(app, p, Math.Max(0.01f, app.EarthDay.FinaleAt + seconds - app.Now));

            Silence Sound(DesignApp app) => (Silence)app.Sound;

            MakeoverGame Saved(string data) => MakeoverGame.Parse(EarthDayPlan.Plan, File.ReadAllLines(Path.Combine(data, "earth-day.txt")));

            yield return new Fixture(780, "earthday-home", "Home with Earth Day's bubble (the owner's globe, bouncing and turning once round every few seconds) at the left under Flower Pop (on a short screen first in the column beside it), the time left on it, opening the park; back closes the first entry's sketch, then the page", (p, data) =>
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                string picture = PainterBase.DecorPrefix + OwnerPictures.EarthDayBubble;
                Expect(p.DrawnSprites.Contains(picture) == p.HasSprite(picture), "the owner's globe when the build carries it");
                Expect(p.Slots.Contains("ui.home.bubble.earthday"), "the bubble's slot");
                Box bubble = HomeScreen.BubbleBox(Home(p), app, EarthDayScreen.BubbleKey);
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(bubble.Width > 0f && bubble.Within(safe), "in the safe area");
                Box flowers = HomeScreen.BubbleBox(Home(p), app, "minigame:flowerpop");
                Expect(bubble.Top > flowers.Bottom - 1f || bubble.Left > flowers.Right - 1f, "under Flower Pop (or first in the column beside it on a short screen)");
                Tap(p, bubble);
                Run(app, p, 0.3f);
                Expect(app.IsOpen(Overlay.MiniGameEarthDay), "the bubble opens the park");
                Expect(app.Back() && app.IsOpen(Overlay.MiniGameEarthDay) && !app.EarthDay.SketchOpen, "back closes the first entry's sketch first");
                Expect(app.Back() && app.Overlays.Count == 0, "then back to Home");
                RunTo(app, p, 1.5f);
            });

            yield return new Fixture(781, "earthday-sketch-first", "The first entry: the owner's sketch of the finished park fading in over the scene, the logo and the close over it, How the park will look and Tap to return to the park on the dark pill; shown once (the mark written in earth-day.txt), the next entry opening on the park", (p, data) =>
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Tap(p, HomeScreen.BubbleBox(Home(p), app, EarthDayScreen.BubbleKey));
                p.Slots.Clear();
                Run(app, p, 0.5f);
                Expect(app.EarthDay.SketchOpen && p.Slots.Contains("ui.minigame.earthday.sketch"), "the sketch on the first entry");
                Expect(p.DrawnSprites.Contains(EarthDayScreen.SketchPicture) == p.HasSprite(EarthDayScreen.SketchPicture), "the owner's sketch");
                Expect(Shows(p, PlaytestText.T("minigame.earthday.sketch_note").Split('|')[0]), "its note under the card");
                Expect(Saved(data).HasFlag(EarthDayPlan.SketchSeen), "the mark written");
                Tap(p, new Box(p.Width * 0.5f, p.Height * 0.5f, p.Width * 0.5f + 20f, p.Height * 0.5f + 20f));
                Run(app, p, 0.4f);
                p.Slots.Clear();
                Run(app, p, 0.1f);
                Expect(!app.EarthDay.SketchOpen && !p.Slots.Contains("ui.minigame.earthday.sketch") && app.EarthDay.Game.Remaining.Count == EarthDayPlan.CleanupItems.Count, "a tap closes it, clearing nothing");
                Expect(app.Back() && app.Overlays.Count == 0, "back to Home");
                DesignApp again = App(data);
                RunTo(again, p, 1.5f);
                Tap(p, HomeScreen.BubbleBox(Home(p), again, EarthDayScreen.BubbleKey));
                Run(again, p, 0.5f);
                Expect(again.IsOpen(Overlay.MiniGameEarthDay) && !again.EarthDay.SketchOpen, "the next entry opens on the park");
                // The frame: a fresh park's first entry again.
                File.Delete(Path.Combine(data, "earth-day.txt"));
                File.Delete(Path.Combine(data, "earth-day.txt.bak"));
                DesignApp first = App(data);
                RunTo(first, p, 1.5f);
                Tap(p, HomeScreen.BubbleBox(Home(p), first, EarthDayScreen.BubbleKey));
                Run(first, p, 0.6f);
                Expect(first.EarthDay.SketchOpen, "a fresh park shows it again");
            });

            yield return new Fixture(782, "earthday-start", "The littered park under the green bar with the chapters' chests and the shovels' plaque (5) standing on its sky, no band since the owner's word of 2026-12-21, over the footer ((i), the magnifier, the time left, the red close; the owner's word of 2026-12-21, no logo), the park standing on the footer, its sky under the header; the bin on the lawn; the hand over a piece of litter with its shovel price, the hint ring breathing round it after a quiet moment", (p, data) =>
            {
                DesignApp app = Open(p, data, 0, EarthDayPlan.StartShovels);
                MakeoverRegions r = EarthDayScreen.Regions(p);
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(new[] { r.Info, r.Close, r.Logo, r.Bar, r.Timer, r.Caption, r.Plaque, EarthDayLook.Magnifier(r) }.All(b => b.Within(safe)), "the page's parts in the safe area");
                p.Slots.Clear();
                Run(app, p, 0.1f);
                Expect(new[] { r.Info, r.Close, r.Timer, EarthDayLook.Magnifier(r) }.All(b => b.Top >= r.Footer.Top && b.Bottom <= r.Footer.Bottom), "the back, the time, (i) and the magnifier in the footer");
                Expect(new[] { r.Bar, r.Plaque }.All(b => b.Bottom <= r.Header.Bottom), "only the bar and the shovels in the header");
                Expect(r.Close.Right < r.Timer.Left && r.Timer.Right < r.Info.Left && r.Info.Right < EarthDayLook.Magnifier(r).Left, "the red back, the time, (i) and the magnifier in a row");
                Expect(p.Slots.Contains("ui.minigame.earthday.back") && !p.Slots.Contains("ui.close.round"), "the red back, no cross");
                Expect(r.Scene.Top <= r.Screen.Top + 0.5f && Math.Abs(r.Scene.Bottom - r.Footer.Top) < 1f, "the park on the footer, its sky up to the screen's top under the bar");
                Expect(r.Header.Bottom - r.Scene.Top <= ((EarthDayScene.Sky + ((EarthDayScene.Height - EarthDayScene.Sky) * EarthDayLook.MaxHidden)) * r.Scale) + 1f, "at most the added sky and a little of the park hidden");
                Expect(p.Slots.Contains("ui.minigame.earthday.band") && !p.Slots.Contains("ui.minigame.earthday.logo"), "the footer's band, no logo");
                Expect(p.Slots.Contains("ui.minigame.earthday.bin"), "the bin on the lawn");
                string morning = EarthDayScreen.Picture(OwnerPictures.EarthDayMorning);
                Expect(p.DrawnSprites.Contains(morning) == p.HasSprite(morning), "the owner's morning");
                Expect(p.Slots.Contains("ui.minigame.earthday.marker") && Shows(p, EarthDayPlan.Plan.Price(EarthDayPlan.CleanupStep).ToString(System.Globalization.CultureInfo.InvariantCulture)), "the hand with the cleanup's price");
                Expect(p.Slots.Contains("ui.minigame.earthday.chest") && p.Slots.Contains("ui.minigame.earthday.magnifier"), "the chests and the magnifier");
                Expect(EarthDayPlan.CleanupItems.All(id => p.DrawnSprites.Contains(EarthDayScreen.Picture(EarthDayLook.Layer(id)!.Picture)) == p.HasSprite(EarthDayScreen.Picture(EarthDayLook.Layer(id)!.Picture))), "every piece of litter");
                Run(app, p, EarthDayLook.HintAfter + (EarthDayLook.HintSeconds * 0.5f) - 0.1f);
                Expect(p.Slots.Contains("ui.minigame.earthday.hint"), "the hint ring after a quiet moment");
            });

            yield return new Fixture(783, "earthday-cleanup", "Sweeping the litter in three taps (the owner's word of 2026-12-21): the first pile tapped pays one shovel (5 → 4) and his broom sweeps it into his bin, no other tap meanwhile; the second pile free; the third builds the step; the frame 0.55 s into the last sweep: the broom on its second piece with its dust, the pieces flying into the bin", (p, data) =>
            {
                DesignApp app = Open(p, data, 0, EarthDayPlan.StartShovels);
                MakeoverRegions r = EarthDayScreen.Regions(p);
                MakeoverGame game = app.EarthDay.Game;
                Expect(EarthDayLook.Piles.Length == 3 && EarthDayLook.Piles.Sum(x => x.Length) == EarthDayPlan.CleanupItems.Count, "three piles of the twelve pieces");
                Tap(p, Item(p, "clean_three"));
                Run(app, p, 0.05f);
                IReadOnlyList<string> first = EarthDayLook.Pile("clean_three");
                Expect(first.All(game.IsCleared) && game.Remaining.Count == EarthDayPlan.CleanupItems.Count - first.Count, "one tap sweeps its whole pile");
                Expect(game.Currency == EarthDayPlan.StartShovels - EarthDayPlan.Plan.Price(EarthDayPlan.CleanupStep) && game.CleanupPaid, "the first pile pays the price");
                Expect(app.EarthDay.SpentAt >= 0f, "the price dropping from the plaque");
                Expect(Saved(data).Remaining.Count == EarthDayPlan.CleanupItems.Count - first.Count, "written once");
                string other = EarthDayLook.Piles.First(x => !x.Contains("clean_three"))[0];
                (float ox, float oy) = EarthDayScreen.ItemOnPage(r, other);
                EarthDayScreen.TapScene(app, r, app.EarthDay, ox, oy);
                Expect(!game.IsCleared(other), "no other tap while the broom sweeps");
                p.Slots.Clear();
                Run(app, p, 0.4f);
                Expect(p.Slots.Contains("ui.minigame.earthday.broom") == p.HasSprite(EarthDayScreen.BroomPicture) && p.Slots.Contains("ui.minigame.earthday.sweep"), "the broom and its dust");
                Expect(!p.Slots.Contains("ui.minigame.earthday.marker"), "no hand while it sweeps");
                Run(app, p, EarthDayLook.SweepSeconds(first.Count));
                Expect(p.Slots.Contains("ui.minigame.earthday.marker"), "the hand back on the next pile");
                EarthDayScreen.TapScene(app, r, app.EarthDay, ox, oy);
                Run(app, p, 0.05f);
                Expect(EarthDayLook.Pile(other).All(game.IsCleared) && game.Currency == EarthDayPlan.StartShovels - EarthDayPlan.Plan.Price(EarthDayPlan.CleanupStep), "the second pile free");
                Run(app, p, EarthDayLook.SweepSeconds(4));
                Expect(!game.IsBuilt(EarthDayPlan.CleanupStep) && game.Remaining.Count == 4, "one pile left");
                string last = game.Remaining[0];
                Tap(p, Item(p, last));
                Run(app, p, 0.05f);
                Expect(game.IsBuilt(EarthDayPlan.CleanupStep) && app.EarthDay.BoughtStep == EarthDayPlan.CleanupStep, "the third tap builds the step");
                Expect(app.EarthDay.Busy(app.Now) && EarthDayLook.Seconds(EarthDayPlan.CleanupStep) >= EarthDayLook.SweepSeconds(4) + EarthDayLook.BinLeave, "the sweep and the bin leaving are the step's appearance");
                p.Slots.Clear();
                Run(app, p, 0.5f);
                Expect(p.Slots.Contains("ui.minigame.earthday.bin") && p.Slots.Contains("ui.minigame.earthday.sweep"), "the last sweep into the bin");
            });

            yield return new Fixture(784, "earthday-short", "No shovel for the first piece: nothing cleared, the shovels' plaque and the hand shaking, Win levels to earn shovels!", (p, data) =>
            {
                DesignApp app = Open(p, data, 0, 0);
                MakeoverRegions r = EarthDayScreen.Regions(p);
                Tap(p, r.Plaque);
                Run(app, p, 0.1f);
                Expect(app.EarthDay.Game.Currency == EarthDayPlan.TestShovels, "a tap on the empty plaque gives ten (the prototype's test)");
                app.EarthDay.Set(0, 0, app.Now);
                Run(app, p, 0.1f);
                Tap(p, Item(p, "clean_two"));
                Run(app, p, 0.12f);
                Expect(app.EarthDay.Game.Remaining.Count == EarthDayPlan.CleanupItems.Count && app.EarthDay.ShortAt >= 0f && app.EarthDay.ShortStep == EarthDayPlan.CleanupStep, "nothing cleared, the hand shaking");
                Expect(Shows(p, PlaytestText.T("minigame.earthday.empty")), "Win levels to earn shovels!");
            });

            yield return new Fixture(785, "earthday-fence", "The litter gone, the new fence bought: the old one gone at once, the rails stretching out and the boards dropping in one after another (the owner's 1.1 s)", (p, data) =>
            {
                DesignApp app = Open(p, data, EarthDayPlan.CleanupStep, 6);
                Expect(app.EarthDay.Game.Available.SequenceEqual(new[] { 2, 3, 4 }), "the fence, the day and the pond once the litter is gone");
                Buy(p, app, EarthDayLook.FenceStep);
                Run(app, p, 0.05f);
                Expect(app.EarthDay.Game.IsBuilt(EarthDayLook.FenceStep) && app.EarthDay.Busy(app.Now), "the fence bought, appearing");
                p.DrawnSprites.Clear();
                p.Slots.Clear();
                Run(app, p, 0.45f);
                Expect(!p.DrawnSprites.Contains(EarthDayScreen.Picture("earthday-fence-old")), "the old fence gone at once");
                Expect(!p.Slots.Contains("ui.minigame.earthday.marker"), "no hand while it appears");
            });

            yield return new Fixture(786, "earthday-pond", "The pond filling: the wet pond fading in over the dry one, the water's loop coming with it", (p, data) =>
            {
                DesignApp app = Open(p, data, 3, 6);
                Buy(p, app, 4);
                Run(app, p, 0.05f);
                p.DrawnSprites.Clear();
                p.Slots.Clear();
                Run(app, p, 0.2f);
                Expect(p.DrawnSprites.Contains(EarthDayScreen.Picture("earthday-pond-dry")) == p.HasSprite(EarthDayScreen.Picture("earthday-pond-dry")), "the dry pond under it while it fades in");
                Expect(p.Slots.Contains("ui.minigame.earthday.water"), "the water with it");
            });

            yield return new Fixture(787, "earthday-water", "The pond's water flowing (the owner's PondFlow baked: two neighbouring frames of the 6 s loop cross-faded over the wet pond)", (p, data) =>
            {
                DesignApp app = Open(p, data, 4, 6);
                p.DrawnSprites.Clear();
                Run(app, p, 2.1f);
                var frames = p.DrawnSprites.Where(n => n.StartsWith(PainterBase.HeroMotionPrefix + "earthday-water-", StringComparison.Ordinal)).Distinct().ToList();
                Expect(frames.Count > 10, "the loop's frames played (" + frames.Count + ")");
                p.DrawnSprites.Clear();
                Run(app, p, 0.05f);
                int shown = p.DrawnSprites.Count(n => n.StartsWith(PainterBase.HeroMotionPrefix + "earthday-water-", StringComparison.Ordinal));
                Expect(shown >= 1 && shown <= 2, "at most two frames cross-faded (" + shown + ")");
            });

            yield return new Fixture(788, "earthday-tulips", "The tulips growing one after another along the lawn's edges (each from its foot, popping a little over its size)", (p, data) =>
            {
                DesignApp app = Open(p, data, 8, 6);
                Buy(p, app, 9);
                Run(app, p, 0.3f);
                Expect(app.EarthDay.Game.IsBuilt(9) && app.EarthDay.Busy(app.Now), "the tulips appearing");
            });

            yield return new Fixture(789, "earthday-chapter", "The bench closing the first chapter: the bar's first chest reached, opened, Chapter 1 complete!", (p, data) =>
            {
                DesignApp app = Open(p, data, 4, 6);
                Buy(p, app, 5);
                Run(app, p, EarthDayLook.Seconds(5) + ProgressMotion.Seconds + 0.3f);
                Expect(app.EarthDay.Game.Progress == 5 && EarthDayPlan.Plan.ChaptersDone(5) == 1, "the bench closes the first chapter");
                Expect(Shows(p, PlaytestText.F("minigame.earthday.chapter", 1)), "Chapter 1 complete!");
                string open = EarthDayScreen.Picture(OwnerPictures.EarthDayChest(EarthDayPlan.ChestNames[0], true));
                Expect(p.DrawnSprites.Contains(open) == p.HasSprite(open), "the sprout chest open");
            });

            yield return new Fixture(790, "earthday-tip", "A tap on the first chapter's chest two pieces in: its tooltip under it, 3 more pieces to earn: over its prizes (coins +50 and a booster ×1); a tap anywhere closes it", (p, data) =>
            {
                DesignApp app = Open(p, data, 2, 4);
                var chests = MakeoverScreen.ChestsOf(p, app.EarthDay, app.Now);
                Expect(chests.Count == 2 && chests[0].Chapter == 0, "one chapter's chest in view and the grand one");
                Tap(p, chests[0].Box);
                Run(app, p, 0.1f);
                Expect(app.EarthDay.TipChest == 0, "the chest's tooltip opens");
                Tap(p, new Box(10f, p.Height * 0.8f, 60f, p.Height * 0.8f + 50f));
                Run(app, p, 0.1f);
                Expect(app.EarthDay.TipChest < 0 && app.EarthDay.Game.Progress == 2, "a tap anywhere closes it, building nothing");
                Tap(p, chests[0].Box);
                p.Slots.Clear();
                Run(app, p, 0.4f);
                Expect(p.Slots.Contains("ui.minigame.earthday.tip") && Shows(p, PlaytestText.F("minigame.earthday.tip", 3)), "3 more pieces to earn:");
                Expect(Shows(p, "+50") && Shows(p, PlaytestText.F("offer.times", 1)), "its prizes");
            });

            yield return new Fixture(791, "earthday-lotus", "The last piece: the bud fading as the lotus opens over the pond (the owner's 0.83 s), the finale beginning", (p, data) =>
            {
                DesignApp app = Lotus(p, data);
                p.DrawnSprites.Clear();
                To(p, app, 0.3f);
                Expect(app.EarthDay.Stage(app.Now) == MakeoverStage.Sequence, "the finale's sequence");
                string bud = EarthDayScreen.Picture("earthday-bud"), lotus = EarthDayScreen.Picture("earthday-lotus");
                Expect(p.DrawnSprites.Contains(bud) == p.HasSprite(bud) && p.DrawnSprites.Contains(lotus) == p.HasSprite(lotus), "the bud fading under the opening lotus");
            });

            yield return new Fixture(792, "earthday-finale-fill", "The finale at 1.9 s: the bar filled to the end with its gold glint, the grand chest grown toward 120 %, still closed; no hand", (p, data) =>
            {
                DesignApp app = Lotus(p, data);
                To(p, app, 1.4f);
                p.Slots.Clear();
                To(p, app, 1.9f);
                Expect(p.Slots.Contains("ui.minigame.earthday.glint") && p.Slots.Contains("ui.minigame.earthday.progress"), "the glint along the bar");
                Expect(!p.Slots.Contains("ui.minigame.earthday.marker") && app.EarthDay.Game.Finale == MakeoverFinale.Closed, "no hand, the chest still closed");
                MakeoverRegions r = EarthDayScreen.Regions(p);
                Tap(p, r.Close);
                Run(app, p, 0.05f);
                Expect(app.IsOpen(Overlay.MiniGameEarthDay), "nothing taps while the finale plays");
            });

            yield return new Fixture(793, "earthday-finale-video", "The owner's video 4 s in (the heroes in the park done), its sound playing, Skip at the top right", (p, data) =>
            {
                DesignApp app = Lotus(p, data);
                To(p, app, 8.6f);
                p.DrawnSprites.Clear();
                p.Slots.Clear();
                To(p, app, 9f);
                Expect(p.Slots.Contains("ui.minigame.earthday.skip") && Shows(p, PlaytestText.T("minigame.earthday.skip")), "Skip");
                Expect(p.DrawnSprites.Any(n => n.StartsWith(PainterBase.HeroMotionPrefix + "earthday-finale-", StringComparison.Ordinal) && n != EarthDayEvent.Instance.FramePicture(0)), "the video playing");
                Expect(app.EarthDay.TrackOn && Sound(app).Tracks.LastOrDefault() == EarthDaySession.TrackName, "its sound");
            });

            yield return new Fixture(794, "earthday-finale-chest", "Skipped: the still with the heroes blurred and darkened, the closed grand chest in gold rays, Event Complete!, Tap to Open", (p, data) =>
            {
                DesignApp app = Lotus(p, data);
                To(p, app, 7.6f);
                Tap(p, MakeoverScreen.SkipBox(p, app.EarthDay));
                Run(app, p, 0.05f);
                Expect(app.EarthDay.Stage(app.Now) == MakeoverStage.Chest && !app.EarthDay.TrackOn && Sound(app).Tracks.LastOrDefault() == null, "Skip: the chest, the sound stopped");
                p.DrawnSprites.Clear();
                Run(app, p, MakeoverFinaleLook.ReadyAt + 0.4f);
                Expect(p.DrawnSprites.Contains(EarthDayScreen.Still) == p.HasSprite(EarthDayScreen.Still), "the still with the heroes");
                Expect(p.DrawnSprites.Contains(EarthDayScreen.Blurred) == p.HasSprite(EarthDayScreen.Blurred), "blurred");
                Expect(Shows(p, PlaytestText.T("minigame.earthday.complete")) && Shows(p, PlaytestText.T("minigame.earthday.tap_open")) && app.EarthDay.Game.Finale == MakeoverFinale.Closed, "waiting for a tap");
                Expect(Saved(data).Finale == MakeoverFinale.Closed, "the chest's right written");
            });

            yield return new Fixture(795, "earthday-rewards", "The grand chest open (the page opened on it: the same rewards at once): Event Complete!, 500 coins and the four boosters ×2, Collect", (p, data) =>
            {
                DesignApp app = Open(p, data, 0, 5);
                app.EarthDay.Set(EarthDayPlan.LastStep, 5, app.Now, MakeoverFinale.Opened);
                Run(app, p, 0.2f);
                Expect(app.EarthDay.Stage(app.Now) == MakeoverStage.Chest && app.EarthDay.CollectShown(app.Now), "the open chest's rewards and Collect at once");
                p.Slots.Clear();
                Run(app, p, 0.3f);
                Expect(p.Slots.Contains("ui.minigame.earthday.reward") && Shows(p, "500") && Shows(p, PlaytestText.F("offer.times", 2)), "the rewards");
                Expect(Shows(p, PlaytestText.T("minigame.earthday.collect")) && app.EarthDay.Game.CanCollect, "Collect");
                MakeoverFinaleRegions f = MakeoverScreen.FinaleRegions(p, EarthDayPlan.Grand);
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(f.Rewards.Append(f.Collect).Append(f.Title).All(b => b.Within(safe.Inset(-1f))), "in the safe area");
            });

            yield return new Fixture(796, "earthday-done", "Collect: the grand chest credited once (a double tap and a restart pay nothing again), then the done park at sunset with the lotus in flower, its water flowing, back and Watch Again", (p, data) =>
            {
                DesignApp app = Open(p, data, 0, 5);
                app.EarthDay.Set(EarthDayPlan.LastStep, 5, app.Now, MakeoverFinale.Opened);
                Run(app, p, 0.2f);
                var before = Wallet(app);
                MakeoverFinaleRegions f = MakeoverScreen.FinaleRegions(p, EarthDayPlan.Grand);
                Tap(p, f.Collect);
                Tap(p, f.Collect);
                Run(app, p, 0.05f);
                Tap(p, f.Collect);
                Run(app, p, 0.05f);
                Expect(app.EarthDay.Game.Finale == MakeoverFinale.Completed, "completed");
                CreditedOnce(before, app, "a double Collect");
                DesignApp next = App(data);
                CreditedOnce(before, next, "on disk once");
                next.OpenEarthDay();
                Run(next, p, 0.4f);
                Expect(next.EarthDay.Game.Finale == MakeoverFinale.Completed && next.EarthDay.Stage(next.Now) == MakeoverStage.Terrace && !next.EarthDay.SketchOpen, "the restart finds the done park");
                CreditedOnce(before, next, "after a restart");
                Tap(p, EarthDayScreen.Regions(p).Again);
                Run(next, p, 0.1f);
                Expect(next.EarthDay.Stage(next.Now) == MakeoverStage.Watch, "Watch Again");
                Run(next, p, MakeoverFinaleLook.WatchVideo + 0.3f);
                Expect(Sound(next).Tracks.LastOrDefault() == EarthDaySession.TrackName, "the video with its sound");
                Run(next, p, MakeoverFinaleLook.SkipAfter + 0.2f);
                Tap(p, MakeoverScreen.SkipBox(p, next.EarthDay));
                Run(next, p, MakeoverFinaleLook.BackSeconds + 0.2f);
                Expect(next.EarthDay.Stage(next.Now) == MakeoverStage.Terrace && Sound(next).Tracks.LastOrDefault() == null, "Skip: back to the park, no chest");
                CreditedOnce(before, next, "after Watch Again");
                p.Slots.Clear();
                p.DrawnSprites.Clear();
                Run(next, p, 0.6f);
                string sunset = EarthDayScreen.Picture(OwnerPictures.EarthDaySunset);
                Expect(p.DrawnSprites.Contains(sunset) == p.HasSprite(sunset) && p.Slots.Contains("ui.minigame.earthday.water"), "the sunset park, its water flowing");
                Expect(Shows(p, PlaytestText.T("minigame.earthday.watch")), "Watch Again");
            });

            yield return new Fixture(797, "earthday-explainer", "The (i)'s explainer: the magnifier lit first (Tap the magnifier to see the park finished), then the chests, the shovels and the hand", (p, data) =>
            {
                DesignApp app = Open(p, data, 6, 8);
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                // On every step (the cleanup's too, and once done) the captions stay in the safe area, apart from each other and from every lit part.
                for (int progress = 0; progress <= EarthDayPlan.LastStep; progress++)
                {
                    app.EarthDay.Set(progress, 8, app.Now);
                    Explainer guide = EarthDayScreen.Guide(p, app);
                    var blocks = guide.Items.Select(item => Explainers.Caption(p, item).Block).ToList();
                    Expect(guide.Items[0].Lines.Count > 0 && guide.Items.Count == (progress == EarthDayPlan.LastStep ? 3 : 4), "the magnifier, the chests, the shovels and the hand while a hand shows (" + progress + ")");
                    for (int i = 0; i < blocks.Count; i++)
                    {
                        Expect(blocks[i].Within(safe.Inset(-1f)), "caption " + i + " in the safe area at progress " + progress);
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
                    }
                }

                app.EarthDay.Set(0, 8, app.Now);
                Run(app, p, 0.1f);
                Tap(p, EarthDayScreen.Regions(p).Info);
                Run(app, p, 4.5f);
                Expect(app.IsOpen(Overlay.Explainer) && p.Slots.Contains("ui.explainer"), "the (i) opens the explainer");
                Expect(app.EarthDay.Game.Progress == 0 && !app.EarthDay.SketchOpen, "nothing built, no sketch");
            });

            yield return new Fixture(798, "earthday-magnifier", "The magnifier on a park half done: the owner's sketch of the finished park over the scene (cross-faded in 0.3 s); back and a tap close it, the page staying", (p, data) =>
            {
                DesignApp app = Open(p, data, 9, 8);
                MakeoverRegions r = EarthDayScreen.Regions(p);
                Tap(p, EarthDayLook.Magnifier(r));
                Run(app, p, 0.1f);
                Expect(app.EarthDay.SketchOpen && EarthDayLook.SketchAlpha(app.Now - app.EarthDay.SketchAt, -1f) < 1f, "the sketch fading in");
                Expect(app.Back() && app.IsOpen(Overlay.MiniGameEarthDay) && !app.EarthDay.SketchOpen, "back closes the sketch, the page staying");
                Run(app, p, 0.5f);
                int built = app.EarthDay.Game.Built;
                Tap(p, EarthDayLook.Magnifier(r));
                Run(app, p, 0.5f);
                Expect(app.EarthDay.SketchOpen && p.Slots.Contains("ui.minigame.earthday.sketch"), "open again");
                Tap(p, MakeoverScreen.MarkerTouch(p, app.EarthDay, 10));
                Run(app, p, 0.1f);
                Expect(!app.EarthDay.SketchOpen && app.EarthDay.Game.Built == built, "a tap on it closes it, building nothing");
                Tap(p, EarthDayLook.Magnifier(r));
                Run(app, p, 0.6f);
                Expect(app.EarthDay.SketchOpen && Shows(p, PlaytestText.T("minigame.earthday.sketch_note").Split('|')[0]), "the sketch up");
            });

            yield return new Fixture(799, "earthday-hands", "The player picks what to build: three hands once the litter is gone (the fence, the lawn, the pond); the lawn brings everything that stands on it and the pond the can and the lilies, up to twelve pieces, but only three hands at once (the owner's word of 2026-12-21: \"too many to choose from\"), the first in the steps' order, apart and in the safe area", (p, data) =>
            {
                DesignApp app = Open(p, data, 1, 30);
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                void Apart()
                {
                    var markers = MakeoverScreen.Markers(EarthDayScreen.Regions(p), app.EarthDay);
                    IReadOnlyList<int> available = app.EarthDay.Game.Available;
                    Expect(markers.Count == Math.Min(EarthDayEvent.Instance.MaxHands, available.Count) && markers.Select(m => m.Step).SequenceEqual(available.Take(markers.Count)),
                        "a hand on each of the first three pieces that can be built");
                    for (int i = 0; i < markers.Count; i++)
                    {
                        Expect(markers[i].Touch.Within(safe.Inset(-1f)), "hand " + markers[i].Step + " in the safe area");
                        for (int j = i + 1; j < markers.Count; j++)
                        {
                            Expect(!Overlap(markers[i].Touch, markers[j].Touch), "hands " + markers[i].Step + " and " + markers[j].Step + " apart");
                        }
                    }
                }

                Apart();
                Expect(app.EarthDay.Game.Available.SequenceEqual(new[] { 2, 3, 4 }), "the fence, the lawn and the water once the litter is gone");
                Expect(app.EarthDay.Buy(app.Now, 5) == MakeoverBuy.Locked && app.EarthDay.Game.Currency == 30, "the bench waits for the lawn");
                Buy(p, app, 3);
                Run(app, p, EarthDayLook.Seconds(3) + 0.6f);
                Expect(app.EarthDay.Game.Available.SequenceEqual(new[] { 2, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13 }), "the lawn: everything on it");
                Apart();
                Buy(p, app, 4);
                Run(app, p, EarthDayLook.Seconds(4) + 0.6f);
                Expect(app.EarthDay.Game.Available.SequenceEqual(new[] { 2, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 }), "the water: the can and the lilies too, twelve pieces, three hands");
                Apart();
                Expect(MakeoverGame.Parse(EarthDayPlan.Plan, File.ReadAllLines(Path.Combine(data, "earth-day.txt"))).Built == app.EarthDay.Game.Built, "the pieces built kept");
                p.Slots.Clear();
                Run(app, p, 0.4f);
                Expect(p.Slots.Contains("ui.minigame.earthday.marker"), "the hands");
            });
        }

        /// <summary>The finale's sound starts with this frame of <c>--earthday-motion</c> (30 a second).</summary>
        public static int EarthDayMotionSoundFrame { get; private set; }

        /// <summary>
        /// Home's globe (<c>--globe-motion</c>): Home for six seconds at 30 frames a second, each frame cut round Earth Day's bubble
        /// at full size into <paramref name="folder"/>, so its bounce and turn can be looked at.
        /// </summary>
        public static void GlobeMotionVideo(ContentSet content, string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "globe-motion");
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            CloseAll(app);
            Run(app, p, 0.5f);
            Box bubble = HomeScreen.BubbleBox(ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p)), app, EarthDayScreen.BubbleKey);
            var cut = SKRectI.Round(new SKRect(Math.Max(0f, bubble.Left - 60f), Math.Max(0f, bubble.Top - 140f), Math.Min(p.Width, bubble.Right + 60f), Math.Min(p.Height, bubble.Bottom + 40f)));
            int n = 0;
            for (float t = 0f; t < 6f; t += Frame)
            {
                Run(app, p, Frame);
                using SKImage image = p.Snapshot();
                using SKBitmap full = SKBitmap.FromImage(image);
                using var part = new SKBitmap();
                full.ExtractSubset(part, cut);
                using SKData png = part.Encode(SKEncodedImageFormat.Png, 90);
                File.WriteAllBytes(Path.Combine(folder, (n++).ToString("0000") + ".png"), png.ToArray());
            }
        }

        /// <summary>
        /// The whole park's video (<c>--earthday-motion</c>): the first entry's sketch, the litter tapped away piece by piece, the
        /// sketch again through the magnifier, every step bought in turn as each one's objects land, the lotus and the finale (the
        /// owner's video to its end, the chest opened, Collect), as half-size PNG frames at 30 a second into <paramref name="folder"/>.
        /// </summary>
        public static void EarthDayMotionVideo(ContentSet content, string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "earthday-motion");
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            CloseAll(app);
            app.OpenEarthDay();
            app.EarthDay.AddCurrency(EarthDayPlan.Plan.Total - app.EarthDay.Game.Currency);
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

            // The first entry's sketch, closed by a tap; a quiet moment for the hint ring.
            Shoot(1.6f);
            Tap(p, new Box(500f, 1200f, 520f, 1220f));
            Shoot(2.6f);
            MakeoverRegions r = EarthDayScreen.Regions(p);
            foreach (string id in EarthDayPlan.CleanupItems)
            {
                (float x, float y) = EarthDayScreen.ItemOnPage(r, id);
                p.Dispatch(x, y);
                Shoot(0.4f);
            }

            Shoot(EarthDayLook.Seconds(EarthDayPlan.CleanupStep) + 0.6f);
            Tap(p, EarthDayLook.Magnifier(r));
            Shoot(1.4f);
            Tap(p, new Box(500f, 1200f, 520f, 1220f));
            Shoot(0.5f);
            for (int step = 2; step < EarthDayPlan.LastStep; step++)
            {
                Tap(p, MakeoverScreen.MarkerTouch(p, app.EarthDay, step));
                Shoot(EarthDayLook.Seconds(step) + (EarthDayPlan.Plan.Closes(app.EarthDay.Game.Progress) ? 1.4f : 0.5f));
            }

            Tap(p, MakeoverScreen.MarkerTouch(p, app.EarthDay, EarthDayPlan.LastStep));
            EarthDayMotionSoundFrame = n + (int)Math.Round(MakeoverFinaleLook.VideoStart / Frame);
            Shoot(MakeoverFinaleLook.VideoStart + (EarthDayScene.FinaleFrames / EarthDayScene.FinaleFps) - 0.9f);
            Shoot(MakeoverFinaleLook.ReadyAt + 0.6f);
            Tap(p, new Box(40f, p.Height * 0.85f, 120f, p.Height * 0.85f + 80f));
            Shoot(MakeoverFinaleLook.CollectAt(MakeoverFinaleLook.Count(EarthDayPlan.Grand)) + 0.5f);
            Tap(p, MakeoverScreen.FinaleRegions(p, EarthDayPlan.Grand).Collect);
            Shoot(2.2f);
        }
    }
}
