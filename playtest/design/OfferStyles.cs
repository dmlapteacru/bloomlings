using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The offer popup's other looks (<see cref="OfferStyle"/>, <see cref="OfferStyleLook"/>; the owner's word of 2026-12-15,
    /// after Squeeze Pop's sale popups: "a few more kinds of popups, so we can later choose among them by the goal"): the
    /// picture over the whole card with the purchases on half-transparent panels, in the owner's orange frame with the
    /// wooden sign or in a thin cream rim with a logo; and no outer card, only the logo, the picture and each purchase's own
    /// small orange card. One purchase or two in each. The playtest's switch under the popup turns through the looks.
    /// </summary>
    public static partial class OfferCards
    {
        /// <summary>The counts and the crossed-out price over a picture: white letters in a navy outline.</summary>
        private static TextLook OnGlass => NavigationSkin.TabLetters;

        private static void DrawStyled(IPainter p, DesignApp app, float since, OfferPack pack)
        {
            p.Mark("ui.offer.page");
            bool frameless = pack.Style == OfferStyle.Frameless;
            Kit.Scrim(p, frameless ? 1.9f : 1.5f);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            string left = OfferCatalog.TimeLeft(app.OfferEnds - app.LocalNow);
            if (frameless)
            {
                Frameless(p, app, since, pack, safe, left);
            }
            else
            {
                Full(p, app, since, pack, safe, left);
            }

            string? toast = app.HomeToastText;
            if (toast != null && !app.DrawingCovered)
            {
                Kit.Toast(p, new Box(safe.Left, safe.Bottom - p.U(260f), safe.Right, safe.Bottom - p.U(120f)), toast);
            }

            DevSwitch(p, app, safe);
        }

        /// <summary>
        /// The whole-picture popup: the scene over the whole card under its rim (the owner's orange frame, or the thin cream
        /// rim), the offer's figure, the purchases on half-transparent panels, the title on the wooden sign or as a logo, the
        /// round close, the time left under the card.
        /// </summary>
        private static void Full(IPainter p, DesignApp app, float since, OfferPack pack, Box safe, string left)
        {
            bool light = pack.Style == OfferStyle.FullArtLight;
            OfferFullRegions r = OfferStyleLook.Full(safe, p.U(1f), pack.Purchases.Count, light);
            float k = r.Card.Width / p.U(OfferStyleLook.FullWidth);
            p.PushTransform(0f, 0f, Kit.Pop(since), r.Card.CenterX, r.Card.CenterY);
            p.Hit(r.Card, () => { });
            p.Mark("ui.offer.card");
            float radius;
            if (light)
            {
                radius = p.U(OfferStyleLook.LightRadius) * k;
                p.FillRound(r.Card.Offset(0f, p.U(16f)).Inset(p.U(10f), p.U(4f)), radius, C.GardenShadow.WithAlpha(0.35f));
                FullScene(p, pack, r.Card, radius);
                LightRim(p, r.Card, radius, p.U(OfferStyleLook.LightRim) * k);
            }
            else if (Kit.PopupBack(p, r.Card))
            {
                PopupFrameParts parts = PopupDesign.OrangeFrame(r.Card);
                FullScene(p, pack, PopupDesign.OrangePanel(r.Card, parts), PopupDesign.OrangePanelRadius(parts));
                Kit.PopupRim(p, r.Card);
            }
            else
            {
                FullScene(p, pack, r.Inner, p.U(OfferLook.PanelRadius) * k);
            }

            Picture(p, pack, r.Picture);
            for (int i = 0; i < r.Deals.Count && i < pack.Purchases.Count; i++)
            {
                GlassDeal(p, app, r.Deals[i], pack.Purchases[i], k, single: r.Deals.Count == 1);
            }

            if (light)
            {
                Logo(p, r.Logo, PlaytestText.T(pack.TitleKey));
            }
            else
            {
                Banner(p, r.Banner, r.Title, PlaytestText.T(pack.TitleKey));
            }

            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", app.CardClose);
            p.PopTransform();
            Timer(p, r.Timer, left);
        }

        /// <summary>
        /// The offer's scene over <paramref name="box"/> (its corners <paramref name="radius"/>), covering it: the offer's own
        /// whole picture (<see cref="OfferPack.Scene"/>), else the rays' scene, else the drawn one.
        /// </summary>
        private static void FullScene(IPainter p, OfferPack pack, Box box, float radius)
        {
            p.Mark("ui.offer.scene");
            p.PushClipRound(box, radius);
            string scene = pack.Scene ?? PainterBase.DecorPrefix + OfferLook.ScenePicture;
            if (p.SpriteSize(scene) is (int Width, int Height) size)
            {
                float scale = Math.Max(box.Width / size.Width, box.Height / size.Height);
                float w = size.Width * scale, h = size.Height * scale;
                p.Sprite(scene, new Box(box.CenterX - (w / 2f), box.Bottom - h, box.CenterX + (w / 2f), box.Bottom));
            }
            else
            {
                p.Picture("ui.offer.ground", box, (w, h) => UiRaster.OfferGround(w, h, C.GardenGlow, C.RayLight, C.LawnLight, C.LawnDark));
            }

            p.PopClip();
        }

        /// <summary>The thin cream rim round a whole-picture card: its face, a warm shade along its inner edge, a dark edge outside.</summary>
        private static void LightRim(IPainter p, Box card, float radius, float rim)
        {
            p.Mark("ui.offer.rim");
            p.StrokeRound(card.Inset(rim / 2f), Math.Max(0f, radius - (rim / 2f)), rim, C.OfferRimLight);
            p.StrokeRound(card.Inset(rim - (rim * 0.12f)), Math.Max(0f, radius - rim), rim * 0.24f, C.OfferRimShade);
            p.StrokeRound(card.Inset(rim * 0.06f), radius, rim * 0.14f, C.OfferRimEdge.WithAlpha(0.7f));
            p.StrokeRound(card.Inset(rim * 0.3f), Math.Max(0f, radius - (rim * 0.3f)), rim * 0.16f, C.CreamTop.WithAlpha(0.9f));
        }

        /// <summary>
        /// One purchase on a half-transparent panel over the picture: the panel, the coins' heap with its count over its
        /// foot, the other items in a grid, the crossed-out price, the price button and the seal.
        /// </summary>
        private static void GlassDeal(IPainter p, DesignApp app, OfferDealRegions d, OfferPurchase buy, float k, bool single)
        {
            p.Mark("ui.offer.glass");
            float radius = p.U(OfferStyleLook.GlassRadius) * k;
            // One translucent fill (a gradient's own alpha would be taken twice by the painters), then a sheen down from its top.
            p.FillRound(d.Panel, radius, C.OfferGlass);
            p.FillRoundGradient(new Box(d.Panel.Left, d.Panel.Top, d.Panel.Right, d.Panel.Top + (d.Panel.Height * 0.35f)), radius, C.OfferGlassTop, C.OfferGlassTop.WithAlpha(0f));
            p.StrokeRound(d.Panel.Inset(p.U(OfferStyleLook.GlassLine) * k / 2f), radius, p.U(OfferStyleLook.GlassLine) * k, C.OfferGlassLine);
            Contents(p, d, buy, OnGlass, single ? 0.92f : 0.95f);
            WasOn(p, d.Was, buy, OnGlass);
            Kit.PrimaryButton(p, d.Buy, buy.Price, () => Tap(app, buy), style: single ? T.ButtonLarge : T.Button, decorate: single);
            if (buy.Discount > 0)
            {
                Sticker(p, d.Seal, buy.Discount, single);
            }
        }

        /// <summary>
        /// A purchase's contents: the coins' heap (the owner's coin pack picture that fits the amount) with its count over its
        /// foot, then the boosters in a grid, each its icon and "×N" in <paramref name="letters"/>.
        /// </summary>
        private static void Contents(IPainter p, OfferDealRegions d, OfferPurchase buy, TextLook letters, float cellShare)
        {
            if (buy.Petals > 0)
            {
                p.Mark("ui.offer.lead");
                string heap = ShopBodyDesign.CoinPack(OfferStyleLook.CoinPicture(buy.Petals));
                if (p.SpriteSize(heap) is (int Width, int Height) size)
                {
                    float scale = Math.Min(d.Lead.Width / size.Width, d.Lead.Height / size.Height);
                    float w = size.Width * scale, h = size.Height * scale;
                    p.Sprite(heap, new Box(d.Lead.CenterX - (w / 2f), d.Lead.CenterY - (h / 2f), d.Lead.CenterX + (w / 2f), d.Lead.CenterY + (h / 2f)));
                }
                else
                {
                    float side = Math.Min(d.Lead.Width, d.Lead.Height) * 0.8f;
                    Kit.Petal(p, Box.FromCenter(d.Lead.CenterX, d.Lead.CenterY, side, side));
                }

                p.Text(NumberText.Group(buy.Petals), d.LeadCount.CenterX, d.LeadCount.CenterY, OfferLook.CountType, letters.FillTop, d.LeadCount.Width,
                    d.LeadCount.Height * 0.8f / p.U(OfferLook.CountType.Size), letters);
            }

            var extras = new List<(int Count, string Icon)>();
            void Add(int count, string icon)
            {
                if (count > 0)
                {
                    extras.Add((count, icon));
                }
            }

            Add(buy.Boosters.BloomBurst, "bloom_burst");
            Add(buy.Boosters.Shuffle, "shuffle");
            Add(buy.Boosters.ExtraSlot, "extra_slot");
            Add(buy.Boosters.Return, "return");
            IReadOnlyList<Box> cells = OfferStyleLook.Grid(d.Extras, extras.Count, Math.Min(d.Extras.Width, d.Extras.Height) * cellShare);
            for (int i = 0; i < cells.Count; i++)
            {
                p.Mark("ui.offer.extra");
                (Box icon, Box count) = OfferStyleLook.Extra(cells[i]);
                Kit.BoosterIcon(p, extras[i].Icon, icon);
                p.Text(PlaytestText.F("offer.times", extras[i].Count), count.CenterX, count.CenterY, OfferLook.RowType, letters.FillTop, count.Width,
                    count.Height * 0.78f / p.U(OfferLook.RowType.Size), letters);
            }
        }

        /// <summary>The crossed-out price in <paramref name="letters"/>, struck through in red, when the contents are worth more.</summary>
        private static void WasOn(IPainter p, Box box, OfferPurchase buy, TextLook letters)
        {
            if (buy.WasCents <= 0)
            {
                return;
            }

            p.Mark("ui.offer.was");
            string was = OfferCatalog.PriceText(buy.WasCents);
            float scale = box.Height * 0.84f / p.U(OfferLook.WasType.Size);
            p.Text(was, box.CenterX, box.CenterY, OfferLook.WasType, letters.FillTop, box.Width, scale, letters);
            float half = (p.MeasureText(was, OfferLook.WasType) * scale / 2f) + (box.Height * 0.12f);
            p.Line(box.CenterX - half, box.CenterY + (box.Height * 0.08f), box.CenterX + half, box.CenterY - (box.Height * 0.08f), box.Height * 0.1f, C.BadgeHard);
        }

        /// <summary>
        /// The popup without an outer card: the time left, the logo, the offer's figure, each purchase its own small orange
        /// card (the owner's frame round a cream panel, a light well holding its items) and "Maybe later" under them.
        /// </summary>
        private static void Frameless(IPainter p, DesignApp app, float since, OfferPack pack, Box safe, string left)
        {
            OfferFramelessRegions r = OfferStyleLook.Frameless(safe, p.U(1f), pack.Purchases.Count);
            bool single = r.Deals.Count == 1;
            float k = single ? (r.Deals[0].Panel.Width / p.U(OfferStyleLook.FramelessWidth)) : ((r.Deals[1].Panel.Right - r.Deals[0].Panel.Left) / p.U(OfferStyleLook.FramelessPairWidth));
            Box all = new Box(r.Deals[0].Panel.Left, r.Timer.Top, r.Deals[r.Deals.Count - 1].Panel.Right, r.Deals[0].Panel.Bottom);
            p.PushTransform(0f, 0f, Kit.Pop(since), all.CenterX, all.CenterY);
            Timer(p, r.Timer, left);
            if (!single)
            {
                Picture(p, pack, r.Picture);
            }

            for (int i = 0; i < r.Deals.Count && i < pack.Purchases.Count; i++)
            {
                DealCard(p, app, r.Deals[i], pack.Purchases[i], k, single);
            }

            if (single)
            {
                Picture(p, pack, r.Picture);
            }

            Logo(p, r.Logo, PlaytestText.T(pack.TitleKey));
            p.PopTransform();

            p.Mark("ui.offer.later");
            TextLook later = NavigationSkin.TitleLetters;
            p.Text(PlaytestText.T("offer.later"), r.Later.CenterX, r.Later.CenterY, OfferLook.LaterType, later.FillTop, r.Later.Width,
                r.Later.Height * 0.62f / p.U(OfferLook.LaterType.Size), later);
            // Its tap reaches a little round the label, never into the cards over it.
            p.Hit(Box.FromCenter(r.Later.CenterX, r.Later.CenterY, r.Later.Width + p.U(48f), Math.Max(r.Later.Height + p.U(40f), p.U(DesignTokens.Size.TouchMin))), app.CardClose);
        }

        /// <summary>One purchase's own card: the owner's orange frame round a cream panel, a light well under its items, the price and the seal at the button's right end.</summary>
        private static void DealCard(IPainter p, DesignApp app, OfferDealRegions d, OfferPurchase buy, float k, bool single)
        {
            p.Mark("ui.offer.deal");
            p.Hit(d.Panel, () => { });
            Kit.PopupFrame(p, d.Panel);
            Box well = single
                ? new Box(d.Lead.Left - p.U(12f) * k, d.Lead.Top - p.U(10f) * k, d.Extras.Right + p.U(16f) * k, d.Extras.Bottom + p.U(16f) * k)
                : new Box(d.Extras.Left, d.Extras.Top - p.U(4f) * k, d.Extras.Right, d.Extras.Bottom);
            float wellRadius = Math.Min(well.Height, well.Width) * 0.16f;
            p.FillRoundGradient(well, wellRadius, C.CreamFace.Mix(C.ButtonOrange, 0.16f), C.CreamFace.Mix(C.ButtonOrange, 0.1f));
            p.StrokeRound(well.Inset(p.U(1.5f)), Math.Max(0f, wellRadius - p.U(1.5f)), p.U(2.5f), C.CreamTop.WithAlpha(0.8f));
            Contents(p, d, buy, NavigationSkin.TitleLetters, single ? 0.86f : 0.95f);
            WasOn(p, d.Was, buy, TextLook.Plain(C.InkBrown));
            Kit.PrimaryButton(p, d.Buy, buy.Price, () => Tap(app, buy), style: single ? T.ButtonLarge : T.Button, decorate: single);
            if (buy.Discount > 0)
            {
                Sticker(p, d.Seal, buy.Discount, true);
            }
        }

        /// <summary>
        /// The offer's title as a logo: its first word in gold over the rest in sky blue (each lighter at the top), chunky
        /// letters in a thick navy outline, leaning a little.
        /// </summary>
        private static void Logo(IPainter p, Box box, string title)
        {
            p.Mark("ui.offer.logo");
            (string first, string second) = OfferStyleLook.LogoLines(title);
            TypeStyle style = NavigationSkin.Title;
            var gold = new TextLook(C.OfferLogoGoldTop, C.OfferLogoGold, C.OfferLogoOutline, 0.11f, 0.07f, 0.3f);
            var blue = new TextLook(C.OfferLogoBlueTop, C.OfferLogoBlue, C.OfferLogoOutline, 0.11f, 0.07f, 0.3f);
            p.PushRotate(OfferStyleLook.LogoTilt, box.CenterX, box.CenterY);
            if (second.Length == 0)
            {
                p.Text(first, box.CenterX, box.CenterY, style, gold.FillTop, box.Width, box.Height * 0.7f / p.U(style.Size), gold);
            }
            else
            {
                float h1 = box.Height * OfferStyleLook.LogoFirstShare, h2 = box.Height - h1;
                p.Text(first, box.CenterX, box.Top + (h1 * 0.55f), style, gold.FillTop, box.Width, h1 * 0.82f / p.U(style.Size), gold);
                p.Text(second, box.CenterX, box.Top + h1 + (h2 * 0.42f), style, blue.FillTop, box.Width, h2 * 0.86f / p.U(style.Size), blue);
            }

            p.PopTransform();
        }

        /// <summary>
        /// The playtest's switch under the popup (not the game's): the look's number and name, a tap turning to the next of
        /// both offers in every look (<see cref="OfferCatalog.Styles"/>), so the owner compares them on the phone.
        /// </summary>
        /// <summary>The playtest's look switch: a pill at the safe area's foot, a touch target tall.</summary>
        public static Box DevSwitchBox(IPainter p, Box safe)
        {
            float h = p.U(DesignTokens.Size.TouchMin);
            return Box.FromCenter(safe.CenterX, safe.Bottom - (h / 2f) - p.U(8f), p.U(600f), h);
        }

        private static void DevSwitch(IPainter p, DesignApp app, Box safe)
        {
            if (!app.OfferLookSwitch)
            {
                return;
            }

            p.Mark("ui.dev.offer_look");
            int count = OfferCatalog.Styles.Count * OfferCatalog.Packs.Count;
            Box pill = DevSwitchBox(p, safe);
            Kit.RaisedRow(p, pill, pill.Height / 2f);
            string name = app.OfferShown?.Style switch
            {
                OfferStyle.FullArt => PlaytestText.T("dev.offer_look.fullart"),
                OfferStyle.FullArtLight => PlaytestText.T("dev.offer_look.fullartlight"),
                OfferStyle.Frameless => PlaytestText.T("dev.offer_look.frameless"),
                _ => PlaytestText.T("dev.offer_look.framed"),
            };
            string label = PlaytestText.F("dev.offer_look", app.OfferLookIndex + 1, count, name);
            p.Text(label, pill.CenterX, pill.CenterY - (pill.Height * 0.03f), T.ButtonSecondary, C.InkBrown, pill.Width * 0.9f, 0.8f, TextLook.Plain(C.InkBrown));
            p.Hit(pill, app.NextOfferLook);
        }
    }
}
