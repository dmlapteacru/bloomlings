using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Every page's "How to play?" (<see cref="HowToPlay"/>, the owner's word of 2026-12-28) on every screen shape: its words stand on the screen, apart from each other, from the other steps' pictures and
    /// from the arrows, and none had to be shrunk until it is hard to read. On every preview run.
    /// </summary>
    public static class HowToCheck
    {
        /// <summary>How small a line may get beside its own size.</summary>
        private const float Smallest = 0.74f;

        /// <summary>All of them by name, the events' from the series in <paramref name="root"/>.</summary>
        internal static IEnumerable<(string Name, Explainer Guide)> All(string root, DesignApp app)
        {
            yield return ("slingshot", HowToPlay.Slingshot(app));
            yield return ("garden", HowToPlay.Garden());
            yield return ("nectar", HowToPlay.Nectar());
            yield return ("droplet", HowToPlay.Droplet());
            yield return ("ladybug", HowToPlay.Ladybug());
            yield return ("lucky", HowToPlay.Lucky());
            yield return ("rooftop", HowToPlay.Rooftop());
            yield return ("earthday", HowToPlay.EarthDay());
            yield return ("butterfly", HowToPlay.Butterfly());
            yield return ("flowerpop", HowToPlay.FlowerPop());
            yield return ("treasure", HowToPlay.Treasure());
            yield return ("pass", HowToPlay.Pass());
            yield return ("gardenrace", HowToPlay.GardenRace());
            yield return ("balloon", HowToPlay.Balloon());
            yield return ("bloomrewards", HowToPlay.BloomRewards());
            yield return ("luckycatch", HowToPlay.LuckyCatch());
            yield return ("movienight", HowToPlay.MovieNight());
            foreach (EventPack pack in Fixtures.EventSeries(root))
            {
                if (pack.Page == BingoEvent.Page)
                {
                    yield return ("bingo", HowToPlay.Bingo(new BingoSession(pack, null)));
                }
                else if (TrailEvents.Make(pack.Page) is TrailEvent e)
                {
                    yield return (e.TextPrefix, e.Guide());
                }
            }
        }

        public static IEnumerable<string> Run(string root, IEnumerable<(string Shape, float Width, float Height, Insets Insets)> shapes)
        {
            foreach ((string shape, float width, float height, Insets insets) in shapes)
            {
                using var p = new SkiaPainter((int)width, (int)height, insets, draw: false);
                foreach ((string name, Explainer guide) in All(root, null!))
                {
                    foreach (string problem in Problems(p, guide))
                    {
                        yield return $"how to play: {name} on {shape}: {problem}";
                    }
                }
            }
        }

        private static IEnumerable<string> Problems(IPainter p, Explainer guide)
        {
            var screen = new Box(0f, 0f, p.Width, p.Height);
            ExplainerPage page = guide.Layout(p);
            (string What, Box Box, float Shrunk)[] words = Explainers.Blocks(p, guide).ToArray();
            for (int i = 0; i < words.Length; i++)
            {
                (string what, Box box, float shrunk) = words[i];
                if (!box.Within(screen))
                {
                    yield return $"\"{what}\" runs off the screen";
                }

                if (shrunk < Smallest)
                {
                    yield return $"\"{what}\" is shrunk to {shrunk:0.00}";
                }

                for (int j = i + 1; j < words.Length; j++)
                {
                    if (Fixtures.Overlap(box, words[j].Box))
                    {
                        yield return $"\"{what}\" lies over \"{words[j].What}\"";
                    }
                }

                for (int k = 0; k < page.Pictures.Count; k++)
                {
                    // Pictures leave their corners free: a word may touch one's box by a hair.
                    if (Fixtures.Overlap(box.Inset(0.01f * p.Width), page.Pictures[k].Inset(0.05f * page.Pictures[k].Height)))
                    {
                        yield return $"\"{what}\" lies over picture {k + 1}";
                    }
                }

                for (int a = 0; a < page.Arrows.Count; a++)
                {
                    for (float t = 0f; t <= 1f; t += 0.05f)
                    {
                        (float x, float y) = page.Arrows[a].At(t);
                        if (box.Inset(-0.35f * ExplainerLook.ArrowUnits * page.V).Contains(x, y))
                        {
                            yield return $"arrow {a + 1} runs into \"{what}\"";
                            break;
                        }
                    }
                }
            }
        }
    }

    public static partial class Fixtures
    {
        /// <summary>The page's (i) at <paramref name="info"/> tapped and everything shown: <paramref name="steps"/> steps in the "How to play?" look, saying <paramref name="says"/> (a text's key), the page under it as it was.</summary>
        private static void ExpectHowTo(DesignApp app, SkiaPainter p, Box info, int steps, string says)
        {
            Tap(p, info);
            Run(app, p, 1f / 60f);
            Expect(app.IsOpen(Overlay.Explainer), "the (i) opens the explainer");
            Run(app, p, ExplainerClock.FirstSeconds + (steps * ExplainerClock.StepSeconds) + ExplainerClock.TapGapSeconds + 0.6f);
            Expect(app.OpenExplainerClock is { } clock && clock.Items == steps && clock.Finished(app.Now), steps + " steps, all shown");
            Expect(Shows(p, PlaytestText.T("explainer.title")) && Shows(p, PlaytestText.T("explainer.tap")), "How to play? and Tap to continue");
            Expect(PlaytestText.T(says).Split('|').All(line => Shows(p, line)), "it says " + says);
            Expect(p.Slots.Contains("ui.explainer.picture") && p.Slots.Contains("ui.explainer.arrow"), "pictures and arrows");
        }
    }
}
