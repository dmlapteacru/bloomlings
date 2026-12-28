using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Definitions;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Heart Week (the owner's word and pictures of 2026-12-15; frames 470–479): its map page from Home's bubble at the start,
    /// a chest's tooltip, the fifth win reaching the first chest, the trail's middle, the grand chest's tooltip at the top,
    /// the explainer, a season level (back to the page, a win counted), Home with the bubble, what a new launch finds and pays, and the lives (a level left in its middle, none left). Its series is Valentine's
    /// of <c>content/events/events.json</c>; without its published set the frames are skipped.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> HeartWeek(string root)
        {
            string launch = TrailPlans.HeartWeek.EventId;
            EventPack[] pack = EventSeries(root).Where(e => e.Page == "heartweek").ToArray();
            if (pack.Length == 0)
            {
                yield break;
            }

            RoundContentSet Rounds() => RoundContentSet.Read(path =>
            {
                string file = Path.Combine(root, "content", "game", "rounds", "published", path);
                return File.Exists(file) ? File.ReadAllBytes(file) : null;
            });

            ReferenceHomeRegions Home(SkiaPainter p) => ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));
            TrailRegions Page(SkiaPainter p) => HeartWeekLook.Page(new Box(0f, 0f, p.Width, p.Height), ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));

            DesignApp App(string data)
            {
                var empty = new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>());
                var app = new DesignApp(data, empty, new Silence(), false, rounds: Rounds(), events: pack);
                app.LocalClock = () => new DateTime(2026, 12, 26, 12, 0, 0, DateTimeKind.Local);
                app.Meta.Save.Progression.HighestCompletedLevel = 30;
                return app;
            }

            // Home, then its Heart Week bubble opens the page.
            DesignApp Open(SkiaPainter p, string data)
            {
                DesignApp app = App(data);
                app.GoHome();
                RunTo(app, p, 1.5f);
                Expect(Shows(p, PlaytestText.T("heartweek.bubble")), "Home shows Heart Week's bubble");
                Tap(p, HomeScreen.BubbleBox(Home(p), app, "heartweek"));
                Run(app, p, 0.3f);
                Expect(app.IsOpen(Overlay.Trail), "the bubble opens Heart Week's page");
                return app;
            }

            // Wins counted at once (the test button's), the page then opened afresh on the next chest.
            void Wins(DesignApp app, SkiaPainter p, int wins)
            {
                TrailSession s = app.TrailOf(launch)!;
                while (s.Wins < wins)
                {
                    s.AddWin(app.Now);
                }

                s.Opened(app.Now);
                Run(app, p, 0.6f);
            }

            yield return new Fixture(470, "heartweek-open", "Heart Week: its page from Home's bubble at the start, the first chest in view, the bar at 0/5 with the grand chest at its end, the red Level button with 1 in a heart", (p, data) =>
            {
                DesignApp app = Open(p, data);
                TrailSession s = app.TrailOf(launch)!;
                TrailRegions r = Page(p);
                Expect(s.Cut.Levels == 51 && s.Cut.Stops == 10, "the Valentine series' 51 levels on the map's 10 chests");
                Expect(Enumerable.Range(0, 10).Select(s.Cut.Bound).SequenceEqual(new[] { 5, 10, 15, 20, 26, 31, 36, 41, 46, 51 }), "the chests at even shares of the levels");
                Expect(Shows(p, PlaytestText.F("heartweek.count", 0, 5)), "the plaque: no wins of the first chest's five");
                Expect(Shows(p, PlaytestText.T("heartweek.level")) && Shows(p, "1"), "the red button: Level and 1 in its heart");
                Expect(p.Slots.Contains("ui.heartweek.map") && p.Slots.Contains("ui.heartweek.level") && p.Slots.Contains("ui.heartweek.heart") && p.Slots.Contains("ui.progress.bar"), "the map, the button, its heart and the bar");
                Expect(p.HasSprite(PainterBase.DecorPrefix + HeartWeekMap.Logo) == p.Slots.Contains("ui.heartweek.logo"), "the owner's logo when the build carries it");
                Box chest = HeartWeekLook.ChestBox(r, s.View, 0);
                Expect(chest.Top > r.Test.Bottom && chest.Bottom < r.Level.Top, "the first chest between the bar and the button");
                Expect(p.Slots.Contains("ui.heartweek.chest") && p.Slots.Contains("ui.heartweek.cloud"), "the chests and the clouds");
                Expect(new[] { r.Info, r.Close, r.Logo, r.Timer, r.Bar, r.Test, r.Level }.All(b => b.Within(r.Safe)), "the header, the bar and the buttons in the safe area");
                float before = s.View;
                Drag(p, p.Width / 2f, chest.CenterY - p.U(10f), p.Width / 2f, chest.CenterY + p.U(300f));
                Run(app, p, 0.2f);
                Expect(s.View > before, "a drag down shows what is above");
                s.View = before;
                Expect(app.Back() && !app.IsOpen(Overlay.Trail), "the system back closes the page");
                Run(app, p, 0.2f);
                Tap(p, HomeScreen.BubbleBox(Home(p), app, "heartweek"));
                Run(app, p, 0.4f);
                Tap(p, r.Close);
                Run(app, p, 0.2f);
                Expect(!app.IsOpen(Overlay.Trail), "the round close closes it");
                Tap(p, HomeScreen.BubbleBox(Home(p), app, "heartweek"));
                Run(app, p, 1.2f);
            });

            yield return new Fixture(471, "heartweek-tip", "Heart Week: a tap on the first chest opens its tooltip, its prizes as big icons with their amounts", (p, data) =>
            {
                DesignApp app = Open(p, data);
                TrailSession s = app.TrailOf(launch)!;
                TrailRegions r = Page(p);
                Tap(p, HeartWeekLook.ChestBox(r, s.View, 0));
                Run(app, p, 0.3f);
                Expect(s.Tip.Shown == 0 && p.Slots.Contains("ui.heartweek.tip"), "the chest's tooltip");
                IReadOnlyList<HeartWeekPrize> prizes = HeartWeekLook.Prizes(0, s.Cut.Stops);
                Expect(Shows(p, NumberText.Group(prizes[0].Amount)) && Shows(p, PlaytestText.F("album.chest.count", prizes[1].Amount)), "its coins and its booster with their amounts");
                Tap(p, new Box(p.Width * 0.5f, p.Height * 0.95f, p.Width * 0.5f + 2f, p.Height * 0.95f + 2f));
                Run(app, p, 0.2f);
                Expect(s.Tip.Shown < 0, "a tap anywhere closes it");
                Tap(p, HeartWeekLook.ChestBox(r, s.View, 0));
                Run(app, p, 0.3f);
            });

            yield return new Fixture(472, "heartweek-reached", "Heart Week: the fifth win reaching the first chest, its pop on the map and on the bar, the check", (p, data) =>
            {
                DesignApp app = Open(p, data);
                TrailSession s = app.TrailOf(launch)!;
                TrailRegions r = Page(p);
                for (int i = 0; i < 4; i++)
                {
                    Tap(p, r.Test);
                    Run(app, p, 1.4f);
                }

                Expect(s.Wins == 4 && Shows(p, PlaytestText.F("heartweek.count", 4, 5)), "four wins of five");
                Tap(p, r.Test);
                Run(app, p, TrailLook.FillDelay + TrailLook.FillSeconds + 0.2f);
                Expect(s.Wins == 5 && s.Game.Reached == 1 && s.ReachedNew, "the fifth win reaches the first chest");
                Expect(s.GlideStop == 1, "the map glides on to the second chest");
                Run(app, p, 0.1f);
            });

            yield return new Fixture(473, "heartweek-middle", "Heart Week: 23 wins, four chests reached with their checks, the fifth next (3/6), the map on it", (p, data) =>
            {
                DesignApp app = Open(p, data);
                TrailSession s = app.TrailOf(launch)!;
                Wins(app, p, 23);
                Expect(s.NextStop == 4 && Shows(p, PlaytestText.F("heartweek.count", 3, 6)), "the fifth chest next, three of its six wins");
                Expect(Shows(p, "24"), "the button plays level 24");
                Run(app, p, 1f);
            });

            yield return new Fixture(896, "heartweek-bar-tip", "Heart Week: a tap on a chest on the bar opens the same tooltip under the bar (the owner's word of 2026-12-27)", (p, data) =>
            {
                DesignApp app = Open(p, data);
                TrailSession s = app.TrailOf(launch)!;
                Wins(app, p, 23);
                Run(app, p, 1f);
                TapBarStops(app, p, s, Page(p), "ui.heartweek.tip", s.NextStop);
            });

            yield return new Fixture(474, "heartweek-top", "Heart Week: 50 wins, the map at its top, the grand chest's tooltip under the arch", (p, data) =>
            {
                DesignApp app = Open(p, data);
                TrailSession s = app.TrailOf(launch)!;
                TrailRegions r = Page(p);
                Wins(app, p, 50);
                Expect(s.NextStop == 9 && Math.Abs(s.View - HeartWeekLook.Focus(r, 9)) < 1f, "the grand chest next, in view");
                Tap(p, HeartWeekLook.ChestBox(r, s.View, 9));
                Run(app, p, 0.3f);
                Expect(s.Tip.Shown == 9 && Shows(p, NumberText.Group(500)), "the grand chest's prizes");
                Expect(p.Slots.Contains("ui.heartweek.grand_chest"), "the grand chest");
            });

            yield return new Fixture(475, "heartweek-explainer", "Heart Week: its explainer, the bar, the next chest and the red button lit", (p, data) =>
            {
                DesignApp app = Open(p, data);
                TrailRegions r = Page(p);
                Tap(p, r.Info);
                Run(app, p, 4f);
                Expect(app.IsOpen(Overlay.Explainer) && p.Slots.Contains("ui.explainer"), "the info button opens the explainer");
                Expect(Shows(p, "Tap to continue") || p.Slots.Contains("ui.explainer.tap"), "everything shown");
            });

            yield return new Fixture(476, "heartweek-level", "Heart Week: the red button opens the next season level; back returns to the page, a win counts and the next one opens", (p, data) =>
            {
                DesignApp app = Open(p, data);
                TrailSession s = app.TrailOf(launch)!;
                TrailRegions r = Page(p);
                Tap(p, r.Level);
                Run(app, p, 0.5f);
                Expect(app.Screen == Screen.RoundLevel && app.Round?.Browse is { Page: not null, Index: 1 }, "level 1 of the season opens");
                Expect(Shows(p, PlaytestText.F("heartweek.sign", 1, 51)), "its sign");
                Expect(app.Back() && app.IsOpen(Overlay.Trail) && s.Wins == 0, "back returns to the page, nothing counted");
                Run(app, p, 0.3f);
                Tap(p, r.Level);
                Run(app, p, 0.3f);
                Expect(s.Won(1) && !s.Won(1), "a win counts once");
                app.Round!.Next();
                Run(app, p, 0.3f);
                Expect(app.IsOpen(Overlay.Trail) && s.Wins == 1, "Next returns to the page with the win");
                Tap(p, r.Level);
                Run(app, p, 0.8f);
                Expect(app.Round?.Browse is { Page: not null, Index: 2 } && Shows(p, PlaytestText.F("heartweek.sign", 2, 51)), "the next level opens");
            });

            yield return new Fixture(478, "heartweek-kept", "Heart Week kept: 22 wins, four chests paid once; level 23 won and the app closed: a new launch finds it, and its page fills the bar with it", (p, data) =>
            {
                TrailPlan plan = TrailPlans.HeartWeek;
                int Paid(DesignApp a) => a.Meta.Save.Purchases.Ledger.Count(e => e.ProductId.StartsWith("event." + launch, StringComparison.Ordinal));
                DesignApp app = Open(p, data);
                TrailSession s = app.TrailOf(launch)!;
                int coins = app.Meta.Save.Wallet.Petals, back = app.Meta.Save.Boosters.Get(BoosterKind.Return);
                Wins(app, p, 22);
                int four = plan.Chests.Take(4).Sum(c => c.Coins);
                Expect(app.Meta.Save.Wallet.Petals == coins + four && app.Meta.Save.Boosters.Get(BoosterKind.Return) == back + 1, "the four chests' coins and boosters are the player's");
                Expect(Paid(app) == 4, "each paid once");
                Tap(p, Page(p).Level);
                Run(app, p, 0.3f);
                Expect(s.Won(23) && s.Game.Unseen, "level 23 won in its level, not shown yet");

                app = App(data);
                app.GoHome();
                RunTo(app, p, 1.5f);
                s = app.TrailOf(launch)!;
                Expect(s.Wins == 23 && s.Game.Unseen, "a new launch finds the 23 wins, the last one to show");

                // A new profile starts the trail fresh and is paid as anyone; the one before leaves it nothing.
                string other = Path.Combine(data, "profile");
                DesignApp second = App(other);
                TrailSession t = second.TrailOf(launch)!;
                t.Set(26, 0f);
                second.OpenTrail(t);
                Expect(Paid(second) == 5, "five chests reached");
                second.ResetProfile();
                Expect(t.Wins == 0 && Paid(second) == 0, "a new profile: no wins, nothing paid");
                Expect(App(other).TrailOf(launch)!.Wins == 0, "nor after a restart");
                for (int i = 0; i < 4; i++)
                {
                    t.AddWin(second.Now);
                }

                Expect(Paid(second) == 0 && t.Won(5) && Paid(second) == 1, "its own first chest, paid as the level is won, before its page shows it");
                Expect(App(other).TrailOf(launch)!.Wins == 5 && Paid(App(other)) == 1, "both on the disk");

                // The second chest reached while the save cannot be written: paid as the page opens again, once.
                t.Set(9, second.Now);
                BrokenSave(other, () => Expect(t.Won(10), "the tenth win"));
                Expect(App(other).TrailOf(launch)!.Wins == 10 && Paid(App(other)) == 1, "the win is on the disk, its chest not yet");
                t.Opened(second.Now);
                Expect(Paid(App(other)) == 2 && Paid(second) == 2, "paid as the page opens");
                t.Set(t.Cut.Levels, second.Now);
                t.Opened(second.Now);
                int all = second.Meta.Save.Wallet.Petals;
                Expect(Paid(second) == 10, "all ten, the grand chest too");
                t.Restart(second.Now);
                for (int i = 0; i < t.Cut.Levels; i++)
                {
                    t.AddWin(second.Now);
                }

                Expect(t.Game.Run == 2 && t.Game.Done && second.Meta.Save.Wallet.Petals == all && Paid(second) == 10, "a start over pays nothing again");
                WaitingGrand(App, Path.Combine(data, "waiting"), pack[0]);

                Tap(p, HomeScreen.BubbleBox(Home(p), app, "heartweek"));
                Run(app, p, 0.2f);
                Expect(s.WinsBefore == 22 && Shows(p, PlaytestText.F("heartweek.count", 2, 6)), "the page starts where it was left");
                Run(app, p, TrailLook.FillDelay + TrailLook.FillSeconds);
                Expect(!s.Game.Unseen && Shows(p, PlaytestText.F("heartweek.count", 3, 6)), "the bar fills with the win");
                Expect(app.Meta.Save.Wallet.Petals == coins + four && Paid(app) == 4, "nothing paid again");

                // A file that cannot be written is written as the page opens again.
                s.FailWrites = true;
                s.AddWin(app.Now);
                s.FailWrites = false;
                Expect(s.Wins == 24 && App(data).TrailOf(launch)!.Wins == 23, "the disk has the win before");
                Expect(app.Back(), "the page closed");
                Run(app, p, 0.2f);
                Tap(p, HomeScreen.BubbleBox(Home(p), app, "heartweek"));
                Expect(App(data).TrailOf(launch)!.Wins == 24, "written as the page opens again");
                Run(app, p, 1f);
            });

            yield return new Fixture(479, "heartweek-no-lives", "Heart Week: a level left in its middle by the bar's back costs a life, as by the system's; with none left the red button opens \"Out of lives\" over the page", (p, data) =>
            {
                DesignApp app = Open(p, data);
                TrailSession s = app.TrailOf(launch)!;
                TrailRegions r = Page(p);
                int lives = app.Lives.Count(app.LocalNow);
                void Level(bool started)
                {
                    Tap(p, r.Level);
                    Run(app, p, 1f);
                    if (started)
                    {
                        TapTop(app.Round!, 0);
                        Run(app, p, 0.4f);
                    }
                }

                void BarBack() => Tap(p, ScreenLayout.RoundGameplay(p.Width, p.Height, p.Insets, app.Round!.Round.Tray.Count, app.Round.Animator.RowPlaces, true, false).Pause);
                Level(false);
                BarBack();
                Run(app, p, 0.2f);
                Expect(app.IsOpen(Overlay.Trail) && app.Lives.Count(app.LocalNow) == lives, "left before its first tap: no life lost");
                Level(true);
                BarBack();
                Run(app, p, 0.2f);
                Expect(app.IsOpen(Overlay.Trail) && app.Lives.Count(app.LocalNow) == lives - 1, "left in its middle by the bar's back: a life lost, back on the page");
                Level(true);
                Expect(app.Back() && app.Lives.Count(app.LocalNow) == lives - 2, "by the system's back: the same");
                Expect(s.Wins == 0, "nothing counted");
                app.Lives.Set(app.LocalNow, 0, TimeSpan.FromMinutes(6));
                Run(app, p, 0.4f);
                Tap(p, r.Level);
                p.Slots.Clear();
                Run(app, p, 0.6f);
                Expect(app.IsOpen(Overlay.NoLives) && app.Screen == Screen.Home, "no level: the card");
                Expect(p.Slots.Contains("ui.heartweek.map") && p.Slots.Contains("ui.heartweek.chest"), "the page still under it");
                Expect(app.Back() && app.IsOpen(Overlay.Trail), "closed, the page is there");
                Run(app, p, 0.3f);
                Tap(p, r.Level);
                Run(app, p, 0.8f);
                Expect(app.IsOpen(Overlay.NoLives), "and the card again");
            });

            yield return new Fixture(477, "heartweek-home", "Heart Week: Home with its bubble at the left's top, the winged chest and the time left", (p, data) =>
            {
                DesignApp app = App(data);
                app.GoHome();
                RunTo(app, p, 1.5f);
                Expect(Shows(p, PlaytestText.T("heartweek.bubble")) == p.HasSprite(PainterBase.DecorPrefix + HeartWeekMap.Bubble), "the bubble with the owner's winged chest");
                Expect(HomeScreen.Bubbles(app, HomeScreen.Look(app)).First(b => !b.Right).Key == "heartweek", "at the left's top");
            });
        }

        /// <summary><paramref name="act"/> while the player's save in <paramref name="data"/> cannot be written (a file lies in its folder's place).</summary>
        private static void BrokenSave(string data, Action act)
        {
            string saves = Path.Combine(data, SaveService.FolderName), away = saves + ".away";
            Directory.Move(saves, away);
            File.WriteAllText(saves, string.Empty);
            try
            {
                act();
            }
            finally
            {
                File.Delete(saves);
                Directory.Move(away, saves);
            }
        }

        /// <summary>Heart Week with a grand chest that waits, as Egg Trail's golden egg.</summary>
        private sealed class WaitingTrail : HeartWeekEvent
        {
            public override TrailPlan Plan => TrailPlans.EggTrail;

            public override string FileName => "waiting-trail.txt";

            /// <summary>As long as Egg Trail's show at a stop: the grand one can be opened before the last win's own show is over.</summary>
            public override float GlideDelay(int stop) => 4.2f;
        }

        /// <summary>A grand stop that waits, by its session alone: it comes forward, a tap opens it, an avatar, a broken disk, Collect once, and what each new launch finds.</summary>
        private static void WaitingGrand(Func<string, DesignApp> launch, string folder, EventPack pack)
        {
            float now = 0f;
            DesignApp app = null!;
            TrailSession s = null!;
            void Launch()
            {
                app = launch(folder);
                s = new TrailSession(new WaitingTrail(), pack, folder);
                s.Attach(app);
                now = 0f;
                s.Opened(now);
            }

            var r = TrailLook.Page(HeartWeekMap.Map, new Box(0f, 0f, 1080f, 2340f), new Box(0f, 110f, 1080f, 2277f), 1f);
            void To(float seconds)
            {
                for (float end = now + seconds; now < end;)
                {
                    now += Frame;
                    s.Tick(r, now);
                }
            }

            int Coins() => app.Meta.Save.Wallet.Petals;
            Launch();
            int coins = Coins(), most = TrailPlans.EggTrail.Chests.Take(9).Sum(c => c.Coins);
            s.Set(s.Cut.Levels - 1, now);
            s.Opened(now);
            Expect(Coins() == coins + most && s.GrandAt == TrailSession.Never, "nine stops paid, the grand one not reached");
            Expect(s.Won(s.Cut.Levels) && Coins() == coins + most, "the last win: the grand stop waits, nothing paid for it");
            Launch();
            Expect(s.Game.GrandWaiting && s.Game.Unseen, "its right is kept with the win");
            To(TrailLook.FillDelay + TrailLook.FillSeconds);
            Expect(s.GrandAt == TrailSession.Never && !s.FinaleOn(now), "it stands on the map while the bar fills");
            To(s.Event.GrandDelay + 0.1f);
            Expect(s.FinaleOn(now) && !s.OpenGrand(now), "it comes forward, no tap opens it yet");
            To(s.Event.GrandEnterSeconds);
            s.FailWrites = true;
            Expect(!s.OpenGrand(now) && s.FailedAt == now && s.Game.Finale == MakeoverFinale.Closed, "an opening that cannot be written has not happened");
            s.FailWrites = false;
            Expect(s.OpenGrand(now), "opened");

            // The app killed right then, the page never left: the last win's own show was not over.
            Launch();
            To(Frame);
            Expect(s.Game.Finale == MakeoverFinale.Opened && s.FinaleOn(now) && s.Collect(now) == null && !s.CanCollect(now), "a new launch finds it open with everything out; an avatar first");
            Expect(s.Pick(0) && s.Pick(1) && s.Picked == 1 && s.CanCollect(now), "an avatar, then the other");
            BrokenSave(folder, () =>
            {
                Expect(s.Collect(now) == null && s.FailedAt == now && s.Game.Finale == MakeoverFinale.Opened, "a Collect the save refused: it stays");
                Expect(!s.Pick(0) && s.Picked == 1, "with the avatar it was tapped with");
                s.Leave();
                s.Opened(now);
                To(Frame);
                Expect(s.FinaleOn(now) && s.CanCollect(now), "the page opened again: still to collect");
            });
            Launch();
            To(Frame);
            Expect(s.CanCollect(now) && Coins() == coins + most, "a new launch: nothing of it was kept, it is still to collect");
            Expect(s.Collect(now) == EventCredit.Credited && Coins() == coins + most + 500, "Collect pays it");
            Expect(s.Collect(now) == null && s.FinaleOn(now), "once; it goes back");
            To(s.Event.GrandBackSeconds + 0.1f);
            Expect(!s.FinaleOn(now) && app.Meta.Save.Cosmetics.Equipped["profile.frame"] == TrailPlans.EggFrame && app.Meta.Save.Cosmetics.Equipped["profile.avatar"] == TrailPlans.EggAvatars[1], "the frame and the avatar are on");
            Launch();
            Expect(s.Game.Finale == MakeoverFinale.Completed && !s.FinaleOn(now), "a new launch finds it collected");
            s.Restart(now);
            Expect(s.Wins == 0 && s.Game.Run == 2, "started over");
            s.Set(s.Cut.Levels, now);
            s.Opened(now);
            To(s.Event.GrandDelay + s.Event.GrandEnterSeconds + 0.1f);
            Expect(s.OpenGrand(now) && s.Pick(0), "it opens again");
            To(s.Event.GrandOpenSeconds + 0.1f);
            Expect(s.Collect(now) == EventCredit.Already && Coins() == coins + most + 500, "and pays nothing again");
        }
    }
}
