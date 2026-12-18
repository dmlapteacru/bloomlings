using System;
using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>One chapter of the terrace: the step that closes it and its chest's reward (as the checkpoints' bar shows it).</summary>
    public sealed class RooftopChapter
    {
        public RooftopChapter(int last, SlingshotStage reward)
        {
            Last = last;
            Reward = reward;
        }

        /// <summary>The step whose purchase closes the chapter and opens its chest.</summary>
        public int Last { get; }

        public SlingshotStage Reward { get; }
    }

    /// <summary>What a tap on the purchase button did.</summary>
    public enum RooftopBuy
    {
        /// <summary>The next step was bought: its hearts spent, the progress one on.</summary>
        Bought,

        /// <summary>Too few hearts: nothing changed.</summary>
        Short,

        /// <summary>The terrace is done: nothing to buy.</summary>
        Done,
    }

    /// <summary>
    /// Rooftop Romance's plan (the owner's Rooftop_Romance_Full.zip of 2026-12-18, a terrace for 14 February in 20 steps; the plan's
    /// Bloom Makeover, catalogue game 23: the hearts won in the main game spent on the next improvement, several improvements a
    /// chapter, a chest at each chapter's end). The owner's steps set neither prices nor rewards (his README: "the steps set no cost
    /// and no amount of rewards"), so both are the prototype's test data until he sets them (the base plan's example has prices
    /// 2–10 over 16 steps and a chest every four): prices of 1 to 5 hearts growing along the steps, four chapters closing at
    /// steps 5, 10, 15 and 19, the last chest the grand prize.
    /// </summary>
    public static class RooftopPlan
    {
        /// <summary>The last step, the surprise (the owner's 0–19; step 0 is the empty terrace, owned from the start).</summary>
        public const int LastStep = 19;

        private static readonly int[] s_prices = { 0, 1, 1, 2, 2, 2, 2, 3, 3, 3, 3, 3, 4, 4, 4, 4, 4, 5, 5, 5 };

        /// <summary>The chapters in order, each closing on its last step with its chest (the prototype's rewards, shown, not credited).</summary>
        public static IReadOnlyList<RooftopChapter> Chapters { get; } = new[]
        {
            new RooftopChapter(5, Reward(SlingshotRewardKind.Booster, 1, "shuffle")),
            new RooftopChapter(10, Reward(SlingshotRewardKind.Coins, 100)),
            new RooftopChapter(15, Reward(SlingshotRewardKind.Booster, 1, "extra_slot")),
            new RooftopChapter(LastStep, Reward(SlingshotRewardKind.Chest, 300)),
        };

        /// <summary>The hearts step <paramref name="step"/> (1–19) costs; 0 outside them.</summary>
        public static int Price(int step) => step >= 1 && step <= LastStep ? s_prices[step] : 0;

        /// <summary>The hearts every step together costs.</summary>
        public static int Total
        {
            get
            {
                int sum = 0;
                for (int i = 1; i <= LastStep; i++)
                {
                    sum += s_prices[i];
                }

                return sum;
            }
        }

        /// <summary>The chapter (0-based) that step <paramref name="step"/> (1–19) belongs to.</summary>
        public static int ChapterOf(int step)
        {
            for (int i = 0; i < Chapters.Count; i++)
            {
                if (step <= Chapters[i].Last)
                {
                    return i;
                }
            }

            return Chapters.Count - 1;
        }

        /// <summary>Whether buying step <paramref name="step"/> closes a chapter (opens its chest).</summary>
        public static bool Closes(int step)
        {
            foreach (RooftopChapter c in Chapters)
            {
                if (c.Last == step)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The chapters done once the terrace is at <paramref name="progress"/>.</summary>
        public static int ChaptersDone(int progress)
        {
            int n = 0;
            foreach (RooftopChapter c in Chapters)
            {
                if (progress >= c.Last)
                {
                    n++;
                }
            }

            return n;
        }

        /// <summary>
        /// How far along the checkpoints' bar the terrace is at <paramref name="progress"/>: the chapters done plus the share of the
        /// next one's steps bought (2.4: two chests open, two of the third chapter's five steps bought).
        /// </summary>
        public static float Along(int progress)
        {
            int done = ChaptersDone(progress);
            if (done >= Chapters.Count)
            {
                return Chapters.Count;
            }

            int start = done == 0 ? 0 : Chapters[done - 1].Last;
            int length = Chapters[done].Last - start;
            return done + ((progress - start) / (float)Math.Max(1, length));
        }

        /// <summary>The chests' rewards in order, for the checkpoints' bar.</summary>
        public static IReadOnlyList<SlingshotStage> Rewards()
        {
            var rewards = new SlingshotStage[Chapters.Count];
            for (int i = 0; i < rewards.Length; i++)
            {
                rewards[i] = Chapters[i].Reward;
            }

            return rewards;
        }

        private static SlingshotStage Reward(SlingshotRewardKind kind, int amount, string? booster = null) =>
            new SlingshotStage(Array.Empty<string>(), Array.Empty<string>(), kind, amount, booster);
    }

    /// <summary>
    /// Rooftop Romance's rules, engine-free: the terrace's progress (0, the empty terrace, to <see cref="RooftopPlan.LastStep"/>, the
    /// surprise; the owner's README: "keep an integer progress from 0 to 19") and the hearts in hand. One purchase buys the next step
    /// for its price (<see cref="RooftopPlan.Price"/>), every layer of that step appearing at once; nothing else changes the
    /// progress but starting over (the prototype's). A won level gives hearts (<see cref="MiniGameToken.Heart"/>), and the empty
    /// hearts give ten more on a tap (the prototype's test, <see cref="TestHearts"/>).
    /// </summary>
    public sealed class RooftopRomanceGame
    {
        /// <summary>The hearts to start with (enough for the first steps), and what the prototype's test tap adds.</summary>
        public const int StartHearts = 5, TestHearts = 10;

        public RooftopRomanceGame(int progress = 0, int hearts = StartHearts)
        {
            Progress = Math.Max(0, Math.Min(RooftopPlan.LastStep, progress));
            Hearts = Math.Max(0, hearts);
        }

        /// <summary>The last step bought (0: the empty terrace).</summary>
        public int Progress { get; private set; }

        public int Hearts { get; private set; }

        /// <summary>Whether every step is bought: the terrace is furnished (the heroes' date is a later stage).</summary>
        public bool Finished => Progress >= RooftopPlan.LastStep;

        /// <summary>The step the button buys next (past the last once finished).</summary>
        public int Next => Progress + 1;

        /// <summary>The next step's price (0 once finished).</summary>
        public int Cost => Finished ? 0 : RooftopPlan.Price(Next);

        /// <summary>Whether the hearts in hand buy the next step.</summary>
        public bool CanBuy => !Finished && Hearts >= Cost;

        /// <summary>Buys the next step if the hearts allow it.</summary>
        public RooftopBuy Buy()
        {
            if (Finished)
            {
                return RooftopBuy.Done;
            }

            int cost = Cost;
            if (Hearts < cost)
            {
                return RooftopBuy.Short;
            }

            Hearts -= cost;
            Progress++;
            return RooftopBuy.Bought;
        }

        /// <summary>Adds hearts (a win's, or the prototype's test).</summary>
        public void AddHearts(int count)
        {
            if (count > 0)
            {
                Hearts += count;
            }
        }

        /// <summary>The prototype's start over: the empty terrace again, the hearts kept (at least the start's).</summary>
        public void Restart()
        {
            Progress = 0;
            Hearts = Math.Max(Hearts, StartHearts);
        }

        /// <summary>The state as the playtest saves it ("progress=7", "hearts=3").</summary>
        public string[] Format() => new[] { "progress=" + Progress, "hearts=" + Hearts };

        /// <summary>A saved state read back (missing or broken lines give a fresh game's values).</summary>
        public static RooftopRomanceGame Parse(IReadOnlyList<string>? lines)
        {
            int progress = 0, hearts = StartHearts;
            if (lines != null)
            {
                foreach (string line in lines)
                {
                    int eq = line.IndexOf('=');
                    if (eq <= 0 || !int.TryParse(line.Substring(eq + 1).Trim(), System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out int value))
                    {
                        continue;
                    }

                    switch (line.Substring(0, eq).Trim())
                    {
                        case "progress":
                            progress = value;
                            break;
                        case "hearts":
                            hearts = value;
                            break;
                    }
                }
            }

            return new RooftopRomanceGame(progress, hearts);
        }
    }
}
