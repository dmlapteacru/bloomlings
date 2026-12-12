using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The offer popups (<see cref="OfferCatalog"/>, <see cref="OfferLook"/>; the owner's mockups of 2026-12-12, the program
    /// after Squeeze Pop's Offer, and the owner's words of the same day: "the cards must not be wooden, rather like Squeeze
    /// Pop's", then "the main card as on the mockup, just not wooden, of the same make as the popup's cards"): the card is a
    /// volumetric box in the warm orange (<see cref="UiRaster.OfferBox"/>, as the purchases' boxes) round a cream panel, its
    /// title on a banner of the same make with pink ends and the owner's flowers, the game's close over its corner, the time
    /// left, the owner's picture on the sun's rays over garden hills, the purchases (three tiles, or two coloured boxes) and
    /// "Maybe later" as a plain label under the card. The playtest has no store: a price tap says purchases are coming soon,
    /// as the Store's real-money tiles do (the game's port asks the purchase confirmation first, spec 005 FR-040, then the
    /// store).
    /// </summary>
    public static class OfferCards
    {
        /// <summary>The card's colours: the buttons' warm orange.</summary>
        private static ColorSet CardSet => GardenLook.Orange;

        /// <summary>The banner's pink ends: the lotus's colours.</summary>
        private static readonly ColorSet RibbonSet = ColorSet.From("set.offer.ribbon", C.LotusFill.Mix(C.LotusLine, 0.45f));

        public static void Draw(IPainter p, DesignApp app, float since)
        {
            OfferPack? pack = app.OfferShown;
            if (pack == null)
            {
                return;
            }

            p.Mark("ui.offer.page");
            Kit.Scrim(p, 1.5f);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            OfferPageRegions r = OfferLook.Page(safe, p.U(1f), pack.Purchases.Count);
            p.PushTransform(0f, 0f, Kit.Pop(since), r.Card.CenterX, r.Card.CenterY);
            p.Hit(r.Card, () => { });
            Card(p, r);
            Ground(p, r.Art);
            Picture(p, pack, r.Picture);
            Timer(p, r.Timer, OfferCatalog.TimeLeft(app.OfferEnds - app.LocalNow));
            for (int i = 0; i < r.Boxes.Count && i < pack.Purchases.Count; i++)
            {
                Purchase(p, app, r.Boxes[i], pack.Purchases[i], lit: r.Boxes.Count > 1 && i == r.Boxes.Count - 1);
            }

            Banner(p, r, PlaytestText.T(pack.TitleKey));
            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", app.CardClose);
            p.PopTransform();

            // "Maybe later": a plain label, not a button (as Squeeze Pop's); it closes the page, as the close and Back do.
            p.Mark("ui.offer.later");
            p.Text(PlaytestText.T("offer.later"), r.Later.CenterX, r.Later.CenterY, T.Button, C.CreamFace, r.Later.Width,
                r.Later.Height * 0.5f / p.U(T.Button.Size), TextLook.Headline);
            p.Hit(r.Later.Inset(-p.U(24f), -p.U(40f)), app.CardClose);

            // Home's toast lies under the scrim while this page is open: it shows over the card's foot instead.
            string? toast = app.HomeToastText;
            if (toast != null && !app.DrawingCovered)
            {
                Kit.Toast(p, new Box(safe.Left, r.Card.Bottom - p.U(140f), safe.Right, r.Card.Bottom + p.U(10f)), toast);
            }
        }

        /// <summary>
        /// The card: its shadow, the orange box (<see cref="UiRaster.OfferBox"/>) and the cream panel inside it, sunk a little
        /// (a shade along its top), and the owner's flowers over its bottom corners.
        /// </summary>
        private static void Card(IPainter p, OfferPageRegions r)
        {
            p.Mark("ui.offer.card");
            float radius = p.U(OfferLook.CardRadius);
            p.FillRound(r.Card.Offset(0f, p.U(18f)).Inset(p.U(4f), 0f), radius, C.GardenShadow.WithAlpha(0.4f));
            BoxOf(p, r.Card, radius, CardSet);
            float pr = p.U(OfferLook.PanelRadius);
            p.FillRoundGradient(r.Panel, pr, C.CreamTop, C.CreamFace);
            p.PushClip(r.Panel);
            p.FillRoundGradient(new Box(r.Panel.Left, r.Panel.Top, r.Panel.Right, r.Panel.Top + p.U(34f)), pr, CardSet.Line.WithAlpha(0.22f), CardSet.Line.WithAlpha(0f));
            p.PopClip();
            p.StrokeRound(r.Panel, pr, p.U(3f), CardSet.Line.WithAlpha(0.45f));
            float side = p.U(150f);
            Kit.CornerFlowers(p, CardLook.CornerBox(r.Card, Corner.BottomLeft, side), Corner.BottomLeft);
            Kit.CornerFlowers(p, CardLook.CornerBox(r.Card, Corner.BottomRight, side), Corner.BottomRight);
        }

        /// <summary>
        /// The title's banner over the card's top edge: two pink ends turned down behind it, the banner a box of the card's
        /// make, the owner's flowers over its top corners, the title in the title's letters.
        /// </summary>
        private static void Banner(IPainter p, OfferPageRegions r, string title)
        {
            p.Mark("ui.offer.banner");
            Box b = r.Banner;
            float endW = b.Height * 1.05f, endH = b.Height * 0.62f;
            for (int side = -1; side <= 1; side += 2)
            {
                float cx = side < 0 ? b.Left - (endW * 0.12f) : b.Right + (endW * 0.12f);
                Box end = Box.FromCenter(cx, b.CenterY + (b.Height * 0.42f), endW, endH);
                p.PushRotate(side * 28f, end.CenterX, end.CenterY);
                BoxOf(p, end, endH * 0.3f, RibbonSet);
                p.PopTransform();
            }

            p.FillRound(b.Offset(0f, p.U(10f)), b.Height * 0.36f, C.GardenShadow.WithAlpha(0.3f));
            BoxOf(p, b, b.Height * 0.36f, CardSet);
            float side2 = b.Height * 0.95f;
            Kit.CornerFlowers(p, CardLook.CornerBox(b, Corner.TopLeft, side2, 0.3f), Corner.TopLeft);
            Kit.CornerFlowers(p, CardLook.CornerBox(b, Corner.TopRight, side2, 0.3f), Corner.TopRight);
            TextLook letters = NavigationSkin.TitleLetters;
            p.Text(title, r.Title.CenterX, r.Title.CenterY, NavigationSkin.Title, letters.FillTop, r.Title.Width,
                r.Title.Height * 0.9f / p.U(NavigationSkin.Title.Size), letters);
        }

        /// <summary>A volumetric box (<see cref="UiRaster.OfferBox"/>) of <paramref name="set"/> filling <paramref name="box"/>.</summary>
        private static void BoxOf(IPainter p, Box box, float radius, ColorSet set)
        {
            float share = radius / Math.Max(1f, box.Width);
            p.Picture("ui.offer.box/" + set.Name + "/" + share.ToString("0.###", CultureInfo.InvariantCulture), box, (w, h) => UiRaster.OfferBox(w, h, share * w, set));
        }

        /// <summary>A price tap: the playtest has no store (purchases coming soon).</summary>
        private static void Tap(DesignApp app, OfferPurchase purchase) => app.HomeToast(PlaytestText.T("store.preview_status"));

        /// <summary>The time left on a dark pill with the stopwatch: "Ends in 08:24:16".</summary>
        public static void Timer(IPainter p, Box box, string left, bool prefix = true)
        {
            p.Mark("ui.offer.timer");
            p.FillRound(box.Offset(0f, box.Height * 0.06f), box.Height / 2f, C.GardenShadow.WithAlpha(0.2f));
            p.FillRound(box, box.Height / 2f, C.InkBrown.WithAlpha(0.88f));
            float icon = box.Height * 0.78f;
            Box watch = Box.FromCenter(box.Left + (box.Height * 0.55f), box.CenterY, icon, icon);
            p.Picture("ui.offer.stopwatch", watch, (w, h) => UiRaster.Stopwatch(Math.Max(w, h), C.MedalGold, C.CreamFace, C.InkBrown));
            Box text = new Box(watch.Right + (box.Height * 0.12f), box.Top, box.Right - (box.Height * 0.3f), box.Bottom);
            p.Text(prefix ? PlaytestText.F("offer.ends_in", left) : left, text.CenterX, text.CenterY, T.Count, C.CreamFace, text.Width, box.Height * 0.5f / p.U(T.Count.Size), TextLook.Plain(C.CreamFace));
        }

        /// <summary>The sun's rays and the garden hills the picture stands on.</summary>
        private static void Ground(IPainter p, Box art)
        {
            p.Mark("ui.offer.ground");
            p.Picture("ui.offer.ground", art, (w, h) => UiRaster.OfferGround(w, h, C.GardenGlow, C.RayLight, C.LawnLight, C.LawnDark));
        }

        /// <summary>The offer's picture (the owner's art), its aspect kept, standing on the glow's bottom; else the lotus.</summary>
        private static void Picture(IPainter p, OfferPack pack, Box box)
        {
            p.Mark("ui.offer.picture");
            string name = PainterBase.DecorPrefix + pack.Picture;
            (int Width, int Height)? size = p.SpriteSize(name);
            if (size.HasValue)
            {
                float scale = Math.Min(box.Width / size.Value.Width, box.Height / size.Value.Height);
                float w = size.Value.Width * scale, h = size.Value.Height * scale;
                p.Sprite(name, new Box(box.CenterX - (w / 2f), box.Bottom - h, box.CenterX + (w / 2f), box.Bottom));
                return;
            }

            float side = Math.Min(box.Width, box.Height) * 0.6f;
            Kit.Petal(p, Box.FromCenter(box.CenterX, box.CenterY, side, side));
        }

        /// <summary>
        /// One purchase: alone, its tiles on the card's panel; one of two, its box (a shadow, a soft glow behind the bigger),
        /// its name over its top and its rows on light inner panels; then the crossed-out price, the green price button and
        /// the discount sticker (the seal over the scene, or on the box's corner).
        /// </summary>
        private static void Purchase(IPainter p, DesignApp app, OfferBoxRegions b, OfferPurchase buy, bool lit)
        {
            // One purchase lies on the card's own panel (its tiles in the card's colours); two each have their box.
            ColorSet set = b.Tiles ? CardSet : buy.Tint == OfferTint.Blue ? GardenLook.Blue : GardenLook.Purple;
            float radius = p.U(OfferLook.BoxRadius);
            if (!b.Tiles)
            {
                p.Mark("ui.offer.box");
                if (lit)
                {
                    Rgba glow = set.Top.Lighten(0.3f);
                    p.FillRound(b.Box.Inset(-p.U(16f)), radius + p.U(16f), glow.WithAlpha(0.2f));
                    p.FillRound(b.Box.Inset(-p.U(8f)), radius + p.U(8f), glow.WithAlpha(0.28f));
                }

                p.FillRound(b.Box.Offset(0f, p.U(12f)).Inset(p.U(2f), 0f), radius, C.GardenShadow.WithAlpha(0.3f));
                BoxOf(p, b.Box, radius, set);
            }

            if (b.Name.Width > 0f)
            {
                TextLook onBox = TextLook.OnColor(set);
                p.Text(PlaytestText.T(buy.NameKey), b.Name.CenterX, b.Name.CenterY, NavigationSkin.Title, onBox.FillTop, b.Name.Width,
                    b.Name.Height * 0.66f / p.U(NavigationSkin.Title.Size), onBox);
            }

            Rgba ink = b.Tiles ? C.InkBrown : set.Line;
            List<(string Count, string Name, Action<Box> Icon)> items = Items(p, buy);
            for (int i = 0; i < b.Items.Count && i < items.Count; i++)
            {
                Box item = b.Items[i];
                Panel(p, item, item.Height * (b.Tiles ? OfferLook.TileRadiusShare : OfferLook.RowRadiusShare), set);
                if (b.Tiles)
                {
                    (Box icon, Box count, Box name) = OfferLook.Tile(item);
                    items[i].Icon(icon);
                    p.Text(items[i].Count, count.CenterX, count.CenterY, T.Reward, ink, count.Width, count.Height * 0.86f / p.U(T.Reward.Size), GardenLook.SignLetters(ink));
                    p.Text(items[i].Name, name.CenterX, name.CenterY, T.Count, ink, name.Width, name.Height * 0.56f / p.U(T.Count.Size), TextLook.Plain(ink));
                }
                else
                {
                    (Box icon, Box line) = OfferLook.Row(item);
                    items[i].Icon(icon);
                    p.Text(items[i].Count + " " + items[i].Name, line.CenterX, line.CenterY, T.Count, ink, line.Width,
                        item.Height * 0.4f / p.U(T.Count.Size), GardenLook.SignLetters(ink));
                }
            }

            Was(p, b.Was, buy, set, b.Tiles);
            Kit.PrimaryButton(p, b.Buy, buy.Price, () => Tap(app, buy), style: b.Tiles ? T.ButtonLarge : T.Button, decorate: b.Tiles);
            if (buy.Discount > 0)
            {
                Sticker(p, b.Sticker, buy.Discount, b.Tiles);
            }
        }

        /// <summary>A light inner panel of a box (a tile or a row): a shade under it, a pale gradient of the box's colour, a light edge.</summary>
        private static void Panel(IPainter p, Box box, float radius, ColorSet set)
        {
            p.Mark("ui.offer.panel");
            p.FillRound(box.Offset(0f, p.U(4f)), radius, set.Line.WithAlpha(0.3f));
            p.FillRoundGradient(box, radius, C.CreamFace.Mix(set.Top, 0.06f), C.CreamFace.Mix(set.Face, 0.22f));
            p.StrokeRound(box.Inset(p.U(1.5f)), Math.Max(0f, radius - p.U(1.5f)), p.U(2.5f), Rgba.White.WithAlpha(0.7f));
        }

        /// <summary>The discount sticker on a box's corner: "50%" over "OFF" (one purchase) or "−40%" (two), turned a little.</summary>
        private static void Sticker(IPainter p, Box box, int percent, bool big)
        {
            p.Mark("ui.offer.seal");
            p.PushRotate(big ? -12f : 10f, box.CenterX, box.CenterY);
            p.Picture("ui.offer.seal", box, (w, h) => UiRaster.OfferSeal(Math.Max(w, h), C.BadgeHard, C.BadgeHard.Darken(0.35f), C.CreamFace));
            TextLook letters = NavigationSkin.TitleLetters;
            if (big)
            {
                p.Text(PlaytestText.F("offer.percent", percent), box.CenterX, box.CenterY - (box.Height * 0.11f), NavigationSkin.Title, letters.FillTop,
                    box.Width * 0.7f, box.Height * 0.3f / p.U(NavigationSkin.Title.Size), letters);
                p.Text(PlaytestText.T("offer.off"), box.CenterX, box.CenterY + (box.Height * 0.17f), NavigationSkin.Title, letters.FillTop,
                    box.Width * 0.6f, box.Height * 0.2f / p.U(NavigationSkin.Title.Size), letters);
            }
            else
            {
                p.Text(PlaytestText.F("offer.minus", percent), box.CenterX, box.CenterY, NavigationSkin.Title, letters.FillTop,
                    box.Width * 0.72f, box.Height * 0.3f / p.U(NavigationSkin.Title.Size), letters);
            }

            p.PopTransform();
        }

        /// <summary>The crossed-out "was" price on the box's face, when it is worth more.</summary>
        private static void Was(IPainter p, Box box, OfferPurchase buy, ColorSet set, bool onPanel)
        {
            if (buy.WasCents <= 0)
            {
                return;
            }

            p.Mark("ui.offer.was");
            string was = OfferCatalog.PriceText(buy.WasCents);
            float scale = box.Height * 0.8f / p.U(T.Count.Size);
            p.Text(was, box.CenterX, box.CenterY, T.Count, C.CreamFace, box.Width, scale, onPanel ? GardenLook.SignLetters(C.InkBrownSoft) : TextLook.OnColor(set));
            float half = (p.MeasureText(was, T.Count) * scale / 2f) + (box.Height * 0.12f);
            p.Line(box.CenterX - half, box.CenterY + (box.Height * 0.08f), box.CenterX + half, box.CenterY - (box.Height * 0.08f), box.Height * 0.1f, C.BadgeHard);
        }

        /// <summary>A purchase's contents in order: Petals, then its boosters (Bloom Burst, Shuffle, Extra Slot, Return).</summary>
        private static List<(string Count, string Name, Action<Box> Icon)> Items(IPainter p, OfferPurchase buy)
        {
            var list = new List<(string, string, Action<Box>)>();
            if (buy.Petals > 0)
            {
                list.Add((NumberText.Group(buy.Petals), PlaytestText.T("store.shop_petals"), box => Kit.Petal(p, box)));
            }

            void Booster(int count, BoosterKind kind, string icon)
            {
                if (count > 0)
                {
                    list.Add((PlaytestText.F("offer.times", count), EndCards.BoosterName(kind), box => Kit.BoosterIcon(p, icon, box)));
                }
            }

            Booster(buy.Boosters.BloomBurst, BoosterKind.BloomBurst, "bloom_burst");
            Booster(buy.Boosters.Shuffle, BoosterKind.Shuffle, "shuffle");
            Booster(buy.Boosters.ExtraSlot, BoosterKind.ExtraSlot, "extra_slot");
            Booster(buy.Boosters.Return, BoosterKind.Return, "return");
            return list;
        }
    }
}
