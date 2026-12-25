using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The profile's Memory Lane (the owner's word and choice of 2026-12-24; <see cref="MemoryLane"/>, <see cref="MemoryLaneHost"/>):
    /// frames 860–875 play the real way from an event's Collect to its photo card by taps, and what the plaques and their pages show;
    /// <c>--memory-motion</c> writes the way's video frames.
    /// </summary>
    public static partial class Fixtures
    {
        /// <summary>One player on every frame of the section: the default name and the ID on the profile come from it.</summary>
        private const string MemoryPlayer = "b10031b1-0000-4000-8000-000000000214";

        private static DesignApp MemoryApp(ContentSet content, string data)
        {
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            CloseAll(app);
            app.Meta.Save.LocalPlayerId = MemoryPlayer;
            // Some way into the achievements, the same whatever the levels hold: the past wins' facts are read, then these stand in their
            // place; what was reached before counts as seen.
            app.Meta.PastWins.Tick(wait: true);
            foreach (string group in app.Meta.Save.Stats.Groups.Keys.Where(k => k.StartsWith(Achievements.FactPrefix, StringComparison.Ordinal) && k != AchievementNews.SeenGroup).ToList())
            {
                app.Meta.Save.Stats.Groups.Remove(group);
            }

            SetFacts(app, ("tough_bloom", 7), ("breathing_room", 4), ("better_together", 8), ("key_keeper", 3), ("chain_reaction", 3));
            AchievementNews.MarkSeen(app.Meta.Save);
            app.Memory.Refresh();
            return app;
        }

        private static void SetFacts(DesignApp app, params (string Id, int Value)[] facts)
        {
            foreach ((string id, int value) in facts)
            {
                app.Meta.Save.Stats.Groups[Achievements.FactPrefix + id] = new SortedDictionary<string, long>(StringComparer.Ordinal) { ["29"] = value };
            }

            app.Memory.Refresh();
        }

        /// <summary>Three achievements reached since the profile was last looked at.</summary>
        private static void NewAwards(DesignApp app) => SetFacts(app, ("natural_talent", 1), ("lotus_mind", 1), ("breathing_room", 10));

        private static void KeepMemories(DesignApp app, bool opened)
        {
            EventMemories.Keep(app.Meta.Save, MemoryCatalog.Rooftop.Id, new DateTime(2027, 2, 14, 12, 0, 0, DateTimeKind.Utc));
            EventMemories.Keep(app.Meta.Save, MemoryCatalog.EarthDay.Id, new DateTime(2027, 4, 22, 12, 0, 0, DateTimeKind.Utc));
            if (opened)
            {
                EventMemories.MarkSeen(app.Meta.Save);
                EventMemories.MarkOpened(app.Meta.Save, MemoryCatalog.Rooftop.Id);
                EventMemories.MarkOpened(app.Meta.Save, MemoryCatalog.EarthDay.Id);
            }

            app.Memory.Refresh();
        }

        /// <summary>The player's Collect on an event's open grand chest; the photo sets out.</summary>
        private static void CollectEvent(DesignApp app, SkiaPainter p, bool rooftop)
        {
            MakeoverSession session;
            if (rooftop)
            {
                app.OpenRooftop();
                Run(app, p, 0.2f);
                app.Rooftop.Set(RooftopPlan.LastStep, 5, app.Now, MakeoverFinale.Opened, RooftopPlan.Avatars[0]);
                session = app.Rooftop;
            }
            else
            {
                app.OpenEarthDay();
                Run(app, p, 0.2f);
                app.EarthDay.Set(EarthDayPlan.LastStep, 5, app.Now, MakeoverFinale.Opened);
                session = app.EarthDay;
            }

            Run(app, p, 0.6f);
            Expect(session.CollectShown(app.Now), "the open chest's Collect");
            Tap(p, MakeoverScreen.FinaleRegions(p, session.Plan.Grand).Collect);
            Expect(session.Game.Finale == MakeoverFinale.Completed && app.Memory.Flying != null, "collected: the event is completed and its picture sets out");
        }

        /// <summary>The flight to its end and Home's rest, until the guide's first step stands.</summary>
        private static void ToGuide(DesignApp app, SkiaPainter p)
        {
            for (int i = 0; i < 600 && app.Memory.Step == MemoryGuideStep.None; i++)
            {
                Run(app, p, Frame);
            }

            Run(app, p, 0.7f);
            Expect(app.Screen == Design.Screen.Home && app.Overlays.Count == 0 && app.Memory.Step == MemoryGuideStep.Avatar, "on Home the guide lights the avatar");
        }

        public static IEnumerable<Fixture> MemoryLaneFrames(ContentSet content)
        {
            yield return new Fixture(860, "memories-guide-home", "Memory Lane: after an event's Collect Home is dark but for the avatar, the \"!\" on it, the glove and \"Your picture is saved here!\"", (p, data) =>
            {
                DesignApp app = MemoryApp(content, data);
                RunTo(app, p, 1.2f);
                Expect(!app.Memory.News, "nothing new before the event");
                CollectEvent(app, p, rooftop: true);
                Run(app, p, MemoryLaneLook.SharpSeconds + 0.1f);
                Expect(app.Screen == Design.Screen.Home && !app.Memory.News, "Home comes up under the finished scene, no \"!\" before the photo lands");
                ToGuide(app, p);
                Expect(app.Memory.News && Shows(p, PlaytestText.T("memories.guide.avatar")) && p.Slots.Contains("ui.badge.alert"), "the message and the \"!\"");
                p.Dispatch(p.Width / 2f, p.Height * 0.8f);
                Run(app, p, Frame);
                Expect(app.Screen == Design.Screen.Home && app.Overlays.Count == 0 && app.Memory.Step == MemoryGuideStep.Avatar, "a tap anywhere else does nothing");
            });
            yield return new Fixture(863, "memories-guide-plaque", "Memory Lane: the guide's second step, the profile dark but for the memories' plaque with the new photo", (p, data) =>
            {
                DesignApp app = MemoryApp(content, data);
                RunTo(app, p, 1.2f);
                CollectEvent(app, p, rooftop: true);
                NewAwards(app);
                ToGuide(app, p);
                Tap(p, AvatarOnHome(p));
                Expect(app.Screen == Design.Screen.Profile && app.Memory.Step == MemoryGuideStep.Plaque, "the avatar opens the profile, the guide goes on");
                Run(app, p, 0.6f);
                p.Dispatch(ProfilePage(p).Edit.CenterX, ProfilePage(p).Edit.CenterY);
                Expect(app.Overlays.Count == 0 && app.Back() && app.Screen == Design.Screen.Profile, "nothing else on the page takes a tap, and back waits");
                Run(app, p, MemoryLaneLook.PlaqueStepAt + 0.4f);
                Expect(Shows(p, PlaytestText.T("memories.guide.plaque")), "the message");
                Tap(p, MemoryLane.Layout(p, app, ProfilePage(p)).Awards.Slab);
                Expect(app.Screen == Design.Screen.Profile, "the achievements wait for the guide");
                Run(app, p, Frame);
            });
            yield return new Fixture(866, "memories-guide-view", "Memory Lane: the guide's last step, the first card lit whole, the ring and the glove on its View", (p, data) =>
            {
                DesignApp app = MemoryApp(content, data);
                RunTo(app, p, 1.2f);
                CollectEvent(app, p, rooftop: true);
                ToGuide(app, p);
                Tap(p, AvatarOnHome(p));
                Run(app, p, MemoryLaneLook.PlaqueStepAt + 0.4f);
                Tap(p, MemoryLane.Layout(p, app, ProfilePage(p)).Memories.Slab);
                Expect(app.Screen == Design.Screen.Memories && app.Memory.Step == MemoryGuideStep.View && !app.Memory.MemoryNews, "the plaque opens Memory Lane, its \"!\" gone");
                Run(app, p, MemoryLaneLook.ViewStepAt + 0.4f);
                Expect(Shows(p, PlaytestText.T("memories.guide.view")) && Shows(p, PlaytestText.T("profile.new")), "the message, the photo still new");
                p.Dispatch(MemoryLaneLook.Card(ProfilePage(p), 0, 0f).Photo.X, MemoryLaneLook.Card(ProfilePage(p), 0, 0f).Photo.Y);
                Expect(app.Overlays.Count == 0, "only View takes the tap");
                Run(app, p, Frame);
            });
            yield return new Fixture(876, "memories-guide-opening", "A player quicker than the guide's first step taps the avatar as the photo lands: the guide goes on from the profile; at View its dark gives way to the growing photo, the page never flashing up between them", (p, data) =>
            {
                DesignApp app = MemoryApp(content, data);
                RunTo(app, p, 1.2f);
                CollectEvent(app, p, rooftop: false);
                Flown(app, p, MemoryLaneLook.FlightSeconds);
                for (int i = 0; i < 60 && app.Memory.Flying != null; i++)
                {
                    Run(app, p, Frame);
                }

                Tap(p, AvatarOnHome(p));
                Expect(app.Screen == Design.Screen.Profile && app.Memory.Step == MemoryGuideStep.Plaque, "the guide goes on from the profile");
                Run(app, p, MemoryLaneLook.PlaqueStepAt + 0.4f);
                Tap(p, MemoryLane.Layout(p, app, ProfilePage(p)).Memories.Slab);
                Run(app, p, MemoryLaneLook.ViewStepAt + 0.4f);
                Tap(p, MemoryLaneLook.Card(ProfilePage(p), 0, 0f).View);
                p.Texts.Clear();
                Run(app, p, Frame);
                Expect(app.IsOpen(Overlay.MemoryPhoto) && Shows(p, PlaytestText.T("memories.guide.view")), "the step's dark still stands as the photo sets out");
                Run(app, p, 0.10f);
                DesignApp once = new DesignApp(data, content, new Silence(), false);
                Expect(!EventMemories.GuideWaits(once.Meta.Save), "written: the guide never comes back");
            });
            yield return new Fixture(861, "memories-profile", "The profile's two plaques: three new achievements under their ribbons with the \"!\", and Memory Lane with two photos", (p, data) =>
            {
                DesignApp app = MemoryApp(content, data);
                KeepMemories(app, opened: true);
                NewAwards(app);
                RunTo(app, p, 0.6f);
                Expect(app.Memory.News && p.Slots.Contains("ui.badge.alert"), "Home's avatar wears the \"!\"");
                Tap(p, AvatarOnHome(p));
                Run(app, p, 1.4f);
                Expect(app.Memory.Step == MemoryGuideStep.None && app.Memory.Fresh.Count == 3 && Shows(p, PlaytestText.T("memories.title")) && Shows(p, PlaytestText.T("profile.done")), "no guide; the three new ones on the plaque");
                PlaquesFit(p, app);
            });
            yield return new Fixture(862, "memories-profile-seen", "The same after a visit to the achievements' page: the new ones have left the plaque with the \"!\", the next goals stand there, paler", (p, data) =>
            {
                DesignApp app = MemoryApp(content, data);
                KeepMemories(app, opened: true);

                // First one new alone, its next step the closest goal of all: it stands once, and its visit never empties the plaque.
                SetFacts(app, ("better_together", 40));
                Expect(app.Memory.Fresh.Count == 1 && app.Memory.Goals[0].Def.Id == "better_together" && app.Memory.Fill.Count >= 2 && app.Memory.Fill.All(g => g.Def.Id != "better_together"), "never its own next step beside it");
                app.OpenProfile();
                Run(app, p, 1.4f);
                app.OpenAchievements();
                Run(app, p, 0.3f);
                Expect(app.Back() && app.Memory.SwapAt >= 0f, "back, its place gives way");
                for (float t = 0f; t < MemoryLaneLook.SwapAt + MemoryLaneLook.SwapSeconds + 0.2f; t += Frame)
                {
                    Run(app, p, Frame);
                    Box well = MemoryLane.Layout(p, app, ProfilePage(p)).Awards.Well;
                    Expect(p.Texts.Count(w => w.Box.CenterY > well.Top && w.Box.CenterY < well.Bottom && (w.Text.Contains('/') || w.Text == PlaytestText.T("profile.done"))) >= 2, "two places stand at every moment, " + t);
                }

                Expect(app.Back() && app.Screen == Design.Screen.Home, "home again");
                SetFacts(app, ("better_together", 8));
                NewAwards(app);
                RunTo(app, p, 0.6f);
                Tap(p, AvatarOnHome(p));
                Run(app, p, 1.4f);
                Tap(p, MemoryLane.Layout(p, app, ProfilePage(p)).Awards.Slab);
                Expect(app.Screen == Design.Screen.Achievements, "the plaque opens the achievements' page");
                Run(app, p, 0.3f);
                Expect(app.Back() && app.Screen == Design.Screen.Profile, "back to the profile");
                Run(app, p, 0.2f);
                Expect(app.Memory.Fresh.Count == 0 && !app.Memory.News && Shows(p, PlaytestText.T("profile.done")), "seen: they stand for a moment more");
                Run(app, p, MemoryLaneLook.SwapAt + MemoryLaneLook.SwapSeconds + 0.3f);
                Expect(Shows(p, PlaytestText.T("profile.next_goals")) && !Shows(p, PlaytestText.T("profile.done")) && app.Memory.Goals.Count == 3, "then the next goals");
                var other = new PlaytestMeta(data);
                Expect(AchievementNews.Fresh(other.Save).Count == 0, "written: a restart shows nothing new");
                PlaquesFit(p, app);
            });
            yield return new Fixture(864, "memories-achievements", "The achievements' own page: the new ones first under their ribbons, the earned ones with the check, the others pale with the padlock, the count and its bar", (p, data) =>
            {
                DesignApp app = MemoryApp(content, data);
                NewAwards(app);
                app.OpenProfile();
                Run(app, p, 0.2f);
                app.OpenAchievements();
                Run(app, p, 0.2f);
                AwardsPageRegions r = MemoryLaneLook.Awards(p.Width, p.Height, p.Insets);
                Expect(app.Memory.Page.Count == Achievements.All.Count && app.Memory.VisitFresh.Count == 3 && app.Memory.VisitFresh.Contains(app.Memory.Page[0].Def.Id), "every achievement, the new ones first");
                Tap(p, r.Tile(0, 0f));
                Expect(app.Meta.Wardrobe.Profile.Badge?.Id == app.Memory.Page[0].Def.BadgeId, "a tap wears an earned badge");
                Run(app, p, Frame);
                Expect(p.Texts.Any(t => t.Text == PlaytestText.T("profile.badge_equipped") && t.Box.Top > r.Note.Top - (r.W * 0.03f)), "said in the note's place, never over the badge");
                Drag(p, r.Tile(4, 0f).CenterX, p.Height * 0.8f, r.Tile(4, 0f).CenterX, -9000f);
                Run(app, p, 0.2f);
                int last = app.Memory.Page.Count - 1;
                Box end = r.Tile(last, app.Memory.AwardsScroll);
                Expect(Math.Abs(app.Memory.AwardsScroll - r.MaxScroll(last + 1)) < 1f && end.Bottom < r.Note.Top, "the list scrolls to its last row, clear of the note");
                Tap(p, end);
                Expect(app.HomeToastText == PlaytestText.T("profile.achievement_help." + app.Memory.Page[last].Def.Id), "one not earned says how");
                Drag(p, r.Tile(4, 0f).CenterX, p.Height * 0.5f, r.Tile(4, 0f).CenterX, 9000f);
                Run(app, p, 2f);
                Expect(app.Memory.AwardsScroll == 0f, "and back to its top");
            });
            yield return new Fixture(865, "memories-page", "Memory Lane: the finished events, the last one first, each with its photo, its day and View, and the next one's place", (p, data) =>
            {
                DesignApp app = MemoryApp(content, data);
                KeepMemories(app, opened: true);
                app.OpenProfile();
                Run(app, p, 0.2f);
                app.OpenMemories();
                Run(app, p, 0.3f);
                Expect(app.Memory.Memories.Count == 2 && app.Memory.Memories[0].Def == MemoryCatalog.EarthDay, "the last one first");
                Expect(p.Texts.Count(t => t.Text == PlaytestText.T("memories.view")) == 2 && Shows(p, PlaytestText.T("memories.next_title")), "a View each and the next event's place");
                Tap(p, MemoryLaneLook.Card(ProfilePage(p), 1, 0f).Photo.Paper);
                Expect(app.IsOpen(Overlay.MemoryPhoto) && app.Memory.PhotoIndex == 1, "a tap on the photo itself opens it too");
                Run(app, p, 1.8f);
                Expect(app.Back(), "closed again");
                Run(app, p, MemoryLaneLook.CloseSeconds + 0.3f);
                Expect(app.Overlays.Count == 0, "back on the page");
            });
            yield return new Fixture(867, "memories-photo-rooftop", "Memory Lane: Rooftop Romance's final picture as the white photo card with its name, day and stamp, the close at its top right", (p, data) => PhotoFrame(p, data, 1));
            yield return new Fixture(868, "memories-photo-earthday", "The same with Earth Day's", (p, data) => PhotoFrame(p, data, 0));
            void PhotoFrame(SkiaPainter p, string data, int index)
            {
                DesignApp app = MemoryApp(content, data);
                KeepMemories(app, opened: false);
                app.OpenProfile();
                Run(app, p, 0.2f);
                app.OpenMemories();
                Run(app, p, 0.3f);
                string id = app.Memory.Memories[index].Def.Id;
                Tap(p, MemoryLaneLook.Card(ProfilePage(p), index, 0f).View);
                Expect(app.IsOpen(Overlay.MemoryPhoto), "View opens the photo card");
                Run(app, p, MemoryLaneLook.ShineAt + MemoryLaneLook.ShineSeconds + 0.2f);
                PhotoCardRegions r = MemoryLaneLook.Photo(p.Width, p.Height, p.Insets);
                Expect(!app.Memory.Memories[index].Memory.New && app.Memory.Memories.Any(m => m.Memory.New), "an opened photo is no longer new, the other still is");
                Expect(p.Slots.Contains("ui.memory.photo") && p.Slots.Contains("ui.memory.stamp"), "the photo and its stamp");
                Tap(p, r.Close);
                Run(app, p, MemoryLaneLook.CloseSeconds + 0.1f);
                Expect(app.Overlays.Count == 0 && app.Screen == Design.Screen.Memories, "the cross closes it back into its card");
                app.OpenMemory(index);
                Run(app, p, 1.8f);
                Expect(app.Back() && app.IsOpen(Overlay.MemoryPhoto), "the system back closes it the same way");
                Run(app, p, MemoryLaneLook.CloseSeconds + 0.1f);
                Expect(app.Overlays.Count == 0 && app.Memory.Memories[index].Def.Id == id, "closed");
                app.OpenMemory(index);
                Run(app, p, 1.8f);
            }

            yield return new Fixture(869, "memories-flight-scene", "After Collect: the rewards gone, the finished park sharp over the screen", (p, data) =>
            {
                DesignApp app = MemoryApp(content, data);
                RunTo(app, p, 1.2f);
                CollectEvent(app, p, rooftop: false);
                Run(app, p, MemoryLaneLook.SharpSeconds + 0.2f);
                Expect(app.Memory.Covers && p.Slots.Contains(MemoryLaneLook.FlightSlot), "the scene covers the screen");
            });
            yield return new Fixture(870, "memories-flight-photo", "Then it is a white photo hanging over Home for about a second", (p, data) =>
            {
                DesignApp app = MemoryApp(content, data);
                RunTo(app, p, 1.2f);
                CollectEvent(app, p, rooftop: false);
                Flown(app, p, 1.2f);
                Expect(Shows(p, PlaytestText.T("minigame.earthday.title")), "its name in its foot");
            });
            yield return new Fixture(871, "memories-flight-landing", "It flies up into the avatar, sparkles behind it", (p, data) =>
            {
                DesignApp app = MemoryApp(content, data);
                RunTo(app, p, 1.2f);
                CollectEvent(app, p, rooftop: false);
                Flown(app, p, MemoryLaneLook.FlyAt + 0.62f);
            });
            yield return new Fixture(872, "memories-later-event", "A later event: the photo has landed, the avatar keeps the \"!\", Home stays bright, no guide", (p, data) =>
            {
                DesignApp app = MemoryApp(content, data);
                EventMemories.GuideDone(app.Meta.Save);
                RunTo(app, p, 1.2f);
                CollectEvent(app, p, rooftop: false);
                Flown(app, p, MemoryLaneLook.FlightSeconds);
                Run(app, p, 2f);
                Expect(app.Memory.Flying == null && app.Memory.Step == MemoryGuideStep.None && app.Memory.News, "only the \"!\"");
                Expect(app.Meta.Save.Purchases.Ledger.Count(l => l.ProductId == EarthDayPlan.Plan.GrandReward) == 1, "the chest was credited once");
            });
            yield return new Fixture(873, "memories-none", "The profile before any event was finished: three empty places, no \"!\"; more new achievements than fit, the rest counted", (p, data) =>
            {
                DesignApp app = MemoryApp(content, data);
                SetFacts(app, ("natural_talent", 10), ("lotus_mind", 1), ("breathing_room", 10), ("tough_bloom", 10), ("key_keeper", 5));

                // Every level won: no goal is left, the latest earned ones stand on the plaque.
                var seen = new SortedDictionary<string, long>(app.Meta.Save.Stats.Groups[AchievementNews.SeenGroup], StringComparer.Ordinal);
                int won = app.Meta.Save.Progression.HighestCompletedLevel;
                app.Meta.Save.Progression.HighestCompletedLevel = app.LastLevel;
                AchievementNews.MarkSeen(app.Meta.Save);
                app.OpenProfile();
                Run(app, p, 1.4f);
                Expect(app.Memory.Fresh.Count == 0 && app.Memory.Goals.Count == 0 && app.Memory.Shelf.Count == 3 && p.Texts.Count(t => t.Text == PlaytestText.T("profile.done")) == 3 && !Shows(p, PlaytestText.T("profile.next_goals")), "the last three earned");
                app.Meta.Save.Progression.HighestCompletedLevel = won;
                app.Meta.Save.Stats.Groups[AchievementNews.SeenGroup] = seen;
                app.Back();
                Run(app, p, 0.3f);
                app.OpenProfile();
                Run(app, p, 1.4f);
                Expect(app.Memory.Memories.Count == 0 && !app.Memory.MemoryNews && app.Memory.Fresh.Count == 5 && Shows(p, PlaytestText.F("profile.more_new", 2)), "three new ones and +2");
                PlaquesFit(p, app);
            });
            yield return new Fixture(874, "memories-page-empty", "Memory Lane before any event was finished: the next event's place alone", (p, data) =>
            {
                DesignApp app = MemoryApp(content, data);
                app.OpenProfile();
                Run(app, p, 0.2f);
                app.OpenMemories();
                Run(app, p, 0.3f);
                Expect(!Shows(p, PlaytestText.T("memories.view")) && Shows(p, PlaytestText.T("memories.next_title")), "no event yet");
            });
            yield return new Fixture(875, "memories-earlier-finisher", "A player who finished both events before the profile kept them: their photos are there, new, with no guide", (p, data) =>
            {
                DesignApp before = MemoryApp(content, data);
                before.Rooftop.Set(RooftopPlan.LastStep, 5, before.Now, MakeoverFinale.Completed, RooftopPlan.Avatars[0]);
                before.EarthDay.Set(EarthDayPlan.LastStep, 5, before.Now, MakeoverFinale.Completed);
                before.Meta.Events.Credit(EarthDayPlan.Plan.RewardKey(before.Meta.Save.LocalPlayerId), EarthDayPlan.Plan.GrandReward, 500, null, null);
                DesignApp app = new DesignApp(data, content, new Silence(), false);
                CloseAll(app);
                Expect(app.Memory.Memories.Count == 2 && app.Memory.MemoryNews && app.Memory.Memories.All(m => m.Memory.New), "both found, both new");
                Expect(app.Memory.Memories[0].Def == MemoryCatalog.EarthDay && app.Memory.Memories[0].Memory.Day != null && app.Memory.Memories[1].Memory.Day == null, "the day from the ledger, else the event's month");
                RunTo(app, p, 2.5f);
                Expect(app.Memory.Step == MemoryGuideStep.None, "no guide for them");
                Tap(p, AvatarOnHome(p));
                Run(app, p, 1.6f);
                PlaquesFit(p, app);
            });
        }

        private static Box AvatarOnHome(SkiaPainter p) => HomeScreen.AvatarBox(p, ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p)));

        /// <summary>Draws until the flight is <paramref name="t"/> seconds on (Home's pictures are made at once in the preview).</summary>
        private static void Flown(DesignApp app, SkiaPainter p, float t)
        {
            for (int i = 0; i < 900 && app.Memory.Flying != null && app.Memory.FlightTime < t; i++)
            {
                Run(app, p, Frame);
            }
        }

        /// <summary>The plaques stand in the safe area, their medals, names and pills inside their wells.</summary>
        private static void PlaquesFit(SkiaPainter p, DesignApp app)
        {
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            (PlaqueRegions awards, PlaqueRegions lane) = MemoryLane.Layout(p, app, ProfilePage(p));
            Expect(awards.Slab.Within(safe) && lane.Slab.Within(safe) && awards.Slab.Bottom < lane.Slab.Top, "both plaques in the safe area");
            for (int i = 0; i < 3; i++)
            {
                MedalPlace place = MemoryLaneLook.Medal(awards, i, app.Memory.Fresh.Count == 0);
                Expect(place.Art.Within(awards.Well) && place.Pill.Within(awards.Well) && MemoryLaneLook.PlaquePhoto(lane, i).Paper.Within(lane.Well), "place " + i + " inside its well");
            }
        }

        /// <summary>
        /// The way from Collect to the photo card and back as video frames (<c>--memory-motion</c>), 30 a second, by real taps: Earth Day's
        /// chest, the flight, the guide's three taps, the photo, its close, then the player's own look at the new achievements.
        /// </summary>
        public static void MemoryMotionVideo(ContentSet content, string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            int every = int.TryParse(Environment.GetEnvironmentVariable("BLOOMLINGS_FRAME_EVERY"), out int skip) ? Math.Max(1, skip) : 1;
            int from = int.TryParse(Environment.GetEnvironmentVariable("BLOOMLINGS_FRAME_FROM"), out int first) ? first : 0;
            int until = int.TryParse(Environment.GetEnvironmentVariable("BLOOMLINGS_FRAME_UNTIL"), out int last) ? last : int.MaxValue;
            string data = Path.Combine(Path.GetTempPath(), "bloomlings-memory-motion-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = MemoryApp(content, data);
            RunTo(app, p, 1.5f);
            NewAwards(app);
            AchievementNews.MarkSeen(app.Meta.Save);
            app.OpenEarthDay();
            Run(app, p, 0.2f);
            app.EarthDay.Set(EarthDayPlan.LastStep, 5, app.Now, MakeoverFinale.Opened);
            Run(app, p, 0.6f);
            int n = 0;
            var marks = new List<string>();
            void Mark(string what) => marks.Add(n + " " + what);
            void Shoot(float seconds)
            {
                for (float t = 0f; t < seconds - 0.001f; t += 1f / 30f, n++)
                {
                    p.Now += 1f / 30f;
                    p.BeginFrame();
                    app.Draw(p, 1f / 30f);
                    if (n >= from && n < until && n % every == 0)
                    {
                        File.WriteAllBytes(Path.Combine(folder, n.ToString("0000") + ".png"), p.Png());
                    }
                }
            }

            void Do(string what, Box at, float after)
            {
                Mark("tap " + what + " " + (int)at.CenterX + " " + (int)at.CenterY);
                Tap(p, at);
                Shoot(after);
            }

            Shoot(1.0f);
            Do("collect", MakeoverScreen.FinaleRegions(p, EarthDayPlan.Grand).Collect, 0.1f);
            for (int i = 0; i < 400 && app.Memory.Step == MemoryGuideStep.None; i++)
            {
                Shoot(1f / 30f);
            }

            Mark("guide avatar");
            Shoot(1.6f);
            // The achievements of the last levels show on the plaque: three of them are new.
            app.Meta.Save.Stats.Groups.Remove(AchievementNews.SeenGroup);
            SetFacts(app, ("tough_bloom", 7), ("natural_talent", 1), ("lotus_mind", 1));
            foreach (string id in new[] { "first_bloom", "tough_bloom", "better_together", "breathing_room", "chain_reaction", "picture_explorer" })
            {
                SeenStep(app, id);
            }

            app.Memory.Refresh();
            Do("avatar", AvatarOnHome(p), MemoryLaneLook.PlaqueStepAt + 1.7f);
            Do("plaque", MemoryLane.Layout(p, app, ProfilePage(p)).Memories.Slab, MemoryLaneLook.ViewStepAt + 1.7f);
            Do("view", MemoryLaneLook.Card(ProfilePage(p), 0, 0f).View, 3.0f);
            Mark("free");
            Do("close", MemoryLaneLook.Photo(p.Width, p.Height, p.Insets).Close, 1.5f);
            Do("back", ProfilePage(p).Header.Back, 1.4f);
            Do("awards", MemoryLane.Layout(p, app, ProfilePage(p)).Awards.Slab, 1.2f);
            AwardsPageRegions r = MemoryLaneLook.Awards(p.Width, p.Height, p.Insets);
            for (int i = 0; i < 18; i++)
            {
                app.Memory.AwardsScroll = r.W * 0.30f * Kit.Ease((i + 1) / 18f);
                Shoot(1f / 30f);
            }

            Shoot(0.5f);
            Do("back", r.Header.Back, 3.0f);
            Mark("end");
            File.WriteAllLines(Path.Combine(folder, "marks.txt"), marks);
            Directory.Delete(data, recursive: true);
        }

        /// <summary>Marks what achievement <paramref name="id"/> has reached as seen.</summary>
        private static void SeenStep(DesignApp app, string id)
        {
            if (!app.Meta.Save.Stats.Groups.TryGetValue(AchievementNews.SeenGroup, out SortedDictionary<string, long>? seen))
            {
                app.Meta.Save.Stats.Groups[AchievementNews.SeenGroup] = seen = new SortedDictionary<string, long>(StringComparer.Ordinal);
            }

            seen[id] = Achievements.Of(app.Meta.Save).First(s => s.Def.Id == id).Tier;
        }
    }
}
