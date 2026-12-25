using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.Stats;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The full playtest's round statistics (the owner's word of 2026-12-18): every attempt at a round level, kept in the app's
    /// data folder (<see cref="RoundStatsLog.FileName"/>, on the phone across launches until cleared). An attempt starts when a
    /// level's screen is open under no loading and ends as won (the win shows), restarted, left (Home, a dev jump, another level)
    /// or closed (the app closed in the middle: the open attempt is written beside the log every second and when the app goes
    /// to the background, and recovered at the next start). Its times run on a real monotonic clock (<see cref="Clock"/>; the
    /// app's own clock gains at most 0.1 s a frame, and a level at rest draws no frames), stopped while the app is in the
    /// background (<see cref="Suspend"/>, <see cref="Resume"/>). Settings' "Stats" beside Privacy policy shows them
    /// (<see cref="RoundStatsCard"/>) and shares the file.
    /// </summary>
    public sealed class RoundStatsHost
    {
        /// <summary>How often the attempt in play is written beside the log (app seconds).</summary>
        public const float CheckpointSeconds = 1f;

        private readonly string _folder;
        private readonly Stopwatch _watch = Stopwatch.StartNew();
        private double _away;
        private double _suspendedAt = -1.0;
        private RoundLevelScreen? _round;
        private bool _pending;
        private RoundAttemptRecorder? _recorder;
        private double _savedAt = double.NegativeInfinity;
        private int _savedInputs = -1;

        public RoundStatsHost(string folder)
        {
            _folder = folder;
            string? text = Read(RoundStatsLog.FileName);
            Log = RoundStatsLog.Parse(text);
            bool rewrite = text != null && !RoundStatsLog.IsCurrent(text);
            string? open = Read(RoundStatsLog.OpenFileName);
            if (open != null)
            {
                // The app closed during an attempt: it counts as closed.
                int before = Log.Attempts.Count;
                Log.AddAll(open);
                foreach (RoundAttempt a in Log.Attempts.Skip(before))
                {
                    a.Outcome = RoundOutcome.Closed;
                    Append(a);
                }

                Delete(RoundStatsLog.OpenFileName);
            }

            if (rewrite)
            {
                Write(RoundStatsLog.FileName, Log.Csv());
            }
        }

        /// <summary>Every attempt so far, oldest first.</summary>
        public RoundStatsLog Log { get; }

        /// <summary>The real clock in seconds (a monotonic stopwatch; the preview sets the app's simulated clock).</summary>
        public Func<double>? Clock { get; set; }

        /// <summary>This launch (its start, UTC): every attempt of it carries it.</summary>
        public string Session { get; } = DateTime.UtcNow.ToString("yyyyMMddTHHmmssZ", System.Globalization.CultureInfo.InvariantCulture);

        /// <summary>The app's build (the APK sets its version code and install time).</summary>
        public string Build { get; set; } = string.Empty;

        /// <summary>The statistics' time now: the clock without the time spent in the background.</summary>
        public double Now => (_suspendedAt >= 0.0 ? _suspendedAt : Raw) - _away;

        private double Raw => Clock?.Invoke() ?? _watch.Elapsed.TotalSeconds;

        /// <summary>The app goes to the background: the clock stops and the attempt in play is written beside the log.</summary>
        public void Suspend()
        {
            if (_suspendedAt >= 0.0)
            {
                return;
            }

            if (_recorder != null && _round != null)
            {
                _recorder.Frame(Now, Frame(_round, paused: true));
                Checkpoint(_round);
            }

            _suspendedAt = Raw;
        }

        /// <summary>The app is back: the clock runs on from where it stopped.</summary>
        public void Resume()
        {
            if (_suspendedAt < 0.0)
            {
                return;
            }

            double away = Math.Max(0.0, Raw - _suspendedAt);
            _away += away;
            _suspendedAt = -1.0;
            if (_recorder != null)
            {
                _recorder.Attempt.BackgroundSeconds += away;
            }
        }

        /// <summary>Told of every attempt that ended (written to the log), whatever its outcome.</summary>
        public Action<RoundAttempt>? Ended { get; set; }

        /// <summary>The attempt in play, or null.</summary>
        public RoundAttempt? Current => _recorder?.Attempt;

        /// <summary>The whole file's text (the share).</summary>
        public string Csv() => Log.Csv();

        /// <summary>Follows the app at a frame: a level's screen opening starts an attempt, its leaving ends one, a win ends it.</summary>
        public void Observe(DesignApp app)
        {
            RoundLevelScreen? s = app.Screen == Screen.RoundLevel ? app.Round : null;
            if (s != _round)
            {
                Finish(RoundOutcome.Left);
                _round = s;
                _pending = s != null;
            }

            double now = Now;
            if (_pending && s != null && !app.Transitioning && !app.PreparingLevel)
            {
                _pending = false;
                Begin(s, now);
            }

            if (_recorder == null || s == null)
            {
                return;
            }

            _recorder.Frame(now, Frame(s, paused: app.Overlays.Count > 0 || (s.EndShownAt >= 0f && !s.Won)));
            _recorder.Inputs(s.Play.Inputs, now);
            if (s.Won && s.EndShownAt >= 0f)
            {
                Finish(RoundOutcome.Won);
            }
            else if (now - _savedAt >= CheckpointSeconds || s.Play.Inputs.Count != _savedInputs)
            {
                Checkpoint(s);
            }
        }

        /// <summary>The level restarts (before its rules start over): the attempt ends and the next one starts.</summary>
        public void Restarted(RoundLevelScreen s)
        {
            if (s != _round)
            {
                return;
            }

            // The commands given since the last frame count too.
            double now = Now;
            _recorder?.Inputs(s.Play.Inputs, now);
            Finish(RoundOutcome.Restart);
            _pending = false;
            Begin(s, now);
        }

        /// <summary>What the level's screen shows now (whether a move is open is asked only while something runs).</summary>
        private static RoundFrame Frame(RoundLevelScreen s, bool paused)
        {
            bool busy = s.Play.Timeline.Pending || s.Animator.Busy;
            bool canAct = !s.Won && !s.Blocked && (!busy || s.Play.Timeline.Legal().Count > 0);
            return new RoundFrame(
                paused: paused,
                intro: s.Intro != null || s.Guide != null,
                x2: s.Meta.Save.Settings.Speed2x,
                auto: s.Auto,
                blocked: s.Blocked,
                won: s.Won,
                busy: busy,
                canAct: canAct);
        }

        /// <summary>Writes the attempt in play beside the log (recovered as closed if the app does not come back).</summary>
        private void Checkpoint(RoundLevelScreen s)
        {
            if (_recorder == null)
            {
                return;
            }

            _savedAt = Now;
            _savedInputs = s.Play.Inputs.Count;
            Write(RoundStatsLog.OpenFileName, RoundStatsLog.CsvOf(_recorder.End(RoundOutcome.Closed, s.DemoBoosterUses, s.RescueUsed)));
        }

        /// <summary>The x2 button was pressed during the level.</summary>
        public void X2Toggled() => _recorder?.X2Toggled();

        /// <summary>Clears every attempt (the card's Clear); the attempt in play goes on.</summary>
        public void Clear()
        {
            Log.Clear();
            Delete(RoundStatsLog.FileName);
        }

        private void Begin(RoundLevelScreen s, double now)
        {
            string set = s.Browse == null ? "main" : s.Browse.Trail?.Event.StatsSet ?? "event:" + s.Browse.Pack.Id;
            var attempt = new RoundAttempt
            {
                StartedUtc = DateTime.UtcNow,
                StartedLocal = DateTime.Now,
                Set = set,
                Level = s.Level,
                Class = RoundStatsLog.ClassOf(s.Round.Class),
                Picture = s.Round.PictureId ?? string.Empty,
                Width = s.PictureSize.Width,
                Height = s.PictureSize.Height,
                Pods = s.Round.Pods.Count,
                Mechanics = string.Join("+", s.Round.Mechanics),
                Try = Log.NextTry(set, s.Level),
                Session = Session,
                Build = Build,
            };
            _recorder = new RoundAttemptRecorder(attempt, now);
            _savedAt = double.NegativeInfinity;
            _savedInputs = -1;
        }

        private void Finish(RoundOutcome outcome)
        {
            if (_recorder == null)
            {
                return;
            }

            RoundAttempt a = _recorder.End(outcome, _round?.DemoBoosterUses ?? 0, _round?.RescueUsed ?? false);
            _recorder = null;
            Log.Add(a);
            Append(a);
            Delete(RoundStatsLog.OpenFileName);
            Ended?.Invoke(a);
        }

        private void Append(RoundAttempt a)
        {
            try
            {
                string path = Path.Combine(_folder, RoundStatsLog.FileName);
                if (!File.Exists(path))
                {
                    File.WriteAllText(path, RoundAttempt.Header + "\n");
                }

                File.AppendAllText(path, a.ToCsv() + "\n");
            }
            catch (IOException)
            {
                // A full or missing folder: the attempt stays in memory for this launch.
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        private string? Read(string name)
        {
            try
            {
                string path = Path.Combine(_folder, name);
                return File.Exists(path) ? File.ReadAllText(path) : null;
            }
            catch (IOException)
            {
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return null;
            }
        }

        private void Write(string name, string text)
        {
            try
            {
                Directory.CreateDirectory(_folder);
                File.WriteAllText(Path.Combine(_folder, name), text);
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        private void Delete(string name)
        {
            try
            {
                File.Delete(Path.Combine(_folder, name));
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}
