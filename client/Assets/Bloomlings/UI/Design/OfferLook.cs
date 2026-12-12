using System;
using System.Collections.Generic;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// One purchase's box on an offer page: the box, its name on the ribbon across its top (a two-purchase offer; empty
    /// for one, as the ribbon), the discount (the seal over the scene for one purchase, a pill at the ribbon's right end for
    /// two), its contents (three tiles side by side for one purchase, three rows for two; each an icon and its count, no
    /// name), the crossed-out "was" price and the price button.
    /// </summary>
    public sealed record OfferBoxRegions(Box Box, Box Name, Box Sticker, IReadOnlyList<Box> Items, bool Tiles, Box Was, Box Buy, Box Ribbon);

    /// <summary>
    /// An offer page's regions: the close over the card's top-right corner, the card and its cream panel, the title's
    /// sign over the card's top edge and the title's box, the time left, the scene (rays and hills) with the picture,
    /// the purchases and "Maybe later" under the card.
    /// </summary>
    public sealed record OfferPageRegions(Box Close, Box Card, Box Panel, Box Banner, Box Title, Box Timer, Box Art, Box Picture, IReadOnlyList<OfferBoxRegions> Boxes, Box Later);

    /// <summary>
    /// The offer popups after the owner's mockups of 2026-12-12 ("Bloom Pack", "Bloom Deals") and the owner's pictures of
    /// the same day ("use this"): the card is the owner's orange frame with its flowers at the bottom corners
    /// (<see cref="FramePicture"/>, stretched by its middle) round a cream panel, its title on the owner's wooden sign with
    /// pink ribbons over its top edge (<see cref="SignPicture"/>), the round close over its top-right corner, the time left
    /// on a dark pill, the offer's picture on the owner's scene of the sun's rays over bushes and a cream floor
    /// (<see cref="ScenePicture"/>), then
    /// <list type="bullet">
    /// <item>one purchase: the "50% OFF" seal (the owner's red seal, <see cref="SealPicture"/>) over the scene's top left,
    /// three tiles (Petals and two boosters, each its icon over its count and name), the crossed-out price and the green
    /// price button with its leaves;</item>
    /// <item>two purchases: two boxes side by side, the smaller at the left (blue), the bigger at the right (lilac, a glow
    /// behind it), each its name, three rows, the crossed-out price, the price button and its discount seal.</item>
    /// </list>
    /// "Maybe later" is a plain label under the card (as Squeeze Pop's). Without the owner's pictures the drawn stand-ins
    /// show (the orange box, the game's wooden sign, the rays and hills, the drawn seal). Sizes are reference units; the
    /// page is laid out in the safe area and shrinks to fit a short one. Engine-free.
    /// </summary>
    public static class OfferLook
    {
        /// <summary>
        /// The popup's lettering, all in the game's chunky Lilita One (<c>type.shop.*</c>, as the title and the prices; the
        /// owner, 2026-12-12: "the font in the popup must change, as on the mockup, so it looks more attractive"): a tile's
        /// count, a box's row's count, the timer, the crossed-out price and "Maybe later".
        /// </summary>
        public static readonly TypeStyle CountType = new TypeStyle("type.shop.offer_count", 64, true, false, 0, 24),
            RowType = new TypeStyle("type.shop.offer_row", 44, true, false, 0, 16),
            TimerType = new TypeStyle("type.shop.offer_timer", 38, true, false, 0, 14),
            WasType = new TypeStyle("type.shop.offer_was", 44, true, false, 0, 16),
            LaterType = new TypeStyle("type.shop.offer_later", 46, true, false, 0, 16);

        /// <summary>The card's width share of the safe area and its widest, in reference units.</summary>
        public const float WidthShare = 0.9f, MaxWidth = 920f;

        /// <summary>The close button's side.</summary>
        public const float CloseSize = 104f;

        /// <summary>The owner's pictures (2026-12-12) in the Decor folder: the card's frame, the title's sign, the scene and the seal.</summary>
        public const string FramePicture = "offer-frame", SignPicture = "offer-sign", ScenePicture = "offer-rays", SealPicture = "offer-seal";

        /// <summary>The frame picture's corners, kept whole when it stretches, as shares of its width and height (the bottom ones hold its flowers).</summary>
        public const float FrameSliceX = 0.18f, FrameSliceY = 0.15f;

        /// <summary>The frame picture's width over its height (900 × 1117), its corners scaled with the card's width.</summary>
        public const float FrameAspect = 900f / 1117f;

        /// <summary>The sign picture's width over its height (1200 × 394) and its width as a share of the card's.</summary>
        public const float SignAspect = 1200f / 394f, SignWidthShare = 0.8f;

        /// <summary>The sign's plank: its middle as a share of the picture's height (it sits on the card's top edge) and the title's box on it.</summary>
        public const float SignPlankMiddle = 0.39f, SignTextLeft = 0.25f, SignTextRight = 0.75f, SignTextTop = 0.19f, SignTextBottom = 0.57f;

        /// <summary>How far the title's sign rises over the card's top edge (its plank's middle on the edge).</summary>
        public const float BannerOver = SignWidthShare * MaxWidth / SignAspect * SignPlankMiddle;

        /// <summary>
        /// The drawn stand-in card's corners (the top ones rounder, as the owner's mockup), the rim (the panel's inset, the
        /// owner's frame's own) and the panel's corners (the frame's inner corners).
        /// </summary>
        public const float CardTopRadius = 130f, CardRadius = 70f, CardRim = 40f, PanelTopRadius = 56f, PanelRadius = 56f;

        /// <summary>The timer pill: its top under the card's top, its width and height.</summary>
        public const float TimerTop = 96f, TimerWidth = 420f, TimerHeight = 64f;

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

        /// <summary>
        /// The two-purchase name ribbon (the owner's mockup, 2026-12-12): its height, how far it reaches past its box at
        /// each side and rises over its top; each tail's width and the band's height as shares of the ribbon's.
        /// </summary>
        public const float RibbonHeight = 126f, RibbonOut = 16f, RibbonRise = 10f, RibbonTail = 0.085f, RibbonBandShare = 0.6f;

        /// <summary>"Maybe later": its gap under the card and its height.</summary>
        public const float LaterGap = 22f, LaterHeight = 72f;

        /// <summary>The inner panels' corners (tiles, rows) as a share of their height.</summary>
        public const float TileRadiusShare = 0.16f, RowRadiusShare = 0.3f;

        /// <summary>A tile's icon, as a share of its height.</summary>
        public const float TileIconShare = 0.56f;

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

            // The owner's sign over the card's top edge, its plank's middle on the edge, the title on its plank.
            float signWidth = width * SignWidthShare, signHeight = signWidth / SignAspect;
            Box banner = new Box(card.CenterX - (signWidth / 2f), cardTop - (signHeight * SignPlankMiddle), card.CenterX + (signWidth / 2f), cardTop + (signHeight * (1f - SignPlankMiddle)));
            Box title = new Box(banner.Left + (signWidth * SignTextLeft), banner.Top + (signHeight * SignTextTop), banner.Left + (signWidth * SignTextRight), banner.Top + (signHeight * SignTextBottom));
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
            Box none = new Box(body.Left, body.Top, body.Left, body.Top);
            return new OfferBoxRegions(body, none, seal, tiles, true, was, buy, none);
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
            Box ribbon = new Box(box.Left - (RibbonOut * s), box.Top - (RibbonRise * s), box.Right + (RibbonOut * s), box.Top + ((RibbonHeight - RibbonRise) * s));
            (Box label, Box pill) = RibbonBand(ribbon);
            return new OfferBoxRegions(box, label, pill, rows, false, was, buy, ribbon);
        }
        /// <summary>A tile's icon and its count under it (no name: the owner, 2026-12-12, "no captions, bigger icons and counts").</summary>
        public static (Box Icon, Box Count) Tile(Box tile)
        {
            float icon = tile.Height * TileIconShare;
            Box iconBox = Box.FromCenter(tile.CenterX, tile.Top + (tile.Height * 0.07f) + (icon / 2f), icon, icon);
            Box count = new Box(tile.Left + (tile.Width * 0.05f), iconBox.Bottom - (tile.Height * 0.01f), tile.Right - (tile.Width * 0.05f), tile.Bottom - (tile.Height * 0.06f));
            return (iconBox, count);
        }

        /// <summary>A row's icon (a big square at its left) and its count in the rest.</summary>
        public static (Box Icon, Box Line) Row(Box row)
        {
            float icon = row.Height * 1.02f;
            Box iconBox = Box.FromCenter(row.Left + (row.Height * 0.08f) + (icon / 2f), row.CenterY, icon, icon);
            return (iconBox, new Box(iconBox.Right + (row.Height * 0.08f), row.Top, row.Right - (row.Height * 0.2f), row.Bottom));
        }

        /// <summary>The ribbon's band: the name's box at its left and the discount pill at its right end.</summary>
        public static (Box Name, Box Pill) RibbonBand(Box ribbon)
        {
            float band = ribbon.Height * RibbonBandShare;
            float middle = ribbon.Top + (ribbon.Height * 0.035f) + (band / 2f);
            Box name = new Box(ribbon.Left + (ribbon.Width * 0.1f), middle - (band * 0.42f), ribbon.Left + (ribbon.Width * 0.66f), middle + (band * 0.42f));
            Box pill = new Box(ribbon.Left + (ribbon.Width * 0.67f), middle - (band * 0.5f), ribbon.Right - (ribbon.Width * 0.05f), middle + (band * 0.5f));
            return (name, pill);
        }

        /// <summary>The Home bubble's timer pill: over its picture's lower part, clear of the plank.</summary>
        public static Box BubbleTimer(Box prop) => Box.FromCenter(prop.CenterX, prop.Bottom - (prop.Height * 0.34f), prop.Width * 0.92f, prop.Height * 0.24f);
    }
}
