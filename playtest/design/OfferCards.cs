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
    /// after Squeeze Pop's Offer, and the owner's pictures of the same day, "use this"): the card is the owner's orange frame
    /// with its flowers (<see cref="OfferLook.FramePicture"/>) round a cream panel, its title on the owner's sign with pink
    /// ribbons, the round close over its corner, the time left, the offer's picture on the owner's scene of rays, bushes and
    /// a cream floor, the purchases (three tiles, or two coloured boxes) with the owner's red seal, and "Maybe later" as a
    /// plain label under the card; without those pictures their drawn stand-ins. The playtest has no store: a price tap says purchases are coming soon,
    /// as the Store's real-money tiles do (the game's port asks the purchase confirmation first, spec 005 FR-040, then the
    /// store).
    /// </summary>
    public static class OfferCards
    {
        /// <summary>
        /// The card's colours: the buttons' orange, saturated as the owner's mockup (the owner, 2026-12-12: "the outer card's
        /// colours must be more saturated"): its top is the orange itself, its rim lightens only a little.
        /// </summary>
        private static readonly ColorSet CardSet = new ColorSet("set.offer.card", C.ButtonOrange.Mix(C.BadgeHard, 0.12f), C.ButtonOrange, C.ButtonOrange.Mix(C.BadgeHard, 0.3f).Darken(0.12f), C.ButtonOrange.Darken(0.45f));

        /// <summary>How much lighter the card's rim is at its top (the purchase boxes take 0.42).</summary>
        private const float CardRimLight = 0.22f;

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
            Ground(p, r.Art, p.U(OfferLook.PanelTopRadius) * Math.Min(1f, r.Card.Width / p.U(OfferLook.MaxWidth)));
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
            TextLook later = NavigationSkin.TitleLetters;
            p.Text(PlaytestText.T("offer.later"), r.Later.CenterX, r.Later.CenterY, OfferLook.LaterType, later.FillTop, r.Later.Width,
                r.Later.Height * 0.62f / p.U(OfferLook.LaterType.Size), later);
            p.Hit(r.Later.Inset(-p.U(24f), -p.U(40f)), app.CardClose);

            // Home's toast lies under the scrim while this page is open: it shows over the card's foot instead.
            string? toast = app.HomeToastText;
            if (toast != null && !app.DrawingCovered)
            {
                Kit.Toast(p, new Box(safe.Left, r.Card.Bottom - p.U(140f), safe.Right, r.Card.Bottom + p.U(10f)), toast);
            }
        }

        /// <summary>
        /// The card: its shadow, the cream panel and the owner's frame over it, stretched by its middle, its corners (and
        /// the flowers at the bottom ones) scaled with the card's width; without the frame the drawn orange box
        /// (<see cref="UiRaster.OfferBox"/>, its top corners rounder) round the panel, with the game's flowers.
        /// </summary>
        private static void Card(IPainter p, OfferPageRegions r)
        {
            p.Mark("ui.offer.card");
            float scale = Math.Min(1f, r.Card.Width / p.U(OfferLook.MaxWidth));
            string frame = PainterBase.DecorPrefix + OfferLook.FramePicture;
            if (p.SpriteSize(frame) is (int Width, int Height) size)
            {
                float inner = p.U(OfferLook.PanelRadius) * scale;
                p.FillRound(r.Card.Offset(0f, p.U(16f)).Inset(p.U(12f), p.U(4f)), inner * 1.6f, C.GardenShadow.WithAlpha(0.35f));
                p.FillRoundGradient(r.Panel.Inset(-p.U(6f) * scale), inner, C.CreamTop, C.CreamFace);
                float border = OfferLook.FrameSliceY * size.Height * (r.Card.Width / size.Width);
                Kit.SlicedSprite(p, frame, r.Card, OfferLook.FrameSliceX, OfferLook.FrameSliceY, border / Math.Max(1f, r.Card.Height));
                return;
            }

            float radius = p.U(OfferLook.CardRadius) * scale;
            float top = p.U(OfferLook.CardTopRadius) * scale;
            p.FillRound(r.Card.Offset(0f, p.U(18f)).Inset(p.U(4f), 0f), radius, C.GardenShadow.WithAlpha(0.4f));
            float share = radius / Math.Max(1f, r.Card.Width), topShare = top / Math.Max(1f, r.Card.Width);
            p.Picture("ui.offer.card/" + Share(share) + "/" + Share(topShare), r.Card, (w, h) => UiRaster.OfferBox(w, h, share * w, CardSet, topShare * w, CardRimLight));
            float pr = p.U(OfferLook.PanelRadius) * scale, pt = p.U(OfferLook.PanelTopRadius) * scale;
            float ps = pr / Math.Max(1f, r.Panel.Width), pts = pt / Math.Max(1f, r.Panel.Width);
            p.Picture("ui.offer.card.panel/" + Share(ps) + "/" + Share(pts), r.Panel, (w, h) => UiRaster.OfferPanel(w, h, pts * w, ps * w, C.CreamTop, C.CreamFace, CardSet.Line));
            float side = p.U(150f);
            Kit.CornerFlowers(p, CardLook.CornerBox(r.Card, Corner.BottomLeft, side), Corner.BottomLeft);
            Kit.CornerFlowers(p, CardLook.CornerBox(r.Card, Corner.BottomRight, side), Corner.BottomRight);
        }

        /// <summary>
        /// The title over the card's top edge on the owner's sign (the wooden plank with pink ribbons, leaves and flowers),
        /// in the popups' title letters; without it on the game's own wooden title sign (<c>Kit.WoodSign</c>).
        /// </summary>
        private static void Banner(IPainter p, OfferPageRegions r, string title)
        {
            p.Mark("ui.offer.banner");
            if (Kit.OwnerPicture(p, PainterBase.DecorPrefix + OfferLook.SignPicture, r.Banner))
            {
                TextLook look = NavigationSkin.TitleLetters;
                p.Text(title, r.Title.CenterX, r.Title.CenterY, NavigationSkin.Title, look.FillTop, r.Title.Width,
                    r.Title.Height * 0.86f / p.U(NavigationSkin.Title.Size), look);
                return;
            }

            Kit.WoodSign(p, r.Title.Inset(-r.Title.Width * 0.08f, 0f), title, PopupDesign.Title, SignDecor.Ivy);
        }

        private static string Share(float share) => share.ToString("0.###", CultureInfo.InvariantCulture);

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
            p.Text(prefix ? PlaytestText.F("offer.ends_in", left) : left, text.CenterX, text.CenterY, OfferLook.TimerType, C.CreamTop, text.Width,
                box.Height * 0.56f / p.U(OfferLook.TimerType.Size), TextLook.Plain(C.CreamTop));
        }

        /// <summary>
        /// The scene the picture stands on: the owner's rays over bushes and a cream floor, covering the panel's top (its top
        /// corners the panel's) and fading into the panel at its foot; without it the drawn rays and garden hills.
        /// </summary>
        private static void Ground(IPainter p, Box art, float radius)
        {
            p.Mark("ui.offer.ground");
            string scene = PainterBase.DecorPrefix + OfferLook.ScenePicture;
            if (p.SpriteSize(scene) is (int Width, int Height) size)
            {
                float scale = Math.Max(art.Width / size.Width, art.Height / size.Height);
                float w = size.Width * scale, h = size.Height * scale;
                p.PushClipRound(new Box(art.Left, art.Top, art.Right, art.Bottom + radius), radius);
                p.PushClip(art);
                p.Sprite(scene, new Box(art.CenterX - (w / 2f), art.Bottom - h, art.CenterX + (w / 2f), art.Bottom));
                p.PopClip();
                p.PopClip();
                float fade = art.Height * 0.12f;
                p.FillRoundGradient(new Box(art.Left, art.Bottom - fade, art.Right, art.Bottom + 1f), 0f, C.CreamFace.WithAlpha(0f), C.CreamFace);
                return;
            }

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
        /// its name on a ribbon across its top and its rows on light inner panels; each item its icon and its count, no name
        /// (the owner, 2026-12-12); then the crossed-out price, the green price button and the discount (the seal over the
        /// scene, or a pill at the ribbon's right end).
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

            if (b.Ribbon.Width > 0f)
            {
                // The name on the ribbon across the box's top, the discount in a pill at its right end (the owner's mockup).
                p.Mark("ui.offer.ribbon");
                Box ribbon = b.Ribbon;
                p.Picture("ui.offer.ribbon/" + set.Name, ribbon, (w, h) => UiRaster.OfferRibbon(w, h, set));
                TextLook onRibbon = TextLook.OnColor(set);
                p.Text(PlaytestText.T(buy.NameKey), b.Name.CenterX, b.Name.CenterY, NavigationSkin.Title, onRibbon.FillTop, b.Name.Width,
                    b.Name.Height * 0.86f / p.U(NavigationSkin.Title.Size), onRibbon);
            }

            TextLook count = NavigationSkin.TitleLetters;
            List<(string Count, string Name, Action<Box> Icon)> items = Items(p, buy);
            for (int i = 0; i < b.Items.Count && i < items.Count; i++)
            {
                Box item = b.Items[i];
                Panel(p, item, item.Height * (b.Tiles ? OfferLook.TileRadiusShare : OfferLook.RowRadiusShare), set);
                if (b.Tiles)
                {
                    (Box icon, Box amount) = OfferLook.Tile(item);
                    items[i].Icon(icon);
                    p.Text(items[i].Count, amount.CenterX, amount.CenterY, OfferLook.CountType, count.FillTop, amount.Width, amount.Height * 0.86f / p.U(OfferLook.CountType.Size), count);
                }
                else
                {
                    (Box icon, Box line) = OfferLook.Row(item);
                    items[i].Icon(icon);
                    p.Text(items[i].Count, line.CenterX, line.CenterY, OfferLook.RowType, count.FillTop, line.Width,
                        item.Height * 0.66f / p.U(OfferLook.RowType.Size), count);
                }
            }

            Was(p, b.Was, buy, set, b.Tiles);
            Kit.PrimaryButton(p, b.Buy, buy.Price, () => Tap(app, buy), style: b.Tiles ? T.ButtonLarge : T.Button, decorate: b.Tiles);
            if (buy.Discount > 0)
            {
                if (b.Tiles)
                {
                    Sticker(p, b.Sticker, buy.Discount, true);
                }
                else
                {
                    Pill(p, b.Sticker, buy.Discount);
                }
            }
        }

        /// <summary>The discount pill at a ribbon's right end: "−40%" in the title's letters on the close's red in a gold rim, a gloss along its top.</summary>
        private static void Pill(IPainter p, Box box, int percent)
        {
            p.Mark("ui.offer.seal");
            float r = box.Height / 2f, rim = box.Height * 0.11f;
            p.FillRound(box.Offset(0f, box.Height * 0.08f), r, C.GardenShadow.WithAlpha(0.3f));
            p.FillRound(box, r, C.MedalGold.Darken(0.3f));
            p.FillRoundGradient(box.Inset(box.Height * 0.03f), r, C.MedalGold.Lighten(0.25f), C.MedalGold);
            Box face = box.Inset(rim);
            p.FillRoundGradient(face, face.Height / 2f, C.CloseFace.Lighten(0.12f), C.CloseFace.Darken(0.14f));
            Box gloss = new Box(face.Left + (face.Height * 0.4f), face.Top + (face.Height * 0.1f), face.Right - (face.Height * 0.4f), face.Top + (face.Height * 0.42f));
            p.FillRound(gloss, gloss.Height / 2f, Rgba.White.WithAlpha(0.28f));
            TextLook letters = NavigationSkin.TitleLetters;
            p.Text(PlaytestText.F("offer.minus", percent), face.CenterX, face.CenterY, NavigationSkin.Title, letters.FillTop,
                face.Width * 0.9f, face.Height * 0.78f / p.U(NavigationSkin.Title.Size), letters);
        }

        /// <summary>A light inner panel of a box (a tile or a row): a shade under it, a pale gradient of the box's colour, a light edge.</summary>
        private static void Panel(IPainter p, Box box, float radius, ColorSet set)
        {
            p.Mark("ui.offer.panel");
            p.FillRound(box.Offset(0f, p.U(4f)), radius, set.Line.WithAlpha(0.3f));
            p.FillRoundGradient(box, radius, C.CreamFace.Mix(set.Top, 0.06f), C.CreamFace.Mix(set.Face, 0.22f));
            p.StrokeRound(box.Inset(p.U(1.5f)), Math.Max(0f, radius - p.U(1.5f)), p.U(2.5f), Rgba.White.WithAlpha(0.7f));
        }

        /// <summary>The discount seal (the owner's red seal) on a box's corner: "50%" over "OFF" (one purchase) or "−40%" (two), turned a little.</summary>
        private static void Sticker(IPainter p, Box box, int percent, bool big)
        {
            p.Mark("ui.offer.seal");
            p.PushRotate(big ? -12f : 10f, box.CenterX, box.CenterY);
            if (!Kit.OwnerPicture(p, PainterBase.DecorPrefix + OfferLook.SealPicture, box))
            {
                p.Picture("ui.offer.seal", box, (w, h) => UiRaster.OfferSeal(Math.Max(w, h), C.BadgeHard, C.BadgeHard.Darken(0.35f), C.CreamFace));
            }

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
            float scale = box.Height * 0.86f / p.U(OfferLook.WasType.Size);
            p.Text(was, box.CenterX, box.CenterY, OfferLook.WasType, C.InkBrown, box.Width, scale, TextLook.Plain(C.InkBrown));
            float half = (p.MeasureText(was, OfferLook.WasType) * scale / 2f) + (box.Height * 0.12f);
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
