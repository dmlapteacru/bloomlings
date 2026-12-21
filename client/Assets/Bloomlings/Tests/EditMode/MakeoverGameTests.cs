using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.UI.Design;
using Bloomlings.Client.UI.Localization;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The makeover framework (<see cref="MakeoverGame"/>, <see cref="MakeoverPlan"/>): a plan of its own with a currency of its own
    /// and a cleanup step of twelve items (the first cleared pays the step's price once, each tap clears one, the last builds the
    /// step), saved and read back; Rooftop Romance's saved lines unchanged by it.
    /// </summary>
    public class MakeoverGameTests
    {
        private static readonly string[] Items =
        {
            "clean_one", "clean_two", "clean_three", "clean_four", "clean_five", "clean_six", "clean_seven", "clean_eight", "clean_nine",
            "clean_ten", "clean_eleven", "clean_twelve",
        };

        private static readonly MakeoverChest Grand = new MakeoverChest(300, new BoosterGrant(1, 1, 1, 1), new string[0]);

        /// <summary>
        /// A small park: step 1 the cleanup (3 shovels), steps 2 and 3 on it, step 4 on 2, step 5 on 3 and 4; two chapters, the first
        /// with a chest of its own; no avatars; shovels saved as "shovels=".
        /// </summary>
        private static MakeoverPlan Park(int start = 10) => new MakeoverPlan("park_test", new[] { 0, 3, 1, 2, 2, 4 },
            new[] { new int[0], new int[0], new[] { 1 }, new[] { 1 }, new[] { 2 }, new[] { 3, 4 } },
            new[] { new MakeoverChapter(2, new MakeoverChest(50, new BoosterGrant(0, 1, 0, 0), new string[0])), new MakeoverChapter(5) },
            Grand, start, 10, "shovels", 1, Items);

        [Test]
        public void ThePlan_RefusesWhatCannotBePlayed()
        {
            int[][] two = { new int[0], new int[0], new int[0] };
            var chapters = new[] { new MakeoverChapter(2) };
            Assert.Throws<ArgumentException>(() => new MakeoverPlan("x", new[] { 0, 1, 1 }, new[] { new int[0] }, chapters, Grand, 5, 10, "hearts"),
                "every step needs its requirements");
            Assert.Throws<ArgumentException>(() => new MakeoverPlan("x", new[] { 0, 1, 1 }, two, new[] { new MakeoverChapter(1) }, Grand, 5, 10, "hearts"),
                "the last chapter closes on the last step");
            Assert.Throws<ArgumentException>(() => new MakeoverPlan("x", new[] { 0, 1, 1 }, two, chapters, Grand, 5, 10, "hearts", 1),
                "a cleanup step needs its items");
            Assert.Throws<ArgumentException>(() => new MakeoverPlan("x", new[] { 0, 1, 1 }, two, chapters, Grand, 5, 10, "hearts", 0, Items),
                "items need their step");
            Assert.Throws<ArgumentException>(() => new MakeoverPlan("x", new[] { 0, 1, 1 }, two, chapters, Grand, 5, 10, "hearts", 1, new[] { "a", "a" }),
                "the items are unique");
            Assert.Throws<ArgumentException>(() => new MakeoverPlan("x", new[] { 0, 1, 1 }, two, chapters, Grand, 5, 10, "hearts", 1, new[] { "a,b" }),
                "an item's id fits the saved list");
            Assert.Throws<ArgumentException>(() => new MakeoverPlan("x", new[] { 0, 1, 1 }, two, chapters, Grand, 5, 10, "a=b"),
                "the currency's key names a line");
            foreach (string reserved in new[] { "progress", "built", "run", "finale", "chest", "avatar", "cleared", "cleanup" })
            {
                Assert.Throws<ArgumentException>(() => new MakeoverPlan("x", new[] { 0, 1, 1 }, two, chapters, Grand, 5, 10, reserved),
                    "the currency's key is not one of the saved lines' own: " + reserved);
            }

            Assert.Throws<ArgumentException>(() => new MakeoverPlan("x", new[] { 0, 1, 1 }, two, chapters, Grand, 5, 10, " shovels"),
                "the currency's key is read back trimmed");
            Assert.Throws<ArgumentException>(() => new MakeoverPlan("x", new[] { 0, 1, 1 }, new[] { new int[0], new int[0], new[] { 3 } }, chapters, Grand, 5, 10, "hearts"),
                "a step stands on steps of the plan");
            Assert.Throws<ArgumentException>(() => new MakeoverPlan("x", new[] { 0, 1, 1 }, new[] { new int[0], new int[0], new[] { 0 } }, chapters, Grand, 5, 10, "hearts"),
                "step 0 is no requirement");
            Assert.Throws<ArgumentException>(() => new MakeoverPlan("x", new[] { 0, 1, 1 }, new[] { new int[0], new int[0], new[] { 2 } }, chapters, Grand, 5, 10, "hearts"),
                "a step never stands on itself");
            Assert.Throws<ArgumentException>(() => new MakeoverPlan("x", new[] { 0, 1, 1 }, new[] { new int[0], new[] { 2 }, new int[0] }, chapters, Grand, 5, 10, "hearts"),
                "a step stands on earlier ones only (no circle, the plan's order builds them all)");
            Assert.Throws<ArgumentException>(() => new MakeoverPlan("x", new[] { 0, 1, 1 }, new[] { new[] { 1 }, new int[0], new int[0] }, chapters, Grand, 5, 10, "hearts"),
                "step 0 stands on nothing");
            Assert.Throws<ArgumentException>(() => new MakeoverPlan("x", new[] { 0, 1, 1, 1 }, new[] { new int[0], new int[0], new int[0], new int[0] },
                new[] { new MakeoverChapter(2), new MakeoverChapter(2), new MakeoverChapter(3) }, Grand, 5, 10, "hearts"), "the chapters close one after another");
            Assert.DoesNotThrow(() => new MakeoverPlan("x", new[] { 0, 1, 1 }, new[] { new int[0], new int[0], new[] { 1 } }, chapters, Grand, 5, 10, "shovels"),
                "a step on an earlier one");
        }

        [Test]
        public void ThePlan_KeepsItsOwnData()
        {
            MakeoverPlan plan = Park();
            Assert.That(plan.LastStep == 5 && plan.EventId == "park_test" && plan.CurrencyKey == "shovels", Is.True);
            Assert.That(plan.GrandReward, Is.EqualTo("event.park_test.grand"));
            Assert.That(plan.RewardKey("p1"), Is.EqualTo("event.park_test.grand:p1"));
            Assert.That(plan.Avatars, Is.Empty, "no avatars to pick");
            Assert.That(plan.CleanupStep == 1 && plan.CleanupItems.SequenceEqual(Items), Is.True);
            Assert.That(plan.IsCleanupItem("clean_seven") && !plan.IsCleanupItem("clean_thirteen") && !plan.IsCleanupItem(null), Is.True);
            Assert.That(plan.Total, Is.EqualTo(12));
            Assert.That(plan.Chapters.Select(c => c.Last), Is.EqualTo(new[] { 2, 5 }));
            Assert.That(plan.Along(1), Is.EqualTo(0.5f).Within(1e-5f));
            Assert.That(plan.ChaptersDone(2), Is.EqualTo(1));
        }

        [Test]
        public void TheCleanup_IsNeverBought_ItsItemsAreCleared()
        {
            var game = new MakeoverGame(Park());
            Assert.That(game.Currency, Is.EqualTo(10), "the plan's start");
            Assert.That(game.Available, Is.EqualTo(new[] { 1 }), "only the cleanup at first");
            Assert.That(game.Buy(1), Is.EqualTo(MakeoverBuy.Locked), "the cleanup is cleared, not bought");
            Assert.That(game.Buy(2), Is.EqualTo(MakeoverBuy.Locked), "nothing stands before the park is clean");
            Assert.That(game.Clear("clean_thirteen"), Is.EqualTo(MakeoverClear.Locked), "only the plan's items");
            Assert.That(game.Currency, Is.EqualTo(10));
        }

        [Test]
        public void TheFirstItem_PaysTheStepOnce_EachTapClearsOne_TheLastBuildsTheStep()
        {
            var game = new MakeoverGame(Park());
            Assert.That(game.PriceOf(1) == 3 && game.Cost == 3, Is.True, "the cleanup's price before it is paid");
            Assert.That(game.Clear("clean_five"), Is.EqualTo(MakeoverClear.Cleared));
            Assert.That(game.Currency == 7 && game.CleanupPaid, Is.True, "the first item pays the step's price");
            Assert.That(game.PriceOf(1) == 0 && game.CanAfford(1), Is.True, "nothing more to pay");
            Assert.That(game.Clear("clean_five"), Is.EqualTo(MakeoverClear.Locked), "an item is cleared once");
            Assert.That(game.IsCleared("clean_five") && !game.Remains("clean_five") && game.Remains("clean_one"), Is.True);
            Assert.That(game.Remaining.Count, Is.EqualTo(11));
            foreach (string id in Items.Where(i => i != "clean_five" && i != "clean_twelve"))
            {
                Assert.That(game.Clear(id), Is.EqualTo(MakeoverClear.Cleared), id);
            }

            Assert.That(game.Currency, Is.EqualTo(7), "the price paid once only");
            Assert.That(game.Cleared.Count == 11 && !game.IsBuilt(1), Is.True);
            Assert.That(game.Cleared[0], Is.EqualTo("clean_one"), "the plan's order");
            Assert.That(game.Clear("clean_twelve"), Is.EqualTo(MakeoverClear.Built), "the last item builds the step");
            Assert.That(game.IsBuilt(1) && game.Progress == 1, Is.True);
            Assert.That(game.Cleared.Count == 0 && game.Remaining.Count == 0 && !game.CleanupPaid, Is.True, "the step built keeps no list");
            Assert.That(Items.All(game.IsCleared), Is.True, "every item gone with the step");
            Assert.That(game.Clear("clean_one"), Is.EqualTo(MakeoverClear.Locked), "nothing left to clear");
            Assert.That(game.Available, Is.EqualTo(new[] { 2, 3 }), "the pieces on the clean park");
            Assert.That(game.Format().Any(l => l.StartsWith("cleared=", StringComparison.Ordinal) || l.StartsWith("cleanup=", StringComparison.Ordinal)), Is.False,
                "a built cleanup keeps no lines");
        }

        [Test]
        public void TooFewToPay_ClearsNothing()
        {
            var game = new MakeoverGame(Park(), currency: 2);
            Assert.That(game.Clear("clean_one"), Is.EqualTo(MakeoverClear.Short));
            Assert.That(game.Currency == 2 && !game.CleanupPaid && game.Cleared.Count == 0, Is.True, "nothing changes");
            game.AddCurrency(1);
            Assert.That(game.Clear("clean_one"), Is.EqualTo(MakeoverClear.Cleared));
            Assert.That(game.Currency, Is.EqualTo(0));
            Assert.That(game.Clear("clean_two"), Is.EqualTo(MakeoverClear.Cleared), "paid: the next items cost nothing");
        }

        [Test]
        public void TheCleanupUnderWay_IsSavedAndReadBack()
        {
            MakeoverPlan plan = Park();
            var game = new MakeoverGame(plan);
            game.Clear("clean_three");
            game.Clear("clean_one");
            string[] lines = game.Format();
            Assert.That(lines, Is.EqualTo(new[] { "progress=0", "built=", "shovels=7", "run=1", "cleared=clean_one,clean_three", "cleanup=paid" }));
            MakeoverGame back = MakeoverGame.Parse(plan, lines);
            Assert.That(back.CleanupPaid && back.Currency == 7 && back.Cleared.SequenceEqual(new[] { "clean_one", "clean_three" }), Is.True);
            Assert.That(back.Format(), Is.EqualTo(lines), "the same lines again");

            MakeoverGame odd = MakeoverGame.Parse(plan, new[] { "progress=0", "built=", "shovels=4", "cleared=clean_two,bogus,clean_two" });
            Assert.That(odd.Cleared.SequenceEqual(new[] { "clean_two" }) && odd.CleanupPaid, Is.True, "an item cleared counts as paid, the plan's ids only");

            MakeoverGame all = MakeoverGame.Parse(plan, new[] { "progress=0", "built=", "shovels=4", "cleared=" + string.Join(",", Items) });
            Assert.That(all.IsBuilt(1) && all.Progress == 1 && !all.CleanupPaid, Is.True, "every item cleared builds the step");

            MakeoverGame fresh = MakeoverGame.Parse(plan, null);
            Assert.That(fresh.Currency == 10 && fresh.Progress == 0 && !fresh.CleanupPaid, Is.True, "a missing file: the plan's start");
        }

        [Test]
        public void TheWholePark_ClosesWithTheGrandChest_WithoutAvatars()
        {
            var game = new MakeoverGame(Park(), currency: 100);
            foreach (string id in Items)
            {
                game.Clear(id);
            }

            Assert.That(game.Buy(2) == MakeoverBuy.Bought && game.Buy(3) == MakeoverBuy.Bought && game.Buy(4) == MakeoverBuy.Bought, Is.True);
            Assert.That(game.Buy(5), Is.EqualTo(MakeoverBuy.Bought));
            Assert.That(game.Finished && game.Finale == MakeoverFinale.Closed && game.Chest == Grand, Is.True);
            Assert.That(game.Open() && game.CanCollect && !game.ChoosesAvatar, Is.True, "no avatar to pick before Collect");
            Assert.That(game.Currency, Is.EqualTo(100 - Park().Total));
        }

        [Test]
        public void TheStartOver_ForgetsTheCleanup()
        {
            var game = new MakeoverGame(Park(), currency: 100);
            foreach (string id in Items)
            {
                game.Clear(id);
            }

            game.Buy(2);
            game.Buy(3);
            game.Buy(4);
            game.Buy(5);
            game.Open();
            Assert.That(game.Complete(), Is.True);
            Assert.That(game.Restart(), Is.True);
            Assert.That(game.Progress == 0 && game.Run == 2 && game.Cleared.Count == 0 && !game.CleanupPaid && game.Remaining.Count == 12, Is.True);
        }

        [Test]
        public void RooftopsLines_StayAsTheyWere()
        {
            var game = new RooftopRomanceGame(progress: 3, hearts: 4);
            Assert.That(game.Format(), Is.EqualTo(new[] { "progress=3", "built=1,2,3", "hearts=4", "run=1" }), "no cleanup lines");
            Assert.That(RooftopPlan.Plan.CleanupStep == 0 && RooftopPlan.Plan.CleanupItems.Count == 0 && RooftopPlan.Plan.CurrencyKey == "hearts", Is.True);
            Assert.That(game.Clear("clean_one"), Is.EqualTo(MakeoverClear.Locked), "no cleanup on the terrace");
            RooftopRomanceGame back = RooftopRomanceGame.Parse(game.Format());
            Assert.That(back.Format(), Is.EqualTo(game.Format()));
            Assert.That(RooftopPlan.Plan.RewardKey("p1"), Is.EqualTo(RooftopRomanceGame.RewardKey("p1")));
        }

        [Test]
        public void AChaptersOwnChest_IsItsTooltipsPrizes()
        {
            MakeoverPlan plan = Park();
            IReadOnlyList<HeartWeekPrize> first = MakeoverLook.Prizes(plan, 0);
            Assert.That(first.Count == 2 && first.Any(p => p.Coins && p.Amount == 50), Is.True, "the first chapter's own chest");
            IReadOnlyList<HeartWeekPrize> grand = MakeoverLook.Prizes(plan, 1);
            Assert.That(grand.Any(p => p.Coins && p.Amount == 300), Is.True, "the grand chest's");
            Assert.That(MakeoverLook.Prizes(RooftopPlan.Plan, 0).Count, Is.EqualTo(RooftopRomanceLook.Prizes(0).Count), "Rooftop's stand-ins kept");
        }

        [Test]
        public void TheFinaleVideo_NamesAndTimesItsOwnFrames()
        {
            var video = new MakeoverVideo("earthday-finale-", 289, 24f);
            Assert.That(video.FrameName(0), Is.EqualTo("earthday-finale-001"));
            Assert.That(video.FrameName(288), Is.EqualTo("earthday-finale-289"));
            Assert.That(video.FrameName(500), Is.EqualTo("earthday-finale-289"), "clamped to the last");
            Assert.That(video.BackdropName(0) == "earthday-finale-bg-001" && video.BackdropName(500) == "earthday-finale-bg-289", Is.True, "each frame's blurred backdrop");
            string frames = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "playtest", "herovideo"));
            if (Directory.Exists(frames))
            {
                foreach (MakeoverVideo v in new[] { video, RooftopFinaleLook.Video })
                {
                    for (int i = 0; i < v.Frames; i++)
                    {
                        Assert.That(File.Exists(Path.Combine(frames, v.BackdropName(i) + ".webp")), Is.True, v.BackdropName(i) + " (tools/makeover/finale_backdrops.py)");
                    }
                }
            }
            Assert.That(video.Frame(-1f) == 0 && video.Frame(1f) == 24 && video.Frame(100f) == 288, Is.True);
            Assert.That(video.Seconds, Is.EqualTo(289f / 24f).Within(1e-5f));
            Assert.That(RooftopFinaleLook.FrameName(0), Is.EqualTo("rooftop-finale-001"), "Rooftop's frames unchanged");
            Assert.That(RooftopFinaleLook.VideoSeconds, Is.EqualTo(241f / 24f).Within(1e-5f));
        }

        [Test]
        public void AnySceneSize_FitsThePage_AndTheMarkersFollowTheirAnchors()
        {
            var screen = new Box(0f, 0f, 1080f, 2340f);
            var safe = new Box(0f, 80f, 1080f, 2300f);
            MakeoverRegions r = MakeoverLook.Page(screen, safe, 1f, 887f, 1774f);
            Assert.That(r.Scene.Width, Is.EqualTo(1080f).Within(0.5f), "the full width on a phone");
            Assert.That(r.Scene.Bottom, Is.EqualTo(screen.Bottom).Within(0.5f), "standing on the screen's bottom");
            Assert.That(r.Scene.Height / r.Scene.Width, Is.EqualTo(1774f / 887f).Within(1e-3f), "scaled as a whole");
            var markers = MakeoverLook.Markers(r, new[] { 2, 3 }, step => step == 2 ? (200f, 900f) : (700f, 1200f));
            Assert.That(markers.Select(m => m.Step), Is.EqualTo(new[] { 2, 3 }));
            Assert.That(markers.All(m => r.Screen.Contains(m.Circle.CenterX, m.Circle.CenterY)), Is.True);
        }
    

        /// <summary>
        /// Every makeover event's prefix with its plan (the playtest's <c>MakeoverEvent.TextPrefix</c> and <c>Plan</c>): a new event
        /// adds its line here, so its texts are checked as the localization test checks literal keys.
        /// </summary>
        private static readonly (string Prefix, MakeoverPlan Plan)[] Events = { ("minigame.rooftop", RooftopPlan.Plan), ("minigame.earthday", EarthDayPlan.Plan) };

        [Test]
        public void EveryEventsTexts_AreInTheEnglishTable()
        {
            Dictionary<string, string> english = Loc.ParseCsv(File.ReadAllText(Path.Combine(Application.dataPath, "Bloomlings", "UI", "Localization",
                "Resources", Loc.EnglishResource + ".csv")));
            var missing = new List<string>();
            foreach ((string prefix, MakeoverPlan plan) in Events)
            {
                missing.AddRange(MakeoverText.Keys(prefix, plan).Where(key => !english.ContainsKey(key)));
            }

            Assert.That(missing, Is.Empty);
            Assert.That(MakeoverText.Keys("minigame.rooftop", RooftopPlan.Plan), Does.Contain("minigame.rooftop.avatar.bloom_heart_princess_motion"),
                "an avatar's name by its picture");
            Assert.That(MakeoverText.Keys("x", Park()).Any(key => key.StartsWith("x.avatar.", StringComparison.Ordinal) || key == "x.pick"), Is.False,
                "no avatar texts without avatars");
        }

        /// <summary>The playtest's makeover page asks only for names the kit lists (its <c>e.T("…")</c> / <c>e.F(…)</c> calls, when the repository has them).</summary>
        [Test]
        public void ThePage_AsksOnlyForListedTexts()
        {
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "playtest", "design"));
            if (!Directory.Exists(folder))
            {
                Assert.Ignore("No playtest sources here.");
            }

            var listed = new HashSet<string>(MakeoverText.Names.Concat(MakeoverText.AvatarNames));
            var call = new Regex(@"\be\.[TF]\(([^;]*?)[,)]");
            var name = new Regex(@"""([a-z0-9_.]+)""");
            var asked = new List<string>();
            foreach (string file in Directory.GetFiles(folder, "Makeover*.cs"))
            {
                foreach (Match m in call.Matches(File.ReadAllText(file)))
                {
                    asked.AddRange(name.Matches(m.Groups[1].Value).Cast<Match>().Select(n => n.Groups[1].Value));
                }
            }

            Assert.That(asked, Is.Not.Empty, "the page's texts found");
            Assert.That(asked.Where(n => !listed.Contains(n) && n != MakeoverText.AvatarPrefix), Is.Empty);
        }
    }
}
