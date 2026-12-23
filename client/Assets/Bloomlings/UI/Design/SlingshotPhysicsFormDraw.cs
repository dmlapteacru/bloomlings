using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// One form as it stood when it was last built for the page (<see cref="VolumeFormDrawer"/>): its triangles toward the viewer in
    /// drawing order, their places round its middle on the page, their lit colours and its glints. Kept from frame to frame: a form at rest is copied, one that slides or falls without turning is moved, one whose neighbours changed is only
    /// lit again.
    /// </summary>
    internal sealed class VolumeFormEntry
    {
        public bool Valid;

        /// <summary>Whether it was never built before the build it waits for.</summary>
        public bool Fresh;

        /// <summary>The build it was last used in.</summary>
        public int Frame = -1;
        public VolumeModel? Model;
        /// <summary>Where it stood, and through what camera, when it was turned last.</summary>
        public float BuiltX, BuiltY, BuiltZ, Degrees;
        public float Cx, Cy, Cz, Ax, Ay, Az, Bx, By, Bz, Wx, Wy, Wz, Size = 1f;
        public int Near;

        /// <summary>What stood between the sun and it when it was lit last (<see cref="VolumeSun.Seen"/>).</summary>
        public int Sun;

        /// <summary>How much it has been moving of late (0 at rest, 1 in full motion): its shadow on the ground follows, never jumping when a pack stirs.</summary>
        public float Stir;

        // The model's vertices toward the viewer: how squarely lit (a colour), and what the neighbours keep from them.
        public float[] R = Array.Empty<float>(), G = Array.Empty<float>(), B = Array.Empty<float>(), Keep = Array.Empty<float>(), Shade = Array.Empty<float>();
        public int[] Seen = Array.Empty<int>();
        public int SeenCount;

        // The page's vertices: place, picture coordinates, colour, the model's vertex (~ of it: its glint) and the alpha's share.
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

        // The outline (a convex polygon of its farthest points).
        public readonly float[] Hull = new float[2 * VolumeFormDrawer.HullPoints];
        public int HullCount;
    }

    /// <summary>
    /// Draws the forms (<see cref="VolumeModel"/>): turns a form's vertices, keeps the triangles toward the viewer, finds which of
    /// its pieces stands before which where they cross on the page (a small depth picture of the pieces: a cup's inside before its
    /// tea before its near wall, a handle half behind it), lights them, gives every silhouette (the pieces' own too) a soft border
    /// a pixel wide, and lays each glossy piece's glints over it before anything that stands in front of it. Engine-free; it
    /// reuses its buffers.
    /// </summary>
    internal sealed class VolumeFormDrawer
    {
        /// <summary>The points of a form's outline.</summary>
        public const int HullPoints = 22;

        /// <summary>The depth picture's side (squares over the form's longer side) and how many surfaces a square remembers.</summary>
        private const int Grid = 48, Deep = 6;

        /// <summary>Two surfaces nearer each other than this (cells) say nothing about which piece is in front: they touch.</summary>
        private const float Touching = 0.0025f;

        /// <summary>
        /// A piece that covers fewer squares than this (a hoop's far top, a wire end on) is asked by its corners too, and then
        /// this much nearer or farther counts (a corner is not its square's middle).
        /// </summary>
        private const int Thin = 12;

        private const float Beside = 0.012f;

        /// <summary>The squares a piece must share with a glossy one behind it for that one's glints to be laid before it.</summary>
        private const int Spills = 2;

        /// <summary>How far past a silhouette the soft border's far corners look on the sheet (a share of it: a part of a texel): a triangle with no size on the picture is not drawn at all.</summary>
        private const float Aside = 5e-4f;

        private static readonly float Cos = SlingshotPhysicsVolume.Cos, Sin = SlingshotPhysicsVolume.Sin;

        // The form turned: places round its middle on the page, how near the viewer, normals on the page and in the world.
        private float[] _u = new float[1024], _v = new float[1024], _near = new float[1024];
        private float[] _nx = new float[1024], _ny = new float[1024], _nz = new float[1024];
        private bool[] _used = new bool[1024];
        private bool[] _front = new bool[2048];

        private readonly byte[] _count = new byte[(Grid + 1) * (Grid + 1)];
        private readonly short[] _who = new short[(Grid + 1) * (Grid + 1) * Deep];
        private readonly float[] _how = new float[(Grid + 1) * (Grid + 1) * Deep];
        private int[] _votes = new int[64 * 64], _thinVotes = new int[64 * 64], _wait = new int[64], _order = new int[64], _covers = new int[64];

        // The glossy pieces drawn whose glints are not laid yet.
        private int[] _bare = new int[64];
        private int _bareCount;
        private bool[] _done = new bool[64];

        // Silhouette edges by their triangle (each one's first, or −1), each place's outward direction on the page and each vertex's across the silhouette on the sheet.
        private int[] _edgeNext = new int[512], _edgeA = new int[512], _edgeB = new int[512], _edgeHead = new int[2048];
        private int _edges;
        private float[] _outU = new float[1024], _outV = new float[1024], _outS = new float[1024], _outT = new float[1024];
        private int[] _map = new int[2048], _mapStamp = new int[2048];
        private int _stamp;
        private float _minU, _minV, _scale;
        private int _w, _h;

        /// <summary>Whether form <paramref name="e"/> can be drawn where <paramref name="node"/> stands with no more than a move (it did not turn).</summary>
        public static bool Holds(VolumeFormEntry e, VolumeModel model, in VolumeRenderer.Node node, in VolumeItem item)
        {
            const float Turn = 5e-4f;

            // A camera sees more of another side as a thing moves: it is turned again, but for a hair's move.
            if (PhysicsView.Camera && (item.X != e.BuiltX || item.Y != e.BuiltY || item.Z != e.BuiltZ) && Math.Abs(item.X - e.BuiltX) + Math.Abs(item.Y - e.BuiltY) + Math.Abs(item.Z - e.BuiltZ) > 2e-3f)
            {
                return false;
            }

            return e.Valid && e.Degrees == PhysicsView.CameraDegrees && ReferenceEquals(e.Model, model) && Math.Abs(e.Size - node.Size) < Turn
                && Math.Abs(e.Ax - node.Ax) < Turn && Math.Abs(e.Ay - node.Ay) < Turn && Math.Abs(e.Az - node.Az) < Turn
                && Math.Abs(e.Bx - node.Bx) < Turn && Math.Abs(e.By - node.By) < Turn && Math.Abs(e.Bz - node.Bz) < Turn;
        }

        /// <summary>Builds the form as it stands (its item's middle at (x, y, z), its frame the node's).</summary>
        public void Build(VolumeFormEntry e, VolumeModel m, float x, float y, float z, in VolumeRenderer.Node node)
        {
            e.Model = m;
            e.Valid = true;
            e.Degrees = PhysicsView.CameraDegrees;
            (e.Cx, e.Cy, e.Cz) = (x, y, z);
            (e.BuiltX, e.BuiltY, e.BuiltZ) = (x, y, z);
            e.Size = node.Size;
            (e.Ax, e.Ay, e.Az, e.Bx, e.By, e.Bz, e.Wx, e.Wy, e.Wz) = (node.Ax, node.Ay, node.Az, node.Bx, node.By, node.Bz, node.Wx, node.Wy, node.Wz);
            e.Near = 0;
            Room(e, m);
            Turned(e, m);
            Depths(m);
            Order(e, m);
            Emit(e, m);
            Outline(e, m);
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
                _outS = new float[size];
                _outT = new float[size];
            }

            if (_map.Length < n * 5)
            {
                _map = new int[n * 6];
                _mapStamp = new int[n * 6];
                _stamp = 0;
            }

            if (_front.Length < m.Triangles)
            {
                _front = new bool[m.Triangles * 2];
                _edgeHead = new int[m.Triangles * 2];
            }

            int p = m.PieceCount;
            if (_wait.Length < p)
            {
                _wait = new int[p * 2];
                _order = new int[p * 2];
                _done = new bool[p * 2];
                _covers = new int[p * 2];
                _bare = new int[p * 2];
            }

            if (_votes.Length < p * p)
            {
                _votes = new int[p * p * 2];
                _thinVotes = new int[p * p * 2];
            }

            if (e.R.Length < n)
            {
                e.R = new float[n];
                e.G = new float[n];
                e.B = new float[n];
                e.Keep = new float[n];
                e.Shade = new float[n];
                e.Seen = new int[n];
            }
        }

        /// <summary>Toward the viewer from the form's middle, in the form's frame (with a camera the eye's way, not the view plane's).</summary>
        private static void Toward(VolumeFormEntry e, out float tx, out float ty, out float tz)
        {
            (float x, float y, float z) = PhysicsView.Toward(e.Cx, e.Cy, e.Cz);
            tx = (x * e.Ax) + (y * e.Ay) + (z * e.Az);
            ty = (x * e.Bx) + (y * e.By) + (z * e.Bz);
            tz = (x * e.Wx) + (y * e.Wy) + (z * e.Wz);
        }

        /// <summary>How far a glint moves on a form the camera sees aslant: half the way the eye's direction leans on the page.</summary>
        private static (float U, float V) Glance(VolumeFormEntry e)
        {
            (float x, float y, float z) = PhysicsView.Toward(e.Cx, e.Cy, e.Cz);
            return (x / 2f, ((y * Cos) + (z * Sin)) / 2f);
        }

        private float _glanceU, _glanceV;

        private void Turned(VolumeFormEntry e, VolumeModel m)
        {
            // Toward the viewer, in the form's frame.
            Toward(e, out float tx, out float ty, out float tz);
            Array.Clear(_used, 0, m.Vertices);
            bool camera = PhysicsView.Camera;
            float ex = 0f, ey = 0f, ez = 0f;
            if (camera)
            {
                // The eye in the form's frame, in the size it was built: a side shows when the eye is on its outside.
                (float wx, float wy, float wz) = PhysicsView.Eye;
                (wx, wy, wz) = ((wx - e.Cx) / e.Size, (wy - e.Cy) / e.Size, (wz - e.Cz) / e.Size);
                ex = (wx * e.Ax) + (wy * e.Ay) + (wz * e.Az);
                ey = (wx * e.Bx) + (wy * e.By) + (wz * e.Bz);
                ez = (wx * e.Wx) + (wy * e.Wy) + (wz * e.Wz);
            }

            for (int t = 0; t < m.Triangles; t++)
            {
                bool front;
                if (camera)
                {
                    int at = m.Tri[t * 3];
                    front = (m.Fx[t] * (ex - m.X[at])) + (m.Fy[t] * (ey - m.Y[at])) + (m.Fz[t] * (ez - m.Z[at])) > 1e-3f;
                }
                else
                {
                    front = (m.Fx[t] * tx) + (m.Fy[t] * ty) + (m.Fz[t] * tz) > 1e-4f;
                }

                _front[t] = front;
                if (front)
                {
                    _used[m.Tri[t * 3]] = true;
                    _used[m.Tri[(t * 3) + 1]] = true;
                    _used[m.Tri[(t * 3) + 2]] = true;
                }
            }

            // Straight at the view plane (what depth is measured along), whatever the camera.
            (tx, ty, tz) = ((e.Ay * Sin) - (e.Az * Cos), (e.By * Sin) - (e.Bz * Cos), (e.Wy * Sin) - (e.Wz * Cos));
            (float cu, float cv, float cd) = PhysicsView.Project(e.Cx, e.Cy, e.Cz);
            float pu = e.Cx - PhysicsView.Mid, pv = (e.Cy * Cos) + (e.Cz * Sin) - PhysicsView.EyeV;
            cu -= PhysicsView.Mid;
            cv -= PhysicsView.EyeV;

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

                float x = m.X[i] * e.Size, y = m.Y[i] * e.Size, z = m.Z[i] * e.Size;
                float u = (x * rx) + (y * ry) + (z * rz), v = (x * ux) + (y * uy) + (z * uz);
                float near = (x * tx) + (y * ty) + (z * tz);
                if (camera)
                {
                    float k = PhysicsView.ScaleAt(cd - near);
                    u = ((pu + u) * k) - cu;
                    v = ((pv + v) * k) - cv;
                }

                _u[i] = u;
                _v[i] = v;
                _near[i] = near;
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
                float open = 1f - ((1f - (m.Open[i] / 255f)) * SlingshotPhysicsFormLight.Shut((VolumeFamily)m.Family[i])), keep = 0.4f + (0.6f * open);
                Rgba c = m.Color[i];
                e.R[i] = r * c.R * (keep + (0.12f * (1f - open)));
                e.G[i] = g * c.G * (keep - (0.06f * (1f - open)));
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
        private void Order(VolumeFormEntry e, VolumeModel m)
        {
            int n = m.PieceCount;
            if (n == 1)
            {
                _order[0] = 0;
                return;
            }

            Array.Clear(_votes, 0, n * n);
            Array.Clear(_covers, 0, n);
            int squares = _w * _h;
            for (int s = 0; s < squares; s++)
            {
                int count = _count[s], at = s * Deep;
                for (int i = 0; i < count; i++)
                {
                    _covers[_who[at + i]]++;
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

            bool thin = AskThin(m);
            Toward(e, out float tx, out float ty, out float tz);
            for (int i = 0; i < n; i++)
            {
                _wait[i] = 0;
                _done[i] = false;
                VolumeModel.Piece piece = m.Pieces[i];
                if (piece.On > 0 && (piece.OnX * tx) + (piece.OnY * ty) + (piece.OnZ * tz) > 0f)
                {
                    // It lies on that one's side toward the viewer: after it, whatever the squares say.
                    _votes[((piece.On - 1) * n) + i] += 1 << 20;
                }
            }

            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    int net = _votes[(i * n) + j] - _votes[(j * n) + i];
                    if (net == 0 && thin)
                    {
                        net = _thinVotes[(i * n) + j] - _thinVotes[(j * n) + i];
                    }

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

        /// <summary>The votes of the pieces too thin for the squares (<see cref="Thin"/>), asked at their triangles' corners and middles; whether there are any.</summary>
        private bool AskThin(VolumeModel m)
        {
            int n = m.PieceCount;
            bool any = false;
            for (int p = 0; p < n; p++)
            {
                if (_covers[p] >= Thin)
                {
                    continue;
                }

                if (!any)
                {
                    Array.Clear(_thinVotes, 0, n * n);
                    any = true;
                }

                VolumeModel.Piece piece = m.Pieces[p];
                for (int t = piece.First; t < piece.First + piece.Count; t++)
                {
                    if (!_front[t])
                    {
                        continue;
                    }

                    int a = m.Tri[t * 3], b = m.Tri[(t * 3) + 1], c = m.Tri[(t * 3) + 2];
                    Ask(p, n, _u[a], _v[a], _near[a]);
                    Ask(p, n, _u[b], _v[b], _near[b]);
                    Ask(p, n, _u[c], _v[c], _near[c]);
                    Ask(p, n, (_u[a] + _u[b] + _u[c]) / 3f, (_v[a] + _v[b] + _v[c]) / 3f, (_near[a] + _near[b] + _near[c]) / 3f);
                }
            }

            return any;
        }

        private void Ask(int piece, int n, float u, float v, float near)
        {
            int x = Math.Min(_w - 1, (int)((u - _minU) * _scale)), y = Math.Min(_h - 1, (int)((v - _minV) * _scale)), s = (y * _w) + x, at = s * Deep;
            for (int k = 0; k < _count[s]; k++)
            {
                int other = _who[at + k];
                float d = _how[at + k] - near;
                if (other == piece || Math.Abs(d) < Beside)
                {
                    continue;
                }

                _thinVotes[d > 0f ? (piece * n) + other : (other * n) + piece]++;
            }
        }

        // ---- The page's meshes ----

        private void Emit(VolumeFormEntry e, VolumeModel m)
        {
            Silhouettes(m);
            e.PointCount = e.IndexCount = e.MeshCount = 0;
            int fronts = 0;
            for (int t = 0; t < m.Triangles; t++)
            {
                fronts += _front[t] ? 1 : 0;
            }

            // At most every front triangle once and twice again with its glints, and two triangles an edge.
            Reserve(e, e.SeenCount * 2, (fronts * (m.Glossy ? 9 : 3)) + (_edges * 6));
            _bareCount = 0;
            Toward(e, out float tx, out float ty, out float tz);
            (_glanceU, _glanceV) = PhysicsView.Camera ? Glance(e) : (0f, 0f);
            int picture = int.MinValue, mesh = -1, sheet = m.Sheet.Texture;
            for (int k = 0; k < m.PieceCount; k++)
            {
                VolumeModel.Piece piece = m.Pieces[_order[k]];
                if (Bares(_order[k], m.PieceCount))
                {
                    // It stands before a glossy piece: that one's glints first.
                    mesh = Glints(e, m, mesh, ref picture);
                }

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

                    int n = e.IndexCount;
                    e.Indices[n] = (ushort)Vertex(e, m, mesh, m.Tri[t * 3]);
                    e.Indices[n + 1] = (ushort)Vertex(e, m, mesh, m.Tri[(t * 3) + 1]);
                    e.Indices[n + 2] = (ushort)Vertex(e, m, mesh, m.Tri[(t * 3) + 2]);
                    e.IndexCount = n + 3;

                    // Its silhouettes, feathered over a pixel, straight after it: what of the piece lies before them covers them.
                    for (int s = _edgeHead[t]; s >= 0; s = _edgeNext[s])
                    {
                        int a = Vertex(e, m, mesh, _edgeA[s]), b = Vertex(e, m, mesh, _edgeB[s]), fa = Feather(e, m, mesh, _edgeA[s]), fb = Feather(e, m, mesh, _edgeB[s]);
                        n = e.IndexCount;
                        e.Indices[n] = (ushort)a;
                        e.Indices[n + 1] = (ushort)b;
                        e.Indices[n + 2] = (ushort)fb;
                        e.Indices[n + 3] = (ushort)a;
                        e.Indices[n + 4] = (ushort)fb;
                        e.Indices[n + 5] = (ushort)fa;
                        e.IndexCount = n + 6;
                    }
                }

                if (piece.Glossy)
                {
                    _bare[_bareCount++] = _order[k];
                }
            }

            Close(e, mesh);
            Glints(e, m, mesh, ref picture);
        }

        /// <summary>Whether a piece about to be drawn stands before a glossy one whose glints are not laid yet.</summary>
        private bool Bares(int piece, int n)
        {
            for (int i = 0; i < _bareCount; i++)
            {
                if (_votes[(_bare[i] * n) + piece] >= Spills)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The edges where the form turns away from the viewer (or ends): kept by the triangle in front, with each place's outward direction on the page.</summary>
        private void Silhouettes(VolumeModel m)
        {
            Array.Fill(_edgeHead, -1, 0, m.Triangles);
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

                int a = f0 ? m.EdgeA0[i] : m.EdgeA1[i], b = f0 ? m.EdgeB0[i] : m.EdgeB1[i], triangle = f0 ? t0 : t1;
                _edgeA[_edges] = a;
                _edgeB[_edges] = b;
                _edgeNext[_edges] = _edgeHead[triangle];
                _edgeHead[triangle] = _edges++;
                _outU[m.Weld[a]] = _outV[m.Weld[a]] = _outU[m.Weld[b]] = _outV[m.Weld[b]] = 0f;
                _outS[a] = _outT[a] = _outS[b] = _outT[b] = 0f;
            }

            for (int s = 0; s < _edges; s++)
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

                // And across the edge on the sheet, so its border has a size there too.
                float ds = m.S[b] - m.S[a], dt = m.T[b] - m.T[a], q = MathF.Sqrt((ds * ds) + (dt * dt));
                if (q > 1e-9f)
                {
                    _outS[a] -= dt / q;
                    _outT[a] += ds / q;
                    _outS[b] -= dt / q;
                    _outT[b] += ds / q;
                }
            }
        }

        /// <summary>
        /// Which side of a front triangle's edge is outside on the page: a triangle's corners run so that (b − a) × (c − a) points
        /// outward; with x right, y up and z away from the viewer they run clockwise seen from in front, so outward is to the left.
        /// </summary>
        private const float Winding = 1f;

        private int Begin(VolumeFormEntry e, int texture, bool glint)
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
            _stamp++;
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

        private int Vertex(VolumeFormEntry e, VolumeModel m, int mesh, int v) =>
            _mapStamp[v] == _stamp ? _map[v] : Add(e, mesh, v, v, _u[v], _v[v], m.S[v], m.T[v], m.Color[v].A);

        private int Feather(VolumeFormEntry e, VolumeModel m, int mesh, int v)
        {
            int key = v + m.Vertices;
            if (_mapStamp[key] == _stamp)
            {
                return _map[key];
            }

            int w = m.Weld[v];
            float ou = _outU[w], ov = _outV[w], l = MathF.Sqrt((ou * ou) + (ov * ov));
            float k = l > 1e-4f ? VolumeBrush.FeatherWidth / l : 0f;
            float os = _outS[v], ot = _outT[v], q = MathF.Sqrt((os * os) + (ot * ot));
            (os, ot) = q > 0.05f ? (os * Aside / q, ot * Aside / q) : (Aside, 0.43f * Aside);
            return Add(e, mesh, key, v, _u[v] + (ou * k), _v[v] + (ov * k), m.S[v] + os, m.T[v] + ot, 0);
        }

        /// <summary>A page vertex of the mesh being made, remembered by its key.</summary>
        private int Add(VolumeFormEntry e, int mesh, int key, int v, float u, float w, float s, float t, byte alpha)
        {
            if (e.PointCount == e.Source.Length)
            {
                Reserve(e, e.PointCount + 1, 0);
            }

            int i = e.PointCount++;
            e.Points[i * 2] = u;
            e.Points[(i * 2) + 1] = w;
            e.Texels[i * 2] = s;
            e.Texels[(i * 2) + 1] = t;
            e.Source[i] = v;
            e.Alpha[i] = alpha;
            int local = i - e.Meshes[mesh].First;
            _map[key] = local;
            _mapStamp[key] = _stamp;
            return local;
        }

        /// <summary>Room for so many page vertices and indices.</summary>
        private static void Reserve(VolumeFormEntry e, int points, int indices)
        {
            if (e.Source.Length < points)
            {
                int n = points + (points / 4);
                Array.Resize(ref e.Points, n * 2);
                Array.Resize(ref e.Texels, n * 2);
                Array.Resize(ref e.Tints, n);
                Array.Resize(ref e.Source, n);
                Array.Resize(ref e.Alpha, n);
            }

            if (e.Indices.Length < indices)
            {
                Array.Resize(ref e.Indices, indices + (indices / 4));
            }
        }

        /// <summary>
        /// The glossy pieces that wait for them again, over the glints' picture: the sheet's own (<see cref="VolumeSheet.Glints"/>:
        /// the mesh goes on, one call for the whole form) or the shared one. The mesh the surfaces go on in, or −1 for a new one.
        /// </summary>
        private int Glints(VolumeFormEntry e, VolumeModel m, int mesh, ref int picture)
        {
            if (_bareCount == 0)
            {
                return mesh;
            }

            bool own = m.OwnGlints;
            if (!own)
            {
                mesh = Begin(e, SlingshotPhysicsFormLight.Glints, true);
            }
            else if (mesh < 0 || e.Meshes[mesh].Texture != m.Sheet.Texture)
            {
                mesh = Begin(e, m.Sheet.Texture, false);
                picture = -1;
            }

            for (int k = 0; k < _bareCount; k++)
            {
                VolumeModel.Piece piece = m.Pieces[_bare[k]];

                // Across a turned body on the page, toward the light, for the reflections along its side. A body seen end on has
                // none, and one whose axis runs toward the light has them on neither side: there they fade into what mirrors by
                // direction, so nothing jumps as it tumbles.
                float au = (piece.Ax * e.Ax) + (piece.Ay * e.Bx) + (piece.Az * e.Wx);
                float av = (piece.Ax * ((e.Ay * Cos) + (e.Az * Sin))) + (piece.Ay * ((e.By * Cos) + (e.Bz * Sin))) + (piece.Az * ((e.Wy * Cos) + (e.Wz * Sin)));
                float al = MathF.Sqrt((au * au) + (av * av)), eu = 0f, ev = 0f, side = 0f;
                if (al > 0.3f)
                {
                    (eu, ev) = (-av / al, au / al);
                    float lit = (eu * SlingshotPhysicsMatcaps.L2X) + (ev * SlingshotPhysicsMatcaps.L2Y);
                    if (lit < 0f)
                    {
                        (eu, ev) = (-eu, -ev);
                    }

                    side = SheetPainter.Smooth(0.03f, 0.4f, Math.Abs(lit)) * SheetPainter.Smooth(0.3f, 0.55f, al);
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

                    float along = m.Tall[a] >= 0f && m.Tall[b] >= 0f && m.Tall[c] >= 0f ? side : 0f;
                    if (along > 0.004f)
                    {
                        Glint(e, m, mesh, a, b, c, 1, along, eu, ev);
                    }

                    if (along < 0.996f)
                    {
                        // A glass's flat end faces one way all over: its whole face would flash white at once, so it only gleams.
                        bool flat = (VolumeFamily)m.Family[a] is VolumeFamily.Glass or VolumeFamily.ClearGlass && (_nx[a] * _nx[b]) + (_ny[a] * _ny[b]) + (_nz[a] * _nz[b]) > 0.9999f && (_nx[a] * _nx[c]) + (_ny[a] * _ny[c]) + (_nz[a] * _nz[c]) > 0.9999f;
                        Glint(e, m, mesh, a, b, c, along > 0.004f ? 2 : 0, (1f - along) * (flat ? 0.38f : 1f), eu, ev);
                    }
                }
            }

            _bareCount = 0;
            Close(e, mesh);
            if (own)
            {
                return mesh;
            }

            if (e.Meshes[mesh].IndexCount == 0)
            {
                e.MeshCount--;
            }

            return -1;
        }

        /// <summary>A triangle's glints: by direction (<paramref name="way"/> 0, or 2 where they share the place with those along the side) or along its side (1), at a share.</summary>
        private void Glint(VolumeFormEntry e, VolumeModel m, int mesh, int a, int b, int c, int way, float share, float eu, float ev)
        {
            int n = e.IndexCount;
            e.Indices[n] = (ushort)Glint(e, m, mesh, a, way, share, eu, ev);
            e.Indices[n + 1] = (ushort)Glint(e, m, mesh, b, way, share, eu, ev);
            e.Indices[n + 2] = (ushort)Glint(e, m, mesh, c, way, share, eu, ev);
            e.IndexCount = n + 3;
        }

        private int Glint(VolumeFormEntry e, VolumeModel m, int mesh, int v, int way, float share, float eu, float ev)
        {
            int key = v + ((2 + way) * m.Vertices);
            if (_mapStamp[key] == _stamp)
            {
                return _map[key];
            }

            float s, t;
            var family = (VolumeFamily)m.Family[v];
            if (way == 1)
            {
                SlingshotPhysicsFormLight.AlongSide(-((_nx[v] * eu) + (_ny[v] * ev)), m.Tall[v], out s, out t);
            }
            else
            {
                SlingshotPhysicsFormLight.ByNormal(_nx[v] - _glanceU, _ny[v] - _glanceV, _nz[v], out s, out t);
            }

            if (m.OwnGlints)
            {
                m.Sheet.Place(family, way == 1, s, t, out s, out t);
            }
            else
            {
                SlingshotPhysicsFormLight.Place(family, way == 1, s, t, out s, out t);
            }

            // A flat face has one direction, a straight side one place across: a hair of the page's keeps its triangles from having no size on the picture.
            s += 2e-5f * _u[v];
            t += 2e-5f * _v[v];
            float open = m.Open[v] / 255f;
            return Add(e, mesh, key, ~v, _u[v], _v[v], s, t, (byte)(m.Gloss[v] * share * (0.25f + (0.75f * open))));
        }

        // ---- The outline ----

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

        // ---- Light ----

        /// <summary>
        /// Lights the form among its neighbours and packs its vertices' colours: each vertex's own tint times what the neighbours
        /// it meets keep from it (<paramref name="near"/>) and, where it faces the sun, what stands between them
        /// (<paramref name="sun"/>, asked as thing <paramref name="own"/>; null: no shadows).
        /// </summary>
        public static void Light(VolumeFormEntry e, VolumeOcclusion near, VolumeSun? sun, int own)
        {
            VolumeModel m = e.Model!;
            bool alone = near.Count == 0;
            for (int i = 0; i < e.SeenCount; i++)
            {
                int v = e.Seen[i];
                e.Keep[v] = 1f;
                e.Shade[v] = 0f;
                if (alone && sun == null)
                {
                    continue;
                }

                float x = m.X[v] * e.Size, y = m.Y[v] * e.Size, z = m.Z[v] * e.Size, nx = m.Nx[v], ny = m.Ny[v], nz = m.Nz[v];
                float wx = e.Cx + (x * e.Ax) + (y * e.Bx) + (z * e.Wx), wy = e.Cy + (x * e.Ay) + (y * e.By) + (z * e.Wy), wz = e.Cz + (x * e.Az) + (y * e.Bz) + (z * e.Wz);
                float ax = (nx * e.Ax) + (ny * e.Bx) + (nz * e.Wx), ay = (nx * e.Ay) + (ny * e.By) + (nz * e.Wy), az = (nx * e.Az) + (ny * e.Bz) + (nz * e.Wz);
                float shut = SlingshotPhysicsFormLight.Shut((VolumeFamily)m.Family[v]);
                if (!alone)
                {
                    e.Keep[v] = 1f - ((1f - near.At(wx, wy, wz, ax, ay, az)) * shut);
                }

                float facing = (ax * SlingshotPhysicsVolume.LightX) + (ay * SlingshotPhysicsVolume.LightY) + (az * SlingshotPhysicsVolume.LightZ);
                if (sun != null && facing > 0.02f)
                {
                    // From a little off its surface: what lies flat on it shades it all the same.
                    VolumeSun.At(wx + (ax * 0.02f), wy + (ay * 0.02f), wz + (az * 0.02f), out float a, out float b, out float h);
                    e.Shade[v] = sun.Shade(a, b, h, own, SunSoft, 0.03f) * Math.Min(1f, facing * 3.5f) * (0.5f + (0.5f * shut));
                }
            }

            e.Near = near.Key;
            for (int k = 0; k < e.MeshCount; k++)
            {
                VolumeFormEntry.Mesh mesh = e.Meshes[k];
                float gain = !mesh.Glint && mesh.Texture != m.Sheet.Texture ? SheetPainter.Exposure : 1f;
                for (int i = mesh.First; i < mesh.First + mesh.Count; i++)
                {
                    int v = e.Source[i];
                    float keep = e.Keep[v < 0 ? ~v : v], shade = e.Shade[v < 0 ? ~v : v];
                    if (v < 0)
                    {
                        e.Tints[i] = ((uint)(e.Alpha[i] * (0.3f + (0.7f * keep)) * (1f - (0.75f * shade))) << 24) | 0xFFFFFFu;
                        continue;
                    }

                    // Shut in it is darker and warmer; in the sun's shade darker and cooler, lit by the sky.
                    float dark = 1f - keep;
                    uint r = Byte(e.R[v] * gain * (keep + (0.13f * dark)) * (1f - (SunR * shade))), g = Byte(e.G[v] * gain * (keep - (0.08f * dark)) * (1f - (SunG * shade))), b = Byte(e.B[v] * gain * keep * (1f - (SunB * shade)));
                    e.Tints[i] = ((uint)e.Alpha[i] << 24) | (r << 16) | (g << 8) | b;
                }
            }
        }

        /// <summary>How far round it a vertex asks for the sun (texels of its picture: as far as the next vertex, <see cref="VolumeModelBuilder"/>'s longest side, so a shadow glides from one to the next and never falls between them), and how much of each colour the sun's shade takes.</summary>
        private const float SunSoft = 4f, SunR = 0.46f, SunG = 0.44f, SunB = 0.33f;

        private static uint Byte(float x) => x >= 255f ? 255u : x <= 0f ? 0u : (uint)(x + 0.5f);
    }
}
