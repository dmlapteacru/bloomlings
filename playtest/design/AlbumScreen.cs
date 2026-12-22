using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.Album;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The Scene Album page (spec 007-scene-album; the owner's UX of 2026-11-02, the owner's notebook mockup and pictures of
    /// 2026-12-16; Unity's <c>AlbumScreen</c> keeps the earlier card until it is ported), a place of the bottom menu in the
    /// Collection's place:
    /// <list type="bullet">
    /// <item><description>the pages' header (back, the "Scene Album" sign) with All Scenes' blue button at the right and its
    /// red count of new pictures;</description></item>
    /// <item><description>the owner's notebook (<see cref="AlbumNotebook"/>): on its page the scene's name and "1 / 6", the
    /// owner's layered scene contain-fitted with round corners (locked objects grey at 82 %, open ones in colour, new reveals
    /// coming back to colour), the objects' medallions (tappable, the green check on the open ones, a new picture's gently
    /// pulsing) over the progress bar with "1 / 4" running into the scene chest (dimmed while the scene fills, glowing and
    /// hopping when complete, the check once claimed; a tap opens its tooltip with the contents and the green Claim when
    /// ready);</description></item>
    /// <item><description>the owner's turn arrows over the notebook's sides: green where the album turns, cream at its ends,
    /// a red dot over one when new pictures lie that way; they or a horizontal swipe turn one page, never cycling: the page
    /// folds over from its bottom right corner to the rings, the next scene under it (a turn back brings the page back over),
    /// <see cref="Turn"/>;</description></item>
    /// <item><description>All Scenes (<see cref="Contents"/>): every scene of the album on cards two to a row, its picture, its
    /// name and its count; "N NEW" on a red ribbon, a green line and the check once collected and seen (the chest while its
    /// reward waits), the gold padlock on a scene not available yet; a tap on an available one opens the album on it;</description></item>
    /// <item><description>a tapped object (its alpha, never its transparent area) or medallion: a golden outline and the
    /// object sheet from the bottom (the colour preview, the name, "Unlocks after Level N" and "Next level: M" with
    /// "Continue playing", or "Level N completed"), closed by its ×, a swipe down or a tap outside; the page shrinks over it
    /// when the sheet would cover the object.</description></item>
    /// </list>
    /// Before L27 the page shows the locked notice. It only draws and calls <see cref="DesignApp"/> and the album service.
    /// </summary>
    public static class AlbumScreen
    {
        public static void Draw(IPainter p, DesignApp app)
        {
            HomeLook look = HomeScreen.Look(app);
            AlbumService album = app.Meta.Album;
            // The owner's blue page with rows of sprouts, as the Leaderboard and the Shop (the owner's word of 2026-12-19).
            Kit.SproutBackdrop(p);
            IReadOnlyList<AlbumScene> shown = album.Shown;
            bool sheetOpen = app.AlbumSheet != null;
            app.AlbumMoving = false;
            if (!BottomNav.IsOpen(NavPlace.Album, look) || shown.Count == 0)
            {
                var locked = ScreenLayout.LockedPage(p.Width, p.Height, p.Insets);
                Kit.CardFrame(p, locked.Panel);
                Kit.LockedNotice(p, locked.Notice, NavPlace.Album, app.UnlockLevel(NavPlace.Album));
                Kit.BottomNav(p, HomeScreen.Nav(p, NavPlace.Album), look, app.Navigate);
                Kit.PageHeader(p, locked.Header, PlaytestText.T("album.heading"));
                return;
            }

            if (app.AlbumContents)
            {
                Contents(p, app, album, look);
                return;
            }

            int index = Math.Max(0, Math.Min(shown.Count - 1, app.AlbumIndex));
            int total = album.All.Count;
            AlbumScene scene = shown[index];
            AlbumSceneView view = album.View(scene);
            AlbumNotebookRegions n = AlbumNotebook.Page(p.Width, p.Height, p.Insets, scene.CanvasWidth, scene.CanvasHeight);
            AlbumRegions r = n.Page;
            AlbumSheetRegions sheet = AlbumLook.Sheet(p.Width, p.Height, p.Insets);

            // The page turn: for its moment the turning page is drawn over the one under it (Turn), then the page lies still.
            (int step, float since) = app.AlbumTurn;
            bool turning = step != 0 && since < AlbumNotebook.TurnSeconds && index - step >= 0 && index - step < shown.Count;
            app.AlbumMoving |= turning;

            // The page, shrunk about its top's middle while the sheet would cover the chosen object.
            AlbumObjectView? chosen = sheetOpen ? view.Find(app.AlbumSheet!) : null;
            float lift = 1f;
            if (chosen != null)
            {
                Box layer = AlbumLook.LayerBox(r.Scene, scene.CanvasWidth, chosen.Item.X, chosen.Item.Y, chosen.Item.Width, chosen.Item.Height);
                lift = AlbumLook.LiftAt(AlbumLook.Lift(r.Card, layer.Bottom, sheet.Top, r.W), app.AlbumSheetSince);
                app.AlbumMoving |= app.AlbumSheetSince < 1f;
            }

            (IReadOnlyList<string> reveals, float revealSince) = app.AlbumReveals;
            app.AlbumMoving |= reveals.Count > 0;
            AlbumChestState chest = AlbumLook.ChestState(view.Complete, view.RewardClaimed);
            app.AlbumMoving |= chest == AlbumChestState.Ready || (app.AlbumTipOpen && app.AlbumTipSince < AlbumLook.TipSeconds + .1f);
            Notebook(p, n.Notebook, n.Scale);
            if (turning)
            {
                Turn(p, app, album, shown, n, index, step, since, total, reveals, revealSince);
            }
            else
            {
                p.PushTransform(0f, 0f, lift, n.Content.CenterX, n.Content.Top);
                p.PushClip(n.Content);
                PageContent(p, app, n, scene, view, index, total, sheetOpen ? null : app.OpenAlbumObject, reveals, revealSince, chosen?.Item.Id, app.AlbumSheetSince);
                p.PopClip();
                p.PopTransform();
            }

            // The arrows over the notebook's sides (green where the album turns, cream at its ends) with their red dots.
            Arrow(p, n, false, index > 0, album.NewsBefore(index), index > 0 && !sheetOpen ? () => app.TurnAlbum(-1) : (Action?)null);
            Arrow(p, n, true, index < shown.Count - 1, album.NewsAfter(index), index < shown.Count - 1 && !sheetOpen ? () => app.TurnAlbum(1) : (Action?)null);

            // A horizontal swipe on the page turns it (registered after the content, so it never taps).
            if (!sheetOpen)
            {
                p.Scroll(new Box(r.Safe.Left, n.Title.Bottom, r.Safe.Right, r.Strip.Top), index > 0 ? () => app.TurnAlbum(-1) : (Action?)null, index < shown.Count - 1 ? () => app.TurnAlbum(1) : (Action?)null);
            }

            Kit.BottomNav(p, HomeScreen.Nav(p, NavPlace.Album), look, app.Navigate);
            Header(p, r.Header, n.Contents, "ui.album.scenes", sheetOpen ? null : app.OpenAlbumContents, album.NewCount);
            if (chosen != null)
            {
                Sheet(p, app, sheet, scene, chosen, album.NextLevel);
            }
            else if (app.AlbumTipOpen)
            {
                ChestTip(p, app, r, album, chest, index > 0 ? () => app.TurnAlbum(-1) : (Action?)null, index < shown.Count - 1 ? () => app.TurnAlbum(1) : (Action?)null);
            }

            if (app.HomeToastText != null)
            {
                Kit.Toast(p, new Box(r.Safe.Left, n.Content.Top, r.Safe.Right, r.Strip.Top), app.HomeToastText);
            }
        }

        /// <summary>
        /// The header: the "Scene Album" sign (no back since the owner's word of 2026-12-16, as long as the room to the button
        /// allows, <see cref="PageHeader.Title"/>) and the blue button at the right (<paramref name="shape"/>: All Scenes'
        /// four squares with the red <paramref name="count"/> of new pictures, or the book back to the page).
        /// </summary>
        private static void Header(IPainter p, PageHeader header, Box button, string shape, Action? tap, int count)
        {
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            Kit.WoodSign(p, header.Title(safe, null, button.Left), PlaytestText.T("album.heading"), T.Title, SignDecor.Ivy, ivyScale: PageHeader.IvyScale);
            p.Mark(shape);
            string? picture = GameNavigationDesign.Control(shape);
            bool own = picture != null && p.HasSprite(picture);
            Kit.RoundButton(p, button.CenterX, button.CenterY, button.Width, own ? shape : shape == "ui.album.book" ? "ui.panel" : "ui.grid", tap);
            if (count > 0)
            {
                float side = button.Width * .42f;
                CountBadge(p, Box.FromCenter(button.Right - (button.Width * .1f), button.Top + (button.Width * .1f), side, side), NumberText.Group(count));
            }
        }

        /// <summary>The red count of new pictures (<c>ui.album.counter</c>): the "!" badge's red ball in its white ring with white digits.</summary>
        private static void CountBadge(IPainter p, Box disc, string text)
        {
            p.Mark("ui.album.counter");
            float size = disc.Width;
            Box outer = disc.Inset(-size * .1f);
            Kit.SoftShadow(p, outer, outer.Width / 2f, .25f, .06f);
            p.FillCircle(disc.CenterX, disc.CenterY, outer.Width / 2f, Rgba.White);
            ColorSet red = GardenLook.Red;
            p.Picture("ui.badge.ball/red", disc, (w, h) => UiRaster.Ball(Math.Min(w, h), red.Face, red.Top, red.Lip, red.Line));
            float scale = size * .62f / p.U(T.Badge.Size);
            float measured = p.MeasureText(text, T.Badge, scale);
            if (measured > size * .8f)
            {
                scale *= size * .8f / measured;
            }

            p.Text(text, disc.CenterX, disc.CenterY + (size * .02f), T.Badge, Rgba.White, size, scale, TextLook.OnColor(red));
        }

        /// <summary>
        /// The owner's notebook (<c>ui.album.notebook</c>): its picture's three bands (the top and the bottom whole, the middle
        /// stretched) and the three rings laid on its cover; a parchment card stands in while the picture is missing.
        /// </summary>
        private static void Notebook(IPainter p, Box notebook, float scale)
        {
            p.Mark("ui.album.notebook");
            string frame = PainterBase.AlbumPrefix + AlbumNotebook.FramePicture;
            if (!p.HasSprite(frame))
            {
                Kit.CardFrame(p, notebook);
                return;
            }

            foreach ((Box source, Box target) in AlbumNotebook.Frame(notebook, scale))
            {
                p.SpritePart(frame, source, target);
            }

            Rings(p, notebook, scale);
        }

        /// <summary>The notebook's three rings, laid on its cover (and over a turning page).</summary>
        private static void Rings(IPainter p, Box notebook, float scale)
        {
            string ring = PainterBase.AlbumPrefix + AlbumNotebook.RingPicture;
            if (p.HasSprite(ring))
            {
                foreach (Box box in AlbumNotebook.Rings(notebook, scale))
                {
                    p.Sprite(ring, box);
                }
            }
        }

        /// <summary>
        /// The page turn (<c>ui.album.turn</c>; the owner's word of 2026-12-16, «надо сделать анимацию перелистывания»): the
        /// top page of the two (the one left behind on a turn forward, the one coming back on a turn back) is folded along
        /// <see cref="AlbumNotebook.Fold"/>, its bottom right corner lifting first and the fold sweeping over to the rings (or
        /// back from them). Drawn in order: the page under it; the shadow the turning page casts along the fold; the turning
        /// page's part still lying (the notebook's paper again, with its scene); the folded part's soft shadow on it; the
        /// folded part itself, its mirror image showing the page's back (deeper paper, light along the fold, a thin edge),
        /// kept right of the rings, where the page goes over; and the rings over everything. Taps wait until it lies.
        /// </summary>
        private static void Turn(IPainter p, DesignApp app, AlbumService album, IReadOnlyList<AlbumScene> shown, AlbumNotebookRegions n, int index, int step, float since,
            int total, IReadOnlyList<string> reveals, float revealSince)
        {
            p.Mark("ui.album.turn");
            int from = index - step;
            int top = Math.Min(index, from);
            int under = Math.Max(index, from);
            float eased = AlbumNotebook.Turned(since);
            float turned = step > 0 ? eased : 1f - eased;
            Box sheet = AlbumNotebook.Sheet(n.Notebook, n.Scale);
            float radius = AlbumNotebook.SheetRadius * n.Scale;
            PageFold fold = AlbumNotebook.Fold(sheet, turned);
            float big = p.Width + p.Height;
            float w = n.W;

            // The page under it, its scene in place.
            ShownPage(p, app, album, shown, n, under, index, total, reveals, revealSince);

            // The shadow along the fold on the page under it: deepest at the fold, widest half way through the turn.
            float shadow = (float)Math.Round(AlbumNotebook.ShadowWidth(turned, w));
            if (shadow >= 1f)
            {
                p.PushClipRound(sheet, radius);
                Side(p, fold, true, big);
                Across(p, fold, 0f, shadow, big, C.InkBrown.WithAlpha(.42f), C.InkBrown.WithAlpha(0f));
                EndSide(p);
                p.PopClip();
            }

            // The turning page's part still lying: the notebook's paper again, and its scene on it.
            p.PushClipRound(sheet, radius);
            Side(p, fold, false, big);
            Paper(p, n.Notebook, n.Scale);
            ShownPage(p, app, album, shown, n, top, index, total, reveals, revealSince);
            EndSide(p);
            p.PopClip();

            // The folded part: kept right of the rings (where the page goes over them) and within the sheet's height.
            p.PushClip(new Box(sheet.Left, sheet.Top, p.Width, sheet.Bottom));
            float soft = w * .012f;
            for (int i = 2; i >= 1; i--)
            {
                // Its soft shadow on the lying part, a little down and to the left.
                p.PushTransform(-soft * i * .6f, soft * i, 1f, 0f, 0f);
                Folded(p, fold, sheet, radius, big, () => p.FillRound(sheet, radius, C.InkBrown.WithAlpha(.09f)));
                p.PopTransform();
            }

            Folded(p, fold, sheet, radius, big, () =>
            {
                p.FillRound(sheet, radius, C.AlbumPageBack);
                float light = (float)Math.Round(w * AlbumNotebook.TurnFoldLightShare);
                Across(p, fold, 0f, light, big, C.AlbumPageFold.WithAlpha(.95f), C.AlbumPageFold.WithAlpha(0f));
                Across(p, fold, 0f, (float)Math.Round(w * .012f), big, C.InkBrown.WithAlpha(.10f), C.InkBrown.WithAlpha(0f));
                p.StrokeRound(sheet, radius, w * AlbumNotebook.TurnEdgeShare * 2f, C.AlbumPageEdge);
            });
            p.PopClip();
            Rings(p, n.Notebook, n.Scale);
        }

        /// <summary>
        /// Scene <paramref name="at"/>'s page content on the notebook during a turn, clipped to the page, without taps: the
        /// shown scene (<paramref name="index"/>) with its new reveals still waiting, any other as it was.
        /// </summary>
        private static void ShownPage(IPainter p, DesignApp app, AlbumService album, IReadOnlyList<AlbumScene> shown, AlbumNotebookRegions n, int at, int index, int total,
            IReadOnlyList<string> reveals, float revealSince)
        {
            AlbumScene scene = shown[at];
            AlbumNotebookRegions page = AlbumNotebook.Page(p.Width, p.Height, p.Insets, scene.CanvasWidth, scene.CanvasHeight);
            p.PushClip(n.Content);
            PageContent(p, app, page, scene, album.View(scene), at, total, null, at == index ? reveals : Array.Empty<string>(), at == index ? revealSince : 10f, null, 0f);
            p.PopClip();
        }

        /// <summary>The notebook's picture alone (no rings): the paper of a turning page's lying part.</summary>
        private static void Paper(IPainter p, Box notebook, float scale)
        {
            string frame = PainterBase.AlbumPrefix + AlbumNotebook.FramePicture;
            if (!p.HasSprite(frame))
            {
                Kit.CardFrame(p, notebook);
                return;
            }

            foreach ((Box source, Box target) in AlbumNotebook.Frame(notebook, scale))
            {
                p.SpritePart(frame, source, target);
            }
        }

        /// <summary>
        /// Draws <paramref name="draw"/> (in the page's own place) folded over: clipped to the sheet's part on the fold's
        /// turned side, then mirrored across the fold.
        /// </summary>
        private static void Folded(IPainter p, PageFold fold, Box sheet, float radius, float big, Action draw)
        {
            p.PushRotate(fold.Degrees, fold.X, fold.Y);
            p.PushSquash(-1f, 1f, fold.X, fold.Y);
            p.PushRotate(-fold.Degrees, fold.X, fold.Y);
            p.PushClipRound(sheet, radius);
            Side(p, fold, true, big);
            draw();
            EndSide(p);
            p.PopClip();
            p.PopTransform();
            p.PopTransform();
            p.PopTransform();
        }

        /// <summary>Clips what follows to one side of the fold (its turned side, or the lying one) until <see cref="EndSide"/>.</summary>
        private static void Side(IPainter p, PageFold fold, bool turned, float big)
        {
            p.PushRotate(fold.Degrees, fold.X, fold.Y);
            p.PushClip(turned ? new Box(fold.X, fold.Y - big, fold.X + big, fold.Y + big) : new Box(fold.X - big, fold.Y - big, fold.X, fold.Y + big));
            p.PushRotate(-fold.Degrees, fold.X, fold.Y);
        }

        private static void EndSide(IPainter p)
        {
            p.PopTransform();
            p.PopClip();
            p.PopTransform();
        }

        /// <summary>
        /// A band along the fold from <paramref name="near"/> to <paramref name="far"/> pixels on its turned side, shading
        /// from <paramref name="atNear"/> to <paramref name="atFar"/> straight across the fold.
        /// </summary>
        private static void Across(IPainter p, PageFold fold, float near, float far, float big, Rgba atNear, Rgba atFar)
        {
            if (far <= near)
            {
                return;
            }

            // Turned a quarter less than the fold, the band's top is along the fold and its height runs straight across it.
            p.PushRotate(fold.Degrees - 90f, fold.X, fold.Y);
            p.FillRoundGradient(new Box(fold.X - big, fold.Y + near, fold.X + big, fold.Y + far), 0f, atNear, atFar);
            p.PopTransform();
        }

        /// <summary>
        /// A turn arrow (<c>ui.album.arrow</c>): the owner's green arrow where the album turns, the cream one at its end (no
        /// tap); a red dot over its outer top corner when new pictures lie that way.
        /// </summary>
        private static void Arrow(IPainter p, AlbumNotebookRegions n, bool next, bool active, bool news, Action? tap)
        {
            p.Mark("ui.album.arrow");
            Box box = next ? n.Next : n.Previous;
            string picture = PainterBase.AlbumPrefix + AlbumNotebook.ArrowPicture(next, active);
            if (!p.HasSprite(picture))
            {
                Kit.ArrowButton(p, box.CenterX, box.CenterY, box.Width, next, tap);
            }
            else
            {
                Kit.Squash(p, box, Kit.Press(p, box, tap != null));
                p.Sprite(picture, box);
                p.PopTransform();
                if (tap != null)
                {
                    p.Hit(n.ArrowTouch(next), tap);
                }
            }

            if (news)
            {
                Dot(p, n.Dot(next));
            }
        }

        /// <summary>The red dot of new pictures (<c>ui.album.dot</c>): a glossy red ball in a white ring.</summary>
        private static void Dot(IPainter p, Box disc)
        {
            p.Mark("ui.album.dot");
            Box outer = disc.Inset(-disc.Width * .14f);
            Kit.SoftShadow(p, outer, outer.Width / 2f, .25f, .06f);
            p.FillCircle(disc.CenterX, disc.CenterY, outer.Width / 2f, Rgba.White);
            ColorSet red = GardenLook.Red;
            p.Picture("ui.badge.ball/red", disc, (w, h) => UiRaster.Ball(Math.Min(w, h), red.Face, red.Top, red.Lip, red.Line));
        }

        /// <summary>
        /// A page's content on the notebook: the scene's name and "i / N", the scene with round corners in a thin white rim,
        /// and under it the medallions, the progress bar and the chest. Taps only on the shown page (<paramref name="tap"/>).
        /// </summary>
        private static void PageContent(IPainter p, DesignApp app, AlbumNotebookRegions n, AlbumScene scene, AlbumSceneView view, int index, int total, Action<string>? tap,
            IReadOnlyList<string> reveals, float revealSince, string? chosen, float chosenSince)
        {
            AlbumRegions r = n.Page;
            ProfileGamePainter.Label(p, n.TitleName, PlaytestText.T(scene.TitleKey), ProfileGameDesign.Name, heightShare: .8f);
            ProfileGamePainter.Label(p, n.TitleIndex, PlaytestText.F("album.count", index + 1, total), ProfileGameDesign.Item, heightShare: .62f);
            p.Mark("ui.album.scene");
            float radius = r.W * AlbumNotebook.SceneRadiusShare;
            float rim = r.W * .007f;
            Kit.SoftShadow(p, r.Scene.Inset(-rim), radius + rim, .18f, .02f);
            p.FillRound(r.Scene.Inset(-rim), radius + rim, Rgba.White);
            SceneLayers(p, r.W, scene, view, r.Scene, radius, reveals, revealSince, chosen, chosenSince, false);
            if (tap != null)
            {
                // A tap on the scene chooses the topmost object under the finger by its alpha; a transparent area chooses none.
                Box sceneBox = r.Scene;
                p.Hit(sceneBox, () =>
                {
                    var boxes = new List<Box>();
                    foreach (AlbumObject item in scene.Objects)
                    {
                        boxes.Add(AlbumLook.LayerBox(sceneBox, scene.CanvasWidth, item.X, item.Y, item.Width, item.Height));
                    }

                    (float x, float y) = p.TapPoint;
                    int hit = AlbumLook.HitObject(boxes, i => p.SpriteAlpha(PainterBase.AlbumPrefix + scene.Objects[i].Layer), x, y);
                    if (hit >= 0)
                    {
                        tap(scene.Objects[hit].Id);
                    }
                });
            }

            AlbumChestState chest = AlbumLook.ChestState(view.Complete, view.RewardClaimed);
            for (int i = 0; i < view.Objects.Count; i++)
            {
                AlbumObjectView item = view.Objects[i];
                Box disc = r.Medallion(i, view.Objects.Count);
                int reveal = IndexOf(reveals, item.Item.Id);
                bool open = item.Open && (reveal < 0 || AlbumLook.Reveal(revealSince, reveal) >= 1f);
                float pulse = reveal >= 0 ? AlbumNotebook.Pulse(revealSince) : 1f;
                p.PushTransform(0f, 0f, pulse, disc.CenterX, disc.CenterY);
                Medallion(p, disc, PainterBase.AlbumPrefix + item.Item.Layer, open, item.Item.Id == chosen);
                p.PopTransform();
                if (tap != null)
                {
                    string id = item.Item.Id;
                    p.Hit(r.MedallionTouch(i, view.Objects.Count), () => tap(id));
                }
            }

            float share = AlbumLook.BarShare(view.OpenCount, view.Total, CountOpen(view, reveals), revealSince);
            ProgressBar(p, r, share, PlaytestText.F("album.count", view.OpenCount, view.Total));
            Chest(p, r, chest, revealSince, tap != null ? app.ToggleAlbumChest : (Action?)null);
        }

        /// <summary>
        /// A scene's background, contact layer and objects back to front in <paramref name="sceneBox"/>, clipped to its round
        /// corners: a locked object grey at 82 %, an open one in colour, a new reveal crossfading from grey to colour, the
        /// chosen object's golden outline; every object in colour when <paramref name="colour"/> (All Scenes' pictures).
        /// </summary>
        private static void SceneLayers(IPainter p, float w, AlbumScene scene, AlbumSceneView? view, Box sceneBox, float radius,
            IReadOnlyList<string>? reveals, float revealSince, string? chosen, float chosenSince, bool colour, Box? clip = null)
        {
            p.PushClipRound(clip ?? sceneBox, radius);
            string background = PainterBase.AlbumPrefix + scene.Background;
            if (p.HasSprite(background))
            {
                p.Sprite(background, sceneBox);
            }
            else
            {
                p.FillRect(sceneBox, C.CreamTop);
            }

            // The event packs' contact layer: shadows and joins, always in colour, under the objects.
            if (scene.Contact is { } contact && p.HasSprite(PainterBase.AlbumPrefix + contact.Layer))
            {
                p.Sprite(PainterBase.AlbumPrefix + contact.Layer, AlbumLook.LayerBox(sceneBox, scene.CanvasWidth, contact.X, contact.Y, contact.Width, contact.Height));
            }

            foreach (AlbumObject item in scene.Objects)
            {
                Box layer = AlbumLook.LayerBox(sceneBox, scene.CanvasWidth, item.X, item.Y, item.Width, item.Height);
                string name = PainterBase.AlbumPrefix + item.Layer;
                if (item.Id == chosen)
                {
                    Outline(p, name, layer, w * AlbumLook.OutlineShare, AlbumLook.OutlineAlpha(chosenSince));
                }

                bool open = colour || view?.Find(item.Id)?.Open == true;
                int reveal = reveals == null ? -1 : IndexOf(reveals, item.Id);
                Layer(p, name, layer, !open ? 0f : reveal >= 0 ? AlbumLook.Reveal(revealSince, reveal) : 1f);
            }

            p.PopClip();
        }

        /// <summary>
        /// All Scenes (<c>ui.album.contents</c>), the album's contents: the header with the book back to the page, the notebook
        /// with "All Scenes" and every scene of the album on a card (<see cref="ContentsCard"/>), the list scrolling when the
        /// cards take more than the page.
        /// </summary>
        private static void Contents(IPainter p, DesignApp app, AlbumService album, HomeLook look)
        {
            p.Mark("ui.album.contents");
            AlbumContentsRegions c = AlbumNotebook.Contents(p.Width, p.Height, p.Insets);
            IReadOnlyList<AlbumScene> all = album.All;
            Notebook(p, c.Notebook, c.Scale);
            ProfileGamePainter.Label(p, c.Title, PlaytestText.T("album.all_scenes"), ProfileGameDesign.Name, heightShare: .8f);
            float maximum = c.Maximum(all.Count);
            app.AlbumContentsScroll = Math.Max(0f, Math.Min(maximum, app.AlbumContentsScroll));
            float offset = app.AlbumContentsScroll;
            bool waiting = false;
            p.PushClip(new Box(c.Notebook.Left, c.Viewport.Top, c.Notebook.Right, c.Viewport.Bottom));
            for (int i = 0; i < all.Count; i++)
            {
                Box card = c.Card(i, offset);
                if (card.Bottom < c.Viewport.Top || card.Top > c.Viewport.Bottom)
                {
                    continue;
                }

                int index = i;
                bool available = album.IsAvailable(i);
                waiting |= ContentsCard(p, c, card, all[i], available ? album.View(all[i]) : null, app.AlbumContentsSince, available ? () => app.OpenAlbumAt(index) : (Action?)null);
            }

            p.PopClip();
            app.AlbumMoving = waiting;
            p.VerticalScroll(c.Viewport, dy => app.AlbumContentsScroll = Math.Max(0f, Math.Min(maximum, app.AlbumContentsScroll - dy)));
            Kit.BottomNav(p, HomeScreen.Nav(p, NavPlace.Album), look, app.Navigate);
            Header(p, c.Header, c.Book, "ui.album.book", app.CloseAlbumContents, 0);
            if (app.HomeToastText != null)
            {
                Kit.Toast(p, c.Viewport, app.HomeToastText);
            }
        }

        /// <summary>
        /// A scene's card in All Scenes (<c>ui.album.contents.card</c>): a raised cream card with the scene's picture in colour,
        /// cropped round its objects, in a thin white rim, its name and its count on the lime pill; "N NEW" on the red ribbon
        /// while it has new pictures; once collected and seen the bright green line round the card and the check, or the
        /// gently hopping chest while its reward waits; a scene not available yet (<paramref name="view"/> null) with the gold
        /// padlock and no count. Returns whether something on it moves.
        /// </summary>
        private static bool ContentsCard(IPainter p, AlbumContentsRegions c, Box card, AlbumScene scene, AlbumSceneView? view, float seconds, Action? tap)
        {
            p.Mark("ui.album.contents.card");
            float w = c.W;
            bool locked = view == null;
            int fresh = view?.NewCount ?? 0;
            bool done = view != null && view.Complete && fresh == 0;
            bool waiting = done && !view!.RewardClaimed;
            float depth = Kit.Press(p, c.Touch(card), tap != null);
            Kit.Squash(p, card, depth);
            float radius = card.Width * .085f;
            if (done)
            {
                // A scene collected and seen: the bright green line round its card.
                Box line = card.Inset(-w * .0055f);
                p.FillRound(line, radius + (w * .0055f), C.AlbumDone);
            }

            Kit.RaisedRow(p, card, radius);
            Box thumb = c.Thumb(card);
            float thumbRadius = thumb.Width * .085f;
            float rim = w * .006f;
            p.FillRound(thumb.Inset(-rim), thumbRadius + rim, Rgba.White);
            SceneLayers(p, w, scene, view, AlbumNotebook.ThumbScene(thumb, scene), thumbRadius, null, 0f, null, 0f, true, thumb);
            if (locked)
            {
                p.Mark("ui.album.padlock");
                Box padlock = c.Padlock(card);
                string picture = PainterBase.AlbumPrefix + AlbumNotebook.PadlockPicture;
                if (p.HasSprite(picture))
                {
                    (int Width, int Height)? size = p.SpriteSize(picture);
                    p.Sprite(picture, AlbumLook.Fit(padlock, size?.Width ?? 1, size?.Height ?? 1));
                }
                else
                {
                    p.Shape("ui.lock", padlock, C.MedalGold);
                }
            }

            ProfileGamePainter.Label(p, c.Name(card, locked), PlaytestText.T(scene.TitleKey), ProfileGameDesign.Name, heightShare: .74f);
            if (!locked)
            {
                Box pill = c.Pill(card);
                p.FillRound(pill, pill.Height / 2f, C.AlbumPillLine);
                p.FillRound(pill.Inset(w * .004f), (pill.Height / 2f) - (w * .004f), C.AlbumPill);
                ProfileGamePainter.Label(p, pill, PlaytestText.F("album.count", view!.OpenCount, view.Total), ProfileGameDesign.Item, heightShare: .7f);
            }

            if (fresh > 0)
            {
                NewRibbon(p, c, card, PlaytestText.F("album.new_count", fresh));
            }
            else if (done)
            {
                Box badge = c.Badge(card);
                if (waiting)
                {
                    // The reward still waits: the scene chest hopping over the corner instead of the check.
                    p.Mark("ui.album.chest");
                    (float scale, float hop, float _) = AlbumLook.ChestMotion(AlbumChestState.Ready, seconds);
                    Box chest = badge.Inset(-badge.Width * .17f);
                    string name = PainterBase.AlbumPrefix + AlbumCatalog.ChestPicture;
                    p.PushTransform(0f, hop * chest.Height, scale, chest.CenterX, chest.Bottom);
                    if (p.HasSprite(name))
                    {
                        p.Sprite(name, chest);
                    }
                    else
                    {
                        p.FillRound(chest.Inset(chest.Width * .15f), chest.Width * .12f, C.WoodDarkTop);
                    }

                    p.PopTransform();
                }
                else
                {
                    Kit.CheckBadge(p, badge.CenterX, badge.CenterY, badge.Width);
                }
            }

            p.PopTransform();
            if (tap != null)
            {
                p.Hit(c.Touch(card), tap);
            }

            return waiting;
        }

        /// <summary>
        /// The "N NEW" ribbon (<c>ui.album.new</c>) over a card's picture's top left: a red band with a notch at its right end,
        /// tilted a little, its left end folded back under the card's edge in a darker red, "N NEW" in white letters.
        /// </summary>
        private static void NewRibbon(IPainter p, AlbumContentsRegions c, Box card, string text)
        {
            p.Mark("ui.album.new");
            float w = c.W;
            Box probe = c.Ribbon(card, 1f);
            float height = probe.Height;
            float textWidth = p.MeasureText(text, ProfileGameDesign.Progress, height * .62f / p.U(ProfileGameDesign.Progress.Size));
            Box band = c.Ribbon(card, textWidth + (height * 1.05f));
            ColorSet red = GardenLook.Red;
            p.PushRotate(-7f, band.Left, band.Bottom);
            float notch = height * .32f;
            float fold = w * .012f;

            // The fold: a small dark triangle under the band's left end.
            p.FillPolygon(new[] { band.Left, band.Bottom, band.Left + fold, band.Bottom, band.Left + fold, band.Bottom + fold }, 3, red.Line);
            p.FillPolygon(new[]
            {
                band.Left, band.Top + (height * .06f),
                band.Right, band.Top,
                band.Right - notch, band.CenterY,
                band.Right, band.Bottom,
                band.Left, band.Bottom,
            }, 5, red.Line);
            float inset = height * .08f;
            p.FillPolygon(new[]
            {
                band.Left + inset, band.Top + (height * .06f) + inset,
                band.Right - (inset * 1.6f), band.Top + inset,
                band.Right - notch - inset, band.CenterY,
                band.Right - (inset * 1.6f), band.Bottom - inset,
                band.Left + inset, band.Bottom - inset,
            }, 5, red.Face);
            p.FillRect(new Box(band.Left + inset, band.Top + (height * .14f), band.Right - notch - inset, band.Top + (height * .34f)), red.Top.WithAlpha(.55f));
            Box letters = new Box(band.Left + (height * .2f), band.Top, band.Right - notch, band.Bottom);
            ProfileGamePainter.Label(p, letters, text, ProfileGameDesign.Progress, TextLook.OnColor(red), heightShare: .62f);
            p.PopTransform();
        }

        /// <summary>
        /// An object's layer: grey at 82 % (the grey copy under a black tint of 18 % in its silhouette) under its colour
        /// picture at <paramref name="colour"/> (0 locked, 1 open, between them the colour's return).
        /// </summary>
        private static void Layer(IPainter p, string name, Box box, float colour)
        {
            if (!p.HasSprite(name))
            {
                return;
            }

            if (colour < 1f)
            {
                p.Sprite(name + PainterBase.GreySuffix, box);
                p.SpriteTint(name, box, Rgba.Black.WithAlpha(1f - AlbumLook.LockedBrightness));
            }

            if (colour > 0f)
            {
                p.PushAlpha(colour);
                p.Sprite(name, box);
                p.PopAlpha();
            }
        }

        /// <summary>The thin golden outline round an object (<c>ui.album.outline</c>): its silhouette in gold, eight offset copies behind it.</summary>
        private static void Outline(IPainter p, string name, Box box, float width, float alpha)
        {
            if (alpha <= 0f || !p.HasSprite(name))
            {
                return;
            }

            p.Mark("ui.album.outline");
            Rgba gold = C.MedalGold.WithAlpha(alpha);
            for (int i = 0; i < 8; i++)
            {
                double a = i * Math.PI / 4.0;
                p.SpriteTint(name, box.Offset((float)Math.Cos(a) * width, (float)Math.Sin(a) * width), gold);
            }
        }

        /// <summary>A medallion (<c>ui.album.medallion</c>): a wooden ring, a cream disc, the object's layer fitted in it; the green check when open, a gold ring when chosen.</summary>
        public static void Medallion(IPainter p, Box disc, string layer, bool open, bool chosen)
        {
            p.Mark("ui.album.medallion");
            float radius = disc.Width / 2f;
            p.FillCircle(disc.CenterX, disc.CenterY + (radius * .06f), radius, C.GardenShadow.WithAlpha(.18f));
            p.FillCircle(disc.CenterX, disc.CenterY, radius, chosen ? C.MedalGold : C.WoodDarkTop);
            p.FillCircle(disc.CenterX, disc.CenterY, radius * .86f, C.CreamTop);
            p.FillCircle(disc.CenterX, disc.CenterY, radius * .8f, C.ParchmentWell.Mix(C.CreamTop, .5f));
            if (p.HasSprite(layer))
            {
                (int Width, int Height)? size = p.SpriteSize(layer);
                Box art = AlbumLook.Fit(disc.Inset(radius * .3f), size?.Width ?? 1, size?.Height ?? 1);
                Layer(p, layer, art, open ? 1f : 0f);
            }

            if (open)
            {
                float check = disc.Width * .34f;
                Kit.CheckBadge(p, disc.Right - (check * .45f), disc.Bottom - (check * .45f), check);
            }
        }

        /// <summary>How many of <paramref name="reveals"/> are open objects of <paramref name="view"/> (the bar grows with them).</summary>
        private static int CountOpen(AlbumSceneView view, IReadOnlyList<string> reveals)
        {
            int n = 0;
            foreach (string id in reveals)
            {
                n += view.Find(id)?.Open == true ? 1 : 0;
            }

            return n;
        }

        /// <summary>
        /// The progress bar (<c>ui.album.progress</c>): a light wood track pressed into the strip (<see cref="UiRaster.Groove"/>)
        /// and the glossy green fill raised in it (the green button's face, <see cref="UiRaster.ButtonFace(int, int, ColorSet, float, bool)"/>),
        /// "n / 4" in white letters on it.
        /// </summary>
        public static void ProgressBar(IPainter p, AlbumRegions r, float share, string label)
        {
            p.Mark("ui.album.progress");
            p.Picture("ui.groove", r.Bar, UiRaster.Groove);
            Box? fill = r.BarFill(share);
            if (fill != null)
            {
                p.Picture("ui.album.progress.fill", fill.Value, (w, h) => UiRaster.ButtonFace(w, h, GardenLook.Green, .5f, true));
            }

            Box text = new Box(r.Bar.Left, r.Bar.Top, r.Chest.Left, r.Bar.Bottom);
            ProfileGamePainter.Label(p, text, label, ProfileGameDesign.Progress, ShopBodyDesign.Letters, heightShare: .78f);
        }

        /// <summary>
        /// The scene chest (<c>ui.album.chest</c>, the owner's picture) over the bar's end: always in full colour (the owner, 2026-11-02: «Сундук не серый… всегда активный»; while the scene fills its tooltip
        /// shows the contents without Claim), with a soft glow, a breath and
        /// a gentle hop when ready, in colour with the green check ball once claimed. A tap toggles its tooltip.
        /// </summary>
        public static void Chest(IPainter p, AlbumRegions r, AlbumChestState state, float seconds, Action? tap)
        {
            p.Mark("ui.album.chest");
            string name = PainterBase.AlbumPrefix + AlbumCatalog.ChestPicture;
            (float scale, float hop, float glow) = AlbumLook.ChestMotion(state, seconds);
            Box box = r.Chest;
            if (glow > 0f)
            {
                // The glow: soft rings of garden.glow behind the chest, as the lit speed pill's halo.
                for (int i = GardenLook.SpeedGlowLayers; i >= 1; i--)
                {
                    float radius = box.Width * (.36f + (.05f * i));
                    p.FillCircle(box.CenterX, box.CenterY + (box.Height * .05f), radius, C.GardenGlow.WithAlpha(glow * .3f));
                }
            }

            p.PushTransform(0f, hop * box.Height, scale, box.CenterX, box.Bottom);
            if (!p.HasSprite(name))
            {
                p.FillRound(box.Inset(box.Width * .15f), box.Width * .12f, C.WoodDarkTop);
            }
            else
            {
                p.Sprite(name, box);
            }

            p.PopTransform();
            if (state == AlbumChestState.Claimed)
            {
                Box check = r.ChestCheck;
                Kit.CheckBadge(p, check.CenterX, check.CenterY, check.Width);
            }

            if (tap != null)
            {
                p.Hit(r.ChestTouch, tap);
            }
        }

        /// <summary>
        /// The chest's tooltip (<c>ui.album.chest.tip</c>): a tap anywhere outside closes it (the swipe still turns the card);
        /// the guides' parchment bubble above the chest with its tail on the chest, the title, the contents (the Petals lotus
        /// and "200 Petals", the Return and Extra Slot booster icons and "1 Return", "1 Extra Slot") and the footer: the green
        /// Claim when the chest is ready (no purchase confirmation: a gift), the check and "Reward claimed" once claimed, or
        /// "Open every object to get it" while the scene fills.
        /// </summary>
        private static void ChestTip(IPainter p, DesignApp app, AlbumRegions r, AlbumService album, AlbumChestState state, Action? previous, Action? next)
        {
            p.Mark("ui.album.chest.tip");
            p.Hit(new Box(0f, 0f, p.Width, p.Height), app.CloseAlbumChest);

            // The swipe registered again over the tap-outside target, so the tooltip never blocks it (a turn closes the tooltip).
            p.Scroll(new Box(r.Safe.Left, r.Ribbon.Bottom, r.Safe.Right, r.Strip.Top), previous, next);
            bool claim = state == AlbumChestState.Ready;
            AlbumChestTipRegions t = AlbumLook.ChestTip(r, claim, state == AlbumChestState.Claimed);
            float pop = AlbumLook.TipPop(app.AlbumTipSince);
            p.PushTransform(0f, 0f, pop, t.TailX, t.Bubble.Bottom + (t.Tail / 2f));
            Box b = t.Bubble;
            p.PushRotate(45f, t.TailX, b.Bottom);
            Box diamond = Box.FromCenter(t.TailX, b.Bottom, t.Tail * 1.1f, t.Tail * 1.1f);
            p.FillRound(diamond, p.U(6f), C.ParchmentBottom);
            p.StrokeRound(diamond, p.U(6f), p.U(DesignTokens.Garden.OutlineWidth) * .8f, C.ParchmentLine);
            p.PopTransform();
            Kit.CardFrame(p, b);
            p.Hit(b, () => { });
            // The prizes as big icons with only their amounts (the owner, 2026-11-02: no words).
            AlbumChest chest = album.Chest;
            Kit.Petal(p, t.Icons[0]);
            ProfileGamePainter.Label(p, t.Texts[0], NumberText.Group(chest.Petals), ProfileGameDesign.Name, heightShare: .95f);
            Kit.BoosterIcon(p, "return", t.Icons[1]);
            ProfileGamePainter.Label(p, t.Texts[1], PlaytestText.F("album.chest.count", chest.Return), ProfileGameDesign.Name, heightShare: .95f);
            Kit.BoosterIcon(p, "extra_slot", t.Icons[2]);
            ProfileGamePainter.Label(p, t.Texts[2], PlaytestText.F("album.chest.count", chest.ExtraSlot), ProfileGameDesign.Name, heightShare: .95f);
            switch (state)
            {
                case AlbumChestState.Ready:
                    Kit.PrimaryButton(p, t.Footer, PlaytestText.T("album.claim"), album.CanPay ? app.ClaimAlbumReward : (Action?)null, ProfileGameDesign.Action);
                    break;
                case AlbumChestState.Claimed:
                    Kit.CheckBadge(p, t.FooterIcon.CenterX, t.FooterIcon.CenterY, t.FooterIcon.Width);
                    break;
            }

            p.PopTransform();
        }

        /// <summary>
        /// The object sheet (<c>ui.album.sheet</c>): a light scrim (a tap outside closes it), the popups' card frame rising from
        /// the bottom with the jam sheet's grip, the close, the object's colour preview in a well, its name and either "Unlocks
        /// after Level N" with "Next level: M" and the green "Continue playing", or the check and "Level N completed".
        /// </summary>
        private static void Sheet(IPainter p, DesignApp app, AlbumSheetRegions s, AlbumScene scene, AlbumObjectView item, int nextLevel)
        {
            p.Mark("ui.album.sheet");
            float rise = Kit.SheetRise(app.AlbumSheetSince);
            p.FillRect(new Box(0f, 0f, p.Width, p.Height), C.SurfaceScrim.WithAlpha(.3f * Math.Min(1f, rise)));
            p.Hit(new Box(0f, 0f, p.Width, p.Height), app.CloseAlbumSheet);
            p.PushTransform(0f, (1f - rise) * (p.Height - s.Top), 1f, 0f, 0f);
            Kit.PopupFrame(p, s.Panel);
            p.Hit(s.Panel, () => { });
            p.Scroll(s.Panel, app.CloseAlbumSheet, null);
            p.FillRound(s.Grip, s.Grip.Height / 2f, C.ParchmentEdge.Darken(.12f));

            Box well = Kit.PictureFrame(p, s.Preview);
            string layer = PainterBase.AlbumPrefix + item.Item.Layer;
            if (p.HasSprite(layer))
            {
                (int Width, int Height)? size = p.SpriteSize(layer);
                p.Sprite(layer, AlbumLook.Fit(well.Inset(well.Width * .08f), size?.Width ?? 1, size?.Height ?? 1));
            }

            ProfileGamePainter.Label(p, s.Name, PlaytestText.T(item.Item.TitleKey), ProfileGameDesign.Name, left: true, heightShare: .8f);
            if (item.Open)
            {
                Kit.CheckBadge(p, s.Icon1.CenterX, s.Icon1.CenterY, s.Icon1.Width * .8f);
                ProfileGamePainter.Label(p, s.Line1, PlaytestText.F("album.level_completed", NumberText.Group(item.Level ?? 0)), ProfileGameDesign.Info, left: true, heightShare: .8f);
            }
            else
            {
                p.Mark("ui.lock");
                p.Shape("ui.lock", s.Icon1.Inset(s.Icon1.Width * .12f), C.InkBrownSoft);
                string line = item.Level.HasValue ? PlaytestText.F("album.unlocks_after", NumberText.Group(item.Level.Value)) : PlaytestText.T("album.coming_soon");
                ProfileGamePainter.Label(p, s.Line1, line, ProfileGameDesign.Info, left: true, heightShare: .8f);
                ProfileGamePainter.Label(p, s.Line2, PlaytestText.F("album.next_level", NumberText.Group(nextLevel)), ProfileGameDesign.Info, left: true, heightShare: .7f);
                Kit.PrimaryButton(p, s.Button, PlaytestText.T("album.continue"), app.AlbumContinue);
            }

            Kit.RoundButton(p, s.Close.CenterX, s.Close.CenterY, s.Close.Width, "ui.close", app.CloseAlbumSheet);
            p.PopTransform();
        }

        private static int IndexOf(IReadOnlyList<string> list, string id)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == id)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
