using System;
using Sheet = Bloomlings.Client.UI.Design.SprigGardenPassageSheet;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The passage's covering: a slide of earth from the screen's top to its bottom (the owner's word of 2026-12-23: he took the slide of
    /// three coverings). Its face, the picture that then stands behind the sign, comes down with its foot hidden under two ragged tongues, the
    /// left one ahead; clods tumble before them and roll down over them. It is rushing as it comes in and only gains, runs on past the
    /// screen's bottom, and the face alone brakes there in the last frames: a little too far, and back as the sign strikes.
    /// </summary>
    public static partial class SprigGardenPassage
    {
        /// <summary>Where the slide's front starts over the page, and how much further than the page is tall it runs in <see cref="SlideFor"/> (units).</summary>
        private const float SlideTop = -90f, SlidePast = 770f;

        /// <summary>The face's foot stands so far under the screen's bottom (room for the shake), after going so much further; the last of its way takes so long, and its return.</summary>
        private const float Spare = 35f, Overrun = 15f, Brake = 0.058f, Settle = 0.07f;

        /// <summary>The tongues run on so long after the page is covered: they are past the screen's bottom then.</summary>
        private const float TonguesFor = 0.09f;

        /// <summary>How far the left tongue has come (units down the page; the slide's own clock, on past the screen).</summary>
        private static float Left(float height, float t)
        {
            float u = (t - SlideAt) / SlideFor;
            return SlideTop + (((0.5f * u) + (0.5f * u * u)) * (height + SlidePast));
        }

        /// <summary>How far the right one has: behind it, now a little more, now less.</summary>
        private static float Right(float height, float t)
        {
            float u = Span(t, SlideAt, SlideFor);
            return Left(height, t) - Mix(150f, 190f, u) + (34f * Sin(u * 8f));
        }

        /// <summary>How far down the slide's front is at <paramref name="x"/> across a page of 1080 units: two slanted tongues with a step between them.</summary>
        public static float Front(float height, float x, float t) =>
            x < 520f ? Left(height, t) - (Math.Max(0f, x - 330f) * 0.55f) : Right(height, t) - 60f - ((x - 520f) * 0.52f);

        /// <summary>Where the face's foot would be if it never braked: well under the tongues' upper edges, which melt into it.</summary>
        private static float Rush(float height, float t) => Math.Max(Left(height, t) - 720f, Right(height, t) - 560f) + 70f;

        /// <summary>When the face begins to brake on a page <paramref name="height"/> units tall, where its foot is then and how fast it goes: its rush would carry it past its end from there on.</summary>
        internal static (float At, float Foot, float Speed) Braking(float height)
        {
            const float d = 1e-3f;
            float from = SlideAt, to = ShutAt;
            for (int i = 0; i < 30; i++)
            {
                float m = (from + to) / 2f, y = Rush(height, m), v = (y - Rush(height, m - d)) / d;
                (from, to) = y + (v * Brake * 0.46f) < height + Spare + Overrun ? (m, to) : (from, m);
            }

            return (from, Rush(height, from), (Rush(height, from) - Rush(height, from - d)) / d);
        }

        /// <summary>How far down the page the face of the earth reaches: rushing, braked over its last three or four frames, a little too far and settled.</summary>
        public static float FaceFoot(PassageScene s, float t)
        {
            (float at, float foot, float speed) = s.Braking;
            float end = s.Height + Spare;
            if (t < at)
            {
                return Rush(s.Height, t);
            }

            return t < at + Brake ? Curve(t, at, at + Brake, foot, end + Overrun, speed, 0f) : end + (Overrun * (1f - Smooth(Span(t, at + Brake, Settle))));
        }

        /// <summary>The slide's left or right tongue: its middle, and its size across and down; nothing before it comes and once it is past the screen.</summary>
        public static PassagePose Tongue(PassageScene s, bool right, float t)
        {
            if (t < SlideAt || t >= ShutAt + TonguesFor)
            {
                return default;
            }

            float y = right ? Right(s.Height, t) - 370f : Left(s.Height, t) - 440f;
            return new PassagePose((right ? 670f : 445f) * s.Wide, y, s.Wide, TongueTall);
        }

        /// <summary>A tongue is drawn a little taller than its picture.</summary>
        private const float TongueTall = 1.06f;

        /// <summary>A clod that rolls down over the sliding earth, quicker than it.</summary>
        public static PassagePose Roll(PassageScene s, int i, float t)
        {
            PassageTumble c = s.Rolls[i];
            float u = Span(t, SlideAt, SlideFor);
            return t < SlideAt || t >= ShutAt + TonguesFor ? default : new PassagePose(c.X * s.Wide, Front(s.Height, c.X, t) + Mix(c.From, c.To, u), c.Size, c.Size, Rock(c, u));
        }

        /// <summary>A clod that tumbles on ahead of the slide, hopping: itself and its shade on the page.</summary>
        public static (PassagePose Clod, PassagePose Shade) Ahead(PassageScene s, int i, float t)
        {
            if (t < SlideAt || t >= ShutAt)
            {
                return default;
            }

            PassageTumble c = s.Ahead[i];
            float u = (t - SlideAt) / SlideFor, hop = Math.Abs(Sin(c.Phase + (u * 7.5f))) * c.Hop;
            float x = c.X * s.Wide, y = Front(s.Height, c.X, t) + Mix(c.From, c.To, u) - 40f, size = c.Size * (1f + (hop / 900f));
            return (new PassagePose(x, y - hop, size, size, Rock(c, u)), new PassagePose(x + (16f * s.Wide), y + (60f * c.Size), 1.9f * c.Size, 0.8f * c.Size, 0f, 0.55f * (1f - (hop / 400f))));
        }

        /// <summary>
        /// A clod of the slide rocks one way and the other as it goes, and never turns over: its picture is lit from above, and upside
        /// down its dark side would make a small pit of it.
        /// </summary>
        private static float Rock(PassageTumble c, float u) => 55f * Sin(Radians(c.Spin * u) + c.Phase);

        /// <summary>
        /// How much of the page the sliding earth covers, 0 to 1: the face and, under it, the tongues as far down as their pictures' earth
        /// reaches. It only grows, and never stands still, from the first of it on the page until it covers all of it.
        /// </summary>
        public static float Covered(PassageScene s, float t)
        {
            if (t < SlideAt)
            {
                return 0f;
            }

            const int columns = 108;
            float face = FaceFoot(s, t), sum = 0f;
            PassagePose left = Tongue(s, false, t), right = Tongue(s, true, t);
            for (int i = 0; i < columns; i++)
            {
                float x = (i + 0.5f) / columns * s.Width;
                sum += Clamp(Math.Max(face, Math.Max(Foot(left, Sheet.SlideLeft, Sheet.SlideLeftFoot, x), Foot(right, Sheet.SlideRight, Sheet.SlideRightFoot, x))) / s.Height);
            }

            return sum / columns;
        }

        /// <summary>How far down the page a tongue's earth reaches at <paramref name="x"/>.</summary>
        private static float Foot(PassagePose tongue, PassageCell cell, float[] feet, float x)
        {
            float at = tongue.Shows ? ((x - tongue.X) / (tongue.ScaleX * cell.Scale)) + cell.AnchorX : -1f;
            return at < 0f || at >= cell.Source.Width ? float.MinValue : tongue.Y + (feet[(int)(at / cell.Source.Width * feet.Length)] * tongue.ScaleY);
        }
    }
}
