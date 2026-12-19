using System;
using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>The six butterflies of Butterfly Catch (the owner's pictures of 2026-12-19, <c>BC/insects</c>), in his order.</summary>
    public enum ButterflyColor
    {
        Orange,
        Blue,
        Pink,
        Violet,
        Green,
        Gold,
    }

    /// <summary>
    /// The nets of Butterfly Catch: the owner's five (his <c>shapes.json</c>) and, since his word of 2026-12-19 ("many nets of
    /// different shapes; maybe our own interpretation of the nets?"), the game's own: the addendum's long one, corner and cross
    /// (plan addendum 02, game 16 B) and a hexagon, a heart, a star and a flower; all drawn by the game (<c>ButterflyNetArt</c>).
    /// </summary>
    public enum NetShape
    {
        Circle,
        Oval,
        Triangle,
        Square,
        Diamond,
        Hexagon,
        Capsule,
        Corner,
        Cross,
        Heart,
        Star,
        Flower,
    }

    /// <summary>
    /// One insect of a meadow as the rules lay it out: its id (its index in the meadow), whether it is a bee, its colour (a
    /// butterfly's; a bee has none), where it starts (field units, <see cref="ButterflyField"/>) and its own seed (its flight's
    /// choices, its flaps' start, its rhythm). The flight (<see cref="ButterflyMotion"/>) moves it; the rules only know its id.
    /// </summary>
    public readonly struct ButterflyInsect
    {
        public ButterflyInsect(int id, bool bee, ButterflyColor color, float x, float y, uint seed)
        {
            Id = id;
            Bee = bee;
            Color = color;
            X = x;
            Y = y;
            Seed = seed;
        }

        public int Id { get; }

        public bool Bee { get; }

        /// <summary>A butterfly's colour (a bee's is meaningless).</summary>
        public ButterflyColor Color { get; }

        public float X { get; }

        public float Y { get; }

        public uint Seed { get; }
    }

    /// <summary>
    /// Butterfly Catch's field, in the owner's demo units (his <c>preview.html</c>: a canvas of 898 × 1751, x right, y down, the
    /// origin at the top left; the night meadow fills it). The page scales it to the screen. Engine-free.
    /// </summary>
    public static class ButterflyField
    {
        public const float Width = 898f;
        public const float Height = 1751f;

        /// <summary>Where a throw may land (his <c>valid</c>: under the goals' plaque, over the tray); a release outside cancels it.</summary>
        public const float ThrowTop = 324f;

        public const float ThrowBottom = 1435f;

        /// <summary>
        /// Where the insects fly (the A+ brief: "keep the whole path inside the field with a margin for open wings, never under the
        /// UI"): a butterfly drawn at <see cref="ButterflyScale"/> of its 512 canvas is about 169 units wide, so its middle keeps
        /// 90 units from the sides, and from the plaque above and the net over the tray below.
        /// </summary>
        public const float FlightLeft = 90f;

        public const float FlightRight = Width - 90f;

        public const float FlightTop = 410f;

        public const float FlightBottom = 1330f;

        /// <summary>A butterfly's drawn size: its 512 × 512 canvas at this scale (his demo's 0.33), before the altitude's scale.</summary>
        public const float ButterflyScale = 0.33f;

        /// <summary>A bee's drawn size: its 512 × 512 canvas at this scale (his demo's 0.31).</summary>
        public const float BeeScale = 0.31f;

        /// <summary>How long a finger is held before the aim shows (his README: "hold 210 ms opens the aim").</summary>
        public const float HoldSeconds = 0.21f;

        /// <summary>How long a thrown net takes from the tray to its point (his demo's 0.23–0.24 s).</summary>
        public const float NetFlightSeconds = 0.24f;

        /// <summary>Whether a release at (x, y) throws (inside the meadow between the plaque and the tray), else it cancels.</summary>
        public static bool InThrowArea(float x, float y) => x >= 0f && x <= Width && y > ThrowTop && y < ThrowBottom;
    }

    /// <summary>
    /// The nets, the game's own since the owner's word of 2026-12-19 ("many nets of different shapes; maybe our own
    /// interpretation of the nets?"): twelve catching shapes in field units round the throw point (x right, y down, each outline
    /// clockwise and closed), drawn by the game (<c>ButterflyNetArt</c>). The circle and the oval are ellipses (the oval's half
    /// axes his, 219 × 109); the triangle, the square and the diamond keep his corners from <c>shapes.json</c> at his
    /// scale (0.76) about his picture's centre, so they catch exactly as before; the hexagon, the long capsule (the
    /// addendum's), the corner, the cross, the heart, the star and the flower are the game's. Every net catches between
    /// 55 000 and 95 000 square units (<see cref="Area"/>) and stays within 290 × 260 units of its centre. The queue mixes all
    /// twelve, the generous circle first. Engine-free; <see cref="Contains"/> allocates nothing.
    /// </summary>
    public static class ButterflyNets
    {
        /// <summary>
        /// His nets' picture pixels to field units (his demo's 0.76): the scale his three polygon nets' corners keep. Private: the
        /// game's own pictures (<c>ButterflyNetArt</c>) map <c>ButterflyNetArt.Half</c>'s box, never his picture pixels.
        /// </summary>
        private const float OwnerPolygonScale = 0.76f;

        /// <summary>The fixed queue the nets come in, round and round: all twelve mixed, the generous circle first.</summary>
        public static IReadOnlyList<NetShape> Queue { get; } = Array.AsReadOnly(new[]
        {
            NetShape.Circle, NetShape.Capsule, NetShape.Triangle, NetShape.Heart, NetShape.Square, NetShape.Corner,
            NetShape.Star, NetShape.Oval, NetShape.Cross, NetShape.Hexagon, NetShape.Diamond, NetShape.Flower,
        });

        /// <summary>The net at a place of the queue (the first throw's is 0).</summary>
        public static NetShape At(int index) => Queue[((index % Queue.Count) + Queue.Count) % Queue.Count];

        /// <summary>The circle's radius.</summary>
        public const float CircleRadius = 168f;

        /// <summary>The oval's half axes (his oval: half his picture less 32 px, at 0.76).</summary>
        public const float OvalHalfWidth = 219f;

        public const float OvalHalfHeight = 109f;

        private const int CurvePoints = 128;

        private static readonly (float X, float Y)[][] Outlines = Build();
        private static readonly IReadOnlyList<(float X, float Y)>[] ReadOnly = Array.ConvertAll(Outlines, o => (IReadOnlyList<(float X, float Y)>)Array.AsReadOnly(o));
        private static readonly (float HalfWidth, float HalfHeight)[] Extents = Array.ConvertAll(Outlines, HalfExtents);

        /// <summary>
        /// Whether a point <paramref name="dx"/>, <paramref name="dy"/> field units from a net's centre lies inside it: the
        /// ellipse's equation for the circle and the oval, else even-odd over its <see cref="Outline"/>. The edges count as
        /// inside. Allocates nothing.
        /// </summary>
        public static bool Contains(NetShape shape, float dx, float dy)
        {
            if (shape == NetShape.Circle || shape == NetShape.Oval)
            {
                float rx = shape == NetShape.Circle ? CircleRadius : OvalHalfWidth, ry = shape == NetShape.Circle ? CircleRadius : OvalHalfHeight;
                float ax = dx / rx, ay = dy / ry;
                return (ax * ax) + (ay * ay) <= 1f;
            }

            int k = (int)shape;
            (float hw, float hh) = Extents[k];
            if (dx < -hw - 0.01f || dx > hw + 0.01f || dy < -hh - 0.01f || dy > hh + 0.01f)
            {
                return false;
            }

            (float X, float Y)[] pts = Outlines[k];
            bool inside = false;
            for (int i = 0, j = pts.Length - 1; i < pts.Length; j = i++)
            {
                float ax = pts[j].X, ay = pts[j].Y, bx = pts[i].X, by = pts[i].Y;
                if (OnSegment(dx, dy, ax, ay, bx, by))
                {
                    return true;
                }

                if ((ay > dy) != (by > dy) && dx < ax + ((dy - ay) * (bx - ax) / (by - ay)))
                {
                    inside = !inside;
                }
            }

            return inside;
        }

        /// <summary>
        /// A net's outline in field units round its centre (x right, y down, clockwise, closed: the last point joins the first),
        /// the curves sampled finely (within half a unit of the curve): what <see cref="Contains"/> tests and what the game draws
        /// its hoop along. The same list every call.
        /// </summary>
        public static IReadOnlyList<(float X, float Y)> Outline(NetShape shape) => ReadOnly[(int)shape];

        /// <summary>A net's catching shape in field units round its centre: its outline's half extents (the largest |x| and |y|).</summary>
        public static (float HalfWidth, float HalfHeight) Extent(NetShape shape) => Extents[(int)shape];

        /// <summary>A net's catching area in square units (its outline's; for the tests and the balance).</summary>
        public static float Area(NetShape shape)
        {
            (float X, float Y)[] pts = Outlines[(int)shape];
            double sum = 0;
            for (int i = 0, j = pts.Length - 1; i < pts.Length; j = i++)
            {
                sum += ((double)pts[j].X * pts[i].Y) - ((double)pts[i].X * pts[j].Y);
            }

            return (float)Math.Abs(sum / 2.0);
        }

        private static bool OnSegment(float px, float py, float ax, float ay, float bx, float by)
        {
            const float eps = 1e-3f;
            if (px < Math.Min(ax, bx) - eps || px > Math.Max(ax, bx) + eps || py < Math.Min(ay, by) - eps || py > Math.Max(ay, by) + eps)
            {
                return false;
            }

            float vx = bx - ax, vy = by - ay;
            float len = (float)Math.Sqrt((vx * vx) + (vy * vy));
            if (len < 1e-6f)
            {
                return Math.Abs(px - ax) <= eps && Math.Abs(py - ay) <= eps;
            }

            return Math.Abs((vx * (py - ay)) - (vy * (px - ax))) / len <= eps;
        }

        private static (float HalfWidth, float HalfHeight) HalfExtents((float X, float Y)[] pts)
        {
            float hw = 0f, hh = 0f;
            foreach ((float x, float y) in pts)
            {
                hw = Math.Max(hw, Math.Abs(x));
                hh = Math.Max(hh, Math.Abs(y));
            }

            return (hw, hh);
        }

        private static (float X, float Y)[][] Build()
        {
            var all = new (float X, float Y)[Enum.GetValues(typeof(NetShape)).Length][];
            foreach (NetShape shape in Enum.GetValues(typeof(NetShape)))
            {
                all[(int)shape] = Clockwise(Make(shape));
            }

            return all;
        }

        private static List<(float X, float Y)> Make(NetShape shape)
        {
            switch (shape)
            {
                case NetShape.Circle:
                    return Ellipse(CircleRadius, CircleRadius);
                case NetShape.Oval:
                    return Ellipse(OvalHalfWidth, OvalHalfHeight);
                case NetShape.Triangle:
                    // His corners (shapes.json) in his 568 × 486 picture, at 0.76 about its centre.
                    return Owner(568f, 486f, (284f, 32f), (536f, 454f), (32f, 454f));
                case NetShape.Square:
                    return Owner(466f, 466f, (32f, 32f), (434f, 32f), (434f, 434f), (32f, 434f));
                case NetShape.Diamond:
                    return Owner(620f, 572f, (310f, 32f), (588f, 286f), (310f, 540f), (32f, 286f));
                case NetShape.Hexagon:
                {
                    // Radius 180, a flat top: corners at 0°, 60°, ... from the right.
                    var list = new List<(float X, float Y)>();
                    for (int i = 0; i < 6; i++)
                    {
                        double a = Math.PI * i / 3.0;
                        list.Add(((float)(180.0 * Math.Cos(a)), (float)(180.0 * Math.Sin(a))));
                    }

                    return list;
                }

                case NetShape.Capsule:
                {
                    // 520 wide, 150 tall, round ends: the right end's half circle, then the left's.
                    const float r = 75f, c = 260f - r;
                    var list = new List<(float X, float Y)>();
                    for (int i = 0; i <= 64; i++)
                    {
                        double a = (-Math.PI / 2.0) + (Math.PI * i / 64.0);
                        list.Add(((float)(c + (r * Math.Cos(a))), (float)(r * Math.Sin(a))));
                    }

                    for (int i = 0; i <= 64; i++)
                    {
                        double a = (Math.PI / 2.0) + (Math.PI * i / 64.0);
                        list.Add(((float)(-c + (r * Math.Cos(a))), (float)(r * Math.Sin(a))));
                    }

                    return list;
                }

                case NetShape.Corner:
                {
                    // An L: two arms 300 long and 130 thick meeting at the top left, its centroid at the origin.
                    const float len = 300f, t = 130f;
                    var l = new[] { (0f, 0f), (len, 0f), (len, t), (t, t), (t, len), (0f, len) };
                    float a1 = len * t, a2 = (len - t) * t;
                    float cx = ((a1 * len / 2f) + (a2 * t / 2f)) / (a1 + a2);
                    float cy = ((a1 * t / 2f) + (a2 * (t + ((len - t) / 2f)))) / (a1 + a2);
                    var list = new List<(float X, float Y)>();
                    foreach ((float x, float y) in l)
                    {
                        list.Add((x - cx, y - cy));
                    }

                    return list;
                }

                case NetShape.Cross:
                {
                    // A plus: arms 380 across, 130 thick.
                    const float a = 190f, b = 65f;
                    return new List<(float X, float Y)>
                    {
                        (-b, -a), (b, -a), (b, -b), (a, -b), (a, b), (b, b), (b, a), (-b, a), (-b, b), (-a, b), (-a, -b), (-b, -b),
                    };
                }

                case NetShape.Heart:
                {
                    // The classic heart curve, point down, about 360 × 330, centred on its box.
                    var list = new List<(float X, float Y)>();
                    const int n = 256;
                    for (int i = 0; i < n; i++)
                    {
                        double t = 2.0 * Math.PI * i / n;
                        double x = 16.0 * Math.Pow(Math.Sin(t), 3);
                        double y = -((13.0 * Math.Cos(t)) - (5.0 * Math.Cos(2.0 * t)) - (2.0 * Math.Cos(3.0 * t)) - Math.Cos(4.0 * t));
                        list.Add(((float)(x * 11.25), (float)(y * 11.4)));
                    }

                    return Centred(list);
                }

                case NetShape.Star:
                    return Star(220f, 105f, 9f);
                case NetShape.Flower:
                {
                    // Six round petals: r(θ) = 160 + 28 cos 6θ.
                    var list = new List<(float X, float Y)>();
                    const int n = 256;
                    for (int i = 0; i < n; i++)
                    {
                        double a = 2.0 * Math.PI * i / n;
                        double r = 160.0 + (28.0 * Math.Cos(6.0 * a));
                        list.Add(((float)(r * Math.Cos(a)), (float)(r * Math.Sin(a))));
                    }

                    return list;
                }

                default:
                    throw new ArgumentOutOfRangeException(nameof(shape));
            }
        }

        private static List<(float X, float Y)> Ellipse(float rx, float ry)
        {
            var list = new List<(float X, float Y)>(CurvePoints);
            for (int i = 0; i < CurvePoints; i++)
            {
                double a = 2.0 * Math.PI * i / CurvePoints;
                list.Add(((float)(rx * Math.Cos(a)), (float)(ry * Math.Sin(a))));
            }

            return list;
        }

        private static List<(float X, float Y)> Owner(float w, float h, params (float X, float Y)[] corners)
        {
            var list = new List<(float X, float Y)>();
            foreach ((float x, float y) in corners)
            {
                list.Add(((x - (w / 2f)) * OwnerPolygonScale, (y - (h / 2f)) * OwnerPolygonScale));
            }

            return list;
        }

        /// <summary>A five-pointed star, a point up, each tip rounded by a small arc of <paramref name="tipRadius"/>.</summary>
        private static List<(float X, float Y)> Star(float outer, float inner, float tipRadius)
        {
            var corners = new (double X, double Y)[10];
            for (int i = 0; i < 10; i++)
            {
                double a = (-Math.PI / 2.0) + (Math.PI * i / 5.0);
                double r = i % 2 == 0 ? outer : inner;
                corners[i] = (r * Math.Cos(a), r * Math.Sin(a));
            }

            var list = new List<(float X, float Y)>();
            for (int i = 0; i < 10; i++)
            {
                (double px, double py) = corners[i];
                if (i % 2 == 1)
                {
                    list.Add(((float)px, (float)py));
                    continue;
                }

                // The tip's fillet: tangent to both edges, its arc sampled.
                (double ax, double ay) = corners[(i + 9) % 10];
                (double bx, double by) = corners[(i + 1) % 10];
                double ux = ax - px, uy = ay - py, ul = Math.Sqrt((ux * ux) + (uy * uy));
                double vx = bx - px, vy = by - py, vl = Math.Sqrt((vx * vx) + (vy * vy));
                ux /= ul;
                uy /= ul;
                vx /= vl;
                vy /= vl;
                double half = Math.Acos((ux * vx) + (uy * vy)) / 2.0;
                double d = tipRadius / Math.Tan(half);
                double mx = ux + vx, my = uy + vy, ml = Math.Sqrt((mx * mx) + (my * my));
                double ox = px + (mx / ml * tipRadius / Math.Sin(half)), oy = py + (my / ml * tipRadius / Math.Sin(half));
                double s = Math.Atan2(py + (uy * d) - oy, px + (ux * d) - ox);
                double e = Math.Atan2(py + (vy * d) - oy, px + (vx * d) - ox);
                double sweep = e - s;
                while (sweep > Math.PI)
                {
                    sweep -= 2.0 * Math.PI;
                }

                while (sweep < -Math.PI)
                {
                    sweep += 2.0 * Math.PI;
                }

                const int steps = 8;
                for (int k = 0; k <= steps; k++)
                {
                    double a = s + (sweep * k / steps);
                    list.Add(((float)(ox + (tipRadius * Math.Cos(a))), (float)(oy + (tipRadius * Math.Sin(a)))));
                }
            }

            return list;
        }

        private static List<(float X, float Y)> Centred(List<(float X, float Y)> list)
        {
            float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
            foreach ((float x, float y) in list)
            {
                minX = Math.Min(minX, x);
                maxX = Math.Max(maxX, x);
                minY = Math.Min(minY, y);
                maxY = Math.Max(maxY, y);
            }

            float cx = (minX + maxX) / 2f, cy = (minY + maxY) / 2f;
            for (int i = 0; i < list.Count; i++)
            {
                list[i] = (list[i].X - cx, list[i].Y - cy);
            }

            return list;
        }

        /// <summary>The outline turned clockwise on the screen (y down: a positive shoelace sum).</summary>
        private static (float X, float Y)[] Clockwise(List<(float X, float Y)> list)
        {
            double sum = 0;
            for (int i = 0, j = list.Count - 1; i < list.Count; j = i++)
            {
                sum += ((double)list[j].X * list[i].Y) - ((double)list[i].X * list[j].Y);
            }

            if (sum < 0)
            {
                list.Reverse();
            }

            return list.ToArray();
        }
    }
}
