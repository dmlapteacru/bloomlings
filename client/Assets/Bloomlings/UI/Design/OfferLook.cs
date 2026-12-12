using System;
using System.Collections.Generic;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// One purchase's box on an offer page: the box, its name over its top (a two-purchase offer; empty for one), the
    /// discount sticker on its top-right corner, its contents (three tiles side by side for one purchase, three rows for
    /// two), the crossed-out "was" price and the price button.
    /// </summary>
    public sealed record OfferBoxRegions(Box Box, Box Name, Box Sticker, IReadOnlyList<Box> Items, bool Tiles, Box Was, Box Buy);

    /// <summary>An offer page's regions: the close, the title, the time left, the picture's glow and picture, the purchases' boxes and "Maybe later".</summary>
    public sealed record OfferPageRegions(Box Close, Box Title, Box Timer, Box Art, Box Picture, IReadOnlyList<OfferBoxRegions> Boxes, Box Later);

    /// <summary>
    /// The offer popups after the owner's mockups of 2026-12-12 ("Bloom Pack", "Bloom Deals"), laid out as Squeeze Pop's
    /// offers (the owner, 2026-12-12: "the cards must not be wooden, rather like Squeeze Pop's"): the whole page, the screen
    /// dimmed evenly with no card frame, the close at the top right, the offer's title in the title's letters, the time left
    /// on a dark pill, the offer's picture on the sun's rays standing on its purchases, each purchase a volumetric box in its
    /// own colours (<see cref="UiRaster.OfferBox"/>: a rim over a dark lip, a glossy face, light inner panels) with its
    /// discount sticker on the corner, the crossed-out price and the green price button, and "Maybe later" as a plain label
    /// under them.
    /// <list type="bullet">
    /// <item>one purchase: one wide box with three tiles (Petals and two boosters, each its icon over its count and name);</item>
    /// <item>two purchases: two boxes side by side, the smaller at the left (blue), the bigger at the right (lilac, a glow
    /// behind it), each its name over its top and three rows (an icon and its line).</item>
    /// </list>
    /// Sizes are reference units; the page is laid out in the safe area and shrinks to fit a short one. Engine-free.
    /// </summary>
    public static class OfferLook
    {
        /// <summary>The page's width share of the safe area and its widest, in reference units.</summary>
        public const float WidthShare = 0.94f, MaxWidth = 960f;

        /// <summary>The close button's side and its margin from the safe area's top right.</summary>
        public const float CloseSize = 104f, CloseMargin = 22f;

        /// <summary>The title's top and height; the timer pill's gap under it, its width and height.</summary>
        public const float TitleTop = 40f, TitleHeight = 128f, TimerGap = 6f, TimerWidth = 420f, TimerHeight = 64f;

        /// <summary>The picture's glow: its gap under the timer and its height (one purchase, two); how far the boxes reach up into it.</summary>
        public const float ArtGap = 6f, SingleArtHeight = 520f, PairArtHeight = 430f, ArtOverlap = 40f;

        /// <summary>The share of the glow the picture fills (its width, its height).</summary>
        public const float PictureWidthShare = 0.8f, PictureHeightShare = 0.96f;

        /// <summary>A box's corner radius and its padding.</summary>
        public const float BoxRadius = 54f, BoxPad = 30f;

        /// <summary>The one-purchase box: its tiles' height and gap.</summary>
        public const float TileHeight = 232f, TileGap = 20f;

        /// <summary>The two-purchase boxes: the gap between them, the name's height, the rows' height and gap.</summary>
        public const float BoxGap = 26f, NameHeight = 78f, RowHeight = 82f, RowGap = 12f;

        /// <summary>The "was" price line's height, the price buttons' heights (one purchase, two).</summary>
        public const float WasHeight = 52f, SingleBuyHeight = 140f, PairBuyHeight = 112f;

        /// <summary>The discount sticker's side (one purchase, two); it sits on the box's top-right corner.</summary>
        public const float SingleStickerSize = 200f, PairStickerSize = 150f;

        /// <summary>"Maybe later": its gap under the boxes and its height.</summary>
        public const float LaterGap = 26f, LaterHeight = 72f;

        /// <summary>The inner panels' corners (tiles, rows) as a share of their height.</summary>
        public const float TileRadiusShare = 0.16f, RowRadiusShare = 0.3f;

        /// <summary>A tile's icon, as a share of its height.</summary>
        public const float TileIconShare = 0.46f;

        /// <summary>The one-purchase box's height in reference units.</summary>
        public static float SingleBoxHeight => BoxPad + TileHeight + 14f + WasHeight + 6f + SingleBuyHeight + BoxPad + 8f;

        /// <summary>The two-purchase boxes' height in reference units.</summary>
        public static float PairBoxHeight => BoxPad + NameHeight + 10f + (3f * RowHeight) + (2f * RowGap) + 10f + WasHeight + 4f + PairBuyHeight + BoxPad + 8f;

        /// <summary>The page's height in reference units for <paramref name="purchases"/> purchases (title to "Maybe later").</summary>
        public static float Height(int purchases) =>
            TitleTop + TitleHeight + TimerGap + TimerHeight + ArtGap + (purchases == 1 ? SingleArtHeight : PairArtHeight) - ArtOverlap
            + (purchases == 1 ? SingleBoxHeight : PairBoxHeight) + LaterGap + LaterHeight + 20f;

        /// <summary>
        /// The page's regions in the safe area <paramref name="safe"/> for an offer of <paramref name="purchases"/> purchases
        /// (one, or two side by side), <paramref name="u"/> the size of one reference unit. A short screen shrinks the page
        /// (never its close); the page stands a little above the middle.
        /// </summary>
        public static OfferPageRegions Page(Box safe, float u, int purchases)
        {
            purchases = Math.Max(1, Math.Min(2, purchases));
            Box close = new Box(safe.Right - ((CloseMargin + CloseSize) * u), safe.Top + (CloseMargin * u), safe.Right - (CloseMargin * u), safe.Top + ((CloseMargin + CloseSize) * u));
            float s = u * Math.Min(1f, safe.Height / (Height(purchases) * u));
            float width = Math.Min(safe.Width * WidthShare, MaxWidth * s);
            float top = safe.Top + Math.Max(0f, (safe.Height - (Height(purchases) * s)) * 0.4f);
            float left = safe.CenterX - (width / 2f);
            float right = left + width;

            // The title keeps clear of the close on both sides, so it stays centred.
            float titleRoom = Math.Min(width, safe.Width - (2f * (close.Width + (CloseMargin * u * 2f))));
            Box title = Box.FromCenter(safe.CenterX, top + ((TitleTop + (TitleHeight / 2f)) * s), titleRoom, TitleHeight * s);
            Box timer = Box.FromCenter(safe.CenterX, title.Bottom + ((TimerGap + (TimerHeight / 2f)) * s), TimerWidth * s, TimerHeight * s);
            float artHeight = (purchases == 1 ? SingleArtHeight : PairArtHeight) * s;
            Box art = new Box(left, timer.Bottom + (ArtGap * s), right, timer.Bottom + (ArtGap * s) + artHeight);
            Box picture = Box.FromCenter(art.CenterX, art.CenterY, art.Width * PictureWidthShare, art.Height * PictureHeightShare);
            float boxTop = art.Bottom - (ArtOverlap * s);
            var boxes = new List<OfferBoxRegions>(purchases);
            if (purchases == 1)
            {
                boxes.Add(SingleBox(new Box(left, boxTop, right, boxTop + (SingleBoxHeight * s)), s));
            }
            else
            {
                float boxWidth = (width - (BoxGap * s)) / 2f;
                for (int i = 0; i < 2; i++)
                {
                    float l = left + (i * (boxWidth + (BoxGap * s)));
                    boxes.Add(PairBox(new Box(l, boxTop, l + boxWidth, boxTop + (PairBoxHeight * s)), s));
                }
            }

            float laterTop = boxes[0].Box.Bottom + (LaterGap * s);
            Box later = Box.FromCenter(safe.CenterX, laterTop + (LaterHeight * s / 2f), Math.Min(width, 520f * s), LaterHeight * s);
            return new OfferPageRegions(close, title, timer, art, picture, boxes, later);
        }

        /// <summary>The one-purchase box: three tiles, the "was" line and the price button; the sticker on its top-right corner.</summary>
        private static OfferBoxRegions SingleBox(Box box, float s)
        {
            float pad = BoxPad * s;
            float inner = box.Width - (2f * pad);
            float tileWidth = (inner - (2f * TileGap * s)) / 3f;
            float top = box.Top + pad;
            var tiles = new List<Box>(3);
            for (int i = 0; i < 3; i++)
            {
                float l = box.Left + pad + (i * (tileWidth + (TileGap * s)));
                tiles.Add(new Box(l, top, l + tileWidth, top + (TileHeight * s)));
            }

            Box was = new Box(box.Left + pad, tiles[0].Bottom + (14f * s), box.Right - pad, tiles[0].Bottom + ((14f + WasHeight) * s));
            float buyWidth = Math.Min(inner * 0.78f, DesignTokens.Size.CardPrimaryWidth * s);
            Box buy = Box.FromCenter(box.CenterX, was.Bottom + ((6f + (SingleBuyHeight / 2f)) * s), buyWidth, SingleBuyHeight * s);
            Box sticker = Box.FromCenter(box.Right - (SingleStickerSize * 0.3f * s), box.Top - (SingleStickerSize * 0.12f * s), SingleStickerSize * s, SingleStickerSize * s);
            return new OfferBoxRegions(box, new Box(box.Left, box.Top, box.Left, box.Top), sticker, tiles, true, was, buy);
        }

        /// <summary>A two-purchase box: its name, three rows, the "was" line and the price button; the sticker on its top-right corner.</summary>
        private static OfferBoxRegions PairBox(Box box, float s)
        {
            float pad = BoxPad * s;
            Box name = new Box(box.Left + pad, box.Top + pad, box.Right - pad, box.Top + pad + (NameHeight * s));
            var rows = new List<Box>(3);
            for (int r = 0; r < 3; r++)
            {
                float t = name.Bottom + ((10f + (r * (RowHeight + RowGap))) * s);
                rows.Add(new Box(box.Left + (pad * 0.6f), t, box.Right - (pad * 0.6f), t + (RowHeight * s)));
            }

            Box was = new Box(box.Left + pad, rows[2].Bottom + (10f * s), box.Right - pad, rows[2].Bottom + ((10f + WasHeight) * s));
            Box buy = new Box(box.Left + (pad * 0.8f), was.Bottom + (4f * s), box.Right - (pad * 0.8f), was.Bottom + ((4f + PairBuyHeight) * s));
            Box sticker = Box.FromCenter(box.Right - (PairStickerSize * 0.22f * s), box.Top - (PairStickerSize * 0.2f * s), PairStickerSize * s, PairStickerSize * s);
            return new OfferBoxRegions(box, name, sticker, rows, false, was, buy);
        }

        /// <summary>A tile's icon and its two lines (the count, the name).</summary>
        public static (Box Icon, Box Count, Box Name) Tile(Box tile)
        {
            float icon = tile.Height * TileIconShare;
            Box iconBox = Box.FromCenter(tile.CenterX, tile.Top + (tile.Height * 0.08f) + (icon / 2f), icon, icon);
            Box count = new Box(tile.Left + (tile.Width * 0.06f), iconBox.Bottom, tile.Right - (tile.Width * 0.06f), iconBox.Bottom + (tile.Height * 0.25f));
            Box name = new Box(count.Left, count.Bottom - (tile.Height * 0.02f), count.Right, tile.Bottom - (tile.Height * 0.06f));
            return (iconBox, count, name);
        }

        /// <summary>A row's icon (a square at its left) and its line.</summary>
        public static (Box Icon, Box Line) Row(Box row)
        {
            float icon = row.Height * 0.86f;
            Box iconBox = Box.FromCenter(row.Left + (row.Height * 0.12f) + (icon / 2f), row.CenterY, icon, icon);
            return (iconBox, new Box(iconBox.Right + (row.Height * 0.12f), row.Top, row.Right - (row.Height * 0.12f), row.Bottom));
        }

        /// <summary>The Home bubble's timer pill: over its picture's lower part, clear of the plank.</summary>
        public static Box BubbleTimer(Box prop) => Box.FromCenter(prop.CenterX, prop.Bottom - (prop.Height * 0.34f), prop.Width * 0.92f, prop.Height * 0.24f);
    }
}
