using System;
using Bloomlings.Client.UI;
using Bloomlings.Client.UI.Design;
using UnityEngine;
using UnityEngine.UI;
using Bloomlings.Client.UI.Localization;

namespace Bloomlings.Client.UI.Screens
{
    /// <summary>Resume and one connected Restart / Settings / Home tray; leaving and restarting cost nothing.</summary>
    public sealed class PauseScreen : MonoBehaviour
    {
        private GameObject _root = null!;

        public bool IsOpen => _root.activeSelf;

        /// <param name="onSettings">Opens Settings over the pause card; null hides the button.</param>
        public static PauseScreen Create(Transform parent, Action onResume, Action onRestart, Action onLeave, Action? onSettings = null)
        {
            CardView card=UiKit.Card("PauseScreen",parent,Loc.T("pause.title"),PopupDesign.PauseContent,onResume);
            var screen=card.Root.AddComponent<PauseScreen>();screen._root=card.Root;
            Box body=card.Regions.Body;float u=DesignTokens.ScaleFor(UiKit.ScreenBox().Width,UiKit.ScreenBox().Height);
            Button resume=UiKit.PrimaryButton("Resume",card.Body,Loc.T("pause.resume"),onResume);
            UiKit.PlaceBox((RectTransform)resume.transform,PopupDesign.PauseResume(body,u),body);
            Box trayBox=PopupDesign.PauseTray(body,u);int count=onSettings != null ? 3 : 2;
            Box[] cells=ScreenLayout.Row(trayBox,count,0,float.MaxValue,false);
            // The owner's blue buttons (2026-12-16) over their names with no tray; the cream tray with the old glyphs while
            // their pictures are missing.
            if(NavigationArt.Get(GameNavigationDesign.Restart)!=null&&NavigationArt.Get(GameNavigationDesign.HomeButton)!=null&&NavigationArt.Get(GameNavigationDesign.Control("ui.settings")!)!=null)
            {
                UiKit.ControlCell(card.Body,cells[0],body,Loc.T("common.restart"),onRestart,"ui.restart");
                if(onSettings != null) UiKit.ControlCell(card.Body,cells[1],body,Loc.T("pause.settings"),onSettings,"ui.settings");
                UiKit.ControlCell(card.Body,cells[cells.Length-1],body,Loc.T("pause.home"),onLeave,"ui.home");
            }
            else
            {
                RectTransform tray=UiKit.NavigationBar("Actions",card.Body,count);
                UiKit.PlaceBox(tray,trayBox,body);
                UiKit.PopupCell(tray,cells[0],trayBox,Loc.T("common.restart"),onRestart,"ui.restart");
                if(onSettings != null) UiKit.PopupCell(tray,cells[1],trayBox,Loc.T("pause.settings"),onSettings,"ui.settings");
                UiKit.PopupCell(tray,cells[cells.Length-1],trayBox,Loc.T("pause.home"),onLeave,picture:"nav-home");
            }
            card.Root.SetActive(false);
            return screen;
        }

        public void Show() => _root.SetActive(true);

        public void Hide() => _root.SetActive(false);
    }
}
