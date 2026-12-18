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
    /// the owner's blue page with rows of sprouts, the player's cream slab, the achievements three by three on their slabs and their
    /// page's navy note; Edit profile a popup card over the page. Unity keeps <see cref="ProfileGameDesign"/> until it is ported.
    /// </summary>
    public static class ProfileScreen
    {
        public static void Draw(IPainter p, DesignApp app)
        {
            var meta = app.Meta;
            var profile = meta.Profile;
            ProfilePageRegions r = ProfilePageLook.Page(p.Width, p.Height, p.Insets);
            bool covered = app.Overlays.Count > 0;
            float w = r.W;
            Kit.SproutBackdrop(p);

            // The player's card: the avatar in its frame inside it (a tap opens Edit profile; the badge worn shows on its
            // achievement, not over the avatar, as the mockup's), the name with the green pencil right after it (a tap on the row
            // opens the name), the yellow Level pill, the ID and the joining month.
            Slab(p, r.Card, ShopBodyDesign.ProfileCard, w * 0.0646f, w * 0.008f, w * 0.003f, w * 0.0094f, w * 0.016f);
            Kit.Avatar(p, r.Avatar, profile.Avatar, meta.Wardrobe.Profile.Frame, null, null, sceneFrame: true);
            if (!covered) p.Hit(Kit.Touch(p, r.Avatar), () => app.OpenProfileEdit(ProfileTab.Avatar));
            string name = NameOf(profile);
            ProfileGamePainter.Label(p, r.Name, name, ProfilePageLook.NameType, ShopBodyDesign.Maroon, left: true, heightShare: 0.9f);
            p.Mark("ui.edit");
            RoundButton(p, ProfilePageLook.Pencil(r, LabelWidth(p, r.Name, name, ProfilePageLook.NameType, 0.9f)), pencil: true, enabled: !covered);
            if (!covered) p.Hit(Kit.Touch(p, ProfilePageLook.NameRow(r)), () => app.OpenProfileEdit(ProfileTab.Name));
            LevelPill(p, r.Level, PlaytestText.F("common.level", NumberText.Group(meta.CurrentLevel)));
            ProfileGamePainter.Label(p, r.Id, PlaytestText.F("profile.id", profile.ShortId), ProfilePageLook.InfoType, ShopBodyDesign.Maroon, left: true, heightShare: 0.9f);
            ProfileGamePainter.Label(p, r.Joined, PlaytestText.F("profile.joined", profile.JoinedMonth), ProfilePageLook.InfoType, ShopBodyDesign.Maroon, left: true, heightShare: 0.9f);

            // "Achievements" between the round blue arrows, the page of nine and its note.
            ProfileGamePainter.Label(p, r.Title, PlaytestText.T("profile.achievements"), ProfilePageLook.TitleType, ShopBodyDesign.SectionLetters, heightShare: 0.95f);
            var states = Achievements.Of(meta.Save);
            int pages = Math.Max(1, (states.Count + 8) / 9), page = Math.Max(0, Math.Min(pages - 1, app.ProfileAchievementPage));
            p.Mark("ui.chevron");
            RoundButton(p, r.Previous, pencil: false, enabled: !covered, flip: true);
            RoundButton(p, r.Next, pencil: false, enabled: !covered);
            if (!covered)
            {
                p.Hit(Kit.Touch(p, r.Previous), () => app.ProfileAchievementPage = (page + pages - 1) % pages);
                p.Hit(Kit.Touch(p, r.Next), () => app.ProfileAchievementPage = (page + 1) % pages);
            }

            string? worn = meta.Wardrobe.Profile.Badge?.Id;
            for (int i = 0; i < 9 && page * 9 + i < states.Count; i++)
            {
                var state = states[page * 9 + i];
                Achievement(p, r.Tiles[i], state, state.Def.BadgeId == worn, w, covered ? null : () =>
                {
                    if (state.Tier > 0 && meta.Wardrobe.Show(state.Def.BadgeId)) app.HomeToast(PlaytestText.T("profile.badge_equipped"));
                    else app.HomeToast(PlaytestText.T("profile.achievement_help." + state.Def.Id));
                });
            }

            Note(p, r.Note, PlaytestText.F("profile.achievements_page", page + 1, pages), w);
            Kit.PageHeader(p, r.Header, PlaytestText.T("profile.title"), back: true, onBack: covered ? null : app.CloseProfile);
            if (app.HomeToastText != null && !covered) Kit.Toast(p, new Box(r.Safe.Left, r.Card.Top, r.Safe.Right, r.Card.Bottom), app.HomeToastText);
        }

        /// <summary>
        /// An achievement's cream slab (the mockup's): the medallion in full colour, the name under it, the progress pill (sunk cream
        /// with the count and the padlock's knob before the first tier; the green fill with the value and the check once complete),
        /// and the green rim round the badge worn.
        /// </summary>
        public static void Achievement(IPainter p, Box tile, AchievementState state, bool worn, float w, Action? action = null)
        {
            p.Mark("ui.achievement");
            Slab(p, tile, ShopBodyDesign.ProfileTile, w * 0.047f, w * 0.005f, w * 0.0035f, w * 0.006f, w * 0.012f);
            if (worn)
            {
                // The worn one's green rim over the slab's edge, a little outside it.
                p.Mark("ui.profile.worn");
                Box ring = tile.Inset(-w * 0.006f);
                float radius = w * 0.053f, thickness = w * 0.0117f;
                p.Picture("ui.profile.worn/" + ShopBodyDesign.ProfileWorn.Name, ring, (pw, ph) => ShopBodyRaster.Ring(pw, ph, radius * pw / ring.Width, thickness * pw / ring.Width, ShopBodyDesign.ProfileWorn));
            }

            Box art = ProfilePageLook.TilePicture(tile);
            string image = PainterBase.BadgePrefix + state.Def.Id;
            if (p.HasSprite(image)) p.Sprite(image, art);
            else p.Shape("ui.trophy", art, ShopBodyDesign.Ink);
            ProfileGamePainter.Label(p, ProfilePageLook.TileLabel(tile), PlaytestText.T(state.Def.NameKey), ProfilePageLook.ItemType, ShopBodyDesign.Maroon, heightShare: 0.9f);
            Box pill = ProfilePageLook.TilePill(tile);
            Pill(p, pill, state.Complete);
            string count = state.Complete ? NumberText.Group(state.Value) : PlaytestText.F("profile.achievement_progress", NumberText.Group(state.Shown), NumberText.Group(state.Goal));
            ProfileGamePainter.Label(p, ProfilePageLook.TileCount(tile), count, ProfilePageLook.ProgressType, state.Complete ? ShopBodyDesign.MoneyLetters : ShopBodyDesign.Maroon, heightShare: 0.8f);
            Box mark = ProfilePageLook.TileMark(tile);
            if (state.Tier == 0) Kit.LockBadge(p, mark.CenterX, mark.CenterY, mark.Width * 0.84f);
            else if (state.Complete) Kit.CheckBadge(p, mark.CenterX, mark.CenterY, mark.Width / 1.2f);
            if (action != null) p.Hit(tile, action);
        }

        public static string NameOf(ProfileService profile) => profile.Name ?? PlaytestText.F("profile.default_name", profile.DefaultNumber);

        /// <summary>
        /// Edit profile as a popup card over the profile page (the owner's mockup of 2026-12-18): the card with its title sign on
        /// its top edge and the close inside its corner, the avatar as it will show (its badge at the frame's lower right), the name
        /// and the Level pill, the raised tabs, the well holding the tab's grid (or the name's field) and Save, which turns into the
        /// purchase of a picked avatar not owned yet.
        /// </summary>
        public static void Edit(IPainter p, DesignApp app, float since)
        {
            var editor = app.ProfileEditor;
            if (editor == null) return;
            var meta = app.Meta;
            Action? Act(Action? action) => app.DrawingCovered ? null : action;
            ProfileEditPopupRegions r = ProfilePageLook.Edit(p.Width, p.Height, p.Insets);
            float w = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets).Width;
            p.Mark("ui.card");
            Kit.Scrim(p);
            p.PushTransform(0f, 0f, Kit.Pop(since), r.Card.CenterX, r.Card.CenterY);
            Kit.PopupFrame(p, r.Card);
            p.Hit(r.Card, () => { });
            Kit.WoodSign(p, r.Sign, PlaytestText.T("profile.edit_title"), PopupDesign.Title, SignDecor.Ivy);
            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", Act(app.CardClose));

            Kit.Avatar(p, r.Preview, editor.Avatar, editor.Frame, editor.Badge, null, badgeCorner: true);
            ProfileGamePainter.Label(p, r.Name, editor.Name ?? NameOf(meta.Profile), ProfilePageLook.NameType, ShopBodyDesign.Maroon, heightShare: 0.95f);
            LevelPill(p, r.Level, PlaytestText.F("common.level", NumberText.Group(meta.CurrentLevel)));
            var labels = new List<string>();
            foreach (var t in ProfileEditor.Tabs) labels.Add(PlaytestText.T(ProfileGameDesign.TabKey(t)));
            Kit.PillTabs(p, r.Tabs, labels, (int)editor.Tab, i => { if (app.DrawingCovered) return; editor.Tab = ProfileEditor.Tabs[i]; app.ProfileScrollOffset = 0; }, raised: true);
            p.Mark("ui.profile.well");
            Box well = r.Well;
            float wellRadius = w * 0.034f, wellBorder = w * 0.0047f, wellShade = w * 0.28f;
            p.Picture("ui.profile.well/" + ShopBodyDesign.EditWell.Name, well, (pw, ph) =>
            {
                float k = pw / well.Width;
                return ShopBodyRaster.SunkWell(pw, ph, wellRadius * k, wellBorder * k, wellShade * k, ShopBodyDesign.EditWell);
            });
            if (editor.Tab == ProfileTab.Name)
            {
                ProfileGamePainter.Label(p, r.NamePrompt, PlaytestText.T("profile.name_prompt"), ProfilePageLook.NameType, ShopBodyDesign.Maroon, heightShare: 0.8f);
                Kit.Well(p, r.NameField, r.NameField.Height * 0.3f, Rgba.White);
                ProfileGamePainter.Label(p, r.NameField.Inset(r.NameField.Height * 0.2f), editor.Name ?? NameOf(meta.Profile), ProfilePageLook.NameType, ShopBodyDesign.Maroon);
                if (!app.DrawingCovered) p.Hit(r.NameField, app.AskProfileName);
                ProfileGamePainter.Label(p, r.NameHint, PlaytestText.T("profile.name_hint"), ProfilePageLook.InfoType, ShopBodyDesign.Maroon, heightShare: 0.8f);
            }
            else Catalog(p, app, editor, r, w);
            string save = editor.NeedsBuying ? PlaytestText.F("profile.buy", NumberText.Group(editor.Price)) : PlaytestText.T("profile.save");
            if (editor.NeedsBuying) Kit.PurchaseButton(p, r.Button, save, Act(app.ConfirmProfileEdit), ProfilePageLook.SaveType);
            else Kit.PrimaryButton(p, r.Button, save, Act(app.ConfirmProfileEdit), ProfilePageLook.SaveType);
            if (app.HomeToastText != null && !app.DrawingCovered) Kit.Toast(p, new Box(r.Well.Left, r.Well.Top, r.Well.Right, r.Well.Bottom), app.HomeToastText);
            Kit.EndCard(p);
        }

        /// <summary>
        /// The tab's grid in the well: the avatars four to a row in a thin line (the chosen one's green; a price tag on one not
        /// owned yet), the frames three to a row on the avatar being edited with room round them, the badges four to a row after
        /// "no badge"; the chosen one's check over its top-right corner; the scroll bar in its own lane at the well's right.
        /// </summary>
        private static void Catalog(IPainter p, DesignApp app, ProfileEditor editor, ProfileEditPopupRegions r, float w)
        {
            bool frames = editor.Tab == ProfileTab.Frame, badges = editor.Tab == ProfileTab.Badge;
            var owned = editor.Owned(frames ? CosmeticKind.Frame : CosmeticKind.Badge);
            int count = editor.Tab == ProfileTab.Avatar ? app.Meta.Profile.Avatars.Count : owned.Count + (badges ? 1 : 0);
            int columns = ProfilePageLook.Columns(editor.Tab);
            Box grid = r.GridOf(columns);
            float max = Math.Max(0, ProfilePageLook.ContentHeight(grid, count, columns) - grid.Height);
            app.ProfileScrollOffset = Math.Max(0, Math.Min(max, app.ProfileScrollOffset));
            Box clip = r.Well.Inset(w * 0.006f);
            p.PushClip(clip);
            for (int i = 0; i < count; i++)
            {
                Box cell = ProfilePageLook.Cell(grid, i, columns).Offset(0, -app.ProfileScrollOffset);
                if (cell.Bottom <= clip.Top || cell.Top >= clip.Bottom) continue;
                AvatarItem avatar = editor.Tab == ProfileTab.Avatar ? app.Meta.Profile.Avatars[i] : editor.Avatar;
                CosmeticItem? item = editor.Tab == ProfileTab.Avatar || (badges && i == 0) ? null : owned[i - (badges ? 1 : 0)];
                bool chosen = editor.Tab == ProfileTab.Avatar ? avatar.Id == editor.AvatarId : frames ? item?.Id == editor.FrameId : item?.Id == editor.BadgeId;
                if (frames) Kit.Avatar(p, cell.Inset(cell.Width / 12f), avatar, item, null, null);
                else if (badges) ProfileGamePainter.Badge(p, cell.Inset(cell.Width * 0.06f), item);
                else
                {
                    float radius = cell.Width * 0.167f, line = w * (chosen ? 0.0047f : 0.003f);
                    Kit.AvatarPicture(p, cell, avatar, ring: false, radius: radius);
                    p.StrokeRound(cell.Inset(line / 2f), radius - line / 2f, line, chosen ? ShopBodyDesign.CellChosen : ShopBodyDesign.CellLine);
                }

                if (editor.Tab == ProfileTab.Avatar && !app.Meta.Profile.Owns(avatar)) PriceTag(p, ProfilePageLook.CellPrice(cell), app.Meta.Profile.Price(avatar));
                if (chosen)
                {
                    Box check = ProfilePageLook.CellCheck(cell, columns);
                    Kit.CheckBadge(p, check.CenterX, check.CenterY, check.Width / 1.2f);
                }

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
                // The well's scroll bar in its own lane: the track and the part in view.
                p.Mark("ui.scrollbar");
                Box track = r.Bar;
                float content = grid.Height + max, thumb = Math.Max(track.Height * 0.15f, track.Height * grid.Height / content);
                float top = track.Top + (track.Height - thumb) * (app.ProfileScrollOffset / max);
                p.FillRound(track, track.Width * 0.5f, ShopBodyDesign.ScrollTrack);
                p.FillRound(new Box(track.Left, top, track.Right, top + thumb), track.Width * 0.5f, ShopBodyDesign.ScrollThumb);
            }

            if (!app.DrawingCovered) p.VerticalScroll(grid, dy => app.ProfileScrollOffset = Math.Max(0, Math.Min(max, app.ProfileScrollOffset - dy)));
            if (count == 0) ProfileGamePainter.Label(p, r.Note, PlaytestText.T(frames ? "profile.no_frames" : "profile.no_badges"), ProfilePageLook.InfoType, ShopBodyDesign.Maroon);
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

        /// <summary>
        /// A raised slab of the mockup filling <paramref name="box"/> (the player's card, an achievement, the note): its white top
        /// line, its thin sides, its lip under it and its shadow below the box, all in shares of W.
        /// </summary>
        private static void Slab(IPainter p, Box box, ShopBodyDesign.SlabColors colors, float radius, float top, float side, float lip, float drop)
        {
            p.Mark("ui.profile.card");
            Box drawn = new Box(box.Left, box.Top, box.Right, box.Bottom + drop);
            p.Picture("ui.profile.card/" + colors.Name + "/" + (int)radius, drawn, (pw, ph) =>
            {
                float k = pw / drawn.Width;
                return ShopBodyRaster.Slab(pw, ph, radius * k, top * k, side * k, lip * k, drop * k, colors);
            });
        }

        /// <summary>An achievement's progress pill: sunk cream in a hairline, or once complete the green in a thin white rim.</summary>
        private static void Pill(IPainter p, Box pill, bool done)
        {
            p.Mark("ui.profile.pill");
            float line = Math.Max(1.2f, pill.Height * 0.035f);
            if (done) p.FillRound(pill.Inset(-line * 1.6f), pill.Height * 0.5f + line * 1.6f, Rgba.White);
            var colors = done ? ShopBodyDesign.ProfilePillDone : ShopBodyDesign.ProfilePill;
            p.Picture("ui.profile.pill/" + colors.Name, pill, (pw, ph) => ShopBodyRaster.Band(pw, ph, ph * 0.5f, colors));
            p.StrokeRound(pill.Inset(line / 2f), pill.Height * 0.5f - line / 2f, line, done ? ShopBodyDesign.ProfilePillDoneLine : ShopBodyDesign.ProfilePillLine);
        }

        /// <summary>The yellow "Level N" pill (the tabs' chosen pill) with its label in maroon.</summary>
        private static void LevelPill(IPainter p, Box box, string text)
        {
            p.Mark("ui.tabs");
            p.Picture("ui.tabs/pill", box, (w, h) => UiRaster.ButtonFace(w, h, PageTabs.Pill, 0.5f, true));
            ProfileGamePainter.Label(p, Box.FromCenter(box.CenterX, box.CenterY - box.Height * 0.03f, box.Width * 0.86f, box.Height * 0.70f), text, ProfilePageLook.LevelType, ShopBodyDesign.Maroon, heightShare: 1f);
        }

        /// <summary>The page note's raised navy slab with its white text.</summary>
        private static void Note(IPainter p, Box box, string text, float w)
        {
            p.Mark("ui.profile.note");
            Slab(p, box, ShopBodyDesign.ProfileNote, box.Height * 0.5f, w * 0.005f, w * 0.003f, w * 0.006f, w * 0.01f);
            ProfileGamePainter.Label(p, box.Inset(box.Height * 0.2f), text, ProfilePageLook.NoteType, ShopBodyDesign.NoteLetters, heightShare: 0.85f);
        }

        /// <summary>The width <see cref="ProfileGamePainter.Label"/> gives <paramref name="text"/> in <paramref name="box"/>.</summary>
        private static float LabelWidth(IPainter p, Box box, string text, TypeStyle type, float heightShare)
        {
            float size = Math.Min(p.U(type.Size), box.Height * heightShare), scale = size / p.U(type.Size);
            return Math.Min(box.Width, p.MeasureText(text, type, scale));
        }

        /// <summary>
        /// A round button of the mockup: the green pencil in a gold ring, or a blue arrow in a cream ring with a bold white
        /// chevron in a blue edge (turned to point left when <paramref name="flip"/>); pressed it squashes, disabled it is faded.
        /// Taps are the caller's.
        /// </summary>
        private static void RoundButton(IPainter p, Box box, bool pencil, bool enabled, bool flip = false)
        {
            p.Mark("ui.round.glossy");
            float depth = Kit.Press(p, Kit.Touch(p, box), enabled);
            Kit.Squash(p, box, depth);
            if (!enabled) p.PushAlpha(0.5f);
            Kit.SoftShadow(p, box, box.Width / 2f, 0.28f, 0.06f);
            var ring = pencil ? ShopBodyDesign.RoundGoldRing : ShopBodyDesign.RoundCreamRing;
            var face = pencil ? ShopBodyDesign.RoundGreenFace : ShopBodyDesign.RoundBlueFace;
            p.Picture("ui.round.glossy/" + face.Name, box, (w, h) => ShopBodyRaster.RoundButton(Math.Min(w, h), 0.085f, ring, face));
            if (pencil)
            {
                Box g = box.Inset(box.Width * 0.2f);
                p.Shape("ui.edit", g.Offset(0, box.Height * 0.025f), face.BottomLine.WithAlpha(0.45f));
                p.Shape("ui.edit", g, Rgba.White);
            }
            else
            {
                // The chevron: 0.28 of the button wide, 0.46 tall, its stroke 0.12, in a blue edge.
                float cx = box.CenterX + box.Width * (flip ? -0.035f : 0.035f), cy = box.CenterY, hw = box.Width * 0.135f * (flip ? -1f : 1f), hh = box.Height * 0.20f;
                var points = new[] { cx - hw, cy - hh, cx + hw, cy, cx - hw, cy + hh };
                float stroke = box.Width * 0.12f;
                p.StrokePolygon(points, 0, 3, stroke + box.Width * 0.05f, ShopBodyDesign.ChevronLine, closed: false);
                p.StrokePolygon(points, 0, 3, stroke, Rgba.White, closed: false);
            }

            if (!enabled) p.PopAlpha();
            p.PopTransform();
        }
    }
}
