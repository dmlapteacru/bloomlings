using System.Collections.Generic;
using Bloomlings.Client.Services.Feedback;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The sounds of a show, each at its moment on the app's clock and once: <see cref="Next"/> every frame. Those long past (the page was away) are passed over.
    /// </summary>
    public sealed class MomentSounds
    {
        /// <summary>How early a sound sets out (a phone takes longer to sound than to show), and how late it may still be played.</summary>
        private const float Early = 0.04f, Late = 0.25f;

        private static readonly Comparer<(float At, SoundCue Cue)> ByTime = Comparer<(float At, SoundCue Cue)>.Create((a, b) => a.At.CompareTo(b.At));

        private readonly List<(float At, SoundCue Cue)> _cues = new List<(float, SoundCue)>();
        private int _played;

        public void Add(float at, SoundCue cue)
        {
            _cues.Add((at, cue));
            _cues.Sort(_played, _cues.Count - _played, ByTime);
        }

        /// <summary>The next sound due at <paramref name="now"/>.</summary>
        public bool Next(float now, out SoundCue cue)
        {
            for (; _played < _cues.Count && now + Early >= _cues[_played].At; _played++)
            {
                if (now - _cues[_played].At < Late)
                {
                    cue = _cues[_played++].Cue;
                    return true;
                }
            }

            cue = default;
            return false;
        }
    }
}
