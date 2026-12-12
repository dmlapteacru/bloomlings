using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The personal offer (liveops plan §4.6; the owner's mockups of 2026-12-12): honest discounts worked out from the
    /// numbers, the calendar's windows in the player's local days, the time left, and the popups' layouts on every phone.
    /// </summary>
    public class OfferCatalogTests
    {
        private static readonly (float Width, float Height, Insets Insets)[] Phones =
        {
            (1080f, 1920f, new Insets(63, 0)),
            (1080f, 2340f, new Insets(110, 63)),
            (1080f, 2520f, new Insets(120, 66)),
            (1440f, 3200f, new Insets(140, 80)),
        };

        [Test]
        public void TheMockupsPrices_AreHonest()
        {
            Assert.AreEqual("$2.99", OfferCatalog.Bud.Price);
            Assert.AreEqual(499, OfferCatalog.Bud.WasCents);
            Assert.AreEqual(40, OfferCatalog.Bud.Discount);
            Assert.AreEqual("$4.99", OfferCatalog.Bloom.Price);
            Assert.AreEqual(999, OfferCatalog.Bloom.WasCents);
            Assert.AreEqual(50, OfferCatalog.Bloom.Discount);
            foreach (OfferPack pack in OfferCatalog.Packs)
            {
                foreach (OfferPurchase p in pack.Purchases)
                {
                    Assert.LessOrEqual(p.WasCents, p.ValueCents, p.Sku + ": the crossed-out price is never more than the contents are worth");
                    Assert.Greater(p.WasCents, p.Cents, p.Sku);
                }
            }
        }

        [Test]
        public void TheDiscount_RoundsDownToFive_AndSkipsSmallOnes()
        {
            Assert.AreEqual(0, OfferCatalog.DiscountPercent(499, 0));
            Assert.AreEqual(0, OfferCatalog.DiscountPercent(499, 529));
            Assert.AreEqual(30, OfferCatalog.DiscountPercent(299, 459));
            Assert.AreEqual(699, OfferCatalog.WasCents(299, 712.5));
            Assert.AreEqual(0, OfferCatalog.WasCents(499, 450));
        }

        [Test]
        public void TheCalendar_OpensFridayToMonday_InLocalDays()
        {
            Assert.IsNull(OfferCatalog.Active(new DateTime(2027, 2, 18, 23, 59, 59)));
            OfferEntry? first = OfferCatalog.Active(new DateTime(2027, 2, 19, 0, 0, 0));
            Assert.NotNull(first);
            Assert.AreEqual("bloom_deals", first!.Variant);
            Assert.AreEqual(new DateTime(2027, 2, 23), first.Ends);
            Assert.NotNull(OfferCatalog.Active(new DateTime(2027, 2, 22, 23, 59, 59)));
            Assert.IsNull(OfferCatalog.Active(new DateTime(2027, 2, 23, 0, 0, 0)));
            var seen = new HashSet<string>();
            foreach (OfferEntry entry in OfferCatalog.Schedule)
            {
                Assert.NotNull(OfferCatalog.Get(entry.Variant), entry.Id);
                Assert.LessOrEqual(entry.FirstDay, entry.LastDay, entry.Id);
                Assert.IsTrue(seen.Add(entry.Id), entry.Id);
            }
        }

        [Test]
        public void ThePlaytestsStandIn_ShowsBothOffers()
        {
            OfferEntry even = OfferCatalog.Demo(new DateTime(2026, 12, 12, 10, 0, 0));
            OfferEntry odd = OfferCatalog.Demo(new DateTime(2026, 12, 13, 10, 0, 0));
            Assert.AreNotEqual(even.Variant, odd.Variant);
            Assert.AreEqual(new DateTime(2026, 12, 16), even.Ends);
            Assert.IsTrue(even.IsOpen(new DateTime(2026, 12, 12, 10, 0, 0)));
        }

        [Test]
        public void TheTimeLeft_ReadsLikeTheMockup()
        {
            Assert.AreEqual("08:24:16", OfferCatalog.TimeLeft(new TimeSpan(8, 24, 16)));
            Assert.AreEqual("2d 08h", OfferCatalog.TimeLeft(new TimeSpan(2, 8, 24, 16)));
            Assert.AreEqual("00:00:00", OfferCatalog.TimeLeft(TimeSpan.FromSeconds(-5)));
        }

        [Test]
        public void ThePages_FitTheScreen_AndKeepClearOfTheClose()
        {
            foreach ((float width, float height, Insets insets) in Phones)
            {
                float u = DesignTokens.ScaleFor(width, height);
                Box safe = ScreenLayout.SafeArea(width, height, insets);
                OfferPageRegions single = OfferLook.Page(safe, u, 1);
                Assert.AreEqual(1, single.Boxes.Count);
                Assert.IsTrue(single.Boxes[0].Tiles);
                Assert.LessOrEqual(single.Later.Bottom, safe.Bottom + 0.5f, width + "x" + height + ": \"Maybe later\" stays on the screen");
                Assert.LessOrEqual(single.Boxes[0].Buy.Bottom, single.Panel.Bottom, "the button stays on the card's panel");
                Assert.LessOrEqual(single.Panel.Bottom, single.Card.Bottom);
                Assert.GreaterOrEqual(single.Banner.Top, safe.Top - 0.5f, width + "x" + height + ": the banner stays on the screen");
                Assert.GreaterOrEqual(single.Boxes[0].Items[0].Left, single.Boxes[0].Box.Left);
                Assert.LessOrEqual(single.Boxes[0].Items[2].Right, single.Boxes[0].Box.Right);
                Assert.LessOrEqual(single.Title.Right, single.Close.Left, width + "x" + height + ": the title keeps clear of the close");
                Assert.LessOrEqual(single.Close.Right, safe.Right + 0.5f, width + "x" + height + ": the close stays on the screen");

                OfferPageRegions pair = OfferLook.Page(safe, u, 2);
                Assert.AreEqual(2, pair.Boxes.Count);
                Assert.LessOrEqual(pair.Boxes[0].Box.Right, pair.Boxes[1].Box.Left);
                Assert.LessOrEqual(pair.Later.Bottom, safe.Bottom + 0.5f, width + "x" + height + ": \"Maybe later\" stays on the screen");
                foreach (OfferBoxRegions b in pair.Boxes)
                {
                    Assert.IsFalse(b.Tiles);
                    Assert.LessOrEqual(b.Buy.Bottom, b.Box.Bottom, width + "x" + height + ": each button stays in its box");
                    Assert.LessOrEqual(b.Box.Bottom, pair.Panel.Bottom, width + "x" + height + ": each box stays on the card's panel");
                    Assert.GreaterOrEqual(b.Box.Left, pair.Panel.Left);
                    Assert.LessOrEqual(b.Box.Right, pair.Panel.Right);
                    Assert.LessOrEqual(b.Items[2].Bottom, b.Was.Top, "the rows end above the crossed-out price");
                    Assert.LessOrEqual(b.Name.Bottom, b.Items[0].Top, "the name stands over the rows");
                }
            }
        }
    }
}
