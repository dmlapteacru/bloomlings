using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Twig's Slingshot+ (the owner's comparison prototype of 2026-12-13, in 3D volumes laid out like the owner's storyboard
    /// since 2026-12-14; frames 367–372, 374–375, 377): Home with its one slingshot bubble opening the page, the first table as
    /// placed under the header (info, close, the bigger logo, the timer) and the checkpoints' bar (three boosters and the
    /// chest), a tap's wind-up (the band drawn back, the ring on the tapped jar; the owner's word of 2026-12-14: no pull), the
    /// acorn striking a jar after the release (its flash and shards), the third table caving in mid-shot with something going
    /// off the table's back (the bar scrolled on), the next table on after the first one's passage (its checkpoint reached; the passage itself 453–457,
    /// SlingshotPassageFrames.cs), the last table as placed
    /// and a big collapse on it mid-shot with its combo (the bar at its last window, the chest next), and the How to play
    /// card. Frame 373 is the volumes' sheet (SlingshotPhysicsItemsFrame.cs), frame 376 the skins pilot's (the owner's jar
    /// pictures, SlingshotPhysicsSkinsFrame.cs). The mid-shot frames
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
                Expect(Shows(p, PlaytestText.T("minigame.slingshot.bubble")), "Home shows the slingshot's bubble");
                Tap(p, HomeScreen.BubbleBox(Regions(p), app, "minigame:slingshot"));
                Run(app, p, 0.2f);
                Expect(app.IsOpen(Overlay.MiniGamePhysics) && !app.IsOpen(Overlay.MiniGame), "the bubble opens Slingshot+");
                return app;
            }

            // The bar's window now: the first booster shown, settled.
            float Offset(DesignApp app)
            {
                SlingshotPhysicsSession s = app.SlingshotPhysics;
                return s.Checkpoints.Offset(s.Game.Stage, app.Now - s.StageAt);
            }

            // The boosters shown in full on the bar now, and their slots drawn.
            void ExpectWindow(DesignApp app, SkiaPainter p, int first)
            {
                SlingshotPhysicsCheckpoints bar = app.SlingshotPhysics.Checkpoints;
                Expect(Math.Abs(Offset(app) - first) < 1e-4f, "the bar's window starts at checkpoint " + (first + 1) + " (" + Offset(app) + ")");
                int[] shown = Enumerable.Range(0, bar.Steps).Where(k => bar.Opacity(k, first) > 0.99f).ToArray();
                Expect(shown.SequenceEqual(Enumerable.Range(first, SlingshotPhysicsCheckpoints.Window)), "two checkpoints show between the bar's start and the chest: " + string.Join(", ", shown));
                foreach (int k in shown)
                {
                    string? booster = bar.All[k].Booster;
                    Expect(booster == null ? p.Slots.Contains("currency.petal") : p.Slots.Contains("booster." + booster), "checkpoint " + (k + 1) + "'s reward is drawn (" + (booster ?? "coins") + ")");
                }

                Expect(p.Slots.Contains("ui.minigame.progress") && p.Slots.Contains("ui.minigame.checkpoint") && p.Slots.Contains("ui.minigame.chest"), "the bar, its checkpoints and the chest are drawn");
                Expect(bar.At(bar.Count - 1, Offset(app)) == 1f, "the chest at the bar's end");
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
                    app.SlingshotPhysics.Next(app.Now);
                }

                Run(app, p, 1.2f);
                Expect(game.Stage == stage && !game.Busy && !game.StageCleared, "stage " + (stage + 1) + " at rest");
            }

            yield return new Fixture(367, "slingshot-physics-home", "Home with its one slingshot bubble (the owner's slingshot picture), opening Twig's Slingshot+ (the owner's word of 2026-12-14)", (p, data) =>
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Expect(Shows(p, PlaytestText.T("minigame.slingshot.bubble")), "the slingshot's bubble");
                Expect(HomeScreen.Bubbles(app, HomeScreen.Look(app)).Count(b => b.Key == "minigame:slingshot") == 1, "one slingshot bubble");
                Expect(HomeScreen.BubbleBox(Regions(p), app, "minigame:slingshot_physics").IsEmpty, "no second slingshot bubble");
                string picture = PainterBase.DecorPrefix + "bubble-slingshot";
                Expect(p.DrawnSprites.Contains(picture) == p.HasSprite(picture), "the owner's slingshot picture when the build carries it");
                Tap(p, HomeScreen.BubbleBox(Regions(p), app, "minigame:slingshot"));
                Run(app, p, 0.2f);
                Expect(app.IsOpen(Overlay.MiniGamePhysics) && !app.IsOpen(Overlay.MiniGame), "the bubble opens Slingshot+, never the precomputed page");
                Expect(app.Back() && app.Overlays.Count == 0, "back to Home");
                RunTo(app, p, 1.5f);
            });

            yield return new Fixture(368, "slingshot-physics-page", "Twig's Slingshot+: the header (info, close, the owner's logo bigger, the timer under it), the checkpoints' bar (three boosters, the chest at its end), the first table, the jam shop, as placed, two rows of jars deep, in volumes, the garden's ground in front, the owner's Twig with his slingshot and the owner's sack of acorns (2) on the bottom, no reward card", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotRegions r = Page(p);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(p.DrawnSprites.Contains(SlingshotPhysicsScreen.Logo) || Shows(p, PlaytestText.T("minigame.slingshot_physics.title")), "the owner's logo, or the title sign while it is missing");
                Expect(p.HasSprite(SlingshotPhysicsScreen.Logo) == p.DrawnSprites.Contains(SlingshotPhysicsScreen.Logo), "the logo shows when the build carries it");
                Expect(r.Title.Width >= p.U(480f), "the logo about 1.5 times its first width (" + r.Title.Width + ")");
                Expect(r.Info.Right < r.Title.Left && r.Title.Right < r.Back.Left && r.Info.CenterX < r.Back.CenterX, "info at the top left, close at the top right, the logo between");
                Expect(new[] { r.Info, r.Back, r.Title, r.Timer, r.Bar }.All(b => b.Within(safe)), "the header and the bar in the safe area");
                Expect(!r.Timer.Overlaps(r.Info) && !r.Timer.Overlaps(r.Back) && !r.Timer.Overlaps(r.Bar), "the timer clear of the buttons and the bar");
                Expect(p.Slots.Contains("ui.info.round") && p.Slots.Contains("ui.close.round") && p.Slots.Contains("ui.offer.timer"), "the info button, the round close and the timer");
                Expect(!p.Slots.Contains("ui.minigame.bar"), "no table groove any more");
                ExpectWindow(app, p, 0);
                // The owner's word of 2026-12-15: no reward card (the bar says it), the bar 40 % taller with each reward's count on
                // its icon, the acorns a stack by the slingshot with their count on it, two to start, the owner's Twig picture.
                Expect(!p.Slots.Contains("ui.minigame.reward"), "no reward card");
                Expect(Math.Abs(r.Bar.Height - p.U(SlingshotPhysicsLook.BarHeight)) < 1f && SlingshotPhysicsLook.BarHeight >= 1.39f * 120f, "the bar 40 % taller than it was");
                Expect(Shows(p, SlingshotPhysicsScreen.CountText(app.SlingshotPhysics.Checkpoints.All[0].Reward)), "the first checkpoint's count on its icon (" + SlingshotPhysicsScreen.CountText(app.SlingshotPhysics.Checkpoints.All[0].Reward) + ")");
                Expect(Shows(p, SlingshotPhysicsScreen.CountText(app.SlingshotPhysics.Checkpoints.All[1].Reward)), "the next checkpoint's count on its icon");
                Expect(p.Slots.Contains("ui.minigame.acorns") && !Shows(p, PlaytestText.F("minigame.count", game.Acorns)), "the acorns' stack, no plaque");
                Expect(r.Acorns.Left > r.Sling.Right && r.Acorns.Bottom <= SlingshotPhysicsLook.Floor(r) + 1f && r.Acorns.Within(safe), "the stack at the slingshot's right on the page's bottom line");
                Expect(SlingshotPhysicsSession.TwigSling == null || p.DrawnSprites.Contains(SlingshotPhysicsSession.TwigSlingFrame(0)), "the owner's Twig with his slingshot when the build carries it");
                Expect(p.HasSprite(SlingshotPhysicsScreen.AcornSackPicture) == p.DrawnSprites.Contains(SlingshotPhysicsScreen.AcornSackPicture), "the owner's sack of acorns when the build carries it");
                Expect(SlingshotPhysicsSession.TwigSling is not { } twig || (!twig.Still && SlingshotPhysicsLook.TwigFrameBox(r, twig).Bottom > r.Acorns.Top), "the owner's frames of Twig (2026-12-16), standing on the bottom line");
                Expect(p.DrawnSprites.Contains(SlingshotPhysicsArt.Background) == p.HasSprite(SlingshotPhysicsArt.Background), "the owner's background behind the scene when the build carries it");
                Expect(!SlingshotPhysicsScreen.PictureTables && (SlingshotPhysicsScreen.TablePicture(p, game.Stage) is not { } table || !p.DrawnSprites.Contains(table.Name)), "the table as an object of the world (the owner's word of 2026-12-22), not his picture of one");
                Expect(SlingshotPhysicsGame.StartAcorns == 2 && Shows(p, PlaytestText.F("minigame.slingshot_physics.acorns", SlingshotPhysicsGame.StartAcorns)), "two acorns to start, their count on the stack");
                Expect(game.Items.Count == PhysicsItems.Stages[0].Pieces.Count && !game.Busy, "the first table's items stand at rest");
                Expect(game.Items.Count(i => i.Kind == PhysicsItemKind.Preserve) == 8 && game.Items.Select(i => MathF.Round(i.Z, 1)).Distinct().Count() >= 3, "the jam shop: jars of jam two high on a counter, row behind row");
                Expect((r.Cell * SlingshotPhysicsLook.TableWidth / p.Width) is float wide && wide <= SlingshotPhysicsLook.TableShare + 0.01f && wide >= (p.Height > p.Width * 2f ? SlingshotPhysicsLook.TableShare - 0.01f : 0.66f), "the table takes its share of the page's width (a little less on a short page)");
                Expect(app.Back() && app.Overlays.Count == 0, "the system back closes the page");
                Run(app, p, 0.2f);
                Tap(p, HomeScreen.BubbleBox(Regions(p), app, "minigame:slingshot"));
                Run(app, p, 0.4f);
                Expect(app.IsOpen(Overlay.MiniGamePhysics) && !app.IsOpen(Overlay.MiniGame), "it opens again, and not the other one");
                Tap(p, r.Back);
                Run(app, p, 0.2f);
                Expect(app.Overlays.Count == 0, "the round close closes the page, as back did");
                Tap(p, HomeScreen.BubbleBox(Regions(p), app, "minigame:slingshot"));
                Run(app, p, 0.4f);
                Expect(app.IsOpen(Overlay.MiniGamePhysics), "and it opens again");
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
                Expect(s.WindUp.Target is (float wu, float wv) && Math.Abs(wu - tu) < 1e-4f && Math.Abs(wv - tv) < 1e-4f, "taps during the wind-up leave its shot as it is");
                Expect(s.Taps.NextAimed(game) is (float nu, float nv) && Math.Abs(nu - (PhysicsView.Mid + 1.5f)) < SlingshotPhysicsLook.TapReach + 0.01f && Math.Abs(nv - 1f) < SlingshotPhysicsLook.TapReach + 0.01f, "the one on another thing is the next shot, its ring shown at once");
                Run(app, p, s.WindUp.ReleaseSeconds * 0.35f);
                float draw = s.WindUp.Draw(app.Now);
                Expect(s.WindUp.Winding && !game.Busy && game.Acorns == SlingshotPhysicsGame.StartAcorns, "still winding up, nothing shot");
                Expect(s.WindUp.Animation != null || (draw > 0.3f && draw < 0.95f), "the band mid-pull (" + draw + ")");
                int frame = s.WindUp.Frame(app.Now);
                Expect(s.WindUp.Animation is not { Still: false } twig || (frame > 0 && frame < twig.ReleaseFrame && p.DrawnSprites.Contains(SlingshotPhysicsSession.TwigSlingFrame(frame))), "the owner's frame mid-pull drawn (" + frame + ")");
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

            yield return new Fixture(371, "slingshot-physics-knock", "Twig's Slingshot+: the third table, the two stands, coming down mid-shot, things tumbling in depth and one going over a table's back", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                ToStage(app, p, 2);
                (float u, float v, float after) = Spectacle(2, OffTheBack);
                Expect(app.SlingshotPhysics.FireAt(u, v), "the shot is fired");
                RunPastHit(app, p, after);
                Expect(game.Busy && game.Items.Count(i => i.Moving) >= 2, "things are still moving");
                ExpectWindow(app, p, app.SlingshotPhysics.Checkpoints.First(2));
            });

            yield return new Fixture(372, "slingshot-physics-next", "Twig's Slingshot+: the first table shot empty, and the next one on after the passage (the owner's word of 2026-12-23): no card and no button between them, the checkpoint reached with its check, \"Stage 2/6\", the pyramid taking taps; the card stays after the last table alone", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotRegions r = Page(p);
                SlingshotPhysicsSession s = app.SlingshotPhysics;
                SlingshotPhysicsGame game = s.Game;
                Box scene = SlingshotPhysicsLook.ShelvesArea(r), bar = SlingshotBarTap(p, r);
                Expect(Takes(p, scene) && Takes(p, bar), "the scene and the bar take taps before");
                ShootEmpty(app, p);
                int acorns = game.Acorns;
                Expect(s.PassageFrom == 0 && !Shows(p, PlaytestText.T("minigame.slingshot_physics.cleared")) && !Shows(p, PlaytestText.T("minigame.slingshot_physics.next")), "no card and no button after the first table");
                Expect(!Takes(p, scene) && !Takes(p, bar), "in the passage the scene and the bar take no taps");
                SlingshotPassageTimes times = s.PassageTimes;
                ToSlingshotPassage(app, p, times.GoOnAt - 0.03f);
                Expect(game.Stage == 0, "the first table still while the next one comes up");
                ToSlingshotPassage(app, p, times.GoOnAt + 0.02f);
                Expect(game.Stage == 1 && !game.StageCleared && game.Items.Count == PhysicsItems.Stages[1].Placements.Count, "the second table on, behind the target");
                Tap(p, r.Info);
                Run(app, p, 0.1f);
                Expect(app.IsOpen(Overlay.Explainer) && app.Back() && !app.IsOpen(Overlay.Explainer), "the info button works in the passage");
                p.Slots.Clear();
                ToSlingshotPassage(app, p, times.Ends + 0.05f);
                p.Slots.Clear();
                Run(app, p, 0.1f);
                Expect(game.Stage == 1 && s.Passage(app.Now) == null && s.PassageWorld == null && game.Acorns == acorns, "once, no acorn spent, and the passage is over");
                Expect(Shows(p, SlingshotPhysicsScreen.StageText(1, s.Checkpoints.Count)) && Takes(p, scene) && Takes(p, bar), "Stage 2/6, everything taking taps");
                SlingshotPhysicsCheckpoints all = s.Checkpoints;
                Expect(SlingshotPhysicsCheckpoints.Reached(0, game.Stage, game.StageCleared) && !SlingshotPhysicsCheckpoints.Reached(1, game.Stage, game.StageCleared), "the first checkpoint reached, the next not yet");
                Expect(!p.HasSprite(PainterBase.DecorPrefix + OwnerPictures.CheckRound) || p.Slots.Contains("ui.check.round"), "the check on it");
                Expect(!Shows(p, SlingshotPhysicsScreen.CountText(all.All[0].Reward)), "its count gone");

                // A page closed as the table was emptied and opened a minute later: the next table is on, once, and nothing sounds late.
                var heard = new List<SoundCue>();
                var other = new SlingshotPhysicsSession();
                EmptyTable(other);
                other.Pass(1f, covered: true);
                Expect(other.PassageFrom < 0 && other.PassageDue, "the passage waits while something lies over the page");
                other.Pass(1f);
                Expect(other.PassageFrom == 0 && other.Game.Stage == 0 && other.Passage(1f) is < 0f, "then it begins");
                other.Pass(61f);
                other.PassageSounds(61f, heard.Add);
                Expect(other.Game.Stage == 1 && other.Passage(61f) == null && heard.Count == 0, "the next table after a long absence, silent");
                for (int i = 0; i < 5; i++)
                {
                    other.Pass(62f + i);
                }

                Expect(other.Game.Stage == 1, "and only the next one");

                // Out of the second table: each of its sounds once, the first checkpoint's check kept until the reward lands, and the second takes its own
                // then, also on a page opened again just before that, whose fill has not run yet.
                foreach (float opened in new[] { 0f, 0.35f })
                {
                    var bars = new SlingshotPhysicsSession();
                    bars.Show(1);
                    bars.Fill.Shown(1f, 0f);
                    EmptyTable(bars);
                    bars.Pass(5f);
                    heard.Clear();
                    SlingshotPassageTimes own = bars.PassageTimes;
                    for (float now = 5f + SlingshotPassage.Hold + opened; bars.Passage(now) is float at; now += 1f / 60f)
                    {
                        bars.Pass(now);
                        bars.PassageSounds(now, heard.Add);
                        ProgressBarState state = SlingshotPhysicsScreen.PassageBar(bars, at, now);
                        bool landed = at >= own.LandAt;
                        Expect(state.Reached == (landed ? 2 : 1) && (landed || state.CheckScale == 1f), "the checkpoint reached and its check at " + at + ", opened at " + opened);
                    }

                    Expect(bars.Game.Stage == 2 && heard.SequenceEqual(new[] { SoundCue.Key, SoundCue.Tap, SoundCue.Dig, SoundCue.Clear, SoundCue.Refused, SoundCue.Refused }), "the reward's landing, the ropes, the earth, the blow, the first and the last load: " + string.Join(", ", heard));
                    bars.Game.Dispose();
                }

                // After the last table no passage: its card, once everything has landed.
                other.Show(PhysicsItems.Stages.Count - 1);
                EmptyTable(other);
                other.Pass(100f);
                Expect(!other.PassageDue && other.PassageFrom < 0 && other.Cleared(), "the last table's card, no passage");
                other.Game.Dispose();
            });

            yield return new Fixture(374, "slingshot-physics-last", "Twig's Slingshot+: the last table, the castle, as placed: a keep with a gate full of jam between its towers", (p, data) =>
            {
                DesignApp app = Open(p, data);
                ToStage(app, p, PhysicsItems.Stages.Count - 1);
                SlingshotPhysicsCheckpoints bar = app.SlingshotPhysics.Checkpoints;
                ExpectWindow(app, p, Math.Max(0, bar.Steps - SlingshotPhysicsCheckpoints.Window));
                Expect(Enumerable.Range(0, bar.Steps).All(k => SlingshotPhysicsCheckpoints.Reached(k, app.SlingshotPhysics.Game.Stage, false)), "every checkpoint before the chest reached, the chest next");
                Expect(p.Slots.Contains("ui.minigame.chest") && !p.Slots.Contains("ui.minigame.reward"), "the chest at the bar's end, no reward card");

                // Play again (a page of its own, so this one stays on the castle) keeps the acorns the player still has.
                var again = new SlingshotPhysicsSession();
                again.Game.AddAcorns(7);
                int left = again.Game.Acorns;
                again.Restart(app.Now);
                Expect(again.Game.Acorns == left && again.Game.Stage == 0, "a new round keeps the acorns left of the one before");
                again.Game.Dispose();
            });

            yield return new Fixture(375, "slingshot-physics-collapse", "Twig's Slingshot+: a big collapse on the last table mid-shot, the castle coming down with what stood on it, and its combo counting over the table", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
                int last = PhysicsItems.Stages.Count - 1;
                ToStage(app, p, last);
                (float u, float v, float after) = Spectacle(last, Collapse);
                Expect(app.SlingshotPhysics.FireAt(u, v), "the shot is fired");
                RunPastHit(app, p, after);
                Expect(game.Hits.Count > 0 && game.Items.Count(i => i.Moving) >= 3, "the shot brings things down");
                int broken = game.Hits.Count(h => h.Took);
                Expect(broken >= SlingshotPhysicsLook.ComboFrom, "three or more gone in one shot");
                Expect(Shows(p, PlaytestText.F("minigame.slingshot_physics.combo", broken)), "the combo pops over the table");
                ExpectWindow(app, p, Math.Max(0, app.SlingshotPhysics.Checkpoints.Steps - SlingshotPhysicsCheckpoints.Window));
            });

            yield return new Fixture(377, "slingshot-physics-info", "Twig's Slingshot+: the How to play card over the page (the owner's word of 2026-12-14; the header's info button opens the explainer since 2026-12-15, frames 450–452, and the card is kept for comparison)", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotRegions r = Page(p);
                Run(app, p, 0.3f);
                app.OpenSlingshotInfo();
                Run(app, p, 0.5f);
                Expect(app.IsOpen(Overlay.MiniGameInfo) && app.IsOpen(Overlay.MiniGamePhysics), "the card opens over the page");
                Expect(Shows(p, PlaytestText.T("minigame.slingshot_physics.info.title")) && Shows(p, PlaytestText.T("minigame.slingshot_physics.info.ok")), "How to play, and Got it");
                foreach (string key in new[] { "minigame.slingshot_physics.info.pop", "minigame.slingshot_physics.info.solid" })
                {
                    string first = PlaytestText.T(key).Split(' ')[0];
                    Expect(p.Texts.Any(t => t.Text.StartsWith(first, StringComparison.Ordinal)), "the card says " + key);
                }

                Expect(p.Slots.Contains("ui.minigame.info") && p.Slots.Contains("ui.minigame.slingshot_physics"), "the card over the page, the page still drawn under it");
                Expect(app.Back() && app.IsOpen(Overlay.MiniGamePhysics) && !app.IsOpen(Overlay.MiniGameInfo), "the system back closes the card, the page stays");
                Run(app, p, 0.3f);
                app.OpenSlingshotInfo();
                Run(app, p, 0.5f);
                Expect(app.IsOpen(Overlay.MiniGameInfo), "it opens again");
                Tap(p, r.Back);
                Run(app, p, 0.2f);
                Expect(app.IsOpen(Overlay.MiniGameInfo), "the page's close does nothing under the card");
                Run(app, p, 0.5f);
            });

            yield return new Fixture(378, "slingshot-physics-quick", "Twig's Slingshot+: shots over each other (the owner's word of 2026-12-22, about a second between them): the third acorn in the air while what the first two struck still falls, the next thing tapped already in its ring", (p, data) =>
            {
                DesignApp app = Open(p, data);
                ToStage(app, p, 3);
                SlingshotRegions r = Page(p);
                SlingshotPhysicsSession s = app.SlingshotPhysics;
                SlingshotPhysicsGame game = s.Game;
                game.AddAcorns(4);
                int left = game.Acorns;
                var random = new Random(3);
                void TapOne()
                {
                    (float u, float v) = SlingshotPhysicsBot.Casual(game, random, standing: true);
                    (float x, float y) = SlingshotPhysicsLook.ToScreen(r, u, v);
                    Tap(p, Box.FromCenter(x, y, 2f, 2f));
                }

                TapOne();
                for (int shot = 1; shot <= 2; shot++)
                {
                    Run(app, p, 0.7f);
                    Expect(game.Busy && !s.WindUp.Winding, "shot " + shot + " is at work");
                    TapOne();
                    Expect(s.WindUp.Next != null, "a tap before Twig is ready is kept");
                    Run(app, p, 0.27f);
                    Expect(s.WindUp.Next == null && s.WindUp.Winding && game.Busy, "and winds up by itself nine tenths of a second after the one before, whatever still falls");
                }

                for (int f = 0; f < 60 && game.Shots.Count < 3; f++)
                {
                    Run(app, p, 1f / 60f);
                }

                TapOne();
                Run(app, p, 1f / 15f);
                Expect(game.Shots.Count == 3 && game.Flying && game.Acorns == left - 3, "three shots over each other, the third acorn in the air");
                Expect(s.WindUp.Next != null && p.Slots.Contains("ui.minigame.aim"), "the fourth tapped already, its ring shown");
                Expect(game.Items.Count(i => i.Moving) >= 2, "things still moving");
            });

            foreach (Fixture f in SlingshotPassages(content))
            {
                yield return f;
            }

            foreach (Fixture f in SlingshotPhysicsExplainer(content))
            {
                yield return f;
            }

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
        /// more for those already far from where they stood (the structure coming down, not one cup tipping), the breaks
        /// of the last half second, at least <see cref="BigCollapse"/> gone in all, best a little after the strike.
        /// </summary>
        private static float Collapse(SlingshotPhysicsGame game, float after)
        {
            int broken = 0;
            float lastBreak = float.MinValue;
            foreach (PhysicsHit hit in game.Hits.Where(h => h.Took))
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

            float broke = game.Hits.Count(h => h.Took && game.Time - h.At < 0.5f);
            return moving + broke + (after >= 0.5f && after <= 1.4f ? 2f : 0f) - (broken < BigCollapse ? 50f : 0f);
        }

        /// <summary>The things gone from which a collapse is a big one (the tables' best shots take fifteen and more).</summary>
        private const int BigCollapse = 8;
    }
}
