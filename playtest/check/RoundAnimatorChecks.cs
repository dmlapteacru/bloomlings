using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Rounds;

namespace Bloomlings.Playtest.Check
{
    /// <summary>
    /// The round level screen's clock and animator (spec 006 T031, SC-007): every round level's saved solution from
    /// <c>content/game/rounds/proofs/</c> is played through <see cref="RoundPlay"/> frame by frame, as the level screen plays
    /// it, at ×1, at ×2 (the speed-up and Auto) and with uneven frame lengths; each run must win with the same final rules
    /// state as the reference's patient replay (<see cref="RoundReplay"/>), commit each command at its recorded model time,
    /// end with the animator showing the rules' state (no walker left, every cleared cube cleared), and its recorded
    /// commands must replay to the same state.
    /// </summary>
    internal static class RoundAnimatorChecks
    {
        public static IEnumerable<string> Run(string root, out int levels)
        {
            var failures = new List<string>();
            levels = 0;
            string folder = Path.Combine(root, "content/game/rounds");
            string proofs = Path.Combine(folder, "proofs");
            if (!Directory.Exists(proofs))
            {
                failures.Add("no round proofs in " + proofs);
                return failures;
            }

            string[] files = Directory.GetFiles(proofs, "L*.json");
            Array.Sort(files, StringComparer.Ordinal);
            foreach (string file in files)
            {
                string name = Path.GetFileName(file);
                RoundProof proof = RoundJson.ReadProof(File.ReadAllText(file));
                RoundLevel level = RoundJson.ReadLevel(File.ReadAllText(Path.Combine(folder, "levels", name)));
                levels++;
                string reference = Reference(level, proof);
                foreach ((string label, Func<int, double> frame, int speed) in new (string, Func<int, double>, int)[]
                {
                    ("x1 at 60 fps", _ => 1.0 / 60.0, 1),
                    ("x2 at 60 fps", _ => 1.0 / 60.0, 2),
                    ("x2 at uneven frames", k => (k % 7 == 0 ? 0.1 : 0.004 + ((k * 37 % 23) / 1000.0)), 2),
                })
                {
                    string? failure = Animated(level, proof, reference, frame, speed);
                    if (failure != null)
                    {
                        failures.Add(name + " " + label + ": " + failure);
                    }
                }
            }

            return failures;
        }

        /// <summary>
        /// The guided spotlights on the round levels (spec 006 FR-061, T030), as a new player meets them going from L1 up,
        /// each level played by its saved solution (patient frames at ×1): Level 1's entry and forced first tap on a top pod
        /// whose cubes are in reach, each booster's demo at its unlock level (Extra Slot L3, Shuffle L4, Bloom Burst L9 at the
        /// start; Return once a pod waits in a place with no walker on the way, from L6), and the blocked-entry spotlight on
        /// the first level that starts with a top pod's material out of reach. Prints where each step shows.
        /// </summary>
        public static IEnumerable<string> GuideScan(string root, out string summary)
        {
            var failures = new List<string>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            var shown = new List<string>();
            string folder = Path.Combine(root, "content/game/rounds");
            var unlockAt = new Dictionary<BoosterKind, int> { [BoosterKind.ExtraSlot] = 3, [BoosterKind.Shuffle] = 4, [BoosterKind.Return] = 6, [BoosterKind.BloomBurst] = 9 };
            for (int n = 1; File.Exists(Path.Combine(folder, "levels", $"L{n:0000}.json")); n++)
            {
                RoundLevel level = RoundJson.ReadLevel(File.ReadAllText(Path.Combine(folder, "levels", $"L{n:0000}.json")));
                RoundProof proof = RoundJson.ReadProof(File.ReadAllText(Path.Combine(folder, "proofs", $"L{n:0000}.json")));
                int number = n;
                Func<BoosterKind, bool> unlocked = kind => number >= unlockAt[kind];
                var play = new RoundPlay(level);
                IReadOnlyList<GuideStep> start = GuideTour.AtStart(n, seen.Contains, unlocked, play.Timeline);
                foreach (GuideStep step in start)
                {
                    shown.Add($"L{n} {step.Kind}{(step.Booster.HasValue ? " " + step.Booster.Value : string.Empty)}");
                    seen.Add(step.DemoId);
                }

                if (n == 1)
                {
                    int pod = GuideTour.FirstTapPod(play.Timeline);
                    if (start.Count < 2 || start[0].Kind != GuideKind.Entry || start[1].Kind != GuideKind.FirstTap || pod < 0)
                    {
                        failures.Add("Level 1 does not open on the entry and the forced first tap");
                    }
                }

                foreach (RoundCommand c in proof.Solution.Commands)
                {
                    for (int k = 0; k < 100_000 && play.Timeline.Pending; k++)
                    {
                        play.Advance(1.0 / 60.0, 1);
                        IReadOnlyList<GuideStep> later = GuideTour.WhenSettled(seen.Contains, unlocked, play.Timeline);
                        if (later.Count > 0)
                        {
                            shown.Add($"L{n} {later[0].Booster} (after {play.Inputs.Count} taps)");
                            seen.Add(later[0].DemoId);
                        }
                    }

                    play.Apply(c.Type == RoundCommandType.Tap ? RoundInput.Tap(c.Index, 0) : c.Type == RoundCommandType.Channel ? RoundInput.Channel(c.Index, 0) : RoundInput.Bridge(c.Index, 0));
                }
            }

            foreach ((BoosterKind kind, int at) in unlockAt)
            {
                string first = shown.FirstOrDefault(s => s.Contains(" " + kind, StringComparison.Ordinal)) ?? string.Empty;
                if (kind != BoosterKind.Return && !first.StartsWith($"L{at} Booster", StringComparison.Ordinal))
                {
                    failures.Add($"{kind}'s demo does not open at L{at} ({(first.Length == 0 ? "never" : first)})");
                }
                else if (kind == BoosterKind.Return && first.Length == 0)
                {
                    failures.Add("Return's demo never finds a pod to send back on L6–L20");
                }
            }

            if (!shown.Any(s => s.Contains(" Blocked", StringComparison.Ordinal)))
            {
                failures.Add("no round level shows the blocked-entry spotlight");
            }

            summary = string.Join("; ", shown);
            return failures;
        }

        /// <summary>
        /// Bloom's closed bud (17 §8, spec 006 FR-072) on a dev level until a wave with buds is published: a picture whose middle
        /// lies under a bud counting 20 cubes of any material, solved by the patient search and played frame by frame at ×1, ×2
        /// and with uneven frames as the level screen plays it. The counter shows the rules' count while closed, the bud opens at
        /// its event and its opening plays to its end before the board settles, every run wins on the rules' state, and an
        /// attempt restored in the middle of the opening draws the bud open at once.
        /// </summary>
        public static IEnumerable<string> Buds(out string summary)
        {
            var failures = new List<string>();
            string[] rowsTop =
            {
                "#############",
                "#...........#",
                "#.AAAAAAAAA.#",
                "#.AGGGGGGGA.#",
                "#.AGGGGGGGA.#",
                "#.AGGGGGGGA.#",
                "#.AAAAAAAAA.#",
                "#.BBBBBBBBB.#",
                "#.CCCCCCCCC.#",
                "#...........#",
                "######.######",
            };
            int w = rowsTop[0].Length, h = rowsTop.Length;
            var cells = new List<int>();
            for (int y = 3; y <= 5; y++)
            {
                for (int x = 3; x <= 9; x++)
                {
                    cells.Add(((h - 1 - y) * w) + x);
                }
            }

            cells.Sort();
            var level = new RoundLevel(251, w, h, rowsTop.Reverse().ToArray(), new[] { new RoundPod('C', 9), new RoundPod('A', 24), new RoundPod('B', 9), new RoundPod('G', 21) },
                new IReadOnlyList<int>[] { new[] { 0, 1 }, new[] { 2 }, new[] { 3 } }, new[] { 6 }, buds: new[] { new RoundBud(cells, 20) });
            RoundSolveResult solved = new RoundSolver().Route(level);
            if (solved.Win != true || solved.Route == null)
            {
                failures.Add("the bud's dev level has no winning route");
                summary = "no route";
                return failures;
            }

            var reference = new RoundTimeline(level);
            foreach (RoundAction action in solved.Route)
            {
                reference.Commit(action);
                reference.AdvanceUntilIdle();
            }

            string signature = RoundEvents.Signature(reference);
            int restored = 0;
            foreach ((string label, Func<int, double> frame, int speed) in new (string, Func<int, double>, int)[]
            {
                ("x1 at 60 fps", _ => 1.0 / 60.0, 1),
                ("x2 at 60 fps", _ => 1.0 / 60.0, 2),
                ("x2 at uneven frames", k => (k % 7 == 0 ? 0.1 : 0.004 + ((k * 37 % 23) / 1000.0)), 2),
            })
            {
                var play = new RoundPlay(level);
                RoundAnimator a = play.Animator;
                int k = 0;
                long opened = -1;
                string? failure = null;
                void Frame()
                {
                    foreach (RoundEvent e in play.Advance(frame(k++), speed))
                    {
                        if (e.Type == RoundEventType.BudOpen && opened < 0)
                        {
                            opened = a.Now;
                        }
                    }

                    RoundState st = play.Timeline.State;
                    if (failure == null && st.BudClosed![0] && a.BudLeft(0) < st.BudLeft(0))
                    {
                        failure = "the counter shows " + a.BudLeft(0) + ", fewer than the rules' " + st.BudLeft(0);
                    }

                    if (failure == null && opened >= 0 && a.Now - opened < RoundAnimator.BudOpenUs && !(a.Busy && a.BudShown(0)))
                    {
                        failure = "the opening stopped before its end";
                    }

                    // An attempt restored half way through the opening: the rules hold it open, so it is drawn open.
                    if (failure == null && opened >= 0 && a.Now - opened > RoundAnimator.BudOpenUs / 2 && a.Now - opened < RoundAnimator.BudOpenUs && restored < 3 && k % 5 == 0)
                    {
                        var copy = new RoundAnimator(level);
                        copy.Reset(play.Timeline, a.Now);
                        restored++;
                        if (copy.BudShown(0) || !copy.ShowsRulesState(play.Timeline, out string _))
                        {
                            failure = "a restore during the opening does not draw the bud open";
                        }
                    }
                }

                foreach (RoundAction action in solved.Route)
                {
                    while (play.Timeline.Pending && k < 2_000_000)
                    {
                        Frame();
                    }

                    if (!play.Commit(action).Accepted)
                    {
                        failure ??= action + " refused";
                        break;
                    }

                    if (!a.ShowsRulesState(play.Timeline, out string after))
                    {
                        failure ??= "after " + action + ": " + after;
                    }
                }

                while ((play.Timeline.Pending || a.Busy) && k < 2_000_000)
                {
                    Frame();
                }

                if (failure == null && play.Status != RoundStatus.Won)
                {
                    failure = "ended " + play.Status;
                }

                if (failure == null && opened < 0)
                {
                    failure = "the bud never opened";
                }

                if (failure == null && RoundEvents.Signature(play.Timeline) != signature)
                {
                    failure = "the final state differs from the patient replay";
                }

                if (failure == null && (!a.ShowsRulesState(play.Timeline, out string difference) || a.BudShown(0) || !play.Settled))
                {
                    failure = "the animator does not show the rules' state at the end";
                }

                if (failure != null)
                {
                    failures.Add("bud dev level " + label + ": " + failure);
                }
            }

            summary = $"the bud's dev level ({solved.Route.Count} taps) played at x1, x2 and uneven frames, {restored} restores during the opening";
            return failures;
        }

        /// <summary>The reference: the saved solution's patient replay, its final signature.</summary>
        private static string Reference(RoundLevel level, RoundProof proof)
        {
            var replay = new RoundReplay(new RoundTimeline(level));
            foreach (RoundCommand c in proof.Solution.Commands)
            {
                replay.Execute(Input(c), patient: true);
            }

            replay.Finish();
            return RoundEvents.Signature(replay.Timeline);
        }

        private static RoundInput Input(RoundCommand c) => c.Type == RoundCommandType.Tap ? RoundInput.Tap(c.Index, c.AtUs) : c.Type == RoundCommandType.Channel ? RoundInput.Channel(c.Index, c.AtUs) : RoundInput.Bridge(c.Index, c.AtUs);

        /// <summary>One frame-by-frame run of the solution, as the level screen plays it; null when it holds.</summary>
        private static string? Animated(RoundLevel level, RoundProof proof, string reference, Func<int, double> frame, int speed)
        {
            var play = new RoundPlay(level);
            int k = 0;
            void Frame() => play.Advance(frame(k++), speed);
            const int guard = 2_000_000;
            foreach (RoundCommand c in proof.Solution.Commands)
            {
                // The patient player: each command once the work before it has settled.
                while (play.Timeline.Pending && k < guard)
                {
                    Frame();
                }

                if (play.Timeline.Now != c.AtUs)
                {
                    return "command " + c + " came at model time " + play.Timeline.Now + " µs";
                }

                RoundCommitResult result = play.Apply(Input(c));
                if (!result.Accepted)
                {
                    return "command " + c + " refused: " + result.Reason;
                }

                if (!play.Animator.ShowsRulesState(play.Timeline, out string after))
                {
                    return "after " + c + ": " + after;
                }
            }

            while ((play.Timeline.Pending || play.Animator.Busy) && k < guard)
            {
                Frame();
            }

            if (play.Status != RoundStatus.Won)
            {
                return "ended " + play.Status;
            }

            if (RoundEvents.Signature(play.Timeline) != reference)
            {
                return "the final state differs from the reference replay";
            }

            if (!play.Animator.ShowsRulesState(play.Timeline, out string difference))
            {
                return "the animator does not show the rules' state: " + difference;
            }

            if (play.Animator.Walkers.Count != 0 || !play.Settled || !play.Auto)
            {
                return "not settled at the end (walkers " + play.Animator.Walkers.Count + ", Auto " + play.Auto + ")";
            }

            if (play.LatchesOpened != level.Latches.Count)
            {
                // The achievements count a past win's latches as opened (RoundLevelFacts).
                return "won with " + play.LatchesOpened + " of " + level.Latches.Count + " latches opened";
            }

            for (int cell = 0; cell < level.CellCount; cell++)
            {
                if (level.Prepare().Board[cell] >= 0 && play.Animator.ClearedAt(cell) < 0)
                {
                    return "cube " + cell + " never showed its clear";
                }
            }

            // The recorded commands (model times) replay to the same state.
            var again = new RoundReplay(new RoundTimeline(level));
            foreach (RoundInput input in play.Inputs)
            {
                if (!again.Execute(input).Accepted)
                {
                    return "the recorded " + input + " is refused on replay";
                }
            }

            again.Finish();
            return RoundEvents.Signature(again.Timeline) == reference ? null : "the recorded commands replay to another state";
        }
    }
}
