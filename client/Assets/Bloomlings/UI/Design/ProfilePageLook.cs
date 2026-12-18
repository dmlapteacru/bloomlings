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

    /// <summary>Edit profile as a popup over the profile page (<see cref="ProfilePageLook.Edit"/>), inside the popup card's body.</summary>
    public sealed record ProfileEditPopupRegions(Box Body, Box Summary, Box Preview, Box Name, Box Level, Box Tabs, Box Well, Box Grid, Box Button)
    {
        /// <summary>The name tab's card in the well: the prompt, the field and the hint.</summary>
        public Box NamePrompt => ProfilePageLook.In(Well, 0.06f, 0.10f, 0.94f, 0.26f);
        public Box NameField => ProfilePageLook.In(Well, 0.06f, 0.32f, 0.94f, 0.56f);
        public Box NameHint => ProfilePageLook.In(Well, 0.06f, 0.62f, 0.94f, 0.80f);
        public Box Note => Box.FromCenter(Grid.CenterX, Grid.CenterY, Grid.Width * 0.9f, Grid.Height * 0.16f);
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

        /// <summary>The share of an achievement card's height over its width (the mockup's 1.18), and the least it may squeeze to on a short phone.</summary>
        public const float TileAspect = 1.18f, TileAspectMin = 1.0f;

        public static ProfilePageRegions Page(float width, float height, Insets insets)
        {
            var store = ScreenLayout.ReferenceStore(width, height, insets, false, false);
            Box safe = store.Safe;
            float w = store.W;
            float top = store.Header.Row.Bottom + w * 0.035f;
            Box card = new Box(safe.Left + w * 0.03f, top, safe.Right - w * 0.03f, top + w * 0.375f);
            Box avatar = Box.FromCenter(card.Left + w * 0.185f, card.CenterY + w * 0.004f, w * 0.31f, w * 0.31f);
            float textLeft = card.Left + w * 0.37f;
            Box name = new Box(textLeft, card.Top + w * 0.05f, card.Right - w * 0.135f, card.Top + w * 0.125f);
            Box edit = Box.FromCenter(card.Right - w * 0.075f, name.CenterY, w * 0.094f, w * 0.094f);
            Box level = new Box(textLeft, card.Top + w * 0.142f, textLeft + w * 0.37f, card.Top + w * 0.218f);
            Box id = new Box(textLeft + w * 0.012f, card.Top + w * 0.236f, card.Right - w * 0.04f, card.Top + w * 0.284f);
            Box joined = new Box(textLeft + w * 0.012f, card.Top + w * 0.286f, card.Right - w * 0.04f, card.Top + w * 0.334f);
            Box title = Box.FromCenter(safe.CenterX, card.Bottom + w * 0.105f, w * 0.58f, w * 0.10f);
            Box previous = Box.FromCenter(safe.Left + w * 0.127f, title.CenterY, w * 0.10f, w * 0.10f);
            Box next = Box.FromCenter(safe.Right - w * 0.127f, title.CenterY, w * 0.10f, w * 0.10f);
            float gap = w * 0.018f, noteHeight = w * 0.07f, noteGap = w * 0.035f;
            float gridLeft = safe.Left + w * 0.024f, gridRight = safe.Right - w * 0.024f;
            float gridTop = title.Bottom + w * 0.05f;
            float available = safe.Bottom - w * 0.03f - noteHeight - noteGap - gridTop;
            float tileWidth = (gridRight - gridLeft - gap * 2f) / 3f;
            float tileHeight = Math.Min(tileWidth * TileAspect, (available - gap * 2f) / 3f);
            if (tileHeight < tileWidth * TileAspectMin) tileWidth = tileHeight / TileAspectMin;
            float left = safe.CenterX - (tileWidth * 3f + gap * 2f) / 2f;
            var tiles = new List<Box>();
            for (int i = 0; i < ReferenceProfileRegions.AchievementCount; i++)
            {
                float x = left + (i % 3) * (tileWidth + gap), y = gridTop + (i / 3) * (tileHeight + gap);
                tiles.Add(new Box(x, y, x + tileWidth, y + tileHeight));
            }

            Box note = Box.FromCenter(safe.CenterX, tiles[tiles.Count - 1].Bottom + noteGap + noteHeight / 2f, w * 0.60f, noteHeight);
            return new ProfilePageRegions(safe, w, store.Header, card, avatar, name, edit, level, id, joined, title, previous, next, tiles, note);
        }

        /// <summary>An achievement card's medallion: a square in its upper part.</summary>
        public static Box TilePicture(Box tile)
        {
            Box area = In(tile, 0.10f, 0.045f, 0.90f, 0.635f);
            float side = Math.Min(area.Width, area.Height);
            return Box.FromCenter(area.CenterX, area.CenterY, side, side);
        }

        public static Box TileLabel(Box tile) => In(tile, 0.05f, 0.645f, 0.95f, 0.77f);

        /// <summary>An achievement card's progress pill along its foot.</summary>
        public static Box TilePill(Box tile) => In(tile, 0.085f, 0.79f, 0.915f, 0.935f);

        /// <summary>The padlock's knob or the check's ball over the pill's right end.</summary>
        public static Box TileMark(Box tile)
        {
            Box pill = TilePill(tile);
            float side = pill.Height * 1.2f;
            return Box.FromCenter(pill.Right - pill.Height * 0.45f, pill.CenterY, side, side);
        }

        /// <summary>The count's box in the pill, left of the mark.</summary>
        public static Box TileCount(Box tile)
        {
            Box pill = TilePill(tile);
            return new Box(pill.Left + pill.Height * 0.35f, pill.Top, TileMark(tile).Left, pill.Bottom);
        }

        /// <summary>The popup's body height in reference units, so its parts come out at the mockup's proportions.</summary>
        public static float EditUnits(float width, float height, Insets insets)
        {
            float u = DesignTokens.ScaleFor(width, height);
            Box body = ScreenLayout.Card(width, height, insets, 1000f).Body;
            return body.Width * EditShare / u;
        }

        /// <summary>The popup's content height over its body's width.</summary>
        public const float EditShare = 1.50f;

        public static ProfileEditPopupRegions Edit(Box body)
        {
            float bw = body.Width;
            float top = body.Top + bw * 0.03f;
            Box summary = new Box(body.Left, top, body.Right, top + bw * 0.25f);
            Box preview = Box.FromCenter(body.Left + bw * 0.17f, summary.CenterY, bw * 0.25f, bw * 0.25f);
            Box name = new Box(preview.Right + bw * 0.05f, summary.Top + bw * 0.03f, body.Right - bw * 0.02f, summary.Top + bw * 0.12f);
            Box level = Box.FromCenter(name.CenterX, summary.Top + bw * 0.178f, bw * 0.36f, bw * 0.082f);
            Box tabs = new Box(body.Left, summary.Bottom + bw * 0.05f, body.Right, summary.Bottom + bw * 0.185f);
            Box button = Box.FromCenter(body.CenterX, body.Top + bw * EditShare - bw * 0.09f, bw * 0.80f, bw * 0.17f);
            Box well = new Box(body.Left, tabs.Bottom + bw * 0.035f, body.Right, button.Top - bw * 0.045f);
            Box grid = well.Inset(bw * 0.035f);
            return new ProfileEditPopupRegions(body, summary, preview, name, level, tabs, well, grid, button);
        }

        /// <summary>The columns of a tab's grid: four avatars or badges, three framed avatars (the mockup's).</summary>
        public static int Columns(ProfileTab tab) => tab == ProfileTab.Frame ? 3 : 4;

        /// <summary>Cell <paramref name="index"/> of a grid of <paramref name="columns"/> square cells, before any scroll.</summary>
        public static Box Cell(Box grid, int index, int columns)
        {
            float gap = grid.Width * (columns == 3 ? 0.05f : 0.035f);
            float side = (grid.Width - gap * (columns - 1)) / columns;
            float x = grid.Left + (index % columns) * (side + gap), y = grid.Top + (index / columns) * (side + gap);
            return new Box(x, y, x + side, y + side);
        }

        /// <summary>A grid's content height (at least the grid's own).</summary>
        public static float ContentHeight(Box grid, int count, int columns) =>
            count == 0 ? grid.Height : Math.Max(grid.Height, Cell(grid, count - 1, columns).Bottom - grid.Top);

        /// <summary>The check over a cell's top-right corner.</summary>
        public static Box CellCheck(Box cell) => Box.FromCenter(cell.Right - cell.Width * 0.10f, cell.Top + cell.Width * 0.10f, cell.Width * 0.26f, cell.Width * 0.26f);

        /// <summary>A cell's price tag over its foot.</summary>
        public static Box CellPrice(Box cell) => Box.FromCenter(cell.CenterX, cell.Bottom - cell.Height * 0.10f, cell.Width * 0.86f, cell.Height * 0.24f);

        public static Box In(Box b, float l, float t, float r, float bottom) => new Box(b.Left + b.Width * l, b.Top + b.Height * t, b.Left + b.Width * r, b.Top + b.Height * bottom);
    }
}
