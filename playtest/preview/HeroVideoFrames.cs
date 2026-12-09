using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Core.Variants;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The hero video pilot (the owner's Valentine Sprig of 2026-12-09, no purchase; frames 284–286): Home with Sprig in the
    /// owner's recording idling in his place, his choice bubble after a tap on him, and the jump he picked from it.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> HeroVideoPilot(ContentSet content)
        {
            DesignApp App(string data) => new DesignApp(data, content, new Silence(), false);
            yield return new Fixture(284, "hero-video-idle", "Hero video pilot: Valentine Sprig idling on Home", (p, data) =>
            {
                DesignApp app = Progressed(App(data), content, 30);
                CloseAll(app);
                Run(app, p, 0.5f);
                Expect(app.HomeMotion.Video(Family.Sprig) != null, "Sprig has a video look on Home");
            });
            yield return new Fixture(285, "hero-video-menu", "Hero video pilot: a tap on Sprig opens his choice bubble", (p, data) =>
            {
                DesignApp app = Progressed(App(data), content, 30);
                CloseAll(app);
                Run(app, p, 0.5f);
                Tap(p, SprigFigure(p, app));
                Expect(app.HeroMenu == Family.Sprig, "a tap on Sprig opens his choice bubble");
                Run(app, p, 0.4f);
            });
            yield return new Fixture(286, "hero-video-jump", "Hero video pilot: the jump picked in the bubble, mid-jump", (p, data) =>
            {
                DesignApp app = Progressed(App(data), content, 30);
                CloseAll(app);
                Run(app, p, 0.5f);
                Tap(p, SprigFigure(p, app));
                Run(app, p, 0.4f);
                app.PlayHeroAction(Family.Sprig, HeroVideoAction.Jump);
                Expect(app.HeroMenu == null && app.HomeMotion.Video(Family.Sprig)!.Playing == HeroVideoAction.Jump, "a choice plays and closes the bubble");
                Run(app, p, 0.85f);
            });
        }

        private static Box SprigFigure(SkiaPainter p, DesignApp app)
        {
            Box picture = HomeLayers.Stage(new Box(0f, 0f, p.Width, p.Height));
            Box figure = HeroVideo.FigureBox(HomeLayers.HeroCell(picture, Family.Sprig), app.HomeMotion.Video(Family.Sprig)!.Look);
            return new Box(figure.Left, figure.Top + (figure.Height * 0.4f), figure.Right, figure.Bottom - (figure.Height * 0.1f));
        }
    }
}
