using System;
using System.Collections.Generic;
using Bloomlings.Client.Art;
using Bloomlings.Client.Meta.Wardrobe;
using Bloomlings.Client.UI;
using Bloomlings.Client.UI.Design;
using Bloomlings.Client.UI.Screens;
using Bloomlings.Core.Rounds;
using Bloomlings.Core.Variants;
using UnityEngine;
using UnityEngine.UI;

namespace Bloomlings.Client.Gameplay.Workers
{
    /// <summary>
    /// A Bloomling drawn from a generated picture (spec 004): a variant's 2D character on the board, or a family's 3D
    /// hero on the meta screens in its stock look (<see cref="StockHeroArt"/>; heroes wear no outfits since the 3D
    /// Wardrobe was removed on 2026-12-09). Without the picture it draws the spec 002 family silhouette (FR-021). Used by
    /// the workers, the win cheer, Home and the profile.
    /// </summary>
    public sealed class BloomlingFigure
    {
        private readonly RectTransform _root;
        private readonly Image _body;
        private readonly AspectRatioFitter _fitter;
        private readonly Image _tintMask;
        private readonly Image _tint;
        private HeroGearView? _gear;

        private BloomlingFigure(RectTransform root)
        {
            _root = root;
            _body = UiFactory.CreateImage("Picture", root, null, Color.white);
            _body.preserveAspect = true;
            UiFactory.Stretch(_body.rectTransform);
            _fitter = _body.gameObject.AddComponent<AspectRatioFitter>();
            _fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            _fitter.aspectRatio = 1f;

            // A walker's flat colour sits under a mask in the picture's shape, so it stays on the character.
            _tintMask = UiFactory.CreateImage("TintMask", _body.transform, null, Color.white);
            _tintMask.preserveAspect = true;
            _tintMask.raycastTarget = false;
            UiFactory.Stretch(_tintMask.rectTransform);
            Mask mask = _tintMask.gameObject.AddComponent<Mask>();
            mask.showMaskGraphic = false;
            _tint = UiFactory.CreateImage("Tint", _tintMask.transform, null, Color.white);
            _tint.raycastTarget = false;
            UiFactory.Stretch(_tint.rectTransform);
            _tintMask.gameObject.SetActive(false);
        }

        /// <summary>The picture (it keeps the picture's aspect inside <see cref="Rect"/>).</summary>
        public Image Body => _body;

        /// <summary>The rect callers place and move; the picture fits inside it.</summary>
        public RectTransform Rect => _root;

        public static BloomlingFigure Create(string name, Transform parent) => new BloomlingFigure(UiFactory.CreateRect(name, parent));

        /// <summary>A variant's 2D character (square), happy.</summary>
        public void ShowCharacter(VariantId variant)
        {
            Sprite? picture = CharacterSprites.Character(variant, CharacterMood.Happy);
            bool known = VariantCatalog.Default.TryGet(variant, out VariantInfo info);
            Family family = known ? info.Family : Family.Sprig;
            Color color = known && ColorUtility.TryParseHtmlString(info.ColorHex, out Color parsed) ? parsed : Color.gray;
            Show(picture, family, color, 1f);
        }

        /// <summary>
        /// A walker of the Shop's previews, drawn as a level's are in its variant's colour (the playtest's
        /// <c>Visuals.CatalogWalker</c>); without that picture, the variant's character.
        /// </summary>
        public void ShowCatalogWalker(VariantId variant)
        {
            Sprite? picture = CharacterSprites.Get(CharacterArt.WalkerPicture(variant));
            if (picture == null)
            {
                ShowCharacter(variant);
                return;
            }

            VariantInfo info = VariantCatalog.Default.Get(variant);
            Show(picture, info.Family, UiTheme.Of(Rgba.FromHex(info.ColorHex)), 1f);
        }

        /// <summary>How strongly a walker's picture takes its material's colour (the playtest's <c>Visuals.WalkerTint</c>).</summary>
        public const float WalkerTint = 0.55f;

        /// <summary>
        /// A round level's walker in its cube's colour (the owner, 2026-10-31; the playtest's <c>Visuals.Walker</c>): its
        /// family's character drawn with the material's colour as its body (<see cref="CharacterArt.WalkerPicture"/>), with no
        /// tint over it; without the picture, <see cref="ShowWalker(Family, Rgba)"/>.
        /// </summary>
        public void ShowWalker(RoundMaterial material)
        {
            Sprite? picture = CharacterSprites.Get(CharacterArt.WalkerPicture(material));
            if (picture == null)
            {
                ShowWalker(material.Family, RoundLook.ColorOf(material));
                return;
            }

            Show(picture, material.Family, UiTheme.Of(RoundLook.ColorOf(material)), 1f);
        }

        /// <summary>
        /// A round level's walker (spec 006 FR-048, the playtest's <c>Visuals.Walker</c>): the hero of
        /// <paramref name="family"/> (its 2D character, happy) tinted in <paramref name="tint"/>, the material's colour, at
        /// <see cref="WalkerTint"/>: the picture masks a flat fill of the colour laid over it. Without the picture, the family
        /// body in the colour.
        /// </summary>
        public void ShowWalker(Family family, Rgba tint)
        {
            VariantId hero = RoundLook.WalkerVariant(family);
            Sprite? picture = CharacterSprites.Character(hero, CharacterMood.Happy);
            Show(picture, family, UiTheme.Of(tint), 1f);
            if (picture != null)
            {
                _tint.sprite = null;
                _tint.color = UiTheme.Of(tint.WithAlpha(WalkerTint));
                _tintMask.gameObject.SetActive(true);
            }
        }

        /// <summary>
        /// A family's 3D hero (meta screens only; size the rect to 512:576) in its stock look (<see cref="HeroGearView"/>).
        /// Without the picture, the family body in its family's color, a little smaller (the playtest's fallback).
        /// </summary>
        public void ShowHero(Family family)
        {
            Sprite? picture = CharacterSprites.Hero(family, false);
            Show(picture, family, HeroColor(family), (float)CharacterArt.HeroHeight / CharacterArt.HeroWidth, hero: true);
            _gear ??= HeroGearView.Create(_body.transform);
            _gear.Rect.SetAsFirstSibling();
            _gear.Rect.gameObject.SetActive(true);
            _gear.Show(family);
            _body.enabled = false;
        }

        /// <summary>A profile item's tint (its catalog colour), white when it has none.</summary>
        public static Color Tint(CosmeticItem item) => ColorUtility.TryParseHtmlString(item.Tint, out Color color) ? color : Color.white;

        /// <summary>A family's color: its first variant's (Leaf, Flower, Water, Wood), the hero's fallback silhouette.</summary>
        public static Color HeroColor(Family family)
        {
            VariantId variant = family switch
            {
                Family.Bloom => VariantId.Flower,
                Family.Drop => VariantId.Water,
                Family.Twig => VariantId.Wood,
                _ => VariantId.Leaf,
            };
            return UiTheme.Of(Rgba.FromHex(VariantCatalog.Default.Get(variant).ColorHex));
        }

        private void Show(Sprite? picture, Family family, Color fallbackColor, float aspect, bool hero = false)
        {
            _body.enabled = true;
            if (_gear != null) _gear.Rect.gameObject.SetActive(false);
            _tintMask.gameObject.SetActive(false);
            _fitter.aspectRatio = picture != null ? 1f / aspect : 1f;
            if (picture != null)
            {
                _body.sprite = picture;
                _body.color = Color.white;
                _tintMask.sprite = picture;
                _body.rectTransform.localScale = Vector3.one;
            }
            else
            {
                // FR-021: the spec 002 family body in the variant color; a hero's is inset 12% of its width on each side.
                _body.sprite = ProceduralSprites.Silhouette(family);
                _body.color = fallbackColor;
                _tintMask.sprite = _body.sprite;
                _body.rectTransform.localScale = Vector3.one * (hero ? 0.76f : 1f);
            }
        }
    }
}
