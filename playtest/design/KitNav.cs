using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The bottom menu (spec 005 FR-030, contracts/look.md §6.7; Unity's <c>UiKit.BottomNav</c>): the wooden bar, its places'
    /// icons/captions (a locked one with its padlock badge) and the selected green inset, on Home and the four pages
    /// (the Store, the Wardrobe, the Leaderboard and the Scene Album, spec 007, whose icon wears the "!" while the album
    /// has news; the Wardrobe's until "My Glade" was opened once); and the notice a locked place's page shows
    /// (<see cref="LockedNotice"/>). It marks the slots it draws; screens only call it.
    /// </summary>
    public static partial class Kit
    {
        /// <summary>
        /// The common opaque console shields content and gestures across its full width; five live destinations share
        /// its surface. Selection, press feedback and lock routing remain independent of the panel artwork.
        /// </summary>
        public static void BottomNav(IPainter p,BottomNavRegions r,HomeLook look,Action<NavPlace> onSelect)
        {
            p.Mark("ui.nav.bar");p.Mark("ui.nav.medallion");p.Mark("ui.nav.illustrations");
            Box backing=GameNavigationDesign.NavBacking(r,p.Width);
            Box surface=GameNavigationDesign.NavSurface(r,p.Width);
            // Nothing is filled behind the plate (the owner, 2026-12-13): round it and under it the screen shows.
            var panelBorder=GameNavigationDesign.NavBorders(GameNavigationDesign.Console);
            SlicedSprite(p,GameNavigationDesign.Console,surface,panelBorder.X,panelBorder.Y);
            p.BlockInput(backing);
            // The owner's red menu of 2026-12-13 has no dividers between its places.
            for(int i=0;i<r.Places.Count;i++)
            {
                NavPlace place=r.Places[i];bool chosen=i==r.ActiveIndex;Box face=GameNavigationDesign.NavButton(r,i),touch=GameNavigationDesign.NavTouch(r,i);
                if(!chosen)Squash(p,face,Press(p,touch,true),tile:true);
                if(chosen){var border=GameNavigationDesign.NavBorders(GameNavigationDesign.Selected);SlicedSprite(p,GameNavigationDesign.Selected,face,border.X,border.Y);}
                Box icon=GameNavigationDesign.NavIcon(face,chosen);NavIcon(p,place,icon);
                if(chosen)ProfileGamePainter.Label(p,GameNavigationDesign.NavCaption(face),PlaytestText.T(GameNavigationDesign.NameKey(place)),GameNavigationDesign.Caption,NavigationSkin.TabLook(true),heightShare:.90f);
                if(chosen)p.BlockInput(touch);
                else
                {
                    if(!Client.UI.Design.BottomNav.IsOpen(place,look))NavLock(p,icon);
                    else if((place==NavPlace.Album&&look.AlbumNews)||(place==NavPlace.Wardrobe&&look.WardrobeNews))AlertBadge(p,AlbumRegions.NewsBadge(icon));
                    p.PopTransform();p.Hit(touch,()=>onSelect(place));
                }
            }
        }


        /// <summary>
        /// A place's icon (<see cref="Client.UI.Design.BottomNav.Slot"/>): the owner's picture (<see cref="OwnerPictures.NavIcon"/>) fitted
        /// into <paramref name="box"/>, or while it is missing the place's glyph in its color over a darker outline
        /// (<see cref="Client.UI.Design.BottomNav.Fallback"/>), 72% of the box.
        /// </summary>
        public static void NavIcon(IPainter p, NavPlace place, Box box)
        {
            p.Mark(Client.UI.Design.BottomNav.Slot(place));
            if (OwnerPicture(p, PainterBase.IconPrefix + OwnerPictures.NavIcon(place), box))
            {
                return;
            }

            (string shape, Rgba fill, Rgba line) = Client.UI.Design.BottomNav.Fallback(place);
            p.Mark(shape);
            Box glyph = Client.UI.Design.BottomNav.GlyphBox(box);
            Func<float, float, float> sdf = ShapeLibrary.Get(shape);
            p.ShapeOf(shape + "/line/0.07", (x, y) => sdf(x, y) - 0.07f, glyph, line);
            p.Shape(shape, glyph, fill);
        }

        /// <summary>
        /// A locked place's padlock badge (<c>ui.nav.lock</c>) on its icon <paramref name="icon"/>: the outfit cards'
        /// <see cref="LockBadge"/> in <see cref="Client.UI.Design.BottomNav.LockBox"/>, 0.34 of the icon's side at its lower
        /// right, inside the plank's band.
        /// </summary>
        public static void NavLock(IPainter p, Box icon)
        {
            p.Mark("ui.nav.lock");
            Box badge = Client.UI.Design.BottomNav.LockBox(icon);
            LockBadge(p, badge.CenterX, badge.CenterY, Client.UI.Design.BottomNav.LockDisc(badge));
        }

        /// <summary>
        /// The notice of a locked <paramref name="place"/> in <paramref name="area"/> (<c>ui.locked.notice</c>,
        /// <see cref="ScreenLayout.LockedNotice"/>; Unity's <c>UiKit.LockedNotice</c>): the place's icon
        /// (<see cref="NavIcon"/>) with the padlock badge on its lower right (<see cref="NavLock"/>), then "Available from
        /// level <paramref name="level"/>" in <c>type.title</c> <c>ink.brown</c> and "Keep playing to unlock it!" in
        /// <c>type.body</c> <c>ink.brown_soft</c>, each sized by its line and shrunk to its width. Never a touch target.
        /// </summary>
        public static void LockedNotice(IPainter p, Box area, NavPlace place, int level)
        {
            p.Mark("ui.locked.notice");
            LockedNoticeRegions r = ScreenLayout.LockedNotice(area);
            NavIcon(p, place, r.Icon);
            NavLock(p, r.Icon);
            NoticeLine(p, PlaytestText.F("locked.message", NumberText.Group(level)), r.Message, LockedNoticeRegions.MessageTextShare, T.Title, C.InkBrown);
            NoticeLine(p, PlaytestText.T("locked.hint"), r.Hint, LockedNoticeRegions.HintTextShare, T.Body, C.InkBrownSoft);
        }

        /// <summary>
        /// The notice of a <paramref name="place"/> whose page is still to come (<c>ui.locked.notice</c>, in the locked
        /// notice's layout; Unity's <c>LockedNoticeView.ShowSoon</c>): the place's icon without the padlock, then
        /// "New looks are coming soon!" and its hint. The Wardrobe's page since the owner removed the 3D Wardrobe on
        /// 2026-12-09. Never a touch target.
        /// </summary>
        public static void SoonNotice(IPainter p, Box area, NavPlace place)
        {
            p.Mark("ui.locked.notice");
            LockedNoticeRegions r = ScreenLayout.LockedNotice(area);
            NavIcon(p, place, r.Icon);
            NoticeLine(p, PlaytestText.T("wardrobe.soon_message"), r.Message, LockedNoticeRegions.MessageTextShare, T.Title, C.InkBrown);
            NoticeLine(p, PlaytestText.T("wardrobe.soon_hint"), r.Hint, LockedNoticeRegions.HintTextShare, T.Body, C.InkBrownSoft);
        }

        /// <summary>A line of the locked notice: <paramref name="share"/> of its box tall, shrunk to the box's width, centered.</summary>
        private static void NoticeLine(IPainter p, string text, Box line, float share, TypeStyle style, Rgba ink)
        {
            float scale = (line.Height * share) / p.U(style.Size);
            float width = p.MeasureText(text, style, scale);
            if (width > line.Width && width > 0f)
            {
                scale *= line.Width / width;
            }

            p.Text(text, line.CenterX, line.CenterY, style, ink, line.Width, scale, TextLook.Plain(ink));
        }
    }
}
