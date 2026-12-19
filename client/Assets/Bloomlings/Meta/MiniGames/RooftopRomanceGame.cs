using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Services.Save;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>One chapter of the terrace: the count of pieces built that closes it and opens its chest (its prizes are the page's, the kit's <c>RooftopRomanceLook.Prizes</c>).</summary>
    public sealed class RooftopChapter
    {
        public RooftopChapter(int last)
        {
            Last = last;
        }

        /// <summary>The count of pieces built whose last purchase closes the chapter and opens its chest.</summary>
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

        /// <summary>That piece cannot be built yet (what it stands on is not built) or is built already: nothing changed.</summary>
        Locked,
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
    /// Bloom Makeover, catalogue game 23: the hearts won in the main game spent on improvements, several a chapter, a chest at each
    /// chapter's end). Since the owner's word of 2026-12-19 ("the player chooses what to build: several hands at once; some things
    /// depend on others, everything on the table on the table, the table on the rug, but a rug here and a rug there at once, the
    /// arch together with the cake cart") each of his steps 1–19 is a piece the player builds when what it stands on is built
    /// (<see cref="Requires"/>), in any order the dependencies allow; the surprise last, once everything else is. His steps set
    /// neither prices nor rewards (his README: "the steps set no cost and no amount of rewards"), so both are the prototype's test
    /// data until he sets them: each piece its price of 1 to 5 hearts, four chapters closing at the 5th, 10th, 15th and 19th piece
    /// built, the last chest the grand prize.
    /// </summary>
    public static class RooftopPlan
    {
        /// <summary>The last step, the surprise (the owner's 0–19; step 0 is the empty terrace, owned from the start).</summary>
        public const int LastStep = 19;

        private static readonly int[] s_prices = { 0, 1, 1, 2, 2, 2, 2, 3, 3, 3, 3, 3, 4, 4, 4, 4, 4, 5, 5, 5 };

        // What each piece stands on (the owner's steps: 1 lanterns, 2 the piano's rug, 3 the piano, 4 its stool, 5 the rose arch,
        // 6 the little trees, 7 the big rug, 8 the chairs, 9 the table, 10 the linen, 11 the desserts, 12 the glasses, 13 the
        // bouquet, 14 the cake cart, 15 the balloons and gifts, 16 the petals, 17 the evening lights, 18 the candles, 19 the
        // surprise): the lanterns, both rugs, the arch and the cart from the start; the piano on its rug and its stool by it; the
        // trees and the petals by the arch; the chairs, the table and the balloons on the big rug; the linen on the table and
        // everything on the table on the linen; the evening lights with the lanterns; the surprise once all the rest is built.
        private static readonly int[][] s_requires =
        {
            new int[0], new int[0], new int[0], new[] { 2 }, new[] { 3 }, new int[0], new[] { 5 }, new int[0], new[] { 7 }, new[] { 7 },
            new[] { 9 }, new[] { 10 }, new[] { 10 }, new[] { 10 }, new int[0], new[] { 7 }, new[] { 5 }, new[] { 1 }, new[] { 10 },
            new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18 },
        };

        /// <summary>The pieces piece <paramref name="step"/> (1–19) needs built first (none for one built from the start).</summary>
        public static IReadOnlyList<int> Requires(int step) => step >= 1 && step <= LastStep ? s_requires[step] : new int[0];

        /// <summary>Piece <paramref name="step"/>'s bit in a set of built pieces.</summary>
        public static int Bit(int step) => 1 << step;

        /// <summary>The set of the pieces 1 to <paramref name="count"/>, the owner's own order (each one's needs come before it).</summary>
        public static int FirstPieces(int count)
        {
            int set = 0;
            for (int i = 1; i <= Math.Min(LastStep, count); i++)
            {
                set |= Bit(i);
            }

            return set;
        }

        /// <summary>Whether piece <paramref name="step"/> can be built on <paramref name="built"/>: not built yet, everything it needs built.</summary>
        public static bool CanBuild(int built, int step)
        {
            if (step < 1 || step > LastStep || (built & Bit(step)) != 0)
            {
                return false;
            }

            foreach (int need in s_requires[step])
            {
                if ((built & Bit(need)) == 0)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>The pieces of <paramref name="steps"/> that stand on each other (the rest dropped, so a set read back is always buildable in some order).</summary>
        public static int Closure(IEnumerable<int> steps)
        {
            var wanted = new HashSet<int>(steps);
            int built = 0;
            bool grew = true;
            while (grew)
            {
                grew = false;
                foreach (int step in wanted)
                {
                    if (CanBuild(built, step))
                    {
                        built |= Bit(step);
                        grew = true;
                    }
                }
            }

            return built;
        }

        /// <summary>The count of pieces in <paramref name="built"/>.</summary>
        public static int Count(int built)
        {
            int n = 0;
            for (int i = 1; i <= LastStep; i++)
            {
                if ((built & Bit(i)) != 0)
                {
                    n++;
                }
            }

            return n;
        }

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

        /// <summary>The hearts piece <paramref name="step"/> (1–19) costs; 0 outside them.</summary>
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

        /// <summary>The chapter (0-based) that the <paramref name="step"/>-th piece built (1–19) belongs to.</summary>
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

        /// <summary>Whether the <paramref name="step"/>-th piece built closes a chapter (opens its chest).</summary>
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
    /// Rooftop Romance's rules, engine-free: the pieces built (a set of the owner's steps 1–19; his README's integer progress gave
    /// way to the player's choice on 2026-12-19, <see cref="RooftopPlan.Requires"/>) and the hearts in hand. One purchase builds a
    /// piece the player picks among those whose needs are built, for its price (<see cref="RooftopPlan.Price"/>), every layer of
    /// that piece appearing at once; nothing else changes what is built but starting over (the prototype's). A won level gives hearts (<see cref="MiniGameToken.Heart"/>), and the empty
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

        /// <summary>A terrace with its first <paramref name="progress"/> pieces built in the owner's order (the playtest's jumps, the tests).</summary>
        public RooftopRomanceGame(int progress = 0, int hearts = StartHearts, int run = 1, RooftopFinale finale = RooftopFinale.None,
            RooftopChest? chest = null, string? avatar = null)
            : this(RooftopPlan.FirstPieces(progress), hearts, run, finale, chest, avatar, 0)
        {
        }

        private RooftopRomanceGame(int built, int hearts, int run, RooftopFinale finale, RooftopChest? chest, string? avatar, int _)
        {
            Built = built & RooftopPlan.FirstPieces(RooftopPlan.LastStep);
            Hearts = Math.Max(0, hearts);
            Run = Math.Max(1, run);
            // A done terrace always holds its chest: closed when nothing says more (its right is never lost).
            Finale = !Finished ? RooftopFinale.None : finale == RooftopFinale.None ? RooftopFinale.Closed : finale;
            Chest = Finished ? chest ?? RooftopPlan.Grand : null;
            Avatar = Finale >= RooftopFinale.Opened && avatar != null && Chest != null && Contains(Chest.Avatars, avatar) ? avatar : null;
        }

        /// <summary>A terrace with the pieces <paramref name="steps"/> built (those whose needs are among them; the rest dropped).</summary>
        public static RooftopRomanceGame FromBuilt(IEnumerable<int> steps, int hearts = StartHearts, int run = 1,
            RooftopFinale finale = RooftopFinale.None, RooftopChest? chest = null, string? avatar = null) =>
            new RooftopRomanceGame(RooftopPlan.Closure(steps), hearts, run, finale, chest, avatar, 0);

        /// <summary>The pieces built, a set of bits (<see cref="RooftopPlan.Bit"/>).</summary>
        public int Built { get; private set; }

        /// <summary>How many pieces are built (0: the empty terrace, 19: done): the bar's progress.</summary>
        public int Progress => RooftopPlan.Count(Built);

        /// <summary>Whether piece <paramref name="step"/> is built.</summary>
        public bool IsBuilt(int step) => step >= 1 && step <= RooftopPlan.LastStep && (Built & RooftopPlan.Bit(step)) != 0;

        /// <summary>Whether piece <paramref name="step"/> can be built now: not built yet and everything it needs built.</summary>
        public bool CanBuild(int step) => RooftopPlan.CanBuild(Built, step);

        /// <summary>The pieces that can be built now, in the owner's order: one hand each on the page.</summary>
        public IReadOnlyList<int> Available
        {
            get
            {
                var list = new List<int>();
                for (int step = 1; step <= RooftopPlan.LastStep; step++)
                {
                    if (CanBuild(step))
                    {
                        list.Add(step);
                    }
                }

                return list;
            }
        }

        public int Hearts { get; private set; }

        /// <summary>The terrace's builds in this playtest (1 first; the prototype's start over begins the next; the reward key stays the launch's).</summary>
        public int Run { get; private set; }

        /// <summary>The grand chest's way (none until the terrace is done).</summary>
        public RooftopFinale Finale { get; private set; }

        /// <summary>The grand chest's contents saved with its right (null until the terrace is done).</summary>
        public RooftopChest? Chest { get; private set; }

        /// <summary>The avatar the player picked from the open chest (one of its avatars), null until then.</summary>
        public string? Avatar { get; private set; }

        /// <summary>Whether every piece is built: the terrace is furnished (the heroes' date is the finale's video).</summary>
        public bool Finished => Progress >= RooftopPlan.LastStep;

        /// <summary>The first piece that can be built now in the owner's order (past the last once finished).</summary>
        public int Next
        {
            get
            {
                for (int step = 1; step <= RooftopPlan.LastStep; step++)
                {
                    if (CanBuild(step))
                    {
                        return step;
                    }
                }

                return RooftopPlan.LastStep + 1;
            }
        }

        /// <summary>That first piece's price (0 once finished).</summary>
        public int Cost => Finished ? 0 : RooftopPlan.Price(Next);

        /// <summary>Whether the hearts in hand build piece <paramref name="step"/> now.</summary>
        public bool CanAfford(int step) => CanBuild(step) && Hearts >= RooftopPlan.Price(step);

        /// <summary>Whether the hearts in hand build any piece that can be built now.</summary>
        public bool CanBuy
        {
            get
            {
                foreach (int step in Available)
                {
                    if (Hearts >= RooftopPlan.Price(step))
                    {
                        return true;
                    }
                }

                return false;
            }
        }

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

        /// <summary>Builds the first piece that can be built now (<see cref="Next"/>).</summary>
        public RooftopBuy Buy() => Buy(Next);

        /// <summary>
        /// Builds piece <paramref name="step"/> if it can be built now and the hearts allow it. The last piece's purchase also gives the
        /// grand chest's right with its contents, closed, in the same state (saved in one write by the caller).
        /// </summary>
        public RooftopBuy Buy(int step)
        {
            if (Finished)
            {
                return RooftopBuy.Done;
            }

            if (!CanBuild(step))
            {
                return RooftopBuy.Locked;
            }

            int cost = RooftopPlan.Price(step);
            if (Hearts < cost)
            {
                return RooftopBuy.Short;
            }

            Hearts -= cost;
            Built |= RooftopPlan.Bit(step);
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

            Built = 0;
            Run++;
            Finale = RooftopFinale.None;
            Chest = null;
            Avatar = null;
            Hearts = Math.Max(Hearts, StartHearts);
            return true;
        }

        /// <summary>
        /// The state as the playtest saves it ("progress=7" the count built, "built=1,2,5,…" the pieces, "hearts=3", "run=1", and
        /// once the terrace is done "finale=opened", "chest=coins:500;…" and once picked "avatar=avatar.…").
        /// </summary>
        public string[] Format()
        {
            var pieces = new List<string>();
            for (int step = 1; step <= RooftopPlan.LastStep; step++)
            {
                if (IsBuilt(step))
                {
                    pieces.Add(step.ToString(System.Globalization.CultureInfo.InvariantCulture));
                }
            }

            var lines = new List<string>
            {
                "progress=" + Progress, "built=" + string.Join(",", pieces), "hearts=" + Hearts, "run=" + Run,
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

        /// <summary>
        /// A saved state read back (missing or broken lines give a fresh game's values; a done terrace keeps its chest). Its pieces
        /// come from "built=" (those that stand on each other), else from a count "progress=N" written before the choice (the first N
        /// pieces in the owner's order).
        /// </summary>
        public static RooftopRomanceGame Parse(IReadOnlyList<string>? lines)
        {
            int progress = 0, hearts = StartHearts, run = 1;
            List<int>? built = null;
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
                        case "built":
                            built = new List<int>();
                            foreach (string part in text.Split(','))
                            {
                                if (int.TryParse(part.Trim(), System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out int piece))
                                {
                                    built.Add(piece);
                                }
                            }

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

            return built != null
                ? FromBuilt(built, hearts, run, finale, chest, avatar)
                : new RooftopRomanceGame(progress, hearts, run, finale, chest, avatar);
        }
    }
}
