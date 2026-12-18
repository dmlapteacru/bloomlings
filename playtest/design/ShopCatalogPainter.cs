using System;
using Bloomlings.Client.Meta.Clearing;
using Bloomlings.Client.UI.Design;

namespace Bloomlings.Playtest.Design
{
    public static class ShopCatalogPainter
    {
        /// <summary>
        /// A clearing style's card on the Animations tab in the Shop's look (the owner's word of 2026-12-18; the kit's
        /// <see cref="ShopCatalogDesign.ClearingParts"/>): the coin packs' cream plaque, the live preview in the raised cream box
        /// with its shadow all round (no stone wall, no arch), the name in the coin packs' letters, and the action: the green
        /// pill with the coin and the price, faded with the padlock over the box before Level 40; "Choose" on the blue pill;
        /// "Chosen" on the cream pill with the green check, the card in the green ring. The free style wears the red ribbon
        /// round its top-left corner. The whole card is the button (the chosen one takes no tap).
        /// </summary>
        public static void ClearingCard(IPainter p, Box card, Box viewport, float column, ClearStyle style, string name, ClearingAction state, int price, bool free, Action? tap)
        {
            p.Mark("ui.card.clearing"); p.Mark("font.shop");
            ShopCatalogDesign.ClearingCardParts parts = ShopCatalogDesign.ClearingParts(card, column);
            bool chosen = state == ClearingAction.Chosen;
            p.Picture("shop.clearing.card", card, ShopCatalogDesign.ClearingSurface);
            if (chosen)
            {
                // The chosen card's green ring over the plaque's edge, a little outside it (the profile's badge worn).
                Box ring = card.Inset(-column * 0.006f);
                float radius = card.Width * ShopCatalogDesign.ClearingRadius + column * 0.006f, thickness = column * 0.0117f;
                p.Picture("shop.clearing.ring", ring, (w, h) => ShopBodyRaster.Ring(w, h, radius * w / ring.Width, thickness * w / ring.Width, ShopBodyDesign.ProfileWorn));
            }

            ClearingBox(p, parts.Box, style);

            if (parts.Name.Bottom > viewport.Top && parts.Name.Top < viewport.Bottom)
            {
                TypeStyle type = ShopBodyDesign.CoinAmount;
                TextLook look = ShopBodyDesign.CoinLetters;
                float size = Math.Min(p.U(type.Size), parts.Name.Height * 0.79f);
                p.Text(name, parts.Name.CenterX, parts.Name.CenterY, type, look.FillTop, parts.Name.Width, size / p.U(type.Size), look);
            }

            float depth = tap == null ? 0f : GardenLook.PressDepth(p.Pressed(card), p.Released(card));
            if (parts.Action.Bottom > viewport.Top && parts.Action.Top < viewport.Bottom)
            {
                var squash = GardenLook.Squash(depth);
                p.PushSquash(squash.ScaleX, squash.ScaleY, parts.Action.CenterX, parts.Action.CenterY);
                ClearingButton(p, parts.Action, state, price);
                p.PopTransform();
            }

            if (state == ClearingAction.Locked) Kit.LockBadge(p, parts.Lock.CenterX, parts.Lock.CenterY, parts.Lock.Width * 0.8f);
            if (free && parts.Corner.Bottom > viewport.Top && parts.Corner.Top < viewport.Bottom)
            {
                p.Mark("ui.shop.corner");
                p.Picture("shop.surface/" + ShopVisualKind.Corner + "/" + ShopGroup.Popular, parts.Corner, (w, h) => ShopBodyDesign.Surface(ShopVisualKind.Corner, w, h, ShopGroup.Popular));
                TypeStyle type = ShopBodyDesign.CornerType;
                TextLook look = ShopBodyDesign.CornerLetters(ShopGroup.Popular);
                if (parts.CornerText.Top >= viewport.Top && parts.CornerText.Bottom <= viewport.Bottom)
                {
                    p.PushRotate(parts.CornerAngle, parts.CornerText.CenterX, parts.CornerText.CenterY);
                    float size = Math.Min(p.U(type.Size), parts.CornerText.Height * 0.79f);
                    p.Text(PlaytestText.T("common.free").ToUpperInvariant(), parts.CornerText.CenterX, parts.CornerText.CenterY, type, look.FillTop, parts.CornerText.Width, size / p.U(type.Size), look);
                    p.PopTransform();
                }
            }

            if (tap != null)
            {
                Box hit = new Box(Math.Max(card.Left, viewport.Left), Math.Max(card.Top, viewport.Top), Math.Min(card.Right, viewport.Right), Math.Min(card.Bottom, viewport.Bottom));
                if (hit.Width >= p.U(DesignTokens.Size.TouchMin) * .95f && hit.Height >= p.U(DesignTokens.Size.TouchMin) * .95f) p.Hit(hit, tap);
            }
        }

        /// <summary>A clearing style's live preview in the raised cream box <paramref name="box"/> (its shadow all round, no stone
        /// wall and no arch; the owner's word of 2026-12-18): the card's, and the purchase confirmation's
        /// (<see cref="ShopCatalogDesign.ClearingBoxIn"/>).</summary>
        public static void ClearingBox(IPainter p, Box box, ClearStyle style)
        {
            p.Picture("shop.clearing.box", ShopBodyDesign.WellPicture(box), ShopCatalogDesign.ClearingBoxSurface);
            float inner = box.Width * 0.012f;
            p.PushClipRound(box.Inset(inner), box.Width * ShopCatalogDesign.ClearingBoxRadius - inner);
            Kit.ClearingPreview(p, box.Inset(box.Width * ShopCatalogDesign.ClearingBoardPad), style, boxed: true);
            p.PopClip();
        }

        /// <summary>A clearing card's button: the price on the owner's green pill, "Choose" on the blue one, "Chosen" on the cream
        /// one with the green check.</summary>
        private static void ClearingButton(IPainter p, Box b, ClearingAction state, int price)
        {
            p.Mark("ui.button.clearing");
            if (state == ClearingAction.Buy || state == ClearingAction.Locked)
            {
                if (state == ClearingAction.Locked) p.PushAlpha(.62f);
                Kit.Skin(p, SkinSlices.PillGreen, b);
                TypeStyle type = ShopBodyDesign.BuySmallType;
                TextLook look = ShopBodyDesign.BuyLetters(type);
                float size = b.Height * 0.52f;
                string value = NumberText.Group(price);
                var parts = ShopCatalogDesign.PriceParts(b, p.MeasureText(value, type, size / p.U(type.Size)));
                Kit.Petal(p, parts.Petal);
                p.Text(value, parts.Label.CenterX, parts.Label.CenterY, type, look.FillTop, parts.Label.Width, size / p.U(type.Size), look);
                if (state == ClearingAction.Locked) p.PopAlpha();
                return;
            }

            bool chosen = state == ClearingAction.Chosen;
            Kit.Skin(p, chosen ? SkinSlices.PillCream : SkinSlices.PillBlue, b);
            TypeStyle style = ShopBodyDesign.BuySmallType;
            float height = b.Height * 0.5f;
            string text = PlaytestText.T(chosen ? "clearing.chosen" : "clearing.choose");
            if (!chosen)
            {
                TextLook look = ShopCatalogDesign.ChooseLetters;
                p.Text(text, b.CenterX, b.CenterY - b.Height * 0.03f, style, look.FillTop, b.Width * 0.8f, height / p.U(style.Size), look);
                return;
            }

            TextLook green = TextLook.Plain(ShopCatalogDesign.ChosenRim.Line);
            float scale = height / p.U(style.Size);
            float check = b.Height * 0.42f, gap = b.Height * 0.1f;
            float width = Math.Min(p.MeasureText(text, style, scale), b.Width * 0.8f - check - gap);
            float left = b.CenterX - (check + gap + width) / 2f;
            p.Shape("ui.check", Box.FromCenter(left + check / 2f, b.CenterY - b.Height * 0.03f, check, check), ShopCatalogDesign.ChosenRim.Face);
            p.Text(text, left + check + gap + width / 2f, b.CenterY - b.Height * 0.03f, style, green.FillTop, width + 1f, scale, green);
        }

        public static void Card(IPainter p,Box box,Box viewport,bool cosmetics,bool wide,string name,ClearingAction state,int price,bool selected,bool free,Action? tap,Action<Box> picture,string? status=null)
        {
            p.Mark("ui.shop.card"); p.Mark("ui.shop.illustrations"); p.Mark("font.shop");
            ShopCatalogParts parts=ShopCatalogDesign.Parts(box,cosmetics,wide);
            string frame=cosmetics ? ShopCatalogDesign.CosmeticsFrame : selected ? ShopCatalogDesign.SelectedFrame : ShopCatalogDesign.AnimationFrame;
            var borders=ShopCatalogDesign.Borders(frame);
            Kit.SlicedSprite(p,frame,box,borders.X,borders.Y,borders.TargetY);
            p.PushClipRound(parts.Picture,box.Width*.025f); picture(parts.Picture); p.PopClip();
            float font=Math.Min(p.U(ShopCatalogDesign.Name.Size),parts.Name.Height*.77f);
            TextLook look=ShopCatalogDesign.NameLook(cosmetics);
            if(parts.Name.Bottom>viewport.Top&&parts.Name.Top<viewport.Bottom)p.Text(name,parts.Name.CenterX,parts.Name.CenterY,ShopCatalogDesign.Name,look.FillTop,parts.Name.Width,font/p.U(ShopCatalogDesign.Name.Size),look);
            if(parts.Action.Bottom>viewport.Top&&parts.Action.Top<viewport.Bottom)ActionButton(p,parts.Action,state,price,status);
            if(cosmetics&&selected) Check(p,parts.Check);
            if(state==ClearingAction.Locked)
            {
                Kit.LockBadge(p,parts.Check.CenterX,parts.Check.CenterY,parts.Check.Width*.8f);
            }
            if(free&&parts.FreeBadge.Bottom>viewport.Top&&parts.FreeBadge.Top<viewport.Bottom)
            {
                p.PushRotate(-32,parts.FreeBadge.CenterX,parts.FreeBadge.CenterY);
                p.Picture("shop.catalog.free",parts.FreeBadge,(w,h)=>ShopCatalogDesign.ActionSurface(w,h,false));
                TextLook badge=ShopBodyDesign.DarkLetters;
                p.Text(PlaytestText.T("common.free").ToUpperInvariant(),parts.FreeBadge.CenterX,parts.FreeBadge.CenterY,ShopCatalogDesign.BadgeType,badge.FillTop,parts.FreeBadge.Width*.86f,parts.FreeBadge.Height*.62f/p.U(ShopCatalogDesign.BadgeType.Size),badge);
                p.PopTransform();
            }
            if(tap!=null)
            {
                Box hit=new Box(Math.Max(box.Left,viewport.Left),Math.Max(box.Top,viewport.Top),Math.Min(box.Right,viewport.Right),Math.Min(box.Bottom,viewport.Bottom));
                if(hit.Width>=p.U(DesignTokens.Size.TouchMin)*.95f&&hit.Height>=p.U(DesignTokens.Size.TouchMin)*.95f)p.Hit(hit,tap);
            }
        }
        private static void ActionButton(IPainter p,Box b,ClearingAction state,int price,string? status)
        {
            bool money=state==ClearingAction.Buy||state==ClearingAction.Locked;
            if(state==ClearingAction.Locked)p.PushAlpha(.62f);
            if(money)Kit.Skin(p,SkinSlices.PillGreen,b);
            else p.Picture("shop.catalog.action/"+(state==ClearingAction.Chosen&&status==null),b,(w,h)=>ShopCatalogDesign.ActionSurface(w,h,state==ClearingAction.Chosen&&status==null));
            float size=b.Height*.54f;
            if(money)
            {
                string value=NumberText.Group(price);
                var parts=ShopCatalogDesign.PriceParts(b,p.MeasureText(value,ShopCatalogDesign.ActionType,size/p.U(ShopCatalogDesign.ActionType.Size)));
                Kit.Petal(p,parts.Petal);
                p.Text(value,parts.Label.CenterX,parts.Label.CenterY,ShopCatalogDesign.ActionType,ShopBodyDesign.MoneyLetters.FillTop,parts.Label.Width,size/p.U(ShopCatalogDesign.ActionType.Size),ShopBodyDesign.MoneyLetters);
            }
            else
            {
                string value=status??PlaytestText.T(state==ClearingAction.Chosen ? "clearing.chosen" : "clearing.choose");
                Box label=b.Inset(b.Height*.24f);
                if(state==ClearingAction.Chosen&&status==null)
                {
                    Box check=Box.FromCenter(b.Left+b.Height*.62f,b.CenterY,b.Height*.43f,b.Height*.43f);
                    p.Shape("ui.check",check,ShopCatalogDesign.ChosenRim.Face);
                    label=new Box(check.Right+b.Height*.1f,b.Top,b.Right-b.Height*.25f,b.Bottom);
                }
                TextLook look=TextLook.Plain(state==ClearingAction.Chosen&&status==null ? ShopCatalogDesign.ChosenRim.Line : ShopBodyDesign.Ink);
                p.Text(value,label.CenterX,label.CenterY,ShopCatalogDesign.ActionType,look.FillTop,label.Width,size/p.U(ShopCatalogDesign.ActionType.Size),look);
            }
            if(state==ClearingAction.Locked)p.PopAlpha();
        }
        private static void Check(IPainter p,Box b)
        {
            p.FillCircle(b.CenterX,b.CenterY,b.Width*.5f,Rgba.White);
            p.FillCircle(b.CenterX,b.CenterY,b.Width*.455f,ShopCatalogDesign.ChosenRim.Face);
            p.Shape("ui.check",b.Inset(b.Width*.24f),Rgba.White);
        }
    }
}
