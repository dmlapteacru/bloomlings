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
    /// The mini-games' stages popup (the owner's word of 2026-12-16; frames 530–535): a tap on a game's progress bar opens it
    /// over the page, with every stage from the first at the bottom to the chest at the top; the garden two stages in, the
    /// green climbing on opening, the nectar fresh, the drip with its points a stage, Slingshot+'s, and every stage done.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> MiniGameStages(ContentSet content)
        {
            DesignApp App(string data)
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
                CloseAll(app);
                return app;
            }

            ReferenceHomeRegions Regions(SkiaPainter p) => ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));

            DesignApp Open(SkiaPainter p, string data, string bubble, Overlay page)
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Tap(p, HomeScreen.BubbleBox(Regions(p), app, bubble));
                Run(app, p, 0.3f);
                Expect(app.IsOpen(page), "the bubble " + bubble + " opens its page");
                return app;
            }

            // The garden moved on: <done> gardens dug out, the next one on (or the last one done).
            void Gardens(DesignApp app, SkiaPainter p, int done)
            {
                SprigGardenSession s = app.Garden;
                for (int i = 0; i < done; i++)
                {
                    s.Game.AddShovels(s.Game.Shapes.Sum(shape => shape.Cells.Count));
                    foreach (GardenShape shape in s.Game.Shapes)
                    {
                        foreach ((int x, int y) in shape.Cells)
                        {
                            s.Game.Dig(x, y);
                        }
                    }

                    if (i + 1 < s.Game.StageCount)
                    {
                        s.Next(app.Now);
                    }
                }

                Run(app, p, 1.4f);
            }

            // A tap on the page's bar opens its stages.
            void TapBar(DesignApp app, SkiaPainter p, Box bar, float settle)
            {
                Tap(p, bar);
                Run(app, p, settle);
                Expect(app.IsOpen(Overlay.MiniGameStages), "a tap on the bar opens the stages popup");
            }

            // The popup's parts and every stage's reward drawn, the game's title on its sign.
            void ExpectStages(DesignApp app, SkiaPainter p, string titleKey, int reached)
            {
                MiniGameStagesView view = MiniGameStagesCard.View(app, app.StagesGame, app.Now);
                Expect(view.Reached == reached, "the popup counts " + reached + " stages done (" + view.Reached + ")");
                Expect(Shows(p, PlaytestText.T(titleKey)), "the game's title on the popup's sign");
                Expect(p.Slots.Contains("ui.minigame.stages") && p.Slots.Contains("ui.minigame.stages.row") && p.Slots.Contains("ui.minigame.stages.node"), "the popup, its rows and its nodes");
                Expect(p.Slots.Contains("ui.offer.timer"), "the time left on its pill");
                foreach (SlingshotCheckpoint checkpoint in view.Checkpoints.All)
                {
                    string amount = MiniGameStagesCard.AmountText(checkpoint.Reward);
                    Expect(Shows(p, amount), "stage " + (checkpoint.Stage + 1) + "'s reward: " + amount);
                }

                for (int i = 1; i <= view.Checkpoints.Count; i++)
                {
                    Expect(Shows(p, i.ToString(System.Globalization.CultureInfo.InvariantCulture)), "stage " + i + "'s number on its node");
                }

                Expect(p.Slots.Contains("ui.minigame.chest"), "the chest on the final prize's row");
                Expect(reached >= view.Checkpoints.Count || p.Slots.Contains("ui.lock"), "the padlock on the stages ahead");
                Expect(reached == 0 || p.Slots.Contains("ui.check.round") || p.Slots.Contains("ui.badge.ball/green"), "the check on the stages done");
            }

            // The popup's close (over its card's top-right corner) shuts it and leaves the page.
            void Close(DesignApp app, SkiaPainter p, Overlay page)
            {
                CardRegions card = ScreenLayout.Card(p.Width, p.Height, p.Insets, MiniGameStagesLook.ContentUnits(6));
                float shift = card.Close.Width * 0.3f;
                Tap(p, Box.FromCenter(card.Close.CenterX + shift, card.Close.CenterY - shift, card.Close.Width * 0.5f, card.Close.Height * 0.5f));
                Run(app, p, 0.3f);
                Expect(!app.IsOpen(Overlay.MiniGameStages) && app.IsOpen(page), "the close shuts the popup and leaves the page");
            }

            yield return new Fixture(530, "stages-garden", "Sprig's Garden two gardens in, its bar tapped: the stages popup with the time left, the first two stages done (faded, checked), the third the current one in green breathing in a glow, the rest with padlocks and the chest at the top", (p, data) =>
            {
                DesignApp app = Open(p, data, "minigame:garden", Overlay.MiniGameGarden);
                Gardens(app, p, 2);
                SprigGardenGame game = app.Garden.Game;
                SprigGardenRegions r = SprigGardenLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f), game.Width, game.Height, game.FitColumns, game.FitRows);
                TapBar(app, p, r.Bar, 0.3f);
                Close(app, p, Overlay.MiniGameGarden);
                TapBar(app, p, r.Bar, 1.4f);
                Expect(app.StagesGame == MiniGameKind.Garden, "the garden's stages");
                ExpectStages(app, p, "minigame.garden.title", 2);
            });

            yield return new Fixture(531, "stages-opening", "The stages popup opening on the garden four gardens in: the green climbing the groove to the fifth stage, the nodes it passed popping", (p, data) =>
            {
                DesignApp app = Open(p, data, "minigame:garden", Overlay.MiniGameGarden);
                Gardens(app, p, 4);
                SprigGardenGame game = app.Garden.Game;
                SprigGardenRegions r = SprigGardenLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f), game.Width, game.Height, game.FitColumns, game.FitRows);
                TapBar(app, p, r.Bar, MiniGameStagesLook.FillDelay + (MiniGameStagesLook.FillSeconds * 0.3f));
                Expect(p.Slots.Contains("ui.minigame.stages.track"), "the track's groove");
                float share = MiniGameStagesLook.FillShare(MiniGameStagesLook.FillDelay + (MiniGameStagesLook.FillSeconds * 0.3f));
                Expect(share > 0.3f && share < 1f, "the green on its way up (" + share + ")");
            });

            yield return new Fixture(532, "stages-nectar", "Bloom's Nectar fresh, its bar tapped: nothing done yet, the first recipe the current stage, the green not started", (p, data) =>
            {
                DesignApp app = Open(p, data, "minigame:nectar", Overlay.MiniGameNectar);
                TapBar(app, p, BloomNectarScreen.Regions(p, app.Nectar.Game).Bar, 1.4f);
                ExpectStages(app, p, "minigame.nectar.title", 0);
                MiniGameStagesRegions r = MiniGameStagesLook.Layout(ScreenLayout.Card(p.Width, p.Height, p.Insets, MiniGameStagesLook.ContentUnits(6)).Body, p.U(1f), 6);
                Expect(MiniGameStagesLook.Fill(r, 0, 2f) == null, "no green while nothing is done");
            });

            yield return new Fixture(533, "stages-droplet", "Droplet Drop two milestones in, its bar tapped: each stage's reward with its points to reach on the right", (p, data) =>
            {
                DesignApp app = Open(p, data, "minigame:droplet", Overlay.MiniGameDroplet);
                DropletDropSession s = app.Droplet;
                for (int m = 0; m < 2; m++)
                {
                    s.Game.AddDrops(40);
                    while (s.Game.Points < DropletBoard.Milestones[m])
                    {
                        s.Game.Drip(3);
                    }

                    s.Sync(app.Now);
                    Run(app, p, DropletDropLook.CreditedAfter + DropletDropLook.ReachedDelay + 0.5f);
                    Expect(s.CardDue(app.Now), "milestone " + (m + 1) + "'s card");
                    Tap(p, p.Hits.Last(h => h.Box.Width > p.U(200f)).Box);
                    Run(app, p, 1.5f);
                }

                Expect(s.Acknowledged == 2, "two milestones reached");
                TapBar(app, p, DropletDropScreen.Regions(p).Bar, 1.4f);
                ExpectStages(app, p, "minigame.droplet.title", 2);
                foreach (int points in DropletBoard.Milestones)
                {
                    Expect(Shows(p, PlaytestText.F("minigame.stages.points", NumberText.Group(points))), "the points of the milestone " + points);
                }
            });

            yield return new Fixture(534, "stages-slingshot", "Twig's Slingshot+ on its first table, its bar tapped: the tables' rewards, the first the current one", (p, data) =>
            {
                DesignApp app = Open(p, data, "minigame:slingshot", Overlay.MiniGamePhysics);
                Run(app, p, 1f);
                SlingshotRegions r = SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));
                TapBar(app, p, r.Bar, 1.4f);
                Expect(app.StagesGame == MiniGameKind.Slingshot, "Slingshot+'s stages");
                ExpectStages(app, p, "minigame.slingshot_physics.title", 0);
            });

            yield return new Fixture(535, "stages-all-done", "Every garden done: all six stages checked, the green up to the chest, no padlock", (p, data) =>
            {
                DesignApp app = Open(p, data, "minigame:garden", Overlay.MiniGameGarden);
                Gardens(app, p, 6);
                Expect(SprigGardenScreen.Reached(app.Garden) == 6, "every garden done");
                app.OpenStages(MiniGameKind.Garden);
                Run(app, p, 0.3f);
                p.Slots.Clear();
                Run(app, p, 1.2f);
                ExpectStages(app, p, "minigame.garden.title", 6);
                Expect(!p.Slots.Contains("ui.lock"), "no padlock once every stage is done");
            });
        }
    }
}
