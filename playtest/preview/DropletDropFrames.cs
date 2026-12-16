using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Droplet Drop (the owner's mockup and pictures of 2026-12-16; frames 500–506): Home's drip bubble opening the page, the
    /// page waiting, drops in the air hopping down the leaves, no drop left, a milestone reached with its card, the page's
    /// explainer, and the bar further on with a pot pulsing.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> DropletDrop(ContentSet content)
        {
            DesignApp App(string data)
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
                CloseAll(app);
                return app;
            }

            ReferenceHomeRegions Regions(SkiaPainter p) => ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));

            DesignApp Open(SkiaPainter p, string data)
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Tap(p, HomeScreen.BubbleBox(Regions(p), app, "minigame:droplet"));
                Run(app, p, 0.3f);
                Expect(app.IsOpen(Overlay.MiniGameDroplet), "the drip's bubble opens Droplet Drop");
                return app;
            }

            yield return new Fixture(500, "droplet-home", "Home with Droplet Drop's bubble (the owner's drop over a pot) under the nectar's, opening the drip", (p, data) =>
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Expect(Shows(p, PlaytestText.T("minigame.droplet.bubble")), "the drip's bubble");
                Expect(HomeScreen.Bubbles(app, HomeScreen.Look(app)).Count(b => b.Key == "minigame:droplet") == 1, "one drip bubble");
                string picture = PainterBase.DecorPrefix + OwnerPictures.DropletBubble;
                Expect(p.DrawnSprites.Contains(picture) == p.HasSprite(picture), "the owner's drop over a pot when the build carries it");
                Tap(p, HomeScreen.BubbleBox(Regions(p), app, "minigame:droplet"));
                Run(app, p, 0.3f);
                Expect(app.IsOpen(Overlay.MiniGameDroplet), "the bubble opens the drip");
                Expect(app.Back() && app.Overlays.Count == 0, "back to Home");
                RunTo(app, p, 1.5f);
            });

            yield return new Fixture(501, "droplet-page", "Droplet Drop: the header (info, the owner's logo, close), the bar with each milestone's reward and the chest, the time left and 0 / 100, the branch with six drops, seven rows of leaves, the pots of 5 to 50 on the plank, two drops on the card", (p, data) =>
            {
                DesignApp app = Open(p, data);
                DropletDropRegions r = DropletDropScreen.Regions(p);
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(new[] { r.Info, r.Close, r.Logo, r.Bar, r.Timer, r.Points, r.Branch, r.Plank, r.Drops }.All(b => b.Within(safe)) && r.Pots.All(b => b.Within(safe)), "everything in the safe area");
                Expect(r.Info.Right < r.Logo.Left && r.Logo.Right < r.Close.Left, "info, the logo, close");
                Expect(r.Bar.Top >= r.Logo.Bottom - 1f && r.Timer.Top >= r.Bar.Bottom && r.Branch.Top >= r.Timer.Bottom && r.RowYs[0] > r.HangY && r.Pots[0].Top > r.RowYs[r.RowYs.Count - 1] && r.Drops.Top >= r.Plank.Bottom, "the rows in the mockup's order");
                foreach (string picture in new[] { DropletDropScreen.Logo, DropletDropScreen.Background, DropletDropScreen.Branch, DropletDropScreen.Drop, DropletDropScreen.Leaf, DropletDropScreen.Pot, DropletDropScreen.Plank })
                {
                    Expect(p.DrawnSprites.Contains(picture) == p.HasSprite(picture), "the owner's " + picture + " when the build carries it");
                }

                Expect(Shows(p, PlaytestText.F("minigame.droplet.points", 0, DropletBoard.Milestones[0])), "0 / 100");
                Expect(DropletBoard.PotPoints.All(v => Shows(p, PlaytestText.F("minigame.droplet.value", v))), "the pots' points");
                Expect(Shows(p, PlaytestText.F("minigame.droplet.count", DropletDropGame.StartDrops)), "the drops' count");
                Expect(Shows(p, SlingshotPhysicsScreen.CountText(app.Droplet.Checkpoints.All[0].Reward)), "the first checkpoint's count on its icon");
                Expect(app.Back() && app.Overlays.Count == 0, "the system back closes it");
            });

            yield return new Fixture(502, "droplet-falling", "Drops in the air: three let fall a moment apart from three lanes, hopping down the leaves, struck leaves wiggling, the first one sinking into its pot with its +N", (p, data) =>
            {
                DesignApp app = Open(p, data);
                DropletDropSession s = app.Droplet;
                DropletDropRegions r = DropletDropScreen.Regions(p);
                s.Game.AddDrops(8);
                Tap(p, r.StartHits[3]);
                Run(app, p, 0.7f);
                Tap(p, r.StartHits[1]);
                Run(app, p, 0.6f);
                Tap(p, r.StartHits[4]);
                Run(app, p, DropletDropLook.FallTotal - 1.3f + 0.15f);
                Expect(s.Game.Runs.Count == 3 && s.ShownPoints(app.Now) == s.Game.Runs[0].Points, "three drops let fall, the first one sunk");
                Expect(p.Slots.Contains("ui.minigame.droplet.leaf") && p.Slots.Contains("ui.minigame.droplet.drop"), "the leaves and the drops");
            });

            yield return new Fixture(503, "droplet-no-drops", "No drop left: a tap on a lane lets nothing fall, the drops' card shakes and the page says so; a tap on the card gets more (the prototype's test)", (p, data) =>
            {
                DesignApp app = Open(p, data);
                DropletDropSession s = app.Droplet;
                DropletDropRegions r = DropletDropScreen.Regions(p);
                Tap(p, r.StartHits[3]);
                Run(app, p, 0.2f);
                Tap(p, r.StartHits[2]);
                Run(app, p, DropletDropLook.FallTotal + 0.3f);
                Expect(s.Game.Drops == 0 && s.Game.Runs.Count == 2, "both drops fell");
                Tap(p, r.StartHits[3]);
                Run(app, p, 0.12f);
                Expect(s.Game.Runs.Count == 2 && s.EmptyAt >= 0f && Shows(p, PlaytestText.T("minigame.droplet.empty")), "no drop, nothing falls: the card shakes, the page says so");
                Tap(p, r.Drops);
                Run(app, p, 0.1f);
                Expect(s.Game.Drops == DropletDropGame.TestDrops, "a tap on the empty card gets more (the prototype's test)");
                Tap(p, r.Drops);
                Run(app, p, 0.1f);
                Expect(s.Game.Drops == DropletDropGame.TestDrops, "and only while none is left");
                while (s.Game.Drops > 0)
                {
                    s.Game.Drip(5);
                }

                s.Sync(app.Now);
                Run(app, p, 0.1f);
                Tap(p, r.StartHits[0]);
                Run(app, p, 0.15f);
            });

            yield return new Fixture(504, "droplet-reached", "A milestone reached: the drop that brought the points sunk, the bar's checkpoint reached, the card with its reward and Keep dropping; then the bar moves on", (p, data) =>
            {
                DesignApp app = Open(p, data);
                DropletDropSession s = app.Droplet;
                DropletDropRegions r = DropletDropScreen.Regions(p);
                s.Game.AddDrops(40);
                while (s.Game.Points < DropletBoard.Milestones[0])
                {
                    s.Game.Drip(3);
                }

                s.Sync(app.Now);
                Run(app, p, DropletDropLook.FallTotal + DropletDropLook.ReachedDelay + 0.5f);
                Expect(s.CardDue(app.Now) && Shows(p, PlaytestText.T("minigame.droplet.cleared")) && Shows(p, PlaytestText.T("minigame.droplet.next")), "the card and Keep dropping");
                Expect(Shows(p, SlingshotScreen.RewardText(DropletBoard.Rewards[0])), "its reward");
                Tap(p, p.Hits.Last(h => h.Box.Width > p.U(200f)).Box);
                Run(app, p, 0.3f);
                Expect(s.Acknowledged == 1 && !s.CardDue(app.Now), "Keep dropping: the bar moves on");
                Run(app, p, 1.2f);
                while (s.Game.Points < DropletBoard.Milestones[1])
                {
                    s.Game.Drip(3);
                }

                s.Sync(app.Now);
                Run(app, p, DropletDropLook.FallTotal + DropletDropLook.ReachedDelay + 0.5f);
                Expect(Shows(p, SlingshotScreen.RewardText(DropletBoard.Rewards[1])), "the second milestone's card over the page");
            });

            yield return new Fixture(505, "droplet-explainer", "Droplet Drop's explainer: the bar and the points lit with their caption, the branch with its drops, the pots with theirs, Tap to continue", (p, data) =>
            {
                DesignApp app = Open(p, data);
                DropletDropRegions r = DropletDropScreen.Regions(p);
                Tap(p, r.Info);
                Run(app, p, 3.2f);
                Expect(app.IsOpen(Overlay.Explainer), "the (i) opens the explainer");
                Expect(Shows(p, PlaytestText.T("explainer.tap")), "every item shown, Tap to continue");
            });

            yield return new Fixture(506, "droplet-further", "Further on: three milestones reached, the bar near the fourth, a drop sinking into the 50's gilded pot with +50, another hopping down", (p, data) =>
            {
                DesignApp app = Open(p, data);
                DropletDropSession s = app.Droplet;
                DropletDropRegions r = DropletDropScreen.Regions(p);
                s.Game.AddDrops(60);
                for (int k = 0; k < 3; k++)
                {
                    while (s.Game.Points < DropletBoard.Milestones[k])
                    {
                        s.Game.Drip(3);
                    }

                    s.Sync(app.Now);
                    Run(app, p, DropletDropLook.FallTotal + DropletDropLook.ReachedDelay + 0.3f);
                    Expect(s.CardDue(app.Now), "milestone " + (k + 1) + " reached");
                    s.Continue(app.Now);
                }

                Run(app, p, 1.2f);
                // Lets drops fall from the middle until one sinks into the 50, the frame catching its +50 and the next one hopping.
                int before = s.Game.Runs.Count;
                DropletRun? fifty = null;
                while (fifty == null && s.Game.Points < DropletBoard.Milestones[3] - 50)
                {
                    DropletRun run = s.Game.Drip(3)!;
                    s.Sync(app.Now);
                    Run(app, p, 0.4f);
                    fifty = run.Points == 50 ? run : null;
                }

                Run(app, p, DropletDropLook.FallTotal - 0.4f + 0.2f);
                Tap(p, r.StartHits[2]);
                Run(app, p, 0.9f);
                Expect(s.Acknowledged == 3 && s.Game.Runs.Count > before, "three milestones closed, drops falling on");
            });
        }
    }
}
