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
    public static partial class OfferCards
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

            if (pack.Style != OfferStyle.Framed)
            {
                DrawStyled(p, app, since, pack);
                return;
            }

            p.Mark("ui.offer.page");
            Kit.Scrim(p, 1.5f);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            OfferPageRegions r = OfferLook.Page(safe, p.U(1f), pack.Purchases.Count);
            p.PushTransform(0f, 0f, Kit.Pop(since), r.Card.CenterX, r.Card.CenterY);
            p.Hit(r.Card, () => { });
            if (Kit.PopupBack(p, r.Card))
            {
                // The owner's frame over the scene: its thin gold inner line runs round the whole card, the scene's sides under
                // the frame, its foot melting into the panel behind the purchases (the owner, 2026-12-15).
                p.Mark("ui.offer.card");
                Scene(p, r);
                Kit.PopupRim(p, r.Card);
            }
            else
            {
                Card(p, r);
                Ground(p, r.Art, p.U(OfferLook.PanelTopRadius) * Math.Min(1f, r.Card.Width / p.U(OfferLook.MaxWidth)));
            }

            Picture(p, pack, r.Picture);
            Timer(p, r.Timer, OfferCatalog.TimeLeft(app.OfferEnds - app.LocalNow));
            for (int i = 0; i < r.Boxes.Count && i < pack.Purchases.Count; i++)
            {
                Purchase(p, app, r.Boxes[i], pack.Purchases[i], lit: r.Boxes.Count > 1 && i == r.Boxes.Count - 1);
            }

            Banner(p, r.Banner, r.Title, PlaytestText.T(pack.TitleKey));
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

            DevSwitch(p, app, safe);
        }

        /// <summary>
        /// The card without the owner's frame: the drawn orange box (<see cref="UiRaster.OfferBox"/>, its top corners rounder)
        /// round the panel, with the game's flowers (with the frame the card is <see cref="Kit.PopupBack"/>, the
        /// <see cref="Scene"/> and <see cref="Kit.PopupRim"/>).
        /// </summary>
        private static void Card(IPainter p, OfferPageRegions r)
        {
            p.Mark("ui.offer.card");
            float scale = Math.Min(1f, r.Card.Width / p.U(OfferLook.MaxWidth));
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
        private static void Banner(IPainter p, Box banner, Box titleBox, string title)
        {
            p.Mark("ui.offer.banner");
            if (Kit.OwnerPicture(p, PainterBase.DecorPrefix + OfferLook.SignPicture, banner))
            {
                ArchedText(p, title, titleBox, banner.Width * OfferLook.SignArch, NavigationSkin.TitleLetters);
                return;
            }

            Kit.WoodSign(p, titleBox.Inset(-titleBox.Width * 0.08f, 0f), title, PopupDesign.Title, SignDecor.Ivy);
        }

        /// <summary>
        /// The title along the sign's curved plank, as the owner's mockup: letter by letter on an arch whose middle stands
        /// highest, each turned to the arch, the whole fitted to <paramref name="box"/>'s width; <paramref name="arch"/> is
        /// how far the arch's ends drop at the box's edges.
        /// </summary>
        internal static void ArchedText(IPainter p, string text, Box box, float arch, TextLook look)
        {
            TypeStyle style = NavigationSkin.Title;
            float scale = box.Height * 0.86f / p.U(style.Size);
            var widths = new float[text.Length];
            float total = 0f;
            for (int i = 0; i < text.Length; i++)
            {
                widths[i] = p.MeasureText(text[i].ToString(), style) * scale;
                total += widths[i];
            }

            if (total > box.Width)
            {
                float fit = box.Width / total;
                scale *= fit;
                total = box.Width;
                for (int i = 0; i < widths.Length; i++)
                {
                    widths[i] *= fit;
                }
            }

            float half = Math.Max(1f, box.Width / 2f);
            float bend = arch / (half * half);
            float x = box.CenterX - (total / 2f);
            for (int i = 0; i < text.Length; i++)
            {
                float mid = x + (widths[i] / 2f);
                float dx = mid - box.CenterX;
                float y = box.CenterY + (bend * dx * dx) - (arch * 0.25f);
                float degrees = (float)(Math.Atan(2f * bend * dx) * 180.0 / Math.PI);
                if (!char.IsWhiteSpace(text[i]))
                {
                    p.PushRotate(degrees, mid, y);
                    p.Text(text[i].ToString(), mid, y, style, look.FillTop, widths[i] * 2f, scale, look);
                    p.PopTransform();
                }

                x += widths[i];
            }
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
        public static void Timer(IPainter p, Box box, string left, bool prefix = true, Rgba? fill = null)
        {
            p.Mark("ui.offer.timer");
            p.FillRound(box.Offset(0f, box.Height * 0.06f), box.Height / 2f, C.GardenShadow.WithAlpha(0.2f));
            p.FillRound(box, box.Height / 2f, fill ?? C.InkBrown.WithAlpha(0.88f));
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

        /// <summary>
        /// The scene inside the owner's frame (drawn under it): the owner's rays over bushes and a cream floor filling the
        /// panel from its top to the scene's foot and out under the frame's rim (its top corners the panel's), its floor
        /// melting into the panel over <see cref="OfferLook.SceneFadeShare"/> of its height, in the panel's own colour there
        /// (<c>cream.top</c> to <c>cream.face</c> down the panel), so no edge shows where the purchases begin; without the
        /// owner's scene the drawn one (<see cref="UiRaster.OfferGround"/>) over the same place.
        /// </summary>
        private static void Scene(IPainter p, OfferPageRegions r)
        {
            p.Mark("ui.offer.ground");
            PopupFrameParts parts = PopupDesign.OrangeFrame(r.Card);
            Box panel = PopupDesign.OrangePanel(r.Card, parts);
            float radius = PopupDesign.OrangePanelRadius(parts);
            Box area = new Box(panel.Left, panel.Top, panel.Right, r.Art.Bottom);
            p.PushClipRound(new Box(area.Left, area.Top, area.Right, area.Bottom + radius), radius);
            p.PushClip(area);
            string scene = PainterBase.DecorPrefix + OfferLook.ScenePicture;
            if (p.SpriteSize(scene) is (int Width, int Height) size)
            {
                float scale = Math.Max(area.Width / size.Width, area.Height / size.Height);
                float w = size.Width * scale, h = size.Height * scale;
                p.Sprite(scene, new Box(area.CenterX - (w / 2f), area.Bottom - h, area.CenterX + (w / 2f), area.Bottom));
            }
            else
            {
                p.Picture("ui.offer.ground", area, (w, h) => UiRaster.OfferGround(w, h, C.GardenGlow, C.RayLight, C.LawnLight, C.LawnDark));
            }

            p.PopClip();
            p.PopClip();

            // The floor melts into the panel: the panel's colour at the scene's foot, from clear to whole, eased.
            Rgba under = C.CreamTop.Mix(C.CreamFace, (area.Bottom - panel.Top) / Math.Max(1f, panel.Height));
            float fade = area.Height * OfferLook.SceneFadeShare;
            for (int i = 0; i < OfferLook.SceneFadeSteps; i++)
            {
                float a = i / (float)OfferLook.SceneFadeSteps, b = (i + 1) / (float)OfferLook.SceneFadeSteps;
                float top = area.Bottom - fade + (fade * a), bottom = area.Bottom - fade + (fade * b);
                p.FillRoundGradient(new Box(area.Left, top, area.Right, bottom + 1f), 0f, under.WithAlpha(OfferLook.SceneFade(a)), under.WithAlpha(OfferLook.SceneFade(b)));
            }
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
        /// and its rows on light inner panels, no name (the owner, 2026-12-12: "remove the packs' captions altogether"); each
        /// item its icon and its count, no caption; then the crossed-out price, the green price button and the discount seal
        /// (over the scene, or on the box's top-right corner).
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
