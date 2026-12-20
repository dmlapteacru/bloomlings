using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Garden Race (the owner's GardenRace_Unity_Assets.zip of 2026-12-20; frames 760–767): Home's bubble, the race opened fresh,
    /// mid-race as his demo (74 snails, two wins in a row, ×5 next), a Super Hard win overtaking with the glide, a chest's tooltip,
    /// a lost level ending the streak, the race over with its result and the prize credited once, and its explainer.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> GardenRace(ContentSet content)
        {
            ReferenceHomeRegions Home(SkiaPainter p) => ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));

            DesignApp OnHome(SkiaPainter p, string data)
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 39);
                CloseAll(app);
                RunTo(app, p, 1.5f);
                return app;
            }

            DesignApp Open(SkiaPainter p, string data, float settle, TimeSpan? ago = null, int score = 0, int streak = 0)
            {
                DesignApp app = OnHome(p, data);
                if (ago is TimeSpan since)
                {
                    app.Race.Set(app.LocalNow, since, score, streak);
                }

                Box bubble = HomeScreen.BubbleBox(Home(p), app, GardenRaceScreen.BubbleKey);
                Expect(bubble.Width > 0f, "the race's bubble on Home");
                Tap(p, bubble);
                Run(app, p, settle);
                Expect(app.IsOpen(Overlay.GardenRace), "the bubble opens the race");
                return app;
            }

            void ExpectPage(DesignApp app, SkiaPainter p)
            {
                p.Slots.Clear();
                Run(app, p, 0.05f);
                GardenRaceGame g = app.Race.Game!;
                Expect(p.Slots.Contains("ui.gardenrace") && p.Slots.Contains("ui.gardenrace.scene") && p.Slots.Contains("ui.gardenrace.header"), "the page, his scene and header");
                Expect(Shows(p, app.Race.TimerText(app.LocalNow)), "the time left on his timer pill");
                Expect(Shows(p, PlaytestText.T("gardenrace.goal")), "his goal plaque");
                Expect(Shows(p, PlaytestText.T("gardenrace.you")), "You on the player's plaque");
                foreach (GardenRacer racer in GardenRacePlan.Racers.Where(x => x.Id != 0))
                {
                    Expect(Shows(p, racer.Name), racer.Name + "'s plaque");
                }

                foreach (string place in new[] { "1", "2", "3", "4", "5" })
                {
                    Expect(Shows(p, place), "place " + place + " on its medal");
                }

                Expect(p.Slots.Contains("ui.gardenrace.chest") && p.Slots.Contains("ui.gardenrace.racer") && p.Slots.Contains("ui.gardenrace.streak"), "the chests, the racers and the streak");
                Expect(p.Slots.Contains("ui.gardenrace.finish"), "the finish line before the chests");
                Expect(app.Race.Lanes[0] == GardenRacePlan.PlayerLane, "the player on the middle lane");
                string[] riders = app.Race.Riders(app);
                Expect(riders[0] == app.Meta.Profile.Avatar.Family.ToString().ToLowerInvariant(), "the player's racer the avatar's hero: " + riders[0]);
                Expect(riders.All(x => GardenRacePlan.Heroes.Contains(x)), "only the four heroes");
                Expect(p.DrawnSprites.Contains(GardenRaceScreen.Racer(riders[0])) || !p.HasSprite(GardenRaceScreen.Racer(riders[0])), "the player's hero drawn");
                Expect(Shows(p, PlaytestText.T("gardenrace.streak")) && Shows(p, PlaytestText.F("offer.times", 10)), "Win Streak with ×1 to ×10");
                Expect(Shows(p, PlaytestText.T("common.play")), "Play");
                Expect(Shows(p, NumberText.Group(g.Score)), "the player's snails: " + g.Score);
                Expect(p.Slots.Contains("ui.info.round") && (p.Slots.Contains("ui.close.round") || p.Slots.Contains("ui.close")), "the game's (i) and red round close");
            }

            yield return new Fixture(760, "gardenrace-bubble", "Home at Level 40: the Garden Race bubble at the right under the Bloom Pass, his Sprig on the snail, the race's time left on it", (p, data) =>
            {
                DesignApp app = OnHome(p, data);
                p.Slots.Clear();
                Run(app, p, 0.1f);
                Expect(p.Slots.Contains("ui.home.bubble.gardenrace"), "the race's bubble drawn");
                Expect(Shows(p, PlaytestText.T("gardenrace.bubble")), "its label");
                Expect(Shows(p, app.Race.BubbleText(app.LocalNow)), "the race's time left on it");
            });

            yield return new Fixture(761, "gardenrace-open", "The race opened fresh: 01:59:59 left, all five at the start (0 snails), You at place 1 by the order (none has reached a score yet, then the id), his chests at the lanes' ends, Win Streak at ×1", (p, data) =>
            {
                DesignApp app = Open(p, data, 0.6f);
                ExpectPage(app, p);
                Expect(app.Race.Game!.Score == 0 && app.Race.Game.Streak == 0, "a fresh race");
            });

            yield return new Fixture(762, "gardenrace-demo", "Mid-race as his demo: 35 minutes in, You with 74 snails after two wins in a row (×5 next, the current slot bigger), the others' simulated scores, the pointer over You, the chest of the player's place glowing", (p, data) =>
            {
                DesignApp app = Open(p, data, 0.6f, TimeSpan.FromMinutes(35), 74, 2);
                ExpectPage(app, p);
                Expect(app.Race.Game!.Multiplier == 5, "×5 for the next win");
                Expect(Shows(p, "74"), "74 snails on the player's plaque");
            });

            yield return new Fixture(763, "gardenrace-overtake", "A Super Hard win at ×5 (15 snails) with the page open, 0.3 s into the glide: You moving up past the others, drawn over them; ×10 next", (p, data) =>
            {
                DesignApp app = Open(p, data, 0.6f, TimeSpan.FromMinutes(35), 74, 2);
                int before = app.Race.Game!.Place(app.LocalNow.ToUniversalTime());
                int got = app.Race.Win(3, app.LocalNow);
                Expect(got == 15, "3 snails × 5 = " + got);
                Run(app, p, 0.3f);
                Expect(app.Race.Moving(app.Now), "the racers gliding to their new places");
                Expect(app.Race.Game.Multiplier == 10 && app.Race.Game.Score == 89, "89 snails, ×10 next");
                Expect(app.Race.Game.Place(app.LocalNow.ToUniversalTime()) <= before, "no lower than before");
            });

            yield return new Fixture(764, "gardenrace-tooltip", "Mid-race, the leader's chest tapped: his tooltip under it with the prize (300 coins, Bloom Burst ×2)", (p, data) =>
            {
                DesignApp app = Open(p, data, 0.6f, TimeSpan.FromMinutes(35), 74, 2);
                GardenRaceRegions r = GardenRaceLook.Layout(p.Width, p.Height, p.Insets);
                GardenStanding first = app.Race.Game!.Standings(app.LocalNow.ToUniversalTime())[0];
                Tap(p, GardenRaceLook.Chest(r, app.Race.Lanes[first.Racer.Id]));
                Run(app, p, 0.1f);
                Expect(app.Race.Tip == 0 && p.Slots.Contains("ui.gardenrace.tooltip"), "the chest's tooltip");
                Expect(Shows(p, NumberText.Group(GardenRacePlan.Prizes[0].Coins)) && Shows(p, PlaytestText.F("offer.times", 2)), "300 and ×2");
            });

            yield return new Fixture(765, "gardenrace-lost", "A level of the main run lost after two wins in a row: the snails stay (74), the streak back to ×1", (p, data) =>
            {
                DesignApp app = Open(p, data, 0.6f, TimeSpan.FromMinutes(35), 74, 2);
                app.Race.Lose();
                Run(app, p, 0.1f);
                Expect(app.Race.Game!.Score == 74 && app.Race.Game.Multiplier == 1, "74 kept, ×1 next");
                ExpectPage(app, p);
            });

            yield return new Fixture(766, "gardenrace-result", "The race over (two hours and a minute in) with You first: the result's card, Place 1, the gold chest in its glow with 300 coins and Bloom Burst ×2, Claim; the prize credited once", (p, data) =>
            {
                DesignApp app = Open(p, data, 0.6f, TimeSpan.FromMinutes(121), 2000, 0);
                Run(app, p, 1f);
                Expect(app.Race.ResultWaits(app.LocalNow), "the result waits");
                Expect(Shows(p, PlaytestText.T("gardenrace.over")) && Shows(p, PlaytestText.F("gardenrace.place", 1)), "Race over! Place 1");
                Expect(Shows(p, PlaytestText.T("gardenrace.claim")), "Claim");
                string raceId = app.Race.Game!.RaceId;
                string key = app.Race.Game.PrizeKey(app.Meta.Save.LocalPlayerId);
                long coins = app.Meta.Economy.Petals;
                int burst = app.Meta.Save.Boosters.Get(BoosterKind.BloomBurst);
                Expect(app.Race.TakeResult(app.LocalNow), "Claim takes it");
                Expect(app.Meta.Economy.Petals == coins + 300 && app.Meta.Save.Boosters.Get(BoosterKind.BloomBurst) == burst + 2, "300 coins and two Bloom Bursts credited");
                Expect(app.Meta.Events.Credited(key) && app.Race.Game.RaceId != raceId, "under its key, and the next race started");
                Expect(!app.Race.TakeResult(app.LocalNow) && app.Meta.Economy.Petals == coins + 300, "nothing paid again");
                app.Race.Set(app.LocalNow, TimeSpan.FromMinutes(121), 2000, 0);
                p.Slots.Clear();
                Run(app, p, 1f);
            });

            yield return new Fixture(767, "gardenrace-explainer", "The race's (i) mid-race: the explainer over the page, the goal plaque lit (win levels to collect snails), the chests lit, the win streak lit, Tap to continue", (p, data) =>
            {
                DesignApp app = Open(p, data, 0.6f, TimeSpan.FromMinutes(35), 74, 2);
                GardenRaceRegions r = GardenRaceLook.Layout(p.Width, p.Height, p.Insets);
                Tap(p, r.Info);
                Run(app, p, 3f);
                Expect(app.IsOpen(Overlay.Explainer), "the (i) opens the explainer");
                Expect(app.OpenExplainerClock is { } clock && clock.Items == 3, "three items");
                Expect(Shows(p, PlaytestText.T("explainer.tap")), "Tap to continue");
            });
        }
    }
}
