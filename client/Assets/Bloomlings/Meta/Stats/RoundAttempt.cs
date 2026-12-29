using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Bloomlings.Client.Meta.Stats
{
    /// <summary>How an attempt at a level ended.</summary>
    public enum RoundOutcome
    {
        /// <summary>Won: the win showed.</summary>
        Won,

        /// <summary>Started over (the pause card's or the jam card's Restart).</summary>
        Restart,

        /// <summary>Left the level unfinished: Home, a dev jump, another level.</summary>
        Left,

        /// <summary>The app was closed (or killed in the background) during the attempt; recovered at the next start.</summary>
        Closed,
    }

    /// <summary>
    /// One attempt at a round level (the owner's word of 2026-12-18: "statistics of the rounds played, kept on the phone always;
    /// the time of each level from start to end, a breakdown by level; every level, also the ones not finished and played
    /// again; whether I used boosters and which, whether I used the x2 button; the level's number and whether it is Hard,
    /// Super Hard or normal"). All times are seconds on a real clock from the level's screen opening, stopped while the app is
    /// in the background (a phone call is not counted). A line of <see cref="RoundStatsLog"/>'s CSV file.
    /// </summary>
    public sealed class RoundAttempt
    {
        /// <summary>The CSV columns, in order (a later version may add columns at the end; reading goes by name).</summary>
        public static readonly IReadOnlyList<string> Columns = new[]
        {
            "started_utc", "started_local", "set", "level", "class", "picture", "board", "pods", "mechanics", "try", "outcome",
            "seconds", "active_seconds", "paused_seconds", "intro_seconds", "first_tap_s", "last_input_s", "won_s",
            "taps", "jams", "boosters", "extra_slot", "return", "shuffle", "bloom_burst", "demo_boosters", "rescue",
            "bridges", "channel", "x2_used", "x2_seconds", "x2_toggles", "auto_seconds",
            "think_seconds", "busy_seconds", "wait_seconds", "background_seconds", "session", "build",
        };

        /// <summary>When the level's screen opened, UTC and the phone's local time.</summary>
        public DateTime StartedUtc { get; set; }

        public DateTime StartedLocal { get; set; }

        /// <summary>"main" for the game's levels, a trail event's own set for its levels ("heartweek"), "event:&lt;id&gt;" for a browsed event's pictures.</summary>
        public string Set { get; set; } = "main";

        public int Level { get; set; }

        /// <summary>"normal", "hard" or "super_hard".</summary>
        public string Class { get; set; } = "normal";

        /// <summary>The level's picture code (P####), or empty.</summary>
        public string Picture { get; set; } = string.Empty;

        public int Width { get; set; }

        public int Height { get; set; }

        public int Pods { get; set; }

        /// <summary>The level's mechanics joined by '+' (hidden, links, bridge, cells, latch, canal, shutters, repair, bud, well, seed), or empty.</summary>
        public string Mechanics { get; set; } = string.Empty;

        /// <summary>Which attempt at this level of this set it is (1 the first; every earlier attempt counts, whatever its end).</summary>
        public int Try { get; set; } = 1;

        public RoundOutcome Outcome { get; set; } = RoundOutcome.Closed;

        /// <summary>From the screen opening to the win showing (or the attempt's end).</summary>
        public double Seconds { get; set; }

        /// <summary>The time a card was open over the level (pause, Settings, this card).</summary>
        public double PausedSeconds { get; set; }

        /// <summary>The time the level's introduction card or a guided spotlight showed.</summary>
        public double IntroSeconds { get; set; }

        /// <summary>The playing time: <see cref="Seconds"/> without <see cref="PausedSeconds"/> and <see cref="IntroSeconds"/>.</summary>
        public double ActiveSeconds => Math.Max(0.0, Seconds - PausedSeconds - IntroSeconds);

        /// <summary>When the first pod was tapped, or null if none was.</summary>
        public double? FirstTapSeconds { get; set; }

        /// <summary>When the last command (a tap, a booster, a bridge, a channel's exit) was given, or null.</summary>
        public double? LastInputSeconds { get; set; }

        /// <summary>When the rules decided the win (the last cube cleared), or null.</summary>
        public double? WonSeconds { get; set; }

        public int Taps { get; set; }

        /// <summary>How often the places jammed (or no pod could be tapped).</summary>
        public int Jams { get; set; }

        public int ExtraSlot { get; set; }

        public int Return { get; set; }

        public int Shuffle { get; set; }

        public int BloomBurst { get; set; }

        /// <summary>All booster uses (the four above, guided demos and the jam's rescue included).</summary>
        public int Boosters => ExtraSlot + Return + Shuffle + BloomBurst;

        /// <summary>Of them, the guided demos' free uses.</summary>
        public int DemoBoosters { get; set; }

        /// <summary>Whether the jam's free rescue was used (one of the boosters too).</summary>
        public bool Rescue { get; set; }

        public int Bridges { get; set; }

        /// <summary>How often a water channel's exit was chosen.</summary>
        public int Channel { get; set; }

        /// <summary>Whether x2 was on for some of the attempt (<see cref="X2Seconds"/> over 0).</summary>
        public bool X2Used => X2Seconds > 0.0;

        /// <summary>The time the level ran at x2 by the player's button (not the automatic tail).</summary>
        public double X2Seconds { get; set; }

        /// <summary>How often the x2 button was pressed during the attempt.</summary>
        public int X2Toggles { get; set; }

        /// <summary>The time the automatic tail played the rest (every column empty).</summary>
        public double AutoSeconds { get; set; }

        /// <summary>
        /// The playing time split by what the board did (the owner's plan of 2026-12-18, §6 "the structure of time"): nothing
        /// running, the player to move (thinking); the rules or the animations running with a move open (a tap could go in);
        /// running with no move open (a forced wait). With <see cref="AutoSeconds"/> they make <see cref="ActiveSeconds"/>.
        /// </summary>
        public double ThinkSeconds { get; set; }

        public double BusySeconds { get; set; }

        public double WaitSeconds { get; set; }

        /// <summary>The time the app spent in the background during the attempt (not in <see cref="Seconds"/>).</summary>
        public double BackgroundSeconds { get; set; }

        /// <summary>The app launch the attempt was played in (its start, UTC, "yyyyMMddTHHmmssZ").</summary>
        public string Session { get; set; } = string.Empty;

        /// <summary>The app's build (the APK's version code and install time), or empty.</summary>
        public string Build { get; set; } = string.Empty;

        /// <summary>The outcome's name in the file.</summary>
        public static string OutcomeName(RoundOutcome outcome) => outcome switch
        {
            RoundOutcome.Won => "won",
            RoundOutcome.Restart => "restart",
            RoundOutcome.Left => "left",
            _ => "closed",
        };

        /// <summary>The CSV header line.</summary>
        public static string Header => string.Join(",", Columns);

        /// <summary>The attempt as a CSV line (no field holds a comma, a quote or a line break).</summary>
        public string ToCsv()
        {
            string[] values =
            {
                StartedUtc.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture),
                StartedLocal.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                Clean(Set), Int(Level), Clean(Class), Clean(Picture), Int(Width) + "x" + Int(Height), Int(Pods), Clean(Mechanics),
                Int(Try), OutcomeName(Outcome),
                Sec(Seconds), Sec(ActiveSeconds), Sec(PausedSeconds), Sec(IntroSeconds),
                Opt(FirstTapSeconds), Opt(LastInputSeconds), Opt(WonSeconds),
                Int(Taps), Int(Jams), Int(Boosters), Int(ExtraSlot), Int(Return), Int(Shuffle), Int(BloomBurst), Int(DemoBoosters),
                Rescue ? "1" : "0", Int(Bridges), Int(Channel), X2Used ? "1" : "0", Sec(X2Seconds), Int(X2Toggles), Sec(AutoSeconds),
                Sec(ThinkSeconds), Sec(BusySeconds), Sec(WaitSeconds), Sec(BackgroundSeconds), Clean(Session), Clean(Build),
            };
            return string.Join(",", values);
        }

        /// <summary>
        /// Reads a CSV line with <paramref name="header"/>'s columns (by name, so a file of another version reads too), or
        /// null when the line is not an attempt.
        /// </summary>
        public static RoundAttempt? Parse(string line, IReadOnlyList<string> header)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                return null;
            }

            string[] cells = line.Trim().Split(',');
            var at = new Dictionary<string, string>(StringComparer.Ordinal);
            for (int i = 0; i < header.Count && i < cells.Length; i++)
            {
                at[header[i]] = cells[i];
            }

            string Get(string name) => at.TryGetValue(name, out string? v) ? v : string.Empty;
            if (!int.TryParse(Get("level"), NumberStyles.Integer, CultureInfo.InvariantCulture, out int level) ||
                !DateTime.TryParse(Get("started_utc"), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out DateTime utc))
            {
                return null;
            }

            DateTime.TryParse(Get("started_local"), CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime local);
            string[] board = Get("board").Split('x');
            var a = new RoundAttempt
            {
                StartedUtc = DateTime.SpecifyKind(utc, DateTimeKind.Utc),
                StartedLocal = local,
                Set = Get("set").Length > 0 ? Get("set") : "main",
                Level = level,
                Class = Get("class").Length > 0 ? Get("class") : "normal",
                Picture = Get("picture"),
                Width = board.Length == 2 ? ReadInt(board[0]) : 0,
                Height = board.Length == 2 ? ReadInt(board[1]) : 0,
                Pods = ReadInt(Get("pods")),
                Mechanics = Get("mechanics"),
                Try = Math.Max(1, ReadInt(Get("try"))),
                Outcome = Get("outcome") switch { "won" => RoundOutcome.Won, "restart" => RoundOutcome.Restart, "left" => RoundOutcome.Left, _ => RoundOutcome.Closed },
                Seconds = ReadDouble(Get("seconds")),
                PausedSeconds = ReadDouble(Get("paused_seconds")),
                IntroSeconds = ReadDouble(Get("intro_seconds")),
                FirstTapSeconds = ReadOpt(Get("first_tap_s")),
                LastInputSeconds = ReadOpt(Get("last_input_s")),
                WonSeconds = ReadOpt(Get("won_s")),
                Taps = ReadInt(Get("taps")),
                Jams = ReadInt(Get("jams")),
                ExtraSlot = ReadInt(Get("extra_slot")),
                Return = ReadInt(Get("return")),
                Shuffle = ReadInt(Get("shuffle")),
                BloomBurst = ReadInt(Get("bloom_burst")),
                DemoBoosters = ReadInt(Get("demo_boosters")),
                Rescue = Get("rescue") == "1",
                Bridges = ReadInt(Get("bridges")),
                Channel = ReadInt(Get("channel")),
                X2Seconds = ReadDouble(Get("x2_seconds")),
                X2Toggles = ReadInt(Get("x2_toggles")),
                AutoSeconds = ReadDouble(Get("auto_seconds")),
                ThinkSeconds = ReadDouble(Get("think_seconds")),
                BusySeconds = ReadDouble(Get("busy_seconds")),
                WaitSeconds = ReadDouble(Get("wait_seconds")),
                BackgroundSeconds = ReadDouble(Get("background_seconds")),
                Session = Get("session"),
                Build = Get("build"),
            };
            return a;
        }

        /// <summary>A time as "m:ss" (or "h:mm:ss").</summary>
        public static string Clock(double seconds)
        {
            var t = TimeSpan.FromSeconds(Math.Max(0.0, Math.Round(seconds)));
            return t.TotalHours >= 1.0
                ? ((int)t.TotalHours).ToString(CultureInfo.InvariantCulture) + ":" + t.Minutes.ToString("00", CultureInfo.InvariantCulture) + ":" + t.Seconds.ToString("00", CultureInfo.InvariantCulture)
                : ((int)t.TotalMinutes).ToString(CultureInfo.InvariantCulture) + ":" + t.Seconds.ToString("00", CultureInfo.InvariantCulture);
        }

        private static string Int(int v) => v.ToString(CultureInfo.InvariantCulture);

        private static string Sec(double v) => Math.Round(Math.Max(0.0, v), 2).ToString("0.##", CultureInfo.InvariantCulture);

        private static string Opt(double? v) => v.HasValue ? Sec(v.Value) : string.Empty;

        private static string Clean(string s)
        {
            var b = new StringBuilder(s.Length);
            foreach (char c in s)
            {
                b.Append(c == ',' || c == '"' || c == '\n' || c == '\r' ? ' ' : c);
            }

            return b.ToString();
        }

        private static int ReadInt(string s) => int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v) ? v : 0;

        private static double ReadDouble(string s) => double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) ? v : 0.0;

        private static double? ReadOpt(string s) => s.Length > 0 && double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) ? v : (double?)null;
    }
}
