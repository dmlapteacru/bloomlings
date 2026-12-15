using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Client.Services.Config;
using Bloomlings.Client.Services.Economy;
using Bloomlings.Client.Services.Save;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// One purchase of an offer: its own store product (the same for every player), its price in cents (the store's own
    /// localized text replaces <see cref="Price"/> once the stores answer), and what it gives: Petals and boosters.
    /// </summary>
    public sealed record OfferPurchase(string Sku, string NameKey, int Cents, int Petals, BoosterGrant Boosters, OfferTint Tint)
    {
        /// <summary>The price as shown ("$4.99").</summary>
        public string Price => OfferCatalog.PriceText(Cents);

        /// <summary>What the Petals and the boosters are worth at the store's own prices, in cents (<see cref="OfferCatalog.ValueCents"/>).</summary>
        public double ValueCents => OfferCatalog.ValueCents(Petals, Boosters);

        /// <summary>The crossed-out "was" price: the dearest store price step the contents are worth, or 0 when it is not above the price.</summary>
        public int WasCents => OfferCatalog.WasCents(Cents, ValueCents);

        /// <summary>The honest discount against <see cref="WasCents"/>, in percent, a multiple of 5 rounded down (0: none).</summary>
        public int Discount => OfferCatalog.DiscountPercent(Cents, WasCents);
    }

    /// <summary>The colour of a purchase's column in a two-purchase offer (the owner's mockup of 2026-12-12: blue and lilac).</summary>
    public enum OfferTint
    {
        Blue,
        Lilac,
    }

    /// <summary>
    /// An offer as the player sees it: its title (also the Home bubble's label), its picture (<c>Decor/offer-&lt;Art&gt;.png</c>
    /// in the popup, <c>Decor/bubble-offer-&lt;Art&gt;.png</c> on Home when the owner gives one) and one or two purchases.
    /// One purchase is the owner's "Bloom Pack" popup, two the "Bloom Deals" one (the smaller at the left). Its
    /// <see cref="Style"/> picks the popup's look (the owner's word of 2026-12-15, "so we choose among them by the goal"):
    /// a whole-picture popup draws <see cref="Scene"/> over the whole card, and <see cref="Figure"/> (a Decor picture)
    /// stands in for the offer's own picture when given.
    /// </summary>
    public sealed record OfferPack(string Id, string TitleKey, string Art, IReadOnlyList<OfferPurchase> Purchases, OfferStyle Style = OfferStyle.Framed, string? Scene = null, string? Figure = null)
    {
        /// <summary>The popup's picture (the owner's art standing on the sun's rays), or its <see cref="Figure"/>.</summary>
        public string Picture => Figure ?? "offer-" + Art;

        /// <summary>The Home bubble's own picture, if the owner gives one; else the popup's picture stands in.</summary>
        public string BubblePicture => "bubble-offer-" + Art;

        /// <summary>The biggest discount of its purchases (the single offer's seal).</summary>
        public int Discount
        {
            get
            {
                int best = 0;
                foreach (OfferPurchase p in Purchases)
                {
                    best = Math.Max(best, p.Discount);
                }

                return best;
            }
        }
    }

    /// <summary>
    /// One window of the schedule: the offer <see cref="Variant"/> shows from the start of <see cref="FirstDay"/> to the end
    /// of <see cref="LastDay"/>, both the player's own local days (plan §7: "the player's local days, both ends included").
    /// </summary>
    public sealed record OfferEntry(string Id, string Variant, DateTime FirstDay, DateTime LastDay)
    {
        /// <summary>When the window closes: the end of its last day.</summary>
        public DateTime Ends => LastDay.Date.AddDays(1);

        public bool IsOpen(DateTime localNow) => localNow >= FirstDay.Date && localNow < Ends;
    }

    /// <summary>
    /// The personal offer (liveops plan §4.6, after Squeeze Pop's Offer: one bubble on Home, its popup with one or two
    /// store products, the time left counting down to the window's end, a discount worked out from the numbers and never
    /// written by hand). The owner's mockups of 2026-12-12: "Bloom Pack" (one purchase, a "50% OFF" seal) and "Bloom Deals"
    /// (Bud Pack and Bloom Pack side by side, each with its own "−N%"). Engine-free: both builds read it.
    /// <para>
    /// Prices are placeholders until the stores answer (the plan's open question on prices). The value of the contents is
    /// counted at the game's own store prices: a Petal at the base Petals pack's rate (<see cref="BasePackCents"/> for
    /// <see cref="BasePackPetals"/>), a booster at its Petals price in the Store (Remote Config's defaults) divided by the
    /// quantity one purchase gives. The crossed-out price is the dearest store price step (<c>$N.99</c>) the contents are
    /// still worth, so the "was" price is never more than they are worth.
    /// </para>
    /// </summary>
    public static class OfferCatalog
    {
        /// <summary>The base Petals pack the value of a Petal is counted from (the Store's 1,200 Petals for $1.99).</summary>
        public const int BasePackPetals = 1200;

        public const int BasePackCents = 199;

        /// <summary>The smaller purchase of "Bloom Deals": $2.99, worth $4.99 (40 % off).</summary>
        public static readonly OfferPurchase Bud = new OfferPurchase("offer_bud_pack", "offer.bud_pack", 299, 1300,
            new BoosterGrant(0, 2, 0, 1), OfferTint.Blue);

        /// <summary>The bigger purchase, alone in "Bloom Pack" and at the right of "Bloom Deals": $4.99, worth $9.99 (50 % off).</summary>
        public static readonly OfferPurchase Bloom = new OfferPurchase("offer_bloom_pack", "offer.bloom_pack", 499, 2500,
            new BoosterGrant(0, 5, 0, 2), OfferTint.Lilac);

        /// <summary>The two offers of the owner's mockups.</summary>
        public static readonly IReadOnlyList<OfferPack> Packs = new[]
        {
            new OfferPack("bloom_pack", "offer.bloom_pack", "bloom-chest", new[] { Bloom }),
            new OfferPack("bloom_deals", "offer.bloom_deals", "bloom-chest", new[] { Bud, Bloom }),
        };

        /// <summary>
        /// The windows of the calendar (plan §7, February–July 2027): the Friday-to-Monday windows of "Предложение", the two
        /// offers taking turns. Remote Config takes the schedule over once the backend serves it.
        /// </summary>
        public static readonly IReadOnlyList<OfferEntry> Schedule = new[]
        {
            Window("offer-2027-02-19", "bloom_deals", 2027, 2, 19, 22),
            Window("offer-2027-04-09", "bloom_pack", 2027, 4, 9, 12),
            Window("offer-2027-05-07", "bloom_deals", 2027, 5, 7, 10),
            Window("offer-2027-05-21", "bloom_pack", 2027, 5, 21, 23),
            Window("offer-2027-06-11", "bloom_deals", 2027, 6, 11, 13),
            new OfferEntry("offer-2027-07-30", "bloom_pack", new DateTime(2027, 7, 30), new DateTime(2027, 8, 1)),
        };

        /// <summary>
        /// The popup's looks in turn (<see cref="OfferStyle"/>), all approved by the owner on 2026-12-15 ("all the popups are
        /// great", kept to reuse by our goals): an offer takes one of them when it is made.
        /// </summary>
        public static readonly IReadOnlyList<OfferStyle> Styles = new[] { OfferStyle.Framed, OfferStyle.FullArt, OfferStyle.FullArtLight, OfferStyle.Frameless };

        /// <summary>
        /// <paramref name="pack"/> in <paramref name="style"/> with the stand-in pictures until the owner draws the offer's
        /// own (the owner's word of 2026-12-15): a whole-picture popup over the Scene Album's forest (one purchase, the four
        /// heroes standing in it) or its hills (two, Drop in the chest); without an outer card, Drop in the chest over one
        /// purchase, the four heroes beside two.
        /// </summary>
        public static OfferPack Styled(OfferPack pack, OfferStyle style)
        {
            bool single = pack.Purchases.Count <= 1;
            switch (style)
            {
                case OfferStyle.FullArt:
                case OfferStyle.FullArtLight:
                    return pack with { Style = style, Scene = single ? "album/forest-background" : "album/airmail-background", Figure = single ? HeroesFigure : null };
                case OfferStyle.Frameless:
                    return pack with { Style = style, Scene = null, Figure = single ? null : HeroesFigure };
                default:
                    return pack with { Style = OfferStyle.Framed, Scene = null, Figure = null };
            }
        }

        /// <summary>The four heroes together (the owner's Home picture of 2026-12-14), a stand-in figure.</summary>
        public const string HeroesFigure = "home-heroes";

        /// <summary>How long a window lasts: Friday to Monday.</summary>
        public const int WindowDays = 4;

        private static OfferEntry Window(string id, string variant, int year, int month, int first, int last) =>
            new OfferEntry(id, variant, new DateTime(year, month, first), new DateTime(year, month, last));

        /// <summary>The offer of <paramref name="id"/>, or null.</summary>
        public static OfferPack? Get(string id)
        {
            foreach (OfferPack pack in Packs)
            {
                if (pack.Id == id)
                {
                    return pack;
                }
            }

            return null;
        }

        /// <summary>The schedule's window open at <paramref name="localNow"/> (the player's local time), or null.</summary>
        public static OfferEntry? Active(DateTime localNow, IReadOnlyList<OfferEntry>? schedule = null)
        {
            foreach (OfferEntry entry in schedule ?? Schedule)
            {
                if (entry.IsOpen(localNow) && Get(entry.Variant) != null)
                {
                    return entry;
                }
            }

            return null;
        }

        /// <summary>
        /// The playtest's stand-in window while the calendar has none open (the calendar starts in February 2027): from the
        /// start of <paramref name="localToday"/> for <see cref="WindowDays"/> days, "Bloom Deals" on even days of the year
        /// and "Bloom Pack" on odd ones, so the owner sees both popups. Never used by the game.
        /// </summary>
        public static OfferEntry Demo(DateTime localToday)
        {
            DateTime day = localToday.Date;
            string variant = day.DayOfYear % 2 == 0 ? "bloom_deals" : "bloom_pack";
            return new OfferEntry("offer-demo-" + day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), variant, day, day.AddDays(WindowDays - 1));
        }

        /// <summary>The time left as the timer shows it: "2d 08h" from a day on, else "08:24:16"; "00:00:00" once over.</summary>
        public static string TimeLeft(TimeSpan left)
        {
            if (left <= TimeSpan.Zero)
            {
                return "00:00:00";
            }

            if (left.TotalDays >= 1)
            {
                return string.Format(CultureInfo.InvariantCulture, "{0}d {1:00}h", (int)left.TotalDays, left.Hours);
            }

            return string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}:{2:00}", (int)left.TotalHours, left.Minutes, left.Seconds);
        }

        /// <summary>The price text of <paramref name="cents"/> ("$4.99").</summary>
        public static string PriceText(int cents) =>
            string.Format(CultureInfo.InvariantCulture, "${0}.{1:00}", cents / 100, cents % 100);

        /// <summary>
        /// A booster's worth in Petals: its Store price (Remote Config's default) for the quantity one Store purchase gives
        /// (<see cref="EconomyService.PurchaseQuantity"/>).
        /// </summary>
        public static double BoosterPetals(BoosterKind kind)
        {
            int price = kind switch
            {
                BoosterKind.ExtraSlot => RemoteConfigKeys.PriceExtraSlot.Default,
                BoosterKind.Shuffle => RemoteConfigKeys.PriceShuffle.Default,
                BoosterKind.Return => RemoteConfigKeys.PriceReturn.Default,
                _ => RemoteConfigKeys.PriceBloomBurst.Default,
            };
            return price / (double)EconomyService.PurchaseQuantity(kind);
        }

        /// <summary>What <paramref name="petals"/> and <paramref name="boosters"/> are worth at the Store's own prices, in cents.</summary>
        public static double ValueCents(int petals, BoosterGrant boosters)
        {
            double inPetals = petals
                + (boosters.ExtraSlot * BoosterPetals(BoosterKind.ExtraSlot))
                + (boosters.Shuffle * BoosterPetals(BoosterKind.Shuffle))
                + (boosters.Return * BoosterPetals(BoosterKind.Return))
                + (boosters.BloomBurst * BoosterPetals(BoosterKind.BloomBurst));
            return inPetals * BasePackCents / BasePackPetals;
        }

        /// <summary>The dearest store price step (<c>$N.99</c>, N from 0) not above <paramref name="valueCents"/>, if it is above <paramref name="cents"/>; else 0.</summary>
        public static int WasCents(int cents, double valueCents)
        {
            int step = (int)Math.Floor((valueCents - 99) / 100.0);
            int was = (step * 100) + 99;
            return step >= 0 && was > cents ? was : 0;
        }

        /// <summary>The discount of <paramref name="cents"/> against <paramref name="wasCents"/> in percent, a multiple of 5 rounded down; under 10 % none.</summary>
        public static int DiscountPercent(int cents, int wasCents)
        {
            if (wasCents <= cents)
            {
                return 0;
            }

            int percent = (int)Math.Floor(100.0 * (wasCents - cents) / wasCents);
            percent -= percent % 5;
            return percent >= 10 ? percent : 0;
        }
    }
}
