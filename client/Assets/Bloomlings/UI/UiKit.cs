using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Client.Art;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI
{
    /// <summary>
    /// The design board's components in uGUI (spec 002 FR-005, FR-007; tasks T015), in the reference look of spec 005
    /// (<c>specs/005-reference-look/contracts/look.md</c> §3): the Unity twin of the playtest's <c>Kit</c>, with the same
    /// names and the same recipes.
    /// <list type="bullet">
    /// <item><description>glossy primary buttons in a wooden rim, cream secondary and icon buttons, the speed pill;</description></item>
    /// <item><description>wooden signs, the Petals pill, count badges and cost pills;</description></item>
    /// <item><description>parchment cards, the bottom sheet, rows, wells, tabs and toggles;</description></item>
    /// <item><description>text in the board's type styles;</description></item>
    /// <item><description>candy tiles, pods, slots, booster tiles, jam choices and the stone furniture (<c>UiKitGarden.cs</c>).</description></item>
    /// </list>
    /// Sizes come from <see cref="DesignTokens"/> in reference units (<see cref="Units"/>) or from shares of the element's
    /// own box, laid out by <see cref="BoxLayout"/> as the playtest computes its boxes. Positions come from
    /// <see cref="ScreenLayout"/> boxes in screen pixels, turned into normalized anchors, so the Unity client and the
    /// playtest share one layout rule. The canvas matches the screen width at 1080 units (<see cref="UiFactory.CreateCanvas"/>).
    /// Decorations never take taps (raycast off).
    /// </summary>
    public static partial class UiKit
    {
        /// <summary>The corner radius, in sprite pixels, of <see cref="ProceduralSprites.RoundedSquare"/>.</summary>
        private const float RoundedCornerPixels = 10.4f;

        private static readonly Dictionary<string, Material> EmbossMaterials = new Dictionary<string, Material>(StringComparer.Ordinal);

        /// <summary>The screen size and its safe insets, in pixels (Unity's safe area is bottom-left based).</summary>
        public static (float Width, float Height, Insets Insets) ScreenFrame()
        {
            float w = Mathf.Max(1, Screen.width);
            float h = Mathf.Max(1, Screen.height);
            Rect safe = Screen.safeArea;
            return (w, h, new Insets(h - safe.yMax, safe.yMin, safe.xMin, w - safe.xMax));
        }

        /// <summary>The whole screen as a <see cref="Box"/>.</summary>
        public static Box ScreenBox()
        {
            (float w, float h, Insets _) = ScreenFrame();
            return new Box(0f, 0f, w, h);
        }

        /// <summary>Canvas units for a size in reference units (tablets are capped by <see cref="DesignTokens.ScaleFor"/>).</summary>
        public static float Units(float reference)
        {
            (float w, float h, Insets _) = ScreenFrame();
            return reference * DesignTokens.ScaleFor(w, h) * DesignTokens.ReferenceWidth / w;
        }

        /// <summary>Screen pixels per canvas unit (the canvas is <see cref="DesignTokens.ReferenceWidth"/> units wide).</summary>
        public static float PixelsPerUnit => ScreenFrame().Width / DesignTokens.ReferenceWidth;

        /// <summary>Anchors a rect to a screen box, relative to its parent's screen box.</summary>
        public static RectTransform PlaceBox(RectTransform rect, Box box, Box parent)
        {
            float pw = Mathf.Max(1f, parent.Width);
            float ph = Mathf.Max(1f, parent.Height);
            return UiFactory.Place(
                rect,
                (box.Left - parent.Left) / pw,
                1f - ((box.Bottom - parent.Top) / ph),
                (box.Right - parent.Left) / pw,
                1f - ((box.Top - parent.Top) / ph));
        }

        /// <summary>Anchors a rect to a screen box; its parent covers the whole screen.</summary>
        public static RectTransform PlaceScreen(RectTransform rect, Box box) => PlaceBox(rect, box, ScreenBox());

        /// <summary>A screen box (pixels) in a parent's top-down local canvas units, for <see cref="BoxLayout"/>.</summary>
        public static Box ToLocal(Box screenBox, Box parentScreenBox)
        {
            float k = 1f / Mathf.Max(0.0001f, PixelsPerUnit);
            return new Box((screenBox.Left - parentScreenBox.Left) * k, (screenBox.Top - parentScreenBox.Top) * k, (screenBox.Right - parentScreenBox.Left) * k, (screenBox.Bottom - parentScreenBox.Top) * k);
        }

        // ---- Text ----

        /// <summary>
        /// Text in a board type style: Nunito by weight, sentence case unless the style says uppercase, shrinking to fit
        /// (FR-026, edge cases). With a <paramref name="look"/> the label gets its volume (spec 003 FR-009) or, for a plain
        /// look, its light emboss (spec 005).
        /// </summary>
        public static TextMeshProUGUI Label(string name, Transform parent, string text, TypeStyle style, Color color, TextAlignmentOptions alignment = TextAlignmentOptions.Center, TextLook? look = null)
        {
            TextMeshProUGUI label = UiFactory.CreateText(name, parent, text, Units(style.Size), color, alignment);
            Style(label, style, look);
            UiFactory.Stretch(label.rectTransform);
            return label;
        }

        public static void Style(TextMeshProUGUI label, TypeStyle style, TextLook? look = null)
        {
            TMP_FontAsset? font = UiFonts.For(style);
            if (font != null)
            {
                label.font = font;
            }

            // The bundled weights carry the boldness; the system fallback still needs the bold style.
            FontStyles fontStyle = style.Bold && font == null ? FontStyles.Bold : FontStyles.Normal;
            if (style.Upper)
            {
                fontStyle |= FontStyles.UpperCase;
            }

            label.fontStyle = fontStyle;
            label.fontSize = Units(style.Size);
            label.enableAutoSizing = true;
            label.fontSizeMax = Units(style.Size);
            label.fontSizeMin = Units(style.Min);
            if (look != null)
            {
                ApplyLook(label, style, look);
            }
            else if (style.Outline > 0f)
            {
                label.outlineWidth = 0.18f;
                label.outlineColor = UiTheme.TextOutline;
            }
        }

        /// <summary>
        /// Gives a label its look (spec 003 FR-009, spec 005): volumetric looks through <see cref="UiFonts.Apply"/>; plain
        /// looks one color with, when the look has one, the light emboss line 0.05 em under the letters (the playtest's
        /// <c>Emboss</c>), as a shared underlay material per font and color.
        /// </summary>
        public static void ApplyLook(TextMeshProUGUI label, TypeStyle style, TextLook look)
        {
            if (look.Volumetric)
            {
                UiFonts.Apply(label, style, look);
                return;
            }

            label.enableVertexGradient = false;
            label.color = UiTheme.Of(look.FillTop);
            TMP_FontAsset? font = UiFonts.For(style);
            if (font != null)
            {
                label.fontSharedMaterial = look.Emboss.HasValue ? EmbossMaterial(font, look.Emboss.Value) : font.material;
            }
        }

        /// <summary>The shared material of a plain label's emboss: a hard underlay 0.05 em below in the emboss color.</summary>
        private static Material EmbossMaterial(TMP_FontAsset font, Rgba emboss)
        {
            string key = font.name + "|emboss|" + emboss.Hex;
            if (EmbossMaterials.TryGetValue(key, out Material? material))
            {
                return material;
            }

            // One em is 10 units of the underlay offset (UiFonts.Material, contracts/fonts.md "Materials").
            material = new Material(font.material) { name = "Emboss " + key };
            material.EnableKeyword("UNDERLAY_ON");
            material.SetColor("_UnderlayColor", UiTheme.Of(emboss));
            material.SetFloat("_UnderlayOffsetX", 0f);
            material.SetFloat("_UnderlayOffsetY", -0.5f);
            material.SetFloat("_UnderlayDilate", 0f);
            material.SetFloat("_UnderlaySoftness", 0f);
            EmbossMaterials[key] = material;
            return material;
        }

        /// <summary>A label for the kit's measured layouts (<see cref="KitText.Place"/>): the style, the look, no stretch.</summary>
        internal static TextMeshProUGUI KitLabel(string name, Transform parent, string text, TypeStyle style, TextLook look)
        {
            TextMeshProUGUI label = UiFactory.CreateText(name, parent, text, Units(style.Size), UiTheme.Of(look.FillTop));
            Style(label, style, look);
            return label;
        }

        /// <summary>A grouped number ("1 240", research R9).</summary>
        public static string Number(long value) => NumberText.Group(value);

        // ---- Surfaces (spec 002, spec 003) ----

        /// <summary>A rounded rectangle whose corner radius is <paramref name="radiusUnits"/> reference units.</summary>
        public static Image Rounded(string name, Transform parent, Color color, float radiusUnits, bool raycast = false)
        {
            Image image = UiFactory.CreateImage(name, parent, ProceduralSprites.RoundedSquare, color, raycast);
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = RoundedCornerPixels / Mathf.Max(1f, Units(radiusUnits));
            return image;
        }

        /// <summary>A pill (fully rounded ends) that keeps its shape at any height.</summary>
        public static Image Pill(string name, Transform parent, Color color, bool raycast = false)
        {
            Image image = UiFactory.CreateImage(name, parent, ProceduralSprites.PillSprite, color, raycast);
            image.type = Image.Type.Sliced;
            image.gameObject.AddComponent<PillShape>();
            return image;
        }

        /// <summary>Stretches a rect over its parent less the given insets, in canvas units.</summary>
        private static RectTransform Inset(RectTransform rect, float left, float bottom, float right, float top)
        {
            UiFactory.Stretch(rect);
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, -top);
            return rect;
        }

        /// <summary>A vertical gradient on a graphic (the plate, the button faces, the paper).</summary>
        public static void Gradient(Graphic graphic, Color top, Color bottom)
        {
            graphic.color = Color.white;
            VerticalGradient gradient = graphic.GetComponent<VerticalGradient>();
            if (gradient == null)
            {
                gradient = graphic.gameObject.AddComponent<VerticalGradient>();
            }

            gradient.Top = top;
            gradient.Bottom = bottom;
            graphic.SetVerticesDirty();
        }

        /// <summary>
        /// A raised surface (spec 002 elev.raised, kept for older callers): the edge color fills the rect and the face sits
        /// on top of it, lifted by the edge height. Children go into the returned face.
        /// </summary>
        public static Image Raised(string name, Transform parent, Color face, Color edge, bool pill, float radiusUnits = 36f, bool raycast = false)
        {
            Image edgeImage = pill ? Pill(name, parent, edge, raycast) : Rounded(name, parent, edge, radiusUnits, raycast);
            Image faceImage = pill ? Pill("Face", edgeImage.transform, face) : Rounded("Face", edgeImage.transform, face, radiusUnits);
            RectTransform rect = UiFactory.Stretch(faceImage.rectTransform);
            rect.offsetMin = new Vector2(0f, Units(DesignTokens.Elevation.RaisedEdge));
            return faceImage;
        }

        /// <summary>A card shadow (elev.card) under a graphic.</summary>
        public static void CardShadow(Graphic graphic)
        {
            var shadow = graphic.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, DesignTokens.Elevation.CardShadowAlpha);
            shadow.effectDistance = new Vector2(0f, -Units(DesignTokens.Elevation.CardShadowOffset));
        }

        // ---- Shapes of the reference look (the playtest's FillRound, FillRoundGradient, StrokeRound) ----

        /// <summary>
        /// A rounded rectangle in <paramref name="color"/> at any size: the corner radius in canvas units comes from the
        /// image's own box (null: a pill), never more than half its shorter side (<see cref="RoundShape"/>).
        /// </summary>
        public static Image RoundRect(string name, Transform parent, Color color, Func<Box, float>? radius = null, bool raycast = false)
        {
            Image image = UiFactory.CreateImage(name, parent, ProceduralSprites.Round(), color, raycast);
            RoundShape.On(image, radius);
            return image;
        }

        /// <summary>An ellipse filling the image's rect (the round sprite drawn unsliced; ground shadows, discs in non-square boxes).</summary>
        public static Image Ellipse(string name, Transform parent, Color color, bool raycast = false)
        {
            Image image = UiFactory.CreateImage(name, parent, ProceduralSprites.Round(), color, raycast);
            image.type = Image.Type.Simple;
            return image;
        }

        /// <summary>A rounded rectangle with a vertical gradient from <paramref name="top"/> to <paramref name="bottom"/>.</summary>
        public static Image RoundGradient(string name, Transform parent, Rgba top, Rgba bottom, Func<Box, float>? radius = null, bool raycast = false)
        {
            Image image = RoundRect(name, parent, Color.white, radius, raycast);
            Gradient(image, UiTheme.Of(top), UiTheme.Of(bottom));
            return image;
        }

        /// <summary>An outline <paramref name="width"/> canvas units wide along the inside of a rounded rectangle's edge.</summary>
        public static Image RoundRing(string name, Transform parent, Color color, Func<Box, float>? radius, Func<Box, float> width)
        {
            Image image = UiFactory.CreateImage(name, parent, ProceduralSprites.Round(RoundFill.Ring, 0.1f), color);
            RoundShape.On(image, radius, RoundFill.Ring, width);
            return image;
        }

        /// <summary>A band along a rounded rectangle's edge fading inward over <paramref name="band"/> canvas units (aged edges).</summary>
        public static Image RoundFade(string name, Transform parent, Color color, Func<Box, float>? radius, Func<Box, float> band)
        {
            Image image = UiFactory.CreateImage(name, parent, ProceduralSprites.Round(RoundFill.Fade, 0.5f), color);
            RoundShape.On(image, radius, RoundFill.Fade, band);
            return image;
        }

        /// <summary>
        /// The reference look's soft drop shadow (the playtest's <c>Kit.SoftShadow</c>): four <c>garden.shadow</c> rounded
        /// rectangles under the element's <paramref name="body"/> box, each grown by 1.5% of its shorter side at a quarter of
        /// <paramref name="alpha"/>, moved down by <paramref name="offsetShare"/> of the shorter side. The images go into
        /// <paramref name="layout"/>'s element, so create them before the element's own layers.
        /// </summary>
        public static void SoftShadow(BoxLayout layout, Func<Box, Box> body, Func<Box, float> radius, float alpha, float offsetShare = 0.05f)
        {
            var radii = new float[4];
            for (int k = 0; k < 4; k++)
            {
                int layer = k;
                Image image = RoundRect("Shadow" + layer, layout.transform, UiTheme.Of(C.GardenShadow.WithAlpha(alpha / 4f)), _ => radii[layer]);
                layout.Add(image.rectTransform, box =>
                {
                    Box b = body(box);
                    float s = Mathf.Min(b.Width, b.Height);
                    float grow = s * 0.015f * layer;
                    radii[layer] = Mathf.Max(0f, radius(b)) + grow;
                    return b.Offset(0f, s * offsetShare).Inset(-grow);
                });
            }
        }

        /// <summary>An element root: a rect (with a clear raycast image when it takes taps) and its <see cref="BoxLayout"/>.</summary>
        internal static (RectTransform Root, BoxLayout Layout) Element(string name, Transform parent, bool raycast = false)
        {
            RectTransform root = raycast ? UiFactory.CreateImage(name, parent, null, Color.clear, raycast: true).rectTransform : UiFactory.CreateRect(name, parent);
            return (root, BoxLayout.On(root));
        }

        /// <summary>A shape sprite fitted into a box as an image (glyphs, marks), never a touch target.</summary>
        internal static Image ShapeImage(string name, Transform parent, string shapeId, Rgba color)
        {
            Image image = UiFactory.CreateImage(name, parent, ProceduralSprites.Shape(shapeId), UiTheme.Of(color));
            image.preserveAspect = true;
            return image;
        }

        // ---- The Garden recipe (spec 003 FR-006 to FR-008; spec 005 §3.3) ----

        /// <summary>
        /// A garden element (the playtest's <c>Kit.GardenButton</c>): the cream plate (a soft shadow, its
        /// <c>parchment.edge</c> thickness, a cream gradient and a <c>cream.line</c> outline) and the raised face on it (the
        /// set's line, lip, gradient top and highlight band, or with <paramref name="gloss"/> the reference's smooth gloss),
        /// with a <see cref="GardenButton"/> that presses, springs back, breathes and greys out. The recipe follows the
        /// element's real height (<paramref name="heightUnits"/> is kept for older callers); <paramref name="radiusUnits"/>
        /// null makes pills and discs. Children go into <see cref="GardenButton.Content"/>, above the lip.
        /// </summary>
        public static GardenButton Garden(string name, Transform parent, ColorSet set, float heightUnits, float? radiusUnits = null, bool raycast = true, bool plate = true, bool gloss = false)
        {
            GardenButton view = NewButton(name, parent, set, raycast);
            BoxLayout layout = BoxLayout.On(view.Body);
            float plateRadius = float.MaxValue;
            float plateLineWidth = Units(DesignTokens.Garden.Outline(heightUnits));
            Image? plateShadow = null;
            Image? plateDepth = null;
            Image? plateFace = null;
            Image? plateLine = null;
            if (plate)
            {
                // The playtest's Kit.Plate, in its order: shadow, thickness, the cream gradient, the outline stroke on top.
                plateShadow = RoundRect("PlateShadow", view.Body, UiTheme.Of(C.GardenShadow.WithAlpha(0.16f)), _ => plateRadius);
                plateDepth = RoundRect("PlateDepth", view.Body, UiTheme.Of(C.ParchmentEdge.Darken(0.12f)), _ => plateRadius);
                plateFace = RoundGradient("Plate", view.Body, C.CreamTop, C.ParchmentBottom, _ => plateRadius);
                plateLine = RoundRing("PlateLine", view.Body, UiTheme.Of(C.CreamLine), _ => plateRadius, _ => plateLineWidth);
            }

            RectTransform face = UiFactory.CreateRect("Face", view.Body);
            BuildFace(view, face, FaceKind.Raised, gloss);
            layout.Then(box =>
            {
                float u = Mathf.Max(0.0001f, Units(1f));
                Box faceBox = box;
                float faceRadius = radiusUnits.HasValue ? Units(radiusUnits.Value) : float.MaxValue;
                if (plate && plateShadow != null && plateDepth != null && plateLine != null && plateFace != null)
                {
                    float h = box.Height / u;
                    float depth = Units(DesignTokens.Garden.Depth(h));
                    plateLineWidth = Units(DesignTokens.Garden.Outline(h));
                    var plateBox = new Box(box.Left, box.Top, box.Right, box.Bottom - depth);
                    plateRadius = Mathf.Min(faceRadius, plateBox.Height / 2f);
                    BoxLayout.Place(plateShadow.rectTransform, plateBox.Offset(0f, depth * 2f).Inset(-Units(2f), 0f));
                    BoxLayout.Place(plateDepth.rectTransform, plateBox.Offset(0f, depth));
                    BoxLayout.Place(plateFace.rectTransform, plateBox);
                    BoxLayout.Place(plateLine.rectTransform, plateBox);
                    float inset = Units(DesignTokens.Garden.PlateInset(h));
                    faceBox = plateBox.Inset(inset);
                    faceRadius = Mathf.Max(0f, plateRadius - inset);
                    foreach (Image image in new[] { plateShadow, plateDepth, plateFace, plateLine })
                    {
                        image.GetComponent<RoundShape>().Apply();
                    }
                }

                BoxLayout.Place(face, faceBox);
                float fh = faceBox.Height / u;
                float lip = Units(DesignTokens.Garden.Lip(fh));
                view.SetGeometry(Units(DesignTokens.Garden.Outline(fh)), lip, Mathf.Max(0f, lip - Units(3f)), faceRadius);
            });
            return view;
        }

        /// <summary>A garden button's root and body (the press squashes the body about its bottom center).</summary>
        private static GardenButton NewButton(string name, Transform parent, ColorSet set, bool raycast)
        {
            Image root = UiFactory.CreateImage(name, parent, null, Color.clear, raycast);
            var view = root.gameObject.AddComponent<GardenButton>();
            RectTransform body = UiFactory.Stretch(UiFactory.CreateRect("Body", root.transform));
            body.pivot = new Vector2(0.5f, 0f);
            view.Attach(set, body);
            return view;
        }

        /// <summary>How a face is built: the playtest's <c>Kit.Face</c> (raised) or <c>Kit.IconFace</c> (cushion).</summary>
        private enum FaceKind
        {
            Raised,
            Icon,
        }

        /// <summary>
        /// The parts of a raised face inside <paramref name="face"/> (spec 005 §3.3): the set's line under everything, the
        /// lip, and the moving top box with the top gradient, its sheen (highlight band or gloss) or cushion, and the
        /// content. <see cref="GardenButton.SetGeometry"/> sizes them from the face's box.
        /// </summary>
        private static void BuildFace(GardenButton view, RectTransform face, FaceKind kind, bool gloss)
        {
            // The playtest's order: the lip (the whole face), the top with its sheen or cushion, then the outline stroke.
            Image lip = RoundRect("Lip", face, Color.white, _ => view.FaceRadius);
            UiFactory.Stretch(lip.rectTransform);
            RectTransform topBox = UiFactory.Stretch(UiFactory.CreateRect("TopBox", face));
            Image top = RoundRect("Top", topBox, Color.white, b => Mathf.Min(view.FaceRadius, b.Height / 2f));
            UiFactory.Stretch(top.rectTransform);
            Gradient(top, Color.white, Color.white);
            BoxLayout topLayout = BoxLayout.On(topBox);
            float TopRadius(Box b) => Mathf.Min(view.FaceRadius, b.Height / 2f);
            bool cream = !GardenLook.LabelOn(view.Set).Volumetric;
            CanvasGroup? sheen = null;
            if (kind == FaceKind.Icon)
            {
                if (cream)
                {
                    // One domed cushion: the face's peach, a little deeper toward the bottom, and a lighter middle in three
                    // feathered steps (no ring, no dish).
                    view.TopColors = (s, d) => (s.Face.Darken(d), s.Face.Darken(0.04f + d));
                    var radii = new float[3];
                    for (int k = 0; k < 3; k++)
                    {
                        int step = k;
                        Image dome = RoundRect("Dome" + step, topBox, Color.white, _ => radii[step]);
                        Gradient(dome, Color.white, Color.clear);
                        view.AddExtra(dome, (s, d) => (s.Top.Darken(d).WithAlpha(0.5f), s.Top.WithAlpha(0f)));
                        topLayout.Add(dome.rectTransform, b =>
                        {
                            float inset = view.IconSide * (0.08f + (0.04f * step));
                            radii[step] = Mathf.Max(0f, TopRadius(b) - inset);
                            return b.Inset(inset);
                        });
                    }
                }
                else
                {
                    float innerRadius = 0f;
                    Image inner = RoundRect("Inner", topBox, Color.white, _ => innerRadius);
                    Gradient(inner, Color.white, Color.white);
                    view.AddExtra(inner, (s, d) => (s.Top.Darken(d), s.Face.Darken(d)));
                    Image band = RoundRect("Band", topBox, Color.white, b => Mathf.Min(b.Height / 2f, innerRadius));
                    Gradient(band, new Color(1f, 1f, 1f, 0.4f), new Color(1f, 1f, 1f, 0f));
                    topLayout.Add(inner.rectTransform, b =>
                    {
                        innerRadius = Mathf.Max(0f, TopRadius(b) - view.Rim);
                        return b.Inset(view.Rim);
                    });
                    topLayout.Add(band.rectTransform, b =>
                    {
                        Box i = b.Inset(view.Rim);
                        return new Box(i.Left + (i.Width * 0.12f), i.Top + (i.Height * 0.06f), i.Right - (i.Width * 0.12f), i.Top + (i.Height * 0.42f));
                    });
                }
            }
            else
            {
                RectTransform sheenRect = UiFactory.Stretch(UiFactory.CreateRect("Sheen", topBox));
                sheen = sheenRect.gameObject.AddComponent<CanvasGroup>();
                sheen.blocksRaycasts = false;
                sheen.interactable = false;
                if (gloss)
                {
                    // The reference's smooth gloss: the lightened top color fading down from the top edge, feathered in three
                    // steps so no edge shows, and a thin light line along the straight part of the top edge.
                    var radii = new float[3];
                    for (int k = 0; k < 3; k++)
                    {
                        int step = k;
                        Image band = RoundRect("Gloss" + step, sheenRect, Color.white, _ => radii[step]);
                        Gradient(band, Color.white, Color.clear);
                        view.AddExtra(band, (s, d) => (s.Top.Lighten(0.35f).WithAlpha(0.35f / 3f), s.Top.Lighten(0.35f).WithAlpha(0f)));
                        topLayout.Add(band.rectTransform, b =>
                        {
                            var glossBox = new Box(b.Left + (b.Width * 0.03f), b.Top + (b.Height * 0.04f), b.Right - (b.Width * 0.03f), b.Top + (b.Height * 0.46f));
                            Box stepBox = glossBox.Inset(b.Width * 0.02f * step, b.Height * 0.02f * step);
                            radii[step] = Mathf.Min(stepBox.Height / 2f, TopRadius(b));
                            return stepBox;
                        });
                    }

                    Image shine = RoundRect("Shine", sheenRect, new Color(1f, 1f, 1f, 0.55f));
                    topLayout.Add(shine.rectTransform, b =>
                    {
                        float r = TopRadius(b);
                        float width = Mathf.Max(Units(1f), view.LineWidth * 0.8f);
                        float y = view.LineWidth * 1.6f;
                        return new Box(b.Left + (r * 0.6f), y - (width / 2f), b.Right - (r * 0.6f), y + (width / 2f));
                    });
                }
                else
                {
                    Image band = RoundRect("Highlight", sheenRect, Color.white, b => b.Height / 2f);
                    Gradient(band, new Color(1f, 1f, 1f, DesignTokens.Garden.HighlightAlpha), new Color(1f, 1f, 1f, 0f));
                    topLayout.Add(band.rectTransform, b => new Box(b.Left + (b.Width * 0.07f), b.Top + (b.Height * 0.07f), b.Right - (b.Width * 0.07f), b.Top + (b.Height * DesignTokens.Garden.HighlightHeight)));
                }
            }

            Image line = RoundRing("Line", face, Color.white, _ => view.FaceRadius, _ => view.LineWidth);
            UiFactory.Stretch(line.rectTransform);
            RectTransform content = UiFactory.Stretch(UiFactory.CreateRect("Content", face));
            view.BuildFace(line, lip, topBox, top, sheen, content, topLayout);
        }

        /// <summary>A label on a garden face, in the set's look (FR-009): volumetric on colors, dark brown on cream.</summary>
        public static TextMeshProUGUI GardenLabel(GardenButton button, string text, TypeStyle style)
        {
            TextLook look = GardenLook.LabelOn(button.Set);
            TextMeshProUGUI label = Label("Label", button.Content, text, style, UiTheme.Of(look.FillTop), look: look);
            UiFactory.Place(label.rectTransform, 0.06f, 0.04f, 0.94f, 0.96f);
            button.Track(label, style);
            return label;
        }

        /// <summary>
        /// A glyph on a garden face (FR-010, spec 005 §3.3): light with a dark line under it (6% of its size) on colored
        /// faces; <c>ink.brown</c> with a thin <c>cream.top</c> halo all around it on cream. The caller places it.
        /// </summary>
        public static Image GardenGlyph(GardenButton button, Transform parent, string shapeId)
        {
            if (!GardenLook.LabelOn(button.Set).Volumetric)
            {
                return RaisedGlyph(parent, ProceduralSprites.RaisedGlyph(shapeId, GardenLook.GlyphOn(button.Set)));
            }

            Image glyph = UiFactory.CreateImage("Glyph", parent, ProceduralSprites.Shape(shapeId), UiTheme.Of(GardenLook.GlyphOn(button.Set)));
            glyph.preserveAspect = true;
            var line = glyph.gameObject.AddComponent<Shadow>();
            line.effectColor = UiTheme.Of(button.Set.Line);
            line.useGraphicAlpha = true;
            EffectFit.On(line, new Vector2(0f, -0.06f));
            return glyph;
        }

        /// <summary>
        /// A glyph a little raised on its cream face (spec 005 FR-044, the playtest's <c>Kit.RaisedGlyph</c>): the raised
        /// picture (<see cref="ProceduralSprites.RaisedGlyph"/>, <see cref="ProceduralSprites.RaisedChevron"/>) shown
        /// <see cref="UiRaster.GlyphPictureScale"/> larger than the glyph box its caller places it in, about its middle.
        /// </summary>
        public static Image RaisedGlyph(Transform parent, Sprite picture)
        {
            Image glyph = UiFactory.CreateImage("Glyph", parent, picture, Color.white);
            glyph.preserveAspect = true;
            glyph.rectTransform.localScale = Vector3.one * UiRaster.GlyphPictureScale;
            return glyph;
        }

        /// <summary>
        /// The leaves and white flower over a main button's corners (FR-011a): never a touch target, laid out from the
        /// button's height (<see cref="GardenLook.DecorationBoxes"/>), and off when the decoration switch is off.
        /// </summary>
        public static void Decoration(GardenButton button) => Decoration(button.transform);

        /// <summary>The leaves and white flower over any element's corners, laid out from its own rect.</summary>
        public static void Decoration(Transform element)
        {
            if (!DesignTokens.Garden.Decorations)
            {
                return;
            }

            (Image topLeft, Image bottomRight) = DecorationImages(element);
            topLeft.raycastTarget = false;
            bottomRight.raycastTarget = false;
            var layout = element.gameObject.AddComponent<DecorationLayout>();
            layout.TopLeft = topLeft.rectTransform;
            layout.BottomRight = bottomRight.rectTransform;
        }

        /// <summary>
        /// The two pictures of the leaves and white flower under <paramref name="parent"/>, for its caller to place: the
        /// owner's sprig (pictures.md D7) for the top-left corner, turned half way for the bottom-right one, or the drawn
        /// clusters while it is missing. Never touch targets.
        /// </summary>
        private static (Image TopLeft, Image BottomRight) DecorationImages(Transform parent)
        {
            Sprite? picture = OwnerArt.Decor(OwnerPictures.ButtonLeaves);
            Image topLeft = UiFactory.CreateImage("DecoTopLeft", parent, picture == null ? ProceduralSprites.Decoration(false) : null, Color.white);
            Image bottomRight = UiFactory.CreateImage("DecoBottomRight", parent, picture == null ? ProceduralSprites.Decoration(true) : null, Color.white);
            if (picture != null)
            {
                OwnerArt.Show(topLeft, picture);
                OwnerArt.Show(bottomRight, picture, mirror: true, turn: true);
            }

            return (topLeft, bottomRight);
        }

        // ---- Buttons (spec 005 §3.3) ----

        /// <summary>
        /// The green primary button (Play, Next, Claim, Resume, Continue, Free rescue; spec 005 §3.3): a glossy green pill
        /// raised on its wooden plate (<see cref="RaisedButton"/>, FR-045) with a volumetric white label outlined in dark
        /// green (<see cref="TextLook.OnGloss"/>). Pressed, the face sinks. <paramref name="decorate"/> adds the leaves and
        /// flower, <paramref name="playArrow"/> the ▶ as tall as the letters, <paramref name="iconId"/> a glyph before the label,
        /// <paramref name="breathe"/> the idle breath of the one waiting button, and <paramref name="set"/> another color
        /// (<see cref="GardenLook.Orange"/>).
        /// </summary>
        public static Button PrimaryButton(string name, Transform parent, string label, Action onClick, TypeStyle? style = null, bool decorate = false, bool playArrow = false, ColorSet? set = null, string? iconId = null, bool breathe = false, bool hero=false)
        {
            TypeStyle s = style ?? DesignTokens.Type.Button;
            ColorSet colors = set ?? GardenLook.Green;
            bool illustrated=ReferenceEquals(colors,GardenLook.Green)&&NavigationArt.Get(PrimaryActionDesign.Plain)!=null;
            if(illustrated)s=PrimaryActionDesign.Type(s);
            GardenButton view = illustrated ? IllustratedPrimary(name,parent,decorate,hero) : RaisedButton(name, parent, colors, 0.5f, gloss: true);

            TextLook Look(ColorSet shown) => illustrated ? hero ? PrimaryActionDesign.PlaySingle : PrimaryActionDesign.Letters : TextLook.OnGloss(shown);
            TextMeshProUGUI text = KitLabel("Label", view.Content, label, s, Look(colors));
            view.Track(text, s, Look);
            BoxLayout content = BoxLayout.On(view.Content).Watch(text);
            if (playArrow)
            {
                RectTransform arrow = PlayArrow(view, s);
                content.Then(f =>
                {
                    if(illustrated)f=PrimaryActionDesign.Content(f,decorate,hero);
                    // The label and the ▶ as one group, centered, shrunk together to the face less its rounded ends.
                    float em = Units(s.Size);
                    float textWidth = KitText.Measure(text, em);
                    float arrowSize = em * 0.92f;
                    float gap = em * 0.1f;
                    float side = f.Height * 0.45f;
                    if (textWidth <= 0f)
                    {
                        textWidth = Mathf.Max(1f, f.Width - (side * 2f) - arrowSize - gap);
                    }

                    float k = Mathf.Min(1f, (f.Width - (side * 2f)) / Mathf.Max(1f, textWidth + gap + arrowSize));
                    float start = f.CenterX - (((textWidth + gap + arrowSize) * k) / 2f);
                    KitText.Place(text, s, start + (textWidth * k / 2f), f.CenterY, em * k, textWidth * k + 1f);
                    BoxLayout.Place(arrow, Box.FromCenter(start + ((textWidth + gap) * k) + (arrowSize * k / 2f), f.CenterY + (em * k * 0.02f), arrowSize * k, arrowSize * k));
                });
            }
            else if (iconId != null)
            {
                Image glyph = GardenGlyph(view, view.Content, iconId);
                content.Then(f => {if(illustrated)f=PrimaryActionDesign.Content(f,decorate,hero);IconAndText(glyph.rectTransform, text, s, f, f.Height * 0.5f, Units(14f), f.Width - (f.Height * 1.4f));});
            }
            else
            {
                content.Then(f => {if(illustrated)f=PrimaryActionDesign.Content(f,decorate,hero);KitText.Place(text, s, f.CenterX, f.CenterY, Units(s.Size), f.Width - (f.Height * (illustrated ? .3f : .9f)));});
            }

            if (decorate&&!illustrated)
            {
                Decoration(view);
            }

            view.Breathe = breathe;
            return Clickable(view, onClick);
        }

        /// <summary>
        /// The cream secondary button (Restart, Settings, Home, ×2 reward, Get +N; spec 005 §3.3): a cream face raised on
        /// its wooden plate (<see cref="RaisedButton"/>, FR-045) with a brown label and an optional brown glyph on the left
        /// (Restart's ⟳). Not interactable, it fades to 55%.
        /// </summary>
        public static Button SecondaryButton(string name, Transform parent, string label, Action onClick, string? iconId = null, TypeStyle? style = null)
        {
            TypeStyle s = style ?? PopupDesign.Label;
            GardenButton view = RaisedButton(name, parent, GardenLook.Cream, 0.5f);
            view.GreyWhenDisabled = false;
            view.FadeWhenDisabled = true;
            TextMeshProUGUI text = KitLabel("Label", view.Content, label, s, GardenLook.LabelOn(GardenLook.Cream));
            view.Track(text, s);
            BoxLayout content = BoxLayout.On(view.Content).Watch(text);
            if (iconId != null)
            {
                Image glyph = GardenGlyph(view, view.Content, iconId);
                // The glyph a little taller than the letters (70% of the face), as the reference's ⟳ on "Restart Level".
                content.Then(f => IconAndText(glyph.rectTransform, text, s, f, f.Height * 0.7f, Units(16f), f.Width - (f.Height * 1.6f)));
            }
            else
            {
                content.Then(f => KitText.Place(text, s, f.CenterX, f.CenterY, Units(s.Size), f.Width - (f.Height * 0.7f)));
            }

            return Clickable(view, onClick);
        }

        /// <summary>
        /// A plain text action on a popup (the confirmations' Cancel; the owner, 2026-12-18: not a button but a text button,
        /// so the player does not feel like tapping it), the playtest's <c>Kit.TextAction</c>: soft brown letters with no face,
        /// plate or outline over a clear touch area, fading a little while pressed and to 55% when not interactable.
        /// </summary>
        public static Button TextAction(string name, Transform parent, string label, Action onClick, TypeStyle? style = null)
        {
            TypeStyle s = style ?? PopupDesign.TextAction;
            Image touch = UiFactory.CreateImage(name, parent, null, Color.clear, raycast: true);
            TextMeshProUGUI text = Label("Label", touch.transform, label, s, UiTheme.Of(C.InkBrownSoft));
            text.raycastTarget = false;
            var button = touch.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.ColorTint;
            button.targetGraphic = text;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = Color.white;
            colors.selectedColor = Color.white;
            colors.pressedColor = new Color(1f, 1f, 1f, 0.6f);
            colors.disabledColor = new Color(1f, 1f, 1f, 0.55f);
            button.colors = colors;
            button.onClick.AddListener(() =>
            {
                GameFeedback.Current?.Play(SoundCue.Click);
                onClick();
            });
            return button;
        }

        /// <summary>A glyph and a label as one centered group (the playtest's icon buttons): glyph, gap, then the text.</summary>
        private static void IconAndText(RectTransform glyph, TextMeshProUGUI text, TypeStyle style, Box f, float icon, float gap, float maxText)
        {
            float textWidth = Mathf.Min(KitText.Measure(text, Units(style.Size)), Mathf.Max(1f, maxText));
            if (textWidth <= 0f)
            {
                textWidth = Mathf.Max(1f, maxText);
            }

            float start = f.CenterX - ((icon + gap + textWidth) / 2f);
            BoxLayout.Place(glyph, Box.FromCenter(start + (icon / 2f), f.CenterY, icon, icon));
            KitText.Place(text, style, start + icon + gap + (textWidth / 2f), f.CenterY, Units(style.Size), textWidth + 1f);
        }

        /// <summary>
        /// An icon button (Settings, Pause, close, back, edit; spec 005 §3.3): a rounded square (radius
        /// <see cref="GardenLook.IconRadiusShare"/> of the size) in a light wood rim (<see cref="IconRim"/>) round one domed
        /// cream cushion with a lip and an outline, and a brown glyph with a light halo at about 40% of the size; close is
        /// cream with a brown ✕ like every icon button. <paramref name="set"/> paints another face. The button is the
        /// largest square in its rect. (The owner, 2026-10-06: every round button became a rounded square in a wood rim
        /// like Play's; they were circles, and only Pause a squircle.)
        /// </summary>
        public static Button RoundIconButton(string name, Transform parent, string shapeId, Action onClick, ColorSet? set = null)
        {
            if (shapeId == "ui.close" && set == null)
            {
                // The popups' round close (the owner, 2026-12-12: "a round close as in Squeeze Pop, for every popup", then
                // the owner's own picture of it).
                Image close = UiFactory.CreateImage(name, parent, null, Color.white, raycast: true);
                close.preserveAspect = true;
                // The owner's red round close (Decor/close-round.png, 2026-12-12); else the drawn one after Squeeze Pop's.
                Sprite? owner = OwnerArt.Decor(OwnerPictures.CloseRound);
                if (owner != null)
                {
                    close.sprite = owner;
                }
                else
                {
                    PictureFit.On(close, (w, h) => ProceduralSprites.Picture("ui.close.round", Mathf.Max(w, h), Mathf.Max(w, h), (pw, ph) => UiRaster.RoundClose(Mathf.Max(pw, ph))));
                }

                close.gameObject.AddComponent<PressMotion>();
                Button button = close.gameObject.AddComponent<Button>();
                button.transition = Selectable.Transition.None;
                button.targetGraphic = close;
                button.onClick.AddListener(() => { GameFeedback.Current?.Play(SoundCue.Click); onClick(); });
                return button;
            }

            string? asset=GameNavigationDesign.Control(shapeId);
            if(set==null&&asset!=null&&NavigationArt.Get(asset)!=null)return GameNavigationView.Button(name,parent,asset,onClick);
            ColorSet colors = set ?? GardenLook.White;
            GardenButton view = IconFace(name, parent, colors, GardenLook.IconRimFaceRadius, square: true, raycast: true, rim: true);
            Image glyph = GardenGlyph(view, view.Content, shapeId);
            BoxLayout.On(view.Content).Add(glyph.rectTransform, f =>
            {
                float g = view.IconSide * GlyphShare(shapeId) * GardenLook.IconRimGlyphOfFace;
                return Box.FromCenter(f.CenterX, f.CenterY, g, g);
            });
            return Clickable(view, onClick);
        }

        /// <summary>
        /// The box share of a glyph on a round button, so each glyph looks about 46% of the button as in the reference:
        /// the shapes fill their boxes differently (the pause bars are slim, the gear is wide).
        /// </summary>
        public static float GlyphShare(string shapeId) => shapeId switch
        {
            "ui.pause" => 0.8f,
            "ui.close" => 0.74f,
            "ui.settings" => 0.66f,
            "ui.back" => 0.64f,
            _ => 0.6f,
        };

        /// <summary>
        /// The face of an icon button, the speed pill, the booster tile and the green "+" (the playtest's
        /// <c>Kit.IconFace</c>, spec 005 §3.3): a soft shadow, the lip and the outline around a single domed cushion on
        /// cream sets (peach toward the edges, a lighter middle feathered in), or a light rim around a domed face in the
        /// set's color on colored sets. <paramref name="radius"/> gets the face's box; <paramref name="square"/> keeps the
        /// largest centered square of the rect; <paramref name="rim"/> sets the face in the icon buttons' light wood rim
        /// (<see cref="IconRim"/>, the playtest's <c>Kit.RimmedIconFace</c>), the face inside it
        /// (<see cref="GardenLook.IconRimFace"/>). Children go into <see cref="GardenButton.Content"/>: 9% of the face's
        /// shorter side inside it, moving with the press.
        /// </summary>
        public static GardenButton IconFace(string name, Transform parent, ColorSet set, Func<Box, float> radius, bool square = true, bool raycast = false, bool rim = false)
        {
            GardenButton view = NewButton(name, parent, set, raycast);
            BoxLayout layout = BoxLayout.On(view.Body);
            Func<Box, Box> outer = b => square ? Box.FromCenter(b.CenterX, b.CenterY, Mathf.Min(b.Width, b.Height), Mathf.Min(b.Width, b.Height)) : b;
            if (rim)
            {
                RaisedFace(view, layout, outer, GardenLook.IconRadiusShare, gloss: false);
                return view;
            }

            Func<Box, Box> faceBox = outer;
            SoftShadow(layout, faceBox, b => Mathf.Min(radius(b), Mathf.Min(b.Width, b.Height) / 2f), 0.2f, 0.06f);
            RectTransform face = UiFactory.CreateRect("Face", view.Body);
            BuildFace(view, face, FaceKind.Icon, gloss: false);
            layout.Then(box =>
            {
                Box f = faceBox(box);
                BoxLayout.Place(face, f);
                float s = Mathf.Min(f.Width, f.Height);
                bool cream = !GardenLook.LabelOn(view.Set).Volumetric;
                float lip = s * (cream ? 0.07f : 0.085f);
                float line = Mathf.Max(Units(2f), s * (cream ? GardenLook.IconLineCream : GardenLook.IconLineColored));
                view.SetGeometry(line, lip, lip * 0.7f, Mathf.Min(radius(f), s / 2f), s * 0.09f, s);
            });
            return view;
        }

        /// <summary>
        /// An icon button's plate and raised face (spec 005 FR-044, contracts/look.md §6.18; the playtest's
        /// <c>Kit.RimmedIconFace</c>): the wooden plate (<see cref="RaisedPlate"/>) and the cream face raised on it
        /// (<see cref="ProceduralSprites.ButtonFace"/> in <see cref="UiRaster.RaisedFaceBox"/>), whose top box a press sinks by
        /// up to 3% of the button (<see cref="UiRaster.RaisedFaceSink"/>). The content is
        /// <see cref="UiRaster.RaisedFaceContent"/>; <see cref="GardenButton.IconSide"/> stays the cushion's side the glyphs
        /// were sized from (<see cref="GardenLook.IconRimFaceShare"/> of the button).
        /// </summary>
        private static void RaisedFace(GardenButton view, BoxLayout layout, Func<Box, Box> outer, float radiusShare, bool gloss)
        {
            RaisedPlate(layout, view.Body, outer, radiusShare);
            RectTransform face = UiFactory.CreateRect("Face", view.Body);
            RectTransform topBox = UiFactory.Stretch(UiFactory.CreateRect("TopBox", face));
            Image top = UiFactory.CreateImage("Top", topBox, null, Color.white);
            BoxLayout topLayout = BoxLayout.On(topBox);
            float lip = 0f;

            // The picture holds the face's front side too: it reaches the lip below the top box and moves with it.
            topLayout.Add(top.rectTransform, b => new Box(b.Left, b.Top, b.Right, b.Bottom + lip));
            RectTransform content = UiFactory.Stretch(UiFactory.CreateRect("Content", face));
            // A greyed (disabled) face loses its gloss, as the playtest's.
            view.BuildPictureFace(topBox, top, content, topLayout, shown =>
            {
                bool shine = gloss && !shown.Name.EndsWith(".disabled", StringComparison.Ordinal);
                PictureFit.On(top, (w, h) => ProceduralSprites.ButtonFace(shown, w, h, radiusShare, shine));
            });
            layout.Then(box =>
            {
                Box o = outer(box);
                float side = Mathf.Min(o.Width, o.Height);
                Box f = UiRaster.RaisedFaceBox(o);
                BoxLayout.Place(face, f);
                lip = side * UiRaster.FaceSide;
                Box inside = UiRaster.RaisedFaceContent(f, side);
                float radius = Mathf.Max(0f, (side * radiusShare) - (f.Left - o.Left));
                view.SetGeometry(0f, lip, UiRaster.RaisedFaceSink(side, 1f), radius, inside.Left - f.Left, side * GardenLook.IconRimFaceShare);
            });
        }

        /// <summary>
        /// The wooden plate of an icon button, the speed pill and the profile avatar's border (spec 005 FR-044, the playtest's
        /// <c>Kit.RaisedPlate</c>; <c>ui.button.rim</c>): a soft shadow and <see cref="ProceduralSprites.ButtonPlate"/> filling
        /// <paramref name="box"/> of the layout's rect, its border rounding over, its corners
        /// <see cref="GardenLook.IconRadius"/>. Never a touch target.
        /// </summary>
        public static Image RaisedPlate(BoxLayout layout, Transform parent, Func<Box, Box> box) => RaisedPlate(layout, parent, box, GardenLook.IconRadiusShare);

        /// <summary>The wooden plate of a button whose corners are <paramref name="radiusShare"/> of its shorter side (0.5 for a pill; spec 005 FR-045).</summary>
        public static Image RaisedPlate(BoxLayout layout, Transform parent, Func<Box, Box> box, float radiusShare)
        {
            SoftShadow(layout, box, b => Mathf.Min(b.Width, b.Height) * radiusShare, 0.24f, 0.07f);
            Image plate = UiFactory.CreateImage("Plate", parent, null, Color.white);
            plate.raycastTarget = false;
            PictureFit.On(plate, (w, h) => ProceduralSprites.ButtonPlate(w, h, radiusShare));
            layout.Add(plate.rectTransform, box);
            return plate;
        }

        /// <summary>
        /// A button raised on its wooden plate (spec 005 FR-044, FR-045, the playtest's <c>Kit.RaisedButton</c>; the owner,
        /// 2026-10-08: "every button the new ones, even Play"): the plate, its corners <paramref name="radiusShare"/> of the
        /// rect's shorter side, and the face raised on it in <paramref name="set"/>, with the smooth gloss when
        /// <paramref name="gloss"/>, sunk by a press; <paramref name="square"/> keeps the largest centered square of the rect
        /// (the tiles and the "+"; spec 005 FR-047). Children go into <see cref="GardenButton.Content"/>.
        /// </summary>
        public static GardenButton RaisedButton(string name, Transform parent, ColorSet set, float radiusShare, bool gloss = false, bool raycast = true, bool square = false)
        {
            GardenButton view = NewButton(name, parent, set, raycast);
            Func<Box, Box> outer = b => square ? Box.FromCenter(b.CenterX, b.CenterY, Mathf.Min(b.Width, b.Height), Mathf.Min(b.Width, b.Height)) : b;
            RaisedFace(view, BoxLayout.On(view.Body), outer, radiusShare, gloss);
            return view;
        }

        /// <summary>
        /// The speed pill of the gameplay top bar (spec 005 §3.3; the owner, 2026-10-06): the icon buttons' rounded square
        /// style in its wood rim (radius 34% of its height), wider, with only the <c>ui.fast</c> chevrons (▶▶▶,
        /// <see cref="GardenLook.SpeedGlyphShare"/> of its height, less the rim's share) in the middle, no number.
        /// <paramref name="setOn"/> lights it while fast forward is on: a <c>garden.glow</c> halo round the rim and the
        /// chevrons in the green of a switched-on toggle (the playtest's <c>Kit.SpeedPill</c>).
        /// </summary>
        public static Button SpeedPill(string name, Transform parent, Action onClick, out Action<bool> setOn)
        {
            if(NavigationArt.Get(GameNavigationDesign.Speed(false))!=null)
            {
                Button control=GameNavigationView.Button(name,parent,GameNavigationDesign.Speed(false),onClick);
                Image face=control.GetComponent<Image>();
                TextMeshProUGUI text=GameNavigationView.Label("Speed",control.transform,"2x",NavigationSkin.Tab,ShopBodyDesign.MoneyLetters);
                BoxLayout.On((RectTransform)control.transform).Add(text.rectTransform,GameNavigationDesign.SpeedLabel);
                setOn=on=>{face.sprite=NavigationArt.Get(GameNavigationDesign.Speed(on));UiKit.ApplyLook(text,NavigationSkin.Tab,on ? ShopBodyDesign.MoneyLetters : ShopBodyDesign.Letters);};setOn(false);return control;
            }
            GardenButton view = IconFace(name, parent, GardenLook.White, GardenLook.IconRimFaceRadius, square: false, raycast: true, rim: true);
            BoxLayout body = BoxLayout.On(view.Body);
            var rings = new List<GameObject>();
            var radii = new float[GardenLook.SpeedGlowLayers];
            Color ringColor = UiTheme.Of(C.GardenGlow.WithAlpha(GardenLook.SpeedGlowAlpha / GardenLook.SpeedGlowLayers));
            for (int k = 0; k < GardenLook.SpeedGlowLayers; k++)
            {
                int layer = k;
                Image ring = RoundRect("Glow" + layer, view.Body, ringColor, _ => radii[layer]);
                ring.raycastTarget = false;
                ring.rectTransform.SetAsFirstSibling();
                body.Add(ring.rectTransform, b =>
                {
                    float grow = b.Height * GardenLook.SpeedGlowGrow * (layer + 1);
                    radii[layer] = GardenLook.IconRadius(b) + grow;
                    return b.Inset(-grow);
                });
                rings.Add(ring.gameObject);
            }

            Sprite off = ProceduralSprites.RaisedGlyph(GardenLook.FastGlyph.ShapeId, GardenLook.FastGlyph.Fill);
            Sprite lit = ProceduralSprites.RaisedGlyph(GardenLook.FastGlyphOn.ShapeId, GardenLook.FastGlyphOn.Fill);
            Image fast = UiFactory.CreateImage("Fast", view.Content, off, Color.white);
            fast.preserveAspect = true;
            fast.rectTransform.localScale = Vector3.one * UiRaster.GlyphPictureScale;
            BoxLayout.On(view.Content).Then(f =>
            {
                float side = view.IconSide * GardenLook.SpeedGlyphShare * GardenLook.IconRimGlyphOfFace;
                BoxLayout.Place(fast.rectTransform, Box.FromCenter(f.CenterX, f.CenterY, side, side));
            });
            setOn = on =>
            {
                fast.sprite = on ? lit : off;
                foreach (GameObject ring in rings)
                {
                    ring.SetActive(on);
                }
            };
            setOn(false);
            return Clickable(view, onClick);
        }

        /// <summary>Makes a garden element a button: the click sound and action, the press and the greyed state.</summary>
        private static Button Clickable(GardenButton view, Action onClick)
        {
            var button = view.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.targetGraphic = view.Top;
            button.onClick.AddListener(() =>
            {
                GameFeedback.Current?.Play(SoundCue.Click);
                onClick();
            });
            view.Button = button;
            return button;
        }

        /// <summary>The ▶ after Play's label, as tall as the letters and in the label's look (FR-010): its line, then its fill.</summary>
        private static RectTransform PlayArrow(GardenButton view, TypeStyle style)
        {
            TextLook look = TextLook.OnGloss(view.Set);
            Func<float, float, float> sdf = ShapeLibrary.Get("ui.play");

            // The outline as the letters': the look's outline in ems over the arrow's half box in shape units.
            float grow = look.OutlineEm * ShapeRaster.Margin / 0.46f;
            RectTransform box = UiFactory.CreateRect("Play", view.Content);
            Image line = UiFactory.CreateImage("Line", box, ProceduralSprites.Composite("ui.play/line/" + grow.ToString("0.###", CultureInfo.InvariantCulture), (x, y) => sdf(x, y) - grow), UiTheme.Of(look.Outline));
            UiFactory.Stretch(line.rectTransform);
            var extrusion = line.gameObject.AddComponent<Shadow>();
            extrusion.effectColor = UiTheme.Of(look.Outline);
            EffectFit.On(extrusion, new Vector2(0f, -look.ExtrudeEm / 0.92f));
            Image fill = UiFactory.CreateImage("Fill", box, ProceduralSprites.Shape("ui.play"), UiTheme.Of(look.FillTop));
            UiFactory.Stretch(fill.rectTransform);
            return box;
        }

        // ---- Pills and badges (spec 005 §3.2, §3.4) ----

        /// <summary>
        /// The gameplay level label: since spec 005 a wooden sign with ivy at both ends (§3.2, research D6); returns its
        /// label. <paramref name="pill"/> recolors it like the old pill: <see cref="GardenLook.Lilac"/> or
        /// <see cref="GardenLook.Purple"/> turn the letters <c>badge.super_hard</c> darkened 0.35 (a Super Hard level), any
        /// other set keeps them <c>ink.brown</c>.
        /// </summary>
        public static TextMeshProUGUI LevelPill(string name, Transform parent, out GardenButton pill)
        {
            WoodSignView sign = WoodSign(name, parent, string.Empty, DesignTokens.Type.LevelPill, SignDecor.Ivy);
            pill = sign.gameObject.AddComponent<GardenButton>();
            pill.AttachSign(sign);
            return sign.Label;
        }

        /// <summary>
        /// A small badge: HARD in red or SUPER HARD in purple (frames 8 and 9, FR-014), since spec 005 FR-047 a glossy pill
        /// raised on its wooden plate as the buttons (<see cref="RaisedButton"/>; the playtest's <c>Kit.Badge</c>).
        /// </summary>
        public static TextMeshProUGUI Badge(string name, Transform parent, string text, ColorSet set, out GardenButton badge)
        {
            badge = RaisedButton(name, parent, set, 0.5f, gloss: true, raycast: false);
            TextMeshProUGUI label = GardenLabel(badge, text, DesignTokens.Type.Badge);
            UiFactory.Place(label.rectTransform, 0.08f, 0.04f, 0.92f, 0.96f);
            return label;
        }

        /// <summary>
        /// An icon badge (the shirt Home's Wardrobe avatar wore from the owner's note of 2026-10-04 until the bottom menu,
        /// spec 005 FR-030, took the avatar's place; no screen shows it now), the twin of the playtest's
        /// <c>Kit.IconBadge</c>: a white glyph on the count badge's green disc with its white ring and thin dark outline,
        /// over a soft shadow. The returned rect is the whole badge (ring and outline included); the disc is its side / 1.26.
        /// </summary>
        public static RectTransform IconBadge(string name, Transform parent, string shapeId)
        {
            Image root = UiFactory.CreateImage(name, parent, null, Color.clear);
            root.raycastTarget = false;
            BoxLayout layout = BoxLayout.On(root.rectTransform);
            Box Disc(Box b)
            {
                float size = Mathf.Min(b.Width, b.Height) / 1.26f;
                return Box.FromCenter(b.CenterX, b.CenterY, size, size);
            }

            Box Outer(Box b)
            {
                Box d = Disc(b);
                return d.Inset(-(d.Height * 0.1f) - Mathf.Max(Units(1f), d.Height * 0.03f));
            }

            SoftShadow(layout, Outer, b => b.Height / 2f, 0.25f, 0.07f);
            Image outline = RoundRect("Outline", root.transform, UiTheme.Of(C.GardenShadow.WithAlpha(0.8f)));
            Image ring = RoundRect("Ring", root.transform, Color.white);
            Image fill = RoundGradient("Fill", root.transform, C.BadgeGreen.Lighten(0.14f), C.BadgeGreen);
            Image glyph = ShapeImage("Glyph", root.transform, shapeId, Rgba.White);
            glyph.raycastTarget = false;
            layout.Add(outline.rectTransform, Outer);
            layout.Add(ring.rectTransform, b => Disc(b).Inset(-Disc(b).Height * 0.1f));
            layout.Add(fill.rectTransform, Disc);
            layout.Add(glyph.rectTransform, b => Disc(b).Inset(Disc(b).Height * 0.2f));
            return root.rectTransform;
        }

        /// <summary>
        /// A count badge (booster charges, "+N" on a stack; spec 005 §3.4): white digits on a <c>badge.green</c> disc with a
        /// white ring (10% of the disc) and a thin dark outline, over a soft shadow. The returned <paramref name="disc"/>
        /// rect is the whole badge (ring and outline included) and the disc's size is its height; a longer number widens
        /// the badge about its center. Returns the label.
        /// </summary>
        public static TextMeshProUGUI CountBadge(string name, Transform parent, out Image disc, float digitScale = 1f)
        {
            disc = UiFactory.CreateImage(name, parent, null, Color.clear);
            BoxLayout layout = BoxLayout.On(disc.rectTransform);
            TextMeshProUGUI? label = null;
            float width = 0f;
            float size = 0f;
            Box Disc(Box b)
            {
                size = b.Height / 1.26f;
                float measured = label != null ? KitText.Measure(label, size * 28f / 48f * digitScale) : 0f;
                width = Mathf.Max(size, measured + (size * 0.55f));
                return Box.FromCenter(b.CenterX, b.CenterY, width, size);
            }

            Box Outer(Box b) => Disc(b).Inset(-(size * 0.1f) - Mathf.Max(Units(1f), size * 0.03f));
            SoftShadow(layout, Outer, b => b.Height / 2f, 0.25f, 0.07f);
            Image outline = RoundRect("Outline", disc.transform, UiTheme.Of(C.GardenShadow.WithAlpha(0.8f)));
            Image ring = RoundRect("Ring", disc.transform, Color.white);
            Image fill = RoundGradient("Fill", disc.transform, C.BadgeGreen.Lighten(0.14f), C.BadgeGreen);
            label = KitLabel("Count", disc.transform, string.Empty, DesignTokens.Type.Badge, TextLook.Plain(C.TextOnColor) with { Emboss = null });
            layout.Add(outline.rectTransform, Outer);
            layout.Add(ring.rectTransform, b => Disc(b).Inset(-size * 0.1f));
            layout.Add(fill.rectTransform, Disc);
            TextMeshProUGUI text = label;
            layout.Watch(text).Then(b =>
            {
                Box d = Disc(b);
                KitText.Place(text, DesignTokens.Type.Badge, d.CenterX, d.CenterY - (size * 0.02f), size * 28f / 48f * digitScale, width * 0.9f);
            });
            return text;
        }

        /// <summary>
        /// The currency's symbol (the Coins since the owner's switch of 2026-12-13; the code keeps the Petals name): the owner's
        /// coin picture (<see cref="OwnerPictures.CurrencyCoin"/>) when it exists, else the drawn pink lotus with its outline
        /// and light tips (FR-006; spec 005 contracts/look.md §3.4; <see cref="SetIconParts"/>).
        /// </summary>
        public static Image PetalIcon(string name, Transform parent) => IconParts(name, parent, GardenLook.Coin);

        /// <summary>
        /// A multi-part icon (spec 005 contracts/look.md §3.4, §3.8: the lotus, the colored booster icons) baked into one
        /// colored sprite at the image's pixel size: each part's outline, then its fill, back to front; all grey when
        /// <paramref name="grey"/>. A booster's icon (<see cref="GardenLook.BoosterOf"/>) is the owner's picture instead
        /// when it exists (pictures.md D1–D4), faded when grey. The caller places the image; it keeps its square aspect.
        /// </summary>
        public static Image IconParts(string name, Transform parent, IReadOnlyList<IconPart> parts, bool grey = false)
        {
            Image image = UiFactory.CreateImage(name, parent, null, Color.white);
            SetIconParts(image, parts, grey);
            return image;
        }

        /// <summary>
        /// The Petals balance pill (frames 2, 3 and 17; spec 005 §3.4; <see cref="PetalsPillParts"/>, the playtest's
        /// <c>Kit.PetalsPill</c>): a cream pill raised on its wooden plate as the buttons (spec 005 FR-047,
        /// <see cref="RaisedPlate(BoxLayout, Transform, Func{Box, Box}, float)"/> and the raised face) that fits its content inside the element's box (placed by <paramref name="align"/>:
        /// 1 keeps its right end on the box's, 0.5 centers it), the lotus inside its left end, the grouped balance in
        /// <c>ink.brown</c> left-aligned right after the lotus, so a short amount never floats in the middle, and the round
        /// green "+" over its right end (to the Store, once unlocked; FR-013). The pill is the touch target when
        /// <paramref name="onPlus"/> is set, and only while its "+" shows: before the Store's unlock a tap on it does nothing,
        /// as in the playtest (the locked Store page opens from the bottom menu's Shop, spec 005 FR-030).
        /// No decoration anywhere (the owner, 2026-10-06; Home's pill had the main buttons' leaves and flower since 2026-10-04).
        /// </summary>
        public static PetalsPill PetalsPill(string name, Transform parent, Action? onPlus, float align = 1f)
        {
            (RectTransform root, BoxLayout layout) = Element(name, parent);
            var view = root.gameObject.AddComponent<PetalsPill>();
            view.Align = align;
            // The pill raised on its wooden plate as the buttons (spec 005 FR-047); a clear image over it takes the taps.
            Image lip = RoundRect("Hit", root, Color.clear, raycast: onPlus != null);
            layout.Add(lip.rectTransform, b => view.Parts(b).Pill);
            if(NavigationArt.Get(GameNavigationDesign.Wallet)!=null)
            {
                Image skin=GameNavigationView.Surface("Wallet",root,GameNavigationDesign.Wallet);layout.Add(skin.rectTransform,b=>view.Parts(b).Pill);
            }
            else
            {
                RaisedPlate(layout,root,b=>view.Parts(b).Pill,.5f);
                Image face=UiFactory.CreateImage("Face",root,null,Color.white);face.raycastTarget=false;
                PictureFit.On(face,(w,h)=>ProceduralSprites.ButtonFace(GardenLook.Cream,w,h,.5f,false));layout.Add(face.rectTransform,b=>UiRaster.RaisedFaceBox(view.Parts(b).Pill));
            }
            Image icon = PetalIcon("Petal", root);
            layout.Add(icon.rectTransform, b => view.Parts(b).Lotus);
            TextMeshProUGUI balance = KitLabel("Balance", root, "0", NavigationSkin.Balance, NavigationSkin.TitleLetters);
            balance.alignment = TextAlignmentOptions.Left;
            view.Balance = balance;
            GardenButton plus = NavigationButton("Plus", root, 0, true, price: true);
            if (NavigationArt.Get(GameNavigationDesign.Plus) == null)
            {
                Image glyph = GardenGlyph(plus, plus.Content, "ui.plus");
                BoxLayout.On(plus.Content).Add(glyph.rectTransform, f => Box.FromCenter(f.CenterX, f.CenterY, plus.IconSide * 0.65f, plus.IconSide * 0.65f));
            }
            view.Plus = plus.gameObject;
            layout.Add((RectTransform)plus.transform, b => view.Parts(b).Plus);
            // The amount starts right after the lotus (left-aligned, so it never floats in the pill's middle, even while
            // the text engine cannot measure it yet).
            layout.Watch(balance).Then(b =>
            {
                PetalsPillParts parts = view.Parts(b);
                Box amount = parts.Amount;
                float measured = KitText.Measure(balance, parts.AmountSize);
                float width = measured > 0f ? Mathf.Min(measured, amount.Width) : amount.Width;
                KitText.Place(balance, NavigationSkin.Balance, amount.Left + (width / 2f), amount.CenterY, parts.AmountSize, width + 1f);
            });
            view.Relayout = layout.Apply;
            if (onPlus != null)
            {
                // The taps land on the pill itself (its lip), not on the empty rest of the element's box.
                var relay = root.gameObject.AddComponent<PressRelay>();
                relay.Target = plus;
                var button = root.gameObject.AddComponent<Button>();
                button.transition = Selectable.Transition.None;
                button.targetGraphic = lip;
                button.onClick.AddListener(() =>
                {
                    if (!view.Plus.activeSelf)
                    {
                        return;
                    }

                    GameFeedback.Current?.Play(SoundCue.Click);
                    onPlus();
                });
                button.interactable = view.Plus.activeSelf;
                plus.Button = button;
            }

            return view;
        }

        // ---- Cards and sheets (spec 005 §3.5) ----

        /// <summary>
        /// Parchment (spec 005 §3.5; cards, the sheet, the tray panel, the slot band, toasts): a soft shadow
        /// <paramref name="depthUnits"/> below, the <c>parchment.top</c> to <c>parchment.bottom</c> gradient with a warm
        /// aged band over its outer 6% (fading inward), a thin <c>parchment.edge</c> line inside it and a thinner
        /// <c>parchment.line</c> outline (0.8 × <paramref name="frameUnits"/>). No wooden frame. Children drawn on the
        /// parchment go into the returned root, after its layers.
        /// </summary>
        public static Image Paper(string name, Transform parent, float radiusUnits, float frameUnits, float depthUnits, bool raycast = true) =>
            Paper(name, parent, _ => Units(radiusUnits), frameUnits, depthUnits, raycast);

        /// <summary><see cref="Paper(string, Transform, float, float, float, bool)"/> with a radius from the paper's own box.</summary>
        public static Image Paper(string name, Transform parent, Func<Box, float> radius, float frameUnits, float depthUnits, bool raycast = true)
        {
            Image root = UiFactory.CreateImage(name, parent, null, Color.clear, raycast);
            BoxLayout layout = BoxLayout.On(root.rectTransform);
            float depth = Units(depthUnits);
            float line = Units(frameUnits) * 0.8f;
            float R(Box b) => Mathf.Min(radius(b), b.Height / 2f);
            float r = 0f;
            Image shadowFar = RoundRect("ShadowFar", root.transform, UiTheme.Of(C.GardenShadow.WithAlpha(0.18f)), _ => r);
            Image shadowNear = RoundRect("ShadowNear", root.transform, UiTheme.Of(C.GardenShadow.WithAlpha(0.14f)), _ => r);
            Image paper = RoundGradient("Paper", root.transform, C.ParchmentTop, C.ParchmentBottom, _ => r);
            Image aged = RoundFade("Aged", root.transform, UiTheme.Of(C.ParchmentEdge.WithAlpha(0.42f)), _ => r - line, b => (Mathf.Min(b.Width, b.Height) + (2f * line)) * 0.005f * 12.8f);
            float innerWidth = 0f;
            float inner = 0f;
            Image innerLine = RoundRing("Inner", root.transform, UiTheme.Of(C.ParchmentEdge), _ => Mathf.Max(0f, r - inner + (innerWidth / 2f)), _ => innerWidth);
            Image outline = RoundRing("Line", root.transform, UiTheme.Of(C.ParchmentLine), _ => r, _ => line);
            layout.Add(shadowFar.rectTransform, b =>
            {
                r = R(b);
                return b.Offset(0f, depth * 1.6f).Inset(-Units(3f), 0f);
            });
            layout.Add(shadowNear.rectTransform, b => b.Offset(0f, depth * 0.7f));
            layout.Add(paper.rectTransform, b => b);
            layout.Add(aged.rectTransform, b => b.Inset(line));
            layout.Add(innerLine.rectTransform, b =>
            {
                innerWidth = Mathf.Max(Units(1f), line * 0.4f);
                inner = line + Mathf.Max(Units(3f), Mathf.Min(b.Width, b.Height) * 0.012f);
                return b.Inset(inner - (innerWidth / 2f));
            });
            layout.Add(outline.rectTransform, b => b);
            layout.Then(_ =>
            {
                foreach (Image image in new[] { shadowFar, shadowNear, paper, aged, innerLine, outline })
                {
                    image.GetComponent<RoundShape>().Apply();
                }
            });
            return root;
        }

        /// <summary>
        /// A popup card (FR-007; spec 005 FR-045, the owner's mockup of 2026-10-08, the playtest's <c>Kit.Card</c>): a dimmed
        /// backdrop, the card's wooden frame round its cream panel (<see cref="CardFrame"/>; no sprigs over its corners since
        /// FR-049), the title on a wooden sign over the frame's top edge (with
        /// <paramref name="sign"/>'s decoration, the ivy by default) with a pink lotus behind it (<see cref="CardLook"/>),
        /// and the close button over the top-right corner when <paramref name="onClose"/> is given (hidden while a card
        /// opened after it is open: one close button per stack, <see cref="CardStackMember"/>).
        /// <paramref name="contentHeight"/> is in reference units. <paramref name="header"/> is kept for older callers.
        /// <paramref name="widthShare"/> is the card's width in a share of the safe width (<see cref="ScreenLayout.Card"/>; the
        /// purchase confirmation's is wider).
        /// </summary>
        public static CardView Card(string name, Transform parent, string title, float contentHeight, Action? onClose, TypeStyle? titleStyle = null, ColorSet? header = null, SignDecor? sign = null, float widthShare = 0.84f)
        {
            (float w, float h, Insets insets) = ScreenFrame();
            CardRegions regions = ScreenLayout.Card(w, h, insets, contentHeight, widthShare);
            Box screen = new Box(0f, 0f, w, h);

            Image shade = UiFactory.CreateImage(name, parent, null, UiTheme.PanelShade, raycast: true);
            UiFactory.Stretch(shade.rectTransform);
            Image card = PopupFrame("Card", shade.transform);
            PlaceBox(card.rectTransform, regions.Card, screen);
            card.gameObject.AddComponent<PopMotion>();
            BoxLayout layout = BoxLayout.On(card.rectTransform);

            TypeStyle style = PopupDesign.Title;
            Box titleLocal = ToLocal(regions.Title, regions.Card);
            WoodSignView signView = WoodSign("Title", card.transform, title, style, sign ?? SignDecor.Ivy);
            TextMeshProUGUI titleLabel = signView.Label;
            Func<Box, Box> signBox = b => CardLook.Sign(b, titleLocal, KitText.Measure(signView.Label, Units(style.Size)), Units(1f));
            layout.Watch(titleLabel)
                .Add((RectTransform)signView.transform, signBox);
            if (title.Length == 0)
            {
                signView.gameObject.SetActive(false);
            }

            // Only the top card of a stack shows its close button (CardStackMember).
            CardStackMember member = shade.gameObject.AddComponent<CardStackMember>();
            member.Surface = card.gameObject; member.Shade = shade;
            if (onClose != null)
            {
                // Over the top-right corner, as in the reference.
                Button close = RoundIconButton("Close", card.transform, "ui.close", onClose);
                float shift = regions.Close.Width * 0.3f;
                PlaceBox((RectTransform)close.transform, regions.Close.Offset(shift, -shift), regions.Card);
                member.Close = close.gameObject;
            }

            RectTransform body = PlaceBox(UiFactory.CreateRect("Body", card.transform), regions.Body, regions.Card);
            return new CardView(shade.gameObject, card.rectTransform, titleLabel, body, regions);
        }

        /// <summary>
        /// Every popup's surface since the owner's word of 2026-12-13 (the playtest's <c>Kit.PopupFrame</c>): a root that takes
        /// the taps on the card, a soft shadow, the cream panel and over it the owner's orange frame made for the offers
        /// (<see cref="OfferLook.FramePicture"/>, its flowers at the bottom corners) sliced by <see cref="PopupDesign.OrangeFrame"/>;
        /// without that picture the wooden <see cref="CardFrame"/>. Pages, toasts and the guides' bubbles keep <see cref="CardFrame"/>.
        /// </summary>
        public static Image PopupFrame(string name, Transform parent, bool raycast = true)
        {
            Sprite? skin = OwnerArt.SlicedDecor(OfferLook.FramePicture, OfferLook.FrameSliceX, OfferLook.FrameSliceY);
            if (skin == null)
            {
                return CardFrame(name, parent, raycast);
            }

            Image root = UiFactory.CreateImage(name, parent, null, Color.clear, raycast);
            BoxLayout layout = BoxLayout.On(root.rectTransform);
            PopupFrameParts parts = PopupDesign.OrangeFrame(new Box(0f, 0f, 1f, 1f));
            Image shadow = RoundRect("Shadow", root.transform, UiTheme.Of(C.GardenShadow.WithAlpha(0.35f)), _ => parts.InnerRadius * 1.6f);
            Image panel = RoundRect("Panel", root.transform, UiTheme.Of(C.CreamTop.Mix(C.CreamFace, 0.5f)), _ => PopupDesign.OrangePanelRadius(parts));
            Image frame = UiFactory.CreateImage("Frame", root.transform, skin, Color.white);
            frame.type = Image.Type.Sliced;
            frame.raycastTarget = false;
            layout.Add(shadow.rectTransform, b =>
            {
                parts = PopupDesign.OrangeFrame(b);
                return b.Offset(0f, Units(16f)).Inset(Units(12f), Units(4f));
            });
            layout.Add(panel.rectTransform, b => PopupDesign.OrangePanel(b, parts));
            layout.Add(frame.rectTransform, b => b);
            layout.Then(_ =>
            {
                shadow.GetComponent<RoundShape>().Apply();
                panel.GetComponent<RoundShape>().Apply();
                frame.pixelsPerUnitMultiplier = skin.border.y / Mathf.Max(0.01f, parts.CornerY);
            });
            return root;
        }

        /// <summary>
        /// A popup card's surface (spec 005 FR-045, the playtest's <c>Kit.CardFrame</c>): a root that takes the taps on the
        /// card, two soft shadows under it and <see cref="ProceduralSprites.CardFrame"/> filling it, the wooden frame round
        /// the cream panel (<see cref="CardLook.Panel"/>), its corners <see cref="CardLook.Radius"/>.
        /// </summary>
        public static Image CardFrame(string name, Transform parent, bool raycast = true)
        {
            Sprite? skin = NavigationArt.Get(PopupDesign.Frame);
            if(skin != null)
            {
                Image surface = UiFactory.CreateImage(name,parent,skin,Color.white,raycast);surface.type=Image.Type.Sliced;
                BoxLayout.On(surface.rectTransform).Then(b=>surface.pixelsPerUnitMultiplier=skin.border.y/Mathf.Max(.01f,Mathf.Min(Units(95f),b.Height*.13f))); return surface;
            }
            Image root = UiFactory.CreateImage(name, parent, null, Color.clear, raycast);
            BoxLayout layout = BoxLayout.On(root.rectTransform);
            float radius = 0f;
            float share = DesignTokens.Radius.Card;
            Image far = RoundRect("ShadowFar", root.transform, UiTheme.Of(C.GardenShadow.WithAlpha(0.18f)), _ => radius);
            Image near = RoundRect("ShadowNear", root.transform, UiTheme.Of(C.GardenShadow.WithAlpha(0.14f)), _ => radius);
            Image frame = UiFactory.CreateImage("Frame", root.transform, null, Color.white);
            frame.raycastTarget = false;
            layout.Add(far.rectTransform, b =>
            {
                radius = CardLook.Radius(b, Units(1f));
                share = radius / Mathf.Max(1f, b.Width);
                return b.Offset(0f, Units(16f)).Inset(-Units(3f), 0f);
            });
            layout.Add(near.rectTransform, b => b.Offset(0f, Units(7f)));
            layout.Add(frame.rectTransform, b => b);
            layout.Then(_ =>
            {
                far.GetComponent<RoundShape>().Apply();
                near.GetComponent<RoundShape>().Apply();
            });
            PictureFit.On(frame, (pw, ph) => ProceduralSprites.CardFrame(pw, ph, share));
            return root;
        }

        /// <summary>
        /// The jam bottom sheet (frame 10, spec 005 §4.3): parchment that rises from the bottom and settles with a small
        /// bounce (spec 003 FR-018), with a grip, the title in <c>ink.title</c> and the subtitle in <c>ink.brown_soft</c>,
        /// over a light shade that keeps the board visible (spec 001 FR-027).
        /// </summary>
        public static SheetView Sheet(string name, Transform parent, string title, string subtitle, float contentHeight)
        {
            (float w, float h, Insets insets) = ScreenFrame();
            SheetRegions regions = ScreenLayout.Sheet(w, h, insets, contentHeight);
            Box screen = new Box(0f, 0f, w, h);

            // A light shade that takes no taps: the board stays visible and the top bar (Pause) stays usable.
            Image shade = UiFactory.CreateImage(name, parent, null, new Color(UiTheme.PanelShade.r, UiTheme.PanelShade.g, UiTheme.PanelShade.b, 0.3f), raycast: false);
            UiFactory.Stretch(shade.rectTransform);
            Image sheet = Paper("Sheet", shade.transform, 64f, DesignTokens.Garden.FrameWidth, DesignTokens.Garden.FrameDepthCard);
            PlaceBox(sheet.rectTransform, regions.Sheet, screen);
            sheet.gameObject.AddComponent<SheetMotion>();
            Image grip = RoundRect("Grip", sheet.transform, UiTheme.Of(C.ParchmentEdge.Darken(0.12f)));
            PlaceBox(grip.rectTransform, regions.Grip, regions.Sheet);
            TextMeshProUGUI titleLabel = Label("Title", sheet.transform, title, DesignTokens.Type.Title, UiTheme.Of(C.InkTitle), look: TextLook.Plain(C.InkTitle));
            PlaceBox(titleLabel.rectTransform, regions.Title, regions.Sheet);
            TextMeshProUGUI subtitleLabel = Label("Subtitle", sheet.transform, subtitle, DesignTokens.Type.Body, UiTheme.Of(C.InkBrownSoft));
            PlaceBox(subtitleLabel.rectTransform, regions.Subtitle, regions.Sheet);
            RectTransform body = PlaceBox(UiFactory.CreateRect("Body", sheet.transform), regions.Body, regions.Sheet);
            return new SheetView(shade.gameObject, sheet.rectTransform, titleLabel, subtitleLabel, body, regions);
        }

        /// <summary>
        /// A list row (Store, Leaderboard, Settings; spec 005 §3.5, the playtest's <c>Kit.Row</c>): since the owner's mockup
        /// of 2026-10-08 (FR-045) a cream slab raised like the buttons' faces without their plate (<see cref="RaisedRow"/>);
        /// the player's own row is the same slab in <see cref="GardenLook.RowYou"/>'s green tint (FR-047). Children go into
        /// the returned root.
        /// </summary>
        public static Image Row(string name, Transform parent, bool highlighted)
        {
            Image root = UiFactory.CreateImage(name, parent, null, Color.clear);
            BoxLayout layout = BoxLayout.On(root.rectTransform);
            RaisedRow(layout, root.transform, set: highlighted ? GardenLook.RowYou : null);
            if (highlighted)
            {
                // The references' green rim round the player's own row (the playtest's Kit.YouRimShare).
                Image rim = RoundRing("Rim", root.transform, UiTheme.Of(GardenLook.Green.Face), b => b.Height * DesignTokens.Radius.Row, b => b.Height * YouRimShare);
                layout.Add(rim.rectTransform, b => b);
            }

            return root;
        }

        /// <summary>
        /// A slab raised like a button's face without its plate (spec 005 FR-045, FR-047, the playtest's
        /// <c>Kit.RaisedRow</c>: the rows, the pills, the cards' bodies, the stats): a soft shadow and
        /// <see cref="ProceduralSprites.RaisedRow(int, int, float, ColorSet)"/> in <paramref name="set"/> (the light, even
        /// <see cref="GardenLook.RowCream"/> by default) filling <paramref name="box"/> of the layout's rect (all of it by
        /// default), its corners <c>radius.row</c> of its height (<paramref name="radiusShare"/>; 0.5 for the pills).
        /// </summary>
        public static Image RaisedRow(BoxLayout layout, Transform parent, float? radiusShare = null, ColorSet? set = null, Func<Box, Box>? box = null)
        {
            float share = Mathf.Min(0.5f, radiusShare ?? DesignTokens.Radius.Row);
            ColorSet colors = set ?? GardenLook.RowCream;
            Func<Box, Box> at = box ?? (b => b);
            SoftShadow(layout, at, b => b.Height * share, 0.16f, 0.05f);
            Image slab = UiFactory.CreateImage("Slab", parent, null, Color.white);
            slab.raycastTarget = false;
            PictureFit.On(slab, (w, h) => ProceduralSprites.RaisedRow(w, h, share, colors));
            layout.Add(slab.rectTransform, at);
            return slab;
        }

        /// <summary>The green rim round the player's own row, as a share of its height (the playtest's <c>Kit.YouRimShare</c>).</summary>
        public const float YouRimShare = 0.045f;

        /// <summary>A raised row's front side under its top, as a share of its height (the playtest's <c>Kit.RaisedRowSide</c>).</summary>
        public const float RaisedRowSide = 0.06f;

        /// <summary>
        /// A tile in a thin wooden rim (spec 005 FR-047, the playtest's <c>Kit.FramedTile</c>; the profile's stats and
        /// achievements, the outfit cards, the Collection's frames): a soft shadow, the buttons' plate with its border
        /// <see cref="GardenLook.TileRimShare"/> of the shorter side and the face raised on it in <paramref name="set"/> (the
        /// rows' light cream by default), its corners <paramref name="radiusShare"/> of the shorter side, filling
        /// <paramref name="box"/> of the layout's rect (all of it by default). The face's top is <see cref="CardLook.TileTop"/>.
        /// </summary>
        public static Image FramedTile(BoxLayout layout, Transform parent, float radiusShare, Func<Box, Box>? box = null, ColorSet? set = null, bool shadow = true)
        {
            ColorSet colors = set ?? GardenLook.RowCream;
            Func<Box, Box> at = box ?? (b => b);
            if(shadow) SoftShadow(layout, at, b => Mathf.Min(b.Width, b.Height) * radiusShare, 0.2f, 0.05f);
            Image plate = UiFactory.CreateImage("Plate", parent, null, Color.white);
            plate.raycastTarget = false;
            PictureFit.On(plate, (w, h) => ProceduralSprites.TilePlate(w, h, radiusShare));
            layout.Add(plate.rectTransform, at);
            Image face = UiFactory.CreateImage("Face", parent, null, Color.white);
            face.raycastTarget = false;
            PictureFit.On(face, (w, h) => ProceduralSprites.ButtonFace(colors, w, h, radiusShare, false));
            layout.Add(face.rectTransform, b => UiRaster.RaisedFaceBox(at(b), GardenLook.TileRimShare));
            return face;
        }

        /// <summary>A framed tile as an element (<see cref="FramedTile(BoxLayout, Transform, float, Func{Box, Box}?, ColorSet?, bool)"/> filling a clear root); children go into the returned root, after the tile.</summary>
        public static Image Tile(string name, Transform parent, float radiusShare, bool raycast = false)
        {
            Image root = UiFactory.CreateImage(name, parent, null, Color.clear, raycast);
            FramedTile(BoxLayout.On(root.rectTransform), root.transform, radiusShare);
            return root;
        }

        /// <summary>
        /// The owner's flowers (pictures.md D6) for a corner (spec 005 FR-047, the playtest's <c>Kit.CornerFlowers</c>;
        /// place it on <see cref="CardLook.CornerBox"/>): mirrored on the right corners, turned upside down on the bottom
        /// ones; the drawn cluster while the picture is missing. Never a touch target, hidden with the decoration switch.
        /// </summary>
        public static Image CornerFlowers(string name, Transform parent, Corner corner)
        {
            Image image = UiFactory.CreateImage(name, parent, null, Color.white);
            image.raycastTarget = false;
            bool mirror = CardLook.Mirrored(corner);
            bool turn = CardLook.Turned(corner);
            Sprite? picture = OwnerArt.Decor(OwnerPictures.Flowers);
            if (picture != null)
            {
                OwnerArt.Show(image, picture, mirror, turn);
            }
            else
            {
                PictureFit.On(image, (w, h) => ProceduralSprites.FlowerCluster(mirror, Mathf.Min(w, h)), square: true);
                image.rectTransform.localScale = new Vector3(1f, turn ? -1f : 1f, 1f);
            }

            image.gameObject.SetActive(DesignTokens.Garden.Decorations);
            return image;
        }

        /// <summary>The four flowers over a page's frame corners (spec 005 FR-047), in <see cref="CardLook.PageFlowers"/>'s order; place them with <see cref="PlacePageFlowers"/>.</summary>
        public static Image[] PageFlowers(Transform parent) => new[]
        {
            CornerFlowers("FlowersTopLeft", parent, Corner.TopLeft),
            CornerFlowers("FlowersTopRight", parent, Corner.TopRight),
            CornerFlowers("FlowersBottomLeft", parent, Corner.BottomLeft),
            CornerFlowers("FlowersBottomRight", parent, Corner.BottomRight),
        };

        /// <summary>Places a page's flowers (<see cref="PageFlowers"/>) on its <paramref name="panel"/> in screen pixels, the bottom ones at <paramref name="bottom"/>.</summary>
        public static void PlacePageFlowers(Image[] flowers, Box panel, float bottom)
        {
            (float w, float h, Insets _) = ScreenFrame();
            IReadOnlyList<(Corner Corner, Box Box)> boxes = CardLook.PageFlowers(panel, bottom, DesignTokens.ScaleFor(w, h));
            for (int i = 0; i < flowers.Length && i < boxes.Count; i++)
            {
                PlaceScreen(flowers[i].rectTransform, boxes[i].Box);
            }
        }

        /// <summary>
        /// A raised slab as an element (spec 005 FR-047: the profile's stats and achievement tiles, the name card, the
        /// teaser pill; the playtest's <c>Kit.RaisedRow</c> where it had a well or parchment): a clear root holding
        /// <see cref="RaisedRow"/>, its corners <paramref name="radiusShare"/> of its height. Children go into the returned
        /// root, after the slab.
        /// </summary>
        public static Image Slab(string name, Transform parent, float? radiusShare = null, ColorSet? set = null, bool raycast = false)
        {
            Image root = UiFactory.CreateImage(name, parent, null, Color.clear, raycast);
            RaisedRow(BoxLayout.On(root.rectTransform), root.transform, radiusShare, set);
            return root;
        }

        /// <summary>
        /// A sunk well (spec 005 §3.5: the jam's slot row, unselected tabs, toggle tracks, empty plates): <paramref name="fill"/>
        /// with a shadow along its top (45% of its height, at most 40 units) and a <c>parchment.edge</c> outline. The
        /// returned image is the fill; children go into it.
        /// </summary>
        public static Image Well(string name, Transform parent, Color fill, float? radiusUnits = null, bool raycast = false)
        {
            Func<Box, float>? radius = radiusUnits.HasValue ? b => Units(radiusUnits.Value) : (Func<Box, float>?)null;
            Image root = RoundRect(name, parent, fill, radius, raycast);
            BoxLayout layout = BoxLayout.On(root.rectTransform);
            Image shadow = RoundRect("Shadow", root.transform, Color.white, radius);
            Gradient(shadow, UiTheme.Of(C.GardenShadow.WithAlpha(0.16f)), UiTheme.Of(C.GardenShadow.WithAlpha(0f)));
            Image outline = RoundRing("Line", root.transform, UiTheme.Of(C.ParchmentEdge.Darken(0.08f)), radius, _ => Units(DesignTokens.Garden.OutlineWidth));
            layout.Add(shadow.rectTransform, b => b);
            layout.Add(outline.rectTransform, b => b);
            layout.Then(b => shadow.GetComponent<VerticalGradient>().Stop = Mathf.Clamp01(Mathf.Min(b.Height * 0.45f, Units(40f)) / Mathf.Max(1f, b.Height)));
            return root;
        }

        /// <summary>A sunk well in <c>parchment.well</c> (the reference's inset rows).</summary>
        public static Image Well(string name, Transform parent, float? radiusUnits = null, bool raycast = false) =>
            Well(name, parent, UiTheme.Of(C.ParchmentWell), radiusUnits, raycast);

        /// <summary>
        /// Shared cream segmented navigation (Shop, Wardrobe filters, profile editor).
        /// The selected segment has a generated green face and white text; inactive labels sit directly on the cream bar.
        /// </summary>
        public static TabsView Tabs(string name, Transform parent, string[] labels, Action<int> onSelect, string[]? keys = null)
        {
            RectTransform root = UiFactory.Stretch(UiFactory.CreateRect(name, parent));
            var view = root.gameObject.AddComponent<TabsView>();
            RectTransform cream=NavigationBar("CreamBar",root,labels.Length);
            BoxLayout layout=BoxLayout.On(root).Add(cream,b=>b);
            for(int i=0;i<labels.Length;i++)
            {
                int index=i;
                RectTransform cell=UiFactory.CreateRect("Tab"+i,root);
                layout.Add(cell,b=>NavigationSkin.Segment(b,index,labels.Length));
                string icon=NavigationSkin.Icon(keys != null ? keys[i] : labels[i]);
                GardenButton on=NavigationButton("On",cell,index,true);
                UiFactory.Stretch((RectTransform)on.transform); NavigationTabContent(on,labels[i],icon,true); Clickable(on,()=>onSelect(index));
                GardenButton off=NavigationButton("Off",cell,index,false);
                UiFactory.Stretch((RectTransform)off.transform); NavigationTabContent(off,labels[i],icon,false); Clickable(off,()=>onSelect(index));
                view.Add(on.gameObject,off.gameObject);
            }
            return view;
        }

        /// <summary>
        /// A switch (Settings; FR-016, spec 005 §4.3; since FR-048 the owner's mockup's volumetric toggles, the playtest's
        /// <c>Kit.Toggle</c>): the track pressed into the row (<see cref="ProceduralSprites.ToggleTrack"/>: on, green with a
        /// faint check in its left end, so the state never rests on the hue alone; off, deeper wood with a faint leaf in its
        /// right end) and a round cream button (<see cref="ProceduralSprites.ToggleKnob"/>, <see cref="UiRaster.KnobShare"/>
        /// of the track's height, a soft shadow under it) in the track's right end when on, its left end when off.
        /// </summary>
        public static ToggleView Toggle(string name, Transform parent, Action onClick)
        {
            Image track = UiFactory.CreateImage(name, parent, null, Color.clear, raycast: true);
            var view = track.gameObject.AddComponent<ToggleView>();
            Image off = UiFactory.CreateImage("Off", track.transform, null, Color.white);
            off.raycastTarget = false;
            PictureFit.On(off, (w, h) => ProceduralSprites.ToggleTrack(w, h, false));
            UiFactory.Stretch(off.rectTransform);
            Image on = UiFactory.CreateImage("On", track.transform, null, Color.white);
            on.raycastTarget = false;
            PictureFit.On(on, (w, h) => ProceduralSprites.ToggleTrack(w, h, true));
            UiFactory.Stretch(on.rectTransform);

            RectTransform knob = UiFactory.CreateRect("Knob", track.transform);
            BoxLayout knobLayout = BoxLayout.On(knob);
            SoftShadow(knobLayout, b => b, b => b.Width / 2f, 0.3f, 0.07f);
            Image ball = UiFactory.CreateImage("Ball", knob, null, Color.white);
            ball.raycastTarget = false;
            PictureFit.On(ball, (w, h) => ProceduralSprites.ToggleKnob(Mathf.Min(w, h)), square: true);
            UiFactory.Stretch(ball.rectTransform);
            view.Init(on.gameObject, off.gameObject, knob);
            var button = track.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.targetGraphic = track;
            button.onClick.AddListener(() =>
            {
                GameFeedback.Current?.Play(SoundCue.Click);
                onClick();
            });
            return view;
        }

        /// <summary>A reward item of the milestone card and the jam sheet: an icon over an amount ("+200", "×2").</summary>
        public static void IconWithAmount(Transform parent, string name, Sprite icon, Color iconColor, string amount, bool petal)
        {
            RectTransform root = UiFactory.Stretch(UiFactory.CreateRect(name, parent));
            Image image = UiFactory.CreateImage("Icon", root, icon, iconColor);
            image.preserveAspect = true;
            UiFactory.Place(image.rectTransform, 0.15f, 0.36f, 0.85f, 1f);
            TextMeshProUGUI text = Label("Amount", root, amount, DesignTokens.Type.Count, UiTheme.Of(C.InkBrown), look: TextLook.Plain(C.InkBrown));
            UiFactory.Place(text.rectTransform, petal ? 0f : 0.05f, 0f, petal ? 0.78f : 0.95f, 0.34f);
            if (petal)
            {
                Image symbol = PetalIcon("Petal", root);
                UiFactory.Place(symbol.rectTransform, 0.78f, 0.04f, 0.98f, 0.3f);
            }
        }

        /// <summary>"+35" followed by the Petal symbol, for costs and rewards.</summary>
        public static string PetalAmount(long amount, bool plus) =>
            plus ? NumberText.Plus(amount) : NumberText.Group(amount);

        internal static string Invariant(int value) => value.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>A popup card built by <see cref="UiKit.Card"/>.</summary>
    public sealed class CardView
    {
        public CardView(GameObject root, RectTransform card, TextMeshProUGUI title, RectTransform body, CardRegions regions)
        {
            Root = root;
            CardRect = card;
            Title = title;
            Body = body;
            Regions = regions;
        }

        /// <summary>The dimmed backdrop holding the card: show or hide this.</summary>
        public GameObject Root { get; }

        public RectTransform CardRect { get; }

        public TextMeshProUGUI Title { get; }

        public RectTransform Body { get; }

        public CardRegions Regions { get; }
    }

    /// <summary>A bottom sheet built by <see cref="UiKit.Sheet"/>.</summary>
    public sealed class SheetView
    {
        public SheetView(GameObject root, RectTransform sheet, TextMeshProUGUI title, TextMeshProUGUI subtitle, RectTransform body, SheetRegions regions)
        {
            Root = root;
            SheetRect = sheet;
            Title = title;
            Subtitle = subtitle;
            Body = body;
            Regions = regions;
        }

        public GameObject Root { get; }

        public RectTransform SheetRect { get; }

        public TextMeshProUGUI Title { get; }

        public TextMeshProUGUI Subtitle { get; }

        public RectTransform Body { get; }

        public SheetRegions Regions { get; }
    }

    /// <summary>The Petals balance pill (<see cref="UiKit.PetalsPill"/>).</summary>
    public sealed class PetalsPill : MonoBehaviour
    {
        public TextMeshProUGUI Balance { get; set; } = null!;

        public GameObject Plus { get; set; } = null!;

        /// <summary>Lays the pill out again (the balance takes the room of a hidden "+").</summary>
        internal Action? Relayout { get; set; }

        /// <summary>Where the pill sits in the element's box when it is shorter (<see cref="PetalsPillParts.Fit"/>): 1 at the right.</summary>
        internal float Align { get; set; } = 1f;

        private long _shown = -1;
        private CountUp? _count;
        private PetalsPillParts? _parts;
        private Box _partsBox;
        private string? _partsText;
        private bool _partsPlus;

        /// <summary>
        /// The pill's parts in the element's box <paramref name="box"/>, measured on the balance as it reads (and on its
        /// digits as zeros, so a counting balance keeps its pill); kept while the box, the text and the "+" stay the same.
        /// </summary>
        internal PetalsPillParts Parts(Box box)
        {
            bool plus = Plus != null && Plus.activeSelf;
            string text = Balance != null ? Balance.text : string.Empty;
            if (_parts != null && plus == _partsPlus && text == _partsText && Same(box, _partsBox))
            {
                return _parts;
            }

            float size = box.Height * PetalsPillParts.AmountShare;
            float measured = Balance != null && text.Length > 0
                ? Mathf.Max(KitText.Measure(Balance, size, PetalsPillParts.WidthText(text)), KitText.Measure(Balance, size))
                : 0f;
            PetalsPillParts parts = PetalsPillParts.Fit(box, measured, plus, Align);

            // Not kept before the text engine can measure, so the pill fits as soon as it can.
            _parts = measured > 0f ? parts : null;
            _partsBox = box;
            _partsText = text;
            _partsPlus = plus;
            return parts;
        }

        private static bool Same(Box a, Box b) =>
            Mathf.Abs(a.Left - b.Left) < 0.01f && Mathf.Abs(a.Top - b.Top) < 0.01f && Mathf.Abs(a.Right - b.Right) < 0.01f && Mathf.Abs(a.Bottom - b.Bottom) < 0.01f;

        /// <summary>Shows the balance; a rise counts up from the old balance (spec 003 FR-020).</summary>
        public void Show(long petals, bool storeUnlocked)
        {
            if (_shown >= 0 && petals > _shown)
            {
                _count ??= CountUp.On(Balance, NumberText.Group);
                _count.Run(_shown, petals);
            }
            else
            {
                Balance.text = NumberText.Group(petals);
            }

            _shown = petals;
            if (Plus.activeSelf != storeUnlocked)
            {
                Plus.SetActive(storeUnlocked);
            }

            // The pill takes a tap only while its "+" shows (the Store is unlocked).
            Button? button = GetComponent<Button>();
            if (button != null)
            {
                button.interactable = storeUnlocked;
            }

            // The pill fits the new balance (and the "+" shown or hidden) now, not only when the text next changes.
            Relayout?.Invoke();
        }
    }

    /// <summary>Keeps a sliced circle sprite fully rounded at the rect's height (a pill).</summary>
    public sealed class PillShape : MonoBehaviour
    {
        private void OnEnable() => Apply();

        private void OnRectTransformDimensionsChange() => Apply();

        private void Apply()
        {
            var image = GetComponent<Image>();
            RectTransform rect = (RectTransform)transform;
            if (image != null && rect.rect.height > 0f)
            {
                image.pixelsPerUnitMultiplier = 32f / (rect.rect.height / 2f);
            }
        }
    }

    /// <summary>
    /// The press of elements that are not garden buttons (pods, tiles; spec 003 FR-017): a squash while the finger is
    /// down, then a spring back with one overshoot, on unscaled time so 2× never changes it.
    /// </summary>
    public sealed class PressMotion : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        private bool _down;
        private float _releasedAt = -10f;

        /// <summary>Tiles squash a little more (contracts/booster-tile.md).</summary>
        public bool Tile { get; set; }

        /// <summary>Whether the finger is down on the element (pods sink their frame, spec 005 §3.7).</summary>
        public bool Down => _down;

        public void OnPointerDown(PointerEventData e) => _down = true;

        public void OnPointerUp(PointerEventData e) => Release();

        public void OnPointerExit(PointerEventData e) => Release();

        private void Release()
        {
            if (_down)
            {
                _down = false;
                _releasedAt = Time.unscaledTime;
            }
        }

        private float _applied = float.NaN;

        private void Update()
        {
            // Only touch the transform when the press changes, so idle elements never dirty the canvas (FR-027).
            float depth = GardenLook.PressDepth(_down, Time.unscaledTime - _releasedAt);
            if (depth == _applied)
            {
                return;
            }

            _applied = depth;
            (float sx, float sy) = GardenLook.Squash(depth, Tile);
            transform.localScale = new Vector3(sx, sy, 1f);
        }
    }

    /// <summary>
    /// A garden element built by <see cref="UiKit.Garden"/>, <see cref="UiKit.PrimaryButton"/>,
    /// <see cref="UiKit.IconFace"/> and the jam choices (spec 003 FR-006, FR-007, FR-012, FR-017, FR-019; spec 005 §3.3):
    /// <list type="bullet">
    /// <item><description>the press: the face sinks into its lip at once, darkens by 8% and the body squashes about its
    /// bottom center; on release it springs back with one overshoot; the click is never delayed;</description></item>
    /// <item><description>the breath of the one waiting button (<see cref="Breathe"/>);</description></item>
    /// <item><description>the disabled look of a button that is not interactable: greyed (the same shapes, no color, no
    /// sheen, no press) or faded to 55% (<see cref="FadeWhenDisabled"/>, the cream secondary button).</description></item>
    /// </list>
    /// Everything runs on unscaled time, so the 2× setting never changes it (FR-021). The level sign uses it only to take
    /// a Super Hard color (<see cref="SetColors"/>).
    /// </summary>
    public sealed class GardenButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        private readonly List<(TextMeshProUGUI Label, TypeStyle Style, Func<ColorSet, TextLook>? Look)> _labels = new List<(TextMeshProUGUI, TypeStyle, Func<ColorSet, TextLook>?)>();
        private readonly List<(Graphic Graphic, Func<ColorSet, float, (Rgba Top, Rgba Bottom)> Colors)> _extras = new List<(Graphic, Func<ColorSet, float, (Rgba, Rgba)>)>();
        private Image? _line;
        private Image? _lip;
        private Action<ColorSet>? _showFace;
        private ColorSet? _faceSet;
        private RectTransform? _topBox;
        private CanvasGroup? _sheen;
        private CanvasGroup? _fade;
        private BoxLayout? _topLayout;
        private RectTransform _content = null!;
        private WoodSignView? _sign;
        private float _lineWidth;
        private float _lipHeight;
        private float _travel;
        private bool _down;
        private float _releasedAt = -10f;
        private bool? _shownEnabled;
        private ColorSet? _labelSet;
        private float _appliedDark = -1f;
        private float _appliedDepth = float.NaN;
        private float _appliedBreath = float.NaN;
        private float _appliedShift = float.NaN;

        /// <summary>The element's color set.</summary>
        public ColorSet Set { get; private set; } = GardenLook.Green;

        /// <summary>The face's top part (the button's target graphic).</summary>
        public Image Top { get; private set; } = null!;

        /// <summary>
        /// Where labels and glyphs go: the face above its lip (inside the cushion's rim on icon faces), drawn over the face's
        /// outline and moving with the press.
        /// </summary>
        public RectTransform Content => _content;

        /// <summary>The element's body: everything but the root; the press squashes it about its bottom center.</summary>
        public RectTransform Body { get; private set; } = null!;

        /// <summary>The button this element is, if any (greys out when not interactable).</summary>
        public Button? Button { get; set; }

        /// <summary>Whether this is the screen's one waiting button, breathing gently (FR-019).</summary>
        public bool Breathe { get; set; }

        /// <summary>Booster tiles squash a little more (contracts/booster-tile.md "States").</summary>
        public bool TileSquash { get; set; }

        /// <summary>Whether a disabled element takes the greyed set (the default) or keeps its colors.</summary>
        public bool GreyWhenDisabled { get; set; } = true;

        /// <summary>Whether a disabled element fades to 55% (the cream secondary button, the jam choices).</summary>
        public bool FadeWhenDisabled { get; set; }

        /// <summary>The face's corner radius in canvas units (very large for pills).</summary>
        public float FaceRadius { get; private set; } = float.MaxValue;

        /// <summary>The face's outline width in canvas units.</summary>
        public float LineWidth => _lineWidth;

        /// <summary>The cushion's rim of an icon face (9% of its shorter side), in canvas units.</summary>
        public float Rim { get; private set; }

        /// <summary>The shorter side of an icon face's box in canvas units (glyph sizes are shares of it).</summary>
        public float IconSide { get; private set; }

        /// <summary>The top gradient for a set and a press darkening (the cream cushion is deeper toward its edge).</summary>
        internal Func<ColorSet, float, (Rgba Top, Rgba Bottom)> TopColors { get; set; } = (s, d) => (s.Top.Darken(d), s.Face.Darken(d));

        /// <summary>Raised after the element takes its colors: the shown set and whether it is enabled (grey icons).</summary>
        public event Action<ColorSet, bool>? Recolored;

        internal void Attach(ColorSet set, RectTransform body)
        {
            Set = set;
            Body = body;
            _content = body;
        }

        /// <summary>
        /// The raised face as one picture (spec 005 FR-044, <see cref="UiKit.IconFace"/> with a rim): the top box moves with
        /// the press as a drawn face's top does, and <paramref name="show"/> pictures the face in the shown set (greyed when
        /// disabled); no line, lip or press darkening, as the playtest's <c>Kit.RimmedIconFace</c>.
        /// </summary>
        internal void BuildPictureFace(RectTransform topBox, Image top, RectTransform content, BoxLayout topLayout, Action<ColorSet> show)
        {
            _topBox = topBox;
            Top = top;
            _content = content;
            _topLayout = topLayout;
            _showFace = show;
            Recolor(true, 0f);
        }

        internal void BuildFace(Image line, Image lip, RectTransform topBox, Image top, CanvasGroup? sheen, RectTransform content, BoxLayout topLayout)
        {
            _line = line;
            _lip = lip;
            _topBox = topBox;
            Top = top;
            _sheen = sheen;
            _content = content;
            _topLayout = topLayout;
            Recolor(true, 0f);
        }

        /// <summary>The level sign as a garden element: its letters take the Super Hard color (<see cref="UiKit.LevelPill"/>).</summary>
        internal void AttachSign(WoodSignView sign)
        {
            _sign = sign;
            Body = (RectTransform)sign.transform;
            _content = Body;
            Top = sign.Plank;
            Recolor(true, 0f);
        }

        /// <summary>A gradient part of the face recolored with the set and the press (domes, gloss, the colored cushion).</summary>
        internal void AddExtra(Graphic graphic, Func<ColorSet, float, (Rgba Top, Rgba Bottom)> colors)
        {
            _extras.Add((graphic, colors));
            (Rgba top, Rgba bottom) = colors(Set, 0f);
            UiKit.Gradient(graphic, UiTheme.Of(top), UiTheme.Of(bottom));
        }

        /// <summary>
        /// The face's geometry in canvas units, from its box (the layouts call it): the outline width, the lip, how far the
        /// face sinks when pressed, the corner radius, and for icon faces the cushion's rim and the box's shorter side.
        /// </summary>
        public void SetGeometry(float line, float lip, float travel, float radius, float rim = 0f, float iconSide = 0f)
        {
            _lineWidth = line;
            _lipHeight = lip;
            _travel = travel;
            FaceRadius = radius;
            Rim = rim;
            IconSide = iconSide;
            _appliedShift = float.NaN;
            ApplyGeometry(CurrentShift());
            if (_line != null)
            {
                foreach (Graphic graphic in new Graphic[] { _line, _lip!, Top })
                {
                    RoundShape shape = graphic.GetComponent<RoundShape>();
                    if (shape != null)
                    {
                        shape.Apply();
                    }
                }
            }

            _topLayout?.Apply();
        }

        /// <summary>A label in the element's look, recolored with it (by default <see cref="GardenLook.LabelOn"/>).</summary>
        public void Track(TextMeshProUGUI label, TypeStyle style) => Track(label, style, null);

        /// <summary>A label in a look of the element's shown set (the primary button's <see cref="TextLook.OnGloss"/>).</summary>
        public void Track(TextMeshProUGUI label, TypeStyle style, Func<ColorSet, TextLook>? look)
        {
            _labels.Add((label, style, look));
            _labelSet = null;
            _shownEnabled = null;
        }

        /// <summary>Gives the element another color set (the level sign on Super Hard, the HARD badge, tabs).</summary>
        public void SetColors(ColorSet set)
        {
            Set = set;
            _shownEnabled = null;
            _labelSet = null;
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (Interactable && _sign == null)
            {
                _down = true;
            }
        }

        public void OnPointerUp(PointerEventData e) => Release();

        public void OnPointerExit(PointerEventData e) => Release();

        private bool Interactable => Button == null || Button.interactable;

        private void Release()
        {
            if (_down)
            {
                _down = false;
                _releasedAt = Time.unscaledTime;
            }
        }

        private float CurrentShift()
        {
            float depth = float.IsNaN(_appliedDepth) ? 0f : _appliedDepth;
            return _travel * Mathf.Clamp(depth, -0.25f, 1f);
        }

        private void Recolor(bool enabled, float dark)
        {
            if (_sign != null)
            {
                bool super = ReferenceEquals(Set, GardenLook.Lilac) || ReferenceEquals(Set, GardenLook.Purple);
                // badge.super_hard darkened 0.35 keeps its contrast on the pale wood (the playtest's Kit.LevelPill).
                _sign.SetLetters(super ? DesignTokens.Colors.BadgeSuperHard.Darken(0.35f) : DesignTokens.Colors.InkBrown);
                _shownEnabled = enabled;
                _appliedDark = dark;
                return;
            }

            ColorSet shown = enabled || !GreyWhenDisabled ? Set : Set.Disabled();
            if (_line != null && _lip != null)
            {
                _line.color = UiTheme.Of(shown.Line);
                _lip.color = UiTheme.Of(shown.Lip.Darken(dark));
                (Rgba top, Rgba bottom) = TopColors(shown, dark);
                UiKit.Gradient(Top, UiTheme.Of(top), UiTheme.Of(bottom));
            }

            if (_showFace != null && !ReferenceEquals(_faceSet, shown))
            {
                _faceSet = shown;
                _showFace(shown);
            }

            foreach ((Graphic graphic, Func<ColorSet, float, (Rgba Top, Rgba Bottom)> colors) in _extras)
            {
                (Rgba top, Rgba bottom) = colors(shown, dark);
                UiKit.Gradient(graphic, UiTheme.Of(top), UiTheme.Of(bottom));
            }

            if (_sheen != null)
            {
                _sheen.gameObject.SetActive(enabled);
                _sheen.alpha = Mathf.Max(0f, 1f - (dark * 4f));
            }

            if (!ReferenceEquals(_labelSet, shown))
            {
                foreach ((TextMeshProUGUI label, TypeStyle style, Func<ColorSet, TextLook>? look) in _labels)
                {
                    UiKit.ApplyLook(label, style, look != null ? look(shown) : GardenLook.LabelOn(shown));
                }

                _labelSet = shown;
            }

            // The fade group is made the first time a fading element is disabled; others never need one.
            if (_fade == null && FadeWhenDisabled && !enabled)
            {
                _fade = gameObject.AddComponent<CanvasGroup>();
            }

            if (_fade != null)
            {
                _fade.alpha = !enabled && FadeWhenDisabled ? 0.55f : 1f;
            }

            bool wasEnabled = _shownEnabled ?? !enabled;
            _shownEnabled = enabled;
            _appliedDark = dark;
            if (wasEnabled != enabled || dark == 0f)
            {
                Recolored?.Invoke(shown, enabled);
            }
        }

        private void ApplyGeometry(float shift)
        {
            if (_topBox == null)
            {
                return;
            }

            // The playtest's Kit.Face: the lip fills the face from max(0, shift) down, the top sits `shift` lower and `lip`
            // short of the bottom, and the outline goes around both (from the top's top edge down). A picture face has
            // only the top (its picture reaching down over the lip).
            if (_line != null && _lip != null)
            {
                _line.rectTransform.offsetMin = Vector2.zero;
                _line.rectTransform.offsetMax = new Vector2(0f, -shift);
                _lip.rectTransform.offsetMin = Vector2.zero;
                _lip.rectTransform.offsetMax = new Vector2(0f, -Mathf.Max(0f, shift));
            }

            _topBox.offsetMin = new Vector2(0f, _lipHeight - shift);
            _topBox.offsetMax = new Vector2(0f, -shift);
            _content.offsetMin = new Vector2(Rim, _lipHeight - shift + Rim);
            _content.offsetMax = new Vector2(-Rim, -shift - Rim);
            _appliedShift = shift;
        }

        private void Update()
        {
            bool enabled = Interactable;
            if (_sign != null)
            {
                if (_shownEnabled != enabled)
                {
                    Recolor(enabled, 0f);
                }

                return;
            }

            float depth = enabled ? GardenLook.PressDepth(_down, Time.unscaledTime - _releasedAt) : 0f;
            float dark = 0.08f * Mathf.Clamp01(depth);
            if (_shownEnabled != enabled || dark != _appliedDark)
            {
                Recolor(enabled, dark);
            }

            float breath = Breathe && enabled && depth == 0f ? GardenLook.Breathe(Time.unscaledTime) : 1f;

            // Only touch the rects when the press or the breath changes, so idle buttons never dirty the canvas (FR-027).
            if (depth == _appliedDepth && breath == _appliedBreath && !float.IsNaN(_appliedShift))
            {
                return;
            }

            _appliedDepth = depth;
            _appliedBreath = breath;
            ApplyGeometry(_travel * Mathf.Clamp(depth, -0.25f, 1f));
            (float sx, float sy) = GardenLook.Squash(depth, TileSquash);
            Body.localScale = new Vector3(sx, sy, 1f);
            transform.localScale = new Vector3(breath, breath, 1f);
        }
    }

    /// <summary>
    /// A vertical two-color gradient over a graphic's mesh (plates, faces, paper; spec 003 FR-007): <see cref="Top"/> at
    /// the top edge to <see cref="Bottom"/> at <see cref="Stop"/> of the height from the top (1: the bottom edge), then flat.
    /// </summary>
    public sealed class VerticalGradient : BaseMeshEffect
    {
        public Color Top { get; set; } = Color.white;

        public Color Bottom { get; set; } = Color.white;

        /// <summary>Where the gradient reaches <see cref="Bottom"/>, as a share of the height from the top (inner shadows).</summary>
        public float Stop { get; set; } = 1f;

        public override void ModifyMesh(VertexHelper vh)
        {
            int count = vh.currentVertCount;
            if (count == 0)
            {
                return;
            }

            var vertex = new UIVertex();
            float min = float.MaxValue;
            float max = float.MinValue;
            for (int i = 0; i < count; i++)
            {
                vh.PopulateUIVertex(ref vertex, i);
                min = Mathf.Min(min, vertex.position.y);
                max = Mathf.Max(max, vertex.position.y);
            }

            float height = Mathf.Max(0.0001f, max - min);
            float stop = Mathf.Max(0.0001f, Stop);
            for (int i = 0; i < count; i++)
            {
                vh.PopulateUIVertex(ref vertex, i);
                float fromTop = (max - vertex.position.y) / height;
                vertex.color = Color.Lerp(Top, Bottom, Mathf.Clamp01(fromTop / stop));
                vh.SetUIVertex(vertex, i);
            }
        }
    }

    /// <summary>Lays the decoration over a main button's corners from the button's height (spec 003 FR-011a).</summary>
    public sealed class DecorationLayout : MonoBehaviour
    {
        public RectTransform TopLeft { get; set; } = null!;

        public RectTransform BottomRight { get; set; } = null!;

        private void OnEnable() => Apply();

        private void OnRectTransformDimensionsChange() => Apply();

        private void Apply()
        {
            if (TopLeft == null || BottomRight == null)
            {
                return;
            }

            Rect rect = ((RectTransform)transform).rect;
            (Box topLeft, Box bottomRight) = GardenLook.DecorationBoxes(new Box(0f, 0f, rect.width, rect.height));
            BoxLayout.Place(TopLeft, topLeft);
            BoxLayout.Place(BottomRight, bottomRight);
        }
    }

    /// <summary>Keeps a rect square at its height, centered where its anchors put it (older callers).</summary>
    public sealed class SquareInParent : MonoBehaviour
    {
        private void OnEnable() => Apply();

        private void OnRectTransformDimensionsChange() => Apply();

        private void Apply()
        {
            var rect = (RectTransform)transform;
            float h = rect.rect.height;
            float w = rect.rect.width;
            if (h > 0f && w > h)
            {
                float trim = (w - h) / 2f;
                rect.offsetMin = new Vector2(trim, rect.offsetMin.y);
                rect.offsetMax = new Vector2(-trim, rect.offsetMax.y);
            }
        }
    }

    /// <summary>Tabs built by <see cref="UiKit.Tabs"/>: switches the green selected face and each segment's label colors.</summary>
    public sealed class TabsView : MonoBehaviour
    {
        private readonly List<(GameObject On, GameObject Off)> _tabs = new List<(GameObject, GameObject)>();

        public void Add(GameObject on, GameObject off) => _tabs.Add((on, off));

        public void Select(int index)
        {
            for (int i = 0; i < _tabs.Count; i++)
            {
                _tabs[i].On.SetActive(i == index);
                _tabs[i].Off.SetActive(i != index);
            }
        }
    }

    /// <summary>A switch built by <see cref="UiKit.Toggle"/>: the green track and the knob at the right end when on.</summary>
    public sealed class ToggleView : MonoBehaviour
    {
        private GameObject _on = null!;
        private GameObject _off = null!;
        private bool _state;

        public void Init(GameObject on, GameObject off, RectTransform knob)
        {
            _on = on;
            _off = off;
            BoxLayout.On((RectTransform)transform).Add(knob, Knob);
            Show(false);
        }

        public void Show(bool on)
        {
            _state = on;
            _on.SetActive(on);
            _off.SetActive(!on);
            BoxLayout.On((RectTransform)transform).Apply();
        }

        /// <summary>The knob: a square <see cref="UiRaster.KnobShare"/> of the track's height in its round end (the playtest's <c>Kit.Toggle</c>).</summary>
        private Box Knob(Box track)
        {
            float size = track.Height * UiRaster.KnobShare;
            float cx = _state ? track.Right - (track.Height / 2f) : track.Left + (track.Height / 2f);
            return Box.FromCenter(cx, track.CenterY, size, size);
        }
    }

    /// <summary>
    /// A number that counts up to its value (spec 003 FR-020), from 0 or from where it was, on unscaled time; it never
    /// blocks anything.
    /// </summary>
    public sealed class CountUp : MonoBehaviour
    {
        private TextMeshProUGUI _label = null!;

        /// <summary>How a value is written ("+20 Petals").</summary>
        public Func<long, string> Format { get; set; } = NumberText.Group;
        private long _from;
        private long _to;
        private float _startedAt = -10f;

        public static CountUp On(TextMeshProUGUI label, Func<long, string> format)
        {
            var count = label.gameObject.AddComponent<CountUp>();
            count._label = label;
            count.Format = format;
            return count;
        }

        /// <summary>Counts from <paramref name="from"/> to <paramref name="to"/>.</summary>
        public void Run(long from, long to)
        {
            _from = from;
            _to = to;
            _startedAt = Time.unscaledTime;
            _label.text = Format(from);
        }

        private void Update()
        {
            float since = Time.unscaledTime - _startedAt;
            if (since < 0f || since > DesignTokens.Motion.CountUp.Seconds + 0.1f)
            {
                return;
            }

            _label.text = Format(_from + GardenLook.CountUp(_to - _from, since));
        }
    }

    /// <summary>The pop-in of popup cards (motion.pop): one small overshoot, settled within 0.35 s; unscaled by 2×.</summary>
    public sealed class PopMotion : MonoBehaviour
    {
        private void OnEnable()
        {
            if (isActiveAndEnabled)
            {
                StartCoroutine(Run());
            }
        }

        private IEnumerator Run()
        {
            float seconds = DesignTokens.Motion.Pop.Seconds;
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                float k = t / seconds;
                float scale = k < 0.7f ? Mathf.Lerp(DesignTokens.Motion.Pop.Scale, 1.04f, k / 0.7f) : Mathf.Lerp(1.04f, 1f, (k - 0.7f) / 0.3f);
                transform.localScale = Vector3.one * scale;
                yield return null;
            }

            transform.localScale = Vector3.one;
        }
    }

    /// <summary>The bottom sheet sliding up (motion.sheet).</summary>
    public sealed class SheetMotion : MonoBehaviour
    {
        private void OnEnable()
        {
            if (isActiveAndEnabled)
            {
                StartCoroutine(Run());
            }
        }

        private IEnumerator Run()
        {
            RectTransform rect = (RectTransform)transform;
            Vector2 min = rect.anchorMin;
            Vector2 max = rect.anchorMax;
            float height = max.y - min.y;
            // Rises past its place by a little and settles back: one small bounce (spec 003 FR-018).
            float seconds = DesignTokens.Motion.Sheet.Seconds * 1.35f;
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                float k = SheetRise(t / DesignTokens.Motion.Sheet.Seconds);
                float drop = height * (1f - k);
                rect.anchorMin = new Vector2(min.x, min.y - drop);
                rect.anchorMax = new Vector2(max.x, max.y - drop);
                yield return null;
            }

            rect.anchorMin = min;
            rect.anchorMax = max;
        }

        private static float SheetRise(float t)
        {
            if (t < 1f)
            {
                return (1f - ((1f - t) * (1f - t) * (1f - t))) * 1.03f;
            }

            float k = Mathf.Min(1f, (t - 1f) / 0.35f);
            return 1.03f - (0.03f * (1f - ((1f - k) * (1f - k) * (1f - k))));
        }
    }
}
