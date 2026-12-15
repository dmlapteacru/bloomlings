using System;
using System.Collections.Generic;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The explainer's pictures (<see cref="ExplainerLook"/>, the owner's word of 2026-12-15 after Squeeze Pop's (i)): the
    /// veil with the lit parts cut out of it, and the warning band. Engine-free, straight alpha.
    /// </summary>
    public static partial class UiRaster
    {
        /// <summary>
        /// The veil (<c>ui.explainer.veil</c>) over a picture of <paramref name="width"/> × <paramref name="height"/>, the lit
        /// parts <paramref name="holes"/> (in its pixels) cut out of it with antialiased edges: rounded boxes or discs.
        /// </summary>
        public static byte[] ExplainerVeil(int width, int height, IReadOnlyList<ExplainerHole> holes)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            var color = new Color(C.ExplainerVeil);
            float veil = C.ExplainerVeil.A / 255f;
            for (int py = 0; py < height; py++)
            {
                float y = py + 0.5f;
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f;
                    float open = 0f;
                    foreach (ExplainerHole h in holes)
                    {
                        Box b = h.Box;
                        if (x < b.Left - 1f || x > b.Right + 1f || y < b.Top - 1f || y > b.Bottom + 1f)
                        {
                            continue;
                        }

                        float d = h.Round
                            ? Length(x - b.CenterX, y - b.CenterY) - h.Radius
                            : RoundRect(x, y, b.Left, b.Top, b.Right, b.Bottom, h.Radius);
                        open = Math.Max(open, Coverage(d));
                    }

                    Put(pixels, width, px, py, color, veil * (1f - open));
                }
            }

            return pixels;
        }

        /// <summary>
        /// The warning band across the screen: dark red (<c>ui.explainer.band</c>) brightest in the middle, darker to its ends
        /// (<c>ui.explainer.band_edge</c>), shaded at its top and bottom, with a fine light line along its top edge.
        /// </summary>
        public static byte[] ExplainerBand(int width, int height)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            Rgba mid = C.ExplainerBand.Mix(C.ExplainerBandEdge, 0.3f);
            for (int py = 0; py < height; py++)
            {
                float v = (py + 0.5f) / height;
                for (int px = 0; px < width; px++)
                {
                    float h = Math.Abs((((px + 0.5f) / width) * 2f) - 1f);
                    var c = new Color(C.ExplainerBand);
                    c.Mix(mid, Clamp01(h / 0.52f));
                    c.Mix(C.ExplainerBandEdge, Clamp01((h - 0.52f) / 0.48f));

                    // Shaded at the top and a little more at the bottom, a fine light line along the top.
                    c.Mix(C.ExplainerBandEdge, 0.43f * Clamp01(1f - (v / 0.22f)));
                    c.Mix(C.ExplainerBandEdge, 0.5f * Clamp01((v - 0.7f) / 0.3f));
                    if (py < Math.Max(1, height / 70))
                    {
                        c.Mix(C.ExplainerBand.Lighten(0.45f), 0.6f);
                    }

                    Put(pixels, width, px, py, c, 1f);
                }
            }

            return pixels;
        }
    }
}
