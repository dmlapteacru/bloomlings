using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Client.Services.Save;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>
    /// A bingo event's plan (the owner's word of 2026-12-26, "делаем лото"): its cards of <see cref="Side"/> × <see cref="Side"/> level pictures, what each
    /// full row, column and card gives, the grand prize for every card, and its window. The player picks which picture to play; a line is paid once
    /// all its pictures are won. Prizes are numbered through: card after card its rows, its columns, the card itself (<see cref="CardPrizes"/> a card).
    /// Engine-free.
    /// </summary>
    public sealed class BingoPlan
    {
        /// <summary>The pictures in a row and in a column, on a card, and its lines: the rows first, then the columns.</summary>
        public const int Side = 4, Cells = Side * Side, Lines = 2 * Side;

        /// <summary>A card's prizes: a line each, and the full card's (<see cref="Lines"/>, the last).</summary>
        public const int CardPrizes = Lines + 1;

        private readonly string[] _rewardIds;
        private readonly Dictionary<string, int> _places = new Dictionary<string, int>(StringComparer.Ordinal);

        /// <param name="eventId">The event's launch (<c>summer_fest_2027</c>), part of every prize's reward id and key.</param>
        /// <param name="cards">Each card's pictures by their codes, row by row.</param>
        /// <param name="prizes">What each prize holds, <see cref="CardPrizes"/> a card.</param>
        /// <param name="grand">The grand prize, waiting for the player's tap once every card is full.</param>
        /// <param name="window">The event's days.</param>
        public BingoPlan(string eventId, IReadOnlyList<IReadOnlyList<string>> cards, IReadOnlyList<MakeoverChest> prizes, MakeoverChest grand, TrailWindow window)
        {
            if (string.IsNullOrEmpty(eventId) || eventId.IndexOf(':') >= 0)
            {
                throw new ArgumentException("An event's launch names its rewards.", nameof(eventId));
            }

            if (cards.Count == 0 || prizes.Count != cards.Count * CardPrizes)
            {
                throw new ArgumentException("Every line and every card has its prize.", nameof(prizes));
            }

            EventId = eventId;
            CardList = cards;
            Prizes = prizes;
            Grand = grand;
            Window = window;
            for (int c = 0; c < cards.Count; c++)
            {
                if (cards[c].Count != Cells)
                {
                    throw new ArgumentException("A card has a picture in every cell.", nameof(cards));
                }

                for (int i = 0; i < Cells; i++)
                {
                    _places.Add(cards[c][i], (c * Cells) + i);
                }
            }

            _rewardIds = new string[prizes.Count];
            for (int k = 0; k < prizes.Count; k++)
            {
                int line = k % CardPrizes;
                string place = line == Lines ? ".full" : (line < Side ? ".row" : ".column") + ((line % Side) + 1).ToString(CultureInfo.InvariantCulture);
                _rewardIds[k] = "event." + eventId + ".card" + ((k / CardPrizes) + 1).ToString(CultureInfo.InvariantCulture) + place;
            }
        }

        public string EventId { get; }

        private IReadOnlyList<IReadOnlyList<string>> CardList { get; }

        public int Cards => CardList.Count;

        /// <summary>All the pictures: the cells are numbered through, card after card, row by row.</summary>
        public int Total => Cards * Cells;

        public IReadOnlyList<MakeoverChest> Prizes { get; }

        public MakeoverChest Grand { get; }

        public TrailWindow Window { get; }

        /// <summary>The picture in cell <paramref name="cell"/>, by its code.</summary>
        public string Picture(int cell) => CardList[cell / Cells][cell % Cells];

        /// <summary>The cell of picture <paramref name="code"/>, or −1 when no card has it.</summary>
        public int CellOf(string code) => _places.TryGetValue(code, out int cell) ? cell : -1;

        /// <summary>The cell of a card's line <paramref name="line"/> at <paramref name="at"/> (0 to <see cref="Side"/> − 1), by its place on the card.</summary>
        public static int LineCell(int line, int at) => line < Side ? (line * Side) + at : (at * Side) + line - Side;

        /// <summary>Prize <paramref name="line"/> of card <paramref name="card"/> (<see cref="Lines"/>: the full card's).</summary>
        public static int PrizeOf(int card, int line) => (card * CardPrizes) + line;

        /// <summary>
        /// Prize <paramref name="prize"/>'s reward, the product id of its ledger entry: <c>event.&lt;launch&gt;.card1.row2</c>, <c>.card1.column3</c>,
        /// <c>.card1.full</c>.
        /// </summary>
        public string RewardId(int prize) => _rewardIds[prize];

        /// <summary>The grand prize's reward, named as every event's, so the event memories find it.</summary>
        public string GrandReward => "event." + EventId + ".grand";

        /// <summary>A reward's key: the launch, its place and the player; a start over keeps it, so a launch pays each once.</summary>
        public static string RewardKey(string rewardId, string playerId) => rewardId + ":" + playerId;
    }

    /// <summary>The bingo events' plans.</summary>
    public static class BingoPlans
    {
        /// <summary>A card's lines: 0 a booster's charge, else coins. Coins and boosters take turns, so a row and a column closed together give both. (Before the plans: static fields are made in their order.)</summary>
        private static readonly int[] LineCoins = { 25, 0, 50, 0, 0, 25, 50, 25 };

        private const int CardCoins = 250;

        /// <summary>The grand prize's avatars, one of them the player's: stand-ins from the profile until the summer has its own.</summary>
        public static readonly IReadOnlyList<string> SummerAvatars = new[] { "avatar.drop_sailor_sticker", "avatar.drop_bubble_shell_3d" };

        /// <summary>The grand prize's profile frame, the avatars shown in it.</summary>
        public const string SummerFrame = "frame.summer_fest";

        /// <summary>
        /// Summer Bingo, Summer Fest's page (<c>product/plans/album-season-scenes-2027.md</c>: 18 June to 5 July 2027). What its prizes hold is a
        /// stand-in until the owner decides, as the trail events' (<see cref="TrailPlans"/>): about as much a level as theirs, 2200 coins and 24
        /// charges in all.
        /// </summary>
        public static BingoPlan SummerFest { get; } = new BingoPlan("summer_fest_2027", SummerBingoData.Cards, Table(SummerBingoData.Cards.Length),
            new MakeoverChest(500, new BoosterGrant(2, 2, 2, 2), SummerAvatars, SummerFrame), new TrailWindow(new DateTime(2027, 6, 18), new DateTime(2027, 7, 6)));

        private static MakeoverChest[] Table(int cards)
        {
            var prizes = new MakeoverChest[cards * BingoPlan.CardPrizes];
            int booster = 0;
            for (int c = 0; c < cards; c++)
            {
                for (int line = 0; line < BingoPlan.Lines; line++)
                {
                    // The boosters in turn through all the cards, so each comes as often as the others.
                    prizes[BingoPlan.PrizeOf(c, line)] = LineCoins[line] > 0 ? Prize(LineCoins[line], -1) : Prize(0, booster++ % 4);
                }

                prizes[BingoPlan.PrizeOf(c, BingoPlan.Lines)] = Prize(CardCoins, c % 4);
            }

            return prizes;
        }

        /// <summary><paramref name="coins"/> and a charge of <paramref name="booster"/> (Return, Shuffle, Extra Slot, Bloom Burst; −1: none).</summary>
        private static MakeoverChest Prize(int coins, int booster) =>
            new MakeoverChest(coins, new BoosterGrant(booster == 2 ? 1 : 0, booster == 1 ? 1 : 0, booster == 0 ? 1 : 0, booster == 3 ? 1 : 0), Array.Empty<string>());
    }
}
