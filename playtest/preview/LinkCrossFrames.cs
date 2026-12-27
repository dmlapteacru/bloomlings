using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Definitions;
using Bloomlings.Core.Rounds;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Link tubes that meet (the owner's word of 2026-12-27; frames 317–319): L38 as it opens, the first pod of the front row linked with the fourth and the
    /// second with the third; L70, the first with the third and the second with the fourth; and L70's four in the places.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> LinkCrossings(string root)
        {
            string published = Path.Combine(root, "content", "game", "rounds", "published");
            if (!File.Exists(Path.Combine(published, "manifest.json")))
            {
                yield break;
            }

            RoundLevelScreen Open(string data, int level, out DesignApp app, SkiaPainter p)
            {
                var rounds = RoundContentSet.Read(path =>
                {
                    string file = Path.Combine(published, path);
                    return File.Exists(file) ? File.ReadAllBytes(file) : null;
                });
                app = new DesignApp(data, new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>()), new Silence(), false, rounds: rounds);
                app.Meta.Save.Progression.HighestCompletedLevel = level - 1;
                foreach (string id in GuideTour.DemoIds)
                {
                    app.Meta.MarkDemoSeen(id);
                }

                CloseAll(app);
                app.LoadLevel(level);
                app.Round!.SkipGuide();
                app.Round!.CloseIntro();
                Run(app, p, 0.6f);
                return app.Round!;
            }

            yield return new Fixture(317, "links-nested", "L38 as it opens: the front row's first and fourth pods linked, the second and third too; each tube its own way", (p, data) =>
            {
                RoundLevelScreen s = Open(data, 38, out _, p);
                Expect(s.Animator.Tubes(RoundScreenLook.PodRows).Count(t => t.Place == RoundTubePlace.Columns) >= 2, "two tubes in the columns");
            });

            yield return new Fixture(318, "links-crossed", "L70 as it opens: the front row's first and third pods linked, the second and fourth too; which tube leads where is plain", (p, data) =>
            {
                RoundLevelScreen s = Open(data, 70, out _, p);
                Expect(s.Animator.Tubes(RoundScreenLook.PodRows).Count(t => t.Place == RoundTubePlace.Columns) >= 2, "two tubes in the columns");
            });

            yield return new Fixture(319, "links-places", "L70's two linked pairs in the places", (p, data) =>
            {
                RoundLevelScreen s = Open(data, 70, out DesignApp app, p);
                s.Tap(s.Round.Tray[0][0]);
                Run(app, p, 0.9f);
                s.Tap(s.Round.Tray[1][0]);
                Run(app, p, 0.9f);
                Expect(s.Animator.Tubes(RoundScreenLook.PodRows).Any(t => t.Place == RoundTubePlace.Places), "a tube in the places");
            });
        }
    }
}
