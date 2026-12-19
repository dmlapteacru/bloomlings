using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Services.Save;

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
    /// The grand chest's way once the terrace is done (the owner's Makeover_Finale.md of 2026-12-18, "progress protection"): its
    /// right saved with the last step and closed, opened (its rewards shown, Collect waiting), then completed once they are credited.
    /// </summary>
    public enum RooftopFinale
    {
        /// <summary>The terrace is not done: no chest yet.</summary>
        None,

        /// <summary>The last step bought: the chest's right and contents saved with it, the chest still closed.</summary>
        Closed,

        /// <summary>The chest opened: its rewards shown, Collect waiting (a restart comes back here with the same rewards).</summary>
        Opened,

        /// <summary>Its rewards credited (once, under the reward's key) and the event marked completed.</summary>
        Completed,
    }

    /// <summary>
    /// A chest's contents as saved with its right (the owner's "the right to the chest with its contents"): coins, booster charges,
    /// and avatars the player picks one of (none, or the grand chest's two).
    /// </summary>
    public sealed record RooftopChest(int Coins, BoosterGrant Boosters, IReadOnlyList<string> Avatars)
    {
        /// <summary>The contents as one line ("coins:500;extra_slot:2;shuffle:2;return:2;bloom_burst:2;avatars:avatar.a|avatar.b").</summary>
        public string Format() =>
            "coins:" + Coins + ";extra_slot:" + Boosters.ExtraSlot + ";shuffle:" + Boosters.Shuffle + ";return:" + Boosters.Return
            + ";bloom_burst:" + Boosters.BloomBurst + (Avatars.Count > 0 ? ";avatars:" + string.Join("|", Avatars) : string.Empty);

        /// <summary>The same contents: the coins, the charges and the avatars in order.</summary>
        public bool Equals(RooftopChest? other)
        {
            if (other is null || Coins != other.Coins || Boosters != other.Boosters || Avatars.Count != other.Avatars.Count)
            {
                return false;
            }

            for (int i = 0; i < Avatars.Count; i++)
            {
                if (Avatars[i] != other.Avatars[i])
                {
                    return false;
                }
            }

            return true;
        }

        public override int GetHashCode() => (Coins * 397) ^ Boosters.GetHashCode() ^ Avatars.Count;

        /// <summary>A line written by <see cref="Format"/> read back; null when it is not one.</summary>
        public static RooftopChest? Parse(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return null;
            }

            int coins = 0, extra = 0, shuffle = 0, back = 0, burst = 0;
            var avatars = new List<string>();
            foreach (string part in text!.Split(';'))
            {
                int colon = part.IndexOf(':');
                if (colon <= 0)
                {
                    return null;
                }

                string key = part.Substring(0, colon).Trim(), value = part.Substring(colon + 1).Trim();
                if (key == "avatars")
                {
                    foreach (string id in value.Split('|'))
                    {
                        if (id.Length > 0)
                        {
                            avatars.Add(id);
                        }
                    }

                    continue;
                }

                if (!int.TryParse(value, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out int n) || n < 0)
                {
                    return null;
                }

                switch (key)
                {
                    case "coins": coins = n; break;
                    case "extra_slot": extra = n; break;
                    case "shuffle": shuffle = n; break;
                    case "return": back = n; break;
                    case "bloom_burst": burst = n; break;
                    default: return null;
                }
            }

            return new RooftopChest(coins, new BoosterGrant(extra, shuffle, back, burst), avatars);
        }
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

        /// <summary>
        /// The grand chest's contents (the prototype's test data, as Heart Week's grand chest: 500 coins and two charges of each
        /// booster), and the two avatars to pick from.
        /// </summary>
        public static RooftopChest Grand { get; } = new RooftopChest(500, new BoosterGrant(2, 2, 2, 2), Avatars);

        /// <summary>The event's launch (Valentine's 2027), part of the grand chest's reward key.</summary>
        public const string EventId = "rooftop_romance_2027";

        /// <summary>The grand chest's reward, the product id of its ledger entry (<see cref="EventRewards"/>).</summary>
        public const string GrandReward = "event." + EventId + ".grand";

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
    /// hearts give ten more on a tap (the prototype's test, <see cref="TestHearts"/>). The last purchase also saves the grand chest's
    /// right with its contents in the same state (the owner's Makeover_Finale.md of 2026-12-18: "in one operation save the spend,
    /// the last step and the right to the chest with its contents"); the chest then opens, the player picks one of its two avatars
    /// (<see cref="RooftopPlan.Avatars"/>), and Collect credits it once under its key (<see cref="RewardKey"/>,
    /// <see cref="EventRewards"/>) and completes the event.
    /// </summary>
    public sealed class RooftopRomanceGame
    {
        /// <summary>The hearts to start with (enough for the first steps), and what the prototype's test tap adds.</summary>
        public const int StartHearts = 5, TestHearts = 10;

        public RooftopRomanceGame(int progress = 0, int hearts = StartHearts, int run = 1, RooftopFinale finale = RooftopFinale.None,
            RooftopChest? chest = null, string? avatar = null)
        {
            Progress = Math.Max(0, Math.Min(RooftopPlan.LastStep, progress));
            Hearts = Math.Max(0, hearts);
            Run = Math.Max(1, run);
            // A done terrace always holds its chest: closed when nothing says more (its right is never lost).
            Finale = !Finished ? RooftopFinale.None : finale == RooftopFinale.None ? RooftopFinale.Closed : finale;
            Chest = Finished ? chest ?? RooftopPlan.Grand : null;
            Avatar = Finale >= RooftopFinale.Opened && avatar != null && Chest != null && Contains(Chest.Avatars, avatar) ? avatar : null;
        }

        /// <summary>The last step bought (0: the empty terrace).</summary>
        public int Progress { get; private set; }

        public int Hearts { get; private set; }

        /// <summary>The terrace's builds in this playtest (1 first; the prototype's start over begins the next; the reward key stays the launch's).</summary>
        public int Run { get; private set; }

        /// <summary>The grand chest's way (none until the terrace is done).</summary>
        public RooftopFinale Finale { get; private set; }

        /// <summary>The grand chest's contents saved with its right (null until the terrace is done).</summary>
        public RooftopChest? Chest { get; private set; }

        /// <summary>The avatar the player picked from the open chest (one of its avatars), null until then.</summary>
        public string? Avatar { get; private set; }

        /// <summary>Whether every step is bought: the terrace is furnished (the heroes' date is the finale's video).</summary>
        public bool Finished => Progress >= RooftopPlan.LastStep;

        /// <summary>The step the button buys next (past the last once finished).</summary>
        public int Next => Progress + 1;

        /// <summary>The next step's price (0 once finished).</summary>
        public int Cost => Finished ? 0 : RooftopPlan.Price(Next);

        /// <summary>Whether the hearts in hand buy the next step.</summary>
        public bool CanBuy => !Finished && Hearts >= Cost;

        /// <summary>Whether the open chest waits for an avatar to be picked.</summary>
        public bool ChoosesAvatar => Finale == RooftopFinale.Opened && Chest != null && Chest.Avatars.Count > 0 && Avatar == null;

        /// <summary>Whether Collect can take the open chest: it is open and its avatar, if it has any, is picked.</summary>
        public bool CanCollect => Finale == RooftopFinale.Opened && !ChoosesAvatar;

        /// <summary>
        /// The grand chest's reward key: the event's launch and the reward (<see cref="RooftopPlan.GrandReward"/>) and the player (the
        /// owner's "a unique key of the player, the event's launch and the reward"), the ledger entry's id. The prototype's start over
        /// keeps it: a launch's grand chest pays once however often the terrace is rebuilt.
        /// </summary>
        public static string RewardKey(string playerId) => RooftopPlan.GrandReward + ":" + playerId;

        /// <summary>
        /// Buys the next step if the hearts allow it. The last step's purchase also gives the grand chest's right with its contents,
        /// closed, in the same state (saved in one write by the caller).
        /// </summary>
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
            if (Finished)
            {
                Finale = RooftopFinale.Closed;
                Chest = RooftopPlan.Grand;
            }

            return RooftopBuy.Bought;
        }

        /// <summary>Opens the closed chest (a tap on it); false when it is not closed.</summary>
        public bool Open()
        {
            if (Finale != RooftopFinale.Closed)
            {
                return false;
            }

            Finale = RooftopFinale.Opened;
            return true;
        }

        /// <summary>Picks the open chest's avatar <paramref name="avatarId"/> (one of its avatars; another pick replaces it until Collect).</summary>
        public bool ChooseAvatar(string avatarId)
        {
            if (Finale != RooftopFinale.Opened || Chest == null || !Contains(Chest.Avatars, avatarId))
            {
                return false;
            }

            Avatar = avatarId;
            return true;
        }

        /// <summary>Marks the event completed once its rewards are credited; false unless Collect can take the chest.</summary>
        public bool Complete()
        {
            if (!CanCollect)
            {
                return false;
            }

            Finale = RooftopFinale.Completed;
            return true;
        }

        /// <summary>
        /// Marks the event completed because its reward is found credited under its key (the save's ledger as it was loaded): a
        /// chest left closed or open on the terrace's record, whatever its pick, is done. False when no chest waits.
        /// </summary>
        public bool CompleteCredited()
        {
            if (Finale != RooftopFinale.Closed && Finale != RooftopFinale.Opened)
            {
                return false;
            }

            Finale = RooftopFinale.Completed;
            return true;
        }

        private static bool Contains(IReadOnlyList<string> ids, string id)
        {
            foreach (string each in ids)
            {
                if (each == id)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Adds hearts (a win's, or the prototype's test).</summary>
        public void AddHearts(int count)
        {
            if (count > 0)
            {
                Hearts += count;
            }
        }

        /// <summary>
        /// The prototype's start over: the empty terrace again in the event's next run, the hearts kept (at least the start's).
        /// Refused while the grand chest waits (its right is kept until it is collected).
        /// </summary>
        public bool Restart()
        {
            if (Finale == RooftopFinale.Closed || Finale == RooftopFinale.Opened)
            {
                return false;
            }

            Progress = 0;
            Run++;
            Finale = RooftopFinale.None;
            Chest = null;
            Avatar = null;
            Hearts = Math.Max(Hearts, StartHearts);
            return true;
        }

        /// <summary>
        /// The state as the playtest saves it ("progress=19", "hearts=3", "run=1", and once the terrace is done "finale=opened",
        /// "chest=coins:500;…" and once picked "avatar=avatar.…").
        /// </summary>
        public string[] Format()
        {
            var lines = new List<string>
            {
                "progress=" + Progress, "hearts=" + Hearts, "run=" + Run,
            };
            if (Finale != RooftopFinale.None)
            {
                lines.Add("finale=" + Finale.ToString().ToLowerInvariant());
            }

            if (Chest != null)
            {
                lines.Add("chest=" + Chest.Format());
            }

            if (Avatar != null)
            {
                lines.Add("avatar=" + Avatar);
            }

            return lines.ToArray();
        }

        /// <summary>A saved state read back (missing or broken lines give a fresh game's values; a done terrace keeps its chest).</summary>
        public static RooftopRomanceGame Parse(IReadOnlyList<string>? lines)
        {
            int progress = 0, hearts = StartHearts, run = 1;
            RooftopFinale finale = RooftopFinale.None;
            RooftopChest? chest = null;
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
                    switch (key)
                    {
                        case "avatar":
                            avatar = text;
                            continue;
                        case "chest":
                            chest = RooftopChest.Parse(text);
                            continue;
                        case "finale":
                            finale = text switch
                            {
                                "closed" => RooftopFinale.Closed,
                                "opened" => RooftopFinale.Opened,
                                "completed" => RooftopFinale.Completed,
                                _ => RooftopFinale.None,
                            };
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
                        case "run":
                            run = value;
                            break;
                    }
                }
            }

            return new RooftopRomanceGame(progress, hearts, run, finale, chest, avatar);
        }
    }
}
