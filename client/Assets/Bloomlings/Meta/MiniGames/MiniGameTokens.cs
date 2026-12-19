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

        /// <summary>The mini-games a win pays in the prototype, in the Home bubbles' order (all ten since Flower Pop and Treasure Trail of 2026-12-19).</summary>
        public static IReadOnlyList<MiniGameToken> Prototype { get; } = new[] { MiniGameToken.Acorn, MiniGameToken.Shovel, MiniGameToken.Nectar, MiniGameToken.Drop, MiniGameToken.Leaf, MiniGameToken.Basket, MiniGameToken.Heart, MiniGameToken.Net, MiniGameToken.Can, MiniGameToken.Die };
    }
}
