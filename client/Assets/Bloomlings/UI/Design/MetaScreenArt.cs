using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Original RGBA art; Unity, Skia and Android crop the same atlas coordinates at runtime. The Wardrobe's stage and hats
    /// atlas were archived with the 3D Wardrobe (2026-12-09, <c>archive/wardrobe-3d/</c>).
    /// </summary>
    public static class MetaScreenArt
    {
        public const string Podium = "shop/meta-leaderboard-podium-v1";
        public const string Shelf = "shop/meta-shelf";
        public const string Plank = "shop/meta-plank";
        public const string Base = "shop/meta-base";
        public const string Tag = "shop/meta-tag";
        public static bool Is(string name) => name.StartsWith("shop/meta-", StringComparison.Ordinal);
        public static string Resource(string name) => name == Podium ? name.Substring(5) : "meta-shelf-atlas-v1";
        public static (int Left, int Top, int Width, int Height) Crop(string name, int w, int h)
        {
            // Crops leave original RGBA source pixels unchanged.
            Box b = name switch
            {
                Shelf => new Box(40f/1774,133f/887,915f/1774,483f/887),
                Plank => new Box(955f/1774,208f/887,1730f/1774,393f/887),
                Base => new Box(160f/1774,588f/887,778f/1774,781f/887),
                Tag => new Box(1056f/1774,645f/887,1633f/1774,781f/887),
                _ => new Box(0, 0, 1, 1),
            };
            return ((int)(b.Left*w), (int)(b.Top*h), Math.Max(1,(int)(b.Width*w)), Math.Max(1,(int)(b.Height*h)));
        }
        public static (float X, float Y) Borders(string name) => name == Plank || name == Tag ? (.16f, .30f) : (0, 0);
    }
}
