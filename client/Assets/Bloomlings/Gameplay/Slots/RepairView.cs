using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Client.Art;
using Bloomlings.Client.Gameplay.Rounds;
using Bloomlings.Client.UI;
using Bloomlings.Client.UI.Design;
using Bloomlings.Client.UI.Screens;
using Bloomlings.Core.Rounds;
using Bloomlings.Core.Variants;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.Gameplay.Slots
{
    /// <summary>
    /// Twig's repair of the fifth place in the Unity client (17 §8 «Twig Ремонт пятого места», spec 006 FR-071; the owner's look
    /// B of 2026-12-13; the playtest's <c>Kit.RepairPlace</c> and <c>Kit.RepairOver</c>), drawn from the kit's
    /// <see cref="RepairLook"/> on a full-screen layer over the places: the broken place's plate dimmed under two crossed planks
    /// with nails, the tag on its nail in their crossing (the pods' cube with the count still to go, swaying and popping), the
    /// counted cubes' sparks flying to it; at the repair Twig in his stock look hops in, two taps of his hammer with chips, the
    /// planks pop off with dust, a glow, and he steps aside. Placed in screen pixels. Presentation only.
    /// </summary>
    public sealed class RepairView
    {
        private readonly RectTransform _root;
        private readonly SlotPlateView _plate;
        private readonly Image _veil;
        private readonly Image[] _planks = new Image[2];
        private readonly CanvasGroup[] _plankGroups = new CanvasGroup[2];
        private readonly List<Box> _sparkBoxes = new List<Box>();
        private readonly Image[][] _nails = new Image[2][];
        private readonly List<Image> _dust = new List<Image>();
        private readonly Image _glow;
        private readonly List<Image> _sparks = new List<Image>();
        private readonly RectTransform _tag;
        private readonly CanvasGroup _tagGroup;
        private readonly Image _string0;
        private readonly Image _string1;
        private readonly Image _cube;
        private readonly TextMeshProUGUI _count;
        private readonly Image _nail;
        private readonly Image _nailHead;
        private readonly CanvasGroup _hero;
        private readonly Image _shadow;
        private readonly RectTransform _heroCell;
        private readonly RectTransform _hammer;
        private readonly CanvasGroup _hammerGroup;
        private readonly Image _handle;
        private readonly Image _handleFace;
        private readonly Image _head;
        private readonly Image _headFace;
        private readonly List<Image> _chips = new List<Image>();
        private readonly List<ShutterBit> _bits = new List<ShutterBit>();
        private readonly List<(float X, float Y, float R)> _crumbs = new List<(float X, float Y, float R)>();
        private readonly Dictionary<Image, (string Key, int W, int H)> _shown = new Dictionary<Image, (string Key, int W, int H)>();
        private int _left = -1;
        private int _cubeKey = -1;

        private RepairView(RectTransform layer)
        {
            _root = UiFactory.Stretch(UiFactory.CreateRect("Repair", layer));
            _plate = UiKit.SlotPlate("BrokenPlace", _root);
            _veil = UiKit.RoundRect("Veil", _root, UiTheme.Of(C.WoodDarkLine), b => RepairLook.Radius(b));
            _veil.raycastTarget = false;
            for (int k = 0; k < 2; k++)
            {
                _planks[k] = NewImage("Plank", _root);
                _plankGroups[k] = _planks[k].gameObject.AddComponent<CanvasGroup>();
                _plankGroups[k].blocksRaycasts = false;
                _nails[k] = new[] { Disc("Nail", _planks[k].transform), Disc("Nail", _planks[k].transform), Disc("NailHole", _planks[k].transform), Disc("NailHole", _planks[k].transform) };
            }

            _glow = UiKit.RoundRect("Glow", _root, Color.white, b => RepairLook.Radius(b));
            _glow.raycastTarget = false;
            _tag = UiFactory.CreateRect("Tag", _root);
            _tagGroup = _tag.gameObject.AddComponent<CanvasGroup>();
            _tagGroup.blocksRaycasts = false;
            _string0 = Bar("String", _tag);
            _string1 = Bar("String", _tag);
            _cube = NewImage("TagCube", _tag);
            _count = UiKit.KitLabel("Count", _tag, string.Empty, GameplaySkin.PodCount, PodChip.CubeCountLook(false));
            _count.raycastTarget = false;
            _nail = Disc("TagNail", _root);
            _nailHead = Disc("TagNailHead", _root);
            RectTransform hero = UiFactory.Stretch(UiFactory.CreateRect("Twig", _root));
            _hero = hero.gameObject.AddComponent<CanvasGroup>();
            _hero.blocksRaycasts = false;
            _shadow = NewImage("Shadow", hero);
            PictureFit.On(_shadow, (w, h) => RoundSprites.SoftOval(w, h));
            _heroCell = UiFactory.CreateRect("Hero", hero);
            HeroGearView.Create(_heroCell).Show(Family.Twig);
            _hammer = UiFactory.CreateRect("Hammer", _root);
            _hammerGroup = _hammer.gameObject.AddComponent<CanvasGroup>();
            _hammerGroup.blocksRaycasts = false;
            _handle = UiKit.RoundRect("Handle", _hammer, UiTheme.Of(C.WoodDarkLine), b => Mathf.Min(b.Width, b.Height) / 2f);
            _handleFace = UiKit.RoundRect("HandleFace", _hammer, UiTheme.Of(C.WoodDark), b => Mathf.Min(b.Width, b.Height) / 2f);
            _head = UiKit.RoundRect("Head", _hammer, UiTheme.Of(C.WoodDarkLine), b => Mathf.Min(b.Width, b.Height) * 0.2f);
            _headFace = UiKit.RoundRect("HeadFace", _hammer, UiTheme.Of(C.StoneFace.Mix(C.StoneLine, 0.35f)), b => Mathf.Min(b.Width, b.Height) * 0.2f);
            foreach (Image image in new[] { _handle, _handleFace, _head, _headFace })
            {
                image.raycastTarget = false;
            }

            _root.gameObject.SetActive(false);
        }

        /// <summary>A repair view on a full-screen <paramref name="layer"/>.</summary>
        public static RepairView Create(RectTransform layer) => new RepairView(layer);

        /// <summary>Hides it (no repair on the level, or it has played).</summary>
        public void Hide() => _root.gameObject.SetActive(false);

        /// <summary>
        /// Shows the repair of <paramref name="core"/>'s level over the place <paramref name="plate"/> (screen pixels), the board
        /// at <paramref name="board"/> for the sparks; hides it once the repair has played.
        /// </summary>
        public void Show(RoundLevelCore core, Box plate, RoundBoardLayout board, float seconds)
        {
            RoundAnimator a = core.Animator;
            int place = a.RepairPlace;
            if (place < 0 || a.Level.Repair == null)
            {
                Hide();
                return;
            }

            RepairLook.Sparks(a, plate, board, _sparkBoxes);
            bool boarded = !(place < a.PlaceCount && a.PodIn(place) >= 0);
            Show(plate, UiKit.ScreenBox(), RoundMaterial.Of(a.Level.Repair.Code), a.RepairLeft, RepairLook.SinceCount(a), RepairLook.Progress(a.RepairSince()), seconds, core.Symbols, boarded, _sparkBoxes);
        }

        /// <summary>
        /// Shows the place <paramref name="plate"/> (pixels, in a parent whose box is <paramref name="screen"/>) boarded up
        /// (<paramref name="boarded"/>: false once a pod stands in the repaired place) with the tag of <paramref name="material"/>
        /// showing <paramref name="left"/>, <paramref name="sinceCount"/> seconds after a counted cube, at <paramref name="q"/> of the
        /// repair (-1 before it), the <paramref name="sparks"/> flying to the tag; the introduction card's loop uses it too.
        /// </summary>
        public void Show(Box plate, Box screen, RoundMaterial material, int left, float sinceCount, float q, float seconds, bool symbols, bool boarded, IReadOnlyList<Box> sparks)
        {
            _root.gameObject.SetActive(true);
            Rgba color = RoundLook.ColorOf(material);

            // The plate, its veil, the planks with their nails, the dust and the glow; none once a pod has come to the repaired place.
            _plate.gameObject.SetActive(boarded);
            _veil.gameObject.SetActive(boarded);
            UiKit.PlaceBox((RectTransform)_plate.transform, plate, screen);
            _plate.Show(SlotPlateState.Empty);
            float veil = RepairLook.Veil(q);
            UiKit.PlaceBox(_veil.rectTransform, plate, screen);
            _veil.color = new Color(_veil.color.r, _veil.color.g, _veil.color.b, veil);
            float off = boarded ? RepairLook.PlanksOff(q) : 1f;
            float nail = RepairLook.PlankNail(plate);
            for (int k = 0; k < 2; k++)
            {
                RepairPlank plank = RepairLook.Plank(plate, k, off);
                Image image = _planks[k];
                image.gameObject.SetActive(plank.Alpha > 0f);
                if (plank.Alpha <= 0f)
                {
                    continue;
                }

                int seed = plank.Seed;
                Picture(image, plank.Box, screen, RepairLook.PlankKey(seed), (w, h) => RepairLook.PlankPicture(w, h, seed));
                image.rectTransform.localEulerAngles = new Vector3(0f, 0f, -plank.Degrees);
                _plankGroups[k].alpha = plank.Alpha;
                for (int i = 0; i < 2; i++)
                {
                    float x = plank.Box.CenterX + (RepairLook.NailsAlong[i] * plank.Box.Width);
                    UiKit.PlaceBox(_nails[k][i].rectTransform, Box.FromCenter(x, plank.Box.CenterY, nail * 2f, nail * 2f), plank.Box);
                    _nails[k][i].color = UiTheme.Of(new Rgba(205, 200, 190));
                    UiKit.PlaceBox(_nails[k][i + 2].rectTransform, Box.FromCenter(x, plank.Box.CenterY, nail, nail), plank.Box);
                    _nails[k][i + 2].color = UiTheme.Of(C.WoodDarkLine.WithAlpha(0.7f));
                }
            }

            RepairLook.Dust(plate, off, _bits);
            Pool(_dust, _bits.Count, "Dust", (image, i) =>
            {
                Picture(image, _bits[i].Box, screen, UiRaster.ShutterDustKey, (w, h) => UiRaster.ShutterDust(Math.Min(w, h)));
                image.color = new Color(1f, 1f, 1f, _bits[i].Alpha);
            });
            float g = RepairLook.Glow(q);
            _glow.gameObject.SetActive(g > 0f);
            if (g > 0f)
            {
                UiKit.PlaceBox(_glow.rectTransform, plate.Inset(-Math.Min(plate.Width, plate.Height) * 0.04f * g), screen);
                _glow.color = new Color(1f, 1f, 1f, 0.45f * g);
            }

            // The counted cubes' sparks flying to the tag.
            Pool(_sparks, sparks.Count, "Spark", (image, i) =>
                Picture(image, sparks[i], screen, RepairLook.SparkKey(material.Code), (w, h) => UiRaster.ShutterSpark(Math.Min(w, h), color)));
            ShowTag(plate, screen, material, left, sinceCount, q, seconds, symbols);
            ShowTwig(plate, screen, q);
        }

        private void ShowTag(Box plate, Box screen, RoundMaterial material, int left, float sinceCount, float q, float seconds, bool symbols)
        {
            float fade = RepairLook.TagAlpha(q);
            bool on = fade > 0f;
            _tag.gameObject.SetActive(on);
            _nail.gameObject.SetActive(on);
            _nailHead.gameObject.SetActive(on);
            if (!on)
            {
                return;
            }

            (float nx, float ny) = RepairLook.Nail(plate);
            Box rest = RepairLook.Tag(plate);
            float reach = Math.Max(rest.Bottom - ny, rest.Width) * 1.6f;
            Box holder = Box.FromCenter(nx, ny, reach * 2f, reach * 2f);
            UiKit.PlaceBox(_tag, holder, screen);
            _tag.localEulerAngles = new Vector3(0f, 0f, -RepairLook.Sway(seconds));
            _tagGroup.alpha = fade;
            float scale = RepairLook.TagScale(sinceCount);
            Box cube = Box.FromCenter(rest.CenterX, rest.CenterY - RepairLook.TagLift(plate, q), rest.Width * scale, rest.Height * scale);
            float sw = RepairLook.StringWidth(plate);
            Line(_string0, nx, ny, cube.Left + (cube.Width * 0.3f), cube.Top + (cube.Height * 0.12f), sw, holder);
            Line(_string1, nx, ny, cube.Right - (cube.Width * 0.3f), cube.Top + (cube.Height * 0.12f), sw, holder);
            UiKit.PlaceBox(_cube.rectTransform, cube, holder);
            int key = (material.Index * 2) + (symbols ? 1 : 0);
            if (_cubeKey != key)
            {
                _cubeKey = key;
                _cube.sprite = RoundSprites.PodCube(material.Index, RoundPodLook.Placed, symbols, UiRaster.Quantize(rest.Width));
                _cube.type = Image.Type.Simple;
            }

            if (left != _left)
            {
                _left = left;
                _count.text = left.ToString(CultureInfo.InvariantCulture);
            }

            Box count = UiKit.ToLocal(PodChip.Cube(cube, false).Count, holder);
            KitText.Place(_count, GameplaySkin.PodCount, count.CenterX, count.CenterY, count.Height, count.Width);
            float r = RepairLook.NailSize(plate);
            UiKit.PlaceBox(_nail.rectTransform, Box.FromCenter(nx, ny, r * 2.4f, r * 2.4f), screen);
            _nail.color = UiTheme.Of(C.WoodDarkLine.WithAlpha(fade));
            UiKit.PlaceBox(_nailHead.rectTransform, Box.FromCenter(nx, ny, r * 1.6f, r * 1.6f), screen);
            _nailHead.color = UiTheme.Of(C.StoneTop.Mix(C.StoneLine, 0.4f).WithAlpha(fade));
        }

        private void ShowTwig(Box plate, Box screen, float q)
        {
            (Box hero, float alpha) = RepairLook.Hero(plate, q);
            _hero.gameObject.SetActive(alpha > 0f);
            (float degrees, float shown, float strike) = RepairLook.Hammer(q);
            _hammer.gameObject.SetActive(alpha > 0f && shown > 0f);
            if (alpha <= 0f)
            {
                Pool(_chips, 0, "Chip", (image, i) => { });
                return;
            }

            _hero.alpha = alpha;
            UiKit.PlaceBox(_shadow.rectTransform, RoundLook.HeroShadow(hero), screen);
            UiKit.PlaceBox(_heroCell, hero, screen);
            (Box _, Box hand) = RoundLook.HeroHands(hero, Family.Twig);
            float size = RepairLook.HammerSize(plate);
            if (shown > 0f)
            {
                // The hammer turns round the hand: its holder is a square round the hand, turned.
                Box holder = Box.FromCenter(hand.CenterX, hand.CenterY, size * 2.2f, size * 2.2f);
                UiKit.PlaceBox(_hammer, holder, screen);
                _hammer.localEulerAngles = new Vector3(0f, 0f, -degrees);
                _hammerGroup.alpha = alpha * shown;
                (Box handle, Box head) = RepairLook.HammerParts(hand.CenterX, hand.CenterY, size);
                UiKit.PlaceBox(_handle.rectTransform, handle, holder);
                UiKit.PlaceBox(_handleFace.rectTransform, handle.Inset(handle.Width * 0.18f), holder);
                UiKit.PlaceBox(_head.rectTransform, head, holder);
                UiKit.PlaceBox(_headFace.rectTransform, head.Inset(size * 0.03f), holder);
            }

            (float tx, float ty) = RepairLook.HammerTip(hand.CenterX, hand.CenterY, size, degrees);
            RepairLook.Chips(tx, ty, plate, shown > 0f ? strike : 0f, _crumbs);
            Pool(_chips, _crumbs.Count, "Chip", (image, i) =>
            {
                (float x, float y, float r) = _crumbs[i];
                UiKit.PlaceBox(image.rectTransform, Box.FromCenter(x, y, r * 2f, r * 2f), screen);
                image.color = UiTheme.Of(C.StoneTop.Mix(C.StoneFace, 0.5f).WithAlpha(0.8f));
            });
        }

        // Shows the first count images of a pool (made on demand in the root), hiding the rest.
        private void Pool(List<Image> pool, int count, string name, Action<Image, int> show)
        {
            for (int i = 0; i < count; i++)
            {
                if (i == pool.Count)
                {
                    pool.Add(name == "Chip" ? Disc(name, _root) : NewImage(name, _root));
                }

                pool[i].gameObject.SetActive(true);
                show(pool[i], i);
            }

            for (int i = count; i < pool.Count; i++)
            {
                pool[i].gameObject.SetActive(false);
            }
        }

        // A thin bar from (x0, y0) to (x1, y1), screen pixels, in a holder at parent.
        private static void Line(Image bar, float x0, float y0, float x1, float y1, float width, Box parent)
        {
            float dx = x1 - x0;
            float dy = y1 - y0;
            float len = (float)Math.Sqrt((dx * dx) + (dy * dy));
            UiKit.PlaceBox(bar.rectTransform, Box.FromCenter((x0 + x1) / 2f, (y0 + y1) / 2f, len, width), parent);
            bar.rectTransform.localEulerAngles = new Vector3(0f, 0f, -(float)(Math.Atan2(dy, dx) * 180.0 / Math.PI));
        }

        private void Picture(Image image, Box box, Box parent, string key, Func<int, int, byte[]> render)
        {
            UiKit.PlaceBox(image.rectTransform, box, parent);
            int w = UiRaster.Quantize(box.Width);
            int h = UiRaster.Quantize(box.Height);
            if (!_shown.TryGetValue(image, out (string Key, int W, int H) was) || was.Key != key || was.W != w || was.H != h)
            {
                _shown[image] = (key, w, h);
                image.sprite = ProceduralSprites.Picture(key, w, h, render);
                image.type = Image.Type.Simple;
            }
        }

        private static Image NewImage(string name, Transform parent)
        {
            Image image = UiFactory.CreateImage(name, parent, null, Color.white);
            image.raycastTarget = false;
            return image;
        }

        private static Image Disc(string name, Transform parent)
        {
            Image image = UiFactory.CreateImage(name, parent, ProceduralSprites.Circle, Color.white);
            image.raycastTarget = false;
            return image;
        }

        private static Image Bar(string name, Transform parent)
        {
            Image image = UiFactory.CreateImage(name, parent, null, UiTheme.Of(C.WoodDarkLine));
            image.raycastTarget = false;
            return image;
        }
    }
}
