using System;
using Bloomlings.Client.Meta.Wardrobe;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Variants;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// How a variant and a family look: color and symbol from the core's catalog, the generated 2D characters and 3D
    /// heroes of spec 004, and the shape library's family bodies when a picture is missing.
    /// </summary>
    public static class Visuals
    {
        public static Rgba ColorOf(VariantId variant) =>
            VariantCatalog.Default.TryGet(variant, out VariantInfo info) ? Rgba.FromHex(info.ColorHex) : C.StateStuck;

        public static string SymbolOf(VariantId variant) =>
            VariantCatalog.Default.TryGet(variant, out VariantInfo info) ? ShapeLibrary.SymbolId(info.IconId) : ShapeLibrary.Fallback;

        public static Family FamilyOf(VariantId variant) =>
            VariantCatalog.Default.TryGet(variant, out VariantInfo info) ? info.Family : Family.Sprig;

        /// <summary>
        /// A variant's 2D character (spec 004 FR-005 to FR-007): the generated picture whose whole shape is the variant's
        /// symbol, with a face in <paramref name="mood"/>. Without the picture it draws the spec 002 figure: the family
        /// body in the variant color with the symbol in ink (FR-021).
        /// </summary>
        public static void Character(IPainter p, Box box, VariantId variant, CharacterMood mood)
        {
            Family family = FamilyOf(variant);
            p.Mark(ShapeLibrary.SilhouetteId(family));
            if (VariantCatalog.Default.TryGet(variant, out VariantInfo info))
            {
                p.Mark(CharacterArt.Slot2D(info.IconId));
                string name = CharacterArt.Picture2D(info.IconId, mood);
                if (p.HasSprite(name))
                {
                    p.Sprite(name, box);
                    return;
                }
            }

            Rgba color = mood switch
            {
                CharacterMood.Asleep => DesignTokens.PodQueued(ColorOf(variant)),
                CharacterMood.Worried => ColorOf(variant).Grey().Mix(C.StateStuck, 0.35f),
                _ => ColorOf(variant),
            };
            p.Shape(ShapeLibrary.SilhouetteId(family), box, color);
            float s = box.Width * 0.46f;
            p.Shape(SymbolOf(variant), Box.FromCenter(box.CenterX, box.Top + (box.Height * 0.62f), s, s), color.Ink);
        }

        /// <summary>How strongly a walker's picture is washed with its material's colour (spec 006 FR-048).</summary>
        public const float WalkerTint = 0.55f;

        private static readonly (string Slot, string Name)[] WalkerPictures = MakeWalkers();

        /// <summary>
        /// A walking Bloomling of a round level and of the Store's clearing previews (spec 006 FR-048): the 2D character of
        /// <paramref name="family"/>'s hero (its leaf, flower, drop or log, flat 2D as every in-level picture) washed with
        /// <paramref name="tint"/>, the material's colour, at <see cref="WalkerTint"/>. Without the picture it is the family
        /// silhouette in the tint. No new art: the variants' own pictures, recoloured.
        /// </summary>
        /// <summary>
        /// A round level's walker in its cube's colour (the owner, 2026-10-31): its family's character drawn with the
        /// material's colour as its body (<see cref="CharacterArt.WalkerPicture"/>, no tint over another colour); without that
        /// picture, the family's character washed with the colour (<see cref="Walker(IPainter, Box, Family, Rgba)"/>).
        /// </summary>
        public static void Walker(IPainter p, Box box, Bloomlings.Core.Rounds.RoundMaterial material)
        {
            string name = CharacterArt.WalkerPicture(material);
            p.Mark(CharacterArt.WalkerSlot);
            if (p.HasSprite(name))
            {
                p.Sprite(name, box);
                return;
            }

            Walker(p, box, material.Family, RoundLook.ColorOf(material));
        }

        /// <summary>
        /// A round walker in <see cref="WalkerLook.Current"/>: the game's look draws it as above; the walker mock's looks add the
        /// dark outline and the shade off its cubes' colour, or draw the running creature (<paramref name="pose"/>, the run frame
        /// or <see cref="WalkerLook.RunFrames"/> standing, mirrored when <paramref name="facing"/> is −1).
        /// </summary>
        public static void Walker(IPainter p, Box box, Bloomlings.Core.Rounds.RoundMaterial material, int pose, int facing)
        {
            WalkerLook look = WalkerLook.Current;
            if (look.IsDefault)
            {
                Walker(p, box, material);
                return;
            }

            Rgba color = RoundLook.ColorOf(material);
            Rgba line = DesignTokens.Colors.InkBrown;
            if (pose >= 0 && look.Heroes)
            {
                p.Mark(WalkerLook.HeroSlot);
                HeroWalker(p, box, material.Family, pose, look.Cue, color);
                return;
            }

            if (pose >= 0 && look.DrawsCreature(material.Index))
            {
                p.Mark(WalkerLook.CreatureSlot);
                box = WalkerLook.CreatureBox(box);
                Rgba body = look.BodyOf(color);
                Family family = material.Family;
                bool mirror = facing < 0 && pose <= WalkerLook.PoseSide;
                if (mirror)
                {
                    p.PushSquash(-1f, 1f, box.CenterX, box.CenterY);
                }

                p.Picture("walker.creature." + material.Code + "." + pose + RoundLook.PaletteTag, box, (w, h) => UiRaster.Creature(w, h, body, line, family, pose));
                if (mirror)
                {
                    p.PopTransform();
                }

                return;
            }

            p.Mark(CharacterArt.WalkerSlot);
            string name = CharacterArt.WalkerPicture(material);
            if (!p.HasSprite(name))
            {
                Walker(p, box, material.Family, color);
                return;
            }

            if (look.Outline > 0f)
            {
                float r = Math.Max(1.5f, look.Outline * box.Width);
                for (int i = 0; i < 12; i++)
                {
                    double angle = i * Math.PI / 6.0;
                    float dx = (float)Math.Cos(angle) * r;
                    float dy = (float)Math.Sin(angle) * r;
                    p.SpriteTint(name, new Box(box.Left + dx, box.Top + dy, box.Right + dx, box.Bottom + dy), line);
                }
            }

            p.Sprite(name, box);
            (Rgba tint, float amount) = look.ShadeOf(color);
            if (amount > 0f)
            {
                p.SpriteTint(name, box, tint.WithAlpha(amount));
            }
        }

        /// <summary>
        /// The walker mock's experiment (<see cref="WalkerLook.HandsHeroes"/>; not the game's look, see there): <paramref name="family"/>'s
        /// real modular V2 hero, stock, standing on the walker box's bottom (<see cref="WalkerLook.HeroCellScale"/> of it tall), or
        /// for <see cref="WalkerLook.PoseHands"/> only his hands, the hero drawn again clipped to his hand discs
        /// (<see cref="RoundLook.HeroHands"/>, the latch hero's trick) over the cube he holds.
        /// </summary>
        public static void HeroWalker(IPainter p, Box box, Family family, int pose, HeroCue cue = HeroCue.None, Rgba color = default)
        {
            Box cell = HeroWalkerCell(box);
            if (pose != WalkerLook.PoseHands)
            {
                if (cue == HeroCue.Ring)
                {
                    // The colour-cue mock (a): a coloured ring under his feet.
                    float cx = box.CenterX;
                    float cy = box.Bottom - (box.Height * 0.04f);
                    p.PushSquash(1f, 0.32f, cx, cy);
                    p.FillCircle(cx, cy, box.Width * 0.42f, color.WithAlpha(0.45f));
                    p.StrokeCircle(cx, cy, box.Width * 0.42f, Math.Max(1.5f, box.Width * 0.07f), color);
                    p.PopTransform();
                }

                if (cue == HeroCue.Glow)
                {
                    // The heroes' colour cue (the owner's (в) of 2026-11-04): a soft glow in the cube's colour, his silhouette twice
                    // behind him, scaled up from about his middle (WalkerLook.GlowScales): a faint outer halo, then the inner rim.
                    (float inner, float outer) = WalkerLook.GlowScales(cell.Width);
                    float px = cell.CenterX;
                    float py = cell.Top + (cell.Height * WalkerLook.GlowPivot);
                    foreach ((float k, float alpha) in new[] { (outer, WalkerLook.GlowOuterAlpha), (inner, WalkerLook.GlowInnerAlpha) })
                    {
                        p.PushAlpha(alpha);
                        p.PushSquash(k, k, px, py);
                        HeroSilhouette(p, cell, family, color);
                        p.PopTransform();
                        p.PopAlpha();
                    }
                }

                Hero(p, cell, family);
                if (cue == HeroCue.Tint)
                {
                    // (d): the whole hero washed toward the cube's colour.
                    p.PushAlpha(0.6f);
                    HeroSilhouette(p, cell, family, color);
                    p.PopAlpha();
                }

                return;
            }

            (Box left, Box right) = RoundLook.HeroHands(cell, family);
            foreach (Box hand in new[] { left, right })
            {
                p.PushClipRound(hand, hand.Width / 2f);
                Hero(p, cell, family);
                if (cue == HeroCue.Tint)
                {
                    p.PushAlpha(0.6f);
                    HeroSilhouette(p, cell, family, color);
                    p.PopAlpha();
                }

                p.PopClip();
            }
        }

        // A hero's stock picture as one flat silhouette in a colour.
        private static void HeroSilhouette(IPainter p, Box cell, Family family, Rgba color)
        {
            HeroFrame frame = StockHeroArt.Front(family);
            p.SpriteTint(PainterBase.HeroMotionPrefix + frame.Name, HeroMotion.PictureBox(cell, frame), color);
        }

        /// <summary>A hero walker's cell on the walker box (<see cref="WalkerLook.HeroCell"/>).</summary>
        public static Box HeroWalkerCell(Box box) => WalkerLook.HeroCell(box);

        public static void Walker(IPainter p, Box box, Family family, Rgba tint)
        {
            p.Mark(ShapeLibrary.SilhouetteId(family));
            (string slot, string name) = WalkerPictures[(int)family];
            p.Mark(slot);
            if (p.HasSprite(name))
            {
                p.Sprite(name, box);
                p.SpriteTint(name, box, tint.WithAlpha(WalkerTint));
                return;
            }

            p.Shape(ShapeLibrary.SilhouetteId(family), box, tint);
        }

        private static (string, string)[] MakeWalkers()
        {
            var pictures = new (string, string)[4];
            foreach (Family family in new[] { Family.Sprig, Family.Bloom, Family.Drop, Family.Twig })
            {
                string icon = VariantCatalog.Default.TryGet(RoundLook.WalkerVariant(family), out VariantInfo info) ? info.IconId : "leaf";
                pictures[(int)family] = (CharacterArt.Slot2D(icon), CharacterArt.Picture2D(icon, CharacterMood.Happy));
            }

            return pictures;
        }

        /// <summary>A soft flat shadow under a character standing in <paramref name="box"/> (part of the character's look).</summary>
        public static void GroundShadow(IPainter p, Box box)
        {
            float cx = box.CenterX;
            float cy = box.Bottom - (box.Height * 0.05f);
            p.PushSquash(1f, 0.3f, cx, cy);
            p.FillCircle(cx, cy, box.Width * 0.3f, Rgba.Black.WithAlpha(0.13f));
            p.PopTransform();
        }

        /// <summary>
        /// A family's 3D hero (meta screens only, FR-016 and FR-017) in its stock look (<see cref="StockHeroArt"/>; heroes wear
        /// no outfits since the 3D Wardrobe was removed on 2026-12-09). Without its picture, the still hero; without that,
        /// the family body.
        /// </summary>
        public static void Hero(IPainter p, Box box, Family family)
        {
            if (p.HasSprite(PainterBase.HeroMotionPrefix + StockHeroArt.Front(family).Name))
            {
                StockHero(p, HeroMotion.Cell(box), family);
                return;
            }

            p.Mark(CharacterArt.HeroSlot(family));
            string name = CharacterArt.Hero(family);
            if (!p.HasSprite(name))
            {
                p.Mark(ShapeLibrary.SilhouetteId(family));
                p.Shape(ShapeLibrary.SilhouetteId(family), box.Inset(box.Width * 0.12f), ColorOf(HeroVariant(family)));
                return;
            }

            p.Sprite(name, PainterBase.Fit(box, CharacterArt.HeroWidth, CharacterArt.HeroHeight));
        }

        /// <summary>
        /// Whether a family's animated hero can show (spec 005 FR-028): its clips were baked (<see cref="HeroMotion.Has"/>)
        /// and their frames are embedded (else the hosts keep the still pictures).
        /// </summary>
        public static bool HasMotion(IPainter p, Family family) =>
            HeroMotion.Has(family)
            && p.HasSprite(MotionFrame(HeroMotion.Frame(family, MotionClip.Idle, 0)))
            && p.HasSprite(MotionFrame(HeroMotion.Frame(family, MotionClip.Idle, -1)))
            && p.HasSprite(MotionFrame(HeroMotion.Frame(family, MotionClip.React, -1)));

        /// <summary>A hero frame's picture name for the painter (<see cref="PainterBase.HeroMotionPrefix"/>).</summary>
        public static string MotionFrame(HeroFrame frame) => PainterBase.HeroMotionPrefix + frame.Name;

        /// <summary>
        /// A family's animated hero (spec 005 FR-028; meta screens only, constitution VII: flat pre-rendered frames) in its
        /// frame cell <paramref name="cell"/> (<see cref="HeroMotion.Cell"/>, <see cref="HomeLayers.HeroCell"/>) at
        /// <paramref name="pose"/>: the stock picture breathing (<see cref="StockHeroArt.PoseCell"/>), turned toward Home's
        /// middle when <paramref name="towardLotus"/>; else the pose's baked frame, and over it the idle frame it cross-fades
        /// from at the pose's alpha. Callers check <see cref="HasMotion"/> first.
        /// </summary>
        public static void MotionHero(IPainter p, Box cell, Family family, HeroPose pose, bool towardLotus = false)
        {
            if (p.HasSprite(PainterBase.HeroMotionPrefix + StockHeroArt.Front(family).Name))
            {
                StockHero(p, StockHeroArt.PoseCell(cell, pose, family), family, towardLotus);
                return;
            }

            p.Mark(HeroMotion.Slot(family));
            HeroFrame frame = HeroMotion.Frame(family, pose.Clip, pose.Index);
            HeroFrame? from = pose.FromIdle >= 0 && pose.FromAlpha > 0f ? HeroMotion.Frame(family, pose.FromClip, pose.FromIdle) : (HeroFrame?)null;
            p.Sprite(MotionFrame(frame), HeroMotion.PictureBox(cell, frame));
            if (from.HasValue)
            {
                p.PushAlpha(pose.FromAlpha);
                p.Sprite(MotionFrame(from.Value), HeroMotion.PictureBox(cell, from.Value));
                p.PopAlpha();
            }
        }

        // The family's stock picture in its frame cell, frontal or turned toward Home's middle.
        private static void StockHero(IPainter p, Box cell, Family family, bool towardLotus = false)
        {
            p.Mark(HeroMotion.Slot(family));
            HeroFrame frame = StockHeroArt.Of(family, towardLotus);
            p.Sprite(PainterBase.HeroMotionPrefix + frame.Name, HeroMotion.PictureBox(cell, frame));
        }

        /// <summary>The four 3D heroes on the stone pedestal (the win and milestone cards).</summary>
        public static void Group(IPainter p, Box box)
        {
            p.Mark(CharacterArt.GroupSlot);
            if (p.HasSprite(CharacterArt.Group))
            {
                p.Sprite(CharacterArt.Group, box);
                return;
            }

            // Fallback: the four family bodies in a row.
            Box fitted = PainterBase.Fit(box, CharacterArt.GroupWidth, CharacterArt.GroupHeight);
            float size = fitted.Width / 5f;
            for (int i = 0; i < CharacterArt.Families.Count; i++)
            {
                Family family = CharacterArt.Families[i];
                p.Mark(ShapeLibrary.SilhouetteId(family));
                float x = fitted.CenterX + ((i - 1.5f) * size * 1.1f);
                p.Shape(ShapeLibrary.SilhouetteId(family), Box.FromCenter(x, fitted.CenterY, size, size), ColorOf(HeroVariant(family)));
            }
        }

        /// <summary>
        /// An owner background (spec 005 pictures.md B, <see cref="OwnerPictures"/>) cover-fitted into
        /// <paramref name="box"/> (or placed by <paramref name="place"/> from the picture's size, as the win's
        /// <see cref="OwnerPictures.TopAnchored"/>) and clipped to it, or <paramref name="fallback"/> (the code-drawn
        /// backdrop) while the picture is missing. Callers mark the background's slot.
        /// </summary>
        public static void Background(IPainter p, Box box, string picture, Action fallback, Func<int, int, Box>? place = null)
        {
            string name = PainterBase.BackgroundPrefix + picture;
            (int Width, int Height)? size = p.HasSprite(name) ? p.SpriteSize(name) : null;
            if (!size.HasValue || size.Value.Width <= 0 || size.Value.Height <= 0)
            {
                if (p is IPictureWarmer warmer && warmer.WarmsPictures && p.HasSprite(name))
                {
                    // An existing image is decoding. Do not generate a second, unnecessary garden behind the loader.
                    p.FillRect(box, C.ParchmentBottom);
                    return;
                }
                fallback();
                return;
            }

            float scale = Math.Max(box.Width / size.Value.Width, box.Height / size.Value.Height);
            Box at = place?.Invoke(size.Value.Width, size.Value.Height)
                ?? Box.FromCenter(box.CenterX, box.CenterY, size.Value.Width * scale, size.Value.Height * scale);
            p.PushClip(box);
            p.Sprite(name, at);
            p.PopClip();
        }

        /// <summary>
        /// The owner's logo picture (spec 005 pictures.md C1) fitted into <paramref name="box"/>, or
        /// <paramref name="fallback"/> (the wooden letters, <see cref="Kit.WoodLogo"/>) while it is missing. It marks
        /// <c>brand.wordmark</c>.
        /// </summary>
        public static void Logo(IPainter p, Box box, Action fallback)
        {
            p.Mark("brand.wordmark");
            string name = PainterBase.BrandPrefix + OwnerPictures.Logo;
            if (p.HasSprite(name))
            {
                p.Sprite(name, box);
                return;
            }

            fallback();
        }

        /// <summary>The variant whose color a family's fallback hero body takes.</summary>
        private static VariantId HeroVariant(Family family) => family switch
        {
            Family.Bloom => VariantId.Flower,
            Family.Drop => VariantId.Water,
            Family.Twig => VariantId.Wood,
            _ => VariantId.Leaf,
        };

        /// <summary>A cosmetic's tint: its own color, or gold.</summary>
        public static Rgba Tint(CosmeticItem item) => item.Tint.StartsWith("#", StringComparison.Ordinal) ? Rgba.FromHex(item.Tint) : C.MedalGold;

        /// <summary>A variant tile as in demos and legends: a raised rounded tile with its symbol.</summary>
        public static void VariantTile(IPainter p, Box box, VariantId variant)
        {
            Rgba color = ColorOf(variant);
            Box face = Kit.Block(p, box, color, DesignTokens.TileEdge(color), box.Width * DesignTokens.Radius.Tile, Kit.CellLip(p, box.Height), DesignTokens.Garden.CellHighlightAlpha, top: DesignTokens.TileTop(color));
            float s = face.Width * 0.62f;
            p.Shape(SymbolOf(variant), Box.FromCenter(face.CenterX, face.CenterY, s, s), color.Ink);
        }

        /// <summary>The Hard/Super Hard badge texts and colors.</summary>
        public static (string Text, Rgba Color, string Slot)? DifficultyBadge(Core.Definitions.DifficultyClass difficulty) => difficulty switch
        {
            Core.Definitions.DifficultyClass.Hard => (PlaytestText.T("difficulty.hard"), C.BadgeHard, "ui.badge.hard"),
            Core.Definitions.DifficultyClass.SuperHard => (PlaytestText.T("difficulty.super_hard"), C.BadgeSuperHard, "ui.badge.super_hard"),
            _ => null,
        };

        public static float Clamp01(float v) => Math.Max(0f, Math.Min(1f, v));
    }
}
