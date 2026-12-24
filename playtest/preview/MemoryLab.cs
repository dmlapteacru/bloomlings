using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>How the opened photo card looks (the owner picks one).</summary>
    internal enum PhotoLook
    {
        /// <summary>A white instant photo with a strip of tape, the event's sticker and its name on the foot.</summary>
        Instant,

        /// <summary>The game's wooden frame with a cream mat and the event's name on a wooden sign.</summary>
        Framed,

        /// <summary>A page of a keepsake book: cream paper, photo corners, a round postmark with the day.</summary>
        Keepsake,
    }

    /// <summary>
    /// A draft for the owner's choice (his word of 2026-12-24: "the final pictures of the reconstruction events must be kept in the
    /// player's profile ... plan the design and show how it will look"): the profile with two plaques, Achievements (the new ones
    /// shown on it) and the memories; their two pages; the photo card; and the guide after an event. Preview only: nothing of it is
    /// in the game until he picks. Sizes are shares of the page's width W, as the profile's.
    /// </summary>
    internal static partial class MemoryLab
    {
        /// <summary>One event's memory: its name, its day, its final picture (with the part a small print and the big card show), its sticker and its colours.</summary>
        internal sealed record Memory(string Name, string Day, string Picture, Box Small, Box Big, string Sticker, Rgba Accent, Rgba Deep);

        internal static readonly Memory Rooftop = new Memory("Rooftop Romance", "Feb 14, 2027", "rooftop-finale-still", new Box(0.02f, 0.375f, 0.98f, 0.765f), new Box(0f, 0.047f, 1f, 0.886f),
            "bubble-rooftop", Rgba.FromHex("#F0457C"), Rgba.FromHex("#8E1444"));

        internal static readonly Memory Earth = new Memory("Earth Day", "Apr 22, 2027", "earthday-finale-still", new Box(0.04f, 0.42f, 0.96f, 0.955f), new Box(0f, 0f, 1f, 1f),
            "bubble-earthday", Rgba.FromHex("#4CB648"), Rgba.FromHex("#1C6630"));

        internal static readonly Rgba Paper = Rgba.FromHex("#FFFDF8"), PaperLow = Rgba.FromHex("#F4ECDD"), PaperEdge = Rgba.FromHex("#D9C9AC");
        private static readonly TypeStyle Big = new TypeStyle("type.shop.page_title", 88, true, false, 0, 24);

        internal static float W(IPainter p) => ScreenLayout.SafeArea(p.Width, p.Height, p.Insets).Width;

        // ---- Small pieces ----

        /// <summary>The profile's raised cream slab (<c>ProfileScreen.Slab</c>'s recipe).</summary>
        internal static void Slab(IPainter p, Box box, ShopBodyDesign.SlabColors colors, float w, float radiusShare = 0.0646f)
        {
            float radius = w * radiusShare, top = w * 0.008f, side = w * 0.003f, lip = w * 0.0094f, drop = w * 0.016f;
            Box drawn = new Box(box.Left, box.Top, box.Right, box.Bottom + drop);
            p.Mark("ui.profile.card");
            p.Picture("lab.memory.slab/" + colors.Name + "/" + (int)radius, drawn, (pw, ph) =>
            {
                float k = pw / drawn.Width;
                return ShopBodyRaster.Slab(pw, ph, radius * k, top * k, side * k, lip * k, drop * k, colors);
            });
        }

        internal static void Well(IPainter p, Box box, float w, float radiusShare = 0.04f)
        {
            p.Mark("ui.profile.well");
            p.Picture("lab.memory.well", box, (pw, ph) =>
            {
                float k = pw / box.Width;
                return ShopBodyRaster.SunkWell(pw, ph, w * radiusShare * k, w * 0.0047f * k, w * 0.16f * k, ShopBodyDesign.EditWell);
            });
        }

        internal static void Label(IPainter p, Box box, string text, TextLook look, bool left = false, float share = 0.9f) =>
            ProfileGamePainter.Label(p, box, text, Big, look, left, share);

        internal static TextLook Plain(Rgba c) => new TextLook(c, c, c, 0f, 0f, 0f);

        internal static TextLook White(Rgba outline, float line = 0.085f) => new TextLook(Rgba.White, Rgba.FromHex("#FFF4E0"), outline, line, 0.03f, 0.1f);

        /// <summary>The profile's round blue arrow, pointing right.</summary>
        internal static void Arrow(IPainter p, Box box)
        {
            p.Mark("ui.round.glossy");
            Kit.SoftShadow(p, box, box.Width / 2f, 0.28f, 0.06f);
            p.Picture("ui.round.glossy/" + ShopBodyDesign.RoundBlueFace.Name, box, (w, h) => ShopBodyRaster.RoundButton(Math.Min(w, h), 0.085f, ShopBodyDesign.RoundCreamRing, ShopBodyDesign.RoundBlueFace));
            float cx = box.CenterX + (box.Width * 0.035f), cy = box.CenterY, hw = box.Width * 0.135f, hh = box.Height * 0.2f, stroke = box.Width * 0.12f;
            var points = new[] { cx - hw, cy - hh, cx + hw, cy, cx - hw, cy + hh };
            p.StrokePolygon(points, 0, 3, stroke + (box.Width * 0.05f), ShopBodyDesign.ChevronLine, closed: false);
            p.StrokePolygon(points, 0, 3, stroke, Rgba.White, closed: false);
        }

        /// <summary>The album's red ribbon with "NEW", its left end at (x, y), <paramref name="h"/> tall, tilted.</summary>
        internal static void NewRibbon(IPainter p, float x, float y, float h, float scale = 1f, string text = "NEW")
        {
            if (scale <= 0.01f)
            {
                return;
            }

            p.Mark("ui.album.new");
            float letters = p.MeasureText(text, Big, h * 0.66f / p.U(Big.Size)), wide = letters + (h * 1.0f), notch = h * 0.3f, inset = h * 0.08f;
            var band = new Box(x, y, x + wide, y + h);
            ColorSet red = GardenLook.Red;
            p.PushTransform(0f, 0f, scale, band.CenterX, band.CenterY);
            p.PushRotate(-7f, band.Left, band.Bottom);
            p.FillPolygon(new[] { band.Left, band.Top, band.Right, band.Top, band.Right - notch, band.CenterY, band.Right, band.Bottom, band.Left, band.Bottom }, 5, red.Line);
            p.FillPolygon(new[] { band.Left + inset, band.Top + inset, band.Right - (inset * 1.8f), band.Top + inset, band.Right - notch - inset, band.CenterY, band.Right - (inset * 1.8f), band.Bottom - inset, band.Left + inset, band.Bottom - inset }, 5, red.Face);
            p.FillRect(new Box(band.Left + inset, band.Top + (h * 0.14f), band.Right - notch - inset, band.Top + (h * 0.34f)), red.Top.WithAlpha(0.55f));
            Label(p, new Box(band.Left + (h * 0.2f), band.Top, band.Right - notch, band.Bottom), text, TextLook.OnColor(red), share: 0.66f);
            p.PopTransform();
            p.PopTransform();
        }

        /// <summary>A part of a decor picture (shares of it) drawn into <paramref name="box"/>.</summary>
        internal static void Part(IPainter p, string picture, Box part, Box box)
        {
            string name = PainterBase.DecorPrefix + picture + ".jpg";
            if (p.SpriteSize(name) is (int w, int h) && w > 0)
            {
                // Cover the box: the part's middle, cut to the box's own proportions.
                float pw = part.Width * w, ph = part.Height * h, want = box.Width / Math.Max(1f, box.Height), have = pw / ph;
                if (have > want)
                {
                    pw = ph * want;
                }
                else
                {
                    ph = pw / want;
                }

                float cx = part.CenterX * w, cy = part.CenterY * h;
                p.SpritePart(name, new Box(cx - (pw / 2f), cy - (ph / 2f), cx + (pw / 2f), cy + (ph / 2f)), box);
            }
        }

        /// <summary>A soft shadow under a photo: one blurred picture (no steps), made small and drawn at any size.</summary>
        internal static void Shadow(IPainter p, Box box, float radius, float blur, float drop, float alpha)
        {
            // Drawn at a fixed width through a scale, so a photo growing frame by frame keeps one picture; its height goes by steps.
            Box drawn = box.Offset(0f, drop).Inset(-blur);
            const float wide = 220f;
            float k = drawn.Width / wide, tall = (float)Math.Round(drawn.Height / k / 6f) * 6f;
            int soft = Math.Max(1, (int)Math.Round(blur / k)), round = Math.Max(0, (int)Math.Round(radius / k));
            p.PushAlpha(alpha);
            p.PushTransform(0f, 0f, k, drawn.CenterX, drawn.CenterY);
            p.Picture("lab.memory.shadow/" + soft + "/" + round, Box.FromCenter(drawn.CenterX, drawn.CenterY, wide, tall), (pw, ph) =>
            {
                var pixels = new byte[pw * ph * 4];
                float scale = pw / wide, b = soft * scale, r = (round + soft) * scale, hw = (pw / 2f) - b, hh = (ph / 2f) - b;
                for (int y = 0; y < ph; y++)
                {
                    for (int x = 0; x < pw; x++)
                    {
                        float qx = Math.Abs(x + 0.5f - (pw / 2f)) - hw + r, qy = Math.Abs(y + 0.5f - (ph / 2f)) - hh + r;
                        float d = (float)Math.Sqrt((Math.Max(qx, 0f) * Math.Max(qx, 0f)) + (Math.Max(qy, 0f) * Math.Max(qy, 0f))) + Math.Min(Math.Max(qx, qy), 0f) - r;
                        float t = Math.Max(0f, Math.Min(1f, 0.5f - (d / (2f * b))));
                        int o = ((y * pw) + x) * 4;
                        pixels[o] = 0x33;
                        pixels[o + 1] = 0x1B;
                        pixels[o + 2] = 0x0C;
                        pixels[o + 3] = (byte)(255f * t * t * (3f - (2f * t)));
                    }
                }

                return pixels;
            });
            p.PopTransform();
            p.PopAlpha();
        }

        /// <summary>The section's own icon: two tilted photos, the front one with the game's lotus.</summary>
        internal static void PhotosIcon(IPainter p, Box box)
        {
            float wide = box.Width * 0.62f, tall = wide * 1.2f, rim = wide * 0.09f;
            for (int i = 0; i < 2; i++)
            {
                float cx = box.CenterX + ((i == 0 ? 0.17f : -0.13f) * box.Width), cy = box.CenterY + ((i == 0 ? -0.02f : 0.03f) * box.Width);
                Box paper = Box.FromCenter(cx, cy, wide, tall);
                p.PushRotate(i == 0 ? 13f : -9f, cx, cy);
                Shadow(p, paper, wide * 0.06f, wide * 0.09f, wide * 0.05f, 0.40f);
                p.FillRoundGradient(paper, wide * 0.07f, Paper, PaperLow);
                p.StrokeRound(paper, wide * 0.07f, Math.Max(1f, wide * 0.02f), PaperEdge);
                var picture = new Box(paper.Left + rim, paper.Top + rim, paper.Right - rim, paper.Bottom - (wide * 0.24f));
                p.FillRoundGradient(picture, wide * 0.03f, i == 0 ? Rgba.FromHex("#8FD9FF") : Rgba.FromHex("#FFD9A0"), i == 0 ? Rgba.FromHex("#4BA7F0") : Rgba.FromHex("#FF9EB8"));
                if (i == 1)
                {
                    Kit.Lotus(p, Box.FromCenter(picture.CenterX, picture.CenterY, picture.Width * 0.92f, picture.Width * 0.92f));
                }

                p.PopTransform();
            }
        }

        /// <summary>A small instant photo of a memory about (cx, cy), <paramref name="wide"/> px wide, turned.</summary>
        internal static void Print(IPainter p, Memory m, float cx, float cy, float wide, float turn, bool name = false, float alpha = 1f)
        {
            float tall = wide * (name ? 1.24f : 1.18f), rim = wide * 0.055f, foot = wide * (name ? 0.22f : 0.15f);
            Box paper = Box.FromCenter(cx, cy, wide, tall);
            if (alpha < 1f)
            {
                p.PushAlpha(alpha);
            }

            p.PushRotate(turn, cx, cy);
            Shadow(p, paper, wide * 0.03f, wide * 0.055f, wide * 0.032f, 0.42f);
            p.FillRoundGradient(paper, wide * 0.035f, Paper, PaperLow);
            p.StrokeRound(paper, wide * 0.035f, Math.Max(1f, wide * 0.006f), PaperEdge.WithAlpha(0.8f));
            var picture = new Box(paper.Left + rim, paper.Top + rim, paper.Right - rim, paper.Bottom - foot);
            Part(p, m.Picture, m.Small, picture);
            p.StrokeRound(picture, 1f, Math.Max(1f, wide * 0.005f), Rgba.Black.WithAlpha(0.18f));
            if (name)
            {
                Label(p, new Box(paper.Left + rim, picture.Bottom, paper.Right - rim, paper.Bottom), m.Name, ShopBodyDesign.Maroon, share: 0.5f);
            }

            p.PopTransform();
            if (alpha < 1f)
            {
                p.PopAlpha();
            }
        }

        /// <summary>The next memory's empty place: a dashed outline with a soft question mark.</summary>
        internal static void Empty(IPainter p, float cx, float cy, float wide, float turn)
        {
            float tall = wide * 1.18f;
            Box box = Box.FromCenter(cx, cy, wide, tall);
            p.PushRotate(turn, cx, cy);
            p.FillRound(box, wide * 0.06f, Rgba.FromHex("#FBE3B8").WithAlpha(0.75f));
            p.StrokeRound(box, wide * 0.06f, wide * 0.022f, Rgba.FromHex("#C08A4E").WithAlpha(0.75f), wide * 0.08f, wide * 0.06f);
            Label(p, box.Inset(wide * 0.2f), "?", Plain(Rgba.FromHex("#C08A4E").WithAlpha(0.85f)), share: 0.6f);
            p.PopTransform();
        }

        /// <summary>A strip of paper tape about (cx, cy): one shape with its torn ends, all but opaque, a gloss inside it and a thin shadow.</summary>
        internal static void Tape(IPainter p, float cx, float cy, float wide, float tall, float turn, Rgba color)
        {
            const int teeth = 5;
            Box b = Box.FromCenter(cx, cy, wide, tall);
            float[] Strip(float dy)
            {
                var points = new List<float>();
                float bite = tall * 0.10f;
                for (int i = 0; i <= teeth; i++)
                {
                    float y = b.Top + (tall * i / teeth) + dy;
                    points.Add(b.Right);
                    points.Add(y);
                    if (i < teeth)
                    {
                        points.Add(b.Right + bite);
                        points.Add(y + (tall * 0.5f / teeth));
                    }
                }

                for (int i = teeth; i >= 0; i--)
                {
                    float y = b.Top + (tall * i / teeth) + dy;
                    points.Add(b.Left);
                    points.Add(y);
                    if (i > 0)
                    {
                        points.Add(b.Left - bite);
                        points.Add(y - (tall * 0.5f / teeth));
                    }
                }

                return points.ToArray();
            }

            p.PushRotate(turn, cx, cy);
            float[] shade = Strip(tall * 0.09f), strip = Strip(0f);
            p.FillPolygon(shade, shade.Length / 2, Rgba.FromHex("#3A1E0A").WithAlpha(0.16f));
            p.FillPolygon(strip, strip.Length / 2, color.WithAlpha(0.97f));
            p.FillRect(new Box(b.Left, b.Top + (tall * 0.14f), b.Right, b.Top + (tall * 0.36f)), Rgba.White.WithAlpha(0.26f));
            p.PopTransform();
        }

        /// <summary>An event's sticker (its bubble's picture) about (cx, cy) in a thin white cut.</summary>
        internal static void Sticker(IPainter p, Memory m, float cx, float cy, float size, float turn)
        {
            string name = PainterBase.DecorPrefix + m.Sticker;
            if (p.SpriteSize(name) is not (int w, int h) || w <= 0)
            {
                return;
            }

            Box b = PainterBase.Fit(Box.FromCenter(cx, cy, size, size), w, h);
            p.PushRotate(turn, cx, cy);
            float line = size * 0.035f;
            for (int i = 0; i < 12; i++)
            {
                double a = i * Math.PI / 6.0;
                p.SpriteTint(name, b.Offset((float)Math.Cos(a) * line, ((float)Math.Sin(a) * line) + (line * 0.35f)), i % 2 == 0 ? Rgba.White : Rgba.White);
            }

            p.Sprite(name, b);
            p.PopTransform();
        }
    }
}
