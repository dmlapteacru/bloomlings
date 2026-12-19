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
    /// Treasure Trail (the owner's pack "Treasure Trail · Pirate Adventure V5 Light" of 2026-12-19; frames 710–729): Home's
    /// bubble, the start on platform 0, a roll's face, a hop in the air, a stop on a prize, a fork with both branches lit, the
    /// branch taken to the merge, the chest at 20 opening and its popup, the cross-fade to Pirate Cove, Cove, the map unfolding
    /// and open at 32 / 60, a closed chest's preview, Moonlight Sea, the final (the open chest, the burst, Twig's joy, then the
    /// reward window), Home after it (the bubble gone), no dice, and the explainer; <c>--treasure-motion</c> writes a play's video
    /// frames.
    /// </summary>
    public static partial class Fixtures
    {
        /// <summary>The preview's fixed clock for Treasure Trail (its window then runs 72 h from it).</summary>
        private static readonly DateTime TreasureClock = new DateTime(2026, 12, 19, 12, 0, 0, DateTimeKind.Local);

        public static IEnumerable<Fixture> TreasureTrail(ContentSet content)
        {
            DesignApp App(string data)
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
                app.LocalClock = () => TreasureClock;
                CloseAll(app);
                return app;
            }

            ReferenceHomeRegions Home(SkiaPainter p) => ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));

            DesignApp Open(SkiaPainter p, string data, int step = 0)
            {
                DesignApp app = App(data);
                app.OpenTreasure();
                Run(app, p, 0.2f);
                if (step > 0)
                {
                    app.Treasure.JumpTo(step);
                    Run(app, p, 0.1f);
                }

                Expect(app.IsOpen(Overlay.MiniGameTreasure), "Treasure Trail open");
                return app;
            }

            yield return new Fixture(710, "treasure-home", "Home with Treasure Trail's bubble (his Twig the pirate by an open chest) at the right under Rooftop Romance, the run's time left on it, opening the game", (p, data) =>
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Box bubble = HomeScreen.BubbleBox(Home(p), app, "minigame:treasure");
                Expect(bubble.Width > 0f, "the treasure bubble");
                Expect(bubble.Top > HomeScreen.BubbleBox(Home(p), app, "minigame:rooftop").Bottom - 1f, "under Rooftop Romance");
                string picture = PainterBase.DecorPrefix + OwnerPictures.TreasureBubble;
                Expect(p.DrawnSprites.Contains(picture) == p.HasSprite(picture), "his Home art when the build carries it");
                Expect(Shows(p, OfferCatalog.TimeLeft(TimeSpan.FromHours(72))), "the run's time left, 72 h");
                Tap(p, bubble);
                Run(app, p, 0.3f);
                Expect(app.IsOpen(Overlay.MiniGameTreasure), "the bubble opens the game");
                Expect(app.Back() && app.Overlays.Count == 0, "back to Home");
                RunTo(app, p, 1.5f);
            });

            yield return new Fixture(711, "treasure-start", "Treasure Trail's start: Twig on the empty platform 0 in Tropical Bay, the next six prizes and the unknown sign beyond, the fog at the horizon, the ship bobbing; the game's info, his logo and the red close, the time left; the scroll, Roll with his die and ×3", (p, data) =>
            {
                DesignApp app = Open(p, data);
                Run(app, p, 1.2f);
                TreasureRegions r = TreasureTrailScreen.Regions(p);
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(new[] { r.Info, r.Close, r.Logo, r.Timer, r.Scroll, r.Roll, r.Count }.All(b => b.Within(safe)), "the controls in the safe area");
                Expect(r.Logo.Bottom < r.Timer.Top + 1f && r.Info.Right < r.Logo.Left && r.Logo.Right < r.Close.Left, "info, the logo, close; the timer under the logo");
                Expect(r.Scroll.Right < r.Roll.Left && r.Roll.Right < r.Count.Left, "the scroll, Roll, the dice left");
                foreach (string picture in new[] { TreasureTrailScreen.Logo, TreasureTrailScreen.Sea("Bay"), TreasureTrailScreen.Shore, TreasureTrailScreen.Ship, TreasureTrailScreen.Platform, TreasureTrailScreen.Bridge, TreasureTrailScreen.Unknown, TreasureTrailScreen.Fog, TreasureTrailScreen.Scroll, TreasureTrailScreen.Die })
                {
                    Expect(p.DrawnSprites.Contains(picture) == p.HasSprite(picture), "his " + picture + " when the build carries it");
                }

                TreasureTrailGame game = app.Treasure.Game;
                Expect(game.Position == 0 && game.Dice == TreasureTrailGame.StartDice, "on platform 0 with the dice to start");
                Expect(Shows(p, PlaytestText.F("offer.times", TreasureTrailGame.StartDice)) && Shows(p, PlaytestText.T("minigame.treasure.roll")), "Roll and ×3");
                Expect(p.Slots.Contains("ui.button.primary") && p.Slots.Contains("ui.close.round"), "the game's green pill and red close");
            });

            yield return new Fixture(712, "treasure-roll", "A roll: a die spent (×2), his face of the throw spinning over Roll's place before the first hop", (p, data) =>
            {
                DesignApp app = Open(p, data);
                Run(app, p, 0.6f);
                app.Treasure.Game.ForceNext = 3;
                Tap(p, TreasureTrailScreen.Regions(p).Roll);
                Run(app, p, TreasureTrailLook.SpinSeconds * 0.6f);
                TreasureTrailGame game = app.Treasure.Game;
                Expect(game.Dice == TreasureTrailGame.StartDice - 1 && game.Roll == 3 && game.Phase == TreasurePhase.Moving, "a die spent, a 3 thrown");
                Expect(game.Position == 0 && game.Remaining == 3, "the roll saved before the first hop");
            });

            yield return new Fixture(713, "treasure-jump", "A hop in the air: Twig in his jump pose rising in his arc, the path moving under him, his face of the throw (3) over Roll", (p, data) =>
            {
                DesignApp app = Open(p, data);
                Run(app, p, 0.6f);
                app.Treasure.Game.ForceNext = 3;
                Tap(p, TreasureTrailScreen.Regions(p).Roll);
                Run(app, p, TreasureTrailLook.DiceSeconds + (TreasureTrailLayout.HopSeconds * 0.45f));
                Expect(app.Treasure.Hopping(app.Treasure.Clock), "in the air");
                string jump = PainterBase.DecorPrefix + OwnerPictures.TreasureTwig("jump");
                Expect(p.DrawnSprites.Contains(jump) == p.HasSprite(jump), "his jump pose");
            });

            yield return new Fixture(714, "treasure-stop", "A stop on a prize: three hops to cell 3, its 10 coins rising over Twig (+10), the dice left ×2", (p, data) =>
            {
                DesignApp app = Open(p, data);
                Run(app, p, 0.6f);
                app.Treasure.Game.ForceNext = 3;
                Tap(p, TreasureTrailScreen.Regions(p).Roll);
                Run(app, p, TreasureTrailLook.DiceSeconds + (3f * TreasureTrailLayout.HopSeconds) + 0.25f);
                TreasureTrailGame game = app.Treasure.Game;
                Expect(game.Position == 3 && game.Phase == TreasurePhase.Idle, "stopped on 3");
                Expect(game.Earned.Count == 1 && game.Earned[0].Prize.Coins == 10, "only the stop paid, once");
                Expect(app.Meta.Events.Credited(TreasureTrailGame.RewardKey(app.Meta.Save.LocalPlayerId, game.RunId, game.Earned[0])), "credited under its key");
                Expect(Shows(p, PlaytestText.F("minigame.treasure.plus", 10)) && p.Slots.Contains("ui.minigame.treasure.caption"), "+10 over Twig");
            });

            yield return new Fixture(715, "treasure-fork", "A fork (7 + 4): Twig stopped at 8 with three steps in hand, both branches lit with the album's arrows (left coins, right Return), Choose your path!", (p, data) =>
            {
                DesignApp app = Open(p, data, 7);
                app.Treasure.Game.ForceNext = 4;
                Tap(p, TreasureTrailScreen.Regions(p).Roll);
                Run(app, p, TreasureTrailLook.DiceSeconds + TreasureTrailLayout.HopSeconds + 0.6f);
                TreasureTrailGame game = app.Treasure.Game;
                Expect(game.Position == 8 && game.Phase == TreasurePhase.Choice && game.Remaining == 3, "the choice at 8 before the next hop");
                Expect(p.Slots.Contains("ui.minigame.treasure.fork") && Shows(p, PlaytestText.T("minigame.treasure.choose")), "both branches lit");
            });

            yield return new Fixture(716, "treasure-branch", "The right branch taken: Twig on 9R and 10R to the merge at 11 (its Return), the left branch faded and closed for the run", (p, data) =>
            {
                DesignApp app = Open(p, data, 7);
                app.Treasure.Game.ForceNext = 4;
                Tap(p, TreasureTrailScreen.Regions(p).Roll);
                Run(app, p, TreasureTrailLook.DiceSeconds + TreasureTrailLayout.HopSeconds + 0.6f);
                TapBranch(p, app, TreasureBranch.Right);
                Run(app, p, TreasureTrailSession.AfterChoice + (3f * TreasureTrailLayout.HopSeconds) + 0.3f);
                TreasureTrailGame game = app.Treasure.Game;
                Expect(game.Position == 11 && game.Branches[0] == TreasureBranch.Right && game.Phase == TreasurePhase.Idle, "merged at 11 on the right branch");
                Expect(game.Earned.Count == 1 && game.Earned[0].Step == 11 && game.Earned[0].Prize.Return == 1, "only 11's Return paid");
                // For the picture: the next roll from 11, Twig in the air.
                game.ForceNext = 2;
                Tap(p, TreasureTrailScreen.Regions(p).Roll);
                Run(app, p, TreasureTrailLook.DiceSeconds + 0.2f);
            });

            yield return new Fixture(717, "treasure-chest", "The chest at 20 (17 + 3): Twig beside the island's chest, its hop and opening, its coins and Return flying out", (p, data) =>
            {
                DesignApp app = Open(p, data, 17);
                app.Treasure.Game.ForceNext = 3;
                Tap(p, TreasureTrailScreen.Regions(p).Roll);
                Run(app, p, TreasureTrailLook.DiceSeconds + (3f * TreasureTrailLayout.HopSeconds) + TreasureTrailLook.OpenAt + 0.25f);
                TreasureTrailGame game = app.Treasure.Game;
                Expect(game.Position == 20 && game.Phase == TreasurePhase.Chest, "at the chest, waiting for its Claim");
                string open = PainterBase.DecorPrefix + OwnerPictures.TreasureChest(TreasureChestTier.Small, true);
                Expect(p.DrawnSprites.Contains(open) == p.HasSprite(open), "the small chest open");
                Expect(p.Slots.Contains("ui.minigame.treasure.island"), "the reward island");
            });

            yield return new Fixture(718, "treasure-chest-popup", "The chest's reward in the game's orange popup: the open small chest, 50 coins and Return ×1, Claim", (p, data) =>
            {
                DesignApp app = Open(p, data, 17);
                app.Treasure.Game.ForceNext = 3;
                Tap(p, TreasureTrailScreen.Regions(p).Roll);
                Run(app, p, TreasureTrailLook.DiceSeconds + (3f * TreasureTrailLayout.HopSeconds) + TreasureTrailLook.PopupAt + 0.5f);
                Expect(app.Treasure.PopupShown(app.Treasure.Clock) && p.Slots.Contains("ui.minigame.treasure.reward"), "the popup");
                Expect(Shows(p, PlaytestText.T("minigame.treasure.claim")) && Shows(p, NumberText.Group(50)), "Claim, 50");
                Expect(p.Slots.Contains("ui.popup.frame") || p.Slots.Contains("ui.card.frame"), "the game's popup card");
            });

            yield return new Fixture(719, "treasure-crossfade", "Claim at 20 with steps in hand (18 + 4): Pirate Cove's sea fading in over Tropical Bay, its title on the pill, the path beyond the chest appearing", (p, data) =>
            {
                DesignApp app = Open(p, data, 18);
                TreasureTrailSession s = app.Treasure;
                s.Game.ForceNext = 4;
                Tap(p, TreasureTrailScreen.Regions(p).Roll);
                Run(app, p, TreasureTrailLook.DiceSeconds + (2f * TreasureTrailLayout.HopSeconds) + TreasureTrailLook.PopupAt + 0.4f);
                Expect(s.Game.Position == 20 && s.Game.Remaining == 2, "at the chest, two steps in hand");
                Tap(p, TreasureTrailScreen.ClaimBox(p));
                Run(app, p, 0.1f);
                Expect(s.Game.ChestsClaimed[0] && s.CrossAt != TreasureTrailSession.Never, "claimed, the cross-fade on");
                Expect(app.Meta.Events.Credited(TreasureTrailGame.RewardKey(app.Meta.Save.LocalPlayerId, s.Game.RunId, s.Game.Earned[s.Game.Earned.Count - 1])), "the chest credited");
                Run(app, p, TreasureTrailLayout.CrossfadeSeconds * 0.5f);
                Expect(Shows(p, PlaytestText.T("minigame.treasure.region.cove")), "Pirate Cove's title");
            });

            yield return new Fixture(720, "treasure-cove", "Pirate Cove at 32: its sea, the ship, the path on (its offsets mirrored), Twig waiting", (p, data) =>
            {
                DesignApp app = Open(p, data, 32);
                Run(app, p, 0.8f);
                Expect(app.Treasure.ShownStage == 1, "Pirate Cove");
                string sea = TreasureTrailScreen.Sea("Cove");
                Expect(p.DrawnSprites.Contains(sea) == p.HasSprite(sea), "his Cove");
            });

            yield return new Fixture(721, "treasure-map-unfold", "The map unfolding from the scroll (0.12 s of 0.25) over the shaded board at 32 / 60", (p, data) =>
            {
                DesignApp app = Open(p, data, 32);
                Run(app, p, 0.3f);
                Tap(p, TreasureTrailScreen.Regions(p).Scroll);
                Run(app, p, 0.12f);
                Expect(app.Treasure.MapShown(app.Treasure.Clock) && p.Slots.Contains("ui.minigame.treasure.map"), "unfolding");
            });

            yield return new Fixture(722, "treasure-map", "The map at 32 / 60 (the brief's §4.4): the route dashed by arc length, the first chest open with the game's check, the second closed, the cross on the last, the marker 60% of the way from the first island to the second, Treasure Map, the red close", (p, data) =>
            {
                DesignApp app = Open(p, data, 32);
                Run(app, p, 0.3f);
                Tap(p, TreasureTrailScreen.Regions(p).Scroll);
                Run(app, p, 0.5f);
                TreasureTrailGame game = app.Treasure.Game;
                (int segment, float fraction) = TreasureTrailLook.MarkerPlace(game.Expedition, 32, false);
                Expect(segment == 1 && Math.Abs(fraction - 0.6f) < 1e-4f, "the marker 60% along the second segment");
                Expect(Shows(p, PlaytestText.F("minigame.treasure.progress", 32, 60)) && Shows(p, PlaytestText.T("minigame.treasure.map")), "32 / 60, Treasure Map");
                Expect(game.ChestsClaimed[0] && !game.ChestsClaimed[1] && p.Slots.Contains("ui.check.round") == p.HasSprite(PainterBase.DecorPrefix + OwnerPictures.CheckRound), "the first open with the check");
                string cross = TreasureTrailScreen.Cross;
                Expect(p.DrawnSprites.Contains(cross) == p.HasSprite(cross), "the cross on the last");
                int position = game.Position;
                Expect(app.Back() && app.Treasure.MapClosingAt != TreasureTrailSession.Never && game.Position == position, "back folds the map, the step kept");
                Run(app, p, 0.4f);
                Expect(!app.Treasure.MapShown(app.Treasure.Clock) && app.IsOpen(Overlay.MiniGameTreasure), "the board again");
                Tap(p, TreasureTrailScreen.Regions(p).Scroll);
                Run(app, p, 0.5f);
            });

            yield return new Fixture(723, "treasure-map-tip", "A closed chest's preview on the map: the grand chest's contents (200 coins, Extra Slot and Bloom Burst) in the game's tooltip, 28 steps to go, nothing credited", (p, data) =>
            {
                DesignApp app = Open(p, data, 32);
                Run(app, p, 0.3f);
                Tap(p, TreasureTrailScreen.Regions(p).Scroll);
                Run(app, p, 0.5f);
                int coins = app.Meta.Economy.Petals;
                TreasureMapRegions m = TreasureTrailLook.Map(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets));
                (float tx, float ty, float tw, float th) = TreasureTrailLook.ChestTouch(2);
                Tap(p, m.Frame.Box(tx, ty, tw, th));
                Run(app, p, 0.4f);
                Expect(app.Treasure.Tip == 2 && p.Slots.Contains("ui.minigame.treasure.tip"), "the grand chest's preview");
                Expect(Shows(p, PlaytestText.F("minigame.treasure.tip", 28)) && Shows(p, NumberText.Group(200)), "28 steps to go, 200");
                Expect(app.Meta.Economy.Petals == coins, "the wallet untouched");
                Expect(app.Back() && app.Treasure.Tip < 0 && app.Treasure.MapAt != TreasureTrailSession.Never && app.Treasure.MapClosingAt == TreasureTrailSession.Never, "back closes the preview first");
                Run(app, p, 0.1f);
                Tap(p, m.Frame.Box(tx, ty, tw, th));
                Run(app, p, 0.4f);
            });

            yield return new Fixture(724, "treasure-moon", "Moonlight Sea at 57: the night sea without the ship, the grand chest's island coming into view three steps ahead, the fog gone near it", (p, data) =>
            {
                DesignApp app = Open(p, data, 57);
                Run(app, p, 0.8f);
                Expect(app.Treasure.ShownStage == 2 && !TreasureTrailLook.HasShip(app.Treasure.Game.Expedition.Stages[2].Region.Id), "Moonlight Sea, no ship");
                string island = TreasureTrailScreen.Island("Moon");
                Expect(p.DrawnSprites.Contains(island) == p.HasSprite(island), "his moon island");
            });

            yield return new Fixture(725, "treasure-final", "The final (57 + 4): Twig landed beside the grand chest, the controls and the timer hidden, the chest open, the game's sparkles bursting, the prizes flying out, Twig's joy", (p, data) =>
            {
                DesignApp app = Open(p, data, 57);
                app.Treasure.Game.ForceNext = 4;
                Tap(p, TreasureTrailScreen.Regions(p).Roll);
                Run(app, p, TreasureTrailLook.DiceSeconds + (3f * TreasureTrailLayout.HopSeconds) + TreasureTrailLook.OpenAt + 0.3f);
                TreasureTrailGame game = app.Treasure.Game;
                Expect(game.Position == 60 && game.Phase == TreasurePhase.Chest && game.Remaining == 1, "at the grand chest, one step left over");
                string joy = PainterBase.DecorPrefix + OwnerPictures.TreasureTwig("joy");
                Expect(p.DrawnSprites.Contains(joy) == p.HasSprite(joy) && p.Slots.Contains("ui.minigame.treasure.final"), "Twig's joy, the burst");
            });

            yield return new Fixture(726, "treasure-final-reward", "The final's reward window: Treasure found!, the open grand chest, 200 coins, Extra Slot ×1 and Bloom Burst ×1, Claim", (p, data) =>
            {
                DesignApp app = Open(p, data, 57);
                app.Treasure.Game.ForceNext = 4;
                Tap(p, TreasureTrailScreen.Regions(p).Roll);
                Run(app, p, TreasureTrailLook.DiceSeconds + (3f * TreasureTrailLayout.HopSeconds) + TreasureTrailLook.FinalPopupAt + 0.5f);
                Expect(Shows(p, PlaytestText.T("minigame.treasure.final_title")) && Shows(p, PlaytestText.T("minigame.treasure.claim")), "Treasure found!, Claim");
            });

            yield return new Fixture(727, "treasure-home-done", "Home after the final's Claim: the grand chest credited once, the expedition over, the treasure bubble gone until the next launch", (p, data) =>
            {
                DesignApp app = Open(p, data, 57);
                TreasureTrailSession s = app.Treasure;
                s.Game.ForceNext = 4;
                Tap(p, TreasureTrailScreen.Regions(p).Roll);
                Run(app, p, TreasureTrailLook.DiceSeconds + (3f * TreasureTrailLayout.HopSeconds) + TreasureTrailLook.FinalPopupAt + 0.5f);
                int coins = app.Meta.Economy.Petals;
                Tap(p, TreasureTrailScreen.ClaimBox(p));
                Run(app, p, 0.2f);
                Expect(s.Game.Finished && s.FinalClaimed && app.Overlays.Count == 0, "the expedition over, back on Home");
                Expect(app.Meta.Economy.Petals == coins + 200, "200 coins credited");
                int dice = s.Game.Dice;
                s.AddDice(3);
                Expect(s.Game.Dice == dice, "no dice once the expedition is over");
                RunTo(app, p, 1.5f);
                Expect(HomeScreen.BubbleBox(Home(p), app, "minigame:treasure").Width <= 0f, "no treasure bubble");
                var again = new TreasureTrailSession(data);
                Expect(again.Game.Finished && again.Game.ChestsClaimed.All(c => c) && again.Game.Earned.Count(e => e.Source == TreasureSource.Chest) == 1, "written: the run read back over, the grand chest earned once");
            });

            yield return new Fixture(728, "treasure-empty", "No dice left: the dice's pill at ×0 with its plus, Roll greyed, the line to win levels; a tap on the pill gives ten (the prototype's test)", (p, data) =>
            {
                DesignApp app = Open(p, data, 5);
                app.Treasure.AddDice(-100);
                Run(app, p, 0.4f);
                TreasureRegions r = TreasureTrailScreen.Regions(p);
                Tap(p, r.Roll);
                Run(app, p, 0.1f);
                Expect(app.Treasure.EmptyAt != TreasureTrailSession.Never && app.Treasure.Game.Phase == TreasurePhase.Idle, "Roll with no die shakes the stock");
                Expect(Shows(p, PlaytestText.T("minigame.treasure.empty")), "how to get dice");
                Tap(p, r.Count);
                Run(app, p, 0.1f);
                Expect(app.Treasure.Game.Dice == TreasureTrailGame.TestDice, "ten more");
                app.Treasure.AddDice(-100);
                Run(app, p, 0.5f);
            });

            yield return new Fixture(729, "treasure-explainer", "Treasure Trail's explainer: Roll lit (a die a roll, 1 to 4 cells), the path ahead lit (a cell pays where Twig stops), a fork (left coins, right boosters), the chest at a region's end, the map's scroll lit", (p, data) =>
            {
                DesignApp app = Open(p, data);
                Run(app, p, 0.3f);
                Tap(p, TreasureTrailScreen.Regions(p).Info);
                Run(app, p, 4.5f);
                Expect(app.IsOpen(Overlay.Explainer) && p.Slots.Contains("ui.explainer"), "the (i) opens the explainer");
            });
        }

        /// <summary>A tap on a fork's branch (its first cell) as Twig waits at the fork.</summary>
        private static void TapBranch(SkiaPainter p, DesignApp app, TreasureBranch branch)
        {
            TreasureTrailGame game = app.Treasure.Game;
            TreasureFork fork = game.PendingFork ?? throw new InvalidOperationException("expected: a fork waiting");
            TreasureCellPose c = TreasureTrailLook.Point(game.Expedition, fork.After + 1, branch, game.Position);
            TreasureRegions r = TreasureTrailScreen.Regions(p);
            Tap(p, r.World.Box(c.X, c.Y, c.W * 0.5f, c.W * 0.3f));
        }

        /// <summary>
        /// A play's video (<c>--treasure-motion</c>): rolls from the start (a stop with its prize), the fork at 8 and the left branch,
        /// the chest at 20 with its popup and Claim, the cross-fade to Pirate Cove, the map unfolding at 32 and folding, then the
        /// final at 60 with its Claim, as half-size PNG frames at 30 a second into <paramref name="folder"/>.
        /// </summary>
        public static void TreasureMotionVideo(ContentSet content, string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "treasure-motion");
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            app.LocalClock = () => TreasureClock;
            CloseAll(app);
            app.OpenTreasure();
            TreasureTrailSession s = app.Treasure;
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

            void Roll(int value, float after)
            {
                s.Game.ForceNext = value;
                Tap(p, TreasureTrailScreen.Regions(p).Roll);
                Shoot(after);
            }

            float Hops(int k) => TreasureTrailLook.DiceSeconds + (k * TreasureTrailLayout.HopSeconds);

            s.AddDice(10);
            Shoot(0.8f);
            Roll(3, Hops(3) + 1.0f);
            Roll(4, Hops(4) + 0.6f);
            Roll(1, Hops(1) + 1.0f);
            TapBranch(p, app, TreasureBranch.Left);
            Shoot(0.6f);
            Roll(4, Hops(4) + 0.8f);
            s.JumpTo(17);
            Shoot(0.6f);
            Roll(4, Hops(3) + TreasureTrailLook.PopupAt + 0.9f);
            Tap(p, TreasureTrailScreen.ClaimBox(p));
            Shoot(TreasureTrailLayout.CrossfadeSeconds + TreasureTrailLayout.HopSeconds + 0.8f);
            s.JumpTo(32);
            Shoot(0.5f);
            Tap(p, TreasureTrailScreen.Regions(p).Scroll);
            Shoot(1.6f);
            app.Back();
            Shoot(0.6f);
            s.JumpTo(57);
            Shoot(0.6f);
            Roll(3, Hops(3) + TreasureTrailLook.FinalPopupAt + 1.2f);
            Tap(p, TreasureTrailScreen.ClaimBox(p));
            Shoot(0.8f);
        }
    }
}
