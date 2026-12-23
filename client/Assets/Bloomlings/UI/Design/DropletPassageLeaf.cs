using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>The leaf at a moment: its stem's end on the surface, the way it points (radians from straight up, clockwise), its size, how far it is off the glass (1 to 0), how far its tip trails to its right (its own units).</summary>
    public readonly struct DropletLeafPose
    {
        public DropletLeafPose(float x, float y, float angle, float size, float lift, float bend)
        {
            X = x;
            Y = y;
            Angle = angle;
            Size = size;
            Lift = lift;
            Bend = bend;
            AlongX = DropletPassage.Sin(angle);
            AlongY = DropletPassage.Cos(angle);
        }

        public float X { get; }

        public float Y { get; }

        public float Angle { get; }

        public float Size { get; }

        public float Lift { get; }

        public float Bend { get; }

        internal float AlongX { get; }

        internal float AlongY { get; }
    }

    /// <summary>
    /// The big wet leaf that wipes the glass: it comes in at the left as the words have been read and swings the upper bow to the right about an
    /// elbow far below the page in one go, pressed on as it comes (its shade and its water say so, never a halt); it whips round down the
    /// page's right edge, half outside, and swings the lower bow back, its tip bending behind its stem. The
    /// line down its middle is where the glass turns clear; the leaf itself hides it.
    /// </summary>
    public sealed class DropletPassageLeaf
    {
        /// <summary>The leaf's length and half its width at the widest, its own units.</summary>
        public const float Length = DropletPassageSheet.LeafLength, Half = 345f;

        /// <summary>The places its edge is given at.</summary>
        private static readonly int Places = DropletPassageSheet.LeafEdge.Length / 2;

        private readonly DropletPassageTimes _at;
        private readonly DropletPassagePlaces _places;
        private readonly float _come, _over, _back, _gone;

        public DropletPassageLeaf(DropletPassageTimes at, DropletPassagePlaces places)
        {
            _at = at;
            _places = places;
            float u = places.Unit, w = places.Width, h1 = Half * places.Size1, h2 = Half * places.Size2, y1 = places.BowY * 0.5f, y2 = (places.BowY + places.Height) / 2f;
            float First(float x) => (float)Math.Atan2(x - (w / 2f), places.Elbow1Y - y1);
            float Second(float x) => (float)Math.Atan2(x - (w / 2f), places.Elbow2Y - y2);
            _come = First((-h1 * 1.12f) - (40f * u));
            _over = First(w + (h1 * 0.56f));
            _back = Second(w + (h2 * 0.42f));
            _gone = Second(-h2 * 1.15f);
        }

        /// <summary>The leaf at <paramref name="t"/>, or null while it is not on the page.</summary>
        public DropletLeafPose? Pose(float t)
        {
            if (t < _at.Come || t >= _at.Over2)
            {
                return null;
            }

            // The tip bends behind the way it goes, by how fast it went over the last moments.
            const float back = 0.035f, tip = 1000f;
            DropletLeafPose now = Base(t), before = Base(Math.Max(_at.Come, t - back));
            float dx = (now.X + (now.AlongX * now.Size * tip)) - (before.X + (before.AlongX * before.Size * tip)), dy = (now.Y - (now.AlongY * now.Size * tip)) - (before.Y - (before.AlongY * before.Size * tip));
            float speed = ((dx * now.AlongY) + (dy * now.AlongX)) / back / (now.Size * _places.Unit);
            return new DropletLeafPose(now.X, now.Y, now.Angle, now.Size, now.Lift, -250f * (float)Math.Tanh(speed / 11500f));
        }

        /// <summary>The leaf at <paramref name="t"/> with its tip straight: where its wet lines were left.</summary>
        internal DropletLeafPose Straight(float t) => Base(t);

        private DropletLeafPose Base(float t)
        {
            if (t < _at.Over1)
            {
                // One curve from outside the page to past its other edge: a little slower as it is pressed on, never under two thirds of its fastest.
                float v = DropletPassage.Span(t, _at.Come, _at.Over1 - _at.Come), up = 1f - DropletPassage.Smooth(DropletPassage.Clamp(v * 3f));
                return Swung(1, DropletPassage.Mix(_come, _over, v + (0.17f * DropletPassage.Sin(2f * DropletPassage.Pi * v) / (2f * DropletPassage.Pi))), 1f + (0.05f * up), up);
            }

            if (t < _at.Bow2)
            {
                // The turn at the page's right edge: down along it, half outside.
                float v = DropletPassage.Smooth(DropletPassage.Span(t, _at.Over1, _at.Bow2 - _at.Over1)), outside = DropletPassage.Sin(DropletPassage.Pi * v);
                DropletLeafPose a = Swung(1, _over, 1f, 0f), b = Swung(2, _back, 1f, 0f);
                return new DropletLeafPose(DropletPassage.Mix(a.X, b.X, v) + (80f * _places.Unit * outside), DropletPassage.Mix(a.Y, b.Y, v), DropletPassage.Mix(_over, _back, v), DropletPassage.Mix(a.Size, b.Size, v), 0.5f * outside, 0f);
            }

            float s = DropletPassage.Span(t, _at.Bow2, _at.Over2 - _at.Bow2);
            return Swung(2, DropletPassage.Mix(_back, _gone, (0.12f * DropletPassage.Smooth(s)) + (0.88f * s)), 1f, 0f);
        }

        private DropletLeafPose Swung(int bow, float angle, float grown, float lift)
        {
            (float x, float y, float r, float size) = bow == 1 ? (_places.Width / 2f, _places.Elbow1Y, _places.Stem1, _places.Size1) : (_places.Width / 2f, _places.Elbow2Y, _places.Radius2, _places.Size2);
            return new DropletLeafPose(x + (r * DropletPassage.Sin(angle)), y - (r * DropletPassage.Cos(angle)), angle, size * grown, lift, 0f);
        }

        /// <summary>A place of the leaf on the surface: <paramref name="along"/> from its stem's end, <paramref name="across"/> to its right (its own units).</summary>
        public static (float X, float Y) Place(in DropletLeafPose p, float along, float across)
        {
            float v = Math.Max(0f, along / Length), a = (across * (1f - (0.05f * Math.Abs(p.Bend) / 250f))) + (p.Bend * DropletPassage.Pow(v, 2.1f));
            return (p.X + (p.Size * ((along * p.AlongX) + (a * p.AlongY))), p.Y + (p.Size * ((-along * p.AlongY) + (a * p.AlongX))));
        }

        /// <summary>How far to the right of the leaf's middle line the surface's place (x, y) lies.</summary>
        public static float Side(in DropletLeafPose p, float x, float y)
        {
            float rx = x - p.X, ry = y - p.Y, v = ((rx * p.AlongX) - (ry * p.AlongY)) / p.Size / Length;
            return ((((rx * p.AlongY) + (ry * p.AlongX)) / p.Size) - Middle(v) - (p.Bend * DropletPassage.Pow(v, 2.1f))) * p.Size;
        }

        /// <summary>
        /// Where a straight cut down from <paramref name="top"/> to <paramref name="bottom"/> stays under the leaf: across the surface, midway between
        /// the leaf's two edges over that height (what the leaf wipes away and cannot be cut along its middle line is cut there, unseen).
        /// </summary>
        public static float Cut(in DropletLeafPose p, float top, float bottom)
        {
            const int steps = 32;
            float left = float.MinValue, right = float.MaxValue;
            for (int side = 0; side < 2; side++)
            {
                (float x0, float y0) = Place(p, 0f, Edge(0f, side == 1));
                for (int i = 1; i <= steps; i++)
                {
                    float v = i / (float)steps;
                    (float x1, float y1) = Place(p, v * Length, Edge(v, side == 1));
                    if (Math.Max(y0, y1) >= top && Math.Min(y0, y1) <= bottom)
                    {
                        // The part of this bit of the edge that is within the height.
                        float a = Math.Abs(y1 - y0) < 1e-4f ? 0f : DropletPassage.Clamp((bottom - y0) / (y1 - y0)), b = Math.Abs(y1 - y0) < 1e-4f ? 1f : DropletPassage.Clamp((top - y0) / (y1 - y0));
                        float xa = DropletPassage.Mix(x0, x1, a), xb = DropletPassage.Mix(x0, x1, b);
                        if (side == 0)
                        {
                            left = Math.Max(left, Math.Max(xa, xb));
                        }
                        else
                        {
                            right = Math.Min(right, Math.Min(xa, xb));
                        }
                    }

                    (x0, y0) = (x1, y1);
                }
            }

            return left > float.MinValue && right < float.MaxValue ? (left + right) / 2f : p.X;
        }

        /// <summary>The leaf's under side at <paramref name="x"/> across the surface: its stem's end, then its right edge up from there.</summary>
        public static float Under(in DropletLeafPose p, float x)
        {
            const int steps = 24;
            (float x0, float y0) = Place(p, 0f, Edge(0f, true));
            for (int i = 1; i <= steps && x > x0; i++)
            {
                float v = 0.6f * i / steps;
                (float x1, float y1) = Place(p, v * Length, Edge(v, true));
                if (x1 >= x)
                {
                    return DropletPassage.Mix(y0, y1, (x - x0) / Math.Max(1e-3f, x1 - x0));
                }

                (x0, y0) = (Math.Max(x0, x1), y1);
            }

            return y0;
        }

        /// <summary>The leaf's left or right edge, and its middle line, <paramref name="v"/> (0 to 1) along it: across from its picture's middle (its own units).</summary>
        public static float Edge(float v, bool right)
        {
            float at = DropletPassage.Clamp(v) * (Places - 1);
            int i = Math.Min(Places - 2, (int)at), side = right ? 1 : 0;
            return DropletPassage.Mix(DropletPassageSheet.LeafEdge[(i * 2) + side], DropletPassageSheet.LeafEdge[(i * 2) + 2 + side], at - i);
        }

        public static float Middle(float v) => (Edge(v, false) + Edge(v, true)) / 2f;
    }
}
