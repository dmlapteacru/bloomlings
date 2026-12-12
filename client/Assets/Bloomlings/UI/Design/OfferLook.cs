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

    /// <summary>
    /// An offer page's regions: the close over the card's top-right corner, the card and its cream panel, the title's
    /// banner over the card's top edge and the title on it, the time left, the scene (rays and hills) with the picture,
    /// the purchases and "Maybe later" under the card.
    /// </summary>
    public sealed record OfferPageRegions(Box Close, Box Card, Box Panel, Box Banner, Box Title, Box Timer, Box Art, Box Picture, IReadOnlyList<OfferBoxRegions> Boxes, Box Later);

    /// <summary>
    /// The offer popups after the owner's mockups of 2026-12-12 ("Bloom Pack", "Bloom Deals") and the owner's words of the
    /// same day ("the cards must not be wooden, rather like Squeeze Pop's"; then "the main card as on the mockup, just not
    /// wooden, of the same make as the popup's cards"): the card is a volumetric box in the warm orange
    /// (<see cref="UiRaster.OfferBox"/>, as the purchases' boxes) round a cream panel, the title on a banner of the same
    /// make over its top edge with pink ends and the owner's flowers, the close over its top-right corner, the time left on
    /// a dark pill, the offer's picture on the sun's rays over garden hills, then
    /// <list type="bullet">
    /// <item>one purchase: the "50% OFF" seal over the scene's top left, three tiles (Petals and two boosters, each its icon
    /// over its count and name), the crossed-out price and the green price button with its leaves;</item>
    /// <item>two purchases: two boxes side by side, the smaller at the left (blue), the bigger at the right (lilac, a glow
    /// behind it), each its name, three rows, the crossed-out price, the price button and its discount sticker.</item>
    /// </list>
    /// "Maybe later" is a plain label under the card (as Squeeze Pop's). Sizes are reference units; the page is laid out in
    /// the safe area and shrinks to fit a short one. Engine-free.
    /// </summary>
    public static class OfferLook
    {
        /// <summary>The card's width share of the safe area and its widest, in reference units.</summary>
        public const float WidthShare = 0.9f, MaxWidth = 920f;

        /// <summary>The close button's side.</summary>
        public const float CloseSize = 104f;

        /// <summary>The banner: its height, its width share of the card, and how far it rises over the card's top edge.</summary>
        public const float BannerHeight = 132f, BannerShare = 0.74f, BannerOver = 66f;

        /// <summary>The card's corners, its rim (the panel's inset) and the panel's corners.</summary>
        public const float CardRadius = 70f, CardRim = 24f, PanelRadius = 50f;

        /// <summary>The timer pill: its top under the card's top, its width and height.</summary>
        public const float TimerTop = 80f, TimerWidth = 420f, TimerHeight = 64f;

        /// <summary>The scene's height (one purchase, two).</summary>
        public const float SingleArtHeight = 660f, PairArtHeight = 540f;

        /// <summary>The seal's side and how far its middle stands in from the scene's top left.</summary>
        public const float SealSize = 210f, SealIn = 120f;

        /// <summary>A box's corner radius and its padding (and the panel's).</summary>
        public const float BoxRadius = 54f, BoxPad = 30f;

        /// <summary>The one-purchase tiles: their height and gap.</summary>
        public const float TileHeight = 232f, TileGap = 20f;

        /// <summary>The two-purchase boxes: the gap between them, the name's height, the rows' height and gap.</summary>
        public const float BoxGap = 22f, NameHeight = 78f, RowHeight = 82f, RowGap = 12f;

        /// <summary>The "was" price line's height, the price buttons' heights (one purchase, two).</summary>
        public const float WasHeight = 52f, SingleBuyHeight = 140f, PairBuyHeight = 112f;

        /// <summary>The two-purchase discount sticker's side; it sits on its box's top-right corner.</summary>
        public const float PairStickerSize = 140f;

        /// <summary>"Maybe later": its gap under the card and its height.</summary>
        public const float LaterGap = 22f, LaterHeight = 72f;

        /// <summary>The inner panels' corners (tiles, rows) as a share of their height.</summary>
        public const float TileRadiusShare = 0.16f, RowRadiusShare = 0.3f;

        /// <summary>A tile's icon, as a share of its height.</summary>
        public const float TileIconShare = 0.46f;

        /// <summary>The one-purchase contents' height under the scene, in reference units.</summary>
        public static float SingleBodyHeight => 16f + TileHeight + 14f + WasHeight + 6f + SingleBuyHeight + 34f;

        /// <summary>The two-purchase boxes' height in reference units.</summary>
        public static float PairBoxHeight => BoxPad + NameHeight + 10f + (3f * RowHeight) + (2f * RowGap) + 10f + WasHeight + 4f + PairBuyHeight + BoxPad + 8f;

        /// <summary>The two-purchase contents' height under the scene, in reference units.</summary>
        public static float PairBodyHeight => 10f + PairBoxHeight + 30f;

        /// <summary>The page's height in reference units for <paramref name="purchases"/> purchases (the banner's top to "Maybe later").</summary>
        public static float Height(int purchases) =>
            BannerOver + CardRim + (purchases == 1 ? SingleArtHeight + SingleBodyHeight : PairArtHeight + PairBodyHeight) + CardRim + 12f
            + LaterGap + LaterHeight + 10f;

        /// <summary>
        /// The page's regions in the safe area <paramref name="safe"/> for an offer of <paramref name="purchases"/> purchases
        /// (one, or two side by side), <paramref name="u"/> the size of one reference unit. A short screen shrinks the page;
        /// the page stands a little above the middle.
        /// </summary>
        public static OfferPageRegions Page(Box safe, float u, int purchases)
        {
            purchases = Math.Max(1, Math.Min(2, purchases));
            bool single = purchases == 1;
            float s = u * Math.Min(1f, safe.Height / (Height(purchases) * u));
            float width = Math.Min(safe.Width * WidthShare, MaxWidth * s);
            float top = safe.Top + Math.Max(0f, (safe.Height - (Height(purchases) * s)) * 0.45f);
            float left = safe.CenterX - (width / 2f);
            float right = left + width;
            float cardTop = top + (BannerOver * s);
            float artHeight = (single ? SingleArtHeight : PairArtHeight) * s;
            float bodyHeight = (single ? SingleBodyHeight : PairBodyHeight) * s;
            float rim = CardRim * s;
            Box panel = new Box(left + rim, cardTop + rim, right - rim, cardTop + rim + artHeight + bodyHeight);
            Box card = new Box(left, cardTop, right, panel.Bottom + rim + (12f * s));

            Box banner = Box.FromCenter(card.CenterX, cardTop, width * BannerShare, BannerHeight * s);
            Box title = Box.FromCenter(banner.CenterX, banner.CenterY - (banner.Height * 0.06f), banner.Width * 0.82f, banner.Height * 0.62f);
            float closeSize = CloseSize * Math.Max(s, u * 0.85f);
            Box close = Box.FromCenter(card.Right - (closeSize * 0.18f), cardTop + (closeSize * 0.18f), closeSize, closeSize);
            Box timer = Box.FromCenter(card.CenterX, cardTop + ((TimerTop + (TimerHeight / 2f)) * s), TimerWidth * s, TimerHeight * s);
            Box art = new Box(panel.Left, panel.Top, panel.Right, panel.Top + artHeight);
            Box picture = new Box(art.Left + (art.Width * 0.1f), timer.Bottom + (14f * s), art.Right - (art.Width * 0.1f), art.Bottom - (art.Height * 0.04f));

            var boxes = new List<OfferBoxRegions>(purchases);
            if (single)
            {
                boxes.Add(SingleBody(new Box(panel.Left, art.Bottom, panel.Right, panel.Bottom), art, s));
            }
            else
            {
                float pad = 18f * s;
                float boxWidth = (panel.Width - (2f * pad) - (BoxGap * s)) / 2f;
                float boxTop = art.Bottom + (10f * s);
                for (int i = 0; i < 2; i++)
                {
                    float l = panel.Left + pad + (i * (boxWidth + (BoxGap * s)));
                    boxes.Add(PairBox(new Box(l, boxTop, l + boxWidth, boxTop + (PairBoxHeight * s)), s));
                }
            }

            float laterTop = card.Bottom + (LaterGap * s);
            Box later = Box.FromCenter(safe.CenterX, laterTop + (LaterHeight * s / 2f), Math.Min(width, 520f * s), LaterHeight * s);
            return new OfferPageRegions(close, card, panel, banner, title, timer, art, picture, boxes, later);
        }

        /// <summary>The one-purchase contents under the scene: three tiles, the "was" line and the price button; the seal over the scene's top left.</summary>
        private static OfferBoxRegions SingleBody(Box body, Box art, float s)
        {
            float pad = BoxPad * s;
            float inner = body.Width - (2f * pad);
            float tileWidth = (inner - (2f * TileGap * s)) / 3f;
            float top = body.Top + (16f * s);
            var tiles = new List<Box>(3);
            for (int i = 0; i < 3; i++)
            {
                float l = body.Left + pad + (i * (tileWidth + (TileGap * s)));
                tiles.Add(new Box(l, top, l + tileWidth, top + (TileHeight * s)));
            }

            Box was = new Box(body.Left + pad, tiles[0].Bottom + (14f * s), body.Right - pad, tiles[0].Bottom + ((14f + WasHeight) * s));
            float buyWidth = Math.Min(inner * 0.82f, DesignTokens.Size.CardPrimaryWidth * s);
            Box buy = Box.FromCenter(body.CenterX, was.Bottom + ((6f + (SingleBuyHeight / 2f)) * s), buyWidth, SingleBuyHeight * s);
            Box seal = Box.FromCenter(art.Left + (SealIn * s), art.Top + ((SealIn + 70f) * s), SealSize * s, SealSize * s);
            return new OfferBoxRegions(body, new Box(body.Left, body.Top, body.Left, body.Top), seal, tiles, true, was, buy);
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
            Box sticker = Box.FromCenter(box.Right - (PairStickerSize * 0.22f * s), box.Top - (PairStickerSize * 0.12f * s), PairStickerSize * s, PairStickerSize * s);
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
