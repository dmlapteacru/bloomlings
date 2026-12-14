using System;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// A pictured item's break in Slingshot+ (the skins plan's P4, the owner's pilot on the jars of 2026-12-14): the item is
    /// cut into pieces of its own drawn surfaces as they stood at the break, each piece carrying its part of the pictures (its
    /// triangles with their picture coordinates), its colour under them and its light, so the shards show the label and the lid
    /// they were cut from. No snapshot and no drawing off the page: a piece is drawn with the same triangles of a picture and
    /// flat polygons as the item (<see cref="VolumeOp.Mesh"/>), so it works the same on every painter.
    /// <list type="bullet">
    /// <item><description>The cut (<see cref="Cut"/>): a round part's side into columns of two or three facets, each in one to
    /// three pieces across with slanted cuts; each cap that shows into three or four wedges round a point near its middle.
    /// Seeded by the item's id: the same break always cuts the same way.</description></item>
    /// <item><description>The flight (<see cref="At"/>): as the debris' shards (<see cref="SlingshotPhysicsDebris"/>), each piece
    /// pops a little out from the item's middle and up, keeps <see cref="SlingshotPhysicsDebris.Inherit"/> of the item's
    /// velocity, falls, spins about its middle and fades out within 0.42–0.68 s; a white glint runs along its top edge as it
    /// turns.</description></item>
    /// </list>
    /// Keep one for each break being shown: it reuses its buffers. Engine-free.
    /// </summary>
    public sealed class VolumeShards
    {
        /// <summary>The pieces' fall (cells a second squared) and the air's drag on them (a second), as the debris'.</summary>
        private const float Gravity = SlingshotPhysicsDebris.Gravity, Drag = 0.8f;

        private readonly VolumeRenderer _renderer;
        private readonly VolumeDrawList _list = new VolumeDrawList();
        private readonly Action<VolumeBrush> _cutSolid;
        private Piece[] _pieces = new Piece[24];
        private float[] _outline = new float[2 * 256];
        private float[] _mesh = new float[4 * 1024];
        private int _outlines, _meshes, _seed;
        private PhysicsItemKind _kind;
        private float _cu, _cv;

        // Scratch for the cut: the visible facets in the order round the side, and a piece clipped in (along, down).
        private readonly int[] _arc = new int[SlingshotPhysicsVolume.Segments];
        private readonly float[] _clipA = new float[24], _clipB = new float[24], _clipC = new float[24], _clipD = new float[24];

        public VolumeShards(IVolumeLook look)
        {
            _renderer = new VolumeRenderer(look);
            _cutSolid = CutSolid;
        }

        /// <summary>How many pieces the last cut made.</summary>
        public int Count { get; private set; }

        /// <summary>The longest a piece shows.</summary>
        public const float Seconds = 0.68f;

        private struct Piece
        {
            public int OutlineFirst, OutlineCount, Glint, MeshFirst, MeshCount, Texture, Part;
            public Rgba Base, Light, Edge;
            public float Cu, Cv;
        }

        /// <summary>
        /// Cuts <paramref name="item"/> as it stood at the break (its design, its turn; no flash) into pieces of its drawn
        /// surfaces, seeded by <paramref name="seed"/> (the item's id). Only its round parts are cut (the jar's body and lid).
        /// </summary>
        public void Cut(in VolumeItem item, int seed)
        {
            Count = 0;
            _outlines = 0;
            _meshes = 0;
            _seed = seed;
            _kind = item.Kind;
            (_cu, _cv, _) = PhysicsView.Project(item.X, item.Y, item.Z);
            _renderer.Begin();
            _renderer.Add(item.With(item.Damage, item.Struck, 0f, 1f));
            _renderer.Build();
            _renderer.EachSolid(_cutSolid);
        }

        /// <summary>
        /// The pieces <paramref name="since"/> seconds after the break, as a draw list in view-plane cells (cleared and refilled:
        /// keep the result only until the next call), the item moving at (<paramref name="vu"/>, <paramref name="vv"/>) view-plane
        /// cells a second as it broke (V up). Empty before the break and once every piece has gone.
        /// </summary>
        public VolumeDrawList At(float since, float vu = 0f, float vv = 0f)
        {
            _list.Clear();
            if (since < 0f || since > Seconds || float.IsNaN(since))
            {
                return _list;
            }

            _list.Note(0, (int)_kind, -1);
            float iu = vu * SlingshotPhysicsDebris.Inherit, iv = vv * SlingshotPhysicsDebris.Inherit;
            for (int i = 0; i < Count; i++)
            {
                ref Piece piece = ref _pieces[i];
                float life = 0.42f + (Hash(i, 3) * 0.26f);
                if (since > life)
                {
                    continue;
                }

                float alpha = Math.Max(0f, Math.Min(1f, (life - since) / 0.22f));

                // Out from the item's middle a little, up a little, then falling; spinning about its own middle.
                float du = piece.Cu - _cu, dv = piece.Cv - _cv, length = (float)Math.Sqrt((du * du) + (dv * dv));
                if (length < 1e-4f)
                {
                    du = 0f;
                    dv = 1f;
                    length = 1f;
                }

                float burst = 0.25f + (Hash(i, 1) * 0.45f);
                float startU = (du / length * burst) + ((Hash(i, 2) - 0.5f) * 0.3f) + iu;
                float startV = (dv / length * burst * 0.6f) + 0.15f + (Hash(i, 4) * 0.55f) + iv;
                float slow = (1f - (float)Math.Exp(-Drag * since)) / Drag, terminal = Gravity / Drag;
                float ou = startU * slow, ov = (startV * slow) - ((terminal * since) - (terminal * slow));
                float turn = ((Hash(i, 8) < 0.5f ? -1f : 1f) * (160f + (Hash(i, 9) * 220f)) * since) * (float)Math.PI / 180f;
                float cos = (float)Math.Cos(turn), sin = (float)Math.Sin(turn);
                float glint = (float)Math.Pow(Math.Abs(Math.Sin((turn * 2f) + (Hash(i, 7) * 3f))), 10.0);

                int outline = _list.PointCount;
                for (int p = 0; p < piece.OutlineCount; p++)
                {
                    Move(piece, _outline[(piece.OutlineFirst + p) * 2], _outline[((piece.OutlineFirst + p) * 2) + 1], cos, sin, ou, ov, out float u, out float v);
                    _list.Point(u, v);
                }

                Add(VolumeOp.Fill, VolumeRole.Base, piece.Part, outline, piece.OutlineCount, 0f, piece.Base.WithAlpha(piece.Base.A / 255f * alpha));
                if (piece.MeshCount > 0)
                {
                    int mesh = _list.PointCount;
                    for (int p = 0; p < piece.MeshCount; p++)
                    {
                        int at = (piece.MeshFirst + p) * 4;
                        Move(piece, _mesh[at], _mesh[at + 1], cos, sin, ou, ov, out float u, out float v);
                        _list.Point(u, v, _mesh[at + 2], _mesh[at + 3]);
                    }

                    Add(VolumeOp.Mesh, VolumeRole.Face, piece.Part, mesh, piece.MeshCount, 0f, piece.Base.WithAlpha(alpha), piece.Texture);
                }

                if (piece.Light.A > 0)
                {
                    Add(VolumeOp.Fill, VolumeRole.Shading, piece.Part, outline, piece.OutlineCount, 0f, piece.Light.WithAlpha(piece.Light.A / 255f * alpha));
                }

                Add(VolumeOp.Stroke, VolumeRole.Seal, piece.Part, outline, piece.OutlineCount, SlingshotPhysicsVolume.SealWidth * 1.4f, piece.Edge.WithAlpha(0.75f * alpha));
                if (piece.Glint > 1)
                {
                    Add(VolumeOp.Line, VolumeRole.Gloss, piece.Part, outline, piece.Glint, SlingshotPhysicsVolume.SealWidth * 1.8f, Rgba.White.WithAlpha((0.45f + (0.5f * glint)) * alpha));
                }
            }

            return _list;
        }

        private static void Move(in Piece piece, float u, float v, float cos, float sin, float ou, float ov, out float mu, out float mv)
        {
            float du = u - piece.Cu, dv = v - piece.Cv;
            mu = piece.Cu + (du * cos) - (dv * sin) + ou;
            mv = piece.Cv + (du * sin) + (dv * cos) + ov;
        }

        private void Add(VolumeOp op, VolumeRole role, int part, int first, int count, float width, Rgba color, int texture = -1) =>
            _list.Add(new VolumeCommand(op, role, -1, 0, 0, part, first, count, width, 0f, color, texture));

        // ---- The cut ----

        private void CutSolid(VolumeBrush b)
        {
            if (!b.Round)
            {
                return;
            }

            const int N = SlingshotPhysicsVolume.Segments;
            VolumeSkin skin = b.Skin;
            VolumePictures pictures = b.Pictures;
            int part = b.Part;

            // The side: the facets that face the viewer in their order round it (one run: the solid is convex).
            int start = 0;
            for (int k = 0; k < N; k++)
            {
                if (!b.FacetSeen(k))
                {
                    start = k;
                    break;
                }
            }

            int arc = 0;
            for (int i = 1; i <= N; i++)
            {
                int k = (start + i) % N;
                if (b.FacetSeen(k))
                {
                    _arc[arc++] = k;
                }
                else if (arc > 0)
                {
                    break;
                }
            }

            if (arc > 0)
            {
                float height = 2f * b.HalfHeight;
                bool thin = height < 0.3f;
                int rows = thin ? 1 : Math.Max(1, Math.Min(3, (int)Math.Round(height / 0.42f)));
                float w0 = 0f, w1 = 1f, t0 = 0f, t1 = 1f;
                if (pictures.Side >= 0)
                {
                    b.SideWindow(out w0, out w1, out t0, out t1);
                }

                int column = 0;
                for (int c0 = 0; c0 < arc;)
                {
                    int width = thin ? 4 + (int)(Hash(100 + column, part) * 2f) : 2 + (int)(Hash(100 + column, part) * 2f);
                    int c1 = Math.Min(arc, c0 + width);
                    if (arc - c1 < 2)
                    {
                        // Never a sliver of one facet at the end.
                        c1 = arc;
                    }

                    float topL = 0f, topR = 0f;
                    for (int row = 0; row < rows; row++)
                    {
                        float botL = 1f, botR = 1f;
                        if (row < rows - 1)
                        {
                            float mid = (row + 1f) / rows;
                            botL = mid + ((Hash(200 + column, (row * 7) + part) - 0.5f) * 0.3f / rows);
                            botR = mid + ((Hash(300 + column, (row * 7) + part) - 0.5f) * 0.3f / rows);
                        }

                        SidePiece(b, skin, pictures, part, c0, c1, topL, topR, botL, botR, w0, w1, t0, t1);
                        topL = botL;
                        topR = botR;
                    }

                    c0 = c1;
                    column++;
                }
            }

            for (int c = 0; c < 2; c++)
            {
                bool top = c == 1;
                if (b.CapSeen(top))
                {
                    CapPieces(b, skin, pictures, part, top);
                }
            }
        }

        /// <summary>
        /// One piece of a side: the facets of the arc from <paramref name="c0"/> to <paramref name="c1"/> between two slanted
        /// cuts (their heights down the side at its left and right ends), its outline along them, the picture's triangles where
        /// its window falls in it, its colour and the light of its middle facet.
        /// </summary>
        private void SidePiece(VolumeBrush b, VolumeSkin skin, VolumePictures pictures, int part, int c0, int c1, float topL, float topR, float botL, float botR, float w0, float w1, float t0, float t1)
        {
            ref Piece piece = ref NewPiece();
            int span = c1 - c0;
            piece.Part = part;
            piece.OutlineFirst = _outlines;
            float su = 0f, sv = 0f;
            for (int i = 0; i <= span; i++)
            {
                FacetPoint(b, c0, span, i, Lerp(topL, topR, i / (float)span), out float u, out float v);
                OutlinePoint(u, v);
                su += u;
                sv += v;
            }

            piece.Glint = span + 1;
            for (int i = span; i >= 0; i--)
            {
                FacetPoint(b, c0, span, i, Lerp(botL, botR, i / (float)span), out float u, out float v);
                OutlinePoint(u, v);
                su += u;
                sv += v;
            }

            piece.OutlineCount = _outlines - piece.OutlineFirst;
            piece.Cu = su / piece.OutlineCount;
            piece.Cv = sv / piece.OutlineCount;
            int middle = _arc[c0 + (span / 2)];
            float light = b.FacetStep(middle) / SlingshotPhysicsVolume.Steps;
            piece.Edge = skin.Outline;
            piece.MeshFirst = _meshes;
            piece.Texture = pictures.Side;
            if (pictures.Side < 0)
            {
                piece.Base = SlingshotPhysicsVolume.Tone(skin.Side, light);
                piece.Light = default;
                piece.MeshCount = 0;
                return;
            }

            piece.Base = skin.Side;
            piece.Light = SlingshotPhysicsVolume.Overlay(light);
            for (int i = 0; i < span; i++)
            {
                int k = _arc[c0 + i];
                VolumeBrush.FacetWrap(k, out float a, out float z);

                // The facet's part of the piece, in (along the facet, down the side), clipped to the picture's window.
                float l = i / (float)span, r = (i + 1) / (float)span;
                int n = 0;
                Set(_clipA, n++, 0f, Lerp(topL, topR, l));
                Set(_clipA, n++, 1f, Lerp(topL, topR, r));
                Set(_clipA, n++, 1f, Lerp(botL, botR, r));
                Set(_clipA, n++, 0f, Lerp(botL, botR, l));
                float s0 = (w0 - a) / (z - a), s1 = (w1 - a) / (z - a);
                n = Clip(_clipA, n, _clipB, 1f, 0f, -s0);
                n = Clip(_clipB, n, _clipC, -1f, 0f, s1);
                n = Clip(_clipC, n, _clipD, 0f, 1f, -t0);
                n = Clip(_clipD, n, _clipA, 0f, -1f, t1);
                for (int f = 1; f + 1 < n; f++)
                {
                    MeshPoint(b, k, a, z, w0, w1, t0, t1, _clipA[0], _clipA[1]);
                    MeshPoint(b, k, a, z, w0, w1, t0, t1, _clipA[f * 2], _clipA[(f * 2) + 1]);
                    MeshPoint(b, k, a, z, w0, w1, t0, t1, _clipA[(f + 1) * 2], _clipA[((f + 1) * 2) + 1]);
                }
            }

            piece.MeshCount = _meshes - piece.MeshFirst;
        }

        /// <summary>A point on the arc's facets: facet boundary <paramref name="i"/> of the piece's span, <paramref name="down"/> the side.</summary>
        private void FacetPoint(VolumeBrush b, int c0, int span, int i, float down, out float u, out float v)
        {
            int at = c0 + i;
            if (i == span)
            {
                b.FacetAt(_arc[at - 1], 1f, down, out u, out v);
                return;
            }

            b.FacetAt(_arc[at], 0f, down, out u, out v);
        }

        private void MeshPoint(VolumeBrush b, int k, float a, float z, float w0, float w1, float t0, float t1, float along, float down)
        {
            b.FacetAt(k, along, down, out float u, out float v);
            float round = a + ((z - a) * along);
            Room(ref _mesh, (_meshes + 1) * 4);
            int at = _meshes++ * 4;
            _mesh[at] = u;
            _mesh[at + 1] = v;
            _mesh[at + 2] = (round - w0) / (w1 - w0);
            _mesh[at + 3] = (down - t0) / (t1 - t0);
        }

        /// <summary>
        /// A cap that shows, in three or four wedges round a point near its middle: each its ring's arc and that point, the
        /// picture's fan over it (the cap is flat: a point's picture coordinates are the same mix of its ring vertices'), its
        /// colour and the cap's light.
        /// </summary>
        private void CapPieces(VolumeBrush b, VolumeSkin skin, VolumePictures pictures, int part, bool top)
        {
            const int N = SlingshotPhysicsVolume.Segments;
            int salt = (part * 11) + (top ? 5 : 1);
            int picture = top ? pictures.Top : pictures.Foot;
            Rgba color = top ? skin.Top : skin.Foot;
            Rgba light = b.CapLight(top);
            float share = pictures.CapShare;

            // The inner point: a mix of three ring vertices a third apart, near the middle.
            int i0 = (int)(Hash(500, salt) * N);
            float wa = 0.25f + (Hash(501, salt) * 0.2f), wb = 0.25f + (Hash(502, salt) * 0.2f), wc = 1f - wa - wb;
            float cu = 0f, cv = 0f, cs = 0f, ct = 0f;
            for (int j = 0; j < 3; j++)
            {
                int k = (i0 + (j * N / 3)) % N;
                float w = j == 0 ? wa : j == 1 ? wb : wc;
                int vertex = top ? k : N + k;
                cu += b.VertexU(vertex) * w;
                cv += b.VertexV(vertex) * w;
                VolumeBrush.CapTexel(top, k, share, out float s, out float t);
                cs += s * w;
                ct += t * w;
            }

            int wedges = 3 + (Hash(503, salt) < 0.5f ? 1 : 0);
            int from = (int)(Hash(504, salt) * N);
            for (int w = 0; w < wedges; w++)
            {
                int k0 = from + (w * N / wedges), k1 = from + ((w + 1) * N / wedges);
                ref Piece piece = ref NewPiece();
                piece.Part = part;
                piece.OutlineFirst = _outlines;
                float su = cu, sv = cv;
                for (int k = k0; k <= k1; k++)
                {
                    int vertex = top ? k % N : N + (k % N);
                    OutlinePoint(b.VertexU(vertex), b.VertexV(vertex));
                    su += b.VertexU(vertex);
                    sv += b.VertexV(vertex);
                }

                piece.Glint = k1 - k0 + 1;
                OutlinePoint(cu, cv);
                piece.OutlineCount = _outlines - piece.OutlineFirst;
                piece.Cu = su / piece.OutlineCount;
                piece.Cv = sv / piece.OutlineCount;
                piece.Edge = skin.Outline;
                piece.MeshFirst = _meshes;
                piece.Texture = picture;
                if (picture < 0)
                {
                    piece.Base = light.A > 0 ? light.Over(color).WithAlpha(color.A / 255f) : color;
                    piece.Light = default;
                    piece.MeshCount = 0;
                    continue;
                }

                piece.Base = color;
                piece.Light = light;
                for (int k = k0; k < k1; k++)
                {
                    CapPoint(cu, cv, cs, ct);
                    for (int e = 0; e < 2; e++)
                    {
                        int ring = (k + e) % N, vertex = top ? ring : N + ring;
                        VolumeBrush.CapTexel(top, ring, share, out float s, out float t);
                        CapPoint(b.VertexU(vertex), b.VertexV(vertex), s, t);
                    }
                }

                piece.MeshCount = _meshes - piece.MeshFirst;
            }
        }

        private void CapPoint(float u, float v, float s, float t)
        {
            Room(ref _mesh, (_meshes + 1) * 4);
            int at = _meshes++ * 4;
            _mesh[at] = u;
            _mesh[at + 1] = v;
            _mesh[at + 2] = s;
            _mesh[at + 3] = t;
        }

        private ref Piece NewPiece()
        {
            if (Count == _pieces.Length)
            {
                Array.Resize(ref _pieces, Count * 2);
            }

            _pieces[Count] = default;
            return ref _pieces[Count++];
        }

        private void OutlinePoint(float u, float v)
        {
            Room(ref _outline, (_outlines + 1) * 2);
            _outline[_outlines * 2] = u;
            _outline[(_outlines * 2) + 1] = v;
            _outlines++;
        }

        private static void Room(ref float[] buffer, int length)
        {
            if (length > buffer.Length)
            {
                Array.Resize(ref buffer, Math.Max(length, buffer.Length * 2));
            }
        }

        private static void Set(float[] points, int index, float x, float y)
        {
            points[index * 2] = x;
            points[(index * 2) + 1] = y;
        }

        /// <summary>A convex polygon (x, y pairs) clipped to the half-plane a·x + b·y + c ≥ 0 (Sutherland–Hodgman); the count kept.</summary>
        private static int Clip(float[] from, int count, float[] to, float a, float b, float c)
        {
            int kept = 0;
            for (int i = 0; i < count; i++)
            {
                float px = from[i * 2], py = from[(i * 2) + 1];
                float qx = from[((i + 1) % count) * 2], qy = from[(((i + 1) % count) * 2) + 1];
                float dp = (a * px) + (b * py) + c, dq = (a * qx) + (b * qy) + c;
                if (dp >= 0f && kept < 12)
                {
                    Set(to, kept++, px, py);
                }

                if ((dp >= 0f) != (dq >= 0f) && kept < 12)
                {
                    float t = dp / (dp - dq);
                    Set(to, kept++, px + ((qx - px) * t), py + ((qy - py) * t));
                }
            }

            return kept;
        }

        private static float Lerp(float a, float b, float t) => a + ((b - a) * t);

        /// <summary>A number in [0, 1) from the cut's seed, the piece and what it is for (the cut's and the flight's only chance).</summary>
        private float Hash(int piece, int salt)
        {
            unchecked
            {
                uint h = ((uint)_seed * 0x9E3779B1u) ^ ((uint)piece * 0x85EBCA77u) ^ ((uint)salt * 0xC2B2AE3Du);
                h ^= h >> 16;
                h *= 0x7FEB352Du;
                h ^= h >> 15;
                h *= 0x846CA68Bu;
                h ^= h >> 16;
                return (h & 0xFFFFFFu) / 16777216f;
            }
        }
    }
}
