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
    /// The explainer (frames 450–452; "How to play?" since the owner's word and screenshot of 2026-12-28), on Twig's Slingshot+, whose header's info button opens it: the
    /// first three steps popped in one after another; everything shown; and its taps (each shows the next step at once, a tap just after "Tap to
    /// continue" waits, the next one closes, the page's buttons wait a moment after it, the system back closes it too), ending
    /// on a step mid-pop. Every page's is held to its screen by <see cref="HowToCheck"/>.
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

            bool Says(SkiaPainter p, string key) => Shows(p, PlaytestText.T(key).Split('|')[0]);

            yield return new Fixture(450, "explainer-open", "The explainer over Twig's Slingshot+ (the owner's \"How to play?\" of 2026-12-28, nothing of it tied to the page): the page dark, How to play?, win levels (a board of the game's cubes with the check), collect acorns with the arrow to it, the things to knock off just popping in", (p, data) =>
            {
                DesignApp app = Open(p, data);
                Run(app, p, 2.15f);
                ExplainerClock clock = Clock(app);
                Expect(clock.Items == 4 && clock.HasNote, "four steps and the note");
                Expect(clock.Shown(2, app.Now) && !clock.Shown(3, app.Now), "the first three have popped in, one after another");
                Expect(p.Slots.Contains("ui.explainer") && p.Slots.Contains("ui.explainer.caption") && p.Slots.Contains("ui.explainer.arrow") && p.Slots.Contains("ui.explainer.picture"), "the dark, the pictures, the captions and the arrows");
                Expect(p.Slots.Contains("ui.minigame.slingshot_physics"), "the page drawn under it");
                Expect(Says(p, "explainer.title") && Says(p, "explainer.win") && Says(p, "minigame.slingshot_physics.howto.collect") && Says(p, "minigame.slingshot_physics.howto.act"), "it says so far");
                Expect(!Says(p, "minigame.slingshot_physics.howto.prize") && !Says(p, "explainer.tap"), "not yet what for");
            });

            yield return new Fixture(451, "explainer-all", "The same with everything shown: the four steps left, right, left, and the purple chest among its treasures, what breaks and what never does in the note, Tap to continue", (p, data) =>
            {
                DesignApp app = Open(p, data);
                Run(app, p, 4.4f);
                ExplainerClock clock = Clock(app);
                Expect(clock.Finished(app.Now), "everything has shown");
                Expect(Says(p, "explainer.tap") && Says(p, "minigame.slingshot_physics.howto.prize") && Says(p, "minigame.slingshot_physics.howto.note"), "the chest, the note and Tap to continue");
                Expect(p.Slots.Contains("ui.explainer.tap") && p.Slots.Contains("font.shop"), "in the game's Lilita One");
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
                Expect(p.Texts.Any(t => t.Text == PlaytestText.T("minigame.slingshot_physics.howto.collect")), "the second item popping in");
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
        /// (i) tapped, the steps popping in one after another, the note and "Tap to continue", a tap closing it, the page again.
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
