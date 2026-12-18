using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.Profile;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>The profile page of the owner's mockup of 2026-12-18 (<see cref="ProfilePageLook.Page"/>).</summary>
    public sealed record ProfilePageRegions(
        Box Safe,
        float W,
        PageHeader Header,
        Box Card,
        Box Avatar,
        Box Name,
        Box Edit,
        Box Level,
        Box Id,
        Box Joined,
        Box Title,
        Box Previous,
        Box Next,
        IReadOnlyList<Box> Tiles,
        Box Note);

    /// <summary>
    /// Edit profile as a popup over the profile page (<see cref="ProfilePageLook.Edit"/>), laid out on the popup's card as the
    /// mockup's: its title sign on the card's top edge, the close inside its top-right corner, the avatar with the name and the
    /// Level pill, the tabs, the well with the grid and Save.
    /// </summary>
    public sealed record ProfileEditPopupRegions(Box Card, Box Body, Box Sign, Box Close, Box Preview, Box Name, Box Level, Box Tabs, Box Well, Box Grid, Box FrameGrid, Box Bar, Box Button)
    {
        /// <summary>The name tab's card in the well: the prompt, the field and the hint.</summary>
        public Box NamePrompt => ProfilePageLook.In(Well, 0.06f, 0.10f, 0.94f, 0.26f);
        public Box NameField => ProfilePageLook.In(Well, 0.06f, 0.32f, 0.94f, 0.56f);
        public Box NameHint => ProfilePageLook.In(Well, 0.06f, 0.62f, 0.94f, 0.80f);
        public Box Note => Box.FromCenter(Grid.CenterX, Grid.CenterY, Grid.Width * 0.9f, Grid.Height * 0.16f);

        /// <summary>The grid of a tab with <paramref name="columns"/> to a row: the framed avatars' own, with more room round them.</summary>
        public Box GridOf(int columns) => columns == 3 ? FrameGrid : Grid;
    }

    /// <summary>
    /// The profile page and its Edit profile popup after the owner's mockups of 2026-12-18 ("the Shop and the profile pages need
    /// redoing"), the full playtest's; Unity keeps <see cref="ProfileGameDesign"/> until it is ported. The page, on the owner's blue
    /// page with rows of sprouts: the header with back and the "Profile" sign; the player's cream card (the avatar in its frame, the
    /// name with the green pencil, the yellow "Level N" pill, the ID and the joining month); "Achievements" in white between two
    /// round blue arrows; the achievements three by three on cream cards (the medallion, the name, the progress pill with the
    /// padlock or the check; the badge worn in a green rim); the page's navy note. Edit profile is a popup card over the page: the
    /// avatar, the name and the Level pill, the tabs (<see cref="PageTabs"/>), a cream well holding the tab's grid (four avatars,
    /// three frames or four badges to a row; the name's field) and Save. Everything in shares of the safe width W. Engine-free.
    /// </summary>
    public static class ProfilePageLook
    {
        public static readonly TypeStyle NameType = new TypeStyle("type.shop.page_name", 80, true, false, 0, 18);
        public static readonly TypeStyle LevelType = new TypeStyle("type.shop.page_level", 58, true, false, 0, 18);
        public static readonly TypeStyle InfoType = new TypeStyle("type.shop.page_info", 44, true, false, 0, 16);
        public static readonly TypeStyle TitleType = new TypeStyle("type.shop.page_title", 88, true, false, 0, 24);
        public static readonly TypeStyle ItemType = new TypeStyle("type.shop.page_item", 42, true, false, 0, 16);
        public static readonly TypeStyle ProgressType = new TypeStyle("type.shop.page_progress", 34, true, false, 0, 16);
        public static readonly TypeStyle NoteType = new TypeStyle("type.shop.page_note", 40, true, false, 0, 16);
        /// <summary>Edit profile's Save (or Buy for N), as big as the mockup's.</summary>
        public static readonly TypeStyle SaveType = new TypeStyle("type.shop.page_save", 76, true, false, 0, 24);

        /// <summary>An achievement card's height over its width (the mockup's 1.18), and the least it may squeeze to on a short phone.</summary>
        public const float TileAspect = 1.178f, TileAspectMin = 1.0f;

        /// <summary>
        /// The page in the mockup's measures, in shares of W below the header's sign: the card 0.0505 under it and 0.3826 tall,
        /// "Achievements" and its arrows 0.1086 under the card, the grid 0.2077 under it (three rows of 0.3099 × 0.365 cards 0.0141
        /// apart), the note 0.0294 under the grid and 0.0774 tall. Where the screen is shorter the three gaps give first (to
        /// about half), then the cards' height (to square), then the cards' width.
        /// </summary>
        public static ProfilePageRegions Page(float width, float height, Insets insets)
        {
            var store = ScreenLayout.ReferenceStore(width, height, insets, false, false);
            Box safe = store.Safe;
            float w = store.W;
            float sign = store.Header.Row.Bottom - w * 0.0066f;
            float cardGap = w * 0.0505f, cardHeight = w * 0.3826f, titleGap = w * 0.2077f, noteGap = w * 0.0294f, noteHeight = w * 0.0774f;
            float tileWidth = w * 0.3099f, tileHeight = tileWidth * TileAspect, gap = w * 0.0141f;
            float available = safe.Bottom - w * 0.008f - sign;
            float deficit = cardGap + cardHeight + titleGap + tileHeight * 3f + gap * 2f + noteGap + noteHeight - available;
            if (deficit > 0)
            {
                // The gaps first, down to about half.
                float slack = cardGap * 0.5f + titleGap * 0.2f + noteGap * 0.5f, take = Math.Min(1f, deficit / slack);
                cardGap -= cardGap * 0.5f * take; titleGap -= titleGap * 0.2f * take; noteGap -= noteGap * 0.5f * take;
                deficit -= slack * take;
            }

            if (deficit > 0)
            {
                // Then the cards' height, down to square, then their width too.
                float squeeze = Math.Min(deficit / 3f, tileHeight - tileWidth * TileAspectMin);
                tileHeight -= squeeze;
                deficit -= squeeze * 3f;
                if (deficit > 0)
                {
                    tileHeight -= deficit / 3f;
                    tileWidth = tileHeight / TileAspectMin;
                }
            }

            float top = sign + cardGap;
            Box card = new Box(safe.CenterX - w * 0.4718f, top, safe.CenterX + w * 0.4718f, top + cardHeight);
            // The avatar inside the card, its frame (1.2 of its box for the standard frames, about its box for the thin ones) centred
            // where the mockup's is, 0.195 W from the card's left, upright in its middle.
            float side = Math.Min(w * 0.30f, cardHeight * 0.78f);
            Box avatar = Box.FromCenter(card.Left + w * 0.1954f, card.CenterY + w * 0.001f, side, side);
            float textLeft = card.Left + w * 0.391f;
            Box name = new Box(textLeft, card.Top + w * 0.0575f, card.Right - w * 0.14f, card.Top + w * 0.1305f);
            float pencil = w * 0.097f;
            Box edit = Box.FromCenter(card.Right - w * 0.022f - pencil / 2f, card.Top + w * 0.0875f, pencil, pencil);
            Box level = new Box(textLeft, card.Top + w * 0.136f, textLeft + w * 0.37f, card.Top + w * 0.215f);
            Box id = new Box(textLeft + w * 0.015f, card.Top + w * 0.2364f, card.Right - w * 0.04f, card.Top + w * 0.2844f);
            Box joined = new Box(textLeft + w * 0.015f, card.Top + w * 0.2833f, card.Right - w * 0.04f, card.Top + w * 0.3313f);
            float titleY = card.Bottom + titleGap * (0.1086f / 0.2077f);
            Box title = Box.FromCenter(safe.CenterX, titleY, w * 0.58f, w * 0.10f);
            Box previous = Box.FromCenter(safe.CenterX - w * 0.373f, titleY, w * 0.10f, w * 0.10f);
            Box next = Box.FromCenter(safe.CenterX + w * 0.373f, titleY, w * 0.10f, w * 0.10f);
            float gridTop = card.Bottom + titleGap;
            float left = safe.CenterX - (tileWidth * 3f + gap * 2f) / 2f;
            var tiles = new List<Box>();
            for (int i = 0; i < ReferenceProfileRegions.AchievementCount; i++)
            {
                float x = left + (i % 3) * (tileWidth + gap), y = gridTop + (i / 3) * (tileHeight + gap);
                tiles.Add(new Box(x, y, x + tileWidth, y + tileHeight));
            }

            Box note = Box.FromCenter(safe.CenterX, tiles[tiles.Count - 1].Bottom + noteGap + noteHeight / 2f, w * 0.563f, noteHeight);
            return new ProfilePageRegions(safe, w, store.Header, card, avatar, name, edit, level, id, joined, title, previous, next, tiles, note);
        }

        /// <summary>The pencil drawn right after a name <paramref name="nameWidth"/> wide, at most at its place at the card's right (<see cref="ProfilePageRegions.Edit"/>).</summary>
        public static Box Pencil(ProfilePageRegions r, float nameWidth)
        {
            float x = Math.Min(r.Edit.CenterX, r.Name.Left + nameWidth + r.W * 0.016f + r.Edit.Width / 2f);
            return Box.FromCenter(x, r.Edit.CenterY, r.Edit.Width, r.Edit.Height);
        }

        /// <summary>The name's row as one tap: the name and the pencil wherever it stands.</summary>
        public static Box NameRow(ProfilePageRegions r) => new Box(r.Name.Left, r.Edit.Top, r.Edit.Right, r.Edit.Bottom);

        /// <summary>An achievement card's medallion: 0.726 of its width, a hair under its top.</summary>
        public static Box TilePicture(Box tile)
        {
            float side = Math.Min(tile.Width * 0.726f, tile.Height * 0.62f);
            return new Box(tile.CenterX - side / 2f, tile.Top + tile.Height * 0.036f, tile.CenterX + side / 2f, tile.Top + tile.Height * 0.036f + side);
        }

        /// <summary>The name right under the medallion.</summary>
        public static Box TileLabel(Box tile) => In(tile, 0.04f, 0.643f, 0.96f, 0.763f);

        /// <summary>An achievement card's progress pill along its foot, the mark's knob at its right end.</summary>
        public static Box TilePill(Box tile) => In(tile, 0.095f, 0.794f, 0.932f, 0.926f);

        /// <summary>The padlock's knob or the check's ball over the pill's right end, its right edge the pill's.</summary>
        public static Box TileMark(Box tile)
        {
            Box pill = TilePill(tile);
            float side = Math.Min(tile.Width * 0.2227f, pill.Height * 1.5f);
            return Box.FromCenter(pill.Right - side / 2f, pill.CenterY - pill.Height * 0.08f, side, side);
        }

        /// <summary>The count's box in the pill, left of the mark.</summary>
        public static Box TileCount(Box tile)
        {
            Box pill = TilePill(tile);
            return new Box(pill.Left + pill.Height * 0.35f, pill.Top, TileMark(tile).Left, pill.Bottom);
        }

        /// <summary>The popup's card in a share of the safe width and its height in W (the mockup's 0.936 × 1.402 drawn), and the
        /// clear margin round the drawn frame in its picture.</summary>
        public const float EditWidthShare = 0.966f, EditHeightShare = 1.402f, FrameMargin = 0.015f;

        /// <summary>The popup's card regions on a screen: the mockup's card, as tall as the screen allows.</summary>
        public static CardRegions EditCard(float width, float height, Insets insets)
        {
            Box safe = ScreenLayout.SafeArea(width, height, insets);
            float u = DesignTokens.ScaleFor(width, height);
            float cardWidth = Math.Min(safe.Width * EditWidthShare, 920f * u * EditWidthShare / 0.84f);
            float frame = UiRaster.CardFrameBorder(cardWidth), padding = DesignTokens.Space.M * u;
            float units = (safe.Width * (EditHeightShare + FrameMargin * 2f) - 130f * u - padding - frame * 1.3f) / u;
            return ScreenLayout.Card(width, height, insets, units, EditWidthShare);
        }

        /// <summary>
        /// The popup in the mockup's measures, in shares of W from the card's top (its height 1.402 W; on a shorter screen the
        /// heights shrink with the card): the sign 0.547 × 0.153 on the top edge, the close 0.113 inside the top-right corner, the
        /// avatar's frame 0.208 at 0.129, the name and the Level pill centred right of it, the tabs 0.1156 tall at 0.369, the well
        /// 0.646 tall 0.036 under them, Save 0.706 × 0.137 0.046 under the well; the tabs and the well 0.041 in from the card's
        /// sides; four avatars or badges to a row of 0.180 cells 0.0197 apart, three frames of 0.217 0.047 apart.
        /// </summary>
        public static ProfileEditPopupRegions Edit(float width, float height, Insets insets) =>
            Edit(EditCard(width, height, insets), ScreenLayout.SafeArea(width, height, insets).Width);

        public static ProfileEditPopupRegions Edit(CardRegions c, float w)
        {
            // The measures are the drawn frame's, a clear margin inside the card's box.
            Box card = c.Card.Inset(w * FrameMargin);
            float k = Math.Min(1f, card.Height / (w * EditHeightShare)), s = w * k;
            float Y(float share) => card.Top + share * s;
            Box sign = Box.FromCenter(card.CenterX, card.Top - w * 0.0035f, w * 0.547f, w * 0.153f);
            float close = w * 0.113f;
            Box closeBox = Box.FromCenter(card.Right - w * 0.062f, card.Top + w * 0.016f, close, close);
            // The avatar's box: its frame about 1.2 of it, 0.208 W.
            float side = s * 0.208f / 1.2f;
            Box preview = Box.FromCenter(card.Left + w * 0.1137f + s * 0.104f, Y(0.129f) + s * 0.104f, side, side);
            float axis = card.Left + w * 0.577f;
            Box name = Box.FromCenter(axis, Y(0.163f), w * 0.40f, s * 0.068f);
            Box level = Box.FromCenter(axis, Y(0.261f), w * 0.299f, s * 0.078f);
            float sideIn = w * 0.0413f;
            Box tabs = new Box(card.Left + sideIn, Y(0.369f), card.Right - sideIn, Y(0.4846f));
            Box well = new Box(tabs.Left, Y(0.521f), tabs.Right, Y(1.167f));
            Box grid = new Box(well.Left + w * 0.028f, well.Top + s * 0.030f, well.Left + w * 0.028f + w * 0.7791f, well.Bottom - s * 0.012f);
            Box frames = new Box(well.Left + w * 0.043f, well.Top + s * 0.040f, well.Left + w * 0.043f + w * 0.745f, well.Bottom - s * 0.012f);
            Box bar = new Box(well.Right - w * 0.0314f, well.Top + s * 0.042f, well.Right - w * 0.022f, well.Top + s * 0.602f);
            Box button = Box.FromCenter(card.CenterX, Y(1.2745f), w * 0.706f, s * 0.137f);
            return new ProfileEditPopupRegions(c.Card, c.Body, sign, closeBox, preview, name, level, tabs, well, grid, frames, bar, button);
        }

        /// <summary>The columns of a tab's grid: four avatars or badges, three framed avatars (the mockup's).</summary>
        public static int Columns(ProfileTab tab) => tab == ProfileTab.Frame ? 3 : 4;

        /// <summary>Cell <paramref name="index"/> of a grid of <paramref name="columns"/> square cells, before any scroll: four of 0.2311 of the grid's width 0.0253 apart, or three of 0.2913 0.0631 apart.</summary>
        public static Box Cell(Box grid, int index, int columns)
        {
            float gap = grid.Width * (columns == 3 ? 0.0631f : 0.0253f);
            float side = (grid.Width - gap * (columns - 1)) / columns;
            float x = grid.Left + (index % columns) * (side + gap), y = grid.Top + (index / columns) * (side + gap);
            return new Box(x, y, x + side, y + side);
        }

        /// <summary>A grid's content height (at least the grid's own).</summary>
        public static float ContentHeight(Box grid, int count, int columns) =>
            count == 0 ? grid.Height : Math.Max(grid.Height, Cell(grid, count - 1, columns).Bottom - grid.Top);

        /// <summary>The check over a cell's top-right corner: 0.30 of an avatar's cell a hair inside it, 0.25 of a frame's on it.</summary>
        public static Box CellCheck(Box cell, int columns = 4) => columns == 3
            ? Box.FromCenter(cell.Right - cell.Width * 0.028f, cell.Top + cell.Width * 0.032f, cell.Width * 0.25f, cell.Width * 0.25f)
            : Box.FromCenter(cell.Right - cell.Width * 0.089f, cell.Top + cell.Width * 0.072f, cell.Width * 0.30f, cell.Width * 0.30f);

        /// <summary>A cell's price tag over its foot.</summary>
        public static Box CellPrice(Box cell) => Box.FromCenter(cell.CenterX, cell.Bottom - cell.Height * 0.10f, cell.Width * 0.86f, cell.Height * 0.24f);

        public static Box In(Box b, float l, float t, float r, float bottom) => new Box(b.Left + b.Width * l, b.Top + b.Height * t, b.Left + b.Width * r, b.Top + b.Height * bottom);
    }
}
