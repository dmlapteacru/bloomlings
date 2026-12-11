using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Home's bubbles after the owner's mockup of 2026-12-11: no round badge any more, each bubble is its picture standing
    /// free (the scene's prop: the No Ads sign, the Daily book, an event's own picture) over a chunky wooden plank with a
    /// sprig of leaves on each top corner (<see cref="SignPicture"/>, <c>tools/decor/home-bubble-sign.py</c>), its label in
    /// the level plaque's cream letters with a dark brown outline. The bubbles stand in two columns under the header row,
    /// one under another, the events first, then No Ads at the left and the Daily Challenge and the Daily Reward at the
    /// right. Engine-free: both builds place their bubbles with it.
    /// </summary>
    public static class HomeBubbles
    {
        /// <summary>The plank's picture (<c>Decor/bubble-sign.png</c>, slot <c>ui.home.bubble.sign</c>).</summary>
        public const string SignPicture = "bubble-sign";

        /// <summary>The picture's size and the plank's place in it (fractions of the picture), as the drawing script makes it.</summary>
        public const float SignPictureAspect = 1000f / 380f;

        public const float PlankLeft = 0.04f, PlankTop = 0.30f, PlankRight = 0.96f, PlankBottom = 0.94f;

        /// <summary>One bubble's height (its prop over its plank, and the gap to the next), as a share of W.</summary>
        public const float PitchShare = 0.255f;

        /// <summary>The plank's width and height, as shares of W.</summary>
        public const float PlankWidthShare = 0.30f;

        public const float PlankHeightShare = 0.082f;

        /// <summary>The prop's square box, as a share of W, and how far the plank covers its bottom (share of the prop).</summary>
        public const float PropShare = 0.20f;

        public const float PropOverlap = 0.18f;

        /// <summary>The columns' middles, from the safe area's nearest edge, as a share of W.</summary>
        public const float ColumnCenterShare = 0.18f;

        /// <summary>The first bubble's top under the header row, and the lowest the columns reach, as shares of W and of the safe height.</summary>
        public const float TopGapShare = 0.015f;

        public const float FloorShare = 0.47f;

        /// <summary>The label's letters' height and room, as shares of the plank.</summary>
        public const float LabelShare = 0.56f;

        public const float LabelRoom = 0.84f;

        /// <summary>
        /// How much the bubbles shrink so the longer column (<paramref name="rows"/> bubbles) ends above
        /// <see cref="FloorShare"/> of the safe height: 1 on a tall screen, less on a short one (16:9).
        /// </summary>
        public static float Scale(ReferenceHomeRegions r, int rows)
        {
            if (rows <= 0)
            {
                return 1f;
            }

            float top = r.Header.Bottom + (r.W * TopGapShare);
            float floor = r.Safe.Top + (r.Safe.Height * FloorShare);
            float need = rows * r.W * PitchShare;
            return Math.Max(0.6f, Math.Min(1f, (floor - top) / need));
        }

        /// <summary>
        /// Bubble <paramref name="index"/> (0 at the top) of the left or the right column, its whole touch box (the prop and
        /// the plank), the longer column holding <paramref name="rows"/> bubbles (<see cref="Scale"/>).
        /// </summary>
        public static Box Bubble(ReferenceHomeRegions r, bool right, int index, int rows)
        {
            float s = Scale(r, rows);
            float pitch = r.W * PitchShare * s;
            float width = r.W * PlankWidthShare * s * 1.06f;
            float cx = right ? r.Safe.Right - (r.W * ColumnCenterShare) : r.Safe.Left + (r.W * ColumnCenterShare);
            float top = r.Header.Bottom + (r.W * TopGapShare) + (index * pitch);
            return new Box(cx - (width / 2f), top, cx + (width / 2f), top + (pitch * 0.94f));
        }

        /// <summary>The plank's box, at the bottom of the bubble.</summary>
        public static Box Plank(Box bubble)
        {
            float w = bubble.Width / 1.06f;
            float h = w * PlankHeightShare / PlankWidthShare;
            return new Box(bubble.CenterX - (w / 2f), bubble.Bottom - h, bubble.CenterX + (w / 2f), bubble.Bottom);
        }

        /// <summary>The plank's picture box (the plank with its leaves over the corners) around <paramref name="plank"/>.</summary>
        public static Box SignBox(Box plank)
        {
            float w = plank.Width / (PlankRight - PlankLeft);
            float h = w / SignPictureAspect;
            float left = plank.Left - (w * PlankLeft);
            float top = plank.Top - (h * PlankTop);
            return new Box(left, top, left + w, top + h);
        }

        /// <summary>The prop's square box, standing on the plank, its bottom <see cref="PropOverlap"/> behind it.</summary>
        public static Box Prop(Box bubble)
        {
            Box plank = Plank(bubble);
            float size = plank.Width * PropShare / PlankWidthShare;
            float bottom = plank.Top + (size * PropOverlap);
            return new Box(bubble.CenterX - (size / 2f), bottom - size, bubble.CenterX + (size / 2f), bottom);
        }

        /// <summary>The label's box on the plank (its top face, a little above the middle).</summary>
        public static Box Label(Box plank) =>
            Box.FromCenter(plank.CenterX, plank.CenterY - (plank.Height * 0.06f), plank.Width * LabelRoom, plank.Height * 0.7f);

        /// <summary>The "!" or check seal on a bubble: over its prop's top right.</summary>
        public static Box Seal(Box prop) => Box.FromCenter(prop.Right - (prop.Width * 0.08f), prop.Top + (prop.Height * 0.14f), prop.Width * 0.34f, prop.Width * 0.34f);

        /// <summary>
        /// The prop's gentle life at <paramref name="seconds"/>: a slow bob (each bubble on its own <paramref name="phase"/>),
        /// and while <paramref name="calling"/> a hop with a little wiggle every <see cref="CallEvery"/> seconds. Returns the
        /// lift (share of the prop's height, up is positive), the squash about its feet and the turn in degrees.
        /// </summary>
        public static (float Lift, float ScaleX, float ScaleY, float Turn) Motion(float seconds, float phase, bool calling)
        {
            float bob = 0.015f * (float)Math.Sin((seconds + phase) * Math.PI * 2 / 3.2);
            if (!calling)
            {
                return (bob, 1f, 1f, 0f);
            }

            float t = (seconds + (phase * 1.7f)) % CallEvery;
            if (t > CallLength)
            {
                return (bob, 1f, 1f, 0f);
            }

            float u = t / CallLength;
            float hop = (float)Math.Sin(u * Math.PI);
            float squash = u < 0.15f ? (float)Math.Sin(u / 0.15f * Math.PI) : 0f;
            float turn = 7f * (float)Math.Sin(u * Math.PI * 3) * (1f - u);
            return (bob + (0.10f * hop), 1f + (0.06f * squash), 1f - (0.08f * squash), turn);
        }

        /// <summary>How often a calling bubble hops, and how long a hop lasts, in seconds.</summary>
        public const float CallEvery = 6f;

        public const float CallLength = 0.7f;
    }
}
