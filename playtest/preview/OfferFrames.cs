using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The offer (liveops plan §4.6; the owner's mockups of 2026-12-12; frames 360–362): Home with the offer bubble and its
    /// time left, then the two popups opened from it: "Bloom Pack" (one purchase, the seal) on the calendar's April window
    /// with 08:24:16 left, and "Bloom Deals" (two columns) on the February one, whose price tap says purchases are coming soon.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> Offers(ContentSet content)
        {
            DesignApp App(string data, DateTime local)
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
                app.LocalClock = () => local;
                CloseAll(app);
                return app;
            }

            ReferenceHomeRegions Regions(SkiaPainter p) => ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));

            yield return new Fixture(360, "offer-home", "Offer: Home's offer bubble with its time left (the owner's mockups of 2026-12-12)", (p, data) =>
            {
                DesignApp app = App(data, new DateTime(2027, 2, 20, 15, 35, 44));
                RunTo(app, p, 1.5f);
                Expect(app.OfferNow.Variant == "bloom_deals", "the February window shows Bloom Deals");
                Expect(Shows(p, PlaytestText.T("offer.bloom_deals")) && Shows(p, "2d 08h"), "Home shows the offer bubble with its time left");
                Tap(p, HomeScreen.BubbleBox(Regions(p), app, "offer"));
                Run(app, p, 0.1f);
                Expect(app.IsOpen(Overlay.Offer) && app.OfferShown?.Id == "bloom_deals", "the bubble opens its offer's popup");
                Expect(app.Back() && app.Overlays.Count == 0, "the system back closes it");
                RunTo(app, p, 1.5f);
            });

            yield return new Fixture(361, "offer-single", "Offer: Bloom Pack, one purchase with its seal", (p, data) =>
            {
                DesignApp app = App(data, new DateTime(2027, 4, 12, 15, 35, 44));
                RunTo(app, p, 0.5f);
                Tap(p, HomeScreen.BubbleBox(Regions(p), app, "offer"));
                Run(app, p, 0.6f);
                Expect(app.OfferShown?.Id == "bloom_pack", "the April window shows Bloom Pack");
                Expect(Shows(p, PlaytestText.F("offer.ends_in", "08:24:16")), "the popup shows the time left to the window's end");
                Expect(Shows(p, "$4.99") && Shows(p, "$9.99") && Shows(p, PlaytestText.F("offer.percent", 50)), "the price, the crossed-out price and the 50% seal");
                Expect(Shows(p, "2,500") || Shows(p, NumberText.Group(2500)), "the Petals tile");
            });

            yield return new Fixture(362, "offer-pair", "Offer: Bloom Deals, two purchases side by side", (p, data) =>
            {
                DesignApp app = App(data, new DateTime(2027, 2, 21, 15, 35, 44));
                RunTo(app, p, 0.5f);
                Tap(p, HomeScreen.BubbleBox(Regions(p), app, "offer"));
                Run(app, p, 0.6f);
                Expect(Shows(p, "$2.99") && Shows(p, "$4.99"), "both prices");
                Expect(Shows(p, PlaytestText.F("offer.minus", 40)) && Shows(p, PlaytestText.F("offer.minus", 50)), "each column's own discount");
                Expect(Shows(p, "$4.99") && Shows(p, "$9.99"), "the crossed-out prices");
                Expect(Shows(p, PlaytestText.T("offer.later")), "\"Maybe later\" under the boxes");
                OfferPageRegions page = OfferLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f), 2);
                Tap(p, page.Boxes[0].Buy);
                Run(app, p, 0.1f);
                Expect(app.HomeToastText == PlaytestText.T("store.preview_status"), "a price tap says purchases are coming soon (the playtest has no store)");
                Run(app, p, 0.5f);
            });

            // The owner's word of 2026-12-15: more looks to choose from by the goal (frames 460–466).
            void Look(SkiaPainter p, string data, OfferStyle style, string id)
            {
                DesignApp app = App(data, new DateTime(2027, 4, 12, 15, 35, 44));
                RunTo(app, p, 0.5f);
                OfferPack pack = OfferCatalog.Styled(OfferCatalog.Get(id)!, style);
                app.OpenOffer(pack, new DateTime(2027, 4, 13));
                Run(app, p, 0.6f);
                Expect(app.OfferShown?.Style == style, "the popup shows its look");
                Expect(Shows(p, PlaytestText.F("offer.ends_in", "08:24:16")), "the time left");
                Expect(Shows(p, "$4.99") && Shows(p, NumberText.Group(2500)), "the price and the coins");
                if (id == "bloom_deals")
                {
                    Expect(Shows(p, "$2.99") && Shows(p, NumberText.Group(1300)), "the smaller purchase too");
                }

                Expect(app.Back() && app.Overlays.Count == 0, "the system back closes it");
                app.OpenOffer(pack, new DateTime(2027, 4, 13));
                Run(app, p, 0.6f);
            }

            yield return new Fixture(460, "offer-full-single", "Offer look: the picture over the whole card in the orange frame, one purchase on a half-transparent panel", (p, data) => Look(p, data, OfferStyle.FullArt, "bloom_pack"));
            yield return new Fixture(461, "offer-full-pair", "Offer look: the picture over the whole card in the orange frame, two purchases on half-transparent panels", (p, data) => Look(p, data, OfferStyle.FullArt, "bloom_deals"));
            yield return new Fixture(462, "offer-light-single", "Offer look: the picture over the whole card in a thin cream rim, the title as a logo, one purchase", (p, data) => Look(p, data, OfferStyle.FullArtLight, "bloom_pack"));
            yield return new Fixture(463, "offer-light-pair", "Offer look: the picture over the whole card in a thin cream rim, the title as a logo, two purchases", (p, data) => Look(p, data, OfferStyle.FullArtLight, "bloom_deals"));
            yield return new Fixture(464, "offer-bare-single", "Offer look: no outer card, the logo and the picture over one purchase's own card", (p, data) => Look(p, data, OfferStyle.Frameless, "bloom_pack"));
            yield return new Fixture(465, "offer-bare-pair", "Offer look: no outer card, the figure and the logo over two purchases' own cards", (p, data) => Look(p, data, OfferStyle.Frameless, "bloom_deals"));

            yield return new Fixture(466, "offer-look-switch", "Offer looks: the playtest's switch under the popup turns through both offers in every look", (p, data) =>
            {
                DesignApp app = App(data, new DateTime(2027, 4, 12, 15, 35, 44));
                app.OfferLookSwitch = true;
                RunTo(app, p, 0.5f);
                Tap(p, HomeScreen.BubbleBox(Regions(p), app, "offer"));
                Run(app, p, 0.6f);
                Expect(app.OfferLookIndex == 0 && Shows(p, PlaytestText.F("dev.offer_look", 1, 8, PlaytestText.T("dev.offer_look.framed"))), "Bloom Pack opens as look 1 of 8, framed");
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Box pill = OfferCards.DevSwitchBox(p, safe);
                for (int i = 0; i < 6; i++)
                {
                    Tap(p, pill);
                    Run(app, p, 0.1f);
                }

                Expect(app.OfferLookIndex == 6 && app.OfferShown?.Style == OfferStyle.Frameless && app.OfferShown.Purchases.Count == 1, "six taps on: Bloom Pack without an outer card");
                Tap(p, pill);
                Run(app, p, 0.6f);
                Expect(app.OfferLookIndex == 7 && app.OfferShown?.Purchases.Count == 2, "then Bloom Deals in the same look");
            });
        }
    }
}
