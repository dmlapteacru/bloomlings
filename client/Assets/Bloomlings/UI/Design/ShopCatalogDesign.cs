using System;

namespace Bloomlings.Client.UI.Design
{
    public sealed record ShopCatalogParts(Box Frame, Box Picture, Box Name, Box Action, Box Check, Box FreeBadge, bool Wide);

    /// <summary>Approved Cosmetics and Animations compositions; shared by Unity and the device painter.</summary>
    public static class ShopCatalogDesign
    {
        public const string CosmeticsFrame = "shop/catalog-cosmetics";
        public const string AnimationFrame = "shop/catalog-animation";
        public const string SelectedFrame = "shop/catalog-selected";
        public static readonly TypeStyle Name = new TypeStyle("type.shop.catalog_name", 44, true, false, 0, 18);
        public static readonly TypeStyle ActionType = new TypeStyle("type.shop.catalog_action", 48, true, false, 0, 18);
        public static readonly TypeStyle BadgeType = new TypeStyle("type.shop.catalog_badge", 32, true, false, 0, 16);
        public static TextLook NameLook(bool cosmetics) => cosmetics ? ShopBodyDesign.Letters : TextLook.Plain(ShopBodyDesign.Ink);
        public static readonly ColorSet ChosenRim = new ColorSet("shop.chosen", Rgba.FromHex("#67BC39"), Rgba.FromHex("#D0F98A"), Rgba.FromHex("#348121"), Rgba.FromHex("#2C6A22"));
        public static Box FamilyTabs(ReferenceStoreRegions r) => new Box(r.Tabs.Left, r.Tabs.Bottom+r.W*.045f, r.Tabs.Right, r.Tabs.Bottom+r.W*.130f);
        public static Box Viewport(ReferenceStoreRegions r, bool cosmetics)
        {
            Box area=ShopBodyDesign.Bounds(r);
            return new Box(area.Left,cosmetics ? FamilyTabs(r).Bottom+r.W*.028f : r.Tabs.Bottom+r.W*.028f,area.Right,area.Bottom);
        }
        /// <summary>Cosmetics scroll below the fixed family row, including when more equipment is added.</summary>
        public static Box ScrollViewport(ReferenceStoreRegions r, bool cosmetics)
        {
            Box area=Viewport(r,cosmetics),viewport=ShopBodyDesign.ScrollViewport(r,area);
            return cosmetics ? new Box(viewport.Left,area.Top,viewport.Right,viewport.Bottom) : viewport;
        }
        public static Box CosmeticCard(Box area, int index)
        {
            float gap=area.Width*.028f, width=(area.Width-gap)*.5f, height=width*1.10f;
            float x=area.Left+(index%2)*(width+gap), y=area.Top+(index/2)*(height+gap);
            return new Box(x,y,x+width,y+height);
        }
        public static float CosmeticsHeight(Box area,int count) => Math.Max(area.Height, CosmeticCard(area,Math.Max(0,count-1)).Bottom-area.Top+area.Width*.035f);
        /// <summary>The Animations tab's wide card: the last, the Confetti Parade's (Munchers, the six bought styles before it, then the Parade).</summary>
        public const int AnimationWide = 7;

        /// <summary>
        /// The Animations tab's card <paramref name="index"/> (Munchers first, then <see cref="ClearStyles.Bought"/>): two a row, the
        /// seventh (Head Bonk, the owner's of 2026-11-04) alone in the middle of its row, the Parade wide under them.
        /// </summary>
        public static Box AnimationCard(Box area,int index)
        {
            float gap=area.Width*.028f, width=(area.Width-gap)*.5f;
            float wide=width*.65f;
            float height=width*1.06f;
            int rows=(AnimationWide+1)/2;
            if(index==AnimationWide) return new Box(area.Left,area.Top+rows*(height+gap),area.Right,area.Top+rows*(height+gap)+wide);
            bool alone=AnimationWide%2==1 && index==AnimationWide-1;
            float x=alone ? area.CenterX-width/2 : area.Left+(index%2)*(width+gap), y=area.Top+(index/2)*(height+gap);
            return new Box(x,y,x+width,y+height);
        }
        public static Box Caption(Box area) { Box last=AnimationCard(area,AnimationWide); return new Box(area.Left,last.Bottom+area.Width*.018f,area.Right,last.Bottom+area.Width*.075f); }
        public static float AnimationsHeight(Box area) => Math.Max(area.Height,Caption(area).Bottom-area.Top+area.Width*.025f);

        // The Animations tab in the Shop's look (the owner's word of 2026-12-18: "the Animations tab must be redone too, as the
        // Shop; and remove that wall from there: let it simply be in a box, like the packs in the Shop"). The full playtest draws
        // these; Unity keeps AnimationCard and Parts above until it is ported.

        /// <summary>The cards two to a row, every one alike (the Parade too), the gap between them and between their rows, in
        /// shares of the column's width.</summary>
        public const int ClearingColumns = 2;
        public const float ClearingGap = 0.026f, ClearingRowGap = 0.03f;
        /// <summary>Inside a card, in shares of the card's width: the box's room from the card's edges, the board's room inside the
        /// box, the name's height and the gaps round it, the room under the button.</summary>
        public const float ClearingBoxInset = 0.055f, ClearingBoardPad = 0.04f, ClearingNameGap = 0.022f, ClearingName = 0.15f, ClearingFoot = 0.055f;
        /// <summary>The button's height in shares of the column's width: the coin packs' (<see cref="ShopBodyDesign.CoinBuy"/>).</summary>
        public const float ClearingBuy = ShopBodyDesign.CoinBuy;
        /// <summary>The card's corner and rim in shares of its width (the coin packs' in absolute terms), the box's corner in shares
        /// of its own width (the bundles' booster wells').</summary>
        public const float ClearingRadius = 0.094f, ClearingRim = 0.023f, ClearingBoxRadius = 0.118f;

        /// <summary>A clearing style's card on the Animations tab: the card, the raised box (<see cref="ShopBodyRaster.RaisedWell"/>,
        /// its shadow all round), the board inside it (the preview's tiles, no stone wall and no arch), the name, the button, the
        /// padlock's place before Level 40, and the free style's ribbon round the top-left corner (its box, its word's box and
        /// angle).</summary>
        public sealed record ClearingCardParts(Box Card, Box Box, Box Board, Box Name, Box Action, Box Lock, Box Corner, Box CornerText, float CornerAngle);

        private static float ClearingWidth(Box area) => (area.Width * (1f - ShopBodyDesign.CoinInset * 2f) - area.Width * ClearingGap * (ClearingColumns - 1)) / ClearingColumns;
        private static float ClearingBoxHeight(float width)
        {
            return width * (1f - ClearingBoxInset * 2f) * ClearingBoxAspect;
        }
        /// <summary>The box's height over its width: the board's rows over its columns, and its room all round.</summary>
        private static float ClearingBoxAspect => (1f - ClearingBoardPad * 2f) * ClearPreview.Rows / ClearPreview.Columns + ClearingBoardPad * 2f;
        private static float ClearingHeight(Box area)
        {
            float width = ClearingWidth(area);
            return width * (ClearingBoxInset + ClearingNameGap * 2f + ClearingName + ClearingFoot) + ClearingBoxHeight(width) + area.Width * ClearingBuy;
        }

        /// <summary>The card <paramref name="index"/> (Munchers first, then <see cref="ClearStyles.Bought"/>), two to a row from the
        /// top of <paramref name="area"/>.</summary>
        public static Box ClearingCard(Box area, int index)
        {
            float w = area.Width, width = ClearingWidth(area), height = ClearingHeight(area);
            float left = area.Left + w * ShopBodyDesign.CoinInset + (index % ClearingColumns) * (width + w * ClearingGap);
            float top = area.Top + w * 0.013f + (index / ClearingColumns) * (height + w * ClearingRowGap);
            return new Box(left, top, left + width, top + height);
        }

        /// <summary>The line under the cards ("the chosen style plays on every level").</summary>
        public static Box ClearingCaption(Box area, int count)
        {
            Box last = ClearingCard(area, Math.Max(0, count - 1));
            return new Box(area.Left, last.Bottom + area.Width * 0.02f, area.Right, last.Bottom + area.Width * 0.08f);
        }

        /// <summary>The tab's whole height to the caption's foot.</summary>
        public static float ClearingContentHeight(Box area, int count) => Math.Max(area.Height, ClearingCaption(area, count).Bottom - area.Top + area.Width * 0.025f);

        /// <summary>The parts of the card <paramref name="card"/> on a column <paramref name="column"/> wide.</summary>
        public static ClearingCardParts ClearingParts(Box card, float column)
        {
            float w = card.Width, inset = w * ClearingBoxInset;
            Box box = new Box(card.Left + inset, card.Top + inset, card.Right - inset, card.Top + inset + ClearingBoxHeight(w));
            float pad = box.Width * ClearingBoardPad;
            Box board = box.Inset(pad);
            Box name = new Box(card.Left + w * 0.05f, box.Bottom + w * ClearingNameGap, card.Right - w * 0.05f, box.Bottom + w * (ClearingNameGap + ClearingName));
            float buy = column * ClearingBuy, foot = card.Bottom - w * ClearingFoot;
            Box action = new Box(card.Left + w * 0.06f, foot - buy, card.Right - w * 0.06f, foot);
            float side = w * 0.15f;
            Box padlock = Box.FromCenter(box.Right - side * 0.42f, box.Top + side * 0.42f, side, side);
            // The free style's ribbon: the bundles' red one, scaled to the card.
            float s = w * 1.5f;
            Box corner = new Box(card.Left, card.Top - s * ShopBodyDesign.CornerOver, card.Left + s * ShopBodyDesign.CornerWidth, card.Top - s * ShopBodyDesign.CornerOver + s * ShopBodyDesign.CornerHeight);
            (float mx, float my) = ShopBodyDesign.CornerAt(0.5f);
            (float ax, float ay) = ShopBodyDesign.CornerAt(0.45f);
            (float bx, float by) = ShopBodyDesign.CornerAt(0.55f);
            float angle = (float)(Math.Atan2((by - ay) * corner.Height, (bx - ax) * corner.Width) * 180.0 / Math.PI);
            Box word = Box.FromCenter(corner.Left + corner.Width * mx, corner.Top + corner.Height * my, s * 0.20f, s * ShopBodyDesign.CornerThickness * 0.84f);
            return new ClearingCardParts(card, box, board, name, action, padlock, corner, word, angle);
        }

        /// <summary>The preview's box as large as it fits in <paramref name="area"/> with its shadow (the purchase confirmation's well),
        /// in the card box's proportions.</summary>
        public static Box ClearingBoxIn(Box area)
        {
            float reach = 1f + ShopBodyDesign.WellShadow * 2f, aspect = ClearingBoxAspect;
            float width = Math.Min(area.Width / reach, area.Height / ClearingShadowHeight);
            return Box.FromCenter(area.CenterX, area.CenterY, width, width * aspect);
        }

        /// <summary>
        /// The height over the width of an area the preview's box exactly fills with its shadow round it (<see cref="ClearingBoxIn"/>):
        /// the purchase confirmation asks for a picture of this shape, so the box takes the card's width.
        /// </summary>
        public static float ClearingAreaAspect => ClearingShadowHeight / (1f + ShopBodyDesign.WellShadow * 2f);

        private static float ClearingShadowHeight => ClearingBoxAspect + ShopBodyDesign.WellShadow * (ShopBodyDesign.WellShadowTop + ShopBodyDesign.WellShadowBottom);

        /// <summary>A card's cream plaque (the coin packs' colours).</summary>
        public static byte[] ClearingSurface(int w, int h) => ShopBodyRaster.Plaque(w, h, w * ClearingRadius, w * ClearingRim, ShopBodyDesign.CoinCard);

        /// <summary>The raised cream box the preview stands in, drawn over <see cref="ShopBodyDesign.WellPicture"/> of the box.</summary>
        public static byte[] ClearingBoxSurface(int w, int h) => ShopBodyRaster.RaisedWell(w, h, ClearingBoxRadius, ShopBodyDesign.CreamWell);

        /// <summary>"Choose" on the blue pill: white letters in a dark blue outline.</summary>
        public static TextLook ChooseLetters => new TextLook(Rgba.White, Rgba.FromHex("#EEF2FF"), Rgba.FromHex("#0B2E8A"), 0.085f, 0.06f, 0.1f);
        public static ShopCatalogParts Parts(Box b,bool cosmetics,bool wide=false)
        {
            Box picture=cosmetics ? In(b,.075f,.025f,.925f,.585f) : wide ? In(b,.035f,.065f,.57f,.925f) : In(b,.055f,.035f,.945f,.59f);
            Box name=wide ? In(b,.58f,.16f,.965f,.40f) : In(b,.06f,.59f,.94f,.71f);
            Box action=wide ? In(b,.58f,.46f,.97f,.92f) : In(b,.07f,.72f,.93f,.97f);
            float side=Math.Min(b.Width,b.Height)*.17f;
            Box check=Box.FromCenter(picture.Right-side*.38f,picture.Bottom-side*.52f,side,side);
            Box free=In(b,.025f,.075f,.34f,.19f);
            return new ShopCatalogParts(b,picture,name,ProfileGameDesign.PurchaseFace(action),check,free,wide);
        }
        public static (Box Petal,Box Label) PriceParts(Box b,float measured)
        {
            float icon=Math.Min(b.Height*.74f,b.Width*.26f), gap=b.Height*.06f, width=Math.Min(measured,Math.Max(1,b.Width-icon-gap-b.Height*.24f));
            float left=b.CenterX-(icon+gap+width)*.5f;
            return (Box.FromCenter(left+icon*.5f,b.CenterY,icon,icon),Box.FromCenter(left+icon+gap+width*.5f,b.CenterY,width,b.Height*.88f));
        }
        public static byte[] ActionSurface(int w,int h,bool chosen) => ShopBodyRaster.Framed(w,h,.48f,chosen ? ChosenRim : ShopBodyDesign.InsetBorder,GardenLook.Cream,.038f,true,.12f,.006f,.65f);
        public static (float X,float Y,float TargetY) Borders(string name) => name==CosmeticsFrame ? (.30f,.43f,.33f) : name==SelectedFrame ? (.20f,.21f,.18f) : (.16f,.18f,.18f);
        public static (int Left,int Top,int Width,int Height) FrameCrop(string name,int w,int h)
        {
            Box b=name==CosmeticsFrame ? new Box(41,36,723,674) : name==SelectedFrame ? new Box(1430,18,2143,690) : new Box(753,37,1419,673);
            return ((int)(b.Left*w/2172),(int)(b.Top*h/724),(int)(b.Width*w/2172),(int)(b.Height*h/724));
        }
        public static string? Accessory(string id) => (id switch
        {
            "frame.bramble" => "shop/accessory-bramble",
            "badge.watering_can" => "shop/accessory-watering",
            _ => null
        });
        public static (int Left,int Top,int Width,int Height) AccessoryCrop(string name,int w,int h)
        {
            Box b=name=="shop/accessory-bucket" ? new Box(35,159,656,573) : name=="shop/accessory-bell" ? new Box(686,57,1214,584) : name=="shop/accessory-bramble" ? new Box(50,639,639,1170) : new Box(692,672,1186,1162);
            return ((int)(b.Left*w/1254),(int)(b.Top*h/1254),(int)(b.Width*w/1254),(int)(b.Height*h/1254));
        }
        private static Box In(Box b,float l,float t,float r,float bottom) => new Box(b.Left+b.Width*l,b.Top+b.Height*t,b.Left+b.Width*r,b.Top+b.Height*bottom);
    }
}
