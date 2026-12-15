using System;
using System.Collections.Generic;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// How an offer's popup looks (the owner's word of 2026-12-15, after Squeeze Pop's sale popups: "a few more kinds of
    /// popups, so we can later choose among them by the goal": a picture over the whole popup with half-transparent panels
    /// holding the offer, and a popup with no outer card, only its one or two cards, a logo and a picture; one purchase or
    /// two in each). An offer carries its style (<see cref="OfferPack.Style"/>). The owner approved all four on 2026-12-15
    /// ("all the popups are great", kept to reuse by our goals): a library, each offer takes its look when it is made.
    /// </summary>
    public enum OfferStyle
    {
        /// <summary>The owner's popup of 2026-12-12 (<see cref="OfferLook"/>): the orange frame round a cream panel, the picture on the rays' scene over the purchases.</summary>
        Framed,

        /// <summary>The whole card is the picture, inside the owner's orange frame, the title on the wooden sign over its top edge, the purchases on half-transparent panels over the picture.</summary>
        FullArt,

        /// <summary>As <see cref="FullArt"/>, in a thin cream rim with the title as a logo over its top edge.</summary>
        FullArtLight,

        /// <summary>No outer card: the title as a logo, the picture, and each purchase its own small orange card.</summary>
        Frameless,
    }

    /// <summary>
    /// One purchase in the new styles: its panel (half-transparent over the picture, or its own orange card), its lead
    /// (the coins' picture) with the count over its foot, the area of its other items (a grid, <see cref="OfferStyleLook.Grid"/>),
    /// the crossed-out price, the price button and the discount seal.
    /// </summary>
    public sealed record OfferDealRegions(Box Panel, Box Lead, Box LeadCount, Box Extras, Box Was, Box Buy, Box Seal);

    /// <summary>
    /// A whole-picture popup's regions: the close over the card's top-right corner, the card and the picture's area inside
    /// its rim, the title's sign and its text (<see cref="OfferStyle.FullArt"/>) or the logo (<see cref="OfferStyle.FullArtLight"/>),
    /// the offer's figure, the time left under the card and the purchases.
    /// </summary>
    public sealed record OfferFullRegions(Box Close, Box Card, Box Inner, Box Banner, Box Title, Box Logo, Box Picture, Box Timer, IReadOnlyList<OfferDealRegions> Deals);

    /// <summary>A popup without an outer card: the time left, the logo, the figure, the purchases' cards and "Maybe later" under them.</summary>
    public sealed record OfferFramelessRegions(Box Timer, Box Logo, Box Picture, IReadOnlyList<OfferDealRegions> Deals, Box Later);

    /// <summary>
    /// The layouts of the new offer styles (<see cref="OfferStyle"/>), in reference units scaled to the card's width, the
    /// page shrinking on a short screen. The purchases show the coins' picture big with its count over its foot, the other
    /// items in a grid (icon and "×N"), the crossed-out price over the green price button and the owner's red seal. Engine-free.
    /// </summary>
    public static class OfferStyleLook
    {
        /// <summary>The whole-picture card: its width (the framed one's) and height in reference units.</summary>
        public const float FullWidth = OfferLook.MaxWidth, FullHeight = 1440f;

        /// <summary>The thin cream rim of <see cref="OfferStyle.FullArtLight"/> and its corners.</summary>
        public const float LightRim = 22f, LightRadius = 76f;

        /// <summary>The logo's height and how far it stands over the card's top edge (<see cref="OfferStyle.FullArtLight"/>).</summary>
        public const float LogoHeight = 290f, LogoOver = 150f;

        /// <summary>The time left's pill under the card: its gap, width and height.</summary>
        public const float TimerGap = 26f, TimerWidth = 480f, TimerHeight = 64f;

        /// <summary>The half-transparent panels' corners and outline.</summary>
        public const float GlassRadius = 44f, GlassLine = 3f;

        /// <summary>The price buttons' heights (one purchase, two) and the seal's side (one, two).</summary>
        public const float SingleBuyHeight = 136f, PairBuyHeight = 116f, SingleSeal = 176f, PairSeal = 150f;

        /// <summary>The crossed-out price's line height.</summary>
        public const float WasHeight = 48f;

        /// <summary>The popup without an outer card: its widest (one purchase, two) in reference units.</summary>
        public const float FramelessWidth = 920f, FramelessPairWidth = 980f;

        /// <summary>"Maybe later" under the cards: its gap and height.</summary>
        public const float LaterGap = 40f, LaterHeight = 72f;

        /// <summary>How the logo leans (degrees) and its first line's share of its height when it has two.</summary>
        public const float LogoTilt = -4f, LogoFirstShare = 0.52f;

        /// <summary>The whole-picture page's height in reference units (the logo or sign over the card, the card, the time left).</summary>
        public static float FullPageHeight(bool light) => (light ? LogoOver : OfferLook.BannerOver) + FullHeight + TimerGap + TimerHeight + 10f;

        /// <summary>
        /// A whole-picture popup (<see cref="OfferStyle.FullArt"/> or, <paramref name="light"/>, <see cref="OfferStyle.FullArtLight"/>)
        /// in the safe area <paramref name="safe"/>, <paramref name="u"/> one reference unit: one purchase on a wide panel
        /// over the picture's foot (the coins at its left, the other items at its right) and the price button under it, or
        /// two panels side by side, the bigger one at the right standing taller, each its price button over its bottom edge.
        /// </summary>
        public static OfferFullRegions Full(Box safe, float u, int purchases, bool light)
        {
            bool single = purchases <= 1;
            float total = FullPageHeight(light);
            float s = u * Math.Min(1f, safe.Height / (total * u));
            float width = Math.Min(safe.Width * OfferLook.WidthShare, FullWidth * s);
            float k = width / FullWidth;
            float top = safe.Top + Math.Max(0f, (safe.Height - (total * k)) * 0.45f);
            float left = safe.CenterX - (width / 2f);
            float cardTop = top + ((light ? LogoOver : OfferLook.BannerOver) * k);
            Box card = new Box(left, cardTop, left + width, cardTop + (FullHeight * k));
            Box inner = light ? card.Inset(LightRim * k) : PopupDesign.OrangePanel(card, PopupDesign.OrangeFrame(card));

            float signWidth = width * OfferLook.SignWidthShare, signHeight = signWidth / OfferLook.SignAspect;
            Box banner = new Box(card.CenterX - (signWidth / 2f), cardTop - (signHeight * OfferLook.SignPlankMiddle), card.CenterX + (signWidth / 2f), cardTop + (signHeight * (1f - OfferLook.SignPlankMiddle)));
            Box title = new Box(banner.Left + (signWidth * OfferLook.SignTextLeft), banner.Top + (signHeight * OfferLook.SignTextTop), banner.Left + (signWidth * OfferLook.SignTextRight), banner.Top + (signHeight * OfferLook.SignTextBottom));
            Box logo = Box.FromCenter(card.CenterX, cardTop - (LogoOver * k) + (LogoHeight * k / 2f), width * 0.88f, LogoHeight * k);
            float closeSize = OfferLook.CloseSize * Math.Max(k, u * 0.85f);
            Box close = Box.FromCenter(card.Right - (closeSize * 0.18f), cardTop + (closeSize * 0.18f), closeSize, closeSize);
            Box timer = Box.FromCenter(card.CenterX, card.Bottom + ((TimerGap + (TimerHeight / 2f)) * k), TimerWidth * k, TimerHeight * k);
            float pictureTop = light ? logo.Bottom - (20f * k) : banner.Bottom + (6f * k);

            var deals = new List<OfferDealRegions>(2);
            Box picture;
            if (single)
            {
                float buyHeight = SingleBuyHeight * k;
                Box buy = Box.FromCenter(inner.CenterX, inner.Bottom - (48f * k) - (buyHeight / 2f), width * 0.58f, buyHeight);
                Box was = new Box(inner.Left, buy.Top - ((WasHeight + 10f) * k), inner.Right, buy.Top - (10f * k));
                Box glass = new Box(inner.Left + (width * 0.045f), was.Top - (334f * k), inner.Right - (width * 0.045f), was.Top - (8f * k));
                Box lead = new Box(glass.Left + (14f * k), glass.Top + (12f * k), glass.Left + (glass.Width * 0.42f), glass.Bottom - (40f * k));
                Box count = new Box(lead.Left, lead.Bottom - (52f * k), lead.Right + (24f * k), lead.Bottom + (36f * k));
                Box extras = new Box(lead.Right + (16f * k), glass.Top + (22f * k), glass.Right - (18f * k), glass.Bottom - (22f * k));
                Box seal = Box.FromCenter(lead.Right - (20f * k), glass.Top + (6f * k), SingleSeal * k, SingleSeal * k);
                deals.Add(new OfferDealRegions(glass, lead, count, extras, was, buy, seal));
                picture = new Box(inner.Left + (inner.Width * 0.05f), pictureTop, inner.Right - (inner.Width * 0.05f), glass.Top + (70f * k));
            }
            else
            {
                float margin = width * 0.04f, gap = width * 0.035f;
                float panelWidth = (inner.Width - (2f * margin) - gap) / 2f;
                float bottom = inner.Bottom - (130f * k);
                float[] tops = { inner.Top + (inner.Height * 0.52f), inner.Top + (inner.Height * 0.44f) };
                for (int i = 0; i < 2; i++)
                {
                    float l = inner.Left + margin + (i * (panelWidth + gap));
                    Box panel = new Box(l, tops[i], l + panelWidth, bottom);
                    deals.Add(PairDeal(panel, k, PairBuyHeight, PairSeal, inset: 0f));
                }

                picture = new Box(inner.Left + (inner.Width * 0.06f), pictureTop, inner.Right - (inner.Width * 0.06f), tops[1] + (50f * k));
            }

            return new OfferFullRegions(close, card, inner, banner, title, logo, picture, timer, deals);
        }

        /// <summary>
        /// One of two purchases in its panel or card: the coins' picture over its upper part with the count over its foot,
        /// the other items under it, the crossed-out price and the price button (over the panel's bottom edge, or inside a
        /// card above its flowers when <paramref name="inset"/> is not 0), the seal on its top-right corner (a panel) or at
        /// the button's right end (a card).
        /// </summary>
        private static OfferDealRegions PairDeal(Box panel, float k, float buyHeight, float sealSide, float inset)
        {
            float buyH = buyHeight * k;
            bool card = inset > 0f;
            Box buy = card
                ? Box.FromCenter(panel.CenterX, panel.Bottom - (inset * k) - (buyH / 2f), panel.Width * 0.74f, buyH)
                : Box.FromCenter(panel.CenterX, panel.Bottom, panel.Width * 0.9f, buyH);
            Box was = new Box(panel.Left, buy.Top - ((WasHeight + 6f) * k), panel.Right, buy.Top - (6f * k));
            float leadHeight = Math.Min(panel.Height * 0.3f, panel.Width * 0.5f);
            Box lead = new Box(panel.Left + (panel.Width * 0.14f), panel.Top + (14f * k), panel.Right - (panel.Width * 0.14f), panel.Top + (14f * k) + leadHeight);
            Box count = new Box(lead.Left, lead.Bottom - (50f * k), lead.Right, lead.Bottom + (30f * k));
            Box extras = new Box(panel.Left + (14f * k), count.Bottom + (6f * k), panel.Right - (14f * k), was.Top - (4f * k));
            Box seal = card
                ? Box.FromCenter(buy.Right + (sealSide * 0.16f * k), buy.CenterY - (sealSide * 0.08f * k), sealSide * k, sealSide * k)
                : Box.FromCenter(panel.Right - (sealSide * 0.16f * k), panel.Top + (sealSide * 0.04f * k), sealSide * k, sealSide * k);
            return new OfferDealRegions(panel, lead, count, extras, was, buy, seal);
        }

        /// <summary>The popup without an outer card's height in reference units (one purchase, two).</summary>
        public static float FramelessHeight(int purchases) => purchases <= 1
            ? TimerHeight + 14f + LogoHeight + 400f - 70f + 600f + LaterGap + LaterHeight + 10f
            : TimerHeight + 10f + 280f + 16f + 820f + LaterGap + LaterHeight + 10f;

        /// <summary>
        /// The popup without an outer card (<see cref="OfferStyle.Frameless"/>, after Squeeze Pop's Speedy Pack): one purchase,
        /// the time left, the logo and the figure over one wide card; two, the figure at the left over the smaller card, the
        /// time left and the logo at the right over the bigger card, which stands taller; "Maybe later" under them.
        /// </summary>
        public static OfferFramelessRegions Frameless(Box safe, float u, int purchases)
        {
            bool single = purchases <= 1;
            float total = FramelessHeight(purchases);
            float widest = single ? FramelessWidth : FramelessPairWidth;
            float s = u * Math.Min(1f, safe.Height / (total * u));
            float width = Math.Min(safe.Width * (single ? 0.9f : 0.94f), widest * s);
            float k = width / widest;
            float top = safe.Top + Math.Max(0f, (safe.Height - (total * k)) * 0.45f);
            float left = safe.CenterX - (width / 2f), right = left + width;
            var deals = new List<OfferDealRegions>(2);
            Box timer, logo, picture;
            float cardsBottom;
            if (single)
            {
                timer = Box.FromCenter(safe.CenterX, top + (TimerHeight * k / 2f), 420f * k, TimerHeight * k);
                logo = new Box(left, timer.Bottom + (14f * k), right, timer.Bottom + ((14f + LogoHeight) * k));
                picture = new Box(left + (width * 0.1f), logo.Bottom - (10f * k), right - (width * 0.1f), logo.Bottom + (400f * k));
                Box card = new Box(left, picture.Bottom - (70f * k), right, picture.Bottom + (530f * k));
                Box inner = PopupDesign.OrangePanel(card, PopupDesign.OrangeFrame(card));
                float buyHeight = SingleBuyHeight * k;
                Box buy = Box.FromCenter(inner.CenterX, inner.Bottom - (70f * k) - (buyHeight / 2f), width * 0.56f, buyHeight);
                Box was = new Box(inner.Left, buy.Top - ((WasHeight + 6f) * k), inner.Right, buy.Top - (6f * k));
                Box well = new Box(inner.Left + (34f * k), inner.Top + (30f * k), inner.Right - (34f * k), was.Top - (6f * k));
                Box lead = new Box(well.Left + (12f * k), well.Top + (10f * k), well.Left + (well.Width * 0.42f), well.Bottom - (34f * k));
                Box count = new Box(lead.Left, lead.Bottom - (50f * k), lead.Right + (20f * k), lead.Bottom + (30f * k));
                Box extras = new Box(lead.Right + (14f * k), well.Top + (16f * k), well.Right - (16f * k), well.Bottom - (16f * k));
                Box seal = Box.FromCenter(buy.Right + (SingleSeal * 0.18f * k), buy.CenterY - (SingleSeal * 0.06f * k), SingleSeal * k, SingleSeal * k);
                deals.Add(new OfferDealRegions(card, lead, count, extras, was, buy, seal));
                cardsBottom = card.Bottom;
            }
            else
            {
                float leftWidth = width * 0.45f, gap = width * 0.03f, rightWidth = width - leftWidth - gap;
                float rightTop = top + ((TimerHeight + 10f + 280f + 16f) * k);
                cardsBottom = rightTop + (820f * k);
                float leftTop = cardsBottom - (640f * k);
                Box leftCard = new Box(left, leftTop, left + leftWidth, cardsBottom);
                Box rightCard = new Box(right - rightWidth, rightTop, right, cardsBottom);
                timer = Box.FromCenter(rightCard.CenterX, top + (TimerHeight * k / 2f), 400f * k, TimerHeight * k);
                logo = new Box(left + (width * 0.4f), timer.Bottom + (10f * k), right, timer.Bottom + (290f * k));
                picture = new Box(left - (width * 0.02f), top, left + (width * 0.5f), leftTop + (90f * k));
                foreach (Box card in new[] { leftCard, rightCard })
                {
                    Box inner = PopupDesign.OrangePanel(card, PopupDesign.OrangeFrame(card));
                    OfferDealRegions d = PairDeal(inner, k, PairBuyHeight, PairSeal, inset: 40f);
                    deals.Add(d with { Panel = card });
                }
            }

            Box later = Box.FromCenter(safe.CenterX, cardsBottom + ((LaterGap + (LaterHeight / 2f)) * k), Math.Min(width, 520f * k), LaterHeight * k);
            return new OfferFramelessRegions(timer, logo, picture, deals, later);
        }

        /// <summary>
        /// The cells of <paramref name="count"/> items in <paramref name="area"/>: one row of up to two, else two columns;
        /// square, at most <paramref name="maxCell"/>, the whole grid in the area's middle.
        /// </summary>
        public static IReadOnlyList<Box> Grid(Box area, int count, float maxCell)
        {
            var cells = new List<Box>(Math.Max(0, count));
            if (count <= 0)
            {
                return cells;
            }

            int columns = count == 1 ? 1 : 2;
            int rows = (count + columns - 1) / columns;
            float cell = Math.Min(Math.Min(area.Width / columns, area.Height / rows), maxCell);
            float left = area.CenterX - (cell * columns / 2f), top = area.CenterY - (cell * rows / 2f);
            for (int i = 0; i < count; i++)
            {
                int row = i / columns, column = i % columns;
                int inRow = Math.Min(columns, count - (row * columns));
                float rowLeft = left + ((columns - inRow) * cell / 2f);
                cells.Add(new Box(rowLeft + (column * cell), top + (row * cell), rowLeft + ((column + 1) * cell), top + ((row + 1) * cell)));
            }

            return cells;
        }

        /// <summary>A grid cell's icon and its "×N" over the icon's bottom-right.</summary>
        public static (Box Icon, Box Count) Extra(Box cell)
        {
            Box icon = cell.Inset(cell.Width * 0.1f);
            Box count = new Box(cell.CenterX - (cell.Width * 0.06f), cell.Bottom - (cell.Height * 0.4f), cell.Right + (cell.Width * 0.06f), cell.Bottom);
            return (icon, count);
        }

        /// <summary>The logo's lines: the title's first word over the rest (one line for one word).</summary>
        public static (string First, string Second) LogoLines(string title)
        {
            string t = title.Trim();
            int space = t.IndexOf(' ');
            return space < 0 ? (t, string.Empty) : (t.Substring(0, space), t.Substring(space + 1).Trim());
        }

        /// <summary>The coin pack picture (<see cref="ShopBodyDesign.CoinPack"/>) that shows <paramref name="coins"/> coins: the bigger the amount, the bigger the heap.</summary>
        /// <remarks>Only the plain heaps (1–3): the bigger packs carry heroes, who would stand beside the offer's own figure.</remarks>
        public static int CoinPicture(int coins) => coins < 800 ? 1 : coins < 2000 ? 2 : 3;
    }
}
