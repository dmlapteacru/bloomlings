using System;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI.Design
{
    public static partial class UiRaster
    {
        // ---- The round close (the owner, 2026-12-12: "a round close as in Squeeze Pop, for every popup") ----

        /// <summary>
        /// The popups' round close of side <paramref name="size"/>, after Squeeze Pop's round close (its recipe, redrawn
        /// engine-free): a cream rim (<c>close.rim</c>) warming toward the bottom with a pink outer edge and lower wall
        /// (<c>close.rim_edge</c>) and a faint bright line along its top inside; a thin darker groove; the domed red face
        /// (<c>close.face</c>: lighter at the top with a gloss crescent, a darker band along its lower edge); and a puffy cream
        /// cross (its arms 0.31 of the radius thick, reaching 0.5) with a soft shadow on the face and a pink bevel
        /// (<c>close.mark_bevel</c>) on its lower-right edges, lit from the upper left.
        /// </summary>
        public static byte[] RoundClose(int size)
        {
            Check(size, size);
            var pixels = new byte[size * size * 4];
            float c = size / 2f;
            float r = (size / 2f) - 1f;
            Rgba rimTop = C.CloseRim, rimBottom = C.CloseRim.Mix(C.CloseRimEdge, 0.18f);
            Rgba faceTop = C.CloseFace.Lighten(0.2f), faceBottom = C.CloseFace.Darken(0.06f);
            Rgba band = C.CloseFace.Darken(0.34f), groove = C.CloseFace.Darken(0.26f), gloss = C.CloseFace.Lighten(0.55f);
            Rgba shadow = C.CloseFace.Darken(0.42f), mark = C.CloseRim, markLow = C.CloseRim.Mix(C.CloseRimEdge, 0.22f);
            float rf = 0.795f * r, fy = -0.015f * r;
            const float lx = -0.35f, ly = -0.94f;
            float ln = Length(lx, ly);
            for (int py = 0; py < size; py++)
            {
                float y = py + 0.5f;
                for (int px = 0; px < size; px++)
                {
                    float x = px + 0.5f;
                    float dx = x - c, dy = y - c;
                    float rr = Length(dx, dy);
                    float cover = Coverage(rr - r);
                    if (cover <= 0f)
                    {
                        continue;
                    }

                    float ny = dy / r;

                    // The cream rim, its pink edge and lower wall, a bright line along its top inside.
                    var col = new Color(rimTop);
                    col.Mix(rimBottom, Step(-0.9f, 0.9f, ny));
                    float edge = Step(r * 0.945f, r * 0.995f, rr) * (0.7f + (0.3f * Step(-0.2f, 1f, ny)));
                    float wall = Step(0.86f * r, 0.9f * r, rr) * Step(0.2f, 0.9f, ny);
                    col.Mix(C.CloseRimEdge, Math.Max(edge, wall * 0.85f));
                    col.Mix(Rgba.White, Step(0.03f * r, 0f, Math.Abs(rr - (0.93f * r))) * Step(0.3f, -0.8f, ny) * 0.5f);

                    // The domed face with its gloss crescent, lower band and groove.
                    float fdy = dy - fy;
                    float rface = Length(dx, fdy);
                    var face = new Color(faceTop);
                    face.Mix(C.CloseFace, Step(-0.8f, 0f, ny));
                    face.Mix(faceBottom, Step(0f, 0.8f, ny));
                    face.Mix(band, Step(0.8f, 0.95f, rface / rf) * Step(0f, 0.7f, ny));
                    float lower = Length(dx, fdy - (0.06f * r)) - (0.86f * rf);
                    float shine = Step(0f, 0.04f * r, lower) * Step(rf - (0.02f * r), rf - (0.07f * r), rface) * Step(-0.2f, -0.75f, ny);
                    face.Mix(gloss, shine * 0.7f);
                    face.Mix(groove, Step(0.035f * r, 0f, Math.Abs(rface - rf)));
                    float inFace = Clamp01(rf - rface + 0.5f);

                    // The cross's soft shadow on the face.
                    float shadowD = CloseCross(x - (0.02f * r), y - (0.07f * r), c, r);
                    face.Mix(shadow, Step(0.06f * r, -0.02f * r, shadowD) * 0.75f);
                    col.Mix(face.ToRgba(), inFace);

                    // The cream cross with a pink bevel on its edges away from the light.
                    float md = CloseCross(x, y, c, r);
                    if (md < 1f)
                    {
                        float gx = CloseCross(x + 1f, y, c, r) - CloseCross(x - 1f, y, c, r);
                        float gy = CloseCross(x, y + 1f, c, r) - CloseCross(x, y - 1f, c, r);
                        float gn = Length(gx, gy) + 1e-6f;
                        float facing = ((gx / gn) * lx / ln) + ((gy / gn) * ly / ln);
                        float rim = 1f - Smooth(Clamp01(-md / (0.09f * r)));
                        var m = new Color(mark);
                        m.Mix(C.CloseMarkBevel, (0.4f + (0.6f * Clamp01(facing))) * rim);
                        m.Mix(Rgba.White, Clamp01(-facing) * rim * 0.6f);
                        m.Mix(markLow, Step(-0.2f, 0.5f, ny) * 0.35f);
                        col.Mix(m.ToRgba(), Coverage(md));
                    }

                    Put(pixels, size, px, py, col, cover);
                }
            }

            return pixels;
        }

        /// <summary>The round close's cross: two rounded bars turned ±45°, 0.31 of the radius thick and reaching 0.5 of it.</summary>
        private static float CloseCross(float x, float y, float c, float r)
        {
            float arm = 0.155f * r, half = 0.5f * r, corner = 0.12f * r;
            float cy = c - (0.03f * r);
            float u = (x - c) * 0.70710678f, v = (y - cy) * 0.70710678f;
            float a = TurnedBar(u + v, v - u, arm, half, corner);
            float b = TurnedBar(u - v, u + v, arm, half, corner);
            return Math.Min(a, b);
        }

        /// <summary>A rounded bar's distance in its own turned frame (<paramref name="x"/> across, <paramref name="y"/> along).</summary>
        private static float TurnedBar(float x, float y, float hw, float hh, float radius)
        {
            float qx = Math.Abs(x) - (hw - radius);
            float qy = Math.Abs(y) - (hh - radius);
            return Length(Math.Max(qx, 0f), Math.Max(qy, 0f)) + Math.Min(Math.Max(qx, qy), 0f) - radius;
        }

        /// <summary>A smoothstep from <paramref name="e0"/> to <paramref name="e1"/> (either order).</summary>
        private static float Step(float e0, float e1, float x) => Smooth(Clamp01((x - e0) / (e1 - e0)));
    }
}
