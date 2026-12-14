using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The design lab's second round of progress bars (the owner's word of 2026-12-14 on round 1, frame 380: "too dry,
    /// even our current one came out better"), after the art director's critique: frame 410 shows five richer milestone
    /// bars for Home over Home's garden, each at Home's size at 14/25 and a smaller copy nearly full. Each has its own prize
    /// at the goal end (a gold star, the owner's flower basket, the owner's chest, Drop in a gold-ringed bubble, a gold
    /// rosette) in a glow, soft drop shadows, multi-stop materials and an inner shadow in the well; built from the owner's
    /// pictures where they fit (the plank at its own proportions, the gold tile, the flowers, ivy and sprig, the blue
    /// bubble disc, the red seal, the offer atlas' basket and chest, Drop, the sparkles, booster icons as placeholders) and
    /// the lab's own rasters (<c>UiRaster.Lab2Bars*</c>) for the rest. Preview only: the owner picks, then the pick moves
    /// into the kit.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> Lab2Bars(ContentSet content)
        {
            yield return new Fixture(410, "lab2-progress-bars", "Design lab round 2: five rich progress bars over Home's garden, booster icons as the end placeholders",
                (p, data) => Lab2BarsLab.Draw(p));
        }
    }

    /// <summary>The drawing of <see cref="Fixtures.Lab2Bars"/>.</summary>
    internal static class Lab2BarsLab
    {
        public static readonly string[] Names = { "Candy jelly", "Garden vine", "Royal treasure", "Bubbly water", "Ribbon rosette" };

        private static Rgba H(string hex) => Rgba.FromHex(hex);

        private static void Pic(IPainter p, string key, Box box, Func<int, int, byte[]> render) =>
            p.Picture("lab2bars." + key + "/" + (int)Math.Round(box.Width) + "x" + (int)Math.Round(box.Height), box, render);

        private static void Label(IPainter p, string text, Box box, TypeStyle style, TextLook look, float share) =>
            p.Text(text, box.CenterX, box.CenterY, style, look.FillTop, box.Width, box.Height * share / p.U(style.Size), look);

        private static TextLook Letters(string fillBottom, string outline) => new TextLook(Rgba.White, H(fillBottom), H(outline), 0.1f, 0.06f, 0.3f);

        /// <summary>A soft shadow under <paramref name="box"/>, dropped by <paramref name="drop"/>.</summary>
        private static void Shadow(IPainter p, string key, Box box, float radius, float drop, float alpha)
        {
            float blur = box.Height * 0.24f;
            Box s = box.Inset(-blur).Offset(0f, drop);
            Pic(p, "shadow." + key, s, (w, h) => UiRaster.Lab2BarsShadow(w, h, radius + blur, blur, alpha, H("#140C04")));
        }

        private static void Sparkle(IPainter p, float cx, float cy, float size) =>
            p.Sprite(PainterBase.DecorPrefix + "promo-daily-sparkles", Box.FromCenter(cx, cy, size, size));

        private static void Glow(IPainter p, string key, float cx, float cy, float size, Rgba color, float alpha) =>
            Pic(p, "halo." + key, Box.FromCenter(cx, cy, size, size), (w, h) => UiRaster.Lab2BarsHalo(w, color, alpha));

        /// <summary>A crop of the offer atlas (the chest, the basket) at its own aspect, fitted by width into <paramref name="cx"/>, <paramref name="bottom"/>.</summary>
        private static Box Atlas(IPainter p, string name, float cx, float bottom, float width)
        {
            float aspect = name == "chest" ? 420f / 488f : 410f / 498f;
            var box = new Box(cx - (width / 2f), bottom - (width * aspect), cx + (width / 2f), bottom);
            p.Sprite("shop/" + name, box);
            return box;
        }

        private static Box Fill(Box well, float share) => new Box(well.Left, well.Top, well.Left + Math.Max(well.Height, well.Width * share), well.Bottom);

        // ---- The frame ----

        public static void Draw(SkiaPainter p)
        {
            var screen = new Box(0f, 0f, p.Width, p.Height);
            string bg = PainterBase.BackgroundPrefix + OwnerPictures.HomeGarden;
            if (p.SpriteSize(bg) is (int Width, int Height) size)
            {
                float scale = Math.Max(screen.Width / size.Width, screen.Height / size.Height);
                p.Sprite(bg, Box.FromCenter(screen.CenterX, screen.CenterY, size.Width * scale, size.Height * scale));
            }

            p.FillRound(screen, 0f, H("#1E140C").WithAlpha(0.1f));
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            Box sign = Box.FromCenter(safe.CenterX, safe.Top + (p.Width * 0.065f), p.Width * 0.6f, p.Width * 0.104f);
            Box inner = Kit.Skin(p, SkinSlices.SignFlowers, sign);
            Label(p, "Progress bars, round 2", inner, NavigationSkin.Title, NavigationSkin.TitleLetters, 0.6f);

            float top = sign.Bottom + (p.Width * 0.03f);
            float step = (safe.Bottom - (p.Width * 0.02f) - top) / 5f;
            float width = p.Width * 0.7f, height = p.Width * 0.085f;
            for (int v = 0; v < 5; v++)
            {
                float rowTop = top + (step * v);
                float cy = rowTop + (step * 0.34f);
                var bar = Box.FromCenter(safe.CenterX + (p.Width * 0.035f), cy, width, height);
                Bar(p, v, bar, 14, 25);
                Tag(p, safe.Left + (p.Width * 0.05f), cy, p.Width * 0.066f, v + 1);
                var small = Box.FromCenter(safe.CenterX + (p.Width * 0.12f), rowTop + (step * 0.81f), width * 0.62f, height * 0.62f);
                Bar(p, v, small, 23, 25);
                Name(p, Names[v], safe.Left + (p.Width * 0.02f), small.CenterY, p.Width * 0.205f);
            }
        }

        /// <summary>The lab's numbered tag: a dark disc with a cream ring and the variant's number.</summary>
        private static void Tag(IPainter p, float cx, float cy, float size, int number)
        {
            p.FillRound(Box.FromCenter(cx, cy + (size * 0.07f), size, size), size / 2f, H("#000000").WithAlpha(0.3f));
            p.FillRound(Box.FromCenter(cx, cy, size, size), size / 2f, H("#3B2414"));
            p.StrokeCircle(cx, cy, (size / 2f) - p.U(2f), p.U(4f), H("#FFF4DC"));
            Label(p, number.ToString(), Box.FromCenter(cx, cy, size, size), NavigationSkin.Title, NavigationSkin.TitleLetters, 0.6f);
        }

        /// <summary>The variant's name on a dark pill at the small copy's left.</summary>
        private static void Name(IPainter p, string text, float left, float cy, float width)
        {
            float h = p.Width * 0.044f;
            Box pill = new Box(left, cy - (h / 2f), left + width, cy + (h / 2f));
            p.FillRound(pill, h / 2f, H("#2A170B").WithAlpha(0.72f));
            Label(p, text, pill.Inset(h * 0.35f, 0f), OfferLook.TimerType, TextLook.Plain(H("#FFF4DC")), 0.56f);
        }

        // ---- The five bars ----

        private static void Bar(IPainter p, int variant, Box bar, int done, int total)
        {
            float share = done / (float)total;
            string text = done + "/" + total;
            switch (variant)
            {
                case 0:
                    Candy(p, bar, share, text);
                    break;
                case 1:
                    Garden(p, bar, share, text);
                    break;
                case 2:
                    Royal(p, bar, share, text);
                    break;
                case 3:
                    Water(p, bar, share, text);
                    break;
                default:
                    Ribbon(p, bar, share, text);
                    break;
            }
        }

        /// <summary>
        /// 1. Candy jelly: a white rim wound with red candy-cane stripes round a plum well dusted with sugar, a solid
        /// pink jelly with a shine sweep, stars set in notches at their thresholds, a lollipop at the start, a big gold star
        /// in an orange sunburst as the prize.
        /// </summary>
        private static void Candy(IPainter p, Box bar, float share, string text)
        {
            float h = bar.Height;
            Rgba plum = H("#4A0F3A");
            Shadow(p, "candy", bar, h / 2f, h * 0.16f, 0.55f);

            // The lollipop's stick, behind its disc.
            Box left = Box.FromCenter(bar.Left + (h * 0.12f), bar.CenterY, h * 1.5f, h * 1.5f);
            p.PushRotate(-32f, left.CenterX, left.CenterY);
            p.FillRound(new Box(left.CenterX - (h * 0.1f), left.CenterY, left.CenterX + (h * 0.1f), left.CenterY + (h * 1.25f)), h * 0.1f, plum);
            p.FillRoundGradient(new Box(left.CenterX - (h * 0.065f), left.CenterY, left.CenterX + (h * 0.065f), left.CenterY + (h * 1.21f)), h * 0.065f, H("#FFFFFF"), H("#E9D6DE"));
            p.PopTransform();

            float gs = h * 1.95f;
            Box goal = Box.FromCenter(bar.Right - (h * 0.05f), bar.CenterY - (h * 0.04f), gs, gs);
            Glow(p, "candy.goal", goal.CenterX, goal.CenterY, gs * 2.1f, H("#FFD36A"), 0.75f);
            Pic(p, "candy.burst", goal.Inset(-gs * 0.55f), (w, hh) => UiRaster.Lab2BarsRays(w, H("#FFD54A"), H("#FF9A1E"), 12, 1f));

            const float o = 0.065f, r = 0.2f, l = 0.035f;
            Pic(p, "candy.frame", bar, (w, hh) => UiRaster.Lab2BarsFrame(w, hh, o, r, l, plum, H("#E7B4C8"), H("#FFF6F8"), H("#FFFFFF"), H("#2A0A20"), H("#6A1C52"), 5, stripe: H("#E8325A")));
            Box well = bar.Inset(h * (o + r + l));
            Box fill = Fill(well, share);
            Pic(p, "candy.fill", fill, (w, hh) => UiRaster.Lab2BarsJelly(w, hh, H("#FF8EC4"), H("#F2468F"), H("#C21D63"), 0.62f, 1, H("#F6639F")));

            // The stars: each in a notch cut into the top rim, a white tick down the well at its threshold.
            foreach (float u in new[] { 0.3f, 0.7f })
            {
                bool lit = share >= u;
                float x = well.Left + (well.Width * u);
                p.FillRound(new Box(x - (h * 0.035f), well.Top + 1f, x + (h * 0.035f), well.Bottom - 1f), h * 0.03f, H("#FFFFFF").WithAlpha(lit ? 0.55f : 0.75f));
                p.FillRound(new Box(x - (h * 0.2f), bar.Top - (h * 0.02f), x + (h * 0.2f), bar.Top + (h * 0.3f)), h * 0.12f, plum);
                p.FillRound(new Box(x - (h * 0.15f), bar.Top + (h * 0.04f), x + (h * 0.15f), bar.Top + (h * 0.27f)), h * 0.09f, H("#2A0A20"));
                float s = h * 0.74f;
                Box star = Box.FromCenter(x, bar.Top + (h * 0.04f), s, s);
                if (lit)
                {
                    Glow(p, "candy.star", star.CenterX, star.CenterY, s * 2.1f, H("#FFE36A"), 0.8f);
                }

                Pic(p, "candy.star." + (lit ? "on" : "off"), star, (w, hh) => lit
                    ? UiRaster.Lab2BarsStar(w, H("#D27200"), H("#FFC21A"), H("#FFF4A6"), H("#6B2A00"), false)
                    : UiRaster.Lab2BarsStar(w, H("#5A4766"), H("#9C86A8"), H("#D4C4DE"), plum, true));
            }

            // The start: a lollipop swirl.
            Shadow(p, "candy.pop", left.Inset(h * 0.12f), left.Height * 0.4f, h * 0.1f, 0.45f);
            Pic(p, "candy.pop", left, (w, hh) => UiRaster.Lab2BarsSwirl(w, H("#FF3D8B"), H("#FFF4F8"), plum));
            Kit.BoosterIcon(p, "extra_slot", left.Inset(h * 0.36f));

            // The prize: a big gold star in a glow and an orange sunburst.
            Shadow(p, "candy.goal", goal.Inset(gs * 0.22f), gs * 0.2f, h * 0.12f, 0.4f);
            Pic(p, "candy.goal", goal, (w, hh) => UiRaster.Lab2BarsStar(w, H("#C45A00"), H("#FFC21A"), H("#FFF4A6"), H("#6B2A00"), false));
            Kit.BoosterIcon(p, "shuffle", Box.FromCenter(goal.CenterX, goal.CenterY + (gs * 0.04f), gs * 0.42f, gs * 0.42f));
            Sparkle(p, goal.Right - (h * 0.05f), goal.Top + (h * 0.15f), h * 0.5f);
            Sparkle(p, goal.Left + (h * 0.12f), goal.Bottom - (h * 0.12f), h * 0.36f);
            Sparkle(p, fill.Right - (h * 0.15f), well.Top + (h * 0.02f), h * 0.32f);

            // The count on a dark pill, readable over any fill.
            Box pill = Box.FromCenter(well.CenterX + (h * 0.2f), well.CenterY, h * 2.3f, well.Height + (h * 0.14f));
            p.FillRound(pill, pill.Height / 2f, H("#4A1238").WithAlpha(0.8f));
            Label(p, text, pill.Inset(h * 0.12f, -h * 0.06f), NavigationSkin.Balance, new TextLook(Rgba.White, H("#FFE0EE"), H("#4A0F3A"), 0.1f, 0.08f, 0.3f), 0.9f);
        }

        /// <summary>
        /// 2. Garden vine: the owner's wooden plank at its own proportions round a soil well with pebbles, a lime jelly with
        /// daisies, a waving vine with leaves of three sizes over the plank's top edge and the owner's flowers on it, a cream
        /// gold-rimmed tile at the start, the owner's flower basket in a warm glow as the prize.
        /// </summary>
        private static void Garden(IPainter p, Box bar, float share, string text)
        {
            float h = bar.Height;
            Box plank = bar.Inset(-h * 0.04f, -h * 0.13f);
            float ph = plank.Height;
            Shadow(p, "garden", plank, ph / 2f, h * 0.16f, 0.55f);
            Plank(p, plank);
            Box well = new Box(plank.Left + (ph * 0.42f), plank.Top + (ph * 0.21f), plank.Right - (ph * 0.42f), plank.Bottom - (ph * 0.21f));
            Pic(p, "garden.well", well, (w, hh) => UiRaster.Lab2BarsFrame(w, hh, 0.07f, 0f, 0f, H("#2A1608"), default, default, default, H("#3B2414"), H("#5A3A22"), 3));
            Box inner = well.Inset(well.Height * 0.08f);
            Box fill = Fill(inner, share);
            Pic(p, "garden.fill", fill, (w, hh) => UiRaster.Lab2BarsJelly(w, hh, H("#D8FF9E"), H("#8EE04A"), H("#3FA82A"), -1f, 3, H("#FFFFFF")));

            // The vine along the plank's top edge, its leaves up and dipping over the plank.
            Box vine = new Box(plank.Left + (ph * 0.95f), plank.Top - (h * 0.5f), plank.Right - (ph * 1.25f), plank.Top + (h * 0.42f));
            Pic(p, "garden.vine", vine, (w, hh) => UiRaster.Lab2BarsVine(w, hh, 0, hh * 0.5f, 2, H("#4F8A1E"), H("#2F6E12"), H("#5DBB2A"), H("#B8F06A"), H("#1B4A08")));
            (float u, float dy, float s, bool m)[] blooms = { (0.16f, -0.06f, 0.6f, false), (0.47f, 0.04f, 0.72f, true), (0.86f, -0.1f, 0.54f, false) };
            foreach ((float u, float dy, float s, bool m) in blooms)
            {
                Kit.OwnerPicture(p, PainterBase.DecorPrefix + "flowers", Box.FromCenter(vine.Left + (vine.Width * u), plank.Top + (h * dy), h * s, h * s), mirror: m);
            }

            // The start: a cream tile in a gold rim, the owner's flowers at its bottom left.
            Box left = Box.FromCenter(plank.Left + (h * 0.18f), bar.CenterY, h * 1.38f, h * 1.38f);
            Shadow(p, "garden.tile", left.Inset(h * 0.1f), left.Height * 0.25f, h * 0.1f, 0.45f);
            p.Sprite(ProfileGameDesign.Gold, left);
            Kit.BoosterIcon(p, "return", left.Inset(h * 0.26f));
            Kit.OwnerPicture(p, PainterBase.DecorPrefix + "flowers", Box.FromCenter(left.Left + (h * 0.08f), left.Bottom - (h * 0.06f), h * 0.66f, h * 0.66f), mirror: true);

            // The prize: the owner's flower basket in a warm glow, a sprig over it, flowers at its two corners.
            float bw = h * 2.0f;
            float gcx = plank.Right + (h * 0.05f);
            Glow(p, "garden.goal", gcx, bar.CenterY - (h * 0.1f), h * 3.4f, H("#FFE38A"), 0.75f);
            Pic(p, "garden.burst", Box.FromCenter(gcx, bar.CenterY - (h * 0.1f), h * 3f, h * 3f), (w, hh) => UiRaster.Lab2BarsRays(w, H("#FFF6C0"), H("#FFD54A"), 14, 0.8f));
            Shadow(p, "garden.basket", Box.FromCenter(gcx, bar.Bottom + (h * 0.1f), bw * 0.8f, h * 0.36f), h * 0.18f, 0f, 0.5f);
            Box basket = Atlas(p, "basket", gcx, bar.Bottom + (h * 0.32f), bw);
            Kit.OwnerPicture(p, PainterBase.DecorPrefix + "button-leaves", Box.FromCenter(basket.Right - (h * 0.18f), basket.Top + (h * 0.05f), h * 0.85f, h * 0.85f));
            Kit.OwnerPicture(p, PainterBase.DecorPrefix + "ivy", Box.FromCenter(basket.Left + (h * 0.05f), basket.Bottom - (h * 0.2f), h * 0.7f, h * 0.7f), mirror: true);
            Sparkle(p, basket.Left + (h * 0.1f), basket.Top + (h * 0.15f), h * 0.42f);
            Sparkle(p, basket.Right + (h * 0.05f), basket.CenterY + (h * 0.2f), h * 0.3f);

            Label(p, text, Box.FromCenter(inner.CenterX, inner.CenterY, h * 2.4f, inner.Height + (h * 0.24f)), NavigationSkin.Balance, new TextLook(Rgba.White, H("#EFFFD0"), H("#173D0A"), 0.1f, 0.08f, 0.3f), 0.9f);
        }

        /// <summary>The owner's wooden plank drawn in three pieces at its own vertical scale, so its bevel and grain survive.</summary>
        private static void Plank(IPainter p, Box box)
        {
            string name = PainterBase.DecorPrefix + "ui9-plank";
            if (p.SpriteSize(name) is not (int sw, int sh))
            {
                Kit.Skin(p, SkinSlices.Plank, box);
                return;
            }

            float s = box.Height / sh;
            float cap = sh * 0.62f;
            float cw = cap * s;
            p.SpritePart(name, new Box(0f, 0f, cap, sh), new Box(box.Left, box.Top, box.Left + cw, box.Bottom));
            p.SpritePart(name, new Box(cap, 0f, sw - cap, sh), new Box(box.Left + cw - 0.5f, box.Top, box.Right - cw + 0.5f, box.Bottom));
            p.SpritePart(name, new Box(sw - cap, 0f, sw, sh), new Box(box.Right - cw, box.Top, box.Right, box.Bottom));
        }

        /// <summary>
        /// 3. Royal treasure: a bevelled brushed-gold frame round tufted purple velvet with gold buttons, a faceted ruby
        /// fill, ruby milestones in gold bezels (dim gems before they are reached), a crown set on the frame over the count,
        /// a ruby medal at the start, the owner's treasure chest on a gold end cap in a gold sunburst as the prize.
        /// </summary>
        private static void Royal(IPainter p, Box bar, float share, string text)
        {
            float h = bar.Height;
            Rgba line = H("#3A1804");
            Pic(p, "royal.plate", bar.Inset(-h * 0.1f).Offset(0f, h * 0.06f), (w, hh) => UiRaster.Lab2BarsShadow(w, hh, hh / 2f, hh * 0.18f, 0.5f, H("#120A02")));
            Shadow(p, "royal", bar, h / 2f, h * 0.16f, 0.5f);

            // The end cap behind the chest, in a sunburst.
            float cs = h * 1.6f;
            Box cap = Box.FromCenter(bar.Right - (h * 0.2f), bar.CenterY, cs, cs);
            Glow(p, "royal.goal", cap.CenterX, cap.CenterY - (h * 0.2f), h * 3.4f, H("#FFD86A"), 0.65f);
            Pic(p, "royal.burst", Box.FromCenter(cap.CenterX, cap.CenterY - (h * 0.2f), h * 3.1f, h * 3.1f), (w, hh) => UiRaster.Lab2BarsRays(w, H("#FFF0A0"), H("#FFC93C"), 16, 0.85f));

            const float o = 0.055f, r = 0.22f, l = 0.04f;
            Pic(p, "royal.frame", bar, (w, hh) => UiRaster.Lab2BarsFrame(w, hh, o, r, l, line, H("#D08C1E"), H("#F5C542"), H("#FFF6C2"), H("#3C1460"), H("#6A2FA0"), 1, true, H("#FFC93A")));
            Box well = bar.Inset(h * (o + r + l));
            Box fill = Fill(well, share);
            Pic(p, "royal.fill", fill, (w, hh) => UiRaster.Lab2BarsJelly(w, hh, H("#FF6B8A"), H("#D91848"), H("#8E0A2C"), 0.5f, 5, default));
            foreach (float u in new[] { 0.18f, 0.35f, 0.65f, 0.82f })
            {
                bool lit = share >= u;
                float s = h * 0.46f;
                Box gem = Box.FromCenter(well.Left + (well.Width * u), bar.Bottom - (h * 0.13f), s, s);
                Pic(p, "royal.gem." + (lit ? "on" : "off"), gem, (w, hh) => lit
                    ? UiRaster.Lab2BarsGem(w, H("#5E0016"), H("#B0002A"), H("#FF6A86"), false, line, H("#D08C1E"), H("#F5C542"), H("#FFF6C2"))
                    : UiRaster.Lab2BarsGem(w, H("#4A3442"), H("#7A5A6A"), H("#A88C9C"), false, line, H("#D08C1E"), H("#F5C542"), H("#FFF6C2")));
                if (lit)
                {
                    Sparkle(p, gem.Left + (s * 0.3f), gem.Top + (s * 0.25f), s * 0.6f);
                }
            }

            // The crown set on the frame's top edge.
            Box crown = new Box(bar.CenterX - (h * 0.6f), bar.Top - (h * 0.7f), bar.CenterX + (h * 0.6f), bar.Top + (h * 0.24f));
            Pic(p, "royal.crown", crown, (w, hh) => UiRaster.Lab2BarsCrown(w, hh, line, H("#D08C1E"), H("#F5C542"), H("#FFF6C2"), H("#E0103A"), H("#14A85A")));

            // The start: a big ruby in a gold bezel.
            Box left = Box.FromCenter(bar.Left + (h * 0.1f), bar.CenterY, h * 1.5f, h * 1.5f);
            Shadow(p, "royal.medal", left.Inset(h * 0.12f), left.Height * 0.4f, h * 0.1f, 0.45f);
            Pic(p, "royal.medal", left, (w, hh) => UiRaster.Lab2BarsGem(w, H("#5E0016"), H("#C8103A"), H("#FF7A96"), false, line, H("#D08C1E"), H("#F5C542"), H("#FFF6C2")));
            Kit.BoosterIcon(p, "shuffle", left.Inset(h * 0.36f));

            // The prize: the owner's chest on the gold cap, with a contact shadow.
            Pic(p, "royal.cap", cap, (w, hh) => UiRaster.Lab2BarsMedal(w, 0.3f, line, H("#D08C1E"), H("#F5C542"), H("#FFF6C2"), H("#8E52C8"), H("#3C1460"), metal: true));
            float chw = h * 1.95f;
            Shadow(p, "royal.chest", Box.FromCenter(cap.CenterX + (h * 0.05f), cap.Bottom - (h * 0.12f), chw * 0.8f, h * 0.3f), h * 0.15f, 0f, 0.55f);
            Box chest = Atlas(p, "chest", cap.CenterX + (h * 0.05f), cap.Bottom + (h * 0.12f), chw);
            Sparkle(p, chest.Right - (h * 0.1f), chest.Top + (h * 0.12f), h * 0.5f);
            Sparkle(p, chest.Left + (h * 0.05f), chest.Top + (h * 0.3f), h * 0.32f);
            Sparkle(p, fill.Right - (h * 0.25f), well.CenterY, h * 0.32f);
            Label(p, text, new Box(well.Left + h, well.Top - (h * 0.02f), well.Right - h, well.Bottom + (h * 0.2f)), NavigationSkin.Balance, new TextLook(Rgba.White, H("#FFE9A0"), H("#3A1804"), 0.11f, 0.09f, 0.35f), 0.92f);
        }

        /// <summary>
        /// 4. Bubbly water: a cream rim with a light-blue glass edge round a deep glass well, deep water with caustics and
        /// big rising bubbles and a foaming wave front throwing drops, a glass highlight over the whole tube, the owner's
        /// blue bubble discs at the ends, the goal's in a gold ring of twinkles and a cyan glow, Drop standing in front of it.
        /// </summary>
        private static void Water(IPainter p, Box bar, float share, string text)
        {
            float h = bar.Height;
            Rgba navy = H("#0D3470");
            Shadow(p, "water", bar, h / 2f, h * 0.16f, 0.5f);
            const float o = 0.06f, r = 0.13f, l = 0.07f;
            Pic(p, "water.frame", bar, (w, hh) => UiRaster.Lab2BarsFrame(w, hh, o, r, l, navy, H("#D9B77E"), H("#FFF1D2"), H("#FFFFFF"), H("#041A3C"), H("#0C3C78"), 2, inner: H("#CFF3FF")));
            Box well = bar.Inset(h * (o + r + l));
            Box fill = Fill(well, share);
            Pic(p, "water.fill", fill, (w, hh) => UiRaster.Lab2BarsJelly(w, hh, H("#8BEBFF"), H("#22B5F0"), H("#0A6FC2"), -1f, 2, default, wave: true));
            Box streak = new Box(well.Left + (h * 0.12f), well.Top + (well.Height * 0.05f), well.Right - (h * 0.12f), well.Top + (well.Height * 0.3f));
            Pic(p, "water.streak", streak, (w, hh) => UiRaster.Lab2BarsStreak(w, hh, 0.6f));

            // A trail of soap bubbles rising out of the water.
            (float bx, float by, float bs)[] rising = { (0.18f, -0.62f, 0.3f), (0.3f, -0.95f, 0.2f), (0.42f, -0.7f, 0.16f), (0.08f, -1.05f, 0.14f) };
            foreach ((float bx, float by, float bs) in rising)
            {
                Box bub = Box.FromCenter(well.Left + ((fill.Right - well.Left) * bx * 1.6f), bar.Top + (h * (by + 0.25f)), h * bs, h * bs);
                Pic(p, "water.bubble", bub, (w, hh) => UiRaster.Lab2BarsBubble(w, navy));
            }

            // Drops thrown up and back from the wave front.
            (float dx, float dy, float s)[] drops = { (-0.12f, -0.62f, 0.3f), (0.2f, -0.86f, 0.22f), (-0.42f, -0.92f, 0.17f) };
            foreach ((float dx, float dy, float s) in drops)
            {
                Box drop = Box.FromCenter(fill.Right + (h * dx), bar.Top + (h * (dy + 0.3f)), h * s, h * s * 1.35f);
                Pic(p, "water.drop", drop, (w, hh) => UiRaster.Lab2BarsDrop(w, hh, H("#3CC0F6"), H("#C8F8FF"), H("#0F5BC4"), navy));
            }

            Box left = Box.FromCenter(bar.Left + (h * 0.08f), bar.CenterY, h * 1.45f, h * 1.45f);
            Shadow(p, "water.disc", left.Inset(h * 0.1f), left.Height * 0.4f, h * 0.1f, 0.45f);
            p.Sprite(PainterBase.DecorPrefix + "bubble-disc", left);
            Kit.BoosterIcon(p, "extra_slot", left.Inset(h * 0.3f));

            // The goal: a disc in a gold ring of twinkles and a cyan glow, Drop in front of it.
            Box right = Box.FromCenter(bar.Right - (h * 0.02f), bar.CenterY - (h * 0.05f), h * 1.7f, h * 1.7f);
            Glow(p, "water.goal", right.CenterX, right.CenterY, h * 3.6f, H("#5FDCFF"), 1f);
            Shadow(p, "water.goal", right.Inset(h * 0.1f), right.Height * 0.4f, h * 0.12f, 0.45f);
            p.Sprite(PainterBase.DecorPrefix + "bubble-disc", right);
            Box ring = right.Inset(-h * 0.1f);
            Pic(p, "water.ring", ring, (w, hh) => UiRaster.Lab2BarsRing(w, 0.16f, H("#5A3206"), H("#D08C1E"), H("#F5C542"), H("#FFF6C2"), 8));
            float dh = h * 1.55f, dw = dh * 512f / 576f;
            p.PushClipRound(right.Inset(h * 0.12f), right.Width / 2f);
            p.Sprite("3d/drop-cheer", new Box(right.CenterX - (dw / 2f), right.Bottom - (dh * 0.86f), right.CenterX + (dw / 2f), right.Bottom + (dh * 0.14f)));
            p.PopClip();
            Sparkle(p, right.Right - (h * 0.05f), right.Top + (h * 0.05f), h * 0.46f);
            Sparkle(p, right.Left - (h * 0.05f), right.Bottom - (h * 0.15f), h * 0.32f);

            // Soap bubbles gathering round the goal.
            (float bx, float by, float bs)[] bubbles = { (-1.05f, -0.75f, 0.36f), (-0.7f, -1.05f, 0.24f), (0.95f, 0.55f, 0.3f), (-1.25f, 0.62f, 0.22f) };
            foreach ((float bx, float by, float bs) in bubbles)
            {
                Box bub = Box.FromCenter(right.CenterX + (h * bx), right.CenterY + (h * by), h * bs, h * bs);
                Pic(p, "water.bubble", bub, (w, hh) => UiRaster.Lab2BarsBubble(w, navy));
            }

            float tx = share < 0.7f ? well.Left + (well.Width * 0.77f) : well.CenterX;
            Label(p, text, Box.FromCenter(tx, well.CenterY, h * 2.4f, well.Height + (h * 0.24f)), NavigationSkin.Balance, new TextLook(Rgba.White, H("#DDF4FF"), H("#0D3470"), 0.11f, 0.09f, 0.35f), 0.95f);
        }

        /// <summary>
        /// 5. Ribbon rosette: a shaded satin ribbon a little taller than the bar, folding at its ends and stitched, a gold
        /// candy fill in a berry well, the count on the owner's red seal riding the fill's front (centred once past 70%), a
        /// cream-and-pink rosette at the start and a gold rosette as the prize, each with its own tails.
        /// </summary>
        private static void Ribbon(IPainter p, Box bar, float share, string text)
        {
            float h = bar.Height;
            Rgba wine = H("#5E0B1E");
            Box ribbon = new Box(bar.Left - (h * 0.3f), bar.CenterY - (h * 0.8f), bar.Right + (h * 0.3f), bar.CenterY + (h * 0.8f));
            Shadow(p, "ribbon", ribbon.Inset(h * 0.1f, h * 0.1f), h * 0.2f, h * 0.16f, 0.5f);

            Box left = Box.FromCenter(bar.Left - (h * 0.05f), bar.CenterY, h * 1.5f, h * 1.5f);
            Box right = Box.FromCenter(bar.Right + (h * 0.05f), bar.CenterY, h * 1.8f, h * 1.8f);
            Glow(p, "ribbon.goal", right.CenterX, right.CenterY, h * 3.2f, H("#FFD36A"), 0.6f);
            foreach ((Box end, bool goal) in new[] { (left, false), (right, true) })
            {
                Box tails = new Box(end.CenterX - (end.Width * 0.42f), end.CenterY, end.CenterX + (end.Width * 0.42f), end.Bottom + (end.Height * 0.34f));
                Pic(p, "ribbon.tails." + goal, tails, (w, hh) => goal
                    ? UiRaster.Lab2BarsTails(w, hh, H("#E5476F"), H("#FF8FAE"), H("#A3234A"), wine)
                    : UiRaster.Lab2BarsTails(w, hh, H("#FF8FB0"), H("#FFD6E2"), H("#C2456A"), wine));
            }

            Pic(p, "ribbon.band", ribbon, (w, hh) => UiRaster.Lab2BarsSatin(w, hh, H("#FF8FAE"), H("#E5476F"), H("#A3234A"), H("#B8325A"), wine));
            const float o = 0.065f, r = 0.19f, l = 0.035f;
            Pic(p, "ribbon.frame", bar, (w, hh) => UiRaster.Lab2BarsFrame(w, hh, o, r, l, wine, H("#DDA062"), H("#FFF0CC"), H("#FFFFFF"), H("#2E0614"), H("#5A1030")));
            Box well = bar.Inset(h * (o + r + l));
            Box fill = Fill(well, share);
            Pic(p, "ribbon.fill", fill, (w, hh) => UiRaster.Lab2BarsJelly(w, hh, H("#FFE27A"), H("#FFC23C"), H("#E07E10"), 0.3f, 1, H("#FFD25E")));

            foreach ((Box end, bool goal) in new[] { (left, false), (right, true) })
            {
                Shadow(p, "ribbon.rosette", end.Inset(end.Width * 0.12f), end.Width * 0.38f, h * 0.1f, 0.45f);
                Pic(p, "ribbon.rosette." + goal, end, (w, hh) => goal
                    ? UiRaster.Lab2BarsMedal(w, 0.3f, H("#6B2A00"), H("#C46A00"), H("#FFC93A"), H("#FFF6C0"), H("#FFF6F8"), H("#FFB3C4"), 18, true)
                    : UiRaster.Lab2BarsMedal(w, 0.3f, H("#7A1934"), H("#E5476F"), H("#FF9FBC"), H("#FFE2EA"), H("#FFFBF2"), H("#FFE0C8"), 16));
            }

            Kit.BoosterIcon(p, "return", left.Inset(h * 0.36f));
            Kit.BoosterIcon(p, "bloom_burst", right.Inset(h * 0.4f));
            Sparkle(p, right.Right - (h * 0.1f), right.Top + (h * 0.1f), h * 0.46f);
            Sparkle(p, right.Left + (h * 0.05f), right.Top + (h * 0.2f), h * 0.3f);

            // The count on the owner's red seal: riding the fill's front, centred once the fill passes 70%.
            float s = h * 1.62f;
            float cx = share > 0.7f ? bar.CenterX : Math.Max(bar.Left + (bar.Width * 0.24f), Math.Min(bar.Right - (bar.Width * 0.3f), fill.Right));
            Box seal = Box.FromCenter(cx, bar.CenterY, s, s);
            Shadow(p, "ribbon.seal", seal.Inset(s * 0.12f), s * 0.38f, h * 0.1f, 0.45f);
            p.Sprite(PainterBase.DecorPrefix + "offer-seal", seal);
            Label(p, text, seal.Inset(s * 0.17f, s * 0.22f), NavigationSkin.Balance, new TextLook(Rgba.White, H("#FFE6B0"), H("#5E0B1E"), 0.11f, 0.08f, 0.3f), 0.86f);
        }
    }
}
