using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.Album;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Core.Definitions;
using Bloomlings.Playtest.Design;
using SkiaSharp;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The Scene Album in the owner's notebook with All Scenes (the owner's mockup of 2026-12-16; frames 520–524) and its page
    /// turn (525, 526; the owner's word of 2026-12-16), on an
    /// album of eight scenes made for the frames from the game's two and the event packs' six (their objects' levels set so
    /// every card state shows on Level 69): Forest Glade collected, seen and claimed (the green line and the check); Cupid
    /// Post collected with one new picture (the album opens here, then its chest waits); Air Mail Garden collected with one
    /// new; Easter Bunny Garden 2 / 4 with two new; Sunny Beach Day 0 / 4; three scenes not available yet (the padlock).
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> AlbumContents(string root)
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

            AlbumCatalog? catalog = Catalog();
            if (catalog == null)
            {
                yield break;
            }

            DesignApp App(string data) => ContentsApp(Rounds(), catalog, data);

            AlbumNotebookRegions Page(SkiaPainter p, DesignApp app)
            {
                AlbumScene scene = app.Meta.Album.Shown[app.AlbumIndex];
                return AlbumNotebook.Page(p.Width, p.Height, p.Insets, scene.CanvasWidth, scene.CanvasHeight);
            }

            DesignApp Opened(SkiaPainter p, string data)
            {
                DesignApp app = App(data);
                Expect(app.Meta.Album.Shown.Count == 5 && app.Meta.Album.All.Count == 8, "five scenes are available, three not yet");
                Expect(app.Meta.Album.NewCount == 4, "four new pictures: Cupid Post's one, Air Mail's one, Easter's two");
                Run(app, p, 0.1f);
                Tap(p, NavTouch(p, app, NavPlace.Album));
                Expect(app.Screen == Design.Screen.Album && app.AlbumIndex == 1, "the album opens on the first scene with new pictures (Cupid Post), not the forest");
                return app;
            }

            yield return new Fixture(520, "album-notebook-page", "Scene Album: the notebook page, a new picture pulsing, the › with its red dot, All Scenes' count", (p, data) =>
            {
                DesignApp app = Opened(p, data);
                Run(app, p, 0.55f);
                AlbumNotebookRegions n = Page(p, app);
                Expect(p.Slots.Contains("ui.album.notebook") && p.Slots.Contains("ui.album.arrow") && p.Slots.Contains("ui.album.scenes"), "the notebook, its arrows and All Scenes' button");
                Expect(Shows(p, "Cupid Post") && Shows(p, "2 / 8") && Shows(p, "4 / 4"), "the scene's name, its place among the eight and its count");
                Expect(p.Slots.Contains("ui.album.dot") && app.Meta.Album.NewsAfter(1) && !app.Meta.Album.NewsBefore(1), "a red dot on the › only: the new pictures lie that way");
                Expect(p.Slots.Contains("ui.album.counter") && Shows(p, "3") && app.Meta.Album.NewCount == 3, "the page's own new picture is seen: All Scenes counts 3");
                Expect(app.AlbumMoving && app.AlbumReveals.Ids.Count == 1, "the new picture's medallion pulses (the host keeps drawing)");
                Expect(!p.MissingSprites.Any(s => s.StartsWith(PainterBase.AlbumPrefix, StringComparison.Ordinal)), "every album picture is embedded");
                Tap(p, n.Previous);
                Run(app, p, 0.8f);
                Expect(app.AlbumIndex == 0 && Shows(p, "Forest Glade") && Shows(p, "1 / 8") && !Shows(p, "Cupid Post"), "the green ‹ turns back to the forest, the page lying again");
                Tap(p, n.Previous);
                Expect(app.AlbumIndex == 0, "the cream ‹ at the first scene does nothing");
                Tap(p, Page(p, app).Next);
                Run(app, p, 1.2f);
                Expect(app.AlbumIndex == 1, "and the › turns to Cupid Post again");
            });

            yield return new Fixture(521, "album-contents", "Scene Album: All Scenes, every state of a card", (p, data) =>
            {
                DesignApp app = Opened(p, data);
                Run(app, p, 0.3f);
                Tap(p, Page(p, app).Contents);
                Expect(app.AlbumContents && app.AlbumContentsScroll == 0f, "the four squares open All Scenes at the top");
                Run(app, p, 0.3f);
                Expect(p.Slots.Contains("ui.album.contents") && p.Slots.Contains("ui.album.contents.card") && p.Slots.Contains("ui.album.book") && Shows(p, "All Scenes"), "All Scenes in the notebook with the book at the right");
                Expect(Shows(p, "Forest Glade") && Shows(p, "Cupid Post") && Shows(p, "Air Mail Garden") && Shows(p, "Easter Bunny Garden"), "the first cards' names");
                Expect(Shows(p, "1 NEW") && Shows(p, "2 NEW") && Shows(p, "2 / 4") && p.Slots.Contains("ui.album.new"), "the NEW ribbons with their counts");
                Expect(p.Slots.Contains("ui.check.round") && p.Slots.Contains("ui.album.chest"), "the forest's check and Cupid Post's waiting chest");
                Expect(app.AlbumMoving, "the waiting chest hops");
            });

            yield return new Fixture(522, "album-contents-scrolled", "Scene Album: All Scenes scrolled, the scenes not available yet under the padlock", (p, data) =>
            {
                DesignApp app = Opened(p, data);
                Run(app, p, 0.3f);
                Tap(p, Page(p, app).Contents);
                Run(app, p, 0.2f);
                AlbumContentsRegions c = AlbumNotebook.Contents(p.Width, p.Height, p.Insets);
                Expect(c.Maximum(8) > 0f, "four rows of cards take more than the page");
                Drag(p, c.Viewport.CenterX, c.Viewport.Bottom - (c.W * .05f), c.Viewport.CenterX, c.Viewport.Top + (c.W * .05f));
                Run(app, p, 0.3f);
                Expect(app.AlbumContentsScroll > 0f, "a drag up scrolls the list");
                Expect(p.Slots.Contains("ui.album.padlock") && Shows(p, "Romantic Celebration") && Shows(p, "Festival Meadow"), "the scenes not available yet show the padlock and their names");
                Box locked = c.Card(7, app.AlbumContentsScroll);
                Tap(p, locked);
                Expect(app.AlbumContents, "a scene not available yet opens nothing");
                Run(app, p, 0.2f);
            });

            yield return new Fixture(523, "album-contents-open", "Scene Album: a card opens its scene, the ‹ with its red dot", (p, data) =>
            {
                DesignApp app = Opened(p, data);
                Run(app, p, 0.3f);
                Tap(p, Page(p, app).Contents);
                Run(app, p, 0.2f);
                AlbumContentsRegions c = AlbumNotebook.Contents(p.Width, p.Height, p.Insets);
                Drag(p, c.Viewport.CenterX, c.Viewport.Bottom - (c.W * .05f), c.Viewport.CenterX, c.Viewport.Top + (c.W * .3f));
                Run(app, p, 0.2f);
                Tap(p, c.Card(4, app.AlbumContentsScroll));
                Expect(!app.AlbumContents && app.AlbumIndex == 4, "a tap on Sunny Beach Day opens the album on it");
                Run(app, p, 0.6f);
                Expect(Shows(p, "Sunny Beach Day") && Shows(p, "5 / 8") && Shows(p, "0 / 4"), "the scene at 0 / 4, the fifth of eight");
                Expect(p.Slots.Contains("ui.album.dot") && app.Meta.Album.NewsBefore(4) && !app.Meta.Album.NewsAfter(4), "a red dot on the ‹: new pictures lie behind");
                Tap(p, Page(p, app).Next);
                Expect(app.AlbumIndex == 4, "the last available scene's › is cream and does nothing");
                Tap(p, Page(p, app).Contents);
                Run(app, p, 0.2f);
                Tap(p, c.Book);
                Expect(!app.AlbumContents && app.AlbumIndex == 4, "the book goes back to the page");
                app.AlbumBack();
                Expect(app.Screen == Design.Screen.Home, "back from the page goes Home");
                app.Navigate(NavPlace.Album);
                Expect(app.AlbumIndex == 2, "the album reopens on the first scene with new pictures (Air Mail Garden)");
                Run(app, p, 0.3f);
                Tap(p, Page(p, app).Contents);
                Run(app, p, 0.2f);
                Drag(p, c.Viewport.CenterX, c.Viewport.Bottom - (c.W * .05f), c.Viewport.CenterX, c.Viewport.Top + (c.W * .3f));
                Run(app, p, 0.2f);
                Tap(p, c.Card(4, app.AlbumContentsScroll));
                Run(app, p, 1.2f);
                Expect(app.AlbumIndex == 4 && app.Meta.Album.NewsBefore(4), "back on Sunny Beach Day, Easter's new pictures still behind it");
            });

            yield return new Fixture(524, "album-notebook-seen", "Scene Album: everything seen, the page without dots or count", (p, data) =>
            {
                DesignApp app = Opened(p, data);
                Run(app, p, 0.3f);
                app.TurnAlbum(1);
                app.TurnAlbum(1);
                Expect(app.AlbumIndex == 3 && app.Meta.Album.NewCount == 0, "turning past them sees every new picture");
                app.GoHome();
                app.Navigate(NavPlace.Album);
                Expect(app.AlbumIndex == 1, "with nothing new the album opens on the first collected scene whose chest waits (Cupid Post)");
                p.Slots.Clear();
                Run(app, p, 1.2f);
                Expect(!p.Slots.Contains("ui.album.dot") && !p.Slots.Contains("ui.album.counter"), "no red dot and no count");
            });

            yield return new Fixture(525, "album-turn-forward", "Scene Album: the page turning over to the next scene, its corner lifted", (p, data) =>
            {
                DesignApp app = Opened(p, data);
                Run(app, p, 0.6f);
                Tap(p, Page(p, app).Next);
                Expect(app.AlbumIndex == 2, "the › turns to Air Mail Garden");
                p.Slots.Clear();
                Run(app, p, 0.25f);
                Expect(p.Slots.Contains("ui.album.turn") && app.AlbumMoving, "the page is turning");
                Expect(Shows(p, "Cupid Post") && Shows(p, "Air Mail Garden"), "the turning page and the next one under it");
                Expect(app.AlbumReveals.Ids.Count == 1 && app.AlbumReveals.Since < 0f, "the next page's new picture waits until it lies");
            });

            yield return new Fixture(526, "album-turn-back", "Scene Album: a page coming back over from the rings", (p, data) =>
            {
                DesignApp app = Opened(p, data);
                Run(app, p, 0.3f);
                Tap(p, Page(p, app).Next);
                Run(app, p, 1f);
                Expect(app.AlbumIndex == 2 && Shows(p, "Air Mail Garden") && !Shows(p, "Cupid Post"), "Air Mail Garden lies");
                Tap(p, Page(p, app).Previous);
                Expect(app.AlbumIndex == 1, "the ‹ turns back to Cupid Post");
                p.Slots.Clear();
                Run(app, p, 0.2f);
                Expect(p.Slots.Contains("ui.album.turn") && Shows(p, "Cupid Post") && Shows(p, "Air Mail Garden"), "Cupid Post's page comes back over Air Mail Garden");
            });
        }

        /// <summary>
        /// The frames' app on the album of <see cref="Catalog"/>: at Level 45 the first three scenes are seen and the forest's
        /// chest claimed; then the player reaches Level 69.
        /// </summary>
        private static DesignApp ContentsApp(global::Bloomlings.Content.Rounds.RoundContentSet rounds, AlbumCatalog catalog, string data)
        {
            var empty = new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>());
            var app = new DesignApp(data, empty, new Silence(), false, rounds: rounds, album: catalog);
            app.Meta.Save.Unlocks.Flags[AlbumService.UnlockId] = true;
            app.Meta.Economy.Grant(1240 - app.Meta.Economy.Petals, null);
            app.Meta.Save.Progression.HighestCompletedLevel = 45;
            for (int i = 0; i < 3; i++)
            {
                app.Meta.Album.Viewed(catalog.Scenes[i]);
            }

            Expect(app.Meta.Album.Claim(catalog.Scenes[0]) != null, "the forest's chest is claimed");
            app.Meta.Save.Progression.HighestCompletedLevel = 68;
            app.GoHome();
            CloseAll(app);
            return app;
        }

        /// <summary>
        /// The page turn on video (<c>--album-motion</c>, 19.5×9 at 30 frames a second, written at half size): the album opened
        /// on Cupid Post, the › turning to Air Mail Garden, the ‹ turning back, then both again at a quarter of the speed.
        /// </summary>
        public static void AlbumMotion(string root, string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "album-motion");
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            AlbumCatalog? catalog = Catalog();
            if (catalog == null)
            {
                Console.Error.WriteLine("album-motion: an album catalog is missing");
                return;
            }

            string published = Path.Combine(root, "content", "game", "rounds", "published");
            global::Bloomlings.Content.Rounds.RoundContentSet rounds = global::Bloomlings.Content.Rounds.RoundContentSet.Read(path =>
            {
                string file = Path.Combine(published, path);
                return File.Exists(file) ? File.ReadAllBytes(file) : null;
            });
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = ContentsApp(rounds, catalog, data);
            Run(app, p, 0.1f);
            Tap(p, NavTouch(p, app, NavPlace.Album));
            int n = 0;
            void Film(float seconds, float speed)
            {
                for (int i = 0; i < (int)Math.Round(seconds / speed / Frame); i++)
                {
                    p.Now += Frame * speed;
                    p.BeginFrame();
                    app.Draw(p, Frame * speed);
                    using SKImage frame = p.Snapshot();
                    using SKBitmap full = SKBitmap.FromImage(frame);
                    using SKBitmap half = full.Resize(new SKImageInfo((int)(p.Width / 2f), (int)(p.Height / 2f)), new SKSamplingOptions(SKCubicResampler.Mitchell));
                    using SKData png = half.Encode(SKEncodedImageFormat.Png, 90);
                    File.WriteAllBytes(Path.Combine(folder, (n++).ToString("0000") + ".png"), png.ToArray());
                }
            }

            AlbumNotebookRegions Page()
            {
                AlbumScene scene = app.Meta.Album.Shown[app.AlbumIndex];
                return AlbumNotebook.Page(p.Width, p.Height, p.Insets, scene.CanvasWidth, scene.CanvasHeight);
            }

            Film(0.6f, 1f);
            foreach (float speed in new[] { 1f, 0.25f })
            {
                Tap(p, Page().Next);
                Film(AlbumNotebook.TurnSeconds + 0.5f, speed);
                Tap(p, Page().Previous);
                Film(AlbumNotebook.TurnSeconds + 0.5f, speed);
            }
        }

        /// <summary>
        /// The frames' album: the game's two scenes and the event packs' six, in the order the cards show, each object's level
        /// set from <see cref="ContentsLevels"/> (in its scene's order). Null when a catalog is missing.
        /// </summary>
        private static AlbumCatalog? Catalog()
        {
            var scenes = new Dictionary<string, AlbumScene>(StringComparer.Ordinal);
            foreach (AlbumScene scene in PlaytestMeta.AlbumCatalog.Scenes)
            {
                scenes[scene.Id] = scene;
            }

            foreach (string name in SceneEvents)
            {
                using Stream? stream = typeof(Fixtures).Assembly.GetManifestResourceStream("albumevents/album-" + name + ".json");
                if (stream == null)
                {
                    return null;
                }

                foreach (AlbumScene scene in AlbumCatalog.Parse(new StreamReader(stream).ReadToEnd()).Scenes)
                {
                    scenes[scene.Id] = scene;
                }
            }

            var list = new List<AlbumScene>();
            foreach ((string id, int[] levels) in ContentsLevels)
            {
                if (!scenes.TryGetValue(id, out AlbumScene? scene) || scene.Objects.Count != levels.Length)
                {
                    return null;
                }

                list.Add(scene with { Objects = scene.Objects.Select((o, i) => o with { LevelHint = levels[i] }).ToArray() });
            }

            return new AlbumCatalog(list);
        }

        private static readonly (string Id, int[] Levels)[] ContentsLevels =
        {
            ("forest", new[] { 1, 4, 7, 17 }),
            ("cupid_post", new[] { 10, 12, 14, 60 }),
            ("airmail", new[] { 20, 30, 40, 66 }),
            ("easter_bunny_garden", new[] { 50, 55, 75, 85 }),
            ("sunny_beach_day", new[] { 70, 80, 90, 95 }),
            ("romantic_celebration", new[] { 120, 125, 130, 135 }),
            ("egg_trail_parade", new[] { 140, 145, 150, 155 }),
            ("festival_meadow", new[] { 160, 165, 170, 175 }),
        };
    }
}
