using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Definitions;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Heart Week (the owner's word and pictures of 2026-12-15; frames 470–477): its map page from Home's bubble at the start,
    /// a chest's tooltip, the fifth win reaching the first chest, the trail's middle, the grand chest's tooltip at the top,
    /// the explainer, a season level (back to the page, a win counted) and Home with the bubble. The season set is the
    /// Valentine series' published set (<c>content/events/valentine/published</c>); without it the frames are skipped.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> HeartWeek(string root)
        {
            string folder = Path.Combine(root, "content", "events", "valentine");
            byte[]? ReadSeason(string path)
            {
                string file = path == "palette.json" ? Path.Combine(folder, "game", "palette.json") : Path.Combine(folder, path);
                return File.Exists(file) ? File.ReadAllBytes(file) : null;
            }

            EventPack? pack = EventPack.ReadSet("heartweek", "heartweek.title", ReadSeason);
            if (pack == null)
            {
                yield break;
            }

            RoundContentSet Rounds() => RoundContentSet.Read(path =>
            {
                string file = Path.Combine(root, "content", "game", "rounds", "published", path);
                return File.Exists(file) ? File.ReadAllBytes(file) : null;
            });

            ReferenceHomeRegions Home(SkiaPainter p) => ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));
            HeartWeekRegions Page(SkiaPainter p) => HeartWeekLook.Page(new Box(0f, 0f, p.Width, p.Height), ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));

            DesignApp App(string data)
            {
                var empty = new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>());
                var app = new DesignApp(data, empty, new Silence(), false, rounds: Rounds(), heartWeek: pack);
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
                Expect(app.IsOpen(Overlay.HeartWeek), "the bubble opens Heart Week's page");
                return app;
            }

            // Wins counted at once (the test button's), the page then opened afresh on the next chest.
            void Wins(DesignApp app, SkiaPainter p, int wins)
            {
                HeartWeekSession s = app.HeartWeek!;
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
                HeartWeekSession s = app.HeartWeek!;
                HeartWeekRegions r = Page(p);
                Expect(s.Trail.Levels == 51 && s.Trail.Chests == 10, "the Valentine series' 51 levels on the map's 10 chests");
                Expect(Enumerable.Range(0, 10).Select(s.Trail.Bound).SequenceEqual(new[] { 5, 10, 15, 20, 26, 31, 36, 41, 46, 51 }), "the chests at even shares of the levels");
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
                Expect(app.Back() && !app.IsOpen(Overlay.HeartWeek), "the system back closes the page");
                Run(app, p, 0.2f);
                Tap(p, HomeScreen.BubbleBox(Home(p), app, "heartweek"));
                Run(app, p, 0.4f);
                Tap(p, r.Close);
                Run(app, p, 0.2f);
                Expect(!app.IsOpen(Overlay.HeartWeek), "the round close closes it");
                Tap(p, HomeScreen.BubbleBox(Home(p), app, "heartweek"));
                Run(app, p, 1.2f);
            });

            yield return new Fixture(471, "heartweek-tip", "Heart Week: a tap on the first chest opens its tooltip, its prizes as big icons with their amounts", (p, data) =>
            {
                DesignApp app = Open(p, data);
                HeartWeekSession s = app.HeartWeek!;
                HeartWeekRegions r = Page(p);
                Tap(p, HeartWeekLook.ChestBox(r, s.View, 0));
                Run(app, p, 0.3f);
                Expect(s.Tip == 0 && p.Slots.Contains("ui.heartweek.tip"), "the chest's tooltip");
                IReadOnlyList<HeartWeekPrize> prizes = HeartWeekLook.Prizes(0, s.Trail.Chests);
                Expect(Shows(p, NumberText.Group(prizes[0].Amount)) && Shows(p, PlaytestText.F("album.chest.count", prizes[1].Amount)), "its coins and its booster with their amounts");
                Tap(p, new Box(p.Width * 0.5f, p.Height * 0.95f, p.Width * 0.5f + 2f, p.Height * 0.95f + 2f));
                Run(app, p, 0.2f);
                Expect(s.Tip == null, "a tap anywhere closes it");
                Tap(p, HeartWeekLook.ChestBox(r, s.View, 0));
                Run(app, p, 0.3f);
            });

            yield return new Fixture(472, "heartweek-reached", "Heart Week: the fifth win reaching the first chest, its pop on the map and on the bar, the check", (p, data) =>
            {
                DesignApp app = Open(p, data);
                HeartWeekSession s = app.HeartWeek!;
                HeartWeekRegions r = Page(p);
                for (int i = 0; i < 4; i++)
                {
                    Tap(p, r.Test);
                    Run(app, p, 1.4f);
                }

                Expect(s.Wins == 4 && Shows(p, PlaytestText.F("heartweek.count", 4, 5)), "four wins of five");
                Tap(p, r.Test);
                Run(app, p, HeartWeekLook.FillDelay + HeartWeekLook.FillSeconds + 0.2f);
                Expect(s.Wins == 5 && s.Trail.Reached(s.Wins) == 1 && s.ReachedNew, "the fifth win reaches the first chest");
                Expect(s.GlideChest == 1, "the map glides on to the second chest");
                Run(app, p, 0.1f);
            });

            yield return new Fixture(473, "heartweek-middle", "Heart Week: 23 wins, four chests reached with their checks, the fifth next (3/6), the map on it", (p, data) =>
            {
                DesignApp app = Open(p, data);
                HeartWeekSession s = app.HeartWeek!;
                Wins(app, p, 23);
                Expect(s.NextChest == 4 && Shows(p, PlaytestText.F("heartweek.count", 3, 6)), "the fifth chest next, three of its six wins");
                Expect(Shows(p, "24"), "the button plays level 24");
                Run(app, p, 1f);
            });

            yield return new Fixture(474, "heartweek-top", "Heart Week: 50 wins, the map at its top, the grand chest's tooltip under the arch", (p, data) =>
            {
                DesignApp app = Open(p, data);
                HeartWeekSession s = app.HeartWeek!;
                HeartWeekRegions r = Page(p);
                Wins(app, p, 50);
                Expect(s.NextChest == 9 && Math.Abs(s.View - HeartWeekLook.Focus(r, 9)) < 1f, "the grand chest next, in view");
                Tap(p, HeartWeekLook.ChestBox(r, s.View, 9));
                Run(app, p, 0.3f);
                Expect(s.Tip == 9 && Shows(p, NumberText.Group(500)), "the grand chest's prizes");
                Expect(p.Slots.Contains("ui.heartweek.grand_chest"), "the grand chest");
            });

            yield return new Fixture(475, "heartweek-explainer", "Heart Week: its explainer, the bar, the next chest and the red button lit", (p, data) =>
            {
                DesignApp app = Open(p, data);
                HeartWeekRegions r = Page(p);
                Tap(p, r.Info);
                Run(app, p, 4f);
                Expect(app.IsOpen(Overlay.Explainer) && p.Slots.Contains("ui.explainer"), "the info button opens the explainer");
                Expect(Shows(p, "Tap to continue") || p.Slots.Contains("ui.explainer.tap"), "everything shown");
            });

            yield return new Fixture(476, "heartweek-level", "Heart Week: the red button opens the next season level; back returns to the page, a win counts and the next one opens", (p, data) =>
            {
                DesignApp app = Open(p, data);
                HeartWeekSession s = app.HeartWeek!;
                HeartWeekRegions r = Page(p);
                Tap(p, r.Level);
                Run(app, p, 0.5f);
                Expect(app.Screen == Screen.RoundLevel && app.Round?.Browse is { Season: true, Index: 1 }, "level 1 of the season opens");
                Expect(Shows(p, PlaytestText.F("heartweek.sign", 1, 51)), "its sign");
                Expect(app.Back() && app.IsOpen(Overlay.HeartWeek) && s.Wins == 0, "back returns to the page, nothing counted");
                Run(app, p, 0.3f);
                Tap(p, r.Level);
                Run(app, p, 0.3f);
                app.HeartWeekWon(1);
                app.Round!.Next();
                Run(app, p, 0.3f);
                Expect(app.IsOpen(Overlay.HeartWeek) && s.Wins == 1, "a win counts once and Next returns to the page");
                Tap(p, r.Level);
                Run(app, p, 0.8f);
                Expect(app.Round?.Browse is { Season: true, Index: 2 } && Shows(p, PlaytestText.F("heartweek.sign", 2, 51)), "the next level opens");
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
    }
}
