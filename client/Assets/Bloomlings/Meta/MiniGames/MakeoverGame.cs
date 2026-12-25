using System;
using System.Collections.Generic;
using Bloomlings.Client.Services.Save;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>
    /// One chapter of a makeover (the plan's Bloom Makeover, catalogue game 23: Rooftop Romance's terrace, the Earth Day pond): the
    /// count of pieces built that closes it and opens its chest, and the chest's contents when the event sets them (null: the
    /// page's stand-ins, <c>MakeoverLook.Prizes</c>).
    /// </summary>
    public sealed class MakeoverChapter
    {
        public MakeoverChapter(int last, MakeoverChest? chest = null)
        {
            Last = last;
            Chest = chest;
        }

        /// <summary>The count of pieces built whose last purchase closes the chapter and opens its chest.</summary>
        public int Last { get; }

        /// <summary>The chest's contents shown in its tooltip (null: the stand-ins), shown, not credited (the grand chest's are the plan's).</summary>
        public MakeoverChest? Chest { get; }
    }

    /// <summary>What a tap on a piece's hand did.</summary>
    public enum MakeoverBuy
    {
        /// <summary>The piece was bought: its price spent, the progress one on.</summary>
        Bought,

        /// <summary>Too little of the event's currency: nothing changed.</summary>
        Short,

        /// <summary>The makeover is done: nothing to buy.</summary>
        Done,

        /// <summary>
        /// That piece cannot be built yet (what it stands on is not built), is built already, or is the cleanup step (built by
        /// clearing its items, <see cref="MakeoverGame.Clear"/>): nothing changed.
        /// </summary>
        Locked,
    }

    /// <summary>What a tap on one of the cleanup step's items did (<see cref="MakeoverGame.Clear"/>).</summary>
    public enum MakeoverClear
    {
        /// <summary>The item was cleared (the step's price paid with the first of them), others remain.</summary>
        Cleared,

        /// <summary>The last item was cleared: the cleanup step is built.</summary>
        Built,

        /// <summary>The first tap found too little of the currency for the step's price: nothing changed.</summary>
        Short,

        /// <summary>No such item, the item already cleared, the step built or blocked, or the plan has no cleanup: nothing changed.</summary>
        Locked,

        /// <summary>The makeover is done: nothing to clear.</summary>
        Done,

        /// <summary>The page's own answer (never the game's): a piece is still appearing, so the tap waits; nothing changed.</summary>
        Busy,

        /// <summary>The page's own answer (never the game's): the data file was not written, so the item stays; nothing changed.</summary>
        NotSaved,
    }

    /// <summary>
    /// The grand chest's way once the makeover is done (the owner's Makeover_Finale.md of 2026-12-18, "progress protection"): its
    /// right saved with the last step and closed, opened (its rewards shown, Collect waiting), then completed once they are credited.
    /// </summary>
    public enum MakeoverFinale
    {
        /// <summary>The makeover is not done: no chest yet.</summary>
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
    /// avatars the player picks one of (none, or Rooftop Romance's grand chest's two) and a profile frame (none, or Egg Trail's golden egg's).
    /// </summary>
    public sealed record MakeoverChest(int Coins, BoosterGrant Boosters, IReadOnlyList<string> Avatars, string? Frame = null)
    {
        /// <summary>The contents as one line ("coins:500;extra_slot:2;shuffle:2;return:2;bloom_burst:2;avatars:avatar.a|avatar.b;frame:frame.a"), the avatars and the frame only where there are.</summary>
        public string Format() =>
            "coins:" + Coins + ";extra_slot:" + Boosters.ExtraSlot + ";shuffle:" + Boosters.Shuffle + ";return:" + Boosters.Return
            + ";bloom_burst:" + Boosters.BloomBurst + (Avatars.Count > 0 ? ";avatars:" + string.Join("|", Avatars) : string.Empty)
            + (Frame != null ? ";frame:" + Frame : string.Empty);

        /// <summary>The same contents: the coins, the charges, the avatars in order and the frame.</summary>
        public bool Equals(MakeoverChest? other)
        {
            if (other is null || Coins != other.Coins || Boosters != other.Boosters || Avatars.Count != other.Avatars.Count || Frame != other.Frame)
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
        public static MakeoverChest? Parse(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return null;
            }

            int coins = 0, extra = 0, shuffle = 0, back = 0, burst = 0;
            var avatars = new List<string>();
            string? frame = null;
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

                if (key == "frame")
                {
                    frame = value.Length > 0 ? value : null;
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

            return new MakeoverChest(coins, new BoosterGrant(extra, shuffle, back, burst), avatars, frame);
        }
    }

    /// <summary>
    /// A makeover event's plan (the plan's Bloom Makeover, catalogue game 23; Rooftop Romance's terrace first, <see cref="RooftopPlan"/>):
    /// its steps 1 to <see cref="LastStep"/> (step 0 is the scene as it starts, owned from the start), each a piece the player builds
    /// for its price in the event's currency once the pieces it stands on are built (<see cref="Requires"/>), the chapters closing on
    /// counts of pieces built with a chest each (the last the grand chest, <see cref="Grand"/>, with the avatars to pick from, if any),
    /// the event's launch and its grand reward's id, the currency's amounts to start with and of the prototype's test tap, its key in
    /// the saved file, and optionally a cleanup step: a step built not by one tap but by clearing each of its items from the scene
    /// (<see cref="CleanupItems"/>), its price paid once with the first of them (<see cref="MakeoverGame.Clear"/>). Engine-free.
    /// </summary>
    public sealed class MakeoverPlan
    {
        private readonly int[] _prices;
        private readonly int[][] _requires;
        private readonly string[] _cleanupItems;

        /// <param name="eventId">The event's launch (part of the grand chest's reward key).</param>
        /// <param name="prices">Each step's price, step 0 first (its price is ignored): the steps are 1 to its length − 1.</param>
        /// <param name="requires">The pieces each step stands on, step 0 first (as long as <paramref name="prices"/>).</param>
        /// <param name="chapters">The chapters in order; the last closes on the last step and holds the grand chest.</param>
        /// <param name="grand">The grand chest's contents (its avatars the ones to pick from).</param>
        /// <param name="startCurrency">The currency to start with (and kept at least on the prototype's start over).</param>
        /// <param name="testCurrency">What the prototype's test tap on the short currency adds.</param>
        /// <param name="currencyKey">The currency's key in the saved lines ("hearts" for Rooftop Romance).</param>
        /// <param name="cleanupStep">The cleanup step (0: none).</param>
        /// <param name="cleanupItems">The cleanup step's items' ids (none without a cleanup step).</param>
        public MakeoverPlan(string eventId, int[] prices, int[][] requires, IReadOnlyList<MakeoverChapter> chapters, MakeoverChest grand,
            int startCurrency, int testCurrency, string currencyKey, int cleanupStep = 0, IReadOnlyList<string>? cleanupItems = null)
        {
            if (prices.Length < 2 || prices.Length > 31)
            {
                throw new ArgumentException("A makeover has 1 to 30 steps.", nameof(prices));
            }

            if (requires.Length != prices.Length)
            {
                throw new ArgumentException("Every step needs its list of the pieces it stands on.", nameof(requires));
            }

            if (chapters.Count == 0 || chapters[chapters.Count - 1].Last != prices.Length - 1)
            {
                throw new ArgumentException("The last chapter closes on the last step.", nameof(chapters));
            }

            for (int i = 0; i < chapters.Count; i++)
            {
                if (chapters[i].Last < 1 || (i > 0 && chapters[i].Last <= chapters[i - 1].Last))
                {
                    throw new ArgumentException("Each chapter closes on a later step than the one before.", nameof(chapters));
                }
            }

            CheckRequires(requires);

            if (cleanupStep < 0 || cleanupStep >= prices.Length || (cleanupStep > 0) != (cleanupItems != null && cleanupItems.Count > 0))
            {
                throw new ArgumentException("A cleanup step comes with its items, and items with their step.", nameof(cleanupStep));
            }

            if (currencyKey.Length == 0 || currencyKey.IndexOf('=') >= 0 || currencyKey.Trim() != currencyKey || Array.IndexOf(ReservedKeys, currencyKey) >= 0)
            {
                throw new ArgumentException("The currency's key names a saved line.", nameof(currencyKey));
            }

            EventId = eventId;
            _prices = (int[])prices.Clone();
            _requires = (int[][])requires.Clone();
            Chapters = chapters;
            Grand = grand;
            StartCurrency = startCurrency;
            TestCurrency = testCurrency;
            CurrencyKey = currencyKey;
            CleanupStep = cleanupStep;
            _cleanupItems = new string[cleanupItems?.Count ?? 0];
            for (int i = 0; i < _cleanupItems.Length; i++)
            {
                string id = cleanupItems![i];
                if (id.Length == 0 || id.IndexOf(',') >= 0 || id.IndexOf('=') >= 0 || Array.IndexOf(_cleanupItems, id, 0, i) >= 0)
                {
                    throw new ArgumentException("A cleanup item's id is unique and saved in a list.", nameof(cleanupItems));
                }

                _cleanupItems[i] = id;
            }
        }

        /// <summary>The saved lines' own keys (<see cref="MakeoverGame.Format"/>), which the currency's key may not take.</summary>
        private static readonly string[] ReservedKeys = { "progress", "built", "run", "finale", "chest", "avatar", "cleared", "cleanup", "flags" };

        /// <summary>
        /// Every step's requirements are earlier steps (1 up to the step before it; step 0 none), so the plan's order builds them all
        /// and its first N pieces (<see cref="FirstPieces"/>, an older file's "progress=N", the playtest's jumps) always stand.
        /// </summary>
        private static void CheckRequires(int[][] requires)
        {
            for (int step = 0; step < requires.Length; step++)
            {
                if (requires[step] == null)
                {
                    throw new ArgumentException("Every step needs its list of the pieces it stands on.", nameof(requires));
                }

                foreach (int need in requires[step])
                {
                    if (need < 1 || need >= step)
                    {
                        throw new ArgumentException("A step stands on earlier steps of the plan.", nameof(requires));
                    }
                }
            }
        }

        /// <summary>The last step (step 0 is the scene as it starts, owned from the start).</summary>
        public int LastStep => _prices.Length - 1;

        /// <summary>The event's launch, part of the grand chest's reward key.</summary>
        public string EventId { get; }

        /// <summary>The grand chest's reward, the product id of its ledger entry (<see cref="EventRewards"/>).</summary>
        public string GrandReward => "event." + EventId + ".grand";

        /// <summary>
        /// The grand chest's reward key: the event's launch and the reward and the player (the owner's "a unique key of the player,
        /// the event's launch and the reward"), the ledger entry's id; the prototype's start over keeps it.
        /// </summary>
        public string RewardKey(string playerId) => GrandReward + ":" + playerId;

        /// <summary>The chapters in order, each closing on its count of pieces built with its chest (the last the grand chest).</summary>
        public IReadOnlyList<MakeoverChapter> Chapters { get; }

        /// <summary>The grand chest's contents.</summary>
        public MakeoverChest Grand { get; }

        /// <summary>The grand chest's avatars to pick one of (none: Collect takes the chest at once).</summary>
        public IReadOnlyList<string> Avatars => Grand.Avatars;

        /// <summary>The currency to start with, and what the prototype's test tap adds.</summary>
        public int StartCurrency { get; }

        public int TestCurrency { get; }

        /// <summary>The currency's key in the saved lines.</summary>
        public string CurrencyKey { get; }

        /// <summary>The cleanup step (0: none).</summary>
        public int CleanupStep { get; }

        /// <summary>The cleanup step's items in order (none without a cleanup step).</summary>
        public IReadOnlyList<string> CleanupItems => _cleanupItems;

        /// <summary>Whether <paramref name="id"/> is one of the cleanup step's items.</summary>
        public bool IsCleanupItem(string? id) => id != null && Array.IndexOf(_cleanupItems, id) >= 0;

        /// <summary>The pieces piece <paramref name="step"/> needs built first (none for one built from the start).</summary>
        public IReadOnlyList<int> Requires(int step) => step >= 1 && step <= LastStep ? _requires[step] : new int[0];

        /// <summary>Piece <paramref name="step"/>'s bit in a set of built pieces.</summary>
        public static int Bit(int step) => 1 << step;

        /// <summary>The set of the pieces 1 to <paramref name="count"/>, the plan's own order.</summary>
        public int FirstPieces(int count)
        {
            int set = 0;
            for (int i = 1; i <= Math.Min(LastStep, count); i++)
            {
                set |= Bit(i);
            }

            return set;
        }

        /// <summary>Whether piece <paramref name="step"/> can be built on <paramref name="built"/>: not built yet, everything it needs built.</summary>
        public bool CanBuild(int built, int step)
        {
            if (step < 1 || step > LastStep || (built & Bit(step)) != 0)
            {
                return false;
            }

            foreach (int need in _requires[step])
            {
                if ((built & Bit(need)) == 0)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>The pieces of <paramref name="steps"/> that stand on each other (the rest dropped, so a set read back is always buildable in some order).</summary>
        public int Closure(IEnumerable<int> steps)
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
        public int Count(int built)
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

        /// <summary>The price of piece <paramref name="step"/>; 0 outside the steps.</summary>
        public int Price(int step) => step >= 1 && step <= LastStep ? _prices[step] : 0;

        /// <summary>What every step together costs.</summary>
        public int Total
        {
            get
            {
                int sum = 0;
                for (int i = 1; i <= LastStep; i++)
                {
                    sum += _prices[i];
                }

                return sum;
            }
        }

        /// <summary>The chapter (0-based) that the <paramref name="step"/>-th piece built belongs to.</summary>
        public int ChapterOf(int step)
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
        public bool Closes(int step)
        {
            foreach (MakeoverChapter c in Chapters)
            {
                if (c.Last == step)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The steps still to buy before chapter <paramref name="chapter"/>'s chest opens at <paramref name="progress"/> (0 once it has).</summary>
        public int Left(int chapter, int progress) => Math.Max(0, Chapters[Math.Max(0, Math.Min(Chapters.Count - 1, chapter))].Last - progress);

        /// <summary>The chapters done at <paramref name="progress"/>.</summary>
        public int ChaptersDone(int progress)
        {
            int n = 0;
            foreach (MakeoverChapter c in Chapters)
            {
                if (progress >= c.Last)
                {
                    n++;
                }
            }

            return n;
        }

        /// <summary>
        /// How far along the checkpoints' bar the makeover is at <paramref name="progress"/>: the chapters done plus the share of the
        /// next one's steps bought (2.4: two chests open, two of the third chapter's five steps bought).
        /// </summary>
        public float Along(int progress)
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
    /// A makeover's rules, engine-free, on its plan (<see cref="MakeoverPlan"/>): the pieces built (a set of the plan's steps) and the
    /// event's currency in hand. One purchase builds a piece the player picks among those whose needs are built, for its price
    /// (<see cref="Buy(int)"/>); the plan's cleanup step instead is built by clearing each of its items, its price paid once with the
    /// first of them (<see cref="Clear"/>). A won level gives currency, and the short currency's test tap gives more (the
    /// prototype's, <see cref="MakeoverPlan.TestCurrency"/>). The last piece also saves the grand chest's right with its contents
    /// in the same state (the owner's Makeover_Finale.md of 2026-12-18: "in one operation save the spend, the last step and the
    /// right to the chest with its contents"); the chest then opens, the player picks one of its avatars if it has any, and Collect
    /// credits it once under its key (<see cref="MakeoverPlan.RewardKey"/>, <see cref="EventRewards"/>) and completes the event.
    /// </summary>
    public class MakeoverGame
    {
        private readonly List<string> _cleared = new List<string>();
        private readonly List<string> _flags = new List<string>();

        /// <summary>A makeover with its first <paramref name="progress"/> pieces built in the plan's order (the playtest's jumps, the tests).</summary>
        public MakeoverGame(MakeoverPlan plan, int progress = 0, int? currency = null, int run = 1, MakeoverFinale finale = MakeoverFinale.None,
            MakeoverChest? chest = null, string? avatar = null)
            : this(plan, plan.FirstPieces(progress), currency ?? plan.StartCurrency, run, finale, chest, avatar, 0)
        {
        }

        private MakeoverGame(MakeoverPlan plan, int built, int currency, int run, MakeoverFinale finale, MakeoverChest? chest, string? avatar, int _)
        {
            Plan = plan;
            Built = built & plan.FirstPieces(plan.LastStep);
            Currency = Math.Max(0, currency);
            Run = Math.Max(1, run);
            // A done makeover always holds its chest: closed when nothing says more (its right is never lost).
            Finale = !Finished ? MakeoverFinale.None : finale == MakeoverFinale.None ? MakeoverFinale.Closed : finale;
            Chest = Finished ? chest ?? plan.Grand : null;
            Avatar = Finale >= MakeoverFinale.Opened && avatar != null && Chest != null && Contains(Chest.Avatars, avatar) ? avatar : null;
        }

        /// <summary>The same state as <paramref name="state"/> (a subclass's own type for a game made or read by the generic methods).</summary>
        protected MakeoverGame(MakeoverGame state)
        {
            Plan = state.Plan;
            Built = state.Built;
            Currency = state.Currency;
            Run = state.Run;
            Finale = state.Finale;
            Chest = state.Chest;
            Avatar = state.Avatar;
            CleanupPaid = state.CleanupPaid;
            _cleared.AddRange(state._cleared);
            _flags.AddRange(state._flags);
        }

        /// <summary>
        /// The event's own marks, kept with its state and through a start over (e.g. Earth Day's sketch shown on the first entry):
        /// names of letters, digits and "_" only, sorted, saved as "flags=a,b" only when there is one.
        /// </summary>
        public IReadOnlyList<string> Flags => _flags;

        /// <summary>Whether the mark <paramref name="flag"/> is set.</summary>
        public bool HasFlag(string flag) => _flags.Contains(flag);

        /// <summary>Sets the mark <paramref name="flag"/> (false when it was set already or is no valid name).</summary>
        public bool SetFlag(string flag)
        {
            if (!IsFlagName(flag) || _flags.Contains(flag))
            {
                return false;
            }

            _flags.Add(flag);
            _flags.Sort(StringComparer.Ordinal);
            return true;
        }

        /// <summary>Copies <paramref name="other"/>'s marks into this game (a session's state replaced by the playtest's jumps keeps them).</summary>
        public void KeepFlags(MakeoverGame other)
        {
            foreach (string flag in other._flags)
            {
                SetFlag(flag);
            }
        }

        private static bool IsFlagName(string? flag)
        {
            if (string.IsNullOrEmpty(flag))
            {
                return false;
            }

            foreach (char c in flag!)
            {
                if (!(c == '_' || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9')))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>A makeover with the pieces <paramref name="steps"/> built (those whose needs are among them; the rest dropped).</summary>
        public static MakeoverGame FromBuilt(MakeoverPlan plan, IEnumerable<int> steps, int? currency = null, int run = 1,
            MakeoverFinale finale = MakeoverFinale.None, MakeoverChest? chest = null, string? avatar = null) =>
            new MakeoverGame(plan, plan.Closure(steps), currency ?? plan.StartCurrency, run, finale, chest, avatar, 0);

        /// <summary>The plan this game plays.</summary>
        public MakeoverPlan Plan { get; }

        /// <summary>The pieces built, a set of bits (<see cref="MakeoverPlan.Bit"/>).</summary>
        public int Built { get; private set; }

        /// <summary>How many pieces are built (0: the scene as it starts, the last step: done): the bar's progress.</summary>
        public int Progress => Plan.Count(Built);

        /// <summary>Whether piece <paramref name="step"/> is built.</summary>
        public bool IsBuilt(int step) => step >= 1 && step <= Plan.LastStep && (Built & MakeoverPlan.Bit(step)) != 0;

        /// <summary>Whether piece <paramref name="step"/> can be built now: not built yet and everything it needs built.</summary>
        public bool CanBuild(int step) => Plan.CanBuild(Built, step);

        /// <summary>The pieces that can be built now, in the plan's order: one hand each on the page.</summary>
        public IReadOnlyList<int> Available
        {
            get
            {
                var list = new List<int>();
                for (int step = 1; step <= Plan.LastStep; step++)
                {
                    if (CanBuild(step))
                    {
                        list.Add(step);
                    }
                }

                return list;
            }
        }

        /// <summary>The event's currency in hand (Rooftop Romance's hearts).</summary>
        public int Currency { get; private set; }

        /// <summary>The makeover's builds in this playtest (1 first; the prototype's start over begins the next; the reward key stays the launch's).</summary>
        public int Run { get; private set; }

        /// <summary>The grand chest's way (none until the makeover is done).</summary>
        public MakeoverFinale Finale { get; private set; }

        /// <summary>The grand chest's contents saved with its right (null until the makeover is done).</summary>
        public MakeoverChest? Chest { get; private set; }

        /// <summary>The avatar the player picked from the open chest (one of its avatars), null until then.</summary>
        public string? Avatar { get; private set; }

        /// <summary>Whether every piece is built.</summary>
        public bool Finished => Progress >= Plan.LastStep;

        /// <summary>Whether the cleanup step's price is paid (its first item cleared) while it is not built yet.</summary>
        public bool CleanupPaid { get; private set; }

        /// <summary>The cleanup step's items cleared so far, in the plan's order (none once the step is built).</summary>
        public IReadOnlyList<string> Cleared
        {
            get
            {
                var list = new List<string>();
                foreach (string id in Plan.CleanupItems)
                {
                    if (_cleared.Contains(id))
                    {
                        list.Add(id);
                    }
                }

                return list;
            }
        }

        /// <summary>
        /// Whether cleanup item <paramref name="id"/> is still on the scene: one of the plan's, its step not built and the item not
        /// cleared.
        /// </summary>
        public bool Remains(string id) =>
            Plan.IsCleanupItem(id) && !IsBuilt(Plan.CleanupStep) && !_cleared.Contains(id);

        /// <summary>Whether cleanup item <paramref name="id"/> is gone (cleared, or its step built).</summary>
        public bool IsCleared(string id) => Plan.IsCleanupItem(id) && (IsBuilt(Plan.CleanupStep) || _cleared.Contains(id));

        /// <summary>The cleanup items still on the scene, in the plan's order.</summary>
        public IReadOnlyList<string> Remaining
        {
            get
            {
                var list = new List<string>();
                foreach (string id in Plan.CleanupItems)
                {
                    if (Remains(id))
                    {
                        list.Add(id);
                    }
                }

                return list;
            }
        }

        /// <summary>The first piece that can be built now in the plan's order (past the last once finished).</summary>
        public int Next
        {
            get
            {
                for (int step = 1; step <= Plan.LastStep; step++)
                {
                    if (CanBuild(step))
                    {
                        return step;
                    }
                }

                return Plan.LastStep + 1;
            }
        }

        /// <summary>What piece <paramref name="step"/> costs now: its price, nothing for a cleanup step already paid.</summary>
        public int PriceOf(int step) => step == Plan.CleanupStep && step > 0 && CleanupPaid ? 0 : Plan.Price(step);

        /// <summary>That first piece's price now (0 once finished).</summary>
        public int Cost => Finished ? 0 : PriceOf(Next);

        /// <summary>Whether the currency in hand builds piece <paramref name="step"/> now (or, for the cleanup step, clears its items).</summary>
        public bool CanAfford(int step) => CanBuild(step) && Currency >= PriceOf(step);

        /// <summary>Whether the currency in hand builds any piece that can be built now.</summary>
        public bool CanBuy
        {
            get
            {
                foreach (int step in Available)
                {
                    if (Currency >= PriceOf(step))
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>Whether the open chest waits for an avatar to be picked.</summary>
        public bool ChoosesAvatar => Finale == MakeoverFinale.Opened && Chest != null && Chest.Avatars.Count > 0 && Avatar == null;

        /// <summary>Whether Collect can take the open chest: it is open and its avatar, if it has any, is picked.</summary>
        public bool CanCollect => Finale == MakeoverFinale.Opened && !ChoosesAvatar;

        /// <summary>Builds the first piece that can be built now (<see cref="Next"/>).</summary>
        public MakeoverBuy Buy() => Buy(Next);

        /// <summary>
        /// Builds piece <paramref name="step"/> if it can be built now and the currency allows it. The last piece's purchase also
        /// gives the grand chest's right with its contents, closed, in the same state (saved in one write by the caller). The cleanup
        /// step is never bought (its items are cleared).
        /// </summary>
        public MakeoverBuy Buy(int step)
        {
            if (Finished)
            {
                return MakeoverBuy.Done;
            }

            if (!CanBuild(step) || (step == Plan.CleanupStep && step > 0))
            {
                return MakeoverBuy.Locked;
            }

            int cost = Plan.Price(step);
            if (Currency < cost)
            {
                return MakeoverBuy.Short;
            }

            Currency -= cost;
            Build(step);
            return MakeoverBuy.Bought;
        }

        /// <summary>
        /// Clears cleanup item <paramref name="id"/> (a tap on it on the scene): the first item cleared pays the cleanup step's price
        /// once (too little currency: nothing changes); the last one builds the step (and, were it the last piece, gives the grand
        /// chest's right as a purchase does).
        /// </summary>
        public MakeoverClear Clear(string id)
        {
            if (Finished)
            {
                return MakeoverClear.Done;
            }

            int step = Plan.CleanupStep;
            if (step <= 0 || !CanBuild(step) || !Remains(id))
            {
                return MakeoverClear.Locked;
            }

            if (!CleanupPaid)
            {
                int cost = Plan.Price(step);
                if (Currency < cost)
                {
                    return MakeoverClear.Short;
                }

                Currency -= cost;
                CleanupPaid = true;
            }

            _cleared.Add(id);
            if (_cleared.Count < Plan.CleanupItems.Count)
            {
                return MakeoverClear.Cleared;
            }

            Build(step);
            return MakeoverClear.Built;
        }

        private void Build(int step)
        {
            Built |= MakeoverPlan.Bit(step);
            if (step == Plan.CleanupStep)
            {
                _cleared.Clear();
                CleanupPaid = false;
            }

            if (Finished)
            {
                Finale = MakeoverFinale.Closed;
                Chest = Plan.Grand;
            }
        }

        /// <summary>Opens the closed chest (a tap on it); false when it is not closed.</summary>
        public bool Open()
        {
            if (Finale != MakeoverFinale.Closed)
            {
                return false;
            }

            Finale = MakeoverFinale.Opened;
            return true;
        }

        /// <summary>Picks the open chest's avatar <paramref name="avatarId"/> (one of its avatars; another pick replaces it until Collect).</summary>
        public bool ChooseAvatar(string avatarId)
        {
            if (Finale != MakeoverFinale.Opened || Chest == null || !Contains(Chest.Avatars, avatarId))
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

            Finale = MakeoverFinale.Completed;
            return true;
        }

        /// <summary>
        /// Marks the event completed because its reward is found credited under its key (the save's ledger as it was loaded): a
        /// chest left closed or open on the makeover's record, whatever its pick, is done. False when no chest waits.
        /// </summary>
        public bool CompleteCredited()
        {
            if (Finale != MakeoverFinale.Closed && Finale != MakeoverFinale.Opened)
            {
                return false;
            }

            Finale = MakeoverFinale.Completed;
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

        /// <summary>Adds currency (a win's, or the prototype's test).</summary>
        public void AddCurrency(int count)
        {
            if (count > 0)
            {
                Currency += count;
            }
        }

        /// <summary>
        /// The prototype's start over: the empty scene again in the event's next run, the currency kept (at least the start's).
        /// Refused while the grand chest waits (its right is kept until it is collected).
        /// </summary>
        public bool Restart()
        {
            if (Finale == MakeoverFinale.Closed || Finale == MakeoverFinale.Opened)
            {
                return false;
            }

            Built = 0;
            Run++;
            Finale = MakeoverFinale.None;
            Chest = null;
            Avatar = null;
            _cleared.Clear();
            CleanupPaid = false;
            Currency = Math.Max(Currency, Plan.StartCurrency);
            return true;
        }

        /// <summary>
        /// The state as the playtest saves it ("progress=7" the count built, "built=1,2,5,…" the pieces, the currency under its key
        /// ("hearts=3"), "run=1", and once the makeover is done "finale=opened", "chest=coins:500;…" and once picked
        /// "avatar=avatar.…"); while the cleanup step is under way also "cleared=a,b" (its items cleared) and "cleanup=paid", and the
        /// event's marks "flags=a,b" (<see cref="Flags"/>), each written only when it holds something, so a makeover without a cleanup writes what Rooftop Romance always wrote.
        /// </summary>
        public string[] Format()
        {
            var pieces = new List<string>();
            for (int step = 1; step <= Plan.LastStep; step++)
            {
                if (IsBuilt(step))
                {
                    pieces.Add(step.ToString(System.Globalization.CultureInfo.InvariantCulture));
                }
            }

            var lines = new List<string>
            {
                "progress=" + Progress, "built=" + string.Join(",", pieces), Plan.CurrencyKey + "=" + Currency, "run=" + Run,
            };
            if (Finale != MakeoverFinale.None)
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

            IReadOnlyList<string> cleared = Cleared;
            if (cleared.Count > 0)
            {
                lines.Add("cleared=" + string.Join(",", cleared));
            }

            if (CleanupPaid)
            {
                lines.Add("cleanup=paid");
            }

            if (_flags.Count > 0)
            {
                lines.Add("flags=" + string.Join(",", _flags));
            }

            return lines.ToArray();
        }

        /// <summary>
        /// A saved state read back on <paramref name="plan"/> (missing or broken lines give a fresh game's values; a done makeover
        /// keeps its chest). Its pieces come from "built=" (those that stand on each other), else from a count "progress=N" written
        /// before the choice (the first N pieces in the plan's order); the cleanup's items from "cleared=" (the plan's only) and its
        /// payment from "cleanup=paid", while its step is not built (items cleared count as paid; all of them build the step).
        /// </summary>
        public static MakeoverGame Parse(MakeoverPlan plan, IReadOnlyList<string>? lines)
        {
            int progress = 0, currency = plan.StartCurrency, run = 1;
            List<int>? built = null;
            MakeoverFinale finale = MakeoverFinale.None;
            MakeoverChest? chest = null;
            string? avatar = null;
            bool paid = false;
            var cleared = new List<string>();
            var flags = new List<string>();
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
                            chest = MakeoverChest.Parse(text);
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
                                "closed" => MakeoverFinale.Closed,
                                "opened" => MakeoverFinale.Opened,
                                "completed" => MakeoverFinale.Completed,
                                _ => MakeoverFinale.None,
                            };
                            continue;
                        case "cleared":
                            foreach (string part in text.Split(','))
                            {
                                string id = part.Trim();
                                if (plan.IsCleanupItem(id) && !cleared.Contains(id))
                                {
                                    cleared.Add(id);
                                }
                            }

                            continue;
                        case "cleanup":
                            paid = text == "paid";
                            continue;
                        case "flags":
                            foreach (string part in text.Split(','))
                            {
                                flags.Add(part.Trim());
                            }

                            continue;
                    }

                    if (!int.TryParse(text, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out int value))
                    {
                        continue;
                    }

                    if (key == "progress")
                    {
                        progress = value;
                    }
                    else if (key == plan.CurrencyKey)
                    {
                        currency = value;
                    }
                    else if (key == "run")
                    {
                        run = value;
                    }
                }
            }

            MakeoverGame game = built != null
                ? FromBuilt(plan, built, currency, run, finale, chest, avatar)
                : new MakeoverGame(plan, progress, currency, run, finale, chest, avatar);
            game.RestoreCleanup(paid, cleared);
            foreach (string flag in flags)
            {
                game.SetFlag(flag);
            }

            return game;
        }

        /// <summary>The cleanup's saved state put back, while its step can still be built (items cleared count as paid; all of them build it).</summary>
        private void RestoreCleanup(bool paid, List<string> cleared)
        {
            int step = Plan.CleanupStep;
            if (step <= 0 || !CanBuild(step) || Finished || (!paid && cleared.Count == 0))
            {
                return;
            }

            CleanupPaid = true;
            _cleared.AddRange(cleared);
            if (_cleared.Count >= Plan.CleanupItems.Count)
            {
                Build(step);
            }
        }
    }
}
