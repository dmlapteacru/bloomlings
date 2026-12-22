using System;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// What is made of boards or staves breaks along them and across them with splintered ends (<see cref="VolumeGrain"/>); a
    /// piece's inside where it lies over, and what tumbles out of the broken thing whole.
    /// </summary>
    public sealed partial class VolumeShards
    {
        /// <summary>The splinters a board's broken end has.</summary>
        private const int Slivers = 4;

        // Whether the last cut went by the grain; the grain's way on the page (radians), and the page's cells along and across it.
        private bool _grained;
        private float _along, _gu, _gv, _au, _av, _det;

        // A piece's hole as walked (straightened), and the pieces' outlines in triangles (their corners' numbers).
        private float[] _hole = new float[2 * 64];
        private int _holeCount;
        private ushort[] _ears = new ushort[1024];
        private int _earCount;
        private int[] _ring = new int[128];

        private void NewPart(in Cell part)
        {
            if (_partCount == _parts.Length)
            {
                Array.Resize(ref _parts, _partCount * 2);
            }

            _parts[_partCount++] = part;
        }

        /// <summary>
        /// Cuts the thing along its boards as they lie on the page and each board across, every cut ending in splinters of lengths of
        /// their own. False (and nothing cut) when its boards point at the viewer: then it goes in shards.
        /// </summary>
        private bool Boards(in VolumeItem item, VolumeGrain grain)
        {
            float cosine = SlingshotPhysicsVolume.Cos, sine = SlingshotPhysicsVolume.Sin;
            (float w, float h, float d) = PhysicsVolumes.Size(item.Kind, item.Span);
            Span<float> au = stackalloc float[3], av = stackalloc float[3], near = stackalloc float[3], half = stackalloc float[3];
            (half[0], half[1], half[2]) = (w / 2f, h / 2f, d / 2f);
            for (int k = 0; k < 3; k++)
            {
                (float x, float y, float z) = item.Rotation.Rotate(k == 0 ? 1f : 0f, k == 1 ? 1f : 0f, k == 2 ? 1f : 0f);
                au[k] = x;
                av[k] = (y * cosine) + (z * sine);
                near[k] = (y * sine) - (z * cosine);
            }

            int g = grain.Upright ? 1 : grain.Around && Math.Abs(near[0]) > Math.Abs(near[2]) ? 2 : 0;
            float along = (float)Math.Sqrt((au[g] * au[g]) + (av[g] * av[g]));
            if (along < 0.45f)
            {
                return false;
            }

            // The face toward the viewer, and the way across its boards.
            int p = (g + 1) % 3, q = (g + 2) % 3, face = Math.Abs(near[p]) > Math.Abs(near[q]) ? p : q, across = p + q - face;
            (_gu, _gv) = (au[g], av[g]);
            (_au, _av) = (au[across], av[across]);
            _det = (_gu * _av) - (_gv * _au);
            float ou = _cu, ov = _cv;
            if (grain.Round || Math.Abs(_det) < 0.3f * along)
            {
                (_au, _av) = (-_gv / along, _gu / along);
                _det = along;
            }
            else
            {
                float side = near[face] > 0f ? half[face] : -half[face];
                ou += au[face] * side;
                ov += av[face] * side;
            }

            _along = (float)Math.Atan2(_gv, _gu);
            float x0 = float.MaxValue, x1 = float.MinValue, y0 = float.MaxValue, y1 = float.MinValue;
            for (int i = 0; i < _hullCount; i++)
            {
                float du = _cellA[i * 2] - ou, dv = _cellA[(i * 2) + 1] - ov, x = ((du * _av) - (dv * _au)) / _det, y = ((_gu * dv) - (_gv * du)) / _det;
                (x0, x1, y0, y1) = (Math.Min(x0, x), Math.Max(x1, x), Math.Min(y0, y), Math.Max(y1, y));
            }

            // The boards' edges across: its own where its boards show, else about as wide.
            Span<float> rows = stackalloc float[16];
            int count = 0;
            rows[count++] = y0 - 0.01f;
            bool own = grain.Round || across == (grain.Upright ? 0 : 1);
            int even = Math.Max(1, Math.Min(4, (int)Math.Round((y1 - y0) / 0.32f)));
            for (int i = 0; i < (own ? grain.Rows.Length : even - 1) && count < 15; i++)
            {
                float edge = own ? grain.Rows[i] : y0 + ((y1 - y0) * (i + 1f) / even);
                if (edge > rows[count - 1] + 0.05f && edge < y1 - 0.05f)
                {
                    rows[count++] = edge;
                }
            }

            rows[count] = y1 + 0.01f;
            int cellAt = 0;
            float low = x0 - 0.02f, high = x1 + 0.02f;
            if (grain.Cap > 0f && near[1] > 0.12f && grain.Cap < x1 - 0.06f)
            {
                // Its top for itself: a keg's head in two, each half of a roof in two.
                high = grain.Cap;
                float mid = 0.04f * (Hash(700, 1) - 0.5f);
                Bit(ou, ov, grain.Cap, x1 + 0.02f, rows[0], mid, 0.02f, ref cellAt, 701);
                Bit(ou, ov, grain.Cap, x1 + 0.02f, mid, rows[count], 0.02f, ref cellAt, 702);
            }
            else if (grain.Cap > 0f && near[1] < -0.12f && -grain.Cap > x0 + 0.06f && grain.Round)
            {
                low = -grain.Cap;
                Bit(ou, ov, x0 - 0.02f, low, rows[0], 0f, 0.02f, ref cellAt, 701);
                Bit(ou, ov, x0 - 0.02f, low, 0f, rows[count], 0.02f, ref cellAt, 702);
            }

            Span<float> ends = stackalloc float[2 * (Slivers + 1)];
            for (int r = 0; r < count; r++)
            {
                int bits = Math.Max(1, (int)Math.Round(((high - low) / grain.Length) + (0.7f * (Hash(710 + r, 1) - 0.5f))));
                for (int j = 0; j <= Slivers; j++)
                {
                    ends[j] = low;
                }

                for (int i = 0; i < bits; i++)
                {
                    bool last = i == bits - 1;
                    float at = low + ((high - low) * (i + 1f + ((Hash(720 + (r * 8) + i, 2) - 0.5f) * 0.5f)) / bits);
                    for (int j = 0; j <= Slivers; j++)
                    {
                        // Long and short in turn, no two alike.
                        float splinter = ((j & 1) == 0 ? -1f : 1f) * (0.35f + (0.65f * Hash(800 + (r * 64) + (i * 8) + j, 3)));
                        ends[Slivers + 1 + j] = last ? high : at + (splinter * grain.Jag);
                    }

                    Board(ou, ov, ends, rows[r], rows[r + 1], ref cellAt);
                    for (int j = 0; j <= Slivers; j++)
                    {
                        ends[j] = ends[Slivers + 1 + j];
                    }
                }
            }

            return Count > 1;
        }

        /// <summary>A plain bit: from x0 to x1 along the grain, y0 to y1 across it, one of its sides a little aslant.</summary>
        private void Bit(float ou, float ov, float x0, float x1, float y0, float y1, float aslant, ref int cellAt, int salt)
        {
            Span<float> ends = stackalloc float[2 * (Slivers + 1)];
            float tilt = aslant * (Hash(salt, 4) - 0.5f);
            for (int j = 0; j <= Slivers; j++)
            {
                ends[j] = x0 + (tilt * ((2f * j / Slivers) - 1f));
                ends[Slivers + 1 + j] = x1;
            }

            Board(ou, ov, ends, y0, y1, ref cellAt);
        }

        /// <summary>One bit of a board: its splinters side by side from one jagged end to the other (<paramref name="ends"/>: the near ends', then the far ends' places along the grain).</summary>
        private void Board(float ou, float ov, Span<float> ends, float y0, float y1, ref int cellAt)
        {
            int index = Count;
            ref Piece piece = ref NewPiece();
            piece.CellFirst = piece.FillFirst = cellAt;
            (piece.U0, piece.V0, piece.U1, piece.V1) = (float.MaxValue, float.MaxValue, float.MinValue, float.MinValue);
            if ((cellAt + (4 * Slivers)) * 2 > _cells.Length)
            {
                Array.Resize(ref _cells, Math.Max((cellAt + (4 * Slivers)) * 2, _cells.Length * 2));
            }

            float cu = 0f, cv = 0f;
            Span<float> xs = stackalloc float[4], ys = stackalloc float[4];
            for (int j = 0; j < Slivers; j++)
            {
                float a = y0 + ((y1 - y0) * j / Slivers), b = y0 + ((y1 - y0) * (j + 1f) / Slivers);
                (xs[0], ys[0], xs[1], ys[1]) = (ends[j], a, Math.Max(ends[j] + 0.002f, ends[Slivers + 1 + j]), a);
                (xs[2], ys[2], xs[3], ys[3]) = (Math.Max(ends[j + 1] + 0.002f, ends[Slivers + 2 + j]), b, ends[j + 1], b);
                var part = new Cell { First = cellAt, Count = 4, Piece = index, U0 = float.MaxValue, V0 = float.MaxValue, U1 = float.MinValue, V1 = float.MinValue };
                for (int k = 0; k < 4; k++)
                {
                    // Counter-clockwise on the page whichever way the frame lies there.
                    int c = _det > 0f ? k : 3 - k;
                    float u = ou + (xs[c] * _gu) + (ys[c] * _au), v = ov + (xs[c] * _gv) + (ys[c] * _av);
                    _cells[(cellAt + k) * 2] = u;
                    _cells[((cellAt + k) * 2) + 1] = v;
                    (part.U0, part.V0, part.U1, part.V1) = (Math.Min(part.U0, u), Math.Min(part.V0, v), Math.Max(part.U1, u), Math.Max(part.V1, v));
                    cu += u;
                    cv += v;
                }

                cellAt += 4;
                NewPart(part);
                (piece.U0, piece.V0, piece.U1, piece.V1) = (Math.Min(piece.U0, part.U0), Math.Min(piece.V0, part.V0), Math.Max(piece.U1, part.U1), Math.Max(piece.V1, part.V1));
            }

            piece.CellCount = piece.FillCount = cellAt - piece.CellFirst;
            piece.Cu = cu / piece.CellCount;
            piece.Cv = cv / piece.CellCount;
        }

        // ---- Outlines with a hole, and in triangles ----

        /// <summary>Keeps the hole just walked (<see cref="_trace"/>), straightened, and gives <see cref="_kept"/> back its outline.</summary>
        private void Hollow(int n)
        {
            float[] outline = _kept;
            _kept = _hole;
            _holeCount = Straighten(n);
            _hole = _kept;
            _kept = outline;
        }

        /// <summary>A piece's outline with its hole cut in from the nearest corner, as one polygon after the outline; the corners added.</summary>
        private int Holed(ref Piece piece, int end, float minU, float minV, float square)
        {
            int n = piece.CellCount, from = 0, to = 0, total = n + _holeCount + 2;
            float best = float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < _holeCount; j++)
                {
                    float du = _cells[(piece.CellFirst + i) * 2] - (minU + (_hole[j * 2] * square)), dv = _cells[((piece.CellFirst + i) * 2) + 1] - (minV + (_hole[(j * 2) + 1] * square)), d = (du * du) + (dv * dv);
                    (best, from, to) = d < best ? (d, i, j) : (best, from, to);
                }
            }

            if ((end + total) * 2 > _cells.Length)
            {
                Array.Resize(ref _cells, Math.Max((end + total) * 2, _cells.Length * 2));
            }

            int at = end;
            for (int i = 0; i <= n; i++)
            {
                int k = piece.CellFirst + ((from + i) % n);
                _cells[at * 2] = _cells[k * 2];
                _cells[(at++ * 2) + 1] = _cells[(k * 2) + 1];
            }

            for (int j = 0; j <= _holeCount; j++)
            {
                int k = (to + j) % _holeCount;
                _cells[at * 2] = minU + (_hole[k * 2] * square);
                _cells[(at++ * 2) + 1] = minV + (_hole[(k * 2) + 1] * square);
            }

            piece.FillFirst = end;
            piece.FillCount = total;
            return total;
        }

        /// <summary>Every piece's outline in triangles (its ears cut off one by one).</summary>
        private void Fills()
        {
            for (int p = 0; p < Count; p++)
            {
                ref Piece piece = ref _pieces[p];
                piece.EarFirst = _earCount;
                piece.EarCount = 0;
                int n = piece.FillCount;
                if (n < 3 || _break.Thick <= 0f)
                {
                    continue;
                }

                if (_ring.Length < n)
                {
                    _ring = new int[n * 2];
                }

                if (_ears.Length < _earCount + (n * 3))
                {
                    Array.Resize(ref _ears, (_earCount + (n * 3)) * 2);
                }

                for (int i = 0; i < n; i++)
                {
                    _ring[i] = i;
                }

                int stuck = 0;
                for (int i = 0; n > 3 && stuck < n; i = (i + 1) % n)
                {
                    if (!Ear(piece.FillFirst, i, n))
                    {
                        stuck++;
                        continue;
                    }

                    stuck = 0;
                    _ears[_earCount++] = (ushort)_ring[(i + n - 1) % n];
                    _ears[_earCount++] = (ushort)_ring[i];
                    _ears[_earCount++] = (ushort)_ring[(i + 1) % n];
                    for (int k = i; k + 1 < n; k++)
                    {
                        _ring[k] = _ring[k + 1];
                    }

                    n--;
                    i = i == 0 ? 0 : i - 1;
                }

                if (n == 3)
                {
                    _ears[_earCount++] = (ushort)_ring[0];
                    _ears[_earCount++] = (ushort)_ring[1];
                    _ears[_earCount++] = (ushort)_ring[2];
                }

                piece.EarCount = _earCount - piece.EarFirst;
            }
        }

        /// <summary>Whether the ring's corner <paramref name="i"/> can be cut off: it points out and no other corner lies in it.</summary>
        private bool Ear(int first, int i, int n)
        {
            int a = (first + _ring[(i + n - 1) % n]) * 2, b = (first + _ring[i]) * 2, c = (first + _ring[(i + 1) % n]) * 2;
            float au = _cells[a], av = _cells[a + 1], bu = _cells[b], bv = _cells[b + 1], cu = _cells[c], cv = _cells[c + 1];
            float turn = ((bu - au) * (cv - bv)) - ((bv - av) * (cu - bu));
            if (turn < -1e-9f)
            {
                return false;
            }

            for (int k = 0; k < n; k++)
            {
                int p = (first + _ring[k]) * 2;
                float u = _cells[p], v = _cells[p + 1];
                if ((u == au && v == av) || (u == bu && v == bv) || (u == cu && v == cv))
                {
                    continue;
                }

                if (((bu - au) * (v - av)) - ((bv - av) * (u - au)) > 0f && ((cu - bu) * (v - bv)) - ((cv - bv) * (u - bu)) > 0f && ((au - cu) * (v - cv)) - ((av - cv) * (u - cu)) > 0f)
                {
                    return false;
                }
            }

            return true;
        }

        // ---- What shows as they fall ----

        /// <summary>What tumbles out whole: from behind the pieces in its first moment, then among them (<paramref name="over"/>).</summary>
        private void Things(float since, bool over, Span<byte> alpha, Span<float> cos, Span<float> sin, Span<float> ou, Span<float> ov)
        {
            for (int m = 0; m < _sourceCount; m++)
            {
                ref Source source = ref _sources[m];
                int p = source.Loose;
                if (p < 0 || alpha[p] == 0 || (_pieces[p].Outside || since >= Inside) != over)
                {
                    continue;
                }

                int first = _list.PointCount, indexFirst = _list.IndexTotal;
                var turn = new Turn(cos[p], sin[p], ou[p], ov[p], 1f, 0f, 1f, 0f);
                for (int v = 0; v < source.Count; v++)
                {
                    int at = (source.First + v) * Stride;
                    Move(_pieces[p], _tris[at], _tris[at + 1], turn, out float u, out float w);
                    uint shown = (uint)Math.Round(alpha[p] * source.Alpha * _tris[at + 4] / (255f * 255f));
                    int point = _list.Point(u, w, _tris[at + 2], _tris[at + 3], (byte)shown);
                    _list.Tints[point] = (shown << 24) | ((uint)_tris[at + 5] << 16) | ((uint)_tris[at + 6] << 8) | (uint)_tris[at + 7];
                    _list.Index(v);
                }

                _list.Add(new VolumeCommand(VolumeOp.Mesh, source.Role, source.Face, 0, 0, source.Part, first, source.Count, 0f, 0f, Rgba.White, source.Texture, indexFirst, source.Count, false, true));
            }
        }

        /// <summary>
        /// The broken edges of the pieces: along each piece's outline where its wall shows, a side as deep as the wall as the piece
        /// tips, lit by the way it faces, its far border fading over a pixel. A piece seen edge on is a whole bit of board, never
        /// two lines with the air between them. All of them are one mesh.
        /// </summary>
        private void Sides(Span<byte> alpha, Span<float> cos, Span<float> sin, Span<float> ou, Span<float> ov, Span<float> over, Span<float> tip, Span<float> axisCos, Span<float> axisSin)
        {
            int first = _list.PointCount, indexFirst = _list.IndexTotal, count = 0;
            for (int i = 0; i < Count; i++)
            {
                ref Piece piece = ref _pieces[i];
                float off = -_break.Thick * tip[i];
                if (piece.Loose || alpha[i] == 0 || Math.Abs(tip[i]) <= 0.05f || piece.FillCount < 3)
                {
                    continue;
                }

                // How far its far face lies off on the page, and which way its outline runs there.
                var turn = new Turn(cos[i], sin[i], ou[i], ov[i], over[i], 0f, axisCos[i], axisSin[i]);
                float across = -off * axisSin[i], up = off * axisCos[i], du = (across * cos[i]) - (up * sin[i]), dv = (across * sin[i]) + (up * cos[i]);
                float way = over[i] >= 0f ? 1f : -1f, deep = Math.Abs(off), a = alpha[i] * _break.Core.A / 255f;
                int last = (piece.FillFirst + piece.FillCount - 1) * 2;
                Move(piece, _cells[last], _cells[last + 1], turn, out float u0, out float v0);
                for (int k = 0; k < piece.FillCount; k++)
                {
                    int at = (piece.FillFirst + k) * 2;
                    Move(piece, _cells[at], _cells[at + 1], turn, out float u1, out float v1);
                    float nu = way * (v1 - v0), nv = way * (u0 - u1), l = (float)Math.Sqrt((nu * nu) + (nv * nv));
                    if (l > 1e-5f && ((nu * du) + (nv * dv)) > 0f)
                    {
                        float light = 0.84f + (0.1f * ((nu * SlingshotPhysicsMatcaps.L2X) + (nv * SlingshotPhysicsMatcaps.L2Y)) / l);
                        Rgba c = SlingshotPhysicsMatcaps.Tone(_break.Core, light, 0.05f);
                        uint tint = ((uint)c.R << 16) | ((uint)c.G << 8) | c.B, full = tint | ((uint)Math.Round(a) << 24);
                        int own = _list.PointCount - first;
                        for (int step = 0; step < 3; step++)
                        {
                            float far = step == 0 ? 0f : step == 1 ? 1f : 1f + (BorderWidth / deep);
                            Corner(u0 + (du * far), v0 + (dv * far), step < 2 ? full : tint);
                            Corner(u1 + (du * far), v1 + (dv * far), step < 2 ? full : tint);
                        }

                        for (int step = 0; step < 4; step += 2)
                        {
                            _list.Index(own + step);
                            _list.Index(own + step + 1);
                            _list.Index(own + step + 3);
                            _list.Index(own + step);
                            _list.Index(own + step + 3);
                            _list.Index(own + step + 2);
                        }

                        count += 12;
                    }

                    (u0, v0) = (u1, v1);
                }
            }

            if (count > 0)
            {
                _list.Add(new VolumeCommand(VolumeOp.Mesh, VolumeRole.Decal, -1, 0, 0, 0, first, _list.PointCount - first, 0f, 0f, Rgba.White, VolumeSheet.White.Texture, indexFirst, count, false, true));
            }

            void Corner(float u, float v, uint tint)
            {
                // As large on the white picture as on the page: a canvas leaves out a triangle with no size on its picture.
                int point = _list.Point(u, v, 0.5f + (0.2f * u), 0.5f + (0.2f * v));
                _list.Tints[point] = tint;
            }
        }

        /// <summary>The insides of the pieces that lie over: darker toward the light and lit away from it, as a hollow is, or their board's own grain; an apple's pips.</summary>
        private void Backs(Span<byte> alpha, Span<float> cos, Span<float> sin, Span<float> ou, Span<float> ov, Span<float> over, Span<float> axisCos, Span<float> axisSin)
        {
            VolumeGrain? grain = _grained ? _break.Grain : null;
            VolumeSheet sheet = grain?.Sheet ?? VolumeSheet.White;
            Rgba tone = grain?.Tone ?? _break.Core;
            int first = _list.PointCount, indexFirst = _list.IndexTotal, count = 0;
            for (int i = 0; i < Count; i++)
            {
                ref Piece piece = ref _pieces[i];
                if (piece.Loose || alpha[i] == 0 || over[i] > 0f || piece.EarCount < 3)
                {
                    continue;
                }

                var turn = new Turn(cos[i], sin[i], ou[i], ov[i], over[i], 0f, axisCos[i], axisSin[i]);
                int own = _list.PointCount - first;
                float reach = Math.Max(0.05f, 0.5f * Math.Max(piece.U1 - piece.U0, piece.V1 - piece.V0)), a = alpha[i] * _break.Core.A / (255f * 255f);
                for (int k = 0; k < piece.FillCount; k++)
                {
                    int at = (piece.FillFirst + k) * 2;
                    float pu = _cells[at], pv = _cells[at + 1];
                    Move(piece, pu, pv, turn, out float u, out float v);
                    float s, t;
                    if (grain != null)
                    {
                        // The board's own place: along its grain, across it, from a middle of its own on the sheet's board.
                        float du = pu - piece.Cu, dv = pv - piece.Cv, along = ((du * _av) - (dv * _au)) / _det, across = ((_gu * dv) - (_gv * du)) / _det;
                        float x = (grain.Back.Width * (0.3f + (0.4f * Hash(i, 31)))) + (along * VolumeSheet.TexelsPerCell), y = (grain.Back.Height * (0.4f + (0.2f * Hash(i, 32)))) + (across * VolumeSheet.TexelsPerCell);
                        s = (grain.Back.X + Math.Max(1f, Math.Min(grain.Back.Width - 1f, x))) / sheet.Width;
                        t = (grain.Back.Y + Math.Max(1f, Math.Min(grain.Back.Height - 1f, y))) / sheet.Height;
                    }
                    else
                    {
                        s = 0.5f + (0.3f * (pu - piece.Cu));
                        t = 0.5f + (0.3f * (pv - piece.Cv));
                    }

                    float lit = (((u - piece.Cu - ou[i]) * SlingshotPhysicsMatcaps.L2X) + ((v - piece.Cv - ov[i]) * SlingshotPhysicsMatcaps.L2Y)) / reach;
                    float light = grain != null ? 0.84f + (0.08f * lit) : 0.9f - (0.17f * Math.Max(-1f, Math.Min(1f, lit)));
                    Rgba c = SlingshotPhysicsMatcaps.Tone(tone, light, 0.06f * Math.Max(0f, lit));
                    int point = _list.Point(u, v, s, t);
                    _list.Tints[point] = ((uint)Math.Round(255f * a) << 24) | ((uint)c.R << 16) | ((uint)c.G << 8) | c.B;
                }

                for (int k = 0; k < piece.EarCount; k++)
                {
                    _list.Index(own + _ears[piece.EarFirst + k]);
                }

                count += piece.EarCount;
            }

            if (count > 0)
            {
                _list.Add(new VolumeCommand(VolumeOp.Mesh, VolumeRole.Decal, -1, 0, 0, 0, first, _list.PointCount - first, 0f, 0f, Rgba.White, sheet.Texture, indexFirst, count, false, true));
            }

            for (int i = 0; i < Count && _break.Pip.A > 0; i += 3)
            {
                ref Piece piece = ref _pieces[i];
                if (!piece.Loose && alpha[i] > 0 && over[i] <= 0f)
                {
                    Move(piece, piece.Cu, piece.Cv, new Turn(cos[i], sin[i], ou[i], ov[i], over[i], 0f, axisCos[i], axisSin[i]), out float u, out float v);
                    _list.Add(new VolumeCommand(VolumeOp.Disc, VolumeRole.Decal, -1, 0, 0, 0, _list.Point(u, v), 1, 0f, 0.022f, _break.Pip.WithAlpha(alpha[i] / 255f)));
                }
            }
        }
    }
}
