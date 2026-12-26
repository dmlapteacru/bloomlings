using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Rounds;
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
        public static IEnumerable<string> Run(string root)
        {
            var failures = new List<string>();
            foreach (EventPack pack in Fixtures.EventSeries(root).Where(e => TrailEvents.Make(e.Page) != null))
            {
                SlowPhone.InFolder("trail-loading", folder =>
                {
                    Trail(root, pack, Path.Combine(folder, "played"), waiting: false, failures);
                    if (TrailEvents.Make(pack.Page)!.Plan.GrandWaits)
                    {
                        Trail(root, pack, Path.Combine(folder, "waiting"), waiting: true, failures);
                    }
                });
            }

            return failures;
        }

        /// <summary>The page from Home and its levels, or (<paramref name="waiting"/>) a new launch's page on a grand stop still to open: nothing of it was asked for before.</summary>
        private static void Trail(string root, EventPack pack, string folder, bool waiting, List<string> failures)
        {
            using var phone = new SlowPhone($"trail loading: {TrailEvents.Make(pack.Page)!.TextPrefix}", root, pack, folder, failures);
            DesignApp app = phone.App;
            SkiaPainter painter = phone.Painter;
            TrailSession s = app.Trails[0];

            void Grand()
            {
                phone.Part("the grand stop coming forward", () =>
                {
                    phone.Until("the grand stop", () => s.CanOpenGrand(app.Now));
                    phone.For(1f);
                });
                phone.Part("its opening", () =>
                {
                    s.OpenGrand(app.Now);
                    phone.For(s.Event.GrandOpenSeconds + 0.5f);
                });
                phone.Part("a pick and Collect", () =>
                {
                    s.Pick(1);
                    phone.For(0.5f);
                    if (s.Collect(app.Now) != EventCredit.Credited)
                    {
                        phone.Fail("Collect paid nothing");
                    }

                    phone.For(s.Event.GrandBackSeconds + 1f);
                });
            }

            if (waiting)
            {
                s.Set(s.Cut.Levels, app.Now);
                phone.For(0.3f);
                phone.Slow();
                phone.Part("opening from Home on the grand stop waiting", () =>
                {
                    app.OpenTrail(s);
                    phone.Until("the page", () => s.Whole);
                }, counts: false);
                Grand();
                return;
            }

            // To the page and what it needs; the first level is played with everything at hand, so what is late is the page's own.
            s.Set(s.Cut.Bound(0) - 2, app.Now);
            phone.For(0.3f);
            phone.Slow();
            phone.Part("opening from Home", () =>
            {
                app.OpenTrail(s);
                phone.Until("the page", () => s.Whole);
            }, counts: false);
            phone.For(2f);
            phone.Part("the whole map at a fling's speed", () =>
            {
                TrailRegions r = TrailScreen.Regions(painter, s.Event);
                float step = 2f * painter.Height * SlowPhone.Step;
                while (s.View < TrailLook.MaxView(r) - 1f && phone.Draws < 900)
                {
                    s.Scroll(r, step);
                    phone.Draw();
                }

                while (s.View > 1f && phone.Draws < 900)
                {
                    s.Scroll(r, -step);
                    phone.Draw();
                }
            });
            phone.Part("a tooltip", () =>
            {
                TrailRegions r = TrailScreen.Regions(painter, s.Event);
                s.View = TrailLook.Focus(r, 0);
                phone.For(0.2f);
                Box stop = TrailLook.StopBox(r, s.View, 0);
                painter.Dispatch(stop.CenterX, stop.CenterY);
                phone.For(0.5f);
                if (s.Tip.Shown != 0)
                {
                    phone.Fail("a tap opened no tooltip");
                }

                s.CloseTip();
                phone.For(0.3f);
            });

            int wins = s.Wins;
            phone.Win(app.PlayTrail, wins + 1);
            phone.Part("back from a won level", () =>
            {
                app.Round!.Next();
                phone.For(2.5f);
            });
            phone.Win(app.PlayTrail, wins + 2);
            phone.Part("a stop reached, its show and the glide on", () =>
            {
                app.Round!.Next();
                phone.For(s.Event.GlideDelay(0) + s.Event.GlideSeconds + 0.5f);
            });
            if (s.Wins != wins + 2 || s.Game.Reached != 1 || s.Game.Unseen)
            {
                phone.Fail($"two levels won, the first stop reached and shown: {s.Wins} wins, {s.Game.Reached} stops, unseen {s.Game.Unseen}");
            }

            if (s.Plan.GrandWaits)
            {
                app.CloseOverlay();
                s.Set(s.Cut.Levels - 1, app.Now);
                app.OpenTrail(s);
                phone.Until("the page at the trail's end", () => s.Whole);
                phone.For(2f);
                s.AddWin(app.Now);
                Grand();
            }
        }
    }
}
