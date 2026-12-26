using System;
using System.Collections.Generic;
using System.Globalization;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>
    /// A bingo event's state: which pictures are won, which of them the page has shown, the card last looked at, and, once every card is full, the right to the
    /// grand prize with its contents (<see cref="EventGrand"/>). It belongs to one player: another profile's file is never taken over
    /// (<see cref="For"/>), or a new profile would be paid every line again. Saved as lines (<see cref="Format"/>, <see cref="Parse"/>), the
    /// pictures by their codes. Engine-free.
    /// </summary>
    public sealed class BingoGame
    {
        private readonly bool[] _won, _seen;

        public BingoGame(BingoPlan plan, string player)
        {
            Plan = plan;
            Player = player;
            _won = new bool[plan.Total];
            _seen = new bool[plan.Total];
        }

        public BingoPlan Plan { get; }

        /// <summary>The player it belongs to (the save's local id).</summary>
        public string Player { get; }

        /// <summary>The prototype's start overs so far, plus one.</summary>
        public int Run { get; private set; } = 1;

        /// <summary>The card the page opens on: the one last looked at.</summary>
        public int Card { get; private set; }

        public EventGrand Grand { get; } = new EventGrand();

        /// <summary>The state for <paramref name="player"/>: this one when it is theirs, else a fresh one.</summary>
        public BingoGame For(string player) => Player == player ? this : new BingoGame(Plan, player);

        /// <summary>Whether the picture in <paramref name="cell"/> is won, and whether the page has shown it so.</summary>
        public bool Won(int cell) => _won[cell];

        public bool Seen(int cell) => _seen[cell];

        /// <summary>Whether a win waits to be shown.</summary>
        public bool Unseen => FirstUnseen >= 0;

        /// <summary>The first picture won and not shown yet (−1: none).</summary>
        public int FirstUnseen
        {
            get
            {
                for (int i = 0; i < _won.Length; i++)
                {
                    if (_won[i] && !_seen[i])
                    {
                        return i;
                    }
                }

                return -1;
            }
        }

        /// <summary>The pictures won on <paramref name="card"/>; with <paramref name="shown"/> only those the page has shown.</summary>
        public int Count(int card, bool shown = false)
        {
            int n = 0;
            for (int i = card * BingoPlan.Cells; i < (card + 1) * BingoPlan.Cells; i++)
            {
                n += (shown ? _seen[i] : _won[i]) ? 1 : 0;
            }

            return n;
        }

        /// <summary>All the pictures won.</summary>
        public int Wins
        {
            get
            {
                int n = 0;
                foreach (bool won in _won)
                {
                    n += won ? 1 : 0;
                }

                return n;
            }
        }

        /// <summary>Whether every picture is won.</summary>
        public bool Done => Wins == Plan.Total;

        /// <summary>The pictures of line <paramref name="line"/> on <paramref name="card"/> won so far; with <paramref name="shown"/> only those shown.</summary>
        public int LineCount(int card, int line, bool shown = false)
        {
            int n = 0;
            for (int at = 0; at < BingoPlan.Side; at++)
            {
                int cell = (card * BingoPlan.Cells) + BingoPlan.LineCell(line, at);
                n += (shown ? _seen[cell] : _won[cell]) ? 1 : 0;
            }

            return n;
        }

        /// <summary>Whether prize <paramref name="prize"/> is won: its line, or its whole card; with <paramref name="shown"/> as far as the page has shown the wins.</summary>
        public bool Reached(int prize, bool shown = false)
        {
            int card = prize / BingoPlan.CardPrizes, line = prize % BingoPlan.CardPrizes;
            return line == BingoPlan.Lines ? Count(card, shown) == BingoPlan.Cells : LineCount(card, line, shown) == BingoPlan.Side;
        }

        /// <summary>The picture in <paramref name="cell"/> won: counted once. The last one gives the right to the grand prize.</summary>
        public bool Win(int cell)
        {
            if (cell < 0 || cell >= _won.Length || _won[cell])
            {
                return false;
            }

            _won[cell] = true;
            if (Done)
            {
                Grand.Give(Plan.Grand);
            }

            return true;
        }

        /// <summary>The page has shown every win.</summary>
        public void MarkSeen() => Array.Copy(_won, _seen, _won.Length);

        /// <summary>The player looks at <paramref name="card"/>; true when it is another than before.</summary>
        public bool Look(int card)
        {
            int next = Math.Max(0, Math.Min(Plan.Cards - 1, card));
            if (next == Card)
            {
                return false;
            }

            Card = next;
            return true;
        }

        /// <summary>
        /// The picture to play for a player who does not want to choose: on <paramref name="card"/>, or on the next one that has any left, the one that closes the
        /// most lines, then the one whose lines are the fullest, then the first (−1 once all are won).
        /// </summary>
        public int Suggest(int card)
        {
            for (int c = 0; c < Plan.Cards; c++)
            {
                int on = (card + c) % Plan.Cards, best = -1, most = -1;
                for (int i = 0; i < BingoPlan.Cells; i++)
                {
                    int cell = (on * BingoPlan.Cells) + i;
                    if (_won[cell])
                    {
                        continue;
                    }

                    int row = LineCount(on, i / BingoPlan.Side), column = LineCount(on, BingoPlan.Side + (i % BingoPlan.Side)), full = BingoPlan.Side - 1;
                    int worth = (100 * ((row == full ? 1 : 0) + (column == full ? 1 : 0))) + (10 * Math.Max(row, column)) + row + column;
                    if (worth > most)
                    {
                        (best, most) = (cell, worth);
                    }
                }

                if (best >= 0)
                {
                    return best;
                }
            }

            return -1;
        }

        /// <summary>
        /// A draw for a player who does not want to choose (the owner, 2026-12-26: "a short randomizer"): the pictures of <paramref name="card"/> that light up one after another, <paramref name="steps"/> of them,
        /// the last the one to play, any of the card's pictures left as likely as another; never the same twice running, nor ending on <paramref name="last"/> (the draw before) while there is another.
        /// One picture left: it alone; none: empty. <paramref name="dice"/> gives a number under the one asked.
        /// </summary>
        public IReadOnlyList<int> Draw(int card, int steps, Func<int, int> dice, int last = -1)
        {
            var left = new List<int>();
            for (int i = card * BingoPlan.Cells; i < (card + 1) * BingoPlan.Cells; i++)
            {
                if (!_won[i])
                {
                    left.Add(i);
                }
            }

            if (left.Count <= 1)
            {
                return left;
            }

            var lit = new int[Math.Max(1, steps)];
            int after = last, later = -1;
            for (int k = lit.Length - 1; k >= 0; k--)
            {
                int next;
                do
                {
                    next = left[dice(left.Count)];
                }
                while (next == after || (next == later && left.Count > 2));

                lit[k] = next;
                (after, later) = (next, k == lit.Length - 1 ? -1 : after);
            }

            return lit;
        }

        /// <summary>
        /// The first card after <paramref name="card"/> that has pictures left, going round (−1: none).
        /// </summary>
        public int NextOpen(int card)
        {
            for (int c = 1; c <= Plan.Cards; c++)
            {
                int on = (card + c) % Plan.Cards;
                if (Count(on) < BingoPlan.Cells)
                {
                    return on;
                }
            }

            return -1;
        }

        /// <summary>A tap on the waiting grand prize: open from now on (its last win was shown).</summary>
        public bool Open()
        {
            if (!Grand.Open())
            {
                return false;
            }

            MarkSeen();
            return true;
        }

        /// <summary>
        /// The prototype's start over: every card empty, the next run. Refused while the grand prize waits (its right would be lost); the reward keys
        /// stay the launch's, so nothing is ever paid twice.
        /// </summary>
        public bool Restart()
        {
            if (Grand.Waiting)
            {
                return false;
            }

            Run++;
            Array.Clear(_won, 0, _won.Length);
            Array.Clear(_seen, 0, _seen.Length);
            Card = 0;
            Grand.Clear();
            return true;
        }

        private const string PlayerKey = "player=", RunKey = "run=", WonKey = "won=", UnseenKey = "unseen=", CardKey = "card=";

        /// <summary>The state as lines: <c>unseen=</c> only while a win waits to be shown, the grand prize's only once it is the player's.</summary>
        public string[] Format()
        {
            var lines = new List<string> { PlayerKey + Player, RunKey + Run.ToString(CultureInfo.InvariantCulture), CardKey + (Card + 1).ToString(CultureInfo.InvariantCulture), WonKey + Codes(shown: null) };
            if (Unseen)
            {
                lines.Add(UnseenKey + Codes(shown: false));
            }

            Grand.Format(lines);
            return lines.ToArray();
        }

        private string Codes(bool? shown)
        {
            var codes = new List<string>();
            for (int i = 0; i < _won.Length; i++)
            {
                if (_won[i] && (shown == null || _seen[i] == shown))
                {
                    codes.Add(Plan.Picture(i));
                }
            }

            return string.Join(",", codes);
        }

        /// <summary>
        /// The state written as <paramref name="lines"/>, or null when they hold none (no <c>won=</c>: then the backup is read). A code no card has is
        /// passed over; the grand prize is the player's whenever every picture is won, also when its line is lost.
        /// </summary>
        public static BingoGame? Parse(BingoPlan plan, IReadOnlyList<string>? lines)
        {
            if (lines == null)
            {
                return null;
            }

            string player = string.Empty;
            string? won = null, unseen = null;
            int run = 1, card = 1;
            var grand = new List<string>();
            foreach (string raw in lines)
            {
                string line = raw.Trim();
                if (EventLines.Value(line, PlayerKey) is string id)
                {
                    player = id;
                }
                else if (EventLines.Value(line, RunKey) is string runs)
                {
                    run = EventLines.Number(runs) is int n && n > 0 ? n : 1;
                }
                else if (EventLines.Value(line, CardKey) is string on)
                {
                    card = EventLines.Number(on) ?? 1;
                }
                else if (EventLines.Value(line, WonKey) is string codes)
                {
                    won = codes;
                }
                else if (EventLines.Value(line, UnseenKey) is string waiting)
                {
                    unseen = waiting;
                }
                else
                {
                    grand.Add(line);
                }
            }

            if (won == null)
            {
                return null;
            }

            var game = new BingoGame(plan, player) { Run = run };
            foreach (int cell in Places(plan, won))
            {
                game._won[cell] = true;
                game._seen[cell] = true;
            }

            foreach (int cell in Places(plan, unseen))
            {
                game._seen[cell] = false;
            }

            game.Look(card - 1);
            foreach (string line in grand)
            {
                game.Grand.Read(line);
            }

            game.Grand.Settle(game.Done, plan.Grand);
            if (game.Grand.State == MakeoverFinale.Opened || game.Grand.State == MakeoverFinale.Completed)
            {
                // It is opened only after its last win was shown (Open), whatever the lines say.
                game.MarkSeen();
            }

            return game;
        }

        private static IEnumerable<int> Places(BingoPlan plan, string? codes)
        {
            foreach (string code in (codes ?? string.Empty).Split(','))
            {
                int cell = plan.CellOf(code.Trim());
                if (cell >= 0)
                {
                    yield return cell;
                }
            }
        }
    }
}
