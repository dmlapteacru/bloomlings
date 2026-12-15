using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The explainer (frames 450–452; the owner's word of 2026-12-15: Squeeze Pop's (i), "the info that shows how a screen or a
    /// feature works, copy the whole mechanic"), on Twig's Slingshot+, whose header's info button opens it: the page dimmed with
    /// its logo bright, the first three items popped in one after another (the bar lit with an arrow onto the chest at its end,
    /// the acorns lit, the structure lit with an arrow down onto it); everything shown (what pops, what cracks, the red band of
    /// what never breaks, "Tap to continue"); and its taps (each shows the next item at once, a tap just after "Tap to
    /// continue" waits, the next one closes, the page's buttons wait a moment after it, the system back closes it too), ending
    /// on a reveal mid-pop.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> SlingshotPhysicsExplainer(ContentSet content)
        {
            SlingshotRegions Page(SkiaPainter p) => ExplainerPage(p);

            DesignApp Open(SkiaPainter p, string data) => OpenExplainer(p, content, data);

            ExplainerClock Clock(DesignApp app)
            {
                ExplainerClock? clock = app.OpenExplainerClock;
                Expect(clock != null, "the explainer has its clock from its first frame");
                return clock!;
            }

            bool Says(SkiaPainter p, string key) => Shows(p, PlaytestText.T(key).Split('|')[0].Replace("*", string.Empty).Replace("^", string.Empty));

            yield return new Fixture(450, "explainer-open", "The explainer over Twig's Slingshot+ (the owner's word of 2026-12-15, Squeeze Pop's (i)): the page dimmed, its logo bright, the bar lit with its caption and an arrow onto the chest at its end, the acorns lit, the structure lit with its caption and an arrow down onto it", (p, data) =>
            {
                DesignApp app = Open(p, data);
                Run(app, p, 2.15f);
                ExplainerClock clock = Clock(app);
                Expect(clock.Items == 5 && clock.HasWarning, "five items and the band");
                Expect(clock.Shown(2, app.Now) && !clock.Shown(3, app.Now), "the first three items have popped in, one after another");
                Expect(p.Slots.Contains("ui.explainer") && p.Slots.Contains("ui.explainer.caption") && p.Slots.Contains("ui.explainer.arrow"), "the veil, the captions and the arrows");
                Expect(p.Slots.Contains("ui.minigame.slingshot_physics"), "the page drawn under it");
                Expect(!p.Slots.Contains("ui.explainer.band") && !p.Slots.Contains("ui.explainer.tap"), "no band and no Tap to continue yet");
                foreach (string key in new[] { "bar", "acorns", "shoot" })
                {
                    Expect(Says(p, "minigame.slingshot_physics.explain." + key), "it says " + key);
                }

                Expect(!Says(p, "minigame.slingshot_physics.explain.pop"), "not yet what pops");
            });

            yield return new Fixture(451, "explainer-all", "The explainer over Twig's Slingshot+ with everything shown: what pops and what cracks as pictures under the table, the red band (what never breaks must be knocked off) and Tap to continue", (p, data) =>
            {
                DesignApp app = Open(p, data);
                Run(app, p, 4.9f);
                ExplainerClock clock = Clock(app);
                Expect(clock.Finished(app.Now), "everything has shown");
                Expect(p.Slots.Contains("ui.explainer.band") && p.Slots.Contains("ui.explainer.tap"), "the band and Tap to continue");
                Expect(Shows(p, PlaytestText.T("explainer.tap")), "Tap to continue");
                foreach (string key in new[] { "bar", "acorns", "shoot", "pop", "crack", "solid" })
                {
                    Expect(Says(p, "minigame.slingshot_physics.explain." + key), "it says " + key);
                }

                Expect(p.Slots.Contains("font.shop"), "in the game's Lilita One");
            });

            yield return new Fixture(452, "explainer-taps", "The explainer's taps: each shows the next item at once, a tap just after Tap to continue waits, the next closes it, the page's buttons wait a moment after it, the system back closes it too; ending on the second item popping in after a tap", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotRegions r = Page(p);
                Run(app, p, 0.5f);
                ExplainerClock clock = Clock(app);
                Expect(clock.Shown(0, app.Now) && !clock.Shown(1, app.Now), "the first item, then the wait for the second");

                // Each tap anywhere (even on the page's close) shows the next element at once, never closing while some are to come.
                for (int e = 1; e < clock.Count; e++)
                {
                    Tap(p, e % 2 == 0 ? r.Back : new Box(0f, 0f, p.Width, p.Height));
                    Expect(app.IsOpen(Overlay.Explainer) && clock.Shown(e, app.Now), "a tap shows element " + e + " at once");
                    Expect(e + 1 >= clock.Count || !clock.Shown(e + 1, app.Now), "and only that one");
                    Run(app, p, Frame);
                }

                Expect(clock.Finished(app.Now), "everything shown after the taps");
                Tap(p, new Box(0f, 0f, p.Width, p.Height));
                Expect(app.IsOpen(Overlay.Explainer), "a tap just after Tap to continue waits");
                Run(app, p, 0.4f);
                Tap(p, new Box(0f, 0f, p.Width, p.Height));
                Run(app, p, Frame);
                Expect(!app.IsOpen(Overlay.Explainer) && app.IsOpen(Overlay.MiniGamePhysics), "the next tap closes it, the page stays");
                Tap(p, r.Info);
                Expect(!app.IsOpen(Overlay.Explainer), "the page's buttons wait a moment after it closed");
                Run(app, p, 0.4f);
                Tap(p, r.Info);
                Run(app, p, Frame);
                Expect(app.IsOpen(Overlay.Explainer) && app.OpenExplainerClock != null && !app.OpenExplainerClock.Shown(0, app.Now), "the info button opens it again, from the start");
                Run(app, p, 0.4f);
                Expect(app.Back() && !app.IsOpen(Overlay.Explainer) && app.IsOpen(Overlay.MiniGamePhysics), "the system back closes it, the page stays");
                Run(app, p, 0.4f);
                Tap(p, r.Info);
                Run(app, p, 0.5f);
                clock = Clock(app);
                Tap(p, new Box(0f, 0f, p.Width, p.Height));
                Expect(clock.Shown(1, app.Now) && !clock.Shown(2, app.Now), "the tap shows the second item at once");
                Run(app, p, 0.2f);
                Expect(p.Texts.Any(t => t.Text == PlaytestText.T("minigame.slingshot_physics.explain.acorns").Split('|')[0].Replace("^", string.Empty)), "the second item popping in");
            });
        }

        private static SlingshotRegions ExplainerPage(SkiaPainter p) => SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));

        /// <summary>Slingshot+ opened from Home's bubble, then its info button tapped: the explainer's first frame drawn.</summary>
        private static DesignApp OpenExplainer(SkiaPainter p, ContentSet content, string data)
        {
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            CloseAll(app);
            RunTo(app, p, 1.5f);
            Tap(p, HomeScreen.BubbleBox(ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p)), app, "minigame:slingshot"));
            Run(app, p, 0.2f);
            Expect(app.IsOpen(Overlay.MiniGamePhysics), "the bubble opens Slingshot+");
            Run(app, p, 0.3f);
            Tap(p, ExplainerPage(p).Info);
            Run(app, p, Frame);
            Expect(app.IsOpen(Overlay.Explainer) && app.IsOpen(Overlay.MiniGamePhysics) && !app.IsOpen(Overlay.MiniGameInfo), "the info button opens the explainer over the page, not the card");
            return app;
        }

        /// <summary>
        /// The explainer's video frames (<c>--explainer-motion</c>, 19.5×9 at 30 frames a second): Slingshot+ for a moment, the
        /// (i) tapped, the items popping in one after another, the band and "Tap to continue", a tap closing it, the page again.
        /// </summary>
        public static void ExplainerMotion(ContentSet content, string folder)
        {
            Directory.CreateDirectory(folder);
            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "explainer-motion");
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            CloseAll(app);
            RunTo(app, p, 1.5f);
            Tap(p, HomeScreen.BubbleBox(ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p)), app, "minigame:slingshot"));
            Run(app, p, 0.5f);
            int n = 0;
            void Film(float seconds)
            {
                for (int i = 0; i < (int)Math.Round(seconds / Frame); i++)
                {
                    Run(app, p, Frame);
                    File.WriteAllBytes(Path.Combine(folder, (n++).ToString("0000") + ".png"), p.Png());
                }
            }

            Film(0.8f);
            Tap(p, ExplainerPage(p).Info);
            Film(6.2f);
            Tap(p, new Box(0f, 0f, p.Width, p.Height));
            Film(1.0f);
            Expect(!app.IsOpen(Overlay.Explainer) && app.IsOpen(Overlay.MiniGamePhysics), "the tap closed it, the page stays");
        }
    }
}
