using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Home's bubbles after the owner's mockup of 2026-12-11: no round badge any more, each bubble is its picture standing
    /// free (the owner's bubble pictures of 2026-12-12: No Ads' Sprig with the sign, the Daily gift basket; an event's own picture) over the pages' title sign (the
    /// owner's wooden plank, <c>navigation/page-sign-v1</c>; the owner's word of 2026-12-12: the game's plank, no new one),
    /// its label in the title's cream letters with a dark brown outline. The bubbles stand in two columns under the header row,
    /// one under another, the events first, then No Ads at the left and the Daily Challenge and the Daily Reward at the
    /// right. Engine-free: both builds place their bubbles with it.
    /// </summary>
    public static class HomeBubbles
    {
        /// <summary>
        /// The owner's bubble pictures of 2026-12-12 in the Decor folder: the Daily Reward's gift basket, No Ads' Sprig
        /// pushing the crossed sign and the Starter Pack's Twig with his backpack (kept for the Starter offer). While one is
        /// missing the bubble shows its scene's old prop (<see cref="HomePromo.DailyBook"/>, <see cref="HomePromo.NoAdsSign"/>).
        /// </summary>
        public const string DailyPicture = "bubble-daily";

        public const string NoAdsPicture = "bubble-noads";

        public const string StarterPicture = "bubble-starter";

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

        /// <summary>The prop's square box, standing on the plank, its bottom <see cref="PropOverlap"/> behind it.</summary>
        public static Box Prop(Box bubble)
        {
            Box plank = Plank(bubble);
            float size = plank.Width * PropShare / PlankWidthShare;
            float bottom = plank.Top + (size * PropOverlap);
            return new Box(bubble.CenterX - (size / 2f), bottom - size, bubble.CenterX + (size / 2f), bottom);
        }

        /// <summary>
        /// A picture of <paramref name="aspect"/> (width / height) standing on the plank: as big as fits the prop's height
        /// and the plank's width, its bottom on the prop's bottom (a wide picture, such as the owner's 3:2 ones, takes the
        /// plank's width rather than the square prop's).
        /// </summary>
        public static Box Picture(Box bubble, float aspect)
        {
            Box prop = Prop(bubble), plank = Plank(bubble);
            float h = prop.Height, w = h * Math.Max(0.1f, aspect);
            if (w > plank.Width)
            {
                w = plank.Width;
                h = w / Math.Max(0.1f, aspect);
            }

            return new Box(prop.CenterX - (w / 2f), prop.Bottom - h, prop.CenterX + (w / 2f), prop.Bottom);
        }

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
