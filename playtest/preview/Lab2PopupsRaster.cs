using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The design lab's second round of popups (the owner, 2026-12-14: round one was "too dry"): richer engine-free rasters
    /// in the kit's manner (lit from the upper left, straight alpha), compiled into the preview only: layered bevelled
    /// frames (wood, polished gold, glass, engraved silver; rounded, domed or notched) round panels (tufted velvet, stars,
    /// a soft vignette), glossy jelly shapes, ray bursts and sparkles. The other parts are in Lab2PopupsArt.cs.
    /// </summary>
    public static partial class UiRaster
    {
        /// <summary>How a <see cref="Lab2PopupsFrame"/> looks: sizes in pixels of the picture, colours, rim and panel kinds.</summary>
        public sealed class Lab2PopupsFrameLook
        {
            public float Radius = 60f, Outline = 6f, Rim = 40f, Inner = 4f;

            /// <summary>0 plain bevel, 1 wood grain, 2 polished metal, 3 candy stripes, 4 glass.</summary>
            public int RimKind;

            public Rgba Line = Rgba.FromHex("#4A2A10");
            public Rgba RimLight = Rgba.FromHex("#FFE0A0");
            public Rgba RimMid = Rgba.FromHex("#E09040");
            public Rgba RimDark = Rgba.FromHex("#8A4A14");
            public Rgba Stripe = Rgba.White;
            public float StripeWidth = 26f;
            public Rgba InnerLine = Rgba.FromHex("#6A3A10");

            /// <summary>The panel's gradient; a transparent top leaves the panel see-through but for its inner shadow.</summary>
            public Rgba PanelTop = Rgba.FromHex("#FFF8E6");
            public Rgba PanelBottom = Rgba.FromHex("#F6E2BC");

            /// <summary>0 plain, 1 dots, 2 quilted (diamond tufts with buttons), 3 stars, 4 soft stripes.</summary>
            public int PanelKind;
            public Rgba Pattern = Rgba.FromHex("#F0D8A8");
            public Rgba Pattern2 = Rgba.FromHex("#FFD24A");
            public float PatternSize = 46f;
            public float Shadow = 0.35f;
            public Rgba ShadowColor = Rgba.FromHex("#3A1E08");

            /// <summary>Round studs in the rim: at the corners, and (with <see cref="StudsMid"/>) at the edges' middles.</summary>
            public bool Studs;
            public bool StudsMid;
            public Rgba Stud = Rgba.FromHex("#FFD86A");
            public float BevelStrength = 0.6f;

            /// <summary>0 rounded rectangle, 1 an arched (domed) top of <see cref="Arch"/> px, 2 corners notched by <see cref="Notch"/> px.</summary>
            public int Shape;
            public float Arch;
            public float Notch;

            /// <summary>How much the panel darkens toward its edges (a soft inner vignette), 0–1.</summary>
            public float Vignette;

            /// <summary>An engraved vine running along the rim's middle (metal rims).</summary>
            public bool Engrave;

            /// <summary>A bright bevel line just inside the rim (transparent: none).</summary>
            public Rgba GoldLine = Rgba.Transparent;
        }

        /// <summary>The signed distance to a <see cref="Lab2PopupsFrameLook"/>'s outline (pixels, negative inside).</summary>
        private static float Lab2Shape(float x, float y, int width, int height, float radius, Lab2PopupsFrameLook k)
        {
            switch (k.Shape)
            {
                case 1:
                {
                    float a = (width / 2f) - 0.5f, b = Math.Max(4f, k.Arch);
                    float ex = x - (width / 2f), ey = y - (b + 0.5f);
                    float k0 = Length(ex / a, ey / b), k1 = Length(ex / (a * a), ey / (b * b));
                    float de = k0 < 1e-4f ? -Math.Min(a, b) : k0 * (k0 - 1f) / Math.Max(1e-6f, k1);
                    float dr = RoundRect(x, y, 0.5f, b + 0.5f - radius, width - 0.5f, height - 0.5f, radius);
                    return Math.Min(de, dr);
                }

                case 2:
                {
                    float d = RoundRect(x, y, 0.5f, 0.5f, width - 0.5f, height - 0.5f, radius);
                    float n = k.Notch;
                    float c = Math.Min(Math.Min(Length(x, y), Length(width - x, y)), Math.Min(Length(x, height - y), Length(width - x, height - y))) - n;
                    return Math.Max(d, -c);
                }

                default:
                    return RoundRect(x, y, 0.5f, 0.5f, width - 0.5f, height - 0.5f, radius);
            }
        }

        /// <summary>
        /// A layered frame: a dark outline, a bevelled rim (shaded by its rounded profile, lit from the upper left; wood grain,
        /// polished metal bands, glossy candy stripes or glass), an inner line, and the panel with its pattern and the rim's
        /// shadow cast over its top.
        /// </summary>
        public static byte[] Lab2PopupsFrame(int width, int height, Lab2PopupsFrameLook k)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float R = Math.Min(k.Radius, Math.Min(width, height) / 2f - 0.5f);
            if (k.Shape != 0)
            {
                k.Studs = false;
            }
            float lx = -0.55f, ly = -0.83f;
            bool clear = k.PanelTop.A == 0;
            float edgeIn = k.Outline + k.Rim;
            float panelIn = edgeIn + k.Inner;
            float shadowW = Math.Max(4f, k.Rim * 0.7f);
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float d = Lab2Shape(x, y, width, height, R, k);
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    float depth = -d;
                    var col = new Color(k.Line);
                    float alpha = body;

                    // The rim.
                    float rimCover = Coverage(d + k.Outline);
                    if (rimCover > 0f && depth < edgeIn + 1.5f)
                    {
                        float t = Clamp01((depth - k.Outline) / Math.Max(1f, k.Rim));
                        float gx = Lab2Shape(x + 1f, y, width, height, R, k) - Lab2Shape(x - 1f, y, width, height, R, k);
                        float gy = Lab2Shape(x, y + 1f, width, height, R, k) - Lab2Shape(x, y - 1f, width, height, R, k);
                        float gl = Math.Max(0.001f, Length(gx, gy));
                        gx /= gl;
                        gy /= gl;
                        float facing = (gx * lx) + (gy * ly);
                        float slope = (float)Math.Cos(Math.PI * t);
                        float lit = facing * slope;
                        var r = new Color(k.RimMid);
                        switch (k.RimKind)
                        {
                            case 1:
                            {
                                // Wood: grain running along the rim.
                                bool across = Math.Abs(gx) > Math.Abs(gy);
                                float along = across ? y : x;
                                float side = across ? x : y;
                                float n = Noise(along * 0.012f, side * 0.18f, 7);
                                float grain = 0.5f + (0.5f * (float)Math.Sin((side * 0.55f) + (n * 9f) + (along * 0.004f)));
                                r.Mix(k.RimDark, 0.28f * grain * grain);
                                r.Mix(k.RimLight, 0.18f * Clamp01(Noise(along * 0.05f, side * 0.4f, 11) - 0.55f) * 3f);
                                break;
                            }

                            case 2:
                            {
                                // Polished metal: a bright band, a dark band, a bright lip.
                                float b1 = Clamp01(1f - (Math.Abs(t - 0.22f) / 0.14f));
                                float b2 = Clamp01(1f - (Math.Abs(t - 0.58f) / 0.16f));
                                float b3 = Clamp01(1f - (Math.Abs(t - 0.88f) / 0.1f));
                                r.Mix(k.RimLight, 0.9f * b1);
                                r.Mix(k.RimDark, 0.75f * b2);
                                r.Mix(k.RimLight, 0.7f * b3);
                                r.Mix(k.Line, 0.5f * Clamp01(1f - (Math.Abs(t - 0.42f) / 0.03f)));
                                break;
                            }

                            case 3:
                            {
                                // Candy: diagonal stripes.
                                float s = (x + y) / Math.Max(2f, k.StripeWidth);
                                float f = s - (float)Math.Floor(s);
                                float edge = Math.Min(Math.Abs(f - 0.25f), Math.Abs(f - 0.75f));
                                float on = f > 0.25f && f < 0.75f ? 1f : 0f;
                                float aa = Clamp01(edge * k.StripeWidth);
                                r.Mix(k.Stripe, on * aa + ((1f - on) * 0f));
                                break;
                            }

                            case 4:
                            {
                                // Glass: a pale body with a bright streak.
                                r.Mix(k.RimLight, 0.35f * Clamp01(1f - (Math.Abs(t - 0.5f) / 0.5f)));
                                break;
                            }
                        }

                        if (k.Engrave)
                        {
                            // An engraved vine: a wavy groove along the rim's middle with small leaves off it.
                            bool across = Math.Abs(gx) > Math.Abs(gy);
                            float along = across ? y : x;
                            float per = Math.Max(8f, k.Rim * 1.6f);
                            float wave = 0.5f + (0.22f * (float)Math.Sin(along / per * Math.PI * 2f));
                            float gd = Math.Abs(t - wave) * k.Rim;
                            float groove = Clamp01(1f - (gd / Math.Max(1f, k.Rim * 0.05f)));
                            float ph = (along / per) - (float)Math.Floor(along / per);
                            float lc = (float)Math.Floor(along / per) + 0.25f;
                            float leafT = wave + (ph < 0.5f ? 0.16f : -0.16f);
                            float leaf = Clamp01(1f - (Length((ph - 0.25f - (ph < 0.5f ? 0f : 0.5f)) * per / (k.Rim * 0.2f), (t - leafT) / 0.07f) * 1.0f));
                            _ = lc;
                            r.Mix(k.RimDark, 0.75f * Math.Max(groove, leaf * 0.85f));
                            r.Mix(Rgba.White, 0.5f * Clamp01(1f - (Math.Abs(t - wave - 0.06f) * k.Rim / Math.Max(1f, k.Rim * 0.035f))));
                        }

                        float strength = k.BevelStrength;
                        if (lit > 0f)
                        {
                            r.Mix(k.RimLight, strength * lit);
                        }
                        else
                        {
                            r.Mix(k.RimDark, strength * -lit);
                        }

                        // A glossy highlight along the rim's crest on its lit side.
                        float crest = Clamp01(1f - (Math.Abs(t - 0.3f) / 0.09f));
                        float glossK = k.RimKind == 2 || k.RimKind == 3 || k.RimKind == 4 ? 0.85f : 0.35f;
                        r.Mix(Rgba.White, glossK * crest * Clamp01(facing * 1.4f));
                        if (k.RimKind == 4)
                        {
                            float back = Clamp01(1f - (Math.Abs(t - 0.75f) / 0.08f));
                            r.Mix(Rgba.White, 0.5f * back * Clamp01(-facing * 1.4f));
                        }

                        col.Mix(r.ToRgba(), rimCover);
                    }

                    // The studs.
                    if (k.Studs)
                    {
                        float cr = R - (k.Outline + (k.Rim / 2f));
                        float rd = Math.Max(2f, k.Rim * 0.3f);
                        float off = R - (cr * 0.7071f);
                        for (int s = 0; s < (k.StudsMid ? 8 : 4); s++)
                        {
                            float sx, sy;
                            if (s < 4)
                            {
                                sx = (s % 2 == 0) ? off : width - off;
                                sy = (s < 2) ? off : height - off;
                                if (R < edgeIn)
                                {
                                    sx = (s % 2 == 0) ? k.Outline + (k.Rim / 2f) : width - k.Outline - (k.Rim / 2f);
                                    sy = (s < 2) ? k.Outline + (k.Rim / 2f) : height - k.Outline - (k.Rim / 2f);
                                }
                            }
                            else
                            {
                                float m = k.Outline + (k.Rim / 2f);
                                (sx, sy) = (s - 4) switch { 0 => (width / 2f, m), 1 => (width / 2f, height - m), 2 => (m, height / 2f), _ => (width - m, height / 2f) };
                            }

                            float sd = Length(x - sx, y - sy) - rd;
                            if (sd < 1.5f)
                            {
                                float nx = (x - sx) / rd, ny = (y - sy) / rd;
                                var sc = new Color(k.Stud);
                                sc.Mix(k.RimDark, Clamp01(((nx * -lx) + (ny * -ly)) * 0.8f));
                                sc.Mix(Rgba.White, 0.9f * Clamp01(1f - (Length(nx + 0.35f, ny + 0.4f) / 0.35f)));
                                var ring = new Color(k.Line);
                                ring.Mix(sc.ToRgba(), Coverage(sd + Math.Max(1f, rd * 0.18f)));
                                col.Mix(ring.ToRgba(), Coverage(sd));
                            }
                        }
                    }

                    // The inner line, then the panel.
                    float lineCover = Coverage(d + edgeIn);
                    if (lineCover > 0f)
                    {
                        col.Mix(k.InnerLine, lineCover);
                        if (k.GoldLine.A > 0)
                        {
                            float gl = Math.Max(1.5f, k.Inner * 0.55f);
                            float gd = Math.Abs(depth - edgeIn - (k.Inner * 0.5f));
                            col.Mix(k.GoldLine, Clamp01((gl / 2f) - gd + 0.5f));
                        }
                        float panelCover = Coverage(d + panelIn);
                        if (panelCover > 0f)
                        {
                            float pd = depth - panelIn;
                            float top = panelIn, bottom = height - panelIn;
                            float v = Clamp01((y - top) / Math.Max(1f, bottom - top));
                            float shade = Clamp01(1f - (pd / shadowW));
                            shade *= shade;
                            float topShade = Clamp01(1f - ((y - top) / (shadowW * 1.6f)));
                            if (clear)
                            {
                                // See-through: only the rim's shadow over whatever lies under.
                                float sa = k.Shadow * Math.Max(shade * 0.8f, topShade * topShade);
                                col.Mix(k.ShadowColor, panelCover);
                                alpha = (body * (1f - panelCover)) + (panelCover * sa);
                                Put(pixels, width, px, py, col, alpha);
                                continue;
                            }

                            var pc = new Color(k.PanelTop);
                            pc.Mix(k.PanelBottom, v);
                            float ps = k.PatternSize;
                            switch (k.PanelKind)
                            {
                                case 1:
                                {
                                    float row = (float)Math.Floor(y / ps);
                                    float ox = (row % 2f == 0f) ? 0f : ps / 2f;
                                    float cx = ((float)Math.Floor((x + ox) / ps) * ps) + (ps / 2f) - ox;
                                    float cy = (row * ps) + (ps / 2f);
                                    float dd = Length(x - cx, y - cy) - (ps * 0.16f);
                                    pc.Mix(k.Pattern, Coverage(dd) * (k.Pattern.A / 255f));
                                    break;
                                }

                                case 2:
                                {
                                    // Tufted velvet: each diamond puffed (light in its middle, dark into the seams), thin
                                    // stitched seams, a small domed button where the seams cross.
                                    float a = (x + y) / ps, b = (x - y) / ps;
                                    float fa = a - (float)Math.Floor(a), fb = b - (float)Math.Floor(b);
                                    float ea = Math.Min(fa, 1f - fa), eb = Math.Min(fb, 1f - fb);
                                    float seam = Math.Min(ea, eb) * ps * 0.7071f;
                                    float puff = Clamp01(seam / (ps * 0.34f));
                                    float lit = Clamp01(0.5f + ((0.5f - fa) * 0.8f) + ((0.5f - fb) * 0.1f));
                                    pc.Mix(k.Pattern, 0.75f * (1f - (float)Math.Sqrt(puff)));
                                    pc.Mix(Rgba.White, 0.16f * puff * puff * lit);
                                    pc.Mix(k.Pattern, 0.9f * Clamp01(1f - (seam / 0.9f)));
                                    float ba = (float)Math.Round(a), bb = (float)Math.Round(b);
                                    float bx = (ba + bb) * ps / 2f, by = (ba - bb) * ps / 2f;
                                    float br = ps * 0.075f;
                                    float bd = Length(x - bx, y - by) - br;
                                    pc.Mix(k.Pattern, 0.6f * Clamp01(1f - (Length(x - bx, y - by - (br * 0.5f)) / (br * 2.2f))));
                                    if (bd < 1f)
                                    {
                                        var bc = new Color(k.Pattern2);
                                        float nx = (x - bx) / br, ny = (y - by) / br;
                                        bc.Mix(k.Pattern, 0.5f * Clamp01((nx + ny) * 0.6f));
                                        bc.Mix(Rgba.White, 0.85f * Clamp01(1f - (Length(nx + 0.35f, ny + 0.4f) / 0.4f)));
                                        var ring = new Color(k.Pattern);
                                        ring.Mix(bc.ToRgba(), Coverage(bd + Math.Max(1f, br * 0.22f)));
                                        pc.Mix(ring.ToRgba(), Coverage(bd));
                                    }

                                    break;
                                }

                                case 3:
                                {
                                    int cx = (int)Math.Floor(x / ps), cy = (int)Math.Floor(y / ps);
                                    float hx = Hash(cx, cy, 31), hy = Hash(cx, cy, 37), hs = Hash(cx, cy, 41);
                                    float sx = (cx + 0.2f + (hx * 0.6f)) * ps, sy = (cy + 0.2f + (hy * 0.6f)) * ps;
                                    float size = ps * (0.05f + (0.12f * hs * hs));
                                    float ax = Math.Abs(x - sx) / size, ay = Math.Abs(y - sy) / size;
                                    float star = (float)(Math.Sqrt(ax) + Math.Sqrt(ay));
                                    pc.Mix(k.Pattern, Clamp01((1f - star) * size * 0.8f));
                                    pc.Mix(k.Pattern, 0.25f * Clamp01(1f - (Length(x - sx, y - sy) / (size * 2.2f))));
                                    break;
                                }

                                case 4:
                                {
                                    float s = x / ps;
                                    float f = s - (float)Math.Floor(s);
                                    pc.Mix(k.Pattern, 0.5f * Clamp01((Math.Abs(f - 0.5f) - 0.22f) * 12f));
                                    break;
                                }
                            }

                            pc.Mix(k.ShadowColor, k.Shadow * Math.Max(shade * 0.6f, topShade * topShade));
                            if (k.Vignette > 0f)
                            {
                                float vd = Clamp01(1f - (pd / Math.Max(1f, Math.Min(width, height) * 0.22f)));
                                pc.Mix(k.ShadowColor, k.Vignette * vd * vd);
                            }
                            col.Mix(pc.ToRgba(), panelCover);
                        }
                    }

                    Put(pixels, width, px, py, col, alpha);
                }
            });

            return pixels;
        }

        /// <summary>
        /// A glossy jelly shape (a button, a tile, a pill): a dark outline, a side of <paramref name="depth"/> px under the
        /// face, the face lit from above with a glossy upper half, a light lip along its bottom and a bright dot of shine.
        /// </summary>
        public static byte[] Lab2PopupsGloss(int width, int height, float radius, Rgba face, Rgba light, Rgba dark, Rgba line, float outline, float depth, float gloss = 0.55f)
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
                    float sideCover = Coverage(d + outline);
                    if (sideCover > 0f)
                    {
                        var s = new Color(dark);
                        s.Mix(line, 0.3f * Clamp01((y - fb) / Math.Max(1f, depth)));
                        col.Mix(s.ToRgba(), sideCover);
                    }

                    float df = RoundRect(x, y, fl, ft, fr, fb, fr0);
                    float cover = Coverage(df);
                    if (cover > 0f)
                    {
                        float v = (y - ft) / Math.Max(1f, fb - ft);
                        float u = (x - fl) / Math.Max(1f, fr - fl);
                        var f = new Color(light);
                        f.Mix(face, Clamp01(v * 1.6f));
                        f.Mix(dark, 0.35f * Clamp01((v - 0.62f) * 2.6f));
                        // The bottom lip: a lighter band just inside the face's bottom edge.
                        f.Mix(light, 0.45f * Clamp01(1f - (Math.Abs(fb - y - ((fb - ft) * 0.08f)) / ((fb - ft) * 0.07f))) * Clamp01(-df / 2f));
                        // The gloss: a soft white band over the upper half, inset from the edges.
                        float gin = RoundRect(x, y, fl + ((fb - ft) * 0.12f), ft + ((fb - ft) * 0.07f), fr - ((fb - ft) * 0.12f), ft + ((fb - ft) * 0.48f), fr0 * 0.8f);
                        float g = Clamp01(-gin / Math.Max(1f, (fb - ft) * 0.08f));
                        f.Mix(Rgba.White, gloss * g * (1f - (Clamp01((v - 0.07f) / 0.41f) * 0.75f)));
                        // A bright shine dot at the upper left.
                        float dot = Length((x - fl - ((fb - ft) * 0.42f)) / ((fb - ft) * 0.16f), (y - ft - ((fb - ft) * 0.24f)) / ((fb - ft) * 0.09f));
                        f.Mix(Rgba.White, 0.85f * Clamp01((1f - dot) * 3f));
                        // The face's thin rim darker.
                        f.Mix(dark, 0.4f * Clamp01(1f - (-df / 2.5f)));
                        col.Mix(f.ToRgba(), cover);
                        _ = u;
                    }

                    Put(pixels, width, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>A soft burst of <paramref name="count"/> rays of <paramref name="color"/> fading out from the middle, with a glow.</summary>
        public static byte[] Lab2PopupsBurst(int size, Rgba color, int count, float strength, float twist = 0f)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f;
            Rows(size, size, py =>
            {
                for (int px = 0; px < size; px++)
                {
                    float dx = px + 0.5f - c, dy = py + 0.5f - c;
                    float dist = Length(dx, dy) / c;
                    if (dist >= 1f)
                    {
                        continue;
                    }

                    float angle = (float)Math.Atan2(dy, dx) + (twist * dist);
                    float ray = Clamp01(((0.5f + (0.5f * (float)Math.Cos(count * angle))) - 0.45f) * 4f);
                    float fade = (float)Math.Pow(1f - dist, 1.3f);
                    float a = strength * ((ray * 0.75f * fade) + (0.55f * (float)Math.Pow(Clamp01(1f - (dist / 0.5f)), 2)));
                    var col = new Color(color);
                    col.Mix(Rgba.White, 0.6f * Clamp01(1f - (dist / 0.25f)));
                    Put(pixels, size, px, py, col, a * (color.A / 255f));
                }
            });

            return pixels;
        }

        /// <summary>A sparkle: four long thin points of <paramref name="color"/>, a white core and a soft halo.</summary>
        public static byte[] Lab2PopupsSparkle(int size, Rgba color)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f;
            for (int py = 0; py < size; py++)
            {
                for (int px = 0; px < size; px++)
                {
                    float x = Math.Abs(px + 0.5f - c) / c, y = Math.Abs(py + 0.5f - c) / c;
                    float s = (float)(Math.Pow(x, 0.42) + Math.Pow(y, 0.42));
                    float star = Clamp01((1f - s) * c * 0.25f);
                    float halo = 0.45f * (float)Math.Pow(Clamp01(1f - (Length(x, y) / 0.55f)), 2);
                    float a = Math.Max(star, halo);
                    if (a <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(color);
                    col.Mix(Rgba.White, Clamp01(1f - (s / 0.9f)));
                    Put(pixels, size, px, py, col, a);
                }
            }

            return pixels;
        }

    }
}
