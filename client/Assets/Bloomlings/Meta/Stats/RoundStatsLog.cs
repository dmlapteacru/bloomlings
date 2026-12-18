using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Bloomlings.Core.Rounds;

namespace Bloomlings.Client.Meta.Stats
{
    /// <summary>The totals over the log (the stats card's summary).</summary>
    public readonly struct RoundStatsSummary
    {
        public RoundStatsSummary(int attempts, int wins, int levelsWon, int firstTryWins, double seconds, double activeSeconds, int boosters, int x2Attempts)
        {
            Attempts = attempts;
            Wins = wins;
            LevelsWon = levelsWon;
            FirstTryWins = firstTryWins;
            Seconds = seconds;
            ActiveSeconds = activeSeconds;
            Boosters = boosters;
            X2Attempts = x2Attempts;
        }

        public int Attempts { get; }

        public int Wins { get; }

        /// <summary>Distinct levels won (by set and number).</summary>
        public int LevelsWon { get; }

        /// <summary>Wins on an attempt's first try.</summary>
        public int FirstTryWins { get; }

        public double Seconds { get; }

        public double ActiveSeconds { get; }

        public int Boosters { get; }

        /// <summary>Attempts with x2 on for some of the time.</summary>
        public int X2Attempts { get; }
    }

    /// <summary>
    /// Every attempt at a round level, oldest first: the file <see cref="FileName"/> in the app's data folder (a CSV with a
    /// header, one line an attempt, appended as each ends), so it stays on the phone across launches until cleared. The
    /// attempt in play is kept beside it in <see cref="OpenFileName"/> and recovered as <see cref="RoundOutcome.Closed"/> at
    /// the next start when the app was closed in the middle. Engine-free.
    /// </summary>
    public sealed class RoundStatsLog
    {
        public const string FileName = "round-stats.csv";

        public const string OpenFileName = "round-stats-open.csv";

        private readonly List<RoundAttempt> _attempts = new List<RoundAttempt>();

        public IReadOnlyList<RoundAttempt> Attempts => _attempts;

        /// <summary>Reads a file's text (null or empty: no attempts); lines that are not attempts are skipped.</summary>
        public static RoundStatsLog Parse(string? text)
        {
            var log = new RoundStatsLog();
            log.AddAll(text);
            return log;
        }

        /// <summary>Whether <paramref name="text"/> starts with this version's header (else the file is to be rewritten).</summary>
        public static bool IsCurrent(string? text) =>
            text != null && text.Replace("\r", string.Empty).Split('\n')[0].Trim() == RoundAttempt.Header;

        /// <summary>Adds the attempts of a file's text (the recovered open attempt's).</summary>
        public void AddAll(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return;
            }

            string[] lines = text!.Replace("\r", string.Empty).Split('\n');
            string[] header = lines[0].Trim().Split(',');
            for (int i = 1; i < lines.Length; i++)
            {
                RoundAttempt? a = RoundAttempt.Parse(lines[i], header);
                if (a != null)
                {
                    _attempts.Add(a);
                }
            }
        }

        public void Add(RoundAttempt attempt) => _attempts.Add(attempt);

        public void Clear() => _attempts.Clear();

        /// <summary>The next attempt's number at <paramref name="level"/> of <paramref name="set"/>.</summary>
        public int NextTry(string set, int level) => _attempts.Count(a => a.Level == level && a.Set == set) + 1;

        /// <summary>The whole file: the header and every attempt.</summary>
        public string Csv()
        {
            var b = new StringBuilder();
            b.Append(RoundAttempt.Header).Append('\n');
            foreach (RoundAttempt a in _attempts)
            {
                b.Append(a.ToCsv()).Append('\n');
            }

            return b.ToString();
        }

        /// <summary>A file of one attempt (the open attempt's).</summary>
        public static string CsvOf(RoundAttempt attempt) => RoundAttempt.Header + "\n" + attempt.ToCsv() + "\n";

        public RoundStatsSummary Summary()
        {
            List<RoundAttempt> wins = _attempts.Where(a => a.Outcome == RoundOutcome.Won).ToList();
            return new RoundStatsSummary(
                _attempts.Count,
                wins.Count,
                wins.Select(a => a.Set + "#" + a.Level).Distinct().Count(),
                wins.Count(a => a.Try == 1),
                _attempts.Sum(a => a.Seconds),
                _attempts.Sum(a => a.ActiveSeconds),
                _attempts.Sum(a => a.Boosters),
                _attempts.Count(a => a.X2Used));
        }

        /// <summary>The class's file name for the rules' class.</summary>
        public static string ClassOf(RoundClass c) => c switch
        {
            RoundClass.Hard => "hard",
            RoundClass.SuperHard => "super_hard",
            _ => "normal",
        };
    }
}
