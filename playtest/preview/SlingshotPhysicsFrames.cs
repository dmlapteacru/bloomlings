using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Twig's Slingshot+ (the owner's comparison prototype of 2026-12-13, in 3D volumes laid out like the owner's storyboard
    /// since 2026-12-14; frames 367–372, 374–375): Home with both slingshot bubbles, the first table as placed, a tap's wind-up
    /// (the band drawn back, the ring on the tapped jar; the owner's word of 2026-12-14: no pull), the acorn striking a jar
    /// after the release (its flash and shards), the third table
    /// caving in mid-shot with something going off the table's back, the first table cleared, the last table as placed, and
    /// a big collapse on it mid-shot with its combo. Frame 373 is the volumes' sheet (SlingshotPhysicsItemsFrame.cs), frame 376
    /// the skins pilot's (the owner's jar pictures, SlingshotPhysicsSkinsFrame.cs). The mid-shot frames
    /// pick their shot on a fresh copy of the stage (every item's visible middle tried, the best show kept), then play it on
    /// the page and stop at the moment it showed best.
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

            // The page's frames until the acorn strikes, then on for a while.
            void RunPastHit(DesignApp app, SkiaPainter p, float after)
            {
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                for (int i = 0; i < 90 && game.Strike is not { Struck: true }; i++)
                {
                    Run(app, p, 1f / 30f);
                }

                Expect(game.Strike is { Struck: true }, "the acorn strikes");
                if (after > 0f)
                {
                    Run(app, p, after);
                }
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

            yield return new Fixture(368, "slingshot-physics-page", "Twig's Slingshot+: the first table across the page as placed, its structure in volumes, the garden's ground in front, Twig, the slingshot and the reward on the bottom, 75 acorns", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotRegions r = Page(p);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                Expect(p.DrawnSprites.Contains(SlingshotPhysicsScreen.Logo) || Shows(p, PlaytestText.T("minigame.slingshot_physics.title")), "the owner's logo, or the title sign while it is missing");
                Expect(p.HasSprite(SlingshotPhysicsScreen.Logo) == p.DrawnSprites.Contains(SlingshotPhysicsScreen.Logo), "the logo shows when the build carries it");
                Expect(p.DrawnSprites.Contains(SlingshotPhysicsArt.Background) == p.HasSprite(SlingshotPhysicsArt.Background), "the owner's background behind the scene when the build carries it");
                Expect(SlingshotPhysicsScreen.TablePicture(p, game.Stage) is not { } table || p.DrawnSprites.Contains(table.Name), "the first table's picture when the build carries it");
                Expect(Shows(p, PlaytestText.F("minigame.slingshot_physics.table", 1, game.StageCount)), "the progress says 1 / 6");
                Expect(Shows(p, PlaytestText.F("minigame.count", SlingshotPhysicsGame.StartAcorns)), "the acorns left");
                Expect(game.Items.Count == PhysicsItems.Stages[0].Pieces.Count && !game.Busy, "the first table's items stand at rest");
                Expect(game.Items.Any(i => i.Spec.Material == PhysicsMaterial.Moss), "the mossy slab holds the rest up");
                Expect(game.Items.Any(i => i.Kind == PhysicsItemKind.Stone) && game.Items.Where(i => i.Kind == PhysicsItemKind.Jar).Select(i => i.Width).Distinct().Count() == 3, "stones and jars of three sizes");
                Expect(Math.Abs((r.Cell * SlingshotPhysicsLook.PaintedCells) - (p.Width * SlingshotPhysicsLook.PaintedShare)) < p.Width * 0.02f, "the painted table takes 80 % of the page's width");
                Expect(app.Back() && app.Overlays.Count == 0, "the system back closes the page");
                Run(app, p, 0.2f);
                Tap(p, HomeScreen.BubbleBox(Regions(p), app, "minigame:slingshot_physics"));
                Run(app, p, 0.4f);
                Expect(app.IsOpen(Overlay.MiniGamePhysics) && !app.IsOpen(Overlay.MiniGame), "it opens again, and not the other one");
            });

            yield return new Fixture(369, "slingshot-physics-windup", "Twig's Slingshot+: a tap on the lowest jar in sight, Twig winding up mid-pull (the band drawn back toward him) and the ring closing in on the jar", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotRegions r = Page(p);
                SlingshotPhysicsSession s = app.SlingshotPhysics;
                SlingshotPhysicsGame game = s.Game;
                (PhysicsItem target, float tu, float tv) = Foot(game);
                Expect(game.ItemAt(tu, tv)?.Item == target, "the tapped point is on the stack's foot");
                (float rx, float ry) = SlingshotLook.Pouch(r.Sling, 0f);
                Tap(p, Box.FromCenter(rx, ry + (r.Cell * 0.8f), 2f, 2f));
                Run(app, p, 0.1f);
                Expect(!s.WindUp.Winding && !game.Busy && game.Acorns == SlingshotPhysicsGame.StartAcorns, "a tap on the slingshot, on nothing, does nothing");
                (float x, float y) = SlingshotPhysicsLook.ToScreen(r, tu, tv);
                Tap(p, Box.FromCenter(x, y, 2f, 2f));
                Expect(s.WindUp.Winding && !game.Busy && game.Acorns == SlingshotPhysicsGame.StartAcorns, "the tap starts Twig's wind-up; nothing flies yet");
                Run(app, p, s.WindUp.ReleaseSeconds * 0.3f);
                (float ox, float oy) = SlingshotPhysicsLook.ToScreen(r, PhysicsView.Mid + 1.5f, 1f);
                Tap(p, Box.FromCenter(x, y, 2f, 2f));
                Tap(p, Box.FromCenter(ox, oy, 2f, 2f));
                Expect(s.WindUp.Target is (float wu, float wv) && Math.Abs(wu - tu) < 1e-4f && Math.Abs(wv - tv) < 1e-4f, "taps during the wind-up do nothing");
                Run(app, p, s.WindUp.ReleaseSeconds * 0.35f);
                float draw = s.WindUp.Draw(app.Now);
                Expect(s.WindUp.Winding && !game.Busy && game.Acorns == SlingshotPhysicsGame.StartAcorns, "still winding up, nothing shot");
                Expect(s.WindUp.Animation != null || (draw > 0.3f && draw < 0.95f), "the band mid-pull (" + draw + ")");
            });

            yield return new Fixture(370, "slingshot-physics-hit", "Twig's Slingshot+: a tap on the lowest jar in sight, the acorn strikes it, its flash and its shards popping in place", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotRegions r = Page(p);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                (PhysicsItem target, float tu, float tv) = Foot(game);
                (float x, float y) = SlingshotPhysicsLook.ToScreen(r, tu, tv);
                Tap(p, Box.FromCenter(x, y, 2f, 2f));
                SlingshotWindUp windUp = app.SlingshotPhysics.WindUp;
                Expect(windUp.Winding && !game.Busy && game.Acorns == SlingshotPhysicsGame.StartAcorns, "the tap starts Twig's wind-up");
                Run(app, p, windUp.ReleaseSeconds + (SlingshotPhysicsGame.FlightSeconds * 0.4f));
                Expect(!windUp.Winding && game.Busy && game.Acorns == SlingshotPhysicsGame.StartAcorns - 1, "at the release one acorn flies");
                Expect(game.Strike is { Struck: false }, "the acorn is on its way into the scene");
                RunPastHit(app, p, 0.16f);
                Expect(game.StruckId == target.Id && game.Hits.Count > 0 && game.Hits[0].Id == target.Id, "the acorn strikes the item it was aimed at");
            });

            yield return new Fixture(371, "slingshot-physics-knock", "Twig's Slingshot+: the third table caving in mid-shot, things tumbling in depth and one going over the table's back", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                ToStage(app, p, 2);
                (float u, float v, float after) = Spectacle(2, OffTheBack);
                Expect(app.SlingshotPhysics.FireAt(u, v), "the shot is fired");
                RunPastHit(app, p, after);
                Expect(game.Busy && game.Items.Count(i => i.Moving) >= 2, "things are still moving");
                Expect(Shows(p, PlaytestText.F("minigame.slingshot_physics.table", game.Stage + 1, game.StageCount)), "the progress names the table");
            });

            yield return new Fixture(372, "slingshot-physics-cleared", "Twig's Slingshot+: the first table cleared, its reward on the card", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotRegions r = Page(p);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;

                // Every item but the last by the bot, the last by a tap on it (or the bot's last shot took the last ones too).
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
                    (float lx, float ly) = SlingshotPhysicsLook.ToScreen(r, lu, lv);
                    Tap(p, Box.FromCenter(lx, ly, 2f, 2f));
                    Expect(app.SlingshotPhysics.WindUp.Winding, "a tap on the item winds up a shot at it");
                    for (int f = 0; f < 500 && (game.Busy || app.SlingshotPhysics.WindUp.Winding); f++)
                    {
                        Run(app, p, 1f / 30f);
                    }

                    if (!game.StageCleared)
                    {
                        Run(app, p, 0.1f);
                    }
                }

                // The card waits for the last break, however the table was emptied.
                Expect(game.StageCleared && !game.Busy, "the table is empty");
                Run(app, p, SlingshotPhysicsLook.ClearedDelay + 0.1f);
                Expect(Shows(p, PlaytestText.T("minigame.slingshot_physics.cleared")), "the cleared card");
                Expect(Shows(p, PlaytestText.T("minigame.slingshot_physics.next")), "its Next table button");
                Run(app, p, 0.4f);
            });

            yield return new Fixture(374, "slingshot-physics-last", "Twig's Slingshot+: the last table as placed, its big structure in volumes", (p, data) =>
            {
                DesignApp app = Open(p, data);
                ToStage(app, p, PhysicsItems.Stages.Count - 1);
                Expect(Shows(p, PlaytestText.F("minigame.slingshot_physics.table", PhysicsItems.Stages.Count, PhysicsItems.Stages.Count)), "the progress says 6 / 6");
            });

            yield return new Fixture(375, "slingshot-physics-collapse", "Twig's Slingshot+: a big collapse on the last table mid-shot, its stone coming down on what it held, and its combo popping over the table", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                int last = PhysicsItems.Stages.Count - 1;
                ToStage(app, p, last);
                (float u, float v, float after) = Spectacle(last, Collapse);
                Expect(app.SlingshotPhysics.FireAt(u, v), "the shot is fired");
                RunPastHit(app, p, after);
                Expect(game.Hits.Count > 0 && game.Items.Count(i => i.Moving) >= 3, "the shot brings things down");
                int broken = game.Hits.Count(h => h.Broke);
                Expect(broken >= SlingshotPhysicsLook.ComboFrom, "three or more gone in one shot");
                Expect(Shows(p, PlaytestText.F("minigame.slingshot_physics.combo", broken)), "the combo pops over the table");
            });

            foreach (Fixture f in SlingshotPhysicsItems(content))
            {
                yield return f;
            }

            foreach (Fixture f in SlingshotPhysicsSkinsPilot(content))
            {
                yield return f;
            }
        }

        /// <summary>The best shows found, by stage and measure (the probes are the same on every shape, so they run once).</summary>
        private static readonly ConcurrentDictionary<(int Stage, string Score), (float U, float V, float After)> Spectacles = new ConcurrentDictionary<(int, string), (float, float, float)>();

        /// <summary>
        /// The shot at <paramref name="stage"/> as placed that makes the best show by <paramref name="score"/> (the game a step
        /// after the strike, and the seconds since it), and when: every item's visible middle and a little over and under it is
        /// tried on a fresh copy of the stage, step by step to the shot's end.
        /// </summary>
        private static (float U, float V, float After) Spectacle(int stage, Func<SlingshotPhysicsGame, float, float> score) =>
            Spectacles.GetOrAdd((stage, score.Method.Name), _ =>
            {
                var aims = new List<(float U, float V)>();
                using (var placed = new SlingshotPhysicsGame(PhysicsItems.Stages, stage))
                {
                    foreach (PhysicsItem item in placed.Items)
                    {
                        foreach (float fv in new[] { 0f, 0.3f, -0.3f })
                        {
                            if (SlingshotPhysicsBot.Visible(placed, item, 0f, fv) is { } aim)
                            {
                                aims.Add(aim);
                            }
                        }
                    }
                }

                (float U, float V, float After) best = (0f, 0f, 0f);
                float bestScore = float.MinValue;
                foreach ((float u, float v) in aims)
                {
                    using var game = new SlingshotPhysicsGame(PhysicsItems.Stages, stage);
                    game.FireAt(u, v);
                    while (game.Busy)
                    {
                        game.Advance(SlingshotPhysicsGame.Step);
                        if (game.Strike is { Struck: true } strike)
                        {
                            float after = game.Time - strike.StrikeAt;
                            float s = after >= 0.3f ? score(game, after) : float.MinValue;
                            if (s > bestScore)
                            {
                                bestScore = s;
                                best = (u, v, after);
                            }
                        }
                    }
                }

                Expect(bestScore > float.MinValue, "a shot to show on stage " + (stage + 1));
                return best;
            });

        /// <summary>
        /// A collapse with something going over the table's back: the things moving, and much more for one that has just gone
        /// over the back edge and is sinking behind it, half hidden by the table.
        /// </summary>
        private static float OffTheBack(SlingshotPhysicsGame game, float after)
        {
            float moving = 0f, back = 0f;
            foreach (PhysicsItem item in game.Items)
            {
                float speed = (float)Math.Sqrt((item.Vx * item.Vx) + (item.Vy * item.Vy) + (item.Vz * item.Vz));
                moving += speed > 0.4f ? 1f : 0f;
                if (item.Z > PhysicsView.Back + 0.15f && item.Y > -0.1f && item.Y < 0.45f && item.Vy < 0f)
                {
                    back = 1f;
                }
            }

            return moving + (6f * back) - (after > 1.8f ? 3f : 0f);
        }

        /// <summary>
        /// A big collapse with its combo showing (three or more gone, the last of them still popping in full): the things moving,
        /// more for those already far from where they stood (the structure coming down, not one cup tipping), the breaks of the
        /// last half second, best a little after the strike.
        /// </summary>
        private static float Collapse(SlingshotPhysicsGame game, float after)
        {
            int broken = 0;
            float lastBreak = float.MinValue;
            foreach (PhysicsHit hit in game.Hits.Where(h => h.Broke))
            {
                broken++;
                lastBreak = Math.Max(lastBreak, hit.At);
            }

            // The combo pops in full for 70 % of its time: a moment well inside that and a few frames past the break that made
            // it, whatever the page's frames round to.
            float since = game.Time - lastBreak;
            if (broken < SlingshotPhysicsLook.ComboFrom || since < 0.12f || since > SlingshotPhysicsLook.ComboSeconds * 0.55f)
            {
                return float.MinValue;
            }

            float moving = 0f;
            foreach (PhysicsItem item in game.Items)
            {
                if ((item.Vx * item.Vx) + (item.Vy * item.Vy) + (item.Vz * item.Vz) > 0.25f)
                {
                    PhysicsPlacement at = item.Placed;
                    float dx = item.X - at.X, dy = item.Y - at.Y, dz = item.Z - at.Z;
                    moving += 1f + Math.Min(1.5f, (float)Math.Sqrt((dx * dx) + (dy * dy) + (dz * dz)));
                }
            }

            float broke = game.Hits.Count(h => h.Broke && game.Time - h.At < 0.5f);
            return moving + broke + (after >= 0.5f && after <= 1.4f ? 2f : 0f);
        }
    }
}
