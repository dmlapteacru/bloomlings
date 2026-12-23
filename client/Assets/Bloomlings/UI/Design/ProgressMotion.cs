using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// A progress bar's fill in motion (the owner's word of 2026-12-16, "the bar's filling animated everywhere"): when what a
    /// bar shows grows, its fill runs from where it stands to the new place over <see cref="Seconds"/>, quick at first and
    /// settling, and a checkpoint counts as reached when the fill gets there (<see cref="ReachedAt"/>), so its pop and check
    /// follow the fill. The first value shows at once, and so does a smaller one (a new game). Engine-free, one a bar; the
    /// screen asks it every frame with the bar's true progress (<see cref="ProgressBarState.Progress"/>'s units).
    /// </summary>
    public sealed class ProgressMotion
    {
        /// <summary>How long the fill takes to run to a new place.</summary>
        public const float Seconds = 0.6f;

        private float _from;
        private float _to;
        private float _start = float.NegativeInfinity;
        private bool _set;

        /// <summary>Where the fill is running to.</summary>
        public float Target => _to;

        /// <summary>
        /// How long a run waits before the fill moves (0 by default): Home's bar waits for the page to show, so the player sees
        /// the wins they brought back fill it.
        /// </summary>
        public float Delay { get; set; }

        /// <summary>
        /// The progress shown at <paramref name="now"/> for the true <paramref name="target"/>: a larger target starts a run from
        /// where the fill stands; the first one and a smaller one show at once.
        /// </summary>
        public float Shown(float target, float now)
        {
            if (!_set || target < _to - 1e-5f)
            {
                _set = true;
                _from = _to = target;
                _start = float.NegativeInfinity;
                return target;
            }

            if (target > _to + 1e-5f)
            {
                float at = At(now);
                bool waiting = !float.IsNegativeInfinity(_start) && now < _start;
                _from = at;
                _to = target;
                _start = waiting ? _start : now + Delay;
            }

            return At(now);
        }

        /// <summary>
        /// When the fill reached (or reaches) <paramref name="place"/>: in the run on, the moment it gets there; negative
        /// infinity when it stood there before the run, positive infinity when the run does not get there.
        /// </summary>
        public float ReachedAt(float place)
        {
            if (!_set || place > _to + 1e-5f)
            {
                return float.PositiveInfinity;
            }

            if (place <= _from + 1e-5f || float.IsNegativeInfinity(_start))
            {
                return float.NegativeInfinity;
            }

            float share = Math.Max(0f, Math.Min(1f, (place - _from) / (_to - _from)));
            float t = 1f - (float)Math.Pow(1.0 - share, 1.0 / 3.0);
            return _start + (t * Seconds);
        }

        /// <summary>
        /// The seconds since the fill reached <paramref name="place"/> at <paramref name="now"/>, for a checkpoint's pop
        /// (<see cref="ProgressBarState.SinceReached"/>): negative before it gets there, and long past (no pop) when it stood
        /// there before this run.
        /// </summary>
        public float SinceReached(float place, float now)
        {
            float at = ReachedAt(place);
            if (float.IsPositiveInfinity(at))
            {
                return -1f;
            }

            return float.IsNegativeInfinity(at) ? 1000f : now - at;
        }

        private float At(float now)
        {
            if (float.IsNegativeInfinity(_start))
            {
                return _to;
            }

            return _from + ((_to - _from) * Eased(now - _start));
        }

        /// <summary>How far a run has come (0–1) <paramref name="since"/> seconds after it began: quick at first, settling.</summary>
        public static float Eased(float since)
        {
            float t = 1f - Math.Max(0f, Math.Min(1f, since / Seconds));
            return 1f - (t * t * t);
        }
    }
}
