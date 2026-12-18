using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// What a purchase confirmation names (spec 005 FR-040): the item and its price, in Petals or in real money (the
    /// store's localized price text). Engine-free.
    /// </summary>
    public sealed class PurchaseOffer
    {
        private PurchaseOffer(string name, int petals, string? moneyPrice, string? kind = null, string? target = null, int count = 1)
        {
            Name = name;
            Petals = petals;
            MoneyPrice = moneyPrice; ProductKind = kind; ProductTarget = target;
            Count = Math.Max(1, count);
        }

        /// <summary>The item's player-facing name ("Fireflies", "Shuffle", "Bucket Hat").</summary>
        public string Name { get; }

        /// <summary>
        /// How many of the item the purchase gives (a booster pack's 3), shown as "×N" over the picture's lower right when over
        /// 1 (the owner's mockup of 2026-12-18); the name stays the item's own.
        /// </summary>
        public int Count { get; }
        public string? ProductKind { get; }
        public string? ProductTarget { get; }

        /// <summary>The price in Petals (0 for a real-money purchase).</summary>
        public int Petals { get; }

        /// <summary>The store's localized price ("$2.99") of a real-money purchase, or null for Petals.</summary>
        public string? MoneyPrice { get; }

        /// <summary>Whether real money pays: the platform's own purchase sheet follows the confirmation.</summary>
        public bool RealMoney => MoneyPrice != null;

        /// <summary>The price as the card shows it: the grouped Petals ("5 000") or the store's text.</summary>
        public string PriceText => MoneyPrice ?? NumberText.Group(Petals);

        /// <summary>A purchase for <paramref name="price"/> Petals.</summary>
        public static PurchaseOffer ForPetals(string name, int price) => new PurchaseOffer(name, Math.Max(0, price), null);

        public PurchaseOffer WithPrice(int price) => new PurchaseOffer(Name, Math.Max(0, price), MoneyPrice, ProductKind, ProductTarget, Count);

        /// <summary>The same purchase giving <paramref name="count"/> of the item (<see cref="Count"/>).</summary>
        public PurchaseOffer WithCount(int count) => new PurchaseOffer(Name, Petals, MoneyPrice, ProductKind, ProductTarget, count);
        public static PurchaseOffer ForItem(string name, int price, string id) => new PurchaseOffer(name, Math.Max(0, price), null, "buy_cosmetic", id);
        public static PurchaseOffer ForBooster(string name, int price, string kind, bool buyAndUse = false) =>
            new PurchaseOffer(name, Math.Max(0, price), null, buyAndUse ? "consume_booster" : "buy_booster", char.ToLowerInvariant(kind[0]) + kind.Substring(1));

        /// <summary>A real-money purchase at the store's localized <paramref name="price"/>.</summary>
        public static PurchaseOffer ForMoney(string name, string price) => new PurchaseOffer(name, 0, price);

        /// <summary>Whether a balance of <paramref name="petals"/> pays for it (always for real money: the store decides).</summary>
        public bool Affordable(long petals) => RealMoney || petals >= Petals;
    }

    /// <summary>
    /// The purchase confirmation's state (spec 005 FR-040, the owner's request of 2026-10-06: "Every purchase needs a
    /// confirmation popup"), both builds: a purchase asks (<see cref="Ask"/>) and nothing is spent until the player
    /// confirms; the confirm runs the purchase once, a cancel drops it and buys nothing. A new question replaces one still
    /// open. Engine-free.
    /// </summary>
    public sealed class PurchaseConfirmation
    {
        private Action? _buy;

        /// <summary>The purchase waiting for the player's answer, or null.</summary>
        public PurchaseOffer? Offer { get; private set; }

        /// <summary>Whether a purchase waits for the player's answer.</summary>
        public bool Asking => Offer != null;

        /// <summary>Asks to confirm <paramref name="offer"/>; <paramref name="buy"/> runs only on <see cref="Confirm"/>.</summary>
        public void Ask(PurchaseOffer offer, Action buy)
        {
            Offer = offer;
            _buy = buy;
        }

        /// <summary>The player confirms: the question closes, then the purchase runs once; false when nothing was asked.</summary>
        public bool Confirm()
        {
            Action? buy = _buy;
            if (Offer == null || buy == null)
            {
                return false;
            }

            Cancel();
            buy();
            return true;
        }

        /// <summary>The player cancels (the cream button, the system back): the question closes and nothing is bought.</summary>
        public void Cancel()
        {
            Offer = null;
            _buy = null;
        }
    }

    /// <summary>
    /// The purchase confirmation's places, after the owner's mockup of 2026-12-18 ("like this; only without the coins' plaque
    /// n → y; our purchase button and the cross instead of Cancel"): the popups' orange card a little wider than a card
    /// (<see cref="WidthShare"/>), the owner's wooden sign with leaves, flowers and pink ribbons over its top edge
    /// (<see cref="SignPicture"/>) with the title arched on its plank, the red round close over the card's top-right corner,
    /// a soft glow of rays (<see cref="Glow"/>) behind the item's picture, "×N" over the picture's lower right
    /// (<see cref="PurchaseOffer.Count"/>), the item's name under it, a caption only when the purchase has something to say
    /// (<see cref="Note"/>: checking, offline, not enough Coins, the store next; never the balance; no row without one), and the
    /// purchase button (<see cref="Confirm"/>: its face, narrower and taller than the Shop's, with bigger letters).
    /// No Cancel: the close and the system back cancel. <see cref="Link"/> is a plain text action under the button, only
    /// for a pending request that can be cancelled (empty otherwise). <see cref="Card"/> is the card the popup's frame takes
    /// (<see cref="ScreenLayout.Card"/> with <see cref="Units"/> and <see cref="WidthShare"/>); the parts are measured on
    /// the mockup in shares of the card's width, the rows in reference units.
    /// </summary>
    public sealed record PurchaseConfirmRegions(CardRegions Card, Box Sign, Box Title, Box Close, Box Glow, Box Picture, Box Count, Box Name, Box Note, Box Confirm, Box Link, float Units)
    {
        /// <summary>The card's width in a share of the safe width (the mockup's 0.92).</summary>
        public const float WidthShare = 0.92f;

        /// <summary>The owner's sign of 2026-12-18 (<c>Decor/confirm-sign.png</c>, 1200 × 400).</summary>
        public const string SignPicture = "confirm-sign";

        /// <summary>
        /// The sign's aspect, its width in a share of the card's, where the card's top edge crosses it (a share of its height,
        /// so its plank's foot lies just over the edge and the ribbons hang over the card), the title's box on its plank and
        /// how far the title's arch drops at its ends (a share of the sign's width).
        /// </summary>
        public const float SignAspect = 1200f / 400f, SignShare = 0.9f, SignEdge = 0.58f;
        public const float TitleLeft = 0.2f, TitleRight = 0.8f, TitleTop = 0.19f, TitleBottom = 0.57f, TitleArch = 0.022f;

        /// <summary>The close's centre over the card's top-right corner, in a share of the card's width out of each edge.</summary>
        public const float CloseOut = 0.05f;

        /// <summary>The picture's top under the card's top and its side, in shares of the card's width.</summary>
        public const float PictureTop = 0.115f, PictureShare = 0.38f;

        /// <summary>The share of the body's width a wide picture takes (a clearing style's live preview; the owner, 2026-12-18).</summary>
        public const float WideShare = 0.94f;

        /// <summary>The glow's side and how far its middle stands over the picture's, in shares of the card's width.</summary>
        public const float GlowShare = 0.86f, GlowRise = 0.04f;

        /// <summary>
        /// The rows in reference units: the gap over the name, the name, the caption (two lines, only when there is one), the
        /// gap over the button, the button's face, the gap under it, the link.
        /// </summary>
        public const float NameGap = 8f, NameUnits = 108f, NoteUnits = 80f, ButtonGap = 20f, ButtonUnits = 172f, ButtonFoot = 8f, LinkUnits = 96f;

        /// <summary>
        /// The button's width in a share of the card's (the owner's word of 2026-12-18: "the button shorter, but taller and the
        /// text bigger"; it was 0.8 of the body as wide as the Shop's).
        /// </summary>
        public const float ButtonShare = 0.58f;

        /// <summary>The button's letters: the buttons' letters, bigger (the owner, 2026-12-18).</summary>
        public static TypeStyle ButtonType => DesignTokens.Type.Button with { Size = 74, Min = 44 };

        /// <summary>The name's letters: the popups' button letters, bigger, in the ink brown.</summary>
        public static TypeStyle NameType => PopupDesign.Label with { Size = 84 };

        /// <summary>The "×N" letters: the offers' count letters, big.</summary>
        public static TypeStyle CountType => OfferLook.CountType with { Size = 96 };

        /// <summary>The name in the ink brown, plain.</summary>
        public static TextLook NameLetters => TextLook.Plain(DesignTokens.Colors.InkBrown);

        /// <summary>"×N" as the mockup's: the ink brown in a thick white outline.</summary>
        public static TextLook CountLetters => new TextLook(DesignTokens.Colors.InkBrown, DesignTokens.Colors.InkBrown, Rgba.White, 0.11f, 0f, 0.22f);
    }

    public static partial class ScreenLayout
    {
        /// <summary>
        /// The purchase confirmation's layout (<see cref="PurchaseConfirmRegions"/>). <paramref name="pictureAspect"/> is the
        /// picture's height over its width: 1 (the default) keeps the square picture; a wide one under 1 takes
        /// <see cref="PurchaseConfirmRegions.WideShare"/> of the body's width and the card grows by its height.
        /// <paramref name="link"/> adds the text action's row under the button; <paramref name="note"/> the caption's two lines
        /// over it (without one the button comes up under the name and the card is lower).
        /// </summary>
        public static PurchaseConfirmRegions PurchaseConfirm(float width, float height, Insets insets, float pictureAspect = 1f, bool link = false, bool note = false)
        {
            float u = DesignTokens.ScaleFor(width, height);
            const float share = PurchaseConfirmRegions.WidthShare;

            // The card's width and body do not depend on its height: one card to measure them, then the card itself.
            CardRegions measure = Card(width, height, insets, 100f, share);
            float cw = measure.Card.Width;
            float bodyTop = measure.Body.Top - measure.Card.Top;
            float pictureWidth = cw * PurchaseConfirmRegions.PictureShare, pictureHeight = pictureWidth;
            if (pictureAspect > 0f && pictureAspect < 1f)
            {
                pictureWidth = measure.Body.Width * PurchaseConfirmRegions.WideShare;
                pictureHeight = pictureWidth * pictureAspect;
            }

            // Every row from the card's top.
            float pictureTop = cw * PurchaseConfirmRegions.PictureTop;
            float nameTop = pictureTop + pictureHeight + (PurchaseConfirmRegions.NameGap * u);
            float noteTop = nameTop + (PurchaseConfirmRegions.NameUnits * u);
            float noteHeight = note ? PurchaseConfirmRegions.NoteUnits * u : 0f;
            float buttonTop = noteTop + noteHeight + (PurchaseConfirmRegions.ButtonGap * u);
            float buttonBottom = buttonTop + (PurchaseConfirmRegions.ButtonUnits * u);
            float linkTop = buttonBottom + (PurchaseConfirmRegions.ButtonFoot * u);
            float end = linkTop + (link ? PurchaseConfirmRegions.LinkUnits * u : 0f);
            float units = Math.Max(0f, (end - bodyTop) / u);

            CardRegions card = Card(width, height, insets, units, share);
            Box c = card.Card, body = card.Body;
            float top = c.Top;
            float signWidth = cw * PurchaseConfirmRegions.SignShare, signHeight = signWidth / PurchaseConfirmRegions.SignAspect;
            Box sign = new Box(c.CenterX - (signWidth / 2f), top - (signHeight * PurchaseConfirmRegions.SignEdge), c.CenterX + (signWidth / 2f), top + (signHeight * (1f - PurchaseConfirmRegions.SignEdge)));
            Box title = new Box(sign.Left + (signWidth * PurchaseConfirmRegions.TitleLeft), sign.Top + (signHeight * PurchaseConfirmRegions.TitleTop), sign.Left + (signWidth * PurchaseConfirmRegions.TitleRight), sign.Top + (signHeight * PurchaseConfirmRegions.TitleBottom));
            float closeSize = DesignTokens.Size.IconButton * u, closeOut = cw * PurchaseConfirmRegions.CloseOut;
            Box close = Box.FromCenter(c.Right - closeOut, top - closeOut, closeSize, closeSize);
            Box picture = Box.FromCenter(c.CenterX, top + pictureTop + (pictureHeight / 2f), pictureWidth, pictureHeight);
            float glowSide = cw * PurchaseConfirmRegions.GlowShare;
            Box glow = Box.FromCenter(c.CenterX, picture.CenterY - (cw * PurchaseConfirmRegions.GlowRise), glowSide, glowSide);
            float k = Math.Min(pictureWidth, pictureHeight);
            Box count = Box.FromCenter(picture.Right - (k * 0.22f), picture.Bottom - (k * 0.19f), k * 0.62f, k * 0.32f);
            Box name = new Box(body.Left, top + nameTop, body.Right, top + noteTop);
            Box noteBox = new Box(body.Left, top + noteTop, body.Right, top + noteTop + noteHeight);
            float buttonWidth = Math.Min(body.Width, cw * PurchaseConfirmRegions.ButtonShare);
            Box confirm = new Box(c.CenterX - (buttonWidth / 2f), top + buttonTop, c.CenterX + (buttonWidth / 2f), top + buttonBottom);
            Box linkBox = link ? new Box(body.Left, top + linkTop, body.Right, top + end) : new Box(c.CenterX, top + linkTop, c.CenterX, top + linkTop);
            return new PurchaseConfirmRegions(card, sign, title, close, glow, picture, count, name, noteBox, confirm, linkBox, units);
        }
    }
}
