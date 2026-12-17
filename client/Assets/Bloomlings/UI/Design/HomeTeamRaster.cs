using System;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>Home's team pictures (the owner's mockup of 2026-12-17): its soft lights and shadows, and the selected hero's ring.</summary>
    public static partial class UiRaster
    {
        /// <summary>
        /// A soft oval light filling the picture (the mockup's radial "light"): <paramref name="color"/> at its alpha in the middle,
        /// fading straight out to nothing at the oval's edge. The selected hero's glow and the shadow under a hero's feet.
        /// </summary>
        public static byte[] TeamLight(int width, int height, Rgba color)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            var col = new Color(color);
            float a = color.A / 255f;
            for (int py = 0; py < height; py++)
            {
                float y = (((py + 0.5f) / height) * 2f) - 1f;
                for (int px = 0; px < width; px++)
                {
                    float x = (((px + 0.5f) / width) * 2f) - 1f;
                    float d = (float)Math.Sqrt((x * x) + (y * y));
                    if (d < 1f)
                    {
                        Put(pixels, width, px, py, col, a * (1f - d));
                    }
                }
            }

            return pixels;
        }

        /// <summary>
        /// The ring under the selected hero's feet (the mockup's): a flat oval of half-clear yellow (<c>ui.team.ring_fill</c>) in
        /// an orange line (<c>ui.team.ring_line</c>) <paramref name="lineShare"/> of the picture's height thick, a thinner cream
        /// line (<c>ui.team.star</c>) on the line's upper half.
        /// </summary>
        public static byte[] TeamRing(int width, int height, float lineShare = 0.18f)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float line = Math.Max(1f, height * lineShare);
            float rx = (width - line) / 2f, ry = (height - line) / 2f;
            float cx = width / 2f, cy = height / 2f;
            for (int py = 0; py < height; py++)
            {
                for (int px = 0; px < width; px++)
                {
                    float x = (px + 0.5f - cx) / rx, y = (py + 0.5f - cy) / ry;
                    float r = (float)Math.Sqrt((x * x) + (y * y));
                    // The distance to the oval in pixels (the gradient's estimate), negative inside.
                    float gx = x / rx, gy = y / ry;
                    float g = (float)Math.Sqrt((gx * gx) + (gy * gy)) / Math.Max(1e-4f, r);
                    float d = (r - 1f) / Math.Max(1e-4f, g);
                    float fill = Coverage(d);
                    float ring = Coverage(Math.Abs(d) - (line / 2f));
                    float light = Coverage(Math.Abs(d + (line * 0.1f)) - (line * 0.22f)) * Clamp01(-y * 1.6f + 0.3f);
                    float alpha = Math.Max(ring, fill * (C.TeamRingFill.A / 255f));
                    if (alpha <= 0f)
                    {
                        continue;
                    }

                    var col = new Color(C.TeamRingFill);
                    col.Mix(C.TeamRingLine, ring / Math.Max(1e-4f, alpha));
                    col.Mix(C.TeamStar, light);
                    Put(pixels, width, px, py, col, alpha);
                }
            }

            return pixels;
        }
    }
}
