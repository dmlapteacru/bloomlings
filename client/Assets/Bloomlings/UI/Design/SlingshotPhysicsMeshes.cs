using System;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Builds Slingshot+'s solids and their decorations as meshes (the owner's request of 2026-12-15): each solid a smooth
    /// mesh inside its collider (a box's edges rounded, its flat faces pillowed so they carry a gradient; a cylinder's and a
    /// frustum's caps rounded into their sides; a sphere an exact disc; a rock a lumpy ellipsoid pulled in from its collider),
    /// drawn as one indexed mesh whose picture coordinates are the view normals into its family's light picture
    /// (<see cref="SlingshotPhysicsMatcaps"/>); every decoration is geometry on the same surface drawn the same way (a raised
    /// board, a domed spot, a groove whose walls face each other, a band, a tube), so it takes the same light, its border
    /// feathered over a pixel; a detail picture in surface cells adds pits, grain and pores; the silhouette gets a thin edge in
    /// the solid's own darker hue, darker on the side away from the light. The look decorates through it in the solid's own
    /// frame (<see cref="IVolumeLook.Decorate"/>). Engine-free; it reuses its buffers.
    /// </summary>
    public sealed class VolumeBrush
    {
        /// <summary>The front of a round part's side (its −z), as an angle round its axis.</summary>
        public const float Front = -(float)Math.PI / 2f;

        private const int N = SlingshotPhysicsVolume.Segments;
        private const float TwoPi = (float)(2.0 * Math.PI);
        private const float Pillow = 0.22f;

        private static readonly float Cos = SlingshotPhysicsVolume.Cos, Sin = SlingshotPhysicsVolume.Sin;

        private readonly VolumeDrawList _list;
        private VolumeRenderer.Node _node;
        private int _order;
        private VolumeFamilyLight _fam = VolumeFamilyLight.All[0];
        private float _rho;

        // Mesh scratch: world positions, page positions, view normals, surface coordinates; triangles and their tiles.
        private float[] _wx = new float[1024], _wy = new float[1024], _wz = new float[1024], _pu = new float[1024], _pv = new float[1024];
        private float[] _nx = new float[1024], _ny = new float[1024], _nz = new float[1024], _ss = new float[1024], _st = new float[1024];
        private float[] _al = new float[1024];
        private int _pn;
        private int[] _tri = new int[3 * 2048];
        private byte[] _tile = new byte[2048];
        private int _tn;

        // The body's hull on the page, and at each hull point the body's view normal on the page (unit) and its tile.
        private int _hullFirst, _hullCount;
        private float[] _hullNu = new float[256], _hullNv = new float[256];
        private byte[] _hullTile = new byte[256];
        private int[] _vertexTiles = new int[3 * 1024];
        private int _edgeTiles = 1;
        private readonly double[] _keys = new double[1024];
        private readonly int[] _index = new int[1024], _hull = new int[2050];

        private readonly bool[] _faceSeen = new bool[6];
        private readonly bool[] _facetSeen = new bool[N];

        // A round solid's profile (rows from the foot's middle to the top's): radius, height, the normal's radial and up parts.
        private const int Rows = 16;

        // The profile's rows: the foot's flat edge, the side's ends, the top's flat edge.
        private const int FootFlat = 1, FootSide = 5, TopSide = 10, TopFlat = 14;
        private readonly float[] _pr = new float[Rows], _py = new float[Rows], _pnr = new float[Rows], _pny = new float[Rows];
        private float _capFoot, _capTop; // the flat caps' radii

        internal VolumeBrush(VolumeDrawList list)
        {
            _list = list;
        }

        public PhysicsPartShape Shape => _node.Shape;

        public float Width => _node.Hx * 2f;

        public float Height => _node.Hy * 2f;

        public float Depth => _node.Hz * 2f;

        public float Foot => _node.Foot;

        public VolumeSkin Skin => _node.Skin;

        public VolumePictures Pictures => _node.Pictures;

        public float Upright => _node.By;

        public float Rounding => _rho;

        /// <summary>The edge's width toward the light (cells).</summary>
        public float EdgeWidth => SlingshotPhysicsVolume.EdgeWidth;

        public int Item => _node.Item;

        /// <summary>The item's stable seed (<see cref="VolumeItem.Id"/>, else its place in the order added): a look's per-piece variety.</summary>
        public int Seed => _node.Seed;

        public float Radius(float y)
        {
            if (_node.Profile != null)
            {
                return _node.Hx * _node.Profile.At(y / _node.Hy);
            }

            if (_node.Shape != PhysicsPartShape.Frustum)
            {
                return _node.Hx;
            }

            float t = Math.Max(0f, Math.Min(1f, (y + _node.Hy) / (2f * _node.Hy)));
            return _node.Hx * (_node.Foot + ((1f - _node.Foot) * t));
        }

        public bool Visible(int face) => face >= 0 && face < 6 && _faceSeen[face];

        public bool Facing(float nx, float ny, float nz)
        {
            World(nx, ny, nz, out float x, out float y, out float z);
            return SlingshotPhysicsVolume.Facing(x, y, z);
        }

        public (float HalfU, float HalfV) FaceSize(int face) => face switch
        {
            0 or 1 => (_node.Hz, _node.Hy),
            2 or 3 => (_node.Hx, _node.Hz),
            _ => (_node.Hx, _node.Hy),
        };

        public float Roll => (float)Math.Atan2(-_node.Bx, (_node.By * Cos) + (_node.Bz * Sin));

        public float CapTurn
        {
            get
            {
                float av = (_node.Ay * Cos) + (_node.Az * Sin);
                float wv = (_node.Wy * Cos) + (_node.Wz * Sin);
                return (av * av) + (wv * wv) < 1e-8f ? 0f : (float)Math.Atan2(-av, wv);
            }
        }

        public (float U, float V) Project(float x, float y, float z)
        {
            ToWorld(x, y, z, out float wx, out float wy, out float wz);
            return (wx, (wy * Cos) + (wz * Sin));
        }

        // ================= The renderer's side =================

        internal void Bind(ref VolumeRenderer.Node node, int order)
        {
            _node = node;
            _order = order;
            _seals = 0;
            Detail = null;
            _fam = VolumeFamilyLight.Of(node.Skin.Family);
            for (int f = 0; f < 6; f++)
            {
                _faceSeen[f] = false;
            }

            switch (node.Shape)
            {
                case PhysicsPartShape.Box:
                    for (int f = 0; f < 6; f++)
                    {
                        BoxNormal(f, out float nx, out float ny, out float nz);
                        _faceSeen[f] = SlingshotPhysicsVolume.Facing(nx, ny, nz);
                    }

                    _rho = Rounding3(_node.Hx, _node.Hy, _node.Hz);
                    break;
                case PhysicsPartShape.Roof:
                    for (int f = 0; f < 5; f++)
                    {
                        RoofNormal(f, out float nx, out float ny, out float nz);
                        _faceSeen[f] = SlingshotPhysicsVolume.Facing(nx, ny, nz);
                    }

                    break;
                case PhysicsPartShape.Cylinder:
                case PhysicsPartShape.Frustum:
                case PhysicsPartShape.Turned:
                    RoundProfile();
                    break;
            }
        }

        private float RoundShare => _node.Skin.Round >= 0f ? _node.Skin.Round : _fam.Round;

        /// <summary>A box's rounded edges: the share of its short side, between 0.025 and 0.10 cells, never past 0.45 of the short side.</summary>
        private float Rounding3(float hx, float hy, float hz)
        {
            float shortSide = 2f * Math.Min(hx, Math.Min(hy, hz));
            return Math.Min(0.45f * shortSide, Math.Max(0.025f, Math.Min(0.10f, RoundShare * shortSide)));
        }

        /// <summary>The solid's body: its mesh in its material's matcap, its pictures with their light, its detail overlay.</summary>
        /// <summary>The tests' look at each vertex of a solid's body in its own frame (the drawing stays inside its collider).</summary>
        internal static Action<VolumeBrush, float, float, float>? BodyProbe;

        private bool _body;

        internal void Body()
        {
            MeshBegin();
            _body = BodyProbe != null;
            switch (_node.Shape)
            {
                case PhysicsPartShape.Box:
                    BoxBody();
                    break;
                case PhysicsPartShape.Roof:
                    RoofBody();
                    break;
                case PhysicsPartShape.Cylinder:
                case PhysicsPartShape.Frustum:
                case PhysicsPartShape.Turned:
                    RoundBody();
                    break;
                case PhysicsPartShape.Sphere:
                    _body = false;
                    SphereBody();
                    return;
                case PhysicsPartShape.Ellipsoid:
                    RockBody();
                    break;
            }

            _body = false;
            Hull();
            VolumeSkin skin = _node.Skin;
            if (BaseUnder)
            {
                Command(VolumeOp.Fill, VolumeRole.Base, -1, _hullFirst, _hullCount, 0f, 0f, BaseColor());
            }

            int tiles = skin.Side.Equals(skin.Top) && skin.Side.Equals(skin.Foot) && skin.Family == skin.TopFamily ? 1 : 3;
            if (_node.Shape == PhysicsPartShape.Ellipsoid)
            {
                tiles = skin.Upper.Equals(skin.Side) ? 1 : 3;
            }

            int texture = tiles == 1 ? SlingshotPhysicsMatcaps.Matcap(skin.Family, skin.Side) : SlingshotPhysicsMatcaps.Matcap(skin.Family, skin.TopFamily, skin.Side, _node.Shape == PhysicsPartShape.Ellipsoid ? skin.Upper : skin.Top, skin.Foot);
            _edgeTiles = tiles;
            if (tiles == 1)
            {
                for (int i = 0; i < _tn; i++)
                {
                    _tile[i] = 0;
                }
            }

            Emit(VolumeRole.Face, -1, texture, tiles, Rgba.White);
            if (skin.Detail != null && (string.Equals(skin.TopDetail, skin.Detail, StringComparison.Ordinal) || tiles == 1))
            {
                EmitDetail(SlingshotPhysicsMatcaps.Detail(skin.Detail, skin.Side), Rgba.White);
            }
            else if (skin.Detail != null || skin.TopDetail != null)
            {
                // The top tile's own detail (moss clumps over a stone's pits): the triangles split by tile.
                int all = _tn;
                if (skin.Detail != null)
                {
                    FilterTiles(false);
                    EmitDetail(SlingshotPhysicsMatcaps.Detail(skin.Detail, skin.Side), Rgba.White);
                    RestoreTiles(all);
                }

                if (skin.TopDetail != null && _node.Shape != PhysicsPartShape.Ellipsoid)
                {
                    FilterTiles(true);
                    EmitDetail(SlingshotPhysicsMatcaps.Detail(skin.TopDetail, skin.Top), Rgba.White);
                    RestoreTiles(all);
                }
            }

            if (_node.Pictures.Any && IsRound())
            {
                RoundPictures();
            }

            if (_node.Shape == PhysicsPartShape.Ellipsoid && tiles == 3)
            {
                MossCap();
            }
        }

        /// <summary>
        /// A rock's moss cap again over its top as a decoration with its detail (moss clumps laid flat over it), its border
        /// feathered over a pixel (the split between moss and stone follows the wavy ring, never a stepped mesh row).
        /// </summary>
        private void MossCap()
        {
            FilterTiles(true);
            for (int i = 0; i < _tn; i++)
            {
                _tile[i] = 0;
            }

            string? keep = Detail;
            Detail = _node.Skin.TopDetail;
            Decal(_node.Skin.Upper, _node.Skin.TopFamily, VolumeRole.Face);
            Detail = keep;
        }

        /// <summary>
        /// Whether an anti-aliased hull in the solid's own colour goes under its mesh (whose border the painters do not smooth):
        /// where its edge is faint (the glossy families' light rim, the yarn's halo), so the silhouette stays smooth.
        /// </summary>
        private bool BaseUnder => _fam.LitRim || _fam.EdgeAlpha < 0.78f;

        /// <summary>The hull's colour under the mesh: the side lit at its rim toward the light.</summary>
        private Rgba BaseColor() => SlingshotPhysicsMatcaps.Lit(_node.Skin.Family, _node.Skin.Side, -0.6f * SlingshotPhysicsMatcaps.L2X, -0.6f * SlingshotPhysicsMatcaps.L2Y, 0.8f);

        /// <summary>
        /// The silhouette's edge in the solid's own shaded hue (no dark outline; the owner's reference: −5 to −12 L*): one soft
        /// strip round the hull (<see cref="VolumeRole.Edge"/>, a mesh over the edge picture,
        /// <see cref="SlingshotPhysicsMatcaps.Edge"/>), each point coloured by the surface's own light at that silhouette normal,
        /// a little darker toward the light and darker still away from it, wider there (<see cref="SlingshotPhysicsVolume.EdgeWidth"/>
        /// to <see cref="SlingshotPhysicsVolume.AwayWidth"/>), blending round the hull with no step, a light rim just inside on the
        /// lit side, its outer border feathered over a pixel (the meshes' only anti-aliasing there); the hull itself as a
        /// <see cref="VolumeOp.Path"/> for taps (<see cref="VolumeRole.Outline"/>). Glossy translucent things keep a faint rim of
        /// their own colour, yarn a lighter fuzzy halo; and the edge of a decoration that reaches the silhouette in its own hue.
        /// </summary>
        internal void Edge()
        {
            VolumeFamilyLight f = _fam;
            Rgba side = _node.Skin.Side;
            bool wool = _node.Skin.Family == VolumeFamily.Wool;
            float width = SlingshotPhysicsVolume.EdgeWidth;
            if (wool || f.LitRim)
            {
                Rgba rim = wool ? SlingshotPhysicsMatcaps.Tone(side, f.EdgeMul, -0.1f).WithAlpha(f.EdgeAlpha) : SlingshotPhysicsMatcaps.Deepen(side, f.EdgeMul, 0.04f).WithAlpha(f.EdgeAlpha);
                width *= wool ? 0.75f : 0.8f;
                if (_node.Shape == PhysicsPartShape.Sphere)
                {
                    (float u, float v) = Centre();
                    Command(VolumeOp.Ring, VolumeRole.Outline, -1, _list.Point(u, v), 1, width, _node.Hx, rim);
                }
                else
                {
                    Command(VolumeOp.Stroke, VolumeRole.Outline, -1, _hullFirst, _hullCount, width, 0f, rim);
                }
            }
            else
            {
                Command(VolumeOp.Path, VolumeRole.Outline, -1, _hullFirst, _hullCount, 0f, 0f, default);
            }

            for (int i = 0; i < _seals; i++)
            {
                Command(VolumeOp.Line, VolumeRole.Edge, -1, _sealFirst[i], _sealCount[i], SlingshotPhysicsVolume.AwayWidth, 0f, _sealColor[i]);
            }

            _seals = 0;
        }

        /// <summary>
        /// The edge strip under the decorations (they lie on the surface and keep their own edges where they reach the
        /// silhouette: a post's moss fringe, a can's label), for every family but the glossy translucent ones and yarn.
        /// </summary>
        internal void EdgeUnder()
        {
            if (_node.Skin.Family == VolumeFamily.Wool || _fam.LitRim)
            {
                return;
            }

            if (_node.Shape == PhysicsPartShape.Sphere)
            {
                SphereHull();
            }

            EdgeStrip();
        }

        /// <summary>A sphere's silhouette as a hull: its rim's 40 points, each with its own outward normal.</summary>
        private void SphereHull()
        {
            (float cu, float cv) = Centre();
            const int rim = 40;
            if (_hullNu.Length < rim)
            {
                Array.Resize(ref _hullNu, rim * 2);
                Array.Resize(ref _hullNv, rim * 2);
                Array.Resize(ref _hullTile, rim * 2);
            }

            _hullFirst = -1;
            for (int k = 0; k < rim; k++)
            {
                int index = _list.Point(cu + (_node.Hx * RimCos[k]), cv + (_node.Hx * RimSin[k]));
                _hullFirst = _hullFirst < 0 ? index : _hullFirst;
                _hullNu[k] = RimCos[k];
                _hullNv[k] = RimSin[k];
                _hullTile[k] = 0;
            }

            _hullCount = rim;
            _edgeTiles = 1;
        }

        /// <summary>How wide the light rim just inside the edge runs on the lit side (cells).</summary>
        public const float CatchWidth = 0.014f;

        /// <summary>The edge strip: five rows round the hull (the feather, the silhouette, the edge's inner side, the light rim, its fade).</summary>
        private void EdgeStrip()
        {
            int n = _hullCount;
            if (n < 3)
            {
                return;
            }

            VolumeSkin skin = _node.Skin;
            Rgba top = _node.Shape == PhysicsPartShape.Ellipsoid ? skin.Upper : skin.Top;
            int tiles = _edgeTiles;
            int texture = tiles == 1 ? SlingshotPhysicsMatcaps.Edge(skin.Family, skin.Family, skin.Side, skin.Side, skin.Side, 1) : SlingshotPhysicsMatcaps.Edge(skin.Family, skin.TopFamily, skin.Side, top, skin.Foot, 3);
            const float D = SlingshotPhysicsMatcaps.Disc;
            float[] p = _list.Points;
            int first = _list.PointCount;
            for (int i = 0; i < n; i++)
            {
                int at = (_hullFirst + i) * 2;
                float u = p[at], v = p[at + 1];
                OutwardAt(i, out float ou, out float ov);
                float nu = _hullNu[i], nv = _hullNv[i];
                float lit = SlingshotPhysicsMatcaps.EdgeLitShare(nu, nv);
                // The rim away from the light is already the body's darkest shade: the edge there no wider than toward it.
                float w = SlingshotPhysicsVolume.EdgeWidth;
                float catchW = 0.004f + (CatchWidth * lit);
                float tile = tiles == 1 ? 0f : _hullTile[i];
                float s1 = (tile + 0.5f + (D * nu)) / tiles, t1 = 0.5f - (D * nv);
                float s2 = (tile + 0.5f + (D * 0.95f * nu)) / tiles, t2 = 0.5f - (D * 0.95f * nv);
                float s3 = (tile + 0.5f + (D * 0.8f * nu)) / tiles, t3 = 0.5f - (D * 0.8f * nv);
                _list.Point(u + (ou * FeatherWidth), v + (ov * FeatherWidth), s1, t1, 0);
                _list.Point(u, v, s1, t1, 255);
                _list.Point(u - (ou * w), v - (ov * w), s2, t2, 255);
                _list.Point(u - (ou * (w + (catchW * 0.5f))), v - (ov * (w + (catchW * 0.5f))), s3, t3, Alpha8(0.9f * lit));
                _list.Point(u - (ou * (w + catchW)), v - (ov * (w + catchW)), s3, t3, 0);
            }

            const int rows = 5;
            int indexFirst = _list.IndexTotal;
            for (int i = 0; i < n; i++)
            {
                int a = i * rows, b = ((i + 1) % n) * rows;
                for (int r = 0; r < rows - 1; r++)
                {
                    _list.Index(a + r);
                    _list.Index(b + r);
                    _list.Index(b + r + 1);
                    _list.Index(a + r);
                    _list.Index(b + r + 1);
                    _list.Index(a + r + 1);
                }
            }

            Command(VolumeOp.Mesh, VolumeRole.Edge, -1, first, n * rows, 0f, 0f, Rgba.White, texture, indexFirst, n * (rows - 1) * 6, vertexAlpha: true);
        }

        internal void Finish()
        {
            if (_node.Flash > 0f)
            {
                Rgba white = Rgba.White.WithAlpha(0.55f * Math.Min(1f, _node.Flash));
                if (_node.Shape == PhysicsPartShape.Sphere)
                {
                    (float u, float v) = Centre();
                    Command(VolumeOp.Disc, VolumeRole.Flash, -1, _list.Point(u, v), 1, 0f, _node.Hx, white);
                }
                else
                {
                    Command(VolumeOp.Fill, VolumeRole.Flash, -1, _hullFirst, _hullCount, 0f, 0f, white);
                }
            }
        }

        private (float U, float V) Centre() => (_node.Cx, (_node.Cy * Cos) + (_node.Cz * Sin));

        private void Command(VolumeOp op, VolumeRole role, int face, int first, int count, float width, float radius, Rgba color, int texture = -1, int indexFirst = 0, int indexCount = 0, bool vertexAlpha = false)
        {
            if (count <= 0 || first < 0)
            {
                return;
            }

            float alpha = _node.Alpha;
            Rgba shown = alpha >= 1f ? color : color.WithAlpha(color.A / 255f * Math.Max(0f, alpha));
            _list.Add(new VolumeCommand(op, role, face, _order, _node.Item, _node.Item >= 0 ? _node.Part : _node.Tag, first, count, width, radius, shown, texture, indexFirst, indexCount, vertexAlpha));
        }

        // ================= Frames =================

        private void World(float x, float y, float z, out float wx, out float wy, out float wz)
        {
            wx = (x * _node.Ax) + (y * _node.Bx) + (z * _node.Wx);
            wy = (x * _node.Ay) + (y * _node.By) + (z * _node.Wy);
            wz = (x * _node.Az) + (y * _node.Bz) + (z * _node.Wz);
        }

        private void ToWorld(float x, float y, float z, out float wx, out float wy, out float wz)
        {
            World(x, y, z, out wx, out wy, out wz);
            wx += _node.Cx;
            wy += _node.Cy;
            wz += _node.Cz;
        }

        private static void Unit(ref float x, ref float y, ref float z)
        {
            float length = (float)Math.Sqrt((x * x) + (y * y) + (z * z));
            if (length > 1e-6f)
            {
                x /= length;
                y /= length;
                z /= length;
            }
        }

        private static void Tangents(float ax, float ay, float az, out float ex, out float ey, out float ez, out float fx, out float fy, out float fz)
        {
            float upX = 0f, upY = 1f, upZ = 0f;
            if (Math.Abs(ay) > 0.9f)
            {
                upY = 0f;
                upZ = ay > 0f ? 1f : -1f;
            }

            ex = (ay * upZ) - (az * upY);
            ey = (az * upX) - (ax * upZ);
            ez = (ax * upY) - (ay * upX);
            Unit(ref ex, ref ey, ref ez);
            fx = (ey * az) - (ez * ay);
            fy = (ez * ax) - (ex * az);
            fz = (ex * ay) - (ey * ax);
        }

        // ================= Mesh scratch =================

        private void MeshBegin()
        {
            _pn = 0;
            _tn = 0;
        }

        private void Room()
        {
            if (_pn < _wx.Length)
            {
                return;
            }

            int n = _wx.Length * 2;
            Array.Resize(ref _wx, n);
            Array.Resize(ref _wy, n);
            Array.Resize(ref _wz, n);
            Array.Resize(ref _pu, n);
            Array.Resize(ref _pv, n);
            Array.Resize(ref _nx, n);
            Array.Resize(ref _ny, n);
            Array.Resize(ref _nz, n);
            Array.Resize(ref _ss, n);
            Array.Resize(ref _st, n);
            Array.Resize(ref _al, n);
        }

        /// <summary>A mesh vertex at a point of the solid's frame with a normal of its frame and surface coordinates (cells).</summary>
        private int MV(float lx, float ly, float lz, float nx, float ny, float nz, float s = 0f, float t = 0f)
        {
            if (_body)
            {
                BodyProbe?.Invoke(this, lx, ly, lz);
            }

            Room();
            ToWorld(lx, ly, lz, out float wx, out float wy, out float wz);
            World(nx, ny, nz, out float ax, out float ay, out float az);
            Unit(ref ax, ref ay, ref az);
            int i = _pn++;
            _wx[i] = wx;
            _wy[i] = wy;
            _wz[i] = wz;
            _pu[i] = wx;
            _pv[i] = (wy * Cos) + (wz * Sin);
            _nx[i] = ax;
            _ny[i] = (ay * Cos) + (az * Sin);
            _nz[i] = (ay * Sin) - (az * Cos);
            _ss[i] = s;
            _st[i] = t;
            _al[i] = 1f;
            return i;
        }

        /// <summary>A mesh vertex on the page with a view normal (tubes, billboards: never culled).</summary>
        private int PV(float u, float v, float vx, float vy, float vz, float s = 0f, float t = 0f)
        {
            Room();
            Unit(ref vx, ref vy, ref vz);
            int i = _pn++;
            _wx[i] = float.NaN;
            _pu[i] = u;
            _pv[i] = v;
            _nx[i] = vx;
            _ny[i] = vy;
            _nz[i] = vz;
            _ss[i] = s;
            _st[i] = t;
            _al[i] = 1f;
            return i;
        }

        /// <summary>A triangle; with <paramref name="cull"/> only when it faces the viewer (outward taken from the solid's middle).</summary>
        private void Tri(int a, int b, int c, int tile = 0, bool cull = true)
        {
            if (cull && !float.IsNaN(_wx[a]))
            {
                float e1x = _wx[b] - _wx[a], e1y = _wy[b] - _wy[a], e1z = _wz[b] - _wz[a];
                float e2x = _wx[c] - _wx[a], e2y = _wy[c] - _wy[a], e2z = _wz[c] - _wz[a];
                float nx = (e1y * e2z) - (e1z * e2y), ny = (e1z * e2x) - (e1x * e2z), nz = (e1x * e2y) - (e1y * e2x);
                float len = (nx * nx) + (ny * ny) + (nz * nz);
                if (len < 1e-14f)
                {
                    return;
                }

                float mx = ((_wx[a] + _wx[b] + _wx[c]) / 3f) - _node.Cx, my = ((_wy[a] + _wy[b] + _wy[c]) / 3f) - _node.Cy, mz = ((_wz[a] + _wz[b] + _wz[c]) / 3f) - _node.Cz;
                if ((nx * mx) + (ny * my) + (nz * mz) < 0f)
                {
                    nx = -nx;
                    ny = -ny;
                    nz = -nz;
                }

                if ((ny * -Sin) + (nz * Cos) >= -1e-6f * (float)Math.Sqrt(len))
                {
                    return;
                }
            }

            if (_tn * 3 + 3 > _tri.Length)
            {
                Array.Resize(ref _tri, _tri.Length * 2);
                Array.Resize(ref _tile, _tile.Length * 2);
            }

            _tri[_tn * 3] = a;
            _tri[(_tn * 3) + 1] = b;
            _tri[(_tn * 3) + 2] = c;
            _tile[_tn] = (byte)tile;
            _tn++;
        }

        private void Quad(int a, int b, int c, int d, int tile = 0, bool cull = true)
        {
            Tri(a, b, c, tile, cull);
            Tri(a, c, d, tile, cull);
        }

        // A mesh's vertices written once each (by vertex and tile), its triangles as indices.
        private int[] _remap = new int[3 * 1024];

        private void RemapRoom()
        {
            if (_remap.Length < _pn * 3)
            {
                _remap = new int[_pn * 6];
            }

            for (int i = 0; i < _pn * 3; i++)
            {
                _remap[i] = -1;
            }
        }

        /// <summary>The triangles as one indexed mesh over a light picture: each vertex's view normal picks its texel in its triangle's tile.</summary>
        private void Emit(VolumeRole role, int face, int texture, int tiles, Rgba color)
        {
            if (_tn == 0)
            {
                return;
            }

            RemapRoom();
            int firstPoint = _list.PointCount, firstIndex = _list.IndexTotal, unique = 0;
            for (int i = 0; i < _tn; i++)
            {
                int tile = _tile[i];
                for (int k = 0; k < 3; k++)
                {
                    int v = _tri[(i * 3) + k];
                    int key = (v * 3) + tile;
                    if (_remap[key] < 0)
                    {
                        (float s, float t) = MatcapTexel(v, tile, tiles);
                        _list.Point(_pu[v], _pv[v], s, t, Alpha8(_al[v]));
                        _remap[key] = unique++;
                    }

                    _list.Index(_remap[key]);
                }
            }

            Command(VolumeOp.Mesh, role, face, firstPoint, unique, 0f, 0f, color, texture, firstIndex, _tn * 3, _feathered);
        }

        private static byte Alpha8(float a) => (byte)(a <= 0f ? 0 : a >= 1f ? 255 : (int)Math.Round(a * 255f));

        private (float S, float T) MatcapTexel(int v, int tile, int tiles)
        {
            float nx = _nx[v], ny = _ny[v];
            if (_nz[v] < 0f)
            {
                float l = (float)Math.Sqrt((nx * nx) + (ny * ny));
                if (l > 1e-5f)
                {
                    nx /= l;
                    ny /= l;
                }
            }

            // A hair of the page position in the texel keeps a strip of one normal from a degenerate picture triangle (Skia's
            // raster skips those).
            // Relative to the solid's middle on the page (both page coordinates), so a solid moved without turning keeps its texels.
            const float D = SlingshotPhysicsMatcaps.Disc;
            (float cu, float cv) = Centre();
            return ((tile + 0.5f + (D * nx) + (0.0015f * (_pu[v] - cu))) / tiles, 0.5f - (D * ny) + (0.0015f * (_pv[v] - cv)));
        }

        private bool _feathered;
        private float[] _accU = new float[1024], _accV = new float[1024];
        private int[] _skirt = new int[1024];

        /// <summary>Whether decorations get their feathered skirts (on; the timing harness compares).</summary>
        internal static bool Feathers = true;

        /// <summary>Page cells of a decoration's soft edge (about a pixel on a phone).</summary>
        public const float FeatherWidth = 0.009f;

        /// <summary>
        /// A skirt round the triangles' outer edges: each boundary edge pushed out on the page by <see cref="FeatherWidth"/> into
        /// vertices of alpha 0 (the same texels), so the mesh's edge fades over a pixel instead of stepping (meshes are not
        /// anti-aliased on either host).
        /// </summary>
        // An open-addressed table of edges (two vertices) and how many triangles use each, stamped so it never needs clearing.
        private long[] _edgeKey = new long[8192];
        private int[] _edgeUse = new int[8192], _edgeStamp = new int[8192];
        private int _stamp;

        private int EdgeSlot(long key)
        {
            int mask = _edgeKey.Length - 1;
            int slot = (int)((ulong)(key * unchecked((long)0x9E3779B97F4A7C15UL)) >> 40) & mask;
            while (_edgeStamp[slot] == _stamp && _edgeKey[slot] != key)
            {
                slot = (slot + 1) & mask;
            }

            return slot;
        }

        private int EdgeUse(int a, int b)
        {
            long key = ((long)Math.Min(a, b) << 32) | (uint)Math.Max(a, b);
            int slot = EdgeSlot(key);
            return _edgeStamp[slot] == _stamp ? _edgeUse[slot] : 0;
        }

        private void Feather()
        {
            if (_tn * 6 > _edgeKey.Length)
            {
                int size = _edgeKey.Length;
                while (size < _tn * 6)
                {
                    size *= 2;
                }

                _edgeKey = new long[size];
                _edgeUse = new int[size];
                _edgeStamp = new int[size];
            }

            _stamp++;
            for (int i = 0; i < _tn; i++)
            {
                for (int k = 0; k < 3; k++)
                {
                    int a = _tri[(i * 3) + k], b = _tri[(i * 3) + ((k + 1) % 3)];
                    long key = ((long)Math.Min(a, b) << 32) | (uint)Math.Max(a, b);
                    int slot = EdgeSlot(key);
                    if (_edgeStamp[slot] != _stamp)
                    {
                        _edgeStamp[slot] = _stamp;
                        _edgeKey[slot] = key;
                        _edgeUse[slot] = 0;
                    }

                    _edgeUse[slot]++;
                }
            }

            if (_accU.Length < _pn)
            {
                Array.Resize(ref _accU, _pn * 2);
                Array.Resize(ref _accV, _pn * 2);
                Array.Resize(ref _skirt, _pn * 2);
            }

            for (int i = 0; i < _pn; i++)
            {
                _accU[i] = 0f;
                _accV[i] = 0f;
                _skirt[i] = -1;
            }

            int triangles = _tn;
            for (int i = 0; i < triangles; i++)
            {
                for (int k = 0; k < 3; k++)
                {
                    int a = _tri[(i * 3) + k], b = _tri[(i * 3) + ((k + 1) % 3)], c = _tri[(i * 3) + ((k + 2) % 3)];
                    if (EdgeUse(a, b) != 1)
                    {
                        continue;
                    }

                    float eu = _pu[b] - _pu[a], ev = _pv[b] - _pv[a], l = (float)Math.Sqrt((eu * eu) + (ev * ev));
                    if (l < 1e-6f)
                    {
                        continue;
                    }

                    float nu = -ev / l, nv = eu / l;
                    if ((nu * (_pu[c] - _pu[a])) + (nv * (_pv[c] - _pv[a])) > 0f)
                    {
                        nu = -nu;
                        nv = -nv;
                    }

                    _accU[a] += nu;
                    _accV[a] += nv;
                    _accU[b] += nu;
                    _accV[b] += nv;
                }
            }

            int count = _pn;
            for (int i = 0; i < count; i++)
            {
                float l = (float)Math.Sqrt((_accU[i] * _accU[i]) + (_accV[i] * _accV[i]));
                if (l < 1e-5f)
                {
                    continue;
                }

                int j = PV(_pu[i] + (_accU[i] / l * FeatherWidth), _pv[i] + (_accV[i] / l * FeatherWidth), _nx[i], _ny[i], Math.Max(0f, _nz[i]), _ss[i], _st[i]);
                _nx[j] = _nx[i];
                _ny[j] = _ny[i];
                _nz[j] = _nz[i];
                _al[j] = 0f;
                _skirt[i] = j;
            }

            for (int i = 0; i < triangles; i++)
            {
                for (int k = 0; k < 3; k++)
                {
                    int a = _tri[(i * 3) + k], b = _tri[(i * 3) + ((k + 1) % 3)];
                    if (EdgeUse(a, b) != 1 || _skirt[a] < 0 || _skirt[b] < 0)
                    {
                        continue;
                    }

                    int tile = _tile[i];
                    Tri(a, b, _skirt[b], tile, cull: false);
                    Tri(a, _skirt[b], _skirt[a], tile, cull: false);
                }
            }
        }

        private int[] _triKeep = new int[3 * 2048];
        private byte[] _tileKeep = new byte[2048];

        /// <summary>Keeps only the top tile's triangles (or all but them), saving the rest for <see cref="RestoreTiles"/>.</summary>
        private void FilterTiles(bool top)
        {
            if (_triKeep.Length < _tri.Length)
            {
                _triKeep = new int[_tri.Length];
                _tileKeep = new byte[_tile.Length];
            }

            Array.Copy(_tri, _triKeep, _tn * 3);
            Array.Copy(_tile, _tileKeep, _tn);
            int n = 0;
            for (int i = 0; i < _tn; i++)
            {
                if ((_tile[i] == 1) == top)
                {
                    _tri[n * 3] = _triKeep[i * 3];
                    _tri[(n * 3) + 1] = _triKeep[(i * 3) + 1];
                    _tri[(n * 3) + 2] = _triKeep[(i * 3) + 2];
                    _tile[n] = _tileKeep[i];
                    n++;
                }
            }

            _tn = n;
        }

        private void RestoreTiles(int all)
        {
            Array.Copy(_triKeep, _tri, all * 3);
            Array.Copy(_tileKeep, _tile, all);
            _tn = all;
        }

        /// <summary>The same triangles again over a detail picture in their surface coordinates (cells; the picture repeats).</summary>
        private void EmitDetail(int texture, Rgba color)
        {
            if (_tn == 0)
            {
                return;
            }

            // Seeded by the piece's stable id, never its place in the order added: its surface keeps still when another pops.
            uint h = (uint)((_node.Seed + 7) * 7919) ^ (uint)((_node.Part + 3) * 104729) ^ (uint)(_node.Tag * 31);
            h = (h ^ (h >> 13)) * 1274126177u;
            float offS = ((h >> 8) & 0xFF) / 255f, offT = ((h >> 16) & 0xFF) / 255f;
            RemapRoom();
            int firstPoint = _list.PointCount, firstIndex = _list.IndexTotal, unique = 0;
            for (int i = 0; i < _tn * 3; i++)
            {
                int v = _tri[i];
                if (_remap[v * 3] < 0)
                {
                    _list.Point(_pu[v], _pv[v], (_ss[v] / SlingshotPhysicsMatcaps.DetailCells) + offS, (_st[v] / SlingshotPhysicsMatcaps.DetailCells) + offT, Alpha8(_al[v]));
                    _remap[v * 3] = unique++;
                }

                _list.Index(_remap[v * 3]);
            }

            Command(VolumeOp.Mesh, VolumeRole.Detail, -1, firstPoint, unique, 0f, 0f, color, texture, firstIndex, _tn * 3, _feathered);
        }

        /// <summary>The same triangles over a picture: the surface coordinates are the picture's (0–1).</summary>
        private void EmitPicture(int texture, Rgba color, VolumeRole role, int face)
        {
            if (_tn == 0)
            {
                return;
            }

            RemapRoom();
            int firstPoint = _list.PointCount, firstIndex = _list.IndexTotal, unique = 0;
            for (int i = 0; i < _tn * 3; i++)
            {
                int v = _tri[i];
                if (_remap[v * 3] < 0)
                {
                    _list.Point(_pu[v], _pv[v], _ss[v], _st[v]);
                    _remap[v * 3] = unique++;
                }

                _list.Index(_remap[v * 3]);
            }

            Command(VolumeOp.Mesh, role, face, firstPoint, unique, 0f, 0f, color, texture, firstIndex, _tn * 3);
        }

        /// <summary>A detail overlay a look lays over its next decorations too (a board's grain), or null.</summary>
        public string? Detail { get; set; }

        /// <summary>Emits a decoration's triangles in its colour's matcap (its alpha the mesh's).</summary>
        private void Decal(Rgba color, VolumeFamily mat, VolumeRole role = VolumeRole.Decal, int face = -1)
        {
            if (_tn > 0 && color.A > 0)
            {
                if (Feathers)
                {
                    Feather();
                }

                _feathered = true;
                Emit(role, face, SlingshotPhysicsMatcaps.Matcap(mat, color.WithAlpha(1f)), 1, Rgba.White.WithAlpha(color.A / 255f));
                if (Detail != null)
                {
                    EmitDetail(SlingshotPhysicsMatcaps.Detail(Detail, color.WithAlpha(1f)), Rgba.White.WithAlpha(color.A / 255f));
                }

                _feathered = false;
            }

            MeshBegin();
        }

        // Edge runs waiting for the edge: a decoration that runs to the silhouette gets the edge in its own hue there.
        private readonly int[] _sealFirst = new int[8], _sealCount = new int[8];
        private readonly Rgba[] _sealColor = new Rgba[8];
        private int _seals;

        private void Seal(int first, int count, Rgba color)
        {
            if (_seals < _sealFirst.Length && count > 1)
            {
                _sealFirst[_seals] = first;
                _sealCount[_seals] = count;
                _sealColor[_seals] = color;
                _seals++;
            }
        }

        private VolumeFamily M(VolumeFamily? mat) => mat ?? _node.Skin.Family;

        // ================= Boxes =================

        private void BoxNormal(int face, out float nx, out float ny, out float nz)
        {
            float sign = (face & 1) == 0 ? -1f : 1f;
            _node.Axis(face / 2, out nx, out ny, out nz);
            nx *= sign;
            ny *= sign;
            nz *= sign;
        }

        private float Half(int axis) => axis == 0 ? _node.Hx : axis == 1 ? _node.Hy : _node.Hz;

        /// <summary>
        /// A point of the box's frame on (or at) one of its faces' planes moved onto the rounded box (radius ρ inside the
        /// collider's box), and its normal: bent outward over the rounded edges and a little toward the face's edges across its
        /// flat part (the pillow), fading at the rounded edges so neighbouring faces meet with the same normal.
        /// </summary>
        private void BoxSurface(float px, float py, float pz, out float x, out float y, out float z, out float nx, out float ny, out float nz)
        {
            float rho = Math.Max(1e-4f, _rho);
            Span<float> p = stackalloc float[3] { px, py, pz };
            Span<float> q = stackalloc float[3];
            Span<float> e = stackalloc float[3];
            int dominant = 0;
            for (int i = 0; i < 3; i++)
            {
                float h = Math.Max(0f, Half(i) - rho);
                q[i] = Math.Max(-h, Math.Min(h, p[i]));
                e[i] = (p[i] - q[i]) / rho;
                if (Math.Abs(e[i]) > Math.Abs(e[dominant]))
                {
                    dominant = i;
                }
            }

            float len = (float)Math.Sqrt((e[0] * e[0]) + (e[1] * e[1]) + (e[2] * e[2]));
            if (len < 1e-5f)
            {
                len = 1f;
            }

            x = q[0] + (rho * e[0] / len);
            y = q[1] + (rho * e[1] / len);
            z = q[2] + (rho * e[2] / len);
            Span<float> n = stackalloc float[3] { e[0], e[1], e[2] };
            for (int i = 0; i < 3; i++)
            {
                if (i == dominant)
                {
                    continue;
                }

                int o = 3 - i - dominant;
                float h = Half(i) - rho;
                if (h <= 1e-4f)
                {
                    continue;
                }

                n[i] += Pillow * (q[i] / h) * (1f - Math.Min(1f, Math.Abs(e[i]))) * (1f - Math.Min(1f, Math.Abs(e[o])));
            }

            nx = n[0];
            ny = n[1];
            nz = n[2];
        }

        // The six bevel-aware coordinates along a face's side: its edges, 22.5°, 0° of the rounded edge, and the same at the other end.
        private void Steps(float h, Span<float> s)
        {
            float rho = _rho;
            s[0] = -h;
            s[1] = -(h - (0.586f * rho));
            s[2] = -(h - rho);
            s[3] = h - rho;
            s[4] = h - (0.586f * rho);
            s[5] = h;
        }

        /// <summary>A face's surface coordinates (cells) for its detail: across it and down it as the viewer sees it upright.</summary>
        private static void FaceST(int face, float x, float y, float z, out float s, out float t)
        {
            (s, t) = face switch
            {
                0 => (-z, -y),
                1 => (z, -y),
                2 => (x, z),
                3 => (x, -z),
                4 => (x, -y),
                _ => (-x, -y),
            };
        }

        private void BoxBody()
        {
            Span<float> sb = stackalloc float[6];
            Span<float> sc = stackalloc float[6];
            Span<float> p = stackalloc float[3];
            for (int f = 0; f < 6; f++)
            {
                int a = f / 2, b = (a + 1) % 3, c = (a + 2) % 3;
                float sign = (f & 1) == 0 ? -1f : 1f;
                Steps(Half(b), sb);
                Steps(Half(c), sc);
                int start = _pn;
                for (int i = 0; i < 6; i++)
                {
                    for (int j = 0; j < 6; j++)
                    {
                        p[a] = sign * Half(a);
                        p[b] = sb[i];
                        p[c] = sc[j];
                        BoxSurface(p[0], p[1], p[2], out float x, out float y, out float z, out float nx, out float ny, out float nz);
                        FaceST(f, x, y, z, out float s, out float t);
                        MV(x, y, z, nx, ny, nz, s, t);
                    }
                }

                int tile = f == 3 ? 1 : f == 2 ? 2 : 0;
                for (int i = 0; i < 5; i++)
                {
                    for (int j = 0; j < 5; j++)
                    {
                        int v0 = start + (i * 6) + j;
                        Quad(v0, v0 + 6, v0 + 7, v0 + 1, tile);
                    }
                }
            }
        }

        /// <summary>A face's middle and its (u, v) directions in the frame (as the kit's look decorates faces).</summary>
        private void FaceAxes(int face, out float ox, out float oy, out float oz, out float ux, out float uy, out float uz, out float vx, out float vy, out float vz)
        {
            if (_node.Shape == PhysicsPartShape.Roof)
            {
                RoofFace(face, out ox, out oy, out oz, out ux, out uy, out uz, out vx, out vy, out vz);
                return;
            }

            (ox, oy, oz, ux, uy, uz, vx, vy, vz) = face switch
            {
                0 => (-_node.Hx, 0f, 0f, 0f, 0f, -1f, 0f, 1f, 0f),
                1 => (_node.Hx, 0f, 0f, 0f, 0f, 1f, 0f, 1f, 0f),
                2 => (0f, -_node.Hy, 0f, 1f, 0f, 0f, 0f, 0f, -1f),
                3 => (0f, _node.Hy, 0f, 1f, 0f, 0f, 0f, 0f, 1f),
                4 => (0f, 0f, -_node.Hz, 1f, 0f, 0f, 0f, 1f, 0f),
                _ => (0f, 0f, _node.Hz, -1f, 0f, 0f, 0f, 1f, 0f),
            };
        }

        /// <summary>A vertex at (u, v) of a face (box or roof), on the surface with its normal, plus an extra tilt (frame units).</summary>
        private int FaceVertex(int face, float u, float v, float tu = 0f, float tv = 0f)
        {
            FaceAxes(face, out float ox, out float oy, out float oz, out float ux, out float uy, out float uz, out float vx, out float vy, out float vz);
            float px = ox + (u * ux) + (v * vx), py = oy + (u * uy) + (v * vy), pz = oz + (u * uz) + (v * vz);
            float x, y, z, nx, ny, nz;
            if (_node.Shape == PhysicsPartShape.Box)
            {
                BoxSurface(px, py, pz, out x, out y, out z, out nx, out ny, out nz);
                Unit(ref nx, ref ny, ref nz);
            }
            else
            {
                (x, y, z) = (px, py, pz);
                RoofLocalNormal(face, out nx, out ny, out nz);
            }

            nx += (tu * ux) + (tv * vx);
            ny += (tu * uy) + (tv * vy);
            nz += (tu * uz) + (tv * vz);
            return MV(x, y, z, nx, ny, nz, u, v);
        }

        /// <summary>
        /// A polygon on a face (points (a, b) turned by <paramref name="turn"/>, scaled, put at (u, v)), as a fan from its
        /// middle; <paramref name="raise"/> cells in from its edge its rim bends outward by <paramref name="tilt"/> (a raised
        /// board, a domed spot), so the light catches its upper left edge and leaves its lower right one.
        /// </summary>
        public void Face(int face, float[] shape, int count, float u, float v, float scale, float turn, Rgba color, VolumeFamily? mat = null, float raise = 0f, float tilt = 0.7f)
        {
            if (!Visible(face) || count < 3)
            {
                return;
            }

            float cos = (float)Math.Cos(turn), sin = (float)Math.Sin(turn);
            float cu = 0f, cv = 0f;
            Span<float> pu = stackalloc float[count];
            Span<float> pv = stackalloc float[count];
            for (int i = 0; i < count; i++)
            {
                float a = shape[i * 2], b = shape[(i * 2) + 1];
                pu[i] = u + (((a * cos) - (b * sin)) * scale);
                pv[i] = v + (((a * sin) + (b * cos)) * scale);
                cu += pu[i];
                cv += pv[i];
            }

            cu /= count;
            cv /= count;
            FacePolygon(face, pu, pv, cu, cv, color, M(mat), raise, tilt);
        }

        private void FacePolygon(int face, Span<float> pu, Span<float> pv, float cu, float cv, Rgba color, VolumeFamily mat, float raise, float tilt)
        {
            int count = pu.Length;
            MeshBegin();
            int centre = FaceVertex(face, cu, cv);
            float t = (float)Math.Tan(tilt);
            int ring0 = _pn;
            for (int i = 0; i < count; i++)
            {
                float du = pu[i] - cu, dv = pv[i] - cv, d = (float)Math.Sqrt((du * du) + (dv * dv));
                float ou = d > 1e-5f ? du / d : 0f, ov = d > 1e-5f ? dv / d : 0f;
                if (raise > 0f)
                {
                    float inset = Math.Min(raise, d * 0.95f);
                    FaceVertex(face, pu[i] - (ou * inset), pv[i] - (ov * inset));
                }

                FaceVertex(face, pu[i], pv[i], raise > 0f ? ou * t : 0f, raise > 0f ? ov * t : 0f);
            }

            int stride = raise > 0f ? 2 : 1;
            for (int i = 0; i < count; i++)
            {
                int j = (i + 1) % count;
                int ai = ring0 + (i * stride), aj = ring0 + (j * stride);
                Tri(centre, ai, aj, 0, cull: false);
                if (raise > 0f)
                {
                    Quad(ai, ai + 1, aj + 1, aj, 0, cull: false);
                }
            }

            Decal(color, mat);
        }

        /// <summary>A rectangle on a face, from (u0, v0) to (u1, v1) round its middle.</summary>
        public void FaceRect(int face, float u0, float v0, float u1, float v1, Rgba color, VolumeFamily? mat = null, float raise = 0f, float tilt = 0.7f)
        {
            if (!Visible(face))
            {
                return;
            }

            Span<float> pu = stackalloc float[4] { u0, u1, u1, u0 };
            Span<float> pv = stackalloc float[4] { v0, v0, v1, v1 };
            if (raise <= 0f)
            {
                FacePolygon(face, pu, pv, (u0 + u1) / 2f, (v0 + v1) / 2f, color, M(mat), 0f, 0f);
                return;
            }

            // A raised board: its rim's normals bend outward across its edges (not its corners' diagonals).
            MeshBegin();
            float t = (float)Math.Tan(tilt), lu = Math.Min(raise, Math.Abs(u1 - u0) * 0.45f), lv = Math.Min(raise, Math.Abs(v1 - v0) * 0.45f);
            float su = Math.Sign(u1 - u0), sv = Math.Sign(v1 - v0);
            Span<float> us = stackalloc float[4] { u0, u0 + (su * lu), u1 - (su * lu), u1 };
            Span<float> vs = stackalloc float[4] { v0, v0 + (sv * lv), v1 - (sv * lv), v1 };
            Span<float> tus = stackalloc float[4] { -su * t, 0f, 0f, su * t };
            Span<float> tvs = stackalloc float[4] { -sv * t, 0f, 0f, sv * t };
            int start = _pn;
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    FaceVertex(face, us[i], vs[j], tus[i], tvs[j]);
                }
            }

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    int a = start + (i * 4) + j;
                    Quad(a, a + 4, a + 5, a + 1, 0, cull: false);
                }
            }

            Decal(color, M(mat));
        }

        /// <summary>A groove on a face from (u0, v0) to (u1, v1): a thin strip whose walls face each other, so the light catches its far wall.</summary>
        public void FaceLine(int face, float u0, float v0, float u1, float v1, float width, Rgba color, VolumeFamily? mat = null, bool bead = false)
        {
            if (!Visible(face))
            {
                return;
            }

            float du = u1 - u0, dv = v1 - v0, d = (float)Math.Sqrt((du * du) + (dv * dv));
            if (d < 1e-5f)
            {
                return;
            }

            float pu = -dv / d, pv = du / d, half = width / 2f, t = bead ? 0.9f : -1.1f;
            MeshBegin();
            int start = _pn;
            for (int e = 0; e < 2; e++)
            {
                float u = e == 0 ? u0 : u1, v = e == 0 ? v0 : v1;
                for (int k = -1; k <= 1; k++)
                {
                    FaceVertex(face, u + (pu * half * k), v + (pv * half * k), pu * t * k, pv * t * k);
                }
            }

            Quad(start, start + 3, start + 4, start + 1, 0, cull: false);
            Quad(start + 1, start + 4, start + 5, start + 2, 0, cull: false);
            Decal(color, M(mat));
        }

        /// <summary>
        /// The face's (u, v) direction that runs away from the light on the page (toward the lower right), a unit vector in
        /// face units; (0, 0) when the face is seen edge on.
        /// </summary>
        public (float U, float V) FaceAway(int face)
        {
            FaceAxes(face, out _, out _, out _, out float ux, out float uy, out float uz, out float vx, out float vy, out float vz);
            World(ux, uy, uz, out float aux, out float auy, out float auz);
            World(vx, vy, vz, out float avx, out float avy, out float avz);
            float pu1 = aux, pv1 = (auy * Cos) + (auz * Sin), pu2 = avx, pv2 = (avy * Cos) + (avz * Sin);
            float det = (pu1 * pv2) - (pu2 * pv1);
            if (Math.Abs(det) < 0.05f)
            {
                return (0f, 0f);
            }

            float tu = -SlingshotPhysicsMatcaps.L2X, tv = -SlingshotPhysicsMatcaps.L2Y;
            float a = ((tu * pv2) - (tv * pu2)) / det, b = ((pu1 * tv) - (pv1 * tu)) / det, l = (float)Math.Sqrt((a * a) + (b * b));
            return l < 1e-5f ? (0f, 0f) : (a / l, b / l);
        }

        /// <summary>
        /// An engraved groove across a face (the owner's reference: cut into the material, never a drawn stroke): a core of the
        /// surface's own hue ×0.82, and a thin lit lip just past it on the side away from the light (×1.15), where its far wall
        /// catches the light. <paramref name="surface"/> is the colour of what it is cut into.
        /// </summary>
        public void FaceGroove(int face, float u0, float v0, float u1, float v1, float width, Rgba surface, VolumeFamily? mat = null, float core = 0.82f)
        {
            (float au, float av) = FaceAway(face);
            if (au != 0f || av != 0f)
            {
                float o = width * 0.62f;
                FaceLine(face, u0 + (au * o), v0 + (av * o), u1 + (au * o), v1 + (av * o), width * 0.45f, SlingshotPhysicsMatcaps.Tone(surface, 1.15f, -0.04f).WithAlpha(0.75f), mat, bead: true);
            }

            FaceLine(face, u0, v0, u1, v1, width, SlingshotPhysicsMatcaps.Tone(surface, core, 0.06f), mat);
        }

        /// <summary>
        /// A crack across a face from (u0, v0) toward (u1, v1): a random walk seeded by <paramref name="seed"/> (steps 0.4–1.6 of
        /// the mean, turns of 0.1–0.5 rad pulled back toward its way), one short branch, its width tapering from
        /// <paramref name="width"/> to a quarter of it, each step engraved (<see cref="FaceGroove"/>) in the surface's own hue.
        /// </summary>
        public void FaceCrack(int face, float u0, float v0, float u1, float v1, float width, Rgba surface, int seed, VolumeFamily? mat = null)
        {
            int n = CrackWalk(u0, v0, u1, v1, seed, _crack);

            // One short branch from a middle step, thinner.
            int from = Math.Max(1, n / 2);
            float bu = _crack[from * 2], bv = _crack[(from * 2) + 1];
            float du = (u1 - u0) / (n - 1), dv = (v1 - v0) / (n - 1), side = (Rand(seed, 77) < 0.5f ? -1f : 1f) * 0.9f;
            int m = CrackWalk(bu, bv, bu + (du * 0.8f) - (dv * side), bv + (dv * 0.8f) + (du * side), seed + 101, _branch, 3);

            // The lips first, then the cores (each pass one painter call: its steps join).
            (float au, float av) = FaceAway(face);
            Rgba lip = SlingshotPhysicsMatcaps.Tone(surface, 1.15f, -0.04f).WithAlpha(0.75f), dark = SlingshotPhysicsMatcaps.Tone(surface, 0.6f, 0.08f);
            for (int pass = au != 0f || av != 0f ? 0 : 1; pass < 2; pass++)
            {
                for (int k = 0; k < 2; k++)
                {
                    float[] path = k == 0 ? _crack : _branch;
                    int count = k == 0 ? n : m;
                    for (int i = 0; i + 1 < count; i++)
                    {
                        float w = k == 0 ? width * (1f - (0.72f * i / (count - 1))) : width * 0.4f * (1f - (0.5f * i / count));
                        float o = pass == 0 ? w * 0.62f : 0f;
                        FaceLine(face, path[i * 2] + (au * o), path[(i * 2) + 1] + (av * o), path[(i + 1) * 2] + (au * o), path[((i + 1) * 2) + 1] + (av * o), pass == 0 ? w * 0.45f : w, pass == 0 ? lip : dark, mat, bead: pass == 0);
                    }
                }
            }
        }

        private readonly float[] _crack = new float[32], _branch = new float[32];

        /// <summary>A crack's random walk from (u0, v0) to about (u1, v1): its points (u, v pairs) in <paramref name="into"/>, their count.</summary>
        public static int CrackWalk(float u0, float v0, float u1, float v1, int seed, float[] into, int steps = 6, float turns = 1f)
        {
            float du = u1 - u0, dv = v1 - v0, length = (float)Math.Sqrt((du * du) + (dv * dv));
            if (length < 1e-5f)
            {
                into[0] = u0;
                into[1] = v0;
                return 1;
            }

            float way = (float)Math.Atan2(dv, du), heading = way, mean = length / steps;
            float u = u0, v = v0;
            into[0] = u;
            into[1] = v;
            int n = 1;
            for (int i = 0; i < steps && (n * 2) + 1 < into.Length; i++)
            {
                float step = mean * (0.4f + (1.2f * Rand(seed, (uint)(i * 3))));
                float turn = turns * (0.1f + (0.4f * Rand(seed, (uint)((i * 3) + 1)))) * (Rand(seed, (uint)((i * 3) + 2)) < 0.5f ? -1f : 1f);
                heading = way + (0.5f * (heading - way)) + turn;
                if (i == steps - 1)
                {
                    // The last step lands on the end.
                    (u, v) = (u1, v1);
                }
                else
                {
                    u += (float)Math.Cos(heading) * step;
                    v += (float)Math.Sin(heading) * step;
                }

                into[n * 2] = u;
                into[(n * 2) + 1] = v;
                n++;
            }

            return n;
        }

        private static float Rand(int seed, uint i)
        {
            uint x = ((uint)seed * 0x9E3779B1u) + (i * 0x85EBCA77u) + 1u;
            x ^= x >> 16;
            x *= 0x7FEB352Du;
            x ^= x >> 15;
            x *= 0x846CA68Bu;
            x ^= x >> 16;
            return (x & 0xFFFFFF) / 16777216f;
        }

        public void FaceDisc(int face, float u, float v, float radius, Rgba color, VolumeFamily? mat = null, float dome = 0f) =>
            Face(face, Shapes.Circle, Shapes.CircleCount, u, v, radius, 0f, color, mat, dome > 0f ? radius * 0.98f : 0f, dome);

        /// <summary>A strip along a face's top edge hanging down in scallops (moss over a stone's edge): its top on the rounded edge.</summary>
        public void FaceFringe(int face, float hu, float hv, float[] bottom, int count, Rgba color, VolumeFamily? mat = null)
        {
            if (!Visible(face))
            {
                return;
            }

            MeshBegin();
            int start = _pn;
            for (int i = 0; i < count; i++)
            {
                float u = -hu + (2f * hu * i / (count - 1));
                FaceVertex(face, u, hv + _rho, 0f, 0f);
                FaceVertex(face, u, hv - (bottom[i] * 0.45f), 0f, 0.25f);
                FaceVertex(face, u, hv - bottom[i], 0f, -0.6f);
            }

            for (int i = 0; i + 1 < count; i++)
            {
                int a = start + (i * 3), b = a + 3;
                Quad(a, b, b + 1, a + 1, 0, cull: false);
                Quad(a + 1, b + 1, b + 2, a + 2, 0, cull: false);
            }

            Decal(color, M(mat));
        }

        // ================= Roofs =================

        private void RoofNormal(int face, out float nx, out float ny, out float nz)
        {
            RoofLocalNormal(face, out float lx, out float ly, out float lz);
            World(lx, ly, lz, out nx, out ny, out nz);
        }

        private void RoofLocalNormal(int face, out float lx, out float ly, out float lz)
        {
            float hx = _node.Hx, hy = _node.Hy;
            switch (face)
            {
                case 0: lx = 0f; ly = 0f; lz = -1f; break;
                case 1: lx = 0f; ly = 0f; lz = 1f; break;
                case 2: lx = -2f * hy; ly = hx; lz = 0f; break;
                case 3: lx = 2f * hy; ly = hx; lz = 0f; break;
                default: lx = 0f; ly = -1f; lz = 0f; break;
            }

            Unit(ref lx, ref ly, ref lz);
        }

        private void RoofFace(int face, out float lx, out float ly, out float lz, out float au, out float bu, out float cu, out float av, out float bv, out float cv)
        {
            float hx = _node.Hx, hy = _node.Hy, hz = _node.Hz;
            float slope = (float)Math.Sqrt((hx * hx) + (4f * hy * hy));
            switch (face)
            {
                case 0: (lx, ly, lz, au, bu, cu, av, bv, cv) = (0f, -hy / 3f, -hz, 1f, 0f, 0f, 0f, 1f, 0f); return;
                case 1: (lx, ly, lz, au, bu, cu, av, bv, cv) = (0f, -hy / 3f, hz, -1f, 0f, 0f, 0f, 1f, 0f); return;
                case 2: (lx, ly, lz, au, bu, cu, av, bv, cv) = (-hx / 2f, 0f, 0f, 0f, 0f, -1f, hx / slope, 2f * hy / slope, 0f); return;
                case 3: (lx, ly, lz, au, bu, cu, av, bv, cv) = (hx / 2f, 0f, 0f, 0f, 0f, 1f, -hx / slope, 2f * hy / slope, 0f); return;
                default: (lx, ly, lz, au, bu, cu, av, bv, cv) = (0f, -hy, 0f, 1f, 0f, 0f, 0f, 0f, -1f); return;
            }
        }

        private static readonly int[] RoofCorners = { 3, 0, 1, 2, 3, 3, 4, 5, 4, 0, 2, 5, 3, 4, 1, 2, 5, 4, 4, 0, 1, 4, 3 };

        private void RoofBody()
        {
            float hx = _node.Hx, hy = _node.Hy, hz = _node.Hz;
            Span<float> cx = stackalloc float[6] { -hx, hx, 0f, -hx, hx, 0f };
            Span<float> cy = stackalloc float[6] { -hy, -hy, hy, -hy, -hy, hy };
            Span<float> cz = stackalloc float[6] { -hz, -hz, -hz, hz, hz, hz };
            int at = 0;
            for (int f = 0; f < 5; f++)
            {
                int count = RoofCorners[at];
                RoofLocalNormal(f, out float fx, out float fy, out float fz);
                float mx = 0f, my = 0f, mz = 0f;
                for (int i = 0; i < count; i++)
                {
                    int k = RoofCorners[at + 1 + i];
                    mx += cx[k];
                    my += cy[k];
                    mz += cz[k];
                }

                mx /= count;
                my /= count;
                mz /= count;
                int centre = MV(mx, my, mz, fx, fy, fz, mx, -my);
                int ring = _pn;
                for (int i = 0; i < count; i++)
                {
                    int k = RoofCorners[at + 1 + i];
                    float ox = cx[k] - mx, oy = cy[k] - my, oz = cz[k] - mz;
                    float ol = (float)Math.Sqrt((ox * ox) + (oy * oy) + (oz * oz));
                    MV(mx + (ox * 0.86f), my + (oy * 0.86f), mz + (oz * 0.86f), fx + (Pillow * ox / ol), fy + (Pillow * oy / ol), fz + (Pillow * oz / ol), mx + (ox * 0.86f), -(my + (oy * 0.86f)));
                    MV(cx[k], cy[k], cz[k], fx + (0.75f * ox / ol), fy + (0.75f * oy / ol), fz + (0.75f * oz / ol), cx[k], -cy[k]);
                }

                int tile = f == 2 || f == 3 ? 1 : f == 4 ? 2 : 0;
                for (int i = 0; i < count; i++)
                {
                    int j = (i + 1) % count;
                    int ai = ring + (i * 2), aj = ring + (j * 2);
                    Tri(centre, ai, aj, tile);
                    Quad(ai, ai + 1, aj + 1, aj, tile);
                }

                at += count + 1;
            }
        }

        // ================= Cylinders and frustums =================

        private bool IsRound() => VolumeRenderer.IsTurned(_node.Shape);

        private static readonly float[] RingCos = Trig(N + 1, 0.0, true), RingSin = Trig(N + 1, 0.0, false);
        private static readonly float[] MidCos = Trig(N, 0.5, true), MidSin = Trig(N, 0.5, false);

        private static float[] Trig(int count, double offset, bool cosine)
        {
            var values = new float[count];
            for (int k = 0; k < count; k++)
            {
                double a = (k + offset) * 2.0 * Math.PI / N;
                values[k] = (float)(cosine ? Math.Cos(a) : Math.Sin(a));
            }

            return values;
        }

        /// <summary>
        /// The round solid's profile, turned (<see cref="VolumeSkin.Turn"/>: a keg's bulge, a jar's shoulder) inside its collider:
        /// its foot's middle, the rounded edge from the foot's flat to the side (five rows), four rows up the side, the rounded
        /// edge at the top (five rows), its top's middle; each row's radius, height and normal (the caps' flats and the side
        /// pillowed a little, so the side is lighter toward its top).
        /// </summary>
        private void RoundProfile()
        {
            float rt = _node.Hx * _node.Head, rf = _node.Hx * _node.Foot, h = _node.Hy;
            PhysicsProfile? profile = _node.Profile;
            VolumeTurn turn = profile != null ? default : _node.Skin.Turn;
            float e0 = Turned(turn, 0f), e1 = Turned(turn, 1f);
            float rho = Math.Min(0.11f, RoundShare * 2f * Math.Min(h, Math.Min(rf * e0, rt * e1)));
            _rho = rho;
            float lean = (rt - rf) / (2f * h);
            SideNormal(turn, rf, lean, h, 0f, out float fnr, out float fny);
            SideNormal(turn, rf, lean, h, 1f, out float tnr, out float tny);

            if (profile != null)
            {
                RingNormal(profile, 0, 1, out fnr, out fny);
                RingNormal(profile, profile.Count - 2, profile.Count - 1, out tnr, out tny);
            }

            // The foot: the corner (rf, −h) between the cap's normal (0, −1) and the side's; the top's the same way.
            Fillet(rf * e0, -h, 0f, -1f, fnr, fny, CornerRho(rho, -fny), FootFlat, false);
            Fillet(rt * e1, h, 0f, 1f, tnr, tny, CornerRho(rho, tny), TopSide, true);
            _pr[0] = 0f;
            _py[0] = -h;
            _pnr[0] = 0f;
            _pny[0] = -1f;
            _pr[Rows - 1] = 0f;
            _py[Rows - 1] = h;
            _pnr[Rows - 1] = 0f;
            _pny[Rows - 1] = 1f;
            _capFoot = _pr[FootFlat];
            _capTop = _pr[TopFlat];

            // The side between its rounded ends: its turned radius and the normal of its slope.
            float y0 = _py[FootSide], y1 = _py[TopSide];
            for (int row = FootSide + 1; row < TopSide; row++)
            {
                float y = y0 + ((y1 - y0) * (row - FootSide) / (TopSide - FootSide));
                float tt = (y + h) / (2f * h);
                _py[row] = y;
                _pr[row] = (rf + ((rt - rf) * tt)) * Turned(turn, tt);
                SideNormal(turn, rf, lean, h, tt, out _pnr[row], out _pny[row]);
            }

            if (profile != null)
            {
                ProfileSide(profile, y0, y1);
            }

            // The side bends a little toward its ends (its pillow): lighter up top, darker toward its foot.
            for (int row = FootSide; row <= TopSide; row++)
            {
                float bend = -0.09f + (0.18f * (row - FootSide) / (TopSide - FootSide));
                float nr = _pnr[row], ny = _pny[row] + bend, l = (float)Math.Sqrt((nr * nr) + (ny * ny));
                _pnr[row] = nr / l;
                _pny[row] = ny / l;
            }

            float sl = (float)Math.Sqrt(1f + (lean * lean));
            float snr = 1f / sl, sny = -lean / sl;
            for (int k = 0; k < N; k++)
            {
                float lx = MidCos[k], ly = sny / snr, lz = MidSin[k];
                Unit(ref lx, ref ly, ref lz);
                World(lx, ly, lz, out float nx, out float ny, out float nz);
                _facetSeen[k] = SlingshotPhysicsVolume.Facing(nx, ny, nz);
            }

            World(0f, 1f, 0f, out float tx, out float ty, out float tz);
            _faceSeen[3] = SlingshotPhysicsVolume.Facing(tx, ty, tz);
            _faceSeen[2] = SlingshotPhysicsVolume.Facing(-tx, -ty, -tz);
        }

        /// <summary>
        /// A half outline's side between its rounded ends: a row on each of its inner rings (the solid's own corners, their normals
        /// between their two slopes, so it shades as one smooth curve), the rows left over halving the widest gaps.
        /// </summary>
        private void ProfileSide(PhysicsProfile profile, float y0, float y1)
        {
            float h = _node.Hy;
            int row = FootSide + 1;
            for (int i = 1; i + 1 < profile.Count && row < TopSide; i++)
            {
                float y = h * profile.Y(i);
                if (y > y0 + 1e-3f && y < y1 - 1e-3f)
                {
                    _py[row++] = y;
                }
            }

            for (; row < TopSide; row++)
            {
                int widest = FootSide;
                float gap = -1f;
                for (int k = FootSide; k < row; k++)
                {
                    float to = k + 1 < row ? _py[k + 1] : y1;
                    if (to - _py[k] > gap)
                    {
                        gap = to - _py[k];
                        widest = k;
                    }
                }

                for (int k = row; k > widest + 1; k--)
                {
                    _py[k] = _py[k - 1];
                }

                _py[widest + 1] = _py[widest] + (gap / 2f);
            }

            for (row = FootSide + 1; row < TopSide; row++)
            {
                float y = _py[row], near = 0.08f;
                _pr[row] = Radius(y);
                float a = _node.Hx * profile.At((y / h) - near), b = _node.Hx * profile.At((y / h) + near);
                float up = (Math.Min(1f, (y / h) + near) - Math.Max(-1f, (y / h) - near)) * h, l = (float)Math.Sqrt((up * up) + ((b - a) * (b - a)));
                _pnr[row] = up / l;
                _pny[row] = (a - b) / l;
            }
        }

        /// <summary>The outward normal (radial, up) of a half outline between two of its rings.</summary>
        private void RingNormal(PhysicsProfile profile, int from, int to, out float nr, out float ny)
        {
            float dr = _node.Hx * (profile.Radius(to) - profile.Radius(from)), dy = _node.Hy * (profile.Y(to) - profile.Y(from));
            float l = (float)Math.Sqrt((dr * dr) + (dy * dy));
            nr = dy / l;
            ny = -dr / l;
        }

        /// <summary>
        /// A turned side's radius as a share of the straight one at the height share <paramref name="t"/> (0 the foot, 1 the top),
        /// never above 1 (inside the collider): a keg's bulge (0.86 at its ends), a jar's shoulder (rounding in to 0.88 at the top).
        /// </summary>
        public static float Turned(VolumeTurn turn, float t)
        {
            switch (turn)
            {
                case VolumeTurn.Bulge:
                    return 0.86f + (0.14f * (float)Math.Sin(Math.PI * Math.Max(0f, Math.Min(1f, t))));
                case VolumeTurn.Shoulder:
                {
                    float k = Math.Max(0f, Math.Min(1f, (t - 0.8f) / 0.2f));
                    return 1f - (0.12f * k * k);
                }

                default:
                    return 1f;
            }
        }

        /// <summary>The turned side's outward normal (radial, up) at the height share <paramref name="t"/>, from its slope.</summary>
        private static void SideNormal(VolumeTurn turn, float rf, float lean, float h, float t, out float nr, out float ny)
        {
            const float E = 0.01f;
            float baseR = rf + (lean * 2f * h * t);
            float slope = (lean * Turned(turn, t)) + (baseR * (Turned(turn, Math.Min(1f, t + E)) - Turned(turn, Math.Max(0f, t - E))) / ((Math.Min(1f, t + E) - Math.Max(0f, t - E)) * 2f * h));
            float l = (float)Math.Sqrt(1f + (slope * slope));
            nr = 1f / l;
            ny = -slope / l;
        }

        /// <summary>
        /// The rounded edge's radius at a cap's corner, from the cosine between the cap's normal and the side's: on a corner
        /// sharper than a right angle (a plate's rim) a round of ρ draws the solid in by ρ·(tan(angle/2) − 1), so there it is
        /// smaller, and the thing stays as wide as its collider but for <see cref="MostDrawnIn"/>.
        /// </summary>
        private static float CornerRho(float rho, float cos)
        {
            if (cos >= 0f)
            {
                return rho;
            }

            float past = (float)Math.Sqrt((1f - cos) / Math.Max(1e-4f, 1f + cos)) - 1f;
            return Math.Min(rho, MostDrawnIn / Math.Max(1e-4f, past));
        }

        /// <summary>The most a sharp rim's rounding may draw a turned solid in (cells).</summary>
        private const float MostDrawnIn = 0.012f;

        /// <summary>A rounded edge of radius ρ between a cap (normal (0, ±1)) and the side, five rows from the cap's flat to the side (or back).</summary>
        private void Fillet(float r, float y, float n0r, float n0y, float n1r, float n1y, float rho, int row, bool reverse)
        {
            float dot = (n0r * n1r) + (n0y * n1y);
            float or = r - (rho * (n0r + n1r) / (1f + dot)), oy = y - (rho * (n0y + n1y) / (1f + dot));
            float a0 = (float)Math.Atan2(n0y, n0r), a1 = (float)Math.Atan2(n1y, n1r);
            float sweep = a1 - a0;
            if (sweep > Math.PI)
            {
                sweep -= TwoPi;
            }
            else if (sweep < -Math.PI)
            {
                sweep += TwoPi;
            }

            for (int i = 0; i < 5; i++)
            {
                float t = i / 4f;
                float a = a0 + (sweep * t);
                float nr = (float)Math.Cos(a), ny = (float)Math.Sin(a);
                int at = reverse ? row + 4 - i : row + i;
                _pr[at] = or + (rho * nr);
                _py[at] = oy + (rho * ny);

                // The cap's flat bends a little outward toward its rim (its pillow), fading over the rounded edge.
                float pillow = Pillow * (1f - t);
                float pnr = nr + (pillow * Math.Abs(n0y)), pny = ny;
                float l = (float)Math.Sqrt((pnr * pnr) + (pny * pny));
                _pnr[at] = pnr / l;
                _pny[at] = pny / l;
            }
        }

        private void RoundBody()
        {
            int start = _pn;
            for (int row = 0; row < Rows; row++)
            {
                float r = _pr[row], y = _py[row];
                for (int k = 0; k <= N; k++)
                {
                    float c = RingCos[k], s = RingSin[k];
                    bool cap = row <= 2 || row >= TopFlat - 1;
                    float ss = cap ? r * c : k * TwoPi / N * Math.Max(0.05f, (_node.Hx + (_node.Hx * _node.Foot)) / 2f);
                    float tt = cap ? (row <= 2 ? r * s : -r * s) : -y;
                    MV(r * c, y, r * s, _pnr[row] * c, _pny[row], _pnr[row] * s, ss, tt);
                }
            }

            for (int row = 0; row + 1 < Rows; row++)
            {
                // The rounded edges' outer halves take the side's colour, the inner halves the caps'.
                int tile = row < 3 ? 2 : row >= TopSide + 2 ? 1 : 0;
                for (int k = 0; k < N; k++)
                {
                    int a = start + (row * (N + 1)) + k, b = a + 1, c = a + (N + 1) + 1, d = a + (N + 1);
                    Quad(a, b, c, d, tile);
                }
            }
        }

        /// <summary>The side's point (its frame) and normal at an angle round the axis and a height (over the rounded edges too).</summary>
        private void SideAt(float angle, float y, out float x, out float yy, out float z, out float nx, out float ny, out float nz)
        {
            float cs = (float)Math.Cos(angle), sn = (float)Math.Sin(angle);
            y = Math.Max(_py[FootFlat], Math.Min(_py[TopFlat], y));
            int row = 1;
            while (row < TopFlat && _py[row + 1] < y)
            {
                row++;
            }

            float span = _py[row + 1] - _py[row], t = span > 1e-6f ? (y - _py[row]) / span : 0f;
            t = Math.Max(0f, Math.Min(1f, t));
            float r = _pr[row] + ((_pr[row + 1] - _pr[row]) * t);
            float nr = _pnr[row] + ((_pnr[row + 1] - _pnr[row]) * t), nyy = _pny[row] + ((_pny[row + 1] - _pny[row]) * t);
            x = r * cs;
            yy = y;
            z = r * sn;
            nx = nr * cs;
            ny = nyy;
            nz = nr * sn;
        }

        /// <summary>A cap's point (its frame) and normal at (x, z) of the cap's plane (onto the rounded edge past the flat).</summary>
        private void CapAt(bool top, float x, float z, out float px, out float py, out float pz, out float nx, out float ny, out float nz)
        {
            float d = (float)Math.Sqrt((x * x) + (z * z)), flat = top ? _capTop : _capFoot;
            float cs = d > 1e-6f ? x / d : 1f, sn = d > 1e-6f ? z / d : 0f;
            if (d <= flat)
            {
                float t = flat > 1e-5f ? d / flat : 0f;
                int edge = top ? TopFlat : FootFlat;
                float nr = _pnr[edge] * t;
                float ny0 = top ? 1f : -1f;
                (px, py, pz) = (x, top ? _node.Hy : -_node.Hy, z);
                (nx, ny, nz) = (nr * cs, ny0, nr * sn);
                return;
            }

            // Out over the rounded edge: rows 1–3 (foot) or 10–8 (top) by radius.
            int r0 = top ? TopFlat : FootFlat, step = top ? -1 : 1;
            int row = r0;
            for (int i = 0; i < 4 && _pr[row + step] < d; i++)
            {
                row += step;
            }

            int next = row + step;
            float span = _pr[next] - _pr[row], t2 = span > 1e-6f ? Math.Max(0f, Math.Min(1f, (d - _pr[row]) / span)) : 0f;
            float r = _pr[row] + ((_pr[next] - _pr[row]) * t2), y = _py[row] + ((_py[next] - _py[row]) * t2);
            float nrr = _pnr[row] + ((_pnr[next] - _pnr[row]) * t2), nyy = _pny[row] + ((_pny[next] - _pny[row]) * t2);
            (px, py, pz) = (r * cs, y, r * sn);
            (nx, ny, nz) = (nrr * cs, nyy, nrr * sn);
        }

        private int SideVertex(float angle, float y, float tilt = 0f, float s = 0f, float t = 0f)
        {
            SideAt(angle, y, out float x, out float yy, out float z, out float nx, out float ny, out float nz);
            return MV(x, yy, z, nx, ny + tilt, nz, s, t);
        }

        private int CapVertex(bool top, float x, float z, float tx = 0f, float tz = 0f, float s = 0f, float t = 0f)
        {
            CapAt(top, x, z, out float px, out float py, out float pz, out float nx, out float ny, out float nz);
            return MV(px, py, pz, nx + tx, ny, nz + tz, s, t);
        }

        /// <summary>Whether the side faces the viewer at an angle.</summary>
        private bool SideFacing(float angle)
        {
            float lean = _node.Shape == PhysicsPartShape.Frustum ? (_node.Hx - (_node.Hx * _node.Foot)) / (2f * _node.Hy) : 0f;
            float lx = (float)Math.Cos(angle), ly = -lean, lz = (float)Math.Sin(angle);
            Unit(ref lx, ref ly, ref lz);
            World(lx, ly, lz, out float nx, out float ny, out float nz);
            return SlingshotPhysicsVolume.Facing(nx, ny, nz);
        }

        private static float Wrap(float angle)
        {
            angle %= TwoPi;
            return angle < 0f ? angle + TwoPi : angle;
        }

        /// <summary>
        /// A band round the side from y0 to y1 and the angle <paramref name="from"/> to <paramref name="to"/>: per facet that faces
        /// the viewer a strip on the true surface; <paramref name="raise"/> cells in from its edges its normals bend up and down
        /// (a hoop, a rim's bead), with a negative raise inward (a groove).
        /// </summary>
        public void Band(float y0, float y1, float from, float to, Rgba color, VolumeFamily? mat = null, float raise = 0f, float tilt = 0.7f)
        {
            if (!IsRound())
            {
                return;
            }

            float length = Math.Max(0f, Math.Min(TwoPi, to - from));
            if (length <= 0f || y1 <= y0)
            {
                return;
            }

            MeshBegin();
            float start = Wrap(from), step = TwoPi / N;
            float r = Math.Abs(raise), t = (float)Math.Tan(tilt) * Math.Sign(raise);
            int rows = raise != 0f ? 4 : 2;
            Span<float> ys = stackalloc float[4];
            Span<float> ts = stackalloc float[4];
            if (raise != 0f)
            {
                float inset = Math.Min(r, (y1 - y0) * 0.45f);
                ys[0] = y0; ys[1] = y0 + inset; ys[2] = y1 - inset; ys[3] = y1;
                ts[0] = -t; ts[1] = 0f; ts[2] = 0f; ts[3] = t;
            }
            else
            {
                ys[0] = y0; ys[1] = y1;
            }

            // Neighbouring facets share their column (so the strip's only outer edges are its own).
            float lastEnd = float.NaN;
            int lastCol = -1;
            for (int kk = 0; kk < N; kk++)
            {
                // From the first hidden facet round, so the visible arc runs in one go.
                int firstHidden = 0;
                for (int q = 0; q < N; q++)
                {
                    if (!_facetSeen[q])
                    {
                        firstHidden = q;
                        break;
                    }
                }

                int k = (firstHidden + 1 + kk) % N;
                if (!_facetSeen[k])
                {
                    lastCol = -1;
                    continue;
                }

                float a0 = k * step;
                for (int piece = 0; piece < 2; piece++)
                {
                    float lo = a0 + (piece * TwoPi), hi = lo + step;
                    float s = Math.Max(lo, start), e = Math.Min(hi, start + length);
                    if (e - s <= 1e-5f)
                    {
                        continue;
                    }

                    float sa = Wrap(s - (piece * TwoPi)), ea = e - (piece * TwoPi);
                    int col0;
                    if (lastCol >= 0 && Math.Abs(Wrap(sa - lastEnd + 1e-6f) - 1e-6f) < 1e-4f)
                    {
                        col0 = lastCol;
                    }
                    else
                    {
                        col0 = _pn;
                        for (int i = 0; i < rows; i++)
                        {
                            SideVertex(sa, ys[i], ts[i]);
                        }
                    }

                    int col1 = _pn;
                    for (int i = 0; i < rows; i++)
                    {
                        SideVertex(ea, ys[i], ts[i]);
                    }

                    for (int i = 0; i + 1 < rows; i++)
                    {
                        Quad(col0 + i, col0 + i + 1, col1 + i + 1, col1 + i, 0, cull: false);
                    }

                    lastCol = col1;
                    lastEnd = Wrap(ea);
                }
            }

            Decal(color, M(mat));
        }

        public void Band(float y0, float y1, Rgba color, VolumeFamily? mat = null, float raise = 0f) => Band(y0, y1, 0f, TwoPi, color, mat, raise);

        /// <summary>A shape on the side: its points (along the surface, up) turned, scaled and put round the angle and height given.</summary>
        public void Sticker(float angle, float y, float[] shape, int count, float scale, float turn, Rgba color, VolumeFamily? mat = null, float raise = 0f, float tilt = 0.6f)
        {
            if (!IsRound() || !SideFacing(angle))
            {
                return;
            }

            MeshBegin();
            float cos = (float)Math.Cos(turn), sin = (float)Math.Sin(turn);
            float r = Math.Max(1e-3f, Radius(y));
            int centre = SideVertex(angle, y);
            int ring = _pn;
            float tt = (float)Math.Tan(tilt);
            for (int i = 0; i < count; i++)
            {
                float a = shape[i * 2], b = shape[(i * 2) + 1];
                float along = ((a * cos) - (b * sin)) * scale, up = ((a * sin) + (b * cos)) * scale;
                float d = (float)Math.Sqrt((along * along) + (up * up));
                if (raise > 0f)
                {
                    float k = d > 1e-5f ? Math.Max(0f, d - raise) / d : 0f;
                    SideVertex(angle + (along * k / r), y + (up * k));
                }

                SideAt(angle + (along / r), y + up, out float x, out float yy, out float z, out float nx, out float ny, out float nz);
                if (raise > 0f && d > 1e-5f)
                {
                    // Bend outward: along the surface's tangent round the axis and up.
                    float ta = -(float)Math.Sin(angle + (along / r)), tb = (float)Math.Cos(angle + (along / r));
                    nx += ta * (along / d) * tt;
                    nz += tb * (along / d) * tt;
                    ny += (up / d) * tt;
                }

                MV(x, yy, z, nx, ny, nz);
            }

            int stride = raise > 0f ? 2 : 1;
            for (int i = 0; i < count; i++)
            {
                int j = (i + 1) % count;
                int ai = ring + (i * stride), aj = ring + (j * stride);
                Tri(centre, ai, aj, 0, cull: false);
                if (raise > 0f)
                {
                    Quad(ai, ai + 1, aj + 1, aj, 0, cull: false);
                }
            }

            Decal(color, M(mat));
        }

        /// <summary>A groove on the side from (angle0, y0) to (angle1, y1) (a stave's joint, a crack), where it faces the viewer.</summary>
        public void SideLine(float angle0, float y0, float angle1, float y1, float width, Rgba color, VolumeFamily? mat = null, bool bead = false)
        {
            if (!IsRound())
            {
                return;
            }

            const int steps = 6;
            MeshBegin();
            float r = Math.Max(1e-3f, Radius((y0 + y1) / 2f));
            float da = (angle1 - angle0) * r, dy = y1 - y0, d = (float)Math.Sqrt((da * da) + (dy * dy));
            if (d < 1e-5f)
            {
                return;
            }

            float pa = -dy / d, py = da / d, half = width / 2f, t = bead ? 0.9f : -1.1f;
            int prev = -1;
            for (int i = 0; i <= steps; i++)
            {
                float f = i / (float)steps, angle = angle0 + ((angle1 - angle0) * f), y = y0 + (dy * f);
                if (!SideFacing(angle))
                {
                    prev = -1;
                    continue;
                }

                int at = _pn;
                for (int k = -1; k <= 1; k++)
                {
                    float a = angle + (pa * half * k / r), yy = y + (py * half * k);
                    SideAt(a, yy, out float x, out float y2, out float z, out float nx, out float ny, out float nz);
                    float ta = -(float)Math.Sin(a), tb = (float)Math.Cos(a);
                    MV(x, y2, z, nx + (ta * pa * t * k), ny + (py * t * k), nz + (tb * pa * t * k));
                }

                if (prev >= 0)
                {
                    Quad(prev, at, at + 1, prev + 1, 0, cull: false);
                    Quad(prev + 1, at + 1, at + 2, prev + 2, 0, cull: false);
                }

                prev = at;
            }

            Decal(color, M(mat));
        }

        /// <summary>A shape on a cap: its points (x, z of the frame) turned, scaled and put at (x, z).</summary>
        public void Cap(bool top, float[] shape, int count, float x, float z, float scale, float turn, Rgba color, VolumeFamily? mat = null, float raise = 0f, float tilt = 0.6f)
        {
            int face = top ? 3 : 2;
            if (!Visible(face) || count < 3)
            {
                return;
            }

            MeshBegin();
            float cos = (float)Math.Cos(turn), sin = (float)Math.Sin(turn), tt = (float)Math.Tan(tilt);

            // The fan's middle is the shape's own (a shape need not be centred on its origin).
            float ma = 0f, mb = 0f;
            for (int i = 0; i < count; i++)
            {
                ma += ((shape[i * 2] * cos) - (shape[(i * 2) + 1] * sin)) * scale;
                mb += ((shape[i * 2] * sin) + (shape[(i * 2) + 1] * cos)) * scale;
            }

            ma /= count;
            mb /= count;
            x += ma;
            z += mb;
            int centre = CapVertex(top, x, z);
            int ring = _pn;
            for (int i = 0; i < count; i++)
            {
                float a = (((shape[i * 2] * cos) - (shape[(i * 2) + 1] * sin)) * scale) - ma, b = (((shape[i * 2] * sin) + (shape[(i * 2) + 1] * cos)) * scale) - mb;
                float d = (float)Math.Sqrt((a * a) + (b * b));
                if (raise > 0f)
                {
                    float k = d > 1e-5f ? Math.Max(0f, d - raise) / d : 0f;
                    CapVertex(top, x + (a * k), z + (b * k));
                }

                float oa = d > 1e-5f ? a / d : 0f, ob = d > 1e-5f ? b / d : 0f;
                CapVertex(top, x + a, z + b, raise > 0f ? oa * tt : 0f, raise > 0f ? ob * tt : 0f);
            }

            int stride = raise > 0f ? 2 : 1;
            for (int i = 0; i < count; i++)
            {
                int j = (i + 1) % count;
                int ai = ring + (i * stride), aj = ring + (j * stride);
                Tri(centre, ai, aj, 0, cull: false);
                if (raise > 0f)
                {
                    Quad(ai, ai + 1, aj + 1, aj, 0, cull: false);
                }
            }

            Decal(color, M(mat), VolumeRole.Decal, face);
        }

        public void CapDisc(bool top, float x, float z, float radius, Rgba color, VolumeFamily? mat = null, float raise = 0f, float tilt = 0.6f) =>
            Cap(top, Shapes.Circle32, 32, x, z, radius, 0f, color, mat, raise, tilt);

        /// <summary>A ring on a cap round its middle: a bead (raise &gt; 0) or a groove (raise &lt; 0), <paramref name="width"/> wide.</summary>
        public void CapRing(bool top, float radius, float width, Rgba color, VolumeFamily? mat = null, float raise = -1f)
        {
            int face = top ? 3 : 2;
            if (!Visible(face))
            {
                return;
            }

            MeshBegin();
            float t = raise >= 0f ? 0.9f : -1.0f;
            int start = _pn;
            for (int i = 0; i <= 32; i++)
            {
                float c = Shapes.Circle32[(i % 32) * 2], s = Shapes.Circle32[((i % 32) * 2) + 1];
                for (int k = -1; k <= 1; k++)
                {
                    float r = radius + (k * width / 2f);
                    CapVertex(top, c * r, s * r, c * t * k, s * t * k);
                }
            }

            for (int i = 0; i < 32; i++)
            {
                int a = start + (i * 3), b = a + 3;
                Quad(a, b, b + 1, a + 1, 0, cull: false);
                Quad(a + 1, b + 1, b + 2, a + 2, 0, cull: false);
            }

            Decal(color, M(mat), VolumeRole.Decal, face);
        }

        // ---- The pictures on a round part ----

        internal static float WrapU(int k) => (((k - (N / 4)) % N) + N) % N / (float)N;

        internal static void FacetWrap(int k, out float from, out float to)
        {
            from = WrapU(k);
            to = WrapU(k + 1);
            if (to <= from)
            {
                to = 1f;
            }
        }

        internal void SideWindow(out float u0, out float u1, out float t0, out float t1)
        {
            VolumePictures pictures = _node.Pictures;
            t0 = Math.Max(0f, Math.Min(1f, pictures.SideTop));
            t1 = Math.Max(t0 + 1e-3f, Math.Min(1f, pictures.SideBottom));
            if (pictures.SideAspect <= 0f)
            {
                u0 = 0f;
                u1 = 1f;
                return;
            }

            float height = 2f * _node.Hy, middle = _node.Hy - ((t0 + t1) / 2f * height);
            float across = Math.Min(1f, (t1 - t0) * height * pictures.SideAspect / (TwoPi * Math.Max(1e-3f, Radius(middle))));
            u0 = 0.5f - (across / 2f);
            u1 = 0.5f + (across / 2f);
        }

        /// <summary>
        /// The owner's pictures on a round part, each lit by a light laid over it in its surface's normals (compressed, so a
        /// label keeps its brightness as it turns; its gloss at a share): the side's label banner in its window round the front,
        /// a cap's disc over its flat and rounded edge.
        /// </summary>
        private void RoundPictures()
        {
            VolumePictures pictures = _node.Pictures;
            Rgba deep = SlingshotPhysicsMatcaps.Deepen(_node.Skin.Side, 0.35f, 0.2f);
            if (pictures.Side >= 0)
            {
                SideWindow(out float w0, out float w1, out float t0, out float t1);
                MeshBegin();
                const int rows = 3;
                for (int k = 0; k < N; k++)
                {
                    if (!_facetSeen[k])
                    {
                        continue;
                    }

                    FacetWrap(k, out float a, out float b);
                    float lo = Math.Max(a, w0), hi = Math.Min(b, w1);
                    if (hi - lo <= 1e-5f)
                    {
                        continue;
                    }

                    // WrapU is 0.5 at the front (angle −π/2) rising to the right: angle = (wrap − 0.5)·2π − π/2 ... measured from k.
                    float angLo = (k + ((lo - a) / (b - a))) * TwoPi / N, angHi = (k + ((hi - a) / (b - a))) * TwoPi / N;
                    float x0 = (lo - w0) / (w1 - w0), x1 = (hi - w0) / (w1 - w0);
                    int col = _pn;
                    for (int c = 0; c < 2; c++)
                    {
                        for (int i = 0; i <= rows; i++)
                        {
                            float tt = t0 + ((t1 - t0) * i / rows);
                            float y = _node.Hy - (tt * 2f * _node.Hy);
                            SideVertex(c == 0 ? angLo : angHi, y, 0f, c == 0 ? x0 : x1, i / (float)rows);
                        }
                    }

                    for (int i = 0; i < rows; i++)
                    {
                        Quad(col + i, col + rows + 1 + i, col + rows + 2 + i, col + i + 1, 0, cull: false);
                    }
                }

                EmitPicture(SlingshotPhysicsMatcaps.Picture(pictures.Side), _node.Skin.Side, VolumeRole.Face, -1);
                Emit(VolumeRole.Shading, -1, SlingshotPhysicsMatcaps.Overlay(_node.Skin.Family, deep, LabelLight, 0.5f, true), 1, Rgba.White);
                MeshBegin();
            }

            for (int c = 0; c < 2; c++)
            {
                bool top = c == 1;
                int picture = top ? pictures.Top : pictures.Foot;
                if (picture < 0 || !_faceSeen[top ? 3 : 2])
                {
                    continue;
                }

                MeshBegin();
                float share = pictures.CapShare, rt = _node.Hx * (top ? _node.Head : _node.Foot);
                int centre = CapPicVertex(top, 0f, 0f, rt, share);
                int start = _pn;
                const int rings = 3;
                for (int k = 0; k <= N; k++)
                {
                    for (int ring = 1; ring <= rings; ring++)
                    {
                        float rr = rt * ring / rings;
                        CapPicVertex(top, RingCos[k] * rr, RingSin[k] * rr, rt, share);
                    }
                }

                for (int k = 0; k < N; k++)
                {
                    int a = start + (k * rings), b = a + rings;
                    Tri(centre, a, b, 0, cull: false);
                    for (int ring = 0; ring + 1 < rings; ring++)
                    {
                        Quad(a + ring, a + ring + 1, b + ring + 1, b + ring, 0, cull: false);
                    }
                }

                EmitPicture(SlingshotPhysicsMatcaps.Picture(picture), top ? _node.Skin.Top : _node.Skin.Foot, VolumeRole.Cap, top ? 3 : 2);
                Emit(VolumeRole.Shading, top ? 3 : 2, SlingshotPhysicsMatcaps.Overlay(_node.Skin.Family, SlingshotPhysicsMatcaps.Deepen(top ? _node.Skin.Top : _node.Skin.Foot, 0.3f, 0.2f), LidLight, 0.35f, false), 1, Rgba.White);
                MeshBegin();
            }
        }

        /// <summary>How much of the light's variation the owner's pictures take: a label 0.35, a lid 0.55 (they keep their colours as the jar turns).</summary>
        public const float LabelLight = 0.35f, LidLight = 0.55f;

        private int CapPicVertex(bool top, float x, float z, float rt, float share)
        {
            float s = 0.5f + (0.5f * x / rt * share);
            float t = top ? 0.5f - (0.5f * z / rt * share) : 0.5f + (0.5f * z / rt * share);
            return CapVertex(top, x, z, 0f, 0f, s, t);
        }

        // ================= Spheres =================

        private void SphereBody()
        {
            (float cu, float cv) = Centre();
            float r = _node.Hx;
            const int rim = 40;
            if (BaseUnder)
            {
                Command(VolumeOp.Disc, VolumeRole.Base, -1, _list.Point(cu, cv), 1, 0f, r, BaseColor());
            }

            // An exact disc: its texels are the disc's own coordinates, so the light is exact at every pixel.
            int texture = SlingshotPhysicsMatcaps.Matcap(_node.Skin.Family, _node.Skin.Side);
            const float D = SlingshotPhysicsMatcaps.Disc;
            int first = _list.Point(cu, cv, 0.5f, 0.5f);
            for (int k = 0; k < rim; k++)
            {
                _list.Point(cu + (r * RimCos[k]), cv + (r * RimSin[k]), 0.5f + (D * RimCos[k]), 0.5f - (D * RimSin[k]));
            }

            int indexFirst = _list.IndexTotal;
            for (int k = 0; k < rim; k++)
            {
                _list.Index(0);
                _list.Index(1 + k);
                _list.Index(1 + ((k + 1) % rim));
            }

            Command(VolumeOp.Mesh, VolumeRole.Face, -1, first, rim + 1, 0f, 0f, Rgba.White, texture, indexFirst, rim * 3);
            if (_node.Skin.Detail != null)
            {
                MeshBegin();
                SpherePatch(0f, 1f, 0f, 1f, -1f, 0f, 8, 18, detail: true);
                EmitDetail(SlingshotPhysicsMatcaps.Detail(_node.Skin.Detail, _node.Skin.Side), Rgba.White);
                MeshBegin();
            }
        }

        private static readonly float[] RimCos = Circle40(true), RimSin = Circle40(false);

        private static float[] Circle40(bool cosine)
        {
            var values = new float[40];
            for (int k = 0; k < 40; k++)
            {
                double a = k * 2.0 * Math.PI / 40;
                values[k] = (float)(cosine ? Math.Cos(a) : Math.Sin(a));
            }

            return values;
        }

        /// <summary>A vertex on the ball in a direction of its frame; facing away it is pushed to the silhouette (its normal there).</summary>
        private int SphereVertex(float dx, float dy, float dz, float tilt0 = 0f, float tx = 0f, float ty = 0f, float tz = 0f, float s = 0f, float t = 0f)
        {
            Unit(ref dx, ref dy, ref dz);
            World(dx, dy, dz, out float wx, out float wy, out float wz);
            float along = (wy * -Sin) + (wz * Cos);
            if (along >= 0f)
            {
                wy -= along * -Sin;
                wz -= along * Cos;
                Unit(ref wx, ref wy, ref wz);
            }

            float r = _node.Hx;
            float x = _node.Cx + (wx * r), y = _node.Cy + (wy * r), z = _node.Cz + (wz * r);
            World(tx, ty, tz, out float ax, out float ay, out float az);
            float nx = wx + ax, ny = wy + ay, nz = wz + az;
            Unit(ref nx, ref ny, ref nz);
            Room();
            int i = _pn++;
            _wx[i] = float.NaN;
            _pu[i] = x;
            _pv[i] = (y * Cos) + (z * Sin);
            _nx[i] = nx;
            _ny[i] = (ny * Cos) + (nz * Sin);
            _nz[i] = along >= 0f ? 0f : (ny * Sin) - (nz * Cos);
            _ss[i] = s;
            _st[i] = t;
            _al[i] = 1f;
            return i;
        }

        /// <summary>
        /// A patch of the ball round an axis between two latitudes (cosines from <paramref name="cos0"/> down to
        /// <paramref name="cos1"/>; 1 the pole), as rings and slices; triangles all of whose corners face away are left out.
        /// With <paramref name="raise"/> its edges' normals bend away from its middle (a strand, a seam's bead).
        /// </summary>
        private void SpherePatch(float ax, float ay, float az, float cos0, float cos1, float raise, int rings, int slices, bool detail = false)
        {
            Unit(ref ax, ref ay, ref az);
            Tangents(ax, ay, az, out float ex, out float ey, out float ez, out float fx, out float fy, out float fz);
            float lat0 = (float)Math.Acos(Math.Max(-1f, Math.Min(1f, cos0))), lat1 = (float)Math.Acos(Math.Max(-1f, Math.Min(1f, cos1)));
            int start = _pn;
            float r = _node.Hx;
            for (int i = 0; i <= rings; i++)
            {
                float lat = lat0 + ((lat1 - lat0) * i / rings);
                float cl = (float)Math.Cos(lat), sl = (float)Math.Sin(lat);
                float edge = raise != 0f ? (i == 0 ? -1f : i == rings ? 1f : 0f) : 0f;
                for (int j = 0; j <= slices; j++)
                {
                    double phi = j * 2.0 * Math.PI / slices;
                    float c = (float)Math.Cos(phi), s = (float)Math.Sin(phi);
                    float dx = (cl * ax) + (sl * ((c * ex) + (s * fx))), dy = (cl * ay) + (sl * ((c * ey) + (s * fy))), dz = (cl * az) + (sl * ((c * ez) + (s * fz)));
                    // The tilt toward the band's edge: along the meridian (−axis component change).
                    float mx = (-sl * ax) + (cl * ((c * ex) + (s * fx))), my = (-sl * ay) + (cl * ((c * ey) + (s * fy))), mz = (-sl * az) + (cl * ((c * ez) + (s * fz)));
                    float k = edge * raise;
                    SphereVertex(dx, dy, dz, 0f, mx * k, my * k, mz * k, detail ? (float)phi * r : 0f, detail ? lat * r : 0f);
                }
            }

            for (int i = 0; i < rings; i++)
            {
                for (int j = 0; j < slices; j++)
                {
                    int a = start + (i * (slices + 1)) + j, b = a + 1, c = a + slices + 2, d = a + slices + 1;
                    SphereTri(a, b, c);
                    SphereTri(a, c, d);
                }
            }
        }

        private void SphereTri(int a, int b, int c)
        {
            if (_nz[a] <= 0f && _nz[b] <= 0f && _nz[c] <= 0f)
            {
                return;
            }

            Tri(a, b, c, 0, cull: false);
        }

        /// <summary>The part of the ball within an angle of a direction of its frame (a cap).</summary>
        public void SphereCap(float ax, float ay, float az, float cosLimit, Rgba color, VolumeFamily? mat = null)
        {
            if (_node.Shape != PhysicsPartShape.Sphere)
            {
                return;
            }

            MeshBegin();
            SpherePatch(ax, ay, az, 1f, cosLimit, 0f, 7, 32);
            Decal(color, M(mat));
            LimbSeal(ax, ay, az, cosLimit, 1f, color, M(mat));
        }

        /// <summary>The silhouette's arcs that lie in a region of the ball (between two latitudes round an axis), sealed in its own edge hue.</summary>
        private void LimbSeal(float ax, float ay, float az, float cos1, float cos0, Rgba color, VolumeFamily mat)
        {
            Unit(ref ax, ref ay, ref az);
            (float cu, float cv) = Centre();
            float r = _node.Hx;
            VolumeFamilyLight fam = VolumeFamilyLight.Of(mat);
            Rgba edge = SlingshotPhysicsMatcaps.Deepen(color.WithAlpha(1f), fam.EdgeMul, 0.10f).WithAlpha(fam.EdgeAlpha * color.A / 255f);
            const int steps = 72;
            int first = -1, count = 0, start = -1;
            for (int i = 0; i < steps && start < 0; i++)
            {
                start = InBand(i * 2f * (float)Math.PI / steps, ax, ay, az, cos1, cos0) ? -1 : i;
            }

            if (start < 0)
            {
                return; // the whole silhouette lies in it: the edge is already its own
            }

            for (int i = 0; i <= steps; i++)
            {
                int k = (start + i) % steps;
                float a = k * 2f * (float)Math.PI / steps;
                bool inside = i < steps && InBand(a, ax, ay, az, cos1, cos0);
                if (inside)
                {
                    int index = _list.Point(cu + (r * (float)Math.Cos(a)), cv + (r * (float)Math.Sin(a)));
                    first = count == 0 ? index : first;
                    count++;
                    continue;
                }

                if (count > 1)
                {
                    Seal(first, count, edge);
                }

                count = 0;
            }
        }

        private bool InBand(float angle, float ax, float ay, float az, float cos1, float cos0)
        {
            float c = (float)Math.Cos(angle), s = (float)Math.Sin(angle);
            float wx = c, wy = s * Cos, wz = s * Sin;
            float lx = (wx * _node.Ax) + (wy * _node.Ay) + (wz * _node.Az);
            float ly = (wx * _node.Bx) + (wy * _node.By) + (wz * _node.Bz);
            float lz = (wx * _node.Wx) + (wy * _node.Wy) + (wz * _node.Wz);
            float d = (lx * ax) + (ly * ay) + (lz * az);
            return d >= cos1 && d <= cos0;
        }

        /// <summary>A band of the ball between two latitudes round an axis; raised, its edges bend outward.</summary>
        public void SphereBand(float ax, float ay, float az, float cos0, float cos1, Rgba color, VolumeFamily? mat = null, float raise = 0f)
        {
            if (_node.Shape != PhysicsPartShape.Sphere)
            {
                return;
            }

            MeshBegin();
            SpherePatch(ax, ay, az, cos0, cos1, raise, 2, 40);
            Decal(color, M(mat));
        }

        /// <summary>A circle on the ball round an axis at the latitude whose cosine is given, a raised strand <paramref name="width"/> wide.</summary>
        public void SphereCircle(float ax, float ay, float az, float cosLat, float width, Rgba color, VolumeFamily? mat = null, float raise = 0.9f)
        {
            float lat = (float)Math.Acos(Math.Max(-1f, Math.Min(1f, cosLat))), half = width / 2f / Math.Max(1e-3f, _node.Hx);
            SphereBand(ax, ay, az, (float)Math.Cos(Math.Max(0f, lat - half)), (float)Math.Cos(Math.Min((float)Math.PI, lat + half)), color, mat, raise);
        }

        /// <summary>A shape on the ball round a direction of its frame (across, up the surface, in cells), turned and scaled.</summary>
        public void SphereSticker(float ax, float ay, float az, float[] shape, int count, float scale, float turn, Rgba color, VolumeFamily? mat = null)
        {
            if (!Facing(ax, ay, az))
            {
                return;
            }

            MeshBegin();
            Unit(ref ax, ref ay, ref az);
            Tangents(ax, ay, az, out float ex, out float ey, out float ez, out float fx, out float fy, out float fz);
            float r = _node.Hx, cos = (float)Math.Cos(turn), sin = (float)Math.Sin(turn);
            int centre = SphereVertex(ax, ay, az);
            int ring = _pn;
            for (int i = 0; i < count; i++)
            {
                float a = shape[i * 2], b = shape[(i * 2) + 1];
                float s = ((a * cos) - (b * sin)) * scale / r, t = ((a * sin) + (b * cos)) * scale / r;
                SphereVertex(ax + (s * ex) + (t * fx), ay + (s * ey) + (t * fy), az + (s * ez) + (t * fz));
            }

            for (int i = 0; i < count; i++)
            {
                Tri(centre, ring + i, ring + ((i + 1) % count), 0, cull: false);
            }

            Decal(color, M(mat));
        }

        /// <summary>A raised strand over the ball through directions of its frame (x, y, z triples), where it faces the viewer.</summary>
        public void SpherePath(float[] directions, int count, float width, Rgba color, VolumeFamily? mat = null)
        {
            MeshBegin();
            float r = _node.Hx, half = width / 2f / r;
            int prev = -1;
            for (int i = 0; i < count; i++)
            {
                float dx = directions[i * 3], dy = directions[(i * 3) + 1], dz = directions[(i * 3) + 2];
                Unit(ref dx, ref dy, ref dz);
                int j0 = Math.Max(0, i - 1), j1 = Math.Min(count - 1, i + 1);
                float tx = directions[j1 * 3] - directions[j0 * 3], ty = directions[(j1 * 3) + 1] - directions[(j0 * 3) + 1], tz = directions[(j1 * 3) + 2] - directions[(j0 * 3) + 2];
                float cx = (dy * tz) - (dz * ty), cy = (dz * tx) - (dx * tz), cz = (dx * ty) - (dy * tx);
                Unit(ref cx, ref cy, ref cz);
                int at = _pn;
                for (int k = -1; k <= 1; k++)
                {
                    SphereVertex(dx + (cx * half * k), dy + (cy * half * k), dz + (cz * half * k), 0f, cx * 0.9f * k, cy * 0.9f * k, cz * 0.9f * k);
                }

                if (prev >= 0)
                {
                    SphereTri(prev, at, at + 1);
                    SphereTri(prev, at + 1, prev + 1);
                    SphereTri(prev + 1, at + 1, at + 2);
                    SphereTri(prev + 1, at + 2, prev + 2);
                }

                prev = at;
            }

            Decal(color, M(mat));
        }

        // ================= Rocks =================

        private const int RockStacks = 14, RockSlices = 36;

        private const int MossRows = 5;

        /// <summary>A rock ring's latitude: with moss its first rings run to a wavy edge round the top, the rest below it.</summary>
        private static float RockLat(int i, float lon, bool moss, float latM)
        {
            if (!moss)
            {
                return (float)Math.PI * i / RockStacks;
            }

            float k = Math.Min(1f, latM);
            float edge = latM + (k * ((0.14f * (float)Math.Sin((3f * lon) + 1f)) + (0.06f * (float)Math.Sin((7f * lon) + 0.3f)) + (0.035f * (float)Math.Sin(11f * lon))));
            return i <= MossRows ? edge * i / MossRows : edge + (((float)Math.PI - edge) * (i - MossRows) / (RockStacks - MossRows));
        }

        /// <summary>
        /// The rock's low lumps, the same every frame: a few smooth waves pulling it in by up to 6 % (never out past its
        /// collider), fading out toward its poles so the pole stays one point (no pinch, no folds there).
        /// </summary>
        private static float Lump(int i, int j, float lat, float lon)
        {
            float wave = (0.43f * (float)Math.Sin((2f * lon) + 0.7f) * (float)Math.Sin(lat))
                       + (0.33f * (float)Math.Cos((3f * lon) - (1.3f * lat) + 0.4f))
                       + (0.24f * (float)Math.Sin((5f * lon) + (2f * lat)));
            float taper = Math.Min(1f, 2.2f * (float)Math.Sin(lat));
            return 1f - (MaxLump * taper * (0.5f + (0.5f * wave)));
        }

        /// <summary>How far a rock's lumps pull in from its collider, a share of its size.</summary>
        public const float MaxLump = 0.06f;

        private void RockBody()
        {
            int start = _pn;
            // The rock's shape at unit width, scaled (the flying acorn's cap at any size is one shape).
            float k = Math.Max(1e-4f, _node.Hx);
            float lumps = _node.Skin.Family == VolumeFamily.Fruit ? 0.15f : 1f;
            float[] rock = Rock(1f, _node.Hy / k, _node.Hz / k, _node.Skin.UpperFrom, _node.Foot, lumps);
            for (int i = 0; i < rock.Length; i += 8)
            {
                MV(rock[i] * k, rock[i + 1] * k, rock[i + 2] * k, rock[i + 3], rock[i + 4], rock[i + 5], rock[i + 6] * k, rock[i + 7] * k);
            }

            bool moss = _node.Skin.UpperFrom < 1.5f;
            const int grid = (RockStacks + 1) * (RockSlices + 1);
            for (int i = 0; i < RockStacks; i++)
            {
                for (int j = 0; j < RockSlices; j++)
                {
                    int a = start + (i * (RockSlices + 1)) + j, b = a + 1, c = a + RockSlices + 2, d = a + RockSlices + 1;

                    // Moss over the rock's top in its own frame (it turns with it), its edge the wavy ring; the stone below
                    // the ring takes the ring's twin (the same points with the stone's own surface coordinates).
                    if (moss && i == MossRows)
                    {
                        a = start + grid + j;
                        b = a + 1;
                    }

                    Quad(a, b, c, d, moss && i < MossRows ? 1 : 0);
                }
            }
        }

        // The rocks' lumpy meshes in their own frame by their size and moss line (made once each: x, y, z, the normal, s, t).
        private readonly System.Collections.Generic.Dictionary<(float, float, float, float, float, float), float[]> _rocks = new System.Collections.Generic.Dictionary<(float, float, float, float, float, float), float[]>();

        /// <summary>
        /// A rock's vertices in its frame: a latitude-longitude mesh pulled in by its lumps (a share <paramref name="lumps"/> of them: an
        /// apple hardly any), cut flat at its foot and top (<paramref name="cut"/>: its height as a share of the whole ball's), its
        /// normals averaged.
        /// </summary>
        private float[] Rock(float hx, float hy, float hz, float upperFrom, float cut, float lumps)
        {
            if (_rocks.TryGetValue((hx, hy, hz, upperFrom, cut, lumps), out float[]? made))
            {
                return made;
            }

            const int count = (RockStacks + 1) * (RockSlices + 1);
            var lx = new float[count];
            var ly = new float[count];
            var lz = new float[count];
            bool moss = upperFrom < 1.5f;
            float latM = (float)Math.Acos(Math.Max(-0.9f, Math.Min(0.95f, upperFrom - 0.08f)));
            for (int i = 0; i <= RockStacks; i++)
            {
                for (int j = 0; j <= RockSlices; j++)
                {
                    // The seam's last column is its first, to the bit (no hairline crack down the rock).
                    float lon = TwoPi * (j % RockSlices) / RockSlices;
                    float lat = RockLat(i, lon, moss, latM);
                    float pull = 1f - (lumps * (1f - Lump(i, j % RockSlices, lat, lon)));
                    float sn = (float)Math.Sin(lat);
                    int at = (i * (RockSlices + 1)) + j;
                    lx[at] = hx * sn * (float)Math.Cos(lon) * pull;
                    ly[at] = Math.Max(-hy, Math.Min(hy, hy / cut * (float)Math.Cos(lat) * pull));
                    lz[at] = hz * sn * (float)Math.Sin(lon) * pull;
                }
            }

            made = new float[(count + (moss ? RockSlices + 1 : 0)) * 8];
            for (int i = 0; i <= RockStacks; i++)
            {
                for (int j = 0; j <= RockSlices; j++)
                {
                    int at = (i * (RockSlices + 1)) + j;
                    int jn = (i * (RockSlices + 1)) + ((j + 1) % RockSlices), jp = (i * (RockSlices + 1)) + ((j + RockSlices - 1) % RockSlices);
                    int ip = (Math.Max(0, i - 1) * (RockSlices + 1)) + j, inx = (Math.Min(RockStacks, i + 1) * (RockSlices + 1)) + j;
                    float nx, ny, nz;
                    if (i == 0 || i == RockStacks)
                    {
                        (nx, ny, nz) = (0f, i == 0 ? 1f : -1f, 0f);
                    }
                    else
                    {
                        float ax = lx[jn] - lx[jp], ay = ly[jn] - ly[jp], az = lz[jn] - lz[jp];
                        float bx = lx[inx] - lx[ip], by = ly[inx] - ly[ip], bz = lz[inx] - lz[ip];
                        nx = (ay * bz) - (az * by);
                        ny = (az * bx) - (ax * bz);
                        nz = (ax * by) - (ay * bx);
                        if ((nx * lx[at]) + (ny * ly[at]) + (nz * lz[at]) < 0f)
                        {
                            (nx, ny, nz) = (-nx, -ny, -nz);
                        }
                    }

                    float lon = TwoPi * j / RockSlices, lat = RockLat(i, TwoPi * (j % RockSlices) / RockSlices, moss, latM), rr = (hx + hz) / 2f;
                    int o = at * 8;
                    (made[o], made[o + 1], made[o + 2], made[o + 3], made[o + 4], made[o + 5], made[o + 6], made[o + 7]) = (lx[at], ly[at], lz[at], nx, ny, nz, lon * rr, lat * rr);

                    // The moss cap's surface laid flat over its top (x, z), never pinched at the pole; its ring's twin keeps
                    // the stone's own coordinates for the stone below it.
                    if (moss && i <= MossRows)
                    {
                        if (i == MossRows)
                        {
                            Array.Copy(made, o, made, (count + j) * 8, 8);
                        }

                        made[o + 6] = lx[at];
                        made[o + 7] = lz[at];
                    }
                }
            }

            if (_rocks.Count > 64)
            {
                _rocks.Clear();
            }

            _rocks[(hx, hy, hz, upperFrom, cut, lumps)] = made;
            return made;
        }

        // ================= Free shapes =================

        /// <summary>A rounded tube through points of the solid's frame (x, y, z triples), <paramref name="width"/> cells across, round ends.</summary>
        public void Tube(float[] points, int count, float width, Rgba color, VolumeFamily? mat = null)
        {
            if (count < 2)
            {
                return;
            }

            MeshBegin();
            float half = width / 2f;
            Span<float> u = stackalloc float[count];
            Span<float> v = stackalloc float[count];
            for (int i = 0; i < count; i++)
            {
                (u[i], v[i]) = Project(points[i * 3], points[(i * 3) + 1], points[(i * 3) + 2]);
            }

            int prev = -1;
            for (int i = 0; i < count; i++)
            {
                int j0 = Math.Max(0, i - 1), j1 = Math.Min(count - 1, i + 1);
                float tu = u[j1] - u[j0], tv = v[j1] - v[j0], tl = (float)Math.Sqrt((tu * tu) + (tv * tv));
                if (tl < 1e-6f)
                {
                    (tu, tv, tl) = (1f, 0f, 1f);
                }

                float pu = -tv / tl, pv = tu / tl;
                int at = _pn;
                for (int k = -2; k <= 2; k++)
                {
                    float s = k / 2f;
                    PV(u[i] + (pu * half * s), v[i] + (pv * half * s), pu * s, pv * s, (float)Math.Sqrt(Math.Max(0.02f, 1f - (s * s))));
                }

                if (prev >= 0)
                {
                    for (int k = 0; k < 4; k++)
                    {
                        Quad(prev + k, at + k, at + k + 1, prev + k + 1, 0, cull: false);
                    }
                }

                prev = at;
            }

            // Round ends.
            for (int e = 0; e < 2; e++)
            {
                int i = e == 0 ? 0 : count - 1;
                int centre = PV(u[i], v[i], 0f, 0f, 1f);
                int ring = _pn;
                for (int k = 0; k < 12; k++)
                {
                    float c = (float)Math.Cos(k * TwoPi / 12f), s = (float)Math.Sin(k * TwoPi / 12f);
                    PV(u[i] + (c * half), v[i] + (s * half), c, s, 0.05f);
                }

                for (int k = 0; k < 12; k++)
                {
                    Tri(centre, ring + k, ring + ((k + 1) % 12), 0, cull: false);
                }
            }

            Decal(color, M(mat) == VolumeFamily.Glass ? VolumeFamily.Lacquer : M(mat));
        }

        public void Line(float[] points, int count, float width, Rgba color, VolumeFamily? mat = null) => Tube(points, count, width, color, mat);

        public void Line(float x0, float y0, float z0, float x1, float y1, float z1, float width, Rgba color, VolumeFamily? mat = null)
        {
            float[] p = _line;
            p[0] = x0;
            p[1] = y0;
            p[2] = z0;
            p[3] = x1;
            p[4] = y1;
            p[5] = z1;
            Tube(p, 2, width, color, mat);
        }

        private readonly float[] _line = new float[6];

        /// <summary>A disc in the solid's frame (its middle, normal and radius), its rim's normals bent outward (a domed button, a rose).</summary>
        public void Disc(float x, float y, float z, float nx, float ny, float nz, float radius, Rgba color, bool outline = false, float width = 0f, VolumeFamily? mat = null, float dome = 0.6f)
        {
            Unit(ref nx, ref ny, ref nz);
            Tangents(nx, ny, nz, out float ex, out float ey, out float ez, out float fx, out float fy, out float fz);
            MeshBegin();
            int centre = MV(x, y, z, nx, ny, nz);
            int ring = _pn;
            float t = (float)Math.Tan(dome);
            for (int i = 0; i < 32; i++)
            {
                float a = Shapes.Circle32[i * 2], b = Shapes.Circle32[(i * 2) + 1];
                float ox = (a * ex) + (b * fx), oy = (a * ey) + (b * fy), oz = (a * ez) + (b * fz);
                MV(x + (ox * radius), y + (oy * radius), z + (oz * radius), nx + (ox * t), ny + (oy * t), nz + (oz * t));
            }

            for (int i = 0; i < 32; i++)
            {
                Tri(centre, ring + i, ring + ((i + 1) % 32), 0, cull: false);
            }

            Decal(color, M(mat));
        }

        /// <summary>
        /// A shape facing the viewer at a point of the solid's frame (a flower's head, a leaf): domed (its rim's normals bent
        /// outward) or, with <paramref name="fold"/>, folded along its length (a leaf's light middle).
        /// </summary>
        public void Billboard(float x, float y, float z, float[] shape, int count, float scale, float turn, Rgba color, bool roll = true, VolumeFamily? mat = null, bool fold = false, float dome = 0.55f)
        {
            (float cu, float cv) = Project(x, y, z);
            float angle = turn + (roll ? Roll : 0f);
            float cos = (float)Math.Cos(angle), sin = (float)Math.Sin(angle);
            MeshBegin();
            int centre = PV(cu, cv, 0f, 0f, 1f);
            int ring = _pn;
            for (int i = 0; i < count; i++)
            {
                float a = shape[i * 2], b = shape[(i * 2) + 1];
                float pu = ((a * cos) - (b * sin)) * scale, pv = ((a * sin) + (b * cos)) * scale;
                float nx, ny;
                if (fold)
                {
                    // Across the leaf (its local b) the surface bends away from its middle line.
                    float sb = Math.Sign(b) * 0.8f;
                    nx = -sin * sb;
                    ny = cos * sb;
                }
                else
                {
                    float l = (float)Math.Sqrt((a * a) + (b * b));
                    nx = l > 1e-5f ? pu / (l * scale) * dome * 1.6f : 0f;
                    ny = l > 1e-5f ? pv / (l * scale) * dome * 1.6f : 0f;
                }

                PV(cu + pu, cv + pv, nx, ny, 1f);
            }

            for (int i = 0; i < count; i++)
            {
                Tri(centre, ring + i, ring + ((i + 1) % count), 0, cull: false);
            }

            Decal(color, mat ?? VolumeFamily.Matte);
        }

        /// <summary>A flat polygon through points of the solid's frame (x, y, z triples), its normal toward the viewer.</summary>
        public void Poly(float[] points, int count, Rgba color, VolumeFamily? mat = null)
        {
            if (count < 3)
            {
                return;
            }

            MeshBegin();
            float mx = 0f, my = 0f, mz = 0f;
            for (int i = 0; i < count; i++)
            {
                mx += points[i * 3];
                my += points[(i * 3) + 1];
                mz += points[(i * 3) + 2];
            }

            (float cu, float cv) = Project(mx / count, my / count, mz / count);
            int centre = PV(cu, cv, 0f, 0f, 1f);
            int ring = _pn;
            for (int i = 0; i < count; i++)
            {
                (float u, float v) = Project(points[i * 3], points[(i * 3) + 1], points[(i * 3) + 2]);
                PV(u, v, (u - cu) * 0.8f, (v - cv) * 0.8f, 1f);
            }

            for (int i = 0; i < count; i++)
            {
                Tri(centre, ring + i, ring + ((i + 1) % count), 0, cull: false);
            }

            Decal(color, M(mat));
        }

        // ================= The hull =================

        private void Hull()
        {
            int n = Math.Min(_pn, _keys.Length);
            int m = 0;
            for (int i = 0; i < n; i++)
            {
                if (float.IsNaN(_pu[i]))
                {
                    continue;
                }

                _index[m] = i;
                _keys[m] = (_pu[i] * 1e6) + _pv[i];
                m++;
            }

            Array.Sort(_keys, _index, 0, m);
            int k = 0;
            for (int i = 0; i < m; i++)
            {
                while (k >= 2 && Cross(_hull[k - 2], _hull[k - 1], _index[i]) <= 0f)
                {
                    k--;
                }

                _hull[k++] = _index[i];
            }

            for (int i = m - 2, lower = k + 1; i >= 0; i--)
            {
                while (k >= lower && Cross(_hull[k - 2], _hull[k - 1], _index[i]) <= 0f)
                {
                    k--;
                }

                _hull[k++] = _index[i];
            }

            int count = Math.Max(1, k - 1);

            // Points that bend the hull by less than a sixth of a pixel go (fewer path points for the painters).
            int kept = 0;
            for (int i = 0; i < count; i++)
            {
                int prev = kept > 0 ? _hull[kept - 1] : _hull[count - 1], here = _hull[i], next = _hull[(i + 1) % count];
                float eu = _pu[next] - _pu[prev], ev = _pv[next] - _pv[prev], l = (float)Math.Sqrt((eu * eu) + (ev * ev));
                float off = l > 1e-6f ? Math.Abs(((_pu[here] - _pu[prev]) * ev) - ((_pv[here] - _pv[prev]) * eu)) / l : 0f;
                if (off >= HullTolerance || count - i + kept <= 3)
                {
                    _hull[kept++] = here;
                }
            }

            count = Math.Max(1, kept);
            _hullFirst = -1;
            for (int i = 0; i < count; i++)
            {
                int index = _list.Point(_pu[_hull[i]], _pv[_hull[i]]);
                _hullFirst = _hullFirst < 0 ? index : _hullFirst;
            }

            _hullCount = count;
            HullNormals();
        }

        /// <summary>Each hull point's view normal on the page (unit; its outward direction where the body has none) and the tile most of its triangles take.</summary>
        private void HullNormals()
        {
            if (_hullNu.Length < _hullCount)
            {
                Array.Resize(ref _hullNu, _hullCount * 2);
                Array.Resize(ref _hullNv, _hullCount * 2);
                Array.Resize(ref _hullTile, _hullCount * 2);
            }

            if (_vertexTiles.Length < _pn * 3)
            {
                _vertexTiles = new int[_pn * 6];
            }

            Array.Clear(_vertexTiles, 0, _pn * 3);
            for (int t = 0; t < _tn; t++)
            {
                for (int k = 0; k < 3; k++)
                {
                    _vertexTiles[(_tri[(t * 3) + k] * 3) + Math.Min(2, (int)_tile[t])]++;
                }
            }

            for (int i = 0; i < _hullCount; i++)
            {
                int v = _hull[i];
                float nu = _nx[v], nv = _ny[v], l = (float)Math.Sqrt((nu * nu) + (nv * nv));
                if (l < 0.2f)
                {
                    // A face seen square on at the silhouette: the hull's own outward direction.
                    OutwardAt(i, out nu, out nv);
                    l = 1f;
                }

                _hullNu[i] = nu / l;
                _hullNv[i] = nv / l;
                int a = _vertexTiles[v * 3], b = _vertexTiles[(v * 3) + 1], c = _vertexTiles[(v * 3) + 2];
                _hullTile[i] = (byte)(b > a && b >= c ? 1 : c > a && c > b ? 2 : 0);
            }
        }

        /// <summary>The hull's outward direction on the page at its point <paramref name="i"/> (the hull runs counter-clockwise).</summary>
        private void OutwardAt(int i, out float du, out float dv)
        {
            float[] p = _list.Points;
            int n = _hullCount;
            int a = (_hullFirst + ((i + n - 1) % n)) * 2, b = (_hullFirst + i) * 2, c = (_hullFirst + ((i + 1) % n)) * 2;
            float e1u = p[b] - p[a], e1v = p[b + 1] - p[a + 1], e2u = p[c] - p[b], e2v = p[c + 1] - p[b + 1];
            float l1 = (float)Math.Sqrt((e1u * e1u) + (e1v * e1v)), l2 = (float)Math.Sqrt((e2u * e2u) + (e2v * e2v));
            du = (l1 > 1e-6f ? e1v / l1 : 0f) + (l2 > 1e-6f ? e2v / l2 : 0f);
            dv = -(l1 > 1e-6f ? e1u / l1 : 0f) - (l2 > 1e-6f ? e2u / l2 : 0f);
            float l = (float)Math.Sqrt((du * du) + (dv * dv));
            if (l < 1e-6f)
            {
                du = 0f;
                dv = 1f;
                return;
            }

            du /= l;
            dv /= l;
        }

        /// <summary>How far (cells) a hull point must bend the silhouette to be kept: about a sixth of a pixel on a phone.</summary>
        private const float HullTolerance = 0.0013f;

        private float Cross(int o, int a, int b) => ((_pu[a] - _pu[o]) * (_pv[b] - _pv[o])) - ((_pv[a] - _pv[o]) * (_pu[b] - _pu[o]));

        internal static class Shapes
        {
            public const int CircleCount = 16;

            public static readonly float[] Circle = MakeCircle(16);
            public static readonly float[] Circle32 = MakeCircle(32);

            private static float[] MakeCircle(int n)
            {
                var points = new float[n * 2];
                for (int i = 0; i < n; i++)
                {
                    double a = i * 2.0 * Math.PI / n;
                    points[i * 2] = (float)Math.Cos(a);
                    points[(i * 2) + 1] = (float)Math.Sin(a);
                }

                return points;
            }
        }
    }

    /// <summary>
    /// The renderer's memory of each solid's output last frame (its points, picture coordinates, alphas, triangles and commands):
    /// a solid whose inputs are exactly last frame's (a resting item, the table), or that only moved without turning (falling,
    /// sliding: the same drawing shifted on the page, the view being a parallel projection; a fresh build there may differ by
    /// float rounding only, a rock's culled facet or a hull point that bends the silhouette by less than a pixel), is copied into the new list, moved
    /// to its new place in the order, instead of being built again. Keyed by the solid's place in the order added; its arrays grow once and
    /// are reused, so a settled frame allocates nothing.
    /// </summary>
    internal sealed class VolumeMeshCache
    {
        private Entry?[] _entries = new Entry?[64];

        private sealed class Entry
        {
            public bool Valid;
            public VolumeRenderer.Node Node;
            public VolumeItem Item;
            public float[] Points = new float[512], Texels = new float[512];
            public byte[] Alphas = new byte[256];
            public ushort[] Indices = new ushort[1024];
            public VolumeCommand[] Commands = new VolumeCommand[16];
            public int FromPoint, FromIndex, PointCount, IndexCount, CommandCount;
        }

        /// <summary>Copies the solid at <paramref name="slot"/> from last frame into <paramref name="list"/> at <paramref name="order"/> when nothing about it changed.</summary>
        public bool Replay(int slot, ref VolumeRenderer.Node node, in VolumeItem item, VolumeDrawList list, int order)
        {
            if (slot >= _entries.Length)
            {
                return false;
            }

            Entry? e = _entries[slot];
            if (e == null || !e.Valid || !Same(ref e.Node, ref node) || (node.Item >= 0 && !Same(e.Item, item)))
            {
                return false;
            }

            // Moved without turning (falling, sliding): the same drawing shifted on the page (the view is a parallel one).
            float du = node.Cx - e.Node.Cx, dv = ((node.Cy - e.Node.Cy) * SlingshotPhysicsVolume.Cos) + ((node.Cz - e.Node.Cz) * SlingshotPhysicsVolume.Sin);
            list.Append(order, e.FromPoint, e.FromIndex, e.Points, e.Texels, e.Alphas, e.PointCount, e.Indices, e.IndexCount, e.Commands, e.CommandCount, du, dv);
            return true;
        }

        /// <summary>Keeps what the solid at <paramref name="slot"/> just wrote to <paramref name="list"/> (from the given starts).</summary>
        public void Store(int slot, ref VolumeRenderer.Node node, in VolumeItem item, VolumeDrawList list, int point, int index, int command)
        {
            if (slot >= _entries.Length)
            {
                Array.Resize(ref _entries, Math.Max(slot + 1, _entries.Length * 2));
            }

            Entry e = _entries[slot] ??= new Entry();
            e.Node = node;
            e.Item = item;
            list.CopyOut(point, index, command, ref e.Points, ref e.Texels, ref e.Alphas, ref e.Indices, ref e.Commands);
            e.FromPoint = point;
            e.FromIndex = index;
            e.PointCount = list.PointCount - point;
            e.IndexCount = list.IndexTotal - index;
            e.CommandCount = list.Count - command;
            e.Valid = true;
        }

        // The inputs but where it stands: the same solid drawn the same, anywhere.
        internal static bool Same(ref VolumeRenderer.Node a, ref VolumeRenderer.Node b) =>
            a.Shape == b.Shape
            && a.Ax == b.Ax && a.Ay == b.Ay && a.Az == b.Az && a.Bx == b.Bx && a.By == b.By && a.Bz == b.Bz && a.Wx == b.Wx && a.Wy == b.Wy && a.Wz == b.Wz
            && a.Hx == b.Hx && a.Hy == b.Hy && a.Hz == b.Hz && a.Foot == b.Foot && ReferenceEquals(a.Profile, b.Profile)
            && a.Item == b.Item && a.Seed == b.Seed && a.Part == b.Part && a.Tag == b.Tag && a.Shadow == b.Shadow && a.Alpha == b.Alpha && a.Flash == b.Flash
            && a.Ghost == b.Ghost && a.Skin.Same(b.Skin) && a.Pictures.Same(b.Pictures);

        internal static bool Same(in VolumeItem a, in VolumeItem b) =>
            a.Kind == b.Kind && a.Rotation.X == b.Rotation.X && a.Rotation.Y == b.Rotation.Y
            && a.Rotation.Z == b.Rotation.Z && a.Rotation.W == b.Rotation.W && a.Span == b.Span && a.Damage == b.Damage && a.Struck == b.Struck
            && a.Flash == b.Flash && a.Alpha == b.Alpha && a.Design == b.Design && a.Id == b.Id;
    }
}
