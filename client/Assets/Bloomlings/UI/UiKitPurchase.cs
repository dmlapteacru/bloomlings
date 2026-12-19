using System;
using Bloomlings.Client.Art;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using Bloomlings.Client.UI.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Client.UI
{
    /// <summary>The purchase confirmation (spec 005 FR-040, contracts/look.md §6.14), the playtest's <c>Kit.PurchaseCard</c>.</summary>
    public static partial class UiKit
    {
        public static Button PurchaseButton(string name, Transform parent, string label, Action onClick, TypeStyle? style = null)
        {
            Button button = PrimaryButton(name, parent, label, onClick, ProfileGameDesign.PurchaseType(style ?? T.Button));
            Image touch = UiFactory.CreateImage("PurchaseTouch", button.transform, null, Color.clear, raycast: true);
            BoxLayout.On((RectTransform)button.transform).Add(touch.rectTransform, b =>
                Box.FromCenter(b.CenterX, b.CenterY, b.Width / ProfileGameDesign.PurchaseScale, b.Height / ProfileGameDesign.PurchaseScale));
            return button;
        }

        /// <summary>
        /// The purchase confirmation card (<c>ui.card.purchase</c>) under <paramref name="parent"/>, hidden, after the owner's
        /// mockup of 2026-12-18 (the playtest's <c>Kit.PurchaseCard</c>): the popups' orange card laid by
        /// <see cref="ScreenLayout.PurchaseConfirm"/> with a glow of rays, the owner's sign over its top edge with the title,
        /// the red round close (it cancels; no Cancel), the item's picture with "×N", its name, a caption only when there is
        /// something to say (never the balance; the button comes up under the name without it, so the card is lower) and our
        /// purchase button, narrower and taller than the Shop's. <see cref="PurchaseCardView.Show"/> fills it with the item and
        /// opens it over its siblings; the card is built on the first one and again when the caption comes or goes.
        /// </summary>
        public static PurchaseCardView PurchaseCard(Transform parent)
        {
            RectTransform host = UiFactory.Stretch(UiFactory.CreateRect("PurchaseConfirmHost", parent));
            return host.gameObject.AddComponent<PurchaseCardView>();
        }

        /// <summary>The purchase confirmation's card (hidden), with the caption's row when <paramref name="note"/>.</summary>
        internal static CardView PurchaseConfirmCard(Transform parent, bool note, out PurchaseConfirmRegions r)
        {
            (float w, float h, Insets insets) = ScreenFrame();
            r = ScreenLayout.PurchaseConfirm(w, h, insets, note: note);
            CardView card = Card("PurchaseConfirm", parent, string.Empty, r.Units, null, widthShare: PurchaseConfirmRegions.WidthShare);
            card.Root.SetActive(false);
            return card;
        }
    }

    /// <summary>The item's picture on a glow, its count and name, a caption, Buy with the price and the close; the purchase runs once after confirmation.</summary>
    public sealed class PurchaseCardView : MonoBehaviour
    {
        private readonly PurchaseConfirmation _confirmation = new PurchaseConfirmation();
        private GameObject? _root;
        private bool _withNote;
        private RectTransform _picture = null!;
        private TextMeshProUGUI _count = null!;
        private TextMeshProUGUI _name = null!;
        private TextMeshProUGUI _note = null!;
        private TextMeshProUGUI _buyLabel = null!;
        private Image _buyPetal = null!;
        private Action? _cancelled;

        /// <summary>Whether the card is open (a purchase waits for the player's answer).</summary>
        public bool IsOpen => _root != null && _root.activeSelf;

        /// <summary>The purchase waiting for the answer, or null.</summary>
        public PurchaseOffer? Offer => _confirmation.Offer;

        /// <summary>Builds the card, again only when the caption's row comes or goes (the old card goes).</summary>
        private void Build(bool note)
        {
            if (_root != null && _withNote == note)
            {
                return;
            }

            if (_root != null)
            {
                Destroy(_root);
            }

            CardView card = UiKit.PurchaseConfirmCard(transform, note, out PurchaseConfirmRegions r);
            _withNote = note;
            _root = card.Root;
            Box body = r.Card.Body, cardBox = r.Card.Card;
            Transform at = card.Body;
            float u = DesignTokens.ScaleFor(UiKit.ScreenBox().Width, UiKit.ScreenBox().Height);

            // The glow of rays kept on the cream panel, under the orange frame where the card has one (its "Frame" child).
            Box panel = PopupDesign.OrangePanel(cardBox, PopupDesign.OrangeFrame(cardBox));
            RectTransform glowClip = UiFactory.CreateRect("GlowClip", card.CardRect);
            glowClip.gameObject.AddComponent<RectMask2D>();
            UiKit.PlaceBox(glowClip, panel, cardBox);
            Transform? frame = card.CardRect.Find("Frame");
            glowClip.SetSiblingIndex(frame != null ? frame.GetSiblingIndex() : 0);
            int side = Mathf.Max(1, Mathf.RoundToInt(r.Glow.Width));
            Sprite glowSprite = ProceduralSprites.Picture("ui.card.purchase.glow", side, side, (gw, gh) => UiRaster.PurchaseGlow(Math.Min(gw, gh), C.GardenGlow, C.RayLight));
            Image glow = UiFactory.CreateImage("Glow", glowClip, glowSprite, Color.white);
            glow.raycastTarget = false;
            UiKit.PlaceBox(glow.rectTransform, r.Glow, panel);

            _picture = UiFactory.CreateRect("Picture", at);
            UiKit.PlaceBox(_picture, r.Picture, body);
            TypeStyle countType = PurchaseConfirmRegions.CountType with { Size = r.Count.Height * 0.86f / u };
            _count = UiKit.Label("Count", at, string.Empty, countType, UiTheme.Of(C.InkBrown), look: PurchaseConfirmRegions.CountLetters);
            UiKit.PlaceBox(_count.rectTransform, r.Count, body);
            _name = UiKit.Label("Item", at, string.Empty, PurchaseConfirmRegions.NameType, UiTheme.Of(C.InkBrown), look: PurchaseConfirmRegions.NameLetters);
            UiKit.PlaceBox(_name.rectTransform, r.Name, body);
            _note = UiKit.Label("Note", at, string.Empty, T.Caption, UiTheme.Of(C.InkBrownSoft));
            _note.textWrappingMode = TextWrappingModes.Normal;
            UiKit.PlaceBox(_note.rectTransform, r.Note, body);

            // Our purchase button at its face, narrower and taller than the Shop's, with bigger letters (the owner, 2026-12-18).
            Button buy = UiKit.PrimaryButton("Buy", at, Loc.T("purchase.buy"), Buy, PurchaseConfirmRegions.ButtonType);
            UiKit.PlaceBox((RectTransform)buy.transform, r.Confirm, body);
            _buyLabel = buy.GetComponentInChildren<TextMeshProUGUI>();
            GardenButton buyView = buy.GetComponent<GardenButton>();
            _buyPetal = UiKit.PetalIcon("PricePetal", buyView.Content);
            BoxLayout.On(buyView.Content).Watch(_buyLabel).Then(b =>
            {
                Box f = PrimaryActionDesign.Content(b, false);
                TypeStyle type = PrimaryActionDesign.Type(PurchaseConfirmRegions.ButtonType);
                if (_buyPetal.gameObject.activeSelf) UiKit.PriceButtonContent(_buyPetal.rectTransform, _buyLabel, type, f);
                else KitText.Place(_buyLabel, type, f.CenterX, f.CenterY, UiKit.Units(type.Size), f.Width - (f.Height * .3f));
            });

            // The owner's sign over the card's top edge with the title on its plank; without it the game's wooden sign.
            Sprite? signPicture = OwnerArt.Decor(PurchaseConfirmRegions.SignPicture);
            if (signPicture != null)
            {
                Image sign = UiFactory.CreateImage("Sign", card.CardRect, signPicture, Color.white);
                sign.raycastTarget = false;
                sign.preserveAspect = true;
                UiKit.PlaceBox(sign.rectTransform, r.Sign, cardBox);
                TextMeshProUGUI title = UiKit.Label("Title", sign.transform, Loc.T("purchase.title"), NavigationSkin.Title, UiTheme.Of(NavigationSkin.TitleLetters.FillTop), look: NavigationSkin.TitleLetters);
                UiKit.PlaceBox(title.rectTransform, r.Title, r.Sign);
            }
            else
            {
                Box board = r.Title.Inset(-r.Title.Width * 0.08f, 0f);
                WoodSignView wood = UiKit.WoodSign("Sign", card.CardRect, Loc.T("purchase.title"), PopupDesign.Title, SignDecor.Ivy);
                UiKit.PlaceBox((RectTransform)wood.transform, board, cardBox);
            }

            // The red round close over the top-right corner cancels (the owner, 2026-12-18: "the cross instead of Cancel").
            Button close = UiKit.RoundIconButton("Close", card.CardRect, "ui.close", Cancel);
            UiKit.PlaceBox((RectTransform)close.transform, r.Close, cardBox);
            CardStackMember? member = card.Root.GetComponent<CardStackMember>();
            if (member != null)
            {
                member.Close = close.gameObject;
            }
        }

        /// <summary>
        /// Asks to confirm <paramref name="offer"/> and opens the card over its siblings: <paramref name="picture"/> puts the
        /// item's picture into the preview (a booster's icon, the hero in the outfit, the style's live preview, the avatar);
        /// <paramref name="buy"/> runs only on Buy, <paramref name="cancelled"/> when Cancel closes it. <paramref name="note"/>
        /// is the caption above the purchase action (by default the store's sheet follows, for real money).
        /// </summary>
        public void Show(PurchaseOffer offer, Action<RectTransform>? picture, Action buy, Action? cancelled = null, string? note = null)
        {
            string caption = note ?? (offer.RealMoney ? Loc.T("purchase.store_next") : string.Empty);
            Build(caption.Length > 0);
            _confirmation.Ask(offer, buy);
            _cancelled = cancelled;
            for (int i = _picture.childCount - 1; i >= 0; i--)
            {
                Destroy(_picture.GetChild(i).gameObject);
            }

            picture?.Invoke(_picture);
            _count.text = offer.Count > 1 ? Loc.F("purchase.count", offer.Count) : string.Empty;
            _name.text = offer.Name;
            _buyLabel.text = Loc.T("purchase.buy") + "  " + offer.PriceText;
            _buyPetal.gameObject.SetActive(!offer.RealMoney);
            _note.text = caption;
            transform.SetAsLastSibling();
            _root!.SetActive(true);
            _root.transform.SetAsLastSibling();
        }

        /// <summary>
        /// Asks to confirm a Petals purchase (no balance on the card: the owner's mockup of 2026-12-18, "without the coins'
        /// plaque n → y"); short Petals say so through <paramref name="refused"/> without asking.
        /// </summary>
        public void ShowPetals(PurchaseOffer offer, long balance, Action<RectTransform>? picture, Action buy, Action refused, Action? cancelled = null)
        {
            if (!offer.Affordable(balance))
            {
                GameFeedback.Current?.Play(SoundCue.Refused);
                refused();
                return;
            }

            Show(offer, picture, buy, cancelled, string.Empty);
        }

        /// <summary>Closes the card without buying (the close, the system back): nothing is bought.</summary>
        public void Cancel()
        {
            if (!IsOpen && !_confirmation.Asking)
            {
                return;
            }

            _root?.SetActive(false);
            _confirmation.Cancel();
            Action? cancelled = _cancelled;
            _cancelled = null;
            cancelled?.Invoke();
        }

        /// <summary>Buy: the card closes, then the purchase runs once.</summary>
        private void Buy()
        {
            _root?.SetActive(false);
            _cancelled = null;
            _confirmation.Confirm();
        }
    }
}
