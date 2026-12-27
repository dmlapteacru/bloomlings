using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Definitions;
using Bloomlings.Core.Rounds;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Drop's well on a phone (spec 006 FR-073): the dev level of <see cref="Fixtures.WellLevel"/> played with every picture not seen
    /// before coming some draws after it was asked for, as the phone's workers bring it (<see cref="BudLoadingCheck"/>'s phone).
    /// The page is never held for the well, from the level's first moves to its last stone; and with pictures made in time every
    /// Bloomling is seen in the air and the finish shows its Drop and its stones.
    /// </summary>
    public static class WellLoadingCheck
    {
        private const float Step = 1f / 30f;

        public static IEnumerable<string> Run(string root)
        {
            var failures = new List<string>();
            string published = Path.Combine(root, "content", "game", "rounds", "published");
            if (!File.Exists(Path.Combine(published, "manifest.json")))
            {
                return failures;
            }

            RoundContentSet set = RoundContentSet.Read(path =>
            {
                string file = Path.Combine(published, path);
                return File.Exists(file) ? File.ReadAllBytes(file) : null;
            });
            foreach (int late in new[] { WinLoadingCheck.PhonePictures.PictureDraws, 1_000_000 })
            {
                string folder = Path.Combine(Path.GetTempPath(), "bloomlings-well-loading-" + Guid.NewGuid().ToString("N"));
                try
                {
                    Play(set, folder, late, failures);
                }
                finally
                {
                    if (Directory.Exists(folder))
                    {
                        Directory.Delete(folder, true);
                    }
                }
            }

            return failures;
        }

        private static void Play(RoundContentSet set, string folder, int late, List<string> failures)
        {
            bool never = late > 10_000;
            string name = "well loading" + (never ? ", no new picture ever made" : ", new pictures " + late + " draws late");
            using var painter = new SkiaPainter(540, 1170, new Insets(55, 32), draw: false);
            IPainter proxy = DispatchProxy.Create<IPainter, WinLoadingCheck.PhonePictures>();
            var phone = (WinLoadingCheck.PhonePictures)(object)proxy;
            phone.Painter = painter;
            phone.PicturesLate = late;
            RoundLevel level = Fixtures.WellLevel(set);
            var app = new DesignApp(folder, new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>()), new Silence(), false, rounds: set);
            app.Meta.Save.Progression.HighestCompletedLevel = level.Number - 1;
            while (app.Overlays.Count > 0)
            {
                app.CloseOverlay();
            }

            var s = new RoundLevelScreen(app, level.Number, level, null);
            app.ShowRound(s);
            s.SkipGuide();
            s.CloseIntro();
            RoundAnimator a = s.Animator;
            int held = 0, draws = 0, stones = 0, finish = 0, tapped = 0;
            var names = new SortedSet<string>(StringComparer.Ordinal);
            int[] columns = { 0, 1, 2, 1 };
            for (int i = 0; i < 6000 && a.WellShown(0); i++)
            {
                // The level's own pictures come before the play (its loading waits for them); from its first tap on what is new is late.
                phone.Late = i >= 6;
                if (i % 21 == 12 && tapped < columns.Length)
                {
                    Fixtures.TapColumn(s, columns[tapped++]);
                }
                else if (i % 21 == 12 && s.Play.Timeline.FreeSlots > 1)
                {
                    Fixtures.TapAny(s);
                }

                painter.Now += Step;
                painter.BeginFrame();
                phone.Begin();
                app.Draw(proxy, Step);
                draws++;
                bool Bad(string k) => k.Contains(WellLook.Slot, StringComparison.Ordinal);
                if (phone.Held.Any(Bad))
                {
                    held++;
                    names.UnionWith(phone.Held.Where(Bad));
                }

                float q = a.WellOpenSince(0) / WellLook.Seconds;
                if (q > 0.62f && q < 0.72f)
                {
                    finish++;
                    stones += phone.Shown.Any(k => k.StartsWith(WellLook.Slot + "/stone", StringComparison.Ordinal)) ? 1 : 0;
                }
            }

            if (a.WellShown(0))
            {
                failures.Add(name + ": the well was never full");
            }

            if (held > 0)
            {
                failures.Add($"{name}: the page was held for {held} of {draws} draws, for {string.Join(", ", names.Take(6))}");
            }

            if (finish == 0 || stones < finish)
            {
                failures.Add($"{name}: {stones} of the {finish} draws of its leaving stones showed them");
            }

            Console.WriteLine($"{name}: {draws} draws, {held} held; {stones} of {finish} draws showing its stones");
        }
    }
}
