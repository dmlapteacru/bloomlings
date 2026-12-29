using System;
using System.Collections.Generic;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// A piece of a challenge page's scene (<see cref="ChallengeReel"/>): its first frame and how many it has, the rows of the picture its frames hold
    /// (all, or only those that move), and whether what stands still behind them is a picture of its own.
    /// </summary>
    public sealed record ReelClip(string Name, int From, int Count, int Top, int Bottom, bool Plate);

    /// <summary>What a scene shows at a moment: a clip, and which of its frames (always a whole one: two laid over each other showed double eyes).</summary>
    public readonly struct ReelPose
    {
        public ReelPose(ReelClip clip, float frame)
        {
            Clip = clip;
            Frame = (int)Math.Max(0f, Math.Min(clip.Count - 1, frame));
        }

        public ReelClip Clip { get; }

        public int Frame { get; }

        /// <summary>The frame shown, counted through the whole reel from 0.</summary>
        public int Index => Clip.From + Frame;
    }

    /// <summary>
    /// The scene of a challenge page as the owner's video of 2026-12-29 cut into clips (<c>tools/challenges/frames.py</c>, <see cref="ChallengeReelData"/>):
    /// pictures the page streams, 24 a second. Between two events the scene is never still: a rest goes round (<see cref="Loop"/>, made to join up) or
    /// there and back (<see cref="Sway"/>), for ever. Pure functions of the seconds since a clip began.
    /// </summary>
    public sealed class ChallengeReel
    {
        /// <summary>The video's frames a second.</summary>
        public const float Fps = 24f;

        /// <summary>How much of a rest's way it takes to turn round at each end, softly.</summary>
        private const float TurnShare = 0.16f;

        private readonly string[] _names;
        private readonly Dictionary<string, string> _plates = new Dictionary<string, string>(StringComparer.Ordinal);

        public ChallengeReel(string prefix, int frames, IReadOnlyList<ReelClip> clips)
        {
            Clips = clips;
            _names = new string[frames];
            for (int i = 0; i < frames; i++)
            {
                _names[i] = prefix + "-" + (i + 1).ToString("000", System.Globalization.CultureInfo.InvariantCulture);
            }

            foreach (ReelClip clip in clips)
            {
                if (clip.Plate)
                {
                    _plates[clip.Name] = prefix + "-plate-" + clip.Name.ToLowerInvariant();
                }
            }
        }

        public IReadOnlyList<ReelClip> Clips { get; }

        public int Frames => _names.Length;

        /// <summary>Frame <paramref name="index"/>'s picture (from 0, through the whole reel).</summary>
        public string Name(int index) => _names[Math.Max(0, Math.Min(_names.Length - 1, index))];

        /// <summary>The still picture behind a clip's frames, or null when they are whole.</summary>
        public string? Plate(ReelClip clip) => _plates.TryGetValue(clip.Name, out string? name) ? name : null;

        /// <summary>The clip called <paramref name="name"/>.</summary>
        public ReelClip this[string name]
        {
            get
            {
                foreach (ReelClip clip in Clips)
                {
                    if (clip.Name == name)
                    {
                        return clip;
                    }
                }

                throw new ArgumentException("No clip " + name, nameof(name));
            }
        }

        /// <summary>How long a clip takes once through.</summary>
        public static float Seconds(ReelClip clip) => clip.Count / Fps;

        /// <summary>The clip once through at the video's pace, its last frame staying.</summary>
        public static ReelPose Once(ReelClip clip, float t) => new ReelPose(clip, (float)Math.Floor(Math.Max(0f, t) * Fps));

        /// <summary>The clip round and round at the video's pace.</summary>
        public static ReelPose Loop(ReelClip clip, float t) => new ReelPose(clip, (int)Math.Floor(Math.Max(0f, t) * Fps) % clip.Count);

        /// <summary>
        /// The clip there and back, there and back, <paramref name="fps"/> frames a second on the way, slowing into each turn. It begins at its first
        /// frame, so it follows on from the clip before it.
        /// </summary>
        public static ReelPose Sway(ReelClip clip, float t, float fps)
        {
            float way = (clip.Count - 1) / (fps * (1f - TurnShare)), u = Math.Max(0f, t) % (2f * way) / way, s = u > 1f ? 2f - u : u;
            float fast = 1f / (1f - TurnShare), x;
            if (s < TurnShare)
            {
                x = fast * s * s / (2f * TurnShare);
            }
            else if (s <= 1f - TurnShare)
            {
                x = fast * (s - (TurnShare / 2f));
            }
            else
            {
                x = 1f - (fast * (1f - s) * (1f - s) / (2f * TurnShare));
            }

            return new ReelPose(clip, (float)Math.Round(x * (clip.Count - 1)));
        }
    }
}
