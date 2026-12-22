using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Tools.SlingshotPhysics
{
    /// <summary>
    /// How each table plays for a new player (the casual bot, many seeds): the acorns a table takes, whether a first shot shows
    /// (what the first three shots set moving), the biggest collapse, and how long a shot lasts from its strike. README.md.
    /// </summary>
    internal static class PlayReport
    {
        public static void Print(IReadOnlyList<PhysicsStage> stages, int seeds, int only, int goodSeeds)
        {
            Console.WriteLine("stage | things | casual mean (median, p90, worst) | cleared in 3 | good mean | first three shots: moved >= 3, <= 1 | all shots: moved, gone a shot | most gone at once (median of runs, best) | seconds from the strike: median, p90, slowest, within 2.5 s");
            double total = 0, totalGood = 0;
            for (int s = 0; s < stages.Count; s++)
            {
                if (only >= 0 && s != only)
                {
                    continue;
                }

                int stage = s;
                var runs = new PhysicsStageRun[seeds];
                Parallel.For(0, seeds, seed =>
                {
                    var random = new Random(((seed + 1) * 7919) + stage);
                    runs[seed] = SlingshotPhysicsBot.Play(stages, stage, (g, h) => SlingshotPhysicsBot.Casual(g, random));
                });
                var good = new int[goodSeeds];
                Parallel.For(0, goodSeeds, seed =>
                {
                    var random = new Random(((seed + 1) * 7919) + stage);
                    good[seed] = SlingshotPhysicsBot.Play(stages, stage, (g, h) => SlingshotPhysicsBot.Good(g, h, random)).Shots;
                });
                List<int> shots = runs.Select(r => r.Cleared ? r.Shots : 99).OrderBy(n => n).ToList();
                List<int> first = runs.SelectMany(r => r.Moved.Take(3)).ToList(), moved = runs.SelectMany(r => r.Moved).ToList(), gone = runs.SelectMany(r => r.Broken).ToList();
                List<double> seconds = runs.SelectMany(r => r.Steps).Select(n => (n * SlingshotPhysicsGame.Step) - (double)SlingshotPhysicsGame.FlightSeconds).OrderBy(n => n).ToList();
                List<int> most = runs.Select(r => r.MostAtOnce).OrderBy(n => n).ToList();
                Console.WriteLine("     gone by shot: " + string.Join(" ", Enumerable.Range(0, 14).Select(k => runs.Where(r => r.Broken.Count > k).Select(r => r.Broken[k]).DefaultIfEmpty(0).Average().ToString("0.0"))));
                int longest = Array.FindIndex(runs, r => r.Shots == runs.Max(x => x.Shots));
                if (runs[longest].Shots >= Long)
                {
                    Console.WriteLine($"     a long one, seed {longest + 1} (--trace-seed {longest + 1} --stage {s + 1}): {runs[longest].Shots} shots");
                }

                total += shots.Average();
                totalGood += goodSeeds > 0 ? good.Average() : 0;
                Console.WriteLine($"{s + 1,2} | {stages[s].Pieces.Count,2} | {shots.Average(),4:0.0} ({shots[seeds / 2]}, {At(shots, 0.9)}, {shots[^1]}) | {shots.Count(n => n <= 3) * 100.0 / seeds:0}% | {(goodSeeds > 0 ? good.Average() : 0):0.0} | {Share(first, n => n >= 3):0}%, {Share(first, n => n <= 1):0}% (of 3 none: {Share(first, n => n == 0):0}%) | {moved.Average():0.0}, {gone.Average():0.0} | {most[seeds / 2]}, {most[^1]} | {At(seconds, 0.5):0.0}, {At(seconds, 0.9):0.0}, {seconds[^1]:0.0}, {seconds.Count(n => n <= 2.5) * 100.0 / seconds.Count:0}% | fallen before the table {runs.Sum(r => r.Forward.Sum()) * 100.0 / Math.Max(1, runs.Sum(r => r.Fallen.Sum())):0}%");
            }

            Console.WriteLine($"in all: casual {total:0.0}, good {totalGood:0.0}");
        }

        /// <summary>
        /// A player in a hurry beside one who waits (<c>--quick</c>), the same seeds: a tap every <paramref name="every"/> seconds, give or take a
        /// tenth or two, at any thing seen, falling ones too ("any"), or at one that stands while there is one ("standing").
        /// </summary>
        public static void Quick(IReadOnlyList<PhysicsStage> stages, int seeds, int only, float every)
        {
            Console.WriteLine($"stage | who | acorns: mean (median, p90, worst) | not cleared in 60 | acorns that struck nothing, taps kept, acorns given back a run | seconds a table: mean, worst | longest from the last strike to the end | most acorns about at once | combo: median best, best");
            var totals = new double[3];
            for (int s = 0; s < stages.Count; s++)
            {
                if (only >= 0 && s != only)
                {
                    continue;
                }

                int stage = s;
                var waits = new PhysicsStageRun[seeds];
                Parallel.For(0, seeds, seed =>
                {
                    var random = new Random(((seed + 1) * 7919) + stage);
                    waits[seed] = SlingshotPhysicsBot.Play(stages, stage, (g, h) => SlingshotPhysicsBot.Casual(g, random));
                });

                // Tap, wind up, wait for the end, tap again a third of a second after it: what the page asked of a player before.
                List<double> its = waits.Select(r => r.Steps.Sum(n => (n * (double)SlingshotPhysicsGame.Step) + 0.65)).OrderBy(n => n).ToList();
                List<int> shots = waits.Select(r => r.Shots).OrderBy(n => n).ToList();
                totals[0] += shots.Average();
                Console.WriteLine($"{s + 1,2} | waits    | {shots.Average(),4:0.0} ({shots[seeds / 2]}, {At(shots, 0.9)}, {shots[^1]}) | {waits.Count(r => !r.Cleared)} | | {its.Average():0}, {its[^1]:0} | {waits.Max(r => r.Steps.Max()) * SlingshotPhysicsGame.Step - SlingshotPhysicsGame.FlightSeconds:0.0} | 1 | {waits.Select(r => r.MostAtOnce).OrderBy(n => n).ElementAt(seeds / 2)}, {waits.Max(r => r.MostAtOnce)}");
                foreach (bool standing in new[] { false, true })
                {
                    var runs = new PhysicsQuickRun[seeds];
                    Parallel.For(0, seeds, seed =>
                    {
                        var random = new Random(((seed + 1) * 7919) + stage);
                        runs[seed] = SlingshotPhysicsBot.PlayQuick(stages, stage, g => SlingshotPhysicsBot.Casual(g, random, standing), () => every + (0.3f * ((float)random.NextDouble() - 0.5f)));
                    });
                    shots = runs.Select(r => r.Shots).OrderBy(n => n).ToList();
                    totals[standing ? 2 : 1] += shots.Average();
                    Console.WriteLine($"{s + 1,2} | {(standing ? "standing" : "any     ")} | {shots.Average(),4:0.0} ({shots[seeds / 2]}, {At(shots, 0.9)}, {shots[^1]}) | {runs.Count(r => !r.Cleared)} | {runs.Average(r => r.Misses):0.00}, {runs.Average(r => r.Kept):0.00}, {runs.Average(r => r.Forgiven):0.00} | {runs.Average(r => r.Steps) * SlingshotPhysicsGame.Step:0}, {runs.Max(r => r.Steps) * SlingshotPhysicsGame.Step:0} | {runs.Max(r => r.LongestSettle):0.0} | {runs.Max(r => r.MostAcorns)} | {runs.Select(r => r.BestCombo).OrderBy(n => n).ElementAt(seeds / 2)}, {runs.Max(r => r.BestCombo)}");
                }
            }

            // How long the tables go on once the player stops: after bursts of two to five quick shots.
            for (int s = 0; s < stages.Count; s++)
            {
                if (only >= 0 && s != only)
                {
                    continue;
                }

                int stage = s;
                var settles = new double[seeds];
                Parallel.For(0, seeds, seed =>
                {
                    var random = new Random(((seed + 1) * 7919) + stage);
                    settles[seed] = SlingshotPhysicsBot.PlayQuick(stages, stage, g => SlingshotPhysicsBot.Casual(g, random), () => every, maxShots: 2 + (seed % 4)).LongestSettle;
                });
                List<double> sorted = settles.OrderBy(n => n).ToList();
                Console.WriteLine($"{s + 1,2} | still after a burst of 2 to 5: median {At(sorted, 0.5):0.0} s from the last strike, 95 % {At(sorted, 0.95):0.0}, longest {sorted[^1]:0.0}");
            }

            Console.WriteLine($"in all: waits {totals[0]:0.0}, quick at any thing {totals[1]:0.0}, quick at one that stands {totals[2]:0.0}");
        }

        /// <summary>What a step costs with several acorns about and everything tumbling (<c>--quick-perf</c>): each step the best of five runs of the same shots.</summary>
        public static void QuickPerf(IReadOnlyList<PhysicsStage> stages, int stage)
        {
            foreach (float every in new[] { 0.9f, 0.45f })
            {
                var best = new List<double>();
                var acorns = new List<int>();
                for (int pass = 0; pass < 6; pass++)
                {
                    int at = 0;
                    for (int seed = 0; seed < 6; seed++)
                    {
                        var random = new Random(seed + 1);
                        long from = System.Diagnostics.Stopwatch.GetTimestamp();
                        SlingshotPhysicsBot.PlayQuick(stages, stage, g => SlingshotPhysicsBot.Casual(g, random), () => every, windUp: 0.02f, reload: every, step: g =>
                        {
                            double ms = (System.Diagnostics.Stopwatch.GetTimestamp() - from) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
                            if (best.Count <= at)
                            {
                                best.Add(double.MaxValue);
                                acorns.Add(g.Acting.Count + (g.Flying ? 1 : 0));
                            }

                            best[at] = pass == 0 ? double.MaxValue : Math.Min(best[at], ms);
                            at++;
                            from = System.Diagnostics.Stopwatch.GetTimestamp();
                        });
                    }
                }

                foreach (int least in new[] { 1, 2, 3 })
                {
                    List<double> with = best.Where((_, i) => acorns[i] >= least).OrderBy(n => n).ToList();
                    if (with.Count > 0)
                    {
                        Console.WriteLine($"table {stage + 1}, a shot every {every:0.00} s, {least} or more acorns about: {with.Count} steps, median {At(with, 0.5):0.00} ms, 95 % {At(with, 0.95):0.00}, most {with[^1]:0.00}");
                    }
                }
            }
        }

        /// <summary>A casual run of so many acorns is worth a look: is something out of reach?</summary>
        private const int Long = 22;

        /// <summary>One casual run of <see cref="Print"/> shot by shot (<c>--trace-seed N --stage S</c>): what was aimed at, what it did, what is left at the end of each.</summary>
        public static void Trace(IReadOnlyList<PhysicsStage> stages, int stage, int seed)
        {
            var random = new Random((seed * 7919) + stage);
            using var game = new SlingshotPhysicsGame(stages, stage);
            for (int shot = 1; !game.StageCleared && shot <= 60; shot++)
            {
                (float u, float v) = SlingshotPhysicsBot.Casual(game, random);
                PhysicsItemKind? at = game.ItemAt(u, v)?.Item.Kind;
                game.AddAcorns(1);
                game.FireAt(u, v);
                game.RunShot();
                Console.WriteLine($"{shot}: at {at?.ToString() ?? "nothing"} ({u:0.00}, {v:0.00}), {game.Broken} gone, left {game.Items.Count}: " + string.Join(", ", game.Items.Take(6).Select(i => $"{i.Kind} hp{i.Hp} ({i.X:0.00}, {i.Y:0.00}, {i.Z:0.00})")));
            }
        }

        /// <summary>
        /// What a first shot at each thing seen does on a table as set (<c>--spots S</c>): the things it sets moving and takes, the mean of
        /// <paramref name="tries"/> shaky shots at it, so the spots where a hit hardly shows stand out.
        /// </summary>
        public static void Spots(IReadOnlyList<PhysicsStage> stages, int stage, int tries)
        {
            var seen = new List<(int Id, string What)>();
            using (var game = new SlingshotPhysicsGame(stages, stage))
            {
                foreach (PhysicsItem item in game.Items)
                {
                    if (SlingshotPhysicsBot.Visible(game, item, 0f, 0f) != null)
                    {
                        seen.Add((item.Id, $"{item.Kind,-10} {item.Placed.Pose,-8} x {(item.X - PhysicsView.Mid) / PhysicsVolumes.Unit,5:0.0} y {item.Y / PhysicsVolumes.Unit,4:0.0} z {item.Z / PhysicsVolumes.Unit,4:0.0}"));
                    }
                }
            }

            var lines = new string[seen.Count];
            Parallel.For(0, seen.Count, i =>
            {
                var random = new Random(i + 1);
                var moved = new List<int>();
                var gone = new List<int>();
                var steps = new List<int>();
                int forward = 0;
                for (int k = 0; k < tries; k++)
                {
                    PhysicsStageRun run = SlingshotPhysicsBot.Play(stages, stage, (g, _) => At(g, seen[i].Id, random), 1);
                    moved.AddRange(run.Moved);
                    gone.AddRange(run.Broken);
                    steps.AddRange(run.Steps);
                    forward += run.Forward.Sum();
                }

                lines[i] = $"{seen[i].What}: moved {moved.Average(),4:0.0} ({string.Join(" ", moved)}), gone {gone.Average(),4:0.0}, before the table {forward / (double)tries:0.0}, {steps.Average() * SlingshotPhysicsGame.Step - SlingshotPhysicsGame.FlightSeconds:0.0} s";
            });
            foreach (string line in lines)
            {
                Console.WriteLine(line);
            }
        }

        /// <summary>
        /// How firmly each table stands (<c>--knock</c>, the measure of the tests): how far its things stray in four seconds awake, then
        /// knocked along it and away from the viewer, and leaned by five degrees four ways, with the one that strays most.
        /// </summary>
        public static void Knock(IReadOnlyList<PhysicsStage> stages)
        {
            for (int s = 0; s < stages.Count; s++)
            {
                using var game = new SlingshotPhysicsGame(stages, s);
                var line = new List<string> { (game.Items.Count == stages[s].Placements.Count ? string.Empty : "LOST SOME; ") + "awake " + Worst(game) };
                game.DropWhenWoken(4f);
                line.Add("4 s " + Worst(game));
                game.Nudge(0.3f, 0f, 1.5f);
                line.Add("knocked along " + Worst(game));
                game.Nudge(0f, 0.3f, 1.5f);
                line.Add("then away " + Worst(game));
                foreach ((float x, float z) in new[] { (1f, 0f), (-1f, 0f), (0f, 1f), (0f, -1f) })
                {
                    using var leaned = new SlingshotPhysicsGame(stages, s);
                    leaned.Lean(5f, x, z);
                    line.Add($"leaned ({x}, {z}) " + Worst(leaned));
                }

                Console.WriteLine($"{s + 1}: {string.Join("; ", line)}; caught at a side: {PhysicsItems.Lifted(stages[s].Placements, stages[s].Boards).Count}");
            }
        }

        private static string Worst(SlingshotPhysicsGame game)
        {
            (float Far, PhysicsItem Item) worst = game.Items.Select(i => ((float)Math.Sqrt(Math.Pow(i.X - i.Placed.X, 2) + Math.Pow(i.Y - i.Placed.Y, 2) + Math.Pow(i.Z - i.Placed.Z, 2)), i)).MaxBy(w => w.Item1);
            return $"{worst.Far:0.000} ({worst.Item.Kind} {(worst.Item.Placed.X - PhysicsView.Mid) / PhysicsVolumes.Unit:0.0} {worst.Item.Placed.Y / PhysicsVolumes.Unit:0.0} {worst.Item.Placed.Z / PhysicsVolumes.Unit:0.0})";
        }

        private static (float U, float V) At(SlingshotPhysicsGame game, int id, Random random)
        {
            PhysicsItem item = game.Items.First(i => i.Id == id);
            (float left, float right, float bottom, float top) = SlingshotPhysicsBot.Bounds(item);
            float Shaken(float a, float b) => ((a + b) / 2f) + ((float)((random.NextDouble() * 2.0) - 1.0) * SlingshotPhysicsBot.Shake * (b - a));
            return (Shaken(left, right), Shaken(bottom, top));
        }

        private static double Share(List<int> of, Func<int, bool> what) => of.Count(what) * 100.0 / of.Count;

        private static T At<T>(List<T> sorted, double share) => sorted[Math.Min(sorted.Count - 1, (int)Math.Ceiling(sorted.Count * share) - 1)];
    }
}
