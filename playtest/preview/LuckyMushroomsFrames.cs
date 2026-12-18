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
    /// Lucky Mushrooms (the owner's pictures and preview of 2026-12-18; the plan's addendum 02 §3, game 09; frames 620–629):
    /// Home's mushroom bubble opening the page, the first glade before its basket, a glade open with finds in the basket, the
    /// basket taken with its coins flying into the saved coins, a snail taking the basket, the rock walls closed with the next
    /// glade's sign, the walls opening on it, no baskets left, the big glade of sixteen, and the explainer;
    /// <c>--lucky-motion</c> writes a play's video frames.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> LuckyMushrooms(ContentSet content)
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
                Tap(p, HomeScreen.BubbleBox(Home(p), app, "minigame:lucky"));
                Run(app, p, 0.3f);
                Expect(app.IsOpen(Overlay.MiniGameLucky), "the mushroom bubble opens Lucky Mushrooms");
                return app;
            }

            yield return new Fixture(620, "lucky-home", "Home with Lucky Mushrooms' bubble (the owner's mushroom with a snail and coins) at the right under the Daily Reward, opening the game", (p, data) =>
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Expect(Shows(p, PlaytestText.T("minigame.lucky.bubble")), "the mushroom bubble");
                string picture = PainterBase.DecorPrefix + OwnerPictures.LuckyBubble;
                Expect(p.DrawnSprites.Contains(picture) == p.HasSprite(picture), "the owner's mushroom when the build carries it");
                Box bubble = HomeScreen.BubbleBox(Home(p), app, "minigame:lucky");
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(bubble.Width > 0f && bubble.Within(safe), "in the safe area");
                Tap(p, bubble);
                Run(app, p, 0.3f);
                Expect(app.IsOpen(Overlay.MiniGameLucky), "the bubble opens the game");
                Expect(app.Back() && app.Overlays.Count == 0, "back to Home");
                RunTo(app, p, 1.5f);
            });

            yield return new Fixture(621, "lucky-ready", "Lucky Mushrooms before the first glade's basket: the owner's cave and logo, the saved coins and three baskets, Glade 1, 1 in 6 on the snail's pill, its possible finds (coins, crystals ×2), six closed mushrooms, Twig over the long basket, In the basket · 0, and Open the glade with the basket", (p, data) =>
            {
                DesignApp app = Open(p, data);
                LuckyRegions r = LuckyRegionsOf(p, app);
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(new[] { r.Info, r.Close, r.Logo, r.Saved, r.Baskets, r.Title, r.Risk, r.Finds, r.Board, r.Basket, r.Twig, r.Plate, r.Action }.All(b => b.Within(safe)), "everything in the safe area");
                Expect(r.Logo.Bottom <= r.Saved.Top + 1f && r.Saved.Bottom < r.Title.Top && r.Title.Bottom <= r.Risk.Top + 1f && r.Risk.Bottom < r.Finds.Top && r.Finds.Bottom < r.Board.Top && r.Board.Bottom < r.Twig.Top && r.Basket.Bottom < r.Action.Top, "the preview's rows in order");
                foreach (string picture in new[] { LuckyMushroomsScreen.Logo, LuckyMushroomsScreen.Background, LuckyMushroomsScreen.Mushroom, LuckyMushroomsScreen.Base, LuckyMushroomsScreen.Basket, LuckyMushroomsScreen.TwigIdle, LuckyMushroomsScreen.Plate, LuckyMushroomsScreen.Ticket })
                {
                    Expect(p.DrawnSprites.Contains(picture) == p.HasSprite(picture), "the owner's " + picture + " when the build carries it");
                }

                Expect(Shows(p, PlaytestText.F("minigame.lucky.glade", 1)) && Shows(p, PlaytestText.F("minigame.lucky.risk", 1, 6)), "Glade 1, one snail in six");
                Expect(Shows(p, PlaytestText.T("minigame.lucky.open")) && p.Slots.Contains("ui.minigame.lucky.finds"), "its finds and the entry");
                Expect(Shows(p, PlaytestText.F("minigame.lucky.in_basket", 0)), "the empty basket");
                TapCell(p, app, 0);
                Run(app, p, 0.1f);
                Expect(app.Lucky.Game.State == LuckyState.Ready && app.Lucky.NudgeAt >= 0f, "a mushroom waits for the basket, the button nudged");
                Expect(app.Back() && app.Overlays.Count == 0, "the system back closes it");
            });

            yield return new Fixture(622, "lucky-open", "A glade open: the basket spent (two left), coins and a crystal found (×2 doubling the basket), the next mushroom lifting off its find, the snails' pill counting the closed ones, Take N on the button", (p, data) =>
            {
                DesignApp app = Open(p, data);
                LuckyMushroomsGame game = app.Lucky.Game;
                TapAction(p, app);
                Run(app, p, 0.2f);
                Expect(game.State == LuckyState.Open && game.Baskets == LuckyMushroomsGame.StartBaskets - 1, "a basket opened the glade");
                PickFirst(p, app, LuckyFindKind.Coins);
                PickFirst(p, app, LuckyFindKind.Multiplier);
                int coin = FirstFind(game, LuckyFindKind.Coins);
                TapCell(p, app, coin);
                Run(app, p, 0.16f);
                Expect(game.BasketCoins > 0 && Shows(p, PlaytestText.F("minigame.lucky.take", game.BasketCoins)), "Take N");
                Expect(Shows(p, PlaytestText.F("minigame.lucky.risk", 1, game.Closed)), "one snail among the closed ones");
                Expect(p.Slots.Contains("ui.minigame.lucky.find"), "the finds");
            });

            yield return new Fixture(623, "lucky-saved", "The basket taken: Twig laughing, Saved +N on the plate, the coins flying in an arc into the saved coins, which count up; Next glade", (p, data) =>
            {
                DesignApp app = Open(p, data);
                LuckyMushroomsGame game = app.Lucky.Game;
                TapAction(p, app);
                Run(app, p, 0.2f);
                PickFirst(p, app, LuckyFindKind.Coins);
                PickFirst(p, app, LuckyFindKind.Coins);
                int loot = game.BasketCoins;
                TapAction(p, app);
                Run(app, p, LuckyMushroomsLook.FlightSeconds * 0.7f);
                Expect(game.State == LuckyState.Saved && game.SavedCoins == loot, "saved");
                Expect(Shows(p, PlaytestText.F("minigame.lucky.saved", loot)) && Shows(p, PlaytestText.T("minigame.lucky.next")), "Saved +N, Next glade");
                Expect(p.DrawnSprites.Contains(LuckyMushroomsScreen.TwigJoy) == p.HasSprite(LuckyMushroomsScreen.TwigJoy), "Twig laughing");
            });

            yield return new Fixture(624, "lucky-snail", "A snail out of a mushroom: the basket lost (Lost N on the plate, the basket shaking), Twig sad, Snail! on the pill, the other mushrooms faded and closed for good; Next glade", (p, data) =>
            {
                DesignApp app = Open(p, data);
                LuckyMushroomsGame game = app.Lucky.Game;
                TapAction(p, app);
                Run(app, p, 0.2f);
                PickFirst(p, app, LuckyFindKind.Coins);
                PickFirst(p, app, LuckyFindKind.Coins);
                int lost = game.BasketCoins;
                TapCell(p, app, FirstFind(game, LuckyFindKind.Snail));
                Run(app, p, LuckyMushroomsLook.PopSeconds + 0.2f);
                Expect(game.State == LuckyState.Lost && game.SavedCoins == 0, "the basket lost, nothing saved");
                Expect(Shows(p, PlaytestText.F("minigame.lucky.lost", lost)) && Shows(p, PlaytestText.T("minigame.lucky.snail")), "Lost N, Snail!");
                TapCell(p, app, FirstFind(game, LuckyFindKind.Coins));
                Run(app, p, 0.1f);
                Expect(game.Closed > 0 && game.State == LuckyState.Lost, "nothing opens after the snail");
            });

            yield return new Fixture(625, "lucky-walls", "Next glade: the owner's rock walls closed over the page with the next glade's sign, icons only (the owner's word): the snail alone at the top with ×1, under it the glade's coins with their total, its booster ×1 and its crystal ×3", (p, data) =>
            {
                DesignApp app = Open(p, data);
                LuckyMushroomsSession s = app.Lucky;
                PlayGlade(p, app);
                TapAction(p, app);
                Run(app, p, LuckyMushroomsLook.CloseSeconds * 0.5f);
                Expect(p.Slots.Contains("ui.minigame.lucky.wall") && s.Busy(app.Now), "closing over the glade left behind, taps waiting");
                Run(app, p, LuckyMushroomsLook.ClosedAt + 0.6f - (app.Now - s.PassageAt));
                IReadOnlyList<LuckyFind> loot = LuckyMushroomsGame.Loot(1);
                p.Texts.Clear();
                Run(app, p, Frame);
                Expect(loot.Count == 3 && loot[0].Kind == LuckyFindKind.Coins, "the coins, the booster, the crystal");
                Expect(Shows(p, PlaytestText.F("offer.times", 1)) && Shows(p, NumberText.Group(loot[0].Amount)) && Shows(p, PlaytestText.F("offer.times", 3)), "the snail's and the boosters' ×1, the coins' total, the crystal's ×3");
                string left = LuckyMushroomsScreen.WallLeft;
                Expect(p.DrawnSprites.Contains(left) == p.HasSprite(left), "the owner's walls when the build carries them");
                Expect(!p.Slots.Contains("ui.card"), "no popup between glades");
            });

            yield return new Fixture(626, "lucky-walls-open", "The walls opening on Glade 2: nine closed mushrooms in three rows, its finds, 1 in 9, Open the glade; then a basket opens it at once", (p, data) =>
            {
                DesignApp app = Open(p, data);
                LuckyMushroomsSession s = app.Lucky;
                PlayGlade(p, app);
                TapAction(p, app);
                Run(app, p, LuckyMushroomsLook.PassageSeconds + 0.05f - (app.Now - s.PassageAt));
                Expect(!s.Busy(app.Now) && s.Game.Number == 1 && s.Game.State == LuckyState.Ready, "Glade 2 waiting for its basket");
                TapAction(p, app);
                Run(app, p, 0.1f);
                Expect(s.Game.State == LuckyState.Open, "playable at once");
                // Again, for the picture: the walls half open.
                s.Restart();
                Run(app, p, 0.1f);
                PlayGlade(p, app);
                TapAction(p, app);
                Run(app, p, LuckyMushroomsLook.OpenAt + (LuckyMushroomsLook.OpenSeconds * 0.45f) - (app.Now - s.PassageAt));
                Expect(p.Slots.Contains("ui.minigame.lucky.wall"), "opening");
            });

            yield return new Fixture(627, "lucky-empty", "No baskets left (three glades lost to snails): No baskets left, win levels to get more, the baskets' pill with its plus, Open the glade greyed; a tap on the pill gives ten (the prototype's test)", (p, data) =>
            {
                DesignApp app = Open(p, data);
                LuckyMushroomsSession s = app.Lucky;
                for (int k = 0; k < LuckyMushroomsGame.StartBaskets; k++)
                {
                    TapAction(p, app);
                    Run(app, p, 0.1f);
                    TapCell(p, app, FirstFind(s.Game, LuckyFindKind.Snail));
                    Run(app, p, 0.6f);
                    TapAction(p, app);
                    Run(app, p, LuckyMushroomsLook.PassageSeconds + 0.1f);
                }

                Expect(s.Game.Baskets == 0 && Shows(p, PlaytestText.T("minigame.lucky.empty")), "no baskets");
                LuckyRegions r = LuckyRegionsOf(p, app);
                Tap(p, r.Baskets);
                Run(app, p, 0.1f);
                Expect(s.Game.Baskets == LuckyMushroomsGame.TestBaskets, "ten more");
                s.Game.AddBaskets(-100);
                Run(app, p, 0.5f);
            });

            yield return new Fixture(628, "lucky-big", "The big glade of sixteen (Glade 4, four columns, three snails): coins, both boosters and crystals ×3 found, the boosters in the basket, 3 in 10 on the pill", (p, data) =>
            {
                DesignApp app = Open(p, data);
                LuckyMushroomsSession s = app.Lucky;
                s.Game.AddBaskets(5);
                for (int k = 0; k < 3; k++)
                {
                    TapAction(p, app);
                    Run(app, p, 0.1f);
                    TapCell(p, app, FirstFind(s.Game, LuckyFindKind.Snail));
                    Run(app, p, 0.6f);
                    TapAction(p, app);
                    Run(app, p, LuckyMushroomsLook.PassageSeconds + 0.1f);
                }

                Expect(s.Game.Glade.Mushrooms == 16 && LuckyRegionsOf(p, app).Columns == 4, "four by four");
                TapAction(p, app);
                Run(app, p, 0.1f);
                PickFirst(p, app, LuckyFindKind.Coins);
                PickFirst(p, app, LuckyFindKind.Booster);
                PickFirst(p, app, LuckyFindKind.Multiplier);
                PickFirst(p, app, LuckyFindKind.Booster);
                PickFirst(p, app, LuckyFindKind.Coins);
                PickFirst(p, app, LuckyFindKind.Coins);
                Run(app, p, 0.4f);
                Expect(s.Game.BasketBoosters.Count == 2 && Shows(p, PlaytestText.F("minigame.lucky.risk", 3, 10)), "both boosters in the basket, three snails in ten");
            });

            yield return new Fixture(629, "lucky-explainer", "Lucky Mushrooms' explainer: the snails' pill lit (one comes out, the basket is lost), the baskets' pill lit (a basket opens a glade, its mushrooms are free), a crystal ×3 (it multiplies the basket's coins), the plate lit (Take keeps the finds safe)", (p, data) =>
            {
                DesignApp app = Open(p, data);
                LuckyRegions r = LuckyRegionsOf(p, app);
                Tap(p, r.Info);
                Run(app, p, 4.5f);
                Expect(app.IsOpen(Overlay.Explainer) && p.Slots.Contains("ui.explainer"), "the (i) opens the explainer");
            });

            yield return new Fixture(630, "lucky-walls-big", "The walls before the glade of sixteen: the snail with ×3 at the top, under it the coins' total, two boosters ×1 and the crystals ×3 and ×5 in rows of three", (p, data) =>
            {
                DesignApp app = Open(p, data);
                LuckyMushroomsSession s = app.Lucky;
                s.Game.AddBaskets(5);
                for (int k = 0; k < 3; k++)
                {
                    TapAction(p, app);
                    Run(app, p, 0.1f);
                    TapCell(p, app, FirstFind(s.Game, LuckyFindKind.Snail));
                    Run(app, p, 0.6f);
                    TapAction(p, app);
                    Run(app, p, k < 2 ? LuckyMushroomsLook.PassageSeconds + 0.1f : LuckyMushroomsLook.ClosedAt + 0.6f);
                }

                Expect(s.Game.Glade.Mushrooms == 16 && LuckyMushroomsGame.Loot(s.Game.Number).Count == 5, "five rewards ahead");
                Expect(Shows(p, PlaytestText.F("offer.times", 3)) && Shows(p, PlaytestText.F("offer.times", 5)), "the snails' ×3 and the crystals' factors");
            });
        }

        /// <summary>The page's regions for the glade on.</summary>
        private static LuckyRegions LuckyRegionsOf(SkiaPainter p, DesignApp app) => LuckyMushroomsScreen.Regions(p, app.Lucky.Game.Glade);

        private static void TapCell(SkiaPainter p, DesignApp app, int i) =>
            Tap(p, LuckyMushroomsLook.Cell(LuckyRegionsOf(p, app), i, app.Lucky.Game.Finds.Count));

        private static void TapAction(SkiaPainter p, DesignApp app) => Tap(p, LuckyRegionsOf(p, app).Action);

        /// <summary>The first closed mushroom hiding <paramref name="kind"/>.</summary>
        private static int FirstFind(LuckyMushroomsGame game, LuckyFindKind kind) =>
            Enumerable.Range(0, game.Finds.Count).First(i => !game.Opened[i] && game.Finds[i].Kind == kind);

        private static void PickFirst(SkiaPainter p, DesignApp app, LuckyFindKind kind)
        {
            TapCell(p, app, FirstFind(app.Lucky.Game, kind));
            Run(app, p, 0.45f);
        }

        /// <summary>The first glade played and taken: its basket, two coins, Take, the flight landed.</summary>
        private static void PlayGlade(SkiaPainter p, DesignApp app)
        {
            TapAction(p, app);
            Run(app, p, 0.15f);
            PickFirst(p, app, LuckyFindKind.Coins);
            PickFirst(p, app, LuckyFindKind.Coins);
            TapAction(p, app);
            Run(app, p, LuckyMushroomsLook.FlightTotal + 0.2f);
        }

        /// <summary>
        /// A play's video (<c>--lucky-motion</c>): the first glade opened, coins and a crystal found, the basket taken with its
        /// coins flying; the walls with the next glade's sign; the second glade opened, a find, then the snail, as half-size PNG
        /// frames at 30 a second into <paramref name="folder"/>.
        /// </summary>
        public static void LuckyMotionVideo(ContentSet content, string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "lucky-motion");
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            CloseAll(app);
            app.OpenLucky();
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

            LuckyMushroomsGame game = app.Lucky.Game;
            void Pick(LuckyFindKind kind, float after)
            {
                TapCell(p, app, FirstFind(game, kind));
                Shoot(after);
            }

            Shoot(0.8f);
            TapAction(p, app);
            Shoot(0.5f);
            Pick(LuckyFindKind.Coins, 0.7f);
            Pick(LuckyFindKind.Coins, 0.7f);
            Pick(LuckyFindKind.Multiplier, 0.9f);
            TapAction(p, app);
            Shoot(LuckyMushroomsLook.FlightTotal + 0.8f);
            TapAction(p, app);
            Shoot(LuckyMushroomsLook.PassageSeconds + 0.6f);
            TapAction(p, app);
            Shoot(0.5f);
            Pick(LuckyFindKind.Coins, 0.7f);
            Pick(LuckyFindKind.Booster, 0.7f);
            Pick(LuckyFindKind.Snail, 1.5f);
        }
    }
}
