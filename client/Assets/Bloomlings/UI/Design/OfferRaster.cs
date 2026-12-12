using System;

namespace Bloomlings.Client.UI.Design
{
    public static partial class UiRaster
    {
        // ---- The offer popups (the owner's mockups of 2026-12-12; OfferLook) ----

        /// <summary>How many scallops the discount seal's edge has.</summary>
        public const int SealScallops = 16;

        /// <summary>
        /// The discount seal of a single offer ("50% OFF"): a scalloped badge of side <paramref name="size"/> in
        /// <paramref name="fill"/>, its edge <paramref name="rim"/> (8 % of the radius), lit from the upper left with a soft
        /// gloss, a thin light ring inside the edge. The text is live, drawn over it.
        /// </summary>
        public static byte[] OfferSeal(int size, Rgba fill, Rgba rim, Rgba light)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f;
            float radius = c * 0.98f;
            for (int py = 0; py < size; py++)
            {
                float y = py + 0.5f - c;
                for (int px = 0; px < size; px++)
                {
                    float x = px + 0.5f - c;
                    float angle = (float)Math.Atan2(y, x);
                    float edge = radius * (0.92f + (0.06f * (float)Math.Cos(SealScallops * angle)));
                    float len = Length(x, y);
                    float d = len - edge;
                    float cover = Coverage(d);
                    if (cover <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(fill);
                    float nx = x / radius, ny = y / radius;

                    // The rim: the outer band, darker.
                    float band = Clamp01((-d) / (radius * 0.08f));
                    col.Mix(rim, 1f - band);

                    // Light from the upper left, shade to the lower right, a soft gloss high on the left.
                    col.Mix(light, 0.22f * Clamp01(-(nx + ny) * 0.7f));
                    col.Mix(rim, 0.25f * Clamp01((nx + ny) * 0.7f));
                    float gloss = Clamp01(1f - (Length(nx + 0.32f, ny + 0.42f) / 0.36f));
                    col.Mix(light, 0.45f * gloss * gloss);

                    // A thin light ring inside the edge, as on a stamped seal.
                    float ring = Math.Abs((-d) - (radius * 0.14f));
                    col.Mix(light, 0.55f * Clamp01(1f - (ring / Math.Max(1f, radius * 0.018f))));
                    Put(pixels, size, px, py, col, cover);
                }
            }

            return pixels;
        }

        /// <summary>
        /// The ground an offer's picture stands on: the sun's rays fanning from a little above the middle
        /// (<paramref name="ray"/> over a <paramref name="glow"/>, fading out toward the edges, so the cream panel shows round
        /// them) and a strip of soft garden hills along the bottom (<paramref name="lawn"/>, darker
        /// <paramref name="lawnDeep"/> hills behind; none without <paramref name="hills"/>, as on the offer page, where the
        /// picture stands on its purchases), filling <paramref name="width"/> × <paramref name="height"/>.
        /// </summary>
        public static byte[] OfferGround(int width, int height, Rgba glow, Rgba ray, Rgba lawn, Rgba lawnDeep, bool hills = true)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float cx = width * 0.5f, cy = height * 0.44f;
            float reach = Math.Max(width, height) * 0.62f;
            const int rays = 18;
            for (int py = 0; py < height; py++)
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float dx = x - cx, dy = y - cy;
                    float dist = Length(dx, dy) / reach;
                    float angle = (float)Math.Atan2(dy, dx);

                    // The glow and the rays, fading out with the distance.
                    float fade = Clamp01(1f - dist);
                    float rayMask = 0.5f + (0.5f * (float)Math.Cos(rays * angle));
                    rayMask = Clamp01((rayMask - 0.45f) * 4f);
                    float alpha = Clamp01((fade * fade * 0.85f) + (rayMask * fade * 0.55f));
                    var col = new Color(glow);
                    col.Mix(ray, rayMask * 0.85f);
                    col.Mix(ray, Clamp01(1f - (dist * 2.4f)));

                    // The garden: two rows of soft hills along the bottom, the far one darker.
                    float u = x / width;
                    float far = height * (0.74f - (0.05f * (float)Math.Sin((u * 9.5f) + 0.6f)) - (0.03f * (float)Math.Sin((u * 23f) + 1.7f)));
                    float near = height * (0.84f - (0.04f * (float)Math.Sin((u * 7f) + 2.2f)) - (0.025f * (float)Math.Sin((u * 19f) + 0.3f)));
                    float edgeFade = hills ? Clamp01(Math.Min(u, 1f - u) * 7f) : 0f;
                    float hillFar = Clamp01((y - far) + 0.5f) * edgeFade;
                    float hillNear = Clamp01((y - near) + 0.5f) * edgeFade;
                    if (hillFar > 0f)
                    {
                        var hill = new Color(lawnDeep);
                        hill.Mix(lawn, 0.35f * Clamp01((y - far) / (height * 0.2f)));
                        col.Mix(hill.ToRgba(), hillFar);
                        alpha = Math.Max(alpha, hillFar);
                    }

                    if (hillNear > 0f)
                    {
                        var hill = new Color(lawn);
                        hill.Mix(ray, 0.18f * Clamp01(1f - ((y - near) / (height * 0.06f))));
                        col.Mix(hill.ToRgba(), hillNear);
                        alpha = Math.Max(alpha, hillNear);
                    }

                    if (!hills)
                    {
                        // No garden: the rays fade out before every edge, so no rectangle shows over the scrim.
                        float v = y / height;
                        alpha *= Smooth(Clamp01(Math.Min(u, 1f - u) * 4f)) * Smooth(Clamp01(Math.Min(v, 1f - v) * 4f));
                    }

                    if (alpha <= 0f)
                    {
                        continue;
                    }

                    Put(pixels, width, px, py, col, alpha);
                }
            }

            return pixels;
        }

        /// <summary>
        /// The timer's stopwatch of side <paramref name="size"/>: a <paramref name="gold"/> ring with its crown on top, a
        /// <paramref name="face"/> dial and one <paramref name="line"/> hand pointing to the upper right.
        /// </summary>
        public static byte[] Stopwatch(int size, Rgba gold, Rgba face, Rgba line)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f;
            float cy = c + (size * 0.07f);
            float r = size * 0.4f;
            float ring = size * 0.09f;
            for (int py = 0; py < size; py++)
            {
                float y = py + 0.5f;
                for (int px = 0; px < size; px++)
                {
                    float x = px + 0.5f;
                    float d = Length(x - c, y - cy) - r;

                    // The crown: a small rounded block over the ring's top.
                    float bx = Math.Abs(x - c) - (size * 0.08f);
                    float by = Math.Abs(y - (cy - r - (size * 0.06f))) - (size * 0.055f);
                    float crown = Math.Min(Math.Max(bx, by), 0f) + Length(Math.Max(bx, 0f), Math.Max(by, 0f)) - (size * 0.02f);
                    float shape = Math.Min(d, crown);
                    float cover = Coverage(shape);
                    if (cover <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(gold);
                    if (d < -ring)
                    {
                        col = new Color(face);
                        // The hand: from the middle to the upper right.
                        float hx = x - c, hy = y - cy;
                        float t = Clamp01(((hx * 0.6f) + (-hy * 0.8f)) / (r * 0.7f));
                        float off = Length(hx - (t * r * 0.7f * 0.6f), hy + (t * r * 0.7f * 0.8f));
                        col.Mix(line, Clamp01((size * 0.05f) - off + 0.5f));
                        col.Mix(line, Clamp01((size * 0.07f) - Length(hx, hy) + 0.5f));
                    }
                    else
                    {
                        col.Mix(line, 0.25f * Clamp01((y - cy) / r));
                    }

                    Put(pixels, size, px, py, col, cover);
                }
            }

            return pixels;
        }

        /// <summary>
        /// A purchase's box on an offer page (after Squeeze Pop's offer boxes, the owner's word of 2026-12-12), filling
        /// <paramref name="width"/> × <paramref name="height"/> with corners of <paramref name="radius"/>, in the colours of
        /// <paramref name="set"/>: a dark lip under the box (the set's line), the rim lit from above (the set's top, lighter,
        /// down to its lip), the face inside it from the set's top over its face to its lip, a soft gloss along the face's
        /// top and a deeper shade over its lower part, a thin darker line round the face and a darker outline round the box.
        /// The shadow under it, the light inner panels and the lettering are drawn over it by the host.
        /// <paramref name="topRadius"/> (when above 0) rounds the top corners more than the bottom ones (the offer card, the
        /// owner's mockup); <paramref name="rimLight"/> is how much lighter than the set's top the rim's top is (less: more
        /// saturated).
        /// </summary>
        public static byte[] OfferBox(int width, int height, float radius, ColorSet set, float topRadius = 0f, float rimLight = 0.42f)
        {
            float top = topRadius > 0f ? topRadius : radius;
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float lip = Math.Max(2f, radius * 0.17f);
            float rim = Math.Max(2f, radius * 0.19f);
            float rimBottom = height - lip;
            float faceTop = rim, faceBottom = rimBottom - (rim * 1.5f);
            float faceRadius = Math.Max(1f, radius - rim);
            float line = Math.Max(1f, radius * 0.03f);
            Rgba rimTop = set.Top.Lighten(rimLight), rimMid = set.Top.Lighten(rimLight * 0.3f), rimLow = set.Lip;
            Rgba faceHigh = set.Top.Lighten(0.08f), faceLow = set.Lip.Lighten(0.06f);
            Rgba lipColor = set.Line.Darken(0.12f);
            Rgba gloss = Rgba.White.WithAlpha(0.6f);
            for (int py = 0; py < height; py++)
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float outer = RoundRect2(x, y, 0f, 0f, width, height, top, radius);
                    float cover = Coverage(outer);
                    if (cover <= 0f)
                    {
                        continue;
                    }

                    Color col;
                    float upper = RoundRect2(x, y, 0f, 0f, width, rimBottom, top, radius);
                    float face = RoundRect2(x, y, rim, faceTop, width - rim, faceBottom, Math.Max(1f, top - rim), faceRadius);
                    if (upper > 0f)
                    {
                        col = new Color(lipColor);
                    }
                    else
                    {
                        // The rim: lit from above, darker toward its foot; a thin light line along its top.
                        float t = Clamp01(y / rimBottom);
                        col = new Color(rimTop);
                        col.Mix(rimMid, Clamp01(t * 2f));
                        col.Mix(rimLow, Clamp01((t - 0.5f) * 2f));
                        col.Mix(lipColor, Clamp01(0.5f + (upper / Math.Max(1f, line))) * 0.8f);
                        if (face <= 0.5f)
                        {
                            // The face: the set's top over its face to its lip, a gloss along the top, a shade low down.
                            float f = Clamp01((y - faceTop) / Math.Max(1f, faceBottom - faceTop));
                            var inner = new Color(faceHigh);
                            inner.Mix(set.Face, Clamp01(f / 0.45f));
                            inner.Mix(faceLow, Clamp01((f - 0.45f) / 0.55f));
                            float band = Math.Max(1f, (faceBottom - faceTop) * 0.14f);
                            float glossT = Clamp01(1f - ((y - faceTop) / band));
                            float side = Clamp01(Math.Min(x - rim, width - rim - x) / (faceRadius * 0.8f));
                            inner.Mix(gloss, glossT * glossT * side * 0.9f);
                            inner.Mix(set.Line, 0.22f * Clamp01((f - 0.62f) / 0.38f));
                            inner.Mix(set.Line, 0.5f * Clamp01(1f - (Math.Abs(face) / line)));
                            float faceCover = Coverage(face);
                            col.Mix(inner.ToRgba(), faceCover);
                        }
                    }

                    // The outline round the whole box.
                    col.Mix(set.Line, 0.85f * Clamp01(1f - (Math.Abs(outer) / line)));
                    Put(pixels, width, px, py, col, cover);
                }
            }

            return pixels;
        }

        /// <summary>
        /// A purchase box's name ribbon (the owner's mockup of 2026-12-12, "the names on a ribbon as on the mockup"),
        /// filling <paramref name="width"/> × <paramref name="height"/>: a band gently arched upward across the top, in the
        /// set's face lit from above (<see cref="ColorSet.Top"/>) to its lip at the foot, a light line along its top, and
        /// its two tails folded back behind its ends, hanging lower, darker, each cut with a notch; outlined in the set's
        /// line. The name and the discount are live, drawn over the band (<see cref="OfferLook.RibbonBand"/>).
        /// </summary>
        public static byte[] OfferRibbon(int width, int height, ColorSet set)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float cx = width / 2f;
            float bandHalfWidth = width * (0.5f - OfferLook.RibbonTail * 0.55f);
            float half = height * OfferLook.RibbonBandShare / 2f;
            float arch = height * 0.07f;
            float line = Math.Max(1f, height * 0.035f);
            float tail = width * OfferLook.RibbonTail;
            float tailTop = height * 0.28f, tailBottom = height * 0.98f;
            float notch = tail * 0.42f;
            Rgba tailFace = set.Lip.Darken(0.14f), fold = set.Line;
            for (int py = 0; py < height; py++)
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float u = (x - cx) / bandHalfWidth;
                    float middle = half + arch + line + (arch * u * u) - arch;
                    float band = Math.Max(Math.Abs(y - middle) - half, Math.Abs(x - cx) - bandHalfWidth);

                    // The tails: behind the band's ends, from the outer edge (a notch cut into it) to under the band.
                    float edge = Math.Min(x, width - x);
                    float tailMiddle = (tailTop + tailBottom) / 2f, tailHalf = (tailBottom - tailTop) / 2f;
                    float cut = notch * (1f - Clamp01(Math.Abs(y - tailMiddle) / tailHalf));
                    float tailD = Math.Max(Math.Abs(y - tailMiddle) - tailHalf, Math.Max(cut - edge, edge - (tail * 1.9f)));
                    float d = Math.Min(band, tailD);
                    float cover = Coverage(d);
                    if (cover <= 0f)
                    {
                        continue;
                    }

                    Color col;
                    if (band <= 0.5f)
                    {
                        float t = Clamp01((y - (middle - half)) / (2f * half));
                        // A deeper shade than its box (the mockup's ribbons stand out from their boxes).
                        col = new Color(set.Face);
                        col.Mix(set.Lip, 0.35f * Clamp01(t / 0.5f));
                        col.Mix(set.Lip, Clamp01((t - 0.5f) / 0.5f));
                        col.Mix(Rgba.White, 0.45f * Clamp01(1f - (Math.Abs(y - (middle - half + (line * 2.2f))) / line)));
                        col.Mix(set.Line, 0.85f * Clamp01(1f - (Math.Abs(band) / line)));
                        if (band > -0.5f && tailD < 0f)
                        {
                            col.Mix(fold, 0.3f);
                        }
                    }
                    else
                    {
                        // A tail: darker, darkest in the fold under the band's end.
                        col = new Color(tailFace);
                        float under = Clamp01(1f - ((edge - (tail * 1.1f)) / (tail * 0.8f)));
                        col.Mix(fold, 0.55f * Clamp01((edge - tail * 0.9f) / (tail * 0.9f)) * under);
                        col.Mix(set.Line, 0.85f * Clamp01(1f - (Math.Abs(tailD) / line)));
                    }

                    Put(pixels, width, px, py, col, cover);
                }
            }

            return pixels;
        }

        /// <summary>
        /// The signed distance to a rounded rectangle from (l, t) to (r, b) whose top corners are rounded by
        /// <paramref name="top"/> and its bottom ones by <paramref name="bottom"/>.
        /// </summary>
        private static float RoundRect2(float x, float y, float l, float t, float r, float b, float top, float bottom) =>
            RoundRect(x, y, l, t, r, b, y < (t + b) / 2f ? top : bottom);

        /// <summary>
        /// The offer card's cream panel, filling <paramref name="width"/> × <paramref name="height"/>: its top corners
        /// rounded by <paramref name="topRadius"/>, its bottom ones by <paramref name="radius"/>, from
        /// <paramref name="top"/> down to <paramref name="bottom"/>, sunk under the card's rim (a shade of
        /// <paramref name="line"/> along its top and a thin <paramref name="line"/> edge).
        /// </summary>
        public static byte[] OfferPanel(int width, int height, float topRadius, float radius, Rgba top, Rgba bottom, Rgba line)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float shade = Math.Max(2f, Math.Min(height * 0.05f, topRadius * 0.5f));
            float edge = Math.Max(1f, Math.Min(width, height) * 0.004f);
            for (int py = 0; py < height; py++)
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float d = RoundRect2(x, y, 0f, 0f, width, height, topRadius, radius);
                    float cover = Coverage(d);
                    if (cover <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(top);
                    col.Mix(bottom, Clamp01(y / height));
                    col.Mix(line, 0.22f * Clamp01(1f - (y / shade)));
                    col.Mix(line, 0.5f * Clamp01(1f - (Math.Abs(d) / edge)));
                    Put(pixels, width, px, py, col, cover);
                }
            }

            return pixels;
        }
    }
}
