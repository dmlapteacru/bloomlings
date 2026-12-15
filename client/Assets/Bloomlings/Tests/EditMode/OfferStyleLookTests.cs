using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The offer popup's looks (the owner's word of 2026-12-15, "so we choose among them by the goal"): the whole-picture card
    /// and the cards without an outer card fit every phone, one purchase and two; the items' grid; the logo's lines; the
    /// coins' heap; the stand-in pictures of each look.
    /// </summary>
    public class OfferStyleLookTests
    {
        private static readonly (float Width, float Height, Insets Insets)[] Phones =
        {
            (1080f, 1920f, new Insets(63, 0)),
            (1080f, 2340f, new Insets(110, 63)),
            (1080f, 2520f, new Insets(120, 66)),
            (1440f, 3200f, new Insets(140, 80)),
        };

        private static bool Inside(Box inner, Box outer, float slack = 0.5f) =>
            inner.Left >= outer.Left - slack && inner.Right <= outer.Right + slack && inner.Top >= outer.Top - slack && inner.Bottom <= outer.Bottom + slack;

        [Test]
        public void TheWholePictureCards_FitTheScreen_TheirPurchasesOnTheCard()
        {
            foreach ((float width, float height, Insets insets) in Phones)
            {
                float u = DesignTokens.ScaleFor(width, height);
                Box safe = ScreenLayout.SafeArea(width, height, insets);
                foreach (bool light in new[] { false, true })
                {
                    for (int purchases = 1; purchases <= 2; purchases++)
                    {
                        OfferFullRegions r = OfferStyleLook.Full(safe, u, purchases, light);
                        string at = width + "x" + height + (light ? " light " : " ") + purchases;
                        Assert.AreEqual(purchases, r.Deals.Count, at);
                        Assert.That(Inside(r.Card, safe), at + ": the card in the safe area");
                        Assert.That(Inside(r.Timer, safe), at + ": the time left in the safe area");
                        Assert.That(Inside(light ? r.Logo : r.Banner, safe), at + ": the title in the safe area");
                        Assert.That(r.Timer.Top, Is.GreaterThanOrEqualTo(r.Card.Bottom), at + ": the time left under the card");
                        foreach (OfferDealRegions d in r.Deals)
                        {
                            Assert.That(Inside(d.Panel, r.Inner), at + ": a purchase's panel inside the picture");
                            Assert.That(Inside(d.Lead, d.Panel) && Inside(d.Extras, d.Panel), at + ": the coins and the boosters on their panel");
                            Assert.That(d.Buy.Top, Is.GreaterThan(d.Was.Bottom - 1f), at + ": the price under the crossed-out price");
                            Assert.That(d.Buy.Bottom, Is.LessThanOrEqualTo(r.Inner.Bottom), at + ": the price button on the card");
                        }

                        if (purchases == 2)
                        {
                            Assert.That(r.Deals[0].Panel.Right, Is.LessThan(r.Deals[1].Panel.Left), at + ": side by side");
                            Assert.That(r.Deals[1].Panel.Top, Is.LessThan(r.Deals[0].Panel.Top), at + ": the bigger one stands taller");
                        }
                    }
                }
            }
        }

        [Test]
        public void TheCardsWithoutAnOuterCard_FitTheScreen()
        {
            foreach ((float width, float height, Insets insets) in Phones)
            {
                float u = DesignTokens.ScaleFor(width, height);
                Box safe = ScreenLayout.SafeArea(width, height, insets);
                for (int purchases = 1; purchases <= 2; purchases++)
                {
                    OfferFramelessRegions r = OfferStyleLook.Frameless(safe, u, purchases);
                    string at = width + "x" + height + " " + purchases;
                    Assert.AreEqual(purchases, r.Deals.Count, at);
                    Assert.That(Inside(r.Timer, safe) && Inside(r.Logo, safe) && Inside(r.Later, safe), at + ": the time left, the logo and \"Maybe later\" in the safe area");
                    foreach (OfferDealRegions d in r.Deals)
                    {
                        Assert.That(Inside(d.Panel, safe), at + ": a card in the safe area");
                        Assert.That(Inside(d.Buy, d.Panel), at + ": its price button inside it");
                        Assert.That(r.Later.Top, Is.GreaterThan(d.Panel.Bottom), at + ": \"Maybe later\" under the cards");
                    }

                    if (purchases == 2)
                    {
                        Assert.That(r.Deals[0].Panel.Right, Is.LessThan(r.Deals[1].Panel.Left), at + ": side by side");
                        Assert.That(r.Deals[1].Panel.Top, Is.LessThan(r.Deals[0].Panel.Top), at + ": the bigger one stands taller");
                        Assert.That(r.Logo.Bottom, Is.LessThanOrEqualTo(r.Deals[1].Panel.Top + 1f), at + ": the logo over the bigger card");
                    }
                    else
                    {
                        Assert.That(r.Picture.Top, Is.GreaterThanOrEqualTo(r.Logo.Top), at + ": the figure under the logo");
                    }
                }
            }
        }

        [Test]
        public void TheGrid_IsOneRowOfTwo_ElseTwoColumns_InTheAreasMiddle()
        {
            var area = new Box(0f, 0f, 400f, 200f);
            Assert.AreEqual(0, OfferStyleLook.Grid(area, 0, 100f).Count);
            IReadOnlyList<Box> one = OfferStyleLook.Grid(area, 1, 100f);
            Assert.AreEqual(200f, one[0].CenterX, 0.01f);
            Assert.AreEqual(100f, one[0].Width, 0.01f, "at most the largest cell");
            IReadOnlyList<Box> two = OfferStyleLook.Grid(area, 2, 1000f);
            Assert.AreEqual(two[0].Top, two[1].Top, 0.01f, "two in one row");
            Assert.AreEqual(200f, two[0].Width, 0.01f, "square, as big as the area allows");
            IReadOnlyList<Box> three = OfferStyleLook.Grid(area, 3, 1000f);
            Assert.AreEqual(100f, three[0].Width, 0.01f, "two rows of two columns");
            Assert.AreEqual(200f, three[2].CenterX, 0.01f, "the last row's lone item in the middle");
            Assert.That(three[2].Top, Is.GreaterThan(three[0].Top));
        }

        [Test]
        public void TheLogo_PutsTheFirstWordOverTheRest_AndTheHeap_GrowsWithTheCoins()
        {
            Assert.AreEqual(("Bloom", "Deals"), OfferStyleLook.LogoLines("Bloom Deals"));
            Assert.AreEqual(("Mega", "Spring Sale"), OfferStyleLook.LogoLines(" Mega Spring Sale "));
            Assert.AreEqual(("Sale", string.Empty), OfferStyleLook.LogoLines("Sale"));
            Assert.AreEqual(1, OfferStyleLook.CoinPicture(500));
            Assert.AreEqual(2, OfferStyleLook.CoinPicture(1300));
            Assert.AreEqual(3, OfferStyleLook.CoinPicture(2500));
            Assert.AreEqual(3, OfferStyleLook.CoinPicture(60000), "only the plain heaps: the bigger packs carry heroes");
        }

        [Test]
        public void EachLook_TakesItsStandInPictures_AndTheLiveOffersStayFramed()
        {
            foreach (OfferPack pack in OfferCatalog.Packs)
            {
                Assert.AreEqual(OfferStyle.Framed, pack.Style, pack.Id + ": the live offers stay framed until the owner picks");
                foreach (OfferStyle style in OfferCatalog.Styles)
                {
                    OfferPack styled = OfferCatalog.Styled(pack, style);
                    Assert.AreEqual(style, styled.Style);
                    Assert.AreEqual(pack.Purchases, styled.Purchases, "the same purchases in every look");
                    bool full = style == OfferStyle.FullArt || style == OfferStyle.FullArtLight;
                    Assert.AreEqual(full, styled.Scene != null, pack.Id + " " + style + ": a scene only over the whole card");
                }
            }

            Assert.AreEqual("offer-bloom-chest", OfferCatalog.Styled(OfferCatalog.Get("bloom_pack")!, OfferStyle.Frameless).Picture);
            Assert.AreEqual(OfferCatalog.HeroesFigure, OfferCatalog.Styled(OfferCatalog.Get("bloom_deals")!, OfferStyle.Frameless).Picture);
            Assert.AreEqual(4, OfferCatalog.Styles.Count);
        }
    }
}
