using System;
using Bloomlings.Client.Art;
using System.Collections.Generic;
using Bloomlings.Client.Gameplay.Themes;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Definitions;
using Bloomlings.Core.Slots;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Bloomlings.Client.UI.Localization;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI.Screens
{
    /// <summary>
    /// The gameplay screen of the design board's frames 7–9 (spec 002 FR-009, FR-010; spec 001 FR-068) in the reference
    /// layout (spec 005 FR-020, FR-021, contracts/look.md §6.1; the playtest's <c>LevelScreen</c>), top to bottom:
    /// <list type="bullet">
    /// <item><description>the top bar: the cream Pause button in its wood rim (0.13 W), the level on a wide wooden sign
    /// with ivy at both ends (0.42 W × 0.115 W) and the cream speed pill (0.2 W × 0.115 W);</description></item>
    /// <item><description>the HARD or SUPER HARD badge under the sign (a Super Hard level also tints the sign's
    /// letters);</description></item>
    /// <item><description>the board on the lawn inside its stone border, at most 0.86 W wide, with the thin entry strip of
    /// lawn under it (<see cref="FitBoard"/>; the Garden Entries have no arch);</description></item>
    /// <item><description>one parchment tray from the entry strip to the bottom of the screen, its rows on bands parted by
    /// grooves: the Waiting Slots, the four booster boxes (left out before the first booster unlocks) and the Source
    /// stacks, one column each, their pods one after another and never on each other (the owner's gameplay rule,
    /// 2026-10-03): three rows, four from 19.5:9.</description></item>
    /// </list>
    /// Everything sits over the level band's lawn. The regions come from the shared
    /// <see cref="ScreenLayout.ReferenceGameplay"/>, so the playtest and this client lay out alike; the views take their
    /// places from <see cref="SlotCells"/>, <see cref="PodGrid"/>, <see cref="BoosterCells"/> and <see cref="FitBoard"/>.
    /// There is no goals panel.
    /// </summary>
    public sealed class GameplayHud : MonoBehaviour
    {
        private BackdropView _backdrop = null!;
        private RectTransform _topBar = null!;
        private RectTransform _pause = null!;
        private RectTransform _speed = null!;
        private RectTransform _levelPill = null!;
        private GardenButton _levelFace = null!;
        private TextMeshProUGUI _level = null!;
        private Action<bool> _lightSpeed = null!;
        private GardenButton _badge = null!;
        private TextMeshProUGUI _badgeLabel = null!;
        private Image _tray = null!;
        private TextMeshProUGUI _toast = null!;
        private Image _toastPill = null!;
        private ReferenceGameplayRegions? _regions;
        private int _stackCount = 4;
        private int _boardWidth;
        private int _boardHeight;
        private bool _roundBoard;
        private bool _hasBadge;
        private bool _hasBoosters = true;
        private Box _boardBox;
        private float _toastUntil;
        private RectTransform _badgeHolder = null!;
        private CanvasGroup[]? _chrome;
        private float _chromeAlpha = 1f;

        /// <summary>
        /// The top bar (Pause, the level sign and the speed pill). It stays live under the win card: the card's shade lets
        /// taps through over it (FR-002).
        /// </summary>
        public RectTransform TopBar => _topBar;

        /// <summary>The lawn from the board's top to the entry strip's bottom across the safe width: the board's room.</summary>
        public RectTransform BoardArea { get; private set; } = null!;

        /// <summary>The Waiting Slots' row on the tray.</summary>
        public RectTransform SlotArea { get; private set; } = null!;

        /// <summary>The pod grid at the bottom of the tray: one column per Source stack (<see cref="PodGrid"/>).</summary>
        public RectTransform TrayArea { get; private set; } = null!;

        /// <summary>The row of the four booster boxes (frame 14).</summary>
        public RectTransform BoosterArea { get; private set; } = null!;

        /// <summary>The regions the screen was last laid out with (screen pixels, y down).</summary>
        public ReferenceGameplayRegions? Regions => _regions;

        /// <summary>Whether the player turned fast forward on (FR-069 as amended on 2026-10-06: 3×, ▶▶▶ lit).</summary>
        public bool FastForward { get; private set; }

        private bool _autoSpeed;

        public static GameplayHud Create(RectTransform root, Action onPause, Action<bool> onSpeedChanged)
        {
            var hud = root.gameObject.AddComponent<GameplayHud>();
            hud._backdrop = BackdropView.Create(root, BackdropScene.Gameplay);

            hud._topBar = UiFactory.CreateRect("TopBar", root);
            hud._pause = (RectTransform)UiKit.RoundIconButton("Pause", hud._topBar, "ui.pause", onPause).transform;
            hud._level = UiKit.LevelPill("Level", hud._topBar, out hud._levelFace);
            hud._level.text = Loc.F("common.level", 1);
            hud._levelPill = (RectTransform)hud._levelFace.transform;
            Button speed = UiKit.SpeedPill("Speed", hud._topBar, () =>
            {
                hud.FastForward = !hud.FastForward;
                hud.ShowSpeed();
                onSpeedChanged(hud.FastForward);
            }, out hud._lightSpeed);
            hud._speed = (RectTransform)speed.transform;

            // The badge sits in a holder over the whole screen that takes no taps.
            RectTransform badgeHolder = UiFactory.Stretch(UiFactory.CreateRect("BadgeHolder", root));
            hud._badgeHolder = badgeHolder;
            hud._badgeLabel = UiKit.Badge("Badge", badgeHolder, string.Empty, GardenLook.Red, out hud._badge);
            hud._badge.gameObject.SetActive(false);
            badgeHolder.gameObject.AddComponent<CanvasGroup>().blocksRaycasts = false;

            // The badge's letters at type.badge, centered on its face (at most 86% of it wide), as the playtest's Kit.Badge.
            TextMeshProUGUI badgeLabel = hud._badgeLabel;
            BoxLayout.On(hud._badge.Content).Watch(badgeLabel).Then(f => KitText.Place(badgeLabel, DesignTokens.Type.Badge, f.CenterX, f.CenterY, UiKit.Units(DesignTokens.Type.Badge.Size), f.Width * 0.86f));

            hud.BoardArea = UiFactory.CreateRect("BoardArea", root);

            // Only the waiting slots have a shared panel; boosters and pod columns stand over the existing backdrop.
            hud._tray = UiFactory.CreateImage("SlotPanel", root, null, Color.white);
            PictureFit.On(hud._tray, (w, h) => ProceduralSprites.Picture("gameplay.slot.panel", w, h, (pw, ph) => ShopBodyRaster.Framed(pw, ph, 0.20f, GameplaySkin.StoneRim, ShopBodyDesign.Card, 0.035f, true)));
            hud._tray.gameObject.AddComponent<CanvasGroup>().blocksRaycasts = false;

            hud.SlotArea = UiFactory.CreateRect("SlotArea", root);
            hud.BoosterArea = UiFactory.CreateRect("BoosterArea", root);
            hud.TrayArea = UiFactory.CreateRect("TrayArea", root);

            // A short message over the board's lower edge (a refused tap, a hint): a cream pill raised like the rows (spec 005
            // FR-047) with brown text.
            hud._toastPill = UiKit.CardFrame("Toast", root,false);
            hud._toast = UiKit.KitLabel("Text", hud._toastPill.transform, string.Empty, DesignTokens.Type.Body, TextLook.Plain(C.InkBrown));
            BoxLayout.On(hud._toastPill.rectTransform).Watch(hud._toast).Then(b => KitText.Place(hud._toast, DesignTokens.Type.Body, b.CenterX, b.CenterY - (b.Height * UiKit.RaisedRowSide * 0.5f), UiKit.Units(DesignTokens.Type.Body.Size), b.Width - UiKit.Units(40f)));
            hud._toastPill.gameObject.SetActive(false);
            hud.Layout(hasBadge: false, hasBoosters: true);
            return hud;
        }

        /// <summary>
        /// Places every region with the last level's stacks (four stacks before the first level); see
        /// <see cref="Layout(bool, bool, int)"/>.
        /// </summary>
        public void Layout(bool hasBadge, bool hasBoosters) => Layout(hasBadge, hasBoosters, _stackCount);

        /// <summary>
        /// Places every region for the coming level (data-model rules 1–3; spec 005 §6.1): a Hard or Super Hard badge takes
        /// a line under the sign; the booster row and its band of parchment are left out before any booster unlocks; the pod
        /// row holds one column per Source stack (<paramref name="stackCount"/>). The Garden Entries take no room (no arch).
        /// Call it before the board, slots and tray are built.
        /// </summary>
        public void Layout(bool hasBadge, bool hasBoosters, int stackCount, int boardWidth = 0, int boardHeight = 0)
        {
            _hasBadge = hasBadge;
            _hasBoosters = hasBoosters;
            _stackCount = Mathf.Max(0, stackCount);
            if (boardWidth > 0 && boardHeight > 0) { _boardWidth = boardWidth; _boardHeight = boardHeight; _roundBoard = false; }
            ReferenceGameplayRegions r = Compute(WaitingSlots.DefaultCount);
            _regions = r;
            (float w, float h, Insets _) = UiKit.ScreenFrame();
            var screen = new Box(0f, 0f, w, h);

            // The top bar (§6.1): Pause, the sign and the speed pill at the reference's sizes.
            UiKit.PlaceBox(_topBar, r.TopBar, screen);
            UiKit.PlaceBox(_pause, r.Pause, r.TopBar);
            UiKit.PlaceBox(_levelPill, r.Sign, r.TopBar);
            UiKit.PlaceBox(_speed, r.Speed, r.TopBar);

            // HARD or SUPER HARD under the sign; the board's lawn and its entry strip.
            UiKit.PlaceBox((RectTransform)_badge.transform, r.Badge, screen);
            UiKit.PlaceBox(BoardArea, r.BoardArea, screen);
            _boardBox = r.Board;

            // Compact slot panel; its images take no taps.
            Box frame = GameplaySkin.SlotPanel(r);
            UiKit.PlaceBox((RectTransform)_tray.transform, frame, screen);
            UiKit.PlaceBox(SlotArea, r.SlotRow, screen);
            UiKit.PlaceBox(TrayArea, r.PodRow, screen);
            UiKit.PlaceBox(BoosterArea, hasBoosters ? r.BoosterRow : r.SlotRow, screen);
            BoosterArea.gameObject.SetActive(hasBoosters);
            LayToast();
        }

        /// <summary>
        /// Places every region for a round level (spec 006): as <see cref="Layout(bool, bool, int, int, int)"/>, the slots and
        /// boosters aligned to the round board's fixed box (<see cref="ReferenceGameplayRegions.RoundBoard"/>, the owner's
        /// board of 2026-10-28), whatever the level's picture.
        /// </summary>
        public void LayoutRound(bool hasBadge, bool hasBoosters, int stackCount)
        {
            _roundBoard = true;
            Layout(hasBadge, hasBoosters, stackCount);
        }

        /// <summary>The reference regions for this level's badge, boosters and stacks with <paramref name="slotCount"/> Waiting Slots.</summary>
        private ReferenceGameplayRegions Compute(int slotCount)
        {
            (float w, float h, Insets insets) = UiKit.ScreenFrame();
            // A round level's screen has its own tray (spec 006 FR-064: three rows of pod cubes) and its bigger fixed board box.
            ReferenceGameplayRegions r = _roundBoard
                ? ScreenLayout.RoundGameplay(w, h, insets, _stackCount, slotCount, _hasBoosters, _hasBadge, badgeRoom: true)
                : ScreenLayout.ReferenceGameplay(w, h, insets, _stackCount, slotCount, _hasBoosters, _hasBadge);
            return _roundBoard ? ScreenLayout.AlignRound(r, r.RoundBoard)
                : _boardWidth > 0 && _boardHeight > 0 ? r.AlignControls(r.FitBoard(_boardWidth, _boardHeight)) : r;
        }

        /// <summary>
        /// The plates of <paramref name="count"/> Waiting Slots (the sixth one too once Extra Slot opened it) in
        /// <see cref="SlotArea"/>'s top-down canvas units: portrait plates spread evenly across the row (§6.1).
        /// </summary>
        public IReadOnlyList<Box> SlotCells(int count)
        {
            ReferenceGameplayRegions r = Compute(Mathf.Max(1, count));
            return Local(r.Slots, r.SlotRow);
        }

        /// <summary>
        /// The pod grid of <paramref name="stackCount"/> Source stacks (§6.1, <see cref="ReferenceGameplayRegions.Pod"/>) in
        /// <see cref="TrayArea"/>'s top-down canvas units (<see cref="InPodRow(ReferenceGameplayRegions)"/>).
        /// </summary>
        public ReferenceGameplayRegions PodGrid(int stackCount)
        {
            if (_regions == null || stackCount != _stackCount)
            {
                // A level laid out without its stacks: the columns for this many, in the same pod row.
                _stackCount = Mathf.Max(0, stackCount);
                _regions = Compute(WaitingSlots.DefaultCount);
            }

            return InPodRow(_regions);
        }

        /// <summary>
        /// The pod grid of <paramref name="r"/> in the top-down canvas units of a rect placed at its pod row: the columns,
        /// the pod row, the pods' heights, their gap and W, so <see cref="ReferenceGameplayRegions.Pod"/>,
        /// <see cref="ReferenceGameplayRegions.Chip"/> and <see cref="ReferenceGameplayRegions.Shows"/> give the pods' boxes
        /// there (the other regions stay in screen pixels).
        /// </summary>
        public static ReferenceGameplayRegions InPodRow(ReferenceGameplayRegions r) => InPodRow(r, 1f / Mathf.Max(0.0001f, UiKit.PixelsPerUnit));

        /// <summary>
        /// <see cref="InPodRow(ReferenceGameplayRegions)"/> at <paramref name="unitsPerPixel"/> canvas units per screen
        /// pixel (engine-free).
        /// </summary>
        public static ReferenceGameplayRegions InPodRow(ReferenceGameplayRegions r, float unitsPerPixel)
        {
            float k = unitsPerPixel;
            Box row = r.PodRow;
            Box InRow(Box b) => new Box((b.Left - row.Left) * k, (b.Top - row.Top) * k, (b.Right - row.Left) * k, (b.Bottom - row.Top) * k);
            var columns = new Box[r.Columns.Count];
            for (int i = 0; i < columns.Length; i++)
            {
                columns[i] = InRow(r.Columns[i]);
            }

            return r with
            {
                W = r.W * k,
                PodRow = InRow(row),
                Columns = columns,
                FrontHeight = r.FrontHeight * k,
                QueueHeight = r.QueueHeight * k,
                PodGap = r.PodGap * k,
            };
        }

        /// <summary>The four booster boxes in <see cref="BoosterArea"/>'s top-down canvas units (§6.1); none without boosters.</summary>
        public IReadOnlyList<Box> BoosterCells()
        {
            if (_regions == null || !_hasBoosters)
            {
                return Array.Empty<Box>();
            }

            return Local(_regions.Boosters, _regions.BoosterRow);
        }

        /// <summary>
        /// The board's layout in <see cref="BoardArea"/>'s own top-down canvas units (<paramref name="local"/> is its box):
        /// <see cref="ReferenceGameplayRegions.FitBoard"/>, the stone border at most 0.86 W wide (§6.1).
        /// </summary>
        public BoardLayout FitBoard(Box local, int width, int height)
        {
            if (_regions == null || _regions.BoardArea.Width <= 0f)
            {
                return BoardLayout.Fit(local, width, height);
            }

            // FitBoard reads only the board area (the safe width from the board's top to the entry strip's bottom) and W:
            // the same regions in the board area's own units.
            ReferenceGameplayRegions r = _regions;
            float scale = local.Width / r.BoardArea.Width;
            ReferenceGameplayRegions inArea = r with
            {
                Safe = local,
                W = r.W * scale,
                Board = new Box(local.Left, local.Top, local.Right, local.Top),
                EntryStrip = new Box(local.Left, local.Bottom, local.Right, local.Bottom),
            };
            return inArea.FitBoard(width, height);
        }

        /// <summary>Screen boxes in the top-down canvas units of a rect placed at <paramref name="area"/>.</summary>
        private static IReadOnlyList<Box> Local(IReadOnlyList<Box> boxes, Box area)
        {
            var local = new Box[boxes.Count];
            for (int i = 0; i < boxes.Count; i++)
            {
                local[i] = UiKit.ToLocal(boxes[i], area);
            }

            return local;
        }

        /// <summary>The toast: 96 units tall, as wide as its text plus 80 units (at most the board), 16 units above the board's bottom.</summary>
        private void LayToast()
        {
            (float w, float h, Insets _) = UiKit.ScreenFrame();
            float u = DesignTokens.ScaleFor(w, h);
            float height = 96f * u;
            float textWidth = KitText.Measure(_toast, UiKit.Units(DesignTokens.Type.Body.Size)) * UiKit.PixelsPerUnit;
            float width = Mathf.Min(_boardBox.Width, (textWidth > 0f ? textWidth : _boardBox.Width * 0.6f) + (80f * u));
            Box box = Box.FromCenter(_boardBox.CenterX, _boardBox.Bottom - (height / 2f) - (16f * u), width, height);
            UiKit.PlaceBox(_toastPill.rectTransform, box, new Box(0f, 0f, w, h));
        }

        /// <summary>The HARD or SUPER HARD badge under the level sign (FR-010); Normal levels show none.</summary>
        public void SetDifficulty(DifficultyClass difficulty, bool labelUnlocked)
        {
            bool show = labelUnlocked && difficulty != DifficultyClass.Normal;
            _badge.gameObject.SetActive(show);
            bool super = difficulty == DifficultyClass.SuperHard;

            // A Super Hard level tints the sign's letters badge.super_hard, darkened for the pale wood (§1.3); any other set
            // keeps them ink.brown.
            _levelFace.SetColors(show && super ? GardenLook.Lilac : GardenLook.Blue);
            if (show)
            {
                _badge.SetColors(super ? GardenLook.Purple : GardenLook.Red);
                _badgeLabel.text = super ? Loc.T("difficulty.super_hard") : Loc.T("difficulty.hard");
            }
        }

        /// <summary>
        /// The HUD's chrome at <paramref name="alpha"/> (spec 006 FR-044: when Auto starts the whole HUD fades away and leaves
        /// the board): the top bar, the badge, the slot panel, the slots, the boosters and the pod row; under 1 none of them
        /// takes a tap. The backdrop, the board's area and the toast stay.
        /// </summary>
        public void SetChromeAlpha(float alpha)
        {
            alpha = Mathf.Clamp01(alpha);
            if (_chrome == null)
            {
                var groups = new List<CanvasGroup>();
                foreach (Component part in new Component[] { _topBar, _badgeHolder, _tray, SlotArea, BoosterArea, TrayArea })
                {
                    CanvasGroup group = part.GetComponent<CanvasGroup>();
                    if (group == null)
                    {
                        group = part.gameObject.AddComponent<CanvasGroup>();
                    }

                    groups.Add(group);
                }

                _chrome = groups.ToArray();
            }
            else if (Mathf.Abs(alpha - _chromeAlpha) < 0.0001f)
            {
                return;
            }

            _chromeAlpha = alpha;
            bool live = alpha >= 1f;
            for (int i = 0; i < _chrome.Length; i++)
            {
                _chrome[i].alpha = alpha;
                _chrome[i].interactable = live;

                // The badge holder and the slot panel never take taps.
                _chrome[i].blocksRaycasts = live && i != 1 && i != 2;
            }
        }

        /// <summary>Sets fast forward without raising its callback (the saved default, FR-069).</summary>
        public void SetFastForward(bool on)
        {
            FastForward = on;
            ShowSpeed();
        }

        /// <summary>
        /// Whether the animation plays fast on its own (no pod can be tapped, GameplayController.RefreshSpeed): the pill is
        /// then lit whatever the toggle; the toggle itself stays as the player set it.
        /// </summary>
        public void ShowAutoSpeed(bool on)
        {
            _autoSpeed = on;
            ShowSpeed();
        }

        private void ShowSpeed() => _lightSpeed(FastForward || _autoSpeed);

        public void SetLevel(int levelNumber) => _level.text = Loc.F("common.level", NumberText.Group(levelNumber));

        /// <summary>A title in place of "Level N" (the Daily Challenge).</summary>
        public void SetTitle(string title) => _level.text = title;

        /// <summary>The level band's lawn (FR-066, spec 002 FR-008, spec 005 §4.2); visual only.</summary>
        public void SetTheme(BackgroundTheme? theme) => _backdrop.Show(theme);

        /// <summary>A short message for a refused tap, shown at once (SC-008).</summary>
        public void Toast(string message)
        {
            _toast.text = message;
            _toastPill.gameObject.SetActive(true);
            LayToast();
            _toastUntil = Time.unscaledTime + 1.2f;
        }

        private void Update()
        {
            if (_toastPill.gameObject.activeSelf && Time.unscaledTime > _toastUntil)
            {
                _toastPill.gameObject.SetActive(false);
            }
        }
    }
}
