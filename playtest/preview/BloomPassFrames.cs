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

            // A player at Level 40 on Home with <hearts> in the pass (seen on the page before, so no opening plays) and the free
            // rewards of tiers up to <claimed> claimed.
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

                app.Pass.SeenAll();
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

            // The owner's word of 2026-12-21: 36 hearts seen on the page (tiers 1 to 3 reached and their free rewards claimed), then
            // three wins' 21 more on Home; the page opened from its bubble with the opening <at> seconds in (tier 4 from 6/10
            // bursting, tier 5 bursting, 7/10 toward tier 6, the rows scrolling two tiers down).
            DesignApp Opening(SkiaPainter p, string data, Func<BloomPassOpening, float> at)
            {
                DesignApp app = OnHome(p, data, 36, claimed: 3);
                app.Pass.AddHearts(21);
                Expect(app.Pass.Game.Unseen && app.Pass.Game.Seen == 36, "21 hearts not seen yet");
                Expect(File.ReadAllLines(Path.Combine(data, BloomPassSession.FileName)).Contains("seen=36"), "the seen hearts written with the state");
                Box bubble = HomeScreen.BubbleBox(Home(p), app, BloomPassScreen.BubbleKey);
                Tap(p, bubble);
                Expect(app.IsOpen(Overlay.BloomPass) && app.Pass.Opening is BloomPassOpening, "the page opens on its opening");
                BloomPassOpening o = app.Pass.Opening!;
                Expect((o.From, o.To, o.FromReached, o.ToReached) == (36, 57, 3, 5), "from 36 to 57 hearts, two tiers reached");
                float target = at(o);
                while (app.Now - app.Pass.OpeningAt < target - 1e-3f)
                {
                    Run(app, p, Math.Min(1f / 30f, target - (app.Now - app.Pass.OpeningAt)));
                }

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
                Expect(g.Premium ? !Shows(p, BloomPassPlan.PriceText) : Shows(p, BloomPassPlan.PriceText), "the price pill (just Premium once bought)");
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
                    Expect(free.Kind != BloomPassRewardKind.Coins || Shows(p, PlaytestText.F("bloompass.plus", NumberText.Group(free.Amount))), "tier " + tier + "'s free coins +" + free.Amount);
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
                Expect(ShowsBubble(p, "bubble-bloompass"), "his golden ticket on it");
                Expect(Shows(p, PlaytestText.T("bloompass.bubble")), "its label");
                Expect(Shows(p, app.Pass.TimerText(app.LocalNow)), "the season's time left on it");
                Expect(app.Pass.Game.Claimable == 3, "three free rewards waiting");
            });

            yield return new Fixture(751, "bloompass-open", "The pass opened from its bubble on a new season, 0.35 s in: his scene with Bloom the cupid, his logo, 14 days left, the bar empty at 0/10 with tier 1's gold node, Free and Premium with the green \"Unlock · $9.99\", tier 1 being earned (its node gold), every premium card with the album's padlock", (p, data) =>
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
                Expect(Shows(p, PlaytestText.T("bloompass.premium")) && !Shows(p, BloomPassPlan.PriceText), "just Premium over the premium row");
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
                Tap(p, BloomPassLook.Card(r.Premium[19], false).Claim);
                Run(app, p, 0.2f);
                Expect(g.IsClaimed(20, BloomPassTrack.Premium), "tier 20's premium reward claimed");
                Expect(app.Meta.Save.Cosmetics.Owned.Contains(avatar), "the Heart King avatar owned");
                ExpectPage(app, p);
            });

            yield return new Fixture(757, "bloompass-explainer", "The pass' (i) with 86 hearts, its rows scrolled halfway between two tiers: the owner's \"How to play?\" of 2026-12-28, nothing of it tied to the page: win levels, collect hearts, claim the tiers' rewards, unlock Premium for one more on every tier; ten hearts a tier in the note", (p, data) =>
            {
                DesignApp app = Open(p, data, 86, 1.2f, claimed: 8);
                app.PassScroll = BloomPassScreen.Regions(p, app).Scroll + (0.4f * BloomPassLook.RowPitch * BloomPassScreen.Regions(p, app).K);
                Run(app, p, 0.1f);
                ExpectHowTo(app, p, BloomPassScreen.Regions(p, app).Info, 4, "bloompass.howto.act");
            });

            yield return new Fixture(758, "bloompass-opening-burst", "The owner's word of 2026-12-21: 36 hearts seen (tiers 1 to 3 claimed), 21 more from three wins; the page opened from its bubble plays them in: the bar started on 6/10 toward tier 4, filled it to its end and burst 0.16 s ago (white hot along its edges, glints and stars thrown out of them), empty at 0/10 with its node popping to 5; the rows still as last seen (the divider under tier 3, the rows past it dimmed), no Claim", (p, data) =>
            {
                DesignApp app = Opening(p, data, o => o.Fills[0].End + 0.16f);
                BloomPassBarPose pose = app.Pass.Opening!.Bar(app.Now - app.Pass.OpeningAt);
                Expect(pose.Node == 5 && pose.Hearts == 0 && pose.BurstAge > 0f && pose.BurstAge < BloomPassLook.SparkleSeconds, "burst: empty, its node on tier 5");
                p.Slots.Clear();
                Run(app, p, 1f / 30f);
                Expect(p.Slots.Contains("ui.bloompass.fx"), "the burst's sparkles");
                Expect(Shows(p, "0/" + BloomPassPlan.PointsPerTier), "0/10 on the bar");
                Expect(!Shows(p, PlaytestText.T("bloompass.claim")), "no Claim until the divider moves");
                Expect(app.Pass.Game.Seen == 36, "not seen until the opening ends");
                BloomPassRegions r = BloomPassScreen.Regions(p, app);
                Expect(r.Line is float line && line > r.Free[2].Bottom && line < r.Free[3].Top, "the divider still under tier 3");
            });

            yield return new Fixture(759, "bloompass-opening-divider", "The same opening later: the bar burst twice and filled to 7/10 toward tier 6, the rows gone up two tiers through the boundary, the old divider gone, the gold coin with the padlock stamped on it on the track between tiers 5 and 6 and the gold line growing out of it both ways, the new Claims on tiers 4 and 5 popped in with the coin", (p, data) =>
            {
                DesignApp app = Opening(p, data, o => o.LineStart + (BloomPassOpening.LineSeconds * 0.3f));
                BloomPassOpening o = app.Pass.Opening!;
                float t = app.Now - app.Pass.OpeningAt;
                Expect(o.RowsReached(t) == 5 && o.LineGrowth(t) > 0.1f && o.LineGrowth(t) < 0.95f, "the line growing: " + o.LineGrowth(t));
                p.Slots.Clear();
                Run(app, p, 1f / 30f);
                Expect(p.Slots.Contains("ui.bloompass.divider"), "the divider");
                Expect(Shows(p, "7/" + BloomPassPlan.PointsPerTier) && Shows(p, PlaytestText.T("bloompass.claim")), "7/10 and the new Claims");
                BloomPassRegions r = BloomPassScreen.Regions(p, app);
                Expect(r.Line is float line && line > r.Free[4].Bottom && line < r.Free[5].Top, "the divider under tier 5");
                Expect(r.Scroll > r.K * 300f, "the rows scrolled down");
            });

            yield return new Fixture(847, "bloompass-opening-padlock", "The same opening after the bar (the owner's word and recording of 2026-12-28): the old line has run back into its coin, the coin turned over to its empty face, the owner's gold padlock at the top of its leap over it with its shackle sprung open and stars round it; the rows still as last seen, the light coming on over the boundary under tier 3", (p, data) =>
            {
                DesignApp app = Opening(p, data, o => o.TopAt + 0.05f);
                BloomPassOpening o = app.Pass.Opening!;
                float t = app.Now - app.Pass.OpeningAt;
                Expect(o.LineGrowth(t) < 0.01f && o.Padlock(t, 1000f) is { Open: > 0.6f } && o.Coin(t).Padlock == 0f && o.RowsReached(t) == 3, "no line, the coin empty, the padlock open over it");
                p.Slots.Clear();
                Run(app, p, 1f / 30f);
                Expect(p.Slots.Contains("ui.bloompass.divider") && p.Slots.Contains("ui.album.padlock"), "the coin and the padlock");
                Expect(!Shows(p, PlaytestText.T("bloompass.claim")), "no Claim yet");
            });

            yield return new Fixture(848, "bloompass-opening-rows", "The same opening half way up: the rows of tiers 4 and 5 going up out of the dark through the boundary's soft light, which keeps its place on the screen, no line on it; the first node it passed turned green", (p, data) =>
            {
                float at = 0f;
                DesignApp app = Opening(p, data, o => at = o.ScrollStart);
                BloomPassRegions r = BloomPassScreen.Regions(p, app);
                BloomPassOpening o = app.Pass.Opening!;
                float edge = BloomPassLook.EdgeY(r.Free, o.Edge(at));
                Run(app, p, (o.ScrollEnd - o.ScrollStart) / 2f);
                float t = app.Now - app.Pass.OpeningAt;
                r = BloomPassScreen.Regions(p, app);
                Expect(o.ScrollShare(t) > 0.3f && o.ScrollShare(t) < 0.8f, "on the way: " + o.ScrollShare(t));
                Expect(Math.Abs(BloomPassLook.EdgeY(r.Free, o.Edge(t)) - edge) < 1f, "the boundary keeps its place on the screen");
                Expect(o.RowsReached(t) == 4, "tier 4's node is past it");
            });

            yield return new Fixture(849, "bloompass-opening-coin", "The same opening as the rows are there: an empty gold coin popped up at the boundary under tier 5 and turning over, the new Claims popping in on tiers 4 and 5, no line yet", (p, data) =>
            {
                DesignApp app = Opening(p, data, o => o.CoinAt + 0.16f);
                BloomPassOpening o = app.Pass.Opening!;
                float t = app.Now - app.Pass.OpeningAt;
                Expect(o.Coin(t).Scale > 0.5f && o.Coin(t).Padlock == 0f && o.LineGrowth(t) == 0f && o.Padlock(t, 1000f) == null, "an empty coin, no line, the old padlock gone");
                p.Slots.Clear();
                Run(app, p, 1f / 30f);
                Expect(Shows(p, PlaytestText.T("bloompass.claim")), "the new Claims with it");
            });

            yield return new Fixture(800, "bloompass-opening-claim", "The opening done (the hearts written as seen, no line left in the state's file), then tier 4's free Claim tapped 0.25 s ago: its Return credited once, a copy of the Return leaping up out of the card with little stars, the check popping in big over its bottom right corner; the premium cards' big padlocks over their corners", (p, data) =>
            {
                DesignApp app = Opening(p, data, o => o.Total + 0.1f);
                Run(app, p, 0.1f);
                Expect(app.Pass.Opening == null && app.Pass.Game.Seen == 57, "seen once the opening played");
                Expect(!File.ReadAllLines(Path.Combine(data, BloomPassSession.FileName)).Any(l => l.StartsWith("seen=", StringComparison.Ordinal)), "everything seen: no line written");
                BloomPassRegions r = BloomPassScreen.Regions(p, app);
                Expect(r.Free[3].Top >= r.View.Top && r.Free[3].Bottom <= r.View.Bottom, "tier 4 in view");
                int before = app.Meta.Save.Boosters.Get(BoosterKind.Return);
                Tap(p, BloomPassLook.Card(r.Free[3], true).Claim);
                Expect(app.Pass.Game.IsClaimed(4, BloomPassTrack.Free) && app.Meta.Save.Boosters.Get(BoosterKind.Return) == before + 1, "its Return credited");
                p.Slots.Clear();
                Run(app, p, 0.25f);
                Expect(p.Slots.Contains("ui.bloompass.fx"), "the copy leaping up with its stars");
                Expect(p.Slots.Contains("ui.album.padlock") && p.Slots.Contains("ui.bloompass.divider"), "the padlocks and the divider");
            });

            yield return new Fixture(802, "bloompass-card-tip", "The mockup's state, tier 9's premium card tapped (the owner's word of 2026-12-25: the pass' cards as the reward popups'): \"Unlock Premium and reach tier 9 to win this reward!\" over it, its padlock swaying in front; before it a claimed card, the free card of the tier being earned, and the same card tapped twice", (p, data) =>
            {
                DesignApp app = Open(p, data, 86, 1.2f, claimed: 8);
                BloomPassRegions r = BloomPassScreen.Regions(p, app);
                bool Says(string words) => words.Split('|').All(line => Shows(p, line));
                float Node() => p.Texts.Last(t => t.Text == "9" && t.Box.CenterY > r.View.Top).Box.Width;
                float still = Node();
                Run(app, p, 0.4f);
                Expect(Math.Abs(Node() - still) < 0.01f, "the current tier's node no longer pulses");
                Tap(p, r.Free[7]);
                Run(app, p, 0.4f);
                Expect(Says(PlaytestText.T("rewardtip.claimed")) && p.Slots.Contains("ui.reward.tip"), "a claimed card says so");
                Tap(p, r.Free[8]);
                Run(app, p, 0.4f);
                Expect(Says(PlaytestText.F("rewardtip.tier", "9")) && !Says(PlaytestText.T("rewardtip.claimed")), "the tier being earned: reach it");
                Tap(p, r.Free[8]);
                Run(app, p, 0.3f);
                Expect(app.CardTip.Shown < 0, "tapped again it closes");
                Tap(p, r.Premium[8]);
                Run(app, p, 0.12f);
                Expect(Math.Abs(app.CardTip.Sway(BloomPassScreen.CardIndex(9, BloomPassTrack.Premium), app.Now)!.Value.Turn) > 7f, "its padlock sways");
                Expect(Says(PlaytestText.F("rewardtip.premium_tier", "9")), "what stands between the player and it");
                Expect(app.Pass.Game.Claimable == 0 && app.IsOpen(Overlay.BloomPass), "nothing claimed, nothing bought");
            });

            yield return new Fixture(803, "bloompass-gift-tip", "The same page, tier 10's gift chest tapped: what it holds on the tooltip clear of its card, the coins and a charge of every booster joined by \"+\"; before it a card pressed and a drag that lets its tooltip go", (p, data) =>
            {
                DesignApp app = Open(p, data, 86, 1.2f, claimed: 8);
                BloomPassRegions r = BloomPassScreen.Regions(p, app);
                string count = PlaytestText.F("bloompass.minutes", 15);
                float Wide() => p.Texts.Last(t => t.Text == count).Box.Width;
                float before = Wide();
                p.TouchDown(r.Premium[8].CenterX, r.Premium[8].CenterY);
                Run(app, p, 0.15f);
                Expect(Wide() / before > 0.92f && Wide() / before < 0.96f, "the card about 0.94 of itself under the finger (" + (Wide() / before) + ")");
                p.TouchUp(r.Premium[8].CenterX, r.Premium[8].CenterY);
                Run(app, p, 0.2f);
                Expect(app.CardTip.Shown == BloomPassScreen.CardIndex(9, BloomPassTrack.Premium), "its tooltip once the finger lifts");
                Drag(p, r.View.CenterX, r.View.Bottom - 40f, r.View.CenterX, r.View.Bottom - 240f);
                Run(app, p, 0.2f);
                Expect(app.CardTip.Shown < 0, "dragging the rows lets it go");
                r = BloomPassScreen.Regions(p, app);
                BloomPassReward gift = BloomPassPlan.Tiers[9].Free;
                Expect(gift.Kind == BloomPassRewardKind.Gift, "tier 10's free reward is a gift chest");
                Tap(p, r.Free[9]);
                Run(app, p, 0.4f);
                string coins = PlaytestText.F("bloompass.plus", NumberText.Group(gift.Amount));
                Expect(p.Texts.Any(t => t.Text == coins && !t.Box.Overlaps(r.Free[9])) && p.Texts.Count(t => t.Text == PlaytestText.F("offer.times", 1) && !t.Box.Overlaps(r.Free[9])) >= 4, "its coins and a charge of every booster");
            });

            yield return new Fixture(801, "bloompass-opening-skip", "The same opening tapped 0.5 s in, as the bar fills: the tap skips it to its end, the rows on tier 6 being earned with the divider under tier 5, 7/10 on the bar, the Claims of tiers 4 and 5 at once, the hearts written as seen; an older state's file without the seen line opens with no opening", (p, data) =>
            {
                DesignApp app = Opening(p, data, o => 0.5f);
                Expect(app.Pass.Playing(app.Now), "playing");
                BloomPassRegions r = BloomPassScreen.Regions(p, app);
                Tap(p, new Box(r.View.CenterX - 2f, r.View.Bottom - 40f, r.View.CenterX + 2f, r.View.Bottom - 36f));
                Expect(app.Pass.Opening == null && app.Pass.Game.Seen == 57, "skipped: everything seen");
                p.Slots.Clear();
                Run(app, p, 0.3f);
                Expect(Shows(p, "7/" + BloomPassPlan.PointsPerTier) && Shows(p, PlaytestText.T("bloompass.claim")), "the end state at once");
                r = BloomPassScreen.Regions(p, app);
                Expect(r.Line is float line && line > r.Free[4].Bottom && line < r.Free[5].Top, "the divider under tier 5");

                // An older file (no seen line): its first open plays nothing.
                BloomPassGame? old = BloomPassGame.Parse(new[] { "season=sweet-hearts.1", "ends=1", "points=57" });
                Expect(old != null && !old.Unseen, "an older file reads as everything seen");
            });
        }

        /// <summary>
        /// The Bloom Pass' opening filmed (<c>--pass-motion [two]</c>; the owner's word and recording of 2026-12-28): 83 hearts seen and eight tiers' free
        /// rewards claimed, 11 more from wins; the page opened from Home's bubble fills its bar to tier 9 and on to 4/10, the padlock springs off the
        /// divider, the rows go up one tier through the light and the new divider appears, then tier 9's free Claim is tapped. With <paramref name="two"/>
        /// 36 hearts and 21 more: two tiers at once.
        /// </summary>
        public static void PassMotionVideo(ContentSet content, string folder, bool two)
        {
            using var film = new Film(content, folder, two ? "pass-two" : "pass", wins: 39);
            DesignApp app = film.App;
            (int seen, int more, int claimed) = two ? (36, 21, 3) : (83, 11, 8);
            app.Pass.Ensure(app.LocalNow);
            app.Pass.AddHearts(seen);
            for (int tier = 1; tier <= claimed; tier++)
            {
                app.Pass.Claim(tier, BloomPassTrack.Free, -10f);
            }

            app.Pass.SeenAll();
            app.Pass.AddHearts(more);
            film.Skip(0.5f);
            film.Shoot(0.4f, "Home");
            SkiaPainter p = film.P;
            film.Tap(HomeScreen.BubbleBox(ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p)), app, BloomPassScreen.BubbleKey));
            film.Shoot(app.Pass.Opening!.Total + 0.9f, "the opening");
            film.Tap(ClaimOf(p, app, claimed + 1, BloomPassTrack.Free));
            film.Shoot(1.0f, "a claim");
        }
    }
}
