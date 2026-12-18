using System;
using System.Collections.Generic;
using Bloomlings.Core.Rounds;

namespace Bloomlings.Client.Meta.Stats
{
    /// <summary>What a level's screen shows at a frame, for <see cref="RoundAttemptRecorder.Frame"/>.</summary>
    public readonly struct RoundFrame
    {
        public RoundFrame(bool paused, bool intro, bool x2, bool auto, bool blocked, bool won, bool busy = false, bool canAct = true)
        {
            Paused = paused;
            Intro = intro;
            X2 = x2;
            Auto = auto;
            Blocked = blocked;
            Won = won;
            Busy = busy;
            CanAct = canAct;
        }

        /// <summary>The rules' work or the animations are running.</summary>
        public bool Busy { get; }

        /// <summary>A command (a tap, a bridge, a channel's exit) would be taken now.</summary>
        public bool CanAct { get; }

        /// <summary>A card is open over the level (pause, Settings, the jam's card).</summary>
        public bool Paused { get; }

        /// <summary>The level's introduction card or a guided spotlight shows.</summary>
        public bool Intro { get; }

        /// <summary>The player's x2 is on (not the automatic tail's).</summary>
        public bool X2 { get; }

        /// <summary>The automatic tail plays the rest.</summary>
        public bool Auto { get; }

        /// <summary>The places jammed, or no pod can be tapped.</summary>
        public bool Blocked { get; }

        /// <summary>The rules decided the win.</summary>
        public bool Won { get; }
    }

    /// <summary>
    /// Records one attempt at a level frame by frame on a real clock in seconds that stops while the app is in the background
    /// (engine-free; the hosts feed it): the times paused, introduced, thinking, busy with a move open, waiting with none,
    /// under the automatic tail, and at x2 (of the playing time), the jams, and from
    /// the commands given the taps, the boosters by kind, the bridges and the channel's exits with the first tap's and the
    /// last command's times. A screen at rest draws no frames, so the time between two frames goes to what the earlier frame
    /// showed (a pause card left open for a minute is a paused minute, a minute of thinking a minute of play).
    /// </summary>
    public sealed class RoundAttemptRecorder
    {
        private readonly double _start;
        private double _last;
        private RoundFrame? _previous;
        private bool _blocked;
        private int _inputs;

        public RoundAttemptRecorder(RoundAttempt attempt, double now)
        {
            Attempt = attempt ?? throw new ArgumentNullException(nameof(attempt));
            _start = now;
            _last = now;
        }

        /// <summary>The attempt so far (its <see cref="RoundAttempt.Seconds"/> as of the last frame).</summary>
        public RoundAttempt Attempt { get; }

        /// <summary>A frame at <paramref name="now"/>: the time since the last frame goes where the last frame showed.</summary>
        public void Frame(double now, RoundFrame frame)
        {
            double dt = Math.Max(0.0, now - _last);
            _last = Math.Max(_last, now);
            Attempt.Seconds = Math.Max(0.0, _last - _start);
            // Before the first frame the screen counts as one at rest (the host's first frame comes at the start).
            RoundFrame was = _previous ?? default(RoundFrame);
            {
                if (was.Paused)
                {
                    Attempt.PausedSeconds += dt;
                }
                else if (was.Intro)
                {
                    Attempt.IntroSeconds += dt;
                }
                else
                {
                    if (was.Auto)
                    {
                        Attempt.AutoSeconds += dt;
                    }
                    else if (was.Busy && !was.CanAct)
                    {
                        Attempt.WaitSeconds += dt;
                    }
                    else if (was.Busy)
                    {
                        Attempt.BusySeconds += dt;
                    }
                    else
                    {
                        Attempt.ThinkSeconds += dt;
                    }

                    if (was.X2 && !was.Won && !was.Auto)
                    {
                        Attempt.X2Seconds += dt;
                    }
                }
            }

            _previous = frame;

            if (frame.Blocked && !_blocked)
            {
                Attempt.Jams++;
            }

            _blocked = frame.Blocked;
            if (frame.Won && !Attempt.WonSeconds.HasValue)
            {
                Attempt.WonSeconds = Attempt.Seconds;
            }
        }

        /// <summary>The commands given so far in this attempt (a restart starts a new attempt and a new list).</summary>
        public void Inputs(IReadOnlyList<RoundInput> inputs, double now)
        {
            if (inputs.Count == _inputs)
            {
                return;
            }

            double at = Math.Max(0.0, now - _start);
            int taps = 0, extra = 0, ret = 0, shuffle = 0, burst = 0, bridges = 0, channel = 0;
            foreach (RoundInput input in inputs)
            {
                switch (input.Type)
                {
                    case RoundInputType.Tap: taps++; break;
                    case RoundInputType.ExtraSlot: extra++; break;
                    case RoundInputType.Return: ret++; break;
                    case RoundInputType.Shuffle: shuffle++; break;
                    case RoundInputType.BloomBurst: burst++; break;
                    case RoundInputType.Bridge: bridges++; break;
                    case RoundInputType.Channel: channel++; break;
                }
            }

            if (taps > 0 && !Attempt.FirstTapSeconds.HasValue)
            {
                Attempt.FirstTapSeconds = at;
            }

            if (inputs.Count > _inputs)
            {
                Attempt.LastInputSeconds = at;
            }

            _inputs = inputs.Count;
            Attempt.Taps = taps;
            Attempt.ExtraSlot = extra;
            Attempt.Return = ret;
            Attempt.Shuffle = shuffle;
            Attempt.BloomBurst = burst;
            Attempt.Bridges = bridges;
            Attempt.Channel = channel;
        }

        /// <summary>The x2 button was pressed.</summary>
        public void X2Toggled() => Attempt.X2Toggles++;

        /// <summary>Ends the attempt: its outcome, the guided demos' free uses and whether the jam's rescue was used.</summary>
        public RoundAttempt End(RoundOutcome outcome, int demoBoosters, bool rescue)
        {
            Attempt.Outcome = outcome;
            Attempt.DemoBoosters = Math.Max(0, demoBoosters);
            Attempt.Rescue = rescue;
            return Attempt;
        }
    }
}
