using System;
using System.Collections.Generic;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>The paints of a box's six faces (<see cref="VolumeModelBuilder.Box(float, float, float, float, in VolumeFaces, float, float, int)"/>); each face's region is stretched over it.</summary>
    public struct VolumeFaces
    {
        public VolumePaint Front, Back, Left, Right, Top, Bottom;

        /// <summary>The same paint on every face.</summary>
        public static VolumeFaces All(VolumePaint paint) => new VolumeFaces { Front = paint, Back = paint, Left = paint, Right = paint, Top = paint, Bottom = paint };

        /// <summary>One paint round the four sides, others on the top and the bottom.</summary>
        public static VolumeFaces Of(VolumePaint side, VolumePaint top, VolumePaint bottom) => new VolumeFaces { Front = side, Back = side, Left = side, Right = side, Top = top, Bottom = bottom };

        internal VolumePaint this[int face] => face switch { 0 => Left, 1 => Right, 2 => Bottom, 3 => Top, 4 => Front, _ => Back };
    }

    /// <summary>
    /// Builds a form (<see cref="VolumeModel"/>) out of lovely simple parts, in the item's own frame or in a turned one
    /// (<see cref="At"/>, <see cref="Turn"/> between <see cref="Push"/> and <see cref="Pop"/>): a turned profile, a loft through
    /// cross sections along a bent spine, a bent tube, a slat, a rounded box, a lumpy ball, a panel with a hole, a leaf, a label
    /// round a body. Say <see cref="Sheet"/> first; every part takes a <see cref="VolumePaint"/>. Parts may run into each other;
    /// what each hides of the others is found when the form is drawn. A form is built once and kept, so it may be rich:
    /// about 500 to 1500 vertices an item. Engine-free, deterministic.
    /// </summary>
    public sealed partial class VolumeModelBuilder
    {
        private const float TwoPi = (float)(2.0 * Math.PI);

        private struct Frame
        {
            public float Xx, Xy, Xz, Yx, Yy, Yz, Zx, Zy, Zz, Ox, Oy, Oz;

            public static Frame Identity => new Frame { Xx = 1f, Yy = 1f, Zz = 1f };
        }

        private readonly VolumeModel _m = new VolumeModel();
        private readonly Stack<Frame> _stack = new Stack<Frame>();
        private Frame _f = Frame.Identity;
        private VolumePaint _paint = new VolumePaint(VolumeFamily.Matte, Rgba.White);
        private int _picture = -1;
        private float _floor = float.NegativeInfinity;
        private int _pieceFrom;

        // The rings of the turned and round flat surfaces: their light among the form's own parts is evened out round them.
        private readonly List<(int First, int Count, bool Flat)> _rings = new List<(int, int, bool)>();

        // ---- The state ----

        /// <summary>The sheet the form's paints cut their regions from (say it before the first part).</summary>
        public VolumeModelBuilder Sheet(VolumeSheet sheet)
        {
            _m.Sheet = sheet;
            return this;
        }

        /// <summary>Keeps the present place and turn, for <see cref="Pop"/>.</summary>
        public VolumeModelBuilder Push()
        {
            _stack.Push(_f);
            return this;
        }

        public VolumeModelBuilder Pop()
        {
            _f = _stack.Pop();
            return this;
        }

        /// <summary>
        /// Cuts the parts that follow off flat at height <paramref name="y"/> of their own frames (whatever is lower is drawn up to
        /// it), until <see cref="NoFloor"/>: a boot's foot standing on its sole. Two parts that meet in a plane are drawn in the
        /// right order in every turn; parts sunk into each other are not.
        /// </summary>
        public VolumeModelBuilder Floor(float y)
        {
            _floor = y;
            return this;
        }

        public VolumeModelBuilder NoFloor() => Floor(float.NegativeInfinity);

        /// <summary>Moves the frame of the parts that follow by (x, y, z), in the present frame.</summary>
        public VolumeModelBuilder At(float x, float y, float z)
        {
            _f.Ox += (x * _f.Xx) + (y * _f.Yx) + (z * _f.Zx);
            _f.Oy += (x * _f.Xy) + (y * _f.Yy) + (z * _f.Zy);
            _f.Oz += (x * _f.Xz) + (y * _f.Yz) + (z * _f.Zz);
            return this;
        }

        /// <summary>Turns the frame of the parts that follow by <paramref name="radians"/> about its own axis (ax, ay, az).</summary>
        public VolumeModelBuilder Turn(float ax, float ay, float az, float radians)
        {
            var q = Meta.MiniGames.PhysicsRotation.About(ax, ay, az, radians);
            Frame f = _f;
            (float x, float y, float z) = q.Rotate(1f, 0f, 0f);
            Along(f, x, y, z, out _f.Xx, out _f.Xy, out _f.Xz);
            (x, y, z) = q.Rotate(0f, 1f, 0f);
            Along(f, x, y, z, out _f.Yx, out _f.Yy, out _f.Yz);
            (x, y, z) = q.Rotate(0f, 0f, 1f);
            Along(f, x, y, z, out _f.Zx, out _f.Zy, out _f.Zz);
            return this;
        }

        private static void Along(in Frame f, float x, float y, float z, out float wx, out float wy, out float wz)
        {
            wx = (x * f.Xx) + (y * f.Yx) + (z * f.Zx);
            wy = (x * f.Xy) + (y * f.Yy) + (z * f.Zy);
            wz = (x * f.Xz) + (y * f.Yz) + (z * f.Zz);
        }

        /// <summary>A number in 0–1 from a seed and a place (a form's only chance).</summary>
        public static float Rand(int seed, int i)
        {
            unchecked
            {
                uint h = ((uint)seed * 0x9E3779B1u) ^ ((uint)i * 0x85EBCA77u);
                h ^= h >> 16;
                h *= 0x7FEB352Du;
                h ^= h >> 15;
                h *= 0x846CA68Bu;
                h ^= h >> 16;
                return (h & 0xFFFFFFu) / 16777216f;
            }
        }

        /// <summary>
        /// A window of a region of the size of a surface <paramref name="width"/> × <paramref name="height"/> cells, at a place of
        /// its own by <paramref name="seed"/> (planks cut from one painted board): never stretched where the region is big enough.
        /// </summary>
        public static VolumeRegion Cut(VolumeRegion region, float width, float height, int seed)
        {
            if (region.Plain)
            {
                return region;
            }

            int w = Math.Min(region.Width, Math.Max(2, (int)Math.Round(width * VolumeSheet.TexelsPerCell)));
            int h = Math.Min(region.Height, Math.Max(2, (int)Math.Round(height * VolumeSheet.TexelsPerCell)));
            return new VolumeRegion(region.X + (int)((region.Width - w) * Rand(seed, 11)), region.Y + (int)((region.Height - h) * Rand(seed, 12)), w, h);
        }

        // ---- Vertices, triangles, pieces ----

        /// <summary>Room for one more vertex: its number.</summary>
        private int Room()
        {
            VolumeModel m = _m;
            if (m.Vertices == m.X.Length)
            {
                int n = m.Vertices * 2;
                Array.Resize(ref m.X, n);
                Array.Resize(ref m.Y, n);
                Array.Resize(ref m.Z, n);
                Array.Resize(ref m.Nx, n);
                Array.Resize(ref m.Ny, n);
                Array.Resize(ref m.Nz, n);
                Array.Resize(ref m.S, n);
                Array.Resize(ref m.T, n);
                Array.Resize(ref m.Color, n);
                Array.Resize(ref m.Family, n);
                Array.Resize(ref m.Gloss, n);
                Array.Resize(ref m.Open, n);
                Array.Resize(ref m.Tall, n);
            }

            return m.Vertices++;
        }

        /// <summary>A vertex at a point of the present frame with its normal, at (s, t) of the present paint's region (0–1 each).</summary>
        private int V(float x, float y, float z, float nx, float ny, float nz, float s, float t)
        {
            VolumeModel m = _m;
            int i = Room();
            y = Math.Max(y, _floor);
            Along(_f, x, y, z, out m.X[i], out m.Y[i], out m.Z[i]);
            m.X[i] += _f.Ox;
            m.Y[i] += _f.Oy;
            m.Z[i] += _f.Oz;
            Along(_f, nx, ny, nz, out float ax, out float ay, out float az);
            float l = MathF.Sqrt((ax * ax) + (ay * ay) + (az * az));
            l = l > 1e-9f ? 1f / l : 0f;
            m.Nx[i] = ax * l;
            m.Ny[i] = ay * l;
            m.Nz[i] = az * l;
            VolumeRegion r = _paint.Region;
            if (_picture >= 0)
            {
                m.S[i] = s;
                m.T[i] = t;
            }
            else if (r.Plain)
            {
                // Spread over the white corner by its place: a triangle with no size on the picture is not drawn at all.
                float ps = Math.Max(-1f, Math.Min(1f, (m.X[i] * 0.71f) + (m.Z[i] * 0.37f))), pt = Math.Max(-1f, Math.Min(1f, (m.Y[i] * 0.83f) + (m.Z[i] * 0.29f)));
                m.S[i] = ((VolumeSheet.PlainSize * 0.5f) + (2.5f * ps)) / m.Sheet.Width;
                m.T[i] = ((VolumeSheet.PlainSize * 0.5f) + (2.5f * pt)) / m.Sheet.Height;
            }
            else
            {
                m.S[i] = (r.X + 0.5f + (Math.Max(0f, Math.Min(1f, s)) * (r.Width - 1))) / m.Sheet.Width;
                m.T[i] = (r.Y + 0.5f + (Math.Max(0f, Math.Min(1f, t)) * (r.Height - 1))) / m.Sheet.Height;
            }

            // A plain surface takes the exposure a sheet's pictures are painted with (SheetPainter.Expose): the same colour either way.
            m.Color[i] = r.Plain && _picture < 0 ? SheetPainter.Expose(_paint.Color) : _paint.Color;
            m.Tall[i] = -1f;
            m.Family[i] = (byte)_paint.Family;
            m.Gloss[i] = SlingshotPhysicsMatcaps.B8(Math.Max(0f, Math.Min(1f, _paint.Gloss)));
            m.Open[i] = 255;
            return i;
        }

        /// <summary>A triangle, its outward side the way its vertices' normals point.</summary>
        private void Tri(int a, int b, int c)
        {
            VolumeModel m = _m;
            float ux = m.X[b] - m.X[a], uy = m.Y[b] - m.Y[a], uz = m.Z[b] - m.Z[a];
            float vx = m.X[c] - m.X[a], vy = m.Y[c] - m.Y[a], vz = m.Z[c] - m.Z[a];
            float nx = (uy * vz) - (uz * vy), ny = (uz * vx) - (ux * vz), nz = (ux * vy) - (uy * vx);
            float l = MathF.Sqrt((nx * nx) + (ny * ny) + (nz * nz));
            if (l < 1e-8f)
            {
                return;
            }

            if ((nx * (m.Nx[a] + m.Nx[b] + m.Nx[c])) + (ny * (m.Ny[a] + m.Ny[b] + m.Ny[c])) + (nz * (m.Nz[a] + m.Nz[b] + m.Nz[c])) < 0f)
            {
                l = -l;
                (b, c) = (c, b);
            }

            if ((m.Triangles + 1) * 3 > m.Tri.Length)
            {
                Array.Resize(ref m.Tri, m.Tri.Length * 2);
            }

            if (m.Triangles == m.Fx.Length)
            {
                int n = m.Triangles * 2;
                Array.Resize(ref m.Fx, n);
                Array.Resize(ref m.Fy, n);
                Array.Resize(ref m.Fz, n);
                Array.Resize(ref m.Picture, n);
            }

            int t = m.Triangles++;
            m.Tri[t * 3] = a;
            m.Tri[(t * 3) + 1] = b;
            m.Tri[(t * 3) + 2] = c;
            m.Fx[t] = nx / l;
            m.Fy[t] = ny / l;
            m.Fz[t] = nz / l;
            m.Picture[t] = _picture;
        }

        private void Quad(int a, int b, int c, int d)
        {
            // Along the shorter diagonal, so a bent quad folds the gentler way.
            VolumeModel m = _m;
            float ac = Sq(m.X[a] - m.X[c]) + Sq(m.Y[a] - m.Y[c]) + Sq(m.Z[a] - m.Z[c]), bd = Sq(m.X[b] - m.X[d]) + Sq(m.Y[b] - m.Y[d]) + Sq(m.Z[b] - m.Z[d]);
            if (ac <= bd)
            {
                Tri(a, b, c);
                Tri(a, c, d);
            }
            else
            {
                Tri(a, b, d);
                Tri(b, c, d);
            }
        }

        private static float Sq(float x) => x * x;

        private void Begin() => _pieceFrom = _m.Triangles;

        /// <summary>Closes the piece begun: its triangles in the order made along the axis (in the present frame; zero: a part whose sides toward the viewer never hide one another).</summary>
        private void End(float ax = 0f, float ay = 0f, float az = 0f)
        {
            VolumeModel m = _m;
            int count = m.Triangles - _pieceFrom;
            if (count <= 0)
            {
                return;
            }

            if (m.PieceCount == m.Pieces.Length)
            {
                Array.Resize(ref m.Pieces, m.PieceCount * 2);
            }

            Along(_f, ax, ay, az, out float wx, out float wy, out float wz);
            var piece = new VolumeModel.Piece { First = _pieceFrom, Count = count, Ax = wx, Ay = wy, Az = wz, Clear = _paint.Clear };
            if (_on)
            {
                piece.On = m.PieceCount;
                Along(_f, 0f, 0f, -1f, out piece.OnX, out piece.OnY, out piece.OnZ);
                _on = false;
            }

            m.Pieces[m.PieceCount++] = piece;
            _pieceFrom = m.Triangles;
        }

        private bool _on;

        /// <summary>
        /// The next part lies on the one made last, on its side toward the frame's −z: seen from that side it is drawn after it, whatever
        /// else stands round them (a small raised thing sunk in what carries it, whose order the two's depths would leave to chance).
        /// </summary>
        public void On() => _on = _m.PieceCount > 0;

        // ================= A turned profile =================

        private struct Turned
        {
            public float R, Y;
            public int Paint;
            public bool Smooth, Hard;
        }

        /// <summary>
        /// Turns a profile round the frame's y axis (a jar, a cup, a pot, a bottle, a plate, a can): its paints' regions wrap round
        /// it, a region's middle at the front (−z), its top edge at the run's upper end; a run that closes over the axis (a lid's
        /// top, tea in a cup, a foot) shows its region flat, seen from above (a foot's from below): give a foot a paint of its own,
        /// or the side's region is drawn together at its middle. A profile that meets the axis nowhere is a ring: it may lie round
        /// another part, its near side before it and its far side behind, so it is made in sectors, each with its own place in
        /// the drawing order.
        /// </summary>
        public void Lathe(VolumeProfile profile, int segments = 32)
        {
            List<Turned> p = Fillets(profile);
            int n = p.Count;
            if (n < 2)
            {
                return;
            }

            // Each span's normal; which spans are the inside (a wall that faces the axis, and what lies between such walls).
            var nr = new float[n];
            var ny = new float[n];
            var len = new float[n];
            var inside = new sbyte[n];
            for (int i = 1; i < n; i++)
            {
                float dr = p[i].R - p[i - 1].R, dy = p[i].Y - p[i - 1].Y;
                len[i] = Math.Max(1e-6f, MathF.Sqrt((dr * dr) + (dy * dy)));
                nr[i] = dy / len[i];
                ny[i] = -dr / len[i];
                inside[i] = (sbyte)(nr[i] < -0.2f ? 1 : nr[i] > 0.2f ? -1 : 0);
            }

            for (int i = 1; i < n; i++)
            {
                if (inside[i] == 0)
                {
                    // A level span goes with what comes before it (a cup's tea with its wall), a first one with what comes next.
                    sbyte side = i > 1 ? inside[i - 1] : (sbyte)0;
                    for (int j = i + 1; side == 0 && j < n; j++)
                    {
                        side = inside[j];
                    }

                    // A lip's level top belongs to the outside; a level run before a wall going down inside does too.
                    inside[i] = side == 0 ? (sbyte)-1 : side;
                }
            }

            VolumePaint keep = _paint;
            int from = 1, sectors = p[0].R > 0.02f && p[n - 1].R > 0.02f ? RingSectors : 1;
            while (from < n)
            {
                int to = from;
                while (to + 1 < n && inside[to + 1] == inside[from])
                {
                    to++;
                }

                Run(profile, p, nr, ny, len, from, to, segments, sectors);
                from = to + 1;
            }

            _paint = keep;
        }

        /// <summary>How many sectors a ring is made in.</summary>
        private const int RingSectors = 8;

        /// <summary>
        /// A hoop, a cord or a band with a thickness of its own round a turned body (a keg's hoops, a bucket's rim, a string round
        /// a lid): from radius <paramref name="r0"/> at height <paramref name="y0"/> (its lower edge) to <paramref name="r1"/> at
        /// <paramref name="y1"/>, standing <paramref name="thick"/> cells off the body: rounded as a cord when it is about as
        /// high as thick, else a flat band with sloped edges. Its ends lie on the body: give it the body's own radii there.
        /// </summary>
        public void Hoop(float r0, float y0, float r1, float y1, float thick, VolumePaint paint, int segments = 32)
        {
            float dr = r1 - r0, dy = y1 - y0, high = Math.Max(1e-4f, MathF.Sqrt((dr * dr) + (dy * dy))), edge = 0.6f * thick / high;
            VolumeProfile profile = new VolumeProfile().Paint(paint).To(r0, y0);
            if (high < 2.5f * thick)
            {
                profile.Curve(r0 + thick, y0, r0 + (dr / 2f) + thick, y0 + (dy / 2f), 2).Curve(r1 + thick, y1, r1, y1, 2);
            }
            else
            {
                profile.To(r0 + (dr * edge) + thick, y0 + (dy * edge)).To(r1 - (dr * edge) + thick, y1 - (dy * edge)).To(r1, y1);
            }

            Lathe(profile, segments);
        }

        private static List<Turned> Fillets(VolumeProfile profile)
        {
            List<VolumeProfile.Node> nodes = profile.Nodes;
            var points = new List<Turned>(nodes.Count * 2);
            for (int i = 0; i < nodes.Count; i++)
            {
                VolumeProfile.Node a = nodes[i];
                if (a.Radius <= 0f || i == 0 || i == nodes.Count - 1)
                {
                    points.Add(new Turned { R = a.R, Y = a.Y, Paint = a.Paint, Smooth = a.Smooth, Hard = a.Hard });
                    continue;
                }

                VolumeProfile.Node p = nodes[i - 1], q = nodes[i + 1];
                float ur = p.R - a.R, uy = p.Y - a.Y, vr = q.R - a.R, vy = q.Y - a.Y;
                float ul = MathF.Sqrt((ur * ur) + (uy * uy)), vl = MathF.Sqrt((vr * vr) + (vy * vy));
                if (ul < 1e-5f || vl < 1e-5f)
                {
                    points.Add(new Turned { R = a.R, Y = a.Y, Paint = a.Paint });
                    continue;
                }

                ur /= ul;
                uy /= ul;
                vr /= vl;
                vy /= vl;
                float angle = MathF.Acos(Math.Max(-1f, Math.Min(1f, (ur * vr) + (uy * vy)))), turn = MathF.PI - angle;
                float tangent = a.Radius / Math.Max(1e-3f, MathF.Tan(angle / 2f));
                tangent = Math.Min(tangent, Math.Min(ul * (p.Radius > 0f ? 0.5f : 0.96f), vl * (q.Radius > 0f ? 0.5f : 0.96f)));
                int steps = Math.Max(2, (int)Math.Ceiling(turn / 0.42f));
                for (int k = 0; k <= steps; k++)
                {
                    float t = k / (float)steps, b0 = (1f - t) * (1f - t), b1 = 2f * t * (1f - t), b2 = t * t;
                    float r = (b0 * (a.R + (ur * tangent))) + (b1 * a.R) + (b2 * (a.R + (vr * tangent)));
                    float y = (b0 * (a.Y + (uy * tangent))) + (b1 * a.Y) + (b2 * (a.Y + (vy * tangent)));
                    points.Add(new Turned { R = Math.Max(0f, r), Y = y, Paint = t <= 0.5f ? a.Paint : q.Paint, Smooth = true });
                }
            }

            // A long side gets rings along it: its vertices carry its neighbours' shade.
            for (int i = points.Count - 1; i > 0; i--)
            {
                Turned a = points[i - 1], b = points[i];
                int cuts = (int)(MathF.Sqrt(Sq(a.R - b.R) + Sq(a.Y - b.Y)) / 0.17f);
                for (int k = cuts; k >= 1; k--)
                {
                    float t = k / (cuts + 1f);
                    points.Insert(i, new Turned { R = a.R + ((b.R - a.R) * t), Y = a.Y + ((b.Y - a.Y) * t), Paint = b.Paint });
                }
            }

            // Points on top of each other go (a fillet that takes a whole side).
            for (int i = points.Count - 1; i > 0; i--)
            {
                if (Math.Abs(points[i].R - points[i - 1].R) < 1e-5f && Math.Abs(points[i].Y - points[i - 1].Y) < 1e-5f)
                {
                    points.RemoveAt(i);
                }
            }

            return points;
        }

        /// <summary>The spans <paramref name="from"/> to <paramref name="to"/> of a profile, all of its outside or all of its inside: one piece (a ring's: one a sector), its rings in the order of their height.</summary>
        private void Run(VolumeProfile profile, List<Turned> p, float[] nr, float[] ny, float[] len, int from, int to, int segments, int sectors)
        {
            var order = new List<(float Y, int Span, int Around, int Per)>();
            var rowA = new int[p.Count];
            var rowB = new int[p.Count];
            for (int start = from; start <= to;)
            {
                // A run of one paint: how far along it each point is, and whether it lies flat over the axis.
                int end = start;
                while (end + 1 <= to && p[end + 1].Paint == p[start].Paint)
                {
                    end++;
                }

                _paint = p[start].Paint >= 0 ? profile.Paints[p[start].Paint] : _paint;
                float total = 0f, maxR = 0f, minR = float.MaxValue, minY = float.MaxValue, maxY = float.MinValue;
                for (int i = start - 1; i <= end; i++)
                {
                    total += i >= start ? len[i] : 0f;
                    maxR = Math.Max(maxR, p[i].R);
                    minR = Math.Min(minR, p[i].R);
                    minY = Math.Min(minY, p[i].Y);
                    maxY = Math.Max(maxY, p[i].Y);
                }

                bool flat = minR < 0.02f && maxY - minY < 0.35f * (maxR - minR);
                bool down = p[end].Y < p[start - 1].Y;
                int around = flat ? 1 : Math.Max(1, _paint.Around), columns = Math.Max(3, segments / around) * around, per = columns / around;
                int stride = columns + around;
                float along = 0f;
                int previous = -1;
                for (int i = start; i <= end; i++)
                {
                    float t0 = along / total, t1 = (along + len[i]) / total;
                    along += len[i];
                    if (!down)
                    {
                        t0 = 1f - t0;
                        t1 = 1f - t1;
                    }

                    bool joins = i > start && Smooth(p, nr, ny, i - 1);
                    if (previous < 0 || !joins)
                    {
                        Normal(p, nr, ny, len, i, i - 1, out float ar, out float ay);
                        previous = Ring(p[i - 1], ar, ay, t0, flat, maxR, columns, around, per);
                    }

                    Normal(p, nr, ny, len, i, i, out float br, out float by);
                    int next = Ring(p[i], br, by, t1, flat, maxR, columns, around, per);
                    rowA[i] = previous;
                    rowB[i] = next;
                    if (!flat && Math.Abs(nr[i]) > 0.86f)
                    {
                        // A straight side: its reflections run along it, from the end of its straight part to the other.
                        int below = i, above = i;
                        while (below > start && Math.Abs(nr[below - 1]) > 0.86f)
                        {
                            below--;
                        }

                        while (above < end && Math.Abs(nr[above + 1]) > 0.86f)
                        {
                            above++;
                        }

                        float low = Math.Min(p[below - 1].Y, p[above].Y), high = Math.Max(1e-4f, Math.Abs(p[above].Y - p[below - 1].Y));
                        for (int c = 0; c < stride; c++)
                        {
                            _m.Tall[previous + c] = (p[i - 1].Y - low) / high;
                            _m.Tall[next + c] = (p[i].Y - low) / high;
                        }
                    }

                    order.Add((p[i].Y + p[i - 1].Y, i, around, per));
                    previous = next;
                }

                start = end + 1;
            }

            order.Sort((a, b) => a.Y != b.Y ? a.Y.CompareTo(b.Y) : a.Span.CompareTo(b.Span));
            for (int sector = 0; sector < sectors; sector++)
            {
                Begin();
                foreach ((_, int i, int around, int per) in order)
                {
                    int columns = around * per;
                    for (int c = columns * sector / sectors; c < columns * (sector + 1) / sectors; c++)
                    {
                        int o = c + (c / per);
                        Quad(rowA[i] + o, rowA[i] + o + 1, rowB[i] + o + 1, rowB[i] + o);
                    }
                }

                SortAlong(_pieceFrom, 0f, 1f, 0f);
                End(0f, 1f, 0f);
            }
        }

        /// <summary>Whether the profile runs on smoothly through its point <paramref name="i"/>.</summary>
        private static bool Smooth(List<Turned> p, float[] nr, float[] ny, int i)
        {
            if (i <= 0 || i >= p.Count - 1 || p[i].Hard)
            {
                return false;
            }

            return (p[i].Smooth || p[i - 1].Smooth || p[i + 1].Smooth ? 0.4f : 0.82f) < (nr[i] * nr[i + 1]) + (ny[i] * ny[i + 1]);
        }

        /// <summary>The normal of span <paramref name="span"/> at the profile's point <paramref name="at"/>: its own, or the two spans' there by their lengths where the profile runs on.</summary>
        private static void Normal(List<Turned> p, float[] nr, float[] ny, float[] len, int span, int at, out float r, out float y)
        {
            r = nr[span];
            y = ny[span];
            if (Smooth(p, nr, ny, at))
            {
                r = (nr[at] * len[at]) + (nr[at + 1] * len[at + 1]);
                y = (ny[at] * len[at]) + (ny[at + 1] * len[at + 1]);
                float l = MathF.Sqrt((r * r) + (y * y));
                if (l > 1e-6f)
                {
                    r /= l;
                    y /= l;
                }
            }
        }

        private int Ring(Turned p, float nr, float ny, float t, bool flat, float maxR, int columns, int around, int per)
        {
            int first = -1;
            for (int tile = 0; tile < around; tile++)
            {
                for (int c = 0; c <= per; c++)
                {
                    float share = ((tile * per) + c) / (float)columns;
                    double a = share * 2.0 * Math.PI;
                    float x = -(float)Math.Sin(a), z = (float)Math.Cos(a);
                    float s = c / (float)per, tt = t;
                    if (flat)
                    {
                        s = 0.5f + (0.5f * x * p.R / maxR);
                        tt = 0.5f - (0.5f * z * p.R / maxR * (ny >= 0f ? 1f : -1f));
                    }

                    // On the axis the surface faces along it.
                    float rr = p.R < 1e-5f ? 0f : nr;
                    int i = V(x * p.R, p.Y, z * p.R, x * rr, rr == 0f && ny == 0f ? 1f : ny, z * rr, s, tt);
                    first = first < 0 ? i : first;
                }
            }

            if (p.R > 1e-5f)
            {
                _rings.Add((first, columns + around, flat));
            }

            return first;
        }

        /// <summary>Puts the piece's triangles from <paramref name="first"/> in the order of their middles along an axis of the present frame (a stable sort).</summary>
        private void SortAlong(int first, float ax, float ay, float az)
        {
            VolumeModel m = _m;
            int n = m.Triangles - first;
            Along(_f, ax, ay, az, out float wx, out float wy, out float wz);
            var keys = new (float Along, int Triangle)[n];
            for (int k = 0; k < n; k++)
            {
                int t = first + k;
                float sum = 0f;
                for (int c = 0; c < 3; c++)
                {
                    int v = m.Tri[(t * 3) + c];
                    sum += (m.X[v] * wx) + (m.Y[v] * wy) + (m.Z[v] * wz);
                }

                keys[k] = ((float)Math.Round(sum / 3f, 3), t);
            }

            Array.Sort(keys, (a, b) => a.Along != b.Along ? a.Along.CompareTo(b.Along) : a.Triangle.CompareTo(b.Triangle));
            var tri = new int[n * 3];
            var f = new float[n * 3];
            var pictures = new int[n];
            for (int k = 0; k < n; k++)
            {
                int t = keys[k].Triangle;
                Array.Copy(m.Tri, t * 3, tri, k * 3, 3);
                (f[k * 3], f[(k * 3) + 1], f[(k * 3) + 2]) = (m.Fx[t], m.Fy[t], m.Fz[t]);
                pictures[k] = m.Picture[t];
            }

            Array.Copy(tri, 0, m.Tri, first * 3, n * 3);
            Array.Copy(pictures, 0, m.Picture, first, n);
            for (int k = 0; k < n; k++)
            {
                (m.Fx[first + k], m.Fy[first + k], m.Fz[first + k]) = (f[k * 3], f[(k * 3) + 1], f[(k * 3) + 2]);
            }
        }

        // ================= Lofts and tubes =================

        /// <summary>
        /// A surface through cross sections along a bent spine (a boot, a spout, a beak, a horn): each section square across the
        /// spine there, its half width along (<paramref name="sideX"/>, <paramref name="sideY"/>, <paramref name="sideZ"/>), the
        /// direction out of the bend's plane (z unless given), its half height in the plane. The paint's region goes once round
        /// (its middle on the outer side of the plane's turn: up for a spine running right) and along from the first section to the
        /// last. With <paramref name="steps"/> above 1 so many smooth steps run between two sections. An open end gets a lip <paramref name="wall"/> thick, its inside <paramref name="depth"/> deep in
        /// <paramref name="insidePaint"/> and what is in it in <paramref name="fillPaint"/>.
        /// </summary>
        public void Loft(IReadOnlyList<LoftSection> sections, VolumePaint paint, LoftEnd start = LoftEnd.Flat, LoftEnd end = LoftEnd.Flat, int segments = 16,
            float sideX = 0f, float sideY = 0f, float sideZ = 1f, float wall = 0.03f, float depth = 0.12f, VolumePaint? insidePaint = null, VolumePaint? fillPaint = null, int steps = 1)
        {
            if (steps > 1 && sections.Count > 2)
            {
                sections = Between(sections, steps);
            }

            int n = sections.Count;
            if (n < 2)
            {
                return;
            }

            VolumePaint keep = _paint;
            _paint = paint;
            var tangent = new float[n * 3];
            var side = new float[n * 3];
            var up = new float[n * 3];
            for (int i = 0; i < n; i++)
            {
                LoftSection a = sections[Math.Max(0, i - 1)], b = sections[Math.Min(n - 1, i + 1)];
                float tx = b.X - a.X, ty = b.Y - a.Y, tz = b.Z - a.Z;
                Unit(ref tx, ref ty, ref tz);
                float wx = sideX, wy = sideY, wz = sideZ;
                if (i > 0 && sideX == 0f && sideY == 0f && sideZ == 0f)
                {
                    // Carried along from the section before (a rope that runs any way).
                    (wx, wy, wz) = (side[(i - 1) * 3], side[((i - 1) * 3) + 1], side[((i - 1) * 3) + 2]);
                }
                else if (i == 0 && sideX == 0f && sideY == 0f && sideZ == 0f)
                {
                    (wx, wy, wz) = Math.Abs(tz) < 0.8f ? (0f, 0f, 1f) : (1f, 0f, 0f);
                }

                float d = (wx * tx) + (wy * ty) + (wz * tz);
                wx -= d * tx;
                wy -= d * ty;
                wz -= d * tz;
                Unit(ref wx, ref wy, ref wz);
                (tangent[i * 3], tangent[(i * 3) + 1], tangent[(i * 3) + 2]) = (tx, ty, tz);
                (side[i * 3], side[(i * 3) + 1], side[(i * 3) + 2]) = (wx, wy, wz);
                (up[i * 3], up[(i * 3) + 1], up[(i * 3) + 2]) = ((wy * tz) - (wz * ty), (wz * tx) - (wx * tz), (wx * ty) - (wy * tx));
            }

            // The rings' places, with the round ends' extra ones.
            const int Cap = 3;
            int before = start == LoftEnd.Round ? Cap : 0, after = end == LoftEnd.Round ? Cap : 0, rings = n + before + after;
            var place = new float[rings * (segments + 1) * 3];
            var flat = new float[rings * (segments + 1) * 3];
            var middle = new float[rings * 3];
            var frame = new int[rings];
            for (int i = 0; i < rings; i++)
            {
                int k = i - before, at = Math.Max(0, Math.Min(n - 1, k));
                LoftSection s = sections[at];
                float scale = 1f, off = 0f;
                if (k < 0 || k >= n)
                {
                    float a = (k < 0 ? -k : k - n + 1) / (float)Cap * MathF.PI / 2f;
                    scale = Math.Max(0.02f, MathF.Cos(a));
                    off = MathF.Sin(a) * Math.Min(s.HalfWidth, s.HalfHeight) * 0.75f * (k < 0 ? -1f : 1f);
                }

                frame[i] = at;
                float cx = s.X + (tangent[at * 3] * off), cy = s.Y + (tangent[(at * 3) + 1] * off), cz = s.Z + (tangent[(at * 3) + 2] * off);
                (middle[i * 3], middle[(i * 3) + 1], middle[(i * 3) + 2]) = (cx, cy, cz);
                for (int j = 0; j <= segments; j++)
                {
                    Oval(j / (float)segments, s, out float w, out float h, out float nw, out float nh);
                    int o = ((i * (segments + 1)) + j) * 3;
                    for (int c = 0; c < 3; c++)
                    {
                        float m = c == 0 ? cx : c == 1 ? cy : cz;
                        place[o + c] = m + (scale * ((side[(at * 3) + c] * w) + (up[(at * 3) + c] * h)));
                        flat[o + c] = (side[(at * 3) + c] * nw) + (up[(at * 3) + c] * nh);
                    }
                }
            }

            var along = new float[rings];
            for (int i = 1; i < rings; i++)
            {
                along[i] = along[i - 1] + MathF.Sqrt(Sq(middle[i * 3] - middle[(i - 1) * 3]) + Sq(middle[(i * 3) + 1] - middle[((i - 1) * 3) + 1]) + Sq(middle[(i * 3) + 2] - middle[((i - 1) * 3) + 2]));
            }

            float total = Math.Max(1e-5f, along[rings - 1]);
            int firstVertex = _m.Vertices;
            for (int i = 0; i < rings; i++)
            {
                int at = frame[i], p = Math.Max(0, i - 1), q = Math.Min(rings - 1, i + 1);
                float tx = tangent[at * 3], ty = tangent[(at * 3) + 1], tz = tangent[(at * 3) + 2];
                for (int j = 0; j <= segments; j++)
                {
                    int o = ((i * (segments + 1)) + j) * 3, a = ((p * (segments + 1)) + j) * 3, b = ((q * (segments + 1)) + j) * 3;
                    float dx = place[b] - place[a], dy = place[b + 1] - place[a + 1], dz = place[b + 2] - place[a + 2];
                    float grow = (dx * flat[o]) + (dy * flat[o + 1]) + (dz * flat[o + 2]), run = (dx * tx) + (dy * ty) + (dz * tz);
                    if (run < 1e-4f)
                    {
                        run = 1e-4f;
                    }

                    V(place[o], place[o + 1], place[o + 2], (flat[o] * run) - (tx * grow), (flat[o + 1] * run) - (ty * grow), (flat[o + 2] * run) - (tz * grow), j / (float)segments, along[i] / total);
                }
            }

            // Pieces: as many spans as run nearly straight.
            Begin();
            if (start == LoftEnd.Flat || start == LoftEnd.Round)
            {
                EndCap(place, middle, tangent, frame[0], 0, segments, -1f);
            }

            int groupFrom = 0;
            for (int i = 0; i < rings - 1; i++)
            {
                for (int j = 0; j < segments; j++)
                {
                    int a = firstVertex + (i * (segments + 1)) + j;
                    Quad(a, a + 1, a + segments + 2, a + segments + 1);
                }

                bool last = i == rings - 2;
                int t0 = frame[groupFrom], t1 = frame[Math.Min(rings - 1, i + 2)];
                float straight = (tangent[t0 * 3] * tangent[t1 * 3]) + (tangent[(t0 * 3) + 1] * tangent[(t1 * 3) + 1]) + (tangent[(t0 * 3) + 2] * tangent[(t1 * 3) + 2]);
                if (last)
                {
                    if (end == LoftEnd.Flat || end == LoftEnd.Round)
                    {
                        EndCap(place, middle, tangent, frame[rings - 1], rings - 1, segments, 1f);
                    }
                    else if (end == LoftEnd.Open)
                    {
                        Mouth(place, middle, tangent, side, up, frame[rings - 1], rings - 1, segments, sections[n - 1], wall, depth, insidePaint ?? paint, fillPaint ?? paint, true);
                    }
                }

                if (last || straight < 0.955f)
                {
                    if (!last || end != LoftEnd.Open)
                    {
                        End(middle[(i + 1) * 3] - middle[groupFrom * 3], middle[((i + 1) * 3) + 1] - middle[(groupFrom * 3) + 1], middle[((i + 1) * 3) + 2] - middle[(groupFrom * 3) + 2]);
                    }

                    groupFrom = i + 1;
                }
            }

            _paint = keep;
        }

        /// <summary>The sections with <paramref name="steps"/> smooth steps between each two.</summary>
        private static List<LoftSection> Between(IReadOnlyList<LoftSection> sections, int steps)
        {
            int n = sections.Count;
            var all = new List<LoftSection>((n * steps) + 1);
            var p = new float[n * 6];
            for (int i = 0; i < n; i++)
            {
                LoftSection s = sections[i];
                (p[i * 6], p[(i * 6) + 1], p[(i * 6) + 2], p[(i * 6) + 3], p[(i * 6) + 4], p[(i * 6) + 5]) = (s.X, s.Y, s.Z, s.HalfWidth, s.HalfHeight, s.Square);
            }

            for (int k = 0; k < n - 1; k++)
            {
                for (int j = 0; j < steps; j++)
                {
                    float f = j / (float)steps;
                    all.Add(new LoftSection(Spline(p, n, k, f, 0, 6), Spline(p, n, k, f, 1, 6), Spline(p, n, k, f, 2, 6), Math.Max(0.002f, Spline(p, n, k, f, 3, 6)), Math.Max(0.002f, Spline(p, n, k, f, 4, 6)), Math.Max(1f, Spline(p, n, k, f, 5, 6))));
                }
            }

            all.Add(sections[n - 1]);
            return all;
        }

        /// <summary>A section's rim at a share of its way round (from under it, by the far end of its side axis, over its top): its place and normal along the side and up directions.</summary>
        private static void Oval(float share, in LoftSection s, out float w, out float h, out float nw, out float nh)
        {
            double a = (share * 2.0 * Math.PI) - (Math.PI / 2.0);
            float c = (float)Math.Cos(a), n = (float)Math.Sin(a), e = 2f / Math.Max(1f, s.Square);
            w = s.HalfWidth * Power(c, e);
            h = s.HalfHeight * Power(n, e);
            nw = Power(c, 2f - e) / Math.Max(1e-4f, s.HalfWidth);
            nh = Power(n, 2f - e) / Math.Max(1e-4f, s.HalfHeight);
            float l = MathF.Sqrt((nw * nw) + (nh * nh));
            nw /= Math.Max(1e-9f, l);
            nh /= Math.Max(1e-9f, l);
        }

        private static float Power(float x, float e) => Math.Abs(x) < 1e-5f ? 0f : Math.Sign(x) * (float)Math.Pow(Math.Abs(x), e);

        private void EndCap(float[] place, float[] middle, float[] tangent, int frame, int ring, int segments, float sign)
        {
            float nx = tangent[frame * 3] * sign, ny = tangent[(frame * 3) + 1] * sign, nz = tangent[(frame * 3) + 2] * sign;
            int centre = V(middle[ring * 3], middle[(ring * 3) + 1], middle[(ring * 3) + 2], nx, ny, nz, 0.5f, sign < 0f ? 0f : 1f);
            int first = _m.Vertices;
            for (int j = 0; j <= segments; j++)
            {
                int o = ((ring * (segments + 1)) + j) * 3;
                V(place[o], place[o + 1], place[o + 2], nx, ny, nz, j / (float)segments, sign < 0f ? 0f : 1f);
            }

            _rings.Add((first, segments + 1, true));
            for (int j = 0; j < segments; j++)
            {
                Tri(centre, first + j, first + j + 1);
            }
        }

        /// <summary>An open end: its lip (with the wall it ends), then the inside and what is in it as a piece of their own.</summary>
        private void Mouth(float[] place, float[] middle, float[] tangent, float[] side, float[] up, int frame, int ring, int segments, LoftSection s, float wall, float depth, VolumePaint inside, VolumePaint fill, bool atEnd)
        {
            float sign = atEnd ? 1f : -1f, tx = tangent[frame * 3] * sign, ty = tangent[(frame * 3) + 1] * sign, tz = tangent[(frame * 3) + 2] * sign;
            float cx = middle[ring * 3], cy = middle[(ring * 3) + 1], cz = middle[(ring * 3) + 2];
            var inner = new LoftSection(0f, 0f, 0f, Math.Max(0.01f, s.HalfWidth - wall), Math.Max(0.01f, s.HalfHeight - wall), s.Square);
            int outerRow = _m.Vertices;
            for (int j = 0; j <= segments; j++)
            {
                int o = ((ring * (segments + 1)) + j) * 3;
                V(place[o], place[o + 1], place[o + 2], tx, ty, tz, j / (float)segments, 1f);
            }

            int lipRow = _m.Vertices;
            Row(0f, 0, 1f);
            for (int j = 0; j < segments; j++)
            {
                Quad(outerRow + j, outerRow + j + 1, lipRow + j + 1, lipRow + j);
            }

            End(tx, ty, tz);
            Begin();
            _paint = inside;
            int topRow = _m.Vertices;
            Row(0f, 1, 0f);
            int bottomRow = _m.Vertices;
            Row(-depth, 1, 1f);
            for (int j = 0; j < segments; j++)
            {
                Quad(topRow + j, topRow + j + 1, bottomRow + j + 1, bottomRow + j);
            }

            _paint = fill;
            int centre = V(cx - (tx * depth), cy - (ty * depth), cz - (tz * depth), tx, ty, tz, 0.5f, 0.5f);
            int fillRow = _m.Vertices;
            for (int j = 0; j <= segments; j++)
            {
                Oval(j / (float)segments, inner, out float w, out float h, out _, out _);
                V(X(w, h) - (tx * depth), Y(w, h) - (ty * depth), Z(w, h) - (tz * depth), tx, ty, tz, 0.5f + (0.5f * w / inner.HalfWidth), 0.5f + (0.5f * h / inner.HalfHeight));
            }

            _rings.Add((fillRow, segments + 1, true));
            for (int j = 0; j < segments; j++)
            {
                Tri(centre, fillRow + j, fillRow + j + 1);
            }

            End();

            float X(float w, float h) => cx + (side[frame * 3] * w) + (up[frame * 3] * h);
            float Y(float w, float h) => cy + (side[(frame * 3) + 1] * w) + (up[(frame * 3) + 1] * h);
            float Z(float w, float h) => cz + (side[(frame * 3) + 2] * w) + (up[(frame * 3) + 2] * h);

            void Row(float off, int facing, float t)
            {
                for (int j = 0; j <= segments; j++)
                {
                    Oval(j / (float)segments, inner, out float w, out float h, out float nw, out float nh);
                    float nx = tx, ny = ty, nz = tz;
                    if (facing == 1)
                    {
                        nx = -((side[frame * 3] * nw) + (up[frame * 3] * nh));
                        ny = -((side[(frame * 3) + 1] * nw) + (up[(frame * 3) + 1] * nh));
                        nz = -((side[(frame * 3) + 2] * nw) + (up[(frame * 3) + 2] * nh));
                    }

                    V(X(w, h) + (tx * off), Y(w, h) + (ty * off), Z(w, h) + (tz * off), nx, ny, nz, j / (float)segments, t);
                }
            }
        }

        /// <summary>
        /// A bent tube through points (x, y, z triples; a smooth curve through them all in <paramref name="steps"/> steps a
        /// stretch), its radius going from <paramref name="from"/> to <paramref name="to"/> with <paramref name="middle"/> half
        /// way (a handle, a wire bail, a stem, a rope).
        /// </summary>
        public void Tube(float[] points, float from, float to, VolumePaint paint, float middle = -1f, int segments = 8, int steps = 4, LoftEnd start = LoftEnd.Round, LoftEnd end = LoftEnd.Round, float flatten = 1f)
        {
            int n = points.Length / 3;
            if (n < 2)
            {
                return;
            }

            var sections = new List<LoftSection>();
            int count = n == 2 ? 1 : (n - 1) * steps;
            for (int i = 0; i <= count; i++)
            {
                float t = i / (float)count, u = t * (n - 1);
                int k = Math.Min(n - 2, (int)u);
                float f = u - k;
                float r = middle < 0f ? from + ((to - from) * t) : t < 0.5f ? Ease(from, middle, t * 2f) : Ease(middle, to, (t * 2f) - 1f);
                sections.Add(new LoftSection(Spline(points, n, k, f, 0), Spline(points, n, k, f, 1), Spline(points, n, k, f, 2), r, r * flatten));
            }

            Loft(sections, paint, start, end, segments, 0f, 0f, 0f);
        }

        private static float Ease(float a, float b, float t) => a + ((b - a) * t * t * (3f - (2f * t)));

        /// <summary>A smooth curve through points: one coordinate at a share of a stretch (Catmull and Rom's, its ends' tangents along their stretches).</summary>
        private static float Spline(float[] p, int n, int k, float f, int c, int stride = 3)
        {
            float b = p[(k * stride) + c], d = p[((k + 1) * stride) + c];
            float a = k > 0 ? p[((k - 1) * stride) + c] : b - (d - b), e = k + 2 < n ? p[((k + 2) * stride) + c] : d + (d - b);
            return 0.5f * ((2f * b) + ((d - a) * f) + (((2f * a) - (5f * b) + (4f * d) - e) * f * f) + (((3f * b) - a - (3f * d) + e) * f * f * f));
        }

        private static void Unit(ref float x, ref float y, ref float z)
        {
            float l = MathF.Sqrt((x * x) + (y * y) + (z * z));
            if (l > 1e-9f)
            {
                x /= l;
                y /= l;
                z /= l;
            }
        }

        // ================= Skins =================

        /// <summary>
        /// A smooth surface through closed rings of points the artist places himself (x, y, z triples, as many in every ring, all the
        /// same way round, the last not repeating the first): what neither turns round an axis nor runs along a spine (a boot, its
        /// foot growing into its shaft). Its normals are the surface's own; <paramref name="inside"/> turns it to face its rings'
        /// middles (a lining). The paint's region goes once round from each ring's first point and from the first ring (its bottom
        /// edge) to the last; the rings run along (<paramref name="ax"/>, <paramref name="ay"/>, <paramref name="az"/>), the way
        /// its triangles are ordered. A ring whose points all lie in one place closes it. From ring <paramref name="cut"/> on it is a
        /// piece of its own in the drawing order, smooth all the same (a boot's shaft round its lining, over its foot).
        /// </summary>
        public void Skin(IReadOnlyList<float[]> rings, VolumePaint paint, bool inside = false, float ax = 0f, float ay = 1f, float az = 0f, int cut = 0)
        {
            int n = rings.Count, count = n > 0 ? rings[0].Length / 3 : 0;
            if (n < 2 || count < 3)
            {
                return;
            }

            VolumePaint keep = _paint;
            _paint = paint;
            var along = new float[n];
            var mx = new float[n];
            var my = new float[n];
            var mz = new float[n];
            for (int i = 0; i < n; i++)
            {
                float far = 0f;
                for (int j = 0; j < count; j++)
                {
                    int o = j * 3;
                    mx[i] += rings[i][o] / count;
                    my[i] += rings[i][o + 1] / count;
                    mz[i] += rings[i][o + 2] / count;
                    far += i > 0 ? MathF.Sqrt(Sq(rings[i][o] - rings[i - 1][o]) + Sq(rings[i][o + 1] - rings[i - 1][o + 1]) + Sq(rings[i][o + 2] - rings[i - 1][o + 2])) / count : 0f;
                }

                along[i] = i > 0 ? along[i - 1] + far : 0f;
            }

            var normal = new float[n * count * 3];
            float outward = 0f;
            for (int i = 0; i < n; i++)
            {
                float[] low = rings[Math.Max(0, i - 1)], here = rings[i], high = rings[Math.Min(n - 1, i + 1)];
                for (int j = 0; j < count; j++)
                {
                    int o = j * 3, p = (j + count - 1) % count * 3, q = (j + 1) % count * 3, at = ((i * count) + j) * 3;
                    float ux = here[q] - here[p], uy = here[q + 1] - here[p + 1], uz = here[q + 2] - here[p + 2];
                    if ((ux * ux) + (uy * uy) + (uz * uz) < 1e-9f)
                    {
                        // A closed end: as its neighbour runs round.
                        float[] beside = i > 0 ? rings[i - 1] : rings[1];
                        (ux, uy, uz) = (beside[q] - beside[p], beside[q + 1] - beside[p + 1], beside[q + 2] - beside[p + 2]);
                    }

                    float vx = high[o] - low[o], vy = high[o + 1] - low[o + 1], vz = high[o + 2] - low[o + 2];
                    float nx = (uy * vz) - (uz * vy), ny = (uz * vx) - (ux * vz), nz = (ux * vy) - (uy * vx);
                    Unit(ref nx, ref ny, ref nz);
                    (normal[at], normal[at + 1], normal[at + 2]) = (nx, ny, nz);
                    outward += (nx * (here[o] - mx[i])) + (ny * (here[o + 1] - my[i])) + (nz * (here[o + 2] - mz[i]));
                }
            }

            float sign = outward < 0f != inside ? -1f : 1f, total = Math.Max(1e-5f, along[n - 1]);
            Begin();
            int first = _m.Vertices;
            for (int i = 0; i < n; i++)
            {
                _rings.Add((_m.Vertices, count + 1, false));
                for (int j = 0; j <= count; j++)
                {
                    int k = j % count, o = k * 3, at = ((i * count) + k) * 3;
                    V(rings[i][o], rings[i][o + 1], rings[i][o + 2], normal[at] * sign, normal[at + 1] * sign, normal[at + 2] * sign, j / (float)count, 1f - (along[i] / total));
                }
            }

            for (int i = 0; i < n - 1; i++)
            {
                if (i > 0 && i == cut)
                {
                    SortAlong(_pieceFrom, ax, ay, az);
                    End(ax, ay, az);
                }

                for (int j = 0; j < count; j++)
                {
                    int o = first + (i * (count + 1)) + j;
                    Quad(o, o + 1, o + count + 2, o + count + 1);
                }
            }

            SortAlong(_pieceFrom, ax, ay, az);
            End(ax, ay, az);
            _paint = keep;
        }

        // ================= Boxes =================

        /// <summary>
        /// A slat (a crate's board, a plank, a birdhouse's wall): a box round the frame's middle with small bevels, its paint's
        /// region cut along its longest side at a place of its own by <paramref name="seed"/> (each slat another piece of the
        /// painted board, never stretched), its two ends in <paramref name="ends"/> (the wood's end grain). Its sides are cut every
        /// <paramref name="grid"/> cells along it, so they carry their neighbours' shade: a longer step for a form of many slats.
        /// </summary>
        public void Slat(float width, float height, float depth, float bevel, VolumePaint paint, VolumePaint ends, int seed = 0, float grid = 0.3f)
        {
            // The longest side is the grain's.
            int axis = width >= height && width >= depth ? 0 : height >= depth ? 1 : 2;
            float length = axis == 0 ? width : axis == 1 ? height : depth;
            float a = (axis == 0 ? height : width) / 2f, b = (axis == 2 ? height : depth) / 2f, half = length / 2f;
            bevel = Math.Min(bevel, 0.45f * 2f * Math.Min(a, Math.Min(b, half)));
            VolumePaint keep = _paint;
            int cuts = Math.Max(1, (int)Math.Ceiling((length - (2f * bevel)) / Math.Max(0.05f, grid)));
            int rows = cuts + 3;
            Begin();
            for (int face = 0; face < 4; face++)
            {
                // A side of the slat: its flat, and the bevel after it, the board's picture running on over it.
                bool wide = (face & 1) == 0;
                float across = wide ? a : b, off = wide ? b : a, sign = face < 2 ? 1f : -1f, edge = 1f - (1.42f * bevel / ((2f * (across - bevel)) + (1.42f * bevel)));
                _paint = paint.On(Cut(paint.Region, length, across * 2f, (seed * 7) + face));
                int start = _m.Vertices;
                for (int i = 0; i < rows; i++)
                {
                    bool tip = i == 0 || i == rows - 1;
                    float along = i == 0 ? -half : i == rows - 1 ? half : -half + bevel + ((length - (2f * bevel)) * (i - 1) / cuts);
                    float inset = tip ? bevel : 0f, s = (along + half) / length;
                    for (int k = 0; k < 3; k++)
                    {
                        // The flat's two edges, then the next side's near edge across the bevel.
                        float u = k == 0 ? -(across - bevel) : k == 1 ? across - bevel : across - inset, v = k == 2 ? off - bevel : off - inset;
                        float nu = k == 2 ? 1f : 0f, nv = k == 2 ? 0f : 1f, na = 0f;
                        if (tip)
                        {
                            (nu, nv, na) = (0f, 0f, i == 0 ? -1f : 1f);
                        }

                        Put(wide, sign, u, v, along, nu, nv, na, s, k == 0 ? 0f : k == 1 ? edge : 1f);
                    }
                }

                for (int i = 0; i < rows - 1; i++)
                {
                    int o = start + (i * 3);
                    Quad(o, o + 1, o + 4, o + 3);
                    Quad(o + 1, o + 2, o + 5, o + 4);
                }
            }

            for (int e = 0; e < 2; e++)
            {
                float sign = e == 0 ? -1f : 1f;
                _paint = ends.On(Cut(ends.Region, a * 2f, b * 2f, (seed * 7) + 5 + e));
                int c0 = Put(true, 1f, -(a - bevel), -(b - bevel), sign * half, 0f, 0f, sign, 0f, 1f), c1 = Put(true, 1f, a - bevel, -(b - bevel), sign * half, 0f, 0f, sign, 1f, 1f);
                int c2 = Put(true, 1f, a - bevel, b - bevel, sign * half, 0f, 0f, sign, 1f, 0f), c3 = Put(true, 1f, -(a - bevel), b - bevel, sign * half, 0f, 0f, sign, 0f, 0f);
                Quad(c0, c1, c2, c3);
            }

            End();
            _paint = keep;

            int Put(bool wideFace, float turn, float u, float v, float along, float nu, float nv, float na, float s, float t)
            {
                // (u, v) across the slat of this side: (p, q) along its cross section's two axes.
                (float p, float q) = wideFace ? (u * turn, v * turn) : (v * turn, -u * turn);
                (float np, float nq) = wideFace ? (nu * turn, nv * turn) : (nv * turn, -nu * turn);
                return axis switch
                {
                    0 => V(along, p, q, na, np, nq, s, t),
                    1 => V(p, along, q, np, na, nq, t, s),
                    _ => V(p, q, along, np, nq, na, s, t),
                };
            }
        }

        /// <summary>A rounded box in one paint on every face.</summary>
        public void Box(float width, float height, float depth, float round, VolumePaint paint, float grid = 0.24f, float rough = 0f, int seed = 0, float across = 0f) =>
            Box(width, height, depth, round, VolumeFaces.All(paint), grid, rough, seed, across);

        /// <summary>
        /// A box round the frame's middle with rounded edges, each face showing its own region whole; its faces divided every
        /// <paramref name="grid"/> cells (they carry the shade of what stands on them), its surface worn inward by up to
        /// <paramref name="rough"/> cells, more at its edges (a hewn stone, an old brick). Up and in depth its steps may be shorter
        /// (<paramref name="across"/>): a long slab's front with no vertex between its top and its foot would take the shade of both.
        /// </summary>
        public void Box(float width, float height, float depth, float round, in VolumeFaces faces, float grid = 0.24f, float rough = 0f, int seed = 0, float across = 0f)
        {
            float hx = width / 2f, hy = height / 2f, hz = depth / 2f, rho = Math.Max(1e-3f, Math.Min(round, 0.96f * Math.Min(hx, Math.Min(hy, hz))));
            VolumePaint keep = _paint;
            Begin();
            for (int f = 0; f < 6; f++)
            {
                _paint = faces[f];
                int a = f / 2, b = (a + 1) % 3, c = (a + 2) % 3;
                float sign = (f & 1) == 0 ? -1f : 1f;
                float side = across > 0f ? across : grid;
                float[] us = Stops(b == 0 ? hx : b == 1 ? hy : hz, rho, b == 0 ? grid : side), vs = Stops(c == 0 ? hx : c == 1 ? hy : hz, rho, c == 0 ? grid : side);
                int start = _m.Vertices;
                for (int i = 0; i < us.Length; i++)
                {
                    for (int j = 0; j < vs.Length; j++)
                    {
                        float px = 0f, py = 0f, pz = 0f;
                        Set(ref px, ref py, ref pz, a, sign * (a == 0 ? hx : a == 1 ? hy : hz));
                        Set(ref px, ref py, ref pz, b, us[i]);
                        Set(ref px, ref py, ref pz, c, vs[j]);
                        (float s, float t) = f switch
                        {
                            0 => (0.5f - (pz / hz / 2f), 0.5f - (py / hy / 2f)),
                            1 => (0.5f + (pz / hz / 2f), 0.5f - (py / hy / 2f)),
                            2 => (0.5f + (px / hx / 2f), 0.5f + (pz / hz / 2f)),
                            3 => (0.5f + (px / hx / 2f), 0.5f - (pz / hz / 2f)),
                            4 => (0.5f + (px / hx / 2f), 0.5f - (py / hy / 2f)),
                            _ => (0.5f - (px / hx / 2f), 0.5f - (py / hy / 2f)),
                        };
                        Rounded(px, py, pz, hx, hy, hz, rho, out float x, out float y, out float z, out float nx, out float ny, out float nz);
                        if (rough > 0f)
                        {
                            Wear(ref x, ref y, ref z, ref nx, ref ny, ref nz, rough, seed);
                        }

                        V(x, y, z, nx, ny, nz, s, t);
                    }
                }

                for (int i = 0; i < us.Length - 1; i++)
                {
                    for (int j = 0; j < vs.Length - 1; j++)
                    {
                        int v0 = start + (i * vs.Length) + j;
                        Quad(v0, v0 + vs.Length, v0 + vs.Length + 1, v0 + 1);
                    }
                }
            }

            End();
            _paint = keep;
        }

        private static void Set(ref float x, ref float y, ref float z, int axis, float value)
        {
            if (axis == 0)
            {
                x = value;
            }
            else if (axis == 1)
            {
                y = value;
            }
            else
            {
                z = value;
            }
        }

        /// <summary>The places across a face: its edges, half way over the rounding, where the flat begins, and every grid step of the flat.</summary>
        private static float[] Stops(float h, float rho, float grid)
        {
            int cuts = Math.Max(1, (int)Math.Ceiling(2f * (h - rho) / Math.Max(0.02f, grid)));
            var stops = new float[cuts + 5];
            stops[0] = -h;
            stops[1] = -(h - (0.586f * rho));
            for (int i = 0; i <= cuts; i++)
            {
                stops[2 + i] = -(h - rho) + (2f * (h - rho) * i / cuts);
            }

            stops[cuts + 3] = h - (0.586f * rho);
            stops[cuts + 4] = h;
            return stops;
        }

        private static void Rounded(float px, float py, float pz, float hx, float hy, float hz, float rho, out float x, out float y, out float z, out float nx, out float ny, out float nz)
        {
            float qx = Math.Max(-(hx - rho), Math.Min(hx - rho, px)), qy = Math.Max(-(hy - rho), Math.Min(hy - rho, py)), qz = Math.Max(-(hz - rho), Math.Min(hz - rho, pz));
            nx = px - qx;
            ny = py - qy;
            nz = pz - qz;
            Unit(ref nx, ref ny, ref nz);
            x = qx + (rho * nx);
            y = qy + (rho * ny);
            z = qz + (rho * nz);
        }

        /// <summary>Wears a surface point inward by a smooth noise, more where its normal leaves an axis (an edge), its normal bent with it.</summary>
        private static void Wear(ref float x, ref float y, ref float z, ref float nx, ref float ny, ref float nz, float amount, int seed)
        {
            const float Fine = 5.5f, E = 0.02f;
            float edge = 1f - Math.Max(Math.Abs(nx), Math.Max(Math.Abs(ny), Math.Abs(nz)));
            float gain = amount * (0.45f + (2.2f * edge));
            float d = Noise.Fbm(x * Fine, y * Fine, z * Fine, seed, 2);
            float dx = Noise.Fbm((x + E) * Fine, y * Fine, z * Fine, seed, 2) - d, dy = Noise.Fbm(x * Fine, (y + E) * Fine, z * Fine, seed, 2) - d, dz = Noise.Fbm(x * Fine, y * Fine, (z + E) * Fine, seed, 2) - d;
            float depth = gain * (0.5f + (0.5f * d));
            float ox = nx, oy = ny, oz = nz;
            x -= ox * depth;
            y -= oy * depth;
            z -= oz * depth;
            float k = 0.5f * gain / E;
            nx += dx * k;
            ny += dy * k;
            nz += dz * k;
            Unit(ref nx, ref ny, ref nz);
        }

        // ================= Balls and stones =================

        /// <summary>
        /// A ball or anything like one (an apple, a stone, a pot's belly) round the frame's middle: half sizes
        /// (<paramref name="rx"/>, <paramref name="ry"/>, <paramref name="rz"/>), and with <paramref name="shape"/> each direction's
        /// share of them (a dimple, lumps; at most 1 to stay inside a collider of those sizes). Its paint's region holds the six
        /// sides of a cube round it (<see cref="SheetPainter.Ball"/> paints it by direction, so nothing pinches or stretches).
        /// What is hollow has to be a part of its own to be drawn behind the edge round it: <paramref name="hollow"/> says which
        /// directions lie in it (an apple's dimple), and they are built as a second part.
        /// </summary>
        public void Ball(float rx, float ry, float rz, VolumePaint paint, Func<float, float, float, float>? shape = null, int grid = 7, Func<float, float, float, bool>? hollow = null)
        {
            if (hollow != null)
            {
                Ball(rx, ry, rz, paint, shape, grid, hollow, true);
                Ball(rx, ry, rz, paint, shape, grid, hollow, false);
                return;
            }

            Ball(rx, ry, rz, paint, shape, grid, null, false);
        }

        private void Ball(float rx, float ry, float rz, VolumePaint paint, Func<float, float, float, float>? shape, int grid, Func<float, float, float, bool>? hollow, bool inside)
        {
            VolumePaint keep = _paint;
            var at = new int[(grid + 1) * (grid + 1)];
            var used = new bool[at.Length];
            Begin();
            for (int f = 0; f < 6; f++)
            {
                _paint = paint.Region.Plain ? paint : paint.On(paint.Region.Part((f % 3) / 3f, (f / 3) / 2f, ((f % 3) + 1) / 3f, ((f / 3) + 1) / 2f));
                Array.Clear(used, 0, used.Length);
                for (int i = 0; i < grid; i++)
                {
                    for (int j = 0; j < grid; j++)
                    {
                        CubeDirection(f, (i + 0.5f) / grid, (j + 0.5f) / grid, out float mx, out float my, out float mz);
                        if (hollow == null || hollow(mx, my, mz) == inside)
                        {
                            int a = (i * (grid + 1)) + j;
                            used[a] = used[a + 1] = used[a + grid + 1] = used[a + grid + 2] = true;
                        }
                    }
                }

                for (int i = 0; i <= grid; i++)
                {
                    for (int j = 0; j <= grid; j++)
                    {
                        if (!used[(i * (grid + 1)) + j])
                        {
                            continue;
                        }

                        at[(i * (grid + 1)) + j] = _m.Vertices;
                        float s = i / (float)grid, t = j / (float)grid;
                        CubeDirection(f, s, t, out float dx, out float dy, out float dz);
                        Point(dx, dy, dz, out float x, out float y, out float z);

                        // The normal from two neighbours on the surface.
                        const float E = 0.02f;
                        float ux = Math.Abs(dy) < 0.9f ? 0f : 1f, uy = Math.Abs(dy) < 0.9f ? 1f : 0f;
                        float ex = -(uy * dz), ey = ux * dz, ez = (uy * dx) - (ux * dy);
                        Unit(ref ex, ref ey, ref ez);
                        float gx = (dy * ez) - (dz * ey), gy = (dz * ex) - (dx * ez), gz = (dx * ey) - (dy * ex);
                        Around(dx, dy, dz, ex, ey, ez, E, out float ax, out float ay, out float az);
                        Around(dx, dy, dz, ex, ey, ez, -E, out float bx, out float by, out float bz);
                        Around(dx, dy, dz, gx, gy, gz, E, out float cx, out float cy, out float cz);
                        Around(dx, dy, dz, gx, gy, gz, -E, out float hx, out float hy, out float hz);
                        float px = ax - bx, py = ay - by, pz = az - bz, qx = cx - hx, qy = cy - hy, qz = cz - hz;
                        float nx = (py * qz) - (pz * qy), ny = (pz * qx) - (px * qz), nz = (px * qy) - (py * qx);
                        if ((nx * dx) + (ny * dy) + (nz * dz) < 0f)
                        {
                            (nx, ny, nz) = (-nx, -ny, -nz);
                        }

                        V(x, y, z, nx, ny, nz, s, t);
                    }
                }

                for (int i = 0; i < grid; i++)
                {
                    for (int j = 0; j < grid; j++)
                    {
                        CubeDirection(f, (i + 0.5f) / grid, (j + 0.5f) / grid, out float mx, out float my, out float mz);
                        if (hollow == null || hollow(mx, my, mz) == inside)
                        {
                            int a = (i * (grid + 1)) + j;
                            Quad(at[a], at[a + grid + 1], at[a + grid + 2], at[a + 1]);
                        }
                    }
                }
            }

            End();
            _paint = keep;

            void Point(float dx, float dy, float dz, out float x, out float y, out float z)
            {
                float k = shape == null ? 1f : shape(dx, dy, dz);
                x = dx * rx * k;
                y = dy * ry * k;
                z = dz * rz * k;
            }

            void Around(float dx, float dy, float dz, float ex, float ey, float ez, float e, out float x, out float y, out float z)
            {
                float ax = dx + (ex * e), ay = dy + (ey * e), az = dz + (ez * e);
                Unit(ref ax, ref ay, ref az);
                Point(ax, ay, az, out x, out y, out z);
            }
        }

        /// <summary>
        /// The direction at (s, t) of a side of the cube round a ball (0 front, 1 right, 2 back, 3 left, 4 top, 5 bottom; s to the
        /// right and t down as that side is seen from outside), spread evenly over the ball.
        /// </summary>
        public static void CubeDirection(int side, float s, float t, out float x, out float y, out float z)
        {
            float u = MathF.Tan(((s * 2f) - 1f) * MathF.PI / 4f), v = MathF.Tan((1f - (t * 2f)) * MathF.PI / 4f);
            (x, y, z) = side switch
            {
                0 => (u, v, -1f),
                1 => (1f, v, u),
                2 => (-u, v, 1f),
                3 => (-1f, v, -u),
                4 => (u, 1f, v),
                _ => (u, -1f, -v),
            };
            Unit(ref x, ref y, ref z);
        }

        // ================= Panels, leaves, labels =================

        /// <summary>
        /// A flat panel of any outline (x, y pairs round the point (<paramref name="cx"/>, <paramref name="cy"/>), which sees the
        /// whole of it: a birdhouse's gable front, a sole, a star), <paramref name="thickness"/> cells thick along the frame's z
        /// round its middle, with a round hole of <paramref name="hole"/> cells at that point (none at 0): its front (−z) and back
        /// show <paramref name="face"/>'s region over the outline's box, its edges and the hole's wall <paramref name="edge"/>; with
        /// <paramref name="edgeAt"/> each stretch of its edge the paint it gives for its middle (x, y) (a snapped board: its long sides
        /// and its torn end).
        /// </summary>
        public void Panel(float[] outline, float thickness, float bevel, VolumePaint face, VolumePaint edge, float cx = 0f, float cy = 0f, float hole = 0f, Func<float, float, VolumePaint>? edgeAt = null)
        {
            int n = outline.Length / 2;
            float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
            var angles = new List<(double Angle, int Corner)>();
            for (int i = 0; i < n; i++)
            {
                minX = Math.Min(minX, outline[i * 2]);
                maxX = Math.Max(maxX, outline[i * 2]);
                minY = Math.Min(minY, outline[(i * 2) + 1]);
                maxY = Math.Max(maxY, outline[(i * 2) + 1]);
                angles.Add((Math.Atan2(outline[(i * 2) + 1] - cy, outline[i * 2] - cx), i));
            }

            int samples = hole > 0f ? 24 : 0;
            for (int i = 0; i < samples; i++)
            {
                double a = ((i + 0.5) * 2.0 * Math.PI / samples) - Math.PI;
                bool near = false;
                foreach ((double other, int corner) in angles)
                {
                    near |= corner >= 0 && Math.Abs(other - a) < 0.08;
                }

                if (!near)
                {
                    angles.Add((a, -1));
                }
            }

            angles.Sort((a, b) => a.Angle.CompareTo(b.Angle));
            int count = angles.Count;
            var px = new float[count];
            var py = new float[count];
            for (int i = 0; i < count; i++)
            {
                (double angle, int corner) = angles[i];
                if (corner >= 0)
                {
                    (px[i], py[i]) = (outline[corner * 2], outline[(corner * 2) + 1]);
                    continue;
                }

                float dx = (float)Math.Cos(angle), dy = (float)Math.Sin(angle), far = float.MaxValue;
                for (int e = 0; e < n; e++)
                {
                    float ax = outline[e * 2] - cx, ay = outline[(e * 2) + 1] - cy, bx = outline[((e + 1) % n) * 2] - cx, by = outline[(((e + 1) % n) * 2) + 1] - cy;
                    float ex = bx - ax, ey = by - ay, det = (dx * ey) - (dy * ex);
                    if (Math.Abs(det) < 1e-9f)
                    {
                        continue;
                    }

                    float r = ((ax * ey) - (ay * ex)) / det, q = ((ax * dy) - (ay * dx)) / det;
                    if (r > 0f && q >= -1e-4f && q <= 1.0001f)
                    {
                        far = Math.Min(far, r);
                    }
                }

                (px[i], py[i]) = (cx + (dx * far), cy + (dy * far));
            }

            VolumePaint keep = _paint;
            float half = thickness / 2f;
            Begin();
            for (int back = 0; back < 2; back++)
            {
                _paint = face;
                float z = back == 0 ? -half : half, nz = back == 0 ? -1f : 1f;
                int ring = _m.Vertices;
                for (int i = 0; i < count; i++)
                {
                    float dx = px[i] - cx, dy = py[i] - cy, l = Math.Max(1e-5f, MathF.Sqrt((dx * dx) + (dy * dy)));
                    float ix = px[i] - (dx / l * bevel), iy = py[i] - (dy / l * bevel), hx = cx + (dx / l * hole), hy = cy + (dy / l * hole);
                    Flat(hx, hy, z, nz, back);
                    Flat(ix, iy, z, nz, back);
                }

                for (int i = 0; i < count; i++)
                {
                    int a = ring + (i * 2), b = ring + (((i + 1) % count) * 2);
                    Quad(a, a + 1, b + 1, b);
                }
            }

            _paint = edge;
            for (int i = 0; i < count; i++)
            {
                int j = (i + 1) % count;
                float ex = px[j] - px[i], ey = py[j] - py[i], el = MathF.Sqrt((ex * ex) + (ey * ey));
                if (el < 1e-5f)
                {
                    continue;
                }

                _paint = edgeAt != null ? edgeAt((px[i] + px[j]) / 2f, (py[i] + py[j]) / 2f) : edge;

                // Outward from the middle.
                float nx = ey / el, ny = -ex / el;
                if ((nx * (px[i] - cx)) + (ny * (py[i] - cy)) < 0f)
                {
                    (nx, ny) = (-nx, -ny);
                }

                int start = _m.Vertices;
                for (int e = 0; e < 2; e++)
                {
                    float x = e == 0 ? px[i] : px[j], y = e == 0 ? py[i] : py[j];
                    float dx = x - cx, dy = y - cy, l = Math.Max(1e-5f, MathF.Sqrt((dx * dx) + (dy * dy)));
                    float ix = x - (dx / l * bevel), iy = y - (dy / l * bevel);
                    V(ix, iy, -half, 0f, 0f, -1f, e, 0f);
                    V(x, y, -half + bevel, nx, ny, 0f, e, 0.1f);
                    V(x, y, half - bevel, nx, ny, 0f, e, 0.9f);
                    V(ix, iy, half, 0f, 0f, 1f, e, 1f);
                }

                for (int k = 0; k < 3; k++)
                {
                    Quad(start + k, start + 4 + k, start + 5 + k, start + 1 + k);
                }
            }

            End();
            _paint = edge;
            if (hole > 0f)
            {
                Begin();
                int start = _m.Vertices;
                for (int i = 0; i <= count; i++)
                {
                    float dx = px[i % count] - cx, dy = py[i % count] - cy, l = Math.Max(1e-5f, MathF.Sqrt((dx * dx) + (dy * dy)));
                    dx /= l;
                    dy /= l;
                    V(cx + (dx * hole), cy + (dy * hole), -half, -dx, -dy, 0f, i / (float)count, 0f);
                    V(cx + (dx * hole), cy + (dy * hole), half, -dx, -dy, 0f, i / (float)count, 1f);
                }

                for (int i = 0; i < count; i++)
                {
                    Quad(start + (i * 2), start + (i * 2) + 2, start + (i * 2) + 3, start + (i * 2) + 1);
                }

                End();
            }

            _paint = keep;

            void Flat(float x, float y, float z, float nz, int side)
            {
                float s = (x - minX) / Math.Max(1e-5f, maxX - minX), t = (maxY - y) / Math.Max(1e-5f, maxY - minY);
                V(x, y, z, 0f, 0f, nz, side == 0 ? s : 1f - s, t);
            }
        }

        /// <summary>
        /// A leaf or a petal from (x, y, z) along a direction, its face toward a normal: <paramref name="length"/> by
        /// <paramref name="width"/>, bent back by <paramref name="bend"/> cells at its tip and folded along its middle by
        /// <paramref name="fold"/>, seen from both sides; its widest place at <paramref name="belly"/> of its length. Its region runs
        /// from the stem (t = 1) to the tip (t = 0).
        /// </summary>
        public void Leaf(float x, float y, float z, float dx, float dy, float dz, float nx, float ny, float nz, float length, float width, VolumePaint paint, float bend = 0f, float fold = 0.25f, float belly = 0.45f)
        {
            Unit(ref dx, ref dy, ref dz);
            float d = (nx * dx) + (ny * dy) + (nz * dz);
            nx -= d * dx;
            ny -= d * dy;
            nz -= d * dz;
            Unit(ref nx, ref ny, ref nz);
            float wx = (dy * nz) - (dz * ny), wy = (dz * nx) - (dx * nz), wz = (dx * ny) - (dy * nx);
            const int Rows = 7;
            VolumePaint keep = _paint;
            _paint = paint;
            for (int face = 0; face < 2; face++)
            {
                Begin();
                float sign = face == 0 ? 1f : -1f;
                int start = _m.Vertices;
                for (int i = 0; i <= Rows; i++)
                {
                    float t = i / (float)Rows, back = -bend * t * t, lean = 2f * bend * t / Math.Max(1e-4f, length);
                    float q = t < belly ? t / belly : (1f - t) / (1f - belly);
                    float hw = width / 2f * MathF.Sin(MathF.Min(1f, MathF.Max(0f, q)) * MathF.PI / 2f);
                    for (int k = -1; k <= 1; k++)
                    {
                        float across = k * hw, lift = back - (Math.Abs(k) * hw * -fold);
                        float px = x + (dx * length * t) + (wx * across) + (nx * lift), py = y + (dy * length * t) + (wy * across) + (ny * lift), pz = z + (dz * length * t) + (wz * across) + (nz * lift);
                        float ax = nx + (dx * lean) - (wx * k * fold), ay = ny + (dy * lean) - (wy * k * fold), az = nz + (dz * lean) - (wz * k * fold);
                        V(px, py, pz, ax * sign, ay * sign, az * sign, 0.5f + (0.5f * k * hw * 2f / Math.Max(1e-5f, width)), 1f - t);
                    }
                }

                for (int i = 0; i < Rows; i++)
                {
                    int o = start + (i * 3);
                    Quad(o, o + 1, o + 4, o + 3);
                    Quad(o + 1, o + 2, o + 5, o + 4);
                }

                End();
            }

            _paint = keep;
        }

        /// <summary>
        /// A label or a band laid round a turned body: from radius <paramref name="r0"/> at height <paramref name="y0"/> (its
        /// bottom) to <paramref name="r1"/> at <paramref name="y1"/>, over <paramref name="share"/> of the way round, its middle at
        /// <paramref name="turn"/> radians from the front; its region (or one of the owner's pictures, <paramref name="picture"/>)
        /// over it, <paramref name="lift"/> cells off the body.
        /// </summary>
        public void Band(float r0, float y0, float r1, float y1, float share, VolumePaint paint, float turn = 0f, int picture = -1, float lift = 0.006f, int segments = 24)
        {
            VolumePaint keep = _paint;
            _paint = paint;
            _picture = picture >= 0 ? SlingshotPhysicsMatcaps.Picture(picture) : -1;
            float dr = r1 - r0, dy = y1 - y0, l = Math.Max(1e-5f, MathF.Sqrt((dr * dr) + (dy * dy))), nr = dy / l, ny = -dr / l;
            int columns = Math.Max(2, (int)Math.Ceiling(segments * share));
            Begin();
            int start = _m.Vertices;
            for (int c = 0; c <= columns; c++)
            {
                float s = c / (float)columns;
                double a = Math.PI + turn + ((s - 0.5) * share * 2.0 * Math.PI);
                float x = -(float)Math.Sin(a), z = (float)Math.Cos(a);
                V(x * (r0 + (nr * lift)), y0 + (ny * lift), z * (r0 + (nr * lift)), x * nr, ny, z * nr, s, 1f);
                V(x * (r1 + (nr * lift)), y1 + (ny * lift), z * (r1 + (nr * lift)), x * nr, ny, z * nr, s, 0f);
            }

            for (int c = 0; c < columns; c++)
            {
                Quad(start + (c * 2), start + (c * 2) + 2, start + (c * 2) + 3, start + (c * 2) + 1);
            }

            End();
            _picture = -1;
            _paint = keep;
        }

        /// <summary>
        /// A flat round picture (a lid's top, a badge) facing the frame's +y at height <paramref name="y"/>: its region, or one of
        /// the owner's pictures (<paramref name="picture"/>, the disc <paramref name="share"/> of its side across), the picture's top
        /// at the back.
        /// </summary>
        public void Disc(float radius, float y, VolumePaint paint, int picture = -1, float share = 1f, float dome = 0f, int segments = 28)
        {
            VolumePaint keep = _paint;
            _paint = paint;
            _picture = picture >= 0 ? SlingshotPhysicsMatcaps.Picture(picture) : -1;
            Begin();
            int previous = V(0f, y + dome, 0f, 0f, 1f, 0f, 0.5f, 0.5f), rings = dome > 0f ? 3 : 1;
            for (int ring = 1; ring <= rings; ring++)
            {
                float k = ring / (float)rings, r = radius * k, lift = dome * (1f - (k * k)), lean = 2f * dome * k / Math.Max(1e-4f, radius);
                int start = _m.Vertices;
                for (int c = 0; c <= segments; c++)
                {
                    double a = c * 2.0 * Math.PI / segments;
                    float x = -(float)Math.Sin(a), z = (float)Math.Cos(a);
                    V(x * r, y + lift, z * r, x * lean, 1f, z * lean, 0.5f + (0.5f * share * x * k), 0.5f - (0.5f * share * z * k));
                }

                _rings.Add((start, segments + 1, true));
                for (int c = 0; c < segments; c++)
                {
                    if (ring == 1)
                    {
                        Tri(previous, start + c, start + c + 1);
                    }
                    else
                    {
                        Quad(previous + c, previous + c + 1, start + c + 1, start + c);
                    }
                }

                previous = start;
            }

            End();
            _picture = -1;
            _paint = keep;
        }

        // ================= Finishing =================

        /// <summary>Closes the form: its edges, its reach, how open each vertex is among its own parts.</summary>
        internal VolumeModel Build()
        {
            VolumeModel m = _m;
            Divide();
            Weld(m);
            FindEdges(m);
            float reach = 0f;
            bool own = true;
            for (int i = 0; i < m.Vertices; i++)
            {
                reach = Math.Max(reach, (m.X[i] * m.X[i]) + (m.Y[i] * m.Y[i]) + (m.Z[i] * m.Z[i]));
            }

            for (int p = 0; p < m.PieceCount; p++)
            {
                ref VolumeModel.Piece piece = ref m.Pieces[p];
                for (int k = piece.First * 3; k < (piece.First + piece.Count) * 3 && !piece.Glossy; k++)
                {
                    piece.Glossy = m.Gloss[m.Tri[k]] > 0 && SlingshotPhysicsFormLight.Glossy((VolumeFamily)m.Family[m.Tri[k]]);
                }

                m.Glossy |= piece.Glossy;
                for (int k = piece.First * 3; k < (piece.First + piece.Count) * 3 && piece.Glossy; k++)
                {
                    int v = m.Tri[k];
                    own &= m.Gloss[v] == 0 || !SlingshotPhysicsFormLight.Glossy((VolumeFamily)m.Family[v]) || m.Sheet.Glints((VolumeFamily)m.Family[v]);
                }
            }

            m.Reach = MathF.Sqrt(reach);
            Openness(m);
            EvenRings(m);
            Unfold(m);
            m.OwnGlints = m.Glossy && own;
            Trim(m);
            return m;
        }

        /// <summary>
        /// The longest a triangle's side may be (cells): the sun's shadows are asked at the vertices (<see cref="VolumeSun"/>), so a tin's
        /// long side or a slab's front needs some between its ends, or an acorn's shadow would fall through. A form of
        /// many long thin parts (a crate of slats) is cut only on its outside, where shadows fall, and in longer steps if that is
        /// still too much, so that it has no more than about <see cref="Enough"/> triangles (or a few more than it was made of).
        /// </summary>
        private const float Longest = 0.18f;

        private const int Enough = 1700;

        /// <summary>
        /// Cuts every triangle with a longer side than <see cref="Longest"/> at the middles of its long sides, until none is left (but an emblem's, which has points enough round it). A side is
        /// cut the same in both the triangles it belongs to, so nothing opens; the pieces stay in their triangles' order.
        /// </summary>
        private void Divide()
        {
            VolumeModel m = _m;
            float longest = Longest;
            bool shell = false;
            (float X0, float X1, float Y0, float Y1, float Z0, float Z1) box = Bounds();
            shell = Cut(longest) > Math.Max(Enough, m.Triangles);
            while (longest < 4f && Cut(longest) > Math.Max(Enough, m.Triangles + 300))
            {
                longest *= 1.25f;
            }

            var middles = new Dictionary<(int, int), int>();
            for (int pass = 0; pass < 5; pass++)
            {
                bool any = false;
                for (int p = 0; p < m.PieceCount && !any; p++)
                {
                    VolumeModel.Piece piece = m.Pieces[p];
                    for (int k = piece.First * 3; k < (piece.First + piece.Count) * 3 && !any && !piece.Whole; k++)
                    {
                        any = Long(m.Tri[k], m.Tri[(k / 3 * 3) + ((k + 1) % 3)]);
                    }
                }

                if (!any)
                {
                    return;
                }

                int count = m.Triangles, was = 0;
                int[] tri = m.Tri, picture = m.Picture;
                float[] fx = m.Fx, fy = m.Fy, fz = m.Fz;
                m.Tri = new int[tri.Length * 2];
                m.Fx = new float[tri.Length];
                m.Fy = new float[tri.Length];
                m.Fz = new float[tri.Length];
                m.Picture = new int[tri.Length];
                m.Triangles = 0;
                middles.Clear();
                for (int p = 0; p < m.PieceCount; p++)
                {
                    ref VolumeModel.Piece piece = ref m.Pieces[p];
                    int first = m.Triangles;
                    for (int t = piece.First; t < piece.First + piece.Count; t++)
                    {
                        _picture = picture[t];
                        int a = tri[t * 3], b = tri[(t * 3) + 1], c = tri[(t * 3) + 2], made = m.Triangles;
                        int ab = !piece.Whole && Long(a, b) ? Middle(a, b) : -1, bc = !piece.Whole && Long(b, c) ? Middle(b, c) : -1, ca = !piece.Whole && Long(c, a) ? Middle(c, a) : -1;
                        if (ab < 0 && bc >= 0)
                        {
                            // Turned so the first cut side comes first.
                            (a, b, c, ab, bc, ca) = (b, c, a, bc, ca, ab);
                        }
                        else if (ab < 0 && ca >= 0)
                        {
                            (a, b, c, ab, bc, ca) = (c, a, b, ca, ab, bc);
                        }

                        if (ab < 0)
                        {
                            Tri(a, b, c);
                        }
                        else if (bc < 0 && ca < 0)
                        {
                            Tri(a, ab, c);
                            Tri(ab, b, c);
                        }
                        else if (bc >= 0 && ca >= 0)
                        {
                            Tri(a, ab, ca);
                            Tri(ab, b, bc);
                            Tri(ca, bc, c);
                            Tri(ab, bc, ca);
                        }
                        else if (bc >= 0)
                        {
                            Tri(ab, b, bc);
                            Quad(a, ab, bc, c);
                        }
                        else
                        {
                            Tri(a, ab, ca);
                            Quad(ab, b, c, ca);
                        }

                        // Its pieces look where it was made to look: a part of a recess, or of an emblem, is seen with the side it is on.
                        for (; made < m.Triangles; made++)
                        {
                            (m.Fx[made], m.Fy[made], m.Fz[made]) = (fx[t], fy[t], fz[t]);
                        }
                    }

                    piece.First = first;
                    piece.Count = m.Triangles - first;
                    was += piece.Count;
                }

                _picture = -1;
                if (was < count)
                {
                    throw new InvalidOperationException("a form's triangles belong to its pieces");
                }
            }

            // About how many triangles there would be with no side longer than this.
            float Cut(float most)
            {
                float sum = 0f;
                for (int p = 0; p < m.PieceCount; p++)
                {
                    sum += m.Pieces[p].Whole ? m.Pieces[p].Count : Pieces(m.Pieces[p], most);
                }

                return sum;
            }

            float Pieces(in VolumeModel.Piece piece, float most)
            {
                float sum = 0f;
                for (int t = piece.First; t < piece.First + piece.Count; t++)
                {
                    float p = Halves(m.Tri[t * 3], m.Tri[(t * 3) + 1], most), q = Halves(m.Tri[(t * 3) + 1], m.Tri[(t * 3) + 2], most), r = Halves(m.Tri[(t * 3) + 2], m.Tri[t * 3], most), least = Math.Min(p, Math.Min(q, r)), long1 = Math.Max(p, Math.Max(q, r)), long2 = p + q + r - least - long1;
                    sum += least < 1.5f ? long1 + long2 - 1f : long1 * long2;
                }

                return sum;
            }

            float Halves(int a, int b, float most)
            {
                if (shell && !Outside(a, b))
                {
                    return 1f;
                }

                float l = MathF.Sqrt(Sq(m.X[a] - m.X[b]) + Sq(m.Y[a] - m.Y[b]) + Sq(m.Z[a] - m.Z[b])), n = 1f;
                for (; l > most; l /= 2f)
                {
                    n *= 2f;
                }

                return n;
            }

            (float, float, float, float, float, float) Bounds()
            {
                float x0 = float.MaxValue, x1 = float.MinValue, y0 = float.MaxValue, y1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue;
                for (int i = 0; i < m.Vertices; i++)
                {
                    (x0, x1) = (Math.Min(x0, m.X[i]), Math.Max(x1, m.X[i]));
                    (y0, y1) = (Math.Min(y0, m.Y[i]), Math.Max(y1, m.Y[i]));
                    (z0, z1) = (Math.Min(z0, m.Z[i]), Math.Max(z1, m.Z[i]));
                }

                return (x0, x1, y0, y1, z0, z1);
            }

            // Whether a side lies on one of its box's six sides: what the sun and other things' shadows reach.
            bool Outside(int a, int b)
            {
                const float Near = 0.06f;
                return Math.Max(m.X[a], m.X[b]) < box.X0 + Near || Math.Min(m.X[a], m.X[b]) > box.X1 - Near || Math.Max(m.Y[a], m.Y[b]) < box.Y0 + Near || Math.Min(m.Y[a], m.Y[b]) > box.Y1 - Near
                    || Math.Max(m.Z[a], m.Z[b]) < box.Z0 + Near || Math.Min(m.Z[a], m.Z[b]) > box.Z1 - Near;
            }

            bool Long(int a, int b) => (!shell || Outside(a, b)) && Sq(m.X[a] - m.X[b]) + Sq(m.Y[a] - m.Y[b]) + Sq(m.Z[a] - m.Z[b]) > longest * longest;

            int Middle(int a, int b)
            {
                (int, int) key = a < b ? (a, b) : (b, a);
                if (middles.TryGetValue(key, out int made))
                {
                    return made;
                }

                int i = Room();
                float nx = m.Nx[a] + m.Nx[b], ny = m.Ny[a] + m.Ny[b], nz = m.Nz[a] + m.Nz[b];
                Unit(ref nx, ref ny, ref nz);
                (m.X[i], m.Y[i], m.Z[i]) = ((m.X[a] + m.X[b]) / 2f, (m.Y[a] + m.Y[b]) / 2f, (m.Z[a] + m.Z[b]) / 2f);
                (m.Nx[i], m.Ny[i], m.Nz[i]) = (nx, ny, nz);
                (m.S[i], m.T[i]) = ((m.S[a] + m.S[b]) / 2f, (m.T[a] + m.T[b]) / 2f);
                m.Color[i] = m.Color[a].Equals(m.Color[b]) ? m.Color[a] : m.Color[a].Mix(m.Color[b], 0.5f);
                m.Family[i] = m.Family[a];
                m.Gloss[i] = (byte)((m.Gloss[a] + m.Gloss[b]) / 2);
                m.Tall[i] = m.Tall[a] >= 0f && m.Tall[b] >= 0f ? (m.Tall[a] + m.Tall[b]) / 2f : -1f;
                m.Open[i] = 255;
                return middles[key] = i;
            }
        }

        /// <summary>Gives back the room the arrays grew past what the form took: a hundred forms are kept for a page.</summary>
        private static void Trim(VolumeModel m)
        {
            int v = m.Vertices, t = m.Triangles;
            Array.Resize(ref m.X, v);
            Array.Resize(ref m.Y, v);
            Array.Resize(ref m.Z, v);
            Array.Resize(ref m.Nx, v);
            Array.Resize(ref m.Ny, v);
            Array.Resize(ref m.Nz, v);
            Array.Resize(ref m.S, v);
            Array.Resize(ref m.T, v);
            Array.Resize(ref m.Color, v);
            Array.Resize(ref m.Family, v);
            Array.Resize(ref m.Gloss, v);
            Array.Resize(ref m.Open, v);
            Array.Resize(ref m.Tall, v);
            Array.Resize(ref m.Weld, v);
            Array.Resize(ref m.Tri, t * 3);
            Array.Resize(ref m.Fx, t);
            Array.Resize(ref m.Fy, t);
            Array.Resize(ref m.Fz, t);
            Array.Resize(ref m.Picture, t);
            Array.Resize(ref m.EdgeA0, m.Edges);
            Array.Resize(ref m.EdgeB0, m.Edges);
            Array.Resize(ref m.EdgeA1, m.Edges);
            Array.Resize(ref m.EdgeB1, m.Edges);
            Array.Resize(ref m.EdgeT0, m.Edges);
            Array.Resize(ref m.EdgeT1, m.Edges);
            Array.Resize(ref m.Pieces, m.PieceCount);
        }

        /// <summary>
        /// Evens out each ring's light among the form's own parts: what is asked in a few directions differs a little from one vertex
        /// to the next, which would show as spokes on a round flat (tea, a lid) and as stripes on a turned side.
        /// </summary>
        private void EvenRings(VolumeModel m)
        {
            var next = new byte[64];
            foreach ((int first, int count, bool flat) in _rings)
            {
                int n = count - 1;
                if (flat)
                {
                    int sum = 0;
                    for (int i = 0; i < n; i++)
                    {
                        sum += m.Open[first + i];
                    }

                    for (int i = 0; i < count; i++)
                    {
                        m.Open[first + i] = (byte)((sum + (n / 2)) / n);
                    }

                    continue;
                }

                // Round the ring twice by thirds (its first and last vertex are one place).
                next = next.Length < count ? new byte[count] : next;
                for (int pass = 0; pass < 2; pass++)
                {
                    for (int i = 0; i < n; i++)
                    {
                        next[i] = (byte)((m.Open[first + i] + m.Open[first + ((i + 1) % n)] + m.Open[first + ((i + n - 1) % n)] + 1) / 3);
                    }

                    for (int i = 0; i < count; i++)
                    {
                        m.Open[first + i] = next[i % n];
                    }
                }

                // Where the ring's picture starts again two vertices share a place.
                for (int i = 0; i < n; i++)
                {
                    if (m.Weld[first + i] == m.Weld[first + i + 1])
                    {
                        m.Open[first + i] = m.Open[first + i + 1];
                    }
                }
            }
        }

        /// <summary>
        /// Gives every triangle a size on its picture: one whose corners fall on a line there (a plain surface seen along its own
        /// spread, a bevel) is not drawn by every canvas, and the page would show through. A hair of a texel is enough.
        /// </summary>
        private static void Unfold(VolumeModel m)
        {
            for (int pass = 0; pass < 6; pass++)
            {
                bool any = false;
                for (int t = 0; t < m.Triangles; t++)
                {
                    if (Math.Abs(m.OnSheet(t)) >= VolumeModel.Smallest)
                    {
                        continue;
                    }

                    any = true;
                    float w = m.Picture[t] < 0 ? m.Sheet.Width : 256f, h = m.Picture[t] < 0 ? m.Sheet.Height : 256f;

                    // The corner off the longest side, moved across that side.
                    int far = 0;
                    float longest = -1f, across = 0f, down = 0f;
                    for (int k = 0; k < 3; k++)
                    {
                        int a = m.Tri[(t * 3) + ((k + 1) % 3)], b = m.Tri[(t * 3) + ((k + 2) % 3)];
                        float ds = (m.S[b] - m.S[a]) * w, dt = (m.T[b] - m.T[a]) * h, l = MathF.Sqrt((ds * ds) + (dt * dt));
                        if (l > longest)
                        {
                            longest = l;
                            far = m.Tri[(t * 3) + k];
                            (across, down) = l > 1e-4f ? (-dt / l, ds / l) : (0f, 1f);
                        }
                    }

                    float by = 0.08f + (0.04f * pass);
                    if (longest < 0.05f)
                    {
                        // All in one place: a second corner goes along too.
                        int other = far == m.Tri[t * 3] ? m.Tri[(t * 3) + 1] : m.Tri[t * 3];
                        m.S[other] += by * down / w;
                        m.T[other] -= by * across / h;
                    }

                    by *= m.OnSheet(t) < 0f ? -1f : 1f;
                    m.S[far] += by * across / w;
                    m.T[far] += by * down / h;
                }

                if (!any)
                {
                    return;
                }
            }
        }

        private static void Weld(VolumeModel m)
        {
            m.Weld = new int[m.Vertices];
            var places = new Dictionary<(int, int, int), int>(m.Vertices);
            for (int i = 0; i < m.Vertices; i++)
            {
                (int, int, int) key = ((int)MathF.Round(m.X[i] * 5000f), (int)MathF.Round(m.Y[i] * 5000f), (int)MathF.Round(m.Z[i] * 5000f));
                if (!places.TryGetValue(key, out int first))
                {
                    places[key] = first = i;
                }

                m.Weld[i] = first;
            }
        }

        private static void FindEdges(VolumeModel m)
        {
            var open = new Dictionary<(int A, int B), int>();
            int most = m.Triangles * 3;
            m.EdgeA0 = new int[most];
            m.EdgeB0 = new int[most];
            m.EdgeA1 = new int[most];
            m.EdgeB1 = new int[most];
            m.EdgeT0 = new int[most];
            m.EdgeT1 = new int[most];
            int edges = 0;
            for (int p = 0; p < m.PieceCount; p++)
            {
                for (int t = m.Pieces[p].First; t < m.Pieces[p].First + m.Pieces[p].Count; t++)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        int a = m.Tri[(t * 3) + k], b = m.Tri[(t * 3) + ((k + 1) % 3)], wa = m.Weld[a], wb = m.Weld[b];
                        if (wa == wb)
                        {
                            continue;
                        }

                        // The same edge the other way round is its neighbour's (their outsides agree), of any piece.
                        (int, int) other = (wb, wa);
                        if (open.TryGetValue(other, out int e))
                        {
                            m.EdgeT1[e] = t;
                            m.EdgeA1[e] = a;
                            m.EdgeB1[e] = b;
                            open.Remove(other);
                            continue;
                        }

                        m.EdgeA0[edges] = a;
                        m.EdgeB0[edges] = b;
                        m.EdgeA1[edges] = a;
                        m.EdgeB1[edges] = b;
                        m.EdgeT0[edges] = t;
                        m.EdgeT1[edges] = -1;
                        open[(wa, wb)] = edges;
                        edges++;
                    }
                }
            }

            m.Edges = edges;
        }

        /// <summary>
        /// How open each vertex is to the sky among the form's own parts (a crate's inside, under a lid, where a handle meets a
        /// cup): the form's depth from 26 directions round it, and the share of those a vertex faces that reach it, by how squarely
        /// it faces them.
        /// </summary>
        private static void Openness(VolumeModel m)
        {
            const int Directions = 26, Side = 44;
            int n = m.Vertices;
            if (n == 0 || m.Triangles == 0)
            {
                return;
            }

            var seen = new float[n];
            var all = new float[n];
            var depth = new float[Side * Side];

            // Each vertex asks from a little inside its own surface: one where tea meets the cup asks from the tea.
            var ix = new float[n];
            var iy = new float[n];
            var iz = new float[n];
            var times = new int[n];
            for (int t = 0; t < m.Triangles; t++)
            {
                int a = m.Tri[t * 3], b = m.Tri[(t * 3) + 1], c = m.Tri[(t * 3) + 2];
                float cx = (m.X[a] + m.X[b] + m.X[c]) / 3f, cy = (m.Y[a] + m.Y[b] + m.Y[c]) / 3f, cz = (m.Z[a] + m.Z[b] + m.Z[c]) / 3f;
                for (int k = 0; k < 3; k++)
                {
                    int v = m.Tri[(t * 3) + k];
                    ix[v] += cx;
                    iy[v] += cy;
                    iz[v] += cz;
                    times[v]++;
                }
            }

            for (int i = 0; i < n; i++)
            {
                float share = times[i] > 0 ? 0.45f / times[i] : 0f, own = times[i] > 0 ? 0.55f : 1f;
                ix[i] = (m.X[i] * own) + (ix[i] * share);
                iy[i] = (m.Y[i] * own) + (iy[i] * share);
                iz[i] = (m.Z[i] * own) + (iz[i] * share);
            }

            var pu = new float[n];
            var pv = new float[n];
            var pd = new float[n];
            float half = m.Reach * 1.03f, scale = Side / (2f * half);
            for (int k = 0; k < Directions; k++)
            {
                // Evenly spread directions (a spiral).
                float dy = 1f - (((2f * k) + 1f) / Directions), around = k * 2.39996323f, flat = MathF.Sqrt(Math.Max(0f, 1f - (dy * dy)));
                float dx = flat * MathF.Cos(around), dz = flat * MathF.Sin(around);
                float ux = Math.Abs(dy) < 0.9f ? 0f : 1f, uy = Math.Abs(dy) < 0.9f ? 1f : 0f;
                float ex = -(uy * dz), ey = ux * dz, ez = (uy * dx) - (ux * dy);
                Unit(ref ex, ref ey, ref ez);
                float gx = (dy * ez) - (dz * ey), gy = (dz * ex) - (dx * ez), gz = (dx * ey) - (dy * ex);
                Array.Fill(depth, float.MinValue);
                for (int i = 0; i < n; i++)
                {
                    pu[i] = ((m.X[i] * ex) + (m.Y[i] * ey) + (m.Z[i] * ez) + half) * scale;
                    pv[i] = ((m.X[i] * gx) + (m.Y[i] * gy) + (m.Z[i] * gz) + half) * scale;
                    pd[i] = (m.X[i] * dx) + (m.Y[i] * dy) + (m.Z[i] * dz);
                }

                for (int p = 0, t = 0; t < m.Triangles; t++)
                {
                    int a = m.Tri[t * 3], b = m.Tri[(t * 3) + 1], c = m.Tri[(t * 3) + 2];
                    while (t >= m.Pieces[p].First + m.Pieces[p].Count)
                    {
                        p++;
                    }

                    if (m.Pieces[p].Clear || (m.Fx[t] * dx) + (m.Fy[t] * dy) + (m.Fz[t] * dz) <= 0f)
                    {
                        continue;
                    }

                    float det = ((pu[b] - pu[a]) * (pv[c] - pv[a])) - ((pu[c] - pu[a]) * (pv[b] - pv[a]));
                    if (Math.Abs(det) < 1e-6f)
                    {
                        continue;
                    }

                    int x0 = Math.Max(0, (int)MathF.Floor(Math.Min(pu[a], Math.Min(pu[b], pu[c])))), x1 = Math.Min(Side - 1, (int)MathF.Ceiling(Math.Max(pu[a], Math.Max(pu[b], pu[c]))));
                    int y0 = Math.Max(0, (int)MathF.Floor(Math.Min(pv[a], Math.Min(pv[b], pv[c])))), y1 = Math.Min(Side - 1, (int)MathF.Ceiling(Math.Max(pv[a], Math.Max(pv[b], pv[c]))));
                    for (int y = y0; y <= y1; y++)
                    {
                        for (int x = x0; x <= x1; x++)
                        {
                            float qx = x + 0.5f - pu[a], qy = y + 0.5f - pv[a];
                            float wb = ((qx * (pv[c] - pv[a])) - (qy * (pu[c] - pu[a]))) / det, wc = ((qy * (pu[b] - pu[a])) - (qx * (pv[b] - pv[a]))) / det;
                            if (wb < 0f || wc < 0f || wb + wc > 1f)
                            {
                                continue;
                            }

                            float d = pd[a] + (wb * (pd[b] - pd[a])) + (wc * (pd[c] - pd[a]));
                            int at = (y * Side) + x;
                            depth[at] = Math.Max(depth[at], d);
                        }
                    }
                }

                float bias = 2.2f / scale;
                for (int i = 0; i < n; i++)
                {
                    float facing = (m.Nx[i] * dx) + (m.Ny[i] * dy) + (m.Nz[i] * dz);
                    if (facing <= 0.05f)
                    {
                        continue;
                    }

                    // Looked up a step out along its normal, so a flat side never shades itself.
                    float iu = ((ix[i] * ex) + (iy[i] * ey) + (iz[i] * ez) + half) * scale, iv = ((ix[i] * gx) + (iy[i] * gy) + (iz[i] * gz) + half) * scale, id = (ix[i] * dx) + (iy[i] * dy) + (iz[i] * dz);
                    float ou = iu + (((m.Nx[i] * ex) + (m.Ny[i] * ey) + (m.Nz[i] * ez)) * 1.5f), ov = iv + (((m.Nx[i] * gx) + (m.Ny[i] * gy) + (m.Nz[i] * gz)) * 1.5f);
                    int x = Math.Max(0, Math.Min(Side - 1, (int)ou)), y = Math.Max(0, Math.Min(Side - 1, (int)ov));

                    // Light mostly comes from above.
                    float weight = facing * (0.65f + (0.35f * dy));
                    all[i] += weight;
                    seen[i] += depth[(y * Side) + x] <= id + bias ? weight : 0f;
                }
            }

            for (int i = 0; i < n; i++)
            {
                seen[i] = all[i] > 0f ? Math.Min(1f, seen[i] / all[i] * 1.06f) : 1f;
            }

            // Evened out between neighbours on one surface (the directions are few).
            var sum = new float[n];
            var shares = new float[n];
            for (int pass = 0; pass < 5; pass++)
            {
                for (int i = 0; i < n; i++)
                {
                    sum[i] = 0f;
                    shares[i] = 0f;
                }

                for (int i = 0; i < n; i++)
                {
                    Give(m.Weld[i], i, 2f);
                }

                for (int e = 0; e < m.Edges; e++)
                {
                    Give(m.Weld[m.EdgeA0[e]], m.EdgeB0[e], 1f);
                    Give(m.Weld[m.EdgeB0[e]], m.EdgeA0[e], 1f);
                }

                for (int i = 0; i < n; i++)
                {
                    all[i] = shares[m.Weld[i]] > 0f && Along(i, m.Weld[i]) ? sum[m.Weld[i]] / shares[m.Weld[i]] : seen[i];
                }

                (seen, all) = (all, seen);
            }

            for (int i = 0; i < n; i++)
            {
                m.Open[i] = SlingshotPhysicsMatcaps.B8(seen[i]);
            }

            bool Along(int a, int b) => (m.Nx[a] * m.Nx[b]) + (m.Ny[a] * m.Ny[b]) + (m.Nz[a] * m.Nz[b]) > 0.8f;

            void Give(int to, int from, float share)
            {
                if (Along(to, from))
                {
                    sum[to] += share * seen[from];
                    shares[to] += share;
                }
            }
        }
    }
}
