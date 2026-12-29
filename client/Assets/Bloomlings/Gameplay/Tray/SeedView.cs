using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Client.Art;
using Bloomlings.Client.UI;
using Bloomlings.Client.UI.Design;
using Bloomlings.Client.UI.Screens;
using Bloomlings.Core.Variants;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Bloomlings.Client.Gameplay.Tray
{
    /// <summary>
    /// Bloom's seeds in the Unity client (rules 17 §8 «Bloom Семечко», spec 006 FR-074; the owner's look A of 2026-12-28; the
    /// playtest's <c>Kit.Seeds</c>): the kit's lists of <see cref="SeedItem"/>s in the tray's three layers, Bloom behind the
    /// places' panel, the beds under the columns' pods, and over the tray the sprout on its pod, the new pod in her hands, where it
    /// may stand and its way there. The still pictures are asked for as the level is laid out and only moved, turned, scaled and
    /// faded; the cubes are the columns' and places' own, Bloom her stock picture. While the player chooses, each whole bed takes the
    /// tap (<see cref="BedTapped"/>). Placed in screen pixels relative to its layers' box. Presentation only.
    /// </summary>
    public sealed class SeedView : IDisposable
    {
        private const int UploadsPerFrame = 2;

        private readonly RectTransform _clip;
        private readonly RectTransform _hero;
        private readonly Layer _under;
        private readonly Layer _over;
        private readonly Hand[] _hands = new Hand[2];
        private readonly Button[] _beds = new Button[2];
        private readonly Dictionary<(int Seed, SeedPiece Piece), string> _ids = new Dictionary<(int, SeedPiece), string>();
        private readonly List<SeedItem> _items = new List<SeedItem>();
        private readonly List<SeedMoment> _moments = new List<SeedMoment>();
        private readonly PicturesAhead<Sprite> _ahead = ProceduralSprites.Ahead();
        private IReadOnlyList<SeedLook> _looks = Array.Empty<SeedLook>();
        private Box _box;
        private int _choosing = -1;

        private SeedView(Transform behind, Transform under, Transform over)
        {
            _clip = UiFactory.CreateRect("SeedBloom", behind);
            _clip.gameObject.AddComponent<RectMask2D>();
            _hero = UiFactory.CreateRect("Hero", _clip);
            HeroGearView.Create(_hero).Show(Family.Bloom);
            _hero.gameObject.SetActive(false);
            _under = new Layer(UiFactory.Stretch(UiFactory.CreateRect("SeedBeds", under)));
            _over = new Layer(UiFactory.Stretch(UiFactory.CreateRect("Seeds", over)));
            for (int i = 0; i < 2; i++)
            {
                _hands[i] = new Hand(over);
                int side = i;
                Image touch = UiFactory.CreateImage("BedTouch", over, null, Color.clear, raycast: true);
                Button button = touch.gameObject.AddComponent<Button>();
                button.transition = Selectable.Transition.None;
                button.targetGraphic = touch;
                button.onClick.AddListener(() =>
                {
                    if (_choosing >= 0)
                    {
                        BedTapped?.Invoke(_choosing, side);
                    }
                });
                touch.gameObject.SetActive(false);
                _beds[i] = button;
            }
        }

        /// <summary>The left (0) or right (1) bed of a seed whose planting is open was tapped.</summary>
        public event Action<int, int>? BedTapped;

        /// <summary>A view in three layers with one box: behind the places' panel, under the columns' pods and over the tray.</summary>
        public static SeedView Create(Transform behind, Transform under, Transform over) => new SeedView(behind, under, over);

        /// <summary>
        /// Lays out <paramref name="looks"/> in layers whose screen box is <paramref name="box"/>: every picture is asked for, and what
        /// stands from the level's start is made now. Call it while the level loads and on a new screen size.
        /// </summary>
        public void Lay(IReadOnlyList<SeedLook> looks, Box box)
        {
            var old = new List<string>(_ids.Values);
            _ids.Clear();
            _looks = looks;
            _box = box;
            foreach (SeedLook look in looks)
            {
                for (int k = 0; k < SeedLook.Pictures.Length; k++)
                {
                    SeedPiece piece = SeedLook.Pictures[k];
                    (float w, float h) = look.RestOf(piece);
                    (string key, Func<int, int, byte[]> render) = look.Picture(piece);
                    _ids[(look.Index, piece)] = _ahead.Hold(key, UiRaster.Quantize(w), UiRaster.Quantize(h), render);
                }

                for (int k = 0; k < SeedLook.Resting; k++)
                {
                    _ahead.Wait(_ids[(look.Index, SeedLook.Pictures[k])]);
                }

                foreach (SeedPiece piece in new[] { SeedPiece.Cube, SeedPiece.Ghost, SeedPiece.Pod })
                {
                    CubeOf(look, piece);
                }
            }

            foreach (string id in old)
            {
                _ahead.Release(id);
            }

            if (looks.Count > 0)
            {
                UiKit.PlaceBox(_clip, new Box(box.Left, box.Top, box.Right, looks[0].Floor), box);
            }

            Hide();
        }

        /// <summary>
        /// The seeds as <paramref name="a"/> shows them: <paramref name="places"/> the waiting places' plates, <paramref name="cubeOf"/>
        /// where a pod's cube is drawn now (null: nowhere), <paramref name="taps"/> whether the beds take taps.
        /// </summary>
        public void Show(RoundAnimator a, IReadOnlyList<Box> places, Func<int, Box?> cubeOf, bool taps)
        {
            if (_looks.Count == 0)
            {
                return;
            }

            _moments.Clear();
            foreach (SeedLook look in _looks)
            {
                _moments.Add(look.Moment(a, places));
            }

            _choosing = taps ? a.ChoosingSeed : -1;
            Show(_moments, look => a.SeedFreedAt(look.Index) > a.Now ? cubeOf(a.SeedPod(look.Index)) : null);
        }

        /// <summary>The seeds each at its own of <paramref name="moments"/>; <paramref name="grows"/> the cube its sprout still grows on, or null.</summary>
        public void Show(IReadOnlyList<SeedMoment> moments, Func<SeedLook, Box?> grows)
        {
            _ahead.Pump(UploadsPerFrame);
            _items.Clear();
            _looks[0].Hero(moments[0], _items);
            _hero.gameObject.SetActive(_items.Count > 0);
            if (_items.Count > 0)
            {
                UiKit.PlaceBox(_hero, _items[0].Box, new Box(_box.Left, _box.Top, _box.Right, _looks[0].Floor));
            }

            _under.Begin();
            _items.Clear();
            SeedLook.Beds(_looks, moments, _items);
            Draw(_under, _looks[0]);
            _under.End();

            _over.Begin();
            bool held = false;
            for (int i = 0; i < _looks.Count; i++)
            {
                _items.Clear();
                if (grows(_looks[i]) is { } cube)
                {
                    _looks[i].OnPod(cube, _items);
                }

                _looks[i].Over(moments[i], _items);
                held |= Draw(_over, _looks[i]);
            }

            _over.End();
            for (int side = 0; side < 2; side++)
            {
                if (!held)
                {
                    _hands[side].Hide();
                }

                _beds[side].gameObject.SetActive(_choosing >= 0);
                if (_choosing >= 0)
                {
                    UiKit.PlaceBox((RectTransform)_beds[side].transform, _looks[_choosing].Bed(side), _box);
                }
            }
        }

        /// <summary>Hides everything (a restart shows it again).</summary>
        public void Hide()
        {
            _choosing = -1;
            _hero.gameObject.SetActive(false);
            _under.Begin();
            _under.End();
            _over.Begin();
            _over.End();
            for (int side = 0; side < 2; side++)
            {
                _hands[side].Hide();
                _beds[side].gameObject.SetActive(false);
            }
        }

        public void Dispose() => _ahead.Dispose();

        // Draws the list in its order; returns whether Bloom's hands lie over a pod.
        private bool Draw(Layer layer, SeedLook look)
        {
            bool hands = false;
            foreach (SeedItem item in _items)
            {
                switch (item.Piece)
                {
                    case SeedPiece.Hands:
                    {
                        hands = true;
                        (Box left, Box right) = RoundLook.HeroHands(item.Box, Family.Bloom);
                        _hands[0].Show(left, item.Box, _box);
                        _hands[1].Show(right, item.Box, _box);
                        break;
                    }

                    case SeedPiece.Cube:
                    case SeedPiece.Ghost:
                    case SeedPiece.Pod:
                        layer.Next().Cube(CubeOf(look, item.Piece), item, look, _box);
                        break;
                    default:
                        if (_ids.TryGetValue((look.Index, item.Piece), out string? id) && _ahead.Get(id) is Sprite sprite)
                        {
                            layer.Next().Picture(sprite, item, _box);
                        }

                        break;
                }
            }

            return hands;
        }

        private static Sprite CubeOf(SeedLook look, SeedPiece piece)
        {
            RoundPodLook cube = piece == SeedPiece.Cube ? RoundPodLook.Placed : piece == SeedPiece.Ghost ? RoundPodLook.Waiting : RoundPodLook.Top;
            return RoundSprites.PodCube(look.Material, cube, UiRaster.Quantize(look.RestOf(piece).Width));
        }

        /// <summary>One of Bloom's hands drawn again over the pod she holds: her picture in a round window.</summary>
        private sealed class Hand
        {
            private readonly Image _mask;
            private readonly RectTransform _cell;

            public Hand(Transform parent)
            {
                _mask = UiFactory.CreateImage("Hand", parent, ProceduralSprites.Circle, Color.white);
                _mask.raycastTarget = false;
                _mask.gameObject.AddComponent<Mask>().showMaskGraphic = false;
                _cell = UiFactory.CreateRect("Hero", _mask.transform);
                HeroGearView.Create(_cell).Show(Family.Bloom);
                Hide();
            }

            public void Show(Box disc, Box hero, Box parent)
            {
                _mask.gameObject.SetActive(true);
                UiKit.PlaceBox(_mask.rectTransform, disc, parent);
                UiKit.PlaceBox(_cell, hero, disc);
            }

            public void Hide() => _mask.gameObject.SetActive(false);
        }

        /// <summary>One place in a layer's order: a picture, or a cube with its number laid out once at its resting size and then scaled.</summary>
        private sealed class Place
        {
            private readonly RectTransform _rect;
            private readonly CanvasGroup _group;
            private readonly Image _image;
            private TextMeshProUGUI? _count;
            private (int Count, bool Waiting, float Side) _number = (-1, false, 0f);

            public Place(Transform parent)
            {
                _rect = UiFactory.CreateRect("Place", parent);
                _group = _rect.gameObject.AddComponent<CanvasGroup>();
                _group.blocksRaycasts = false;
                _image = UiFactory.CreateImage("Picture", _rect, null, Color.white);
                _image.raycastTarget = false;
                UiFactory.Stretch(_image.rectTransform);
            }

            public GameObject Object => _rect.gameObject;

            public void Picture(Sprite sprite, in SeedItem item, Box parent)
            {
                _count?.gameObject.SetActive(false);
                Lay(sprite, item, item.Box, 1f, 1f, parent);
            }

            public void Cube(Sprite sprite, in SeedItem item, SeedLook look, Box parent)
            {
                (float side, _) = look.RestOf(item.Piece);
                Lay(sprite, item, Box.FromCenter(item.Box.CenterX, item.Box.CenterY, side, side), item.Box.Width / Mathf.Max(1f, side), item.Box.Height / Mathf.Max(1f, side), parent);
                if (_count == null)
                {
                    _count = UiKit.KitLabel("Count", _rect, string.Empty, GameplaySkin.PodCount, PodChip.CubeCountLook(false));
                    _count.raycastTarget = false;
                }

                _count.gameObject.SetActive(true);
                var number = (look.Count, item.Piece == SeedPiece.Ghost, side);
                if (!_number.Equals(number))
                {
                    _number = number;
                    UiKit.ApplyLook(_count, GameplaySkin.PodCount, PodChip.CubeCountLook(number.Item2));
                    _count.text = look.Count.ToString(CultureInfo.InvariantCulture);
                    var rest = new Box(0f, 0f, side, side);
                    Box area = PodChip.Cube(UiKit.ToLocal(rest, rest), number.Item2).Count;
                    KitText.Place(_count, GameplaySkin.PodCount, area.CenterX, area.CenterY, area.Height, area.Width);
                }
            }

            private void Lay(Sprite sprite, in SeedItem item, Box at, float scaleX, float scaleY, Box parent)
            {
                _image.sprite = sprite;
                _group.alpha = item.Alpha;
                UiKit.PlaceBox(_rect, at, parent);
                _rect.localScale = new Vector3(scaleX, scaleY, 1f);
                _rect.localEulerAngles = new Vector3(0f, 0f, -item.Turn);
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
