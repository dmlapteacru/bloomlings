using System;
using System.Collections.Generic;
using System.Globalization;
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
    /// Drop's well in the game (spec 006 FR-073; the owner's look B1 of 2026-12-27, «чтобы персонажи … прыгали в него»; frames
    /// 299–307). The wave L351–L400 is not built yet, so the frames play a dev level made here: Level 162's wreath shown as
    /// "Level 351" with a well of 10×10 cells in its middle that takes forty of the dark blue. Every frame is the game's own
    /// screen, played by the rules: the well at rest; a Bloomling over its stones; one going under; Drop at the finish; the stones
    /// hopping off; the way through it; the introduction and reminder cards; and small wells of the builder's sizes.
    /// </summary>
    public static partial class Fixtures
    {
        /// <summary>The dev level's number, all in one pod.</summary>
        internal const int WellQuota = 40;

        internal const char WellCode = 'N';

        private static RoundContentSet PublishedRounds(string root) => RoundContentSet.Read(path =>
        {
            string file = Path.Combine(root, "content", "game", "rounds", "published", path);
            return File.Exists(file) ? File.ReadAllBytes(file) : null;
        });

        /// <summary><c>--well-motion</c>: the dev level filmed from its first Bloomlings' jumps to the next pod's walk through the place.</summary>
        internal static void WellFilm(string root, string folder)
        {
            RoundLevelScreen? s = null;
            using var film = new Film(folder, "well", (data, p) =>
            {
                RoundContentSet rounds = PublishedRounds(root);
                RoundLevel level = WellLevel(rounds);
                var app = new DesignApp(data, new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>()), new Silence(), false, rounds: rounds);
                app.Meta.Save.Progression.HighestCompletedLevel = level.Number - 1;
                s = new RoundLevelScreen(app, level.Number, level, null);
                app.ShowRound(s);
                s.SkipGuide();
                s.CloseIntro();
                return app;
            });
            RoundAnimator a = s!.Animator;
            int[] columns = { 0, 1, 2, 1 };
            foreach (int column in columns)
            {
                film.Skip(0.35f);
                TapColumn(s, column);
            }

            void Next()
            {
                if (s.Play.Status == RoundStatus.Playing && !a.WellShown(0) && s.Play.Timeline.FreeSlots > 1)
                {
                    TapAny(s);
                }
            }

            film.Until(() => a.ShownWalkers.Any(w => w.Well >= 0), 60f);
            for (int part = 0; part < 120 && a.WellShown(0); part++)
            {
                film.Shoot(0.25f);
            }

            film.During(2f, Next);
        }

        public static IEnumerable<Fixture> Wells(string root)
        {
            RoundContentSet? rounds = null;
            RoundContentSet Rounds() => rounds ??= PublishedRounds(root);

            (DesignApp App, RoundLevelScreen Screen) Open(SkiaPainter p, string data, RoundLevel level, bool intro = false)
            {
                var empty = new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>());
                var app = new DesignApp(data, empty, new Silence(), false, rounds: Rounds());
                app.Meta.Save.Progression.HighestCompletedLevel = level.Number - 1;
                var s = new RoundLevelScreen(app, level.Number, level, null);
                app.ShowRound(s);
                s.SkipGuide();
                if (s.Intro != null && !intro)
                {
                    s.CloseIntro();
                }

                Run(app, p, 0.1f);
                return (app, s);
            }

            yield return new Fixture(299, "well-rest", "Drop's well: the stone rim on its slab, the water low, the number still to come (spec 006 FR-073)", (p, data) =>
            {
                RoundLevel level = WellLevel(Rounds());
                List<string> wrong = RoundLevelValidator.Validate(level);
                Expect(wrong.Count == 0, "the dev level keeps the rules: " + string.Join("; ", wrong));
                (DesignApp app, RoundLevelScreen s) = Open(p, data, level);
                Run(app, p, 1.0f);
                RoundAnimator a = s.Animator;
                Expect(p.Slots.Contains(WellLook.Slot), "the well is drawn");
                Expect(a.WellClosed(0) && a.WellLeft(0) == WellQuota && a.WellFull(0) == 0f, "nothing in it yet");
                Expect(Shows(p, WellQuota.ToString(CultureInfo.InvariantCulture)), "it shows its number");
            });

            yield return new Fixture(300, "well-jump", "Drop's well: a Bloomling of its colour leaping over the stones, the others on their way (spec 006 FR-073)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, WellLevel(Rounds()));
                PlayWell(app, p, s, () => s.Animator.WellLeft(0) <= WellQuota - 12 && Jumping(s, 0.45f, 0.75f));
                Expect(s.Animator.WellClosed(0) && s.Animator.WellFull(0) > 0.2f, "the water rises with every one");
            });

            yield return new Fixture(301, "well-splash", "Drop's well: the Bloomling going under with a splash, the number one less (spec 006 FR-073)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, WellLevel(Rounds()));
                RoundAnimator a = s.Animator;
                PlayWell(app, p, s, () => a.WellLeft(0) <= WellQuota - 24 && a.Now - a.WellFilledAt(0) > 60_000 && a.Now - a.WellFilledAt(0) < 130_000);
                Expect(a.WellLeft(0) == s.Play.Timeline.State.WellLeft(0), "the rules hold the same number");
                Expect(s.Play.Timeline.State.Board[s.Round.Wells[0].Cells[0]] != RoundLevel.Open, "no way through it yet");
            });

            yield return new Fixture(302, "well-drop", "Drop's well: full, Drop up to his waist in it, cheering (spec 006 FR-073)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, WellLevel(Rounds()));
                PlayWell(app, p, s, () => s.Animator.WellOpenSince(0) >= WellLook.Seconds * 0.36f);
                Expect(s.Play.Timeline.State.WellLeft(0) == 0 && s.Animator.WellOpening, "the rules opened it with the last one");
            });

            yield return new Fixture(303, "well-stones", "Drop's well: its stones hopping off one after another, the water fading (spec 006 FR-073)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, WellLevel(Rounds()));
                PlayWell(app, p, s, () => s.Animator.WellOpenSince(0) >= WellLook.Seconds * 0.72f);
                Expect(s.Animator.WellShown(0), "its finish plays");
            });

            yield return new Fixture(304, "well-open", "Drop's well: gone, its place a free way the next pod walks (spec 006 FR-073)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, WellLevel(Rounds()));
                RoundAnimator a = s.Animator;
                var patch = new HashSet<int>(s.Round.Wells[0].Cells);
                PlayWell(app, p, s, () => !a.WellShown(0) && a.Walkers.Count(w => w.Route.Any(patch.Contains)) >= 3);
                Expect(s.Round.Wells[0].Cells.All(c => a.MaterialAt(c) == RoundLevel.Open), "its cells are open");
            });

            yield return new Fixture(305, "well-intro", "Drop's well: its introduction card on its first level (L351; spec 006 FR-073)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, WellLevel(Rounds()), intro: true);
                Expect(s.Intro != null && s.Intro.Picture == RoundIntroPicture.Well, "the well's card opens on its first level");
                Run(app, p, RoundIntroWell.FirstCount + (RoundIntroWell.CountStep * 1.7f) - 0.1f);
                Expect(Shows(p, PlaytestText.T("round.intro.well.title")), "the card shows its title");
            });

            yield return new Fixture(306, "well-reminder", "Drop's well: its reminder card on its second level (L353; spec 006 FR-073)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, WellLevel(Rounds(), 353), intro: true);
                Expect(s.Intro != null && s.Intro.Kind == RoundIntroKind.Reminder && s.Intro.Picture == RoundIntroPicture.Well, "the reminder card opens on its second level");
                Run(app, p, RoundIntroWell.OpenAt + (WellLook.Seconds * 0.36f) - 0.1f);
                Expect(Shows(p, PlaytestText.T("round.intro.well.title")), "the card shows its title");
            });

            yield return new Fixture(307, "well-small", "Drop's well at the round builder's smallest and largest sizes, in light and dark colours, the numbers readable (spec 006 FR-073)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, SmallWellsLevel(Rounds()));
                Run(app, p, 1.0f);
                Expect(s.Animator.WellCount == SmallWells.Length, "four wells");
                foreach ((int _, int _, int _, int _, char _, int count) in SmallWells)
                {
                    Expect(Shows(p, count.ToString(CultureInfo.InvariantCulture)), "a well shows " + count);
                }
            });
        }

        // Whether a Bloomling is on its way through the air now, from share <paramref name="from"/> of its jump to <paramref name="to"/>.
        private static bool Jumping(RoundLevelScreen s, float from, float to) => s.Animator.ShownWalkers.Any(w =>
        {
            long at = WellLook.JumpAtUs(w);
            float k = (s.Animator.Now - at) / (float)Math.Max(1L, w.Clear - at);
            return w.Well >= 0 && k >= from && k <= to;
        });

        /// <summary>The dev level's taps (the ribbon, the leaves over it, the cream up to the well, then its own pod), then any pod the rules take, until <paramref name="done"/>.</summary>
        internal static void PlayWell(DesignApp app, SkiaPainter p, RoundLevelScreen s, Func<bool> done)
        {
            int[] columns = { 0, 1, 2, 1 };
            int tapped = 0;
            for (int step = 0; step < 6000 && !done(); step++)
            {
                if (step % 21 == 12 && s.Play.Status == RoundStatus.Playing)
                {
                    if (tapped < columns.Length)
                    {
                        TapColumn(s, columns[tapped++]);
                    }
                    else if (s.Play.Timeline.FreeSlots > 1)
                    {
                        TapAny(s);
                    }
                }

                Run(app, p, Frame);
            }

            Expect(done(), "the level came to the moment");
        }

        /// <summary>
        /// The well's dev level (frames 299–304, the playtest check's and the loading check's): Level 162's wreath shown as Level 351,
        /// the middle of its cream ground (columns and rows 14–23 from the top) a well for forty of the dark blue, and the tray
        /// that opens the way to it from the bow below.
        /// </summary>
        internal static RoundLevel WellLevel(RoundContentSet rounds, int number = 351)
        {
            RoundLevel src = rounds.GetLevel(162);
            (char, int)[][] tray =
            {
                new[] { ('P', 9), ('Y', 46), ('E', 45) },
                new[] { ('G', 40), (WellCode, WellQuota), ('R', 40) },
                new[] { ('C', 50), ('C', 50), ('G', 42) },
            };
            return WellsLevel(src, number, tray, new RoundIntroduction(RoundIntroCards.Well, number == 353), (14, 14, 10, 10, WellCode, WellQuota));
        }

        /// <summary>
        /// The same picture with four wells of the sizes the round builder makes (left column, top row, width, height, colour, number):
        /// 5×5, 6×5, 5×7 and 8×6, one black and one white.
        /// </summary>
        internal static RoundLevel SmallWellsLevel(RoundContentSet rounds) => WellsLevel(rounds.GetLevel(162), 351, new[] { new[] { ('P', 9) }, new[] { ('G', 40) }, new[] { ('C', 50) } }, null, SmallWells);

        internal static readonly (int X, int Y, int W, int H, char Code, int Count)[] SmallWells = { (12, 12, 5, 5, 'J', 15), (20, 12, 6, 5, 'R', 20), (12, 19, 5, 7, 'W', 25), (18, 19, 8, 6, 'E', 60) };

        private static RoundLevel WellsLevel(RoundLevel src, int number, (char, int)[][] tray, RoundIntroduction? introduction, params (int X, int Y, int W, int H, char Code, int Count)[] places)
        {
            char[][] rows = ChannelShutterMock.RowsTop(src);
            var wells = new List<RoundWell>();
            foreach ((int x0, int y0, int w, int h, char code, int count) in places)
            {
                var cells = new List<int>();
                for (int y = y0; y < y0 + h; y++)
                {
                    for (int x = x0; x < x0 + w; x++)
                    {
                        rows[y][x] = '.';
                        cells.Add(CellTop(src, x, y));
                    }
                }

                cells.Sort();
                wells.Add(new RoundWell(cells, code, count));
            }

            return ChannelShutterMock.Copy(src, number, rows, src.Entries, tray, wells, introduction, new[] { "well" });
        }
    }
}
