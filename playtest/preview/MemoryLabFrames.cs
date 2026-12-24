using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The profile's event memories, a draft for the owner's choice (his word of 2026-12-24, <see cref="MemoryLab"/>): frames
    /// 860–875. Preview only; nothing of it is in the game until he picks.
    /// </summary>
    public static partial class Fixtures
    {
        /// <summary>Every frame of the draft as a PNG of its own in <paramref name="folder"/> (<c>--memory-lab</c>).</summary>
        public static void MemoryLabSheets(ContentSet content, string folder)
        {
            System.IO.Directory.CreateDirectory(folder);
            foreach ((int height, Insets insets, string tail) in new[] { (2340, new Insets(110, 63), string.Empty), (1920, new Insets(60, 0), "-16x9") })
            foreach (Fixture frame in Memories(content))
            {
                string data = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "memory-lab-" + Guid.NewGuid().ToString("N"));
                System.IO.Directory.CreateDirectory(data);
                using var p = new SkiaPainter(1080, height, insets);
                frame.Render(p, data);
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(folder, frame.Number + "-" + frame.Slug + tail + ".png"), p.Png());
                System.IO.Directory.Delete(data, true);
            }
        }

        /// <summary>One player on every frame and in the film: the default name and the ID on the profile come from it.</summary>
        private const string MemoryPlayer = "b10031b1-0000-4000-8000-000000000214";

        public static IEnumerable<Fixture> Memories(ContentSet content)
        {
            DesignApp App(string data)
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
                CloseAll(app);
                app.Meta.Save.LocalPlayerId = MemoryPlayer;
                return app;
            }

            DesignApp OnProfile(SkiaPainter p, string data)
            {
                DesignApp app = App(data);
                app.OpenProfile();
                Run(app, p, 0.1f);
                return app;
            }

            Fixture Page(int number, string slug, string title, Action<SkiaPainter, DesignApp> draw) => new Fixture(number, slug, title, (p, data) =>
            {
                DesignApp app = OnProfile(p, data);
                p.Now += 1f;
                p.BeginFrame();
                draw(p, app);
            });

            // The newest first, as the plaque and the page list them.
            var both = new[] { MemoryLab.Earth, MemoryLab.Rooftop };
            var one = new[] { MemoryLab.Rooftop };
            Box Avatar(SkiaPainter p) => HomeScreen.AvatarBox(p, ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p)));

            yield return new Fixture(860, "memories-home", "Draft: Home after the event's Collect, everything dimmed but the avatar", (p, data) =>
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                p.Now += 0.1f;
                p.BeginFrame();
                app.Draw(p, 0.1f);
                MemoryLab.Guide(p, MemoryLab.AvatarStep(p, Avatar(p)), 0.75f);
                Kit.AlertBadge(p, MemoryLab.AvatarAlert(p, Avatar(p)));
            });

            yield return Page(861, "memories-profile", "Draft: the profile's two plaques, three new achievements and two memories", (p, app) => MemoryLab.Profile(p, app, MemoryLab.ThreeNew, both, false, 0f));
            yield return Page(862, "memories-profile-seen", "Draft: the same once the achievements were seen: nothing new, how far the collection is", (p, app) => MemoryLab.Profile(p, app, MemoryLab.Seen, both, false, 0f));
            yield return Page(873, "memories-profile-coloured", "Draft: the plaques with coloured bands", (p, app) =>
            {
                MemoryLab.Coloured = true;
                MemoryLab.Profile(p, app, MemoryLab.TwoNew, both, false, 0f);
                MemoryLab.Coloured = false;
            });
            yield return Page(863, "memories-profile-guide", "Draft: the guide on the memories' plaque after the first event", (p, app) =>
            {
                MemoryLab.Profile(p, app, MemoryLab.ThreeNew, one, true, 0f);
                MemoryLab.Guide(p, MemoryLab.PlaqueStep(p), 0.75f);
                MemoryLab.Alert(p, MemoryLab.Plaques(p).Memories, MemoryLab.W(p));
            });
            yield return Page(864, "memories-achievements", "Draft: the achievements' own page, the new ones first", (p, app) => MemoryLab.AwardsPage(p, app, 0f, 0f));
            yield return Page(865, "memories-page", "Draft: the memories' page, two events with View and the next one's place", (p, app) => MemoryLab.MemoriesPage(p, both, -1, 0f));
            yield return Page(866, "memories-page-guide", "Draft: the guide on View", (p, app) =>
            {
                MemoryLab.MemoriesPage(p, one, 0, 0f);
                MemoryLab.Guide(p, MemoryLab.ViewStep(p), 0.75f);
            });
            foreach ((int number, string name) in new[] { (874, "Sweet Memories"), (875, "My Moments") })
            {
                yield return Page(number, "memories-name-" + name.Replace(" ", "-").ToLowerInvariant(), "Draft: another name for the section, " + name, (p, app) =>
                {
                    MemoryLab.SectionName = name;
                    MemoryLab.Profile(p, app, MemoryLab.Seen, both, false, 0f);
                    MemoryLab.SectionName = "Memory Lane";
                });
            }

            int n = 867;
            foreach (PhotoLook look in new[] { PhotoLook.Instant, PhotoLook.Framed, PhotoLook.Keepsake })
            {
                foreach (MemoryLab.Memory m in new[] { MemoryLab.Rooftop, MemoryLab.Earth })
                {
                    PhotoLook l = look;
                    MemoryLab.Memory memory = m;
                    yield return Page(n++, "memories-photo-" + look.ToString().ToLowerInvariant() + "-" + (ReferenceEquals(m, MemoryLab.Rooftop) ? "rooftop" : "earth"), "Draft: the photo card, look " + look, (p, app) => MemoryLab.Photo(p, memory, l, 3f));
                }
            }
        }
    }
}
