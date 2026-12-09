using System;
using Bloomlings.Client.Gameplay.Themes;
using Bloomlings.Client.UI.Design;
using Bloomlings.Client.UI.Localization;
using UnityEngine;
using UnityEngine.UI;

namespace Bloomlings.Client.UI.Screens
{
    /// <summary>
    /// The bottom menu's Wardrobe place since the 3D-hero Wardrobe was removed (the owner, 2026-12-09; its code and art are in
    /// archive/wardrobe-3d/): the locked pages' look (<see cref="ScreenLayout.LockedPage"/>: the page header, the card frame
    /// and the notice with the place's icon) saying new looks are coming soon (<see cref="LockedNoticeView.ShowSoon"/>),
    /// with the bottom menu under it. The playtest's twin is its <c>WardrobeScreen</c>. Heroes keep their stock look.
    /// </summary>
    public sealed class WardrobeScreen : MonoBehaviour
    {
        private GameObject _root = null!;
        private PageHeaderView _header = null!;
        private Image _frame = null!;
        private LockedNoticeView _notice = null!;
        private BottomNavView? _nav;
        private Func<HomeLook>? _look;
        private Func<long>? _petals;
        private bool _store;
        private long _shownPetals = -1;
        public bool IsOpen => _root.activeSelf;

        public static WardrobeScreen Create(Transform parent, Func<long>? petals = null, Action? onStore = null,
            Action<NavPlace>? onNav = null, Func<HomeLook>? navLook = null)
        {
            Image root = UiFactory.CreateImage("Wardrobe", parent, null, Color.clear, raycast: true);
            UiFactory.Stretch(root.rectTransform);
            var s = root.gameObject.AddComponent<WardrobeScreen>();
            s._root = root.gameObject;
            s._look = navLook;
            s._petals = petals;
            s._store = onStore != null;
            BackdropView.Create(root.rectTransform, OwnerPictures.Wardrobe, BackdropScene.Home);
            s._frame = UiKit.CardFrame("SoonFrame", root.transform, false);
            s._notice = UiKit.LockedNotice("Soon", root.transform);
            if (onNav != null) s._nav = UiKit.BottomNav("BottomNav", root.transform, p => { if (p != NavPlace.Wardrobe) onNav(p); });
            s._header = UiKit.PageHeader(root.transform, Loc.T("wardrobe.title"), s.Hide, petals != null, onStore);
            root.gameObject.SetActive(false);
            return s;
        }

        /// <summary>Opens the page: "New looks are coming soon!".</summary>
        public void Show()
        {
            _root.SetActive(true);
            _shownPetals = -1;
            var f = UiKit.ScreenFrame();
            LockedPageRegions r = ScreenLayout.LockedPage(f.Width, f.Height, f.Insets);
            _header.Place(r.Header);
            UiKit.PlaceScreen(_frame.rectTransform, r.Panel);
            UiKit.PlaceScreen((RectTransform)_notice.transform, r.Notice);
            _notice.ShowSoon(NavPlace.Wardrobe);
            _nav?.Show(NavPlace.Wardrobe, _look?.Invoke() ?? HomeLook.All);
        }

        public void Hide() => _root.SetActive(false);

        private void Update()
        {
            // The header's Petals pill follows the balance; its "+" shows once the Store is open.
            if (_petals != null && _header.Petals != null)
            {
                long now = _petals();
                if (now != _shownPetals)
                {
                    _header.Petals.Show(now, _store && (_look == null || _look().Store));
                    _shownPetals = now;
                }
            }
        }
    }
}
