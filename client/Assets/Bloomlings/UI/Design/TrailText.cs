using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Meta.Profile;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The player texts a trail event's page asks for (the playtest's <c>TrailEvent.T</c> / <c>F</c>): each name under the event's prefix in
    /// Strings_en.csv (Heart Week's <c>heartweek</c>). A page built from the prefix at run time is out of the localization test's sight, so
    /// <c>TrailTextTests</c> checks every event's keys from here, and that the page asks for no name missing from these lists.
    /// </summary>
    public static class TrailText
    {
        /// <summary>
        /// The names every trail event needs: the title and Home's bubble, the Level button, its levels' sign ("Heart Week 3 / 51"), the bar's
        /// count, the button once every level is won, the prototype's two test buttons and the explainer's three items (the bar, a stop, the
        /// Level button).
        /// </summary>
        public static readonly IReadOnlyList<string> Names = new[]
        {
            "title", "bubble", "level", "sign", "count", "done", "test", "reset", "howto.win", "howto.way", "howto.stop", "howto.prize",
        };

        /// <summary>The names a grand stop that waits adds: the line over it until the tap, the line once it is open, Collect, its retry note and the one for a tap that could not be kept.</summary>
        public static readonly IReadOnlyList<string> GrandNames = new[] { "tap_open", "complete", "collect", "retry", "retry_tap" };

        /// <summary>The name avatars in it add: the pick's line.</summary>
        public const string PickName = "pick";

        /// <summary>The count on several avatars in the stop's tooltip: one of them is the player's ("1 of 2").</summary>
        public const string ChoiceName = "one_of";

        /// <summary>The prefix of an avatar's name under the event's prefix: <c>avatar.&lt;picture&gt;</c>.</summary>
        public const string AvatarPrefix = "avatar.";

        /// <summary>The prefix of a level's name in the round statistics' card, the event's set after it (<c>stats.level_heartweek</c>).</summary>
        public const string StatsPrefix = "stats.level_";

        /// <summary>
        /// Every key the page of the event with <paramref name="prefix"/> and <paramref name="plan"/> asks for, and its levels' name in the
        /// round statistics (<paramref name="statsSet"/>); an avatar missing from the catalog by its id, so the check fails on it.
        /// </summary>
        public static List<string> Keys(string prefix, string statsSet, TrailPlan plan)
        {
            var keys = new List<string> { StatsPrefix + statsSet };
            foreach (string name in Names)
            {
                keys.Add(prefix + "." + name);
            }

            if (plan.GrandWaits)
            {
                foreach (string name in GrandNames)
                {
                    keys.Add(prefix + "." + name);
                }

                if (plan.Grand.Avatars.Count > 0)
                {
                    keys.Add(prefix + "." + PickName);
                    keys.Add(prefix + "." + ChoiceName);
                }

                foreach (string id in plan.Grand.Avatars)
                {
                    AvatarItem? item = AvatarCatalog.Get(id);
                    keys.Add(prefix + "." + AvatarPrefix + (item != null ? item.Picture : id));
                }
            }

            return keys;
        }
    }
}
