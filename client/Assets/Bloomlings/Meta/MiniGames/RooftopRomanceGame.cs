using System.Collections.Generic;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Services.Save;

namespace Bloomlings.Client.Meta.MiniGames
{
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
    /// <remarks>The plan itself is a <see cref="MakeoverPlan"/> (<see cref="Plan"/>); this class keeps its static names.</remarks>
    public static class RooftopPlan
    {
        /// <summary>The last step, the surprise (the owner's 0–19; step 0 is the empty terrace, owned from the start).</summary>
        public const int LastStep = 19;

        /// <summary>The event's launch (Valentine's 2027), part of the grand chest's reward key.</summary>
        public const string EventId = "rooftop_romance_2027";

        /// <summary>The grand chest's reward, the product id of its ledger entry (<see cref="EventRewards"/>).</summary>
        public const string GrandReward = "event." + EventId + ".grand";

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
        public static MakeoverChest Grand { get; } = new MakeoverChest(500, new BoosterGrant(2, 2, 2, 2), Avatars);

        // What each piece stands on (the owner's steps: 1 lanterns, 2 the piano's rug, 3 the piano, 4 its stool, 5 the rose arch,
        // 6 the little trees, 7 the big rug, 8 the chairs, 9 the table, 10 the linen, 11 the desserts, 12 the glasses, 13 the
        // bouquet, 14 the cake cart, 15 the balloons and gifts, 16 the petals, 17 the evening lights, 18 the candles, 19 the
        // surprise): the lanterns, both rugs, the arch and the cart from the start; the piano on its rug and its stool by it; the
        // trees and the petals by the arch; the chairs, the table and the balloons on the big rug; the linen on the table and
        // everything on the table on the linen; the evening lights with the lanterns; the surprise once all the rest is built.
        // Each piece its price of 1 to 5 hearts; four chapters closing at the 5th, 10th, 15th and 19th piece built.

        /// <summary>The terrace's plan as a makeover's (the generic game, page and session play it).</summary>
        public static MakeoverPlan Plan { get; } = new MakeoverPlan(
            EventId,
            new[] { 0, 1, 1, 2, 2, 2, 2, 3, 3, 3, 3, 3, 4, 4, 4, 4, 4, 5, 5, 5 },
            new[]
            {
                new int[0], new int[0], new int[0], new[] { 2 }, new[] { 3 }, new int[0], new[] { 5 }, new int[0], new[] { 7 }, new[] { 7 },
                new[] { 9 }, new[] { 10 }, new[] { 10 }, new[] { 10 }, new int[0], new[] { 7 }, new[] { 5 }, new[] { 1 }, new[] { 10 },
                new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18 },
            },
            new[] { new MakeoverChapter(5), new MakeoverChapter(10), new MakeoverChapter(15), new MakeoverChapter(LastStep) },
            Grand,
            RooftopRomanceGame.StartHearts,
            RooftopRomanceGame.TestHearts,
            "hearts");

        /// <summary>The pieces piece <paramref name="step"/> (1–19) needs built first (none for one built from the start).</summary>
        public static IReadOnlyList<int> Requires(int step) => Plan.Requires(step);

        /// <summary>Piece <paramref name="step"/>'s bit in a set of built pieces.</summary>
        public static int Bit(int step) => MakeoverPlan.Bit(step);

        /// <summary>The set of the pieces 1 to <paramref name="count"/>, the owner's own order (each one's needs come before it).</summary>
        public static int FirstPieces(int count) => Plan.FirstPieces(count);

        /// <summary>Whether piece <paramref name="step"/> can be built on <paramref name="built"/>: not built yet, everything it needs built.</summary>
        public static bool CanBuild(int built, int step) => Plan.CanBuild(built, step);

        /// <summary>The pieces of <paramref name="steps"/> that stand on each other (the rest dropped, so a set read back is always buildable in some order).</summary>
        public static int Closure(IEnumerable<int> steps) => Plan.Closure(steps);

        /// <summary>The count of pieces in <paramref name="built"/>.</summary>
        public static int Count(int built) => Plan.Count(built);

        /// <summary>The chapters in order, each closing on its last step with its chest (the last the grand chest).</summary>
        public static IReadOnlyList<MakeoverChapter> Chapters => Plan.Chapters;

        /// <summary>The hearts piece <paramref name="step"/> (1–19) costs; 0 outside them.</summary>
        public static int Price(int step) => Plan.Price(step);

        /// <summary>The hearts every step together costs.</summary>
        public static int Total => Plan.Total;

        /// <summary>The chapter (0-based) that the <paramref name="step"/>-th piece built (1–19) belongs to.</summary>
        public static int ChapterOf(int step) => Plan.ChapterOf(step);

        /// <summary>Whether the <paramref name="step"/>-th piece built closes a chapter (opens its chest).</summary>
        public static bool Closes(int step) => Plan.Closes(step);

        /// <summary>The steps still to buy before chapter <paramref name="chapter"/>'s chest opens at <paramref name="progress"/> (0 once it has).</summary>
        public static int Left(int chapter, int progress) => Plan.Left(chapter, progress);

        /// <summary>The chapters done once the terrace is at <paramref name="progress"/>.</summary>
        public static int ChaptersDone(int progress) => Plan.ChaptersDone(progress);

        /// <summary>
        /// How far along the checkpoints' bar the terrace is at <paramref name="progress"/>: the chapters done plus the share of the
        /// next one's steps bought (2.4: two chests open, two of the third chapter's five steps bought).
        /// </summary>
        public static float Along(int progress) => Plan.Along(progress);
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
    /// <remarks>The rules are the generic makeover's (<see cref="MakeoverGame"/>) on <see cref="RooftopPlan.Plan"/>, the hearts its currency.</remarks>
    public sealed class RooftopRomanceGame : MakeoverGame
    {
        /// <summary>The hearts to start with (enough for the first steps), and what the prototype's test tap adds.</summary>
        public const int StartHearts = 5, TestHearts = 10;

        /// <summary>A terrace with its first <paramref name="progress"/> pieces built in the owner's order (the playtest's jumps, the tests).</summary>
        public RooftopRomanceGame(int progress = 0, int hearts = StartHearts, int run = 1, MakeoverFinale finale = MakeoverFinale.None,
            MakeoverChest? chest = null, string? avatar = null)
            : base(RooftopPlan.Plan, progress, hearts, run, finale, chest, avatar)
        {
        }

        private RooftopRomanceGame(MakeoverGame state)
            : base(state)
        {
        }

        /// <summary>A terrace with the pieces <paramref name="steps"/> built (those whose needs are among them; the rest dropped).</summary>
        public static RooftopRomanceGame FromBuilt(IEnumerable<int> steps, int hearts = StartHearts, int run = 1,
            MakeoverFinale finale = MakeoverFinale.None, MakeoverChest? chest = null, string? avatar = null) =>
            new RooftopRomanceGame(MakeoverGame.FromBuilt(RooftopPlan.Plan, steps, hearts, run, finale, chest, avatar));

        /// <summary>The hearts in hand (the makeover's currency).</summary>
        public int Hearts => Currency;

        /// <summary>Adds hearts (a win's, or the prototype's test).</summary>
        public void AddHearts(int count) => AddCurrency(count);

        /// <summary>
        /// The grand chest's reward key: the event's launch and the reward (<see cref="RooftopPlan.GrandReward"/>) and the player (the
        /// owner's "a unique key of the player, the event's launch and the reward"), the ledger entry's id. The prototype's start over
        /// keeps it: a launch's grand chest pays once however often the terrace is rebuilt.
        /// </summary>
        public static string RewardKey(string playerId) => RooftopPlan.Plan.RewardKey(playerId);

        /// <summary>
        /// A saved state read back (missing or broken lines give a fresh game's values; a done terrace keeps its chest). Its pieces
        /// come from "built=" (those that stand on each other), else from a count "progress=N" written before the choice (the first N
        /// pieces in the owner's order).
        /// </summary>
        public static RooftopRomanceGame Parse(IReadOnlyList<string>? lines) => new RooftopRomanceGame(MakeoverGame.Parse(RooftopPlan.Plan, lines));
    }
}
