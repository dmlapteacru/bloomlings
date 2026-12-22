using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The building set's own parts (the owner's word of 2026-12-22: things that stack logically): a block whose sides lie sunk in
    /// thick rounded frames, and an emblem raised on a flat or a round side. Big plain shapes in the light, so a wall of them
    /// reads small.
    /// </summary>
    public sealed partial class VolumeModelBuilder
    {
        /// <summary>
        /// A block round the frame's middle: its edges rounded by <paramref name="round"/>, each side a frame <paramref name="frame"/>
        /// cells broad round a panel sunk <paramref name="sunk"/> cells into it (0: an even side), each side showing its region whole.
        /// The panel's long way is cut every <paramref name="grid"/> cells, so it carries its neighbours' shade.
        /// </summary>
        public void Coffer(float width, float height, float depth, float round, float frame, float sunk, in VolumeFaces faces, float grid = 0.3f)
        {
            const float Slope = 0.9f;
            float hx = width / 2f, hy = height / 2f, hz = depth / 2f;
            VolumePaint keep = _paint;
            Begin();

            // The panels of every side first: a frame may stand before a part of its own panel, never the other way round.
            var starts = new int[6];
            for (int step = 0; step < 12; step++)
            {
                int f = step % 6, pass = step / 6;
                if (step == 6 && sunk > 0f)
                {
                    // The frames are a part of their own: what stands in a panel comes between.
                    End();
                    Begin();
                }

                _paint = faces[f];
                int a = f / 2, b = (a + 1) % 3, c = (a + 2) % 3;
                float sign = (f & 1) == 0 ? -1f : 1f, ha = Half(a), hb = Half(b), hc = Half(c);
                (float At, int Level)[] us = Lines(hb), vs = Lines(hc);
                int start = pass == 0 ? starts[f] = _m.Vertices : starts[f];
                for (int i = 0; i < us.Length && pass == 0; i++)
                {
                    for (int j = 0; j < vs.Length; j++)
                    {
                        // 0 on the block's edge, 1 where the frame begins, 2 where it ends, 3 on the panel.
                        (float u, int lu) = us[i];
                        (float v, int lv) = vs[j];
                        int level = Math.Min(lu, lv);
                        float along = level == 3 ? ha - sunk : ha, nu = 0f, nv = 0f, na = 1f;
                        if (level == 0)
                        {
                            // The rounding's middle: between this side and the next, at a corner between three.
                            float cut = (lu == 0 && lv == 0 ? 0.423f : 0.293f) * round;
                            along = ha - cut;
                            u = lu == 0 ? Math.Sign(u) * (hb - cut) : u;
                            v = lv == 0 ? Math.Sign(v) * (hc - cut) : v;
                            nu = lu == 0 ? Math.Sign(u) : 0f;
                            nv = lv == 0 ? Math.Sign(v) : 0f;
                        }
                        else if (level >= 2 && sunk > 0f)
                        {
                            // The slope into the panel looks toward its middle.
                            float lean = level == 2 ? 0.5f : 0.34f;
                            nu = lu == level && (level == 2 || Edge(us, i)) ? -Math.Sign(u) * lean : 0f;
                            nv = lv == level && (level == 2 || Edge(vs, j)) ? -Math.Sign(v) * lean : 0f;
                        }

                        float px = 0f, py = 0f, pz = 0f, nx = 0f, ny = 0f, nz = 0f;
                        Set(ref px, ref py, ref pz, a, sign * along);
                        Set(ref px, ref py, ref pz, b, u);
                        Set(ref px, ref py, ref pz, c, v);
                        Set(ref nx, ref ny, ref nz, a, sign * na);
                        Set(ref nx, ref ny, ref nz, b, nu);
                        Set(ref nx, ref ny, ref nz, c, nv);
                        (float s, float t) = f switch
                        {
                            0 => (0.5f - (pz / hz / 2f), 0.5f - (py / hy / 2f)),
                            1 => (0.5f + (pz / hz / 2f), 0.5f - (py / hy / 2f)),
                            2 => (0.5f + (px / hx / 2f), 0.5f + (pz / hz / 2f)),
                            3 => (0.5f + (px / hx / 2f), 0.5f - (pz / hz / 2f)),
                            4 => (0.5f + (px / hx / 2f), 0.5f - (py / hy / 2f)),
                            _ => (0.5f - (px / hx / 2f), 0.5f - (py / hy / 2f)),
                        };
                        V(px, py, pz, nx, ny, nz, s, t);
                    }
                }

                for (int i = 0; i < us.Length - 1; i++)
                {
                    for (int j = 0; j < vs.Length - 1; j++)
                    {
                        int v0 = start + (i * vs.Length) + j, v1 = v0 + vs.Length;
                        bool panel = sunk > 0f && Math.Min(us[i].Level, us[i + 1].Level) >= 2 && Math.Min(vs[j].Level, vs[j + 1].Level) >= 2;
                        if (panel != (pass == 0))
                        {
                            continue;
                        }

                        // A panel's corner folds along its mitre. All of the recess is seen when its side is, and hidden by the
                        // frame drawn after it where it lies behind: a slope that looks out past an edge is not.
                        int first = _m.Triangles;
                        int at = Math.Min(us[i].Level, vs[j].Level) + Math.Min(us[i + 1].Level, vs[j + 1].Level), other = Math.Min(us[i + 1].Level, vs[j].Level) + Math.Min(us[i].Level, vs[j + 1].Level);
                        if (at >= other)
                        {
                            Tri(v0, v1, v1 + 1);
                            Tri(v0, v1 + 1, v0 + 1);
                        }
                        else
                        {
                            Tri(v0, v1, v0 + 1);
                            Tri(v1, v1 + 1, v0 + 1);
                        }

                        for (int t = first; t < _m.Triangles && panel; t++)
                        {
                            Along(_f, a == 0 ? sign : 0f, a == 1 ? sign : 0f, a == 2 ? sign : 0f, out _m.Fx[t], out _m.Fy[t], out _m.Fz[t]);
                        }
                    }
                }
            }

            End();
            _paint = keep;

            float Half(int axis) => axis == 0 ? hx : axis == 1 ? hy : hz;

            static bool Edge((float At, int Level)[] lines, int i) => lines[i - 1].Level == 2 || lines[i + 1].Level == 2;

            (float, int)[] Lines(float h)
            {
                float rim = h - round, inner = rim - frame, panel = inner - (sunk * Slope);
                int cuts = sunk > 0f ? Math.Max(1, (int)Math.Ceiling(2f * panel / grid)) : Math.Max(1, (int)Math.Ceiling(2f * rim / grid));
                if (sunk <= 0f)
                {
                    var plain = new (float, int)[cuts + 3];
                    plain[0] = (-h, 0);
                    plain[cuts + 2] = (h, 0);
                    for (int i = 0; i <= cuts; i++)
                    {
                        plain[i + 1] = (-rim + (2f * rim * i / cuts), 1);
                    }

                    return plain;
                }

                var lines = new (float, int)[cuts + 7];
                (lines[0], lines[1], lines[2]) = ((-h, 0), (-rim, 1), (-inner, 2));
                (lines[cuts + 4], lines[cuts + 5], lines[cuts + 6]) = ((inner, 2), (rim, 1), (h, 0));
                for (int i = 0; i <= cuts; i++)
                {
                    lines[i + 3] = (-panel + (2f * panel * i / cuts), 3);
                }

                return lines;
            }
        }

        /// <summary>
        /// An emblem raised on a side facing −z: its <paramref name="outline"/> (x, y pairs, y up, every point seen from its middle)
        /// <paramref name="scale"/> cells a unit, its middle at the frame's origin, standing <paramref name="high"/> cells off the
        /// side, its edge a slope <paramref name="slope"/> cells broad, its top hardly domed; its region lies over the outline's box.
        /// With <paramref name="radiusAt"/> the side is a turned body's round the frame's y axis: its radius at a height, and the
        /// emblem bends with it.
        /// </summary>
        public void Emblem(float[] outline, float scale, float high, float slope, VolumePaint paint, Func<float, float>? radiusAt = null)
        {
            int n = outline.Length / 2;
            float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
            for (int i = 0; i < n; i++)
            {
                (minX, maxX) = (Math.Min(minX, outline[i * 2]), Math.Max(maxX, outline[i * 2]));
                (minY, maxY) = (Math.Min(minY, outline[(i * 2) + 1]), Math.Max(maxY, outline[(i * 2) + 1]));
            }

            VolumePaint keep = _paint;
            _paint = paint;
            Begin();
            int middle = Put(0f, 0f, high, 0f, 0f, 1f), start = _m.Vertices;
            for (int ring = 0; ring < 3; ring++)
            {
                float inset = ring * slope / 2f, lift = ring == 0 ? 0f : ring == 1 ? 0.72f * high : high, side = ring == 0 ? 1.1f : ring == 1 ? 0.72f : 0.16f;
                for (int i = 0; i < n; i++)
                {
                    int p = (i + n - 1) % n, q = (i + 1) % n;
                    float x = outline[i * 2] * scale, y = outline[(i * 2) + 1] * scale;
                    float ax = x - (outline[p * 2] * scale), ay = y - (outline[(p * 2) + 1] * scale), bx = (outline[q * 2] * scale) - x, by = (outline[(q * 2) + 1] * scale) - y;
                    float al = MathF.Sqrt((ax * ax) + (ay * ay)), bl = MathF.Sqrt((bx * bx) + (by * by));

                    // Outward between its two sides (the outline runs counter-clockwise).
                    float ox = (ay / al) + (by / bl), oy = -(ax / al) - (bx / bl), ol = Math.Max(1e-4f, MathF.Sqrt((ox * ox) + (oy * oy)));
                    ox /= ol;
                    oy /= ol;
                    Put(x - (ox * inset), y - (oy * inset), lift, ox * side, oy * side, 1f);
                }
            }

            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n;
                Quad(start + i, start + j, start + n + j, start + n + i);
                Quad(start + n + i, start + n + j, start + (2 * n) + j, start + (2 * n) + i);
                Tri(start + (2 * n) + i, start + (2 * n) + j, middle);
            }

            // On a flat side it is seen when the side is: its slopes never look past the block's edge.
            for (int t = _pieceFrom; t < _m.Triangles && radiusAt == null; t++)
            {
                Along(_f, 0f, 0f, -1f, out _m.Fx[t], out _m.Fy[t], out _m.Fz[t]);
            }

            End();
            _paint = keep;

            int Put(float x, float y, float lift, float nx, float ny, float nz)
            {
                float s = ((x / scale) - minX) / (maxX - minX), t = (maxY - (y / scale)) / (maxY - minY);
                if (radiusAt == null)
                {
                    return V(x, y, -lift, nx, ny, -nz, s, t);
                }

                // As far round the body as it is across.
                float r = radiusAt(y), a = x / r, sin = MathF.Sin(a), cos = MathF.Cos(a);
                return V((r + lift) * sin, y, -(r + lift) * cos, (nx * cos) + (nz * sin), ny, -(nz * cos) + (nx * sin), s, t);
            }
        }

        /// <summary>A flat picture <paramref name="width"/> by <paramref name="height"/> facing −z round the frame's origin (cracks laid over a side: its region mostly clear).</summary>
        public void Patch(float width, float height, VolumePaint paint)
        {
            VolumePaint keep = _paint;
            _paint = paint;
            Begin();
            int a = V(-width / 2f, height / 2f, 0f, 0f, 0f, -1f, 0f, 0f), b = V(width / 2f, height / 2f, 0f, 0f, 0f, -1f, 1f, 0f);
            int c = V(width / 2f, -height / 2f, 0f, 0f, 0f, -1f, 1f, 1f), d = V(-width / 2f, -height / 2f, 0f, 0f, 0f, -1f, 0f, 1f);
            Quad(a, b, c, d);
            End();
            _paint = keep;
        }
    }
}
