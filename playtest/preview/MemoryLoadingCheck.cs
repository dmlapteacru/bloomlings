using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// An event's picture on its way into the profile on a slow phone (<see cref="MemoryLaneHost"/>, 2026-12-24): every picture comes a
    /// second late. From Collect to the open photo the page must never be held on its last frame, and the guide must come through.
    /// </summary>
    public static class MemoryLoadingCheck
    {
        private const float Step = 1f / 30f;

        public static IEnumerable<string> Run(ContentSet content)
        {
            var failures = new List<string>();
            string folder = Path.Combine(Path.GetTempPath(), "bloomlings-memory-loading-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            try
            {
                using var painter = new SkiaPainter(540, 1170, new Insets(55, 32), draw: false);
                IPainter proxy = DispatchProxy.Create<IPainter, WinLoadingCheck.PhonePictures>();
                var phone = (WinLoadingCheck.PhonePictures)(object)proxy;
                phone.Painter = painter;
                phone.PicturesLate = 30;
                using var app = new DesignApp(folder, content, new Silence(), false);
                app.Meta.SkipTo(29);
                app.GoHome();
                float dt = Step;
                int draws = 0, held = 0;
                var names = new SortedSet<string>(StringComparer.Ordinal);
                bool Draw()
                {
                    painter.Now += dt;
                    painter.BeginFrame();
                    phone.Begin();
                    app.Draw(proxy, dt);
                    draws++;
                    // A held frame stops the page's clock, as the phone's view does.
                    dt = phone.Held.Count > 0 ? 0f : Step;
                    return phone.Held.Count == 0;
                }

                void Until(string what, Func<bool> there, bool counts = true)
                {
                    draws = 0;
                    held = 0;
                    names.Clear();
                    while (draws < 900 && !there())
                    {
                        if (!Draw())
                        {
                            held++;
                            names.UnionWith(phone.Held);
                        }
                    }

                    if (!there())
                    {
                        failures.Add($"memory loading: {what} never came through");
                    }

                    if (counts && held > 0)
                    {
                        failures.Add($"memory loading: {what} held the page for {held} of {draws} draws, for {string.Join(", ", names.Take(6))}");
                    }

                    Console.WriteLine($"memory loading: {what}, {draws} draws, {held} held");
                }

                void Tap(Box box) => painter.Dispatch(box.CenterX, box.CenterY);

                // The event's page as the player has it before the chest: its own pictures there, Home's and the profile's not.
                app.OpenEarthDay();
                app.EarthDay.Set(EarthDayPlan.LastStep, 5, app.Now, MakeoverFinale.Closed);
                phone.Late = true;
                Until("the chest screen", () => app.EarthDay.Stage(app.Now) == MakeoverStage.Chest && app.EarthDay.ChestAt > MakeoverSession.Never && app.Now - app.EarthDay.ChestAt > MakeoverFinaleLook.ReadyAt + 1f, counts: false);
                app.EarthDay.OpenChest(app.Now);
                Until("the open chest", () => app.EarthDay.CollectShown(app.Now), counts: false);
                Until("a moment on it", () => draws > 45, counts: false);
                Tap(MakeoverScreen.FinaleRegions(painter, EarthDayPlan.Grand).Collect);
                if (app.Memory.Flying == null)
                {
                    failures.Add("memory loading: Collect did not send the picture off");
                    return failures;
                }

                Until("from Collect to the photo over Home", () => app.Memory.FlightTime >= MemoryLaneLook.FlyAt);
                Until("the flight to the guide", () => app.Memory.Step == MemoryGuideStep.Avatar && app.Memory.StepShown && app.Now - app.Memory.StepAt > 0.3f);
                Tap(HomeScreen.AvatarBox(painter, ScreenLayout.ReferenceHome(painter.Width, painter.Height, painter.Insets, HomeScreen.DevReserve(painter))));
                Until("the profile", () => app.Memory.Step == MemoryGuideStep.Plaque && app.Memory.StepShown && app.Now - app.Memory.StepAt > 0.3f);
                ProfilePageRegions page = ProfilePageLook.Page(painter.Width, painter.Height, painter.Insets);
                Tap(MemoryLane.Layout(painter, app, page).Memories.Slab);
                Until("Memory Lane", () => app.Memory.Step == MemoryGuideStep.View && app.Memory.StepShown && app.Now - app.Memory.StepAt > 0.3f);
                Tap(MemoryLaneLook.Card(page, 0, 0f).View);
                Until("the open photo", () => app.Memory.PhotoOut && app.Now - app.Memory.PhotoAt > 1.6f);
            }
            finally
            {
                Directory.Delete(folder, true);
            }

            return failures;
        }
    }
}
