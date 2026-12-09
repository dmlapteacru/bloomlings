using System;
using Bloomlings.Client.UI.Design;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The bottom menu's Wardrobe place (Unity's <c>WardrobeScreen</c>): since the owner removed the 3D Wardrobe on
    /// 2026-12-09 (kept under <c>archive/wardrobe-3d/</c>) it is a "new looks are coming soon" page in the locked page's
    /// look: the pages' card frame with the place's icon and the notice (<see cref="Kit.SoonNotice"/>), the header and the
    /// bottom menu. The heroes always show their stock look; the profile's free frames stay in the profile.
    /// </summary>
    public static class WardrobeScreen
    {
        public static void Draw(IPainter p, DesignApp app)
        {
            HomeLook look = HomeScreen.Look(app);
            DesignApp.DrawBackdrop(p, BackdropScene.Home, app.Meta.CurrentLevel, OwnerPictures.Wardrobe);
            LockedPageRegions r = ScreenLayout.LockedPage(p.Width, p.Height, p.Insets);
            Kit.CardFrame(p, r.Panel);
            Kit.SoonNotice(p, r.Notice, NavPlace.Wardrobe);
            Kit.BottomNav(p, HomeScreen.Nav(p, NavPlace.Wardrobe), look, app.Navigate);
            Kit.PageHeader(p, r.Header, PlaytestText.T("wardrobe.title"), app.CloseWardrobe, app.ShownPetals, look.Store ? app.OpenStore : (Action?)null);
        }
    }
}
