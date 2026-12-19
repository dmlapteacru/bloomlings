using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>The purchase confirmation (spec 005 FR-040, contracts/look.md §6.14).</summary>
    public static partial class Kit
    {
        /// <summary>Compact purchase artwork and lettering, retaining the original comfortable touch area.</summary>
        public static void PurchaseButton(IPainter p, Box box, string label, Action? action, TypeStyle? style = null, string? iconId = null)
        {
            PrimaryButton(p, ProfileGameDesign.PurchaseFace(box), label, action,
                ProfileGameDesign.PurchaseType(style ?? T.Button), iconId);
            if (action != null) p.Hit(box, action);
        }

        /// <summary>
        /// The purchase confirmation card (<c>ui.card.purchase</c>; Unity's <c>UiKit.PurchaseCard</c>) after the owner's mockup
        /// of 2026-12-18 ("like this; only without the coins' plaque n → y; our purchase button and the cross instead of
        /// Cancel"), laid by <see cref="ScreenLayout.PurchaseConfirm"/>: the popups' orange card with a glow of rays inside
        /// (<see cref="UiRaster.PurchaseGlow"/>), the owner's sign over its top edge with "Confirm purchase" arched on its plank,
        /// the item's <paramref name="picture"/> on the glow with "×N" at its lower right (<see cref="PurchaseOffer.Count"/>),
        /// its name, the caption <paramref name="note"/> only when it says something (a state, the store next; never the
        /// balance; the button comes up under the name without it), our purchase button, narrower and taller than the Shop's
        /// (Buy with the coin and the price; <paramref name="actionKey"/> alone without the price) and the red round close over the top-right corner, which cancels (<paramref name="onClose"/>).
        /// <paramref name="onLink"/> adds <paramref name="linkKey"/> as plain text under the button (a pending request's
        /// Cancel request). <paramref name="pop"/> is the card's pop scale (<see cref="Pop"/>); <paramref name="pictureAspect"/>
        /// under 1 asks for a wide picture (a clearing style's live preview across the card).
        /// </summary>
        public static void PurchaseCard(IPainter p, PurchaseOffer offer, Action<IPainter, Box>? picture, string note, Action? onBuy, Action onClose, float pop = 1f, string actionKey = "purchase.buy", bool showPrice = true, float pictureAspect = 1f, Action? onLink = null, string linkKey = "purchase.cancel_pending")
        {
            p.Mark("ui.card.purchase");
            PurchaseConfirmRegions r = ScreenLayout.PurchaseConfirm(p.Width, p.Height, p.Insets, pictureAspect, onLink != null, note.Length > 0);
            Box card = r.Card.Card;
            Scrim(p);
            p.PushTransform(0f, 0f, pop, card.CenterX, card.CenterY);
            p.Hit(card, () => { });
            if (PopupBack(p, card))
            {
                PurchaseGlow(p, r, PopupDesign.OrangePanel(card, PopupDesign.OrangeFrame(card)));
                PopupRim(p, card);
            }
            else
            {
                PurchaseGlow(p, r, card);
            }

            if (picture != null)
            {
                p.PushClipRound(r.Picture, r.Picture.Width * .08f);
                picture(p, r.Picture);
                p.PopClip();
            }

            if (offer.Count > 1)
            {
                TextLook count = PurchaseConfirmRegions.CountLetters;
                TypeStyle countType = PurchaseConfirmRegions.CountType;
                p.Text(PlaytestText.F("purchase.count", offer.Count), r.Count.CenterX, r.Count.CenterY, countType, count.FillTop, r.Count.Width,
                    r.Count.Height * 0.86f / p.U(countType.Size), count);
            }

            TypeStyle nameType = PurchaseConfirmRegions.NameType;
            p.Text(offer.Name, r.Name.CenterX, r.Name.CenterY, nameType, C.InkBrown, r.Name.Width, look: PurchaseConfirmRegions.NameLetters);
            if (note.Length > 0)
            {
                List<string> notes = EndCards.Lines(p, note, T.Caption, r.Note.Width, 2);
                float step = r.Note.Height / 2f;
                float noteY = r.Note.CenterY - ((notes.Count - 1) * step / 2f);
                foreach (string line in notes)
                {
                    p.Text(line, r.Note.CenterX, noteY, T.Caption, C.InkBrownSoft, r.Note.Width);
                    noteY += step;
                }
            }

            // Our purchase button at its face, narrower and taller than the Shop's, with bigger letters (the owner, 2026-12-18).
            PrimaryButton(p, r.Confirm, PlaytestText.T(actionKey) + (showPrice ? "  " + offer.PriceText : ""), onBuy,
                PurchaseConfirmRegions.ButtonType, showPrice && !offer.RealMoney ? "currency.petal" : null);
            if (onLink != null)
            {
                TextAction(p, r.Link.Inset(p.U(40f), 0f), PlaytestText.T(linkKey), onLink);
            }

            PurchaseSign(p, r);
            RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", onClose);
            p.PopTransform();
        }

        /// <summary>The glow of rays behind the picture (<c>ui.card.purchase.glow</c>), kept inside the card's <paramref name="panel"/>.</summary>
        private static void PurchaseGlow(IPainter p, PurchaseConfirmRegions r, Box panel)
        {
            p.Mark("ui.card.purchase.glow");
            p.PushClip(panel);
            p.Picture("ui.card.purchase.glow", r.Glow, (w, h) => UiRaster.PurchaseGlow(Math.Min(w, h), C.GardenGlow, C.RayLight));
            p.PopClip();
        }

        /// <summary>
        /// The title on the owner's sign over the card's top edge (<c>ui.card.purchase.sign</c>), arched along its plank in the
        /// popups' title letters as the offers' (<see cref="OfferCards"/>); without the picture on the game's wooden sign.
        /// </summary>
        private static void PurchaseSign(IPainter p, PurchaseConfirmRegions r)
        {
            p.Mark("ui.card.purchase.sign");
            string title = PlaytestText.T("purchase.title");
            if (OwnerPicture(p, PainterBase.DecorPrefix + PurchaseConfirmRegions.SignPicture, r.Sign))
            {
                OfferCards.ArchedText(p, title, r.Title, r.Sign.Width * PurchaseConfirmRegions.TitleArch, NavigationSkin.TitleLetters);
                return;
            }

            WoodSign(p, r.Title.Inset(-r.Title.Width * 0.08f, 0f), title, PopupDesign.Title, SignDecor.Ivy);
        }
    }
}
