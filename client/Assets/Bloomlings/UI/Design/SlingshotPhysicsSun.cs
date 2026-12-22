using System;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The one sun of Slingshot+'s world (the owner's word of 2026-12-22: the table and the things in one scene): a small picture
    /// of the scene as the sun sees it (<see cref="SlingshotPhysicsVolume.LightX"/>…), its texels <see cref="Texel"/> cells wide,
    /// each remembering the two nearest things there. A point is in the shade when something other than its own thing is nearer
    /// the sun than it; asked at the forms' vertices, on the table's top and on the ground, so everything's shadows fall one way
    /// on all of it. A thing's own parts shade each other in its baked light, never here, so nothing speckles. Soft edged: a
    /// point asks a small patch of texels, weighed smoothly, so a shadow glides under a moving thing. Engine-free.
    /// </summary>
    internal sealed class VolumeSun
    {
        /// <summary>A texel's side (cells).</summary>
        public const float Texel = 0.045f;

        /// <summary>What holds no thing's number: the ground asks as this.</summary>
        public const int Ground = -2;

        /// <summary>The part of the world the sun looks at: well past the page's sides, from the ground to over the tallest stack.</summary>
        private const float X0 = PhysicsView.Mid - 5.4f, X1 = PhysicsView.Mid + 5.4f, Y0 = PhysicsView.FloorY - 0.2f, Y1 = 5.8f, Z0 = -4.4f, Z1 = 5.4f;

        // Across the sun's picture and up it, and toward the sun.
        private static readonly float Ax, Az, Bx, By, Bz, Lx = SlingshotPhysicsVolume.LightX, Ly = SlingshotPhysicsVolume.LightY, Lz = SlingshotPhysicsVolume.LightZ;
        private static readonly float A0, B0;
        private static readonly int W, H;

        static VolumeSun()
        {
            float flat = MathF.Sqrt((Lx * Lx) + (Lz * Lz));
            Ax = Lz / flat;
            Az = -Lx / flat;
            Bx = Ly * Az;
            By = (Lz * Ax) - (Lx * Az);
            Bz = -Ly * Ax;
            float a0 = float.MaxValue, a1 = float.MinValue, b0 = float.MaxValue, b1 = float.MinValue;
            for (int k = 0; k < 8; k++)
            {
                float x = (k & 1) == 0 ? X0 : X1, y = (k & 2) == 0 ? Y0 : Y1, z = (k & 4) == 0 ? Z0 : Z1, a = (x * Ax) + (z * Az), b = (x * Bx) + (y * By) + (z * Bz);
                a0 = Math.Min(a0, a);
                a1 = Math.Max(a1, a);
                b0 = Math.Min(b0, b);
                b1 = Math.Max(b1, b);
            }

            A0 = a0;
            B0 = b0;
            W = (int)((a1 - a0) / Texel) + 2;
            H = (int)((b1 - b0) / Texel) + 2;
        }

        private readonly float[] _near = new float[W * H], _next = new float[W * H];
        private readonly short[] _who = new short[W * H], _whoNext = new short[W * H];
        private float[] _shown = new float[64];

        // A polygon mesh's points on the sun's picture (rings of a round body).
        private readonly float[] _pa = new float[(PhysicsProfile.MaxRings + 1) * Round], _pb = new float[(PhysicsProfile.MaxRings + 1) * Round], _ph = new float[(PhysicsProfile.MaxRings + 1) * Round];
        private const int Round = 14;
        private static readonly float[] RoundCos = Ring(true), RoundSin = Ring(false);

        private static float[] Ring(bool cosine)
        {
            var values = new float[Round];
            for (int i = 0; i < Round; i++)
            {
                float a = i * 2f * MathF.PI / Round;
                values[i] = cosine ? MathF.Cos(a) : MathF.Sin(a);
            }

            return values;
        }

        /// <summary>An empty scene.</summary>
        public void Clear()
        {
            Array.Fill(_near, float.MinValue);
            Array.Fill(_next, float.MinValue);
            Array.Fill(_who, (short)-1);
            Array.Fill(_whoNext, (short)-1);
        }

        /// <summary>A world point on the sun's picture (texels) and how near the sun it is (cells).</summary>
        public static void At(float x, float y, float z, out float a, out float b, out float h)
        {
            a = ((x * Ax) + (z * Az) - A0) / Texel;
            b = ((x * Bx) + (y * By) + (z * Bz) - B0) / Texel;
            h = (x * Lx) + (y * Ly) + (z * Lz);
        }

        // ---- What casts ----

        /// <summary>One solid of thing <paramref name="id"/>, which shows by <paramref name="shown"/> (a fading thing's shadow fades with it).</summary>
        public void Cast(ref VolumeRenderer.Node node, int id, float shown)
        {
            if (id >= _shown.Length)
            {
                Array.Resize(ref _shown, (id + 1) * 2);
            }

            _shown[id] = Math.Min(1f, shown);
            At(node.Cx, node.Cy, node.Cz, out float ca, out float cb, out float ch);
            Span<float> a = stackalloc float[3], b = stackalloc float[3], h = stackalloc float[3];
            for (int k = 0; k < 3; k++)
            {
                node.Axis(k, out float x, out float y, out float z);
                a[k] = ((x * Ax) + (z * Az)) / Texel;
                b[k] = ((x * Bx) + (y * By) + (z * Bz)) / Texel;
                h[k] = (x * Lx) + (y * Ly) + (z * Lz);
            }

            switch (node.Shape)
            {
                case PhysicsPartShape.Sphere:
                    Ball(ca, cb, ch, a, b, h, node.Hx, node.Hx, node.Hx, id);
                    break;
                case PhysicsPartShape.Ellipsoid:
                    Ball(ca, cb, ch, a, b, h, node.Hx, node.Hy / Math.Max(0.2f, node.Foot), node.Hz, id);
                    break;
                case PhysicsPartShape.Box:
                    for (int k = 0; k < 3; k++)
                    {
                        // The face toward the sun on each axis.
                        float half = k == 0 ? node.Hx : k == 1 ? node.Hy : node.Hz, sign = h[k] >= 0f ? half : -half;
                        int p = (k + 1) % 3, q = (k + 2) % 3;
                        float hp = p == 0 ? node.Hx : p == 1 ? node.Hy : node.Hz, hq = q == 0 ? node.Hx : q == 1 ? node.Hy : node.Hz;
                        Face(ca + (a[k] * sign), cb + (b[k] * sign), ch + (h[k] * sign), a[p] * hp, b[p] * hp, h[p] * hp, a[q] * hq, b[q] * hq, h[q] * hq, id);
                    }

                    break;
                case PhysicsPartShape.Roof:
                {
                    // The eaves' four corners and the ridge's two.
                    Span<float> x = stackalloc float[6] { -1f, 1f, 0f, -1f, 1f, 0f }, y = stackalloc float[6] { -1f, -1f, 1f, -1f, -1f, 1f }, z = stackalloc float[6] { -1f, -1f, -1f, 1f, 1f, 1f };
                    for (int k = 0; k < 6; k++)
                    {
                        float px = x[k] * node.Hx, py = y[k] * node.Hy, pz = z[k] * node.Hz;
                        _pa[k] = ca + (a[0] * px) + (a[1] * py) + (a[2] * pz);
                        _pb[k] = cb + (b[0] * px) + (b[1] * py) + (b[2] * pz);
                        _ph[k] = ch + (h[0] * px) + (h[1] * py) + (h[2] * pz);
                    }

                    ReadOnlySpan<byte> faces = stackalloc byte[24] { 0, 1, 2, 3, 4, 5, 0, 1, 4, 0, 4, 3, 0, 2, 5, 0, 5, 3, 1, 2, 5, 1, 5, 4 };
                    for (int k = 0; k < faces.Length; k += 3)
                    {
                        Triangle(faces[k], faces[k + 1], faces[k + 2], id);
                    }

                    break;
                }

                default:
                    Turned(ref node, ca, cb, ch, a, b, h, id);
                    break;
            }
        }

        private void Turned(ref VolumeRenderer.Node node, float ca, float cb, float ch, Span<float> a, Span<float> b, Span<float> h, int id)
        {
            int rings = node.Profile?.Count ?? 2;
            for (int i = 0; i < rings; i++)
            {
                float y = node.Hy * (node.Profile?.Y(i) ?? (i == 0 ? -1f : 1f)), r = node.Hx * (node.Profile?.Radius(i) ?? (i == 0 ? node.Foot : 1f));
                for (int j = 0; j < Round; j++)
                {
                    int at = (i * Round) + j;
                    float px = r * RoundCos[j], pz = r * RoundSin[j];
                    _pa[at] = ca + (a[0] * px) + (a[1] * y) + (a[2] * pz);
                    _pb[at] = cb + (b[0] * px) + (b[1] * y) + (b[2] * pz);
                    _ph[at] = ch + (h[0] * px) + (h[1] * y) + (h[2] * pz);
                }
            }

            for (int i = 0; i + 1 < rings; i++)
            {
                for (int j = 0; j < Round; j++)
                {
                    int n = (j + 1) % Round, p = (i * Round) + j, q = (i * Round) + n;
                    if ((RoundCos[j] + RoundCos[n]) * h[0] + ((RoundSin[j] + RoundSin[n]) * h[2]) < -0.35f)
                    {
                        // Turned well away from the sun: what faces it covers it.
                        continue;
                    }

                    Triangle(p, q, q + Round, id);
                    Triangle(p, q + Round, p + Round, id);
                }
            }

            int cap = h[1] >= 0f ? (rings - 1) * Round : 0;
            for (int j = 1; j + 1 < Round; j++)
            {
                Triangle(cap, cap + j, cap + j + 1, id);
            }
        }

        private void Ball(float ca, float cb, float ch, Span<float> a, Span<float> b, Span<float> h, float hx, float hy, float hz, int id)
        {
            // |s·p + t·q + k·r| = 1 over the ball's own shares of its axes; the texel steps are p and q, r toward the sun.
            Span<float> half = stackalloc float[3] { hx, hy, hz };
            float pp = 0f, qq = 0f, rr = 0f, pq = 0f, pr = 0f, qr = 0f, wide = 0f, tall = 0f;
            for (int k = 0; k < 3; k++)
            {
                float p = a[k] * Texel * Texel / half[k], q = b[k] * Texel * Texel / half[k], r = h[k] / half[k];
                pp += p * p;
                qq += q * q;
                rr += r * r;
                pq += p * q;
                pr += p * r;
                qr += q * r;
                wide += a[k] * half[k] * a[k] * half[k];
                tall += b[k] * half[k] * b[k] * half[k];
            }

            wide = MathF.Sqrt(wide);
            tall = MathF.Sqrt(tall);
            int a0 = Math.Max(0, (int)MathF.Ceiling(ca - wide)), a1 = Math.Min(W - 1, (int)(ca + wide)), b0 = Math.Max(0, (int)MathF.Ceiling(cb - tall)), b1 = Math.Min(H - 1, (int)(cb + tall));
            for (int j = b0; j <= b1; j++)
            {
                float t = j - cb;
                for (int i = a0; i <= a1; i++)
                {
                    float s = i - ca, half2 = (s * pr) + (t * qr), c = (s * s * pp) + (t * t * qq) + (2f * s * t * pq) - 1f, d = (half2 * half2) - (rr * c);
                    if (d >= 0f)
                    {
                        Put((j * W) + i, ch + ((MathF.Sqrt(d) - half2) / rr), id);
                    }
                }
            }
        }

        /// <summary>A box's face: its middle and its two half sides on the sun's picture.</summary>
        private void Face(float ca, float cb, float ch, float pa, float pb, float ph, float qa, float qb, float qh, int id)
        {
            float det = (pa * qb) - (qa * pb);
            if (Math.Abs(det) < 0.02f)
            {
                return;
            }

            float wide = Math.Abs(pa) + Math.Abs(qa), tall = Math.Abs(pb) + Math.Abs(qb), inv = 1f / det;
            int a0 = Math.Max(0, (int)MathF.Ceiling(ca - wide)), a1 = Math.Min(W - 1, (int)(ca + wide)), b0 = Math.Max(0, (int)MathF.Ceiling(cb - tall)), b1 = Math.Min(H - 1, (int)(cb + tall));
            for (int j = b0; j <= b1; j++)
            {
                float t = j - cb;
                for (int i = a0; i <= a1; i++)
                {
                    float s = i - ca, u = ((s * qb) - (qa * t)) * inv, v = ((pa * t) - (s * pb)) * inv;
                    if (u >= -1f && u <= 1f && v >= -1f && v <= 1f)
                    {
                        Put((j * W) + i, ch + (u * ph) + (v * qh), id);
                    }
                }
            }
        }

        private void Triangle(int p, int q, int r, int id)
        {
            float ax = _pa[p], ay = _pb[p], bx = _pa[q] - ax, by = _pb[q] - ay, cx = _pa[r] - ax, cy = _pb[r] - ay, det = (bx * cy) - (cx * by);
            if (Math.Abs(det) < 0.02f)
            {
                return;
            }

            float hb = _ph[q] - _ph[p], hc = _ph[r] - _ph[p], inv = 1f / det;
            int a0 = Math.Max(0, (int)MathF.Ceiling(ax + Math.Min(0f, Math.Min(bx, cx)))), a1 = Math.Min(W - 1, (int)(ax + Math.Max(0f, Math.Max(bx, cx))));
            int b0 = Math.Max(0, (int)MathF.Ceiling(ay + Math.Min(0f, Math.Min(by, cy)))), b1 = Math.Min(H - 1, (int)(ay + Math.Max(0f, Math.Max(by, cy))));
            for (int j = b0; j <= b1; j++)
            {
                float t = j - ay;
                for (int i = a0; i <= a1; i++)
                {
                    float s = i - ax, u = ((s * cy) - (cx * t)) * inv, v = ((bx * t) - (s * by)) * inv;
                    if (u >= -1e-3f && v >= -1e-3f && u + v <= 1.001f)
                    {
                        Put((j * W) + i, _ph[p] + (u * hb) + (v * hc), id);
                    }
                }
            }
        }

        private void Put(int at, float h, int id)
        {
            if (_who[at] == id)
            {
                _near[at] = Math.Max(_near[at], h);
            }
            else if (h > _near[at])
            {
                _next[at] = _near[at];
                _whoNext[at] = _who[at];
                _near[at] = h;
                _who[at] = (short)id;
            }
            else if (h > _next[at])
            {
                _next[at] = h;
                _whoNext[at] = (short)id;
            }
        }

        // ---- What is in the shade ----

        /// <summary>
        /// How much of the sun is kept from a point of the picture (0 none, 1 all) by what is nearer the sun than it by more than
        /// <paramref name="bias"/> cells and is not thing <paramref name="own"/>, asked over <paramref name="soft"/> texels each way.
        /// </summary>
        public float Shade(float a, float b, float h, int own, float soft, float bias)
        {
            int a0 = (int)MathF.Ceiling(a - soft), a1 = (int)MathF.Floor(a + soft), b0 = (int)MathF.Ceiling(b - soft), b1 = (int)MathF.Floor(b + soft);
            if (a0 < 0 || b0 < 0 || a1 >= W || b1 >= H)
            {
                return 0f;
            }

            // A wide patch is asked at every other texel: its weights are as smooth.
            float sum = 0f, all = 0f, over = h + bias;
            int step = soft > 3.2f ? 2 : 1;
            for (int j = b0; j <= b1; j += step)
            {
                float wb = soft - Math.Abs(j - b);
                int row = j * W;
                for (int i = a0; i <= a1; i += step)
                {
                    float w = wb * (soft - Math.Abs(i - a));
                    all += w;
                    int at = row + i, who = _who[at];
                    if (who < 0)
                    {
                        continue;
                    }

                    if (who != own)
                    {
                        sum += _near[at] > over ? w * _shown[who] : 0f;
                    }
                    else if (_next[at] > over)
                    {
                        sum += w * _shown[_whoNext[at]];
                    }
                }
            }

            return all > 0f ? sum / all : 0f;
        }

        /// <summary>
        /// The same for the ground: the higher over it what keeps the sun away, the softer its shadow's edge (a can lying there throws a
        /// crisp one, the table a melting one).
        /// </summary>
        public float Softly(float a, float b, float h)
        {
            const int Wide = 6;
            int ia = (int)a, ib = (int)b;
            if (ia < Wide || ib < Wide || ia >= W - Wide || ib >= H - Wide)
            {
                return 0f;
            }

            float gap = 0f;
            int found = 0;
            for (int j = -Wide; j <= Wide; j += 3)
            {
                int row = (ib + j) * W;
                for (int i = -Wide; i <= Wide; i += 3)
                {
                    int at = row + ia + i;
                    if (_who[at] >= 0 && _near[at] > h + 0.02f)
                    {
                        gap += _near[at] - h;
                        found++;
                    }
                }
            }

            return found == 0 ? 0f : Shade(a, b, h, Ground, Math.Min(Wide, 2.7f + (1.5f * gap / found)), 0.02f);
        }

        /// <summary><see cref="Seen"/>'s number for a thing nothing stands before.</summary>
        public const int Unshaded = 17;

        /// <summary>
        /// A number for what stands between the sun and thing <paramref name="own"/> (its solids' box on the picture, its farthest
        /// point from the sun <paramref name="low"/>): the same number, the same shadows on it, to a hair.
        /// </summary>
        public int Seen(float a0, float a1, float b0, float b1, float low, int own)
        {
            int i0 = Math.Max(0, (int)a0 - 4), i1 = Math.Min(W - 1, (int)a1 + 5), j0 = Math.Max(0, (int)b0 - 4), j1 = Math.Min(H - 1, (int)b1 + 5), key = Unshaded;
            unchecked
            {
                for (int j = j0; j <= j1; j++)
                {
                    int row = j * W;
                    for (int i = i0; i <= i1; i++)
                    {
                        int at = row + i, who = _who[at];
                        if (who < 0)
                        {
                            continue;
                        }

                        float h = _near[at];
                        if (who == own)
                        {
                            h = _next[at];
                            who = _whoNext[at];
                        }

                        if (who >= 0 && h > low)
                        {
                            key = (key * 31) + (at * 7) + (int)((h - low) * 24f) + ((int)(_shown[who] * 16f) << 9);
                        }
                    }
                }
            }

            return key;
        }

        /// <summary>A thing's box on the picture: its solids' extents along the picture's axes (cells) as texels.</summary>
        public static void Box(ref VolumeRenderer.Node node, ref float a0, ref float a1, ref float b0, ref float b1, ref float low)
        {
            node.Extent(Ax, 0f, Az, out float l, out float h);
            a0 = Math.Min(a0, (l - A0) / Texel);
            a1 = Math.Max(a1, (h - A0) / Texel);
            node.Extent(Bx, By, Bz, out l, out h);
            b0 = Math.Min(b0, (l - B0) / Texel);
            b1 = Math.Max(b1, (h - B0) / Texel);
            node.Extent(Lx, Ly, Lz, out l, out _);
            low = Math.Min(low, l);
        }
    }
}
