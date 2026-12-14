using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The second design lab's shop-card pictures (the owner's word of 2026-12-14 on round one: "too dry, even our current
    /// one came out better"): layered, bevelled tiles in five materials (cream, wooden crate, jewel box, candy, sky), ribbons
    /// with folds and stitches, starbursts, gems, clouds, rays and sparkles; engine-free rasters lit from the upper left,
    /// straight alpha, compiled into the preview only.
    /// </summary>
    public static partial class UiRaster
    {
        /// <summary>The surface of a <see cref="Lab2CardsTile"/>: sizes are shares of the picture's width.</summary>
        public sealed class Lab2CardsLook
        {
            public float Radius = 0.1f;
            public Rgba Line = Rgba.FromHex("#3A1E0C");
            public float Outline = 0.014f;
            public float Depth = 0.03f;
            public Rgba Side = Rgba.FromHex("#7A4318");
            public float Rim = 0.05f;
            public Rgba RimTop = Rgba.FromHex("#FFE9A8"), RimMid = Rgba.FromHex("#F2B94A"), RimLow = Rgba.FromHex("#B8701C");
            public float Bevel = 0.8f;
            public bool Metal;
            public bool Grain;
            public float InnerLine = 0.008f;
            public Rgba InnerLineColor = Rgba.FromHex("#5A2E0E");
            public Rgba PanelTop = Rgba.FromHex("#FFF7E2"), PanelBottom = Rgba.FromHex("#F6DFAE");
            public float InnerShadow = 0.45f;
            public Rgba Shadow = Rgba.FromHex("#3A1E0C");
            public float Vignette;
            public Rgba VignetteColor = Rgba.Black;

            /// <summary>0 none, 1 diagonal stripes, 2 tufted velvet, 3 clouds along the bottom, 4 horizontal boards.</summary>
            public int Pattern;
            public Rgba PatternColor = Rgba.White;
            public float PatternAlpha = 0.3f;
            public float PatternScale = 0.1f;
            public float Gloss;
            public float Sweep;
            public int Seed = 1;

            /// <summary>Candy sprinkles scattered over the panel.</summary>
            public bool Sprinkles;

            /// <summary>Where the clouds' banks stand (share of the panel's height) with <see cref="Pattern"/> 3.</summary>
            public float CloudBase = 0.62f;

            /// <summary>Metal corner brackets over the rim's corners (none when transparent).</summary>
            public Rgba Bracket = Rgba.Transparent;

            /// <summary>The brackets' polished light and shade, and which corners carry one (1 top left, 2 top right, 4 bottom left, 8 bottom right).</summary>
            public Rgba BracketLight = Rgba.FromHex("#F4F7FA"), BracketDark = Rgba.FromHex("#8E99A6"), BracketLine = Rgba.FromHex("#4A5560");
            public int BracketCorners = 15;

            /// <summary>A glossy top: white from this alpha at the panel's top to nothing at 40% of its height.</summary>
            public float GlossTop;

            /// <summary>A warm light in the panel (centre and radius in shares of the panel).</summary>
            public Rgba Light = Rgba.White;
            public float LightAlpha, LightX = 0.5f, LightY = 0.42f, LightRadius = 0.5f;

            /// <summary>A bright line just inside the panel's edge.</summary>
            public float PanelEdgeLight;

            /// <summary>A horizon band of <see cref="HorizonColor"/> at this share of the panel's height (0 none).</summary>
            public float Horizon;
            public Rgba HorizonColor = Rgba.FromHex("#FFB27A"), HorizonLow = Rgba.FromHex("#E98AC0");
        }

        /// <summary>
        /// A layered shop tile: a thick dark outline, a side under the face (<see cref="Lab2CardsLook.Depth"/>), a bevelled rim
        /// (polished metal with bands, or wooden boards with grain, mitred seams and nails), a thin dark line, and the inner
        /// panel pressed in with its pattern, its inner shadow, a gloss and a shine sweep.
        /// </summary>
        public static byte[] Lab2CardsTile(int width, int height, Lab2CardsLook k)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float w = width;
            float radius = k.Radius * w, ol = Math.Max(1.5f, k.Outline * w), dp = k.Depth * w, rim = k.Rim * w, il = k.InnerLine * w;
            float faceB = height - 0.5f - dp;
            float inset = ol + rim + il;
            float pl = 0.5f + inset, pt = 0.5f + inset, pr = width - 0.5f - inset, pb = faceB - inset;
            float lx = -0.42f, ly = -0.9f;
            float shadowPx = Math.Max(2f, w * 0.06f);
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float dB = RoundRect(x, y, 0.5f, 0.5f, width - 0.5f, height - 0.5f, radius);
                    float body = Coverage(dB);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(k.Line);
                    float sideCover = Coverage(dB + ol);
                    if (sideCover > 0f)
                    {
                        var s = new Color(k.Side);
                        s.Mix(Rgba.Black, 0.3f * Clamp01((y - faceB) / Math.Max(1f, dp)));
                        col.Mix(s.ToRgba(), sideCover);
                    }

                    float dF = RoundRect(x, y, 0.5f, 0.5f, width - 0.5f, faceB, radius);
                    col.Mix(k.Line, Coverage(dF));
                    float rimCover = Coverage(dF + ol);
                    if (rimCover > 0f)
                    {
                        float t = Clamp01(-(dF + ol) / Math.Max(1f, rim));
                        float nx = RoundRect(x + 1f, y, 0.5f, 0.5f, width - 0.5f, faceB, radius) - RoundRect(x - 1f, y, 0.5f, 0.5f, width - 0.5f, faceB, radius);
                        float ny = RoundRect(x, y + 1f, 0.5f, 0.5f, width - 0.5f, faceB, radius) - RoundRect(x, y - 1f, 0.5f, 0.5f, width - 0.5f, faceB, radius);
                        float nl = Math.Max(1e-4f, Length(nx, ny));
                        nx /= nl;
                        ny /= nl;
                        float v = y / height;
                        var r = new Color(k.RimMid);
                        r.Mix(k.RimTop, Clamp01((0.5f - v) * 2.2f));
                        r.Mix(k.RimLow, Clamp01((v - 0.5f) * 2.2f));
                        if (k.Grain)
                        {
                            // Boards: the top and bottom ones run the whole width, the side ones between them, end-grain seams where they meet.
                            float band = ol + rim;
                            bool horizontal = y < band || y > faceB - band;
                            float along = horizontal ? x : y, across = horizontal ? y : x;
                            float sc = 470f / w;
                            float g = Noise((across * sc / 5f) + (Noise(along * sc / 40f, across * sc / 9f, k.Seed + 2) * 1.6f), along * sc / 110f, k.Seed);
                            float ring = Math.Abs(((g * 7f) % 1f) - 0.5f);
                            r.Scale(0.84f + (0.26f * g));
                            r.Mix(k.RimLow.Darken(0.35f), 0.32f * Clamp01(1f - (ring / 0.08f)));
                            if (!horizontal)
                            {
                                float seamD = Math.Min(Math.Abs(y - band), Math.Abs(y - (faceB - band)));
                                r.Mix(k.Line, 0.85f * Clamp01(1f - (seamD / Math.Max(1.2f, ol * 0.6f))));
                                // The board under the seam sits in the shade of the one over it.
                                r.Mix(Rgba.Black, 0.18f * Clamp01(1f - (seamD / (rim * 0.35f))) * (y < faceB / 2f ? 1f : 0f));
                            }
                        }

                        float tilt = (float)Math.Cos(Math.PI * t);
                        float lit = ((nx * lx) + (ny * ly)) * tilt * k.Bevel;
                        if (lit > 0f)
                        {
                            r.Mix(Rgba.White, lit * 0.55f);
                        }
                        else
                        {
                            r.Mix(Rgba.Black, -lit * 0.4f);
                        }

                        if (k.Metal)
                        {
                            // Three bands across the diagonal: light at the upper left, dark at the lower right.
                            float diag = ((x / w) + (y / height)) / 2f;
                            r.Mix(k.RimTop, 0.55f * Clamp01((0.5f - diag) * 2.4f));
                            r.Mix(k.RimLow, 0.55f * Clamp01((diag - 0.5f) * 2.4f));
                            // A white specular line along the rim's inner edge.
                            float fromInner = rim + dF + ol;
                            r.Mix(Rgba.White, 0.8f * Clamp01(1f - (Math.Abs(fromInner - 2.5f) / 1.4f)) * Clamp01(0.75f - (diag * 0.6f)));
                            // Polished bands: a bright one along the rim's outer third, a dark one by its inner edge.
                            float band = Clamp01(1f - (Math.Abs(t - 0.3f) / 0.13f));
                            r.Mix(Rgba.White, 0.55f * band * Clamp01(0.4f + (-ny * 0.6f) + 0.3f));
                            float low = Clamp01(1f - (Math.Abs(t - 0.78f) / 0.14f));
                            r.Mix(k.RimLow.Darken(0.25f), 0.45f * low);
                        }

                        // A crisp light line on the rim's outer edge.
                        r.Mix(Rgba.White, 0.35f * Clamp01(1f - (t * rim / 2.2f)) * Clamp01(-ny + 0.2f));
                        col.Mix(r.ToRgba(), rimCover);
                    }

                    float innerCover = Coverage(dF + ol + rim);
                    if (innerCover > 0f)
                    {
                        col.Mix(k.InnerLineColor, innerCover);
                    }

                    float dP = dF + inset;
                    float panelCover = Coverage(dP);
                    if (panelCover > 0f)
                    {
                        float u = (x - pl) / Math.Max(1f, pr - pl), v = (y - pt) / Math.Max(1f, pb - pt);
                        var f = new Color(k.PanelBottom);
                        f.Mix(k.PanelTop, Clamp01(1f - v));
                        Pattern(ref f, k, x - pl, y - pt, pr - pl, pb - pt, u, v);
                        if (k.Sprinkles)
                        {
                            Sprinkle(ref f, x - pl, y - pt, pr - pl, k.Seed);
                        }
                        if (k.Vignette > 0f)
                        {
                            float rr = Length((u - 0.5f) * 1.6f, (v - 0.42f) * 1.3f);
                            f.Mix(k.VignetteColor, k.Vignette * Clamp01(rr - 0.35f));
                        }

                        if (k.LightAlpha > 0f)
                        {
                            float lr = Length((u - k.LightX) * (pr - pl), (v - k.LightY) * (pb - pt)) / Math.Max(1f, k.LightRadius * (pr - pl));
                            f.Mix(k.Light, k.LightAlpha * Smooth(Clamp01(1f - lr)));
                        }

                        if (k.Horizon > 0f)
                        {
                            float hb = Clamp01((v - (k.Horizon - 0.25f)) / 0.25f);
                            var hc = new Color(k.HorizonColor);
                            hc.Mix(k.HorizonLow, Clamp01((v - k.Horizon) / 0.3f));
                            f.Mix(hc.ToRgba(), 0.85f * Smooth(hb));
                        }

                        if (k.GlossTop > 0f)
                        {
                            f.Mix(Rgba.White, k.GlossTop * Clamp01(1f - (v / 0.4f)));
                        }

                        if (k.Gloss > 0f)
                        {
                            // A glossy arc over the panel's top.
                            float g = Ellipse(u - 0.5f, v + 0.25f, 0.62f, 0.5f);
                            f.Mix(Rgba.White, k.Gloss * Clamp01(-g * 6f) * Clamp01(1f - (v * 2.2f)));
                        }

                        if (k.Sweep > 0f)
                        {
                            float s = (u * 0.8f) + (v * 0.5f);
                            float band = Clamp01(1f - (Math.Abs(s - 0.42f) / 0.07f)) + (0.6f * Clamp01(1f - (Math.Abs(s - 0.55f) / 0.025f)));
                            f.Mix(Rgba.White, k.Sweep * band);
                        }

                        float depthIn = -dP;
                        float shade = (1f - Clamp01(depthIn / shadowPx)) * k.InnerShadow;
                        float topBias = Clamp01((1f - v) * 1.4f);
                        f.Mix(k.Shadow, shade * (0.35f + (0.65f * topBias)));
                        if (k.PanelEdgeLight > 0f)
                        {
                            f.Mix(Rgba.White, k.PanelEdgeLight * Clamp01(1f - (Math.Abs(depthIn - 2.5f) / 1.6f)));
                        }

                        // A thin light lip along the panel's bottom edge.
                        f.Mix(Rgba.White, 0.35f * Clamp01(1f - (depthIn / 2.5f)) * Clamp01((v - 0.8f) * 5f));
                        col.Mix(f.ToRgba(), panelCover);
                    }

                    if (k.Bracket.A > 0)
                    {
                        // An L-shaped polished metal plate over the chosen corners of the rim.
                        bool left = x < w / 2f, upper = y < faceB / 2f;
                        int bit = upper ? (left ? 1 : 2) : (left ? 4 : 8);
                        float qx = Math.Min(x - 0.5f, width - 0.5f - x), qy = Math.Min(y - 0.5f, faceB - y);
                        float L = ol + (rim * 2.4f), T = ol + (rim * 1.0f);
                        float dl = Math.Min(Math.Max(qx - L, qy - T), Math.Max(qx - T, qy - L));
                        dl = Math.Max(dl, dF);
                        float cb = Coverage(dl);
                        if ((k.BracketCorners & bit) != 0 && cb > 0f && y < faceB + 1f)
                        {
                            var m = new Color(k.BracketDark);
                            float g = Clamp01(((qx + qy) / (L * 1.1f)));
                            float vv = y / height;
                            m.Mix(k.BracketLight, Clamp01(1f - g) * (upper ? 1f : 0.7f) + (left ? 0.15f : 0f));
                            m.Mix(k.Bracket, 0.35f);
                            m.Mix(Rgba.Black, 0.25f * Clamp01((vv - 0.55f) * 2f));
                            // A white specular line just inside the plate's edge, and a dark outline.
                            m.Mix(Rgba.White, 0.75f * Clamp01(1f - (Math.Abs(dl + 3.2f) / 1.3f)) * (upper ? 1f : 0.6f));
                            m.Mix(k.BracketLine, Clamp01(1f - ((-dl) / Math.Max(1.6f, ol * 0.55f))));
                            // Rivets.
                            float rv = Math.Min(Length(qx - (ol + (rim * 0.5f)), qy - (ol + (rim * 0.5f))), Math.Min(Length(qx - (ol + (rim * 1.75f)), qy - (ol + (rim * 0.5f))), Length(qx - (ol + (rim * 0.5f)), qy - (ol + (rim * 1.75f))))) - (rim * 0.13f);
                            if (rv < 1f)
                            {
                                var n = new Color(k.BracketDark);
                                n.Mix(Rgba.White, 0.8f * Clamp01(1f - (Math.Abs(rv + (rim * 0.08f)) / (rim * 0.06f))));
                                n.Mix(k.BracketLine, Clamp01(1f - (Math.Abs(rv) / 1.2f)));
                                m.Mix(n.ToRgba(), Coverage(rv));
                            }

                            col.Mix(m.ToRgba(), cb);
                        }
                    }

                    // Nails on wooden boards: at the rim's corners and middles.
                    if (k.Grain)
                    {
                        float nr = rim * 0.17f, mid = ol + (rim / 2f);
                        float[] nxs = { mid, w / 2f, w - mid };
                        float[] nys = { mid, (faceB / 2f), faceB - mid };
                        for (int i = 0; i < 3; i++)
                        {
                            for (int j = 0; j < 3; j++)
                            {
                                if (i == 1 && j == 1)
                                {
                                    continue;
                                }

                                float dn = Length(x - nxs[i], y - nys[j]) - nr;
                                float c = Coverage(dn);
                                if (c > 0f)
                                {
                                    var n = new Color(Rgba.FromHex("#6B6E74"));
                                    float hx = (x - nxs[i] + (nr * 0.35f)) / nr, hy = (y - nys[j] + (nr * 0.35f)) / nr;
                                    n.Mix(Rgba.FromHex("#E8ECF0"), Clamp01(1f - Length(hx, hy) * 1.4f));
                                    n.Mix(Rgba.FromHex("#2A2C30"), Clamp01((-dn < 1.5f ? 1f : 0f)) * 0.8f);
                                    col.Mix(n.ToRgba(), c);
                                }
                            }
                        }
                    }

                    Put(pixels, width, px, py, col, body);
                }
            });

            return pixels;
        }

        private static void Pattern(ref Color f, Lab2CardsLook k, float x, float y, float pw, float ph, float u, float v)
        {
            float scale = Math.Max(4f, k.PatternScale * pw);
            switch (k.Pattern)
            {
                case 1:
                {
                    float s = (x + (y * 0.75f)) / scale;
                    float fr = s - (float)Math.Floor(s);
                    float tri = Math.Abs(fr - 0.5f);
                    float m = Clamp01(((0.25f - tri) * scale / 1.2f) + 0.5f);
                    f.Mix(k.PatternColor, k.PatternAlpha * m);
                    break;
                }

                case 2:
                {
                    // Tufted cushions: each diamond puffed up with a soft light on its upper left, creased along the seams,
                    // a covered button with a specular dot at each crossing, and a faint satin sheen.
                    float a = (x + y) / scale, b = (x - y) / scale;
                    float fa = a - (float)Math.Floor(a) - 0.5f, fb = b - (float)Math.Floor(b) - 0.5f;
                    float puff = 1f - (Math.Max(Math.Abs(fa), Math.Abs(fb)) * 2f);
                    f.Scale(0.74f + (0.36f * Smooth(Clamp01(puff * 1.6f))));
                    float hl = Length(fa + 0.13f, fb) / 0.36f;
                    f.Mix(Rgba.White, k.PatternAlpha * 0.75f * Smooth(Clamp01(1f - hl)));
                    // The puckers: darker folds running from each button into the cushion.
                    float fold = Math.Min(Math.Abs(fa), Math.Abs(fb)) * scale;
                    f.Mix(Rgba.Black, 0.18f * Clamp01(1f - (fold / (scale * 0.05f))) * Clamp01(1f - (puff * 1.4f)));
                    float seam = Math.Min(0.5f - Math.Abs(fa), 0.5f - Math.Abs(fb)) * scale;
                    f.Mix(Rgba.Black, 0.45f * Clamp01(1f - (seam / Math.Max(2.2f, scale * 0.07f))));
                    // Satin sheen in long diagonal waves.
                    f.Mix(Rgba.White, 0.08f * Clamp01((float)Math.Sin((u * 5f) - (v * 3f)) * 2f));
                    float dbx = (0.5f - Math.Abs(fa)) * scale, dby = (0.5f - Math.Abs(fb)) * scale;
                    float button = Length(dbx, dby) - (scale * 0.085f);
                    if (button < 1f)
                    {
                        var g = new Color(k.PatternColor);
                        float bl = Length(dbx - (scale * 0.0f), dby) / (scale * 0.085f);
                        g.Mix(Rgba.Black, 0.35f * Clamp01(bl - 0.4f));
                        float spec = Length(((x + y) / scale) - (float)Math.Round((x + y) / scale) + 0.03f, ((x - y) / scale) - (float)Math.Round((x - y) / scale)) * scale;
                        g.Mix(Rgba.White, 0.9f * Clamp01(1f - (spec / (scale * 0.03f))));
                        f.Mix(g.ToRgba(), Coverage(button));
                        f.Mix(Rgba.Black, 0.5f * Clamp01(1f - (Math.Abs(button) / 1.2f)));
                    }

                    break;
                }

                case 3:
                {
                    // Two banks of puffy clouds: a paler one behind, a white one in front, each bump lit on its upper side.
                    float back = CloudBank(x, y, pw, ph, k.CloudBase, 0.16f, 3, out float backLit);
                    if (back < 1f)
                    {
                        var c = new Color(k.PatternColor.Darken(0.08f));
                        c.Mix(k.PatternColor.Mix(Rgba.White, 0.55f), Smooth(Clamp01(backLit * 1.8f)));
                        f.Mix(c.ToRgba(), Coverage(back) * 0.95f);
                        f.Mix(k.PatternColor.Darken(0.3f), 0.45f * Clamp01(1f - (Math.Abs(back + 1f) / 1.6f)));
                    }

                    float front = CloudBank(x, y, pw, ph, k.CloudBase + 0.13f, 0.15f, 11, out float frontLit);
                    if (front < 1f)
                    {
                        var c = new Color(k.PatternColor);
                        c.Mix(Rgba.White, Smooth(Clamp01(frontLit * 1.9f)));
                        f.Mix(c.ToRgba(), Coverage(front));
                        f.Mix(k.PatternColor.Darken(0.35f), 0.6f * Clamp01(1f - (Math.Abs(front + 1f) / 1.6f)));
                    }

                    break;
                }

                case 4:
                {
                    float boardH = Math.Max(6f, scale);
                    float bi = (float)Math.Floor(y / boardH);
                    float by = y - (bi * boardH);
                    float sc = 400f / pw;
                    float g = Noise((x * sc / 120f) + (bi * 7.3f), (y * sc / 5f) + (Noise(x * sc / 50f, bi, k.Seed + 5) * 1.4f), k.Seed + 3);
                    float ring = Math.Abs(((g * 6f) % 1f) - 0.5f);
                    f.Scale(0.88f + (0.18f * g) + (0.06f * Hash((int)bi, 3, k.Seed)));
                    f.Mix(k.PatternColor, k.PatternAlpha * Clamp01(1f - (ring / 0.07f)));
                    f.Mix(Rgba.Black, 0.4f * Clamp01(1f - (by / 2f)));
                    f.Mix(Rgba.White, 0.18f * Clamp01(1f - (Math.Abs(by - 3f) / 2f)));
                    break;
                }
            }
        }

        private static void Sprinkle(ref Color f, float x, float y, float pw, int seed)
        {
            // Chunky candy sprinkles, only in the corners (away from the pack in the middle).
            float cell = Math.Max(10f, pw * 0.14f);
            int cx = (int)Math.Floor(x / cell), cy = (int)Math.Floor(y / cell);
            for (int oy = -1; oy <= 1; oy++)
            {
                for (int ox = -1; ox <= 1; ox++)
                {
                    int ix = cx + ox, iy = cy + oy;
                    if (Hash(ix, iy, seed + 21) > 0.7f)
                    {
                        continue;
                    }

                    float sx = (ix + 0.2f + (0.6f * Hash(ix, iy, seed + 22))) * cell, sy = (iy + 0.2f + (0.6f * Hash(ix, iy, seed + 23))) * cell;
                    float su = sx / pw, sv = sy / (pw * 1.0f);
                    float away = Length((su - 0.5f) / 0.36f, (sv - 0.42f) / 0.34f);
                    if (away < 0.88f || sv > 0.7f)
                    {
                        continue;
                    }

                    float ang = Hash(ix, iy, seed + 24) * 3.1416f;
                    bool round = Hash(ix, iy, seed + 26) < 0.35f;
                    float half = round ? 0f : cell * 0.1f, thick = cell * 0.085f;
                    float ax = (float)Math.Cos(ang) * half, ay = (float)Math.Sin(ang) * half;
                    float d = Segment(x, y, sx - ax, sy - ay, sx + ax, sy + ay) - thick;
                    if (d < 1.5f)
                    {
                        int pick = (int)(Hash(ix, iy, seed + 25) * 5f);
                        Rgba c = pick switch { 0 => Rgba.FromHex("#FFFFFF"), 1 => Rgba.FromHex("#FF4F93"), 2 => Rgba.FromHex("#FFD21F"), 3 => Rgba.FromHex("#2FB8FF"), _ => Rgba.FromHex("#4FD86A") };
                        var s = new Color(c);
                        s.Mix(Rgba.Black, 0.3f * Clamp01((y - sy) / thick));
                        float dot = Length(x - (sx - (ax * 0.5f) - (thick * 0.3f)), y - (sy - (ay * 0.5f) - (thick * 0.35f))) - (thick * 0.32f);
                        s.Mix(Rgba.White, 0.9f * Coverage(dot));
                        var o = new Color(Rgba.FromHex("#3A1E30"));
                        o.Mix(s.ToRgba(), Coverage(d + 1.3f));
                        f.Mix(o.ToRgba(), Coverage(d));
                    }
                }
            }
        }

        private static float CloudBank(float x, float y, float pw, float ph, float baseShare, float sizeShare, int seed, out float lit)
        {
            float d = float.MaxValue;
            lit = 0f;
            int count = 7;
            for (int i = 0; i < count; i++)
            {
                float cx = pw * ((i + 0.15f + (Hash(i, seed, 5) * 0.6f)) / (count - 1f) * 1.1f - 0.05f);
                float r = ph * sizeShare * (0.75f + (0.6f * Hash(i, seed, 9)));
                float cy = (ph * baseShare) + (r * 0.35f);
                d = Math.Min(d, Length(x - cx, y - cy) - r);
                lit = Math.Max(lit, 1f - Length((x - cx + (r * 0.15f)) / r, (y - cy + (r * 0.35f)) / (r * 0.95f)));
            }

            d = Math.Min(d, (ph * (baseShare + 0.06f)) - y);
            return d;
        }

        /// <summary>
        /// A ribbon banner: a band arched up by <paramref name="arch"/> (share of the height) with stitches along both edges,
        /// its folded tails with V notches behind its ends (none with <paramref name="tails"/> off), lit from above, outlined.
        /// </summary>
        public static byte[] Lab2CardsRibbon(int width, int height, Rgba face, Rgba top, Rgba deep, Rgba line, float arch = 0.12f, bool tails = true)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float w = width, h = height;
            float ol = Math.Max(1.5f, h * 0.06f);
            float archPx = arch * h;
            float bandTop = ol + archPx, bandH = h * (tails ? 0.68f : 1f) - (ol * 2f) - archPx;
            float a = tails ? w * 0.13f : ol, f = w * 0.06f;
            float tailTop = bandTop + (bandH * 0.38f), tailBottom = h - ol - (archPx * 0f);
            Rows(width, height, py =>
            {
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float xs = (x / w * 2f) - 1f;
                    // The arch: lift the middle.
                    float y = py + 0.5f + (archPx * (1f - (xs * xs))) - archPx;
                    var col = new Color(line);
                    float alpha = 0f;
                    if (tails)
                    {
                        // The tails (deep), V-notched at their outer ends.
                        for (int side = 0; side < 2; side++)
                        {
                            float tx = side == 0 ? x : w - x;
                            float midY = (tailTop + tailBottom) / 2f, halfH = Math.Max(1f, (tailBottom - tailTop) / 2f);
                            float depthN = a * 0.42f, slopeN = depthN / halfH;
                            float dn = ((tx - ol) - (depthN * (1f - (Math.Abs(y - midY) / halfH)))) / (float)Math.Sqrt(1f + (slopeN * slopeN));
                            float dBox = Math.Max(Math.Max(ol - tx, tx - (a + f)), Math.Max(tailTop - y, y - tailBottom));
                            float d = Math.Max(dBox, -dn);
                            float c = Coverage(d - ol);
                            if (c > 0f)
                            {
                                var t = new Color(deep);
                                t.Mix(top, 0.25f * Clamp01(1f - ((y - tailTop) / (tailBottom - tailTop)) * 2f));
                                float inner = Coverage(d);
                                var lc = new Color(line);
                                lc.Mix(t.ToRgba(), inner);
                                Over(ref col, ref alpha, lc, c);
                            }

                            // The fold where the band turns back into the tail.
                            float fx0 = a, fx1 = a + f;
                            float fy0 = bandTop + bandH, fy1 = tailBottom;
                            if (tx > fx0 - ol && tx < fx1 + ol && y > fy0 - ol && y < fy1 + ol)
                            {
                                // The triangle (fx0, fy0) – (fx1, fy0) – (fx1, fy1).
                                float e1 = fy0 - y;
                                float e2 = tx - fx1;
                                float slope = (fy1 - fy0) / Math.Max(1f, fx1 - fx0);
                                float e3 = ((y - fy0) - ((tx - fx0) * slope)) / (float)Math.Sqrt(1f + (slope * slope));
                                float d2 = Math.Max(e1, Math.Max(e2, e3));
                                float c2 = Coverage(d2 - ol);
                                if (c2 > 0f)
                                {
                                    var lc = new Color(line);
                                    lc.Mix(deep.Darken(0.35f), Coverage(d2));
                                    Over(ref col, ref alpha, lc, c2);
                                }
                            }
                        }
                    }

                    float dBand = RoundRect(x, y, a, bandTop, w - a, bandTop + bandH, bandH * 0.12f);
                    float cb = Coverage(dBand - ol);
                    if (cb > 0f)
                    {
                        float v = Clamp01((y - bandTop) / Math.Max(1f, bandH));
                        var b = new Color(face);
                        b.Mix(top, Clamp01((0.5f - v) * 2f));
                        b.Mix(deep, Clamp01((v - 0.65f) * 2.4f) * 0.7f);
                        b.Mix(Rgba.White, 0.45f * Clamp01(1f - (Math.Abs(v - 0.16f) / 0.07f)));
                        // Stitches along both edges.
                        float sy1 = 0.2f, sy2 = 0.82f;
                        float dash = (x / Math.Max(3f, bandH * 0.16f)) % 2f;
                        float stitch = Math.Max(Clamp01(1f - (Math.Abs(v - sy1) * bandH / Math.Max(0.8f, bandH * 0.025f))), Clamp01(1f - (Math.Abs(v - sy2) * bandH / Math.Max(0.8f, bandH * 0.025f))));
                        if (dash < 1.1f && x > a + (bandH * 0.15f) && x < w - a - (bandH * 0.15f))
                        {
                            b.Mix(top.Lighten(0.5f), 0.75f * stitch);
                        }

                        var lc = new Color(line);
                        lc.Mix(b.ToRgba(), Coverage(dBand));
                        Over(ref col, ref alpha, lc, cb);
                    }

                    if (alpha > 0f)
                    {
                        Put(pixels, width, px, py, col, alpha);
                    }
                }
            });

            return pixels;
        }

        private static void Over(ref Color col, ref float alpha, Color c, float cover)
        {
            if (alpha <= 0f)
            {
                col = c;
                alpha = cover;
                return;
            }

            float outA = cover + (alpha * (1f - cover));
            float keep = alpha * (1f - cover) / Math.Max(1e-4f, outA), take = cover / Math.Max(1e-4f, outA);
            col.R = (col.R * keep) + (c.R * take);
            col.G = (col.G * keep) + (c.G * take);
            col.B = (col.B * keep) + (c.B * take);
            alpha = outA;
        }

        /// <summary>
        /// A starburst seal of <paramref name="points"/> rounded points: outlined, lit from above, an inner ring of
        /// <paramref name="ring"/> and a gloss over its upper half.
        /// </summary>
        public static byte[] Lab2CardsBurst(int size, int points, Rgba face, Rgba top, Rgba deep, Rgba line, Rgba ring, float depth = 0.2f)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f, R = size * 0.48f, ol = Math.Max(1.5f, size * 0.035f);
            Rows(size, size, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < size; px++)
                {
                    float x = px + 0.5f;
                    float dx = x - c, dy = y - c;
                    float ang = (float)Math.Atan2(dy, dx);
                    float rr = R * (1f - (depth * (0.5f + (0.5f * (float)Math.Cos(points * ang)))));
                    float d = (Length(dx, dy) - rr) * 0.85f;
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(line);
                    float inner = Coverage(d + ol);
                    if (inner > 0f)
                    {
                        float v = y / size;
                        var f = new Color(face);
                        f.Mix(top, Clamp01((0.55f - v) * 2f));
                        f.Mix(deep, Clamp01((v - 0.55f) * 2f));
                        float ringD = Math.Abs(Length(dx, dy) - (R * (1f - depth) * 0.78f)) - (size * 0.012f);
                        f.Mix(ring, 0.85f * Coverage(ringD));
                        float g = Ellipse(dx + (size * 0.06f), dy + (size * 0.16f), size * 0.27f, size * 0.15f);
                        f.Mix(Rgba.White, 0.45f * Clamp01(-g / (size * 0.05f)));
                        col.Mix(f.ToRgba(), inner);
                    }

                    Put(pixels, size, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>A glossy capsule button: a thick outline, a side under the face, the face lit from above with a long gloss and a shine dot.</summary>
        public static byte[] Lab2CardsButton(int width, int height, Rgba face, Rgba top, Rgba deep, Rgba line)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float h = height, ol = Math.Max(1.5f, h * 0.07f), dp = h * 0.11f;
            float r = h / 2f;
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float dB = RoundRect(x, y, 0.5f, 0.5f, width - 0.5f, height - 0.5f, r);
                    float body = Coverage(dB);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(line);
                    col.Mix(deep.Darken(0.15f), Coverage(dB + ol));
                    float faceB = height - 0.5f - dp;
                    float dF = RoundRect(x, y, 0.5f + ol, 0.5f + ol, width - 0.5f - ol, faceB, r - ol);
                    float cf = Coverage(dF);
                    if (cf > 0f)
                    {
                        float v = (y - ol) / Math.Max(1f, faceB - ol);
                        var f = new Color(face);
                        f.Mix(top, Clamp01((0.5f - v) * 2f));
                        f.Mix(deep, Clamp01((v - 0.62f) * 2.6f) * 0.6f);
                        // The long gloss band over the upper half.
                        float gl = RoundRect(x, y, ol + (h * 0.28f), ol + (h * 0.09f), width - ol - (h * 0.28f), ol + (h * 0.34f), h * 0.13f);
                        f.Mix(Rgba.White, 0.38f * Clamp01(-gl / (h * 0.05f)) * Clamp01(1f - (v * 1.6f)));
                        float dot = Length(x - (ol + (h * 0.32f)), y - (ol + (h * 0.22f))) - (h * 0.05f);
                        f.Mix(Rgba.White, 0.85f * Coverage(dot));
                        // A light lip just inside the outline.
                        f.Mix(top.Lighten(0.4f), 0.5f * Clamp01(1f - (-dF / 2.5f)) * Clamp01((0.5f - v) * 3f));
                        col.Mix(f.ToRgba(), cf);
                    }

                    Put(pixels, width, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>
        /// Sun rays with a glow, on a clear ground: <paramref name="count"/> rays of <paramref name="color"/> from the
        /// middle, fading out to the edges, and the soft glow of <paramref name="glow"/> in the middle.
        /// </summary>
        public static byte[] Lab2CardsRays(int width, int height, int count, Rgba color, Rgba glow, float rayAlpha = 0.6f, float turn = 0f)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float cx = width / 2f, cy = height / 2f, R = Math.Min(width, height) / 2f;
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float dx = (x - cx) / (width / 2f), dy = (y - cy) / (height / 2f);
                    float rr = Length(dx, dy);
                    if (rr >= 1f)
                    {
                        continue;
                    }

                    float ang = (float)Math.Atan2(dy, dx) + turn;
                    float s = (float)Math.Cos(count * ang);
                    float ray = Clamp01((s - 0.15f) * 2.2f) * rayAlpha * Smooth(Clamp01(1f - rr)) * Clamp01(rr * 4f);
                    float g = Smooth(Clamp01(1f - (rr / 0.62f)));
                    var col = new Color(color);
                    float a = ray;
                    float ga = g * (glow.A / 255f);
                    if (ga > 0f)
                    {
                        float outA = ga + (a * (1f - ga));
                        col.Mix(glow.WithAlpha(1f), ga / Math.Max(1e-4f, outA));
                        a = outA;
                    }

                    if (a > 0.003f)
                    {
                        Put(pixels, width, px, py, col, a);
                    }
                }
            });

            return pixels;
        }

        /// <summary>A sparkle: a four-pointed star of <paramref name="color"/> with a white core and a soft halo.</summary>
        public static byte[] Lab2CardsSparkle(int size, Rgba color)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f;
            Rows(size, size, py =>
            {
                for (int px = 0; px < size; px++)
                {
                    float x = (px + 0.5f - c) / c, y = (py + 0.5f - c) / c;
                    float ax = Math.Abs(x), ay = Math.Abs(y);
                    // A concave star: |x|^0.5 + |y|^0.5 < 1.
                    float star = (float)(Math.Sqrt(ax) + Math.Sqrt(ay));
                    float diag = (float)(Math.Sqrt(Math.Abs(x + y) * 0.7071f) + Math.Sqrt(Math.Abs(x - y) * 0.7071f));
                    float r = Length(x, y);
                    float a = Clamp01((1f - star) * 6f);
                    float small = Clamp01((0.62f - diag) * 6f) * 0.6f;
                    float halo = Clamp01(1f - (r / 0.55f)) * 0.45f;
                    float alpha = Math.Max(Math.Max(a, small), halo);
                    if (alpha <= 0.003f)
                    {
                        continue;
                    }

                    var col = new Color(color);
                    col.Mix(Rgba.White, Clamp01(1f - (r / 0.35f)) + (0.4f * a));
                    Put(pixels, size, px, py, col, alpha);
                }
            });

            return pixels;
        }

        /// <summary>A cut gem: an outlined octagon with its table, its facets lit from the upper left and a white glint.</summary>
        public static byte[] Lab2CardsGem(int size, Rgba face, Rgba light, Rgba deep, Rgba line)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f, R = size * 0.46f, ol = Math.Max(1.5f, size * 0.06f);
            Rows(size, size, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < size; px++)
                {
                    float x = px + 0.5f;
                    float dx = x - c, dy = y - c;
                    // An octagon: the max of two squares, one turned.
                    float sq = Math.Max(Math.Abs(dx), Math.Abs(dy));
                    float dg = (Math.Abs(dx) + Math.Abs(dy)) * 0.7071f;
                    float d = Math.Max(sq, dg * 1.04f) - R;
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(line);
                    float inner = Coverage(d + ol);
                    if (inner > 0f)
                    {
                        var f = new Color(face);
                        float table = Math.Max(Math.Max(Math.Abs(dx), Math.Abs(dy)), (Math.Abs(dx) + Math.Abs(dy)) * 0.7071f * 1.04f) - (R * 0.48f);
                        if (table < 0f)
                        {
                            f.Mix(light, 0.45f);
                            f.Mix(Rgba.White, 0.35f * Clamp01(-(dx + dy) / R));
                        }
                        else
                        {
                            float ang = (float)Math.Atan2(dy, dx);
                            int sector = (int)Math.Floor(((ang + Math.PI) / (Math.PI / 4.0)) + 0.5) % 8;
                            float[] shades = { 0.55f, 0.75f, 0.45f, 0.1f, -0.25f, -0.4f, -0.2f, 0.25f };
                            float s = shades[sector];
                            if (s > 0f)
                            {
                                f.Mix(light, s);
                            }
                            else
                            {
                                f.Mix(deep, -s * 1.4f);
                            }

                            f.Mix(line, 0.5f * Clamp01(1f - (Math.Abs(table) / 1.2f)));
                        }

                        float glint = Length(dx + (R * 0.38f), dy + (R * 0.38f)) - (R * 0.12f);
                        f.Mix(Rgba.White, Coverage(glint));
                        col.Mix(f.ToRgba(), inner);
                    }

                    Put(pixels, size, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>A puffy cloud: white bumps over a flat base, bluish underneath, a soft outline of <paramref name="line"/>.</summary>
        public static byte[] Lab2CardsCloud(int width, int height, Rgba shade, Rgba line)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float w = width, h = height, ol = Math.Max(1.5f, h * 0.05f);
            (float X, float Y, float R)[] bumps =
            {
                (0.2f, 0.64f, 0.28f), (0.4f, 0.45f, 0.38f), (0.62f, 0.42f, 0.36f), (0.8f, 0.62f, 0.28f), (0.5f, 0.66f, 0.3f),
            };
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float d = float.MaxValue;
                    foreach ((float bx, float by, float br) in bumps)
                    {
                        d = Math.Min(d, Length(x - (bx * w), y - (by * h)) - (br * h));
                    }

                    d = Math.Max(d, y - (h * 0.97f));
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(line);
                    float inner = Coverage(d + ol);
                    var f = new Color(Rgba.White);
                    f.Mix(shade, Clamp01(((y / h) - 0.5f) * 2f) * 0.9f);
                    col.Mix(f.ToRgba(), inner);
                    Put(pixels, width, px, py, col, body);
                }
            });

            return pixels;
        }

        /// <summary>A soft drop shadow: a rounded rectangle of <paramref name="color"/> blurred over <paramref name="blur"/> (share of the height).</summary>
        public static byte[] Lab2CardsShadow(int width, int height, float radiusShare, float blur, Rgba color)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float b = Math.Max(2f, height * blur);
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float d = RoundRect(x, y, b, b, width - b, height - b, radiusShare * width);
                    float a = Smooth(Clamp01(0.5f - (d / b))) * (color.A / 255f);
                    if (a > 0.003f)
                    {
                        Put(pixels, width, px, py, new Color(color), a);
                    }
                }
            });

            return pixels;
        }

        /// <summary>
        /// A bed of straw: a low mound of <paramref name="base"/> with golden strands lying across it, some sticking out over
        /// its top, a soft dark outline and the shade at its foot.
        /// </summary>
        public static byte[] Lab2CardsHay(int width, int height, int seed, Rgba base_, Rgba light, Rgba dark, Rgba line)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float w = width, h = height;
            float cell = Math.Max(6f, h * 0.15f), thick = Math.Max(1.2f, h * 0.02f);
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float xs = (x / w * 2f) - 1f;
                    float topY = (h * 0.34f) + (h * 0.42f * xs * xs) + (h * 0.05f * (float)Math.Sin(x / w * 23f + seed));
                    float d = topY - y;
                    float mound = Coverage(d);
                    var col = new Color(base_);
                    col.Mix(light, 0.5f * Clamp01(1f - ((y - topY) / (h * 0.35f))));
                    col.Mix(dark, 0.6f * Clamp01((y - (h * 0.6f)) / (h * 0.4f)));
                    float alpha = mound;
                    // The strands.
                    int cx = (int)Math.Floor(x / cell), cy = (int)Math.Floor(y / cell);
                    float best = 0f;
                    Rgba bestC = light;
                    for (int oy = -1; oy <= 1; oy++)
                    {
                        for (int ox = -1; ox <= 1; ox++)
                        {
                            for (int k = 0; k < 3; k++)
                            {
                                int ix = cx + ox, iy = cy + oy;
                                float sx = (ix + Hash(ix * 3 + k, iy, seed + 1)) * cell, sy = (iy + Hash(ix * 3 + k, iy, seed + 2)) * cell;
                                float sxs = (sx / w * 2f) - 1f;
                                float sTop = (h * 0.34f) + (h * 0.42f * sxs * sxs);
                                if (sy < sTop - (cell * 0.25f))
                                {
                                    continue;
                                }

                                float ang = (Hash(ix * 3 + k, iy, seed + 3) - 0.5f) * 1.3f;
                                float half = cell * (0.55f + (0.5f * Hash(ix * 3 + k, iy, seed + 4)));
                                float ax = (float)Math.Cos(ang) * half, ay = (float)Math.Sin(ang) * half;
                                float sd = Segment(x, y, sx - ax, sy - ay, sx + ax, sy + ay) - thick;
                                float c = Coverage(sd);
                                if (c > best)
                                {
                                    best = c;
                                    float pick = Hash(ix * 3 + k, iy, seed + 5);
                                    bestC = pick < 0.45f ? light : pick < 0.8f ? base_.Mix(light, 0.4f) : dark;
                                }
                            }
                        }
                    }

                    if (best > 0f)
                    {
                        var sc = new Color(bestC);
                        sc.Mix(dark, 0.35f * Clamp01((y - (h * 0.5f)) / (h * 0.5f)));
                        var lc = new Color(line);
                        lc.Mix(sc.ToRgba(), 0.75f);
                        if (alpha <= 0f)
                        {
                            col = lc;
                        }
                        else
                        {
                            col.Mix(lc.ToRgba(), best);
                        }

                        alpha = Math.Max(alpha, best);
                    }

                    col.Mix(line, 0.6f * Clamp01(1f - (Math.Abs(d) / 1.6f)) * mound);
                    if (alpha > 0.003f)
                    {
                        Put(pixels, width, px, py, col, alpha);
                    }
                }
            });

            return pixels;
        }

        /// <summary>
        /// A cartoon cumulus: <paramref name="bumps"/> round bumps over a flat base, white on top, <paramref name="under"/>
        /// underneath, each bump lit on its upper left with a bright rim, creases where the bumps meet, a soft outline.
        /// </summary>
        public static byte[] Lab2CardsCumulus(int width, int height, int bumps, int seed, Rgba under, Rgba line, bool flatBase = true)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float w = width, h = height, ol = Math.Max(2f, h * 0.035f);
            var bx = new float[bumps];
            var by = new float[bumps];
            var br = new float[bumps];
            for (int i = 0; i < bumps; i++)
            {
                float t = (i + 0.5f) / bumps;
                float mid = 1f - Math.Abs((t * 2f) - 1f);
                br[i] = h * (0.22f + (0.2f * mid) + (0.08f * Hash(i, seed, 7)));
                bx[i] = Math.Max(br[i], Math.Min(w - br[i], w * (t + ((Hash(i, seed, 3) - 0.5f) * 0.4f / bumps))));
                by[i] = (h * 0.7f) - (br[i] * 0.55f) - (h * 0.06f * Hash(i, seed, 5));
            }

            float baseTop = h * 0.55f, baseBottom = h - ol - 0.5f;
            Rows(width, height, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float d1 = float.MaxValue, d2 = float.MaxValue;
                    int near = -1;
                    for (int i = 0; i < bumps; i++)
                    {
                        float d = Length(x - bx[i], y - by[i]) - br[i];
                        if (d < d1)
                        {
                            d2 = d1;
                            d1 = d;
                            near = i;
                        }
                        else if (d < d2)
                        {
                            d2 = d;
                        }
                    }

                    float baseD = flatBase ? RoundRect(x, y, 0.5f + ol, baseTop, w - 0.5f - ol, baseBottom, (baseBottom - baseTop) * 0.5f) : float.MaxValue;
                    float body = Math.Min(d1, baseD);
                    float cover = Coverage(body - ol);
                    if (cover <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(line);
                    float inner = Coverage(body);
                    if (inner > 0f)
                    {
                        var f = new Color(Rgba.White);
                        float v = Clamp01((y - (h * 0.35f)) / (h * 0.6f));
                        f.Mix(under, Smooth(v) * 0.95f);
                        if (near >= 0 && d1 < 0f && d1 <= baseD + 4f)
                        {
                            float lx = (x - bx[near] + (br[near] * 0.3f)) / br[near], ly = (y - by[near] + (br[near] * 0.45f)) / br[near];
                            f.Mix(Rgba.White, 0.85f * Smooth(Clamp01(1f - Length(lx, ly) * 1.2f)));
                            // The bump's lower right in the shade of the next one.
                            float nxv = (x - bx[near]) / br[near], nyv = (y - by[near]) / br[near];
                            f.Mix(under, 0.35f * Clamp01((nxv + nyv) * 0.8f) * Clamp01(1f + (d1 / (br[near] * 0.5f))));
                            // A bright rim along the bump's upper edge.
                            f.Mix(Rgba.White, 0.9f * Clamp01(1f - (Math.Abs(d1 + 3f) / 2f)) * Clamp01(-nyv + 0.2f));
                            // A crease where two bumps meet.
                            if (d2 < 0f)
                            {
                                f.Mix(under.Mix(line, 0.3f), 0.55f * Clamp01(1f - (Math.Abs(d1 - d2) / 3f)));
                            }
                        }

                        col.Mix(f.ToRgba(), inner);
                    }

                    Put(pixels, width, px, py, col, cover);
                }
            });

            return pixels;
        }

        /// <summary>A gem set in a round polished metal bezel with four prongs: metal light at the upper left, dark at the lower right, outlined.</summary>
        public static byte[] Lab2CardsGemSet(int size, Rgba face, Rgba light, Rgba deep, Rgba line, Rgba metalTop, Rgba metalMid, Rgba metalLow)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f, R = size * 0.47f, ol = Math.Max(1.5f, size * 0.045f);
            Rows(size, size, py =>
            {
                float y = py + 0.5f;
                for (int px = 0; px < size; px++)
                {
                    float x = px + 0.5f;
                    float dx = x - c, dy = y - c;
                    float rr = Length(dx, dy);
                    // Four prongs on the diagonals reach out over the bezel's edge.
                    float ang = (float)Math.Atan2(dy, dx);
                    float prong = (float)Math.Pow(Math.Max(0.0, Math.Cos(2f * (ang - 0.7854f))), 18.0);
                    float d = rr - (R * (0.9f + (0.1f * prong)));
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(line);
                    float inner = Coverage(d + ol);
                    if (inner > 0f)
                    {
                        var m = new Color(metalMid);
                        float diag = (dx + dy) / (R * 2f);
                        m.Mix(metalTop, Clamp01(-diag * 2f));
                        m.Mix(metalLow, Clamp01(diag * 2f));
                        float ringT = (rr / R);
                        m.Mix(Rgba.White, 0.7f * Clamp01(1f - (Math.Abs(ringT - 0.8f) / 0.05f)) * Clamp01(-diag + 0.3f));
                        col.Mix(m.ToRgba(), inner);
                    }

                    Put(pixels, size, px, py, col, body);
                }
            });

            int gs = (int)(size * 0.66f);
            byte[] gem = Lab2CardsGem(gs, face, light, deep, line);
            int off = (size - gs) / 2;
            for (int gy = 0; gy < gs; gy++)
            {
                for (int gx = 0; gx < gs; gx++)
                {
                    int si = ((gy * gs) + gx) * 4, di = (((gy + off) * size) + gx + off) * 4;
                    float a = gem[si + 3] / 255f;
                    if (a <= 0f)
                    {
                        continue;
                    }

                    float da = pixels[di + 3] / 255f;
                    float oa = a + (da * (1f - a));
                    for (int ch = 0; ch < 3; ch++)
                    {
                        pixels[di + ch] = (byte)Math.Round(((gem[si + ch] * a) + (pixels[di + ch] * da * (1f - a))) / Math.Max(1e-4f, oa));
                    }

                    pixels[di + 3] = (byte)Math.Round(oa * 255f);
                }
            }

            return pixels;
        }
    }
}
