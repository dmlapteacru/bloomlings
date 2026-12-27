using System;
using System.Collections.Generic;
using System.IO;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Definitions;
using Bloomlings.Core.Rounds;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Bloom's closed bud in the game (spec 006 FR-072; the owner's look A of 2026-12-24; frames 289–295). The wave L251–L300 is
    /// not built yet, so the frames play a dev level made here as the approved look's mock did: Level 91's picture shown as
    /// "Level 251", its vase's lens (10×12 cells, all its Z and A cubes) under a bud counting <see cref="BudCount"/> cubes of any
    /// material, the tray leading with E and O by the entrance and Z (only under the bud) taken too early. Every frame is the
    /// game's own screen, played by the rules: the closed bud; counting with sparks flying to it; Bloom's tap; the lotus
    /// opening; the patch's cubes as ordinary work after it; and the introduction and reminder cards.
    /// </summary>
    public static partial class Fixtures
    {
        /// <summary>The dev level's count: the E pod by the entrance and some of the O one.</summary>
        private const int BudCount = 60;

        public static IEnumerable<Fixture> Buds(string root)
        {
            RoundContentSet? rounds = null;
            RoundContentSet Rounds()
            {
                string folder = Path.Combine(root, "content", "game", "rounds", "published");
                return rounds ??= RoundContentSet.Read(path =>
                {
                    string file = Path.Combine(folder, path);
                    return File.Exists(file) ? File.ReadAllBytes(file) : null;
                });
            }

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

            // The mock's taps (E, O, Z too early, W), then any pod the rules take, until the condition holds.
            void PlayUntil(DesignApp app, SkiaPainter p, RoundLevelScreen s, Func<bool> done)
            {
                int[] columns = { 0, 1, 2, 0 };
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
            }

            yield return new Fixture(289, "bud-closed", "Bloom's closed bud: the leaf cushion over the vase's lens, the bud and its golden counter (spec 006 FR-072)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, BudLevel(Rounds()));
                Run(app, p, 1.0f);
                RoundAnimator a = s.Animator;
                Expect(p.Slots.Contains(BudLook.Slot), "the bud is drawn");
                Expect(a.BudClosed(0) && a.BudLeft(0) == BudCount, "closed, the counter at its count");
                Expect(a.UnderClosedBud(s.Round.Buds[0].Cells[0]), "its cells are no targets");
                Expect(Shows(p, BudCount.ToString(System.Globalization.CultureInfo.InvariantCulture)), "the counter shows the count");
            });

            yield return new Fixture(290, "bud-counting", "Bloom's closed bud: every cube cleared anywhere, of any colour, flying to the counter as a spark (spec 006 FR-072)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, BudLevel(Rounds()));
                RoundAnimator a = s.Animator;
                PlayUntil(app, p, s, () =>
                {
                    long at = a.BudCountedAt;
                    int left = a.BudLeft(0);
                    return left <= BudCount - 14 && left > 20 && at != RoundAnimator.Before && a.Now - at > 60_000 && a.Now - at < 140_000;
                });

                Expect(a.BudClosed(0) && a.BudLeft(0) < BudCount, "the counter counts the cubes of every material cleared anywhere");
                Expect(s.Play.Timeline.State.BudLeft(0) <= a.BudLeft(0), "the rules are as far or further");
            });

            yield return new Fixture(291, "bud-tap", "Bloom's closed bud: the count reached, Bloom hopping in and tapping the counter, which bursts (spec 006 FR-072)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, BudLevel(Rounds()));
                PlayUntil(app, p, s, () => s.Animator.BudOpenSince(0) >= BudLook.Seconds * 0.25f);
                Expect(!s.Play.Timeline.State.BudClosed![0], "the rules opened the bud at its count");
                Expect(s.Animator.BudOpenSince(0) >= 0f, "its opening plays");
            });

            yield return new Fixture(292, "bud-opening", "Bloom's closed bud: the bud unfurled into a lotus round its golden heart, the leaves drawing back (spec 006 FR-072)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, BudLevel(Rounds()));
                PlayUntil(app, p, s, () => s.Animator.BudOpenSince(0) >= BudLook.Seconds * 0.55f);
                Expect(s.Animator.BudOpening, "the opening plays");
            });

            yield return new Fixture(293, "bud-open", "Bloom's closed bud: opened, its cubes ordinary work, the walkers eating them (spec 006 FR-072)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, BudLevel(Rounds()));
                RoundAnimator a = s.Animator;
                PlayUntil(app, p, s, () => !a.BudShown(0) && a.Now - a.BudOpenedAt(0) > 2_500_000);
                Expect(!a.BudShown(0) && !a.UnderClosedBud(s.Round.Buds[0].Cells[0]), "the bud is gone, its cells are targets");
            });

            yield return new Fixture(296, "bud-small", "Bloom's closed bud at the sizes the round builder makes: 5×5, 4×4, 8×4 and 4×8 at the board's edge, each counter readable (spec 006 FR-072)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, SmallBudsLevel(Rounds(), 125, SmallBuds));
                Run(app, p, 1.0f);
                Expect(s.Animator.BudCount == SmallBuds.Length && s.Animator.BudClosed(3), "four closed buds");
            });

            yield return new Fixture(297, "bud-small-tap", "Bloom's closed bud, small ones: Bloom beside each patch, from the left at the board's right edge (spec 006 FR-072)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, SmallBudsLevel(Rounds(), 20, SmallBuds));
                PlayUntil(app, p, s, () => s.Animator.BudOpenSince(0) >= BudLook.Seconds * 0.24f);
                Expect(s.Animator.BudOpening, "their openings play");
            });

            yield return new Fixture(298, "bud-small-open", "Bloom's closed bud, small ones: the lotuses open (spec 006 FR-072)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, SmallBudsLevel(Rounds(), 20, SmallBuds));
                PlayUntil(app, p, s, () => s.Animator.BudOpenSince(0) >= BudLook.Seconds * 0.5f);
                Expect(s.Animator.BudOpening, "their openings play");
            });

            yield return new Fixture(294, "bud-intro", "Bloom's closed bud: its introduction card on its first level (L251; spec 006 FR-072)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, BudLevel(Rounds(), new RoundIntroduction(RoundIntroCards.Bud, false)), intro: true);
                Expect(s.Intro != null && s.Intro.Picture == RoundIntroPicture.Bud, "the bud's card opens on its first level");
                Run(app, p, RoundIntroBud.OpenAt + (BudLook.Seconds * 0.5f));
                Expect(Shows(p, PlaytestText.T("round.intro.bud.title")), "the card shows its title");
            });

            yield return new Fixture(295, "bud-reminder", "Bloom's closed bud: its reminder card on its second level (L253; spec 006 FR-072)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, BudLevel(Rounds(), new RoundIntroduction(RoundIntroCards.Bud, true), 253), intro: true);
                Expect(s.Intro != null && s.Intro.Kind == RoundIntroKind.Reminder && s.Intro.Picture == RoundIntroPicture.Bud, "the reminder card opens on its second level");
                Run(app, p, RoundIntroBud.FirstCount + (RoundIntroBud.CountStep * 2.6f));
                Expect(Shows(p, PlaytestText.T("round.intro.bud.title")), "the card shows its title");
            });
        }

        /// <summary>
        /// The dev level with small buds of the sizes the round builder makes (each: its left column, its top row, its width and height on
        /// Level 91's picture), all counting <paramref name="count"/> cubes: 5×5, 4×4, 8×4, and 4×8 at the board's right edge.
        /// </summary>
        internal static RoundLevel SmallBudsLevel(RoundContentSet rounds, int count, params (int X, int Y, int W, int H)[] places)
        {
            RoundLevel big = BudLevel(rounds);
            var buds = new List<RoundBud>();
            foreach ((int x0, int y0, int w, int h) in places)
            {
                var cells = new List<int>();
                for (int y = y0; y < y0 + h; y++)
                {
                    for (int x = x0; x < x0 + w; x++)
                    {
                        cells.Add(CellTop(big, x, y));
                    }
                }

                cells.Sort();
                buds.Add(new RoundBud(cells, count));
            }

            return new RoundLevel(big.Number, big.Width, big.Height, big.RowsBottomFirst, big.Pods, big.Tray, big.Entries, pictureId: big.PictureId, pictureVersion: big.PictureVersion, buds: buds.ToArray());
        }

        internal static readonly (int X, int Y, int W, int H)[] SmallBuds = { (17, 17, 5, 5), (4, 17, 4, 4), (16, 29, 8, 4), (33, 16, 4, 8) };

        // Taps the top pod of tray column <paramref name="column"/> if the rules take it now.
        internal static void TapColumn(RoundLevelScreen s, int column)
        {
            foreach (int pod in s.Round.Tray[column])
            {
                if (s.Play.Check(RoundAction.Tap(pod)) == RoundRefusal.None)
                {
                    s.Tap(pod);
                    return;
                }
            }
        }

        // Taps the first pod the rules take now.
        internal static void TapAny(RoundLevelScreen s)
        {
            foreach (IReadOnlyList<int> column in s.Round.Tray)
            {
                foreach (int pod in column)
                {
                    if (s.Play.Check(RoundAction.Tap(pod)) == RoundRefusal.None)
                    {
                        s.Tap(pod);
                        return;
                    }
                }
            }
        }

        /// <summary>
        /// The bud's dev level (frames 289–295, and the playtest check's): Level 91's picture shown as Level 251 with the approved
        /// mock's tray (E 50, W 51, E 50 / O 46, Y 44 / Z 40, A 20, S 40, the rest of every material after them) and a bud over
        /// the vase's lens (columns 15–24, rows 15–26 from the top) counting <see cref="BudCount"/> cubes of any material.
        /// </summary>
        internal static RoundLevel BudLevel(RoundContentSet rounds, RoundIntroduction? introduction = null, int number = 251)
        {
            RoundLevel src = rounds.GetLevel(91);
            var cells = new List<int>();
            for (int y = 15; y <= 26; y++)
            {
                for (int x = 15; x <= 24; x++)
                {
                    cells.Add(CellTop(src, x, y));
                }
            }

            cells.Sort();
            (char, int)[][] tray =
            {
                new[] { ('E', 50), ('W', 51), ('E', 50) },
                new[] { ('O', 46), ('Y', 44) },
                new[] { ('Z', 40), ('A', 20), ('S', 40) },
            };
            RoundLevel copy = ChannelShutterMock.Copy(src, number, ChannelShutterMock.RowsTop(src), src.Entries, tray);
            return new RoundLevel(number, copy.Width, copy.Height, copy.RowsBottomFirst, copy.Pods, copy.Tray, copy.Entries, introduction: introduction, pictureId: src.PictureId, pictureVersion: src.PictureVersion, buds: new[] { new RoundBud(cells, BudCount) });
        }
    }
}
