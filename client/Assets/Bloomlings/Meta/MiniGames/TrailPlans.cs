using System;
using System.Collections.Generic;
using Bloomlings.Client.Services.Save;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>
    /// The trail events' plans: a new event of the kind adds its own here (and its line in <c>TrailTextTests</c>), its look and page in
    /// the playtest's <c>TrailEvent</c>. What the stops hold is a stand-in until the owner decides (his word of 2026-12-15 on Heart Week: "any
    /// for now"), the same table for both.
    /// </summary>
    public static class TrailPlans
    {
        /// <summary>The stops of both maps.</summary>
        private const int Stops = 10;

        /// <summary>Heart Week (liveops plan 2027-02-07, §7: Friday 5 to Monday 15 February 2027): every chest paid when it is reached, the grand one too.</summary>
        public static TrailPlan HeartWeek { get; } = new TrailPlan("heart_week_2027", Table(Stops, Array.Empty<string>(), null), false,
            new TrailWindow(new DateTime(2027, 2, 5), new DateTime(2027, 2, 16)));

        /// <summary>The golden egg's avatars, one of them the player's.</summary>
        public static readonly IReadOnlyList<string> EggAvatars = new[] { "avatar.bloom_golden_egg_motion", "avatar.twig_egg_detective_motion" };

        /// <summary>The golden egg's profile frame.</summary>
        public const string EggFrame = "frame.egg_trail";

        /// <summary>
        /// Egg Trail, Easter's (<c>product/plans/album-season-scenes-2027.md</c>: 19 March to 5 April 2027): the golden egg at the trail's end
        /// waits for the player's tap, an avatar and Collect.
        /// </summary>
        public static TrailPlan EggTrail { get; } = new TrailPlan("egg_trail_2027", Table(Stops, EggAvatars, EggFrame), true,
            new TrailWindow(new DateTime(2027, 3, 19), new DateTime(2027, 4, 6)));

        /// <summary>
        /// What stop <paramref name="stop"/> of <paramref name="stops"/> holds: coins growing along the road and a booster's charge or two, the
        /// grand one the most.
        /// </summary>
        public static MakeoverChest Stop(int stop, int stops)
        {
            if (stop >= stops - 1)
            {
                return new MakeoverChest(500, new BoosterGrant(2, 2, 2, 2), Array.Empty<string>());
            }

            // The boosters in turn (Return, Shuffle, Extra Slot, Bloom Burst), every third stop the next one too.
            var charges = new int[4];
            charges[stop % 4]++;
            if (stop % 3 == 2)
            {
                charges[(stop + 1) % 4]++;
            }

            return new MakeoverChest(50 + (25 * stop), new BoosterGrant(charges[2], charges[1], charges[0], charges[3]), Array.Empty<string>());
        }

        private static MakeoverChest[] Table(int stops, IReadOnlyList<string> avatars, string? frame)
        {
            var chests = new MakeoverChest[stops];
            for (int k = 0; k < stops; k++)
            {
                chests[k] = Stop(k, stops);
            }

            chests[stops - 1] = chests[stops - 1] with { Avatars = avatars, Frame = frame };
            return chests;
        }
    }
}
