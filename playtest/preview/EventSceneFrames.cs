using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.Album;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Core.Definitions;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The owner's event scenes of 2026-12-10 (frames 320–355): each event's two scenes (<c>content/events/&lt;event&gt;/scenes/</c>,
    /// <c>tools/album/import_event_scenes.py</c>) on the Scene Album's page, at every stage: 0 / 4 to 4 / 4 by the event levels
    /// that open their objects (the objects open in the order of their levels, as the series plays), then the chest claimed.
    /// Six frames a scene, Valentine's Day, Easter, Summer Fest in turn. The event page is not built yet: the album's page
    /// shows how the scenes, their contact layer and their locked objects look in the game.
    /// </summary>
    public static partial class Fixtures
    {
        private static readonly string[] SceneEvents = { "valentine", "easter", "summer-fest" };

        public static IEnumerable<Fixture> EventScenes(string root)
        {
            global::Bloomlings.Content.Rounds.RoundContentSet? rounds = null;
            global::Bloomlings.Content.Rounds.RoundContentSet Rounds()
            {
                string folder = Path.Combine(root, "content", "game", "rounds", "published");
                return rounds ??= global::Bloomlings.Content.Rounds.RoundContentSet.Read(path =>
                {
                    string file = Path.Combine(folder, path);
                    return File.Exists(file) ? File.ReadAllBytes(file) : null;
                });
            }

            int number = 320;
            foreach (string name in SceneEvents)
            {
                using Stream? stream = typeof(Fixtures).Assembly.GetManifestResourceStream("albumevents/album-" + name + ".json");
                if (stream == null)
                {
                    number += 12;
                    continue;
                }

                AlbumCatalog catalog = AlbumCatalog.Parse(new StreamReader(stream).ReadToEnd());
                for (int s = 0; s < catalog.Scenes.Count; s++)
                {
                    AlbumScene scene = catalog.Scenes[s];
                    int[] levels = scene.Objects.Select(o => o.LevelHint).OrderBy(l => l).ToArray();
                    for (int stage = 0; stage <= levels.Length + 1; stage++)
                    {
                        int open = Math.Min(stage, levels.Length);
                        bool claimed = stage > levels.Length;
                        int index = s;
                        string label = claimed ? "claimed" : open + "of" + levels.Length;
                        yield return new Fixture(number++, "event-scene-" + name + "-" + scene.Id + "-" + label,
                            $"Event scene {name} / {scene.Id}: " + (claimed ? "the chest claimed" : $"{open} / {levels.Length} open"), (p, data) =>
                            {
                                var empty = new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>());
                                var app = new DesignApp(data, empty, new Silence(), false, rounds: Rounds(), album: catalog);
                                app.Meta.Save.Progression.HighestCompletedLevel = open == 0 ? levels[0] - 1 : levels[open - 1];
                                app.Meta.Save.Unlocks.Flags[AlbumService.UnlockId] = true;
                                app.Meta.Economy.Grant(1240 - app.Meta.Economy.Petals, null);
                                if (claimed)
                                {
                                    Expect(app.Meta.Album.Claim(scene) != null, "the complete scene's chest is claimed");
                                }

                                app.GoHome();
                                CloseAll(app);
                                app.Navigate(NavPlace.Album);
                                if (app.AlbumIndex != index)
                                {
                                    app.TurnAlbum(index - app.AlbumIndex);
                                }

                                Run(app, p, 2.6f);
                                Expect(app.Screen == Design.Screen.Album && app.AlbumIndex == index, "the album shows the event's scene " + (index + 1));
                                Expect(Shows(p, open + " / " + levels.Length), "the bar counts " + open + " / " + levels.Length);
                                Expect(!p.MissingSprites.Any(n => n.StartsWith(PainterBase.AlbumPrefix, StringComparison.Ordinal)), "every scene picture is embedded");
                                Expect(!claimed || (app.Meta.Album.View(scene).RewardClaimed && p.Slots.Contains("ui.check.round")), "a claimed chest wears the check");
                            });
                    }
                }
            }
        }
    }
}
