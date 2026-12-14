using System;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>How a round Home bubble's ring is drawn (the owner's word of 2026-12-14: "try both").</summary>
    public enum BubbleRing
    {
        /// <summary>A ring in the bubble's own colour with a dark outline, as the reference game's round bubbles.</summary>
        Drawn,

        /// <summary>The bottom menu's selected tile's gold rim round the bubble's colour.</summary>
        MenuGold,

        /// <summary>
        /// The neutral look of the owner's screenshot of 2026-12-14 ("more neutral"): one cream rim for every bubble in a
        /// thin brown outline, the face a deep, muted tone of the bubble's colour (<see cref="UiRaster.BubbleDeep"/>), the
        /// label a dark capsule of that tone in a thin cream edge.
        /// </summary>
        Cream,
    }

    public static partial class UiRaster
    {
        // ---- Home's round bubbles (the owner's screenshots of 2026-12-14) ----

        /// <summary>
        /// The gold rim of the bottom menu's selected tile (<c>Navigation/wood-selected-v1.png</c>), read across its left edge
        /// from the outside in: the dark brown outline, the warm gold, the pale highlight in the middle of the band, the deep
        /// gold, and the dark brown before the face.
        /// </summary>
        private static readonly Rgba[] GoldRim =
        {
            new Rgba(112, 43, 0), new Rgba(186, 104, 5), new Rgba(250, 171, 30), new Rgba(251, 187, 53), new Rgba(253, 248, 119),
            new Rgba(252, 251, 169), new Rgba(253, 252, 183), new Rgba(253, 253, 154), new Rgba(253, 240, 111), new Rgba(252, 169, 18),
            new Rgba(242, 144, 1), new Rgba(135, 82, 1),
        };

        /// <summary>
        /// A round bubble's disc (<c>ui.home.bubble.disc</c>) in a <paramref name="size"/> square: its face of
        /// <paramref name="fill"/>, lighter in its middle and shaded under its top edge, in a <paramref name="ring"/> ring
        /// (<see cref="BubbleRing"/>), a soft shadow under it. Deterministic, straight alpha.
        /// </summary>
        public static byte[] BubbleDisc(int size, Rgba fill, BubbleRing ring)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float s = size, c = s / 2f, r = s * 0.465f;
            var shade = new Color(DesignTokens.Colors.GardenShadow);
            for (int py = 0; py < size; py++)
            {
                for (int px = 0; px < size; px++)
                {
                    float x = px + 0.5f - c, y = py + 0.5f - c;
                    float dist = Length(x, y);
                    float d = dist - r;
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        float sd = Length(x, y - (s * 0.022f)) - r;
                        float shadow = 0.30f * 0.5f * Erfc(sd / Math.Max(1f, s * 0.022f));
                        if (shadow > 0.004f)
                        {
                            Put(pixels, size, px, py, shade, shadow);
                        }

                        continue;
                    }

                    float ny = dist > 0.001f ? y / dist : 0f, nx = dist > 0.001f ? x / dist : 0f;
                    float t = Clamp01(-d / r);
                    Color col = ring switch
                    {
                        BubbleRing.Drawn => DrawnRing(fill, t, nx, ny),
                        BubbleRing.MenuGold => GoldRing(fill, t, nx, ny),
                        _ => CreamRing(fill, t, nx, ny),
                    };
                    Put(pixels, size, px, py, col, body);
                }
            }

            return pixels;
        }

        /// <summary>
        /// A round bubble's label (<c>ui.home.bubble.label</c>): a capsule <paramref name="width"/> × <paramref name="height"/>
        /// of <paramref name="fill"/>, darker toward its bottom, in a dark outline (<see cref="BubbleRing.Drawn"/>) or the
        /// menu's gold rim (<see cref="BubbleRing.MenuGold"/>). Deterministic, straight alpha.
        /// </summary>
        public static byte[] BubbleLabel(int width, int height, Rgba fill, BubbleRing ring)
        {
            Check(width, height);
            if (ring == BubbleRing.Cream)
            {
                return CreamLabel(width, height, fill);
            }

            var pixels = new byte[width * height * 4];
            float rr = height / 2f;
            Rgba deep = Vivid(fill.Darken(0.30f), 1.1f);
            Rgba outline = Vivid(fill.Darken(0.62f), 1.2f);
            for (int py = 0; py < height; py++)
            {
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f, y = py + 0.5f;
                    float d = RoundRect(x, y, 0.5f, 0.5f, width - 0.5f, height - 0.5f, rr);
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    float e = -d / rr;
                    float v = y / height;
                    Color col;
                    float band = ring == BubbleRing.Drawn ? 0.16f : 0.28f;
                    if (e < band)
                    {
                        if (ring == BubbleRing.Drawn)
                        {
                            col = new Color(outline);
                        }
                        else
                        {
                            col = Gold(e / band, v < 0.5f ? 1f : 0.86f);
                        }
                    }
                    else
                    {
                        col = new Color(fill.Lighten(0.12f));
                        col.Mix(deep, Clamp01((v - 0.35f) / 0.6f));

                        // A soft light line under the top edge and a darker lip over the bottom one.
                        float inner = e - band;
                        col.Mix(Rgba.White, 0.35f * Clamp01(1f - (inner / 0.18f)) * Clamp01((0.5f - v) * 3f));
                        col.Mix(outline, 0.35f * Clamp01(1f - (inner / 0.14f)) * Clamp01((v - 0.5f) * 3f));
                    }

                    Put(pixels, width, px, py, col, body);
                }
            }

            return pixels;
        }

        /// <summary>The reference game's ring: dark outline, a band of the fill's own colour lit from above, a thin dark line, the face.</summary>
        private static Color DrawnRing(Rgba fill, float t, float nx, float ny)
        {
            Rgba outline = Vivid(fill.Darken(0.62f), 1.2f);
            Rgba band = Vivid(fill, 1.2f).Lighten(0.12f);
            const float edge = 0.04f, ringEnd = 0.17f, line = 0.025f;
            if (t < edge)
            {
                return new Color(outline);
            }

            if (t < ringEnd)
            {
                // The band as a rounded tube: lighter along its middle, lit from the upper left.
                float u = (t - edge) / (ringEnd - edge);
                var col = new Color(band);
                float light = Clamp01((-ny * 0.8f) - (nx * 0.3f));
                col.Mix(Rgba.White, (0.42f * (float)Math.Exp(-Math.Pow((u - 0.42f) / 0.22f, 2))) * (0.45f + (0.55f * light)));
                col.Mix(outline, 0.35f * Clamp01(ny) * Clamp01(1f - Math.Abs(u - 0.5f) * 2f));
                col.Mix(outline, 0.5f * Clamp01((u - 0.8f) / 0.2f));
                return col;
            }

            if (t < ringEnd + line)
            {
                return new Color(fill.Darken(0.45f));
            }

            return Face(fill, t - ringEnd - line, nx, ny);
        }

        /// <summary>The menu tile's gold rim (<see cref="GoldRim"/>), a dark line in the fill's colour, the face.</summary>
        private static Color GoldRing(Rgba fill, float t, float nx, float ny)
        {
            const float band = 0.15f, line = 0.022f;
            if (t < band)
            {
                // The tile's rim, lit from above as the tile is (its top band brighter than its bottom).
                return Gold(t / band, 0.86f + (0.14f * Clamp01(0.5f - (ny * 0.5f))));
            }

            if (t < band + line)
            {
                return new Color(Vivid(fill.Darken(0.55f), 1.2f));
            }

            return Face(fill, t - band - line, nx, ny);
        }

        /// <summary>The gold rim's colour at <paramref name="u"/> (0 outside to 1 inside), its brightness scaled by <paramref name="light"/>.</summary>
        private static Color Gold(float u, float light)
        {
            float f = Clamp01(u) * (GoldRim.Length - 1);
            int i = Math.Min(GoldRim.Length - 2, (int)f);
            var col = new Color(GoldRim[i]);
            col.Mix(GoldRim[i + 1], f - i);
            col.Scale(light);
            return col;
        }

        /// <summary>The bubble's face, <paramref name="depth"/> in from its ring: lighter in the middle, shaded under the ring's top.</summary>
        private static Color Face(Rgba fill, float depth, float nx, float ny)
        {
            var col = new Color(fill.Darken(0.1f));
            col.Mix(fill.Lighten(0.45f), Clamp01(depth / 0.75f) * 0.95f);
            float under = (float)Math.Exp(-depth / 0.07f);
            col.Mix(fill.Darken(0.4f), 0.55f * under * Clamp01(-ny + 0.2f));
            col.Mix(Rgba.White, 0.25f * under * Clamp01(ny));
            return col;
        }

        /// <summary>The neutral look's face colour (<see cref="BubbleRing.Cream"/>): <paramref name="fill"/> darker and a little muted.</summary>
        public static Rgba BubbleDeep(Rgba fill) => Vivid(fill.Darken(0.34f), 0.8f);

        /// <summary>The neutral look's label text outline: the face's tone, much darker.</summary>
        public static Rgba BubbleInk(Rgba fill) => Vivid(fill.Darken(0.72f), 0.9f);

        /// <summary>The neutral rim: a thin brown outline, a cream band lit from above and tan on its lower side, a dark line, the deep face.</summary>
        private static Color CreamRing(Rgba fill, float t, float nx, float ny)
        {
            Rgba outline = C.InkBrown.Mix(C.WoodEdge, 0.35f);
            const float edge = 0.025f, band = 0.19f, line = 0.018f;
            if (t < edge)
            {
                return new Color(outline);
            }

            if (t < band)
            {
                float u = (t - edge) / (band - edge);
                var col = new Color(C.CreamFace.Lighten(0.45f));
                col.Mix(C.WoodLight.Mix(C.CreamFace, 0.35f), 0.75f * Clamp01((ny + 0.1f) * 1.2f));
                col.Mix(Rgba.White, 0.5f * (float)Math.Exp(-Math.Pow((u - 0.4f) / 0.25f, 2)) * Clamp01(-ny * 0.9f - nx * 0.3f + 0.2f));
                col.Mix(outline, 0.3f * Clamp01((u - 0.82f) / 0.18f));
                return col;
            }

            Rgba deep = BubbleDeep(fill);
            if (t < band + line)
            {
                return new Color(deep.Darken(0.35f));
            }

            float depth = t - band - line;
            var face = new Color(deep.Darken(0.12f));
            face.Mix(deep.Lighten(0.16f), Clamp01(depth / 0.7f));
            float under = (float)Math.Exp(-depth / 0.08f);
            face.Mix(deep.Darken(0.45f), 0.6f * under * Clamp01(-ny + 0.25f));
            return face;
        }

        /// <summary>The neutral label: a capsule of the deep tone, a touch lighter at its top, in a thin cream edge and a brown outline.</summary>
        private static byte[] CreamLabel(int width, int height, Rgba fill)
        {
            var pixels = new byte[width * height * 4];
            float rr = height / 2f;
            Rgba deep = BubbleDeep(fill).Darken(0.12f);
            Rgba outline = C.InkBrown.Mix(C.WoodEdge, 0.35f);
            Rgba edgeCol = C.CreamFace.Mix(C.WoodLight, 0.3f);
            for (int py = 0; py < height; py++)
            {
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f, y = py + 0.5f;
                    float d = RoundRect(x, y, 0.5f, 0.5f, width - 0.5f, height - 0.5f, rr);
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    float e = -d / rr, v = y / height;
                    Color col;
                    if (e < 0.06f)
                    {
                        col = new Color(outline);
                    }
                    else if (e < 0.16f)
                    {
                        col = new Color(edgeCol);
                        col.Mix(outline, 0.35f * Clamp01((v - 0.5f) * 2f));
                    }
                    else
                    {
                        col = new Color(deep.Lighten(0.1f));
                        col.Mix(deep.Darken(0.15f), Clamp01((v - 0.3f) / 0.6f));
                        col.Mix(Rgba.White, 0.18f * Clamp01(1f - ((e - 0.16f) / 0.15f)) * Clamp01((0.5f - v) * 3f));
                    }

                    Put(pixels, width, px, py, col, body);
                }
            }

            return pixels;
        }

        /// <summary>
        /// Home's dark header pill (<c>ui.home.coins</c>, the owner's mockup of 2026-12-14): a capsule of <paramref name="fill"/>
        /// at 85% opacity, a faint light line under its top edge. Deterministic, straight alpha.
        /// </summary>
        public static byte[] HeaderPill(int width, int height, Rgba fill)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float rr = height / 2f;
            for (int py = 0; py < height; py++)
            {
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f, y = py + 0.5f;
                    float d = RoundRect(x, y, 0.5f, 0.5f, width - 0.5f, height - 0.5f, rr);
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    float e = -d / rr, v = y / height;
                    var col = new Color(fill);
                    col.Mix(Rgba.White, 0.16f * Clamp01(1f - (e / 0.12f)) * Clamp01((0.5f - v) * 3f));
                    col.Mix(fill.Darken(0.35f), 0.3f * Clamp01((v - 0.55f) * 2.2f));
                    Put(pixels, width, px, py, col, body * 0.85f);
                }
            }

            return pixels;
        }
    }
}
