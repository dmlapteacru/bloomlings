using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Variants;
using UnityEngine;

namespace Bloomlings.Client.UI.Screens
{
    /// <summary>
    /// One of the owner's heroes (spec 005 FR-028, <see cref="HeroMotion"/>; slots <c>char.hero3d.motion.{family}</c>) in a
    /// frame cell: the rect the caller places (an 8:9 box, <see cref="HeroMotion.Cell"/> or <see cref="HomeLayers.HeroCell"/>,
    /// the feet on its foot line). It shows the family's stock picture (<see cref="StockHeroArt"/>; heroes wear no outfits
    /// since the 3D Wardrobe was removed on 2026-12-09) breathing in its player's pose (<see cref="HeroMotionPlayer.Pose"/>).
    /// Home drives four of them from its <see cref="HomeMotion"/> (<see cref="Drive"/>, <see cref="Tick"/>); the win and the
    /// milestone show one that celebrates with a hop from the moment it shows and then idles for as long as it shows
    /// (<see cref="Celebrate"/>). Never a touch target.
    /// </summary>
    public sealed class HeroMotionView : MonoBehaviour
    {
        private RectTransform _cell = null!;
        private RectTransform _visual = null!;
        private float _celebrationAt;
        private CanvasGroup _group = null!;
        private bool _built;
        private bool _bound;
        private Family _family;
        private HeroMotionPlayer? _player;
        private bool _celebrates;
        private int _turn;
        private HeroGearView _gear = null!;
        private bool _towardLotus;

        /// <summary>A hero view under <paramref name="parent"/>; place its <see cref="Rect"/> at the frame cell.</summary>
        public static HeroMotionView Create(string name, Transform parent)
        {
            RectTransform cell = UiFactory.CreateRect(name, parent);
            var view = cell.gameObject.AddComponent<HeroMotionView>();
            view.Build(cell);
            return view;
        }

        /// <summary>The frame cell's rect (place it at the cell box).</summary>
        public RectTransform Rect => _cell;

        /// <summary>How opaque the hero is (the splash fades its heroes in).</summary>
        public float Alpha
        {
            get => _group.alpha;
            set => _group.alpha = value;
        }

        /// <summary>
        /// Shows <paramref name="family"/> in <paramref name="player"/>'s poses (Home: its <see cref="HomeMotion"/>'s
        /// players); the owner calls <see cref="Tick"/> every frame. Home sets <paramref name="towardLotus"/> to use the
        /// inward-facing view; other hosts keep the frontal view.
        /// </summary>
        public void Drive(Family family, HeroMotionPlayer player, bool towardLotus = false)
        {
            _towardLotus = towardLotus;
            Bind(family);
            _celebrates = false;
            _player = player;
        }

        /// <summary>
        /// The win's and the milestone's hero: <paramref name="family"/> celebrates from the moment it shows (now, if it
        /// shows now; else when it is next enabled) for its <paramref name="turn"/>-th win, then idles for as long as it
        /// shows; it ticks itself.
        /// </summary>
        public void Celebrate(Family family, int turn = 0)
        {
            _towardLotus = false;
            Bind(family);
            _celebrates = true;
            _turn = turn;
            _player = null;
            if (isActiveAndEnabled)
            {
                Begin(Time.unscaledTime);
            }
        }

        /// <summary>Shows the pose at <paramref name="now"/> (unscaled seconds); a celebrating view calls it itself.</summary>
        public void Tick(float now)
        {
            float elapsed = now - _celebrationAt;
            float hop = 0f;
            if (_celebrates && elapsed >= 0f)
            {
                if (elapsed < .70f) hop = Mathf.Sin(Mathf.PI * elapsed / .70f) * .07f;
                else if (elapsed >= .92f && elapsed < 1.52f)
                    hop = Mathf.Sin(Mathf.PI * (elapsed - .92f) / .60f) * .045f;
            }
            _visual.anchoredPosition = new Vector2(0f, _cell.rect.height * hop);
            if (_bound && _player != null) _gear.Tick(_player.Pose(now));
        }

        private void Build(RectTransform cell)
        {
            _cell = cell;
            _group = cell.gameObject.AddComponent<CanvasGroup>();
            _group.blocksRaycasts = false;
            _group.interactable = false;
            // The victory hop moves the whole picture: no skeletal deformation is needed.
            _visual = UiFactory.CreateRect("Visual", cell);
            UiFactory.Stretch(_visual);
            _gear = HeroGearView.Create(_visual);
            _gear.Rect.gameObject.SetActive(false);
            _built = true;
        }

        private void Bind(Family family)
        {
            _family = family;
            _bound = true;
            _gear.Rect.gameObject.SetActive(true);
            _gear.Show(family, _towardLotus);
        }

        private void Begin(float now)
        {
            if (!_bound)
            {
                return;
            }

            _celebrationAt = now;
            // Alone on the stage it faces the player.
            _player = new HeroMotionPlayer(_family, now, front: true);
            _player.Celebrate(now, turn: _turn);
            Tick(now);
        }

        private void OnEnable()
        {
            if (_built && _celebrates)
            {
                Begin(Time.unscaledTime);
            }
        }

        private void Update()
        {
            if (_celebrates)
            {
                Tick(Time.unscaledTime);
            }
        }
    }
}
