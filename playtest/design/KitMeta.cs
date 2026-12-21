using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.Wardrobe;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Variants;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The reference look's meta pieces (spec 005 <c>specs/005-reference-look/contracts/look.md</c> §4.5, §4.6): the
    /// green check badge of a chosen item, a picture frame (the Collection), a parchment pill (Home's rows) and the lotus fountain of the drawn Home stage.
    /// Each piece marks the asset slots it draws; screens only call them.
    /// </summary>
    public static partial class Kit
    {
        /// <summary>
        /// A full-screen page's header row (§6.5, §6.6; the Store, the Wardrobe, the locked pages, the profile; Unity's
        /// <c>UiKit.PageHeader</c> keeps back and the coins until it is ported): the wooden sign with <paramref name="title"/>
        /// in the middle, as long as <see cref="Bloomlings.Client.UI.Design.PageHeader.Title"/> lets it; since the owner's word
        /// of 2026-12-16 no back button unless <paramref name="back"/> (the profile, which has no bottom menu; calling
        /// <paramref name="onBack"/>) and the coins (the balance pill, no "+") only where <paramref name="coins"/> is given,
        /// the Shop. All on the kit's one line.
        /// </summary>
        public static void PageHeader(IPainter p, PageHeader header, string title, bool back = false, Action? onBack = null, long? coins = null)
        {
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            float? left = null, right = null;
            if (back)
            {
                RoundButton(p, header.Back.CenterX, header.Back.CenterY, header.Back.Width, "ui.back", onBack);
                left = header.Back.Right;
            }

            if (coins.HasValue)
            {
                right = PetalsPill(p, header.Petals, coins.Value, null).Pill.Left;
            }

            WoodSign(p, header.Title(safe, left, right), title, T.Title, SignDecor.Ivy, ivyScale: Bloomlings.Client.UI.Design.PageHeader.IvyScale);
        }

        /// <summary>
        /// The pages' tabs after the owner's mockups of 2026-12-18 (the Shop, Edit profile; the kit's <see cref="PageTabs"/>):
        /// the navy track in its light blue rim, the chosen tab a glossy yellow pill with its label in brown, the others'
        /// labels white; <paramref name="raised"/> draws Edit profile's raised blue track in a thin navy line instead. A tap on a
        /// tab calls <paramref name="onSelect"/> with its index.
        /// </summary>
        public static void PillTabs(IPainter p, Box box, IReadOnlyList<string> labels, int selected, Action<int> onSelect, bool raised = false)
        {
            p.Mark("ui.tabs");
            p.Mark("font.shop");
            p.Picture(raised ? "ui.tabs/raised" : "ui.tabs/track", box, (w, h) => UiRaster.TabsTrack(w, h, raised));
            for (int i = 0; i < labels.Count; i++)
            {
                int index = i;
                Box segment = PageTabs.Segment(box, i, labels.Count, raised);
                bool on = i == selected;
                if (on) p.Picture("ui.tabs/pill", PageTabs.PillBox(segment, raised), (w, h) => UiRaster.ButtonFace(w, h, PageTabs.Pill, 0.5f, true));
                ProfileGamePainter.Label(p, PageTabs.LabelBox(segment), labels[i], PageTabs.Label, on ? PageTabs.On : PageTabs.Off, heightShare: 1f);
                p.Hit(Touch(p, segment), () => onSelect(index));
            }
        }

        /// <summary>
        /// The owner's blue page with rows of sprouts covering the screen (<c>Decor/leaderboard-background.jpg</c>, the owner's
        /// pictures of 2026-12-16), or its colour while the picture is missing: the Leaderboard's, since the owner's mockups
        /// of 2026-12-18 the Shop's and the profile's, and since his word of 2026-12-19 the Scene Album's and the Wardrobe's.
        /// </summary>
        public static void SproutBackdrop(IPainter p)
        {
            p.Mark("ui.leaderboard.background");
            var screen = new Box(0f, 0f, p.Width, p.Height);
            p.FillRect(screen, C.LeaderboardBackground);
            string picture = PainterBase.DecorPrefix + LeaderboardLeagueLook.BackgroundFile;
            if (p.SpriteSize(picture) is (int Width, int Height) size && size.Width > 0 && size.Height > 0)
            {
                float scale = Math.Max(screen.Width / size.Width, screen.Height / size.Height);
                p.Sprite(picture, Box.FromCenter(screen.CenterX, screen.CenterY, size.Width * scale, size.Height * scale));
            }
        }

        /// <summary>
        /// A cream ‹ or › button (§4.6: the Wardrobe's arrows; the Store's pages): the icon buttons' rounded square in its
        /// plate (<see cref="RimmedIconFace"/>) with a raised brown chevron (<see cref="UiRaster.RaisedChevron"/>), pointing
        /// right when <paramref name="next"/>. Without an action it is greyed and takes no tap.
        /// </summary>
        public static void ArrowButton(IPainter p, float cx, float cy, float size, bool next, Action? action)
        {
            p.Mark("ui.button.round");
            p.Mark("ui.chevron");
            Box box = Box.FromCenter(cx, cy, size, size);
            p.PushAlpha(action != null ? 1f : 0.45f);
            float depth = Press(p, box, action != null);
            Squash(p, box, depth);
            Box face = RimmedIconFace(p, box, GardenLook.White, depth);
            float m = next ? 1f : -1f;
            float g = size * 0.5f * GardenLook.IconRimGlyph;
            Box glyph = Box.FromCenter(face.CenterX + (size * 0.03f * m), face.CenterY, g, g);
            p.Mark("ui.glyph.raised");
            p.Picture("ui.glyph.raised/ui.chevron/" + (next ? "next" : "previous"), UiRaster.RaisedGlyphBox(glyph), (w, h) => UiRaster.RaisedChevron(Math.Min(w, h), next, C.InkBrown));
            p.PopTransform();
            p.PopAlpha();
            if (action != null)
            {
                p.Hit(Touch(p, box), action);
            }
        }

        /// <summary>The worn item's badge (§4.6): a glossy green ball (spec 005 FR-048, <see cref="UiRaster.Ball"/>) in a white ring with a white check, over a soft shadow.</summary>
        public static void CheckBadge(IPainter p, float cx, float cy, float size)
        {
            float ring = size * 0.1f;
            Box outer = Box.FromCenter(cx, cy, size + (2f * ring), size + (2f * ring));
            // The owner's glossy green check of 2026-12-21 ("put this check on the claimed rewards; change it everywhere"), on its
            // own with no disc and no round shadow; the drawn ball stands in while it is missing.
            string owner = PainterBase.DecorPrefix + OwnerPictures.CheckRound;
            if (p.HasSprite(owner))
            {
                p.Mark("ui.check.round");
                p.Sprite(owner, outer);
                return;
            }

            SoftShadow(p, outer, outer.Width / 2f, 0.25f, 0.06f);

            p.FillCircle(cx, cy, outer.Width / 2f, Rgba.White);
            ColorSet green = GardenLook.Green;
            p.Picture("ui.badge.ball/green", Box.FromCenter(cx, cy, size, size), (w, h) => UiRaster.Ball(Math.Min(w, h), green.Face, green.Top, green.Lip, green.Line));
            p.Shape("ui.check", Box.FromCenter(cx, cy, size * 0.58f, size * 0.58f), Rgba.White);
        }

        /// <summary>
        /// The Daily Reward track's stop of the next step (the owner, 2026-12-13): the check badge's recipe with a white star
        /// (<c>ui.star.full</c>) instead of the check.
        /// </summary>
        public static void StarBadge(IPainter p, float cx, float cy, float size)
        {
            float ring = size * 0.1f;
            Box outer = Box.FromCenter(cx, cy, size + (2f * ring), size + (2f * ring));
            SoftShadow(p, outer, outer.Width / 2f, 0.25f, 0.06f);
            p.FillCircle(cx, cy, outer.Width / 2f, Rgba.White);
            ColorSet green = GardenLook.Green;
            p.Picture("ui.badge.ball/green", Box.FromCenter(cx, cy, size, size), (w, h) => UiRaster.Ball(Math.Min(w, h), green.Face, green.Top, green.Lip, green.Line));
            Box star = Box.FromCenter(cx, cy, size * 0.62f, size * 0.62f);
            p.Shape("ui.star.full", star.Offset(0f, size * 0.04f), green.Line);
            p.Shape("ui.star.full", star, Rgba.White);
        }

        /// <summary>A later step's stop on the Daily Reward track: the switches' cream knob in a <c>cream.line</c> ring, empty.</summary>
        public static void KnobBadge(IPainter p, float cx, float cy, float size)
        {
            float ring = size * 0.08f;
            Box outer = Box.FromCenter(cx, cy, size + (2f * ring), size + (2f * ring));
            SoftShadow(p, outer, outer.Width / 2f, 0.25f, 0.06f);
            p.FillCircle(cx, cy, outer.Width / 2f, C.CreamLine);
            p.Picture("ui.toggle/knob", Box.FromCenter(cx, cy, size, size), (w, h) => UiRaster.ToggleKnob(Math.Min(w, h)));
        }

        /// <summary>
        /// The "!" notification badge (<c>ui.badge.alert</c>; spec 005 FR-050, Home's Daily scene while a Daily Reward step
        /// waits and its card was not opened today): the check badge's recipe in red, a glossy <c>set.red</c> ball
        /// (<see cref="UiRaster.Ball"/>) in a white ring with a white "!" over its darker line, over a soft shadow, pulsing
        /// softly (<see cref="DailyRewardCard.BadgePulse"/>). <paramref name="disc"/> is the ball's box.
        /// </summary>
        public static void AlertBadge(IPainter p, Box disc)
        {
            p.Mark("ui.badge.alert");
            float pulse = DailyRewardCard.BadgePulse(p.Now);
            p.PushTransform(0f, 0f, pulse, disc.CenterX, disc.CenterY);
            float size = disc.Width;
            float ring = size * 0.1f;
            Box outer = disc.Inset(-ring);
            SoftShadow(p, outer, outer.Width / 2f, 0.25f, 0.06f);
            p.FillCircle(disc.CenterX, disc.CenterY, outer.Width / 2f, Rgba.White);
            ColorSet red = GardenLook.Red;
            p.Picture("ui.badge.ball/red", disc, (w, h) => UiRaster.Ball(Math.Min(w, h), red.Face, red.Top, red.Lip, red.Line));
            Box mark = Box.FromCenter(disc.CenterX, disc.CenterY, size * 0.6f, size * 0.6f);
            p.Shape("ui.alert", mark.Offset(0f, size * 0.03f), red.Line);
            p.Shape("ui.alert", mark, Rgba.White);
            p.PopTransform();
        }

        /// <summary>
        /// A locked item's badge (the Wardrobe's outfit cards): the switches' round cream knob (spec 005 FR-048,
        /// <see cref="UiRaster.ToggleKnob"/>) in a <c>cream.line</c> ring with the brown padlock, over a soft shadow, where the
        /// worn item's check would be.
        /// </summary>
        public static void LockBadge(IPainter p, float cx, float cy, float size)
        {
            p.Mark("ui.lock");
            float ring = size * 0.08f;
            Box outer = Box.FromCenter(cx, cy, size + (2f * ring), size + (2f * ring));
            SoftShadow(p, outer, outer.Width / 2f, 0.25f, 0.06f);
            p.FillCircle(cx, cy, outer.Width / 2f, C.CreamLine);
            p.Picture("ui.toggle/knob", Box.FromCenter(cx, cy, size, size), (w, h) => UiRaster.ToggleKnob(Math.Min(w, h)));
            p.Shape("ui.lock", Box.FromCenter(cx, cy, size * 0.56f, size * 0.56f), C.InkBrown);
        }

        /// <summary>
        /// A picture frame (the Collection, <c>collection.frame</c>): since spec 005 FR-047 a cream tile in a thin wooden rim
        /// (<see cref="Kit.FramedTile"/>) around a beige well. Returns the well, where the picture goes.
        /// </summary>
        public static Box PictureFrame(IPainter p, Box box)
        {
            p.Mark("collection.frame");
            float w = Math.Min(box.Width, box.Height);
            float radius = w * 0.1f;
            float line = Math.Max(1f, w * 0.01f);
            p.FillRoundGradient(box,radius,C.WoodLight,C.WoodMid);
            Box face=box.Inset(w*.035f);
            p.FillRoundGradient(face,radius-w*.035f,C.CreamTop,C.CreamFace);
            Box well = face.Inset(w * 0.06f);
            float wellRadius = radius * 0.6f;
            p.FillRoundGradient(well, wellRadius, C.ParchmentWell.Mix(C.CreamTop, 0.35f), C.ParchmentWell);
            p.StrokeRound(well.Inset(line / 2f), wellRadius - (line / 2f), line, C.ParchmentEdge.Darken(0.08f));
            return well;
        }

        /// <summary>
        /// A cream pill (Home's milestone teaser and rank rows; spec 005 §3.5): since FR-047 raised like the rows
        /// (<see cref="Kit.RaisedRow(IPainter, Box, float, ColorSet?)"/>), rounded to a pill.
        /// </summary>
        public static void ParchmentPill(IPainter p, Box box) => RaisedRow(p, box, box.Height / 2f);

        /// <summary>
        /// The lotus fountain on the drawn Home stage (<c>ui.fountain</c>; the reference's Home diorama, until the owner's
        /// picture): a small stone basin, water with a light rim, two lily pads and the pink lotus rising from it.
        /// </summary>
        public static void LotusFountain(IPainter p, Box box)
        {
            p.Mark("ui.fountain");
            Box top = StonePedestal(p, box);
            float rx = top.Width * 0.4f;
            float ry = top.Height * 0.36f;
            float cx = top.CenterX;
            float cy = top.CenterY + (top.Height * 0.04f);
            Rgba water = C.ButtonBlue.Lighten(0.42f);
            p.PushSquash(1f, ry / rx, cx, cy);
            p.FillCircle(cx, cy, rx + Math.Max(1f, rx * 0.04f), C.StoneLine.WithAlpha(0.5f));
            p.FillCircle(cx, cy, rx, water);
            p.FillCircle(cx - (rx * 0.18f), cy - (rx * 0.12f), rx * 0.62f, water.Lighten(0.35f).WithAlpha(0.7f));
            p.StrokeCircle(cx, cy, rx * 0.8f, Math.Max(1f, rx * 0.03f), Rgba.White.WithAlpha(0.6f));
            p.PopTransform();

            // Two lily pads beside the lotus.
            float pad = rx * 0.42f;
            foreach (float side in new[] { -1f, 1f })
            {
                float px = cx + (side * rx * 0.5f);
                p.PushSquash(1f, 0.45f, px, cy);
                p.FillCircle(px, cy, pad + Math.Max(1f, pad * 0.08f), C.IvyLine);
                p.FillCircle(px, cy, pad, C.LawnLight);
                p.FillCircle(px - (pad * 0.2f), cy - (pad * 0.2f), pad * 0.55f, C.IvyLeaf.Lighten(0.2f));
                p.PopTransform();
            }

            float lotus = box.Width * 0.5f;
            Petal(p, Box.FromCenter(cx, cy - (lotus * 0.3f), lotus, lotus));
        }
    }
}
