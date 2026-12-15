using System;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Home's progress bar (the owner's word of 2026-12-14: "not on a wooden plank, a thick outline instead, like a channel,
    /// and the green bar volumetric"): its channel and its fill, engine-free pictures lit from above, straight alpha.
    /// </summary>
    public static partial class UiRaster
    {
        /// <summary>The channel's dark outline, a share of its height.</summary>
        public const float ProgressOutlineShare = 0.075f;

        /// <summary>The channel's cream rim inside the outline, a share of its height.</summary>
        public const float ProgressRimShare = 0.16f;

        /// <summary>The fill's box inside a channel of <paramref name="channel"/>: the outline and the rim taken off all round.</summary>
        public static Box ProgressWell(Box channel)
        {
            float inset = channel.Height * (ProgressOutlineShare + ProgressRimShare);
            return channel.Inset(inset);
        }

        /// <summary>
        /// The channel: a capsule in a dark brown outline (<c>wood.line</c>), a thick cream rim (<c>cream.*</c>) lighter at
        /// its top, and the channel itself pressed in, dark (<c>ui.progress.channel</c>) with a shadow under its top edge.
        /// </summary>
        public static byte[] ProgressChannel(int width, int height)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float rr = height / 2f;
            float outline = height * ProgressOutlineShare, rim = height * ProgressRimShare;
            float inner = outline + rim, innerR = Math.Max(1f, rr - inner);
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

                    float v = y / height;
                    var col = new Color(C.WoodLine);
                    // The cream rim, lit from above.
                    float rimIn = Coverage(d + outline);
                    if (rimIn > 0f)
                    {
                        var cream = new Color(C.CreamFace);
                        cream.Mix(C.CreamTop, Clamp01((0.45f - v) * 2.4f));
                        cream.Mix(C.CreamLip, Clamp01((v - 0.55f) * 2.2f));
                        col.Mix(cream.ToRgba(), rimIn);
                    }

                    // The channel, pressed in: darker under its top edge, a faint light on its bottom edge.
                    float dc = RoundRect(x, y, inner, inner, width - inner, height - inner, innerR);
                    float well = Coverage(dc);
                    if (well > 0f)
                    {
                        float depth = -dc / Math.Max(1f, innerR);
                        float vi = (y - inner) / Math.Max(1f, height - (2f * inner));
                        var ch = new Color(C.ProgressChannel);
                        ch.Mix(C.WoodLine, 0.55f * Clamp01((0.42f - vi) * 2.4f));
                        ch.Mix(C.WoodLine, 0.35f * Clamp01(1f - (depth / 0.18f)));
                        ch.Mix(C.CreamLip, 0.22f * Clamp01((vi - 0.78f) * 4.5f) * Clamp01(1f - (depth / 0.3f)));
                        col.Mix(ch.ToRgba(), well);
                    }

                    // A thin dark line where the rim meets the channel.
                    col.Mix(C.WoodLine, 0.55f * Clamp01(1f - (Math.Abs(dc) / Math.Max(1f, height * 0.025f))));
                    Put(pixels, width, px, py, col, body);
                }
            }

            return pixels;
        }

        /// <summary>
        /// The fill: a glossy capsule tube, lime at its top (<c>ui.progress.fill_top</c>), green in its middle
        /// (<c>ui.progress.fill</c>) and deep at its bottom (<c>ui.progress.fill_deep</c>), with a long white highlight
        /// along its upper third, a darker lip under its bottom and a thin deep outline.
        /// </summary>
        public static byte[] ProgressFill(int width, int height) => ProgressFill(width, height, ProgressTints.Green);

        /// <summary>
        /// The fill in <paramref name="tint"/> (<see cref="ProgressTints"/>, the owner's word of 2026-12-15: "bars of different
        /// colours"): lit the same as the green, its top colour over its upper half, its deep one under its lower.
        /// </summary>
        public static byte[] ProgressFill(int width, int height, ProgressTint tint)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float rr = height / 2f;
            float line = Math.Max(1f, height * 0.06f);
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

                    float v = y / height;
                    var col = new Color(tint.Fill);
                    col.Mix(tint.Top, Clamp01((0.5f - v) * 2.2f));
                    col.Mix(tint.Deep, Clamp01((v - 0.55f) * 2.4f));
                    // The long highlight along the upper third, softened at its ends and edges.
                    float hl = RoundRect(x, y, height * 0.32f, height * 0.13f, width - (height * 0.32f), height * 0.36f, height * 0.12f);
                    col.Mix(Rgba.White, 0.55f * Clamp01(0.5f - (hl / Math.Max(1f, height * 0.07f))));
                    // A small gloss dot near the left end.
                    float dot = Length(x - (height * 0.42f), y - (height * 0.3f)) - (height * 0.07f);
                    col.Mix(Rgba.White, 0.75f * Clamp01(0.5f - dot));
                    // The thin deep outline.
                    col.Mix(tint.Deep.Darken(0.25f), Clamp01(1f - ((-d) / line)));
                    Put(pixels, width, px, py, col, body);
                }
            }

            return pixels;
        }
        /// <summary>
        /// The count's plaque over a progress bar's top (the owner's word of 2026-12-15: "a progress plaque instead of the
        /// numbers on the bar", after the reference game's "Stage 4/20"): a tab with round top corners and flatter bottom ones
        /// in the channel's dark outline (<c>wood.line</c>) round a cream face lit from above (<c>cream.*</c>), a thin light line
        /// under its top edge and a soft shade along its bottom, which tucks under the channel.
        /// </summary>
        public static byte[] ProgressPlaque(int width, int height)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            float top = height * 0.48f, low = height * 0.22f;
            float outline = Math.Max(1.5f, height * 0.09f);
            for (int py = 0; py < height; py++)
            {
                for (int px = 0; px < width; px++)
                {
                    float x = px + 0.5f, y = py + 0.5f;
                    float r = y < height / 2f ? top : low;
                    float d = RoundRect(x, y, 0.5f, 0.5f, width - 0.5f, height - 0.5f, r);
                    float body = Coverage(d);
                    if (body <= 0f)
                    {
                        continue;
                    }

                    float v = y / height;
                    var col = new Color(C.WoodLine);
                    float face = Coverage(d + outline);
                    if (face > 0f)
                    {
                        var cream = new Color(C.CreamFace);
                        cream.Mix(C.CreamTop, Clamp01((0.5f - v) * 2.2f));
                        cream.Mix(C.CreamLip, Clamp01((v - 0.6f) * 2.6f));
                        // The thin light line under the top edge, and the shade along the bottom.
                        float inner = -(d + outline);
                        cream.Mix(Rgba.White, 0.45f * Clamp01(1f - (inner / Math.Max(1f, height * 0.05f))) * Clamp01((0.45f - v) * 3f));
                        cream.Mix(C.WoodLine, 0.18f * Clamp01((v - 0.72f) * 4f));
                        col.Mix(cream.ToRgba(), face);
                    }

                    Put(pixels, width, px, py, col, body);
                }
            }

            return pixels;
        }
    }
}
