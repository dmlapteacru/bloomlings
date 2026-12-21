using System.Collections.Generic;
using Bloomlings.Client.Services.Save;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>
    /// Earth Day's plan (the owner's Earth Day makeover pack of 2026-12-20, a littered park brought back to life in 19 steps; the
    /// makeover mechanic of Rooftop Romance with a new idea: "the player will collect and spend shovels"). Step 1 is the cleanup:
    /// twelve pieces of litter and dry leaves cleared one tap each, its price paid with the first; then the fence, the lawn and the
    /// pond on the clean park, the bench, the bushes, the flowers, the tree, the birdhouse, the lamp and the sign on the lawn, the
    /// watering can and the water lilies by the pond, the garland on the tree and the lamp, the sunset with its butterflies on the
    /// garland, the bud on the lilies and the lotus, the last, once everything else is (<see cref="Plan"/>). His README sets the
    /// chests' places (after the 5th, 10th and 15th step) but no prices or contents, so those are the prototype's test data.
    /// </summary>
    public static class EarthDayPlan
    {
        /// <summary>The last step, the lotus in flower (step 0 is the littered park).</summary>
        public const int LastStep = 19;

        /// <summary>The event's launch (Earth Day 2027), part of the grand chest's reward key.</summary>
        public const string EventId = "earth_day_2027";

        /// <summary>The shovels to start with (enough for the cleanup and the first steps), and what the prototype's test tap adds.</summary>
        public const int StartShovels = 5, TestShovels = 10;

        /// <summary>The cleanup step, built by clearing its twelve items (the owner's step 1).</summary>
        public const int CleanupStep = 1;

        /// <summary>The cleanup's items in the owner's order (the scene's layer groups <c>clean_one</c> to <c>clean_twelve</c>).</summary>
        public static IReadOnlyList<string> CleanupItems { get; } = new[]
        {
            "clean_one", "clean_two", "clean_three", "clean_four", "clean_five", "clean_six", "clean_seven", "clean_eight", "clean_nine",
            "clean_ten", "clean_eleven", "clean_twelve",
        };

        /// <summary>The mark the save keeps once the sketch was shown on the first entry (<see cref="MakeoverGame.Flags"/>).</summary>
        public const string SketchSeen = "sketch_seen";

        /// <summary>The chapters' chests by their picture (the owner's sprout, tulip, butterfly and the Earth, the grand one).</summary>
        public static IReadOnlyList<string> ChestNames { get; } = new[] { "sprout", "tulip", "butterfly", "earth" };

        /// <summary>The grand chest's contents (the prototype's test data: 500 coins and two charges of each booster), no avatars.</summary>
        public static MakeoverChest Grand { get; } = new MakeoverChest(500, new BoosterGrant(2, 2, 2, 2), new string[0]);

        // What each step stands on (the owner's steps: 1 the litter and dry leaves, 2 the fence, 3 the lawn, 4 the pond's water, 5 the
        // bench, 6 the left bush, 7 the right bush, 8 the daisies, 9 the tulips, 10 the green tree, 11 the birdhouse, 12 the lamp, 13
        // the sign, 14 the watering can with a sprout, 15 the water lilies, 16 the garland, 17 the sunset and the butterflies, 18 the
        // bud, 19 the lotus): the fence, the lawn and the water on the clean park; the bench, the bushes, the flowers, the tree, the
        // birdhouse, the lamp and the sign on the lawn; the can and the lilies by the water; the garland between the tree and the
        // lamp; the sunset after the garland; the bud on the lilies; the lotus once everything else is. Prices of 1 to 5 shovels; four
        // chapters closing at the 5th, 10th, 15th and 19th step.

        /// <summary>The park's plan as a makeover's (the generic game, page and session play it).</summary>
        public static MakeoverPlan Plan { get; } = new MakeoverPlan(
            EventId,
            new[] { 0, 1, 1, 2, 2, 2, 2, 3, 3, 3, 3, 3, 4, 4, 4, 4, 4, 5, 5, 5 },
            new[]
            {
                new int[0], new int[0], new[] { 1 }, new[] { 1 }, new[] { 1 }, new[] { 3 }, new[] { 3 }, new[] { 3 }, new[] { 3 }, new[] { 3 },
                new[] { 3 }, new[] { 3 }, new[] { 3 }, new[] { 3 }, new[] { 4 }, new[] { 4 }, new[] { 10, 12 }, new[] { 16 }, new[] { 15 },
                new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18 },
            },
            new[]
            {
                new MakeoverChapter(5, new MakeoverChest(50, new BoosterGrant(0, 1, 0, 0), new string[0])),
                new MakeoverChapter(10, new MakeoverChest(100, new BoosterGrant(1, 0, 0, 0), new string[0])),
                new MakeoverChapter(15, new MakeoverChest(150, new BoosterGrant(0, 1, 1, 0), new string[0])),
                new MakeoverChapter(LastStep),
            },
            Grand,
            StartShovels,
            TestShovels,
            "shovels",
            CleanupStep,
            CleanupItems);
    }
}
