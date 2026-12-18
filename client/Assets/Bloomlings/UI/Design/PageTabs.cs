using System;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The pages' tabs after the owner's mockups of 2026-12-18 (the Shop's Packs and Animations, Edit profile's Avatar, Frame,
    /// Badge and Name): a navy track in a light blue rim (<see cref="UiRaster.TabsTrack"/>), the chosen tab a glossy yellow pill
    /// in it with its label in brown, the others' labels white on the navy. No icons.
    /// </summary>
    public static class PageTabs
    {
        /// <summary>The chosen tab's pill (<c>ui.tabs.pill*</c>), raised and glossy like the green buttons.</summary>
        public static readonly ColorSet Pill = new ColorSet("ui.tabs.pill", C.TabsPill, C.TabsPillTop, C.TabsPillLip, C.TabsPillLine);
        public static readonly TypeStyle Label = new TypeStyle("type.shop.tab", 46, true, false, 0, 18);
        /// <summary>The chosen tab's label: brown, no outline.</summary>
        public static TextLook On => TextLook.Plain(C.TabsLabelOn);
        /// <summary>The other tabs' labels: white with a faint navy outline.</summary>
        public static TextLook Off => new TextLook(Rgba.White, Rgba.White, C.TabsTrackDeep, 0.05f, 0f, 0f);
        /// <summary>The track's rim in a share of its height.</summary>
        public const float RimShare = 0.075f;

        /// <summary>Tab <paramref name="index"/> of <paramref name="count"/>: an equal part of the track inside its rim.</summary>
        public static Box Segment(Box track, int index, int count)
        {
            float inset = track.Height * RimShare;
            float width = (track.Width - inset * 2f) / Math.Max(1, count);
            float left = track.Left + inset + width * index;
            return new Box(left, track.Top + inset, left + width, track.Bottom - inset);
        }

        /// <summary>The chosen tab's pill in its segment, a hair inside the track's rim.</summary>
        public static Box PillBox(Box segment) => segment.Inset(segment.Height * 0.04f);

        /// <summary>The label's box in a segment.</summary>
        public static Box LabelBox(Box segment) => Box.FromCenter(segment.CenterX, segment.CenterY - segment.Height * 0.03f, segment.Width * 0.86f, segment.Height * 0.62f);
    }

    public static partial class UiRaster
    {
        /// <summary>
        /// The pages' tab track (<see cref="PageTabs"/>): a pill in a light blue rim (<c>ui.tabs.track_rim</c>, lighter at the
        /// top), inside it the navy (<c>ui.tabs.track</c>) darker under the rim's top (<c>ui.tabs.track_deep</c>), as if pressed
        /// into the page. Straight alpha.
        /// </summary>
        public static byte[] TabsTrack(int width, int height)
        {
            var pixels = new byte[width * height * 4];
            float r = height * 0.5f, rim = Math.Max(1.5f, height * PageTabs.RimShare);
            for (int y = 0; y < height; y++) for (int x = 0; x < width; x++)
            {
                float red = 0, green = 0, blue = 0, alpha = 0;
                for (int sy = 0; sy < 2; sy++) for (int sx = 0; sx < 2; sx++)
                {
                    float px = x + 0.25f + sx * 0.5f, py = y + 0.25f + sy * 0.5f;
                    float qx = Math.Max(0, Math.Abs(px - width * 0.5f) - (width * 0.5f - r));
                    float d = (float)Math.Sqrt(qx * qx + (py - r) * (py - r)) - r;
                    float cover = Math.Max(0, Math.Min(1, 0.5f - d));
                    if (cover <= 0) continue;
                    float v = py / height;
                    Rgba color;
                    if (-d < rim) color = C.TabsTrackRim.Lighten(0.25f * (1 - v)).Darken(0.18f * v);
                    else
                    {
                        float inner = (-d - rim) / Math.Max(1f, r - rim);
                        color = C.TabsTrack.Mix(C.TabsTrackDeep, 0.65f * (float)Math.Exp(-((py - rim) / (height * 0.16f))) * (1 - 0.3f * inner));
                        color = color.Mix(C.TabsTrackDeep, 0.35f * Math.Max(0, 1 - (-d - rim) / (rim * 1.4f)));
                    }
                    red += color.R * cover; green += color.G * cover; blue += color.B * cover; alpha += cover;
                }
                int i = (y * width + x) * 4;
                if (alpha > 0.001f) { pixels[i] = (byte)(red / alpha); pixels[i + 1] = (byte)(green / alpha); pixels[i + 2] = (byte)(blue / alpha); }
                pixels[i + 3] = (byte)(255 * alpha * 0.25f);
            }
            return pixels;
        }
    }
}
