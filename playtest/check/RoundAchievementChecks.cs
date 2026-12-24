using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Services.Clock;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Definitions;
using Bloomlings.Core.Rounds;

namespace Bloomlings.Playtest.Check
{
    /// <summary>
    /// The achievements of the round levels through <see cref="PlaytestMeta"/>, on the published content: an older build's
    /// profile starts with nothing new, its past wins are filled in aside from the levels' data and are news, and a real win (a
    /// Hard level with latches, played by its saved solution) records its facts in the win's own save. Says how long the
    /// reading takes and how long it holds the frame that writes it.
    /// </summary>
    internal static class RoundAchievementChecks
    {
        /// <summary>A Hard level with three latches.</summary>
        private const int Played = 70;

        public static IEnumerable<string> Run(string root, out string summary)
        {
            var failures = new List<string>();
            void Expect(bool condition, string message)
            {
                if (!condition)
                {
                    failures.Add(message);
                }
            }

            string rounds = Path.Combine(root, "content/game/rounds");
            RoundContentSet Levels() => RoundContentSet.Read(path => File.ReadAllBytes(Path.Combine(rounds, "published", path)));
            string temp = Path.Combine(Path.GetTempPath(), "pt-achievements-" + Guid.NewGuid().ToString("N"));
            try
            {
                // An older build: wins on record as progress only, no facts and no marks of the news.
                Directory.CreateDirectory(Path.Combine(temp, SaveService.FolderName));
                var older = new SaveService(Path.Combine(temp, SaveService.FolderName), new SystemClock());
                older.Load().Progression.HighestCompletedLevel = Played - 1;
                older.Save();

                RoundContentSet levels = Levels();
                var meta = new PlaytestMeta(temp, new SystemClock(), rounds: levels);
                Expect(meta.NewAchievements.Count == 0, "what an older build's profile had reached is no news");
                Expect(meta.PastWins.Reading, "its past wins are read aside");
                Expect(!meta.PastWins.Tick(wait: false) || RoundAchievements.Filled(meta.Save) == Played - 1, "a frame does not wait for them");
                meta.PastWins.Tick(wait: true);
                int hard = Enumerable.Range(1, Played - 1).Count(n => levels.Listed(n).Class == RoundClass.Hard);
                Expect(Value(meta, "tough_bloom") == hard && Value(meta, "picture_explorer") == Played - 1 && Value(meta, "natural_talent") == 0 && Value(meta, "breathing_room") == 0,
                    $"L1 to L{Played - 1} are filled in: {hard} Hard levels and their pictures, never how they were won");
                Expect(meta.NewAchievements.Any(a => a.Def.Id == "tough_bloom") && meta.NewAchievements.All(a => a.Def.Id != "first_bloom"), "what the past wins add is news");
                meta.MarkAchievementsSeen();
                Expect(meta.NewAchievements.Count == 0, "looked at, nothing is new");

                // The level's saved solution, patient, as the level screen plays it.
                RoundLevel level = levels.GetLevel(Played);
                RoundProof proof = RoundJson.ReadProof(File.ReadAllText(Path.Combine(rounds, "proofs", $"L{Played:0000}.json")));
                var play = new RoundPlay(level);
                foreach (RoundCommand c in proof.Solution.Commands)
                {
                    while (play.Timeline.Pending) play.Advance(1.0 / 60.0, 2);
                    play.Commit(c.Type == RoundCommandType.Tap ? RoundAction.Tap(c.Index) : c.Type == RoundCommandType.Channel ? RoundAction.ChooseExit(c.Index) : RoundAction.BuildBridge(c.Index));
                }

                while (play.Timeline.Pending) play.Advance(1.0 / 60.0, 2);
                RoundWinFacts facts = RoundWinFacts.Of(Played, level, play.LatchesOpened, play.BoostersUsed, 0, play.PeakPlaces);
                long keys = Value(meta, "key_keeper");
                Expect(play.Status == RoundStatus.Won && facts.Latches == level.Latches.Count && facts.Latches > 0 && facts.PeakPlaces >= 1 && facts.PeakPlaces <= level.Capacity,
                    $"L{Played} is won with its {level.Latches.Count} latches opened");
                Expect(meta.CompleteLevel(Played, DifficultyClass.Hard, facts.OwnBoosters, round: facts) != null, "the win counts");
                string won = Told(meta);
                Expect(Value(meta, "tough_bloom") == hard + 1 && Value(meta, "key_keeper") == keys + facts.Latches && Value(meta, "natural_talent") == 1
                    && Value(meta, "breathing_room") == (facts.PeakPlaces <= RoundAchievements.CalmPlaces ? 1 : 0) && Value(meta, "picture_explorer") == Played,
                    "the win's facts are recorded: " + won);
                Expect(meta.CompleteLevel(Played, DifficultyClass.Hard, 0, round: facts) == null && Told(meta) == won, "the same win again records nothing");

                var again = new PlaytestMeta(temp, new SystemClock(), rounds: Levels());
                Expect(Told(again) == won && again.CurrentLevel == Played + 1, "the facts are saved with the win");
                Expect(!again.PastWins.Reading, "the next launch reads nothing more");
                Expect(again.NewAchievements.Select(a => a.Def.Id).SequenceEqual(meta.NewAchievements.Select(a => a.Def.Id)), "and shows the same news");

                // The reading's cost for a player at the last level: on its own thread, then the frame that writes it.
                PlayerSave last = PlayerSave.CreateNew("00000000000000000000000000000001", DateTime.UtcNow);
                last.Progression.HighestCompletedLevel = levels.LevelCount;
                var watch = Stopwatch.StartNew();
                IReadOnlyList<RoundLevelFacts> past = RoundAchievements.Read(Levels(), 1, levels.LevelCount);
                double read = watch.Elapsed.TotalMilliseconds;
                watch.Restart();
                RoundAchievements.Backfill(last, past);
                summary = $"L{Played} won with {facts.PeakPlaces} places at most: {won}; the past wins of {levels.LevelCount} levels read aside in {read:0} ms, written in {watch.Elapsed.TotalMilliseconds:0.0} ms";
            }
            catch (Exception error)
            {
                failures.Add(error.GetType().Name + ": " + error.Message);
                summary = "stopped";
            }
            finally
            {
                if (Directory.Exists(temp))
                {
                    Directory.Delete(temp, true);
                }
            }

            return failures;
        }

        private static long Value(PlaytestMeta meta, string id) => Achievements.Of(meta.Save).First(a => a.Def.Id == id).Value;

        private static string Told(PlaytestMeta meta) =>
            string.Join(" ", Achievements.Of(meta.Save).Where(a => a.Value > 0 && a.Def.Kind is AchievementKind.WinFact or AchievementKind.Pictures).Select(a => a.Def.Id + "=" + a.Value));
    }
}
