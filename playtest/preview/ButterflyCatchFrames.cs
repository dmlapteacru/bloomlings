using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;
using SkiaSharp;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Butterfly Catch (the owner's Butterfly_Catch.zip and his flight brief "Полёт A+" of 2026-12-19; the addendum's game 16
    /// B; frames 670–680): Home's butterfly bubble opening the page, the first meadow in flight, the aim held over a butterfly,
    /// a catch flying to the goal, two in one net with the group bonus, a bee in the net freeing the catch, no nets left, the
    /// passage to the next meadow, the end, the explainer, and the six colours' wings at their narrowest and on turns;
    /// <c>--butterfly-motion</c> writes a play's video frames and <c>--butterfly-bench</c> measures the flight (A+ against the
    /// demo's periodic loop) with fifteen insects at 60 and 30 frames a second.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> ButterflyCatch(ContentSet content)
        {
            DesignApp App(string data)
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
                CloseAll(app);
                return app;
            }

            ReferenceHomeRegions Home(SkiaPainter p) => ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));

            DesignApp Open(SkiaPainter p, string data)
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Tap(p, HomeScreen.BubbleBox(Home(p), app, "minigame:butterfly"));
                Run(app, p, 0.5f);
                Expect(app.IsOpen(Overlay.MiniGameButterfly), "the butterfly bubble opens Butterfly Catch");
                return app;
            }

            yield return new Fixture(670, "butterfly-home", "Home with Butterfly Catch's bubble (the owner's butterflies by a net) at the left under Ladybug Match, opening the game", (p, data) =>
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Expect(Shows(p, PlaytestText.T("minigame.butterfly.bubble")), "the butterfly bubble");
                string picture = PainterBase.DecorPrefix + OwnerPictures.ButterflyBubble;
                Expect(p.DrawnSprites.Contains(picture) == p.HasSprite(picture), "the owner's bubble when the build carries it");
                Box bubble = HomeScreen.BubbleBox(Home(p), app, "minigame:butterfly");
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(bubble.Width > 0f && bubble.Within(safe), "in the safe area");
                Tap(p, bubble);
                Run(app, p, 0.5f);
                Expect(app.IsOpen(Overlay.MiniGameButterfly), "the bubble opens the game");
                Expect(app.Back() && app.Overlays.Count == 0, "back to Home");
                RunTo(app, p, 1.5f);
            });

            yield return new Fixture(671, "butterfly-meadow", "Butterfly Catch's first meadow: the owner's night valley, his plank with the title, back and (i), the bar with two purple chests and the red one, Meadow 1 with its butterfly and 0/4, four butterflies and a bee in flight, the tray with ×12 nets, the game's circle net on his handle glowing and the long net next", (p, data) =>
            {
                DesignApp app = Open(p, data);
                Run(app, p, 2.5f);
                ButterflyCatchSession s = app.Butterfly;
                ButterflyRegions r = ButterflyCatchScreen.Regions(p);
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(new[] { r.Header, r.Back, r.Info, r.Track, r.Goal, r.StockPill, r.Net, r.NextNet }.All(b => b.Within(safe.Inset(-1f))), "the controls in the safe area");
                foreach (string picture in new[] { ButterflyCatchScreen.Background, ButterflyCatchScreen.Body, ButterflyCatchScreen.Ui("header"), ButterflyCatchScreen.Ui("tray"), ChestOpeningView.Purple, ChestOpeningView.Red, ButterflyCatchScreen.Handle, ButterflyCatchScreen.Bee("calm-body"), ButterflyCatchScreen.Bee("wing") })
                {
                    Expect(p.DrawnSprites.Contains(picture) == p.HasSprite(picture), "the owner's " + picture + " when the build carries it");
                }

                Expect(s.Game.Meadow == 0 && s.Game.Butterflies == 4 && s.Game.Insects.Count(i => i.Bee) == 1, "four butterflies and a bee");
                Expect(Shows(p, PlaytestText.F("minigame.butterfly.meadow", 1)) && Shows(p, PlaytestText.F("minigame.butterfly.count", 0, 4)), "Meadow 1, 0/4");
                Expect(Shows(p, PlaytestText.F("minigame.butterfly.nets", ButterflyCatchGame.StartNets)) && Shows(p, PlaytestText.T("minigame.butterfly.next")), "×12 nets and the next one");
                Expect(s.Game.Net == ButterflyNets.At(0) && s.Game.NextNet == ButterflyNets.At(1) && ButterflyNets.Queue.Count == 12, "the twelve nets' queue");
                Expect(Enumerable.Range(0, s.Game.Insects.Count).All(id => s.Motion.Pose(id).State == ButterflyState.Flying), "all in flight");
                Expect(p.Slots.Contains("ui.minigame.butterfly.shadow") && p.Slots.Contains("ui.minigame.butterfly.glow"), "their shadows, the net's glow");
                Expect(app.Back() && app.Overlays.Count == 0, "the system back closes it");
                Expect(s.Game.Meadow == 0 && s.Game.Nets == ButterflyCatchGame.StartNets, "the meadow kept");
                app.OpenButterfly();
                Run(app, p, 0.2f);
            });

            yield return new Fixture(672, "butterfly-throw", "A tap throws at once (the owner's word of 2026-12-19, no hold): the circle net flying up out of the tray in an arc, larger near its top, its shadow on the meadow under it; the long net already in the hand", (p, data) =>
            {
                DesignApp app = Open(p, data);
                Run(app, p, 1f);
                ButterflyCatchSession s = app.Butterfly;
                ButterflyThrow(p, app, ButterflyAimAt(p, app, (butterflies, bees) => butterflies >= 1 && bees == 0), land: false);
                Expect(s.Game.Thrown == 1 && s.Game.Nets == ButterflyCatchGame.StartNets - 1, "the tap threw a net");
                Expect(!s.LastShot!.Landed, "its catch decided only where it lands");
                RunShot(app, p, s, ButterflyNetThrow.FlightSeconds * 0.55f);
                Expect(p.Slots.Contains("ui.minigame.butterfly.net") && s.LastShot!.Time(s.Clock) >= 0f, "the net in the air");
            });

            yield return new Fixture(673, "butterfly-snap", "A catch: the net landed on a butterfly and is squeezing shut over it with a twist, half its size and fading, the butterfly squeezed in under the mesh, struggling", (p, data) =>
            {
                DesignApp app = Open(p, data);
                Run(app, p, 1f);
                ButterflyCatchSession s = app.Butterfly;
                ButterflyThrow(p, app, ButterflyAimAt(p, app, (butterflies, bees) => butterflies == 1 && bees == 0));
                Expect(s.Outcome.Result == ButterflyThrowResult.Caught && s.Game.Caught == 1, "caught");
                Expect(s.LastShot!.Kind == NetThrowKind.Caught, "a catch's net");
                RunShot(app, p, s, ButterflyNetThrow.ClosedAt - (ButterflyNetThrow.CloseSeconds * 0.15f));
                int caught = s.LastShot.Ids[0];
                Expect(s.Motion.Pose(caught).State == ButterflyState.Caught && s.Motion.Pose(caught).InNet, "the butterfly held under the squeezing net");
            });

            yield return new Fixture(674, "butterfly-to-bar", "Two butterflies in one net: the net squeezed to nothing with a pop, both burst out of its point in arcs to the bar, +10 bonus! over it", (p, data) =>
            {
                DesignApp app = Open(p, data);
                ButterflyCatchSession s = app.Butterfly;
                ButterflyThrow(p, app, ButterflyAimAt(p, app, (butterflies, bees) => butterflies == 2 && bees == 0, 90f));
                Expect(s.Outcome.Result == ButterflyThrowResult.Caught && s.Outcome.Caught == 2 && s.Outcome.Bonus == ButterflyCatchGame.BonusPerExtra, "a pair with its bonus");
                Expect(s.Game.BonusCoins == s.Outcome.Bonus, "the bonus kept (shown, not credited)");
                RunShot(app, p, s, ButterflyNetThrow.LeaveAt(1) + 0.12f);
                Expect(s.LastShot!.Ids.Take(s.LastShot.Count).All(id => s.Motion.Pose(id).State == ButterflyState.Caught && !s.Motion.Pose(id).InNet), "both on their way to the bar");
                Expect(Shows(p, PlaytestText.F("minigame.butterfly.bonus", s.Outcome.Bonus)), "+10 bonus!");
            });

            yield return new Fixture(681, "butterfly-landed", "The pair landed in the bar: its head glowing, the bar filled toward Meadow 1's chest, 2/4 on the goals' plaque, the goal's butterfly popping", (p, data) =>
            {
                DesignApp app = Open(p, data);
                ButterflyCatchSession s = app.Butterfly;
                ButterflyThrow(p, app, ButterflyAimAt(p, app, (butterflies, bees) => butterflies == 2 && bees == 0, 90f));
                RunShot(app, p, s, ButterflyNetThrow.ArriveAt(1) + 0.08f);
                Expect(s.Landed == 2 && s.Clock - s.ArrivedAt < ButterflyCatchLook.ArriveGlowSeconds, "both landed, the head glowing");
                Expect(Shows(p, PlaytestText.F("minigame.butterfly.count", 2, 4)), "2/4");
            });

            yield return new Fixture(675, "butterfly-bee", "A bee in the net: it closed part way shaking and burst open, the butterflies under it fleeing, the bee angry, A bee! The catch flew off in red, the net spent", (p, data) =>
            {
                DesignApp app = Open(p, data);
                ButterflyCatchSession s = app.Butterfly;
                ButterflyThrow(p, app, ButterflyAimAt(p, app, (butterflies, bees) => butterflies >= 1 && bees >= 1, 120f));
                Expect(s.Outcome.Result == ButterflyThrowResult.Freed && s.Outcome.Freed >= 1 && s.Game.Caught == 0 && s.Game.Nets == ButterflyCatchGame.StartNets - 1, "a bee frees the whole catch (the owner's word), the net spent");
                Expect(s.LastShot!.Kind == NetThrowKind.Freed, "a bee's net");
                RunShot(app, p, s, ButterflyNetThrow.BurstAt - 0.1f);
                Expect(s.LastShot.Ids.Take(s.LastShot.Count).All(id => s.Motion.Pose(id).InNet), "all held under it until it bursts");
                RunShot(app, p, s, ButterflyNetThrow.BurstAt + 0.14f);
                int bee = s.LastShot.Ids.Take(s.LastShot.Count).First(id => s.Game.Insects[id].Bee);
                Expect(s.Motion.Pose(bee).Angry && !s.Motion.Pose(bee).InNet, "the bee out and angry");
                Expect(Shows(p, PlaytestText.T("minigame.butterfly.bee")), "the bee's warning");
            });

            yield return new Fixture(676, "butterfly-empty", "No nets left: the stock at ×0 shaking with its green plus, the tray empty, Tap the nets for 10 more; a tap on the stock gives ten (the prototype's test)", (p, data) =>
            {
                DesignApp app = Open(p, data);
                ButterflyCatchSession s = app.Butterfly;
                void ThrowAll()
                {
                    while (s.Game.Nets > 0)
                    {
                        ButterflyThrow(p, app, ButterflyAimAt(p, app, (butterflies, bees) => butterflies == 0 && bees == 0, 30f));
                        Run(app, p, ButterflyNetThrow.NextThrowAt + 0.05f);
                    }
                }

                ThrowAll();
                Expect(s.Game.Nets == 0 && s.Game.Thrown == ButterflyCatchGame.StartNets && !s.Game.CanThrow, "every net thrown");
                ButterflyRegions r = ButterflyCatchScreen.Regions(p);
                Tap(p, r.StockPill);
                Run(app, p, 0.1f);
                Expect(s.Game.Nets == ButterflyCatchGame.TestNets, "ten more");
                ThrowAll();
                float nudged = s.EmptyAt;
                p.TouchDown(r.Meadow.CenterX, r.Meadow.CenterY);
                p.TouchUp(r.Meadow.CenterX, r.Meadow.CenterY);
                Expect(s.EmptyAt != nudged && s.Game.Nets == 0, "a tap with no net shakes the stock, nothing thrown");
                p.Texts.Clear();
                Run(app, p, 0.12f);
                Expect(Shows(p, PlaytestText.T("minigame.butterfly.empty")), "none left");
            });

            yield return new Fixture(677, "butterfly-passage", "The passage: the first meadow's four caught, its purple chest off the bar under Meadow 1 done!, opened by itself, its 50 coins seen over it, and only then the camera starting to pan to Meadow 2 (six butterflies, two bees)", (p, data) =>
            {
                DesignApp app = Open(p, data);
                ButterflyCatchSession s = app.Butterfly;
                ButterflyClearMeadow(p, app);
                Expect(s.PassageAt != ButterflyCatchSession.Never, "the passage starts once the last catch landed");
                SlingshotStage given = s.Game.Meadows[0].Reward;
                Run(app, p, ButterflyCatchLook.PanFrom - 0.05f - (s.Clock - s.PassageAt));
                Expect(given.Contents.All(reward => Shows(p, SlingshotPhysicsScreen.CountText(reward))) && p.Slots.Contains("ui.minigame.chest_opening.reward") && s.Game.Meadow == 0, "the meadow's chest open over what it gives before the page pans on (the owner's word of 2026-12-23 from the phone)");
                Expect(((Silence)app.Sound).Cues.TakeLast(2).SequenceEqual(new[] { SoundCue.Key, SoundCue.Clear }), "its lid and its count sound once");
                Run(app, p, ButterflyCatchLook.PanFrom + ((ButterflyCatchLook.PanTo - ButterflyCatchLook.PanFrom) * 0.45f) - (s.Clock - s.PassageAt));
                Expect(s.Game.Meadow == 1 && s.Leaving != null && s.Busy(s.Clock), "Meadow 2 sliding in, taps waiting");
                Expect(p.Slots.Contains("ui.minigame.butterfly.passage"), "the passage's banner");
                int nets = s.Game.Nets;
                Run(app, p, ButterflyCatchLook.PassageSeconds);
                Expect(!s.Busy(s.Clock) && s.Game.Nets == nets && s.Game.Butterflies == 6, "playable at once, no net spent");
                Run(app, p, 0.1f);
                s.Restart();
                Run(app, p, 2.5f);
                ButterflyClearMeadow(p, app);
                Run(app, p, ButterflyCatchLook.PanFrom + 0.12f - (s.Clock - s.PassageAt));
            });

            yield return new Fixture(678, "butterfly-final", "The end: every meadow cleared, the tray dropped away, the red chest leapt off the bar onto the grass and tapped open: its rewards, the meadow's flowers beside it, All butterflies caught! on the sign, Play again (tapped here first into a fresh first meadow, then all of it once more)", (p, data) =>
            {
                DesignApp app = Open(p, data);
                ButterflyCatchSession s = app.Butterfly;
                for (int round = 0; round < 2; round++)
                {
                    s.Game.AddNets(40);
                    for (int m = 0; m < s.Game.Meadows.Count; m++)
                    {
                        ButterflyClearMeadow(p, app);
                        Run(app, p, m + 1 < s.Game.Meadows.Count ? ButterflyCatchLook.PassageSeconds + 0.2f : 0.1f);
                    }

                    Expect(s.Game.AllDone && s.FinalAt != ButterflyCatchSession.Never, "all done");
                    OpenLastChest(app, p, s.Chest, () => s.Clock, s.LastGives, again: round == 0);
                    Expect(round > 0 || (s.Game.Meadow == 0 && s.FinalAt == ButterflyCatchSession.Never), "the first meadow again");
                    Run(app, p, round == 0 ? 2.5f : 0f);
                }
            });

            yield return new Fixture(679, "butterfly-explainer", "Butterfly Catch's explainer: the bar lit (every meadow opens a chest), the goals' plaque lit (catch every butterfly), the oval net (tap to throw, hold to aim), the current net lit and the next one (a throw costs a net), the bee's warning band", (p, data) =>
            {
                DesignApp app = Open(p, data);
                ButterflyRegions r = ButterflyCatchScreen.Regions(p);
                Tap(p, r.Info);
                Run(app, p, 4.5f);
                Expect(app.IsOpen(Overlay.Explainer) && p.Slots.Contains("ui.explainer"), "the (i) opens the explainer");
                ButterflyCatchSession s = app.Butterfly;
                ButterflyPose before = s.Motion.Pose(0);
                Run(app, p, 0.5f);
                ButterflyPose after = s.Motion.Pose(0);
                Expect(before.X == after.X && before.Y == after.Y, "the flight stops under the explainer");
            });

            yield return new Fixture(680, "butterfly-wings", "The six colours' wings: at the game's own size on a sharp turn (left column), then larger wide open, at their narrowest (0.52), on a soft turn (the inner wing ×0.85) and a sharp one (×0.65), each turned to its heading; the wings meet the body with no gap", (p, data) =>
            {
                p.BeginFrame();
                var screen = new Box(0f, 0f, p.Width, p.Height);
                ButterflyRegions r = ButterflyCatchLook.Page(screen, ScreenLayout.SafeArea(p.Width, p.Height, p.Insets));
                p.FillRect(screen, DesignTokens.Colors.ButterflyNightBottom);
                var widths = new (float L, float R, float Angle)[] { (0.52f, 0.52f * 0.65f, 2.2f), (1f, 1f, 0f), (0.52f, 0.52f, 0.5f), (0.52f, 0.52f * 0.85f, 1.6f), (0.52f, 0.52f * 0.65f, 2.6f) };
                float cellW = p.Width / 5f, cellH = (p.Height - p.Insets.Top - p.Insets.Bottom) / 6f;
                float big = Math.Min(cellW, cellH) * 0.86f / (ButterflyCatchLook.Canvas * r.K * ButterflyField.ButterflyScale);
                foreach (ButterflyColor color in Enum.GetValues(typeof(ButterflyColor)))
                {
                    for (int c = 0; c < widths.Length; c++)
                    {
                        float sx = (c + 0.5f) * cellW, sy = p.Insets.Top + (((int)color + 0.5f) * cellH);
                        var pose = new ButterflyPose
                        {
                            X = r.FieldX(sx),
                            Y = r.FieldY(sy),
                            Angle = widths[c].Angle,
                            Scale = c == 0 ? 1f : big,
                            LeftWidth = widths[c].L,
                            RightWidth = widths[c].R,
                            Alpha = 1f,
                            CatchScale = 1f,
                            State = ButterflyState.Flying,
                        };
                        ButterflyCatchScreen.DrawButterfly(p, r, color, pose);
                    }
                }

                Expect(p.DrawnSprites.Contains(ButterflyCatchScreen.Body) == p.HasSprite(ButterflyCatchScreen.Body), "the owner's body and wings when the build carries them");
            });

            yield return new Fixture(682, "butterfly-nets", "The game's twelve nets (the owner's word of 2026-12-19: \"many nets of different shapes, our own\"), each flat from straight above, in the queue's order: circle, long, triangle, heart, square, corner, star, oval, cross, hexagon, diamond, flower; the first row also on the tray's handle", (p, data) =>
            {
                p.BeginFrame();
                var screen = new Box(0f, 0f, p.Width, p.Height);
                p.FillRect(screen, DesignTokens.Colors.ButterflyNightBottom);
                ButterflyRegions r = ButterflyCatchLook.Page(screen, ScreenLayout.SafeArea(p.Width, p.Height, p.Insets));
                ButterflyCatchScreen.DrawNetSheet(p, r, new Box(0f, p.Insets.Top, p.Width, p.Height - p.Insets.Bottom));
                Expect(p.Slots.Contains("ui.minigame.butterfly.net"), "the nets drawn");
            });
        }

        /// <summary>A meadow point (field units) whose net holds what <paramref name="wanted"/> asks for (butterflies, bees), the flight run on until one shows.</summary>
        private static (float X, float Y) ButterflyAimAt(SkiaPainter p, DesignApp app, Func<int, int, bool> wanted, float seconds = 40f) =>
            ButterflyAimAtOrNull(p, app, wanted, seconds) ?? throw new InvalidOperationException("expected: a place for the net within " + seconds + " s of flight");

        private static (float X, float Y)? ButterflyAimAtOrNull(SkiaPainter p, DesignApp app, Func<int, int, bool> wanted, float seconds, Action? step = null)
        {
            ButterflyCatchSession s = app.Butterfly;
            var candidates = new List<(float X, float Y)>();
            for (float t = 0f; t <= seconds; t += Frame)
            {
                if (!s.Busy(s.Clock))
                {
                    candidates.Clear();
                    var flying = Enumerable.Range(0, s.Game.Insects.Count).Select(id => s.Motion.Pose(id)).Where(q => q.State == ButterflyState.Flying).ToList();
                    // Aimed ahead (the owner's word of 2026-12-20: the net decides where it lands, so a player leads a butterfly).
                    var ahead = flying.Select(q => ButterflyMotion.Ahead(q, ButterflyNetThrow.FlightSeconds)).ToList();
                    foreach ((float ax, float ay) in ahead)
                    {
                        candidates.Add((ax, ay));
                        foreach ((float bx, float by) in ahead)
                        {
                            candidates.Add(((ax + bx) / 2f, (ay + by) / 2f));
                        }
                    }

                    for (int gx = 1; gx < 8; gx++)
                    {
                        for (int gy = 1; gy < 10; gy++)
                        {
                            candidates.Add((ButterflyField.FlightLeft + ((ButterflyField.FlightRight - ButterflyField.FlightLeft) * gx / 8f), ButterflyField.FlightTop + ((ButterflyField.FlightBottom - ButterflyField.FlightTop) * gy / 10f)));
                        }
                    }

                    foreach ((float x, float y) in candidates)
                    {
                        if (!ButterflyField.InThrowArea(x, y))
                        {
                            continue;
                        }

                        // What it holds now and where it lands both as wanted (the curve may turn away from the straight look ahead).
                        IReadOnlyList<int> hits = s.AimHitsAtLanding(s.Game.Net, x, y);
                        int bees = hits.Count(id => s.Game.Insects[id].Bee);
                        IReadOnlyList<int> now = s.AimHits(s.Game.Net, x, y);
                        int beesNow = now.Count(id => s.Game.Insects[id].Bee);
                        if (wanted(hits.Count - bees, bees) && wanted(now.Count - beesNow, beesNow))
                        {
                            return (x, y);
                        }
                    }
                }

                if (step != null)
                {
                    step();
                }
                else
                {
                    Run(app, p, Frame);
                }
            }

            return null;
        }

        /// <summary>
        /// A tap on a meadow point (field units): the finger down there throws the net at once (spent at the tap), then lifts;
        /// with <paramref name="land"/> the page runs on until the net has landed and its catch is decided.
        /// </summary>
        private static void ButterflyThrow(SkiaPainter p, DesignApp app, (float X, float Y) at, bool land = true)
        {
            ButterflyRegions r = ButterflyCatchScreen.Regions(p);
            float x = r.ScreenX(at.X), y = r.ScreenY(at.Y);
            int thrown = app.Butterfly.Game.Thrown;
            p.TouchDown(x, y);
            Expect(app.Butterfly.Game.Thrown == thrown + 1, "a net thrown at the finger's touch");
            p.TouchUp(x, y);
            if (land)
            {
                RunShot(app, p, app.Butterfly, ButterflyNetThrow.FlightSeconds + (2f * Frame));
                Expect(app.Butterfly.LastShot!.Landed, "the net landed and its catch decided");
            }
        }

        /// <summary>Runs the page until the last net is <paramref name="t"/> seconds after its tap.</summary>
        private static void RunShot(DesignApp app, SkiaPainter p, ButterflyCatchSession s, float t)
        {
            float left = t - (s.Clock - s.LastShot!.At);
            if (left > 0f)
            {
                Run(app, p, left);
            }
        }

        /// <summary>Catches every butterfly of the meadow on, one net at a time, never with a bee.</summary>
        private static void ButterflyClearMeadow(SkiaPainter p, DesignApp app)
        {
            ButterflyCatchSession s = app.Butterfly;
            int meadow = s.Game.Meadow;
            for (int guard = 0; guard < 40 && !s.Game.MeadowDone; guard++)
            {
                if (s.Game.Nets < 2)
                {
                    s.Game.AddNets(10);
                }

                ButterflyThrow(p, app, ButterflyAimAt(p, app, (butterflies, bees) => butterflies >= 1 && bees == 0));
                Run(app, p, ButterflyNetThrow.NextThrowAt + 0.05f);
            }

            Expect(s.Game.Meadow == meadow && s.Game.MeadowDone, "the meadow cleared");
            for (int f = 0; f < 150 && s.PassageAt == ButterflyCatchSession.Never && s.FinalAt == ButterflyCatchSession.Never; f++)
            {
                Run(app, p, Frame);
            }
        }

        /// <summary>
        /// A play's video (<c>--butterfly-motion</c>): the first meadow in flight (turns, passes, glides, hovering), a finger
        /// tapped on a butterfly (the net flying, landing, snapping shut, the catch flying out into the bar), two in one net with
        /// the bonus, a bee's net bursting open, one more catch, as half-size PNG frames at 30 a second into
        /// <paramref name="folder"/>, every frame of the flight filmed.
        /// </summary>
        public static void ButterflyMotionVideo(ContentSet content, string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "butterfly-motion");
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            CloseAll(app);
            app.OpenButterfly();
            int n = 0;
            void Shoot(float seconds)
            {
                for (float t = 0f; t < seconds; t += Frame)
                {
                    Run(app, p, Frame);
                    using SKImage image = p.Snapshot();
                    using SKBitmap full = SKBitmap.FromImage(image);
                    using SKBitmap half = full.Resize(new SKImageInfo(540, 1170), new SKSamplingOptions(SKCubicResampler.Mitchell));
                    using SKData png = half.Encode(SKEncodedImageFormat.Png, 90);
                    File.WriteAllBytes(Path.Combine(folder, (n++).ToString("0000") + ".png"), png.ToArray());
                }
            }

            ButterflyCatchSession s = app.Butterfly;
            ButterflyRegions r = ButterflyCatchScreen.Regions(p);
            void Throw(string what, Func<int, int, bool> wanted, float after)
            {
                // The flight is filmed while the place is looked for (no cut in the video); a tap throws at once.
                (float X, float Y)? at = ButterflyAimAtOrNull(p, app, wanted, 60f, () => Shoot(Frame));
                if (at == null)
                {
                    Console.WriteLine("butterfly-motion: no place for " + what);
                    return;
                }

                int thrown = s.Game.Thrown;
                p.TouchDown(r.ScreenX(at.Value.X), r.ScreenY(at.Value.Y));
                p.TouchUp(r.ScreenX(at.Value.X), r.ScreenY(at.Value.Y));
                int tapped = n;
                Shoot(ButterflyNetThrow.FlightSeconds + (2f * Frame));
                Console.WriteLine($"butterfly-motion: {what} (frame {tapped:0000}): {(s.Game.Thrown > thrown ? s.Outcome.Result + ", caught " + s.Outcome.Caught + ", freed " + s.Outcome.Freed + ", bees " + s.Outcome.Bees : "not thrown")}");
                Shoot(after - ButterflyNetThrow.FlightSeconds);
            }

            Shoot(5f);
            Throw("one butterfly", (butterflies, bees) => butterflies == 1 && bees == 0, 2.2f);
            Shoot(1f);
            Throw("two in one net", (butterflies, bees) => butterflies >= 2 && bees == 0, 2.6f);
            Throw("a bee with the catch", (butterflies, bees) => butterflies >= 1 && bees >= 1, 2.4f);
            Throw("one more", (butterflies, bees) => butterflies >= 1 && bees == 0, 2.4f);
            Shoot(1f);

            // The last meadow's chaos on this meadow (the owner's word of 2026-12-20): sudden darts, a bee darting into a net
            // thrown near it, butterflies dodging.
            s.Motion.Chaos = 1f;
            s.Game.AddNets(5);
            Shoot(5f);
            ButterflyPose beePose = s.Motion.Pose(s.Game.Insects.First(i => i.Bee).Id);
            (float bx, float by) = ButterflyMotion.Ahead(beePose, 0.45f);
            bx = Math.Max(ButterflyField.FlightLeft + 80f, Math.Min(ButterflyField.FlightRight - 80f, bx));
            by = Math.Max(ButterflyField.FlightTop + 80f, Math.Min(ButterflyField.FlightBottom - 80f, by));
            int thrownBee = s.Game.Thrown;
            p.TouchDown(r.ScreenX(bx), r.ScreenY(by));
            p.TouchUp(r.ScreenX(bx), r.ScreenY(by));
            int tappedBee = n;
            Shoot(ButterflyNetThrow.FlightSeconds + (2f * Frame));
            Console.WriteLine($"butterfly-motion: full chaos, a net ahead of a bee (frame {tappedBee:0000}): {(s.Game.Thrown > thrownBee ? s.Outcome.Result + ", caught " + s.Outcome.Caught + ", freed " + s.Outcome.Freed + ", bees " + s.Outcome.Bees : "not thrown")}");
            Shoot(2.4f);
            Throw("full chaos: one more", (butterflies, bees) => butterflies >= 1 && bees == 0, 2.4f);
            Shoot(1f);
        }

        /// <summary>
        /// The flight's bench (<c>--butterfly-bench</c>, the brief's checks): fifteen insects (twelve butterflies and three bees)
        /// on one meadow, flown and drawn frame by frame by the A+ flight (<see cref="ButterflyMotion"/>) and by the demo's
        /// periodic loop (his preview's sines) through the same drawing, at 60 and 30 frames a second: the flight's and the
        /// drawing's time a frame, the managed bytes a frame allocated, the pictures made after the first frames (none: no
        /// texture a frame), and the same flight at 30 and 60 frames a second with a pause in the middle. Writes a report into
        /// <paramref name="folder"/> and returns false when a check fails.
        /// </summary>
        public static bool ButterflyBench(ContentSet content, string folder)
        {
            Directory.CreateDirectory(folder);
            var report = new StringBuilder();
            bool ok = true;
            void Check(bool condition, string what)
            {
                report.AppendLine((condition ? "PASS " : "FAIL ") + what);
                ok &= condition;
            }

            var meadow = new ButterflyMeadow(12, 3, 0x5EED, ButterflyMeadows.All[0].Reward);
            IReadOnlyList<ButterflyInsect> insects = ButterflyCatchGame.Layout(meadow);
            report.AppendLine($"Butterfly Catch flight bench: {insects.Count(i => !i.Bee)} butterflies and {insects.Count(i => i.Bee)} bees, 1080 × 2340, the draws recorded as on the phone (no CPU raster of the canvas).");
            report.AppendLine();
            // One untimed pass of everything first, so no row is measured on code the runtime has not optimized yet.
            foreach (int fps in new[] { 60, 30 })
            {
                BenchFlight(insects, aPlus: false, fps);
                BenchFlight(insects, aPlus: true, fps);
            }

            report.AppendLine("Run with DOTNET_TieredCompilation=0 (as --perf): every row after one untimed warm-up pass of all of them.");
            report.AppendLine();
            report.AppendLine("| Flight | fps | flight µs/frame | drawing ms/frame (median / 95th) | flight bytes/frame | flight + drawing bytes/frame | pictures made after warm-up |");
            report.AppendLine("|---|---|---|---|---|---|---|");
            foreach (int fps in new[] { 60, 30 })
            {
                foreach (bool aPlus in new[] { false, true })
                {
                    (double flightUs, double drawMedian, double draw95, double flightBytes, double bytes, long made) = BenchFlight(insects, aPlus, fps);
                    report.AppendLine($"| {(aPlus ? "A+ (ButterflyMotion)" : "before: the demo's periodic loop")} | {fps} | {flightUs:0.0} | {drawMedian:0.00} / {draw95:0.00} | {flightBytes:0} | {bytes:0} | {made} |");
                    Check(made == 0, $"{(aPlus ? "A+" : "before")} at {fps} fps: no picture made a frame after the first ones");
                    if (aPlus)
                    {
                        Check(flightBytes == 0, $"A+ at {fps} fps: the flight allocates nothing a frame");
                    }
                }
            }

            // The whole page as the phone draws it (its first meadow, A+): the page's C# work a frame and what it allocates.
            BenchPage(content, 60, butterflies: true);
            BenchPage(content, 60, butterflies: false);

            // Lucky Mushrooms' page beside it: what any page of the app costs a frame here (the preview's text drawing allocates).
            report.AppendLine();
            report.AppendLine("| Whole page (as the APK draws it) | fps | ms/frame (median / 95th) | bytes/frame | pictures made after warm-up |");
            report.AppendLine("|---|---|---|---|---|");
            foreach (int fps in new[] { 60, 30 })
            {
                foreach (bool butterflies in new[] { true, false })
                {
                    (double median, double p95, double bytes, long made) = BenchPage(content, fps, butterflies);
                    report.AppendLine($"| {(butterflies ? "Butterfly Catch (A+)" : "Lucky Mushrooms, for comparison")} | {fps} | {median:0.00} / {p95:0.00} | {bytes:0} | {made} |");
                    if (butterflies)
                    {
                        Check(made == 0, $"Butterfly Catch's page at {fps} fps makes no picture a frame after the first ones");
                    }
                }
            }

            // 30 against 60 frames a second, with a 2 s pause (no time passes) in the middle: the same flight.
            var at60 = new ButterflyMotion(insects);
            var at30 = new ButterflyMotion(insects);
            double worst = 0, worstAngle = 0;
            for (int f = 0; f < 60 * 20; f++)
            {
                at60.Update(1f / 60f);
                if (f % 2 == 1)
                {
                    at30.Update(1f / 30f);
                    if (f == 599)
                    {
                        for (int k = 0; k < 60; k++)
                        {
                            at30.Update(0f);
                        }
                    }

                    foreach (ButterflyInsect insect in insects)
                    {
                        ButterflyPose a = at60.Pose(insect.Id), b = at30.Pose(insect.Id);
                        worst = Math.Max(worst, Math.Sqrt(((a.X - b.X) * (a.X - b.X)) + ((a.Y - b.Y) * (a.Y - b.Y))));
                        double d = Math.Abs(a.Angle - b.Angle);
                        worstAngle = Math.Max(worstAngle, Math.Min(d, (2 * Math.PI) - d));
                    }
                }
            }

            // The page's own session: 20 s of flight at exactly 60 frames a second against frames of 15–18 ms (a phone's jitter)
            // with the page covered for 2 s halfway (the explainer, the app away): its clock and the flight stop, then go on.
            var even = new ButterflyCatchSession();
            var rough = new ButterflyCatchSession();
            float evenNow = 0f, roughNow = 0f;
            even.Advance(evenNow, true);
            rough.Advance(roughNow, true);
            while (even.Motion.Time < 20f)
            {
                evenNow += 1f / 60f;
                even.Advance(evenNow, true);
            }

            uint seed = 0x9E3779B9;
            bool paused = false;
            float pausedClock = 0f, pausedTime = 0f, afterPauseClock = 0f, afterPauseTime = 0f;
            while (rough.Motion.Time < even.Motion.Time - 1e-5f)
            {
                seed ^= seed << 13;
                seed ^= seed >> 17;
                seed ^= seed << 5;
                roughNow += 0.015f + (0.003f * (seed % 1000) / 1000f);
                if (!paused && rough.Motion.Time >= 10f)
                {
                    paused = true;
                    pausedClock = rough.Clock;
                    pausedTime = rough.Motion.Time;
                    for (int k = 0; k < 120; k++)
                    {
                        roughNow += 1f / 60f;
                        rough.Advance(roughNow, false);
                    }

                    afterPauseClock = rough.Clock;
                    afterPauseTime = rough.Motion.Time;
                }

                rough.Advance(roughNow, true);
            }

            double apart = 0;
            for (int id = 0; id < even.Game.Insects.Count; id++)
            {
                ButterflyPose a = even.Motion.Pose(id), b = rough.Motion.Pose(id);
                apart = Math.Max(apart, Math.Sqrt(((a.X - b.X) * (a.X - b.X)) + ((a.Y - b.Y) * (a.Y - b.Y))));
            }

            report.AppendLine();
            report.AppendLine($"The page's session, 20 s of flight at exactly 60 fps against 15–18 ms frames with a 2 s pause halfway: {apart:0.00} field units apart at the end (flight {even.Motion.Time:0.000} s against {rough.Motion.Time:0.000} s); during the pause the page's clock and the flight stood still ({pausedClock:0.000} → {afterPauseClock:0.000} s, {pausedTime:0.000} → {afterPauseTime:0.000} s).");
            Check(paused && pausedClock == afterPauseClock && pausedTime == afterPauseTime, "a covered page stops its clock and the flight");
            Check(apart < 8.0, "jittered frames with a pause fly the same routes as exact 60 fps (under 8 field units apart)");

            report.AppendLine();
            report.AppendLine($"20 s of flight at 60 and at 30 frames a second (the 30 one given 60 frames of no time on its 10th second): the farthest apart {worst:0.00} field units (a butterfly is about 170 wide), headings at most {worstAngle * 180 / Math.PI:0.0}° apart.");
            Check(worst < 6.0, "30 and 60 fps fly the same routes (under 6 field units apart)");
            Check(Math.Abs(at60.Time - at30.Time) < 1e-3, "a pause stops the flight's clock");
            File.WriteAllText(Path.Combine(folder, "butterfly-bench.md"), report.ToString());
            Console.WriteLine(report.ToString());
            return ok;
        }

        /// <summary>The whole page's frames for 10 s at <paramref name="fps"/>: the median and 95th frame time, bytes a frame, pictures made after the first 30 frames.</summary>
        private static (double Median, double P95, double Bytes, long Made) BenchPage(ContentSet content, int fps, bool butterflies)
        {
            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "butterfly-bench-" + fps);
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63), draw: false);
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            CloseAll(app);
            if (butterflies)
            {
                app.OpenButterfly();
            }
            else
            {
                app.OpenLucky();
            }

            float dt = 1f / fps;
            var times = new List<double>();
            long bytes = 0, made = 0;
            using var sampler = Environment.GetEnvironmentVariable("BUTTERFLY_ALLOCS") == "1" ? new Perf.AllocationSampler() : null;

            for (int f = 0; f < fps * 10; f++)
            {
                if (sampler != null)
                {
                    sampler.On = f >= 30;
                }

                var cacheBefore = SkiaPainter.PictureCacheStats;
                long allocated = GC.GetAllocatedBytesForCurrentThread();
                long start = Stopwatch.GetTimestamp();
                p.Now += dt;
                p.BeginFrame();
                app.Draw(p, dt);
                long end = Stopwatch.GetTimestamp();
                long after = GC.GetAllocatedBytesForCurrentThread();
                if (f >= 30)
                {
                    times.Add(PaintStats.Ms(end - start));
                    bytes += after - allocated;
                    made += SkiaPainter.PictureCacheStats.Misses - cacheBefore.Misses;
                }
            }

            if (sampler != null)
            {
                sampler.On = false;
                foreach (KeyValuePair<string, long> kv in sampler.Bytes.OrderByDescending(kv => kv.Value).Take(12))
                {
                    Console.WriteLine($"  allocs {kv.Key}: {kv.Value / 1024} KB");
                }
            }

            times.Sort();
            return (times[times.Count / 2], times[(int)(times.Count * 0.95)], bytes / (double)times.Count, made);
        }

        /// <summary>One flight model's frames: the flight's time, the drawing's time, the bytes a frame, the pictures made after the first 30 frames.</summary>
        private static (double FlightUs, double DrawMedian, double Draw95, double FlightBytes, double Bytes, long Made) BenchFlight(IReadOnlyList<ButterflyInsect> insects, bool aPlus, int fps)
        {
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63), draw: false);
            ButterflyRegions r = ButterflyCatchLook.Page(new Box(0f, 0f, p.Width, p.Height), ScreenLayout.SafeArea(p.Width, p.Height, p.Insets));
            var motion = new ButterflyMotion(insects);
            var poses = new ButterflyPose[insects.Count];
            float dt = 1f / fps, t = 0f;
            var draws = new List<double>();
            long flightTicks = 0, bytes = 0, flightBytes = 0, made = 0;
            int measured = 0;
            int frames = fps * 12;
            for (int f = 0; f < frames; f++)
            {
                bool warm = f >= 30;
                var cacheBefore = SkiaPainter.PictureCacheStats;
                long allocated = GC.GetAllocatedBytesForCurrentThread();
                long start = Stopwatch.GetTimestamp();
                t += dt;
                if (aPlus)
                {
                    motion.Update(dt);
                    for (int i = 0; i < insects.Count; i++)
                    {
                        poses[i] = motion.Pose(insects[i].Id);
                    }
                }
                else
                {
                    for (int i = 0; i < insects.Count; i++)
                    {
                        poses[i] = DemoPose(insects[i], i, t);
                    }
                }

                long mid = Stopwatch.GetTimestamp();
                long flown = GC.GetAllocatedBytesForCurrentThread();
                p.Now += dt;
                p.BeginFrame();
                ButterflyCatchScreen.DrawPoses(p, r, insects, poses);
                long end = Stopwatch.GetTimestamp();
                long after = GC.GetAllocatedBytesForCurrentThread();
                var cacheAfter = SkiaPainter.PictureCacheStats;
                if (warm)
                {
                    flightTicks += mid - start;
                    draws.Add(PaintStats.Ms(end - mid));
                    bytes += after - allocated;
                    flightBytes += flown - allocated;
                    made += cacheAfter.Misses - cacheBefore.Misses;
                    measured++;
                }
            }

            draws.Sort();
            return (PaintStats.Ms(flightTicks) * 1000.0 / measured, draws[draws.Count / 2], draws[(int)(draws.Count * 0.95)], flightBytes / (double)measured, bytes / (double)measured, made);
        }

        /// <summary>The demo's periodic loop (his preview's code): the anchor plus sines, the body swinging ±35°, both wings narrowed together.</summary>
        private static ButterflyPose DemoPose(ButterflyInsect insect, int i, float t)
        {
            float u = (t * (insect.Bee ? 1.12f : 0.61f)) + (i * 2.32f);
            var pose = new ButterflyPose
            {
                X = insect.X + (47f * (float)Math.Sin(u)),
                Y = insect.Y + (55f * (float)Math.Cos(u * 0.86f)),
                Scale = 1f,
                Alpha = 1f,
                CatchScale = 1f,
                State = ButterflyState.Flying,
            };
            if (insect.Bee)
            {
                pose.FacingLeft = Math.Cos(u) <= 0;
                pose.WingAngle = 0.30f * (float)Math.Sin((t * 55f) + i);
                pose.LeftWidth = pose.RightWidth = 1f;
            }
            else
            {
                pose.Angle = 0.61f * (float)Math.Sin(u * 1.2f);
                float width = 0.76f + (0.24f * (float)Math.Sin((t * (10f + (i * 0.4f))) + i));
                pose.LeftWidth = pose.RightWidth = width;
            }

            return pose;
        }
    }
}
