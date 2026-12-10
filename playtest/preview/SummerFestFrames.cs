using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Definitions;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The Summer Fest experiment in the game (the owner, 2026-12-09; frames 310–331): Home with the event bubble under No Ads,
    /// a tap on it opening the set's first level, each of the 20 levels as it opens (‹ › round the "Summer Fest N / 20" sign,
    /// back to Home in Pause's place), and Level 1 a few taps in. The set is <c>content/experiments/summer-fest/published</c>
    /// (its README); without it the frames are skipped.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> SummerFest(string root)
        {
            RoundContentSet Read(string folder) => RoundContentSet.Read(path =>
            {
                string file = Path.Combine(folder, path);
                return File.Exists(file) ? File.ReadAllBytes(file) : null;
            });

            string eventFolder = Path.Combine(root, "content", "experiments", "summer-fest", "published");
            if (!File.Exists(Path.Combine(eventFolder, RoundContentManifest.FileName)))
            {
                yield break;
            }

            DesignApp Open(string data)
            {
                var empty = new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>());
                var app = new DesignApp(data, empty, new Silence(), false,
                    rounds: Read(Path.Combine(root, "content", "game", "rounds", "published")), eventRounds: Read(eventFolder));
                app.Meta.Save.Progression.HighestCompletedLevel = 30;
                return app;
            }

            yield return new Fixture(310, "summer-fest-home", "Summer Fest: Home's event bubble under No Ads (the owner, 2026-12-09)", (p, data) =>
            {
                DesignApp app = Open(data);
                app.GoHome();
                RunTo(app, p, 1.5f);
                Expect(Shows(p, PlaytestText.T("event.summer_fest")), "Home shows the event bubble's label");
                ReferenceHomeRegions r = ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));
                Tap(p, r.SideButton(false, 0));
                Run(app, p, 0.1f);
                Expect(app.Round?.Browse?.Index == 1, "a tap on the bubble opens the set's first level");
                app.GoHome();
                RunTo(app, p, 1.5f);
            });

            for (int n = 1; n <= 20; n++)
            {
                int level = n;
                yield return new Fixture(310 + level, "summer-fest-" + level.ToString("00", System.Globalization.CultureInfo.InvariantCulture), "Summer Fest: level " + level + " of 20 as it opens", (p, data) =>
                {
                    DesignApp app = Open(data);
                    app.OpenEvent(level);
                    Run(app, p, 1.2f);
                    Expect(app.Round?.Browse?.Index == level, "the set's level opens");
                    Expect(Shows(p, PlaytestText.F("event.summer_fest_level", level, 20)), "the sign shows its place in the set");
                });
            }

            yield return new Fixture(331, "summer-fest-playing", "Summer Fest: level 1 a few taps in, the Bloomlings clearing", (p, data) =>
            {
                DesignApp app = Open(data);
                app.OpenEvent(1);
                Run(app, p, 0.5f);
                RoundLevelScreen s = app.Round!;
                for (int i = 0; i < 3; i++)
                {
                    TapTop(s, i % s.Round.Tray.Count);
                    Run(app, p, 0.6f);
                }

                Run(app, p, 1.5f);
                Expect(!s.Won || s.Payout?.Milestone == null, "nothing is recorded");
                Expect(app.Meta.Save.Progression.HighestCompletedLevel == 30, "an event level counts no progress");
            });
        }
    }
}
