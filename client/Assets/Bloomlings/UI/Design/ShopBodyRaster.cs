using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>Colored card rims, inset reward panels and price capsules, shared by Unity and the playtest.</summary>
    public static class ShopBodyRaster
    {
        /// <summary>
        /// Whether the recipes take their shortcuts (on by default; the playtest's lag of 2026-12-19, the Shop's cards were its
        /// slowest pictures): <see cref="Framed"/>, <see cref="Plaque"/> and <see cref="RaisedWell"/> take a box's deep inside
        /// from its row (past the rim, the bevel and the cover's edge every mix of the recipe weighs nothing, so a sample there is
        /// the row's face colour alone: made once a sample row instead of at every sample, most of a card's pixels), and
        /// <see cref="Ribbon"/> skips the samples too far from its band and from its shadow to add anything. Byte for byte what
        /// the whole recipe gives; off, every sample takes the whole recipe (the tests compare the two).
        /// </summary>
        public static bool FastPaths { get; set; } = true;

        /// <summary>A margin past the last mix's edge, so a sample taken from its row is clear of every mix's rounding.</summary>
        private const float DeepMargin = 0.01f;

        public static byte[] Framed(int width, int height, float radiusShare, ColorSet border, ColorSet face, float strokeShare, bool cushion = false, float bulge = 0, float paddingShare = 0.016f, float paddingMin = 2)
        {
            float size = Math.Min(width, height), radius = size * radiusShare, stroke = Math.Max(2, size * strokeShare);
            float padding = Math.Max(paddingMin, size * paddingShare), bevel = Math.Max(3, size * (cushion ? 0.16f : 0.05f));
            radius = Math.Min(radius, size * 0.5f - padding);
            byte[] pixels = new byte[width * height * 4];
            // The deep inside: past the rim's mix, the bevel's and the cover's edge (see FastPaths, read once a picture).
            bool fast = FastPaths;
            float deep = Math.Max(stroke + bevel, Math.Max(stroke + 0.8f, 0.75f)) + DeepMargin;
            Rgba deep0 = default, deep1 = default;
            for (int y = 0; y < height; y++) for (int x = 0; x < width; x++)
            {
                if (x == 0 && fast)
                {
                    deep0 = FramedInterior(face, y + 0.25f, height, cushion, bulge);
                    deep1 = FramedInterior(face, y + 0.75f, height, cushion, bulge);
                }

                int i = (y * width + x) * 4;
                float red = 0, green = 0, blue = 0, alpha = 0;
                // Supersample both the silhouette and the curved rim; no hard concentric color steps.
                for (int sy = 0; sy < 2; sy++) for (int sx = 0; sx < 2; sx++)
                {
                    float px = x + 0.25f + sx * 0.5f, py = y + 0.25f + sy * 0.5f;
                    float dx = px - width * 0.5f, dy = py - height * 0.5f;
                    float qx = Math.Abs(dx) - (width * 0.5f - padding - radius), qy = Math.Abs(dy) - (height * 0.5f - padding - radius);
                    float ox = Math.Max(0, qx), oy = Math.Max(0, qy), outside = (float)Math.Sqrt(ox * ox + oy * oy);
                    float distance = outside + Math.Min(Math.Max(qx, qy), 0) - radius;
                    if (fast && -distance >= deep)
                    {
                        Rgba row = sy == 0 ? deep0 : deep1;
                        red += row.R; green += row.G; blue += row.B; alpha += 1f;
                        continue;
                    }

                    float nx = outside > 0.001f ? Math.Sign(dx) * ox / outside : qx > qy ? Math.Sign(dx) : 0;
                    float ny = outside > 0.001f ? Math.Sign(dy) * oy / outside : qy >= qx ? Math.Sign(dy) : 0;
                    float across = Clamp(-distance / stroke);
                    float radial = (float)Math.Cos(Math.PI * across), normalZ = (float)Math.Sin(Math.PI * across);
                    float light = Clamp(-nx * radial * 0.36f - ny * radial * 0.54f + normalZ * 0.76f);
                    Rgba rim = border.Lip.Mix(border.Face, 0.3f + light * 0.7f).Mix(border.Top, (float)Math.Pow(light, 6) * 0.85f);
                    Rgba interior = face.Top.Mix(face.Face, 0.2f + py / height * 0.42f);
                    float edge = 1 - Smooth(0, bevel, -distance - stroke);
                    interior = interior.Mix(face.Lip, edge * (0.13f + 0.07f * (nx + ny + 2) * 0.25f));
                    if (cushion)
                    {
                        float shine = (float)Math.Exp(-Math.Pow((py - height * 0.26f) / (height * 0.18f), 2));
                        interior = interior.Mix(face.Lip, Smooth(0.5f, 0.96f, py / height) * bulge);
                        interior = interior.Mix(face.Top, shine * (0.35f + bulge));
                    }
                    Rgba color = interior.Mix(rim, 1 - Smooth(stroke - 0.8f, stroke + 0.8f, -distance));
                    float cover = 1 - Smooth(-0.75f, 0.75f, distance);
                    float shadow = 0.12f * (float)Math.Exp(-Math.Max(0, distance) * Math.Max(0, distance) / (padding * padding));
                    float a = cover + shadow * (1 - cover);
                    color = color.Mix(ShopBodyDesign.Ink, (1 - cover) * shadow / Math.Max(a, 0.001f));
                    red += color.R * a; green += color.G * a; blue += color.B * a; alpha += a;
                }
                if (alpha > 0.001f) { pixels[i] = (byte)(red / alpha); pixels[i + 1] = (byte)(green / alpha); pixels[i + 2] = (byte)(blue / alpha); }
                pixels[i + 3] = (byte)(255 * alpha * 0.25f);
            }
            return pixels;
        }

        /// <summary><see cref="Framed"/>'s face at a sample row in its deep inside (its edge mix weighs nothing there).</summary>
        private static Rgba FramedInterior(ColorSet face, float py, int height, bool cushion, float bulge)
        {
            Rgba interior = face.Top.Mix(face.Face, 0.2f + py / height * 0.42f);
            if (cushion)
            {
                float shine = (float)Math.Exp(-Math.Pow((py - height * 0.26f) / (height * 0.18f), 2));
                interior = interior.Mix(face.Lip, Smooth(0.5f, 0.96f, py / height) * bulge);
                interior = interior.Mix(face.Top, shine * (0.35f + bulge));
            }

            return interior;
        }
        /// <summary>
        /// A card of the owner's mockup of 2026-12-18 (the Shop's bundles and coin packs, the profile's cards): a rounded box of
        /// <paramref name="radius"/> pixels, a thin outer edge, a rim of <paramref name="rim"/> pixels lit at the top and deeper at
        /// the bottom, a hairline inside the rim and the face from its top colour to its bottom one, a soft shadow under it. Straight
        /// alpha.
        /// </summary>
        public static byte[] Plaque(int width, int height, float radius, float rim, ShopBodyDesign.PlaqueColors c)
        {
            byte[] pixels = new byte[width * height * 4];
            float pad = Math.Max(1.5f, Math.Min(width, height) * 0.006f);
            radius = Math.Min(radius, Math.Min(width, height) * 0.5f - pad);
            float edge = Math.Max(1.2f, rim * 0.16f), hair = Math.Max(1f, rim * 0.22f);
            rim = Math.Max(rim, edge + 1.5f);
            // The deep inside: past the hairline's mix, the rim's, the edge's and the cover's (see FastPaths, read once a picture).
            bool fast = FastPaths;
            float deep = Math.Max(Math.Max(rim + (hair * 0.5f) + (0.9f * ((hair * 0.5f) + 0.5f)), rim + 0.7f), Math.Max(edge + 0.7f, 0.5f)) + DeepMargin;
            Rgba deep0 = default, deep1 = default;
            for (int y = 0; y < height; y++) for (int x = 0; x < width; x++)
            {
                if (x == 0 && fast)
                {
                    deep0 = c.FaceTop.Mix(c.FaceBottom, Smooth(0.05f, 0.95f, (y + 0.25f - pad) / Math.Max(1f, height - pad * 2f)));
                    deep1 = c.FaceTop.Mix(c.FaceBottom, Smooth(0.05f, 0.95f, (y + 0.75f - pad) / Math.Max(1f, height - pad * 2f)));
                }

                float red = 0, green = 0, blue = 0, alpha = 0;
                for (int sy = 0; sy < 2; sy++) for (int sx = 0; sx < 2; sx++)
                {
                    float px = x + 0.25f + sx * 0.5f, py = y + 0.25f + sy * 0.5f;
                    (float d, float ny) = Rounded(px, py, pad, pad, width - pad, height - pad, radius);
                    float inside = -d;
                    if (fast && inside >= deep)
                    {
                        Rgba row = sy == 0 ? deep0 : deep1;
                        red += row.R; green += row.G; blue += row.B; alpha += 1f;
                        continue;
                    }

                    Rgba color;
                    float a;
                    if (inside > 0)
                    {
                        float v = (py - pad) / Math.Max(1f, height - pad * 2f);
                        Rgba face = c.FaceTop.Mix(c.FaceBottom, Smooth(0.05f, 0.95f, v));
                        Rgba ring = ny < 0 ? c.Rim.Mix(c.RimTop, Smooth(0.2f, 0.9f, -ny)) : c.Rim.Mix(c.RimBottom, Smooth(0.1f, 0.9f, ny));
                        ring = ring.Mix(c.RimTop, 0.35f * (1 - Smooth(0f, rim * 0.6f, inside - edge)) * Math.Max(0, -ny));
                        color = face.Mix(c.Hairline, 1 - Smooth(0.4f, 0.9f, Math.Abs(inside - rim - hair * 0.5f) / (hair * 0.5f + 0.5f)));
                        color = color.Mix(ring, 1 - Smooth(rim - 0.7f, rim + 0.7f, inside));
                        color = color.Mix(c.Edge, 1 - Smooth(edge - 0.7f, edge + 0.7f, inside));
                        a = Clamp(inside + 0.5f);
                        if (a < 1f) { color = color.Mix(c.Edge, 1 - a); a = Math.Max(a, ShadowAt(d, pad)); }
                    }
                    else { color = c.Edge.Darken(0.4f); a = ShadowAt(d - pad * 0.4f, pad); }
                    red += color.R * a; green += color.G * a; blue += color.B * a; alpha += a;
                }
                Store(pixels, (y * width + x) * 4, red, green, blue, alpha);
            }
            return pixels;
        }

        /// <summary>
        /// A band along a card's foot, or a raised strip (the mockup's bundles' bands): a rounded box of <paramref name="radius"/>
        /// pixels, a light line along its top, the face from its top colour to its bottom one and a darker bottom edge. Straight alpha.
        /// </summary>
        public static byte[] Band(int width, int height, float radius, ShopBodyDesign.StripColors c)
        {
            byte[] pixels = new byte[width * height * 4];
            radius = Math.Min(radius, Math.Min(width, height) * 0.5f);
            float line = Math.Max(1.5f, height * 0.035f), lower = Math.Max(1.5f, height * 0.06f);
            for (int y = 0; y < height; y++) for (int x = 0; x < width; x++)
            {
                float red = 0, green = 0, blue = 0, alpha = 0;
                for (int sy = 0; sy < 2; sy++) for (int sx = 0; sx < 2; sx++)
                {
                    float px = x + 0.25f + sx * 0.5f, py = y + 0.25f + sy * 0.5f;
                    (float d, float ny) = Rounded(px, py, 0, 0, width, height, radius);
                    float a = Clamp(0.5f - d);
                    if (a <= 0) continue;
                    float v = py / height;
                    Rgba color = c.Top.Mix(c.Bottom, Smooth(0.1f, 0.95f, v));
                    if (ny < 0) color = color.Mix(c.TopLine, (1 - Smooth(line * 0.6f, line * 1.4f, -d)) * Smooth(0.2f, 0.7f, -ny));
                    if (ny > 0) color = color.Mix(c.BottomLine, (1 - Smooth(lower * 0.6f, lower * 1.4f, -d)) * Smooth(0.2f, 0.7f, ny));
                    red += color.R * a; green += color.G * a; blue += color.B * a; alpha += a;
                }
                Store(pixels, (y * width + x) * 4, red, green, blue, alpha);
            }
            return pixels;
        }

        /// <summary>
        /// A raised cream well (the boosters' panel on the mockup's bundles): a rounded box whose corners are
        /// <paramref name="radiusShare"/> of its width, set <see cref="ShopBodyDesign.WellShadow"/> of the picture's width in from
        /// its sides (<see cref="ShopBodyDesign.WellPicture"/>), with a white line along its top, the face from its top colour to
        /// its bottom one, a thin warm edge all round, and a soft warm shadow round its whole edge, lighter over its top and fuller
        /// under its foot (the owner's word of 2026-12-18: "the small boxes have a shadow on the mockup, all round"). Straight
        /// alpha.
        /// </summary>
        public static byte[] RaisedWell(int width, int height, float radiusShare, ShopBodyDesign.StripColors c)
        {
            byte[] pixels = new byte[width * height * 4];
            float spread = Math.Max(2f, width * ShopBodyDesign.WellShadow / (1f + 2f * ShopBodyDesign.WellShadow));
            float left = spread, top = spread * ShopBodyDesign.WellShadowTop, right = width - spread, bottom = height - spread * ShopBodyDesign.WellShadowBottom;
            float shapeH = bottom - top, radius = Math.Min((right - left) * radiusShare, Math.Min(right - left, shapeH) * 0.5f);
            float line = Math.Max(1.5f, shapeH * 0.012f), edge = Math.Max(1f, shapeH * 0.007f), drop = spread * 0.28f;
            // The deep inside: past the top line's mix, the lower shade's, the edge's and the cover's (see FastPaths); the shadow
            // under it is covered there.
            bool fast = FastPaths;
            float deep = Math.Max(Math.Max(line * 1.6f, drop * 1.6f), Math.Max(edge * 1.8f, 0.5f)) + DeepMargin;
            Rgba deep0 = default, deep1 = default;
            for (int y = 0; y < height; y++) for (int x = 0; x < width; x++)
            {
                if (x == 0 && fast)
                {
                    deep0 = c.Top.Mix(c.Bottom, Smooth(0.15f, 1f, (y + 0.25f - top) / shapeH));
                    deep1 = c.Top.Mix(c.Bottom, Smooth(0.15f, 1f, (y + 0.75f - top) / shapeH));
                }

                float red = 0, green = 0, blue = 0, alpha = 0;
                for (int sy = 0; sy < 2; sy++) for (int sx = 0; sx < 2; sx++)
                {
                    float px = x + 0.25f + sx * 0.5f, py = y + 0.25f + sy * 0.5f;
                    (float d, float ny) = Rounded(px, py, left, top, right, bottom, radius);
                    if (fast && -d >= deep)
                    {
                        Rgba row = sy == 0 ? deep0 : deep1;
                        red += row.R; green += row.G; blue += row.B; alpha += 1f;
                        continue;
                    }

                    float cover = Clamp(0.5f - d);
                    Rgba color = c.Top.Mix(c.Bottom, Smooth(0.15f, 1f, (py - top) / shapeH));
                    if (ny < 0) color = color.Mix(c.TopLine, (1 - Smooth(line * 0.5f, line * 1.6f, -d)) * Smooth(0.3f, 0.8f, -ny));
                    color = color.Mix(c.BottomLine, 0.25f * (1 - Smooth(0f, drop * 1.6f, -d)) * Math.Max(0, ny));
                    color = color.Mix(c.BottomLine, (0.3f + 0.4f * Math.Max(0, ny)) * (1 - Smooth(edge * 0.5f, edge * 1.8f, -d)));
                    // The shadow: the well's own shape a little lower, its edge fading out over the spread.
                    (float sd, _) = Rounded(px, py, left, top + drop, right, bottom + drop, radius);
                    float fall = 1 - Smooth(-spread * 0.2f, spread, sd);
                    float shade = 0.8f * fall * (float)Math.Sqrt(fall);
                    float a = cover + shade * (1 - cover);
                    if (a <= 0) continue;
                    color = c.BottomLine.Darken(0.06f).Mix(color, cover / a);
                    red += color.R * a; green += color.G * a; blue += color.B * a; alpha += a;
                }
                Store(pixels, (y * width + x) * 4, red, green, blue, alpha);
            }
            return pixels;
        }

        /// <summary>
        /// The ribbon arched round a featured card's top-left corner (the mockup's POPULAR and BEST VALUE): a band of
        /// <see cref="ShopBodyDesign.CornerThickness"/> along the curve <see cref="ShopBodyDesign.CornerAt"/>, its left end cut flush
        /// with the box's left edge (the card's), its right end square, a light line along its upper side and its lower side
        /// deeper, no outline, a soft shadow under it. Straight alpha.
        /// </summary>
        public static byte[] Ribbon(int width, int height, ShopBodyDesign.StripColors c)
        {
            byte[] pixels = new byte[width * height * 4];
            const int steps = 96;
            float half = width / ShopBodyDesign.CornerWidth * ShopBodyDesign.CornerThickness * 0.5f;
            // The curve, led in by a straight piece from beyond the box's left edge so the left end is cut flush by that edge.
            var points = new (float X, float Y)[steps + 2];
            for (int i = 0; i <= steps; i++)
            {
                (float fx, float fy) = ShopBodyDesign.CornerAt(i / (float)steps);
                points[i + 1] = (fx * width, fy * height);
            }

            (float sx0, float sy0) = (points[2].X - points[1].X, points[2].Y - points[1].Y);
            float sl = (float)Math.Sqrt(sx0 * sx0 + sy0 * sy0);
            points[0] = (points[1].X - sx0 / sl * half * 3f, points[1].Y - sy0 / sl * half * 3f);
            (float ex, float ey) = (points[steps].X - points[steps - 1].X, points[steps].Y - points[steps - 1].Y);
            float el = (float)Math.Sqrt(ex * ex + ey * ey);
            ex /= el; ey /= el;
            float line = Math.Max(1.5f, half * 0.14f);
            // How far each 8 px cell of the picture (and the rows above it the shadow looks up to) is from the band at least: a
            // sample farther than the band's half from it and its shadow's half from it adds nothing (see FastPaths).
            float lift = half * 0.22f;
            const int cell = 8;
            int gw = (width + cell - 1) / cell, top = -(int)Math.Ceiling(lift / cell) - 1, gh = ((height + cell - 1) / cell) - top;
            float[]? near = null;
            if (FastPaths)
            {
                near = new float[gw * gh];
                for (int gy = 0; gy < gh; gy++) for (int gx = 0; gx < gw; gx++)
                {
                    float centre = Math.Abs(Across(points, (gx * cell) + (cell * 0.5f), ((gy + top) * cell) + (cell * 0.5f), ex, ey).Across);
                    near[(gy * gw) + gx] = centre - (cell * 0.7072f) - 0.5f;
                }
            }

            float Near(float px, float py)
            {
                int gx = (int)Math.Floor(px / cell), gy = (int)Math.Floor(py / cell) - top;
                return gx < 0 || gx >= gw || gy < 0 || gy >= gh ? 0f : near![(gy * gw) + gx];
            }

            for (int y = 0; y < height; y++) for (int x = 0; x < width; x++)
            {
                float red = 0, green = 0, blue = 0, alpha = 0;
                for (int sy = 0; sy < 2; sy++) for (int sx = 0; sx < 2; sx++)
                {
                    float px = x + 0.25f + sx * 0.5f, py = y + 0.25f + sy * 0.5f;
                    if (near != null && Near(px, py) >= half + 0.5f && Near(px, py - lift) >= half)
                    {
                        continue;
                    }

                    (float across, float beyond) = Across(points, px, py, ex, ey);
                    (float shadowAcross, float shadowBeyond) = Across(points, px, py - lift, ex, ey);
                    float a = Clamp(half - Math.Abs(across) + 0.5f) * Clamp(0.5f - beyond) * Clamp(px + 0.5f);
                    Rgba color;
                    if (a > 0)
                    {
                        float t = Clamp((across / half + 1f) * 0.5f);
                        color = c.Top.Mix(c.Bottom, Smooth(0.35f, 1f, t)).Mix(c.BottomLine, Smooth(0.82f, 1f, t) * 0.8f);
                        color = color.Mix(c.TopLine, 1 - Smooth(line * 0.6f, line * 1.4f, across + half));
                    }
                    else
                    {
                        color = ShopBodyDesign.Ink;
                        a = 0.22f * Clamp((half - Math.Abs(shadowAcross)) / (half * 0.3f)) * Clamp(0.5f - shadowBeyond);
                    }

                    red += color.R * a; green += color.G * a; blue += color.B * a; alpha += a;
                }
                Store(pixels, (y * width + x) * 4, red, green, blue, alpha);
            }
            return pixels;
        }

        /// <summary>A rod with round ends filling the box (the lines either side of the coin packs' title): its highlight along the
        /// top, its colour and its lower edge. Straight alpha.</summary>
        public static byte[] Rod(int width, int height, ShopBodyDesign.StripColors c)
        {
            byte[] pixels = new byte[width * height * 4];
            float r = height * 0.5f;
            for (int y = 0; y < height; y++) for (int x = 0; x < width; x++)
            {
                float red = 0, green = 0, blue = 0, alpha = 0;
                for (int sy = 0; sy < 2; sy++) for (int sx = 0; sx < 2; sx++)
                {
                    float px = x + 0.25f + sx * 0.5f, py = y + 0.25f + sy * 0.5f;
                    float qx = Math.Max(0, Math.Abs(px - width * 0.5f) - (width * 0.5f - r));
                    float d = (float)Math.Sqrt(qx * qx + (py - r) * (py - r)) - r;
                    float a = Clamp(0.5f - d);
                    if (a <= 0) continue;
                    float v = py / height;
                    Rgba color = c.Top.Mix(c.TopLine, 1 - Smooth(0.15f, 0.45f, v)).Mix(c.BottomLine, Smooth(0.6f, 1f, v));
                    red += color.R * a; green += color.G * a; blue += color.B * a; alpha += a;
                }
                Store(pixels, (y * width + x) * 4, red, green, blue, alpha);
            }
            return pixels;
        }

        /// <summary>
        /// A raised slab of the profile's mockup (2026-12-18): a rounded box of <paramref name="radius"/> pixels whose face, from
        /// its top colour to its bottom one, has a light line of <paramref name="top"/> pixels along its top and thin sides of
        /// <paramref name="side"/>, standing on a lip of <paramref name="lip"/> pixels (its lower edge deeper), and a soft shadow
        /// <paramref name="drop"/> pixels under it. The slab fills the box but the drop at its foot. Straight alpha.
        /// </summary>
        public static byte[] Slab(int width, int height, float radius, float top, float side, float lip, float drop, ShopBodyDesign.SlabColors c)
        {
            byte[] pixels = new byte[width * height * 4];
            float body = height - drop;
            radius = Math.Min(radius, Math.Min(width, body - lip) * 0.5f);
            top = Math.Max(1.2f, top); side = Math.Max(1f, side); lip = Math.Max(1.5f, lip);
            for (int y = 0; y < height; y++) for (int x = 0; x < width; x++)
            {
                float red = 0, green = 0, blue = 0, alpha = 0;
                for (int sy = 0; sy < 2; sy++) for (int sx = 0; sx < 2; sx++)
                {
                    float px = x + 0.25f + sx * 0.5f, py = y + 0.25f + sy * 0.5f;
                    (float face, float ny) = Rounded(px, py, 0, 0, width, body - lip, radius);
                    (float under, _) = Rounded(px, py, 0, lip, width, body, radius);
                    Rgba color;
                    float a;
                    if (face < 0.5f)
                    {
                        float v = py / Math.Max(1f, body - lip);
                        color = c.FaceTop.Mix(c.FaceBottom, Smooth(0.05f, 0.95f, v));
                        float edge = -face;
                        color = color.Mix(c.Side, (1 - Smooth(side * 0.6f, side * 1.4f, edge)) * (1 - Math.Abs(ny)));
                        if (ny < 0) color = color.Mix(c.TopLine, (1 - Smooth(top * 0.6f, top * 1.3f, edge)) * Smooth(0.1f, 0.7f, -ny));
                        a = Clamp(0.5f - face);
                        if (a < 1f)
                        {
                            float la = Clamp(0.5f - under);
                            Rgba below = c.Lip;
                            color = below.Mix(color, a / Math.Max(0.001f, a + la * (1 - a)));
                            a = a + la * (1 - a);
                        }
                    }
                    else if (under < 0.5f)
                    {
                        float v = Clamp((py - (body - lip - radius * 0.3f)) / Math.Max(1f, lip + radius * 0.3f));
                        color = c.Lip.Mix(c.LipEdge, Smooth(0.45f, 1f, v) * 0.85f);
                        color = color.Mix(c.LipEdge, 1 - Smooth(0.6f, 1.6f, -under));
                        a = Clamp(0.5f - under);
                    }
                    else { color = c.Shadow; a = 0f; }

                    if (a < 1f)
                    {
                        // The shadow on the page, under the lip.
                        (float shade, _) = Rounded(px, py, drop * 0.3f, lip + drop * 0.5f, width - drop * 0.3f, height - 0.5f, radius);
                        float sa = 0.42f * Clamp((-shade + drop * 0.25f) / (drop * 0.75f));
                        if (sa > 0)
                        {
                            color = a > 0 ? color.Mix(c.Shadow, sa * (1 - a) / Math.Max(0.001f, a + sa * (1 - a))) : c.Shadow;
                            a = a + sa * (1 - a);
                        }
                    }

                    red += color.R * a; green += color.G * a; blue += color.B * a; alpha += a;
                }
                Store(pixels, (y * width + x) * 4, red, green, blue, alpha);
            }
            return pixels;
        }

        /// <summary>
        /// A rounded ring of <paramref name="thickness"/> pixels filling the box (the green rim round the badge worn): its colour
        /// from top to bottom, a highlight along its upper part's middle and darker edges either side. Straight alpha.
        /// </summary>
        public static byte[] Ring(int width, int height, float radius, float thickness, ShopBodyDesign.StripColors c)
        {
            byte[] pixels = new byte[width * height * 4];
            radius = Math.Min(radius, Math.Min(width, height) * 0.5f);
            float edge = Math.Max(1f, thickness * 0.16f);
            for (int y = 0; y < height; y++) for (int x = 0; x < width; x++)
            {
                float red = 0, green = 0, blue = 0, alpha = 0;
                for (int sy = 0; sy < 2; sy++) for (int sx = 0; sx < 2; sx++)
                {
                    float px = x + 0.25f + sx * 0.5f, py = y + 0.25f + sy * 0.5f;
                    (float d, float ny) = Rounded(px, py, 0, 0, width, height, radius);
                    float inside = -d;
                    float a = Clamp(inside + 0.5f) * Clamp(thickness - inside + 0.5f);
                    if (a <= 0) continue;
                    float t = inside / thickness;
                    Rgba color = c.Top.Mix(c.Bottom, Smooth(0.15f, 1f, py / height));
                    color = color.Mix(c.TopLine, (float)Math.Exp(-Math.Pow((t - 0.42f) / 0.2f, 2)) * (0.3f + 0.6f * Math.Max(0, -ny)));
                    color = color.Mix(c.BottomLine, 1 - Smooth(edge * 0.5f, edge * 1.5f, Math.Min(inside, thickness - inside)));
                    red += color.R * a; green += color.G * a; blue += color.B * a; alpha += a;
                }
                Store(pixels, (y * width + x) * 4, red, green, blue, alpha);
            }
            return pixels;
        }

        /// <summary>
        /// A sunk well of the profile's mockup (Edit profile's grid): a rounded box of <paramref name="radius"/> pixels in a
        /// border of <paramref name="border"/> pixels, its face shaded at the top and lighter <paramref name="shade"/> pixels
        /// down. Straight alpha.
        /// </summary>
        public static byte[] SunkWell(int width, int height, float radius, float border, float shade, ShopBodyDesign.StripColors c)
        {
            byte[] pixels = new byte[width * height * 4];
            radius = Math.Min(radius, Math.Min(width, height) * 0.5f);
            border = Math.Max(1.2f, border);
            for (int y = 0; y < height; y++) for (int x = 0; x < width; x++)
            {
                float red = 0, green = 0, blue = 0, alpha = 0;
                for (int sy = 0; sy < 2; sy++) for (int sx = 0; sx < 2; sx++)
                {
                    float px = x + 0.25f + sx * 0.5f, py = y + 0.25f + sy * 0.5f;
                    (float d, _) = Rounded(px, py, 0, 0, width, height, radius);
                    float a = Clamp(0.5f - d);
                    if (a <= 0) continue;
                    Rgba color = c.Top.Mix(c.Bottom, Smooth(0f, 1f, py / Math.Max(1f, shade)));
                    color = color.Mix(c.Top, 0.6f * (1 - Smooth(0f, border * 4f, -d)));
                    color = color.Mix(c.TopLine, 1 - Smooth(border - 0.6f, border + 0.6f, -d));
                    red += color.R * a; green += color.G * a; blue += color.B * a; alpha += a;
                }
                Store(pixels, (y * width + x) * 4, red, green, blue, alpha);
            }
            return pixels;
        }

        /// <summary>
        /// A round button of the profile's mockup filling the square (the blue arrows, the green pencil): a ring of
        /// <paramref name="ring"/> colours (light at the top, warmer at the bottom, its outer edge) round a glossy face of
        /// <paramref name="face"/> colours (light at the top to deep at the bottom, a soft gloss over its top, its inner edge).
        /// Straight alpha.
        /// </summary>
        public static byte[] RoundButton(int size, float ringShare, ShopBodyDesign.StripColors ring, ShopBodyDesign.StripColors face)
        {
            byte[] pixels = new byte[size * size * 4];
            float r = size * 0.5f - 0.5f, band = Math.Max(2f, size * ringShare), c0 = size * 0.5f;
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
            {
                float red = 0, green = 0, blue = 0, alpha = 0;
                for (int sy = 0; sy < 2; sy++) for (int sx = 0; sx < 2; sx++)
                {
                    float px = x + 0.25f + sx * 0.5f, py = y + 0.25f + sy * 0.5f;
                    float dx = px - c0, dy = py - c0, d = (float)Math.Sqrt(dx * dx + dy * dy) - r;
                    float a = Clamp(0.5f - d);
                    if (a <= 0) continue;
                    float v = py / size, inside = -d;
                    Rgba color;
                    if (inside < band)
                    {
                        color = ring.Top.Mix(ring.Bottom, Smooth(0.3f, 0.95f, v));
                        color = color.Mix(ring.TopLine, 0.6f * Smooth(0.3f, 0.9f, -dy / r) * (float)Math.Exp(-Math.Pow((inside / band - 0.45f) / 0.3f, 2)));
                        color = color.Mix(ring.BottomLine, 1 - Smooth(0.4f, 1.6f, inside));
                    }
                    else
                    {
                        float fr = r - band, fy = dy / fr;
                        color = face.Top.Mix(face.Bottom, Smooth(-0.7f, 0.9f, fy));
                        float gloss = (float)Math.Exp(-Math.Pow((fy + 0.52f) / 0.22f, 2) - Math.Pow(dx / fr / 0.62f, 2));
                        color = color.Mix(face.TopLine, 0.55f * gloss);
                        color = color.Mix(face.BottomLine, 1 - Smooth(0.4f, 1.8f, inside - band));
                    }

                    red += color.R * a; green += color.G * a; blue += color.B * a; alpha += a;
                }
                Store(pixels, (y * size + x) * 4, red, green, blue, alpha);
            }
            return pixels;
        }

        /// <summary>The signed distance from a rounded box and the vertical share of its outward normal there (−1 up, 1 down).</summary>
        private static (float Distance, float NormalY) Rounded(float px, float py, float left, float top, float right, float bottom, float radius)
        {
            float cx = (left + right) * 0.5f, cy = (top + bottom) * 0.5f;
            float qx = Math.Abs(px - cx) - ((right - left) * 0.5f - radius), qy = Math.Abs(py - cy) - ((bottom - top) * 0.5f - radius);
            float ox = Math.Max(0, qx), oy = Math.Max(0, qy), outside = (float)Math.Sqrt(ox * ox + oy * oy);
            float distance = outside + Math.Min(Math.Max(qx, qy), 0) - radius;
            float ny = outside > 0.001f ? Math.Sign(py - cy) * oy / outside : qy >= qx ? Math.Sign(py - cy) : 0;
            return (distance, ny);
        }

        /// <summary>Across a polyline: the signed distance from it (negative on its upper side) and how far past its end square the point lies.</summary>
        private static (float Across, float Beyond) Across((float X, float Y)[] points, float px, float py, float ex, float ey)
        {
            float best = float.MaxValue, sign = 1;
            for (int i = 0; i < points.Length - 1; i++)
            {
                (float ax, float ay) = points[i];
                (float bx, float by) = points[i + 1];
                float dx = bx - ax, dy = by - ay, l2 = dx * dx + dy * dy;
                float t = l2 > 0 ? Math.Max(0, Math.Min(1, ((px - ax) * dx + (py - ay) * dy) / l2)) : 0;
                float qx = ax + dx * t - px, qy = ay + dy * t - py, dist = qx * qx + qy * qy;
                if (dist < best) { best = dist; sign = (dx * (py - ay) - dy * (px - ax)) >= 0 ? 1 : -1; }
            }

            (float lx, float ly) = points[points.Length - 1];
            return ((float)Math.Sqrt(best) * sign, (px - lx) * ex + (py - ly) * ey);
        }

        private static float ShadowAt(float distance, float pad) => 0.14f * (float)Math.Exp(-Math.Max(0, distance) * Math.Max(0, distance) / Math.Max(1f, pad * pad));

        private static void Store(byte[] pixels, int i, float red, float green, float blue, float alpha)
        {
            if (alpha > 0.001f) { pixels[i] = (byte)(red / alpha); pixels[i + 1] = (byte)(green / alpha); pixels[i + 2] = (byte)(blue / alpha); }
            pixels[i + 3] = (byte)Math.Min(255, 255 * alpha * 0.25f);
        }

        private static float Side(float px, float py, float ax, float ay, float bx, float by) => (bx - ax) * (py - ay) - (by - ay) * (px - ax);
        private static float Clamp(float value) => Math.Max(0, Math.Min(1, value));
        private static float Smooth(float from, float to, float value) { float t = Clamp((value - from) / (to - from)); return t * t * (3 - 2 * t); }
    }
}
