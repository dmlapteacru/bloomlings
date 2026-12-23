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
    /// The mini-games' stages popup (the owner's word of 2026-12-16; frames 530–538): a tap on a game's progress bar opens it
    /// over the page, with every stage from the first at the bottom to the chest at the top; the garden two stages in, the
    /// fill climbing on opening, the nectar fresh, the drip with its points a stage, Slingshot+'s, every stage done, and the
    /// list scrolled up to the chest and back; since his word of 2026-12-21 Butterfly Catch's three meadows and Flower Pop's three
    /// chests (537, 538); 546 and 539 a bar and its popup with other data, eight stages of one to five rewards (his word of 2026-12-23).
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

            // The popup's regions as drawn now: the view following the fill, or where the player scrolled it.
            BloomRewardsRegions Drawn(DesignApp app, SkiaPainter p, int reached) => MiniGameStagesCard.Regions(p, app, 6, reached, 10f);

            // The popup's parts, the game's title on its sign, and each card in the view: its reward with its amount, a claimed stage only the
            // check in its middle, a padlock ahead, its number on its node; no divider and no sparkles (the pass' alone, the owner's
            // word of 2026-12-22); the current stage in view.
            void ExpectStages(DesignApp app, SkiaPainter p, string titleKey, int reached)
            {
                p.Slots.Clear();
                Run(app, p, 0.05f);
                MiniGameStagesView view = MiniGameStagesCard.View(p, app, app.StagesGame, app.Now);
                Expect(view.Reached == reached, "the popup counts " + reached + " stages done (" + view.Reached + ")");
                Expect(Shows(p, PlaytestText.T(titleKey)), "the game's title on the popup's sign");
                Expect(p.Slots.Contains("ui.minigame.stages") && p.Slots.Contains("ui.bloomrewards.card") && p.Slots.Contains("ui.bloomrewards.well") && p.Slots.Contains("ui.minigame.stages.row") == (reached < 6) && p.Slots.Contains("ui.bloomrewards.node"), "the cream popup, its well, its cards and its nodes");
                Expect(p.Slots.Contains("ui.offer.timer"), "the time left on its cream pill");
                Expect(!p.Slots.Contains("ui.bloompass.divider") && !p.Slots.Contains("ui.bloompass.fx"), "no divider and no sparkles: the pass' alone");
                BloomRewardsRegions r = Drawn(app, p, reached);
                Expect(r.MaxScroll > 0f, "the stages scroll");
                Expect(r.Rows[0].Height * 3.3f < r.View.Height && r.Rows[0].Height * 7f > r.View.Height, "about four cards a screen (" + (r.View.Height / r.Rows[0].Height) + ")");
                Expect(Math.Abs(r.Card.Height - (p.Height * MiniGameStagesLook.ScreenShare)) < 2f, "the popup three quarters of the screen (" + (r.Card.Height / p.Height) + ")");
                int current = Math.Min(5, reached);
                Expect(app.StagesScroll != null || (r.Rows[current].Top >= r.View.Top && r.Rows[current].Bottom <= r.View.Bottom), "the current stage in view until the player drags");
                int shown = 0;
                bool done = false, later = false;
                for (int i = 0; i < 6; i++)
                {
                    if (r.Rows[i].Top < r.View.Top || r.Rows[i].Bottom > r.View.Bottom)
                    {
                        continue;
                    }

                    shown++;
                    Expect(Shows(p, (i + 1).ToString(System.Globalization.CultureInfo.InvariantCulture)), "stage " + (i + 1) + "'s number on its node");
                    BloomRowState state = MiniGameStagesLook.State(i, reached);
                    done |= state == BloomRowState.Claimed;
                    later |= state == BloomRowState.Later;
                    foreach (RewardCards.Item item in view.Rows[i].Rewards)
                    {
                        Expect(state == BloomRowState.Claimed || Shows(p, item.Count), "stage " + (i + 1) + "'s reward: " + item.Count);
                    }
                }

                Expect(shown >= 3, "at least three whole cards in view (" + shown + ")");
                Expect(!later || p.Slots.Contains("ui.album.padlock"), "the album's padlock on the stages ahead");
                Expect(!done || p.Slots.Contains("ui.check.round") || p.Slots.Contains("ui.badge.ball/green"), "the check on the stages claimed");
            }

            // The popup's close (over its card's top-right corner) shuts it and leaves the page.
            void Close(DesignApp app, SkiaPainter p, Overlay page)
            {
                BloomRewardsRegions r = Drawn(app, p, 0);
                Tap(p, r.Close.Scale(0.5f, 0.5f));
                Run(app, p, 0.3f);
                Expect(!app.IsOpen(Overlay.MiniGameStages) && app.IsOpen(page), "the close shuts the popup and leaves the page");
            }

            yield return new Fixture(530, "stages-garden", "Sprig's Garden two gardens in, its bar tapped: the cream stages popup with the time left on its pill and cream cards on the neutral sand well, scrolled to the third stage: the first two claimed (light green, only the check in the card's middle, no reward), the third breathing by its gold node, the rest with padlocks", (p, data) =>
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

            yield return new Fixture(531, "stages-opening", "The stages popup opening on the garden four gardens in: the lime fill climbing the track to the fifth stage, the nodes it passed popping", (p, data) =>
            {
                DesignApp app = Open(p, data, "minigame:garden", Overlay.MiniGameGarden);
                Gardens(app, p, 4);
                SprigGardenGame game = app.Garden.Game;
                SprigGardenRegions r = SprigGardenLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f), game.Width, game.Height, game.FitColumns, game.FitRows);
                TapBar(app, p, r.Bar, BloomRewardsLook.ClimbSeconds * 0.3f);
                Expect(p.Slots.Contains("ui.bloomrewards.track"), "the track");
                float share = BloomRewardsLook.ClimbShare(BloomRewardsLook.ClimbSeconds * 0.3f);
                Expect(share > 0.3f && share < 1f, "the fill on its way up (" + share + ")");
            });

            yield return new Fixture(532, "stages-nectar", "Bloom's Nectar fresh, its bar tapped: nothing done yet, every card cream, the first recipe the current one", (p, data) =>
            {
                DesignApp app = Open(p, data, "minigame:nectar", Overlay.MiniGameNectar);
                TapBar(app, p, BloomNectarScreen.Regions(p, app.Nectar.Game).Bar, 1.4f);
                ExpectStages(app, p, "minigame.nectar.title", 0);
                Expect(BloomRewardsLook.Fill(Drawn(app, p, 0), 0, 2f) == null, "no fill while nothing is done");
            });

            yield return new Fixture(533, "stages-droplet", "Droplet Drop two milestones in, its bar tapped: the same cream cards on the sand well, each stage's reward, no points", (p, data) =>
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

            yield return new Fixture(535, "stages-all-done", "Every garden done: the view up at the chest, every stage claimed, its light green card the check alone, the fill up to the top, no padlock", (p, data) =>
            {
                DesignApp app = Open(p, data, "minigame:garden", Overlay.MiniGameGarden);
                Gardens(app, p, 6);
                Expect(SprigGardenScreen.Reached(app.Garden) == 6, "every garden done");
                app.OpenStages(MiniGameKind.Garden);
                Run(app, p, 1.5f);
                ExpectStages(app, p, "minigame.garden.title", 6);
                Expect(!p.Slots.Contains("ui.album.padlock"), "no padlock once every stage is done");
                BloomRewardsRegions r = Drawn(app, p, 6);
                Expect(r.Rows[5].Top >= r.View.Top && r.Rows[5].Bottom <= r.View.Bottom, "scrolled up to the chest's card");
            });

            yield return new Fixture(536, "stages-scroll", "The garden's stages two gardens in, dragged: a finger moving down shows the stages above up to the chest, moving up brings back the first stage", (p, data) =>
            {
                DesignApp app = Open(p, data, "minigame:garden", Overlay.MiniGameGarden);
                Gardens(app, p, 2);
                app.OpenStages(MiniGameKind.Garden);
                Run(app, p, 1.5f);
                Expect(app.StagesScroll == null, "the view follows the fill until it is dragged");
                BloomRewardsRegions r = Drawn(app, p, 2);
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

            // Butterfly Catch's and Flower Pop's popup: three rows without scrolling, "Stage n/y" on the pill, a claimed card without its reward.
            void ExpectThree(DesignApp app, SkiaPainter p, string titleKey, int reached, int stage, int stages)
            {
                p.Slots.Clear();
                Run(app, p, 0.05f);
                MiniGameStagesView view = MiniGameStagesCard.View(p, app, app.StagesGame, app.Now);
                Expect(view.Rows.Count == 3 && view.Reached == reached, reached + " of three chests reached (" + view.Reached + " of " + view.Rows.Count + ")");
                Expect(Shows(p, PlaytestText.T(titleKey)) && Shows(p, PlaytestText.F("minigame.stage", stage, stages)), "the title and Stage " + stage + "/" + stages);
                BloomRewardsRegions r = MiniGameStagesCard.Regions(p, app, 3, reached, 10f);
                Expect(r.MaxScroll == 0f && r.Card.Height < p.Height * MiniGameStagesLook.ScreenShare, "as tall as three rows, no scroll");
                Expect(p.Slots.Contains("ui.album.padlock") && !p.Slots.Contains("ui.bloompass.divider") && !p.Slots.Contains("ui.bloompass.fx"), "the padlocks ahead, no divider and no sparkles");
                for (int i = 0; i < 3; i++)
                {
                    Expect(Shows(p, view.Rows[i].Number.ToString(System.Globalization.CultureInfo.InvariantCulture)), "the node of stage " + view.Rows[i].Number);
                    foreach (RewardCards.Item item in view.Rows[i].Rewards)
                    {
                        bool inRow = p.Texts.Any(t => t.Text == item.Count && t.Box.CenterY > r.Rows[i].Top && t.Box.CenterY < r.Rows[i].Bottom);
                        Expect(inRow == (i >= reached), "the reward " + item.Count + " of row " + (i + 1) + (i >= reached ? " shown" : " gone once claimed"));
                    }
                }

                Tap(p, r.Close.Scale(0.5f, 0.5f));
                Run(app, p, 0.3f);
                Expect(!app.IsOpen(Overlay.MiniGameStages), "the close shuts it");
            }

            yield return new Fixture(537, "stages-butterfly", "Butterfly Catch in its second meadow, its bar tapped: the stages popup as tall as its three rows, Stage 2/3 on the pill, the first claimed (the check alone), the second current, the last chest's rewards ahead with the padlock", (p, data) =>
            {
                DesignApp app = Open(p, data, "minigame:butterfly", Overlay.MiniGameButterfly);
                app.Butterfly.Game.AddNets(20);
                ButterflyClearMeadow(p, app);
                Run(app, p, ButterflyCatchLook.PassageSeconds + 0.2f);
                Box track = ButterflyCatchScreen.Regions(p).Track;
                TapBar(app, p, track, 1.4f);
                Expect(app.StagesGame == MiniGameKind.Butterfly, "Butterfly Catch's stages");
                ExpectThree(app, p, "minigame.butterfly.title", 1, 2, 3);
                TapBar(app, p, track, 1.4f);
            });

            yield return new Fixture(538, "stages-flowerpop", "Flower Pop two ponds in, its bar tapped: the stages popup as tall as its three chests (stages 2, 4 and 6), Stage 3/6 on the pill, the first chest claimed (the check alone), the next one's coins and boosters, the royal's ahead with the padlock", (p, data) =>
            {
                DesignApp app = Open(p, data, "minigame:flowerpop", Overlay.MiniGameFlowerPop);
                Run(app, p, 0.5f);
                FlowerPopSession s = app.FlowerPop;
                s.AddCans(20);
                for (int stage = 0; stage < 2; stage++)
                {
                    while (s.Game.StagesDone <= stage)
                    {
                        FlowerCell[] board = s.Game.Board.ToArray();
                        FlowerPopWater(p, app, Enumerable.Range(0, 25).Where(i => board[i].IsFlower).OrderByDescending(i => FlowerPopRules.Plan(board, i).Hits.Count).First(), FlowerPopSettled);
                    }

                    Run(app, p, FlowerPopLook.PassageSeconds + FlowerPopLook.BloomSeconds + 0.2f);
                }

                Expect(s.Game.StagesDone == 2, "two ponds cleared");
                Box track = FlowerPopScreen.Regions(p).Track;
                TapBar(app, p, track, 1.4f);
                Expect(app.StagesGame == MiniGameKind.FlowerPop, "Flower Pop's stages");
                ExpectThree(app, p, "minigame.flowerpop.title", 1, 3, 6);
                TapBar(app, p, track, 1.4f);
            });

            // Slingshot+ with other data (the owner's word of 2026-12-23: the kinds of rewards, their amounts, how many a stage gives and how many
            // stages there are can be changed freely): eight tables giving one to five rewards of every kind, a chest among them.
            SlingshotStage[] Mixed()
            {
                SlingshotStage[] g = ChestGifts(5);
                SlingshotStage chest = SlingshotStage.Of(SlingshotRewardKind.Chest, 200).And(g[1]);
                return new[] { g[0].And(g[1], g[2]), g[2].And(g[4]), g[1], g[0].And(g[1], g[2], g[3], g[4]), chest, g[3].And(g[2], g[1], g[4]), g[4], g[0].And(g[1], g[3], g[2]) };
            }

            SlingshotRegions Tables(DesignApp app, SkiaPainter p, int stage)
            {
                app.SlingshotPhysics.Show(stage, Mixed().Select(reward => new PhysicsStage(PhysicsItems.Stages[0].Pieces, reward, PhysicsItems.Stages[0].Boards)).ToArray());
                Run(app, p, 2.5f);
                return SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));
            }

            yield return new Fixture(546, "bar-any-rewards", "Slingshot+'s bar with other data, eight tables giving one to five rewards of every kind: each checkpoint shows its first reward with its count and, where there are more, how many (\"+2\", \"+4\") on a small purple pill clear of the count", (p, data) =>
            {
                DesignApp app = Open(p, data, "minigame:slingshot", Overlay.MiniGamePhysics);
                Tables(app, p, 0);
                Expect(Shows(p, SlingshotPhysicsScreen.StageText(0, 8)), "Stage 1/8");
                SlingshotStage[] mixed = Mixed();
                foreach (int stage in new[] { 2, 3, 5, 0 })
                {
                    SlingshotRegions r = Tables(app, p, stage);
                    p.Texts.Clear();
                    Run(app, p, 0.05f);
                    foreach (int k in stage == 0 ? new[] { 0, 1 } : new[] { stage })
                    {
                        SlingshotStage reward = mixed[k];
                        Box? Text(string words) => p.Texts.Where(t => t.Text == words && t.Box.Bottom < r.Timer.Bottom).Select(t => (Box?)t.Box).FirstOrDefault();
                        Box? count = Text(SlingshotPhysicsScreen.CountText(reward)), more = Text(PlaytestText.F("minigame.reward.more", reward.All.Count - 1));
                        Expect(count != null, "table " + (k + 1) + "'s first reward's count");
                        Expect((more != null) == (reward.All.Count > 1), "table " + (k + 1) + ": how many more it gives");
                        Expect(count is not Box c || more is not Box m || c.Right <= m.Left || m.Bottom <= c.Top, "table " + (k + 1) + ": its \"+" + (reward.All.Count - 1) + "\" clear of its count");
                    }
                }
            });

            yield return new Fixture(539, "stages-any-rewards", "The stages popup of the same eight tables: every reward of each on its card, one big, two and three side by side, four and five in two rows, a chest's by what it holds", (p, data) =>
            {
                DesignApp app = Open(p, data, "minigame:slingshot", Overlay.MiniGamePhysics);
                TapBar(app, p, Tables(app, p, 3).Bar, 1.4f);
                SlingshotStage[] mixed = Mixed();
                MiniGameStagesView view = MiniGameStagesCard.View(p, app, app.StagesGame, app.Now);
                Expect(view.Rows.Select(row => row.Rewards.Count).SequenceEqual(new[] { 3, 2, 1, 5, 2, 4, 1, 4 }), "a card for each of the eight tables with all its rewards");
                BloomRewardsRegions r = MiniGameStagesCard.Regions(p, app, 8, 3, 10f);
                for (int i = 3; i < 8; i++)
                {
                    if (r.Rows[i].Top < r.View.Top || r.Rows[i].Bottom > r.View.Bottom)
                    {
                        continue;
                    }

                    foreach (RewardCards.Item item in view.Rows[i].Rewards)
                    {
                        Expect(p.Texts.Any(t => t.Text == item.Count && t.Box.Within(r.Rows[i])), "table " + (i + 1) + "'s card shows " + item.Count);
                    }
                }
            });
        }
    }
}
