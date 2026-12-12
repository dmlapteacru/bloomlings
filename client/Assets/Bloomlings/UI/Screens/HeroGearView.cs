using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Variants;
using UnityEngine;
using UnityEngine.UI;

namespace Bloomlings.Client.UI.Screens
{
    /// <summary>
    /// A hero's stock picture (<see cref="StockHeroArt"/>), loaded once and shared. Heroes have no outfits since the 3D
    /// Wardrobe was removed (the owner, 2026-12-09; archive/wardrobe-3d/).
    /// </summary>
    public sealed class HeroGearView
    {
        private static readonly Dictionary<string, Sprite?> Pictures = new Dictionary<string, Sprite?>();
        private readonly Image _part;
        private Family _family;
        private bool _towardLotus;
        public RectTransform Rect { get; }
        private static readonly Box Cell = new Box(0, 0, HeroMotion.CellWidth, HeroMotion.CellHeight);
        private HeroGearView(Transform parent)
        {
            Rect = UiFactory.CreateRect("HeroGear", parent);
            UiFactory.Stretch(Rect);
            _part = UiFactory.CreateImage("Layer0", Rect, null, Color.white);
            _part.raycastTarget = false;
            _part.preserveAspect = false;
        }
        public static HeroGearView Create(Transform parent) => new HeroGearView(parent);
        public static Sprite? Picture(string name)
        {
            if (!Pictures.TryGetValue(name, out Sprite? sprite))
            {
                sprite = Resources.Load<Sprite>(HeroMotion.Folder + "/" + name);
                Pictures[name] = sprite;
            }
            return sprite;
        }
        /// <summary>Shows the family's stock hero, turned toward Home's middle when <paramref name="towardLotus"/>.</summary>
        public void Show(Family family, bool towardLotus = false)
        {
            _family = family;
            _towardLotus = towardLotus;
            _part.sprite = Picture(Frame.Name);
            Place(Cell);
        }
        /// <summary>
        /// Draws the hero as one flat silhouette in <paramref name="color"/> with <paramref name="material"/> (a shader that keeps
        /// only the picture's alpha, the round heroes' colour glow; the owner, 2026-11-04).
        /// </summary>
        public void Silhouette(Material material, Color color)
        {
            _part.material = material;
            _part.color = color;
        }

        private HeroFrame Frame => StockHeroArt.Of(_family, _towardLotus);
        public void Tick(HeroPose pose) => Place(StockHeroArt.PoseCell(Cell, pose, _family));
        private void Place(Box cell)
        {
            Box box = HeroMotion.PictureBox(cell, Frame);
            UiFactory.Place(_part.rectTransform, box.Left / Cell.Width, 1 - box.Bottom / Cell.Height,
                box.Right / Cell.Width, 1 - box.Top / Cell.Height);
        }
    }
}
