using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Rounds;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The bingo's page (<see cref="BingoScreen"/>) on a slow phone (<see cref="SlowPhone"/>): it waits once, when it opens; from then on a picture tapped, every card brought in, a tooltip, a
    /// level won with the line it closes, a card's last picture with its chest and the next card, and the grand prize from its waiting to Collect never hold it, and nothing is
    /// drawn before it was asked for in time. On every preview run.
    /// </summary>
    public static class BingoLoadingCheck
    {
        public static IEnumerable<string> Run(string root)
        {
            var failures = new List<string>();
            foreach (EventPack pack in Fixtures.EventSeries(root).Where(e => e.Page == BingoEvent.Page))
            {
                SlowPhone.InFolder("bingo-loading", folder =>
                {
                    Played(root, pack, Path.Combine(folder, "played"), failures);
                    Waiting(root, pack, Path.Combine(folder, "waiting"), failures);
                });
            }

            return failures;
        }

        /// <summary>The page from Home, a line and a card closed by levels won, then the last card's.</summary>
        private static void Played(string root, EventPack pack, string folder, List<string> failures)
        {
            using var phone = new SlowPhone("bingo loading", root, pack, folder, failures);
            DesignApp app = phone.App;
            BingoSession s = app.Bingo!;
            // The same draws on every run.
            s.Dice = new Random(3).Next;
            Open(phone, s, Fixtures.BingoHalf, "opening from Home");
            phone.For(2f);
            BingoRegions r = Fixtures.BingoPage(phone.Painter);
            phone.Part("two pictures tapped and put back", () =>
            {
                foreach (int cell in new[] { 6, 11 })
                {
                    phone.Tap(r.Cells[cell]);
                    phone.For(0.8f);
                    if (s.Picked != cell)
                    {
                        phone.Fail($"picture {cell} did not come forward");
                    }

                    s.LetGo(app.Now);
                    phone.For(0.5f);
                }
            });
            phone.For(3f);
            phone.Part("every card brought in and the grand chest's tooltip", () =>
            {
                for (int card = 1; card <= BingoLook.CardCount; card++)
                {
                    phone.Tap(r.Tabs[card % BingoLook.CardCount]);
                    phone.For(0.7f);
                }

                phone.Tap(r.Grand);
                phone.For(0.5f);
                if (s.View != 0 || s.Tip.Shown != BingoSession.GrandTip)
                {
                    phone.Fail($"card {s.View} in view, tooltip {s.Tip.Shown}");
                }

                s.CloseTip();
                phone.For(0.3f);
            });

            phone.Part("\"Pick for me!\" and the loading into its level", () =>
            {
                phone.Tap(r.Play);
                phone.For(BingoLook.DrawEnds(BingoLook.DrawSteps) + 0.1f);
                if (!app.Transitioning)
                {
                    phone.Fail("no loading after the draw");
                }

                phone.Until("the level", phone.InLevel);
            }, covered: true);
            phone.Part("back from the level, nothing won", () =>
            {
                app.Back();
                phone.For(1f);
            });
            // The first seconds of a level with a key turning on its board (its back was first asked for as it turned round, 2026-12-26).
            int key = Enumerable.Range(1, s.Pack.Rounds.LevelCount).First(n => s.Pack.Rounds.GetLevel(n).Latches.Count > 0 && !s.Game.Won(s.CellOf(n)));
            phone.Part("the loading into a level with a key", () =>
            {
                app.PlayBingo(s.CellOf(key));
                phone.Until("the level", phone.InLevel);
            }, covered: true);
            phone.Part("that level's first seconds", () => phone.For(4f));
            app.Back();
            phone.For(0.5f);
            phone.Win(() => app.PlayBingo(6), s.LevelOf(6));
            phone.Part("back with a win that closes two lines", () =>
            {
                app.Round!.Next();
                phone.For(BingoLook.ShownBy(2, false) + 0.5f);
            });
            if (s.Game.Wins != Fixtures.BingoHalf.Length + 1 || s.Game.Unseen || s.WonCell >= 0)
            {
                phone.Fail($"{s.Game.Wins} pictures won, unseen {s.Game.Unseen}");
            }

            app.CloseOverlay();
            Open(phone, s, Enumerable.Range(0, BingoPlan.Cells).Where(i => i != 12), "opening with one picture left");
            phone.For(2f);
            phone.Win(() => app.PlayBingo(12), s.LevelOf(12));
            phone.Part("back with a card's last picture: its chest and the next card", () =>
            {
                app.Round!.Next();
                phone.For(BingoLook.ShownBy(2, true) + 1f);
            });
            if (s.View != 1)
            {
                phone.Fail($"card {s.View} in view after the first was filled");
            }

            app.CloseOverlay();
            Open(phone, s, Enumerable.Range(0, s.Plan.Total - 1), "opening with the last picture left");
            phone.For(4f);
            phone.Part("the last picture", () =>
            {
                s.Test(app.Now);
                phone.For(BingoLook.NextAt + 0.2f);
            });
            Grand(phone, s);
        }

        /// <summary>A new launch's page on the grand prize still to open: nothing of it was asked for before.</summary>
        private static void Waiting(string root, EventPack pack, string folder, List<string> failures)
        {
            using var phone = new SlowPhone("bingo loading, a new launch", root, pack, folder, failures);
            BingoSession s = phone.App.Bingo!;
            Open(phone, s, Enumerable.Range(0, s.Plan.Total), "opening from Home on the grand prize waiting");
            Grand(phone, s);
        }

        private static void Open(SlowPhone phone, BingoSession s, IEnumerable<int> won, string what)
        {
            s.Set(won, phone.App.Now);
            phone.For(0.3f);
            phone.Slow();
            phone.Part(what, () =>
            {
                phone.App.OpenBingo();
                phone.Until("the page", () => s.Whole);
            }, counts: false);
        }

        private static void Grand(SlowPhone phone, BingoSession s)
        {
            DesignApp app = phone.App;
            phone.Part("the grand chest coming out", () => phone.Until("the grand chest", () => s.Game.Grand.Waiting && s.Chest.Runs(s.Show(app.Now)) && s.Chest.Since(s.Show(app.Now)) >= ChestOpening.TapFrom + 0.5f));
            phone.Part("its opening", () =>
            {
                s.OpenGrand(app.Now);
                phone.For(BingoLook.CollectAt + 0.8f);
            });
            phone.Part("an avatar and Collect", () =>
            {
                s.PickAvatar(1);
                phone.For(0.6f);
                if (s.Collect(app.Now) != EventCredit.Credited)
                {
                    phone.Fail("Collect paid nothing");
                }

                phone.For(1.6f);
            });
        }
    }
}
