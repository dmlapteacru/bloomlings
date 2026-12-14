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
    /// Twig's repair of the fifth place in the game (spec 006 FR-071; the owner's look B of 2026-12-13; frames 284–288). The
    /// wave L201–L250 is still being built, so the frames play a dev level made here from a published one, as the look mock
    /// did: Level 7's picture and pods with a repair of its most common material (a quarter of its cubes, a multiple of 5),
    /// shown as "Level 201". Every frame is the game's own screen, played by the rules: four places and the fifth boarded up
    /// with its tag; the tag counting with a spark flying to it; Twig hammering as the planks pop off; the five places after;
    /// and the introduction card.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> Repairs(string root)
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

            // Taps pods, the repair's material first, until the condition holds (at most a few hundred frames a tap).
            void PlayUntil(DesignApp app, SkiaPainter p, RoundLevelScreen s, Func<bool> done)
            {
                char code = s.Round.Repair!.Code;
                for (int step = 0; step < 4000 && !done(); step++)
                {
                    if (step % 6 == 0 && s.Play.Status == RoundStatus.Playing)
                    {
                        TapRepairFirst(s, code);
                    }

                    Run(app, p, Frame);
                }
            }

            yield return new Fixture(284, "repair-broken", "Repair of the fifth place: four places and the fifth boarded up with its tag (spec 006 FR-071)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, RepairLevel(Rounds()));
                Run(app, p, 1.0f);
                Expect(p.Slots.Contains(RepairLook.Slot), "the boarded-up place is drawn");
                Expect(s.Animator.PlaceCount == 4 && s.Animator.RowPlaces == 5 && s.Animator.RepairPlace == 4, "four places, the fifth broken at the row's right");
                Expect(s.Animator.RepairLeft == s.Round.Repair!.Count, "the tag starts at its count");
            });

            yield return new Fixture(285, "repair-counting", "Repair of the fifth place: the tag counting its material's cubes, a spark flying to it (spec 006 FR-071)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, RepairLevel(Rounds()));
                int count = s.Round.Repair!.Count;
                PlayUntil(app, p, s, () =>
                {
                    long at = s.Animator.RepairCountedAt;
                    int left = s.Animator.RepairLeft;
                    return left <= count - 4 && left > 2 && at != RoundAnimator.Before && s.Animator.Now - at > 150_000 && s.Animator.Now - at < 280_000;
                });

                Expect(s.Animator.RepairLeft < count && s.Animator.RepairBroken, "the tag counts the cubes of its material cleared anywhere");
                Expect(s.Play.Timeline.State.Broken, "the rules still hold four places");
            });

            yield return new Fixture(286, "repair-hammer", "Repair of the fifth place: the count reached, Twig hammering, the planks popping off (spec 006 FR-071)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, RepairLevel(Rounds()));
                PlayUntil(app, p, s, () => s.Animator.RepairSince() >= RepairLook.Seconds * 0.4f);
                Expect(s.Animator.RepairSince() >= 0f, "Twig repairs the place when the count is reached");
                Expect(!s.Play.Timeline.State.Broken && s.Play.Timeline.State.Slots.Length == 5, "the rules hold five places from the event");
            });

            yield return new Fixture(287, "repair-done", "Repair of the fifth place: five places to the end, the fifth taking a pod (spec 006 FR-071)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, RepairLevel(Rounds()));
                PlayUntil(app, p, s, () => s.Animator.PlaceCount == 5 && s.Animator.RepairSince() < 0f && s.Animator.PodIn(4) >= 0);
                Expect(s.Animator.PlaceCount == 5 && s.Animator.RepairPlace < 0, "five places, the repair played");
                Run(app, p, 0.5f);
            });

            yield return new Fixture(288, "repair-intro", "Repair of the fifth place: its introduction card on its first level (L201; spec 006 FR-071)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, RepairLevel(Rounds(), new RoundIntroduction(RoundIntroCards.Repair, false)), intro: true);
                Expect(s.Intro != null && s.Intro.Picture == RoundIntroPicture.Repair, "the repair's card opens on its first level");
                Run(app, p, RoundIntroRepair.RepairAt + (RepairLook.Seconds * 0.4f));
                Expect(Shows(p, "The fifth place"), "the card shows its title");
            });
        }

        // Taps the top pod of the repair's material a column offers, else any pod the rules take now.
        private static void TapRepairFirst(RoundLevelScreen s, char code)
        {
            int any = -1;
            foreach (IReadOnlyList<int> column in s.Round.Tray)
            {
                foreach (int pod in column)
                {
                    if (s.Play.Check(RoundAction.Tap(pod)) != RoundRefusal.None)
                    {
                        continue;
                    }

                    if (s.Round.Pods[pod].Code == code)
                    {
                        s.Tap(pod);
                        return;
                    }

                    any = any < 0 ? pod : any;
                }
            }

            if (any >= 0 && s.Play.Timeline.FreeSlots > 1)
            {
                s.Tap(any);
            }
        }

        /// <summary>
        /// The repair's dev level (frames 284–288): Level 7's picture and pods with a repair of its most common material, a
        /// quarter of its cubes rounded down to a multiple of 5, shown as Level 201.
        /// </summary>
        private static RoundLevel RepairLevel(RoundContentSet rounds, RoundIntroduction? introduction = null)
        {
            RoundLevel src = rounds.GetLevel(7);
            var counts = new Dictionary<char, int>();
            foreach (string row in src.RowsBottomFirst)
            {
                foreach (char ch in row)
                {
                    if (ch != '#' && ch != '.')
                    {
                        counts[ch] = counts.TryGetValue(ch, out int n) ? n + 1 : 1;
                    }
                }
            }

            (char code, int cells) = counts.OrderByDescending(kv => kv.Value).ThenBy(kv => kv.Key).Select(kv => (kv.Key, kv.Value)).First();
            int count = Math.Max(5, cells / 4 / 5 * 5);
            return new RoundLevel(201, src.Width, src.Height, src.RowsBottomFirst, src.Pods, src.Tray, src.Entries, introduction: introduction, pictureId: src.PictureId, pictureVersion: src.PictureVersion, repair: new RoundRepair(code, count));
        }
    }
}
