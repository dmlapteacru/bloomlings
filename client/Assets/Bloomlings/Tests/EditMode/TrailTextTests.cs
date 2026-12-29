using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Client.UI.Localization;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The trail events' player texts (<see cref="TrailText"/>): their keys are made from each event's prefix at run time, out of the
    /// localization test's sight, so they are checked here.
    /// </summary>
    public class TrailTextTests
    {
        /// <summary>
        /// Every trail event's prefix and its levels' set in the round statistics with its plan (the playtest's <c>TrailEvent.TextPrefix</c>,
        /// <c>StatsSet</c> and <c>Plan</c>): a new event adds its line here.
        /// </summary>
        private static readonly (string Prefix, string StatsSet, TrailPlan Plan)[] Events =
        {
            ("heartweek", "heartweek", TrailPlans.HeartWeek),
            ("eggtrail", "eggtrail", TrailPlans.EggTrail),
        };

        [Test]
        public void EveryEventsTexts_AreInTheEnglishTable()
        {
            Dictionary<string, string> english = Loc.ParseCsv(File.ReadAllText(Path.Combine(Application.dataPath, "Bloomlings", "UI", "Localization",
                "Resources", Loc.EnglishResource + ".csv")));
            var missing = new List<string>();
            foreach ((string prefix, string set, TrailPlan plan) in Events)
            {
                missing.AddRange(TrailText.Keys(prefix, set, plan).Where(key => !english.ContainsKey(key)));
            }

            Assert.That(missing, Is.Empty);
            Assert.That(TrailText.Keys("heartweek", "heartweek", TrailPlans.HeartWeek).Any(key => key == "heartweek.collect" || key.Contains(".avatar.")), Is.False,
                "a grand stop paid when it is reached asks for no Collect");
            Assert.That(TrailText.Keys("eggtrail", "eggtrail", TrailPlans.EggTrail), Does.Contain("eggtrail.avatar.bloom_golden_egg_motion"), "an avatar's name by its picture");
        }

        /// <summary>The playtest's trail pages ask only for names the kit lists (their <c>T("…")</c> / <c>F("…")</c> calls, when the repository has them).</summary>
        [Test]
        public void ThePages_AskOnlyForListedTexts()
        {
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "playtest", "design"));
            if (!Directory.Exists(folder))
            {
                Assert.Ignore("No playtest sources here.");
            }

            var listed = new HashSet<string>(TrailText.Names.Concat(TrailText.GrandNames).Append(TrailText.PickName).Append(TrailText.ChoiceName));
            var call = new Regex(@"(?:\be\.|\bEvent\.|[^.\w])[TF]\(([^;]*?)[,)]");
            var name = new Regex(@"""([a-z0-9_.]+)""");
            var asked = new List<string>();
            foreach (string file in Directory.GetFiles(folder, "Trail*.cs").Concat(Directory.GetFiles(folder, "HeartWeekScreen.cs")).Concat(Directory.GetFiles(folder, "EggTrail*.cs")))
            {
                foreach (Match m in call.Matches(File.ReadAllText(file)))
                {
                    asked.AddRange(name.Matches(m.Groups[1].Value).Cast<Match>().Select(n => n.Groups[1].Value));
                }
            }

            // Their "How to play?" stands with every other page's.
            asked.AddRange(new Regex(@"\be\.T\(""([a-z0-9_.]+)""\)").Matches(File.ReadAllText(Path.Combine(folder, "HowToPlay.cs"))).Cast<Match>().Select(m => m.Groups[1].Value));
            Assert.That(asked, Does.Contain("howto.win").And.Contain("reset").And.Contain("sign"), "the pages' texts found");
            Assert.That(asked.Where(n => !listed.Contains(n) && n != TrailText.AvatarPrefix), Is.Empty);
        }
    }
}
