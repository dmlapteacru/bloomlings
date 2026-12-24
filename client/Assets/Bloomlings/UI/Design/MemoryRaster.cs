using System;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>The pictures of the profile's Memory Lane (<see cref="MemoryLaneLook"/>). Engine-free, straight alpha.</summary>
    public static partial class UiRaster
    {
        /// <summary>
        /// The soft shadow under a photo, <c>ui.memory.shadow</c>: a paper with corners of <paramref name="radius"/> px blurred by
        /// <paramref name="blur"/> px, which is also the room round it inside the picture. One smooth fall to nothing, no steps.
        /// </summary>
        public static byte[] PhotoShadow(int width, int height, float blur, float radius)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            var c = new Color(C.MemoryShadow);
            float b = Math.Max(0.5f, blur), r = radius + b, halfWidth = Math.Max(0f, (width / 2f) - b), halfHeight = Math.Max(0f, (height / 2f) - b);
            for (int py = 0; py < height; py++)
            {
                for (int px = 0; px < width; px++)
                {
                    float qx = Math.Abs(px + 0.5f - (width / 2f)) - halfWidth + r, qy = Math.Abs(py + 0.5f - (height / 2f)) - halfHeight + r;
                    float d = Length(Math.Max(qx, 0f), Math.Max(qy, 0f)) + Math.Min(Math.Max(qx, qy), 0f) - r;
                    float t = Clamp01(0.5f - (d / (2f * b))), alpha = t * t * (3f - (2f * t));
                    if (alpha > 0f)
                    {
                        Put(pixels, width, px, py, c, alpha);
                    }
                }
            }

            return pixels;
        }
    }
}
