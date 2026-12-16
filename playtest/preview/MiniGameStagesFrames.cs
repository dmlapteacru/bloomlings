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
    /// The mini-games' stages popup (the owner's word of 2026-12-16; frames 530–536): a tap on a game's progress bar opens it
    /// over the page, with every stage from the first at the bottom to the chest at the top; the garden two stages in, the
    /// green climbing on opening, the nectar fresh, the drip with its points a stage, Slingshot+'s, every stage done, and the
    /// list scrolled up to the chest and back.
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

            // The popup's regions as drawn now: the view following the green, or where the player scrolled it.
            MiniGameStagesRegions Drawn(DesignApp app, SkiaPainter p, int reached)
            {
                Box body = ScreenLayout.Card(p.Width, p.Height, p.Insets, MiniGameStagesLook.ContentUnits(p.Width, p.Height, p.Insets)).Body;
                MiniGameStagesRegions unscrolled = MiniGameStagesLook.Layout(body, p.U(1f), 6);
                float scroll = app.StagesScroll ?? MiniGameStagesLook.Focus(unscrolled, MiniGameStagesLook.FillTo(reached, 6));
                return MiniGameStagesLook.Layout(body, p.U(1f), 6, scroll);
            }

            // The popup's parts, the game's title on its sign, and each card in the view: a claimed stage's check instead of its
            // reward, the others' reward with its amount (a padlock ahead), its number on its node; the current stage in view.
            void ExpectStages(DesignApp app, SkiaPainter p, string titleKey, int reached)
            {
                p.Slots.Clear();
                Run(app, p, 0.05f);
                MiniGameStagesView view = MiniGameStagesCard.View(app, app.StagesGame, app.Now);
                Expect(view.Reached == reached, "the popup counts " + reached + " stages done (" + view.Reached + ")");
                Expect(Shows(p, PlaytestText.T(titleKey)), "the game's title on the popup's sign");
                Expect(p.Slots.Contains("ui.minigame.stages") && p.Slots.Contains("ui.minigame.stages.row") && p.Slots.Contains("ui.minigame.stages.node"), "the popup, its cards and its nodes");
                Expect(p.Slots.Contains("ui.offer.timer"), "the time left on its pill");
                MiniGameStagesRegions r = Drawn(app, p, reached);
                Expect(r.MaxScroll > 0f, "the stages scroll");
                Expect(r.Rows[0].Height * 3.8f < r.View.Height && r.Rows[0].Height * 5f > r.View.Height, "about four cards a screen");
                CardRegions popup = ScreenLayout.Card(p.Width, p.Height, p.Insets, MiniGameStagesLook.ContentUnits(p.Width, p.Height, p.Insets));
                Expect(Math.Abs(popup.Card.Height - (p.Height * MiniGameStagesLook.ScreenShare)) < 2f, "the popup three quarters of the screen (" + popup.Card.Height / p.Height + ")");
                int current = MiniGameStagesLook.FillTo(reached, 6);
                Expect(r.Rows[current].Top >= r.View.Top && r.Rows[current].Bottom <= r.View.Bottom, "the current stage in view");
                int shown = 0;
                bool done = false, later = false;
                for (int i = 0; i < 6; i++)
                {
                    if (r.Rows[i].Top < r.View.Top || r.Rows[i].Bottom > r.View.Bottom)
                    {
                        continue;
                    }

                    shown++;
                    SlingshotCheckpoint checkpoint = view.Checkpoints.All[i];
                    Expect(Shows(p, (i + 1).ToString(System.Globalization.CultureInfo.InvariantCulture)), "stage " + (i + 1) + "'s number on its node");
                    StageRowState state = MiniGameStagesLook.State(i, reached);
                    done |= state == StageRowState.Done;
                    later |= state == StageRowState.Later;
                    if (state != StageRowState.Done)
                    {
                        string amount = MiniGameStagesCard.AmountText(checkpoint.Reward);
                        Expect(Shows(p, amount), "stage " + (i + 1) + "'s reward: " + amount);
                    }

                    if (i == 5 && state != StageRowState.Done)
                    {
                        Expect(p.Slots.Contains("ui.minigame.chest"), "the chest on the final prize's card");
                    }
                }

                Expect(shown >= 3, "at least three whole cards in view (" + shown + ")");
                Expect(!later || p.Slots.Contains("ui.album.padlock"), "the album's padlock on the stages ahead");
                Expect(!done || p.Slots.Contains("ui.check.round") || p.Slots.Contains("ui.badge.ball/green"), "the check instead of the reward on the stages claimed");
            }

            // The popup's close (over its card's top-right corner) shuts it and leaves the page.
            void Close(DesignApp app, SkiaPainter p, Overlay page)
            {
                CardRegions card = ScreenLayout.Card(p.Width, p.Height, p.Insets, MiniGameStagesLook.ContentUnits(p.Width, p.Height, p.Insets));
                float shift = card.Close.Width * 0.3f;
                Tap(p, Box.FromCenter(card.Close.CenterX + shift, card.Close.CenterY - shift, card.Close.Width * 0.5f, card.Close.Height * 0.5f));
                Run(app, p, 0.3f);
                Expect(!app.IsOpen(Overlay.MiniGameStages) && app.IsOpen(page), "the close shuts the popup and leaves the page");
            }

            yield return new Fixture(530, "stages-garden", "Sprig's Garden two gardens in, its bar tapped: the stages popup with the time left, scrolled to the third stage, the first two claimed (the check instead of the reward), the third the current one in green breathing in a glow, the rest with padlocks", (p, data) =>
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
                MiniGameStagesRegions r = MiniGameStagesLook.Layout(ScreenLayout.Card(p.Width, p.Height, p.Insets, MiniGameStagesLook.ContentUnits(p.Width, p.Height, p.Insets)).Body, p.U(1f), 6);
                Expect(MiniGameStagesLook.Fill(r, 0, 2f) == null, "no green while nothing is done");
            });

            yield return new Fixture(533, "stages-droplet", "Droplet Drop two milestones in, its bar tapped: each stage's reward, no points", (p, data) =>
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
                    Expect(!p.Texts.Any(t => t.Text.Contains(NumberText.Group(points) + " ", StringComparison.Ordinal)), "no points in the popup (" + points + ")");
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

            yield return new Fixture(535, "stages-all-done", "Every garden done: the view up at the chest, every stage claimed with the check, the green up to the top, no padlock", (p, data) =>
            {
                DesignApp app = Open(p, data, "minigame:garden", Overlay.MiniGameGarden);
                Gardens(app, p, 6);
                Expect(SprigGardenScreen.Reached(app.Garden) == 6, "every garden done");
                app.OpenStages(MiniGameKind.Garden);
                Run(app, p, 1.5f);
                ExpectStages(app, p, "minigame.garden.title", 6);
                Expect(!p.Slots.Contains("ui.album.padlock"), "no padlock once every stage is done");
                MiniGameStagesRegions r = Drawn(app, p, 6);
                Expect(r.Rows[5].Top >= r.View.Top && r.Rows[5].Bottom <= r.View.Bottom, "scrolled up to the chest's card");
            });

            yield return new Fixture(536, "stages-scroll", "The garden's stages two gardens in, dragged: a finger moving down shows the stages above up to the chest, moving up brings back the first stage", (p, data) =>
            {
                DesignApp app = Open(p, data, "minigame:garden", Overlay.MiniGameGarden);
                Gardens(app, p, 2);
                app.OpenStages(MiniGameKind.Garden);
                Run(app, p, 1.5f);
                Expect(app.StagesScroll == null, "the view follows the green until it is dragged");
                MiniGameStagesRegions r = Drawn(app, p, 2);
                float x = r.Rows[2].CenterX, y = r.View.Top + (r.View.Height * 0.3f);
                p.TouchDown(x, y); p.Now += 0.05f;
                p.TouchMove(x, y + (r.View.Height * 0.3f)); p.Now += 0.05f;
                p.TouchMove(x, y + (r.View.Height * 0.6f)); p.Now += 0.05f;
                p.TouchUp(x, y + (r.View.Height * 0.6f));
                Run(app, p, 1.2f);
                Expect(app.StagesScroll is float up && up >= r.MaxScroll - 0.5f, "dragged up to the top (" + app.StagesScroll + " of " + r.MaxScroll + ")");
                Expect(app.IsOpen(Overlay.MiniGameStages), "a drag never closes the popup");
                ExpectStages(app, p, "minigame.garden.title", 2);
                Expect(p.Slots.Contains("ui.minigame.chest"), "the chest in view at the top");

                y = r.View.Bottom - (r.View.Height * 0.2f);
                p.TouchDown(x, y); p.Now += 0.05f;
                p.TouchMove(x, y - (r.View.Height * 0.3f)); p.Now += 0.05f;
                p.TouchMove(x, y - (r.View.Height * 0.7f)); p.Now += 0.05f;
                p.TouchUp(x, y - (r.View.Height * 0.7f));
                Run(app, p, 1.2f);
                Expect(app.StagesScroll is float down && down <= 0.5f, "dragged back down to the first stage (" + app.StagesScroll + ")");
                ExpectStages(app, p, "minigame.garden.title", 2);
            });
        }
    }
}
