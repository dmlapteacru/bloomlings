using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>Butterfly Catch's soft shapes (the kit's material pictures, <see cref="UiRaster"/>).</summary>
    public static partial class UiRaster
    {
        /// <summary>
        /// A soft blob of <paramref name="color"/>: a rounded box <paramref name="padX"/>, <paramref name="padY"/> in from the
        /// picture's sides with corners of <paramref name="radius"/>, blurred by <paramref name="sigma"/> (the error function of
        /// its distance) at <paramref name="alpha"/> (Butterfly Catch's insects' shadows on the meadow and the current net's glow,
        /// <see cref="RoundShadow"/> in a colour). Deterministic, straight alpha.
        /// </summary>
        public static byte[] RoundShadow(int width, int height, float padX, float padY, float radius, float sigma, float alpha, Rgba color)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            var ink = new Color(color);
            float l = padX, t = padY, r = width - padX, b = height - padY;
            float rr = Math.Max(0f, Math.Min(radius, Math.Min(r - l, b - t) / 2f));
            float s = Math.Max(0.5f, sigma) * (float)Math.Sqrt(2.0);
            for (int py = 0; py < height; py++)
            {
                for (int px = 0; px < width; px++)
                {
                    float d = RoundRect(px + 0.5f, py + 0.5f, l, t, r, b, rr);
                    Put(pixels, width, px, py, ink, alpha * 0.5f * Erfc(d / s));
                }
            }

            return pixels;
        }
    }
}
