using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Bloom's seed on a phone (spec 006 FR-074): the dev level of <see cref="Fixtures.SeedLevel"/> played with every picture not seen
    /// before coming some draws after it was asked for, as the phone's workers bring it (<see cref="WellLoadingCheck"/>'s phone). From
    /// its pod's tap to the new pod's landing the page is never held for it, and the dashed places show all through the choice: what it
    /// needs is asked for with the tray.
    /// </summary>
    public static class SeedLoadingCheck
    {
        private const float Step = 1f / 30f;

        public static IEnumerable<string> Run(string root)
        {
            var failures = new List<string>();
            if (!File.Exists(Path.Combine(root, "content", "game", "rounds", "published", "manifest.json")))
            {
                return failures;
            }

            foreach (int late in new[] { WinLoadingCheck.PhonePictures.PictureDraws, 1_000_000 })
            {
                SlowPhone.InFolder("seed-loading", folder => Play(root, folder, late, failures));
            }

            return failures;
        }

        private static void Play(string root, string folder, int late, List<string> failures)
        {
            bool never = late > 10_000;
            string name = "seed loading" + (never ? ", no new picture ever made" : ", new pictures " + late + " draws late");
            using var painter = new SkiaPainter(540, 1170, new Insets(55, 32), draw: false);
            IPainter proxy = DispatchProxy.Create<IPainter, WinLoadingCheck.PhonePictures>();
            var phone = (WinLoadingCheck.PhonePictures)(object)proxy;
            phone.Painter = painter;
            phone.PicturesLate = late;
            RoundLevelScreen s = Fixtures.OpenSeedLevel(root, folder);
            RoundAnimator a = s.Animator;
            char child = s.Round.Pods[s.Round.Seeds[0].Child].Code;
            int held = 0, draws = 0, choosing = 0, dashed = 0;
            var names = new SortedSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < 3000 && (a.SeedPlantedAt(0) > a.Now || a.SeedMoving); i++)
            {
                // The level's own pictures come before the play (its loading waits for them); from its first tap on what is new is late.
                phone.Late = i >= 6;
                if (i == 12)
                {
                    Fixtures.TapColumn(s, Fixtures.SeedParent);
                }

                float waits = a.ChoosingSeed >= 0 ? a.SecondsSince(a.SeedChoiceAt(0)) : -1f;
                if (waits > 1.5f)
                {
                    s.Plant(0, a.Level.Seeds[0].Columns[0]);
                }

                painter.Now += Step;
                painter.BeginFrame();
                phone.Begin();
                s.App.Draw(proxy, Step);
                draws++;

                // Its own pictures, the new pod's cubes, Bloom, and the pods that wait under it once it is planted; the level's own play is every level's.
                bool Bad(string k) => k.Contains(SeedLook.Slot, StringComparison.Ordinal) || k.StartsWith("sprite/", StringComparison.Ordinal)
                    || k.Contains("pod.cube/" + child + "/", StringComparison.Ordinal) || k.Contains("/Waiting@", StringComparison.Ordinal);
                if (phone.Held.Any(Bad))
                {
                    held++;
                    names.UnionWith(phone.Held.Where(Bad));
                }

                if (waits > 0.6f && waits < 1.4f)
                {
                    choosing++;
                    dashed += phone.Shown.Any(k => k.StartsWith(SeedLook.Slot + "/dashes", StringComparison.Ordinal)) ? 1 : 0;
                }
            }

            if (a.SeedPlantedAt(0) > a.Now)
            {
                failures.Add(name + ": the seed was never planted");
            }

            if (held > 0)
            {
                failures.Add($"{name}: the page was held for {held} of {draws} draws, for {string.Join(", ", names.Take(6))}");
            }

            if (choosing == 0 || dashed < choosing)
            {
                failures.Add($"{name}: {dashed} of the {choosing} draws of the choice showed its places");
            }

            Console.WriteLine($"{name}: {draws} draws, {held} held; {dashed} of {choosing} draws of the choice showing its places" + (names.Count > 0 ? " (" + string.Join(", ", names.Take(8)) + ")" : string.Empty));
        }
    }
}
