using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The purchase confirmation (spec 005 FR-040), tap or scroll (FR-041) and the clearing cards' buttons (FR-038 as
    /// amended on 2026-10-06): the engine-free parts both builds use.
    /// </summary>
    public class PurchaseConfirmTests
    {
        private static readonly (float Width, float Height, Insets Insets)[] Phones =
        {
            (1080f, 1920f, new Insets(63, 0)),
            (1080f, 2340f, new Insets(110, 63)),
            (1080f, 2520f, new Insets(120, 66)),
            (1440f, 3200f, new Insets(140, 80)),
        };

        [Test]
        public void NothingIsBought_UntilThePlayerConfirms_AndACancelBuysNothing()
        {
            var confirmation = new PurchaseConfirmation();
            int bought = 0;
            Assert.That(confirmation.Confirm(), Is.False, "nothing asked");

            confirmation.Ask(PurchaseOffer.ForPetals("Fireflies", 5000), () => bought++);
            Assert.That(confirmation.Asking && bought == 0, Is.True, "asking spends nothing");
            confirmation.Cancel();
            Assert.That(confirmation.Asking || bought != 0, Is.False, "a cancel buys nothing");
            Assert.That(confirmation.Confirm(), Is.False, "a cancelled question cannot be confirmed later");

            confirmation.Ask(PurchaseOffer.ForPetals("Bubbles", 5000), () => bought += 10);
            confirmation.Ask(PurchaseOffer.ForPetals("Pushers", 5000), () => bought += 100);
            Assert.That(confirmation.Offer!.Name, Is.EqualTo("Pushers"), "a new question replaces the open one");
            Assert.That(confirmation.Confirm(), Is.True);
            Assert.That(bought, Is.EqualTo(100), "the confirm runs the purchase once");
            Assert.That(confirmation.Asking || confirmation.Confirm(), Is.False, "and only once");
        }

        [Test]
        public void TheQuestion_NamesTheItemAndThePrice_InPetalsOrRealMoney()
        {
            PurchaseOffer petals = PurchaseOffer.ForPetals("Fireflies", 5000);
            Assert.That(petals.RealMoney, Is.False);
            Assert.That(petals.PriceText, Is.EqualTo(NumberText.Group(5000)));
            Assert.That(petals.Affordable(4999), Is.False);
            Assert.That(petals.Affordable(5000), Is.True);

            PurchaseOffer money = PurchaseOffer.ForMoney("Remove Ads", "$2.99");
            Assert.That(money.RealMoney && money.Petals == 0, Is.True);
            Assert.That(money.PriceText, Is.EqualTo("$2.99"));
            Assert.That(money.Affordable(0), Is.True, "the store decides");
        }

        [Test]
        public void ABoosterPack_KeepsItsName_AndCarriesItsCount_ThroughAPriceChange()
        {
            // The owner's mockup of 2026-12-18: "Rewinds" under the picture, "×3" over its lower right.
            PurchaseOffer pack = PurchaseOffer.ForBooster("Shuffle", 150, "Shuffle").WithCount(3);
            Assert.That(pack.Name, Is.EqualTo("Shuffle"));
            Assert.That(pack.Count, Is.EqualTo(3));
            PurchaseOffer repriced = pack.WithPrice(180);
            Assert.That((repriced.Count, repriced.Petals, repriced.ProductKind, repriced.ProductTarget), Is.EqualTo((3, 180, "buy_booster", "shuffle")));
            Assert.That(PurchaseOffer.ForPetals("Fireflies", 5000).Count, Is.EqualTo(1), "one item by default");
            Assert.That(PurchaseOffer.ForPetals("Fireflies", 5000).WithCount(0).Count, Is.EqualTo(1), "never under one");
        }

        [Test]
        public void TheCard_LaysItsPartsInOrder_AsTheOwnersMockup_OnEveryPhone()
        {
            foreach ((float w, float h, Insets insets) in Phones)
            {
                PurchaseConfirmRegions r = ScreenLayout.PurchaseConfirm(w, h, insets);
                Box safe = ScreenLayout.SafeArea(w, h, insets);
                Box card = r.Card.Card, body = r.Card.Body;
                Assert.That(card.Within(safe), Is.True, "the card inside the safe area");
                Assert.That(card.Width, Is.EqualTo(ScreenLayout.Card(w, h, insets, r.Units, PurchaseConfirmRegions.WidthShare).Card.Width).Within(0.01f), "the card Unity builds");
                Assert.That(r.Sign.Within(safe) && r.Close.Within(safe), Is.True, "the sign and the close inside the safe area on " + h);
                Assert.That(r.Sign.Top, Is.LessThan(card.Top), "the sign over the card's top edge");
                Assert.That(r.Sign.Bottom, Is.GreaterThan(card.Top), "its ribbons over the card");
                Assert.That(r.Title.Within(r.Sign), Is.True, "the title on the sign");
                Assert.That(r.Close.CenterX, Is.LessThan(card.Right).And.GreaterThan(r.Sign.Right - r.Close.Width), "the close over the top-right corner");
                Assert.That(r.Close.CenterY, Is.LessThan(card.Top), "the close over the card's top edge");
                Assert.That(r.Picture.Width, Is.EqualTo(r.Picture.Height).Within(0.01f), "a square picture");
                Assert.That(r.Picture.Top, Is.GreaterThan(r.Sign.Bottom - (card.Width * 0.1f)), "under the sign's plank");
                Assert.That(r.Glow.CenterX, Is.EqualTo(r.Picture.CenterX).Within(0.01f), "the glow behind the picture");
                Assert.That(r.Glow.Width, Is.GreaterThan(r.Picture.Width * 2f), "and round it");
                Assert.That(r.Count.Within(r.Glow) && r.Count.CenterX > r.Picture.CenterX && r.Count.CenterY > r.Picture.CenterY, Is.True, "×N at the picture's lower right");
                var parts = new List<(string, Box)> { ("picture", r.Picture), ("name", r.Name), ("note", r.Note), ("confirm", r.Confirm) };
                for (int i = 1; i < parts.Count; i++)
                {
                    (string name, Box box) = parts[i];
                    Assert.That(box.Within(body), Is.True, name + " inside the body on " + h);
                    Assert.That(box.Top, Is.GreaterThanOrEqualTo(parts[i - 1].Item2.Bottom - 0.01f), name + " below " + parts[i - 1].Item1);
                }

                Assert.That(r.Link.Height, Is.EqualTo(0f), "no text action under the button");
                float u = DesignTokens.ScaleFor(w, h);
                Assert.That(r.Confirm.Bottom + (PurchaseConfirmRegions.ButtonFoot * u), Is.EqualTo(body.Bottom).Within(0.5f), "the button ends the card");
            }
        }

        [Test]
        public void TheButton_IsNarrowerAndTaller_WithBiggerLetters_AndComesUpUnderTheNameWithoutACaption()
        {
            // The owner, 2026-12-18: "the button shorter, but taller and the text bigger; the button itself can come up in the
            // popup, then the popup may be smaller".
            foreach ((float w, float h, Insets insets) in Phones)
            {
                float u = DesignTokens.ScaleFor(w, h);
                PurchaseConfirmRegions plain = ScreenLayout.PurchaseConfirm(w, h, insets);
                PurchaseConfirmRegions noted = ScreenLayout.PurchaseConfirm(w, h, insets, note: true);
                Box body = plain.Card.Body;
                Box shop = ProfileGameDesign.PurchaseFace(new Box(body.Left, 0f, body.Right, 190f * u));
                Assert.That(plain.Confirm.Width, Is.LessThan(shop.Width * 0.9f), "narrower than the face it had on " + h);
                Assert.That(plain.Confirm.Height, Is.GreaterThan(shop.Height * 1.1f), "and taller");
                Assert.That(plain.Confirm.CenterX, Is.EqualTo(plain.Card.Card.CenterX).Within(0.5f), "in the card's middle");
                Assert.That(PurchaseConfirmRegions.ButtonType.Size, Is.GreaterThan(ProfileGameDesign.PurchaseType(DesignTokens.Type.Button).Size * 1.3f), "bigger letters");
                Assert.That(plain.Note.Height, Is.EqualTo(0f), "no caption, no row");
                Assert.That(plain.Confirm.Top - plain.Name.Bottom, Is.EqualTo(PurchaseConfirmRegions.ButtonGap * u).Within(0.5f), "the button right under the name");
                Assert.That(plain.Card.Card.Height, Is.LessThan(noted.Card.Card.Height), "so the card is lower");
                Assert.That(noted.Note.Height, Is.GreaterThan(0f));
                Assert.That(noted.Note.Top, Is.GreaterThanOrEqualTo(noted.Name.Bottom - 0.01f), "a caption under the name");
                Assert.That(noted.Confirm.Top, Is.GreaterThanOrEqualTo(noted.Note.Bottom - 0.01f), "and over the button");
                Assert.That(noted.Card.Card.Within(ScreenLayout.SafeArea(w, h, insets)), Is.True, "inside the safe area on " + h);
            }
        }

        [Test]
        public void APendingRequest_AddsItsTextActionUnderTheButton()
        {
            foreach ((float w, float h, Insets insets) in Phones)
            {
                PurchaseConfirmRegions plain = ScreenLayout.PurchaseConfirm(w, h, insets);
                PurchaseConfirmRegions r = ScreenLayout.PurchaseConfirm(w, h, insets, link: true);
                Assert.That(r.Link.Top, Is.GreaterThanOrEqualTo(r.Confirm.Bottom));
                Assert.That(r.Link.Height, Is.GreaterThan(0f));
                Assert.That(r.Link.Within(r.Card.Body), Is.True, "inside the body on " + h);
                Assert.That(r.Card.Card.Height, Is.GreaterThan(plain.Card.Card.Height), "the card grows for it");
            }
        }

        [Test]
        public void AClearingStylesPreview_TakesTheCardsWidth_AndTheCardGrowsForIt_OnEveryPhone()
        {
            // The owner, 2026-12-18: the box with the animation was small next to the confirmation popup.
            foreach ((float w, float h, Insets insets) in Phones)
            {
                PurchaseConfirmRegions square = ScreenLayout.PurchaseConfirm(w, h, insets);
                PurchaseConfirmRegions r = ScreenLayout.PurchaseConfirm(w, h, insets, ShopCatalogDesign.ClearingAreaAspect);
                Box body = r.Card.Body;
                Box safe = ScreenLayout.SafeArea(w, h, insets);
                Assert.That(r.Card.Card.Within(safe) && r.Sign.Within(safe) && r.Close.Within(safe), Is.True, "the card, its sign and close inside the safe area on " + h);
                Assert.That(r.Picture.Width, Is.EqualTo(body.Width * PurchaseConfirmRegions.WideShare).Within(0.5f), "the picture across the card");
                Assert.That(r.Picture.Height / r.Picture.Width, Is.EqualTo(ShopCatalogDesign.ClearingAreaAspect).Within(0.001f));
                Box box = ShopCatalogDesign.ClearingBoxIn(r.Picture);
                Box squareBox = ShopCatalogDesign.ClearingBoxIn(square.Picture);
                Assert.That(box.Width, Is.GreaterThan(squareBox.Width * 1.5f), "the preview's box much bigger than in the square picture");
                Assert.That(box.Width, Is.GreaterThan(body.Width * 0.8f), "the box about as wide as the card's content");
                Assert.That(r.Units, Is.GreaterThan(square.Units), "the card grows for it");
                var parts = new List<(string, Box)> { ("picture", r.Picture), ("name", r.Name), ("note", r.Note), ("confirm", r.Confirm) };
                for (int i = 1; i < parts.Count; i++)
                {
                    Assert.That(parts[i].Item2.Within(body), Is.True, parts[i].Item1 + " inside the body on " + h);
                    Assert.That(parts[i].Item2.Top, Is.GreaterThanOrEqualTo(parts[i - 1].Item2.Bottom - 0.01f), parts[i].Item1 + " below " + parts[i - 1].Item1);
                }
            }
        }

        [Test]
        public void ATap_FiresOnlyWithinTheSlop_OnAPageThatScrolls()
        {
            var g = new TouchGesture(20f, 80f);
            g.Press(100f, 100f, scrolls: true);
            g.Move(110f, 112f);
            Assert.That(g.Dragging, Is.False, "within the slop");
            GestureEnd tap = g.Lift(112f, 110f);
            Assert.That(tap.Kind, Is.EqualTo(GestureKind.Tap));
            Assert.That((tap.X, tap.Y), Is.EqualTo((112f, 110f)), "where the finger lifted");

            g.Press(100f, 100f, scrolls: true);
            g.Move(100f, 125f);
            Assert.That(g.Dragging, Is.True, "past the slop the touch drags");
            g.Move(100f, 102f);
            Assert.That(g.Dragging, Is.True, "for good, even back near its start");
            GestureEnd back = g.Lift(100f, 102f);
            Assert.That(back.Kind == GestureKind.Drag && back.Page == 0, Is.True, "a drag never taps; a short one turns nothing");

            g.Press(100f, 300f, scrolls: true);
            GestureEnd up = g.Lift(104f, 200f);
            Assert.That(up.Kind == GestureKind.Drag && up.Page == 1, Is.True, "a swipe up brings the next page");
            g.Press(100f, 100f, scrolls: true);
            Assert.That(g.Lift(190f, 105f).Page, Is.EqualTo(-1), "a swipe to the right brings the previous one");

            g.Press(100f, 100f, scrolls: false);
            g.Move(300f, 300f);
            Assert.That(g.Dragging, Is.False, "off a page that scrolls nothing drags");
            Assert.That(g.Lift(300f, 300f).Kind, Is.EqualTo(GestureKind.Tap), "it taps where it lifts, as before");

            g.Press(100f, 100f, scrolls: true);
            g.Cancel();
            Assert.That(g.Lift(100f, 100f).Kind, Is.EqualTo(GestureKind.None), "a cancelled touch taps nothing");
        }

        [Test]
        public void ThePageStep_FollowsTheDragsMainDirection()
        {
            Assert.That(TouchGesture.PageStep(0f, -100f, 80f), Is.EqualTo(1), "up: next");
            Assert.That(TouchGesture.PageStep(0f, 100f, 80f), Is.EqualTo(-1), "down: previous");
            Assert.That(TouchGesture.PageStep(-100f, 30f, 80f), Is.EqualTo(1), "left: next");
            Assert.That(TouchGesture.PageStep(100f, -30f, 80f), Is.EqualTo(-1), "right: previous");
            Assert.That(TouchGesture.PageStep(60f, -60f, 80f), Is.EqualTo(0), "shorter than the swipe along either way");
        }

        [Test]
        public void TheSlop_IsTenDp_InEachHostsPixels()
        {
            Assert.That(DesignTokens.Touch.SlopDp, Is.InRange(8f, 10f), "the owner's 8–10 dp");
            Assert.That(TouchGesture.SlopPixels(420f, 1080f), Is.EqualTo(26.25f).Within(0.01f), "a 420 dpi phone");
            Assert.That(TouchGesture.SlopPixels(160f, 1080f), Is.EqualTo(10f).Within(0.01f), "one pixel a dp");
            Assert.That(TouchGesture.SlopPixels(0f, 1080f), Is.EqualTo(30f).Within(0.01f), "unknown density: a 360 dp wide phone");
            Assert.That(TouchGesture.SwipePixels(420f, 1080f), Is.GreaterThan(TouchGesture.SlopPixels(420f, 1080f)));
            TouchGesture g = TouchGesture.For(420f, 1080f);
            Assert.That(g.Slop, Is.EqualTo(26.25f).Within(0.01f));
        }

        [Test]
        public void TheClearingButton_HangsUnderItsCard_AndThePriceFitsIt()
        {
            var slot = new Box(100f, 500f, 390f, 920f);
            Box body = ClearingCard.Body(slot);
            Box button = ClearingCard.Button(slot);
            Assert.That(button.Within(slot), Is.True, "inside the card's touch box (the card is the button)");
            Assert.That(button.Top, Is.LessThan(body.Bottom), "over the body's bottom edge");
            Assert.That(button.Bottom, Is.EqualTo(slot.Bottom).Within(0.5f));

            Assert.That(button.Height, Is.EqualTo(body.Height * 0.3f).Within(0.01f), "1.5 times the cost pill's height (the owner, 2026-10-06)");

            (Box lotus, Box price, float scale) = ClearingCard.PriceParts(button, 100f);
            Assert.That(scale, Is.LessThanOrEqualTo(1f));
            Assert.That(lotus.Right, Is.LessThanOrEqualTo(price.Left + 0.01f), "the lotus, then the price, no Buy word");
            float pad = button.Height * ClearingCard.PadShare;
            Assert.That(lotus.Left, Is.GreaterThanOrEqualTo(button.Left + pad - 0.5f));
            Assert.That(price.Right, Is.LessThanOrEqualTo(button.Right - pad + 0.5f));
            Assert.That((lotus.Left + price.Right) / 2f, Is.EqualTo(button.CenterX).Within(0.5f), "centered");

            (Box _, Box _, float wide) = ClearingCard.PriceParts(button, 800f);
            Assert.That(wide, Is.LessThan(1f), "too long: everything shrinks together");
        }
    }
}
