using System;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The Bloom Pass' gold card motes and beam (<see cref="BloomPassLook.Mote"/>, <see cref="BloomPassLook.Beam"/>; the owner's
    /// word of 2026-12-21, "golden particles flying smoothly out of the cards, as in the video"). Engine-free, straight alpha.
    /// </summary>
    public static partial class UiRaster
    {
        /// <summary>The cache key of a mote's picture (<see cref="PassMote"/>).</summary>
        public const string PassMoteKey = "ui.bloompass.fx/mote";

        /// <summary>The cache key of the beam's picture (<see cref="PassBeam"/>).</summary>
        public const string PassBeamKey = "ui.bloompass.fx/beam";

        /// <summary>
        /// A soft gold mote in <paramref name="width"/> × <paramref name="height"/>: a white core going over to the pass' glow
        /// gold and its deeper gold, fading smoothly to nothing at its rim, with a faint cross glint.
        /// </summary>
        public static byte[] PassMote(int width, int height)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float r = Math.Min(width, height) / 2f;
            float cx = width / 2f, cy = height / 2f;
            for (int py = 0; py < height; py++)
            {
                for (int px = 0; px < width; px++)
                {
                    float dx = (px + 0.5f - cx) / r, dy = (py + 0.5f - cy) / r;
                    float d = Length(dx, dy);
                    float halo = d >= 1f ? 0f : d <= 0.16f ? 1f : (float)Math.Pow(1f - ((d - 0.16f) / 0.84f), 2.2);
                    float glint = (Math.Max(0f, 1f - (Math.Abs(dx) * 9f)) * Math.Max(0f, 1f - Math.Abs(dy))) + (Math.Max(0f, 1f - (Math.Abs(dy) * 9f)) * Math.Max(0f, 1f - Math.Abs(dx)));
                    float alpha = Math.Min(1f, halo + (0.35f * glint));
                    if (alpha <= 0f)
                    {
                        continue;
                    }

                    var c = new Color(C.BloomPassTrackFill);
                    c.Mix(C.BloomPassGlow, 1f - Clamp01((d - 0.12f) / 0.4f));
                    c.Mix(Rgba.White, 1f - Clamp01((d - 0.03f) / 0.12f));
                    Put(pixels, width, px, py, c, alpha);
                }
            }

            return pixels;
        }

        /// <summary>
        /// The beam behind a gold card in <paramref name="width"/> × <paramref name="height"/>: the pass' glow gold, strongest at
        /// its foot and in its middle, fading to nothing at its top and its sides.
        /// </summary>
        public static byte[] PassBeam(int width, int height)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            var c = new Color(C.BloomPassGlow);
            for (int py = 0; py < height; py++)
            {
                float v = (py + 0.5f) / height;
                float up = v * v;
                for (int px = 0; px < width; px++)
                {
                    float h = Math.Abs(((px + 0.5f) / width * 2f) - 1f);
                    float side = 1f - (h * h * (3f - (2f * h)));
                    float alpha = 0.85f * up * side;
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
