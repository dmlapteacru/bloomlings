using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The two challenge pages (the owner's word, mockups and videos of 2026-12-29; frames 930–948): Lucky Catch to pick from, with one on, a chest's tooltip, the
    /// question before a switch, the catch, the light it leaves flying into the bar, a chest on the way, the new challenges turning up, the last chest, its explainer; Movie Night's
    /// list, a Claim, a thing coming, the next list, the tickets, the countdown, the chest, its explainer. <see cref="ChallengeFilm"/> plays both as films.
    /// </summary>
    public static partial class Fixtures
    {
        /// <summary>Lucky Catch with so many fish and the owner's three challenges of the mockup, one of them on with some of it done.</summary>
        internal static LuckyCatchGame Fished(DesignApp app, int fish, int active = LuckyCatchGame.None, int progress = 0) => LuckyCatchGame.Parse(new[]
        {
            "run=lucky-catch.1", "start=" + Start(app), "fish=" + fish, "round=3", "active=" + (active + 1), "progress=" + progress,
            "task=Flowers:200:3", "task=SlingshotTables:3:5", "task=TreasureRolls:8:8",
        })!;

        /// <summary>Movie Night with so many things there and the list's four challenges at these counts (the mockup's; ! a claimed one).</summary>
        internal static MovieNightGame Filmed(DesignApp app, int got, params string[] rows)
        {
            string[] tasks = { "Flowers:200:0", "SlingshotTables:3:0", "TreasureRolls:6:0", "GardenBeds:15:0" };
            return MovieNightGame.Parse(new[] { "run=movie-night.1", "start=" + Start(app), "got=" + got }
                .Concat(rows.Select((r, i) => "task=" + tasks[i] + ":" + r.TrimEnd('!') + (r.EndsWith('!') ? ":claimed" : ":open"))))!;
        }

        private static string Start(DesignApp app) => app.LocalNow.ToUniversalTime().AddHours(-18).Ticks.ToString(CultureInfo.InvariantCulture);

        public static IEnumerable<Fixture> Challenges(ContentSet content)
        {
            DesignApp OnHome(SkiaPainter p, string data)
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 39);
                CloseAll(app);
                RunTo(app, p, 1.5f);
                return app;
            }

            Box Bubble(SkiaPainter p, DesignApp app, string key) => HomeScreen.BubbleBox(ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p)), app, key);

            (DesignApp App, LuckyCatchSession S, LuckyCatchRegions R) Lucky(SkiaPainter p, string data, int fish, int active = LuckyCatchGame.None, int progress = 0, float settle = 0.8f)
            {
                DesignApp app = OnHome(p, data);
                app.Fishing.Load(Fished(app, fish, active, progress));
                Run(app, p, 1f / 30f);
                Tap(p, Bubble(p, app, LuckyCatchScreen.BubbleKey));
                Run(app, p, settle);
                Expect(app.IsOpen(Overlay.LuckyCatch), "the bubble opens Lucky Catch");
                return (app, app.Fishing, LuckyCatchScreen.Regions(p));
            }

            // The catch begins by itself; then its moment <t> seconds in.
            void Into(DesignApp app, SkiaPainter p, float t)
            {
                for (int i = 0; i < 120 && app.Fishing.CaughtAt == ChallengeSession.Never; i++)
                {
                    Run(app, p, 1f / 30f);
                }

                Expect(app.Fishing.Caught != null, "a full bar brings the catch by itself");
                RunTo(app, p, app.Fishing.CaughtAt + t);
            }

            yield return new Fixture(930, "luckycatch-pick", "Lucky Catch from its Home bubble: Twig fishing, twelve fish on the bar with the wooden chest open, three challenges to pick from", (p, data) =>
            {
                (DesignApp app, LuckyCatchSession s, LuckyCatchRegions r) = Lucky(p, data, 12);
                Expect(Shows(p, PlaytestText.T("luckycatch.pick")) && Shows(p, PlaytestText.F("challenge.count", 12, 30)), "its title and its count");
                Expect(r.Cards.All(c => c.Card.Within(r.Safe) && c.Button.Within(c.Card) && c.Bar.Within(c.Card)) && new[] { r.Info, r.Close, r.Logo, r.Timer, r.Bar }.All(b => b.Within(r.Safe)), "everything in the safe area");
                Expect(!s.Calling, "nothing waits");
            });

            yield return new Fixture(931, "luckycatch-active", "Lucky Catch: the slingshot's challenge picked, its bar at 1/3, Switch on the other two", (p, data) =>
            {
                (DesignApp app, LuckyCatchSession s, LuckyCatchRegions r) = Lucky(p, data, 12);
                Tap(p, r.Cards[1].Button);
                Run(app, p, 0.6f);
                Expect(s.Game.Active == 1 && File.ReadAllText(Path.Combine(data, LuckyCatchSession.FileName)).Contains("active=2"), "picked and written");
                s.Count(ChallengeKind.SlingshotTables, 1);
                s.Count(ChallengeKind.Flowers, 50);
                Run(app, p, 1.2f);
                Expect(s.Game.Progress == 1 && Shows(p, PlaytestText.F("challenge.count", 1, 3)) && Shows(p, PlaytestText.T("luckycatch.switch")), "only the one on counts");
            });

            yield return new Fixture(932, "luckycatch-tip", "Lucky Catch: what the purple chest holds, over a tap on it", (p, data) =>
            {
                (DesignApp app, LuckyCatchSession s, LuckyCatchRegions r) = Lucky(p, data, 12, 1, 1);
                ProgressBarParts parts = ProgressBarLook.Parts(r.Bar, final: true);
                Tap(p, Box.FromCenter(parts.X(2f / 3f), r.Bar.CenterY, 40f, 40f));
                Run(app, p, 0.5f);
                Expect(s.Tip.Shown == 1, "the chest's tooltip");
            });

            yield return new Fixture(933, "luckycatch-switch", "Lucky Catch: \"Switch challenge?\" before the count of the one on is given up", (p, data) =>
            {
                (DesignApp app, LuckyCatchSession s, LuckyCatchRegions r) = Lucky(p, data, 12, 1, 2);
                Tap(p, r.Cards[0].Button);
                Run(app, p, 0.6f);
                Expect(app.IsOpen(Overlay.ChallengeSwitch) && s.Game.Active == 1 && s.Game.Progress == 2, "asked first, nothing lost yet");
                Expect(app.Back() && !app.IsOpen(Overlay.ChallengeSwitch) && s.Game.Progress == 2, "back keeps it");
                Run(app, p, 0.3f);
                Tap(p, r.Cards[0].Button);
                Run(app, p, 0.6f);
            });

            yield return new Fixture(934, "luckycatch-catch", "Lucky Catch: the challenge done, Twig pulling its fish out of the pond", (p, data) =>
            {
                (DesignApp app, LuckyCatchSession s, _) = Lucky(p, data, 12, 1, 3);
                Into(app, p, ChallengeLook.FishAt - 0.9f);
                Expect(s.Game.Fish == 17 && s.Caught!.From == 12 && Shows(p, PlaytestText.F("challenge.count", 12, 30)), "the fish written, still on its way on the page");
            });

            yield return new Fixture(935, "luckycatch-light", "Lucky Catch: the fish gone, its light on the way into the bar", (p, data) =>
            {
                (DesignApp app, _, _) = Lucky(p, data, 12, 1, 3);
                Into(app, p, ChallengeLook.FishAt + 0.36f);
                Expect(p.Slots.Contains("ui.luckycatch.light") && Shows(p, PlaytestText.F("challenge.count", 12, 30)), "the light on its way, the bar not yet");
            });

            yield return new Fixture(936, "luckycatch-chest", "Lucky Catch: the purple chest reached, off the bar and open over the pond", (p, data) =>
            {
                (DesignApp app, LuckyCatchSession s, _) = Lucky(p, data, 17, 1, 3);
                Into(app, p, ChallengeLook.ChestAt + 1.6f);
                Expect(s.Caught!.Chests.SequenceEqual(new[] { 1 }) && app.Meta.Events.Credited(s.Game.ChestKey(app.Meta.Save.LocalPlayerId, 1)), "its chest paid before it opens");
            });

            yield return new Fixture(937, "luckycatch-new", "Lucky Catch: the three cards turning over to new challenges", (p, data) =>
            {
                (DesignApp app, LuckyCatchSession s, _) = Lucky(p, data, 12, 1, 3);
                Into(app, p, ChallengeLook.NewAt(0) + 0.27f);
                Expect(s.Game.Active == LuckyCatchGame.None && Shows(p, PlaytestText.F("challenge.count", 17, 30)), "seventeen fish, nothing picked");
            });

            yield return new Fixture(938, "luckycatch-end", "Lucky Catch: thirty fish: the red chest off the bar onto a lily pad, tapped open", (p, data) =>
            {
                (DesignApp app, LuckyCatchSession s, LuckyCatchRegions r) = Lucky(p, data, 24, 2, 8);
                Into(app, p, ChallengeLook.ChestAt + ChestOpening.TapFrom + 0.3f);
                p.Dispatch(p.Width / 2f, p.Height * 0.6f);
                Run(app, p, 2.6f);
                Expect(s.Game.Finished && Shows(p, PlaytestText.T("minigame.slingshot.again")) && !p.Slots.Contains("ui.skin.sign"), "the last chest: its rewards and no sign");
            });

            yield return new Fixture(939, "luckycatch-explainer", "Lucky Catch's (i): pick one of three, fill its bar, Twig catches the fish, the chests", (p, data) =>
            {
                (DesignApp app, _, LuckyCatchRegions r) = Lucky(p, data, 12);
                ExpectHowTo(app, p, r.Info, 4, "luckycatch.howto.prize");
            });

            (DesignApp App, MovieNightSession S, MovieNightRegions R) Movie(SkiaPainter p, string data, int got, string[] rows, float settle = 0.8f)
            {
                DesignApp app = OnHome(p, data);
                app.Film.Load(Filmed(app, got, rows));
                Run(app, p, 1f / 30f);
                Tap(p, Bubble(p, app, MovieNightScreen.BubbleKey));
                Run(app, p, settle);
                Expect(app.IsOpen(Overlay.MovieNight), "the bubble opens Movie Night");
                return (app, app.Film, MovieNightScreen.Regions(p));
            }

            // The last Claim of a list, then its moment <t> seconds in.
            void Claimed(DesignApp app, SkiaPainter p, MovieNightRegions r, int row, float t)
            {
                Tap(p, new Box(r.Rows[row].Row.CenterX, r.Rows[row].Row.Top, r.Rows[row].Row.Right, r.Rows[row].Row.Bottom));
                Expect(app.Film.GotAt != ChallengeSession.Never, "the last Claim brings the thing");
                RunTo(app, p, app.Film.GotAt + t);
            }

            string[] last = { "200!", "3!", "6", "15!" };

            yield return new Fixture(940, "movienight-open", "Movie Night from its Home bubble: Sprig and Drop waiting, the popcorn to get, its four challenges filling side by side", (p, data) =>
            {
                (DesignApp app, MovieNightSession s, MovieNightRegions r) = Movie(p, data, 0, new[] { "61", "1", "0", "6" });
                Expect(Shows(p, PlaytestText.T("movienight.get_popcorn")) && Shows(p, PlaytestText.F("challenge.count", 0, 4)), "what the list is for");
                Expect(r.Rows.All(c => c.Row.Within(r.Safe) && c.Text.Within(c.Row) && c.Bar.Within(c.Row)) && new[] { r.Info, r.Close, r.Logo, r.Timer }.All(b => b.Within(r.Safe)), "everything in the safe area");
            });

            yield return new Fixture(941, "movienight-list", "Movie Night: the popcorn there, the drinks' list: one filling, one done with its big Claim, two claimed", (p, data) =>
            {
                (_, MovieNightSession s, _) = Movie(p, data, 1, new[] { "61", "3", "6!", "15!" }, 1.4f);
                Expect(s.Calling && Shows(p, PlaytestText.T("movienight.claim")) && Shows(p, PlaytestText.F("challenge.count", 2, 4)), "a Claim waits");
            });

            yield return new Fixture(942, "movienight-claim", "Movie Night: a Claim just tapped, turning over to the light green row", (p, data) =>
            {
                (DesignApp app, MovieNightSession s, MovieNightRegions r) = Movie(p, data, 1, new[] { "61", "3", "6!", "15!" }, 1.4f);
                Tap(p, new Box(r.Rows[1].Row.CenterX, r.Rows[1].Row.Top, r.Rows[1].Row.Right, r.Rows[1].Row.Bottom));
                Run(app, p, 0.13f);
                Expect(s.Game.Claimed(1) && s.GotAt == ChallengeSession.Never, "claimed, the list goes on");
            });

            yield return new Fixture(943, "movienight-popcorn", "Movie Night: the first list claimed: the popcorn coming", (p, data) =>
            {
                (DesignApp app, _, MovieNightRegions r) = Movie(p, data, 0, last, 1.4f);
                Claimed(app, p, r, 2, ChallengeLook.ThingAt + 1.0f);
            });

            yield return new Fixture(944, "movienight-next", "Movie Night: the next list turning over, row by row", (p, data) =>
            {
                (DesignApp app, _, MovieNightRegions r) = Movie(p, data, 0, last, 1.4f);
                Claimed(app, p, r, 2, ChallengeLook.NextListAt(0) + 0.3f);
            });

            yield return new Fixture(945, "movienight-tickets", "Movie Night: the last list claimed: the tickets", (p, data) =>
            {
                (DesignApp app, MovieNightSession s, MovieNightRegions r) = Movie(p, data, 3, last, 1.4f);
                Claimed(app, p, r, 2, ChallengeLook.ThingAt + 1.1f);
                Expect(s.Game.Finished && app.Meta.Events.Credited(s.Game.ChestKey(app.Meta.Save.LocalPlayerId)), "the chest paid before the film");
            });

            yield return new Fixture(946, "movienight-count", "Movie Night: 3, 2, 1 on the heroes' screen", (p, data) =>
            {
                (DesignApp app, _, MovieNightRegions r) = Movie(p, data, 3, last, 1.4f);
                Claimed(app, p, r, 2, ChallengeLook.TwoAt + 0.4f);
            });

            yield return new Fixture(947, "movienight-end", "Movie Night: the film on, the purple chest off the strip onto the grass, tapped open", (p, data) =>
            {
                (DesignApp app, _, MovieNightRegions r) = Movie(p, data, 3, last, 1.4f);
                Claimed(app, p, r, 2, ChallengeLook.StartAt + ChestOpening.TapFrom + 0.3f);
                p.Dispatch(p.Width / 2f, p.Height * 0.6f);
                Run(app, p, 2.6f);
                Expect(Shows(p, PlaytestText.T("minigame.slingshot.again")) && !p.Slots.Contains("ui.skin.sign"), "the chest: its rewards and no sign");
            });

            yield return new Fixture(948, "movienight-explainer", "Movie Night's (i): the list, what each brings, the chest", (p, data) =>
            {
                (DesignApp app, _, MovieNightRegions r) = Movie(p, data, 0, new[] { "61", "1", "0", "6" });
                ExpectHowTo(app, p, r.Info, 3, "movienight.howto.prize");
            });
        }
    }

    /// <summary>
    /// The challenge pages as films (<c>--challenge-motion &lt;dir&gt; lucky|movie</c>), every move by a finger's tap, at the game's true speed and the phone's own size.
    /// </summary>
    internal static class ChallengeFilm
    {
        public static void Run(ContentSet content, string folder, string which)
        {
            using var film = new Film(content, folder, "challenge-" + which, wins: 39, fps: 30, width: 1080);
            DesignApp app = film.App;
            SkiaPainter p = film.P;
            Box Bubble(string key) => HomeScreen.BubbleBox(ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p)), app, key);
            if (which == "lucky")
            {
                app.Fishing.Load(Fixtures.Fished(app, 12));
                LuckyCatchRegions r = LuckyCatchScreen.Regions(p);
                film.Skip(0.3f);
                film.Shoot(0.8f, "Home, the bubble");
                film.Tap(Bubble(LuckyCatchScreen.BubbleKey));
                film.Shoot(1.8f, "Lucky Catch: Twig fishing");
                film.Tap(r.Cards[0].Button);
                film.Shoot(1.2f, "a challenge picked");
                app.Fishing.Count(ChallengeKind.Flowers, 90);
                film.Shoot(1.4f, "it fills");
                film.Tap(r.Cards[1].Button);
                film.Shoot(1.6f, "Switch: the question");
                film.Tap(Box.FromCenter(p.Width / 2f, p.Height / 2f + 200f, 10f, 10f));
                film.Shoot(1.2f, "the other one from zero");
                app.Fishing.Count(ChallengeKind.SlingshotTables, 3);
                film.Shoot(ProgressMotion.Seconds + 1.2f + ChallengeLook.PickFrom(0) + 1f, "done: the catch, the light, the new challenges");
                film.Tap(r.Cards[2].Button);
                film.Shoot(0.8f, "the next one picked");
                app.Fishing.Count(app.Fishing.Game.Tasks[2].Kind, 100000);
                film.Shoot(ProgressMotion.Seconds + 1.2f + ChallengeLook.PickFrom(3) + 1f, "done: a chest on the way");
                return;
            }

            app.Film.Load(Fixtures.Filmed(app, 0, "120", "3", "6!", "15!"));
            MovieNightRegions m = MovieNightScreen.Regions(p);
            Box Claim(int row) => new Box(m.Rows[row].Row.CenterX, m.Rows[row].Row.Top, m.Rows[row].Row.Right, m.Rows[row].Row.Bottom);
            film.Skip(0.3f);
            film.Tap(Bubble(MovieNightScreen.BubbleKey));
            film.Shoot(1.6f, "Movie Night: the popcorn's list");
            film.Tap(Claim(1));
            film.Shoot(0.9f, "a Claim");
            app.Film.Count(ChallengeKind.Flowers, 80);
            film.Shoot(1.3f, "the last one fills");
            film.Tap(Claim(0));
            film.Shoot(ChallengeLook.ClaimFrom(0) + 2.4f, "the popcorn, the next list");
            for (int thing = 1; thing < 4; thing++)
            {
                foreach (ChallengeTask t in app.Film.Game.Tasks.ToArray())
                {
                    app.Film.Count(t.Kind, t.Target);
                }

                film.Shoot(1.0f, "the list fills");
                for (int row = 0; row < 4; row++)
                {
                    film.Tap(Claim(row));
                    film.Shoot(row < 3 ? 0.35f : thing < 3 ? ChallengeLook.ClaimFrom(thing) + 1.6f : ChallengeLook.StartAt + ChestOpening.TapFrom + 0.8f, "claimed");
                }
            }

            p.Dispatch(p.Width / 2f, p.Height * 0.6f);
            film.Shoot(4f, "the chest opens");
        }
    }
}
