using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The design lab's second round of shop cards (the owner's word of 2026-12-14 on round one: "the cards are dry too",
    /// "even our current one came out better"): frames 411–415, the Store's six coin packs in a 2 × 3 grid on the real
    /// Store page (its background, header, Coins and bottom menu), each frame one rich card style built from the owner's
    /// pictures (the offer frame, sign, scene and seal, the flowers, the ivy, the leafy branch, the green pill, the
    /// flowered plank, the coin packs) and the lab's own rasters (<c>UiRaster.Lab2Cards*</c>): 1 a garden offer, 2 a wooden
    /// crate, 3 a jewel box, 4 candy, 5 sky. Preview only: the owner picks.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> Lab2Cards(ContentSet content)
        {
            for (int v = 0; v < Lab2CardsLab.Styles.Length; v++)
            {
                int style = v;
                yield return new Fixture(411 + v, "lab2-card-" + (v + 1), "Design lab 2: shop cards, style " + (v + 1) + " (" + Lab2CardsLab.Styles[v] + ")",
                    (p, data) => Lab2CardsLab.Page(p, style));
            }
        }
    }

    /// <summary>The second lab's shop cards (see <see cref="Fixtures.Lab2Cards"/>).</summary>
    internal static class Lab2CardsLab
    {
        public static readonly string[] Styles = { "Garden offer", "Wooden crate", "Jewel box", "Candy shop", "Sunny sky" };

        private static readonly (int Coins, string Price, int Value)[] Packs =
        {
            (1200, "$1.99", 0), (5500, "$7.99", 0), (12000, "$14.99", 16), (27500, "$29.99", 14), (58000, "$54.99", 15), (120000, "$99.99", 13),
        };

        private static string? BannerOf(int index) => index == 5 ? "BEST VALUE" : index == 2 ? "POPULAR" : null;

        private static TypeStyle AmountType => ShopBodyDesign.Amount;
        private static TypeStyle PriceType => ShopBodyDesign.Price;
        private static TypeStyle BadgeType => ShopBodyDesign.Badge;

        private static Rgba H(string hex) => Rgba.FromHex(hex);

        // ---- The page ----

        public static void Page(SkiaPainter p, int style)
        {
            ReferenceStoreRegions r = ScreenLayout.ReferenceStore(p.Width, p.Height, p.Insets, hasCosmetics: true);
            ShopBodyPainter.Background(p);
            Box area = ShopBodyDesign.Bounds(r);
            StyleStrip(p, r.Tabs, style);

            float u = r.W;
            // What each style puts above a card's top edge and below its bottom edge.
            float over = style switch { 0 => u * 0.07f, 1 => u * 0.068f, 2 => u * 0.03f, 4 => u * 0.04f, _ => u * 0.012f };
            float hang = style switch { 1 => u * 0.06f, 4 => u * 0.025f, _ => u * 0.008f };
            float gapX = u * 0.04f, gapY = u * 0.02f + over + hang;
            float top = area.Top + over;
            float w = (area.Width - gapX) / 2f;
            float h = (area.Bottom - hang - top - (gapY * 2f)) / 3f;
            for (int i = 0; i < Packs.Length; i++)
            {
                int column = i % 2, row = i / 2;
                float left = area.Left + (column * (w + gapX));
                float t = top + (row * (h + gapY));
                var card = new Box(left, t, left + w, t + h);
                switch (style)
                {
                    case 0: Garden(p, card, i); break;
                    case 1: Crate(p, card, i); break;
                    case 2: Jewel(p, card, i); break;
                    case 3: Candy(p, card, i); break;
                    default: Sky(p, card, i); break;
                }
            }

            Kit.BottomNav(p, HomeScreen.Nav(p, NavPlace.Shop), HomeLook.All, _ => { });
            Kit.PageHeader(p, r.Header, "Shop", () => { }, 1240, () => { });
        }

        /// <summary>The variant's strip in the tabs' place: its number on a dark disc and its name, on the owner's cream pill.</summary>
        private static void StyleStrip(IPainter p, Box tabs, int style)
        {
            Box strip = Kit.Skin(p, SkinSlices.PillCream, tabs);
            float size = tabs.Height * 1.08f;
            float cx = tabs.Left + (size * 0.42f), cy = tabs.CenterY;
            p.FillRound(Box.FromCenter(cx, cy + (size * 0.06f), size, size), size / 2f, H("#000000").WithAlpha(0.3f));
            p.FillRound(Box.FromCenter(cx, cy, size, size), size / 2f, H("#3B2414"));
            p.StrokeCircle(cx, cy, (size / 2f) - p.U(3f), p.U(5f), H("#FFE8B0"));
            Label(p, (style + 1).ToString(), Box.FromCenter(cx, cy, size, size), AmountType, ShopBodyDesign.Letters, 0.62f);
            var name = new Box(tabs.Left + size, strip.Top, strip.Right, strip.Bottom);
            Label(p, "Card style " + (style + 1) + " · " + Styles[style], name, AmountType, TextLook.Plain(H("#5A2E0E")), 0.62f);
        }


        // ---- Shared parts ----

        private static void Pic(IPainter p, string key, Box box, Func<int, int, byte[]> render) => p.Picture("lab2cards." + key, box, render);

        private static string Size(Box b) => (int)b.Width + "x" + (int)b.Height;

        private static void Label(IPainter p, string text, Box box, TypeStyle style, TextLook look, float share = 0.8f) =>
            p.Text(text, box.CenterX, box.CenterY, style, look.FillTop, box.Width, box.Height * share / p.U(style.Size), look);

        private static Box In(Box b, float l, float t, float r, float bottom) =>
            new Box(b.Left + (b.Width * l), b.Top + (b.Height * t), b.Left + (b.Width * r), b.Top + (b.Height * bottom));

        /// <summary>A soft drop shadow under the card, so the grid stands on the garden instead of floating.</summary>
        private static void Shadow(IPainter p, Box card, float radiusShare)
        {
            Box s = new Box(card.Left - (card.Width * 0.035f), card.Top + (card.Height * 0.03f), card.Right + (card.Width * 0.035f), card.Bottom + (card.Height * 0.075f));
            Pic(p, "shadow/" + radiusShare + "/" + Size(s), s, (w, h) => UiRaster.Lab2CardsShadow(w, h, radiusShare, 0.07f, H("#0B2418").WithAlpha(0.62f)));
        }

        /// <summary>The top pack's soft golden glow round its card.</summary>
        private static void OuterGlow(IPainter p, Box card, float radiusShare)
        {
            float g = card.Width * 0.11f;
            Box s = card.Inset(-g);
            Pic(p, "outerglow/" + radiusShare + "/" + Size(s), s, (w, h) => UiRaster.Lab2CardsShadow(w, h, radiusShare, 0.065f, H("#FFE36A")));
            Pic(p, "outerglow2/" + radiusShare + "/" + Size(s), s, (w, h) => UiRaster.Lab2CardsShadow(w, h, radiusShare, 0.11f, H("#FFF6B0").WithAlpha(0.8f)));
        }

        /// <summary>A soft round glow of <paramref name="color"/> (strongest in the middle).</summary>
        private static void Glow(IPainter p, Box box, Rgba color, float alpha, string key) =>
            Pic(p, "glow/" + key + "/" + Size(box), box, (w, h) => UiRaster.Lab2CardsRays(w, h, 1, color, color.WithAlpha(alpha), 0f));

        private static void Rays(IPainter p, Box box, int count, Rgba color, Rgba glow, float alpha, string key) =>
            Pic(p, "rays/" + key + "/" + count + "/" + Size(box), box, (w, h) => UiRaster.Lab2CardsRays(w, h, count, color, glow, alpha));

        /// <summary>The coin pack's picture fitted in <paramref name="box"/> (a little smaller for the small packs), standing on its bottom.</summary>
        private static Box Coins(IPainter p, int index, Box box)
        {
            string art = PainterBase.DecorPrefix + "shop-coins-" + (index + 1);
            float scale = 0.84f + (0.16f * index / 5f);
            var fit = Box.FromCenter(box.CenterX, box.Bottom - (box.Height * scale / 2f), box.Width * scale, box.Height * scale);
            if (p.SpriteSize(art) is (int Width, int Height) size)
            {
                float k = Math.Min(fit.Width / size.Width, fit.Height / size.Height);
                float w = size.Width * k, h = size.Height * k;
                var drawn = new Box(fit.CenterX - (w / 2f), fit.Bottom - h, fit.CenterX + (w / 2f), fit.Bottom);
                p.Sprite(art, drawn);
                return drawn;
            }

            return fit;
        }

        private static void Sparkle(IPainter p, float cx, float cy, float size, Rgba color)
        {
            var box = Box.FromCenter(cx, cy, size, size);
            Pic(p, "sparkle/" + color.Hex + "/" + (int)size, box, (w, h) => UiRaster.Lab2CardsSparkle(w, color));
        }

        /// <summary>Sparkles round a picture: more and bigger for the bigger packs.</summary>
        private static void Sparkles(IPainter p, Box art, int index, Rgba color, int extra = 0)
        {
            (float X, float Y, float S)[] spots = { (0.06f, 0.16f, 0.2f), (0.95f, 0.3f, 0.17f), (0.84f, 0.02f, 0.13f), (0.14f, 0.7f, 0.12f), (0.99f, 0.78f, 0.13f), (0.4f, -0.08f, 0.11f), (0.62f, -0.12f, 0.09f) };
            int count = Math.Min(spots.Length, 1 + index + extra);
            float unit = Math.Max(art.Width, art.Height);
            for (int i = 0; i < count; i++)
            {
                (float x, float y, float s) = spots[i];
                Sparkle(p, art.Left + (art.Width * x), art.Top + (art.Height * y), unit * s * (1.05f + (0.05f * index)), color);
            }
        }

        private static void Amount(IPainter p, Box box, int index, TextLook look, float share = 0.8f) =>
            Label(p, NumberText.Group(Packs[index].Coins), box, AmountType, look, share);

        /// <summary>The owner's green pill with the price in the Store's money letters.</summary>
        private static void GreenPrice(IPainter p, Box box, string price)
        {
            Box inner = Kit.Skin(p, SkinSlices.PillGreen, box);
            Label(p, price, inner, PriceType, ShopBodyDesign.MoneyLetters, 0.74f);
        }

        private static void Ribbon(IPainter p, Box box, string text, Rgba face, Rgba top, Rgba deep, Rgba line, string key, float arch = 0.1f, bool tails = true)
        {
            Pic(p, "ribbon/" + key + "/" + Size(box) + "/" + (tails ? 1 : 0) + "/" + arch, box, (w, h) => UiRaster.Lab2CardsRibbon(w, h, face, top, deep, line, arch, tails));
            if (text.Length == 0)
            {
                return;
            }

            float bandTop = box.Top + (box.Height * (arch + 0.03f)), bandBottom = box.Top + (box.Height * (tails ? 0.64f : 0.94f));
            var words = new Box(box.Left + (box.Width * (tails ? 0.2f : 0.1f)), bandTop, box.Right - (box.Width * (tails ? 0.2f : 0.1f)), bandBottom);
            Label(p, text, words, BadgeType, new TextLook(Rgba.White, H("#FFF3D6"), line, 0.12f, 0.03f, 0.1f), 0.82f);
        }

        private static void PinkRibbon(IPainter p, Box box, string text, string key, float arch = 0.1f) =>
            Ribbon(p, box, text, H("#F0428F"), H("#FF9CC6"), H("#B01C62"), H("#5E0A31"), "pink." + key, arch);

        private static void GoldRibbon(IPainter p, Box box, string text, string key, float arch = 0.1f) =>
            Ribbon(p, box, text, H("#F2A81E"), H("#FFE98A"), H("#B0640A"), H("#4A2402"), "gold." + key, arch);

        /// <summary>The badge's ribbon: pink for the popular pack, gold for the best value.</summary>
        private static void Badge(IPainter p, Box box, int index, string key, float arch = 0.1f)
        {
            string? banner = BannerOf(index);
            if (banner == null)
            {
                return;
            }

            if (index == 5)
            {
                GoldRibbon(p, box, banner, key, arch);
            }
            else
            {
                PinkRibbon(p, box, banner, key, arch);
            }
        }

        /// <summary>The owner's red seal (the offers' "50% OFF") with the extra share.</summary>
        private static void Seal(IPainter p, float cx, float cy, float size, int value, float degrees)
        {
            var box = Box.FromCenter(cx, cy, size, size);
            p.PushRotate(degrees, cx, cy);
            p.FillCircle(cx + (size * 0.03f), cy + (size * 0.06f), size * 0.44f, H("#2A0606").WithAlpha(0.3f));
            if (!Kit.OwnerPicture(p, PainterBase.DecorPrefix + OfferLook.SealPicture, box))
            {
                p.FillRound(box, size / 2f, H("#D7262E"));
            }

            Label(p, "+" + value + "%", Box.FromCenter(cx, cy - (size * 0.08f), size * 0.68f, size * 0.36f), BadgeType, new TextLook(Rgba.White, H("#FFF1C8"), H("#6A0A10"), 0.11f, 0.04f, 0.1f), 0.92f);
            Label(p, "MORE", Box.FromCenter(cx, cy + (size * 0.2f), size * 0.5f, size * 0.2f), BadgeType, new TextLook(Rgba.White, H("#FFE3A8"), H("#6A0A10"), 0.1f, 0.02f, 0f), 0.85f);
            p.PopTransform();
        }

        private static void Decor(IPainter p, string name, Box box, bool mirror = false, bool turn = false) =>
            Kit.OwnerPicture(p, PainterBase.DecorPrefix + name, box, mirror, turn);

        // ---- 1. Garden offer: each pack a small offer card, the tiers growing in light ----

        private static void Garden(IPainter p, Box c, int index)
        {
            (int _, string price, int value) = Packs[index];
            int tier = index / 2;
            PopupFrameParts parts = PopupDesign.OrangeFrame(c);
            Shadow(p, c, 0.1f);
            if (index == 5)
            {
                OuterGlow(p, c, 0.1f);
            }

            Box panel = PopupDesign.OrangePanel(c, parts);
            p.FillRoundGradient(panel, PopupDesign.OrangePanelRadius(parts), H("#FFF8E6"), H("#FBE7BF"));

            // The owner's scene of rays, bushes and a cream floor behind the coins.
            Box scene = new Box(c.Left + parts.Rim, c.Top + parts.Rim, c.Right - parts.Rim, c.Top + (c.Height * 0.79f));
            p.PushClipRound(scene, parts.InnerRadius);
            string rays = PainterBase.DecorPrefix + OfferLook.ScenePicture;
            if (p.SpriteSize(rays) is (int Width, int Height) size)
            {
                float k = Math.Max(scene.Width / size.Width, scene.Height / size.Height);
                p.Sprite(rays, Box.FromCenter(scene.CenterX, scene.Bottom - (size.Height * k / 2f), size.Width * k, size.Height * k));
            }

            if (tier == 0)
            {
                // The small packs: the scene calmer, a cream haze over it.
                p.FillRoundGradient(scene, 0f, H("#FFF8E6").WithAlpha(0.55f), H("#FFF8E6").WithAlpha(0.15f));
            }
            else
            {
                Box sun = Box.FromCenter(scene.CenterX, scene.Top + (scene.Height * 0.5f), c.Width * 1.15f, c.Width * 1.15f);
                Rays(p, sun, 10, H("#FFF6C4"), H("#FFFBE0").WithAlpha(tier == 2 ? 0.75f : 0.5f), tier == 2 ? 0.7f : 0.45f, "garden" + tier);
                if (tier == 2)
                {
                    Glow(p, Box.FromCenter(scene.CenterX, scene.Top + (scene.Height * 0.52f), c.Width * 1.2f, c.Width * 1.2f), H("#FFE680"), 0.75f, "garden");
                }
            }

            p.PopClip();
            p.StrokeRound(scene, parts.InnerRadius, p.U(3f), H("#C56A12").WithAlpha(0.45f));

            Box art = Coins(p, index, In(c, 0.09f, 0.21f, 0.91f, 0.76f));
            Sparkles(p, art, index, H("#FFF6B8"), tier);

            Kit.SlicedSprite(p, PainterBase.DecorPrefix + OfferLook.FramePicture, c, OfferLook.FrameSliceX, OfferLook.FrameSliceY, parts.CornerY / Math.Max(1f, c.Height));
            if (tier == 2)
            {
                // A gold line just inside the orange frame.
                Box gold = c.Inset(parts.Rim + p.U(5f));
                p.StrokeRound(gold, parts.InnerRadius, p.U(9f), H("#9A5A06"));
                p.StrokeRound(gold, parts.InnerRadius, p.U(6f), H("#FFC93A"));
                p.StrokeRound(gold.Offset(-p.U(1f), -p.U(1f)), parts.InnerRadius, p.U(2f), H("#FFF6C8"));
            }

            GreenPrice(p, In(c, 0.1f, 0.785f, 0.9f, 0.955f), price);

            // The amount on a sign over the card's top edge: a plain plank with pink ribbons for the small packs, the
            // owner's flowered sign for the popular pack and the two biggest.
            bool flowered = tier == 2 || index == 2;
            float signW = c.Width * 0.92f;
            if (flowered)
            {
                float signH = signW * 394f / 1200f;
                float top = c.Top - (signH * OfferLook.SignPlankMiddle) + (c.Height * 0.03f);
                var sign = new Box(c.CenterX - (signW / 2f), top, c.CenterX + (signW / 2f), top + signH);
                Kit.OwnerPicture(p, PainterBase.DecorPrefix + OfferLook.SignPicture, sign);
                var words = new Box(sign.Left + (sign.Width * 0.23f), sign.Top + (sign.Height * 0.16f), sign.Right - (sign.Width * 0.23f), sign.Top + (sign.Height * 0.6f));
                Amount(p, words, index, ShopBodyDesign.Letters, 0.86f);
            }
            else
            {
                float plankH = c.Height * 0.15f;
                var plank = Box.FromCenter(c.CenterX, c.Top + (c.Height * 0.02f), signW * 0.82f, plankH);
                PinkRibbon(p, Box.FromCenter(c.CenterX, plank.CenterY + (plankH * 0.5f), signW, plankH * 1.6f), "", "garden.tails", 0f);
                Box words = Kit.Skin(p, SkinSlices.PillWood, plank);
                Amount(p, words.Inset(0f, -plankH * 0.08f), index, ShopBodyDesign.Letters, 0.92f);
            }

            Badge(p, Box.FromCenter(c.CenterX, c.Top + (c.Height * 0.165f), c.Width * 0.62f, c.Height * 0.14f), index, "garden", 0.06f);

            if (value > 0)
            {
                Seal(p, c.Right - (c.Width * 0.155f), c.Top + (c.Height * 0.33f), c.Width * 0.19f, value, 12f);
            }
        }

        // ---- 2. Wooden crate: an open crate lit from inside, the lid tilted back, the pack on a bed of straw ----

        private static void Crate(IPainter p, Box c, int index)
        {
            (int _, string price, int value) = Packs[index];
            int tier = index / 2;
            bool right = index % 2 == 1;
            // The lid, tilted back behind the crate; the badge is painted on it.
            var lid = new Box(c.Left + (c.Width * 0.06f), c.Top - (c.Height * 0.2f), c.Right - (c.Width * 0.06f), c.Top + (c.Height * 0.16f));
            float lidTurn = right ? 5f : -5f;
            p.PushRotate(lidTurn, lid.CenterX, lid.CenterY);
            p.FillRound(lid.Offset(0f, c.Height * 0.02f), lid.Width * 0.05f, H("#0B2418").WithAlpha(0.35f));
            var lidLook = new UiRaster.Lab2CardsLook
            {
                Radius = 0.05f, Outline = 0.012f, Depth = 0.02f, Line = H("#3B1C0A"), Side = H("#5A2E0E"),
                Rim = 0.06f, Grain = true, Bevel = 0.5f, Seed = 11 + index,
                RimTop = H("#D18A4C"), RimMid = H("#A9602A"), RimLow = H("#6E3A16"),
                InnerLine = 0.006f, InnerLineColor = H("#4A250C"),
                PanelTop = H("#B9733A"), PanelBottom = H("#93531F"), Pattern = 4, PatternScale = 0.16f, PatternColor = H("#6E3A16"), PatternAlpha = 0.5f, InnerShadow = 0.5f, Shadow = H("#2A1206"),
            };
            Pic(p, "lid/" + index + "/" + Size(lid), lid, (w, h) => UiRaster.Lab2CardsTile(w, h, lidLook));
            string? banner = BannerOf(index);
            if (banner != null)
            {
                var stencil = new Box(lid.Left + (lid.Width * 0.12f), lid.Top + (lid.Height * 0.1f), lid.Right - (lid.Width * 0.12f), lid.Top + (lid.Height * 0.4f));
                Label(p, banner, stencil, BadgeType, new TextLook(index == 5 ? H("#FFE680") : H("#FFF2D8"), index == 5 ? H("#FFB81E") : H("#FFD9A0"), H("#3B1606"), 0.12f, 0.03f, 0.1f), 0.95f);
            }

            p.PopTransform();

            Shadow(p, c, 0.06f);
            if (index == 5)
            {
                OuterGlow(p, c, 0.06f);
            }

            var look = new UiRaster.Lab2CardsLook
            {
                Radius = 0.06f, Outline = 0.013f, Depth = 0.035f, Line = H("#3B1C0A"), Side = H("#6B3813"),
                Rim = 0.08f, Grain = true, Bevel = 0.55f, Seed = 3 + index,
                RimTop = H("#E39C5C"), RimMid = H("#B9703A"), RimLow = H("#7E431C"),
                InnerLine = 0.007f, InnerLineColor = H("#4A250C"),
                PanelTop = H("#F2B04E"), PanelBottom = H("#C26E22"), Pattern = 4, PatternScale = 0.17f, PatternColor = H("#9A5216"), PatternAlpha = 0.4f,
                InnerShadow = 0.55f, Shadow = H("#3B1C0A"),
                Light = H("#FFE58A"), LightAlpha = 0.75f, LightY = 0.5f, LightRadius = 0.5f,
                Vignette = 0.45f, VignetteColor = H("#6A3A12"),
                Bracket = tier == 0 ? Rgba.Transparent : tier == 1 ? H("#C8D2DC") : H("#F2B23A"),
                BracketLight = tier == 1 ? H("#F4F7FA") : H("#FFE47A"), BracketDark = tier == 1 ? H("#8E99A6") : H("#C98A1A"), BracketLine = tier == 1 ? H("#4A5560") : H("#5A3204"),
                BracketCorners = tier == 1 ? 12 : 15,
            };
            Pic(p, "crate/" + index + "/" + Size(c), c, (w, h) => UiRaster.Lab2CardsTile(w, h, look));

            float inset = c.Width * (0.013f + 0.08f + 0.007f);
            var inner = new Box(c.Left + inset, c.Top + inset, c.Right - inset, c.Bottom - (c.Width * 0.035f) - inset);
            p.PushClipRound(inner, c.Width * 0.02f);
            var glow = Box.FromCenter(c.CenterX, c.Top + (c.Height * 0.46f), c.Width * 1.05f, c.Width * 1.05f);
            Rays(p, glow, 10, H("#FFE89A"), H("#FFF0B0").WithAlpha(0.45f + (0.12f * tier)), 0.3f + (0.12f * tier), "crate" + tier);
            var hay = new Box(inner.Left - (c.Width * 0.02f), inner.Bottom - (c.Height * 0.27f), inner.Right + (c.Width * 0.02f), inner.Bottom + (c.Height * 0.02f));
            Pic(p, "hay/" + index + "/" + Size(hay), hay, (w, h) => UiRaster.Lab2CardsHay(w, h, 7 + index, H("#F0B840"), H("#FFE680"), H("#B86E10"), H("#7A4410")));
            p.PopClip();

            Box art = Coins(p, index, new Box(c.Left + (c.Width * 0.1f), c.Top + (c.Height * 0.15f), c.Right - (c.Width * 0.1f), inner.Bottom - (c.Height * 0.035f)));
            Sparkles(p, art, index, H("#FFF4B0"), tier);

            // The amount on a thin plank nailed across the crate's top edge.
            var label = new Box(c.Left + (c.Width * 0.14f), c.Top - (c.Height * 0.06f), c.Right - (c.Width * 0.14f), c.Top + (c.Height * 0.1f));
            Box words = Kit.Skin(p, SkinSlices.Plank, label);
            foreach (float nx in new[] { label.Left + (label.Height * 0.42f), label.Right - (label.Height * 0.42f) })
            {
                p.FillCircle(nx, label.CenterY, label.Height * 0.085f, H("#2A2C30"));
                p.FillCircle(nx, label.CenterY, label.Height * 0.065f, H("#9AA2AA"));
                p.FillCircle(nx - (label.Height * 0.02f), label.CenterY - (label.Height * 0.02f), label.Height * 0.028f, H("#F2F4F6"));
            }

            Amount(p, new Box(label.Left + (label.Height * 0.7f), words.Top, label.Right - (label.Height * 0.7f), words.Bottom).Inset(0f, -words.Height * 0.12f), index, ShopBodyDesign.Letters, 0.95f);

            // The pill hangs under the crate's bottom board.
            float pillH = c.Height * 0.2f, overlap = p.U(10f);
            GreenPrice(p, new Box(c.Left + (c.Width * 0.08f), c.Bottom - overlap, c.Right - (c.Width * 0.08f), c.Bottom - overlap + pillH), price);

            // Ivy over the outer top corner of the bigger crates, the seal in the other top corner.
            if (index >= 2)
            {
                float leaf = c.Width * (0.3f + (0.04f * tier));
                float lx = right ? c.Right - (leaf * 0.92f) : c.Left - (leaf * 0.08f);
                Decor(p, OwnerPictures.Ivy, new Box(lx, c.Top - (leaf * 0.12f), lx + leaf, c.Top + (leaf * 0.88f)), mirror: right);
            }

            if (value > 0)
            {
                float sx = right ? c.Left + (c.Width * 0.2f) : c.Right - (c.Width * 0.2f);
                Seal(p, sx, c.Top + (c.Height * 0.27f), c.Width * 0.18f, value, right ? -10f : 10f);
            }
        }

        // ---- 3. Jewel box: light satin velvet in polished metal, gems set in the corners, the treasure at the top ----

        private static void Jewel(IPainter p, Box c, int index)
        {
            (int _, string price, int value) = Packs[index];
            int tier = index / 2;
            (Rgba rimTop, Rgba rimMid, Rgba rimLow, Rgba side) = tier == 0
                ? (H("#FFFFFF"), H("#D3DCE6"), H("#6A7A8E"), H("#3E4C5C"))
                : (H("#FFF4B0"), H("#F4B82C"), H("#9A5A08"), H("#6A3A04"));
            (Rgba velvetTop, Rgba velvetBottom) = index switch
            {
                0 or 1 => (H("#F7A9C0"), H("#D86A92")),
                2 or 3 => (H("#8FD3FF"), H("#4D9BE6")),
                4 => (H("#C9A6FF"), H("#8E63D9")),
                _ => (H("#7A2CC0"), H("#36096A")),
            };
            Shadow(p, c, 0.1f);
            if (index == 5)
            {
                OuterGlow(p, c, 0.1f);
            }

            var look = new UiRaster.Lab2CardsLook
            {
                Radius = 0.1f, Outline = 0.016f, Depth = 0.032f, Line = H("#24100A"), Side = side,
                Rim = 0.085f, Metal = true, Bevel = 1f, RimTop = rimTop, RimMid = rimMid, RimLow = rimLow,
                InnerLine = 0.008f, InnerLineColor = H("#2A1206"),
                PanelTop = velvetTop, PanelBottom = velvetBottom, Pattern = 2, PatternScale = 0.2f, PatternColor = rimMid, PatternAlpha = 0.7f,
                Light = index == 5 ? H("#C890FF") : H("#FFFFFF"), LightAlpha = index == 5 ? 0.35f : 0.28f, LightY = 0.38f, LightRadius = 0.55f,
                Vignette = 0.25f, VignetteColor = velvetBottom.Darken(0.4f), InnerShadow = 0.6f, Shadow = H("#1A0610"), Sweep = tier == 2 ? 0.12f : 0.06f,
            };
            Pic(p, "jewel/" + index + "/" + Size(c), c, (w, h) => UiRaster.Lab2CardsTile(w, h, look));

            float inset = c.Width * (0.016f + 0.085f + 0.008f);
            var velvet = new Box(c.Left + inset, c.Top + inset, c.Right - inset, c.Bottom - (c.Width * 0.032f) - inset);
            p.PushClipRound(velvet, c.Width * 0.03f);
            var glow = Box.FromCenter(c.CenterX, c.Top + (c.Height * 0.38f), c.Width * 1.1f, c.Width * 1.1f);
            Rays(p, glow, 12, H("#FFF3B0"), H("#FFF0B8").WithAlpha(0.6f + (0.12f * tier)), 0.34f + (0.1f * tier), "jewel" + tier);
            p.PopClip();

            Box art = Coins(p, index, In(c, 0.14f, 0.15f, 0.86f, 0.62f));
            Sparkles(p, art, index, H("#FFFFFF"), tier);

            // The amount on a small plaque of dark velvet in the box's metal.
            var plaque = In(c, 0.2f, 0.59f, 0.8f, 0.74f);
            var plaqueLook = new UiRaster.Lab2CardsLook
            {
                Radius = 0.1f, Outline = 0.02f, Depth = 0.035f, Line = H("#24100A"), Side = side,
                Rim = 0.045f, Metal = true, Bevel = 1f, RimTop = rimTop, RimMid = rimMid, RimLow = rimLow,
                InnerLine = 0.01f, InnerLineColor = H("#1A0A04"),
                PanelTop = velvetBottom.Darken(0.35f), PanelBottom = velvetBottom.Darken(0.6f), InnerShadow = 0.6f, Shadow = H("#000000"), Gloss = 0.12f,
            };
            Pic(p, "plaque/" + index + "/" + Size(plaque), plaque, (w, h) => UiRaster.Lab2CardsTile(w, h, plaqueLook));
            var goldLetters = new TextLook(H("#FFFBE0"), H("#FFD050"), H("#2A0E04"), 0.1f, 0.04f, 0.15f);
            Amount(p, plaque.Inset(plaque.Width * 0.08f, plaque.Height * 0.12f), index, goldLetters, 0.95f);

            GreenPrice(p, In(c, 0.13f, 0.765f, 0.87f, 0.935f), price);

            // A garden accent tucked behind the top-left gem of the popular pack and the top two.
            if (index == 2 || tier == 2)
            {
                float f = c.Width * 0.34f;
                Decor(p, OwnerPictures.Flowers, new Box(c.Left - (f * 0.05f), c.Top - (f * 0.2f), c.Left + (f * 0.95f), c.Top + (f * 0.8f)));
            }

            // A gem in each corner, set in the rim's metal.
            (Rgba gem, Rgba gemLight, Rgba gemDeep) = tier switch
            {
                0 => (H("#1FB86A"), H("#9AF5C2"), H("#0A5A30")),
                1 => (H("#E0283E"), H("#FF9AA8"), H("#7A0A18")),
                _ => (H("#38B8F0"), H("#DFFBFF"), H("#0C5A9A")),
            };
            float g = c.Width * 0.19f, o = c.Width * 0.055f;
            float bottom = c.Bottom - (c.Width * 0.032f);
            foreach ((float gx, float gy) in new[] { (c.Left + o, c.Top + o), (c.Right - o, c.Top + o), (c.Left + o, bottom - o), (c.Right - o, bottom - o) })
            {
                Pic(p, "gemset/" + tier + "/" + (int)g, Box.FromCenter(gx, gy, g, g), (w, h) => UiRaster.Lab2CardsGemSet(w, gem, gemLight, gemDeep, H("#1A0A04"), rimTop, rimMid, rimLow));
            }

            if (value > 0)
            {
                Seal(p, c.Right - (c.Width * 0.22f), c.Top + (c.Height * 0.27f), c.Width * 0.18f, value, 12f);
            }

            Badge(p, Box.FromCenter(c.CenterX, c.Top + (c.Height * 0.005f), c.Width * 0.56f, c.Height * 0.16f), index, "jewel", 0.1f);
        }

        // ---- 4. Candy shop: glossy striped candy tiles, chunky sprinkles, a sash over the corner ----

        private static readonly (Rgba Face, Rgba Line)[] CandyColors =
        {
            (H("#4FB6F5"), H("#0E3F7A")), (H("#5FD9A4"), H("#0B5A3A")), (H("#B9A3FF"), H("#3A2496")),
            (H("#FF8FA8"), H("#8E1A3E")), (H("#3FC7C2"), H("#0A4E5A")), (H("#6A3FC9"), H("#1E0858")),
        };

        private static void Candy(IPainter p, Box c, int index)
        {
            (int _, string price, int value) = Packs[index];
            (Rgba face, Rgba line) = CandyColors[index];
            int tier = index / 2;
            bool gold = index == 5;
            Shadow(p, c, 0.14f);
            if (gold)
            {
                OuterGlow(p, c, 0.14f);
                // The owner's flowers tucked behind the best value tile's top-right corner.
                float f = c.Width * 0.36f;
                Decor(p, OwnerPictures.Flowers, new Box(c.Right - (f * 0.92f), c.Top - (f * 0.36f), c.Right + (f * 0.08f), c.Top + (f * 0.64f)), mirror: true);
            }

            var look = new UiRaster.Lab2CardsLook
            {
                Radius = 0.14f, Outline = 0.012f, Depth = 0.045f, Line = line, Side = face.Mix(line, 0.55f),
                Rim = 0.045f, Bevel = 1.1f, Metal = gold,
                RimTop = gold ? H("#FFF4B0") : face.Lighten(0.75f), RimMid = gold ? H("#F4B82C") : face.Lighten(0.35f), RimLow = gold ? H("#9A5A08") : face.Mix(line, 0.3f),
                InnerLine = 0.007f, InnerLineColor = line,
                PanelTop = face.Lighten(0.2f), PanelBottom = face.Mix(line, 0.1f), Pattern = 1, PatternScale = 0.12f, PatternColor = Rgba.White, PatternAlpha = 0.2f,
                GlossTop = 0.45f, Gloss = 0.35f, PanelEdgeLight = 0.7f, Sweep = 0.12f + (0.05f * tier), InnerShadow = 0.35f, Shadow = line, Sprinkles = true, Seed = 5 + index,
            };
            Pic(p, "candy/" + index + "/" + Size(c), c, (w, h) => UiRaster.Lab2CardsTile(w, h, look));

            float inset = c.Width * (0.012f + 0.045f + 0.007f);
            var panel = new Box(c.Left + inset, c.Top + inset, c.Right - inset, c.Bottom - (c.Width * 0.045f) - inset);
            p.PushClipRound(panel, c.Width * 0.09f);
            var glow = Box.FromCenter(c.CenterX, c.Top + (c.Height * 0.38f), c.Width * 1.0f, c.Width * 1.0f);
            Glow(p, glow.Inset(c.Width * 0.12f), line, 0.28f, "candyhalo" + index);
            Rays(p, glow, 11, Rgba.White, H("#FFFFFF").WithAlpha(0.6f), 0.3f + (0.06f * tier), "candy");
            p.PopClip();

            Box art = Coins(p, index, In(c, 0.12f, 0.09f, 0.88f, 0.62f));
            Sparkles(p, art, index, H("#FFFFFF"), tier);
            Amount(p, In(c, 0.07f, 0.6f, 0.93f, 0.765f), index, new TextLook(Rgba.White, H("#FFF6E0"), line, 0.12f, 0.06f, 0.15f), 0.9f);
            GreenPrice(p, In(c, 0.1f, 0.77f, 0.9f, 0.945f), price);

            if (value > 0)
            {
                Seal(p, c.Right - (c.Width * 0.15f), c.Top + (c.Width * 0.15f), c.Width * 0.19f, value, 12f);
            }

            string? banner = BannerOf(index);
            if (banner != null)
            {
                // A sash over the top-left corner, its words wholly inside the tile.
                float s = c.Width * 0.2f, thick = c.Width * 0.12f;
                float cx = c.Left + s, cy = c.Top + s;
                p.PushClipRound(c.Inset(c.Width * 0.006f), c.Width * 0.14f);
                p.PushRotate(-45f, cx, cy);
                var band = Box.FromCenter(cx, cy, s * 4f, thick);
                p.FillRect(band.Offset(0f, thick * 0.2f), H("#000000").WithAlpha(0.25f));
                if (gold)
                {
                    Ribbon(p, band, "", H("#F2A81E"), H("#FFE98A"), H("#B0640A"), H("#4A2402"), "sash.gold", 0f, false);
                }
                else
                {
                    Ribbon(p, band, "", H("#F23A5A"), H("#FF9AAA"), H("#A8122E"), H("#4E0614"), "sash.red", 0f, false);
                }

                Label(p, banner, Box.FromCenter(cx, cy, s * 2.2f, thick * 0.78f), BadgeType, new TextLook(Rgba.White, H("#FFF3D6"), gold ? H("#4A2402") : H("#4E0614"), 0.12f, 0.03f, 0.1f), 0.85f);
                p.PopTransform();
                p.PopClip();
            }
        }

        // ---- 5. Sunny sky: a sun behind the pack, the pack standing on a cloud with its amount ----

        private static readonly (float X, float Y, float S, bool Mirror)[][] SmallClouds =
        {
            new[] { (0.2f, 0.16f, 0.3f, false), (0.86f, 0.46f, 0.2f, true) },
            new[] { (0.16f, 0.4f, 0.24f, true), (0.74f, 0.14f, 0.28f, false) },
            new[] { (0.2f, 0.42f, 0.22f, false), (0.86f, 0.5f, 0.18f, true) },
            new[] { (0.22f, 0.5f, 0.2f, true), (0.84f, 0.44f, 0.22f, false) },
            new[] { (0.16f, 0.46f, 0.22f, true), (0.88f, 0.5f, 0.17f, false) },
            new[] { (0.18f, 0.5f, 0.2f, false), (0.86f, 0.46f, 0.2f, true) },
        };

        private static void Sky(IPainter p, Box c, int index)
        {
            (int _, string price, int value) = Packs[index];
            int tier = index / 2;
            (Rgba top, Rgba bottom) = tier switch
            {
                0 => (H("#3E9BF0"), H("#B4E4FF")),
                1 => (H("#2F6FDB"), H("#A6D0FF")),
                _ => (H("#5B3DB8"), H("#FFD49A")),
            };
            (Rgba rimTop, Rgba rimMid, Rgba rimLow) = tier switch
            {
                0 => (H("#FFFDF2"), H("#F6E2B4"), H("#C99A5A")),
                1 => (H("#FFFFFF"), H("#D9E2EC"), H("#7E8CA2")),
                _ => (H("#FFE27A"), H("#F2B232"), H("#D08A16").Darken(0.25f)),
            };
            Shadow(p, c, 0.12f);
            if (index == 5)
            {
                OuterGlow(p, c, 0.12f);
            }

            var look = new UiRaster.Lab2CardsLook
            {
                Radius = 0.12f, Outline = 0.014f, Depth = 0.032f, Line = tier == 1 ? H("#2A3448") : H("#3A2210"), Side = tier == 1 ? H("#5A6A80") : H("#A8782E"),
                Rim = 0.055f, Bevel = 1f, Metal = tier >= 1, RimTop = rimTop, RimMid = rimMid, RimLow = rimLow,
                InnerLine = 0.007f, InnerLineColor = tier == 1 ? H("#3A4A62") : H("#6A4420"),
                PanelTop = top, PanelBottom = bottom, InnerShadow = 0.4f, Shadow = H("#1A1040"),
                Horizon = tier == 2 ? 0.62f : 0f, HorizonColor = H("#FFB27A"), HorizonLow = H("#E98AC0"),
                Gloss = 0.12f, Sweep = tier == 2 ? 0.08f : 0.04f,
            };
            Pic(p, "sky/" + index + "/" + Size(c), c, (w, h) => UiRaster.Lab2CardsTile(w, h, look));

            float inset = c.Width * (0.014f + 0.055f + 0.007f);
            var panel = new Box(c.Left + inset, c.Top + inset, c.Right - inset, c.Bottom - (c.Width * 0.032f) - inset);
            p.PushClipRound(panel, c.Width * 0.07f);
            if (tier == 2)
            {
                // Evening stars in the sunset sky.
                for (int s = 0; s < 7; s++)
                {
                    float sx = panel.Left + (panel.Width * (0.07f + (0.145f * s))), sy = panel.Top + (panel.Height * (0.05f + (0.07f * ((s * 2) % 3))));
                    Sparkle(p, sx, sy, c.Width * (0.035f + (0.012f * (s % 2))), H("#FFFFFF"));
                }
            }

            // The sun: a glowing disc behind the pack, its rays growing with the pack.
            float sunY = c.Top + (c.Height * 0.36f);
            Rays(p, Box.FromCenter(c.CenterX, sunY, c.Width * 1.2f, c.Width * 1.2f), 12, H("#FFF4B8"), H("#FFD25A").WithAlpha(0.55f + (0.12f * tier)), 0.3f + (0.08f * tier), "sky" + tier);
            float sunR = c.Width * (0.17f + (0.02f * tier));
            p.FillCircle(c.CenterX, sunY, sunR * 1.12f, H("#FFD25A").WithAlpha(0.55f));
            p.FillCircle(c.CenterX, sunY, sunR, H("#FFE98A"));
            p.FillCircle(c.CenterX - (sunR * 0.12f), sunY - (sunR * 0.12f), sunR * 0.8f, H("#FFF4B8"));

            foreach ((float x, float y, float s, bool mirror) in SmallClouds[index])
            {
                float cw = c.Width * s;
                var cb = Box.FromCenter(c.Left + (c.Width * x), c.Top + (c.Height * y), cw, cw * 0.55f);
                Pic(p, "cloud/" + index + "/" + (mirror ? 1 : 0) + "/" + Size(cb), cb, (w, h) => UiRaster.Lab2CardsCumulus(w, h, 4, 3 + index + (mirror ? 5 : 0), H("#C9D8F5"), H("#8FB3E0")));
            }

            // The cloud the pack stands on, its bottom under the pill.
            var floor = new Box(panel.Left - (c.Width * 0.05f), c.Top + (c.Height * 0.56f), panel.Right + (c.Width * 0.05f), c.Bottom);
            Pic(p, "floor/" + tier + "/" + Size(floor), floor, (w, h) => UiRaster.Lab2CardsCumulus(w, h, 6, 21 + tier, tier == 2 ? H("#E8C8E6") : H("#C9D8F5"), tier == 2 ? H("#C08AB8") : H("#8FB3E0")));
            p.PopClip();

            Box art = Coins(p, index, In(c, 0.12f, 0.1f, 0.88f, 0.67f));
            Sparkles(p, art, index, H("#FFF6B0"), tier);
            Amount(p, In(c, 0.1f, 0.655f, 0.9f, 0.8f), index, new TextLook(Rgba.White, H("#E6F0FF"), H("#1E3A8A"), 0.12f, 0.05f, 0.15f), 0.9f);
            GreenPrice(p, new Box(c.Left + (c.Width * 0.1f), c.Bottom - (c.Height * 0.155f), c.Right - (c.Width * 0.1f), c.Bottom + (c.Height * 0.045f)), price);

            if (tier >= 1)
            {
                // The owner's flowers over the rim's top-left corner, clear of the ribbon.
                float f = c.Width * (0.27f + (0.02f * tier));
                Decor(p, OwnerPictures.Flowers, new Box(c.Left - (f * 0.16f), c.Top - (f * 0.34f), c.Left + (f * 0.84f), c.Top + (f * 0.66f)));
            }

            if (value > 0)
            {
                Seal(p, c.Right - (c.Width * 0.17f), c.Top + (c.Height * 0.25f), c.Width * 0.19f, value, 12f);
            }

            Badge(p, Box.FromCenter(c.CenterX + (c.Width * 0.04f), c.Top + (c.Height * 0.005f), c.Width * 0.56f, c.Height * 0.16f), index, "sky", 0.1f);
        }
    }
}
