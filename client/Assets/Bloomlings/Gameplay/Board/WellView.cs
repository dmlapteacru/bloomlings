using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Client.Art;
using Bloomlings.Client.Gameplay.Workers;
using Bloomlings.Client.UI;
using Bloomlings.Client.UI.Design;
using Bloomlings.Client.UI.Screens;
using Bloomlings.Core.Rounds;
using Bloomlings.Core.Variants;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Bloomlings.Client.Gameplay.Board
{
    /// <summary>
    /// Drop's well on a round board in the Unity client (rules 17 §8 «Drop Колодец», spec 006 FR-073; the owner's look B1 of
    /// 2026-12-27; the playtest's <c>Kit.Well</c>): the kit's list of <see cref="WellItem"/>s over the cubes. Its still pictures are
    /// made as the board is built (what stands at rest) or asked for then (a jump's and the finish's), and only moved, turned,
    /// scaled and faded; the number, the Bloomlings jumping in and Drop are the board's own label, figures and hero, those under the
    /// water cut by a round mask. Nothing is waited for in play. Placed in screen pixels relative to its parent's box.
    /// Presentation only.
    /// </summary>
    public sealed class WellView
    {
        private readonly PicturesAhead<Sprite> _pictures;
        private readonly RectTransform _root;

        // In the list's own order: the well to its rim, the number, the jumpers with their splashes and the water thrown up,
        // Drop cut at the water, the water's edge round him.
        private readonly Layer _under;
        private readonly RectTransform _number;
        private readonly CanvasGroup _numberGroup;
        private readonly TextMeshProUGUI _count;
        private readonly Layer _over;
        private readonly Cut _heroCut;
        private readonly RectTransform _heroBody;
        private readonly RectTransform _heroCell;
        private readonly Layer _top;

        private readonly Dictionary<int, string> _ids = new Dictionary<int, string>();
        private readonly List<WellItem> _items = new List<WellItem>();
        private readonly List<WellJumper> _jumpers = new List<WellJumper>();
        private WellLook _look;
        private Box _parent;
        private int _left = int.MinValue;
        private bool _on = true;

        private WellView(Transform parent, WellLook look, Box box, PicturesAhead<Sprite> pictures)
        {
            _pictures = pictures;
            _root = UiFactory.Stretch(UiFactory.CreateRect("Well", parent));
            _under = new Layer(UiFactory.Stretch(UiFactory.CreateRect("Stones", _root)));
            _number = UiFactory.CreateRect("Number", _root);
            _numberGroup = _number.gameObject.AddComponent<CanvasGroup>();
            _numberGroup.blocksRaycasts = false;
            _count = UiKit.KitLabel("Count", _number, string.Empty, GameplaySkin.PodCount, PodChip.CubeCountLook(false));
            _count.raycastTarget = false;
            _over = new Layer(UiFactory.Stretch(UiFactory.CreateRect("Jumps", _root)));
            _heroCut = new Cut("Drop", _root);
            _heroBody = UiFactory.CreateRect("Body", _heroCut.Rect);
            _heroCell = UiFactory.CreateRect("Hero", _heroBody);

            // His stock picture is loaded here, with the board, not as he comes up.
            HeroGearView.Create(_heroCell).Show(Family.Drop);
            _top = new Layer(UiFactory.Stretch(UiFactory.CreateRect("Edge", _root)));
            _look = look;
            Lay(look, box);
            Hide();
        }

        /// <summary>
        /// The view of <paramref name="look"/>'s well at the end of <paramref name="parent"/>, whose screen box is
        /// <paramref name="box"/>, its pictures made by <paramref name="pictures"/> (its owner disposes them): build it while the level loads.
        /// </summary>
        public static WellView Create(Transform parent, WellLook look, Box box, PicturesAhead<Sprite> pictures) => new WellView(parent, look, box, pictures);

        public WellLook Look => _look;

        /// <summary>The same well on a new layout of the board (a new screen size), its pictures made at the new size.</summary>
        public void Relayout(WellLook look, Box box)
        {
            var old = new List<string>(_ids.Values);
            _ids.Clear();
            _look = look;
            Lay(look, box);
            foreach (string id in old)
            {
                _pictures.Release(id);
            }
        }

        /// <summary>Hides it: its finish has played, its place is a free way. Its pictures stay for a restart.</summary>
        public void Hide()
        {
            if (_on)
            {
                _on = false;
                _root.gameObject.SetActive(false);
            }
        }

        /// <summary>The well as <paramref name="a"/> shows it on <paramref name="board"/>, at <paramref name="seconds"/> of its idle clock; nothing once it is gone.</summary>
        public void Show(RoundAnimator a, RoundBoardLayout board, float seconds)
        {
            _look.Jumpers(a, board, _jumpers);
            _look.Items(a, seconds, _jumpers, _items);
            Show(_items);
        }

        /// <summary>The well as a list of the kit's (<see cref="WellLook.Items(int, float, float, float, float, IReadOnlyList{WellJumper}, List{WellItem})"/>); hidden with an empty one.</summary>
        public void Show(IReadOnlyList<WellItem> items)
        {
            if (items.Count == 0)
            {
                Hide();
                return;
            }

            if (!_on)
            {
                _on = true;
                _root.gameObject.SetActive(true);
            }

            _under.Begin();
            _over.Begin();
            _top.Begin();
            bool number = false, hero = false;
            for (int i = 0; i < items.Count; i++)
            {
                WellItem item = items[i];
                switch (item.Piece)
                {
                    case WellPiece.Count:
                        number = true;
                        Number(item);
                        break;
                    case WellPiece.Walker:
                        _over.Next().Walker(item, _look, _parent);
                        break;
                    case WellPiece.Hero:
                        hero = true;
                        Hero(item);
                        break;
                    case WellPiece.Spray:
                    case WellPiece.Bead:
                        Picture(_over, item);
                        break;
                    case WellPiece.Lip:
                        Picture(_top, item);
                        break;
                    default:
                        Picture(_under, item);
                        break;
                }
            }

            _under.End();
            _over.End();
            _top.End();
            _number.gameObject.SetActive(number);
            _heroCut.Rect.gameObject.SetActive(hero);
        }

        // A still picture stretched to its box; one not made yet is left out.
        private void Picture(Layer layer, in WellItem item)
        {
            if (_ids.TryGetValue(IdOf(item.Piece, item.Index), out string? id) && _pictures.Get(id) is Sprite sprite)
            {
                layer.Next().Picture(sprite, item, _parent);
            }
        }

        // The number: laid out once a count at its resting size, then only moved and scaled.
        private void Number(in WellItem item)
        {
            (float w, float h) = _look.CountSize;
            UiKit.PlaceBox(_number, Box.FromCenter(item.Box.CenterX, item.Box.CenterY, w, h), _parent);
            float scale = item.Box.Height / Mathf.Max(1f, h);
            _number.localScale = new Vector3(scale, scale, 1f);
            _numberGroup.alpha = item.Alpha;
            if (item.Index != _left)
            {
                _left = item.Index;
                _count.text = _left.ToString(CultureInfo.InvariantCulture);
                Box rest = Box.FromCenter(0f, 0f, w, h), local = UiKit.ToLocal(rest, rest);
                KitText.Place(_count, GameplaySkin.PodCount, local.CenterX, local.CenterY, local.Height, local.Width);
            }
        }

        private void Hero(in WellItem item)
        {
            Box cut = _heroCut.Place(item, _parent), rest = _look.HeroBox;
            Box at = Box.FromCenter(item.Box.CenterX, item.Box.CenterY, rest.Width, rest.Height);
            UiKit.PlaceBox(_heroBody, at, cut);
            _heroBody.localScale = new Vector3(item.Box.Width / Mathf.Max(1f, rest.Width), item.Box.Height / Mathf.Max(1f, rest.Height), 1f);
            UiKit.PlaceBox(_heroCell, HeroMotion.Cell(at), at);
        }

        private static int IdOf(WellPiece piece, int index) => ((int)piece * 100) + index;

        // Asks for every picture (the workers share the work with this thread) and makes what stands at rest now.
        private void Lay(WellLook look, Box box)
        {
            _parent = box;
            _left = int.MinValue;
            foreach ((WellPiece piece, int count) in WellLook.Pictures)
            {
                (float w, float h) = look.RestOf(piece);
                for (int i = 0; i < count; i++)
                {
                    (string key, Func<int, int, byte[]> render) = look.Picture(piece, i);
                    _ids[IdOf(piece, i)] = _pictures.Hold(key, UiRaster.Quantize(w), UiRaster.Quantize(h), render);
                }
            }

            foreach (WellPiece piece in WellLook.Resting)
            {
                _pictures.Wait(_ids[IdOf(piece, 0)]);
            }
        }

        /// <summary>A round window things show through as they go under the water, or none: its child is then drawn whole.</summary>
        private sealed class Cut
        {
            private readonly Image _image;
            private readonly Mask _mask;
            private readonly CanvasGroup _group;

            public Cut(string name, Transform parent)
            {
                _image = UiFactory.CreateImage(name, parent, ProceduralSprites.Circle, Color.white);
                _image.raycastTarget = false;
                _mask = _image.gameObject.AddComponent<Mask>();
                _mask.showMaskGraphic = false;
                _group = _image.gameObject.AddComponent<CanvasGroup>();
                _group.blocksRaycasts = false;
            }

            public RectTransform Rect => _image.rectTransform;

            /// <summary>Lays the window of <paramref name="item"/>; returns the screen box its child is placed in.</summary>
            public Box Place(in WellItem item, Box parent)
            {
                bool cut = item.Cut.HasValue;
                Box box = item.Box;
                if (item.Cut is { } c)
                {
                    box = Box.FromCenter(c.X, c.Y, c.R * 2f, c.R * 2f);
                }

                if (_mask.enabled != cut)
                {
                    _mask.enabled = cut;
                    _image.enabled = cut;
                }

                _group.alpha = item.Alpha;
                UiKit.PlaceBox(Rect, box, parent);
                return box;
            }
        }

        /// <summary>One place in a layer's order: a picture or a walker, whichever is there now.</summary>
        private sealed class Place
        {
            private readonly RectTransform _rect;
            private Image? _image;
            private Cut? _cut;
            private BloomlingFigure? _figure;
            private int _material = -1;

            public Place(Transform parent) => _rect = UiFactory.Stretch(UiFactory.CreateRect("Place", parent));

            public GameObject Object => _rect.gameObject;

            public void Picture(Sprite sprite, in WellItem item, Box parent)
            {
                if (_image == null)
                {
                    _image = UiFactory.CreateImage("Picture", _rect, null, Color.white);
                    _image.raycastTarget = false;
                }

                _image.gameObject.SetActive(true);
                _cut?.Rect.gameObject.SetActive(false);
                _image.sprite = sprite;
                _image.color = new Color(1f, 1f, 1f, item.Alpha);
                UiKit.PlaceBox(_image.rectTransform, item.Box, parent);
                _image.rectTransform.localEulerAngles = new Vector3(0f, 0f, -item.Turn);
            }

            // The board's own walker at its own size, squashed and leaning.
            public void Walker(in WellItem item, WellLook look, Box parent)
            {
                if (_cut == null || _figure == null)
                {
                    _cut = new Cut("Walker", _rect);
                    _figure = BloomlingFigure.Create("Figure", _cut.Rect);
                }

                if (_material != look.Material)
                {
                    _material = look.Material;
                    _figure.ShowWalker(RoundMaterial.All[look.Material]);
                }

                _image?.gameObject.SetActive(false);
                _cut.Rect.gameObject.SetActive(true);
                Box cut = _cut.Place(item, parent);
                float size = Mathf.Max(1f, look.WalkerPixels);
                UiKit.PlaceBox(_figure.Rect, Box.FromCenter(item.Box.CenterX, item.Box.CenterY, size, size), cut);
                _figure.Rect.localScale = new Vector3(item.Box.Width / size, item.Box.Height / size, 1f);
                _figure.Rect.localEulerAngles = new Vector3(0f, 0f, -item.Turn);
            }
        }

        /// <summary>The places of one layer, shown in the order they are taken, reused from frame to frame.</summary>
        private sealed class Layer
        {
            private readonly RectTransform _rect;
            private readonly List<Place> _places = new List<Place>();
            private int _used;
            private int _shown;

            public Layer(RectTransform rect) => _rect = rect;

            public void Begin() => _used = 0;

            public Place Next()
            {
                if (_used == _places.Count)
                {
                    _places.Add(new Place(_rect));
                }

                Place place = _places[_used];
                if (_used >= _shown)
                {
                    place.Object.SetActive(true);
                }

                _used++;
                return place;
            }

            public void End()
            {
                for (int i = _used; i < _shown; i++)
                {
                    _places[i].Object.SetActive(false);
                }

                _shown = _used;
            }
        }
    }
}
