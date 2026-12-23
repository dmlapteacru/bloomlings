using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Definitions;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The loading screens on a slow phone (<see cref="HeroLoading"/>, 2026-12-23): every picture comes a second late. A
    /// launch, Play and the way Home after a win must each show their hero, never hold the page (the dots would freeze), and
    /// give way only once the screen under them can be drawn at once.
    /// </summary>
    public static class LoadingScreenCheck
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
            string folder = Path.Combine(Path.GetTempPath(), "bloomlings-loading-screens-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            try
            {
                var empty = new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>());
                using (var first = new DesignApp(folder, empty, new Silence(), false, rounds: set))
                {
                    first.Meta.SkipTo(8);
                }

                using var painter = new SkiaPainter(540, 1170, new Insets(55, 32), draw: false);
                IPainter proxy = DispatchProxy.Create<IPainter, WinLoadingCheck.PhonePictures>();
                var phone = (WinLoadingCheck.PhonePictures)(object)proxy;
                phone.Painter = painter;
                phone.Late = true;
                phone.PicturesLate = 30;
                using var app = new DesignApp(folder, empty, new Silence(), true, rounds: set);
                float dt = Step;
                bool Draw()
                {
                    painter.Now += dt;
                    painter.BeginFrame();
                    painter.DrawnSprites.Clear();
                    phone.Begin();
                    app.Draw(proxy, dt);
                    // A held frame stops the page's clock, as the phone's view does.
                    dt = phone.Held.Count > 0 ? 0f : Step;
                    return phone.Held.Count == 0;
                }

                void Loading(string what, Func<bool> on, Func<bool> there)
                {
                    int draws = 0, held = 0, heroless = 0;
                    bool idling = false;
                    var names = new SortedSet<string>(StringComparer.Ordinal);
                    int screen = app.Loading.Index;
                    for (; draws < 400 && on(); draws++)
                    {
                        if (!Draw())
                        {
                            held++;
                            names.UnionWith(phone.Held);
                        }

                        idling |= app.Transitioning && app.Screen == Screen.Home && painter.DrawnSprites.Count > 0
                            && HomeTeamCatalog.Heroes.Select((_, i) => app.Team.Player(i, app.Now)).Any(h => h is { Playing: HeroVideoAction.Idle } && h.EndsAt(app.Now) > app.Now)
                            && app.TransitionEndsAt - app.Now > HeroLoading.OpenSeconds;
                        heroless += painter.DrawnSprites.Contains(PainterBase.HeroMotionPrefix + HeroLoading.Screens[app.Loading.Index].Frame) ? 0 : 1;
                    }

                    if (on() || !there())
                    {
                        failures.Add($"loading screens: {what} never came through");
                    }

                    if (held > 0)
                    {
                        failures.Add($"loading screens: {what} held the page for {held} of {draws} draws, for {string.Join(", ", names.Take(6))}");
                    }

                    if (heroless > 5)
                    {
                        failures.Add($"loading screens: {what} stood without its hero for {heroless} draws");
                    }

                    if (idling)
                    {
                        failures.Add($"loading screens: a hero of Home plays unseen under {what}");
                    }

                    if (screen != app.Loading.Index)
                    {
                        failures.Add($"loading screens: {what} changed its hero half way");
                    }

                    Console.WriteLine($"loading screens: {what}, hero {screen + 1}, {draws} draws, {held} held, {heroless} without the hero");
                }

                Loading("the launch", () => app.Screen == Screen.Splash || app.SplashOpening, () => app.Screen == Screen.Home);
                int launch = app.Loading.Index;
                Draw();
                app.StartLevel();
                Loading("Play", () => app.Transitioning, () => app.Screen == Screen.RoundLevel);
                Draw();
                app.GoHome();
                for (int i = 0; i < 200 && (!Draw() || phone.WarmProgress < 1f); i++)
                {
                }

                // Other work that never ends (an idle menu's): Play still comes through soon.
                phone.Busy = true;
                float asked = app.Now;
                app.StartLevel();
                Loading("Play while other pictures are made", () => app.Transitioning, () => app.Screen == Screen.RoundLevel);
                if (app.Now - asked > HeroLoading.SwitchAt + HeroLoading.BusyWait + HeroLoading.OpenSeconds + 0.2f)
                {
                    failures.Add($"loading screens: other work held Play for {app.Now - asked:0.0} s");
                }

                phone.Busy = false;
                // A level longer than the heroes' rest: none may start its idle under the loading.
                for (int i = 0; i < 400; i++)
                {
                    Draw();
                }

                app.HomeAfterWin(app.Round!.Level, DifficultyClass.Normal);
                Loading("Home after a win", () => app.Transitioning, () => app.Screen == Screen.Home && app.HomeReward is { } r && r.StartAt >= app.Now - (2f * Step));
                if (app.Loading.Index != (launch + 3) % HeroLoading.Screens.Count)
                {
                    failures.Add("loading screens: the heroes must come in turn");
                }
            }
            finally
            {
                Directory.Delete(folder, true);
            }

            return failures;
        }
    }
}
