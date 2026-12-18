using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Meta.Wardrobe;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The profile page and its Edit profile popup after the owner's mockups of 2026-12-18 (the kit's <see cref="ProfilePageLook"/>):
    /// the owner's blue page with rows of sprouts, the player's cream card, the achievements three by three and their page's
    /// note; Edit profile a popup card over the page. Unity keeps <see cref="ProfileGameDesign"/> until it is ported.
    /// </summary>
    public static class ProfileScreen
    {
        /// <summary>The round blue buttons of the achievements' pages (<c>ui.round.blue*</c>).</summary>
        private static readonly ColorSet Blue = new ColorSet("ui.round.blue", C.RoundBlue, C.RoundBlueTop, C.RoundBlueLip, C.RoundBlueLine);

        public static void Draw(IPainter p, DesignApp app)
        {
            var meta = app.Meta;
            var profile = meta.Profile;
            ProfilePageRegions r = ProfilePageLook.Page(p.Width, p.Height, p.Insets);
            bool covered = app.Overlays.Count > 0;
            Kit.SproutBackdrop(p);

            // The player's card: the avatar in its frame (a tap opens Edit profile), the name with the green pencil, the yellow
            // Level pill, the ID and the joining month.
            CreamCard(p, r.Card);
            Kit.Avatar(p, r.Avatar, profile.Avatar, meta.Wardrobe.Profile.Frame, meta.Wardrobe.Profile.Badge, null, sceneFrame: true);
            if (!covered) p.Hit(r.Avatar, () => app.OpenProfileEdit(ProfileTab.Avatar));
            ProfileGamePainter.Label(p, r.Name, NameOf(profile), ProfilePageLook.NameType, ProfileGameDesign.Ink, left: true, heightShare: 0.9f);
            p.Mark("ui.edit");
            GlossyRound(p, r.Edit, ShopBodyDesign.Green, "ui.edit", covered ? null : () => app.OpenProfileEdit(ProfileTab.Name));
            LevelPill(p, r.Level, PlaytestText.F("common.level", NumberText.Group(meta.CurrentLevel)));
            ProfileGamePainter.Label(p, r.Id, PlaytestText.F("profile.id", profile.ShortId), ProfilePageLook.InfoType, ProfileGameDesign.Ink, left: true, heightShare: 0.9f);
            ProfileGamePainter.Label(p, r.Joined, PlaytestText.F("profile.joined", profile.JoinedMonth), ProfilePageLook.InfoType, ProfileGameDesign.Ink, left: true, heightShare: 0.9f);

            // "Achievements" between the round blue arrows, the page of nine and its note.
            ProfileGamePainter.Label(p, r.Title, PlaytestText.T("profile.achievements"), ProfilePageLook.TitleType, ShopBodyDesign.SectionLetters, heightShare: 0.95f);
            var states = Achievements.Of(meta.Save);
            int pages = Math.Max(1, (states.Count + 8) / 9), page = Math.Max(0, Math.Min(pages - 1, app.ProfileAchievementPage));
            p.Mark("ui.chevron");
            GlossyRound(p, r.Previous, Blue, "ui.chevron", covered ? null : () => app.ProfileAchievementPage = (page + pages - 1) % pages, flip: true);
            GlossyRound(p, r.Next, Blue, "ui.chevron", covered ? null : () => app.ProfileAchievementPage = (page + 1) % pages);
            string? worn = meta.Wardrobe.Profile.Badge?.Id;
            for (int i = 0; i < 9 && page * 9 + i < states.Count; i++)
            {
                var state = states[page * 9 + i];
                Achievement(p, r.Tiles[i], state, state.Def.BadgeId == worn, covered ? null : () =>
                {
                    if (state.Tier > 0 && meta.Wardrobe.Show(state.Def.BadgeId)) app.HomeToast(PlaytestText.T("profile.badge_equipped"));
                    else app.HomeToast(PlaytestText.T("profile.achievement_help." + state.Def.Id));
                });
            }

            Note(p, r.Note, PlaytestText.F("profile.achievements_page", page + 1, pages));
            Kit.PageHeader(p, r.Header, PlaytestText.T("profile.title"), back: true, onBack: covered ? null : app.CloseProfile);
            if (app.HomeToastText != null && !covered) Kit.Toast(p, new Box(r.Safe.Left, r.Card.Top, r.Safe.Right, r.Card.Bottom), app.HomeToastText);
        }

        /// <summary>
        /// An achievement's cream card: the medallion (faded before its first tier), the name, the progress pill (sunk cream with
        /// the count and the padlock before the first tier; the green fill with the value and the check once complete), and the
        /// green rim round the badge worn.
        /// </summary>
        public static void Achievement(IPainter p, Box tile, AchievementState state, bool worn, Action? action = null)
        {
            p.Mark("ui.achievement");
            if (worn)
            {
                float rim = tile.Width * 0.028f;
                p.Mark("ui.profile.worn");
                p.FillRound(tile.Inset(-rim), tile.Width * 0.11f + rim, C.ProfileWorn);
            }

            CreamCard(p, tile);
            Box art = ProfilePageLook.TilePicture(tile);
            string image = PainterBase.BadgePrefix + state.Def.Id;
            if (state.Tier == 0) p.PushAlpha(0.58f);
            if (p.HasSprite(image)) p.Sprite(image, art);
            else p.Shape("ui.trophy", art, ShopBodyDesign.Ink);
            if (state.Tier == 0) p.PopAlpha();
            ProfileGamePainter.Label(p, ProfilePageLook.TileLabel(tile), PlaytestText.T(state.Def.NameKey), ProfilePageLook.ItemType, heightShare: 0.85f);
            Box pill = ProfilePageLook.TilePill(tile);
            if (state.Complete)
            {
                p.Picture("ui.progress.fill/green", pill, (w, h) => UiRaster.ProgressFill(w, h));
            }
            else Kit.Well(p, pill, pill.Height * 0.5f, ShopBodyDesign.Cream);
            string count = state.Complete ? NumberText.Group(state.Value) : PlaytestText.F("profile.achievement_progress", NumberText.Group(state.Shown), NumberText.Group(state.Goal));
            ProfileGamePainter.Label(p, ProfilePageLook.TileCount(tile), count, ProfilePageLook.ProgressType, state.Complete ? ShopBodyDesign.MoneyLetters : ProfileGameDesign.Ink, heightShare: 0.8f);
            Box mark = ProfilePageLook.TileMark(tile);
            if (state.Tier == 0) Kit.LockBadge(p, mark.CenterX, mark.CenterY, mark.Width * 0.84f);
            else if (state.Complete) ProfileGamePainter.Check(p, mark);
            if (action != null) p.Hit(tile, action);
        }

        public static string NameOf(ProfileService profile) => profile.Name ?? PlaytestText.F("profile.default_name", profile.DefaultNumber);

        /// <summary>
        /// Edit profile as a popup card over the profile page (the owner's mockup of 2026-12-18): the avatar as it will show, the
        /// name and the Level pill, the tabs, the cream well holding the tab's grid (or the name's field) and Save, which turns into
        /// the purchase of a picked avatar not owned yet.
        /// </summary>
        public static void Edit(IPainter p, DesignApp app, float since)
        {
            var editor = app.ProfileEditor;
            if (editor == null) return;
            var meta = app.Meta;
            Action? Act(Action? action) => app.DrawingCovered ? null : action;
            CardRegions card = Kit.Card(p, ProfilePageLook.EditUnits(p.Width, p.Height, p.Insets), PlaytestText.T("profile.edit_title"), Act(app.CardClose), Kit.Pop(since));
            ProfileEditPopupRegions r = ProfilePageLook.Edit(card.Body);
            Kit.Avatar(p, r.Preview, editor.Avatar, editor.Frame, editor.Badge, null);
            ProfileGamePainter.Label(p, r.Name, editor.Name ?? NameOf(meta.Profile), ProfilePageLook.NameType, ProfileGameDesign.Ink, heightShare: 0.9f);
            LevelPill(p, r.Level, PlaytestText.F("common.level", NumberText.Group(meta.CurrentLevel)));
            var labels = new List<string>();
            foreach (var t in ProfileEditor.Tabs) labels.Add(PlaytestText.T(ProfileGameDesign.TabKey(t)));
            Kit.PillTabs(p, r.Tabs, labels, (int)editor.Tab, i => { if (app.DrawingCovered) return; editor.Tab = ProfileEditor.Tabs[i]; app.ProfileScrollOffset = 0; });
            Kit.Well(p, r.Well, r.Well.Width * 0.05f, ShopBodyDesign.Cream);
            if (editor.Tab == ProfileTab.Name)
            {
                ProfileGamePainter.Label(p, r.NamePrompt, PlaytestText.T("profile.name_prompt"), ProfilePageLook.NameType, heightShare: 0.8f);
                Kit.Well(p, r.NameField, r.NameField.Height * 0.3f, Rgba.White);
                ProfileGamePainter.Label(p, r.NameField.Inset(r.NameField.Height * 0.2f), editor.Name ?? NameOf(meta.Profile), ProfilePageLook.NameType);
                if (!app.DrawingCovered) p.Hit(r.NameField, app.AskProfileName);
                ProfileGamePainter.Label(p, r.NameHint, PlaytestText.T("profile.name_hint"), ProfilePageLook.InfoType, heightShare: 0.8f);
            }
            else Catalog(p, app, editor, r);
            ProfileGamePainter.Price(p, r.Button, editor.NeedsBuying ? PlaytestText.F("profile.buy", NumberText.Group(editor.Price)) : PlaytestText.T("profile.save"), Act(app.ConfirmProfileEdit), false, purchaseAction: editor.NeedsBuying);
            if (app.HomeToastText != null && !app.DrawingCovered) Kit.Toast(p, new Box(r.Well.Left, r.Well.Top, r.Well.Right, r.Well.Bottom), app.HomeToastText);
            Kit.EndCard(p);
        }

        /// <summary>
        /// The tab's grid in the well: the avatars four to a row (a price tag on one not owned yet), the frames three to a row on
        /// the avatar being edited, the badges four to a row after "no badge"; the chosen one's check over its top-right corner; a
        /// thin bar at the well's right while it scrolls.
        /// </summary>
        private static void Catalog(IPainter p, DesignApp app, ProfileEditor editor, ProfileEditPopupRegions r)
        {
            bool frames = editor.Tab == ProfileTab.Frame, badges = editor.Tab == ProfileTab.Badge;
            var owned = editor.Owned(frames ? CosmeticKind.Frame : CosmeticKind.Badge);
            int count = editor.Tab == ProfileTab.Avatar ? app.Meta.Profile.Avatars.Count : owned.Count + (badges ? 1 : 0);
            int columns = ProfilePageLook.Columns(editor.Tab);
            float max = Math.Max(0, ProfilePageLook.ContentHeight(r.Grid, count, columns) - r.Grid.Height);
            app.ProfileScrollOffset = Math.Max(0, Math.Min(max, app.ProfileScrollOffset));
            Box clip = r.Well.Inset(r.Well.Width * 0.012f);
            p.PushClip(clip);
            for (int i = 0; i < count; i++)
            {
                Box cell = ProfilePageLook.Cell(r.Grid, i, columns).Offset(0, -app.ProfileScrollOffset);
                if (cell.Bottom <= clip.Top || cell.Top >= clip.Bottom) continue;
                AvatarItem avatar = editor.Tab == ProfileTab.Avatar ? app.Meta.Profile.Avatars[i] : editor.Avatar;
                CosmeticItem? item = editor.Tab == ProfileTab.Avatar || (badges && i == 0) ? null : owned[i - (badges ? 1 : 0)];
                bool chosen = editor.Tab == ProfileTab.Avatar ? avatar.Id == editor.AvatarId : frames ? item?.Id == editor.FrameId : item?.Id == editor.BadgeId;
                if (frames) Kit.Avatar(p, cell, avatar, item, null, null);
                else if (badges) ProfileGamePainter.Badge(p, cell.Inset(cell.Width * 0.06f), item);
                else Kit.AvatarPicture(p, cell, avatar, ring: false, radius: cell.Width * 0.16f);
                if (editor.Tab == ProfileTab.Avatar && !app.Meta.Profile.Owns(avatar)) PriceTag(p, ProfilePageLook.CellPrice(cell), app.Meta.Profile.Price(avatar));
                if (chosen) ProfileGamePainter.Check(p, ProfilePageLook.CellCheck(cell));
                if (!app.DrawingCovered)
                {
                    Box target = new Box(cell.Left, Math.Max(cell.Top, clip.Top), cell.Right, Math.Min(cell.Bottom, clip.Bottom));
                    if (target.Height >= p.U(DesignTokens.Size.TouchMin))
                    {
                        p.Hit(target, () =>
                        {
                            app.Sound.Play(Bloomlings.Client.Services.Feedback.SoundCue.Click);
                            if (editor.Tab == ProfileTab.Avatar) editor.PickAvatar(avatar.Id);
                            else if (frames) editor.PickFrame(item!.Id);
                            else if (item == null) editor.ClearBadge();
                            else editor.PickBadge(item.Id);
                        });
                    }
                }
            }

            p.PopClip();
            if (max > 0)
            {
                // The well's scroll bar: a faint track and the part in view.
                p.Mark("ui.scrollbar");
                float bar = r.Well.Width * 0.014f;
                Box track = new Box(r.Well.Right - bar * 2.4f, r.Grid.Top, r.Well.Right - bar * 1.4f, r.Grid.Bottom);
                float content = r.Grid.Height + max, thumb = Math.Max(track.Height * 0.15f, track.Height * r.Grid.Height / content);
                float top = track.Top + (track.Height - thumb) * (app.ProfileScrollOffset / max);
                p.FillRound(track, bar * 0.5f, ShopBodyDesign.InsetBorder.Line.WithAlpha(0.22f));
                p.FillRound(new Box(track.Left, top, track.Right, top + thumb), bar * 0.5f, ShopBodyDesign.InsetBorder.Line.WithAlpha(0.75f));
            }

            if (!app.DrawingCovered) p.VerticalScroll(r.Grid, dy => app.ProfileScrollOffset = Math.Max(0, Math.Min(max, app.ProfileScrollOffset - dy)));
            if (count == 0) ProfileGamePainter.Label(p, r.Note, PlaytestText.T(frames ? "profile.no_frames" : "profile.no_badges"), ProfilePageLook.InfoType);
        }

        /// <summary>An avatar's price over its foot: the coin and the amount in white on a navy pill.</summary>
        private static void PriceTag(IPainter p, Box tag, int price)
        {
            p.Mark("ui.profile.price");
            p.FillRound(tag, tag.Height * 0.5f, C.TabsTrackDeep.WithAlpha(0.88f));
            Box coin = Box.FromCenter(tag.Left + tag.Height * 0.62f, tag.CenterY, tag.Height * 0.86f, tag.Height * 0.86f);
            Kit.Petal(p, coin);
            ProfileGamePainter.Label(p, new Box(coin.Right + tag.Height * 0.08f, tag.Top, tag.Right - tag.Height * 0.3f, tag.Bottom), NumberText.Group(price), ProfilePageLook.ProgressType, new TextLook(Rgba.White, Rgba.White, Rgba.White, 0, 0, 0), heightShare: 0.78f);
        }

        /// <summary>The cream card of the player and of each achievement (the Shop's coin packs' card).</summary>
        private static void CreamCard(IPainter p, Box box)
        {
            p.Mark("ui.profile.card");
            p.Picture("shop.surface/" + ShopVisualKind.Card + "/" + ShopGroup.Coins, box, (w, h) => ShopBodyDesign.Surface(ShopVisualKind.Card, w, h, ShopGroup.Coins));
        }

        /// <summary>The yellow "Level N" pill (the tabs' chosen pill) with its label in brown.</summary>
        private static void LevelPill(IPainter p, Box box, string text)
        {
            p.Mark("ui.tabs");
            p.Picture("ui.tabs/pill", box, (w, h) => UiRaster.ButtonFace(w, h, PageTabs.Pill, 0.5f, true));
            ProfileGamePainter.Label(p, Box.FromCenter(box.CenterX, box.CenterY - box.Height * 0.03f, box.Width * 0.86f, box.Height * 0.70f), text, ProfilePageLook.LevelType, PageTabs.On, heightShare: 1f);
        }

        /// <summary>The page note's navy pill in a thin light blue rim, with its cream text.</summary>
        private static void Note(IPainter p, Box box, string text)
        {
            p.Mark("ui.profile.note");
            float rim = Math.Max(1.5f, box.Height * 0.06f);
            p.FillRound(box, box.Height * 0.5f, C.TabsTrackRim);
            p.FillRound(box.Inset(rim), box.Height * 0.5f - rim, C.ProfileNote);
            ProfileGamePainter.Label(p, box.Inset(box.Height * 0.2f), text, ProfilePageLook.NoteType, new TextLook(ShopBodyDesign.Cream, ShopBodyDesign.Cream, ShopBodyDesign.Cream, 0, 0, 0), heightShare: 0.85f);
        }

        /// <summary>
        /// A round glossy button of the mockup (the green pencil, the blue arrows): a white ring round a glossy ball of
        /// <paramref name="set"/> with a white glyph over a soft shadow in the set's line, turned half round when
        /// <paramref name="flip"/>; pressed it squashes, and without an action it is faded.
        /// </summary>
        private static void GlossyRound(IPainter p, Box box, ColorSet set, string glyph, Action? tap, bool flip = false)
        {
            p.Mark("ui.round.glossy");
            float depth = Kit.Press(p, Kit.Touch(p, box), tap != null);
            Kit.Squash(p, box, depth);
            if (tap == null) p.PushAlpha(0.5f);
            Kit.SoftShadow(p, box, box.Width / 2f, 0.28f, 0.06f);
            p.FillCircle(box.CenterX, box.CenterY, box.Width / 2f, Rgba.White);
            Box ball = box.Inset(box.Width * 0.075f);
            p.Picture("ui.round.glossy/" + set.Name, ball, (w, h) => UiRaster.Ball(Math.Min(w, h), set.Face, set.Top, set.Lip, set.Line));
            Box g = box.Inset(box.Width * 0.28f);
            float drop = box.Height * 0.03f * (flip ? -1f : 1f);
            if (flip) p.PushRotate(180f, box.CenterX, box.CenterY);
            p.Shape(glyph, g.Offset(0, drop), set.Line.WithAlpha(0.5f));
            p.Shape(glyph, g, Rgba.White);
            if (flip) p.PopTransform();
            if (tap == null) p.PopAlpha();
            p.PopTransform();
            if (tap != null) p.Hit(Kit.Touch(p, box), tap);
        }
    }
}
