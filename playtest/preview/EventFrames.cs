using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Definitions;
using Bloomlings.Core.Rounds;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Home's event bubbles (the owner, 2026-12-09 / 2026-12-10; frames 310–316): Home with a bubble a pack in a row across
    /// the sky, each opening its pack's first level; each pack's first level as it opens (‹ › round
    /// "Title N / M", back to Home in Pause's place) in its picture's own colours; a level a few taps in, counting no
    /// progress; and a level of an event with a page won, paid as a main one. The packs are <c>content/events/events.json</c>'s (its README); every one of them has a page by now, so Easter's and the summer's are shown here as a series without one is.
    /// </summary>
    public static partial class Fixtures
    {
        /// <summary>The event series as the APK reads them (<c>content/events/events.json</c>).</summary>
        internal static IReadOnlyList<EventPack> EventSeries(string root) => EventPack.Read(path =>
        {
            string file = Path.Combine(root, "content", "events", path);
            return File.Exists(file) ? File.ReadAllBytes(file) : null;
        });

        /// <summary>The series' names in <c>events.json</c>.</summary>
        private static string[] EventNames(string root)
        {
            using JsonDocument doc = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root, "content", "events", "events.json")));
            return doc.RootElement.GetProperty("events").EnumerateArray().Select(e => e.GetProperty("id").GetString()!).ToArray();
        }

        public static IEnumerable<Fixture> Events(string root)
        {
            RoundContentSet Read(string folder) => RoundContentSet.Read(path =>
            {
                string file = Path.Combine(folder, path);
                return File.Exists(file) ? File.ReadAllBytes(file) : null;
            });

            // Every series of the APK has a page of its own since the summer's (2026-12-26); here all but Heart Week's stand without one, so that browsing a series stays checked.
            IReadOnlyList<EventPack> series = EventSeries(root), all = series.Select(pack => pack.Page == "heartweek" ? pack : pack.Browsed()).ToArray();
            EventPack[] packs = all.Where(pack => pack.Page == null).ToArray();
            if (packs.Length == 0)
            {
                yield break;
            }

            DesignApp Open(string data, IReadOnlyList<EventPack>? shown = null)
            {
                var empty = new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>());
                var app = new DesignApp(data, empty, new Silence(), false,
                    rounds: Read(Path.Combine(root, "content", "game", "rounds", "published")), events: shown ?? all);
                app.LocalClock = () => new DateTime(2026, 12, 26, 12, 0, 0, DateTimeKind.Local);
                app.Meta.Save.Progression.HighestCompletedLevel = 30;
                return app;
            }

            yield return new Fixture(310, "events-home", "Events: Home's bubbles, one a pack (the owner, 2026-12-10)", (p, data) =>
            {
                DesignApp app = Open(data);
                Expect(all.Count == EventNames(root).Length, "every series events.json names is in the build");
                DesignApp apk = Open(Path.Combine(data, "apk"), series);
                Expect(apk.Events.Count == 0 && apk.Trails.Count == series.Count(pack => TrailEvents.Make(pack.Page) != null) && apk.Bingo != null, "in the APK every series has its page");
                Expect(app.Events.Count == packs.Length && app.Trails.Count == all.Count - packs.Length, "a series with a page is a trail event, the others are browsed");
                app.GoHome();
                RunTo(app, p, 1.5f);
                // The owner, 2026-12-14: an event's bubble shows only once its own picture is in.
                ReferenceHomeRegions r = ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));
                for (int i = 0; i < packs.Length; i++)
                {
                    bool pictured = p.HasSprite(PainterBase.DecorPrefix + "bubble-" + packs[i].Id);
                    app.GoHome();
                    RunTo(app, p, 0.5f);
                    Expect(Shows(p, PlaytestText.T(packs[i].TitleKey)) == pictured, "Home shows bubble " + (i + 1) + " only with its picture");
                    if (pictured)
                    {
                        Tap(p, HomeScreen.BubbleBox(r, app, "event:" + packs[i].Id));
                    }
                    else
                    {
                        app.OpenEvent(packs[i], 1);
                    }

                    Run(app, p, 0.1f);
                    Expect(app.Round?.Browse?.Pack == packs[i] && app.Round.Browse.Index == 1, "pack " + (i + 1) + " opens on its first level");
                }

                app.GoHome();
                Expect(RoundLook.PaletteTag.Length == 0, "Home brings the round palette back");
                RunTo(app, p, 1.5f);
            });

            for (int i = 0; i < packs.Length && i < 2; i++)
            {
                EventPack pack = packs[i];
                yield return new Fixture(311 + i, "events-" + pack.Id, "Events: " + pack.Id + "'s first level in its picture's own colours", (p, data) =>
                {
                    DesignApp app = Open(data);
                    app.OpenEvent(pack, 1);
                    Run(app, p, 1.2f);
                    RoundBrowse? browse = app.Round?.Browse;
                    Expect(browse?.Index == 1 && browse.Count == pack.Rounds.LevelCount, "the pack's first level opens");
                    Expect(Shows(p, PlaytestText.F("event.level", PlaytestText.T(pack.TitleKey), 1, pack.Rounds.LevelCount)), "the sign shows its place in the pack");
                    if (browse?.Palette is IReadOnlyDictionary<char, string> palette)
                    {
                        Expect(palette.All(c => RoundLook.ColorOf(c.Key).Hex.Equals(Rgba.FromHex(c.Value).Hex, StringComparison.OrdinalIgnoreCase)), "its materials show the picture's own colours");
                    }
                });
            }

            // The biggest large scene of each event (59 × 59 cells) on the bigger board, and the bubble coming back to the place.
            for (int i = 0; i < packs.Length && i < 2; i++)
            {
                EventPack pack = packs[i];
                yield return new Fixture(313 + i, "events-" + pack.Id + "-large", "Events: " + pack.Id + "'s biggest large scene, left and opened again from its bubble", (p, data) =>
                {
                    int biggest = 1, cells = 0;
                    for (int n = 1; n <= pack.Rounds.LevelCount; n++)
                    {
                        RoundPicture picture = pack.Rounds.GetPicture(pack.Rounds.GetLevel(n));
                        if (picture.Width * picture.Height > cells)
                        {
                            (biggest, cells) = (n, picture.Width * picture.Height);
                        }
                    }

                    Open(data).OpenEvent(pack, biggest);
                    DesignApp app = Open(data);
                    app.GoHome();
                    RunTo(app, p, 0.5f);
                    Tap(p, HomeScreen.BubbleBox(ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p)), app, "event:" + pack.Id));
                    Run(app, p, 1.2f);
                    Expect(app.Round?.Browse?.Index == biggest, "a new launch's bubble opens the level the pack was left on");
                });
            }

            yield return new Fixture(315, "events-playing", "Events: a level a few taps in, the Bloomlings clearing, nothing counted", (p, data) =>
            {
                DesignApp app = Open(data);
                app.OpenEvent(packs[packs.Length - 1], 1);
                Run(app, p, 0.5f);
                RoundLevelScreen s = app.Round!;
                for (int i = 0; i < 3; i++)
                {
                    TapTop(s, i % s.Round.Tray.Count);
                    Run(app, p, 0.6f);
                }

                Run(app, p, 1.5f);
                Expect(app.Meta.Save.Progression.HighestCompletedLevel == 30, "an event level counts no progress");
            });

            yield return new Fixture(316, "events-coins", "Events: an event's level won pays a main level's coins for its class, once, on the win's button (the owner, 2026-12-27)", (p, data) =>
            {
                DesignApp app = Open(data, series);
                IEventPage page = app.Trails[0];
                int Paid(DifficultyClass difficulty, Func<int> win)
                {
                    int had = app.Meta.Economy.Petals, shown = win();
                    Expect(shown == app.Meta.Economy.WinPetals(difficulty, 0) && app.Meta.Economy.Petals == had + shown, $"a {difficulty} level pays what the main run's does: {shown}");
                    return shown;
                }

                app.OpenEvent(page.Pack, 1, page);
                RoundLevelScreen s = app.Round!;
                void Step(float seconds, Func<bool>? until)
                {
                    for (float t = 0f; t < seconds && until?.Invoke() != true; t += Frame)
                    {
                        Run(app, p, Frame);
                    }
                }

                Paid(s.Difficulty, () =>
                {
                    string proof = Path.Combine(root, "content", "events", page.Pack.Id, "game", "proofs", "L0001.json");
                    Expect(RoundPlayPreview.PlayUntil(s, RoundJson.ReadProof(File.ReadAllText(proof)), Step, () => s.Won), "the saved solution wins");
                    return s.Payout?.Reward?.Petals ?? -1;
                });
                Expect(page.Pay(1, s.Difficulty, 0).Petals == 0, "the same level again pays nothing");
                Paid(DifficultyClass.Hard, () => page.Pay(5, DifficultyClass.Hard, 0).Petals);
                for (float t = 0f; t < 90f && !(s.Play.Settled && s.EndShownAt >= 0f); t += Frame)
                {
                    Run(app, p, Frame);
                }

                Run(app, p, 2.4f);
                Expect(p.Texts.Any(t => t.Text.Contains(NumberText.Group(s.Payout!.Reward!.Petals))), "the win's button carries its coins");
                Expect(app.Meta.Save.Progression.HighestCompletedLevel == 30 && app.Trails[0].Wins == 1, "the main run is where it was, the event counts its win");
            });
        }
    }
}
