using System;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Economy;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Definitions;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The page an event's levels are played from and go back to (a trail's map, <see cref="TrailSession"/>; the bingo, <see cref="BingoSession"/>): it counts their
    /// wins, names them on the level's sign, and shows what a win brought once the player is back.
    /// </summary>
    public interface IEventPage
    {
        EventPack Pack { get; }

        /// <summary>The round statistics' set of its levels; their name there is <c>stats.level_&lt;set&gt;</c>.</summary>
        string StatsSet { get; }

        /// <summary>What level <paramref name="level"/> (1-based) shows on its sign.</summary>
        string Sign(int level);

        /// <summary>The coins of level <paramref name="level"/> won now, credited: a main level's for its class, once (<see cref="EventRewards.CreditLevel"/>).</summary>
        LevelReward Pay(int level, DifficultyClass difficulty, int boostersUsed);

        /// <summary>Level <paramref name="level"/> won: counted, written and what it reached paid, before the page shows it.</summary>
        bool Won(int level);

        /// <summary>From the level back to the page over Home.</summary>
        void Return(DesignApp app);

        /// <summary>Asks for the page's pictures while the won board clears; with <paramref name="warmer"/> (once) it is drawn unseen too, so that a worker makes the rest.</summary>
        void Ahead(IPainter p, DesignApp app, IPictureWarmer? warmer = null);
    }

    /// <summary>The event pages of this build: how a level of theirs is named in the round statistics.</summary>
    public static class EventPages
    {
        /// <summary>The text of a level of the statistics' set <paramref name="set"/> ("Heart Week {0}"), or null when no event here has it.</summary>
        public static string? StatsKey(string set) => set == BingoEvent.StatsSet ? TrailText.StatsPrefix + set : TrailEvents.StatsKey(set);
    }
}
