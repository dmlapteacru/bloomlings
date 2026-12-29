using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// A claimed reward's show on the Bloom Pass (<see cref="RewardShowView"/>) on a slow phone (<see cref="SlowPhone"/>): two and a half seconds after the page
    /// opened, claims of every kind (coins, a booster, a booster without limit, a gift chest, an avatar) play from the tap to the page again without holding it, and
    /// nothing in them is drawn before it was there; then hearts come in and the page's opening (the bar, the padlock, the rows, the new divider) plays the same way.
    /// On every preview run.
    /// </summary>
    public static class RewardShowLoadingCheck
    {
        public static IEnumerable<string> Run(string root)
        {
            var failures = new List<string>();
            EventPack pack = Fixtures.EventSeries(root).First();
            SlowPhone.InFolder("claim-loading", folder =>
            {
                using var phone = new SlowPhone("claim loading", root, pack, folder, failures);
                DesignApp app = phone.App;
                Fixtures.ReadyToClaim(app, 106, 7);
                phone.For(1f);
                phone.Slow();
                phone.Part("the page opens", () =>
                {
                    app.OpenPass();
                    Fixtures.ScrollTo(phone.Painter, app, 7);
                    phone.For(2.5f);
                }, counts: false);
                foreach ((string what, int tier, BloomPassTrack track) in new[]
                {
                    ("coins", 7, BloomPassTrack.Premium), ("a booster", 8, BloomPassTrack.Premium), ("a booster without limit", 9, BloomPassTrack.Premium), ("a gift chest", 10, BloomPassTrack.Free),
                    ("an avatar", 10, BloomPassTrack.Premium),
                })
                {
                    phone.Part(what + " claimed", () =>
                    {
                        phone.Tap(Fixtures.ClaimOf(phone.Painter, app, tier, track));
                        phone.Draw();
                        if (!(app.Pass.Show is RewardShow show))
                        {
                            phone.Fail(what + " was not claimed");
                            return;
                        }

                        phone.For(1.7f);
                        if (show.Chest != null)
                        {
                            show.Tap(app.Now);
                            phone.For(RewardShowLook.HeldTakeFrom(show.Items.Count) + 0.3f);
                        }

                        show.Tap(app.Now);
                        phone.For(RewardShowLook.Over(show.LastLands) + 0.2f);
                        if (app.Pass.Show != null)
                        {
                            phone.Fail(what + "'s show did not end");
                        }
                    });
                }

                // The page left, a tier's hearts won, the page opened again: its opening from the first frame to the last.
                phone.For(0.5f);
                app.CloseOverlay();
                phone.For(0.5f);
                app.Pass.AddHearts(9);
                phone.Part("the opening with new hearts", () =>
                {
                    app.OpenPass();
                    phone.Draw();
                    if (!(app.Pass.Opening is BloomPassOpening opening) || opening.Crossed != 1)
                    {
                        phone.Fail("no opening over one tier");
                        return;
                    }

                    phone.For(opening.Total + 0.3f);
                    if (app.Pass.Opening != null || app.Pass.Game.Unseen)
                    {
                        phone.Fail("the opening did not end");
                    }
                });
            });

            // A player who comes with hearts not seen yet, to a page never opened before: only its first pictures may be waited for.
            SlowPhone.InFolder("pass-opening-loading", folder =>
            {
                using var phone = new SlowPhone("pass opening", root, pack, folder, failures);
                DesignApp app = phone.App;
                app.Pass.Ensure(app.LocalNow);
                app.Pass.AddHearts(36);
                app.Pass.SeenAll();
                app.Pass.AddHearts(21);
                phone.For(1f);
                phone.Slow();
                phone.Part("the page opens", () =>
                {
                    app.OpenPass();
                    phone.Until("the page is there", () => app.Pass.Opening is BloomPassOpening o && app.Now - app.Pass.OpeningAt > 0.15f);
                }, counts: false);
                phone.Part("the first opening", () =>
                {
                    phone.For(app.Pass.Opening!.Total + 0.3f);
                    if (app.Pass.Opening != null || app.Pass.Game.Unseen)
                    {
                        phone.Fail("the opening did not end");
                    }
                });
            });
            return failures;
        }
    }
}
