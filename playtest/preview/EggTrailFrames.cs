using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Definitions;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Egg Trail, Easter's map page (the owner's word of 2026-12-25; frames 880–895): the page at the start, the prints running up after a win, an egg
    /// cracking, its rewards, the way on, a tooltip, the trail's middle and its top, the golden egg waiting, breaking, open with an avatar chosen, a
    /// Collect that could not be written, the trail done, the explainer. Its series is Easter's of <c>content/events/events.json</c>; without its
    /// published set the frames are skipped. <see cref="EggTrailFilm"/> plays the same page as a film.
    /// </summary>
    public static partial class Fixtures
    {
        /// <summary>A fresh app with Easter's series alone, 30 levels won, in Easter week; null when the series is not published.</summary>
        internal static DesignApp? EggTrailApp(string root, string data)
        {
            EventPack[] pack = EventSeries(root).Where(e => e.Page == "egg_trail").ToArray();
            if (pack.Length == 0)
            {
                return null;
            }

            RoundContentSet rounds = RoundContentSet.Read(path =>
            {
                string file = Path.Combine(root, "content", "game", "rounds", "published", path);
                return File.Exists(file) ? File.ReadAllBytes(file) : null;
            });
            var app = new DesignApp(data, new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>()), new Silence(), false, rounds: rounds, events: pack);
            app.LocalClock = () => new DateTime(2027, 3, 22, 12, 0, 0, DateTimeKind.Local);
            app.Meta.Save.Progression.HighestCompletedLevel = 30;
            return app;
        }

        internal static TrailSession EggTrailOf(DesignApp app) => app.TrailOf(TrailPlans.EggTrail.EventId)!;

        internal static TrailRegions EggTrailPage(SkiaPainter p) => TrailLook.Page(EggTrailLook.Map, new Box(0f, 0f, p.Width, p.Height), ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));

        internal static Box EggTrailStop(SkiaPainter p, TrailSession s, int stop) => TrailLook.StopBox(EggTrailPage(p), s.View, stop);

        /// <summary>A trail page's bar: a tap on every stop's picture it shows opens that stop's tooltip <paramref name="slot"/>, a tap elsewhere lets it go; <paramref name="last"/>'s stays open.</summary>
        internal static void TapBarStops(DesignApp app, SkiaPainter p, TrailSession s, TrailRegions r, string slot, int last)
        {
            int[] shown = Enumerable.Range(0, s.Plan.Stops).Where(k => s.BarBoxes[k].HasValue).ToArray();
            Expect(shown.Length > 1 && shown.Contains(s.Track.Final) && shown.Contains(last), "the bar shows the next stops and the grand one");
            foreach (int k in shown.Where(k => k != last).Append(last))
            {
                Tap(p, s.BarBoxes[k]!.Value);
                Run(app, p, 0.5f);
                Expect(s.Tip.Shown >= 0 && s.OnBar(s.Tip.Shown) && s.StopOf(s.Tip.Shown) == k && p.Slots.Contains(slot), $"a tap on stop {k + 1} on the bar opens its tooltip");
                if (k != last)
                {
                    Tap(p, r.Logo);
                    Run(app, p, 0.4f);
                    Expect(s.Tip.Shown < 0 && app.IsOpen(Overlay.Trail), "a tap elsewhere lets it go");
                }
            }
        }

        public static IEnumerable<Fixture> EggTrail(string root)
        {
            if (EventSeries(root).All(e => e.Page != "egg_trail"))
            {
                yield break;
            }

            const float arrive = EggTrailLook.Arrive, breaks = arrive + EggTrailLook.Breaks;

            // The wins that reach stop k less one.
            int Before(int k) => new TrailCut(52, 10).Bound(k) - 1;

            // The page with so many wins, at rest on the next egg.
            (DesignApp App, TrailSession S) At(SkiaPainter p, string data, int wins, float rest = 0.6f)
            {
                DesignApp app = EggTrailApp(root, data)!;
                TrailSession s = EggTrailOf(app);
                s.Set(wins, app.Now);
                app.GoHome();
                RunTo(app, p, 1.5f);
                app.OpenTrail(s);
                Run(app, p, rest);
                return (app, s);
            }

            yield return new Fixture(880, "eggtrail-open", "Egg Trail: its page from Home's bubble at the trail's start, the first egg in its nest in view, the bar at 0 with the golden egg at its end, the Level button with 1 in an egg", (p, data) =>
            {
                DesignApp app = EggTrailApp(root, data)!;
                app.GoHome();
                RunTo(app, p, 1.5f);
                Expect(Shows(p, PlaytestText.T("eggtrail.bubble")), "Home shows Egg Trail's bubble");
                Tap(p, HomeScreen.BubbleBox(ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p)), app, "event:easter"));
                Run(app, p, 1f);
                Expect(app.IsOpen(Overlay.Trail), "the bubble opens the page");
                TrailSession s = EggTrailOf(app);
                TrailRegions r = EggTrailPage(p);
                Expect(s.Cut.Stops == 10 && s.Cut.Levels == 52, "the series' 52 levels on the map's 10 eggs");
                Expect(Shows(p, PlaytestText.F("eggtrail.count", 0, s.Cut.Bound(0))) && Shows(p, PlaytestText.T("eggtrail.level")) && Shows(p, "1"), "no wins yet, level 1 next");
                foreach (string slot in new[] { "", ".map", ".egg", ".logo", ".level", ".number", ".butterfly" })
                {
                    Expect(p.Slots.Contains("ui.eggtrail" + slot), "ui.eggtrail" + slot);
                }

                Box egg = EggTrailStop(p, s, 0);
                Expect(egg.Top > r.Test.Bottom && egg.Bottom < r.Level.Top, "the first egg between the bar and the button");
                Expect(new[] { r.Info, r.Close, r.Logo, r.Timer, r.Bar, r.Test, r.Level }.All(b => b.Within(r.Safe)), "the header, the bar and the buttons in the safe area");
                Expect(Enumerable.Range(0, 2).All(k => p.DrawnCells.Contains((PainterBase.DecorPrefix + EggTrailSheet.Whole[k].Sheet, EggTrailSheet.Whole[k].Source))), "the next egg and the one after it whole");
            });

            yield return new Fixture(881, "eggtrail-prints", "Egg Trail: a win's prints running on up the trail, toes ahead, each with a little dust", (p, data) =>
            {
                (DesignApp app, TrailSession s) = At(p, data, 7);
                Tap(p, EggTrailPage(p).Test);
                Run(app, p, EggTrailLook.WalkDelay + (0.62f * EggTrailLook.WalkSeconds));
                Expect(s.Wins == 8 && p.Slots.Contains("ui.eggtrail.prints"), "the win's prints");
            });

            yield return new Fixture(882, "eggtrail-crack", "Egg Trail: the prints reached the first egg: it rocks and a crack runs round it, the camera nearer", (p, data) =>
            {
                (DesignApp app, TrailSession s) = At(p, data, Before(0));
                Tap(p, EggTrailPage(p).Test);
                Run(app, p, arrive + 0.6f);
                Expect(s.ReachedNew && s.Cut.Reached(s.Wins) == 1, "the fifth win reaches the first egg");
            });

            yield return new Fixture(883, "eggtrail-rewards", "Egg Trail: the egg broken open: its light, blossoms and bits of its shell, its top flying over, its rewards rising out of it", (p, data) =>
            {
                (DesignApp app, _) = At(p, data, Before(1));
                Tap(p, EggTrailPage(p).Test);
                Run(app, p, breaks + 0.62f);
                Expect(p.Slots.Contains("ui.eggtrail.light"), "its light");
            });

            yield return new Fixture(884, "eggtrail-hang", "Egg Trail: the rewards over the open egg with their counts, its top lying on the grass beside the nest", (p, data) =>
            {
                (DesignApp app, TrailSession s) = At(p, data, Before(2));
                Tap(p, EggTrailPage(p).Test);
                Run(app, p, breaks + 1.45f);
                Expect(s.ReachedNew && Shows(p, PlaytestText.F("bloompass.plus", NumberText.Group(s.Plan.Chests[2].Coins))), "the third egg's coins hang over it");
            });

            yield return new Fixture(885, "eggtrail-on", "Egg Trail: the rewards gone, the check on the open egg, the camera drawing back on the way to the next", (p, data) =>
            {
                (DesignApp app, TrailSession s) = At(p, data, Before(3));
                Tap(p, EggTrailPage(p).Test);
                Run(app, p, arrive + EggTrailLook.GoOn + 0.75f);
                Expect(s.GlideStop == 4, "on to the fifth egg");
            });

            yield return new Fixture(886, "eggtrail-tip", "Egg Trail: a tap on the next egg opens its tooltip: how many levels more, and what it holds", (p, data) =>
            {
                (DesignApp app, TrailSession s) = At(p, data, 23);
                Tap(p, EggTrailStop(p, s, s.NextStop));
                Run(app, p, 0.5f);
                Expect(s.Tip.Shown == s.NextStop && p.Slots.Contains("ui.reward.tip"), "the game's reward tooltip");
            });

            yield return new Fixture(887, "eggtrail-top", "Egg Trail: the map's top: the golden egg with its crown and wings on its stage before the hills", (p, data) =>
            {
                (_, TrailSession s) = At(p, data, 50, 1.2f);
                Expect(s.NextStop == 9 && p.Slots.Contains("ui.eggtrail.golden"), "the golden egg next");
            });

            yield return new Fixture(894, "eggtrail-golden-tip", "Egg Trail: the golden egg's tooltip: its coins, boosters, frame and one avatar of two", (p, data) =>
            {
                (DesignApp app, TrailSession s) = At(p, data, 47);
                Tap(p, EggTrailStop(p, s, 9));
                Run(app, p, 0.5f);
                Expect(s.Tip.Shown == 9 && Shows(p, PlaytestText.F("eggtrail.one_of", 2)), "one of the two avatars is the player's");
            });

            yield return new Fixture(897, "eggtrail-bar-tip", "Egg Trail: a tap on an egg on the bar opens its tooltip under the bar, the golden one's too (the owner's word of 2026-12-27)", (p, data) =>
            {
                (DesignApp app, TrailSession s) = At(p, data, 23);
                TapBarStops(app, p, s, EggTrailPage(p), "ui.reward.tip", s.Track.Final);
            });

            yield return new Fixture(895, "eggtrail-golden-explainer", "Egg Trail: the explainer with the golden egg next: its caption under it, the bar's beside it", (p, data) =>
            {
                (DesignApp app, _) = At(p, data, 47);
                Tap(p, EggTrailPage(p).Info);
                Run(app, p, 4f);
                Expect(app.IsOpen(Overlay.Explainer), "the explainer");
            });

            (DesignApp App, TrailSession S) Golden(SkiaPainter p, string data)
            {
                (DesignApp app, TrailSession s) = At(p, data, 51);
                Tap(p, EggTrailPage(p).Test);
                for (int i = 0; i < 400 && !(s.GrandAt != TrailSession.Never && s.CanOpenGrand(app.Now)); i++)
                {
                    Run(app, p, 1f / 30f);
                }

                Expect(s.CanOpenGrand(app.Now), "the last win brings the golden egg forward");
                return (app, s);
            }

            yield return new Fixture(888, "eggtrail-golden", "Egg Trail: the golden egg come forward over the darkened page, beating its wings: Tap to open", (p, data) =>
            {
                (DesignApp app, _) = Golden(p, data);
                Run(app, p, 0.9f);
                Expect(p.Slots.Contains("ui.eggtrail.finale") && Shows(p, PlaytestText.T("eggtrail.tap_open")), "it waits for a tap");
            });

            void Open(DesignApp app, SkiaPainter p, float after)
            {
                p.Dispatch(p.Width / 2f, p.Height * 0.6f);
                Run(app, p, EggTrailLook.GoldBreaks + after);
            }

            yield return new Fixture(889, "eggtrail-golden-breaks", "Egg Trail: the golden egg breaking, its crowned top flying off, the light and the first rewards out of it", (p, data) =>
            {
                (DesignApp app, TrailSession s) = Golden(p, data);
                Open(app, p, 0.42f);
                Expect(s.GrandOpenAt != TrailSession.Never, "opened");
            });

            yield return new Fixture(890, "eggtrail-golden-open", "Egg Trail: what the golden egg held: the coins and the boosters over it, two avatars in Bunny Trail's frame to choose from, the second chosen, Collect", (p, data) =>
            {
                (DesignApp app, TrailSession s) = Golden(p, data);
                Open(app, p, EggTrailLook.GoldButton + 0.8f);
                Expect(!s.CanCollect(app.Now), "an avatar first");
                Tap(p, EggTrailLook.GoldAvatar(EggTrailPage(p).Safe, 1, 2));
                Run(app, p, 0.4f);
                Expect(s.Picked == 1 && s.CanCollect(app.Now), "an avatar chosen");
            });

            yield return new Fixture(891, "eggtrail-golden-retry", "Egg Trail: a Collect the phone could not save: everything stays, with a note to try again", (p, data) =>
            {
                (DesignApp app, TrailSession s) = Golden(p, data);
                Open(app, p, EggTrailLook.GoldButton + 0.8f);
                s.FailWrites = true;
                Tap(p, EggTrailLook.GoldAvatar(EggTrailPage(p).Safe, 0, 2));
                Run(app, p, 0.3f);
                Expect(s.FailedAt != TrailSession.Never && Shows(p, PlaytestText.T("eggtrail.retry_tap")), "a pick that could not be kept: tap once more");
                s.FailWrites = false;
                Tap(p, EggTrailLook.GoldAvatar(EggTrailPage(p).Safe, 0, 2));
                Run(app, p, 0.2f);
                // The player's save cannot be written: its temporary file's place is taken by a folder.
                string blocker = Path.Combine(data, SaveService.FolderName, SaveService.FileName + ".tmp");
                Directory.CreateDirectory(blocker);
                Tap(p, EggTrailLook.GoldCollect(EggTrailPage(p).Safe));
                Run(app, p, 0.2f);
                Expect(s.CollectedAt == TrailSession.Never && Shows(p, PlaytestText.T("eggtrail.retry")), "Collect stays, with its note");
                Directory.Delete(blocker);
            });

            yield return new Fixture(892, "eggtrail-done", "Egg Trail: collected: the golden egg back on its stage, open with its check, every level won", (p, data) =>
            {
                (DesignApp app, TrailSession s) = Golden(p, data);
                Open(app, p, EggTrailLook.GoldButton + 0.8f);
                Tap(p, EggTrailLook.GoldAvatar(EggTrailPage(p).Safe, 1, 2));
                Run(app, p, 0.3f);
                int coins = app.Meta.Save.Wallet.Petals;
                Expect(s.Collect(app.Now) == EventCredit.Credited && app.Meta.Save.Wallet.Petals == coins + TrailPlans.EggTrail.Grand.Coins, "its coins");
                Expect(app.Meta.Save.Cosmetics.Equipped["profile.frame"] == TrailPlans.EggFrame && app.Meta.Save.Cosmetics.Equipped["profile.avatar"] == TrailPlans.EggAvatars[1], "its frame and the avatar are on");
                Run(app, p, 1.6f);
                Expect(!s.FinaleOn(app.Now) && Shows(p, PlaytestText.T("eggtrail.done")), "back on the map, the trail done");
            });

            yield return new Fixture(893, "eggtrail-explainer", "Egg Trail: its explainer, the bar, the next egg and the Level button lit", (p, data) =>
            {
                (DesignApp app, _) = At(p, data, 0);
                Tap(p, EggTrailPage(p).Info);
                Run(app, p, 4f);
                Expect(app.IsOpen(Overlay.Explainer) && p.Slots.Contains("ui.explainer"), "the info button opens the explainer");
            });
        }
    }

    /// <summary>
    /// Egg Trail's film (<c>--egg-trail-motion &lt;dir&gt; [part]</c>): the way down from the golden egg, five wins' prints, the egg they reach and the next one's tooltip;
    /// then the last win and the golden egg to its Collect. Two parts, <c>1</c> and <c>2</c>, may be filmed at once.
    /// </summary>
    internal static class EggTrailFilm
    {
        public static void Run(string root, string folder, int part)
        {
            using var film = new Film(folder, "eggtrail-" + part, (data, p) => Fixtures.EggTrailApp(root, data)!, fps: 30);
            SkiaPainter p = film.P;
            TrailSession s = Fixtures.EggTrailOf(film.App);
            Box Test() => Fixtures.EggTrailPage(p).Test;
            if (part == 1)
            {
                s.Set(5, 0f);
                film.App.GoHome();
                film.Until(1.5f);
                film.App.OpenTrail(s);
                film.Skip(0.2f);
                float top = TrailLook.Focus(Fixtures.EggTrailPage(p), 9), mine = s.View;
                s.View = top;
                film.Shoot(0.8f, "the golden egg on its stage");
                float from = film.App.Now;
                film.During(6.2f, () => s.View = Motion.Mix(top, mine, Motion.Glide(film.App.Now, from, 6.1f)), "down the whole map");
                film.Shoot(0.5f);
                for (int i = 0; i < 4; i++)
                {
                    film.Tap(Test());
                    film.Shoot(1.45f, "win " + (i + 1));
                }

                film.Tap(Test());
                film.Shoot(EggTrailLook.Arrive + EggTrailLook.GoOn + 2.2f, "the fifth win: the egg opens, on to the next");
                film.Tap(Fixtures.EggTrailStop(p, s, s.NextStop));
                film.Shoot(2.2f, "the next egg's tooltip");
                return;
            }

            s.Set(51, 0f);
            film.App.GoHome();
            film.Until(1.5f);
            film.App.OpenTrail(s);
            film.Skip(0.4f);
            film.Shoot(0.8f, "the last level left");
            film.Tap(Test());
            film.Shoot(4.6f, "the golden egg comes forward");
            p.Dispatch(p.Width / 2f, p.Height * 0.6f);
            film.Shoot(EggTrailLook.GoldBreaks + EggTrailLook.GoldButton + 1.4f, "it opens");
            s.Pick(1);
            film.Shoot(1.2f, "an avatar");
            s.Collect(film.App.Now);
            film.Shoot(2.4f, "collected");
        }
    }
}
