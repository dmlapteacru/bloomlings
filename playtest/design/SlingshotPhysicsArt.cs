using System;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The drawn items of Twig's Slingshot+ (the owner's ask of 2026-12-13: more items, classed by strength, fall and break;
    /// one table with things stacked on it), in the precomputed version's look: each item fills its box with the silhouette of
    /// its collider (<see cref="PhysicsItems"/>), shows its hits left on a cream dot and its damage (cracks in clay and stone,
    /// splits in wood, a dent in tin), and flashes white on a hit; the one wooden table; a break's debris in the material's
    /// colours (<see cref="SlingshotPhysicsDebris"/>); a hard landing's dust puff.
    /// </summary>
    public static class SlingshotPhysicsArt
    {
        /// <summary>
        /// One item filling <paramref name="box"/>, the unturned box of its body (its middle the body's origin; the caller turns
        /// it): <see cref="PhysicsItemSpec.Width"/> × <see cref="PhysicsItemSpec.Height"/> cells, a plank as wide as its row
        /// makes it. <paramref name="hp"/> is its hits left, <paramref name="flash"/> (0–1) whitens it after a hit.
        /// </summary>
        public static void Item(IPainter p, PhysicsItemKind kind, int hp, Box box, float flash, float turn = 0f)
        {
            PhysicsItemSpec spec = PhysicsItems.Of(kind);
            float cell = box.Height / spec.Height;
            float line = Math.Max(1.5f, cell * 0.03f);
            p.Mark(Slot(kind));
            if (spec.Shape != PhysicsShape.Circle)
            {
                Shadow(p, spec, box, cell);
            }

            switch (kind)
            {
                case PhysicsItemKind.Jar:
                    Jar(p, spec, box, cell, line);
                    break;
                case PhysicsItemKind.Bottle:
                    Bottle(p, spec, box, cell, line);
                    break;
                case PhysicsItemKind.Cup:
                    Cup(p, box, line);
                    break;
                case PhysicsItemKind.Plate:
                    Plate(p, box, line);
                    break;
                case PhysicsItemKind.Pot:
                    Pot(p, box, line);
                    break;
                case PhysicsItemKind.Jug:
                    Jug(p, box, line);
                    break;
                case PhysicsItemKind.Crate:
                    Crate(p, box, line);
                    break;
                case PhysicsItemKind.Plank:
                    Plank(p, box, cell, line);
                    break;
                case PhysicsItemKind.Wedge:
                    Wedge(p, box, line);
                    break;
                case PhysicsItemKind.Barrel:
                    Barrel(p, box, line);
                    break;
                case PhysicsItemKind.Can:
                    Can(p, box, line);
                    break;
                case PhysicsItemKind.Stone:
                    Stone(p, spec, box, cell, line);
                    break;
                case PhysicsItemKind.Slab:
                case PhysicsItemKind.Post:
                    Masonry(p, spec, box, cell, line);
                    break;
                default:
                    Apple(p, box, line);
                    break;
            }

            if (hp < spec.Hp)
            {
                Damage(p, spec, box, cell, spec.Hp - hp);
            }

            if (spec.Hp > 1)
            {
                Hits(p, spec, box, cell, hp, turn);
            }

            if (flash > 0f)
            {
                Silhouette(p, spec, box, Rgba.White.WithAlpha(0.6f * Math.Min(1f, flash)));
            }
        }

        /// <summary>The asset slot an item's drawing stands in for.</summary>
        public static string Slot(PhysicsItemKind kind) => kind switch
        {
            PhysicsItemKind.Jar => "ui.minigame.glass",
            PhysicsItemKind.Bottle => "ui.minigame.bottle",
            PhysicsItemKind.Cup => "ui.minigame.cup",
            PhysicsItemKind.Plate => "ui.minigame.plate",
            PhysicsItemKind.Pot => "ui.minigame.clay",
            PhysicsItemKind.Jug => "ui.minigame.jug",
            PhysicsItemKind.Crate => "ui.minigame.crate",
            PhysicsItemKind.Plank => "ui.minigame.plank",
            PhysicsItemKind.Wedge => "ui.minigame.wedge",
            PhysicsItemKind.Barrel => "ui.minigame.barrel",
            PhysicsItemKind.Can => "ui.minigame.can",
            PhysicsItemKind.Stone => "ui.minigame.stone",
            PhysicsItemKind.Slab => "ui.minigame.slab",
            PhysicsItemKind.Post => "ui.minigame.post",
            _ => "ui.minigame.apple",
        };

        /// <summary>
        /// The one wooden table: its top board <paramref name="top"/> (its top edge the world's y = 0, where the items stand),
        /// an apron under it, two sturdy legs at its ends (the slingshot stands under its middle) down to <paramref name="floorY"/> and a soft shadow on the
        /// floor; lit from above as the shelves' planks are.
        /// </summary>
        public static void Table(IPainter p, Box top, float floorY, float cell)
        {
            p.Mark("ui.minigame.table");
            float h = top.Height;
            float legW = cell * 0.3f;
            float inset = Math.Min(cell * 0.45f, top.Width * 0.12f);

            // The floor: a soft shadow strip under the whole table, darker under each foot.
            p.FillRound(new Box(top.Left - (cell * 0.15f), floorY - (cell * 0.06f), top.Right + (cell * 0.15f), floorY + (cell * 0.12f)), cell * 0.09f, C.GardenShadow.WithAlpha(0.14f));
            // Two legs at its ends: the slingshot stands under the middle, in front of nothing.
            var legs = new[] { top.Left + inset + (legW / 2f), top.Right - inset - (legW / 2f) };
            foreach (float x in legs)
            {
                p.FillRound(new Box(x - (legW * 0.95f), floorY - (legW * 0.14f), x + (legW * 0.95f), floorY + (legW * 0.16f)), legW * 0.15f, C.GardenShadow.WithAlpha(0.22f));
                Box leg = new Box(x - (legW / 2f), top.Bottom - 1f, x + (legW / 2f), floorY);
                p.FillRoundGradient(leg, legW * 0.18f, C.WoodDarkTop, C.WoodDark);
                p.Line(leg.Left + (legW * 0.24f), leg.Top + (h * 0.8f), leg.Left + (legW * 0.24f), leg.Bottom - (legW * 0.35f), Math.Max(1.5f, legW * 0.12f), C.WoodDarkTop.Lighten(0.18f));
                p.Line(leg.Right - (legW * 0.12f), leg.Top + (h * 0.5f), leg.Right - (legW * 0.12f), leg.Bottom - (legW * 0.2f), Math.Max(1f, legW * 0.08f), C.WoodDarkLine.WithAlpha(0.5f));
                p.FillRound(new Box(leg.Left - (legW * 0.06f), floorY - (legW * 0.22f), leg.Right + (legW * 0.06f), floorY), legW * 0.08f, C.WoodDarkLine.Mix(C.WoodDark, 0.4f));
            }

            // The apron under the top between the outer legs, in its shadow.
            Box apron = new Box(top.Left + inset - (legW * 0.1f), top.Bottom - 1f, top.Right - inset + (legW * 0.1f), top.Bottom + (cell * 0.2f));
            p.FillRoundGradient(apron, cell * 0.04f, C.WoodDark, C.WoodDarkTop.Mix(C.WoodDark, 0.5f));
            p.Line(apron.Left + (cell * 0.04f), apron.Bottom - 1f, apron.Right - (cell * 0.04f), apron.Bottom - 1f, Math.Max(1.5f, cell * 0.025f), C.WoodDarkLine.WithAlpha(0.7f));

            // The top board lit from above, its front edge and a little grain.
            p.FillRound(top.Offset(0f, h * 0.35f), h * 0.3f, C.GardenShadow.WithAlpha(0.25f));
            p.FillRoundGradient(top, h * 0.3f, C.WoodLight, C.WoodMid);
            p.Line(top.Left + (h * 0.3f), top.Bottom - 1.5f, top.Right - (h * 0.3f), top.Bottom - 1.5f, Math.Max(1.5f, h * 0.14f), C.WoodEdge);
            p.Line(top.Left + (h * 0.3f), top.Top + 1f, top.Right - (h * 0.3f), top.Top + 1f, Math.Max(1f, h * 0.08f), Rgba.White.WithAlpha(0.45f));
            for (float x = top.Left + (cell * 0.35f); x < top.Right - (cell * 0.9f); x += cell * 1.3f)
            {
                p.Line(x, top.Top + (h * 0.55f), x + (cell * 0.55f), top.Top + (h * 0.55f), Math.Max(1f, h * 0.06f), C.WoodGrain.WithAlpha(0.55f));
            }
        }

        /// <summary>
        /// A <paramref name="kind"/>'s break at the screen point (<paramref name="x"/>, <paramref name="y"/>),
        /// <paramref name="since"/> seconds after it: the pieces of <see cref="SlingshotPhysicsDebris.Pieces"/> (its velocity
        /// as it broke, cells a second with y down, is <paramref name="vx"/>, <paramref name="vy"/>) in the material's colours,
        /// fading out.
        /// </summary>
        public static void Debris(IPainter p, PhysicsItemKind kind, float x, float y, float vx, float vy, float since, float cell, int seed)
        {
            if (since < 0f || since > SlingshotPhysicsDebris.DebrisSeconds)
            {
                return;
            }

            p.Mark("ui.minigame.debris");
            PhysicsItemSpec spec = PhysicsItems.Of(kind);
            (Rgba body, Rgba accent, Rgba light) = DebrisColors(kind);
            float line = Math.Max(1.5f, cell * 0.03f);
            foreach (DebrisPiece piece in SlingshotPhysicsDebris.Pieces(spec.Break, seed, since, vx, vy))
            {
                if (piece.Alpha <= 0.01f)
                {
                    continue;
                }

                Rgba color = piece.Tone == 0 ? body : piece.Tone == 1 ? accent : light;
                float px = x + (piece.X * cell), py = y + (piece.Y * cell);
                float pw = Math.Max(2f, piece.Width * cell), ph = Math.Max(1.5f, piece.Height * cell);
                switch (piece.Shape)
                {
                    case DebrisShape.Shard:
                        p.PushAlpha(piece.Alpha);
                        p.PushRotate(piece.Turn, px, py);
                        Box shard = Box.FromCenter(px, py, pw, ph).Scale(ShapeRaster.Margin, ShapeRaster.Margin);
                        p.ShapeOf("ui.minigame.debris/shard", ShardSdf, shard, Outline(kind, color));
                        p.ShapeOf("ui.minigame.debris/shard_face", ShardFaceSdf, shard, color);
                        if (piece.Glint > 0.05f)
                        {
                            p.ShapeOf("ui.minigame.debris/shard_face", ShardFaceSdf, shard, Rgba.White.WithAlpha(0.9f * piece.Glint));
                        }

                        p.PopTransform();
                        p.PopAlpha();
                        break;
                    case DebrisShape.Chunk:
                        p.PushAlpha(piece.Alpha);
                        p.PushRotate(piece.Turn, px, py);
                        Box chunk = Box.FromCenter(px, py, pw, ph).Scale(ShapeRaster.Margin, ShapeRaster.Margin);
                        p.ShapeOf("ui.minigame.debris/chunk", ChunkSdf, chunk, Outline(kind, color));
                        p.ShapeOf("ui.minigame.debris/chunk_face", ChunkFaceSdf, chunk, color);
                        p.PopTransform();
                        p.PopAlpha();
                        break;
                    case DebrisShape.Splinter:
                        p.PushAlpha(piece.Alpha);
                        p.PushRotate(piece.Turn, px, py);
                        Box stick = Box.FromCenter(px, py, pw, Math.Max(3f, ph)).Scale(ShapeRaster.Margin, ShapeRaster.Margin);
                        p.ShapeOf("ui.minigame.debris/splinter", SplinterSdf, stick, C.WoodDark);
                        p.ShapeOf("ui.minigame.debris/splinter_face", SplinterFaceSdf, stick, color);
                        p.PopTransform();
                        p.PopAlpha();
                        break;
                    case DebrisShape.Droplet:
                        p.PushRotate(piece.Turn, px, py);
                        p.FillRound(Box.FromCenter(px, py, pw, ph), ph / 2f, Outline(kind, color).WithAlpha(piece.Alpha));
                        p.FillRound(Box.FromCenter(px, py, pw - (line * 0.8f), Math.Max(1f, ph - (line * 0.8f))), ph / 2f, color.WithAlpha(piece.Alpha));
                        p.FillCircle(px + (pw * 0.12f), py - (ph * 0.18f), ph * 0.18f, Rgba.White.WithAlpha(0.7f * piece.Alpha));
                        p.PopTransform();
                        break;
                    case DebrisShape.Ring:
                        float ring = Math.Max(1.5f, piece.Height * cell);
                        p.StrokeCircle(px, py, pw / 2f, ring + line, Outline(kind, color).WithAlpha(0.55f * piece.Alpha));
                        p.StrokeCircle(px, py, pw / 2f, ring, color.WithAlpha(piece.Alpha));
                        break;
                    case DebrisShape.Spark:
                        Spark(p, px, py, piece.Width * cell, piece.Height * cell, piece.Turn, line, color.WithAlpha(piece.Alpha), Outline(kind, color).WithAlpha(0.3f * piece.Alpha));
                        break;
                    default:
                        p.FillCircle(px, py, pw / 2f, color.WithAlpha(piece.Alpha));
                        p.FillCircle(px - (pw * 0.08f), py - (pw * 0.1f), pw * 0.36f, Rgba.White.WithAlpha(0.35f * piece.Alpha));
                        break;
                }
            }
        }

        /// <summary>
        /// A hard landing's dust puff at the screen point (<paramref name="x"/>, <paramref name="y"/>) where the item touched down:
        /// three soft cream clouds spreading along the ground and fading over <see cref="SlingshotPhysicsDebris.PuffSeconds"/>,
        /// bigger for a harder landing (<paramref name="strength"/> 0–1).
        /// </summary>
        public static void Puff(IPainter p, float x, float y, float strength, float since, float cell)
        {
            if (since < 0f || since > SlingshotPhysicsDebris.PuffSeconds || strength <= 0f)
            {
                return;
            }

            p.Mark("ui.minigame.puff");
            float s = Math.Min(1f, strength);
            float u = since / SlingshotPhysicsDebris.PuffSeconds;
            float ease = 1f - ((1f - u) * (1f - u));
            float r0 = cell * (0.07f + (0.08f * s));
            float spread = cell * (0.2f + (0.3f * s));
            float alpha = 0.75f * (0.45f + (0.55f * s)) * (1f - (u * u));
            for (int side = -1; side <= 1; side++)
            {
                float cx = x + (side * spread * ease);
                float cy = y - (cell * 0.03f) - (side == 0 ? cell * 0.1f * ease : cell * 0.03f * ease);
                float r = r0 * (1f + (1.5f * ease)) * (side == 0 ? 0.85f : 1f);
                p.FillCircle(cx, cy, r, C.CreamLip.WithAlpha(alpha * 0.55f));
                p.FillCircle(cx - (r * 0.08f), cy - (r * 0.12f), r * 0.82f, C.CreamTop.WithAlpha(alpha));
            }
        }

        // ---- The items ----

        private static Rgba Clay => C.ButtonOrange.Mix(C.BadgeHard, 0.45f).Mix(C.WoodMid, 0.2f);

        private static Rgba Porcelain => Rgba.White.Mix(C.CreamTop, 0.25f);

        private static Rgba PorcelainShade => C.CreamTop.Mix(C.MedalSilver, 0.45f);

        private static Rgba PorcelainEdge => C.MedalSilver.Darken(0.3f);

        private static Rgba GreenGlass => C.GardenLeaf2.Mix(C.WaterTop, 0.3f);

        private static Rgba Tin => C.MedalSilver;

        private static Rgba TinDark => C.TileStoneEdge;

        private static Rgba Label => C.BadgeHard.Mix(C.ButtonOrange, 0.2f);

        /// <summary>A soft shadow under the item's foot (none under a round one: it would roll round with it).</summary>
        private static void Shadow(IPainter p, PhysicsItemSpec spec, Box box, float cell)
        {
            float foot = spec.Shape == PhysicsShape.Trapezoid ? spec.Detail / spec.Width : 0.92f;
            float half = box.Width * foot / 2f;
            float t = Math.Min(box.Height, cell) * 0.09f;
            p.FillRound(new Box(box.CenterX - half, box.Bottom - (t * 0.6f), box.CenterX + half, box.Bottom + (t * 0.45f)), t * 0.5f, C.GardenShadow.WithAlpha(0.25f));
        }

        /// <summary>A glass jar: the board's glass with a shine, its neck ring and a wooden lid inside the chamfered corners.</summary>
        private static void Jar(IPainter p, PhysicsItemSpec spec, Box box, float cell, float line)
        {
            float w = box.Width, h = box.Height;
            float r = spec.Detail * cell * 1.4f;
            Box body = new Box(box.Left, box.Top + (h * 0.13f), box.Right, box.Bottom);
            p.FillRoundGradient(body, r, C.FxGlass.WithAlpha(0.78f), C.WaterTop.WithAlpha(0.85f));
            p.StrokeRound(body, r, line * 1.1f, C.WaterTop.Darken(0.25f));
            p.FillRound(new Box(body.Left + (w * 0.13f), body.Top + (h * 0.14f), body.Left + (w * 0.25f), body.Bottom - (h * 0.14f)), w * 0.06f, Rgba.White.WithAlpha(0.6f));
            p.FillRound(new Box(body.Right - (w * 0.2f), body.Bottom - (h * 0.34f), body.Right - (w * 0.13f), body.Bottom - (h * 0.12f)), w * 0.04f, Rgba.White.WithAlpha(0.35f));
            Box neck = new Box(box.Left + (w * 0.1f), box.Top + (h * 0.1f), box.Right - (w * 0.1f), box.Top + (h * 0.2f));
            p.FillRound(neck, neck.Height * 0.45f, C.FxGlass.WithAlpha(0.9f));
            p.StrokeRound(neck, neck.Height * 0.45f, line * 0.8f, C.WaterTop.Darken(0.2f));
            Box lid = new Box(box.Left + (w * 0.15f), box.Top, box.Right - (w * 0.15f), box.Top + (h * 0.14f));
            p.FillRoundGradient(lid, h * 0.05f, C.WoodLight, C.WoodMid.Mix(C.WoodEdge, 0.5f));
            p.StrokeRound(lid, h * 0.05f, line * 0.8f, C.WoodDark);
        }

        /// <summary>A green glass bottle: its body the box's full width under a neck of the catalog's width, a cork and a label.</summary>
        private static void Bottle(IPainter p, PhysicsItemSpec spec, Box box, float cell, float line)
        {
            float w = box.Width, h = box.Height;
            float neckW = Math.Min(w, spec.Detail * cell);
            float neckH = h * PhysicsItems.NeckShare;
            Box body = new Box(box.Left, box.Top + neckH, box.Right, box.Bottom);
            Box neck = new Box(box.CenterX - (neckW / 2f), box.Top + (h * 0.04f), box.CenterX + (neckW / 2f), body.Top + (w * 0.3f));
            Rgba edge = C.GardenLeafLine.Mix(C.WaterDeep, 0.3f);
            p.FillRound(neck, neckW * 0.3f, GreenGlass.Lighten(0.2f).WithAlpha(0.88f));
            p.StrokeRound(neck, neckW * 0.3f, line, edge);
            p.FillRoundGradient(body, w * 0.32f, GreenGlass.Lighten(0.3f).WithAlpha(0.85f), GreenGlass.Darken(0.1f).WithAlpha(0.9f));
            p.StrokeRound(body, w * 0.32f, line * 1.1f, edge);

            // The neck over the body's shoulder, its shine, the label and the body's shine.
            p.FillRound(new Box(neck.Left + (line * 0.6f), body.Top - (h * 0.02f), neck.Right - (line * 0.6f), body.Top + (w * 0.22f)), neckW * 0.2f, GreenGlass.Lighten(0.2f).WithAlpha(0.9f));
            p.Line(neck.Left + (neckW * 0.3f), neck.Top + (h * 0.08f), neck.Left + (neckW * 0.3f), body.Top + (w * 0.1f), Math.Max(1.5f, neckW * 0.16f), Rgba.White.WithAlpha(0.55f));
            Box label = new Box(body.Left + (line * 0.6f), body.Top + (body.Height * 0.36f), body.Right - (line * 0.6f), body.Top + (body.Height * 0.7f));
            p.FillRect(label, C.CreamTop.WithAlpha(0.95f));
            p.Line(label.Left, label.Top, label.Right, label.Top, Math.Max(1f, line * 0.6f), C.CreamLine);
            p.Line(label.Left, label.Bottom, label.Right, label.Bottom, Math.Max(1f, line * 0.6f), C.CreamLine);
            Leaf(p, label.CenterX, label.CenterY, w * 0.5f, label.Height * 0.36f, -24f);
            p.FillRound(new Box(body.Left + (w * 0.14f), body.Top + (w * 0.24f), body.Left + (w * 0.28f), label.Top - (h * 0.02f)), w * 0.06f, Rgba.White.WithAlpha(0.55f));
            p.FillRound(new Box(body.Left + (w * 0.14f), label.Bottom + (h * 0.02f), body.Left + (w * 0.28f), body.Bottom - (h * 0.05f)), w * 0.06f, Rgba.White.WithAlpha(0.45f));

            Box cork = new Box(box.CenterX - (neckW / 2f), box.Top, box.CenterX + (neckW / 2f), box.Top + (h * 0.1f));
            p.FillRoundGradient(cork, neckW * 0.18f, C.WoodMid, C.WoodGrain);
            p.StrokeRound(cork, neckW * 0.18f, line * 0.8f, C.WoodLine);
        }

        /// <summary>A white porcelain cup on its saucer: a trapezoid on its narrow foot, a blue rim, a handle hint and blue dots.</summary>
        private static void Cup(IPainter p, Box box, float line)
        {
            float w = box.Width, h = box.Height;
            Box fill = box.Scale(ShapeRaster.Margin, ShapeRaster.Margin);
            p.StrokeCircle(box.Right - (w * 0.12f), box.Top + (h * 0.44f), h * 0.15f, Math.Max(2f, h * 0.08f), PorcelainEdge);
            p.StrokeCircle(box.Right - (w * 0.12f), box.Top + (h * 0.44f), h * 0.15f, Math.Max(1.5f, h * 0.045f), C.ButtonBlue);
            p.ShapeOf("ui.minigame.cup", CupSdf, fill, PorcelainEdge);
            p.ShapeOf("ui.minigame.cup/face", CupFaceSdf, fill, Porcelain);
            p.ShapeOf("ui.minigame.cup/shade", CupShadeSdf, fill, PorcelainShade.WithAlpha(0.8f));
            p.Line(box.Left + (w * 0.1f), box.Top + (h * 0.15f), box.Right - (w * 0.1f), box.Top + (h * 0.15f), Math.Max(2f, h * 0.09f), C.ButtonBlue);
            p.Line(box.Left + (w * 0.1f), box.Top + (h * 0.05f), box.Right - (w * 0.1f), box.Top + (h * 0.05f), Math.Max(1f, h * 0.035f), Rgba.White);
            for (int i = -1; i <= 1; i++)
            {
                p.FillCircle(box.CenterX + (i * w * 0.18f), box.Top + (h * 0.48f), h * 0.055f, C.ButtonBlue);
            }

            p.FillRound(new Box(box.Left + (w * 0.17f), box.Top + (h * 0.3f), box.Left + (w * 0.26f), box.Bottom - (h * 0.25f)), w * 0.04f, Rgba.White.WithAlpha(0.8f));
            Box saucer = new Box(box.CenterX - (w * 0.4f), box.Bottom - (h * 0.11f), box.CenterX + (w * 0.4f), box.Bottom);
            p.FillRoundGradient(saucer, saucer.Height / 2f, Porcelain, PorcelainShade);
            p.StrokeRound(saucer, saucer.Height / 2f, line * 0.8f, PorcelainEdge);
            p.Line(saucer.Left + (saucer.Height * 0.5f), saucer.Top + (saucer.Height * 0.35f), saucer.Right - (saucer.Height * 0.5f), saucer.Top + (saucer.Height * 0.35f), Math.Max(1f, saucer.Height * 0.22f), C.ButtonBlue);
        }

        /// <summary>A white porcelain plate seen edge on: a thin rounded slab, a blue rim stripe and its foot ring.</summary>
        private static void Plate(IPainter p, Box box, float line)
        {
            float w = box.Width, h = box.Height;
            Box foot = new Box(box.CenterX - (w * 0.24f), box.Top + (h * 0.5f), box.CenterX + (w * 0.24f), box.Bottom);
            p.FillRound(foot, foot.Height * 0.4f, PorcelainShade);
            p.StrokeRound(foot, foot.Height * 0.4f, line * 0.7f, PorcelainEdge);
            Box slab = new Box(box.Left, box.Top, box.Right, box.Bottom - (h * 0.2f));
            p.FillRoundGradient(slab, slab.Height / 2f, Porcelain, PorcelainShade);
            p.StrokeRound(slab, slab.Height / 2f, line * 0.8f, PorcelainEdge);
            p.Line(slab.Left + (slab.Height * 0.7f), slab.CenterY + (slab.Height * 0.06f), slab.Right - (slab.Height * 0.7f), slab.CenterY + (slab.Height * 0.06f), Math.Max(1.5f, slab.Height * 0.24f), C.ButtonBlue);
            p.Line(slab.Left + (w * 0.12f), slab.Top + (slab.Height * 0.22f), slab.CenterX, slab.Top + (slab.Height * 0.22f), Math.Max(1f, slab.Height * 0.12f), Rgba.White);
        }

        /// <summary>A clay pot: terracotta narrowing to its foot under a wider rim, a band under the rim and a shine.</summary>
        private static void Pot(IPainter p, Box box, float line)
        {
            float w = box.Width, h = box.Height;
            Box fill = box.Scale(ShapeRaster.Margin, ShapeRaster.Margin);
            Rgba clay = Clay;
            p.ShapeOf("ui.minigame.pot", PotSdf, fill, clay.Darken(0.3f));
            p.ShapeOf("ui.minigame.pot/face", PotFaceSdf, fill, clay);
            p.ShapeOf("ui.minigame.pot/shade", PotShadeSdf, fill, clay.Darken(0.1f));
            p.Line(box.Left + (w * 0.08f), box.Top + (h * 0.21f), box.Right - (w * 0.08f), box.Top + (h * 0.21f), Math.Max(1.5f, h * 0.025f), clay.Darken(0.3f));
            p.Line(box.Left + (w * 0.06f), box.Top + (h * 0.05f), box.Right - (w * 0.06f), box.Top + (h * 0.05f), Math.Max(1f, h * 0.025f), clay.Lighten(0.3f));
            p.Line(box.Left + (w * 0.2f), box.Top + (h * 0.42f), box.Right - (w * 0.2f), box.Top + (h * 0.42f), Math.Max(1.5f, h * 0.04f), C.CreamFace.WithAlpha(0.55f));
            p.FillRound(new Box(box.Left + (w * 0.17f), box.Top + (h * 0.3f), box.Left + (w * 0.28f), box.Bottom - (h * 0.22f)), w * 0.05f, Rgba.White.WithAlpha(0.22f));
        }

        /// <summary>A round clay jug: a terracotta ball lit from the upper left, its mouth and short neck on top, a cream stripe.</summary>
        private static void Jug(IPainter p, Box box, float line)
        {
            float cx = box.CenterX, cy = box.CenterY, r = box.Width / 2f;
            Rgba clay = Clay;
            p.FillCircle(cx, cy, r, clay.Darken(0.3f));
            p.FillCircle(cx, cy, r - (line * 1.2f), clay);
            p.PushClipRound(box.Inset(line * 1.2f), r - (line * 1.2f));
            p.FillCircle(cx + (r * 0.2f), cy + (r * 0.28f), r * 0.98f, clay.Darken(0.1f));
            p.FillRect(new Box(box.Left, cy + (r * 0.02f), box.Right, cy + (r * 0.2f)), C.CreamFace.WithAlpha(0.7f));
            p.FillRect(new Box(box.Left, cy + (r * 0.26f), box.Right, cy + (r * 0.32f)), clay.Darken(0.3f).WithAlpha(0.7f));
            p.PopClip();
            Box neck = new Box(cx - (r * 0.42f), box.Top + (r * 0.12f), cx + (r * 0.42f), box.Top + (r * 0.5f));
            p.FillRoundGradient(neck, r * 0.12f, clay.Lighten(0.08f), clay.Darken(0.12f));
            p.StrokeRound(neck, r * 0.12f, line * 0.8f, clay.Darken(0.3f));
            p.FillRound(new Box(cx - (r * 0.3f), box.Top + (r * 0.16f), cx + (r * 0.3f), box.Top + (r * 0.28f)), r * 0.06f, clay.Darken(0.5f));
            p.FillCircle(cx - (r * 0.42f), cy - (r * 0.22f), r * 0.16f, Rgba.White.WithAlpha(0.3f));
        }

        /// <summary>A wooden crate: planks, a brace and a dark rim, filling its box.</summary>
        private static void Crate(IPainter p, Box box, float line)
        {
            float w = box.Width, h = box.Height;
            p.FillRoundGradient(box, w * 0.06f, C.WoodMid, C.WoodMid.Mix(C.WoodEdge, 0.45f));
            p.StrokeRound(box, w * 0.06f, Math.Max(1.5f, w * 0.05f), C.WoodDark);
            float third = h / 3f;
            for (int i = 1; i < 3; i++)
            {
                p.Line(box.Left + (w * 0.05f), box.Top + (third * i), box.Right - (w * 0.05f), box.Top + (third * i), Math.Max(1f, w * 0.025f), C.WoodLine);
            }

            p.Line(box.Left + (w * 0.1f), box.Bottom - (h * 0.08f), box.Right - (w * 0.1f), box.Top + (h * 0.08f), Math.Max(1.5f, w * 0.06f), C.WoodEdge);
            foreach ((float nx, float ny) in new[] { (0.1f, 0.1f), (0.9f, 0.1f), (0.1f, 0.9f), (0.9f, 0.9f) })
            {
                p.FillCircle(box.Left + (w * nx), box.Top + (h * ny), Math.Max(1.2f, w * 0.022f), C.WoodDarkLine);
            }
        }

        /// <summary>A long wooden board: lit from above, grain lines along it, a nail near each end.</summary>
        private static void Plank(IPainter p, Box box, float cell, float line)
        {
            float h = box.Height;
            float r = h * 0.3f;
            p.FillRoundGradient(box, r, C.WoodLight, C.WoodMid);
            p.Line(box.Left + r, box.Bottom - (h * 0.12f), box.Right - r, box.Bottom - (h * 0.12f), Math.Max(1.2f, h * 0.16f), C.WoodEdge);
            p.StrokeRound(box, r, line * 0.7f, C.WoodDark.WithAlpha(0.75f));
            float grain = Math.Max(1f, h * 0.07f);
            int k = 0;
            for (float x = box.Left + (cell * 0.22f); x < box.Right - (cell * 0.35f); x += cell * 0.62f, k++)
            {
                float y = box.Top + (h * (k % 2 == 0 ? 0.38f : 0.58f));
                p.Line(x, y, Math.Min(box.Right - (cell * 0.2f), x + (cell * 0.36f)), y, grain, C.WoodGrain.WithAlpha(0.8f));
            }

            float nail = Math.Max(1.5f, h * 0.14f);
            foreach (float x in new[] { box.Left + Math.Min(cell * 0.11f, box.Width * 0.1f), box.Right - Math.Min(cell * 0.11f, box.Width * 0.1f) })
            {
                p.FillCircle(x, box.CenterY - (h * 0.04f), nail, C.WoodDarkLine);
                p.FillCircle(x - (nail * 0.3f), box.CenterY - (h * 0.04f) - (nail * 0.3f), nail * 0.35f, C.MedalSilver);
            }
        }

        /// <summary>A wooden wedge: a triangle on its base, its grain along the base and its left slope catching the light.</summary>
        private static void Wedge(IPainter p, Box box, float line)
        {
            float w = box.Width, h = box.Height;
            Box fill = box.Scale(ShapeRaster.Margin, ShapeRaster.Margin);
            p.ShapeOf("ui.minigame.wedge", TriangleSdf, fill, C.WoodDark);
            p.ShapeOf("ui.minigame.wedge/face", TriangleFaceSdf, fill, C.WoodMid);
            p.ShapeOf("ui.minigame.wedge/shade", WedgeShadeSdf, fill, C.WoodMid.Mix(C.WoodEdge, 0.6f));
            float grain = Math.Max(1f, h * 0.035f);
            foreach (float f in new[] { 0.24f, 0.46f, 0.66f })
            {
                float half = (1f - f) * w / 2f;
                float y = box.Bottom - (h * f);
                p.Line(box.CenterX - (half * 0.62f), y, box.CenterX + (half * 0.5f), y, grain, C.WoodGrain);
            }

            p.Line(box.Left + (w * 0.16f), box.Bottom - (h * 0.14f), box.CenterX - (w * 0.03f), box.Top + (h * 0.2f), Math.Max(1.5f, h * 0.05f), C.WoodLight);
        }

        /// <summary>A barrel's end: an iron hoop, the staves' ends, the lid's boards and its bung (which shows it rolling).</summary>
        private static void Barrel(IPainter p, Box box, float line)
        {
            float cx = box.CenterX, cy = box.CenterY, r = box.Width / 2f;
            p.FillCircle(cx, cy, r, TinDark.Darken(0.2f));
            p.FillCircle(cx, cy, r - (line * 0.9f), TinDark);
            p.FillCircle(cx, cy, r * 0.86f, C.WoodDark);
            float face = r * 0.74f;
            p.FillCircle(cx, cy, face, C.WoodMid);
            p.PushClipRound(Box.FromCenter(cx, cy, face * 2f, face * 2f), face);
            p.FillCircle(cx + (face * 0.25f), cy + (face * 0.3f), face, C.WoodMid.Mix(C.WoodEdge, 0.55f));
            p.PopClip();
            for (int i = -2; i <= 2; i++)
            {
                float x = cx + (i * face * 0.38f);
                float half = (float)Math.Sqrt(Math.Max(0f, (face * face) - ((x - cx) * (x - cx))));
                if (half > line)
                {
                    p.Line(x, cy - half + line, x, cy + half - line, Math.Max(1f, r * 0.035f), C.WoodLine.WithAlpha(0.75f));
                }
            }

            for (int i = 0; i < 8; i++)
            {
                double a = i * Math.PI / 4.0;
                p.FillCircle(cx + (float)(Math.Cos(a) * r * 0.93f), cy + (float)(Math.Sin(a) * r * 0.93f), Math.Max(1f, r * 0.04f), C.MedalSilver.Lighten(0.3f));
            }

            p.FillCircle(cx + (face * 0.42f), cy - (face * 0.36f), r * 0.12f, C.WoodDarkLine);
            p.FillCircle(cx + (face * 0.42f), cy - (face * 0.36f), r * 0.07f, C.WoodDark);
            p.StrokeCircle(cx, cy, r * 0.8f, Math.Max(1f, r * 0.04f), C.WoodDarkLine.WithAlpha(0.6f));
        }

        /// <summary>A tin can: a grey metal cylinder with rims and ribs, a label band with a cream oval, a shine.</summary>
        private static void Can(IPainter p, Box box, float line)
        {
            float w = box.Width, h = box.Height;
            float r = w * 0.12f;
            p.FillRound(box, r, Tin);
            Box label = new Box(box.Left, box.Top + (h * 0.3f), box.Right, box.Bottom - (h * 0.26f));
            p.FillRect(label, Label);
            p.FillRect(new Box(label.Left, label.CenterY - (label.Height * 0.2f), label.Right, label.CenterY + (label.Height * 0.2f)), C.CreamTop);
            Leaf(p, label.CenterX + (w * 0.1f), label.CenterY, w * 0.36f, label.Height * 0.26f, -24f);
            p.FillRect(new Box(box.Left + (w * 0.12f), box.Top + (h * 0.06f), box.Left + (w * 0.24f), box.Bottom - (h * 0.06f)), Rgba.White.WithAlpha(0.35f));
            p.FillRect(new Box(box.Right - (w * 0.2f), box.Top + (h * 0.04f), box.Right - (w * 0.04f), box.Bottom - (h * 0.04f)), TinDark.WithAlpha(0.3f));
            float rib = Math.Max(1f, h * 0.025f);
            foreach (float f in new[] { 0.15f, 0.22f, 0.8f, 0.87f })
            {
                p.Line(box.Left + (w * 0.05f), box.Top + (h * f), box.Right - (w * 0.05f), box.Top + (h * f), rib, TinDark.WithAlpha(0.7f));
            }

            Box rim = new Box(box.Left, box.Top, box.Right, box.Top + (h * 0.09f));
            p.FillRound(rim, rim.Height / 2f, Tin.Lighten(0.35f));
            p.StrokeRound(rim, rim.Height / 2f, line * 0.7f, TinDark);
            Box bottom = new Box(box.Left, box.Bottom - (h * 0.07f), box.Right, box.Bottom);
            p.FillRound(bottom, bottom.Height / 2f, Tin.Darken(0.08f));
            p.StrokeRound(box, r, line, TinDark.Darken(0.2f));
        }

        /// <summary>A stone slab: grey, rounded at its cut corners, a light top edge and speckles.</summary>
        private static void Stone(IPainter p, PhysicsItemSpec spec, Box box, float cell, float line)
        {
            float w = box.Width, h = box.Height;
            float r = spec.Detail * cell * 1.5f;
            p.FillRoundGradient(box, r, C.TileStone.Lighten(0.22f), C.TileStone.Darken(0.06f));
            p.FillRound(new Box(box.Left + (w * 0.03f), box.Bottom - (h * 0.3f), box.Right - (w * 0.03f), box.Bottom - (h * 0.03f)), r * 0.7f, C.TileStone.Darken(0.08f));
            p.StrokeRound(box, r, line * 1.2f, C.TileStoneEdge.Darken(0.15f));
            p.Line(box.Left + r, box.Top + (h * 0.13f), box.Right - (r * 1.6f), box.Top + (h * 0.13f), Math.Max(1.5f, h * 0.06f), Rgba.White.WithAlpha(0.4f));
            foreach ((float sx, float sy, float sr, bool dark) in Speckles)
            {
                p.FillCircle(box.Left + (w * sx), box.Top + (h * sy), Math.Max(1f, h * sr), dark ? C.TileStoneEdge.WithAlpha(0.7f) : Rgba.White.WithAlpha(0.45f));
            }
        }

        /// <summary>
        /// The scaffolding: a block of the garden wall's warm sandstone (the pedestal's stone), lit from above, its joints every
        /// cell along a slab and across a post, moss over its top; no hits dot, for nothing breaks it.
        /// </summary>
        private static void Masonry(IPainter p, PhysicsItemSpec spec, Box box, float cell, float line)
        {
            float w = box.Width, h = box.Height;
            float r = Math.Min(spec.Detail * cell * 1.6f, Math.Min(w, h) * 0.3f);
            p.FillRoundGradient(box, r, C.StoneTop, C.StoneFace);
            p.FillRound(new Box(box.Left, box.Bottom - Math.Min(h * 0.24f, cell * 0.12f), box.Right, box.Bottom), r * 0.8f, C.StoneLip);
            float joint = Math.Max(1f, line * 0.8f);
            if (w > h)
            {
                for (float x = box.Left + cell; x < box.Right - (cell * 0.4f); x += cell)
                {
                    p.Line(x, box.Top + (h * 0.18f), x, box.Bottom - (h * 0.12f), joint, C.StoneLine.WithAlpha(0.45f));
                }
            }
            else
            {
                for (float y = box.Top + (w * 1.1f); y < box.Bottom - (w * 0.5f); y += w * 1.1f)
                {
                    p.Line(box.Left + (w * 0.12f), y, box.Right - (w * 0.12f), y, joint, C.StoneLine.WithAlpha(0.45f));
                }
            }

            p.StrokeRound(box, r, line * 1.2f, C.StoneLine);
            p.Line(box.Left + r, box.Top + Math.Max(1.5f, line), box.Right - r, box.Top + Math.Max(1.5f, line), Math.Max(1.5f, line), Rgba.White.WithAlpha(0.55f));

            // Moss along the top: a few soft tufts, the same on every block of a size.
            float tuft = Math.Min(cell * 0.16f, Math.Min(w, h) * 0.3f);
            int tufts = Math.Max(1, (int)(w / (cell * 0.45f)));
            for (int i = 0; i < tufts; i++)
            {
                if ((i * 7) % 3 == 2)
                {
                    continue;
                }

                float x = box.Left + (w * (i + 0.5f) / tufts);
                p.FillRound(Box.FromCenter(x, box.Top + (tuft * 0.25f), tuft * 2.2f, tuft * 0.9f), tuft * 0.45f, C.StoneMoss);
                p.FillCircle(x - (tuft * 0.4f), box.Top + (tuft * 0.05f), tuft * 0.32f, C.StoneMoss.Lighten(0.15f));
            }
        }

        private static readonly (float X, float Y, float R, bool Dark)[] Speckles =
        {
            (0.22f, 0.42f, 0.035f, true), (0.4f, 0.62f, 0.025f, true), (0.62f, 0.38f, 0.03f, true), (0.78f, 0.66f, 0.035f, true),
            (0.32f, 0.78f, 0.03f, true), (0.55f, 0.8f, 0.02f, true), (0.5f, 0.5f, 0.025f, false), (0.72f, 0.5f, 0.02f, false),
            (0.16f, 0.66f, 0.02f, false),
        };

        /// <summary>A red apple: lit from the upper left, a dimple on top, its stalk and a green leaf.</summary>
        private static void Apple(IPainter p, Box box, float line)
        {
            float cx = box.CenterX, r = box.Width / 2f;
            float cy = box.CenterY + (r * 0.05f), body = r * 0.95f;
            Rgba red = C.BadgeHard;
            p.FillCircle(cx, cy, body, red.Darken(0.3f));
            p.FillCircle(cx, cy, body - line, red);
            p.PushClipRound(Box.FromCenter(cx, cy, (body - line) * 2f, (body - line) * 2f), body - line);
            p.FillCircle(cx + (body * 0.25f), cy + (body * 0.3f), body, red.Darken(0.12f));
            p.PopClip();
            p.FillRound(Box.FromCenter(cx, box.Top + (r * 0.2f), r * 0.44f, r * 0.16f), r * 0.08f, red.Darken(0.3f));
            p.FillRound(Box.FromCenter(cx - (r * 0.38f), cy - (r * 0.25f), r * 0.22f, r * 0.36f), r * 0.11f, Rgba.White.WithAlpha(0.55f));
            p.Line(cx, box.Top + (r * 0.24f), cx + (r * 0.1f), box.Top + (r * 0.03f), Math.Max(1.5f, r * 0.11f), C.WoodDark);
            Leaf(p, cx + (r * 0.3f), box.Top + (r * 0.16f), r * 0.5f, r * 0.22f, -28f);
        }

        /// <summary>A small green leaf with its midrib, turned by <paramref name="turn"/> degrees.</summary>
        private static void Leaf(IPainter p, float x, float y, float length, float width, float turn)
        {
            p.PushRotate(turn, x, y);
            Box leaf = Box.FromCenter(x, y, length, width);
            p.FillRound(leaf, width / 2f, C.GardenLeaf1);
            p.Line(leaf.Left + (length * 0.15f), y, leaf.Right - (length * 0.15f), y, Math.Max(1f, width * 0.14f), C.GardenLeafLine);
            p.PopTransform();
        }

        // ---- Hits, damage and the flash ----

        /// <summary>The hits left on a cream dot, as the precomputed version's pots and crates show them, where the item has room.</summary>
        private static void Hits(IPainter p, PhysicsItemSpec spec, Box box, float cell, int hp, float turn)
        {
            float d = cell * 0.3f;
            float x, y;
            switch (spec.Shape)
            {
                case PhysicsShape.Circle:
                    // In the middle: it stays where it is while the item rolls.
                    x = box.CenterX;
                    y = box.CenterY;
                    break;
                case PhysicsShape.Triangle:
                    x = box.CenterX + (box.Width * 0.1f);
                    y = box.Bottom - (box.Height * 0.33f);
                    break;
                default:
                    if (spec.Kind == PhysicsItemKind.Plank)
                    {
                        // In from the right nail.
                        x = Math.Max(box.CenterX, box.Right - (cell * 0.11f) - (d * 0.8f));
                        y = box.CenterY;
                    }
                    else
                    {
                        x = box.Right - (d * 0.3f);
                        y = box.Top + (d * 0.4f);
                    }

                    break;
            }

            // The dot rides on the item; its digit stays upright however the item is turned (the caller's turn, undone).
            p.FillCircle(x, y, d / 2f, C.CreamTop);
            p.StrokeCircle(x, y, d / 2f, Math.Max(1.5f, d * 0.08f), C.InkBrown);
            p.PushRotate(-turn, x, y);
            p.Text(hp.ToString(System.Globalization.CultureInfo.InvariantCulture), x, y, T.Count, C.InkBrown, d, d * 0.7f / p.U(T.Count.Size), TextLook.Plain(C.InkBrown));
            p.PopTransform();
        }

        /// <summary>The marks of <paramref name="taken"/> hits: cracks in clay and stone, splits in wood, a dent in tin.</summary>
        private static void Damage(IPainter p, PhysicsItemSpec spec, Box box, float cell, int taken)
        {
            float w = box.Width, h = box.Height;
            switch (spec.Material)
            {
                case PhysicsMaterial.Clay:
                case PhysicsMaterial.Stone:
                {
                    Rgba color = spec.Material == PhysicsMaterial.Clay ? C.WoodDark : C.TileStoneEdge.Darken(0.35f);
                    Box area = spec.Shape == PhysicsShape.Circle ? box.Inset(w * 0.15f).Offset(-w * 0.25f, h * 0.1f) : box;
                    Crack(p, area, color, false);
                    if (taken > 1)
                    {
                        Crack(p, area.Inset(w * 0.1f, 0f).Offset(-w * 0.14f, h * 0.12f), color, true);
                    }

                    break;
                }

                case PhysicsMaterial.Wood:
                    if (spec.Kind == PhysicsItemKind.Plank)
                    {
                        float x = box.CenterX - (cell * 0.36f);
                        Split(p, x, box.Top + (h * 0.2f), x + (cell * 0.3f), box.Bottom - (h * 0.25f), h * 0.12f, Math.Max(1.5f, h * 0.1f));
                    }
                    else if (spec.Shape == PhysicsShape.Circle)
                    {
                        float r = w / 2f;
                        Split(p, box.CenterX - (r * 0.5f), box.CenterY - (r * 0.55f), box.CenterX - (r * 0.42f), box.CenterY + (r * 0.55f), r * 0.07f, Math.Max(1.5f, r * 0.05f));
                        if (taken > 1)
                        {
                            Split(p, box.CenterX + (r * 0.45f), box.CenterY - (r * 0.5f), box.CenterX + (r * 0.5f), box.CenterY + (r * 0.5f), r * 0.06f, Math.Max(1.5f, r * 0.05f));
                        }
                    }
                    else if (spec.Shape == PhysicsShape.Triangle)
                    {
                        Split(p, box.CenterX - (w * 0.26f), box.Bottom - (h * 0.08f), box.CenterX - (w * 0.1f), box.Top + (h * 0.42f), w * 0.025f, Math.Max(1.5f, h * 0.04f));
                    }
                    else
                    {
                        Split(p, box.Left + (w * 0.15f), box.Top + (h * 0.18f), box.Left + (w * 0.65f), box.Top + (h * 0.15f), h * 0.04f, Math.Max(1.5f, w * 0.03f));
                        if (taken > 1)
                        {
                            Split(p, box.Left + (w * 0.4f), box.Bottom - (h * 0.18f), box.Right - (w * 0.12f), box.Bottom - (h * 0.2f), h * 0.04f, Math.Max(1.5f, w * 0.03f));
                            Crack(p, box.Inset(w * 0.1f, h * 0.1f).Offset(w * 0.08f, 0f), C.WoodDark, true);
                        }
                    }

                    break;
                case PhysicsMaterial.Tin:
                {
                    // A dent pushed into the side: a shaded hollow with its light lower rim and creases running out.
                    float dx = box.Left + (w * 0.34f), dy = box.Top + (h * 0.5f), rx = w * 0.26f, ry = h * 0.15f;
                    float crease = Math.Max(1.5f, w * 0.035f);
                    Rgba deep = TinDark.Darken(0.35f);
                    foreach (double degrees in new[] { -150.0, -40.0, 25.0, 165.0 })
                    {
                        double a = degrees * Math.PI / 180.0;
                        float ex = dx + (float)(Math.Cos(a) * rx * 0.9), ey = dy + (float)(Math.Sin(a) * ry * 0.9);
                        p.Line(ex, ey, ex + (float)(Math.Cos(a) * w * 0.14), ey + (float)(Math.Sin(a) * h * 0.1), crease, deep);
                    }

                    p.FillRound(Box.FromCenter(dx, dy, rx * 2f, ry * 2f), ry, deep.WithAlpha(0.6f));
                    p.FillRound(Box.FromCenter(dx - (rx * 0.2f), dy - (ry * 0.25f), rx * 1.2f, ry * 1.1f), ry * 0.55f, deep.WithAlpha(0.5f));

                    // The hollow's lower right slope catches the light.
                    float lx0 = 0f, ly0 = 0f;
                    for (int i = 0; i <= 4; i++)
                    {
                        double a = (5.0 + (i * 30.0)) * Math.PI / 180.0;
                        float lx = dx + (float)(Math.Cos(a) * rx * 0.72), ly = dy + (float)(Math.Sin(a) * ry * 0.72);
                        if (i > 0)
                        {
                            p.Line(lx0, ly0, lx, ly, crease, Rgba.White.WithAlpha(0.75f));
                        }

                        lx0 = lx;
                        ly0 = ly;
                    }

                    break;
                }
            }
        }

        /// <summary>A crack: a zigzag down from near the top with a branch; mirrored for a second one.</summary>
        private static void Crack(IPainter p, Box box, Rgba color, bool mirror)
        {
            float w = box.Width, h = box.Height, t = Math.Max(1.5f, Math.Min(w, h * 1.4f) * 0.035f);
            float s = mirror ? -1f : 1f;
            float x0 = box.CenterX + (s * w * 0.05f), y0 = box.Top + (h * 0.22f);
            p.Line(x0, y0, x0 - (s * w * 0.12f), y0 + (h * 0.18f), t, color);
            p.Line(x0 - (s * w * 0.12f), y0 + (h * 0.18f), x0 + (s * w * 0.04f), y0 + (h * 0.34f), t, color);
            p.Line(x0 + (s * w * 0.04f), y0 + (h * 0.34f), x0 - (s * w * 0.06f), y0 + (h * 0.5f), t, color);
            p.Line(x0 - (s * w * 0.12f), y0 + (h * 0.18f), x0 - (s * w * 0.26f), y0 + (h * 0.26f), t * 0.8f, color);
        }

        /// <summary>A split along the grain from (x0, y0) to (x1, y1): a jagged dark gap with the light wood showing under it.</summary>
        private static void Split(IPainter p, float x0, float y0, float x1, float y1, float jag, float width)
        {
            float dx = x1 - x0, dy = y1 - y0;
            float length = (float)Math.Sqrt((dx * dx) + (dy * dy));
            if (length < 1f)
            {
                return;
            }

            float nx = -dy / length, ny = dx / length;
            const int Steps = 5;
            float px = x0, py = y0;
            for (int i = 1; i <= Steps; i++)
            {
                float f = i / (float)Steps;
                float off = i == Steps ? 0f : (i % 2 == 0 ? -jag : jag);
                float qx = x0 + (dx * f) + (nx * off), qy = y0 + (dy * f) + (ny * off);
                p.Line(px + (width * 0.6f), py + (width * 0.6f), qx + (width * 0.6f), qy + (width * 0.6f), width * 0.9f, C.WoodLight);
                p.Line(px, py, qx, qy, width, C.WoodDarkLine);
                px = qx;
                py = qy;
            }
        }

        /// <summary>The item's silhouette (its collider's outline) in one colour: the hit's flash.</summary>
        private static void Silhouette(IPainter p, PhysicsItemSpec spec, Box box, Rgba color)
        {
            Box fill = box.Scale(ShapeRaster.Margin, ShapeRaster.Margin);
            switch (spec.Kind)
            {
                case PhysicsItemKind.Cup:
                    p.ShapeOf("ui.minigame.cup", CupSdf, fill, color);
                    return;
                case PhysicsItemKind.Pot:
                    p.ShapeOf("ui.minigame.pot", PotSdf, fill, color);
                    return;
                case PhysicsItemKind.Wedge:
                    p.ShapeOf("ui.minigame.wedge", TriangleSdf, fill, color);
                    return;
            }

            switch (spec.Shape)
            {
                case PhysicsShape.Circle:
                    p.FillCircle(box.CenterX, box.CenterY, box.Width / 2f, color);
                    break;
                case PhysicsShape.Bottle:
                {
                    float neckW = Math.Min(box.Width, spec.Detail * (box.Height / spec.Height));
                    float neckH = box.Height * PhysicsItems.NeckShare;
                    p.FillRound(new Box(box.CenterX - (neckW / 2f), box.Top, box.CenterX + (neckW / 2f), box.Top + neckH + (box.Width * 0.3f)), neckW * 0.3f, color);
                    p.FillRound(new Box(box.Left, box.Top + neckH, box.Right, box.Bottom), box.Width * 0.32f, color);
                    break;
                }

                default:
                {
                    float corner = spec.Shape == PhysicsShape.Chamfer ? spec.Detail * (box.Height / spec.Height) * 1.4f : Math.Min(box.Width, box.Height) * 0.08f;
                    p.FillRound(box, Math.Min(corner, Math.Min(box.Width, box.Height) / 2f), color);
                    break;
                }
            }
        }

        // ---- Debris ----

        /// <summary>A material's debris colours: its body, its accent and its light.</summary>
        private static (Rgba Body, Rgba Accent, Rgba Light) DebrisColors(PhysicsItemKind kind) => kind switch
        {
            PhysicsItemKind.Jar => (C.FxGlass.Mix(C.WaterTop, 0.35f), C.FxGlass, Rgba.White),
            PhysicsItemKind.Bottle => (GreenGlass, GreenGlass.Lighten(0.4f), Rgba.White),
            PhysicsItemKind.Cup or PhysicsItemKind.Plate => (Porcelain, C.ButtonBlue, Rgba.White),
            PhysicsItemKind.Pot or PhysicsItemKind.Jug => (Clay, Clay.Darken(0.22f), C.CreamFace.Mix(Clay, 0.3f)),
            PhysicsItemKind.Crate or PhysicsItemKind.Plank or PhysicsItemKind.Wedge or PhysicsItemKind.Barrel => (C.WoodMid, C.WoodDarkTop, C.WoodLight),
            PhysicsItemKind.Can => (Tin, C.MedalGold.Mix(C.CreamTop, 0.25f), Rgba.White),
            PhysicsItemKind.Stone => (C.TileStone, C.TileStoneEdge, C.CreamFace.Mix(C.TileStone, 0.45f)),
            _ => (C.BadgeHard, C.CreamTop, Rgba.White),
        };

        /// <summary>A piece's rim: darker than its colour, so light pieces read on the page's cream.</summary>
        private static Rgba Outline(PhysicsItemKind kind, Rgba color) => kind switch
        {
            PhysicsItemKind.Jar => C.WaterTop.Darken(0.2f),
            PhysicsItemKind.Bottle => C.GardenLeafLine,
            PhysicsItemKind.Cup or PhysicsItemKind.Plate => PorcelainEdge,
            PhysicsItemKind.Can => TinDark.Darken(0.2f),
            PhysicsItemKind.Apple when color.Equals(C.CreamTop) => C.BadgeHard,
            _ => color.Darken(0.35f),
        };

        /// <summary>A twinkle (two crossed lines) or, with no height, one ray along <paramref name="turn"/>.</summary>
        private static void Spark(IPainter p, float x, float y, float length, float across, float turn, float line, Rgba color, Rgba rim)
        {
            if (length < 1f)
            {
                return;
            }

            double a = turn * Math.PI / 180.0;
            float ux = (float)Math.Cos(a), uy = (float)Math.Sin(a);
            float half = length / 2f;
            float t = Math.Max(1.5f, line * 1.2f);
            p.Line(x - (ux * half), y - (uy * half), x + (ux * half), y + (uy * half), t + line, rim);
            p.Line(x - (ux * half), y - (uy * half), x + (ux * half), y + (uy * half), t, color);
            if (across >= 1f)
            {
                float side = across / 2f;
                p.Line(x + (uy * side), y - (ux * side), x - (uy * side), y + (ux * side), t + line, rim);
                p.Line(x + (uy * side), y - (ux * side), x - (uy * side), y + (ux * side), t, color);
                p.FillCircle(x, y, t * 1.1f, color);
            }
        }

        // ---- Outlines for IPainter.ShapeOf: x and y in −1…1 of the box, y up, negative inside ----

        private static readonly float[] CupPoints = Trapezoid(PhysicsItems.Of(PhysicsItemKind.Cup));
        private static readonly float[] PotPoints = Trapezoid(PhysicsItems.Of(PhysicsItemKind.Pot), 0.93f, 0.72f);
        private static readonly float[] TrianglePoints = { -1f, -1f, 1f, -1f, 0f, 1f };
        private static readonly float[] ShardPoints = { -1f, -0.75f, 1f, -0.25f, -0.25f, 1f };
        private static readonly float[] ChunkPoints = { -0.8f, -1f, 0.7f, -0.9f, 1f, 0.2f, 0.1f, 1f, -1f, 0.3f };
        private static readonly float[] SplinterPoints = { -1f, 0f, -0.6f, -0.9f, 0.7f, -1f, 1f, 0.1f, 0.6f, 0.9f, -0.5f, 1f };

        private static readonly Func<float, float, float> CupSdf = (x, y) => Convex(x, y, CupPoints);
        private static readonly Func<float, float, float> CupFaceSdf = (x, y) => Convex(x, y, CupPoints) + 0.09f;
        private static readonly Func<float, float, float> CupShadeSdf = (x, y) => Math.Max(Convex(x, y, CupPoints) + 0.09f, 0.1f - x - (y * 0.3f));
        private static readonly Func<float, float, float> PotSdf = (x, y) => Math.Min(Convex(x, y, PotPoints), RimSdf(x, y));
        private static readonly Func<float, float, float> PotFaceSdf = (x, y) => PotSdf(x, y) + 0.07f;
        private static readonly Func<float, float, float> PotShadeSdf = (x, y) => Math.Max(Convex(x, y, PotPoints) + 0.07f, 0.15f - x - (y * 0.25f));
        private static readonly Func<float, float, float> TriangleSdf = (x, y) => Convex(x, y, TrianglePoints);
        private static readonly Func<float, float, float> TriangleFaceSdf = (x, y) => Convex(x, y, TrianglePoints) + 0.1f;
        private static readonly Func<float, float, float> WedgeShadeSdf = (x, y) => Math.Max(Convex(x, y, TrianglePoints) + 0.1f, 0.05f - x);
        private static readonly Func<float, float, float> ShardSdf = (x, y) => Convex(x, y, ShardPoints);
        private static readonly Func<float, float, float> ShardFaceSdf = (x, y) => Convex(x, y, ShardPoints) + 0.22f;
        private static readonly Func<float, float, float> ChunkSdf = (x, y) => Convex(x, y, ChunkPoints);
        private static readonly Func<float, float, float> ChunkFaceSdf = (x, y) => Convex(x, y, ChunkPoints) + 0.22f;
        private static readonly Func<float, float, float> SplinterSdf = (x, y) => Convex(x, y, SplinterPoints);
        private static readonly Func<float, float, float> SplinterFaceSdf = (x, y) => Convex(x, y, SplinterPoints) + 0.3f;

        /// <summary>The pot's rim: the box's full width over its top fifth.</summary>
        private static float RimSdf(float x, float y) => Math.Max(Math.Abs(x) - 1f, Math.Abs(y - 0.81f) - 0.19f);

        /// <summary>
        /// A trapezoid on its narrow foot (the catalog's <see cref="PhysicsItemSpec.Detail"/> of its width) up to
        /// <paramref name="top"/> of its width at the height <paramref name="topY"/>, counter-clockwise.
        /// </summary>
        private static float[] Trapezoid(PhysicsItemSpec spec, float top = 1f, float topY = 1f)
        {
            float foot = spec.Detail / spec.Width;
            return new[] { -foot, -1f, foot, -1f, top, topY, -top, topY };
        }

        /// <summary>The distance outside a convex polygon (counter-clockwise points x0, y0, x1, y1, ...): the farthest of its edges' half-planes.</summary>
        private static float Convex(float x, float y, float[] points)
        {
            float d = float.MinValue;
            int n = points.Length;
            for (int i = 0; i < n; i += 2)
            {
                float ax = points[i], ay = points[i + 1];
                float ex = points[(i + 2) % n] - ax, ey = points[(i + 3) % n] - ay;
                float length = (float)Math.Sqrt((ex * ex) + (ey * ey));
                d = Math.Max(d, (((x - ax) * ey) - ((y - ay) * ex)) / length);
            }

            return d;
        }
    }
}
