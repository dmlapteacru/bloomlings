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
    /// Bloom's closed bud on a phone (spec 006 FR-072): the dev level of <see cref="Fixtures.BudLevel"/> played with every picture
    /// not seen before coming some draws after it was asked for, as the phone's workers bring it. From the level's first moves to
    /// the bud's last petal the page is never held (the phone would keep its last frame and drop taps); with pictures made in time the
    /// opening shows its own frames all along, with none ever made the closed bud stands in and the level plays on.
    /// </summary>
    public static class BudLoadingCheck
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
                foreach ((string what, RoundLevel level) in new[]
                {
                    (string.Empty, Fixtures.BudLevel(set)),
                    (" (four small buds)", Fixtures.SmallBudsLevel(set, 20, Fixtures.SmallBuds)),
                })
                {
                    string folder = Path.Combine(Path.GetTempPath(), "bloomlings-bud-loading-" + Guid.NewGuid().ToString("N"));
                    try
                    {
                        Play(set, folder, late, level, what, failures);
                    }
                    finally
                    {
                        if (Directory.Exists(folder))
                        {
                            Directory.Delete(folder, true);
                        }
                    }
                }
            }

            return failures;
        }

        private static void Play(RoundContentSet set, string folder, int late, RoundLevel level, string what, List<string> failures)
        {
            bool never = late > 10_000;
            string name = "bud loading" + what + (never ? ", no new picture ever made" : ", new pictures " + late + " draws late");
            using var painter = new SkiaPainter(540, 1170, new Insets(55, 32), draw: false);
            IPainter proxy = DispatchProxy.Create<IPainter, WinLoadingCheck.PhonePictures>();
            var phone = (WinLoadingCheck.PhonePictures)(object)proxy;
            phone.Painter = painter;
            phone.PicturesLate = late;

            // The opening's frames are dozens: never all made by the time the level shows.
            phone.LateAlways = BudLook.OpenKeys;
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
            int held = 0, draws = 0, opening = 0, own = 0;
            var names = new SortedSet<string>(StringComparer.Ordinal);
            int[] columns = { 0, 1, 2, 0 };
            int tapped = 0;
            for (int i = 0; i < 6000 && !(s.Animator.BudOpenedAt(0) <= s.Animator.Now && !s.Animator.BudShown(0)); i++)
            {
                // The level's own pictures come before the play (its loading waits for them); from its first tap on what is new is late.
                phone.Late = i >= 6;
                if (i % 21 == 12 && tapped < columns.Length)
                {
                    Fixtures.TapColumn(s, columns[tapped++]);
                }

                painter.Now += Step;
                painter.BeginFrame();
                phone.Begin();
                app.Draw(proxy, Step);
                draws++;
                float since = s.Animator.BudOpenSince(0);

                // The bud's own pictures at any time, and as it opens the cubes that lay under it.
                bool Bad(string k) => k.Contains(BudLook.Slot, StringComparison.Ordinal) || (since >= 0f && k.Contains("tile.round", StringComparison.Ordinal));
                if (phone.Held.Any(Bad))
                {
                    held++;
                    names.UnionWith(phone.Held.Where(Bad));
                }

                if (since >= 0f && since < BudLook.EmptyFrom * BudLook.Seconds)
                {
                    opening++;
                    own += phone.Shown.Any(k => k.StartsWith(BudLook.OpenKeys, StringComparison.Ordinal)) ? 1 : 0;
                }
            }

            if (s.Animator.BudClosed(0) || s.Animator.BudShown(0))
            {
                failures.Add(name + ": the bud never finished its opening");
            }

            if (held > 0)
            {
                failures.Add($"{name}: the page was held for {held} of {draws} draws, for {string.Join(", ", names.Take(6))}");
            }

            if (opening < 20 || (!never && own < opening) || (never && own > 0))
            {
                failures.Add($"{name}: {own} of the opening's {opening} draws showed one of its frames");
            }

            Console.WriteLine($"{name}: {draws} draws, {held} held; {own} of the opening's {opening} draws showing its frames");
        }
    }
}
