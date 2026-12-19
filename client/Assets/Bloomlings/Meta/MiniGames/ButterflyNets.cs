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
    /// The nets (the owner's <c>shapes.json</c>): each picture's width and height in its own pixels, the circle and the oval as
    /// ellipses whose half axes are half the picture less 32 px, the others by their corners (clockwise, y down). A net is
    /// aimed and thrown at <see cref="AimScale"/> of its picture, centred on the finger (his README: "the throw point is the
    /// PNG's centre; the aim's and the hits' scale are the same, 0.76 in the demo"). The queue is his demo's fixed order.
    /// Engine-free.
    /// </summary>
    public static class ButterflyNets
    {
        /// <summary>A net's picture pixels to field units, the aim's and the hits' (his demo's 0.76).</summary>
        public const float AimScale = 0.76f;

        /// <summary>The ellipses' rim inside their picture (his README: "half the sizes minus 32 pixels").</summary>
        public const float EllipseInset = 32f;

        /// <summary>The fixed queue the nets come in (his demo's <c>queue</c>), round and round.</summary>
        public static IReadOnlyList<NetShape> Queue { get; } = new[] { NetShape.Oval, NetShape.Triangle, NetShape.Circle, NetShape.Square, NetShape.Diamond };

        /// <summary>The net at a place of the queue (the first throw's is 0).</summary>
        public static NetShape At(int index) => Queue[((index % Queue.Count) + Queue.Count) % Queue.Count];

        /// <summary>A net picture's width in its pixels.</summary>
        public static int Width(NetShape shape) => shape switch
        {
            NetShape.Circle => 512,
            NetShape.Oval => 640,
            NetShape.Triangle => 568,
            NetShape.Square => 466,
            _ => 620,
        };

        /// <summary>A net picture's height in its pixels.</summary>
        public static int Height(NetShape shape) => shape switch
        {
            NetShape.Circle => 512,
            NetShape.Oval => 352,
            NetShape.Triangle => 486,
            NetShape.Square => 466,
            _ => 572,
        };

        /// <summary>A net's colour (shapes.json), for its glow and its stand-in.</summary>
        public static string Hex(NetShape shape) => shape switch
        {
            NetShape.Circle => "#297CFF",
            NetShape.Oval => "#04E7A0",
            NetShape.Triangle => "#AC58FF",
            NetShape.Square => "#FFBB10",
            _ => "#FF418F",
        };

        private static readonly (float X, float Y)[] TrianglePoints = { (284f, 32f), (536f, 454f), (32f, 454f) };
        private static readonly (float X, float Y)[] SquarePoints = { (32f, 32f), (434f, 32f), (434f, 434f), (32f, 434f) };
        private static readonly (float X, float Y)[] DiamondPoints = { (310f, 32f), (588f, 286f), (310f, 540f), (32f, 286f) };

        /// <summary>A polygon net's corners in its picture's pixels (clockwise, y down); null for the circle and the oval.</summary>
        public static IReadOnlyList<(float X, float Y)>? Points(NetShape shape) => shape switch
        {
            NetShape.Triangle => TrianglePoints,
            NetShape.Square => SquarePoints,
            NetShape.Diamond => DiamondPoints,
            _ => null,
        };

        /// <summary>
        /// Whether a point <paramref name="dx"/>, <paramref name="dy"/> field units from a net's centre lies inside it (his demo's
        /// <c>inside</c>, at <see cref="AimScale"/>): the ellipse's equation for the circle and the oval, else on the inner side of
        /// every edge. The edges count as inside.
        /// </summary>
        public static bool Contains(NetShape shape, float dx, float dy)
        {
            float w = Width(shape), h = Height(shape);
            float x = (dx / AimScale) + (w / 2f), y = (dy / AimScale) + (h / 2f);
            IReadOnlyList<(float X, float Y)>? points = Points(shape);
            if (points == null)
            {
                float ax = (x - (w / 2f)) / ((w / 2f) - EllipseInset), ay = (y - (h / 2f)) / ((h / 2f) - EllipseInset);
                return (ax * ax) + (ay * ay) <= 1f;
            }

            for (int i = 0; i < points.Count; i++)
            {
                (float a, float b) = points[i];
                (float c, float d) = points[(i + 1) % points.Count];
                if ((c - a) * (y - b) < (d - b) * (x - a))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// A net's outline in field units round its centre (x right, y down, clockwise, closed: the last point joins the first),
        /// the curves sampled finely: what <see cref="Contains"/> tests and what the game draws its hoop along.
        /// </summary>
        public static IReadOnlyList<(float X, float Y)> Outline(NetShape shape)
        {
            var list = new List<(float X, float Y)>();
            IReadOnlyList<(float X, float Y)>? points = Points(shape);
            float w = Width(shape), h = Height(shape);
            if (points == null)
            {
                float ax = ((w / 2f) - EllipseInset) * AimScale, ay = ((h / 2f) - EllipseInset) * AimScale;
                for (int i = 0; i < 96; i++)
                {
                    double a = 2.0 * Math.PI * i / 96.0;
                    list.Add(((float)(ax * Math.Cos(a)), (float)(ay * Math.Sin(a))));
                }

                return list;
            }

            foreach ((float x, float y) in points)
            {
                list.Add(((x - (w / 2f)) * AimScale, (y - (h / 2f)) * AimScale));
            }

            return list;
        }

        /// <summary>A net's catching shape in field units round its centre: its half width and half height at <see cref="AimScale"/>.</summary>
        public static (float HalfWidth, float HalfHeight) Extent(NetShape shape) => (Width(shape) * AimScale / 2f, Height(shape) * AimScale / 2f);
    }
}
