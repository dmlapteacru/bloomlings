using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Twig's Slingshot with physics (the owner's comparison prototype of 2026-12-13; frames 367–372): Home with both slingshot
    /// bubbles, the physics page, a pull with its dotted arc, a hit with the jars over it falling, a tall tower knocked
    /// sideways on a later shelf, and the first shelf cleared.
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

            yield return new Fixture(367, "slingshot-physics-home", "Home with both slingshot bubbles: the precomputed one and Slingshot+ with physics (2026-12-13)", (p, data) =>
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Expect(Shows(p, PlaytestText.T("minigame.slingshot.bubble")), "the precomputed slingshot's bubble stays");
                Expect(Shows(p, PlaytestText.T("minigame.slingshot_physics.bubble")), "the physics slingshot's bubble is beside it");
                Expect(!HomeScreen.BubbleBox(Regions(p), app, "minigame:slingshot").Overlaps(HomeScreen.BubbleBox(Regions(p), app, "minigame:slingshot_physics")), "the two bubbles do not overlap");
            });

            yield return new Fixture(368, "slingshot-physics-page", "Twig's Slingshot+: the first shelf as rigid bodies, 25 acorns", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                Expect(Shows(p, PlaytestText.T("minigame.slingshot_physics.title")), "the title sign");
                Expect(Shows(p, PlaytestText.F("minigame.slingshot.shelf", 1, game.StageCount)), "the progress says shelf 1 / 6");
                Expect(Shows(p, PlaytestText.F("minigame.count", SlingshotGame.StartAcorns)), "the acorns left");
                Expect(game.Items.Count == 8 && !game.Busy, "the first shelf's eight items stand at rest");
                Expect(app.Back() && app.Overlays.Count == 0, "the system back closes the page");
                Run(app, p, 0.2f);
                Tap(p, HomeScreen.BubbleBox(Regions(p), app, "minigame:slingshot_physics"));
                Run(app, p, 0.4f);
                Expect(app.IsOpen(Overlay.MiniGamePhysics) && !app.IsOpen(Overlay.MiniGame), "it opens again, and not the other one");
            });

            yield return new Fixture(369, "slingshot-physics-aim", "Twig's Slingshot+: the band pulled back at the upper pot, the dotted arc of the acorn's first 0.6 s through the gap", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotRegions r = Page(p);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                // The pot on the upper shelf, through the gap in the lower one.
                PhysicsItem target = Lowest(game, 0, 2);
                (float ox, float oy) = SlingshotPhysicsLook.Pouch(r);
                (float vx, float vy) = game.AimAtItem(target, ox, oy);
                Expect(game.FirstOnPath(ox, oy, vx, vy) == target, "the arc through the gap reaches the pot first");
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

            yield return new Fixture(370, "slingshot-physics-hit", "Twig's Slingshot+: the bottom jar of three hit, the acorn bouncing off, the two jars over it falling", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotRegions r = Page(p);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                PhysicsItem target = Lowest(game, 1, 3);
                (float ox, float oy) = SlingshotPhysicsLook.Pouch(r);
                (float vx, float vy) = game.AimAtItem(target, ox, oy);
                (float rx, float ry) = SlingshotLook.Pouch(r.Sling, 0f);
                (float fx, float fy) = FingerFor(r, vx, vy);
                Drag(p, rx, ry, fx, fy);
                Expect(game.Busy && game.Acorns == SlingshotGame.StartAcorns - 1, "letting go shoots one acorn");
                for (int i = 0; i < 90 && game.AcornPop == null; i++)
                {
                    Run(app, p, 1f / 30f);
                }

                Expect(game.AcornPop != null && game.Hits.Count > 0 && game.Hits[0].Id == target.Id && game.Hits[0].Broke, "the acorn breaks the jar it was aimed at");
                Run(app, p, 0.12f);
            });

            yield return new Fixture(371, "slingshot-physics-knock", "Twig's Slingshot+: a later shelf, the acorn cracks a crate from below and throws up the jars on it", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotRegions r = Page(p);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                (float ox, float oy) = SlingshotPhysicsLook.Pouch(r);

                // The first shelf with a crate (else a pot) under a jar that an arc reaches first: the acorn cracks it and
                // its push throws what stands on it.
                float vx = 0f, vy = 0f;
                bool found = false;
                while (!found && game.Stage < game.StageCount - 1)
                {
                    ClearPhysicsStage(game, ox, oy);
                    foreach (ShelfItemKind kind in new[] { ShelfItemKind.Crate, ShelfItemKind.Clay })
                    {
                        foreach (PhysicsItem item in game.Items)
                        {
                            if (found || item.Kind != kind || !HasItemOver(game, item))
                            {
                                continue;
                            }

                            (vx, vy) = game.AimAtItem(item, ox, oy);
                            found = game.FirstOnPath(ox, oy, vx, vy) == item;
                        }
                    }
                }

                Expect(found, "an arc reaches a crate or a pot with a jar on it");
                Run(app, p, 0.1f);
                (float rx, float ry) = SlingshotLook.Pouch(r.Sling, 0f);
                (float fx, float fy) = FingerFor(r, vx, vy);
                Drag(p, rx, ry, fx, fy);
                Expect(game.Busy, "the pull shoots");
                for (int i = 0; i < 90 && game.AcornPop == null; i++)
                {
                    Run(app, p, 1f / 30f);
                }

                Run(app, p, 0.25f);
                Expect(Shows(p, PlaytestText.F("minigame.slingshot.shelf", game.Stage + 1, game.StageCount)), "the progress names the shelf");
            });

            yield return new Fixture(372, "slingshot-physics-cleared", "Twig's Slingshot+: the first shelf cleared, its reward on the card", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotRegions r = Page(p);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                (float ox, float oy) = SlingshotPhysicsLook.Pouch(r);

                // Every item but the last by the game, the last by a tap on it.
                while (game.Items.Count > 1)
                {
                    BotShot(game, ox, oy);
                }

                Run(app, p, 0.1f);
                for (int i = 0; i < 10 && !game.StageCleared; i++)
                {
                    PhysicsItem last = game.Items[0];
                    Tap(p, SlingshotPhysicsLook.ItemBox(r, last.X, last.Y));
                    Expect(game.Busy, "a tap on the item shoots at it");
                    for (int f = 0; f < 300 && game.Busy; f++)
                    {
                        Run(app, p, 1f / 30f);
                    }

                    Run(app, p, SlingshotPhysicsLook.ClearedDelay + 0.1f);
                }

                Expect(Shows(p, PlaytestText.T("minigame.slingshot.cleared")), "the cleared card");
                Expect(Shows(p, PlaytestText.T("minigame.slingshot.next")), "its Next shelf button");
                Run(app, p, 0.4f);
            });
        }

        /// <summary>The lowest item standing in a column of a shelf (0 the upper one).</summary>
        private static PhysicsItem Lowest(SlingshotPhysicsGame game, int shelf, int column) => InColumn(game, shelf, column, lowest: true);


        /// <summary>Whether something stands right over <paramref name="below"/>.</summary>
        private static bool HasItemOver(SlingshotPhysicsGame game, PhysicsItem below)
        {
            foreach (PhysicsItem item in game.Items)
            {
                if (Math.Abs(item.X - below.X) < 0.3f && item.Y > below.Y + 0.5f && item.Y < below.Y + 1.2f)
                {
                    return true;
                }
            }

            return false;
        }

        private static PhysicsItem InColumn(SlingshotPhysicsGame game, int shelf, int column, bool lowest)
        {
            PhysicsItem? found = null;
            foreach (PhysicsItem item in game.Items)
            {
                bool onShelf = shelf == 0 ? item.Y > SlingshotPhysicsGame.UpperPlankTop : item.Y < SlingshotPhysicsGame.UpperPlankTop;
                if (onShelf && (int)Math.Floor(item.X) == column && (found == null || (lowest ? item.Y < found.Y : item.Y > found.Y)))
                {
                    found = item;
                }
            }

            return found ?? throw new InvalidOperationException("no item in column " + column);
        }

        /// <summary>One shot by the bot: at the lowest item it can reach first (falls then do the most), played to its end.</summary>
        private static void BotShot(SlingshotPhysicsGame game, float ox, float oy)
        {
            PhysicsItem? pick = null;
            foreach (PhysicsItem item in game.Items)
            {
                (float vx, float vy) = game.AimAtItem(item, ox, oy);
                if (game.FirstOnPath(ox, oy, vx, vy) == item && (pick == null || item.Y < pick.Y))
                {
                    pick = item;
                }
            }

            pick ??= game.Items[0];
            (float ax, float ay) = game.AimAtItem(pick, ox, oy);
            game.AddAcorns(1);
            game.Fire(ox, oy, ax, ay);
            game.RunShot();
        }

        private static void ClearPhysicsStage(SlingshotPhysicsGame game, float ox, float oy)
        {
            for (int i = 0; i < 80 && !game.StageCleared; i++)
            {
                BotShot(game, ox, oy);
            }

            game.NextStage();
        }
    }
}
