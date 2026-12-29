using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// A claimed reward's show on the Bloom Pass (the owner's word and recording of 2026-12-28; frames 804–809 and <c>--claim-motion</c>): a sum of coins
    /// flying in, a booster waiting for its tap, the coins on their way into the pill, a gift chest waiting and open, an avatar landing in the profile's.
    /// </summary>
    public static partial class Fixtures
    {
        /// <summary>The pass' page on a player at Level 40 with <paramref name="hearts"/>, premium bought, everything before tier <paramref name="from"/> claimed.</summary>
        internal static DesignApp ClaimPage(SkiaPainter p, string data, ContentSet content, int hearts, int from)
        {
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 39);
            CloseAll(app);
            ReadyToClaim(app, hearts, from);
            RunTo(app, p, 1.5f);
            app.OpenPass();
            ScrollTo(p, app, from);
            Run(app, p, 1f);
            return app;
        }

        /// <summary>The rows scrolled so that <paramref name="tier"/> stands first in view.</summary>
        internal static void ScrollTo(SkiaPainter p, DesignApp app, int tier)
        {
            int count = BloomPassPlan.Tiers.Count;
            BloomPassRegions top = BloomPassLook.Layout(p.Width, p.Height, p.Insets, count, app.Pass.Game.Reached);
            app.PassScroll = BloomPassLook.Focus(top, Math.Min(count, tier + BloomPassLook.RowsAbove) - 1);
        }

        internal static void ReadyToClaim(DesignApp app, int hearts, int from)
        {
            app.Pass.Ensure(app.LocalNow);
            app.Pass.AddHearts(hearts);
            app.Pass.Unlock(-10f);
            for (int tier = 1; tier < from; tier++)
            {
                app.Pass.Claim(tier, BloomPassTrack.Free, -10f);
                app.Pass.Claim(tier, BloomPassTrack.Premium, -10f);
            }

            app.Pass.SeenAll();
        }

        /// <summary>The Claim of tier <paramref name="tier"/> on <paramref name="track"/> on the page as it stands.</summary>
        internal static Box ClaimOf(SkiaPainter p, DesignApp app, int tier, BloomPassTrack track)
        {
            BloomPassRegions r = BloomPassScreen.Regions(p, app);
            return BloomPassLook.Card(track == BloomPassTrack.Free ? r.Free[tier - 1] : r.Premium[tier - 1], true).Claim;
        }

        public static IEnumerable<Fixture> RewardShows(ContentSet content)
        {
            // Claimed <since> seconds ago by a tap on the Claim.
            DesignApp Claimed(SkiaPainter p, string data, int hearts, int tier, BloomPassTrack track, float since)
            {
                DesignApp app = ClaimPage(p, data, content, hearts, tier);
                Tap(p, ClaimOf(p, app, tier, track));
                Expect(app.Pass.Game.IsClaimed(tier, track) && app.Pass.Show != null, "claimed, and its show on");
                RunTo(app, p, app.Pass.Show!.At + since);
                return app;
            }

            yield return new Fixture(804, "claim-flying", "The Bloom Pass, 86 hearts, premium: tier 5's 200 premium coins claimed 0.8 s ago (credited at once): the page dark, the heap of coins flying in large from the right on an arc with golden sparkles behind it; no button of the page takes a tap", (p, data) =>
            {
                DesignApp app = ClaimPage(p, data, content, 86, 5);
                long before = app.ShownPetals;
                Tap(p, ClaimOf(p, app, 5, BloomPassTrack.Premium));
                Expect(app.ShownPetals == before + 200, "credited before the show: " + before + " → " + app.ShownPetals);
                RunTo(app, p, app.Pass.Show!.At + 0.8f);
                p.Slots.Clear();
                Run(app, p, 1f / 60f);
                Expect(p.Slots.Contains(RewardShowView.Slot), "the show");
                Expect(!Shows(p, PlaytestText.T("reward.tap_claim")), "no words yet");
                BloomPassRegions r = BloomPassScreen.Regions(p, app);
                Tap(p, r.Close);
                Expect(app.IsOpen(Overlay.BloomPass) && float.IsNaN(app.Pass.Show!.TakenAt), "a tap on the page's close is the show's, and too early for it");
            });

            yield return new Fixture(805, "claim-waiting", "Tier 4's premium two Bloom Bursts claimed 2.2 s ago: the booster large in the middle over its slowly turning rays with \"×2\", \"Tap to claim\" under it; it waits as long as the player does", (p, data) =>
            {
                DesignApp app = Claimed(p, data, 86, 4, BloomPassTrack.Premium, 2.2f);
                Expect(Shows(p, PlaytestText.T("reward.tap_claim")) && Shows(p, PlaytestText.F("offer.times", 2)), "its count and the words");
                Run(app, p, 6f);
                Expect(app.Pass.Show != null && Shows(p, PlaytestText.T("reward.tap_claim")), "still waiting");
            });

            yield return new Fixture(806, "claim-coins-away", "The 200 coins taken 1.05 s ago: the coins' pill slid in at the top, the coins flying into it one by one out of the shrinking heap, each with its trail, the number running up from what it was before the claim", (p, data) =>
            {
                DesignApp app = ClaimPage(p, data, content, 86, 5);
                long before = app.ShownPetals;
                Tap(p, ClaimOf(p, app, 5, BloomPassTrack.Premium));
                RunTo(app, p, app.Pass.Show!.At + 2f);
                Tap(p, new Box(p.Width / 2f - 2f, p.Height * 0.8f, p.Width / 2f + 2f, (p.Height * 0.8f) + 4f));
                float taken = app.Pass.Show.TakenAt;
                Expect(!float.IsNaN(taken), "a tap anywhere takes them");
                RunTo(app, p, taken + 0.5f);
                Expect(Shows(p, NumberText.Group(before)), "the pill as it was: " + before);
                RunTo(app, p, taken + app.Pass.Show.LastLands + 0.15f);
                Expect(Shows(p, NumberText.Group(before + 200)), "and with the 200: " + (before + 200));
                RunTo(app, p, taken + RewardShowLook.Over(app.Pass.Show.LastLands) + 0.1f);
                Expect(app.Pass.Show == null && app.IsOpen(Overlay.BloomPass), "over: the pass' page again");
                Tap(p, ClaimOf(p, app, 6, BloomPassTrack.Premium));
                Expect(app.Pass.Game.IsClaimed(6, BloomPassTrack.Premium) && app.Pass.Show != null, "the next Claim takes its tap");
                app.Pass.EndShow();
                app.Pass.Claim(7, BloomPassTrack.Free, app.Now);

                // The picture: the same moment again, with another sum.
                BloomPassRegions r = BloomPassScreen.Regions(p, app);
                Tap(p, BloomPassLook.Card(r.Premium[6], true).Claim);
                Expect(app.Pass.Show != null && app.Pass.Show.Items[0].Coins == 150, "tier 7's 150 coins");
                RunTo(app, p, app.Pass.Show!.At + 2f);
                app.Pass.Show.Tap(app.Now);
                RunTo(app, p, app.Pass.Show.TakenAt + 1.05f);
            });

            yield return new Fixture(807, "claim-gift-waiting", "Tier 5's free gift claimed 2 s ago: the game's purple chest, shut, landed on the dark page with its light behind it, \"Tap to open\"", (p, data) =>
            {
                Claimed(p, data, 86, 5, BloomPassTrack.Free, 2f);
                Expect(Shows(p, PlaytestText.T("minigame.tap_open")) && !Shows(p, PlaytestText.T("reward.tap_claim")), "Tap to open");
            });

            yield return new Fixture(808, "claim-gift-open", "The same gift tapped open 2.2 s ago: the lid up, coins and hearts thrown out, its 60 coins and a charge of every booster over it with their counts, \"Tap to claim\"", (p, data) =>
            {
                DesignApp app = Claimed(p, data, 86, 5, BloomPassTrack.Free, 1.6f);
                app.Back();
                Expect(app.IsOpen(Overlay.BloomPass) && !float.IsNaN(app.Pass.Show!.OpenedAt), "the system back does what a tap does: it opens");
                RunTo(app, p, app.Pass.Show.OpenedAt + 2.2f);
                Expect(Shows(p, PlaytestText.T("reward.tap_claim")) && !Shows(p, PlaytestText.T("minigame.tap_open")), "Tap to claim");
                Expect(p.Texts.Count(t => t.Text == PlaytestText.F("offer.times", 1)) >= 4, "a charge of every booster");
            });

            yield return new Fixture(809, "claim-avatar", "Tier 10's premium avatar taken 0.62 s ago: the Heart Princess flying up to the profile's avatar slid in at the top left, which still shows the old one until she lands", (p, data) =>
            {
                DesignApp app = Claimed(p, data, 110, 10, BloomPassTrack.Premium, 2f);
                app.Pass.Show!.Tap(app.Now);
                Expect(!float.IsNaN(app.Pass.Show.TakenAt) && app.Pass.Show.AvatarBefore != app.Meta.Profile.Avatar, "the avatar worn already, the old one kept for the show");
                RunTo(app, p, app.Pass.Show.TakenAt + 0.62f);
            });
        }

        /// <summary>
        /// The show filmed (<c>--claim-motion &lt;dir&gt; [coins|booster|gift|avatar]</c>): one kind, or the pass' page with coins, a booster, a gift chest and an avatar claimed one after another.
        /// </summary>
        public static void ClaimMotion(ContentSet content, string folder, string? kind)
        {
            (string Name, int Tier, BloomPassTrack Track)[] all =
            {
                ("coins", 7, BloomPassTrack.Premium), ("booster", 8, BloomPassTrack.Premium), ("gift", 10, BloomPassTrack.Free), ("avatar", 10, BloomPassTrack.Premium),
            };
            using var film = new Film(content, folder, "claim-" + (kind ?? "all"), wins: 39);
            ReadyToClaim(film.App, 106, 7);
            film.App.OpenPass();
            ScrollTo(film.P, film.App, 7);
            film.Skip(1.2f);
            film.Shoot(0.5f, "the page");
            foreach ((string name, int tier, BloomPassTrack track) in all)
            {
                if (kind != null && kind != name)
                {
                    continue;
                }

                film.Tap(ClaimOf(film.P, film.App, tier, track));
                RewardShow show = film.App.Pass.Show ?? throw new InvalidOperationException("Tier " + tier + "'s " + name + " was not claimed.");
                film.Shoot(show.Chest == null ? 2.5f : 2.3f, name);
                if (show.Chest != null)
                {
                    show.Tap(film.Now);
                    film.Shoot(2.9f, "opened");
                }

                show.Tap(film.Now);
                film.Shoot(RewardShowLook.Over(show.LastLands) + 0.5f, "taken");
            }
        }
    }
}
