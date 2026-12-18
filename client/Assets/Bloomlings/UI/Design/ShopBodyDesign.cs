using System;
using System.Collections.Generic;
using Bloomlings.Client.Services.Save;

namespace Bloomlings.Client.UI.Design
{
    public enum ShopVisualKind { Card, Ribbon, Button, Sprite, Text, Well, RewardBox, Corner, Line }

    /// <summary>
    /// A card's or band's colours. The first four are the earlier Store's (kept for the mini-games' stages card); the owner's
    /// mockup of 2026-12-18 adds the featured cards' <see cref="Popular"/> (yellow, an orange band, a red ribbon) and
    /// <see cref="Royal"/> (lavender, a purple band, a gold ribbon), the cream <see cref="Plain"/> bundle with its blue band, the
    /// mint <see cref="Mint"/> Remove Ads and the cream <see cref="Coins"/> packs.
    /// </summary>
    public enum ShopGroup { Bundles, Petals, Boosters, NoAds, Popular, Royal, Plain, Mint, Coins }

    /// <summary>One layer of the store body. Unity and the device preview consume the same layout.</summary>
    public sealed record ShopVisual(ShopVisualKind Kind, Box Box, string Value = "", string Id = "", TypeStyle? Type = null, bool Dark = false, ShopGroup Group = ShopGroup.Bundles, TextLook? Look = null, float Angle = 0, Rgba? Tint = null, bool Left = false);

    /// <summary>An offer of the Store: its look (<paramref name="Look"/>) and, on a featured card, its ribbon's text key
    /// (<paramref name="Tag"/>).</summary>
    public sealed record ShopOffer(string Id, string NameKey, int Petals, string Price, string Art, BoosterGrant? Boosters = null, ShopGroup Look = ShopGroup.Plain, string? Tag = null);

    /// <summary>Presentation of the approved offers; prices remain previews until platform products are connected.</summary>
    public static class ShopBodyDesign
    {
        /// <summary>The Store's purchase buttons, the owner's word of 2026-12-13 ("the same rim with the same background as
        /// the active menu"): the bottom menu's selected tile, nine-sliced onto the price button's canvas
        /// (tools/navigation/tile_price_button.py). Same canvas, crop and nine-slice as price-button.png.</summary>
        public const string GoldPrice = "shop/price-button-tile";
        /// <summary>The first try of the same day: the price button's own face in the selected tile's gold rim
        /// (tools/navigation/gold_price_button.py), kept for the owner's comparison.</summary>
        public const string GoldRimPrice = "shop/price-button-gold";
        public static bool IsPrice(string name) => name.StartsWith("shop/price-button", StringComparison.Ordinal);
        public static (int Left, int Top, int Width, int Height) PriceCrop(int width, int height) =>
            ((int)(109f * width / 2204), (int)(100f * height / 713), (int)(1985f * width / 2204), (int)(505f * height / 713));
        public const float ReferenceWidth = 1080f;
        public static readonly Rgba Ink = Rgba.FromHex("#542713");
        public static readonly Rgba Cream = Rgba.FromHex("#FFF4D7");
        public static readonly ColorSet Card = new ColorSet("shop.card", Rgba.FromHex("#FFE6AF"), Rgba.FromHex("#FFF6DD"), Rgba.FromHex("#C78B48"), Rgba.FromHex("#DEAF72"));
        public static readonly ColorSet Green = new ColorSet("shop.price", Rgba.FromHex("#70D517"), Rgba.FromHex("#B2FA3A"), Rgba.FromHex("#347917"), Rgba.FromHex("#4A851E"));
        public static readonly ColorSet Well = new ColorSet("shop.well", Rgba.FromHex("#FFE2A3"), Rgba.FromHex("#FFF9DD"), Rgba.FromHex("#CC9349"), Rgba.FromHex("#E9C38D"));
        public static readonly TypeStyle Title = new TypeStyle("type.shop.title", 56, true, false, 0, 20);
        public static readonly TypeStyle Amount = new TypeStyle("type.shop.amount", 68, true, false, 0, 24);
        public static readonly TypeStyle Price = new TypeStyle("type.shop.price", 58, true, false, 0, 24);
        public static readonly TypeStyle Count = new TypeStyle("type.shop.count", 52, true, false, 0, 20);
        public static readonly TypeStyle Small = new TypeStyle("type.shop.small", 36, true, false, 0, 16);
        public static readonly TypeStyle Badge = new TypeStyle("type.shop.badge", 32, true, false, 0, 20);
        /// <summary>The featured ribbon's word (the mockup's POPULAR, BEST VALUE).</summary>
        public static readonly TypeStyle CornerType = new TypeStyle("type.shop.corner", 40, true, false, 0, 18);
        /// <summary>A bundle's name on its band (the mockup's big white letters).</summary>
        public static readonly TypeStyle BandType = new TypeStyle("type.shop.band", 80, true, false, 0, 24);
        /// <summary>The price on a purchase button of the Packs tab (the mockup's big white letters in a green outline).</summary>
        public static readonly TypeStyle BuyType = new TypeStyle("type.shop.buy", 80, true, false, 0, 24);
        public static TextLook Letters => new TextLook(Rgba.White, Cream, Ink, 0.075f, 0.035f, 0.12f);
        public static TextLook DarkLetters => TextLook.Plain(Ink);
        public static readonly Rgba MoneyInk = Rgba.FromHex("#205B0D");
        public static readonly Rgba PetalPriceInk = Rgba.FromHex("#77401E");
        public static TextLook MoneyLetters => new TextLook(Rgba.White, Cream, MoneyInk, 0.085f, 0.02f, 0.1f);
        public static TextLook PetalLetters => new TextLook(PetalPriceInk, PetalPriceInk, PetalPriceInk, 0, 0, 0);
        public static TextLook BadgeLetters => new TextLook(Ink, Ink, Ink, 0.027f, 0, 0);
        public static TextLook LookFor(ShopVisual n) => n.Look ?? (n.Kind == ShopVisualKind.Button ? (n.Dark ? PetalLetters : MoneyLetters) : n.Dark ? DarkLetters : Letters);
        public static readonly ColorSet PetalsBorder = new ColorSet("shop.border.petals", Rgba.FromHex("#FFD250"), Rgba.FromHex("#FFF8CC"), Rgba.FromHex("#EAA32D"), Rgba.FromHex("#D89225"));
        public static readonly ColorSet BoostersBorder = new ColorSet("shop.border.boosters", Rgba.FromHex("#71C5F1"), Rgba.FromHex("#DBF7FF"), Rgba.FromHex("#308ECA"), Rgba.FromHex("#257BA9"));
        public static readonly ColorSet BundlesBorder = new ColorSet("shop.border.bundles", Rgba.FromHex("#E8A0D8"), Rgba.FromHex("#FFE4F4"), Rgba.FromHex("#B76AB0"), Rgba.FromHex("#955093"));
        public static readonly ColorSet NoAdsBorder = new ColorSet("shop.border.noads", Rgba.FromHex("#8AD9B4"), Rgba.FromHex("#E4FFDF"), Rgba.FromHex("#42A579"), Rgba.FromHex("#338861"));
        public static readonly ColorSet InsetBorder = new ColorSet("shop.border.inset", Rgba.FromHex("#EDC588"), Rgba.FromHex("#FFF5DA"), Rgba.FromHex("#D7A363"), Rgba.FromHex("#C28C4C"));
        public static ColorSet Border(ShopGroup group) => group switch { ShopGroup.Petals => PetalsBorder, ShopGroup.Boosters => BoostersBorder, ShopGroup.NoAds => NoAdsBorder, _ => BundlesBorder };

        public static readonly IReadOnlyList<ShopOffer> Offers = new[]
        {
            new ShopOffer("garden_small", "store.garden_bundle", 5000, "$9.99", "hero", new BoosterGrant(3,3,3,1), ShopGroup.Popular, "store.popular"),
            new ShopOffer("remove_ads", "store.remove_ads", 0, "$5.99", "noads", null, ShopGroup.Mint),
            new ShopOffer("remove_ads_bundle", "store.shop_no_ads_pack", 1200, "$9.99", "noads-basket-v2", new BoosterGrant(1,1,1,1)),
            new ShopOffer("starter_garden", "store.sprout_bundle", 2000, "$4.99", "pouch", new BoosterGrant(1,1,1,1)),
            new ShopOffer("garden_medium", "store.basket_bundle", 11000, "$19.99", "basket", new BoosterGrant(6,6,6,2)),
            new ShopOffer("garden_large", "store.royal_bundle", 25000, "$39.99", "chest", new BoosterGrant(12,12,12,3), ShopGroup.Royal, "store.best_value"),
            new ShopOffer("petals_1200", "store.preview_petals_1200", 1200, "$1.99", CoinPack(1), Look: ShopGroup.Coins),
            new ShopOffer("petals_5500", "store.preview_petals_5500", 5500, "$7.99", CoinPack(2), Look: ShopGroup.Coins),
            new ShopOffer("petals_12000", "store.preview_petals_12000", 12000, "$14.99", CoinPack(3), Look: ShopGroup.Coins),
            new ShopOffer("petals_27500", "store.preview_petals_27500", 27500, "$29.99", CoinPack(4), Look: ShopGroup.Coins),
            new ShopOffer("petals_58000", "store.preview_petals_58000", 58000, "$54.99", CoinPack(5), Look: ShopGroup.Coins),
            new ShopOffer("petals_120000", "store.preview_petals_120000", 120000, "$99.99", CoinPack(6), Look: ShopGroup.Coins),
        };

        public static bool IsShopFont(TypeStyle style) => style.Name.StartsWith("type.shop.", StringComparison.Ordinal);
        public static Box Bounds(ReferenceStoreRegions r) => new Box(r.Safe.Left + r.W * SideShare, r.Tabs.Bottom + r.W * 0.015f, r.Safe.Right - r.W * SideShare, r.NavTop - r.W * 0.015f);
        /// <summary>The cards' margin at each side in a share of the safe width (the owner's mockup of 2026-12-18: 0.011 W).</summary>
        public const float SideShare = 0.011f;
        /// <summary>The list scrolls from just under the tabs (nothing shows beside them) to behind the bottom menu; the content's end
        /// retains a menu-sized scroll reserve.</summary>
        public static Box ScrollViewport(ReferenceStoreRegions r,Box contentArea)=>new Box(contentArea.Left,r.Tabs.Bottom-r.W*.004f,contentArea.Right,r.Panel.Bottom);
        public static float ContentHeight(IReadOnlyList<ShopVisual> nodes, Box viewport)
        {
            float bottom = viewport.Top;
            foreach (ShopVisual n in nodes) bottom = Math.Max(bottom, n.Box.Bottom);
            return Math.Max(viewport.Height, bottom - viewport.Top + viewport.Width * 0.035f);
        }
        public static Box ButtonLabel(Box b, bool petals) => In(b, petals ? 0.34f : 0.07f, petals ? 0.12f : 0.06f, petals ? 0.95f : 0.93f, petals ? 0.88f : 0.88f);
        public static Box ButtonPetal(Box b)
        {
            float side = Math.Min(b.Width * 0.26f, b.Height * 0.90f);
            // Center the currency in the gap between the inner left rim and the price-label region.
            return Box.FromCenter(b.Left + b.Width * (0.055f + 0.34f) * 0.5f, b.CenterY, side, side);
        }
        public static (int Column, int Row)? BoosterCell(string name) => name switch
        {
            "boost-extra_slot" => (0, 0),
            "boost-shuffle" => (1, 0),
            "boost-return" => (0, 1),
            "boost-bloom_burst" => (1, 1),
            _ => null,
        };
        public static string ResourceName(string name) => name.StartsWith("meta-",StringComparison.Ordinal) ? MetaScreenArt.Resource("shop/"+name) : name.StartsWith("profile-frame-",StringComparison.Ordinal) ? "profile-frames-v1" : name.StartsWith("accessory-", StringComparison.Ordinal) ? "catalog-accessories-v1" : name.StartsWith("catalog-", StringComparison.Ordinal) ? "catalog-frames-v1" : name.StartsWith("boost-", StringComparison.Ordinal) ? "booster-atlas-v3" : name == "background" || name.StartsWith("price-button",StringComparison.Ordinal) || name == "hero-card-v2" || name == "noads-basket-v2" || name == "profile-gold-v1" || name == "profile-showcase-v1" || name == "profile-leaf-v1" ? name : "offer-atlas";
        /// <summary>A booster's crop in its cell of the sheet: the whole cell, since the owner's icons of 2026-12-14 are cut and
        /// centred square (<c>tools/navigation/boosters_2026_12_14.py</c>).</summary>
        public static (int Left, int Top, int Width, int Height) BoosterCrop(string name, int width, int height) => (0, 0, width, height);
        public static (int Column, int Row)? AtlasCell(string name) => name switch
        {
            "hero" => (0, 0),
            "noads" => (1, 0),
            "pouch" => (2, 0),
            "basket" => (0, 1),
            "chest" => (1, 1),
            "badge" => (2, 1),
            _ => null,
        };
        public static int AtlasLeftPadding(string name) => name == "badge" ? 40 : name == "pouch" ? 24 : 0;
        public static (int Left, int Top, int Width, int Height) AtlasCrop(string name, int width, int height)
        {
            // Measured opaque artwork bounds plus a tiny gutter: align subjects, not their different transparent margins.
            Box crop = name switch
            {
                "pouch" => new Box(31, 106, 497, 508),
                "basket" => new Box(14, 42, 512, 452),
                "chest" => new Box(24, 32, 512, 452),
                _ => new Box(AtlasLeftPadding(name), 0, 512, 512),
            };
            return ((int)(crop.Left * width / 512), (int)(crop.Top * height / 512), (int)(crop.Width * width / 512), (int)(crop.Height * height / 512));
        }

        /// <summary>The Packs tab's cards and coin packs, after the owner's mockup of 2026-12-18 ("the Shop and the profile
        /// pages need redoing"): one column of full-width cards in the offers' order (a featured bundle in its colour with its
        /// ribbon over the top-left corner, the slim Remove Ads, the cream bundles on their blue bands), then "Coins" between
        /// two lines over the coin packs three to a row. No booster purchases since the owner's word of 2026-12-14 ("remove
        /// buying boosters from the shop"): boosters come from the bundles, milestones, the Daily Reward and the level's own
        /// offers.</summary>
        public static List<ShopVisual> Build(Box area, Func<string, string> text, Func<string, bool> visible)
        {
            var nodes = new List<ShopVisual>();
            float w = area.Width;
            float gap = w * CardGap;
            float y = area.Top + w * 0.013f;
            Box Next(float share) { var b = new Box(area.Left, y, area.Right, y + w * share); y = b.Bottom + gap; return b; }
            var coins = new List<ShopOffer>();
            foreach (ShopOffer o in Offers)
            {
                if (o.Look == ShopGroup.Coins) { coins.Add(o); continue; }
                if (!visible(o.Id)) continue;
                if (o.Boosters == null) Slim(nodes, Next(SlimShare), o, text);
                else if (o.Tag != null) Featured(nodes, Next(FeaturedShare), o, text, w);
                else Plain(nodes, Next(PlainShare), o, text);
            }
            coins = coins.FindAll(o => visible(o.Id));
            if (coins.Count == 0) return nodes;
            // "Coins" between its two lines, the line's middle 0.058 W under the card above and the first row 0.047 W under it.
            float middle = y - gap + w * 0.059f;
            Section(nodes, new Box(area.Left, middle - w * SectionShare / 2f, area.Right, middle + w * SectionShare / 2f), text("store.shop_petals"));
            y = middle + w * 0.048f;
            float inset = w * CoinInset, cg = w * CoinGap, cw = (w - inset * 2f - cg * (CoinColumns - 1)) / CoinColumns, ch = cw * CoinAspect;
            for (int i = 0; i < coins.Count; i++)
            {
                float left = area.Left + inset + (i % CoinColumns) * (cw + cg), top = y + (i / CoinColumns) * (ch + w * CoinRowGap);
                Coin(nodes, new Box(left, top, left + cw, top + ch), coins[i]);
            }
            return nodes;
        }

        /// <summary>The cards' heights in shares of the column's width, and the gaps (the owner's mockup of 2026-12-18; the bundles
        /// a little taller than its since the owner's word of that day for their taller price buttons and the room round their
        /// wells).</summary>
        public const float FeaturedShare = 0.526f, PlainShare = 0.401f, SlimShare = 0.209f, SectionShare = 0.075f, CardGap = 0.0225f;
        /// <summary>The price buttons' heights in shares of the column's width: the featured bundles', the cream bundles', Remove
        /// Ads' and the coin packs' (the owner's word of 2026-12-18: "the purchase buttons must be bigger, they are too narrow in
        /// height, about 25 %": a quarter taller than the mockup's measures).</summary>
        public const float FeaturedBuy = 0.12f, PlainBuy = 0.107f, SlimBuy = 0.1136f, CoinBuy = 0.113f;
        /// <summary>The booster well's room inside a bundle (the owner's word of 2026-12-18: "inner padding in the big box, so
        /// there is a gap from its edge to the small box"): from the card's outer edge to the well's top and right side, and from
        /// the well's foot to the band, in shares of the column's width.</summary>
        public const float WellTopGap = 0.04f, WellRightGap = 0.046f, WellBandGap = 0.024f;
        /// <summary>The booster well's shadow all round it (the owner's word of 2026-12-18, "the small boxes have a shadow on the
        /// mockup, all round"): how far it reaches past the well's sides in shares of the well's width, and over its top and under
        /// its foot in shares of that reach.</summary>
        public const float WellShadow = 0.04f, WellShadowTop = 0.75f, WellShadowBottom = 1.3f;
        /// <summary>The picture of the well <paramref name="well"/>: the well with its shadow's reach round it
        /// (<see cref="ShopBodyRaster.RaisedWell"/>).</summary>
        public static Box WellPicture(Box well)
        {
            float s = well.Width * WellShadow;
            return new Box(well.Left - s, well.Top - s * WellShadowTop, well.Right + s, well.Bottom + s * WellShadowBottom);
        }
        public const int CoinColumns = 3;
        /// <summary>The coin packs' grid: its inset from the column's sides, the gaps between the cards and between the rows,
        /// and a card's height over its width.</summary>
        public const float CoinInset = 0.006f, CoinGap = 0.0133f, CoinRowGap = 0.0164f, CoinAspect = 1.275f;
        /// <summary>A coin pack card's width in shares of the column's width.</summary>
        public static float CoinColumnShare => (1f - (CoinInset * 2f) - (CoinGap * (CoinColumns - 1))) / CoinColumns;
        /// <summary>The ribbon arched round a featured card's top-left corner (the mockup's POPULAR and BEST VALUE): its box in
        /// shares of the column's width from the card's left edge and from over the card's top, its thickness, and the arch, a
        /// curve from the left end (cut flush with the card's edge, rising at 40°) to the right end (rising at 11°), in shares of
        /// the box.</summary>
        public const float CornerWidth = 0.266f, CornerHeight = 0.215f, CornerOver = 0.031f, CornerThickness = 0.072f;
        public static readonly (float X, float Y)[] CornerArch = { (0f, 0.721f), (0.418f, 0.287f), (0.895f, 0.172f) };
        /// <summary>The arch's point at <paramref name="t"/> (0 the left end, 1 the right) in the box's shares.</summary>
        public static (float X, float Y) CornerAt(float t)
        {
            float a = (1 - t) * (1 - t), b = 2 * t * (1 - t), c = t * t;
            return ((a * CornerArch[0].X) + (b * CornerArch[1].X) + (c * CornerArch[2].X), (a * CornerArch[0].Y) + (b * CornerArch[1].Y) + (c * CornerArch[2].Y));
        }

        private static Box In(Box b, float l, float t, float r, float bottom) => new Box(b.Left + b.Width * l, b.Top + b.Height * t, b.Left + b.Width * r, b.Top + b.Height * bottom);
        private static void Label(List<ShopVisual> n, Box b, string text, TypeStyle type, TextLook? look = null) => n.Add(new ShopVisual(ShopVisualKind.Text, b, text, Type: type, Look: look));
        /// <summary>
        /// The owner's coin pack picture <paramref name="size"/> (1 the smallest, 6 the biggest; 2026-12-13) in the Decor
        /// folder, for the six coin packs since the switch to Coins.
        /// </summary>
        public static string CoinPack(int size) => "decor/shop-coins-" + size;

        /// <summary>
        /// A coin pack's picture box on its card, growing with the pack (the owner, 2026-12-13: "the coins are too big when there
        /// are few, make them grow"): its area from 0.34 of the card's width squared (pack 1) to 0.44 (pack 6), at the picture's
        /// own proportions (<see cref="CoinAspect"/>), standing 0.615 of the card's width under its top as the mockup of
        /// 2026-12-18's, never taller than 0.58 nor wider than 0.9 of the card's width.
        /// </summary>
        public static Box CoinArt(Box card, string art)
        {
            const string prefix = "decor/shop-coins-";
            float cw = card.Width, bottom = card.Top + cw * 0.615f;
            int size = art.StartsWith(prefix, StringComparison.Ordinal) && int.TryParse(art.Substring(prefix.Length), out int s) ? Math.Max(1, Math.Min(6, s)) : 6;
            float aspect = CoinPictureAspect(size);
            float area = cw * cw * (0.34f + (0.02f * (size - 1)));
            float height = Math.Min(cw * 0.58f, (float)Math.Sqrt(area / aspect)), width = Math.Min(cw * 0.9f, height * aspect);
            height = width / aspect;
            return new Box(card.CenterX - (width / 2f), bottom - height, card.CenterX + (width / 2f), bottom);
        }

        /// <summary>The width over the height of the owner's coin pack picture <paramref name="size"/> (Decor/shop-coins-1…6.png).</summary>
        public static float CoinPictureAspect(int size) => size switch { 1 => 512f / 348f, 2 => 512f / 409f, 3 => 512f / 500f, 4 => 512f / 498f, 5 => 436f / 512f, _ => 488f / 512f };

        /// <summary>An offer picture's width over its height as the shop draws it (its crop in the atlas).</summary>
        public static float ArtAspect(string art)
        {
            if (art == "noads-basket-v2") return 1f;
            if (AtlasCell(art) == null) return 1f;
            var crop = AtlasCrop(art, 512, 512);
            return crop.Width / (float)Math.Max(1, crop.Height);
        }

        /// <summary>The largest box of <paramref name="aspect"/> (width over height) centred in <paramref name="box"/>, standing on its bottom.</summary>
        public static Box Fit(Box box, float aspect)
        {
            float width = Math.Min(box.Width, box.Height * aspect), height = width / aspect;
            return new Box(box.CenterX - width / 2f, box.Bottom - height, box.CenterX + width / 2f, box.Bottom);
        }

        /// <summary>A shop picture: the shop's atlas art by its name, or a Decor picture when the name is a <c>decor/</c> path.</summary>
        private static void Art(List<ShopVisual> n, Box b, string art) => n.Add(new ShopVisual(ShopVisualKind.Sprite, b, art.StartsWith("decor/", StringComparison.Ordinal) ? art : "shop/" + art));
        private static void Buy(List<ShopVisual> n, Box b, string price, string id, TypeStyle type) => n.Add(new ShopVisual(ShopVisualKind.Button, b, price, id, type, Look: BuyLetters(type)));

        /// <summary>A featured bundle (the mockup's Garden and Royal Bundles): the card in its colour, the big picture with the
        /// coins' amount over its foot, the boosters in a raised cream well, the band in its colour with the name and the price,
        /// and the ribbon arched round the top-left corner.</summary>
        private static void Featured(List<ShopVisual> n, Box b, ShopOffer o, Func<string, string> text, float column)
        {
            n.Add(new ShopVisual(ShopVisualKind.Card, b, Group: o.Look));
            Art(n, Fit(In(b, 0.046f, 0.029f, 0.541f, 0.72f), ArtAspect(o.Art)), o.Art);
            Label(n, In(b, 0.10f, 0.546f, 0.56f, 0.753f), NumberText.Group(o.Petals), BigAmount, AmountLetters);
            Box band = Band(n, b, o, text, 0.732f, 0.9696f, BandType, BuyType, column * FeaturedBuy);
            RewardPanel(n, WellBox(b, band, 0.568f, column), o.Boosters!, o.Look);
            Box corner = new Box(b.Left, b.Top - column * CornerOver, b.Left + column * CornerWidth, b.Top - column * CornerOver + column * CornerHeight);
            n.Add(new ShopVisual(ShopVisualKind.Corner, corner, Group: o.Look));
            (float mx, float my) = CornerAt(0.5f);
            (float ax, float ay) = CornerAt(0.45f);
            (float bx, float by) = CornerAt(0.55f);
            float angle = (float)(Math.Atan2((by - ay) * corner.Height, (bx - ax) * corner.Width) * 180.0 / Math.PI);
            Box line = Box.FromCenter(corner.Left + corner.Width * mx, corner.Top + corner.Height * my, column * 0.20f, column * CornerThickness * 0.84f);
            n.Add(new ShopVisual(ShopVisualKind.Text, line, text(o.Tag!), Type: CornerType, Look: CornerLetters(o.Look), Angle: angle));
        }

        /// <summary>A cream bundle on its blue band (the mockup's No Ads Pack and Sprout Bundle).</summary>
        private static void Plain(List<ShopVisual> n, Box b, ShopOffer o, Func<string, string> text)
        {
            n.Add(new ShopVisual(ShopVisualKind.Card, b, Group: o.Look));
            Art(n, Fit(In(b, 0.06f, 0.015f, 0.494f, 0.726f), ArtAspect(o.Art)), o.Art);
            Label(n, In(b, 0.08f, 0.497f, 0.52f, 0.738f), NumberText.Group(o.Petals), Amount, AmountLetters);
            Box band = Band(n, b, o, text, 0.733f, 0.970f, BandSmallType, BuyType, b.Width * PlainBuy);
            RewardPanel(n, WellBox(b, band, 0.563f, b.Width), o.Boosters!, o.Look);
        }

        /// <summary>The band along a bundle's foot between the card's rims, in its colour: the name at the left, the green price
        /// at the right, <paramref name="buy"/> tall on the band's middle. Returns the band.</summary>
        private static Box Band(List<ShopVisual> n, Box b, ShopOffer o, Func<string, string> text, float top, float bottom, TypeStyle name, TypeStyle price, float buy)
        {
            Box band = new Box(b.Left + b.Width * 0.0135f, b.Top + b.Height * top, b.Right - b.Width * 0.0135f, b.Top + b.Height * bottom);
            n.Add(new ShopVisual(ShopVisualKind.Ribbon, band, Group: o.Look));
            n.Add(new ShopVisual(ShopVisualKind.Text, new Box(b.Left + b.Width * (o.Look == ShopGroup.Plain ? 0.093f : 0.087f), band.Top, b.Left + b.Width * 0.62f, band.Bottom), text(o.NameKey), Type: name, Look: BandLetters(o.Look), Left: true));
            Buy(n, new Box(b.Left + b.Width * (o.Look == ShopGroup.Plain ? 0.645f : 0.637f), band.CenterY - buy / 2f, b.Right - b.Width * 0.026f, band.CenterY + buy / 2f), o.Price, o.Id, price);
            return band;
        }

        /// <summary>A bundle's booster well: from <paramref name="left"/> of the card's width to <see cref="WellRightGap"/> short
        /// of its right edge, <see cref="WellTopGap"/> under its top, <see cref="WellBandGap"/> over its band.</summary>
        private static Box WellBox(Box b, Box band, float left, float column) => new Box(b.Left + b.Width * left, b.Top + column * WellTopGap, b.Right - column * WellRightGap, band.Top - column * WellBandGap);

        /// <summary>The slim mint Remove Ads: its picture filling the card's height, the title and two lines under it (the key's
        /// <c>|</c> breaks them), the price.</summary>
        private static void Slim(List<ShopVisual> n, Box b, ShopOffer o, Func<string, string> text)
        {
            n.Add(new ShopVisual(ShopVisualKind.Card, b, Group: o.Look));
            Art(n, Fit(In(b, 0.02f, -0.03f, 0.31f, 0.96f), ArtAspect(o.Art)), o.Art);
            Label(n, In(b, 0.305f, 0.12f, 0.69f, 0.54f), text(o.NameKey), SlimTitleType, SlimTitleLetters);
            string[] lines = text("store.remove_ads_details").Split('|');
            for (int i = 0; i < lines.Length && i < 2; i++)
                Label(n, In(b, 0.31f, 0.525f + (i * 0.18f), 0.69f, 0.745f + (i * 0.18f)), lines[i], Small, DetailLetters);
            float buy = b.Width * SlimBuy, middle = b.Top + b.Height * 0.5325f;
            Buy(n, new Box(b.Left + b.Width * 0.692f, middle - buy / 2f, b.Left + b.Width * 0.985f, middle + buy / 2f), o.Price, o.Id, BuyType);
        }

        /// <summary>The coin packs' title between two lines, the box's middle on the lines' middle.</summary>
        private static void Section(List<ShopVisual> n, Box b, string title)
        {
            float w = b.Width, thick = w * 0.0115f;
            n.Add(new ShopVisual(ShopVisualKind.Line, new Box(b.Left + w * 0.05f, b.CenterY - thick / 2f, b.Left + w * 0.364f, b.CenterY + thick / 2f)));
            n.Add(new ShopVisual(ShopVisualKind.Line, new Box(b.Left + w * 0.635f, b.CenterY - thick / 2f, b.Left + w * 0.95f, b.CenterY + thick / 2f)));
            Label(n, new Box(b.Left + w * 0.37f, b.Top - w * 0.03f, b.Left + w * 0.63f, b.Bottom + w * 0.03f), title, SectionType, SectionLetters);
        }

        /// <summary>A coin pack: the cream card, the owner's coins growing with the pack, the amount and the price.</summary>
        private static void Coin(List<ShopVisual> n, Box b, ShopOffer o)
        {
            n.Add(new ShopVisual(ShopVisualKind.Card, b, Group: ShopGroup.Coins));
            Art(n, CoinArt(b, o.Art), o.Art);
            Label(n, In(b, 0.04f, 0.477f, 0.96f, 0.666f), NumberText.Group(o.Petals), CoinAmount, CoinLetters);
            float buy = b.Width * CoinBuy / CoinColumnShare, foot = b.Bottom - b.Width * 0.0565f;
            Buy(n, new Box(b.Left + b.Width * 0.041f, foot - buy, b.Left + b.Width * 0.959f, foot), o.Price, o.Id, BuySmallType);
        }

        /// <summary>The boosters in a raised cream well, two by two, each its icon with its count over the icon's foot.</summary>
        private static void RewardPanel(List<ShopVisual> n, Box b, BoosterGrant g, ShopGroup group)
        {
            n.Add(new ShopVisual(ShopVisualKind.RewardBox, group >= ShopGroup.Popular ? WellPicture(b) : b, Group: group));
            float padX = b.Width * 0.05f, padY = b.Height * 0.035f;
            float cellW = (b.Width - padX * 2) / 2f, cellH = (b.Height - padY * 2) / 2f;
            float side = Math.Min(cellW * 0.84f, cellH * 0.86f);
            string[] ids = { "extra_slot", "shuffle", "return", "bloom_burst" };
            int[] counts = { g.ExtraSlot, g.Shuffle, g.Return, g.BloomBurst };
            for (int i = 0; i < 4; i++)
            {
                float cx = b.Left + padX + ((i % 2) + 0.5f) * cellW, top = b.Top + padY + (i / 2) * cellH;
                Box icon = Box.FromCenter(cx, top + cellH * 0.43f, side, side);
                n.Add(new ShopVisual(ShopVisualKind.Sprite, icon, "shop/boost-" + ids[i]));
                Label(n, Box.FromCenter(cx, icon.Bottom - side * 0.10f, cellW, side * 0.62f), "×" + counts[i], Count, CountLetters);
            }
        }

        // The mockup's colours (2026-12-18), measured on its pixels.
        /// <summary>A card of the mockup: its thin outer edge, its rim (lit at the top, deeper at the bottom), the hairline inside
        /// the rim and its face from top to bottom.</summary>
        public sealed record PlaqueColors(string Name, Rgba Edge, Rgba RimTop, Rgba Rim, Rgba RimBottom, Rgba Hairline, Rgba FaceTop, Rgba FaceBottom);
        /// <summary>A band or a well of the mockup: the light line along its top, its face from top to bottom and its bottom edge.</summary>
        public sealed record StripColors(string Name, Rgba TopLine, Rgba Top, Rgba Bottom, Rgba BottomLine);

        public static readonly PlaqueColors PopularCard = new PlaqueColors("shop.card.popular", Rgba.FromHex("#E08A12"), Rgba.FromHex("#FEFDD2"), Rgba.FromHex("#FCD12E"), Rgba.FromHex("#FFA801"), Rgba.FromHex("#F5C02A"), Rgba.FromHex("#FDEA93"), Rgba.FromHex("#FDE06D"));
        public static readonly PlaqueColors RoyalCard = new PlaqueColors("shop.card.royal", Rgba.FromHex("#9260EF"), Rgba.FromHex("#FDF8FE"), Rgba.FromHex("#E5A4FE"), Rgba.FromHex("#C98AF2"), Rgba.FromHex("#C37FF4"), Rgba.FromHex("#EABDFD"), Rgba.FromHex("#E1AAFE"));
        public static readonly PlaqueColors MintCard = new PlaqueColors("shop.card.mint", Rgba.FromHex("#7FCB86"), Rgba.FromHex("#F2FFF0"), Rgba.FromHex("#D2FCCF"), Rgba.FromHex("#A9E8A8"), Rgba.FromHex("#AFE8AD"), Rgba.FromHex("#C9F8CF"), Rgba.FromHex("#B7F5C0"));
        public static readonly PlaqueColors PlainCard = new PlaqueColors("shop.card.plain", Rgba.FromHex("#D4A867"), Rgba.FromHex("#FFF8E2"), Rgba.FromHex("#FFE9B2"), Rgba.FromHex("#F2C98C"), Rgba.FromHex("#FDDAA3"), Rgba.FromHex("#FEEDC9"), Rgba.FromHex("#FDE8BE"));
        public static readonly PlaqueColors CoinCard = new PlaqueColors("shop.card.coins", Rgba.FromHex("#8F5A2E"), Rgba.FromHex("#FCFCF9"), Rgba.FromHex("#F5D694"), Rgba.FromHex("#DAA375"), Rgba.FromHex("#F6CF99"), Rgba.FromHex("#FEF0D1"), Rgba.FromHex("#FBE5B6"));
        public static readonly StripColors PopularBand = new StripColors("shop.band.popular", Rgba.FromHex("#FEF9DF"), Rgba.FromHex("#FC9B28"), Rgba.FromHex("#F67B04"), Rgba.FromHex("#E35A02"));
        public static readonly StripColors RoyalBand = new StripColors("shop.band.royal", Rgba.FromHex("#FEFCFE"), Rgba.FromHex("#AF57FC"), Rgba.FromHex("#8636D5"), Rgba.FromHex("#7825C8"));
        public static readonly StripColors PlainBand = new StripColors("shop.band.plain", Rgba.FromHex("#619AF7"), Rgba.FromHex("#3774FA"), Rgba.FromHex("#1844C5"), Rgba.FromHex("#001A95"));
        /// <summary>The raised cream wells of the boosters, the Royal's peach.</summary>
        public static readonly StripColors CreamWell = new StripColors("shop.well.cream", Rgba.FromHex("#FFFFFF"), Rgba.FromHex("#FEF1D5"), Rgba.FromHex("#FEE5B6"), Rgba.FromHex("#E5AA43"));
        public static readonly StripColors RoyalWell = new StripColors("shop.well.royal", Rgba.FromHex("#FDFDF7"), Rgba.FromHex("#FDE5C9"), Rgba.FromHex("#FDDFB1"), Rgba.FromHex("#E9A85E"));
        /// <summary>The ribbons arched round the featured cards' corners: the red POPULAR and the gold BEST VALUE.</summary>
        public static readonly StripColors PopularCorner = new StripColors("shop.corner.popular", Rgba.FromHex("#FE7264"), Rgba.FromHex("#F72F30"), Rgba.FromHex("#DC100F"), Rgba.FromHex("#A2260C"));
        public static readonly StripColors RoyalCorner = new StripColors("shop.corner.royal", Rgba.FromHex("#FEFA82"), Rgba.FromHex("#FBE74A"), Rgba.FromHex("#FCCB17"), Rgba.FromHex("#F9A601"));
        /// <summary>The sky lines either side of the coin packs' title: the highlight, the line and its lower edge.</summary>
        public static readonly StripColors SectionLine = new StripColors("shop.section.line", Rgba.FromHex("#C9FFFF"), Rgba.FromHex("#72CFFB"), Rgba.FromHex("#5DB4F2"), Rgba.FromHex("#3486DE"));
        /// <summary>The page's navy, the edge of the white titles over it.</summary>
        public static readonly Rgba Navy = Rgba.FromHex("#00188D");
        /// <summary>
        /// A raised slab of the profile's mockup (its card, its achievements, its note): the light line along its top, its thin
        /// sides, its face from top to bottom, the lip under it and that lip's lower edge, and the shadow it throws on the page.
        /// </summary>
        public sealed record SlabColors(string Name, Rgba TopLine, Rgba Side, Rgba FaceTop, Rgba FaceBottom, Rgba Lip, Rgba LipEdge, Rgba Shadow);

        public static readonly SlabColors ProfileCard = new SlabColors("shop.profile.card", Rgba.FromHex("#FBFCFE"), Rgba.FromHex("#FDDFB6"), Rgba.FromHex("#FEEFD6"), Rgba.FromHex("#FEE8C3"), Rgba.FromHex("#F5C68A"), Rgba.FromHex("#DDB384"), Rgba.FromHex("#0A2789"));
        public static readonly SlabColors ProfileTile = new SlabColors("shop.profile.tile", Rgba.FromHex("#F6F8FD"), Rgba.FromHex("#F9DCB0"), Rgba.FromHex("#FEEED1"), Rgba.FromHex("#FDE5B5"), Rgba.FromHex("#F2CB99"), Rgba.FromHex("#D6AC7A"), Rgba.FromHex("#000C67"));
        /// <summary>The page note's navy slab: its light top line, a lighter lip under it.</summary>
        public static readonly SlabColors ProfileNote = new SlabColors("shop.profile.note", Rgba.FromHex("#89A7ED"), Rgba.FromHex("#2C4DB6"), Rgba.FromHex("#102B82"), Rgba.FromHex("#0D257E"), Rgba.FromHex("#3E5EC7"), Rgba.FromHex("#2A47AA"), Rgba.FromHex("#030C45"));
        /// <summary>The green rim round the badge worn: its highlight, its green from top to bottom and its edges.</summary>
        public static readonly StripColors ProfileWorn = new StripColors("shop.profile.worn", Rgba.FromHex("#C8F562"), Rgba.FromHex("#7FDB17"), Rgba.FromHex("#3E9A0B"), Rgba.FromHex("#3E9F14"));
        /// <summary>An achievement's progress pill: sunk cream in a hairline, the complete one's green.</summary>
        public static readonly StripColors ProfilePill = new StripColors("shop.profile.pill", Rgba.FromHex("#FFFFFF"), Rgba.FromHex("#FEF0D5"), Rgba.FromHex("#FDE9C7"), Rgba.FromHex("#EBCFA6"));
        public static readonly StripColors ProfilePillDone = new StripColors("shop.profile.pill_done", Rgba.FromHex("#C3F57A"), Rgba.FromHex("#7CE303"), Rgba.FromHex("#26B402"), Rgba.FromHex("#1F9A02"));
        public static readonly Rgba ProfilePillLine = Rgba.FromHex("#A57B53");
        public static readonly Rgba ProfilePillDoneLine = Rgba.FromHex("#2F9700");
        /// <summary>Edit profile's well: its border, its shaded top fading to its cream.</summary>
        public static readonly StripColors EditWell = new StripColors("shop.profile.well", Rgba.FromHex("#DEB477"), Rgba.FromHex("#F3DBB3"), Rgba.FromHex("#FEEBC7"), Rgba.FromHex("#DEB477"));
        /// <summary>The thin line round each avatar of Edit profile, and the chosen one's green.</summary>
        public static readonly Rgba CellLine = Rgba.FromHex("#C19C7FC0");
        public static readonly Rgba CellChosen = Rgba.FromHex("#4DB513");
        /// <summary>Edit profile's scroll bar: its track and the part in view.</summary>
        public static readonly Rgba ScrollTrack = Rgba.FromHex("#E8CCA2");
        public static readonly Rgba ScrollThumb = Rgba.FromHex("#BD8D54");
        /// <summary>The round buttons of the profile's mockup: the blue arrows in a cream ring, the green pencil in a gold one.</summary>
        public static readonly StripColors RoundBlueFace = new StripColors("shop.round.blue", Rgba.FromHex("#C6F4FF"), Rgba.FromHex("#6CDEFD"), Rgba.FromHex("#03A6FE"), Rgba.FromHex("#0480F0"));
        public static readonly StripColors RoundCreamRing = new StripColors("shop.round.cream", Rgba.FromHex("#FFFFFF"), Rgba.FromHex("#FCF1D8"), Rgba.FromHex("#FFCE8F"), Rgba.FromHex("#B98A55"));
        public static readonly StripColors RoundGreenFace = new StripColors("shop.round.green", Rgba.FromHex("#D2FA9A"), Rgba.FromHex("#6FDB1D"), Rgba.FromHex("#02940F"), Rgba.FromHex("#005B08"));
        public static readonly StripColors RoundGoldRing = new StripColors("shop.round.gold", Rgba.FromHex("#FFF3B8"), Rgba.FromHex("#FFDB63"), Rgba.FromHex("#F3B43C"), Rgba.FromHex("#DA8A28"));
        /// <summary>The arrows' white chevron's edge.</summary>
        public static readonly Rgba ChevronLine = Rgba.FromHex("#2C5BB2");
        /// <summary>The profile's dark letters: maroon, no outline (its name, the Level, the ID, the achievements' names).</summary>
        public static TextLook Maroon => new TextLook(Rgba.FromHex("#4A1005"), Rgba.FromHex("#3C0B05"), Rgba.FromHex("#3C0B05"), 0, 0, 0);
        /// <summary>The page note's white letters.</summary>
        public static TextLook NoteLetters => new TextLook(Rgba.FromHex("#F9F9FB"), Rgba.FromHex("#F9F9FB"), Rgba.FromHex("#F9F9FB"), 0, 0, 0);


        public static PlaqueColors CardColors(ShopGroup group) => group switch
        {
            ShopGroup.Popular => PopularCard,
            ShopGroup.Royal => RoyalCard,
            ShopGroup.Mint => MintCard,
            ShopGroup.Coins => CoinCard,
            _ => PlainCard,
        };
        public static StripColors BandColors(ShopGroup group) => group == ShopGroup.Popular ? PopularBand : group == ShopGroup.Royal ? RoyalBand : PlainBand;
        public static StripColors CornerColors(ShopGroup group) => group == ShopGroup.Royal ? RoyalCorner : PopularCorner;

        // The mockup's letters: sizes give its cap heights in shares of the screen's width, outlines and extrusions in shares
        // of the font size.
        public static readonly TypeStyle BigAmount = new TypeStyle("type.shop.amount_big", 88, true, false, 0, 24);
        public static readonly TypeStyle CoinAmount = new TypeStyle("type.shop.amount_coin", 66, true, false, 0, 20);
        public static readonly TypeStyle BandSmallType = new TypeStyle("type.shop.band_small", 56, true, false, 0, 20);
        public static readonly TypeStyle BuySmallType = new TypeStyle("type.shop.buy_small", 54, true, false, 0, 18);
        public static readonly TypeStyle SlimTitleType = new TypeStyle("type.shop.slim_title", 60, true, false, 0, 20);
        public static readonly TypeStyle SectionType = new TypeStyle("type.shop.section", 84, true, false, 0, 24);
        /// <summary>The amounts under the bundles' pictures: white in a dark brown outline.</summary>
        public static TextLook AmountLetters => new TextLook(Rgba.White, Cream, Rgba.FromHex("#420C03"), 0.08f, 0.056f, 0.12f);
        /// <summary>The coin packs' amounts: white fading to sand in a dark brown outline.</summary>
        public static TextLook CoinLetters => new TextLook(Rgba.White, Rgba.FromHex("#F4E3CE"), Rgba.FromHex("#3D0600"), 0.075f, 0.07f, 0.1f);
        /// <summary>The boosters' counts: white in a near black outline.</summary>
        public static TextLook CountLetters => new TextLook(Rgba.White, Cream, Rgba.FromHex("#320000"), 0.085f, 0.08f, 0.1f);
        /// <summary>A band's name: white letters outlined in the band's darkest colour.</summary>
        public static TextLook BandLetters(ShopGroup group) => group == ShopGroup.Popular ? new TextLook(Rgba.White, Cream, Rgba.FromHex("#4A0B00"), 0.092f, 0.055f, 0.12f)
            : group == ShopGroup.Royal ? new TextLook(Rgba.White, Rgba.FromHex("#EAE1F4"), Rgba.FromHex("#1C004D"), 0.095f, 0.05f, 0.12f)
            : new TextLook(Rgba.White, Rgba.FromHex("#EEF2FF"), Rgba.FromHex("#05228C"), 0.065f, 0.09f, 0.12f);
        /// <summary>A price: white in a dark green outline, the smaller price's outline relatively thicker.</summary>
        public static TextLook BuyLetters(TypeStyle type) => new TextLook(Rgba.White, Rgba.White, Rgba.FromHex("#003D00"), type.Size < 60 ? 0.088f : 0.07f, type.Size < 60 ? 0.088f : 0.07f, 0.1f);
        /// <summary>The ribbon's word: white in a dark red outline on the red ribbon, brown on the gold one.</summary>
        public static TextLook CornerLetters(ShopGroup group) => group == ShopGroup.Royal ? new TextLook(Rgba.FromHex("#572502"), Rgba.FromHex("#4E1803"), Rgba.FromHex("#4E1803"), 0, 0, 0) : new TextLook(Rgba.White, Rgba.White, Rgba.FromHex("#690401"), 0.11f, 0.02f, 0.08f);
        /// <summary>Remove Ads' title: white in a dark brown outline, as every other title.</summary>
        public static TextLook SlimTitleLetters => new TextLook(Rgba.White, Cream, Rgba.FromHex("#600600"), 0.10f, 0.06f, 0.12f);
        /// <summary>Remove Ads' two lines: dark brown, no outline.</summary>
        public static TextLook DetailLetters => new TextLook(Rgba.FromHex("#441D07"), Rgba.FromHex("#3B1300"), Rgba.FromHex("#3B1300"), 0, 0, 0);
        /// <summary>Brown letters in a white outline (kept for the earlier looks).</summary>
        public static TextLook OutlinedInk => new TextLook(Ink, Ink, Rgba.White, 0.075f, 0f, 0.10f);
        /// <summary>White letters with a thin navy edge and a navy drop under them (the coin packs' title and the profile's
        /// "Achievements" over the blue page).</summary>
        public static TextLook SectionLetters => new TextLook(Rgba.White, Rgba.FromHex("#F0F2F8"), Navy, 0.04f, 0.075f, 0.15f);

        public static byte[] Surface(ShopVisualKind kind, int w, int h, ShopGroup group = ShopGroup.Bundles) => kind switch
        {
            ShopVisualKind.Button => UiRaster.ButtonFace(w, h, Green, 0.38f, true),
            ShopVisualKind.Ribbon => ShopBodyRaster.Band(w, h, h * 0.34f, BandColors(group)),
            ShopVisualKind.Corner => ShopBodyRaster.Ribbon(w, h, CornerColors(group)),
            ShopVisualKind.Line => ShopBodyRaster.Rod(w, h, SectionLine),
            ShopVisualKind.Well => ShopBodyRaster.Framed(w, h, 0.48f, InsetBorder, Well, 0.08f, true, 0.18f),
            ShopVisualKind.RewardBox when group >= ShopGroup.Popular => ShopBodyRaster.RaisedWell(w, h, 0.118f, group == ShopGroup.Royal ? RoyalWell : CreamWell),
            ShopVisualKind.RewardBox => ShopBodyRaster.Framed(w, h, 0.18f, InsetBorder, Card, 0.03f, true),
            ShopVisualKind.Card when group >= ShopGroup.Popular => NewCard(w, h, group),
            _ => ShopBodyRaster.Framed(w, h, group == ShopGroup.Boosters ? 0.20f : 0.16f, Border(group), Card, 0.038f),
        };

        /// <summary>A card of the mockup of 2026-12-18 (<see cref="ShopBodyRaster.Plaque"/>): its corners and rim in shares of its
        /// width, so every big card's corner looks alike and the coin packs' match their smaller size.</summary>
        private static byte[] NewCard(int w, int h, ShopGroup group)
        {
            (float radius, float rim) = group switch
            {
                ShopGroup.Coins => (0.144f, 0.035f),
                ShopGroup.Popular => (0.052f, 0.0148f),
                ShopGroup.Royal => (0.057f, 0.0133f),
                ShopGroup.Mint => (0.046f, 0.0105f),
                _ => (0.049f, 0.0123f),
            };
            return ShopBodyRaster.Plaque(w, h, w * radius, w * rim, CardColors(group));
        }
    }
}
