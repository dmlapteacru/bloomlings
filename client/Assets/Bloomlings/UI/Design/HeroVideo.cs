using System;
using System.Collections.Generic;
using Bloomlings.Core.Variants;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// What a hero's video look plays: its idle and the actions the player picks on Home. A skin take of the owner's rule of
    /// 2026-12-17 (product/design/Bloomlings-home-heroes-and-animations-v3.md) holds Idle, Special and Joy, in that order.
    /// </summary>
    public enum HeroVideoAction
    {
        Idle,
        Jump,
        Heart,

        /// <summary>The skin's own act (02 Special), picked by the player.</summary>
        Special,

        /// <summary>The hero's joy (03 Joy), picked by the player, and played once on the win screen.</summary>
        Joy,

        /// <summary>A wave: the 3D-model Sprig's extra clip (the owner's comparison of 2026-12-22), picked by the player.</summary>
        Wave,
    }

    /// <summary>
    /// One frame of a hero's video look (the owner's recording keyed out, <c>tools/heroanim/import-hero-video.mjs</c>):
    /// its picture's name and where the cropped picture lies in the recording's frame, in the imported frame's pixels.
    /// </summary>
    public readonly struct HeroVideoFrame
    {
        public HeroVideoFrame(string name, int x, int y, int width, int height)
        {
            Name = name;
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public string Name { get; }

        public int X { get; }

        public int Y { get; }

        public int Width { get; }

        public int Height { get; }
    }

    /// <summary>
    /// A clip of a video look: its frames and, for an action, the idle frame it ends on (<see cref="ReturnAt"/>; -1 for the
    /// idle loop), so the idle goes on from the pose the action came back to.
    /// </summary>
    public sealed class HeroVideoClip
    {
        public HeroVideoClip(HeroVideoAction action, int returnAt, HeroVideoFrame[] frames, float fadeIn = 0f, float fadeOut = 0f)
        {
            Action = action;
            ReturnAt = returnAt;
            Frames = frames;
            FadeIn = fadeIn;
            FadeOut = fadeOut;
        }

        /// <summary>
        /// How long the switch into the clip fades, in seconds, when its first frame is not the look's pose (a take that left
        /// its pose between two actions); 0: the player's own fade.
        /// </summary>
        public float FadeIn { get; }

        /// <summary>How long the switch out of the clip fades when its last frame is not the pose; 0: the player's own fade.</summary>
        public float FadeOut { get; }

        public HeroVideoAction Action { get; }

        public int ReturnAt { get; }

        public IReadOnlyList<HeroVideoFrame> Frames { get; }
    }

    /// <summary>
    /// A hero's video look (the owner's pilot of 2026-12-09, product/previews/hero-video-pilot-2026-12-09): one recording cut
    /// at its idle frames into an idle loop and actions, with where the figure stands in it (its feet line, its idle height
    /// and its middle across, in the imported frame's pixels), so the game stands it where the hero's baked frames stand.
    /// </summary>
    public sealed class HeroVideoLook
    {
        private readonly Dictionary<HeroVideoAction, HeroVideoClip> _clips = new Dictionary<HeroVideoAction, HeroVideoClip>();

        public HeroVideoLook(string id, Family family, int fps, int feet, int height, float center, HeroVideoClip[] clips, HeroVideoFrame? pose = null)
        {
            Id = id;
            Pose = pose;
            Family = family;
            Fps = fps;
            Feet = feet;
            Height = height;
            Center = center;
            foreach (HeroVideoClip clip in clips)
            {
                _clips[clip.Action] = clip;
            }

            Actions = Array.ConvertAll(Array.FindAll(clips, c => c.Action != HeroVideoAction.Idle), c => c.Action);
        }

        public string Id { get; }

        /// <summary>The Home Pose's frame (the take's first still frame), which every action starts from and returns to; null for a look with an idle loop.</summary>
        public HeroVideoFrame? Pose { get; }

        public Family Family { get; }

        public int Fps { get; }

        public int Feet { get; }

        public int Height { get; }

        public float Center { get; }

        /// <summary>The actions the player can pick, in the recording's order.</summary>
        public IReadOnlyList<HeroVideoAction> Actions { get; }

        public HeroVideoClip Clip(HeroVideoAction action) => _clips[action];

        /// <summary>Every frame of the look (the clips in turn).</summary>
        public IEnumerable<HeroVideoFrame> AllFrames()
        {
            foreach (HeroVideoClip clip in _clips.Values)
            {
                foreach (HeroVideoFrame frame in clip.Frames)
                {
                    yield return frame;
                }
            }
        }
    }

    /// <summary>A video hero's pose now: its frame and, for a moment after a switch, the frame it fades from.</summary>
    public readonly struct HeroVideoPose
    {
        public HeroVideoPose(HeroVideoFrame frame, HeroVideoFrame? from, float fromAlpha)
        {
            Frame = frame;
            From = from;
            FromAlpha = fromAlpha;
        }

        public HeroVideoFrame Frame { get; }

        public HeroVideoFrame? From { get; }

        /// <summary>The fading frame's opacity over <see cref="Frame"/>, from 1 at the switch down to 0.</summary>
        public float FromAlpha { get; }
    }

    /// <summary>
    /// The hero video looks and where their frames go on screen (the pilot: Sprig's Valentine look on Home, no purchase;
    /// the owner, 2026-12-09). Engine-free; the frames are the hosts' hero-frame pictures by their names.
    /// </summary>
    public static partial class HeroVideo
    {
        /// <summary>How long a switch between clips fades (seconds): the poses at the cuts are the idle's, nearly alike.</summary>
        public const float FadeSeconds = 0.17f;

        /// <summary>Every look.</summary>
        public static IReadOnlyList<HeroVideoLook> Looks => Data;

        /// <summary>The look a hero shows on Home, or null when it shows its baked frames.</summary>
        public static HeroVideoLook? HomeLook(Family family) => Array.Find(Data, l => l.Family == family);

        /// <summary>
        /// A frame's picture box on screen, the hero standing in <paramref name="cell"/> (a hero's frame cell, its feet on
        /// <see cref="HeroMotion.FootLine"/>) as tall in its idle as the hero's baked idle (<see cref="HeroMotion.Fill"/>).
        /// </summary>
        public static Box PictureBox(Box cell, HeroVideoLook look, HeroVideoFrame frame)
        {
            float fill = HeroMotion.Has(look.Family) ? HeroMotion.Fill(look.Family) : 0.8f;
            float k = cell.Height * fill / look.Height;
            float feet = cell.Top + (cell.Height * HeroMotion.FootLine);
            float left = cell.CenterX + ((frame.X - look.Center) * k);
            float top = feet + ((frame.Y - look.Feet) * k);
            return new Box(left, top, left + (frame.Width * k), top + (frame.Height * k));
        }

        /// <summary>The look's idle figure on screen (its first idle frame's box): where a tap on the hero lands.</summary>
        public static Box FigureBox(Box cell, HeroVideoLook look) => PictureBox(cell, look, look.Clip(HeroVideoAction.Idle).Frames[0]);

        /// <summary>The largest frame of every look, in pixels (the hosts' reused frame bitmaps hold it).</summary>
        public static (int Width, int Height) LargestFrame()
        {
            int w = 1, h = 1;
            foreach (HeroVideoLook look in Data)
            {
                foreach (HeroVideoFrame frame in look.AllFrames())
                {
                    w = Math.Max(w, frame.Width);
                    h = Math.Max(h, frame.Height);
                }
            }

            return (w, h);
        }
    }

    /// <summary>
    /// Plays a video look: the idle loops; <see cref="Play"/> starts an action (only from the idle), which plays once and
    /// returns to the idle at its <see cref="HeroVideoClip.ReturnAt"/> frame; every switch fades for
    /// <see cref="HeroVideo.FadeSeconds"/>. The host calls <see cref="Update"/> then <see cref="Pose"/> each frame. Engine-free.
    /// </summary>
    public sealed class HeroVideoPlayer
    {
        private HeroVideoClip _clip;
        private float _clipStart;
        private HeroVideoFrame? _from;
        private float _switchAt = float.NegativeInfinity;

        public HeroVideoPlayer(HeroVideoLook look, float start)
        {
            Look = look;
            _clip = look.Clip(HeroVideoAction.Idle);
            _clipStart = start;
        }

        public HeroVideoLook Look { get; }

        /// <summary>The clip playing now.</summary>
        public HeroVideoAction Playing => _clip.Action;

        /// <summary>Starts <paramref name="action"/> now, fading from the idle; ignored while an action plays.</summary>
        public void Play(HeroVideoAction action, float now)
        {
            Update(now);
            if (_clip.Action != HeroVideoAction.Idle || action == HeroVideoAction.Idle)
            {
                return;
            }

            _from = FrameAt(now);
            _switchAt = now;
            _clip = Look.Clip(action);
            _clipStart = now;
        }

        /// <summary>Ends a finished action: the idle goes on from the action's return frame, fading from its last frame.</summary>
        public void Update(float now)
        {
            if (_clip.Action == HeroVideoAction.Idle)
            {
                return;
            }

            float end = _clipStart + (_clip.Frames.Count / (float)Look.Fps);
            if (now < end)
            {
                return;
            }

            _from = _clip.Frames[_clip.Frames.Count - 1];
            _switchAt = end;
            int returnAt = Math.Max(0, _clip.ReturnAt);
            _clip = Look.Clip(HeroVideoAction.Idle);
            _clipStart = end - (returnAt / (float)Look.Fps);
        }

        /// <summary>The pose at <paramref name="now"/> (after <see cref="Update"/>).</summary>
        public HeroVideoPose Pose(float now)
        {
            HeroVideoFrame frame = FrameAt(now);
            float since = now - _switchAt;
            return _from.HasValue && since >= 0f && since < HeroVideo.FadeSeconds
                ? new HeroVideoPose(frame, _from, 1f - (since / HeroVideo.FadeSeconds))
                : new HeroVideoPose(frame, null, 0f);
        }

        private HeroVideoFrame FrameAt(float now)
        {
            int n = _clip.Frames.Count;
            int i = (int)Math.Floor(Math.Max(0f, now - _clipStart) * Look.Fps);
            return _clip.Frames[_clip.Action == HeroVideoAction.Idle ? i % n : Math.Min(n - 1, i)];
        }
    }
}
