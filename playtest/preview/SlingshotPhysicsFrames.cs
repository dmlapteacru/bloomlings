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
    /// Twig's Slingshot with physics on one table (the owner's comparison prototype of 2026-12-13, reworked the same day to
    /// the owner's videos; frames 367–372, 374–375): Home with both slingshot bubbles, the first table, a pull with its dotted
    /// arc flying into the scene to a ring on the point, a stack thrown up and over as its foot is struck, a later table caving
    /// in with a combo, the first table cleared, the last table at rest, and its first big shot. Frame 373 is the items' sheet
    /// (SlingshotPhysicsItemsFrame.cs).
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> SlingshotPhysics(ContentSet content)
        {
            DesignApp App(string data)
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
                CloseAll(app);
                return app;
            }

            ReferenceHomeRegions Regions(SkiaPainter p) => ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));
            SlingshotRegions Page(SkiaPainter p) => SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));

            DesignApp Open(SkiaPainter p, string data)
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Expect(Shows(p, PlaytestText.T("minigame.slingshot_physics.bubble")), "Home shows the physics slingshot's bubble");
                Tap(p, HomeScreen.BubbleBox(Regions(p), app, "minigame:slingshot_physics"));
                Run(app, p, 0.2f);
                Expect(app.IsOpen(Overlay.MiniGamePhysics), "the bubble opens the physics page");
                return app;
            }

            // A pull from the pouch at rest to the finger point that aims at the world point (tx, ty), let go: the shot.
            void Pull(SkiaPainter p, SlingshotRegions r, float tx, float ty)
            {
                (float rx, float ry) = SlingshotLook.Pouch(r.Sling, 0f);
                (float fx, float fy) = SlingshotPhysicsLook.FingerFor(r, tx, ty);
                Drag(p, rx, ry, fx, fy);
            }

            // The page's frames until the acorn strikes, then on for a while.
            void RunPastHit(DesignApp app, SkiaPainter p, float after)
            {
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                for (int i = 0; i < 90 && game.Strike is not { Struck: true }; i++)
                {
                    Run(app, p, 1f / 30f);
                }

                Expect(game.Strike is { Struck: true }, "the acorn strikes");
                Run(app, p, after);
            }

            // The lowest breakable thing in sight, and the view-plane point on it: what a first shot goes for.
            (PhysicsItem Item, float U, float V) Foot(SlingshotPhysicsGame game)
            {
                foreach (PhysicsItem item in game.Items.Where(i => i.Spec.Breakable).OrderBy(i => i.Y))
                {
                    if (SlingshotPhysicsBot.Visible(game, item, 0f, 0f) is { } aim)
                    {
                        return (item, aim.U, aim.V);
                    }
                }

                throw new InvalidOperationException("no breakable thing in sight");
            }

            // The page's game moved on to a stage by the simple bot, the table at rest.
            void ToStage(DesignApp app, SkiaPainter p, int stage)
            {
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                while (game.Stage < stage)
                {
                    for (int i = 0; i < 80 && !game.StageCleared; i++)
                    {
                        game.AddAcorns(1);
                        (float x, float y) = SlingshotPhysicsBot.Simple(game);
                        game.FireAt(x, y);
                        game.RunShot();
                    }

                    Expect(game.StageCleared, "the simple bot clears stage " + (game.Stage + 1) + " within 80 acorns");
                    app.SlingshotPhysics.Next();
                }

                Run(app, p, 1.2f);
                Expect(game.Stage == stage && !game.Busy && !game.StageCleared, "stage " + (stage + 1) + " at rest");
            }

            yield return new Fixture(367, "slingshot-physics-home", "Home with both slingshot bubbles: the precomputed one and Slingshot+ with physics (2026-12-13)", (p, data) =>
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Expect(Shows(p, PlaytestText.T("minigame.slingshot.bubble")), "the precomputed slingshot's bubble stays");
                Expect(Shows(p, PlaytestText.T("minigame.slingshot_physics.bubble")), "the physics slingshot's bubble is beside it");
                Expect(!HomeScreen.BubbleBox(Regions(p), app, "minigame:slingshot").Overlaps(HomeScreen.BubbleBox(Regions(p), app, "minigame:slingshot_physics")), "the two bubbles do not overlap");
            });

            yield return new Fixture(368, "slingshot-physics-page", "Twig's Slingshot+: the first table, glass on it, Twig, the slingshot and the reward under it, 25 acorns", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                Expect(Shows(p, PlaytestText.T("minigame.slingshot_physics.title")), "the title sign");
                Expect(Shows(p, PlaytestText.F("minigame.slingshot_physics.table", 1, game.StageCount)), "the progress says 1 / 6");
                Expect(Shows(p, PlaytestText.F("minigame.count", SlingshotGame.StartAcorns)), "the acorns left");
                Expect(game.Items.Count == PhysicsItems.Stages[0].Pieces.Count && !game.Busy, "the first table's items stand at rest");
                Expect(game.Items.Any(i => i.Spec.Class == PhysicsClass.Moss), "the mossy stone holds the rest up");
                Expect(app.Back() && app.Overlays.Count == 0, "the system back closes the page");
                Run(app, p, 0.2f);
                Tap(p, HomeScreen.BubbleBox(Regions(p), app, "minigame:slingshot_physics"));
                Run(app, p, 0.4f);
                Expect(app.IsOpen(Overlay.MiniGamePhysics) && !app.IsOpen(Overlay.MiniGame), "it opens again, and not the other one");
            });

            yield return new Fixture(369, "slingshot-physics-aim", "Twig's Slingshot+: the band pulled back, the dotted arc flying into the scene to a ring on the lowest jar in sight", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotRegions r = Page(p);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                (PhysicsItem target, float tu, float tv) = Foot(game);
                Expect(game.ItemAt(tu, tv)?.Item == target, "the aim's point is on the stack's foot");
                (float rx, float ry) = SlingshotLook.Pouch(r.Sling, 0f);
                Tap(p, Box.FromCenter(rx, ry + (r.Cell * 0.8f), 2f, 2f));
                Run(app, p, 0.1f);
                Expect(!game.Busy && game.Acorns == SlingshotGame.StartAcorns, "a tap round the slingshot never shoots");
                (float fx, float fy) = SlingshotPhysicsLook.FingerFor(r, tu, tv);
                p.TouchDown(rx, ry);
                for (int i = 1; i <= 6; i++)
                {
                    p.TouchMove(rx + ((fx - rx) * i / 6f), ry + ((fy - ry) * i / 6f));
                    Run(app, p, 0.04f);
                }

                Expect(app.SlingshotPhysics.Aim != null, "the finger holds the band");
                Expect(!game.Busy && game.Acorns == SlingshotGame.StartAcorns, "nothing is shot while the band is held");
            });

            yield return new Fixture(370, "slingshot-physics-hit", "Twig's Slingshot+: a tap on the lowest jar in sight, the acorn strikes it and what it held comes down", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotRegions r = Page(p);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                (PhysicsItem target, float tu, float tv) = Foot(game);
                Tap(p, SlingshotPhysicsLook.ItemBox(r, tu, tv, 0.1f, 0.1f));
                Expect(game.Busy && game.Acorns == SlingshotGame.StartAcorns - 1, "the tap shoots one acorn");
                RunPastHit(app, p, 0.22f);
                Expect(game.StruckId == target.Id && game.Hits.Count > 0 && game.Hits[0].Id == target.Id, "the acorn strikes the item it was aimed at");
            });

            yield return new Fixture(371, "slingshot-physics-knock", "Twig's Slingshot+: a later table caving in, debris flying, a combo over it", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotRegions r = Page(p);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                ToStage(app, p, 2);
                (float x, float y) = SlingshotPhysicsBot.Greedy(game, Array.Empty<(float, float)>());
                Pull(p, r, x, y);
                Expect(game.Busy, "the pull shoots");
                RunPastHit(app, p, 0.1f);
                for (int i = 0; i < 90 && game.Broken < SlingshotPhysicsLook.ComboFrom && game.Busy; i++)
                {
                    Run(app, p, 1f / 30f);
                }

                Run(app, p, 0.1f);
                Expect(Shows(p, PlaytestText.F("minigame.slingshot_physics.table", game.Stage + 1, game.StageCount)), "the progress names the table");
            });

            yield return new Fixture(372, "slingshot-physics-cleared", "Twig's Slingshot+: the first table cleared, its reward on the card", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotRegions r = Page(p);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;

                // Every item but the last by the bot, the last by a tap on it.
                for (int shots = 0; game.Items.Count > 1; shots++)
                {
                    Expect(shots < 80, "the simple bot leaves one item within 80 acorns");
                    game.AddAcorns(1);
                    (float x, float y) = SlingshotPhysicsBot.Simple(game);
                    game.FireAt(x, y);
                    game.RunShot();
                }

                Run(app, p, 0.1f);
                for (int i = 0; i < 10 && !game.StageCleared; i++)
                {
                    PhysicsItem last = game.Items[0];
                    (float lu, float lv) = SlingshotPhysicsBot.Visible(game, last, 0f, 0f) ?? SlingshotPhysicsBot.Simple(game);
                    Tap(p, SlingshotPhysicsLook.ItemBox(r, lu, lv, 0.1f, 0.1f));
                    Expect(game.Busy, "a tap on the item shoots at it");
                    for (int f = 0; f < 500 && game.Busy; f++)
                    {
                        Run(app, p, 1f / 30f);
                    }

                    Run(app, p, SlingshotPhysicsLook.ClearedDelay + 0.1f);
                }

                Expect(Shows(p, PlaytestText.T("minigame.slingshot_physics.cleared")), "the cleared card");
                Expect(Shows(p, PlaytestText.T("minigame.slingshot_physics.next")), "its Next table button");
                Run(app, p, 0.4f);
            });

            yield return new Fixture(374, "slingshot-physics-last", "Twig's Slingshot+: the last table at rest, every kind of item stacked on it", (p, data) =>
            {
                DesignApp app = Open(p, data);
                ToStage(app, p, PhysicsItems.Stages.Count - 1);
                Expect(Shows(p, PlaytestText.F("minigame.slingshot_physics.table", PhysicsItems.Stages.Count, PhysicsItems.Stages.Count)), "the progress says 6 / 6");
            });

            yield return new Fixture(375, "slingshot-physics-collapse", "Twig's Slingshot+: the last table's best first shot, half a second after the hit", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotRegions r = Page(p);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                ToStage(app, p, PhysicsItems.Stages.Count - 1);
                (float x, float y) = SlingshotPhysicsBot.Greedy(game, Array.Empty<(float, float)>());
                Pull(p, r, x, y);
                RunPastHit(app, p, 0.7f);
                Expect(game.Hits.Count > 0, "the shot breaks things");
            });

            foreach (Fixture f in SlingshotPhysicsItems(content))
            {
                yield return f;
            }
        }
    }
}
