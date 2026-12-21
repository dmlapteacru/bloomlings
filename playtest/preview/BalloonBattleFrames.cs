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
    /// Balloon Battle (the owner's BalloonBattle_Assets.zip and mockup of 2026-12-21; frames 810–818): Home's bubble, the race opened
    /// fresh, the entry from what the player saw last (slowing down on the meadow, the whoosh up with the swap and the chests flying,
    /// settled in the sky), a win's glide while open, a chest's tooltip, the result and the explainer; <c>--balloon-motion</c> writes
    /// the entry's and a glide's video frames.
    /// </summary>
    public static partial class Fixtures
    {
        /// <summary>The player 4th the last time (between the others' third and fourth), the others a little behind where they are now.</summary>
        private static int[] BalloonSeen(DesignApp app)
        {
            GardenStanding[] now = app.Balloon.Race.Game!.Standings(app.LocalNow.ToUniversalTime());
            var seen = new int[5];
            var others = new List<int>();
            foreach (GardenStanding st in now)
            {
                seen[st.Racer.Id] = Math.Max(0, (int)(st.Score * 0.8f));
                if (st.Racer.Id != 0)
                {
                    others.Add(seen[st.Racer.Id]);
                }
            }

            // The player between the third and the fourth of the others (4th), where there is room.
            others.Sort((a, b) => b.CompareTo(a));
            seen[0] = Math.Min(now.First(x => x.Racer.Id == 0).Score, (others[2] + others[3] + 1) / 2);
            return seen;
        }

        /// <summary>
        /// The race 84 minutes in, two wins in a row (×5 next), the player 2nd between the leader and the third (as the mockup), and
        /// what the player saw last: 4th, the others a little behind.
        /// </summary>
        private static void MidRace(DesignApp app)
        {
            app.Balloon.Race.Set(app.LocalNow, TimeSpan.FromMinutes(84), 0, 2);
            GardenStanding[] bots = app.Balloon.Race.Game!.Standings(app.LocalNow.ToUniversalTime()).Where(x => x.Racer.Id != 0).ToArray();
            int score = Math.Max(bots[1].Score + 1, (bots[0].Score + bots[1].Score) / 2);
            app.Balloon.Race.Set(app.LocalNow, TimeSpan.FromMinutes(84), score, 2);
            app.Balloon.SetSeen(BalloonSeen(app));
        }

        public static IEnumerable<Fixture> BalloonBattle(ContentSet content)
        {
            ReferenceHomeRegions Home(SkiaPainter p) => ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));

            DesignApp OnHome(SkiaPainter p, string data)
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 57);
                CloseAll(app);
                RunTo(app, p, 1.5f);
                return app;
            }

            DesignApp Open(SkiaPainter p, string data, float settle, bool mid = true)
            {
                DesignApp app = OnHome(p, data);
                if (mid)
                {
                    MidRace(app);
                }

                Box bubble = HomeScreen.BubbleBox(Home(p), app, BalloonBattleScreen.BubbleKey);
                Expect(bubble.Width > 0f, "the balloons' bubble on Home");
                Tap(p, bubble);
                Run(app, p, settle);
                Expect(app.IsOpen(Overlay.BalloonBattle), "the bubble opens Balloon Battle");
                return app;
            }

            void ExpectPage(DesignApp app, SkiaPainter p)
            {
                p.Slots.Clear();
                Run(app, p, 0.05f);
                GardenRaceGame g = app.Balloon.Race.Game!;
                foreach (string slot in new[] { "ui.balloonbattle", "ui.balloonbattle.sky", "ui.balloonbattle.balloon", "ui.balloonbattle.face", "ui.balloonbattle.medal", "ui.balloonbattle.chest", "ui.balloonbattle.you", "ui.balloonbattle.halo", "ui.balloonbattle.header", "ui.balloonbattle.timer", "ui.balloonbattle.streak", "ui.balloonbattle.play" })
                {
                    Expect(p.Slots.Contains(slot), slot + " drawn");
                }

                Expect(Shows(p, app.Balloon.TimerText(app.LocalNow)), "the time left on its pill: " + app.Balloon.TimerText(app.LocalNow));
                Expect(Shows(p, PlaytestText.T("balloonbattle.you")), "YOU under the player's basket");
                Expect(Shows(p, NumberText.Group(g.Score)), "the player's points on the envelope: " + g.Score);
                Expect(Shows(p, PlaytestText.F("offer.times", 10)), "the streak up to ×10");
                Expect(Shows(p, PlaytestText.F("common.level", NumberText.Group(app.Meta.CurrentLevel))), "Level N");
                Expect(p.Slots.Contains("ui.info.round") && p.Slots.Contains("ui.back.red"), "the red back and the blue (i)");
                BalloonRegions r = BalloonBattleScreen.Regions(p);
                Expect(r.Back.Within(r.Safe) && r.Info.Within(r.Safe) && r.Play.Within(r.Safe), "the buttons in the safe area");
            }

            yield return new Fixture(810, "balloonbattle-bubble", "Home at Level 58: the Balloon Battle bubble at the right under Garden Race, his lime balloon, the race's time left on it", (p, data) =>
            {
                DesignApp app = OnHome(p, data);
                p.Slots.Clear();
                Run(app, p, 0.1f);
                Expect(p.Slots.Contains("ui.home.bubble.balloonbattle"), "the bubble drawn");
                Expect(Shows(p, app.Balloon.Race.BubbleText(app.LocalNow)), "the race's time left on it");
            });

            yield return new Fixture(811, "balloonbattle-open", "The race opened fresh: 2h 0m left, all five at 0 points, You first by the order, nothing changed so no entry, resting in the sky, the chests of places 1 to 3 at their baskets, the streak at ×1", (p, data) =>
            {
                DesignApp app = Open(p, data, BalloonBattleLook.EntrySeconds + 0.5f, mid: false);
                ExpectPage(app, p);
                Expect(app.Balloon.Race.Game!.Score == 0, "a fresh race");
                Expect(app.Balloon.Show == BalloonShow.None, "nothing changed: no whoosh, no rise");
            });

            yield return new Fixture(812, "balloonbattle-slowing", "Mid-race, the page opened 0.7 s ago: last time You were 4th, now 2nd after two wins in a row; still on the meadow, everything slowing down almost to a stop and dipping before the whoosh", (p, data) =>
            {
                DesignApp app = Open(p, data, 0.7f);
                Expect(BalloonBattleLook.Pace(0.7f) < 0.5f && BalloonBattleLook.DipAt(0.7f) > 0f, "slowing down and dipping");
                Expect(Shows(p, NumberText.Group(app.Balloon.FromScore(0))), "the score the player saw last: " + app.Balloon.FromScore(0));
                Expect(app.Balloon.FromPlace(0) > app.Balloon.ToPlace(0), "You were lower: " + app.Balloon.FromPlace(0) + " to " + app.Balloon.ToPlace(0));
            });

            yield return new Fixture(813, "balloonbattle-whoosh", "The same entry 1.45 s in, the whoosh: the meadow falling away, the clouds and speed lines rushing down, the balloons stretched, You rising past the others to 2nd, the scores counting up, the chests flying to their new holders", (p, data) =>
            {
                DesignApp app = Open(p, data, 1.45f);
                p.Slots.Clear();
                Run(app, p, 0.02f);
                Expect(p.Slots.Contains("ui.balloonbattle.speed"), "the speed lines");
                float t = app.Now - app.Balloon.At;
                Expect(BalloonBattleLook.Swap(t) > 0.2f && BalloonBattleLook.Swap(t) < 0.9f, "half way through the swap: " + BalloonBattleLook.Swap(t));
                Expect(BalloonBattleLook.SwapLift(t, app.Balloon.FromPlace(0) - app.Balloon.ToPlace(0)) < 0f, "You rising past the others");
            });

            yield return new Fixture(814, "balloonbattle-settled", "The same entry done (3.2 s): in the sky, You 2nd in the yellow glow with YOU, the medals and chests dealt again, ×5 next; the page writes what was seen, so a reopening starts from here", (p, data) =>
            {
                DesignApp app = Open(p, data, 3.2f);
                ExpectPage(app, p);
                int place = app.Balloon.Race.Game!.Place(app.LocalNow.ToUniversalTime());
                Expect(app.Balloon.ToPlace(0) == place, "You at place " + place);
                Expect(app.Balloon.Race.Game.Multiplier == 5, "×5 next");
                Expect(File.ReadAllText(Path.Combine(data, BalloonBattleSession.SeenFileName)).Contains("scores=" + app.Balloon.Race.Game.Score + ",", StringComparison.Ordinal), "the seen scores written");
                var again = new BalloonBattleSession(data);
                again.Enter(app.LocalNow, 0f);
                Expect(again.FromScore(0) == app.Balloon.Race.Game.Score && again.FromPlace(0) == place, "a reopening starts from what was seen");
            });

            yield return new Fixture(815, "balloonbattle-glide", "A Super Hard win at ×5 (15 points) with the page open, 0.4 s into the glide: You moving up from 2nd, the gold chest flying over to You, ×10 next", (p, data) =>
            {
                DesignApp app = Open(p, data, 3.2f);
                int before = app.Balloon.Race.Game!.Score;
                int got = app.Balloon.Race.Win(3, app.LocalNow);
                Expect(got == 15, "3 points × 5 = " + got);
                Run(app, p, 0.05f);
                Expect(!app.Balloon.Entry, "a glide, not the whoosh");
                Run(app, p, 0.35f);
                Expect(app.Balloon.ToScore(0) == before + 15 && app.Balloon.FromScore(0) == before, before + " to " + (before + 15));
            });

            yield return new Fixture(816, "balloonbattle-tooltip", "Settled mid-race, the leader's chest tapped: the cream tooltip under it with the prize (300 coins, Bloom Burst ×2)", (p, data) =>
            {
                DesignApp app = Open(p, data, 3.2f);
                BalloonRegions r = BalloonBattleScreen.Regions(p);
                int leader = Enumerable.Range(0, 5).First(id => app.Balloon.ToPlace(id) == 1);
                Box chest = BalloonBattleLook.Chest(BalloonBattleScreen.BalloonBox(r, app.Balloon, leader, app.Now - app.Balloon.At, BalloonBattleScreen.Clock(app.Balloon, app.Now - app.Balloon.At)));
                Tap(p, chest);
                p.Slots.Clear();
                Run(app, p, 0.1f);
                Expect(app.Balloon.Tip == 0 && p.Slots.Contains("ui.balloonbattle.tooltip"), "the chest's tooltip");
                Expect(Shows(p, NumberText.Group(GardenRacePlan.Prizes[0].Coins)) && Shows(p, PlaytestText.F("offer.times", 2)), "300 and ×2");
            });

            yield return new Fixture(817, "balloonbattle-result", "The race over with You first: the result's card with the red chest in its glow, 300 coins and Bloom Burst ×2, Claim; credited once, the next race started", (p, data) =>
            {
                DesignApp app = OnHome(p, data);
                app.Balloon.Race.Set(app.LocalNow, TimeSpan.FromMinutes(121), 2000, 0);
                app.OpenBalloon();
                Run(app, p, BalloonBattleLook.EntrySeconds + 1f);
                Expect(app.Balloon.Race.ResultWaits(app.LocalNow), "the result waits");
                p.Slots.Clear();
                Run(app, p, 0.05f);
                Expect(p.Slots.Contains("ui.balloonbattle.result"), "the result's card");
                Expect(Shows(p, PlaytestText.F("gardenrace.place", 1)) && Shows(p, PlaytestText.T("gardenrace.claim")), "Place 1, Claim");
                string key = app.Balloon.Race.Game!.PrizeKey(app.Meta.Save.LocalPlayerId);
                Expect(key.Contains(BalloonBattleSession.RacePrefix, StringComparison.Ordinal), "its own key: " + key);
                long coins = app.Meta.Economy.Petals;
                int burst = app.Meta.Save.Boosters.Get(BoosterKind.BloomBurst);
                Expect(app.Balloon.Race.TakeResult(app.LocalNow), "Claim takes it");
                Expect(app.Meta.Economy.Petals == coins + 300 && app.Meta.Save.Boosters.Get(BoosterKind.BloomBurst) == burst + 2, "300 coins and two Bloom Bursts");
                Expect(!app.Balloon.Race.TakeResult(app.LocalNow), "nothing paid again");
                app.Balloon.Race.Set(app.LocalNow, TimeSpan.FromMinutes(121), 2000, 0);
                Run(app, p, 1f);
            });

            yield return new Fixture(819, "balloonbattle-rise", "Mid-race, the places as the player saw them last but everyone 3 points further on (the owner's word of 2026-12-21: no whoosh when the places did not change, just a smooth flight a little up): 0.8 s into the rise, no meadow, the balloons lifted a little, the scores counting up", (p, data) =>
            {
                DesignApp app = OnHome(p, data);
                MidRace(app);
                GardenStanding[] now = app.Balloon.Race.Game!.Standings(app.LocalNow.ToUniversalTime());
                var seen = new int[5];
                foreach (GardenStanding st in now)
                {
                    seen[st.Racer.Id] = st.Score - 3;
                }

                app.Balloon.SetSeen(seen);
                Tap(p, HomeScreen.BubbleBox(Home(p), app, BalloonBattleScreen.BubbleKey));
                Run(app, p, 0.8f);
                Expect(app.Balloon.Show == BalloonShow.Rise, "only points changed: the rise, not the whoosh (" + app.Balloon.Show + ")");
                Expect(BalloonBattleLook.Rise(app.Now - app.Balloon.At) < 0f, "the balloons lifted a little");
                Run(app, p, BalloonBattleLook.RiseSeconds);
                ExpectPage(app, p);
            });

            yield return new Fixture(818, "balloonbattle-explainer", "The (i) mid-race: the explainer over the page, the player's balloon lit (win levels to fly higher), the leader's chest, the win streak; Tap to continue", (p, data) =>
            {
                DesignApp app = Open(p, data, 3.2f);
                Tap(p, BalloonBattleScreen.Regions(p).Info);
                Run(app, p, 3f);
                Expect(app.IsOpen(Overlay.Explainer), "the (i) opens the explainer");
                Expect(app.OpenExplainerClock is { } clock && clock.Items == 3, "three items");
                Expect(Shows(p, PlaytestText.T("explainer.tap")), "Tap to continue");
            });
        }

        /// <summary>
        /// Balloon Battle on video (<c>--balloon-motion</c>, 19.5×9 at 30 frames a second, written at half size): the page opened
        /// mid-race (the entry from 4th to 2nd: slowing, the whoosh, settled), then a Super Hard win's glide, then the page opened again
        /// with the places as seen and only points earned (the gentle rise).
        /// </summary>
        public static void BalloonMotion(ContentSet content, string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "balloon-motion");
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 57);
            int n = 0;
            void Film(float seconds)
            {
                for (int i = 0; i < (int)Math.Round(seconds / Frame); i++)
                {
                    Run(app, p, Frame);
                    using SKImage frame = p.Snapshot();
                    using SKBitmap full = SKBitmap.FromImage(frame);
                    using SKBitmap half = full.Resize(new SKImageInfo((int)(p.Width / 2f), (int)(p.Height / 2f)), new SKSamplingOptions(SKCubicResampler.Mitchell));
                    using SKData png = half.Encode(SKEncodedImageFormat.Png, 90);
                    File.WriteAllBytes(Path.Combine(folder, (n++).ToString("0000") + ".png"), png.ToArray());
                }
            }

            CloseAll(app);
            RunTo(app, p, 1.5f);
            MidRace(app);
            app.OpenBalloon();
            Film(BalloonBattleLook.EntrySeconds + 1.2f);
            app.Balloon.Race.Win(3, app.LocalNow);
            Film(2f);

            // Closed and opened again with the places as seen but everyone a few points on: the gentle rise.
            app.CloseOverlay();
            Run(app, p, 0.5f);
            GardenStanding[] now = app.Balloon.Race.Game!.Standings(app.LocalNow.ToUniversalTime());
            var seen = new int[5];
            foreach (GardenStanding st in now)
            {
                seen[st.Racer.Id] = st.Score - 4;
            }

            app.Balloon.SetSeen(seen);
            app.OpenBalloon();
            Film(BalloonBattleLook.RiseSeconds + 0.8f);
        }
    }
}
