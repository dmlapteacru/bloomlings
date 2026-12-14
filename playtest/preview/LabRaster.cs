using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The design lab's pictures (the owner's request of 2026-12-14: five progress bars, five volumetric shop cards and
    /// five popups for offers, skins, avatars and two-item packs, "experiment"): engine-free rasters in the kit's manner
    /// (lit from the upper left, straight alpha), compiled into the preview only. A variant the owner picks moves into the
    /// kit with its tokens; the rest stay here as the lab's record.
    /// </summary>
    public static partial class UiRaster
    {
        /// <summary>
        /// A raised slab: a dark outline of <paramref name="outline"/> px, a side of <paramref name="depth"/> px under its
        /// face (<paramref name="side"/>), the face lit from above (<paramref name="top"/> to <paramref name="face"/>), a light
        /// inner edge along its top (<paramref name="shine"/>) and a gloss streak at its upper left (<paramref name="gloss"/>).
        /// </summary>
        public static byte[] LabSlab(int width, int height, float radius, Rgba face, Rgba top, Rgba side, Rgba line, float outline, float depth, float shine = 0.35f, float gloss = 0f)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float fl = outline, ft = outline, fr = width - outline, fb = height - outline - depth;
            float fr0 = Math.Max(1f, radius - outline);
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float d = RoundRect(x, y, 0.5f, 0.5f, width - 0.5f, height - 0.5f, radius);
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(line);
                    float inner = Coverage(d + outline);
                    if (inner > 0f)
                    {
                        var s = new Color(side);
                        s.Mix(line, 0.25f * Clamp01((y - fb) / Math.Max(1f, depth + outline)));
                        col.Mix(s.ToRgba(), inner);
                    }

                    float df = RoundRect(x, y, fl, ft, fr, fb, fr0);
                    float cover = Coverage(df);
                    if (cover > 0f)
                    {
                        float v = (y - ft) / Math.Max(1f, fb - ft);
                        var f = new Color(face);
                        f.Mix(top, Clamp01((0.55f - v) * 1.9f));
                        f.Mix(side, 0.22f * Clamp01((v - 0.7f) * 3.3f));
                        // The light inner edge along the face's top half.
                        float edge = Clamp01(1f - ((-df) / Math.Max(1f, Math.Min(fr0, (fb - ft) * 0.5f) * 0.32f)));
                        f.Mix(Rgba.White, shine * edge * Clamp01((0.55f - v) * 2.5f));
                        if (gloss > 0f)
                        {
                            float gx = (x - fl) / Math.Max(1f, fr - fl), gy = v;
                            float g = Length((gx - 0.2f) / 0.16f, (gy - 0.2f) / 0.1f);
                            f.Mix(Rgba.White, gloss * Clamp01(1f - g) * Clamp01(1f - g));
                        }

                        col.Mix(f.ToRgba(), cover);
                        // A thin dark seam between the face and the side.
                        col.Mix(side.Darken(0.25f), 0.5f * Clamp01(1f - (Math.Abs(df) / 1.2f)) * Clamp01((y - (fb - fr0)) / Math.Max(1f, fr0)));
                    }

                    Put(pixels, width, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>
        /// A well pressed in: <paramref name="fill"/>, darker (<paramref name="deep"/>) under its top edge and round its
        /// sides, a faint <paramref name="light"/> along its bottom edge.
        /// </summary>
        public static byte[] LabWell(int width, int height, float radius, Rgba fill, Rgba deep, Rgba light)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float d = RoundRect(x, y, 0.5f, 0.5f, width - 0.5f, height - 0.5f, radius);
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    float v = y / height;
                    float depth = -d / Math.Max(1f, Math.Min(radius, height * 0.5f));
                    var col = new Color(fill);
                    col.Mix(deep, 0.7f * Clamp01((0.35f - v) * 3f));
                    col.Mix(deep, 0.45f * Clamp01(1f - (depth / 0.22f)));
                    col.Mix(light, 0.5f * Clamp01((v - 0.8f) * 5f) * Clamp01(1f - (depth / 0.35f)));
                    Put(pixels, width, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>
        /// A channel: a dark outline, a rim of <paramref name="rim"/> px shaded from <paramref name="rimTop"/> through
        /// <paramref name="rimMid"/> to <paramref name="rimLow"/> (with <paramref name="metal"/>, a bright band along its
        /// upper part and a dark one under its middle, as polished gold), and the well inside, pressed in.
        /// </summary>
        public static byte[] LabChannel(int width, int height, float radius, Rgba line, float outline, float rim, Rgba rimTop, Rgba rimMid, Rgba rimLow,
            Rgba wellTop, Rgba wellBottom, bool metal = false)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float inner = outline + rim;
            float innerR = Math.Max(1f, radius - inner);
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float d = RoundRect(x, y, 0.5f, 0.5f, width - 0.5f, height - 0.5f, radius);
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    float v = y / height;
                    var col = new Color(line);
                    float rimIn = Coverage(d + outline);
                    if (rimIn > 0f)
                    {
                        var r = new Color(rimMid);
                        r.Mix(rimTop, Clamp01((0.5f - v) * 2.2f));
                        r.Mix(rimLow, Clamp01((v - 0.5f) * 2.2f));
                        if (metal)
                        {
                            r.Mix(Rgba.White, 0.55f * Clamp01(1f - (Math.Abs(v - 0.16f) / 0.07f)));
                            r.Mix(rimLow.Darken(0.3f), 0.3f * Clamp01(1f - (Math.Abs(v - 0.62f) / 0.1f)));
                        }

                        // The rim is round: lighter on its outer top, darker toward the well.
                        float across = Clamp01((-d - outline) / Math.Max(1f, rim));
                        r.Mix(Rgba.White, 0.18f * Clamp01(1f - (Math.Abs(across - 0.35f) / 0.3f)) * Clamp01((0.6f - v) * 2f));
                        col.Mix(r.ToRgba(), rimIn);
                    }

                    float dc = RoundRect(x, y, inner, inner, width - inner, height - inner, innerR);
                    float well = Coverage(dc);
                    if (well > 0f)
                    {
                        float vi = (y - inner) / Math.Max(1f, height - (2f * inner));
                        float depth = -dc / innerR;
                        var w = new Color(wellBottom);
                        w.Mix(wellTop, Clamp01(1f - vi));
                        w.Mix(line, 0.45f * Clamp01((0.35f - vi) * 3f));
                        w.Mix(line, 0.3f * Clamp01(1f - (depth / 0.2f)));
                        col.Mix(w.ToRgba(), well);
                    }

                    col.Mix(line, 0.6f * Clamp01(1f - (Math.Abs(dc) / Math.Max(1f, height * 0.02f))));
                    Put(pixels, width, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>
        /// A glossy tube (a fill or a bead): <paramref name="top"/> over <paramref name="face"/> over <paramref name="deep"/>,
        /// a long highlight along its upper third, a gloss dot near its left end and a thin outline of the deep colour;
        /// with <paramref name="stripes"/>, diagonal candy stripes of <paramref name="stripe"/>; with
        /// <paramref name="bubbles"/>, a liquid's rising bubbles and a bright meniscus at its right end; with
        /// <paramref name="flowers"/>, small white flowers along it.
        /// </summary>
        public static byte[] LabTube(int width, int height, Rgba top, Rgba face, Rgba deep, float radius = -1f, bool stripes = false, Rgba stripe = default,
            bool bubbles = false, bool flowers = false)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float rr = radius < 0f ? height / 2f : radius;
            float line = Math.Max(1f, height * 0.06f);
            float period = height * 0.9f;
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float d = RoundRect(x, y, 0.5f, 0.5f, width - 0.5f, height - 0.5f, rr);
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    float v = y / height;
                    var col = new Color(face);
                    if (stripes)
                    {
                        float s = ((x + y) % period) / period;
                        float band = Clamp01((Math.Abs(s - 0.5f) - 0.22f) * height * 0.3f);
                        col.Mix(stripe, 1f - band);
                    }

                    if (flowers)
                    {
                        float cell = height * 1.7f;
                        float fx = ((x % cell) + cell) % cell - (cell * 0.5f);
                        float fy = y - (height * 0.5f);
                        float a = (float)Math.Atan2(fy, fx);
                        float petal = height * (0.27f + (0.09f * (float)Math.Cos(5f * a)));
                        float pd = Length(fx, fy) - petal;
                        col.Mix(Rgba.White, 0.95f * Clamp01(0.5f - pd));
                        col.Mix(Rgba.FromHex("#FFD54A"), Clamp01(0.5f - (Length(fx, fy) - (height * 0.1f))));
                    }

                    col.Mix(top, 0.8f * Clamp01((0.5f - v) * 2.2f));
                    col.Mix(deep, Clamp01((v - 0.58f) * 2.4f));
                    if (bubbles)
                    {
                        for (int i = 0; i < 9; i++)
                        {
                            float bx = width * Hash(i, 3, 17) * 0.94f + (height * 0.3f);
                            float by = height * (0.3f + (0.45f * Hash(i, 5, 23)));
                            float br = height * (0.06f + (0.07f * Hash(i, 7, 29)));
                            float bd = Math.Abs(Length(x - bx, y - by) - br);
                            col.Mix(Rgba.White, 0.75f * Clamp01(1f - (bd / Math.Max(1f, height * 0.025f))));
                            col.Mix(Rgba.White, 0.2f * Clamp01(0.5f - (Length(x - bx, y - by) - br)));
                        }

                        // The meniscus: a bright edge at the liquid's right end.
                        float m = (width - x) / Math.Max(1f, height * 0.16f);
                        col.Mix(top.Lighten(0.5f), 0.7f * Clamp01(1f - m) * Clamp01(1f - (Math.Abs(v - 0.5f) / 0.45f)));
                    }

                    float hl = RoundRect(x, y, height * 0.32f, height * 0.12f, width - (height * 0.32f), height * 0.34f, height * 0.11f);
                    col.Mix(Rgba.White, 0.55f * Clamp01(0.5f - (hl / Math.Max(1f, height * 0.07f))));
                    float dot = Length(x - (height * 0.42f), y - (height * 0.28f)) - (height * 0.07f);
                    col.Mix(Rgba.White, 0.8f * Clamp01(0.5f - dot));
                    col.Mix(deep.Darken(0.25f), Clamp01(1f - ((-d) / line)));
                    Put(pixels, width, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>
        /// A glass tube or bulb: a dark outline, a pale blue glass body clearer in its middle, a white specular streak
        /// along its top and a softer reflection along its bottom; alpha lower in the middle, so what is inside shows.
        /// Drawn over the fill.
        /// </summary>
        public static byte[] LabGlass(int width, int height, Rgba line, Rgba tint)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float rr = Math.Min(width, height) / 2f;
            float outline = Math.Max(2f, Math.Min(width, height) * 0.07f);
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float d = RoundRect(x, y, 0.5f, 0.5f, width - 0.5f, height - 0.5f, rr);
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    float v = y / height;
                    float depth = -d / rr;
                    float alpha = 0.12f + (0.55f * Clamp01(1f - (depth / 0.28f)));
                    var col = new Color(tint);
                    // The specular streak along the top and the soft reflection along the bottom.
                    float streak = RoundRect(x, y, rr * 0.55f, height * 0.12f, width - (rr * 0.9f), height * 0.27f, height * 0.08f);
                    float s = Clamp01(0.5f - (streak / Math.Max(1f, height * 0.04f)));
                    col.Mix(Rgba.White, s);
                    alpha = Math.Max(alpha, 0.85f * s);
                    float low = Clamp01(1f - (Math.Abs(v - 0.8f) / 0.06f)) * Clamp01((depth - 0.05f) * 6f);
                    col.Mix(Rgba.White, 0.6f * low);
                    alpha = Math.Max(alpha, 0.35f * low);
                    float o = Clamp01(1f - ((-d) / outline));
                    col.Mix(line, o);
                    alpha = Math.Max(alpha, o);
                    Put(pixels, width, px, py, col, body * alpha);
                }
            });

            return pixels;
        }

        /// <summary>
        /// A rounded panel of sun rays: <paramref name="count"/> rays of <paramref name="ray"/> over <paramref name="inner"/>
        /// at the centre (<paramref name="cx"/>, <paramref name="cy"/> as shares), darkening to <paramref name="outer"/> at
        /// the edges, its corners <paramref name="radius"/>.
        /// </summary>
        public static byte[] LabRays(int width, int height, float radius, Rgba inner, Rgba ray, Rgba outer, int count, float cx = 0.5f, float cy = 0.5f)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float ox = width * cx, oy = height * cy;
            float reach = Math.Max(width, height) * 0.75f;
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float d = RoundRect(x, y, 0.5f, 0.5f, width - 0.5f, height - 0.5f, radius);
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    float dx = x - ox, dy = y - oy;
                    float dist = Clamp01(Length(dx, dy) / reach);
                    float angle = (float)Math.Atan2(dy, dx);
                    float r = 0.5f + (0.5f * (float)Math.Cos(count * angle));
                    r = Clamp01((r - 0.5f) * 5f);
                    var col = new Color(inner);
                    col.Mix(outer, Smooth(dist));
                    col.Mix(ray, r * 0.55f * (1f - (dist * 0.6f)));
                    col.Mix(Rgba.White, 0.5f * Clamp01(1f - (dist / 0.25f)));
                    Put(pixels, width, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>A soft round glow of <paramref name="color"/>, strongest in its middle, fading out to its edge.</summary>
        public static byte[] LabGlow(int size, Rgba color)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f;
            for (int py = 0; py < size; py++)
            {
                for (int px = 0; px < size; px++)
                {
                    float t = Clamp01(1f - (Length(px + 0.5f - c, py + 0.5f - c) / c));
                    Put(pixels, size, px, py, new Color(color), t * t * (color.A / 255f));
                }
            }

            return pixels;
        }

        /// <summary>A four-pointed sparkle of <paramref name="color"/> with a white core.</summary>
        public static byte[] LabSparkle(int size, Rgba color)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f;
            for (int py = 0; py < size; py++)
            {
                for (int px = 0; px < size; px++)
                {
                    float x = Math.Abs(px + 0.5f - c) / c, y = Math.Abs(py + 0.5f - c) / c;
                    // A star: |x|^0.5 + |y|^0.5 <= 1.
                    float s = (float)(Math.Sqrt(x) + Math.Sqrt(y));
                    float cover = Clamp01((1f - s) * c * 0.5f);
                    if (cover <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(color);
                    col.Mix(Rgba.White, Clamp01(1f - (s / 0.6f)));
                    Put(pixels, size, px, py, col, cover);
                }
            }

            return pixels;
        }

        /// <summary>
        /// A ribbon banner: a band arched up by <paramref name="arch"/> (share of the height) with its two folded tails
        /// behind its ends, the face <paramref name="face"/> lit from above (<paramref name="top"/>), the tails and folds
        /// <paramref name="deep"/>, outlined in <paramref name="line"/>.
        /// </summary>
        public static byte[] LabRibbon(int width, int height, Rgba face, Rgba top, Rgba deep, Rgba line, float arch = 0.12f)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float tail = width * 0.13f;
            float bandTop = height * 0.08f, bandH = height * 0.62f;
            float outline = Math.Max(2f, height * 0.045f);
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float u = x / width;
                    float lift = height * arch * (1f - (4f * (u - 0.5f) * (u - 0.5f)));
                    // The band: from tail*0.6 to width - tail*0.6, top curved.
                    float bl = tail * 0.62f, br = width - (tail * 0.62f);
                    float t = bandTop + (height * arch) - lift;
                    float b = t + bandH;
                    float dBand = Math.Max(Math.Max(bl - x, x - br), Math.Max(t - y, y - b));
                    // The tails: lower, behind, each with a V notch at its outer end.
                    float tt = t + (bandH * 0.32f), tb = tt + (bandH * 0.86f);
                    float dTail = float.MaxValue;
                    if (x < tail * 1.4f || x > width - (tail * 1.4f))
                    {
                        float xo = x < width / 2f ? x : width - x;
                        float notch = (tb - tt) * 0.5f;
                        float mid = (tt + tb) / 2f;
                        float vcut = (notch * 0.9f) - Math.Abs(y - mid) - xo;
                        dTail = Math.Max(Math.Max(tt - y, y - tb), Math.Max(xo - (tail * 1.4f), vcut));
                    }

                    float d = Math.Min(dBand, dTail);
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(line);
                    bool onBand = dBand <= dTail + 0.5f || dBand < 0f;
                    if (onBand && dBand < 0f)
                    {
                        float v = (y - t) / bandH;
                        var f = new Color(face);
                        f.Mix(top, Clamp01((0.5f - v) * 2f));
                        f.Mix(deep, 0.5f * Clamp01((v - 0.65f) * 3f));
                        f.Mix(Rgba.White, 0.35f * Clamp01(1f - (Math.Abs(v - 0.18f) / 0.07f)));
                        col.Mix(f.ToRgba(), Coverage(dBand + outline));
                    }
                    else if (dTail < 0f)
                    {
                        var f = new Color(deep);
                        f.Mix(face, 0.25f * Clamp01(1f - ((y - tt) / Math.Max(1f, tb - tt))));
                        col.Mix(f.ToRgba(), Coverage(dTail + outline));
                    }

                    Put(pixels, width, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>A leaf, pointing right, <paramref name="width"/> × <paramref name="height"/>: green lit from above with a lighter vein.</summary>
        public static byte[] LabLeaf(int width, int height, Rgba face, Rgba top, Rgba line)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float cy = height / 2f;
            float outline = Math.Max(1.5f, height * 0.08f);
            for (int py = 0; py < height; py++)
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float u = x / width;
                    float half = height * 0.48f * (float)Math.Sin(Math.PI * Math.Pow(u, 0.8));
                    float d = Math.Abs(y - cy) - half;
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(line);
                    var f = new Color(face);
                    f.Mix(top, Clamp01((cy - y) / Math.Max(1f, half)));
                    f.Mix(top.Lighten(0.4f), 0.6f * Clamp01(1f - (Math.Abs(y - cy) / Math.Max(1f, height * 0.05f))) * Clamp01(u * 4f) * Clamp01((0.92f - u) * 8f));
                    col.Mix(f.ToRgba(), Coverage(d + outline));
                    Put(pixels, width, px, py, col, body);
                }
            }

            return pixels;
        }
    }
}
