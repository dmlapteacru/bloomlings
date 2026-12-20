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
    /// The Bloom Pass (the owner's mockup "Bloom Pass · Sweet Hearts" of 2026-12-20; frames 750–757): Home's bubble with his golden
    /// ticket, the page opened from it (fresh, filling), the mockup's state (tier 9 being earned at 6/10, 7 and 8 claimed), rewards
    /// waiting with their Claim and one claimed, the premium purchase's confirmation, premium unlocked with its padlocks springing
    /// open, the pass complete scrolled to its end (the avatar claimed), and its explainer.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> BloomPass(ContentSet content)
        {
            ReferenceHomeRegions Home(SkiaPainter p) => ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));

            // A player at Level 40 on Home with <hearts> in the pass and the free rewards of tiers up to <claimed> claimed.
            DesignApp OnHome(SkiaPainter p, string data, int hearts, int claimed = 0, bool premium = false)
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 39);
                CloseAll(app);
                app.Pass.Ensure(app.LocalNow);
                app.Pass.AddHearts(hearts);
                if (premium)
                {
                    app.Pass.Unlock(-10f);
                }

                for (int tier = 1; tier <= claimed; tier++)
                {
                    Expect(app.Pass.Claim(tier, BloomPassTrack.Free, -10f), "tier " + tier + "'s free reward claimed");
                }

                RunTo(app, p, 1.5f);
                return app;
            }

            // The page opened by a tap on its Home bubble, <settle> seconds in.
            DesignApp Open(SkiaPainter p, string data, int hearts, float settle, int claimed = 0, bool premium = false)
            {
                DesignApp app = OnHome(p, data, hearts, claimed, premium);
                Box bubble = HomeScreen.BubbleBox(Home(p), app, BloomPassScreen.BubbleKey);
                Expect(bubble.Width > 0f, "the pass' bubble on Home");
                Tap(p, bubble);
                Run(app, p, settle);
                Expect(app.IsOpen(Overlay.BloomPass), "the bubble opens the pass' page");
                return app;
            }

            // The page's parts and every whole row in view: the tier on its node, each reward's count, the checks and padlocks.
            BloomPassRegions ExpectPage(DesignApp app, SkiaPainter p)
            {
                p.Slots.Clear();
                Run(app, p, 0.05f);
                BloomPassGame g = app.Pass.Game;
                Expect(p.Slots.Contains("ui.bloompass") && p.Slots.Contains("ui.bloompass.header") && p.Slots.Contains("ui.bloompass.logo"), "the page, his scene and his logo");
                Expect(p.Slots.Contains("ui.bloompass.timer") && Shows(p, app.Pass.TimerText(app.LocalNow)), "the time left under the logo");
                Expect(p.Slots.Contains("ui.bloompass.bar") && Shows(p, g.InTier + "/" + BloomPassPlan.PointsPerTier), "the hearts bar with " + g.InTier + "/10");
                Expect(p.Slots.Contains("ui.bloompass.well") && p.Slots.Contains("ui.bloompass.card") && p.Slots.Contains("ui.bloompass.node"), "the well, the cards and the nodes");
                Expect(Shows(p, PlaytestText.T("bloompass.free")) && Shows(p, PlaytestText.T("bloompass.premium")), "Free and Premium over the rows");
                Expect(g.Premium ? Shows(p, PlaytestText.T("bloompass.unlocked")) : Shows(p, BloomPassPlan.PriceText), "the Unlock pill (Unlocked once bought)");
                Expect(p.Slots.Contains("ui.info.round"), "the game's blue (i)");
                Expect(p.Slots.Contains("ui.close.round") || p.Slots.Contains("ui.close"), "the game's red round close");
                BloomPassRegions r = BloomPassScreen.Regions(p, app);
                int shown = 0;
                bool padlock = false, check = false;
                for (int i = 0; i < BloomPassPlan.Tiers.Count; i++)
                {
                    if (r.Free[i].Top < r.View.Top || r.Free[i].Bottom > r.View.Bottom)
                    {
                        continue;
                    }

                    shown++;
                    int tier = i + 1;
                    Expect(Shows(p, tier.ToString(System.Globalization.CultureInfo.InvariantCulture)), "tier " + tier + " on its node");
                    BloomPassReward free = BloomPassPlan.Tiers[i].Free;
                    Expect(free.Kind != BloomPassRewardKind.Coins || Shows(p, PlaytestText.F("offer.times", NumberText.Group(free.Amount))), "tier " + tier + "'s free coins ×" + free.Amount);
                    padlock |= !g.Premium;
                    check |= g.IsClaimed(tier, BloomPassTrack.Free) || g.IsClaimed(tier, BloomPassTrack.Premium);
                }

                Expect(shown >= 3, "at least three whole rows in view (" + shown + ")");
                Expect(!padlock || p.Slots.Contains("ui.album.padlock"), "the padlocks on the premium cards while locked");
                Expect(!check || p.Slots.Contains("ui.check.round") || p.Slots.Contains("ui.badge.ball/green"), "the check on a claimed reward");
                return r;
            }

            yield return new Fixture(750, "bloompass-bubble", "Home at Level 40 with 30 hearts in the pass: the Bloom Pass bubble at the right under Treasure Trail, his golden ticket with the winged heart, the season's \"13d 23h\" on it, calling while three rewards wait", (p, data) =>
            {
                DesignApp app = OnHome(p, data, 30);
                p.Slots.Clear();
                Run(app, p, 0.1f);
                Expect(p.Slots.Contains("ui.home.bubble.bloompass"), "the pass' bubble drawn");
                Expect(p.DrawnSprites.Contains(BloomPassScreen.Ticket) || !p.HasSprite(BloomPassScreen.Ticket), "his golden ticket on it");
                Expect(Shows(p, PlaytestText.T("bloompass.bubble")), "its label");
                Expect(Shows(p, app.Pass.TimerText(app.LocalNow)), "the season's time left on it");
                Expect(app.Pass.Game.Claimable == 3, "three free rewards waiting");
            });

            yield return new Fixture(751, "bloompass-open", "The pass opened from its bubble on a new season, 0.35 s in: his scene with Bloom the cupid, his logo, 14 days left, the bar empty at 0/10 with tier 1's gold node, Free and Premium with the green \"Unlock · $9.99\", tier 1 being earned (its node gold and breathing), every premium card with the album's padlock", (p, data) =>
            {
                DesignApp app = Open(p, data, 0, 0.35f);
                Expect(app.Pass.Game.EndsUtcTicks > 0 && app.Pass.TimerText(app.LocalNow).StartsWith("13d", StringComparison.Ordinal), "the season started on the first open: " + app.Pass.TimerText(app.LocalNow));
                ExpectPage(app, p);
                BloomPassRegions r = BloomPassScreen.Regions(p, app);
                Expect(Math.Abs(r.Scroll) < 1f, "the first tier at the top");
                Expect(r.Line == null, "no line before the first tier is reached");
            });

            yield return new Fixture(752, "bloompass-mockup", "The mockup's state: 86 hearts (8 tiers reached, 6/10 toward tier 9), the free rewards of tiers 1 to 8 claimed: tier 7 at the top (×50 coins, the check), tier 8 (a Return, the check), the gold line, tier 9 being earned (its gold node with leaves, a Bloom Burst, the premium Return without limit for 15 minutes), tier 10 (the gift chest, the Heart Princess avatar); premium locked", (p, data) =>
            {
                DesignApp app = Open(p, data, 86, 1.2f, claimed: 8);
                BloomPassGame g = app.Pass.Game;
                Expect(g.Reached == 8 && g.InTier == 6 && g.Current == 9, "8 reached, 6/10 toward tier 9");
                BloomPassRegions r = ExpectPage(app, p);
                Expect(r.Free[6].Top >= r.View.Top - 1f && r.Free[6].Top < r.View.Top + (r.K * 40f), "tier 7 at the top, two rows over the one being earned");
                Expect(r.Line is float line && line > r.Free[7].Bottom && line < r.Free[8].Top, "the gold line between tiers 8 and 9");
                Expect(Shows(p, PlaytestText.F("bloompass.minutes", 15)), "the premium Return without limit for 15m");
                Expect(Shows(p, "9"), "the next tier's node on the bar");
            });

            yield return new Fixture(753, "bloompass-claim", "30 hearts, nothing claimed: tiers 1 to 3 reached, their free cards glowing with the green Claim; tier 2's Claim tapped 0.2 s ago: its Shuffle credited once (a second claim does nothing), the card popping and the check popping in", (p, data) =>
            {
                DesignApp app = Open(p, data, 30, 1.2f);
                BloomPassRegions r = BloomPassScreen.Regions(p, app);
                Expect(Shows(p, PlaytestText.T("bloompass.claim")), "Claim on the reached tiers' free cards");
                Expect(r.Free[1].Top >= r.View.Top && r.Free[1].Bottom <= r.View.Bottom, "tier 2 in view");
                int before = app.Meta.Save.Boosters.Get(BoosterKind.Shuffle);
                Tap(p, BloomPassLook.Card(r.Free[1], true).Claim);
                Run(app, p, 0.2f);
                Expect(app.Pass.Game.IsClaimed(2, BloomPassTrack.Free), "tier 2's free reward claimed");
                Expect(app.Meta.Save.Boosters.Get(BoosterKind.Shuffle) == before + 1, "its Shuffle credited: " + before + " → " + app.Meta.Save.Boosters.Get(BoosterKind.Shuffle));
                Expect(!app.Pass.Claim(2, BloomPassTrack.Free, app.Now) && app.Meta.Save.Boosters.Get(BoosterKind.Shuffle) == before + 1, "a second claim pays nothing");
                Expect(app.Meta.Events.Credited(app.Pass.Game.RewardKey(app.Meta.Save.LocalPlayerId, 2, BloomPassTrack.Free)), "credited under its key in the ledger");
                Expect(!app.Pass.Claim(2, BloomPassTrack.Premium, app.Now), "a premium reward waits for the purchase");
                Expect(app.Pass.Game.Claimable == 2, "two free rewards still waiting");
            });

            yield return new Fixture(754, "bloompass-buy", "The green $9.99 tapped with 30 hearts: no purchase confirmation (the owner's word of 2026-12-20: Google Play's own dialog will confirm it), premium unlocked at once, \"Unlocked\" with the check over the premium row, the padlocks springing open 0.25 s in", (p, data) =>
            {
                DesignApp app = Open(p, data, 30, 1.2f);
                BloomPassRegions r = BloomPassScreen.Regions(p, app);
                Tap(p, r.Unlock);
                Run(app, p, 0.05f);
                Expect(!app.IsOpen(Overlay.Purchase), "no purchase confirmation of the game's");
                Expect(app.Pass.Game.Premium, "the premium pass unlocked by the tap");
                Run(app, p, Math.Max(0f, (BloomPassLook.UnlockSeconds * 0.4f) - (app.Now - app.Pass.UnlockAt)));
                Expect(p.Slots.Contains("ui.album.padlock"), "the padlocks springing open");
                Expect(Shows(p, PlaytestText.T("bloompass.unlocked")), "Unlocked over the premium row");
            });

            yield return new Fixture(755, "bloompass-unlocked", "Premium unlocked a second ago with 30 hearts: the padlocks gone, the three reached tiers' free and premium cards glowing with Claim; tier 2's premium claimed (its two Returns credited)", (p, data) =>
            {
                DesignApp app = Open(p, data, 30, 1.2f);
                BloomPassRegions r = BloomPassScreen.Regions(p, app);
                Tap(p, r.Unlock);
                Run(app, p, 1f);
                Expect(app.Pass.Game.Premium && app.Pass.Game.Claimable == 6, "the three reached tiers' free and premium rewards waiting");
                ExpectPage(app, p);
                int before = app.Meta.Save.Boosters.Get(BoosterKind.Return);
                Expect(app.Pass.Claim(2, BloomPassTrack.Premium, app.Now) && app.Meta.Save.Boosters.Get(BoosterKind.Return) == before + 2, "tier 2's two Returns credited");
                Run(app, p, 0.2f);
            });

            yield return new Fixture(756, "bloompass-end", "The pass complete (200 hearts, premium bought, every free reward claimed) scrolled to its end: tier 20 on the gold line's far side gone, the gift chest claimed, the Heart King avatar's Claim tapped (the avatar owned and shown)", (p, data) =>
            {
                DesignApp app = Open(p, data, 200, 0.6f, claimed: 20, premium: true);
                BloomPassGame g = app.Pass.Game;
                Expect(g.Complete && g.InTier == BloomPassPlan.PointsPerTier, "every tier reached, the bar full");
                BloomPassRegions r = BloomPassScreen.Regions(p, app);
                Expect(r.Line == null, "no line once all are reached");
                Expect(r.Free[19].Bottom <= r.View.Bottom + 1f, "the last tier in view on opening");
                string avatar = BloomPassPlan.Tiers[19].Premium.Avatar!;
                Tap(p, BloomPassLook.Card(r.Premium[19].Scale(BloomPassLook.Breath(app.Now), BloomPassLook.Breath(app.Now)), false).Claim);
                Run(app, p, 0.2f);
                Expect(g.IsClaimed(20, BloomPassTrack.Premium), "tier 20's premium reward claimed");
                Expect(app.Meta.Save.Cosmetics.Owned.Contains(avatar), "the Heart King avatar owned");
                ExpectPage(app, p);
            });

            yield return new Fixture(757, "bloompass-explainer", "The pass' (i) with 86 hearts: the explainer over the page, the bar lit (win levels to earn hearts), the tier being earned's free card lit, the green $9.99 lit (unlock Premium for a second reward on every tier), Tap to continue", (p, data) =>
            {
                DesignApp app = Open(p, data, 86, 1.2f, claimed: 8);
                BloomPassRegions r = BloomPassScreen.Regions(p, app);
                Tap(p, r.Info);
                Run(app, p, 3.2f);
                Expect(app.IsOpen(Overlay.Explainer), "the (i) opens the explainer");
                Expect(app.OpenExplainerClock is { } clock && clock.Items == 3, "three items: the bar, the free card and the price");
                Expect(p.Texts.Any(t => t.Text.Contains("hearts", StringComparison.Ordinal)), "the bar's caption");
                Expect(Shows(p, PlaytestText.T("explainer.tap")), "Tap to continue");
            });
        }
    }
}
