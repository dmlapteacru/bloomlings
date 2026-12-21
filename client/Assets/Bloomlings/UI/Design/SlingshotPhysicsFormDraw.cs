using System;
using System.Collections.Generic;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// One form as it stood when it was last built for the page (<see cref="VolumeFormDrawer"/>): its triangles toward the viewer in
    /// drawing order, their places round its middle on the page, their lit colours, its glints, and what it covers. Kept from frame
    /// to frame: a form at rest is copied, one that slides or falls without turning is moved, one whose neighbours changed is only
    /// lit again.
    /// </summary>
    internal sealed class VolumeFormEntry
    {
        public bool Valid;
        public VolumeModel? Model;
        public float Cx, Cy, Cz, Ax, Ay, Az, Bx, By, Bz, Wx, Wy, Wz;
        public int Near;
        public bool Cast;
        public int Used;

        // The model's vertices toward the viewer: how squarely lit (a colour), and what the neighbours keep from them.
        public float[] R = Array.Empty<float>(), G = Array.Empty<float>(), B = Array.Empty<float>(), Keep = Array.Empty<float>();
        public int[] Seen = Array.Empty<int>();
        public int SeenCount;

        // The page's vertices: place, picture coordinates, colour, the model's vertex and the alpha's share.
        public float[] Points = new float[1024], Texels = new float[1024];
        public uint[] Tints = new uint[512];
        public int[] Source = new int[512];
        public byte[] Alpha = new byte[512];
        public ushort[] Indices = new ushort[2048];
        public int PointCount, IndexCount;

        public struct Mesh
        {
            public int Texture, First, Count, IndexFirst, IndexCount;
            public bool Glint;
        }

        public Mesh[] Meshes = new Mesh[4];
        public int MeshCount;

        // The outline (a convex polygon of its farthest points), its bounds, and which squares of them it covers whole.
        public readonly float[] Hull = new float[2 * VolumeFormDrawer.HullPoints];
        public int HullCount;
        public float MinU, MinV, Pitch;
        public int CoverW, CoverH;
        public byte[] Cover = Array.Empty<byte>();
    }

    /// <summary>
    /// Draws the forms (<see cref="VolumeModel"/>): turns a form's vertices, keeps the triangles toward the viewer, finds which of
    /// its pieces stands before which where they cross on the page (a small depth picture of the pieces: a cup's inside before its
    /// tea before its near wall, a handle half behind it), lights them, gives every silhouette (the pieces' own too) a soft border
    /// a pixel wide, and lays the glints over what is seen of them. Engine-free; it reuses its buffers.
    /// </summary>
    internal sealed class VolumeFormDrawer
    {
        /// <summary>The points of a form's outline.</summary>
        public const int HullPoints = 28;

        /// <summary>The depth picture's side (squares over the form's longer side) and how many surfaces a square remembers.</summary>
        private const int Grid = 60, Deep = 6;

        /// <summary>Two surfaces nearer each other than this (cells) say nothing about which piece is in front: they touch.</summary>
        private const float Touching = 0.0025f;

        private static readonly float Cos = SlingshotPhysicsVolume.Cos, Sin = SlingshotPhysicsVolume.Sin;

        // The form turned: places round its middle on the page, how near the viewer, normals on the page and in the world.
        private float[] _u = new float[1024], _v = new float[1024], _near = new float[1024];
        private float[] _nx = new float[1024], _ny = new float[1024], _nz = new float[1024];
        private bool[] _used = new bool[1024];
        private bool[] _front = new bool[2048];
        private int[] _pieceOf = new int[2048];
        private VolumeModel? _pieceModel;

        private readonly byte[] _count = new byte[(Grid + 1) * (Grid + 1)];
        private readonly short[] _who = new short[(Grid + 1) * (Grid + 1) * Deep];
        private readonly float[] _how = new float[(Grid + 1) * (Grid + 1) * Deep];
        private int[] _votes = new int[64 * 64], _wait = new int[64], _order = new int[64];
        private bool[] _done = new bool[64];

        // Silhouette edges by piece, and each place's outward direction.
        private int[] _edgeNext = new int[512], _edgeA = new int[512], _edgeB = new int[512], _edgeHead = new int[64];
        private int _edges;
        private float[] _outU = new float[1024], _outV = new float[1024];
        private int[] _map = new int[2048], _mapStamp = new int[2048];
        private int _stamp;
        private float _minU, _minV, _scale;
        private int _w, _h;

        /// <summary>Whether form <paramref name="e"/> can be drawn where <paramref name="node"/> stands with no more than a move (it did not turn).</summary>
        public static bool Holds(VolumeFormEntry e, VolumeModel model, in VolumeRenderer.Node node)
        {
            const float Turn = 5e-4f;
            return e.Valid && ReferenceEquals(e.Model, model)
                && Math.Abs(e.Ax - node.Ax) < Turn && Math.Abs(e.Ay - node.Ay) < Turn && Math.Abs(e.Az - node.Az) < Turn
                && Math.Abs(e.Bx - node.Bx) < Turn && Math.Abs(e.By - node.By) < Turn && Math.Abs(e.Bz - node.Bz) < Turn;
        }

        /// <summary>Builds the form as it stands (its item's middle at (x, y, z), its frame the node's).</summary>
        public void Build(VolumeFormEntry e, VolumeModel m, float x, float y, float z, in VolumeRenderer.Node node)
        {
            e.Model = m;
            e.Valid = true;
            (e.Cx, e.Cy, e.Cz) = (x, y, z);
            (e.Ax, e.Ay, e.Az, e.Bx, e.By, e.Bz, e.Wx, e.Wy, e.Wz) = (node.Ax, node.Ay, node.Az, node.Bx, node.By, node.Bz, node.Wx, node.Wy, node.Wz);
            e.Near = 0;
            Room(e, m);
            Turned(e, m);
            Depths(m);
            Order(m);
            Emit(e, m);
            Outline(e, m);
            Covered(e);
        }

        private void Room(VolumeFormEntry e, VolumeModel m)
        {
            int n = m.Vertices;
            if (_u.Length < n)
            {
                int size = n * 2;
                _u = new float[size];
                _v = new float[size];
                _near = new float[size];
                _nx = new float[size];
                _ny = new float[size];
                _nz = new float[size];
                _used = new bool[size];
                _outU = new float[size];
                _outV = new float[size];
            }

            if (_map.Length < n * 2)
            {
                _map = new int[n * 4];
                _mapStamp = new int[n * 4];
                _stamp = 0;
            }

            if (_front.Length < m.Triangles)
            {
                _front = new bool[m.Triangles * 2];
                _pieceOf = new int[m.Triangles * 2];
                _pieceModel = null;
            }

            int p = m.PieceCount;
            if (_wait.Length < p)
            {
                _wait = new int[p * 2];
                _order = new int[p * 2];
                _done = new bool[p * 2];
                _edgeHead = new int[p * 2];
            }

            if (_votes.Length < p * p)
            {
                _votes = new int[p * p * 2];
            }

            if (e.R.Length < n)
            {
                e.R = new float[n];
                e.G = new float[n];
                e.B = new float[n];
                e.Keep = new float[n];
                e.Seen = new int[n];
            }
        }

        private void Turned(VolumeFormEntry e, VolumeModel m)
        {
            // Toward the viewer, in the form's frame.
            float tx = (e.Ay * Sin) - (e.Az * Cos), ty = (e.By * Sin) - (e.Bz * Cos), tz = (e.Wy * Sin) - (e.Wz * Cos);
            Array.Clear(_used, 0, m.Vertices);
            for (int t = 0; t < m.Triangles; t++)
            {
                bool front = (m.Fx[t] * tx) + (m.Fy[t] * ty) + (m.Fz[t] * tz) > 1e-4f;
                _front[t] = front;
                if (front)
                {
                    _used[m.Tri[t * 3]] = true;
                    _used[m.Tri[(t * 3) + 1]] = true;
                    _used[m.Tri[(t * 3) + 2]] = true;
                }
            }

            // The page's right, up and toward-the-viewer, in the form's frame.
            float rx = e.Ax, ry = e.Bx, rz = e.Wx;
            float ux = (e.Ay * Cos) + (e.Az * Sin), uy = (e.By * Cos) + (e.Bz * Sin), uz = (e.Wy * Cos) + (e.Wz * Sin);
            float minU = float.MaxValue, minV = float.MaxValue, maxU = float.MinValue, maxV = float.MinValue;
            int seen = 0;
            for (int i = 0; i < m.Vertices; i++)
            {
                if (!_used[i])
                {
                    continue;
                }

                float x = m.X[i], y = m.Y[i], z = m.Z[i];
                float u = (x * rx) + (y * ry) + (z * rz), v = (x * ux) + (y * uy) + (z * uz);
                _u[i] = u;
                _v[i] = v;
                _near[i] = (x * tx) + (y * ty) + (z * tz);
                minU = u < minU ? u : minU;
                maxU = u > maxU ? u : maxU;
                minV = v < minV ? v : minV;
                maxV = v > maxV ? v : maxV;
                float nx = m.Nx[i], ny = m.Ny[i], nz = m.Nz[i];
                float vx = (nx * rx) + (ny * ry) + (nz * rz), vy = (nx * ux) + (ny * uy) + (nz * uz), vz = (nx * tx) + (ny * ty) + (nz * tz);
                _nx[i] = vx;
                _ny[i] = vy;
                _nz[i] = vz;
                SlingshotPhysicsFormLight.Tint((VolumeFamily)m.Family[i], vx, vy, vz, out float r, out float g, out float b);

                // Shut in among its own parts: darker, and warmer than it is dark.
                float open = m.Open[i] / 255f, keep = 0.4f + (0.6f * open);
                Rgba c = m.Color[i];
                e.R[i] = r * c.R * (keep + (0.12f * (1f - open)));
                e.G[i] = g * c.G * keep;
                e.B[i] = b * c.B * (keep + (0.02f * (1f - open)));
                e.Seen[seen++] = i;
            }

            e.SeenCount = seen;
            _minU = minU;
            _minV = minV;
            float size = Math.Max(1e-3f, Math.Max(maxU - minU, maxV - minV));
            _scale = Grid / size;
            _w = Math.Min(Grid + 1, (int)((maxU - minU) * _scale) + 1);
            _h = Math.Min(Grid + 1, (int)((maxV - minV) * _scale) + 1);
        }

        /// <summary>The surfaces over each square of the form's page box, by piece: how near each is.</summary>
        private void Depths(VolumeModel m)
        {
            int squares = _w * _h;
            Array.Clear(_count, 0, squares);
            for (int p = 0; p < m.PieceCount; p++)
            {
                VolumeModel.Piece piece = m.Pieces[p];
                for (int t = piece.First; t < piece.First + piece.Count; t++)
                {
                    if (!_front[t])
                    {
                        continue;
                    }

                    int a = m.Tri[t * 3], b = m.Tri[(t * 3) + 1], c = m.Tri[(t * 3) + 2];
                    float au = (_u[a] - _minU) * _scale, av = (_v[a] - _minV) * _scale, bu = ((_u[b] - _minU) * _scale) - au, bv = ((_v[b] - _minV) * _scale) - av, cu = ((_u[c] - _minU) * _scale) - au, cv = ((_v[c] - _minV) * _scale) - av;
                    float det = (bu * cv) - (cu * bv);
                    if (Math.Abs(det) < 1e-6f)
                    {
                        continue;
                    }

                    float lowU = au + Math.Min(0f, Math.Min(bu, cu)), highU = au + Math.Max(0f, Math.Max(bu, cu)), lowV = av + Math.Min(0f, Math.Min(bv, cv)), highV = av + Math.Max(0f, Math.Max(bv, cv));
                    int x0 = Math.Max(0, (int)(lowU + 0.5f)), x1 = Math.Min(_w - 1, (int)(highU - 0.5f)), y0 = Math.Max(0, (int)(lowV + 0.5f)), y1 = Math.Min(_h - 1, (int)(highV - 0.5f));
                    float inv = 1f / det, na = _near[a], nb = _near[b] - na, nc = _near[c] - na;
                    for (int y = y0; y <= y1; y++)
                    {
                        float qv = y + 0.5f - av;
                        for (int x = x0; x <= x1; x++)
                        {
                            float qu = x + 0.5f - au;
                            float wb = ((qu * cv) - (cu * qv)) * inv, wc = ((bu * qv) - (qu * bv)) * inv;
                            if (wb < 0f || wc < 0f || wb + wc > 1f)
                            {
                                continue;
                            }

                            Note((y * _w) + x, p, na + (wb * nb) + (wc * nc));
                        }
                    }
                }
            }
        }

        private void Note(int square, int piece, float near)
        {
            int n = _count[square], at = square * Deep;
            if (n > 0 && _who[at + n - 1] == piece)
            {
                if (near > _how[at + n - 1])
                {
                    _how[at + n - 1] = near;
                }

                return;
            }

            if (n < Deep)
            {
                _who[at + n] = (short)piece;
                _how[at + n] = near;
                _count[square]++;
                return;
            }

            int farthest = 0;
            for (int k = 1; k < Deep; k++)
            {
                farthest = _how[at + k] < _how[at + farthest] ? k : farthest;
            }

            if (near > _how[at + farthest])
            {
                // The last one is the piece being drawn.
                _who[at + farthest] = _who[at + Deep - 1];
                _how[at + farthest] = _how[at + Deep - 1];
                _who[at + Deep - 1] = (short)piece;
                _how[at + Deep - 1] = near;
            }
        }

        /// <summary>The pieces far to near: each square where two cross votes for the farther first; without a vote, as they were made.</summary>
        private void Order(VolumeModel m)
        {
            int n = m.PieceCount;
            if (n == 1)
            {
                _order[0] = 0;
                return;
            }

            Array.Clear(_votes, 0, n * n);
            int squares = _w * _h;
            for (int s = 0; s < squares; s++)
            {
                int count = _count[s];
                if (count < 2)
                {
                    continue;
                }

                int at = s * Deep;
                for (int i = 0; i < count; i++)
                {
                    for (int j = i + 1; j < count; j++)
                    {
                        float d = _how[at + i] - _how[at + j];
                        if (d < -Touching)
                        {
                            _votes[(_who[at + i] * n) + _who[at + j]]++;
                        }
                        else if (d > Touching)
                        {
                            _votes[(_who[at + j] * n) + _who[at + i]]++;
                        }
                    }
                }
            }

            for (int i = 0; i < n; i++)
            {
                _wait[i] = 0;
                _done[i] = false;
            }

            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    int net = _votes[(i * n) + j] - _votes[(j * n) + i];
                    _votes[(i * n) + j] = Math.Max(0, net);
                    _votes[(j * n) + i] = Math.Max(0, -net);
                    _wait[j] += net > 0 ? 1 : 0;
                    _wait[i] += net < 0 ? 1 : 0;
                }
            }

            for (int k = 0; k < n; k++)
            {
                int best = -1;
                for (int i = 0; i < n && best < 0; i++)
                {
                    best = !_done[i] && _wait[i] == 0 ? i : best;
                }

                if (best < 0)
                {
                    // Pieces round in a ring: the one with the least before it.
                    int least = int.MaxValue;
                    for (int i = 0; i < n; i++)
                    {
                        if (_done[i])
                        {
                            continue;
                        }

                        int before = 0;
                        for (int j = 0; j < n; j++)
                        {
                            before += _done[j] ? 0 : _votes[(j * n) + i];
                        }

                        if (before < least)
                        {
                            least = before;
                            best = i;
                        }
                    }
                }

                _order[k] = best;
                _done[best] = true;
                for (int j = 0; j < n; j++)
                {
                    _wait[j] -= _votes[(best * n) + j] > 0 ? 1 : 0;
                }
            }
        }

        // ---- The page's meshes ----

        private void Emit(VolumeFormEntry e, VolumeModel m)
        {
            if (!ReferenceEquals(_pieceModel, m))
            {
                for (int p = 0; p < m.PieceCount; p++)
                {
                    for (int t = m.Pieces[p].First; t < m.Pieces[p].First + m.Pieces[p].Count; t++)
                    {
                        _pieceOf[t] = p;
                    }
                }

                _pieceModel = m;
            }

            Silhouettes(m);
            e.PointCount = e.IndexCount = e.MeshCount = 0;
            float tx = (e.Ay * Sin) - (e.Az * Cos), ty = (e.By * Sin) - (e.Bz * Cos), tz = (e.Wy * Sin) - (e.Wz * Cos);
            int picture = int.MinValue, mesh = -1, sheet = m.Sheet.Texture;
            for (int k = 0; k < m.PieceCount; k++)
            {
                VolumeModel.Piece piece = m.Pieces[_order[k]];
                bool back = (piece.Ax * tx) + (piece.Ay * ty) + (piece.Az * tz) < 0f;
                for (int i = 0; i < piece.Count; i++)
                {
                    int t = piece.First + (back ? piece.Count - 1 - i : i);
                    if (!_front[t])
                    {
                        continue;
                    }

                    if (m.Picture[t] != picture || mesh < 0 || e.PointCount - e.Meshes[mesh].First > 60000)
                    {
                        picture = m.Picture[t];
                        mesh = Begin(e, picture < 0 ? sheet : picture, false);
                    }

                    for (int c = 0; c < 3; c++)
                    {
                        Index(e, mesh, Vertex(e, m, mesh, m.Tri[(t * 3) + c]));
                    }
                }

                // The piece's silhouettes, feathered over a pixel.
                for (int s = _edgeHead[_order[k]]; s >= 0; s = _edgeNext[s])
                {
                    if (mesh < 0)
                    {
                        continue;
                    }

                    int a = Vertex(e, m, mesh, _edgeA[s]), b = Vertex(e, m, mesh, _edgeB[s]), fa = Feather(e, m, mesh, _edgeA[s]), fb = Feather(e, m, mesh, _edgeB[s]);
                    Index(e, mesh, a);
                    Index(e, mesh, b);
                    Index(e, mesh, fb);
                    Index(e, mesh, a);
                    Index(e, mesh, fb);
                    Index(e, mesh, fa);
                }
            }

            Close(e, mesh);
            if (m.Glossy)
            {
                Glints(e, m, tx, ty, tz);
            }
        }

        /// <summary>The edges where the form turns away from the viewer (or ends): kept by the piece in front, with each place's outward direction on the page.</summary>
        private void Silhouettes(VolumeModel m)
        {
            for (int p = 0; p < m.PieceCount; p++)
            {
                _edgeHead[p] = -1;
            }

            _edges = 0;
            for (int i = 0; i < m.Edges; i++)
            {
                int t0 = m.EdgeT0[i], t1 = m.EdgeT1[i];
                bool f0 = _front[t0], f1 = t1 >= 0 && _front[t1];
                if (f0 == f1)
                {
                    continue;
                }

                if (_edges == _edgeNext.Length)
                {
                    Array.Resize(ref _edgeNext, _edges * 2);
                    Array.Resize(ref _edgeA, _edges * 2);
                    Array.Resize(ref _edgeB, _edges * 2);
                }

                int a = f0 ? m.EdgeA0[i] : m.EdgeA1[i], b = f0 ? m.EdgeB0[i] : m.EdgeB1[i], piece = _pieceOf[f0 ? t0 : t1];
                _edgeA[_edges] = a;
                _edgeB[_edges] = b;
                _edgeNext[_edges] = _edgeHead[piece];
                _edgeHead[piece] = _edges++;
                _outU[m.Weld[a]] = _outV[m.Weld[a]] = _outU[m.Weld[b]] = _outV[m.Weld[b]] = 0f;
            }

            for (int p = 0; p < m.PieceCount; p++)
            {
                for (int s = _edgeHead[p]; s >= 0; s = _edgeNext[s])
                {
                    // The triangle lies to one side of the edge the way it runs: outward is the other.
                    int a = _edgeA[s], b = _edgeB[s];
                    float du = _u[b] - _u[a], dv = _v[b] - _v[a], l = MathF.Sqrt((du * du) + (dv * dv));
                    if (l < 1e-7f)
                    {
                        continue;
                    }

                    // A front triangle's corners run clockwise or not on the page the same way for the whole form.
                    float nu = -dv / l * Winding, nv = du / l * Winding;
                    int wa = m.Weld[a], wb = m.Weld[b];
                    _outU[wa] += nu;
                    _outV[wa] += nv;
                    _outU[wb] += nu;
                    _outV[wb] += nv;
                }
            }
        }

        /// <summary>
        /// Which side of a front triangle's edge is outside on the page: a triangle's corners run so that (b − a) × (c − a) points
        /// outward; with x right, y up and z away from the viewer they run clockwise seen from in front, so outward is to the left.
        /// </summary>
        private const float Winding = 1f;

        private static int Begin(VolumeFormEntry e, int texture, bool glint)
        {
            if (e.MeshCount > 0)
            {
                Close(e, e.MeshCount - 1);
            }

            if (e.MeshCount == e.Meshes.Length)
            {
                Array.Resize(ref e.Meshes, e.MeshCount * 2);
            }

            e.Meshes[e.MeshCount] = new VolumeFormEntry.Mesh { Texture = texture, First = e.PointCount, IndexFirst = e.IndexCount, Glint = glint };
            return e.MeshCount++;
        }

        private static void Close(VolumeFormEntry e, int mesh)
        {
            if (mesh >= 0)
            {
                e.Meshes[mesh].Count = e.PointCount - e.Meshes[mesh].First;
                e.Meshes[mesh].IndexCount = e.IndexCount - e.Meshes[mesh].IndexFirst;
            }
        }

        private int _mappedMesh = -1;

        private int Mapped(VolumeFormEntry e, int mesh, int key)
        {
            if (_mappedMesh != mesh || e.PointCount == e.Meshes[mesh].First)
            {
                _mappedMesh = mesh;
                _stamp++;
            }

            return _mapStamp[key] == _stamp ? _map[key] : -1;
        }

        private int Vertex(VolumeFormEntry e, VolumeModel m, int mesh, int v)
        {
            int known = Mapped(e, mesh, v);
            return known >= 0 ? known : Add(e, mesh, v, v, _u[v], _v[v], m.S[v], m.T[v], m.Color[v].A);
        }

        private int Feather(VolumeFormEntry e, VolumeModel m, int mesh, int v)
        {
            int key = v + m.Vertices, known = Mapped(e, mesh, key);
            if (known >= 0)
            {
                return known;
            }

            int w = m.Weld[v];
            float ou = _outU[w], ov = _outV[w], l = MathF.Sqrt((ou * ou) + (ov * ov));
            float k = l > 1e-4f ? VolumeBrush.FeatherWidth / l : 0f;
            return Add(e, mesh, key, v, _u[v] + (ou * k), _v[v] + (ov * k), m.S[v], m.T[v], 0);
        }

        private int Add(VolumeFormEntry e, int mesh, int key, int v, float u, float w, float s, float t, byte alpha)
        {
            if ((e.PointCount + 1) * 2 > e.Points.Length)
            {
                int n = e.Points.Length;
                Array.Resize(ref e.Points, n * 2);
                Array.Resize(ref e.Texels, n * 2);
                Array.Resize(ref e.Tints, n);
                Array.Resize(ref e.Source, n);
                Array.Resize(ref e.Alpha, n);
            }

            int i = e.PointCount++;
            e.Points[i * 2] = u;
            e.Points[(i * 2) + 1] = w;
            e.Texels[i * 2] = s;
            e.Texels[(i * 2) + 1] = t;
            e.Source[i] = v;
            e.Alpha[i] = alpha;
            int local = i - e.Meshes[mesh].First;
            if (key >= 0)
            {
                _map[key] = local;
                _mapStamp[key] = _stamp;
            }

            return local;
        }

        private static void Index(VolumeFormEntry e, int mesh, int vertex)
        {
            if (e.IndexCount == e.Indices.Length)
            {
                Array.Resize(ref e.Indices, e.IndexCount * 2);
            }

            e.Indices[e.IndexCount++] = (ushort)vertex;
        }

        /// <summary>The glossy triangles again over the glints' picture, their glints faded where another piece hides them.</summary>
        private void Glints(VolumeFormEntry e, VolumeModel m, float tx, float ty, float tz)
        {
            int mesh = Begin(e, SlingshotPhysicsFormLight.Glints, true);
            for (int k = 0; k < m.PieceCount; k++)
            {
                VolumeModel.Piece piece = m.Pieces[_order[k]];

                // Across a turned body on the page, toward the light, for the reflections along its side.
                float au = (piece.Ax * e.Ax) + (piece.Ay * e.Bx) + (piece.Az * e.Wx);
                float av = (piece.Ax * ((e.Ay * Cos) + (e.Az * Sin))) + (piece.Ay * ((e.By * Cos) + (e.Bz * Sin))) + (piece.Az * ((e.Wy * Cos) + (e.Wz * Sin)));
                float al = MathF.Sqrt((au * au) + (av * av));
                bool tall = al > 0.3f;
                float eu = 0f, ev = 0f;
                if (tall)
                {
                    (eu, ev) = (-av / al, au / al);
                    if ((eu * SlingshotPhysicsMatcaps.L2X) + (ev * SlingshotPhysicsMatcaps.L2Y) < 0f)
                    {
                        (eu, ev) = (-eu, -ev);
                    }
                }

                for (int i = 0; i < piece.Count; i++)
                {
                    int t = piece.First + i;
                    if (!_front[t])
                    {
                        continue;
                    }

                    int a = m.Tri[t * 3], b = m.Tri[(t * 3) + 1], c = m.Tri[(t * 3) + 2];
                    if (m.Gloss[a] == 0 || !SlingshotPhysicsFormLight.Glossy((VolumeFamily)m.Family[a]))
                    {
                        continue;
                    }

                    byte sa = Shown(m, a), sb = Shown(m, b), sc = Shown(m, c);
                    if ((sa | sb | sc) == 0)
                    {
                        continue;
                    }

                    bool along = tall && m.Tall[a] >= 0f && m.Tall[b] >= 0f && m.Tall[c] >= 0f;
                    Index(e, mesh, Glint(e, m, mesh, a, along, eu, ev, sa));
                    Index(e, mesh, Glint(e, m, mesh, b, along, eu, ev, sb));
                    Index(e, mesh, Glint(e, m, mesh, c, along, eu, ev, sc));
                }
            }

            Close(e, mesh);
            if (e.Meshes[mesh].IndexCount == 0)
            {
                e.MeshCount--;
            }
        }

        private int Glint(VolumeFormEntry e, VolumeModel m, int mesh, int v, bool along, float eu, float ev, byte shown)
        {
            int key = along ? v + m.Vertices : v, known = Mapped(e, mesh, key);
            if (known >= 0)
            {
                return known;
            }

            float s, t;
            var family = (VolumeFamily)m.Family[v];
            if (along)
            {
                SlingshotPhysicsFormLight.AlongSide(family, -((_nx[v] * eu) + (_ny[v] * ev)), m.Tall[v], out s, out t);
            }
            else
            {
                SlingshotPhysicsFormLight.ByNormal(family, _nx[v], _ny[v], _nz[v], out s, out t);

                // A flat face has one direction: a hair of its place keeps its triangles from having no size on the picture.
                s += 2e-5f * _u[v];
                t += 2e-5f * _v[v];
            }

            float open = m.Open[v] / 255f;
            return Add(e, mesh, key, v, _u[v], _v[v], s, t, (byte)(m.Gloss[v] * shown / 255f * (0.25f + (0.75f * open))));
        }

        /// <summary>Whether a vertex is seen: 255, or 0 behind another surface of the form (by the depth picture, leniently at its edges).</summary>
        private byte Shown(VolumeModel m, int v)
        {
            if (m.PieceCount == 1 && m.Pieces[0].Ay == 0f)
            {
                return 255;
            }

            int x = (int)((_u[v] - _minU) * _scale), y = (int)((_v[v] - _minV) * _scale);
            float least = float.MaxValue;
            for (int j = Math.Max(0, y - 1); j <= Math.Min(_h - 1, y + 1); j++)
            {
                for (int i = Math.Max(0, x - 1); i <= Math.Min(_w - 1, x + 1); i++)
                {
                    int s = (j * _w) + i, n = _count[s];
                    if (n == 0)
                    {
                        return 255;
                    }

                    float top = float.MinValue;
                    for (int k = 0; k < n; k++)
                    {
                        // Through glass everything behind it shows.
                        float h = _how[(s * Deep) + k];
                        top = h > top && !m.Pieces[_who[(s * Deep) + k]].Clear ? h : top;
                    }

                    least = Math.Min(least, top);
                }
            }

            return _near[v] >= least - 0.02f ? (byte)255 : (byte)0;
        }

        // ---- The outline and what is covered ----

        private void Outline(VolumeFormEntry e, VolumeModel m)
        {
            int kept = 0, last = -1, first = -1;
            for (int k = 0; k < HullPoints; k++)
            {
                float a = k * 2f * MathF.PI / HullPoints, c = MathF.Cos(a), s = MathF.Sin(a), best = float.MinValue;
                int at = -1;
                for (int i = 0; i < e.SeenCount; i++)
                {
                    int v = e.Seen[i];
                    float d = (_u[v] * c) + (_v[v] * s);
                    if (d > best)
                    {
                        best = d;
                        at = v;
                    }
                }

                if (at < 0 || (last >= 0 && Same(at, last)) || (first >= 0 && Same(at, first)))
                {
                    continue;
                }

                first = first < 0 ? at : first;
                last = at;
                e.Hull[kept * 2] = _u[at];
                e.Hull[(kept * 2) + 1] = _v[at];
                kept++;
            }

            e.HullCount = kept;

            bool Same(int a, int b) => Math.Abs(_u[a] - _u[b]) < 1e-5f && Math.Abs(_v[a] - _v[b]) < 1e-5f;
        }

        /// <summary>The squares of the form's page box it covers whole (a square and its neighbours all under its opaque pieces).</summary>
        private void Covered(VolumeFormEntry e)
        {
            int n = _w * _h;
            if (e.Cover.Length < n)
            {
                e.Cover = new byte[Math.Max(n, (Grid + 1) * (Grid + 1))];
            }

            e.MinU = _minU;
            e.MinV = _minV;
            e.Pitch = 1f / _scale;
            e.CoverW = _w;
            e.CoverH = _h;
            VolumeModel m = e.Model!;
            for (int y = 0; y < _h; y++)
            {
                for (int x = 0; x < _w; x++)
                {
                    bool all = true;
                    for (int j = -1; j <= 1 && all; j++)
                    {
                        for (int i = -1; i <= 1 && all; i++)
                        {
                            all = Solid(m, x + i, y + j);
                        }
                    }

                    e.Cover[(y * _w) + x] = all ? (byte)1 : (byte)0;
                }
            }
        }

        private bool Solid(VolumeModel m, int x, int y)
        {
            if (x < 0 || y < 0 || x >= _w || y >= _h)
            {
                return false;
            }

            int s = (y * _w) + x;
            for (int k = 0; k < _count[s]; k++)
            {
                if (!m.Pieces[_who[(s * Deep) + k]].Clear)
                {
                    return true;
                }
            }

            return false;
        }

        // ---- Light ----

        /// <summary>
        /// Lights the form among its neighbours and packs its vertices' colours: each vertex's own tint times what the neighbours
        /// keep from it (<paramref name="near"/>; its item's middle at (x, y, z)).
        /// </summary>
        public static void Light(VolumeFormEntry e, VolumeOcclusion near, bool cast)
        {
            VolumeModel m = e.Model!;
            bool alone = near.Count == 0;
            for (int i = 0; i < e.SeenCount; i++)
            {
                int v = e.Seen[i];
                if (alone)
                {
                    e.Keep[v] = 1f;
                    continue;
                }

                float x = m.X[v], y = m.Y[v], z = m.Z[v], nx = m.Nx[v], ny = m.Ny[v], nz = m.Nz[v];
                e.Keep[v] = near.At(
                    e.Cx + (x * e.Ax) + (y * e.Bx) + (z * e.Wx), e.Cy + (x * e.Ay) + (y * e.By) + (z * e.Wy), e.Cz + (x * e.Az) + (y * e.Bz) + (z * e.Wz),
                    (nx * e.Ax) + (ny * e.Bx) + (nz * e.Wx), (nx * e.Ay) + (ny * e.By) + (nz * e.Wy), (nx * e.Az) + (ny * e.Bz) + (nz * e.Wz), cast);
            }

            e.Near = near.Key;
            e.Cast = cast;
            for (int k = 0; k < e.MeshCount; k++)
            {
                VolumeFormEntry.Mesh mesh = e.Meshes[k];
                float gain = !mesh.Glint && mesh.Texture != m.Sheet.Texture ? SheetPainter.Exposure : 1f;
                for (int i = mesh.First; i < mesh.First + mesh.Count; i++)
                {
                    int v = e.Source[i];
                    float keep = e.Keep[v];
                    if (mesh.Glint)
                    {
                        e.Tints[i] = ((uint)(e.Alpha[i] * (0.3f + (0.7f * keep))) << 24) | 0xFFFFFFu;
                        continue;
                    }

                    float dark = 1f - keep;
                    uint r = Byte(e.R[v] * gain * (keep + (0.13f * dark))), g = Byte(e.G[v] * gain * keep), b = Byte(e.B[v] * gain * (keep + (0.05f * dark)));
                    e.Tints[i] = ((uint)e.Alpha[i] << 24) | (r << 16) | (g << 8) | b;
                }
            }
        }

        private static uint Byte(float x) => x >= 255f ? 255u : x <= 0f ? 0u : (uint)(x + 0.5f);
    }
}
