using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.Profile;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>One chapter of the terrace: the step that closes it and opens its chest (its prizes are the page's, the kit's <c>RooftopRomanceLook.Prizes</c>).</summary>
    public sealed class RooftopChapter
    {
        public RooftopChapter(int last)
        {
            Last = last;
        }

        /// <summary>The step whose purchase closes the chapter and opens its chest.</summary>
        public int Last { get; }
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

        /// <summary>The chapters in order, each closing on its last step with its chest (the last the grand chest).</summary>
        public static IReadOnlyList<RooftopChapter> Chapters { get; } = new[]
        {
            new RooftopChapter(5), new RooftopChapter(10), new RooftopChapter(15), new RooftopChapter(LastStep),
        };

        /// <summary>
        /// The grand chest's avatars, one of which the player picks once the terrace is done (the owner's word of 2026-12-18: "the
        /// final chest gives avatars too, to choose: at the end the player picks one or the other avatar for 14 February"): the
        /// profile's Heart Princess (Bloom) and Heart King (Sprig).
        /// </summary>
        public static IReadOnlyList<string> Avatars { get; } = new[]
        {
            AvatarCatalog.Prefix + "bloom_heart_princess_motion", AvatarCatalog.Prefix + "sprig_heart_king_motion",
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

        /// <summary>The steps still to buy before chapter <paramref name="chapter"/>'s chest opens at <paramref name="progress"/> (0 once it has).</summary>
        public static int Left(int chapter, int progress) => Math.Max(0, Chapters[Math.Max(0, Math.Min(Chapters.Count - 1, chapter))].Last - progress);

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
    }

    /// <summary>
    /// Rooftop Romance's rules, engine-free: the terrace's progress (0, the empty terrace, to <see cref="RooftopPlan.LastStep"/>, the
    /// surprise; the owner's README: "keep an integer progress from 0 to 19") and the hearts in hand. One purchase buys the next step
    /// for its price (<see cref="RooftopPlan.Price"/>), every layer of that step appearing at once; nothing else changes the
    /// progress but starting over (the prototype's). A won level gives hearts (<see cref="MiniGameToken.Heart"/>), and the empty
    /// hearts give ten more on a tap (the prototype's test, <see cref="TestHearts"/>). Once the terrace is done the player picks
    /// one of the grand chest's two avatars (<see cref="RooftopPlan.Avatars"/>), once.
    /// </summary>
    public sealed class RooftopRomanceGame
    {
        /// <summary>The hearts to start with (enough for the first steps), and what the prototype's test tap adds.</summary>
        public const int StartHearts = 5, TestHearts = 10;

        public RooftopRomanceGame(int progress = 0, int hearts = StartHearts, string? avatar = null)
        {
            Progress = Math.Max(0, Math.Min(RooftopPlan.LastStep, progress));
            Hearts = Math.Max(0, hearts);
            Avatar = Finished && avatar != null && IsChoice(avatar) ? avatar : null;
        }

        /// <summary>The grand chest's avatar the player picked (one of <see cref="RooftopPlan.Avatars"/>), null until then.</summary>
        public string? Avatar { get; private set; }

        /// <summary>Whether the player has still to pick the grand chest's avatar: the terrace is done and none is picked.</summary>
        public bool ChoosesAvatar => Finished && Avatar == null;

        /// <summary>Picks the grand chest's avatar <paramref name="avatarId"/>: only once the terrace is done, only one of the two, only once.</summary>
        public bool ChooseAvatar(string avatarId)
        {
            if (!ChoosesAvatar || !IsChoice(avatarId))
            {
                return false;
            }

            Avatar = avatarId;
            return true;
        }

        private static bool IsChoice(string avatarId)
        {
            foreach (string id in RooftopPlan.Avatars)
            {
                if (id == avatarId)
                {
                    return true;
                }
            }

            return false;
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
            Avatar = null;
            Hearts = Math.Max(Hearts, StartHearts);
        }

        /// <summary>The state as the playtest saves it ("progress=7", "hearts=3", and once picked "avatar=avatar.…").</summary>
        public string[] Format() => Avatar == null
            ? new[] { "progress=" + Progress, "hearts=" + Hearts }
            : new[] { "progress=" + Progress, "hearts=" + Hearts, "avatar=" + Avatar };

        /// <summary>A saved state read back (missing or broken lines give a fresh game's values).</summary>
        public static RooftopRomanceGame Parse(IReadOnlyList<string>? lines)
        {
            int progress = 0, hearts = StartHearts;
            string? avatar = null;
            if (lines != null)
            {
                foreach (string line in lines)
                {
                    int eq = line.IndexOf('=');
                    if (eq <= 0)
                    {
                        continue;
                    }

                    string key = line.Substring(0, eq).Trim(), text = line.Substring(eq + 1).Trim();
                    if (key == "avatar")
                    {
                        avatar = text;
                        continue;
                    }

                    if (!int.TryParse(text, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out int value))
                    {
                        continue;
                    }

                    switch (key)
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

            return new RooftopRomanceGame(progress, hearts, avatar);
        }
    }
}
