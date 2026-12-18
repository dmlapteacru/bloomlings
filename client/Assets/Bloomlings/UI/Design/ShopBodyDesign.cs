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
    public sealed record ShopVisual(ShopVisualKind Kind, Box Box, string Value = "", string Id = "", TypeStyle? Type = null, bool Dark = false, ShopGroup Group = ShopGroup.Bundles, TextLook? Look = null, float Angle = 0, Rgba? Tint = null);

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
        public static readonly TypeStyle Count = new TypeStyle("type.shop.count", 62, true, false, 0, 24);
        public static readonly TypeStyle Small = new TypeStyle("type.shop.small", 36, true, false, 0, 16);
        public static readonly TypeStyle Badge = new TypeStyle("type.shop.badge", 32, true, false, 0, 20);
        /// <summary>The featured ribbon's word (the mockup's POPULAR, BEST VALUE).</summary>
        public static readonly TypeStyle CornerType = new TypeStyle("type.shop.corner", 40, true, false, 0, 18);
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
        public static Box Bounds(ReferenceStoreRegions r) => new Box(r.Safe.Left + r.W * 0.025f, r.Tabs.Bottom + r.W * 0.015f, r.Safe.Right - r.W * 0.025f, r.NavTop - r.W * 0.015f);
        /// <summary>Only visual clipping extends behind navigation; the content's end retains a menu-sized scroll reserve.</summary>
        public static Box ScrollViewport(ReferenceStoreRegions r,Box contentArea)=>new Box(contentArea.Left,r.Tabs.Top+r.Tabs.Height*.065f,contentArea.Right,r.Panel.Bottom);
        public static float ContentHeight(IReadOnlyList<ShopVisual> nodes, Box viewport)
        {
            float bottom = viewport.Top;
            foreach (ShopVisual n in nodes) bottom = Math.Max(bottom, n.Box.Bottom);
            return Math.Max(viewport.Height, bottom - viewport.Top + viewport.Width * 0.035f);
        }
        public static Box ButtonLabel(Box b, bool petals) => In(b, petals ? 0.34f : 0.05f, petals ? 0.12f : 0.20f, 0.95f, petals ? 0.88f : 0.80f);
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
            float y = area.Top + w * 0.02f;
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
            Section(nodes, Next(SectionShare), text("store.shop_petals"));
            float cg = w * CoinGap, cw = (w - cg * (CoinColumns - 1)) / CoinColumns, ch = cw * CoinAspect;
            for (int i = 0; i < coins.Count; i++)
            {
                float left = area.Left + (i % CoinColumns) * (cw + cg), top = y + (i / CoinColumns) * (ch + cg);
                Coin(nodes, new Box(left, top, left + cw, top + ch), coins[i]);
            }
            return nodes;
        }

        /// <summary>The cards' heights in shares of the column's width, and the gaps (the owner's mockup of 2026-12-18).</summary>
        public const float FeaturedShare = 0.50f, PlainShare = 0.355f, SlimShare = 0.215f, SectionShare = 0.095f, CardGap = 0.028f;
        public const int CoinColumns = 3;
        public const float CoinGap = 0.025f, CoinAspect = 1.19f;
        /// <summary>The ribbon over a featured card's top-left corner: its tilt in degrees (rising to the right) and its box in
        /// shares of the column's width.</summary>
        public const float CornerAngle = 26f, CornerWidth = 0.30f, CornerHeight = 0.17f, CornerThickness = 0.34f;

        private static Box In(Box b, float l, float t, float r, float bottom) => new Box(b.Left + b.Width * l, b.Top + b.Height * t, b.Left + b.Width * r, b.Top + b.Height * bottom);
        private static void Label(List<ShopVisual> n, Box b, string text, TypeStyle type, TextLook? look = null) => n.Add(new ShopVisual(ShopVisualKind.Text, b, text, Type: type, Look: look));
        /// <summary>
        /// The owner's coin pack picture <paramref name="size"/> (1 the smallest, 6 the biggest; 2026-12-13) in the Decor
        /// folder, for the six coin packs since the switch to Coins.
        /// </summary>
        public static string CoinPack(int size) => "decor/shop-coins-" + size;

        /// <summary>
        /// A coin pack's picture box, growing with the pack (the owner, 2026-12-13: "the coins are too big when there are few,
        /// make them grow"): pack 1 at 55% of the card's art box, pack 6 at all of it, standing on the box's bottom.
        /// </summary>
        public static Box CoinArt(Box box, string art)
        {
            const string prefix = "decor/shop-coins-";
            if (!art.StartsWith(prefix, StringComparison.Ordinal) || !int.TryParse(art.Substring(prefix.Length), out int size)) return box;
            float k = 0.55f + (0.09f * (Math.Max(1, Math.Min(6, size)) - 1));
            return new Box(box.CenterX - (box.Width * k / 2f), box.Bottom - (box.Height * k), box.CenterX + (box.Width * k / 2f), box.Bottom);
        }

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
        private static void Buy(List<ShopVisual> n, Box b, string price, string id) => n.Add(new ShopVisual(ShopVisualKind.Button, b, price, id, Price));

        /// <summary>A featured bundle (the mockup's Garden and Royal Bundles): the card in its colour, the picture with the coins'
        /// amount over its foot, the boosters in a cream well, the band in its colour with the name and the price, and the
        /// ribbon over the top-left corner.</summary>
        private static void Featured(List<ShopVisual> n, Box b, ShopOffer o, Func<string, string> text, float column)
        {
            n.Add(new ShopVisual(ShopVisualKind.Card, b, Group: o.Look));
            Art(n, Fit(In(b, 0.035f, 0.035f, 0.535f, 0.80f), ArtAspect(o.Art)), o.Art);
            Label(n, In(b, 0.07f, 0.585f, 0.50f, 0.765f), NumberText.Group(o.Petals), Amount);
            RewardPanel(n, In(b, 0.565f, 0.075f, 0.955f, 0.715f), o.Boosters!, o.Look);
            Band(n, b, o, text, 0.745f);
            Box corner = new Box(b.Left - column * 0.018f, b.Top - column * 0.032f, b.Left - column * 0.018f + column * CornerWidth, b.Top - column * 0.032f + column * CornerHeight);
            n.Add(new ShopVisual(ShopVisualKind.Corner, corner, Group: o.Look));
            Box line = Box.FromCenter(corner.CenterX, corner.CenterY, corner.Width * 0.66f, corner.Height * CornerThickness * 0.78f);
            n.Add(new ShopVisual(ShopVisualKind.Text, line, text(o.Tag!), Type: CornerType, Look: CornerLetters(o.Look), Angle: -CornerAngle));
        }

        /// <summary>A cream bundle on its blue band (the mockup's No Ads Pack and Sprout Bundle).</summary>
        private static void Plain(List<ShopVisual> n, Box b, ShopOffer o, Func<string, string> text)
        {
            n.Add(new ShopVisual(ShopVisualKind.Card, b, Group: o.Look));
            Art(n, Fit(In(b, 0.045f, 0.035f, 0.525f, 0.77f), ArtAspect(o.Art)), o.Art);
            Label(n, In(b, 0.08f, 0.49f, 0.49f, 0.71f), NumberText.Group(o.Petals), Amount);
            RewardPanel(n, In(b, 0.575f, 0.06f, 0.955f, 0.695f), o.Boosters!, o.Look);
            Band(n, b, o, text, 0.71f);
        }

        /// <summary>The band along a bundle's foot in its colour, its name at the left and the green price at the right.</summary>
        private static void Band(List<ShopVisual> n, Box b, ShopOffer o, Func<string, string> text, float top)
        {
            Box band = new Box(b.Left + b.Width * 0.018f, b.Top + b.Height * top, b.Right - b.Width * 0.018f, b.Bottom - b.Height * 0.035f);
            n.Add(new ShopVisual(ShopVisualKind.Ribbon, band, Group: o.Look));
            Box inside = band.Inset(band.Height * 0.06f);
            Label(n, new Box(b.Left + b.Width * 0.05f, inside.Top, b.Left + b.Width * 0.625f, inside.Bottom), text(o.NameKey), Title, BandLetters(o.Look));
            Buy(n, new Box(b.Left + b.Width * 0.645f, inside.Top, b.Right - b.Width * 0.035f, inside.Bottom), o.Price, o.Id);
        }

        /// <summary>The slim mint Remove Ads: its picture, the title and two lines under it (the key's <c>|</c> breaks them), the price.</summary>
        private static void Slim(List<ShopVisual> n, Box b, ShopOffer o, Func<string, string> text)
        {
            n.Add(new ShopVisual(ShopVisualKind.Card, b, Group: o.Look));
            Art(n, Fit(In(b, 0.025f, 0.07f, 0.30f, 0.93f), ArtAspect(o.Art)), o.Art);
            Label(n, In(b, 0.30f, 0.13f, 0.70f, 0.47f), text(o.NameKey), Title, OutlinedInk);
            string[] lines = text("store.remove_ads_details").Split('|');
            for (int i = 0; i < lines.Length && i < 2; i++)
                Label(n, In(b, 0.31f, 0.50f + (i * 0.18f), 0.69f, 0.68f + (i * 0.18f)), lines[i], Small, DarkLetters);
            Buy(n, In(b, 0.71f, 0.265f, 0.975f, 0.735f), o.Price, o.Id);
        }

        /// <summary>The coin packs' title between two lines.</summary>
        private static void Section(List<ShopVisual> n, Box b, string title)
        {
            n.Add(new ShopVisual(ShopVisualKind.Line, In(b, 0.05f, 0.46f, 0.33f, 0.56f)));
            n.Add(new ShopVisual(ShopVisualKind.Line, In(b, 0.67f, 0.46f, 0.95f, 0.56f)));
            Label(n, In(b, 0.30f, 0.04f, 0.70f, 0.96f), title, Title, SectionLetters);
        }

        /// <summary>A coin pack: the cream card, the owner's coins growing with the pack, the amount and the price.</summary>
        private static void Coin(List<ShopVisual> n, Box b, ShopOffer o)
        {
            n.Add(new ShopVisual(ShopVisualKind.Card, b, Group: ShopGroup.Coins));
            Art(n, CoinArt(In(b, 0.07f, 0.04f, 0.93f, 0.55f), o.Art), o.Art);
            Label(n, In(b, 0.04f, 0.53f, 0.96f, 0.715f), NumberText.Group(o.Petals), Amount, OutlinedInk);
            Buy(n, In(b, 0.06f, 0.73f, 0.94f, 0.95f), o.Price, o.Id);
        }

        /// <summary>The boosters in a cream well, two by two, each its icon with its count over the icon's foot.</summary>
        private static void RewardPanel(List<ShopVisual> n, Box b, BoosterGrant g, ShopGroup group)
        {
            n.Add(new ShopVisual(ShopVisualKind.RewardBox, b, Group: group));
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
                Label(n, Box.FromCenter(cx, icon.Bottom - side * 0.12f, cellW, side * 0.66f), "×" + counts[i], Count);
            }
        }

        // The mockup's colours (2026-12-18): Name, Face, Top, Lip, Line.
        public static readonly ColorSet PopularBorder = new ColorSet("shop.border.popular", Rgba.FromHex("#F9B233"), Rgba.FromHex("#FFE08A"), Rgba.FromHex("#DE8A12"), Rgba.FromHex("#C0700C"));
        public static readonly ColorSet PopularFace = new ColorSet("shop.card.popular", Rgba.FromHex("#FFD966"), Rgba.FromHex("#FFF2B8"), Rgba.FromHex("#F0BE45"), Rgba.FromHex("#D9A02E"));
        public static readonly ColorSet RoyalBorder = new ColorSet("shop.border.royal", Rgba.FromHex("#B079E8"), Rgba.FromHex("#E1C4FF"), Rgba.FromHex("#8550C9"), Rgba.FromHex("#6B37B0"));
        public static readonly ColorSet RoyalFace = new ColorSet("shop.card.royal", Rgba.FromHex("#D7BCF6"), Rgba.FromHex("#F1E6FF"), Rgba.FromHex("#BC9AE8"), Rgba.FromHex("#A07CD6"));
        public static readonly ColorSet MintBorder = new ColorSet("shop.border.mint", Rgba.FromHex("#A6E3B0"), Rgba.FromHex("#E6FBE6"), Rgba.FromHex("#6CC384"), Rgba.FromHex("#4FA568"));
        public static readonly ColorSet MintFace = new ColorSet("shop.card.mint", Rgba.FromHex("#CFF1CF"), Rgba.FromHex("#EEFCEA"), Rgba.FromHex("#A8DCA4"), Rgba.FromHex("#86C483"));
        public static readonly ColorSet PlainBorder = new ColorSet("shop.border.plain", Rgba.FromHex("#F2D9A8"), Rgba.FromHex("#FFF6E0"), Rgba.FromHex("#D9B47A"), Rgba.FromHex("#C49A5C"));
        public static readonly ColorSet PlainFace = new ColorSet("shop.card.plain", Rgba.FromHex("#FFF0D2"), Rgba.FromHex("#FFFAEC"), Rgba.FromHex("#F0D7A6"), Rgba.FromHex("#D9B77E"));
        public static readonly ColorSet WellBorder = new ColorSet("shop.border.well", Rgba.FromHex("#F3DDB3"), Rgba.FromHex("#FFF8E8"), Rgba.FromHex("#E0C38E"), Rgba.FromHex("#CDAB72"));
        public static readonly ColorSet WellFace = new ColorSet("shop.well.cream", Rgba.FromHex("#FFF1D6"), Rgba.FromHex("#FFFBF1"), Rgba.FromHex("#EFD9AE"), Rgba.FromHex("#E0C38E"));
        public static readonly ColorSet PopularBand = new ColorSet("shop.band.popular", Rgba.FromHex("#F68B1F"), Rgba.FromHex("#FFB347"), Rgba.FromHex("#D0670A"), Rgba.FromHex("#9C4A05"));
        public static readonly ColorSet RoyalBand = new ColorSet("shop.band.royal", Rgba.FromHex("#8F4FD1"), Rgba.FromHex("#B27BEA"), Rgba.FromHex("#6E34AE"), Rgba.FromHex("#4E2088"));
        public static readonly ColorSet PlainBand = new ColorSet("shop.band.plain", Rgba.FromHex("#2F63D6"), Rgba.FromHex("#5A8CF0"), Rgba.FromHex("#1F48AA"), Rgba.FromHex("#142F7A"));
        public static readonly ColorSet PopularCorner = new ColorSet("shop.corner.popular", Rgba.FromHex("#E8392F"), Rgba.FromHex("#FF6B5A"), Rgba.FromHex("#B82018"), Rgba.FromHex("#8A140E"));
        public static readonly ColorSet RoyalCorner = new ColorSet("shop.corner.royal", Rgba.FromHex("#FFC93C"), Rgba.FromHex("#FFE58A"), Rgba.FromHex("#E0A21C"), Rgba.FromHex("#B07A0E"));
        /// <summary>The thin light lines either side of the coin packs' title.</summary>
        public static readonly Rgba SectionLine = Rgba.FromHex("#7FA8F2");
        /// <summary>The page's navy, the outline of the white titles over it.</summary>
        public static readonly Rgba Navy = Rgba.FromHex("#1E2F7A");

        public static ColorSet BandColors(ShopGroup group) => group == ShopGroup.Popular ? PopularBand : group == ShopGroup.Royal ? RoyalBand : PlainBand;
        public static ColorSet CornerColors(ShopGroup group) => group == ShopGroup.Royal ? RoyalCorner : PopularCorner;
        /// <summary>A band's name: white letters outlined in the band's own darkest colour.</summary>
        public static TextLook BandLetters(ShopGroup group) => new TextLook(Rgba.White, Cream, BandColors(group).Line, 0.075f, 0.03f, 0.12f);
        /// <summary>The ribbon's word: white on the red ribbon, brown on the gold one.</summary>
        public static TextLook CornerLetters(ShopGroup group) => group == ShopGroup.Royal ? BadgeLetters : new TextLook(Rgba.White, Cream, PopularCorner.Line, 0.06f, 0, 0);
        /// <summary>Brown letters in a white outline (Remove Ads' title, the coin packs' amounts).</summary>
        public static TextLook OutlinedInk => new TextLook(Ink, Ink, Rgba.White, 0.075f, 0f, 0.10f);
        /// <summary>White letters in the page's navy outline (the coin packs' title over the blue page).</summary>
        public static TextLook SectionLetters => new TextLook(Rgba.White, Cream, Navy, 0.085f, 0.03f, 0.15f);

        public static byte[] Surface(ShopVisualKind kind, int w, int h, ShopGroup group = ShopGroup.Bundles) => kind switch
        {
            ShopVisualKind.Button => UiRaster.ButtonFace(w, h, Green, 0.38f, true),
            ShopVisualKind.Ribbon => UiRaster.RaisedRow(w, h, Math.Min(w, h) * 0.42f, BandColors(group)),
            ShopVisualKind.Corner => ShopBodyRaster.Corner(w, h, CornerColors(group), CornerAngle),
            ShopVisualKind.Line => ShopBodyRaster.Bar(w, h, SectionLine),
            ShopVisualKind.Well => ShopBodyRaster.Framed(w, h, 0.48f, InsetBorder, Well, 0.08f, true, 0.18f),
            ShopVisualKind.RewardBox when group >= ShopGroup.Popular => ShopBodyRaster.Framed(w, h, 0.14f, WellBorder, WellFace, 0.02f, true, 0.06f),
            ShopVisualKind.RewardBox => ShopBodyRaster.Framed(w, h, 0.18f, InsetBorder, Card, 0.03f, true),
            ShopVisualKind.Card when group >= ShopGroup.Popular => NewCard(w, h, group),
            _ => ShopBodyRaster.Framed(w, h, group == ShopGroup.Boosters ? 0.20f : 0.16f, Border(group), Card, 0.038f),
        };

        /// <summary>A card of the mockup of 2026-12-18: a thin rim in the card's colour round its face, the corners rounded by a
        /// share of the card's width (the coin packs' by their height), so every card's corner looks alike.</summary>
        private static byte[] NewCard(int w, int h, ShopGroup group)
        {
            float min = Math.Min(w, h);
            float radius = group == ShopGroup.Coins ? 0.11f : Math.Min(0.4f, 0.045f * w / min);
            float stroke = group == ShopGroup.Coins ? 0.03f : Math.Min(0.08f, 0.012f * w / min);
            (ColorSet border, ColorSet face) = group switch
            {
                ShopGroup.Popular => (PopularBorder, PopularFace),
                ShopGroup.Royal => (RoyalBorder, RoyalFace),
                ShopGroup.Mint => (MintBorder, MintFace),
                _ => (PlainBorder, PlainFace),
            };
            return ShopBodyRaster.Framed(w, h, radius, border, face, stroke, true, 0.04f);
        }
    }
}
