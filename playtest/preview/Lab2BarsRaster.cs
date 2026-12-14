using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The design lab's second round of progress bars (the owner's word of 2026-12-14 on round 1: "too dry"; frame 410):
    /// richer engine-free rasters in the kit's manner (lit from the upper left, straight alpha), compiled into the preview
    /// only: bevelled frames with real light on their rims, glossy jelly fills with a shine sweep, medallions, starbursts,
    /// chunky stars, gems in bezels, a crown, a satin ribbon with stitching, water drops, a leafy vine and soft shadows.
    /// </summary>
    public static partial class UiRaster
    {
        // The light: from the upper left and in front (normalised).
        private const float Lab2BarsLx = -0.42f, Lab2BarsLy = -0.74f, Lab2BarsLz = 0.53f;

        /// <summary>
        /// How lit a bevelled surface is: <paramref name="nx"/>, <paramref name="ny"/> its outward direction on the picture,
        /// <paramref name="tilt"/> how far it leans that way (1 facing out, 0 flat, -1 facing in). About -0.5 to 0.95.
        /// </summary>
        private static float Lab2BarsShade(float nx, float ny, float tilt)
        {
            float t = Clamp(tilt, -1f, 1f) * 0.92f;
            float z = (float)Math.Sqrt(Math.Max(0f, 1f - (t * t)));
            return (nx * t * Lab2BarsLx) + (ny * t * Lab2BarsLy) + (z * Lab2BarsLz);
        }

        /// <summary>A material from its shade: <paramref name="deep"/> in the dark, <paramref name="mid"/> flat, <paramref name="light"/> lit, white at the specular peak; <paramref name="metal"/> bands it as polished gold.</summary>
        private static Color Lab2BarsRamp(float shade, Rgba deep, Rgba mid, Rgba light, bool metal, float specular = 0.8f)
        {
            var c = new Color(mid);
            if (metal)
            {
                // Polished gold in four stops: a burnt edge, the deep, the face and a pale highlight, then a white specular.
                float s = shade;
                c = new Color(deep.Darken(0.42f));
                c.Mix(deep, Smooth(Clamp01((s + 0.05f) / 0.35f)));
                c.Mix(mid, Smooth(Clamp01((s - 0.3f) / 0.28f)));
                c.Mix(light, Smooth(Clamp01((s - 0.6f) / 0.25f)));
                c.Mix(Rgba.White, specular * Clamp01((s - 0.88f) * 9f));
                return c;
            }

            c.Mix(deep, Clamp01((0.5f - shade) * 1.6f));
            c.Mix(light, Clamp01((shade - 0.56f) * 2.8f));
            c.Mix(Rgba.White, specular * Clamp01((shade - 0.84f) * 7f));
            return c;
        }

        private static float Lab2BarsFrac(float v) => v - (float)Math.Floor(v);

        /// <summary>A soft shadow: a rounded rectangle <paramref name="blur"/> px soft inside the picture, <paramref name="alpha"/> dark.</summary>
        public static byte[] Lab2BarsShadow(int width, int height, float radius, float blur, float alpha, Rgba color)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float d = RoundRect(x, y, blur, blur, width - blur, height - blur, radius);
                    float a = Smooth(Clamp01(0.5f - (d / (blur * 2f))));
                    if (a > 0f)
                    {
                        Put(pixels, width, px, py, new Color(color), a * alpha);
                    }
                }
            });

            return pixels;
        }

        /// <summary>
        /// A bar's frame: a dark outline (<paramref name="outlineShare"/> of the height), a rounded rim
        /// (<paramref name="rimShare"/>) lit as a torus (<paramref name="metal"/>: polished gold), a dark line
        /// (<paramref name="lineShare"/>) and the well pressed in, <paramref name="wellTop"/> to <paramref name="wellBottom"/>
        /// with an inner shadow under its top; <paramref name="pattern"/> 1 quilts it as velvet with gold buttons, 2 makes it
        /// glass, 3 mottles it as dark soil.
        /// </summary>
        public static byte[] Lab2BarsFrame(int width, int height, float outlineShare, float rimShare, float lineShare, Rgba line,
            Rgba rimDeep, Rgba rimMid, Rgba rimLight, Rgba wellTop, Rgba wellBottom, int pattern = 0, bool metal = false, Rgba accent = default, Rgba stripe = default, Rgba inner = default)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float rr = height / 2f;
            float o = height * outlineShare, r = height * rimShare, l = height * lineShare;
            float wi = o + r + l;
            float wh = Math.Max(1f, height - (2f * wi));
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

                    var col = new Color(line);
                    if (r > 0f)
                    {
                        float gx = RoundRect(x + 1f, y, 0.5f, 0.5f, width - 0.5f, height - 0.5f, rr) - RoundRect(x - 1f, y, 0.5f, 0.5f, width - 0.5f, height - 0.5f, rr);
                        float gy = RoundRect(x, y + 1f, 0.5f, 0.5f, width - 0.5f, height - 0.5f, rr) - RoundRect(x, y - 1f, 0.5f, 0.5f, width - 0.5f, height - 0.5f, rr);
                        float gl = Math.Max(1e-4f, Length(gx, gy));
                        float across = Clamp01(((-d) - o) / r);
                        float shade = Lab2BarsShade(gx / gl, gy / gl, 1f - (2f * across));
                        Color rim = Lab2BarsRamp(shade, rimDeep, rimMid, rimLight, metal);
                        if (stripe.A > 0)
                        {
                            // Candy-cane stripes wound round the rim, lit as the rim is.
                            float sb = Lab2BarsFrac((x - (y * 0.58f)) / (height * 1.3f));
                            float band = Clamp01((Math.Abs(sb - 0.5f) - 0.3f) * height * 0.3f);
                            Color st = Lab2BarsRamp(shade, stripe.Darken(0.4f), stripe, stripe.Lighten(0.5f), false);
                            rim.Mix(st.ToRgba(), band);
                        }

                        if (metal)
                        {
                            // Fine brushed streaks along the rim.
                            rim.Scale(0.95f + (0.1f * Noise(x / (height * 2.2f), y / (height * 0.035f), 7)));
                        }

                        // A crisp specular line along the rim's lit crest (upper half only).
                        float crest = Math.Abs(((-d) - o) - (r * 0.32f));
                        float up = Clamp01((-gy / gl) * 1.4f);
                        rim.Mix(Rgba.White, (metal ? 0.9f : 0.6f) * up * Clamp01(1f - (crest / Math.Max(1f, height * 0.018f))));

                        col.Mix(rim.ToRgba(), Coverage(d + o));
                        col.Mix(inner.A > 0 ? inner : line, Coverage(d + o + r));
                        if (inner.A > 0)
                        {
                            col.Mix(line, 0.85f * Coverage(d + o + r + l - 1.2f));
                        }
                    }

                    float dw = d + wi;
                    float well = Coverage(dw);
                    if (well > 0f)
                    {
                        float vy = Clamp01((y - wi) / wh);
                        var w = new Color(wellBottom);
                        w.Mix(wellTop, Clamp01(1f - vy));
                        if (pattern == 1)
                        {
                            // Quilted velvet: diamond cushions, darker seams, a gold button where seams cross.
                            float cell = wh * 0.95f;
                            float u = (x + y) / cell, v = (x - y) / cell;
                            float fu = Lab2BarsFrac(u), fv = Lab2BarsFrac(v);
                            float seam = Math.Min(Math.Min(fu, 1f - fu), Math.Min(fv, 1f - fv));
                            float cushion = Smooth(Clamp01(seam / 0.35f));
                            w = new Color(wellBottom);
                            // Each tuft lit at its upper left, shaded at its lower right.
                            float lit = (1f - fu) * 0.55f + (fv * 0.45f);
                            w.Mix(wellBottom.Lighten(0.28f), 0.9f * cushion * Clamp01((lit - 0.45f) * 2.2f));
                            w.Mix(wellTop, 0.85f * Clamp01((0.5f - lit) * 2.2f));
                            w.Mix(line, 0.7f * Clamp01(1f - (seam / 0.06f)));
                            float bu = Math.Min(fu, 1f - fu) * cell, bv = Math.Min(fv, 1f - fv) * cell;
                            float br = Math.Max(2.6f, wh * 0.085f);
                            float bl = Length(bu, bv) / 1.4142f;
                            if (bl < br + 1f)
                            {
                                var g = new Color(accent.Darken(0.25f));
                                g.Mix(accent, Clamp01(1f - (bl / br)) * 1.4f);
                                g.Mix(Rgba.White, 0.85f * Clamp01(1f - (Length(bu - (br * 0.0f), bv) / (br * 0.4f))) * Clamp01(fu < 0.5f ? 1f : 0.3f));
                                w.Mix(line, 0.6f * Coverage(bl - br - 1f));
                                w.Mix(g.ToRgba(), Coverage(bl - br));
                            }
                        }
                        else if (pattern == 2)
                        {
                            // Glass: a few faint rising bubbles and a cool sheen.
                            for (int i = 0; i < 7; i++)
                            {
                                float bx = width * (0.12f + (0.8f * Hash(i, 11, 3)));
                                float by = wi + (wh * (0.3f + (0.45f * Hash(i, 13, 5))));
                                float br = wh * (0.05f + (0.06f * Hash(i, 17, 7)));
                                float bd = Math.Abs(Length(x - bx, y - by) - br);
                                w.Mix(Rgba.White, 0.55f * Clamp01(1f - (bd / Math.Max(1f, wh * 0.03f))));
                            }
                        }
                        else if (pattern == 3)
                        {
                            // Soil: mottled, dark speckles and a few lighter grains, pebbles in the empty part.
                            float n = Noise(x / (wh * 0.22f), y / (wh * 0.22f), 21);
                            w.Scale(0.82f + (0.32f * n));
                            float gs = wh * 0.14f;
                            int gx = (int)Math.Floor(x / gs), gy = (int)Math.Floor(y / gs);
                            for (int k = 0; k < 2; k++)
                            {
                                float sx = (gx + Hash(gx, gy, 31 + k)) * gs, sy = (gy + Hash(gx, gy, 41 + k)) * gs;
                                float sr = gs * (0.12f + (0.18f * Hash(gx, gy, 51 + k)));
                                bool light = Hash(gx, gy, 61 + k) > 0.78f;
                                w.Mix(light ? wellBottom.Lighten(0.3f) : line.Darken(0.2f), (light ? 0.7f : 0.8f) * Coverage(Length(x - sx, y - sy) - sr));
                            }

                            foreach ((float u, float vv, float rw, float rh) in new[] { (0.66f, 0.68f, 0.07f, 0.2f), (0.735f, 0.74f, 0.045f, 0.13f), (0.86f, 0.62f, 0.06f, 0.17f) })
                            {
                                float cx = width * u, cy = wi + (wh * vv);
                                float ex = (x - cx) / (wh * rw * 2.2f), ey = (y - cy) / (wh * rh);
                                float pd = (Length(ex, ey) - 1f) * wh * rh;
                                if (pd < 1.5f)
                                {
                                    var pc = new Color(Rgba.FromHex("#9C8B78"));
                                    pc.Mix(Rgba.FromHex("#D8CBB8"), Clamp01(-(ex + ey) * 0.8f));
                                    pc.Mix(Rgba.FromHex("#5E4E3E"), Clamp01((ex + ey) * 0.9f));
                                    w.Mix(line, 0.7f * Coverage(pd - 1f));
                                    w.Mix(pc.ToRgba(), Coverage(pd));
                                }
                            }
                        }
                        else if (pattern == 5)
                        {
                            // Sugar: tiny four-point crystals scattered over the well.
                            float gs = wh * 0.42f;
                            int gx = (int)Math.Floor(x / gs), gy = (int)Math.Floor(y / gs);
                            for (int k = 0; k < 2; k++)
                            {
                                float sx = (gx + Hash(gx, gy, 71 + k)) * gs, sy = (gy + Hash(gx, gy, 81 + k)) * gs;
                                float ss = Math.Max(1.6f, wh * (0.05f + (0.06f * Hash(gx, gy, 91 + k))));
                                float ax = Math.Abs(x - sx) / ss, ay = Math.Abs(y - sy) / ss;
                                float star = (float)(Math.Sqrt(ax) + Math.Sqrt(ay));
                                w.Mix(Rgba.White, 0.6f * Clamp01((1f - star) * ss * 0.8f));
                            }
                        }

                        // Pressed in: dark under its top edge and round its sides, a faint light along its bottom.
                        w.Mix(line, 0.62f * Clamp01(1f - ((y - wi) / (wh * 0.42f))));
                        w.Mix(line, 0.4f * Clamp01(1f - ((-dw) / (wh * 0.16f))));
                        w.Mix(wellTop.Lighten(0.35f), 0.35f * Clamp01((vy - 0.8f) * 5f) * Clamp01((-dw) / (wh * 0.06f)));
                        col.Mix(w.ToRgba(), well);
                    }

                    Put(pixels, width, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>
        /// A glossy jelly fill: <paramref name="top"/> over <paramref name="face"/> over <paramref name="deep"/> as a
        /// cylinder, a bounce light along its bottom, a crisp gloss band along its top, gloss dots at its left end, a shine
        /// sweep (two bright slanted bands) at <paramref name="sweep"/> of its length (below 0: none), a bright cap at its
        /// leading end; <paramref name="pattern"/> 1 diagonal candy stripes, 2 rising bubbles, 3 little white flowers,
        /// 4 twinkles; with <paramref name="wave"/> its leading end is a wavy water front with foam.
        /// </summary>
        public static byte[] Lab2BarsJelly(int width, int height, Rgba top, Rgba face, Rgba deep, float sweep, int pattern, Rgba patternColor, bool wave = false)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float rr = height / 2f;
            float line = Math.Max(1.2f, height * 0.05f);
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float d;
                    float front = width;
                    if (wave)
                    {
                        float amp = height * 0.11f;
                        front = width - amp - 0.5f + (amp * (float)Math.Sin((y / height * 6.283f * 1.4f) + 0.8f));
                        d = Math.Max(RoundRect(x, y, 0.5f, 0.5f, width + height, height - 0.5f, rr), x - front);
                    }
                    else
                    {
                        d = RoundRect(x, y, 0.5f, 0.5f, width - 0.5f, height - 0.5f, rr);
                    }

                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    float v = y / height;
                    var col = new Color(face);
                    if (pattern == 1)
                    {
                        float period = height * 1.1f;
                        float s = Lab2BarsFrac((x + (y * 0.9f)) / period);
                        col.Mix(patternColor, Clamp01((0.5f - Math.Abs(s - 0.5f) - 0.22f) * height * 0.25f));
                    }
                    else if (pattern == 3)
                    {
                        // Daisies at irregular steps, each with a soft shadow, petals lit from the upper left.
                        float cell = height * 2.3f;
                        float row = (float)Math.Floor(x / cell);
                        for (int k = -1; k <= 1; k++)
                        {
                            int ri = (int)row + k;
                            if (Hash(ri, 5, 3) < 0.22f)
                            {
                                continue;
                            }

                            float fcx = (ri + 0.25f + (0.5f * Hash(ri, 3, 7))) * cell;
                            float fcy = height * (0.42f + (0.22f * Hash(ri, 3, 9)));
                            float sc = 0.8f + (0.35f * Hash(ri, 9, 2));
                            float fx = x - fcx, fy = y - fcy;
                            float rot = Hash(ri, 4, 4) * 1.2f;
                            float a = (float)Math.Atan2(fy, fx) + rot;
                            float petal = height * sc * (0.21f + (0.08f * (float)Math.Cos(5f * a)));
                            float sh = Length(fx - (height * 0.05f), fy - (height * 0.07f)) - petal;
                            col.Mix(deep.Darken(0.3f), 0.35f * Clamp01(1f - (sh / (height * 0.06f))) * Clamp01(-sh / (height * 0.06f) + 1f));
                            float pd = Length(fx, fy) - petal;
                            if (pd < 1f)
                            {
                                var pc = new Color(patternColor);
                                pc.Mix(Rgba.FromHex("#D9E6F2"), Clamp01((fx + fy) / (petal * 1.4f)) * 0.8f);
                                pc.Mix(Rgba.FromHex("#9FB0A0"), 0.6f * Clamp01(1f - (Math.Abs(pd) / 1.5f)));
                                col.Mix(pc.ToRgba(), Coverage(pd));
                                float cd = Length(fx, fy) - (height * sc * 0.085f);
                                var cc = new Color(Rgba.FromHex("#FFC93A"));
                                cc.Mix(Rgba.FromHex("#E07A00"), Clamp01((fx + fy) / (height * sc * 0.12f)));
                                cc.Mix(Rgba.FromHex("#FFF3A6"), Clamp01(-(fx + fy) / (height * sc * 0.1f)));
                                col.Mix(cc.ToRgba(), Coverage(cd));
                            }
                        }
                    }

                    if (pattern == 5)
                    {
                        // Ruby facets: slanted bands alternately lit and shaded, a sharp bright edge on each.
                        float fp = height * 0.95f;
                        float ff = Lab2BarsFrac((x + (y * 0.55f)) / fp);
                        int fi = (int)Math.Floor((x + (y * 0.55f)) / fp);
                        bool litFacet = (fi & 1) == 0;
                        col.Mix(litFacet ? top : deep, litFacet ? 0.35f : 0.3f);
                        col.Mix(Rgba.White, 0.55f * Clamp01(1f - (ff * fp / Math.Max(1f, height * 0.035f))) * (litFacet ? 1f : 0.5f));
                        float g2 = Lab2BarsFrac((x - (y * 0.9f)) / (fp * 1.7f));
                        col.Mix(deep, 0.25f * Clamp01(1f - (Math.Abs(g2 - 0.5f) / 0.04f)));
                    }

                    // The cylinder: lit top, deep bottom, a bounce light just above the bottom edge.
                    col.Mix(top, 0.85f * Clamp01((0.52f - v) * 2.3f));
                    col.Mix(deep, Clamp01((v - 0.56f) * 2.6f));
                    col.Mix(face.Lighten(0.3f), 0.45f * Clamp01(1f - (Math.Abs(v - 0.84f) / 0.07f)));
                    if (pattern == 2)
                    {
                        // Caustics: a soft ripple of light over the water's top two thirds.
                        float rp = (float)(Math.Sin((x / height * 3.1f) + (2.2f * Math.Sin(y / height * 5.3f))) * Math.Sin((y / height * 6.7f) + (x / height * 1.3f)));
                        col.Mix(Rgba.White, 0.32f * Clamp01((rp - 0.5f) * 3f) * Clamp01((0.8f - v) * 3f));
                        for (int i = 0; i < 4; i++)
                        {
                            float bx = (width - (height * 1.4f)) * ((i + 0.3f + (0.4f * Hash(i, 61, 3))) / 4f) + (height * 0.4f);
                            float by = height * (0.38f + (0.32f * Hash(i, 63, 5)));
                            float br = height * (0.13f + (0.08f * Hash(i, 67, 7)));
                            float dist = Length(x - bx, y - by);
                            float bd = Math.Abs(dist - br);
                            col.Mix(Rgba.White, 0.75f * Clamp01(1f - (bd / Math.Max(1f, height * 0.03f))));
                            col.Mix(top, 0.35f * Coverage(dist - br));
                            col.Mix(Rgba.White, 0.95f * Coverage(Length(x - bx + (br * 0.4f), y - by + (br * 0.38f)) - (br * 0.28f)));
                        }

                        for (int i = 0; i < 9; i++)
                        {
                            float bx = (width - height) * Hash(i, 3, 17) + (height * 0.5f);
                            float by = height * (0.28f + (0.5f * Hash(i, 5, 23)));
                            float br = height * (0.05f + (0.08f * Hash(i, 7, 29)));
                            float dist = Length(x - bx, y - by);
                            float bd = Math.Abs(dist - br);
                            col.Mix(Rgba.White, 0.8f * Clamp01(1f - (bd / Math.Max(1f, height * 0.022f))));
                            col.Mix(Rgba.White, 0.18f * Coverage(dist - br));
                            col.Mix(Rgba.White, 0.9f * Coverage(Length(x - bx + (br * 0.35f), y - by + (br * 0.35f)) - (br * 0.25f)));
                        }
                    }
                    else if (pattern == 4)
                    {
                        for (int i = 0; i < 10; i++)
                        {
                            float sx = (width - height) * Hash(i, 31, 4) + (height * 0.5f);
                            float sy = height * (0.35f + (0.4f * Hash(i, 37, 6)));
                            float ss = height * (0.07f + (0.08f * Hash(i, 41, 8)));
                            float ax = Math.Abs(x - sx) / ss, ay = Math.Abs(y - sy) / ss;
                            float star = (float)(Math.Sqrt(ax) + Math.Sqrt(ay));
                            col.Mix(Rgba.White, 0.95f * Clamp01((1f - star) * ss * 0.6f));
                        }
                    }

                    // The gloss band, crisp below and soft at its ends; two gloss dots at the left end.
                    float hl = RoundRect(x, y, height * 0.36f, height * 0.1f, width - (height * 0.42f), height * 0.33f, height * 0.12f);
                    col.Mix(Rgba.White, (0.35f + (0.35f * Clamp01((0.3f - v) * 5f))) * Coverage(hl));
                    col.Mix(Rgba.White, 0.95f * Coverage(Length((x - (height * 0.34f)) / 1.6f, y - (height * 0.24f)) - (height * 0.065f)));
                    col.Mix(Rgba.White, 0.9f * Coverage(Length(x - (height * 0.62f), y - (height * 0.23f)) - (height * 0.04f)));
                    if (sweep >= 0f)
                    {
                        // The shine sweep: a wide soft band and a thin bright one beside it, slanted.
                        float s = (x - (sweep * width)) + ((y - (height * 0.5f)) * 0.7f);
                        col.Mix(Rgba.White, 0.42f * Clamp01(1f - (Math.Abs(s) / (height * 0.24f))));
                        col.Mix(Rgba.White, 0.6f * Clamp01(1f - (Math.Abs(s - (height * 0.42f)) / (height * 0.06f))));
                    }

                    if (wave)
                    {
                        // A foam crest along the front and a few foam blobs riding it.
                        float f = front - x;
                        col.Mix(Rgba.FromHex("#E8FBFF"), 0.95f * Clamp01(1f - (f / Math.Max(1f, height * 0.11f))));
                        col.Mix(top.Lighten(0.4f), 0.55f * Clamp01(1f - (f / Math.Max(1f, height * 0.3f))));
                        for (int i = 0; i < 3; i++)
                        {
                            float fy = height * (0.25f + (0.25f * i));
                            float fxp = width - (height * (0.2f + (0.12f * Hash(i, 71, 1))));
                            float fr = height * (0.08f + (0.04f * Hash(i, 73, 3)));
                            col.Mix(Rgba.FromHex("#F4FDFF"), 0.95f * Coverage(Length(x - fxp, y - fy) - fr));
                        }
                    }
                    else
                    {
                        // The leading end's bright cap.
                        float e = (width - x) / Math.Max(1f, height * 0.35f);
                        col.Mix(top.Lighten(0.45f), 0.45f * Clamp01(1f - e) * Clamp01((0.75f - v) * 2f) * Clamp01((-d) / (height * 0.08f)));
                    }

                    col.Mix(deep.Darken(0.35f), Clamp01(1f - ((-d) / line)));
                    Put(pixels, width, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>
        /// A round medallion: a dark outline, a bevelled ring (<paramref name="ringShare"/> of the radius; with
        /// <paramref name="scallops"/>, a scalloped rosette edge; <paramref name="metal"/>: polished gold) and an inner disc
        /// pressed in, <paramref name="innerTop"/> in its middle to <paramref name="innerEdge"/> at its rim, with a glassy
        /// crescent of light over its top.
        /// </summary>
        public static byte[] Lab2BarsMedal(int size, float ringShare, Rgba line, Rgba ringDeep, Rgba ringMid, Rgba ringLight, Rgba innerTop, Rgba innerEdge,
            int scallops = 0, bool metal = false)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f;
            float rOut = c - 1f;
            float amp = scallops > 0 ? size * 0.035f : 0f;
            float o = Math.Max(1.5f, size * 0.035f);
            float ring = rOut * ringShare;
            float ri = rOut - amp * 2f - o - ring;
            float lw = Math.Max(1f, size * 0.018f);
            Rows(size, size, py =>
            {
                float y = py + 0.5f - c;
                for (int px = 0; px < size; px++)
                {
                    float x = px + 0.5f - c;
                    float len = Math.Max(1e-3f, Length(x, y));
                    float edge = rOut;
                    if (scallops > 0)
                    {
                        float a = (float)Math.Atan2(y, x);
                        edge = rOut - (amp * (1f - Math.Abs((float)Math.Cos(scallops * a * 0.5f))) * 2f);
                    }

                    float d = len - edge;
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    float nx = x / len, ny = y / len;
                    var col = new Color(line);
                    float across = Clamp01((len - ri - lw) / Math.Max(1f, edge - o - ri - lw));
                    // across: 0 at the inner edge, 1 at the outer; the ring leans out at its outer half.
                    float shade = Lab2BarsShade(nx, ny, (2f * across) - 1f);
                    Color rim = Lab2BarsRamp(shade, ringDeep, ringMid, ringLight, metal);
                    col.Mix(rim.ToRgba(), Coverage(d + o));
                    col.Mix(line, Coverage(len - ri - lw));
                    float di = len - ri;
                    float inner = Coverage(di);
                    if (inner > 0f)
                    {
                        var w = new Color(innerEdge);
                        w.Mix(innerTop, Clamp01(1f - (len / ri)) * 1.4f);
                        w.Mix(line, 0.55f * Clamp01(1f - ((y + ri) / (ri * 0.55f))));
                        w.Mix(line, 0.3f * Clamp01(1f - ((-di) / (ri * 0.12f))));
                        // The glassy crescent over the top.
                        float cres = Math.Max(Length(x, y + (ri * 0.18f)) - (ri * 0.86f), -(Length(x, y + (ri * 0.02f) - (ri * 0.08f)) - (ri * 0.9f)));
                        w.Mix(Rgba.White, 0.4f * Coverage(cres) * Clamp01((-y) / ri * 1.6f));
                        col.Mix(w.ToRgba(), inner);
                    }

                    Put(pixels, size, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>
        /// A sunburst: <paramref name="rays"/> rays alternating <paramref name="a"/> and <paramref name="b"/>, fading
        /// outward, over a round glow of <paramref name="glow"/>.
        /// </summary>
        public static byte[] Lab2BarsBurst(int size, Rgba a, Rgba b, Rgba glow, int rays, float strength = 0.85f)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f;
            Rows(size, size, py =>
            {
                float y = py + 0.5f - c;
                for (int px = 0; px < size; px++)
                {
                    float x = px + 0.5f - c;
                    float t = Length(x, y) / c;
                    if (t >= 1f)
                    {
                        continue;
                    }

                    float ang = (float)Math.Atan2(y, x);
                    float f = Lab2BarsFrac((ang / 6.2831853f * rays) + 0.25f);
                    float wedge = Clamp01((Math.Abs(f - 0.5f) - 0.2f) * 10f);
                    var col = new Color(b);
                    col.Mix(a, wedge);
                    float rayA = (wedge * (float)Math.Pow(1f - t, 0.75f)) + ((1f - wedge) * 0.22f * (1f - t));
                    float glowA = Smooth(Clamp01(1f - (t / 0.62f)));
                    col.Mix(glow, glowA);
                    Put(pixels, size, px, py, col, Math.Max(rayA * strength, glowA * 0.95f) * Smooth(Clamp01((1f - t) * 4f)));
                }
            });

            return pixels;
        }

        /// <summary>A spiky seal (a sun badge): <paramref name="points"/> points, bevelled, <paramref name="face"/> lit to <paramref name="light"/>, outlined.</summary>
        public static byte[] Lab2BarsSpiky(int size, int points, Rgba deep, Rgba face, Rgba light, Rgba line)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f;
            float rOut = c - 1f, depth = rOut * 0.16f;
            float o = Math.Max(1.5f, size * 0.03f);
            Rows(size, size, py =>
            {
                float y = py + 0.5f - c;
                for (int px = 0; px < size; px++)
                {
                    float x = px + 0.5f - c;
                    float len = Math.Max(1e-3f, Length(x, y));
                    float a = (float)Math.Atan2(y, x);
                    float f = Lab2BarsFrac(a / 6.2831853f * points);
                    float tri = Math.Abs(f - 0.5f) * 2f;
                    float edge = rOut - depth + (depth * tri);
                    float d = (len - edge) * 0.92f;
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(line);
                    float across = Clamp01(1f - ((-d - o) / (rOut * 0.22f)));
                    float shade = Lab2BarsShade(x / len, y / len, across * 0.9f);
                    // Each point's two halves: one toward the light, one away.
                    shade += (f < 0.5f ? 0.08f : -0.08f) * across;
                    Color s = Lab2BarsRamp(shade, deep, face, light, false, 0.6f);
                    col.Mix(s.ToRgba(), Coverage(d + o));
                    Put(pixels, size, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>The signed distance to a five-pointed star of outer radius <paramref name="r"/> (y up), its inner ratio <paramref name="rf"/>.</summary>
        private static float Lab2BarsStar5(float px, float py, float r, float rf)
        {
            const float k1x = 0.809016994f, k1y = -0.587785252f;
            const float k2x = -k1x, k2y = k1y;
            px = Math.Abs(px);
            float dot1 = Math.Max((k1x * px) + (k1y * py), 0f);
            px -= 2f * dot1 * k1x;
            py -= 2f * dot1 * k1y;
            float dot2 = Math.Max((k2x * px) + (k2y * py), 0f);
            px -= 2f * dot2 * k2x;
            py -= 2f * dot2 * k2y;
            px = Math.Abs(px);
            py -= r;
            float bax = (rf * -k1y) - 0f, bay = (rf * k1x) - 1f;
            float h = Clamp(((px * bax) + (py * bay)) / ((bax * bax) + (bay * bay)), 0f, r);
            float dx = px - (bax * h), dy = py - (bay * h);
            return Length(dx, dy) * Math.Sign((py * bax) - (px * bay));
        }

        /// <summary>
        /// A chunky five-pointed star: faceted (each point's halves lit differently), outlined in <paramref name="line"/>,
        /// with a gloss dot; <paramref name="empty"/> draws its socket instead, pressed in.
        /// </summary>
        public static byte[] Lab2BarsStar(int size, Rgba deep, Rgba face, Rgba light, Rgba line, bool empty)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f;
            float r = c * 0.94f;
            float o = Math.Max(1.5f, size * 0.06f);
            Rows(size, size, py =>
            {
                float y = py + 0.5f - c;
                for (int px = 0; px < size; px++)
                {
                    float x = px + 0.5f - c;
                    float sy = -(y - (c * 0.06f));
                    float d = Lab2BarsStar5(x, sy, r, 0.5f) - (size * 0.04f);
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(line);
                    float a = (float)Math.Atan2(x, sy);
                    float sector = 1.2566371f;
                    float local = a - (sector * (float)Math.Round(a / sector));
                    float tip = a - local;
                    // The facet's outward direction: the point's direction turned toward its half.
                    float fa = tip + (local < 0f ? -1.1f : 1.1f);
                    float nx = (float)Math.Sin(fa), ny = -(float)Math.Cos(fa);
                    float shade = empty ? 0.55f - (0.4f * Lab2BarsShade(nx, ny, 0.6f)) : Lab2BarsShade(nx, ny, 0.6f);
                    Color f = Lab2BarsRamp(shade, deep, face, light, false, 0.5f);
                    if (!empty)
                    {
                        f.Mix(Rgba.White, 0.85f * Coverage(Length(x + (r * 0.2f), y + (r * 0.12f)) - (r * 0.11f)));
                    }

                    col.Mix(f.ToRgba(), Coverage(d + o));
                    Put(pixels, size, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>
        /// A round gem in a gold bezel: the table lighter, eight crown facets lit by their direction, a sparkle; with
        /// <paramref name="empty"/>, the bezel round a dark empty socket.
        /// </summary>
        public static byte[] Lab2BarsGem(int size, Rgba deep, Rgba face, Rgba light, bool empty, Rgba line, Rgba goldDeep, Rgba gold, Rgba goldLight)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f;
            float rOut = c - 1f;
            float o = Math.Max(1.2f, size * 0.06f);
            float bezel = rOut * 0.26f;
            float rg = rOut - o - bezel;
            Rows(size, size, py =>
            {
                float y = py + 0.5f - c;
                for (int px = 0; px < size; px++)
                {
                    float x = px + 0.5f - c;
                    float len = Math.Max(1e-3f, Length(x, y));
                    float d = len - rOut;
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(line);
                    float across = Clamp01((len - rg) / bezel);
                    Color bz = Lab2BarsRamp(Lab2BarsShade(x / len, y / len, (2f * across) - 1f), goldDeep, gold, goldLight, true);
                    col.Mix(bz.ToRgba(), Coverage(d + o));
                    col.Mix(line, Coverage(len - rg - Math.Max(1f, size * 0.03f)));
                    float g = Coverage(len - rg);
                    if (g > 0f)
                    {
                        Color gem;
                        if (empty)
                        {
                            gem = new Color(line.Mix(deep, 0.35f));
                            gem.Mix(Rgba.Black, 0.4f * Clamp01(1f - ((y + rg) / rg)));
                            gem.Mix(light, 0.25f * Clamp01((y / rg) - 0.4f));
                        }
                        else
                        {
                            float a = (float)Math.Atan2(y, x);
                            float sector = 0.7853982f;
                            float mid = sector * ((float)Math.Floor(a / sector) + 0.5f);
                            float table = Math.Max(Math.Abs(x), Math.Abs(y)) * 0.7f + (Math.Abs(x) + Math.Abs(y)) * 0.3f;
                            float shade = table < rg * 0.48f ? 0.62f : Lab2BarsShade((float)Math.Cos(mid), (float)Math.Sin(mid), 0.75f);
                            gem = Lab2BarsRamp(shade, deep, face, light, false, 0.4f);
                            float ax = Math.Abs(x + (rg * 0.32f)) / (rg * 0.42f), ay = Math.Abs(y + (rg * 0.32f)) / (rg * 0.42f);
                            gem.Mix(Rgba.White, Clamp01((1f - (float)(Math.Sqrt(ax) + Math.Sqrt(ay))) * rg * 0.5f));
                        }

                        col.Mix(gem.ToRgba(), g);
                    }

                    Put(pixels, size, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>The signed distance to a polygon (<paramref name="pts"/> x, y pairs).</summary>
        private static float Lab2BarsPolygon(float x, float y, float[] pts)
        {
            int n = pts.Length / 2;
            float dd = float.MaxValue;
            bool inside = false;
            for (int i = 0, j = n - 1; i < n; j = i, i++)
            {
                float ax = pts[j * 2], ay = pts[(j * 2) + 1], bx = pts[i * 2], by = pts[(i * 2) + 1];
                float ex = bx - ax, ey = by - ay, wx = x - ax, wy = y - ay;
                float t = Clamp01(((wx * ex) + (wy * ey)) / Math.Max(1e-6f, (ex * ex) + (ey * ey)));
                float qx = wx - (ex * t), qy = wy - (ey * t);
                dd = Math.Min(dd, (qx * qx) + (qy * qy));
                if (((ay > y) != (by > y)) && (x < (ex * (y - ay) / ey) + ax))
                {
                    inside = !inside;
                }
            }

            return (inside ? -1f : 1f) * (float)Math.Sqrt(dd);
        }

        /// <summary>A gold crown: three points with pearls, a band with three gems, polished and outlined.</summary>
        public static byte[] Lab2BarsCrown(int width, int height, Rgba line, Rgba goldDeep, Rgba gold, Rgba goldLight, Rgba gemA, Rgba gemB)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float w = width, h = height;
            float[] shape =
            {
                w * 0.12f, h * 0.94f, w * 0.08f, h * 0.3f, w * 0.32f, h * 0.55f, w * 0.5f, h * 0.16f,
                w * 0.68f, h * 0.55f, w * 0.92f, h * 0.3f, w * 0.88f, h * 0.94f,
            };
            float o = Math.Max(1.5f, h * 0.05f);
            float pearl = h * 0.115f;
            (float X, float Y)[] pearls = { (w * 0.08f, h * 0.24f), (w * 0.5f, h * 0.1f), (w * 0.92f, h * 0.24f) };
            (float X, Rgba C)[] gems = { (w * 0.3f, gemB), (w * 0.5f, gemA), (w * 0.7f, gemB) };
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float d = Lab2BarsPolygon(x, y, shape) - (o * 0.6f);
                    float dp = float.MaxValue;
                    foreach ((float X, float Y) p in pearls)
                    {
                        dp = Math.Min(dp, Length(x - p.X, y - p.Y) - pearl);
                    }

                    float all = Math.Min(d, dp);
                    float body = Coverage(all);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(line);
                    if (d <= dp)
                    {
                        float gx = Lab2BarsPolygon(x + 1f, y, shape) - Lab2BarsPolygon(x - 1f, y, shape);
                        float gy = Lab2BarsPolygon(x, y + 1f, shape) - Lab2BarsPolygon(x, y - 1f, shape);
                        float gl = Math.Max(1e-4f, Length(gx, gy));
                        float tilt = Clamp01(1f - ((-d - o) / (h * 0.12f)));
                        float shade = Lab2BarsShade(gx / gl, gy / gl, tilt);
                        shade += 0.12f * Clamp01((0.6f - (y / h)) * 2f);
                        Color g = Lab2BarsRamp(shade, goldDeep, gold, goldLight, true);
                        // The band: a darker groove above it.
                        g.Mix(goldDeep, 0.6f * Clamp01(1f - (Math.Abs(y - (h * 0.64f)) / Math.Max(1f, h * 0.025f))));
                        col.Mix(g.ToRgba(), Coverage(d + o));
                        foreach ((float X, Rgba C) gm in gems)
                        {
                            float gr = h * 0.1f;
                            float gd = Length(x - gm.X, y - (h * 0.79f)) - gr;
                            if (gd < 1f)
                            {
                                var gc = new Color(gm.C);
                                gc.Mix(Rgba.White, 0.7f * Coverage(Length(x - gm.X + (gr * 0.3f), y - (h * 0.79f) + (gr * 0.3f)) - (gr * 0.3f)));
                                gc.Mix(gm.C.Darken(0.4f), Clamp01((y - (h * 0.79f)) / gr));
                                col.Mix(line, Coverage(gd - Math.Max(1f, h * 0.025f)));
                                col.Mix(gc.ToRgba(), Coverage(gd));
                            }
                        }
                    }
                    else
                    {
                        float best = float.MaxValue, cx = 0f, cy = 0f;
                        foreach ((float X, float Y) p in pearls)
                        {
                            float l = Length(x - p.X, y - p.Y);
                            if (l < best)
                            {
                                best = l;
                                cx = p.X;
                                cy = p.Y;
                            }
                        }

                        var pc = new Color(Rgba.FromHex("#FFF4F8"));
                        pc.Mix(Rgba.FromHex("#C9A6C9"), Clamp01((((x - cx) + (y - cy)) / pearl) * 0.7f + 0.2f));
                        pc.Mix(Rgba.White, Coverage(Length(x - cx + (pearl * 0.35f), y - cy + (pearl * 0.35f)) - (pearl * 0.28f)));
                        col.Mix(pc.ToRgba(), Coverage(dp + o * 0.8f));
                    }

                    Put(pixels, width, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>
        /// A satin ribbon banner: a straight band (<paramref name="face"/>, a sheen of <paramref name="light"/>), stitched
        /// along both edges, its two ends folding back into lower notched tails (<paramref name="deep"/>), outlined.
        /// </summary>
        public static byte[] Lab2BarsRibbon(int width, int height, Rgba face, Rgba light, Rgba deep, Rgba line, float tailShare)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float w = width, h = height;
            float tail = w * tailShare;
            float bl = tail * 0.8f, br = w - (tail * 0.8f), bt = h * 0.04f, bb = h * 0.74f;
            float tt = h * 0.3f, tb = h * 0.98f;
            float o = Math.Max(1.5f, h * 0.045f);
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    // A gentle sway along the band.
                    float sway = h * 0.018f * (float)Math.Sin(x / w * 6.283f * 1.5f);
                    float dBand = Math.Max(Math.Max(bl - x, x - br), Math.Max((bt + sway) - y, y - (bb + sway)));
                    float xo = x < w / 2f ? x : w - x;
                    float mid = (tt + tb) / 2f;
                    float notch = (tb - tt) * 0.42f - Math.Abs(y - mid) - xo;
                    float dTail = Math.Max(Math.Max(tt - y, y - tb), Math.Max(xo - (tail * 1.5f), notch * 0.8f));
                    float d = Math.Min(dBand, dTail);
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(line);
                    if (dTail < 0.5f)
                    {
                        float vt = (y - tt) / (tb - tt);
                        var t = new Color(deep.Mix(face, 0.55f));
                        t.Mix(face, 0.45f * Clamp01(1f - (vt * 1.6f)));
                        t.Mix(light, 0.25f * Clamp01(1f - (Math.Abs(vt - 0.3f) / 0.12f)));
                        // The fold: darkest where the tail turns under the band's end.
                        float fold = Clamp01(1f - (Math.Abs(xo - (tail * 1.15f)) / (tail * 0.45f))) * Clamp01((y - bb) / (h * 0.06f) + 0.5f);
                        t.Mix(line, 0.3f * fold);
                        // Stitching on the tails.
                        float st = Math.Min(Math.Abs(y - (tt + (h * 0.09f))), Math.Abs(y - (tb - (h * 0.09f))));
                        float dash = Lab2BarsFrac(x / (h * 0.16f)) < 0.55f ? 1f : 0f;
                        t.Mix(light.Lighten(0.4f), 0.75f * dash * Clamp01(1f - (st / Math.Max(1f, h * 0.022f))) * Clamp01((xo - (tail * 0.2f)) / 4f) * Clamp01((-notch) / 3f));
                        col.Mix(t.ToRgba(), Coverage(dTail + o));
                        col.Mix(line, Coverage(dBand));
                    }

                    if (dBand < 0.5f)
                    {
                        float v = (y - (bt + sway)) / (bb - bt);
                        var b = new Color(face);
                        b.Mix(light, 0.75f * Clamp01(1f - (Math.Abs(v - 0.22f) / 0.14f)));
                        b.Mix(Rgba.White, 0.35f * Clamp01(1f - (Math.Abs(v - 0.2f) / 0.05f)));
                        b.Mix(deep, Clamp01((v - 0.6f) * 2.2f));
                        // Soft satin folds across the band.
                        b.Mix(deep, 0.12f * (0.5f + (0.5f * (float)Math.Sin(x / (h * 0.9f)))));
                        float st = Math.Min(Math.Abs(v - 0.12f), Math.Abs(v - 0.86f)) * (bb - bt);
                        float dash = Lab2BarsFrac(x / (h * 0.16f)) < 0.55f ? 1f : 0f;
                        b.Mix(light.Lighten(0.55f), 0.85f * dash * Clamp01(1f - (st / Math.Max(1f, h * 0.022f))) * Clamp01((-dBand) / 4f));
                        col.Mix(b.ToRgba(), Coverage(dBand + o));
                    }

                    Put(pixels, width, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>A rosette's two ribbon tails hanging down, notched, <paramref name="face"/> lit from the left.</summary>
        public static byte[] Lab2BarsTails(int width, int height, Rgba face, Rgba light, Rgba deep, Rgba line)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float w = width, h = height;
            float o = Math.Max(1.5f, w * 0.035f);
            float[] left = { w * 0.32f, 0f, w * 0.56f, 0f, w * 0.38f, h, w * 0.24f, h * 0.86f, w * 0.06f, h * 0.96f };
            float[] right = { w * 0.44f, 0f, w * 0.68f, 0f, w * 0.94f, h * 0.96f, w * 0.76f, h * 0.86f, w * 0.62f, h };
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float dl = Lab2BarsPolygon(x, y, left), dr = Lab2BarsPolygon(x, y, right);
                    float d = Math.Min(dl, dr);
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(line);
                    bool isLeft = dl < dr;
                    var f = new Color(isLeft ? face : deep.Mix(face, 0.5f));
                    f.Mix(light, 0.5f * Clamp01(1f - (Math.Abs((isLeft ? -dl : -dr) - (w * 0.06f)) / (w * 0.05f))));
                    f.Mix(deep, 0.5f * Clamp01(1f - (y / (h * 0.25f))));
                    col.Mix(f.ToRgba(), Coverage(d + o));
                    Put(pixels, width, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>A water drop, point up: glossy, <paramref name="light"/> at its upper left to <paramref name="deep"/> at its lower right, outlined.</summary>
        public static byte[] Lab2BarsDrop(int width, int height, Rgba face, Rgba light, Rgba deep, Rgba line)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float r1 = Math.Min(width * 0.48f, height * 0.34f);
            float cx = width / 2f, cy = height - r1 - 1f;
            float hh = cy - 1f;
            float r2 = r1 * 0.05f;
            float b = (r1 - r2) / hh, a = (float)Math.Sqrt(1f - (b * b));
            float o = Math.Max(1.2f, r1 * 0.12f);
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float qx = Math.Abs(x - cx), qy = cy - y;
                    float k = (-b * qx) + (a * qy);
                    float d = k < 0f ? Length(qx, qy) - r1 : k > a * hh ? Length(qx, qy - hh) - r2 : (qx * a) + (qy * b) - r1;
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(line);
                    float u = (x - cx) / r1, v = (y - cy) / r1;
                    var f = new Color(face);
                    f.Mix(light, Clamp01(-(u + v) * 0.6f + 0.2f));
                    f.Mix(deep, Clamp01((u + v) * 0.7f - 0.1f));
                    f.Mix(light.Lighten(0.5f), 0.6f * Clamp01(1f - (Math.Abs((-d) - (r1 * 0.12f)) / (r1 * 0.08f))) * Clamp01(v * 2f));
                    f.Mix(Rgba.White, 0.95f * Coverage((Length((x - (cx - (r1 * 0.38f))) / 0.7f, y - (cy - (r1 * 0.3f))) - (r1 * 0.2f))));
                    col.Mix(f.ToRgba(), Coverage(d + o));
                    Put(pixels, width, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>
        /// A leafy vine along a picture's width: a twisting stem, leaves budding from it to <paramref name="side"/> (-1 up,
        /// 1 down, 0 both in turn) every <paramref name="every"/> px, a curling tendril now and then; lit from above.
        /// </summary>
        public static byte[] Lab2BarsVine(int width, int height, int side, float every, int seed, Rgba stem, Rgba leafDeep, Rgba leaf, Rgba leafLight, Rgba line)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float h = height;
            float baseY = side < 0 ? h * 0.78f : side > 0 ? h * 0.22f : h * 0.5f;
            float amp = h * 0.1f;
            float stemW = h * 0.075f;
            float o = Math.Max(1.2f, h * 0.025f);
            int count = Math.Max(1, (int)(width / every));
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float ph = (x / (h * 0.9f)) + seed;
                    float yc = baseY + (amp * (float)Math.Sin(ph));
                    float slope = amp * (float)Math.Cos(ph) / (h * 0.9f);
                    float dStem = (Math.Abs(y - yc) / (float)Math.Sqrt(1f + (slope * slope))) - stemW;
                    float ends = Math.Max(h * 0.2f - x, x - (width - (h * 0.2f)));
                    dStem = Math.Max(dStem, ends);
                    float dLeaf = float.MaxValue, leafU = 0f, leafV = 0f, leafLen = 1f;
                    int nearest = (int)Math.Floor(x / every);
                    for (int i = Math.Max(0, nearest - 2); i <= Math.Min(count - 1, nearest + 2); i++)
                    {
                        float lx = every * (i + 0.5f) + ((Hash(i, seed, 3) - 0.5f) * every * 0.3f);
                        float lph = (lx / (h * 0.9f)) + seed;
                        float ly = baseY + (amp * (float)Math.Sin(lph));
                        int dir = side != 0 ? side : (i % 2 == 0 ? -1 : 1);
                        float[] sizes = { 0.6f, 0.8f, 1f };
                        float len = h * 0.62f * sizes[(int)(Hash(i, seed, 7) * 2.999f)];
                        // Leaning along the vine, alternately forward and back, up to 35 degrees off a 45-degree lean.
                        float lean = (i % 2 == 0 ? 0.78f : -0.78f) + ((Hash(i, seed, 11) - 0.5f) * 1.22f);
                        float la = (dir < 0 ? -(float)Math.PI / 2f : (float)Math.PI / 2f) + lean;
                        float ca = (float)Math.Cos(la), sa = (float)Math.Sin(la);
                        float rx = x - lx, ry = y - ly;
                        float u = (rx * ca) + (ry * sa), v = (-rx * sa) + (ry * ca);
                        // A pointed leaf from u = 0 to len: half-width w(u) = len * 0.26 * sin(pi u / len)^0.8.
                        float t = u / len;
                        float half = t <= 0f || t >= 1f ? 0f : len * 0.27f * (float)Math.Pow(Math.Sin(Math.PI * t), 0.75);
                        float dl = Math.Max(Math.Abs(v) - half, Math.Max(-u, u - len));
                        if (dl < dLeaf)
                        {
                            dLeaf = dl;
                            leafU = t;
                            leafV = half > 0f ? v / half : 0f;
                            leafLen = len;
                        }
                    }

                    // A tendril: a small spiral at every third leaf's gap.
                    float dCurl = float.MaxValue;
                    for (int i = Math.Max(0, nearest - 1); i <= Math.Min(count - 1, nearest + 1); i++)
                    {
                        if (i % 3 != 1 || i > 1)
                        {
                            continue;
                        }

                        float tx = every * (i + 1f);
                        float tph = (tx / (h * 0.9f)) + seed;
                        float ty = baseY + (amp * (float)Math.Sin(tph)) + ((side == 0 ? 1 : -side) * h * 0.16f);
                        float rx = x - tx, ry = y - ty;
                        float r = Length(rx, ry);
                        float a = (float)Math.Atan2(ry, rx);
                        float spiral = h * 0.035f * ((a + (float)Math.PI) + (6.283f * (float)Math.Round((r / (h * 0.035f) - (a + (float)Math.PI)) / 6.283f)));
                        float dc = Math.Abs(r - spiral) - (h * 0.014f);
                        if (r < h * 0.2f)
                        {
                            dCurl = Math.Min(dCurl, dc);
                        }
                    }

                    float d = Math.Min(Math.Min(dStem, dLeaf), dCurl);
                    float body = Coverage(d - o);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(line);
                    if (dStem <= dLeaf && dStem <= dCurl)
                    {
                        var s = new Color(stem);
                        s.Mix(leafLight, 0.5f * Clamp01(1f - ((y - yc + stemW) / (stemW * 1.2f))));
                        s.Mix(leafDeep, 0.5f * Clamp01((y - yc) / stemW));
                        col.Mix(s.ToRgba(), Coverage(dStem));
                    }
                    else if (dCurl < dLeaf)
                    {
                        col.Mix(stem, Coverage(dCurl));
                    }
                    else
                    {
                        // Two halves by the midrib: the upper one lit.
                        var f = new Color(leaf);
                        f.Mix(leafLight, leafV < 0f ? 0.55f * Clamp01(-leafV * 1.4f) : 0f);
                        f.Mix(leafDeep, leafV > 0f ? 0.55f * Clamp01(leafV * 1.2f) : 0f);
                        f.Mix(leafLight.Lighten(0.4f), 0.8f * Clamp01(1f - (Math.Abs(leafV) / 0.1f)) * Clamp01((leafU - 0.08f) * 6f) * Clamp01((0.9f - leafU) * 6f));
                        f.Mix(Rgba.White, 0.5f * Clamp01(1f - (Math.Abs(leafV + 0.45f) / 0.14f)) * Clamp01(1f - (Math.Abs(leafU - 0.45f) / 0.2f)));
                        col.Mix(f.ToRgba(), Coverage(dLeaf));
                    }

                    Put(pixels, width, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>A soap bubble: a clear body, an iridescent rim (cyan to pink round it), a bright window of light at its upper left.</summary>
        public static byte[] Lab2BarsBubble(int size, Rgba line)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f, r = c - 1f;
            Rgba cyan = Rgba.FromHex("#8FF0FF"), pink = Rgba.FromHex("#FFB6EC"), gold = Rgba.FromHex("#FFF1A6");
            for (int py = 0; py < size; py++)
            {
                for (int px = 0; px < size; px++)
                {
                    float x = px + 0.5f - c, y = py + 0.5f - c;
                    float len = Length(x, y);
                    float d = len - r;
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    float a = (float)Math.Atan2(y, x);
                    var col = new Color(cyan);
                    col.Mix(pink, 0.5f + (0.5f * (float)Math.Sin((a * 2f) + 0.6f)));
                    col.Mix(gold, 0.4f * Clamp01((float)Math.Sin((a * 3f) - 1f)));
                    float rim = Clamp01(1f - ((-d) / (r * 0.2f)));
                    float alpha = 0.14f + (0.7f * rim * rim);
                    float window = Length((x + (r * 0.38f)) / 1.3f, y + (r * 0.42f)) - (r * 0.2f);
                    float w = Coverage(window * 2f);
                    col.Mix(Rgba.White, w);
                    alpha = Math.Max(alpha, 0.95f * w);
                    float dot = Coverage(Length(x - (r * 0.42f), y - (r * 0.4f)) - (r * 0.08f));
                    col.Mix(Rgba.White, dot);
                    alpha = Math.Max(alpha, 0.8f * dot);
                    float o = Clamp01(1f - ((-d) / Math.Max(1f, r * 0.05f)));
                    col.Mix(line, 0.6f * o);
                    alpha = Math.Max(alpha, 0.55f * o);
                    Put(pixels, size, px, py, col, body * alpha);
                }
            }

            return pixels;
        }

        /// <summary>A soft glassy streak (a reflection): white, strongest along its upper middle, fading at its ends.</summary>
        public static byte[] Lab2BarsStreak(int width, int height, float alpha)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float rr = height / 2f;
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

                    float u = x / width;
                    float fade = Clamp01(u * 5f) * Clamp01((1f - u) * 5f);
                    float a = alpha * fade * (0.55f + (0.45f * Clamp01((0.6f - (y / height)) * 2f)));
                    Put(pixels, width, px, py, new Color(Rgba.White), body * a);
                }
            });

            return pixels;
        }
        /// <summary>A lollipop: a two-arm spiral of <paramref name="a"/> and <paramref name="b"/>, domed and outlined, a gloss cap at its upper left.</summary>
        public static byte[] Lab2BarsSwirl(int size, Rgba a, Rgba b, Rgba line)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f, r = c - 1f;
            float o = Math.Max(1.5f, size * 0.04f);
            Rows(size, size, py =>
            {
                float y = py + 0.5f - c;
                for (int px = 0; px < size; px++)
                {
                    float x = px + 0.5f - c;
                    float len = Length(x, y);
                    float d = len - r;
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    float ri = r - o;
                    float ang = (float)Math.Atan2(y, x);
                    float sp = Lab2BarsFrac((ang / 6.2831853f * 2f) + (len / (ri * 0.55f)));
                    float band = Clamp01((Math.Abs(sp - 0.5f) - 0.25f) * size * 0.12f + 0.5f);
                    var f = new Color(b);
                    f.Mix(a, band);
                    // The dome: lighter toward the upper left, deeper toward the lower right and the rim.
                    float t = len / ri;
                    f.Mix(Rgba.White, 0.25f * Clamp01(-(x + y) / ri));
                    f.Mix(a.Darken(0.45f), 0.45f * Clamp01(((x + y) / ri) - 0.2f) + (0.35f * Clamp01((t - 0.82f) * 5f)));
                    // The gloss cap.
                    float cap = Length((x + (ri * 0.28f)) / 1.5f, y + (ri * 0.45f)) - (ri * 0.26f);
                    f.Mix(Rgba.White, 0.75f * Coverage(cap * 1.4f));
                    f.Mix(Rgba.White, 0.9f * Coverage(Length(x - (ri * 0.45f), y + (ri * 0.12f)) - (ri * 0.07f)));
                    var col = new Color(line);
                    col.Mix(f.ToRgba(), Coverage(d + o));
                    Put(pixels, size, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>A polished gold ring (its inside clear): outlined both sides, lit as a torus, with a ring of tiny twinkles when <paramref name="twinkles"/>.</summary>
        public static byte[] Lab2BarsRing(int size, float ringShare, Rgba line, Rgba deep, Rgba mid, Rgba light, int twinkles)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f, rOut = c - 1f;
            float o = Math.Max(1.5f, size * 0.028f);
            float ring = rOut * ringShare;
            float rIn = rOut - ring;
            Rows(size, size, py =>
            {
                float y = py + 0.5f - c;
                for (int px = 0; px < size; px++)
                {
                    float x = px + 0.5f - c;
                    float len = Math.Max(1e-3f, Length(x, y));
                    float d = Math.Max(len - rOut, rIn - len);
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    float across = Clamp01((len - rIn - o) / Math.Max(1f, ring - (2f * o)));
                    float shade = Lab2BarsShade(x / len, y / len, (2f * across) - 1f);
                    Color g = Lab2BarsRamp(shade, deep, mid, light, true);
                    for (int i = 0; i < twinkles; i++)
                    {
                        float ta = i * 6.2831853f / twinkles;
                        float tx = (float)Math.Cos(ta) * (rIn + (ring * 0.5f)), ty = (float)Math.Sin(ta) * (rIn + (ring * 0.5f));
                        float ss = ring * 0.32f;
                        float ax = Math.Abs(x - tx) / ss, ay = Math.Abs(y - ty) / ss;
                        g.Mix(Rgba.White, 0.95f * Clamp01((1f - (float)(Math.Sqrt(ax) + Math.Sqrt(ay))) * ss * 0.5f));
                    }

                    var col = new Color(line);
                    col.Mix(g.ToRgba(), Coverage(d + o));
                    Put(pixels, size, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>
        /// A satin ribbon band under a bar: three bands of colour (<paramref name="light"/> sheen, <paramref name="face"/>,
        /// <paramref name="deep"/> underside), a soft sheen streak, a darker fold where it turns at each end, a fine running
        /// stitch of <paramref name="stitch"/> along both edges, gently swaying, outlined.
        /// </summary>
        public static byte[] Lab2BarsSatin(int width, int height, Rgba light, Rgba face, Rgba deep, Rgba stitch, Rgba line)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float w = width, h = height;
            float o = Math.Max(1.5f, h * 0.035f);
            float r = h * 0.16f;
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float sway = h * 0.035f * (float)Math.Sin(x / w * 6.283f * 1.2f);
                    float d = RoundRect(x, y - sway, 0.5f, h * 0.05f, w - 0.5f, h * 0.95f, r);
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    float v = Clamp01((y - sway - (h * 0.05f)) / (h * 0.9f));
                    var b = new Color(face);
                    b.Mix(light, Smooth(Clamp01((0.42f - v) / 0.3f)));
                    b.Mix(deep, Smooth(Clamp01((v - 0.55f) / 0.35f)));
                    // The sheen: a soft bright streak just under the top, broken by the satin's ripples.
                    float rip = 0.5f + (0.5f * (float)Math.Sin((x / (h * 1.1f)) + (0.6f * (float)Math.Sin(x / (h * 0.37f)))));
                    b.Mix(Rgba.White, (0.25f + (0.3f * rip)) * Clamp01(1f - (Math.Abs(v - 0.2f) / 0.07f)));
                    b.Mix(deep, 0.18f * (1f - rip) * Clamp01(v * 2f));
                    // The folds at the ends.
                    float e = Math.Min(x, w - x) / (h * 0.9f);
                    b.Mix(deep.Darken(0.25f), 0.55f * Clamp01(1f - e));
                    b.Mix(light, 0.35f * Clamp01(1f - (Math.Abs(e - 1.15f) / 0.12f)));
                    // The running stitch.
                    float st = Math.Min(Math.Abs(v - 0.13f), Math.Abs(v - 0.87f)) * h * 0.9f;
                    float dash = Lab2BarsFrac(x / (h * 0.13f)) < 0.5f ? 1f : 0f;
                    b.Mix(stitch, 0.6f * dash * Clamp01(1f - (st / Math.Max(0.8f, h * 0.014f))) * Clamp01((e - 0.35f) * 4f));
                    var col = new Color(line);
                    col.Mix(b.ToRgba(), Coverage(d + o));
                    Put(pixels, width, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>A soft radial glow of <paramref name="color"/>, <paramref name="alpha"/> strong in its middle, fading to nothing at its edge.</summary>
        public static byte[] Lab2BarsHalo(int size, Rgba color, float alpha)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f;
            for (int py = 0; py < size; py++)
            {
                for (int px = 0; px < size; px++)
                {
                    float t = Length(px + 0.5f - c, py + 0.5f - c) / c;
                    if (t < 1f)
                    {
                        Put(pixels, size, px, py, new Color(color), alpha * (float)Math.Pow(Smooth(Clamp01((1f - t) * 1.15f)), 1.3f));
                    }
                }
            }

            return pixels;
        }
        /// <summary>Strong sun rays: <paramref name="rays"/> wedges of <paramref name="inner"/> fading to <paramref name="outer"/> and to nothing at the edge, <paramref name="alpha"/> strong, faint light between them.</summary>
        public static byte[] Lab2BarsRays(int size, Rgba inner, Rgba outer, int rays, float alpha)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f;
            Rows(size, size, py =>
            {
                float y = py + 0.5f - c;
                for (int px = 0; px < size; px++)
                {
                    float x = px + 0.5f - c;
                    float t = Length(x, y) / c;
                    if (t >= 1f)
                    {
                        continue;
                    }

                    float ang = (float)Math.Atan2(y, x);
                    float f = Lab2BarsFrac((ang / 6.2831853f * rays) + 0.25f);
                    float edge = Math.Abs(f - 0.5f) * 2f; // 0 in a ray's middle, 1 between rays
                    float ray = Clamp01((0.62f - edge) * Math.Max(4f, c * t * 0.12f));
                    var col = new Color(inner);
                    col.Mix(outer, Clamp01(t * 1.3f));
                    float fade = (float)Math.Pow(1f - t, 0.55f) * Smooth(Clamp01((1f - t) * 3f));
                    float a = alpha * ((ray * fade) + ((1f - ray) * 0.22f * fade * fade));
                    Put(pixels, size, px, py, col, a);
                }
            });

            return pixels;
        }
    }
}
