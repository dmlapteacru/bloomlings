using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The two challenge pages (<see cref="LuckyCatchScreen"/>, <see cref="MovieNightScreen"/>) on a slow phone (<see cref="SlowPhone"/>): two and a half seconds after a
    /// page opened everything on it plays without ever holding it, though the scene's own frames come late: a challenge picked, the question before another one, the catch, a chest on
    /// the way, the last chest; a list claimed, its thing, the next list, the film and its chest. On every preview run.
    /// </summary>
    public static class ChallengeLoadingCheck
    {
        public static IEnumerable<string> Run(string root)
        {
            var failures = new List<string>();
            EventPack pack = Fixtures.EventSeries(root).First();
            SlowPhone.InFolder("luckycatch-loading", folder =>
            {
                using var phone = new SlowPhone("Lucky Catch", root, pack, folder, failures);
                DesignApp app = phone.App;
                LuckyCatchSession s = app.Fishing;
                s.Load(Fixtures.Fished(app, 12));
                phone.For(1f);
                phone.Slow();
                phone.Part("the page opens", () =>
                {
                    app.OpenLuckyCatch();
                    phone.For(2.5f);
                }, counts: false);
                LuckyCatchRegions r = LuckyCatchScreen.Regions(phone.Painter);
                phone.Part("picked, and another one asked for", () =>
                {
                    phone.Tap(r.Cards[0].Button);
                    phone.For(0.8f);
                    phone.Tap(r.Cards[1].Button);
                    phone.For(0.8f);
                    if (!app.IsOpen(Overlay.ChallengeSwitch))
                    {
                        phone.Fail("the page did not ask before the switch");
                        return;
                    }

                    app.CloseOverlay();
                    s.Switch(app.Now);
                    phone.For(0.6f);
                });
                foreach ((string what, int fish) in new[] { ("a catch", 17), ("a catch with a chest", 22), ("the last catch", 30) })
                {
                    phone.Part(what, () =>
                    {
                        if (s.Game.Active == LuckyCatchGame.None)
                        {
                            s.Tap(fish == 30 ? 2 : 1, app.Now);
                        }

                        ChallengeTask task = s.Game.Tasks[s.Game.Active];
                        s.Count(task.Kind, task.Target);

                        // The scene goes on, if a little late: most of the video's frames are seen.
                        var seen = new HashSet<string?>();
                        for (float end = app.Now + ProgressMotion.Seconds + 1.3f + ChallengeLook.PickFrom(what == "a catch with a chest" ? 2 : 0) + 0.3f; app.Now < end;)
                        {
                            phone.Draw();
                            seen.Add(s.ShownFrame);
                        }

                        if (seen.Count < 120)
                        {
                            phone.Fail(what + " showed only " + seen.Count + " frames of the video");
                        }

                        if (s.Game.Fish != fish)
                        {
                            phone.Fail(what + " left " + s.Game.Fish + " fish instead of " + fish);
                        }
                    });
                }

                phone.Part("the last chest", () =>
                {
                    phone.For(ChestOpening.TapFrom + 1f);
                    phone.Painter.Dispatch(phone.Painter.Width / 2f, phone.Painter.Height * 0.6f);
                    phone.For(4f);
                    if (s.Chest.TappedAt < 0f)
                    {
                        phone.Fail("the last chest was not opened");
                    }
                });
            });

            SlowPhone.InFolder("movienight-loading", folder =>
            {
                using var phone = new SlowPhone("Movie Night", root, pack, folder, failures);
                DesignApp app = phone.App;
                MovieNightSession s = app.Film;
                s.Load(Fixtures.Filmed(app, 2, "200", "3", "6", "15"));
                phone.For(1f);
                phone.Slow();
                phone.Part("the page opens", () =>
                {
                    app.OpenMovieNight();
                    phone.For(2.5f);
                }, counts: false);
                for (int thing = 2; thing < MovieNightGame.Things; thing++)
                {
                    phone.Part("list " + (thing + 1) + " claimed", () =>
                    {
                        foreach (ChallengeTask task in s.Game.Tasks.ToArray())
                        {
                            s.Count(task.Kind, task.Target);
                        }

                        for (int row = 0; row < MovieNightGame.PerThing; row++)
                        {
                            phone.For(0.7f);
                            s.Claim(row, app.Now);
                        }

                        phone.For((s.Game.Finished ? ChallengeLook.StartAt : ChallengeLook.ClaimFrom(thing)) + 0.3f);
                        if (s.Game.Got != thing + 1)
                        {
                            phone.Fail("list " + (thing + 1) + " brought nothing");
                        }
                    });
                }

                phone.Part("the chest", () =>
                {
                    phone.For(ChestOpening.TapFrom + 1f);
                    phone.Painter.Dispatch(phone.Painter.Width / 2f, phone.Painter.Height * 0.6f);
                    phone.For(4f);
                    if (s.Chest.TappedAt < 0f)
                    {
                        phone.Fail("the chest was not opened");
                    }
                });
            });
            return failures;
        }
    }
}
