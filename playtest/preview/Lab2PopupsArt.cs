using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The design lab's second round of popups, after the art director's notes: the richer parts drawn in the kit's manner
    /// (lit from the upper left, straight alpha), preview only: a ribbon with curled tails, volumetric clouds, iridescent
    /// bubbles, a full moon with its halo, an aurora, item tiles with an inner shadow and a glass dome, brass studs, a
    /// fabric awning with its valance, a terracotta pot and a pastel rainbow.
    /// </summary>
    public static partial class UiRaster
    {
        /// <summary>
        /// A ribbon banner: a band arched up in its middle (a gloss band along its top, trims of <paramref name="trim"/>
        /// along both edges catching the light), and behind each end a tail drooping outward, darker (its underside), with
        /// the back fold where the band turns and a deep V cut at its end.
        /// </summary>
        public static byte[] Lab2pRibbon(int width, int height, Rgba face, Rgba light, Rgba dark, Rgba line, Rgba trim, float arch = 0.14f)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float o = Math.Max(2f, height * 0.03f);
            float bl = width * 0.15f, br = width - bl;
            float bandH = height * 0.5f;
            float top0 = height * 0.04f;
            float archH = height * arch;
            float fold = width * 0.05f;
            float droop = bandH * 0.3f;
            float tailH = bandH * 0.84f;
            float vcut = width * 0.055f;
            float trimW = bandH * 0.1f;
            float TopAt(float x)
            {
                float u = (x - (width / 2f)) / (width / 2f);
                return top0 + (archH * u * u);
            }

            float endTop = TopAt(bl), endBottom = endTop + bandH;
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float xo = x < width / 2f ? x : width - x;

                    // The band, arched.
                    float t = TopAt(x), b = t + bandH;
                    float dBand = Math.Max(bl - xo, Math.Max(t - y, y - b));

                    // The tail: behind the band's end, drooping outward, its inner end the fold's diagonal, V-cut outside.
                    float s = Clamp01((bl - xo) / bl);
                    float tt = endTop + (bandH * 0.5f) + (droop * s), tb = tt + tailH;
                    float mid = (tt + tb) / 2f;
                    float cut = vcut - (Math.Abs(y - mid) * (vcut / (tailH / 2f))) - (xo - (o * 0.6f));
                    float tbIn = endTop + (bandH * 0.5f) + tailH;
                    float inner = y > endBottom ? xo - (bl + (fold * Clamp01((tbIn - y) / Math.Max(1f, tbIn - endBottom)))) : xo - (bl + fold);
                    float dTail = Math.Max(Math.Max(tt - y, y - tb), Math.Max(inner, cut));

                    float d = Math.Min(dBand, dTail);
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(line);
                    if (dBand < 0.5f)
                    {
                        float v = (y - t) / bandH;
                        var f = new Color(face);
                        f.Mix(light, Clamp01((0.42f - v) * 2.4f));
                        f.Mix(dark, 0.6f * Clamp01((v - 0.58f) * 2.4f));
                        float g = Clamp01(1f - (Math.Abs(v - 0.24f) / 0.07f));
                        f.Mix(Rgba.White, 0.55f * g * Clamp01((xo - bl) / (width * 0.05f)));
                        float te = Math.Min(y - t, b - y) - o;
                        float onTrim = Clamp01(trimW - te + 0.5f);
                        var tc = new Color(trim);
                        tc.Mix(Rgba.White, 0.6f * Clamp01(1f - (Math.Abs(te - (trimW * 0.35f)) / (trimW * 0.25f))));
                        tc.Mix(dark, 0.35f * Clamp01((v - 0.5f) * 2f));
                        f.Mix(tc.ToRgba(), onTrim);
                        f.Mix(line, 0.6f * Clamp01(1f - (Math.Abs(te - trimW) / Math.Max(0.8f, o * 0.3f))));
                        // A soft shade over the band's ends, where it turns back.
                        f.Mix(dark, 0.45f * Clamp01(1f - ((xo - bl) / (width * 0.035f))));
                        col.Mix(f.ToRgba(), Coverage(dBand + o));
                    }
                    else
                    {
                        float v = (y - tt) / tailH;
                        var f = new Color(face);
                        f.Mix(dark, 0.4f + (0.25f * Clamp01(v)));
                        f.Mix(light, 0.3f * Clamp01(1f - (Math.Abs(v - 0.25f) / 0.1f)));
                        float te = Math.Min(y - tt, tb - y) - o;
                        var tc = new Color(trim);
                        tc.Mix(dark, 0.3f);
                        f.Mix(tc.ToRgba(), Clamp01((trimW * 0.9f) - te + 0.5f));
                        f.Mix(line, 0.5f * Clamp01(1f - (Math.Abs(te - (trimW * 0.9f)) / Math.Max(0.8f, o * 0.3f))));
                        // The back fold, under the band's end: darkest, a little light along its diagonal.
                        if (xo > bl - 0.5f)
                        {
                            var fc = new Color(dark);
                            fc.Mix(line, 0.55f);
                            fc.Mix(face, 0.25f * Clamp01(1f - (Math.Abs(inner + (o * 1.6f)) / (o * 0.8f))));
                            f.Mix(fc.ToRgba(), Clamp01(xo - bl + 0.5f));
                        }

                        col.Mix(f.ToRgba(), Coverage(dTail + o));
                    }

                    Put(pixels, width, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>
        /// A volumetric cloud: overlapping puffs of different sizes (smoothly joined), white to <paramref name="shade"/> from
        /// its top to its bottom, a warm rim light on its lit upper left, soft shade where puffs meet, a thin outline.
        /// <paramref name="kind"/>: 0 a wide plaque (puffs all round), 1 a heap (puffs on top, flat-ish bottom), 2 a long bank.
        /// </summary>
        public static byte[] Lab2pCloud(int width, int height, int kind, Rgba shade, Rgba rim, Rgba line, float lineShare = 0.012f)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float[] c = kind switch
            {
                // x, y, r in shares of the height (x of the width).
                0 => new[]
                {
                    0.5f, 0.52f, 0.36f, 0.2f, 0.56f, 0.3f, 0.8f, 0.56f, 0.3f, 0.1f, 0.62f, 0.22f, 0.9f, 0.62f, 0.22f,
                    0.33f, 0.34f, 0.3f, 0.66f, 0.32f, 0.33f, 0.5f, 0.26f, 0.26f, 0.38f, 0.72f, 0.26f, 0.62f, 0.72f, 0.26f, 0.15f, 0.42f, 0.2f, 0.85f, 0.44f, 0.2f,
                },
                1 => new[] { 0.25f, 0.66f, 0.3f, 0.45f, 0.48f, 0.42f, 0.7f, 0.56f, 0.34f, 0.88f, 0.7f, 0.25f, 0.1f, 0.76f, 0.22f, 0.55f, 0.74f, 0.26f },
                _ => new[] { 0.08f, 0.66f, 0.3f, 0.22f, 0.52f, 0.42f, 0.4f, 0.46f, 0.5f, 0.58f, 0.52f, 0.44f, 0.75f, 0.46f, 0.48f, 0.92f, 0.62f, 0.34f, 0.5f, 0.74f, 0.3f },
            };
            int n = c.Length / 3;
            float lw = Math.Max(1.5f, Math.Min(width, height) * lineShare * 3f);
            float pad = lw + 1f;
            float sx = (width - (2f * pad)), sy = (height - (2f * pad));
            float k = sy * 0.12f;
            float Sdf(float x, float y)
            {
                float d = 1e9f;
                for (int i = 0; i < n; i++)
                {
                    float cx = pad + (c[i * 3] * sx), cy = pad + (c[(i * 3) + 1] * sy), r = c[(i * 3) + 2] * sy;
                    float di = Length(x - cx, y - cy) - r;
                    float h = Clamp01(0.5f + (0.5f * (di - d) / k));
                    d = (di * (1f - h)) + (d * h) - (k * h * (1f - h));
                }

                return d;
            }

            float Hard(float x, float y)
            {
                float d = 1e9f;
                for (int i = 0; i < n; i++)
                {
                    float cx = pad + (c[i * 3] * sx), cy = pad + (c[(i * 3) + 1] * sy), r = c[(i * 3) + 2] * sy;
                    d = Math.Min(d, Length(x - cx, y - cy) - r);
                }

                return d;
            }

            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float d = Sdf(x, y);
                    float body = Coverage(d - lw);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(line);
                    float inner = Coverage(d);
                    if (inner > 0f)
                    {
                        float v = Clamp01((y - pad) / sy);
                        var f = new Color(Rgba.White);
                        f.Mix(shade, Smooth(Clamp01((v - 0.3f) * 1.5f)));
                        // Each puff's own roundness: light on its upper left inside the nearest puff.
                        float gx = Sdf(x + 1f, y) - Sdf(x - 1f, y), gy = Sdf(x, y + 1f) - Sdf(x, y - 1f);
                        float gl = Math.Max(0.001f, Length(gx, gy));
                        float facing = ((gx / gl) * -0.6f) + ((gy / gl) * -0.8f);
                        float edge = Clamp01(1f - (-d / (sy * 0.12f)));
                        f.Mix(rim, 0.75f * edge * Clamp01(facing));
                        f.Mix(shade, 0.55f * edge * Clamp01(-facing));
                        // The creases where puffs meet (the smooth union lies outside the nearest puff there).
                        float crease = Clamp01((Hard(x, y) - d) / (sy * 0.05f));
                        f.Mix(shade.Mix(line, 0.25f), 0.55f * crease);
                        col.Mix(f.ToRgba(), inner);
                    }

                    Put(pixels, width, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>A soap bubble: a clear middle, an iridescent rim (pink, cyan, yellow round it), a white arc of shine and a small second highlight.</summary>
        public static byte[] Lab2pBubble(int size)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f, r = c - 1.5f;
            Rgba pink = Rgba.FromHex("#FF8AD8"), cyan = Rgba.FromHex("#7AE8FF"), yellow = Rgba.FromHex("#FFF07A"), blue = Rgba.FromHex("#A8C8FF");
            Rows(size, size, py =>
            {
                float y = py + 0.5f - c;
                for (int px = 0; px < size; px++)
                {
                    float x = px + 0.5f - c;
                    float dist = Length(x, y);
                    float body = Coverage(dist - r);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    float q = dist / r;
                    float ang = (float)Math.Atan2(y, x);
                    float h = (ang / (float)(Math.PI * 2f)) + 0.5f;
                    var col = new Color(h < 0.33f ? pink : h < 0.66f ? cyan : yellow);
                    float hh = h * 3f - (float)Math.Floor(h * 3f);
                    col.Mix(h < 0.33f ? cyan : h < 0.66f ? yellow : pink, Smooth(hh));
                    col.Mix(blue, 0.25f);
                    float rimA = (float)Math.Pow(q, 6) * 0.95f;
                    float a = 0.1f + rimA;
                    // The shine arc at the upper left and a dot at the lower right.
                    float arc = Clamp01(1f - (Math.Abs(q - 0.74f) / 0.07f)) * Clamp01(((-x - y) / r) - 0.35f);
                    float dot = Clamp01(1f - (Length(x - (r * 0.42f), y - (r * 0.46f)) / (r * 0.11f)));
                    col.Mix(Rgba.White, Math.Max(arc, dot) + (0.4f * Clamp01(q - 0.9f) * 10f * 0.1f));
                    a = Math.Max(a, Math.Max(arc * 0.95f, dot));
                    // A darker thin edge so it reads on light skies.
                    var e = new Color(Rgba.FromHex("#5A7ACC"));
                    float edge = Clamp01(1f - (Math.Abs(dist - r + 0.8f) / 1.2f));
                    col.Mix(e.ToRgba(), 0.5f * edge);
                    Put(pixels, size, px, py, col, body * Clamp01(Math.Max(a, 0.6f * edge)));
                }
            });

            return pixels;
        }

        /// <summary>A full moon in a soft halo: a cream disc darker toward its lower right, a few soft craters, a warm glow round it.</summary>
        public static byte[] Lab2pMoon(int size, Rgba light, Rgba face, Rgba halo)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f, r = size * 0.3f;
            float[] craters = { -0.3f, -0.1f, 0.2f, 0.25f, 0.3f, 0.14f, 0.05f, -0.4f, 0.1f, -0.15f, 0.45f, 0.12f, 0.42f, -0.2f, 0.09f };
            Rows(size, size, py =>
            {
                float y = py + 0.5f - c;
                for (int px = 0; px < size; px++)
                {
                    float x = px + 0.5f - c;
                    float dist = Length(x, y);
                    float glow = (float)Math.Pow(Clamp01(1f - ((dist - r) / (c - r))), 2.2f);
                    float disc = Coverage(dist - r);
                    if (glow <= 0f && disc <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(halo);
                    float a = glow * (halo.A / 255f);
                    if (disc > 0f)
                    {
                        float nx = x / r, ny = y / r;
                        var m = new Color(light);
                        float lit = Clamp01(0.5f + (0.5f * ((nx * -0.55f) + (ny * -0.6f))));
                        m.Mix(face, 1f - lit);
                        for (int i = 0; i < craters.Length; i += 3)
                        {
                            float cd = Length(nx - craters[i], ny - craters[i + 1]) / craters[i + 2];
                            if (cd < 1.2f)
                            {
                                m.Mix(face.Mix(Rgba.FromHex("#C89A4A"), 0.3f), 0.45f * Clamp01(1.1f - cd));
                                m.Mix(Rgba.White, 0.35f * Clamp01(1f - (Length(nx - craters[i] - (craters[i + 2] * 0.5f), ny - craters[i + 1] - (craters[i + 2] * 0.5f)) / (craters[i + 2] * 0.4f))));
                            }
                        }

                        m.Mix(Rgba.White, 0.5f * Clamp01(1f - (Length(nx + 0.4f, ny + 0.45f) / 0.35f)));
                        col.Mix(m.ToRgba(), disc);
                        a = Math.Max(a, disc);
                    }

                    Put(pixels, size, px, py, col, a);
                }
            });

            return pixels;
        }

        /// <summary>An aurora band: soft curtains of light, teal at their foot to violet at their top, with fine vertical streaks.</summary>
        public static byte[] Lab2pAurora(int width, int height, Rgba low, Rgba high)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float u = x / width;
                    float foot = height * (0.72f + (0.12f * (float)Math.Sin(u * 7.5f)) + (0.06f * (float)Math.Sin((u * 17f) + 1.3f)));
                    float tall = height * (0.5f + (0.15f * (float)Math.Sin((u * 5f) + 2f)));
                    float v = (foot - y) / tall;
                    if (v < -0.15f || v > 1f)
                    {
                        continue;
                    }

                    float streak = 0.55f + (0.45f * Noise(x * 0.06f, 0.5f, 5));
                    float a = Clamp01(v < 0f ? 1f + (v / 0.15f) : 1f) * (float)Math.Pow(Clamp01(1f - v), 1.4f) * streak;
                    var col = new Color(low);
                    col.Mix(high, Smooth(Clamp01(v * 1.3f)));
                    col.Mix(Rgba.White, 0.35f * Clamp01(1f - (Math.Abs(v) / 0.08f)));
                    Put(pixels, width, px, py, col, a);
                }
            });

            return pixels;
        }

        /// <summary>
        /// An item tile: a dark outline, a rim of <paramref name="rim"/> (bevelled, lit from the upper left), a face from
        /// <paramref name="top"/> to <paramref name="bottom"/> with a soft inner shadow under the rim's top and a light lip
        /// at its foot, a glass dome of shine over its upper part and, if asked, a brass stud in each corner.
        /// </summary>
        public static byte[] Lab2pTile(int width, int height, float radius, Rgba line, Rgba rim, Rgba rimLight, Rgba rimDark, Rgba top, Rgba bottom, float rimShare, float dome, bool studs, Rgba stud)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float o = Math.Max(1.5f, height * 0.028f);
            float rw = Math.Max(2f, height * rimShare);
            float inset = o + rw;
            float fr = Math.Max(1f, radius - inset);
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
                    float rc = Coverage(d + o);
                    if (rc > 0f)
                    {
                        float tt = Clamp01((-d - o) / rw);
                        var r = new Color(rim);
                        float gx = RoundRect(x + 1f, y, 0.5f, 0.5f, width - 0.5f, height - 0.5f, radius) - RoundRect(x - 1f, y, 0.5f, 0.5f, width - 0.5f, height - 0.5f, radius);
                        float gy = RoundRect(x, y + 1f, 0.5f, 0.5f, width - 0.5f, height - 0.5f, radius) - RoundRect(x, y - 1f, 0.5f, 0.5f, width - 0.5f, height - 0.5f, radius);
                        float gl = Math.Max(0.001f, Length(gx, gy));
                        float lit = (((gx / gl) * -0.55f) + ((gy / gl) * -0.83f)) * (float)Math.Cos(Math.PI * tt);
                        r.Mix(lit > 0f ? rimLight : rimDark, 0.7f * Math.Abs(lit));
                        r.Mix(Rgba.White, 0.45f * Clamp01(1f - (Math.Abs(tt - 0.28f) / 0.12f)) * Clamp01(-gy / gl));
                        col.Mix(r.ToRgba(), rc);
                    }

                    float df = RoundRect(x, y, inset, inset, width - inset, height - inset, fr);
                    float fc = Coverage(df);
                    if (fc > 0f)
                    {
                        col.Mix(line, 0.5f * Clamp01(1f - (-df / 1.5f)));
                        float v = (y - inset) / Math.Max(1f, height - (2f * inset));
                        var f = new Color(top);
                        f.Mix(bottom, v);
                        float sh = Clamp01(1f - ((y - inset) / (height * 0.16f)));
                        f.Mix(rimDark, 0.32f * sh * sh);
                        f.Mix(rimDark, 0.18f * Clamp01(1f - (-df / (height * 0.06f))));
                        f.Mix(Rgba.White, 0.35f * Clamp01(1f - (Math.Abs((height - inset - y) - (height * 0.05f)) / (height * 0.03f))));
                        if (dome > 0f)
                        {
                            float dd = RoundRect(x, y, inset + (height * 0.06f), inset + (height * 0.04f), width - inset - (height * 0.06f), inset + (height * 0.36f), fr * 0.8f);
                            f.Mix(Rgba.White, dome * Clamp01(-dd / (height * 0.05f)) * (1f - (Clamp01((y - inset) / (height * 0.36f)) * 0.7f)));
                        }

                        col.Mix(f.ToRgba(), fc);
                    }

                    if (studs)
                    {
                        float sr = Math.Max(2f, rw * 0.42f);
                        float m = o + (rw / 2f) + (radius * 0.2f);
                        for (int s = 0; s < 4; s++)
                        {
                            float sx = s % 2 == 0 ? m : width - m, sy = s < 2 ? m : height - m;
                            float sd = Length(x - sx, y - sy) - sr;
                            if (sd < 1f)
                            {
                                float nx = (x - sx) / sr, ny = (y - sy) / sr;
                                var sc = new Color(stud);
                                sc.Mix(rimDark, 0.6f * Clamp01((nx + ny) * 0.6f));
                                sc.Mix(Rgba.White, 0.9f * Clamp01(1f - (Length(nx + 0.35f, ny + 0.4f) / 0.4f)));
                                var ring = new Color(line);
                                ring.Mix(sc.ToRgba(), Coverage(sd + Math.Max(0.8f, sr * 0.2f)));
                                col.Mix(ring.ToRgba(), Coverage(sd));
                            }
                        }
                    }

                    Put(pixels, width, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>A domed metal stud: a dark ring, the dome shaded from <paramref name="light"/> to <paramref name="dark"/>, a bright glint.</summary>
        public static byte[] Lab2pStud(int size, Rgba face, Rgba light, Rgba dark, Rgba line, float glow = 0f)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f;
            float r = glow > 0f ? size * 0.26f : c - 1f;
            Rows(size, size, py =>
            {
                float y = py + 0.5f - c;
                for (int px = 0; px < size; px++)
                {
                    float x = px + 0.5f - c;
                    float dist = Length(x, y);
                    float g = glow > 0f ? glow * (float)Math.Pow(Clamp01(1f - ((dist - r) / (c - r))), 2) : 0f;
                    float body = Coverage(dist - r);
                    if (body <= 0f && g <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(light);
                    float a = g;
                    if (body > 0f)
                    {
                        float nx = x / r, ny = y / r;
                        var f = new Color(face);
                        f.Mix(light, Clamp01(-(nx + ny) * 0.7f));
                        f.Mix(dark, Clamp01((nx + ny) * 0.6f));
                        f.Mix(Rgba.White, 0.95f * Clamp01(1f - (Length(nx + 0.35f, ny + 0.42f) / 0.32f)));
                        var ring = new Color(line);
                        ring.Mix(f.ToRgba(), Coverage(dist - r + Math.Max(1f, r * 0.16f)));
                        col.Mix(ring.ToRgba(), body);
                        a = Math.Max(a, body);
                    }

                    Put(pixels, size, px, py, col, a);
                }
            });

            return pixels;
        }

        /// <summary>
        /// A shop awning: a sloped roof of fabric stripes (<paramref name="a"/>, <paramref name="b"/>) widening downward,
        /// shaded across each stripe's fold, over a valance of <paramref name="valance"/> with white piping and a scalloped
        /// foot, outlined in <paramref name="line"/>. The valance is the lower <paramref name="valanceShare"/> of the picture.
        /// </summary>
        public static byte[] Lab2pAwning(int width, int height, int stripes, Rgba a, Rgba b, Rgba valance, Rgba valanceLight, Rgba line, float valanceShare = 0.46f)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float o = Math.Max(2f, height * 0.025f);
            float roofB = height * (1f - valanceShare);
            float inTop = width * 0.06f;
            float scal = height * 0.12f;
            float valB = height - scal - o;
            int sc = Math.Max(3, stripes * 2 - 1);
            float sw = (width - (2f * o)) / sc;
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float roofT = o;
                    float s = Clamp01((y - roofT) / (roofB - roofT));
                    float l = inTop * (1f - s) + o, r = width - l;
                    float dRoof = Math.Max(Math.Max(l - x, x - r), Math.Max(roofT - y, y - (roofB + 1f)));
                    // The valance with its scallops.
                    float k = (x - o) / sw;
                    float kc = (float)Math.Floor(k) + 0.5f;
                    float scx = o + (kc * sw);
                    float scallop = Length(x - scx, Math.Max(0f, y - valB)) - (sw * 0.5f);
                    float dVal = Math.Max(Math.Max(o - x, x - (width - o)), Math.Max(roofB - y, y < valB ? -1e9f : scallop));
                    dVal = Math.Max(dVal, roofB - y);
                    float d = Math.Min(dRoof, dVal) - o;
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(line);
                    if (dRoof < -o + 0.5f && y < roofB)
                    {
                        // Stripes converging toward the top.
                        float cx = width / 2f;
                        float span = (r - l);
                        float u = (x - l) / Math.Max(1f, span);
                        float fs = u * sc;
                        int si = (int)Math.Floor(fs);
                        float ff = fs - si;
                        var f = new Color(si % 2 == 0 ? a : b);
                        // Each stripe's fold: lighter in its middle, darker at its edges.
                        f.Mix(Rgba.White, 0.18f * Clamp01(1f - (Math.Abs(ff - 0.4f) / 0.35f)));
                        f.Mix(line, 0.22f * Clamp01((Math.Abs(ff - 0.5f) - 0.35f) * 6f));
                        f.Mix(line, 0.25f * s);
                        f.Mix(Rgba.White, 0.25f * Clamp01(1f - (s / 0.12f)));
                        _ = cx;
                        col.Mix(f.ToRgba(), Coverage(dRoof + o));
                    }
                    else if (dVal < 0.5f)
                    {
                        float v = (y - roofB) / Math.Max(1f, height - roofB);
                        var f = new Color(valanceLight);
                        f.Mix(valance, Clamp01(v * 2.2f));
                        f.Mix(line, 0.25f * Clamp01((v - 0.75f) * 4f));
                        // White piping under the roof and over the scallops.
                        float pip = Clamp01(1f - (Math.Abs(y - roofB - (o * 2.2f)) / (o * 0.9f)));
                        f.Mix(Rgba.White, 0.9f * pip);
                        float pip2 = Clamp01(1f - (Math.Abs(y - valB + (o * 1.2f)) / (o * 0.6f)));
                        f.Mix(Rgba.White, 0.55f * pip2);
                        col.Mix(f.ToRgba(), Coverage(dVal + o));
                    }

                    Put(pixels, width, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>A terracotta flower pot: a rim band over a tapering body, shaded round, outlined.</summary>
        public static byte[] Lab2pPot(int width, int height, Rgba face, Rgba light, Rgba dark, Rgba line)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float o = Math.Max(1.5f, width * 0.035f);
            float rimB = height * 0.32f;
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float dRim = RoundRect(x, y, 0.5f, 0.5f, width - 0.5f, rimB, height * 0.06f);
                    float s = Clamp01((y - rimB) / (height - rimB));
                    float half = (width / 2f) * (0.86f - (0.2f * s));
                    float dBody = Math.Max(Math.Abs(x - (width / 2f)) - half, Math.Max(rimB - 2f - y, y - (height - 0.5f)));
                    float d = Math.Min(dRim, dBody);
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(line);
                    bool onRim = dRim < 0.5f;
                    float u = (x - (width / 2f)) / (width / 2f);
                    var f = new Color(face);
                    f.Mix(light, Clamp01(-u * 1.2f) * 0.7f);
                    f.Mix(dark, Clamp01(u * 1.1f) * 0.6f);
                    if (onRim)
                    {
                        f.Mix(Rgba.White, 0.3f * Clamp01(1f - (Math.Abs(y - (rimB * 0.3f)) / (rimB * 0.18f))));
                        col.Mix(f.ToRgba(), Coverage(dRim + o));
                    }
                    else
                    {
                        f.Mix(dark, 0.4f * Clamp01(1f - ((y - rimB) / (height * 0.1f))));
                        col.Mix(f.ToRgba(), Coverage(dBody + o));
                    }

                    Put(pixels, width, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>A pastel rainbow: seven soft bands with a glow round them and a gloss line along the outer band.</summary>
        public static byte[] Lab2pRainbow(int width, int height)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            Rgba[] bands = { Rgba.FromHex("#FF9AA8"), Rgba.FromHex("#FFC08A"), Rgba.FromHex("#FFE98A"), Rgba.FromHex("#A8EE9A"), Rgba.FromHex("#8AD8FF"), Rgba.FromHex("#A8B4FF"), Rgba.FromHex("#D2A8FF") };
            float cx = width / 2f, cy = height;
            float outer = Math.Min(width / 2f, height) - 2f;
            float bw = outer * 0.06f;
            float inner = outer - (bw * bands.Length);
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float dist = Length(x - cx, y - cy);
                    float glow = 0.35f * Clamp01(1f - (Math.Max(dist - outer, inner - dist) / (bw * 1.6f)));
                    if (dist > outer + (bw * 1.6f) || dist < inner - (bw * 1.6f))
                    {
                        continue;
                    }

                    var col = new Color(Rgba.White);
                    float a = glow;
                    if (dist <= outer + 0.5f && dist >= inner - 0.5f)
                    {
                        float f = (outer - dist) / bw;
                        int i = Math.Min(bands.Length - 1, Math.Max(0, (int)Math.Floor(f)));
                        int j = Math.Min(bands.Length - 1, i + 1);
                        float t = f - (float)Math.Floor(f);
                        var b = new Color(bands[i]);
                        b.Mix(bands[j], Smooth(Clamp01((t - 0.75f) * 4f)));
                        b.Mix(Rgba.White, 0.6f * Clamp01(1f - (Math.Abs(dist - outer + (bw * 0.35f)) / (bw * 0.2f))));
                        float cov = Clamp01(outer - dist + 0.5f) * Clamp01(dist - inner + 0.5f);
                        col.Mix(b.ToRgba(), cov);
                        a = Math.Max(a, cov * 0.95f);
                    }

                    Put(pixels, width, px, py, col, a);
                }
            });

            return pixels;
        }
    }
}
