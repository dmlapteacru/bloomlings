using System;
using System.Collections.Generic;
using Bloomlings.Core.Variants;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The bud's look drawn by the kit's raster (<see cref="VectorRaster"/>) for a painter that has no Skia (the phone, Unity):
    /// Bloom is drawn into the picture from his stock frame's pixels (decoded by the host, <see cref="RgbaImage"/>), his contact
    /// shadow from <see cref="UiRaster.SoftOval"/>; the counter's number is the host's text, so the picture is split where it
    /// goes: <see cref="Under"/> holds what lies under the number, the raster what goes over it (only plain draws: the two and
    /// the number between them compose exactly as the look drawn in one go).
    /// </summary>
    public sealed class BudRasterOverlay : IBudOverlay
    {
        private static readonly Dictionary<long, RgbaImage> Shadows = new Dictionary<long, RgbaImage>();

        private readonly VectorRaster _raster;
        private readonly RgbaImage? _bloom;

        public BudRasterOverlay(VectorRaster raster, RgbaImage? bloom)
        {
            _raster = raster;
            _bloom = bloom;
        }

        /// <summary>What lies under the counter's number (straight RGBA, the raster's size), or null when no number was drawn.</summary>
        public byte[]? Under { get; private set; }

        /// <summary>Where the number goes, which number and at what alpha, or null when none was drawn.</summary>
        public (Box Box, int Left, float Alpha)? NumberAt { get; private set; }

        public void Number(Box box, int left, float alpha)
        {
            Under = _raster.ToRgba();
            _raster.Clear();
            NumberAt = (box, left, alpha);
        }

        public void Hero(Box shadow, Box hero, float alpha)
        {
            RgbaImage oval = Shadow(UiRaster.Quantize(shadow.Width), UiRaster.Quantize(shadow.Height));
            _raster.DrawImage(oval, shadow.Left, shadow.Top, shadow.Right, shadow.Bottom, alpha, false);
            if (_bloom == null)
            {
                return;
            }

            Box picture = CharacterArt.FitBox(HeroMotion.PictureBox(HeroMotion.Cell(hero), StockHeroArt.Front(Family.Bloom)), _bloom.Width, _bloom.Height);
            _raster.DrawImage(_bloom, picture.Left, picture.Top, picture.Right, picture.Bottom, alpha, true);
        }

        /// <summary>The name of Bloom's stock frame the host decodes for <see cref="BudRasterOverlay"/>.</summary>
        public static string BloomFrame => StockHeroArt.Front(Family.Bloom).Name;

        private static RgbaImage Shadow(int w, int h)
        {
            long key = ((long)w << 32) | (uint)h;
            lock (Shadows)
            {
                if (!Shadows.TryGetValue(key, out RgbaImage? image))
                {
                    image = new RgbaImage(w, h, UiRaster.SoftOval(w, h), false);
                    Shadows[key] = image;
                }

                return image;
            }
        }
    }
}
