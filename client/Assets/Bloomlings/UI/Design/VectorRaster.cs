using System;
using System.Collections.Generic;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The kit's engine-free vector raster (<see cref="IVectorCanvas"/>): it draws a vector look into straight-alpha RGBA bytes,
    /// as <see cref="UiRaster"/>'s pictures are, so the phone's painter and Unity (<c>ProceduralSprites.Picture</c>) show a
    /// look drawn once for Skia in the preview. Shapes are flattened to polygons (<see cref="Tolerance"/> pixels) and filled with
    /// the non-zero rule by <see cref="SubRows"/> sub-scanlines a pixel row with exact horizontal coverage; strokes become
    /// outlines with round caps and joins (Skia's stroker: the outer side round, the inner side through the vertex); blurs are
    /// Skia's (a Gaussian below a sigma of 2, else three box passes of the SVG window); gradients interpolate in straight colour
    /// and clamp; layers and colours are premultiplied floats. Big draws spread their rows over the cores
    /// (<see cref="UiRaster.Rows"/>): each row is computed alone, so the bytes are the same on one thread or many.
    /// </summary>
    public sealed class VectorRaster : IVectorCanvas
    {
        /// <summary>The largest distance (device pixels) a flattened curve strays from the curve.</summary>
        public const float Tolerance = 0.1f;

        /// <summary>Sub-scanlines a pixel row: the vertical steps of an edge's coverage.</summary>
        public const int SubRows = 16;

        private readonly int _w;
        private readonly int _h;
        private readonly List<State> _stack = new List<State>();
        private readonly Stack<float[]> _layerPool = new Stack<float[]>();
        private readonly Stack<float[]> _clipPool = new Stack<float[]>();
        private float[] _mask = new float[4096];
        private float[] _orig = new float[0];
        private float[] _blurTmp = new float[0];
        private Matrix _m;
        private Clip? _clip;
        private Layer _target;

        /// <summary>
        /// A transparent raster of <paramref name="width"/> × <paramref name="height"/> pixels whose top left pixel's corner is the
        /// drawing's point (<paramref name="originX"/>, <paramref name="originY"/>), <paramref name="scale"/> pixels a unit.
        /// </summary>
        public VectorRaster(int width, int height, float originX = 0f, float originY = 0f, float scale = 1f)
        {
            if (width < 1 || height < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(width), "A raster needs at least one pixel.");
            }

            _w = width;
            _h = height;
            Base = new Matrix(scale, 0f, 0f, scale, -originX * scale, -originY * scale);
            _m = Base;
            _target = new Layer(new float[width * height * 4]);
        }

        public int Width => _w;

        public int Height => _h;

        private Matrix Base { get; }

        /// <summary>The pixels in straight alpha (RGBA bytes, rows from the top), as <see cref="UiRaster"/>'s pictures.</summary>
        public byte[] ToRgba()
        {
            var bytes = new byte[_w * _h * 4];
            float[] px = _target.Px;
            for (int i = 0; i < _w * _h; i++)
            {
                int o = i * 4;
                float a = px[o + 3];
                if (a <= 0f)
                {
                    continue;
                }

                float inv = a >= 1f ? 1f : 1f / a;
                bytes[o] = Byte(px[o] * inv);
                bytes[o + 1] = Byte(px[o + 1] * inv);
                bytes[o + 2] = Byte(px[o + 2] * inv);
                bytes[o + 3] = Byte(a);
            }

            return bytes;
        }

        /// <summary>The pixels premultiplied (RGBA bytes), as a Skia surface keeps them.</summary>
        public byte[] ToPremultipliedRgba()
        {
            var bytes = new byte[_w * _h * 4];
            float[] px = _target.Px;
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = Byte(px[i]);
            }

            return bytes;
        }

        /// <summary>Clears every pixel (only with nothing saved).</summary>
        public void Clear()
        {
            if (_stack.Count != 0)
            {
                throw new InvalidOperationException("Clear needs every save restored.");
            }

            Array.Clear(_target.Px, 0, _target.Px.Length);
            _target.Reset();
        }

        // ------------------------------------------------------------------------------------------------ state

        public void Save() => _stack.Add(new State(_m, _clip, null, 1f));

        public void SaveLayer() => PushLayer(1f);

        public void SaveLayer(float alpha) => PushLayer((byte)(255 * Clamp01(alpha)) / 255f);

        private void PushLayer(float alpha)
        {
            _stack.Add(new State(_m, _clip, _target, alpha));
            float[] px = _layerPool.Count > 0 ? _layerPool.Pop() : new float[_w * _h * 4];
            _target = new Layer(px);
        }

        public void Restore()
        {
            if (_stack.Count == 0)
            {
                throw new InvalidOperationException("Restore without a save.");
            }

            State s = _stack[_stack.Count - 1];
            _stack.RemoveAt(_stack.Count - 1);
            if (_clip != null && _clip != s.Clip && _clip.Owned)
            {
                _clipPool.Push(_clip.Cov);
            }

            _clip = s.Clip;
            _m = s.M;
            if (s.Parent != null)
            {
                Layer layer = _target;
                _target = s.Parent;
                if (!layer.Empty)
                {
                    DrawLayer(layer, s.Alpha);
                    for (int y = layer.Y0; y < layer.Y1; y++)
                    {
                        Array.Clear(layer.Px, ((y * _w) + layer.X0) * 4, (layer.X1 - layer.X0) * 4);
                    }
                }

                _layerPool.Push(layer.Px);
            }
        }

        public void Translate(float dx, float dy) => _m = _m.Times(new Matrix(1f, 0f, 0f, 1f, dx, dy));

        public void Rotate(float degrees)
        {
            double a = degrees * Math.PI / 180.0;
            float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
            _m = _m.Times(new Matrix(c, s, -s, c, 0f, 0f));
        }

        public void Rotate(float degrees, float px, float py)
        {
            Translate(px, py);
            Rotate(degrees);
            Translate(-px, -py);
        }

        public void Scale(float sx, float sy) => _m = _m.Times(new Matrix(sx, 0f, 0f, sy, 0f, 0f));

        public void Scale(float sx, float sy, float px, float py)
        {
            Translate(px, py);
            Scale(sx, sy);
            Translate(-px, -py);
        }

        public void ClipPath(VPath path)
        {
            var edges = new EdgeList();
            AddFill(path, _m, edges);
            int x0 = 0, y0 = 0, x1 = 0, y1 = 0;
            Clip? old = _clip;
            float[] cov = _clipPool.Count > 0 ? _clipPool.Pop() : new float[_w * _h];
            if (edges.Bounds(_w, _h, 0, out x0, out y0, out x1, out y1))
            {
                if (old != null)
                {
                    x0 = Math.Max(x0, old.X0);
                    y0 = Math.Max(y0, old.Y0);
                    x1 = Math.Min(x1, old.X1);
                    y1 = Math.Min(y1, old.Y1);
                }
            }
            else
            {
                x1 = x0;
                y1 = y0;
            }

            if (x1 > x0 && y1 > y0)
            {
                int mw = x1 - x0, mh = y1 - y0;
                float[] mask = Coverage(edges, x0, y0, mw, mh);
                for (int y = 0; y < mh; y++)
                {
                    int row = ((y + y0) * _w) + x0;
                    for (int x = 0; x < mw; x++)
                    {
                        float c = mask[(y * mw) + x];
                        cov[row + x] = old != null ? c * old.Cov[row + x] : c;
                    }
                }
            }

            _clip = new Clip(cov, x0, y0, Math.Max(x0, x1), Math.Max(y0, y1), true);
        }

        // ------------------------------------------------------------------------------------------------ draws

        public void DrawPath(VPath path, VPaint paint)
        {
            var edges = new EdgeList();
            if (paint.Stroke)
            {
                AddStroke(path, _m, paint.Width, edges);
            }
            else
            {
                AddFill(path, _m, edges);
            }

            Paint(edges, paint, null);
        }

        public void DrawCircle(float x, float y, float r, VPaint paint) => DrawPath(new VPath().AddCircle(x, y, r), paint);

        public void DrawOval(float l, float t, float r, float b, VPaint paint) => DrawPath(new VPath().AddOval(l, t, r, b), paint);

        public void DrawRect(float l, float t, float r, float b, VPaint paint) =>
            DrawPath(new VPath().MoveTo(l, t).LineTo(r, t).LineTo(r, b).LineTo(l, b).Close(), paint);

        public void DrawLine(float x0, float y0, float x1, float y1, VPaint paint)
        {
            var edges = new EdgeList();
            var line = new Contour();
            line.Add(x0, y0);
            line.Add(x1, y1);
            StrokeContour(line, _m, Math.Max(0f, paint.Width) / 2f, edges);
            Paint(edges, paint, null);
        }

        public void DrawArc(float l, float t, float r, float b, float start, float sweep, VPaint paint)
        {
            var edges = new EdgeList();
            float tol = Tolerance / _m.Scale;
            Contour arc = ArcContour(l, t, r, b, start, sweep, tol);
            if (paint.Stroke)
            {
                StrokeContour(arc, _m, paint.Width / 2f, edges);
            }
            else
            {
                AddContour(arc, _m, edges, false);
            }

            Paint(edges, paint, null);
        }

        public void DrawImage(RgbaImage image, float l, float t, float r, float b, float alpha, bool mipmaps)
        {
            if (alpha <= 0f || r <= l || b <= t)
            {
                return;
            }

            var edges = new EdgeList();
            AddFill(new VPath().MoveTo(l, t).LineTo(r, t).LineTo(r, b).LineTo(l, b).Close(), _m, edges);
            Paint(edges, new VPaint(), new ImageSource(image, l, t, r, b, mipmaps, _m, Clamp01(alpha)));
        }

        // ------------------------------------------------------------------------------------------------ painting

        private void Paint(EdgeList edges, VPaint paint, ImageSource? image)
        {
            float sigma = paint.Blur == VBlur.None ? 0f : paint.Sigma * _m.SigmaScale;
            bool blur = sigma >= 0.05f;
            int margin = blur ? (int)Math.Ceiling(sigma * 3f) + 2 : 0;
            if (!edges.Bounds(_w, _h, margin, out int x0, out int y0, out int x1, out int y1))
            {
                return;
            }

            // What can show: the raster (and the clip), and for a blur what lies within its reach of it.
            int vx0 = 0, vy0 = 0, vx1 = _w, vy1 = _h;
            if (_clip != null)
            {
                vx0 = _clip.X0;
                vy0 = _clip.Y0;
                vx1 = _clip.X1;
                vy1 = _clip.Y1;
            }

            x0 = Math.Max(x0, vx0 - margin);
            y0 = Math.Max(y0, vy0 - margin);
            x1 = Math.Min(x1, vx1 + margin);
            y1 = Math.Min(y1, vy1 + margin);
            if (x1 <= x0 || y1 <= y0)
            {
                return;
            }

            int mw = x1 - x0, mh = y1 - y0;
            float[] mask = Coverage(edges, x0, y0, mw, mh);
            if (blur)
            {
                float[]? orig = null;
                if (paint.Blur == VBlur.Outer)
                {
                    if (_orig.Length < mw * mh)
                    {
                        _orig = new float[mw * mh];
                    }

                    orig = _orig;
                    Array.Copy(mask, orig, mw * mh);
                }

                BlurMask(mask, mw, mh, sigma, ref _blurTmp);
                if (orig != null)
                {
                    for (int i = 0; i < mw * mh; i++)
                    {
                        mask[i] *= 1f - orig[i];
                    }
                }
            }

            // Only what can show is painted.
            int cx0 = Math.Max(x0, vx0), cy0 = Math.Max(y0, vy0), cx1 = Math.Min(x1, vx1), cy1 = Math.Min(y1, vy1);
            if (cx1 <= cx0 || cy1 <= cy0)
            {
                return;
            }

            Source src = image ?? (paint.Shader != null ? new GradientSource(paint.Shader, paint.Color.A / 255f, _m) : (Source)new SolidSource(paint.Color));
            Composite(mask, x0, y0, mw, cx0, cy0, cx1, cy1, src, paint.Blend, _target, 1f);
        }

        /// <summary>Blends a coverage mask's pixels of the source into a layer, within (cx0, cy0)–(cx1, cy1), through the clip.</summary>
        private void Composite(float[] mask, int mx, int my, int mw, int cx0, int cy0, int cx1, int cy1, Source src, VBlend blend, Layer target, float alpha)
        {
            Clip? clip = _clip;
            float[] px = target.Px;
            int w = _w;
            target.Include(cx0, cy0, cx1, cy1);
            UiRaster.Rows(cx1 - cx0, cy1 - cy0, r =>
            {
                int y = cy0 + r;
                int n = cx1 - cx0;

                // The row's coverage through the clip, and its first and last covered pixels.
                float[] cov = Scratch.Cov(n);
                int first = -1, last = -1;
                int mrow = ((y - my) * mw) + (cx0 - mx);
                int crow = (y * w) + cx0;
                for (int i = 0; i < n; i++)
                {
                    float c = mask[mrow + i] * alpha;
                    if (clip != null)
                    {
                        c *= clip.Cov[crow + i];
                    }

                    cov[i] = c;
                    if (c > 0f)
                    {
                        if (first < 0)
                        {
                            first = i;
                        }

                        last = i;
                    }
                }

                if (first < 0)
                {
                    return;
                }

                float[] color = Scratch.Color(4);
                bool solid = src.Solid;
                if (solid)
                {
                    src.At(0, 0, color);
                }

                int o = (crow + first) * 4;
                for (int i = first; i <= last; i++, o += 4)
                {
                    float c = cov[i];
                    if (c <= 0f)
                    {
                        continue;
                    }

                    if (!solid)
                    {
                        src.At(cx0 + i, y, color);
                    }

                    float sa = color[3] * c;
                    if (sa <= 0f && blend != VBlend.Screen)
                    {
                        continue;
                    }

                    Blend(px, o, color[0] * c, color[1] * c, color[2] * c, sa, blend);
                }
            });
        }

        private static void Blend(float[] px, int o, float sr, float sg, float sb, float sa, VBlend blend)
        {
            float dr = px[o], dg = px[o + 1], db = px[o + 2], da = px[o + 3];
            switch (blend)
            {
                case VBlend.Screen:
                    px[o] = sr + dr - (sr * dr);
                    px[o + 1] = sg + dg - (sg * dg);
                    px[o + 2] = sb + db - (sb * db);
                    px[o + 3] = sa + da - (sa * da);
                    break;
                case VBlend.SrcATop:
                    px[o] = (sr * da) + (dr * (1f - sa));
                    px[o + 1] = (sg * da) + (dg * (1f - sa));
                    px[o + 2] = (sb * da) + (db * (1f - sa));
                    break;
                case VBlend.DstOut:
                    px[o] = dr * (1f - sa);
                    px[o + 1] = dg * (1f - sa);
                    px[o + 2] = db * (1f - sa);
                    px[o + 3] = da * (1f - sa);
                    break;
                default:
                    px[o] = sr + (dr * (1f - sa));
                    px[o + 1] = sg + (dg * (1f - sa));
                    px[o + 2] = sb + (db * (1f - sa));
                    px[o + 3] = sa + (da * (1f - sa));
                    break;
            }
        }

        /// <summary>A restored layer drawn over the layer under it at its alpha, through the clip in effect.</summary>
        private void DrawLayer(Layer layer, float alpha)
        {
            Clip? clip = _clip;
            float[] src = layer.Px;
            float[] dst = _target.Px;
            int w = _w;
            int x0 = layer.X0, y0 = layer.Y0, x1 = layer.X1, y1 = layer.Y1;
            if (clip != null)
            {
                x0 = Math.Max(x0, clip.X0);
                y0 = Math.Max(y0, clip.Y0);
                x1 = Math.Min(x1, clip.X1);
                y1 = Math.Min(y1, clip.Y1);
            }

            if (x1 <= x0 || y1 <= y0)
            {
                return;
            }

            _target.Include(x0, y0, x1, y1);
            UiRaster.Rows(x1 - x0, y1 - y0, r =>
            {
                int y = y0 + r;
                for (int x = x0; x < x1; x++)
                {
                    int o = ((y * w) + x) * 4;
                    float k = alpha * (clip != null ? clip.Cov[(y * w) + x] : 1f);
                    float sa = src[o + 3] * k;
                    if (sa <= 0f && src[o] <= 0f && src[o + 1] <= 0f && src[o + 2] <= 0f)
                    {
                        continue;
                    }

                    Blend(dst, o, src[o] * k, src[o + 1] * k, src[o + 2] * k, sa, VBlend.SrcOver);
                }
            });
        }

        // ------------------------------------------------------------------------------------------------ coverage

        /// <summary>The non-zero coverage (0–1) of the edges over the mw × mh pixels from (x0, y0).</summary>
        private float[] Coverage(EdgeList edges, int x0, int y0, int mw, int mh)
        {
            if (_mask.Length < mw * mh)
            {
                _mask = new float[Math.Max(mw * mh, _mask.Length * 3 / 2)];
            }

            float[] mask = _mask;
            Array.Clear(mask, 0, mw * mh);
            if (edges.Count == 0)
            {
                return mask;
            }

            // Each row's edges (an edge listed under every row it spans), so a row is worked out alone.
            var counts = new int[mh + 1];
            Edge[] es = edges.Items;
            int n = edges.Count;
            for (int i = 0; i < n; i++)
            {
                int r0 = Math.Max(0, (int)Math.Floor(es[i].Y0 - y0));
                int r1 = Math.Min(mh, (int)Math.Ceiling(es[i].Y1 - y0));
                for (int r = r0; r < r1; r++)
                {
                    counts[r + 1]++;
                }
            }

            for (int r = 0; r < mh; r++)
            {
                counts[r + 1] += counts[r];
            }

            var index = new int[counts[mh]];
            var fill = new int[mh];
            for (int i = 0; i < n; i++)
            {
                int r0 = Math.Max(0, (int)Math.Floor(es[i].Y0 - y0));
                int r1 = Math.Min(mh, (int)Math.Ceiling(es[i].Y1 - y0));
                for (int r = r0; r < r1; r++)
                {
                    index[counts[r] + fill[r]++] = i;
                }
            }

            UiRaster.Rows(mw, mh, r =>
            {
                int from = counts[r], to = counts[r + 1];
                if (to <= from)
                {
                    return;
                }

                // The row's extent: its edges' leftmost and rightmost reach.
                float minX = float.MaxValue, maxX = float.MinValue;
                for (int j = from; j < to; j++)
                {
                    ref Edge e = ref es[index[j]];
                    float ya = Math.Max(e.Y0, y0 + r), yb = Math.Min(e.Y1, y0 + r + 1);
                    float xa = e.X0 + ((ya - e.Y0) * e.Dxdy), xb = e.X0 + ((yb - e.Y0) * e.Dxdy);
                    minX = Math.Min(minX, Math.Min(xa, xb));
                    maxX = Math.Max(maxX, Math.Max(xa, xb));
                }

                int lo = Math.Max(0, (int)Math.Floor(minX - x0)), hi = Math.Min(mw, (int)Math.Ceiling(maxX - x0) + 1);
                float[] acc = Scratch.Acc(mw + 2);
                float[] delta = Scratch.Delta(mw + 2);
                Array.Clear(acc, 0, mw + 2);
                Array.Clear(delta, 0, mw + 2);
                float[] xs = Scratch.Xs(to - from);
                int[] ds = Scratch.Ds(to - from);
                const float weight = 1f / SubRows;
                for (int s = 0; s < SubRows; s++)
                {
                    float y = y0 + r + ((s + 0.5f) / SubRows);
                    int k = 0;
                    for (int j = from; j < to; j++)
                    {
                        ref Edge e = ref es[index[j]];
                        if (y >= e.Y0 && y < e.Y1)
                        {
                            float x = e.X0 + ((y - e.Y0) * e.Dxdy);
                            int dir = e.Dir;

                            // Insertion into the sorted crossings.
                            int at = k;
                            while (at > 0 && xs[at - 1] > x)
                            {
                                xs[at] = xs[at - 1];
                                ds[at] = ds[at - 1];
                                at--;
                            }

                            xs[at] = x;
                            ds[at] = dir;
                            k++;
                        }
                    }

                    int wind = 0;
                    float start = 0f;
                    for (int j = 0; j < k; j++)
                    {
                        int before = wind;
                        wind += ds[j];
                        if (before == 0 && wind != 0)
                        {
                            start = xs[j];
                        }
                        else if (before != 0 && wind == 0)
                        {
                            Span(acc, delta, start - x0, xs[j] - x0, mw, weight);
                        }
                    }
                }

                // Left of the edges nothing is covered; right of them a span may run on to the mask's edge.
                float run = 0f;
                int row = r * mw;
                for (int x = 0; x < lo; x++)
                {
                    run += delta[x];
                }

                for (int x = lo; x < mw; x++)
                {
                    run += delta[x];
                    float c = acc[x] + run;
                    mask[row + x] = c > 1f ? 1f : c < 0f ? 0f : c;
                    if (x >= hi && run == 0f)
                    {
                        break;
                    }
                }
            });

            return mask;
        }

        private static void Span(float[] acc, float[] delta, float a, float b, int mw, float weight)
        {
            if (a < 0f)
            {
                a = 0f;
            }

            if (b > mw)
            {
                b = mw;
            }

            if (b <= a)
            {
                return;
            }

            int ia = (int)a, ib = (int)b;
            if (ia == ib)
            {
                acc[ia] += (b - a) * weight;
                return;
            }

            acc[ia] += (ia + 1 - a) * weight;
            delta[ia + 1] += weight;
            delta[ib] -= weight;
            acc[ib] += (b - ib) * weight;
        }

        // ------------------------------------------------------------------------------------------------ blur

        /// <summary>
        /// Blurs a mask (w × h) in place by <paramref name="sigma"/> pixels as Skia's mask blur: a Gaussian below 2, else three
        /// box passes of the SVG window (odd: three centred; even: two off by half a pixel each way and one a pixel wider),
        /// along the rows, then along the columns. Each row (each band of columns) is worked out alone.
        /// </summary>
        private static void BlurMask(float[] mask, int w, int h, float sigma, ref float[] tmpImage)
        {
            if (tmpImage.Length < w * h)
            {
                tmpImage = new float[Math.Max(w * h, tmpImage.Length * 3 / 2)];
            }

            float[] tmp = tmpImage;
            if (sigma < 2f)
            {
                int radius = Math.Max(1, (int)Math.Ceiling(sigma * 3f));
                var kernel = new float[(radius * 2) + 1];
                float sum = 0f;
                for (int i = -radius; i <= radius; i++)
                {
                    float v = (float)Math.Exp(-(i * i) / (2.0 * sigma * sigma));
                    kernel[i + radius] = v;
                    sum += v;
                }

                for (int i = 0; i < kernel.Length; i++)
                {
                    kernel[i] /= sum;
                }

                UiRaster.Rows(w, h, y =>
                {
                    float[] line = Scratch.Line(w);
                    Array.Copy(mask, y * w, line, 0, w);
                    int row = y * w;
                    for (int x = 0; x < w; x++)
                    {
                        float acc = 0f;
                        int j0 = Math.Max(0, x - radius), j1 = Math.Min(w - 1, x + radius);
                        for (int j = j0; j <= j1; j++)
                        {
                            acc += line[j] * kernel[j - x + radius];
                        }

                        mask[row + x] = acc;
                    }
                });

                Array.Copy(mask, tmp, w * h);
                Columns(w, h, (c0, c1) =>
                {
                    for (int y = 0; y < h; y++)
                    {
                        int row = y * w;
                        for (int x = c0; x < c1; x++)
                        {
                            mask[row + x] = 0f;
                        }

                        int j0 = Math.Max(0, y - radius), j1 = Math.Min(h - 1, y + radius);
                        for (int j = j0; j <= j1; j++)
                        {
                            float k = kernel[j - y + radius];
                            int src = j * w;
                            for (int x = c0; x < c1; x++)
                            {
                                mask[row + x] += tmp[src + x] * k;
                            }
                        }
                    }
                });
                return;
            }

            int d = Math.Max(1, (int)Math.Floor((sigma * 3f * Math.Sqrt(2.0 * Math.PI) / 4.0) + 0.5));
            int lo1, hi1, lo2, hi2, lo3, hi3;
            if (d % 2 == 1)
            {
                lo1 = hi1 = lo2 = hi2 = lo3 = hi3 = (d - 1) / 2;
            }
            else
            {
                lo1 = d / 2;
                hi1 = (d / 2) - 1;
                lo2 = (d / 2) - 1;
                hi2 = d / 2;
                lo3 = hi3 = d / 2;
            }

            // Along the rows: the three passes on the row's own copy.
            UiRaster.Rows(w, h, y =>
            {
                float[] a = Scratch.Line(w);
                float[] b = Scratch.Tmp(w);
                Array.Copy(mask, y * w, a, 0, w);
                Box(a, b, w, lo1, hi1);
                Box(b, a, w, lo2, hi2);
                Box(a, b, w, lo3, hi3);
                Array.Copy(b, 0, mask, y * w, w);
            });

            // Along the columns: running sums kept for a band of columns, row after row.
            Columns(w, h, (c0, c1) =>
            {
                BoxColumns(mask, tmp, w, h, c0, c1, lo1, hi1);
                BoxColumns(tmp, mask, w, h, c0, c1, lo2, hi2);
                BoxColumns(mask, tmp, w, h, c0, c1, lo3, hi3);
                for (int y = 0; y < h; y++)
                {
                    Array.Copy(tmp, (y * w) + c0, mask, (y * w) + c0, c1 - c0);
                }
            });
        }

        /// <summary>Runs <paramref name="band"/> over bands of columns (c0 to c1), each alone, several at once for a big mask.</summary>
        private static void Columns(int w, int h, Action<int, int> band)
        {
            int bands = Math.Max(1, Math.Min(16, w / 16));
            UiRaster.Rows(w * h / bands, bands, i => band(i * w / bands, (i + 1) * w / bands));
        }

        // out[i] = mean of in[i − lo .. i + hi] (zeros outside).
        private static void Box(float[] line, float[] tmp, int n, int lo, int hi)
        {
            float inv = 1f / (lo + hi + 1);
            float sum = 0f;
            for (int j = 0; j <= Math.Min(hi, n - 1); j++)
            {
                sum += line[j];
            }

            for (int i = 0; i < n; i++)
            {
                tmp[i] = sum * inv;
                int add = i + hi + 1, drop = i - lo;
                if (add < n)
                {
                    sum += line[add];
                }

                if (drop >= 0)
                {
                    sum -= line[drop];
                }
            }
        }

        // The box pass down the columns c0–c1 of src into dst.
        private static void BoxColumns(float[] src, float[] dst, int w, int h, int c0, int c1, int lo, int hi)
        {
            float inv = 1f / (lo + hi + 1);
            int n = c1 - c0;
            float[] sum = Scratch.Acc(n);
            Array.Clear(sum, 0, n);
            for (int j = 0; j <= Math.Min(hi, h - 1); j++)
            {
                int row = (j * w) + c0;
                for (int x = 0; x < n; x++)
                {
                    sum[x] += src[row + x];
                }
            }

            for (int y = 0; y < h; y++)
            {
                int row = (y * w) + c0;
                for (int x = 0; x < n; x++)
                {
                    dst[row + x] = sum[x] * inv;
                }

                int add = y + hi + 1, drop = y - lo;
                if (add < h)
                {
                    int ar = (add * w) + c0;
                    for (int x = 0; x < n; x++)
                    {
                        sum[x] += src[ar + x];
                    }
                }

                if (drop >= 0)
                {
                    int dr = (drop * w) + c0;
                    for (int x = 0; x < n; x++)
                    {
                        sum[x] -= src[dr + x];
                    }
                }
            }
        }

        // ------------------------------------------------------------------------------------------------ geometry

        /// <summary>The path's contours flattened in its own units (<paramref name="tol"/>), each closed or open.</summary>
        private static List<Contour> Flatten(VPath path, float tol)
        {
            var list = new List<Contour>();
            List<VPath.Verb> verbs = path.Verbs;
            List<float> d = path.Data;
            int k = 0;
            Contour? cur = null;
            float mx = 0f, my = 0f, lx = 0f, ly = 0f;
            void Begin(float x, float y)
            {
                if (cur != null && cur.Count > 0)
                {
                    list.Add(cur);
                }

                cur = new Contour();
                cur.Add(x, y);
                lx = x;
                ly = y;
            }

            for (int v = 0; v < verbs.Count; v++)
            {
                switch (verbs[v])
                {
                    case VPath.Verb.Move:
                        mx = d[k];
                        my = d[k + 1];
                        Begin(mx, my);
                        k += 2;
                        break;
                    case VPath.Verb.Line:
                        if (cur == null)
                        {
                            Begin(mx, my);
                        }

                        cur!.Add(d[k], d[k + 1]);
                        lx = d[k];
                        ly = d[k + 1];
                        k += 2;
                        break;
                    case VPath.Verb.Quad:
                    {
                        if (cur == null)
                        {
                            Begin(mx, my);
                        }

                        float x1 = d[k], y1 = d[k + 1], x2 = d[k + 2], y2 = d[k + 3];
                        float ddx = lx - (2f * x1) + x2, ddy = ly - (2f * y1) + y2;
                        int n = Segments((float)Math.Sqrt((ddx * ddx) + (ddy * ddy)) / (4f * tol));
                        for (int i = 1; i <= n; i++)
                        {
                            float t = i / (float)n, u = 1f - t;
                            cur!.Add((u * u * lx) + (2f * u * t * x1) + (t * t * x2), (u * u * ly) + (2f * u * t * y1) + (t * t * y2));
                        }

                        lx = x2;
                        ly = y2;
                        k += 4;
                        break;
                    }

                    case VPath.Verb.Cubic:
                    {
                        if (cur == null)
                        {
                            Begin(mx, my);
                        }

                        float x1 = d[k], y1 = d[k + 1], x2 = d[k + 2], y2 = d[k + 3], x3 = d[k + 4], y3 = d[k + 5];
                        float ax = lx - (2f * x1) + x2, ay = ly - (2f * y1) + y2;
                        float bx = x1 - (2f * x2) + x3, by = y1 - (2f * y2) + y3;
                        float m = (float)Math.Sqrt(Math.Max((ax * ax) + (ay * ay), (bx * bx) + (by * by)));
                        int n = Segments(0.75f * m / tol);
                        for (int i = 1; i <= n; i++)
                        {
                            float t = i / (float)n, u = 1f - t;
                            float a = u * u * u, b = 3f * u * u * t, c = 3f * u * t * t, e = t * t * t;
                            cur!.Add((a * lx) + (b * x1) + (c * x2) + (e * x3), (a * ly) + (b * y1) + (c * y2) + (e * y3));
                        }

                        lx = x3;
                        ly = y3;
                        k += 6;
                        break;
                    }

                    case VPath.Verb.Close:
                        if (cur != null && cur.Count > 0)
                        {
                            cur.Closed = true;
                            list.Add(cur);
                        }

                        cur = null;
                        lx = mx;
                        ly = my;
                        break;
                    case VPath.Verb.Oval:
                    {
                        if (cur != null && cur.Count > 0)
                        {
                            list.Add(cur);
                        }

                        cur = null;
                        list.Add(ArcContour(d[k], d[k + 1], d[k + 2], d[k + 3], 0f, 360f, tol, true));
                        k += 4;
                        break;
                    }

                    case VPath.Verb.Circle:
                    {
                        if (cur != null && cur.Count > 0)
                        {
                            list.Add(cur);
                        }

                        cur = null;
                        float cx = d[k], cy = d[k + 1], cr = d[k + 2];
                        list.Add(ArcContour(cx - cr, cy - cr, cx + cr, cy + cr, 0f, 360f, tol, true));
                        k += 3;
                        break;
                    }

                    case VPath.Verb.RoundRect:
                    {
                        if (cur != null && cur.Count > 0)
                        {
                            list.Add(cur);
                        }

                        cur = null;
                        list.Add(RoundRectContour(d[k], d[k + 1], d[k + 2], d[k + 3], d[k + 4], d[k + 5], tol));
                        k += 6;
                        break;
                    }
                }
            }

            if (cur != null && cur.Count > 0)
            {
                list.Add(cur);
            }

            return list;
        }

        private static int Segments(float squared)
        {
            double n = Math.Ceiling(Math.Sqrt(Math.Max(0f, squared)));
            return (int)Math.Max(1.0, Math.Min(400.0, n));
        }

        /// <summary>Segments for an arc of <paramref name="degrees"/> of radius <paramref name="radius"/> within the tolerance.</summary>
        private static int ArcSegments(float radius, float degrees, float tol)
        {
            if (radius <= tol)
            {
                return Math.Max(1, (int)Math.Ceiling(Math.Abs(degrees) / 90f));
            }

            double step = 2.0 * Math.Acos(Math.Max(-1.0, 1.0 - (tol / radius)));
            int n = (int)Math.Ceiling(Math.Abs(degrees) * Math.PI / 180.0 / Math.Max(1e-3, step));
            return Math.Max(Math.Max(2, (int)Math.Ceiling(Math.Abs(degrees) / 45f)), Math.Min(720, n));
        }

        private static Contour ArcContour(float l, float t, float r, float b, float start, float sweep, float tol, bool closed = false)
        {
            float cx = (l + r) / 2f, cy = (t + b) / 2f, rx = Math.Abs(r - l) / 2f, ry = Math.Abs(b - t) / 2f;
            int n = ArcSegments(Math.Max(rx, ry), sweep, tol);
            var c = new Contour { Closed = closed };
            int last = closed ? n - 1 : n;
            for (int i = 0; i <= last; i++)
            {
                double a = (start + (sweep * i / n)) * Math.PI / 180.0;
                c.Add(cx + (rx * (float)Math.Cos(a)), cy + (ry * (float)Math.Sin(a)));
            }

            return c;
        }

        private static Contour RoundRectContour(float l, float t, float r, float b, float rx, float ry, float tol)
        {
            float w = r - l, h = b - t;
            rx = Math.Max(0f, Math.Min(rx, w / 2f));
            ry = Math.Max(0f, Math.Min(ry, h / 2f));
            var c = new Contour { Closed = true };
            if (rx <= 0f || ry <= 0f)
            {
                c.Add(l, t);
                c.Add(r, t);
                c.Add(r, b);
                c.Add(l, b);
                return c;
            }

            int n = ArcSegments(Math.Max(rx, ry), 90f, tol);
            void Corner(float cx, float cy, float from)
            {
                for (int i = 0; i <= n; i++)
                {
                    double a = (from + (90.0 * i / n)) * Math.PI / 180.0;
                    c.Add(cx + (rx * (float)Math.Cos(a)), cy + (ry * (float)Math.Sin(a)));
                }
            }

            // Clockwise on the screen from the top edge, as Skia's.
            Corner(r - rx, t + ry, 270f);
            Corner(r - rx, b - ry, 0f);
            Corner(l + rx, b - ry, 90f);
            Corner(l + rx, t + ry, 180f);
            return c;
        }

        /// <summary>The path's fill (a union: its parts oriented alike, so their non-zero fill is the union) as device edges.</summary>
        private static void AddFill(VPath path, Matrix m, EdgeList edges)
        {
            float tol = Tolerance / m.Scale;
            if (path.Parts != null)
            {
                foreach (Contour c in UnionParts(path, tol))
                {
                    AddContour(c, m, edges, true);
                }

                return;
            }

            foreach (Contour c in Flatten(path, tol))
            {
                AddContour(c, m, edges, false);
            }
        }

        private static void AddContour(Contour c, Matrix m, EdgeList edges, bool positive)
        {
            int n = c.Count;
            if (n < 2)
            {
                return;
            }

            bool flip = false;
            if (positive)
            {
                double area = 0.0;
                for (int i = 0; i < n; i++)
                {
                    int j = (i + 1) % n;
                    area += ((double)c.X[i] * c.Y[j]) - ((double)c.X[j] * c.Y[i]);
                }

                flip = area < 0.0;
            }

            (float px, float py) = m.Map(c.X[n - 1], c.Y[n - 1]);
            for (int i = 0; i < n; i++)
            {
                (float x, float y) = m.Map(c.X[i], c.Y[i]);
                if (flip)
                {
                    edges.Add(x, y, px, py);
                }
                else
                {
                    edges.Add(px, py, x, y);
                }

                px = x;
                py = y;
            }
        }

        /// <summary>A union's parts flattened and closed (cached in the path by tolerance).</summary>
        private static List<Contour> UnionParts(VPath path, float tol)
        {
            int key = (int)Math.Round(Math.Log(Math.Max(1e-4f, tol)) * 8.0);
            lock (path.Flattened)
            {
                if (path.Flattened.TryGetValue(key, out object? known))
                {
                    return ((UnionCache)known).Parts;
                }
            }

            var parts = new List<Contour>();
            foreach (VPath part in path.Parts!)
            {
                foreach (Contour c in Flatten(part, tol))
                {
                    c.Closed = true;
                    parts.Add(c);
                }
            }

            var cache = new UnionCache(parts, UnionOutline(parts));
            lock (path.Flattened)
            {
                path.Flattened[key] = cache;
            }

            return parts;
        }

        private static List<Contour> UnionOutlines(VPath path, float tol)
        {
            UnionParts(path, tol);
            int key = (int)Math.Round(Math.Log(Math.Max(1e-4f, tol)) * 8.0);
            lock (path.Flattened)
            {
                return ((UnionCache)path.Flattened[key]).Outline;
            }
        }

        /// <summary>
        /// The outline of a union of closed polygons: every part's edges where they run outside all the other parts, joined
        /// into runs (a run round a whole part closed), so its stroke follows only the outline of the whole.
        /// </summary>
        private static List<Contour> UnionOutline(List<Contour> parts)
        {
            var result = new List<Contour>();
            int np = parts.Count;
            var boxes = new (float L, float T, float R, float B)[np];
            for (int i = 0; i < np; i++)
            {
                Contour c = parts[i];
                float l = float.MaxValue, t = float.MaxValue, r = float.MinValue, b = float.MinValue;
                for (int k = 0; k < c.Count; k++)
                {
                    l = Math.Min(l, c.X[k]);
                    t = Math.Min(t, c.Y[k]);
                    r = Math.Max(r, c.X[k]);
                    b = Math.Max(b, c.Y[k]);
                }

                boxes[i] = (l, t, r, b);
            }

            var ts = new List<float>();
            for (int i = 0; i < np; i++)
            {
                Contour c = parts[i];
                int n = c.Count;
                var runs = new List<Contour>();
                Contour? run = null;
                bool lastEndedAtVertex = false;
                bool allKept = true;
                for (int k = 0; k < n; k++)
                {
                    float ax = c.X[k], ay = c.Y[k], bx = c.X[(k + 1) % n], by = c.Y[(k + 1) % n];
                    ts.Clear();
                    ts.Add(0f);
                    ts.Add(1f);
                    float sl = Math.Min(ax, bx), st = Math.Min(ay, by), sr = Math.Max(ax, bx), sb = Math.Max(ay, by);
                    for (int j = 0; j < np; j++)
                    {
                        if (j == i || boxes[j].R < sl || boxes[j].L > sr || boxes[j].B < st || boxes[j].T > sb)
                        {
                            continue;
                        }

                        Contour o = parts[j];
                        for (int q = 0; q < o.Count; q++)
                        {
                            float cx = o.X[q], cy = o.Y[q], dx = o.X[(q + 1) % o.Count], dy = o.Y[(q + 1) % o.Count];
                            float rx = bx - ax, ry = by - ay, sx = dx - cx, sy = dy - cy;
                            float den = (rx * sy) - (ry * sx);
                            if (Math.Abs(den) < 1e-12f)
                            {
                                continue;
                            }

                            float tt = (((cx - ax) * sy) - ((cy - ay) * sx)) / den;
                            float uu = (((cx - ax) * ry) - ((cy - ay) * rx)) / den;
                            if (tt > 0f && tt < 1f && uu >= 0f && uu <= 1f)
                            {
                                ts.Add(tt);
                            }
                        }
                    }

                    ts.Sort();
                    for (int s = 0; s + 1 < ts.Count; s++)
                    {
                        float t0 = ts[s], t1 = ts[s + 1];
                        if (t1 - t0 < 1e-6f)
                        {
                            continue;
                        }

                        float tm = (t0 + t1) / 2f;
                        float mx = ax + ((bx - ax) * tm), my = ay + ((by - ay) * tm);
                        bool inside = false;
                        for (int j = 0; j < np && !inside; j++)
                        {
                            if (j != i && mx >= boxes[j].L && mx <= boxes[j].R && my >= boxes[j].T && my <= boxes[j].B && Winding(parts[j], mx, my) != 0)
                            {
                                inside = true;
                            }
                        }

                        float px0 = ax + ((bx - ax) * t0), py0 = ay + ((by - ay) * t0);
                        float px1 = ax + ((bx - ax) * t1), py1 = ay + ((by - ay) * t1);
                        if (inside)
                        {
                            allKept = false;
                            if (run != null)
                            {
                                runs.Add(run);
                                run = null;
                            }

                            continue;
                        }

                        if (run == null)
                        {
                            run = new Contour();
                            run.Add(px0, py0);
                        }

                        run.Add(px1, py1);
                        lastEndedAtVertex = t1 >= 1f;
                    }
                }

                if (allKept)
                {
                    var whole = new Contour { Closed = true };
                    for (int k = 0; k < n; k++)
                    {
                        whole.Add(c.X[k], c.Y[k]);
                    }

                    result.Add(whole);
                    continue;
                }

                if (run != null)
                {
                    // A run still going at the part's start joins the first run (it starts at the part's first vertex).
                    if (lastEndedAtVertex && runs.Count > 0 && runs[0].X[0] == c.X[0] && runs[0].Y[0] == c.Y[0])
                    {
                        Contour first = runs[0];
                        for (int k = 1; k < first.Count; k++)
                        {
                            run.Add(first.X[k], first.Y[k]);
                        }

                        runs[0] = run;
                    }
                    else
                    {
                        runs.Add(run);
                    }
                }

                result.AddRange(runs);
            }

            return result;
        }

        private static int Winding(Contour c, float x, float y)
        {
            int w = 0;
            int n = c.Count;
            for (int i = 0; i < n; i++)
            {
                float x0 = c.X[i], y0 = c.Y[i], x1 = c.X[(i + 1) % n], y1 = c.Y[(i + 1) % n];
                if (y0 <= y)
                {
                    if (y1 > y && (((x1 - x0) * (y - y0)) - ((x - x0) * (y1 - y0))) > 0f)
                    {
                        w++;
                    }
                }
                else if (y1 <= y && (((x1 - x0) * (y - y0)) - ((x - x0) * (y1 - y0))) < 0f)
                {
                    w--;
                }
            }

            return w;
        }

        // ------------------------------------------------------------------------------------------------ strokes

        /// <summary>The path's stroke (round caps and joins) as device edges: outlines built in the path's units, then transformed.</summary>
        private static void AddStroke(VPath path, Matrix m, float width, EdgeList edges)
        {
            float hw = Math.Max(0f, width) / 2f;
            if (hw <= 0f)
            {
                return;
            }

            float tol = Tolerance / m.Scale;
            List<Contour> contours = path.Parts != null ? UnionOutlines(path, tol) : Flatten(path, tol);
            foreach (Contour c in contours)
            {
                StrokeContour(c, m, hw, edges);
            }
        }

        private static void StrokeContour(Contour src, Matrix m, float hw, EdgeList edges)
        {
            if (hw <= 0f)
            {
                return;
            }

            float tol = Tolerance / m.Scale;

            // Without repeated points (a closed contour also without a last point on its first).
            var c = new Contour { Closed = src.Closed };
            for (int i = 0; i < src.Count; i++)
            {
                if (c.Count == 0 || Math.Abs(src.X[i] - c.X[c.Count - 1]) > 1e-5f || Math.Abs(src.Y[i] - c.Y[c.Count - 1]) > 1e-5f)
                {
                    c.Add(src.X[i], src.Y[i]);
                }
            }

            if (c.Closed && c.Count > 1 && Math.Abs(c.X[0] - c.X[c.Count - 1]) <= 1e-5f && Math.Abs(c.Y[0] - c.Y[c.Count - 1]) <= 1e-5f)
            {
                c.Count--;
            }

            if (c.Count == 1)
            {
                // A dot: the round caps of a segment of no length.
                if (src.Count > 1)
                {
                    AddContour(ArcContour(c.X[0] - hw, c.Y[0] - hw, c.X[0] + hw, c.Y[0] + hw, 0f, 360f, tol, true), m, edges, true);
                }

                return;
            }

            if (c.Count < 2)
            {
                return;
            }

            if (c.Closed && c.Count >= 3)
            {
                var outer = new Contour { Closed = true };
                Side(c, hw, tol, true, false, outer);
                var inner = new Contour { Closed = true };
                Side(c, hw, tol, true, true, inner);
                AddContour(outer, m, edges, false);
                AddContour(inner, m, edges, false);
                return;
            }

            var o = new Contour { Closed = true };
            Side(c, hw, tol, false, false, o);
            Cap(c.X[c.Count - 1], c.Y[c.Count - 1], c.X[c.Count - 1] - c.X[c.Count - 2], c.Y[c.Count - 1] - c.Y[c.Count - 2], hw, tol, o);
            Side(c, hw, tol, false, true, o);
            Cap(c.X[0], c.Y[0], c.X[0] - c.X[1], c.Y[0] - c.Y[1], hw, tol, o);
            AddContour(o, m, edges, false);
        }

        /// <summary>
        /// One side of a stroke: the points offset by the half width to the left (y up: the direction turned a quarter
        /// positively) of the polyline walked forward (or backward), round on the outer side of a turn and through the vertex
        /// on its inner side.
        /// </summary>
        private static void Side(Contour c, float hw, float tol, bool closed, bool backward, Contour o)
        {
            int n = c.Count;
            float X(int i) => backward ? c.X[n - 1 - i] : c.X[i];
            float Y(int i) => backward ? c.Y[n - 1 - i] : c.Y[i];
            (float, float) Dir(int i)
            {
                int j = (i + 1) % n;
                float dx = X(j) - X(i), dy = Y(j) - Y(i);
                float len = (float)Math.Sqrt((dx * dx) + (dy * dy));
                return len > 0f ? (dx / len, dy / len) : (1f, 0f);
            }

            int segs = closed ? n : n - 1;
            if (!closed)
            {
                (float ux, float uy) = Dir(0);
                o.Add(X(0) - (uy * hw), Y(0) + (ux * hw));
            }

            int from = closed ? 0 : 1, to = closed ? n : n - 1;
            for (int i = from; i < to; i++)
            {
                (float u1x, float u1y) = Dir((i - 1 + segs) % segs);
                (float u2x, float u2y) = Dir(i % segs);
                float px = X(i), py = Y(i);
                float cross = (u1x * u2y) - (u1y * u2x);
                float dot = (u1x * u2x) + (u1y * u2y);
                float n1x = -u1y, n1y = u1x, n2x = -u2y, n2y = u2x;
                if (Math.Abs(cross) < 1e-6f && dot > 0f)
                {
                    o.Add(px + (n2x * hw), py + (n2y * hw));
                }
                else if (cross > 0f)
                {
                    // Turning towards this side: the inner side, through the vertex.
                    o.Add(px + (n1x * hw), py + (n1y * hw));
                    o.Add(px, py);
                    o.Add(px + (n2x * hw), py + (n2y * hw));
                }
                else
                {
                    float a0 = (float)Math.Atan2(n1y, n1x);
                    float turn = (float)Math.Atan2(cross, dot);
                    if (Math.Abs(cross) < 1e-6f)
                    {
                        turn = -(float)Math.PI;
                    }

                    Arc(px, py, hw, a0, turn, tol, o);
                }
            }

            if (!closed)
            {
                (float ux, float uy) = Dir(n - 2);
                o.Add(X(n - 1) - (uy * hw), Y(n - 1) + (ux * hw));
            }
        }

        // A round cap at (x, y) facing (dx, dy): from the left offset round through the front to the right one.
        private static void Cap(float x, float y, float dx, float dy, float hw, float tol, Contour o)
        {
            float len = (float)Math.Sqrt((dx * dx) + (dy * dy));
            if (len <= 0f)
            {
                return;
            }

            float ux = dx / len, uy = dy / len;
            Arc(x, y, hw, (float)Math.Atan2(ux, -uy), -(float)Math.PI, tol, o);
        }

        private static void Arc(float cx, float cy, float r, float a0, float turn, float tol, Contour o)
        {
            int n = ArcSegments(r, turn * 180f / (float)Math.PI, tol);
            for (int i = 0; i <= n; i++)
            {
                double a = a0 + (turn * i / n);
                o.Add(cx + (r * (float)Math.Cos(a)), cy + (r * (float)Math.Sin(a)));
            }
        }

        // ------------------------------------------------------------------------------------------------ types

        private readonly struct Matrix
        {
            public Matrix(float a, float b, float c, float d, float e, float f)
            {
                A = a;
                B = b;
                C = c;
                D = d;
                E = e;
                F = f;
            }

            public float A { get; }

            public float B { get; }

            public float C { get; }

            public float D { get; }

            public float E { get; }

            public float F { get; }

            /// <summary>The largest stretch of a unit (an upper bound), for the flattening's tolerance.</summary>
            public float Scale => Math.Max(1e-4f, Math.Max((float)Math.Sqrt((A * A) + (B * B)), (float)Math.Sqrt((C * C) + (D * D))));

            /// <summary>The geometric mean stretch (Skia's mapRadius), for a blur's sigma.</summary>
            public float SigmaScale => (float)Math.Sqrt(Math.Abs((A * D) - (B * C)));

            /// <summary>This transform after <paramref name="n"/> (a point goes through n first).</summary>
            public Matrix Times(Matrix n) => new Matrix(
                (A * n.A) + (C * n.B),
                (B * n.A) + (D * n.B),
                (A * n.C) + (C * n.D),
                (B * n.C) + (D * n.D),
                (A * n.E) + (C * n.F) + E,
                (B * n.E) + (D * n.F) + F);

            public (float X, float Y) Map(float x, float y) => ((A * x) + (C * y) + E, (B * x) + (D * y) + F);

            public Matrix Inverse()
            {
                float det = (A * D) - (B * C);
                if (Math.Abs(det) < 1e-12f)
                {
                    return new Matrix(0f, 0f, 0f, 0f, 0f, 0f);
                }

                float inv = 1f / det;
                float a = D * inv, b = -B * inv, c = -C * inv, d = A * inv;
                return new Matrix(a, b, c, d, -((a * E) + (c * F)), -((b * E) + (d * F)));
            }
        }

        private sealed class State
        {
            public State(Matrix m, Clip? clip, Layer? parent, float alpha)
            {
                M = m;
                Clip = clip;
                Parent = parent;
                Alpha = alpha;
            }

            public Matrix M { get; }

            public Clip? Clip { get; }

            /// <summary>The layer drawn into before this save's layer (null for a plain save).</summary>
            public Layer? Parent { get; }

            public float Alpha { get; }
        }

        private sealed class Clip
        {
            public Clip(float[] cov, int x0, int y0, int x1, int y1, bool owned)
            {
                Cov = cov;
                X0 = x0;
                Y0 = y0;
                X1 = x1;
                Y1 = y1;
                Owned = owned;
            }

            public float[] Cov { get; }

            public int X0 { get; }

            public int Y0 { get; }

            public int X1 { get; }

            public int Y1 { get; }

            public bool Owned { get; }
        }

        private sealed class Layer
        {
            public Layer(float[] px)
            {
                Px = px;
                Reset();
            }

            public float[] Px { get; }

            public int X0 { get; private set; }

            public int Y0 { get; private set; }

            public int X1 { get; private set; }

            public int Y1 { get; private set; }

            public bool Empty => X1 <= X0 || Y1 <= Y0;

            public void Reset()
            {
                X0 = int.MaxValue;
                Y0 = int.MaxValue;
                X1 = int.MinValue;
                Y1 = int.MinValue;
            }

            public void Include(int x0, int y0, int x1, int y1)
            {
                X0 = Math.Min(X0, x0);
                Y0 = Math.Min(Y0, y0);
                X1 = Math.Max(X1, x1);
                Y1 = Math.Max(Y1, y1);
            }
        }

        private sealed class Contour
        {
            public float[] X = new float[16];
            public float[] Y = new float[16];
            public int Count;
            public bool Closed;

            public void Add(float x, float y)
            {
                if (Count == X.Length)
                {
                    Array.Resize(ref X, Count * 2);
                    Array.Resize(ref Y, Count * 2);
                }

                X[Count] = x;
                Y[Count] = y;
                Count++;
            }
        }

        private sealed class UnionCache
        {
            public UnionCache(List<Contour> parts, List<Contour> outline)
            {
                Parts = parts;
                Outline = outline;
            }

            public List<Contour> Parts { get; }

            public List<Contour> Outline { get; }
        }

        private struct Edge
        {
            public float X0, Y0, Y1, Dxdy;
            public int Dir;
        }

        private sealed class EdgeList
        {
            public Edge[] Items = new Edge[64];
            public int Count;
            private float _l = float.MaxValue, _t = float.MaxValue, _r = float.MinValue, _b = float.MinValue;

            public void Add(float x0, float y0, float x1, float y1)
            {
                if (float.IsNaN(x0) || float.IsNaN(y0) || float.IsNaN(x1) || float.IsNaN(y1))
                {
                    return;
                }

                _l = Math.Min(_l, Math.Min(x0, x1));
                _r = Math.Max(_r, Math.Max(x0, x1));
                _t = Math.Min(_t, Math.Min(y0, y1));
                _b = Math.Max(_b, Math.Max(y0, y1));
                if (y0 == y1)
                {
                    return;
                }

                int dir = 1;
                if (y0 > y1)
                {
                    (x0, x1) = (x1, x0);
                    (y0, y1) = (y1, y0);
                    dir = -1;
                }

                if (Count == Items.Length)
                {
                    Array.Resize(ref Items, Count * 2);
                }

                Items[Count++] = new Edge { X0 = x0, Y0 = y0, Y1 = y1, Dxdy = (x1 - x0) / (y1 - y0), Dir = dir };
            }

            /// <summary>The pixels the edges touch, grown by a margin and kept inside the raster grown by it too.</summary>
            public bool Bounds(int w, int h, int margin, out int x0, out int y0, out int x1, out int y1)
            {
                x0 = y0 = x1 = y1 = 0;
                if (Count == 0 || _l > _r)
                {
                    return false;
                }

                x0 = Math.Max(-margin, (int)Math.Floor(_l) - margin);
                y0 = Math.Max(-margin, (int)Math.Floor(_t) - margin);
                x1 = Math.Min(w + margin, (int)Math.Ceiling(_r) + 1 + margin);
                y1 = Math.Min(h + margin, (int)Math.Ceiling(_b) + 1 + margin);
                return x1 > x0 && y1 > y0;
            }
        }

        // ------------------------------------------------------------------------------------------------ sources

        private abstract class Source
        {
            /// <summary>Whether every pixel has the same colour.</summary>
            public virtual bool Solid => false;

            /// <summary>The premultiplied colour of pixel (x, y) into <paramref name="rgba"/>'s first four floats.</summary>
            public abstract void At(int x, int y, float[] rgba);
        }

        private sealed class SolidSource : Source
        {
            private readonly float _r, _g, _b, _a;

            public SolidSource(Rgba c)
            {
                _a = c.A / 255f;
                _r = c.R / 255f * _a;
                _g = c.G / 255f * _a;
                _b = c.B / 255f * _a;
            }

            public override bool Solid => true;

            public override void At(int x, int y, float[] rgba)
            {
                rgba[0] = _r;
                rgba[1] = _g;
                rgba[2] = _b;
                rgba[3] = _a;
            }
        }

        private sealed class GradientSource : Source
        {
            private readonly Matrix _inv;
            private readonly bool _radial;
            private readonly float _ax, _ay, _dx, _dy, _len2, _radius, _alpha;
            private readonly float[] _stops;
            private readonly float[] _colors;

            public GradientSource(VGradient g, float alpha, Matrix m)
            {
                _inv = m.Inverse();
                _radial = g.Radial;
                _ax = g.A.X;
                _ay = g.A.Y;
                _dx = g.B.X - g.A.X;
                _dy = g.B.Y - g.A.Y;
                _len2 = (_dx * _dx) + (_dy * _dy);
                _radius = g.Radius;
                _alpha = alpha;
                int n = g.Colors.Length;
                _stops = new float[n];
                _colors = new float[n * 4];
                for (int i = 0; i < n; i++)
                {
                    _stops[i] = g.Stops != null ? g.Stops[i] : n == 1 ? 0f : i / (float)(n - 1);
                    _colors[i * 4] = g.Colors[i].R / 255f;
                    _colors[(i * 4) + 1] = g.Colors[i].G / 255f;
                    _colors[(i * 4) + 2] = g.Colors[i].B / 255f;
                    _colors[(i * 4) + 3] = g.Colors[i].A / 255f;
                }
            }

            public override void At(int x, int y, float[] rgba)
            {
                const int o = 0;
                (float lx, float ly) = _inv.Map(x + 0.5f, y + 0.5f);
                float t;
                if (_radial)
                {
                    float ex = lx - _ax, ey = ly - _ay;
                    t = _radius > 0f ? (float)Math.Sqrt((ex * ex) + (ey * ey)) / _radius : 1f;
                }
                else
                {
                    t = _len2 > 0f ? (((lx - _ax) * _dx) + ((ly - _ay) * _dy)) / _len2 : 0f;
                }

                int n = _stops.Length;
                int i0, i1;
                float f;
                if (t <= _stops[0])
                {
                    i0 = i1 = 0;
                    f = 0f;
                }
                else if (t >= _stops[n - 1])
                {
                    i0 = i1 = n - 1;
                    f = 0f;
                }
                else
                {
                    i1 = 1;
                    while (i1 < n - 1 && t >= _stops[i1])
                    {
                        i1++;
                    }

                    i0 = i1 - 1;
                    float span = _stops[i1] - _stops[i0];
                    f = span > 0f ? (t - _stops[i0]) / span : 1f;
                }

                float a = Lerp(_colors[(i0 * 4) + 3], _colors[(i1 * 4) + 3], f) * _alpha;
                rgba[o] = Lerp(_colors[i0 * 4], _colors[i1 * 4], f) * a;
                rgba[o + 1] = Lerp(_colors[(i0 * 4) + 1], _colors[(i1 * 4) + 1], f) * a;
                rgba[o + 2] = Lerp(_colors[(i0 * 4) + 2], _colors[(i1 * 4) + 2], f) * a;
                rgba[o + 3] = a;
            }
        }

        private sealed class ImageSource : Source
        {
            private readonly Matrix _inv;
            private readonly float _l, _t, _sx, _sy, _alpha;
            private readonly List<float[]> _levels;
            private readonly int _w, _h;
            private readonly int _lo, _hi;
            private readonly float _mix;

            public ImageSource(RgbaImage image, float l, float t, float r, float b, bool mipmaps, Matrix m, float alpha)
            {
                _inv = m.Inverse();
                _l = l;
                _t = t;
                _sx = image.Width / (r - l);
                _sy = image.Height / (b - t);
                _w = image.Width;
                _h = image.Height;
                _alpha = alpha;
                _levels = Levels(image);

                // The level of detail as Skia's: how many image pixels a screen pixel spans (the larger of the two axes), as a
                // power of two, less half a level (its bias "to emulate the GPU's sharpening").
                (float px, float py) = (m.A * (r - l) / image.Width, m.D * (b - t) / image.Height);
                float scale = Math.Min(Math.Abs(px) + Math.Abs(m.B * (r - l) / image.Width), Math.Abs(py) + Math.Abs(m.C * (b - t) / image.Height));
                float lod = mipmaps && scale > 0f && scale < 1f ? Math.Max(0f, (float)(-Math.Log(scale) / Math.Log(2.0)) - 0.5f) : 0f;
                int max = _levels.Count - 1;
                _lo = Math.Min(max, (int)Math.Floor(lod));
                _hi = Math.Min(max, _lo + 1);
                _mix = _hi == _lo ? 0f : lod - _lo;
            }

            public override void At(int x, int y, float[] rgba)
            {
                (float lx, float ly) = _inv.Map(x + 0.5f, y + 0.5f);
                float u = (lx - _l) * _sx, v = (ly - _t) * _sy;
                Sample(_lo, u, v, rgba, 0, 1f - _mix, false);
                if (_mix > 0f)
                {
                    Sample(_hi, u, v, rgba, 0, _mix, true);
                }
            }

            private void Sample(int level, float u, float v, float[] rgba, int o, float weight, bool add)
            {
                float[] px = _levels[level];
                int w = Math.Max(1, _w >> level), h = Math.Max(1, _h >> level);
                float fu = (u * w / _w) - 0.5f, fv = (v * h / _h) - 0.5f;
                int x0 = (int)Math.Floor(fu), y0 = (int)Math.Floor(fv);
                float ax = fu - x0, ay = fv - y0;
                int xa = Math.Max(0, Math.Min(w - 1, x0)), xb = Math.Max(0, Math.Min(w - 1, x0 + 1));
                int ya = Math.Max(0, Math.Min(h - 1, y0)), yb = Math.Max(0, Math.Min(h - 1, y0 + 1));
                for (int ch = 0; ch < 4; ch++)
                {
                    float p00 = px[(((ya * w) + xa) * 4) + ch], p10 = px[(((ya * w) + xb) * 4) + ch];
                    float p01 = px[(((yb * w) + xa) * 4) + ch], p11 = px[(((yb * w) + xb) * 4) + ch];
                    float val = Lerp(Lerp(p00, p10, ax), Lerp(p01, p11, ax), ay) * weight * _alpha;
                    rgba[o + ch] = add ? rgba[o + ch] + val : val;
                }
            }

            /// <summary>The image's premultiplied levels of detail, each a 2 × 2 average of the one before (made once).</summary>
            private static List<float[]> Levels(RgbaImage image)
            {
                lock (image.Levels)
                {
                    if (image.Levels.Count > 0)
                    {
                        return image.Levels;
                    }

                    int w = image.Width, h = image.Height;
                    var top = new float[w * h * 4];
                    byte[] p = image.Pixels;
                    for (int i = 0; i < w * h; i++)
                    {
                        float a = p[(i * 4) + 3] / 255f;
                        float k = image.Premultiplied ? 1f / 255f : a / 255f;
                        top[i * 4] = p[i * 4] * k;
                        top[(i * 4) + 1] = p[(i * 4) + 1] * k;
                        top[(i * 4) + 2] = p[(i * 4) + 2] * k;
                        top[(i * 4) + 3] = a;
                    }

                    image.Levels.Add(top);
                    float[] prev = top;
                    while (w > 1 || h > 1)
                    {
                        // Skia's mipmap filters: a 2-tap box along an even side, a 1-2-1 tent along an odd one.
                        int nw = Math.Max(1, w / 2), nh = Math.Max(1, h / 2);
                        var next = new float[nw * nh * 4];
                        bool oddX = w > 1 && w % 2 == 1, oddY = h > 1 && h % 2 == 1;
                        for (int y = 0; y < nh; y++)
                        {
                            for (int x = 0; x < nw; x++)
                            {
                                for (int ch = 0; ch < 4; ch++)
                                {
                                    float sum = 0f, weights = 0f;
                                    for (int j = 0; j < (oddY ? 3 : 2); j++)
                                    {
                                        int sy = Math.Min(h - 1, (y * 2) + j);
                                        float wy = oddY ? (j == 1 ? 2f : 1f) : 1f;
                                        for (int i = 0; i < (oddX ? 3 : 2); i++)
                                        {
                                            int sx = Math.Min(w - 1, (x * 2) + i);
                                            float wx = oddX ? (i == 1 ? 2f : 1f) : 1f;
                                            sum += prev[(((sy * w) + sx) * 4) + ch] * wx * wy;
                                            weights += wx * wy;
                                        }
                                    }

                                    next[(((y * nw) + x) * 4) + ch] = sum / weights;
                                }
                            }
                        }

                        image.Levels.Add(next);
                        prev = next;
                        w = nw;
                        h = nh;
                    }

                    return image.Levels;
                }
            }
        }

        // ------------------------------------------------------------------------------------------------ scratch

        /// <summary>Each thread's working arrays (a row's coverage, a blur line), grown as needed.</summary>
        private static class Scratch
        {
            [ThreadStatic]
            private static float[]? s_acc, s_delta, s_xs, s_line, s_tmp, s_color, s_cov;

            [ThreadStatic]
            private static int[]? s_ds;

            public static float[] Acc(int n) => Grow(ref s_acc, n);

            public static float[] Delta(int n) => Grow(ref s_delta, n);

            public static float[] Xs(int n) => Grow(ref s_xs, n);

            public static float[] Line(int n) => Grow(ref s_line, n);

            public static float[] Tmp(int n) => Grow(ref s_tmp, n);

            public static float[] Color(int n) => Grow(ref s_color, n);

            public static float[] Cov(int n) => Grow(ref s_cov, n);

            public static int[] Ds(int n)
            {
                if (s_ds == null || s_ds.Length < n)
                {
                    s_ds = new int[Math.Max(n, 64)];
                }

                return s_ds;
            }

            private static float[] Grow(ref float[]? a, int n)
            {
                if (a == null || a.Length < n)
                {
                    a = new float[Math.Max(n, 64)];
                }

                return a;
            }
        }

        private static float Lerp(float a, float b, float t) => a + ((b - a) * t);

        private static float Clamp01(float t) => t < 0f ? 0f : t > 1f ? 1f : t;

        private static byte Byte(float v)
        {
            float x = (v * 255f) + 0.5f;
            return x <= 0f ? (byte)0 : x >= 255f ? (byte)255 : (byte)x;
        }
    }
}
