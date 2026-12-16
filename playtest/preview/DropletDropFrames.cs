using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;
using SkiaSharp;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Droplet Drop (the owner's mockup and pictures of 2026-12-16; frames 500–508): Home's drip bubble opening the page, the
    /// page waiting, drops in the air hopping down the leaves, no drop left, a milestone reached with its card, the page's
    /// explainer, the bar further on, the points' flight into the bar and a drop's landing in its pot.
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
                Expect(new[] { r.Info, r.Close, r.Logo, r.Bar, r.Timer, r.Branch, r.Plank, r.Drops }.All(b => b.Within(safe)) && r.Pots.All(b => b.Within(safe)), "everything in the safe area");
                Expect(r.Info.Right < r.Logo.Left && r.Logo.Right < r.Close.Left, "info, the logo, close");
                Expect(r.Bar.Top >= r.Logo.Bottom - 1f && r.Timer.Top >= r.Bar.Bottom && r.Branch.Top >= r.Timer.Bottom && r.RowYs[0] > r.HangY && r.Pots[0].Top > r.RowYs[r.RowYs.Count - 1] && r.Drops.Top >= r.Plank.Bottom, "the rows in the mockup's order");
                foreach (string picture in new[] { DropletDropScreen.Logo, DropletDropScreen.Background, DropletDropScreen.Branch, DropletDropScreen.Drop, DropletDropScreen.Leaf, DropletDropScreen.Pot, DropletDropScreen.Plank })
                {
                    Expect(p.DrawnSprites.Contains(picture) == p.HasSprite(picture), "the owner's " + picture + " when the build carries it");
                }

                Expect(Shows(p, PlaytestText.F("minigame.stage", 1, DropletBoard.Milestones.Count)), "Stage 1/6 on the bar's plaque");
                Expect(Shows(p, PlaytestText.F("minigame.droplet.left", DropletBoard.Milestones[0])), "the 100 points to drop on the bar");
                Expect(p.Slots.Contains("ui.progress.plaque"), "one bar, its count on its plaque");
                Expect(DropletBoard.PotPoints.All(v => Shows(p, PlaytestText.F("minigame.droplet.value", v))), "the pots' points");
                Expect(Shows(p, PlaytestText.F("minigame.droplet.count", DropletDropGame.StartDrops)), "the drops' count");
                Expect(Shows(p, SlingshotPhysicsScreen.CountText(app.Droplet.Checkpoints.All[0].Reward)), "the first checkpoint's count on its icon");
                Expect(app.Back() && app.Overlays.Count == 0, "the system back closes it");
            });

            yield return new Fixture(502, "droplet-falling", "Drops in the air: three let fall a moment apart from three lanes, hopping down the leaves, struck leaves wiggling, the first one sunk into its pot, its +N popping over it", (p, data) =>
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
                Expect(s.Game.Runs.Count == 3 && s.ShownPoints(app.Now) == 0f, "three drops let fall, the first one sunk, its points not yet on the bar");
                Expect(p.Slots.Contains("ui.minigame.droplet.gain"), "its +N over its pot");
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
                Run(app, p, DropletDropLook.CreditedAfter + 0.3f);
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
                Run(app, p, DropletDropLook.CreditedAfter + DropletDropLook.ReachedDelay + 0.5f);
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
                Run(app, p, DropletDropLook.CreditedAfter + DropletDropLook.ReachedDelay + 0.5f);
                Expect(Shows(p, SlingshotScreen.RewardText(DropletBoard.Rewards[1])), "the second milestone's card over the page");
            });

            yield return new Fixture(507, "droplet-flight", "The points' flight (the owner's word of 2026-12-16): a drop sunk into the 50, its +50 flying as a drop up into the bar, smaller drops trailing it, the bar and its plaque about to fill", (p, data) =>
            {
                DesignApp app = Open(p, data);
                DropletDropSession s = app.Droplet;
                DropletDropRegions r = DropletDropScreen.Regions(p);
                s.Game.AddDrops(40);
                DropletRun? fifty = null;
                while (fifty == null)
                {
                    DropletRun run = s.Game.Drip(3)!;
                    fifty = run.Points == 50 ? run : null;
                    s.Sync(app.Now);
                    Run(app, p, DropletDropLook.CreditedAfter + 0.1f);
                    if (s.CardDue(app.Now))
                    {
                        s.Continue(app.Now);
                        Run(app, p, 1.2f);
                    }
                }

                // A fresh one sunk into the 50, caught two thirds of the way up.
                while (true)
                {
                    DropletRun run = s.Game.Drip(3)!;
                    s.Sync(app.Now);
                    if (run.Points == 50)
                    {
                        break;
                    }

                    Run(app, p, DropletDropLook.CreditedAfter + 0.1f);
                    if (s.CardDue(app.Now))
                    {
                        s.Continue(app.Now);
                        Run(app, p, 1.2f);
                    }
                }

                float before = s.ShownPoints(app.Now);
                Run(app, p, DropletDropLook.FallTotal + DropletDropLook.PopSeconds + (DropletDropLook.FlySeconds * 0.66f));
                Expect(s.ShownPoints(app.Now) == before && p.Slots.Contains("ui.minigame.droplet.gain"), "the +50 in the air, not yet counted");
                _ = r;
            });

            yield return new Fixture(508, "droplet-landing", "A drop's landing (the owner's word of 2026-12-16): a drop just dived into the 50, the pot squashed in a gold light, a crown of water round its mouth and the spray thrown up with gold sparkles", (p, data) =>
            {
                DesignApp app = Open(p, data);
                DropletDropSession s = app.Droplet;
                s.Game.AddDrops(40);
                while (true)
                {
                    DropletRun run = s.Game.Drip(3)!;
                    s.Sync(app.Now);
                    if (run.Points == 50)
                    {
                        break;
                    }

                    Run(app, p, DropletDropLook.CreditedAfter + 0.1f);
                    if (s.CardDue(app.Now))
                    {
                        s.Continue(app.Now);
                        Run(app, p, 1.2f);
                    }
                }

                Run(app, p, DropletDropLook.EnterAt + DropletDropLook.SplashDelay + 0.11f);
                Expect(p.Slots.Contains("ui.minigame.droplet.splash"), "the splash drawn over the 50");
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
                    Run(app, p, DropletDropLook.CreditedAfter + DropletDropLook.ReachedDelay + 0.3f);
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

        /// <summary>
        /// The points' flight on video (<c>--droplet-motion</c>, 19.5×9 at 30 frames a second, written at half size): the page,
        /// a drop let fall over the 50 and another beside it, each hopping down the leaves into its pot, its "+N" popping and
        /// flying as a drop into the bar, which fills with it, its plaque counting up.
        /// </summary>
        public static void DropletMotion(ContentSet content, string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "droplet-motion");
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            CloseAll(app);
            RunTo(app, p, 1.5f);
            Tap(p, HomeScreen.BubbleBox(ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p)), app, "minigame:droplet"));
            Run(app, p, 0.5f);
            app.Droplet.Game.AddDrops(8);
            DropletDropRegions r = DropletDropScreen.Regions(p);
            int n = 0;
            void Film(float seconds)
            {
                for (int i = 0; i < (int)Math.Round(seconds / Frame); i++)
                {
                    Run(app, p, Frame);
                    using SKImage frame = p.Snapshot();
                    using SKBitmap full = SKBitmap.FromImage(frame);
                    using SKBitmap half = full.Resize(new SKImageInfo((int)(p.Width / 2f), (int)(p.Height / 2f)), new SKSamplingOptions(SKCubicResampler.Mitchell));
                    using SKData png = half.Encode(SKEncodedImageFormat.Png, 90);
                    File.WriteAllBytes(Path.Combine(folder, (n++).ToString("0000") + ".png"), png.ToArray());
                }
            }

            Film(0.5f);
            Tap(p, r.StartHits[3]);
            Film(0.9f);
            Tap(p, r.StartHits[2]);
            Film(DropletDropLook.CreditedAfter + 0.8f);
        }

        /// <summary>
        /// A drop's landing on video (<c>--droplet-motion</c>, a close-up of the pots at full size): a drop let fall from the
        /// middle at the game's speed, then the next one's landing at a quarter of it: the dive into the opening, the pot
        /// squashing and springing up, the crown and the spray, its "+N" popping out of it.
        /// </summary>
        public static void DropletLanding(ContentSet content, string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "droplet-landing");
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            CloseAll(app);
            RunTo(app, p, 1.5f);
            Tap(p, HomeScreen.BubbleBox(ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p)), app, "minigame:droplet"));
            Run(app, p, 0.5f);
            app.Droplet.Game.AddDrops(40);
            DropletDropRegions r = DropletDropScreen.Regions(p);
            Box pot = r.Pots[0];
            int top = (int)Math.Max(0f, r.RowYs[DropletBoard.LeafRows - 2] - pot.Height);
            int bottom = (int)Math.Min(p.Height, r.Plank.Bottom + (pot.Height * 0.4f));
            var crop = new SKRectI(0, top, (int)p.Width, top + ((bottom - top) / 2 * 2));
            int n = 0;
            void Film(float seconds, float speed)
            {
                for (int i = 0; i < (int)Math.Round(seconds / speed / Frame); i++)
                {
                    p.Now += Frame * speed;
                    p.BeginFrame();
                    app.Draw(p, Frame * speed);
                    using SKImage frame = p.Snapshot();
                    using SKImage part = frame.Subset(crop);
                    using SKData png = part.Encode(SKEncodedImageFormat.Png, 90);
                    File.WriteAllBytes(Path.Combine(folder, (n++).ToString("0000") + ".png"), png.ToArray());
                }
            }

            Film(0.3f, 1f);
            Tap(p, r.StartHits[3]);
            Film(DropletDropLook.FallTotal + 0.9f, 1f);

            // Then a drop into the 50 (the next ones let fall off camera), its landing at a quarter of the game's speed.
            DropletDropSession s = app.Droplet;
            while (true)
            {
                DropletRun run = s.Game.Drip(3)!;
                s.Sync(app.Now);
                if (run.Points == 50)
                {
                    break;
                }

                Run(app, p, DropletDropLook.CreditedAfter + 0.1f);
                if (s.CardDue(app.Now))
                {
                    s.Continue(app.Now);
                    Run(app, p, 1.2f);
                }
            }

            Run(app, p, DropletDropLook.EnterAt - 0.5f);
            Film(0.5f, 1f);
            Film(0.9f, 0.25f);
            Film(1f, 1f);
        }
    }
}
