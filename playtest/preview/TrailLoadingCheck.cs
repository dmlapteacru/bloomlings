using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Definitions;
using Bloomlings.Core.Rounds;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Every trail event's page (<see cref="TrailScreen"/>) on a slow phone: a file's picture comes half a second late, a made one a whole
    /// second. The page waits once, when it opens; from then on the whole map scrolled at a fling's speed, a tooltip, a level won and the
    /// way back, a stop opening, and a grand stop that waits, opened and collected, never hold it, and nothing is drawn before it was asked
    /// for in time. On every preview run, for each event the build plays (<see cref="DesignApp.Trails"/>).
    /// </summary>
    public static class TrailLoadingCheck
    {
        private const float Step = 1f / 30f;

        private const int Late = 15, MadeLate = 30;

        public static IEnumerable<string> Run(string root)
        {
            var failures = new List<string>();
            foreach (EventPack pack in Fixtures.EventSeries(root).Where(e => TrailEvents.Make(e.Page) != null))
            {
                string folder = Path.Combine(Path.GetTempPath(), "bloomlings-trail-loading-" + Guid.NewGuid().ToString("N"));
                try
                {
                    failures.AddRange(Trail(root, pack, Path.Combine(folder, "played"), waiting: false));
                    if (TrailEvents.Make(pack.Page)!.Plan.GrandWaits)
                    {
                        failures.AddRange(Trail(root, pack, Path.Combine(folder, "waiting"), waiting: true));
                    }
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

        /// <summary>The page from Home and its levels, or (<paramref name="waiting"/>) a new launch's page on a grand stop still to open: nothing of it was asked for before.</summary>
        private static IEnumerable<string> Trail(string root, EventPack pack, string folder, bool waiting)
        {
            var failures = new List<string>();
            using var painter = new SkiaPainter(540, 1170, new Insets(55, 32), draw: false);
            IPainter proxy = DispatchProxy.Create<IPainter, WinLoadingCheck.PhonePictures>();
            var phone = (WinLoadingCheck.PhonePictures)(object)proxy;
            phone.Painter = painter;
            phone.SpritesLate = Late;
            phone.PicturesLate = MadeLate;
            RoundContentSet rounds = RoundContentSet.Read(path =>
            {
                string file = Path.Combine(root, "content", "game", "rounds", "published", path);
                return File.Exists(file) ? File.ReadAllBytes(file) : null;
            });
            using var app = new DesignApp(folder, new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>()), new Silence(), false, rounds: rounds, events: new[] { pack });
            app.Meta.Save.Progression.HighestCompletedLevel = 30;
            while (app.Overlays.Count > 0)
            {
                app.CloseOverlay();
            }

            app.GoHome();
            TrailSession s = app.Trails[0];
            string name = s.Event.TextPrefix;
            float dt = Step;
            int draws = 0, held = 0, missed = 0;
            var names = new SortedSet<string>(StringComparer.Ordinal);
            bool Draw()
            {
                painter.Now += dt;
                painter.BeginFrame();
                phone.Begin();
                app.Draw(proxy, dt);
                draws++;
                if (phone.Held.Count > 0)
                {
                    held++;
                    names.UnionWith(phone.Held);
                }

                if (phone.Missed.Count > 0)
                {
                    missed++;
                    names.UnionWith(phone.Missed);
                }

                // A held frame stops the page's clock, as the phone's view does.
                dt = phone.Held.Count > 0 ? 0f : Step;
                return phone.Held.Count == 0;
            }

            void Part(string what, Action act, bool counts = true)
            {
                (draws, held, missed) = (0, 0, 0);
                names.Clear();
                act();
                Console.WriteLine($"trail loading: {name}, {what}, {draws} draws, {held} held, {missed} with a picture missing" + (names.Count > 0 ? " (" + string.Join(", ", names.Take(6)) + ")" : string.Empty));
                if (counts && held > 0)
                {
                    failures.Add($"trail loading: {name}, {what} held the page for {held} of {draws} draws, for {string.Join(", ", names.Take(6))}");
                }

                if (counts && missed > 0)
                {
                    failures.Add($"trail loading: {name}, {what} was drawn without a picture for {missed} of {draws} draws: {string.Join(", ", names.Take(6))}");
                }
            }

            void For(float seconds)
            {
                for (float t = 0f; t < seconds; t += Step)
                {
                    Draw();
                }
            }

            void Until(string what, Func<bool> there)
            {
                int most = draws + 900;
                while (draws < most && !there())
                {
                    Draw();
                }

                if (!there())
                {
                    failures.Add($"trail loading: {name}, {what} never came");
                }
            }

            void Play(float seconds, Func<bool>? until)
            {
                for (float t = 0f; t < seconds && (until == null || !until()); t += Step)
                {
                    Draw();
                }
            }

            // The level the page opens, won by its saved solution, its finale left by the button.
            void Win(int level)
            {
                string proofs = Path.Combine(root, "content", "events", pack.Id, "game", "proofs");
                app.PlayTrail();
                RoundLevelScreen round = app.Round!;
                round.SkipGuide();
                round.CloseIntro();
                RoundPlayPreview.PlayUntil(round, RoundJson.ReadProof(File.ReadAllText(Path.Combine(proofs, $"L{level:0000}.json"))), Play, () => round.Won);
                Until("the finale", () => round.EndShownAt >= 0f && round.UiNow - round.EndShownAt >= WinLooks.TapAt + 0.2f);
            }

            void Grand()
            {
                Part("the grand stop coming forward", () =>
                {
                    Until("the grand stop", () => s.CanOpenGrand(app.Now));
                    For(1f);
                });
                Part("its opening", () =>
                {
                    s.OpenGrand(app.Now);
                    For(s.Event.GrandOpenSeconds + 0.5f);
                });
                Part("a pick and Collect", () =>
                {
                    s.Pick(1);
                    For(0.5f);
                    if (s.Collect(app.Now) != EventCredit.Credited)
                    {
                        failures.Add($"trail loading: {name}, Collect paid nothing");
                    }

                    For(s.Event.GrandBackSeconds + 1f);
                });
            }

            if (waiting)
            {
                s.Set(s.Cut.Levels, app.Now);
                For(0.3f);
                phone.Late = true;
                Part("opening from Home on the grand stop waiting", () =>
                {
                    app.OpenTrail(s);
                    Until("the page", () => s.Whole);
                }, counts: false);
                Grand();
                return failures;
            }

            // To the page and what it needs; the first level is played with everything at hand, so what is late is the page's own.
            s.Set(s.Cut.Bound(0) - 2, app.Now);
            For(0.3f);
            phone.Late = true;
            Part("opening from Home", () =>
            {
                app.OpenTrail(s);
                Until("the page", () => s.Whole);
            }, counts: false);
            For(2f);
            Part("the whole map at a fling's speed", () =>
            {
                TrailRegions r = TrailScreen.Regions(painter, s.Event);
                float step = 2f * painter.Height * Step;
                while (s.View < TrailLook.MaxView(r) - 1f && draws < 900)
                {
                    s.Scroll(r, step);
                    Draw();
                }

                while (s.View > 1f && draws < 900)
                {
                    s.Scroll(r, -step);
                    Draw();
                }
            });
            Part("a tooltip", () =>
            {
                TrailRegions r = TrailScreen.Regions(painter, s.Event);
                s.View = TrailLook.Focus(r, 0);
                For(0.2f);
                Box stop = TrailLook.StopBox(r, s.View, 0);
                painter.Dispatch(stop.CenterX, stop.CenterY);
                For(0.5f);
                if (s.Tip.Shown != 0)
                {
                    failures.Add($"trail loading: {name}, a tap opened no tooltip");
                }

                s.CloseTip();
                For(0.3f);
            });

            int wins = s.Wins;
            Win(wins + 1);
            Part("back from a won level", () =>
            {
                app.Round!.Next();
                For(2.5f);
            });
            Win(wins + 2);
            Part("a stop reached, its show and the glide on", () =>
            {
                app.Round!.Next();
                For(s.Event.GlideDelay(0) + s.Event.GlideSeconds + 0.5f);
            });
            if (s.Wins != wins + 2 || s.Game.Reached != 1 || s.Game.Unseen)
            {
                failures.Add($"trail loading: {name}, two levels won, the first stop reached and shown: {s.Wins} wins, {s.Game.Reached} stops, unseen {s.Game.Unseen}");
            }

            if (s.Plan.GrandWaits)
            {
                app.CloseOverlay();
                s.Set(s.Cut.Levels - 1, app.Now);
                app.OpenTrail(s);
                Until("the page at the trail's end", () => s.Whole);
                For(2f);
                s.AddWin(app.Now);
                Grand();
            }

            return failures;
        }
    }
}
