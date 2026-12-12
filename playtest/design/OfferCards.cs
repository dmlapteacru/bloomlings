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
    /// after Squeeze Pop's Offer, and the owner's word of the same day: "the cards must not be wooden, rather like Squeeze
    /// Pop's"): the whole page over an even scrim with no card frame, the close at the top right, the title, the time left,
    /// the owner's picture on the sun's rays standing on the purchases, each purchase a volumetric box in its own colours
    /// (<see cref="UiRaster.OfferBox"/>) with its discount sticker, and "Maybe later" as a plain label. The playtest has no
    /// store: a price tap says purchases are coming soon, as the Store's real-money tiles do (the game's port asks the
    /// purchase confirmation first, spec 005 FR-040, then the store).
    /// </summary>
    public static class OfferCards
    {
        /// <summary>The page's scrim, as a multiple of a card's: darker, as the page has no frame of its own.</summary>
        public const float ScrimAlpha = 1.8f;

        public static void Draw(IPainter p, DesignApp app, float since)
        {
            OfferPack? pack = app.OfferShown;
            if (pack == null)
            {
                return;
            }

            p.Mark("ui.offer.page");
            Kit.Scrim(p, ScrimAlpha);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            OfferPageRegions r = OfferLook.Page(safe, p.U(1f), pack.Purchases.Count);
            p.PushTransform(0f, 0f, Kit.Pop(since), safe.CenterX, r.Art.CenterY);
            Ground(p, r.Art);
            Picture(p, pack, r.Picture);
            TextLook letters = NavigationSkin.TitleLetters;
            p.Text(PlaytestText.T(pack.TitleKey), r.Title.CenterX, r.Title.CenterY, NavigationSkin.Title, letters.FillTop, r.Title.Width,
                r.Title.Height * 0.72f / p.U(NavigationSkin.Title.Size), letters);
            Timer(p, r.Timer, OfferCatalog.TimeLeft(app.OfferEnds - app.LocalNow));
            for (int i = 0; i < r.Boxes.Count && i < pack.Purchases.Count; i++)
            {
                Purchase(p, app, r.Boxes[i], pack.Purchases[i], lit: r.Boxes.Count > 1 && i == r.Boxes.Count - 1);
            }

            p.PopTransform();

            // "Maybe later": a plain label, not a button (as Squeeze Pop's); it closes the page, as the close and Back do.
            p.Mark("ui.offer.later");
            p.Text(PlaytestText.T("offer.later"), r.Later.CenterX, r.Later.CenterY, T.Button, C.CreamFace, r.Later.Width,
                r.Later.Height * 0.5f / p.U(T.Button.Size), TextLook.Plain(C.CreamFace));
            p.Hit(r.Later.Inset(-p.U(24f), -p.U(40f)), app.CardClose);
            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", app.CardClose);

            // Home's toast lies under the scrim while this page is open: it shows over the page's foot instead.
            string? toast = app.HomeToastText;
            if (toast != null && !app.DrawingCovered)
            {
                Kit.Toast(p, new Box(safe.Left, r.Later.Bottom, safe.Right, Math.Min(safe.Bottom, r.Later.Bottom + p.U(150f))), toast);
            }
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

        /// <summary>The sun's rays behind the picture (no garden: the picture stands on its purchases).</summary>
        private static void Ground(IPainter p, Box art)
        {
            p.Mark("ui.offer.ground");
            p.Picture("ui.offer.ground/rays", art, (w, h) => UiRaster.OfferGround(w, h, C.GardenGlow, C.RayLight, C.LawnLight, C.LawnDark, hills: false));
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
        /// One purchase's box: its shadow (and, for the bigger of two, a soft glow behind it), the box, its name over its
        /// top, its tiles or rows on light inner panels, the crossed-out price, the green price button and the discount
        /// sticker on its corner.
        /// </summary>
        private static void Purchase(IPainter p, DesignApp app, OfferBoxRegions b, OfferPurchase buy, bool lit)
        {
            p.Mark("ui.offer.box");
            ColorSet set = buy.Tint == OfferTint.Blue ? GardenLook.Blue : GardenLook.Purple;
            float radius = p.U(OfferLook.BoxRadius);
            if (lit)
            {
                Rgba glow = set.Top.Lighten(0.5f);
                p.FillRound(b.Box.Inset(-p.U(26f)), radius + p.U(26f), glow.WithAlpha(0.16f));
                p.FillRound(b.Box.Inset(-p.U(12f)), radius + p.U(12f), glow.WithAlpha(0.22f));
            }

            p.FillRound(b.Box.Offset(0f, p.U(14f)).Inset(p.U(2f), 0f), radius, C.GardenShadow.WithAlpha(0.35f));
            float share = radius / Math.Max(1f, b.Box.Width);
            p.Picture("ui.offer.box/" + set.Name + "/" + share.ToString("0.###", CultureInfo.InvariantCulture), b.Box, (w, h) => UiRaster.OfferBox(w, h, share * w, set));

            if (b.Name.Width > 0f)
            {
                TextLook onBox = TextLook.OnColor(set);
                p.Text(PlaytestText.T(buy.NameKey), b.Name.CenterX, b.Name.CenterY, NavigationSkin.Title, onBox.FillTop, b.Name.Width,
                    b.Name.Height * 0.66f / p.U(NavigationSkin.Title.Size), onBox);
            }

            Rgba ink = set.Line;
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

            Was(p, b.Was, buy, set);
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
        private static void Was(IPainter p, Box box, OfferPurchase buy, ColorSet set)
        {
            if (buy.WasCents <= 0)
            {
                return;
            }

            p.Mark("ui.offer.was");
            string was = OfferCatalog.PriceText(buy.WasCents);
            float scale = box.Height * 0.8f / p.U(T.Count.Size);
            p.Text(was, box.CenterX, box.CenterY, T.Count, C.CreamFace, box.Width, scale, TextLook.OnColor(set));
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
