using System;
using System.Collections.Generic;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>One link to be led (<see cref="LinkRoutes"/>): its two pods by number and where each stands, column and row (the front row 0).</summary>
    public readonly struct LinkPair
    {
        public LinkPair(int first, int firstColumn, int firstRow, int second, int secondColumn, int secondRow)
        {
            bool turned = firstColumn > secondColumn;
            Left = turned ? second : first;
            LeftColumn = turned ? secondColumn : firstColumn;
            LeftRow = turned ? secondRow : firstRow;
            Right = turned ? first : second;
            RightColumn = turned ? firstColumn : secondColumn;
            RightRow = turned ? firstRow : secondRow;
        }

        public int Left { get; }

        public int LeftColumn { get; }

        public int LeftRow { get; }

        public int Right { get; }

        public int RightColumn { get; }

        public int RightRow { get; }

        /// <summary>Whether another column stands between the two.</summary>
        public bool Passes => RightColumn - LeftColumn > 1;

        /// <summary>How many rows apart they stand.</summary>
        public int Rows => Math.Abs(LeftRow - RightRow);
    }

    /// <summary>
    /// The ways of the link tubes (the owner's word of 2026-12-27: "when links cross, one goes over the other and cannot be seen ... with 1-3 and 2-4 it is not
    /// clear which tube leads from where to where"). A tube between neighbours runs straight between them (<see cref="LinkTube"/>), as before, or, with a row
    /// between them, down the free strip between their columns. One whose pods have another column between them never goes behind that column's pods: it leaves its pod and runs in the free lane between two rows, in full sight from end
    /// to end; a lane is one tube's alone wherever another can be had (1-3 under the row, 2-4 over it).
    /// <list type="bullet">
    /// <item><description>Lane <c>k</c> lies under row <c>k</c>, lane −1 over the front row. A tube takes the one right under its upper pod; the next best when
    /// that is taken.</description></item>
    /// <item><description>A pod beside its lane is entered from below or above, in its middle; one further away from its side, through the free strip between the
    /// columns.</description></item>
    /// <item><description>A tube keeps its lane while its pods stand as they stood, whatever the others do; a new one fades in as the old fades out
    /// (<see cref="ChangeSeconds"/>).</description></item>
    /// </list>
    /// Presentation only, engine-free; one object a tray and one a row of places.
    /// </summary>
    public sealed class LinkRoutes
    {
        /// <summary>The lane of a tube that runs straight between its pods.</summary>
        public const int Straight = -2;

        /// <summary>The lane of a tube that runs down the free strip between two neighbour columns.</summary>
        public const int Strip = -3;

        /// <summary>How long a tube takes to change its lane.</summary>
        public const float ChangeSeconds = 0.18f;

        /// <summary>A tube in a lane: its thickness as a share of a pod cube's side, and at most of the free lane's height.</summary>
        public const float ThicknessShare = 0.18f, LaneShare = 1.08f;

        private const float Taken = 100f, Touches = 40f, Side = 1.5f, Moved = 0.4f;

        private sealed class Way
        {
            public LinkPair Pair;
            public int Lane = Straight, Before = Straight;
            public float ChangedAt = float.NegativeInfinity;
            public bool Seen;
        }

        private readonly Dictionary<(int, int), Way> _ways = new Dictionary<(int, int), Way>();
        private readonly List<LinkPair> _pairs = new List<LinkPair>();
        private readonly List<Way> _now = new List<Way>();
        private readonly List<(int, int)> _gone = new List<(int, int)>();
        private int[] _lanes = Array.Empty<int>(), _best = Array.Empty<int>();
        private float _bestCost;
        private int _rows, _last;

        /// <summary>Forgets every way (the level starts anew).</summary>
        public void Reset() => _ways.Clear();

        /// <summary>
        /// Leads the links <paramref name="pairs"/> through <paramref name="rows"/> rows; <paramref name="underLast"/>: there is room for a tube under
        /// the last one. Called every frame, it thinks again only when a pod stands elsewhere or a link has come or gone.
        /// </summary>
        public void Lead(IReadOnlyList<LinkPair> pairs, int rows, bool underLast, float now)
        {
            int last = underLast ? rows - 1 : rows - 2;
            bool same = pairs.Count == _pairs.Count && rows == _rows && last == _last;
            for (int i = 0; same && i < pairs.Count; i++)
            {
                same = Same(pairs[i], _pairs[i]);
            }

            if (same)
            {
                return;
            }

            _pairs.Clear();
            _now.Clear();
            (_rows, _last) = (rows, last);
            foreach (Way way in _ways.Values)
            {
                way.Seen = false;
            }

            for (int i = 0; i < pairs.Count; i++)
            {
                _pairs.Add(pairs[i]);
                (int, int) key = (pairs[i].Left, pairs[i].Right);
                if (!_ways.TryGetValue(key, out Way? way))
                {
                    way = new Way { Lane = int.MinValue };
                    _ways[key] = way;
                }

                way.Pair = pairs[i];
                way.Seen = true;
                _now.Add(way);
            }

            _gone.Clear();
            foreach (KeyValuePair<(int, int), Way> way in _ways)
            {
                if (!way.Value.Seen)
                {
                    _gone.Add(way.Key);
                }
            }

            foreach ((int, int) key in _gone)
            {
                _ways.Remove(key);
            }

            if (_lanes.Length < _pairs.Count)
            {
                (_lanes, _best) = (new int[_pairs.Count], new int[_pairs.Count]);
            }

            _bestCost = float.MaxValue;
            Try(0, 0f);
            for (int i = 0; i < _now.Count; i++)
            {
                Way way = _now[i];
                if (way.Lane == _best[i])
                {
                    continue;
                }

                bool first = way.Lane == int.MinValue;
                (way.Before, way.Lane, way.ChangedAt) = (way.Lane, _best[i], first ? float.NegativeInfinity : now);
            }
        }

        private static bool Same(in LinkPair a, in LinkPair b) => a.Left == b.Left && a.Right == b.Right && a.LeftColumn == b.LeftColumn
            && a.RightColumn == b.RightColumn && a.LeftRow == b.LeftRow && a.RightRow == b.RightRow;

        /// <summary>Every choice of lanes tried, the cheapest kept: there are never more than a few links in sight.</summary>
        private void Try(int i, float cost)
        {
            if (cost >= _bestCost)
            {
                return;
            }

            if (i == _pairs.Count)
            {
                _bestCost = cost;
                Array.Copy(_lanes, _best, i);
                return;
            }

            LinkPair pair = _pairs[i];
            if (!pair.Passes)
            {
                _lanes[i] = pair.Rows > 1 ? Strip : Straight;
                Try(i + 1, cost);
                return;
            }

            int upper = Math.Min(pair.LeftRow, pair.RightRow), lower = Math.Max(pair.LeftRow, pair.RightRow);
            for (int step = 0; step <= lower - upper + 1; step++)
            {
                // Right under the upper pod, then further down, over it last.
                int lane = step <= lower - upper ? upper + step : upper - 1;
                if (lane > _last)
                {
                    continue;
                }

                float own = step + (Beside(pair.LeftRow, lane) ? 0f : Side) + (Beside(pair.RightRow, lane) ? 0f : Side);
                if (_now[i].Lane != int.MinValue && _now[i].Lane != lane)
                {
                    own += Moved;
                }

                for (int k = 0; k < i; k++)
                {
                    if (_lanes[k] == lane)
                    {
                        int shared = Math.Min(pair.RightColumn, _pairs[k].RightColumn) - Math.Max(pair.LeftColumn, _pairs[k].LeftColumn);
                        own += shared > 0 ? Taken + shared : shared == 0 ? Touches : 0f;
                    }
                }

                _lanes[i] = lane;
                Try(i + 1, cost + own);
            }
        }

        /// <summary>Whether a pod in <paramref name="row"/> stands right over or right under <paramref name="lane"/>.</summary>
        private static bool Beside(int row, int lane) => lane == row || lane == row - 1;

        /// <summary>The lane of the link between the pods <paramref name="a"/> and <paramref name="b"/> as last led, <see cref="Straight"/> for one unknown.</summary>
        public int LaneOf(int a, int b) => Find(a, b)?.Lane ?? Straight;

        /// <summary>The link's lane, the one it leaves, and how far it has changed at <paramref name="now"/> (1: done, the old one gone).</summary>
        public (int Lane, int Before, float Share) At(int a, int b, float now)
        {
            Way? way = Find(a, b);
            return way == null ? (Straight, Straight, 1f) : (way.Lane, way.Before, Motion.Smooth((now - way.ChangedAt) / ChangeSeconds));
        }

        private Way? Find(int a, int b) => _ways.TryGetValue((a, b), out Way? way) || _ways.TryGetValue((b, a), out way) ? way : null;

        // ---- Where a tube runs ----

        /// <summary>The most points of a way's line (<see cref="Line"/>).</summary>
        public const int MostPoints = 6 + (4 * Bend);

        private const int Bend = 7;

        /// <summary>The thickness of a tube in a lane <paramref name="lane"/> high between cubes <paramref name="cube"/> wide.</summary>
        public static float Thickness(float cube, float lane) => Math.Max(2f, Math.Min(cube * ThicknessShare, lane * LaneShare));

        /// <summary>
        /// The line of <paramref name="pair"/>'s tube in <paramref name="lane"/> from the left pod's cube <paramref name="left"/> to the right one's
        /// <paramref name="right"/> (as they stand now, sliding or not), its corners round by <paramref name="radius"/>, as x and y in turn into
        /// <paramref name="into"/> (<see cref="MostPoints"/> of them at the most). Its ends lie under the cubes, which are drawn after it.
        /// </summary>
        /// <param name="gap">The free height between two rows.</param>
        /// <param name="strip">The free width between two columns.</param>
        /// <param name="tuck">How far an end reaches under its cube.</param>
        /// <returns>The points, and the one in the middle of its long piece, where the tube's two colours meet.</returns>
        public static (int Count, int Middle) Line(in LinkPair pair, int lane, Box left, Box right, float gap, float strip, float tuck, float radius, float[] into)
        {
            if (lane == Strip)
            {
                return Down(left, right, tuck, radius, into);
            }

            float half = gap / 2f;
            float y = lane == pair.LeftRow ? (lane == pair.RightRow ? Math.Max(left.Bottom, right.Bottom) : left.Bottom) + half
                : lane == pair.RightRow ? right.Bottom + half
                : lane == pair.LeftRow - 1 ? (lane == pair.RightRow - 1 ? Math.Min(left.Top, right.Top) : left.Top) - half
                : right.Top - half;
            Span<(float X, float Y)> p = stackalloc (float, float)[7];
            int n = 0;
            float x0 = End(left, pair.LeftRow, lane, true, y, strip, tuck, p, ref n);
            Span<(float X, float Y)> q = stackalloc (float, float)[3];
            int m = 0;
            float x1 = End(right, pair.RightRow, lane, false, y, strip, tuck, q, ref m);
            p[n++] = (x0, y);
            p[n++] = ((x0 + x1) / 2f, y);
            int meets = n - 1;
            p[n++] = (x1, y);
            for (int i = m - 1; i >= 0; i--)
            {
                // The corner at the lane is there already.
                p[n++] = q[i];
            }

            int count = 0, middle = 0;
            for (int i = 0; i < n; i++)
            {
                if (i == meets)
                {
                    middle = count;
                }

                if (i == 0 || i == n - 1 || i == meets)
                {
                    Put(into, ref count, p[i].X, p[i].Y);
                    continue;
                }

                Corner(into, ref count, p[i - 1], p[i], p[i + 1], radius);
            }

            return (count, middle);
        }

        private static (int Count, int Middle) Down(Box left, Box right, float tuck, float radius, float[] into)
        {
            float x = (left.Right + right.Left) / 2f, from = LinkTube.FrontY(left, LinkTube.CubeFrontShare), to = LinkTube.FrontY(right, LinkTube.CubeFrontShare);
            (float X, float Y) start = (left.Right - tuck, from), above = (x, from), meets = (x, (from + to) / 2f), below = (x, to), end = (right.Left + tuck, to);
            int count = 0;
            Put(into, ref count, start.X, start.Y);
            Corner(into, ref count, start, above, meets, radius);
            int middle = count;
            Put(into, ref count, meets.X, meets.Y);
            Corner(into, ref count, meets, below, end, radius);
            Put(into, ref count, end.X, end.Y);
            return (count, middle);
        }

        /// <summary>A pod's end of the way: from under its cube to where it meets the lane at height <paramref name="y"/>; that place's x.</summary>
        private static float End(Box cube, int row, int lane, bool toRight, float y, float strip, float tuck, Span<(float X, float Y)> p, ref int n)
        {
            if (Beside(row, lane))
            {
                p[n++] = (cube.CenterX, lane == row ? cube.Bottom - tuck : cube.Top + tuck);
                return cube.CenterX;
            }

            float side = toRight ? cube.Right : cube.Left, x = toRight ? cube.Right + (strip / 2f) : cube.Left - (strip / 2f);
            float front = LinkTube.FrontY(cube, LinkTube.CubeFrontShare);
            p[n++] = (toRight ? side - tuck : side + tuck, front);
            p[n++] = (x, front);
            return x;
        }

        private static void Put(float[] into, ref int count, float x, float y)
        {
            into[2 * count] = x;
            into[(2 * count) + 1] = y;
            count++;
        }

        private static void Corner(float[] into, ref int count, (float X, float Y) a, (float X, float Y) b, (float X, float Y) c, float radius)
        {
            float ux = a.X - b.X, uy = a.Y - b.Y, vx = c.X - b.X, vy = c.Y - b.Y;
            float lu = (float)Math.Sqrt((ux * ux) + (uy * uy)), lv = (float)Math.Sqrt((vx * vx) + (vy * vy));
            float r = Math.Min(radius, Math.Min(lu, lv) * 0.98f);
            if (r < 0.5f)
            {
                Put(into, ref count, b.X, b.Y);
                return;
            }

            float ax = b.X + (ux / lu * r), ay = b.Y + (uy / lu * r), cx = b.X + (vx / lv * r), cy = b.Y + (vy / lv * r);
            for (int i = 0; i < Bend; i++)
            {
                float t = i / (Bend - 1f), k = 1f - t;
                Put(into, ref count, (k * k * ax) + (2f * t * k * b.X) + (t * t * cx), (k * k * ay) + (2f * t * k * b.Y) + (t * t * cy));
            }
        }
    }
}
