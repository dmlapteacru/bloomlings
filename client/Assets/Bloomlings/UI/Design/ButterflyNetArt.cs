using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Butterfly Catch's nets as the game draws them (the owner's word of 2026-12-19: "make our own interpretation of the nets";
    /// his first set's oval was seen at a slant): each net flat, seen from straight above, a glossy tube for its hoop along its
    /// outline (<see cref="ButterflyNets.Outline"/>) and a fine mesh inside it. Engine-free, deterministic, straight alpha.
    /// STUB: the real pictures come with the nets' work.
    /// </summary>
    public static class ButterflyNetArt
    {
        /// <summary>How far the picture reaches beyond the outline, in field units (the hoop's outer half and its edge).</summary>
        public const float Margin = 18f;

        /// <summary>A net's hoop colour.</summary>
        public static Rgba Hoop(NetShape shape) => C.ButterflyNetGlow;

        /// <summary>A net's picture box in field units round its centre: its outline's half extents plus <see cref="Margin"/>.</summary>
        public static (float HalfWidth, float HalfHeight) Half(NetShape shape)
        {
            float hw = 0f, hh = 0f;
            foreach ((float x, float y) in ButterflyNets.Outline(shape))
            {
                hw = Math.Max(hw, Math.Abs(x));
                hh = Math.Max(hh, Math.Abs(y));
            }

            return (hw + Margin, hh + Margin);
        }

        /// <summary>
        /// Where the handle meets the hoop on the tray's net, in field units below the net's centre (the outline's lowest point
        /// near the middle): the owner's handle stands from there.
        /// </summary>
        public static float HandleTop(NetShape shape)
        {
            float low = 0f;
            foreach ((float x, float y) in ButterflyNets.Outline(shape))
            {
                if (Math.Abs(x) < 40f)
                {
                    low = Math.Max(low, y);
                }
            }

            return low;
        }

        /// <summary>A net's picture, <paramref name="w"/> × <paramref name="h"/> pixels mapping <see cref="Half"/>'s box: the hoop and the mesh.</summary>
        public static byte[] Picture(int w, int h, NetShape shape)
        {
            var bytes = new byte[w * h * 4];
            (float hw, float hh) = Half(shape);
            IReadOnlyList<(float X, float Y)> outline = ButterflyNets.Outline(shape);
            Rgba hoop = Hoop(shape);
            float sx = w / (2f * hw), sy = h / (2f * hh);
            float tube = 12f * sx;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float fx = (x + 0.5f) / sx - hw, fy = (y + 0.5f) / sy - hh;
                    float best = float.MaxValue;
                    for (int i = 0; i < outline.Count; i++)
                    {
                        (float ax, float ay) = outline[i];
                        (float bx, float by) = outline[(i + 1) % outline.Count];
                        float vx = bx - ax, vy = by - ay;
                        float t = Math.Max(0f, Math.Min(1f, (((fx - ax) * vx) + ((fy - ay) * vy)) / Math.Max(1e-6f, (vx * vx) + (vy * vy))));
                        float dx = fx - (ax + (vx * t)), dy = fy - (ay + (vy * t));
                        best = Math.Min(best, (dx * dx) + (dy * dy));
                    }

                    float d = (float)Math.Sqrt(best) * sx;
                    int o = ((y * w) + x) * 4;
                    if (d < tube / 2f)
                    {
                        bytes[o] = hoop.R;
                        bytes[o + 1] = hoop.G;
                        bytes[o + 2] = hoop.B;
                        bytes[o + 3] = 255;
                    }
                    else if (ButterflyNets.Contains(shape, fx, fy) && ((x + y) % 24 == 0 || (x - y + 4800) % 24 == 0))
                    {
                        bytes[o] = bytes[o + 1] = bytes[o + 2] = 255;
                        bytes[o + 3] = 170;
                    }
                }
            }

            return bytes;
        }
    }
}
