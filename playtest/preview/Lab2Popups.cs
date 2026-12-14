using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The design lab's second round of popups (the owner, 2026-12-14: round one's popups were "too dry, even our current
    /// one came out better"), redone after the art director's notes: five styles, each with the four contents of round one
    /// (an offer, a skin, an avatar, a pack of two), frames 416–435 (416 + style × 4 + content). Every style keeps what
    /// makes the current offer card good (the owner's scene full-bleed under the title, the scrim, a big ray burst behind
    /// the card, warm tiles with dark-outlined numerals, the owner's green pill with a shine sweep, "Maybe later" under the
    /// card) and varies the composition: 1 the enriched offer card in honey wood with brass studs and the owner's sign;
    /// 2 a domed golden vault on tufted velvet, the lotus rising behind its ribbon, an ivy vine up its side; 3 a flower
    /// market stall under a striped awning on wooden poles, potted flowers at its foot; 4 a sky card the item breaks out
    /// of, the title on a cloud; 5 a fairy night in an engraved silver frame with moonstones, the moon and an aurora.
    /// Preview only: the owner picks, then the pick moves into the kit.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> Lab2Popups(ContentSet content)
        {
            for (int s = 0; s < Lab2PopupsLab.Styles.Length; s++)
            {
                for (int c = 0; c < Lab2PopupsLab.Contents.Length; c++)
                {
                    int style = s, item = c;
                    yield return new Fixture(416 + (s * Lab2PopupsLab.Contents.Length) + c, "lab2-popup-" + (s + 1) + "-" + Lab2PopupsLab.Contents[c],
                        "Design lab round 2: popup style " + (s + 1) + " (" + Lab2PopupsLab.Styles[s] + "), " + Lab2PopupsLab.Contents[c],
                        (p, data) => Lab2PopupsLab.Popup(p, style, item));
                }
            }
        }
    }

    /// <summary>The second round's popups (see <see cref="Fixtures.Lab2Popups"/>).</summary>
    internal static class Lab2PopupsLab
    {
        public static readonly string[] Styles = { "garden festival", "golden lotus vault", "flower market", "sky breakout", "fairy night" };
        public static readonly string[] Contents = { "offer", "skin", "avatar", "duo" };

        private static TypeStyle Title => NavigationSkin.Title;
        private static TypeStyle Count => OfferLook.CountType;
        private static TypeStyle Small => OfferLook.RowType;

        private static Rgba H(string hex) => Rgba.FromHex(hex);

        // ---- Shared drawing ----

        private static void Pic(IPainter p, string key, Box box, Func<int, int, float, byte[]> render)
        {
            if (box.Width < 1f || box.Height < 1f)
            {
                return;
            }

            float bw = box.Width;
            p.Picture("lab2popups." + key, box, (w, h) => render(w, h, w / bw));
        }

        private static string K(Box b) => (int)b.Width + "x" + (int)b.Height;

        private static string C(Rgba c) => c.R + "." + c.G + "." + c.B + "." + c.A;

        private static void Frame(IPainter p, string key, Box box, UiRaster.Lab2PopupsFrameLook look) =>
            Pic(p, "frame." + key + "/" + K(box), box, (w, h, k) =>
            {
                var scaled = new UiRaster.Lab2PopupsFrameLook
                {
                    Radius = look.Radius * k, Outline = look.Outline * k, Rim = look.Rim * k, Inner = look.Inner * k, RimKind = look.RimKind,
                    Line = look.Line, RimLight = look.RimLight, RimMid = look.RimMid, RimDark = look.RimDark, Stripe = look.Stripe,
                    StripeWidth = look.StripeWidth * k, InnerLine = look.InnerLine, PanelTop = look.PanelTop, PanelBottom = look.PanelBottom,
                    PanelKind = look.PanelKind, Pattern = look.Pattern, Pattern2 = look.Pattern2, PatternSize = look.PatternSize * k,
                    Shadow = look.Shadow, ShadowColor = look.ShadowColor, Studs = look.Studs, StudsMid = look.StudsMid, Stud = look.Stud,
                    BevelStrength = look.BevelStrength, Shape = look.Shape, Arch = look.Arch * k, Notch = look.Notch * k, Vignette = look.Vignette,
                    Engrave = look.Engrave, GoldLine = look.GoldLine,
                };
                return UiRaster.Lab2PopupsFrame(w, h, scaled);
            });

        private static void Gloss(IPainter p, string key, Box box, float radius, Rgba face, Rgba light, Rgba dark, Rgba line, float outline, float depth, float gloss = 0.55f) =>
            Pic(p, "gloss." + key + "/" + K(box), box, (w, h, k) => UiRaster.Lab2PopupsGloss(w, h, radius * k, face, light, dark, line, outline * k, depth * k, gloss));

        private static void Label(IPainter p, string text, Box box, TypeStyle style, TextLook look, float share = 0.8f) =>
            p.Text(text, box.CenterX, box.CenterY, style, look.FillTop, box.Width, box.Height * share / p.U(style.Size), look);

        /// <summary>A picture by name, its aspect kept, standing on the box's bottom (or centred).</summary>
        private static Box Art(IPainter p, string name, Box box, bool bottom = true, bool mirror = false, bool turn = false)
        {
            if (p.SpriteSize(name) is (int Width, int Height) size)
            {
                float scale = Math.Min(box.Width / size.Width, box.Height / size.Height);
                float w = size.Width * scale, h = size.Height * scale;
                float top = bottom ? box.Bottom - h : box.CenterY - (h / 2f);
                var at = new Box(box.CenterX - (w / 2f), top, box.CenterX + (w / 2f), top + h);
                Kit.OwnerPicture(p, name, at, mirror, turn);
                return at;
            }

            return box;
        }

        /// <summary>A picture covering <paramref name="box"/>, anchored at (<paramref name="focusX"/>, <paramref name="focusY"/>) of its size.</summary>
        private static void Cover(IPainter p, string name, Box box, float focusX, float focusY, float zoom = 1f)
        {
            if (p.SpriteSize(name) is (int Width, int Height) size)
            {
                float scale = Math.Max(box.Width / size.Width, box.Height / size.Height) * zoom;
                float sw = box.Width / scale, sh = box.Height / scale;
                float sx = Math.Max(0f, Math.Min(size.Width - sw, (size.Width * focusX) - (sw / 2f)));
                float sy = Math.Max(0f, Math.Min(size.Height - sh, (size.Height * focusY) - (sh / 2f)));
                p.SpritePart(name, new Box(sx, sy, sx + sw, sy + sh), box);
            }
        }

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

        private static void Tag(IPainter p, float cx, float cy, float size, int number)
        {
            p.FillRound(Box.FromCenter(cx, cy + (size * 0.06f), size, size), size / 2f, H("#000000").WithAlpha(0.3f));
            p.FillRound(Box.FromCenter(cx, cy, size, size), size / 2f, H("#3B2414"));
            p.StrokeCircle(cx, cy, size / 2f - p.U(2f), p.U(4f), H("#FFF6E0"));
            Label(p, number.ToString(), Box.FromCenter(cx, cy, size, size), Title, NavigationSkin.TitleLetters, 0.6f);
        }

        private static void Glow(IPainter p, float cx, float cy, float size, Rgba color)
        {
            Box b = Box.FromCenter(cx, cy, size, size);
            Pic(p, "glow." + C(color) + "/" + (int)size, b, (w, h, k) => UiRaster.LabGlow(w, color));
        }

        /// <summary>The owner's four-point sparkle (or the drawn one).</summary>
        private static void Sparkle(IPainter p, float cx, float cy, float size, Rgba? tint = null)
        {
            Box b = Box.FromCenter(cx, cy, size, size);
            string name = PainterBase.DecorPrefix + "promo-daily-sparkles";
            if (tint == null && p.HasSprite(name))
            {
                p.Sprite(name, b);
                return;
            }

            Rgba color = tint ?? H("#FFF2A8");
            Pic(p, "sparkle." + C(color) + "/" + (int)size, b, (w, h, k) => UiRaster.Lab2PopupsSparkle(w, color));
        }

        /// <summary>A ray burst, its rays turned a little with the time, so it pulses and turns.</summary>
        private static void Burst(IPainter p, float cx, float cy, float size, Rgba color, int count, float strength)
        {
            float pulse = 1f + (0.035f * (float)Math.Sin(p.Now * 2.4f));
            size *= pulse;
            Box b = Box.FromCenter(cx, cy, size, size);
            p.PushRotate(p.Now * 6f, cx, cy);
            Pic(p, "burst." + C(color) + "." + count + "." + (int)(strength * 100) + "/" + (int)size, b, (w, h, k) => UiRaster.Lab2PopupsBurst(w, color, count, strength));
            p.PopTransform();
        }

        /// <summary>A firefly: a wide soft halo, a bright glow and a white-hot core.</summary>
        private static void Firefly(IPainter p, float cx, float cy, float size)
        {
            Glow(p, cx, cy, size * 2.6f, H("#C8FF6A").WithAlpha(0.45f));
            Glow(p, cx, cy, size, H("#F0FF9A"));
            p.FillCircle(cx, cy, size * 0.12f, H("#FFFFF2"));
        }

        /// <summary>A cluster of fireflies round (cx, cy): one big, the others smaller, spread over <paramref name="spread"/>.</summary>
        private static void Fireflies(IPainter p, float cx, float cy, float spread, float size, int count, int seed)
        {
            var rng = new Random(seed);
            for (int i = 0; i < count; i++)
            {
                float a = (float)(rng.NextDouble() * Math.PI * 2.0);
                float r = spread * (i == 0 ? 0f : 0.35f + (0.65f * (float)rng.NextDouble()));
                float s = size * (i == 0 ? 1f : 0.3f + (0.55f * (float)rng.NextDouble()));
                float drift = (float)Math.Sin((p.Now * 1.7f) + i) * spread * 0.06f;
                Firefly(p, cx + ((float)Math.Cos(a) * r), cy + ((float)Math.Sin(a) * r) + drift, s);
            }
        }

        /// <summary>A shine sweep: a slanted white band (and a thin one after it) across a button, clipped to its face.</summary>
        private static void Shine(IPainter p, Box box, float radius, float at = 0.28f, float alpha = 0.32f)
        {
            p.PushClipRound(box, radius);
            float x = box.Left + (box.Width * at), w = box.Height * 0.36f, s = box.Height * 0.5f;
            float[] pts = { x + s, box.Top, x + s + w, box.Top, x - s + w, box.Bottom, x - s, box.Bottom };
            p.FillPolygon(pts, 0, 4, Rgba.White.WithAlpha(alpha));
            float x2 = x + (w * 1.6f);
            float[] pts2 = { x2 + s, box.Top, x2 + s + (w * 0.35f), box.Top, x2 - s + (w * 0.35f), box.Bottom, x2 - s, box.Bottom };
            p.FillPolygon(pts2, 0, 4, Rgba.White.WithAlpha(alpha * 0.7f));
            p.PopClip();
        }

        /// <summary>The title letter by letter along an arch whose middle stands highest (as the owner's offer sign).</summary>
        private static void Arched(IPainter p, string text, Box box, float arch, TextLook look)
        {
            TypeStyle style = Title;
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

        /// <summary>A ribbon with curled tails (<see cref="UiRaster.Lab2pRibbon"/>), the title arched along its band.</summary>
        private static void Ribbon(IPainter p, string key, Box box, string text, Rgba face, Rgba light, Rgba dark, Rgba line, Rgba trim, TextLook look, float arch = 0.2f)
        {
            Pic(p, "ribbon2." + key + "/" + K(box), box, (w, h, k) => UiRaster.Lab2pRibbon(w, h, face, light, dark, line, trim, arch));
            // The band: from 15% to 85% of the width, half the height, its top arched down toward its ends by arch × height.
            var band = new Box(box.Left + (box.Width * 0.21f), box.Top + (box.Height * 0.085f), box.Right - (box.Width * 0.21f), box.Top + (box.Height * 0.5f));
            Arched(p, text, band, box.Height * arch * 0.4f, look);
        }

        private static void PriceText(IPainter p, Box inner, string price, bool coins, TextLook look)
        {
            if (!coins)
            {
                Label(p, price, inner, ShopBodyDesign.Price, look, 0.8f);
                return;
            }

            float coin = inner.Height * 0.95f;
            float scale = inner.Height * 0.8f / p.U(ShopBodyDesign.Price.Size);
            float tw = p.MeasureText(price, ShopBodyDesign.Price, scale);
            float total = coin + (inner.Height * 0.15f) + tw;
            float x = inner.CenterX - (total / 2f);
            Kit.Petal(p, Box.FromCenter(x + (coin / 2f), inner.CenterY, coin, coin));
            p.Text(price, x + coin + (inner.Height * 0.15f) + (tw / 2f), inner.CenterY, ShopBodyDesign.Price, look.FillTop, tw * 1.05f, scale, look);
        }

        private static void Was(IPainter p, Box box, string was, Rgba ink, Rgba strike)
        {
            float scale = box.Height * 0.8f / p.U(OfferLook.WasType.Size);
            p.Text(was, box.CenterX, box.CenterY, OfferLook.WasType, ink, box.Width, scale, TextLook.Plain(ink) with { Emboss = null });
            float half = (p.MeasureText(was, OfferLook.WasType, scale) / 2f) + (box.Height * 0.12f);
            p.Line(box.CenterX - half, box.CenterY + (box.Height * 0.12f), box.CenterX + half, box.CenterY - (box.Height * 0.12f), box.Height * 0.12f, strike);
        }

        /// <summary>The owner's red seal with the discount: "50%" over "OFF" (big) or "−50%".</summary>
        private static void OwnerSeal(IPainter p, Box box, int percent, bool big)
        {
            p.PushRotate(-12f, box.CenterX, box.CenterY);
            Art(p, PainterBase.DecorPrefix + "offer-seal", box, bottom: false);
            TextLook look = NavigationSkin.TitleLetters;
            if (big)
            {
                p.Text(PlaytestText.F("offer.percent", percent), box.CenterX, box.CenterY - (box.Height * 0.1f), Title, look.FillTop, box.Width * 0.66f, box.Height * 0.3f / p.U(Title.Size), look);
                p.Text(PlaytestText.T("offer.off"), box.CenterX, box.CenterY + (box.Height * 0.17f), Title, look.FillTop, box.Width * 0.56f, box.Height * 0.21f / p.U(Title.Size), look);
            }
            else
            {
                p.Text(PlaytestText.F("offer.minus", percent), box.CenterX, box.CenterY, Title, look.FillTop, box.Width * 0.7f, box.Height * 0.3f / p.U(Title.Size), look);
            }

            p.PopTransform();
        }

        /// <summary>A pill with the time left (the stopwatch, "Ends in 08:24:16") or a short text.</summary>
        private static void Pill(IPainter p, Box box, string? text, Rgba fill, Rgba rim, Rgba ink)
        {
            p.FillRound(box.Offset(0f, box.Height * 0.08f), box.Height / 2f, H("#000000").WithAlpha(0.28f));
            p.FillRound(box, box.Height / 2f, rim);
            p.FillRoundGradient(box.Inset(box.Height * 0.07f), box.Height * 0.43f, fill.Lighten(0.14f), fill);
            p.FillRound(new Box(box.Left + (box.Height * 0.4f), box.Top + (box.Height * 0.14f), box.Right - (box.Height * 0.4f), box.Top + (box.Height * 0.32f)), box.Height * 0.09f, Rgba.White.WithAlpha(0.14f));
            Box t = box;
            if (text == null)
            {
                float icon = box.Height * 0.86f;
                Box watch = Box.FromCenter(box.Left + (box.Height * 0.56f), box.CenterY - (box.Height * 0.03f), icon, icon);
                p.Picture("ui.offer.stopwatch", watch, (w, h) => UiRaster.Stopwatch(Math.Max(w, h), H("#FFC53A"), H("#FFF6E0"), H("#3B2414")));
                t = new Box(watch.Right + (box.Height * 0.1f), box.Top, box.Right - (box.Height * 0.32f), box.Bottom);
                text = PlaytestText.F("offer.ends_in", "08:24:16");
            }
            else
            {
                t = box.Inset(box.Height * 0.5f, 0f);
            }

            p.Text(text, t.CenterX, t.CenterY, OfferLook.TimerType, ink, t.Width, box.Height * 0.56f / p.U(OfferLook.TimerType.Size), TextLook.Plain(ink) with { Emboss = null });
        }

        /// <summary>A string of festival flags drooping from (x0, y0) to (x1, y1), each flag shaded and outlined.</summary>
        private static void Bunting(IPainter p, float x0, float y0, float x1, float y1, float sag, int flags, float size, int seed)
        {
            Rgba[] colors = { H("#FF5A6E"), H("#FFC531"), H("#4AB4FF"), H("#6BD84A"), H("#FF7AC0"), H("#A77BFF") };
            Rgba line = H("#5A2C0C");
            (float X, float Y) At(float t) => (x0 + ((x1 - x0) * t), y0 + ((y1 - y0) * t) + (sag * 4f * t * (1f - t)));
            int n = 30;
            for (int i = 0; i < n; i++)
            {
                (float ax, float ay) = At(i / (float)n);
                (float bx, float by) = At((i + 1) / (float)n);
                p.Line(ax, ay, bx, by, size * 0.07f, line);
            }

            for (int f = 0; f < flags; f++)
            {
                float t0 = (f + 0.1f) / flags, t1 = (f + 0.9f) / flags;
                (float ax, float ay) = At(t0);
                (float bx, float by) = At(t1);
                float mx = (ax + bx) / 2f, my = (ay + by) / 2f;
                float sway = (float)Math.Sin((p.Now * 2.2f) + f) * size * 0.08f;
                float tx = mx + sway, ty = my + size;
                Rgba c = colors[(f + seed) % colors.Length];
                float[] tri = { ax, ay, bx, by, tx, ty };
                p.FillPolygon(new[] { ax, ay + (size * 0.08f), bx, by + (size * 0.08f), tx, ty + (size * 0.08f) }, 0, 3, H("#000000").WithAlpha(0.18f));
                p.FillPolygon(tri, 0, 3, c);
                p.FillPolygon(new[] { mx, my, bx, by, tx, ty }, 0, 3, c.Darken(0.16f));
                p.FillPolygon(new[] { ax + ((bx - ax) * 0.12f), ay + (size * 0.1f), mx, my + (size * 0.1f), ax + ((tx - ax) * 0.45f), ay + ((ty - ay) * 0.45f) }, 0, 3, Rgba.White.WithAlpha(0.35f));
                p.StrokePolygon(tri, 0, 3, size * 0.06f, line);
                p.FillCircle(ax, ay, size * 0.06f, line);
            }
        }

        /// <summary>A brass (or silver) stud.</summary>
        private static void Stud(IPainter p, float cx, float cy, float size, Rgba face, Rgba light, Rgba dark, Rgba line, float glow = 0f)
        {
            float s = glow > 0f ? size * 3.6f : size;
            Pic(p, "stud." + C(face) + C(line) + "." + (int)(glow * 100) + "/" + (int)s, Box.FromCenter(cx, cy, s, s), (w, h, k) => UiRaster.Lab2pStud(w, face, light, dark, line, glow));
        }

        /// <summary>Studs along the card's sides, evenly spaced between its corners, in the middle of its rim.</summary>
        private static void Studs(IPainter p, Box card, float rimMid, float corner, int perSide, int perTop, float size, Rgba face, Rgba light, Rgba dark, Rgba line, float glow = 0f)
        {
            for (int i = 0; i < perSide; i++)
            {
                float y = card.Top + corner + ((card.Height - (2f * corner)) * (i + 0.5f) / perSide);
                Stud(p, card.Left + rimMid, y, size, face, light, dark, line, glow);
                Stud(p, card.Right - rimMid, y, size, face, light, dark, line, glow);
            }

            for (int i = 0; i < perTop; i++)
            {
                float x = card.Left + corner + ((card.Width - (2f * corner)) * (i + 0.5f) / perTop);
                Stud(p, x, card.Bottom - rimMid, size, face, light, dark, line, glow);
            }
        }

        private static void Cloud(IPainter p, Box box, int kind, Rgba shade, Rgba rim, Rgba line, float lineShare = 0.012f) =>
            Pic(p, "cloud2." + kind + "." + C(shade) + C(line) + "/" + K(box), box, (w, h, k) => UiRaster.Lab2pCloud(w, h, kind, shade, rim, line, lineShare));

        private static void Bubble(IPainter p, float cx, float cy, float size) =>
            Pic(p, "bubble2/" + (int)size, Box.FromCenter(cx, cy, size, size), (w, h, k) => UiRaster.Lab2pBubble(w));

        /// <summary>A pink petal drifting, turned.</summary>
        private static void Petal(IPainter p, float cx, float cy, float size, float turn)
        {
            p.PushRotate(turn, cx, cy);
            p.FillRound(Box.FromCenter(cx, cy + (size * 0.08f), size, size * 0.56f), size * 0.28f, H("#7A0A3A").WithAlpha(0.25f));
            p.FillRoundGradient(Box.FromCenter(cx, cy, size, size * 0.56f), size * 0.28f, H("#FFD6E6"), H("#FF7AA8"));
            p.FillRound(Box.FromCenter(cx - (size * 0.12f), cy - (size * 0.08f), size * 0.4f, size * 0.14f), size * 0.07f, Rgba.White.WithAlpha(0.6f));
            p.PopTransform();
        }

        // ---- The contents (as round one's) ----

        private sealed class Content
        {
            public string Title = "";
            public string? Kind;
            public string? Caption;
            public (string Icon, string Count)[] Items = Array.Empty<(string, string)>();
            public string Price = "";
            public bool Coins;
            public string? Was;
            public int Discount;
            public bool Timer;
        }

        private static Content Make(int item)
        {
            switch (item)
            {
                case 0:
                    return new Content
                    {
                        Title = PlaytestText.T("offer.bloom_pack"),
                        Items = new[] { ("coin", NumberText.Group(2500)), ("bloom_burst", PlaytestText.F("offer.times", 2)), ("return", PlaytestText.F("offer.times", 5)) },
                        Price = "$4.99", Was = "$9.99", Discount = 50, Timer = true,
                    };
                case 1:
                    return new Content { Title = PlaytestText.T("clearing.fireflies"), Kind = "Board animation", Caption = "Plays on every level", Price = NumberText.Group(3500), Coins = true };
                case 2:
                    return new Content { Title = "Crowned Bloom", Kind = PlaytestText.T("purchase.avatar"), Caption = "Shown on your profile and the leaderboard", Price = NumberText.Group(1200), Coins = true };
                default:
                    return new Content
                    {
                        Title = "Booster Duo", Kind = "Pack of two",
                        Items = new[] { ("shuffle", PlaytestText.F("offer.times", 3)), ("extra_slot", PlaytestText.F("offer.times", 3)) },
                        Price = "$1.99", Was = "$3.99", Discount = 50,
                    };
            }
        }

        // ---- The styles ----

        /// <summary>Where the parts of one popup lie (set by <see cref="Popup"/>).</summary>
        private sealed class Layout
        {
            public float U;
            public Box Card;
            public Box Panel;
            public Box Scene;
            public Box Item;
            public Box TitleBox;
            public int Index;
        }

        private sealed class Style
        {
            public Rgba Scrim = H("#000000");
            public float ScrimAlpha = 0.55f;

            /// <summary>The frame's thickness (outline + rim + inner line) as a share of the card's width.</summary>
            public float Rim = 0.07f;

            /// <summary>How far down the panel the item area starts (room for the sign and the timer), share of the width.</summary>
            public float TopClear = 0.2f;

            /// <summary>How far the title rises over the card's top, share of the width (room above the card).</summary>
            public float Over = 0.14f;

            /// <summary>The item breaks out over the card's top and the title sits under the scene.</summary>
            public bool Breakout;

            public Rgba BurstColor = H("#FFE9A8");
            public int BurstRays = 22;
            public Action<IPainter, Layout> Back = (p, l) => { };
            public Action<IPainter, Layout> Card = (p, l) => { };
            public Action<IPainter, Layout, int> Scene = (p, l, item) => { };
            public Action<IPainter, Layout> SceneFront = (p, l) => { };

            /// <summary>The panel's colour where the scene fades into it (transparent: no fade).</summary>
            public Rgba Fade = H("#FFF3DF");
            public float FadeHeight = 0.08f;
            public Action<IPainter, Layout> SceneEdge = (p, l) => { };
            public Action<IPainter, Layout> Front = (p, l) => { };
            public Action<IPainter, Layout, string> Title = (p, l, t) => { };
            public Action<IPainter, Box, string?> Pill = (p, b, t) => Lab2PopupsLab.Pill(p, b, t, H("#3B2414").WithAlpha(0.92f), H("#3B2414"), H("#FFF6E0"));
            public Action<IPainter, Box, int> Tile = (p, b, i) => { };
            public float TileRadius = 0.2f;
            public Action<IPainter, Box, int> Plate = (p, b, i) => { };
            public TextLook CountLook = new TextLook(H("#FFFDF4"), H("#FFEFD0"), H("#4A2208"), 0.13f, 0.05f, 0.2f);
            public Action<IPainter, Box, int, bool> Seal = (p, b, pc, big) => OwnerSeal(p, b, pc, big);
            public Action<IPainter, Box, string, bool> Buy = (p, b, price, coins) => GreenPill(p, b, price, coins);
            public Action<IPainter, Box> Medal = (p, b) => { };
            public Action<IPainter, Box> Window = (p, b) => { };
            public Action<IPainter, Box, Action> Under = (p, b, draw) => draw();
            public Rgba Ink = H("#7A3A10");
            public Rgba Strike = H("#E0283C");
            public TextLook CaptionLook = TextLook.Plain(H("#7A3A10"));
            public Rgba ItemGlow = H("#FFF6C8").WithAlpha(0.85f);
            public TextLook LaterLook = NavigationSkin.TitleLetters;
        }

        /// <summary>The owner's green pill with a shine sweep and the price.</summary>
        private static void GreenPill(IPainter p, Box b, string price, bool coins)
        {
            Glow(p, b.CenterX, b.CenterY, b.Width * 1.05f, H("#B8FF7A").WithAlpha(0.35f));
            Box inner = Kit.Skin(p, SkinSlices.PillGreen, b);
            Shine(p, b.Inset(b.Height * 0.1f, b.Height * 0.1f), b.Height * 0.4f, 0.2f, 0.26f);
            PriceText(p, inner, price, coins, ShopBodyDesign.MoneyLetters);
        }

        private static Style StyleOf(int s) => s switch
        {
            0 => Garden(),
            1 => Vault(),
            2 => Market(),
            3 => Sky(),
            _ => Night(),
        };

        // 1. Garden festival: the current offer card enriched: honey laminate wood with a gold bevel line and brass studs
        // round a cream-to-peach panel with a soft vignette, the owner's sign with its pink ribbons, the owner's scene of rays
        // full-bleed with festival flags strung across it, the owner's ivy where the frame meets the sign and flowers at the
        // bottom corners, warm peach tiles with thin wooden rims and studs.
        private static Style Garden()
        {
            Rgba line = H("#5A2E0A");
            return new Style
            {
                Rim = 0.072f, TopClear = 0.2f, Over = 0.15f,
                BurstColor = H("#FFE7A0"),
                Card = (p, l) =>
                {
                    float u = l.U;
                    p.FillRound(l.Card.Offset(0f, u * 0.03f).Inset(u * 0.01f, 0f), u * 0.08f, H("#1E0E04").WithAlpha(0.5f));
                    Frame(p, "garden", l.Card, new UiRaster.Lab2PopupsFrameLook
                    {
                        RimKind = 1, Radius = u * 0.075f, Outline = u * 0.009f, Rim = u * 0.05f, Inner = u * 0.013f, Line = line,
                        RimLight = H("#FFE4A8"), RimMid = H("#E6A04E"), RimDark = H("#9A5818"), InnerLine = H("#6A3A10"), GoldLine = H("#FFD86A"),
                        PanelTop = H("#FFF8E8"), PanelBottom = H("#FFDDB6"), Shadow = 0.3f, ShadowColor = H("#B8763A"), Vignette = 0.22f, BevelStrength = 0.75f,
                    });
                    Studs(p, l.Card, u * 0.034f, u * 0.16f, 5, 3, u * 0.03f, H("#F2B42E"), H("#FFF2A0"), H("#8A4E08"), H("#4A2606"));
                    foreach ((float x, float y) in new[] { (l.Card.Left, l.Card.Top), (l.Card.Right, l.Card.Top), (l.Card.Left, l.Card.Bottom), (l.Card.Right, l.Card.Bottom) })
                    {
                        Stud(p, x + ((x < l.Card.CenterX ? 1f : -1f) * u * 0.045f), y + ((y < l.Card.CenterY ? 1f : -1f) * u * 0.045f), u * 0.04f, H("#F2B42E"), H("#FFF2A0"), H("#8A4E08"), H("#4A2606"));
                    }
                },
                Scene = (p, l, item) =>
                {
                    Cover(p, PainterBase.DecorPrefix + "offer-rays", l.Scene, 0.5f, 1f);
                    float u = l.U;
                    Bunting(p, l.Scene.Left - (u * 0.01f), l.Scene.Top + (u * 0.04f), l.Scene.CenterX - (u * 0.25f), l.Scene.Top + (u * 0.15f), u * 0.04f, 4, u * 0.065f, 0);
                    Bunting(p, l.Scene.CenterX + (u * 0.25f), l.Scene.Top + (u * 0.15f), l.Scene.Right + (u * 0.01f), l.Scene.Top + (u * 0.04f), u * 0.04f, 4, u * 0.065f, 2);
                },
                Fade = H("#FFEBD0"),
                Front = (p, l) =>
                {
                    float u = l.U;
                    float s = u * 0.3f;
                    // The owner's ivy where the frame meets the sign, flowers at the bottom corners, mirrored.
                    Art(p, PainterBase.DecorPrefix + "ivy", Box.FromCenter(l.Card.Left + (u * 0.06f), l.Card.Top + (u * 0.05f), s, s), bottom: false, mirror: true);
                    Art(p, PainterBase.DecorPrefix + "ivy", Box.FromCenter(l.Card.Right - (u * 0.06f), l.Card.Top + (u * 0.05f), s, s), bottom: false);
                    Art(p, PainterBase.DecorPrefix + "flowers", Box.FromCenter(l.Card.Left + (u * 0.04f), l.Card.Bottom - (u * 0.04f), s, s), bottom: false);
                    Art(p, PainterBase.DecorPrefix + "flowers", Box.FromCenter(l.Card.Right - (u * 0.04f), l.Card.Bottom - (u * 0.04f), s, s), bottom: false, mirror: true);
                },
                Title = (p, l, t) =>
                {
                    float u = l.U;
                    float w = u * 0.96f, h = w / OfferLook.SignAspect;
                    var sign = new Box(l.Card.CenterX - (w / 2f), l.Card.Top - (h * 0.5f), l.Card.CenterX + (w / 2f), l.Card.Top + (h * 0.5f));
                    Art(p, PainterBase.DecorPrefix + "offer-sign", sign, bottom: false);
                    var text = new Box(sign.Left + (w * OfferLook.SignTextLeft), sign.Top + (h * OfferLook.SignTextTop), sign.Left + (w * OfferLook.SignTextRight), sign.Top + (h * OfferLook.SignTextBottom));
                    Arched(p, t, text, w * OfferLook.SignArch, NavigationSkin.TitleLetters);
                    Sparkle(p, sign.Left + (w * 0.1f), sign.Top - (u * 0.02f), u * 0.07f);
                    Sparkle(p, sign.Right - (w * 0.06f), sign.Top + (u * 0.01f), u * 0.05f);
                },
                Tile = (p, b, i) => Pic(p, "tile.garden/" + K(b), b, (w, h, k) => UiRaster.Lab2pTile(w, h, h * 0.2f, H("#6A3A10"), H("#E2A35A"), H("#FFE2A8"), H("#A0601E"),
                    H("#FFF3E2"), H("#FFD5A6"), 0.06f, 0.4f, true, H("#FFD45A"))),
                Medal = (p, b) => Frame(p, "garden.medal", b, new UiRaster.Lab2PopupsFrameLook
                {
                    RimKind = 1, Radius = b.Width / 2f, Outline = b.Width * 0.018f, Rim = b.Width * 0.075f, Inner = b.Width * 0.02f, Line = line, RimLight = H("#FFE8B4"),
                    RimMid = H("#EDB062"), RimDark = H("#A8641E"), InnerLine = H("#6A3A10"), GoldLine = H("#FFD86A"), PanelTop = Rgba.Transparent, Shadow = 0.45f,
                    ShadowColor = H("#2A1004"), Studs = true, StudsMid = true, Stud = H("#F2B42E"), BevelStrength = 0.75f,
                }),
                Window = (p, b) => Frame(p, "garden.window", b, new UiRaster.Lab2PopupsFrameLook
                {
                    RimKind = 1, Radius = b.Width * 0.06f, Outline = b.Width * 0.01f, Rim = b.Width * 0.035f, Inner = b.Width * 0.01f, Line = line, RimLight = H("#FFE8B4"),
                    RimMid = H("#EDB062"), RimDark = H("#A8641E"), InnerLine = H("#6A3A10"), GoldLine = H("#FFD86A"), PanelTop = Rgba.Transparent, Shadow = 0.45f, ShadowColor = H("#2A1004"),
                    BevelStrength = 0.75f,
                }),
                SceneFront = (p, l) =>
                {
                    Sparkle(p, l.Item.Right - (l.U * 0.12f), l.Item.Top + (l.U * 0.06f), l.U * 0.075f);
                    Sparkle(p, l.Item.Right - (l.U * 0.05f), l.Item.Top + (l.U * 0.14f), l.U * 0.045f);
                },
                Ink = H("#8A4A1A"),
                CaptionLook = new TextLook(H("#7A3A10"), H("#5A2A0A"), H("#7A3A10"), 0f, 0f, 0f, Rgba.White.WithAlpha(0.8f)),
            };
        }

        // 2. Golden lotus vault: a domed card in polished gold round tufted purple velvet, the sunny scene filling its dome,
        // the item on a velvet cushion, a crimson ribbon with curled tails across the dome's top and the owner's lotus rising
        // behind it in a golden glow, an ivy vine with the owner's flowers climbing its left side, one coin pile at its foot,
        // lavender tiles with cream plates, the owner's green pill set in a gold ring.
        private static Style Vault()
        {
            Rgba line = H("#3A1804");
            Rgba velvet = H("#4E2290");
            return new Style
            {
                Scrim = H("#0C0416"), ScrimAlpha = 0.62f,
                Rim = 0.082f, TopClear = 0.3f, Over = 0.24f,
                BurstColor = H("#FFD96A"), BurstRays = 18,
                Card = (p, l) =>
                {
                    float u = l.U;
                    p.FillRound(l.Card.Offset(0f, u * 0.03f).Inset(u * 0.01f, u * 0.2f), u * 0.08f, H("#000000").WithAlpha(0.45f));
                    Frame(p, "vault", l.Card, new UiRaster.Lab2PopupsFrameLook
                    {
                        Shape = 1, Arch = l.Card.Width / 2f, RimKind = 2, Radius = u * 0.06f, Outline = u * 0.01f, Rim = u * 0.058f, Inner = u * 0.014f, Line = line,
                        RimLight = H("#FFF6C8"), RimMid = H("#F2B232"), RimDark = H("#8E4E08"), InnerLine = H("#2A0A04"), GoldLine = H("#FFE27A"),
                        PanelTop = H("#7A44C2"), PanelBottom = H("#4A1E8A"), PanelKind = 2, Pattern = H("#24094E"), Pattern2 = H("#FFD45A"), PatternSize = u * 0.13f,
                        Shadow = 0.5f, ShadowColor = H("#12041F"), Vignette = 0.3f, BevelStrength = 0.8f,
                    });
                },
                Under = (p, panel, draw) =>
                {
                    // The dome's clip: a round rectangle whose radius is half its width gives the half circle.
                    p.PushClipRound(new Box(panel.Left, panel.Top, panel.Right, panel.Top + (panel.Width * 2f)), panel.Width / 2f);
                    draw();
                    p.PopClip();
                },
                Scene = (p, l, item) =>
                {
                    Cover(p, PainterBase.DecorPrefix + "offer-rays", l.Scene, 0.5f, 1f);
                    Glow(p, l.Scene.CenterX, l.Scene.Bottom - (l.Scene.Height * 0.35f), l.Scene.Width * 1.1f, H("#FFE27A").WithAlpha(0.6f));
                    if (item == 0 || item == 2)
                    {
                        // A crimson velvet cushion with gold piping and tassels for the item to stand on.
                        float u = l.U;
                        var cushion = new Box(l.Scene.Left + (l.Scene.Width * 0.14f), l.Scene.Bottom - (u * 0.12f), l.Scene.Right - (l.Scene.Width * 0.14f), l.Scene.Bottom - (u * 0.02f));
                        p.FillRound(cushion.Offset(0f, u * 0.015f), cushion.Height / 2f, H("#2A0410").WithAlpha(0.5f));
                        p.FillRound(cushion.Inset(-u * 0.01f), cushion.Height / 2f, H("#5A2004"));
                        p.FillRoundGradient(cushion.Inset(-u * 0.004f), cushion.Height / 2f, H("#FFE27A"), H("#C88A12"));
                        p.FillRoundGradient(cushion.Inset(u * 0.008f), cushion.Height / 2f, H("#F0506A"), H("#8A0A26"));
                        p.FillRound(new Box(cushion.Left + (cushion.Width * 0.12f), cushion.Top + (cushion.Height * 0.16f), cushion.Right - (cushion.Width * 0.12f), cushion.Top + (cushion.Height * 0.36f)), cushion.Height * 0.1f, Rgba.White.WithAlpha(0.32f));
                        foreach (float x in new[] { cushion.Left + (u * 0.02f), cushion.Right - (u * 0.02f) })
                        {
                            p.Line(x, cushion.CenterY, x, cushion.Bottom + (u * 0.03f), u * 0.008f, H("#C88A12"));
                            Gloss(p, "tassel", Box.FromCenter(x, cushion.Bottom + (u * 0.035f), u * 0.03f, u * 0.045f), u * 0.012f, H("#F2B232"), H("#FFF6C8"), H("#8E4E08"), line, u * 0.003f, u * 0.004f);
                        }
                    }
                },
                Fade = Rgba.Transparent,
                SceneEdge = (p, l) =>
                {
                    // A gilded ledge where the dome's scene meets the velvet.
                    float u = l.U;
                    var ledge = new Box(l.Panel.Left - (u * 0.005f), l.Scene.Bottom - (u * 0.012f), l.Panel.Right + (u * 0.005f), l.Scene.Bottom + (u * 0.022f));
                    Gloss(p, "vault.ledge", ledge, u * 0.01f, H("#F2B232"), H("#FFF6C8"), H("#8E4E08"), line, u * 0.004f, u * 0.006f, 0.6f);
                },
                Back = (p, l) =>
                {
                    float u = l.U;
                    // The lotus rising behind the ribbon in a golden glow.
                    Glow(p, l.Card.CenterX, l.Card.Top - (u * 0.06f), u * 0.75f, H("#FFE27A").WithAlpha(0.8f));
                },
                Title = (p, l, t) =>
                {
                    float u = l.U;
                    Art(p, PainterBase.DecorPrefix + "promo-noads-lotus", Box.FromCenter(l.Card.CenterX, l.Card.Top - (u * 0.1f), u * 0.4f, u * 0.4f), bottom: false);
                    var ribbon = new Box(l.Card.CenterX - (u * 0.56f), l.Card.Top - (u * 0.035f), l.Card.CenterX + (u * 0.56f), l.Card.Top + (u * 0.2f));
                    Ribbon(p, "vault", ribbon, t, H("#D8283E"), H("#FF7A86"), H("#7A0A1C"), H("#2A0408"), H("#FFC83A"),
                        new TextLook(H("#FFFCE8"), H("#FFE08A"), H("#4A0410"), 0.09f, 0.035f, 0.2f), 0.34f);
                    Sparkle(p, l.Card.CenterX - (u * 0.2f), l.Card.Top - (u * 0.2f), u * 0.07f);
                    Sparkle(p, l.Card.CenterX + (u * 0.22f), l.Card.Top - (u * 0.16f), u * 0.05f);
                    Sparkle(p, l.Card.CenterX + (u * 0.14f), l.Card.Top - (u * 0.28f), u * 0.04f);
                },
                Pill = (p, b, t) => Lab2PopupsLab.Pill(p, b, t, H("#2A0C58"), H("#F2B232"), H("#FFF2C8")),
                Front = (p, l) =>
                {
                    float u = l.U;
                    Box c = l.Card;
                    // An ivy vine climbing the left side of the frame, the owner's flowers on it.
                    Rgba stem = H("#3E8A1E"), stemLine = H("#1E4A0A");
                    float x0 = c.Left + (u * 0.035f), y0 = c.Bottom - (u * 0.06f), y1 = c.Top + (c.Height * 0.36f);
                    int n = 40;
                    var pts = new List<(float X, float Y)>();
                    for (int i = 0; i <= n; i++)
                    {
                        float t = i / (float)n;
                        pts.Add((x0 + ((float)Math.Sin(t * Math.PI * 3.2f) * u * 0.028f), y0 + ((y1 - y0) * t)));
                    }

                    for (int i = 0; i < n; i++)
                    {
                        p.Line(pts[i].X, pts[i].Y, pts[i + 1].X, pts[i + 1].Y, u * 0.02f, stemLine);
                    }

                    for (int i = 0; i < n; i++)
                    {
                        p.Line(pts[i].X, pts[i].Y, pts[i + 1].X, pts[i + 1].Y, u * 0.012f, stem);
                    }

                    Art(p, PainterBase.DecorPrefix + "button-leaves", Box.FromCenter(pts[n].X + (u * 0.02f), pts[n].Y - (u * 0.02f), u * 0.17f, u * 0.17f), bottom: false, mirror: true);
                    Art(p, PainterBase.DecorPrefix + "ivy", Box.FromCenter(pts[n * 2 / 3].X + (u * 0.01f), pts[n * 2 / 3].Y, u * 0.17f, u * 0.17f), bottom: false, mirror: true);
                    Art(p, PainterBase.DecorPrefix + "ivy", Box.FromCenter(pts[n / 3].X, pts[n / 3].Y, u * 0.15f, u * 0.15f), bottom: false);
                    Art(p, PainterBase.DecorPrefix + "flowers", Box.FromCenter(c.Left + (u * 0.04f), c.Bottom - (u * 0.05f), u * 0.27f, u * 0.27f), bottom: false);
                    // One coin pile spilling from the bottom-right corner.
                    Art(p, PainterBase.DecorPrefix + "shop-coins-3", Box.FromCenter(c.Right - (u * 0.03f), c.Bottom - (u * 0.04f), u * 0.24f, u * 0.24f), bottom: false, mirror: true);
                },
                Tile = (p, b, i) => Pic(p, "tile.vault/" + K(b), b, (w, h, k) => UiRaster.Lab2pTile(w, h, h * 0.2f, H("#2A0A04"), H("#F2B232"), H("#FFF6C0"), H("#8E4E08"),
                    H("#A27AE8"), H("#7444C0"), 0.065f, 0.35f, false, Rgba.White)),
                Plate = (p, b, i) =>
                {
                    float s = b.Width * 0.62f;
                    var plate = Box.FromCenter(b.CenterX, b.Top + (b.Height * 0.4f), s, s);
                    p.FillCircle(plate.CenterX, plate.CenterY + (s * 0.04f), s / 2f, H("#2A0C58").WithAlpha(0.45f));
                    p.FillCircle(plate.CenterX, plate.CenterY, s / 2f, H("#FFE7A8"));
                    p.FillCircle(plate.CenterX, plate.CenterY, s * 0.46f, H("#FFF6E2"));
                },
                CountLook = new TextLook(H("#FFFDF0"), H("#FFE9B0"), H("#2A0C58"), 0.13f, 0.05f, 0.25f),
                Buy = (p, b, price, coins) =>
                {
                    Glow(p, b.CenterX, b.CenterY, b.Width * 1.2f, H("#FFD45A").WithAlpha(0.5f));
                    Box ring = b.Inset(-b.Height * 0.08f);
                    Gloss(p, "vault.ring", ring, ring.Height / 2f, H("#F2B232"), H("#FFF6C8"), H("#8E4E08"), line, ring.Height * 0.05f, ring.Height * 0.06f, 0.6f);
                    GreenPill(p, b, price, coins);
                },
                Medal = (p, b) => Frame(p, "vault.medal", b, new UiRaster.Lab2PopupsFrameLook
                {
                    RimKind = 2, Radius = b.Width / 2f, Outline = b.Width * 0.018f, Rim = b.Width * 0.075f, Inner = b.Width * 0.014f, Line = line, RimLight = H("#FFF6C8"),
                    RimMid = H("#F2B232"), RimDark = H("#8E4E08"), InnerLine = H("#2A0A04"), GoldLine = H("#FFE27A"), PanelTop = Rgba.Transparent, Shadow = 0.5f, ShadowColor = H("#0A0214"),
                    Studs = true, StudsMid = true, Stud = H("#FF4A5A"), BevelStrength = 0.8f,
                }),
                Window = (p, b) => Frame(p, "vault.window", b, new UiRaster.Lab2PopupsFrameLook
                {
                    RimKind = 2, Radius = b.Width * 0.06f, Outline = b.Width * 0.01f, Rim = b.Width * 0.035f, Inner = b.Width * 0.008f, Line = line, RimLight = H("#FFF6C8"),
                    RimMid = H("#F2B232"), RimDark = H("#8E4E08"), InnerLine = H("#2A0A04"), PanelTop = Rgba.Transparent, Shadow = 0.5f, ShadowColor = H("#0A0214"), BevelStrength = 0.8f,
                }),
                Ink = H("#6A3A10"),
                CaptionLook = new TextLook(H("#6A3A10"), H("#4A2208"), H("#6A3A10"), 0f, 0f, 0f, Rgba.White.WithAlpha(0.7f)),
                ItemGlow = H("#FFE27A").WithAlpha(0.85f),
            };
        }

        // 3. Flower market: a wooden stall under a green-and-cream striped awning on two wooden poles with gold finials, the
        // title on the awning's pink valance, the garden scene behind the counter, cream tiles with pastel rims on a wooden
        // shelf, the owner's flowers in terracotta pots at its foot, a few pink petals drifting.
        private static Style Market()
        {
            Rgba line = H("#4A2608");
            return new Style
            {
                Rim = 0.058f, TopClear = 0.29f, Over = 0.2f,
                BurstColor = H("#FFF0B8"), BurstRays = 26,
                Back = (p, l) =>
                {
                    float u = l.U;
                    // The poles behind the stall, their finials over the awning.
                    foreach (float x in new[] { l.Card.Left - (u * 0.022f), l.Card.Right + (u * 0.022f) })
                    {
                        var pole = new Box(x - (u * 0.03f), l.Card.Top - (u * 0.2f), x + (u * 0.03f), l.Card.Bottom + (u * 0.03f));
                        Gloss(p, "market.pole", pole, u * 0.03f, H("#B06E30"), H("#F2BE7A"), H("#6A3A10"), line, u * 0.007f, 0f, 0.3f);
                        Stud(p, x, pole.Top - (u * 0.015f), u * 0.075f, H("#F2B42E"), H("#FFF2A0"), H("#8A4E08"), line);
                    }
                },
                Card = (p, l) =>
                {
                    float u = l.U;
                    p.FillRound(l.Card.Offset(0f, u * 0.03f).Inset(u * 0.01f, 0f), u * 0.05f, H("#1E0E04").WithAlpha(0.45f));
                    Frame(p, "market", l.Card, new UiRaster.Lab2PopupsFrameLook
                    {
                        RimKind = 1, Radius = u * 0.04f, Outline = u * 0.009f, Rim = u * 0.04f, Inner = u * 0.009f, Line = line,
                        RimLight = H("#FFE0A8"), RimMid = H("#D99A52"), RimDark = H("#8E5420"), InnerLine = H("#5A2E0A"), GoldLine = H("#FFE2A0"),
                        PanelTop = H("#FFFAEE"), PanelBottom = H("#FFE4C2"), Shadow = 0.25f, ShadowColor = H("#A8703A"), Vignette = 0.2f, BevelStrength = 0.7f,
                    });
                },
                Scene = (p, l, item) =>
                {
                    Cover(p, PainterBase.DecorPrefix + "offer-rays", l.Scene, 0.5f, 1f);
                    if (item == 2)
                    {
                        // A wooden crate for the portrait to stand on.
                        float u = l.U;
                        var crate = new Box(l.Scene.CenterX - (u * 0.24f), l.Scene.Bottom - (u * 0.1f), l.Scene.CenterX + (u * 0.24f), l.Scene.Bottom + (u * 0.02f));
                        Gloss(p, "market.crate", crate, u * 0.015f, H("#D99A52"), H("#FFE0A8"), H("#8E5420"), line, u * 0.006f, u * 0.02f, 0.3f);
                        p.Line(crate.Left + (u * 0.02f), crate.CenterY, crate.Right - (u * 0.02f), crate.CenterY, u * 0.006f, H("#8E5420"));
                    }
                },
                SceneEdge = (p, l) =>
                {
                    // The awning's shadow over the top of the stall.
                    p.FillRoundGradient(new Box(l.Panel.Left, l.Panel.Top, l.Panel.Right, l.Panel.Top + (l.U * 0.3f)), 0f, H("#5A2A0A").WithAlpha(0.35f), H("#5A2A0A").WithAlpha(0f));
                },
                Fade = H("#FFF3DE"),
                Title = (p, l, t) =>
                {
                    float u = l.U;
                    var awning = new Box(l.Card.Left - (u * 0.07f), l.Card.Top - (u * 0.18f), l.Card.Right + (u * 0.07f), l.Card.Top + (u * 0.2f));
                    p.FillRoundGradient(new Box(awning.Left + (u * 0.03f), awning.Bottom - (u * 0.06f), awning.Right - (u * 0.03f), awning.Bottom + (u * 0.03f)), u * 0.02f, H("#3A1A04").WithAlpha(0.35f), H("#3A1A04").WithAlpha(0f));
                    Pic(p, "awning2/" + K(awning), awning, (w, h, k) => UiRaster.Lab2pAwning(w, h, 7, H("#6CC24A"), H("#FFF6E0"), H("#F2588E"), H("#FFA2C2"), H("#3A1A04"), 0.5f));
                    float roofB = awning.Top + (awning.Height * 0.5f);
                    float valB = awning.Bottom - (awning.Height * 0.12f);
                    var text = new Box(awning.Left + (u * 0.14f), roofB + (awning.Height * 0.06f), awning.Right - (u * 0.14f), valB - (awning.Height * 0.04f));
                    Label(p, t, text, Title, new TextLook(H("#FFFFFF"), H("#FFF0F6"), H("#6A0430"), 0.11f, 0.05f, 0.25f), 0.92f);
                    Art(p, PainterBase.DecorPrefix + "button-leaves", Box.FromCenter(awning.Left + (u * 0.08f), awning.Bottom - (u * 0.02f), u * 0.17f, u * 0.17f), bottom: false);
                    Art(p, PainterBase.DecorPrefix + "button-leaves", Box.FromCenter(awning.Right - (u * 0.08f), awning.Bottom - (u * 0.02f), u * 0.17f, u * 0.17f), bottom: false, mirror: true);
                    Petal(p, awning.Left + (u * 0.12f), awning.Top - (u * 0.02f), u * 0.045f, 30f);
                    Petal(p, awning.Right - (u * 0.18f), awning.Top - (u * 0.05f), u * 0.035f, -40f);
                    Petal(p, awning.Right - (u * 0.06f), awning.Top + (u * 0.03f), u * 0.04f, 70f);
                },
                Front = (p, l) =>
                {
                    float u = l.U;
                    foreach ((float x, bool mirror) in new[] { (l.Card.Left + (u * 0.02f), false), (l.Card.Right - (u * 0.02f), true) })
                    {
                        var pot = Box.FromCenter(x, l.Card.Bottom - (u * 0.02f), u * 0.15f, u * 0.13f);
                        Art(p, PainterBase.DecorPrefix + "flowers", Box.FromCenter(x, pot.Top - (u * 0.07f), u * 0.25f, u * 0.25f), bottom: false, mirror: mirror);
                        p.FillRound(pot.Offset(0f, u * 0.012f), u * 0.02f, H("#000000").WithAlpha(0.3f));
                        Pic(p, "pot/" + K(pot), pot, (w, h, k) => UiRaster.Lab2pPot(w, h, H("#D86A3A"), H("#FFA874"), H("#8A3A16"), H("#4A1A06")));
                    }
                },
                Tile = (p, b, i) =>
                {
                    (Rgba rim, Rgba light, Rgba dark) = (i % 3) switch
                    {
                        0 => (H("#FFD86A"), H("#FFF4C0"), H("#C8901E")),
                        1 => (H("#FFA8C4"), H("#FFE0EA"), H("#D0507A")),
                        _ => (H("#9EDB7A"), H("#E2FFD0"), H("#4E9A2A")),
                    };
                    Pic(p, "tile.market." + (i % 3) + "/" + K(b), b, (w, h, k) => UiRaster.Lab2pTile(w, h, h * 0.22f, H("#5A2E0A"), rim, light, dark, H("#FFFEF8"), H("#FFF0DC"), 0.07f, 0.4f, false, Rgba.White));
                },
                Plate = (p, b, i) => { },
                Medal = (p, b) => Frame(p, "market.medal", b, new UiRaster.Lab2PopupsFrameLook
                {
                    RimKind = 1, Radius = b.Width / 2f, Outline = b.Width * 0.018f, Rim = b.Width * 0.07f, Inner = b.Width * 0.014f, Line = line, RimLight = H("#FFE0A8"),
                    RimMid = H("#D99A52"), RimDark = H("#8E5420"), InnerLine = H("#5A2E0A"), GoldLine = H("#FFA8C4"), PanelTop = Rgba.Transparent, Shadow = 0.45f, ShadowColor = H("#2A1004"), BevelStrength = 0.7f,
                }),
                Window = (p, b) => Frame(p, "market.window", b, new UiRaster.Lab2PopupsFrameLook
                {
                    RimKind = 1, Radius = b.Width * 0.05f, Outline = b.Width * 0.01f, Rim = b.Width * 0.032f, Inner = b.Width * 0.008f, Line = line, RimLight = H("#FFE0A8"),
                    RimMid = H("#D99A52"), RimDark = H("#8E5420"), InnerLine = H("#5A2E0A"), PanelTop = Rgba.Transparent, Shadow = 0.45f, ShadowColor = H("#2A1004"), BevelStrength = 0.7f,
                }),
                Ink = H("#8A4A1A"),
                CaptionLook = new TextLook(H("#7A3A10"), H("#5A2A0A"), H("#7A3A10"), 0f, 0f, 0f, Rgba.White.WithAlpha(0.8f)),
            };
        }

        // 4. Sky breakout: a glossy white-and-blue card on a warm sky, the item breaking out over its top in a sun glow over
        // a pastel rainbow, standing on a volumetric cloud; the title on a cloud plaque under the scene, cream glass tiles,
        // iridescent bubbles round the card, small cloud banks at its bottom corners.
        private static Style Sky()
        {
            Rgba line = H("#1E4E9A");
            Rgba cloudShade = H("#C8D4F4"), cloudRim = H("#FFF4D8"), cloudLine = H("#7FA2D8");
            return new Style
            {
                Scrim = H("#04102A"), ScrimAlpha = 0.55f,
                Rim = 0.062f, TopClear = 0.06f, Over = 0.3f, Breakout = true,
                BurstColor = H("#FFF0B0"), BurstRays = 20,
                Card = (p, l) =>
                {
                    float u = l.U;
                    p.FillRound(l.Card.Offset(0f, u * 0.03f).Inset(u * 0.01f, 0f), u * 0.09f, H("#020A20").WithAlpha(0.45f));
                    Frame(p, "sky", l.Card, new UiRaster.Lab2PopupsFrameLook
                    {
                        RimKind = 2, Radius = u * 0.09f, Outline = u * 0.009f, Rim = u * 0.042f, Inner = u * 0.011f, Line = line,
                        RimLight = H("#FFFFFF"), RimMid = H("#CDEBFF"), RimDark = H("#5A9AE0"), InnerLine = H("#1E4E9A"), GoldLine = H("#FFD86A"),
                        PanelTop = H("#7EC8F5"), PanelBottom = H("#E4F5FF"), Shadow = 0.25f, ShadowColor = H("#2A68B8"), Vignette = 0.12f, BevelStrength = 0.7f,
                    });
                },
                Scene = (p, l, item) =>
                {
                    float u = l.U;
                    Glow(p, l.Scene.CenterX, l.Scene.Top + (l.Scene.Height * 0.5f), l.Scene.Width * 1.25f, H("#FFE7A0").WithAlpha(0.9f));
                    var bow = new Box(l.Scene.Left + (u * 0.02f), l.Scene.Top + (l.Scene.Height * 0.12f), l.Scene.Right - (u * 0.02f), l.Scene.Bottom - (l.Scene.Height * 0.08f));
                    Pic(p, "rainbow2/" + K(bow), bow, (w, h, k) => UiRaster.Lab2pRainbow(w, h));
                    Cloud(p, new Box(l.Scene.Left - (u * 0.06f), l.Scene.Top + (u * 0.02f), l.Scene.Left + (u * 0.26f), l.Scene.Top + (u * 0.17f)), 2, cloudShade, cloudRim, cloudLine);
                    Cloud(p, new Box(l.Scene.Right - (u * 0.24f), l.Scene.Top + (u * 0.08f), l.Scene.Right + (u * 0.06f), l.Scene.Top + (u * 0.2f)), 2, cloudShade, cloudRim, cloudLine);
                    // The cloud the item stands on.
                    Cloud(p, new Box(l.Scene.Left - (u * 0.04f), l.Scene.Bottom - (u * 0.16f), l.Scene.Right + (u * 0.04f), l.Scene.Bottom + (u * 0.04f)), 2, cloudShade, cloudRim, cloudLine);
                },
                Fade = Rgba.Transparent,
                Title = (p, l, t) =>
                {
                    float u = l.U;
                    Box b = l.TitleBox;
                    Cloud(p, b, 0, H("#CFE0FA"), cloudRim, H("#2A62B8"), 0.01f);
                    var text = new Box(b.Left + (b.Width * 0.17f), b.Top + (b.Height * 0.3f), b.Right - (b.Width * 0.17f), b.Bottom - (b.Height * 0.24f));
                    Label(p, t, text, Title, new TextLook(H("#FFFFFF"), H("#EAF6FF"), H("#0E3A78"), 0.12f, 0.05f, 0.25f), 0.96f);
                    Sparkle(p, b.Left + (b.Width * 0.1f), b.Top + (b.Height * 0.2f), u * 0.065f);
                },
                Pill = (p, b, t) => Lab2PopupsLab.Pill(p, b, t, H("#1E5AA8"), H("#FFFFFF"), H("#FFFFFF")),
                Front = (p, l) =>
                {
                    float u = l.U;
                    Cloud(p, new Box(l.Card.Left - (u * 0.06f), l.Card.Bottom - (u * 0.1f), l.Card.Left + (u * 0.25f), l.Card.Bottom + (u * 0.05f)), 1, cloudShade, cloudRim, cloudLine);
                    Cloud(p, new Box(l.Card.Right - (u * 0.25f), l.Card.Bottom - (u * 0.1f), l.Card.Right + (u * 0.06f), l.Card.Bottom + (u * 0.05f)), 1, cloudShade, cloudRim, cloudLine);
                    Bubble(p, l.Card.Left + (u * 0.01f), l.Card.Top + (l.Card.Height * 0.4f), u * 0.15f);
                    Bubble(p, l.Card.Left + (u * 0.06f), l.Card.Top + (l.Card.Height * 0.5f), u * 0.08f);
                    Bubble(p, l.Card.Left - (u * 0.01f), l.Card.Top + (l.Card.Height * 0.56f), u * 0.06f);
                    Bubble(p, l.Card.Right - (u * 0.005f), l.Card.Top + (l.Card.Height * 0.3f), u * 0.13f);
                    Bubble(p, l.Card.Right - (u * 0.05f), l.Card.Top + (l.Card.Height * 0.39f), u * 0.07f);
                },
                Tile = (p, b, i) => Pic(p, "tile.sky/" + K(b), b, (w, h, k) => UiRaster.Lab2pTile(w, h, h * 0.3f, line, H("#9BD0FF"), H("#FFFFFF"), H("#3A7AD0"),
                    H("#FFFFFF"), H("#EAF4FF"), 0.065f, 0.55f, false, Rgba.White)),
                TileRadius = 0.3f,
                CountLook = new TextLook(H("#FFFFFF"), H("#EAF6FF"), H("#0E3A78"), 0.13f, 0.05f, 0.25f),
                Medal = (p, b) => Frame(p, "sky.medal", b, new UiRaster.Lab2PopupsFrameLook
                {
                    RimKind = 2, Radius = b.Width / 2f, Outline = b.Width * 0.016f, Rim = b.Width * 0.07f, Inner = b.Width * 0.014f, Line = line, RimLight = H("#FFFFFF"),
                    RimMid = H("#CDEBFF"), RimDark = H("#5A9AE0"), InnerLine = line, GoldLine = H("#FFD86A"), PanelTop = Rgba.Transparent, Shadow = 0.35f, ShadowColor = H("#0E3A78"), BevelStrength = 0.7f,
                }),
                Window = (p, b) => Frame(p, "sky.window", b, new UiRaster.Lab2PopupsFrameLook
                {
                    RimKind = 2, Radius = b.Width * 0.07f, Outline = b.Width * 0.01f, Rim = b.Width * 0.035f, Inner = b.Width * 0.008f, Line = line, RimLight = H("#FFFFFF"),
                    RimMid = H("#CDEBFF"), RimDark = H("#5A9AE0"), InnerLine = line, GoldLine = H("#FFD86A"), PanelTop = Rgba.Transparent, Shadow = 0.35f, ShadowColor = H("#0E3A78"), BevelStrength = 0.7f,
                }),
                Ink = H("#1E4A8A"),
                CaptionLook = new TextLook(H("#1E4A8A"), H("#0E3A78"), H("#1E4A8A"), 0f, 0f, 0f, Rgba.White.WithAlpha(0.8f)),
                ItemGlow = H("#FFF4C8").WithAlpha(0.9f),
            };
        }

        // 5. Fairy night (for night and event offers): an engraved silver frame with notched corners and glowing moonstones
        // round a starry night panel, the moon in its halo behind a teal ribbon, the owner's moonlit garden with an aurora as
        // the scene, fireflies in a few clusters, the owner's flowers re-lit for the night, dark glass tiles, the green pill.
        private static Style Night()
        {
            Rgba line = H("#0A1030");
            Rgba stone = H("#BFF6FF");
            return new Style
            {
                Scrim = H("#030716"), ScrimAlpha = 0.66f,
                Rim = 0.1f, TopClear = 0.25f, Over = 0.27f, FadeHeight = 0.15f,
                BurstColor = H("#7AE8F0"), BurstRays = 14,
                Card = (p, l) =>
                {
                    float u = l.U;
                    Glow(p, l.Card.CenterX, l.Card.CenterY, l.Card.Height * 1.2f, H("#2AC8E0").WithAlpha(0.28f));
                    p.FillRound(l.Card.Offset(0f, u * 0.03f).Inset(u * 0.01f, 0f), u * 0.05f, H("#000000").WithAlpha(0.5f));
                    Frame(p, "night", l.Card, new UiRaster.Lab2PopupsFrameLook
                    {
                        Shape = 2, Notch = u * 0.075f, RimKind = 2, Radius = u * 0.03f, Outline = u * 0.01f, Rim = u * 0.078f, Inner = u * 0.012f, Line = line,
                        RimLight = H("#FFFFFF"), RimMid = H("#B8C8E8"), RimDark = H("#4A5A8A"), InnerLine = H("#060C24"), GoldLine = H("#9AF2FF"), Engrave = true,
                        PanelTop = H("#2E4E8E"), PanelBottom = H("#162C62"), PanelKind = 3, Pattern = H("#FFF6C8"), PatternSize = u * 0.09f,
                        Shadow = 0.45f, ShadowColor = H("#050A20"), Vignette = 0.3f, BevelStrength = 0.75f,
                    });
                    // Moonstones: in each notch and along the sides.
                    float m = u * 0.045f;
                    foreach ((float x, float y) in new[] { (l.Card.Left + m, l.Card.Bottom - m), (l.Card.Right - m, l.Card.Bottom - m) })
                    {
                        Stud(p, x, y, u * 0.06f, stone, H("#FFFFFF"), H("#3A7AB0"), line, 0.55f);
                    }

                    Studs(p, l.Card, u * 0.049f, u * 0.2f, 4, 0, u * 0.034f, stone, H("#FFFFFF"), H("#3A7AB0"), line, 0.45f);
                },
                Back = (p, l) =>
                {
                    float u = l.U;
                    float m = u * 0.62f;
                    Pic(p, "moon2/" + (int)m, Box.FromCenter(l.Card.CenterX, l.Card.Top - (u * 0.1f), m, m), (w, h, k) => UiRaster.Lab2pMoon(w, H("#FFFDEA"), H("#F2D58A"), H("#FFF2B0").WithAlpha(0.75f)));
                },
                Scene = (p, l, item) =>
                {
                    Cover(p, PainterBase.BackgroundPrefix + "gameplay-moonlit", l.Scene, 0.5f, 0.8f, 1.05f);
                    p.FillRoundGradient(new Box(l.Scene.Left, l.Scene.Top, l.Scene.Right, l.Scene.Top + (l.Scene.Height * 0.6f)), 0f, H("#0A1440").WithAlpha(0.6f), H("#0A1440").WithAlpha(0f));
                    var aurora = new Box(l.Scene.Left, l.Scene.Top + (l.U * 0.02f), l.Scene.Right, l.Scene.Top + (l.Scene.Height * 0.55f));
                    p.PushAlpha(0.8f);
                    Pic(p, "aurora/" + K(aurora), aurora, (w, h, k) => UiRaster.Lab2pAurora(w, h, H("#3AF0C8"), H("#A86AFF")));
                    p.PopAlpha();
                    Glow(p, l.Scene.CenterX, l.Scene.Top + (l.Scene.Height * 0.62f), l.Scene.Width * 0.85f, H("#7AFFE8").WithAlpha(0.45f));
                },
                Fade = H("#25427E"),
                SceneFront = (p, l) =>
                {
                    float u = l.U;
                    Fireflies(p, l.Scene.Left + (u * 0.08f), l.Scene.Bottom - (u * 0.16f), u * 0.09f, u * 0.09f, 4, 3);
                    Fireflies(p, l.Scene.Right - (u * 0.08f), l.Scene.Top + (u * 0.36f), u * 0.08f, u * 0.08f, 3, 7);
                },
                Title = (p, l, t) =>
                {
                    float u = l.U;
                    var ribbon = new Box(l.Card.CenterX - (u * 0.57f), l.Card.Top - (u * 0.035f), l.Card.CenterX + (u * 0.57f), l.Card.Top + (u * 0.2f));
                    Ribbon(p, "night", ribbon, t, H("#1E9AAE"), H("#6EE6EA"), H("#0A4A5E"), H("#041A26"), H("#FFD45A"),
                        new TextLook(H("#FFFCE8"), H("#FFE08A"), H("#041A26"), 0.1f, 0.04f, 0.25f), 0.28f);
                    Fireflies(p, ribbon.Left + (u * 0.05f), ribbon.Top - (u * 0.02f), u * 0.05f, u * 0.05f, 3, 11);
                    Fireflies(p, ribbon.Right - (u * 0.04f), ribbon.Top + (u * 0.0f), u * 0.04f, u * 0.04f, 3, 13);
                },
                Pill = (p, b, t) => Lab2PopupsLab.Pill(p, b, t, H("#2E4A8A"), H("#9AF2FF"), H("#F0FCFF")),
                Front = (p, l) =>
                {
                    float u = l.U;
                    float s = u * 0.27f;
                    foreach ((float x, bool mirror) in new[] { (l.Card.Left + (u * 0.04f), false), (l.Card.Right - (u * 0.04f), true) })
                    {
                        var b = Box.FromCenter(x, l.Card.Bottom - (u * 0.04f), s, s);
                        Glow(p, b.CenterX, b.CenterY, s * 1.5f, H("#7AFFE8").WithAlpha(0.5f));
                        Box at = Art(p, PainterBase.DecorPrefix + "flowers", b, bottom: false, mirror: mirror);
                        p.SpriteTint(PainterBase.DecorPrefix + "flowers", at, H("#3A4A9A").WithAlpha(0.42f));
                    }
                },
                Tile = (p, b, i) =>
                {
                    Glow(p, b.CenterX, b.CenterY, b.Width * 1.3f, H("#3AD8E0").WithAlpha(0.3f));
                    Pic(p, "tile.night/" + K(b), b, (w, h, k) => UiRaster.Lab2pTile(w, h, h * 0.2f, line, H("#B8C8E8"), H("#FFFFFF"), H("#4A5A8A"),
                        H("#3E6AB0"), H("#1C3672"), 0.065f, 0.3f, false, Rgba.White));
                },
                CountLook = new TextLook(H("#FFFCE8"), H("#FFE08A"), H("#06122E"), 0.13f, 0.05f, 0.25f),
                Medal = (p, b) => Frame(p, "night.medal", b, new UiRaster.Lab2PopupsFrameLook
                {
                    RimKind = 2, Radius = b.Width / 2f, Outline = b.Width * 0.016f, Rim = b.Width * 0.075f, Inner = b.Width * 0.012f, Line = line, RimLight = H("#FFFFFF"),
                    RimMid = H("#B8C8E8"), RimDark = H("#4A5A8A"), InnerLine = line, GoldLine = H("#9AF2FF"), Engrave = true, PanelTop = Rgba.Transparent, Shadow = 0.5f,
                    ShadowColor = H("#000814"), Studs = true, StudsMid = true, Stud = stone, BevelStrength = 0.75f,
                }),
                Window = (p, b) => Frame(p, "night.window", b, new UiRaster.Lab2PopupsFrameLook
                {
                    RimKind = 2, Radius = b.Width * 0.05f, Outline = b.Width * 0.01f, Rim = b.Width * 0.035f, Inner = b.Width * 0.008f, Line = line, RimLight = H("#FFFFFF"),
                    RimMid = H("#B8C8E8"), RimDark = H("#4A5A8A"), InnerLine = line, GoldLine = H("#9AF2FF"), PanelTop = Rgba.Transparent, Shadow = 0.5f, ShadowColor = H("#000814"), BevelStrength = 0.75f,
                }),
                Ink = H("#C9C2FF"),
                Strike = H("#FF4A6A"),
                CaptionLook = new TextLook(H("#E6EEFF"), H("#C9D6FF"), H("#06122E"), 0.06f, 0f, 0f),
                ItemGlow = H("#9AFFF0").WithAlpha(0.55f),
            };
        }

        // ---- The popup ----

        public static void Popup(SkiaPainter p, int styleIndex, int item)
        {
            var screen = new Box(0f, 0f, p.Width, p.Height);
            Cover(p, PainterBase.BackgroundPrefix + OwnerPictures.HomeGarden, screen, 0.5f, 0.5f);
            Style style = StyleOf(styleIndex);
            p.FillRect(screen, style.Scrim.WithAlpha(style.ScrimAlpha));
            // The clearing style's live preview a little into its loop, its walkers on the board.
            p.Now = 2.3f;
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            Content content = Make(item);
            float u = Math.Min(safe.Width * 0.82f, p.U(880f));

            float rim = u * style.Rim;
            float sceneH = item switch { 0 => u * 0.6f, 1 => u * 0.66f, 2 => u * 0.6f, _ => u * 0.5f };
            if (style.Breakout)
            {
                sceneH -= u * 0.12f;
            }

            sceneH += u * style.TopClear;
            float titleBand = style.Breakout ? u * 0.2f : 0f;
            float pillH = style.Breakout ? (content.Timer || content.Kind != null ? u * 0.085f : 0f) : 0f;
            float gap = u * 0.03f;
            float itemsH = item == 0 ? u * 0.24f : 0f;
            float captionH = content.Caption != null ? u * 0.06f : 0f;
            float wasH = content.Was != null ? u * 0.065f : u * 0.02f;
            float buyH = u * 0.155f;
            float foot = u * 0.05f;
            float cardH = rim + sceneH + titleBand + pillH + gap + (itemsH > 0f ? itemsH + gap : 0f) + captionH + wasH + buyH + foot + rim;
            float over = u * style.Over;
            float laterH = u * 0.13f;
            float top = safe.CenterY - ((over + cardH + laterH) / 2f) + over;
            var l = new Layout { U = u, Index = styleIndex };
            l.Card = new Box(safe.CenterX - (u / 2f), top, safe.CenterX + (u / 2f), top + cardH);
            l.Panel = l.Card.Inset(rim);
            l.Scene = new Box(l.Panel.Left, l.Panel.Top, l.Panel.Right, l.Panel.Top + sceneH);
            l.Item = new Box(l.Scene.Left + (u * 0.03f), l.Scene.Top + (u * style.TopClear), l.Scene.Right - (u * 0.03f), l.Scene.Bottom - (u * 0.015f));
            if (style.Breakout)
            {
                l.Item = new Box(l.Scene.Left, l.Card.Top - (u * 0.27f), l.Scene.Right, l.Scene.Bottom - (u * 0.03f));
                l.TitleBox = Box.FromCenter(l.Card.CenterX, l.Scene.Bottom + (titleBand * 0.32f), u * 0.92f, u * 0.25f);
            }

            // The burst behind the card, centred on the item.
            float by = style.Breakout ? l.Item.CenterY - (u * 0.05f) : l.Card.Top + (u * 0.12f);
            Burst(p, l.Card.CenterX, by, u * 1.9f, style.BurstColor.WithAlpha(0.8f), style.BurstRays, 0.8f);
            style.Back(p, l);
            style.Card(p, l);

            // The scene full-bleed across the panel, fading into it at its foot.
            float pr = u * 0.035f;
            style.Under(p, l.Panel, () =>
            {
                p.PushClipRound(new Box(l.Panel.Left, l.Panel.Top, l.Panel.Right, l.Scene.Bottom + pr), pr);
                p.PushClip(l.Scene);
                style.Scene(p, l, item);
                if (style.Fade.A > 0)
                {
                    float fade = u * style.FadeHeight;
                    p.FillRoundGradient(new Box(l.Scene.Left, l.Scene.Bottom - fade, l.Scene.Right, l.Scene.Bottom + 1f), 0f, style.Fade.WithAlpha(0f), style.Fade);
                }

                p.PopClip();
                p.PopClip();
            });
            style.SceneEdge(p, l);

            void DrawItem()
            {
                switch (item)
                {
                    case 0:
                    {
                        Box art = l.Item;
                        Glow(p, art.CenterX, art.CenterY + (art.Height * 0.1f), art.Height * 1.25f, style.ItemGlow);
                        Art(p, PainterBase.DecorPrefix + "offer-bloom-chest", art);
                        break;
                    }

                    case 1:
                    {
                        float w = Math.Min(l.Item.Width * 0.84f, l.Item.Height * 1.02f);
                        var board = new Box(l.Item.CenterX - (w / 2f), l.Item.Top + (u * 0.04f), l.Item.CenterX + (w / 2f), l.Item.Bottom - (u * 0.02f));
                        p.FillRound(board.Offset(0f, u * 0.015f).Inset(-u * 0.01f), u * 0.04f, H("#000000").WithAlpha(0.35f));
                        p.PushClipRound(board, u * 0.035f);
                        Kit.ClearingPreview(p, board.Inset(-u * 0.01f), ClearStyle.Fireflies);
                        p.PopClip();
                        style.Window(p, board.Inset(-u * 0.022f));
                        break;
                    }

                    case 2:
                    {
                        float m = Math.Min(l.Item.Height * 0.98f, l.Item.Width * 0.62f);
                        var medal = Box.FromCenter(l.Item.CenterX, l.Item.Bottom - (m / 2f), m, m);
                        Glow(p, medal.CenterX, medal.CenterY, m * 1.6f, style.ItemGlow);
                        p.FillCircle(medal.CenterX, medal.CenterY + (m * 0.05f), m / 2f, H("#000000").WithAlpha(0.3f));
                        Box hole = medal.Inset(m * 0.07f);
                        AvatarItem avatar = AvatarCatalog.Get(AvatarCatalog.Prefix + "bloom_jeweled_crown_magic") ?? AvatarCatalog.Default;
                        p.PushClipRound(hole, hole.Width / 2f);
                        Kit.AvatarPicture(p, hole.Inset(-hole.Width * 0.04f), avatar, ring: false, radius: 0f);
                        p.PopClip();
                        style.Medal(p, medal);
                        break;
                    }

                    default:
                    {
                        Box area = l.Item;
                        float plus = area.Width * 0.13f;
                        float w = Math.Min((area.Width - plus) / 2f, area.Height * 0.9f);
                        float tileH = Math.Min(area.Height, w * 1.08f);
                        float total = (2f * w) + plus;
                        float left = area.CenterX - (total / 2f);
                        float tTop = area.Bottom - tileH;
                        for (int i = 0; i < 2; i++)
                        {
                            var tile = new Box(left + (i * (w + plus)), tTop, left + (i * (w + plus)) + w, tTop + tileH);
                            Glow(p, tile.CenterX, tile.CenterY, tile.Height * 1.5f, style.ItemGlow);
                            ItemTile(p, style, tile, i + 1, content.Items[i].Icon, content.Items[i].Count, u);
                        }

                        float pc = plus * 1.15f;
                        float py = tTop + (tileH / 2f);
                        Gloss(p, "plus", Box.FromCenter(area.CenterX, py, pc, pc), pc / 2f, H("#FFC21E"), H("#FFF4A8"), H("#C27406"), H("#4A2204"), pc * 0.07f, pc * 0.08f, 0.6f);
                        Label(p, "+", Box.FromCenter(area.CenterX, py - (pc * 0.05f), pc, pc), Title, new TextLook(Rgba.White, H("#FFF6D8"), H("#6A3404"), 0.1f, 0.03f, 0.1f), 0.9f);
                        break;
                    }
                }
            }

            if (style.Breakout)
            {
                style.SceneFront(p, l);
            }
            else
            {
                style.Under(p, l.Panel, () =>
                {
                    p.PushClipRound(new Box(l.Panel.Left, l.Panel.Top, l.Panel.Right, l.Scene.Bottom + pr), pr);
                    p.PushClip(new Box(l.Scene.Left, l.Scene.Top, l.Scene.Right, l.Scene.Bottom + (u * 0.04f)));
                    DrawItem();
                    style.SceneFront(p, l);
                    p.PopClip();
                    p.PopClip();
                });
            }

            float y = l.Scene.Bottom;
            if (style.Breakout)
            {
                y += titleBand;
                if (pillH > 0f)
                {
                    style.Pill(p, Box.FromCenter(l.Card.CenterX, y + (pillH * 0.45f), u * 0.52f, pillH * 0.84f), content.Timer ? null : content.Kind);
                    y += pillH;
                }
            }
            else
            {
                float py = l.Panel.Top + (u * style.TopClear) - (u * 0.06f);
                if (content.Timer || content.Kind != null)
                {
                    style.Pill(p, Box.FromCenter(l.Card.CenterX, py, u * 0.52f, u * 0.075f), content.Timer ? null : content.Kind);
                }
            }

            y += gap;
            if (itemsH > 0f)
            {
                var row = new Box(l.Panel.Left + (u * 0.035f), y, l.Panel.Right - (u * 0.035f), y + itemsH);
                if (styleIndex == 2)
                {
                    // The stall's shelf under the tiles.
                    var shelf = new Box(l.Panel.Left - (u * 0.01f), row.Bottom - (u * 0.03f), l.Panel.Right + (u * 0.01f), row.Bottom + (u * 0.03f));
                    Gloss(p, "market.shelf", shelf, u * 0.012f, H("#D99A52"), H("#FFE0A8"), H("#8E5420"), H("#4A2608"), u * 0.005f, u * 0.014f, 0.35f);
                }

                int n = content.Items.Length;
                float g = u * 0.03f;
                float w = (row.Width - (g * (n - 1))) / n;
                for (int i = 0; i < n; i++)
                {
                    var tile = new Box(row.Left + (i * (w + g)), row.Top, row.Left + (i * (w + g)) + w, row.Bottom - (styleIndex == 2 ? u * 0.03f : 0f));
                    ItemTile(p, style, tile, i, content.Items[i].Icon, content.Items[i].Count, u);
                }

                y += itemsH + gap;
            }

            if (content.Caption != null)
            {
                var cap = new Box(l.Panel.Left + (u * 0.04f), y, l.Panel.Right - (u * 0.04f), y + captionH);
                if (styleIndex == 1)
                {
                    Plaque(p, cap.Inset(u * 0.02f, 0f), u);
                }

                Label(p, content.Caption, cap, Small, style.CaptionLook, 0.62f);
                y += captionH;
            }

            if (content.Was != null)
            {
                var was = new Box(l.Panel.Left + (u * 0.04f), y, l.Panel.Right - (u * 0.04f), y + wasH);
                if (styleIndex == 1)
                {
                    Plaque(p, Box.FromCenter(was.CenterX, was.CenterY, u * 0.3f, wasH * 0.92f), u);
                }

                Was(p, was, content.Was, style.Ink, style.Strike);
            }

            y += wasH;
            var buy = Box.FromCenter(l.Card.CenterX, y + (buyH / 2f), u * 0.62f, buyH);
            style.Buy(p, buy, content.Price, content.Coins);

            // The seal over the scene's top left (one purchase) or over the pair's right tile.
            if (content.Discount > 0)
            {
                float s = u * (item == 0 ? 0.24f : 0.2f);
                float sx = l.Scene.Left + (u * 0.1f), sy = style.Breakout ? l.Scene.Top + (u * 0.12f) : l.Scene.Top + (u * style.TopClear) + (u * 0.08f);
                if (item == 3)
                {
                    sx = l.Scene.Right - (u * 0.1f);
                }

                style.Seal(p, Box.FromCenter(sx, sy, s, s), content.Discount, item == 0);
            }

            style.Front(p, l);
            if (style.Breakout)
            {
                DrawItem();
            }

            style.Title(p, l, content.Title);
            Kit.RoundButton(p, l.Card.Right - (u * 0.02f), l.Card.Top + (u * 0.02f), p.U(OfferLook.CloseSize), "ui.close", () => { });

            // "Maybe later": plain text under the card, as the current card.
            var later = new Box(l.Card.Left, l.Card.Bottom + (u * 0.035f), l.Card.Right, l.Card.Bottom + laterH);
            p.Text(PlaytestText.T("offer.later"), later.CenterX, later.CenterY, OfferLook.LaterType, style.LaterLook.FillTop, later.Width,
                p.U(80f) * 0.62f / p.U(OfferLook.LaterType.Size), style.LaterLook);
            Tag(p, safe.Left + p.U(60f), safe.Top + p.U(60f), p.U(80f), styleIndex + 1);
        }

        /// <summary>A tile with its item: the style's tile, its plate, the icon and the dark-outlined count.</summary>
        private static void ItemTile(IPainter p, Style style, Box tile, int index, string icon, string count, float u)
        {
            p.FillRound(tile.Offset(0f, u * 0.014f), tile.Height * style.TileRadius, H("#000000").WithAlpha(0.3f));
            style.Tile(p, tile, index);
            style.Plate(p, tile, index);
            float side = Math.Min(tile.Width * 0.62f, tile.Height * 0.52f);
            Icon(p, icon, Box.FromCenter(tile.CenterX, tile.Top + (tile.Height * 0.4f), side, side));
            Label(p, count, new Box(tile.Left + (tile.Width * 0.08f), tile.Top + (tile.Height * 0.66f), tile.Right - (tile.Width * 0.08f), tile.Bottom - (tile.Height * 0.08f)), Count, style.CountLook, 0.92f);
        }

        /// <summary>A cream plaque with a gold rim for text on the velvet.</summary>
        private static void Plaque(IPainter p, Box box, float u)
        {
            p.FillRound(box.Offset(0f, u * 0.008f), box.Height / 2f, H("#12041F").WithAlpha(0.45f));
            p.FillRound(box, box.Height / 2f, H("#8E4E08"));
            p.FillRoundGradient(box.Inset(u * 0.004f), box.Height / 2f, H("#FFE27A"), H("#C88A12"));
            p.FillRoundGradient(box.Inset(u * 0.009f), box.Height / 2f, H("#FFFBEE"), H("#FFE9C8"));
        }
    }
}
