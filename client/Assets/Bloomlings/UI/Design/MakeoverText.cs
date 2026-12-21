using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Meta.Profile;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The player texts a makeover's page asks for (the playtest's <c>MakeoverEvent.T</c> / <c>F</c>): each name under the event's
    /// prefix in Strings_en.csv (Rooftop Romance's <c>minigame.rooftop</c>). A page built from the prefix at run time is out of the
    /// localization test's sight, so <c>MakeoverGameTests</c> checks every event's keys from here, and that the page asks for no
    /// name missing from these lists.
    /// </summary>
    public static class MakeoverText
    {
        /// <summary>
        /// The names every makeover needs: the title, the finale's Skip, "Tap to Open", "Event Complete!", Collect and its retry
        /// note, the chests' tooltips (more pieces to a chapter's chest, to the grand one, one piece, done), the page's foot (the scene
        /// ready, a chapter complete, the currency short), Watch Again, the prototype's start over, the sketch card's note and the explainer's
        /// four items (the magnifier, the chests, the currency, the hand).
        /// </summary>
        public static readonly IReadOnlyList<string> Names = new[]
        {
            "title", "skip", "tap_open", "complete", "collect", "retry", "tip", "tip_one", "tip_final", "tip_final_one", "tip_done", "ready",
            "chapter", "empty", "watch", "again", "sketch_note", "explain.magnifier", "explain.chests", "explain.currency", "explain.hand",
        };

        /// <summary>The names a grand chest with avatars adds: the pick's line, and "1 of 2" in its tooltip with two or more.</summary>
        public static readonly IReadOnlyList<string> AvatarNames = new[] { "pick", "one_of_two" };

        /// <summary>The prefix of an avatar's name under the event's prefix: <c>avatar.&lt;picture&gt;</c>.</summary>
        public const string AvatarPrefix = "avatar.";

        /// <summary>
        /// Every key the page of the event with <paramref name="prefix"/> and <paramref name="plan"/> asks for: <see cref="Names"/>,
        /// and with avatars in the grand chest <see cref="AvatarNames"/> and each avatar's name by its picture (an avatar missing from
        /// the catalog by its id, so the check fails on it).
        /// </summary>
        public static List<string> Keys(string prefix, MakeoverPlan plan)
        {
            var keys = new List<string>();
            foreach (string name in Names)
            {
                keys.Add(prefix + "." + name);
            }

            if (plan.Avatars.Count > 0)
            {
                keys.Add(prefix + "." + AvatarNames[0]);
                if (plan.Avatars.Count >= 2)
                {
                    keys.Add(prefix + "." + AvatarNames[1]);
                }

                foreach (string id in plan.Avatars)
                {
                    AvatarItem? item = AvatarCatalog.Get(id);
                    keys.Add(prefix + "." + AvatarPrefix + (item != null ? item.Picture : id));
                }
            }

            return keys;
        }
    }
}
