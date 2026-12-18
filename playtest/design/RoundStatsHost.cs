using System;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.Stats;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The full playtest's round statistics (the owner's word of 2026-12-18): every attempt at a round level, kept in the app's
    /// data folder (<see cref="RoundStatsLog.FileName"/>, on the phone across launches until cleared). An attempt starts when a
    /// level's screen is open under no lotus and ends as won (the win shows), restarted, left (Home, a dev jump, another level)
    /// or closed (the app closed in the middle: the open attempt is written beside the log every second and recovered at the
    /// next start). Settings' dev row "Stats" shows them (<see cref="RoundStatsCard"/>) and shares the file.
    /// </summary>
    public sealed class RoundStatsHost
    {
        /// <summary>How often the attempt in play is written beside the log (app seconds).</summary>
        public const float CheckpointSeconds = 1f;

        private readonly string _folder;
        private RoundLevelScreen? _round;
        private bool _pending;
        private RoundAttemptRecorder? _recorder;
        private float _savedAt = float.NegativeInfinity;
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

            if (_pending && s != null && !app.Transitioning && !app.PreparingLevel)
            {
                _pending = false;
                Begin(s, app.Now);
            }

            if (_recorder == null || s == null)
            {
                return;
            }

            _recorder.Frame(app.Now, new RoundFrame(
                paused: app.Overlays.Count > 0,
                intro: s.Intro != null || s.Guide != null,
                x2: app.Meta.Save.Settings.Speed2x,
                auto: s.Auto,
                blocked: s.Blocked,
                won: s.Won));
            _recorder.Inputs(s.Play.Inputs, app.Now);
            if (s.Won && s.EndShownAt >= 0f)
            {
                Finish(RoundOutcome.Won);
            }
            else if (app.Now - _savedAt >= CheckpointSeconds || s.Play.Inputs.Count != _savedInputs)
            {
                _savedAt = app.Now;
                _savedInputs = s.Play.Inputs.Count;
                Write(RoundStatsLog.OpenFileName, RoundStatsLog.CsvOf(_recorder.End(RoundOutcome.Closed, s.DemoBoosterUses, s.RescueUsed)));
            }
        }

        /// <summary>The level restarts (before its rules start over): the attempt ends and the next one starts.</summary>
        public void Restarted(RoundLevelScreen s, float now)
        {
            if (s != _round)
            {
                return;
            }

            // The commands given since the last frame count too.
            _recorder?.Inputs(s.Play.Inputs, now);
            Finish(RoundOutcome.Restart);
            _pending = false;
            Begin(s, now);
        }

        /// <summary>The x2 button was pressed during the level.</summary>
        public void X2Toggled() => _recorder?.X2Toggled();

        /// <summary>Clears every attempt (the card's Clear); the attempt in play goes on.</summary>
        public void Clear()
        {
            Log.Clear();
            Delete(RoundStatsLog.FileName);
        }

        private void Begin(RoundLevelScreen s, float now)
        {
            string set = s.Browse == null ? "main" : s.Browse.Season ? "heartweek" : "event:" + s.Browse.Pack.Id;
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
            };
            _recorder = new RoundAttemptRecorder(attempt, now);
            _savedAt = float.NegativeInfinity;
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
