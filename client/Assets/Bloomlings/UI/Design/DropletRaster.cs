using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>Droplet Drop's own drawn pictures: the soft light behind a pot (part of <see cref="UiRaster"/>: engine-free, the same bytes every time).</summary>
    public static partial class UiRaster
    {
        /// <summary>The cache keys of the light behind the 50 and the pot that pays (gold), and behind any other pot and where points land on the bar (water).</summary>
        public const string DropletGoldKey = "ui.minigame.droplet.pot/light.gold", DropletWaterKey = "ui.minigame.droplet.pot/light.water";

        /// <summary>
        /// A soft round light in <paramref name="width"/> × <paramref name="height"/>: <paramref name="core"/> in its middle going over to
        /// <paramref name="color"/> and smoothly to nothing well before its rim, so that no edge of it is ever seen.
        /// </summary>
        public static byte[] DropletLight(int width, int height, Rgba core, Rgba color)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            for (int py = 0; py < height; py++)
            {
                for (int px = 0; px < width; px++)
                {
                    float d = Length(((px + 0.5f) / width * 2f) - 1f, ((py + 0.5f) / height * 2f) - 1f);
                    if (d >= 1f)
                    {
                        continue;
                    }

                    float fall = 1f - d, alpha = fall * fall * (3f - (2f * fall));
                    var c = new Color(color);
                    c.Mix(core, Clamp01(1f - (d / 0.55f)));
                    Put(pixels, width, px, py, c, alpha);
                }
            }

            return pixels;
        }
    }
}
