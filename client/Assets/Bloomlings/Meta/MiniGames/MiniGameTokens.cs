using System.Collections.Generic;
using Bloomlings.Core.Definitions;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>A weekly mini-game's token, what a move in it costs.</summary>
    public enum MiniGameToken
    {
        /// <summary>Twig's Slingshot: an acorn a shot.</summary>
        Acorn,

        /// <summary>Sprig's Garden: a shovel a bed.</summary>
        Shovel,

        /// <summary>Bloom's Nectar: a nectar drop a mix.</summary>
        Nectar,

        /// <summary>Droplet Drop: a drop a fall.</summary>
        Drop,

        /// <summary>Ladybug Match: a leaf a missed attempt (a pair is free).</summary>
        Leaf,

        /// <summary>Lucky Mushrooms: a basket a glade (its mushrooms are free).</summary>
        Basket,

        /// <summary>Rooftop Romance: hearts, a step's price (the terrace's next improvement).</summary>
        Heart,

        /// <summary>Butterfly Catch: a net a throw.</summary>
        Net,

        /// <summary>Flower Pop: a watering can a watering (its whole chain).</summary>
        Can,
        /// <summary>Treasure Trail: a die a roll (none once the expedition is over).</summary>
        Die,

        /// <summary>The Bloom Pass: its hearts, <see cref="BloomPassPlan.HeartsPerToken"/> a token, filling its tiers.</summary>
        PassHeart,

        /// <summary>Garden Race: snails, a won level's 1, 2 or 3 times the streak's multiplier (the race's score, not a move's price).</summary>
        Snail,

        /// <summary>Earth Day: shovels, a step's price (the park's next piece; the cleanup's price paid with its first item).</summary>
        EarthShovel,

        /// <summary>Balloon Battle: points, a won level's 1, 2 or 3 times the streak's multiplier (the battle's height, as Garden Race's snails).</summary>
        Balloon,
    }

    /// <summary>
    /// What a won level gives the weekly mini-games (plan <c>product/plans/minigames-and-hero-rewards-2026-12-13.md</c> §1.1:
    /// "each won level gives the mini-game's tokens: Normal +1, Hard +2, Super Hard +3"; tokens are never sold and never given
    /// for an ad). The prototype has every mini-game open at once, so a win gives each of them its tokens
    /// (<see cref="Prototype"/>); the plan's week has one. Engine-free.
    /// </summary>
    public static class MiniGameTokens
    {
        /// <summary>The tokens a win of a level of <paramref name="difficulty"/> gives a mini-game.</summary>
        public static int ForWin(DifficultyClass difficulty) => difficulty switch
        {
            DifficultyClass.Hard => 2,
            DifficultyClass.SuperHard => 3,
            _ => 1,
        };

        /// <summary>
        /// The mini-games a win pays in the prototype, in the Home bubbles' order (all ten since Flower Pop and Treasure Trail of
        /// 2026-12-19, the Bloom Pass' hearts and Garden Race's snails since 2026-12-20).
        /// </summary>
        public static IReadOnlyList<MiniGameToken> Prototype { get; } = new[] { MiniGameToken.Acorn, MiniGameToken.Shovel, MiniGameToken.Nectar, MiniGameToken.Drop, MiniGameToken.Leaf, MiniGameToken.Basket, MiniGameToken.Heart, MiniGameToken.Net, MiniGameToken.Can, MiniGameToken.Die, MiniGameToken.PassHeart, MiniGameToken.Snail, MiniGameToken.EarthShovel, MiniGameToken.Balloon };

        /// <summary>What <paramref name="tokens"/> of a win come to for <paramref name="token"/>: the pass' hearts three a token, the others one.</summary>
        public static int Amount(MiniGameToken token, int tokens) => token == MiniGameToken.PassHeart ? tokens * BloomPassPlan.HeartsPerToken : tokens;
    }
}
