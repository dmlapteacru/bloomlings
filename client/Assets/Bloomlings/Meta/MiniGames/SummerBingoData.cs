using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>
    /// Summer Bingo's four cards: the level pictures of the summer series by their codes, four rows of four a card. Written by
    /// <c>tools/summer-bingo/cards.py</c>, never by hand: no row or column has two Hard levels, and all take about as long.
    /// </summary>
    public static class SummerBingoData
    {
        public static readonly IReadOnlyList<string>[] Cards =
        {
            // Beach
            new[]
            {
                "P9105", "P9130", "P9108", "P9137",
                "P9121", "P9010", "P9104", "P9005",
                "P9109", "P9107", "P9133", "P9012",
                "P9009", "P9142", "P9106", "P9110",
            },
            // Treats
            new[]
            {
                "P9103", "P9128", "P9018", "P9117",
                "P9003", "P9007", "P9102", "P9140",
                "P9144", "P9013", "P9004", "P9116",
                "P9136", "P9101", "P9126", "P9002",
            },
            // Meadow
            new[]
            {
                "P9001", "P9122", "P9113", "P9143",
                "P9139", "P9112", "P9125", "P9129",
                "P9014", "P9111", "P9127", "P9019",
                "P9141", "P9132", "P9119", "P9011",
            },
            // Festival
            new[]
            {
                "P9115", "P9138", "P9123", "P9006",
                "P9015", "P9016", "P9020", "P9134",
                "P9124", "P9008", "P9118", "P9017",
                "P9131", "P9145", "P9120", "P9114",
            },
        };
    }
}
