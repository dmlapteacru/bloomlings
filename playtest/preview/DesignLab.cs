using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The design lab (the owner's request of 2026-12-14: "experiment and make 5 different progress bars, 5 different
    /// volumetric shop cards and 5 different popups for offers, skin purchases, avatar purchases and two-item packs that
    /// suit our game's design"): frame 380 the five progress bars, 381–385 the Store's coin packs in each card style,
    /// 386–405 each popup style (five) with each content (an offer, a skin, an avatar, a pack of two). Drawn with the game's
    /// own colours, letters and the owner's pictures (coins, booster icons, the offer's chest, the avatars, a clearing
    /// style's live preview); the lab's pictures are <c>UiRaster.Lab*</c> (preview only). Nothing here is in the game yet:
    /// the owner picks, then the pick moves into the kit.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> Lab(ContentSet content)
        {
            yield return new Fixture(380, "lab-progress", "Design lab: five progress bars, booster icons as the end placeholders", (p, data) => DesignLab.Bars(p));
            for (int v = 0; v < DesignLab.CardStyles.Length; v++)
            {
                int style = v;
                yield return new Fixture(381 + v, "lab-card-" + (v + 1), "Design lab: shop cards, style " + (v + 1) + " (" + DesignLab.CardStyles[v] + ")", (p, data) => DesignLab.Cards(p, style));
            }

            for (int s = 0; s < DesignLab.PopupStyles.Length; s++)
            {
                for (int c = 0; c < DesignLab.Contents.Length; c++)
                {
                    int style = s, item = c;
                    yield return new Fixture(386 + (s * DesignLab.Contents.Length) + c, "lab-popup-" + (s + 1) + "-" + DesignLab.Contents[c],
                        "Design lab: popup style " + (s + 1) + " (" + DesignLab.PopupStyles[s] + "), " + DesignLab.Contents[c], (p, data) => DesignLab.Popup(p, style, item));
                }
            }
        }
    }

    /// <summary>The lab's drawing (see <see cref="Fixtures.Lab"/>).</summary>
    internal static class DesignLab
    {
        public static readonly string[] CardStyles = { "cream pillow", "candy tiers", "ribbon header", "wooden crate", "gold showcase" };
        public static readonly string[] PopupStyles = { "garden wood", "candy blue", "sunburst stage", "royal velvet", "clean medallion" };
        public static readonly string[] Contents = { "offer", "skin", "avatar", "duo" };

        private static readonly Rgba Ink = C.InkBrown;
        private static TextLook Letters => NavigationSkin.TitleLetters;
        private static TypeStyle Title => NavigationSkin.Title;
        private static TypeStyle Count => OfferLook.CountType;

        // ---- Shared bits ----

        private static void Backdrop(SkiaPainter p, string name, float dim)
        {
            var screen = new Box(0f, 0f, p.Width, p.Height);
            string bg = PainterBase.BackgroundPrefix + name;
            if (p.SpriteSize(bg) is (int Width, int Height) size)
            {
                float scale = Math.Max(screen.Width / size.Width, screen.Height / size.Height);
                p.Sprite(bg, Box.FromCenter(screen.CenterX, screen.CenterY, size.Width * scale, size.Height * scale));
            }
            else
            {
                p.FillRoundGradient(screen, 0f, C.CreamTop, C.CreamFace);
            }

            if (dim > 0f)
            {
                p.FillRound(screen, 0f, Rgba.FromHex("#1E140C").WithAlpha(dim));
            }
        }

        /// <summary>Text fitted to <paramref name="box"/>: its letters <paramref name="share"/> of the box's height.</summary>
        private static void Label(IPainter p, string text, Box box, TypeStyle style, TextLook look, float share = 0.8f) =>
            p.Text(text, box.CenterX, box.CenterY, style, look.FillTop, box.Width, box.Height * share / p.U(style.Size), look);

        /// <summary>The lab's numbered tag: a dark disc with the variant's number.</summary>
        private static void Tag(IPainter p, float cx, float cy, float size, int number)
        {
            p.FillRound(Box.FromCenter(cx, cy + (size * 0.06f), size, size), size / 2f, Rgba.FromHex("#000000").WithAlpha(0.3f));
            p.FillRound(Box.FromCenter(cx, cy, size, size), size / 2f, Rgba.FromHex("#3B2414"));
            p.StrokeCircle(cx, cy, size / 2f - p.U(2f), p.U(4f), C.CreamTop);
            Label(p, number.ToString(), Box.FromCenter(cx, cy, size, size), Title, Letters, 0.6f);
        }

        private static void Heading(IPainter p, Box safe, string text)
        {
            Box sign = Box.FromCenter(safe.CenterX, safe.Top + p.U(70f), Math.Min(safe.Width * 0.8f, p.U(640f)), p.U(112f));
            Box inner = Kit.Skin(p, SkinSlices.SignFlowers, sign);
            Label(p, text, inner, Title, Letters, 0.62f);
        }

        private static void Pic(IPainter p, string key, Box box, Func<int, int, byte[]> render) => p.Picture("lab." + key, box, render);

        private static void Icon(IPainter p, string id, Box box)
        {
            if (id == "coin")
            {
                Kit.Petal(p, box);
            }
            else
            {
                Kit.BoosterIcon(p, id, box);
            }
        }

        /// <summary>A picture by name, its aspect kept, standing on the box's bottom.</summary>
        private static void Art(IPainter p, string name, Box box, bool bottom = true)
        {
            if (p.SpriteSize(name) is (int Width, int Height) size)
            {
                float scale = Math.Min(box.Width / size.Width, box.Height / size.Height);
                float w = size.Width * scale, h = size.Height * scale;
                float top = bottom ? box.Bottom - h : box.CenterY - (h / 2f);
                p.Sprite(name, new Box(box.CenterX - (w / 2f), top, box.CenterX + (w / 2f), top + h));
            }
        }

        // ---- Progress bars (frame 380) ----

        public static void Bars(SkiaPainter p)
        {
            Backdrop(p, OwnerPictures.HomeGarden, 0.12f);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            Heading(p, safe, "Progress bars");
            float top = safe.Top + p.U(190f);
            float step = (safe.Bottom - p.U(60f) - top) / 5f;
            float width = safe.Width * 0.72f, height = p.U(86f);
            float[] done = { 14f / 25f, 14f / 25f, 14f / 25f, 14f / 25f, 14f / 25f };
            for (int v = 0; v < 5; v++)
            {
                float cy = top + (step * (v + 0.5f));
                // A pale plate behind each, as Home's lawn under the header would be.
                var bar = Box.FromCenter(safe.CenterX + p.U(30f), cy, width, height);
                Tag(p, safe.Left + p.U(62f), cy, p.U(72f), v + 1);
                Bar(p, v, bar, done[v], "14/25");
                // The same bar nearly full, smaller, under it: how it reads at the end.
                var small = Box.FromCenter(safe.CenterX + p.U(30f), cy + (step * 0.36f), width * 0.62f, height * 0.62f);
                Bar(p, v, small, 23f / 25f, "23/25");
            }
        }

        private static void Bar(IPainter p, int variant, Box bar, float done, string text)
        {
            float h = bar.Height;
            int W = (int)Math.Ceiling(bar.Width), H = (int)Math.Ceiling(h);
            string size = W + "x" + H;
            float iconSide = h * 1.45f;
            Box left = Box.FromCenter(bar.Left, bar.CenterY, iconSide, iconSide);
            Box right = Box.FromCenter(bar.Right, bar.CenterY, iconSide, iconSide);
            TextLook look = Letters;
            switch (variant)
            {
                case 0:
                {
                    // Glass: a glass tube with a lime liquid and its bubbles; the end icons in glass bulbs.
                    Box well = bar.Inset(h * 0.14f);
                    Pic(p, "glass.back/" + size, bar, (w, hh) => UiRaster.LabWell(w, hh, hh / 2f, Rgba.FromHex("#DDF2FC"), Rgba.FromHex("#9BC9E6"), Rgba.White));
                    Box fill = new Box(well.Left, well.Top, well.Left + Math.Max(well.Height, well.Width * done), well.Bottom);
                    Pic(p, "glass.fill/" + (int)fill.Width + "x" + (int)fill.Height, fill, (w, hh) => UiRaster.LabTube(w, hh, Rgba.FromHex("#D6FF6A"), Rgba.FromHex("#72D323"), Rgba.FromHex("#2F9612"), bubbles: true));
                    Pic(p, "glass.tube/" + size, bar, (w, hh) => UiRaster.LabGlass(w, hh, C.WoodLine, Rgba.FromHex("#E9F8FF")));
                    foreach ((Box end, bool l) in new[] { (left, true), (right, false) })
                    {
                        Box bulb = end.Inset(-h * 0.08f);
                        int s = (int)bulb.Width;
                        Pic(p, "glass.bulb.back/" + s, bulb, (w, hh) => UiRaster.LabWell(w, hh, hh / 2f, Rgba.FromHex("#EAF8FF"), Rgba.FromHex("#A8D2EC"), Rgba.White));
                        Icon(p, l ? "extra_slot" : "bloom_burst", end.Inset(end.Width * 0.12f));
                        Pic(p, "glass.bulb/" + s, bulb, (w, hh) => UiRaster.LabGlass(w, hh, C.WoodLine, Rgba.FromHex("#E9F8FF")));
                    }

                    break;
                }

                case 1:
                {
                    // Beads: a cream plate with ten sockets, the reached ones holding glossy amber beads.
                    Box plate = bar.Inset(0f, -h * 0.1f);
                    Pic(p, "beads.plate/" + (int)plate.Width + "x" + (int)plate.Height, plate, (w, hh) => UiRaster.LabSlab(w, hh, hh / 2f, C.CreamFace, C.CreamTop, C.CreamLip, C.WoodLine, hh * 0.07f, hh * 0.12f, 0.5f));
                    const int beads = 10;
                    Box row = new Box(plate.Left + (h * 0.62f), plate.Top + (plate.Height * 0.17f), plate.Right - (h * 0.62f), plate.Bottom - (plate.Height * 0.27f));
                    float gap = row.Height * 0.16f;
                    float cell = (row.Width - (gap * (beads - 1))) / beads;
                    int lit = (int)Math.Floor(done * beads + 0.001f);
                    for (int i = 0; i < beads; i++)
                    {
                        var socket = new Box(row.Left + (i * (cell + gap)), row.Top, row.Left + (i * (cell + gap)) + cell, row.Bottom);
                        int sw = (int)socket.Width, sh = (int)socket.Height;
                        Pic(p, "beads.socket/" + sw + "x" + sh, socket, (w, hh) => UiRaster.LabWell(w, hh, hh * 0.45f, Rgba.FromHex("#7A5434"), C.WoodLine, C.CreamLip));
                        if (i < lit)
                        {
                            Box bead = socket.Inset(socket.Height * 0.06f);
                            Pic(p, "beads.bead/" + (int)bead.Width + "x" + (int)bead.Height, bead, (w, hh) => UiRaster.LabSlab(w, hh, hh * 0.45f, Rgba.FromHex("#FFB320"), Rgba.FromHex("#FFE985"), Rgba.FromHex("#D9760A"), Rgba.FromHex("#8A4A06"), Math.Max(1.5f, hh * 0.06f), hh * 0.14f, 0.5f, 0.9f));
                        }
                    }

                    Icon(p, "extra_slot", left);
                    Pic(p, "beads.sun/" + (int)(right.Width * 1.5f), right.Inset(-right.Width * 0.25f), (w, hh) => UiRaster.LabGlow(w, Rgba.FromHex("#FFE27A")));
                    Icon(p, "bloom_burst", right);
                    look = Letters;
                    break;
                }

                case 2:
                {
                    // Gold and candy: a polished gold rim round a plum channel, a pink candy-striped fill; gold medallions.
                    Pic(p, "gold.channel/" + size, bar, (w, hh) => UiRaster.LabChannel(w, hh, hh / 2f, Rgba.FromHex("#5A2A0E"), hh * 0.07f, hh * 0.17f,
                        Rgba.FromHex("#FFF4B8"), Rgba.FromHex("#FFC53A"), Rgba.FromHex("#B8680E"), Rgba.FromHex("#3A1640"), Rgba.FromHex("#5E2A66"), metal: true));
                    Box well = bar.Inset(h * 0.24f);
                    Box fill = new Box(well.Left, well.Top, well.Left + Math.Max(well.Height, well.Width * done), well.Bottom);
                    Pic(p, "gold.fill/" + (int)fill.Width + "x" + (int)fill.Height, fill, (w, hh) => UiRaster.LabTube(w, hh, Rgba.FromHex("#FFC8E0"), Rgba.FromHex("#FF5A9E"), Rgba.FromHex("#C0236A"), stripes: true, stripe: Rgba.FromHex("#FF9ACB")));
                    foreach ((Box end, bool l) in new[] { (left, true), (right, false) })
                    {
                        Box medal = end.Inset(-h * 0.06f);
                        int s = (int)medal.Width;
                        Pic(p, "gold.medal/" + s, medal, (w, hh) => UiRaster.LabChannel(w, hh, hh / 2f, Rgba.FromHex("#5A2A0E"), hh * 0.05f, hh * 0.12f,
                            Rgba.FromHex("#FFF4B8"), Rgba.FromHex("#FFC53A"), Rgba.FromHex("#B8680E"), Rgba.FromHex("#7A3A8A"), Rgba.FromHex("#4A1A56"), metal: true));
                        Icon(p, l ? "extra_slot" : "bloom_burst", end.Inset(end.Width * 0.17f));
                    }

                    break;
                }

                case 3:
                {
                    // Garden: a cream stone channel with leaves sprouting from it, a lime fill with white flowers.
                    foreach ((float u, float turn) in new[] { (0.3f, -58f), (0.36f, -118f), (0.66f, -62f), (0.72f, -122f) })
                    {
                        Leaf(p, bar.Left + (bar.Width * u), bar.Top + (h * 0.18f), h * 0.72f, turn);
                    }

                    Pic(p, "garden.channel/" + size, bar, (w, hh) => UiRaster.LabChannel(w, hh, hh / 2f, C.WoodLine, hh * 0.07f, hh * 0.17f,
                        Rgba.FromHex("#FFF9E8"), Rgba.FromHex("#EAD7AA"), Rgba.FromHex("#BF9A62"), Rgba.FromHex("#1F3A16"), Rgba.FromHex("#2F5222")));
                    Box well = bar.Inset(h * 0.24f);
                    Box fill = new Box(well.Left, well.Top, well.Left + Math.Max(well.Height, well.Width * done), well.Bottom);
                    Pic(p, "garden.fill/" + (int)fill.Width + "x" + (int)fill.Height, fill, (w, hh) => UiRaster.LabTube(w, hh, Rgba.FromHex("#E2FF86"), Rgba.FromHex("#7DD336"), Rgba.FromHex("#3D9218"), flowers: true));
                    foreach ((Box end, bool l) in new[] { (left, true), (right, false) })
                    {
                        Leaf(p, end.CenterX, end.CenterY - (h * 0.1f), h * 1.1f, l ? 205f : -25f);
                        Leaf(p, end.CenterX, end.CenterY + (h * 0.15f), h * 1.0f, l ? 155f : 25f);
                        Leaf(p, end.CenterX, end.CenterY, h * 0.9f, l ? 245f : -65f);
                        Icon(p, l ? "extra_slot" : "bloom_burst", end);
                    }

                    break;
                }

                default:
                {
                    // Bubble: a navy channel in a thick white rim, a glossy cyan fill, two milestone dots on the way; round sockets.
                    Rgba navy = Rgba.FromHex("#18285A");
                    Pic(p, "bubble.channel/" + size, bar, (w, hh) => UiRaster.LabChannel(w, hh, hh / 2f, navy, hh * 0.06f, hh * 0.14f,
                        Rgba.White, Rgba.FromHex("#F1F5FF"), Rgba.FromHex("#C2D0EA"), Rgba.FromHex("#0F1C40"), Rgba.FromHex("#22366C")));
                    Box well = bar.Inset(h * 0.2f);
                    Box fill = new Box(well.Left, well.Top, well.Left + Math.Max(well.Height, well.Width * done), well.Bottom);
                    Pic(p, "bubble.fill/" + (int)fill.Width + "x" + (int)fill.Height, fill, (w, hh) => UiRaster.LabTube(w, hh, Rgba.FromHex("#A6F4FF"), Rgba.FromHex("#2DB4F4"), Rgba.FromHex("#1262C0")));
                    foreach (float u in new[] { 1f / 3f, 2f / 3f })
                    {
                        float cx = well.Left + (well.Width * u);
                        float d = h * 0.78f;
                        Box dot = Box.FromCenter(cx, bar.CenterY, d, d);
                        bool reached = done >= u;
                        Pic(p, "bubble.dot/" + (reached ? "on" : "off") + "/" + (int)d, dot, (w, hh) => reached
                            ? UiRaster.LabSlab(w, hh, hh / 2f, Rgba.FromHex("#FFC93A"), Rgba.FromHex("#FFF2A0"), Rgba.FromHex("#D88A0E"), navy, hh * 0.08f, hh * 0.1f, 0.5f, 0.8f)
                            : UiRaster.LabSlab(w, hh, hh / 2f, Rgba.FromHex("#3A4F86"), Rgba.FromHex("#6074AA"), Rgba.FromHex("#22336A"), navy, hh * 0.08f, hh * 0.1f, 0.3f, 0.3f));
                        Box star = dot.Inset(d * 0.2f);
                        Pic(p, "bubble.star/" + (reached ? "on" : "off") + "/" + (int)star.Width, star, (w, hh) => UiRaster.LabSparkle(w, reached ? Rgba.White : Rgba.FromHex("#8EA0CC")));
                    }

                    foreach ((Box end, bool l) in new[] { (left, true), (right, false) })
                    {
                        Box socket = end.Inset(-h * 0.06f);
                        int s = (int)socket.Width;
                        Pic(p, "bubble.socket/" + s, socket, (w, hh) => UiRaster.LabChannel(w, hh, hh / 2f, navy, hh * 0.05f, hh * 0.1f,
                            Rgba.White, Rgba.FromHex("#F1F5FF"), Rgba.FromHex("#C2D0EA"), Rgba.FromHex("#2A4FA0"), Rgba.FromHex("#183370")));
                        Icon(p, l ? "extra_slot" : "bloom_burst", end.Inset(end.Width * 0.14f));
                    }

                    look = new TextLook(Rgba.White, Rgba.FromHex("#E8F4FF"), navy, 0.08f, 0.03f, 0.1f);
                    break;
                }
            }

            Box label = new Box(bar.Left + (h * 0.8f), bar.Top - (h * 0.05f), bar.Right - (h * 0.8f), bar.Bottom + (h * 0.05f));
            Label(p, text, label, NavigationSkin.Balance, look, 0.62f);
        }

        private static void Leaf(IPainter p, float x, float y, float length, float degrees)
        {
            int w = (int)length, h = (int)(length * 0.5f);
            p.PushRotate(degrees, x, y);
            Pic(p, "leaf/" + w, new Box(x, y - (h / 2f), x + w, y + (h / 2f)), (ww, hh) => UiRaster.LabLeaf(ww, hh, Rgba.FromHex("#4FAE2A"), Rgba.FromHex("#9BE04E"), Rgba.FromHex("#245A12")));
            p.PopTransform();
        }

        // ---- Shop cards (frames 381–385) ----

        private static readonly (int Coins, string Price, int Value)[] Packs =
        {
            (1200, "$1.99", 0), (5500, "$7.99", 0), (12000, "$14.99", 16), (27500, "$29.99", 14), (58000, "$54.99", 15), (120000, "$99.99", 13),
        };

        public static void Cards(SkiaPainter p, int style)
        {
            Backdrop(p, "collection", 0.18f);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            Heading(p, safe, "Shop · " + (style + 1));
            float gap = p.U(34f);
            float top = safe.Top + p.U(170f);
            float w = (safe.Width - (gap * 3f)) / 2f;
            float rowGap = style == 2 ? gap * 1.9f : gap;
            float h = Math.Min(w * 1.16f, (safe.Bottom - p.U(30f) - top - (rowGap * 2f)) / 3f);
            for (int i = 0; i < Packs.Length; i++)
            {
                int column = i % 2, row = i / 2;
                var card = new Box(safe.Left + gap + (column * (w + gap)), top + (row * (h + rowGap)), safe.Left + gap + (column * (w + gap)) + w, top + (row * (h + rowGap)) + h);
                Card(p, style, card, i);
            }
        }

        private static void Card(IPainter p, int style, Box c, int index)
        {
            (int coins, string price, int value) = Packs[index];
            string art = PainterBase.DecorPrefix + "shop-coins-" + (index + 1);
            string amount = NumberText.Group(coins);
            float w = c.Width, h = c.Height;
            int W = (int)w, H = (int)h;
            float radius = w * 0.11f;
            p.FillRound(c.Offset(0f, p.U(12f)).Inset(p.U(4f), 0f), radius, C.GardenShadow.WithAlpha(0.3f));
            TextLook amountLook = ShopBodyDesign.Letters;
            float artScale = 0.55f + (0.45f * index / 5f);
            switch (style)
            {
                case 0:
                {
                    // A cream pillow: a soft raised cream slab, the coins on a warm glow, the price on the green pill inside.
                    Pic(p, "card.pillow/" + W + "x" + H, c, (ww, hh) => UiRaster.LabSlab(ww, hh, radius, Rgba.FromHex("#FFF1CF"), Rgba.White, Rgba.FromHex("#E5B472"), Rgba.FromHex("#A0632C"), ww * 0.012f, hh * 0.035f, 0.55f));
                    Box glowBox = Box.FromCenter(c.CenterX, c.Top + (h * 0.33f), w * 0.8f, w * 0.8f);
                    Pic(p, "card.glow/" + (int)glowBox.Width, glowBox, (ww, hh) => UiRaster.LabGlow(ww, Rgba.FromHex("#FFD86A").WithAlpha(0.8f)));
                    Box artBox = In(c, 0.12f, 0.06f, 0.88f, 0.6f);
                    Art(p, art, Box.FromCenter(artBox.CenterX, artBox.Bottom - (artBox.Height * artScale / 2f), artBox.Width * artScale, artBox.Height * artScale));
                    Label(p, amount, In(c, 0.08f, 0.56f, 0.92f, 0.73f), ShopBodyDesign.Amount, amountLook, 0.75f);
                    Price(p, In(c, 0.1f, 0.75f, 0.9f, 0.93f), price, false);
                    break;
                }

                case 1:
                {
                    // Candy tiers: each pack a glossy box in its tier's colour, a light window for the coins, the price below it.
                    ColorSet set = Tier(index);
                    Pic(p, "card.candy/" + set.Name + "/" + W + "x" + H, c, (ww, hh) => UiRaster.OfferBox(ww, hh, radius, set));
                    Box window = In(c, 0.08f, 0.06f, 0.92f, 0.66f);
                    p.FillRound(window.Offset(0f, p.U(3f)), window.Width * 0.09f, set.Line.WithAlpha(0.35f));
                    p.FillRoundGradient(window, window.Width * 0.09f, C.CreamTop.Mix(set.Top, 0.1f), C.CreamFace.Mix(set.Face, 0.3f));
                    Pic(p, "card.candy.rays/" + set.Name + "/" + (int)window.Width + "x" + (int)window.Height, window, (ww, hh) => UiRaster.LabRays(ww, hh, ww * 0.09f, C.CreamTop, set.Top.Lighten(0.55f), C.CreamFace.Mix(set.Face, 0.3f), 14, 0.5f, 0.45f));
                    Box artBox = In(window, 0.08f, 0.04f, 0.92f, 0.76f);
                    Art(p, art, Box.FromCenter(artBox.CenterX, artBox.Bottom - (artBox.Height * artScale / 2f), artBox.Width * artScale, artBox.Height * artScale));
                    Label(p, amount, In(window, 0.04f, 0.68f, 0.96f, 0.98f), ShopBodyDesign.Amount, new TextLook(Rgba.White, C.CreamTop, set.Line, 0.085f, 0.03f, 0.1f), 0.8f);
                    Price(p, In(c, 0.12f, 0.71f, 0.88f, 0.89f), price, false);
                    break;
                }

                case 2:
                {
                    // A ribbon header: a coral band over the card's top with the amount, the coins on rays, the price hanging off the bottom.
                    Box body = new Box(c.Left, c.Top + (h * 0.06f), c.Right, c.Bottom);
                    Pic(p, "card.ticket/" + W + "x" + (int)body.Height, body, (ww, hh) => UiRaster.LabSlab(ww, hh, radius, Rgba.FromHex("#FFF5DE"), Rgba.White, Rgba.FromHex("#E2B57C"), Rgba.FromHex("#9A5E2A"), ww * 0.012f, hh * 0.03f, 0.5f));
                    Box well = In(body, 0.07f, 0.24f, 0.93f, 0.8f);
                    Pic(p, "card.ticket.rays/" + (int)well.Width + "x" + (int)well.Height, well, (ww, hh) => UiRaster.LabRays(ww, hh, ww * 0.08f, Rgba.FromHex("#FFF7D2"), Rgba.FromHex("#FFE59A"), Rgba.FromHex("#F7D9A2"), 16, 0.5f, 0.55f));
                    Box artBox = In(well, 0.08f, 0.04f, 0.92f, 0.96f);
                    Art(p, art, Box.FromCenter(artBox.CenterX, artBox.Bottom - (artBox.Height * artScale / 2f), artBox.Width * artScale, artBox.Height * artScale));
                    Box band = new Box(c.Left - (w * 0.015f), c.Top, c.Right + (w * 0.015f), c.Top + (h * 0.24f));
                    Pic(p, "card.ticket.band/" + (int)band.Width + "x" + (int)band.Height, band, (ww, hh) => UiRaster.LabSlab(ww, hh, hh * 0.32f, Rgba.FromHex("#FF7A55"), Rgba.FromHex("#FFB892"), Rgba.FromHex("#C9472A"), Rgba.FromHex("#7E2A12"), hh * 0.05f, hh * 0.12f, 0.4f, 0.5f));
                    Label(p, amount, In(band, 0.08f, 0.08f, 0.92f, 0.82f), ShopBodyDesign.Amount, new TextLook(Rgba.White, C.CreamTop, Rgba.FromHex("#7E2A12"), 0.085f, 0.03f, 0.1f), 0.78f);
                    Price(p, Box.FromCenter(c.CenterX, c.Bottom - (h * 0.02f), w * 0.78f, h * 0.2f), price, false);
                    break;
                }

                case 3:
                {
                    // A wooden crate: the plate's laminate round a cream panel, the amount on a small plank, the price under it.
                    Pic(p, "card.crate/" + W + "x" + H, c, (ww, hh) => UiRaster.CardFrame(ww, hh, radius * 0.8f));
                    float border = UiRaster.CardFrameBorder(w);
                    Box panel = c.Inset(border);
                    Box artBox = In(panel, 0.08f, 0.03f, 0.92f, 0.58f);
                    Art(p, art, Box.FromCenter(artBox.CenterX, artBox.Bottom - (artBox.Height * artScale / 2f), artBox.Width * artScale, artBox.Height * artScale));
                    Box plank = In(panel, 0.1f, 0.55f, 0.9f, 0.74f);
                    Box words = Kit.Skin(p, SkinSlices.PillWood, plank);
                    Label(p, amount, words, ShopBodyDesign.Amount, new TextLook(Rgba.White, C.CreamTop, Rgba.FromHex("#4A230C"), 0.085f, 0.03f, 0.1f), 0.8f);
                    Price(p, In(panel, 0.06f, 0.77f, 0.94f, 0.97f), price, false);
                    break;
                }

                default:
                {
                    // A gold showcase: a polished gold rim round a royal blue velvet with rays, the price on a gold button.
                    Pic(p, "card.gold/" + W + "x" + H, c, (ww, hh) => UiRaster.LabChannel(ww, hh, radius, Rgba.FromHex("#5A2A0E"), ww * 0.012f, ww * 0.04f,
                        Rgba.FromHex("#FFF4B8"), Rgba.FromHex("#FFC53A"), Rgba.FromHex("#B8680E"), Rgba.FromHex("#3B63C9"), Rgba.FromHex("#18307A"), metal: true));
                    float inset = w * 0.052f;
                    Box velvet = c.Inset(inset);
                    Pic(p, "card.gold.rays/" + (int)velvet.Width + "x" + (int)velvet.Height, velvet, (ww, hh) => UiRaster.LabRays(ww, hh, radius - inset, Rgba.FromHex("#6E9BFF"), Rgba.FromHex("#8FB4FF"), Rgba.FromHex("#1A2F72"), 14, 0.5f, 0.32f));
                    Box artBox = In(velvet, 0.08f, 0.04f, 0.92f, 0.6f);
                    Art(p, art, Box.FromCenter(artBox.CenterX, artBox.Bottom - (artBox.Height * artScale / 2f), artBox.Width * artScale, artBox.Height * artScale));
                    Label(p, amount, In(velvet, 0.04f, 0.57f, 0.96f, 0.76f), ShopBodyDesign.Amount, new TextLook(Rgba.White, Rgba.FromHex("#FFF2B0"), Rgba.FromHex("#14245E"), 0.085f, 0.03f, 0.12f), 0.78f);
                    GoldButton(p, In(velvet, 0.08f, 0.77f, 0.92f, 0.96f), price);
                    break;
                }
            }

            if (value > 0)
            {
                ValueTag(p, style, c, value);
            }
        }

        private static ColorSet Tier(int index) => index switch
        {
            0 => GardenLook.Blue,
            1 => new ColorSet("lab.teal", Rgba.FromHex("#27BFA8"), Rgba.FromHex("#7BEBD6"), Rgba.FromHex("#178A79"), Rgba.FromHex("#0C564B")),
            2 => new ColorSet("lab.green", Rgba.FromHex("#58C433"), Rgba.FromHex("#A6F06B"), Rgba.FromHex("#368C1D"), Rgba.FromHex("#1E5A0E")),
            3 => GardenLook.Purple,
            4 => new ColorSet("lab.pink", Rgba.FromHex("#F05C9A"), Rgba.FromHex("#FFA3C8"), Rgba.FromHex("#B83470"), Rgba.FromHex("#76183F")),
            _ => new ColorSet("lab.gold", Rgba.FromHex("#F7B21E"), Rgba.FromHex("#FFE17A"), Rgba.FromHex("#C27A0A"), Rgba.FromHex("#6E3E04")),
        };

        /// <summary>The "better value" tag over a card's top-right corner, in each style's own look.</summary>
        private static void ValueTag(IPainter p, int style, Box c, int value)
        {
            string text = "+" + value + "%";
            float w = c.Width * 0.38f, h = c.Width * 0.16f;
            var box = Box.FromCenter(c.Right - (w * 0.38f), c.Top + (h * 0.1f), w, h);
            if (style == 2)
            {
                box = Box.FromCenter(c.Right - (w * 0.3f), c.Top + (c.Height * 0.3f), w * 0.9f, h * 0.9f);
            }

            (Rgba face, Rgba top, Rgba side, Rgba line) = style switch
            {
                4 => (Rgba.FromHex("#E8324A"), Rgba.FromHex("#FF8090"), Rgba.FromHex("#A01628"), Rgba.FromHex("#5A0812")),
                3 => (Rgba.FromHex("#58C433"), Rgba.FromHex("#A6F06B"), Rgba.FromHex("#368C1D"), Rgba.FromHex("#1E5A0E")),
                _ => (Rgba.FromHex("#FF6F4E"), Rgba.FromHex("#FFAE8C"), Rgba.FromHex("#C4401F"), Rgba.FromHex("#7A2410")),
            };
            p.PushRotate(8f, box.CenterX, box.CenterY);
            Pic(p, "card.tag/" + style + "/" + (int)box.Width + "x" + (int)box.Height, box, (ww, hh) => UiRaster.LabSlab(ww, hh, hh / 2f, face, top, side, line, hh * 0.07f, hh * 0.12f, 0.45f, 0.6f));
            Label(p, text, box.Inset(box.Width * 0.1f, box.Height * 0.12f), ShopBodyDesign.Badge, new TextLook(Rgba.White, C.CreamTop, line, 0.08f, 0.02f, 0.1f), 0.7f);
            p.PopTransform();
        }

        private static Box In(Box b, float l, float t, float r, float bottom) =>
            new Box(b.Left + (b.Width * l), b.Top + (b.Height * t), b.Left + (b.Width * r), b.Top + (b.Height * bottom));

        /// <summary>The game's green price pill (the owner's picture), the price in its letters; with coins, the coin before the amount.</summary>
        private static void Price(IPainter p, Box box, string price, bool coins)
        {
            Box inner = Kit.Skin(p, SkinSlices.PillGreen, box);
            PriceText(p, inner, price, coins, ShopBodyDesign.MoneyLetters);
        }

        private static void PriceText(IPainter p, Box inner, string price, bool coins, TextLook look)
        {
            if (!coins)
            {
                Label(p, price, inner, ShopBodyDesign.Price, look, 0.72f);
                return;
            }

            float coin = inner.Height * 0.86f;
            float scale = inner.Height * 0.72f / p.U(ShopBodyDesign.Price.Size);
            float tw = p.MeasureText(price, ShopBodyDesign.Price, scale);
            float total = coin + (inner.Height * 0.15f) + tw;
            float x = inner.CenterX - (total / 2f);
            Kit.Petal(p, Box.FromCenter(x + (coin / 2f), inner.CenterY, coin, coin));
            p.Text(price, x + coin + (inner.Height * 0.15f) + (tw / 2f), inner.CenterY, ShopBodyDesign.Price, look.FillTop, tw * 1.05f, scale, look);
        }

        private static void GoldButton(IPainter p, Box box, string price, bool coins = false)
        {
            Pic(p, "gold.button/" + (int)box.Width + "x" + (int)box.Height, box, (ww, hh) => UiRaster.LabSlab(ww, hh, hh * 0.42f, Rgba.FromHex("#FFC93A"), Rgba.FromHex("#FFF1A0"), Rgba.FromHex("#CF850C"), Rgba.FromHex("#6A3A06"), hh * 0.06f, hh * 0.13f, 0.5f, 0.8f));
            Box inner = new Box(box.Left + (box.Height * 0.25f), box.Top + (box.Height * 0.12f), box.Right - (box.Height * 0.25f), box.Bottom - (box.Height * 0.22f));
            PriceText(p, inner, price, coins, new TextLook(Rgba.FromHex("#7A3E06"), Rgba.FromHex("#5A2A04"), Rgba.FromHex("#FFF6C8"), 0.05f, 0f, 0f));
        }

        // ---- Popups (frames 386–405) ----

        private sealed class Content
        {
            public string Title = "";
            public string? Kind;
            public string? Caption;
            public Action<IPainter, Box>? Art;
            public bool ArtIsItems;
            public (string Icon, string Count)[] Items = Array.Empty<(string, string)>();
            public string Price = "";
            public bool Coins;
            public string? Was;
            public int Discount;
            public string? Timer;
        }

        private static Content Make(int item)
        {
            switch (item)
            {
                case 0:
                    return new Content
                    {
                        Title = PlaytestText.T("offer.bloom_pack"),
                        Art = (p, box) => Art(p, PainterBase.DecorPrefix + "offer-bloom-chest", box),
                        Items = new[] { ("coin", NumberText.Group(2500)), ("bloom_burst", PlaytestText.F("offer.times", 2)), ("return", PlaytestText.F("offer.times", 5)) },
                        Price = "$4.99", Was = "$9.99", Discount = 50, Timer = PlaytestText.F("offer.ends_in", "08:24:16"),
                    };
                case 1:
                    return new Content
                    {
                        Title = PlaytestText.T("clearing.fireflies"), Kind = "Board animation", Caption = "Plays on every level",
                        Art = (p, box) => Kit.ClearingPreview(p, box, ClearStyle.Fireflies),
                        Price = NumberText.Group(3500), Coins = true,
                    };
                case 2:
                    return new Content
                    {
                        Title = "Crowned Bloom", Kind = PlaytestText.T("purchase.avatar"), Caption = "Shown on your profile and the leaderboard",
                        Art = (p, box) =>
                        {
                            AvatarItem avatar = AvatarCatalog.Get(AvatarCatalog.Prefix + "bloom_jeweled_crown_magic") ?? AvatarCatalog.Default;
                            float side = Math.Min(box.Width, box.Height);
                            Kit.AvatarPicture(p, Box.FromCenter(box.CenterX, box.CenterY, side, side), avatar);
                        },
                        Price = NumberText.Group(1200), Coins = true,
                    };
                default:
                    return new Content
                    {
                        Title = "Booster Duo", Kind = "Pack of two", ArtIsItems = true,
                        Items = new[] { ("shuffle", PlaytestText.F("offer.times", 3)), ("extra_slot", PlaytestText.F("offer.times", 3)) },
                        Price = "$1.99", Was = "$3.99", Discount = 50,
                    };
            }
        }

        /// <summary>A popup style: how its card, title, scene, tiles, price and close look.</summary>
        private sealed class Style
        {
            public Rgba Dim;
            public float TitleRise;
            public Action<IPainter, Box> Card = (p, b) => { };
            public Func<Box, Box> Inner = b => b;
            public Action<IPainter, Box, string> Title = (p, b, t) => { };
            public Action<IPainter, Box> Scene = (p, b) => { };
            public Action<IPainter, Box> Tile = (p, b) => { };
            public TextLook CountLook = NavigationSkin.TitleLetters;
            public Rgba Ink = C.InkBrown;
            public Action<IPainter, Box, string, bool> Buy = (p, b, price, coins) => Price(p, b, price, coins);
            public bool Rows;
            public bool Medallion;
        }

        private static Style StyleOf(int style)
        {
            switch (style)
            {
                case 0:
                    // Garden wood: the plate's laminate round a cream panel, the title on the wooden sign with ivy, warm rays.
                    return new Style
                    {
                        TitleRise = 0.07f,
                        Card = (p, b) =>
                        {
                            float r = b.Width * 0.07f;
                            p.FillRound(b.Offset(0f, p.U(18f)), r, C.GardenShadow.WithAlpha(0.35f));
                            Pic(p, "pop.wood/" + (int)b.Width + "x" + (int)b.Height, b, (w, h) => UiRaster.CardFrame(w, h, r));
                        },
                        Inner = b => b.Inset(UiRaster.CardFrameBorder(b.Width)),
                        Title = (p, b, t) => Kit.WoodSign(p, b, t, PopupDesign.Title, SignDecor.Ivy),
                        Scene = (p, b) => Pic(p, "pop.wood.rays/" + (int)b.Width + "x" + (int)b.Height, b, (w, h) => UiRaster.LabRays(w, h, w * 0.06f, Rgba.FromHex("#FFF7D6"), Rgba.FromHex("#FFE194"), Rgba.FromHex("#F3D8A4"), 18, 0.5f, 0.55f)),
                        Tile = (p, b) => Kit.RaisedRow(p, b, b.Height * 0.2f),
                    };
                case 1:
                    // Candy blue: a glossy blue box, a pink ribbon for the title, a white window, sky rays.
                    return new Style
                    {
                        TitleRise = 0.09f,
                        Card = (p, b) =>
                        {
                            float r = b.Width * 0.08f;
                            p.FillRound(b.Offset(0f, p.U(18f)), r, C.GardenShadow.WithAlpha(0.35f));
                            Pic(p, "pop.candy/" + (int)b.Width + "x" + (int)b.Height, b, (w, h) => UiRaster.OfferBox(w, h, r, GardenLook.Blue, r * 1.3f, 0.3f));
                            Box panel = new Box(b.Left + (b.Width * 0.045f), b.Top + (b.Width * 0.13f), b.Right - (b.Width * 0.045f), b.Bottom - (b.Width * 0.06f));
                            p.FillRound(panel.Offset(0f, p.U(4f)), r * 0.7f, GardenLook.Blue.Line.WithAlpha(0.4f));
                            p.FillRoundGradient(panel, r * 0.7f, Rgba.FromHex("#F7FCFF"), Rgba.FromHex("#D6ECFF"));
                        },
                        Inner = b => new Box(b.Left + (b.Width * 0.045f), b.Top + (b.Width * 0.11f), b.Right - (b.Width * 0.045f), b.Bottom - (b.Width * 0.06f)),
                        Title = (p, b, t) =>
                        {
                            Box ribbon = b.Inset(-b.Width * 0.14f, -b.Height * 0.15f);
                            Pic(p, "pop.ribbon.pink/" + (int)ribbon.Width + "x" + (int)ribbon.Height, ribbon, (w, h) => UiRaster.LabRibbon(w, h, Rgba.FromHex("#FF5C8D"), Rgba.FromHex("#FFA0C0"), Rgba.FromHex("#C42A5C"), Rgba.FromHex("#6E1232")));
                            Label(p, t, new Box(ribbon.Left + (ribbon.Width * 0.2f), ribbon.Top + (ribbon.Height * 0.08f), ribbon.Right - (ribbon.Width * 0.2f), ribbon.Top + (ribbon.Height * 0.66f)), Title, new TextLook(Rgba.White, Rgba.FromHex("#FFE8F0"), Rgba.FromHex("#6E1232"), 0.08f, 0.03f, 0.1f), 0.66f);
                        },
                        Scene = (p, b) => Pic(p, "pop.sky/" + (int)b.Width + "x" + (int)b.Height, b, (w, h) => UiRaster.LabRays(w, h, w * 0.06f, Rgba.White, Rgba.FromHex("#CBEAFF"), Rgba.FromHex("#9BD2F7"), 16, 0.5f, 0.5f)),
                        Tile = (p, b) =>
                        {
                            p.FillRound(b.Offset(0f, p.U(4f)), b.Height * 0.2f, GardenLook.Blue.Line.WithAlpha(0.3f));
                            p.FillRoundGradient(b, b.Height * 0.2f, Rgba.White, Rgba.FromHex("#DCEEFF"));
                            p.StrokeRound(b, b.Height * 0.2f, p.U(3f), Rgba.FromHex("#8BBDE8"));
                        },
                        CountLook = new TextLook(Rgba.White, Rgba.FromHex("#EAF6FF"), GardenLook.Blue.Line, 0.08f, 0.03f, 0.1f),
                        Ink = GardenLook.Blue.Line,
                    };
                case 2:
                    // Sunburst stage: orange rays over the top half, the item on a stage, a big golden title over the edge.
                    return new Style
                    {
                        TitleRise = 0.1f,
                        Card = (p, b) =>
                        {
                            float r = b.Width * 0.08f;
                            p.FillRound(b.Offset(0f, p.U(18f)), r, C.GardenShadow.WithAlpha(0.35f));
                            Pic(p, "pop.stage/" + (int)b.Width + "x" + (int)b.Height, b, (w, h) => UiRaster.LabSlab(w, h, r, Rgba.FromHex("#FFF2D6"), Rgba.White, Rgba.FromHex("#E8A95C"), Rgba.FromHex("#7A3A10"), w * 0.012f, w * 0.03f, 0.5f));
                        },
                        Inner = b => b.Inset(b.Width * 0.03f),
                        Title = (p, b, t) =>
                        {
                            foreach ((float u, float v, float s) in new[] { (0.02f, 0.2f, 0.16f), (0.95f, 0.0f, 0.2f), (0.88f, 0.85f, 0.12f) })
                            {
                                float side = b.Height * s * 2.2f;
                                Pic(p, "pop.sparkle/" + (int)side, Box.FromCenter(b.Left + (b.Width * u), b.Top + (b.Height * v), side, side), (w, h) => UiRaster.LabSparkle(w, Rgba.FromHex("#FFE45C")));
                            }

                            Label(p, t, b.Inset(0f, -b.Height * 0.05f), Title, new TextLook(Rgba.FromHex("#FFF7A8"), Rgba.FromHex("#FFB52E"), Rgba.FromHex("#6A2E08"), 0.085f, 0.07f, 0.25f), 0.92f);
                        },
                        Scene = (p, b) =>
                        {
                            Pic(p, "pop.sun/" + (int)b.Width + "x" + (int)b.Height, b, (w, h) => UiRaster.LabRays(w, h, w * 0.06f, Rgba.FromHex("#FFF6B6"), Rgba.FromHex("#FFC834"), Rgba.FromHex("#FF8E2A"), 20, 0.5f, 0.5f));
                            var stage = new Box(b.Left + (b.Width * 0.18f), b.Bottom - (b.Height * 0.2f), b.Right - (b.Width * 0.18f), b.Bottom - (b.Height * 0.02f));
                            p.FillRound(stage.Offset(0f, stage.Height * 0.18f), stage.Height / 2f, Rgba.FromHex("#B8691C"));
                            p.FillRoundGradient(stage, stage.Height / 2f, Rgba.FromHex("#FFF6E2"), Rgba.FromHex("#F2D3A0"));
                        },
                        Tile = (p, b) => Pic(p, "pop.stage.tile/" + (int)b.Width + "x" + (int)b.Height, b, (w, h) => UiRaster.LabSlab(w, h, h * 0.22f, Rgba.FromHex("#FFFDF6"), Rgba.White, Rgba.FromHex("#E9C590"), Rgba.FromHex("#A0632C"), h * 0.03f, h * 0.07f, 0.4f)),
                        Ink = Rgba.FromHex("#7A3A10"),
                    };
                case 3:
                    // Royal velvet: a deep purple card in a polished gold rim, a glow and sparkles, a gold ribbon, a gold button.
                    return new Style
                    {
                        TitleRise = 0.09f,
                        Card = (p, b) =>
                        {
                            float r = b.Width * 0.08f;
                            p.FillRound(b.Offset(0f, p.U(18f)), r, C.GardenShadow.WithAlpha(0.45f));
                            Pic(p, "pop.velvet/" + (int)b.Width + "x" + (int)b.Height, b, (w, h) => UiRaster.LabChannel(w, h, r, Rgba.FromHex("#4A2206"), w * 0.01f, w * 0.03f,
                                Rgba.FromHex("#FFF4B8"), Rgba.FromHex("#FFC53A"), Rgba.FromHex("#B8680E"), Rgba.FromHex("#6A34A0"), Rgba.FromHex("#2A1050"), metal: true));
                        },
                        Inner = b => b.Inset(b.Width * 0.045f),
                        Title = (p, b, t) =>
                        {
                            Box ribbon = b.Inset(-b.Width * 0.14f, -b.Height * 0.15f);
                            Pic(p, "pop.ribbon.gold/" + (int)ribbon.Width + "x" + (int)ribbon.Height, ribbon, (w, h) => UiRaster.LabRibbon(w, h, Rgba.FromHex("#FFC53A"), Rgba.FromHex("#FFF0A0"), Rgba.FromHex("#B8680E"), Rgba.FromHex("#5A2A04")));
                            Label(p, t, new Box(ribbon.Left + (ribbon.Width * 0.2f), ribbon.Top + (ribbon.Height * 0.08f), ribbon.Right - (ribbon.Width * 0.2f), ribbon.Top + (ribbon.Height * 0.66f)), Title, new TextLook(Rgba.White, Rgba.FromHex("#FFF6D8"), Rgba.FromHex("#5A2A04"), 0.08f, 0.03f, 0.1f), 0.66f);
                        },
                        Scene = (p, b) =>
                        {
                            float side = Math.Max(b.Width, b.Height) * 1.05f;
                            Pic(p, "pop.velvet.glow/" + (int)side, Box.FromCenter(b.CenterX, b.CenterY, side, side), (w, h) => UiRaster.LabGlow(w, Rgba.FromHex("#FFD66A").WithAlpha(0.75f)));
                            foreach ((float u, float v, float s) in new[] { (0.1f, 0.2f, 0.1f), (0.88f, 0.15f, 0.08f), (0.82f, 0.78f, 0.06f), (0.16f, 0.72f, 0.07f) })
                            {
                                float sp = b.Width * s;
                                Pic(p, "pop.sparkle.w/" + (int)sp, Box.FromCenter(b.Left + (b.Width * u), b.Top + (b.Height * v), sp, sp), (w, h) => UiRaster.LabSparkle(w, Rgba.FromHex("#FFF3B0")));
                            }
                        },
                        Tile = (p, b) =>
                        {
                            Pic(p, "pop.velvet.tile/" + (int)b.Width + "x" + (int)b.Height, b, (w, h) => UiRaster.LabWell(w, h, h * 0.2f, Rgba.FromHex("#4A2580"), Rgba.FromHex("#1E0A3C"), Rgba.FromHex("#8A62C8")));
                            p.StrokeRound(b, b.Height * 0.2f, p.U(3f), Rgba.FromHex("#E8B13A"));
                        },
                        CountLook = new TextLook(Rgba.White, Rgba.FromHex("#FFF2C0"), Rgba.FromHex("#2A1050"), 0.08f, 0.03f, 0.1f),
                        Ink = Rgba.FromHex("#F3E4FF"),
                        Buy = (p, b, price, coins) => GoldButton(p, b, price, coins),
                    };
                default:
                    // Clean medallion: a light cream card, the item in a big round medallion breaking out of its top, rows.
                    return new Style
                    {
                        TitleRise = 0f,
                        Medallion = true,
                        Rows = true,
                        Card = (p, b) =>
                        {
                            float r = b.Width * 0.07f;
                            p.FillRound(b.Offset(0f, p.U(14f)).Inset(-p.U(4f), 0f), r, C.GardenShadow.WithAlpha(0.25f));
                            Pic(p, "pop.clean/" + (int)b.Width + "x" + (int)b.Height, b, (w, h) => UiRaster.LabSlab(w, h, r, Rgba.FromHex("#FFFBF0"), Rgba.White, Rgba.FromHex("#EAD3AE"), Rgba.FromHex("#B98F5A"), w * 0.006f, w * 0.022f, 0.6f));
                        },
                        Inner = b => b.Inset(b.Width * 0.05f),
                        Title = (p, b, t) => Label(p, t, b, Title, new TextLook(Rgba.FromHex("#6A3A16"), Rgba.FromHex("#4A260C"), Rgba.FromHex("#6A3A16"), 0f, 0f, 0f, Rgba.White.WithAlpha(0.8f)), 0.8f),
                        Scene = (p, b) =>
                        {
                            Pic(p, "pop.medal/" + (int)b.Width, b, (w, h) => UiRaster.LabChannel(w, h, h / 2f, Rgba.FromHex("#9A6A34"), h * 0.02f, h * 0.06f,
                                Rgba.White, Rgba.FromHex("#FFF3DA"), Rgba.FromHex("#E3C48E"), Rgba.FromHex("#FFF6C6"), Rgba.FromHex("#BFE8A6")));
                        },
                        Tile = (p, b) => Kit.RaisedRow(p, b, b.Height * 0.3f),
                    };
            }
        }

        public static void Popup(SkiaPainter p, int styleIndex, int item)
        {
            Backdrop(p, OwnerPictures.HomeGarden, 0.5f);
            // The clearing style's live preview a little into its loop, its walkers on the board.
            p.Now = 2.3f;
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            Style style = StyleOf(styleIndex);
            Content content = Make(item);
            Tag(p, safe.Left + p.U(60f), safe.Top + p.U(60f), p.U(80f), styleIndex + 1);
            float W = Math.Min(safe.Width * 0.88f, p.U(900f));
            float u = W;

            // The heights, top to bottom.
            float head = style.Medallion ? u * 0.36f : u * 0.13f;
            float titleH = style.Medallion ? u * 0.1f : 0f;
            float kindH = content.Kind != null ? u * 0.06f : 0f;
            float timerH = content.Timer != null ? u * 0.075f : 0f;
            float artH = style.Medallion ? 0f : content.ArtIsItems ? u * 0.42f : content.Items.Length > 0 ? u * 0.46f : u * 0.58f;
            float itemsH = content.ArtIsItems ? 0f : content.Items.Length == 0 ? 0f : style.Rows ? content.Items.Length * u * 0.12f : u * 0.22f;
            if (style.Medallion && content.ArtIsItems)
            {
                itemsH = content.Items.Length * u * 0.12f;
            }

            float captionH = content.Caption != null ? u * 0.07f : 0f;
            float wasH = content.Was != null ? u * 0.065f : u * 0.02f;
            float buyH = u * 0.15f;
            float foot = u * 0.07f;
            float gapH = u * 0.025f;
            float total = head + titleH + kindH + timerH + artH + itemsH + captionH + wasH + buyH + foot + (gapH * 4f);
            float medalOver = style.Medallion ? u * 0.24f : 0f;
            float titleOver = style.Medallion ? 0f : u * style.TitleRise;
            float top = safe.CenterY - ((total - medalOver - titleOver) / 2f) + Math.Max(medalOver, titleOver) / 2f;
            var card = new Box(safe.CenterX - (W / 2f), top, safe.CenterX + (W / 2f), top + total);
            style.Card(p, card);
            Box inner = style.Inner(card);
            float y = card.Top + head;

            if (style.Medallion)
            {
                float side = u * 0.56f;
                var medal = Box.FromCenter(card.CenterX, card.Top + (u * 0.06f), side, side);
                style.Scene(p, medal);
                Box hole = medal.Inset(side * 0.1f);
                if (content.ArtIsItems)
                {
                    // Two items side by side in the medallion.
                    float s = hole.Width * 0.46f;
                    Icon(p, content.Items[0].Icon, Box.FromCenter(hole.CenterX - (s * 0.42f), hole.CenterY - (s * 0.12f), s, s));
                    Icon(p, content.Items[1].Icon, Box.FromCenter(hole.CenterX + (s * 0.42f), hole.CenterY + (s * 0.12f), s, s));
                }
                else
                {
                    p.PushClipRound(hole, hole.Width / 2f);
                    content.Art?.Invoke(p, item == 0 ? hole.Inset(-hole.Width * 0.02f, hole.Width * 0.08f) : item == 2 ? hole.Inset(-hole.Width * 0.06f) : hole.Inset(hole.Width * 0.05f));
                    p.PopClip();
                }

                style.Title(p, new Box(inner.Left, y, inner.Right, y + titleH), content.Title);
                y += titleH;
            }
            else
            {
                float tw = Math.Min(W * 0.78f, p.U(680f));
                var titleBox = new Box(card.CenterX - (tw / 2f), card.Top - (u * style.TitleRise), card.CenterX + (tw / 2f), card.Top - (u * style.TitleRise) + (u * 0.15f));
                style.Title(p, titleBox, content.Title);
            }

            if (content.Kind != null)
            {
                Label(p, content.Kind, new Box(inner.Left, y, inner.Right, y + kindH), OfferLook.RowType, TextLook.Plain(style.Ink), 0.72f);
                y += kindH;
            }

            if (content.Timer != null)
            {
                OfferCards.Timer(p, Box.FromCenter(card.CenterX, y + (timerH / 2f), u * 0.52f, timerH * 0.88f), "08:24:16");
                y += timerH;
            }

            y += gapH;
            if (artH > 0f)
            {
                var art = new Box(inner.Left + (u * 0.02f), y, inner.Right - (u * 0.02f), y + artH);
                style.Scene(p, art);
                if (content.ArtIsItems)
                {
                    DuoTiles(p, style, art.Inset(u * 0.05f, u * 0.04f), content);
                }
                else if (item == 1)
                {
                    content.Art?.Invoke(p, art.Inset(u * 0.06f, u * 0.03f));
                }
                else if (item == 2)
                {
                    Box pic = Box.FromCenter(art.CenterX, art.CenterY, artH * 0.8f, artH * 0.8f);
                    content.Art?.Invoke(p, pic);
                }
                else
                {
                    content.Art?.Invoke(p, art.Inset(u * 0.06f, u * 0.02f));
                }

                if (content.Discount > 0)
                {
                    Seal(p, content.ArtIsItems ? Box.FromCenter(card.Left + (u * 0.06f), card.Top + (u * 0.1f), u * 0.2f, u * 0.2f)
                        : Box.FromCenter(art.Left + (u * 0.12f), art.Top + (u * 0.1f), u * 0.2f, u * 0.2f), content.Discount);
                }

                y += artH + gapH;
            }
            else if (content.Discount > 0)
            {
                Seal(p, Box.FromCenter(card.Left + (u * 0.12f), card.Top + (u * 0.08f), u * 0.2f, u * 0.2f), content.Discount);
            }

            if (itemsH > 0f)
            {
                var items = new Box(inner.Left + (u * 0.04f), y, inner.Right - (u * 0.04f), y + itemsH);
                if (style.Rows)
                {
                    ItemRows(p, style, items, content);
                }
                else
                {
                    ItemTiles(p, style, items, content);
                }

                y += itemsH + gapH;
            }

            if (content.Caption != null)
            {
                Label(p, content.Caption, new Box(inner.Left + (u * 0.04f), y, inner.Right - (u * 0.04f), y + captionH), OfferLook.RowType, TextLook.Plain(style.Ink), 0.6f);
                y += captionH;
            }

            if (content.Was != null)
            {
                Was(p, new Box(inner.Left, y, inner.Right, y + wasH), content.Was, style.Ink);
            }

            y += wasH + gapH;
            var buy = Box.FromCenter(card.CenterX, y + (buyH / 2f), u * 0.62f, buyH);
            style.Buy(p, buy, content.Price, content.Coins);
            Kit.RoundButton(p, card.Right - (u * 0.035f), card.Top + (u * 0.035f), p.U(OfferLook.CloseSize), "ui.close", () => { });
        }

        private static void ItemTiles(IPainter p, Style style, Box area, Content content)
        {
            int n = content.Items.Length;
            float gap = area.Width * 0.04f;
            float w = (area.Width - (gap * (n - 1))) / n;
            for (int i = 0; i < n; i++)
            {
                var tile = new Box(area.Left + (i * (w + gap)), area.Top, area.Left + (i * (w + gap)) + w, area.Bottom);
                style.Tile(p, tile);
                float icon = tile.Height * 0.52f;
                Icon(p, content.Items[i].Icon, Box.FromCenter(tile.CenterX, tile.Top + (tile.Height * 0.36f), icon, icon));
                Label(p, content.Items[i].Count, In(tile, 0.06f, 0.64f, 0.94f, 0.95f), Count, style.CountLook, 0.8f);
            }
        }

        private static void ItemRows(IPainter p, Style style, Box area, Content content)
        {
            int n = content.Items.Length;
            float h = area.Height / n;
            for (int i = 0; i < n; i++)
            {
                var row = new Box(area.Left, area.Top + (i * h) + (h * 0.08f), area.Right, area.Top + ((i + 1) * h) - (h * 0.08f));
                style.Tile(p, row);
                float icon = row.Height * 0.86f;
                Icon(p, content.Items[i].Icon, Box.FromCenter(row.Left + (row.Height * 0.8f), row.CenterY, icon, icon));
                Label(p, content.Items[i].Count, new Box(row.Left + (row.Height * 1.5f), row.Top, row.Right - (row.Height * 0.4f), row.Bottom), Count,
                    TextLook.Plain(Rgba.FromHex("#6A3A16")), 0.62f);
            }
        }

        /// <summary>A pack of two: two big tiles with a "+" between them, each its icon and count.</summary>
        private static void DuoTiles(IPainter p, Style style, Box area, Content content)
        {
            float plus = area.Width * 0.12f;
            float w = (area.Width - plus) / 2f;
            for (int i = 0; i < 2; i++)
            {
                var tile = new Box(area.Left + (i * (w + plus)), area.Top, area.Left + (i * (w + plus)) + w, area.Bottom);
                style.Tile(p, tile);
                float icon = Math.Min(tile.Width, tile.Height) * 0.62f;
                Icon(p, content.Items[i].Icon, Box.FromCenter(tile.CenterX, tile.Top + (tile.Height * 0.42f), icon, icon));
                Label(p, content.Items[i].Count, In(tile, 0.08f, 0.74f, 0.92f, 0.96f), Count, style.CountLook, 0.8f);
            }

            Label(p, "+", Box.FromCenter(area.CenterX, area.CenterY, plus, plus), Title, style.CountLook, 0.9f);
        }

        private static void Seal(IPainter p, Box box, int percent)
        {
            p.PushRotate(-12f, box.CenterX, box.CenterY);
            if (!Kit.OwnerPicture(p, PainterBase.DecorPrefix + OfferLook.SealPicture, box))
            {
                p.Picture("ui.offer.seal", box, (w, h) => UiRaster.OfferSeal(Math.Max(w, h), C.BadgeHard, C.BadgeHard.Darken(0.35f), C.CreamFace));
            }

            p.Text(PlaytestText.F("offer.percent", percent), box.CenterX, box.CenterY - (box.Height * 0.11f), Title, Letters.FillTop, box.Width * 0.7f, box.Height * 0.3f / p.U(Title.Size), Letters);
            p.Text(PlaytestText.T("offer.off"), box.CenterX, box.CenterY + (box.Height * 0.17f), Title, Letters.FillTop, box.Width * 0.6f, box.Height * 0.2f / p.U(Title.Size), Letters);
            p.PopTransform();
        }

        private static void Was(IPainter p, Box box, string was, Rgba ink)
        {
            float scale = box.Height * 0.8f / p.U(OfferLook.WasType.Size);
            p.Text(was, box.CenterX, box.CenterY, OfferLook.WasType, ink, box.Width, scale, TextLook.Plain(ink));
            float half = (p.MeasureText(was, OfferLook.WasType, scale) / 2f) + (box.Height * 0.12f);
            p.Line(box.CenterX - half, box.CenterY + (box.Height * 0.08f), box.CenterX + half, box.CenterY - (box.Height * 0.08f), box.Height * 0.1f, C.BadgeHard);
        }
    }
}
