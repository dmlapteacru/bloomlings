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
    /// Twig's Slingshot with physics on one table (the owner's comparison prototype of 2026-12-13, reworked the same day;
    /// frames 367–372, 374–375): Home with both slingshot bubbles, the first table, a pull with its dotted arc ending on the
    /// item it would hit, a tower thrown over as its foot breaks, a later table caving in with a combo, the first table
    /// cleared, the last table at rest, and its first big shot. Frame 373 is the items' sheet (SlingshotPhysicsItemsFrame.cs).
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

            // The finger point whose pull launches at (vx, vy): the opposite way from the pouch, as long as the speed asks.
            (float X, float Y) FingerFor(SlingshotRegions r, float vx, float vy)
            {
                (float ox, float oy) = SlingshotPhysicsLook.Pouch(r);
                float k = SlingshotPhysicsLook.MaxPull / SlingshotPhysicsGame.MaxSpeed;
                return SlingshotPhysicsLook.ToScreen(r, ox - (vx * k), oy - (vy * k));
            }

            // A pull from the pouch at rest to the finger point of (vx, vy), let go: the shot.
            void Pull(SkiaPainter p, SlingshotRegions r, float vx, float vy)
            {
                (float rx, float ry) = SlingshotLook.Pouch(r.Sling, 0f);
                (float fx, float fy) = FingerFor(r, vx, vy);
                Drag(p, rx, ry, fx, fy);
            }

            // The page's frames until the acorn first hits, then on for a while.
            void RunPastHit(DesignApp app, SkiaPainter p, float after)
            {
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                for (int i = 0; i < 90 && game.AcornPop == null; i++)
                {
                    Run(app, p, 1f / 30f);
                }

                Expect(game.AcornPop != null, "the acorn hits something");
                Run(app, p, after);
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
                        (float vx, float vy) = SlingshotPhysicsBot.Simple(game);
                        game.Fire(SlingshotPhysicsGame.PouchX, SlingshotPhysicsGame.PouchY, vx, vy);
                        game.RunShot();
                    }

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
                Expect(Shows(p, PlaytestText.F("minigame.slingshot.shelf", 1, game.StageCount)), "the progress says 1 / 6");
                Expect(Shows(p, PlaytestText.F("minigame.count", SlingshotGame.StartAcorns)), "the acorns left");
                Expect(game.Items.Count == PhysicsItems.Place(PhysicsItems.Stages[0].Rows).Count && !game.Busy, "the first table's items stand at rest");
                Expect(app.Back() && app.Overlays.Count == 0, "the system back closes the page");
                Run(app, p, 0.2f);
                Tap(p, HomeScreen.BubbleBox(Regions(p), app, "minigame:slingshot_physics"));
                Run(app, p, 0.4f);
                Expect(app.IsOpen(Overlay.MiniGamePhysics) && !app.IsOpen(Overlay.MiniGame), "it opens again, and not the other one");
            });

            yield return new Fixture(369, "slingshot-physics-aim", "Twig's Slingshot+: the band pulled back, the dotted arc ending in a ring on the tower's foot it would hit", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotRegions r = Page(p);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                (float ox, float oy) = SlingshotPhysicsLook.Pouch(r);

                // The foot of the tallest tower, at three quarters of a full pull.
                PhysicsItem top = game.Items.OrderByDescending(i => i.Y).First();
                PhysicsItem target = game.Items.Where(i => Math.Abs(i.X - top.X) < 0.3f).OrderBy(i => i.Y).First();
                (float vx, float vy) = SlingshotPhysicsGame.Launches(ox, oy, target.X, target.Y, SlingshotPhysicsGame.MaxSpeed * 0.75f).First();
                Expect(game.FirstOnPath(ox, oy, vx, vy) == target, "the arc reaches the tower's foot first");
                (float rx, float ry) = SlingshotLook.Pouch(r.Sling, 0f);
                (float fx, float fy) = FingerFor(r, vx, vy);
                p.TouchDown(rx, ry);
                for (int i = 1; i <= 6; i++)
                {
                    p.TouchMove(rx + ((fx - rx) * i / 6f), ry + ((fy - ry) * i / 6f));
                    Run(app, p, 0.04f);
                }

                Expect(app.SlingshotPhysics.Aim != null, "the finger holds the band");
                Expect(!game.Busy && game.Acorns == SlingshotGame.StartAcorns, "nothing is shot while the band is held");
            });

            yield return new Fixture(370, "slingshot-physics-hit", "Twig's Slingshot+: the acorn smashes the tower's foot and the glass over it is thrown sideways", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotRegions r = Page(p);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                PhysicsItem top = game.Items.OrderByDescending(i => i.Y).First();
                PhysicsItem target = game.Items.Where(i => Math.Abs(i.X - top.X) < 0.3f).OrderBy(i => i.Y).First();
                (float ox, float oy) = SlingshotPhysicsLook.Pouch(r);
                (float vx, float vy) = game.AimAtItem(target, ox, oy);
                Pull(p, r, vx, vy);
                Expect(game.Busy && game.Acorns == SlingshotGame.StartAcorns - 1, "letting go shoots one acorn");
                RunPastHit(app, p, 0.14f);
                Expect(game.Hits.Count > 0 && game.Hits[0].Id == target.Id && game.Hits[0].Broke, "the acorn breaks the item it was aimed at");
            });

            yield return new Fixture(371, "slingshot-physics-knock", "Twig's Slingshot+: a later table caving in, debris flying, a combo over it", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotRegions r = Page(p);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                ToStage(app, p, 2);
                (float vx, float vy) = SlingshotPhysicsBot.Greedy(game, Array.Empty<(float, float)>());
                Pull(p, r, vx, vy);
                Expect(game.Busy, "the pull shoots");
                RunPastHit(app, p, 0.1f);
                for (int i = 0; i < 60 && game.Broken < SlingshotPhysicsLook.ComboFrom && game.Busy; i++)
                {
                    Run(app, p, 1f / 30f);
                }

                Run(app, p, 0.1f);
                Expect(Shows(p, PlaytestText.F("minigame.slingshot.shelf", game.Stage + 1, game.StageCount)), "the progress names the table");
            });

            yield return new Fixture(372, "slingshot-physics-cleared", "Twig's Slingshot+: the first table cleared, its reward on the card", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotRegions r = Page(p);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                (float ox, float oy) = SlingshotPhysicsLook.Pouch(r);

                // Every item but the last by the bot, the last by a tap on it.
                while (game.Items.Count > 1)
                {
                    game.AddAcorns(1);
                    (float vx, float vy) = SlingshotPhysicsBot.Simple(game);
                    game.Fire(ox, oy, vx, vy);
                    game.RunShot();
                }

                Run(app, p, 0.1f);
                for (int i = 0; i < 10 && !game.StageCleared; i++)
                {
                    PhysicsItem last = game.Items[0];
                    Tap(p, SlingshotPhysicsLook.ItemBox(r, last.X, last.Y, last.Width, last.Height));
                    Expect(game.Busy, "a tap on the item shoots at it");
                    for (int f = 0; f < 400 && game.Busy; f++)
                    {
                        Run(app, p, 1f / 30f);
                    }

                    Run(app, p, SlingshotPhysicsLook.ClearedDelay + 0.1f);
                }

                Expect(Shows(p, PlaytestText.T("minigame.slingshot.cleared")), "the cleared card");
                Expect(Shows(p, PlaytestText.T("minigame.slingshot.next")), "its Next shelf button");
                Run(app, p, 0.4f);
            });

            yield return new Fixture(374, "slingshot-physics-last", "Twig's Slingshot+: the last table at rest, every kind of item stacked on it", (p, data) =>
            {
                DesignApp app = Open(p, data);
                ToStage(app, p, PhysicsItems.Stages.Count - 1);
                Expect(Shows(p, PlaytestText.F("minigame.slingshot.shelf", PhysicsItems.Stages.Count, PhysicsItems.Stages.Count)), "the progress says 6 / 6");
            });

            yield return new Fixture(375, "slingshot-physics-collapse", "Twig's Slingshot+: the last table's best first shot, half a second after the hit", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotRegions r = Page(p);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                ToStage(app, p, PhysicsItems.Stages.Count - 1);
                (float vx, float vy) = SlingshotPhysicsBot.Greedy(game, Array.Empty<(float, float)>());
                Pull(p, r, vx, vy);
                RunPastHit(app, p, 0.5f);
                Expect(game.Hits.Count > 0, "the shot breaks things");
            });

            foreach (Fixture f in SlingshotPhysicsItems(content))
            {
                yield return f;
            }
        }
    }
}
