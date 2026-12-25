using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Client.Art;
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
    /// Bloom's closed bud on a round board in the Unity client (rules 17 §8 «Bloom Закрытый бутон», spec 006 FR-072; the owner's
    /// look A of 2026-12-24; the playtest's <c>Kit.BudClosed</c> and <c>Kit.BudOpening</c>), drawn from the kit's
    /// <see cref="BudLook"/> over the cubes. Closed: its still pictures, made once as the board is built, moved only by turns,
    /// squashes and moves (the bud's breath and tilt, the counter's rise, bump and swaying tails), the count, its flash ring, the
    /// drifting twinkles and the counted cubes' sparks. Opening: the frames made ahead off the main thread
    /// (<see cref="BudFrames{T}"/>), the burst "0", and Bloom in his stock look hopping in with the hearts and twinkles round him;
    /// while no frame is made yet the closed bud stands in and fades. Nothing but the still pictures is ever waited for. Placed in
    /// screen pixels relative to its parent's box. Presentation only.
    /// </summary>
    public sealed class BudView
    {
        private static readonly IReadOnlyList<(Box From, float Since, Rgba Color)> NoSparks = Array.Empty<(Box, float, Rgba)>();
        private static readonly Rgba HeroTwinkle = new Rgba(255, 200, 220);

        private readonly PicturesAhead<Sprite> _pictures;
        private readonly bool _loops;
        private readonly RectTransform _root;

        // The closed bud: the cushion, the bud on its foot (turned, squashed, turned back from the picture's own tilt), the
        // sparks diving in under the counter, the counter (moved and scaled about its middle, its tails turned), the number,
        // the count's flash and the twinkles. The group also carries the number of the opening's first frames.
        private readonly CanvasGroup _closed;
        private readonly RectTransform _parts;
        private readonly Image _bed;
        private readonly RectTransform _budTurn;
        private readonly RectTransform _budBreath;
        private readonly RectTransform _budRest;
        private readonly Image _bud;
        private readonly Pool _sparks;
        private readonly RectTransform _counter;
        private readonly RectTransform _tailLeftTurn;
        private readonly RectTransform _tailRightTurn;
        private readonly Image _tailLeft;
        private readonly Image _tailRight;
        private readonly Image _medallion;
        private readonly RectTransform _number;
        private readonly TextMeshProUGUI _count;
        private readonly RectTransform _marks;
        private readonly Image _flash;
        private readonly Pool _motes;

        // The opening: its frame under the number, Bloom over it with what is round him.
        private readonly Image _frame;
        private readonly CanvasGroup _hero;
        private readonly Image _shadow;
        private readonly RectTransform _heroCell;
        private readonly Pool _heroItems;

        private readonly List<BudSprite> _items = new List<BudSprite>();
        private readonly List<string> _still = new List<string>();
        private readonly Dictionary<Rgba, string> _twinkles = new Dictionary<Rgba, string>();
        private readonly Dictionary<Rgba, (string Tail, string Orb)> _sparkKeys = new Dictionary<Rgba, (string Tail, string Orb)>();
        private string _heart = string.Empty;
        private BudLook _look;
        private BudFrames<Sprite> _frames;
        private Box _parent;
        private Box _numberRest;
        private float _ringWidth;
        private int _left = int.MinValue;
        private bool _on = true;

        private BudView(Transform parent, BudLook look, Box box, PicturesAhead<Sprite> pictures, bool loops)
        {
            _pictures = pictures;
            _loops = loops;
            _root = UiFactory.Stretch(UiFactory.CreateRect("Bud", parent));
            _frame = NewImage("Opening", _root);
            RectTransform closed = UiFactory.Stretch(UiFactory.CreateRect("Closed", _root));
            _closed = closed.gameObject.AddComponent<CanvasGroup>();
            _closed.blocksRaycasts = false;
            _parts = UiFactory.Stretch(UiFactory.CreateRect("Parts", closed));
            _bed = NewImage("Leaves", _parts);
            _budTurn = UiFactory.CreateRect("BudTurn", _parts);
            _budBreath = UiFactory.Stretch(UiFactory.CreateRect("BudBreath", _budTurn));
            _budRest = UiFactory.Stretch(UiFactory.CreateRect("BudRest", _budBreath));
            _bud = NewImage("BudPicture", _budRest);
            _sparks = new Pool("Spark", UiFactory.Stretch(UiFactory.CreateRect("Sparks", _parts)));
            _counter = UiFactory.CreateRect("Counter", _parts);
            _tailLeftTurn = UiFactory.Stretch(UiFactory.CreateRect("TailLeft", _counter));
            _tailLeft = NewImage("Tail", _tailLeftTurn);
            _tailRightTurn = UiFactory.Stretch(UiFactory.CreateRect("TailRight", _counter));
            _tailRight = NewImage("Tail", _tailRightTurn);
            _medallion = NewImage("Medallion", _counter);
            _number = UiFactory.CreateRect("Number", closed);
            _count = UiKit.KitLabel("Count", _number, string.Empty, GameplaySkin.PodCount, PodChip.CubeCountLook(false));
            _count.raycastTarget = false;
            _marks = UiFactory.Stretch(UiFactory.CreateRect("Marks", closed));
            _flash = UiKit.RoundRing("CountFlash", _marks, Color.white, null, b => _ringWidth);
            _flash.raycastTarget = false;
            _motes = new Pool("Twinkle", UiFactory.Stretch(UiFactory.CreateRect("Twinkles", _marks)));
            RectTransform hero = UiFactory.Stretch(UiFactory.CreateRect("Bloom", _root));
            _hero = hero.gameObject.AddComponent<CanvasGroup>();
            _hero.blocksRaycasts = false;
            _shadow = NewImage("Shadow", hero);
            _heroCell = UiFactory.CreateRect("Hero", hero);

            // His stock picture is loaded here, with the board, not at his hop.
            HeroGearView.Create(_heroCell).Show(Family.Bloom);
            _heroItems = new Pool("HeroSpark", UiFactory.Stretch(UiFactory.CreateRect("HeroSparks", _root)));
            _look = look;
            _frames = new BudFrames<Sprite>(look, pictures, loops);
            Lay(look, box);
            Hide();
        }

        /// <summary>
        /// The view of <paramref name="look"/>'s bud at the end of <paramref name="parent"/>, whose screen box is
        /// <paramref name="box"/>, its pictures made by <paramref name="pictures"/> (its owner disposes them). The closed bud's
        /// still pictures are made here and now: build it while the level loads. One that <paramref name="loops"/> (an
        /// introduction card's) keeps its opening's frames for the next turn.
        /// </summary>
        public static BudView Create(Transform parent, BudLook look, Box box, PicturesAhead<Sprite> pictures, bool loops = false) => new BudView(parent, look, box, pictures, loops);

        public BudLook Look => _look;

        /// <summary>The same bud on a new layout of the board (a new screen size), its pictures made at the new size.</summary>
        public void Relayout(BudLook look, Box box)
        {
            _frames.Release();
            _frame.sprite = null;
            var old = new List<string>(_still);
            _still.Clear();
            _twinkles.Clear();
            _sparkKeys.Clear();
            _look = look;
            _frames = new BudFrames<Sprite>(look, _pictures, _loops);
            Lay(look, box);
            foreach (string id in old)
            {
                _pictures.Release(id);
            }
        }

        /// <summary>Hides it: no bud here now (it has opened). Its opening's pictures go; the still ones stay for a restart.</summary>
        public void Hide()
        {
            _frames.Release();
            if (!_on)
            {
                return;
            }

            _on = false;
            _frame.sprite = null;
            _root.gameObject.SetActive(false);
        }

        /// <summary>
        /// The bud closed at <paramref name="seconds"/> of its idle clock with <paramref name="left"/> still to do, a count
        /// <paramref name="sinceCount"/> seconds ago and the counted cubes' <paramref name="sparks"/> flying to it; near its count its
        /// opening is made ahead.
        /// </summary>
        public void ShowClosed(int left, float sinceCount, float seconds, IReadOnlyList<(Box From, float Since, Rgba Color)> sparks)
        {
            On();
            _frame.gameObject.SetActive(false);
            _hero.gameObject.SetActive(false);
            _heroItems.None();
            if (_look.Near(left))
            {
                _frames.Ask();
            }
            else
            {
                // A restarted level: far from its count again.
                _frames.Release();
            }

            Closed(left, sinceCount, seconds, sparks, 1f);
        }

        /// <summary>The bud's opening <paramref name="since"/> seconds after its event (display time), its idle clock at <paramref name="seconds"/>.</summary>
        public void ShowOpening(float since, float seconds)
        {
            if (_look.FrameAt(since) < 0)
            {
                // The last petals are gone.
                Hide();
                return;
            }

            On();
            float q = BudLook.Progress(since);
            int frame = _frames.Show(since);
            Sprite? picture = _frames.Picture(frame);
            _frame.gameObject.SetActive(picture != null);
            if (picture == null)
            {
                Closed(0, 99f, seconds, NoSparks, BudLook.StandInAlpha(q));
            }
            else
            {
                _frame.sprite = picture;
                UiKit.PlaceBox(_frame.rectTransform, _look.BoxAt(_look.FrameQ(frame)), _parent);
                _parts.gameObject.SetActive(false);
                _marks.gameObject.SetActive(false);
                (Box number, float alpha) = _look.OpenNumber(q);
                _closed.gameObject.SetActive(alpha > 0f);
                if (alpha > 0f)
                {
                    _closed.alpha = alpha;
                    Number(number, 0);
                }
            }

            (Box shadow, Box hero, float heroAlpha, bool shown) = _look.Hero(q, _items);
            _hero.gameObject.SetActive(shown);
            if (shown)
            {
                _hero.alpha = heroAlpha;
                UiKit.PlaceBox(_shadow.rectTransform, shadow, _parent);
                UiKit.PlaceBox(_heroCell, HeroMotion.Cell(hero), _parent);
            }

            Sprites(_heroItems, _items);
        }

        private void On()
        {
            if (!_on)
            {
                _on = true;
                _root.gameObject.SetActive(true);
            }
        }

        private void Closed(int left, float sinceCount, float seconds, IReadOnlyList<(Box From, float Since, Rgba Color)> sparks, float alpha)
        {
            _closed.gameObject.SetActive(alpha > 0f);
            _closed.alpha = alpha;
            _parts.gameObject.SetActive(true);
            _marks.gameObject.SetActive(true);
            BudPose pose = _look.Pose(seconds, left, sinceCount);
            _budTurn.localEulerAngles = new Vector3(0f, 0f, -pose.Tilt);
            _budBreath.localScale = new Vector3(pose.Sx, pose.Sy, 1f);

            Sparks(sparks);

            float reach = CounterReach;
            UiKit.PlaceBox(_counter, Box.FromCenter(pose.CounterX, pose.CounterY, reach, reach), _parent);
            _counter.localScale = new Vector3(pose.CounterScale, pose.CounterScale, 1f);
            _tailLeftTurn.localEulerAngles = new Vector3(0f, 0f, pose.RestSwayLeft - pose.SwayLeft);
            _tailRightTurn.localEulerAngles = new Vector3(0f, 0f, pose.RestSwayRight - pose.SwayRight);
            Number(pose.Number, left);

            (float X, float Y, float R, float Width, float Alpha)? flash = _look.Flash(seconds, sinceCount);
            bool ringed = flash.HasValue && flash.Value.Alpha > 0f && flash.Value.Width > 0f;
            _flash.gameObject.SetActive(ringed);
            if (ringed)
            {
                (float x, float y, float r, float width, float ringAlpha) = flash!.Value;
                _ringWidth = width / Mathf.Max(0.0001f, UiKit.PixelsPerUnit);
                _flash.color = new Color(1f, 1f, 1f, ringAlpha);
                float side = (2f * r) + width;
                UiKit.PlaceBox(_flash.rectTransform, Box.FromCenter(x, y, side, side), _parent);
            }

            _look.Motes(seconds, _items);
            Sprites(_motes, _items);
        }

        // The number in its box: laid out once a count at its resting size, then only moved and scaled with the counter.
        private void Number(Box box, int left)
        {
            UiKit.PlaceBox(_number, Box.FromCenter(box.CenterX, box.CenterY, _numberRest.Width, _numberRest.Height), _parent);
            float scale = box.Height / Mathf.Max(1f, _numberRest.Height);
            _number.localScale = new Vector3(scale, scale, 1f);
            if (left != _left)
            {
                _left = left;
                _count.text = left.ToString(CultureInfo.InvariantCulture);
                Box local = UiKit.ToLocal(_numberRest, _numberRest);
                KitText.Place(_count, GameplaySkin.PodCount, local.CenterX, local.CenterY, local.Height, local.Width);
            }
        }

        // Each counted cube's spark: its tail, its glitter, its orb and the orb's twinkle; a picture not made yet is left out.
        private void Sparks(IReadOnlyList<(Box From, float Since, Rgba Color)> sparks)
        {
            _sparks.Begin();
            for (int k = 0; k < sparks.Count; k++)
            {
                (Box from, float since, Rgba color) = sparks[k];
                if (!(_look.Spark(from, since, color, _items) is { } spark))
                {
                    continue;
                }

                (VPoint head, float r, VPoint end) = spark;
                bool known = _sparkKeys.TryGetValue(color, out (string Tail, string Orb) keys);
                if (known && _look.SparkTail(head, r, end) is { } tail && _pictures.Get(keys.Tail) is Sprite stroke)
                {
                    Put(_sparks, stroke, tail.Box, tail.Degrees, Color.white);
                }

                for (int i = 0; i < _items.Count - 1; i++)
                {
                    Item(_sparks, _items[i]);
                }

                if (known && _pictures.Get(keys.Orb) is Sprite orb)
                {
                    float side = _look.SparkOrbBox.Width * r / _look.SparkRadius;
                    Put(_sparks, orb, Box.FromCenter(head.X, head.Y, side, side), 0f, Color.white);
                }

                if (_items.Count > 0)
                {
                    Item(_sparks, _items[_items.Count - 1]);
                }
            }

            _sparks.End();
        }

        private void Sprites(Pool pool, List<BudSprite> items)
        {
            pool.Begin();
            foreach (BudSprite item in items)
            {
                Item(pool, item);
            }

            pool.End();
        }

        // A twinkle, a heart or a dot, each picture made once and stretched to its size.
        private void Item(Pool pool, BudSprite s)
        {
            if (s.Alpha <= 0f || s.R <= 0f)
            {
                return;
            }

            if (s.Kind == BudSpriteKind.Dot)
            {
                Put(pool, ProceduralSprites.Circle, Box.FromCenter(s.X, s.Y, s.R * 2f, s.R * 2f), 0f, UiTheme.Of(s.Color.WithAlpha(s.Color.A / 255f * s.Alpha)));
                return;
            }

            bool heart = s.Kind == BudSpriteKind.Heart;
            string? id = heart ? _heart : _twinkles.TryGetValue(s.Color, out string? twinkle) ? twinkle : null;
            if (id != null && _pictures.Get(id) is Sprite sprite)
            {
                Put(pool, sprite, heart ? BudLook.HeartBox(s.X, s.Y, s.R) : BudLook.TwinkleBox(s.X, s.Y, s.R), 0f, new Color(1f, 1f, 1f, s.Alpha));
            }
        }

        private void Put(Pool pool, Sprite sprite, Box box, float degrees, Color color)
        {
            Image image = pool.Next();
            image.sprite = sprite;
            image.color = color;
            UiKit.PlaceBox(image.rectTransform, box, _parent);
            image.rectTransform.localEulerAngles = new Vector3(0f, 0f, -degrees);
        }

        private float CounterReach => _look.PartBox(BudLayers.Medallion).Width;

        // Places what stands still, makes the closed pictures now and asks for the small ones.
        private void Lay(BudLook look, Box box)
        {
            _parent = box;
            BudPose rest = look.Pose(0f, look.Bud.Count, 99f);
            _numberRest = rest.Number;
            _left = int.MinValue;

            // Every picture is asked for first, so the workers share the work with this thread.
            foreach (BudLayers layer in BudLook.Parts)
            {
                (Box part, string key, Func<int, int, byte[]> render) = look.Part(layer);
                Still(key, part, render);
            }

            Small(look);
            float reach = CounterReach;
            Box foot = Box.FromCenter(rest.FootX, rest.FootY, reach, reach);
            Box middle = Box.FromCenter(rest.CounterX, rest.RestCounterY, reach, reach);
            UiKit.PlaceBox(_budTurn, foot, box);
            _budRest.localEulerAngles = new Vector3(0f, 0f, rest.RestTilt);
            Part(_bed, look, 0, box);
            Part(_bud, look, 1, foot);
            Part(_tailLeft, look, 2, middle);
            Part(_tailRight, look, 3, middle);
            Part(_medallion, look, 4, middle);

            (Box shadow, Box _, float _, bool _) = look.Hero(0.3f, _items);
            _shadow.sprite = RoundSprites.SoftOval(UiRaster.Quantize(shadow.Width), UiRaster.Quantize(shadow.Height));
        }

        // The sparks' and sprites' pictures: small, asked for with the board, so the first counted cube finds its spark.
        private void Small(BudLook look)
        {
            float size = look.SpriteSize;
            foreach (Rgba color in new[] { Rgba.White, HeroTwinkle })
            {
                Rgba c = color;
                _twinkles[c] = Still(BudLook.TwinkleKey(c), BudLook.TwinkleBox(0f, 0f, size), (w, h) => BudLook.TwinklePicture(w, h, c));
            }

            _heart = Still(BudLook.HeartKey, BudLook.HeartBox(0f, 0f, size), BudLook.HeartPicture);
            foreach (Rgba color in look.BeadColors)
            {
                Rgba c = color;
                _sparkKeys[c] = (Still(look.SparkTailKey(c), look.SparkTailBox, (w, h) => look.SparkTailPicture(w, h, c)),
                    Still(look.SparkOrbKey(c), look.SparkOrbBox, (w, h) => look.SparkOrbPicture(w, h, c)));
            }
        }

        private string Still(string key, Box box, Func<int, int, byte[]> render)
        {
            string id = _pictures.Hold(key, UiRaster.Quantize(box.Width), UiRaster.Quantize(box.Height), render);
            _still.Add(id);
            return id;
        }

        private void Part(Image image, BudLook look, int index, Box parent)
        {
            image.sprite = _pictures.Wait(_still[index]);
            image.enabled = image.sprite != null;
            UiKit.PlaceBox(image.rectTransform, look.PartBox(BudLook.Parts[index]), parent);
        }

        private static Image NewImage(string name, Transform parent)
        {
            Image image = UiFactory.CreateImage(name, parent, null, Color.white);
            image.raycastTarget = false;
            return image;
        }

        /// <summary>The images of one layer's small things, shown in the order they are put, reused from frame to frame.</summary>
        private sealed class Pool
        {
            private readonly string _name;
            private readonly RectTransform _layer;
            private readonly List<Image> _images = new List<Image>();
            private int _used;
            private int _shown;

            public Pool(string name, RectTransform layer)
            {
                _name = name;
                _layer = layer;
            }

            public void Begin() => _used = 0;

            public Image Next()
            {
                if (_used == _images.Count)
                {
                    _images.Add(NewImage(_name, _layer));
                }

                Image image = _images[_used];
                if (_used >= _shown)
                {
                    image.gameObject.SetActive(true);
                }

                _used++;
                return image;
            }

            public void End()
            {
                for (int i = _used; i < _shown; i++)
                {
                    _images[i].gameObject.SetActive(false);
                }

                _shown = _used;
            }

            public void None()
            {
                _used = 0;
                End();
            }
        }
    }
}
