using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The popup of Home's progress bar (the owner's mockup "Bloom Rewards" of 2026-12-19; frames 730–735): a tap on the bar
    /// opens it over Home with the milestones' rewards from the oldest at the bottom; a player at Level 30, one at Level 4 with
    /// nothing granted yet, one at Level 161 with two granted under the next, the fill climbing as it opens, the rows scrolled
    /// to the top, and its explainer.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> BloomRewards(ContentSet content)
        {
            ReferenceHomeRegions Regions(SkiaPainter p) => ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));

            // A player who has won up to <highest>, on Home with the popup opened by a tap on the bar, <settle> seconds in.
            DesignApp Open(SkiaPainter p, string data, int highest, float settle)
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, highest);
                CloseAll(app);
                RunTo(app, p, 1.5f);
                Tap(p, HomeBubbles.Bar(Regions(p)));
                Run(app, p, settle);
                Expect(app.IsOpen(Overlay.BloomRewards), "a tap on Home's bar opens its rewards");
                return app;
            }

            // The popup's parts, and each whole row in view: its level on its node, a granted one's check, the next one's and
            // later ones' rewards (coins "+N"), a padlock ahead, no divider.
            BloomRewardsRegions ExpectPopup(DesignApp app, SkiaPainter p, int highest)
            {
                p.Slots.Clear();
                Run(app, p, 0.05f);
                Expect(Shows(p, PlaytestText.T("bloomrewards.title")), "the title on the wooden sign");
                Expect(p.Slots.Contains("ui.bloomrewards") && p.Slots.Contains("ui.bloomrewards.card") && p.Slots.Contains("ui.bloomrewards.well"), "the card and the well");
                Expect(p.Slots.Contains("ui.bloomrewards.row") && p.Slots.Contains("ui.bloomrewards.node") && p.Slots.Contains("ui.bloomrewards.track"), "the rows, the nodes and the track");
                Expect(p.Slots.Contains("ui.info.round"), "the game's blue (i)");
                Expect(p.Slots.Contains("ui.close.round") || p.Slots.Contains("ui.close"), "the game's red round close");
                (int done, int span) = BloomRewardsCard.Span(app);
                Expect(Shows(p, done + "/" + span), "Home's count on the bar: " + done + "/" + span);
                int left = span - done;
                Expect(Shows(p, left == 1 ? PlaytestText.T("bloomrewards.togo_one") : PlaytestText.F("bloomrewards.togo", left)), "the wins to go on the pill");

                IReadOnlyList<BloomStep> steps = BloomRewardsCard.Steps(app);
                int current = BloomRewardsLook.CurrentIndex(steps);
                Expect(current < steps.Count && steps[current].Level > highest && (current == 0 || steps[current - 1].Level <= highest), "the next milestone after the player's level");
                BloomRewardsRegions r = BloomRewardsCard.Regions(p, app, steps.Count, current);
                bool later = false, claimed = false;
                int shown = 0;
                for (int i = 0; i < steps.Count; i++)
                {
                    if (r.Rows[i].Top < r.View.Top || r.Rows[i].Bottom > r.View.Bottom)
                    {
                        continue;
                    }

                    shown++;
                    Expect(Shows(p, NumberText.Group(steps[i].Level)), "milestone " + steps[i].Level + " on its node");
                    claimed |= steps[i].State == BloomRowState.Claimed;
                    later |= steps[i].State == BloomRowState.Later;
                    if (steps[i].Grant is { } grant)
                    {
                        Expect(grant.Petals <= 0 || Shows(p, PlaytestText.F("bloompass.plus", NumberText.Group(grant.Petals))), "milestone " + steps[i].Level + "'s coins +" + grant.Petals);
                    }
                }

                Expect(shown >= 3, "at least three whole rows in view (" + shown + ")");
                Expect(!claimed || p.Slots.Contains("ui.check.round") || p.Slots.Contains("ui.badge.ball/green"), "the check on a granted milestone");
                Expect(p.Slots.Contains("ui.album.padlock"), "the padlock on the next milestone and the ones ahead (" + later + ")");
                Expect(!p.Slots.Contains("ui.bloompass.divider") && !p.Slots.Contains("ui.bloompass.fx"), "no divider and no sparkles: the pass' alone");
                return r;
            }

            yield return new Fixture(730, "bloomrewards", "Home at Level 30, its progress bar tapped (the popup closed by its red close and opened again): Bloom Rewards, the game's wooden sign with the blue (i) and the red close, Home's bar at 4/25, \"21 wins to go\", Level 25 granted at the bottom (light green, only the check in its middle), Level 50 next (its coins and the Daisy Frame), it and the ones further on with padlocks, the track filled 4 wins of 25 of the way to it, all on cream cards", (p, data) =>
            {
                DesignApp app = Open(p, data, 29, 0.4f);
                BloomRewardsRegions r = BloomRewardsCard.Regions(p, app, BloomRewardsCard.Steps(app).Count, 1);
                Tap(p, Box.FromCenter(r.Close.CenterX, r.Close.CenterY, r.Close.Width * 0.5f, r.Close.Height * 0.5f));
                Run(app, p, 0.3f);
                Expect(!app.IsOpen(Overlay.BloomRewards) && app.Screen == Screen.Home, "the red close shuts it, Home stays");
                Run(app, p, 0.5f);
                Tap(p, HomeBubbles.Bar(Regions(p)));
                Run(app, p, 1.4f);
                Expect(app.IsOpen(Overlay.BloomRewards), "the bar opens it again");
                ExpectPopup(app, p, 29);
            });

            yield return new Fixture(731, "bloomrewards-fresh", "Bloom Rewards at Level 4: nothing granted yet, Level 25 the next one at the bottom of the well, \"22 wins to go\"", (p, data) =>
            {
                DesignApp app = Open(p, data, 3, 1.4f);
                BloomRewardsRegions r = ExpectPopup(app, p, 3);
                Expect(BloomRewardsCard.Steps(app)[0].State == BloomRowState.Current, "the first row the next milestone");
                (int done, int span) = BloomRewardsCard.Span(app);
                Expect(BloomRewardsLook.Fill(r, 0, done / (float)span, 2f) is Box fill && fill.Top > r.Nodes[0].CenterY, "the fill three wins of the way to the first milestone");
            });

            yield return new Fixture(732, "bloomrewards-deep", "Bloom Rewards at Level 161: Levels 125 and 150 granted at the bottom, 175 next, 200 further on with all its rewards (its coins, a charge of every booster, the item)", (p, data) =>
            {
                DesignApp app = Open(p, data, 160, 1.4f);
                BloomRewardsRegions r = ExpectPopup(app, p, 160);
                IReadOnlyList<BloomStep> steps = BloomRewardsCard.Steps(app);
                Expect(steps.Count(s => s.State == BloomRowState.Claimed) == BloomRewardsLook.ClaimedShown, "two granted milestones kept under the next");
                int current = BloomRewardsLook.CurrentIndex(steps);
                Expect(steps[current].Level == 175, "Level 175 the next");
                for (int i = 0; i <= current; i++)
                {
                    Expect(r.Rows[i].Top >= r.View.Top && r.Rows[i].Bottom <= r.View.Bottom, "row " + i + " in view, the granted ones under the next");
                }

                Expect(steps.Where(s => s.Grant != null).All(s => BloomRewardsCard.Rewards(p, s.Grant!).Count == 1), "coins only on every card (the owner, 2026-12-27)");
            });

            yield return new Fixture(733, "bloomrewards-opening", "Bloom Rewards opening at Level 161: the card popping in, the bar's and the track's fills on their way up, a granted node popping as the fill passes", (p, data) =>
            {
                DesignApp app = Open(p, data, 160, BloomRewardsLook.ClimbSeconds * 0.45f);
                Expect(p.Slots.Contains("ui.bloomrewards.track"), "the track");
                IReadOnlyList<BloomStep> steps = BloomRewardsCard.Steps(app);
                int current = BloomRewardsLook.CurrentIndex(steps);
                BloomRewardsRegions r = BloomRewardsCard.Regions(p, app, steps.Count, current);
                Expect(BloomRewardsLook.Fill(r, current, 0.4f, BloomRewardsLook.ClimbSeconds * 0.45f) is Box fill && fill.Top > r.Rows[current].Bottom, "the fill on its way up");
            });

            yield return new Fixture(734, "bloomrewards-scrolled", "Bloom Rewards at Level 161 dragged down: the rows scrolled to the top, Level 350 the last one shown with its padlock", (p, data) =>
            {
                DesignApp app = Open(p, data, 160, 1.4f);
                IReadOnlyList<BloomStep> steps = BloomRewardsCard.Steps(app);
                int current = BloomRewardsLook.CurrentIndex(steps);
                BloomRewardsRegions r = BloomRewardsCard.Regions(p, app, steps.Count, current);
                Expect(r.MaxScroll > 0f, "the rows scroll");
                for (int k = 0; k < 3; k++)
                {
                    Drag(p, r.View.CenterX, r.View.Top + (r.View.Height * 0.2f), r.View.CenterX, r.View.Bottom - (r.View.Height * 0.1f));
                    Run(app, p, 0.2f);
                }

                Run(app, p, 0.4f);
                Expect(app.BloomRewardsScroll is float scroll && Math.Abs(scroll - r.MaxScroll) < 1f, "scrolled to the top (" + app.BloomRewardsScroll + " of " + r.MaxScroll + ")");
                BloomRewardsRegions top = BloomRewardsCard.Regions(p, app, steps.Count, current);
                int last = steps.Count - 1;
                Expect(top.Rows[last].Top >= top.View.Top - 1f, "the last row in view");
                Expect(Shows(p, NumberText.Group(steps[last].Level)), "Level " + steps[last].Level + " on the last node");
                Expect(p.Slots.Contains("ui.album.padlock"), "its padlock");
            });

            yield return new Fixture(735, "bloomrewards-explainer", "Bloom Rewards' (i) at Level 161: the explainer over the popup, the bar lit (win levels to fill the bar), then the next milestone's card lit (reach the level for its rewards), Tap to continue", (p, data) =>
            {
                DesignApp app = Open(p, data, 160, 1.4f);
                IReadOnlyList<BloomStep> steps = BloomRewardsCard.Steps(app);
                BloomRewardsRegions r = BloomRewardsCard.Regions(p, app, steps.Count, BloomRewardsLook.CurrentIndex(steps));
                Tap(p, r.Info);
                Run(app, p, 2.6f);
                Expect(app.IsOpen(Overlay.Explainer), "the (i) opens the explainer");
                Expect(app.OpenExplainerClock is { } clock && clock.Items == 2, "two items: the bar and the next card");
                Expect(p.Texts.Any(t => t.Text.Contains("fill the bar", StringComparison.Ordinal)), "the bar's caption");
                Expect(p.Texts.Any(t => t.Text.Contains("rewards", StringComparison.Ordinal)), "the next card's caption");
                Expect(Shows(p, PlaytestText.T("explainer.tap")), "Tap to continue");
            });

            yield return new Fixture(736, "bloomrewards-card-tip", "Bloom Rewards at Level 161, its cards tapped (the owner's word of 2026-12-25): a granted milestone's says that its rewards were claimed, then the next one's what wins it, on the tooltip over the card", (p, data) =>
            {
                DesignApp app = Open(p, data, 160, 1.4f);
                IReadOnlyList<BloomStep> steps = BloomRewardsCard.Steps(app);
                int current = BloomRewardsLook.CurrentIndex(steps);
                BloomRewardsRegions r = BloomRewardsCard.Regions(p, app, steps.Count, current);
                Tap(p, r.Rows[current - 1]);
                Run(app, p, 0.4f);
                Expect(Shows(p, PlaytestText.T("rewardtip.claimed")) && p.Slots.Contains("ui.reward.tip"), "a granted milestone's card says so");
                Tap(p, r.Rows[current]);
                Run(app, p, 0.4f);
                string key = BloomRewardsCard.Rewards(p, steps[current].Grant!).Count > 1 ? "rewardtip.level_many" : "rewardtip.level";
                Expect(PlaytestText.F(key, NumberText.Group(steps[current].Level)).Split('|').All(line => Shows(p, line)), "the next milestone's card says what wins it");
                Expect(app.IsOpen(Overlay.BloomRewards), "the popup stays");
            });
        }
    }
}
