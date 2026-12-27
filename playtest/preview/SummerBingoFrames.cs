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
    /// Summer Bingo (the owner's word of 2026-12-26; frames 900–918): the page from Home, a picture tapped, a Hard and a long one, back from its level, its colours rising, the light along
    /// a line and two at once, their prizes, a card's chest opening, the next card, the grand prize waiting, open with its avatars, not saved, collected, the tooltips and the
    /// explainer. Its series is the summer's of <c>content/events/events.json</c>. <see cref="SummerBingoFilm"/> plays it as a film.
    /// </summary>
    public static partial class Fixtures
    {
        /// <summary>A fresh app with the summer's series alone, 30 levels won, in the summer; null when the series is not published.</summary>
        internal static DesignApp? SummerBingoApp(string root, string data)
        {
            EventPack[] pack = EventSeries(root).Where(e => e.Page == BingoEvent.Page).ToArray();
            if (pack.Length == 0)
            {
                return null;
            }

            RoundContentSet rounds = RoundContentSet.Read(path =>
            {
                string file = Path.Combine(root, "content", "game", "rounds", "published", path);
                return File.Exists(file) ? File.ReadAllBytes(file) : null;
            });
            var app = new DesignApp(data, new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>()), new Silence(), false, rounds: rounds, events: pack);
            app.LocalClock = () => new DateTime(2027, 6, 18, 16, 0, 0, DateTimeKind.Local);
            app.Meta.Save.Progression.HighestCompletedLevel = 30;
            return app;
        }

        internal static BingoRegions BingoPage(SkiaPainter p) => BingoScreen.Regions(p);

        /// <summary>The first card as in the owner's draft: two lines one picture short.</summary>
        internal static readonly int[] BingoHalf = { 0, 2, 4, 5, 7, 10, 12, 13, 14 };

        public static IEnumerable<Fixture> SummerBingo(string root)
        {
            if (EventSeries(root).All(e => e.Page != BingoEvent.Page))
            {
                yield break;
            }

            (DesignApp App, BingoSession S) At(SkiaPainter p, string data, IEnumerable<int> won, float rest = 0.6f)
            {
                DesignApp app = SummerBingoApp(root, data)!;
                BingoSession s = app.Bingo!;
                s.Set(won, app.Now);
                app.GoHome();
                RunTo(app, p, 1.5f);
                app.OpenBingo();
                Run(app, p, rest);
                return (app, s);
            }

            // A win of the picture in this cell, as its level brings it back to the page.
            void Win(DesignApp app, SkiaPainter p, BingoSession s, int cell, float after)
            {
                app.GoHome();
                Expect(s.Won(s.LevelOf(cell)), "counted");
                app.ReturnToBingo();
                Run(app, p, after);
            }

            yield return new Fixture(900, "bingo-open", "Summer Bingo: its page from Home's bubble: the first card empty, every picture a pencil drawing, Hard ones marked, a prize at the end of each row and column", (p, data) =>
            {
                DesignApp app = SummerBingoApp(root, data)!;
                app.GoHome();
                RunTo(app, p, 1.5f);
                Expect(Shows(p, PlaytestText.T("event.summer_fest")), "Home shows Summer Fest's bubble");
                Tap(p, HomeScreen.BubbleBox(ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p)), app, "event:summer-fest"));
                Run(app, p, 1f);
                Expect(app.IsOpen(Overlay.Bingo) && app.Bingo!.Game.Wins == 0, "the bubble opens the page");
                BingoRegions r = BingoPage(p);
                Expect(Shows(p, PlaytestText.T("summerbingo.title")) && Shows(p, BingoEvent.CardName(0)) && Shows(p, PlaytestText.T("summerbingo.pick")), "its title, its card, its button");
                Expect(new[] { r.Info, r.Close, r.Sign, r.Timer, r.Card, r.Name, r.Play, r.Test, r.Grand }.Concat(r.Tabs).All(b => b.Within(r.Safe)), "everything in the safe area");
                Expect(r.Cells.Concat(r.Prizes).Append(r.Bar).All(b => b.Within(r.Card)), "the pictures, the prizes and the bar on the card");
                foreach (string slot in new[] { "", ".ground", ".tab", ".card", ".tile", ".picture", ".prize", ".pick" })
                {
                    Expect(p.Slots.Contains("ui.bingo" + slot), "ui.bingo" + slot);
                }
            });

            yield return new Fixture(901, "bingo-half", "Summer Bingo: the first card with nine pictures won, a row and a column one picture short, its bar at 9/16", (p, data) =>
            {
                (DesignApp app, BingoSession s) = At(p, data, BingoHalf);
                Expect(Shows(p, PlaytestText.F("summerbingo.count", 9, 16)) && s.Game.Suggest(0) == 6, "nine of sixteen");
                Tap(p, BingoPage(p).Prizes[1]);
                Run(app, p, 0.4f);
                Expect(s.Tip.Shown == 1 && p.Texts.Any(t => t.Text == PlaytestText.T("summerbingo.tip_row").Split('|')[0]), "a prize says what wins it");
                Tap(p, BingoPage(p).Play);
                Run(app, p, 1.2f);
                Expect(s.Tip.Shown < 0 && s.Picked < 0 && s.Resting(app.Now), "a tap anywhere lets it go, and the page rests");
            });

            yield return new Fixture(902, "bingo-front", "Summer Bingo: a tapped picture in front of the darkened page: how long its level is and Play", (p, data) =>
            {
                (DesignApp app, BingoSession s) = At(p, data, BingoHalf);
                Tap(p, BingoPage(p).Cells[6]);
                Run(app, p, 0.7f);
                Expect(s.Picked == 6 && Shows(p, PlaytestText.T("summerbingo.play")) && p.Slots.Contains("ui.bingo.front"), "the picture came forward");
                p.Dispatch(p.Width / 2f, 20f);
                Run(app, p, 0.5f);
                Expect(s.Picked < 0 && app.IsOpen(Overlay.Bingo), "a tap beside it puts it back");
                Tap(p, BingoPage(p).Cells[6]);
                Run(app, p, 0.6f);
                Expect(app.Back() && app.IsOpen(Overlay.Bingo), "the system back puts it back too");
                Run(app, p, 0.5f);
                Expect(s.Picked < 0, "into its cell");
                Tap(p, BingoPage(p).Cells[0]);
                Run(app, p, 0.6f);
                Expect(s.Picked == 0 && Shows(p, PlaytestText.T("summerbingo.solved")) && !Shows(p, PlaytestText.T("summerbingo.play")), "a won one is only looked at");
                p.Dispatch(p.Width / 2f, 20f);
                Run(app, p, 0.5f);
                Tap(p, BingoPage(p).Cells[6]);
                Run(app, p, 0.7f);
            });

            yield return new Fixture(903, "bingo-front-hard", "Summer Bingo: a Hard picture of the fourth card in front: how long it is, Hard, Play", (p, data) =>
            {
                (DesignApp app, BingoSession s) = At(p, data, Enumerable.Range(0, 48).Concat(new[] { 48 + 0, 48 + 1, 48 + 2, 48 + 7, 48 + 11 }));
                Tap(p, BingoPage(p).Tabs[3]);
                Run(app, p, 0.8f);
                Tap(p, BingoPage(p).Cells[3]);
                Run(app, p, 1f);
                Expect(s.View == 3 && s.Picked == 48 + 3 && Shows(p, PlaytestText.T("summerbingo.hard")), "a Hard one");
            });

            yield return new Fixture(904, "bingo-level", "Summer Bingo: Play opens the picture's level, its card and what is won on its sign; back returns to the page with nothing counted", (p, data) =>
            {
                (DesignApp app, BingoSession s) = At(p, data, BingoHalf);
                Tap(p, BingoPage(p).Cells[6]);
                Run(app, p, 0.7f);
                Tap(p, BingoPage(p).Start);
                Run(app, p, 0.6f);
                Expect(app.Screen == Screen.RoundLevel && app.Round?.Browse is { } b && b.Index == s.LevelOf(6) && Shows(p, s.Sign(b.Index)), "its level");
                Expect(app.Back() && app.IsOpen(Overlay.Bingo) && s.Game.Wins == 9 && s.View == 0, "back on the page");
                Run(app, p, 0.4f);
                Tap(p, BingoPage(p).Cells[6]);
                Run(app, p, 0.7f);
                Tap(p, BingoPage(p).Start);
                Run(app, p, 0.8f);
            });

            yield return new Fixture(905, "bingo-colours", "Summer Bingo: back with the win: the colours rising through the picture in front, Solved!", (p, data) =>
            {
                (DesignApp app, BingoSession s) = At(p, data, BingoHalf);
                Win(app, p, s, 6, BingoLook.ColourAt + (0.60f * BingoLook.ColourFor));
                Expect(s.WonCell == 6 && Shows(p, PlaytestText.T("summerbingo.solved")), "solved");
            });

            yield return new Fixture(906, "bingo-line", "Summer Bingo: the picture in its cell, the light running along the row and the column it closed", (p, data) =>
            {
                (DesignApp app, BingoSession s) = At(p, data, BingoHalf);
                Win(app, p, s, 6, BingoLook.SweepAt + (0.45f * BingoLook.SweepFor));
                Expect(s.ClosedLines.SequenceEqual(new[] { 1, 6 }) && p.Slots.Contains("ui.bingo.light"), "a row and a column at once");
            });

            yield return new Fixture(907, "bingo-prizes", "Summer Bingo: the two lines' prizes hanging over the card with their counts, their places empty", (p, data) =>
            {
                (DesignApp app, BingoSession s) = At(p, data, BingoHalf);
                int coins = app.Meta.Save.Wallet.Petals;
                Win(app, p, s, 6, BingoLook.PrizeAt + BingoLook.OutFor + 0.35f);
                Expect(app.Meta.Save.Wallet.Petals - coins == s.Plan.Prizes[1].Coins + s.Plan.Prizes[6].Coins, "paid already");
            });

            yield return new Fixture(908, "bingo-chest", "Summer Bingo: a card's last picture won: its chest off the bar, open over the card with its coins and booster", (p, data) =>
            {
                (DesignApp app, BingoSession s) = At(p, data, Enumerable.Range(0, 16).Where(i => i != 9));
                Win(app, p, s, 9, BingoLook.ChestAt + ChestOpening.FetchSeconds + 1.3f);
                Expect(s.ClosedCard && Shows(p, PlaytestText.T("summerbingo.card_done")), "the card is full");
            });

            yield return new Fixture(909, "bingo-next", "Summer Bingo: the full card gives way to the next one, its tab with the check, its chest open on the bar", (p, data) =>
            {
                (DesignApp app, BingoSession s) = At(p, data, Enumerable.Range(0, 16).Where(i => i != 9).Concat(new[] { 16, 21, 26 }));
                Win(app, p, s, 9, BingoLook.NextAt + (0.35f * BingoLook.SlideFor));
                Expect(s.View == 1 && s.SlideFrom == 0, "the second card comes in");
            });

            yield return new Fixture(910, "bingo-meadow", "Summer Bingo: the third card before the festival meadow, one of its long pictures won", (p, data) =>
            {
                (DesignApp app, BingoSession s) = At(p, data, new[] { 32, 33, 37, 38, 42, 44, 45 });
                Tap(p, BingoPage(p).Tabs[2]);
                Run(app, p, 0.8f);
                Expect(s.View == 2 && Shows(p, BingoEvent.CardName(2)), "its tab brings it");
                Tap(p, BingoPage(p).Close);
                Run(app, p, 0.3f);
                DesignApp later = SummerBingoApp(root, data)!;
                Expect(!app.IsOpen(Overlay.Bingo) && later.Bingo!.View == 2, "a new launch opens on the card last looked at");
                app.OpenBingo();
                Run(app, p, 0.6f);
            });

            (DesignApp App, BingoSession S) Grand(SkiaPainter p, string data)
            {
                (DesignApp app, BingoSession s) = At(p, data, Enumerable.Range(0, 64).Where(i => i != 60));
                Win(app, p, s, 60, BingoLook.NextAt + 0.2f);
                for (int i = 0; i < 200 && !Shows(p, PlaytestText.T("minigame.tap_open")); i++)
                {
                    Run(app, p, 1f / 30f);
                }

                Run(app, p, 0.4f);
                return (app, s);
            }

            void Open(DesignApp app, SkiaPainter p, float after)
            {
                p.Dispatch(p.Width / 2f, p.Height * 0.6f);
                Run(app, p, after);
            }

            Box Avatar(SkiaPainter p, int i)
            {
                BingoRegions r = BingoPage(p);
                return BingoScreen.AvatarBox(r, BingoScreen.GrandLayout(r), i, 2);
            }

            yield return new Fixture(911, "bingo-grand", "Summer Bingo: all four cards full: the red chest in the page's middle, waiting for the tap", (p, data) =>
            {
                (DesignApp app, BingoSession s) = Grand(p, data);
                Tap(p, BingoPage(p).Close);
                Run(app, p, 0.3f);
                Expect(!app.IsOpen(Overlay.Bingo) && s.Game.Grand.State == MakeoverFinale.Closed, "the cross leaves it for later, still closed");
                app.OpenBingo();
                Run(app, p, 0.1f);
                Tap(p, BingoPage(p).Cells[0]);
                Run(app, p, 3.5f);
                Expect(s.Picked < 0, "no picture comes forward as the chest is about to leap");
                Expect(s.Game.Grand.Waiting && Shows(p, PlaytestText.T("minigame.tap_open")), "it waits");
            });

            yield return new Fixture(912, "bingo-grand-open", "Summer Bingo: what the grand chest held: the coins and the boosters over it, two avatars over them, the first chosen, Collect", (p, data) =>
            {
                (DesignApp app, BingoSession s) = Grand(p, data);
                Open(app, p, BingoLook.CollectAt + 0.8f);
                Expect(s.Game.Grand.State == MakeoverFinale.Opened && !s.CanCollect(app.Now) && Shows(p, PlaytestText.T("summerbingo.choose")) && !Shows(p, PlaytestText.T("summerbingo.collect")), "an avatar first");
                Tap(p, Avatar(p, 0));
                Run(app, p, 0.4f);
                Expect(s.Game.Grand.Picked == 0 && s.CanCollect(app.Now) && Shows(p, PlaytestText.T("summerbingo.collect")), "an avatar chosen, Collect");
            });

            yield return new Fixture(913, "bingo-grand-retry", "Summer Bingo: a Collect the phone could not save: everything stays, with a note to try again; opened again, the chest still stands open", (p, data) =>
            {
                (DesignApp app, BingoSession s) = Grand(p, data);
                Open(app, p, BingoLook.CollectAt + 0.8f);
                Tap(p, Avatar(p, 1));
                Run(app, p, 0.3f);
                Expect(app.Back() && !app.IsOpen(Overlay.Bingo), "left with the chest open");
                Run(app, p, 0.6f);
                app.OpenBingo();
                Run(app, p, 0.3f);
                Expect(s.Game.Grand.Picked == 1 && s.CanCollect(app.Now), "it stands open as it was left");
                string blocker = Path.Combine(data, SaveService.FolderName, SaveService.FileName + ".tmp");
                Directory.CreateDirectory(blocker);
                Tap(p, BingoScreen.GrandLayout(BingoPage(p)).Button);
                Run(app, p, 0.2f);
                Expect(s.CollectedAt == BingoSession.Never && Shows(p, PlaytestText.T("summerbingo.retry")), "Collect stays, with its note");
                Directory.Delete(blocker);
            });

            yield return new Fixture(914, "bingo-done", "Summer Bingo: collected: the four cards full, the grand chest open with its check", (p, data) =>
            {
                (DesignApp app, BingoSession s) = Grand(p, data);
                Open(app, p, BingoLook.CollectAt + 0.8f);
                Tap(p, Avatar(p, 0));
                Run(app, p, 0.3f);
                int coins = app.Meta.Save.Wallet.Petals;
                Expect(s.Collect(app.Now) == EventCredit.Credited && app.Meta.Save.Wallet.Petals == coins + s.Plan.Grand.Coins, "its coins");
                Expect(app.Meta.Save.Cosmetics.Equipped["profile.avatar"] == BingoPlans.SummerAvatars[0], "the avatar is on");
                Run(app, p, 1.4f);
                Expect(!s.GrandOn(app.Now) && Shows(p, PlaytestText.T("summerbingo.done")), "back on the page, all done");
            });

            yield return new Fixture(915, "bingo-tip", "Summer Bingo: a tap on the grand chest: what it holds, one avatar of two", (p, data) =>
            {
                (DesignApp app, BingoSession s) = At(p, data, BingoHalf);
                Tap(p, BingoPage(p).Grand);
                Run(app, p, 0.5f);
                Expect(s.Tip.Shown == BingoSession.GrandTip && Shows(p, PlaytestText.F("summerbingo.one_of", 2)), "its tooltip");
            });

            yield return new Fixture(917, "bingo-draw", "Summer Bingo: \"Pick for me!\": the page darkened, the pictures left lighting up one after another; back stops it, a full card gives way to the next one first, no life left says so at once", (p, data) =>
            {
                (DesignApp app, BingoSession s) = At(p, data, BingoHalf.Concat(Enumerable.Range(16, 16)));
                Tap(p, BingoPage(p).Play);
                Run(app, p, 0.5f);
                Expect(s.Drawn.Count == BingoLook.DrawSteps && s.Drawn.All(c => c < 16 && !s.Game.Won(c)) && !s.Free(app.Now), "a draw among the first card's pictures left");
                Expect(app.Back() && app.IsOpen(Overlay.Bingo) && s.Drawn.Count == 0, "back stops it");
                Run(app, p, 0.1f);
                Tap(p, BingoPage(p).Tabs[1]);
                Run(app, p, 0.8f);
                Tap(p, BingoPage(p).Play);
                Run(app, p, 0.6f);
                Expect(s.View == 2 && s.Drawn.Count > 0 && s.Drawn.All(c => c / BingoPlan.Cells == 2), "a full card: the next one's pictures");
                app.Back();
                app.Lives.Set(app.LocalNow, 0, TimeSpan.Zero);

                Run(app, p, 0.1f);
                Tap(p, BingoPage(p).Play);
                Run(app, p, 0.3f);
                Expect(app.IsOpen(Overlay.NoLives) && s.Drawn.Count == 0, "no draw without a life");
                app.CloseOverlay();
                app.Lives.Refill();
                Run(app, p, 0.1f);
                Tap(p, BingoPage(p).Tabs[0]);
                Run(app, p, 0.8f);
                Tap(p, BingoPage(p).Play);
                Run(app, p, 0.62f);
            });

            yield return new Fixture(918, "bingo-draw-flash", "Summer Bingo: the draw has fallen on a picture: it flashes twice, then its level starts by itself; the next draw falls on another", (p, data) =>
            {
                (DesignApp app, BingoSession s) = At(p, data, BingoHalf);
                int before = -1;
                for (int i = 0; i < 3; i++)
                {
                    Tap(p, BingoPage(p).Play);
                    Run(app, p, BingoLook.DrawEnds(BingoLook.DrawSteps) - 0.1f);
                    int chosen = s.Drawn[s.Drawn.Count - 1];
                    Expect(app.IsOpen(Overlay.Bingo) && chosen != before, "not started yet, not the same again");
                    Run(app, p, 0.3f);
                    Expect(app.Screen == Screen.RoundLevel && app.Round?.Browse is { } b && b.Index == s.LevelOf(chosen), "its level starts");
                    before = chosen;
                    Expect(app.Back() && app.IsOpen(Overlay.Bingo), "back on the page");
                    Run(app, p, 0.4f);
                }

                // As on the phone: a loading screen between the page and the level, the picture lit until it covers the page.
                app.LoadingAlways = true;
                Tap(p, BingoPage(p).Play);
                Run(app, p, BingoLook.DrawEnds(BingoLook.DrawSteps) + 0.1f);
                Expect(app.Transitioning && app.IsOpen(Overlay.Bingo) && s.Drawn.Count > 0 && app.Back() && app.Transitioning, "a loading comes, back does not stop it");
                Run(app, p, 1.2f);
                Expect(app.Transitioning && app.Screen == Screen.RoundLevel && Shows(p, PlaytestText.T("loading.word")), "the level under it");
                Run(app, p, HeroLoading.TransitionSeconds);
                Expect(!app.Transitioning && app.Screen == Screen.RoundLevel && app.Round!.Browse!.Index == s.LevelOf(s.LastDrawn), "the level of the picture drawn");
                app.LoadingAlways = false;
                app.Back();
                Run(app, p, 0.4f);
                Tap(p, BingoPage(p).Play);
                Run(app, p, BingoLook.FlashAt(BingoLook.DrawSteps) + 0.14f);
            });

            yield return new Fixture(916, "bingo-explainer", "Summer Bingo: its explainer: the four cards, a picture, a row's prize, the card's chest", (p, data) =>
            {
                (DesignApp app, _) = At(p, data, BingoHalf);
                Tap(p, BingoPage(p).Info);
                Run(app, p, 5f);
                Expect(app.IsOpen(Overlay.Explainer) && p.Slots.Contains("ui.explainer"), "the info button opens the explainer");
            });
        }
    }

    /// <summary>
    /// Summer Bingo's film (<c>--summer-bingo-motion &lt;dir&gt; [part]</c>), every move by a finger's tap: <c>1</c> the page, a picture chosen, its level, the win coming back and closing two
    /// lines, the other cards, a card's last picture with its chest; <c>2</c> the last picture of all and the grand prize to its Collect; <c>3</c> "Pick for me!" and the level it starts. The parts may be filmed at once.
    /// </summary>
    internal static class SummerBingoFilm
    {
        public static void Run(string root, string folder, int part)
        {
            using var film = new Film(folder, "summerbingo-" + part, (data, p) => Fixtures.SummerBingoApp(root, data)!, fps: 30);
            SkiaPainter p = film.P;
            DesignApp app = film.App;
            BingoSession s = app.Bingo!;
            BingoRegions r = Fixtures.BingoPage(p);
            void Open(IEnumerable<int> won)
            {
                app.GoHome();
                s.Set(won, app.Now);
                film.Until(Math.Max(1.5f, app.Now + 0.4f));
                app.OpenBingo();
                film.Skip(0.6f);
            }

            // The level was won and its button pressed: the page comes back with the picture.
            void Back(int cell, float seconds, string name)
            {
                app.GoHome();
                s.Won(s.LevelOf(cell));
                app.ReturnToBingo();
                film.Shoot(seconds, name);
            }

            if (part == 3)
            {
                app.LoadingAlways = true;
                Open(Fixtures.BingoHalf);
                film.Shoot(1.2f, "the card, its bar");
                film.Tap(r.Play);
                film.Shoot(BingoLook.DrawEnds(BingoLook.DrawSteps), "Pick for me!");
                film.Shoot(HeroLoading.TransitionSeconds + 1.8f, "the loading, its level");
                return;
            }

            if (part == 1)
            {
                Open(Fixtures.BingoHalf);
                film.Shoot(1.4f, "the card");
                film.Tap(r.Cells[6]);
                film.Shoot(1.5f, "a picture chosen");
                film.Tap(r.Start);
                film.Shoot(1.6f, "its level");
                Back(6, BingoLook.ShownBy(2, false) + 0.8f, "back with the win: two lines");
                foreach (int card in new[] { 1, 2, 3, 0 })
                {
                    film.Tap(r.Tabs[card]);
                    film.Shoot(card == 0 ? 0.7f : 1.1f, BingoEvent.CardName(card));
                }

                film.Tap(r.Grand);
                film.Shoot(1.8f, "what the grand chest holds");
                Open(Enumerable.Range(0, 16).Where(i => i != 9).Concat(new[] { 16, 21, 26 }));
                Back(9, BingoLook.NextAt + 1.4f, "a card's last picture");
                return;
            }

            Open(Enumerable.Range(0, 64).Where(i => i != 60));
            film.Shoot(0.8f, "one picture left");
            Back(60, BingoLook.NextAt, "the last picture");
            film.Shoot(3.4f, "the grand chest");
            p.Dispatch(p.Width / 2f, p.Height * 0.6f);
            film.Shoot(BingoLook.CollectAt + 1.0f, "it opens");
            film.Tap(BingoScreen.AvatarBox(r, BingoScreen.GrandLayout(r), 1, 2));
            film.Shoot(1.2f, "an avatar");
            film.Tap(BingoScreen.GrandLayout(r).Button);
            film.Shoot(2.6f, "collected");
        }
    }
}
