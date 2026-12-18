using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The design board's components drawn through <see cref="IPainter"/> (spec 002 FR-005, FR-007; the playtest twin of
    /// the Unity client's <c>UiKit</c>), in the reference look of spec 005 (<c>specs/005-reference-look/contracts/look.md</c>
    /// §3). The kit covers:
    /// <list type="bullet">
    /// <item><description>glossy primary buttons in a wooden rim, cream secondary and icon buttons, jam choices;</description></item>
    /// <item><description>the speed and Petals pills, cost pills and badges;</description></item>
    /// <item><description>parchment cards, the bottom sheet, list rows, wells, tabs and toggles;</description></item>
    /// <item><description>wooden signs, candy tiles, pods, slots, booster tiles and the stone furniture (<c>KitGarden.cs</c>).</description></item>
    /// </list>
    /// Sizes are reference units scaled by <see cref="IPainter.Scale"/>, and colors are design tokens.
    /// </summary>
    public static partial class Kit
    {
        public static float U(this IPainter p, float reference) => reference * p.Scale;

        /// <summary>A raised pill or rounded rectangle: the edge color below, the face on top (elev.raised). Returns the face.</summary>
        public static Box Raised(IPainter p, Box box, Rgba face, Rgba edge, float radius, bool pressed = false, Rgba? top = null)
        {
            float lift = p.U(DesignTokens.Elevation.RaisedEdge);
            if (pressed)
            {
                Box sunk = new Box(box.Left, box.Top + lift, box.Right, box.Bottom);
                p.FillRound(sunk, radius, face);
                return sunk;
            }

            p.FillRound(box, radius, edge);
            Box faceBox = new Box(box.Left, box.Top, box.Right, box.Bottom - lift);
            if (top.HasValue)
            {
                p.FillRoundGradient(faceBox, radius, top.Value, face);
            }
            else
            {
                p.FillRound(faceBox, radius, face);
            }

            return faceBox;
        }

        // ---- The Garden recipe (spec 003 FR-006 to FR-008) ----

        /// <summary>
        /// The cream plate an element lies on (spec 003 FR-006, spec 005 §3.3): a soft shadow, its <c>parchment.edge</c>
        /// thickness below, a cream gradient and a thin <c>cream.line</c> outline. It fills <paramref name="box"/> less its
        /// thickness, and returns the plate's top face.
        /// </summary>
        public static Box Plate(IPainter p, Box box, float radius)
        {
            float h = box.Height / p.Scale;
            float depth = p.U(DesignTokens.Garden.Depth(h));
            float line = p.U(DesignTokens.Garden.Outline(h));
            var plate = new Box(box.Left, box.Top, box.Right, box.Bottom - depth);
            float r = Math.Min(radius, plate.Height / 2f);
            p.FillRound(plate.Offset(0f, depth * 2f).Inset(-p.U(2f), 0f), r, C.GardenShadow.WithAlpha(0.16f));
            p.FillRound(plate.Offset(0f, depth), r, C.ParchmentEdge.Darken(0.12f));
            p.FillRoundGradient(plate, r, C.CreamTop, C.ParchmentBottom);
            p.StrokeRound(plate.Inset(line / 2f), r - (line / 2f), line, C.CreamLine);
            return plate;
        }

        /// <summary>
        /// A raised button face in a color set (FR-007): the lip along its bottom edge, the face with its lighter top, a
        /// highlight band and an outline in the set's line. <paramref name="depth"/> is the press (1 sunk into the lip,
        /// below 0 the spring's overshoot); a pressed face also darkens by 8% (spec 005 §3.3). <paramref name="gloss"/> is
        /// the reference look's smooth gloss: a feathered band of the set's lightened top from 4% to 46% of the face that
        /// hugs its top edge, and a thin light line along the straight part of that edge. Returns the content box above
        /// the lip, moved with the press.
        /// </summary>
        public static Box Face(IPainter p, Box face, ColorSet set, float radius, float depth, bool highlight = true, float? lipUnits = null, bool gloss = false)
        {
            float h = face.Height / p.Scale;
            float lip = p.U(lipUnits ?? DesignTokens.Garden.Lip(h));
            float line = p.U(DesignTokens.Garden.Outline(h));
            float travel = Math.Max(0f, lip - p.U(3f));
            float shift = travel * Math.Max(-0.25f, Math.Min(1f, depth));
            float r = Math.Min(radius, face.Height / 2f);
            float dark = 0.08f * Math.Max(0f, Math.Min(1f, depth));

            var whole = new Box(face.Left, face.Top + Math.Max(0f, shift), face.Right, face.Bottom);
            p.FillRound(whole, r, set.Lip.Darken(dark));
            var top = new Box(face.Left, face.Top + shift, face.Right, face.Bottom - lip + shift);
            float topRadius = Math.Min(r, top.Height / 2f);
            p.FillRoundGradient(top, topRadius, set.Top.Darken(dark), set.Face.Darken(dark));
            if (highlight && gloss)
            {
                // The reference's smooth gloss: the lightened top color fading down from the top edge, feathered in three
                // steps so no edge shows, and a thin light line along the straight part of the top edge only.
                float fade = 1f - (dark * 4f);
                Rgba light = set.Top.Lighten(0.35f);
                var band = new Box(top.Left + (top.Width * 0.03f), top.Top + (top.Height * 0.04f), top.Right - (top.Width * 0.03f), top.Top + (top.Height * 0.46f));
                for (int k = 0; k < 3; k++)
                {
                    Box step = band.Inset(top.Width * 0.02f * k, top.Height * 0.02f * k);
                    p.FillRoundGradient(step, Math.Min(step.Height / 2f, topRadius), light.WithAlpha(0.35f / 3f * fade), light.WithAlpha(0f));
                }

                float shine = Math.Max(1f, line * 0.8f);
                p.PushClip(new Box(top.Left + (topRadius * 0.6f), top.Top, top.Right - (topRadius * 0.6f), top.Top + (top.Height * 0.18f)));
                p.StrokeRound(top.Inset(line * 1.6f), Math.Max(0f, topRadius - (line * 1.6f)), shine, Rgba.White.WithAlpha(0.55f * fade));
                p.PopClip();
            }
            else if (highlight)
            {
                float inset = top.Width * 0.07f;
                var band = new Box(top.Left + inset, top.Top + (top.Height * 0.07f), top.Right - inset, top.Top + (top.Height * DesignTokens.Garden.HighlightHeight));
                p.FillRoundGradient(band, Math.Min(band.Height / 2f, topRadius), Rgba.White.WithAlpha(DesignTokens.Garden.HighlightAlpha * (1f - dark * 4f)), Rgba.White.WithAlpha(0f));
            }

            var outline = new Box(face.Left, Math.Min(top.Top, whole.Top), face.Right, face.Bottom);
            p.StrokeRound(outline.Inset(line / 2f), Math.Min(r, outline.Height / 2f) - (line / 2f), line, set.Line);
            return top;
        }

        /// <summary>
        /// A garden button: the plate, then the raised face inset on it (FR-006, FR-007). Returns the face's content box.
        /// Pills pass <c>box.Height / 2</c> as the radius; round buttons a square box.
        /// </summary>
        public static Box GardenButton(IPainter p, Box box, ColorSet set, float radius, float depth, bool highlight = true, bool gloss = false)
        {
            Box plate = Plate(p, box, radius);
            float inset = p.U(DesignTokens.Garden.PlateInset(box.Height / p.Scale));
            Box face = plate.Inset(inset);
            return Face(p, face, set, Math.Max(0f, Math.Min(radius, plate.Height / 2f) - inset), depth, highlight, gloss: gloss);
        }

        /// <summary>
        /// A button raised on its wooden plate (spec 005 FR-044, FR-045; the owner, 2026-10-08: "I hope you changed every
        /// button to the new ones, even Play"): a soft shadow, the plate (<see cref="RaisedPlate(IPainter, Box, float)"/>,
        /// its corners <paramref name="radiusShare"/> of the shorter side) and the face raised on it in <paramref name="set"/>
        /// (<see cref="UiRaster.ButtonFace(int, int, ColorSet, float, bool)"/>, with the reference's smooth gloss when
        /// <paramref name="gloss"/>), sunk by a press. Returns the face's content box, moved with the press.
        /// </summary>
        public static Box RaisedButton(IPainter p, Box box, ColorSet set, float radiusShare, float depth, bool gloss = false)
        {
            if (ReferenceEquals(set, GardenLook.Green) && SkinSlices.TakesGreen(box) && HasSkin(p, SkinSlices.Green))
            {
                // The owner's green button (the 9-slice experiment of 2026-12-13) in place of the plate and the raised face.
                p.Mark("ui.skin.button.green");
                return Skin(p, SkinSlices.GreenFor(box), box).Offset(0f, UiRaster.RaisedFaceSink(Math.Min(box.Width, box.Height), depth));
            }

            RaisedPlate(p, box, radiusShare);
            float side = Math.Min(box.Width, box.Height);
            Box face = UiRaster.RaisedFaceBox(box).Offset(0f, UiRaster.RaisedFaceSink(side, depth));
            p.Mark("ui.button.face.raised");
            p.Picture("ui.button.face/" + set.Name + "/" + Share(radiusShare) + (gloss ? "/gloss" : string.Empty), face, (w, h) => UiRaster.ButtonFace(w, h, set, radiusShare, gloss));
            return UiRaster.RaisedFaceContent(face, side);
        }

        /// <summary>The press of an element (FR-017): its depth now, from the finger and the spring-back.</summary>
        public static float Press(IPainter p, Box box, bool enabled) => enabled ? GardenLook.PressDepth(p.Pressed(box), p.Released(box)) : 0f;

        /// <summary>Starts the squash of a pressed element about its bottom center; end it with <see cref="IPainter.PopTransform"/>.</summary>
        public static void Squash(IPainter p, Box box, float depth, bool tile = false)
        {
            (float sx, float sy) = GardenLook.Squash(depth, tile);
            p.PushSquash(sx, sy, box.CenterX, box.Bottom);
        }

        /// <summary>
        /// A glyph on a garden face (FR-010): light with a dark line under it on colored faces; on cream and white a brown
        /// glyph a little raised (spec 005 FR-044, <see cref="RaisedGlyph"/>).
        /// </summary>
        public static void Glyph(IPainter p, string shapeId, Box box, ColorSet set)
        {
            Rgba glyph = GardenLook.GlyphOn(set);
            if (!GardenLook.LabelOn(set).Volumetric)
            {
                RaisedGlyph(p, shapeId, box, glyph);
                return;
            }

            p.Shape(shapeId, box.Offset(0f, box.Height * 0.06f), set.Line);
            p.Shape(shapeId, box, glyph);
        }

        /// <summary>
        /// Every rewarded ad's mark (spec 005 FR-051): the clapperboard as a blue sticker in <paramref name="box"/>
        /// (<see cref="GardenLook.AdMarkLayers"/>: its dark outline, the white under its stripes, the striped blue board), at
        /// <see cref="GardenLook.AdMarkDisabledAlpha"/> on a greyed button (<paramref name="enabled"/> false).
        /// </summary>
        public static void AdMark(IPainter p, Box box, bool enabled = true)
        {
            if (!enabled)
            {
                p.PushAlpha(GardenLook.AdMarkDisabledAlpha);
            }

            foreach ((string shape, Rgba color) in GardenLook.AdMarkLayers)
            {
                p.Shape(shape, box, color);
            }

            if (!enabled)
            {
                p.PopAlpha();
            }
        }

        /// <summary>
        /// A glyph a little raised on its cream face (spec 005 FR-044, the owner, 2026-10-08: "even the icons on the buttons
        /// look a little volumetric"): <see cref="UiRaster.RaisedGlyph"/> in its picture box round the glyph's
        /// <paramref name="box"/> (<see cref="UiRaster.RaisedGlyphBox"/>).
        /// </summary>
        public static void RaisedGlyph(IPainter p, string shapeId, Box box, Rgba color)
        {
            p.Mark("ui.glyph.raised");
            p.Picture("ui.glyph.raised/" + shapeId + "/" + color.Hex, UiRaster.RaisedGlyphBox(box), (w, h) => UiRaster.RaisedGlyph(Math.Min(w, h), shapeId, color));
        }

        /// <summary>
        /// A soft drop shadow under a raised element (spec 005): four <c>garden.shadow</c> layers, each grown by 1.5% of the
        /// box's shorter side and a quarter of <paramref name="alpha"/>, so its edge fades instead of reading as another
        /// lip; moved down by <paramref name="offsetShare"/> of the shorter side.
        /// </summary>
        public static void SoftShadow(IPainter p, Box box, float radius, float alpha, float offsetShare = 0.05f)
        {
            float s = Math.Min(box.Width, box.Height);
            Box shadow = box.Offset(0f, s * offsetShare);
            for (int k = 0; k < 4; k++)
            {
                float grow = s * 0.015f * k;
                p.FillRound(shadow.Inset(-grow), Math.Max(0f, radius) + grow, C.GardenShadow.WithAlpha(alpha / 4f));
            }
        }

        /// <summary>
        /// A shape with the label look (the ▶ of PLAY, FR-010): its extrusion and outline in the look's line, then the
        /// fill, so it matches the letters next to it. <paramref name="em"/> is the letters' size in pixels.
        /// </summary>
        public static void VolumetricShape(IPainter p, string shapeId, Box box, TextLook look, float em)
        {
            float unit = box.Width / 2f / ShapeRaster.Margin;
            float grow = look.OutlineEm * em / Math.Max(1f, unit);
            Func<float, float, float> sdf = ShapeLibrary.Get(shapeId);
            string key = shapeId + "/line/" + Math.Round(grow, 2).ToString(System.Globalization.CultureInfo.InvariantCulture);
            Func<float, float, float> lined = (x, y) => sdf(x, y) - grow;
            float step = Math.Max(1f, look.ExtrudeEm * em / 4f);
            p.ShapeOf(key, lined, box.Offset(0f, (look.ExtrudeEm + 0.05f) * em), C.GardenShadow.WithAlpha(look.ShadowAlpha));
            for (int k = 4; k >= 0; k--)
            {
                p.ShapeOf(key, lined, box.Offset(0f, k * step), look.Outline);
            }

            p.Shape(shapeId, box, look.FillTop);
        }

        /// <summary>
        /// The leaves and white flower over a main button's corners (FR-011a): never a touch target, drawn after the button
        /// so they may overlap its plate, and switched off as one setting (<see cref="DesignTokens.Garden.Decorations"/>).
        /// </summary>
        public static void Decoration(IPainter p, Box button) => Decoration(p, GardenLook.DecorationBoxes(button));

        /// <summary>
        /// The same leaves and flower in the two boxes of <paramref name="boxes"/> (<see cref="GardenLook.DecorationBoxes"/>):
        /// never a touch target.
        /// </summary>
        public static void Decoration(IPainter p, (Box TopLeft, Box BottomRight) boxes)
        {
            if (!DesignTokens.Garden.Decorations)
            {
                return;
            }

            p.Mark("ui.deco.garden");
            (Box topLeft, Box bottomRight) = boxes;
            string picture = PainterBase.DecorPrefix + OwnerPictures.ButtonLeaves;
            if (p.HasSprite(picture))
            {
                // The owner's sprig (pictures.md D7) on the top-left corner, turned half way for the bottom-right one.
                OwnerPicture(p, picture, topLeft);
                OwnerPicture(p, picture, bottomRight, mirror: true, turn: true);
                return;
            }

            DecorationCluster(p, topLeft, flipped: false);
            DecorationCluster(p, bottomRight, flipped: true);
        }

        private static void DecorationCluster(IPainter p, Box box, bool flipped)
        {
            foreach (DecorationPart part in GardenLook.DecorationParts)
            {
                (Rgba fill, Rgba line) = GardenLook.DecorationColors(part);
                bool leaf = part != DecorationPart.Petals && part != DecorationPart.Center;
                float stroke = leaf ? 0.032f : 0.02f;
                string key = "ui.deco.garden/" + part + (flipped ? "/flipped" : string.Empty);
                p.ShapeOf(key + "/line", ShapeLibrary.DecorationPartSdf(part, stroke, flipped), box, line);
                p.ShapeOf(key, ShapeLibrary.DecorationPartSdf(part, -stroke * 0.6f, flipped), box, fill);
            }
        }

        /// <summary>
        /// A short sparkle burst around a point (spec 003 FR-020): eight sparkles fly out and fade in 0.8 s.
        /// <paramref name="since"/> is the seconds since the reward; nothing draws outside 0–0.8 s.
        /// </summary>
        public static void SparkleBurst(IPainter p, float cx, float cy, float size, float since)
        {
            const float seconds = 0.8f;
            if (since < 0f || since >= seconds)
            {
                return;
            }

            p.Mark("fx.sparkle");
            float k = since / seconds;
            p.PushAlpha(1f - (k * k));
            for (int i = 0; i < 8; i++)
            {
                double a = (i * Math.PI / 4) + 0.3;
                float d = size * (0.4f + (1.1f * Ease(k)));
                float s = size * (0.36f + (0.2f * (i % 2))) * (1f - (0.4f * k));
                Rgba color = i % 2 == 0 ? C.PetalCenter : Rgba.White;
                p.Shape("fx.sparkle", Box.FromCenter(cx + (float)(Math.Cos(a) * d), cy + (float)(Math.Sin(a) * d), s, s), color);
            }

            p.PopAlpha();
        }

        /// <summary>
        /// A volumetric 2D block (board cells, pods, slot pods; spec 003 FR-022, FR-023): its darker lip along the bottom,
        /// the face with a lighter top, a soft highlight band and a thin translucent outline, drawn in the plane. Returns
        /// the face above the lip; <paramref name="pressed"/> sinks the face into its lip.
        /// </summary>
        public static Box Block(IPainter p, Box box, Rgba face, Rgba lip, float radius, float lipPx, float highlightAlpha, bool pressed = false, Rgba? top = null)
        {
            float line = Math.Max(1f, p.U(2f));
            float sink = pressed ? Math.Max(0f, lipPx - p.U(3f)) : 0f;
            Box whole = new Box(box.Left, box.Top + sink, box.Right, box.Bottom);
            float r = Math.Min(radius, whole.Height / 2f);
            p.FillRound(whole, r, lip);
            var faceBox = new Box(box.Left, box.Top + sink, box.Right, box.Bottom - lipPx + sink);
            p.FillRoundGradient(faceBox, Math.Min(r, faceBox.Height / 2f), top ?? face.Lighten(0.1f), face);
            if (highlightAlpha > 0f)
            {
                float inset = faceBox.Width * 0.1f;
                var band = new Box(faceBox.Left + inset, faceBox.Top + (faceBox.Height * 0.07f), faceBox.Right - inset, faceBox.Top + (faceBox.Height * 0.33f));
                p.FillRoundGradient(band, Math.Min(band.Height / 2f, r * 0.7f), Rgba.White.WithAlpha(highlightAlpha), Rgba.White.WithAlpha(0f));
            }

            p.StrokeRound(whole.Inset(line / 2f), r - (line / 2f), line, C.GardenShadow.WithAlpha(0.3f));
            return faceBox;
        }

        /// <summary>A board cell's lip: <c>garden.cell_lip</c>, but never more than 18% of a small cell.</summary>
        public static float CellLip(IPainter p, float cellHeight) => Math.Min(p.U(DesignTokens.Garden.CellLip), cellHeight * 0.18f);

        /// <summary>A pod's lip: <c>garden.pod_lip</c>, but never more than 12% of a small pod.</summary>
        public static float PodLip(IPainter p, float podHeight) => Math.Min(p.U(DesignTokens.Garden.PodLip), podHeight * 0.12f);

        // ---- Buttons ----

        /// <summary>
        /// The green primary button (Play, Next, Claim, Resume, Continue, Free rescue; spec 005 §3.3): a glossy green pill
        /// raised on its wooden plate (<see cref="RaisedButton"/>, FR-045) with a volumetric white label outlined in dark green (FR-009, FR-012). Pressed, the face
        /// sinks into its lip and darkens. <paramref name="decorate"/> adds the leaves and flower,
        /// <paramref name="playArrow"/> the ▶ as tall as the letters, and <paramref name="breathe"/> the idle breath of
        /// the one waiting button (FR-019). <paramref name="set"/> picks another color (<see cref="GardenLook.Orange"/>).
        /// </summary>
        public static void PrimaryButton(IPainter p, Box box, string label, Action? action, TypeStyle? style = null, string? iconId = null, bool decorate = false, bool playArrow = false, bool breathe = false, ColorSet? set = null, bool hero=false, string? heroArt=null, TextLook? letters=null)
        {
            p.Mark("ui.button.primary");
            bool enabled = action != null;
            ColorSet colors = set ?? GardenLook.Green;
            bool illustrated=ReferenceEquals(colors,GardenLook.Green)&&p.HasSprite(PrimaryActionDesign.Plain);
            if (!enabled)
            {
                colors = colors.Disabled();
            }

            float depth = Press(p, box, enabled);
            bool breathing = breathe && enabled && depth == 0f;
            if (breathing)
            {
                p.PushTransform(0f, 0f, GardenLook.Breathe(p.Now), box.CenterX, box.CenterY);
            }

            Squash(p, box, depth);
            if(illustrated&&!enabled)p.PushAlpha(.55f);
            Box f;
            if(illustrated)
            {
                if(!hero&&HasSkin(p,SkinSlices.Green)){p.Mark("ui.skin.button.green");f=Skin(p,SkinSlices.GreenFor(box),box);}
                else
                {
                    if(hero)SlicedSprite(p,heroArt??PrimaryActionDesign.Play,box,.25f,.30f);else SlicedSprite(p,decorate ? PrimaryActionDesign.Decorated : PrimaryActionDesign.Plain,box,PrimaryActionDesign.BorderX(decorate),PrimaryActionDesign.BorderY);
                    f=PrimaryActionDesign.Content(box,decorate,hero);
                }
                p.Mark("font.shop");
            }
            else f=RaisedButton(p, box, colors, 0.5f, depth, gloss: enabled);
            TypeStyle s = style ?? T.Button;
            if(illustrated)s=PrimaryActionDesign.Type(s);
            TextLook look = letters ?? (illustrated ? hero ? PrimaryActionDesign.PlayLetters : PrimaryActionDesign.Letters : TextLook.OnGloss(colors));
            float side = f.Height * (illustrated ? .15f : .45f);
            if (playArrow)
            {
                p.Mark("ui.play");
                float em = s.Size * p.Scale;
                float textWidth = p.MeasureText(label, s);
                float arrow = em * 0.92f;
                float gap = em * 0.1f;
                float k = Math.Min(1f, (f.Width - (side * 2f)) / Math.Max(1f, textWidth + gap + arrow));
                float start = f.CenterX - (((textWidth + gap + arrow) * k) / 2f);
                p.Text(label, start + (textWidth * k / 2f), f.CenterY, s, C.TextOnColor, sizeScale: k, look: look);
                VolumetricShape(p, "ui.play", Box.FromCenter(start + ((textWidth + gap) * k) + (arrow * k / 2f), f.CenterY + (em * k * 0.02f), arrow * k, arrow * k), look, em * k);
            }
            else if (iconId != null)
            {
                float icon = f.Height * 0.5f;
                float textWidth = Math.Min(p.MeasureText(label, s), f.Width - (f.Height * 1.4f));
                float start = f.CenterX - ((icon + p.U(14f) + textWidth) / 2f);
                Box iconBox=Box.FromCenter(start+(icon/2f),f.CenterY,icon,icon);
                if(iconId=="currency.petal")Petal(p,iconBox);else if(iconId=="ui.ad")AdMark(p,iconBox,enabled);else Glyph(p,iconId,iconBox,colors);
                p.Text(label, start + icon + p.U(14f) + (textWidth / 2f), f.CenterY, s, C.TextOnColor, textWidth, look: look);
            }
            else
            {
                float cy = f.CenterY - (hero && illustrated && letters == null ? f.Height * PrimaryActionDesign.PlayTextLift : 0f);
                if(hero&&illustrated&&letters==null&&PrimaryActionDesign.PlayUnder!=null)p.Text(label, f.CenterX, cy, s, C.TextOnColor, f.Width - (side * 2f), look: PrimaryActionDesign.PlayUnder);
                p.Text(label, f.CenterX, cy, s, C.TextOnColor, f.Width - (side * 2f), look: look);
            }

            if (decorate&&!illustrated)
            {
                Decoration(p, box);
            }
            if(illustrated&&!enabled)p.PopAlpha();

            p.PopTransform();
            if (breathing)
            {
                p.PopTransform();
            }

            if (action != null)
            {
                p.Hit(Touch(p, box), action);
            }
        }

        /// <summary>
        /// The cream secondary button (Restart, Settings, Home, ×2 reward, Get +N; spec 005 §3.3): a cream face raised on
        /// its wooden plate (<see cref="RaisedButton"/>, FR-045) with a brown label and an optional brown glyph on the left (Restart's ⟳).
        /// </summary>
        public static void SecondaryButton(IPainter p, Box box, string label, Action? action, string? iconId = null, TypeStyle? style = null)
        {
            p.Mark("ui.button.secondary");
            bool enabled = action != null;
            float depth = Press(p, box, enabled);
            p.PushAlpha(enabled ? 1f : 0.55f);
            Squash(p, box, depth);
            Box f = RaisedButton(p, box, GardenLook.Cream, 0.5f, depth);
            TypeStyle s = style ?? PopupDesign.Label;
            TextLook look = GardenLook.LabelOn(GardenLook.Cream);
            if (iconId != null)
            {
                // The glyph a little taller than the letters, as the reference's ⟳ on "Restart Level".
                float icon = f.Height * 0.7f;
                float textWidth = Math.Min(p.MeasureText(label, s), f.Width - (f.Height * 1.6f));
                float start = f.CenterX - ((icon + p.U(16f) + textWidth) / 2f);
                Box iconBox = Box.FromCenter(start + (icon / 2f), f.CenterY, icon, icon);
                if (iconId == "ui.ad") AdMark(p, iconBox, enabled); else Glyph(p, iconId, iconBox, GardenLook.Cream);
                p.Text(label, start + icon + p.U(16f) + (textWidth / 2f), f.CenterY, s, C.InkBrown, textWidth, look: look);
            }
            else
            {
                p.Text(label, f.CenterX, f.CenterY, s, C.InkBrown, f.Width - (f.Height * 0.7f), look: look);
            }

            p.PopTransform();
            p.PopAlpha();
            if (action != null)
            {
                p.Hit(Touch(p, box), action);
            }
        }

        /// <summary>
        /// A plain text action on a popup (the confirmations' Cancel; the owner, 2026-12-18: "Cancel without outlines,
        /// without anything: not a button, a text button, so the player does not feel like tapping it"): soft brown letters
        /// with no face, plate or outline, fading a little while pressed; the touch stays the whole box (at least the touch
        /// minimum). Not interactable, it fades to 55%.
        /// </summary>
        public static void TextAction(IPainter p, Box box, string label, Action? action, TypeStyle? style = null)
        {
            p.Mark("ui.button.text");
            bool enabled = action != null;
            float depth = Press(p, box, enabled);
            p.PushAlpha(enabled ? 1f - (0.4f * depth) : 0.55f);
            p.Text(label, box.CenterX, box.CenterY, style ?? PopupDesign.TextAction, C.InkBrownSoft, box.Width);
            p.PopAlpha();
            if (action != null)
            {
                p.Hit(Touch(p, box), action);
            }
        }

        /// <summary>
        /// An icon button (Settings, Pause, close, back, edit; spec 005 §3.3): a rounded square (radius
        /// <see cref="GardenLook.IconRadiusShare"/> of the size) in a light wood rim (<see cref="IconRim"/>) round one domed
        /// cream cushion with a lip and an outline, and a brown glyph at about 40% of the size. Close is cream with a brown ✕
        /// like every icon button. <paramref name="set"/> paints another face. (The owner, 2026-10-06: every round button
        /// became a rounded square in a wood rim like Play's; they were circles, and only Pause a squircle.) The close is
        /// the popups' round close instead (<see cref="UiRaster.RoundClose"/>; the owner, 2026-12-12).
        /// </summary>
        public static void RoundButton(IPainter p, float cx, float cy, float size, string shapeId, Action? action, Rgba? glyph = null, ColorSet? set = null)
        {
            p.Mark("ui.button.round");
            Box box = Box.FromCenter(cx, cy, size, size);
            if (shapeId == "ui.close" && set == null && !glyph.HasValue)
            {
                // The popups' round close (the owner, 2026-12-12: "a round close as in Squeeze Pop, for every popup").
                p.Mark("ui.close.round");
                Squash(p, box, Press(p, box, action != null));
                if (!OwnerPicture(p, PainterBase.DecorPrefix + OwnerPictures.CloseRound, box)) p.Picture("ui.close.round", box, (w, h) => UiRaster.RoundClose(Math.Max(w, h)));
                p.PopTransform();
                if (action != null)
                {
                    p.Hit(Touch(p, box), action);
                }

                return;
            }

            string? asset=GameNavigationDesign.Control(shapeId);
            if(set==null&&!glyph.HasValue&&asset!=null&&p.HasSprite(asset))
            {
                Squash(p,box,Press(p,box,action!=null));p.Sprite(asset,box);p.PopTransform();if(action!=null)p.Hit(Touch(p,box),action);return;
            }
            ColorSet colors = set ?? GardenLook.White;
            float depth = Press(p, box, action != null);
            Squash(p, box, depth);
            Box f = RimmedIconFace(p, box, colors, depth);
            float g = size * GlyphShare(shapeId) * GardenLook.IconRimGlyph;
            Box glyphBox = Box.FromCenter(f.CenterX, f.CenterY, g, g);
            if (glyph.HasValue)
            {
                p.Shape(shapeId, glyphBox, glyph.Value);
            }
            else
            {
                Glyph(p, shapeId, glyphBox, colors);
            }

            p.PopTransform();
            if (action != null)
            {
                p.Hit(Touch(p, box), action);
            }
        }

        /// <summary>
        /// The round info button (the owner's blue "i", <c>Decor/info-round.png</c>, <see cref="OwnerPictures.InfoRound"/>;
        /// Slingshot+'s header since the owner's word of 2026-12-14): the owner's picture, squashed by a press; while it is
        /// missing a glossy blue ball (<see cref="UiRaster.Ball"/> in <c>set.blue</c>) in a cream ring with a cream "i" drawn
        /// as a dot over a bar.
        /// </summary>
        public static void InfoButton(IPainter p, float cx, float cy, float size, Action? action)
        {
            p.Mark(OwnerPictures.SlotOf(OwnerPictures.InfoRound));
            Box box = Box.FromCenter(cx, cy, size, size);
            Squash(p, box, Press(p, box, action != null));
            if (!OwnerPicture(p, PainterBase.DecorPrefix + OwnerPictures.InfoRound, box))
            {
                ColorSet blue = GardenLook.Blue;
                p.FillCircle(cx, cy, size / 2f, C.CreamFace);
                float ball = size * 0.8f;
                p.Picture("ui.badge.ball/blue", Box.FromCenter(cx, cy, ball, ball), (w, h) => UiRaster.Ball(Math.Min(w, h), blue.Face, blue.Top, blue.Lip, blue.Line));
                float stem = size * 0.12f;
                p.FillCircle(cx, cy - (size * 0.17f), stem * 0.62f, C.CreamTop);
                p.FillRound(new Box(cx - (stem / 2f), cy - (size * 0.06f), cx + (stem / 2f), cy + (size * 0.22f)), stem / 2f, C.CreamTop);
            }

            p.PopTransform();
            if (action != null)
            {
                p.Hit(Touch(p, box), action);
            }
        }

        /// <summary>
        /// The box share of a glyph on a round button, so each glyph looks about 46% of the button as in the reference:
        /// the shapes fill their boxes differently (the pause bars are slim, the gear is wide).
        /// </summary>
        private static float GlyphShare(string shapeId) => shapeId switch
        {
            "ui.pause" => 0.8f,
            "ui.close" => 0.74f,
            "ui.settings" => 0.66f,
            "ui.back" => 0.64f,
            _ => 0.6f,
        };

        /// <summary>
        /// An icon button's plate and raised face (spec 005 FR-044, the owner, 2026-10-08: "the rim is volumetric and the
        /// button seems to come a little out of it, as if laid on a volumetric plane"; contracts/look.md §6.18): a soft
        /// shadow, the wooden plate of <see cref="GardenLook.IconRadius"/> whose border rounds over
        /// (<see cref="UiRaster.RaisedPlate"/>), and the cream face raised on it (<see cref="UiRaster.RaisedFace"/> in
        /// <see cref="UiRaster.RaisedFaceBox"/>), which a press sinks by up to 3% of the button. Returns the face's content
        /// box (<see cref="UiRaster.RaisedFaceContent"/>), moved with the press.
        /// </summary>
        public static Box RimmedIconFace(IPainter p, Box box, ColorSet set, float depth) => RaisedButton(p, box, set, GardenLook.IconRadiusShare, depth);

        /// <summary>
        /// The wooden plate of an icon button and the speed pill (<see cref="RimmedIconFace"/>) and the profile avatar's
        /// border (<c>ui.button.rim</c>, spec 005 FR-044): a soft shadow and <see cref="UiRaster.ButtonPlate(int, int)"/>
        /// filling <paramref name="box"/>, its corners <see cref="GardenLook.IconRadius"/>.
        /// </summary>
        public static void RaisedPlate(IPainter p, Box box) => RaisedPlate(p, box, GardenLook.IconRadiusShare);

        /// <summary>The wooden plate of a button whose corners are <paramref name="radiusShare"/> of its shorter side (0.5 for a pill).</summary>
        public static void RaisedPlate(IPainter p, Box box, float radiusShare)
        {
            p.Mark("ui.button.rim");
            SoftShadow(p, box, Math.Min(box.Width, box.Height) * radiusShare, 0.24f, 0.07f);
            p.Picture("ui.button.plate/" + Share(radiusShare), box, (w, h) => UiRaster.ButtonPlate(w, h, radiusShare));
        }

        /// <summary>
        /// The face of an icon button, the speed pill and the booster tile (spec 005 §3.3): a soft shadow,
        /// the lip and the outline around a single domed cushion on cream sets (peach toward the edges, a lighter middle
        /// feathered in), or a light rim around a domed face in the set's color on colored sets. Returns the content box
        /// (9% of the shorter side inside the face), moved with the press.
        /// </summary>
        public static Box IconFace(IPainter p, Box box, ColorSet set, float radius, float depth)
        {
            float s = Math.Min(box.Width, box.Height);
            bool cream = !GardenLook.LabelOn(set).Volumetric;
            float lip = s * (cream ? 0.07f : 0.085f);
            float rim = s * 0.09f;
            float line = Math.Max(p.U(2f), s * (cream ? GardenLook.IconLineCream : GardenLook.IconLineColored));
            float shift = lip * 0.7f * Math.Max(-0.25f, Math.Min(1f, depth));
            float dark = 0.08f * Math.Max(0f, Math.Min(1f, depth));
            float r = Math.Min(radius, s / 2f);

            SoftShadow(p, box, r, 0.2f, 0.06f);
            var whole = new Box(box.Left, box.Top + Math.Max(0f, shift), box.Right, box.Bottom);
            p.FillRound(whole, r, set.Lip.Darken(dark));
            var top = new Box(box.Left, box.Top + shift, box.Right, box.Bottom - lip + shift);
            float topRadius = Math.Min(r, top.Height / 2f);
            Box inner = top.Inset(rim);
            float innerRadius = Math.Max(0f, topRadius - rim);
            if (cream)
            {
                // One domed cushion: the face's peach, a little deeper toward the bottom, and a lighter middle in three
                // feathered steps (no ring, no dish).
                p.FillRoundGradient(top, topRadius, set.Face.Darken(dark), set.Face.Darken(0.04f + dark));
                for (int k = 0; k < 3; k++)
                {
                    float inset = s * (0.08f + (0.04f * k));
                    Box dome = top.Inset(inset);
                    p.FillRoundGradient(dome, Math.Max(0f, topRadius - inset), set.Top.Darken(dark).WithAlpha(0.5f), set.Top.WithAlpha(0f));
                }
            }
            else
            {
                p.FillRoundGradient(top, topRadius, set.Top.Darken(dark), set.Face.Darken(dark));
                p.FillRoundGradient(inner, innerRadius, set.Top.Darken(dark), set.Face.Darken(dark));
                var band = new Box(inner.Left + (inner.Width * 0.12f), inner.Top + (inner.Height * 0.06f), inner.Right - (inner.Width * 0.12f), inner.Top + (inner.Height * 0.42f));
                p.FillRoundGradient(band, Math.Min(band.Height / 2f, innerRadius), Rgba.White.WithAlpha(0.4f), Rgba.White.WithAlpha(0f));
            }

            var outline = new Box(box.Left, Math.Min(top.Top, whole.Top), box.Right, box.Bottom);
            p.StrokeRound(outline.Inset(line / 2f), Math.Min(r, outline.Height / 2f) - (line / 2f), line, set.Line);
            return inner;
        }

        /// <summary>
        /// The speed pill of the gameplay top bar (spec 005 §3.3; the owner, 2026-10-06): the icon buttons' rounded square
        /// style in its wood rim, wider, with only the <c>ui.fast</c> chevrons (▶▶▶) in the middle, no number. While fast
        /// forward is on (<paramref name="on"/>) it lights up: a <c>garden.glow</c> halo round the rim and the chevrons in
        /// the green of a switched-on toggle. With its pictures (the owner's blue look, 2026-12-16) it is the blue pill with two
        /// chevrons, green while on, and "2x" drawn over its right.
        /// </summary>
        public static void SpeedPill(IPainter p, Box box, bool on, Action? action)
        {
            p.Mark("ui.pill.speed");
            if(p.HasSprite(GameNavigationDesign.Speed(on)))
            {
                Squash(p,box,Press(p,box,action!=null));p.Sprite(GameNavigationDesign.Speed(on),box);
                ProfileGamePainter.Label(p,GameNavigationDesign.SpeedLabel(box),"2x",NavigationSkin.Tab,on ? ShopBodyDesign.MoneyLetters : ShopBodyDesign.Letters);
                p.PopTransform();if(action!=null)p.Hit(Touch(p,box),action);return;
            }
            float depth = Press(p, box, action != null);
            Squash(p, box, depth);
            float radius = GardenLook.IconRadius(box);
            if (on)
            {
                for (int k = GardenLook.SpeedGlowLayers; k >= 1; k--)
                {
                    float grow = box.Height * GardenLook.SpeedGlowGrow * k;
                    p.FillRound(box.Inset(-grow), radius + grow, C.GardenGlow.WithAlpha(GardenLook.SpeedGlowAlpha / GardenLook.SpeedGlowLayers));
                }
            }

            Box f = RimmedIconFace(p, box, GardenLook.White, depth);
            IconPart glyph = on ? GardenLook.FastGlyphOn : GardenLook.FastGlyph;
            float side = box.Height * GardenLook.SpeedGlyphShare * GardenLook.IconRimGlyph;
            Box fast = Box.FromCenter(f.CenterX, f.CenterY, side, side);
            RaisedGlyph(p, glyph.ShapeId, fast, glyph.Fill);

            p.PopTransform();
            if (action != null)
            {
                p.Hit(Touch(p, box), action);
            }
        }

        /// <summary>
        /// The gameplay level label: the Level sign, red on a Hard level and purple on a Super Hard one instead of the HARD /
        /// SUPER HARD badge (the owner, 2026-12-13; <see cref="NavigationSkin.LevelSign"/>).
        /// </summary>
        public static void LevelPill(IPainter p, Box box, string text, LevelTone tone = LevelTone.Normal)
        {
            p.Mark("ui.pill.level");
            WoodSign(p, box, text, T.LevelPill, SignDecor.Ivy, signAsset: NavigationSkin.LevelSign(tone));
        }

        /// <summary>
        /// The HARD or SUPER HARD badge under the level label (frames 8 and 9; FR-014): since spec 005 FR-047 a glossy pill
        /// raised on its wooden plate, as the buttons (<see cref="RaisedButton"/>).
        /// </summary>
        public static void Badge(IPainter p, Box box, string text, Rgba color, string slotId)
        {
            p.Mark(slotId);
            ColorSet set = ColorSet.From(slotId, color);
            Box f = RaisedButton(p, box, set, 0.5f, 0f, gloss: true);
            p.Text(text, f.CenterX, f.CenterY, T.Badge, C.TextOnColor, f.Width * 0.9f, look: TextLook.OnColor(set));
        }

        /// <summary>
        /// A count badge (booster charges, "+N" on a stack; spec 005 §3.4): white digits on a <c>badge.green</c> disc with a
        /// white ring (10% of its size) and a thin dark outline.
        /// </summary>
        public static void CountBadge(IPainter p, float cx, float cy, float size, string text, float digitScale = 1f)
        {
            p.Mark("ui.badge.count");
            float scale = size / p.U(48f);
            float width = Math.Max(size, p.MeasureText(text, T.Badge, scale * digitScale) + (size * 0.55f));
            Box box = Box.FromCenter(cx, cy, width, size);
            float ring = size * 0.1f;
            float line = Math.Max(1f, size * 0.03f);
            Box outer = box.Inset(-(ring + line));
            float r = outer.Height / 2f;
            SoftShadow(p, outer, r, 0.25f, 0.07f);
            p.FillRound(outer, r, C.GardenShadow.WithAlpha(0.8f));
            p.FillRound(box.Inset(-ring), (size / 2f) + ring, Rgba.White);
            p.FillRoundGradient(box, size / 2f, C.BadgeGreen.Lighten(0.14f), C.BadgeGreen);
            p.Text(text, cx, cy + (size * 0.02f), T.Badge, C.TextOnColor, width * 0.9f, sizeScale: scale * digitScale);
        }

        /// <summary>
        /// An icon badge (the shirt Home's Wardrobe avatar wore from the owner's note of 2026-10-04 until the bottom menu,
        /// spec 005 FR-030, took the avatar's place; no screen shows it now): a white glyph on the count
        /// badge's green disc with its white ring and thin dark outline (<see cref="CountBadge"/>), <paramref name="size"/>
        /// the disc's diameter.
        /// </summary>
        public static void IconBadge(IPainter p, float cx, float cy, float size, string shapeId)
        {
            p.Mark("ui.badge.count");
            Box box = Box.FromCenter(cx, cy, size, size);
            float ring = size * 0.1f;
            float line = Math.Max(1f, size * 0.03f);
            Box outer = box.Inset(-(ring + line));
            float r = outer.Height / 2f;
            SoftShadow(p, outer, r, 0.25f, 0.07f);
            p.FillRound(outer, r, C.GardenShadow.WithAlpha(0.8f));
            p.FillRound(box.Inset(-ring), (size / 2f) + ring, Rgba.White);
            p.FillRoundGradient(box, size / 2f, C.BadgeGreen.Lighten(0.14f), C.BadgeGreen);
            p.Shape(shapeId, box.Inset(size * 0.2f), Rgba.White);
        }

        /// <summary>A price tag (a booster without charges): since spec 005 a <see cref="CostPill"/> with the lotus.</summary>
        public static void PriceTag(IPainter p, Box box, int price) => CostPill(p, box, Cost.Petals(price));

        /// <summary>
        /// A cost pill (spec 005 §3.4; jam choices, booster tiles, the purchase confirmation): since spec 005 FR-047 a cream
        /// pill raised like the rows (<see cref="RaisedRow(IPainter, Box, float, ColorSet?)"/>) holding the lotus and a brown
        /// price, or, as a <paramref name="button"/> (every price that buys: the Store's Shop and outfits, the Wardrobe's
        /// outfits, the avatars; spec 005 FR-049, the owner, 2026-10-08: "green with the rim, as in the Animations store"),
        /// the glossy green face raised on its wooden plate (<see cref="RaisedButton"/>, as <c>ClearingButton</c>'s Buy)
        /// holding the lotus and a white price; the blue clapperboard and "Free" (a rewarded ad, spec 005 FR-051), or "×N" charges in big digits after
        /// <paramref name="chargeIcon"/> (the booster's icon, at 80% of the pill's height) when given. <paramref name="text"/>
        /// replaces the amount's text next to the same icon (the win's reward pill: the lotus and "+N" counting up).
        /// </summary>
        public static void CostPill(IPainter p, Box box, Cost cost, string? text = null, IReadOnlyList<IconPart>? chargeIcon = null, bool button = false)
        {
            p.Mark("ui.pill.cost");
            float line = Math.Max(p.U(2f), box.Height * 0.05f);
            if (button)
            {
                RaisedButton(p, box, GardenLook.Green, 0.5f, 0f, gloss: true);
                Box face = UiRaster.RaisedFaceBox(box);
                box = new Box(face.Left, face.Top, face.Right, face.Bottom - (box.Height * UiRaster.FaceSide));
            }
            else
            {
                RaisedRow(p, box, box.Height / 2f);
                box = new Box(box.Left, box.Top, box.Right, box.Bottom - (box.Height * RaisedRowSide));
            }

            float h = box.Height;

            // Charges ("×2") get bigger digits, as large as the reference's prices look next to their icons.
            bool charges = cost.Kind == CostKind.Charges && text == null;
            text ??= cost.Kind switch
            {
                CostKind.Petals => NumberText.Group(cost.Amount),
                CostKind.Free => PlaytestText.T("common.free"),
                _ => PlaytestText.F("common.charges", cost.Amount),
            };
            TypeStyle s = PrimaryActionDesign.Type(T.Count);
            float scale = h * (charges ? 0.66f : 0.56f) / p.U(s.Size);
            bool withCharge = charges && chargeIcon != null;
            float icon = cost.Kind == CostKind.Petals ? h * 0.86f : cost.Kind == CostKind.Free ? h * GardenLook.AdMarkPillShare : withCharge ? h * 0.8f : 0f;
            float gap = icon > 0f ? h * 0.16f : 0f;
            float textWidth = Math.Min(p.MeasureText(text, s, scale), box.Width - icon - gap - (h * 0.5f));
            float start = box.CenterX - ((icon + gap + textWidth) / 2f);
            Box iconBox = Box.FromCenter(start + (icon / 2f), box.CenterY, icon, icon);
            if (cost.Kind == CostKind.Petals)
            {
                Petal(p, iconBox);
            }
            else if (cost.Kind == CostKind.Free)
            {
                // The rewarded choice: the clapperboard, every rewarded ad's mark, as its blue sticker (spec 005 FR-051).
                AdMark(p, iconBox);
            }
            else if (withCharge && chargeIcon != null)
            {
                IconParts(p, iconBox, chargeIcon);
            }

            if (button)
            {
                p.Text(text, start + icon + gap + (textWidth / 2f), box.CenterY, s, C.TextOnColor, textWidth, scale, TextLook.OnColor(GardenLook.Green));
            }
            else
            {
                p.Text(text, start + icon + gap + (textWidth / 2f), box.CenterY, s, C.InkBrown, textWidth, scale, TextLook.Plain(C.InkBrown));
            }
        }

        /// <summary>
        /// The currency's symbol (the Coins since the owner's switch of 2026-12-13; the code keeps the Petals name): the owner's
        /// coin picture (<see cref="OwnerPictures.CurrencyCoin"/>) when it is embedded, else the drawn pink lotus with its
        /// outline and light tips (FR-006; spec 005 contracts/look.md §3.4).
        /// </summary>
        public static void Petal(IPainter p, Box box)
        {
            if (OwnerPicture(p, CoinPicture, box))
            {
                p.Mark("currency.petal");
                return;
            }

            IconParts(p, box, GardenLook.Coin);
        }

        /// <summary>The game's lotus (the loader's): the owner's lotus picture, else the drawn lotus. Never the currency.</summary>
        public static void Lotus(IPainter p, Box box)
        {
            if (!OwnerPicture(p, LotusPicture, box))
            {
                IconParts(p, box, GardenLook.Lotus);
            }
        }

        private const string CoinPicture = PainterBase.IconPrefix + OwnerPictures.CurrencyCoin;

        private const string LotusPicture = PainterBase.IconPrefix + OwnerPictures.CurrencyLotus;

        /// <summary>
        /// A multi-part icon (spec 005 contracts/look.md §3.4, §3.8: the lotus, the colored booster icons): each part's
        /// outline (the shape grown by its <see cref="IconPart.Grow"/>), then its fill, back to front. A
        /// <paramref name="grey"/> icon (a disabled booster) draws every part in grey. A booster's icon
        /// (<see cref="GardenLook.BoosterOf"/>) is the owner's picture instead when it is embedded (pictures.md D1–D4),
        /// faded when grey.
        /// </summary>
        public static void IconParts(IPainter p, Box box, IReadOnlyList<IconPart> parts, bool grey = false)
        {
            string? booster = GardenLook.BoosterOf(parts);
            string picture = booster == null ? string.Empty : PainterBase.IconPrefix + OwnerPictures.BoosterIcon(booster);
            if (booster != null && p.HasSprite("shop/boost-" + booster)) picture = "shop/boost-" + booster;
            if (booster != null && p.HasSprite(picture))
            {
                p.PushAlpha(grey ? GardenLook.PictureDisabledAlpha : 1f);
                p.Sprite(picture, box);
                p.PopAlpha();
                return;
            }

            foreach (IconPart part in parts)
            {
                if (part.Line.HasValue && part.Grow > 0f)
                {
                    Func<float, float, float> sdf = ShapeLibrary.Get(part.ShapeId);
                    float grow = part.Grow;
                    Rgba line = grey ? part.Line.Value.Grey() : part.Line.Value;
                    p.ShapeOf(part.ShapeId + "/line/" + grow.ToString("0.###", CultureInfo.InvariantCulture), (x, y) => sdf(x, y) - grow, box, line);
                }

                p.Shape(part.ShapeId, box, grey ? part.Fill.Grey() : part.Fill);
            }
        }

        /// <summary>
        /// The Petals balance pill (frames 2, 3 and 17; spec 005 §3.4; <see cref="PetalsPillParts"/>): a cream pill raised on
        /// its wooden plate as the buttons (spec 005 FR-047, <see cref="RaisedButton"/>) that fits its content inside <paramref name="box"/> (placed by <paramref name="align"/>: 1 keeps its right end on
        /// the box's, 0.5 centers it), the lotus inside its left end, the balance in <c>ink.brown</c> left-aligned right
        /// after the lotus, so a short amount never floats in the middle, and the round green "+" raised on its plate over its
        /// right end (FR-013). The pill takes the tap when <paramref name="onPlus"/> is set (Unity's <c>UiKit.PetalsPill</c>). No
        /// decoration anywhere (the owner, 2026-10-06: "remove all the decoration from this chip everywhere"; Home's pill had
        /// the main buttons' leaves and flower since 2026-10-04). Returns the parts as drawn.
        /// </summary>
        public static PetalsPillParts PetalsPill(IPainter p, Box box, long petals, Action? onPlus, float align = 1f)
        {
            p.Mark("ui.pill.petals");
            TypeStyle s = NavigationSkin.Balance;
            float scale = box.Height * PetalsPillParts.AmountShare / p.U(s.Size);
            string amount = NumberText.Group(petals);
            float measured = Math.Max(p.MeasureText(PetalsPillParts.WidthText(amount), s, scale), p.MeasureText(amount, s, scale));
            PetalsPillParts parts = PetalsPillParts.Fit(box, measured, onPlus != null, align);
            Box pill = parts.Pill;
            if(p.HasSprite(GameNavigationDesign.Wallet))SlicedSprite(p,GameNavigationDesign.Wallet,pill,.17f,.42f,.42f);
            else RaisedButton(p, pill, GardenLook.Cream, 0.5f, 0f);
            Petal(p, parts.Lotus);
            p.Mark("font.shop");
            p.TextLeft(amount, parts.Amount.Left, parts.Amount.CenterY, s, NavigationSkin.TitleLetters.FillTop, parts.Amount.Width + 1f, scale, NavigationSkin.TitleLetters);
            if (onPlus != null)
            {
                Box plus = parts.Plus;
                float depth = Press(p, Touch(p, pill), true);
                Squash(p, plus, depth);
                if(p.HasSprite(GameNavigationDesign.Plus))p.Sprite(GameNavigationDesign.Plus,plus);
                else if (p.HasSprite("navigation/plus-v2")) p.Sprite("navigation/plus-v2", plus);
                else
                {
                    SlicedSprite(p, "shop/price-button", plus, 350f/1985, 190f/505, .4f);
                    float g = plus.Width * 0.82f;
                    Glyph(p, "ui.plus", Box.FromCenter(plus.CenterX, plus.CenterY, g, g), GardenLook.Green);
                }
                p.PopTransform();
                p.Hit(Touch(p, pill), onPlus);
            }

            return parts;
        }

        /// <summary>The dimmed backdrop behind popups; a tap on it does nothing (the card decides).</summary>
        public static void Scrim(IPainter p, float alpha = 1f)
        {
            p.FillRect(new Box(0f, 0f, p.Width, p.Height), C.SurfaceScrim.WithAlpha(C.SurfaceScrim.A / 255f * alpha));
            p.Hit(new Box(0f, 0f, p.Width, p.Height), () => { });
        }

        /// <summary>
        /// A parchment surface (spec 005 §3.5; cards, the sheet, the tray panel, the slot band, toasts): a soft shadow
        /// <paramref name="depthUnits"/> below, the <c>parchment.top</c> to <c>parchment.bottom</c> gradient with a warm,
        /// darker aged band over its outer 6% (fading inward), a thin <c>parchment.edge</c> line inside it, and a
        /// thinner <c>parchment.line</c> outline (0.8 × <paramref name="frameUnits"/>). No wooden frame.
        /// </summary>
        public static void Paper(IPainter p, Box box, float radius, float frameUnits, float depthUnits)
        {
            p.Mark("mat.parchment");
            float depth = p.U(depthUnits);
            float line = p.U(frameUnits) * 0.8f;
            float r = Math.Min(radius, box.Height / 2f);
            p.FillRound(box.Offset(0f, depth * 1.6f).Inset(-p.U(3f), 0f), r, C.GardenShadow.WithAlpha(0.18f));
            p.FillRound(box.Offset(0f, depth * 0.7f), r, C.GardenShadow.WithAlpha(0.14f));
            p.FillRoundGradient(box, r, C.ParchmentTop, C.ParchmentBottom);

            // The aged edge over the outer 6% of the shorter side: twelve overlapping thin steps fading inward (about 0.4 at
            // the outline), fine enough that no ring shows.
            float step = Math.Max(1f, Math.Min(box.Width, box.Height) * 0.005f);
            for (int k = 0; k < 12; k++)
            {
                float inset = line + (step * k);
                p.StrokeRound(box.Inset(inset), Math.Max(0f, r - inset), step * 1.6f, C.ParchmentEdge.WithAlpha(0.26f * (1f - (k / 12f))));
            }

            float inner = line + Math.Max(p.U(3f), Math.Min(box.Width, box.Height) * 0.012f);
            p.StrokeRound(box.Inset(inner), Math.Max(0f, r - inner), Math.Max(1f, line * 0.4f), C.ParchmentEdge);
            p.StrokeRound(box.Inset(line / 2f), r - (line / 2f), line, C.ParchmentLine);
        }

        /// <summary>
        /// A popup card (FR-007; spec 005 FR-045, the owner's mockup of 2026-10-08, contracts/look.md §6.19): the scrim, the
        /// card's wooden frame round its cream panel (<see cref="CardFrame"/>; no sprigs over its corners since FR-049), the
        /// title on a wooden sign over the frame's top edge (with <paramref name="sign"/>'s
        /// decoration, the ivy by default) with a pink lotus behind it (<see cref="CardLook"/>), and the close button over
        /// the top-right corner when <paramref name="onClose"/> is set. <paramref name="contentHeight"/> is in reference units.
        /// </summary>
        public static CardRegions Card(IPainter p, float contentHeight, string title, Action? onClose, float pop = 1f, TypeStyle? titleStyle = null, SignDecor? sign = null, float widthShare = 0.84f)
        {
            p.Mark("ui.card");
            Scrim(p);
            CardRegions r = ScreenLayout.Card(p.Width, p.Height, p.Insets, contentHeight, widthShare);
            p.PushTransform(0f, 0f, pop, r.Card.CenterX, r.Card.CenterY);
            PopupFrame(p, r.Card);
            p.Hit(r.Card, () => { });
            if (title.Length > 0)
            {
                TypeStyle style = PopupDesign.Title;
                Box board = CardLook.Sign(r.Card, r.Title, p.MeasureText(title, style), p.U(1f));
                WoodSign(p, board, title, style, sign ?? SignDecor.Ivy);
            }

            if (onClose != null)
            {
                // Over the top-right corner, as in the reference.
                float shift = r.Close.Width * 0.3f;
                RoundButton(p, r.Close.CenterX + shift, r.Close.CenterY - shift, r.Close.Width, "ui.close", onClose);
            }

            return r;
        }

        /// <summary>
        /// A popup card's surface (spec 005 FR-045): a soft shadow under it and <see cref="UiRaster.CardFrame"/> filling
        /// <paramref name="box"/>: the wooden frame in the buttons' laminate round the cream panel
        /// (<see cref="CardLook.Panel"/>).
        /// </summary>
        public static void CardFrame(IPainter p, Box box)
        {
            p.Mark("ui.card.frame");
            if(p.HasSprite(PopupDesign.Frame)) { SlicedSprite(p,PopupDesign.Frame,box,PopupDesign.BorderX,PopupDesign.BorderY,Math.Min(.13f,p.U(95f)/box.Height));return; }
            float radius = CardLook.Radius(box, p.U(1f));
            p.FillRound(box.Offset(0f, p.U(16f)).Inset(-p.U(3f), 0f), radius, C.GardenShadow.WithAlpha(0.18f));
            p.FillRound(box.Offset(0f, p.U(7f)), radius, C.GardenShadow.WithAlpha(0.14f));
            float share = radius / Math.Max(1f, box.Width);
            p.Picture("ui.card.frame/" + Share(share), box, (w, h) => UiRaster.CardFrame(w, h, share * w));
        }

        /// <summary>
        /// Every popup's surface since the owner's word of 2026-12-13: a soft shadow, the cream panel and over it the owner's
        /// orange frame made for the offers (<see cref="OfferLook.FramePicture"/>, its flowers at the bottom corners), stretched
        /// by its middle (<see cref="PopupDesign.OrangeFrame"/>); without that picture the wooden <see cref="CardFrame"/>.
        /// Pages, toasts and the guides' bubbles keep <see cref="CardFrame"/>.
        /// </summary>
        public static void PopupFrame(IPainter p, Box box)
        {
            if (PopupBack(p, box))
            {
                PopupRim(p, box);
            }
        }

        /// <summary>
        /// The orange popup's back: its soft shadow and the cream panel (<see cref="PopupDesign.OrangePanel"/>, <c>cream.top</c>
        /// to <c>cream.face</c> down it), for a card that draws something between the panel and the frame (the offer's scene,
        /// so the frame's inner gold line runs round it too). False when the owner's frame is missing: then the wooden
        /// <see cref="CardFrame"/> is drawn whole instead and there is no rim to draw.
        /// </summary>
        public static bool PopupBack(IPainter p, Box box)
        {
            if (!p.HasSprite(PainterBase.DecorPrefix + OfferLook.FramePicture))
            {
                CardFrame(p, box);
                return false;
            }

            PopupFrameParts parts = PopupDesign.OrangeFrame(box);
            p.FillRound(box.Offset(0f, p.U(16f)).Inset(p.U(12f), p.U(4f)), parts.InnerRadius * 1.6f, C.GardenShadow.WithAlpha(0.35f));
            p.FillRoundGradient(PopupDesign.OrangePanel(box, parts), PopupDesign.OrangePanelRadius(parts), C.CreamTop, C.CreamFace);
            return true;
        }

        /// <summary>The owner's orange frame over <see cref="PopupBack"/>, stretched by its middle, its corners (and the flowers at the bottom ones) whole.</summary>
        public static void PopupRim(IPainter p, Box box)
        {
            p.Mark("ui.popup.frame");
            PopupFrameParts parts = PopupDesign.OrangeFrame(box);
            SlicedSprite(p, PainterBase.DecorPrefix + OfferLook.FramePicture, box, OfferLook.FrameSliceX, OfferLook.FrameSliceY, parts.CornerY / Math.Max(1f, box.Height));
        }

        /// <summary>The pink lotus behind a card's title sign (spec 005 FR-045; the owner's lotus picture, or its drawn stand-in).</summary>
        private static void CardLotus(IPainter p, Box box)
        {
            p.Mark("ui.card.lotus");
            if (!OwnerPicture(p, LotusPicture, box))
            {
                IconParts(p, box, GardenLook.Lotus);
            }
        }

        /// <summary>Ends a <see cref="Card"/> (its pop transform).</summary>
        public static void EndCard(IPainter p) => p.PopTransform();

        /// <summary>
        /// The jam bottom sheet (frame 10, spec 005 §4.3): a light scrim that keeps the board visible, the parchment sheet
        /// rising by <paramref name="rise"/> (0–1) and settling with one small bounce, its grip, the title in
        /// <c>ink.title</c> and the subtitle in <c>ink.brown_soft</c>. <paramref name="contentHeight"/> is in reference units.
        /// </summary>
        public static SheetRegions Sheet(IPainter p, float contentHeight, string title, string subtitle, float rise = 1f)
        {
            p.Mark("ui.sheet");
            // A light scrim that keeps the board visible; the top bar (Pause) stays usable above the sheet.
            p.FillRect(new Box(0f, 0f, p.Width, p.Height), C.SurfaceScrim.WithAlpha(0.3f * Math.Min(1f, rise)));
            SheetRegions r = ScreenLayout.Sheet(p.Width, p.Height, p.Insets, contentHeight);
            float drop = (1f - rise) * r.Sheet.Height;
            p.PushTransform(0f, drop, 1f, 0f, 0f);
            float radius = p.U(64f);
            Paper(p, r.Sheet, radius, DesignTokens.Garden.FrameWidth, DesignTokens.Garden.FrameDepthCard);
            p.Hit(r.Sheet, () => { });
            p.FillRound(r.Grip, r.Grip.Height / 2f, C.ParchmentEdge.Darken(0.12f));
            p.Text(title, r.Title.CenterX, r.Title.CenterY, T.Title, C.InkTitle, r.Title.Width, look: TextLook.Plain(C.InkTitle));
            p.Text(subtitle, r.Subtitle.CenterX, r.Subtitle.CenterY, T.Body, C.InkBrownSoft, r.Subtitle.Width);
            return r;
        }

        public static void EndSheet(IPainter p) => p.PopTransform();

        /// <summary>
        /// A list row (Settings, Store, Leaderboard; spec 005 §3.5): since the owner's mockup of 2026-10-08 (FR-045) a cream
        /// slab raised like the buttons' faces without their plate (<see cref="RaisedRow(IPainter, Box, float, ColorSet?)"/>);
        /// the player's own row is the same slab in <see cref="GardenLook.RowYou"/>'s green tint (FR-047).
        /// </summary>
        public static void Row(IPainter p, Box box, bool highlighted)
        {
            p.Mark("ui.row");
            float radius = box.Height * DesignTokens.Radius.Row;
            RaisedRow(p, box, radius, highlighted ? GardenLook.RowYou : null);
            if (highlighted)
            {
                // The references' green rim round the player's own row.
                float line = box.Height * YouRimShare;
                p.StrokeRound(box.Inset(line / 2f), Math.Max(0f, Math.Min(radius, box.Height / 2f) - (line / 2f)), line, GardenLook.Green.Face);
            }
        }

        /// <summary>The green rim round the player's own row, as a share of its height (spec 005 FR-047).</summary>
        public const float YouRimShare = 0.045f;

        /// <summary>A raised row's front side under its top, as a share of its height (<see cref="UiRaster.RaisedRow(int, int, float)"/>).</summary>
        public const float RaisedRowSide = 0.06f;

        /// <summary>
        /// A slab raised like a button's face without its plate (spec 005 FR-045, FR-047: the rows, the pills, the cards'
        /// bodies, the stats): a soft shadow and <see cref="UiRaster.RaisedRow(int, int, float, ColorSet)"/> in
        /// <paramref name="set"/> (the light, even <see cref="GardenLook.RowCream"/> by default) filling
        /// <paramref name="box"/>, its front side <see cref="RaisedRowSide"/> of its height, its corners <paramref name="radius"/>.
        /// </summary>
        public static void RaisedRow(IPainter p, Box box, float radius, ColorSet? set = null)
        {
            p.Mark("ui.row.raised");
            ColorSet colors = set ?? GardenLook.RowCream;
            float r = Math.Min(radius, box.Height / 2f);
            SoftShadow(p, box, r, 0.16f, 0.05f);
            float share = r / Math.Max(1f, box.Height);
            p.Picture("ui.row.raised/" + colors.Name + "/" + Share(share), box, (w, h) => UiRaster.RaisedRow(w, h, share * h, colors));
        }

        /// <summary>
        /// A tile in a thin wooden rim (spec 005 FR-047, the owner's references of 2026-10-08: the profile's stats and
        /// achievements, the outfit cards, the Collection's frames): a soft shadow, the buttons' plate with its border
        /// <see cref="GardenLook.TileRimShare"/> of the shorter side (<see cref="UiRaster.ButtonPlate(int, int, float, float)"/>)
        /// and the face raised on it in <paramref name="set"/> (the rows' light cream by default), its corners
        /// <paramref name="radiusShare"/> of the shorter side, sunk by <paramref name="depth"/>. Returns the face's top.
        /// </summary>
        public static Box FramedTile(IPainter p, Box box, float radiusShare, float depth = 0f, ColorSet? set = null, bool shadow=true)
        {
            p.Mark("ui.tile.framed");
            ColorSet colors = set ?? GardenLook.RowCream;
            float side = Math.Min(box.Width, box.Height);
            if(shadow) SoftShadow(p, box, side * radiusShare, 0.2f, 0.05f);
            p.Picture("ui.tile.plate/" + Share(radiusShare), box, (w, h) => UiRaster.ButtonPlate(w, h, radiusShare, GardenLook.TileRimShare));
            Box face = UiRaster.RaisedFaceBox(box, GardenLook.TileRimShare).Offset(0f, UiRaster.RaisedFaceSink(side, depth));
            p.Picture("ui.button.face/" + colors.Name + "/" + Share(radiusShare), face, (w, h) => UiRaster.ButtonFace(w, h, colors, radiusShare, false));
            return new Box(face.Left, face.Top, face.Right, face.Bottom - (side * UiRaster.FaceSide));
        }

        /// <summary>
        /// The owner's flowers (pictures.md D6) over a corner (spec 005 FR-047, <see cref="CardLook.CornerBox"/>): mirrored on
        /// the right corners, turned upside down on the bottom ones; the drawn cluster while the picture is missing. Never a
        /// touch target, off with the decoration switch.
        /// </summary>
        public static void CornerFlowers(IPainter p, Box box, Corner corner)
        {
            if (!DesignTokens.Garden.Decorations)
            {
                return;
            }

            p.Mark("ui.deco.garden");
            bool mirror = CardLook.Mirrored(corner);
            bool turn = CardLook.Turned(corner);
            if (OwnerPicture(p, PainterBase.DecorPrefix + OwnerPictures.Flowers, box, mirror, turn))
            {
                return;
            }

            p.PushSquash(1f, turn ? -1f : 1f, box.CenterX, box.CenterY);
            FlowerCluster(p, box, flipped: mirror);
            p.PopTransform();
        }

        /// <summary>The flowers over a page's frame corners (spec 005 FR-047, <see cref="CardLook.PageFlowers"/>), the bottom ones at <paramref name="bottom"/>.</summary>
        public static void PageFlowers(IPainter p, Box panel, float bottom)
        {
            foreach ((Corner corner, Box box) in CardLook.PageFlowers(panel, bottom, p.U(1f)))
            {
                CornerFlowers(p, box, corner);
            }
        }

        /// <summary>
        /// A sunk well (spec 005 §3.5: the jam's slot row, unselected tabs, toggle tracks): <c>parchment.well</c> (or
        /// <paramref name="fill"/>) with a shadow along its top and a <c>parchment.edge</c> outline.
        /// </summary>
        public static void Well(IPainter p, Box box, float radius, Rgba? fill = null)
        {
            float line = p.U(DesignTokens.Garden.OutlineWidth);
            float r = Math.Min(radius, box.Height / 2f);
            p.FillRound(box, r, fill ?? C.ParchmentWell);
            p.PushClip(box);
            p.FillRoundGradient(new Box(box.Left, box.Top, box.Right, box.Top + Math.Min(box.Height * 0.45f, p.U(40f))), r, C.GardenShadow.WithAlpha(0.16f), C.GardenShadow.WithAlpha(0f));
            p.PopClip();
            p.StrokeRound(box.Inset(line / 2f), r - (line / 2f), line, C.ParchmentEdge.Darken(0.08f));
        }

        /// <summary>
        /// Cream segmented navigation with a generated green selected face and live icons and labels.
        /// </summary>
        public static void Tabs(IPainter p, Box box, IReadOnlyList<string> labels, int selected, Action<int> onSelect, IReadOnlyList<string>? keys = null)
        {
            NavigationBar(p,box,labels.Count);
            for(int i=0;i<labels.Count;i++) { int index=i; NavigationTab(p,NavigationSkin.Segment(box,i,labels.Count),labels[i],NavigationSkin.Icon(keys != null ? keys[i] : labels[i]),i,i==selected,()=>onSelect(index)); }
        }

        /// <summary>
        /// A switch (Settings; spec 005 §3.3, §3.5; since FR-048 the owner's mockup's volumetric toggles): the track pressed
        /// into the row (<see cref="UiRaster.ToggleTrack"/>: on, green with a faint check in its left end, so the state never
        /// rests on the hue alone; off, deeper wood with a faint leaf in its right end) and a round cream button
        /// (<see cref="UiRaster.ToggleKnob"/>, <see cref="UiRaster.KnobShare"/> of the track's height, a soft shadow under
        /// it) in the track's right end when on, its left end when off, sinking a little when pressed.
        /// </summary>
        public static void Toggle(IPainter p, Box box, bool on, Action action)
        {
            p.Mark("ui.toggle");
            float r = box.Height / 2f;
            p.Picture("ui.toggle/" + (on ? "on" : "off"), box, (w, h) => UiRaster.ToggleTrack(w, h, on));
            float knob = box.Height * UiRaster.KnobShare;
            float sink = box.Height * 0.03f * Math.Max(0f, Press(p, box, true));
            Box knobBox = Box.FromCenter(on ? box.Right - r : box.Left + r, box.CenterY + sink, knob, knob);
            SoftShadow(p, knobBox, knob / 2f, 0.3f, 0.07f);
            p.Picture("ui.toggle/knob", knobBox, (w, h) => UiRaster.ToggleKnob(Math.Min(w, h)));
            p.Hit(Touch(p, box), action);
        }

        /// <summary>A short message over the board (a refused tap, a hint): a cream pill raised like the rows (spec 005 FR-047) with brown text.</summary>
        public static void Toast(IPainter p, Box area, string message)
        {
            float h = p.U(96f);
            float w = Math.Min(area.Width, p.MeasureText(message, T.Body) + p.U(80f));
            Box box = Box.FromCenter(area.CenterX, area.Bottom - (h / 2f) - p.U(16f), w, h);
            CardFrame(p,box);
            p.Text(message, box.CenterX, box.CenterY - (h * RaisedRowSide * 0.5f), T.Body, C.InkBrown, box.Width - p.U(40f));
        }

        /// <summary>A box grown to the minimum touch size around its center (FR-027).</summary>
        public static Box Touch(IPainter p, Box box)
        {
            float min = p.U(DesignTokens.Size.TouchMin);
            return Box.FromCenter(box.CenterX, box.CenterY, Math.Max(box.Width, min), Math.Max(box.Height, min));
        }

        /// <summary>Ease-out for rising sheets and popping cards.</summary>
        public static float Ease(float t)
        {
            t = Math.Max(0f, Math.Min(1f, t));
            return 1f - ((1f - t) * (1f - t) * (1f - t));
        }

        /// <summary>
        /// How far a sheet has risen <paramref name="seconds"/> after opening (motion.sheet, spec 003 FR-018): it slides
        /// up past its place by a little and settles back, one small bounce.
        /// </summary>
        public static float SheetRise(float seconds)
        {
            float t = Math.Max(0f, seconds / DesignTokens.Motion.Sheet.Seconds);
            if (t >= 1.35f)
            {
                return 1f;
            }

            if (t < 1f)
            {
                return Ease(t) * 1.03f;
            }

            return 1.03f - (0.03f * Ease((t - 1f) / 0.35f));
        }

        /// <summary>The pop scale of a card opened <paramref name="seconds"/> ago (motion.pop).</summary>
        public static float Pop(float seconds)
        {
            float k = Math.Max(0f, Math.Min(1f, seconds / DesignTokens.Motion.Pop.Seconds));
            float start = DesignTokens.Motion.Pop.Scale;
            return k < 0.7f ? start + ((1.04f - start) * (k / 0.7f)) : 1.04f - (0.04f * ((k - 0.7f) / 0.3f));
        }
    }
}
